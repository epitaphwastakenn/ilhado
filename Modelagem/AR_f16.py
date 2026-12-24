from AR_kit import *

reset()
upper, lower, accent, patchy, cone = 'MetalPlate', 'RockLight', 'ClothRed', 'SlateRock', 'MetalPlateDark'
S = shape_ring
rings = [
    S(6.35, 0.045, 1.745, 1.70, 1.655), S(6.05, 0.115, 1.83, 1.71, 1.585), S(5.35, 0.26, 1.98, 1.715, 1.43), S(4.45, 0.405, 2.10, 1.72, 1.30),
    S(3.72, 0.49, 2.17, 1.72, 1.235, 2.1, 2.2), S(3.52, 0.505, 2.19, 1.72, 1.225, 2.1, 2.2, (0.2, 2.165, 2.215)), S(3.05, 0.54, 2.2, 1.72, 1.205, 2.1, 2.3, (0.315, 2.14, 2.50)),
    S(2.45, 0.57, 2.2, 1.72, 1.19, 2.1, 2.4, (0.385, 2.12, 2.80)), S(1.75, 0.60, 2.2, 1.72, 1.18, 2.1, 2.5, (0.405, 2.12, 2.90)), S(1.05, 0.63, 2.2, 1.72, 1.17, 2.1, 2.5, (0.385, 2.13, 2.80)),
    S(0.45, 0.67, 2.2, 1.71, 1.16, 2.2, 2.5, (0.30, 2.18, 2.58)), S(0.18, 0.69, 2.2, 1.71, 1.155, 2.2, 2.5, (0.26, 2.22, 2.5)), S(-0.1, 0.71, 2.47, 1.70, 1.15, 2.0, 2.5),
    S(-1.2, 0.76, 2.38, 1.69, 1.12, 2.1, 2.5), S(-2.5, 0.74, 2.31, 1.69, 1.13, 2.1, 2.4), S(-3.7, 0.63, 2.24, 1.69, 1.17, 2.0, 2.2), S(-4.45, 0.55, 2.20, 1.69, 1.19), S(-4.75, 0.53, 2.18, 1.69, 1.20)]


def zones(tag):
    i, j = tag
    if i == -1 or i in (0, 1): return cone
    if i == -2: return 'MetalDark'
    if 5 <= i <= 10 and j <= 2: return 'vidro'
    if i == 2 and j <= 4: return upper
    if j >= 5: return lower
    if i in (12, 13, 14) and j <= 3: return patchy
    return upper


hull = Hull(rings, zones, 2, [(5, 11, 3)])
hull.inset('vidro', 0.034, 'ClothBlack', 0.004)
canopy_at = (0, 2.3, 0.2)
body, inside, frame, glass, screen = Part('Corpo'), Part('Interior'), Part('CanopiArco', canopy_at), Part('Vidro', canopy_at), Part('Tela')
skin = lambda n, c: n not in ('vidro', 'ClothBlack') or n == 'ClothBlack' and c.z > 3.5 and c.y < 2.24
hull.emit(body, skin)
hull.emit(frame, lambda n, c: not skin(n, c) and n != 'vidro')
hull.emit(frame, lambda n, c: not skin(n, c) and n != 'vidro', 'Rubber', 0.03, True)
hull.emit(glass, lambda n, c: n == 'vidro', 'Glass')
hull.emit(inside, lambda n, c: n != 'vidro' and skin(n, c) and 0.1 < c.z < 3.45 and c.y > 1.3, 'StoneBlockDark', 0.05, True)
hull.rim(inside, skin, 'Rubber', 0.055)
hull.floor(inside, 1.36, [3.35, 3.0, 2.5, 2.0, 1.5, 1.0, 0.5, 0.2], 'MetalPlateDark')
hull.wall(inside, 3.30, 'MetalPlateDark', False, 1.36, 0.06, 1.75, 2.12)
hull.wall(inside, 0.72, 'MetalPlateDark', True, 1.36, 0.06, 1.75, 2.12)
block(inside, (0, 2.1, 0.45), (0.5, 0.1, 0.62), 'MetalPlateDark', 0.02)
seat_at = (0, 1.74, 1.55)
lounge(inside, 0, 1.74, 1.55, 0.48)
desk(inside, screen, 0, 1.93, 2.62, 0.72, glassy=glass)
for s in (-1, 1):
    block(inside, (s * 0.385, 1.80, 1.85), (0.17, 0.09, 1.25), 'MetalPlateDark', 0.02)
    for k in range(5): block(inside, (s * 0.385, 1.852, 1.45 + k * 0.2), (0.1, 0.016, 0.11), ('Black', 'MetalPlate', 'ClothBlack', 'Hazard', 'MetalPlate')[k], 0.004)

for s in (-1, 1):
    lead = [flat(s * 0.60, 1.74, 0.62, -2.62, 0.17, 0), flat(s * 1.1, 1.735, 0.28, -2.62, 0.15), flat(s * 3.45, 1.71, -1.30, -2.60, 0.075), flat(s * 4.0, 1.705, -1.68, -2.58, 0.06)]
    foil(body, lead, upper, 0, 0.8, {2: accent}, cone)
    flap = Part('FlapE' if s < 0 else 'FlapD', (s * 1.4, 1.735, -2.02))
    span = lead[:3]
    root_flap = [flat(s * 0.78, 1.738, 0.50, -2.62, 0.163), flat(s * 1.1, 1.735, 0.28, -2.62, 0.15), flat(s * 3.4, 1.71, -1.27, -2.60, 0.076)]
    foil(flap, root_flap, upper, 0.815, 1.0)
    globals()['flap%d' % s] = flap
    foil(body, [flat(s * 3.42, 1.711, -1.29, -2.60, 0.075), flat(s * 4.0, 1.705, -1.68, -2.58, 0.06)], accent, 0.8, 1.0)
    slab(body, [(s * 0.40, 3.35), (s * 0.62, 2.9), (s * 0.80, 1.9), (s * 1.02, 0.95), (s * 1.28, 0.16), (s * 0.55, 0.1), (s * 0.4, 1.5)], 1.755, 0.05, upper, 0.016)
    tube(body, [(s * 4.03, 1.705, -1.35), (s * 4.03, 1.705, -2.95)], 0.045, cone, 8)
    foil(body, [((s * 0.36, 1.24, -2.75), (s * 0.36, 1.24, -3.75), 0.05, (1, 0, 0)), ((s * 0.62, 0.80, -3.15), (s * 0.62, 0.80, -3.72), 0.03, (1, 0, 0))], lower)
    block(body, (s * 0.56, 1.70, -3.95), (0.42, 0.30, 1.55), upper, 0.06, None, 2, (0.75, 0.86))
    stab = Part('EstabE' if s < 0 else 'EstabD', (s * 0.62, 1.68, -4.12))
    foil(stab, [flat(s * 0.66, 1.68, -3.42, -4.92, 0.10, 0), flat(s * 2.0, 1.50, -4.30, -5.05, 0.05, 0), flat(s * 2.22, 1.47, -4.46, -5.04, 0.035, 0)], upper, 0, 1, {1: accent})
    globals()['stab%d' % s] = stab
    for x, z in ((1.95, -1.25), (2.95, -1.75)):
        block(body, (s * x, 1.60, z), (0.075, 0.2, 0.95), upper, 0.02, None, 1, (1, 1.12))

fin = [((0, 2.18, -1.95), (0, 2.18, -4.62), 0.15, (1, 0, 0)), ((0, 2.55, -2.62), (0, 2.55, -4.66), 0.12, (1, 0, 0)), ((0, 4.02, -3.86), (0, 4.02, -4.92), 0.07, (1, 0, 0)), ((0, 4.34, -4.10), (0, 4.34, -4.96), 0.055, (1, 0, 0))]
foil(body, fin, upper, 0, 0.72, {2: accent}, None)
foil(body, [((0, 2.18, -1.95), (0, 2.18, -4.62), 0.15, (1, 0, 0)), ((0, 2.5, -2.55), (0, 2.5, -4.66), 0.125, (1, 0, 0))], upper, 0.72, 1)
foil(body, fin[2:], accent, 0.72, 1)
rudder = Part('Leme', (0, 3.2, -4.02))
foil(rudder, [((0, 2.53, -2.60), (0, 2.53, -4.66), 0.12, (1, 0, 0)), ((0, 4.0, -3.85), (0, 4.0, -4.92), 0.07, (1, 0, 0))], upper, 0.735, 1)
block(body, (0, 2.32, -4.35), (0.22, 0.3, 1.1), upper, 0.05, None, 2, (0.6, 0.9))
nozzle(body, (0, 1.69, -4.72), 0.53, 0.72)


def mouth(z, w, top, bot, power=2.6):
    out = []
    for k in range(16):
        a = 2 * math.pi * k / 16
        s, c = math.sin(a), math.cos(a)
        out.append((w * math.copysign(abs(s) ** (2 / power), s), (top + bot) / 2 + (top - bot) / 2 * math.copysign(abs(c) ** (2 / power), c), z))
    return out


scoop(body, [mouth(2.42, 0.47, 1.165, 0.70), mouth(2.26, 0.49, 1.20, 0.685), mouth(1.4, 0.52, 1.24, 0.69), mouth(0.2, 0.55, 1.28, 0.76), mouth(-1.2, 0.54, 1.34, 0.92), mouth(-2.3, 0.45, 1.4, 1.1)], lower, cone, deep=0.9)
block(body, (0, 1.19, 1.9), (0.42, 0.1, 1.0), lower, 0.03)
tube(body, [(0, 1.70, 6.3), (0, 1.70, 6.95)], [0.026, 0.01], 'MetalLight', 6)
for s in (-1, 1): block(body, (hull.side_x(1.95, 3.6, s, 0.01), 1.95, 3.6), (0.03, 0.03, 0.16), cone, 0.008)
gun = (hull.side_x(2.02, 1.2, -1), 2.02, 1.35)
block(body, (gun[0] - 0.005, 2.0, 1.62), (0.05, 0.11, 0.5), 'MetalDark', 0.02)
tube(body, [(gun[0] - 0.02, 2.0, 1.6), (gun[0] - 0.02, 2.0, 1.95)], 0.026, 'Black', 7)
for z in (4.75, 3.62, -0.6, -2.2, -3.55):
    ring = [(math.sin(math.radians(a)) * 0.9, 1.72 + math.cos(math.radians(a)) * 0.9, z) for a in range(-118, 119, 12)]
    hull.ribbon(body, ring, 0.013, 'MetalPlateDark', 0.0035)
for s in (-1, 1):
    hull.ribbon(body, [(s * 0.5, 2.24, z) for z in (-0.7, -1.2, -1.7, -2.1)], 0.012, 'MetalPlateDark', 0.0035)
    roundel(lambda o, c, l, s=s: hull.decal(body, o, c, s, l), -0.72, 1.98, 0.17) if False else None


def on_wing(outline, tone, lift, sign):
    bm = bmesh.new()
    skin_tree = BVHTree.FromBMesh(body.bm)
    ring = [bm.verts.new((u, v, 0)) for u, v in outline]
    bm.faces.new(ring)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    for v in bm.verts:
        hit = skin_tree.ray_cast(P(v.co.x, 2.6 if sign > 0 else 0.4, v.co.y), Vector((0, 0, -sign)))
        v.co = P(v.co.x, U(hit[0]).y + sign * lift, v.co.y)
    bm.normal_update()
    if sum(U(f.normal).y for f in bm.faces) * sign < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    body.absorb(bm, [tone], angle=70)


for s in (-1, 1): roundel(lambda o, c, l: on_wing(o, c, l, 1), s * 2.35, -1.35, 0.33)

antiglare(hull, body, 3.60, 4.70, 0.27, 0.20)
teeth = 'White'
for s in (-1, 1):
    jaw = [(5.62, 1.60), (5.2, 1.64), (4.55, 1.62), (3.9, 1.55), (3.62, 1.44), (3.85, 1.36), (4.5, 1.42), (5.15, 1.50)]
    hull.decal(body, [(z, y) for z, y in jaw], 'Velvet', s, 0.010, fine=0.05)
    for k in range(6):
        t = k / 6
        z0, z1 = 5.42 - t * 1.62, 5.42 - (t + 0.13) * 1.62
        y0 = 1.625 - max(0, t - 0.35) * 0.09
        hull.decal(body, [(z0, y0), (z1, y0 - 0.004), ((z0 + z1) / 2, y0 - 0.085)], teeth, s, 0.017, fine=0.05)
        b0 = 1.475 - t * 0.075
        hull.decal(body, [(z0 - 0.12, b0), (z1 - 0.12, b0 - 0.012), ((z0 + z1) / 2 - 0.12, b0 + 0.065)], teeth, s, 0.017, fine=0.05)
    hull.decal(body, [(4.98 + math.cos(2 * math.pi * k / 14) * 0.13, 1.80 + math.sin(2 * math.pi * k / 14) * 0.062) for k in range(14)], 'White', s, 0.010, fine=0.05)
    hull.decal(body, [(5.0 + math.cos(2 * math.pi * k / 10) * 0.045, 1.80 + math.sin(2 * math.pi * k / 10) * 0.045) for k in range(10)], 'Black', s, 0.016, fine=0.05)
    hull.decal(body, [(4.80, 1.875), (4.82, 1.845), (5.14, 1.80), (5.16, 1.83)], 'Black', s, 0.022, fine=0.05)

def under(x, z): return hull.low_y(x, z)


front = leg('TremF', (0, 0.80, 1.35), (0, 0.23, 1.45), 0.23, 0.13, lower, False, ((0.2, 0.60, 1.1), (0.025, 0.26, 0.55), None), (0, 0.80, 0.85))
rear = [leg('TremE' if s < 0 else 'TremD', (s * 0.5, under(0.5, -0.95) + 0.08, -0.95), (s * 1.02, 0.27, -1.0), 0.27, 0.17, lower, False, ((s * 0.58, under(0.58, -0.55) - 0.12, -0.55), (0.3, 0.34, 0.025), None), (s * 0.48, under(0.48, -0.35) + 0.06, -0.35)) for s in (-1, 1)]
parts = [body.build(), inside.build(), frame.build(), glass.build(), screen.build(), front] + rear
parts += [globals()['flap%d' % s].build() for s in (-1, 1)] + [globals()['stab%d' % s].build() for s in (-1, 1)] + [rudder.build()]
parts += [handle('Manche', (0.02, 1.38, 2.0), tall=0.52), handle('Manete', (-0.36, 1.83, 1.95), tall=0.13)]
parts += [flame('Fogo0', (0, 1.69, -5.35), 0.40, 2.1)]
parts += [lamp('LuzEsquerda', (-4.05, 1.72, -1.42), 'Red', (-1, 0, 0)), lamp('LuzDireita', (4.05, 1.72, -1.42), 'LeafLight', (1, 0, 0)), lamp('LuzCauda', (0, 4.2, -4.98), 'White', (0, 0, -1)), lamp('LuzTopo', (0, 2.42, -1.0), 'Red', (0, 1, 0))]
parts += [empty('Banco0', seat_at), empty('Banco0PeE', (-0.14, 1.46, 2.12)), empty('Banco0PeD', (0.14, 1.46, 2.12)), empty('Banco0Porta', (-1.5, 0.05, 1.9)), empty('MaoDireita', (0.02, 1.92, 2.0)), empty('MaoEsquerda', (-0.36, 1.98, 1.95))]
parts += [empty('Canhao', (gun[0] - 0.02, 2.0, 2.0)), empty('Trem0', (0, 0, 1.45)), empty('Trem1', (-1.02, 0, -1.0)), empty('Trem2', (1.02, 0, -1.0))]
parts += [empty('Carga%d' % i, at) for i, at in enumerate([(-4.03, 1.705, -2.0), (4.03, 1.705, -2.0), (-2.95, 1.40, -1.75), (2.95, 1.40, -1.75), (-1.95, 1.32, -1.25), (1.95, 1.32, -1.25)])]
parts += [empty('Farol', (0, 0.72, 1.6)), empty('Fumaca', (0, 2.1, -3.6))]
shrink(parts, [(0, 0), (0.6, 0.57), (4.1, 3.27)], [(-7.5, -5.4), (0.1, 0.1), (3.4, 3.2), (6.95, 5.6)], (-0.75, 0.8, [(0, 0), (2.3, 2.3), (4.4, 3.5)]), {'TremF': 'TremF', 'TremE': 'TremE', 'TremD': 'TremD', 'Trem0': 'TremF', 'Trem1': 'TremE', 'Trem2': 'TremD'})
report(parts)
if 'exporta' in args: export('AR/f16', parts)
if 'fotos' in args:
    keep = [Part('Missil%d' % i) for i in range(6)]
    for i, load in enumerate(keep): (missile if i < 4 else bomb)(load, U(bpy.data.objects['Carga%d' % i].location))
    for k in keep: k.build()
    bpy.data.objects['Fogo0'].hide_render = 'fogo' not in args
    views = {'a': ((7.5, 3.6, 9.5), (0, 1.9, 0.3), 42), 'b': ((-9.5, 2.4, 1.5), (0, 1.9, 0.2), 52), 'c': ((-7.5, 5.2, -9.5), (0, 1.8, -0.6), 42), 'd': ((0, 2.2, 13), (0, 1.9, 0), 38), 'e': ((0.01, 17, 0.4), (0, 1.0, 0.3), 42), 'f': ((3.6, 3.4, 3.4), (0, 2.1, 1.7), 45), 'g': ((0, 2.50, 1.68), (0, 2.25, 4), 88), 'h': ((-3.4, 1.3, 7.4), (0, 1.6, 3.4), 45), 'i': ((-5.5, 0.6, -4.5), (0, 1.5, -0.5), 60)}
    pose(views, 'f16', [a for a in args if a in views])
