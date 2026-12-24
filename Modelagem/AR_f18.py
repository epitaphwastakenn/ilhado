from AR_kit import *

reset()
upper, lower, accent, stripe, cone = 'RockLight', 'StoneBlock', 'ClothNavy', 'ClothYellow', 'MetalPlateDark'
S = shape_ring
rings = [
    S(7.05, 0.045, 1.745, 1.70, 1.655), S(6.75, 0.12, 1.83, 1.71, 1.58), S(6.05, 0.27, 1.98, 1.715, 1.44), S(5.35, 0.385, 2.09, 1.72, 1.32),
    S(4.86, 0.45, 2.15, 1.72, 1.26, 2.1, 2.2), S(4.68, 0.47, 2.17, 1.72, 1.245, 2.1, 2.2, (0.2, 2.145, 2.2)), S(4.2, 0.51, 2.2, 1.72, 1.22, 2.1, 2.3, (0.33, 2.13, 2.52)),
    S(3.55, 0.54, 2.2, 1.72, 1.2, 2.1, 2.4, (0.39, 2.12, 2.84)), S(2.9, 0.56, 2.2, 1.72, 1.19, 2.1, 2.5, (0.405, 2.12, 2.93)), S(2.2, 0.59, 2.2, 1.72, 1.18, 2.1, 2.5, (0.40, 2.13, 2.95)),
    S(1.5, 0.63, 2.2, 1.71, 1.18, 2.2, 2.6, (0.35, 2.17, 2.78)), S(1.12, 0.67, 2.2, 1.71, 1.17, 2.2, 2.6, (0.31, 2.2, 2.68)), S(0.85, 0.70, 2.64, 1.71, 1.17, 1.8, 2.6),
    S(0.0, 0.80, 2.52, 1.70, 1.16, 1.9, 2.8), S(-1.2, 0.96, 2.40, 1.69, 1.15, 2.2, 3.0), S(-2.6, 1.02, 2.30, 1.69, 1.16, 2.5, 3.0), S(-4.0, 1.0, 2.20, 1.69, 1.2, 2.8, 3.0), S(-4.9, 0.94, 2.12, 1.69, 1.25, 2.9, 3.0), S(-5.12, 0.92, 2.10, 1.69, 1.27, 2.9, 3.0)]


def zones(tag):
    i, j = tag
    if i == -1 or i in (0, 1): return cone
    if i == -2: return 'MetalDark'
    if 5 <= i <= 10 and j <= 2: return 'vidro'
    if i in (12, 13, 14, 15) and j <= 1: return accent
    if j >= 5: return lower
    return upper


hull = Hull(rings, zones, 2, [(5, 11, 3)])
hull.inset('vidro', 0.034, 'ClothBlack', 0.004)
canopy_at = (0, 2.32, 1.14)
body, inside, frame, glass, screen = Part('Corpo'), Part('Interior'), Part('CanopiArco', canopy_at), Part('Vidro', canopy_at), Part('Tela')
skin = lambda n, c: n not in ('vidro', 'ClothBlack') or n == 'ClothBlack' and c.z > 4.66 and c.y < 2.2
hull.emit(body, skin)
hull.emit(frame, lambda n, c: not skin(n, c) and n != 'vidro')
hull.emit(frame, lambda n, c: not skin(n, c) and n != 'vidro', 'Rubber', 0.03, True)
hull.emit(glass, lambda n, c: n == 'vidro', 'Glass')
hull.emit(inside, lambda n, c: n != 'vidro' and skin(n, c) and 1.0 < c.z < 4.62 and c.y > 1.3, 'StoneBlockDark', 0.05, True)
hull.rim(inside, skin, 'Rubber', 0.055)
hull.floor(inside, 1.36, [4.5, 4.1, 3.6, 3.0, 2.4, 1.8, 1.3, 1.1], 'MetalPlateDark')
hull.wall(inside, 4.46, 'MetalPlateDark', False, 1.36, 0.06, 1.75, 2.10)
hull.wall(inside, 1.42, 'MetalPlateDark', True, 1.36, 0.06, 1.75, 2.14)
block(inside, (0, 2.12, 1.26), (0.52, 0.1, 0.4), 'MetalPlateDark', 0.02)
seats = [(0, 1.74, 3.42), (0, 1.80, 2.06)]
for x, y, z in seats: lounge(inside, x, y, z, 0.48, 0.78, 'ClothNavy')
desk(inside, screen, 0, 1.93, 4.40, 0.68, glassy=glass)
desk(inside, screen, 0, 1.99, 2.96, 0.68, hood=True)
for s in (-1, 1):
    for z in (3.62, 2.28):
        block(inside, (s * 0.39, 1.80, z), (0.16, 0.09, 1.06), 'MetalPlateDark', 0.02)
        for k in range(4): block(inside, (s * 0.39, 1.852, z - 0.3 + k * 0.2), (0.1, 0.016, 0.11), ('Black', 'MetalPlate', 'ClothBlack', 'Hazard')[k], 0.004)
tube(frame, [(math.sin(math.radians(a)) * 0.385, 2.13 + math.cos(math.radians(a)) * 0.77, 2.78) for a in range(-88, 89, 11)], 0.022, 'ClothBlack', 6)

made = {}
for s in (-1, 1):
    lead = [flat(s * 0.80, 1.90, 0.72, -2.30, 0.17), flat(s * 1.5, 1.88, 0.30, -2.28, 0.15), flat(s * 3.7, 1.80, -0.78, -2.16, 0.085), flat(s * 4.55, 1.77, -1.18, -2.10, 0.06)]
    foil(body, lead, upper, 0, 0.78, {2: accent}, cone)
    flap = Part('FlapE' if s < 0 else 'FlapD', (s * 1.6, 1.88, -1.70))
    foil(flap, [flat(s * 1.06, 1.89, 0.5, -2.29, 0.16), flat(s * 1.5, 1.88, 0.30, -2.28, 0.15), flat(s * 3.65, 1.80, -0.76, -2.16, 0.086)], upper, 0.795, 1.0)
    made['flap%d' % s] = flap
    foil(body, [flat(s * 3.67, 1.801, -0.765, -2.16, 0.085), flat(s * 4.55, 1.77, -1.18, -2.10, 0.06)], accent, 0.78, 1.0)
    slab(body, [(s * 0.36, 4.3), (s * 0.56, 3.95), (s * 0.78, 3.2), (s * 1.02, 2.3), (s * 1.36, 1.3), (s * 1.66, 0.62), (s * 1.74, 0.12), (s * 0.7, 0.0), (s * 0.4, 1.8)], 1.93, 0.055, upper, 0.018)
    tube(body, [(s * 4.58, 1.77, -0.75), (s * 4.58, 1.77, -2.45)], 0.045, cone, 8)
    stab = Part('EstabE' if s < 0 else 'EstabD', (s * 0.92, 1.62, -4.55))
    foil(stab, [flat(s * 0.96, 1.62, -3.75, -5.40, 0.11), flat(s * 2.55, 1.56, -4.85, -5.80, 0.055), flat(s * 2.8, 1.55, -5.05, -5.82, 0.04)], upper, 0, 1, {1: accent})
    made['stab%d' % s] = stab
    up = Vector((math.cos(math.radians(20)), -s * math.sin(math.radians(20)) * -1, 0))
    side = Vector((s * math.sin(math.radians(20)), math.cos(math.radians(20)), 0))
    normal = Vector((math.cos(math.radians(20)), -s * math.sin(math.radians(20)), 0))
    base = Vector((s * 0.70, 2.16, 0))

    def fin(h, a, b, thick, base=base, side=side, normal=normal):
        p = base + side * h
        return ((p.x, p.y, a), (p.x, p.y, b), thick, normal)

    whole = [fin(-0.05, -1.72, -3.95, 0.15), fin(0.35, -2.05, -4.02, 0.13), fin(1.55, -3.12, -4.32, 0.08), fin(1.95, -3.44, -4.40, 0.06)]
    foil(body, whole, accent, 0, 0.70, {1: accent, 2: stripe})
    foil(body, whole[:2], accent, 0.70, 1)
    foil(body, whole[2:], stripe, 0.70, 1)
    pivot = base + side * 0.95
    rudder = Part('LemeE' if s < 0 else 'LemeD', (pivot.x, pivot.y, -3.62))
    foil(rudder, [fin(0.37, -2.07, -4.02, 0.13), fin(1.53, -3.10, -4.32, 0.08)], accent, 0.715, 1)
    made['leme%d' % s] = rudder

    def mouth(z, inner, outer, top, bot, power=3.4, s=s):
        out = []
        for k in range(16):
            a = 2 * math.pi * k / 16
            u, c = math.sin(a), math.cos(a)
            out.append((s * ((inner + outer) / 2 + (outer - inner) / 2 * math.copysign(abs(u) ** (2 / power), u)), (top + bot) / 2 + (top - bot) / 2 * math.copysign(abs(c) ** (2 / power), c), z))
        return out if s > 0 else out[::-1]

    scoop(body, [mouth(1.02, 0.74, 1.24, 1.89, 1.24), mouth(0.86, 0.72, 1.27, 1.90, 1.21), mouth(0.2, 0.66, 1.29, 1.90, 1.18), mouth(-1.2, 0.6, 1.24, 1.89, 1.2), mouth(-2.5, 0.6, 1.08, 1.85, 1.3)], upper, cone, deep=0.8)
    nozzle(body, (s * 0.47, 1.68, -5.06), 0.43, 0.78, 14)
    for x, z in ((2.35, -0.75), (3.30, -1.10)): block(body, (s * x, 1.72, z), (0.08, 0.2, 0.9), upper, 0.02, None, 1, (1, 1.1))
    block(body, (s * 1.0, 1.98, 0.62), (0.5, 0.07, 0.5), upper, 0.02)
block(body, (0, 1.68, -5.1), (0.16, 0.42, 0.7), 'MetalPlateDark', 0.03)
tube(body, [(0, 1.70, 7.0), (0, 1.70, 7.5)], [0.026, 0.01], 'MetalLight', 6)
gun_y = hull.top_y(0, 5.95)
block(body, (0, gun_y - 0.012, 6.0), (0.11, 0.05, 0.42), 'MetalDark', 0.018, turn(pitch=8))
tube(body, [(0, gun_y + 0.012, 6.0), (0, gun_y - 0.02, 6.3)], 0.024, 'Black', 7)
for z in (6.0, 4.98, 0.72, -0.9, -2.4, -3.9):
    ring = [(math.sin(math.radians(a)) * 1.2, 1.72 + math.cos(math.radians(a)) * 1.0, z) for a in range(-112, 113, 12)]
    hull.ribbon(body, ring, 0.013, 'MetalPlateDark', 0.0035)
for s in (-1, 1): hull.ribbon(body, [(s * 0.9, 2.0, z) for z in (-2.0, -2.8, -3.6, -4.6)], 0.012, 'MetalPlateDark', 0.0035)


def on_wing(outline, tone, lift):
    bm = bmesh.new()
    tree = BVHTree.FromBMesh(body.bm)
    bm.faces.new([bm.verts.new((u, v, 0)) for u, v in outline])
    bmesh.ops.triangulate(bm, faces=bm.faces)
    for v in bm.verts:
        hit = tree.ray_cast(P(v.co.x, 2.8, v.co.y), Vector((0, 0, -1)))
        v.co = P(v.co.x, U(hit[0]).y + lift, v.co.y)
    bm.normal_update()
    if sum(U(f.normal).y for f in bm.faces) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    body.absorb(bm, [tone], angle=70)


for s in (-1, 1): roundel(lambda o, c, l: on_wing(o, c, l), s * 2.55, -0.80, 0.34)
for s in (-1, 1):
    hull.decal(body, [(6.1, 1.80), (4.3, 1.98), (3.4, 2.02), (3.4, 1.96), (4.3, 1.90), (6.05, 1.75)], stripe, s, 0.012, fine=0.1)
    hull.decal(body, [(6.0, 1.735), (4.3, 1.88), (3.4, 1.94), (3.4, 1.78), (4.3, 1.74), (5.95, 1.66)], accent, s, 0.012, fine=0.1)
antiglare(hull, body, 4.76, 5.74, 0.25, 0.17)

def under(x, z, drop=0.0): return hull.low_y(x, z) - drop


front = leg('TremF', (0, under(0, 3.75) + 0.08, 3.75), (0, 0.23, 3.95), 0.23, 0.11, lower, True, ((0.2, under(0.2, 3.45) - 0.15, 3.45), (0.025, 0.36, 0.6), None), (0, under(0, 3.2) + 0.06, 3.2))
rear = [leg('TremE' if s < 0 else 'TremD', (s * 0.78, under(0.78, -1.45) + 0.08, -1.45), (s * 1.30, 0.29, -1.75), 0.29, 0.18, lower, False, ((s * 0.66, under(0.66, -1.12) - 0.14, -1.12), (0.4, 0.36, 0.025), None), (s * 0.72, under(0.72, -0.9) + 0.06, -0.9)) for s in (-1, 1)]
parts = [body.build(), inside.build(), frame.build(), glass.build(), screen.build(), front] + rear
parts += [made[k].build() for k in ('flap-1', 'flap1', 'stab-1', 'stab1', 'leme-1', 'leme1')]
parts += [handle('Manche', (0.02, 1.38, 3.86), tall=0.52), handle('Manete', (-0.37, 1.83, 3.74), tall=0.13)]
parts += [flame('Fogo%d' % i, (s * 0.47, 1.68, -5.75), 0.33, 1.9) for i, s in enumerate((-1, 1))]
parts += [lamp('LuzEsquerda', (-4.60, 1.79, -0.9), 'Red', (-1, 0, 0)), lamp('LuzDireita', (4.60, 1.79, -0.9), 'LeafLight', (1, 0, 0)), lamp('LuzCauda', (0, 1.78, -5.46), 'White', (0, 0, -1)), lamp('LuzTopo', (0, hull.top_y(0, -1.0) - 0.01, -1.0), 'Red', (0, 1, 0))]
for i, (x, y, z) in enumerate(seats):
    parts += [empty('Banco%d' % i, (x, y, z)), empty('Banco%dPeE' % i, (-0.14, 1.46, z + 0.56)), empty('Banco%dPeD' % i, (0.14, 1.46, z + 0.56)), empty('Banco%dPorta' % i, (-1.75, 0.05, z + 0.9))]
parts += [empty('MaoDireita', (0.02, 1.92, 3.86)), empty('MaoEsquerda', (-0.37, 1.98, 3.74))]
parts += [empty('Canhao', (0, gun_y + 0.0, 6.4)), empty('Trem0', (0, 0, 3.95)), empty('Trem1', (-1.30, 0, -1.75)), empty('Trem2', (1.30, 0, -1.75))]
loads = [(-4.58, 1.77, -1.45), (4.58, 1.77, -1.45), (-3.30, 1.53, -1.10), (3.30, 1.53, -1.10), (-2.35, 1.44, -0.75), (2.35, 1.44, -0.75), (-0.42, 0.99, -0.6), (0.42, 0.99, -0.6)]
for s in (-1, 1): pass
parts += [empty('Carga%d' % i, at) for i, at in enumerate(loads)]
parts += [empty('Farol', (0, 1.1, 4.1)), empty('Fumaca', (0, 2.1, -3.9))]
shrink(parts, [(0, 0), (0.7, 0.665), (4.7, 3.73)], [(-7.7, -5.75), (0.9, 0.8), (4.8, 4.5), (7.5, 6.3)], (-0.35, 1.0, [(0, 0), (2.3, 2.3), (4.1, 3.4)]), {'TremF': 'TremF', 'TremE': 'TremE', 'TremD': 'TremD', 'Trem0': 'TremF', 'Trem1': 'TremE', 'Trem2': 'TremD'})
report(parts)
if 'exporta' in args: export('AR/f18', parts)
if 'fotos' in args:
    for i in range(len(loads)):
        load = Part('Arma%d' % i)
        (missile if i < 4 else bomb)(load, U(bpy.data.objects['Carga%d' % i].location))
        load.build()
    for i in (0, 1): bpy.data.objects['Fogo%d' % i].hide_render = 'fogo' not in args
    views = {'a': ((8.0, 3.8, 11.0), (0, 1.9, 0.5), 42), 'b': ((-10.5, 2.4, 1.0), (0, 1.9, 0.4), 60), 'c': ((-7.5, 5.2, -10.5), (0, 1.8, -0.8), 42), 'd': ((0, 2.2, 14), (0, 1.9, 0), 38), 'e': ((0.01, 18, 0.6), (0, 1.0, 0.5), 44), 'f': ((3.9, 3.6, 5.2), (0, 2.1, 2.9), 50), 'g': ((0, 2.50, 3.55), (0, 2.25, 6), 88), 'h': ((-3.4, 1.0, 7.4), (0, 1.6, 2.6), 52), 'i': ((-5.5, 0.5, -5.5), (0, 1.5, -0.5), 62), 'j': ((0, 2.56, 2.19), (0, 2.3, 5), 88)}
    pose(views, 'f18', [a for a in args if a in views])
