#!/usr/bin/env python3
"""Parse .copilot/todos/todos.sql and generate individual INSERT statements for the session DB.

Usage:
  python todos_inserts.py              # Print INSERT statements to stdout
  python todos_inserts.py > inserts.sql  # Redirect to a file

This script uses repo-relative paths only (no absolute/machine-specific paths).
It reads todos.sql from the repo-local .copilot/todos/ directory.
"""

import re
import sys
from pathlib import Path

# Resolve paths relative to the repo root (no absolute paths)
SCRIPT = Path(__file__).resolve()
REPO_ROOT = SCRIPT.parent.parent.parent  # agent-scripts → .copilot → root

TODOS_SQL = REPO_ROOT / ".copilot" / "todos" / "todos.sql"

if not TODOS_SQL.exists():
    print(f"Error: {TODOS_SQL} not found (repo root: {REPO_ROOT})", file=sys.stderr)
    sys.exit(1)

with open(TODOS_SQL, "r") as f:
    content = f.read()

pattern = r"""\('([^']+)',\s*'([^']+)',\s*'([^']+)'\)"""
matches = re.findall(pattern, content)

count = 0
for id_, title, status in matches:
    title_esc = title.replace("'", "''")
    print(
        f"INSERT OR IGNORE INTO todos "
        f"(id, title, status) VALUES ('{id_}', '{title_esc}', '{status}');"
    )
    count += 1

print(f"# Total: {count} todos extracted from {TODOS_SQL.relative_to(REPO_ROOT)}", file=sys.stderr)
