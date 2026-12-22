"""audition.py [who,...] [takes]: cast every character from a written description (Qwen3-TTS VoiceDesign, runs locally). Nobody real is cloned."""
import json, os, sys, time, numpy as np, soundfile as sf, mlx.core as mx
from mlx_audio.tts.utils import load_model
H = os.path.dirname(os.path.abspath(__file__)); O = f'{H}/../../dist/voice/aud'; os.makedirs(O, exist_ok=True); cast = json.load(open(f'{H}/cast.json'))
who = sys.argv[1].split(',') if len(sys.argv) > 1 and sys.argv[1] != 'all' else list(cast); takes = int(sys.argv[2]) if len(sys.argv) > 2 else 3
m = load_model('mlx-community/Qwen3-TTS-12Hz-1.7B-VoiceDesign-bf16')
for w in who:
    for k in range(takes):
        mx.random.seed(1000 * k + 7); t = time.time(); r = list(m.generate_voice_design(text=cast[w]['say'], language='English', instruct=cast[w]['voice'])); a = np.concatenate([np.array(x.audio) for x in r]); sf.write(f'{O}/{w}_{k}.wav', a, m.sample_rate); print(w, k, f'{len(a) / m.sample_rate:.1f}s in {time.time() - t:.1f}s', flush=True)
