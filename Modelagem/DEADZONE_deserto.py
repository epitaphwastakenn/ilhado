from DEADZONE_predios import *
from ZONAS_carros import carcaca, onibus, bau


def car(k, x, z, yaw=0, color='ClothRed', burnt=False, flipped=False, pitch=0, roll=0, y=None): carcaca(k, x, z, yaw, 'carro', 'ClothRed' if burnt else color, burnt, tomba=180 if flipped else 90 if roll > 60 else 0, y=y, seed=int(abs(x * 3 + z)) + 1, falta=((0, 1),))

theme[0] = 'deserto'
F = -7.5
roof = F + 7.4


def mix(a, b, t): return tuple(a[i] + (b[i] - a[i]) * t for i in range(3))


def tint(x, z):
    n = noise.noise(Vector((x * 0.045 + 91, z * 0.045 + 17, 0))) * 0.5 + 0.5
    d = noise.noise(Vector((x * 0.19 + 5, z * 0.19 + 77, 0))) * 0.5 + 0.5
    weight = 1 - step(50, 67, math.hypot(x, z) + (n - 0.5) * 16)
    distance = math.hypot(x, z + 4)
    angle = math.atan2(x, z + 4)
    streak = math.sin(angle * 23) * 0.5 + math.sin(angle * 41 + 1.7) * 0.5
    c = mix((0.63, 0.52, 0.37), (0.5, 0.42, 0.32), n)
    c = mix(c, (0.24, 0.2, 0.17), (1 - step(34, 58, distance + streak * 9)) * 0.86)
    glass = 1 - step(20, 33, distance + streak * 3)
    c = mix(c, mix((0.18, 0.29, 0.22), (0.1, 0.16, 0.13), d), glass)
    return mix((0.93, 0.8, 0.56), c, weight)


def spot_at(k, kind, p, yaw=0.0, size=(1, 1, 1), tag=''):
    q = k.m @ Vector(p)
    base = k.m.to_3x3() @ Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
    return spot(kind, q.x, q.y, q.z, math.degrees(math.atan2(base.x, base.z)), size, tag)


def grounded(k, p):
    p = Vector(p)
    for _ in range(4):
        q = k.m @ p
        p.y += ground(q.x, q.z) + 0.02 - q.y
    return p


def natural(x, z): return crater(x, z, False)


def tendril(k, g, points, r=0.16, seed=1, color='RotFleshDark'):
    rng = random.Random(seed)
    pts = []
    for i in range(len(points) - 1):
        a, b = Vector(points[i]), Vector(points[i + 1])
        for s in range(5): pts.append(a.lerp(b, s / 5) + Vector((rng.uniform(-0.16, 0.16), rng.uniform(-0.03, 0.08), rng.uniform(-0.16, 0.16))))
    pts.append(Vector(points[-1]))
    n = len(pts)
    k.path(pts, [r * (1 - 0.82 * i / (n - 1)) * (1 + 0.16 * math.sin(i * 1.9 + seed)) for i in range(n)], 6, color)
    for i in range(1, n - 1, 3): g.blob(tuple(pts[i] + Vector((0, r * (1 - 0.8 * i / n) * 0.85, 0))), r * 0.42 * (1 - 0.6 * i / n), 'ToxicGlow', 0, 0.05, i)


def cylinder(k, x, y, z, r, h, state, seed, g, v, yaw=0):
    rng = random.Random(seed)
    ring = lambda yy, q, n=18: [(x + math.cos(math.tau * s / n) * q, yy, z + math.sin(math.tau * s / n) * q) for s in range(n)]
    k.rings([ring(y, r * 1.35), ring(y + 0.32, r * 1.3), ring(y + 0.5, r * 1.12), ring(y + 0.5, r * 0.98)], lambda i, s: 'MetalPlateDark' if i else 'Hazard' if s % 2 else 'Black', (True, True), True)
    top = y + h
    k.rings([ring(top, r * 1.12), ring(top + 0.4, r * 1.25), ring(top + 0.7, r * 0.8)], 'MetalPlateDark', (True, True), True)
    k.path([(x, top + 0.6, z), (x, top + 1.3, z), (x + 0.4, F + 7.0, z - 0.3)], 0.2 * r, 8, 'LabTeal')
    for a in (30, 150, 270): k.tube((x + math.cos(math.radians(a)) * r * 1.1, y + 0.4, z + math.sin(math.radians(a)) * r * 1.1), (x + math.cos(math.radians(a)) * r * 1.1, top + 0.1, z + math.sin(math.radians(a)) * r * 1.1), 0.06, None, 6, 'MetalLight')
    n = 18
    for s in range(n):
        for i in range(5):
            y0, y1 = y + 0.5 + (h - 0.5) * i / 5, y + 0.5 + (h - 0.5) * (i + 1) / 5
            if state == 'quebrado':
                cut = 1.2 + 1.7 * abs(math.sin(s * 0.9 + seed)) + rng.random() * 0.5
                if y0 - y > cut and i < 4: continue
                y1 = min(y1, y + cut + 0.4 * rng.random()) if i < 4 else y1
                if y1 <= y0: continue
            a, b = math.tau * s / n, math.tau * (s + 1) / n
            v.face([(x + math.cos(a) * r, y0, z + math.sin(a) * r), (x + math.cos(b) * r, y0, z + math.sin(b) * r), (x + math.cos(b) * r, y1, z + math.sin(b) * r), (x + math.cos(a) * r, y1, z + math.sin(a) * r)], 'Glass', True, True)
    if state == 'cheio':
        with k.frame(x, y + h * 0.5, z, yaw, 0, 6): specimen(k, h * 0.34, seed)
        for i in range(9): g.blob((x + rng.uniform(-0.6, 0.6) * r, y + rng.uniform(0.7, h - 0.3), z + rng.uniform(-0.6, 0.6) * r), 0.05 + rng.random() * 0.07, 'ToxicGlow', 0)
        g.rings([ring(y + 0.51, r * 0.94), ring(y + 0.54, 0.05)], 'ToxicGlow', (False, False))
        g.rings([ring(top - 0.02, r * 0.94), ring(top - 0.04, 0.05)], 'ToxicLight', (False, False))
        v.rings([ring(y + 0.55, r * 0.9), ring(top - 0.1, r * 0.9)], 'ToxicLight', (False, False), True)
    k.solid(Matrix(), [(x + math.cos(math.tau * s / 10) * r * 1.28, yy, z + math.sin(math.tau * s / 10) * r * 1.28) for s in range(10) for yy in (y, (top if state == 'cheio' else y + 0.5))])


def specimen(k, s, seed):
    c = 'RotSkinDark'
    k.blob((0, 0.42 * s, 0), (0.2 * s, 0.34 * s, 0.17 * s), c, 1, 0.03, seed, True)
    k.blob((0, 0.98 * s, 0.05 * s), (0.17 * s, 0.2 * s, 0.18 * s), c, 1, 0.03, seed, True)
    for e in (-1, 1):
        k.path([(e * 0.2 * s, 0.66 * s, 0), (e * 0.42 * s, 0.36 * s, 0.12 * s), (e * 0.3 * s, 0.02 * s, 0.26 * s)], [0.075 * s, 0.055 * s, 0.04 * s], 6, c)
        k.path([(e * 0.1 * s, 0.12 * s, 0), (e * 0.17 * s, -0.4 * s, 0.14 * s), (e * 0.14 * s, -0.86 * s, -0.05 * s)], [0.1 * s, 0.07 * s, 0.045 * s], 6, c)
    if seed % 2: k.path([(0.18 * s, 0.6 * s, -0.1 * s), (0.6 * s, 0.9 * s, -0.2 * s), (0.75 * s, 0.4 * s, 0)], [0.06 * s, 0.04 * s, 0.01], 5, c)


def lab():
    k = Kit('malha;laboratorio')
    v = Kit('vidro;laboratorio')
    g = Kit('brilho;laboratorio')
    x0, x1, z0, z1 = -17.0, 17.0, -44.0, -18.0
    slab(k, [(x0 - 0.3, z0 - 0.3), (x1 + 0.3, z0 - 0.3), (x1 + 0.3, z1 + 1.2), (x0 - 0.3, z1 + 0.6)], F + 0.14, 0.7, 'FloorTile')
    Y = F + 0.14
    H = 7.1
    side = ('LabWhite', 'LabWhite', 'FloorTile')
    wall(k, (x0, z0), (x0, z1), H, 0.5, (), lambda t: H if t < 0.72 else H - (t - 0.72) * 17, Y, 1.0, side, seed=1, inner='LabTeal')
    wall(k, (x1, z1), (x1, z0), H, 0.5, ((3.0, 1.5, 0, 3.0, 'vao'),), lambda t: H if t > 0.3 else 2.4 + t * 15, Y, 1.0, side, seed=2, inner='LabTeal')
    wall(k, (x1, z0), (x0, z0), H, 0.5, (), None, Y, 1.0, side, seed=3, inner='LabTeal')
    wall(k, (-7.0, z0), (-7.0, z1), H, 0.32, ((4.0, 0.9, 0, 2.5, 'porta'), (8.6, 1.9, 1.0, 2.9, 'janela'), (17.0, 0.9, 0, 2.5, 'porta'), (7.6, 2.4, 4.5, 6.2, 'janela'), (16.0, 2.4, 4.5, 6.2, 'vao')), lambda t: H if t < 0.7 else H - (t - 0.7) * 19, Y, 0.9, side, glass=v, seed=4)
    wall(k, (7.0, z1), (7.0, z0), H, 0.32, ((9.0, 0.9, 0, 2.5, 'porta'), (17.2, 1.9, 1.0, 2.9, 'janela'), (22.0, 0.9, 0, 2.5, 'porta'), (18.0, 2.4, 4.5, 6.2, 'janela')), lambda t: H if t > 0.34 else 1.6 + t * 16, Y, 0.9, side, glass=v, seed=5)
    wall(k, (-7.0, -31.0), (x0, -31.0), H, 0.3, ((8.6, 0.8, 0, 2.4, 'porta'),), None, Y, 0.9, side, seed=6)
    wall(k, (x1, -31.0), (7.0, -31.0), H, 0.3, ((5.0, 0.8, 0, 2.4, 'porta'),), None, Y, 0.9, side, seed=7)
    U = Y + 3.55
    for pts in ([(x0, z0), (-7, z0), (-7, -26.5), (-10.4, -25.0), (-12.8, -26.4), (x0, -24.2)], [(7, z0), (x1, z0), (x1, -25.4), (13.6, -27.0), (10.4, -25.6), (7, -27.4)], [(-7, z0), (7, z0), (7, z0 + 3.0), (-7, z0 + 3.0)]): slab(k, pts, U, 0.3, 'ConcreteDark')
    for q in range(18):
        a = -7 + q * 12.3 / 17
        k.box((a, U + 0.5, z0 + 3.0), (0.05, 1.0, 0.05), 'Hazard')
    k.box((-0.85, U + 1.02, z0 + 3.0), (12.3, 0.07, 0.07), 'Hazard')
    k.box((-0.85, U + 0.55, z0 + 3.0), (12.3, 0.05, 0.05), 'Hazard')
    k.solid(Matrix(), [(a, y, z0 + 3.0 + e) for a in (-7, 5.0) for y in (U, U + 1.05) for e in (-0.05, 0.05)])
    for i in range(12):
        k.box((6.2, Y + (i + 0.5) * 3.55 / 12, z0 + 3.4 + (11 - i) * 0.42), (1.5, 0.09, 0.42), 'MetalPlateDark')
    k.solid(Matrix(), [(6.2 + e, y, z) for e in (-0.75, 0.75) for y, z in ((Y, z0 + 8.4), (Y - 0.2, z0 + 8.4), (U, z0 + 3.2), (U, z0 + 2.8), (U - 0.3, z0 + 2.8))])
    for e in (-0.75, 0.75): k.tube((6.2 + e, Y + 0.05, z0 + 8.3), (6.2 + e, U + 0.05, z0 + 3.2), 0.07, None, 5, 'Hazard')
    for (a, b, c, d) in ((x0 - 0.3, -7.0, z0 - 0.3, -28.0), (7.0, x1 + 0.3, z0 - 0.3, -29.4), (-7.0, 7.0, z0 - 0.3, -35.6)): k.box(((a + b) / 2, Y + H + 0.2, (c + d) / 2), (b - a, 0.42, d - c), 'ConcreteDark', bevel=0.06, solid=True)
    for i, (x, y, z, s, r) in enumerate(((-10.6, Y + 5.6, -25.6, (5.6, 0.42, 5.0), (8, 34, 6)), (-14.6, Y + 6.3, -26.6, (3.6, 0.42, 3.4), (-10, 20, -12)), (3.4, Y + 5.9, -33.0, (6.0, 0.42, 4.4), (4, 30, -6)), (-3.2, Y + 6.5, -34.0, (4.6, 0.42, 3.2), (-6, 18, 8)), (12.4, Y + 5.2, -26.8, (6.0, 0.42, 4.2), (14, 38, -5)))):
        with k.frame(x, y, z):
            k.box((0, 0, 0), s, 'ConcreteDark', r, 0.07, solid=True)
            for q in range(5): k.path([(-s[0] / 2 + (q + 0.5) * s[0] / 5, -1.2 - 0.4 * (q % 2), s[2] * 0.36), (-s[0] / 2 + (q + 0.5) * s[0] / 5, -1.9 - 0.3 * (q % 3), s[2] * 0.5), (-s[0] / 2 + (q + 0.7) * s[0] / 5, -2.4 - 0.5 * (q % 2), s[2] * 0.52)], 0.024, 4, 'Rust', smooth=False)
    rubble(k, -12.4, -20.4, 4.0, 26, ('Concrete', 'ConcreteDark', 'LabWhite'), 5, Y - 0.1, 1.1, rebar=True)
    rubble(k, 13.0, -21.4, 3.8, 24, ('Concrete', 'ConcreteDark', 'LabWhite'), 6, Y - 0.1, 1.1, rebar=True)
    rubble(k, 4.6, -18.2, 2.8, 14, ('Concrete', 'ConcreteDark', 'TrinitDark'), 7, Y - 0.1, 0.8, rebar=True)
    rubble(k, -5.0, -17.4, 2.2, 10, ('Concrete', 'ConcreteDark', 'TrinitDark'), 8, Y - 0.1, 0.7, rebar=True)

    cylinder(k, 0.0, Y, -31.6, 1.7, 5.2, 'quebrado', 3, g, v)
    puddle(k, g, 0.6, -28.6, 3.2, 5, 0.05, y=Y)
    puddle(k, g, -2.6, -25.4, 1.5, 6, 0.05, y=Y)
    for i, (x, z, s) in enumerate(((-4.6, -38.6, 'cheio'), (4.4, -38.8, 'cheio'), (-4.8, -33.4, 'quebrado'), (4.8, -34.0, 'cheio'))): cylinder(k, x, Y, z, 0.95, 3.0, s, 11 + i, g, v, i * 40)
    for i, end in enumerate(((3.4, -24.6), (-5.6, -28.4), (-3.4, -22.4), (6.0, -29.4), (0.4, -21.0))): tendril(k, g, [(0, Y + 0.5, -31.0), (end[0] * 0.55, Y + 0.12, (end[1] - 31.0) / 2), (end[0], Y + 0.08, end[1])], 0.3, i + 21)
    console(k, g, -5.0, Y, -42.9, 0, 3.0, 81)
    console(k, g, 2.0, Y, -42.9, 0, 3.0, 82)
    skeleton(k, 2.6, -26.6, 220, 'deitado', 'LabWhite', Y, 31)
    skeleton(k, -6.2, -36.4, 90, 'sentado', 'LabWhite', Y, 32)
    skeleton(k, 5.6, -24.2, 30, 'deitado', 'ClothOlive', Y, 33, 'ClothOlive')
    for q in range(4): k.face([(-1.9 + q * 0.16, Y + 0.02, -23.8 - q * 0.5), (-1.72 + q * 0.16, Y + 0.02, -23.86 - q * 0.5), (-1.5 + q * 0.2, Y + 0.02, -24.6 - q * 0.5), (-1.84 + q * 0.17, Y + 0.02, -24.4 - q * 0.5)][::-1], 'Blood')

    for i in range(4):
        cage(k, -15.4 + i * 2.3, Y, -42.4, 0, bent=2 if i == 3 else i == 2)
    cage(k, -15.4, Y, -36.4, 90)
    cage(k, -15.4, Y, -33.8, 90, bent=True)
    shelf(k, -8.0, Y, -34.2, -90, 2.0, 2.0, 'MetalPlate', seed=41)
    skull(k, -13.2, Y + 0.02, -39.0, 40, scale=1.3)
    with k.frame(-12.2, Y, -26.6, 20):
        k.box((0, 0.86, 0), (0.86, 0.1, 2.2), 'MetalPlate', bevel=0.03)
        k.box((0, 0.42, 0), (0.4, 0.84, 0.6), 'MetalPlateDark', bevel=0.03)
        for z in (-0.6, 0.1, 0.7): k.box((0, 0.93, z), (0.9, 0.03, 0.09), 'Leather')
        k.face([(-0.36, 0.915, -0.3), (0.3, 0.915, -0.5), (0.4, 0.915, 0.4), (-0.2, 0.915, 0.6)][::-1], 'Blood')
        k.solid(k.m, [(sx * 0.43, y, sz * 1.1) for sx in (-1, 1) for y in (0, 0.92) for sz in (-1, 1)])
        k.path([(0, 3.3, 0), (0.1, 2.7, 0.1), (0.3, 2.35, 0.0)], 0.04, 5, 'MetalDark')
        k.tube((0.3, 2.34, 0), (0.34, 2.2, 0), 0.24, 0.42, 12, 'LabWhite')
        g.push(k.m)
        g.tube((0.34, 2.2, 0), (0.342, 2.19, 0), 0.34, None, 12, 'Flash')
        g.stack.pop()
    spot('luz', -12.0, Y + 2.0, -26.6, 82, (7, 2.4, 3.2), 'Flash')
    table(k, -15.9, Y, -27.4, 90, 1.9, 0.7, loot=0.2)
    table(k, -9.2, Y, -29.9, 0, 1.9, 0.7, loot=-0.3)
    monitor(k, g, -9.0, Y + 0.86, -30.0, 10)
    spot('sala', -12.0, Y, -26.4, 0, (8.4, 4, 7.6))
    spot('sala', -12.0, Y, -37.4, 0, (8.4, 4, 11.4))
    spot('sala', 0, Y, -31.0, 0, (12.4, 6, 22))
    spot('sala', 12.0, Y, -37.4, 0, (8.4, 4, 11.4))
    spot('sala', 12.0, Y, -27.0, 0, (8.4, 4, 6.6))

    for i in range(5):
        for r in range(2):
            x, z = 9.0 + i * 1.7, -41.6 + r * 3.8
            if (i, r) == (2, 1): continue
            k.box((x, Y + 1.05, z), (0.9, 2.1, 0.9), 'MetalDark', bevel=0.03, solid=True)
            for q in range(6):
                (g if (i * 7 + q * 3 + r) % 4 == 0 else k).box((x - 0.26 + 0.1 * (q % 3), Y + 0.5 + q * 0.26, z + 0.458), (0.07, 0.04, 0.012), 'ToxicGlow' if q % 2 else 'Red')
                k.box((x + 0.14, Y + 0.5 + q * 0.26, z + 0.456), (0.4, 0.05, 0.01), 'MetalPlate')
    crate(k, 15.4, -33.6, 10, (1.2, 0.9, 0.9), 'LeadGray', Y)
    for i in range(3): barrel(k, 8.2 + i * 0.7, -32.2, i * 40, 'Hazard', False, Y)
    locker_row(k, 11.2, Y, -30.5, 0, 7, 'LabTeal', True, 43)
    for i in range(2):
        with k.frame(9.6 + i * 2.6, Y, -26.6):
            for sx in (-0.6, 0.6): k.tube((sx, 0, 0), (sx, 2.4, 0), 0.05, None, 6, 'MetalLight')
            k.tube((-0.6, 2.4, 0), (0.6, 2.4, 0), 0.05, None, 6, 'MetalLight')
            for q in range(5): k.tube((-0.4 + q * 0.2, 2.36, 0), (-0.4 + q * 0.2, 2.24, 0.02), 0.03, 0.045, 6, 'LabTeal')
            k.box((0, 0.03, 0), (1.3, 0.06, 1.2), 'Hazard' if i else 'LabTeal', bevel=0.02)
    spot('caixa', 15.2, Y + 0.02, -28.0, 250, tag='maleta')
    spot('caixa', -9.0, Y + 0.02, -42.4, 0, tag='maleta')
    spot('caixa', 0.0, Y + 0.02, -36.2, 0, tag='nucleo')
    spot('nucleo', 0, Y + 1.5, -31.6)
    spot('covil', 1.8, Y, -25.2)
    spot('feixe', 0, Y + 1.0, -31.6, 0, (2.2, 30, 0), 'ToxicGlow')
    spot('luz', 0, Y + 2.4, -30.4, 22, (17, 4.8, 1.3), 'ToxicGlow')
    spot('luz', 4.2, Y + 2.0, -36.6, 12, (9, 2.0, 0.8), 'ToxicLight')
    spot('luz', 12.0, Y + 2.8, -36.4, 66, (10, 2.0, 2.6), 'Red')
    spot('luz', 11.6, Y + 2.8, -28.0, 76, (8, 1.8, 3.0), 'CoreBlue')
    spot('sombra', 0, Y + 3.4, -36.5, 0, (34, 8, 17))
    spot('sombra', -12, Y + 1.6, -27, 0, (10, 4, 10))
    spot('sombra', 12, Y + 1.6, -28, 0, (10, 4, 7))

    desk_y = U
    for i, (x, z, yaw) in enumerate(((-14.4, -40.6, 90), (-10.2, -38.0, 0), (-13.6, -30.4, 180), (10.4, -40.4, -90), (14.0, -36.0, 180))):
        table(k, x, desk_y, z, yaw, 1.7, 0.8, 0.8, 'WoodLight', loot=0.4 if i % 2 else None)
        with k.frame(x, desk_y + 0.8, z, yaw): monitor(k, g, -0.4, 0, -0.1, 0, i % 2 == 0)
        chair(k, x + math.sin(math.radians(yaw)) * 0.9, desk_y, z + math.cos(math.radians(yaw)) * 0.9, yaw + 180, 'ClothOrange', i == 2)
    shelf(k, -8.0, desk_y, -41.6, -90, 2.2, 2.0, 'WoodLight', seed=44)
    shelf(k, 8.0, desk_y, -35.0, 90, 2.2, 2.0, 'WoodLight', seed=45)
    with k.frame(-12.0, desk_y + 1.7, z0 + 0.3, 0):
        k.box((0, 0, 0), (3.4, 1.6, 0.06), 'EyeWhite', bevel=0.01)
        k.box((0, 0, -0.02), (3.56, 1.76, 0.05), 'MetalLight', bevel=0.01)
        for r in range(3):
            for q in range(7):
                for t in range(4): k.box((-1.45 + q * 0.42 + t * 0.06, 0.5 - r * 0.44, 0.034), (0.018, 0.26, 0.006), 'ClothRed' if r == 2 and q > 4 else 'ClothNavy')
                k.box((-1.36 + q * 0.42, 0.5 - r * 0.44, 0.036), (0.3, 0.018, 0.006), 'ClothRed' if r == 2 and q > 4 else 'ClothNavy', (0, 0, 32))
    spot('caixa', -6.0, desk_y + 0.02, -42.8, 90, tag='maleta')
    k.bake(35)
    v.bake()
    g.bake()
    shell(None, 'laboratorio')


def cage(k, x, y, z, yaw, bent=False):
    with k.frame(x, y, z, yaw):
        for sx in (-0.95, 0.95):
            for sz in (-0.9, 0.9): k.box((sx, 1.05, sz), (0.08, 2.1, 0.08), 'MetalPlateDark')
        for yy in (0.06, 2.06): k.box((0, yy, 0), (1.98, 0.08, 1.9), 'MetalPlateDark')
        for i in range(9):
            u = -0.8 + i * 0.2
            for side, axis in ((-0.9, 0), (0.95, 1), (-0.95, 1)): 
                a = (u, 0.1, side) if axis == 0 else (side, 0.1, u)
                b = (u, 2.02, side) if axis == 0 else (side, 2.02, u)
                k.tube(a, b, 0.022, None, 4, 'MetalPlate', smooth=False)
            if bent == 2 and bent is not True: continue
            if bent and 2 <= i <= 6:
                w = (i - 4) * 0.24
                k.path([(u, 0.1, 0.9), (u + w, 0.8, 1.25), (u + w * 1.1, 1.3, 1.3), (u, 2.02, 0.9)], 0.024, 4, 'MetalPlate', smooth=False)
            else: k.tube((u, 0.1, 0.9), (u, 2.02, 0.9), 0.022, None, 4, 'MetalPlate', smooth=False)
        k.solid(k.m, [(sx, yy, -0.92 + e) for sx in (-1, 1) for yy in (0, 2.1) for e in (0, 0.06)])
        for s in (-1, 1): k.solid(k.m, [(s * 0.96 + e, yy, sz) for e in (-0.04, 0.04) for yy in (0, 2.1) for sz in (-0.92, 0.92)])
        if not bent: k.solid(k.m, [(sx, yy, 0.86 + e) for sx in (-1, 1) for yy in (0, 2.1) for e in (0, 0.06)])


def cover():
    k = Kit('terra;cobertura')
    forro = Kit('malha;forro')
    s = 1.25
    nx, nz = 44, 32
    ox, oz = -27.5, -53.5
    height = {}
    inside = lambda x, z: abs(x) < 17.4 and -44.4 < z < -17.6
    for i in range(nx + 1):
        for j in range(nz + 1):
            x, z = ox + i * s, oz + j * s
            h = natural(x, z)
            edge = min(x + 27.5, 27.5 - x, z + 53.5, -13.5 - z)
            bump_ = 0.55 * (noise.noise(Vector((x * 0.16, z * 0.16, 2))) * 0.5 + 0.5) + 0.16
            h += bump_ * step(0, 4.5, edge) - 0.45 * (1 - step(0, 1.6, edge))
            if inside(x, z): h = max(h, roof + 0.35 + 0.3 * noise.noise(Vector((x * 0.4, z * 0.4, 5)))) if natural(x, z) > roof - 0.9 else h
            height[i, j] = (x, h, z)
    used = set()
    for i in range(nx):
        for j in range(nz):
            p = [height[i, j], height[i + 1, j], height[i + 1, j + 1], height[i, j + 1]]
            cx, cz = sum(q[0] for q in p) / 4, sum(q[2] for q in p) / 4
            if inside(cx, cz) and natural(cx, cz) < roof - 0.9: continue
            if cz > -17.6 and abs(cx) < 17.4: continue
            if cz > -17.6 and natural(cx, cz) < F + 0.8: continue
            used.add((i, j))
            for tri in ((p[0], p[3], p[2]), (p[0], p[2], p[1])):
                k.face(tri, 'BasaltDark', True)
                forro.face([(q[0], q[1] - 0.24, q[2]) for q in tri[::-1]], 'BasaltDark', True)
    for i, j in used:
        for di, dj, a, b in ((-1, 0, (i, j), (i, j + 1)), (1, 0, (i + 1, j), (i + 1, j + 1)), (0, -1, (i, j), (i + 1, j)), (0, 1, (i, j + 1), (i + 1, j + 1))):
            if (i + di, j + dj) in used: continue
            p, q = height[a], height[b]
            forro.face([p, q, (q[0], q[1] - 0.24, q[2]), (p[0], p[1] - 0.24, p[2])], 'BasaltDark', False, True)
    forro.bake(50, weld=0.01)
    o = k.bake(50, weld=0.01)
    shell(o, 'cobertura')


def glassland():
    k = Kit('cristal;crosta')
    rng = random.Random(5)
    for i in range(150):
        a = rng.random() * math.tau
        d = rng.uniform(8, 33)
        x, z = math.sin(a) * d, -4 + math.cos(a) * d
        if abs(x) < 20.5 and z < -14.5 or abs(x) < 3.6 and z > 0: continue
        h = rng.uniform(0.5, 2.6) * (0.5 + 0.8 * bump(d, 22, 14))
        out = Vector((math.sin(a), 0, math.cos(a)))
        lean = (out * rng.uniform(0.5, 1.3) + Vector((rng.uniform(-0.25, 0.25), 1, rng.uniform(-0.25, 0.25)))).normalized()
        r = 0.12 + h * 0.13
        base = Vector((x, ground(x, z) - 0.25, z))
        k.tube(base, base + lean * h * 0.55, r, r * 0.72, 5, rng.choice(('TrinitLight', 'TrinitMid', 'TrinitMid')), smooth=False, twist=rng.random())
        k.tube(base + lean * h * 0.55, base + lean * h, r * 0.72, 0.01, 5, rng.choice(('TrinitLight', 'TrinitMid')), smooth=False, twist=rng.random())
        if h > 1.7: k.solid(Matrix(), [base + Vector((sx * r, 0, sz * r)) for sx in (-1, 1) for sz in (-1, 1)] + [base + lean * h * 0.8])
    for i in range(46):
        a, d = rng.random() * math.tau, 26 * math.sqrt(rng.random())
        x, z = math.sin(a) * d, -4 + math.cos(a) * d
        if abs(x) < 20.5 and z < -15.5: continue
        n = rng.randint(5, 8)
        r = rng.uniform(0.7, 2.3)
        pts = []
        for q in range(n):
            t = math.tau * q / n
            e = r * rng.uniform(0.7, 1.15)
            px, pz = x + math.cos(t) * e, z + math.sin(t) * e
            pts.append((px, grid_ground(px, pz) + 0.05 + rng.random() * 0.05, pz))
        c = (x, grid_ground(x, z) + 0.12, z)
        for q in range(n): k.face([c, pts[(q + 1) % n], pts[q]], rng.choice(('TrinitDark', 'TrinitMid', 'TrinitDark')), False)
    k.bake()


def silo():
    k = Kit('malha;silo')
    g = Kit('brilho;silo')
    x, z = 36.0, 15.0
    base = ground(x, z)
    with k.frame(x, base, z, 215, 7, -6):
        ring = lambda y, r, n=24: [(math.cos(math.tau * s / n) * r, y, math.sin(math.tau * s / n) * r) for s in range(n)]
        k.rings([ring(-2.0, 5.2), ring(1.0, 5.0), ring(1.0, 3.7), ring(-0.4, 3.6)], lambda i, s: ('Hazard' if s % 2 else 'Black') if i == 1 else 'Concrete', (False, False), True)
        k.rise(k.rings([ring(-0.35, 3.62), ring(-0.35, 0.02)], 'Black', (False, False)))
        for s in range(12): k.solid(k.m, [(math.cos(math.tau * (s + e) / 12) * r, y, math.sin(math.tau * (s + e) / 12) * r) for e in (0, 1) for r in (3.7, 5.1) for y in (-1, 1.0)])
        k.solid(k.m, [(math.cos(math.tau * s / 12) * 3.7, y, math.sin(math.tau * s / 12) * 3.7) for s in range(12) for y in (-1.2, -0.3)])
        with k.frame(0.6, -0.4, 0.3, 0, 9, -8):
            prof = [(-1.5, 1.35), (6.4, 1.35), (6.5, 1.28), (8.6, 1.12), (10.6, 0.62), (11.6, 0.2), (12.0, 0.03)]
            k.rings([ring(y, r, 18) for y, r in prof], lambda i, s: 'JumpOrange' if i in (1, 5) else 'Airliner' if i < 3 else 'HullRed', (True, True), True)
            for y in (1.6, 4.4): k.rings([ring(y - 0.25, 1.36, 18), ring(y - 0.25, 1.4, 18), ring(y + 0.25, 1.4, 18), ring(y + 0.25, 1.36, 18)], lambda i, s: 'Black' if s % 2 else 'Hazard', (False, False), True)
            for a in range(0, 360, 90):
                with k.frame(math.cos(math.radians(a)) * 1.37, 3.0, math.sin(math.radians(a)) * 1.37, 90 - a): trefoil(k, 0.6, 'Black')
            for a in (40, 220): k.path([(math.cos(math.radians(a)) * 1.42, y, math.sin(math.radians(a)) * 1.42) for y in (-1, 2, 4.5, 6.2)], 0.07, 6, 'MetalPlateDark')
            k.solid(k.m, [(math.cos(math.tau * s / 10) * 1.35, y, math.sin(math.tau * s / 10) * 1.35) for s in range(10) for y in (-1.5, 8.6)])
        for q in (-1.2, 1.2):
            for s in (-1, 1): k.box((s * 5.0, 1.0, q), (1.1, 0.7, 0.5), 'MetalDark', bevel=0.05)
            k.tube((-8.0, 1.25, q), (-8.0, -1.8, q), 0.12, None, 8, 'MetalDark', solid=True)
        for s, a in ((1, 66), (-1, 20)):
            with k.frame(s * 5.0, 1.1, 0, 0, 0, -s * a if s > 0 else 0):
                half = [(math.cos(math.radians(t)) * 3.9 * s, 0, math.sin(math.radians(t)) * 3.9) for t in range(-90, 91, 18)]
                k.rings([[(p[0], 0.1, p[2]) for p in half], [(p[0], 0.75, p[2]) for p in half]], 'MetalPlateDark', (True, True))
                for q in (-2.0, 0, 2.0): k.box((s * 1.4, 0.8, q), (2.4, 0.16, 0.3), 'Hazard', bevel=0.03)
                k.solid(k.m, [(p[0], y, p[2]) for p in half for y in (0.1, 0.8)])
        for i in range(6):
            a = math.tau * i / 6
            g.push(k.m)
            g.box((math.cos(a) * 4.4, 1.08, math.sin(a) * 4.4), (0.24, 0.1, 0.24), 'Red')
            g.stack.pop()
        spot_at(k, 'caixa', grounded(k, (-6.8, -0.4, 2.8)), 60, tag='maleta')
    spot('luz', x, base + 3.0, z, 88, (15, 2.4, 0.9), 'Red')
    rubble(k, x - 6.6, z - 5.0, 3.2, 18, ('Concrete', 'ConcreteDark'), 71, big=0.9, rebar=True)
    k.bake(35)
    g.bake()


def mannequin(k, x, y, z, yaw=0, pose='pe', cloth='ClothRed', legs='ClothNavy', burnt=False, scale=1.0, lie=False):
    skin = 'Soot' if burnt else 'PlasterPeach'
    cloth = 'Cinder' if burnt else cloth
    with k.frame(x, y + (0.14 if lie else 0), z, yaw, 90 if lie else 0, 0, scale):
        sit = pose == 'sentado'
        hip = 0.52 if sit else 0.92
        k.blob((0, hip + 0.34, 0), (0.2, 0.33, 0.13), cloth, 1, 0, 1, True)
        k.blob((0, hip + 0.86, 0.01), (0.105, 0.14, 0.12), skin, 1, 0, 1, True)
        k.tube((0, hip + 0.62, 0), (0, hip + 0.76, 0), 0.05, None, 6, skin)
        k.blob((0, hip + 0.02, 0), (0.17, 0.13, 0.13), legs if not burnt else skin, 1, 0, 1, True)
        for s in (-1, 1):
            if sit: k.path([(s * 0.09, hip, 0.02), (s * 0.11, hip - 0.02, 0.42), (s * 0.11, 0.06, 0.44)], [0.085, 0.075, 0.05], 7, legs if not burnt else skin)
            else: k.path([(s * 0.09, hip, 0), (s * 0.1, 0.48, 0.02), (s * 0.1, 0.06, 0)], [0.09, 0.07, 0.05], 7, legs if not burnt else skin)
            k.box((s * 0.105, 0.035, (0.5 if sit else 0.05)), (0.09, 0.07, 0.22), skin, bevel=0.025)
            arm = [(s * 0.2, hip + 0.54, 0), (s * 0.27, hip + 0.28, 0.05), (s * 0.24, hip + 0.2, 0.32)] if sit else [(s * 0.2, hip + 0.54, 0), (s * 0.26, hip + 0.25, 0), (s * 0.25, hip - 0.03, 0.07)]
            k.path(arm, [0.055, 0.045, 0.035], 6, skin)
        if not lie: k.solid(k.m, [(sx * 0.2, yy, sz * 0.16) for sx in (-1, 1) for yy in (0, hip + 0.98) for sz in (-1, 1)])


def test_house():
    k = Kit('malha;casa')
    g = Kit('brilho;casa')
    x, z = -32.0, 28.0
    base = low_ground(x, z, 4) + 0.1
    yaw = 130
    with k.frame(x, base, z, yaw):
        k.box((0, 0.0, 0), (9.0, 0.24, 7.0), 'WoodLight', bevel=0.03, solid=True)
        for i in range(9): k.box((-4 + i, 0.125, 0), (0.03, 0.01, 6.9), 'WoodDark')
        Y = 0.12
    c = lambda u, w: k_world(x, z, yaw, u, w)
    wall(k, c(-4.5, -3.5), c(4.5, -3.5), 2.9, 0.18, ((2.2, 0.8, 0.9, 2.2, 'janela'), (6.8, 0.8, 0.9, 2.2, 'janela')), lambda t: 2.9 - 1.9 * step(0.55, 0.95, t), base + 0.1, 0.6, ('PlasterSky', 'PlasterSky'), rebar=False, seed=1)
    wall(k, c(-4.5, 3.5), c(-4.5, -3.5), 2.9, 0.18, ((3.4, 0.7, 0, 2.2, 'porta'),), lambda t: 0.5 + 2.4 * step(0.1, 0.7, t), base + 0.1, 0.6, ('PlasterSky', 'PlasterSky'), rebar=False, seed=2)
    wall(k, c(4.5, -3.5), c(4.5, 3.5), 2.9, 0.18, (), lambda t: 1.3 - 1.0 * step(0.1, 0.5, t), base + 0.1, 0.6, ('PlasterSky', 'PlasterSky'), rebar=False, seed=3)
    with k.frame(x, base + 0.12, z, yaw):
        k.box((-1.6, 0.36, -1.2), (1.7, 0.07, 1.0), 'WoodLight', bevel=0.02)
        k.box((-1.6, 0.72, -1.2), (1.7, 0.07, 1.0), 'WoodLight', bevel=0.02)
        for sx in (-0.75, 0.75):
            for sz in (-0.4, 0.4): k.box((-1.6 + sx, 0.36, -1.2 + sz), (0.07, 0.72, 0.07), 'WoodDark')
        k.solid(k.m, [(-1.6 + sx * 0.85, y, -1.2 + sz * 0.5) for sx in (-1, 1) for y in (0, 0.76) for sz in (-1, 1)])
        for i, (u, w, r) in enumerate(((-3.0, -1.2, 90), (-0.2, -1.2, -90), (-1.6, -2.3, 0))): 
            k.box((u, 0.42, w), (0.46, 0.06, 0.46), 'WoodDark', bevel=0.01)
            for sx in (-0.18, 0.18):
                for sz in (-0.18, 0.18): k.box((u + sx, 0.2, w + sz), (0.05, 0.42, 0.05), 'WoodDark')
            mannequin(k, u, 0, w, r, 'sentado', ('ClothRed', 'ClothYellow', 'BlossomPink')[i], ('ClothNavy', 'ClothGray', 'ClothWhite')[i], scale=0.98 if i < 2 else 0.72)
        for u in (-2.0, -1.2): k.tube((u, 0.76, -1.2), (u, 0.78, -1.2), 0.13, 0.15, 10, 'EyeWhite')
        k.box((2.6, 0.42, -2.6), (2.0, 0.42, 0.85), 'ClothGreen', bevel=0.08)
        k.box((2.6, 0.85, -2.95), (2.0, 0.7, 0.24), 'ClothGreen', bevel=0.08)
        k.solid(k.m, [(2.6 + sx, y, -2.6 + sz) for sx in (-1, 1) for y in (0, 0.9) for sz in (-0.45, 0.45)])
        k.box((2.7, 0.36, 0.7), (0.9, 0.72, 0.6), 'WoodDark', bevel=0.03, solid=True)
        k.box((2.7, 1.0, 0.7), (0.72, 0.56, 0.5), 'WoodLight', bevel=0.04)
        g.push(k.m)
        for i, c2 in enumerate(('EyeWhite', 'Hazard', 'CoreBlue', 'ToxicGlow', 'Red')): g.box((2.46 + i * 0.1, 1.02, 0.44), (0.1, 0.38, 0.012), c2)
        g.stack.pop()
        k.tube((2.6, 1.28, 0.75), (2.35, 1.75, 0.7), 0.012, None, 4, 'MetalLight')
        k.tube((2.8, 1.28, 0.75), (3.05, 1.7, 0.7), 0.012, None, 4, 'MetalLight')
        mannequin(k, 3.2, 0, 2.4, 200, 'pe', 'ClothBlue', 'ClothBrown')
        mannequin(k, 0.6, 0, 1.8, 170, 'pe', 'ClothWhite', 'ClothRed', lie=True)
        for i in range(8):
            if i in (3, 4, 6): continue
            k.box((-4.4 + i * 0.42, 0.3, 5.4), (0.12, 0.9, 0.04), 'EyeWhite', (0, 0, (i % 3 - 1) * 6), 0.01)
        k.box((-3.0, 0.46, 5.44), (2.9, 0.07, 0.03), 'EyeWhite')
        spot_at(k, 'caixa', (3.6, 0.02, -0.6), 270, tag='maleta')
        spot_at(k, 'sala', (0, 0, 0), 0, (8.0, 4, 6.0))
    k.bake(35)
    g.bake()


def k_world(x, z, yaw, u, w):
    a = math.radians(yaw)
    return (x + math.cos(a) * u + math.sin(a) * w, z - math.sin(a) * u + math.cos(a) * w)


def pylon(k, x, z, yaw, h=12.0, lean=24):
    with k.stand(x, z, yaw, 0.4, lean):
        n = 6
        w = lambda y: 1.5 * (1 - y / h * 0.78)
        for q in range(n):
            y0, y1 = h * q / n, h * (q + 1) / n
            for a, b in (((-1, -1), (1, -1)), ((1, -1), (1, 1)), ((1, 1), (-1, 1)), ((-1, 1), (-1, -1))):
                k.tube((a[0] * w(y0), y0, a[1] * w(y0)), (a[0] * w(y1), y1, a[1] * w(y1)), 0.08, None, 4, 'Rust', smooth=False)
                k.tube((a[0] * w(y0), y0, a[1] * w(y0)), (b[0] * w(y1), y1, b[1] * w(y1)), 0.04, None, 4, 'MetalPlateDark', smooth=False)
        for y in (h * 0.72, h * 0.92):
            for q in (-1, 1): k.box((0, y, q * w(y)), (5.2, 0.14, 0.14), 'Rust')
            for q in (-2.4, 2.4): k.box((q, y, 0), (0.14, 0.12, w(y) * 2 + 0.1), 'Rust')
            for s in (-2.4, 2.4): k.tube((s, y, 0), (s, y - 0.5, 0), 0.07, None, 6, 'Glass')
        k.solid(k.m, [(sx * 1.4, y, sz * 1.4) for sx in (-1, 1) for y in (0, 3.4) for sz in (-1, 1)])


def container(k, x, z, yaw, color='LabWhite', open_=False, tilt=0, y=None):
    base = low_ground(x, z, 1.2) if y is None else y
    with k.frame(x, base - 0.08, z, yaw, 0, tilt):
        for (c, s) in (((0, 0.08, 0), (2.4, 0.16, 6.0)), ((0, 2.52, 0), (2.4, 0.12, 6.0)), ((-1.17, 1.3, 0), (0.08, 2.4, 6.0)), ((1.17, 1.3, 0), (0.08, 2.4, 6.0)), ((0, 1.3, -2.96), (2.4, 2.4, 0.08))): k.box(c, s, color if c[1] > 0.1 else 'MetalDark', solid=True)
        for i in range(12):
            for s in (-1, 1): k.box((s * 1.225, 1.3, -2.75 + i * 0.5), (0.05, 2.3, 0.2), color)
        if open_:
            for s in (-1, 1):
                with k.frame(s * 1.16, 1.3, 2.96, s * 118): k.box((-s * 0.58, 0, 0), (1.16, 2.36, 0.08), color, bevel=0.01)
        else: k.box((0, 1.3, 2.96), (2.4, 2.4, 0.08), color, solid=True)
        for s in (-1, 1):
            with k.frame(s * 1.262, 1.5, 0.4, 90 * s): 
                k.face([(-0.7, -0.7, 0), (0.7, -0.7, 0), (0.7, 0.7, 0), (-0.7, 0.7, 0)], 'Hazard')
                trefoil(k, 0.58, 'Black')


def field():
    k = Kit('malha;campo')
    g = Kit('brilho;campo')
    container(k, -9.0, 52.6, 82, 'LabWhite', True)
    container(k, 9.6, 53.6, 99, 'JumpOrange')
    container(k, 11.4, 50.0, 64, 'LabTeal', False, 0, low_ground(11, 50, 1))
    for x, z, yaw in ((-3.6, 55.6, 12), (4.4, 55.2, -10), (2.8, 49.4, 80)): jersey(k, x, z, yaw, 'Sandstone')
    tent(k, -14.6, 43.0, 138, 5.0, 7.0, 2.9, 'LabWhite', 'JumpOrange')
    table(k, -15.6, low_ground(-15.6, 43.8, 0.8) + 0.02, 43.8, 138, 2.2, 0.8, loot=0.5)
    for i in range(3):
        a = math.radians(138)
        gx, gz = -15.6 + math.cos(a) * (i * 0.45 - 0.7), 43.8 - math.sin(a) * (i * 0.45 - 0.7)
        gasmask(k, gx, low_ground(-15.6, 43.8, 0.8) + 0.9, gz, 138)
    shelf(k, -13.0, low_ground(-13, 41.4, 0.6), 41.2, 48, 1.8, 1.9, seed=46)
    spot('caixa', -16.8, ground(-16.8, 41.6) + 0.02, 41.6, 138, tag='maleta')
    spot('sala', -14.6, ground(-14.6, 43), 43.0, 138, (4.2, 5, 6.0))
    mast(k, g, 7.6, 45.6, 210, 6.4, 0)
    mast(k, g, -7.6, 40.4, 160, 6.0, 15, False)
    spot('luz', 7.4, ground(7.6, 45.6) + 6.2, 45.2, 74, (16, 2.8, 2.2), 'Flash')
    generator(k, 10.4, 45.0, 20)
    cable(k, [(9.8, ground(9.8, 45) + 0.4, 45.0), (8.6, ground(8.6, 45) + 0.05, 45.6), (7.6, ground(7.6, 45.6) + 0.3, 45.6)], 0.03)
    for i in range(9):
        z = 47.0 - i * 2.3
        y = ground(0, z)
        n = 9
        arch = lambda zz, r=1.0: [(math.cos(math.pi * q / (n - 1)) * 1.8 * r, ground(0, zz) + math.sin(math.pi * q / (n - 1)) ** 0.85 * 2.7 * r, zz) for q in range(n)]
        k.path(arch(z), 0.05, 5, 'JumpOrange' if i % 2 else 'MetalLight')
        if i < 8 and i not in (3, 6):
            a, b = arch(z, 0.98), arch(z - 2.3, 0.98)
            for q in range(n - 1):
                if (i + q * 3) % 5 == 0 or i in (2, 5) and 2 < q < 6: continue
                k.face([a[q], a[q + 1], b[q + 1], b[q]], 'LabWhite', True, True)
    for x, z, yaw, c, f, r in ((-20.0, 39.0, 250, 'ClothRed', False, 40), (22.0, 34.6, 20, 'PlasterMint', True, 0), (-42.0, 6.0, 80, 'ClothYellow', True, 12), (44.0, -8.0, 300, 'ClothBlue', False, 34)): car(k, x, z, yaw, 'Soot', True, f, 0, r if not f else 0)
    with k.stand(-43.0, -16.0, 300, 0.12, 0, 6, r=1.0): lorry(k)
    pylon(k, -46.0, 17.0, 290, 12.0, 26)
    pylon(k, 25.0, 44.0, 28, 12.0, 30)
    pylon(k, 47.0, -24.0, 116, 11.0, 34)
    k.bake(35)
    g.bake()

    k = Kit('malha;deserto')
    rng = random.Random(17)
    row = (('ClothRed', 'ClothNavy'), ('ClothWhite', 'ClothBrown'), ('ClothYellow', 'ClothGray'), ('BlossomPink', 'ClothWhite'), ('ClothGreen', 'ClothKhaki'))
    for i in range(11):
        a = math.radians(-118 + i * 21 + (6 if i > 4 else 0))
        d = 40.5 + 1.8 * math.sin(i * 2.1)
        x, z = math.sin(a) * d, -4 + math.cos(a) * d
        if abs(x) < 5: continue
        if math.hypot(x + 32, z - 28) < 8 or math.hypot(x - 36, z - 15) < 9: continue
        mannequin(k, x, ground(x, z) - 0.02, z, math.degrees(math.atan2(-x, -4 - z)), 'pe', *row[i % 5], burnt=i % 4 == 2, lie=i % 5 == 3)
    keep = [(-32, 28, 9), (36, 15, 10), (-14.6, 43, 8), (0, 45, 8), (10, 50, 8), (-9, 52, 6), (-20, 39, 5), (22, 34.6, 5), (-43, -16, 6), (-46, 17, 5), (25, 44, 5), (47, -24, 5), (-42, 6, 5), (44, -8, 5)]
    n = 0
    for _ in range(1500):
        if n >= 26: break
        a, d = rng.random() * math.tau, rng.uniform(38, 56.5)
        x, z = math.sin(a) * d, math.cos(a) * d
        if any(math.hypot(x - q[0], z - q[1]) < q[2] for q in keep) or math.hypot(x, z + 4) < 38 or abs(x) < 27 and z < -40: continue
        keep.append((x, z, 5.0))
        away = math.degrees(math.atan2(x, z + 4))
        kind = rng.random()
        if kind < 0.5: dead_tree(k, x, z, rng.uniform(3.6, 5.6), rng.uniform(22, 44), away, 'AshBark' if rng.random() < 0.6 else 'Soot', n + 9, 5, True)
        else: cactus(k, x, z, rng.uniform(2.2, 3.8), away, rng, n)
        n += 1
        spot('tronco', x, ground(x, z), z, 0, (0.5, 0, 0))
    for i in range(30):
        a, d = rng.random() * math.tau, rng.uniform(37, 58)
        x, z = math.sin(a) * d, math.cos(a) * d
        if abs(x) < 4.5 and z > 0 or abs(x) < 26 and z < -40: continue
        k.rock(x, ground(x, z) + 0.05, z, rng.uniform(0.3, 1.1), rng.choice(('RedRock', 'RedRockDark', 'Sandstone', 'DesertVarnish')), i, True)
    for i, (x, z, yaw, c, h) in enumerate(((2.6, 30, 60, 'HazmatSuit', None), (-6, 22, 200, 'ClothOlive', 'ClothOlive'), (9, 12, 120, 'LabWhite', None), (-13, 6, 300, 'JumpOrange', None), (14, -8, 20, 'LabWhite', None), (-20, -4, 140, 'HazmatSuit', None), (-30, 44, 80, 'ClothOlive', None), (30, 30, 250, None, None), (4, -9, 330, 'JumpOrange', None))): skeleton(k, x, z, yaw, 'deitado' if i % 3 else 'sentado', c, seed=90 + i, helmet=h)
    for i, (x, z, lie) in enumerate(((6, 38, False), (6.7, 38.6, True), (-5.2, 33, True), (18, 2, True), (-22, 10, False), (-22.8, 10.4, True), (8.4, -4, True), (32, 22, False))): barrel(k, x, z, i * 61, ('Hazard', 'Rust')[i % 2], lie)
    with k.stand(-24, 48, 40, -0.1):
        k.path([(0, 0.35, -1.2), (0, 0.55, -0.5), (0, 0.5, 0.3), (0, 0.42, 1.0)], 0.06, 6, 'Bone')
        for i in range(6):
            for s in (-1, 1): k.path([(0, 0.52, -0.9 + i * 0.26), (s * 0.42, 0.46, -0.88 + i * 0.26), (s * 0.5, 0.05, -0.84 + i * 0.26)], [0.03, 0.026, 0.014], 5, 'Bone')
        with k.frame(0, 0.1, 1.5, 0, 20):
            k.blob((0, 0.16, 0), (0.17, 0.15, 0.24), 'Bone', 1, 0, 1, True)
            k.box((0, 0.1, 0.3), (0.16, 0.14, 0.34), 'Bone', bevel=0.04)
            for s in (-1, 1): k.path([(s * 0.12, 0.24, -0.08), (s * 0.4, 0.36, -0.05), (s * 0.5, 0.6, 0.05)], [0.045, 0.035, 0.006], 5, 'Bone')
    ring = lambda a, r=57.5: (math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r)
    for a0, a1, b in ((14, 30, 0.2), (38, 54, 0.4), (72, 88, 0.3), (96, 110, 0.5), (214, 232, 0.4), (250, 268, 0.3), (274, 290, 0.45), (322, 344, 0.2)): fence(k, ring(a0), ring(a1), b, int(a0))
    for i, a in enumerate((-7, 9, 36, 66, 95, 128, 200, 238, 276, 308)):
        x, z = math.sin(math.radians(a)) * 60, math.cos(math.radians(a)) * 60
        sign(k, x, z, a, 'placa' if i < 2 else 'trefoil', (-1) ** i * (3 + i % 4 * 3))
    k.bake(35)
    k = Kit('malha;lodo')
    g = Kit('brilho;lodo')
    for i, (x, z, r) in enumerate(((3.8, -11.0, 1.8), (-9.4, -8.4, 1.5), (10.6, 3.4, 1.4), (-4.6, 8.0, 1.2), (14.6, -13.0, 1.3))): puddle(k, g, x, z, r, 160 + i)
    spot('luz', 3.0, F + 1.4, -11.0, 16, (10, 2.0, 0.7), 'ToxicLight')
    spot('luz', -8.0, F + 1.4, -8.0, 16, (9, 1.6, 0.6), 'ToxicLight')
    k.bake()
    g.bake()
    for x, z in ((8, 26), (-9, 18), (12, 8), (-14, 0), (16, -8), (-28, 14), (-24, 34), (28, 28), (-40, -4), (40, 2), (2, 2)): spot('toca', x, ground(x, z), z)
    spot('toca', -12, F + 0.14, -38)
    spot('toca', 12, F + 0.14, -28)


def cactus(k, x, z, h, yaw, rng, seed):
    with k.stand(x, z, yaw, 0.2, rng.uniform(14, 32), 0):
        c = 'CactusDark' if seed % 3 else 'Soot'
        k.path([(0, 0, 0), (0, h * 0.5, 0.05), (0, h, 0.1)], [0.26, 0.28, 0.16], 8, c)
        k.blob((0, h, 0.1), 0.16, c, 1, 0, 1, True)
        for s, t in ((1, 0.45), (-1, 0.6)):
            if rng.random() < 0.3: continue
            k.path([(0, h * t, 0), (s * 0.55, h * t + 0.05, 0), (s * 0.6, h * t + 0.6 + rng.random() * 0.4, 0)], [0.15, 0.16, 0.1], 7, c)
        k.solid(k.m, [(sx * 0.24, y, sz * 0.24) for sx in (-1, 1) for y in (0, h) for sz in (-1, 1)])


def gasmask(k, x, y, z, yaw):
    with k.frame(x, y, z, yaw):
        k.blob((0, 0.08, 0), (0.12, 0.14, 0.1), 'Rubber', 1, 0, 1, True)
        for s in (-1, 1): k.tube((s * 0.05, 0.11, 0.07), (s * 0.058, 0.115, 0.115), 0.036, None, 8, 'CharLens')
        k.tube((0, 0.02, 0.07), (0, -0.01, 0.17), 0.045, 0.05, 8, 'ClothOlive')


def lorry(k): carcaca(k, 0, 0, 0, 'caminhao', 'ClothOlive', True, y=0.0, seed=4, falta=((2, -1),))


def marks():
    spot('marca', 0, 0, -31, 0, (34, 0, 26), 'ConcreteDark')
    spot('marca', 0, 0, -4, 0, (24, 1, 24), 'TrinitDark')
    spot('marca', 36, 0, 15, 0, (9, 1, 9), 'Hazard')
    spot('marca', -32, 0, 28, 130, (9, 0, 7), 'PlasterSky')
    spot('marca', -9, 0, 52.6, 82, (2.4, 0, 6), 'LabWhite')
    spot('marca', 9.6, 0, 53.6, 99, (2.4, 0, 6), 'JumpOrange')
    spot('vista', 10, 6, 60)


if __name__ == '__main__':
    reset()
    options = args()
    lab()
    cover()
    glassland()
    silo()
    test_house()
    field()
    marks()
    solids_to_objects()
    if 'exporta' in options: export('DEADZONE/deserto')
    if 'foto' in options:
        show_ground(tint)
        studio((0.72, 0.64, 0.5), 0.75, 2.8)
        photo('deserto_aereo', (46, 44, 58), (0, -3, -8), 26)
        photo('deserto_entrada', (3, 5, 65), (0, 1, 10), 22)
        photo('deserto_cratera', (12, 1.0, 14), (-2, -4.5, -24), 20)
        photo('deserto_salao', (3.4, -4.6, -20.4), (-0.6, -4.6, -34), 16)
    if 'dentro' in options:
        show_ground(tint)
        studio((0.6, 0.62, 0.52), 0.9, 1.8)
        photo('deserto_jaulas', (-8.4, -5.4, -32.4), (-14.5, -6.4, -41), 16)
        photo('deserto_servidores', (8.4, -5.2, -32.0), (14.5, -6.2, -41), 16)
        photo('deserto_casa', (-22, 4.6, 22), (-32, 1.6, 28), 24)
        photo('deserto_silo', (24, 4.4, 27), (36, 4.0, 15), 22)
