#!/bin/bash
# tools/press.sh: cut-outs and the empty hallway, for the icon, the site and the cheat sheet
R=$(cd "$(dirname "$0")/.." && pwd); B=("$R/dist/Mac.app/Contents/MacOS/"*); "${B[0]}" -batchmode -logFile "$R/dist/press.log" -ui "$R/dist/press" -press >/dev/null 2>&1; cp "$R/dist/press/press/"*.png "$R/art/press/"; python3 "$R/art/icon.py" "$R/art/press/handel_front.png"
