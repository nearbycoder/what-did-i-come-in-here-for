#!/bin/bash
# tools/dev.sh: rebuild the Mac player used by bot.sh, shots.sh and audit.sh
cd "$(dirname "$0")/.." || exit 1; b() { tools/unity.sh Build -to Mac -out ../dist/Mac.app; }; b || exit 1
# Unity 7 beta sometimes reuses a cache with the shaders missing (see release.sh). Set it aside and build again.
if [ "$(stat -f %z dist/Mac.app/Contents/Resources/Data/globalgamemanagers.assets)" -lt 1250000 ]; then echo "shaders missing, rebuilding"; mkdir -p dist/oldcache; mv game/Library/PlayerDataCache/OSXUniversal2 "dist/oldcache/$(date +%s)"; b; fi
