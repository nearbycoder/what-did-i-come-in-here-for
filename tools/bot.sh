#!/bin/bash
# tools/bot.sh [-room n] [-seeds n]: plays every room to the end through its real controls
ROOT=$(cd "$(dirname "$0")/.." && pwd); mkdir -p "$ROOT/dist"; "$ROOT/dist/Mac.app/Contents/MacOS/"* -batchmode -logFile "$ROOT/dist/bot.log" -bot "$@" >/dev/null 2>&1; C=$?; grep -E "^BOT" "$ROOT/dist/bot.log" | cut -c1-300; exit $C
