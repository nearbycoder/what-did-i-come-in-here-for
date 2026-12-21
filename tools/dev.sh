#!/bin/bash
# tools/dev.sh: rebuild the Mac player used by bot.sh and shots.sh
cd "$(dirname "$0")/.."; tools/unity.sh Build -to Mac -out ../dist/Mac.app
