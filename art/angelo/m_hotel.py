from kit import *
@model
def bed(b): b.box((1.5, .2, 2.0), (0, .21, 0), 'wood', .03); [b.cyl(.03, .13, (x, .065, z), 'wood_dark', .006, r2=.04) for x in (-.66, .66) for z in (-.9, .9)]; b.box((1.46, .24, 1.94), (0, .4, 0), 'fabric_cream', .06, seg=4); b.box((1.54, .12, 1.45), (0, .5, -.27), 'fabric_orange', .05, seg=4); [b.box((.62, .15, .4), (x, .57, .7), 'fabric_white', .06, (10, 0, 0), 4) for x in (-.36, .36)]; b.box((1.7, .85, .1), (0, .75, 1.03), 'fabric_brown', .05, seg=4); [b.ball(.02, (x, y, .97), 'gold') for x in (-.6, -.2, .2, .6) for y in (.75, 1.0)]; b.box((.8, .03, .5), (0, .565, -.5), 'fabric_brown', .015)
@model
def tv(b): b.box((.72, .5, .4), (0, .62, 0), 'wood', .03); b.box((.46, .36, .02), (-.08, .63, -.2), 'black', .03); b.box((.42, .32, .02), (-.08, .63, -.205), 'screen', .05); [b.cyl(.03, .03, (.26, y, -.215), 'chrome', .006, (90, 0, 0)) for y in (.76, .66)]; [b.box((.09, .006, .01), (.26, .5 + i * .022, -.205), 'black', 0) for i in range(4)]; [b.tube([(x, .38, z), (x * 1.25, .0, z * 1.35)], .02, 'wood_dark', taper=.6) for x in (-.28, .28) for z in (-.14, .14)]; [b.tube([(0, .87, .05), (s * .2, 1.25, .05)], .005, 'chrome', seg=6) for s in (-1, 1)]; [b.ball(.012, (s * .2, 1.25, .05), 'chrome') for s in (-1, 1)]
@model
def wardrobe(b): b.cavity((1.1, 2.0, .55), (0, 1.0, 0), (-.5, .5, .09, 1.95), .48, 'wood', 'wood_pale', .02); b.cyl(.014, .99, (0, 1.8, 0), 'brass', 0, (0, 0, 90), 12); [(b.tube([(x, 1.815, 0), (x, 1.76, 0)], .004, 'steel', seg=5), b.box((.07, .85, .36), (x, 1.32, 0), m, .03, taper=(1, .72))) for x, m in ((-.36, 'fabric_brown'), (-.24, 'fabric_blue'), (.38, 'fabric_green'))]; [(b.part(n, (s * .51, 1.0, -.28)), b.box((.505, 1.88, .035), (s * .255, 1.02, -.29), 'wood', .012), b.cyl(.03, .36, (s * .05, 1.02, -.32), 'orange', .01)) for n, s in (('doorL', -1), ('doorR', 1))]
@model
def armchair70(b):
    # the ball chair: white shell, orange lining, and nobody has ever got out of one with dignity
    def shell(R, wall, end, mat):
        b.bowl([(math.sin(a) * R, .46 - math.cos(a) * R) for a in [pi * end * i / 14 for i in range(15)]], (0, 0, 0), mat, wall, 36)
    with b.at((0, .66, .03), (-68, 0, 0)):
        with b.at((0, -.46, 0)): shell(.47, .03, .66, 'ivory'); shell(.438, .022, .645, 'fabric_orange')
    b.ball(.3, (0, .4, -.05), 'fabric_brown', (1, .34, .95)); b.ball(.2, (0, .66, .2), 'fabric_cream', (1.15, .85, .42), (14, 0, 0)); b.cyl(.045, .16, (0, .12, .03), 'chrome'); b.lathe([(.27, 0), (.27, .015), (.1, .035), (.045, .06)], (0, 0, .03), 'chrome')
@model
def lamp_lava(b): b.lathe([(.075, 0), (.05, .1), (.06, .11)], mat='chrome'); b.lathe([(.058, .11), (.07, .2), (.045, .38)], mat='glass_red'); b.lathe([(.045, .38), (.02, .45), (0, .455)], mat='chrome'); [b.ball(r, (x, y, 0), 'glow_amber') for r, x, y in ((.034, 0, .155), (.022, .01, .23), (.026, -.008, .29), (.012, .006, .335))]
@model
def lamp_arc(b): b.cyl(.17, .05, (0, .025, 0), 'chrome', .015); b.tube([(0, .05, 0), (0, 1.3, 0), (-.08, 1.75, 0), (-.35, 1.98, 0), (-.7, 1.95, 0), (-.85, 1.8, 0)], .016, 'chrome'); b.lathe([(.2, -.03), (.2, .06), (.1, .16), (.02, .19)], (-.85, 1.62, 0), 'orange'); b.ball(.08, (-.85, 1.62, 0), 'glow_warm')
@model
def pot_plant(b): b.lathe([(.12, 0), (.16, .02), (.19, .26), (.21, .28), (.21, .32), (.18, .32), (.175, .27), (0, .27)], mat='terracotta'); b.cyl(.176, .02, (0, .265, 0), 'soil', .005)
@model
def sprout(b): b.tube([(0, 0, 0), (.01, .08, 0), (0, .14, 0)], .008, 'leaf', seg=7); [b.ball(.035, (s * .04, .15, 0), 'leaf', (1.2, .35, .7), (0, 0, s * 25)) for s in (-1, 1)]
@model
def sapling(b): b.tube([(0, 0, 0), (.02, .3, 0), (-.01, .6, 0)], .016, 'wood_dark', seg=8); [b.ball(.09, p, 'leaf', (1.2, .8, 1)) for p in ((.0, .66, 0), (.1, .5, .02), (-.1, .45, -.03), (.03, .56, -.1))]
@model
def tree_room(b): b.tube([(0, 0, 0), (.03, .5, 0), (-.04, 1.0, .02), (.02, 1.45, 0)], .055, 'wood_dark', seg=10, taper=.6); [b.tube([(0, y, 0), (x * .6, y + .14, z * .6), (x, y + .3, z)], .022, 'wood_dark', seg=7) for x, y, z in ((.34, .9, .06), (-.36, 1.0, -.05), (.1, 1.1, .3), (-.06, 1.15, -.3))]; [b.ball(r, p, 'leaf', (1.1, .85, 1.05)) for r, p in ((.3, (0, 1.78, 0)), (.22, (.36, 1.42, .06)), (.23, (-.38, 1.5, -.05)), (.2, (.12, 1.58, .3)), (.2, (-.1, 1.6, -.3)))]; [b.ball(.04, p, 'red') for p in ((.42, 1.24, -.05), (-.3, 1.28, -.16), (.1, 1.45, -.36), (.0, 1.62, -.3))]
@model
def twig_dead(b): b.tube([(0, 0, 0), (.02, .1, 0), (.07, .16, 0)], .007, 'brown', seg=6); b.ball(.02, (.08, .15, 0), 'brown', (1.4, .3, 1))
@model
def watering_can(b): b.cyl(.09, .15, (0, .075, 0), 'enamel_teal', .008); b.tube([(.08, .05, 0), (.16, .12, 0), (.22, .2, 0)], .015, 'enamel_teal'); b.lathe([(.015, 0), (.035, .03), (0, .034)], (.215, .19, 0), 'brass', 14, (0, 0, -50)); b.tube([(-.07, .14, 0), (-.04, .24, 0), (.05, .22, 0), (.08, .14, 0)], .01, 'enamel_teal')
@model
def seedpkt(b): b.box((.1, .14, .01), (0, .07, 0), 'paper', .002); b.box((.08, .05, .003), (0, .1, -.006), 'leaf', 0); b.ball(.016, (0, .05, -.006), 'brown', (1, 1.3, .5))
@model
def juice(b): b.lathe([(.04, 0), (.045, .02), (.045, .13), (.02, .18), (.018, .22)], mat='glass_purple', seg=20); b.lathe([(.001, .005), (.04, .01), (.04, .13), (.001, .14)], mat='purple', seg=18); b.cyl(.021, .02, (0, .23, 0), 'white'); b.box((.06, .055, .004), (0, .085, -.044), 'ivory', .001)
@model
def vintage(b): b.lathe([(.038, 0), (.042, .02), (.042, .17), (.016, .24), (.015, .31)], mat='green_dark', seg=20); b.cyl(.018, .05, (0, .3, 0), 'velvet', .004); b.box((.06, .07, .004), (0, .1, -.041), 'paper_old', .001); b.ball(.012, (.01, .33, .0), 'grey')
@model
def minibar(b): b.cavity((.55, .8, .5), (0, .42, 0), (-.235, .235, .09, .75), .42, 'wood', 'enamel_white', .015); b.box((.464, .01, .38), (0, .285, -.03), 'glass', .002); b.box((.47, .04, .42), (0, .02, .02), 'black', .004); b.part('door', (-.26, .42, -.25)); b.box((.52, .76, .04), (0, .42, -.27), 'wood', .012); b.cyl(.012, .2, (.2, .45, -.3), 'chrome', .004); b.box((.2, .06, .01), (0, .68, -.295), 'chrome', .004)
@model
def bell_desk(b): b.cyl(.07, .015, (0, .008, 0), 'wood_dark', .004); b.lathe([(.062, .016), (.055, .04), (.03, .06), (.008, .065)], mat='brass'); b.cyl(.008, .015, (0, .07, 0), 'chrome', .003)
@model
def hatch_desk(b): b.box((1.3, 1.0, .5), (0, .5, 0), 'wood', .02); b.box((1.4, .05, .6), (0, 1.02, -.02), 'orange', .015); [b.box((.36, .7, .02), (x, .5, -.255), 'wood_dark', .015) for x in (-.42, 0, .42)]
@model
def cuckoo(b): b.box((.34, .3, .16), (0, 0, 0), 'wood_dark', .01); b.prism([(-.24, 0), (.24, 0), (0, .2)], .2, (0, .15, 0), 'wood_red', .008); b.cyl(.12, .02, (0, -.02, -.085), 'ivory', .004, (90, 0, 0)); b.box((.09, .08, .012), (0, .21, -.1), 'wood', .004); [b.tube([(x, -.15, 0), (x, -.215 - x * .3, 0)], .003, 'brass', seg=5) for x in (-.13, .13)]; [b.lathe([(0, 0), (.022, .02), (.022, .08), (0, .1)], (x, -.315 - x * .3, 0), 'brass', 14) for x in (-.13, .13)]
@model
def egg(b): b.lathe([(math.sin(a) * .037 * (1 + .13 * math.cos(a)), .0485 - math.cos(a) * .0485) for a in [pi * i / 14 for i in range(15)]], mat='ivory')
@model
def apple(b): b.lathe([(.0, .008), (.03, 0), (.05, .035), (.045, .075), (.018, .085), (0, .072)], mat='red'); b.tube([(0, .075, 0), (.006, .1, 0)], .003, 'brown', seg=5); b.ball(.015, (.02, .1, 0), 'leaf', (1.4, .4, .7))
@model
def orangefruit(b): b.ball(.045, (0, .045, 0), 'orange'); b.ball(.006, (0, .089, 0), 'leaf_dark')
@model
def lampsmall(b): b.lathe([(.04, 0), (.03, .015), (.01, .03), (.01, .1)], mat='brass'); b.lathe([(.06, .09), (.035, .17)], mat='glow_warm')
