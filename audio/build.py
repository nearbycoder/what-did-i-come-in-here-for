"""python3 audio/build.py [name…]   writes every sound into game/Assets/Resources/Audio (needs numpy and ffmpeg)"""
import os, subprocess, sys, wave, tempfile
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np, dsp, sfx, music
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../game/Assets/Resources/Audio'); os.makedirs(OUT, exist_ok=True)
def write(name, x, q):
    x = np.atleast_2d(x); d = (np.clip(x.T, -1, 1) * 32767).astype('<i2')
    with tempfile.NamedTemporaryFile(suffix='.wav') as f:
        w = wave.open(f.name, 'wb'); w.setnchannels(x.shape[0]); w.setsampwidth(2); w.setframerate(dsp.SR); w.writeframes(d.tobytes()); w.close()
        out = f'{OUT}/{name}.wav' if q is None else f'{OUT}/{name}.ogg'
        if q is None: open(out, 'wb').write(open(f.name, 'rb').read())
        else: subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', f.name, '-c:a', 'vorbis', '-strict', '-2', '-q:a', str(q), out], check=True)
LOUD = dict(step_tile=.4, step_wood=.4, step_carpet=.35, step_metal=.4, solve=.75, badge=.75, focus=.3, tick=.5, tap=.5, ui=.5, click=.55, holdmusic=.4, sand=.5, steam=.6)
if __name__ == '__main__':
    want = sys.argv[1:]
    for n, f in sfx.S.items():
        if want and n not in want: continue
        write(n, dsp.norm(dsp.fade(f()), LOUD.get(n, .7)), None)
    for n, f in music.ALL.items():
        if want and n not in want and 'music_' + n not in want: continue
        x = f(); write('music_' + n, x, 7); print(f'music_{n}: {x.shape[1] / dsp.SR:.0f}s peak {np.abs(x).max():.2f}', flush=True)
