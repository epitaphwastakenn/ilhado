from TOUPEIRA_kit import *


def drum(part, half, r=1.2, color=iron):
    lathe(part, (0, 0, 0), [(r - 0.16, -half - 0.1), (r - 0.05, -half - 0.02), (r, -half + 0.05), (r, half - 0.05), (r - 0.05, half + 0.02), (r - 0.16, half + 0.1)], color, (0, 0, 1), 32, 28)


def collar(part, z, r=1.36, color=steel_dark, count=20):
    lathe(part, (0, 0, z), [(1.1, -0.08), (r - 0.03, -0.08), (r, -0.05), (r, 0.05), (r - 0.03, 0.08), (1.1, 0.08)], color, (0, 0, 1), 40, 28, capped=False)
    bolts(part, z, r - 0.004, count, worn, 0.028, 0.022, 9)


def grips(part, half, angles=(152, 208)):
    for a in angles:
        for z in (-half * 0.62, half * 0.62):
            at, rot = spot(a, 1.27, z)
            block(part, at, (0.3, 0.26, 0.22), steel_dark, 0.025, rot)


def rails(part, a, z0, z1, r, color=worn):
    a0, a1 = polar(a, r), polar(a, r + 0.12)
    tube(part, [a0 + Vector((0, 0, z0)), a1 + Vector((0, 0, z0 + 0.03)), a1 + Vector((0, 0, z1 - 0.03)), a0 + Vector((0, 0, z1))], 0.02, color, 6)


def louvres(part, a, z, wide, long, r, count, color=steel_dark, glow=None):
    at, rot = spot(a, r, z)
    block(part, at - rot @ Vector((0, 0.03, 0)), (wide, 0.08, long), glow or iron, 0.012, rot)
    for s in (-1, 1): block(part, at + rot @ Vector((s * wide / 2, 0.01, 0)), (0.05, 0.12, long + 0.06), color, 0.012, rot)
    for s in (-1, 1): block(part, at + rot @ Vector((0, 0.01, s * long / 2)), (wide, 0.12, 0.05), color, 0.012, rot)
    for k in range(count):
        z1 = -long / 2 + long * (k + 0.5) / count
        block(part, at + rot @ Vector((0, 0.022, z1)), (wide - 0.04, 0.02, long / count * 0.82), color, 0.005, rot @ Matrix.Rotation(math.radians(-32), 3, 'X'))


def bolts_ring(part, at, r, count):
    for k in range(count):
        a = 2 * math.pi * k / count
        bolt(part, at + Vector((math.cos(a) * r, 0, math.sin(a) * r)), (0, 1, 0), 0.024, 0.02, worn)


def shield():
    part = Part('Escudo')
    lathe(part, (0, 0, 0), [(1.18, -0.86, iron), (1.24, -0.8, iron), (1.24, 0.4, iron), (1.4, 0.46, steel_dark), (1.5, 0.52, steel_dark), (1.56, 0.6, steel), (1.56, 0.8, steel), (1.5, 0.87, worn), (1.43, 0.87, worn), (1.41, 0.8, iron), (1.4, 0.7, iron)], iron, (0, 0, 1), 48, 28)
    stripes(part, 0, 360, 0.625, 0.775, 1.56, 32, 0.8, 0.006, color='Hazard')
    bolts(part, 0.56, 1.52, 24, worn, 0.035, 0.03, 7.5)
    shell(part, -52, 52, -0.8, 0.36, 1.46, 0.2, paint, 0.035, edge=paint_dark)
    shell(part, -34, 34, -0.72, 0.1, 1.53, 0.09, paint, 0.03, edge=paint_dark, cut=0.12)
    shell(part, 128, 232, -0.8, 0.36, 1.44, 0.18, steel, 0.035, edge=steel_dark)
    for s in (-1, 1):
        shell(part, s * 90 - 34, s * 90 + 34, -0.8, -0.42, 1.33, 0.1, steel_dark, 0.02)
        at = polar(s * 90, 1.24, 0.02)
        lathe(part, at, [(0.4, 0.0), (0.4, 0.07), (0.34, 0.12, steel), (0.3, 0.12, steel), (0.28, 0.05, iron), (0.0, 0.05, iron)], steel_dark, polar(s * 90, 1), 20, 28)
        for k in range(8):
            a = 2 * math.pi * (k + 0.5) / 8
            bolt(part, at + polar(s * 90, 0.08) + Vector((0, math.cos(a) * 0.37, math.sin(a) * 0.37)), polar(s * 90, 1), 0.03, 0.035, worn)
    stripes(part, -50, 50, 0.2, 0.32, 1.46, 13, 0.9, 0.006)
    for s in (-1, 1):
        for a in (18, 38):
            at, rot = spot(s * a, 1.55, 0.3)
            block(part, at + rot @ Vector((0, 0.035, -0.08)), (0.32, 0.25, 0.32), iron, 0.035, rot, top=(0.9, 0.86))
            block(part, at + rot @ Vector((0, 0.175, 0.05)), (0.36, 0.035, 0.42), steel_dark, 0.012, rot)
            for u in (-0.17, 0.17): block(part, at + rot @ Vector((u, 0.04, 0.05)), (0.028, 0.24, 0.4), steel_dark, 0.01, rot)
        for a in (72, 108):
            at = polar(s * a, 1.29)
            tube(part, [at + Vector((0, 0, -0.4)), at + Vector((0, 0, 0.12))], 0.075, steel_dark, 10)
            tube(part, [at + Vector((0, 0, 0.1)), at + Vector((0, 0, 0.5))], 0.042, worn, 10)
            block(part, at + Vector((0, 0, -0.42)), (0.17, 0.17, 0.1), iron, 0.02, spot(s * a, 1)[1])
    for a in (-22, 0, 22):
        at, rot = spot(a, 1.545, -0.3)
        block(part, at, (0.2, 0.05, 0.42), steel_dark, 0.015, rot)
        for k in range(4): block(part, at + rot @ Vector((0, 0.032, -0.14 + k * 0.095)), (0.15, 0.03, 0.05), iron, 0.008, rot)
    for a in (148, 180, 212):
        at, rot = spot(a, 1.47, -0.2)
        block(part, at, (0.34, 0.16, 0.95), steel_dark, 0.04, rot, top=(0.8, 0.9))
        for k in range(4): block(part, at + rot @ Vector((0, 0.085, -0.33 + k * 0.22)), (0.22, 0.06, 0.07), worn, 0.015, rot)
    for a in (58, 122, -58, -122):
        at, rot = spot(a, 1.42, -0.2)
        tube(part, curve([at + rot @ Vector((0, -0.12, -0.6)), at + rot @ Vector((0, 0.0, -0.3)), at + rot @ Vector((0, 0.02, 0.1)), at + rot @ Vector((0, -0.08, 0.5)), at + rot @ Vector((0, -0.12, 0.66))], 3), 0.05, 'Rubber', 8)
    return part


def lens():
    part = Part('Farois')
    for s in (-1, 1):
        for a in (18, 38):
            at, rot = spot(s * a, 1.55, 0.3)
            for u in (-0.075, 0.075): lathe(part, at + rot @ Vector((u, 0.035, 0.07)), [(0.066, 0), (0.066, 0.02), (0.045, 0.045), (0.0, 0.052)], 'Flash', (0, 0, 1), 12, 40)
    return part


def beacon(part, y, z):
    lathe(part, (0, y, z), [(0.17, -0.04), (0.17, 0.05), (0.14, 0.08), (0.125, 0.08), (0.12, 0.2, 'Fire'), (0.075, 0.27, 'Fire'), (0.0, 0.29, 'Fire')], steel_dark, (0, 1, 0), 14, 34)
    for k in range(2):
        d = Vector((math.cos(k * math.pi / 2 + 0.78), 0, math.sin(k * math.pi / 2 + 0.78)))
        at = Vector((0, y, z))
        tube(part, [at + d * 0.155 + Vector((0, 0.05, 0)), at + d * 0.155 + Vector((0, 0.24, 0)), at + d * 0.09 + Vector((0, 0.33, 0)), at - d * 0.09 + Vector((0, 0.33, 0)), at - d * 0.155 + Vector((0, 0.24, 0)), at - d * 0.155 + Vector((0, 0.05, 0))], 0.013, iron, 5)


def power():
    part = Part('Tronco')
    drum(part, 0.82)
    for z in (-0.78, 0.78): collar(part, z)
    shell(part, -44, 44, -0.68, 0.68, 1.45, 0.2, paint, 0.035, edge=paint_dark)
    for s in (-1, 1):
        shell(part, s * 90 - 30, s * 90 + 26, -0.68, 0.12, 1.34, 0.12, paint, 0.03, edge=paint_dark)
        shell(part, s * 90 - 30, s * 90 + 26, 0.19, 0.68, 1.33, 0.11, steel, 0.03, edge=steel_dark)
        stripes(part, s * 90 - 28, s * 90 + 24, 0.52, 0.64, 1.33, 7, 0.9, 0.006, color='Hazard')
        stencil(part, '07', s * 90 - 3 * s, -0.28, 1.34, 0.36, ink, 0.008, s)
        rails(part, s * 50, -0.4, 0.4, 1.3)
        at, rot = spot(s * 100, 1.34, 0.36)
        block(part, at, (0.2, 0.1, 0.24), iron, 0.02, rot)
        lathe(part, at + rot @ Vector((0, 0.05, 0)), [(0.055, 0), (0.055, 0.025), (0.0, 0.05)], 'Red', polar(s * 100, 1), 10, 40)
    stripes(part, -42, 42, -0.64, -0.52, 1.45, 11, 0.9, 0.006)
    at = Vector((0, 1.43, 0.05))
    lathe(part, at, [(0.36, 0), (0.36, 0.06), (0.32, 0.09), (0.0, 0.09)], steel, (0, 1, 0), 20, 28)
    bolts_ring(part, at + Vector((0, 0.09, 0)), 0.27, 10)
    tube(part, [at + Vector((-0.14, 0.06, 0)), at + Vector((-0.12, 0.17, 0)), at + Vector((0.12, 0.17, 0)), at + Vector((0.14, 0.06, 0))], 0.022, worn, 6)
    for a in (-30, 30): louvres(part, a, 0.2, 0.34, 0.6, 1.46, 6)
    shell(part, 168, 192, -0.66, 0.66, 1.38, 0.18, steel, 0.03, edge=steel_dark)
    grips(part, 0.82)
    beacon(part, 1.39, -0.46)
    return part


def engine():
    part = Part('Motor')
    drum(part, 0.82)
    for z in (-0.78, 0.78): collar(part, z)
    shell(part, -24, 24, -0.68, 0.68, 1.42, 0.18, paint, 0.035, edge=paint_dark)
    block(part, (0, 1.46, -0.12), (0.52, 0.18, 0.9), steel_dark, 0.04, top=(0.82, 0.9))
    for k in range(5): block(part, (0, 1.555, -0.44 + k * 0.16), (0.36, 0.03, 0.09), iron, 0.01)
    for s in (-1, 1):
        shell(part, s * 90 - 22, s * 90 - 14, -0.68, 0.68, 1.36, 0.14, paint, 0.025, edge=paint_dark)
        shell(part, s * 90 + 16, s * 90 + 24, -0.68, 0.68, 1.36, 0.14, paint, 0.025, edge=paint_dark)
        louvres(part, s * 91, 0.0, 0.64, 1.28, 1.25, 9, steel_dark, hot)
        for k, z in enumerate((0.42, -0.02)):
            root_at = polar(s * 40, 1.16, z)
            out = polar(s * 40, 1)
            line = curve([root_at, root_at + out * 0.17, root_at + out * 0.29 + Vector((0, 0, -0.1)), root_at + out * 0.36 + Vector((0, 0, -0.42)), root_at + out * 0.38 + Vector((0, 0, -0.62))], 4)
            side = polar(s * 40 + 90, 0.11 * (1 if k else -1))
            line = [p + side for p in line]
            tube(part, line, 0.095, 'Rust' if k else steel_dark, 10, False)
            ahead = (line[-1] - line[-2]).normalized()
            lathe(part, line[-1] - ahead * 0.02, [(0.09, 0), (0.12, 0.0, worn), (0.12, 0.1, worn), (0.09, 0.1, worn), (0.08, -0.12, 'Soot'), (0.0, -0.12, 'Soot')], worn, ahead, 10, 30, False)
            lathe(part, line[0] - out * 0.02, [(0.16, 0), (0.16, 0.05), (0.12, 0.08)], steel_dark, out, 10, 30)
        for a in (57, 64):
            base = polar(s * a, 1.27)
            line = curve([base + Vector((0, 0, -0.72)), base * 1.045 + Vector((0, 0, -0.35)), base * 1.02 + Vector((0, 0, 0.05)), base * 1.05 + Vector((0, 0, 0.4)), base + Vector((0, 0, 0.72))], 4)
            tube(part, line, 0.045, 'Rubber' if a == 57 else 'CopperWorn', 8)
        for z in (-0.4, 0.25): shell(part, s * 60 - 9, s * 60 + 9, z - 0.04, z + 0.04, 1.41, 0.2, steel, 0.01, 6)
    shell(part, 168, 192, -0.66, 0.66, 1.38, 0.18, steel, 0.03, edge=steel_dark)
    grips(part, 0.82)
    return part


def tail():
    part = Part('Cauda')
    lathe(part, (0, 0, 0), [(1.04, 0.92, iron), (1.15, 0.84, iron), (1.2, 0.75, iron), (1.2, -0.1, iron), (1.02, -0.72, iron), (1.02, -0.8, iron)], iron, (0, 0, 1), 32, 28, capped=False)
    collar(part, 0.76)
    shell(part, -46, 46, -0.02, 0.66, 1.42, 0.2, paint, 0.035, edge=paint_dark)
    shell(part, -44, 44, -0.76, -0.08, 1.2, 0.14, paint, 0.035, slope=0.3, edge=paint_dark)
    for s in (-1, 1):
        shell(part, s * 90 - 28, s * 90 + 26, -0.02, 0.66, 1.35, 0.14, paint, 0.03, edge=paint_dark)
        shell(part, s * 90 - 28, s * 90 + 26, -0.76, -0.08, 1.17, 0.12, steel, 0.03, slope=0.26, edge=steel_dark)
        stripes(part, s * 90 - 26, s * 90 + 24, 0.02, 0.14, 1.35, 7, 0.9, 0.006)
        at, rot = spot(s * 40, 1.3, -0.62)
        block(part, at, (0.24, 0.16, 0.2), iron, 0.02, rot)
        lathe(part, at + rot @ Vector((0, 0.02, -0.1)), [(0.065, 0), (0.065, 0.02), (0.0, 0.04)], 'Red', (0, 0, -1), 10, 40)
        rails(part, s * 24, 0.1, 0.55, 1.4)
    lathe(part, (0, 0, -0.8), [(1.02, 0.1, steel_dark), (1.1, 0.06, steel_dark), (1.12, -0.06, steel), (1.06, -0.14, worn), (0.94, -0.14, worn), (0.9, -0.02, iron), (0.88, 0.2, 'Soot'), (0.0, 0.24, hot)], steel_dark, (0, 0, 1), 32, 30, False)
    for k in range(3):
        r = 0.32 + k * 0.24
        tube(part, [Vector((math.cos(t) * r, math.sin(t) * r, -0.88)) for t in [2 * math.pi * i / 28 for i in range(29)]], 0.022, iron, 6, False)
    for k in range(6):
        d = polar(60 * k + 30, 1)
        tube(part, [d * 0.1 + Vector((0, 0, -0.9)), d * 0.95 + Vector((0, 0, -0.88))], 0.03, steel_dark, 6)
    lathe(part, (0, 0, -0.95), [(0.0, 0), (0.12, 0.0), (0.16, 0.04), (0.16, 0.1), (0.0, 0.1)], steel, (0, 0, 1), 12, 30)
    shell(part, 168, 192, -0.02, 0.66, 1.38, 0.18, steel, 0.03, edge=steel_dark)
    for a in (128, -128):
        base = polar(a, 1.06)
        line = curve([base + Vector((0, 0, -0.3)), base * 1.12 + Vector((0, 0, -0.62)), base * 1.2 + Vector((0, -0.1, -0.9)), base * 1.18 + Vector((0, -0.3, -1.2))], 5)
        tube(part, line, 0.055, 'Rubber', 8)
        lathe(part, line[-1], [(0.05, -0.1), (0.08, -0.1), (0.08, 0.06), (0.05, 0.08), (0.0, 0.04)], worn, line[-1] - line[-2], 8, 30)
    for a in (152, 208):
        at, rot = spot(a, 1.27, 0.3)
        block(part, at, (0.3, 0.26, 0.6), steel_dark, 0.025, rot)
    beacon(part, 1.36, 0.3)
    return part


def fan():
    part = Part('Turbina')
    lathe(part, (0, 0, 0), [(0.0, 0.08), (0.18, 0.05), (0.2, -0.05), (0.12, -0.12), (0.0, -0.13)], steel, (0, 0, 1), 14, 30)
    for k in range(9):
        bm = bmesh.new()
        rings = []
        for t in (0, 0.5, 1):
            at, rot = spot(40 * k + 10 * t, 0.16 + 0.66 * t)
            tilt = rot @ Matrix.Rotation(math.radians(48 - 16 * t), 3, 'Y')
            wide = 0.17 + 0.13 * t
            rings.append([bm.verts.new(P(*(at + tilt @ Vector((x * wide, 0, z))))) for x, z in ((-0.5, 0), (0, 0.018), (0.5, 0), (0, -0.018))])
        for p, q in zip(rings, rings[1:]):
            for j in range(4): bm.faces.new((p[j], p[(j + 1) % 4], q[(j + 1) % 4], q[j]))
        bm.faces.new(rings[0])
        bm.faces.new(rings[-1])
        part.absorb(closed(bm), [steel], angle=24)
    return part
