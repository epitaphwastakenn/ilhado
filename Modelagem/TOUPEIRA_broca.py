from TOUPEIRA_kit import *

arms, petals, cone = 8, 6, 1.16


def furnace():
    part = Part('Fornalha')
    lathe(part, (0, 0, 0), [(1.42, -0.12, iron), (1.42, 0.1, iron), (1.34, 0.12, iron), (1.3, 0.03, iron), (1.24, 0.02, hot), (0.98, 0.05, hot), (0.95, 0.0, iron), (0.9, 0.0, iron), (0.87, 0.07, hot), (0.6, 0.16, 'DrillCore'), (0.0, 0.2, 'DrillCore')], hot, (0, 0, 1), 32, 30)
    for k in range(16):
        at, rot = spot(22.5 * k, 1.08, 0.05)
        block(part, at, (0.075, 0.36, 0.12), steel_dark, 0.02, rot)
    for k in range(8):
        at, rot = spot(45 * k + 11.25, 0.74, 0.12)
        block(part, at, (0.06, 0.3, 0.1), iron, 0.015, rot)
    return part


def core():
    part = Part('Miolo')
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=2, radius=0.44)
    for v in bm.verts:
        u = U(v.co)
        k = 1 + 0.1 * math.sin(u.x * 11 + 1) * math.sin(u.y * 9 + 2) * math.cos(u.z * 10)
        v.co = P(u.x * k, u.y * k, u.z * 1.2 * k)
    part.absorb(closed(bm), ['DrillCore'], angle=10)
    for k in range(3):
        rot = turn(60 * k, 35 + 60 * k, 20)
        tube(part, [rot @ Vector((math.cos(t) * 0.5, math.sin(t) * 0.5, 0)) for t in [2 * math.pi * i / 20 for i in range(21)]], 0.026, iron, 6, False)
    return part


def roller(part, angle, r, z, size):
    at, rot = spot(angle, r, z)
    axis = rot @ Vector((0, 1, 0))
    for s in (-1, 1): block(part, at + axis * s * 0.095 - Vector((0, 0, 0.03)), (0.17, 0.05, 0.17), iron, 0.015, rot)
    lathe(part, at - axis * 0.07, [(0.05, 0.0, iron), (size * 0.72, 0.012, steel_dark), (size * 0.78, 0.045, steel_dark), (size, 0.066, hot), (size, 0.074, hot), (size * 0.78, 0.095, steel_dark), (size * 0.72, 0.128, steel_dark), (0.05, 0.14, iron)], iron, axis, 18, 24)


def wheel():
    part = Part('RodaFora')
    lathe(part, (0, 0, 0.42), [(1.36, -0.27), (1.5, -0.27), (1.6, -0.2), (1.62, 0.02), (1.56, 0.2), (1.44, 0.26), (1.36, 0.2), (1.34, -0.2), (1.36, -0.27)], steel, (0, 0, 1), 48, 28, capped=False)
    lathe(part, (0, 0, 0.42), [(0.62, -0.24), (0.8, -0.24), (0.86, -0.12), (0.84, 0.14), (0.76, 0.22), (0.64, 0.2), (0.6, 0.0), (0.62, -0.24)], steel_dark, (0, 0, 1), 32, 28, capped=False)
    bolts(part, 0.42, 0.848, 16, worn, 0.03, 0.02)
    for k in range(arms):
        base = 360 * k / arms
        bm = bmesh.new()
        rings = []
        for i in range(6):
            t = i / 5
            at, rot = spot(base + 20 * t * t, 0.76 + 0.66 * t, 0.42)
            wide = 0.2 + 0.1 * abs(t - 0.5) * 2
            rings.append([bm.verts.new(P(*(at + rot @ Vector((x * wide / 2, 0, z))))) for x, z in ((-1, -0.2), (-1, 0.08), (-0.62, 0.21), (0.62, 0.21), (1, 0.08), (1, -0.2))])
        for a, b in zip(rings, rings[1:]):
            for j in range(6): bm.faces.new((a[j], a[(j + 1) % 6], b[(j + 1) % 6], b[j])).material_index = 1 if j == 2 else 0
        bm.faces.new(rings[0])
        bm.faces.new(rings[-1])
        part.absorb(closed(bm), [steel_dark, worn], angle=32)
        for i, r in enumerate((1.03, 1.265)):
            t = (r - 0.76) / 0.66
            roller(part, base + 20 * t * t, r, 0.63, 0.155 if i else 0.14)
        for i, r in enumerate((0.83, 1.1, 1.385)):
            t = (r - 0.76) / 0.66
            at, rot = spot(base + 20 * t * t + (9 if i % 2 else -8) / max(r, 0.9), r, 0.6)
            pick(part, at, rot @ Vector((0.55, 0.12, 1)), 0.92)
    for k in range(16):
        at, rot = spot(22.5 * k + 11.25, 1.5, 0.56)
        up = (rot @ Vector((0.35, 0.18, 1))).normalized()
        lean = rot @ Vector((1, 0, -0.35))
        lean = (lean - up * lean.dot(up)).normalized()
        side = up.cross(lean)
        tooth(part, at, Matrix((side, up, lean)).transposed(), (0.3 if k % 2 else 0.24, 0.42 if k % 2 else 0.34, 0.2), steel_dark, worn)
    for k in range(24):
        at, rot = spot(15 * k, 1.585, 0.44)
        block(part, at, (0.1, 0.09, 0.32), steel_dark, 0.02, rot @ Matrix.Rotation(math.radians(18), 3, 'Y'))
    return part


def petal_line(t):
    return 0.7 * (1 - t) ** 0.62 * (1 - 0.1 * t) + 0.015, cone * t, 46 * t


def petal():
    part = Part('Petala')
    count, half = 9, 180 / petals
    bm = bmesh.new()
    rows, inner = [], []
    for i in range(count):
        t = i / (count - 1) * 0.965
        r, z, twist = petal_line(t)
        gap = 7.5 * (1 - t * 0.55)
        spans = [-half + gap, -half * 0.45, 0, half * 0.45, half - gap]
        lifts = [0.0, 0.035, 0.085, 0.035, 0.0]
        rows.append([bm.verts.new(P(*polar(twist + a, max(0.02, r + h * (1 - t * 0.7)), z))) for a, h in zip(spans, lifts)])
        inner.append([bm.verts.new(P(*polar(twist + a, max(0.008, (r - 0.075) * 0.93), z - 0.02))) for a in spans])
    for i in range(count - 1):
        for j in range(4):
            bm.faces.new((rows[i][j], rows[i][j + 1], rows[i + 1][j + 1], rows[i + 1][j])).material_index = 3 if i >= count - 2 else 0
            bm.faces.new((inner[i][j], inner[i][j + 1], inner[i + 1][j + 1], inner[i + 1][j])).material_index = 1
        for j in (0, 4): bm.faces.new((rows[i][j], inner[i][j], inner[i + 1][j], rows[i + 1][j])).material_index = 2
    for i in (0, count - 1):
        for j in range(4): bm.faces.new((rows[i][j], rows[i][j + 1], inner[i][j + 1], inner[i][j])).material_index = 2 if i == 0 else 3
    part.absorb(closed(bm), [steel, hot, steel_dark, worn], angle=24)
    for i in range(5):
        t = 0.1 + i * 0.185
        r, z, twist = petal_line(t)
        r2, z2, twist2 = petal_line(t + 0.02)
        ahead = (polar(twist2, r2, z2) - polar(twist, r, z)).normalized()
        pick(part, polar(twist, r + 0.075 * (1 - t * 0.7), z), polar(twist, 1) * 0.75 + ahead * 0.8 + polar(twist - 90, 1) * 0.55, 0.86 - t * 0.35)
    at, rot = spot(0, 0.66, 0.0)
    block(part, at + Vector((0, -0.01, 0.02)), (0.3, 0.14, 0.14), iron, 0.02, rot)
    return part
