#!/bin/bash
# tools/smoke.sh <App.app>: open a finished Mac build, photograph a room, and fail if it came out black
R=$(cd "$(dirname "$0")/.." && pwd); O=$R/dist/smoke; mkdir -p "$O"; B=("$1/Contents/MacOS/"*)
perl -e 'alarm 60; exec @ARGV' "${B[0]}" -batchmode -logFile "$O/log.txt" -shots "$O" -room 1 >/dev/null 2>&1
python3 -c "
import sys; from PIL import Image, ImageStat
m = ImageStat.Stat(Image.open(sys.argv[1]).convert('L')).mean[0]; print(f'smoke: brightness {m:.0f}'); sys.exit(m < 40)" "$O/r01_a_spawn.jpg"
