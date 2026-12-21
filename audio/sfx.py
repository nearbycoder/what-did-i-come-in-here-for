"""Sound effects. Each function returns a mono signal; build.py writes them out."""
from dsp import *
S = {}
def fx(f): S[f.__name__] = f; return f
def click_(f=2200, d=.03, k=160): return (sine(f, d) * .5 + band(noise(d), 1500, 8000) * .5) * decay(d, k)
def knock(f=180, d=.12, k=40, n=.4): return sine(f, d) * decay(d, k) + band(noise(d), 200, 2500) * decay(d, k * 2.2) * n
def seq(notes, inst, gap, L=.5, wet=.18): return reverb(mix(*[(i * gap, inst(m, L)) for i, m in enumerate(notes)]), wet, 1.1)

@fx
def tap(): return knock(320, .07, 70, .35) * .6
@fx
def click(): return mix((0, click_(1700, .03, 170)), (.035, click_(2300, .025, 220), .5)) * .7
@fx
def ui(): return mix((0, xylo(79, .1), .5), (0, click_(), .3))
@fx
def tick(): return click_(2900, .025, 230) * .7
@fx
def beep(): return sine(880, .09) * adsr(int(.09 * SR), .004, .02, .8, .03) * .5
@fx
def switch(): return mix((0, click_(900, .04, 120)), (.018, knock(260, .06, 70, .5), .7))
@fx
def pick(): return mix((0, xylo(76, .1), .35), (0, click_(1200, .03, 130), .5))
@fx
def place(): return mix((0, knock(210, .12, 45, .5)), (0, xylo(69, .1), .18))
@fx
def pop(): return sweep(300, 1100, .07, .6) * decay(.07, 30)
@fx
def paper():
    n = noise(.3); e = np.abs(band(np.random.default_rng(3).standard_normal(len(n)), 0, 28)); e = e / e.max(); return band(n, 1400, 9000) * e * np.sin(np.pi * t_(.3) / .3) ** .6 * .5
@fx
def flap(): return mix(*[(i * .055, band(noise(.05), 300, 2600) * decay(.05, 55), .9 - i * .1) for i in range(6)])
@fx
def solve(): return seq([72, 76, 79, 84, 88], glock, .085, .8, .3) + 0
@fx
def pickup(): return seq([76, 83], vibes, .07, .4, .2)
@fx
def badge(): return mix((0, stamp()), (.28, seq([67, 72, 76, 79, 84], trumpet, .1, .22, .3), .6), (.28, seq([79, 84, 88, 91, 96], glock, .1, .5, .3), .5))
@fx
def sock(): return seq([84, 79, 82, 88], pluck, .09, .35, .15)
@fx
def wrong(): return mix((0, clarinet(58, .16)), (.17, clarinet(54, .3))) * .8
@fx
def ding(): return reverb(mallet(91, 1, ((1, 1, 3), (2.4, .5, 5), (4.5, .3, 8)), 1.4), .15)
@fx
def focus(): return band(noise(.22), 400, 2600) * np.sin(np.pi * t_(.22) / .22) ** 2 * .35
@fx
def whoosh(): d = .42; return sum(band(noise(d), f, f * 2.2) * np.exp(-((t_(d) / d - c) / .16) ** 2) for f, c in ((400, .3), (900, .5), (1800, .65))) * .4
@fx
def unlock(): return reverb(mix((0, click_(1100, .04, 100)), (.07, knock(300, .1, 50, .7)), (.15, click_(1900, .04, 120)), (.16, mallet(86, 1, L=.8), .22)), .12, .6)
@fx
def thunk(): return knock(95, .25, 20, .5)
@fx
def stamp(): return mix((0, knock(80, .24, 24, .9)), (.02, band(noise(.08), 300, 2000) * decay(.08, 45), .6), (.17, click_(700, .05, 80), .35))
@fx
def rattle(): return mix(*[(x, knock(f, .07, 60, 1), g) for x, f, g in ((0, 240, 1), (.07, 300, .8), (.13, 230, .9), (.21, 280, .6), (.27, 250, .4))])
@fx
def creak():
    d = .75; f = 150 + 90 * np.sin(np.pi * t_(d) / d) + 22 * np.sin(2 * np.pi * 7 * t_(d)); ph = np.cumsum(f) / SR; saw = 2 * (ph % 1) - 1; return band(saw, 350, 2600) * np.sin(np.pi * t_(d) / d) ** .8 * .5
@fx
def slide(): d = .4; return band(noise(d), 250, 1700) * np.sin(np.pi * t_(d) / d) * .6
@fx
def drawer(): return mix((0, slide(), .8), (.36, knock(170, .15, 38, .7)))
@fx
def safe(): return reverb(mix(*[(i * .06, click_(2100, .03, 200), .5) for i in range(5)], (.36, knock(70, .5, 11, .4), 1.2), (.4, creak(), .3)), .2, 1.4)
@fx
def fridge(): return mix((0, knock(120, .2, 26, .6)), (.05, sum(sine(f, .8) for f in (100, 200, 301)) * adsr(int(.8 * SR), .1, .1, .7, .5) * .12))
@fx
def toaster(): return mix((0, click_(600, .05, 80)), (.02, mallet(74, 1, ((1, 1, 6), (2.1, .6, 9), (3.7, .5, 12)), .7), .7), (.05, knock(200, .1, 50, 1)))
@fx
def microwave(): return mix((0, sum(sine(f, 1.1) for f in (120, 240, 361)) * adsr(int(1.1 * SR), .05, .1, .9, .05) * .13), (1.12, sine(1320, .12), .4), (1.3, sine(1320, .12), .4), (1.48, sine(1320, .3) * decay(.3, 6), .4))
@fx
def shutter(): return mix((0, click_(1500, .05, 90)), (.05, band(noise(.05), 800, 6000) * decay(.05, 60)), (.13, click_(1100, .05, 90), .8))
@fx
def doorknob(): return mix((0, creak()[:int(.3 * SR)] * np.linspace(1, 0, int(.3 * SR)), .5), (.26, click_(900, .05, 90)), (.31, knock(260, .1, 50, .7)))
@fx
def dooropen(): return reverb(mix((0, knock(130, .2, 28, .7)), (.08, creak(), .55), (.1, band(noise(.9), 150, 900) * np.sin(np.pi * t_(.9) / .9) ** 2, .25)), .22, 1.5)
@fx
def phone(): r = (sine(425, .4) + sine(455, .4) + .3 * mallet(88, 1, L=.4)) * (.6 + .4 * np.sign(sine(22, .4))); r *= adsr(len(r), .005, .05, .9, .05); return band(mix((0, r), (.6, r)), 250, 5000) * .5
@fx
def holdmusic(): return band(mix(*[(i * .24, harm(m, .22, (1, 0, .4, 0, .15)), .5) for i, m in enumerate([67, 76, 74, 72, 72, 69, 69, 77, 76, 74])]), 400, 2800)
@fx
def trainwhistle(): d = 1.5; e = adsr(int(d * SR), .12, .1, .9, .5); return reverb((sum(sine(f * 1.0, d) for f in (311, 370, 466, 622)) * .22 + band(noise(d), 700, 4000) * .06) * e * (1 + .06 * sine(6, d)), .35, 2)
@fx
def steam(): d = 1.3; return band(noise(d), 1500, 11000) * adsr(int(d * SR), .04, .3, .5, .7) * .45
@fx
def sonar(): return reverb(sine(1180, .5) * decay(.5, 6) * np.minimum(1, t_(.5) / .004), .6, 2.4, 3000) * .7
@fx
def bubble(): return mix(*[(x, sweep(f, f * 2.1, .09, .8) * np.sin(np.pi * t_(.09) / .09), g) for x, f, g in ((0, 330, 1), (.07, 480, .8), (.13, 400, .7), (.22, 620, .6))])
@fx
def water(): r = np.random.default_rng(5); return mix((0, band(noise(1.0), 300, 2500) * np.sin(np.pi * t_(1.0)) ** .7, .22), *[(r.uniform(0, .85), sweep(f := r.uniform(300, 900), f * 1.8, .06) * np.sin(np.pi * t_(.06) / .06), .4) for _ in range(22)])
@fx
def drip(): return reverb(sweep(700, 1700, .05, .5) * decay(.05, 40), .7, 1.6)
@fx
def sand(): return band(noise(.8), 3500, 12000) * np.sin(np.pi * t_(.8) / .8) ** .7 * .3
@fx
def blow(): return band(noise(.35), 250, 1500) * np.sin(np.pi * t_(.35) / .35) * .5
@fx
def match(): e = np.concatenate([np.linspace(.2, 1, int(.12 * SR)), np.exp(-t_(.48) * 7)]); return band(noise(.6)[:len(e)], 1500, 9000) * e * .5
@fx
def organ_chord(): return reverb(sum(pipeorg(m, 1.7) for m in (38, 50, 57, 62, 65, 69)) * .3, .5, 3)
@fx
def squeak(): return mix((0, sweep(900, 1700, .08, .7) * np.sin(np.pi * t_(.08) / .08)), (.1, sweep(1400, 1000, .1) * np.sin(np.pi * t_(.1) / .1), .8)) * .6
@fx
def step_tile(): return knock(230, .08, 65, .5) * .8
@fx
def step_wood(): return knock(140, .11, 45, .4)
@fx
def step_carpet(): return band(noise(.1), 120, 900) * decay(.1, 45) * .8
@fx
def step_metal(): return mix((0, knock(170, .1, 45, .4)), (0, mallet(64, 1, ((1, 1, 14), (2.7, .7, 20), (5.1, .4, 30)), .3), .3))
@fx
def note_xylo(): return xylo(60, .5)
@fx
def note_organ(): return reverb(pipeorg(60, .7), .3, 1.8)
@fx
def babble_brass(): return harm(57, .085, (1, .8, .55, .4, .22, .1), .008, .03)
@fx
def babble_reed(): return harm(62, .08, (1, .06, .6, .06, .3, 0, .12), .01, .03)
@fx
def babble_bubble(): return sweep(320, 560, .075, .7) * np.sin(np.pi * t_(.075) / .075)
@fx
def babble_bone(): return bones(67, .1)[:int(.1 * SR)] * np.linspace(1, 0, int(.1 * SR))
@fx
def babble_squeak(): return sweep(980, 1350, .07) * np.sin(np.pi * t_(.07) / .07)
