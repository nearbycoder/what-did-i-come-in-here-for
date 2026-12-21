from kit import *

# ---------------------------------------------------------------- cast
@model
def handel(b):
    # rose plate against the door, neck, then a round and rather pleased face
    b.cyl(.052, .012, (0, 0, .062), 'brass', .004, (90, 0, 0), 32); b.torus(.043, .004, (0, 0, .056), 'gold', (90, 0, 0)); b.cyl(.016, .05, (0, 0, .035), 'brass', .003, (90, 0, 0)); b.torus(.018, .005, (0, 0, .02), 'gold', (90, 0, 0))
    b.ball(.05, (0, 0, -.012), 'brass', (1, 1, .82), seg=36); b.torus(.0475, .0035, (0, 0, -.002), 'gold', (90, 0, 0), 36)
    for a in range(0, 360, 90): b.cyl(.0035, .004, (.041 * math.cos(rad(a + 45)), .041 * math.sin(rad(a + 45)), .055), 'steel_dark', .001, (90, 0, 0), 10)
    b.face(-.043, .010, k=.36, gap=.05, r=.034, brow='copper'); b.ball(.0075, (0, -.004, -.053), 'gold', (1, .9, .9))
    b.tube([(-.017, -.0085, -.050), (-.009, -.0115, -.0535), (0, -.0095, -.0545), (.009, -.0115, -.0535), (.017, -.0085, -.050)], .0032, 'copper', seg=8)
@model
def placed(b):
    # nobody is actually in the cardigan
    b.lathe([(.05, -.14), (.115, -.13), (.125, -.06), (.105, -.01), (.06, .02), (.045, .03)], (0, 0, .02), 'fabric_lilac', 32, k=(1, 1, .7)); b.torus(.047, .009, (0, .028, .02), 'lilac', k3(1)); 
    for y in (-.03, -.065, -.1): b.ball(.007, (0, y, -.062 - (.0 if y > -.05 else .006)), 'ivory', (1, 1, .5))
    b.tube([(-.05, .02, -.02), (-.04, -.02, -.052), (0, -.045, -.066), (.04, -.02, -.052), (.05, .02, -.02)], .003, 'ivory', seg=8); b.ball(.008, (0, -.047, -.068), 'pink')
    for sx in (-1, 1):
        c = [(sx * .036 + math.cos(t) * .026 * (1 + (.35 if math.cos(t) * sx > .5 and math.sin(t) > 0 else 0)), .088 + math.sin(t) * .02 + (.009 if math.cos(t) * sx > .5 and math.sin(t) > 0 else 0), -.05) for t in [i * 2 * pi / 20 for i in range(20)]]; b.tube(c, .0042, 'magenta', closed=True, seg=8); b.tube([(sx * .066, .1, -.05), (sx * .07, .1, .03)], .003, 'magenta', seg=6); b.ball(.003, (sx * .062, .106, -.055), 'gold')
    b.tube([(-.012, .09, -.05), (0, .095, -.052), (.012, .09, -.05)], .0035, 'magenta', seg=8)
    b.ball(.045, (0, .165, .03), 'grey_light', (1.1, .8, 1)); b.torus(.03, .012, (0, .185, .03), 'grey_light'); b.ball(.02, (0, .198, .03), 'grey_light')
    b.tube([(-.05, .18, .01), (.05, .2, .04)], .0025, 'yellow', seg=6)
    for s, sx in (('L', -1), ('R', 1)): b.part('eye' + s, (sx * .036, .09, -.045)); b.ball(.013, (sx * .036, .09, -.045), 'glow_white', (1, 1.1, .4)); b.ball(.007, (sx * .034, .089, -.0505), 'purple', (1, 1.1, .4))
    b.part('mouth', (0, .045, -.05)); b.ball(.011, (0, .045, -.05), 'red', (1.4, .45, .4))
def k3(x): return (0, 0, 0)
@model
def skull(b):
    b.ball(.075, (0, .03, .01), 'bone', (1, .95, 1.1), seg=30); b.box((.082, .05, .07), (0, -.04, -.02), 'bone', .02); b.box((.066, .03, .05), (0, -.082, -.018), 'bone', .012)
    for sx in (-1, 1): b.ball(.024, (sx * .03, .018, -.063), 'black', (1, 1.05, .5)); b.ball(.014, (sx * .062, -.012, -.04), 'bone', (1, .8, 1))
    b.prism([(-.008, -.022), (.008, -.022), (0, -.003)], .03, (0, -.002, -.062), 'black', 0)
    for i in range(5): b.box((.0095, .016, .01), ((i - 2) * .0118, -.052, -.056), 'ivory', .003)
    b.part('mouth', (0, -.068, -.05)); 
    for i in range(5): b.box((.0095, .012, .01), ((i - 2) * .0118, -.069, -.054), 'ivory', .003)
    for s, sx in (('L', -1), ('R', 1)): b.part('eye' + s, (sx * .03, .018, -.07)); b.ball(.0075, (sx * .03, .018, -.073), 'glow_amber')
@model
def goldfish(b):
    b.ball(.05, (0, 0, 0), 'orange', (.62, .8, 1.15)); b.prism([(0, 0), (.05, .04), (.042, 0), (.05, -.04)], .006, (0, 0, .055), 'fabric_orange', .002, (0, -90, 0)); b.prism([(-.02, 0), (.025, 0), (.03, .03)], .005, (0, .036, .005), 'fabric_orange', .002, (0, -90, 0))
    b.ball(.03, (0, -.012, -.018), 'ivory', (.85, .7, 1.2))
    for sx in (-1, 1): b.prism([(0, 0), (.022, -.012), (.018, .01)], .004, (sx * .028, -.012, 0), 'fabric_orange', .001, (0, 0 if sx > 0 else 180, 0)); b.ball(.0125, (sx * .025, .012, -.034), 'white'); b.ball(.007, (sx * .031, .013, -.041), 'black')
@model
def goldfish_face(b):
    b.ball(.08, (0, 0, .02), 'orange', (1, .92, 1), seg=30); b.ball(.055, (0, -.03, -.02), 'ivory', (1.1, .7, 1)); b.prism([(-.03, 0), (.03, 0), (.0, .05)], .012, (0, .066, .02), 'fabric_orange', .003)
    for sx in (-1, 1): b.prism([(0, .02), (.05, .04), (.055, -.03), (0, -.015)], .01, (sx * .07, -.01, .02), 'fabric_orange', .003, (0, 0 if sx > 0 else 180, 0))
    b.face(-.052, .02, k=1, gap=.052, r=.026); b.part('body'); b.cyl(.05, .02, (0, .078, .01), 'white', .006, r2=.056); b.cyl(.056, .012, (0, .066, .01), 'navy', .003); b.prism([(-.05, 0), (.05, 0), (.036, -.016), (-.036, -.016)], .02, (0, .066, -.05), 'black', .004, (70, 0, 0)); b.ball(.009, (0, .083, -.047), 'gold')
@model
def penguin_face(b):
    b.ball(.085, (0, 0, .02), 'charcoal', (1, 1.05, .95), seg=30); b.ball(.066, (0, -.012, -.022), 'white', (1.05, .95, .8)); b.face(-.069, .016, k=.8, gap=.035, r=.02, mouth='orange'); b.part('mouth', (0, -.017, -.08)); b.lathe([(.017, 0), (.012, .018), (0, .036)], (0, -.017, -.072), 'orange', 14, (-90, 0, 0), (1.3, 1, .7)); b.part('body')
    for sx in (-1, 1): b.torus(.022, .003, (sx * .029, .016, -.083), 'gold', (90, 0, 0)); b.ball(.01, (sx * .055, -.022, -.05), 'pink', (1, .7, .5))
    b.cyl(.035, .03, (0, .1, .02), 'white', .008); b.torus(.036, .008, (0, .088, .02), 'red')
@model
def phone_face(b):
    b.box((.17, .13, .06), (0, -.01, .02), 'green_dark', .025); b.torus(.045, .008, (0, -.01, -.012), 'ivory', (90, 0, 0)); b.box((.19, .04, .05), (0, .075, .02), 'green_dark', .018); 
    for sx in (-1, 1): b.box((.05, .055, .055), (sx * .075, .058, .018), 'green_dark', .018)
    b.face(-.014, .012, k=.8, gap=.035, r=.02)
@model
def jack_face(b):
    b.ball(.07, (0, 0, 0), 'ivory', seg=28); b.ball(.016, (0, -.004, -.07), 'red'); b.face(-.058, .02, k=.9, gap=.035, r=.02, mouth='red'); b.part('body')
    for sx in (-1, 1): b.ball(.016, (sx * .042, -.018, -.05), 'pink', (1, .8, .5)); b.tube([(sx * .02, .05, 0), (sx * .06, .11, 0), (sx * .1, .08, 0)], .03, 'red' if sx < 0 else 'blue', taper=.25); b.ball(.013, (sx * .102, .078, 0), 'gold')
    b.torus(.05, .014, (0, -.066, 0), 'yellow')
@model
def tannoy_face(b):
    b.box((.17, .15, .05), (0, 0, .03), 'wood_red', .02); b.cyl(.058, .012, (0, 0, .004), 'black', .003, (90, 0, 0)); b.torus(.058, .008, (0, 0, .002), 'brass', (90, 0, 0)); b.face(-.004, .014, k=.8, gap=.03, r=.02, eye='glow_amber')
@model
def nana_face(b):
    b.ball(.075, (0, 0, 0), 'skin', (.95, 1.05, .95), seg=30); b.ball(.078, (0, .025, .018), 'grey_light', (1.05, .95, .95)); b.ball(.04, (0, .1, .02), 'grey_light', (1.1, .85, 1)); b.ball(.012, (0, -.004, -.074), 'skin')
    for sx in (-1, 1): b.torus(.024, .0032, (sx * .03, .012, -.072), 'magenta', (90, 0, 0)); b.ball(.015, (sx * .043, -.024, -.055), 'pink', (1, .75, .5)); b.ball(.009, (sx * .07, -.02, 0), 'ivory')
    b.tube([(-.007, .014, -.076), (.007, .014, -.076)], .003, 'magenta'); b.face(-.064, .012, k=.7, gap=.043, r=.02, mouth='red_dark'); b.part('body'); b.torus(.05, .02, (0, -.09, .005), 'fabric_lilac')
@model
def sock(b):
    b.box((.055, .1, .028), (0, .062, .03), 'fabric_red', .012, (-70, 0, 0)); b.box((.055, .045, .085), (0, .024, -.03), 'fabric_red', .013); b.ball(.028, (0, .022, -.072), 'white', (1, .8, .9)); b.box((.06, .02, .034), (0, .083, .075), 'white', .009, (-70, 0, 0)); b.box((.057, .012, .031), (0, .072, .05), 'white', .005, (-70, 0, 0))

# ---------------------------------------------------------------- mementos
@model
def mem_magnet(b): b.prism([(0, .05), (.055, 0), (.036, 0), (.036, -.048), (-.036, -.048), (-.036, 0), (-.055, 0)], .016, mat='enamel_red', bevel=.005); b.box((.018, .034, .02), (0, -.031, -.002), 'wood_dark', .003); b.box((.02, .02, .02), (-.02, .0, -.001), 'yellow', .002); b.box((.02, .02, .02), (.02, .0, -.001), 'yellow', .002); b.cyl(.02, .006, (0, 0, .011), 'black', .001, (90, 0, 0))
@model
def mem_ticket(b): b.prism([(-.05, .028), (.05, .028), (.05, .01), (.044, 0), (.05, -.01), (.05, -.028), (-.05, -.028), (-.05, -.01), (-.044, 0), (-.05, .01)], .003, mat='pink', bevel=0); b.text('62', .034, (0, -.001, -.003), 'red_dark', .001, font='CourierPrime-Bold.ttf')
@model
def mem_whistle(b): b.cyl(.024, .026, (0, 0, 0), 'brass', .005, (0, 0, 90)); b.box((.024, .018, .055), (0, .015, -.032), 'brass', .004); b.box((.016, .003, .012), (0, .0248, -.022), 'black', 0); b.torus(.011, .003, (0, 0, .034), 'gold', (0, 0, 90)); b.tube([(0, 0, .044), (.02, -.03, .06), (0, -.05, .05), (-.03, -.03, .04), (-.01, 0, .046)], .0025, 'red')
@model
def mem_marble(b): b.ball(.032, mat='glass_blue', seg=30); b.prism([(math.cos(t) * (.018 + .006 * math.sin(3 * t)), math.sin(t) * .02) for t in [i * pi / 12 for i in range(24)]], .004, mat='orange', bevel=.001, rot=(20, 35, 10)); b.prism([(math.cos(t) * .014, math.sin(t) * .02) for t in [i * pi / 10 for i in range(20)]], .004, mat='yellow', bevel=.001, rot=(-30, 100, 40))
@model
def mem_photo(b): b.box((.09, .11, .003), mat='ivory', bevel=.001); b.box((.074, .076, .002), (0, .009, -.0016), 'tan', 0); b.ball(.013, (-.013, .022, -.003), 'skin', (1, 1, .2)); b.ball(.013, (.013, .02, -.003), 'skin', (1, 1, .2)); b.prism([(-.026, -.027), (0, -.027), (-.004, .009), (-.02, .009)], .002, (0, 0, -.0032), 'charcoal', 0); b.prism([(0, -.027), (.032, -.027), (.019, .008), (.007, .008)], .002, (0, 0, -.0032), 'white', 0)
@model
def mem_key(b):
    b.cyl(.006, .075, (0, -.012, 0), 'steel', .002); b.box((.022, .009, .006), (.011, -.043, 0), 'steel', .002); b.box((.017, .009, .006), (.009, -.028, 0), 'steel', .002); b.ball(.019, (0, .045, 0), 'bone', (1, 1, .8)); b.box((.02, .012, .018), (0, .028, 0), 'bone', .004)
    for sx in (-1, 1): b.ball(.0055, (sx * .0075, .045, -.0135), 'black', (1, 1, .5))
@model
def mem_goldfish(b):
    b.bowl([(.02, -.05), (.045, -.04), (.055, -.01), (.045, .025), (.034, .035), (.038, .04)], mat='glass', wall=.003); b.cyl(.05, .001, (0, .012, 0), 'water', 0); b.ball(.04, (0, -.03, 0), 'terracotta', (1, .25, 1))
    b.ball(.014, (0, -.008, 0), 'orange', (1.4, .85, .7)); b.prism([(0, 0), (.016, .012), (.012, 0), (.016, -.012)], .003, (.018, -.008, 0), 'orange', .001); b.ball(.0035, (-.013, -.004, -.007), 'black')
@model
def mem_cone(b): b.lathe([(0, -.06), (.026, .01), (.03, .012), (.03, .018)], mat='food_brown', seg=20); b.ball(.03, (0, .032, 0), 'pink'); b.ball(.024, (.002, .064, 0), 'cream'); b.ball(.008, (.003, .09, 0), 'red')
@model
def mem_roomkey(b): b.prism([(-.022, .05), (.022, .05), (.028, .03), (.028, -.045), (-.028, -.045), (-.028, .03)], .009, mat='orange', bevel=.003); b.text('909', .028, (0, -.012, -.006), 'ivory', .001, font='Caprasimo-Regular.ttf'); b.torus(.013, .002, (0, .056, 0), 'steel', (90, 0, 0)); b.box((.009, .045, .003), (.02, .082, 0), 'brass', .001, (0, 0, -30)); b.cyl(.013, .004, (.008, .062, 0), 'brass', .001, (90, 0, 0))

# ---------------------------------------------------------------- items everybody needs
def key(b, m, bow='ring'):
    b.cyl(.006, .08, (0, -.015, 0), m, .002)
    if bow == 'ring': b.torus(.02, .006, (0, .043, 0), m, (90, 0, 0))
    else: b.box((.036, .032, .006), (0, .038, 0), bow, .006); b.box((.02, .012, .008), (0, .038, 0), m, .003)
    b.box((.018, .008, .005), (.011, -.05, 0), m, .001); b.box((.013, .008, .005), (.009, -.036, 0), m, .001)
@model
def key_brass(b): key(b, 'brass')
@model
def key_steel(b): key(b, 'steel')
@model
def key_red(b): key(b, 'steel', 'red')
@model
def key_iron(b): key(b, 'iron')
@model
def key_ice(b): key(b, 'glass_blue')
@model
def screwdriver(b): b.lathe([(.012, -.06), (.016, -.05), (.013, -.015), (.015, 0), (.006, .004)], mat='enamel_red', seg=12); b.cyl(.0035, .08, (0, .042, 0), 'steel', .001, seg=10); b.box((.009, .012, .003), (0, .085, 0), 'steel', .001)
@model
def spindle(b): b.box((.011, .1, .011), mat='steel', bevel=.001, rot=(0, 45, 0)); b.cyl(.011, .008, (0, .025, 0), 'brass', .002)
@model
def note(b): b.box((.08, .1, .003), mat='paper', bevel=0); [b.box((.056 if i % 3 else .04, .004, .001), (0 if i % 3 else -.008, .032 - i * .013, -.002), 'grey', 0) for i in range(6)]
@model
def token(b): b.cyl(.026, .006, (0, 0, 0), 'brass', .002, (90, 0, 0)); b.torus(.021, .002, (0, 0, -.003), 'gold', (90, 0, 0)); b.text('?', .032, (0, 0, -.004), 'gold', .001, font='Caprasimo-Regular.ttf')
@model
def folder(b): b.box((.11, .085, .004), (0, 0, .003), 'card', .001); b.box((.04, .014, .004), (-.03, .046, .003), 'card', .002); b.box((.1, .07, .003), (.002, .004, 0), 'paper', 0); b.box((.11, .078, .004), (0, -.004, -.004), 'card', .001); b.box((.05, .014, .001), (0, .004, -.0068), 'white', 0)
@model
def capsule(b): b.cyl(.024, .08, mat='glass', bevel=.004); b.cyl(.026, .016, (0, .044, 0), 'red', .004); b.cyl(.026, .016, (0, -.044, 0), 'red', .004); b.cyl(.012, .065, mat='paper', bevel=.001)
@model
def crank(b): b.cyl(.009, .07, (0, -.02, 0), 'steel'); b.box((.02, .02, .07), (0, .018, -.028), 'steel_dark', .004); b.cyl(.011, .045, (0, .045, -.058), 'wood_red', .004)

# ---------------------------------------------------------------- doors: 'leaf' swings, 'knobAt' marks where Handel goes
def door(b, leafmat, framemat, panels='two', knob=(.34, 1.0), extra=None):
    w, h = .84, 2.02
    b.box((.1, h + .1, .1), (-w / 2 - .05, (h + .1) / 2, -.03), framemat, .012); b.box((.1, h + .1, .1), (w / 2 + .05, (h + .1) / 2, -.03), framemat, .012); b.box((w + .24, .12, .12), (0, h + .06, -.035), framemat, .014); b.box((w + .1, .02, .1), (0, .01, -.03), 'steel_dark', .004)
    b.part('leaf', (-w / 2, 0, -.04)); b.box((w - .01, h - .02, .045), (0, h / 2 + .005, -.045), leafmat, .006)
    if panels == 'two':
        for y, hh in ((1.45, .85), (.52, .62)): b.box((w - .24, hh, .012), (0, y, -.069), leafmat, .01); b.box((w - .32, hh - .08, .014), (0, y, -.075), leafmat, .012)
    if panels == 'planks':
        for i in range(5): b.box((.155, h - .04, .012), ((i - 2) * .163, h / 2, -.07), leafmat, .006)
        for y in (.35, 1.65): b.box((w - .08, .09, .014), (0, y, -.08), 'iron', .004)
    if extra: extra(b, w, h)
    b.cyl(.03, .008, (knob[0], knob[1], -.072), 'steel_dark', .002, (90, 0, 0)); b.box((.013, .013, .012), (knob[0], knob[1], -.074), 'black', 0); b.part('knobAt', (knob[0], knob[1], -.135)); b.box((.001, .001, .001), (knob[0], knob[1], -.07), 'black', 0)
@model
def door_kitchen(b): door(b, 'enamel_mint', 'white')
@model
def door_bureau(b):
    def x(b, w, h): b.box((w - .24, .8, .014), (0, 1.45, -.068), 'glass_green', .004); b.box((w - .18, .86, .008), (0, 1.45, -.066), 'wood_dark', .004); b.text('EXIT', .1, (0, 1.55, -.078), 'gold', .002, font='CourierPrime-Bold.ttf'); b.text('(IN THEORY)', .045, (0, 1.42, -.078), 'gold', .002, font='CourierPrime-Bold.ttf'); b.box((w - .24, .5, .012), (0, .45, -.069), 'wood_dark', .01)
    door(b, 'wood_red', 'wood_dark', '', extra=x)
@model
def door_train(b):
    def x(b, w, h): b.box((.46, .6, .014), (0, 1.5, -.068), 'glass', .02); b.torus(.001, .001); b.box((.52, .66, .01), (0, 1.5, -.064), 'brass', .02); b.box((w - .2, .7, .014), (0, .6, -.07), 'wood_dark', .012); b.torus(.16, .008, (0, .6, -.08), 'brass', (90, 0, 0))
    door(b, 'wood_red', 'wood_dark', '', extra=x)
@model
def door_toy(b):
    def x(b, w, h):
        for i, (c, m) in enumerate(zip('OUT', ('red', 'yellow', 'blue'))): b.box((.2, .2, .03), ((i - 1) * .23, 1.6, -.075), m, .015, (0, 0, (-6, 4, -3)[i])); b.text(c, .15, ((i - 1) * .23, 1.6, -.094), 'white', .004, (0, 0, (-6, 4, -3)[i]), 'Caprasimo-Regular.ttf')
        b.box((.6, .5, .012), (0, .6, -.07), 'yellow', .03)
    door(b, 'blue', 'red', '', extra=x)
@model
def door_dark(b):
    def x(b, w, h): b.cyl(.11, .02, (0, 1.72, -.072), 'glow_red', .004, (90, 0, 0)); b.torus(.12, .012, (0, 1.72, -.072), 'steel_dark', (90, 0, 0)); [b.cyl(.012, .01, (sx * .36, y, -.07), 'steel', .003, (90, 0, 0)) for sx in (-1, 1) for y in (.15, .6, 1.4, 1.88)]
    door(b, 'charcoal', 'black', '', extra=x)
@model
def door_crypt(b): 
    def x(b, w, h): b.torus(.07, .012, (0, 1.42, -.105), 'iron', (90, 0, 0)); b.ball(.05, (0, 1.52, -.09), 'bone', (1, 1, .8)); [b.ball(.013, (sx * .018, 1.523, -.128), 'black', (1, 1, .5)) for sx in (-1, 1)]
    door(b, 'wood_dark', 'stone_dark', 'planks', extra=x)
@model
def door_hatch(b):
    def x(b, w, h):
        b.torus(.2, .018, (0, 1.05, -.13), 'enamel_red', (90, 0, 0)); [b.box((.38, .025, .02), (0, 1.05, -.13), 'enamel_red', .006, (0, 0, a)) for a in (0, 60, 120)]; b.cyl(.04, .09, (0, 1.05, -.1), 'steel', .008, (90, 0, 0)); b.cyl(.13, .03, (0, 1.65, -.075), 'brass', .006, (90, 0, 0)); b.cyl(.1, .034, (0, 1.65, -.076), 'glass_blue', .004, (90, 0, 0))
        for a in range(0, 360, 45): b.cyl(.009, .01, (.115 * math.cos(rad(a)), 1.65 + .115 * math.sin(rad(a)), -.092), 'steel_dark', .002, (90, 0, 0), 8)
    door(b, 'plate', 'plate_dark', '', knob=(.35, .82), extra=x)
@model
def door_ice(b):
    def x(b, w, h): b.box((w - .2, .5, .016), (0, 1.5, -.07), 'glass_blue', .02); b.box((w - .12, .58, .01), (0, 1.5, -.067), 'chrome', .02); b.box((.06, .4, .05), (-.33, .95, -.09), 'chrome', .015); [b.lathe([(.018, 0), (.01, -.05), (0, -.11 - i % 3 * .03)], (-.36 + i * .12, h - .02, -.08), 'ice', 8) for i in range(7)]
    door(b, 'white', 'sky', '', extra=x)
@model
def door_hotel(b):
    def x(b, w, h): b.text('909', .12, (0, 1.6, -.072), 'gold', .006, font='Caprasimo-Regular.ttf'); b.cyl(.012, .008, (0, 1.45, -.07), 'glass', .002, (90, 0, 0)); [b.torus(.12, .006, (0, y, -.069), 'gold', (90, 0, 0), arc=360) for y in (.55, .85)]
    door(b, 'orange', 'wood_dark', '', extra=x)
@model
def door_mind(b): door(b, 'enamel_mint', 'white')
