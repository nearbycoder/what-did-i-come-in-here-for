from kit import *
@model
def penguin(b):
    b.ball(.2, (0, .27, 0), 'charcoal', (.95, 1.28, .85)); b.ball(.17, (0, .25, -.045), 'white', (.86, 1.2, .82)); b.ball(.135, (0, .56, 0), 'charcoal', (1, .98, .95)); [b.ball(.062, (s * .045, .565, -.078), 'white', (1, 1.15, .75)) for s in (-1, 1)]; b.lathe([(.034, 0), (.02, .035), (0, .065)], (0, .54, -.115), 'orange', 12, (-90, 0, 0), (1.25, 1, .7)); [b.ball(.02, (s * .042, .583, -.12), 'black') for s in (-1, 1)]; [b.ball(.007, (s * .038, .59, -.137), 'white') for s in (-1, 1)]
    [b.ball(.07, (s * .195, .3, 0), 'charcoal', (.32, 1.9, .8), (0, 0, s * 14)) for s in (-1, 1)]; [b.ball(.055, (s * .085, .022, -.06), 'orange', (1, .4, 1.5)) for s in (-1, 1)]; b.ball(.05, (0, .08, .16), 'charcoal', (.8, .5, 1.2))
@model
def hat_top(b): b.cyl(.105, .012, (0, 0, 0), 'black', .003); b.cyl(.07, .12, (0, .062, 0), 'black', .008); b.cyl(.072, .025, (0, .022, 0), 'red', .002)
@model
def hat_bobble(b): b.lathe([(.112, -.03), (.115, .0), (.1, .05), (.05, .095), (0, .105)], mat='fabric_red'); b.torus(.11, .02, (0, -.02, 0), 'fabric_white'); b.ball(.035, (0, .12, 0), 'fabric_white')
@model
def hat_party(b): b.lathe([(.08, 0), (0, .19)], mat='purple'); b.ball(.025, (0, .19, 0), 'yellow'); [b.ball(.012, (math.cos(a) * r, y, math.sin(a) * r), 'yellow') for a, r, y in ((4.4, .065, .035), (5.3, .045, .085), (3.6, .042, .09), (5.0, .025, .13))]
@model
def fishy(b): b.ball(.05, (0, 0, 0), 'sky', (1.6, .8, .5)); b.prism([(0, 0), (.055, .045), (.04, 0), (.055, -.045)], .012, (.07, 0, 0), 'sky', .003); b.ball(.01, (-.05, .012, -.02), 'white'); b.ball(.006, (-.053, .012, -.028), 'black')
@model
def counter_ice(b):
    b.box((2.6, .95, .6), (0, .475, 0), 'enamel_mint', .03); b.box((2.7, .06, .72), (0, .97, 0), 'white', .02); [b.box((.05, .86, .02), (-1.2 + i * .3, .47, -.305), 'pink', .008) for i in range(9)]; b.box((2.5, .1, .02), (0, .1, -.31), 'chrome', .005)
    b.box((1.3, .02, .42), (-.45, 1.01, .02), 'chrome', .005); [(b.cyl(.085, .05, (-.95 + (i % 4) * .33, 1.03, -.09 + (i // 4) * .22), 'chrome', .006), b.ball(.08, (-.95 + (i % 4) * .33, 1.045, -.09 + (i // 4) * .22), m, (1, .5, 1))) for i, m in enumerate(('pink', 'cream', 'choc', 'mint', 'yellow', 'lilac', 'orange', 'sky'))]; b.tube([(-1.13, 1.0, -.22), (-1.13, 1.32, -.2), (-1.13, 1.38, .1)], .012, 'chrome'); b.tube([(.23, 1.0, -.22), (.23, 1.32, -.2), (.23, 1.38, .1)], .012, 'chrome'); b.box((1.36, .3, .012), (-.45, 1.17, -.225), 'glass', 0); b.box((1.36, .012, .3), (-.45, 1.345, -.06), 'glass', 0)
@model
def stool_ice(b): b.cyl(.17, .07, (0, .7, 0), 'enamel_red', .025); b.torus(.17, .012, (0, .68, 0), 'chrome'); b.cyl(.03, .66, (0, .35, 0), 'chrome'); b.lathe([(.18, 0), (.16, .025), (.03, .05)], mat='chrome'); b.torus(.12, .01, (0, .25, 0), 'chrome')
@model
def igloo(b):
    L = [0, .24, .5, .78, 1.08]; b.lathe([(1.05, 0)] + [(math.cos(a) * 1.05, math.sin(a) * 1.0) for a in [i * pi / 20 for i in range(1, 10)]] + [(0, 1.0)], mat='snow', seg=36); [b.torus(math.cos(a) * 1.052, .011, (0, math.sin(a) * 1.0, 0), 'ice_deep', seg=40, seg2=6) for a in L[1:]]
    for i, (p, q) in enumerate(zip(L, L[1:])):
        n = (13, 12, 10, 7)[i]
        for k in range(n):
            t = (k + .5 * (i % 2)) * 2 * pi / n
            if i < 2 and math.sin(t) < -.86: continue
            b.tube([(math.cos(a) * 1.052 * math.cos(t), math.sin(a), math.cos(a) * 1.052 * math.sin(t)) for a in (p, (p + q) / 2, q)], .009, 'ice_deep', seg=6)
    arch = lambda w, h: [(w, 0), (w, h)] + [(math.cos(a) * w, h + math.sin(a) * w) for a in [i * pi / 14 for i in range(1, 14)]] + [(-w, h), (-w, 0)]
    b.prism(arch(.44, .22) + arch(.33, .22)[::-1], .44, (0, 0, -1.02), 'snow', .02); b.prism(arch(.335, .22), .03, (0, 0, -1.05), 'navy', 0)
@model
def snowman(b): b.ball(.32, (0, .28, 0), 'snow'); b.ball(.23, (0, .72, 0), 'snow'); b.ball(.16, (0, 1.05, 0), 'snow'); b.lathe([(.022, 0), (0, .16)], (0, 1.04, -.14), 'orange', 10, (-90, 0, 0)); [b.ball(.018, (s * .055, 1.1, -.14), 'black') for s in (-1, 1)]; [b.ball(.02, (0, y, z), 'black') for y, z in ((.8, -.215), (.7, -.23), (.6, -.2))]; b.torus(.15, .035, (0, .92, 0), 'fabric_red'); b.box((.07, .2, .03), (.09, .82, -.19), 'fabric_red', .01, (0, 0, 8)); [b.tube([(s * .2, .75, 0), (s * .42, .9, -.05), (s * .5, 1.02, -.05)], .012, 'wood_dark', seg=6) for s in (-1, 1)]; b.cyl(.17, .02, (0, 1.19, 0), 'black'); b.cyl(.11, .16, (0, 1.27, 0), 'black', .008)
@model
def cone_giant(b): b.lathe([(.01, 0), (.3, 1.0), (.33, 1.04), (.28, 1.06)], mat='mustard'); [b.tube([(math.cos(a) * .015, .02, math.sin(a) * .015), (math.cos(a + 1.1) * .31, 1.0, math.sin(a + 1.1) * .31)], .008, 'brown', seg=5) for a in [i * pi / 4 for i in range(8)]]; [b.tube([(math.cos(a) * .015, .02, math.sin(a) * .015), (math.cos(a - 1.1) * .31, 1.0, math.sin(a - 1.1) * .31)], .008, 'brown', seg=5) for a in [i * pi / 4 for i in range(8)]]; b.ball(.34, (0, 1.22, 0), 'pink'); b.ball(.29, (0, 1.6, 0), 'cream'); b.ball(.24, (0, 1.92, 0), 'choc'); b.ball(.07, (0, 2.18, 0), 'red'); b.tube([(0, 2.24, 0), (.03, 2.34, 0), (.08, 2.38, 0)], .008, 'green_dark'); [b.box((.05, .012, .012), (math.cos(a) * r, y, math.sin(a) * r), c, .004, (0, a * 50, 40)) for a, r, y, c in ((4.2, .3, 1.38, 'blue'), (5, .32, 1.3, 'yellow'), (4.6, .27, 1.72, 'green'), (5.4, .25, 1.75, 'red'), (3.9, .21, 2.02, 'yellow'), (4.9, .2, 2.05, 'sky'))]
@model
def icicles(b): [b.lathe([(.035 + .015 * (i % 3), 0), (.0, -.2 - .13 * ((i * 7) % 4))], ((i - 7) * .2, 0, (i % 2) * .04), 'ice_clear', 8) for i in range(15)]; b.box((3.0, .06, .12), (0, .01, 0), 'snow', .025)
@model
def iceberg(b): b.prism([(-3, 0), (-2.2, 1.4), (-1.1, 1.1), (-.3, 2.6), (.6, 1.8), (1.5, 2.1), (3, 0)], 2.4, (0, 0, 0), 'ice', .12); b.prism([(-1.6, 0), (-.8, .9), (.4, .6), (1.2, 0)], 1.2, (1.6, 0, -1.4), 'snow', .08)
@model
def scoop(b): b.cyl(.013, .14, (0, .07, 0), 'enamel_red', .005); b.cyl(.007, .05, (0, .16, 0), 'chrome'); b.bowl([(.0, 0), (.026, .008), (.034, .03)], (0, .18, -.01), 'chrome', .003)
@model
def sundae(b): b.lathe([(.05, 0), (.045, .01), (.01, .02), (.01, .06), (.05, .09), (.07, .16), (.075, .2)], mat='glass_blue')
@model
def scoopball(b): b.ball(.06, (0, 0, 0), 'cream', (1, .85, 1)); b.torus(.052, .014, (0, -.03, 0), 'cream', seg2=8)
@model
def sled(b): [b.tube([(s * .22, .04, .6), (s * .22, .03, 0), (s * .22, .04, -.5), (s * .22, .14, -.72), (s * .22, .24, -.68)], .015, 'enamel_red') for s in (-1, 1)]; [b.box((.5, .02, .12), (0, .16, -.45 + i * .16), 'wood_pale', .006) for i in range(7)]; [b.cyl(.012, .13, (s * .22, .1, z), 'steel') for s in (-1, 1) for z in (-.35, .35)]
@model
def radio_set(b): b.box((.5, .32, .24), (0, .16, 0), 'olive' if False else 'green_dark', .015); [b.cyl(.035, .03, (x, .1, -.13), 'black', .006, (90, 0, 0)) for x in (-.15, 0, .15)]; b.box((.2, .1, .01), (-.1, .23, -.122), 'glow_amber', .003); b.cyl(.05, .01, (.14, .23, -.122), 'charcoal', .002, (90, 0, 0)); b.tube([(.2, .32, .05), (.2, .75, .05)], .004, 'chrome', seg=6)
@model
def hatbox(b): b.cyl(.17, .2, (0, .1, 0), 'pink', .008); b.cyl(.178, .05, (0, .21, 0), 'lilac', .008); b.torus(.172, .008, (0, .1, 0), 'ivory'); b.tube([(-.05, .235, 0), (-.03, .28, 0), (.03, .28, 0), (.05, .235, 0)], .007, 'ivory')
