"""Twelve tracks, one tune. Dot and Walt's waltz is hiding in every room."""
from dsp import *
import dsp
N = {'C': 0, 'D': 2, 'E': 4, 'F': 5, 'G': 7, 'A': 9, 'B': 11}
def midi(s): m = N[s[0]]; i = 1; m += s.count('#') - s.count('b'); return m + 12 * (int(s[-1]) + 1)
def parse(txt):
    out, t = [], 0.0
    for w in txt.replace('|', ' ').split():
        n, d = w.split(':'); d = float(d)
        if n != 'r': out.append((t, d, midi(n)))
        t += d
    return out
THEME = parse('G4:1 E5:1 D5:1 | C5:2 A4:1 | A4:1 F5:1 E5:1 | D5:3 | G4:1 G5:1 F5:1 | E5:2 C5:1 | D5:1 E5:1 B4:1 | C5:3')
THEME_C = ['C', 'Am', 'F', 'G', 'Em', 'Am', 'G7', 'C']
BRIDGE = parse('A4:1 C5:1 F5:1 | E5:1 D5:1 B4:1 | G4:1 B4:1 E5:1 | D5:1 C5:1 A4:1 | F4:1 A4:1 D5:1 | C5:1.5 B4:.5 A4:1 | G4:2 A4:1 | B4:3')
BRIDGE_C = ['F', 'G', 'Em', 'Am', 'Dm', 'F', 'C', 'G7']
Q = {'': (0, 4, 7), 'm': (0, 3, 7), '7': (0, 4, 7, 10), 'm7': (0, 3, 7, 10), 'M7': (0, 4, 7, 11), '6': (0, 4, 7, 9), 'm6': (0, 3, 7, 9), 'dim': (0, 3, 6, 9), '9': (0, 4, 10, 14), 'm9': (0, 3, 10, 14), 'sus': (0, 5, 7)}
def chord(c, base=48, tr=0):
    r = c[0]; i = 1; a = 0
    while i < len(c) and c[i] in '#b': a += 1 if c[i] == '#' else -1; i += 1
    root = (N[r] + a + tr) % 12; lo = base + (root - base) % 12; return lo, [lo + k for k in Q[c[i:]]]
def minor(notes): return [(t, d, m - (1 if m % 12 in (4, 9, 11) else 0)) for t, d, m in notes]
def under(notes):
    """the same tune a sixth below, staying in C"""
    return [(t, d, m - (9 if m % 12 in (4, 9, 11) else 8) + (0 if (m - (9 if m % 12 in (4, 9, 11) else 8)) % 12 in (0, 2, 4, 5, 7, 9, 11) else -1)) for t, d, m in notes]
def four(notes):
    """a three-beat tune, leaning on the first beat to make four"""
    def f(t): b, x = divmod(t, 3); return b * 4 + (x * 2 if x < 1 else x + 1)
    return [(f(t), f(t + d) - f(t), m) for t, d, m in notes]

class Track:
    def __init__(s, bpm, beats, bars, swing=0): s.spb = 60 / bpm; s.beats = beats; s.bars = bars; s.n = int(bars * beats * s.spb * SR); s.L = np.zeros(s.n * 2 + SR * 8); s.R = np.zeros_like(s.L); s.sL = np.zeros_like(s.L); s.sR = np.zeros_like(s.L); s.swing = swing; s.cache = {}; s.r = np.random.default_rng(4)
    def put(s, x, beat, g=1, pan=0, send=.25):
        w = beat % 1; b = beat + (s.swing if abs(w - .5) < .01 else 0); i = max(0, int((b * s.spb + s.r.uniform(-.004, .004)) * SR)); j = min(len(s.L), i + len(x)); x = x[:j - i]; l, r = np.cos((pan + 1) * np.pi / 4), np.sin((pan + 1) * np.pi / 4); s.L[i:j] += x * g * l; s.R[i:j] += x * g * r; s.sL[i:j] += x * g * l * send; s.sR[i:j] += x * g * r * send
    def note(s, inst, beat, d, m, g=1, pan=0, send=.25):
        k = (inst.__name__, m, round(d, 2)); 
        if k not in s.cache: s.cache[k] = inst(m, d * s.spb)
        s.put(s.cache[k], beat, g * s.r.uniform(.86, 1.04), pan, send)
    def tune(s, inst, notes, bar, tr=0, g=1, pan=0, send=.3, legato=.95):
        for t, d, m in notes: s.note(inst, bar * s.beats + t, d * legato, m + tr, g, pan, send)
    def hit(s, x, beat, g=1, pan=0, send=.12): s.put(x, beat, g * s.r.uniform(.8, 1.05), pan, send)
    def render(s, size=1.6, bright=4500, wet=1.0, lo=30, hi=16000):
        """the tail wraps round to the front, so the loop has no seam"""
        out = []
        for d, w, seed in ((s.L, s.sL, 0), (s.R, s.sR, 1)):
            y = fft_conv(w, dsp.room(size, bright, seed)) * wet * .8; y[:len(d)] += d; z = np.zeros(s.n)
            for k in range(0, len(y), s.n): c = y[k:k + s.n]; z[:len(c)] += c
            out.append(z)
        x = np.stack(out); x = np.stack([band(c, lo, hi) for c in x]); x /= np.sqrt((x ** 2).mean()) + 1e-9; return np.tanh(x * .16 * 1.25) / 1.25 * 1.35

# ---- accompaniments, one bar at a time
def waltz(T, bar, c, lowi, topi, g=.5, tr=0, lo=36, hi=55, pan=.2):
    r, _ = chord(c, lo, tr); _, n = chord(c, hi, tr); b = bar * 3; T.note(lowi, b, .9, r if bar % 2 == 0 else r + (7 if r + 7 < lo + 14 else -5), g * 1.15, -pan, .15)
    for k in (1, 2):
        for m in n[:3]: T.note(topi, b + k, .5, m, g * .42, pan, .2)
def walk(T, bar, c, nxt, inst=bass, g=.8, tr=0, lo=33):
    r, n = chord(c, lo, tr); q, _ = chord(nxt, lo, tr); line = [r, n[1], n[2], q + (1 if n[2] > q else -1)]
    for i, m in enumerate(line): T.note(inst, bar * 4 + i, .9, m, g, 0, .08)
def bossa(T, bar, c, low=bass, top=pluck, g=.7, tr=0):
    r, _ = chord(c, 33, tr); _, n = chord(c, 55, tr); b = bar * 4
    for t, m, d in ((0, r, 1.4), (1.5, r + 7, .4), (2, r + 7, 1.4), (3.5, r, .4)): T.note(low, b + t, d, m, g, 0, .08)
    for t in ((0, 1, 2.5, 3.5) if bar % 2 == 0 else (.5, 1.5, 3)):
        for m in n: T.note(top, b + t, .4, m, g * .34, .3, .2)
def full(T, seqs):
    """[(chords, notes, transpose)] -> flat chords"""
    return sum(seqs, [])

def title():
    T = Track(92, 3, 48); P = THEME_C + BRIDGE_C + THEME_C
    for rep in range(2):
        for i, c in enumerate(P):
            b = rep * 24 + i; _, n = chord(c, 60); 
            for m in chord(c, 48)[1][:3]: T.note(pad, b * 3, 2.9, m, .16, 0, .6)
            if rep: waltz(T, b, c, bass, pluck, .5)
            else: [T.note(musicbox, b * 3 + k, 1, n[j], .2, .4, .5) for k, j in ((0, 0), (1, 1), (2, 2))]
        T.tune(musicbox, THEME, rep * 24, 12, .55, -.15, .5); T.tune(musicbox if not rep else clarinet, BRIDGE, rep * 24 + 8, 12 if not rep else 0, .5, -.1, .45); T.tune(musicbox, THEME, rep * 24 + 16, 12, .55, -.15, .5)
        if rep: T.tune(strings, under(THEME), 40, 0, .16, .3, .5)
    return T.render(2.4, 5000)
def kitchen():
    T = Track(112, 4, 40, .1); A = ['CM7', 'Am7', 'Dm7', 'G9', 'Em7', 'Am7', 'G9', 'CM7']; B = ['FM7', 'G9', 'Em7', 'Am7', 'Dm7', 'FM7', 'C6', 'G9']; P = A + A + B + A + ['CM7', 'A7', 'Dm7', 'G9', 'CM7', 'A7', 'Dm7', 'G9']
    for b, c in enumerate(P):
        bossa(T, b, c); [T.hit(shaker(), b * 4 + k * .5, .5 if k % 2 else .32, .4) for k in range(8)]; [T.hit(clave(), b * 4 + k, .18, -.5, .3) for k in ((0, 1.5, 3) if b % 2 == 0 else (1, 2))]; T.hit(kick(), b * 4, .4); T.hit(kick(), b * 4 + 2, .25)
    th = four(THEME); T.tune(vibes, th, 0, 0, .55, -.2); T.tune(flute, th, 8, 12, .3, .15); T.tune(vibes, th, 8, 0, .3, -.2); T.tune(vibes, four(BRIDGE), 16, 0, .55, -.2); T.tune(whistle, th, 24, 12, .3, .1, .4)
    for b, l in ((32, 'E5:.5 G5:.5 B5:1 A5:1 G5:1 | C#5:.5 E5:.5 G5:1 F5:1 E5:1 | D5:.5 F5:.5 A5:1 G5:1 F5:1 | E5:1 D5:1 B4:2'), (36, 'E5:.5 G5:.5 B5:1 A5:1 G5:1 | C#5:.5 E5:.5 G5:1 F5:1 E5:1 | D5:1 E5:1 F5:1 F#5:1 | G5:2 G4:2')): T.tune(vibes, parse(l), b, 0, .5, -.2)
    return T.render(1.0, 5000, .8)
def bureau():
    T = Track(116, 4, 32); A = ['C6', 'C6', 'Dm7', 'G7', 'Dm7', 'G7', 'C6', 'G7']; B = ['F6', 'G7', 'Em7', 'A7', 'Dm7', 'G7', 'C6', 'G7']
    for b, c in enumerate(A + A + B + A):
        r, _ = chord(c, 36); _, n = chord(c, 57)
        for t, m in ((0, r), (1.5, r + 7), (2, r + 7), (3, r)): T.note(bass, b * 4 + t, .5, m, .6, 0, .05)
        for t in (0, 1, 2, 2.5, 3): [T.note(organ, b * 4 + t, .22, m, .1, .35, .15) for m in n]
        [T.hit(shaker(), b * 4 + k * .5, .3, -.4) for k in range(8)]; [T.hit(block(900 if k else 700), b * 4 + t, .22, .5) for k, t in enumerate((2, 2.5, 3))]
    l = 'E5:1 G5:.5 E5:.5 C5:1 D5:1 | E5:1.5 D5:.5 C5:2 | F5:1 A5:.5 F5:.5 D5:1 E5:1 | F5:1.5 E5:.5 D5:2 | D5:1 F5:.5 D5:.5 B4:1 C5:1 | D5:1 E5:1 F5:1 B5:1 | A5:.5 G5:.5 E5:1 C5:1 E5:1 | G5:3 r:1'
    T.tune(organ, parse(l), 0, 0, .36, -.15); T.tune(clarinet, parse(l), 8, 0, .4, -.1); T.tune(organ, four(BRIDGE), 16, 12, .3, -.15); T.tune(organ, four(THEME), 24, 0, .36, -.15); T.tune(glock, four(THEME), 24, 12, .16, .3)
    return T.render(.8, 3500, .7, 120, 7000)
def train():
    T = Track(144, 4, 48, .12); A = ['C', 'C', 'Am', 'Am', 'F', 'F', 'G', 'G']; B = ['Em', 'Em', 'Am', 'Am', 'F', 'G', 'C', 'C']; br = ['F', 'F', 'C', 'C', 'D7', 'D7', 'G7', 'G7']; P = A + B + br + br + A + B
    for b, c in enumerate(P):
        r, n = chord(c, 36); _, t3 = chord(c, 52)
        for t, m in ((0, r), (2, r + (7 if r < 43 else -5))): T.note(bass, b * 4 + t, .9, m, .7, 0, .05)
        for t in (1, 3): [T.note(pluck, b * 4 + t, .4, m, .24, .35, .15) for m in t3]
        for k in range(8): T.hit(brush(), b * 4 + k * .5, (.75, .3, .95, .35)[k % 4], -.2, .1)
        T.hit(kick(), b * 4, .3); 
    slow = [(t * 2, d * 2, m) for t, d, m in four(THEME)]; T.tune(accordion, slow, 0, 0, .3, -.15); l = parse('A5:1.5 G5:.5 F5:1 A5:1 | G5:1 F5:1 E5:1 C5:1 | E5:1.5 D5:.5 C5:1 E5:1 | D5:1 C5:1 G4:2 | F#5:1.5 E5:.5 D5:1 F#5:1 | A5:1 G5:1 F#5:1 D5:1 | G5:1 A5:1 G5:1 F5:1 | E5:1 D5:1 B4:2'); T.tune(whistle, l, 16, 0, .4, .1, .4); T.tune(accordion, l, 24, 0, .28, -.15); T.tune(clarinet, slow, 32, 0, .36, 0); T.tune(accordion, [(t, d, m - 12) for t, d, m in slow], 32, 0, .16, -.3)
    T.put(sfx_whistle(), 60, .1, .6, .8); return T.render(1.1, 4500, .8)
def sfx_whistle(): import sfx; return sfx.trainwhistle()
def toys():
    T = Track(132, 4, 40); A = ['C', 'Am', 'F', 'G', 'Em', 'Am', 'G7', 'C']; B = ['F', 'G', 'Em', 'Am', 'Dm', 'F', 'C', 'G7']
    for b, c in enumerate(A + A + B + A + ['C', 'C#dim', 'Dm', 'G7'] * 2):
        r, _ = chord(c, 34); _, n = chord(c, 60)
        for t, m in ((0, r), (2, r + (7 if r < 41 else -5))): T.note(tuba, b * 4 + t, .6, m, .55, -.1, .1)
        for t in (1, 3): [T.note(pluck, b * 4 + t, .2, m, .25, .3, .1) for m in n]; T.hit(snare(), b * 4 + t, .16)
        [T.hit(block((700, 950)[k % 2]), b * 4 + k, .16, .5) for k in range(4)]; T.hit(tri(), b * 4 + 3.5, .2, -.6)
    th = four(THEME); T.tune(xylo, th, 0, 12, .6, -.2); T.tune(xylo, [(t + .5, d, m) for t, d, m in th], 8, 12, .3, .3); T.tune(musicbox, th, 8, 12, .5, -.2); T.tune(flute, four(BRIDGE), 16, 12, .36, 0); T.tune(xylo, th, 24, 12, .6, -.2); T.tune(glock, th, 24, 24, .2, .3)
    run = parse(' | '.join(['C5:.5 E5:.5 G5:.5 C6:.5 G5:1 r:1', 'C#5:.5 E5:.5 G5:.5 Bb5:.5 G5:1 r:1', 'D5:.5 F5:.5 A5:.5 D6:.5 A5:1 r:1', 'G5:.5 F5:.5 D5:.5 B4:.5 G4:1 r:1'])); T.tune(xylo, run, 32, 0, .6, -.2); T.tune(xylo, run, 36, 12, .5, .2)
    return T.render(.9, 6500, .8)
def darkroom():
    T = Track(76, 4, 24, .16); A = ['Am9', 'Dm7', 'Dm7', 'E7', 'Am9', 'FM7', 'G9', 'Am9']; B = ['Dm7', 'G9', 'CM7', 'Bdim', 'Bdim', 'FM7', 'CM7', 'G9']; P = A + B + A
    for b, c in enumerate(P):
        walk(T, b, c, P[(b + 1) % 24], g=.85); _, n = chord(c, 57); [T.note(vibes, b * 4 + (0 if b % 2 else .5), 2, m, .15, .35, .5) for m in n]
        for k in range(4): T.hit(brush(), b * 4 + k, .5 if k % 2 else .3, -.2); 
        for t in (1.5, 3.5): T.hit(hat(), b * 4 + t, .4, .4)
    th = minor(four(THEME)); T.tune(trumpet, th, 0, -3, .34, -.1, .6, .9); T.tune(clarinet, minor(four(BRIDGE)), 8, -3, .38, .1, .6); T.tune(trumpet, th, 16, -3, .3, -.1, .6); T.tune(piano, [(t + 2, .5, m) for t, d, m in th if d > 1], 16, 9, .3, .4, .5)
    return T.render(2.2, 3000, 1, 35, 8500)
def skeletons():
    T = Track(150, 3, 56); A = ['Am', 'Dm', 'E7', 'Am', 'F', 'Dm', 'E7', 'Am']; B = ['Dm', 'Am', 'E7', 'Am', 'F', 'C', 'Bdim', 'E7']; P = A + A + B + A + B + A + A
    for b, c in enumerate(P):
        waltz(T, b, c, bass, pluck, .75); T.hit(block(500), b * 3, .2, -.4); [T.hit(block(1100), b * 3 + k, .13, .4) for k in (1, 2)]
        if b % 8 == 7: [T.hit(block(1300 - 90 * k), b * 3 + 1 + k * .25, .2, .5) for k in range(6)]
        if 24 <= b < 40: [T.note(pipeorg, b * 3, 2.9, m, .1, 0, .7) for m in chord(c, 45)[1][:3]]
    th = [(t, d, m - 3) for t, d, m in minor(THEME)]; tune = parse('A4:1 C5:1 E5:1 | F5:2 E5:1 | D5:1 B4:1 G#4:1 | A4:3 | A5:1 G5:1 F5:1 | F5:1 E5:1 D5:1 | E5:1 D5:1 B4:1 | A4:3'); T.tune(bones, tune, 0, 12, .7, -.2); T.tune(bones, tune, 8, 12, .6, -.2); T.tune(bones, [(t + .5, d, m) for t, d, m in tune], 8, 0, .4, .3); T.tune(clarinet, parse('F5:2 D5:1 | E5:2 C5:1 | B4:1 C5:1 D5:1 | C5:2 A4:1 | A5:2 F5:1 | G5:2 E5:1 | F5:1 D5:1 B4:1 | G#4:3'), 16, 0, .36, .1, .5); T.tune(bones, tune, 24, 12, .6, -.2); T.tune(theremin, parse('D5:3 | E5:3 | B4:2 D5:1 | C5:3 | A5:3 | G5:3 | F5:2 D5:1 | E5:3'), 32, 0, .3, 0, .7); T.tune(musicbox, th, 40, 12, .6, .1, .5); T.tune(bones, tune, 48, 12, .7, -.2); T.tune(clarinet, tune, 48, 0, .26, .2, .5)
    return T.render(2.6, 3800, 1)
def submarine():
    T = Track(84, 4, 24); A = ['Am', 'F', 'Dm', 'Em', 'Am', 'F', 'G', 'Am']; B = ['F', 'G', 'Em', 'Am', 'Dm', 'F', 'C', 'G7']; P = A + B + A
    for b, c in enumerate(P):
        r, _ = chord(c, 33); _, n = chord(c, 57); T.note(tuba, b * 4, 1.2, r, .6, 0, .3); T.note(tuba, b * 4 + 2.5, .9, r + (7 if r < 40 else -5), .4, 0, .3); [T.note(pad, b * 4, 3.9, m, .13, 0, .6) for m in n]
        for k in range(8): T.note(vibes, b * 4 + k * .5, .4, (n + [n[0] + 12])[(k * 3) % 4] + 12, .11, .5 * np.sin(k), .6)
        T.hit(conga(120), b * 4, .4, -.2); T.hit(conga(180), b * 4 + 1.5, .25, .3); T.hit(conga(150), b * 4 + 3, .25, .1)
        if b % 4 == 3: T.put(sine(1180, .5) * decay(.5, 6), b * 4 + 2, .11, .5, 1.4)
    T.tune(accordion, minor(four(THEME)), 0, -3, .3, -.15, .5); T.tune(whistle, four(BRIDGE), 8, 0, .3, .2, .6); T.tune(clarinet, minor(four(THEME)), 16, -3, .32, -.1, .6); T.tune(accordion, minor(four(THEME)), 16, -15, .16, .2, .5)
    return T.render(2.8, 2600, 1.1, 35, 9000)
def ice():
    T = Track(108, 4, 32); A = ['C', 'Am7', 'FM7', 'G', 'Em7', 'Am7', 'G7', 'C']; B = ['FM7', 'G', 'Em7', 'Am7', 'Dm7', 'FM7', 'C', 'G7']
    for b, c in enumerate(A + B + A + B):
        r, _ = chord(c, 36); _, n = chord(c, 60); T.note(bass, b * 4, 1.4, r, .5); T.note(bass, b * 4 + 2, 1.2, r + 7, .36); arp = n + [n[0] + 12]
        for k in range(8): T.note(pluck, b * 4 + k * .5, .5, arp[(0, 2, 1, 3, 2, 1, 3, 2)[k] % len(arp)] + 12, .26, .4 * np.sin(k * 1.3), .4)
        for k in range(4): T.hit(jingle_(), b * 4 + k, .5 if k % 2 else .3, .45, .3)
        T.hit(kick(), b * 4, .3); T.hit(brush(), b * 4 + 2, .4); [T.note(pad, b * 4, 3.8, m, .1, 0, .6) for m in n[:3]]
    th = four(THEME); T.tune(glock, th, 0, 12, .5, -.1, .5); T.tune(flute, four(BRIDGE), 8, 12, .3, .1, .5); T.tune(glock, th, 16, 12, .5, -.1, .5); T.tune(musicbox, under(th), 16, 24, .18, .4, .6); T.tune(clarinet, four(BRIDGE), 24, 0, .32, .1, .5); T.tune(glock, four(BRIDGE), 24, 24, .16, -.3, .6)
    return T.render(2.2, 8000, 1)
def jingle_(): return sum(sine(f, .2) * decay(.2, 22) for f in (5210, 6120, 7430, 8820)) * .12
def hotel():
    T = Track(100, 4, 32, .06); A = ['Dm9', 'G9', 'CM7', 'Am9', 'Dm9', 'G9', 'CM7', 'A7']; B = ['FM7', 'Fm6', 'Em7', 'A7', 'Dm7', 'G9', 'CM7', 'A7']
    for b, c in enumerate(A + B + A + B):
        bossa(T, b, c, bass, epiano, .75); [T.hit(shaker(), b * 4 + k * .5, .4 if k % 2 else .25, .4) for k in range(8)]
        for t, f, g in ((1, 300, .3), (1.5, 210, .35), (3, 300, .25), (3.5, 210, .4), (3.75, 210, .2)): T.hit(conga(f), b * 4 + t, g, -.35)
        T.hit(kick(), b * 4, .35); T.hit(clave(), b * 4 + 2, .12, .5, .4)
    l = parse('A4:.5 D5:.5 F5:1 E5:1.5 r:.5 | D5:.5 B4:.5 G4:1 A4:1 B4:1 | C5:.5 E5:.5 G5:1 E5:2 | C5:1 B4:1 A4:2 | A4:.5 D5:.5 F5:1 E5:1.5 r:.5 | D5:.5 B4:.5 G4:1 A4:1 B4:1 | C5:1.5 D5:.5 E5:2 | C#5:4'); T.tune(flute, l, 0, 0, .4, -.1, .5); T.tune(vibes, l, 16, 0, .45, -.1, .5); T.tune(flute, l, 16, 12, .2, .3, .5)
    b2 = parse('C5:1 A4:.5 C5:.5 F5:2 | D5:1 C5:.5 D5:.5 F5:2 | E5:1 D5:.5 E5:.5 G5:2 | C#5:2 E5:2 | F5:1 E5:.5 D5:.5 A4:2 | B4:1 C5:.5 D5:.5 F5:2 | E5:4 | r:4'); T.tune(vibes, b2, 8, 0, .45, .1, .5); T.tune(clarinet, b2, 24, 0, .34, .1, .5)
    return T.render(1.5, 4200, .9, 40, 11000)
def mind():
    T = Track(66, 3, 32); P = THEME_C + BRIDGE_C + THEME_C + ['Am', 'Em', 'F', 'C', 'Dm', 'Am', 'Fm', 'G7']
    for b, c in enumerate(P):
        r, _ = chord(c, 36); _, n = chord(c, 55); [T.note(pad, b * 3, 3, m, .2, .4 * (i - 1), .9) for i, m in enumerate(n[:3])]; T.note(strings, b * 3, 2.9, r, .2, 0, .5); T.note(strings, b * 3, 2.9, r + 12, .1, 0, .6)
        for k in range(3): T.note(glock, b * 3 + k + (.5 if b % 2 else 0), 1, n[(k * 2 + b) % 3] + 24, .07, np.sin(b + k * 2) * .7, 1.2)
    T.tune(musicbox, THEME, 0, 12, .5, -.1, .9); T.tune(flute, BRIDGE, 8, 0, .26, .1, .9); T.tune(piano, THEME, 16, 0, .5, 0, .8); T.tune(musicbox, [(t + 1.5, d, m) for t, d, m in THEME], 16, 24, .14, .5, 1.1); T.tune(theremin, parse('C5:2 E5:1 | B4:3 | A4:2 C5:1 | G4:3 | F4:1 A4:1 D5:1 | C5:3 | Ab4:1 C5:1 F5:1 | D5:3'), 24, 0, .2, 0, 1)
    return T.render(4.0, 4200, 1.2)
def home():
    T = Track(96, 3, 48); P = THEME_C + THEME_C + BRIDGE_C + THEME_C + BRIDGE_C + THEME_C
    for b, c in enumerate(P):
        r, n0 = chord(c, 36); _, n = chord(c, 52); T.note(piano, b * 3, 1.4, r, .42, -.2, .25); [T.note(piano, b * 3 + k, .8, m, .2, .1, .25) for k in (1, 2) for m in n[:3]]
        if b >= 16: [T.note(strings, b * 3, 2.9, m, .1, .35 * (i - 1), .5) for i, m in enumerate(n[:3])]; T.note(bass, b * 3, 1.6, r, .3)
        if b >= 32: T.hit(brush(), b * 3 + 1, .22); T.hit(brush(), b * 3 + 2, .22)
    T.tune(piano, THEME, 0, 0, .62, 0, .35); T.tune(piano, THEME, 8, 12, .5, 0, .35); T.tune(piano, THEME, 8, 0, .3, 0, .35); T.tune(clarinet, BRIDGE, 16, 0, .34, -.1, .45); T.tune(strings, THEME, 24, 12, .22, .2, .5); T.tune(piano, THEME, 24, 0, .5, 0, .35); T.tune(strings, BRIDGE, 32, 12, .2, .2, .5); T.tune(trumpet, BRIDGE, 32, 0, .2, -.2, .5); T.tune(piano, THEME, 40, 12, .55, 0, .35); T.tune(strings, THEME, 40, 0, .2, .2, .5); T.tune(musicbox, THEME, 40, 24, .16, .4, .6)
    return T.render(1.9, 5200, .9)
ALL = dict(title=title, kitchen=kitchen, bureau=bureau, train=train, toys=toys, darkroom=darkroom, skeletons=skeletons, submarine=submarine, ice=ice, hotel=hotel, mind=mind, home=home)
