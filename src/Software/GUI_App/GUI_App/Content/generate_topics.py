#!/usr/bin/env python3
"""Generate Content/topics.json from the src\\Data content library.

Extracts every topic study (topics/*.md) into structured JSON the app embeds
as an Avalonia resource and loads at runtime (TopicLibrary), following the
generate_profiles.py pattern.

Extraction rules:
- id      : the document filename (minus .md)
- title   : the document's `# Title`
- summary : metadata `What` field
- when/where: metadata fields
- related : `[label](../kind/slug.md)` links from the metadata `Related` row,
            normalised to { label, target, kind } (profile/timeline/configuration/topic)
- image   : first `![caption](../images/x.ext)` reference (filename only —
            images are embedded app-wide from src\\Data\\images)
- sections: `## Heading` blocks (prose paragraphs + "- " bullets), inline
            markdown stripped; the `## Sources` section is emitted separately
            as the sources/licence list and excluded from sections.

Re-run after editing the library:  python generate_topics.py
"""
import json
import re
from pathlib import Path

REPO = Path(__file__).resolve().parents[5]
DATA = REPO / "src" / "Data"
OUT = Path(__file__).resolve().parent / "topics.json"

LINK_KINDS = {"profiles": "profile", "timeline": "timeline", "configurations": "configuration", "topics": "topic"}


def strip_md(text: str) -> str:
    text = re.sub(r"\[([^\]]+)\]\([^)]*\)", r"\1", text)  # [text](url) -> text
    text = re.sub(r"<([^>]+)>", r"\1", text)              # <url> -> url
    text = re.sub(r"\*\*([^*]+)\*\*", r"\1", text)        # **bold** -> bold
    text = re.sub(r"\*([^*]+)\*", r"\1", text)            # *italic* -> italic
    text = re.sub(r"`([^`]+)`", r"\1", text)              # `code` -> code
    return text.strip()


def parse_links(cell: str) -> list[dict]:
    links = []
    for label, target in re.findall(r"\[([^\]]+)\]\(([^)]+)\)", cell):
        # ../kind/slug.md -> kind + slug
        m = re.match(r"\.\./(\w+)/([\w.-]+)\.md$", target.strip())
        if not m:
            continue
        kind_dir, slug = m.groups()
        links.append({"label": strip_md(label), "target": slug, "kind": LINK_KINDS.get(kind_dir, "other")})
    return links


def parse_topic(path: Path) -> dict:
    lines = path.read_text(encoding="utf-8").splitlines()

    topic_id = path.stem
    title = ""
    meta: dict[str, str] = {}
    related: list[dict] = []
    image: str | None = None
    image_caption: str | None = None
    sections: list[dict] = []
    sources: list[str] = []

    current: dict | None = None
    paragraph: list[str] = []
    in_meta_table = False

    def flush_paragraph() -> None:
        nonlocal paragraph
        if paragraph and current is not None:
            text = " ".join(paragraph).strip()
            if text:
                current["paragraphs"].append(text)
        paragraph = []

    def close_section() -> None:
        nonlocal current
        flush_paragraph()
        if current is not None:
            if current["heading"].lower() == "sources":
                sources.extend(current["paragraphs"])
            else:
                sections.append(current)
        current = None

    for raw in lines:
        line = raw.rstrip()
        stripped = line.strip()

        if not title and stripped.startswith("# "):
            title = strip_md(stripped[2:])
            continue

        # Metadata table rows: | Field | Value |
        m = re.match(r"^\|\s*([^|]+?)\s*\|\s*(.*?)\s*\|$", stripped)
        if m and m.group(1) not in ("Field",) and not set(m.group(1)) <= {"-"}:
            key, value = m.group(1), m.group(2)
            in_meta_table = True
            if key == "Related":
                related = parse_links(value)
            elif key in ("What", "When", "Where"):
                meta[key] = strip_md(value)
            continue
        if stripped.startswith("|") and in_meta_table:
            continue  # table separator or trailing rows

        if stripped.startswith("## "):
            close_section()
            in_meta_table = False
            current = {"heading": strip_md(stripped[3:]), "paragraphs": []}
            continue

        if not stripped or stripped == "---":
            flush_paragraph()
            continue

        img = re.match(r"^!\[([^\]]*)\]\(([^)]+)\)", stripped)
        if img:
            if image is None:
                image = Path(img.group(2)).name
                image_caption = strip_md(img.group(1)) or None
            continue

        if stripped.startswith("- "):
            flush_paragraph()
            if current is not None:
                current["paragraphs"].append("• " + strip_md(stripped[2:]))
            continue

        if current is not None:
            paragraph.append(strip_md(stripped))
        # Body text outside any section is skipped (metadata preamble).

    close_section()

    return {
        "id": topic_id,
        "title": title,
        "summary": meta.get("What", ""),
        "when": meta.get("When", ""),
        "where": meta.get("Where", ""),
        "related": related,
        "image": image,
        "imageCaption": image_caption,
        "sections": sections,
        "sources": sources,
    }


def main() -> None:
    topics = [parse_topic(p) for p in sorted((DATA / "topics").glob("*.md"))]
    OUT.write_text(json.dumps({"topics": topics}, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"wrote {OUT} ({len(topics)} topics)")


if __name__ == "__main__":
    main()