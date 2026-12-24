from TOUPEIRA_kit import *

tread_long, tread_r, tread_y, tread_links = 1.02, 0.19, -0.2, 22


def tread_path(s):
    s = (s % 1) * (2 * tread_long + 2 * math.pi * tread_r)
    half = tread_long / 2
    if s < tread_long: return Vector((0, tread_y - tread_r, half - s)), Vector((0, -1, 0))
    s -= tread_long
    if s < math.pi * tread_r:
        a = s / tread_r
        n = Vector((0, -math.cos(a), -math.sin(a)))
        return Vector((0, tread_y, -half)) + n * tread_r, n
    s -= math.pi * tread_r
    if s < tread_long: return Vector((0, tread_y + tread_r, -half + s)), Vector((0, 1, 0))
    a = (s - tread_long) / tread_r
    n = Vector((0, math.cos(a), math.sin(a)))
    return Vector((0, tread_y, half)) + n * tread_r, n


def tread(phase, count=6):
    part = Part('Esteira%d' % phase)
    for k in range(tread_links):
        at, n = tread_path((k + phase / count) / tread_links)
        rot = Matrix((Vector((1, 0, 0)), n, Vector((1, 0, 0)).cross(n))).transposed()
        block(part, at + n * 0.016, (0.44, 0.05, 0.112), steel_dark, 0.012, rot)
        block(part, at + n * 0.062, (0.4, 0.06, 0.036), worn, 0.01, rot, top=(0.94, 0.55))
        for s in (-1, 1): block(part, at - n * 0.02 + Vector((s * 0.1, 0, 0)), (0.05, 0.05, 0.06), iron, 0.008, rot)
    return part


def pod():
    part = Part('Lagarta')
    for z in (-tread_long / 2, tread_long / 2):
        lathe(part, (-0.17, tread_y, z), [(0.0, 0), (0.09, 0.0, worn), (0.12, 0.03), (0.145, 0.03), (0.145, 0.31), (0.12, 0.31), (0.09, 0.34, worn), (0.0, 0.34, worn)], steel_dark, (1, 0, 0), 14, 30)
    for k in range(3):
        lathe(part, (-0.15, tread_y - 0.055, -0.27 + k * 0.27), [(0.0, 0), (0.1, 0.0), (0.1, 0.3), (0.0, 0.3)], steel, (1, 0, 0), 12, 30)
    for s in (-1, 1):
        beam(part, (s * 0.25, tread_y + 0.02, -0.5), (s * 0.25, tread_y + 0.02, 0.5), 0.05, 0.17, paint_dark, bevel=0.018)
        for z in (-0.32, 0.0, 0.32): bolt(part, (s * 0.274, tread_y + 0.02, z), (s, 0, 0), 0.035, 0.02, worn)
        for z in (-0.3, 0.3): beam(part, (s * 0.235, tread_y + 0.05, z), (s * 0.12, 0.12, z), 0.1, 0.07, steel_dark, (0, 0, 1), 0.015)
    return part


def shoe():
    part = Part('Sapata')
    tube(part, [(0, -0.3, 0), (0, 0.06, 0)], 0.13, worn, 14)
    lathe(part, (0, -0.02, 0), [(0.13, 0), (0.17, 0.0), (0.2, 0.04), (0.2, 0.09)], steel_dark, (0, 1, 0), 12, 30)
    block(part, (0, 0.12, 0), (0.42, 0.09, 0.82), steel_dark, 0.03, top=(0.92, 0.95))
    block(part, (0, 0.17, 0), (0.36, 0.04, 0.74), steel, 0.012)
    for x in (-0.11, 0.11):
        for k in range(4): block(part, (x, 0.22, -0.27 + k * 0.18), (0.09, 0.09, 0.09), worn, 0.004, top=(0.15, 0.15))
    for s in (-1, 1): beam(part, (0, 0.08, s * 0.34), (0, -0.2, s * 0.16), 0.08, 0.06, paint_dark, (0, 0, 1), 0.012)
    return part


def upper_arm():
    part = Part('Braco')
    lathe(part, (0, -0.27, 0), [(0.0, 0, worn), (0.12, 0.0, worn), (0.14, 0.04), (0.26, 0.05), (0.28, 0.09), (0.28, 0.45), (0.26, 0.49), (0.14, 0.5), (0.12, 0.54, worn), (0.0, 0.54, worn)], steel_dark, (0, 1, 0), 16, 30)
    for s in (-1, 1):
        plate(part, [(-0.02, -0.2), (0.2, -0.16), (0.2, 0.9), (0.1, 1.02), (-0.1, 1.02), (-0.2, 0.9), (-0.22, -0.16)], 0.06, paint, lambda v, s=s: Vector((v.x, s * 0.225 + v.z, v.y)), 0.014, paint_dark)
        bolt(part, (0, s * 0.255, 0.92), (0, s, 0), 0.08, 0.05, worn, 10)
        for z in (0.3, 0.6): bolt(part, (0, s * 0.255, z), (0, s, 0), 0.045, 0.03, steel_dark)
        for k in range(4):
            x = -0.17 + k * 0.1
            bm = bmesh.new()
            face = bm.faces.new([bm.verts.new(P(u, s * 0.261, v)) for u, v in ((x, 0.68), (x + 0.045, 0.68), (min(0.18, x + 0.1), 0.82), (min(0.18, x + 0.055), 0.82))])
            bm.normal_update()
            if U(face.normal).y * s < 0: face.normal_flip()
            part.absorb(bm, [ink])
    block(part, (0, 0, 0.46), (0.3, 0.38, 0.6), steel_dark, 0.03)
    tube(part, [(-0.19, 0, 0.12), (-0.19, 0, 0.56)], 0.07, steel, 10)
    tube(part, [(-0.19, 0, 0.54), (-0.17, 0, 0.88)], 0.038, worn, 10)
    for y in (-0.1, 0.1): tube(part, curve([(0.17, y, 0.05), (0.21, y, 0.35), (0.19, y, 0.7), (0.12, y, 0.95)], 4), 0.026, 'Rubber', 6)
    return part


def hand():
    part = Part('Mao')
    lathe(part, (0, -0.17, 0), [(0.0, 0), (0.13, 0.0), (0.15, 0.03), (0.15, 0.31), (0.13, 0.34), (0.0, 0.34)], worn, (0, 1, 0), 14, 30)
    block(part, (0, 0, 0.22), (0.24, 0.3, 0.36), steel_dark, 0.035)
    bm = bmesh.new()
    outline = [(-0.2, 0.2), (0.2, 0.2), (0.42, 0.42), (0.45, 0.66), (0.36, 0.8), (-0.36, 0.8), (-0.45, 0.66), (-0.42, 0.42)]
    front = [bm.verts.new(P(0.1 + 0.05 * (abs(y) / 0.45) ** 2, y, z)) for y, z in outline]
    back = [bm.verts.new(P(-0.1 + 0.05 * (abs(y) / 0.45) ** 2, y * 0.94, z)) for y, z in outline]
    bm.faces.new(front)
    bm.faces.new(back).material_index = 1
    for k in range(8): bm.faces.new((front[k], front[(k + 1) % 8], back[(k + 1) % 8], back[k])).material_index = 1
    closed(bm)
    bmesh.ops.bevel(bm, geom=[e for e in bm.edges if e.calc_face_angle(0) > 0.6], offset=0.022, segments=1, profile=0.5, affect='EDGES')
    part.absorb(closed(bm), [steel, paint], angle=26)
    block(part, (-0.115, 0, 0.52), (0.09, 0.5, 0.3), paint_dark, 0.03, top=(1, 1))
    for y in (-0.16, 0, 0.16): bolt(part, (-0.158, y, 0.52), (-1, 0, 0), 0.035, 0.022, worn)
    for k in range(5):
        u = (k - 2) / 2
        y, long = u * 0.36, 0.62 - abs(u) * 0.14
        bm = bmesh.new()
        rings = []
        for i in range(6):
            t = i / 5
            z, x = 0.7 + long * t, 0.02 + 0.3 * t * t
            thick, wide = 0.1 * (1 - t) ** 0.75 + 0.006, 0.105 * (1 - t * 0.75) + 0.008
            rings.append([bm.verts.new(P(x + dx * thick, y + u * 0.12 * t + dy * wide, z - dx * 0.05)) for dx, dy in ((0.8, 0), (0.1, 0.8), (-0.9, 0.42), (-0.9, -0.42), (0.1, -0.8))])
        for i, (a, b) in enumerate(zip(rings, rings[1:])):
            for j in range(5): bm.faces.new((a[j], a[(j + 1) % 5], b[(j + 1) % 5], b[j])).material_index = 1 if i > 2 else 0
        bm.faces.new(rings[0])
        bm.faces.new(rings[-1]).material_index = 1
        part.absorb(closed(bm), [steel_dark, worn], angle=26)
        lathe(part, (0.03, y, 0.68), [(0.075, 0), (0.095, 0.02), (0.095, 0.09), (0.07, 0.13)], iron, (0.15, u * 0.15, 1), 10, 30)
    return part


def pistons():
    barrel, rod = Part('Cilindro'), Part('Haste')
    tube(barrel, [(0, 0, 0), (0, 0, 0.3)], 0.055, steel_dark, 12)
    lathe(barrel, (0, 0, 0.26), [(0.045, 0), (0.068, 0.0), (0.068, 0.06), (0.045, 0.07)], worn, (0, 0, 1), 12, 30)
    lathe(barrel, (0, 0, -0.03), [(0.0, 0), (0.065, 0.0), (0.065, 0.07), (0.0, 0.07)], iron, (0, 0, 1), 10, 30)
    tube(rod, [(0, 0, -0.03), (0, 0, 0.34)], 0.032, worn, 10)
    lathe(rod, (0, 0, -0.05), [(0.0, 0), (0.055, 0.0), (0.055, 0.07), (0.0, 0.07)], iron, (0, 0, 1), 10, 30)
    return [barrel, rod]
