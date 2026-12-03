#!/usr/bin/env python3
"""Repair load-breaking defects across the SamacSys_Parts KiCad library (see .copilot/agent-scripts/index.md).

Dry-run by default. With --validate (implied by --apply) the original and the repaired
library are staged in a temp dir and loaded with kicad-cli, giving before/after load
evidence per file. --apply then re-checks the hash of every file it will change, backs
each one up to <lib dir>/temp/_repair_backup_<UTC timestamp>/ (same relative paths)
and only then writes in place.

Repairs are located by content and name, never by line number. The script is
idempotent: on a repaired library it reports "no changes" and writes nothing.

  .kicad_sym  structural repair from repair_kicad_sym.py (unterminated strings,
              reversed / spliced symbol blocks, stray or missing root closers).
  .dcm        blank lines outside $CMP...$ENDCMP removed. KiCad's DOCLIB reader
              rejects them ("$CMP command expected"), and then the whole .lib fails.
  .pretty     leading UTF-8 BOM removed from *.kicad_mod. One BOM file stops kicad-cli
              loading the whole folder.
  .mod        scientific-notation numbers in drawing records (DS/DC/DA/DP/Dl) rewritten
              as the identical value in fixed notation; a corrupt duplicate $MODULE
              removed only when it equals an intact copy after normalisation (blank lines
              dropped, split record rejoined, $EndMODULE name restored); $EndLIBRARY
              moved to the end of the file when $MODULE blocks follow it.
  .lib        checked only; nothing is rewritten.
Sync gaps ('#DEF' lines, $INDEX gaps, missing entries) are reported, never fixed.
Anything unrecognised is reported as unresolved and blocks --apply.
"""
import argparse
import datetime
import decimal
import difflib
import hashlib
import json
import os
import re
import shutil
import sys
import tempfile

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import import_kicad_part as ikp  # noqa: E402  (s-expression parser + pad/graphics comparison)
import repair_kicad_sym as rks  # noqa: E402  (.kicad_sym structural repair + kicad-cli helpers)

DEFAULT_NAME = "SamacSys_Parts"
BOM = b"\xef\xbb\xbf"
SCI_RE = re.compile(r"[-+]?(?:\d+\.?\d*|\.\d+)[eE][-+]?\d+")
MOD_DRAW_RECORDS = {"DS", "DC", "DA", "DP", "Dl"}
BARE_RECORD_RE = re.compile(r"[A-Za-z][A-Za-z0-9]")


# --------------------------------------------------------------- helpers --

def sha256(data):
    return hashlib.sha256(data).hexdigest()


def decode(data):
    return data.decode("utf-8", "surrogateescape")


def encode(text):
    return text.encode("utf-8", "surrogateescape")


def split_lines(text):
    """Split on LF only, so CR (if any) stays inside its line and round-trips byte-exactly."""
    trailing = text.endswith("\n")
    lines = text.split("\n")
    return (lines[:-1] if trailing else lines), trailing


def join_lines(lines, trailing):
    return "\n".join(lines) + ("\n" if trailing else "")


def same_ending(line, ref):
    return line + "\r" if ref.endswith("\r") else line


# -------------------------------------------------------------------- .dcm --

def repair_dcm(text):
    lines, trailing = split_lines(text)
    drop, log, unresolved = set(), [], []
    in_cmp = False
    for i, raw in enumerate(lines):
        line = raw.rstrip("\r")
        if in_cmp:
            if line.startswith("$ENDCMP"):
                in_cmp = False
            elif not line.strip():
                unresolved.append({"type": "blank-line-inside-$CMP", "line": i + 1})
            continue
        if not line.strip():
            drop.add(i)
        elif line.startswith("$CMP"):
            in_cmp = True
        elif not (line.startswith("#") or (i == 0 and line.startswith("EESchema-DOCLIB"))):
            unresolved.append({"type": "unexpected-line-outside-$CMP", "line": i + 1, "text": line[:80]})
    if in_cmp:
        unresolved.append({"type": "unterminated-$CMP", "line": len(lines)})
    if drop:
        log.append({"type": "blank-lines-removed", "lines": sorted(i + 1 for i in drop)})
    return join_lines([l for i, l in enumerate(lines) if i not in drop], trailing), log, unresolved


# -------------------------------------------------------------------- .mod --

def mod_blocks(lines):
    """[(name, first index, last index)] per $MODULE...$EndMODULE, plus structural problems."""
    blocks, problems, cur = [], [], None
    for i, raw in enumerate(lines):
        line = raw.rstrip("\r")
        if line.startswith("$MODULE "):
            if cur:
                problems.append({"type": "module-not-closed", "module": cur[0], "line": cur[1] + 1})
            cur = (line[len("$MODULE "):].strip(), i)
        elif line.startswith("$EndMODULE"):
            if not cur:
                problems.append({"type": "orphan-$EndMODULE", "line": i + 1})
                continue
            end_name = line[len("$EndMODULE"):].strip()
            if end_name and end_name != cur[0]:
                problems.append({"type": "$EndMODULE-name-mismatch", "module": cur[0], "line": i + 1})
            blocks.append((cur[0], cur[1], i))
            cur = None
    if cur:
        problems.append({"type": "module-not-closed", "module": cur[0], "line": cur[1] + 1})
    return blocks, problems


def normalise_module(block, name):
    """Undo the corruption seen in the library: blank lines, a record split after its
    keyword, and an unnamed $EndMODULE. Intact blocks come back unchanged."""
    rows = [l.rstrip("\r") for l in block if l.strip()]
    out, j = [], 0
    while j < len(rows):
        if BARE_RECORD_RE.fullmatch(rows[j]) and j + 1 < len(rows) and rows[j + 1].startswith(" "):
            out.append(rows[j] + rows[j + 1])
            j += 2
        else:
            out.append(rows[j])
            j += 1
    if out and out[-1] == "$EndMODULE":
        out[-1] = "$EndMODULE " + name
    return out


def fixed_notation(token):
    value = decimal.Decimal(token)
    text = format(value, "f")
    if decimal.Decimal(text) != value:
        raise ValueError("fixed-notation rewrite changed the value of %s" % token)
    return text


def repair_mod(text):
    lines, trailing = split_lines(text)
    blocks, unresolved = mod_blocks(lines)
    repl, drop, append, log = {}, set(), [], []
    owner = {i: name for name, s, e in blocks for i in range(s, e + 1)}

    for i, raw in enumerate(lines):
        toks = raw.split(" ")
        if toks[0] not in MOD_DRAW_RECORDS:
            continue
        new = [fixed_notation(t) if SCI_RE.fullmatch(t) else t for t in toks]
        if new != toks:
            repl[i] = " ".join(new)
            log.append({"type": "sci-notation-to-fixed", "module": owner.get(i), "line": i + 1,
                        "before": raw, "after": repl[i]})

    groups = {}
    for b in blocks:
        groups.setdefault(b[0], []).append(b)
    for name, copies in groups.items():
        if len(copies) < 2:
            continue
        raws = [[l.rstrip("\r") for l in lines[s:e + 1]] for _, s, e in copies]
        norms = [normalise_module(lines[s:e + 1], name) for _, s, e in copies]
        intact = [n == r for n, r in zip(norms, raws)]
        spans = ["%d-%d" % (s + 1, e + 1) for _, s, e in copies]
        if any(intact) and all(n == norms[0] for n in norms):
            keep = intact.index(True)
            for k, (_, s, e) in enumerate(copies):
                if k == keep:
                    continue
                drop.update(range(s, e + 1))
                block = lines[s:e + 1]
                log.append({"type": "duplicate-module-removed", "module": name, "lines": spans[k],
                            "kept_lines": spans[keep], "removed_copy_intact": intact[k],
                            "identical_after_normalisation": True,
                            "removed_copy_defects": {
                                "blank_lines": sum(1 for l in block if not l.strip()),
                                "split_records": sum(1 for l in block if BARE_RECORD_RE.fullmatch(l.rstrip("\r"))),
                                "unnamed_EndMODULE": block[-1].rstrip("\r") == "$EndMODULE"}})
        else:
            unresolved.append({"type": "duplicate-module-not-identical", "module": name, "copies": spans,
                               "intact": intact})

    ends = [i for i, raw in enumerate(lines) if raw.rstrip("\r").strip() == "$EndLIBRARY"]
    after = [name for name, s, _ in blocks if ends and s > ends[0]]
    if after or len(ends) > 1:
        drop.update(ends)
        last = max(i for i in range(len(lines)) if i not in drop)
        append.append(same_ending("$EndLIBRARY", lines[last]))
        log.append({"type": "endlibrary-moved-to-eof", "from_lines": [i + 1 for i in ends],
                    "modules_that_followed_it": after})

    new = [repl.get(i, raw) for i, raw in enumerate(lines) if i not in drop] + append
    return join_lines(new, trailing), log, unresolved


def mod_report(text):
    """Report-only facts about the .mod (sync gaps, harmless oddities)."""
    lines, _ = split_lines(text)
    blocks, _ = mod_blocks(lines)
    names = [b[0] for b in blocks]
    index = ikp.mod_index(text)
    return {"modules": len(names), "unique_modules": len(set(names)),
            "not_in_$INDEX": sorted(set(names) - set(index)),
            "$INDEX_without_module": sorted(set(index) - set(names)),
            "$INDEX_duplicates": sorted({n for n in index if index.count(n) > 1}),
            "has_$EndLIBRARY": any(l.strip() == "$EndLIBRARY" for l in lines)}


# ------------------------------------------------------------- .lib / sync --

def lib_report(text):
    return {"DEF": len(re.findall(r"(?m)^DEF \S+", text)),
            "commented_DEF_lines": ["line %d: %s" % (text.count("\n", 0, m.start()) + 1, m.group(0).strip())
                                    for m in re.finditer(r"(?m)^#DEF \S+.*$", text)]}


# -------------------------------------------------------------- validation --

def count_files(path, ext):
    return len([f for f in os.listdir(path) if f.lower().endswith(ext)]) if os.path.isdir(path) else 0


def tail(msg, n=300):
    return msg[-n:] if msg else ""


def write_tree(root, files):
    for rel, data in files.items():
        path = os.path.join(root, rel)
        os.makedirs(os.path.dirname(path), exist_ok=True)
        with open(path, "wb") as fh:
            fh.write(data)


def single_module_file(header, name, block):
    return header + ["$INDEX", name, "$EndINDEX"] + block + ["$EndLIBRARY", ""]


def bisect_pretty(cli, pretty_dir, work):
    failing = []
    for f in sorted(os.listdir(pretty_dir)):
        if not f.lower().endswith(".kicad_mod"):
            continue
        one = os.path.join(work, os.path.splitext(f)[0] + ".pretty")
        os.makedirs(one)
        shutil.copyfile(os.path.join(pretty_dir, f), os.path.join(one, f))
        rc, msg = rks.run_cli(cli, ["fp", "upgrade", "-o", one + "_up.pretty", one])
        if rc != 0:
            failing.append({"file": f, "exit": rc, "message": tail(msg, 120)})
    return failing


def bisect_mod(cli, mod_text, work):
    lines, _ = split_lines(mod_text)
    blocks, _ = mod_blocks(lines)
    header = [l for l in lines[:lines.index("$INDEX")]] if "$INDEX" in lines else ["PCBNEW-LibModule-V1"]
    failing = []
    for k, (name, s, e) in enumerate(blocks):
        path = os.path.join(work, "m%03d.mod" % k)
        with open(path, "w", encoding="utf-8", newline="") as fh:
            fh.write("\n".join(single_module_file(header, name, lines[s:e + 1])))
        rc, msg = rks.run_cli(cli, ["fp", "upgrade", "-o", path + "_up.pretty", path])
        if rc != 0:
            failing.append({"module": name, "lines": "%d-%d" % (s + 1, e + 1), "exit": rc})
    return failing


def load_checks(cli, root, name, expect, bisect):
    """Load every format of a staged library with kicad-cli; returns (results, upgraded dirs)."""
    out = os.path.join(root, "_out")
    os.makedirs(out)
    res = {}
    svg = os.path.join(out, "sym_svg")
    os.makedirs(svg)
    rc, msg = rks.run_cli(cli, ["sym", "export", "svg", "-o", svg, os.path.join(root, name + ".kicad_sym")])
    res["kicad_sym"] = {"exit": rc, "svgs": count_files(svg, ".svg"), "message": tail(msg)}

    lib_up = os.path.join(out, "lib_up.kicad_sym")
    rc, msg = rks.run_cli(cli, ["sym", "upgrade", "-o", lib_up, os.path.join(root, name + ".lib")])
    syms = descs = 0
    if rc == 0 and os.path.isfile(lib_up):
        with open(lib_up, encoding="utf-8") as fh:
            up = fh.read()
        syms = len(re.findall(r'(?m)^\t\(symbol "', up))
        descs = len(re.findall(r'\(property "Description" "[^"]', up))
    res["lib_dcm"] = {"exit": rc, "symbols": syms, "with_description": descs, "message": tail(msg)}

    pretty_up = os.path.join(out, "pretty_up.pretty")
    rc, msg = rks.run_cli(cli, ["fp", "upgrade", "-o", pretty_up, os.path.join(root, name + ".pretty")])
    res["pretty"] = {"exit": rc, "footprints": count_files(pretty_up, ".kicad_mod"),
                     "expected": expect["pretty"], "message": tail(msg)}
    if bisect and (rc != 0 or res["pretty"]["footprints"] != expect["pretty"]):
        work = os.path.join(out, "bisect_pretty")
        os.makedirs(work)
        res["pretty"]["failing"] = bisect_pretty(cli, os.path.join(root, name + ".pretty"), work)

    mod_up = os.path.join(out, "mod_up.pretty")
    rc, msg = rks.run_cli(cli, ["fp", "upgrade", "-o", mod_up, os.path.join(root, name + ".mod")])
    res["mod"] = {"exit": rc, "footprints": count_files(mod_up, ".kicad_mod"),
                  "expected": expect["mod"], "message": tail(msg)}
    if bisect and (rc != 0 or res["mod"]["footprints"] != expect["mod"]):
        work = os.path.join(out, "bisect_mod")
        os.makedirs(work)
        with open(os.path.join(root, name + ".mod"), encoding="utf-8", newline="") as fh:
            res["mod"]["failing"] = bisect_mod(cli, fh.read(), work)
    return res, pretty_up, mod_up


def load_ok(res):
    return (res["kicad_sym"]["exit"] == 0 and res["lib_dcm"]["exit"] == 0
            and res["pretty"]["exit"] == 0 and res["pretty"]["footprints"] == res["pretty"]["expected"]
            and res["mod"]["exit"] == 0 and res["mod"]["footprints"] == res["mod"]["expected"])


def canon_pad(t):
    """Geometric pad identity: rotation of rotation-symmetric pads, roundrect vs rect (legacy
    has no roundrect) and silkscreen bits of the legacy pad layer mask are ignored."""
    num, typ, shape, x, y, rot, sx, sy, drill, layers = t
    shape = "rect" if shape == "roundrect" else shape
    if shape == "circle":
        rot = 0.0
    elif shape in ("rect", "oval"):
        rot = rot % (90 if sx == sy else 180)
    layers = tuple(l for l in layers if not l.endswith(".SilkS"))
    return (num, typ, shape, x, y, rot, sx, sy, drill, layers)


def fp_shape(path):
    with open(path, encoding="utf-8") as fh:
        fp = ikp.parse_sexpr(fh.read(), single=True)
    return sorted(map(canon_pad, ikp.fp_pads(fp))), ikp.fp_graphics(fp)


def compare_footprints(pretty_up, mod_up, focus):
    """Pads/graphics of .mod footprints vs .pretty footprints of the same name."""
    common = sorted(os.path.splitext(f)[0] for f in os.listdir(mod_up)
                    if f.endswith(".kicad_mod") and os.path.isfile(os.path.join(pretty_up, f)))
    result = {"compared": len(common), "focus": {}, "pad_mismatch": [], "graphics_mismatch": []}
    for n in common:
        p_pads, p_gfx = fp_shape(os.path.join(pretty_up, n + ".kicad_mod"))
        m_pads, m_gfx = fp_shape(os.path.join(mod_up, n + ".kicad_mod"))
        pads_ok = m_pads == p_pads
        gfx_ok = m_gfx == p_gfx
        if not pads_ok:
            result["pad_mismatch"].append(n)
        if not gfx_ok:
            result["graphics_mismatch"].append(n)
        if n in focus:
            result["focus"][n] = {"pads_match_pretty": pads_ok, "graphics_match_pretty": gfx_ok,
                                  "pads": len(m_pads)}
    for n in focus:
        result["focus"].setdefault(n, {"pads_match_pretty": None, "note": "no .pretty footprint of this name"})
    return result


# -------------------------------------------------------------------- main --

def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("--lib-dir", default=rks.LIB_DIR, help="library folder (default: repo src/Electronics/Library)")
    ap.add_argument("--name", default=DEFAULT_NAME, help="library base name (default: SamacSys_Parts)")
    ap.add_argument("--apply", action="store_true",
                    help="write in place after backing up to <lib dir>/temp/ (implies --validate)")
    ap.add_argument("--validate", action="store_true",
                    help="kicad-cli: load original and repaired copies of every format (temp dir)")
    ap.add_argument("--compare-lib", action="store_true",
                    help="also compare .kicad_sym pins/properties with the upgraded .lib (report only)")
    ap.add_argument("--kicad-cli", default=rks.DEFAULT_CLI)
    ap.add_argument("--output-dir", help="write repaired copies of the changed files here")
    ap.add_argument("--diff-dir", help="write a unified diff per changed text file here")
    ap.add_argument("--json", help="write the machine-readable report to this path")
    args = ap.parse_args(argv)
    if args.apply:
        args.validate = True

    lib_dir, name = os.path.abspath(args.lib_dir), args.name
    rel = {ext: name + ext for ext in (".kicad_sym", ".dcm", ".mod", ".lib")}
    pretty_rel = name + ".pretty"
    original = {}
    for r in rel.values():
        with open(os.path.join(lib_dir, r), "rb") as fh:
            original[r] = fh.read()
    for f in sorted(os.listdir(os.path.join(lib_dir, pretty_rel))):
        if f.lower().endswith(".kicad_mod"):
            with open(os.path.join(lib_dir, pretty_rel, f), "rb") as fh:
                original[pretty_rel + "/" + f] = fh.read()
    digests = {r: sha256(d) for r, d in original.items()}
    repaired = dict(original)
    report = {"library_dir": lib_dir, "files": {}, "unresolved": []}

    def record(r, log, unresolved, **extra):
        report["files"][r] = dict({"sha256_before": digests[r], "sha256_after": sha256(repaired[r]),
                                   "bytes_before": len(original[r]), "bytes_after": len(repaired[r]),
                                   "changed": repaired[r] != original[r], "repairs": log}, **extra)
        report["unresolved"] += [dict(u, file=r) for u in unresolved]

    ks = rel[".kicad_sym"]
    ks_text, ks_report, _, _, sym_names = rks.repair_text(
        decode(original[ks]), os.path.join(lib_dir, rel[".dcm"]))
    repaired[ks] = encode(ks_text)
    record(ks, ks_report["repairs"], ks_report["unresolved"] + [{"type": "remaining", "problem": p}
                                                               for p in ks_report["remaining_problems"]],
           structure=ks_report)

    dcm_text, dcm_log, dcm_unres = repair_dcm(decode(original[rel[".dcm"]]))
    repaired[rel[".dcm"]] = encode(dcm_text)
    record(rel[".dcm"], dcm_log, dcm_unres)

    for r in [k for k in original if k.startswith(pretty_rel + "/")]:
        if original[r].startswith(BOM):
            repaired[r] = original[r][len(BOM):]
            record(r, [{"type": "utf8-bom-removed", "bytes_removed": len(BOM),
                        "rest_byte_identical": repaired[r] == original[r][len(BOM):]}], [])

    mod_text, mod_log, mod_unres = repair_mod(decode(original[rel[".mod"]]))
    repaired[rel[".mod"]] = encode(mod_text)
    record(rel[".mod"], mod_log, mod_unres, report_only=mod_report(mod_text))

    record(rel[".lib"], [], [], report_only=lib_report(decode(original[rel[".lib"]])))

    changed = [r for r in original if repaired[r] != original[r]]
    report["changed_files"] = changed

    # ---------------------------------------------------------- printing --
    print("Library: %s" % lib_dir)
    print("== %s ==" % ks)
    rks.print_report(ks_report)
    print("== %s ==" % rel[".dcm"])
    for e in dcm_log:
        print("  - %s: lines %s" % (e["type"], ", ".join(map(str, e["lines"]))))
    print("== %s ==" % pretty_rel)
    boms = [r for r in changed if r.startswith(pretty_rel + "/")]
    print("  - utf8-bom-removed: %s" % (", ".join(os.path.basename(r) for r in boms) or "none"))
    print("== %s ==" % rel[".mod"])
    for e in mod_log:
        detail = ", ".join("%s=%s" % (k, v) for k, v in e.items() if k != "type")
        print("  - %s: %s" % (e["type"], detail))
    print("  report-only: %s" % json.dumps(report["files"][rel[".mod"]]["report_only"]))
    print("== %s (checked only) ==" % rel[".lib"])
    print("  report-only: %s" % json.dumps(report["files"][rel[".lib"]]["report_only"]))
    if report["unresolved"]:
        print("UNRESOLVED (%d):" % len(report["unresolved"]))
        for u in report["unresolved"]:
            print("  - " + json.dumps(u))
    print("Files changed: %s" % (", ".join(changed) or "none"))
    for r in changed:
        f = report["files"][r]
        print("  %s: %d -> %d bytes, sha256 %s -> %s" % (r, f["bytes_before"], f["bytes_after"],
                                                         f["sha256_before"][:12], f["sha256_after"][:12]))

    # -------------------------------------------------------- validation --
    ok = not report["unresolved"]
    if args.validate or args.compare_lib:
        if not os.path.isfile(args.kicad_cli):
            print("kicad-cli not found: %s" % args.kicad_cli)
            return 2
    if args.validate:
        mod_names = len({b[0] for b in mod_blocks(split_lines(mod_text)[0])[0]})
        expect = {"pretty": len([r for r in original if r.startswith(pretty_rel + "/")]), "mod": mod_names}
        with tempfile.TemporaryDirectory(prefix="repair_kicad_library_") as tmp:
            stage = {r.replace("/", os.sep): d for r, d in original.items()}
            write_tree(os.path.join(tmp, "before"), stage)
            before, _, _ = load_checks(args.kicad_cli, os.path.join(tmp, "before"), name, expect, bisect=bool(changed))
            write_tree(os.path.join(tmp, "after"), {r.replace("/", os.sep): d for r, d in repaired.items()})
            after, pretty_up, mod_up = load_checks(args.kicad_cli, os.path.join(tmp, "after"), name, expect, bisect=True)
            focus = sorted({e["module"] for e in mod_log if e.get("module")})
            fp_cmp = compare_footprints(pretty_up, mod_up, focus) if load_ok(after) else None
        per_symbol = rks.kicad_validate(args.kicad_cli, ks_text, sym_names, per_symbol=True)
        report["validation"] = {"before": before, "after": after, "kicad_sym_per_symbol": per_symbol,
                                "footprint_comparison": fp_cmp}
        for label, res in (("before", before), ("after", after)):
            print("kicad-cli %s repair:" % label)
            print("  .kicad_sym load: exit %s, %d SVGs" % (res["kicad_sym"]["exit"], res["kicad_sym"]["svgs"]))
            print("  .lib+.dcm upgrade: exit %s, %d symbols, %d with description"
                  % (res["lib_dcm"]["exit"], res["lib_dcm"]["symbols"], res["lib_dcm"]["with_description"]))
            for key, label2 in (("pretty", ".pretty folder"), ("mod", ".mod")):
                x = res[key]
                print("  %s upgrade: exit %s, %d/%d footprints" % (label2, x["exit"], x["footprints"], x["expected"]))
                for fl in x.get("failing", []):
                    print("    failing: %s" % json.dumps(fl))
        print("kicad-cli repaired .kicad_sym: library load exit %s; per-symbol export failures: %d"
              % (per_symbol["library_load"]["exit"], len(per_symbol["symbol_failures"])))
        for fl in per_symbol["symbol_failures"]:
            print("  - " + json.dumps(fl))
        if fp_cmp:
            print(".mod vs .pretty footprints compared: %d" % fp_cmp["compared"])
            for n, v in fp_cmp["focus"].items():
                print("  repaired module %s: %s" % (n, json.dumps(v)))
            print("  pre-existing pad mismatches (report only): %s" % (", ".join(fp_cmp["pad_mismatch"]) or "none"))
            print("  pre-existing graphics mismatches (report only): %d" % len(fp_cmp["graphics_mismatch"]))
        ok = ok and load_ok(after) and per_symbol["library_load"]["exit"] == 0 and not per_symbol["symbol_failures"]
    if args.compare_lib:
        with tempfile.TemporaryDirectory(prefix="repair_kicad_library_cmp_") as tmp:
            write_tree(tmp, {rel[".lib"]: repaired[rel[".lib"]], rel[".dcm"]: repaired[rel[".dcm"]]})
            c = rks.compare_with_lib(args.kicad_cli, ks_text, os.path.join(tmp, rel[".lib"]),
                                     os.path.join(tmp, rel[".dcm"]))
        report["lib_comparison"] = c
        rks.print_lib_comparison(c)

    # ------------------------------------------------------------ outputs --
    for path in (args.output_dir, args.diff_dir):
        if path:
            os.makedirs(path, exist_ok=True)
    if args.json and os.path.dirname(os.path.abspath(args.json)):
        os.makedirs(os.path.dirname(os.path.abspath(args.json)), exist_ok=True)
    if args.output_dir:
        write_tree(args.output_dir, {r.replace("/", os.sep): repaired[r] for r in changed})
    if args.diff_dir:
        for r in changed:
            if r.startswith(pretty_rel + "/"):
                continue
            a, _ = split_lines(decode(original[r]))
            b, _ = split_lines(decode(repaired[r]))
            with open(os.path.join(args.diff_dir, os.path.basename(r) + ".diff"), "w",
                      encoding="utf-8", newline="\n") as fh:
                fh.writelines(rks.unified_diff(a, b))
    if args.json:
        with open(args.json, "w", encoding="utf-8", newline="\n") as fh:
            json.dump(report, fh, indent=1)

    if not ok:
        print("RESULT: NOT CLEAN - nothing applied.")
        return 2
    if not changed:
        print("RESULT: library already clean - no changes.")
        return 0
    if not args.apply:
        print("RESULT: dry run - re-run with --apply to write (backups are made first).")
        return 0
    for r in changed:
        with open(os.path.join(lib_dir, r.replace("/", os.sep)), "rb") as fh:
            if sha256(fh.read()) != digests[r]:
                print("RESULT: %s changed on disk during the run - re-run before applying." % r)
                return 3
    stamp = datetime.datetime.now(datetime.timezone.utc).strftime("%Y%m%dT%H%M%SZ")
    backup_dir = os.path.join(lib_dir, "temp", "_repair_backup_" + stamp)
    os.makedirs(backup_dir, exist_ok=False)
    for r in changed:
        src = os.path.join(lib_dir, r.replace("/", os.sep))
        dst = os.path.join(backup_dir, r.replace("/", os.sep))
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        shutil.copy2(src, dst)
        with open(dst, "rb") as fh:
            if sha256(fh.read()) != digests[r]:
                print("RESULT: backup of %s does not match - nothing written." % r)
                return 2
    for r in changed:
        path = os.path.join(lib_dir, r.replace("/", os.sep))
        with open(path, "wb") as fh:
            fh.write(repaired[r])
        with open(path, "rb") as fh:
            if sha256(fh.read()) != sha256(repaired[r]):
                print("RESULT: write verification failed for %s (backup: %s)." % (r, backup_dir))
                return 2
        print("Written: %s" % r)
    print("Backup: %s" % backup_dir)
    print("RESULT: applied.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
