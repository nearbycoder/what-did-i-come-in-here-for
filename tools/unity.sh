#!/bin/bash
# tools/unity.sh <Method> [args...]  runs an editor method headless and prints only what matters
U=${UNITY:-/Applications/Unity/Hub/Editor/7000.0.0b2/Unity.app/Contents/MacOS/Unity}; ROOT=$(cd "$(dirname "$0")/.." && pwd); LOG=${LOG:-$ROOT/dist/unity.log}; mkdir -p "$ROOT/dist"; M=$1; shift
"$U" -batchmode -quit -projectPath "$ROOT/game" -executeMethod "Wdi.EditorTools.Pipeline.$M" -logFile "$LOG" "$@"; C=$?
grep -E "error CS|Shader error|BUILD |WDI setup|no palette|missing:|Exception:|no prop|^Error|error:" "$LOG" | sort -u | head -${MAX:-40}; echo "exit $C"; exit $C
