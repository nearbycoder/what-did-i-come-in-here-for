"""Modelling kit for Angelo (https://angelo.studio), driven headless through bpy.

Everything is authored in game space: x right, y up, z away from the viewer, so the front of a prop faces -z.
A model is a set of named parts; each part keeps its own pivot so the game can swing doors and turn knobs.
Export bakes ambient occlusion into vertex colours, box-projects UVs in metres and names material slots after
the palette in game/Assets/Scripts/Core/Palette.cs."""
import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix, Euler
from mathutils.bvhtree import BVHTree

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../game/Assets/Resources/Models')
MODELS = {}
def model(f):
    if f.__name__ in MODELS: raise SystemExit('two models are called ' + f.__name__)
    MODELS[f.__name__] = f; return f
pi = math.pi
def rad(a): return a * pi / 180

class Part:
    def __init__(s, name, pivot): s.name, s.pivot, s.bm, s.mats = name, Vector(pivot), bmesh.new(), []; s.uv = s.bm.loops.layers.uv.new('UVMap')
    def slot(s, m):
        if m not in s.mats: s.mats.append(m)
        return s.mats.index(m)

def soften(pr, lo=18, hi=68, short=.011):
    """Round off the gentle bends in a turned profile and leave the crisp edges alone."""
    out = [pr[0]]
    for a, b, c in zip(pr, pr[1:], pr[2:]):
        u, v = (b[0] - a[0], b[1] - a[1]), (c[0] - b[0], c[1] - b[1]); m, n = math.hypot(*u), math.hypot(*v)
        turn = abs(math.degrees(math.atan2(u[0] * v[1] - u[1] * v[0], u[0] * v[0] + u[1] * v[1]))) if m > 1e-6 and n > 1e-6 else 0
        if min(m, n) < short or not lo < turn < hi: out.append(b); continue
        k = min(m, n) * .28; out += [(b[0] - u[0] / m * k, b[1] - u[1] / m * k), (b[0] + v[0] / n * k, b[1] + v[1] / n * k)]
    return out + [pr[-1]]


class B:
    """The builder handed to every model function."""
    def __init__(s, name): s.name = name; s.parts = {}; s.cur = None; s.stack = [Matrix.Identity(4)]; s.part('body')
    def part(s, name, pivot=(0, 0, 0)):
        if name not in s.parts: s.parts[name] = Part(name, pivot)
        s.cur = s.parts[name]; return s
    # local transforms: with b.at((x,y,z), (rx,ry,rz)): ...
    def at(s, loc=(0, 0, 0), rot=(0, 0, 0), k=1):
        b = s
        class C:
            def __enter__(c): b.stack.append(b.stack[-1] @ Matrix.Translation(loc) @ Euler([rad(a) for a in rot]).to_matrix().to_4x4() @ Matrix.Diagonal((k, k, k, 1) if not hasattr(k, '__len__') else (*k, 1)))
            def __exit__(c, *a): b.stack.pop()
        return C()
    def add(s, tmp, mat, loc=(0, 0, 0), rot=(0, 0, 0), grain=None):
        p = s.cur; m = s.stack[-1] @ Matrix.Translation(loc) @ Euler([rad(a) for a in rot]).to_matrix().to_4x4()
        bmesh.ops.recalc_face_normals(tmp, faces=tmp.faces); tmp.normal_update(); size = [max(v.co[i] for v in tmp.verts) - min(v.co[i] for v in tmp.verts) for i in range(3)]
        long = max(range(3), key=lambda i: size[i]); ix = p.slot(mat); vm = {}; flip = m.determinant() < 0
        for v in tmp.verts: vm[v] = p.bm.verts.new(m @ v.co)
        for f in tmp.faces:
            n = f.normal; a = max(range(3), key=lambda i: abs(n[i])); ua, va = ((2, 1), (0, 2), (0, 1))[a]
            if (mat.startswith('wood') or mat.startswith('planks') or mat == 'metal') and va == long: ua, va = va, ua
            vs = [vm[v] for v in f.verts]; uvs = [(v.co[ua], v.co[va]) for v in f.verts]
            if flip: vs.reverse(); uvs.reverse()
            try: nf = p.bm.faces.new(vs)
            except ValueError: continue
            nf.material_index = ix; nf.smooth = True
            for l, uv in zip(nf.loops, uvs): l[p.uv].uv = uv
        tmp.free(); return s
    # ---- primitives
    def box(s, size, loc=(0, 0, 0), mat='wood', bevel=.008, rot=(0, 0, 0), seg=2, taper=None):
        t = bmesh.new(); bmesh.ops.create_cube(t, size=1)
        for v in t.verts:
            if taper and v.co.y > 0: v.co.x *= taper if not hasattr(taper, '__len__') else taper[0]; v.co.z *= taper if not hasattr(taper, '__len__') else taper[1]
            v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
        bv = min(bevel, min(size) * .49)
        if bv > 0: bmesh.ops.bevel(t, geom=t.edges[:], offset=bv, segments=seg, profile=.5, affect='EDGES', clamp_overlap=True)
        return s.add(t, mat, loc, rot)
    def cavity(s, size, loc, hole, depth, mat='wood', lining='white', bevel=.02):
        """A box you can open: hole is (x0, x1, y0, y1) in the model's own space, cut into the front (-z) face, lined, and really empty inside."""
        t = bmesh.new(); bmesh.ops.create_cube(t, size=1); [setattr(v, 'co', Vector([v.co[i] * size[i] for i in range(3)])) for v in t.verts]; bv = min(bevel, min(size) * .49); outer = set(t.edges); z0 = -size[2] / 2; x0, x1, y0, y1 = hole[0] - loc[0], hole[1] - loc[0], hole[2] - loc[1], hole[3] - loc[1]
        f = min(t.faces, key=lambda f: f.calc_center_median().z); bmesh.ops.inset_individual(t, faces=[f], thickness=min(size[:2]) * .1)
        for v in f.verts: v.co = Vector((x0 if v.co.x < 0 else x1, y0 if v.co.y < 0 else y1, z0))
        g = bmesh.ops.extrude_discrete_faces(t, faces=[f])['faces'][0]
        for v in g.verts: v.co.z += depth
        bmesh.ops.bevel(t, geom=[e for e in t.edges if all(abs(abs(v.co[i]) - size[i] / 2) < 1e-5 for v in e.verts for i in range(3))], offset=bv, segments=3, profile=.5, affect='EDGES', clamp_overlap=True); s.add(t, mat, loc)
        k = .004; w, h, cx, cy, zb = x1 - x0, y1 - y0, (hole[0] + hole[1]) / 2, (hole[2] + hole[3]) / 2, loc[2] + z0; zc = zb + depth / 2 + .002
        s.box((w - .001, h - .001, k), (cx, cy, zb + depth - k / 2), lining, 0); [s.box((k, h - .001, depth - .006), (cx + q * (w / 2 - k / 2), cy, zc), lining, 0) for q in (-1, 1)]; [s.box((w - .001, k, depth - .006), (cx, cy + q * (h / 2 - k / 2), zc), lining, 0) for q in (-1, 1)]; return s
    def lathe(s, prof, loc=(0, 0, 0), mat='white', seg=28, rot=(0, 0, 0), k=(1, 1, 1)):
        """prof: (radius, height) pairs. Closed automatically onto the axis."""
        t = bmesh.new(); pr = soften(soften(list(prof)))
        if pr[0][0] > 1e-5: pr = [(0, pr[0][1])] + pr
        if pr[-1][0] > 1e-5: pr = pr + [(0, pr[-1][1])]
        rings = []
        for r, y in pr: rings.append([t.verts.new((0, y * k[1], 0))] if r <= 1e-5 else [t.verts.new((math.cos(i * 2 * pi / seg) * r * k[0], y * k[1], math.sin(i * 2 * pi / seg) * r * k[2])) for i in range(seg)])
        for a, b in zip(rings, rings[1:]):
            for i in range(seg):
                j = (i + 1) % seg; q = [a[i % len(a)], a[j % len(a)], b[j % len(b)], b[i % len(b)]]; u = []
                for v in q:
                    if v not in u: u.append(v)
                if len(u) > 2: t.faces.new(u)
        return s.add(t, mat, loc, rot)
    def cyl(s, r, h, loc=(0, 0, 0), mat='white', bevel=.006, rot=(0, 0, 0), seg=24, r2=None):
        r2 = r if r2 is None else r2; b = min(bevel, h * .45, min(x for x in (r, r2) if x > 0) * .9) if max(r, r2) > 0 else 0; y = h / 2
        return s.lathe([(max(r - b, 0), -y), (r, -y + b), (r2, y - b), (max(r2 - b, 0), y)], loc, mat, seg, rot)
    def ball(s, r, loc=(0, 0, 0), mat='white', k=(1, 1, 1), rot=(0, 0, 0), seg=22, lo=0, hi=1):
        n = seg // 2; return s.lathe([(math.cos(-pi / 2 + pi * (lo + (hi - lo) * i / n)) * r, math.sin(-pi / 2 + pi * (lo + (hi - lo) * i / n)) * r) for i in range(n + 1)], loc, mat, seg, rot, k)
    def gores(s, r, loc, mats, k=(1, 1, 1), seg=24, n=12):
        """A balloon: a ball sewn from upright panels, one material after another."""
        for m in range(len(mats)):
            t = bmesh.new()
            for g in range(m, seg, len(mats)):
                col = [[t.verts.new((math.cos(c * 2 * pi / seg) * math.cos(e) * r * k[0], math.sin(e) * r * k[1], math.sin(c * 2 * pi / seg) * math.cos(e) * r * k[2])) for c in (g, g + 1)] for e in (-pi / 2 * .999 + pi * .999 * i / n for i in range(n + 1))]
                for a, b in zip(col, col[1:]): t.faces.new([a[0], a[1], b[1], b[0]])
            s.add(t, mats[m], loc)
    def bowl(s, prof, loc=(0, 0, 0), mat='white', wall=.006, seg=28, rot=(0, 0, 0)):
        """Open vessel: outer profile bottom to top, returned down the inside."""
        inner = [(max(r - wall, .0005), max(y, prof[0][1] + wall)) for r, y in reversed(prof)]; return s.lathe(list(prof) + inner, loc, mat, seg, rot)
    def torus(s, R, r, loc=(0, 0, 0), mat='white', rot=(0, 0, 0), seg=28, seg2=10, arc=360):
        pts = [(math.cos(rad(arc) * i / seg) * R, 0, math.sin(rad(arc) * i / seg) * R) for i in range(seg + (arc < 360))]; return s.tube(pts, r, mat, loc, rot, seg2, closed=arc >= 360)
    def tube(s, pts, r, mat='steel', loc=(0, 0, 0), rot=(0, 0, 0), seg=10, closed=False, taper=None):
        t = bmesh.new(); P = [Vector(p) for p in pts]; n = len(P); rings = []; up = None
        for i in range(n):
            d = ((P[(i + 1) % n] - P[i - 1]) if closed else (P[min(i + 1, n - 1)] - P[max(i - 1, 0)])).normalized()
            if up is None: up = Vector((0, 1, 0)) if abs(d.y) < .9 else Vector((1, 0, 0))
            x = up.cross(d).normalized(); y = d.cross(x).normalized(); up = y; rr = r if taper is None else r * taper[min(i, len(taper) - 1)] if hasattr(taper, '__len__') else r * (1 + (taper - 1) * i / (n - 1))
            rings.append([t.verts.new(P[i] + x * math.cos(a * 2 * pi / seg) * rr + y * math.sin(a * 2 * pi / seg) * rr) for a in range(seg)])
        for i in range(n if closed else n - 1):
            a, b = rings[i], rings[(i + 1) % n]
            for j in range(seg): t.faces.new((a[j], a[(j + 1) % seg], b[(j + 1) % seg], b[j]))
        if not closed: t.faces.new(rings[0]); t.faces.new(rings[-1])
        return s.add(t, mat, loc, rot)
    def prism(s, poly, depth, loc=(0, 0, 0), mat='wood', bevel=.004, rot=(0, 0, 0)):
        """Extrude an xy outline along z, centred."""
        t = bmesh.new(); a = [t.verts.new((x, y, -depth / 2)) for x, y in poly]; b = [t.verts.new((x, y, depth / 2)) for x, y in poly]; t.faces.new(a); t.faces.new(b); n = len(poly)
        for i in range(n): t.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
        bmesh.ops.recalc_face_normals(t, faces=t.faces)
        if bevel > 0:
            e = [x for x in t.edges if len(x.link_faces) == 2 and x.calc_face_angle(0) > .6]; bmesh.ops.bevel(t, geom=e, offset=bevel, segments=2, profile=.5, affect='EDGES', clamp_overlap=True)
        bmesh.ops.triangulate(t, faces=[f for f in t.faces if len(f.verts) > 4]); return s.add(t, mat, loc, rot)
    def text(s, st, size, loc=(0, 0, 0), mat='black', depth=.004, rot=(0, 0, 0), font=None):
        c = bpy.data.curves.new('t', 'FONT'); c.body = st; c.size = size; c.extrude = depth; c.align_x = 'CENTER'; c.align_y = 'CENTER'; c.resolution_u = 3
        if font: c.font = bpy.data.fonts.load(os.path.join(os.path.dirname(OUT), 'Fonts', font), check_existing=True)
        o = bpy.data.objects.new('t', c); bpy.context.collection.objects.link(o); me = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); t = bmesh.new(); t.from_mesh(me); bpy.data.objects.remove(o); return s.add(t, mat, loc, rot)
    # ---- shorthand
    def legs(s, w, d, h, r=.025, mat='wood', y=0, taper=.7, inset=.05):
        for x in (-1, 1):
            for z in (-1, 1): s.cyl(r * taper, h, (x * (w / 2 - inset), y + h / 2, z * (d / 2 - inset)), mat, .004, seg=14, r2=r)
        return s
    def face(s, z, y=0, x=0, k=1, eye='white', pupil='black', brow=None, gap=.07, r=.03, mouth='black'):
        """Eyes that blink and a mouth that talks: parts named eye*, mouth. Used by everyone who speaks."""
        for i, sx in (('L', -1), ('R', 1)):
            s.part('eye' + i, (x + sx * gap * k, y, z)); s.ball(r * k, (x + sx * gap * k, y, z), eye, (1, 1.15, .6)); s.ball(r * .5 * k, (x + sx * gap * .92 * k, y - .002 * k, z - r * .5 * k), pupil, (1, 1.1, .5)); s.ball(r * .16 * k, (x + sx * gap * .92 * k + r * .18 * k, y + r * .2 * k, z - r * .73 * k), 'white')
            if brow: s.part('brow'); s.box((r * 2 * k, r * .42 * k, r * .5 * k), (x + sx * gap * k, y + r * 1.75 * k, z - r * .2 * k), brow, .006 * k, (0, 0, -sx * 10))
        s.part('mouth', (x, y - r * 2.1 * k, z)); s.ball(r * .85 * k, (x, y - r * 2.1 * k, z + r * .1 * k), mouth, (1.25, .5, .5)); s.part('body'); return s

def ao(parts):
    tris = []; vs = []
    for p in parts:
        base = len(vs); p.bm.verts.ensure_lookup_table(); vs += [v.co.copy() for v in p.bm.verts]; tris += [tuple(base + v.index for v in f.verts) for f in p.bm.faces]
        p.bm.verts.index_update()
    return vs, tris

DIRS = []
random.seed(3)
for i in range(28):
    y = 1 - (i + .5) / 28 * .92; r = math.sqrt(1 - y * y); a = i * 2.399963; DIRS.append(Vector((math.cos(a) * r, y, math.sin(a) * r)))

def build(name):
    b = B(name); MODELS[name](b); parts = [p for p in b.parts.values() if len(p.bm.faces)]
    for p in parts: p.bm.verts.index_update(); p.bm.normal_update()
    vs, tris = [], []
    for p in parts:
        base = len(vs); vs += [v.co.copy() for v in p.bm.verts]; tris += [tuple(base + v.index for v in f.verts) for f in p.bm.faces]
    tree = BVHTree.FromPolygons(vs, tris); ext = max((max(v[i] for v in vs) - min(v[i] for v in vs)) for i in range(3)); reach = min(.35, max(.04, ext * .35)); root = bpy.data.objects.new(name, None); bpy.context.collection.objects.link(root)
    for p in parts:
        cols = {}
        for v in p.bm.verts:
            n = v.normal; q = Vector((0, 1, 0)).rotation_difference(n); o = v.co + n * .002; hit = 0
            for d in DIRS:
                h = tree.ray_cast(o, q @ d, reach)
                if h[0] is not None: hit += 1 - h[3] / reach
            cols[v.index] = max(.15, 1 - hit / len(DIRS) * 1.5)
        me = bpy.data.meshes.new(p.name); piv = p.pivot
        for v in p.bm.verts: c = v.co - piv; v.co = Vector((-c.x, -c.z, c.y))
        # game space is left-handed, Blender is not: mirror the winding
        bmesh.ops.reverse_faces(p.bm, faces=p.bm.faces); p.bm.to_mesh(me); attr = me.color_attributes.new('AO', 'BYTE_COLOR', 'POINT')
        for i, c in cols.items(): attr.data[i].color = (c, c, c, 1)
        for m in p.mats: me.materials.append(bpy.data.materials.get(m) or bpy.data.materials.new(m))
        me.set_sharp_from_angle(angle=rad(38)); o = bpy.data.objects.new(p.name if p.name != 'body' or len(parts) > 1 else 'body', me); bpy.context.collection.objects.link(o); o.parent = root; o.location = (-piv.x, -piv.z, piv.y)
        w = o.modifiers.new('wn', 'WEIGHTED_NORMAL'); w.keep_sharp = True; w.weight = 60; p.bm.free()
    bpy.ops.object.select_all(action='DESELECT'); root.select_set(True)
    for c in root.children: c.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name + '.fbx'), use_selection=True, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, object_types={'EMPTY', 'MESH'}, use_mesh_modifiers=True, mesh_smooth_type='OFF', colors_type='LINEAR', add_leaf_bones=False, bake_anim=False, axis_forward='-Z', axis_up='Y')
    n = len(tris)
    for o in list(root.children) + [root]: bpy.data.objects.remove(o)
    for me in list(bpy.data.meshes): bpy.data.meshes.remove(me)
    return n
