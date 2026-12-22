from DEADZONE_props import *

theme[0] = 'ilha'


def mix(a, b, t): return tuple(a[i] + (b[i] - a[i]) * t for i in range(3))


def tint(x, z):
    n = noise.noise(Vector((x * 0.045 + 91, z * 0.045 + 17, 0))) * 0.5 + 0.5
    d = noise.noise(Vector((x * 0.19 + 5, z * 0.19 + 77, 0))) * 0.5 + 0.5
    distance = math.hypot(x, z)
    weight = 1 - step(50, 67, distance + (n - 0.5) * 16)
    natural = (0.4, 0.62, 0.25)
    c = mix((0.41, 0.38, 0.27), (0.31, 0.29, 0.23), n)
    c = mix(c, (0.52, 0.49, 0.3), step(34, 56, distance) * (1 - n * 0.6))
    along = step(54, 44, z) * step(-20, -12, z)
    side = abs(x - 2.4 * math.sin(z * 0.06)) + (d - 0.5) * 2.4
    c = mix(c, (0.23, 0.17, 0.13), along * (1 - step(4.5, 9.5, side)))
    burn = max(1 - step(4, 12, math.hypot(x - 33, z - 22)), 1 - step(5, 13, math.hypot(x + 25, z - 14)), 1 - step(3, 9, math.hypot(x - 24, z + 2)))
    c = mix(c, (0.13, 0.12, 0.11), burn * 0.85)
    sick = 1 - step(14, 30, math.hypot(x, z + 36) + (d - 0.5) * 9)
    c = mix(c, (0.27, 0.36, 0.15), sick * 0.72)
    return mix(natural, c, weight)


def livery(angle):
    a = angle % 360
    side = a if a <= 90 or a >= 270 else 180 - a
    side = side if side <= 180 else side - 360
    if side < -34: return 'MetalPlate'
    if side < -8: return 'AirlinerTeal'
    if side < 4: return 'AirlinerOrange'
    return 'Airliner'


def fuselage(k, z0, z1, radius, center=lambda z: 0.0, sides=24, pitch=0.5, tear=(0.0, 0.0), windows=True, holes=(), lining='PlasterWhite', seed=1, flatten=None):
    rng = random.Random(seed)
    n = max(2, int(round((z1 - z0) / pitch)))
    ragged = [[rng.uniform(0, tear[e]) + (0.7 * tear[e] * (0.5 + 0.5 * math.sin(s * 1.3 + e * 2 + seed))) for s in range(sides)] for e in (0, 1)]

    def pt(i, s, r_off):
        z = z0 + (z1 - z0) * i / n
        a = math.tau * s / sides
        r = radius(z) - r_off
        y = math.sin(a) * r + center(z)
        if flatten: y = max(y, flatten(z) + r_off)
        return (math.cos(a) * r, y, z)

    def present(i, s):
        if i < 0 or i >= n: return False
        z = z0 + (z1 - z0) * (i + 0.5) / n
        s %= sides
        if tear[0] and z - z0 < ragged[0][s]: return False
        if tear[1] and z1 - z < ragged[1][s]: return False
        deg = (s + 0.5) * 360 / sides
        if windows and radius(z) > 1.6 and i % 2 == 0 and (15 <= deg <= 30 or 150 <= deg <= 165): return False
        for (ha, hb, za, zb) in holes:
            wob = 0.35 * math.sin(i * 1.7 + s)
            if za + wob < z < zb + wob and (ha <= deg <= hb if ha <= hb else (deg >= ha or deg <= hb)): return False
        return True
    thick = 0.11
    for i in range(n):
        for s in range(sides):
            if not present(i, s): continue
            deg = (s + 0.5) * 360 / sides
            o = [pt(i, s, 0), pt(i, s + 1, 0), pt(i + 1, s + 1, 0), pt(i + 1, s, 0)]
            q = [pt(i, s, thick), pt(i, s + 1, thick), pt(i + 1, s + 1, thick), pt(i + 1, s, thick)]
            k.face(o, livery(deg), True)
            bare = rng.random() < 0.05
            k.face(q[::-1], 'MetalLight' if bare else lining if deg > 200 or deg < 340 else 'MetalPlateDark', True)
            for (di, ds, e0, e1) in ((-1, 0, 0, 1), (1, 0, 2, 3), (0, -1, 3, 0), (0, 1, 1, 2)):
                if not present(i + di, s + ds): k.face([o[e1], o[e0], q[e0], q[e1]], 'MetalPlateDark')
    for i in range(0, n + 1, 2):
        z = z0 + (z1 - z0) * i / n
        for s in range(sides):
            if present(i, s) and present(i - 1, s) and (rng.random() < 0.93 or 200 < (s + 0.5) * 360 / sides < 340): continue
            near = present(i, s) or present(i - 1, s) or present(i + 1, s) or present(i - 2, s) or present(i, s + 1) or present(i, s - 1)
            if not near: continue
            a, b = Vector(pt(i, s, 0.13)), Vector(pt(i, s + 1, 0.13))
            k.tube(a, b, 0.05, None, 4, 'MetalPlate', (True, True), False)
    for s in range(0, sides, 2):
        for e, z in ((0, z0), (1, z1)):
            if not tear[e]: continue
            i = 0 if e == 0 else n
            L = rng.uniform(0.1, tear[e] * 0.75)
            j = i + (int(tear[e] / pitch) + 1) * (1 if e == 0 else -1)
            j = min(n, max(0, j))
            p, q = Vector(pt(j, s, 0.12)), Vector(pt(i, s, 0.12))
            k.tube(p, p.lerp(q, 0.4 + 0.6 * rng.random()) + Vector((rng.uniform(-0.12, 0.12), rng.uniform(-0.12, 0.12), 0)), 0.028, 0.012, 4, 'MetalLight', smooth=False)


def seat_row(k, count=3, color='AirlinerTeal', masks=False, belt=True):
    for i in range(count):
        x = (i - (count - 1) / 2) * 0.52
        k.box((x, 0.42, 0.02), (0.47, 0.13, 0.48), color, bevel=0.035)
        k.box((x, 0.82, -0.23), (0.46, 0.74, 0.12), color, (0, -10, 0), 0.04)
        k.box((x, 1.12, -0.27), (0.32, 0.2, 0.13), 'ClothWhite', (0, -10, 0), 0.03)
        if belt: k.box((x, 0.495, 0.08), (0.45, 0.015, 0.05), 'MetalDark')
    for i in range(count + 1):
        x = (i - count / 2) * 0.52
        k.box((x, 0.62, -0.02), (0.05, 0.06, 0.44), 'MetalPlateDark', bevel=0.01)
        if i in (0, count): k.box((x, 0.2, 0), (0.05, 0.4, 0.34), 'MetalPlate')


def digits(k, text, h, color, thick=0.02):
    font = {'4': [((0, 1), (0, 0.5)), ((0, 0.5), (0.6, 0.5)), ((0.6, 1), (0.6, 0))], '1': [((0.3, 1), (0.3, 0))], '7': [((0, 1), (0.6, 1)), ((0.6, 1), (0.25, 0))]}
    x = 0
    for c in text:
        for a, b in font[c]:
            pa, pb = Vector((x + a[0] * h, a[1] * h, 0)), Vector((x + b[0] * h, b[1] * h, 0))
            d = (pb - pa)
            k.box(tuple((pa + pb) / 2), (d.length + 0.16 * h, 0.16 * h, thick), color, (0, 0, math.degrees(math.atan2(d.y, d.x))))
        x += h * 0.85


def wing(k, span=12.5, root=4.8, tip=1.7, sweep=4.6, thick=0.52, torn=True, color='Airliner', glow=None, light='Red', seed=1):
    rng = random.Random(seed)
    n = 9
    profile = [(0.0, 0.0), (0.08, 0.36), (0.32, 0.5), (0.65, 0.3), (1.0, 0.03), (0.65, -0.2), (0.32, -0.34), (0.08, -0.26)]
    rows = []
    for i in range(n + 1):
        t = i / n
        chord = root + (tip - root) * t
        rows.append([(t * span + (rng.uniform(-0.5, 0.7) if torn and i == 0 else 0), h * thick * (1 - 0.55 * t), sweep * t + chord * (u - 0.35)) for u, h in profile])
    k.rings(rows, lambda i, s: 'MetalPlate' if s in (3, 4) else ('AirlinerOrange' if i == n - 1 else color), (False, True), True)
    inner = [[(p[0] + 0.3, p[1] * 0.4, p[2] * 0.96) for p in rows[0]]]
    k.face(inner[0], 'MetalDark', False, True)
    if torn:
        for q in range(7):
            z = -1.5 + q * 0.55
            k.path([(0.3, 0.02, z), (-0.35 - rng.random() * 0.6, rng.uniform(-0.15, 0.2), z + rng.uniform(-0.1, 0.1))], [0.05, 0.02], 4, 'MetalLight', smooth=False)
    for i in range(3):
        t0 = 0.12 + i * 0.28
        x0, x1 = t0 * span, (t0 + 0.22) * span
        c = root + (tip - root) * (t0 + 0.11)
        z = sweep * (t0 + 0.11) + c * 0.5
        k.box(((x0 + x1) / 2, 0.1 * thick, z), (x1 - x0, 0.05, c * 0.22), 'MetalLight', (-math.degrees(math.atan2(sweep - (root - tip) * 0.35, span)), 0, 0), 0.01)
    if glow:
        glow.push(k.m)
        glow.blob((span, 0.06, sweep + tip * 0.05), 0.16, light, 1)
        glow.stack.pop()


def engine(k, burnt=False, blades=True):
    c = 'Soot' if burnt else 'AirlinerTeal'
    rows = [(0.0, 0.86), (0.05, 1.0), (0.55, 1.12), (1.6, 1.08), (2.5, 0.84), (3.1, 0.62)]
    ring = lambda z, r: [(math.cos(math.tau * s / 20) * r, math.sin(math.tau * s / 20) * r, z) for s in range(20)]
    k.rings([ring(z, r) for z, r in rows], lambda i, s: 'MetalLight' if i < 1 else c if i < 4 else 'MetalPlateDark', (False, False), True)
    k.rings([ring(0.0, 0.86), ring(0.5, 0.8)], 'MetalPlateDark', (False, False), True, True)
    k.rings([ring(0.5, 0.8), ring(0.51, 0.02)], 'Black', (False, False))
    k.rings([ring(3.1, 0.62), ring(2.8, 0.5), ring(3.9, 0.05)], 'MetalDark', (False, True), True)
    k.rings([ring(0.32, 0.03), ring(0.12, 0.05), ring(0.44, 0.24)], 'MetalLight', (True, False), True)
    if blades:
        for s in range(14):
            with k.frame(0, 0, 0.4, 0, 0, s * 360 / 14): k.face([(0.2, -0.05, 0.03), (0.78, -0.11, 0.05), (0.78, 0.1, -0.06), (0.2, 0.05, -0.03)], 'MetalPlate' if not burnt else 'Rust', False, True)
    k.solid(k.m, [(math.cos(math.tau * s / 10) * 1.05, math.sin(math.tau * s / 10) * 1.05, z) for s in range(10) for z in (0, 2.7)])


def plane(out):
    round_ = lambda z: 1.95
    k = Kit('malha;cauda')
    g = Kit('brilho;cauda')
    with k.frame(9.6, 1.1, 31.5, 28, -4, -13):
        tail = lambda z: 1.95 if z < 1 else 1.95 - (z - 1) * 0.165
        rise = lambda z: 0.0 if z < 1 else (z - 1) * 0.1
        fuselage(k, -3.6, 9.4, tail, rise, tear=(2.2, 0), windows=True, seed=5)
        k.blob((0, rise(9.4), 9.4), (0.57, 0.57, 0.7), 'MetalPlate', 1, 0, 1, True)
        fin = [[(s * 0.14 * (1 - t * 0.6) * w, 1.5 + rise(5) + t * 6.0, z) for s, w, z in ((0, 1, 3.6 + t * 4.1), (1, 1, 5.0 + t * 3.8), (1, 0.7, 7.6 + t * 2.7), (0, 1, 8.7 + t * 2.1), (-1, 0.7, 7.6 + t * 2.7), (-1, 1, 5.0 + t * 3.8))] for t in (0, 0.33, 0.66, 1.0)]
        k.rings(fin, lambda i, s: 'AirlinerTeal' if i > 0 else 'Airliner', (True, True), True)
        for s in (-1, 1):
            with k.frame(s * 0.135, 5.6, 8.35, 90 * s, 0, 0):
                k.face([(math.cos(math.tau * q / 16) * 0.82, math.sin(math.tau * q / 16) * 0.82, 0.02) for q in range(16)], 'AirlinerOrange')
                for w in range(2): k.path([(-0.9 + q * 0.3, -0.35 - w * 0.36 + 0.1 * math.sin(q * 1.9), 0.03) for q in range(7)], 0.055, 4, 'Airliner', smooth=False)
        with k.frame(0.5, rise(7) + 0.35, 7.4):
            wing(k, 4.6, 2.4, 1.1, 1.7, 0.3, False, seed=3)
        with k.frame(-0.5, rise(7) + 0.35, 7.4, 180, 180, 0):
            wing(k, 1.7, 2.4, 1.9, 0.6, 0.3, True, seed=4)
        k.box((0, -0.92, 0.6), (3.2, 0.09, 7.0), 'ClothNavy', solid=True)
        for z in (-0.6, 0.6, 1.8):
            with k.frame(1.02, -0.87, z): seat_row(k)
        with k.frame(-1.0, -0.87, 1.4, 14): seat_row(k)
        spot_at(k, 'caixa', (-0.92, -0.92, -1.1), 84, tag='maleta')
        k.solid(k.m, [(s * 0.2, y, z) for s in (-1, 1) for y, z in ((1.6, 3.6), (1.6, 8.8), (7.6, 7.7), (7.6, 10.8))])
        g.push(k.m)
        g.blob((0, 7.75, 9.4), 0.15, 'Red', 1)
        g.stack.pop()
    o = k.bake(32)
    shell(o, 'cauda')
    g.bake()

    k = Kit('malha;cabine')
    v = Kit('vidro;cabine')
    with k.frame(-0.4, 0.82, 5.0, 4, 3, 11):
        fuselage(k, -6.6, 6.6, round_, tear=(2.4, 2.8), holes=((150, 235, -2.6, 2.2), (40, 88, 2.2, 4.4)), seed=11)
        k.box((0, -0.92, 0), (3.3, 0.1, 11.2), 'ClothNavy', solid=True)
        k.box((0, -0.862, 0), (0.62, 0.012, 11.0), 'ClothBlue')
        for z in (-4.4, -3.2, -2.0, 3.6, 4.7):
            with k.frame(1.03, -0.87, z, 0, 0, 0): seat_row(k)
        for z, y in ((-4.2, 0), (3.4, 12)):
            with k.frame(-1.03, -0.87, z, y): seat_row(k)
        with k.frame(-0.9, -0.5, 0.6, 60, 82, 12): seat_row(k)
        for s in (-1, 1):
            for z in (-3.6, -1.2, 1.3, 3.8):
                if s < 0 and -2 < z < 2: continue
                loose = z == 1.3
                k.box((s * 1.24, 1.0 - (0.35 if loose else 0), z), (0.72, 0.42, 2.3), 'Airliner', (0, 0, s * -22 + (26 if loose else 0)), 0.09)
        for i, z in enumerate((-3.4, -2.2, 3.6, 4.6)):
            for x in (0.7, 1.15):
                k.tube((x, 1.0, z), (x + 0.03, 0.28 + 0.1 * (i % 2), z), 0.008, None, 3, 'ClothWhite', (False, False))
                k.tube((x + 0.03, 0.28 + 0.1 * (i % 2), z), (x + 0.03, 0.18 + 0.1 * (i % 2), z), 0.05, 0.035, 7, 'ClothYellow')
        spot_at(k, 'sala', (0, -0.85, 0), 4, (2.6, 5, 9.6))
        spot_at(k, 'caixa', (1.0, -0.86, 0.7), -86, tag='maleta')
        for z, reach in ((5.45, 3.4), (-5.45, -3.2)):
            end = k.m @ Vector((0.1, -0.9, z + reach))
            ramp(k, (0, -0.875, z), end, 2.0, 'MetalPlate')
    o = k.bake(32)
    shell(o, 'cabine')
    v.bake()

    k = Kit('malha;bico')
    g = Kit('brilho;bico')
    with k.frame(0.3, 1.42, -6.6, 180 + 2, 4.6, -5):
        nose = lambda z: 1.95 if z < 8.2 else 1.95 * math.sqrt(max(0.02, 1 - ((z - 8.2) / 4.3) ** 2.2))
        drop = lambda z: 0.0 if z < 8.2 else -((z - 8.2) / 4.3) ** 2 * 0.5
        fuselage(k, 0.0, 12.3, nose, drop, tear=(2.6, 0), windows=True, holes=((330, 30, 8.0, 10.4),), seed=21)
        for s in (-1, 1):
            for q, (z, a) in enumerate(((10.2, 62), (10.95, 48))):
                r = nose(z)
                p = (math.cos(math.radians(a)) * r * s, math.sin(math.radians(a)) * r + drop(z), z)
                k.box(p, (0.72, 0.5, 0.06), 'CharLens', (s * (38 + q * 22), -42, 0), 0.04)
        k.box((0, -0.92, 4.4), (3.3, 0.1, 8.6), 'MetalPlateDark', solid=True)
        for i in range(7): k.box((0, -0.862, 0.9 + i * 1.15), (3.0, 0.02, 0.07), 'MetalLight')
        k.box((0, 0.1, 8.55), (0.12, 1.9, 0.1), 'MetalPlate')
        k.box((-1.15, 0.2, 8.6), (1.2, 2.1, 0.09), 'PlasterCream', solid=True)
        for s in (-1, 1): k.box((s * 1.5, -0.55, 3.5), (0.5, 0.7, 5.0), 'MetalPlate', bevel=0.05)
        crate(k, -0.95, 3.2, 8, (1.0, 0.8, 0.8), 'HazmatSuit', -0.86, stripe='Black')
        crate(k, -0.9, 4.3, -12, (0.9, 0.7, 0.75), 'ClothOlive', -0.86)
        for z in (1.6, 5.6): cable(k, [(-1.7, 1.0, z), (-0.4, 1.5, z + 0.4), (1.2, 0.9, z + 1.4)], 0.025, 'Rubber', 0.35)
        spot_at(k, 'sala', (0, -0.85, 4.2), 182, (2.4, 3, 7.0))
        ramp(k, (0, -0.875, 0.2), k.m @ Vector((-0.1, -0.9, -3.0)), 2.1, 'MetalPlateDark')
        g.push(k.m)
        g.box((0.2, 1.62, 2.4), (0.3, 0.05, 0.5), 'Red')
        g.box((-0.2, 1.62, 6.4), (0.3, 0.05, 0.5), 'Red')
        g.stack.pop()
        light_at(k, (0.0, 1.3, 4.4), 'Red', 5.5, 2.2, 0.75)
    o = k.bake(32)
    shell(o, 'bico')
    g.bake()

    k = Kit('malha;asas')
    g = Kit('brilho;asas')
    with k.frame(-19.5, ground(-19.5, 12) + 1.05, 12, 196, 5, -5): wing(k, 13, 5.0, 1.8, 4.8, glow=g, light='ToxicGlow', seed=7)
    with k.frame(-24.4, ground(-24.4, 16) + 0.85, 15.2, 20, -7, 14): engine(k)
    with k.frame(24.6, ground(24.6, -2) - 2.1, -2.2, 32, 10, 78): wing(k, 12.4, 5.0, 1.8, 4.4, glow=g, light='Red', seed=9)
    k.solid(Matrix(), [(24.6 + sx * 2.0, y, -2.2 + sz * 1.2) for sx in (-1, 1) for y in (-1, 6) for sz in (-1, 1)])
    k.solid(Matrix(), [(-20 + sx, ground(-20, 12) + h, 12 + sz) for sx, sz in ((0, -2.2), (0, 2.6), (-12, -3.5), (-12, -5.5)) for h in (0, 0.8)])
    with k.frame(33.4, ground(33, 22) + 0.65, 23.2, 212, 14, 20): engine(k, True)
    rubble(k, 33, 22, 5.5, 16, ('Soot', 'MetalPlateDark', 'Rust'), 4, big=0.55, solid=False)
    for i, (x, z, yaw, w, d, tilt) in enumerate(((6.8, 17, 30, 2.2, 1.6, 12), (-7.4, 24, 80, 2.8, 1.7, -9), (-5.6, 38, 15, 1.9, 1.2, 24), (12, 5, 110, 2.4, 1.4, 6), (-10.5, 2, 40, 1.8, 1.8, 15), (15.5, 14, 75, 3.0, 1.5, -18), (5.2, 45, 160, 1.6, 1.2, 10), (-14, 30, 10, 2.0, 1.4, 8))):
        with k.stand(x, z, yaw, -0.12, tilt):
            for s in range(4):
                a0, a1 = -0.6 + s * 0.3, -0.6 + (s + 1) * 0.3
                q = [(math.sin(a0) * w, math.cos(a0) * w - w * 0.8, -d / 2), (math.sin(a1) * w, math.cos(a1) * w - w * 0.8, -d / 2), (math.sin(a1) * w, math.cos(a1) * w - w * 0.8, d / 2 + 0.3 * math.sin(s * 2)), (math.sin(a0) * w, math.cos(a0) * w - w * 0.8, d / 2)]
                k.face(q, ('Airliner', 'AirlinerTeal', 'AirlinerOrange', 'Airliner')[(s + i) % 4], True, True)
            for s in (-0.45, 0.0, 0.45): k.path([(math.sin(a) * w * 0.97, math.cos(a) * w * 0.97 - w * 0.8, s * d) for a in (-0.6, -0.2, 0.2, 0.6)], 0.035, 4, 'MetalPlate', smooth=False)
    k.bake(32)
    g.bake()


def spot_at(k, kind, p, yaw=0.0, size=(1, 1, 1), tag=''):
    q = k.m @ Vector(p)
    base = k.m.to_3x3() @ Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
    return spot(kind, q.x, q.y, q.z, math.degrees(math.atan2(base.x, base.z)), size, tag)


def light_at(k, p, color, reach, power, flicker=0.2, speed=1.5):
    q = k.m @ Vector(p)
    return spot('luz', q.x, q.y, q.z, flicker * 100, (reach, power, speed), color)


def join(objects):
    for o in bpy.context.selected_objects: o.select_set(False)
    for o in objects: o.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    bpy.ops.object.join()
    return objects[0]


def apply(obj, **mods):
    for name in list(obj.modifiers.keys()):
        bpy.context.view_layer.objects.active = obj
        bpy.ops.object.modifier_apply(modifier=name)


def mound():
    k = Kit('morro')
    for (c, r) in (((0, -3, -36.5), (21.5, 13.6, 20.5)), ((-9, -2, -42), (13, 12.5, 12)), ((10, -3, -30), (11, 10.5, 11)), ((3, 2, -44), (10.5, 11.5, 10)), ((-7, -3, -25), (9, 8.2, 8.5)), ((6.5, -3, -22.5), (7.5, 7.4, 7.5))):
        k.blob(c, r, 'Basalt', 3, 0)
    outer = k.bake()
    m = outer.modifiers.new('r', 'REMESH')
    m.mode, m.voxel_size = 'VOXEL', 0.8
    apply(outer)
    for v in outer.data.vertices:
        u = Vector((-v.co.x, v.co.z, -v.co.y))
        n = noise.noise(u * 0.13 + Vector((3, 7, 1))) * 1.9 + noise.noise(u * 0.31) * 0.95
        d = Vector((u.x, (u.y + 3) * 0.7, u.z + 36.5)).normalized()
        u += d * n
        layer = 3.4 + 0.8 * noise.noise(Vector((u.x * 0.05, 0, u.z * 0.05)))
        tilt = u.y + u.x * 0.16 + 1.3 * noise.noise(Vector((u.x * 0.09, 4, u.z * 0.09)))
        q = math.floor(tilt / layer)
        f = tilt / layer - q
        shift = (q + step(0.2, 0.75, f)) * layer - tilt
        u.y += shift * 0.42
        u += d * noise.noise(Vector((u.x * 0.18, u.y * 0.05, u.z * 0.18)) + Vector((9, 0, 4))) * 1.5
        v.co = flip @ u
    k = Kit('vazio')
    for (c, r) in (((0, 0.4, -36.5), (12.6, 7.0, 12.4)), ((-6, 0.4, -41), (7.5, 6.4, 7)), ((5.5, 0.2, -31.5), (7, 5.6, 6.5)), ((3, 3.6, -39), (6, 5.4, 6))): k.blob(c, r, 'BasaltDark', 3, 0)
    k.path([(0.2, 0.9, -27), (0.3, 1.2, -20), (0.4, 1.5, -12), (0.5, 1.8, -4)], [3.2, 2.7, 2.8, 4.2], 14, 'BasaltDark')
    k.path([(8, -0.8, -38), (14, -0.2, -40.5), (19, 0.9, -41), (27, 1.8, -42.5)], [2.6, 1.9, 1.8, 3.2], 12, 'BasaltDark')
    hollow = k.bake()
    m = hollow.modifiers.new('r', 'REMESH')
    m.mode, m.voxel_size = 'VOXEL', 0.7
    apply(hollow)
    for v in hollow.data.vertices:
        u = Vector((-v.co.x, v.co.z, -v.co.y))
        n = noise.noise(u * 0.22 + Vector((13, 2, 9))) * 1.1 + noise.noise(u * 0.6 + Vector((1, 5, 0))) * 0.45
        weight = step(-13, -22, u.z)
        d = (u - Vector((0, 0, -36))).normalized()
        v.co = flip @ (u + d * n * (0.35 + 0.65 * weight))
    for o in (outer, hollow):
        d = o.modifiers.new('d', 'DECIMATE')
        d.ratio = 0.34 if o is outer else 0.4
        apply(o)
    b = outer.modifiers.new('b', 'BOOLEAN')
    b.operation, b.object, b.solver = 'DIFFERENCE', hollow, 'EXACT'
    try: b.material_mode = 'TRANSFER'
    except AttributeError: pass
    apply(outer)
    bpy.data.objects.remove(hollow, do_unlink=True)
    bm = bmesh.new()
    bm.from_mesh(outer.data)
    names = [s.name for s in outer.data.materials]
    dead = []
    for f in bm.faces:
        us = [Vector((-v.co.x, v.co.z, -v.co.y)) for v in f.verts]
        if all(u.y < ground(u.x, u.z) - 0.7 for u in us): dead.append(f)
    bmesh.ops.delete(bm, geom=dead, context='FACES')
    order = ['Basalt', 'BasaltDark', 'BasaltLight', 'MossRock', 'DryBush', 'Cinder', 'ToxicDark', 'Scree', 'DeadWood']
    for f in bm.faces:
        inside = names[min(f.material_index, len(names) - 1)] == 'BasaltDark'
        c = f.calc_center_median()
        u = Vector((-c.x, c.z, -c.y))
        up = f.normal.z
        n = noise.noise(u * 0.21) + noise.noise(u * 0.9) * 0.5
        if inside:
            glow_near = 1 - step(3, 11, (u - Vector((0, -2, -41))).length)
            wide = noise.noise(u * 0.12 + Vector((2, 6, 1)))
            name = 'ToxicDark' if n * 0.5 + glow_near > 0.86 else 'Cinder' if wide > 0.3 else 'Basalt' if wide > -0.05 else 'BasaltDark'
        else:
            wide = noise.noise(u * 0.085 + Vector((4, 1, 8)))
            if up > 0.62 + wide * 0.25: name = 'MossRock' if wide > -0.12 else 'DeadWood'
            elif up < 0.02: name = 'BasaltDark'
            else: name = 'BasaltLight' if wide + n * 0.22 > 0.16 else 'Basalt'
        f.material_index = order.index(name)
        f.smooth = False
    mesh = bpy.data.meshes.new('malha;morro')
    bm.to_mesh(mesh)
    bm.free()
    for name in order: mesh.materials.append(swatch(name))
    obj = bpy.data.objects.new('malha;morro', mesh)
    bpy.context.scene.collection.objects.link(obj)
    bpy.data.objects.remove(outer, do_unlink=True)
    shell(obj, 'morro')
    print('MORRO', len(mesh.polygons))


def tendril(k, g, points, r=0.16, seed=1, color='RotFleshDark'):
    rng = random.Random(seed)
    pts = []
    for i in range(len(points) - 1):
        a, b = Vector(points[i]), Vector(points[i + 1])
        for s in range(5): pts.append(a.lerp(b, s / 5) + Vector((rng.uniform(-0.16, 0.16), rng.uniform(-0.03, 0.08), rng.uniform(-0.16, 0.16))))
    pts.append(Vector(points[-1]))
    n = len(pts)
    k.path(pts, [r * (1 - 0.82 * i / (n - 1)) * (1 + 0.16 * math.sin(i * 1.9 + seed)) for i in range(n)], 6, color)
    for i in range(1, n - 1, 3):
        g.blob(tuple(pts[i] + Vector((0, r * (1 - 0.8 * i / n) * 0.85, 0))), r * 0.42 * (1 - 0.6 * i / n), 'ToxicGlow', 0, 0.05, i)


def cave():
    k = Kit('malha;gruta')
    g = Kit('brilho;gruta')
    floor = -2.62
    with k.frame(-0.6, floor + 0.95, -42.4, 18, -9, 0):
        rows = []
        ring = lambda z, r: [(math.cos(math.tau * s / 20) * r, math.sin(math.tau * s / 20) * r, z) for s in range(20)]
        prof = [(-2.9, 0.5), (-2.8, 1.15), (-2.4, 1.36), (2.1, 1.36), (2.35, 1.46), (2.7, 1.46), (2.75, 1.2)]
        k.rings([ring(z, r) for z, r in prof], lambda i, s: 'LeadGray' if i < 4 else 'Hazard', (True, False), True)
        k.rings([ring(2.75, 1.2), ring(0.2, 1.12)], 'MetalDark', (False, True), True, True)
        for s in range(10):
            a = math.tau * s / 10
            k.box((math.cos(a) * 1.44, math.sin(a) * 1.44, -0.2), (0.2, 0.09, 4.0), 'LeadGray', (0, 0, math.degrees(a)), 0.03)
        for z in (-1.7, 1.2): k.rings([ring(z - 0.14, 1.4), ring(z - 0.14, 1.5), ring(z + 0.14, 1.5), ring(z + 0.14, 1.4)], 'Hazard', (False, False), True)
        g.push(k.m)
        g.rings([ring(0.22, 1.1), ring(0.23, 0.02)], 'ToxicLight', (False, False))
        for i in range(7):
            a = math.tau * i / 6
            r = 0.62 if i < 6 else 0
            g.tube((math.cos(a) * r, math.sin(a) * r, 0.2), (math.cos(a) * r, math.sin(a) * r, 2.3 + 0.5 * math.sin(i * 2.3)), 0.13, None, 7, 'ToxicGlow')
        g.stack.pop()
        with k.frame(1.9, -0.75, 4.1, 34, 68, 10):
            k.rings([ring(-0.18, 1.0), ring(-0.18, 1.46), ring(0.18, 1.46), ring(0.18, 0.9)], 'Hazard', (True, True), True)
            for s in range(8):
                a = math.tau * s / 8
                k.tube((math.cos(a) * 1.25, math.sin(a) * 1.25, 0.18), (math.cos(a) * 1.25, math.sin(a) * 1.25, 0.3), 0.08, None, 6, 'MetalDark')
            with k.frame(0, 0, 0.19): trefoil(k, 0.8, 'Black')
        k.solid(k.m, [(math.cos(math.tau * s / 10) * 1.45, math.sin(math.tau * s / 10) * 1.45, z) for s in range(10) for z in (-2.9, 2.7)])
    light = spot('luz', -0.2, floor + 2.0, -39.0, 25, (17, 5.0, 1.2), 'ToxicGlow')
    spot('luz', -6.5, floor + 2.4, -33.5, 35, (9, 2.0, 0.8), 'ToxicLight')
    spot('nucleo', -0.6, floor + 1.2, -41.6)
    for i, (x, z, r) in enumerate(((0.9, -38.2, 2.1), (-4.6, -36.8, 1.3), (4.9, -41.6, 1.5), (-7.6, -40.2, 1.1), (6.2, -34.2, 0.9))): puddle(k, g, x, z, r, 20 + i, 0.06, y=None)
    rng = random.Random(8)
    for i in range(15):
        a = rng.random() * math.tau
        d = rng.uniform(9.2, 11.6)
        x, z = math.cos(a) * d, -36.5 + math.sin(a) * d
        if z > -28 and abs(x) < 4 or x > 6 and -43 < z < -36: continue
        with k.frame(x, ground(x, z) - 0.15, z, rng.random() * 360, 0, 0):
            for q in range(rng.randint(3, 5)):
                lean = Vector((rng.uniform(-0.6, 0.6), 1, rng.uniform(-0.6, 0.6))).normalized()
                L, r = rng.uniform(0.5, 1.7), rng.uniform(0.1, 0.24)
                p = Vector((rng.uniform(-0.4, 0.4), 0, rng.uniform(-0.4, 0.4)))
                g.push(k.m)
                g.tube(p, p + lean * L * 0.72, r, r * 0.8, 6, 'ToxicLight', smooth=False)
                g.tube(p + lean * L * 0.72, p + lean * L, r * 0.8, 0.01, 6, 'ToxicGlow', smooth=False)
                g.stack.pop()
    for i in range(26):
        a, d = rng.random() * math.tau, 9.8 * math.sqrt(rng.random())
        x, z = math.cos(a) * d, -36.5 + math.sin(a) * d
        top = 0.4 + 6.4 * math.sqrt(max(0, 1 - (d / 12.6) ** 2))
        L = rng.uniform(0.7, 2.2)
        k.tube((x, top + 0.9, z), (x, top + 0.4 - L, z), 0.3 * L / 1.6 + 0.12, 0.015, 6, rng.choice(('BasaltDark', 'Basalt', 'Cinder')), smooth=False)
    for i, end in enumerate(((2.6, -30.5), (6.8, -37.5), (-6.2, -31.8), (-8.8, -38.5), (-3.8, -46.5), (5.8, -45.4))):
        mid = ((end[0] - 0.6) * 0.5 + (0.8 if i % 2 else -0.8), (end[1] - 42) * 0.5)
        a, b, c = (-0.4, floor + 0.5, -41.0), (mid[0], ground(*mid) + 0.1, mid[1]), (end[0], ground(*end) + 0.08, end[1])
        tendril(k, g, [a, b, c], 0.26, i + 3)
    skeleton(k, 3.4, -33.6, 40, 'deitado', 'HazmatSuit', seed=2)
    skeleton(k, -8.9, -35.4, 70, 'sentado', 'HazmatSuit', seed=5)
    skeleton(k, 5.6, -39.8, 200, 'deitado', None, seed=9)
    skull(k, -3.2, ground(-3.2, -33.2) + 0.02, -33.2, 30)
    skull(k, 2.2, ground(2.2, -44.5) + 0.02, -44.5, 210)
    for i in range(3): barrel(k, -6.0 + i * 0.7, -45.4 + (i % 2) * 0.55, i * 50, 'Hazard', i == 2)
    crate(k, 4.0, -46.4, 25, (1.4, 1.0, 1.0), 'ClothOlive')
    crate(k, 7.6, -34.2, 60, (1.1, 0.8, 0.8), 'HazmatSuit', stripe='Black')
    rubble(k, -9.2, -31, 2.2, 12, ('Basalt', 'BasaltDark', 'BasaltLight'), 12, big=0.8)
    rubble(k, 8.8, -30.6, 2.0, 10, ('Basalt', 'BasaltDark'), 13, big=0.8)
    for i, (x, z, r) in enumerate(((-3.9, -12.6, 1.6), (4.6, -12.3, 1.7), (-3.3, -14.2, 1.5), (4.0, -14.0, 1.4), (-5.6, -14.2, 1.9), (6.4, -13.6, 1.8), (3.7, -10.6, 0.8), (-3.6, -10.6, 0.7), (22.6, -45.4, 1.3), (24.0, -40.0, 1.1), (21.4, -39.0, 0.8))): k.rock(x, ground(x, z) + r * 0.25, z, r, ('Basalt', 'BasaltLight', 'BasaltDark')[i % 3], 30 + i)
    for i, (x, y, z, r) in enumerate(((-2.5, 3.6, -13.8, 1.0), (3.0, 3.6, -13.7, 1.1), (0.2, 4.5, -14.0, 1.2), (-3.2, 2.3, -13.4, 0.9), (3.6, 2.2, -13.4, 1.0))): k.rock(x, y, z, r, ('BasaltDark', 'Basalt')[i % 2], 50 + i)
    k.bake(38)
    g.bake()
    spot('covil', 2.4, floor, -36.0)
    spot('caixa', 2.9, ground(2.9, -45.6) + 0.02, -45.6, 200, tag='nucleo')
    spot('caixa', -5.2, ground(-5.2, -36.8) + 0.02, -36.8, 78, tag='maleta')
    spot('feixe', -0.6, 7.0, -41.0, 0, (2.6, 40, 0), 'ToxicGlow')
    spot('sombra', 0, 0.4, -36.5, 0, (24, 13, 24))
    spot('sombra', 0.3, 1.2, -17.5, 0, (5, 6, 15))
    spot('sombra', 17, 0.6, -41, 8, (12, 6, 5))
    spot('sala', 0, floor, -36.5, 0, (13, 7, 13))


def camp():
    k = Kit('malha;acampamento')
    cx, cz = -27, -9
    for i, (a, yaw) in enumerate(((0, 180), (75, 255), (150, 330), (290, 110))):
        x, z = cx + math.sin(math.radians(a)) * 2.7, cz + math.cos(math.radians(a)) * 2.7
        with k.stand(x, z, yaw, 0.0, r=0.6): seat_row(k, 2 if i % 2 else 3)
        k.solid(k.m @ at(x, ground(x, z), z, yaw), [(sx * 0.8, h, sz * 0.3) for sx in (-1, 1) for h in (0, 0.9) for sz in (-1, 1)])
    for i in range(9):
        a = math.tau * i / 9
        k.rock(cx + math.cos(a) * 0.72, ground(cx, cz) + 0.08, cz + math.sin(a) * 0.72, 0.2, 'BasaltLight', i, False)
    for i in range(5):
        a = math.tau * i / 5
        k.tube((cx + math.cos(a) * 0.55, ground(cx, cz) + 0.06, cz + math.sin(a) * 0.55), (cx - math.cos(a) * 0.1, ground(cx, cz) + 0.42, cz), 0.06, 0.05, 6, 'Soot')
    skeleton(k, cx + 0.2, cz - 2.55, 0, 'sentado', 'LifeVest', seed=3)
    skeleton(k, cx - 2.3, cz + 1.4, 120, 'deitado', 'ClothBlue', seed=4)
    for x, z, yaw, w, d, h in ((cx - 6.4, cz + 1.8, 70, 3.0, 3.6, 1.7), (cx - 3.0, cz - 6.6, 10, 2.8, 3.4, 1.6)):
        with k.stand(x, z, yaw, 0.05, r=1.0):
            for s in (-1, 1):
                for q in range(3):
                    z0, z1 = -d / 2 + q * d / 3, -d / 2 + (q + 1) * d / 3
                    k.face([(0, h, z0), (0, h, z1), (s * w / 2, 0, z1), (s * w / 2, 0, z0)], 'LifeVest' if q % 2 == 0 else 'ClothOrange', False, True)
            for zz in (-d / 2, d / 2):
                for s in (-1, 1): k.tube((s * w / 2, 0, zz), (0, h + 0.1, zz), 0.04, None, 5, 'WoodDark')
            k.box((0, 0.06, 0), (1.5, 0.08, 2.2), 'ClothNavy', bevel=0.02)
            k.box((0, 0.14, -0.8), (0.7, 0.12, 0.35), 'ClothWhite', bevel=0.04)
            for s in (-1, 1): k.solid(k.m, [(s * w / 2 * q, hh, zz) for q, hh in ((1, 0), (0.45, h * 0.6)) for zz in (-d / 2, d / 2)] + [(s * w / 2 * 0.9, 0, zz) for zz in (-d / 2, d / 2)])
    colors = ('ClothRed', 'ClothNavy', 'Leather', 'AirlinerTeal', 'ClothGreen', 'ClothGray', 'ClothPink')
    rng = random.Random(3)
    for i in range(9): suitcase(k, cx - 5.6 + i * 0.86, cz + 5.0 + 0.5 * math.sin(i), rng.uniform(-14, 14), colors[i % 7], i % 3 != 0)
    for i in range(5): suitcase(k, cx - 5.2 + i * 1.0, cz + 5.05, rng.uniform(-10, 10), colors[(i + 3) % 7], True, False, ground(cx, cz + 5) + 0.26)
    suitcase(k, cx + 4.4, cz - 1.8, 40, 'ClothBrown', open_=True)
    k.solid(Matrix(), [(cx + sx, ground(cx, cz + 5) + h, cz + 5.2 + sz) for sx in (-6, 2.2) for h in (0, 0.7) for sz in (-0.5, 0.5)])
    with k.stand(cx + 5.2, cz + 3.0, 200, 0.2):
        k.tube((0, 0, 0), (0, 3.0, 0), 0.05, None, 6, 'WoodDark')
        k.face([(0.03, 2.9, 0), (1.5, 2.7, 0.1), (1.4, 1.9, 0.16), (0.03, 2.1, 0)], 'ClothWhite', False, True)
        k.box((0.74, 2.42, 0.075), (0.62, 0.17, 0.07), 'ClothRed', (-5, 0, -4))
        k.box((0.74, 2.42, 0.075), (0.17, 0.58, 0.074), 'ClothRed', (-5, 0, -4))
    spot('sala', cx, ground(cx, cz), cz, 0, (9, 4, 9))
    spot('caixa', cx - 4.4, ground(cx - 4.4, cz - 2.4) + 0.02, cz - 2.4, 62, tag='maleta')
    k.bake(35)
    k = Kit('malha;socorro')
    strokes = {'S': [((0.8, 1), (0, 1)), ((0, 1), (0, 0.5)), ((0, 0.5), (0.8, 0.5)), ((0.8, 0.5), (0.8, 0)), ((0.8, 0), (0, 0))], 'O': [((0, 0), (0, 1)), ((0, 1), (0.8, 1)), ((0.8, 1), (0.8, 0)), ((0.8, 0), (0, 0))]}
    for n, c in enumerate('SOS'):
        for a, b in strokes[c]:
            L = math.hypot(b[0] - a[0], b[1] - a[1]) * 4.6
            for q in range(int(L / 0.62) + 1):
                t = q / max(1, int(L / 0.62))
                u, v = (a[0] + (b[0] - a[0]) * t + n * 1.15) * 4.6, (a[1] + (b[1] - a[1]) * t) * 4.6
                x, z = -38.5 + u, 31.5 + v
                k.rock(x + rng.uniform(-0.08, 0.08), ground(x, z) + 0.12, z + rng.uniform(-0.08, 0.08), rng.uniform(0.24, 0.34), rng.choice(('White', 'PaleRock', 'RockLight')), rng.randrange(999), False)
    k.bake()


def outskirts():
    k = Kit('malha;posto')
    g = Kit('brilho;posto')
    tent(k, -9.5, 48.5, 118, 4.4, 5.6, 2.6)
    table(k, -10.4, low_ground(-10.4, 48.9, 1) + 0.02, 48.9, 118, 1.6, 0.7, loot=0.3)
    shelf(k, -11.8, low_ground(-11.8, 47.6, 0.6), 47.6, 28, 1.5, 1.7, seed=4)
    spot('sala', -9.5, ground(-9.5, 48.5), 48.5, 118, (3.6, 4, 4.6))
    spot('caixa', -10.9, ground(-10.9, 47.0) + 0.02, 47.0, 28, tag='maleta')
    for x, z, yaw in ((-4.6, 55.4, 8), (4.8, 55.8, -6), (7.6, 54.8, -18), (-7.4, 54.4, 20), (3.1, 50.6, 62)): jersey(k, x, z, yaw)
    sandbags(k, (6.4, 51.4), (9.6, 49.4), 4)
    mast(k, g, 8.4, 47.0, 200, 6.2, 0)
    mast(k, g, -15.5, 44.0, 140, 6.0, 13, False)
    generator(k, 10.8, 47.6, 24)
    cable(k, [(10.4, ground(10, 47.6) + 0.4, 47.3), (9.4, ground(9.4, 47) + 0.06, 46.6), (8.4, ground(8.4, 47) + 0.3, 47)], 0.03)
    spot('luz', 8.0, ground(8.4, 47) + 6.0, 47.6, 72, (15, 2.6, 2.0), 'Flash')
    with k.stand(16.0, 48.0, 205, 0.1, 0, 7, r=1.4): truck(k)
    for i, (a, kind) in enumerate(((-14, 'placa'), (12, 'placa'), (38, 'trefoil'), (66, 'trefoil'), (98, 'trefoil'), (131, 'trefoil'), (160, 'trefoil'), (201, 'trefoil'), (232, 'trefoil'), (262, 'trefoil'), (296, 'trefoil'), (325, 'trefoil'))):
        x, z = math.sin(math.radians(a)) * 60, math.cos(math.radians(a)) * 60
        sign(k, x, z, a, kind, (-1) ** i * (3 + i % 4 * 2))
    ring = lambda a, r=57: (math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r)
    for a0, a1, b in ((14, 34, 0.15), (34, 52, 0.3), (74, 92, 0.25), (92, 108, 0.5), (122, 140, 0.2), (212, 232, 0.35), (246, 264, 0.2), (282, 300, 0.45), (316, 346, 0.12)):
        fence(k, ring(a0), ring(a1), b, int(a0))
    k.bake(35)
    g.bake()
    k = Kit('malha;tumulos')
    for i, (x, z) in enumerate(((22, 35), (24, 36.4), (26, 37.2), (28.2, 37.4), (23.4, 32.6), (25.6, 33.4), (27.9, 34.0))): cross(k, x, z, 200 + i * 4, (-1) ** i * (3 + i), 'WoodDark' if i % 2 else 'MetalPlateDark', helmet='LifeVest' if i == 3 else None)
    with k.stand(30.4, 34.4, 236, 0.1):
        k.box((0, 0.42, 0), (0.16, 0.84, 0.12), 'WoodDark', (0, 0, 2))
        k.box((0, 0.78, 0.07), (1.1, 0.5, 0.05), 'PlankLight', (0, 0, -3), 0.01)
        for q in range(4): k.box((-0.05 + 0.04 * (q % 2), 0.92 - q * 0.09, 0.1), (0.72 - 0.12 * (q % 3), 0.03, 0.008), 'Soot', (0, 0, -3))
    skeleton(k, 29.6, 31.4, 300, 'sentado', 'ClothNavy', seed=7)
    k.bake(35)


def truck(k, cab='Airliner', box='HazmatSuit', burnt=False):
    k.box((0, 0.62, 0.0), (1.9, 0.24, 6.0), 'MetalDark', bevel=0.03)
    k.box((0, 1.5, 2.1), (2.1, 1.7, 1.7), cab, bevel=0.16)
    k.box((0, 1.86, 2.96), (1.8, 0.72, 0.06), 'CharLens', (0, -6, 0), 0.05)
    for s in (-1, 1): k.box((s * 1.06, 1.86, 2.2), (0.03, 0.6, 0.9), 'CharLens', bevel=0.01)
    k.box((0, 0.9, 3.0), (2.1, 0.34, 0.2), 'MetalPlateDark', bevel=0.05)
    for s in (-0.75, 0.75): k.box((s, 1.12, 2.98), (0.34, 0.2, 0.06), 'EyeWhite', bevel=0.03)
    k.box((0, 1.9, -1.0), (2.2, 2.3, 3.9), box, bevel=0.07)
    for s in (-1, 1):
        k.box((s * 1.105, 1.6, -1.0), (0.012, 0.32, 3.7), 'Black')
        with k.frame(s * 1.113, 2.4, -1.0, 90 * s): trefoil(k, 0.44, 'Black')
    k.box((0.56, 1.9, -2.98), (1.04, 2.1, 0.07), box, (-24, 0, 0), 0.02)
    k.box((-1.5, 1.9, -3.35), (1.04, 2.1, 0.07), box, (68, 0, 0), 0.02)
    k.box((0, 1.9, -2.94), (1.9, 2.0, 0.04), 'Black')
    for s in (-1, 1):
        for z in (2.0, -1.2, -2.2):
            with k.frame(s * 0.98, 0.42, z, 90): wheel(k, 0.45, 0.3)
    k.solid(k.m, [(sx * 1.1, y, z) for sx in (-1, 1) for y in (0.1, 2.9) for z in (-3.0, 3.0)])


def woods():
    k = Kit('malha;mata')
    rng = random.Random(77)
    placed = [(-9.5, 48.5, 6), (16, 48, 5), (-27, -9, 11), (-25, 13, 11), (24.6, -2, 5), (33, 22, 7), (9.6, 31.5, 9), (0, 5, 8), (0, -36, 25), (-31, 33, 10), (25, 35, 8), (0, 50, 9), (0, 40, 7), (0, 24, 7), (13, 40, 5)]
    n = 0
    for _ in range(900):
        if n >= 27: break
        a, d = rng.random() * math.tau, rng.uniform(16, 56)
        x, z = math.sin(a) * d, math.cos(a) * d
        if any(math.hypot(x - q[0], z - q[1]) < q[2] for q in placed): continue
        placed.append((x, z, 5.2))
        beside = abs(x) < 17 and z > 2
        away = math.degrees(math.atan2(x, 0.4))
        dead_tree(k, x, z, rng.uniform(5, 8.5), rng.uniform(4, 13) if not beside else rng.uniform(10, 22), away if beside else rng.random() * 360, 'AshBark' if rng.random() < 0.7 else 'BarkGray', n + 3, 6, True, beside and rng.random() < 0.75)
        n += 1
        spot('tronco', x, ground(x, z), z, 0, (0.55, 0, 0))
    for i, (x, z, yaw) in enumerate(((-11, 20, 70), (13, 26, 110), (-10, 36, 95))):
        q = low_ground(x, z, 1) + 0.25
        d = Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw)))) * 3.2
        k.tube((x - d.x, q, z - d.z), (x + d.x, q + 0.1, z + d.z), 0.27, 0.15, 8, 'AshBark', smooth=False, solid=True)
    for i in range(34):
        a, d = rng.random() * math.tau, rng.uniform(12, 58)
        x, z = math.sin(a) * d, math.cos(a) * d
        if math.hypot(x, z + 36) < 24 or abs(x) < 4.5 and z > -8: continue
        if rng.random() < 0.55: k.rock(x, ground(x, z) + 0.05, z, rng.uniform(0.25, 0.8), rng.choice(('BasaltLight', 'MossRock', 'Basalt', 'Scree')), i, rng.random() < 0.5)
        else:
            for q in range(6):
                b = math.tau * q / 6 + i
                base = ground(x, z)
                k.face([(x + math.cos(b) * 0.05 - 0.04, base, z + math.sin(b) * 0.05), (x + math.cos(b) * 0.05 + 0.04, base, z + math.sin(b) * 0.05), (x + math.cos(b) * 0.4, base + 0.45 + 0.2 * math.sin(q * 3), z + math.sin(b) * 0.4)], rng.choice(('DryBush', 'HayDark', 'DeadWood')), False, True)
    colors = ('ClothRed', 'ClothNavy', 'Leather', 'AirlinerTeal', 'ClothGreen', 'ClothGray', 'ClothPink', 'LifeVest')
    for i in range(24):
        z = rng.uniform(-6, 46)
        x = 2.4 * math.sin(z * 0.06) + rng.choice((-1, 1)) * rng.uniform(3.4, 13)
        if rng.random() < 0.72: suitcase(k, x, z, rng.random() * 360, colors[i % 8], rng.random() < 0.7, rng.random() < 0.28)
        else:
            with k.stand(x, z, rng.random() * 360, -0.18, 90 * rng.choice((0, 1)) + rng.uniform(-12, 12), rng.uniform(-20, 20), r=0.5): seat_row(k, rng.choice((1, 2, 3)))
    for i, (x, z, yaw, c) in enumerate(((3.6, 14, 40, 'LifeVest'), (-4.6, 20, 220, 'ClothBlue'), (5.4, 27, 100, None), (-3.2, 33, 10, 'LifeVest'), (12.6, 20, 160, 'ClothWhite'), (-15.6, 3.4, 60, 'LifeVest'), (17.6, -8.4, 280, 'ClothRed'))): skeleton(k, x, z, yaw, 'deitado', c, seed=20 + i)
    for i, (x, z) in enumerate(((13.6, -12), (14.4, -12.6), (20, 8), (-16, -18), (-15.2, -18.7), (-15.9, -19.4), (30, -14), (9.5, 12.5), (-34, 6), (-7, 13.5))): barrel(k, x, z, i * 47, ('Hazard', 'Rust', 'HullRed')[i % 3], i % 3 == 1)
    k.bake(35)
    k = Kit('malha;lodo')
    g = Kit('brilho;lodo')
    for i, (x, z, r) in enumerate(((14.6, -14.4, 1.7), (-16.8, -20.4, 1.5), (21.2, 9.6, 1.1), (2.4, -4.6, 1.3), (-8.6, -13.6, 1.6), (29, -16, 1.3), (27, -36, 1.6))): puddle(k, g, x, z, r, 60 + i)
    spot('luz', 14.6, ground(14.6, -14.4) + 1.0, -14.4, 15, (7, 1.4, 0.7), 'ToxicLight')
    spot('luz', -13.4, ground(-13, -17) + 1.2, -17, 15, (8, 1.4, 0.6), 'ToxicLight')
    k.bake()
    g.bake()
    for x, z in ((8, 18), (-9, 28), (-20, 2), (18, -16), (30, 10), (-34, -20), (14, 38), (-28, 26), (-12, -14), (34, -20)): spot('toca', x, ground(x, z), z)


def marks():
    spot('marca', 0, 0, -36, 0, (40, 1, 40), 'Basalt')
    spot('marca', -0.4, 0, 5, 4, (3.8, 0, 12), 'Airliner')
    spot('marca', 9.6, 0, 33.5, 28, (3.6, 0, 11), 'Airliner')
    spot('marca', -24, 0, 11, 110, (3.4, 0, 12), 'MetalPlate')
    spot('marca', -9.5, 0, 48.5, 118, (4.4, 0, 5.6), 'LabWhite')
    spot('vista', 13, 5.5, 60)
    spot('fogo', -22.2, ground(-22, 18), 18.6)


if __name__ == '__main__':
    reset()
    options = args()
    plane(None)
    mound()
    cave()
    camp()
    outskirts()
    woods()
    marks()
    solids_to_objects()
    if 'exporta' in options: export('DEADZONE/ilha')
    if 'foto' in options:
        show_ground(tint)
        studio()
        photo('ilha_aereo', (52, 46, 66), (0, 0, -4), 28)
        photo('ilha_entrada', (3, 4.6, 66), (0, 2.6, 0), 24)
        photo('ilha_queda', (17, 6.2, 22), (-2, 0.6, -6), 24)
        photo('ilha_acamp', (-14, 5, 4), (-28, 0.5, -11), 26)
    if 'gruta' in options:
        show_ground(tint)
        studio(strength=0.5, sun=0.0)
        for (x, y, z, e) in ((0, 0.6, -38, 900), (-6, 0.5, -33, 260), (6, 1.5, -40, 200)):
            data = bpy.data.lights.new('p', 'POINT')
            data.energy, data.color = e, (0.6, 1, 0.3)
            o = bpy.data.objects.new('p', data)
            o.location = flip @ Vector((x, y, z))
            bpy.context.scene.collection.objects.link(o)
        photo('ilha_gruta', (2.6, 0.7, -26.5), (-0.6, -1.0, -42), 18)
        photo('ilha_gruta2', (9.5, 0.4, -39), (-3, -1.2, -40), 18)
        photo('ilha_tunel', (0.4, 1.4, -4.5), (0.3, 0.6, -20), 20)
    if 'dentro' in options:
        show_ground(tint)
        studio(strength=1.0, sun=2.0)
        photo('ilha_cabine', (-0.4, 1.1, 0.4), (-0.4, 0.7, 10), 18)
        photo('ilha_cauda', (2, 3.4, 20), (10, 3.4, 33), 24)
        photo('ilha_asa', (36, 3.6, 10), (24, 3.4, -3), 24)
