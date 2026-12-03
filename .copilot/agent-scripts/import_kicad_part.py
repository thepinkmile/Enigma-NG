#!/usr/bin/env python3
"""Import a vendor KiCad part (symbol, footprint, 3D model) into SamacSys_Parts.

Implements the NONARY library-import workflow (.copilot/directives/nonary.md):
STEP A extract, STEP B detect, STEP C check existing, STEP D/E apply only what
is missing, plus the Completeness Gate. Every part must end up in all four
library formats (.kicad_sym, .lib + .dcm, .pretty, .mod) with the 3D model in
both SamacSys_Parts.3dshapes/ (.stp) and 3D_Models/ (.step).

Modes:
  (default)      dry run - analyse, convert and validate in the git-ignored
                 temp/_import_work/ scratch area; no library file is touched.
  --apply        back up every library file to be modified, then insert.
  --check-notes  read-only audit of LIBRARY_NOTES.md and four-format sync.
  --retire       move the temp/ zip copies + extracted dirs to .recycle-bin/.

Stdlib only. Needs kicad-cli (KiCad 10 by default, override with --kicad-cli
or the KICAD_CLI environment variable).
"""
from __future__ import annotations

import argparse
import datetime as _dt
import hashlib
import math
import os
import re
import shutil
import subprocess
import sys
import zipfile
import zlib
from pathlib import Path

SCRIPT = Path(__file__).resolve()
REPO = SCRIPT.parents[2]
LIB = REPO / "src" / "Electronics" / "Library"
LIBNAME = "SamacSys_Parts"
TEMP = LIB / "temp"
RECYCLE = REPO / ".recycle-bin"
DEFAULT_CLI = os.environ.get("KICAD_CLI", r"C:\Program Files\KiCad\10.0\bin\kicad-cli.exe")
MIL = 0.0254
INCH = 25.4
MODEL_EXTS = (".stp", ".step")


class ConversionError(Exception):
    """Raised when something cannot be represented faithfully (fail loudly)."""


class ImportFailure(Exception):
    """Raised when the import must stop without writing anything."""


# --------------------------------------------------------------------------
# S-expression parsing
# --------------------------------------------------------------------------
class QStr(str):
    """A quoted string atom (distinguishes "hide" from hide)."""


class Node(list):
    """A parsed list with source span (start, end) in the parsed text."""

    start = 0
    end = 0


_TOKEN = re.compile(r'\s+|(\()|(\))|"((?:[^"\\]|\\.)*)"|([^\s()"]+)|(")', re.S)


def _unescape(s: str) -> str:
    return re.sub(r"\\(.)", lambda m: {"n": "\n", "t": "\t"}.get(m.group(1), m.group(1)), s)


class SexprError(ValueError):
    pass


def parse_sexpr(text: str, pos: int = 0, single: bool = False):
    """Parse text; returns list of top-level nodes (or the first one if single)."""
    stack: list[Node] = []
    top: list = []
    for m in _TOKEN.finditer(text, pos):
        if m.group(1):
            n = Node()
            n.start = m.start()
            stack.append(n)
        elif m.group(2):
            if not stack:
                raise SexprError(f"unbalanced ')' at line {text.count(chr(10), 0, m.start()) + 1}")
            n = stack.pop()
            n.end = m.end()
            if stack:
                stack[-1].append(n)
            else:
                top.append(n)
                if single:
                    return n
        elif m.group(3) is not None:
            (stack[-1] if stack else top).append(QStr(_unescape(m.group(3))))
        elif m.group(4):
            (stack[-1] if stack else top).append(m.group(4))
        elif m.group(5):
            raise SexprError(f"unterminated string at line {text.count(chr(10), 0, m.start()) + 1}")
    if stack:
        raise SexprError(f"{len(stack)} unclosed '(' (first opened at line "
                         f"{text.count(chr(10), 0, stack[0].start) + 1})")
    return top[0] if single and top else top


def is_node(x, key=None) -> bool:
    return isinstance(x, Node) and len(x) > 0 and (key is None or (type(x[0]) is str and x[0] == key))


def kids(n, key):
    return [c for c in n[1:] if is_node(c, key)]


def kid(n, key):
    for c in n[1:]:
        if is_node(c, key):
            return c
    return None


def flag(n, key) -> bool:
    """True when key is a bare atom, (key), or (key yes) inside n."""
    if n is None:
        return False
    for c in n[1:]:
        if type(c) is str and c == key:
            return True
        if is_node(c, key):
            return len(c) == 1 or c[1] in ("yes", "true")
    return False


def f(x) -> float:
    return float(x)


def fmt(v: float, nd: int = 6) -> str:
    s = f"{v:.{nd}f}".rstrip("0").rstrip(".")
    return "0" if s in ("-0", "") else s


def r4(v) -> float:
    v = round(float(v), 4)
    return 0.0 if v == 0 else v


def sha256(p: Path) -> str:
    return hashlib.sha256(p.read_bytes()).hexdigest()


# --------------------------------------------------------------------------
# Text file helpers (preserve encoding/BOM and line endings)
# --------------------------------------------------------------------------
class TextFile:
    def __init__(self, path: Path):
        self.path = path
        raw = path.read_bytes()
        self.bom = raw.startswith(b"\xef\xbb\xbf")
        body = raw[3:] if self.bom else raw
        self.eol = "\r\n" if body.count(b"\r\n") > body.count(b"\n") / 2 and b"\r\n" in body else "\n"
        self.text = body.decode("utf-8").replace("\r\n", "\n")

    def encode(self, text: str) -> bytes:
        data = text.replace("\n", self.eol).encode("utf-8")
        return (b"\xef\xbb\xbf" if self.bom else b"") + data


def read_text(path: Path) -> str:
    return TextFile(path).text


# --------------------------------------------------------------------------
# kicad-cli wrappers
# --------------------------------------------------------------------------
class Cli:
    def __init__(self, exe: str, work: Path):
        self.exe = exe
        self.work = work
        self.n = 0
        if not Path(exe).exists():
            raise ImportFailure(f"kicad-cli not found: {exe}")

    def fresh(self, tag: str) -> Path:
        self.n += 1
        d = self.work / f"{self.n:03d}_{re.sub(r'[^A-Za-z0-9_.-]', '_', tag)}"
        d.mkdir(parents=True, exist_ok=False)
        return d

    def run(self, *args) -> tuple[int, str]:
        r = subprocess.run([self.exe, *map(str, args)], capture_output=True, text=True,
                           encoding="utf-8", errors="replace")
        return r.returncode, (r.stdout + r.stderr).strip()

    def sym_upgrade(self, src: Path, dst: Path) -> None:
        rc, out = self.run("sym", "upgrade", "--force", src, "-o", dst)
        if rc or not dst.exists():
            raise ConversionError(f"kicad-cli sym upgrade failed for {src.name} (rc={rc}): {out}")

    def fp_upgrade(self, src: Path, out_dir: Path) -> None:
        rc, out = self.run("fp", "upgrade", "--force", src, "-o", out_dir)
        if rc or not out_dir.is_dir() or not any(out_dir.glob("*.kicad_mod")):
            raise ConversionError(f"kicad-cli fp upgrade failed for {src.name} (rc={rc}): {out}")

    def sym_svg(self, lib: Path, name: str) -> tuple[bool, str]:
        out = self.fresh(f"svg_{name}")
        rc, msg = self.run("sym", "export", "svg", "--symbol", name, "-o", out, lib)
        return (rc == 0 and any(out.glob("*.svg"))), msg

    def fp_svg(self, pretty: Path, name: str) -> tuple[bool, str]:
        out = self.fresh(f"fpsvg_{name}")
        rc, msg = self.run("fp", "export", "svg", "--footprint", name, "-o", out, pretty)
        return (rc == 0 and any(out.glob("*.svg"))), msg

# --------------------------------------------------------------------------
# Library text scanning (regex based: tolerant of damaged files)
# --------------------------------------------------------------------------
SYM_HEADER_DEFAULT = ('(kicad_symbol_lib\n\t(version 20251024)\n\t(generator "kicad_symbol_editor")\n'
                      '\t(generator_version "10.0")\n')
LIB_HEADER = "EESchema-LIBRARY Version 2.3\n#encoding utf-8\n"
DCM_HEADER = "EESchema-DOCLIB  Version 2.0\n#\n"
MOD_HEADER = "PCBNEW-LibModule-V1\n# encoding utf-8\nUnits mm\n"


def ks_symbol_names(text: str) -> list[str]:
    """Top-level symbol names in a .kicad_sym text (sub-symbols NAME_u_c excluded)."""
    names = re.findall(r'^[ \t]*\(symbol "((?:[^"\\]|\\.)*)"', text, re.M)
    s = set(names)
    out = []
    for n in names:
        m = re.fullmatch(r"(.*)_\d+_\d+", n)
        if m and m.group(1) in s:
            continue
        out.append(n)
    return out


def ks_block_span(text: str, name: str):
    """(start, end) of the balanced (symbol "name" ...) block, or None."""
    m = re.search(r'^[ \t]*\(symbol "' + re.escape(name) + r'"', text, re.M)
    if not m:
        return None
    open_at = text.index("(", m.start())
    node = parse_sexpr(text, open_at, single=True)
    line_start = text.rfind("\n", 0, open_at) + 1
    return line_start, node.end


def ks_header(text: str) -> str:
    m = re.search(r'^[ \t]*\(symbol "', text, re.M)
    return text[:m.start()] if m else SYM_HEADER_DEFAULT


def lib_defs(text: str) -> dict[str, str]:
    """name -> block text (preceding '#...' comment lines + DEF..ENDDEF + newline)."""
    out = {}
    lines = text.split("\n")
    i = 0
    while i < len(lines):
        if lines[i].startswith("DEF "):
            name = lines[i].split()[1]
            j = i
            while j > 0 and lines[j - 1].startswith("#") and lines[j - 1].strip() != "#" \
                    and not lines[j - 1].lower().startswith("#encoding"):
                j -= 1
            k = i
            while k < len(lines) and lines[k].strip() != "ENDDEF":
                k += 1
            out[name] = "\n".join(lines[j:k + 1]) + "\n"
            for al in lines[i:k]:
                if al.startswith("ALIAS "):
                    for a in al.split()[1:]:
                        out.setdefault(a, out[name])
            i = k
        i += 1
    return out


def dcm_cmps(text: str) -> dict[str, str]:
    return {m.group(1): m.group(0) for m in
            re.finditer(r"(?ms)^\$CMP (\S+)[ \t]*\n.*?^\$ENDCMP[ \t]*\n", text)}


def mod_index(text: str) -> list[str]:
    m = re.search(r"(?ms)^\$INDEX\s*\n(.*?)^\$EndINDEX", text)
    return [l.strip() for l in m.group(1).split("\n") if l.strip()] if m else []


def mod_modules(text: str) -> list[tuple[str, str, int]]:
    """[(name, block text, start offset)] for every $MODULE block."""
    return [(m.group(1).strip(), m.group(0), m.start()) for m in
            re.finditer(r"(?ms)^\$MODULE (.*?)\n.*?^\$EndMODULE[^\n]*\n", text)]


def single_lib(block: str) -> str:
    return LIB_HEADER + block + "#\n#End Library\n"


def single_dcm(block: str) -> str:
    return DCM_HEADER + block + "#\n#End Doc Library\n"


def single_mod(name: str, block: str) -> str:
    return MOD_HEADER + f"$INDEX\n{name}\n$EndINDEX\n" + block + "$EndLIBRARY\n"


def single_ks(header: str, block: str) -> str:
    return header + block.rstrip("\n") + "\n)\n"


# --------------------------------------------------------------------------
# Semantic models used for comparisons
# --------------------------------------------------------------------------
def _hidden(n) -> bool:
    return flag(n, "hide") or flag(kid(n, "effects"), "hide")


def sym_props(sym) -> dict[str, str]:
    return {str(p[1]): str(p[2]) for p in kids(sym, "property")}


def sym_units(sym):
    """Yield (unit, convert, subnode) for each sub-symbol."""
    base = str(sym[1])
    for sub in kids(sym, "symbol"):
        m = re.fullmatch(re.escape(base) + r"_(\d+)_(\d+)", str(sub[1]))
        if not m:
            raise ConversionError(f"unexpected sub-symbol name {sub[1]!r} in {base}")
        yield int(m.group(1)), int(m.group(2)), sub


def sym_pins(sym) -> list[dict]:
    pins = []
    for u, c, sub in sym_units(sym):
        for p in kids(sub, "pin"):
            at = kid(p, "at")
            pins.append(dict(unit=u, convert=c, etype=str(p[1]), shape=str(p[2]),
                             x=r4(at[1]), y=r4(at[2]), angle=int(round(f(at[3]) if len(at) > 3 else 0)) % 360,
                             length=r4(kid(p, "length")[1]), name=str(kid(p, "name")[1]),
                             number=str(kid(p, "number")[1]), hidden=flag(p, "hide")))
    if not any(p["unit"] > 1 for p in pins):
        for p in pins:
            p["unit"] = 1
    if not any(p["convert"] == 2 for p in pins):
        for p in pins:
            p["convert"] = 1
    return pins


def compare_pins(a: list[dict], b: list[dict], la: str, lb: str):
    """Return (errors, warnings). Errors: number/type/shape/position/orientation/length."""
    key = lambda p: (p["unit"], p["convert"], p["number"], p["etype"], p["shape"], p["x"], p["y"],
                     p["angle"], p["length"])
    errs, warns = [], []
    ka, kb = sorted(map(key, a)), sorted(map(key, b))
    if ka != kb:
        sa, sb = set(ka), set(kb)
        for k in sorted(sa - sb):
            errs.append(f"pin only in {la}: {k}")
        for k in sorted(sb - sa):
            errs.append(f"pin only in {lb}: {k}")
        if not errs:
            errs.append(f"pin multiset differs between {la} and {lb}")
    nb = {(p["unit"], p["convert"], p["number"]): p for p in b}
    for p in a:
        q = nb.get((p["unit"], p["convert"], p["number"]))
        if not q:
            continue
        na, nbn = p["name"] or "~", q["name"] or "~"
        if na != nbn:
            warns.append(f"pin {p['number']} name differs: {la} {na!r} vs {lb} {nbn!r}")
        if p["hidden"] != q["hidden"]:
            warns.append(f"pin {p['number']} hidden flag differs")
    return errs, warns


def sym_graphics(sym) -> list[tuple]:
    out = []
    for u, c, sub in sym_units(sym):
        for g in sub[1:]:
            if not is_node(g) or g[0] in ("pin", "unit_name"):
                continue
            k = g[0]
            if k == "rectangle":
                s, e = kid(g, "start"), kid(g, "end")
                xs, ys = sorted((r4(s[1]), r4(e[1]))), sorted((r4(s[2]), r4(e[2])))
                out.append(("rect", tuple(xs), tuple(ys)))
            elif k == "polyline":
                pts = tuple((r4(p[1]), r4(p[2])) for p in kids(kid(g, "pts"), "xy"))
                out.append(("poly", min(pts, pts[::-1])))
            elif k == "circle":
                cc = kid(g, "center")
                out.append(("circle", r4(cc[1]), r4(cc[2]), r4(kid(g, "radius")[1])))
            elif k == "arc":
                s, m, e = (kid(g, x) for x in ("start", "mid", "end"))
                ends = tuple(sorted(((r4(s[1]), r4(s[2])), (r4(e[1]), r4(e[2])))))
                out.append(("arc", ends, (round(f(m[1]), 1), round(f(m[2]), 1))))
            elif k == "text":
                at = kid(g, "at")
                out.append(("text", str(g[1]), r4(at[1]), r4(at[2])))
            else:
                out.append((k,))
    return sorted(out, key=repr)


def pad_layers(layers) -> tuple:
    s = set(map(str, layers))
    for grp in ("Cu", "Mask", "Paste", "SilkS"):
        if f"*.{grp}" in s:
            s.discard(f"*.{grp}")
            s |= {f"F.{grp}", f"B.{grp}"}
    return tuple(sorted(s))


def fp_pads(fp) -> list[tuple]:
    out = []
    for p in kids(fp, "pad"):
        at = kid(p, "at")
        size = kid(p, "size")
        dr = kid(p, "drill")
        drill = ()
        if dr is not None:
            vals = [r4(v) for v in dr[1:] if type(v) is str and v != "oval"]
            drill = ("oval" if "oval" in dr[1:] else "round", *vals)
            off = kid(dr, "offset")
            if off is not None:
                drill += ("off", r4(off[1]), r4(off[2]))
            if drill[0] == "round" and len(vals) == 1:
                drill = ("round", vals[0])
            if drill in (("round", 0.0),):
                drill = ()
        shape = str(p[3])
        out.append((str(p[1]), str(p[2]), shape, r4(at[1]), r4(at[2]),
                    r4((f(at[3]) if len(at) > 3 else 0) % 360), r4(size[1]), r4(size[2]), drill,
                    pad_layers(kid(p, "layers")[1:])))
    return sorted(out)


def compare_pads(a, b, la, lb, roundrect_is_rect=False):
    norm = (lambda t: t[:2] + ("rect" if t[2] == "roundrect" else t[2],) + t[3:]) if roundrect_is_rect else (lambda t: t)
    a2, b2 = sorted(map(norm, a)), sorted(map(norm, b))
    if a2 == b2:
        return []
    errs = [f"pad only in {la}: {t}" for t in a2 if t not in b2]
    errs += [f"pad only in {lb}: {t}" for t in b2 if t not in a2]
    return errs or [f"pad multiset differs between {la} and {lb}"]


def fp_models(fp) -> list[dict]:
    out = []
    for m in kids(fp, "model"):
        off = kid(m, "offset")
        at = kid(m, "at")
        if off is not None:
            xyz = [f(v) for v in kid(off, "xyz")[1:]]
        elif at is not None:
            xyz = [f(v) * INCH for v in kid(at, "xyz")[1:]]
        else:
            xyz = [0.0, 0.0, 0.0]
        sc = kid(m, "scale")
        ro = kid(m, "rotate")
        out.append(dict(path=str(m[1]), file=re.split(r"[\\/]", str(m[1]))[-1], offset_mm=xyz,
                        scale=[f(v) for v in kid(sc, "xyz")[1:]] if sc is not None else [1, 1, 1],
                        rotate=[f(v) for v in kid(ro, "xyz")[1:]] if ro is not None else [0, 0, 0],
                        hidden=flag(m, "hide")))
    return out


FAB_LAYERS = {"F.Fab", "B.Fab", "F.CrtYd", "B.CrtYd", "Dwgs.User"}


def fp_graphics(fp) -> list[tuple]:
    out = []
    lay = lambda g: "Dwgs.User" if str(kid(g, "layer")[1]) in FAB_LAYERS else str(kid(g, "layer")[1])
    pt = lambda n: (round(f(n[1]), 3) + 0.0, round(f(n[2]), 3) + 0.0)
    for g in fp[1:]:
        if not is_node(g):
            continue
        k = g[0]
        if k == "fp_line":
            out.append(("line", lay(g), tuple(sorted((pt(kid(g, "start")), pt(kid(g, "end")))))))
        elif k == "fp_rect":
            (x1, y1), (x2, y2) = pt(kid(g, "start")), pt(kid(g, "end"))
            for a, b in (((x1, y1), (x2, y1)), ((x2, y1), (x2, y2)), ((x2, y2), (x1, y2)), ((x1, y2), (x1, y1))):
                out.append(("line", lay(g), tuple(sorted((a, b)))))
        elif k == "fp_circle":
            c, e = pt(kid(g, "center")), pt(kid(g, "end"))
            out.append(("circle", lay(g), c, r4(math.dist(c, e))))
        elif k == "fp_arc":
            s, m, e = pt(kid(g, "start")), kid(g, "mid"), pt(kid(g, "end"))
            out.append(("arc", lay(g), tuple(sorted((s, e))), (round(f(m[1]), 2), round(f(m[2]), 2))))
        elif k == "fp_poly":
            out.append(("poly", lay(g), len(kids(kid(g, "pts"), "xy"))))
    return sorted(out, key=repr)

# --------------------------------------------------------------------------
# NEW -> LEGACY converters (input must already be kicad-cli-upgraded)
# --------------------------------------------------------------------------
ETYPE = {"input": "I", "output": "O", "bidirectional": "B", "tri_state": "T", "passive": "P",
         "unspecified": "U", "power_in": "W", "power_out": "w", "open_collector": "C",
         "open_emitter": "E", "no_connect": "N"}
PSHAPE = {"line": "", "inverted": "I", "clock": "C", "inverted_clock": "IC", "input_low": "L",
          "clock_low": "CL", "output_low": "V", "edge_clock_high": "F", "non_logic": "X"}
FILL = {"none": "N", "outline": "F", "background": "f"}
ORIENT = {0: "R", 90: "U", 180: "L", 270: "D"}


class Conv:
    def __init__(self, what: str):
        self.what = what
        self.warnings: list[str] = []

    def warn(self, msg):
        self.warnings.append(f"{self.what}: {msg}")

    def fail(self, msg):
        raise ConversionError(f"{self.what}: {msg}")

    def mil(self, v, label, strict=False) -> int:
        m = f(v) / MIL
        r = round(m)
        if abs(m - r) > 1e-3 and strict:
            self.fail(f"{label} {v} mm is off the 1-mil legacy grid")
        if abs(m - r) > 0.05:
            self.warn(f"{label} {v} mm rounded to {r} mil")
        return int(r)


def _font(n):
    eff = kid(n, "effects")
    font = kid(eff, "font") if eff is not None else None
    size = f(kid(font, "size")[1]) if font is not None and kid(font, "size") is not None else 1.27
    hj, vj = "C", "C"
    j = kid(eff, "justify") if eff is not None else None
    if j is not None:
        for a in j[1:]:
            hj = {"left": "L", "right": "R"}.get(a, hj)
            vj = {"top": "T", "bottom": "B"}.get(a, vj)
    return size, hj, vj, flag(font, "italic"), flag(font, "bold")


def _lq(s: str) -> str:
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'


def symbol_to_legacy(sym, name: str | None = None):
    """Return (lib_block, dcm_block, warnings) for an upgraded (symbol ...) node."""
    name = name or str(sym[1])
    cv = Conv(f"symbol {name}")
    if kid(sym, "extends") is not None:
        cv.fail("derived symbols (extends) are not supported")
    if re.search(r"\s", name):
        cv.fail("symbol name contains whitespace")
    props = {str(p[1]): p for p in kids(sym, "property")}
    for req in ("Reference", "Value"):
        if req not in props:
            cv.fail(f"missing {req} property")
    pn = kid(sym, "pin_names")
    offset = f(kid(pn, "offset")[1]) if pn is not None and kid(pn, "offset") is not None else 0.508
    show_names = not flag(pn, "hide")
    show_nums = not flag(kid(sym, "pin_numbers"), "hide")
    for k in ("in_bom", "on_board"):
        n = kid(sym, k)
        if n is not None and len(n) > 1 and n[1] == "no":
            cv.warn(f"({k} no) cannot be expressed in legacy .lib")
    units = max([u for u, _, _ in sym_units(sym)] + [1])
    locked = "L" if (flag(sym, "units_locked") or flag(sym, "unit_locked")) else "F"
    power = "P" if flag(sym, "power") else "N"
    ref = str(props["Reference"][2])
    lines = [f"DEF {name} {ref} 0 {cv.mil(offset, 'pin name offset')} {'Y' if show_nums else 'N'} "
             f"{'Y' if show_names else 'N'} {units} {locked} {power}"]
    std = ["Reference", "Value", "Footprint", "Datasheet"]
    skip = {"Description", "ki_keywords", "ki_fp_filters", "ki_description", "ki_locked"}
    extra = [k for k in props if k not in std and k not in skip]
    for idx, key in enumerate(std + extra):
        p = props.get(key)
        if p is None:
            lines.append(f'F{idx} "" 0 0 50 H I C CNN')
            continue
        at = kid(p, "at")
        size, hj, vj, it, bd = _font(p)
        ang = int(round(f(at[3]))) % 180 if len(at) > 3 else 0
        val = str(p[2])
        if key == "Value":
            val = str(p[2])
        s = (f"F{idx} {_lq(val)} {cv.mil(at[1], key + ' x')} {cv.mil(at[2], key + ' y')} "
             f"{cv.mil(size, key + ' size')} {'V' if ang == 90 else 'H'} {'I' if _hidden(p) else 'V'} "
             f"{hj} {vj}{'I' if it else 'N'}{'B' if bd else 'N'}")
        if idx >= 4:
            s += f" {_lq(key)}"
        lines.append(s)
    fpf = props.get("ki_fp_filters")
    if fpf is not None and str(fpf[2]).strip():
        lines.append("$FPLIST")
        lines += [f" {x}" for x in str(fpf[2]).split()]
        lines.append("$ENDFPLIST")
    lines.append("DRAW")
    gfx, pins = [], []
    for u, c, sub in sym_units(sym):
        for g in sub[1:]:
            if not is_node(g):
                continue
            k = g[0]
            if k == "unit_name":
                cv.warn("unit names are dropped in legacy .lib")
                continue
            if k == "pin":
                pins.append(_pin_line(cv, g, u, c))
                continue
            w = cv.mil(kid(kid(g, "stroke"), "width")[1], "stroke width") if kid(g, "stroke") is not None else 0
            st = kid(kid(g, "stroke"), "type") if kid(g, "stroke") is not None else None
            if st is not None and str(st[1]) not in ("default", "solid"):
                cv.warn(f"stroke type {st[1]} becomes solid in legacy")
            fill = "N"
            if kid(g, "fill") is not None:
                ft = str(kid(kid(g, "fill"), "type")[1])
                if ft not in FILL:
                    cv.fail(f"fill type {ft!r} not supported in legacy")
                fill = FILL[ft]
            if k == "rectangle":
                s, e = kid(g, "start"), kid(g, "end")
                gfx.append(f"S {cv.mil(s[1], 'rect')} {cv.mil(s[2], 'rect')} {cv.mil(e[1], 'rect')} "
                           f"{cv.mil(e[2], 'rect')} {u} {c} {w} {fill}")
            elif k == "polyline":
                pts = kids(kid(g, "pts"), "xy")
                xy = " ".join(f"{cv.mil(p[1], 'poly')} {cv.mil(p[2], 'poly')}" for p in pts)
                gfx.append(f"P {len(pts)} {u} {c} {w} {xy} {fill}")
            elif k == "circle":
                cc = kid(g, "center")
                gfx.append(f"C {cv.mil(cc[1], 'circle')} {cv.mil(cc[2], 'circle')} "
                           f"{cv.mil(kid(g, 'radius')[1], 'radius')} {u} {c} {w} {fill}")
            elif k == "arc":
                gfx.append(_sym_arc(cv, g, u, c, w, fill))
            elif k == "text":
                at = kid(g, "at")
                size, hj, vj, it, bd = _font(g)
                txt = str(g[1])
                if re.search(r'[\s"]', txt):
                    txt = '"' + txt.replace('"', "''") + '"'
                ang = int(round(f(at[3]))) if len(at) > 3 else 0
                gfx.append(f"T {ang} {cv.mil(at[1], 'text')} {cv.mil(at[2], 'text')} {cv.mil(size, 'text size')} "
                           f"{1 if _hidden(g) else 0} {u} {c} {txt} {'Italic' if it else 'Normal'} "
                           f"{1 if bd else 0} {hj} {vj}")
            else:
                cv.fail(f"graphic item ({k} ...) is not supported in legacy .lib")
    lines += pins + gfx + ["ENDDRAW", "ENDDEF"]
    lib_block = "\n".join(lines) + "\n"
    desc = str(props["Description"][2]) if "Description" in props else ""
    kw = str(props["ki_keywords"][2]) if "ki_keywords" in props else ""
    ds = str(props["Datasheet"][2]) if "Datasheet" in props else ""
    dcm = [f"$CMP {name}"]
    if desc:
        dcm.append(f"D {desc}")
    dcm.append(f"K {kw}".rstrip() if kw else "K")
    if ds and ds != "~":
        dcm.append(f"F {ds}")
    dcm.append("$ENDCMP")
    return lib_block, "\n".join(dcm) + "\n", cv.warnings


def _pin_line(cv: Conv, p, u, c) -> str:
    etype, shape = str(p[1]), str(p[2])
    if etype not in ETYPE:
        cv.fail(f"pin electrical type {etype!r} not supported in legacy")
    if shape not in PSHAPE:
        cv.fail(f"pin shape {shape!r} not supported in legacy")
    if kid(p, "alternate") is not None:
        cv.fail("pin alternates are not supported in legacy")
    at = kid(p, "at")
    ang = int(round(f(at[3]) if len(at) > 3 else 0)) % 360
    if ang not in ORIENT:
        cv.fail(f"pin angle {ang} not supported")
    name_n, num_n = kid(p, "name"), kid(p, "number")
    name, num = str(name_n[1]) or "~", str(num_n[1])
    if re.search(r"\s", name) or re.search(r"\s", num) or not num:
        cv.fail(f"pin name/number {name!r}/{num!r} cannot be written to legacy")
    sz_name, sz_num = _font(name_n)[0], _font(num_n)[0]
    shp = ("N" if flag(p, "hide") else "") + PSHAPE[shape]
    s = (f"X {name} {num} {cv.mil(at[1], 'pin x', True)} {cv.mil(at[2], 'pin y', True)} "
         f"{cv.mil(kid(p, 'length')[1], 'pin length', True)} {ORIENT[ang]} {cv.mil(sz_num, 'pin num size')} "
         f"{cv.mil(sz_name, 'pin name size')} {u} {c} {ETYPE[etype]}")
    return s + (f" {shp}" if shp else "")


def circumcenter(s, m, e):
    (ax, ay), (bx, by), (cx, cy) = s, m, e
    d = 2 * (ax * (by - cy) + bx * (cy - ay) + cx * (ay - by))
    if abs(d) < 1e-12:
        raise ConversionError("degenerate (collinear) arc")
    ux = ((ax * ax + ay * ay) * (by - cy) + (bx * bx + by * by) * (cy - ay) + (cx * cx + cy * cy) * (ay - by)) / d
    uy = ((ax * ax + ay * ay) * (cx - bx) + (bx * bx + by * by) * (ax - cx) + (cx * cx + cy * cy) * (bx - ax)) / d
    return ux, uy


def _ccw_sweep(c, s, m, e):
    """Sweep (deg) going CCW (maths sense, Y-up) from s to e, and whether that path contains m."""
    a = lambda p: math.degrees(math.atan2(p[1] - c[1], p[0] - c[0]))
    sw = (a(e) - a(s)) % 360
    sm = (a(m) - a(s)) % 360
    return sw, sm < sw


def _sym_arc(cv: Conv, g, u, c, w, fill) -> str:
    s, m, e = ((f(n[1]), f(n[2])) for n in (kid(g, "start"), kid(g, "mid"), kid(g, "end")))
    cc = circumcenter(s, m, e)
    sw, through = _ccw_sweep(cc, s, m, e)
    if not through:
        s, e = e, s
        sw = 360 - sw
    r = math.dist(cc, s)
    if sw > 180.0001:
        # Legacy readers swap start/end when the angle span exceeds 180 deg, so split in two.
        if fill != "N":
            cv.fail("filled arcs sweeping more than 180 degrees are not representable in legacy .lib")
        a = math.atan2(s[1] - cc[1], s[0] - cc[0]) + math.radians(sw / 2)
        pm = (cc[0] + r * math.cos(a), cc[1] + r * math.sin(a))
        cv.warn(f"arc sweeping {sw:.1f} deg split into two legacy arcs")
        return "\n".join(_legacy_arc(cv, cc, r, p, q, u, c, w, fill) for p, q in ((s, pm), (pm, e)))
    return _legacy_arc(cv, cc, r, s, e, u, c, w, fill)


def _legacy_arc(cv: Conv, cc, r, s, e, u, c, w, fill) -> str:
    t1 = int(round(math.degrees(math.atan2(s[1] - cc[1], s[0] - cc[0])) * 10))
    t2 = int(round(math.degrees(math.atan2(e[1] - cc[1], e[0] - cc[0])) * 10))
    M = lambda v, lab: cv.mil(v, lab)
    return (f"A {M(cc[0], 'arc centre')} {M(cc[1], 'arc centre')} {M(r, 'arc radius')} {t1} {t2} {u} {c} {w} "
            f"{fill} {M(s[0], 'arc start')} {M(s[1], 'arc start')} {M(e[0], 'arc end')} {M(e[1], 'arc end')}")


LAYER_NUM = {"B.Cu": 0, "F.Cu": 15, "B.Adhes": 16, "F.Adhes": 17, "B.Paste": 18, "F.Paste": 19,
             "B.SilkS": 20, "F.SilkS": 21, "B.Mask": 22, "F.Mask": 23, "Dwgs.User": 24, "Cmts.User": 25,
             "Eco1.User": 26, "Eco2.User": 27, "Edge.Cuts": 28,
             # Fab/courtyard have no legacy layer; SamacSys legacy output uses Dwgs.User (24).
             "F.Fab": 24, "B.Fab": 24, "F.CrtYd": 24, "B.CrtYd": 24}
PAD_TYPE = {"smd": "SMD", "thru_hole": "STD", "np_thru_hole": "HOLE", "connect": "CONN"}
PAD_SHAPE = {"rect": "R", "circle": "C", "oval": "O"}
DA_SIGN = 1  # legacy DA angle sign relative to the start->end sweep in file (Y-down) coords


def _mask(cv: Conv, layers) -> str:
    bits = 0
    for l in map(str, layers):
        if l == "*.Cu":
            bits |= 0xFFFF
        elif l.startswith("*."):
            side = l[2:]
            if f"F.{side}" not in LAYER_NUM:
                cv.fail(f"pad layer {l} not supported")
            bits |= (1 << LAYER_NUM[f"F.{side}"]) | (1 << LAYER_NUM[f"B.{side}"])
        elif re.fullmatch(r"In\d+\.Cu", l):
            bits |= 1 << (15 - int(l[2:-3]))
        elif l in LAYER_NUM and LAYER_NUM[l] < 24:
            bits |= 1 << LAYER_NUM[l]
        else:
            cv.fail(f"pad layer {l} not supported in legacy .mod")
    return f"{bits:08X}"


def _layer(cv: Conv, n) -> int:
    l = str(kid(n, "layer")[1])
    if l not in LAYER_NUM:
        cv.fail(f"layer {l} not supported in legacy .mod")
    return LAYER_NUM[l]


def _width(n) -> float:
    st = kid(n, "stroke")
    if st is not None:
        return f(kid(st, "width")[1])
    w = kid(n, "width")
    return f(w[1]) if w is not None else 0.0


def _filled(n) -> bool:
    fl = kid(n, "fill")
    return fl is not None and len(fl) > 1 and str(fl[1]) in ("yes", "solid")


FP_IGNORE = {"version", "generator", "generator_version", "layer", "uuid", "tstamp", "tedit", "embedded_fonts",
             "descr", "tags", "attr", "property", "fp_text", "fp_line", "fp_rect", "fp_circle", "fp_arc",
             "fp_poly", "pad", "model", "solder_mask_margin", "solder_paste_margin", "solder_paste_ratio",
             "solder_paste_margin_ratio", "clearance", "zone_connect", "autoplace_cost90", "autoplace_cost180",
             "sheetname", "sheetfile", "path", "duplicate_pad_numbers_are_jumpers"}
PAD_IGNORE = {"at", "size", "drill", "layers", "uuid", "tstamp", "net", "pinfunction", "pintype",
              "remove_unused_layers", "keep_end_layers", "thermal_bridge_angle", "roundrect_rratio",
              "solder_mask_margin", "solder_paste_margin", "solder_paste_margin_ratio", "clearance",
              "zone_connect", "thermal_width", "thermal_gap", "die_length", "teardrops", "property"}


def footprint_to_legacy(fp, name: str | None = None, model_dir: str = f"{LIBNAME}.3dshapes"):
    """Return ($MODULE block, warnings) for an upgraded (footprint ...) node."""
    name = name or str(fp[1])
    cv = Conv(f"footprint {name}")
    if re.search(r"\s", name):
        cv.fail("footprint name contains whitespace")
    for c in fp[1:]:
        if is_node(c) and c[0] not in FP_IGNORE:
            cv.fail(f"({c[0]} ...) is not supported in legacy .mod")
    attr = kid(fp, "attr")
    at_kind = "STD"
    if attr is not None:
        if "smd" in attr[1:]:
            at_kind = "SMD"
        for a in attr[1:]:
            if a not in ("smd", "through_hole"):
                cv.warn(f"footprint attribute {a} cannot be expressed in legacy")
    descr = kid(fp, "descr")
    tags = kid(fp, "tags")
    props = {str(p[1]): p for p in kids(fp, "property")}
    if descr is None and "Description" in props:
        descr = ["descr", props["Description"][2]]
    stamp = f"{zlib.crc32(name.encode()) & 0xFFFFFFFF:08x}"
    L = [f"$MODULE {name}", f"Po 0 0 0 15 {stamp} 00000000 ~~", f"Li {name}",
         f"Cd {str(descr[1]) if descr is not None else ''}".rstrip(),
         f"Kw {str(tags[1]) if tags is not None else ''}".rstrip(), "Sc 0", f"At {at_kind}", "AR ", "Op 0 0 0"]
    for key, tag in (("solder_mask_margin", ".SolderMask"), ("solder_paste_margin", ".SolderPaste"),
                     ("solder_paste_ratio", ".SolderPasteRatio"), ("solder_paste_margin_ratio", ".SolderPasteRatio"),
                     ("clearance", ".LocalClearance"), ("zone_connect", ".ZoneConnection")):
        n = kid(fp, key)
        if n is not None:
            L.append(f"{tag} {n[1]}")
    texts = []
    for key, num in (("Reference", 0), ("Value", 1)):
        p = props.get(key)
        if p is None:
            ft = [t for t in kids(fp, "fp_text") if t[1] == key.lower()]
            p = ft[0] if ft else None
            if p is not None:
                p = Node(["property", key, *p[2:]])
        if p is None:
            cv.fail(f"missing {key} text")
        texts.append(_fp_text(cv, f"T{num}", p, str(p[2])))
    for p in props.values():
        if str(p[1]) not in ("Reference", "Value", "Footprint", "Datasheet", "Description") and not _hidden(p):
            cv.warn(f"visible property {p[1]!r} dropped (legacy has no user properties)")
    for t in kids(fp, "fp_text"):
        if t[1] == "user":
            texts.append(_fp_text(cv, "T2", t, str(t[2])))
        elif t[1] not in ("reference", "value"):
            cv.fail(f"fp_text kind {t[1]} not supported")
    L += texts
    P = lambda n: (fmt(f(n[1])), fmt(f(n[2])))
    for g in fp[1:]:
        if not is_node(g):
            continue
        k = g[0]
        if k in ("fp_line", "fp_rect", "fp_circle", "fp_arc", "fp_poly"):
            lay = _layer(cv, g)
            w = fmt(_width(g))
        if k == "fp_line":
            (x1, y1), (x2, y2) = P(kid(g, "start")), P(kid(g, "end"))
            L.append(f"DS {x1} {y1} {x2} {y2} {w} {lay}")
        elif k == "fp_rect":
            (x1, y1), (x2, y2) = P(kid(g, "start")), P(kid(g, "end"))
            if _filled(g):
                L.append(f"DP 0 0 0 0 4 {w} {lay}")
                L += [f"Dl {x} {y}" for x, y in ((x1, y1), (x2, y1), (x2, y2), (x1, y2))]
            else:
                for a, b in (((x1, y1), (x2, y1)), ((x2, y1), (x2, y2)), ((x2, y2), (x1, y2)), ((x1, y2), (x1, y1))):
                    L.append(f"DS {a[0]} {a[1]} {b[0]} {b[1]} {w} {lay}")
        elif k == "fp_circle":
            if _filled(g):
                cv.fail("filled circles are not supported in legacy .mod")
            (cx, cy), (ex, ey) = P(kid(g, "center")), P(kid(g, "end"))
            L.append(f"DC {cx} {cy} {ex} {ey} {w} {lay}")
        elif k == "fp_arc":
            s, m, e = ((f(n[1]), f(n[2])) for n in (kid(g, "start"), kid(g, "mid"), kid(g, "end")))
            cc = circumcenter(s, m, e)
            sw, through = _ccw_sweep(cc, s, m, e)
            sweep = sw if through else -(360 - sw)
            L.append(f"DA {fmt(cc[0])} {fmt(cc[1])} {fmt(s[0])} {fmt(s[1])} {int(round(DA_SIGN * sweep * 10))} {w} {lay}")
        elif k == "fp_poly":
            pts = kids(kid(g, "pts"), "xy")
            if kids(kid(g, "pts"), "arc"):
                cv.fail("polygon arcs are not supported in legacy .mod")
            L.append(f"DP 0 0 0 0 {len(pts)} {w} {lay}")
            L += [f"Dl {fmt(f(p[1]))} {fmt(f(p[2]))}" for p in pts]
            if not _filled(g):
                cv.warn("unfilled polygon becomes filled in legacy .mod")
    for p in kids(fp, "pad"):
        L += _pad_lines(cv, p)
    for m in fp_models(fp):
        if m["hidden"]:
            cv.warn(f"model {m['file']} hidden flag dropped")
        of = " ".join(f"{v / INCH:.15g}" for v in m["offset_mm"])
        L += ["$SHAPE3D", f'Na "{model_dir}/{m["file"]}"', "Sc " + " ".join(fmt(v) for v in m["scale"]),
              f"Of {of}", "Ro " + " ".join(fmt(v) for v in m["rotate"]), "$EndSHAPE3D"]
    L.append(f"$EndMODULE {name}")
    return "\n".join(L) + "\n", cv.warnings


def _fp_text(cv: Conv, tag, n, text) -> str:
    at = kid(n, "at")
    eff = kid(n, "effects")
    font = kid(eff, "font") if eff is not None else None
    size = kid(font, "size") if font is not None else None
    h, w = (f(size[1]), f(size[2])) if size is not None else (1.0, 1.0)
    th = kid(font, "thickness") if font is not None else None
    thick = f(th[1]) if th is not None else round(h * 0.15, 4)
    ang = int(round((f(at[3]) if len(at) > 3 else 0) * 10))
    mirror = "M" if flag(kid(eff, "justify") if eff is not None else None, "mirror") else "N"
    it = "I" if flag(font, "italic") else "N"
    return (f"{tag} {fmt(f(at[1]))} {fmt(f(at[2]))} {fmt(h)} {fmt(w)} {ang} {fmt(thick)} {mirror} "
            f"{'I' if _hidden(n) else 'V'} {_layer(cv, n)} {it} \"{text}\"")


def _pad_lines(cv: Conv, p) -> list[str]:
    num, ptype, shape = str(p[1]), str(p[2]), str(p[3])
    if ptype not in PAD_TYPE:
        cv.fail(f"pad type {ptype} not supported")
    if shape == "roundrect":
        cv.warn(f"pad {num!r}: roundrect written as rect (legacy has no roundrect)")
        sh = "R"
    elif shape in PAD_SHAPE:
        sh = PAD_SHAPE[shape]
    else:
        cv.fail(f"pad {num!r}: shape {shape} not supported in legacy .mod")
    for c in p[4:]:
        if is_node(c) and c[0] not in PAD_IGNORE:
            cv.fail(f"pad {num!r}: ({c[0]} ...) not supported in legacy .mod")
    at, size = kid(p, "at"), kid(p, "size")
    ang = int(round((f(at[3]) if len(at) > 3 else 0) * 10))
    L = ["$PAD", f"Po {fmt(f(at[1]))} {fmt(f(at[2]))}",
         f'Sh "{num}" {sh} {fmt(f(size[1]))} {fmt(f(size[2]))} 0 0 {ang}']
    dr = kid(p, "drill")
    if dr is not None:
        vals = [f(v) for v in dr[1:] if type(v) is str and v != "oval"]
        off = kid(dr, "offset")
        ox, oy = (fmt(f(off[1])), fmt(f(off[2]))) if off is not None else ("0", "0")
        if "oval" in dr[1:]:
            dx, dy = vals[0], vals[1] if len(vals) > 1 else vals[0]
            L.append(f"Dr {fmt(min(dx, dy))} {ox} {oy} O {fmt(dx)} {fmt(dy)}")
        elif vals:
            L.append(f"Dr {fmt(vals[0])} {ox} {oy}")
    L.append(f"At {PAD_TYPE[ptype]} N {_mask(cv, kid(p, 'layers')[1:])}")
    L.append('Ne 0 ""')
    for key, tag in (("solder_mask_margin", ".SolderMask"), ("solder_paste_margin", ".SolderPaste"),
                     ("solder_paste_margin_ratio", ".SolderPasteRatio"), ("clearance", ".LocalClearance"),
                     ("zone_connect", ".ZoneConnection"), ("thermal_width", ".ThermalWidth"),
                     ("thermal_gap", ".ThermalGap"), ("die_length", "Le")):
        n = kid(p, key)
        if n is not None:
            L.append(f"{tag} {n[1]}")
    L.append("$EndPAD")
    return L

# --------------------------------------------------------------------------
# Isolated upgrade/load helpers (each uses a fresh work dir; nothing deleted)
# --------------------------------------------------------------------------
def load_upgraded_symbol(cli: Cli, ks_text: str, name: str, tag: str):
    """Upgrade a .kicad_sym text with kicad-cli; return (block_text, node) for symbol name."""
    d = cli.fresh(f"ks_{tag}")
    src, dst = d / "in.kicad_sym", d / "out.kicad_sym"
    src.write_text(ks_text, encoding="utf-8", newline="\n")
    cli.sym_upgrade(src, dst)
    out = read_text(dst)
    span = ks_block_span(out, name)
    if span is None:
        raise ConversionError(f"symbol {name} missing after kicad-cli upgrade ({tag})")
    block = out[span[0]:span[1]] + "\n"
    return block, parse_sexpr(out, out.index("(", span[0]), single=True)


def load_lib_symbol(cli: Cli, lib_block: str, dcm_block: str | None, name: str, tag: str):
    """Upgrade a single-entry legacy .lib (+.dcm) and return (block, node)."""
    d = cli.fresh(f"lib_{tag}")
    (d / "one.lib").write_text(single_lib(lib_block), encoding="utf-8", newline="\n")
    if dcm_block:
        (d / "one.dcm").write_text(single_dcm(dcm_block), encoding="utf-8", newline="\n")
    cli.sym_upgrade(d / "one.lib", d / "one.kicad_sym")
    out = read_text(d / "one.kicad_sym")
    span = ks_block_span(out, name)
    if span is None:
        raise ConversionError(f"symbol {name} missing after legacy upgrade ({tag})")
    return out[span[0]:span[1]] + "\n", parse_sexpr(out, out.index("(", span[0]), single=True)


def load_upgraded_fp(cli: Cli, fp_text: str, name: str, tag: str):
    d = cli.fresh(f"fp_{tag}")
    pretty = d / "in.pretty"
    pretty.mkdir()
    (pretty / f"{name}.kicad_mod").write_text(fp_text, encoding="utf-8", newline="")
    cli.fp_upgrade(pretty, d / "out.pretty")
    p = d / "out.pretty" / f"{name}.kicad_mod"
    if not p.exists():
        raise ConversionError(f"footprint {name} missing after kicad-cli upgrade ({tag})")
    t = read_text(p)
    return t, parse_sexpr(t, single=True)


def load_mod_fp(cli: Cli, block: str, name: str, tag: str):
    d = cli.fresh(f"mod_{tag}")
    (d / "one.mod").write_text(single_mod(name, block), encoding="utf-8", newline="\n")
    cli.fp_upgrade(d / "one.mod", d / "out.pretty")
    p = d / "out.pretty" / f"{name}.kicad_mod"
    if not p.exists():
        raise ConversionError(f"footprint {name} missing after legacy upgrade ({tag})")
    t = read_text(p)
    return t, parse_sexpr(t, single=True)


def legacy_model_check(new_fp, mod_fp) -> list[str]:
    """Compare model refs: KiCad 10 reads legacy 'Of' as mm, while the library stores inches."""
    errs = []
    a, b = fp_models(new_fp), fp_models(mod_fp)
    if [m["file"] for m in a] != [m["file"] for m in b]:
        return [f"model files differ: {[m['file'] for m in a]} vs {[m['file'] for m in b]}"]
    for ma, mb in zip(a, b):
        if any(abs(x - y * INCH) > 1e-3 for x, y in zip(ma["offset_mm"], mb["offset_mm"])):
            errs.append(f"model {ma['file']} offset {ma['offset_mm']} mm != legacy Of {mb['offset_mm']} in")
        if any(abs(x - y) > 1e-6 for x, y in zip(ma["rotate"] + ma["scale"], mb["rotate"] + mb["scale"])):
            errs.append(f"model {ma['file']} rotate/scale differ")
    return errs

# --------------------------------------------------------------------------
# Library state
# --------------------------------------------------------------------------
class Library:
    def __init__(self, root: Path = LIB):
        self.root = root
        self.ks_path = root / f"{LIBNAME}.kicad_sym"
        self.lib_path = root / f"{LIBNAME}.lib"
        self.dcm_path = root / f"{LIBNAME}.dcm"
        self.mod_path = root / f"{LIBNAME}.mod"
        self.pretty = root / f"{LIBNAME}.pretty"
        self.shapes = root / f"{LIBNAME}.3dshapes"
        self.models3d = root / "3D_Models"
        self.ks = TextFile(self.ks_path)
        self.lib = TextFile(self.lib_path)
        self.dcm = TextFile(self.dcm_path)
        self.mod = TextFile(self.mod_path)
        self.ks_names = ks_symbol_names(self.ks.text)
        self.lib_defs = lib_defs(self.lib.text)
        self.dcm_cmps = dcm_cmps(self.dcm.text)
        self.mod_index = mod_index(self.mod.text)
        self.mod_modules = mod_modules(self.mod.text)
        self.mod_names = [m[0] for m in self.mod_modules]
        self.pretty_names = sorted(p.stem for p in self.pretty.glob("*.kicad_mod"))

    def ks_insert_pos(self) -> int:
        t = self.ks.text.rstrip()
        if not t.endswith(")"):
            raise ImportFailure(f"{self.ks_path.name} does not end with ')'")
        return len(t) - 1

    @staticmethod
    def _line_pos(text: str, pattern: str, last=False) -> int:
        ms = list(re.finditer(pattern, text, re.M))
        if not ms:
            raise ImportFailure(f"anchor {pattern!r} not found")
        return (ms[-1] if last else ms[0]).start()

    def lib_insert_pos(self):
        return self._line_pos(self.lib.text, r"^#End Library", last=True)

    def dcm_insert_pos(self):
        return self._line_pos(self.dcm.text, r"^#End Doc Library", last=True)

    def mod_index_pos(self):
        return self._line_pos(self.mod.text, r"^\$EndINDEX")

    def mod_module_pos(self):
        # Pre-existing defect: some $MODULE blocks follow the first $EndLIBRARY. New blocks go
        # before the first $EndLIBRARY so that conforming legacy readers stop after them.
        return self._line_pos(self.mod.text, r"^\$EndLIBRARY")


# --------------------------------------------------------------------------
# Source zips
# --------------------------------------------------------------------------
class Source:
    def __init__(self, zpath: Path, cli: Cli, kind: str | None):
        self.zip = zpath
        self.stem = zpath.stem
        with zipfile.ZipFile(zpath) as z:
            self.members = [i for i in z.infolist() if not i.is_dir()]
            self.dir = cli.fresh(f"src_{self.stem}")
            for i in self.members:
                tgt = (self.dir / i.filename).resolve()
                if self.dir.resolve() not in tgt.parents:
                    raise ImportFailure(f"unsafe path in zip {zpath.name}: {i.filename}")
                tgt.parent.mkdir(parents=True, exist_ok=True)
                tgt.write_bytes(z.read(i))
        self.files = sorted(p for p in self.dir.rglob("*") if p.is_file())
        self.kind = kind or self._detect()

    def _detect(self) -> str:
        blob = ""
        for p in self.files:
            if p.suffix.lower() in (".txt", ".htm", ".html", ".lib", ".kicad_sym", ".kicad_mod") and p.stat().st_size < 4_000_000:
                blob += p.read_text(encoding="utf-8", errors="replace")[:20000].lower()
        for key, kind in (("samacsys", "samacsys"), ("snapeda", "snapeda"), ("cadenas", "cadenas"),
                          ("ultra librarian", "ultralibrarian")):
            if key in blob:
                return kind
        return "vendor"

    def rel(self, p: Path) -> str:
        return p.relative_to(self.dir).as_posix()


class Plan:
    def __init__(self):
        self.inserts: dict[Path, list[tuple[int, str, str]]] = {}
        self.creates: list[tuple[Path, bytes, str]] = []
        self.gate: list[tuple[str, str, str]] = []
        self.errors: list[str] = []
        self.warnings: list[str] = []
        self.notes: list[str] = []
        self.new_symbols: dict[str, dict] = {}
        self.new_footprints: dict[str, dict] = {}

    def insert(self, path: Path, pos: int, text: str, label: str):
        self.inserts.setdefault(path, []).append((pos, text, label))


def _set_ks_footprint(block: str, value: str) -> str:
    return re.sub(r'(\(property\s+"Footprint"\s+)"(?:[^"\\]|\\.)*"', lambda m: m.group(1) + _lq(value),
                  block, count=1)


def _set_lib_f2(block: str, value: str) -> str:
    return re.sub(r'^F2 "[^"]*"', lambda m: f"F2 {_lq(value)}", block, count=1, flags=re.M)


def _drop_dup_description(block: str) -> str:
    node = parse_sexpr(block, block.index("("), single=True)
    props = {str(p[1]): p for p in kids(node, "property")}
    d1 = props.get("Description_1")
    if d1 is not None and "Description" in props and str(d1[2]) == str(props["Description"][2]):
        s = block.rfind("\n", 0, d1.start) + 1
        e = block.index("\n", d1.end) + 1
        block = block[:s] + block[e:]
    return block


def _rename_kicad_mod(text: str, old: str, new: str) -> str:
    out, n = re.subn(r'(\((?:module|footprint)\s+)"?' + re.escape(old) + r'"?(?=[\s)])',
                     lambda m: m.group(1) + (f'"{new}"' if "(footprint" in m.group(0) else new), text, count=1)
    if not n:
        raise ImportFailure(f"cannot rename footprint {old} in .kicad_mod")
    return out


def _rename_model_ref(text: str, old_file: str, new_file: str) -> str:
    return re.sub(r'(\(model\s+"?)([^"\s)]*?)' + re.escape(old_file) + r'(?="?[\s)])',
                  lambda m: m.group(1) + m.group(2) + new_file, text)


def _rename_mod_block(block: str, old: str, new: str) -> str:
    block = re.sub(r"^(\$MODULE|Li|\$EndMODULE) " + re.escape(old) + r"[ \t]*$", lambda m: f"{m.group(1)} {new}",
                   block, flags=re.M)
    return block


def _model_lines(block: str) -> str:
    m = re.search(r"(?ms)^\$SHAPE3D.*?^\$EndSHAPE3D\n", block)
    return "".join(re.findall(r"(?ms)^\$SHAPE3D.*?^\$EndSHAPE3D\n", block)) if m else ""

# --------------------------------------------------------------------------
# Planner (STEP B detect, STEP C check existing, STEP D/E decide)
# --------------------------------------------------------------------------
class Importer:
    def __init__(self, args, cli: Cli, lib: Library):
        self.a = args
        self.cli = cli
        self.L = lib
        self.plan = Plan()
        self.sources = [Source(Path(z).resolve(), cli, args.source) for z in args.zips]
        self.header = ks_header(lib.ks.text)

    # ---- STEP B: detect assets -------------------------------------------------
    def detect(self):
        P = self.plan
        self.ks_src: dict[str, tuple[str, object, str]] = {}   # name -> (upgraded block, node, origin)
        self.lib_src: dict[str, tuple[str, str]] = {}
        self.dcm_src: dict[str, str] = {}
        self.fp_src: dict[str, tuple[bytes, str]] = {}          # name -> (raw bytes, origin)
        self.mod_src: dict[str, tuple[str, str]] = {}
        self.models: dict[str, tuple[Path, str]] = {}
        for s in self.sources:
            P.notes.append(f"source {s.zip.name}: kind={s.kind}, {len(s.files)} file(s)")
            for p in s.files:
                ext = p.suffix.lower()
                origin = f"{s.zip.name}:{s.rel(p)}"
                if ext == ".kicad_sym":
                    txt = read_text(p)
                    for n in ks_symbol_names(txt):
                        blk, node = load_upgraded_symbol(self.cli, txt, n, n)
                        self._add(self.ks_src, n, (blk, node, origin), "symbol (.kicad_sym)")
                elif ext == ".lib" and read_text(p).startswith("EESchema-LIBRARY"):
                    for n, b in lib_defs(read_text(p)).items():
                        self._add(self.lib_src, n, (b, origin), "symbol (.lib)")
                elif ext == ".dcm" and read_text(p).startswith("EESchema-DOCLIB"):
                    for n, b in dcm_cmps(read_text(p)).items():
                        self._add(self.dcm_src, n, b, "doc (.dcm)")
                elif ext == ".kicad_mod":
                    raw = p.read_bytes()
                    node = parse_sexpr(raw.decode("utf-8-sig"), single=True)
                    n = str(node[1])
                    if n != p.stem:
                        P.warnings.append(f"{origin}: internal footprint name {n!r} differs from file name")
                    self._add(self.fp_src, n, (raw, origin), "footprint (.kicad_mod)")
                elif ext == ".mod" and read_text(p).startswith("PCBNEW-LibModule"):
                    for n, b, _ in mod_modules(read_text(p)):
                        self._add(self.mod_src, n, (b, origin), "footprint (.mod)")
                elif ext in MODEL_EXTS:
                    self._add(self.models, p.stem, (p, origin), "3D model")
                elif ext in (".wrl", ".kicad_pcb", ".lbr", ".bxl", ".olb", ".intlib", ".schlib", ".pcblib"):
                    P.notes.append(f"ignored non-imported asset {origin}")
        P.notes.append("detected: symbols(.kicad_sym)=" + (", ".join(self.ks_src) or "-")
                       + "; symbols(.lib)=" + (", ".join(self.lib_src) or "-")
                       + "; footprints(.kicad_mod)=" + (", ".join(self.fp_src) or "-")
                       + "; footprints(.mod)=" + (", ".join(self.mod_src) or "-")
                       + "; models=" + (", ".join(self.models) or "-"))
        self._apply_renames()

    def _add(self, d, name, val, what):
        if name in d:
            raise ImportFailure(f"duplicate {what} {name!r} across sources")
        d[name] = val

    def _apply_renames(self):
        a = self.a
        self.fp_rename = {}
        if a.footprint_name:
            names = set(self.fp_src) | set(self.mod_src)
            if len(names) != 1:
                raise ImportFailure("--footprint-name needs exactly one source footprint")
            old = names.pop()
            self.fp_rename[old] = a.footprint_name
            if old in self.fp_src:
                raw, o = self.fp_src.pop(old)
                txt = raw.decode("utf-8-sig")
                self.fp_src[a.footprint_name] = (_rename_kicad_mod(txt, old, a.footprint_name).encode("utf-8"), o)
            if old in self.mod_src:
                b, o = self.mod_src.pop(old)
                self.mod_src[a.footprint_name] = (_rename_mod_block(b, old, a.footprint_name), o)
        self.model_rename = {}
        if a.model_name:
            if len(self.models) != 1:
                raise ImportFailure("--model-name needs exactly one source 3D model")
            old = next(iter(self.models))
            self.model_rename[old] = a.model_name
            self.models = {a.model_name: self.models[old]}
            for n, (raw, o) in list(self.fp_src.items()):
                txt = raw.decode("utf-8-sig")
                for ext in MODEL_EXTS:
                    txt = _rename_model_ref(txt, old + ext, a.model_name + ".stp")
                self.fp_src[n] = (txt.encode("utf-8"), o)

    # ---- STEP C/D/E: plan ------------------------------------------------------
    def plan_all(self):
        self.fp_planned = set()
        for n in sorted(set(self.fp_src) | set(self.mod_src)):
            self.plan_footprint(n)
        for n in sorted(set(self.ks_src) | set(self.lib_src)):
            self.plan_symbol(n)
        self.plan_models()
        return self.plan

    def _fp_value(self, current: str) -> str | None:
        base = current.split(":")[-1]
        base = self.fp_rename.get(base, base)
        if base in self.L.pretty_names or base in self.fp_planned:
            return f"{LIBNAME}:{base}" if self.a.footprint_ref_style == "prefixed" else base
        return None

    def plan_symbol(self, n: str):
        P, L = self.plan, self.L
        have = {"kicad_sym": n in L.ks_names, "lib": n in L.lib_defs, "dcm": n in L.dcm_cmps}
        if any(have.values()):
            self._compare_existing_symbol(n, have)
            for k, v in have.items():
                if v:
                    P.gate.append((f"symbol {n}", k, "present (existing, unchanged)"))
                elif self.a.fill_gaps:
                    P.errors.append(f"--fill-gaps for partially-present symbol {n} is not implemented; fix manually")
                else:
                    P.gate.append((f"symbol {n}", k, "GAP pre-existing (not filled)"))
            return
        # New symbol: modern block first.
        if n in self.ks_src:
            block, node, origin = self.ks_src[n]
        else:
            lb, origin = self.lib_src[n]
            block, node = load_lib_symbol(self.cli, lb, self.dcm_src.get(n), n, f"{n}_fromlib")
            block = _drop_dup_description(block)
            node = parse_sexpr(block, block.index("("), single=True)
            P.notes.append(f"symbol {n}: .kicad_sym generated from legacy {origin} via kicad-cli sym upgrade")
        fpv = str(sym_props(node).get("Footprint", ""))
        newv = self._fp_value(fpv) if fpv else None
        if fpv and newv is None:
            P.warnings.append(f"symbol {n}: Footprint {fpv!r} not found in library or import; left unchanged")
        elif newv and newv != fpv:
            block = _set_ks_footprint(block, newv)
            P.notes.append(f"symbol {n}: Footprint property {fpv!r} -> {newv!r}")
        node = parse_sexpr(block, block.index("("), single=True)
        if not block.startswith("\t(symbol"):
            raise ImportFailure(f"symbol {n}: upgraded block is not tab-indented")
        # Legacy block.
        use_vendor = n in self.lib_src and self.a.legacy_symbol_source == "vendor"
        gen_lib, gen_dcm, w = symbol_to_legacy(node, n)
        P.warnings += w
        if use_vendor:
            lib_block, origin_l = self.lib_src[n]
            if newv:
                lib_block = _set_lib_f2(lib_block, newv)
            how = f"vendor {origin_l}" + (f" (F2 -> {newv!r})" if newv else "")
        else:
            lib_block, how = gen_lib, "generated from .kicad_sym (new->legacy converter)"
        if n in self.dcm_src and self.a.legacy_symbol_source == "vendor":
            dcm_block, dhow = self.dcm_src[n], "vendor .dcm"
        else:
            dcm_block, dhow = gen_dcm, "generated from .kicad_sym"
        # Isolated validation.
        iso = single_ks(self.header, block)
        ok, msg = self.cli.sym_svg(self._write_iso(f"iso_{n}.kicad_sym", iso), n)
        if not ok:
            P.errors.append(f"symbol {n}: isolated .kicad_sym does not load in KiCad: {msg}")
        _, ref_node = load_upgraded_symbol(self.cli, iso, n, f"{n}_iso")
        _, leg_node = load_lib_symbol(self.cli, lib_block, dcm_block, n, f"{n}_legacy")
        errs, warns = compare_pins(sym_pins(ref_node), sym_pins(leg_node), ".kicad_sym", ".lib")
        P.errors += [f"symbol {n}: {e}" for e in errs]
        P.warnings += [f"symbol {n}: {w}" for w in warns]
        if sym_graphics(ref_node) != sym_graphics(leg_node):
            P.warnings.append(f"symbol {n}: graphics differ between .kicad_sym and legacy .lib (review SVGs)")
        P.insert(L.ks_path, L.ks_insert_pos(), block, f"symbol {n} -> .kicad_sym")
        P.insert(L.lib_path, L.lib_insert_pos(), lib_block + "#\n", f"symbol {n} -> .lib ({how})")
        P.insert(L.dcm_path, L.dcm_insert_pos(), dcm_block + "#\n", f"symbol {n} -> .dcm ({dhow})")
        P.gate += [(f"symbol {n}", "kicad_sym", f"ADD from {origin}"), (f"symbol {n}", "lib", f"ADD {how}"),
                   (f"symbol {n}", "dcm", f"ADD {dhow}")]
        P.new_symbols[n] = dict(block=block, lib=lib_block, dcm=dcm_block, footprint=newv or fpv)

    def _write_iso(self, fname: str, text: str) -> Path:
        d = self.cli.fresh("iso")
        p = d / fname
        p.write_text(text, encoding="utf-8", newline="\n")
        return p

    def _compare_existing_symbol(self, n, have):
        P = self.plan
        if n not in self.ks_src and n not in self.lib_src:
            return
        if n in self.ks_src:
            src_node, src_lbl = self.ks_src[n][1], "zip .kicad_sym"
        else:
            src_node = load_lib_symbol(self.cli, self.lib_src[n][0], None, n, f"{n}_srclib")[1]
            src_lbl = "zip .lib"
        targets = []
        if have["kicad_sym"]:
            try:
                s, e = ks_block_span(self.L.ks.text, n)
                blk = self.L.ks.text[s:e] + "\n"
                targets.append(("library .kicad_sym", load_upgraded_symbol(self.cli, single_ks(self.header, blk), n, f"{n}_exist")[1]))
            except (SexprError, ConversionError) as ex:
                P.warnings.append(f"symbol {n}: existing .kicad_sym entry could not be loaded: {ex}")
        if have["lib"]:
            targets.append(("library .lib", load_lib_symbol(self.cli, self.L.lib_defs[n], self.L.dcm_cmps.get(n), n, f"{n}_existlib")[1]))
        for lbl, node in targets:
            errs, warns = compare_pins(sym_pins(src_node), sym_pins(node), src_lbl, lbl)
            props_a, props_b = sym_props(src_node), sym_props(node)
            diffs = [f"{k}: {props_a.get(k)!r} vs {props_b.get(k)!r}" for k in ("Reference", "Footprint", "Datasheet")
                     if props_a.get(k) != props_b.get(k)]
            res = "identical pins" if not errs and not warns else f"{len(errs)} pin difference(s), {len(warns)} name/visibility difference(s)"
            P.notes.append(f"COMPARE symbol {n}: {src_lbl} vs {lbl}: {res}; {len(sym_pins(src_node))} vs {len(sym_pins(node))} pins")
            P.notes += [f"    {x}" for x in (errs + warns)[:20]]
            P.notes += [f"    property {d}" for d in diffs]
            if sym_graphics(src_node) != sym_graphics(node):
                P.notes.append(f"    graphics differ ({len(sym_graphics(src_node))} vs {len(sym_graphics(node))} items)")

    def plan_footprint(self, n: str):
        P, L = self.plan, self.L
        have = {"pretty": n in L.pretty_names, "mod $INDEX": n in L.mod_index, "mod $MODULE": n in L.mod_names}
        if any(have.values()):
            self._compare_existing_fp(n, have)
            for k, v in have.items():
                P.gate.append((f"footprint {n}", k, "present (existing, unchanged)" if v else "GAP pre-existing (not filled)"))
            if self.a.fill_gaps and not all(have.values()):
                P.errors.append(f"--fill-gaps for partially-present footprint {n} is not implemented; fix manually")
            return
        self.fp_planned.add(n)
        if n in self.fp_src:
            raw, origin = self.fp_src[n]
            text = raw.decode("utf-8-sig")
            if self.a.pretty_format == "upgraded":
                text = load_upgraded_fp(self.cli, text, n, f"{n}_pretty")[0]
                raw = text.encode("utf-8")
            how = f"{origin} ({'raw vendor bytes' if self.a.pretty_format == 'raw' else 'kicad-cli upgraded'})"
        else:
            mb, origin = self.mod_src[n]
            text = load_mod_fp(self.cli, mb, n, f"{n}_frommod")[0]
            node = parse_sexpr(text, single=True)
            for m in fp_models(node):
                # KiCad 10 legacy reader keeps inch 'Of' values as mm: scale back and use a bare file name.
                text = re.sub(r"\(model\s+\"?" + re.escape(m["path"]) + r"\"?", f'(model "{m["file"]}"', text)
                text = re.sub(r"\(offset\s+\(xyz [^)]*\)", "(offset (xyz " + " ".join(fmt(v * INCH, 9) for v in m["offset_mm"]) + ")", text, count=1)
            raw = text.encode("utf-8")
            how = f"generated from legacy {origin} via kicad-cli fp upgrade"
        _, node = load_upgraded_fp(self.cli, text, n, f"{n}_ref")
        gen_block, w = footprint_to_legacy(node, n)
        P.warnings += w
        if n in self.mod_src and self.a.legacy_footprint_source == "vendor":
            mod_block, origin_m = self.mod_src[n]
            if "$SHAPE3D" not in mod_block:
                shapes = _model_lines(gen_block)
                if shapes:
                    mod_block = re.sub(r"(?m)^\$EndMODULE", lambda m: shapes + m.group(0), mod_block, count=1)
                    P.notes.append(f"footprint {n}: $SHAPE3D added to vendor .mod block from the .kicad_mod model ref (Of in inches)")
            mhow = f"vendor {origin_m}"
        else:
            mod_block, mhow = gen_block, "generated from .kicad_mod (new->legacy converter)"
        ok, msg = self.cli.fp_svg(self._write_iso_pretty(n, raw), n)
        if not ok:
            P.errors.append(f"footprint {n}: isolated .pretty does not load in KiCad: {msg}")
        _, mnode = load_mod_fp(self.cli, mod_block, n, f"{n}_legacy")
        P.errors += [f"footprint {n}: {e}" for e in compare_pads(fp_pads(node), fp_pads(mnode), ".kicad_mod", ".mod", True)]
        P.errors += [f"footprint {n}: {e}" for e in legacy_model_check(node, mnode)]
        if fp_graphics(node) != fp_graphics(mnode):
            P.warnings.append(f"footprint {n}: graphics differ between .kicad_mod and legacy .mod (review SVGs)")
        refs = [m["file"] for m in fp_models(node)]
        P.creates.append((L.pretty / f"{n}.kicad_mod", raw, f"footprint {n} -> .pretty ({how})"))
        P.insert(L.mod_path, L.mod_index_pos(), n + "\n", f"footprint {n} -> .mod $INDEX")
        P.insert(L.mod_path, L.mod_module_pos(), mod_block, f"footprint {n} -> .mod $MODULE ({mhow})")
        P.gate += [(f"footprint {n}", "pretty", f"ADD {how}"), (f"footprint {n}", "mod $INDEX", "ADD"),
                   (f"footprint {n}", "mod $MODULE", f"ADD {mhow}")]
        P.new_footprints[n] = dict(raw=raw, mod=mod_block, models=refs, node=node)

    def _write_iso_pretty(self, n, raw) -> Path:
        d = self.cli.fresh(f"isopretty_{n}") / f"{LIBNAME}.pretty"
        d.mkdir()
        (d / f"{n}.kicad_mod").write_bytes(raw)
        return d

    def _compare_existing_fp(self, n, have):
        P = self.plan
        if n not in self.fp_src or not have["pretty"]:
            return
        _, src = load_upgraded_fp(self.cli, self.fp_src[n][0].decode("utf-8-sig"), n, f"{n}_src")
        _, ex = load_upgraded_fp(self.cli, read_text(self.L.pretty / f"{n}.kicad_mod"), n, f"{n}_exist")
        errs = compare_pads(fp_pads(src), fp_pads(ex), "zip .kicad_mod", "library .pretty")
        P.notes.append(f"COMPARE footprint {n}: zip vs library .pretty: "
                       + ("identical pads" if not errs else f"{len(errs)} pad difference(s)")
                       + f"; {len(fp_pads(src))} vs {len(fp_pads(ex))} pads; models {[m['file'] for m in fp_models(src)]} "
                       f"vs {[m['file'] for m in fp_models(ex)]}")
        P.notes += [f"    {e}" for e in errs[:30]]
        ga, gb = fp_graphics(src), fp_graphics(ex)
        if ga != gb:
            P.notes.append(f"    graphics differ ({len(ga)} vs {len(gb)} primitives)")

    def plan_models(self):
        P, L = self.plan, self.L
        referenced = {m for fpd in P.new_footprints.values() for m in fpd["models"]}
        for stem, (path, origin) in sorted(self.models.items()):
            data = path.read_bytes()
            h = hashlib.sha256(data).hexdigest()
            for tgt, label in ((L.shapes / f"{stem}.stp", f"{LIBNAME}.3dshapes"), (L.models3d / f"{stem}.step", "3D_Models")):
                if tgt.exists():
                    if sha256(tgt) == h:
                        P.gate.append((f"model {stem}", label, f"present ({tgt.name}, identical)"))
                    else:
                        P.errors.append(f"model {stem}: {tgt.relative_to(REPO)} exists with DIFFERENT content; not overwritten")
                        P.gate.append((f"model {stem}", label, "CONFLICT"))
                    continue
                alts = [p.name for p in (tgt.with_suffix(".stp"), tgt.with_suffix(".step")) if p != tgt and p.exists()]
                if alts:
                    P.notes.append(f"model {stem}: {label} already has {alts} (different extension); adding {tgt.name} per NONARY")
                P.creates.append((tgt, data, f"model {stem} -> {label}/{tgt.name} (from {origin})"))
                P.gate.append((f"model {stem}", label, f"ADD {tgt.name}"))
            if f"{stem}.stp" not in referenced and stem not in referenced:
                users = [p.stem for p in L.pretty.glob("*.kicad_mod")
                         if re.search(r"\(model\s+\"?[^\"\s)]*?" + re.escape(stem) + r"\.(stp|step|wrl)", read_text(p))]
                P.notes.append(f"model {stem}: not referenced by any imported footprint; referenced by existing "
                               f"footprints: {users or 'none'}")
        for n, fpd in P.new_footprints.items():
            for mf in fpd["models"]:
                stem = Path(mf).stem
                if stem not in self.models and not (L.shapes / mf).exists():
                    P.errors.append(f"footprint {n}: model ref {mf} has no source model and is not in {LIBNAME}.3dshapes")

# --------------------------------------------------------------------------
# Apply, backup, post-validation, rollback
# --------------------------------------------------------------------------
def _safe_extract(zpath: Path, dest: Path):
    with zipfile.ZipFile(zpath) as z:
        for i in z.infolist():
            if i.is_dir():
                continue
            tgt = (dest / i.filename).resolve()
            if dest.resolve() not in tgt.parents:
                raise ImportFailure(f"unsafe path in zip {zpath.name}: {i.filename}")
            data = z.read(i)
            if tgt.exists():
                if tgt.read_bytes() != data:
                    raise ImportFailure(f"{tgt.relative_to(REPO)} exists with different content")
                continue
            tgt.parent.mkdir(parents=True, exist_ok=True)
            tgt.write_bytes(data)


def stage_sources(imp: Importer, apply: bool) -> list[str]:
    """STEP A: copy zips into temp/ and extract to temp/_<source>_extracted/<ZIPNAME>/ (no flattening)."""
    log = []
    for s in imp.sources:
        dst = TEMP / s.zip.name
        if s.zip.parent.resolve() != TEMP.resolve():
            if dst.exists():
                if sha256(dst) != sha256(s.zip):
                    raise ImportFailure(f"{dst.relative_to(REPO)} exists but differs from {s.zip}")
                log.append(f"zip copy already present: {dst.relative_to(REPO)}")
            else:
                if apply:
                    TEMP.mkdir(parents=True, exist_ok=True)
                    shutil.copy2(s.zip, dst)
                log.append(f"{'copied' if apply else 'would copy'} {s.zip.name} -> {dst.relative_to(REPO)}")
        ext = TEMP / f"_{s.kind}_extracted" / s.stem
        if apply:
            existed = ext.exists()
            _safe_extract(dst if dst.exists() else s.zip, ext)
            log.append(f"{'verified existing' if existed else 'extracted to'} {ext.relative_to(REPO)}")
        else:
            log.append(f"would extract to {ext.relative_to(REPO)}")
    return log


def apply_plan(imp: Importer, plan: Plan) -> list[str]:
    log = []
    if not plan.inserts and not plan.creates:
        return ["nothing to apply: every asset is already present (idempotent no-op)"]
    stamp = _dt.datetime.now().strftime("%Y%m%d-%H%M%S")
    bdir = TEMP / f"_import_backup_{stamp}"
    bdir.mkdir(parents=True)
    originals: dict[Path, bytes] = {}
    for path in plan.inserts:
        tgt = bdir / path.relative_to(LIB)
        tgt.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(path, tgt)
        originals[path] = path.read_bytes()
    (bdir / "MANIFEST.txt").write_text(
        "modified (originals backed up here):\n" + "".join(f"  {p.relative_to(LIB)}\n" for p in plan.inserts)
        + "created:\n" + "".join(f"  {p.relative_to(LIB)}\n" for p, _, _ in plan.creates), encoding="utf-8")
    log.append(f"backup: {bdir.relative_to(REPO)} ({len(originals)} file(s))")
    created: list[Path] = []
    planned_text = {imp.L.ks_path: imp.L.ks.text, imp.L.lib_path: imp.L.lib.text,
                    imp.L.dcm_path: imp.L.dcm.text, imp.L.mod_path: imp.L.mod.text}
    try:
        for path, ins in plan.inserts.items():
            tf = TextFile(path)
            if tf.encode(tf.text) != originals[path]:
                raise ImportFailure(f"{path.name}: mixed line endings; cannot guarantee a pure insertion")
            if tf.text != planned_text[path]:
                raise ImportFailure(f"{path.name} changed since planning")
            new = tf.text
            for pos, text, _ in sorted(ins, key=lambda x: x[0], reverse=True):
                new = new[:pos] + text + new[pos:]
            path.write_bytes(tf.encode(new))
            # Prove insertion-only: removing the inserted spans must give back the original bytes.
            back = TextFile(path).text
            shift = 0
            for pos, text, _ in sorted(ins, key=lambda x: x[0]):
                s = pos + shift
                if back[s:s + len(text)] != text:
                    raise ImportFailure(f"{path.name}: insertion check failed")
                back = back[:s] + back[s + len(text):]
            if tf.encode(back) != originals[path]:
                raise ImportFailure(f"{path.name}: not a pure insertion")
            log.append(f"inserted {len(ins)} block(s) into {path.relative_to(REPO)} (pure insertion verified)")
        for path, data, label in plan.creates:
            if path.exists():
                raise ImportFailure(f"{path.relative_to(REPO)} appeared since planning")
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(data)
            created.append(path)
            log.append(f"created {path.relative_to(REPO)}")
        verr, vlog = post_validate(imp, plan, bdir)
        log += vlog
        if verr:
            raise ImportFailure("post-apply validation failed:\n  " + "\n  ".join(verr))
    except Exception:
        for path, data in originals.items():
            path.write_bytes(data)
        rb = bdir / "_rolled_back"
        for p in created:
            t = rb / p.relative_to(LIB)
            t.parent.mkdir(parents=True, exist_ok=True)
            shutil.move(str(p), str(t))
        print("ROLLED BACK: originals restored from backup; created files moved to "
              f"{rb.relative_to(REPO)}", file=sys.stderr)
        raise
    return log


def post_validate(imp: Importer, plan: Plan, bdir: Path):
    cli, L = imp.cli, imp.L
    errs, log = [], []
    for n in plan.new_symbols:
        ok, msg = cli.sym_svg(L.ks_path, n)
        if ok:
            log.append(f"VERIFY .kicad_sym: kicad-cli sym export svg {n} OK")
        else:
            d = cli.fresh("ks_preimage")
            rc, out = cli.run("sym", "upgrade", "--force", bdir / L.ks_path.name, "-o", d / "pre.kicad_sym")
            if rc:
                log.append(f"VERIFY .kicad_sym: WARNING library file does not load in KiCad ({msg}); it also "
                           f"failed BEFORE this import ({out}) -> pre-existing damage; {n} validated in isolation only")
            else:
                errs.append(f".kicad_sym loaded before the import but not after: {msg}")
        _, iso_node = load_upgraded_symbol(cli, single_ks(imp.header, plan.new_symbols[n]["block"]), n, f"{n}_post")
        d = cli.fresh("lib_whole")
        rc, out = cli.run("sym", "upgrade", "--force", L.lib_path, "-o", d / "all.kicad_sym")
        if rc:
            # KiCad also loads the sibling .dcm; check whether that pairing failed before the import too.
            d2 = cli.fresh("lib_whole_preimage")
            for p in (L.lib_path, L.dcm_path):
                shutil.copy2(bdir / p.name if (bdir / p.name).exists() else p, d2 / p.name)
            rc2, _ = cli.run("sym", "upgrade", "--force", d2 / L.lib_path.name, "-o", d2 / "pre.kicad_sym")
            if rc2 == 0:
                errs.append(f".lib + .dcm loaded before the import but not after: {out}")
                continue
            log.append(f"VERIFY .lib+.dcm: whole-file upgrade fails before AND after this import ({out}) -> "
                       f"pre-existing (see --check-notes .dcm section); retrying .lib without the .dcm")
            d = cli.fresh("lib_whole_nodcm")
            shutil.copy2(L.lib_path, d / L.lib_path.name)
            rc, out = cli.run("sym", "upgrade", "--force", d / L.lib_path.name, "-o", d / "all.kicad_sym")
        if rc == 0:
            t = read_text(d / "all.kicad_sym")
            span = ks_block_span(t, n)
            if span is None:
                errs.append(f"{n} missing from whole-file upgrade of {L.lib_path.name}")
                continue
            node = parse_sexpr(t, t.index("(", span[0]), single=True)
            log.append(f"VERIFY .lib: whole-file kicad-cli sym upgrade OK ({len(ks_symbol_names(t))} symbols)")
        else:
            node = load_lib_symbol(cli, lib_defs(read_text(L.lib_path))[n], None, n, f"{n}_postlib")[1]
            log.append(f"VERIFY .lib: whole-file upgrade failed ({out}); validated single entry instead")
        e, w = compare_pins(sym_pins(iso_node), sym_pins(node), ".kicad_sym", ".lib")
        errs += e
        log.append(f"VERIFY .lib pins vs .kicad_sym for {n}: {'MATCH' if not e else 'MISMATCH'}"
                   f" ({len(sym_pins(node))} pins{'; ' + '; '.join(w) if w else ''})")
        if n not in dcm_cmps(read_text(L.dcm_path)):
            errs.append(f"{n} missing from .dcm")
        else:
            log.append(f"VERIFY .dcm: $CMP {n} present")
    for n, fd in plan.new_footprints.items():
        ok, msg = cli.fp_svg(L.pretty, n)
        if ok:
            log.append(f"VERIFY .pretty: kicad-cli fp export svg {n} OK")
        else:
            pre = cli.fresh("pretty_preimage") / f"{LIBNAME}.pretty"
            pre.mkdir()
            others = [p for p in L.pretty.glob("*.kicad_mod") if p.stem not in plan.new_footprints]
            for p in others:
                shutil.copy2(p, pre / p.name)
            ok_pre, msg_pre = cli.fp_svg(pre, others[0].stem) if others else (True, "")
            iso = cli.fresh("pretty_iso") / "iso.pretty"
            iso.mkdir()
            shutil.copy2(L.pretty / f"{n}.kicad_mod", iso / f"{n}.kicad_mod")
            ok_iso, msg_iso = cli.fp_svg(iso, n)
            if ok_pre:
                errs.append(f"fp export svg {n} failed after import but the .pretty loaded before: {msg}")
            elif not ok_iso:
                errs.append(f"fp export svg {n} failed in isolation: {msg_iso}")
            else:
                log.append(f"VERIFY .pretty: WARNING library dir does not load in KiCad ({msg}); it also fails "
                           f"without {n} ({msg_pre}) -> pre-existing; {n} exported to svg OK in isolation")
        _, pnode = load_upgraded_fp(cli, read_text(L.pretty / f"{n}.kicad_mod"), n, f"{n}_postpretty")
        d = cli.fresh("mod_whole")
        rc, out = cli.run("fp", "upgrade", "--force", L.mod_path, "-o", d / "all.pretty")
        if rc == 0 and (d / "all.pretty" / f"{n}.kicad_mod").exists():
            mnode = parse_sexpr(read_text(d / "all.pretty" / f"{n}.kicad_mod"), single=True)
            log.append("VERIFY .mod: whole-file kicad-cli fp upgrade OK")
        else:
            d2 = cli.fresh("mod_preimage")
            rc2, _ = cli.run("fp", "upgrade", "--force", bdir / L.mod_path.name, "-o", d2 / "pre.pretty")
            if rc2 == 0:
                errs.append(f".mod loaded before the import but not after: {out}")
                continue
            blk = [b for nm, b, _ in mod_modules(read_text(L.mod_path)) if nm == n][0]
            mnode = load_mod_fp(cli, blk, n, f"{n}_postmod")[1]
            log.append(f"VERIFY .mod: whole-file upgrade fails before AND after this import ({out}) -> pre-existing; "
                       f"validated the inserted $MODULE {n} as a single entry")
        if n not in mod_index(read_text(L.mod_path)):
            errs.append(f"{n} missing from .mod $INDEX")
        pe = compare_pads(fp_pads(pnode), fp_pads(mnode), ".pretty", ".mod", True) + legacy_model_check(pnode, mnode)
        errs += pe
        log.append(f"VERIFY .mod pads/model vs .pretty for {n}: {'MATCH' if not pe else 'MISMATCH'} ({len(fp_pads(mnode))} pads)")
    return errs, log


# --------------------------------------------------------------------------
# Reporting
# --------------------------------------------------------------------------
def report(imp: Importer, plan: Plan, stage_log, apply_log, applied: bool):
    print(f"=== import_kicad_part: {'APPLY' if applied else 'DRY RUN (no library file touched)'} ===")
    for s in imp.sources:
        print(f"source: {s.zip}")
    for x in stage_log:
        print(f"  STEP A: {x}")
    print("--- notes ---")
    for x in plan.notes:
        print(f"  {x}")
    print("--- planned library changes ---")
    if not plan.inserts and not plan.creates:
        print("  (none)")
    for path, ins in plan.inserts.items():
        text = {imp.L.ks_path: imp.L.ks.text, imp.L.lib_path: imp.L.lib.text, imp.L.dcm_path: imp.L.dcm.text,
                imp.L.mod_path: imp.L.mod.text}[path]
        for pos, t, label in ins:
            print(f"  INSERT {path.relative_to(REPO)} before line {text.count(chr(10), 0, pos) + 1}: "
                  f"+{t.count(chr(10))} line(s)  [{label}]")
    for path, data, label in plan.creates:
        print(f"  CREATE {path.relative_to(REPO)} ({len(data)} bytes)  [{label}]")
    if plan.warnings:
        print("--- warnings ---")
        for x in dict.fromkeys(plan.warnings):
            print(f"  WARN {x}")
    if plan.errors:
        print("--- errors (nothing will be written) ---")
        for x in plan.errors:
            print(f"  ERROR {x}")
    print("--- Completeness Gate ---")
    for item, fmt_, st in plan.gate:
        print(f"  {item:<40} {fmt_:<12} {st}")
    gaps = [g for g in plan.gate if g[2].startswith(("GAP", "CONFLICT"))]
    state = "FAIL" if plan.errors else ("PASS (pre-existing gaps reported, not filled)" if gaps else "PASS")
    print(f"  GATE: {state}")
    if apply_log:
        print("--- apply log ---")
        for x in apply_log:
            print(f"  {x}")

# --------------------------------------------------------------------------
# --check-notes (read-only audit)
# --------------------------------------------------------------------------
def ks_structure(text: str) -> list[str]:
    """Read-only structural diagnosis of a .kicad_sym (string-aware paren depth)."""
    out = []
    try:
        parse_sexpr(text)
        out.append("s-expression parse: OK (balanced)")
    except SexprError as ex:
        out.append(f"s-expression parse: FAILED ({ex})")
    depth, ins, esc = 0, False, False
    bad, line = [], 1
    starts = {m.start(): m.group(1) for m in re.finditer(r'^[ \t]*\(symbol "((?:[^"\\]|\\.)*)"', text, re.M)}
    names = set(starts.values())
    top = {pos: n for pos, n in starts.items() if not (re.fullmatch(r"(.*)_\d+_\d+", n) and
                                                      re.fullmatch(r"(.*)_\d+_\d+", n).group(1) in names)}
    top_open = {text.index("(", p): n for p, n in top.items()}
    for i, ch in enumerate(text):
        if ch == "\n":
            line += 1
        if ins:
            if esc:
                esc = False
            elif ch == "\\":
                esc = True
            elif ch == '"':
                ins = False
        elif ch == '"':
            ins = True
        elif ch == "(":
            if i in top_open and depth != 1:
                bad.append((line, top_open[i], depth))
            depth += 1
        elif ch == ")":
            depth -= 1
    out.append(f"final paren depth {depth} (expected 0); {len(top)} top-level symbol headers")
    if ins:
        out.append("file ends inside a string literal (unbalanced/escaped quote earlier in the file)")
    odd = [i for i, ln in enumerate(text.split("\n"), 1) if len(re.findall(r'(?<!\\)"', ln.replace("\\\\", ""))) % 2]
    if odd:
        out.append(f"{len(odd)} line(s) with an odd number of unescaped quotes (string runs onto the next line); "
                   f"first: {odd[:5]}")
    if bad:
        out.append(f"{len(bad)} top-level symbol header(s) not at depth 1 (nested/damaged region); first at line "
                   f"{bad[0][0]} ({bad[0][1]}, depth {bad[0][2]}), last at line {bad[-1][0]} ({bad[-1][1]})")
    return out


def check_notes() -> int:
    L = Library()
    notes_path = LIB / "LIBRARY_NOTES.md"
    notes = read_text(notes_path)
    ticks = set(re.findall(r"`([^`\n]+)`", notes))
    tnorm = set()
    for t in ticks:
        t = t.strip()
        tnorm.add(t)
        tnorm.add(t.split(":")[-1])
        tnorm.add(re.sub(r"\.(kicad_mod|stp|step|wrl|kicad_sym|lib)$", "", t, flags=re.I))
    issues = 0

    def section(title, items):
        nonlocal issues
        items = sorted(set(items))
        print(f"\n## {title}: {len(items)}")
        for i in items:
            print(f"  - {i}")
        issues += len(items)

    print("=== import_kicad_part --check-notes (read-only) ===")
    print("\n## .kicad_sym structure")
    for x in ks_structure(L.ks.text):
        print(f"  {x}")
    ks, lib, dcm = set(L.ks_names), set(L.lib_defs), set(L.dcm_cmps)
    shapes = {p.stem: p.name for p in L.shapes.iterdir() if p.is_file()} if L.shapes.exists() else {}
    m3d: dict[str, list[str]] = {}
    for p in L.models3d.iterdir():
        if p.is_file():
            m3d.setdefault(p.stem, []).append(p.name)
    exts: dict[str, int] = {}
    for v in m3d.values():
        for n in v:
            exts[Path(n).suffix.lower()] = exts.get(Path(n).suffix.lower(), 0) + 1
    print(f"\n## counts: .kicad_sym {len(ks)} | .lib {len(lib)} | .dcm {len(dcm)} | .pretty {len(L.pretty_names)} | "
          f".mod $INDEX {len(L.mod_index)} / $MODULE {len(L.mod_names)} | 3dshapes {len(shapes)} | 3D_Models "
          f"{sum(len(v) for v in m3d.values())} {exts}")
    section("symbols in .lib but not .kicad_sym", lib - ks)
    section("symbols in .kicad_sym but not .lib", ks - lib)
    section(".lib symbols without .dcm $CMP", lib - dcm)
    section(".dcm $CMP without .lib symbol", dcm - lib)
    dcm_bad, in_cmp = [], False
    for i, ln in enumerate(L.dcm.text.split("\n")[1:], start=2):
        if in_cmp:
            in_cmp = not ln.startswith("$ENDCMP")
            if in_cmp and ln[:1] not in ("D", "K", "F", "", "#"):
                dcm_bad.append(f"line {i}: unexpected {ln[:40]!r} inside $CMP")
        elif ln.startswith("$CMP"):
            in_cmp = True
        elif not ln.startswith("#") and not (i == len(L.dcm.text.split("\n")) and ln == ""):
            dcm_bad.append(f"line {i}: {ln[:40]!r} outside $CMP (KiCad: '$CMP command expected' -> "
                           f".lib+.dcm fail to load)")
    section(".dcm lines KiCad rejects", dcm_bad)
    pretty, mods, idx = set(L.pretty_names), set(L.mod_names), set(L.mod_index)
    section(".pretty footprints missing from .mod $MODULE", pretty - mods)
    section(".mod $MODULE blocks missing from .pretty", mods - pretty)
    section(".mod $MODULE blocks missing from $INDEX", mods - idx)
    section(".mod $INDEX entries without $MODULE", idx - mods)
    dup = [n for n in mods if L.mod_names.count(n) > 1]
    section("duplicate .mod $MODULE blocks", dup)
    endlib = L.mod.text.find("\n$EndLIBRARY")
    section(".mod $MODULE blocks placed after the first $EndLIBRARY",
            [n for n, _, pos in L.mod_modules if endlib >= 0 and pos > endlib])
    section("3dshapes models without a 3D_Models counterpart (by stem)", set(shapes) - set(m3d))
    section("3D_Models files without a 3dshapes counterpart (by stem)",
            [", ".join(v) for k, v in m3d.items() if k not in shapes])
    bad_refs, abs_refs, inner, unparse = [], [], [], []
    for p in sorted(L.pretty.glob("*.kicad_mod")):
        raw = p.read_bytes()
        if raw.startswith(b"\xef\xbb\xbf"):
            unparse.append(f"{p.name}: UTF-8 BOM (KiCad 10 'Unable to load library' for the whole .pretty)")
        t = read_text(p)
        try:
            parse_sexpr(t, single=True)
        except (SexprError, IndexError, ValueError) as e:
            unparse.append(f"{p.name}: {e}")
        m = re.search(r'\((?:module|footprint)\s+(?:"((?:[^"\\]|\\.)*)"|([^\s()]+))', t)
        iname = m and (m.group(1) if m.group(1) is not None else m.group(2))
        if iname and iname != p.stem:
            inner.append(f"{p.name}: internal name {iname}")
        for q, b in re.findall(r'\(model\s+(?:"((?:[^"\\]|\\.)*)"|([^\s()]+))', t):
            ref = (q or b).strip()
            fname = re.split(r"[\\/]", ref)[-1]
            if re.match(r"^[A-Za-z]:[\\/]", ref):
                abs_refs.append(f"{p.name}: {ref}")
            if not (L.shapes / fname).exists():
                bad_refs.append(f"{p.name}: {ref}")
    section(".pretty model refs pointing at files missing from 3dshapes", bad_refs)
    section(".pretty model refs using absolute paths", abs_refs)
    section(".pretty files whose internal name differs from the file name", inner)
    section(".pretty files that are not loadable as-is", unparse)
    section(".mod $SHAPE3D refs pointing at missing files",
            [f"{m.group(1)}" for m in re.finditer(r'^Na "([^"]+)"', L.mod.text, re.M)
             if not (L.root / m.group(1)).exists()])
    fpref = []
    blocks = list(re.finditer(r'^[ \t]*\(symbol "((?:[^"\\]|\\.)*)"', L.ks.text, re.M))
    for i, m in enumerate(blocks):
        if m.group(1) not in ks:
            continue
        seg = L.ks.text[m.end(): blocks[i + 1].start() if i + 1 < len(blocks) else len(L.ks.text)]
        fm = re.search(r'\(property\s+"Footprint"\s+"((?:[^"\\]|\\.)*)"', seg)
        if fm and fm.group(1):
            v = fm.group(1)
            lib_, _, base = v.rpartition(":")
            if (lib_ and lib_ != LIBNAME) or (base not in pretty and base not in mods):
                fpref.append(f".kicad_sym {m.group(1)}: Footprint {v!r}")
    for n, b in L.lib_defs.items():
        fm = re.search(r'^F2 "([^"]*)"', b, re.M)
        if fm and fm.group(1):
            lib_, _, base = fm.group(1).rpartition(":")
            if (lib_ and lib_ != LIBNAME) or (base not in pretty and base not in mods):
                fpref.append(f".lib {n}: F2 {fm.group(1)!r}")
    section("symbol Footprint properties pointing at missing footprints / other libraries", fpref)
    section("library symbols absent from LIBRARY_NOTES.md", (ks | lib) - tnorm)
    section("library footprints absent from LIBRARY_NOTES.md", (pretty | mods) - tnorm)
    section("3D models absent from LIBRARY_NOTES.md", [s for s in set(shapes) | set(m3d) if s not in tnorm])
    # Inventory rows referencing absent things.
    inv_bad, in_inv = [], False
    cols: list[str] = []
    for line in notes.split("\n"):
        if line.startswith("#"):
            in_inv = False
        if line.startswith("|") and re.search(r"\|\s*Symbol\s*\|", line) and "3D Model" in line and "Footprint" in line:
            cols = [c.strip() for c in line.strip().strip("|").split("|")]
            in_inv = True
            continue
        if not in_inv or not line.startswith("|") or set(line) <= set("|-: "):
            continue
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        row = dict(zip(cols, cells))
        for col, ok in (("Symbol", lambda t: t in ks or t in lib),
                        ("Footprint", lambda t: t.split(":")[-1].removesuffix(".kicad_mod") in pretty | mods),
                        ("3D Model", lambda t: Path(t).stem in shapes or Path(t).stem in m3d)):
            for c in [k for k in cols if k.startswith(col)]:
                for t in re.findall(r"`([^`]+)`", row.get(c, "")):
                    if t.strip().endswith("/"):
                        continue
                    if not ok(t.strip()):
                        inv_bad.append(f"{col} `{t}` (row: {cells[0]})")
        fmtc = row.get("Format", "").lower()
        for t in re.findall(r"`([^`]+)`", row.get("Symbol", "")):
            have = (t in ks, t in lib)
            if "both" in fmtc and not all(have):
                inv_bad.append(f"Format 'both' but `{t}` in .kicad_sym={have[0]} .lib={have[1]}")
    section("LIBRARY_NOTES.md inventory references to absent items / wrong Format", inv_bad)
    print(f"\n=== {issues} issue(s) ===")
    return 1 if issues else 0


# --------------------------------------------------------------------------
# --retire (moves only; never deletes; never lists .recycle-bin)
# --------------------------------------------------------------------------
def retire(zips: list[str], include_work: bool, apply: bool) -> int:
    dest = RECYCLE / f"library-retired-{_dt.date.today():%Y%m%d}"
    items = []
    for z in zips:
        name = Path(z).name
        if (TEMP / name).exists():
            items.append(TEMP / name)
        items += [p for p in TEMP.glob(f"_*_extracted/{Path(z).stem}") if p.is_dir()]
    if include_work:
        items += [p for p in [TEMP / "_import_work", *TEMP.glob("_import_backup_*")] if p.exists()]
    if not items:
        print("retire: nothing to move")
        return 0
    for p in items:
        tgt = dest / p.relative_to(TEMP)
        if tgt.exists():
            print(f"retire: destination exists, refusing: {tgt.relative_to(REPO)}", file=sys.stderr)
            return 2
    for p in items:
        tgt = dest / p.relative_to(TEMP)
        print(f"{'MOVE' if apply else 'would move'} {p.relative_to(REPO)} -> {tgt.relative_to(REPO)}")
        if apply:
            tgt.parent.mkdir(parents=True, exist_ok=True)
            shutil.move(str(p), str(tgt))
    return 0


# --------------------------------------------------------------------------
# main
# --------------------------------------------------------------------------
def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("zips", nargs="*", help="vendor zip(s) for ONE part (e.g. CAD zip + separate 3D-model zip)")
    ap.add_argument("--apply", action="store_true", help="write changes (default: dry run)")
    ap.add_argument("--check-notes", action="store_true", help="read-only LIBRARY_NOTES.md / four-format audit")
    ap.add_argument("--retire", action="store_true", help="move temp/ zip copies + extracted dirs to .recycle-bin "
                                                          "(prints the moves unless --apply)")
    ap.add_argument("--include-work", action="store_true", help="with --retire: also move temp/_import_work and backups")
    ap.add_argument("--footprint-name", help="rename the (single) source footprint")
    ap.add_argument("--model-name", help="rename the (single) source 3D model (stem, no extension)")
    ap.add_argument("--source", help="override source detection (samacsys, snapeda, cadenas, ...)")
    ap.add_argument("--legacy-symbol-source", choices=("vendor", "generated"), default="vendor",
                    help="use the vendor .lib/.dcm when supplied (default) or generate from .kicad_sym")
    ap.add_argument("--legacy-footprint-source", choices=("vendor", "generated"), default="vendor",
                    help="use the vendor .mod when supplied (default) or generate from .kicad_mod")
    ap.add_argument("--pretty-format", choices=("raw", "upgraded"), default="raw",
                    help="raw vendor .kicad_mod bytes (library convention, default) or kicad-cli upgraded")
    ap.add_argument("--footprint-ref-style", choices=("prefixed", "bare"), default="prefixed",
                    help="symbol Footprint property style: SamacSys_Parts:<fp> (default, NONARY) or <fp>")
    ap.add_argument("--fill-gaps", action="store_true", help="(reserved) fill missing formats of existing parts")
    ap.add_argument("--kicad-cli", default=DEFAULT_CLI)
    a = ap.parse_args(argv)
    if a.check_notes:
        return check_notes()
    if a.retire:
        return retire(a.zips, a.include_work, a.apply)
    if not a.zips:
        ap.error("give at least one zip (or --check-notes / --retire)")
    work = TEMP / "_import_work" / _dt.datetime.now().strftime("%Y%m%d-%H%M%S-%f")
    work.mkdir(parents=True)
    try:
        cli = Cli(a.kicad_cli, work)
        imp = Importer(a, cli, Library())
        imp.detect()
        plan = imp.plan_all()
        stage_log = stage_sources(imp, a.apply and not plan.errors)
        apply_log = []
        if a.apply and not plan.errors:
            apply_log = apply_plan(imp, plan)
        report(imp, plan, stage_log, apply_log, a.apply and not plan.errors)
        print(f"(work files: {work.relative_to(REPO)})")
        return 1 if plan.errors else 0
    except (ImportFailure, ConversionError, SexprError) as ex:
        print(f"FAILED: {ex}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    sys.exit(main())
