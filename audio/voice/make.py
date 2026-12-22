"""make.py [part/parts] [tries]: record every line in dist/voice/lines.json with the voices in ref/, listen back with Whisper, and redo what came out wrong.
Runs on this machine only (Qwen3-TTS Base, Apache 2.0, on Apple's MLX). Takes land in dist/voice/wav/<key>.wav; finished ones are never redone."""
import json, os, sys, time, collections, numpy as np, soundfile as sf, mlx.core as mx, warnings; warnings.filterwarnings('ignore')
import librosa; from mlx_audio.tts.utils import load_model; from mlx_audio.stt.utils import load_model as load_stt; from say import speak, error
H = os.path.dirname(os.path.abspath(__file__)); D = f'{H}/../../dist/voice'; W = f'{D}/wav'; os.makedirs(W, exist_ok=True)
part, parts = map(int, (sys.argv[1] if len(sys.argv) > 1 else '0/1').split('/')); tries = int(sys.argv[2]) if len(sys.argv) > 2 else 4; B = 8; SR = 24000
cast = json.load(open(f'{H}/cast.json')); lines = [l for i, l in enumerate(sorted(json.load(open(f'{D}/lines.json')), key=lambda l: (l['who'], len(l['text'])))) if i // B % parts == part]
note = f'{D}/takes{part}.json'; best = json.load(open(note)) if os.path.exists(note) else {}
tts = load_model('mlx-community/Qwen3-TTS-12Hz-1.7B-Base-bf16'); stt = load_stt('mlx-community/whisper-large-v3-turbo-asr-fp16'); t0 = time.time(); made = 0
def trim(a):
    r = librosa.feature.rms(y=a, frame_length=480, hop_length=240)[0]; on = np.where(r > max(.004, r.max() * .03))[0]
    return a[max(0, on[0] * 240 - 720):min(len(a), on[-1] * 240 + 2400)] if len(on) else a[:0]
def judge(l, a):
    """0 is perfect. Wrong words cost most; a take that rushes, drawls or trails off into nonsense costs too."""
    s = speak(l['text']); n = len(s) / max(.3, len(a) / SR); a16 = librosa.resample(np.pad(a, (4800, 4800)), orig_sr=SR, target_sr=16000); heard = stt.generate(a16, language='en').text.strip()
    q = np.sqrt(np.convolve(a ** 2, np.ones(2400) / 2400, 'same')); gap = longest(q < .004) / SR; return error(s, heard) + max(0, n - 22) * .03 + max(0, (8 if len(s) > 25 else 4) - n) * .05 + max(0, gap - 1.1) * .2, heard
def longest(m):
    d = np.diff(np.concatenate([[0], m.astype(int), [0]])); u, v = np.where(d == 1)[0], np.where(d == -1)[0]; return (v - u).max() if len(u) else 0
def main():
    global made
    for k in range(tries):
        todo = collections.defaultdict(list)
        for l in lines:
            b = best.get(l['key'])
            if not b or b['n'] <= k and b['err'] > .04: todo[l['who']].append(l)
        print(f'[{part}] round {k}: {sum(map(len, todo.values()))} lines', flush=True)
        for w, ls in todo.items():
            for i in range(0, len(ls), B):
                g = ls[i:i + B]; mx.random.seed(k * 7919 + int(g[0]['key'], 16) % 100000); out = {}
                for r in tts.batch_generate(texts=[speak(l['text']) for l in g], ref_audio=f'{H}/ref/{w}.flac', ref_text=cast[w]['say'], lang_code='english', temperature=.8 if k else .7, max_tokens=int(max(len(l['text']) for l in g) * 1.6 + 60)): out.setdefault(r.sequence_idx, []).append(np.array(r.audio).reshape(-1))
                for j, l in enumerate(g):
                    a = trim(np.concatenate(out[j])) if j in out else np.zeros(0); made += len(a) / SR; e, heard = judge(l, a) if len(a) > 2400 else (9, ''); b = best.get(l['key'])
                    if not b or e < b['err']: sf.write(f'{W}/{l["key"]}.wav', a, SR); best[l['key']] = b = dict(err=round(float(e), 3), heard=heard, n=0)
                    b['n'] = k + 1
                mx.clear_cache(); json.dump(best, open(note, 'w'), ensure_ascii=False, indent=0)
        bad = [l for l in lines if best[l['key']]['err'] > .04]; print(f'[{part}] {time.time() - t0:.0f}s, {made / 60:.1f} min of speech, {len(bad)} still off', flush=True)
    for l in sorted(lines, key=lambda l: -best[l['key']]['err'])[:25]: b = best[l['key']]; b['err'] > .04 and print(f"{b['err']:.2f} {l['who']}: {speak(l['text'])}\n        {b['heard']}")
if __name__ == '__main__': main()
