#!/bin/bash
# tools/ui.sh <outdir> [WxH] [-touch] [-notch]: walk through every screen of the Mac dev build and photograph it, HUD included (no window needed)
R=$(cd "$(dirname "$0")/.." && pwd); D=$1; mkdir -p "$D"; perl -e 'alarm 300; exec @ARGV' "$R/dist/Mac.app/Contents/MacOS/"* -batchmode -logFile "$D/log.txt" -ui "$D" -size "${2:-1600x900}" $3 $4 >/dev/null 2>&1
grep -iE "exception|missing|error" "$D/log.txt" | sort | uniq -c | head -20; cd "$D"; python3 "$R/tools/sheet.py" u.jpg 3 760 [0-9]*.jpg
