#!/usr/bin/env python3
"""Bisect a legacy .lib to find DEF blocks that fail kicad-cli sym upgrade.

Usage: python bisect_lib.py <lib> <kicad-cli> <outdir>
Builds minimal libraries (header + subset of DEF blocks) and reports which
single blocks (or minimal prefix) fail. Prints summary only.
"""
import os, re, subprocess, sys

HEADER_MARKERS = ("EESchema-LIBRARY", "#encoding", "#", "DEF ")


def split_blocks(text):
    lines = text.split("\n")
    header = []
    blocks = []  # (name, [lines])
    cur = None
    i = 0
    # leading comment/header lines before first DEF
    while i < len(lines) and not lines[i].startswith("DEF "):
        header.append(lines[i])
        i += 1
    while i < len(lines):
        ln = lines[i]
        if ln.startswith("DEF "):
            cur = [ln]
            blocks.append((ln.split()[1], cur))
        elif cur is not None:
            cur.append(ln)
            if ln.startswith("ENDDEF"):
                cur = None
        i += 1
    tail = [] if cur is None else ["UNTERMINATED BLOCK: " + blocks[-1][0]]
    return header, blocks, tail


def try_lib(cli, path, outdir):
    out = os.path.join(outdir, "bisect_out.kicad_sym")
    if os.path.exists(out):
        os.remove(out)
    r = subprocess.run([cli, "sym", "upgrade", "-o", out, path],
                       capture_output=True, text=True, timeout=120)
    n = 0
    if os.path.exists(out):
        n = open(out, encoding="utf-8", errors="replace").read().count('(symbol "')
    return r.returncode, n, (r.stderr or r.stdout)[:200]


def main():
    lib, cli, outdir = sys.argv[1], sys.argv[2], sys.argv[3]
    os.makedirs(outdir, exist_ok=True)
    text = open(lib, encoding="utf-8", errors="surrogateescape").read()
    header, blocks, tail = split_blocks(text)
    print(f"blocks: {len(blocks)}, header lines: {len(header)}, tail issues: {tail}")
    hdr = "\n".join(header)

    def build(names):
        parts = [hdr]
        idx = {n: b for n, b in blocks}
        for n in names:
            parts.append("\n".join(idx[n]))
        parts.append("#End Library")
        p = os.path.join(outdir, "probe.lib")
        open(p, "w", encoding="utf-8", errors="surrogateescape").write("\n".join(parts))
        return p

    all_names = [n for n, _ in blocks]
    rc, n, msg = try_lib(cli, build(all_names), outdir)
    print(f"ALL blocks: rc={rc} symbols={n} msg={msg!r}")
    if rc == 0:
        print("whole library (minus tail) loads; defect is in trailing text or absent")
        return
    # bisect: find minimal failing subset via recursive halving
    def find_failing(names):
        p = build(names)
        rc, n, msg = try_lib(cli, p, outdir)
        if rc == 0:
            return None
        if len(names) == 1:
            return names[0]
        mid = len(names) // 2
        a = find_failing(names[:mid])
        if a:
            return a
        return find_failing(names[mid:])

    bad = find_failing(all_names)
    print("first failing block (bisect):", bad)
    if bad:
        idx = {n: b for n, b in blocks}
        print("--- block content (first 60 lines) ---")
        for ln in idx[bad][:60]:
            print(ln)


if __name__ == "__main__":
    main()