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
            markdown stripped; the `## Sources` / `## References` sections are
            harvested into the structured `references` array and excluded from
            sections.
- references: the owner citation policy (UX audit N-4/W-1). Each `## References`
            entry (`- [n] Label — <url>`) and `## Sources` entry
            (`- Label — <url> (license)` / `- Label — note`) is parsed into
            `{ ordinal, citation, url?, license?, note? }` — a shape compatible
            with the EnigmaNG.ContentApi `TopicReference` entity (Ordinal /
            Citation / Url). Numbered entries take their number from
            `## References`; a `## Sources` entry whose URL matches a numbered
            entry refines it with licence/note, and Sources-only entries are
            appended with continuing ordinals.
- sources : the legacy flat string list from `## Sources` is still emitted as a
            read fallback during migration (audit W-1: "keep sources as a read
            fallback").

Inline links: body paragraphs are rendered by the Topics slice as plain text
strings, so markdown links cannot be clickable there, and the only inline links
in this corpus are relative content-library cross-references (`../kind/slug.md`).
Per ADR_CONTENT_API.md section 8 the generator keeps stripping those to their
label text — citations live structurally beside the body in `references`, not
inside it.

Re-run after editing the library:  python generate_topics.py
"""
import json
import re
from pathlib import Path

REPO = Path(__file__).resolve().parents[5]
DATA = REPO / "src" / "Data"
OUT = Path(__file__).resolve().parent / "topics.json"

LINK_KINDS = {"profiles": "profile", "timeline": "timeline", "configurations": "configuration", "topics": "topic"}
REF_SECTIONS = {"sources", "references"}
# Angle-bracketed links are the corpus convention and survive URLs containing
# parentheses (e.g. wiki/Cipher_Bureau_(Poland)); the bare form is a tolerant
# fallback that still balances simple parenthesised groups.
ANGLE_URL_RE = re.compile(r"<(https?://[^>\s]+)>")
BARE_URL_RE = re.compile(r"https?://[^\s)*\]>]*(?:\([^\s]*\)[^\s)*\]>]*)*")
# A trailing parenthetical only becomes `license` when it reads as licence /
# attribution info; descriptive parentheticals ("Cipher Bureau (Poland)",
# "Colossus (computer)") stay part of the citation.
LICENSE_HINT_RE = re.compile(
    r"(?i)\b(CC BY|CC0|copyright|\u00A9|public domain|licen[cs]e|cited|factual reference|courtesy|permission)\b")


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


def parse_reference(raw: str) -> dict | None:
    """Parse one `## References`/`## Sources` bullet into a structured entry.

    Returns { n, citation, url, license, note } (None where absent); the merge
    step assigns final ordinals. Recognised shapes:
      - `[n] Label — <url>`                      (numbered References entry)
      - `Label — <url> (license)`                (Sources entry with link)
      - `Label — note text`                      (Sources entry, no link)
      - `Label (license)`                        (bare licence parenthetical)
    """
    url = None
    m = ANGLE_URL_RE.search(raw)
    if m:
        url, raw = m.group(1), raw.replace(m.group(0), "", 1)
    else:
        m = BARE_URL_RE.search(raw)
        if m:
            url = m.group(0).rstrip(".,;:")
            raw = raw.replace(m.group(0), "", 1)
    text = strip_md(raw)

    n = None
    m = re.match(r"^\[(\d+)\]\s*", text)
    if m:
        n = int(m.group(1))
        text = text[m.end():]

    # Citation and note split on the first em-dash separator.
    citation, sep, note = text.partition("—")
    citation = citation.strip(" \t—-:,")
    note = note.strip(" \t—-:,") if sep else ""
    if not citation:
        return None

    license_ = None
    m = re.fullmatch(r"\((.+)\)", note)
    if m:
        license_ = m.group(1)
        note = ""
    if not note:
        # Trailing licence parenthetical with no separate note, e.g.
        # "NSA Cryptologic Museum / … (copyright; cited by title only)".
        m = re.search(r"\s*\(([^()]+)\)\s*$", citation)
        if m and LICENSE_HINT_RE.search(m.group(1)):
            license_ = m.group(1)
            citation = citation[: m.start()].strip()

    return {"n": n, "citation": citation, "url": url, "license": license_, "note": note or None}


def merge_references(ref_entries: list[dict], src_entries: list[dict]) -> list[dict]:
    """Merge numbered `## References` entries with `## Sources` entries.

    Numbered entries keep their article number and document order; a Sources
    entry whose URL matches refines that entry (licence/note, fuller citation
    wording); Sources-only entries append with continuing ordinals. Output
    shape: { ordinal, citation, url?, license?, note? } — ContentApi
    `TopicReference`-compatible (Ordinal/Citation/Url).
    """
    merged: list[dict] = []
    by_url: dict[str, dict] = {}
    for e in ref_entries:
        r: dict = {"ordinal": e["n"] or 0, "citation": e["citation"]}
        if e["url"]:
            r["url"] = e["url"]
            by_url[e["url"].rstrip("/").lower()] = r
        if e["license"]:
            r["license"] = e["license"]
        if e["note"]:
            r["note"] = e["note"]
        merged.append(r)

    next_n = max((e["n"] or 0 for e in ref_entries), default=0) + 1
    for e in src_entries:
        target = by_url.get(e["url"].rstrip("/").lower()) if e["url"] else None
        if target is not None:
            if e["citation"] and e["citation"] != target["citation"]:
                target["citation"] = e["citation"]
            if e["license"]:
                target["license"] = e["license"]
            if e["note"]:
                target["note"] = e["note"]
        else:
            r = {"ordinal": next_n, "citation": e["citation"]}
            next_n += 1
            if e["url"]:
                r["url"] = e["url"]
            if e["license"]:
                r["license"] = e["license"]
            if e["note"]:
                r["note"] = e["note"]
            merged.append(r)
    return merged


def parse_topic(path: Path) -> dict:
    lines = path.read_text(encoding="utf-8").splitlines()

    topic_id = path.stem
    title = ""
    meta: dict[str, str] = {}
    related: list[dict] = []
    image: str | None = None
    image_caption: str | None = None
    sections: list[dict] = []
    ref_blocks: dict[str, list[str]] = {"references": [], "sources": []}

    current: dict | None = None
    paragraph: list[str] = []
    in_meta_table = False
    ref_kind: str | None = None  # which ## References/## Sources block is open
    ref_bullet: list[str] = []   # raw bullets of the open block (continuations joined)

    def flush_paragraph() -> None:
        nonlocal paragraph
        if paragraph and current is not None:
            text = " ".join(paragraph).strip()
            if text:
                current["paragraphs"].append(text)
        paragraph = []

    def flush_ref_block() -> None:
        nonlocal ref_bullet
        if ref_kind is not None:
            ref_blocks[ref_kind].extend(ref_bullet)
        ref_bullet = []

    def close_section() -> None:
        nonlocal current, ref_kind
        flush_paragraph()
        flush_ref_block()
        if current is not None:
            sections.append(current)
        current = None
        ref_kind = None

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
            heading = strip_md(stripped[3:])
            if heading.lower() in REF_SECTIONS:
                ref_kind = heading.lower()  # harvested into `references`, not a section
            else:
                current = {"heading": heading, "paragraphs": []}
            continue

        if not stripped or stripped == "---":
            flush_paragraph()
            continue

        if ref_kind is not None:
            if stripped.startswith("- "):
                ref_bullet.append(stripped[2:])
            elif ref_bullet and raw[:1] in (" ", "\t"):
                ref_bullet[-1] += " " + stripped  # wrapped continuation line
            else:
                ref_bullet.append(stripped)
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

    references = merge_references(
        [e for e in (parse_reference(b) for b in ref_blocks["references"]) if e],
        [e for e in (parse_reference(b) for b in ref_blocks["sources"]) if e],
    )
    if not references:
        print(f"warning: {path.name} carries no ## Sources/## References entries "
              "(owner citation policy: every article must cite sources)")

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
        "references": references,
        "sources": ["• " + strip_md(b) for b in ref_blocks["sources"]],
    }


def main() -> None:
    topics = [parse_topic(p) for p in sorted((DATA / "topics").glob("*.md"))]
    OUT.write_text(json.dumps({"topics": topics}, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"wrote {OUT} ({len(topics)} topics)")


if __name__ == "__main__":
    main()