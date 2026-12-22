from HELI_kit import *
import sys

args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
reset()
shots = os.path.join(root, 'shots')

upper, lower, stripe, accent = 'ClothRed', 'White', 'ClothNavy', 'RoofRed'
lining, seal, dark, steel, pale = 'StoneBlock', 'Rubber', 'MetalDark', 'MetalLight', 'MetalPlate'

stations = [
    (2.38, 2.40, 2.44, 2.42, 0.36, 0.30, 1.24, 1.20, 1.14, 1.06, 0.96, 0.88),
    (2.20, 2.23, 2.29, 2.25, 0.78, 0.66, 1.40, 1.36, 1.28, 1.12, 0.89, 0.72),
    (1.96, 1.92, 1.92, 1.86, 1.03, 0.90, 1.56, 1.53, 1.46, 1.24, 0.80, 0.57),
    (1.58, 1.54, 1.60, 1.52, 1.12, 1.00, 2.16, 1.98, 1.42, 1.22, 0.76, 0.54),
    (1.06, 1.08, 1.27, 1.27, 1.14, 1.03, 2.56, 2.30, 1.40, 1.20, 0.74, 0.53),
    (0.90, 0.94, 1.13, 1.13, 1.14, 1.03, 2.62, 2.34, 1.40, 1.20, 0.74, 0.53),
    (0.24, 0.24, 0.24, 0.24, 1.15, 1.04, 2.66, 2.36, 1.40, 1.20, 0.74, 0.53),
    (0.08, 0.08, 0.08, 0.08, 1.15, 1.04, 2.66, 2.36, 1.40, 1.20, 0.74, 0.53),
    (-0.98, -0.98, -0.98, -0.98, 1.15, 1.03, 2.65, 2.35, 1.40, 1.20, 0.74, 0.55),
    (-1.20, -1.20, -1.20, -1.20, 1.12, 1.00, 2.63, 2.34, 1.44, 1.24, 0.80, 0.60),
    (-1.86, -1.86, -1.86, -1.86, 0.84, 0.75, 2.57, 2.35, 1.80, 1.61, 1.25, 1.07),
    (-2.45, -2.45, -2.45, -2.45, 0.51, 0.45, 2.52, 2.37, 2.05, 1.92, 1.72, 1.61),
    (-3.30, -3.30, -3.30, -3.30, 0.36, 0.31, 2.51, 2.41, 2.17, 2.07, 1.91, 1.82),
    (-4.00, -4.00, -4.00, -4.00, 0.30, 0.26, 2.51, 2.43, 2.23, 2.15, 2.01, 1.94),
    (-4.22, -4.22, -4.22, -4.22, 0.28, 0.245, 2.51, 2.435, 2.245, 2.17, 2.035, 1.965),
    (-4.80, -4.80, -4.80, -4.80, 0.24, 0.205, 2.51, 2.445, 2.28, 2.215, 2.10, 2.04),
]


def ring_of(s):
    zt, zm, zb, zl, w, wr, top, wt, belt, band, low, bot = s
    drop = min(0.11, (top - wt) * 0.45)
    half = [(0, top, zt), (0.58 * wr, top - drop * 0.12, zt), (0.90 * wr, top - drop, zt), (0.985 * w, wt, zm), (w, belt, zb), (w, band, zb), (0.985 * w, low, zl), (0.74 * w, bot, zl), (0, bot - 0.02, zl)]
    return half + [(-x, y, z) for x, y, z in reversed(half[1:-1])]


def subdivide(points, faces, tags, creases=(), levels=2):
    sharp = {tuple(sorted(e)) for e in creases}
    for _ in range(levels):
        centers = [sum((points[i] for i in f), Vector()) / len(f) for f in faces]
        edges, around = {}, [[] for _ in points]
        for n, f in enumerate(faces):
            for a, b in zip(f, f[1:] + f[:1]): edges.setdefault(tuple(sorted((a, b))), []).append(n)
            for i in f: around[i].append(n)
        linked = [[] for _ in points]
        for a, b in edges:
            linked[a].append(b)
            linked[b].append(a)
        fresh = []
        for i, p in enumerate(points):
            hard = [j for j in linked[i] if len(edges[tuple(sorted((i, j)))]) < 2 or tuple(sorted((i, j))) in sharp]
            n = len(linked[i])
            if len(hard) > 2: fresh.append(p.copy())
            elif len(hard) == 2: fresh.append((points[hard[0]] + points[hard[1]] + p * 6) / 8)
            else:
                face = sum((centers[k] for k in around[i]), Vector()) / len(around[i])
                mids = sum(((p + points[j]) / 2 for j in linked[i]), Vector()) / n
                fresh.append((face + mids * 2 + p * (n - 3)) / n)
        middle, harder = {}, set()
        for key, owners in edges.items():
            a, b = key
            middle[key] = len(fresh)
            if len(owners) < 2 or key in sharp:
                fresh.append((points[a] + points[b]) / 2)
                if key in sharp: harder |= {tuple(sorted((a, middle[key]))), tuple(sorted((b, middle[key])))}
            else: fresh.append((points[a] + points[b] + centers[owners[0]] + centers[owners[1]]) / 4)
        base = len(fresh)
        fresh += centers
        news, labels = [], []
        for n, f in enumerate(faces):
            for k, i in enumerate(f):
                news.append([i, middle[tuple(sorted((i, f[(k + 1) % len(f)])))], base + n, middle[tuple(sorted((i, f[k - 1])))]])
                labels.append(tags[n])
        points, faces, tags, sharp = fresh, news, labels, harder
    return points, faces, tags


def cage(rings, caps=True, wrap=True):
    count = len(rings[0])
    first = 0

    def shrink(ring):
        middle = sum((Vector(p) for p in ring), Vector()) / count
        return [tuple(middle + (Vector(p) - middle) * 0.5) for p in ring]

    if caps:
        rings = [shrink(rings[0])] + list(rings) + [shrink(rings[-1])]
        first = 1
    points = [Vector(p) for ring in rings for p in ring]
    faces, tags = [], []
    for i in range(len(rings) - 1):
        for j in range(count if wrap else count - 1):
            k = (j + 1) % count
            faces.append([i * count + j, i * count + k, (i + 1) * count + k, (i + 1) * count + j])
            tag = (i - first, j if not wrap or j < count // 2 else count - 1 - j)
            tags.append((-1, 0) if caps and i == 0 else (-2, 0) if caps and i == len(rings) - 2 else tag)
    if caps:
        faces.append(list(range(count))[::-1])
        faces.append([(len(rings) - 1) * count + j for j in range(count)])
        tags += [(-1, 0), (-2, 0)]
    return points, faces, tags


glass = {(i, j) for i in (2, 3) for j in (0, 1, 2, 3)} | {(5, 3), (5, 1), (1, 6)}
opening = {(7, 3), (7, 4), (7, 5)}
door = {(5, 3), (5, 4), (5, 5)}


def paint(tag):
    i, j = tag
    if tag in opening: return 'abre'
    if tag in glass: return 'vidro'
    if i == -1: return lower
    if i == -2: return upper
    if i == 13: return 'Hazard'
    if j == 4: return stripe
    if i <= 1 and j >= 3: return lower
    return upper if j < 4 else lower


points, faces, tags = subdivide(*cage([ring_of(s) for s in stations]), levels=2)
hull = bmesh.new()
verts = [hull.verts.new(P(*p)) for p in points]
zone = hull.faces.layers.string.new('zona')
region = hull.faces.layers.int.new('porta')
kinds = {}
for f, tag in zip(faces, tags):
    face = hull.faces.new([verts[i] for i in f])
    face[zone] = paint(tag).encode()
    face[region] = 1 if tag in door else 0
bmesh.ops.recalc_face_normals(hull, faces=hull.faces)
hull.normal_update()
solid = hull.copy()
skin = BVHTree.FromBMesh(solid)


def side_x(y, z, sign=1, lift=0.0):
    hit = skin.ray_cast(P(sign * 3, y, z), P(-sign, 0, 0))
    return U(hit[0]).x + sign * lift if hit[0] is not None else 0.0


def roof_y(x, z, lift=0.0):
    hit = skin.ray_cast(P(x, 5, z), Vector((0, 0, -1)))
    return U(hit[0]).y + lift if hit[0] is not None else 0.0


def belly_y(x, z, lift=0.0):
    hit = skin.ray_cast(P(x, -3, z), Vector((0, 0, 1)))
    return U(hit[0]).y - lift if hit[0] is not None else 0.0


def normal_at(point):
    near = skin.find_nearest(P(*point))
    return U(near[0]), U(near[1])


sash = [f for f in hull.faces if f[region] == 1 and f[zone] == b'vidro']
ring = bmesh.ops.inset_region(hull, faces=sash, thickness=0.075, depth=0, use_even_offset=True, use_boundary=True)
for f in ring['faces']:
    f[zone] = upper.encode()
    f[region] = 1
hull.normal_update()
for kind in (b'vidro', b'abre'):
    for face in [f for f in hull.faces if f[zone] == kind]:
        outside = [e for e in face.edges if any(o[zone] != kind for o in e.link_faces if o != face)]
        if len(outside) != 2 or len(face.verts) != 4: continue
        shared = set(outside[0].verts) & set(outside[1].verts)
        if len(shared) != 1: continue
        corner = shared.pop()
        ends = [e.other_vert(corner) for e in outside]
        tone = next(o[zone] for e in outside for o in e.link_faces if o != face and o[zone] != kind)
        made, _ = bmesh.utils.face_split(face, ends[0], ends[1])
        for piece in (face, made):
            if corner in piece.verts: piece[zone] = tone

hull.normal_update()
seam = [f for f in hull.faces if f[region] == 1]
ring = bmesh.ops.inset_region(hull, faces=seam, thickness=0.014, depth=-0.012, use_even_offset=True, use_boundary=True)
for f in ring['faces']:
    f[zone] = dark.encode()
    f[region] = 2
panes = [f for f in hull.faces if f[zone] == b'vidro']
ring = bmesh.ops.inset_region(hull, faces=panes, thickness=0.032, depth=0.006, use_even_offset=True, use_boundary=True)
for f in ring['faces']: f[zone] = seal.encode()
mouth = [f for f in hull.faces if f[zone] == b'abre']
ring = bmesh.ops.inset_region(hull, faces=mouth, thickness=0.045, depth=0.01, use_even_offset=True, use_boundary=True)
for f in ring['faces']: f[zone] = dark.encode()
hull.normal_update()

body = Part('Corpo')
inside = Part('Interior')
panel = Part('Vidro')
wall = -1.12


def emit(part, picked, colors, shift=0.0, flip=False, angle=40):
    bm = bmesh.new()
    index, used = {}, []
    for f in picked:
        tone = colors(f)
        if tone not in used: used.append(tone)
        for v in f.verts:
            if v not in index: index[v] = bm.verts.new(v.co - v.normal * shift)
        ring = [index[v] for v in f.verts]
        made = bm.faces.new(ring[::-1] if flip else ring)
        made.material_index = used.index(tone)
    bm.normal_update()
    part.absorb(bm, used, angle=angle)


outer = [f for f in hull.faces if f[zone] not in (b'vidro', b'abre')]
emit(body, outer, lambda f: f[zone].decode())
emit(panel, [f for f in hull.faces if f[zone] == b'vidro'], lambda f: 'Glass', shift=0.012)
near = [f for f in outer if min(U(v.co).z for v in f.verts) > wall - 0.12]
emit(inside, near, lambda f: lining, shift=0.05, flip=True)
rim, picked = bmesh.new(), set(outer)
for e in hull.edges:
    mine = [f for f in e.link_faces if f in picked]
    if len(mine) != 1 or len(e.link_faces) != 2: continue
    a, b = e.verts
    if next(iter(l for l in mine[0].loops if l.edge == e)).vert != a: a, b = b, a
    quad = [rim.verts.new(a.co), rim.verts.new(a.co - a.normal * 0.05), rim.verts.new(b.co - b.normal * 0.05), rim.verts.new(b.co)]
    rim.faces.new(quad)
rim.normal_update()
inside.absorb(rim, [seal], angle=60)


def ribbon(part, line, width, thick, color, lift=0.0, across=(1, 0, 0)):
    bm = bmesh.new()
    rows = []
    for p in line:
        at, n = normal_at(p)
        side = Vector(across)
        side = (side - n * side.dot(n)).normalized()
        rows.append([bm.verts.new(P(*(at + side * sx * width / 2 + n * (lift + h)))) for sx, h in ((-1, -0.02), (-0.8, thick), (0.8, thick), (1, -0.02))])
    for a, b in zip(rows, rows[1:]):
        for k in range(3): bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    bm.faces.new(rows[0])
    bm.faces.new(rows[-1])
    part.absorb(closed(bm), [color])


post = [(0, 1.60 + 0.98 * t, 1.93 - 0.93 * t) for t in [k / 12 for k in range(13)]]
ribbon(body, post, 0.08, 0.02, upper)
ribbon(inside, post, 0.06, -0.03, seal, lift=-0.012)
bm_floor = bmesh.new()
line = []
floor_y, ceiling = 0.72, 2.5
for z in [2.02, 1.86, 1.6, 1.3, 1.0, 0.6, 0.2, -0.3, -0.8, wall]: line.append((side_x(floor_y, z) - 0.045, z))
outline = [(x, z) for x, z in line] + [(-x, z) for x, z in reversed(line)]
top_ring = [bm_floor.verts.new(P(x, floor_y, z)) for x, z in outline]
bm_floor.faces.new(top_ring)
bm_floor.normal_update()
if next(iter(bm_floor.faces)).normal.z < 0: next(iter(bm_floor.faces)).normal_flip()
inside.absorb(bm_floor, ['MetalPlateDark'])
for k in range(7): block(inside, (0, floor_y + 0.006, -0.86 + k * 0.17), (1.78, 0.012, 0.035), 'MetalPlate', 0.004)
bulk = bmesh.new()
rows = []
for k in range(24):
    angle = 2 * math.pi * k / 24
    aim = Vector((math.cos(angle), math.sin(angle), 0))
    start = Vector((0, 1.6, wall))
    hit = skin.ray_cast(P(*start), P(*aim))
    reach = (U(hit[0]) - start).length - 0.03
    rows.append(bulk.verts.new(P(*(start + aim * reach))))
bulk.faces.new(rows)
bulk.normal_update()
if U(next(iter(bulk.faces)).normal).z < 0: next(iter(bulk.faces)).normal_flip()
inside.absorb(bulk, ['ClothGray'])


def cowl_ring(z, w, top, base):
    half = [(0, top, z), (0.62 * w, top - 0.01, z), (0.96 * w, top - 0.13 * min(1, (top - base) / 0.3), z), (1.03 * w, (top + base) / 2 - 0.02, z), (1.12 * w, base, z)]
    return [(-x, y, zz) for x, y, zz in reversed(half[1:])] + half


cowls = [cowl_ring(0.92, 0.26, 2.62, 2.44), cowl_ring(0.72, 0.42, 2.80, 2.44), cowl_ring(0.34, 0.52, 3.00, 2.44), cowl_ring(-0.10, 0.57, 3.08, 2.44), cowl_ring(-0.80, 0.58, 3.08, 2.44), cowl_ring(-1.40, 0.50, 2.94, 2.40), cowl_ring(-1.95, 0.37, 2.74, 2.34), cowl_ring(-2.50, 0.23, 2.58, 2.28), cowl_ring(-2.72, 0.13, 2.52, 2.28)]
points, faces, tags = subdivide(*cage(cowls, caps=False, wrap=False), levels=2)
hood = bmesh.new()
verts = [hood.verts.new(P(*p)) for p in points]
intake = []
for f, tag in zip(faces, tags):
    face = hood.faces.new([verts[i] for i in f])
    side = 3 - tag[1] if tag[1] < 4 else tag[1] - 4
    if tag[0] == 2 and side == 2: intake.append(face)
bmesh.ops.recalc_face_normals(hood, faces=hood.faces)
if sum(f.normal.z * f.calc_area() for f in hood.faces) < 0: bmesh.ops.reverse_faces(hood, faces=hood.faces)
for f in hood.faces: f.material_index = 0
hood_skin = BVHTree.FromBMesh(hood)
frame = bmesh.ops.inset_region(hood, faces=intake, thickness=0.03, depth=0.012, use_even_offset=True)
for f in frame['faces']: f.material_index = 1
well = bmesh.ops.inset_region(hood, faces=intake, thickness=0.012, depth=-0.09, use_even_offset=True)
for f in well['faces'] + intake: f.material_index = 2
body.absorb(hood, [accent, dark, 'Black'], angle=36)


def hood_y(x, z):
    hit = hood_skin.ray_cast(P(x, 5, z), Vector((0, 0, -1)))
    return U(hit[0]).y


def hood_x(y, z, sign):
    hit = hood_skin.ray_cast(P(sign * 3, y, z), P(-sign, 0, 0))
    return U(hit[0]).x


for sign in (-1, 1):
    for y in (2.715, 2.775, 2.835): tube(body, [(hood_x(y, z, sign) - sign * 0.012, y, z) for z in (0.31, 0.18, 0.05, -0.07)], 0.012, pale, 5)
    pipe = curve([(sign * 0.36, 2.80, -1.18), (sign * 0.52, 2.86, -1.42), (sign * 0.62, 2.95, -1.72)], 4)
    tube(body, pipe, 0.115, pale, 12, caps=False)
    tube(body, pipe[-4:], 0.128, dark, 12, caps=False)
    end = Vector(pipe[-1])
    aim = (end - Vector(pipe[-3])).normalized()
    lathe(body, end, [(0.129, -0.03), (0.137, -0.012, dark), (0.137, 0.012, dark), (0.106, 0.016, 'Soot'), (0.096, -0.16, 'Soot'), (0.0, -0.16, 'Black')], dark, aim, 12, capped=False)

rotor_z, rotor_y = -0.35, 3.52
lathe(body, (0, hood_y(0, rotor_z) - 0.04, rotor_z), [(0.27, 0), (0.25, 0.06), (0.17, 0.1), (0.1, 0.13)], dark, seg=14)

for sign in (-1, 1):
    skid = curve([(sign * 1.04, 0.50, 2.06), (sign * 1.04, 0.22, 1.98), (sign * 1.04, 0.075, 1.70), (sign * 1.04, 0.058, 1.2), (sign * 1.04, 0.058, 0), (sign * 1.04, 0.058, -1.35), (sign * 1.04, 0.075, -1.62)], 4)
    tube(body, skid, 0.056, dark, 8)
    for z in (0.95, -0.85): block(body, (sign * 1.04, 0.075, z), (0.15, 0.13, 0.24), steel, 0.03)
    block(body, (sign * 1.13, 0.44, 0.72), (0.2, 0.035, 0.46), dark, 0.012)
    for k in range(3): block(body, (sign * 1.13, 0.46, 0.58 + k * 0.14), (0.17, 0.014, 0.04), 'Hazard', 0.003)
    tube(body, [(sign * 0.95, 0.42, 0.93), (sign * 1.13, 0.42, 0.9)], 0.022, dark, 6)
    tube(body, [(sign * 0.93, 0.6, 0.6), (sign * 1.13, 0.43, 0.56)], 0.022, dark, 6)
for z in (0.95, -0.85): tube(body, curve([(-1.04, 0.09, z), (-0.96, 0.32, z), (-0.74, 0.54, z), (-0.35, 0.62, z), (0.35, 0.62, z), (0.74, 0.54, z), (0.96, 0.32, z), (1.04, 0.09, z)], 3), 0.05, steel, 8)

wing(body, [((0, 2.22, -4.72), 0.78, 0.13, (0, 0.05, 1), (1, 0, 0)), ((0, 2.62, -4.98), 0.62, 0.11, (0, 0, 1), (1, 0, 0)), ((0, 3.14, -5.26), 0.46, 0.085, (0, 0, 1), (1, 0, 0)), ((0, 3.30, -5.36), 0.40, 0.075, (0, 0, 1), (1, 0, 0)), ((0, 3.36, -5.40), 0.28, 0.04, (0, 0, 1), (1, 0, 0))], upper, {2: lower, 3: upper})
wing(body, [((0, 2.30, -4.80), 0.62, 0.12, (0, 0.05, 1), (1, 0, 0)), ((0, 1.86, -5.04), 0.42, 0.09, (0, 0, 1), (1, 0, 0)), ((0, 1.68, -5.12), 0.30, 0.05, (0, 0, 1), (1, 0, 0))], upper)
tube(body, curve([(0, 1.86, -4.92), (0, 1.62, -5.02), (0, 1.52, -5.24)], 4), 0.026, dark, 6)
lathe(body, (0, 1.50, -5.26), [(0.0, 0), (0.05, 0.015), (0.05, 0.05), (0.0, 0.065)], 'Hazard', seg=8)
wing(body, [((-1.02, 2.33, -3.86), 0.34, 0.045, (0, 0.06, 1), (0, 1, 0)), ((-0.12, 2.33, -3.80), 0.46, 0.07, (0, 0.06, 1), (0, 1, 0)), ((0.12, 2.33, -3.80), 0.46, 0.07, (0, 0.06, 1), (0, 1, 0)), ((1.02, 2.33, -3.86), 0.34, 0.045, (0, 0.06, 1), (0, 1, 0))], upper)
for sign in (-1, 1): wing(body, [((sign * 1.04, 2.08, -3.98), 0.26, 0.035, (0, 0, 1), (1, 0, 0)), ((sign * 1.04, 2.16, -3.90), 0.42, 0.05, (0, 0, 1), (1, 0, 0)), ((sign * 1.04, 2.52, -3.94), 0.40, 0.05, (0, 0, 1), (1, 0, 0)), ((sign * 1.04, 2.68, -4.02), 0.26, 0.035, (0, 0, 1), (1, 0, 0))], lower, {1: accent})
lathe(body, (-0.02, 2.66, -5.02), [(0.0, 0), (0.13, 0.0), (0.13, 0.14), (0.09, 0.19), (0.05, 0.24)], dark, (-1, 0, 0), 10)

for sign in (-1, 1):
    x = side_x(1.28, 0.42, sign, 0.012)
    block(body, (x, 1.06, 0.42), (0.035, 0.045, 0.17), dark, 0.012)
    block(body, (side_x(1.06, 0.42, sign, -0.004), 1.06, 0.42), (0.02, 0.09, 0.22), 'Black', 0.008)
    for y in (0.95, 1.62): block(body, (side_x(y, 1.17, sign, 0.006), y, 1.185), (0.035, 0.12, 0.05), dark, 0.01)
    for y in (0.70, 2.42):
        rail = [(side_x(y, z, sign, 0.016), y, z) for z in (0.1, -0.2, -0.5, -0.8, -1.05)]
        tube(body, rail, 0.018, steel, 6)
    hatch = [(side_x(y, z, sign, 0.0), y, z) for y, z in ((1.02, -1.28), (1.02, -1.64), (1.5, -1.64), (1.5, -1.28))]


def patch(part, sign, z0, z1, y0, y1, color, lift=0.006, rows=5, columns=5, cut=0.0):
    bm = bmesh.new()
    grid = []
    for a in range(rows + 1):
        line = []
        for b in range(columns + 1):
            y, z = y0 + (y1 - y0) * a / rows, z0 + (z1 - z0) * b / columns
            if cut:
                fold = max(0, abs(a / rows - 0.5) * 2 - 1 + cut * 2)
                z = z0 + (z1 - z0) * (0.5 + (b / columns - 0.5) * (1 - fold))
            line.append(bm.verts.new(P(side_x(y, z, sign, lift), y, z)))
        grid.append(line)
    for a in range(rows):
        for b in range(columns): bm.faces.new((grid[a][b], grid[a][b + 1], grid[a + 1][b + 1], grid[a + 1][b]))
    bm.normal_update()
    if U(next(iter(bm.faces)).normal).x * sign < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    part.absorb(bm, [color], angle=60)


for sign in (-1, 1):
    patch(body, sign, -1.265, -1.62, 1.03, 1.47, dark, 0.008, 12, 12, 0.12)
    patch(body, sign, -1.28, -1.605, 1.045, 1.455, lower, 0.015, 12, 12, 0.12)
    block(body, (side_x(1.28, -1.34, sign, 0.012), 1.28, -1.34), (0.03, 0.12, 0.05), dark, 0.01, turn(yaw=sign * 22))
lathe(body, (side_x(1.95, -1.36, 1, -0.004), 1.95, -1.36), [(0.085, 0), (0.085, 0.014), (0.06, 0.022), (0.0, 0.022)], steel, (1, 0.05, 0.3), 12)

for sign in (-1, 1):
    base = Vector((sign * 0.34, 1.80, 1.86))
    at, n = normal_at(base)
    lathe(body, at - n * 0.01, [(0.035, 0), (0.035, 0.035), (0.0, 0.04)], dark, n, 8)
    line = [normal_at((sign * (0.34 + 0.30 * t), 1.80 + 0.33 * t, 1.86 - 0.24 * t)) for t in (0, 0.33, 0.66, 1)]
    tube(body, [a + m * 0.035 for a, m in line], 0.011, dark, 5)
    line = [normal_at((sign * (0.40 + 0.40 * t), 1.86 + 0.42 * t, 1.80 - 0.32 * t)) for t in (0, 0.33, 0.66, 1)]
    tube(body, [a + m * 0.022 for a, m in line], 0.015, 'Black', 5)
    tube(body, [(sign * 0.16, 1.30, 2.36), (sign * 0.16, 1.30, 2.62)], [0.022, 0.012], steel, 6)
lamp_z, lamp_y = 1.72, belly_y(0, 1.72) - 0.05
aim = Vector((0, -0.34, 0.94)).normalized()
lathe(body, (0, belly_y(0, lamp_z) + 0.03, lamp_z), [(0.07, 0), (0.055, -0.06), (0.05, -0.1)], dark, seg=10)
lathe(body, Vector((0, lamp_y - 0.03, lamp_z)) - aim * 0.09, [(0.0, 0), (0.07, 0.015), (0.115, 0.07), (0.125, 0.16), (0.112, 0.165), (0.1, 0.12)], dark, aim, 14)
wing(body, [((0, belly_y(0, 0.3) + 0.03, 0.3), 0.26, 0.03, (0, 0, 1), (1, 0, 0)), ((0, belly_y(0, 0.3) - 0.14, 0.22), 0.14, 0.02, (0, 0, 1), (1, 0, 0))], 'White')
tube(body, [(0, 2.44, -2.95), (0, 2.80, -3.06)], [0.012, 0.006], dark, 5)
tube(body, curve([(0, roof_y(0, 0.98), 0.98), (0, 2.84, 1.06), (0, 2.95, 1.16)], 3), 0.02, dark, 6)

seat_color, belt_color, cushion = 'CharLeatherDark', 'CharStrap', 'Leather'


def seat(x, z, wide=0.5, pilot=True):
    block(inside, (x, 0.80, z + 0.02), (0.34, 0.16, 0.4), dark, 0.03)
    block(inside, (x, 0.92, z + 0.06), (wide, 0.13, 0.52), cushion, 0.045, seg=2)
    block(inside, (x, 0.985, z + 0.06), (wide - 0.14, 0.03, 0.4), seat_color, 0.012)
    lean = turn(pitch=-9)
    block(inside, (x, 1.27, z - 0.27), (wide, 0.62, 0.12), cushion, 0.045, lean, seg=2)
    block(inside, (x, 1.27, z - 0.205), (wide - 0.14, 0.5, 0.03), seat_color, 0.012, lean)
    block(inside, (x, 1.70, z - 0.335), (0.3, 0.19, 0.1), cushion, 0.04, lean, seg=2)
    for side in (-1, 1): block(inside, (x + side * 0.13, 1.30, z - 0.186), (0.05, 0.56, 0.012), belt_color, 0.004, lean)
    block(inside, (x, 1.03, z - 0.02), (0.09, 0.07, 0.03), steel, 0.01)


front_z, back_z = 0.60, -0.72
for x in (-0.47, 0.47): seat(x, front_z)
block(inside, (0, 0.83, back_z + 0.03), (1.86, 0.2, 0.42), dark, 0.03)
for x in (-0.47, 0.47):
    block(inside, (x, 0.95, back_z + 0.05), (0.88, 0.11, 0.54), cushion, 0.045, seg=2)
    block(inside, (x, 1.005, back_z + 0.05), (0.7, 0.03, 0.42), seat_color, 0.012)
    lean = turn(pitch=-7)
    block(inside, (x, 1.32, back_z - 0.27), (0.86, 0.66, 0.11), cushion, 0.045, lean, seg=2)
    block(inside, (x, 1.32, back_z - 0.21), (0.66, 0.52, 0.03), seat_color, 0.012, lean)
    for side in (-1, 1): block(inside, (x + side * 0.15, 1.34, back_z - 0.194), (0.05, 0.6, 0.012), belt_color, 0.004, lean)
block(inside, (0, 1.99, wall + 0.05), (0.42, 0.28, 0.1), 'White', 0.02)
block(inside, (0, 1.99, wall + 0.104), (0.16, 0.05, 0.012), 'Red', 0.002)
block(inside, (0, 1.99, wall + 0.104), (0.05, 0.16, 0.014), 'Red', 0.002)
lathe(inside, (0.88, 0.76, 0.16), [(0.0, 0), (0.07, 0.0), (0.075, 0.02), (0.075, 0.3), (0.05, 0.35), (0.02, 0.36), (0.02, 0.41), (0.0, 0.41)], 'Red', seg=10)
block(inside, (0.88, 1.165, 0.13), (0.03, 0.03, 0.11), dark, 0.008)
for x in (-0.8, 0.8): tube(inside, curve([(x, 2.36, 0.05), (x, 2.27, 0.03), (x, 2.27, -0.22), (x, 2.36, -0.24)], 3), 0.018, 'Hazard', 6)

face = turn(pitch=30)
dash = Vector((0, 1.345, 1.50))
slab = -0.022


def on(x, y, z=0.0): return dash + face @ Vector((x, y, z))


shelf = bmesh.new()
line = [(side_x(1.50, z) - 0.07, z) for z in (1.44, 1.56, 1.68, 1.80, 1.88)]
rows = [[shelf.verts.new(P(x * s, 1.508 + 0.13 * (z - 1.44) + h, z)) for x, z in line for s in (1,)] + [shelf.verts.new(P(-x, 1.508 + 0.13 * (z - 1.44) + h, z)) for x, z in reversed(line)] for h in (0, 0.045)]
count = len(rows[0])
shelf.faces.new(rows[0])
shelf.faces.new(rows[1])
for i in range(count): shelf.faces.new((rows[0][i], rows[0][(i + 1) % count], rows[1][(i + 1) % count], rows[1][i]))
closed(shelf)
bmesh.ops.bevel(shelf, geom=[e for e in shelf.edges if any(len(f.verts) == count for f in e.link_faces)], offset=0.016, segments=2, profile=0.5, affect='EDGES')
inside.absorb(closed(shelf), ['CharLens'], angle=50)
block(inside, on(0, -0.015, 0.075), (1.86, 0.31, 0.17), 'ClothBlack', 0.04, face, seg=2)
block(inside, (0, 0.94, 1.52), (0.34, 0.5, 0.42), 'ClothBlack', 0.04, seg=2)
block(inside, (0, 0.92, 1.05), (0.26, 0.4, 0.62), 'ClothBlack', 0.04, seg=2)
block(inside, on(0, 0.0, slab), (1.76, 0.25, 0.02), 'MetalPlateDark', 0.008, face)
out = face @ Vector((0, 0, -1))
gauges = {'Giro': (0.17, 0.012, 0.055), 'Velocidade': (0.315, 0.012, 0.082), 'Altura': (0.665, 0.012, 0.082), 'Combustivel': (0.81, 0.012, 0.055)}


def dial(x, y, r, empty_end=False):
    lathe(inside, on(x, y, slab), [(r, 0), (r, 0.03), (r * 0.9, 0.034), (r * 0.86, 0.022), (0.0, 0.022)], 'Black', out, 16)
    lathe(inside, on(x, y, slab), [(r * 1.07, 0.0), (r * 1.07, 0.03), (r * 0.97, 0.036)], pale, out, 16, capped=False)
    for k in range(9):
        a = math.radians(-135 + k * 33.75)
        block(inside, on(x + math.sin(a) * r * 0.7, y + math.cos(a) * r * 0.7, slab - 0.0235), (r * (0.07 if k % 2 else 0.11), r * (0.16 if k % 2 else 0.24), 0.004), 'Red' if empty_end and k <= 1 else 'Hazard' if not empty_end and k >= 7 else 'White', 0, face @ turn(roll=-math.degrees(a)), smooth=False)


for name, (x, y, r) in gauges.items():
    for s in (-1, 1): dial(s * x, y, r, name == 'Combustivel')
for x in (0.49, -0.49):
    lathe(inside, on(x, 0.012, slab), [(0.094, 0.0), (0.094, 0.034), (0.085, 0.042), (0.08, 0.042), (0.076, 0.012)], pale, out, 18, capped=False)
    for s in (-1, 1): block(inside, on(x + s * 0.045, 0.012, slab - 0.05), (0.042, 0.008, 0.006), 'Hazard', 0, face, smooth=False)
    block(inside, on(x, 0.012, slab - 0.05), (0.01, 0.01, 0.006), 'Hazard', 0, face, smooth=False)
block(inside, on(0, 0.012, slab - 0.012), (0.2, 0.19, 0.03), 'Black', 0.012, face)
horizon = Part('Horizonte', on(0.49, 0.012, slab + 0.042))
ball = bmesh.new()
bmesh.ops.create_uvsphere(ball, u_segments=16, v_segments=12, radius=0.08)
for f in ball.faces: f.material_index = 0 if f.calc_center_median().z > 0 else 1
for v in ball.verts: v.co = P(*(on(0.49, 0.012, slab + 0.042) + face @ U(v.co)))
horizon.absorb(ball, ['ClothBlue', 'WoodDark'], angle=50)
for k in range(5): block(inside, (-0.08 + 0.04 * k, 1.20, 1.335), (0.022, 0.05, 0.022), ('Red', 'White', 'Hazard', 'White', 'MossGreen')[k], 0.005, turn(pitch=38))
for k in range(3):
    for s in range(2): lathe(inside, (-0.06 + s * 0.12, 1.12, 0.86 + k * 0.13), [(0.026, 0), (0.024, 0.03), (0.0, 0.032)], ('MetalPlate', 'Hazard')[(k + s) % 2], seg=8)
for x in (0.33, 0.61, -0.33, -0.61):
    block(inside, (x, 0.84, 1.31), (0.12, 0.18, 0.03), steel, 0.01, turn(pitch=32))
    tube(inside, [(x, 0.80, 1.34), (x, 0.76, 1.50)], 0.014, dark, 5)

screen = Part('Tela')
for k in range(3): block(screen, on(-0.06 + k * 0.06, 0.012, slab - 0.029), (0.0035, 0.15, 0.003), 'Electric', 0, face, smooth=False)
for k in range(3): block(screen, on(0, -0.043 + k * 0.055, slab - 0.029), (0.17, 0.0035, 0.003), 'Electric', 0, face, smooth=False)
lathe(screen, on(0.022, 0.03, slab - 0.028), [(0.013, 0), (0.013, 0.005), (0.0, 0.007)], 'Neon', out, 6)

lamps = Part('Lanternas')
lathe(lamps, Vector((0, lamp_y - 0.03, lamp_z)) - aim * 0.09, [(0.108, 0.135), (0.07, 0.155), (0.0, 0.165)], 'Flash', aim, 14)


def lamp(name, at, color, axis):
    part = Part(name)
    lathe(part, at, [(0.045, 0), (0.045, 0.02), (0.03, 0.05), (0.0, 0.06)], color, axis, 8)
    return part.build()


stick = Part('Manche', (0.47, 0.76, 1.08))
tube(stick, curve([(0.47, 0.74, 1.08), (0.47, 0.95, 1.08), (0.50, 1.13, 0.96), (0.52, 1.25, 0.905)], 4), 0.02, steel, 6)
tube(stick, [(0.517, 1.20, 0.92), (0.523, 1.35, 0.90)], [0.034, 0.03], 'Black', 8)
lathe(stick, (0.523, 1.35, 0.90), [(0.032, 0), (0.036, 0.02), (0.02, 0.045), (0.0, 0.05)], 'Black', seg=8)
block(stick, (0.523, 1.365, 0.87), (0.022, 0.02, 0.02), 'Red', 0.005)
lathe(stick, (0.47, 0.72, 1.08), [(0.075, 0), (0.05, 0.045), (0.025, 0.07)], 'Rubber', seg=10)
lever = Part('Coletivo', (0.15, 0.86, 0.42))
tube(lever, [(0.15, 0.84, 0.40), (0.15, 1.15, 0.77)], 0.02, steel, 6)
tube(lever, [(0.15, 1.13, 0.745), (0.15, 1.24, 0.90)], 0.032, 'Black', 8)
block(lever, (0.15, 1.275, 0.935), (0.06, 0.05, 0.07), 'MetalPlateDark', 0.012, turn(pitch=-55))
needle = Part('Ponteiro')
block(needle, (0, 0.026, 0), (0.013, 0.09, 0.005), 'Red', 0, smooth=False)
lathe(needle, (0, 0, 0.004), [(0.014, 0), (0.014, 0.008), (0.0, 0.01)], 'MetalPlate', (0, 0, -1), 8)

hub = Part('Rotor', (0, rotor_y, rotor_z))
base = hood_y(0, rotor_z)
lathe(hub, (0, base, rotor_z), [(0.06, 0), (0.06, rotor_y - base + 0.04)], steel, seg=10)
lathe(hub, (0, base + 0.16, rotor_z), [(0.06, 0), (0.17, 0.01), (0.17, 0.045), (0.06, 0.06)], dark, seg=14)
lathe(hub, (0, rotor_y - 0.07, rotor_z), [(0.0, 0), (0.13, 0.0), (0.19, 0.035), (0.19, 0.1), (0.13, 0.135), (0.1, 0.17), (0.0, 0.2)], dark, seg=16)
for k in range(4):
    a = math.radians(k * 90)
    d = Vector((math.sin(a), 0, math.cos(a)))
    side = Vector((math.cos(a), 0, -math.sin(a)))
    c = Vector((0, 0, rotor_z))
    tube(hub, [c + d * 0.15 + side * 0.07 + Vector((0, base + 0.19, 0)), c + d * 0.24 + side * 0.09 + Vector((0, rotor_y - 0.04, 0))], 0.014, steel, 5)
blade = Part('Pa', (0, rotor_y, rotor_z))
block(blade, (0, rotor_y, rotor_z + 0.33), (0.12, 0.075, 0.34), steel, 0.02)
block(blade, (0, rotor_y, rotor_z + 0.52), (0.17, 0.055, 0.2), dark, 0.018)
for s in (-1, 1): lathe(blade, (s * 0.05, rotor_y + 0.03, rotor_z + 0.52), [(0.018, 0), (0.018, 0.016), (0.0, 0.018)], pale, seg=6)
reach = 4.15
wing(blade, [((0, rotor_y, rotor_z + r), chord, thick, (math.cos(math.radians(tw)), math.sin(math.radians(tw)), 0), (0, 1, 0)) for r, chord, thick, tw in ((0.56, 0.15, 0.045, -9), (0.78, 0.27, 0.046, -8), (2.2, 0.27, 0.042, -5), (reach - 0.52, 0.27, 0.038, -3), (reach - 0.34, 0.27, 0.038, -3), (reach - 0.05, 0.27, 0.034, -2), (reach, 0.17, 0.02, -2))], 'CharLens', {3: 'White', 4: 'Hazard', 5: 'Hazard'})
tail_at = (-0.26, 2.66, -5.02)
tail = Part('RotorCauda', tail_at)
lathe(tail, (-0.22, 2.66, -5.02), [(0.045, 0), (0.045, 0.08), (0.075, 0.09), (0.075, 0.13), (0.0, 0.16)], steel, (-1, 0, 0), 10)
for k in range(3):
    a = math.radians(k * 120)
    d = Vector((0, math.cos(a), math.sin(a)))
    s = Vector((0, -math.sin(a), math.cos(a)))
    ahead = (s * 0.97 + Vector((-0.24, 0, 0))).normalized()
    c = Vector((-0.32, 2.66, -5.02))
    tube(tail, [c + d * 0.04, c + d * 0.2], 0.026, dark, 6)
    wing(tail, [(c + d * r, chord, 0.024, ahead, (1, 0, 0)) for r, chord in ((0.15, 0.09), (0.22, 0.145), (0.52, 0.145), (0.62, 0.145), (0.76, 0.145), (0.79, 0.1))], 'CharLens', {2: 'White', 3: 'Red', 4: 'Red'})


def blob(part, center, size, color, rot=None, power=2.0, seg=14, rows=9, squash=None):
    bm = bmesh.new()
    rot = rot or Matrix.Identity(3)
    grid = []
    for a in range(rows + 1):
        lat = math.pi * a / rows - math.pi / 2
        ring = []
        for b in range(seg):
            lon = 2 * math.pi * b / seg
            v = Vector((math.cos(lat) * math.sin(lon), math.sin(lat), math.cos(lat) * math.cos(lon)))
            v = Vector([math.copysign(abs(c) ** (2 / power), c) for c in v])
            v = Vector((v.x * size[0] / 2, v.y * size[1] / 2, v.z * size[2] / 2))
            if squash: v = squash(v)
            ring.append(bm.verts.new(P(*(Vector(center) + rot @ v))))
        grid.append(ring)
    for a in range(rows):
        for b in range(seg): bm.faces.new((grid[a][b], grid[a][(b + 1) % seg], grid[a + 1][(b + 1) % seg], grid[a + 1][b]))
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0004)
    part.absorb(closed(bm), [color], angle=70)


pet_at = Vector((-0.16, 1.508 + 0.13 * 0.16 + 0.045, 1.60))
fur, belly, dusk = 'WoodLight', 'PlankLight', 'BarkDark'
pet = Part('Capivara', pet_at)
lathe(pet, pet_at - Vector((0, 0.004, 0)), [(0.056, 0), (0.056, 0.008), (0.05, 0.013), (0.0, 0.013)], 'ClothNavy', seg=16)
lean_back = turn(pitch=-34)
blob(pet, pet_at + Vector((0, 0.052, 0.004)), (0.082, 0.088, 0.1), fur, lean_back, 2.3)
blob(pet, pet_at + Vector((0, 0.05, -0.022)), (0.058, 0.066, 0.066), belly, lean_back, 2.2)
for s in (-1, 1):
    blob(pet, pet_at + Vector((s * 0.036, 0.026, -0.026)), (0.03, 0.03, 0.052), fur, None, 2.2, 10, 7)
    blob(pet, pet_at + Vector((s * 0.036, 0.018, -0.053)), (0.024, 0.014, 0.022), dusk, None, 2.4, 8, 6)
    blob(pet, pet_at + Vector((s * 0.026, 0.056, -0.042)), (0.018, 0.044, 0.02), fur, turn(pitch=-16), 2.2, 8, 7)
    blob(pet, pet_at + Vector((s * 0.026, 0.037, -0.05)), (0.018, 0.012, 0.018), dusk, None, 2.4, 8, 6)
nod_at = pet_at + Vector((0, 0.088, 0.0))
nod = Part('CapivaraCabeca', nod_at)
blob(nod, nod_at + Vector((0, 0.026, -0.006)), (0.06, 0.056, 0.07), fur, None, 2.5)
blob(nod, nod_at + Vector((0, 0.017, -0.044)), (0.046, 0.042, 0.05), fur, None, 3.0)
block(nod, nod_at + Vector((0, 0.027, -0.0665)), (0.032, 0.017, 0.008), dusk, 0.004)
for s in (-1, 1):
    blob(nod, nod_at + Vector((s * 0.0285, 0.036, -0.022)), (0.008, 0.01, 0.01), 'EyeBlack', None, 2.0, 8, 6)
    blob(nod, nod_at + Vector((s * 0.0305, 0.038, -0.025)), (0.004, 0.004, 0.004), 'White', None, 2.0, 6, 4)
    blob(nod, nod_at + Vector((s * 0.022, 0.054, 0.012)), (0.016, 0.014, 0.009), dusk, None, 2.2, 8, 6)
    blob(nod, nod_at + Vector((s * 0.007, 0.028, -0.0705)), (0.005, 0.006, 0.004), 'EyeBlack', None, 2.0, 6, 4)
lathe(nod, nod_at + Vector((0, 0.056, 0.0)), [(0.0, 0), (0.017, 0.0), (0.0185, 0.004), (0.017, 0.012), (0.0, 0.014)], 'ClothOrange', seg=12)
lathe(nod, nod_at + Vector((0, 0.069, 0.0)), [(0.0025, 0), (0.0025, 0.006), (0.0, 0.007)], 'LeafMid', seg=6)


def glint(start, end, width, along, cuts=8):
    bm = bmesh.new()
    a, b = Vector(start), Vector(end)
    rows = []
    for k in range(cuts + 1):
        spot = a + (b - a) * (k / cuts)
        row = []
        for s in (-0.5, 0.5):
            if along == 'z': hit = skin.ray_cast(P(spot.x + s * width, spot.y, 5), P(0, 0, -1))
            else: hit = skin.ray_cast(P(along * 5, spot.y, spot.x + s * width), P(-along, 0, 0))
            row.append(bm.verts.new(hit[0] + hit[1] * 0.004))
        rows.append(row)
    for a, b in zip(rows, rows[1:]): bm.faces.new((a[0], a[1], b[1], b[0]))
    bm.normal_update()
    panel.absorb(bm, ['White'], angle=80)


for s in (-1, 1):
    glint((s * 0.60 - 0.13, 1.80, 0), (s * 0.60 + 0.17, 2.26, 0), 0.10, 'z')
    glint((s * 0.60 - 0.01, 1.80, 0), (s * 0.60 + 0.27, 2.22, 0), 0.035, 'z')
    glint((0.60, 1.68, 0), (0.75, 1.99, 0), 0.085, s)
    glint((0.70, 1.68, 0), (0.84, 1.97, 0), 0.03, s)


def lettering(text, sign, z, y, height, color):
    data = bpy.data.curves.new('texto', 'FONT')
    data.body = text
    data.size = height * 1.4
    data.align_x, data.align_y = 'CENTER', 'CENTER'
    data.resolution_u = 2
    data.offset = height * 0.03
    obj = bpy.data.objects.new('texto', data)
    bpy.context.scene.collection.objects.link(obj)
    mesh = bpy.data.meshes.new_from_object(obj.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bpy.data.objects.remove(obj)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    for _ in range(3):
        bmesh.ops.subdivide_edges(bm, edges=[e for e in bm.edges if e.calc_length() > 0.05], cuts=1)
        bmesh.ops.triangulate(bm, faces=bm.faces)
    for v in bm.verts:
        along, up = v.co.x, v.co.y
        zz = z + along * (1 if sign > 0 else -1)
        yy = y + up
        v.co = P(side_x(yy, zz, sign, 0.009), yy, zz)
    bm.normal_update()
    if sum(U(f.normal).x for f in bm.faces) * sign < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    body.absorb(bm, [color], angle=60)


for sign in (-1, 1): lettering('PT-ILH', sign, -2.92, 2.29, 0.17, 'White')

parts = [body.build(), inside.build(), panel.build(), lamps.build(), screen.build(), horizon.build(), pet.build(), nod.build(), stick.build(), lever.build(), needle.build(), hub.build(), blade.build(), tail.build()]
parts.append(lamp('LuzEsquerda', (-1.07, 2.44, -3.86), 'Red', (-1, 0, 0)))
parts.append(lamp('LuzDireita', (1.07, 2.44, -3.86), 'LeafLight', (1, 0, 0)))
parts.append(lamp('LuzCauda', (0, 3.12, -5.50), 'White', (0, 0, -1)))
parts.append(lamp('LuzTopo', (0, hood_y(0, -1.28) - 0.01, -1.28), 'Red', (0, 1, 0)))
for name, (x, y, r) in gauges.items():
    for s, side in ((1, 'D'), (-1, 'E')): parts.append(empty('Mostrador' + name + side, on(s * x, y, slab - 0.03)))
for s, side in ((1, 'D'), (-1, 'E')): parts.append(empty('MostradorHorizonte' + side, on(s * 0.49, 0.012, slab + 0.042)))
hips = [(0.47, 1.10, front_z), (-0.47, 1.10, front_z), (0.47, 1.12, back_z), (-0.47, 1.12, back_z)]
for i, at in enumerate(hips):
    parts.append(empty('Banco%d' % i, at))
    for side, letter in ((-1, 'E'), (1, 'D')): parts.append(empty('Banco%dPe%s' % (i, letter), (at[0] + side * 0.14, 0.83 if i < 2 else 0.81, at[2] + (0.60 if i < 2 else 0.52))))
    parts.append(empty('Banco%dPorta' % i, (1.72 if at[0] > 0 else -1.72, 0.05, 0.62 if i < 2 else -0.42)))
parts.append(empty('MaoDireita', (0.52, 1.29, 0.905)))
parts.append(empty('MaoEsquerda', (0.15, 1.19, 0.83)))
for name, sign in (('EscapeE', -1), ('EscapeD', 1)): parts.append(empty(name, (sign * 0.62, 2.95, -1.76)))
parts.append(empty('Farol', Vector((0, lamp_y - 0.03, lamp_z)) + aim * 0.1))

if 'exporta' in args: export('HELI/helicoptero', parts)
for obj in parts:
    if obj.type == 'MESH': print(obj.name, len(obj.data.vertices), 'v', sum(len(p.vertices) - 2 for p in obj.data.polygons), 't')

if 'fotos' in args:
    needle_obj = bpy.data.objects['Ponteiro']
    needle_obj.hide_render = True
    for name, (x, y, r) in gauges.items():
        copy = needle_obj.copy()
        copy.hide_render = False
        copy.location = P(*on(x, y, slab - 0.03))
        copy.rotation_euler = (math.radians(-30), 0, 0)
        bpy.context.scene.collection.objects.link(copy)
    blade_obj = bpy.data.objects['Pa']
    for k in range(4):
        copy = blade_obj.copy()
        copy.rotation_euler = (0, 0, math.radians(k * 90 + 28))
        bpy.context.scene.collection.objects.link(copy)
    blade_obj.hide_render = True
    bpy.data.objects['Rotor'].rotation_euler = (0, 0, math.radians(28))
    pane = bpy.data.materials['Glass']
    shader = next(n for n in pane.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Alpha'].default_value = 0.22
    pane.surface_render_method = 'BLENDED'
    dress = next((a[4:] for a in args if a.startswith('cor=')), '')
    looks = {'azul': {'ClothRed': 'ClothBlue', 'RoofRed': 'ClothNavy', 'ClothNavy': 'ClothYellow'}, 'oliva': {'ClothRed': 'ClothOlive', 'RoofRed': 'ClothOlive', 'ClothNavy': 'ClothBlack', 'White': 'ClothKhaki'}}
    if dress in looks:
        coat = bpy.data.objects['Corpo'].data.materials
        for i in range(len(coat)):
            if coat[i].name in looks[dress]: coat[i] = swatch(looks[dress][coat[i].name])
    out = os.path.join(shots, 'modelo' + dress)
    os.makedirs(out, exist_ok=True)
    which = [a for a in args if a.isdigit()] or ['0', '1', '2', '3', '4', '5', '6', '7']
    views = [((5.2, 2.6, 6.2), (0, 1.75, -0.9), 50), ((-6.6, 2.3, -0.4), (0, 1.8, -1.2), 62), ((-5.0, 3.6, -7.6), (0, 1.8, -1.2), 50), ((0, 2.1, 7.6), (0, 1.7, 0), 42), ((0.47, 1.86, 0.65), (0.47, 1.70, 2.0), 108), ((-3.2, 1.9, -0.6), (0, 1.4, -0.3), 60), ((3.0, 5.2, 1.6), (0, 2.8, -0.8), 55), ((0.2, 2.1, -0.75), (0.1, 1.5, 1.6), 90), ((0.6, 1.9, 3.6), (0, 1.1, 2.2), 42), ((-1.6, 2.9, -6.6), (0, 2.4, -4.9), 42), ((0.47, 1.86, 0.65), (0.45, 1.36, 1.5), 60), ((2.4, 3.6, 2.2), (0.3, 2.5, 0.3), 45), ((0.0, 5.2, -11.3), (0, 2.1, 0), 75), ((3.4, 4.4, -5.0), (0, 2.4, -1.6), 50), ((-2.0, 0.9, -3.8), (-0.3, 1.4, -1.2), 60), ((4.2, 1.2, 3.4), (0.2, 1.2, 0.6), 55), ((0.12, 1.78, 1.18), (-0.15, 1.63, 1.6), 38), ((-0.62, 1.70, 1.25), (-0.15, 1.63, 1.6), 38)]
    for i in which: shoot(os.path.join(out, 'v%s.png' % i), *views[int(i)])
