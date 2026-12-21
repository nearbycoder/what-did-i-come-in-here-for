#!/bin/bash
# tools/shots.sh <outdir> [extra bot args]: photographs from the Mac dev build
ROOT=$(cd "$(dirname "$0")/.." && pwd); O=$1; shift; mkdir -p "$O"; "$ROOT/dist/Mac.app/Contents/MacOS/"* -batchmode -logFile "$O/log.txt" -shots "$O" "$@" >/dev/null 2>&1; grep -E "^BOT" "$O/log.txt" | cut -c1-300
