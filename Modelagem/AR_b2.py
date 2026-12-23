from AR_kit import *

reset()
skin_tone, edge_tone, dark_tone, line_tone = 'LeadGray', 'MetalDark', 'CharLens', 'MetalDark'
base_y = 1.62
half_span = 11.0


def lead_z(x): return 4.4 - 0.65 * x


zigzag = [(0.0, -4.55), (1.95, -3.28), (3.95, -4.58), (6.6, -2.86), (10.25, -5.23)]


def trail_z(x):
    for (a, za), (b, zb) in zip(zigzag, zigzag[1:]):
        if x <= b: return za + (zb - za) * (x - a) / (b - a)
    t = (x - 10.25) / (half_span - 10.25)
    return -5.23 + (lead_z(half_span) + 5.23 - 0.25) * t


def bump(d, width): return math.exp(-(d / width) ** 2)


def smooth(a, b, t):
    t = min(1, max(0, (t - a) / (b - a)))
    return t * t * (3 - 2 * t)


def thick_top(x, z):
    a, b = lead_z(x), trail_z(x)
    t = (a - z) / max(0.05, a - b)
    shell = math.sin(math.pi * min(1, max(0, t)) ** 0.62) ** 0.75 if 0 < t < 1 else 0
    span = 0.50 * bump(x, 3.4) + 0.24 * bump(x, 7.5) + 0.07
    return shell * span


def thick_low(x, z):
    a, b = lead_z(x), trail_z(x)
    t = (a - z) / max(0.05, a - b)
    shell = math.sin(math.pi * min(1, max(0, t)) ** 0.7) ** 0.6 if 0 < t < 1 else 0
    return shell * (0.40 * bump(x, 3.6) + 0.13 * bump(x, 8.0) + 0.04)


xs = [0, 0.35, 0.7, 1.05, 1.4, 1.95, 2.45, 2.95, 3.45, 3.95, 4.5, 5.2, 5.9, 6.6, 7.5, 8.4, 9.3, 10.25, 10.65, half_span]
ts = [0, 0.012, 0.045, 0.1, 0.17, 0.25, 0.34, 0.43, 0.52, 0.61, 0.70, 0.79, 0.88, 0.95, 1.0]
body, inside, glass, screen = Part('Corpo'), Part('Interior'), Part('Vidro'), Part('Tela')


def sheet(top):
    bm = bmesh.new()
    grid = {}
    for sx in (-1, 1):
        for i, x in enumerate(xs):
            for k, t in enumerate(ts):
                a, b = lead_z(x), trail_z(x)
                z = a + (b - a) * t
                y = base_y + (thick_top(x, z) if top else -thick_low(x, z))
                if (sx * i, k) not in grid: grid[(sx * i, k)] = bm.verts.new(P(sx * x, y, z))
    names = [skin_tone, edge_tone, 'SlateDark']
    order = list(range(-len(xs) + 1, len(xs)))
    for a, b in zip(order, order[1:]):
        for k in range(len(ts) - 1):
            middle = abs((xs[abs(a)] + xs[abs(b)]) / 2)
            z = (lead_z(middle) + (trail_z(middle) - lead_z(middle)) * (ts[k] + ts[k + 1]) / 2)
            if top and middle < 0.7 and 0.5 < z < 2.7: continue
            face = bm.faces.new((grid[(a, k)], grid[(b, k)], grid[(b, k + 1)], grid[(a, k + 1)]))
            face.material_index = 1 if ts[k] < 0.045 or ts[k + 1] > 0.955 else 0
    bm.normal_update()
    if sum(U(f.normal).y * f.calc_area() for f in bm.faces) * (1 if top else -1) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    body.absorb(bm, names, angle=24)


sheet(True)
sheet(False)
S = shape_ring
low = base_y - 0.1
rings = [
    S(4.0, 0.22, base_y + 0.12, base_y, low, 2, 2), S(3.6, 0.55, base_y + 0.40, base_y + 0.05, low, 2, 2), S(3.15, 0.86, base_y + 0.70, base_y + 0.12, low, 2.2, 2),
    S(2.95, 0.94, base_y + 0.86, base_y + 0.16, low, 2.3, 2, (0.70, base_y + 0.80, base_y + 0.95)), S(2.35, 1.05, base_y + 1.05, base_y + 0.2, low, 2.4, 2, (0.86, base_y + 0.86, base_y + 1.40)),
    S(1.85, 1.1, base_y + 1.15, base_y + 0.2, low, 2.4, 2, (0.88, base_y + 0.90, base_y + 1.58)), S(1.55, 1.13, base_y + 1.62, base_y + 0.2, low, 2.2, 2), S(1.1, 1.15, base_y + 1.63, base_y + 0.2, low, 2.2, 2),
    S(0.3, 1.12, base_y + 1.52, base_y + 0.2, low, 2.2, 2), S(-0.8, 0.98, base_y + 1.18, base_y + 0.15, low, 2.2, 2), S(-2.0, 0.76, base_y + 0.76, base_y + 0.08, low, 2.1, 2), S(-3.1, 0.46, base_y + 0.36, base_y + 0.02, low, 2, 2), S(-3.9, 0.2, base_y + 0.13, base_y, low, 2, 2)]


def zones(tag):
    i, j = tag
    return 'vidro' if i in (3, 4) and j <= 2 else skin_tone


hull = Hull(rings, zones, 2, [(3, 5, 3)])
hull.inset('vidro', 0.04, 'ClothBlack', 0.004)
skin = lambda n, c: n != 'vidro'
hull.emit(body, lambda n, c: skin(n, c) and c.y > base_y + 0.03, angle=30)
hull.emit(glass, lambda n, c: n == 'vidro', 'Glass')
hull.emit(inside, lambda n, c: skin(n, c) and 0.55 < c.z < 3.45 and c.y > base_y + 0.02, 'StoneBlockDark', 0.05, True)
hull.rim(inside, skin, 'Rubber', 0.055)
floor_y = 1.52
bm = bmesh.new()
spots = [(-1.02, 3.1), (1.02, 3.1), (1.12, 0.62), (-1.12, 0.62)]
for a, b in zip(spots, spots[1:] + spots[:1]):
    bm.faces.new([bm.verts.new(P(a[0], floor_y, a[1])), bm.verts.new(P(b[0], floor_y, b[1])), bm.verts.new(P(b[0], floor_y + 0.62, b[1])), bm.verts.new(P(a[0], floor_y + 0.62, a[1]))])
base = bm.faces.new([bm.verts.new(P(x, floor_y, z)) for x, z in spots])
bm.normal_update()
for f in bm.faces:
    c, n = U(f.calc_center_median()), U(f.normal)
    if n.dot(Vector((0, 2.2, 1.9)) - c) < 0: f.normal_flip()
inside.absorb(bm, ['MetalPlateDark'])
hull.wall(inside, 0.72, 'MetalPlateDark', True, floor_y, 0.05, base_y + 0.6)
seats = [(-0.42, 1.90, 1.52), (0.42, 1.90, 1.52)]
for x in (-0.44, 0, 0.44): hull.ribbon(body, [(x * (1 - k * 0.018), 2.4 + k * 0.08, 3.05 - k * 0.12) for k in range(0, 12)], 0.05, 'ClothBlack', 0.012)
for x, y, z in seats: lounge(inside, x, y, z, 0.48, 0.74, 'ClothBlack')
for s in (-1, 1): desk(inside, screen, s * 0.42, 2.12, 2.62, 0.74, glassy=None)
block(inside, (0, 1.86, 1.98), (0.2, 0.2, 1.0), 'MetalPlateDark', 0.03)
for k in range(4): block(inside, (0, 1.968, 1.62 + k * 0.17), (0.12, 0.02, 0.1), ('Hazard', 'MetalPlate', 'Red', 'MetalPlate')[k], 0.004)

for s in (-1, 1):
    def hump(z, w, top, s=s, x=2.45):
        ring = []
        for k in range(9):
            a = math.pi * k / 8
            ring.append((s * x - math.cos(a) * w, base_y - 0.02 + (top + 0.02) * math.sin(a) ** 0.62, z))
        return ring + [(s * x + w * 0.5, base_y - 0.04, z), (s * x - w * 0.5, base_y - 0.04, z)]

    rows = [hump(1.72, 0.92, 0.80), hump(1.5, 0.98, 0.86), hump(0.6, 1.04, 0.92), hump(-0.6, 1.0, 0.82), hump(-1.7, 0.92, 0.60), hump(-2.55, 0.82, 0.30)]
    jag = [0, 0.28, 0.02, 0.28, 0, 0.28, 0.02, 0.28, 0, 0, 0]
    rows[0] = [(x, y, z - j) for (x, y, z), j in zip(rows[0], jag)]
    rows[1] = [(x, y, z - j) for (x, y, z), j in zip(rows[1], jag)]
    scoop(body, rows, skin_tone, edge_tone, deep=0.8, wall=0.05, angle=30)
whole = BVHTree.FromBMesh(body.bm)


def strip(x0, z0, x1, z1, width=0.022, tone=line_tone, up=True, steps=12, lift=0.004):
    bm = bmesh.new()
    a, b = Vector((x0, 0, z0)), Vector((x1, 0, z1))
    side = Vector(((b - a).z, 0, -(b - a).x)).normalized() * width / 2
    rows = []
    for k in range(steps + 1):
        p = a.lerp(b, k / steps)
        row = []
        for q in (p - side, p + side):
            hit = whole.ray_cast(P(q.x, 8 if up else -5, q.z), Vector((0, 0, -1 if up else 1)))
            if hit[0] is None: break
            row.append(bm.verts.new(P(q.x, U(hit[0]).y + (lift if up else -lift), q.z)))
        rows.append(row if len(row) == 2 else None)
    for a, b in zip(rows, rows[1:]):
        if a and b: bm.faces.new((a[0], a[1], b[1], b[0]))
    bm.normal_update()
    if sum(U(f.normal).y for f in bm.faces) * (1 if up else -1) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    body.absorb(bm, [tone], angle=70)


def sheet_decal(outline, tone, lift):
    bm = bmesh.new()
    bm.faces.new([bm.verts.new((u, v, 0)) for u, v in outline])
    bmesh.ops.triangulate(bm, faces=bm.faces)
    for _ in range(4):
        bmesh.ops.subdivide_edges(bm, edges=[e for e in bm.edges if e.calc_length() > 0.16], cuts=1)
        bmesh.ops.triangulate(bm, faces=bm.faces)
    for v in bm.verts:
        hit = whole.ray_cast(P(v.co.x, 8, v.co.y), Vector((0, 0, -1)))
        v.co = P(v.co.x, U(hit[0]).y + lift, v.co.y)
    bm.normal_update()
    if sum(U(f.normal).y for f in bm.faces) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    body.absorb(bm, [tone], angle=70)


for s in (-1, 1):
    sheet_decal([(s * 2.45 - 0.70, -2.25), (s * 2.45 + 0.70, -2.25), (s * 2.45 + 0.62, -2.9), (s * 2.45 + (0.42 if s > 0 else 0.2), -3.45), (s * 2.45 - (0.2 if s > 0 else 0.42), -3.45), (s * 2.45 - 0.62, -2.9)], edge_tone, 0.006)
    sheet_decal([(s * 2.45 - 0.58, -2.36), (s * 2.45 + 0.58, -2.36), (s * 2.45 + 0.50, -2.86), (s * 2.45 + (0.32 if s > 0 else 0.14), -3.3), (s * 2.45 - (0.14 if s > 0 else 0.32), -3.3), (s * 2.45 - 0.50, -2.86)], 'Soot', 0.012)

for s in (-1, 1):
    strip(s * 1.5, 2.6, s * 9.6, -2.66, up=True)
    strip(s * 3.95, 0.9, s * 3.95, -4.2)
    strip(s * 6.6, -0.45, s * 6.6, -2.7)
    strip(s * 9.3, -2.2, s * 9.3, -4.3)
    strip(s * 4.1, -3.75, s * 6.5, -2.2, 0.026)
    strip(s * 6.75, -2.35, s * 10.0, -4.45, 0.026)
    strip(s * 3.95, 0.9, s * 3.95, -4.2, up=False)
    strip(s * 6.6, -0.45, s * 6.6, -2.7, up=False)
    for x0, z0, x1, z1 in ((0.98, 1.1, 0.98, -2.6), (0.98, -2.6, 0.04, -2.6), (0.98, 1.1, 0.04, 1.1)): strip(s * x0, z0, s * x1, z1, up=False)
    ring = [(s * 5.4 + math.cos(2 * math.pi * k / 18), math.sin(2 * math.pi * k / 18)) for k in range(18)]
    for size, tone, lift in ((0.42, 'SlateRock', 0.006), (0.29, skin_tone, 0.010), (0.17, 'SlateRock', 0.014)):
        bm = bmesh.new()
        spots = []
        for k in range(18):
            x, z = s * 5.35 + math.cos(2 * math.pi * k / 18) * size, -1.35 + math.sin(2 * math.pi * k / 18) * size
            hit = whole.ray_cast(P(x, 8, z), Vector((0, 0, -1)))
            spots.append(bm.verts.new(P(x, U(hit[0]).y + lift, z)))
        bm.faces.new(spots)
        bm.normal_update()
        if U(next(iter(bm.faces)).normal).y < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
        body.absorb(bm, [tone], angle=70)

doors = []
belly = lambda x, z: base_y - thick_low(abs(x), z)
for s, name in ((-1, 'PortaBombaE'), (1, 'PortaBombaD')):
    door = Part(name, (s * 0.92, belly(0.92, -0.8) - 0.01, -0.8))
    plate(door, [(s * 0.03, 0.95), (s * 0.90, 0.95), (s * 0.90, -2.45), (s * 0.03, -2.45)], 0.025, edge_tone, lambda v: Vector((v.x, belly(v.x, v.y) - 0.014 + v.z, v.y)), 0.006)
    doors.append(door)
made = {}
for s in (-1, 1):
    flap = Part('FlapE' if s < 0 else 'FlapD', (s * 8.4, base_y, -3.55))
front = leg('TremF', (0, belly(0, 2.5) + 0.1, 2.5), (0, 0.28, 2.6), 0.28, 0.14, skin_tone, True, ((0.32, belly(0.32, 2.35) - 0.16, 2.35), (0.03, 0.4, 0.9), None), (0, belly(0, 1.8) + 0.08, 1.8))
rear = [leg('TremE' if s < 0 else 'TremD', (s * 2.45, belly(2.45, -0.5) + 0.1, -0.5), (s * 2.45, 0.34, -0.6), 0.34, 0.2, skin_tone, True, ((s * 2.95, belly(2.95, -0.5) - 0.2, -0.5), (0.03, 0.5, 1.2), None), (s * 2.45, belly(2.45, 0.2) + 0.08, 0.2)) for s in (-1, 1)]
parts = [body.build(), inside.build(), glass.build(), screen.build(), front] + rear + [d.build() for d in doors]
parts += [handle('Manche', (-0.42, 1.54, 2.1), tall=0.56), handle('Manete', (-0.06, 1.95, 2.1), tall=0.16)]
parts += [lamp('LuzEsquerda', (-10.9, base_y, -3.1), 'Red', (-1, 0, 0.4)), lamp('LuzDireita', (10.9, base_y, -3.1), 'LeafLight', (1, 0, 0.4)), lamp('LuzCauda', (0, base_y, -4.52), 'White', (0, 0, -1)), lamp('LuzTopo', (0, hull.top_y(0, 0.0) - 0.01, 0.0), 'Red', (0, 1, 0))]
for i, (x, y, z) in enumerate(seats):
    parts += [empty('Banco%d' % i, (x, y, z)), empty('Banco%dPeE' % i, (x - 0.14, 1.62, z + 0.6)), empty('Banco%dPeD' % i, (x + 0.14, 1.62, z + 0.6)), empty('Banco%dPorta' % i, (-1.4 if x < 0 else 1.4, 0.05, 4.6))]
parts += [empty('MaoDireita', (-0.42, 2.1, 2.1)), empty('MaoEsquerda', (-0.06, 2.12, 2.1))]
parts += [empty('Trem0', (0, 0, 2.6)), empty('Trem1', (-2.45, 0, -0.6)), empty('Trem2', (2.45, 0, -0.6)), empty('Farol', (0, 1.2, 2.9)), empty('Fumaca', (0, 2.6, -1.2))]
parts += [empty('Carga%d' % i, ((-0.45, 0.45)[i % 2], 1.36, 0.1 - (i // 2) * 1.55)) for i in range(4)]
report(parts)
if 'exporta' in args: export('AR/b2', parts)
if 'fotos' in args:
    views = {'a': ((9.5, 6.5, 13.5), (0, 1.4, 0), 50), 'b': ((-15, 2.6, 2.0), (0, 1.6, -0.5), 55), 'c': ((-9.5, 8.0, -13.5), (0, 1.2, -0.6), 46), 'd': ((0, 2.4, 19), (0, 1.8, 0), 46), 'e': ((0.01, 25, -0.4), (0, 1.0, -0.5), 46), 'f': ((3.4, 4.2, 5.8), (0, 2.4, 1.4), 45), 'g': ((-0.42, 2.56, 1.75), (-0.42, 2.38, 5), 88), 'h': ((-3.4, 0.7, 8.4), (0, 1.6, 0), 60), 'i': ((-6.5, 0.4, -6.5), (0, 1.5, 0.5), 66)}
    pose(views, 'b2', [a for a in args if a in views])
