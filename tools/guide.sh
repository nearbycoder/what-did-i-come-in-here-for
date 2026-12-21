#!/bin/bash
# tools/guide.sh: export the rooms' own hints and answers from the Mac dev build, photograph everything, and typeset the cheat sheet
R=$(cd "$(dirname "$0")/.." && pwd); B=("$R/dist/Mac.app/Contents/MacOS/"*); G=$R/dist/guide; S=$R/dist/guide/shots; mkdir -p "$S"
"${B[0]}" -batchmode -logFile "$G/log.txt" -guide "$G" >/dev/null 2>&1; grep -E "^BOT" "$G/log.txt"
[ "$1" = -quick ] || "$R/tools/shots.sh" "$S" -solve 1
python3 "$R/tools/guide.py" "$G" "$S" "$R/dist/cheat-sheet.pdf"
