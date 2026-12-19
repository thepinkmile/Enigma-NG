#!/usr/bin/env python3
"""Extract pin/property details for one symbol from SamacSys_Parts.kicad_sym. Summary output only."""
import re, sys, os

LIB = os.path.abspath(os.path.join(os.path.dirname(__file__), os.pardir, os.pardir,
                                   "src", "Electronics", "Library", "SamacSys_Parts.kicad_sym"))

def main():
    name = sys.argv[1] if len(sys.argv) > 1 else "7499111121A"
    text = open(LIB, encoding="utf-8", errors="surrogateescape").read()
    i = text.find('(symbol "%s"' % name)
    if i < 0:
        print("symbol not found:", name); return
    depth = 0; j = i
    while True:
        c = text[j]
        if c == '"':
            j += 1
            while text[j] != '"' or text[j-1] == "\\":
                j += 1
        elif c == "(":
            depth += 1
        elif c == ")":
            depth -= 1
            if depth == 0:
                break
        j += 1
    block = text[i:j+1]
    print("block length:", len(block))
    for pm in re.finditer(r"\(pin\s+\S+.*?\)\)", block, re.S):
        seg = pm.group(0)
        if "(pin_names" in seg and "(pin " not in seg:
            pass
        num = re.search(r'\(number "([^"]+)"', seg)
        nm = re.search(r'\(name "([^"]+)"', seg)
        et = re.search(r'\(electrical_type "([^"]+)"', seg)
        at = re.search(r"\(at ([\d.\-]+) ([\d.\-]+) ([\d.\-]+)\)", seg)
        ln = re.search(r"\(length ([\d.\-]+)\)", seg)
        print(f"pin {num.group(1) if num else '?':>4} | name={nm.group(1) if nm else '?':<10} | "
              f"type={et.group(1) if et else '?':<12} | at={at.groups() if at else '?'} | len={ln.group(1) if ln else '?'}")
    for prop in ("Reference", "Footprint", "Datasheet", "Description", "Height",
                 "Manufacturer_Name", "Manufacturer_Part_Number"):
        m = re.search(r'\(property "%s" "([^"]*)"' % prop, block)
        if m:
            print(f"{prop}: {m.group(1)}")

if __name__ == "__main__":
    main()