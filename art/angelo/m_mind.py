from kit import *
@model
def jar(b): b.lathe([(.05, 0), (.06, .015), (.06, .12), (.045, .145), (.045, .16)], mat='glass_blue', seg=18); b.cyl(.05, .02, (0, .168, 0), 'gold', .004); b.ball(.022, (0, .07, 0), 'glow_warm'); b.box((.05, .03, .003), (0, .06, -.061), 'paper', .001)
@model
def shelf_jars(b):
    [b.box((2.0, .04, .3), (0, y, 0), 'wood_dark', .01) for y in (0, .5, 1.0, 1.5, 2.0, 2.5)]; [b.box((.06, 2.6, .34), (x, 1.27, 0), 'wood_dark', .012) for x in (-1.0, 1.0)]; g = ('glow_warm', 'glow_blue', 'glow_pink', 'glow_teal', 'glow_purple')
    for r in range(5):
        for i in range(9):
            if (r * 5 + i * 3) % 7 == 0: continue
            x = -.84 + i * .21; y = .02 + r * .5; h = .16 + ((i * 3 + r) % 4) * .05; b.lathe([(.055, 0), (.062, .015), (.062, h * .8), (.04, h), (.04, h + .02)], (x, y, 0), 'glass_blue', 12); b.cyl(.045, .02, (x, y + h + .025, 0), 'gold', .003, seg=12); b.ball(.024, (x, y + h * .4, 0), g[(r + i) % 5], seg=10)
@model
def pedestal(b): b.lathe([(.16, 0), (.15, .04), (.09, .08), (.08, .6), (.12, .66), (.17, .7), (.17, .74), (0, .74)], mat='bone', seg=32); b.torus(.12, .012, (0, .67, 0), 'gold')
@model
def cardcat(b): b.box((1.3, 1.15, .45), (0, .675, 0), 'wood_red', .015); b.box((1.36, .05, .5), (0, 1.27, 0), 'wood_dark', .012); [b.box((.09, .1, .4), (x, .05, 0), 'wood_dark', .01) for x in (-.55, .55)]; [(b.box((.28, .22, .02), ((i - 1.5) * .31, .27 + j * .26, -.23), 'wood', .008), b.box((.12, .05, .006), ((i - 1.5) * .31, .31 + j * .26, -.243), 'paper', .002), b.ball(.012, ((i - 1.5) * .31, .22 + j * .26, -.25), 'brass')) for i in range(4) for j in range(4)]
@model
def cake_board(b): b.box((1.5, .05, .55), (0, .025, 0), 'wood_pale', .015); [b.cyl(.2, .02, (x, .06, 0), 'white', .006, seg=36) for x in (-.49, 0, .49)]
def tier(b, r, m, icing): b.cyl(r, .1, (0, .05, 0), m, .012, seg=36); b.torus(r * .97, .014, (0, .1, 0), icing, seg=36); [b.ball(.016, (math.cos(a) * r, .085, math.sin(a) * r), icing, (1, 1.6, .7), seg=8) for a in [i * 2 * pi / int(r * 70) for i in range(int(r * 70))]]
for i, (r, m, c) in enumerate(((.18, 'choc', 'pink'), (.145, 'pink', 'white'), (.11, 'cream', 'red'), (.075, 'yellow', 'white'))): MODELS['tier%d' % i] = (lambda r, m, c: lambda b: tier(b, r, m, c))(r, m, c)
@model
def placed_body(b):
    # Ms. Placed: a lilac cardigan, somebody else's glasses, and excellent posture
    b.lathe([(.2, 0), (.17, .3), (.14, .62), (.15, .78), (.17, .95), (.15, 1.14), (.07, 1.24), (.05, 1.3)], mat='fabric_lilac', k=(1, 1, .8)); b.lathe([(.16, .62), (.22, .3), (.27, .02), (.0, .02)], mat='velvet_purple', k=(1, 1, .8)); b.ball(.115, (0, 1.42, 0), 'skin', (.92, 1.08, .95)); b.ball(.13, (0, 1.47, .03), 'grey_light', (1, 1, .95)); b.ball(.07, (0, 1.62, .03), 'grey_light'); [b.ball(.018, (s * .04, 1.42, -.103), 'black', (1, 1.15, .5)) for s in (-1, 1)]; [b.torus(.034, .006, (s * .042, 1.425, -.112), 'purple', (90, 0, 0), 20, 7) for s in (-1, 1)]; [b.prism([(0, 0), (.035, .03), (.02, -.01)], .008, (s * .07, 1.445, -.108), 'purple', .002, (0, 180 if s < 0 else 0, 0)) for s in (-1, 1)]; b.box((.03, .005, .006), (0, 1.43, -.116), 'purple', .002); b.ball(.016, (0, 1.395, -.112), 'skin'); b.tube([(-.03, 1.352, -.1), (0, 1.345, -.106), (.03, 1.352, -.1)], .006, 'red', seg=6)
    [b.tube([(s * .15, 1.15, 0), (s * .23, .93, -.02), (s * .1, .83, -.17)], .045, 'fabric_lilac', taper=.8) for s in (-1, 1)]; [b.ball(.035, (s * .06, .83, -.19), 'skin') for s in (-1, 1)]; [b.ball(.012, (0, y, -.125), 'ivory') for y in (.75, .88, 1.01)]; b.tube([(-.05, 1.2, -.06), (-.04, 1.1, -.12), (0, 1.06, -.13), (.04, 1.1, -.12), (.05, 1.2, -.06)], .008, 'ivory', seg=6)
@model
def nana(b):
    # Dot, eighty today
    b.lathe([(.22, .0), (.24, .3), (.2, .55), (.21, .72), (.22, .9), (.17, 1.05), (.07, 1.13), (.06, 1.18)], mat='fabric_blue', k=(1, 1, .85)); b.box((.3, .5, .02), (0, .55, -.185), 'fabric_cream', .02, (3, 0, 0)); b.box((.2, .26, .02), (0, .92, -.175), 'fabric_cream', .02, (-6, 0, 0)); b.ball(.12, (0, 1.29, 0), 'skin', (.98, 1.05, .96)); [b.ball(.06, (math.cos(a) * .1, 1.36 + math.sin(a * 2) * .03, .02 + math.sin(a) * .08), 'white') for a in [i * pi / 5 for i in range(11)]]; b.ball(.11, (0, 1.38, .03), 'white'); [b.ball(.055, (x, 1.44, z), 'white') for x, z in ((-.05, 0), (.05, 0), (0, .06), (0, -.04))]; [b.ball(.014, (s * .042, 1.3, -.11), 'black', (1.2, .8, .5)) for s in (-1, 1)]; [b.torus(.032, .004, (s * .044, 1.3, -.118), 'gold', (90, 0, 0), 20, 6) for s in (-1, 1)]; b.ball(.018, (0, 1.268, -.12), 'skin'); [b.ball(.026, (s * .068, 1.25, -.09), 'pink', (1, .8, .5)) for s in (-1, 1)]; b.tube([(-.04, 1.232, -.103), (-.02, 1.214, -.112), (.02, 1.214, -.112), (.04, 1.232, -.103)], .006, 'red_dark', seg=6)
    [b.tube([(s * .18, 1.0, 0), (s * .27, .8, -.05), (s * .13, .72, -.24)], .05, 'fabric_blue', taper=.8) for s in (-1, 1)]; [b.ball(.038, (s * .09, .72, -.27), 'skin') for s in (-1, 1)]; [b.ball(.055, (s * .09, .03, -.08), 'fabric_red', (1, .7, 1.6)) for s in (-1, 1)]
@model
def cake_home(b): b.cyl(.2, .012, (0, .006, 0), 'white', .004, seg=36); b.cyl(.165, .1, (0, .06, 0), 'choc', .015, seg=36); b.torus(.16, .015, (0, .11, 0), 'pink', seg=36); b.cyl(.158, .014, (0, .112, 0), 'pink', .005, seg=36); [b.ball(.016, (math.cos(a) * .165, .095, math.sin(a) * .165), 'pink', (1, 1.7, .7), seg=8) for a in [i * pi / 9 for i in range(18)]]; b.text('80', .1, (0, .121, .0), 'white', .006, (90, 0, 0))
@model
def candlebox(b): b.box((.14, .03, .09), (0, .015, 0), 'enamel_red', .003); b.box((.1, .002, .05), (0, .031, 0), 'ivory', 0); [b.cyl(.004, .07, (0, .036, -.02 + i * .01), ('pink', 'yellow', 'sky', 'mint', 'white')[i], .001, (0, 0, 90), 8) for i in range(5)]
@model
def matchbox(b): b.box((.06, .018, .04), (0, .009, 0), 'yellow', .002); b.box((.056, .013, .042), (.004, .009, 0), 'red', .001)
@model
def dressform(b): b.lathe([(.16, 0), (.14, .02), (.02, .05), (.02, .8), (.12, .84), (.15, 1.0), (.12, 1.12), (.16, 1.3), (.1, 1.42), (.04, 1.45), (.04, 1.52), (0, 1.53)], mat='fabric_cream', k=(1, 1, .75))
@model
def trunk(b): b.box((.9, .42, .5), (0, .21, 0), 'leather', .02); b.lathe([(.25, -.45), (.25, .45)], (0, .42, 0), 'leather', 24, (0, 0, 90), (1, 1, 1)); [b.box((.05, .46, .52), (x, .21, 0), 'brass', .008) for x in (-.3, .3)]; b.box((.1, .12, .03), (0, .4, -.26), 'gold', .01)
@model
def island(b): b.lathe([(.0, -1.6), (1.2, -1.1), (3.2, -.5), (4.9, -.18), (5.2, -.02), (0, 0)], mat='wood_dark', seg=40); b.torus(5.15, .06, (0, -.05, 0), 'gold', seg=48)
