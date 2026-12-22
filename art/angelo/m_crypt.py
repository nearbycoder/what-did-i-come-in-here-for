from kit import *
def bone(b, l, r, loc=(0, 0, 0), rot=(0, 0, 0)):
    with b.at(loc, rot): b.tube([(0, -l / 2, 0), (0, -l / 4, 0), (0, l / 4, 0), (0, l / 2, 0)], r, 'bone', taper=[1.25, .85, .85, 1.25], seg=8); [b.ball(r * 1.5, (sx * r * .9, s * l / 2, 0), 'bone', seg=10) for sx in (-1, 1) for s in (-1, 1)]
def skullhead(b, y, k=1):
    b.ball(.1 * k, (0, y + .03 * k, 0), 'bone', (.92, .95, 1.05)); b.box((.1 * k, .06 * k, .09 * k), (0, y - .062 * k, -.035 * k), 'bone', .018 * k); [b.ball(.03 * k, (s * .037 * k, y + .02 * k, -.083 * k), 'black', (1, 1.1, .6)) for s in (-1, 1)]; b.ball(.012 * k, (0, y - .018 * k, -.1 * k), 'black', (1, 1.4, .6)); [b.box((.012 * k, .02 * k, .008 * k), (x * .016 * k, y - .062 * k, -.083 * k), 'white', .002) for x in range(-2, 3)]
def ribs(b, y, k=1):
    b.tube([(0, y - .16 * k, .02), (0, y + .16 * k, .03)], .018 * k, 'bone', seg=8)
    for i in range(5): w = (.1 + .022 * math.sin((i + 1) * .75)) * k; b.torus(w, .0095 * k, (0, y + .12 * k - i * .055 * k, -.015), 'bone', (8, 0, 0), 22, 7)
    b.box((.026 * k, .2 * k, .015 * k), (0, y + .02 * k, -.1 * k), 'bone', .006)
@model
def skeleton(b):
    ribs(b, 1.18); b.tube([(0, .86, .02), (0, 1.04, .02)], .02, 'bone', seg=8); b.lathe([(.05, .78), (.11, .86), (.07, .9)], mat='bone', k=(1, 1, .6)); [bone(b, .36, .017, (s * .085, .62, 0), (0, 0, s * 3)) for s in (-1, 1)]; [bone(b, .36, .015, (s * .095, .24, 0)) for s in (-1, 1)]; [b.box((.07, .035, .17), (s * .097, .02, -.04), 'bone', .014) for s in (-1, 1)]; b.tube([(-.17, 1.32, 0), (0, 1.36, 0), (.17, 1.32, 0)], .013, 'bone', seg=8); [bone(b, .27, .014, (s * .2, 1.18, 0), (0, 0, s * 10)) for s in (-1, 1)]; [bone(b, .24, .012, (s * .205, .98, -.1), (62, 0, -s * 10)) for s in (-1, 1)]; [b.ball(.03, (s * .19, .92, -.22), 'bone', (1, .7, 1.2)) for s in (-1, 1)]; b.tube([(0, 1.34, .02), (0, 1.42, .01)], .015, 'bone', seg=8); skullhead(b, 1.52)
@model
def bone_skull(b): skullhead(b, .12)
@model
def bone_ribs(b): ribs(b, .18)
@model
def bone_hip(b): b.lathe([(.05, .02), (.12, .11), (.09, .16)], mat='bone', k=(1.2, 1, .7)); [b.ball(.04, (s * .06, .06, -.02), 'black', (.8, 1, .8)) for s in (-1, 1)]
@model
def bone_leg(b): bone(b, .3, .02, (0, .18, 0))
@model
def bone_arm(b): bone(b, .22, .014, (-.02, .14, 0), (0, 0, 8)); bone(b, .2, .011, (.03, .13, 0), (0, 0, -6))
@model
def bone_hand(b): b.box((.07, .07, .025), (0, .06, 0), 'bone', .012); [b.tube([(x, .09, 0), (x * 1.4, .15, -.008), (x * 1.5, .2 - abs(x) * .6, -.02)], .009, 'bone', seg=7) for x in (-.03, -.01, .01, .03)]; b.tube([(.035, .05, 0), (.07, .08, 0), (.08, .11, -.01)], .009, 'bone', seg=7)
@model
def bone_foot(b): b.ball(.035, (0, .035, .07), 'bone'); b.box((.06, .035, .1), (0, .03, 0), 'bone', .014); [b.tube([(x, .03, -.04), (x * 1.3, .02, -.12)], .009, 'bone', seg=7) for x in (-.03, -.015, 0, .015, .03)]
@model
def organ(b):
    b.box((1.5, .8, .5), (0, .4, .1), 'wood_black', .02); b.box((1.6, .06, .6), (0, .82, .03), 'wood_dark', .012); b.box((1.5, .55, .22), (0, 1.12, .24), 'wood_black', .015); b.box((1.62, .07, .3), (0, 1.42, .24), 'wood_dark', .015); [b.box((.3, .5, .02), (x, .4, -.155), 'wood_dark', .015) for x in (-.5, 0, .5)]
    for i in range(11): h = 1.25 - abs(i - 5) * .13; x = (i - 5) * .135; b.cyl(.052, h, (x, 1.45 + h / 2, .24), 'copper', .008, seg=16); b.lathe([(.052, 0), (.062, .03), (.05, .06)], (x, 1.45 + h, .24), 'gold', 16); b.box((.05, .05, .03), (x, 1.62, .19), 'black', .01)
    [skull_small(b, s * .7, 1.5) for s in (-1, 1)]; [b.box((.12, .012, .035), (x, .06, -.24), 'brass', .004) for x in (-.2, 0, .2)]
def skull_small(b, x, y):
    with b.at((x, y, .2), k=.7): skullhead(b, .05)
@model
def bookcase(b): b.box((1.5, 1.35, .04), (0, .675, .14), 'wood_black', .005); [b.box((.05, 1.35, .32), (x, .675, 0), 'wood_dark', .01) for x in (-.75, .75)]; [b.box((1.5, .04, .32), (0, y, 0), 'wood_dark', .008) for y in (.02, .48, .92, 1.34)]; b.box((1.64, .06, .38), (0, 1.38, 0), 'wood_dark', .015)
@model
def mirror_tall(b): b.box((1.5, .72, .03), (0, 0, .015), 'wood_black', .01); [b.box(s, p, 'gold', .018) for s, p in (((1.62, .08, .06), (0, .38, 0)), ((1.62, .08, .06), (0, -.38, 0)), ((.08, .8, .06), (-.77, 0, 0)), ((.08, .8, .06), (.77, 0, 0)))]; [b.ball(.05, (x, y, -.01), 'gold') for x in (-.77, .77) for y in (-.38, .38)]; b.lathe([(.0, .0), (.1, .03), (.05, .1), (.0, .16)], (0, .41, 0), 'gold')
@model
def coffin(b):
    P = [(-.18, 0), (.18, 0), (.34, 1.35), (.2, 1.85), (-.2, 1.85), (-.34, 1.35)]; b.prism(P, .32, (0, 0, .04), 'wood_dark', .012); b.prism([(x * .84, .06 + y * .94) for x, y in P], .03, (0, 0, -.115), 'velvet_purple', .004); b.part('lid', (-.34, .9, -.13)); b.prism(P, .045, (0, 0, -.15), 'wood_red', .012); b.box((.06, .5, .02), (0, 1.25, -.18), 'gold', .006); b.box((.26, .06, .02), (0, 1.35, -.18), 'gold', .006); [b.ball(.018, (x, y, -.177), 'gold') for x, y in ((-.2, .35), (.2, .35), (-.26, 1.6), (.26, 1.6))]
@model
def candle_grave(b): b.lathe([(.05, 0), (.045, .012), (.015, .02), (.015, .04), (.035, .05), (.035, .06)], mat='brass'); b.cyl(.021, .13, (0, .12, 0), 'wax', .006); b.tube([(0, .185, 0), (0, .2, 0)], .002, 'black', seg=5); [b.tube([(math.cos(a) * .021, .18, math.sin(a) * .021), (math.cos(a) * .024, .13 - .02 * k, math.sin(a) * .024)], .005, 'wax', seg=6) for k, a in enumerate((.4, 2.2, 4.1))]
@model
def flame(b): b.lathe([(.0, 0), (.012, .014), (.009, .03), (.0, .055)], mat='fire', seg=10)
@model
def gravestone(b): b.prism([(-.27, 0), (.27, 0), (.27, .5)] + [(math.cos(a) * .27, .5 + math.sin(a) * .22) for a in [i * pi / 12 for i in range(1, 12)]] + [(-.27, .5)], .1, (0, 0, 0), 'stone', .015); b.box((.66, .09, .24), (0, .045, 0), 'stone_dark', .02); b.ball(.05, (.3, .03, -.08), 'leaf_dark', (1.4, .7, 1))
@model
def bat(b): b.ball(.05, (0, 0, 0), 'charcoal', (.8, 1.15, .8)); b.ball(.036, (0, -.065, -.01), 'charcoal'); [b.lathe([(.014, 0), (0, .035)], (s * .018, -.085, -.01), 'charcoal', 8, (180, 0, s * 10)) for s in (-1, 1)]; [b.ball(.007, (s * .013, -.068, -.042), 'glow_amber') for s in (-1, 1)]; [b.prism([(0, .05), (s * .075, .045), (s * .085, -.03), (s * .05, -.015), (s * .03, -.045), (0, -.03)], .01, (s * .02, 0, 0), 'purple', .002, (0, s * 14, 0)) for s in (-1, 1)]; [b.tube([(s * .012, .05, 0), (s * .012, .085, 0)], .004, 'charcoal', seg=5) for s in (-1, 1)]
@model
def window_gothic(b): pts = [(-.6, 0), (-.6, 1.1)] + [(-.6 + 1.2 * (1 - math.cos(a)) / 2 * 1.0, 1.1 + math.sin(a) * .55) for a in [i * pi / 14 for i in range(1, 14)]] + [(.6, 1.1), (.6, 0)]; b.tube([(x, y, 0) for x, y in pts], .06, 'stone_dark', closed=True, seg=8); [b.prism([(s * .6 * math.cos(a), 1.1 + .55 * math.sin(a)) for a in [i * pi / 20 for i in range(11)]] + [(0, 1.7), (s * .64, 1.7), (s * .64, 1.1)], .07, (0, 0, .035), 'stone_dark', 0) for s in (-1, 1)]; b.tube([(0, 0, 0), (0, 1.62, 0)], .02, 'iron', seg=6); [b.tube([(-.6, y, 0), (.6, y, 0)], .016, 'iron', seg=6) for y in (.4, .8, 1.2)]; b.box((1.4, .09, .25), (0, -.05, -.05), 'stone_dark', .02)
@model
def chandelier_bone(b): b.torus(.42, .025, (0, 0, 0), 'bone'); b.torus(.2, .02, (0, .16, 0), 'bone'); [bone(b, .3, .013, (math.cos(a) * .3, .08, math.sin(a) * .3), (0, -a * 57.3, 55)) for a in [i * pi / 3 for i in range(6)]]; [(b.cyl(.022, .1, (math.cos(a) * .42, .07, math.sin(a) * .42), 'wax', .005), b.lathe([(.0, 0), (.012, .014), (.009, .03), (.0, .055)], (math.cos(a) * .42, .125, math.sin(a) * .42), 'fire', 10)) for a in [i * pi / 3 for i in range(6)]]; b.tube([(0, .16, 0), (0, .9, 0)], .01, 'iron', seg=6); [b.tube([(math.cos(a) * .2, .16, math.sin(a) * .2), (0, .5, 0)], .006, 'iron', seg=5) for a in (0, 2.1, 4.2)]
@model
def crypt_table(b): b.box((1.6, .09, .75), (0, .8, 0), 'stone', .02); [b.box((.3, .72, .55), (x, .38, 0), 'stone_dark', .03) for x in (-.5, .5)]; b.box((1.5, .08, .68), (0, .04, 0), 'stone_dark', .02)
@model
def bookv(b): b.box((.07, .3, .2), (0, .15, 0), 'leather_red', .008); b.box((.055, .28, .19), (0, .15, .008), 'paper', .002); [b.box((.073, .012, .19), (0, y, -.006), 'gold', .002) for y in (.05, .25)]
@model
def cobweb(b): [b.tube([(0, 0, 0), (math.cos(a) * .6, -math.sin(a) * .6, 0)], .0022, 'white', seg=4) for a in (0, .4, .8, 1.2, 1.57)]; [b.tube([(math.cos(a) * r, -math.sin(a) * r * (1 - .1 * (i % 2)), 0) for i, a in enumerate((0, .2, .4, .6, .8, 1, 1.2, 1.4, 1.57))], .0018, 'white', seg=4) for r in (.14, .26, .38, .5)]
@model
def bonekeys(b): [b.box((.02, .012, .11), (x, .006, 0), 'bone', .004, (0, x * 200, 0)) for x in (-.03, .03)]
