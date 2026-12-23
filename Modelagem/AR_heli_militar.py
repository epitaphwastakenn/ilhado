from AR_kit import *

reset()
upper, lower, accent, dark, steel = 'ClothOlive', 'ClothOlive', 'ClothBlack', 'MetalDark', 'MetalLight'
S = shape_ring
rings = [
    S(3.95, 0.20, 1.62, 1.42, 1.22, 2.2, 2.2), S(3.72, 0.36, 1.80, 1.45, 1.05, 2.3, 2.4), S(3.30, 0.46, 1.90, 1.45, 0.92, 2.4, 2.8), S(3.10, 0.48, 1.92, 1.45, 0.90, 2.4, 2.8, (0.24, 1.88, 1.96)),
    S(2.75, 0.52, 1.95, 1.45, 0.88, 2.4, 3.0, (0.38, 1.86, 2.28)), S(2.30, 0.55, 1.98, 1.45, 0.87, 2.4, 3.0, (0.41, 1.86, 2.52)), S(1.70, 0.57, 2.0, 1.45, 0.86, 2.4, 3.0, (0.41, 1.90, 2.58)),
    S(1.52, 0.59, 2.1, 1.45, 0.86, 2.4, 3.0, (0.40, 2.06, 2.62)), S(1.25, 0.62, 2.25, 1.47, 0.86, 2.4, 3.0, (0.43, 2.18, 2.88)), S(0.75, 0.66, 2.36, 1.5, 0.86, 2.4, 3.0, (0.45, 2.22, 3.08)), S(0.10, 0.70, 2.4, 1.5, 0.87, 2.4, 3.0, (0.43, 2.26, 3.08)),
    S(-0.12, 0.72, 2.95, 1.52, 0.88, 2.4, 3.0), S(-1.1, 0.72, 2.90, 1.55, 0.92, 2.6, 3.0), S(-2.0, 0.60, 2.72, 1.68, 1.12, 2.4, 2.6), S(-2.9, 0.40, 2.48, 1.86, 1.45, 2.2, 2.2),
    S(-4.2, 0.27, 2.32, 2.0, 1.74, 2.0, 2.0), S(-5.6, 0.20, 2.32, 2.1, 1.92, 2.0, 2.0), S(-6.1, 0.16, 2.30, 2.12, 1.98, 2.0, 2.0)]


def zones(tag):
    i, j = tag
    if i in (4, 5) and j <= 2 and i >= 0: return 'vidro'
    if i == 3 and j <= 2: return 'vidro'
    if i in (8, 9) and j <= 2: return 'vidro'
    if i == 7 and j <= 2: return 'vidro'
    if i == 15: return 'Hazard'
    if j >= 6: return lower
    return upper


hull = Hull(rings, zones, 2, [(3, 6, 3), (7, 10, 3)])
hull.inset('vidro', 0.036, 'ClothBlack', 0.005)
body, inside, glass, screen = Part('Corpo'), Part('Interior'), Part('Vidro'), Part('Tela')
skin = lambda n, c: n != 'vidro'
hull.emit(body, skin)
hull.emit(glass, lambda n, c: n == 'vidro', 'Glass')
hull.emit(inside, lambda n, c: skin(n, c) and -0.2 < c.z < 3.2 and c.y > 1.02, 'StoneBlockDark', 0.05, True)
hull.rim(inside, skin, 'Rubber', 0.055)
hull.floor(inside, 1.12, [3.0, 2.7, 2.3, 1.9, 1.5], 'MetalPlateDark')
hull.floor(inside, 1.50, [1.5, 1.2, 0.8, 0.4, 0.0, -0.15], 'MetalPlateDark')
hull.wall(inside, 2.98, 'MetalPlateDark', False, 1.12, 0.06, 1.5, 1.86)
bm = bmesh.new()
for z, y0, y1, ahead in ((1.50, 1.12, 2.0, True), (0.0, 1.5, 2.3, True)):
    w = abs(hull.side_x(1.6, z)) - 0.06
    ring = [bm.verts.new(P(x, y, z)) for x, y in ((-w, y0), (w, y0), (w * 0.96, y1 - 0.25), (0.40, y1), (-0.40, y1), (-w * 0.96, y1 - 0.25))]
    face = bm.faces.new(ring)
    bm.normal_update()
    if (U(face.normal).z > 0) != ahead: face.normal_flip()
inside.absorb(bm, ['MetalPlateDark'])
seats = [(0, 1.96, 0.42), (0, 1.52, 1.98)]
lounge(inside, 0, 1.96, 0.42, 0.48, 0.74, 'ClothBrown')
lounge(inside, 0, 1.52, 1.98, 0.48, 0.66, 'ClothBrown')
desk(inside, screen, 0, 2.12, 1.36, 0.70, hood=True, pitch=14)
desk(inside, screen, 0, 1.70, 2.86, 0.62, hood=True, pitch=14)
for s in (-1, 1):
    block(inside, (s * 0.44, 2.02, 0.72), (0.16, 0.08, 0.8), 'MetalPlateDark', 0.02)
    block(inside, (s * 0.36, 1.58, 2.3), (0.12, 0.08, 0.7), 'MetalPlateDark', 0.02)

for s in (-1, 1):
    pod = []
    for z, r, y, x in ((0.55, 0.15, 2.72, 0.66), (0.42, 0.27, 2.70, 0.70), (-0.3, 0.33, 2.68, 0.72), (-1.2, 0.33, 2.64, 0.70), (-1.9, 0.24, 2.60, 0.62), (-2.15, 0.17, 2.60, 0.58)): pod.append((z, r, y, x))
    bm = bmesh.new()
    rows = [[bm.verts.new(P(s * (x + math.cos(2 * math.pi * k / 14) * r), y + math.sin(2 * math.pi * k / 14) * r * 1.05, z)) for k in range(14)] for z, r, y, x in pod]
    for a, b in zip(rows, rows[1:]):
        for k in range(14): bm.faces.new((a[k], a[(k + 1) % 14], b[(k + 1) % 14], b[k]))
    bm.faces.new(rows[0]), bm.faces.new(rows[-1])
    body.absorb(closed(bm), [upper], angle=40)
    lathe(body, (s * 0.66, 2.72, 0.50), [(0.17, 0.0), (0.17, 0.06), (0.125, 0.09), (0.11, 0.02)], dark, (0, 0, 1), 14, capped=False)
    lathe(body, (s * 0.66, 2.72, 0.53), [(0.115, 0.0), (0.05, 0.06), (0.0, 0.08)], 'Soot', (0, 0, 1), 10)
    pipe = curve([(s * 0.60, 2.62, -1.95), (s * 0.74, 2.70, -2.3), (s * 0.98, 2.78, -2.5)], 4)
    tube(body, pipe, [0.15, 0.15, 0.15, 0.15, 0.15, 0.155, 0.16, 0.165, 0.165][:len(pipe)], dark, 12)
    end, before = Vector(pipe[-1]), Vector(pipe[-3])
    lathe(body, end, [(0.168, -0.02), (0.176, 0.02), (0.13, 0.026), (0.12, -0.1), (0.0, -0.1)], 'Soot', (end - before).normalized(), 12, capped=False)
    foil(body, [flat(s * 0.62, 1.58, 0.35, -1.0, 0.18), flat(s * 1.95, 1.44, 0.12, -0.92, 0.12), flat(s * 2.05, 1.43, 0.0, -0.86, 0.07)], upper, 0, 1, {1: 'Hazard'})
    for x, y in ((1.25, 1.20), (1.80, 1.16)): block(body, (s * x, y + 0.24, -0.4), (0.09, 0.18, 0.62), dark, 0.015)
    lathe(body, (s * 1.25, 1.15, -1.02), [(0.0, 0.0), (0.13, 0.0), (0.2, 0.08), (0.2, 1.22), (0.19, 1.3), (0.0, 1.3)], upper, (0, 0, 1), 14)
    for k in range(7):
        a = 2 * math.pi * k / 6
        dx, dy = (0, 0) if k == 6 else (math.cos(a) * 0.118, math.sin(a) * 0.118)
        lathe(body, (s * 1.25 + dx, 1.15 + dy, 0.262), [(0.044, 0.0), (0.044, 0.024), (0.034, 0.024), (0.034, 0.022), (0.0, 0.022)], 'Black', (0, 0, 1), 8)
    foil(body, [flat(s * 0.12, 2.26, -5.15, -5.75, 0.07), flat(s * 1.05, 2.26, -5.32, -5.75, 0.05), flat(s * 1.12, 2.26, -5.38, -5.72, 0.035)], upper, 0, 1, {1: 'Hazard'})
    for y, z0, z1 in ((2.02, 1.42, 0.05), (1.72, 2.85, 1.6)): hull.ribbon(body, [(s * 0.9, y, z0 + (z1 - z0) * k / 8) for k in range(9)], 0.014, dark, 0.004)
    block(body, (hull.side_x(1.24, 1.15, s, 0.05), 1.10, 1.15), (0.14, 0.03, 0.34), dark, 0.01)
    block(body, (hull.side_x(1.24, 2.35, s, 0.05), 1.05, 2.35), (0.14, 0.03, 0.34), dark, 0.01)
    lathe(body, (hull.side_x(1.7, -1.35, s) - s * 0.01, 1.7, -1.35), [(0.17, 0), (0.17, 0.012), (0.12, 0.014), (0.0, 0.014)], 'White', (s, 0, 0), 16)
    lathe(body, (hull.side_x(1.7, -1.35, s) + s * 0.004, 1.7, -1.35), [(0.12, 0), (0.12, 0.012), (0.0, 0.012)], 'ClothNavy', (s, 0, 0), 16)
    lathe(body, (hull.side_x(1.7, -1.35, s) + s * 0.016, 1.7, -1.35), [(0.055, 0), (0.055, 0.008), (0.0, 0.008)], 'Hazard', (s, 0, 0), 12)

foil(body, [((0, 2.18, -5.25), (0, 2.18, -6.35), 0.18, (1, 0, 0)), ((0, 2.7, -5.60), (0, 2.7, -6.50), 0.15, (1, 0, 0)), ((0, 3.35, -6.02), (0, 3.35, -6.72), 0.11, (1, 0, 0)), ((0, 3.55, -6.18), (0, 3.55, -6.76), 0.08, (1, 0, 0))], upper, 0, 1, {2: 'Hazard'})
foil(body, [((0, 2.12, -5.45), (0, 2.12, -6.2), 0.14, (1, 0, 0)), ((0, 1.62, -5.95), (0, 1.62, -6.3), 0.07, (1, 0, 0))], upper)
lathe(body, (-0.02, 3.12, -6.12), [(0.0, 0), (0.14, 0.0), (0.14, 0.14), (0.09, 0.2), (0.05, 0.24)], dark, (-1, 0, 0), 10)

roof = hull.top_y(0, -0.55)
bm = bmesh.new()
rows = []
for z, w, h in ((0.02, 0.22, 0.04), (-0.12, 0.36, 0.20), (-0.55, 0.42, 0.30), (-1.1, 0.40, 0.27), (-1.75, 0.26, 0.10), (-2.0, 0.14, 0.02)):
    y = hull.top_y(0, z)
    rows.append([bm.verts.new(P(x * w, y - 0.08 + (h + 0.08) * k, z)) for x, k in ((-1.25, 0), (-1, 0.72), (-0.55, 1), (0.55, 1), (1, 0.72), (1.25, 0))])
for a, b in zip(rows, rows[1:]):
    for k in range(5): bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    bm.faces.new((a[5], a[0], b[0], b[5]))
bm.faces.new(rows[0]), bm.faces.new(rows[-1])
bmesh.ops.bevel(bm, geom=list(bm.edges), offset=0.018, segments=1, profile=0.5, affect='EDGES')
body.absorb(closed(bm), [upper], angle=30)
rotor_z, rotor_y = -0.55, 3.72
lathe(body, (0, roof + 0.24, rotor_z), [(0.26, 0), (0.24, 0.07), (0.15, 0.12), (0.1, 0.15)], dark, seg=14)

chin = Vector((0, 1.52, 3.86))
lathe(body, (0, 1.70, 3.70), [(0.12, 0), (0.12, 0.16), (0.08, 0.2)], dark, (0, 0.2, 1), 12)
for s in (-1, 1):
    block(body, (s * 0.17, 1.60, 3.86), (0.17, 0.2, 0.24), dark, 0.04, None, 2)
    lathe(body, (s * 0.17, 1.60, 3.965), [(0.06, 0), (0.06, 0.03), (0.05, 0.034), (0.0, 0.03)], 'Glass' if False else 'CharLens', (0, 0, 1), 12)
for s in (-1, 1):
    hull.decal(body, [(3.55, 1.40), (3.25, 1.46), (2.75, 1.42), (2.35, 1.30), (2.45, 1.16), (2.9, 1.18), (3.35, 1.22), (3.58, 1.30)], 'Velvet', s, 0.006)
    for k in range(5):
        t = k / 5
        z0, z1 = 3.52 - t * 1.0, 3.52 - (t + 0.17) * 1.0
        top0, top1 = 1.415 + 0.035 * math.sin(math.pi * min(1, t * 1.5)) - 0.09 * max(0, t - 0.6), 1.415 + 0.035 * math.sin(math.pi * min(1, (t + 0.17) * 1.5)) - 0.09 * max(0, t - 0.43)
        hull.decal(body, [(z0, top0), (z1, top1), ((z0 + z1) / 2, top0 - 0.105)], 'White', s, 0.010, cuts=1)
        hull.decal(body, [(z0 - 0.1, 1.225 - t * 0.05), (z1 - 0.1, 1.21 - t * 0.05), ((z0 + z1) / 2 - 0.1, 1.30 - t * 0.05)], 'White', s, 0.010, cuts=1)
    hull.decal(body, [(3.02 + math.cos(2 * math.pi * k / 14) * 0.13, 1.63 + math.sin(2 * math.pi * k / 14) * 0.075) for k in range(14)], 'White', s, 0.007, cuts=1)
    hull.decal(body, [(3.05 + math.cos(2 * math.pi * k / 10) * 0.05, 1.63 + math.sin(2 * math.pi * k / 10) * 0.05) for k in range(10)], 'Red', s, 0.011, cuts=1)
    hull.decal(body, [(2.84, 1.735), (2.86, 1.70), (3.2, 1.625), (3.21, 1.665)], 'Black', s, 0.014, cuts=1)

turret_at = (0, hull.low_y(0, 3.05) - 0.02, 3.05)
turret = Part('Torre', turret_at)
lathe(turret, Vector(turret_at) + Vector((0, 0.05, 0)), [(0.24, 0), (0.24, -0.09), (0.18, -0.13), (0.0, -0.13)], dark, seg=16)
for s in (-1, 1): block(turret, Vector(turret_at) + Vector((s * 0.13, -0.17, 0.0)), (0.05, 0.22, 0.22), dark, 0.015)
gun_at = Vector(turret_at) + Vector((0, -0.21, 0.02))
gun = Part('Cano', gun_at)
block(gun, gun_at + Vector((0, 0, -0.02)), (0.19, 0.17, 0.46), 'MetalPlateDark', 0.03)
tube(gun, [gun_at + Vector((0, 0.0, 0.18)), gun_at + Vector((0, 0.0, 0.62))], 0.05, dark, 10)
tube(gun, [gun_at + Vector((0, 0.0, 0.6)), gun_at + Vector((0, 0.0, 1.22))], 0.032, dark, 8)
lathe(gun, gun_at + Vector((0, 0, 1.18)), [(0.05, 0), (0.05, 0.12), (0.034, 0.124), (0.03, 0.05), (0.0, 0.05)], 'Black', (0, 0, 1), 10, capped=False)
tube(gun, curve([gun_at + Vector((0.09, 0.03, -0.1)), gun_at + Vector((0.2, 0.05, -0.18)), gun_at + Vector((0.16, 0.2, -0.3))], 3), 0.035, 'BrassDark', 6)

for s in (-1, 1):
    leg_top = Vector((s * 0.55, 1.10, 1.45))
    tube(body, [leg_top, (s * 0.98, 0.55, 1.35)], 0.06, dark, 8)
    tube(body, [(s * 0.5, 1.0, 0.75), (s * 0.95, 0.56, 1.28)], 0.035, dark, 6)
    tube(body, [(s * 0.98, 0.62, 1.35), (s * 1.02, 0.30, 1.35)], 0.05, steel, 8)
    tire(body, (s * 1.12, 0.29, 1.35), 0.29, 0.18)
tube(body, [(0, 1.85, -4.75), (0, 0.62, -5.25)], 0.05, dark, 8)
tube(body, [(0, 1.88, -5.2), (0, 0.9, -5.13)], 0.03, steel, 6)
for s in (-1, 1): tube(body, [(0, 0.62, -5.25), (s * 0.085, 0.55, -5.27), (s * 0.085, 0.21, -5.32)], 0.024, steel, 6)
tire(body, (0, 0.21, -5.32), 0.21, 0.12)
tube(body, [(0, hull.top_y(0, -3.4) - 0.02, -3.4), (0, hull.top_y(0, -3.4) + 0.38, -3.55)], [0.014, 0.006], dark, 5)
for s in (-1, 1):
    for z in (1.42, 1.54): pass

hub = Part('Rotor', (0, rotor_y, rotor_z))
lathe(hub, (0, roof + 0.3, rotor_z), [(0.07, 0), (0.07, rotor_y - roof - 0.24)], steel, seg=10)
lathe(hub, (0, roof + 0.46, rotor_z), [(0.07, 0), (0.19, 0.01), (0.19, 0.05), (0.07, 0.065)], dark, seg=14)
lathe(hub, (0, rotor_y - 0.08, rotor_z), [(0.0, 0), (0.16, 0.0), (0.23, 0.04), (0.23, 0.11), (0.16, 0.15), (0.12, 0.2), (0.0, 0.24)], dark, seg=16)
for k in range(5):
    a = math.radians(k * 72)
    d, side, c = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a))), Vector((0, 0, rotor_z))
    tube(hub, [c + d * 0.17 + side * 0.07 + Vector((0, roof + 0.5, 0)), c + d * 0.27 + side * 0.1 + Vector((0, rotor_y - 0.04, 0))], 0.015, steel, 5)


def blade(name, length, chord, tip='Hazard'):
    part = Part(name, (0, rotor_y, rotor_z))
    block(part, (0, rotor_y, rotor_z + 0.38), (0.13, 0.085, 0.38), steel, 0.02)
    block(part, (0, rotor_y, rotor_z + 0.60), (0.19, 0.06, 0.22), dark, 0.018)
    wing(part, [((0, rotor_y, rotor_z + r), c, h, (math.cos(math.radians(tw)), math.sin(math.radians(tw)), 0), (0, 1, 0)) for r, c, h, tw in ((0.64, 0.17, 0.05, -9), (0.9, chord, 0.05, -8), (2.6, chord, 0.045, -5), (length - 0.55, chord, 0.04, -3), (length - 0.36, chord, 0.04, -3), (length - 0.08, chord, 0.036, -2), (length, chord * 0.6, 0.02, -2))], 'CharLens', {3: 'White', 4: tip, 5: tip})
    return part.build()


tail_at = (-0.27, 3.12, -6.12)
tail = Part('RotorCauda', tail_at)
lathe(tail, (-0.23, 3.12, -6.12), [(0.045, 0), (0.045, 0.08), (0.08, 0.09), (0.08, 0.13), (0.0, 0.16)], steel, (-1, 0, 0), 10)
for k in range(4):
    a = math.radians(k * 90 + 20)
    d, s = Vector((0, math.cos(a), math.sin(a))), Vector((0, -math.sin(a), math.cos(a)))
    ahead = (s * 0.97 + Vector((-0.24, 0, 0))).normalized()
    c = Vector((-0.33, 3.12, -6.12))
    tube(tail, [c + d * 0.04, c + d * 0.2], 0.028, dark, 6)
    wing(tail, [(c + d * r, chord, 0.024, ahead, (1, 0, 0)) for r, chord in ((0.15, 0.1), (0.24, 0.17), (0.62, 0.17), (0.74, 0.17), (0.92, 0.17), (0.96, 0.11))], 'CharLens', {2: 'White', 3: 'Red', 4: 'Red'})

lens = Part('Lanternas')
lathe(lens, (0, 0.95, 2.42), [(0.0, 0.0), (0.09, 0.0), (0.075, 0.03), (0.0, 0.04)], 'Flash', (0, -0.35, 0.93), 12)
lathe(body, (0, 0.96, 2.40), [(0.0, -0.1), (0.08, -0.08), (0.11, 0.0), (0.105, 0.03), (0.092, 0.03), (0.09, 0.0)], dark, (0, -0.35, 0.93), 12, capped=False)
parts = [body.build(), inside.build(), glass.build(), screen.build(), lens.build(), turret.build(), gun.build(), hub.build(), blade('Pa', 4.9, 0.31), tail.build()]
parts += [handle('Manche', (0, 1.52, 0.96), tall=0.62), handle('Coletivo', (-0.34, 1.84, 0.62), tall=0.36, lean=(0, 0.16)), handle('Mira', (0, 1.36, 2.55), tall=0.42)]
parts += [lamp('LuzEsquerda', (-2.07, 1.45, -0.35), 'Red', (-1, 0, 0)), lamp('LuzDireita', (2.07, 1.45, -0.35), 'LeafLight', (1, 0, 0)), lamp('LuzCauda', (0, 3.35, -6.74), 'White', (0, 0, -1)), lamp('LuzTopo', (0, hull.top_y(0, -2.2) - 0.01, -2.2), 'Red', (0, 1, 0))]
for i, (x, y, z) in enumerate(seats):
    floor_at = 1.5 if i == 0 else 1.12
    parts += [empty('Banco%d' % i, (x, y, z)), empty('Banco%dPeE' % i, (-0.14, floor_at + 0.1, z + 0.62)), empty('Banco%dPeD' % i, (0.14, floor_at + 0.1, z + 0.62)), empty('Banco%dPorta' % i, (-1.5, 0.05, z + 1.35 if i == 0 else z + 0.9))]
parts += [empty('MaoDireita', (0, 2.16, 0.96)), empty('MaoEsquerda', (-0.34, 2.22, 0.78)), empty('Boca', gun_at + Vector((0, 0, 1.36))), empty('Farol', (0, 0.94, 2.5)), empty('EscapeE', (-0.98, 2.78, -2.55)), empty('EscapeD', (0.98, 2.78, -2.55))]
parts += [empty('Carga%d' % i, at) for i, at in enumerate([(-1.80, 1.20, -0.35), (1.80, 1.20, -0.35)])]
report(parts)
if 'exporta' in args: export('AR/heli_militar', parts)
if 'fotos' in args:
    pa = bpy.data.objects['Pa']
    for k in range(5):
        copy = pa.copy()
        copy.rotation_euler = (0, 0, math.radians(k * 72 + 28))
        bpy.context.scene.collection.objects.link(copy)
    pa.hide_render = True
    for i, at in enumerate([(-1.80, 1.20, -0.35), (1.80, 1.20, -0.35)]):
        load = Part('Arma%d' % i)
        missile(load, at, 1.5, 0.085)
        load.build()
    views = {'a': ((6.5, 3.6, 7.5), (0, 1.9, -0.6), 48), 'b': ((-9.5, 2.4, -0.8), (0, 2.0, -1.0), 58), 'c': ((-6.0, 4.6, -9.0), (0, 1.8, -1.2), 46), 'd': ((0, 1.9, 9.5), (0, 1.9, 0), 42), 'e': ((0.01, 15, -1.0), (0, 1.0, -1.05), 50), 'f': ((3.0, 3.0, 4.2), (0, 2.0, 1.2), 50), 'g': ((0, 2.72, 0.55), (0, 2.5, 4), 88), 'h': ((-2.6, 1.0, 6.2), (0, 1.5, 2.4), 46), 'i': ((0, 2.28, 2.11), (0, 2.1, 5), 88)}
    pose(views, 'heli_militar', [a for a in args if a in views])
