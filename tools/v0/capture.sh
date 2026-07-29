#!/usr/bin/env bash
# V0 evidence capture — reproducible. Renders the committed shot-list to
# reports/visual/v0/screenshots/ and runs the performance probe. No manual steps.
#
#   GODOT=/path/to/Godot tools/v0/capture.sh          # override engine if needed
#
set -euo pipefail
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../.." && pwd)"
PROJ="$REPO/visual/RestaurantVisualSandbox"
GODOT="${GODOT:-$HOME/.local/opt/godot/Godot.app/Contents/MacOS/Godot}"

SHOTS="$PROJ/data/shots_evidence.json"
SHOTDIR="$REPO/reports/visual/v0/screenshots"
PERFDIR="$REPO/reports/visual/v0/performance"

if [ ! -x "$GODOT" ]; then echo "Godot not found at $GODOT (set GODOT=...)"; exit 1; fi
echo "engine: $("$GODOT" --version 2>/dev/null | head -1)"

echo "[1/3] editor scan (register class_names)…"
"$GODOT" --path "$PROJ" --editor --quit --headless >/dev/null 2>&1 || true

echo "[2/3] screenshots -> $SHOTDIR"
"$GODOT" --path "$PROJ" res://scenes/diagnostics/Capture.tscn -- \
  --shots="$SHOTS" --outdir="$SHOTDIR"

echo "[3/3] performance probe -> $PERFDIR"
mkdir -p "$PERFDIR"
"$GODOT" --path "$PROJ" res://scenes/diagnostics/Perf.tscn -- \
  --out="$PERFDIR/performance.csv" || echo "(perf probe skipped/failed)"

echo "done."
