#!/bin/bash
# tools/try.sh <room> [seeds]: build, play and photograph one room
cd "$(dirname "$0")/.."; o=$(tools/unity.sh Setup); if echo "$o" | grep -q "error CS"; then echo "$o" | grep "error CS" | sort -u; exit 1; fi; tools/dev.sh | grep -v "^exit 0" ; tools/bot.sh -room $1 -seeds ${2:-5}; rm -f dist/shots/r$(printf %02d $1)_*; tools/shots.sh "$PWD/dist/shots" -room $1 | grep -v errors=0
cd dist/shots; P=r$(printf %02d $1); python3 ../../tools/sheet.py s1.jpg 2 960 ${P}_a*.jpg ${P}_b*.jpg; python3 ../../tools/sheet.py s2.jpg 2 960 ${P}_c*.jpg
