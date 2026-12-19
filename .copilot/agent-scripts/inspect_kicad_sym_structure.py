#!/usr/bin/env python3
"""Read-only structural inspection of SamacSys_Parts.kicad_sym. Prints a summary only."""
import io, os, re, sys

LIB = os.path.join(os.path.dirname(__file__), os.pardir, os.pardir, "src", "Electronics", "Library")
PATH = os.path.join(os.path.abspath(LIB), "SamacSys_Parts.kicad_sym")

def strip_comments(s):
    return re.sub(r"(?<!\\)\"(?:[^\"\\]|\\.)*\"", lambda m: '"' + re.sub(r"[^\n]", " ", m.group(0)[1:-1]) + '"', s)

def tokenize(s):
    """Yield (kind, text, offset). kind in '(', ')', 'str', 'atom', 'ws'."""
    i = 0
    n = len(s)
    while i < n:
        c = s[i]
        if c in "()":
            yield ("(", c, i) if c == "(" else (")", c, i); i += 1
        elif c == '"':
            j = i + 1
            while j < n:
                if s[j] == "\\":
                    j += 2; continue
                if s[j] == '"':
                    break
                j += 1
            yield ("str", s[i:j+1], i); i = j + 1
        elif c in " \t\r\n":
            j = i
            while j < n and s[j] in " \t\r\n":
                j += 1
            yield ("ws", s[i:j], i); i = j
        else:
            j = i
            while j < n and s[j] not in '()"\t\r\n ':
                j += 1
            yield ("atom", s[i:j], i); i = j

def main():
    data = open(PATH, "rb").read()
    bom = data.startswith(b"\xef\xbb\xbf")
    text = data.decode("utf-8", "surrogateescape")
    print(f"file bytes={len(data)} bom={bom} chars={len(text)} lines={text.count(chr(10))+1}")
    # depth walk, ignoring whitespace; record root-level events
    toks = list(tokenize(strip_comments(text)))
    depth = 0
    root_items = []  # (index, head, pos)
    root_close_positions = []  # positions where depth hits 0 before EOF
    root_open_positions = []
    for idx, (kind, t, pos) in enumerate(toks):
        if kind == "(":
            depth += 1
            if depth == 1:
                root_open_positions.append(pos)
                # peek next token
                nxt = next((x for x in toks[idx+1:] if x[0] in ("str", "atom")), None)
                root_items.append((pos, nxt[1][:40] if nxt else "?"))
        elif kind == ")":
            depth -= 1
            if depth == 0:
                root_close_positions.append(pos)
            if depth < 0:
                print(f"EXTRA CLOSER at offset {pos} (line {text.count(chr(10),0,pos)+1})"); depth = 0
    print(f"root open events: {len(root_open_positions)}, root close events: {len(root_close_positions)}, end depth: {depth}")
    heads = {}
    non_symbol = []
    for pos, head in root_items:
        line = text.count("\n", 0, pos) + 1
        heads[head] = heads.get(head, 0) + 1
        if not head.startswith("(symbol") and not head.startswith('"symbol') and head != '"symbol"':
            # head token is str/atom after '('; symbol blocks have head '"symbol"'? we captured value only
            pass
    # simpler: capture head as the token following '(' (its value), classify
    cats = {}
    for pos, head in root_items:
        key = head.strip('"')
        cats.setdefault(key, []).append(text.count("\n", 0, pos) + 1)
    for k, lines in sorted(cats.items()):
        preview = ",".join(str(x) for x in lines[:6]) + ("..." if len(lines) > 6 else "")
        print(f"  root child {k!r}: {len(lines)} at lines [{preview}]")
    # for each root close, what follows (next non-ws token) and preceding token
    for p in root_close_positions:
        line = text.count("\n", 0, p) + 1
        after = next((x for x in toks if x[2] > p and x[0] in ("(", "str", "atom")), None)
        print(f"root-closed at offset {p} (line {line}); next token: {after[1][:50] if after else 'EOF'}")
    # symbol name duplicates
    names = []
    for pos, head in root_items:
        if head.strip('"') == "symbol":
            # name is the 2nd token after the symbol's '('
            pass
    # count 'symbol' string tokens appearing where a head is expected
    sym_count = sum(1 for _, h in root_items if h.strip('"') == "symbol")
    print(f"symbol blocks at root: {sym_count}")
    # BOM check inside text
    if "\ufeff" in text:
        pos = text.index("\ufeff")
        print(f"BOM (ufeff) at char {pos}, line {text.count(chr(10),0,pos)+1}")

if __name__ == "__main__":
    main()