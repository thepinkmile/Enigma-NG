#!/usr/bin/env python3
"""Component-only reconciliation of Samtec ERM8-010-05.0-S-DV-K-TR in SamacSys_Parts.

Dry run by default; --apply writes with timestamped backups. Idempotent: an already
reconciled library reports "no changes". See .copilot/agent-scripts/index.md.

Changes (and nothing else):
  .kicad_sym  ERM8-010-05.0-S-DV-K-TR pin names/numbers 1..9 -> 01..09 (match footprint pads and
              the SnapEDA PARTREV L vendor symbol); properties untouched.
  .lib        commented-out '#DEF ERM8-010-05.0-S-DV-K-TR' block -> active DEF: header and DRAW
              generated from the repaired modern symbol by import_kicad_part.symbol_to_legacy,
              original F0..F9 field lines kept verbatim.
  .pretty     SAMTEC_ERM8-010-XX.X-X-DV-XX: add (model ...) ref (NONARY STEP C, rotate -90 0 0
              proven by the STL fit check); pads/graphics unchanged.
  .mod        same footprint: add $SHAPE3D and the missing $INDEX entry; pads unchanged.
  3D          SamacSys_Parts.3dshapes/<MODEL>.stp and 3D_Models/<MODEL>.step <- exact downloaded
              CADENAS bytes (only if the existing files differ from it in the STEP FILE_NAME header
              only).
"""
from __future__ import annotations

import argparse
import datetime
import hashlib
import json
import re
import shutil
import struct
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import import_kicad_part as ikp  # noqa: E402
from repair_kicad_library import canon_pad  # noqa: E402

SYM = "ERM8-010-05.0-S-DV-K-TR"
FP = "SAMTEC_ERM8-010-XX.X-X-DV-XX"
MODEL = "ERM8-010-05.0-S-DV-K-TR"
ROTATE = "-90 0 0"
SNAP_NAME = "ERM8-010-XX.X-X-DV-XX"
SNAP_DIR = ikp.TEMP / "_snapeda_extracted" / SNAP_NAME
SNAP_SYM = SNAP_DIR / f"{SNAP_NAME}.kicad_sym"
SNAP_FP = SNAP_DIR / f"{FP}.kicad_mod"
CAD_STP = ikp.TEMP / "_cadenas_extracted" / f"{MODEL}_3dModel" / f"{MODEL}.stp"
MODEL_REF = (f"  (model {MODEL}.stp\n    (at (xyz 0 0 0))\n    (scale (xyz 1 1 1))\n"
             f"    (rotate (xyz {ROTATE}))\n  )\n")


class Fail(Exception):
    pass


def pad_diff(a_node, b_node, la, lb):
    """.pretty vs .mod pad identity, canonicalised as in repair_kicad_library.canon_pad."""
    a = sorted(map(canon_pad, ikp.fp_pads(a_node)))
    b = sorted(map(canon_pad, ikp.fp_pads(b_node)))
    return [f"pad only in {la}: {x}" for x in a if x not in b] + [f"pad only in {lb}: {x}" for x in b if x not in a]


def rel(p: Path) -> str:
    try:
        return str(p.relative_to(ikp.REPO))
    except ValueError:
        return str(p)


def sha(b: bytes) -> str:
    return hashlib.sha256(b).hexdigest()


# ---------------------------------------------------------------------------
# Planning (pure text transforms + isolated kicad-cli checks)
# ---------------------------------------------------------------------------
def plan_modern(L, cli, log):
    text = L.ks.text
    names = ikp.ks_symbol_names(text)
    if names.count(SYM) != 1 or SNAP_NAME in names:
        raise Fail(f".kicad_sym: expected exactly one {SYM} and no {SNAP_NAME}; got {names.count(SYM)}/"
                   f"{names.count(SNAP_NAME)}")
    s, e = ikp.ks_block_span(text, SYM)
    block = text[s:e]
    new, n = re.subn(r'\((name|number) "([1-9])"', r'(\1 "0\2"', block)
    if n not in (0, 18):
        raise Fail(f".kicad_sym: {SYM}: expected 18 single-digit pin name/number tokens, found {n}")
    header = ikp.ks_header(text)
    _, old_node = ikp.load_upgraded_symbol(cli, ikp.single_ks(header, block), SYM, "modern_old")
    _, node = ikp.load_upgraded_symbol(cli, ikp.single_ks(header, new), SYM, "modern_new")
    if ikp.sym_props(old_node) != ikp.sym_props(node):
        raise Fail(".kicad_sym: properties changed by the pin renumbering (must not happen)")
    pins = ikp.sym_pins(node)
    if sorted(p["number"] for p in pins) != [f"{i:02d}" for i in range(1, 21)]:
        raise Fail(f".kicad_sym: {SYM}: pin numbers are not 01..20")
    log.append(f".kicad_sym  {SYM}: {'renumber 18 tokens (pins 1..9 -> 01..09)' if n else 'already 01..20'}")
    return (text[:s] + new + text[e:]) if n else None, node


def check_vendor_symbol(cli, node, log):
    if not SNAP_SYM.exists():
        log.append(f"vendor symbol check skipped: {rel(SNAP_SYM)} not present (already retired)")
        return
    _, snap = ikp.load_upgraded_symbol(cli, ikp.read_text(SNAP_SYM), SNAP_NAME, "snapeda")
    a, b = ikp.sym_pins(node), ikp.sym_pins(snap)
    errs, _ = ikp.compare_pins(a, b, "library", "SnapEDA")
    names_a = {p["number"]: p["name"] for p in a}
    names_b = {p["number"]: p["name"] for p in b}
    if errs or names_a != names_b:
        raise Fail("modern symbol pins differ from the SnapEDA vendor symbol: " + "; ".join(errs[:10]))
    if ikp.sym_graphics(node) != ikp.sym_graphics(snap):
        raise Fail("modern symbol body graphics differ from the SnapEDA vendor symbol")
    sp = ikp.sym_props(snap)
    if sp.get("MPN") != SYM:
        raise Fail(f"SnapEDA symbol MPN {sp.get('MPN')!r} is not {SYM}")
    log.append(f"vendor     SnapEDA {SNAP_NAME} (MPN {sp.get('MPN')}, PARTREV {sp.get('PARTREV')}): 20/20 pins identical "
               "(number, name, type, x, y, angle, length); body rectangle identical")


_FLINE = re.compile(r'^F(\d+) "((?:[^"\\]|\\.)*)" .*?(?: "([^"]*)")?$')


def plan_legacy(L, cli, node, log):
    text = L.lib.text
    m = re.search(r"(?m)^#DEF " + re.escape(SYM) + r" .*\n", text)
    gen, _dcm, warns = ikp.symbol_to_legacy(node, SYM)
    gl = gen.rstrip("\n").split("\n")
    draw_at = next(i for i, l in enumerate(gl[1:], 1) if not re.match(r"F\d+ ", l))
    if m:
        e = re.compile(r"(?m)^ENDDEF[ \t]*\n").search(text, m.end())
        if not e or re.search(r"(?m)^#?DEF ", text[m.end():e.start()]):
            raise Fail(".lib: commented ERM8 block is not a single DEF..ENDDEF region")
        old = text[m.start():e.end()]
        f_lines = [l for l in old.split("\n")[1:] if re.match(r"F\d+ ", l)]
        block = "\n".join([gl[0]] + f_lines + gl[draw_at:]) + "\n"
        start, end = m.start(), e.end()
        log.append(f".lib       {SYM}: replace commented '#DEF' block ({old.count(chr(10))} lines) with active DEF "
                   f"({block.count(chr(10))} lines); header '{old.split(chr(10))[0][1:]}' -> '{gl[0]}'")
    else:
        defs = ikp.lib_defs(text)
        if SYM not in defs:
            raise Fail(f".lib: neither '#DEF {SYM}' nor 'DEF {SYM}' found")
        block = defs[SYM]
        f_lines = [l for l in block.split("\n") if re.match(r"F\d+ ", l)]
        expect = "\n".join([gl[0]] + f_lines + gl[draw_at:]) + "\n"
        if block != expect:
            raise Fail(f".lib: active DEF {SYM} exists but differs from the expected reconciled block")
        start = end = None
        log.append(f".lib       {SYM}: already an active, reconciled DEF")
    # warnings about generated field lines are moot: the original F0..F9 lines are kept verbatim
    props_ = set(ikp.sym_props(node))
    warns = [w for w in warns if not any(f": {k} " in w for k in props_)]
    if warns:
        log += [f"    converter note: {w}" for w in warns]
    # field values must equal the modern symbol's properties (MPN / supplier PN untouched)
    props = ikp.sym_props(node)
    std = ["Reference", "Value", "Footprint", "Datasheet"]
    for l in f_lines:
        fm = _FLINE.match(l)
        if not fm:
            raise Fail(f".lib: cannot parse field line {l!r}")
        idx, val, fname = int(fm.group(1)), fm.group(2), fm.group(3)
        key = std[idx] if idx < 4 else fname
        if props.get(key) != val:
            raise Fail(f".lib: field F{idx} {key!r}={val!r} differs from modern {props.get(key)!r}")
    dcm = L.dcm_cmps.get(SYM)
    if dcm is None:
        raise Fail(f".dcm: $CMP {SYM} missing")
    _, lnode = ikp.load_lib_symbol(cli, block, dcm, SYM, "legacy_new")
    a, b = ikp.sym_pins(node), ikp.sym_pins(lnode)
    errs, _ = ikp.compare_pins(a, b, ".kicad_sym", ".lib")
    if errs or {p["number"]: p["name"] for p in a} != {p["number"]: p["name"] for p in b}:
        raise Fail(".lib: upgraded legacy pins differ from modern: " + "; ".join(errs[:10]))
    if ikp.sym_graphics(node) != ikp.sym_graphics(lnode):
        raise Fail(".lib: upgraded legacy body graphics differ from modern")
    lp = ikp.sym_props(lnode)
    for k in ("Reference", "Value", "Footprint", "Datasheet", "Mouser Part Number", "Manufacturer_Part_Number"):
        if lp.get(k) != props.get(k):
            raise Fail(f".lib: upgraded legacy property {k} {lp.get(k)!r} != modern {props.get(k)!r}")
    log.append(f"check      .lib DEF (kicad-cli upgraded) vs .kicad_sym: 20/20 pins identical incl. names; body identical; "
               f"Reference/Value/Footprint/Datasheet/Mouser PN/MPN identical; .dcm $CMP kept unchanged")
    if start is None:
        return None
    return text[:start] + block + text[end:]


def plan_pretty(L, cli, log):
    p = L.pretty / f"{FP}.kicad_mod"
    tf = ikp.TextFile(p)
    text = tf.text
    if re.search(r"\(model\s", text):
        new = None
        ref = text
        log.append(f".pretty    {FP}: model ref already present")
    else:
        pos = text.rstrip().rfind(")")
        new = text[:pos] + MODEL_REF + text[pos:]
        ref = new
        log.append(f".pretty    {FP}: insert model ref ({MODEL}.stp, at 0 0 0, scale 1 1 1, rotate {ROTATE})")
    _, old_node = ikp.load_upgraded_fp(cli, text, FP, "pretty_old")
    _, node = ikp.load_upgraded_fp(cli, ref, FP, "pretty_new")
    if ikp.fp_pads(old_node) != ikp.fp_pads(node) or ikp.fp_graphics(old_node) != ikp.fp_graphics(node):
        raise Fail(".pretty: pads or graphics changed (must not happen)")
    models = ikp.fp_models(node)
    if [m["file"] for m in models] != [f"{MODEL}.stp"] or models[0]["rotate"] != [-90.0, 0.0, 0.0] \
            or models[0]["offset_mm"] != [0.0, 0.0, 0.0] or models[0]["scale"] != [1.0, 1.0, 1.0]:
        raise Fail(f".pretty: unexpected model reference {models}")
    if SNAP_FP.exists():
        _, snap = ikp.load_upgraded_fp(cli, ikp.read_text(SNAP_FP), FP, "snap_fp")
        if ikp.compare_pads(ikp.fp_pads(snap), ikp.fp_pads(node), "SnapEDA", "library"):
            raise Fail(".pretty: library pads differ from the SnapEDA download - owner decision needed")
        log.append(f"vendor     SnapEDA {FP}.kicad_mod: pads identical to library ({len(ikp.fp_pads(node))} pads)")
    return (tf.encode(new) if new is not None else None), node, ref


def plan_mod(L, cli, pnode, log):
    text = L.mod.text
    mods = [m for m in L.mod_modules if m[0] == FP]
    if len(mods) != 1:
        raise Fail(f".mod: expected one $MODULE {FP}, found {len(mods)}")
    _, block, start = mods[0]
    gen, _ = ikp.footprint_to_legacy(pnode, FP)
    shapes = ikp._model_lines(gen)
    have = ikp._model_lines(block)
    new_block = block
    changes = []
    if not have:
        new_block = re.sub(r"(?m)^\$EndMODULE", lambda m: shapes + m.group(0), block, count=1)
        changes.append("add $SHAPE3D " + shapes.replace("\n", " | ").strip(" |"))
    elif have != shapes:
        raise Fail(f".mod: existing $SHAPE3D differs from the expected one: {have!r}")
    new = text[:start] + new_block + text[start + len(block):]
    if FP not in L.mod_index:
        pos = re.search(r"(?m)^\$EndINDEX", new).start()
        new = new[:pos] + FP + "\n" + new[pos:]
        changes.append("add $INDEX entry")
    _, mnode = ikp.load_mod_fp(cli, new_block, FP, "mod_new")
    errs = pad_diff(pnode, mnode, ".pretty", ".mod") + ikp.legacy_model_check(pnode, mnode)
    if errs:
        raise Fail(".mod: " + "; ".join(errs[:10]))
    _, old_mnode = ikp.load_mod_fp(cli, block, FP, "mod_old")
    if ikp.fp_pads(old_mnode) != ikp.fp_pads(mnode):
        raise Fail(".mod: pads changed (must not happen)")
    log.append(f".mod       {FP}: " + ("; ".join(changes) if changes else "already has $SHAPE3D and $INDEX entry"))
    gfx = "identical" if ikp.fp_graphics(pnode) == ikp.fp_graphics(mnode) else "DIFFERENT (pre-existing, report only)"
    log.append(f"check      .mod vs .pretty: {len(ikp.fp_pads(pnode))} pads identical (canon_pad), model file/offset/rotate/scale "
               f"identical; graphics {gfx}")
    return new if changes else None


def _step_parts(b: bytes):
    i = b.index(b"ENDSEC;")
    head = b[:i]
    m = re.search(rb"FILE_NAME\s*\(.*?\)\s*;", head, re.S)
    if not m:
        raise Fail("STEP header has no FILE_NAME entity")
    return head[:m.start()], m.group(0), head[m.end():], b[i:]


def plan_models(L, log):
    out = []
    targets = [L.shapes / f"{MODEL}.stp", L.models3d / f"{MODEL}.step"]
    if not CAD_STP.exists():
        if not all(t.exists() for t in targets) or len({sha(t.read_bytes()) for t in targets}) != 1:
            raise Fail("downloaded model source is gone and the two library copies are missing or differ")
        log.append(f"3D         {MODEL}: source retired; both library copies present and identical")
        return out
    new = CAD_STP.read_bytes()
    pn = _step_parts(new)
    if b"SI_UNIT(.MILLI.,.METRE.)" not in new:
        raise Fail("downloaded STEP is not in millimetres")
    for t in targets:
        if t.exists():
            old = t.read_bytes()
            if old == new:
                log.append(f"3D         {rel(t)}: already the exact download")
                continue
            po = _step_parts(old)
            if (po[0], po[2], po[3]) != (pn[0], pn[2], pn[3]):
                raise Fail(f"{rel(t)} differs from the download outside the STEP FILE_NAME header - owner decision needed")
            ts = [re.search(rb"'(\d{4}-\d\d-\d\dT[^']*)'", x[1]) for x in (po, pn)]
            ts = [x.group(1).decode() if x else "?" for x in ts]
            log.append(f"3D         {rel(t)}: replace with exact download (differs only in the STEP FILE_NAME header; "
                       f"time_stamp {ts[0]} -> {ts[1]})")
        else:
            log.append(f"3D         {rel(t)}: add exact download")
        out.append((t, new))
    return out


# ---------------------------------------------------------------------------
# Model fit check: KiCad 10 places the model on a scratch board; STL geometry vs pads
# ---------------------------------------------------------------------------
def _stl_vertices(p: Path):
    b = p.read_bytes()
    if b[:5] == b"solid" and b"facet" in b[:512]:
        return [tuple(map(float, l.split()[1:4])) for l in b.decode("latin-1").splitlines()
                if l.strip().startswith("vertex")]
    n = struct.unpack("<I", b[80:84])[0]
    out = []
    for i in range(n):
        v = struct.unpack("<12f", b[84 + i * 50:84 + i * 50 + 48])
        out += [v[3:6], v[6:9], v[9:12]]
    return out


def fit_check(cli, fp_text, pnode, model_bytes, log):
    d = cli.fresh("fit")
    stp = d / f"{MODEL}.stp"
    stp.write_bytes(model_bytes)
    t = re.sub(r"\(model\s+\S+", f'(model "{stp.as_posix()}"', fp_text, count=1)
    t = re.sub(r"(\((?:footprint|module)\s+\S+\s+\(layer F\.Cu\))", r"\1 (at 100 100)", t, count=1)
    t = re.sub(r"(\(fp_text reference )\S+", r"\1J1", t, count=1)
    layers = ["0 F.Cu signal", "31 B.Cu signal", "35 F.Paste user", "37 F.SilkS user", "39 F.Mask user",
              "44 Edge.Cuts user", "47 F.CrtYd user", "49 F.Fab user"]
    board = ("(kicad_pcb (version 20211014) (generator pcbnew)\n  (general (thickness 1.6))\n  (paper \"A4\")\n"
             "  (layers\n" + "".join(f'    ({l.split()[0]} "{l.split()[1]}" {l.split()[2]})\n' for l in layers) +
             "  )\n  (setup (pad_to_mask_clearance 0))\n  (net 0 \"\")\n" + t.strip() + "\n"
             '  (gr_rect (start 85 90) (end 115 110) (layer "Edge.Cuts") (width 0.1) (fill none))\n)\n')
    pcb = d / "fit.kicad_pcb"
    pcb.write_text(board, encoding="utf-8", newline="\n")
    common = ["pcb", "export", "stl", "-f", "--no-board-body", "--user-origin", "100x100mm"]
    for name, extra in (("model.stl", ["--component-filter", "J1"]), ("pads.stl", ["--no-components", "--include-pads"])):
        rc, msg = cli.run(*common, *extra, "-o", d / name, pcb)
        if rc or not (d / name).exists():
            raise Fail(f"fit check: kicad-cli STL export failed ({rc}): {msg}")
    top = min(v[2] for v in _stl_vertices(d / "pads.stl"))
    P = [(x, -y, z - top) for x, y, z in _stl_vertices(d / "model.stl")]
    if not P:
        raise Fail("fit check: model produced no geometry (path or format not resolved)")
    xs, ys, zs = zip(*P)
    res = []
    pads = ikp.fp_pads(pnode)
    for p in pads:
        num, kind, x, y, w, h = p[0], p[1], p[3], p[4], p[6], p[7]
        if kind == "np_thru_hole":
            dia = p[8][1] if p[8] else w
            peg = [q for q in P if q[2] < -0.2 and abs(q[0] - x) < dia and abs(q[1] - y) < dia]
            if not peg:
                raise Fail(f"fit check: no model peg below the board at NPTH ({x}, {y})")
            cx = (min(q[0] for q in peg) + max(q[0] for q in peg)) / 2
            cy = (min(q[1] for q in peg) + max(q[1] for q in peg)) / 2
            ext = max(max(q[0] for q in peg) - min(q[0] for q in peg), max(q[1] for q in peg) - min(q[1] for q in peg))
            if abs(cx - x) > 0.05 or abs(cy - y) > 0.05 or ext >= dia:
                raise Fail(f"fit check: peg at ({cx:.3f}, {cy:.3f}) size {ext:.3f} vs hole ({x}, {y}) dia {dia}")
            res.append(f"peg centred ({cx:.3f}, {cy:.3f}) max {ext:.3f} mm in hole dia {dia} at ({x}, {y})")
        else:
            hw, hh = (w / 2, h / 2) if int(round(p[5])) % 180 == 0 else (h / 2, w / 2)
            tail = [q for q in P if abs(q[0] - x) <= hw and abs(q[1] - y) <= hh and -0.2 < q[2] < 0.4]
            if not tail:
                raise Fail(f"fit check: no lead tail over pad {num} at ({x}, {y})")
            cx = (min(q[0] for q in tail) + max(q[0] for q in tail)) / 2
            if abs(cx - x) > 0.05:
                raise Fail(f"fit check: lead tail over pad {num} centred at x={cx:.3f}, pad x={x}")
    smd = [p for p in pads if p[1] == "smd"]
    p1 = next(p for p in smd if p[0] in ("01", "1"))
    quads = {}
    for sx in (-1, 1):
        for sy in (-1, 1):
            quads[(sx, sy)] = sum(1 for q in P if q[0] * sx > 5.5 and q[1] * sy > 1.5 and q[2] > 0.3)
    empty = [k for k, v in quads.items() if v == 0]
    want = (1 if p1[3] > 0 else -1, 1 if p1[4] > 0 else -1)
    if empty != [want]:
        raise Fail(f"fit check: body polarity notch quadrants {empty} do not match pad 01 side {want}")
    lead_min = min(q[2] for q in P if abs(q[0]) < 4.3 and 1.3 < abs(q[1]) < 2.7)
    log.append(f"fit        KiCad 10 STL placement (rotate {ROTATE}): model bbox x {min(xs):.3f}..{max(xs):.3f}, "
               f"y {min(ys):.3f}..{max(ys):.3f}, z {min(zs):.3f}..{max(zs):.3f} mm above copper top")
    log.append(f"fit        {len(smd)}/{len(smd)} SMD pads have a lead tail centred on them; lowest lead point "
               f"{lead_min:.3f} mm; " + "; ".join(res))
    log.append(f"fit        body polarity notch only at the pad-01 end/odd-row corner (x{'+' if want[0] > 0 else '-'}, "
               f"y{'+' if want[1] > 0 else '-'}), matching the footprint pin-1 chamfer")


# ---------------------------------------------------------------------------
# Whole-library validation of a (staged or live) library root
# ---------------------------------------------------------------------------
def validate_root(cli, root: Path, modern_node, log, tag):
    L = ikp.Library(root)
    ok, msg = cli.sym_svg(L.ks_path, SYM)
    if not ok:
        raise Fail(f"[{tag}] whole .kicad_sym: export of {SYM} failed: {msg}")
    d = cli.fresh(f"{tag}_libup")
    cli.sym_upgrade(L.lib_path, d / "lib.kicad_sym")
    up = ikp.read_text(d / "lib.kicad_sym")
    names = ikp.ks_symbol_names(up)
    if names.count(SYM) != 1:
        raise Fail(f"[{tag}] upgraded .lib contains {SYM} {names.count(SYM)} times")
    s, _ = ikp.ks_block_span(up, SYM)
    lnode = ikp.parse_sexpr(up, up.index("(", s), single=True)
    errs, _ = ikp.compare_pins(ikp.sym_pins(modern_node), ikp.sym_pins(lnode), ".kicad_sym", ".lib")
    if errs:
        raise Fail(f"[{tag}] whole-library .lib pins differ: {errs[:5]}")
    d2 = cli.fresh(f"{tag}_prettyup")
    cli.fp_upgrade(L.pretty, d2 / "out.pretty")
    n_pretty = len(list((d2 / "out.pretty").glob("*.kicad_mod")))
    ok, msg = cli.fp_svg(L.pretty, FP)
    if not ok:
        raise Fail(f"[{tag}] whole .pretty: export of {FP} failed: {msg}")
    d3 = cli.fresh(f"{tag}_modup")
    cli.fp_upgrade(L.mod_path, d3 / "out.pretty")
    n_mod = len(list((d3 / "out.pretty").glob("*.kicad_mod")))
    mp = d3 / "out.pretty" / f"{FP}.kicad_mod"
    if not mp.exists():
        raise Fail(f"[{tag}] {FP} missing from upgraded .mod")
    mnode = ikp.parse_sexpr(ikp.read_text(mp), single=True)
    pnode = ikp.parse_sexpr(ikp.read_text(d2 / "out.pretty" / f"{FP}.kicad_mod"), single=True)
    errs = pad_diff(pnode, mnode, ".pretty", ".mod") + ikp.legacy_model_check(pnode, mnode)
    if errs:
        raise Fail(f"[{tag}] whole-library .mod vs .pretty: {errs[:5]}")
    pins = {p["number"] for p in ikp.sym_pins(modern_node)}
    pads = {p[0] for p in ikp.fp_pads(pnode) if p[1] == "smd"}
    other = sorted(p[0] for p in ikp.fp_pads(pnode) if p[1] != "smd")
    if pins != pads:
        raise Fail(f"[{tag}] pin/pad number mismatch: pins-only {sorted(pins - pads)}, pads-only {sorted(pads - pins)}")
    for t in (L.shapes / f"{MODEL}.stp", L.models3d / f"{MODEL}.step"):
        if not t.exists():
            raise Fail(f"[{tag}] missing model {rel(t)}")
    log.append(f"[{tag}] whole .kicad_sym loads ({len(L.ks_names)} symbols, {SYM} exports); .lib+.dcm upgrade "
               f"{len(names)} symbols ({SYM} pins == modern); .pretty {n_pretty} footprints ({FP} exports); "
               f".mod {n_mod} modules ({FP} pads/model == .pretty); $INDEX {len(L.mod_index)}")
    log.append(f"[{tag}] pin<->pad: {len(pins)}/{len(pins)} symbol pin numbers == SMD pad numbers; "
               f"unmatched non-electrical pads: {other} (NPTH)")
    return L


# ---------------------------------------------------------------------------
def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--apply", action="store_true", help="write the changes (backups in temp/_erm8_backup_<UTC>)")
    ap.add_argument("--kicad-cli", default=ikp.DEFAULT_CLI)
    a = ap.parse_args(argv)
    stamp = datetime.datetime.now(datetime.timezone.utc).strftime("%Y%m%dT%H%M%SZ")
    work = ikp.TEMP / "_import_work" / f"erm8_reconcile_{stamp}"
    work.mkdir(parents=True)
    log: list[str] = [f"work dir: {rel(work)}"]
    try:
        cli = ikp.Cli(a.kicad_cli, work)
        L = ikp.Library()
        before = {p: p.read_bytes() for p in (L.ks_path, L.lib_path, L.dcm_path, L.mod_path, L.pretty / f"{FP}.kicad_mod")}
        ks_new, mnode = plan_modern(L, cli, log)
        check_vendor_symbol(cli, mnode, log)
        lib_new = plan_legacy(L, cli, mnode, log)
        pretty_bytes, pnode, fp_text = plan_pretty(L, cli, log)
        mod_new = plan_mod(L, cli, pnode, log)
        models = plan_models(L, log)
        model_bytes = models[0][1] if models else (L.shapes / f"{MODEL}.stp").read_bytes()
        fit_check(cli, fp_text, pnode, model_bytes, log)
        writes = []
        if ks_new is not None:
            writes.append((L.ks_path, L.ks.encode(ks_new)))
        if lib_new is not None:
            writes.append((L.lib_path, L.lib.encode(lib_new)))
        if pretty_bytes is not None:
            writes.append((L.pretty / f"{FP}.kicad_mod", pretty_bytes))
        if mod_new is not None:
            writes.append((L.mod_path, L.mod.encode(mod_new)))
        writes += models
        # stage a full library copy with the changes and validate it as a whole
        stage = work / "stage"
        stage.mkdir()
        for p in (L.ks_path, L.lib_path, L.dcm_path, L.mod_path):
            shutil.copy2(p, stage / p.name)
        shutil.copytree(L.pretty, stage / L.pretty.name)
        for sub in (L.shapes, L.models3d):
            (stage / sub.name).mkdir()
            for t in (sub / f"{MODEL}.stp", sub / f"{MODEL}.step"):
                if t.exists():
                    shutil.copy2(t, stage / sub.name / t.name)
        for p, data in writes:
            (stage / p.relative_to(L.root)).write_bytes(data)
        validate_root(cli, stage, mnode, log, "staged")
        print("\n".join(log))
        if not writes:
            print("ERM8-010 already reconciled - no changes")
            return 0
        print("\nPlanned writes:")
        for p, data in writes:
            old = p.read_bytes() if p.exists() else b""
            print(f"  {rel(p)}: {len(old)} -> {len(data)} B, sha256 {sha(old)[:16] if old else '-'} -> {sha(data)[:16]}")
        if not a.apply:
            print("\nDRY RUN - nothing written. Re-run with --apply to write.")
            return 0
        for p, b in before.items():
            if p.read_bytes() != b:
                print(f"ABORT: {rel(p)} changed during the run", file=sys.stderr)
                return 3
        bdir = ikp.TEMP / f"_erm8_backup_{stamp}"
        manifest = []
        for p, data in writes:
            if p.exists():
                dst = bdir / p.relative_to(L.root)
                dst.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(p, dst)
                if dst.read_bytes() != p.read_bytes():
                    raise Fail(f"backup verification failed for {rel(p)}")
            manifest.append({"file": str(p.relative_to(L.root)), "sha256_before": sha(p.read_bytes()) if p.exists() else None,
                             "sha256_after": sha(data)})
        bdir.mkdir(parents=True, exist_ok=True)
        (bdir / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
        for p, data in writes:
            p.write_bytes(data)
            if p.read_bytes() != data:
                raise Fail(f"write verification failed for {rel(p)}")
        log2: list[str] = []
        validate_root(cli, ikp.LIB, mnode, log2, "live")
        print("\nAPPLIED. Backup: " + rel(bdir))
        print("\n".join(log2))
        return 0
    except (Fail, ikp.ConversionError, ikp.ImportFailure) as e:
        print("\n".join(log))
        print(f"\nFAIL: {e}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    sys.exit(main())
