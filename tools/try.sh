#!/bin/bash
# tools/try.sh <room> [seeds]: build, play and photograph one room
cd "$(dirname "$0")/.."; tools/unity.sh Setup | grep -v "^exit 0\|setup complete"; tools/dev.sh | grep -v "^exit 0" ; tools/bot.sh -room $1 -seeds ${2:-5}; rm -f dist/shots/r$(printf %02d $1)_*; tools/shots.sh "$PWD/dist/shots" -room $1 | grep -v errors=0
cd dist/shots; P=r$(printf %02d $1); python3 ../../tools/sheet.py s1.jpg 2 960 ${P}_a*.jpg ${P}_b*.jpg; python3 ../../tools/sheet.py s2.jpg 2 960 ${P}_c*.jpg
