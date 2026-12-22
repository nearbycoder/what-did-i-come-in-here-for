#!/bin/bash
# tools/audit.sh [-room n] [-seed n]: list models that overlap, poke through walls, float or flicker, before and after each room is solved
R=$(cd "$(dirname "$0")/.." && pwd); X=$(ls -d "$R/dist/Mac.app/Contents/MacOS/"* | head -1); O=$R/dist/audit; mkdir -p "$O"
rooms=(1 2 3 4 5 6 7 8 9 10 11); [ "$1" = -room ] && { rooms=("$2"); shift 2; }
printf '%s\n' "${rooms[@]}" | xargs -P 5 -I{} "$X" -batchmode -logFile "$O/{}.log" -audit -room {} "$@" >/dev/null 2>&1
for r in "${rooms[@]}"; do grep -hE "^(AUDIT|BOTERR)" "$O/$r.log" | sort -u; done
