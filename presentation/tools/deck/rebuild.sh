#!/usr/bin/env bash
# A fresh revision stays under .work/deck until its pictures have been reviewed.
set -euo pipefail
cd "$(dirname "$0")/../.."

runtime="$HOME/.cache/codex-runtimes/codex-primary-runtime/dependencies"
skill="$HOME/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations"
: "${RUNTIME_NODE:=$runtime/node/bin/node}"
: "${RUNTIME_NODE_MODULES:=$runtime/node/node_modules}"
: "${RUNTIME_PYTHON:=$runtime/python/bin/python3}"
: "${RUNTIME_BIN_DIR:=$runtime/bin/override}"
: "${SKILL_DIR:=$skill}"
: "${DECK_PYTHON:=$PWD/.work/env/bin/python}"
: "${SOFFICE:=/Applications/LibreOffice.app/Contents/MacOS/soffice}"
export RUNTIME_NODE RUNTIME_NODE_MODULES RUNTIME_PYTHON RUNTIME_BIN_DIR SKILL_DIR DECK_PYTHON
export PATH="$RUNTIME_BIN_DIR:$PATH"
rev="${1:-review-$(date -u +%Y%m%d-%H%M%S)}"
if [[ $# -gt 0 ]]; then shift; fi
work="$PWD/.work/deck/$rev"
prefix="$work/validated/divine-eclipse"

"$RUNTIME_NODE" --check tools/deck/story.mjs
"$RUNTIME_NODE" --check tools/deck/build.mjs
"$RUNTIME_NODE" --check tools/deck/review.mjs
"$RUNTIME_NODE" tools/deck/build.mjs "$rev"
profile="$("$DECK_PYTHON" -c 'from pathlib import Path; import sys; print(Path(sys.argv[1]).as_uri())' "$work/profile")"
filter='pdf:impress_pdf_Export:{"UseLosslessCompression":{"type":"boolean","value":"true"},"ReduceImageResolution":{"type":"boolean","value":"false"},"ExportLinksRelativeFsys":{"type":"boolean","value":"true"}}'
"$SOFFICE" "-env:UserInstallation=$profile" --headless --nologo --norestore --nodefault \
  --nofirststartwizard --convert-to "$filter" --outdir "$work/validated" "$prefix.pptx"
mv "$prefix.pdf" "$work/stage/projection.pdf"
"$DECK_PYTHON" -B tools/deck/notes.py "$work"

# Render the native PowerPoint notes as a private, independent print check.
# The released PDF keeps its 12 projected slides and one text attachment.
mkdir -p "$work/notes-review"
notes_filter='pdf:impress_pdf_Export:{"ExportNotesPages":{"type":"boolean","value":"true"},"ExportOnlyNotesPages":{"type":"boolean","value":"true"},"ReduceImageResolution":{"type":"boolean","value":"true"},"MaxImageResolution":{"type":"long","value":"120"}}'
"$SOFFICE" "-env:UserInstallation=$profile" --headless --nologo --norestore --nodefault \
  --nofirststartwizard --convert-to "$notes_filter" --outdir "$work/notes-review" "$prefix.pptx"
"$DECK_PYTHON" -B tools/deck/check.py "$rev" "$@"
mkdir -p "$work/pdf"
pdftoppm -png -scale-to-x 1280 -scale-to-y 720 "$prefix.pdf" "$work/pdf/slide"
"$RUNTIME_NODE" "$SKILL_DIR/container_tools/render_presentation.mjs" \
  --input "$prefix.pptx" --output_dir "$work/pptx" > "$work/render.log" 2>&1
if grep -q 'embedded_font_' "$work/render.log"; then
  cat "$work/render.log" >&2
  exit 1
fi
"$RUNTIME_NODE" tools/deck/review.mjs "$work"
printf 'Review both PNG sets under %s before copying the PPTX, PDF and speaker-notes.txt from validated/.\n' "$work"
