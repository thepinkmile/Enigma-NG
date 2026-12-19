#!/usr/bin/env python3
"""Bisect SamacSys_Parts.kicad_sym to find symbol blocks that fail to load.

Parses the giant single-line file into top-level symbol blocks (paren matching),
probes subsets with kicad-cli sym export svg, and reports failing symbols.
Usage: python bisect_kicad_sym.py <sym-file> <kicad-cli> <workdir>
"""
import os, re, subprocess, sys


def parse_blocks(text):
    """Return (header, [(name, block_text), ...], trailing) where header ends
    right before the first top-level (symbol and trailing is what follows the
    last balanced block."""
    i = text.index("(kicad_symbol_lib")
    # find first '(symbol "' that is a child of root: scan tokens
    def scan(s, start):
        depth = 0
        j = start
        n = len(s)
        while j < n:
            c = s[j]
            if c == '"':
                j += 1
                while j < n and not (s[j] == '"' and s[j-1] != "\\"):
                    j += 1
            elif c == "(":
                depth += 1
                # child of the root element sits at depth 2 (root=1)
                if depth == 2 and s[j+1:j+9] == "symbol \"":
                    return j
            elif c == ")":
                depth -= 1
                if depth == 0:
                    return -1  # root closed before any symbol
            j += 1
        return -1

    first = scan(text, i)
    header = text[:first]
    blocks = []
    j = first
    n = len(text)
    while j < n:
        # parse one balanced block starting at j (must be '(')
        depth = 0
        k = j
        while k < n:
            c = text[k]
            if c == '"':
                k += 1
                while k < n and not (text[k] == '"' and text[k-1] != "\\"):
                    k += 1
            elif c == "(":
                depth += 1
            elif c == ")":
                depth -= 1
                if depth == 0:
                    break
            k += 1
        block = text[j:k+1]
        m = re.match(r'\s*\(symbol "([^"]+)"', block)
        name = m.group(1) if m else "??"
        blocks.append((name, block))
        j = k + 1
    trailing = text[j:]
    return header, blocks, trailing


def try_load(cli, workdir, sym_path, tag):
    out = os.path.join(workdir, "svg_" + tag)
    os.makedirs(out, exist_ok=True)
    r = subprocess.run([cli, "sym", "export", "svg", "-o", out, sym_path],
                       capture_output=True, text=True, timeout=300)
    svgs = len([f for f in os.listdir(out) if f.endswith(".svg")])
    return r.returncode, svgs, (r.stderr or r.stdout)[:150]


def main():
    symfile, cli, workdir = sys.argv[1], sys.argv[2], sys.argv[3]
    os.makedirs(workdir, exist_ok=True)
    text = open(symfile, encoding="utf-8", errors="surrogateescape").read()
    if text.startswith("\ufeff"):
        text = text[1:]
    header, blocks, trailing = parse_blocks(text)
    print(f"blocks: {len(blocks)}, trailing: {trailing[:60]!r}")
    names = [n for n, _ in blocks]
    dupes = {n for n in names if names.count(n) > 1}
    print("duplicate names:", dupes or "none")

    def build(subset, path):
        parts = [header]
        idx = dict(blocks)
        for n in subset:
            parts.append(idx[n])
        parts.append(")")
        open(path, "w", encoding="utf-8", errors="surrogateescape").write("".join(parts))

    probe = os.path.join(workdir, "probe.kicad_sym")
    build(names, probe)
    rc, svgs, msg = try_load(cli, workdir, probe, "all")
    print(f"ALL: rc={rc} svgs={svgs} msg={msg!r}")
    if rc == 0:
        return
    def find_bad(subset, tag):
        build(subset, probe)
        rc, svgs, msg = try_load(cli, workdir, probe, tag)
        if rc == 0:
            return None
        if len(subset) == 1:
            return subset[0]
        mid = len(subset) // 2
        return find_bad(subset[:mid], tag + "a") or find_bad(subset[mid:], tag + "b")

    bad = find_bad(names, "bis")
    print("failing symbol:", bad)
    if bad:
        idx = dict(blocks)
        print("--- first 800 chars of failing block ---")
        print(idx[bad][:800])


if __name__ == "__main__":
    main()