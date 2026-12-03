#!/usr/bin/env python3
"""Structural repair of SamacSys_Parts.kicad_sym (see .copilot/agent-scripts/index.md).

Dry-run by default: reports every structural defect and the repair it would make.
--apply validates the repaired text with kicad-cli (library load + per-symbol SVG
export) and only then writes it in place, after backing the original up to
<lib dir>/temp/_repair_backup_<UTC timestamp>/.

Repairs are located by content and symbol name (never by line number), so the
script can be re-run after other symbols are appended. Running it on an already
repaired file reports "no changes" and writes nothing.

Defect classes handled:
  unterminated-string  "...0.11\" (id 4)" - SamacSys exporter dropped the closing
                       quote after an inch mark; full text recovered from the .dcm
                       when it starts with the surviving text, else the string is
                       closed after the inch mark.
  reversed-block       a top-level symbol block stored with its lines in reverse
                       order; restored by reversing it back.
  spliced-symbol       a complete top-level symbol nested inside another symbol
                       (inside a property, or before the host's closing lines);
                       moved out to just after its host block.
  stray-root-close     a line holding only ")" that closes the library root early;
                       removed.
  missing-root-close   library root not closed at EOF; ")" appended.
Anything else is reported as unresolved and blocks --apply.
"""
import argparse
import datetime
import difflib
import hashlib
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile

REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
LIB_DIR = os.path.join(REPO_ROOT, "src", "Electronics", "Library")
DEFAULT_LIB = os.path.join(LIB_DIR, "SamacSys_Parts.kicad_sym")
DEFAULT_CLI = r"C:\Program Files\KiCad\10.0\bin\kicad-cli.exe"

UNIT_SUFFIX_RE = re.compile(r"_\d+_\d+$")
OPENER_RE = re.compile(r'^(\s*)\(symbol "((?:[^"\\]|\\.)*)"')
HEADER_TOKENS = {"version", "generator", "generator_version"}
UNTERMINATED_PROP_RE = re.compile(
    r'^(?P<pre>\s*\(property "(?P<key>(?:[^"\\]|\\.)*)" ")'
    r'(?P<val>(?:[^"\\]|\\.)*?)\\"(?P<post> \(id \d+\).*)$'
)
DESCRIPTION_KEYS = {"Description", "ki_description"}


class RepairError(Exception):
    pass


# ---------------------------------------------------------------- lexing --

def scan_line(line):
    """Tokenise one line with KiCad DSNLEXER rules (strings end on the same line).

    Returns (tokens, unterminated). Each token is (kind, value, col) with kind in
    "(", ")", "str", "atom".
    """
    toks = []
    i, n = 0, len(line)
    while i < n:
        c = line[i]
        if c in " \t\r\n":
            i += 1
        elif c == "(" or c == ")":
            toks.append((c, c, i))
            i += 1
        elif c == '"':
            j = i + 1
            buf = []
            while j < n:
                if line[j] == "\\" and j + 1 < n:
                    buf.append(line[j + 1])
                    j += 2
                    continue
                if line[j] == '"':
                    break
                buf.append(line[j])
                j += 1
            if j >= n:
                return toks, True
            toks.append(("str", "".join(buf), i))
            i = j + 1
        else:
            j = i
            while j < n and line[j] not in ' \t\r\n()"':
                j += 1
            toks.append(("atom", line[i:j], i))
            i = j
    return toks, False


def line_delta(line):
    toks, _ = scan_line(line)
    return sum(1 if t[0] == "(" else -1 if t[0] == ")" else 0 for t in toks)


def kicad_escape(text):
    return text.replace("\\", "\\\\").replace('"', '\\"')


def kicad_unescape(text):
    return re.sub(r"\\(.)", r"\1", text)


def opener_name(line):
    m = OPENER_RE.match(line)
    if not m:
        return None
    return kicad_unescape(m.group(2))


def is_unit_name(name):
    return bool(UNIT_SUFFIX_RE.search(name))


# ------------------------------------------------------------ structure --

class Frame:
    __slots__ = ("head", "name", "open_line", "open_col", "close_line", "close_col",
                 "parent", "children", "first_on_line")

    def __init__(self, head, name, open_line, open_col, parent, first_on_line):
        self.head = head
        self.name = name
        self.open_line = open_line
        self.open_col = open_col
        self.close_line = None
        self.close_col = None
        self.parent = parent
        self.children = []
        self.first_on_line = first_on_line


def parse_structure(lines):
    """Build a frame tree. Tolerates early root closes (records them) and stray closers."""
    events = []
    root = None
    stack = []
    pending_head = None
    last_tok_on_line = {}
    for ln, line in enumerate(lines):
        toks, unterminated = scan_line(line)
        if unterminated:
            events.append(("unterminated-string", ln))
        if toks:
            last_tok_on_line[ln] = toks[-1][2]
        for idx, (kind, val, col) in enumerate(toks):
            if pending_head is not None:
                frame = pending_head
                pending_head = None
                if kind == "atom":
                    frame.head = val
                    if idx + 1 < len(toks) and toks[idx + 1][0] == "str":
                        frame.name = toks[idx + 1][1]
            if kind == "(":
                parent = stack[-1] if stack else None
                if parent is None and root is not None:
                    events.append(("root-reopened", ln))
                    parent = root
                    stack.append(root)
                frame = Frame(None, None, ln, col, parent, idx == 0)
                if parent is not None:
                    parent.children.append(frame)
                elif root is None:
                    root = frame
                stack.append(frame)
                pending_head = frame
            elif kind == ")":
                if not stack:
                    events.append(("negative-depth", ln))
                    continue
                frame = stack.pop()
                frame.close_line = ln
                frame.close_col = col
                if frame is root and not stack:
                    events.append(("root-closed", ln))
    if stack:
        events.append(("unclosed-at-eof", len(lines) - 1))
    return root, events, last_tok_on_line


def frame_ends_line(frame, last_tok_on_line):
    return frame.close_line is not None and last_tok_on_line.get(frame.close_line) == frame.close_col


def orig_span(lines, a, b=None):
    """1-based original line number(s) of lines[a..b] (falls back to current position)."""
    b = a if b is None else b
    nums = [getattr(lines[i], "origin", i) for i in range(a, b + 1)]
    nums = [n for n in nums if n is not None] or [a]
    lo, hi = min(nums) + 1, max(nums) + 1
    return lo if lo == hi and b == a else "%d-%d" % (lo, hi)


# ------------------------------------------------------------- .dcm read --

def read_dcm_descriptions(dcm_path):
    desc = {}
    if not dcm_path or not os.path.isfile(dcm_path):
        return desc
    cur = None
    with open(dcm_path, encoding="utf-8", newline="") as fh:
        for raw in fh.read().split("\n"):
            line = raw.rstrip("\r")
            if line.startswith("$CMP "):
                cur = line[5:].strip()
            elif line.startswith("$ENDCMP"):
                cur = None
            elif cur is not None and line.startswith("D "):
                desc[cur] = line[2:]
    return desc


# --------------------------------------------------------------- repairs --

def nearest_top_level_name(lines, ln):
    for k in range(ln, -1, -1):
        name = opener_name(lines[k])
        if name is not None and not is_unit_name(name):
            return name
    return None


def fix_unterminated_strings(lines, dcm_desc, log, unresolved):
    out = list(lines)
    for ln, line in enumerate(out):
        _, unterminated = scan_line(line)
        if not unterminated:
            continue
        m = UNTERMINATED_PROP_RE.match(line)
        if not m:
            unresolved.append({"type": "unterminated-string", "line": ln + 1,
                               "symbol": nearest_top_level_name(out, ln),
                               "text": line.strip()[:120]})
            continue
        sym = nearest_top_level_name(out, ln)
        surviving = kicad_unescape(m.group("val")) + '"'
        new_val = surviving
        source = "closed string after inch mark"
        if m.group("key") in DESCRIPTION_KEYS and sym in dcm_desc and dcm_desc[sym].startswith(surviving):
            new_val = dcm_desc[sym]
            source = ".dcm description"
        fixed = m.group("pre") + kicad_escape(new_val) + '"' + m.group("post")
        _, still_bad = scan_line(fixed)
        if still_bad or line_delta(fixed) != line_delta(m.group("pre") + '"' + m.group("post")):
            unresolved.append({"type": "unterminated-string", "line": ln + 1, "symbol": sym,
                               "text": line.strip()[:120]})
            continue
        out[ln] = fixed
        log.append({"type": "unterminated-string", "symbol": sym, "line": orig_span(lines, ln),
                    "property": m.group("key"), "source": source,
                    "before": line.strip(), "after": fixed.strip()})
    return out


def try_reverse_block(lines, end_ln):
    """Lines[s..end_ln] stored reversed with the opener last. Return s or None."""
    name = opener_name(lines[end_ln])
    depth = 0
    for s in range(end_ln, -1, -1):
        toks, unterminated = scan_line(lines[s])
        if unterminated:
            return None
        depth += sum(1 if t[0] == "(" else -1 if t[0] == ")" else 0 for t in toks)
        if depth <= 0:
            if depth < 0 or s == end_ln or lines[s].strip() != ")":
                return None
            candidate = list(reversed(lines[s:end_ln + 1]))
            root, events, _ = parse_structure(candidate)
            if root is None or root.head != "symbol" or root.name != name:
                return None
            if any(e[0] != "root-closed" for e in events) or root.close_line != len(candidate) - 1:
                return None
            if not any(c.head == "pin" for c in iter_frames(root)):
                return None
            return s
    return None


def iter_frames(frame):
    stack = [frame]
    while stack:
        f = stack.pop()
        yield f
        stack.extend(f.children)


def fix_reversed_block(lines, log):
    for ln, line in enumerate(lines):
        name = opener_name(line)
        if name is None or is_unit_name(name):
            continue
        p = ln - 1
        while p >= 0 and not lines[p].strip():
            p -= 1
        if p < 0 or line_delta(lines[p]) <= 0:
            continue
        s = try_reverse_block(lines, ln)
        if s is None:
            continue
        new = lines[:s] + list(reversed(lines[s:ln + 1])) + lines[ln + 1:]
        log.append({"type": "reversed-block", "symbol": name, "lines": orig_span(lines, s, ln),
                    "line_count": ln - s + 1})
        return new
    return None


def dedent_spliced(block):
    """Remove the tab prefix a splice added in front of a space-indented block.

    Only applies when every line shares a leading-tab prefix and nothing after that
    prefix is tab-indented (mixed tab+space indentation is the splice signature).
    Otherwise the block is moved verbatim.
    """
    nonblank = [b for b in block if b.strip()]
    if not nonblank:
        return list(block), False
    prefix = os.path.commonprefix([re.match(r"^\t*", b).group(0) for b in nonblank])
    if not prefix or any(b[len(prefix):].startswith("\t") for b in nonblank):
        return list(block), False
    out = []
    for b in block:
        o = OLine(b[len(prefix):] if b.strip() else b)
        o.origin = getattr(b, "origin", None)
        out.append(o)
    return out, True


def is_unit_of(frame, owner):
    return (frame.parent is owner and frame.name is not None and owner.name is not None
            and re.fullmatch(re.escape(owner.name) + r"_\d+_\d+", frame.name) is not None)


def is_foreign_symbol(frame, host):
    return frame is not host and frame.head == "symbol" and not is_unit_of(frame, host)


def outermost_foreign_symbols(host):
    """Foreign symbol blocks nested in host, excluding ones nested in another foreign block."""
    out = []
    stack = list(reversed(host.children))
    while stack:
        f = stack.pop()
        if is_foreign_symbol(f, host):
            out.append(f)
            continue
        stack.extend(reversed(f.children))
    return out


def fix_spliced_symbols(lines, log, unresolved):
    root, _, last_tok = parse_structure(lines)
    if root is None:
        return None
    for host in root.children:
        if host.head != "symbol":
            continue
        foreign = outermost_foreign_symbols(host)
        if not foreign:
            continue
        if host.close_line is None or not frame_ends_line(host, last_tok):
            unresolved.append({"type": "spliced-symbol", "host": host.name, "symbols": [g.name for g in foreign],
                               "reason": "host block close not at end of a line"})
            return None
        bad = [g.name for g in foreign
               if g.close_line is None or not g.first_on_line or not frame_ends_line(g, last_tok)]
        if bad:
            unresolved.append({"type": "spliced-symbol", "host": host.name, "symbols": bad,
                               "reason": "spliced block not line-delimited"})
            return None
        moved = []
        remove = set()
        for g in foreign:
            block, dedented = dedent_spliced(lines[g.open_line:g.close_line + 1])
            moved.append(block)
            remove.update(range(g.open_line, g.close_line + 1))
            log.append({"type": "spliced-symbol", "symbol": g.name, "host": host.name,
                        "inside": g.parent.head + (' "%s"' % g.parent.name if g.parent.name else ""),
                        "lines": orig_span(lines, g.open_line, g.close_line),
                        "splice_indent_removed": dedented})
        new = []
        for i, l in enumerate(lines):
            if i in remove:
                continue
            new.append(l)
            if i == host.close_line:
                for block in moved:
                    new.extend(block)
        return new
    return None


def fix_root_closers(lines, log, unresolved):
    root, events, last_tok = parse_structure(lines)
    for kind, ln in events:
        if kind not in ("root-closed", "negative-depth"):
            continue
        rest = any(l.strip() for l in lines[ln + 1:])
        if not rest:
            continue
        if lines[ln].strip() == ")":
            sym = nearest_top_level_name(lines, ln)
            log.append({"type": "stray-root-close", "line": orig_span(lines, ln), "after_symbol": sym})
            return lines[:ln] + lines[ln + 1:]
        unresolved.append({"type": "root-closed-early", "line": orig_span(lines, ln),
                           "text": lines[ln].strip()[:120]})
        return None
    if any(kind == "unclosed-at-eof" for kind, _ in events) and root is not None:
        depth = sum(line_delta(l) for l in lines)
        if depth == 1:
            new = list(lines)
            tail = len(new)
            while tail > 0 and not new[tail - 1].strip():
                tail -= 1
            new.insert(tail, ")\r" if tail and new[tail - 1].endswith("\r") else ")")
            log.append({"type": "missing-root-close", "line": tail + 1})
            return new
    return None


# ------------------------------------------------------------ validation --

def validate_structure(lines):
    problems = []
    root, events, _ = parse_structure(lines)
    for kind, ln in events:
        if kind == "root-closed" and not any(l.strip() for l in lines[ln + 1:]):
            continue
        problems.append("%s at line %d" % (kind, ln + 1))
    if root is None or root.head != "kicad_symbol_lib":
        problems.append("root is not kicad_symbol_lib")
        return problems, []
    names = []
    stray_items = []
    for child in root.children:
        if child.head in HEADER_TOKENS:
            continue
        if child.head != "symbol":
            stray_items.append(child.open_line + 1)
            continue
        names.append(child.name)
        for g in iter_frames(child):
            if g is child or g.head != "symbol":
                continue
            if g.parent is not child or not re.fullmatch(re.escape(child.name) + r"_\d+_\d+", g.name or ""):
                problems.append('nested symbol "%s" in "%s" at line %d' % (g.name, child.name, g.open_line + 1))
    if stray_items:
        problems.append("%d non-symbol item(s) at library root, lines %d-%d"
                        % (len(stray_items), min(stray_items), max(stray_items)))
    seen = set()
    for n in names:
        if n in seen:
            problems.append('duplicate symbol name "%s"' % n)
        seen.add(n)
    return problems, names


class OLine(str):
    """A line that remembers its 0-based line index in the original file."""


def tag_lines(lines):
    out = []
    for i, l in enumerate(lines):
        o = OLine(l)
        o.origin = i
        out.append(o)
    return out


def change_summary(original_lines, repaired_lines, log):
    """Classify every top-level block of the repaired file by line provenance."""
    root, _, _ = parse_structure(repaired_lines)
    spliced = {r["symbol"]: r for r in log if r["type"] == "spliced-symbol"}
    blocks = {"untouched": [], "relocated_verbatim": [], "relocated_splice_indent_removed": [],
              "content_changed": {}}
    for child in (root.children if root is not None else []):
        if child.head != "symbol" or child.close_line is None:
            continue
        origins = [getattr(l, "origin", None) for l in repaired_lines[child.open_line:child.close_line + 1]]
        body = repaired_lines[child.open_line:child.close_line + 1]
        contiguous = None not in origins and all(b == a + 1 for a, b in zip(origins, origins[1:]))
        verbatim = contiguous and all(str(l) == original_lines[o] for l, o in zip(body, origins))
        dedented = contiguous and all(original_lines[o].endswith(str(l)) and
                                      original_lines[o][:len(original_lines[o]) - len(l)].strip("\t") == ""
                                      for l, o in zip(body, origins))
        if child.name in spliced and verbatim:
            blocks["relocated_verbatim"].append(child.name)
        elif child.name in spliced and dedented:
            blocks["relocated_splice_indent_removed"].append(child.name)
        elif verbatim:
            blocks["untouched"].append(child.name)
        else:
            edited = sum(1 for o in origins if o is None)
            known = [(p, o) for p, o in enumerate(origins) if o is not None]
            steps = [(o2 - o1, p2 - p1) for (p1, o1), (p2, o2) in zip(known, known[1:])]
            descending = bool(steps) and all(do == -dp for do, dp in steps)
            parts = []
            if edited:
                parts.append("%d line(s) edited" % edited)
            if descending:
                parts.append("line order reversed back")
            elif any(do != dp for do, dp in steps):
                parts.append("non-adjacent original lines rejoined")
            blocks["content_changed"][child.name] = "; ".join(parts)
    kept = {getattr(l, "origin", None) for l in repaired_lines}
    removed = [i + 1 for i in range(len(original_lines)) if i not in kept]
    blocks["removed_original_lines"] = [{"line": i, "text": original_lines[i - 1]} for i in removed]
    blocks["inserted_or_edited_lines"] = sum(1 for l in repaired_lines if getattr(l, "origin", None) is None)
    return blocks


def repair(lines, dcm_desc):
    log, unresolved = [], []
    lines = fix_unterminated_strings(lines, dcm_desc, log, unresolved)
    for _ in range(1000):
        new = fix_reversed_block(lines, log)
        if new is None:
            new = fix_spliced_symbols(lines, log, unresolved)
        if new is None:
            new = fix_root_closers(lines, log, unresolved)
        if new is None:
            break
        lines = new
    else:
        raise RepairError("repair loop did not converge")
    return lines, log, unresolved


# -------------------------------------------------------------- kicad-cli --

def run_cli(cli, args):
    r = subprocess.run([cli] + args, capture_output=True, text=True)
    return r.returncode, (r.stdout + r.stderr).strip()


def kicad_validate(cli, text, names, per_symbol):
    result = {"library_load": None, "svg_count": 0, "symbol_failures": []}
    with tempfile.TemporaryDirectory(prefix="repair_kicad_sym_") as tmp:
        path = os.path.join(tmp, "SamacSys_Parts.kicad_sym")
        with open(path, "w", encoding="utf-8", newline="") as fh:
            fh.write(text)
        out = os.path.join(tmp, "svg")
        rc, msg = run_cli(cli, ["sym", "export", "svg", "-o", out, path])
        result["library_load"] = {"exit": rc, "output": msg[-400:]}
        result["svg_count"] = len([f for f in os.listdir(out) if f.endswith(".svg")]) if os.path.isdir(out) else 0
        if per_symbol and rc == 0:
            for n in names:
                one = os.path.join(tmp, "one")
                shutil.rmtree(one, ignore_errors=True)
                rc1, msg1 = run_cli(cli, ["sym", "export", "svg", "-s", n, "-o", one, path])
                count = len(os.listdir(one)) if os.path.isdir(one) else 0
                if rc1 != 0 or count == 0:
                    result["symbol_failures"].append({"symbol": n, "exit": rc1, "output": msg1[-300:]})
    return result


# ----------------------------------------------- pin comparison vs .lib --

def parse_sexpr(text):
    toks = re.finditer(r'\(|\)|"(?:[^"\\]|\\.)*"|[^\s()"]+', text)
    stack = [[]]
    for m in toks:
        t = m.group(0)
        if t == "(":
            stack.append([])
        elif t == ")":
            done = stack.pop()
            stack[-1].append(done)
        elif t.startswith('"'):
            stack[-1].append(("S", kicad_unescape(t[1:-1])))
        else:
            stack[-1].append(t)
    return stack[0][0]


def sval(x):
    return x[1] if isinstance(x, tuple) else x


def symbols_from_lib(tree):
    out = {}
    for item in tree[1:]:
        if isinstance(item, list) and item and item[0] == "symbol":
            out[sval(item[1])] = item
    return out


def extract_symbol(sym):
    name = sval(sym[1])
    props = {}
    pins = []
    units = set()

    def walk(node, unit, body):
        for it in node[2:] if node is sym else node[2:]:
            if not isinstance(it, list) or not it:
                continue
            if it[0] == "property" and node is sym:
                props[sval(it[1])] = sval(it[2])
            elif it[0] == "symbol":
                m = re.search(r"_(\d+)_(\d+)$", sval(it[1]))
                u, b = (int(m.group(1)), int(m.group(2))) if m else (0, 0)
                units.add(u)
                walk(it, u, b)
            elif it[0] == "pin":
                pin = {"type": it[1], "shape": it[2], "unit": unit, "body": body, "hide": False}
                for sub in it[3:]:
                    if isinstance(sub, list) and sub:
                        if sub[0] == "at":
                            pin["x"] = round(float(sub[1]), 3)
                            pin["y"] = round(float(sub[2]), 3)
                            pin["angle"] = int(float(sub[3])) if len(sub) > 3 else 0
                        elif sub[0] == "length":
                            pin["length"] = round(float(sub[1]), 3)
                        elif sub[0] == "name":
                            pin["name"] = sval(sub[1])
                        elif sub[0] == "number":
                            pin["number"] = sval(sub[1])
                        elif sub[0] == "hide":
                            pin["hide"] = len(sub) < 2 or sub[1] == "yes"
                    elif sub == "hide":
                        pin["hide"] = True
                pins.append(pin)

    walk(sym, 0, 0)
    multi = len([u for u in units if u > 0]) > 1
    norm = []
    for p in pins:
        unit = p["unit"] if multi else 1
        body = p["body"] or 1
        norm.append((p.get("number"), p.get("name"), p["type"], p["shape"], p.get("x"), p.get("y"),
                     p.get("angle"), p.get("length"), p["hide"], unit, body))
    return name, props, sorted(norm, key=lambda t: tuple(str(v) for v in t))


def build_lib_reference(cli, lib_path, dcm_path, tmp):
    """Upgrade a sanitised temp copy of the legacy .lib/.dcm (repo files untouched)."""
    with open(lib_path, encoding="utf-8", newline="") as fh:
        lib = fh.read()
    lib = re.sub(r"(?m)^#(DEF )", r"#\n\1", lib)
    with open(os.path.join(tmp, "ref.lib"), "w", encoding="utf-8", newline="") as fh:
        fh.write(lib)
    if dcm_path and os.path.isfile(dcm_path):
        with open(dcm_path, encoding="utf-8", newline="") as fh:
            dcm = "\n".join(l for l in fh.read().split("\n") if l.strip()) + "\n"
        with open(os.path.join(tmp, "ref.dcm"), "w", encoding="utf-8", newline="") as fh:
            fh.write(dcm)
    out = os.path.join(tmp, "ref.kicad_sym")
    rc, msg = run_cli(cli, ["sym", "upgrade", "-o", out, os.path.join(tmp, "ref.lib")])
    if rc != 0:
        raise RepairError("kicad-cli could not upgrade sanitised .lib copy: " + msg)
    with open(out, encoding="utf-8") as fh:
        return parse_sexpr(fh.read())


def compare_with_lib(cli, text, lib_path, dcm_path):
    with tempfile.TemporaryDirectory(prefix="repair_kicad_sym_cmp_") as tmp:
        ref = symbols_from_lib(build_lib_reference(cli, lib_path, dcm_path, tmp))
        src = os.path.join(tmp, "repaired.kicad_sym")
        with open(src, "w", encoding="utf-8", newline="") as fh:
            fh.write(text)
        norm = os.path.join(tmp, "normalised.kicad_sym")
        rc, msg = run_cli(cli, ["sym", "upgrade", "--force", "-o", norm, src])
        if rc != 0:
            raise RepairError("kicad-cli could not re-save repaired library: " + msg)
        with open(norm, encoding="utf-8") as fh:
            mine = symbols_from_lib(parse_sexpr(fh.read()))
    report = {"only_in_kicad_sym": sorted(set(mine) - set(ref)),
              "only_in_lib": sorted(set(ref) - set(mine)),
              "pin_mismatch": {}, "property_mismatch": {}, "compared": 0}
    for name in sorted(set(mine) & set(ref)):
        report["compared"] += 1
        _, p1, pins1 = extract_symbol(mine[name])
        _, p2, pins2 = extract_symbol(ref[name])
        if pins1 != pins2:
            only1 = [p for p in pins1 if p not in pins2]
            only2 = [p for p in pins2 if p not in pins1]
            report["pin_mismatch"][name] = {"kicad_sym": only1, "lib": only2}
        diffs = {k: [p1[k], p2[k]] for k in sorted(set(p1) & set(p2))
                 if p1[k] != p2[k] and k in ("Reference", "Value", "Footprint", "Datasheet", "Description",
                                             "Manufacturer_Name", "Manufacturer_Part_Number")}
        if diffs:
            report["property_mismatch"][name] = diffs
    return report


# ------------------------------------------------------------------ main --

def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as fh:
        h.update(fh.read())
    return h.hexdigest()


def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("--lib", default=DEFAULT_LIB, help="target .kicad_sym (default: repo SamacSys_Parts.kicad_sym)")
    ap.add_argument("--dcm", default=None, help="companion .dcm for description recovery (default: sibling .dcm)")
    ap.add_argument("--legacy-lib", default=None, help="legacy .lib for --compare-lib (default: sibling .lib)")
    ap.add_argument("--output", help="write the repaired library to this path (dry-run otherwise)")
    ap.add_argument("--apply", action="store_true",
                    help="write in place after backing up to <lib dir>/temp/ (implies --validate)")
    ap.add_argument("--validate", action="store_true",
                    help="kicad-cli: load the repaired library and export every symbol to SVG (temp dir)")
    ap.add_argument("--compare-lib", action="store_true",
                    help="kicad-cli: compare pins/properties with the upgraded legacy .lib (temp copy)")
    ap.add_argument("--kicad-cli", default=DEFAULT_CLI)
    ap.add_argument("--diff", help="write a unified diff of the repair to this path")
    ap.add_argument("--json", help="write the machine-readable report to this path")
    args = ap.parse_args(argv)
    if args.apply:
        args.validate = True

    lib = os.path.abspath(args.lib)
    base = os.path.splitext(lib)[0]
    dcm = args.dcm or base + ".dcm"
    legacy = args.legacy_lib or base + ".lib"
    digest_before = sha256(lib)
    with open(lib, encoding="utf-8", newline="") as fh:
        original = fh.read()
    repaired, report, lines, repaired_lines, names = repair_text(original, dcm)
    report = dict({"library": lib, "sha256_before": digest_before}, **report)
    print("Library: %s" % lib)
    print_report(report)
    problems, unresolved = report["remaining_problems"], report["unresolved"]

    ok = not problems and not unresolved
    if args.validate or args.compare_lib:
        if not os.path.isfile(args.kicad_cli):
            print("kicad-cli not found: %s" % args.kicad_cli)
            return 2
    if args.validate:
        v = kicad_validate(args.kicad_cli, repaired, names, per_symbol=True)
        report["kicad_validation"] = v
        print("kicad-cli library load: exit %s, %d SVGs; per-symbol export failures: %d"
              % (v["library_load"]["exit"], v["svg_count"], len(v["symbol_failures"])))
        for f in v["symbol_failures"]:
            print("  - " + json.dumps(f))
        ok = ok and v["library_load"]["exit"] == 0 and not v["symbol_failures"]
    if args.compare_lib:
        c = compare_with_lib(args.kicad_cli, repaired, legacy, dcm)
        report["lib_comparison"] = c
        print_lib_comparison(c)

    for path in (args.diff, args.json, args.output):
        if path and os.path.dirname(os.path.abspath(path)):
            os.makedirs(os.path.dirname(os.path.abspath(path)), exist_ok=True)
    if args.diff:
        with open(args.diff, "w", encoding="utf-8", newline="\n") as fh:
            fh.writelines(unified_diff(lines, repaired_lines))
    if args.json:
        with open(args.json, "w", encoding="utf-8", newline="\n") as fh:
            json.dump(report, fh, indent=1)
    if args.output:
        with open(args.output, "w", encoding="utf-8", newline="") as fh:
            fh.write(repaired)
        print("Repaired copy written: %s" % args.output)

    if not ok:
        print("RESULT: NOT CLEAN - nothing applied.")
        return 2
    if not report["changed"]:
        print("RESULT: library already structurally clean - no changes.")
        return 0
    if not args.apply:
        print("RESULT: dry run - re-run with --apply to write (backup is made first).")
        return 0
    if sha256(lib) != digest_before:
        print("RESULT: library changed on disk during the run - re-run before applying.")
        return 3
    stamp = datetime.datetime.now(datetime.timezone.utc).strftime("%Y%m%dT%H%M%SZ")
    backup_dir = os.path.join(os.path.dirname(lib), "temp", "_repair_backup_" + stamp)
    os.makedirs(backup_dir, exist_ok=False)
    shutil.copy2(lib, os.path.join(backup_dir, os.path.basename(lib)))
    with open(lib, "w", encoding="utf-8", newline="") as fh:
        fh.write(repaired)
    print("Backup: %s" % os.path.join(backup_dir, os.path.basename(lib)))
    print("RESULT: applied.")
    return 0


def unified_diff(before_lines, after_lines):
    return difflib.unified_diff([l + "\n" for l in before_lines], [l + "\n" for l in after_lines],
                                "original", "repaired", n=2)


def repair_text(original, dcm_path):
    """Repair .kicad_sym text. Returns (repaired, report, lines, repaired_lines, symbol_names)."""
    # Split on LF only; a CR stays inside its line, so mixed endings round-trip byte-exactly.
    trailing = original.endswith("\n")
    lines = original.split("\n")
    if trailing:
        lines = lines[:-1]
    pre_problems, _ = validate_structure(lines)
    repaired_lines, log, unresolved = repair(tag_lines(lines), read_dcm_descriptions(dcm_path))
    problems, names = validate_structure(repaired_lines)
    repaired = "\n".join(repaired_lines) + ("\n" if trailing else "")
    summary = change_summary(lines, repaired_lines, log)
    report = {"symbols": len(names), "defects_before": pre_problems, "repairs": log, "unresolved": unresolved,
              "remaining_problems": problems, "change_summary": summary, "changed": repaired != original}
    return repaired, report, lines, repaired_lines, names


def print_lib_comparison(c):
    print("Compared with legacy .lib: %d symbols; pin mismatches: %d; property mismatches: %d"
          % (c["compared"], len(c["pin_mismatch"]), len(c["property_mismatch"])))
    print("  only in .kicad_sym: %s" % (", ".join(c["only_in_kicad_sym"]) or "none"))
    print("  only in .lib: %s" % (", ".join(c["only_in_lib"]) or "none"))
    for n, m in c["pin_mismatch"].items():
        print("  pin mismatch %s: kicad_sym=%s lib=%s" % (n, m["kicad_sym"][:4], m["lib"][:4]))
    for n, m in c["property_mismatch"].items():
        print("  property mismatch %s: %s" % (n, m))


def print_report(report):
    pre_problems, log, unresolved = report["defects_before"], report["repairs"], report["unresolved"]
    summary, problems = report["change_summary"], report["remaining_problems"]
    print("Structural defects before repair: %d" % len(pre_problems))
    for p in pre_problems:
        print("  - " + p)
    print("Repairs (%d):" % len(log))
    for r in log:
        detail = ", ".join("%s=%s" % (k, v) for k, v in r.items() if k not in ("type", "before", "after"))
        print("  - %s: %s" % (r["type"], detail))
    if unresolved:
        print("UNRESOLVED (%d):" % len(unresolved))
        for u in unresolved:
            print("  - " + json.dumps(u))
    print("Top-level symbols after repair: %d (byte-identical in place: %d)"
          % (report["symbols"], len(summary["untouched"])))
    for n, how in summary["content_changed"].items():
        print("  changed: %s (%s)" % (n, how))
    for n in summary["relocated_verbatim"]:
        print("  relocated byte-identical: %s" % n)
    for n in summary["relocated_splice_indent_removed"]:
        print("  relocated, splice tab prefix removed (no other change): %s" % n)
    for r in summary["removed_original_lines"]:
        print("  removed original line %d: %r" % (r["line"], r["text"]))
    print("  inserted/edited lines: %d" % summary["inserted_or_edited_lines"])
    if problems:
        print("REMAINING STRUCTURAL PROBLEMS:")
        for p in problems:
            print("  - " + p)



if __name__ == "__main__":
    sys.exit(main())
