"""Small synthesiser. Everything the game plays is made here out of sines, noise and arithmetic."""
import numpy as np
SR = 44100
rng = np.random.default_rng(1962)

def t_(d): return np.arange(int(d * SR)) / SR
def hz(m): return 440.0 * 2 ** ((m - 69) / 12)
def sine(f, d, ph=0): return np.sin(2 * np.pi * f * t_(d) + ph)
def sweep(f0, f1, d, k=1.0):
    x = t_(d) / d; f = f0 * (f1 / f0) ** (x ** k); return np.sin(2 * np.pi * np.cumsum(f) / SR)
def noise(d): return rng.standard_normal(int(d * SR))
def adsr(n, a=.005, d=.08, s=.7, r=.05):
    a, d, r = (max(1, int(v * SR)) for v in (a, d, r)); e = np.full(n, float(s)); a = min(a, n); e[:a] = np.linspace(0, 1, a); m = min(d, n - a)
    if m > 0: e[a:a + m] = 1 - (1 - s) * np.linspace(0, 1, d)[:m]
    r = min(r, n); e[-r:] *= np.linspace(1, 0, r); return e
def decay(d, k): return np.exp(-t_(d) * k)
def band(x, lo=0, hi=20000, soft=.35):
    """zero-phase band filter with gentle shoulders"""
    n = len(x); f = np.fft.rfftfreq(n, 1 / SR); X = np.fft.rfft(x); g = np.ones_like(f)
    if lo > 0: g *= 1 / (1 + (lo / np.maximum(f, 1e-3)) ** (2 / soft))
    if hi < 20000: g *= 1 / (1 + (f / hi) ** (2 / soft))
    return np.fft.irfft(X * g, n)
def fft_conv(x, h):
    n = len(x) + len(h) - 1; m = 1 << (n - 1).bit_length(); return np.fft.irfft(np.fft.rfft(x, m) * np.fft.rfft(h, m), m)[:n]
_ir = {}
def room(size=1.2, bright=5000, seed=0):
    k = (size, bright, seed)
    if k not in _ir:
        r = np.random.default_rng(77 + seed); n = int(size * SR); h = r.standard_normal(n) * np.exp(-np.arange(n) / SR * 6.2 / size); h = band(h, 180, bright); h[:int(.008 * SR)] *= .2; _ir[k] = h / np.sqrt((h ** 2).sum())
    return _ir[k]
def reverb(x, wet=.2, size=1.2, bright=5000):
    w = fft_conv(x, room(size, bright)); y = np.zeros(len(w)); y[:len(x)] = x; return y + w * wet
def mix(*parts):
    """parts are (seconds, signal[, gain])"""
    n = max(int(p[0] * SR) + len(p[1]) for p in parts); y = np.zeros(n)
    for p in parts: i = int(p[0] * SR); y[i:i + len(p[1])] += p[1] * (p[2] if len(p) > 2 else 1)
    return y
def norm(x, peak=.85): return x / (np.abs(x).max() + 1e-9) * peak
def fade(x, a=.002, r=.01):
    x = x.copy(); a, r = int(a * SR), int(r * SR); x[:a] *= np.linspace(0, 1, a); x[-r:] *= np.linspace(1, 0, r); return x

# ---- instruments: f(midi, seconds) -> mono
def pluck(m, d, bright=.5, damp=.996):
    f = hz(m); p = max(2, int(SR / f)); n = int(max(d, .25) * SR); r = np.random.default_rng(int(m * 7)); b = band(np.tile(r.uniform(-1, 1, p), 3), 0, 1500 + 7000 * bright)[p:2 * p]; out = np.empty(n + p); out[:p] = b; i = p; loss = damp ** (1 + m / 90)
    while i < n: s = out[i - p:i]; q = loss * (.5 * s + .5 * np.roll(s, 1)); k = min(p, n + p - i); out[i:i + k] = q[:k]; i += p
    x = out[:n]; x[-int(.04 * SR):] *= np.linspace(1, 0, int(.04 * SR)); return x * .9
def mallet(m, d, partials=((1, 1, 5), (3.93, .35, 16), (9.2, .12, 40)), L=1.4):
    f = hz(m); return sum(a * sine(f * r, L) * decay(L, k * (f / 440) ** .4) for r, a, k in partials) * np.minimum(1, t_(L) / .0015) * .6
def vibes(m, d): x = mallet(m, d, ((1, 1, 2.2), (4, .28, 7), (10, .06, 22)), 2.4); return x * (1 + .22 * np.sin(2 * np.pi * 5.2 * t_(2.4)))
def xylo(m, d): return mallet(m, d, ((1, 1, 11), (3, .45, 22), (6.2, .2, 45)), .7)
def bones(m, d): c = band(noise(.02), 1200, 6000) * decay(.02, 220); x = mallet(m, d, ((1, 1, 17), (2.76, .5, 30), (5.4, .3, 60)), .5); x[:len(c)] += c * .12; return x
def glock(m, d): return mallet(m, d, ((1, 1, 3.2), (2.76, .5, 6), (5.4, .25, 11), (8.9, .1, 20)), 1.8) * .6
def musicbox(m, d): x = mallet(m, d, ((1, 1, 3.4), (2.0, .16, 5), (4.1, .18, 9), (6.3, .1, 16)), 1.9); c = band(noise(.006), 3000, 9000) * .06; x[:len(c)] += c; return x * .7
def harm(m, d, amps, a=.02, r=.08, vib=0, vr=5, s=.85, dc=.1, det=0):
    d = max(d, .06); f = hz(m); t = t_(d); ph = 2 * np.pi * np.cumsum(f * (1 + vib * np.sin(2 * np.pi * vr * t) * np.minimum(1, t / .25))) / SR
    x = sum(v * np.sin(ph * (i + 1)) for i, v in enumerate(amps) if v and f * (i + 1) < 14000)
    if det: x = .6 * x + .4 * sum(v * np.sin(ph * (i + 1) * (1 + det) + i) for i, v in enumerate(amps) if v and f * (i + 1) < 14000)
    return x * adsr(len(t), a, dc, s, r) / sum(abs(v) for v in amps) * 1.3
def clarinet(m, d): return harm(m, d, (1, .04, .55, .05, .3, .03, .14, 0, .06), .035, .07, .004, 5)
def flute(m, d): x = harm(m, d, (1, .35, .12, .05), .05, .09, .006, 5.3); n = band(noise(max(d, .06)), 900, 5000)[:len(x)] * adsr(len(x), .02, .05, .4, .08) * .05; return x + n
def trumpet(m, d): return harm(m, d, (.7, 1, .85, .6, .38, .22, .13, .07), .04, .1, .006, 5.4, .8)
def tuba(m, d): return harm(m, d, (1, .7, .4, .22, .1), .03, .06, 0, 5, .65, .12) * 1.1
def accordion(m, d): return harm(m, d, (1, .5, .62, .3, .34, .2, .18, .1, .1), .04, .07, .002, 6, .95, .1, .006)
def organ(m, d): return harm(m, d, (1, .8, .4, .5, .06, .3, 0, .25), .01, .05, .003, 6.4, 1, .01, .002)
def pipeorg(m, d): return harm(m, d, (1, .7, .5, .45, .2, .25, .1, .2, .05, .1), .05, .2, 0, 5, 1, .01, .0015)
def strings(m, d): return harm(m, d + .15, (1, .62, .45, .33, .22, .17, .12, .09, .06), .16, .28, .004, 5.1, .95, .1, .004) * .9
def pad(m, d): return harm(m, d + .5, (1, .4, .18, .1, .05), .5, .7, .002, .3, 1, .1, .005)
def epiano(m, d):
    L = min(max(d, .3) + .5, 2.6); f = hz(m); t = t_(L); x = np.sin(2 * np.pi * f * t + 1.5 * np.exp(-t * 5) * np.sin(2 * np.pi * f * t) + .5 * np.exp(-t * 14) * np.sin(2 * np.pi * f * 14 * t)); return x * np.exp(-t * 1.7) * np.minimum(1, t / .003) * adsr(len(t), .002, .1, 1, .25) * (1 + .16 * np.sin(2 * np.pi * 4.6 * t)) * .7
def piano(m, d):
    L = min(max(d, .35) + .6, 3.5); f = hz(m); t = t_(L); B = .0004; x = np.zeros(len(t))
    for i in range(1, 11):
        fi = f * i * np.sqrt(1 + B * i * i)
        if fi > 12000: break
        x += (1 / i ** 1.25) * (1 if i % 7 else .3) * (np.sin(2 * np.pi * fi * t) + .6 * np.sin(2 * np.pi * fi * 1.0009 * t)) * np.exp(-t * (.9 + .55 * i) * (f / 300) ** .45)
    h = band(noise(.03), 100, 1800) * decay(.03, 120) * .25; x[:len(h)] += h; return x * np.minimum(1, t / .002) * adsr(len(t), .001, .1, 1, .3) * .42
def bass(m, d): d = max(d, .15) + .08; f = hz(m); t = t_(d); x = sum(a * np.sin(2 * np.pi * f * i * t) * np.exp(-t * k) for i, a, k in ((1, 1, 2), (2, .55, 4), (3, .3, 7), (4, .16, 11), (5, .08, 14))); c = band(noise(.012), 300, 2500) * .15; x[:len(c)] += c; return x * adsr(len(t), .004, .1, 1, .07) * .8
def theremin(m, d): return harm(m, d, (1, .18, .06), .12, .15, .014, 5.6)
def whistle(m, d): return harm(m, d, (1, .03), .04, .08, .008, 5.5) + band(noise(max(d, .06)), 1500, 4000) * .02

# ---- drums
def kick(): return sweep(120, 45, .22, .4) * decay(.22, 16)
def snare(): return band(noise(.16), 900, 7000) * decay(.16, 28) * .45 + sine(190, .16) * decay(.16, 34) * .4
def brush(): e = np.minimum(1, t_(.17) / .03) * decay(.17, 16); return band(noise(.17), 1800, 8000) * e * .32
def hat(): return band(noise(.05), 6500, 15000) * decay(.05, 80) * .35
def shaker(): return band(noise(.07), 4500, 11000) * np.sin(np.pi * t_(.07) / .07) ** 2 * .3
def clave(): return sine(2400, .08) * decay(.08, 60) * .5
def block(f=820): return (sine(f, .09) + .4 * sine(f * 2.7, .09)) * decay(.09, 50) * .5
def tri(): return sum(sine(f, .9) * decay(.9, 5) for f in (4210, 6890, 8120)) * .12
def jingle(): return sum(sine(f, .22) * decay(.22, 20) for f in (5210, 6120, 7430, 8820)) * .1 + band(noise(.1), 7000, 14000).__mul__(decay(.1, 45)) .__mul__(.12)[:0].sum()
def conga(f=210): return sweep(f * 1.15, f, .2, .3) * decay(.2, 17) * .8
