#!/bin/bash
# audio/voice/record.sh: record whatever dialogue is new or changed, on this machine (Apple silicon). First run downloads about 7 GB of models.
# To recast somebody: edit their description in cast.json, delete ref/<name>.flac, run audition.py <name>, set "take", and run this again.
cd "$(dirname "$0")/../.." || exit 1; V=dist/voice/venv; mkdir -p dist/voice
[ -d $V ] || { uv venv -q -p 3.12 $V && uv pip install -q -p $V mlx-audio soundfile pyloudnorm librosa scipy torch jiwer; } || exit 1
python3 audio/voice/script.py && for i in 0 1; do $V/bin/python audio/voice/make.py $i/2 5 & done; wait; $V/bin/python audio/voice/pack.py
