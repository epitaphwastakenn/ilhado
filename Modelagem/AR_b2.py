from AR_kit import *

reset()
skin_tone, edge_tone, dark_tone, line_tone = 'LeadGray', 'MetalDark', 'CharLens', 'MetalDark'
base_y = 1.42
half_span = 11.0
small = 0.62
flatter = 0.88
engine = 1.78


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
            if top and middle * small < 0.8 and -0.35 < z * small < 1.62: continue
            face = bm.faces.new((grid[(a, k)], grid[(b, k)], grid[(b, k + 1)], grid[(a, k + 1)]))
            face.material_index = 1 if ts[k] < 0.045 or ts[k + 1] > 0.955 else 0
    for vertex in bm.verts:
        x, y, z = U(vertex.co)
        vertex.co = P(x * small, base_y + (y - base_y) * flatter, z * small)
    bm.normal_update()
    if sum(U(f.normal).y * f.calc_area() for f in bm.faces) * (1 if top else -1) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    body.absorb(bm, names, angle=24)


sheet(True)
sheet(False)
S = shape_ring
low = base_y - 0.1
rings = [
    S(2.48, 0.1, base_y + 0.14, base_y + 0.02, low, 2, 2), S(2.32, 0.3, base_y + 0.32, base_y + 0.08, low, 2, 2), S(2.14, 0.58, base_y + 0.52, base_y + 0.13, low, 2.1, 2),
    S(1.96, 0.82, base_y + 0.68, base_y + 0.15, low, 2.3, 2, (0.72, base_y + 0.63, base_y + 0.76)), S(1.4, 1.1, base_y + 0.84, base_y + 0.16, low, 2.4, 2, (0.86, base_y + 0.68, base_y + 1.13)),
    S(0.9, 1.18, base_y + 0.92, base_y + 0.16, low, 2.4, 2, (0.88, base_y + 0.72, base_y + 1.27)), S(0.6, 1.2, base_y + 1.3, base_y + 0.16, low, 2.1, 2), S(0.2, 1.2, base_y + 1.3, base_y + 0.16, low, 2.1, 2),
    S(-0.4, 1.12, base_y + 1.18, base_y + 0.16, low, 2.1, 2), S(-1.0, 0.94, base_y + 0.9, base_y + 0.13, low, 2.1, 2), S(-1.6, 0.68, base_y + 0.56, base_y + 0.07, low, 2.0, 2), S(-2.1, 0.4, base_y + 0.27, base_y + 0.02, low, 2, 2), S(-2.5, 0.17, base_y + 0.1, base_y, low, 2, 2)]


def zones(tag):
    i, j = tag
    return 'vidro' if i in (3, 4) and j <= 2 else skin_tone


hull = Hull(rings, zones, 2, [(3, 5, 3)])
hull.inset('vidro', 0.04, 'ClothBlack', 0.004)
skin = lambda n, c: n != 'vidro'
hull.emit(body, lambda n, c: skin(n, c) and c.y > base_y + 0.03, angle=30)
hull.emit(glass, lambda n, c: n == 'vidro', 'Glass')
hull.emit(inside, lambda n, c: skin(n, c) and -0.45 < c.z < 2.3 and c.y > base_y + 0.02, 'StoneBlockDark', 0.05, True)
hull.rim(inside, skin, 'Rubber', 0.055)
floor_y = base_y - 0.25
bm = bmesh.new()
spots = [(-0.7, 1.9), (0.7, 1.9), (0.98, 1.4), (1.04, 0.6), (1.02, -0.36), (-1.02, -0.36), (-1.04, 0.6), (-0.98, 1.4)]
for a, b in zip(spots, spots[1:] + spots[:1]):
    bm.faces.new([bm.verts.new(P(a[0], floor_y, a[1])), bm.verts.new(P(b[0], floor_y, b[1])), bm.verts.new(P(b[0], floor_y + 0.62, b[1])), bm.verts.new(P(a[0], floor_y + 0.62, a[1]))])
base = bm.faces.new([bm.verts.new(P(x, floor_y, z)) for x, z in spots])
bm.normal_update()
for f in bm.faces:
    c, n = U(f.calc_center_median()), U(f.normal)
    if n.dot(Vector((0, base_y + 0.4, 0.9)) - c) < 0: f.normal_flip()
inside.absorb(bm, ['MetalPlateDark'])
hull.wall(inside, -0.28, 'MetalPlateDark', True, floor_y, 0.05, base_y + 0.45)
seats = [(-0.42, base_y + 0.13, 0.56), (0.42, base_y + 0.13, 0.56)]
for x in (-0.44, 0, 0.44): hull.ribbon(body, [(x * (1 - k * 0.018), base_y + 0.62 + k * 0.066, 2.1 - k * 0.12) for k in range(0, 12)], 0.05, 'ClothBlack', 0.012)
for x, y, z in seats: lounge(inside, x, y, z, 0.48, 0.74, 'ClothBlack')
for s in (-1, 1): desk(inside, screen, s * 0.36, base_y + 0.33, 1.44, 0.66, glassy=None)
block(inside, (0, base_y + 0.09, 1.0), (0.2, 0.2, 1.0), 'MetalPlateDark', 0.03)
for k in range(4): block(inside, (0, base_y + 0.198, 0.64 + k * 0.17), (0.12, 0.02, 0.1), ('Hazard', 'MetalPlate', 'Red', 'MetalPlate')[k], 0.004)

for s in (-1, 1):
    def hump(z, w, top, s=s, x=engine):
        z, w, top = z * small, w * small, top * 0.8
        ring = []
        for k in range(9):
            a = math.pi * k / 8
            ring.append((s * x - math.cos(a) * w, base_y - 0.02 + (top + 0.02) * math.sin(a) ** 0.62, z))
        return ring + [(s * x + w * 0.5, base_y - 0.04, z), (s * x - w * 0.5, base_y - 0.04, z)]

    rows = [hump(1.72, 0.92, 0.80), hump(1.5, 0.98, 0.86), hump(0.6, 1.04, 0.92), hump(-0.6, 1.0, 0.82), hump(-1.7, 0.92, 0.60), hump(-2.55, 0.82, 0.30)]
    jag = [0, 0.18, 0.02, 0.18, 0, 0.18, 0.02, 0.18, 0, 0, 0]
    rows[0] = [(x, y, z - j) for (x, y, z), j in zip(rows[0], jag)]
    rows[1] = [(x, y, z - j) for (x, y, z), j in zip(rows[1], jag)]
    scoop(body, rows, skin_tone, edge_tone, deep=0.5, wall=0.04, angle=30)
whole = BVHTree.FromBMesh(body.bm)


def strip(x0, z0, x1, z1, width=0.022, tone=line_tone, up=True, steps=12, lift=0.004):
    bm = bmesh.new()
    a, b = Vector((x0, 0, z0)) * small, Vector((x1, 0, z1)) * small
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
    sheet_decal([(s * engine - 0.434, -1.395), (s * engine + 0.434, -1.395), (s * engine + 0.384, -1.798), (s * engine + (0.260 if s > 0 else 0.124), -2.139), (s * engine - (0.124 if s > 0 else 0.260), -2.139), (s * engine - 0.384, -1.798)], edge_tone, 0.006)
    sheet_decal([(s * engine - 0.360, -1.463), (s * engine + 0.360, -1.463), (s * engine + 0.310, -1.773), (s * engine + (0.198 if s > 0 else 0.087), -2.046), (s * engine - (0.087 if s > 0 else 0.198), -2.046), (s * engine - 0.310, -1.773)], 'Soot', 0.012)

for s in (-1, 1):
    strip(s * 4.6, 0.59, s * 9.6, -2.66, up=True)
    strip(s * 3.95, 0.9, s * 3.95, -4.2)
    strip(s * 6.6, -0.45, s * 6.6, -2.7)
    strip(s * 9.3, -2.2, s * 9.3, -4.3)
    strip(s * 4.1, -3.75, s * 6.5, -2.2, 0.026)
    strip(s * 6.75, -2.35, s * 10.0, -4.45, 0.026)
    strip(s * 3.95, 0.9, s * 3.95, -4.2, up=False)
    strip(s * 6.6, -0.45, s * 6.6, -2.7, up=False)
    for x0, z0, x1, z1 in ((0.98, 1.1, 0.98, -2.6), (0.98, -2.6, 0.04, -2.6), (0.98, 1.1, 0.04, 1.1)): strip(s * x0, z0, s * x1, z1, up=False)
    ring = [(s * 5.4 * small + math.cos(2 * math.pi * k / 18), math.sin(2 * math.pi * k / 18)) for k in range(18)]
    for size, tone, lift in ((0.42, 'SlateRock', 0.006), (0.29, skin_tone, 0.010), (0.17, 'SlateRock', 0.014)):
        bm = bmesh.new()
        spots = []
        for k in range(18):
            x, z = s * 5.35 * small + math.cos(2 * math.pi * k / 18) * size, -1.35 * small + math.sin(2 * math.pi * k / 18) * size
            hit = whole.ray_cast(P(x, 8, z), Vector((0, 0, -1)))
            spots.append(bm.verts.new(P(x, U(hit[0]).y + lift, z)))
        bm.faces.new(spots)
        bm.normal_update()
        if U(next(iter(bm.faces)).normal).y < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
        body.absorb(bm, [tone], angle=70)

doors = []
belly = lambda x, z: base_y - thick_low(abs(x) / small, z / small) * flatter
for s, name in ((-1, 'PortaBombaE'), (1, 'PortaBombaD')):
    door = Part(name, (s * 0.62, belly(0.62, -0.5) - 0.01, -0.5))
    bm = bmesh.new()
    rows = []
    for k in range(10):
        z = 0.6 - 2.12 * k / 9
        line = [(s * (0.02 + 0.145 * n), z) for n in range(5)]
        rows.append([[bm.verts.new(P(x, belly(x, z) + drop, z)) for x, z in line] for drop in (0.004, -0.022)])
    for a, b in zip(rows, rows[1:]):
        for side in (0, 1):
            for n in range(4): bm.faces.new((a[side][n], a[side][n + 1], b[side][n + 1], b[side][n]))
        for n in (0, 4): bm.faces.new((a[0][n], a[1][n], b[1][n], b[0][n]))
    for row in (rows[0], rows[-1]):
        for n in range(4): bm.faces.new((row[0][n], row[0][n + 1], row[1][n + 1], row[1][n]))
    door.absorb(closed(bm), [edge_tone], angle=40)
    doors.append(door)
made = {}
for s in (-1, 1):
    flap = Part('FlapE' if s < 0 else 'FlapD', (s * 8.4, base_y, -3.55))
front = leg('TremF', (0, belly(0, 1.5) + 0.1, 1.5), (0, 0.24, 1.58), 0.24, 0.12, skin_tone, True, ((0.28, belly(0.28, 1.4) - 0.14, 1.4), (0.03, 0.34, 0.66), None), (0, belly(0, 1.05) + 0.08, 1.05))
rear = [leg('TremE' if s < 0 else 'TremD', (s * 1.62, belly(1.62, -0.45) + 0.1, -0.45), (s * 1.62, 0.29, -0.52), 0.29, 0.17, skin_tone, True, ((s * 2.02, belly(2.02, -0.45) - 0.16, -0.45), (0.03, 0.4, 0.86), None), (s * 1.62, belly(1.62, 0.05) + 0.08, 0.05)) for s in (-1, 1)]
parts = [body.build(), inside.build(), glass.build(), screen.build(), front] + rear + [d.build() for d in doors]
parts += [handle('Manche', (-0.42, base_y - 0.23, 1.12), tall=0.56), handle('Manete', (-0.06, base_y + 0.18, 1.12), tall=0.16)]
parts += [lamp('LuzEsquerda', (-10.9 * small, base_y, -3.1 * small), 'Red', (-1, 0, 0.4)), lamp('LuzDireita', (10.9 * small, base_y, -3.1 * small), 'LeafLight', (1, 0, 0.4)), lamp('LuzCauda', (0, base_y, -4.52 * small), 'White', (0, 0, -1)), lamp('LuzTopo', (0, hull.top_y(0, -0.3) - 0.01, -0.3), 'Red', (0, 1, 0))]
for i, (x, y, z) in enumerate(seats):
    parts += [empty('Banco%d' % i, (x, y, z)), empty('Banco%dPeE' % i, (x - 0.14, base_y - 0.15, z + 0.6)), empty('Banco%dPeD' % i, (x + 0.14, base_y - 0.15, z + 0.6)), empty('Banco%dPorta' % i, (-1.4 if x < 0 else 1.4, 0.05, 3.3))]
parts += [empty('MaoDireita', (-0.42, base_y + 0.33, 1.12)), empty('MaoEsquerda', (-0.06, base_y + 0.35, 1.12))]
parts += [empty('Trem0', (0, 0, 1.58)), empty('Trem1', (-1.62, 0, -0.52)), empty('Trem2', (1.62, 0, -0.52)), empty('Farol', (0, 1.0, 1.8)), empty('Fumaca', (0, 2.3, -0.9))]
parts += [empty('Carga%d' % i, ((-0.29, 0.29)[i % 2], base_y - 0.24, 0.05 - (i // 2) * 0.95)) for i in range(4)]
report(parts)
if 'exporta' in args: export('AR/b2', parts)
if 'fotos' in args:
    views = {'a': ((6.6, 4.8, 9.4), (0, 1.3, -0.2), 50), 'b': ((-10, 2.2, 1.4), (0, 1.3, -0.3), 55), 'c': ((-6.4, 5.4, -9.0), (0, 1.1, -0.4), 46), 'd': ((0, 2.0, 13), (0, 1.5, 0), 46), 'e': ((0.01, 17, -0.2), (0, 1.0, -0.3), 46), 'f': ((3.0, 3.6, 4.4), (0, 2.0, 0.6), 45), 'g': ((-0.42, base_y + 0.79, 0.79), (-0.42, base_y + 0.6, 4), 88), 'h': ((-2.6, 0.6, 5.4), (0, 1.3, 0), 60), 'i': ((-3.0, -1.6, -3.4), (0, 1.2, 0), 62)}
    pose(views, 'b2', [a for a in args if a in views])
