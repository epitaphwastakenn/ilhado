from TOUPEIRA_maquina import *
import random

tones = ['RockDark', 'RockMid', 'RockLight']


def hull(size, cuts, seed, square=0.45):
    rng = random.Random(seed)
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=4.0 * max(size))
    normals = [(1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1)]
    for i in range(cuts):
        z = 1 - 2 * (i + 0.5) / cuts
        r, a = math.sqrt(1 - z * z), i * 2.399963 + rng.random() * 0.7
        normals.append((math.cos(a) * r, math.sin(a) * r, z))
    for d in normals:
        n = (Vector(d) + Vector([rng.uniform(-0.16, 0.16) for _ in range(3)])).normalized()
        reach = math.sqrt(sum((size[i] * n[i]) ** 2 for i in range(3))) * (1 - square) + sum(abs(size[i] * n[i]) for i in range(3)) * square
        cut = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=n * reach * rng.uniform(0.84, 1.0), plane_no=n, clear_outer=True)
        edges = [e for e in cut['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
        if edges: bmesh.ops.contextual_create(bm, geom=edges)
    bmesh.ops.remove_doubles(bm, verts=bm.verts[:], dist=min(size) * 0.2)
    points = [v.co.copy() for v in bm.verts]
    bm.free()
    bm = bmesh.new()
    for p in points: bm.verts.new(p)
    bmesh.ops.convex_hull(bm, input=bm.verts[:])
    loose = [v for v in bm.verts if not v.link_faces]
    if loose: bmesh.ops.delete(bm, geom=loose, context='VERTS')
    bmesh.ops.dissolve_limit(bm, angle_limit=math.radians(12), verts=bm.verts[:], edges=bm.edges[:])
    return bm


def stone(part, at, size, seed, rot=None, bevel=0.035, burn=None, cuts=11, square=0.5):
    rng = random.Random(seed * 7 + 3)
    bm = hull([s / 2 for s in size], cuts, seed, square)
    bmesh.ops.bevel(bm, geom=bm.edges[:], offset=min(bevel, min(size) * 0.12), segments=1, profile=0.6, affect='EDGES', clamp_overlap=True)
    rot = rot or Matrix.Identity(3)
    at = Vector(at)
    for v in bm.verts:
        local = Vector((v.co.x, v.co.y, v.co.z))
        v.co = P(*(at + rot @ local))
    closed(bm)
    bm.normal_update()
    base = rng.choice((0, 1, 1, 1, 2))
    for f in bm.faces:
        n, c = U(f.normal), U(f.calc_center_median())
        tone = base
        if rng.random() < 0.22: tone = max(0, min(2, base + rng.choice((-1, 1))))
        if burn and burn(c, n): tone = 3
        f.material_index = tone
    part.absorb(bm, tones + ['DrillHot'], angle=20)


def any_turn(rng, amount=180): return turn(rng.uniform(-amount, amount), rng.uniform(-amount, amount), rng.uniform(-amount, amount))


def loose_stones():
    made = []
    for k, (size, cuts) in enumerate((((1.1, 0.9, 0.8), 12), ((1.3, 0.8, 0.6), 10), ((0.9, 0.95, 0.9), 13), ((1.45, 0.5, 0.95), 10), ((1.0, 0.45, 0.8), 9), ((0.7, 0.6, 0.62), 8))):
        part = Part('Pedra%d' % k)
        stone(part, (0, 0, 0), size, 300 + k * 13, None, 0.05, lambda c, n: n.z > 0.72, cuts, 0.55)
        made.append(part)
    for k, size in enumerate(((1.0, 0.72, 0.8), (0.9, 0.5, 1.1))):
        part = Part('Torrao%d' % k)
        stone(part, (0, 0, 0), size, 420 + k, None, 0, None, 6, 0.4)
        made.append(part)
    return made


def rim():
    rng = random.Random(77)
    made = []
    inner, outer = 14, 12
    for row, (count, r, low, high) in enumerate(((inner, 2.34, 0.6, 0.9), (outer, 2.95, 0.5, 0.85))):
        for k in range(count):
            a = 360 * (k + 0.5 * row) / count + rng.uniform(-6, 6)
            wide = 2 * math.pi * r / count * rng.uniform(1.02, 1.3)
            deep = rng.uniform(low, high)
            radius = r + rng.uniform(-0.06, 0.1)
            part = Part('Borda%d_%d' % (row, k), polar(a, radius, 0))
            out = polar(a, 1)
            side = polar(a + 90, 1)
            lean = Matrix.Rotation(math.radians(rng.uniform(16, 44) * (1 if row == 0 else 0.7)), 3, side)
            base = Matrix((side, out, Vector((0, 0, 1)))).transposed()
            twist = Matrix.Rotation(math.radians(rng.uniform(-24, 24)), 3, 'Y')
            stone(part, polar(a, radius, -0.02 if row == 0 else -0.1), (wide, deep, rng.uniform(0.62, 0.95) * (1 if row == 0 else 0.72)), 500 + k * 11 + row * 401, lean @ base @ twist, 0.045, (lambda c, n, o=out: n.dot(o) < -0.42 or (n.z < -0.5 and n.dot(o) < 0.2)) if row == 0 else None, 11, 0.6)
            made.append(part)
    return made


def tunnel():
    part = Part('Tunel')
    rng = random.Random(5)
    sides, rows = 28, 30
    bm = bmesh.new()
    rings = []
    for j in range(rows + 1):
        z = 0.15 if j == 0 else -0.45 - 13.4 * ((j - 1) / (rows - 1)) ** 1.15
        ring = []
        for i in range(sides):
            a = 360 * i / sides
            rough = 0.0 if j == 0 else rng.uniform(-0.07, 0.1)
            groove = 0.05 * math.sin(j * 1.9 + math.radians(a) * 3)
            ring.append(bm.verts.new(P(*polar(a, 2.62 if j == 0 else 2.04 + rough + groove, z))))
        rings.append(ring)
    for j in range(rows):
        for i in range(sides):
            f = bm.faces.new((rings[j][i], rings[j][(i + 1) % sides], rings[j + 1][(i + 1) % sides], rings[j + 1][i]))
            f.material_index = 3 if j < 3 else rng.choice((0, 0, 1))
    bm.faces.new(rings[-1]).material_index = 0
    closed(bm)
    for f in bm.faces: f.normal_flip()
    bm.normal_update()
    part.absorb(bm, tones + ['DrillHot'], angle=16)
    return part


def plug():
    part = Part('Tampao')
    rng = random.Random(91)
    bm = bmesh.new()
    rows = [[bm.verts.new(P(0, 0, -0.1))]]
    for j in range(1, 6):
        r = 2.45 * j / 5
        rows.append([bm.verts.new(P(*polar(360 * i / 18 + (10 if j % 2 else 0), r, -0.12 - 0.5 * (j / 5) ** 2 + rng.uniform(-0.12, 0.12)))) for i in range(18)])
    for i in range(18): bm.faces.new((rows[0][0], rows[1][i], rows[1][(i + 1) % 18])).material_index = 0
    for a, b in zip(rows[1:], rows[2:]):
        for i in range(18): bm.faces.new((a[i], a[(i + 1) % 18], b[(i + 1) % 18], b[i])).material_index = rng.choice((0, 0, 1))
    bm.normal_update()
    for f in bm.faces:
        if U(f.normal).z < 0: f.normal_flip()
    part.absorb(bm, tones, angle=8)
    seed = 700
    for j, (count, r, low, high) in enumerate(((2, 0.35, 1.1, 1.7), (5, 0.95, 0.8, 1.6), (9, 1.5, 0.7, 1.5), (13, 1.95, 0.6, 1.3))):
        for i in range(count):
            a = 360 * i / count + rng.uniform(-14, 14) + j * 17
            size = rng.uniform(low, high)
            seed += 9
            stone(part, polar(a, r + rng.uniform(-0.18, 0.12), rng.uniform(-0.3, 0.12) - 0.12 * j), (size * rng.uniform(0.9, 1.25), size * rng.uniform(0.45, 0.85), size * rng.uniform(0.6, 0.95)), seed, any_turn(rng, 75), 0.03, None, 8, 0.72)
    for i in range(40):
        a, r = rng.uniform(0, 360), 2.1 * math.sqrt(rng.random())
        size = rng.uniform(0.16, 0.42)
        seed += 9
        stone(part, polar(a, r, rng.uniform(0.1, 0.42) - 0.1 * r), (size * 1.2, size * 0.8, size), seed, any_turn(rng, 90), 0.015, None, 7, 0.6)
    for i in range(46):
        z = 0.1 + 2.7 * (i % 9) / 8 + rng.uniform(-0.14, 0.14)
        x = rng.uniform(-1, 1) * (2.3 - 0.2 * z)
        top = max(0.0, 1.25 - 0.5 * z) * (1 - (x / 2.7) ** 2)
        size = rng.uniform(0.18, 0.78) * (1.1 - 0.2 * z)
        seed += 9
        stone(part, (x, -1.93 + top * rng.uniform(0.3, 0.95) + size * 0.18, z), (size * 1.2, size * 0.75, size), seed, any_turn(rng, 40), 0.022, None, 8, 0.65)
    heap(part, 0, 0.45, 2.35, 1.6, 1.15, -1.98, rng)
    return part


def heap(part, x, z, wide, long, high, floor, rng, sides=16):
    bm = bmesh.new()
    rings = []
    for j, (r, h) in enumerate(((1.0, 0.0), (0.82, 0.3), (0.55, 0.62), (0.26, 0.88))):
        rings.append([bm.verts.new(P(x + math.cos(2 * math.pi * i / sides) * wide * r * rng.uniform(0.88, 1.1), floor + high * h * rng.uniform(0.85, 1.1), z + math.sin(2 * math.pi * i / sides) * long * r * rng.uniform(0.88, 1.1))) for i in range(sides)])
    tip = bm.verts.new(P(x, floor + high, z))
    for a, b in zip(rings, rings[1:]):
        for i in range(sides): bm.faces.new((a[i], a[(i + 1) % sides], b[(i + 1) % sides], b[i])).material_index = rng.choice((0, 0, 1))
    for i in range(sides): bm.faces.new((rings[-1][i], rings[-1][(i + 1) % sides], tip)).material_index = 1
    bm.normal_update()
    for f in bm.faces:
        if U(f.normal).y < 0: f.normal_flip()
    part.absorb(bm, tones, angle=10)


def rubble(index):
    rng = random.Random(40 + index)
    part = Part('Entulho%d' % index)
    wide = (0.8, 0.6, 0.45, 0.9, 0.35)[index]
    heap(part, 0, 0, wide, wide * rng.uniform(0.7, 0.95), wide * 0.42, -0.06, rng, 11)
    for i in range((11, 8, 6, 13, 5)[index]):
        a, r = rng.uniform(0, 360), wide * math.sqrt(rng.random()) * 0.95
        size = wide * rng.uniform(0.28, 0.78) * (1.15 - 0.6 * r / wide)
        at = polar(a, r)
        stone(part, (at.x, (1 - r / wide) * wide * 0.32 + size * 0.18, at.y), (size * 1.2, size * 0.75, size), 900 + index * 50 + i, any_turn(rng, 35), 0.03, None, 9, 0.5)
    return part


def slice_part(part, planes):
    for at, normal in planes:
        cut = bmesh.ops.bisect_plane(part.bm, geom=part.bm.verts[:] + part.bm.edges[:] + part.bm.faces[:], plane_co=P(*at), plane_no=P(*normal), clear_outer=True)
        edges = [e for e in cut['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
        if edges: bmesh.ops.holes_fill(part.bm, edges=edges, sides=0)
    return part


def moved(part, name, matrix, shift):
    part.name = name
    for v in part.bm.verts: v.co = P(*(matrix @ U(v.co) + Vector(shift)))
    low = min(U(v.co).y for v in part.bm.verts)
    for v in part.bm.verts: v.co.z -= low
    return part


def scrap():
    made = []
    half = slice_part(wheel(), [((0, 0.15, 0), (0.25, -1, 0))])
    made.append(moved(half, 'Sucata0', turn(-68, 20, 8), (0, 0, 0)))
    nose = Part('t')
    for k in range(3):
        piece = petal()
        roll = Matrix.Rotation(math.radians(60 * k + 20 * (k % 2)), 3, 'Z') @ Matrix.Rotation(math.radians(-14 * k), 3, 'X')
        for v in piece.bm.verts: v.co = P(*(roll @ (U(v.co)) + Vector((0, 0, 0.12 * k))))
        merge(nose, piece)
    made.append(moved(nose, 'Sucata1', turn(74, 30, 0), (0, 0, 0)))
    track = Part('t')
    merge(track, pod())
    merge(track, slice_part(tread(2), [((0, -0.2, 0.3), (0, 0.6, 1))]))
    rng = random.Random(8)
    for k in range(9):
        rot = turn(rng.uniform(-9, 9), 24 + k * 5, rng.uniform(-6, 6))
        at = Vector((0.12 + k * 0.05, -0.41 + 0.01 * k, 0.72 + k * 0.135))
        block(track, at, (0.44, 0.05, 0.112), steel_dark, 0.012, rot)
        block(track, at + Vector((0, 0.05, 0)), (0.4, 0.06, 0.036), worn, 0.01, rot, top=(0.94, 0.55))
    made.append(moved(track, 'Sucata2', turn(0, 0, 16), (0, 0, 0)))
    sheet = Part('t')
    shell(sheet, -40, 44, -0.68, 0.68, 1.45, 0.1, paint, 0.035, edge=paint_dark)
    stripes(sheet, -38, 42, -0.64, -0.52, 1.45, 11, 0.9, 0.006)
    stencil(sheet, '07', 4, 0.12, 1.45, 0.5, ink, 0.008, 1)
    for z in (-0.5, 0.1, 0.62): shell(sheet, -52 + z * 14, 40, z - 0.05, z + 0.05, 1.34, 0.09, steel_dark, 0.012)
    made.append(moved(sheet, 'Sucata3', turn(16, 0, 9), (0, 0, 0)))
    paw = Part('t')
    merge(paw, hand())
    merge(paw, slice_part(shift(upper_arm(), Vector((0, 0, -0.92))), [((0, 0, -0.5), (0.3, 0.2, -1))]))
    made.append(moved(paw, 'Sucata4', turn(8, 0, 84), (0, 0, 0)))
    pipes = Part('t')
    louvres(pipes, 0, 0.0, 0.64, 1.28, 0.1, 9, steel_dark)
    for x, tone in ((-0.44, 'Rust'), (0.48, steel_dark)):
        line = curve([(x, 0.1, 0.5), (x * 1.1, 0.16, 0.1), (x * 1.2, 0.3, -0.3), (x * 1.05, 0.34, -0.75)], 4)
        tube(pipes, line, 0.095, tone, 10, True)
        lathe(pipes, line[-1], [(0.09, -0.06), (0.12, -0.06, worn), (0.12, 0.06, worn), (0.09, 0.06, worn), (0.07, -0.02, 'Soot'), (0.0, -0.02, 'Soot')], worn, line[-1] - line[-2], 10, 30)
    made.append(moved(pipes, 'Sucata5', turn(10, 0, -13), (0, 0, 0)))
    for part in made:
        points = [U(v.co) for v in part.bm.verts]
        cx, cz = (min(p.x for p in points) + max(p.x for p in points)) / 2, (min(p.z for p in points) + max(p.z for p in points)) / 2
        for v in part.bm.verts: v.co += -P(cx, 0, cz)
    return made


def shift(part, offset):
    for v in part.bm.verts: v.co = P(*(U(v.co) + offset))
    return part


def merge(target, source):
    bm = source.bm
    mesh = bpy.data.meshes.new('t')
    table = [target.slot(c) for c in source.colors]
    for face in bm.faces: face.material_index = table[face.material_index]
    bm.to_mesh(mesh)
    bm.free()
    target.bm.from_mesh(mesh)
    bpy.data.meshes.remove(mesh)


if __name__ == '__main__':
    reset()
    parts = loose_stones() + rim() + [tunnel(), plug()] + [rubble(k) for k in range(5)]
    rocks = [p.build() for p in parts]
    junk = [p.build() for p in scrap()]
    report([o for o in rocks if not o.name.startswith('Borda')] + junk)
    if 'exporta' in args:
        for obj in junk: obj.data.transform(Matrix.Scale(0.95, 4))
        export('TOUPEIRA/pedras', rocks)
        export('TOUPEIRA/sucata', junk)
    if 'fotos' in args:
        os.makedirs(shots, exist_ok=True)
        for obj in rocks + junk:
            for slot in obj.data.materials: slot.use_backface_culling = True

        def show(names):
            for obj in rocks + junk: obj.hide_render = not any(obj.name.startswith(n) for n in names)
        show(['Borda', 'Tunel'])
        studio(os.path.join(shots, 'rombo.png'), (2.6, 0.6, 7.5), (0, 0, 0), 46, (900, 700))
        show(['Tampao'])
        studio(os.path.join(shots, 'tampao.png'), (3.2, 1.0, 7.5), (0, -0.4, 0.4), 46, (900, 700))
        show(['Entulho', 'Pedra'])
        for i, obj in enumerate([o for o in rocks if o.name.startswith(('Entulho', 'Pedra'))]): obj.location = P((i % 6) * 2 - 5, 0, (i // 6) * -2.4)
        studio(os.path.join(shots, 'entulho.png'), (0, 5, 8), (0, 0, -1), 50, (900, 600))
        show(['Sucata'])
        for i, obj in enumerate(junk): obj.location = P((i % 3) * 3.6 - 3.6, 0, (i // 3) * -3.4)
        studio(os.path.join(shots, 'sucata.png'), (0, 5.5, 8), (0, 0.2, -1.6), 50, (1100, 760))
