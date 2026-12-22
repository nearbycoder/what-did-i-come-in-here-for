"""you.py: the one-word answer to the whole game gets twenty-four takes, and the one that lands (falls in pitch, unhurried, heard as a statement) is kept."""
import json, os, sys, numpy as np, soundfile as sf, librosa, mlx.core as mx, warnings; warnings.filterwarnings('ignore'); H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H); sys.argv = ['x', '0/1', '0']
import make as M, script
best = None
for k in range(3):
    mx.random.seed(80 + k); out = {}
    for r in M.tts.batch_generate(texts=['You.', 'It was you.', 'You.', 'You…', 'You.', 'You, Nana.', 'You.', 'You…'][:8], ref_audio=f'{H}/ref/you.flac', ref_text=M.cast['you']['say'], lang_code='english', temperature=.8, max_tokens=40): out.setdefault(r.sequence_idx, []).append(np.array(r.audio).reshape(-1))
    for j in (0, 2, 3, 4, 6, 7):
        a = M.trim(np.concatenate(out[j]));
        if len(a) < 4000: continue
        f, v, _ = librosa.pyin(librosa.resample(a, orig_sr=24000, target_sr=16000), fmin=80, fmax=500, sr=16000); f = f[~np.isnan(f)]
        if len(f) < 5: continue
        n = len(f) // 3; fall = 12 * np.log2(np.median(f[-n:]) / np.median(f[:n])); t = M.stt.generate(librosa.resample(np.pad(a, 6000), orig_sr=24000, target_sr=16000), language='en').text.strip(); s = len(a) / 24000; print(k, j, f'{fall:+.1f} st {s:.2f}s {np.median(f):.0f} Hz', repr(t))
        if t.strip(' .…').lower() == 'you' and '?' not in t and .3 < s < 1.3 and (best is None or fall < best[0]) and np.median(f) > 140: best = (fall, a)
if best: sf.write(f'{M.W}/{script.key("you", "You.")}.wav', best[1], 24000); print('kept', round(best[0], 1))
