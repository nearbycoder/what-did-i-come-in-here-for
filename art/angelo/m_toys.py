from kit import *
@model
def toy_bench(b): b.box((1.5, .06, .7), (0, .8, 0), 'wood_pale', .02); [b.box((.09, .77, .09), (x, .385, z), c, .02) for x, z, c in ((-.66, -.27, 'red'), (.66, -.27, 'blue'), (-.66, .27, 'yellow'), (.66, .27, 'green'))]; b.box((1.36, .1, .04), (0, .7, -.28), 'yellow', .015); b.box((1.3, .03, .5), (0, .25, 0), 'wood_pale', .01)
@model
def toy_table(b): b.cyl(.55, .05, (0, .74, 0), 'enamel_red', .02, seg=40); b.cyl(.46, .02, (0, .77, 0), 'yellow', .008, seg=40); b.lathe([(.3, 0), (.28, .03), (.07, .1), (.06, .3), (.1, .4), (.06, .5), (.07, .7), (.2, .73)], mat='blue')
@model
def jackbox(b):
    b.box((.3, .3, .3), (0, .15, 0), 'enamel_teal', .02); [b.box((.2, .2, .01), (0, .15, z), 'yellow', .01) for z in (-.151, .151)]; b.text('?', .16, (0, .15, -.158), 'red', .006); b.cyl(.012, .06, (.17, .15, 0), 'brass', .003, (0, 0, 90)); b.box((.015, .1, .02), (.2, .19, 0), 'brass', .004); b.ball(.02, (.225, .235, 0), 'red')
    b.part('lid', (0, .3, .15)); b.box((.31, .025, .31), (0, .312, 0), 'enamel_red', .01); 
@model
def jack_doll(b):
    with b.at((0, -.28, 0)):
        b.tube([(math.cos(i * .8) * .07, .05 + i * .011, math.sin(i * .8) * .07) for i in range(32)], .008, 'steel', seg=6); b.ball(.09, (0, .5, 0), 'skin'); b.ball(.022, (0, .495, -.09), 'red'); b.torus(.075, .025, (0, .41, 0), 'yellow'); b.lathe([(.09, .56), (.05, .66), (.0, .74)], mat='purple'); b.ball(.025, (0, .745, 0), 'yellow'); [b.tube([(s * .06, .39, 0), (s * .16, .42, -.02), (s * .2, .5, -.05)], .022, 'purple') for s in (-1, 1)]; [b.ball(.028, (s * .205, .52, -.055), 'white') for s in (-1, 1)]; b.face(-.082, .52, 0, .9, gap=.06, r=.02)
@model
def doll(b):
    b.lathe([(.001, 0), (.062, 0), (.085, .05), (.09, .11), (.075, .16), (.058, .185)], mat='enamel_red'); b.lathe([(.058, .185), (.066, .21), (.066, .25), (.045, .29), (.001, .305)], mat='enamel_red'); b.torus(.0885, .004, (0, .12, 0), 'gold'); b.ball(.05, (0, .24, -.024), 'skin', (1, 1, .95)); b.face(-.069, .25, 0, .55, gap=.05, r=.018); b.ball(.011, (-.026, .23, -.068), 'pink', (1, 1, .4)); b.ball(.011, (.026, .23, -.068), 'pink', (1, 1, .4)); b.tube([(-.045, .26, -.045), (-.02, .285, -.058), (0, .277, -.066), (.02, .285, -.058), (.045, .26, -.045)], .009, 'brown'); b.ball(.03, (0, .1, -.072), 'ivory', (1.2, 1.2, .5))
@model
def robot_toy(b):
    b.box((.05, .05, .045), (0, .045, 0), 'enamel_teal', .008); b.box((.04, .034, .036), (0, .088, 0), 'steel', .007); [b.ball(.006, (x, .09, -.019), 'glow_amber') for x in (-.009, .009)]; b.cyl(.0015, .018, (0, .112, 0), 'steel'); b.ball(.004, (0, .122, 0), 'red'); [b.cyl(.013, .012, (x, .014, z), 'rubber', .003, (0, 0, 90), 14) for x in (-.027, .027) for z in (-.014, .014)]; b.torus(.01, .003, (0, .05, .03), 'gold', (90, 0, 0), 12, 6); b.box((.02, .01, .003), (0, .05, -.024), 'yellow', .002)
@model
def scale_toy(b):
    b.lathe([(.15, 0), (.13, .03), (.03, .06), (.025, .36), (.0, .38)], mat='brass'); b.part('beam', (0, .36, 0)); b.box((.56, .022, .022), (0, .36, 0), 'gold', .006); b.ball(.025, (0, .36, 0), 'enamel_red'); b.box((.01, .1, .008), (0, .3, -.02), 'red', .002)
    for n, x in (('panL', -.27), ('panR', .27)): b.part(n, (x, .36, 0)); [b.tube([(x, .36, 0), (x + math.cos(a) * .1, .16, math.sin(a) * .1)], .002, 'gold', seg=5) for a in (.5, 2.6, 4.7)]; b.bowl([(.0, .135), (.06, .14), (.115, .165)], (x, 0, 0), 'brass', .005)
def gear(b, n, m):
    r = n * .0062; out = []; [out.extend([(math.cos(a) * q, math.sin(a) * q) for a, q in ((t - .32 * s, r - .012), (t - .2 * s, r + .008), (t + .2 * s, r + .008), (t + .32 * s, r - .012))]) for s in (2 * pi / n,) for t in [i * s for i in range(n)]]; b.prism(out, .03, (0, 0, 0), m, .002); b.cyl(.02, .04, (0, 0, 0), 'gold', .004, (90, 0, 0)); b.cyl(max(.025, r * .7), .034, (0, 0, 0), m, .004, (90, 0, 0))
for n, m in ((8, 'red'), (10, 'orange'), (12, 'yellow'), (16, 'green'), (20, 'teal'), (24, 'blue'), (30, 'purple'), (36, 'pink')): MODELS['gear%d' % n] = (lambda n, m: lambda b: gear(b, n, m))(n, m)
@model
def horse(b):
    [b.tube([(x, .16, -.5), (x, .04, -.25), (x, .0, 0), (x, .04, .25), (x, .16, .5)], .022, 'red') for x in (-.16, .16)]; b.ball(.2, (0, .58, .03), 'wood_pale', (.85, .85, 1.6)); [b.tube([(x * .8, .5, z), (x, .06, z * 1.25)], .035, 'wood_pale') for x in (-.16, .16) for z in (-.22, .24)]; b.tube([(0, .62, -.24), (0, .85, -.38), (0, .95, -.42)], .1, 'wood_pale', taper=[1.2, .85, .8]); b.ball(.1, (0, .95, -.5), 'wood_pale', (.75, .8, 1.5)); [b.ball(.02, (x, .99, -.5), 'black') for x in (-.07, .07)]; [b.ball(.05, (0, 1.05 - i * .07, -.33 + i * .035), 'fabric_orange', (.6, 1, 1)) for i in range(6)]; b.box((.26, .05, .3), (0, .75, .02), 'fabric_blue', .02); b.cyl(.015, .34, (0, .9, -.38), 'red', .004, (0, 0, 90)); b.tube([(0, .62, .36), (0, .55, .46), (0, .35, .5)], .035, 'fabric_orange', taper=[1, 1.2, .3])
@model
def teddy(b): b.ball(.16, (0, .17, 0), 'fabric_brown', (1, 1.05, .85)); b.ball(.12, (0, .39, 0), 'fabric_brown'); [b.ball(.045, (x, .49, 0), 'fabric_brown', (1, 1, .6)) for x in (-.09, .09)]; b.ball(.05, (0, .365, -.1), 'fabric_cream', (1.1, .9, .7)); b.ball(.014, (0, .385, -.135), 'black'); b.face(-.108, .42, 0, .7, gap=.08, r=.02, mouth='black'); [b.ball(.06, (x, .06, -.14), 'fabric_brown', (.9, .9, 1.5)) for x in (-.1, .1)]; [b.ball(.05, (x, .23, -.06), 'fabric_brown', (.8, 1.5, .8), (30, 0, x * 200)) for x in (-.16, .16)]; b.box((.09, .035, .02), (0, .285, -.12), 'red', .01)
@model
def dollhouse(b):
    b.box((.7, .55, .34), (0, .28, 0), 'pink', .01); b.prism([(-.41, 0), (.41, 0), (0, .3)], .4, (0, .55, 0), 'enamel_teal', .01); [b.box((.13, .13, .01), (x, y, -.172), 'glow_warm', .003) for x in (-.21, .21) for y in (.16, .4)]; [b.box((.15, .015, .014), (x, y - .072, -.176), 'white', .003) for x in (-.21, .21) for y in (.16, .4)]; b.box((.13, .24, .015), (0, .125, -.174), 'yellow', .005); b.ball(.01, (.04, .12, -.186), 'gold'); b.box((.08, .2, .08), (.2, .78, .05), 'brick', .005)
@model
def rocket(b): b.lathe([(.05, .08), (.1, .14), (.11, .3), (.07, .48), (.0, .6)], mat='enamel_white'); b.lathe([(.082, .45), (.0, .605)], mat='enamel_red'); b.torus(.036, .01, (0, .33, -.105), 'brass', (90, 0, 0)); b.ball(.032, (0, .33, -.095), 'glass_blue', (1, 1, .5)); [b.prism([(.07, .18), (.17, .0), (.16, .1), (.1, .28)], .014, (0, 0, 0), 'enamel_red', .003, (0, a, 0)) for a in (0, 120, 240)]
@model
def shelf_toy(b): [b.box((1.7, .03, .3), (0, y, 0), 'wood_pale', .008) for y in (0, .42, .84)]; [b.box((.04, .9, .3), (x, .42, 0), c, .01) for x, c in ((-.86, 'blue'), (.86, 'red'))]
@model
def bunting(b): b.tube([(-1.5, 0, 0), (-.75, -.16, 0), (0, -.2, 0), (.75, -.16, 0), (1.5, 0, 0)], .006, 'white'); [b.prism([(-.09, 0), (.09, 0), (0, -.2)], .005, (x, -.2 + .2 * (x / 1.5) ** 2, 0), c, .001) for x, c in zip([-1.25 + i * .357 for i in range(8)], ('red', 'yellow', 'blue', 'green') * 2)]
@model
def drum(b): b.cyl(.16, .02, (0, .01, 0), 'wood_dark', .003); b.cyl(.17, .2, (0, .12, 0), 'enamel_red', .005); [b.torus(.172, .012, (0, y, 0), 'gold') for y in (.03, .22)]; b.cyl(.165, .01, (0, .225, 0), 'paper', .003); [b.tube([(math.cos(a) * .174, .03, math.sin(a) * .174), (math.cos(a + .26) * .174, .22, math.sin(a + .26) * .174)], .004, 'ivory', seg=5) for a in [i * pi / 6 for i in range(12)]]
@model
def abc(b): [(b.box((.12, .12, .12), p, c, .012, (0, r, 0)), None) for p, c, r in (((-.07, .06, 0), 'red', 8), ((.08, .06, .01), 'blue', -12), ((.0, .18, 0), 'yellow', 20))]
@model
def lamp_balloon(b): b.gores(.2, (0, 0, 0), ['glow_warm', 'glow_warm', 'red', 'glow_warm', 'glow_warm', 'yellow'], (1, 1.1, 1)); b.lathe([(.1, -.24), (.13, -.19)], mat='red'); b.box((.12, .09, .12), (0, -.42, 0), 'wood', .015); [b.tube([(x * 1.8, -.2, z * 1.8), (x, -.38, z)], .003, 'wood_pale', seg=5) for x in (-.055, .055) for z in (-.055, .055)]; b.tube([(0, .2, 0), (0, .6, 0)], .004, 'white', seg=5)
@model
def windkey(b): b.cyl(.008, .07, (0, -.02, 0), 'gold', .002); [b.torus(.022, .007, (x, .035, 0), 'gold', (90, 0, 0), 18, 8) for x in (-.022, .022)]
@model
def pan_brass(b): b.bowl([(.0, 0), (.06, .005), (.115, .03)], mat='brass', wall=.005)
@model
def gearbag(b): b.lathe([(.05, 0), (.075, .03), (.06, .09), (.025, .115), (.04, .14)], mat='fabric_green'); b.torus(.028, .006, (0, .113, 0), 'gold')
