from kit import *
@model
def bench(b): b.box((1.1, .16, .5), (0, .38, 0), 'velvet', .05, seg=4); b.box((1.14, .3, .46), (0, .15, .03), 'wood_red', .012); b.box((1.1, .75, .13), (0, .82, .24), 'velvet', .05, (-6, 0, 0), seg=4); b.box((1.16, .05, .16), (0, 1.22, .28), 'wood_red', .015); [b.box((.06, .36, .44), (x, .56, .02), 'wood_red', .02) for x in (-.56, .56)]; [b.ball(.012, (x, y, .17 + (y - .8) * .1), 'gold') for x in (-.35, -.12, .12, .35) for y in (.72, .98)]
@model
def dining(b): b.box((.9, .04, .62), (0, .74, 0), 'fabric_white', .008); b.box((.92, .2, .64), (0, .66, 0), 'fabric_white', .01, taper=.98); b.cyl(.04, .66, (0, .33, 0), 'brass'); b.cyl(.2, .03, (0, .015, 0), 'brass', .008)
@model
def lamp_table(b): b.lathe([(.055, 0), (.045, .015), (.012, .03), (.012, .2)], mat='brass'); b.lathe([(.09, .17), (.05, .29)], mat='glow_warm'); b.torus(.09, .005, (0, .17, 0), 'velvet'); b.torus(.05, .004, (0, .29, 0), 'velvet')
@model
def lamp_wall(b): b.lathe([(.05, -.02), (.04, .0), (.015, .02)], mat='brass', rot=(90, 0, 0)); b.tube([(0, 0, 0), (0, -.03, -.08), (0, .02, -.11)], .009, 'brass'); b.lathe([(.025, .02), (.06, .06), (.055, .12), (.035, .14)], (0, 0, -.11), 'glow_warm')
def case(b, w, h, d, m, strap, k=1): b.box((w, h, d), (0, h / 2, 0), m, .02, seg=3); [b.box((.025, h + .008, d + .008), (x, h / 2, 0), strap, .006) for x in (-w * .3, w * .3)]; b.tube([(-.05, h, 0), (-.04, h + .035, 0), (.04, h + .035, 0), (.05, h, 0)], .008, strap); [b.box((.025, .03, .01), (x, h * .7, -d / 2 - .004), 'brass', .003) for x in (-w * .3, w * .3)]
@model
def case0(b): case(b, .3, .2, .14, 'leather', 'tan')
@model
def case1(b): case(b, .32, .25, .15, 'leather_green', 'leather')
@model
def case2(b): b.cyl(.13, .16, (0, .13, 0), 'fabric_red', .015, (90, 0, 0)); b.torus(.13, .008, (0, .13, -.06), 'gold', (90, 0, 0)); b.torus(.03, .006, (0, .27, 0), 'brass', (90, 0, 0))
@model
def case3(b): case(b, .26, .3, .14, 'leather_blue', 'steel')
@model
def case4(b): b.box((.33, .2, .16), (0, .1, 0), 'wood', .008); [b.box((.335, .03, .165), (0, y, 0), 'iron', .004) for y in (.04, .16)]; b.box((.05, .06, .02), (0, .11, -.085), 'brass', .005)
@model
def case5(b): b.lathe([(.1, 0), (.14, .05), (.13, .17), (.05, .22)], mat='leather_red', k=(1.1, 1, .6)); b.box((.2, .02, .03), (0, .215, 0), 'brass', .006); b.tube([(-.06, .22, 0), (-.05, .29, 0), (.05, .29, 0), (.06, .22, 0)], .008, 'leather')
@model
def hat_conductor(b): b.cyl(.09, .07, (0, .05, 0), 'navy', .012, r2=.1); b.cyl(.094, .02, (0, .025, 0), 'gold', .003); b.prism([(-.09, 0), (.09, 0), (.06, -.05), (-.06, -.05)], .008, (0, .012, -.07), 'black', .003, (75, 0, 0)); b.ball(.014, (0, .055, -.098), 'gold')
@model
def dummy(b):
    # a passing thought: a cloud in a coat
    for x, y, r in ((0, .0, .13), (-.1, -.02, .09), (.1, -.02, .09), (0, .09, .1), (-.06, .06, .09), (.07, .06, .08)): b.ball(r, (x, .92 + y, 0), 'white', (1, 1, .85))
    b.lathe([(.2, .42), (.21, .55), (.17, .74), (.07, .84)], mat='fabric_brown', k=(1, 1, .7)); b.ball(.014, (0, .66, -.135), 'brass'); b.ball(.014, (0, .56, -.145), 'brass'); [b.ball(.018, (x, .95, -.112), 'black', (1, 1.3, .6)) for x in (-.04, .04)]; b.box((.05, .008, .01), (0, .89, -.115), 'black', .003); [b.tube([(sx * .16, .74, 0), (sx * .24, .58, -.05), (sx * .16, .5, -.18)], .045, 'fabric_brown') for sx in (-1, 1)]
@model
def lug_umbrella(b): b.lathe([(.004, 0), (.03, .1), (.04, .38), (.01, .46)], mat='fabric_blue', seg=10); b.tube([(0, .46, 0), (0, .54, 0), (.02, .57, 0), (.045, .55, 0), (.045, .53, 0)], .008, 'wood')
@model
def lug_birdcage(b): b.cyl(.11, .015, (0, .01, 0), 'gold'); [b.tube([(math.cos(a) * .1, .01, math.sin(a) * .1), (math.cos(a) * .1, .2, math.sin(a) * .1), (math.cos(a) * .06, .28, math.sin(a) * .06), (0, .3, 0)], .003, 'gold', seg=5) for a in [i * pi / 7 for i in range(14)]]; b.torus(.02, .004, (0, .32, 0), 'gold', (90, 0, 0)); b.ball(.03, (0, .12, 0), 'yellow', (.8, 1, 1.2)); b.ball(.02, (0, .16, -.02), 'yellow'); b.lathe([(.006, 0), (0, .014)], (0, .158, -.038), 'orange', 8, (-90, 0, 0))
@model
def lug_trombone(b): b.lathe([(.1, .0), (.05, .06), (.015, .16), (.012, .3)], (0, .02, 0), 'brass', 24); b.tube([(0, .3, 0), (0, .42, 0), (.03, .46, 0), (.06, .42, 0), (.06, .08, 0), (.09, .05, 0), (.12, .08, 0), (.12, .4, 0)], .009, 'brass')
@model
def lug_cheese(b): b.prism([(.0, 0), (.24, .07), (.24, -.07)], .13, (-.1, .065, 0), 'cheese', .008, (90, 0, 0)); [b.ball(r, p, 'mustard', (1, 1, .4)) for r, p in ((.02, (.02, .08, -.03)), (.014, (.07, .04, -.048)), (.016, (.1, .1, -.055)))]
@model
def loco(b): b.cyl(.013, .05, (.004, .024, 0), 'enamel_red', .002, (0, 0, 90), 16); b.box((.024, .034, .028), (-.022, .027, 0), 'enamel_red', .003); b.box((.03, .004, .033), (-.022, .046, 0), 'black', .001); b.box((.075, .006, .024), (0, .01, 0), 'black', .001); b.cyl(.004, .016, (.02, .042, 0), 'brass', .001); [b.cyl(.008, .003, (x, .008, z), 'gold', .001, (90, 0, 0), 12) for x in (-.024, 0, .024) for z in (-.013, .013)]
@model
def rail_table(b): b.box((1.5, .06, .9), (0, .8, 0), 'wood_dark', .012); b.box((1.42, .02, .82), (0, .832, 0), 'carpet_green', .004); b.legs(1.4, .8, .78, .04, 'wood_dark')
@model
def lever_rail(b): b.box((.16, .03, .3), (0, .015, 0), 'iron', .006); b.part('arm', (0, .03, 0)); b.box((.025, .6, .04), (0, .33, 0), 'steel', .006); b.cyl(.02, .12, (0, .68, 0), 'enamel_red', .008)
@model
def telegraph(b): b.box((.2, .025, .12), (0, .0125, 0), 'wood_red', .005); b.box((.13, .012, .018), (0, .055, 0), 'brass', .004); b.cyl(.015, .04, (.02, .035, 0), 'brass'); b.cyl(.022, .012, (-.06, .07, 0), 'black', .004); b.cyl(.03, .05, (.075, .05, 0), 'copper', .004)
@model
def register(b): b.box((.42, .14, .4), (0, .07, 0), 'brass', .02); b.prism([(-.18, 0), (.18, 0), (.1, .22), (-.02, .26), (-.18, .1)], .38, (0, .14, 0), 'brass', .012, (0, -90, 0)); b.box((.34, .12, .06), (0, .42, .08), 'wood_red', .012); b.part('drawer', (0, .07, -.2)); b.box((.37, .1, .02), (0, .07, -.205), 'wood_red', .006); b.ball(.014, (0, .07, -.225), 'gold'); b.box((.34, .04, .3), (0, .05, -.05), 'wood', .004)
@model
def locker(b): b.box((.46, 1.5, .4), (0, .75, 0), 'wood_dark', .012); b.box((.4, 1.4, .02), (0, .76, -.196), 'black', 0); b.part('door', (-.21, .75, -.2)); b.box((.43, 1.43, .03), (0, .76, -.215), 'wood_red', .01); b.box((.33, .5, .012), (0, 1.12, -.232), 'wood_dark', .01); b.box((.33, .5, .012), (0, .42, -.232), 'wood_dark', .01)
@model
def billboard(b): [b.box((.1, 2.6, .1), (x, 1.3, .06), 'wood_dark', .01) for x in (-.8, .8)]; b.box((2.3, 1.45, .08), (0, 2.4, 0), 'ivory', .02); b.box((2.42, .1, .12), (0, 3.15, 0), 'wood_red', .02); b.box((2.42, .1, .12), (0, 1.66, 0), 'wood_red', .02)
@model
def tree_q(b): b.tube([(0, 0, 0), (0, 1.3, 0), (0, 1.7, 0), (.45, 2.1, 0), (.62, 2.7, 0), (.2, 3.25, 0), (-.4, 3.1, 0), (-.6, 2.6, 0)], .2, 'leaf', seg=12); b.ball(.26, (0, .25, 0), 'leaf_dark')
@model
def sheep(b): b.ball(.4, (0, .6, 0), 'white', (1.3, .95, 1), seg=16); [b.cyl(.05, .4, (x, .2, z), 'charcoal') for x in (-.3, .3) for z in (-.15, .15)]; b.ball(.18, (-.55, .75, 0), 'charcoal', (1.1, 1, .8)); [b.ball(.04, (-.62, .82, z), 'white') for z in (-.1, .1)]
@model
def hill(b): b.ball(6, (0, -4.2, 0), 'leaf', (1.6, 1, 1), seg=32)
@model
def pole(b): b.cyl(.09, 6, (0, 3, 0), 'wood_dark', .01, seg=10); [b.box((1.4, .1, .1), (0, y, 0), 'wood_dark', .01) for y in (5.6, 5.1)]
@model
def lightbulb_big(b): b.ball(.7, (0, 2.4, 0), 'glow_amber', (1, 1.1, 1)); b.cyl(.35, .5, (0, 1.6, 0), 'steel', .05); b.cyl(.06, 1.4, (0, .7, 0), 'steel_dark')
@model
def punch(b): b.box((.1, .02, .03), (0, .015, 0), 'chrome', .006, (0, 0, 8)); b.box((.1, .02, .03), (0, -.015, 0), 'chrome', .006, (0, 0, -8)); b.cyl(.014, .034, (.045, 0, 0), 'steel_dark', .003, (90, 0, 0)); b.cyl(.012, .05, (-.045, 0, 0), 'chrome', .003)
