"""pack.py: level the finished takes, put each voice in its room, and write the mp3s and lip-sync the game reads."""
import json, os, re, subprocess, sys, tempfile, numpy as np, soundfile as sf, pyloudnorm, warnings; from concurrent.futures import ThreadPoolExecutor; from scipy.signal import butter, sosfilt, fftconvolve; warnings.filterwarnings('ignore')
H = os.path.dirname(os.path.abspath(__file__)); R = f'{H}/../..'; W = f'{R}/dist/voice/wav'; O = f'{R}/game/Assets/StreamingAssets/voice'; os.makedirs(O, exist_ok=True); SR = 24000; meter = pyloudnorm.Meter(SR)
band = lambda a, lo, hi: sosfilt(butter(3, [lo, hi], 'bandpass', fs=SR, output='sos'), a)
def room(a, secs, wet):
    n = int(secs * SR * 1.4); g = np.random.default_rng(1962); ir = band(g.standard_normal(n) * np.exp(-np.arange(n) / SR * 6.9 / secs), 200, 5000); ir /= np.sqrt((ir ** 2).sum()); a = np.concatenate([a, np.zeros(int(secs * SR * .5))]); return a + wet * fftconvolve(a, ir)[:len(a)]
def dress(l, a):
    w = l['who']
    if w == 'conductor': a = room(np.tanh(band(a, 320, 3400) * 5) * .4, .5, .22)                     # out of a railway loudspeaker
    if w in ('tibia', 'humphrey', 'patella'): a = room(a, .9, .16)                                    # in a crypt
    if 'from the kitchen' in l['text']: a = room(band(a, 180, 2200), .6, .5) * .4                     # from the next room, very faintly
    return a
def level(a):
    try: g = meter.integrated_loudness(np.pad(a, (0, max(0, SR // 2 - len(a))))); g = g if np.isfinite(g) else -30
    except Exception: g = 20 * np.log10(np.sqrt((a ** 2).mean()) + 1e-9)
    a = a * 10 ** ((-18 - g) / 20); return np.where(abs(a) > .7, np.sign(a) * (.7 + .28 * np.tanh((abs(a) - .7) / .28)), a)
def one(l):
    p = f'{W}/{l["key"]}.wav'
    if not os.path.exists(p): return None
    a, _ = sf.read(p); faint = 'from the kitchen' in l['text']; a = level(dress(l, a)) * (.3 if faint else 1); n = 240; a[:n] *= np.linspace(0, 1, n); a[-960:] *= np.linspace(1, 0, 960)
    with tempfile.NamedTemporaryFile(suffix='.wav') as t: sf.write(t.name, a, SR); subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', t.name, '-ac', '1', '-c:a', 'libmp3lame', '-b:a', '48k', '-map_metadata', '-1', f'{O}/{l["key"]}.mp3'], check=True)
    e = np.array([np.sqrt((a[i:i + SR // 20] ** 2).mean()) for i in range(0, len(a), SR // 20)]); e = np.clip((e / max(.05, np.percentile(e, 92))) ** .7, 0, 1); return f"{l['key']} {len(a) / SR + .05:.2f} {''.join(chr(97 + int(x * 9)) for x in e)}"
if __name__ == '__main__':
    ls = json.load(open(f'{R}/dist/voice/lines.json'))
    with ThreadPoolExecutor(8) as ex: rows = [r for r in ex.map(one, ls) if r]
    keep = {r[:8] for r in rows}; [os.remove(f'{O}/{f}') for f in os.listdir(O) if re.fullmatch(r'[0-9a-f]{8}\.mp3', f) and f[:8] not in keep]
    open(f'{R}/game/Assets/Resources/voice.txt', 'w').write('\n'.join(sorted(rows)) + '\n'); print(len(rows), 'of', len(ls), 'lines,', f'{sum(float(r.split()[1]) for r in rows) / 60:.0f} minutes, {sum(os.path.getsize(f"{O}/{k}.mp3") for k in keep) / 1048576:.1f} MB')
