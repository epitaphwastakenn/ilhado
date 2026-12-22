from DEADZONE_predios import *

theme[0] = 'tundra'
hall = (0.0, -25.0, 26.0, 20.0, 15.0)
floor = 0.18


def mix(a, b, t): return tuple(a[i] + (b[i] - a[i]) * t for i in range(3))


def out_of(x, z, cx, cz, hx, hz): return math.hypot(max(0, abs(x - cx) - hx), max(0, abs(z - cz) - hz))


def tint(x, z):
    n = noise.noise(Vector((x * 0.045 + 91, z * 0.045 + 17, 0))) * 0.5 + 0.5
    d = noise.noise(Vector((x * 0.19 + 5, z * 0.19 + 77, 0))) * 0.5 + 0.5
    weight = 1 - step(50, 67, math.hypot(x, z) + (n - 0.5) * 16)
    c = mix((0.67, 0.68, 0.7), (0.47, 0.48, 0.5), min(1, max(0, n * 1.3 - 0.1)))
    paved = 1 - step(0, 5, out_of(x, z, 4, -12, 34, 34) + (d - 0.5) * 5)
    c = mix(c, (0.34, 0.35, 0.37), paved * 0.8)
    track = (1 - step(3, 6, abs(x) + (d - 0.5) * 1.6)) * step(-6, 2, z)
    c = mix(c, (0.27, 0.28, 0.3), track * 0.85)
    soot = 1 - step(8, 22, math.hypot(x - 12, z + 26) + (d - 0.5) * 8)
    c = mix(c, (0.17, 0.17, 0.18), soot * 0.8)
    sick = 1 - step(7, 14, math.hypot(x - 37, z - 27) + (d - 0.5) * 4)
    c = mix(c, (0.3, 0.42, 0.26), sick * 0.8)
    return mix((0.9, 0.93, 0.97), c, weight)


def spot_at(k, kind, p, yaw=0.0, size=(1, 1, 1), tag=''):
    q = k.m @ Vector(p)
    base = k.m.to_3x3() @ Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
    return spot(kind, q.x, q.y, q.z, math.degrees(math.atan2(base.x, base.z)), size, tag)


def broken(u0, u1, low, high=15.0, wave=1.6):
    def top(t):
        if t <= u0: return high
        if t >= u1: return low + wave * (0.5 + 0.5 * math.sin(t * 23))
        return high + (low - high) * step(u0, u1, t) + wave * math.sin(t * 31)
    return top


def reactor():
    k = Kit('malha;reator')
    v = Kit('vidro;reator')
    g = Kit('brilho;reator')
    cx, cz, w, d, h = hall
    x0, x1, z0, z1 = cx - w / 2, cx + w / 2, cz - d / 2, cz + d / 2
    slab(k, [(x0 - 0.6, z0 - 0.6), (x1 + 0.6, z0 - 0.6), (x1 + 0.6, z1 + 0.6), (x0 - 0.6, z1 + 0.6)], floor, 0.9, 'ConcreteDark')
    windows = lambda L: tuple((c, 1.7, 8.4, 13.0, 'janela') for c in [L * q / 5 + L / 10 for q in range(5)])
    low = lambda L: tuple((c, 1.1, 2.6, 5.2, 'janela') for c in [L * q / 5 + L / 10 for q in range(5)])
    wall(k, (x0, z1), (x1, z1), h, 0.55, tuple(e for e in windows(w) if e[0] < 22) + ((8.6, 2.7, 0, 6.0, 'porta'),) + tuple(e for e in low(w) if e[0] > 13 or e[0] < 4), broken(0.72, 0.95, 5.5), 0.1, glass=v, seed=2, cap='MetalPlateDark')
    wall(k, (x0, z0), (x0, z1), h, 0.55, windows(d) + low(d), None, 0.1, glass=v, seed=3, cap='MetalPlateDark')
    wall(k, (x1, z1), (x1, z0), h, 0.55, tuple(e for e in windows(d) if e[0] < 6) + ((15.4, 2.6, 0, 9, 'vao'),), broken(0.12, 0.5, 1.4), 0.1, glass=v, seed=4)
    wall(k, (x1, z0), (x0, z0), h, 0.55, tuple(e for e in windows(w) if e[0] > 13) + tuple(e for e in low(w) if e[0] > 15) + ((7.0, 1.6, 0, 3.4, 'vao'),), lambda t: 2.0 + 13.0 * step(0.3, 0.62, t) + 1.2 * math.sin(t * 29) * (1 - step(0.55, 0.7, t)), 0.1, glass=v, seed=5, cap='MetalPlateDark')
    for i in range(7):
        x = x0 + w * i / 6
        if i < 5 and i != 2: k.box((x, h / 2 + 0.1, z1 + 0.42), (0.6, h + 0.2, 0.4), 'Concrete', bevel=0.04)
    for i in range(5):
        z = z0 + d * i / 4
        k.box((x0 - 0.42, h / 2 + 0.1, z), (0.4, h + 0.2, 0.6), 'Concrete', bevel=0.04)
    k.box((x0 + 8.6, 6.55, z1 + 0.42), (7.0, 0.5, 0.6), 'HullRed', bevel=0.05)
    for i in range(5):
        z = z0 + 1.6 + i * (d - 3.2) / 4
        if i in (0, 1): continue
        truss(k, (x0 + 0.3, h, z), (x1 - (0.3 if i == 4 else 7.0 + 3 * (4 - i)), h - (0 if i == 4 else 1.4), z), 1.3, bays=9)
    truss(k, (x0 + 0.3, h, z0 + 5.6), (x0 + 11, h - 4.6, z0 + 6.4), 1.2, bays=6)
    for (px0, px1, pz0, pz1, dy) in ((x0, x0 + 9, z0 + 6, z1, 0), (x0 + 9, x0 + 15, z1 - 5.6, z1, -0.02), (x0, x0 + 5, z0, z0 + 6, 0.01)):
        n = int((px1 - px0) / 1.5)
        for i in range(n):
            u = px0 + (i + 0.5) * (px1 - px0) / n
            k.box((u, h + 0.2 + dy, (pz0 + pz1) / 2), ((px1 - px0) / n - 0.04, 0.12, pz1 - pz0), 'RoofSlate' if i % 3 else 'MetalPlateDark')
    rng = random.Random(4)
    for i in range(9):
        a, b = rng.uniform(x0 + 9, x1 - 2), rng.uniform(z0 + 1, z1 - 6)
        k.box((a, h - 1.0 - rng.random() * 2.2, b), (rng.uniform(1, 2.4), 0.08, rng.uniform(0.6, 1.4)), 'RoofSlate', (rng.uniform(0, 90), rng.uniform(-60, 60), rng.uniform(-40, 40)))

    px, pz = 2.6, -27.2
    ring = lambda y, r, n=28: [(px + math.cos(math.tau * s / n) * r, y, pz + math.sin(math.tau * s / n) * r) for s in range(n)]
    k.rings([ring(floor, 4.5), ring(floor + 0.95, 4.4), ring(floor + 0.95, 3.7), ring(floor + 0.05, 3.62)], lambda i, s: 'Hazard' if i == 1 and s % 4 < 2 else 'Black' if i == 1 else 'ConcreteDark', (False, False), True)
    for s in range(14):
        a0, a1 = math.tau * s / 14, math.tau * (s + 1) / 14
        k.solid(Matrix(), [(px + math.cos(a) * r, y, pz + math.sin(a) * r) for a in (a0, a1) for r in (3.65, 4.5) for y in (0, floor + 0.95)])
    g.rings([ring(floor + 0.34, 3.66), ring(floor + 0.42, 2.4), ring(floor + 0.55, 0.05)], lambda i, s: 'CoreBlue' if i else 'ToxicLight', (False, False))
    for i in range(-4, 5):
        for j in range(-4, 5):
            r = math.hypot(i, j) * 0.72
            if r > 3.2 or rng.random() < 0.28: continue
            y = floor + 0.35 + rng.random() * 0.75 * (1 if rng.random() < 0.6 else 1.9)
            with k.frame(px + i * 0.72 + rng.uniform(-0.05, 0.05), floor + 0.2, pz + j * 0.72, 0, rng.uniform(-12, 12), rng.uniform(-12, 12)): k.box((0, (y - floor) / 2, 0), (0.5, y - floor, 0.5), 'Soot' if rng.random() < 0.6 else 'MetalDark', bevel=0.05)
            if rng.random() < 0.55: g.tube((px + (i + 0.5) * 0.72, floor + 0.3, pz + (j + 0.5) * 0.72), (px + (i + 0.5) * 0.72, floor + 0.7 + rng.random(), pz + (j + 0.5) * 0.72), 0.09, 0.06, 6, 'CoreBlue')
    with k.frame(px + 3.4, floor + 3.1, pz + 1.3, 68, 0, 64):
        disc = lambda y, r: [(math.cos(math.tau * s / 24) * r, y, math.sin(math.tau * s / 24) * r) for s in range(24)]
        k.rings([disc(-0.4, 3.75), disc(0.4, 3.75)], 'ConcreteDark', (True, True), True)
        k.rings([disc(-0.42, 3.78), disc(-0.42, 3.95), disc(0.3, 3.95), disc(0.3, 3.78)], 'Rust', (False, False), True)
        for i in range(-4, 5):
            for j in range(-4, 5):
                if math.hypot(i, j) * 0.78 > 3.3: continue
                k.box((i * 0.78, 0.46, j * 0.78), (0.56, 0.14, 0.56), ('Hazard', 'ClothRed', 'LabTeal', 'MetalPlate', 'MetalPlate')[(i * 3 + j * 5) % 5], bevel=0.04)
                L = rng.uniform(0.5, 2.4)
                k.tube((i * 0.78, -0.4, j * 0.78), (i * 0.78 + rng.uniform(-0.2, 0.2), -0.4 - L, j * 0.78 + rng.uniform(-0.2, 0.2)), 0.07, 0.05, 6, 'Rust' if rng.random() < 0.5 else 'MetalLight', smooth=False)
        k.solid(k.m, [(math.cos(math.tau * s / 12) * 3.9, y, math.sin(math.tau * s / 12) * 3.9) for s in range(12) for y in (-0.45, 0.5)])
    for i in range(-9, 8):
        for j in range(-8, 9):
            x, z = px + i * 0.92, pz + j * 0.92
            r = math.hypot(x - px, z - pz)
            if r < 4.9 or r > 7.4 or not (x0 + 1 < x < x1 - 1 and z0 + 1 < z < z1 - 1): continue
            if rng.random() < 0.22: continue
            k.box((x, floor + 0.03, z), (0.84, 0.06, 0.84), ('Hazard', 'HullRed', 'LabTeal', 'MetalPlate', 'MetalPlate', 'LeadGray')[rng.randrange(6)], bevel=0.02)
    spot('luz', px, floor + 2.6, pz, 22, (20, 5.0, 1.6), 'CoreBlue')
    spot('luz', px - 1.0, floor + 9.0, pz, 12, (17, 2.0, 0.9), 'CoreBlue')
    spot('nucleo', px, floor + 1.0, pz)
    spot('feixe', px, floor + 0.6, pz, 0, (3.4, 46, 0), 'CoreBlue')
    spot('covil', px - 6.4, floor, pz + 1.0)
    spot('caixa', x0 + 2.0, floor + 0.02, z0 + 2.2, 45, tag='nucleo')
    spot('caixa', x0 + 1.4, floor + 0.02, z1 - 2.0, 90, tag='maleta')
    spot('sala', -5.8, floor, -25.0, 0, (12, 6, 17))

    k.box((x0 + 4.4, 11.4, cz), (1.0, 0.9, d - 0.6), 'Hazard', bevel=0.05)
    k.box((x0 + 4.4, 10.4, cz - 2.6), (2.4, 1.1, 1.8), 'Hazard', bevel=0.08)
    cable(k, [(x0 + 4.4, 10.0, cz - 2.6), (x0 + 4.6, 5.6, cz - 2.4)], 0.04)
    k.box((x0 + 4.6, 5.3, cz - 2.4), (0.5, 0.5, 0.3), 'Hazard', (20, 0, 14), 0.08)
    for i in range(3): k.box((x0 + 0.9 + i * 1.7, floor + 1.4, z1 - 0.7), (1.5, 2.8, 0.7), 'LabTeal', bevel=0.03, solid=True)
    for i in range(3): k.box((x0 + 0.9 + i * 1.7, floor + 1.9, z1 - 1.07), (1.1, 1.2, 0.05), 'MetalPlateDark', bevel=0.02)
    for q in range(16): (g if q % 5 == 1 else k).box((x0 + 0.55 + (q % 8) * 0.55, floor + 1.55 + (q // 8) * 0.5, z1 - 1.11), (0.1, 0.1, 0.03), ('Hazard', 'Red', 'ToxicGlow')[q % 3] if q % 5 == 1 else ('MetalDark', 'EyeWhite', 'HullRed')[q % 3])
    rubble(k, 11.6, -31.6, 6.4, 46, ('Concrete', 'ConcreteDark', 'Brick', 'Soot'), 6, big=1.5, rebar=True)
    rubble(k, 14.6, -22.5, 4.6, 26, ('Concrete', 'ConcreteDark', 'Soot'), 9, big=1.1, rebar=True)
    rubble(k, 7.0, -34.4, 3.4, 16, ('Concrete', 'Soot', 'Brick'), 10, y=floor, big=0.9, rebar=True)
    rubble(k, -2.0, -32.6, 2.2, 9, ('Concrete', 'ConcreteDark'), 11, y=floor, big=0.6)
    for i, (x, z, yaw, c) in enumerate(((-7.6, -20.4, 30, 'LabWhite'), (-9.4, -30.8, 140, 'HazmatSuit'), (-3.2, -21.8, 260, 'LabWhite'))): skeleton(k, x, z, yaw, 'deitado', c, floor, 40 + i, 'LabWhite' if i != 1 else None)
    for i in range(4): barrel(k, x0 + 1.2 + (i % 2) * 0.75, z0 + 6.4 + (i // 2) * 0.7, i * 40, 'Hazard', False, floor)
    for i in range(3): drift(k, x0 - 1.3 + i * 0.6, -30 + i * 5.4, 2.6, 0.9, i, 'SnowMid', 0)
    k.bake(35)
    v.bake()
    g.bake()
    shell(None, 'reator')


def chimney():
    k = Kit('malha;chamine')
    g = Kit('brilho;chamine')
    x, z, H = -9.6, -41.5, 32.0
    base = ground(x, z)
    ring = lambda y, r: [(x + math.cos(math.tau * s / 18) * r, base + y, z + math.sin(math.tau * s / 18) * r) for s in range(18)]
    rad = lambda y: 1.75 - 0.62 * y / H
    n = 10
    for i in range(n):
        y0, y1 = H * i / n, H * (i + 1) / n
        k.rings([ring(y0, rad(y0)), ring(y1, rad(y1))], 'HullRed' if i % 2 else 'Airliner', (False, False), True)
    k.rings([ring(H, rad(H)), ring(H + 0.25, rad(H) + 0.14), ring(H + 0.25, rad(H) - 0.16), ring(H - 1.5, rad(H) - 0.2)], 'MetalDark', (False, True), True)
    k.solid(Matrix(), [(x + math.cos(math.tau * s / 10) * 1.75, base + y, z + math.sin(math.tau * s / 10) * 1.75) for s in range(10) for y in (-0.5, 12)])
    top = 23.0
    for s in range(4):
        a = math.tau * (s + 0.5) / 4
        b = math.tau * (s + 1.5) / 4
        for q in range(7):
            y0, y1 = top * q / 7, top * (q + 1) / 7
            r0, r1 = 3.5 - 1.3 * q / 7, 3.5 - 1.3 * (q + 1) / 7
            p0, p1 = (x + math.cos(a) * r0, base + y0, z + math.sin(a) * r0), (x + math.cos(a) * r1, base + y1, z + math.sin(a) * r1)
            q0, q1 = (x + math.cos(b) * r0, base + y0, z + math.sin(b) * r0), (x + math.cos(b) * r1, base + y1, z + math.sin(b) * r1)
            k.tube(p0, p1, 0.1, None, 5, 'HullRed', smooth=False)
            k.tube(p1, q1, 0.06, None, 4, 'MetalPlateDark', smooth=False)
            k.tube(p0, q1, 0.045, None, 4, 'MetalPlateDark', smooth=False)
            k.tube(q0, p1, 0.045, None, 4, 'MetalPlateDark', smooth=False)
        k.solid(Matrix(), [(x + math.cos(a) * 3.5 + sx, y, z + math.sin(a) * 3.5 + sz) for sx in (-0.15, 0.15) for sz in (-0.15, 0.15) for y in (base - 0.5, base + 6)])
    for y in (11.0, top): k.rings([ring(y, rad(y) + 0.05), ring(y, rad(y) + 1.1), ring(y + 0.1, rad(y) + 1.1), ring(y + 0.1, rad(y) + 0.05)], 'MetalPlateDark', (False, False))
    for y in (H - 0.6, top + 0.6):
        for s in range(4):
            a = math.tau * s / 4
            g.blob((x + math.cos(a) * (rad(y) + 0.16), base + y, z + math.sin(a) * (rad(y) + 0.16)), 0.17, 'Red', 0)
    k.bake(35)
    g.bake()


def cooling():
    k = Kit('malha;torre')
    g = Kit('brilho;torre')
    x, z, H, leg = -35.0, -16.0, 27.0, 3.5
    base = 0.0
    rad = lambda y: 8.0 * math.sqrt(1 + ((y - 19.5) / 15.2) ** 2)
    sides, rows = 32, 13
    rng = random.Random(12)
    limit = []
    for s in range(sides):
        deg = (s + 0.5) * 360 / sides
        bite = max(bump(deg, 50, 46) * 13.5, bump(deg, 28, 16) * 4)
        limit.append(H - bite - (rng.uniform(0, 1.2) if bite > 0.2 else 0))
    hole = lambda s, i: (s, i) in ((21, 4), (21, 5), (22, 4), (22, 5), (22, 6), (23, 5))
    ys = [leg + (H - leg) * i / rows for i in range(rows + 1)]

    def pt(s, y, t):
        a = math.tau * s / sides
        r = rad(y) - t
        return (x + math.cos(a) * r, base + y, z + math.sin(a) * r)
    here = lambda s, i: 0 <= i < rows and ys[i] < limit[s % sides] - 0.4 and not hole(s % sides, i)
    for s in range(sides):
        for i in range(rows):
            if not here(s, i): continue
            y0, y1 = ys[i], min(ys[i + 1], limit[s])
            o = [pt(s, y0, 0), pt(s + 1, y0, 0), pt(s + 1, y1, 0), pt(s, y1, 0)]
            q = [pt(s, y0, 0.42), pt(s + 1, y0, 0.42), pt(s + 1, y1, 0.42), pt(s, y1, 0.42)]
            stain = noise.noise(Vector((s * 0.5, i * 0.18, 3))) > 0.26
            k.face(o[::-1], 'HullRed' if i == rows - 1 or i == rows - 3 else 'ConcreteDark' if stain else 'Concrete', True)
            k.face(q, 'ConcreteDark', True)
            for (ds, di, e0, e1) in ((0, -1, 0, 1), (1, 0, 1, 2), (0, 1, 2, 3), (-1, 0, 3, 0)):
                if not here(s + ds, i + di) or di == 1 and y1 < ys[i + 1]: k.face([o[e1], o[e0], q[e0], q[e1]], 'ConcreteDark')
        if s % 2 == 0:
            pts = [pt(s, y, -0.07) for y in ys if y < min(limit[s], limit[s - 1])]
            if len(pts) > 1: k.path(pts, 0.09, 4, 'Concrete', smooth=False)
        a = pt(s, leg, 0.2)
        for ds in (-1, 1):
            b = Vector(pt(s + ds * 0.5, 0, 0))
            c = Vector((x, 0, z))
            foot = c + (b - c) * 1.03
            k.tube((foot.x, -0.4, foot.z), a, 0.24, 0.2, 6, 'Concrete', smooth=False)
    for s in range(sides):
        a = pt(s + 0.5, 0, 0)
        if s % 4 == 0: k.solid(Matrix(), [(a[0] + sx, y, a[2] + sz) for sx in (-0.3, 0.3) for sz in (-0.3, 0.3) for y in (-0.3, leg)])
    disc = lambda r, y: [(x + math.cos(math.tau * s / 24) * r, y, z + math.sin(math.tau * s / 24) * r) for s in range(24)]
    k.rings([disc(9.2, 0.02), disc(9.2, 0.5), disc(8.7, 0.5), disc(8.7, 0.1)], 'Concrete', (False, False))
    k.rings([disc(8.72, 0.12), disc(6.0, 0.15)], 'IceDark', (False, False))
    k.rings([disc(6.0, 0.15), disc(3.6, 0.17)], 'Ice', (False, False))
    g.rings([disc(3.6, 0.17), disc(0.1, 0.2)], 'ToxicLight', (False, False))
    for s in range(12): k.solid(Matrix(), [(x + math.cos(math.tau * (s + e) / 12) * r, y, z + math.sin(math.tau * (s + e) / 12) * r) for e in (0, 1) for r in (8.7, 9.25) for y in (0, 0.5)])
    k.solid(Matrix(), [(x + math.cos(math.tau * s / 12) * 8.8, y, z + math.sin(math.tau * s / 12) * 8.8) for s in range(12) for y in (-0.3, 0.15)])
    spot('luz', x, 2.4, z, 30, (15, 3.2, 0.8), 'ToxicLight')
    for i, end in enumerate(((5.6, 2.0), (-1.4, 6.2), (-6.0, -1.0), (2.2, -6.2), (6.0, -3.4))):
        tendril(k, g, [(x, 0.3, z), (x + end[0] * 0.5 + 0.7 * math.sin(i), 0.32, z + end[1] * 0.5 + 0.7 * math.cos(i)), (x + end[0], 0.24, z + end[1])], 0.3, i + 9)
    for i in range(7):
        a = math.tau * i / 7 + 0.3
        r = 2.4 + 0.7 * (i % 3)
        px, pz = x + math.cos(a) * r, z + math.sin(a) * r
        k.blob((px, 0.5, pz), (0.55, 0.75, 0.55), 'RotFlesh', 1, 0.07, i, True, True)
        g.blob((px + 0.14, 0.82, pz + 0.2), (0.34, 0.42, 0.34), 'ToxicGlow', 1, 0.04, i)
    spot('covil', x + 1.0, 0.2, z + 5.0)
    spot('caixa', x - 5.4, 0.17, z - 3.6, 236, tag='maleta')
    spot('sala', x, 0.17, z, 0, (11, 4, 11))
    spot('sombra', x, 5, z, 0, (17, 11, 17))
    for deg in (20, 62, 118, 300):
        a = math.radians(deg)
        top = (x + math.cos(a) * 9.0, 0.56, z + math.sin(a) * 9.0)
        for r, w in ((12.0, 2.8), (7.2, 2.5)): ramp(k, top, Vector((x + math.cos(a + 0.03) * r, 0, z + math.sin(a + 0.03) * r)), w, 'Concrete', 0.16)
    rubble(k, x + 9.6, z + 11.0, 4.4, 26, ('Concrete', 'ConcreteDark', 'HullRed'), 31, big=1.4, rebar=True)
    skeleton(k, x + 3.6, z + 4.4, 60, 'deitado', 'HazmatSuit', 0.16, 51)
    skeleton(k, x - 3.4, z + 4.8, 300, 'deitado', 'ClothOlive', 0.16, 52)
    k.bake(35)
    g.bake()
    shell(None, 'torre')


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


def control():
    k = Kit('malha;controle')
    v = Kit('vidro;controle')
    g = Kit('brilho;controle')
    x0, x1, z0, z1, h = 18.0, 34.0, -2.0, 10.0, 3.9
    slab(k, [(x0 - 0.3, z0 - 0.3), (x1 + 0.3, z0 - 0.3), (x1 + 0.3, z1 + 0.3), (x0 - 0.3, z1 + 0.3)], floor, 0.8, 'FloorTile')
    wall(k, (x0, z1), (x1, z1), h, 0.35, ((3.0, 1.2, 1.1, 2.9, 'janela'), (8.0, 0.9, 0, 2.5, 'porta'), (13.0, 1.4, 1.1, 2.9, 'janela')), None, 0.1, 0.8, ('PlasterMint', 'PlasterMint'), glass=v, seed=20, cap='MetalPlateDark')
    wall(k, (x0, z0), (x0, z1), h, 0.35, ((2.6, 0.9, 0, 2.5, 'porta'), (8.4, 1.6, 1.1, 2.9, 'janela')), None, 0.1, 0.8, ('PlasterMint', 'PlasterMint'), glass=v, seed=21, cap='MetalPlateDark')
    wall(k, (x1, z1), (x1, z0), h, 0.35, ((6.0, 1.4, 1.1, 2.9, 'janela'),), broken(0.55, 0.9, 1.5, 3.9, 0.4), 0.1, 0.8, ('PlasterMint', 'PlasterMint'), glass=v, seed=22)
    wall(k, (x1, z0), (x0, z0), h, 0.35, ((11.0, 1.4, 1.1, 2.9, 'janela'),), None, 0.1, 0.8, ('PlasterMint', 'PlasterMint'), glass=v, seed=23, cap='MetalPlateDark')
    wall(k, (x0 + 5.4, z0), (x0 + 5.4, z1), h - 0.1, 0.22, ((2.6, 0.85, 0, 2.4, 'porta'), (9.4, 0.85, 0, 2.4, 'porta')), None, 0.1, 0.8, ('PlasterCream', 'PlasterCream'), seed=24)
    wall(k, (x0 + 5.4, z0 + 5.2), (x0, z0 + 5.2), h - 0.1, 0.22, (), None, 0.1, 0.8, ('PlasterCream', 'PlasterCream'), seed=25)
    for (a, b, c, d) in ((x0 - 0.35, x0 + 10.4, z0 - 0.35, z1 + 0.35), (x0 + 10.4, x1 + 0.35, z0 + 4.6, z1 + 0.35)): k.box(((a + b) / 2, h + 0.25, (c + d) / 2), (b - a, 0.3, d - c), 'ConcreteDark', bevel=0.04, solid=True)
    k.box((x0 + 12.4, h - 0.9, z0 + 2.2), (4.2, 0.26, 4.4), 'ConcreteDark', (6, 24, 10), 0.04, solid=True)
    for i, (x, z, yaw, w) in enumerate(((x0 + 8.0, z0 + 1.0, 0, 3.6), (x0 + 11.9, z0 + 1.0, 0, 3.6), (x0 + 15.2, z0 + 3.7, -90, 3.4), (x0 + 15.2, z0 + 7.4, -90, 3.4))): console(k, g, x, floor, z, yaw, w, 60 + i)
    for i, (x, z, yaw) in enumerate(((x0 + 9.0, z0 + 5.2, 0), (x0 + 12.4, z0 + 6.4, -60))): console(k, g, x, floor, z, yaw + 180, 2.6, 70 + i, tall=False)
    chair(k, x0 + 9.0, floor, z0 + 3.9, 160)
    chair(k, x0 + 11.4, floor, z0 + 5.0, 40, fallen=True)
    chair(k, x0 + 13.2, floor, z0 + 8.4, 220)
    skeleton(k, x0 + 9.05, z0 + 3.95, 0, 'sentado', 'LabWhite', floor + 0.42, 61, 'LabWhite')
    with k.frame(x0 + 5.53, 3.0, z0 + 6.2, 90):
        k.tube((0, 0, 0), (0, 0, 0.07), 0.36, None, 16, 'EyeWhite')
        k.tube((0, 0, 0.07), (0, 0, 0.08), 0.3, None, 16, 'Airliner')
        k.box((0.05, 0.09, 0.09), (0.03, 0.22, 0.01), 'Black', (0, 0, -30))
        k.box((-0.1, -0.02, 0.09), (0.03, 0.24, 0.01), 'Black', (0, 0, 78))
    locker_row(k, x0 + 0.62, floor, z0 + 8.7, 90, 6, 'LabTeal', seed=8)
    locker_row(k, x0 + 4.94, floor, z0 + 8.0, -90, 5, 'LabTeal', seed=9)
    k.box((x0 + 2.8, floor + 0.44, z0 + 8.6), (0.5, 0.08, 3.4), 'WoodLight', bevel=0.02)
    for s in (-1.4, 1.4): k.box((x0 + 2.8, floor + 0.21, z0 + 8.6 + s), (0.42, 0.42, 0.08), 'MetalDark')
    k.solid(Matrix(), [(x0 + 2.8 + sx, y, z0 + 8.6 + sz) for sx in (-0.25, 0.25) for y in (floor, floor + 0.48) for sz in (-1.7, 1.7)])
    for i, (dx, dz) in enumerate(((2.7, 7.4), (2.9, 9.6))): k.box((x0 + dx, floor + 0.53, z0 + dz), (0.34, 0.1, 0.28), 'LabWhite' if i else 'ClothGray', (30 * i, 0, 0), 0.03)
    table(k, x0 + 2.4, floor, z0 + 1.5, 0, 2.2, 0.9, loot=-0.4)
    for i in range(3): chair(k, x0 + 1.6 + i * 0.8, floor, z0 + 2.5, 180, 'ClothOrange', i == 2)
    k.tube((x0 + 3.0, floor + 0.86, z0 + 1.5), (x0 + 3.0, floor + 0.98, z0 + 1.5), 0.17, 0.16, 12, 'BlossomPink')
    for i in range(5): k.tube((x0 + 3.0 + 0.1 * math.cos(i * 1.256), floor + 0.98, z0 + 1.5 + 0.1 * math.sin(i * 1.256)), (x0 + 3.0 + 0.1 * math.cos(i * 1.256), floor + 1.07, z0 + 1.5 + 0.1 * math.sin(i * 1.256)), 0.01, None, 4, 'EyeWhite')
    shelf(k, x0 + 4.9, floor, z0 + 3.6, -90, 1.8, 2.0, 'MetalPlate', seed=33)
    for i in range(4): k.tube((x0 + 0.6 + i * 0.9, h - 0.05, z0 + 0.3), (x0 + 1.0 + i * 0.9, h - 0.5 - 0.1 * (i % 2), z0 + 0.3), 0.012, None, 3, 'ClothRed')
    spot('sala', x0 + 10.6, floor, z0 + 6.0, 0, (9.0, 6, 10.4))
    spot('sala', x0 + 2.7, floor, z0 + 8.6, 0, (4.6, 3, 6.0))
    spot('sala', x0 + 2.7, floor, z0 + 2.6, 0, (4.6, 3, 4.6))
    spot('caixa', x0 + 14.4, floor + 0.02, z0 + 9.9, 200, tag='maleta')
    spot('sombra', x0 + 8, floor + 1.8, z0 + 6, 0, (17, 4.4, 12.4))
    spot('luz', x0 + 10.6, 3.2, z0 + 5.6, 68, (9, 2.4, 2.4), 'CoreBlue')
    spot('luz', x0 + 2.7, 3.2, z0 + 8.4, 74, (7, 1.8, 3.0), 'Flash')
    k.tube((x0 + 3, h + 0.4, z0 + 3), (x0 + 3, h + 6.4, z0 + 3), 0.09, 0.04, 6, 'MetalDark')
    for i in range(4): k.tube((x0 + 2.3, h + 3.4 + i * 0.8, z0 + 3), (x0 + 3.7, h + 3.4 + i * 0.8, z0 + 3), 0.03, None, 4, 'MetalDark')
    with k.frame(x0 + 7.4, h + 1.5, z1 - 2.4, 214, -38):
        dish = [[(math.cos(math.tau * s / 14) * r, math.sin(math.tau * s / 14) * r, r * r * 0.42) for s in range(14)] for r in (0.05, 0.6, 1.2)]
        k.rings(dish, 'Airliner', (True, False), True)
        k.rings([[(p[0], p[1], p[2] - 0.05) for p in row] for row in dish], 'MetalPlate', (True, False), True, True)
    k.tube((x0 + 7.4, h + 0.4, z1 - 2.4), (x0 + 7.4, h + 1.6, z1 - 2.4), 0.09, None, 6, 'MetalDark')
    for i in range(3): drift(k, x0 + 3 + i * 5.0, z0 - 0.8, 2.4, 0.7, 80 + i, 'SnowMid')
    k.bake(35)
    v.bake()
    g.bake()
    shell(None, 'controle')


def yard():
    k = Kit('malha;canos')
    for off, y in ((0.0, 5.6), (1.5, 5.6)):
        pipe(k, [(-13.2, y, -21.0 - off), (-18.4, y, -21.0 - off), (-22.2, y, -19.8 - off), (-24.6, y - 0.4, -19.4 - off), (-26.2, 2.6, -19.0 - off), (-26.6, -0.3, -19.0 - off)], 0.52, 'MetalPlate', 'LabTeal', True, 3)
    trestle(k, -16.4, -21.8, 5.05, 0, 2.2)
    trestle(k, -21.4, -20.9, 5.05, 14, 2.2)
    pipe(k, [(13.4, 4.4, -18.2), (17.6, 4.4, -18.2), (22.4, 4.4, -18.2), (29.6, 4.4, -18.2), (31.4, 4.0, -18.2), (31.6, 0.4, -18.2)], 0.3, 'Rust', 'MetalDark', True, 5)
    for x in (18.4, 23.6, 28.6): trestle(k, x, -18.2, 4.08, 0, 1.0)
    tank(k, 30.0, -26.0, 3.1, 5.0, 'Airliner')
    tank(k, 37.4, -22.4, 2.7, 4.2, 'Airliner', yaw=60)
    tank(k, 34.6, -33.0, 2.6, 4.0, 'Airliner', 21, 130, ladder=False)
    for i in range(5): barrel(k, 26.4 + (i % 3) * 0.8, -31.6 - (i // 3) * 0.8, i * 31, 'Hazard', i == 4)
    k.bake(35)

    k = Kit('malha;patio')
    g = Kit('brilho;patio')
    helicopter(k, g, -9.6, 5.6)
    bus(k, -21.0, 31.0, 24)
    for i, (x, z, yaw, c) in enumerate(((-17.6, 33.4, 10, 'ClothRed'), (-17.0, 31.6, 60, 'Leather'), (-18.2, 28.6, 100, 'ClothNavy'), (-16.4, 29.4, 20, 'ClothGray'), (-19.0, 36.6, 45, 'ClothGreen'))): suitcase(k, x, z, yaw, c, i % 2 == 0, i == 3)
    with k.stand(-14.6, 34.6, 114, 0.05):
        for s in (-1.4, 1.4): k.box((s, 1.2, -0.5), (0.1, 2.4, 0.1), 'MetalPlateDark')
        k.box((0, 2.42, 0), (3.4, 0.12, 1.6), 'RoofSlate', bevel=0.03)
        k.box((0, 1.3, -0.55), (2.8, 1.6, 0.05), 'PlasterSky')
        k.box((0, 0.46, -0.3), (2.4, 0.08, 0.4), 'WoodLight', bevel=0.02)
        teddy(k, -0.7, 0.5, -0.28, 10)
    ferris(k, -40.0, 24.0)
    playground(k)
    mast(k, g, 9.6, -9.4, 160, 6.4, 0)
    mast(k, g, -14.4, -11.0, 40, 6.2, 11, False)
    spot('luz', 9.4, 6.3, -10.0, 70, (17, 2.8, 2.2), 'Flash')
    generator(k, 12.0, -10.4, 70)
    cable(k, [(11.6, 0.4, -10.2), (10.8, 0.05, -9.8), (9.6, 0.3, -9.4)], 0.03)
    dozer(k, 10.6, -13.6, 200)
    sandbags(k, (-1.4, -11.6), (3.4, -12.4), 3, 'ClothKhaki', 3)
    sandbags(k, (5.0, -11.6), (8.0, -9.8), 3, 'ClothKhaki', 4)
    for i in range(6): crate(k, -6.4 + (i % 3) * 1.3, -11.6 + (i // 3) * 1.1, i * 9, (1.1, 0.8, 0.8), 'ClothOlive' if i % 2 else 'LeadGray', y=0.05)
    puddle(k, g, 36.8, 27.2, 7.6, 91, 0.34, 'ToxicDark')
    spot('luz', 36.8, 1.4, 27.2, 18, (15, 2.6, 0.7), 'ToxicLight')
    with k.stand(30.6, 29.4, 72, 0.0):
        for i in range(8): k.box((0, 0.34, -1.6 + i * 0.75), (1.7, 0.08, 0.62), 'PlankDark', (0, 0, (-1) ** i * 2), 0.012)
        for s in (-0.75, 0.75):
            for q in (-1.6, 1.0, 3.4): k.tube((s, -1.4, q), (s, 0.9, q), 0.08, None, 6, 'WoodDark')
        k.solid(k.m, [(sx * 0.85, y, zz) for sx in (-1, 1) for y in (0.1, 0.38) for zz in (-1.9, 4.0)])
    for i, (x, z, lie) in enumerate(((34.0, 24.0, True), (39.6, 24.6, False), (41.6, 29.6, True), (33.4, 32.4, False))): barrel(k, x, z, i * 70, 'Hazard', lie, None, True)
    for i, (x, z, yaw, c) in enumerate(((5.6, 6.6, 20, 'burnt'), (13.6, 20.6, 108, 'ClothRed'), (17.0, 24.4, 82, 'PlasterMint'), (-8.6, 19.6, 160, 'PlasterCream'))): car(k, x, z, yaw, 'Soot' if c == 'burnt' else c, c == 'burnt')
    k.bake(35)
    g.bake()


def helicopter(k, g, x, z):
    base = ground(x, z)
    with k.frame(x, base + 1.0, z, 52, 8, 24):
        prof = [(-2.4, 0.45, 0.6), (-1.6, 1.05, 1.1), (0.4, 1.15, 1.2), (1.6, 0.95, 1.0), (2.5, 0.5, 0.55), (2.8, 0.12, 0.14)]
        k.rings([[(math.cos(math.tau * s / 12) * w, math.sin(math.tau * s / 12) * h, zz) for s in range(12)] for zz, w, h in prof], lambda i, s: 'CharLens' if i in (2, 3) and s in (1, 2, 3, 4) else 'ClothOlive', (True, True), True)
        k.path([(0, 0.25, -2.0), (0.1, 0.45, -4.0), (0.6, 0.3, -5.4)], [0.5, 0.32, 0.26], 8, 'ClothOlive')
        k.box((0, 1.35, -0.2), (0.9, 0.5, 1.8), 'ClothOlive', bevel=0.1)
        k.tube((0, 1.5, 0), (0, 2.0, 0), 0.12, None, 8, 'MetalDark')
        for a, L, droop in ((20, 5.2, 0.5), (140, 2.2, 0.1), (255, 4.4, 1.1)):
            r = math.radians(a)
            k.path([(0, 1.95, 0), (math.cos(r) * L * 0.5, 1.95 - droop * 0.2, math.sin(r) * L * 0.5), (math.cos(r) * L, 1.95 - droop, math.sin(r) * L)], [0.12, 0.13, 0.1], 4, 'MetalDark', smooth=False)
        for s in (-1, 1): k.box((s * 1.18, -0.05, -0.2), (0.05, 1.3, 1.4), 'Black', bevel=0.02)
        for s in (-1, 1): k.path([(s * 0.9, -1.2, 1.4), (s * 0.95, -1.25, 0), (s * 0.9, -1.2, -1.6)], 0.06, 5, 'MetalDark')
        with k.frame(1.21, 0.1, 1.05, 90): trefoil(k, 0.3, 'Hazard')
        k.solid(k.m, [(sx * 1.15, y, zz) for sx in (-1, 1) for y in (-1.1, 1.3) for zz in (-2.2, 2.4)])
    with k.stand(x - 6.4, z - 4.0, 80, -0.3, 6, 60):
        k.path([(0, 0.3, 1.4), (0, 0.4, 0), (0, 0.7, -1.6)], [0.26, 0.2, 0.12], 8, 'ClothOlive')
        k.box((0, 1.2, -1.6), (0.12, 1.5, 0.8), 'ClothOlive', (0, -20, 0), 0.03)
        for a in (30, 150, 270): k.box((0.18 + math.cos(math.radians(a)) * 0.0, 1.5 + math.sin(math.radians(a)) * 0.5, -1.6 + math.cos(math.radians(a)) * 0.5), (0.04, 1.0, 0.12), 'MetalDark', (0, a, 0))
    rubble(k, x + 2.4, z - 3.0, 2.4, 12, ('Soot', 'MetalPlateDark', 'ClothOlive'), 61, big=0.4, solid=False)
    skeleton(k, x + 3.6, z + 2.6, 80, 'deitado', 'ClothOlive', seed=62, helmet='ClothOlive')


def teddy(k, x, y, z, yaw):
    with k.frame(x, y, z, yaw):
        k.blob((0, 0.16, 0), (0.13, 0.15, 0.11), 'Leather', 1, 0, 1, True)
        k.blob((0, 0.39, 0.01), (0.11, 0.105, 0.1), 'Leather', 1, 0, 1, True)
        k.blob((0, 0.36, 0.1), (0.05, 0.04, 0.04), 'PlasterCream', 0)
        for s in (-1, 1):
            k.blob((s * 0.085, 0.49, 0), 0.042, 'Leather', 0)
            k.blob((s * 0.15, 0.22, 0.05), (0.05, 0.05, 0.1), 'Leather', 0)
            k.blob((s * 0.08, 0.05, 0.12), (0.055, 0.055, 0.12), 'Leather', 0)
            k.box((s * 0.04, 0.42, 0.095), (0.022, 0.022, 0.02), 'Black')


def ferris(k, x, z):
    base = ground(x, z)
    with k.frame(x, base, z, 58):
        hub, R = 6.6, 5.4
        for s in (-1, 1):
            for q in (-1, 1): k.tube((q * 2.9, -0.4, s * 1.5), (0, hub, s * 0.7), 0.15, 0.12, 6, 'LabTeal', solid=True)
            k.tube((-1.7, 2.9, s * 1.2), (1.7, 2.9, s * 1.2), 0.07, None, 5, 'LabTeal')
        k.tube((0, hub, -0.95), (0, hub, 0.95), 0.24, None, 10, 'MetalDark')
        n = 12
        P = lambda i, s, r=R: (math.cos(math.tau * i / n + 0.2) * r, hub + math.sin(math.tau * i / n + 0.2) * r, s * 0.62)
        for i in range(n):
            for s in (-1, 1):
                if (i, s) not in ((3, 1), (7, -1)): k.tube((0, hub, s * 0.7), P(i, s), 0.045, None, 4, 'MetalPlate', smooth=False)
                k.tube(P(i, s), P(i + 1, s), 0.06, None, 4, 'MetalPlate', smooth=False)
                k.tube(P(i, s, R * 0.62), P(i + 1, s, R * 0.62), 0.035, None, 4, 'MetalPlate', smooth=False)
            k.tube(P(i, -1), P(i, 1), 0.05, None, 4, 'MetalPlate', smooth=False)
            if i in (2, 9): continue
            p = P(i, 0)
            c = 'LifeVest' if i % 2 else 'BlossomYellow'
            with k.frame(p[0], p[1] - 0.95, p[2], 0, 0, (-1) ** i * (4 + i % 5 * 3)):
                k.rings([[(math.cos(math.tau * s / 8) * r, y, math.sin(math.tau * s / 8) * r * 0.8) for s in range(8)] for y, r in ((-0.35, 0.34), (-0.2, 0.55), (0.12, 0.6), (0.12, 0.5), (-0.14, 0.42))], c, (True, True), False)
                for a in (45, 225): k.tube((math.cos(math.radians(a)) * 0.52, 0.1, math.sin(math.radians(a)) * 0.42), (0, 0.92, 0), 0.03, None, 4, 'MetalDark')
                k.rings([[(math.cos(math.tau * s / 8) * r, y, math.sin(math.tau * s / 8) * r * 0.8) for s in range(8)] for y, r in ((0.8, 0.62), (1.05, 0.05))], 'HullRed', (True, True))
    for dx, dz, r in ((3.8, 2.4, 70), (-2.6, 4.0, 200)):
        with k.stand(x + dx, z + dz, r, -0.3, 80): k.rings([[(math.cos(math.tau * s / 8) * q, y, math.sin(math.tau * s / 8) * q * 0.8) for s in range(8)] for y, q in ((-0.35, 0.34), (-0.2, 0.55), (0.12, 0.6), (0.12, 0.5), (-0.14, 0.42))], 'LifeVest', (True, True), False)


def playground(k):
    with k.stand(-31.6, 36.0, 30, 0.1):
        for s in (-1.9, 1.9):
            for q in (-0.8, 0.8): k.tube((s, 0, q), (s, 2.4, 0), 0.05, None, 5, 'HullRed')
        k.tube((-1.9, 2.4, 0), (1.9, 2.4, 0), 0.06, None, 6, 'HullRed')
        for u, a in ((-0.9, 14), (0.6, -8)):
            for q in (-0.22, 0.22): k.tube((u + q, 2.4, 0), (u + q, 0.6, math.sin(math.radians(a)) * 1.8), 0.014, None, 3, 'MetalDark')
            k.box((u, 0.58, math.sin(math.radians(a)) * 1.8), (0.52, 0.05, 0.24), 'WoodLight', (0, a, 0), 0.012)
    with k.stand(-27.6, 40.2, 320, 0.05):
        k.tube((0, 0, 0), (0, 0.5, 0), 0.1, None, 8, 'MetalDark')
        k.tube((0, 0.46, 0), (0, 0.54, 0), 1.25, None, 14, 'LabTeal')
        for a in range(0, 360, 60): k.path([(math.cos(math.radians(a)) * 0.3, 0.54, math.sin(math.radians(a)) * 0.3), (math.cos(math.radians(a)) * 0.75, 1.15, math.sin(math.radians(a)) * 0.75), (math.cos(math.radians(a)) * 1.12, 0.54, math.sin(math.radians(a)) * 1.12)], 0.03, 5, 'HullRed')
    with k.stand(-34.6, 41.6, 210, 0.0):
        k.box((0, 0.1, 0), (3.0, 0.2, 3.0), 'WoodDark', (8, 0, 0), 0.03)
        k.blob((0, 0.16, 0), (1.35, 0.24, 1.35), 'SnowMid', 1, 0.07, 5, True)
    with k.stand(-24.8, 36.8, 80, 0.0):
        k.box((0, 0.45, 0), (1.9, 0.08, 0.5), 'WoodLight', bevel=0.02)
        for s in (-0.7, 0.7): k.box((s, 0.22, 0), (0.1, 0.44, 0.44), 'Concrete')
        k.box((0, 0.8, -0.24), (1.9, 0.34, 0.06), 'WoodLight', (0, -10, 0), 0.02)


def dozer(k, x, z, yaw):
    with k.stand(x, z, yaw, 0.0, -7, 5, r=0.8):
        for s in (-1, 1):
            k.box((s * 0.85, 0.4, 0), (0.42, 0.72, 2.6), 'Rubber', bevel=0.22, solid=True)
            for q in range(7): k.box((s * 0.85, 0.78, -1.05 + q * 0.35), (0.46, 0.05, 0.1), 'MetalDark')
        k.box((0, 0.85, -0.1), (1.3, 0.7, 2.0), 'MechaYellow', bevel=0.1, solid=True)
        k.box((0, 1.35, -0.45), (0.9, 0.4, 0.9), 'MechaYellow', bevel=0.08)
        k.box((0, 0.62, 1.7), (2.3, 0.95, 0.14), 'MechaGray', (0, -12, 0), 0.03, solid=True)
        for s in (-0.6, 0.6): k.tube((s, 0.7, 0.8), (s, 0.6, 1.65), 0.07, None, 6, 'MetalDark')
        k.tube((0.3, 1.5, -0.6), (0.3, 2.7, -0.75), 0.02, None, 4, 'MetalDark')
        k.box((-0.2, 1.68, -0.2), (0.34, 0.26, 0.3), 'MetalPlateDark', bevel=0.04)
        k.tube((-0.2, 1.68, -0.05), (-0.2, 1.68, 0.03), 0.09, None, 8, 'CharLens')


def gate():
    k = Kit('malha;guarita')
    g = Kit('brilho;guarita')
    with k.stand(6.2, 52.4, 180, 0.05, r=1.2):
        k.box((0, 0.1, 0), (2.8, 0.2, 2.8), 'Concrete')
        for (c, s, col) in (((-1.25, 1.35, 0), (0.12, 2.3, 2.6), 'PlasterMint'), ((0, 1.35, 1.25), (2.6, 2.3, 0.12), 'PlasterMint'), ((0, 0.75, -1.25), (2.6, 1.1, 0.12), 'PlasterMint')): k.box(c, s, col, bevel=0.02, solid=True)
        for s in (-1, 1): k.box((s * 1.2, 1.9, -1.25), (0.14, 1.2, 0.14), 'MetalPlateDark')
        k.box((0, 2.6, 0), (3.2, 0.16, 3.2), 'RoofSlate', bevel=0.04, solid=True)
        k.box((-0.3, 1.0, -0.8), (1.5, 0.07, 0.6), 'WoodLight', bevel=0.01)
        chair(k, -0.2, 0.2, 0.2, 180)
        k.blob((0, 2.7, 0), (1.5, 0.22, 1.5), 'Snow', 1, 0.05, 7, True, False, 0, 0.0)
    with k.stand(3.6, 53.6, 0, 0.1):
        k.box((0, 0.6, 0), (0.4, 1.2, 0.4), 'Hazard', bevel=0.03)
        with k.frame(0, 1.05, 0, 0, 0, -58):
            for i in range(8): k.box((-0.4 - i * 0.72, 0, 0.26), (0.72, 0.14, 0.08), 'HullRed' if i % 2 else 'Airliner')
    for x, z, yaw in ((-4.8, 54.6, -8), (-7.6, 53.6, -22), (-2.2, 48.4, 70), (10.2, 53.0, 24)): jersey(k, x, z, yaw)
    watchtower(k, -13.0, 50.4, 200, 6.8, 3)
    tent(k, 15.0, 46.0, 214, 4.6, 6.0, 2.7, 'ClothOlive', 'ClothKhaki')
    table(k, 14.0, low_ground(14, 45, 0.8) + 0.02, 45.2, 124, 2.0, 0.7, color='ClothOlive')
    for i in range(4):
        q = Vector((14.0, low_ground(14, 45, 0.8) + 0.9, 45.2)) + Vector((math.sin(math.radians(214)) * (i - 1.5) * 0.44, 0, math.cos(math.radians(214)) * (i - 1.5) * 0.44))
        gasmask(k, q.x, q.y, q.z, 124)
    spot('sala', 15.0, ground(15, 46), 46.0, 214, (3.8, 4, 5.0))
    spot('caixa', 16.7, ground(16.7, 47.4) + 0.02, 47.6, 214, tag='maleta')
    with k.stand(22.6, 43.0, 240, 0.1, 0, 0, r=1.4): lorry(k)
    ring = lambda a, r=57.5: (math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r)
    for a0, a1, b in ((9, 24, 0.0), (24, 42, 0.2), (52, 72, 0.35), (92, 112, 0.2), (112, 130, 0.5), (150, 172, 0.25), (188, 208, 0.3), (222, 244, 0.2), (256, 276, 0.45), (296, 316, 0.25), (328, 346, 0.1)): fence(k, ring(a0), ring(a1), b, int(a0))
    for i, a in enumerate((-9, 14, 47, 80, 118, 146, 180, 214, 250, 286, 322)):
        x, z = math.sin(math.radians(a)) * 60, math.cos(math.radians(a)) * 60
        sign(k, x, z, a, 'placa' if i < 2 else 'trefoil', (-1) ** i * (2 + i % 4 * 2))
    for i in range(10):
        x, z = 24.6 + (i % 5) * 1.9, 12.8 + (i // 5) * 3.0
        cross(k, x + 0.3 * math.sin(i), z, 180, (-1) ** i * (2 + i % 3), 'MetalPlateDark' if i % 3 else 'WoodDark', helmet='ClothOlive' if i % 2 else 'LabWhite')
        gasmask(k, x + 0.3 * math.sin(i), ground(x, z) + 1.12, z + 0.12, 180) if i % 3 == 0 else None
    k.bake(35)
    g.bake()


def gasmask(k, x, y, z, yaw):
    with k.frame(x, y, z, yaw):
        k.blob((0, 0.08, 0), (0.12, 0.14, 0.1), 'Rubber', 1, 0, 1, True)
        for s in (-1, 1): k.tube((s * 0.05, 0.11, 0.07), (s * 0.058, 0.115, 0.115), 0.036, None, 8, 'CharLens')
        k.tube((0, 0.02, 0.07), (0, -0.01, 0.17), 0.045, 0.05, 8, 'ClothOlive')


def lorry(k):
    k.box((0, 0.68, 0), (1.9, 0.24, 6.4), 'MetalDark', bevel=0.03)
    k.box((0, 1.6, 2.3), (2.1, 1.6, 1.6), 'ClothOlive', bevel=0.12)
    k.box((0, 1.05, 3.3), (1.5, 0.9, 0.9), 'ClothOlive', bevel=0.12)
    k.box((0, 1.98, 3.11), (1.8, 0.6, 0.05), 'CharLens', bevel=0.03)
    for s in (-0.6, 0.6): k.box((s, 1.1, 3.77), (0.26, 0.26, 0.05), 'EyeWhite', bevel=0.05)
    n = 7
    arch = lambda zz, r: [(math.cos(math.pi * i / (n - 1)) * 1.1 * r, 1.5 + math.sin(math.pi * i / (n - 1)) * 1.5 * r, zz) for i in range(n)]
    rows = [arch(z, 1) for z in (1.3, 0.2, -1.0, -2.2, -3.2)]
    for i in range(4):
        for s in range(n - 1):
            if (i, s) in ((2, 2), (3, 1), (3, 2)): continue
            k.face([rows[i][s], rows[i][s + 1], rows[i + 1][s + 1], rows[i + 1][s]], 'ClothKhaki', True, True)
    for z in (1.3, -0.9, -3.2): k.path(arch(z, 1.02), 0.045, 5, 'MetalDark')
    for s in (-1, 1): k.box((s * 1.08, 1.15, -0.95), (0.08, 0.7, 4.5), 'ClothOlive', bevel=0.02)
    for s in (-1, 1):
        for z in (2.6, -1.2, -2.4):
            with k.frame(s * 0.98, 0.46, z, 90): wheel(k, 0.5, 0.32)
    k.solid(k.m, [(sx * 1.1, y, z) for sx in (-1, 1) for y in (0.1, 2.9) for z in (-3.3, 3.6)])


def woods():
    k = Kit('malha;mata')
    rng = random.Random(91)
    keep = [(0, -25, 18), (-35, -16, 16), (26, 4, 12), (34, -27, 11), (-9.6, 5.6, 9), (-21, 31, 8), (-40, 24, 9), (-30, 38, 9), (37, 27, 11), (0, 50, 8), (0, 36, 6), (0, 22, 6), (15, 46, 7), (22, 43, 7), (28, 14, 9), (-13, 50, 5), (15, 22, 5), (10, -12, 5), (-9.6, -41.5, 6)]
    n = 0
    for _ in range(1600):
        if n >= 30: break
        a, d = rng.random() * math.tau, rng.uniform(18, 56.5)
        x, z = math.sin(a) * d, math.cos(a) * d
        if any(math.hypot(x - q[0], z - q[1]) < q[2] for q in keep): continue
        keep.append((x, z, 4.6))
        pine(k, x, z, rng.uniform(6.5, 10.5), n + 5, rng)
        n += 1
        spot('tronco', x, ground(x, z), z, 0, (0.45, 0, 0))
    for i in range(26):
        a, d = rng.random() * math.tau, rng.uniform(12, 57)
        x, z = math.sin(a) * d, math.cos(a) * d
        if any(math.hypot(x - q[0], z - q[1]) < q[2] * 0.75 for q in keep[:15]): continue
        if rng.random() < 0.6: drift(k, x, z, rng.uniform(1.2, 3.0), rng.uniform(0.25, 0.6), 200 + i, rng.choice(('Snow', 'SnowMid')))
        else: k.rock(x, ground(x, z) + 0.05, z, rng.uniform(0.3, 0.9), rng.choice(('SlateRock', 'TundraRock', 'SlateDark')), i, True)
    k.bake(35)
    k = Kit('malha;restos')
    g = Kit('brilho;restos')
    for i, (x, z, yaw, c, h) in enumerate(((3.0, 12.0, 40, 'HazmatSuit', None), (-4.2, 26, 200, 'ClothOlive', 'ClothOlive'), (14.6, -6.4, 100, 'HazmatSuit', None), (-19, 12, 10, 'LabWhite', None), (24.5, 32, 60, 'LabWhite', None), (-26, -34, 310, 'HazmatSuit', None), (20.6, -38, 130, None, None), (-30, 30, 250, 'ClothRed', None))): skeleton(k, x, z, yaw, 'deitado' if i % 3 else 'sentado', c, seed=70 + i, helmet=h)
    for i, (x, z, r) in enumerate(((17.4, -13.6, 1.4), (22.6, -35.4, 1.7), (-22.6, -33.6, 1.5), (-15.4, 17.6, 1.1), (6.4, 28.6, 1.2), (-3.6, -8.4, 0.9))): puddle(k, g, x, z, r, 140 + i)
    for i, (x, z) in enumerate(((16.2, -12.0), (17.0, -11.7), (23.8, -36.6), (-21.4, -35.4), (-20.8, -34.8), (7.8, 29.4), (-28, 4), (-27.4, 4.8))): barrel(k, x, z, i * 50, ('Hazard', 'Rust')[i % 2], i % 3 == 2)
    tires(k, 11.2, 23.0, 4)
    k.bake(35)
    g.bake()
    for x, z in ((-6, 14), (10, 14), (-20, 6), (20, 18), (24, -12), (-18, -34), (-30, 14), (2, 34), (14, 34), (-26, -36), (30, -40)): spot('toca', x, ground(x, z), z)
    spot('toca', -8.0, floor, -22.0)


def pine(k, x, z, h, seed, rng):
    base = low_ground(x, z, 0.3)
    lean = rng.uniform(1, 9)
    snapped = rng.random() < 0.24
    top = h * (0.5 if snapped else 1)
    with k.frame(x, base - 0.2, z, rng.random() * 360, lean):
        k.tube((0, 0, 0), (0, top, 0), 0.2 + h * 0.012, 0.03 if not snapped else 0.16, 7, 'AshBark', smooth=False)
        if snapped:
            for i in range(4): k.tube((math.cos(i * 1.6) * 0.1, top - 0.05, math.sin(i * 1.6) * 0.1), (math.cos(i * 1.6) * 0.13, top + rng.uniform(0.2, 0.6), math.sin(i * 1.6) * 0.13), 0.05, 0.003, 4, 'WoodLight', smooth=False)
        n = int(top * 2.0)
        for i in range(n):
            y = top * (0.22 + 0.74 * i / n)
            L = (1 - y / h) * h * 0.26 * rng.uniform(0.55, 1.1) + 0.15
            a = i * 2.4 + rng.random() * 0.6
            k.tube((0, y, 0), (math.cos(a) * L, y - L * 0.28, math.sin(a) * L), 0.035 + 0.01 * (1 - y / h), 0.006, 4, 'AshBark', smooth=False)
            if rng.random() < 0.16: k.blob((math.cos(a) * L * 0.6, y - L * 0.15 + 0.05, math.sin(a) * L * 0.6), (L * 0.36, 0.07, 0.12), 'Snow', 0, 0.05, i)
        k.solid(k.m, [(math.cos(math.tau * s / 6) * 0.26, y, math.sin(math.tau * s / 6) * 0.26) for s in range(6) for y in (0, 3.2)])


def marks():
    spot('marca', 0, 0, -25, 0, (26, 0, 20), 'Concrete')
    spot('marca', 2.6, 0, -27.2, 0, (8, 1, 8), 'CoreBlue')
    spot('marca', -35, 0, -16, 0, (25, 1, 25), 'Concrete')
    spot('marca', 26, 0, 4, 0, (16, 0, 12), 'PlasterMint')
    for x, z in ((30, -26), (37.4, -22.4), (34.6, -33)): spot('marca', x, 0, z, 0, (5.6, 1, 5.6), 'Airliner')
    spot('marca', 37, 0, 27, 0, (13, 1, 13), 'ToxicLight')
    spot('marca', -40, 0, 24, 58, (10, 0, 1.6), 'LifeVest')
    spot('vista', -12, 6, 58)


if __name__ == '__main__':
    reset()
    options = args()
    reactor()
    chimney()
    cooling()
    control()
    yard()
    gate()
    woods()
    marks()
    solids_to_objects()
    if 'exporta' in options: export('DEADZONE/tundra')
    if 'foto' in options:
        show_ground(tint)
        studio((0.62, 0.68, 0.7), 0.7, 2.4)
        photo('tundra_aereo', (50, 44, 62), (-2, 2, -8), 26)
        photo('tundra_entrada', (-3, 5, 66), (-2, 7, 0), 22)
        photo('tundra_reator', (-14, 6.5, 6), (2, 5, -26), 20)
        photo('tundra_nucleo', (-8.5, 3.0, -17.2), (4, 1.2, -28), 18)
    if 'dentro' in options:
        show_ground(tint)
        studio((0.5, 0.56, 0.58), 0.9, 1.6)
        photo('tundra_controle', (25.4, 2.0, 8.8), (31, 1.2, -1), 18)
        photo('tundra_vestiario', (20.8, 1.9, 3.8), (20.6, 1.1, 10), 16)
        photo('tundra_torre', (-26, 1.9, -8), (-38, 3.0, -19), 16)
        photo('tundra_parque', (-22, 4.4, 42), (-38, 3.4, 24), 22)
