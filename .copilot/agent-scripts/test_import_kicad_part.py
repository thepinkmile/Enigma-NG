#!/usr/bin/env python3
"""Round-trip tests for the NEW -> LEGACY converters in import_kicad_part.py.

For parts that already exist in both library formats:
  symbols:    .kicad_sym block -> kicad-cli upgrade -> symbol_to_legacy -> .lib/.dcm
              -> kicad-cli upgrade -> compare pins (number/name/type/shape/position/
              orientation/length) and graphics with the original.
  footprints: .pretty file -> kicad-cli upgrade -> footprint_to_legacy -> $MODULE
              -> kicad-cli upgrade -> compare pads (number/type/shape/position/size/
              drill/layers), graphics and model refs with the original.
The generated legacy pins/pads are also compared against the library's existing
legacy entry (informational - the library's own copies may legitimately differ).

Read-only for the library. Scratch goes to <repo>/.kicad_import_scratch/roundtrip_<ts>/
(outside the library); move it to .recycle-bin/ afterwards (never delete).

Usage: python test_import_kicad_part.py [--kicad-cli PATH] [--symbol N ...] [--footprint N ...]
Exit code 0 = all round trips exact, 1 = at least one failure.
"""
from __future__ import annotations

import argparse
import datetime as _dt
import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import import_kicad_part as k  # noqa: E402

# Chosen to cover rectangles, polylines, circles, arcs, text, many pins (EPM570: 100).
SYMBOLS = ["NE555DR", "BSS138LT1G", "SRP1265A-100M", "EPM570T100I5N", "BAT54"]
# THT + NPTH + arcs + circles (PG151101S11), SMD arcs/circle (3034TR), roundrect
# (435F12012IET), dense SMD (QFP...-100N), NPTH connector (QTS), two models (SQT).
FOOTPRINTS = ["PG151101S11", "3034TR", "435F12012IET", "QFP50P1600X1600X120-100N",
              "SAMTEC_QTS-025-01-L-D-A", "SQT-115-01-L-D-RA"]


def _arcs(sym):
    """(centre, radius, start_angle, ccw_sweep) for every symbol arc."""
    out = []
    for _, _, sub in k.sym_units(sym):
        for g in k.kids(sub, "arc"):
            s, m, e = ((k.f(n[1]), k.f(n[2])) for n in (k.kid(g, "start"), k.kid(g, "mid"), k.kid(g, "end")))
            cc = k.circumcenter(s, m, e)
            sw, through = k._ccw_sweep(cc, s, m, e)
            if not through:
                s, sw = e, 360 - sw
            out.append((cc, math.dist(cc, s), math.atan2(s[1] - cc[1], s[0] - cc[0]), math.radians(sw)))
    return out


def _on_arcs(p, arcs, tol=0.03):
    for cc, r, a0, sw in arcs:
        if abs(math.dist(cc, p) - r) <= tol:
            da = (math.atan2(p[1] - cc[1], p[0] - cc[0]) - a0) % (2 * math.pi)
            if da <= sw + tol / r or da >= 2 * math.pi - tol / r:
                return True
    return False


def arcs_equivalent(a, b) -> bool:
    """Arc sets cover the same curves (a >180 deg arc may legitimately be split in two)."""
    for src, dst in ((a, b), (b, a)):
        for cc, r, a0, sw in src:
            pts = [(cc[0] + r * math.cos(a0 + sw * i / 16), cc[1] + r * math.sin(a0 + sw * i / 16)) for i in range(17)]
            if not all(_on_arcs(p, dst) for p in pts):
                return False
    return True


def test_symbol(cli, L, name):
    span = k.ks_block_span(L.ks.text, name)
    if span is None:
        return False, ["not found in .kicad_sym"], []
    block = L.ks.text[span[0]:span[1]]
    _, orig = k.load_upgraded_symbol(cli, k.single_ks(k.ks_header(L.ks.text), block), name, f"orig_{name}")
    lib_block, dcm_block, warns = k.symbol_to_legacy(orig, name)
    _, back = k.load_lib_symbol(cli, lib_block, dcm_block, name, f"rt_{name}")
    errs, w2 = k.compare_pins(k.sym_pins(orig), k.sym_pins(back), "original", "round-trip")
    warns += w2
    ga = [g for g in k.sym_graphics(orig) if g[0] != "arc"]
    gb = [g for g in k.sym_graphics(back) if g[0] != "arc"]
    if ga != gb:
        errs.append(f"graphics differ: {ga} vs {gb}")
    if not arcs_equivalent(_arcs(orig), _arcs(back)):
        errs.append("arcs differ")
    pa, pb = k.sym_props(orig), k.sym_props(back)
    for p in ("Reference", "Value", "Footprint", "Datasheet", "Description"):
        if pa.get(p, "") != pb.get(p, ""):
            errs.append(f"property {p}: {pa.get(p)!r} vs {pb.get(p)!r}")
    info = []
    if name in L.lib_defs:
        _, ex = k.load_lib_symbol(cli, L.lib_defs[name], L.dcm_cmps.get(name), name, f"ex_{name}")
        e3, _ = k.compare_pins(k.sym_pins(back), k.sym_pins(ex), "generated", "library .lib")
        info.append("pins match library .lib" if not e3 else f"{len(e3)} pin diff(s) vs library .lib (informational)")
    stats = f"{len(k.sym_pins(orig))} pins, {len(k.sym_graphics(orig))} graphics"
    return not errs, errs, [stats, *info, *warns]


def test_footprint(cli, L, name):
    raw = k.read_text(L.pretty / f"{name}.kicad_mod")
    _, orig = k.load_upgraded_fp(cli, raw, name, f"orig_{name}")
    block, warns = k.footprint_to_legacy(orig, name)
    _, back = k.load_mod_fp(cli, block, name, f"rt_{name}")
    rr = any(w.endswith("roundrect pad exported as rect") or "roundrect" in w for w in warns)
    errs = k.compare_pads(k.fp_pads(orig), k.fp_pads(back), "original", "round-trip", roundrect_is_rect=rr)
    if k.fp_graphics(orig) != k.fp_graphics(back):
        ga, gb = k.fp_graphics(orig), k.fp_graphics(back)
        errs.append(f"graphics differ: only-original={[g for g in ga if g not in gb]} "
                    f"only-round-trip={[g for g in gb if g not in ga]}")
    errs += k.legacy_model_check(orig, back)
    info = []
    blocks = {m[0]: m[1] for m in k.mod_modules(L.mod.text)}
    if name in blocks:
        try:
            _, ex = k.load_mod_fp(cli, blocks[name], name, f"ex_{name}")
            e3 = k.compare_pads(k.fp_pads(back), k.fp_pads(ex), "generated", "library .mod", roundrect_is_rect=True)
            info.append("pads match library .mod" if not e3 else f"{len(e3)} pad diff(s) vs library .mod (informational)")
        except k.ConversionError as e:
            info.append(f"library .mod entry does not load: {e}")
    stats = f"{len(k.fp_pads(orig))} pads, {len(k.fp_graphics(orig))} graphics, {len(k.fp_models(orig))} model(s)"
    return not errs, errs, [stats, *info, *warns]


def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--kicad-cli", default=k.DEFAULT_CLI)
    ap.add_argument("--symbol", action="append")
    ap.add_argument("--footprint", action="append")
    a = ap.parse_args(argv)
    work = k.REPO / ".kicad_import_scratch" / f"roundtrip_{_dt.datetime.now():%Y%m%d-%H%M%S}"
    cli = k.Cli(a.kicad_cli, work)
    L = k.Library()
    results = []
    for kind, names, fn in (("symbol", a.symbol or SYMBOLS, test_symbol),
                            ("footprint", a.footprint or FOOTPRINTS, test_footprint)):
        for n in names:
            try:
                ok, errs, notes = fn(cli, L, n)
            except (k.ConversionError, k.SexprError) as e:
                ok, errs, notes = False, [f"{type(e).__name__}: {e}"], []
            results.append(ok)
            print(f"[{'PASS' if ok else 'FAIL'}] {kind} {n}")
            for e in errs:
                print(f"    ERROR {e}")
            for x in notes:
                print(f"    note  {x}")
    print(f"\n{sum(results)}/{len(results)} round trips exact. Scratch: {work.relative_to(k.REPO)}")
    return 0 if all(results) else 1


if __name__ == "__main__":
    sys.exit(main())
