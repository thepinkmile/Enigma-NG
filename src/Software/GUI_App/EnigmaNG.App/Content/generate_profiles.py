#!/usr/bin/env python3
"""Generate Content/profiles.json from the src\\Data content library.

Extracts every profile document (profiles/*.md) into a structured JSON the
app embeds as an Avalonia resource and loads at runtime (ProfileLibrary).

Extraction rules:
- name      : the document's `# Title`
- role      : first clause of the metadata `What` field
- when/where: metadata fields (kept for future use)
- image     : first `![...](../images/x.jpg)` reference, minus disputed assets
- attribution: per src\\Data\\images\\manifest.md (only where required)
- bio       : prose paragraphs + section headings; metadata tables, image
              lines and the `## Sources` section are skipped; inline markdown
              (**bold**, `code`, [text](url), <url>) is stripped.

Re-run after editing the library:  python generate_profiles.py
"""
import json
import re
from pathlib import Path

REPO = Path(__file__).resolve().parents[5]
DATA = REPO / "src" / "Data"
OUT = Path(__file__).resolve().parent / "profiles.json"

# Licence attributions required by src\Data\images\manifest.md.
ATTRIBUTION = {
    "julius-caesar.jpg": "Marble bust photo: Ricardo André Frantz / CC BY",
    "marian-rejewski.jpg": "Marian Rejewski's daughter / CC BY-SA 4.0",
    "colin-grazier-memorial.jpg": "Memorial relief: Chris Buet / Geograph Britain and Ireland / CC BY-SA 2.0",
    "winston-churchill.jpg": "Library of Congress Prints & Photographs Division",
}

# Images barred from the app by manifest.md licence warnings.
EXCLUDED_IMAGES = {"gustave-bertrand.jpg"}


def strip_md(text: str) -> str:
    text = re.sub(r"\[([^\]]+)\]\([^)]*\)", r"\1", text)  # [text](url) -> text
    text = re.sub(r"<([^>]+)>", r"\1", text)              # <url> -> url
    text = re.sub(r"\*\*([^*]+)\*\*", r"\1", text)        # **bold** -> bold
    text = re.sub(r"\*([^*]+)\*", r"\1", text)            # *italic* -> italic
    text = re.sub(r"`([^`]+)`", r"\1", text)              # `code` -> code
    return text.strip()


def parse_profile(path: Path) -> dict:
    lines = path.read_text(encoding="utf-8").splitlines()
    name = None
    meta: dict[str, str] = {}
    image = None
    bio: list[dict] = []
    in_sources = False
    paragraph: list[str] = []

    def flush() -> None:
        nonlocal paragraph
        if paragraph:
            text = strip_md(" ".join(paragraph))
            if text:
                bio.append({"text": text, "heading": False})
            paragraph = []

    for line in lines:
        s = line.strip()
        if s.startswith("# ") and name is None:
            name = strip_md(s[2:])
            continue
        if s.startswith("|"):
            cells = [c.strip() for c in s.strip("|").split("|")]
            if len(cells) >= 2 and cells[0] and cells[0] != "Field" and not set(cells[0]) <= {"-", ":", " "}:
                meta[cells[0]] = strip_md(cells[1])
            continue
        if s.startswith("!["):
            m = re.search(r"\.\./images/([^)]+)", s)
            if m and image is None:
                image = m.group(1)
            continue
        if s.startswith("## "):
            flush()
            heading = strip_md(s[3:])
            in_sources = heading.lower() == "sources"
            if not in_sources:
                bio.append({"text": heading, "heading": True})
            continue
        if s.startswith("### "):
            flush()
            if not in_sources:
                bio.append({"text": strip_md(s[4:]), "heading": True})
            continue
        if in_sources:
            continue
        if not s:
            flush()
            continue
        if s.startswith(("- ", "* ")):
            flush()
            bio.append({"text": "\u2022 " + strip_md(s[2:]), "heading": False})
            continue
        paragraph.append(s)
    flush()

    if image is None or image in EXCLUDED_IMAGES or not (DATA / "images" / image).exists():
        image = None

    if name is None:
        name = strip_md(path.stem.replace("-", " ").replace("_", " ").title())

    what = meta.get("What", "")
    role = strip_md(what.split(";")[0]) if what else ""
    return {
        "id": path.stem,
        "name": name or path.stem,
        "role": role,
        "when": meta.get("When", ""),
        "where": meta.get("Where", ""),
        "image": image,
        "attribution": ATTRIBUTION.get(image, None) if image else None,
        "bio": bio,
    }


def main() -> None:
    profiles = [parse_profile(p) for p in sorted((DATA / "profiles").glob("*.md"))]
    OUT.write_text(json.dumps({"profiles": profiles}, ensure_ascii=False, indent=1), encoding="utf-8")
    with_image = sum(1 for p in profiles if p["image"])
    print(f"Wrote {OUT}: {len(profiles)} profiles ({with_image} with images, "
          f"{sum(len(p['bio']) for p in profiles)} bio items)")


if __name__ == "__main__":
    main()