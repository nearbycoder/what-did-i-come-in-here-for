"""judge.py: score auditions by clarity (Whisper), pitch, and how well they match a description (CLAP). For ears that aren't available."""
import json, os, glob, re, sys, numpy as np, librosa, torch, jiwer
from transformers import ClapModel, ClapProcessor
from mlx_audio.stt.utils import load_model
H = os.path.dirname(os.path.abspath(__file__)); O = f'{H}/../../dist/voice/aud'; cast = json.load(open(f'{H}/cast.json'))
norm = lambda s: re.sub(r"[^a-z0-9' ]", '', s.lower().replace('-', ' ').replace('’', "'"))
stt = load_model('mlx-community/whisper-large-v3-turbo-asr-fp16'); C = 'laion/larger_clap_music_and_speech'; clap = ClapModel.from_pretrained(C).eval(); pr = ClapProcessor.from_pretrained(C)
tags = ['a man speaking', 'a woman speaking', 'an elderly woman speaking', 'an elderly man speaking', 'a young woman speaking', 'a cartoon character voice', 'a robotic synthetic voice', 'noise and distortion']
for f in sorted(glob.glob(f'{O}/*.wav')):
    w, k = os.path.basename(f)[:-4].rsplit('_', 1); a, sr = librosa.load(f, sr=16000); t = stt.generate(f, language='en').text; err = jiwer.wer(norm(cast[w]['say']), norm(t)); f0 = librosa.yin(a, fmin=60, fmax=700, sr=sr); rms = librosa.feature.rms(y=a, frame_length=2048, hop_length=512)[0][:len(f0)]; v = f0[:len(rms)][rms > rms.max() * .15]
    a48 = librosa.resample(a, orig_sr=16000, target_sr=48000)
    with torch.no_grad(): p = clap(**pr(text=tags, audio=a48, sampling_rate=48000, return_tensors='pt', padding=True)).logits_per_audio.softmax(-1)[0].numpy()
    top = p.argsort()[::-1][:2]; print(f'{w:10}{k} wer {err:.2f} f0 {np.median(v):4.0f} spread {12 * np.std(np.log2(v)):.1f}st {len(a) / sr:4.1f}s peak {abs(a).max():.2f}  ' + ', '.join(f'{tags[i]} {p[i]:.2f}' for i in top) + ('' if err < .08 else '  | ' + t), flush=True)
