"""same.py: does every take still sound like the same person? Compares each clip's timbre and pitch with its character's reference."""
import json, os, numpy as np, librosa, warnings; from concurrent.futures import ProcessPoolExecutor; warnings.filterwarnings('ignore')
H = os.path.dirname(os.path.abspath(__file__)); D = f'{H}/../../dist/voice'
def feat(p):
    a, sr = librosa.load(p, sr=16000); m = librosa.feature.mfcc(y=a, sr=sr, n_mfcc=20)[1:]; r = librosa.feature.rms(y=a)[0]; on = r[:m.shape[1]] > r.max() * .2; f, v, _ = librosa.pyin(a, fmin=60, fmax=600, sr=sr); f = f[~np.isnan(f)]; return m[:, on].mean(1), float(np.median(f)) if len(f) else 0, len(a) / sr
if __name__ == '__main__':
    L = [l for l in json.load(open(f'{D}/lines.json')) if os.path.exists(f'{D}/wav/{l["key"]}.wav')]; who = sorted({l['who'] for l in L})
    with ProcessPoolExecutor(8) as ex: F = list(ex.map(feat, [f'{D}/wav/{l["key"]}.wav' for l in L], chunksize=8)); ref = dict(zip(who, ex.map(feat, [f'{H}/ref/{w}.flac' for w in who])))
    for w in who:
        ix = [i for i, l in enumerate(L) if l['who'] == w]; X = np.array([F[i][0] for i in ix]); c = np.median(X, 0); d = np.sqrt(((X - c) ** 2).sum(1)); f = np.array([F[i][1] for i in ix]); s = 12 * np.log2(np.maximum(f, 1) / max(1, np.median(f)))
        print(f'{w:10} {len(ix):4} clips  ref {ref[w][1]:.0f} Hz, takes {np.median(f):.0f} Hz (10-90%: {np.percentile(f, 10):.0f}-{np.percentile(f, 90):.0f})  timbre spread {np.median(d):.0f}')
        for j in np.argsort(-d): 
            if (d[j] > 3.2 * np.median(d) or abs(s[j]) > 7) and F[ix[j]][2] > 1.2: print(f'      odd: timbre x{d[j] / np.median(d):.1f}, pitch {s[j]:+.0f} st  {L[ix[j]]["key"]} {L[ix[j]]["text"][:80]}')
