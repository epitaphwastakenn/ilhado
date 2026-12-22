from CHEFOES_escultor import *

b = Boss('arvore_ancia')
rng = random.Random(21)
bark, dark, light, moss = 'TreantBark', 'BarkDark', 'BarkLight', 'TreantMoss'

tronco = b.part('Tronco', None, (0, 0, 0))
olhos = b.part('Olhos', 'Tronco', (0, 12.9, 2.75))
copa = b.part('Copa', 'Tronco', (0, 14.6, 0))
folhas = b.part('Folhas', 'Copa', (0, 14.6, 0))
bracos = {-1: b.part('BracoE', 'Tronco', (-3.1, 14.0, 0.2)), 1: b.part('BracoD', 'Tronco', (3.1, 14.0, 0.2))}
antes = {-1: b.part('AntebracoE', 'BracoE', (-4.7, 9.4, 0.7)), 1: b.part('AntebracoD', 'BracoD', (4.7, 9.4, 0.7))}
pernas = {-1: b.part('PernaE', None, (-1.7, 6.4, 0)), 1: b.part('PernaD', None, (1.7, 6.4, 0))}
pes = {-1: b.part('PeE', 'PernaE', (-2.0, 1.2, 0.1)), 1: b.part('PeD', 'PernaD', (2.0, 1.2, 0.1))}


def groove(p, axis=(0, 0), n=4.5, twist=0.32, seed=0.0):
    theta = np.arctan2(p[..., 0] - axis[0], p[..., 2] - axis[1])
    return np.abs(np.sin(theta * n + p[..., 1] * twist + 1.1 * noise3(p, 0.55, seed)))


def barked(amount, axis=(0, 0), n=4.5, twist=0.32, seed=0.0, calm=None):
    def f(p, d):
        g = amount * (1 - groove(p, axis, n, twist, seed)) ** 2.2
        if calm is not None: g = g * np.clip(calm(p), 0, 1)
        return d + g
    return f


s = Sdf(0.18)
s.tube([(0, 6.0, 0), (0.15, 8.2, -0.05), (-0.1, 10.6, 0.05), (0, 13.2, 0), (0, 15.4, -0.1)], [2.75, 2.45, 2.4, 2.6, 2.3], count=13)
s.ball((0, 6.7, 0), (3.1, 1.75, 2.75), k=0.8)
s.ball((2.5, 14.3, 0), (1.55, 1.35, 1.6), k=0.8, sym=True)
s.warp(barked(0.78, calm=lambda p: 1.15 - np.exp(-(((p[..., 0]) / 1.9) ** 2 + ((p[..., 1] - 12.2) / 2.2) ** 2)) * (p[..., 2] > 0.6)))
s.cap((0.15, 13.35, 2.75), (2.1, 14.05, 1.85), 0.5, 0.42, k=0.3, sym=True)
s.tube([(0, 13.3, 2.5), (0.02, 12.5, 3.1), (-0.04, 11.75, 3.75), (0.05, 11.62, 3.9)], [0.4, 0.42, 0.52, 0.4], k=0.25)
s.ball((1.35, 11.75, 2.35), (0.72, 0.55, 0.55), k=0.35, sym=True)
s.ball((1.05, 12.85, 2.95), (0.78, 0.5, 0.7), op='-', k=0.14, sym=True)
s.ball((0, 10.62, 2.75), (1.55, 0.66, 1.05), op='-', k=0.12)
s.ball((0.05, 7.0, 2.75), (0.88, 0.98, 0.95), op='-', k=0.16)
s.cap((-0.95, 9.6, 2.35), (0.95, 9.6, 2.35), 0.36, k=0.3)
trunk = Geo().sculpt(s, 4300, bark, [
    (lambda p: groove(p) - 0.3 + np.exp(-(((p[:, 0]) / 1.8) ** 2 + ((p[:, 1] - 12.0) / 1.9) ** 2)) * (p[:, 2] > 0.6), 'RootDark'),
    (lambda p: np.where(p[:, 2] > 1.2, np.sqrt(((np.abs(p[:, 0]) - 1.05) / 0.82) ** 2 + ((p[:, 1] - 12.85) / 0.54) ** 2) - 1, 3.0), 'RootDark'),
    (lambda p: np.where(p[:, 2] > 1.0, np.sqrt((p[:, 0] / 1.6) ** 2 + ((p[:, 1] - 10.62) / 0.7) ** 2) - 1, 3.0), 'Black'),
    (lambda p: np.where(p[:, 2] > 1.0, np.sqrt(((p[:, 0] - 0.05) / 0.96) ** 2 + ((p[:, 1] - 7.0) / 1.06) ** 2) - 1, 3.0), 'RootDark')], 55)
tronco.put(trunk)

for i, x in enumerate((-1.25, -0.85, -0.42, 0.02, 0.46, 0.9, 1.28)):
    y = 10.62 + 0.62 * math.sqrt(1 - (x / 1.6) ** 2)
    tronco.fang((x, y + 0.08, 2.5), (x * 0.05, -1, 0.05), 0.2, 0.42 + 0.3 * (i % 2), 'WoodLight', (0, 0, 0), 5, 'Hay')
for i, x in enumerate((-1.05, -0.5, 0.15, 0.7, 1.1)):
    y = 10.62 - 0.6 * math.sqrt(1 - (x / 1.6) ** 2)
    tronco.fang((x, y - 0.06, 2.48), (x * 0.05, 1, 0.05), 0.19, 0.36 + 0.24 * (i % 2), 'WoodLight', (0, 0, 0), 5, 'Hay')
for i in range(5):
    a = math.radians(-60 + i * 30)
    tronco.ring((0.05, 7.0, 2.5), (0, 0.05, 1), (0.94, 1.04), 0.17, dark, 20, 6) if i == 0 else None
core = Vector((0.05, 6.98, 2.02))
tronco.glow.ball(core, (0.62, 0.78, 0.5), 'Poison', (10, 0, 12), 1, 0)
tronco.glow.ball(core + Vector((0, 0, 0.32)), (0.3, 0.42, 0.3), 'Flash', (0, 0, 12), 1, 0)
for i in range(6):
    a = i * math.pi / 3 + 0.4
    rim = Vector((0.05 + math.cos(a) * 0.95, 7.0 + math.sin(a) * 1.05, 2.5))
    tronco.tube([rim, rim.lerp(core, 0.3) + Vector((0, 0, 0.3)), rim.lerp(core, 0.6) + Vector((0.1, 0, 0.42))], [0.17, 0.11, 0.0], dark, 5, 6, 60)

for side in (-1, 1):
    for i in range(5):
        p = Vector((side * (0.35 + i * 0.4), 13.45 + i * 0.13, 3.15 - i * 0.22))
        tronco.tuft(p, (side * 0.85, 0.12 - i * 0.05, 0.12), (0, 0.5, 1), 0.95 + i * 0.12, 0.62, moss, 'LeafLight', 0.3, 0.5)
    for i in range(4):
        p = Vector((side * (0.28 + i * 0.36), 11.42 - i * 0.02, 3.25 - i * 0.16))
        tronco.tuft(p, (side * (0.62 + i * 0.22), -1, 0.16), (side * 0.1, 0.1, 1), 1.3 - i * 0.05, 0.6, moss, 'MossGreen', 0.02, 0.45)
for r, (y, z, count, l) in enumerate(((9.95, 2.5, 9, 1.5), (9.75, 2.7, 7, 1.85), (9.6, 2.85, 5, 2.1))):
    for i in range(count):
        x = (i - (count - 1) / 2) * 0.42
        tronco.tuft((x, y - abs(x) * 0.12, z - abs(x) * 0.28), (x * 0.12, -1, 0.1), (x * 0.2, 0.1, 1), l * (1 - abs(x) * 0.17), 0.66, ('LeafDark', moss, 'MossGreen')[r], ('TreantMoss', 'MossGreen', 'LeafLight')[r], -0.02, 0.42)


def shelf(p, out, size, top='Clay', gill='MushroomCream'):
    p, out = vec(p), vec(out).normalized()
    side = Vector((0, 1, 0)).cross(out).normalized()
    ring = [p + side * math.cos(a) * size + out * math.sin(a) * size * 0.85 for a in np.linspace(0, math.pi, 8)]
    base = p + Vector((0, -size * 0.38, 0))
    tip = p + Vector((0, size * 0.22, 0)) + out * size * 0.3
    geo = Geo().mesh([*ring, base, tip], [(i, i + 1, 9) for i in range(7)] + [(i + 1, i, 8) for i in range(7)] + [(7, 0, 9), (0, 7, 8)], [top] * 7 + [gill] * 7 + [top, gill], 30)
    a, b2, c = geo.v[0], geo.v[1], geo.v[9]
    if (b2 - a).cross(c - a).y < 0: geo.f = [f[::-1] for f in geo.f]
    return geo


for i in range(8):
    a = -2.2 - i * 0.24
    y = 7.4 + i * 0.52
    way = Vector((math.sin(a), 0, math.cos(a)))
    tronco.put(shelf(s.cast((0, y, 0), way, 6) - way * 0.16, way, 0.95 - 0.05 * i, 'RoofTile' if i % 2 else 'Clay'))
for i in range(5):
    a = 1.75 + i * 0.28
    way = Vector((math.sin(a), 0, math.cos(a)))
    hit = s.cast((0, 9.3 + i * 0.55, 0), way, 6)
    stalk = hit + way * 0.35 + Vector((0, 0.35, 0))
    tronco.tube([hit - way * 0.1, hit + way * 0.25, stalk], [0.12, 0.1, 0.09], 'MushroomCream', 6)
    tronco.glow.lathe([(0.42, 0), (0.36, 0.18), (0.16, 0.34), (0.0, 0.38)], 'Xp', 8, 40, Matrix.Translation(stalk) @ place(s=0.8 + 0.25 * (i % 3)))


def mossy(target, sdf, spots, spacing=0.5):
    for center, radius in spots:
        patch = Geo()
        c = vec(center)
        for k in range(7):
            a = k * 2 * math.pi / 7
            off = Vector((math.cos(a), 0, math.sin(a))) * radius * (0.62 if k else 0)
            way = Vector((c.x * 0.6, 2.0, c.z * 0.6)).normalized()
            hit = sdf.cast(c + off * 0.8 - way * 1.2, way, 5)
            target.ball(hit, (radius * 0.52, radius * 0.24, radius * 0.52), moss if k % 2 else 'MossGreen', detail=1, crease=30)


mossy(tronco, s, [((2.9, 14.9, 0.2), 1.35), ((-2.9, 14.9, 0.1), 1.35)])
for side in (-1, 1):
    for i in range(7):
        a = i * 0.42 - 1.2
        p = Vector((side * (3.4 + 0.5 * math.cos(a)), 15.0, 0.1 + 1.3 * math.sin(a)))
        tronco.tuft(p, (side * 0.75, -0.9, 0.2 * math.sin(a)), (side, 0.8, 0), rng.uniform(1.1, 1.6), 0.8, moss, 'LeafLight', 0.25, 0.4)

for side in (-1, 1):
    olhos.ball((side * 1.05, 12.85, 2.42), (0.56, 0.32, 0.32), 'Poison', (0, 0, side * 14), 2)
    olhos.ball((side * 1.02, 12.84, 2.66), (0.2, 0.2, 0.14), 'Flash', detail=2)

ends = []


def bough(p, d, r, length, depth, bend):
    p, d = vec(p), vec(d).normalized()
    q = p + d * length * 0.5 + bend * 0.3 * length
    end = p + d * length + bend * 0.2 * length
    copa.tube([p, q, end], [r, r * 0.78, r * 0.5], lambda t, k: dark if k % 3 == 0 else bark, 7, 5, 30)
    if depth == 0:
        ends.append(end)
        copa.cone(end, d, r * 0.5, length * 0.35, dark, 5)
        return
    for k in range(2):
        out = Vector((rng.uniform(-1, 1), rng.uniform(-0.1, 0.5), rng.uniform(-1, 1))).normalized()
        bough(end, d + out * 0.75, r * 0.56, length * 0.68, depth - 1, out * 0.3)


for d in ((1.0, 0.95, 0.35), (-1.0, 1.05, 0.2), (0.35, 0.95, -1.0), (-0.45, 0.9, 0.95), (0.55, 1.35, 0.55), (-0.15, 1.6, -0.25)):
    bough(Vector((d[0] * 0.9, 14.7, d[2] * 0.9)), d, 0.72, 2.9, 1, Vector((d[0] * 0.2, 0.35, d[2] * 0.2)))

clumps = [((0, 18.9, 0.1), 3.3), ((4.3, 17.7, 1.4), 2.6), ((-4.4, 17.9, 0.8), 2.65), ((1.3, 17.9, -4.0), 2.6), ((-1.6, 17.6, 4.0), 2.45), ((3.2, 19.7, -1.6), 2.1), ((-2.9, 20.0, -1.6), 2.2), ((0.9, 20.9, 1.5), 2.1), ((3.4, 17.0, 3.6), 1.7), ((-4.4, 17.0, -2.9), 1.9)]
for index, (center, size) in enumerate(clumps):
    c = Vector(center)
    inner = Sdf(0.3)
    inner.ball(c, (size * 0.86, size * 0.66, size * 0.86))
    for k in range(5):
        a = k * 2 * math.pi / 5 + index
        inner.ball(c + Vector((math.cos(a) * size * 0.55, -0.1 * size, math.sin(a) * size * 0.55)), (size * 0.45, size * 0.4, size * 0.45), k=0.2)
    folhas.sculpt(inner, 130, 'JungleLeafDark', [(lambda p, y=c.y + size * 0.18: y - p[:, 1], 'LeafMid')], 40)
    count = int(40 * (size / 2.4) ** 1.6)
    for k in range(count):
        t = (k + 0.5) / count
        up = 1 - 1.62 * t
        a = k * 2.39996 + index
        flat = math.sqrt(max(0, 1 - up * up))
        n = Vector((math.cos(a) * flat, up, math.sin(a) * flat))
        p = c + Vector((n.x * size * 0.82, n.y * size * 0.64, n.z * size * 0.82))
        d = (Vector((n.x, 0, n.z)) * 0.95 + Vector((0, -0.42 + 0.3 * n.y, 0)) + Vector((rng.uniform(-0.3, 0.3), 0, rng.uniform(-0.3, 0.3))))
        if d.length < 0.2: d = Vector((math.cos(a), -0.2, math.sin(a)))
        shade = 'LeafLight' if up > 0.55 else 'LeafMid' if up > -0.05 else 'LeafDark'
        folhas.leaf(p, d, n + Vector((0, 0.5, 0)), rng.uniform(1.5, 2.1) * size / 2.5, rng.uniform(0.85, 1.1) * size / 2.5, shade, 0.22, 0.24)
    if index % 2 == 0:
        for k in range(3):
            a = k * 2.1 + index
            n = Vector((math.cos(a) * 0.75, 0.62, math.sin(a) * 0.75))
            p = c + Vector((n.x * size, n.y * size * 0.9, n.z * size))
            for q in range(5):
                w = q * 2 * math.pi / 5
                folhas.leaf(p, Vector((math.cos(w), 0.45, math.sin(w))), (0, 1, 0), 0.5, 0.4, 'BlossomPink', 0.3, 0.1)
            folhas.ball(p + Vector((0, 0.12, 0)), 0.14, 'BlossomYellow', detail=1)
cipos = b.part('Cipos', 'Folhas', (0, 16.6, 0))
for i in range(13):
    a = i * 2 * math.pi / 13 + 0.2
    if abs(math.sin(a)) < 0.45 and math.cos(a) > 0: continue
    r = 4.4 + 1.1 * math.sin(i * 2.3)
    top = Vector((math.sin(a) * r, 16.2, math.cos(a) * r))
    l = 2.4 + 1.5 * abs(math.sin(i * 1.3))
    cipos.tube([top, top + Vector((0.1, -l * 0.5, 0.06)), top + Vector((-0.04, -l, 0))], [0.06, 0.05, 0.03], 'LeafDark', 4, 5, 60)
    for k in range(4): cipos.leaf(top + Vector((0.05, -l * (0.3 + 0.22 * k), 0)), (math.sin(k * 2 + i), -0.7, math.cos(k * 2 + i)), (math.cos(k * 2), 0.3, 0.2), 0.6, 0.34, 'LeafMid' if k % 2 else moss, 0.2, 0.2)


def arm(side):
    x = side
    p0 = Vector((x * 3.1, 14.0, 0.2))
    e = Vector((x * 4.7, 9.4, 0.7))
    c = Sdf(0.16)
    c.ball(p0 + Vector((x * 0.25, 0.15, 0)), (1.35, 1.25, 1.3))
    c.tube([p0, p0.lerp(e, 0.5) + Vector((x * 0.35, 0, -0.1)), e], [1.1, 0.95, 0.88], count=7, k=0.4)
    c.warp(barked(0.44, (x * 3.95, 0.4), 3.0, 0.7, x * 3.0))
    bracos[side].sculpt(c, 640, bark, [(lambda p: groove(p, (x * 3.95, 0.4), 3.0, 0.7, x * 3.0) - 0.3, 'RootDark')], 55)
    for i in range(6):
        a = i * 1.05
        q = p0 + Vector((x * 0.55, 0.95, 0)) + Vector((math.cos(a) * 0.8, 0, math.sin(a) * 0.85))
        bracos[side].tuft(q, (x * 0.4 + math.cos(a) * 0.5, -0.75, math.sin(a) * 0.6), (math.cos(a), 1.2, math.sin(a)), 1.5, 0.85, moss, 'LeafLight', 0.3, 0.42)
    for i, (t, l) in enumerate(((0.3, 1.6), (0.55, 1.2))):
        q = p0.lerp(e, t) + Vector((x * 0.7, 0.1, -0.3 + i * 0.5))
        bracos[side].tube([q, q + Vector((x * 0.6, 0.45, -0.15)) * l * 0.6, q + Vector((x * 0.75, 1.05, -0.1)) * l], [0.3, 0.2, 0.05], dark, 6, 6, 30)
        for k in range(3): bracos[side].leaf(q + Vector((x * 0.75, 1.0, -0.1)) * l * (0.75 + 0.12 * k), (x * 0.8, 0.3 - 0.3 * k, (k - 1) * 0.9), (0, 1, 0), 0.8, 0.5, 'LeafMid' if k else 'LeafLight', 0.2, 0.2)
    w = Vector((x * 5.2, 5.4, 1.9))
    c = Sdf(0.15)
    c.ball(e, (0.98, 0.92, 0.95))
    c.tube([e, e.lerp(w, 0.5) + Vector((x * 0.2, 0, -0.1)), w], [0.85, 1.12, 1.18], count=7, k=0.35)
    c.ball(w + Vector((0, -0.25, 0.1)), (1.2, 0.95, 1.1), k=0.4)
    c.warp(barked(0.46, (x * 5.0, 1.2), 3.0, 0.7, 5 + x))
    fingers = (((x * 0.75, -0.35, 0.35), (x * 1.0, -1.45, 0.95), (x * 0.72, -2.45, 1.35)), ((x * 0.22, -0.45, 0.72), (x * 0.3, -1.65, 1.4), (x * 0.16, -2.7, 1.75)), ((-x * 0.38, -0.45, 0.68), (-x * 0.48, -1.55, 1.35), (-x * 0.4, -2.5, 1.7)), ((-x * 0.85, -0.05, 0.3), (-x * 1.5, -0.85, 0.95), (-x * 1.42, -1.65, 1.5)))
    for f in fingers: c.tube([w + Vector(f[0]), w + Vector(f[1]), w + Vector(f[2])], [0.5, 0.42, 0.2], count=6, k=0.14)
    antes[side].sculpt(c, 1250, bark, [(lambda p: groove(p, (x * 5.0, 1.2), 3.0, 0.7, 5 + x) - 0.3 + (p[:, 1] < 5.2) * 2, 'RootDark'), (lambda p: p[:, 1] - 4.35 + 0.18 * np.sin(p[:, 0] * 5), dark)], 55)
    for f in fingers:
        a, c2 = w + Vector(f[1]), w + Vector(f[2])
        antes[side].fang(c2 - (c2 - a).normalized() * 0.12, c2 - a, 0.23, 0.85, 'RootDark', (0, 0.05, -0.2), 6)
    for i in range(8):
        a = i * math.pi / 4
        q = w + Vector((math.cos(a) * 1.12, 0.95, math.sin(a) * 1.12))
        antes[side].tuft(q, (math.cos(a) * 0.4, -1, math.sin(a) * 0.4), (math.cos(a), 0.2, math.sin(a)), 1.15, 0.8, moss, 'MossGreen', 0.05, 0.4)
    if side > 0:
        antes[side].put(shelf(e + Vector((1.0, -1.6, 0.4)), (1, 0, 0.3), 0.62))
        antes[side].put(shelf(e + Vector((1.08, -2.2, 0.8)), (1, 0, 0.5), 0.5, 'RoofTile'))


arm(-1)
arm(1)


def leg(side):
    x = side
    c = Sdf(0.17)
    c.tube([(x * 1.7, 6.6, 0), (x * 2.0, 4.2, 0.15), (x * 2.0, 1.3, 0.1)], [1.5, 1.38, 1.24], count=7)
    c.warp(barked(0.55, (x * 1.95, 0.1), 3.5, 0.5, 9 + x))
    pernas[side].sculpt(c, 560, bark, [(lambda p: groove(p, (x * 1.95, 0.1), 3.5, 0.5, 9 + x) - 0.3, 'RootDark')], 55)
    c = Sdf(0.17)
    c.ball((x * 2.0, 1.05, 0.1), (1.5, 0.95, 1.5), k=0.5)
    c.warp(barked(0.55, (x * 1.95, 0.1), 3.5, 0.5, 9 + x))
    toes = (((0.1, 1.0), 3.0), ((0.95, 0.75), 2.7), ((1.0, -0.35), 2.5), ((0.1, -1.0), 2.4), ((-0.62, 0.95), 2.2))
    for (dx, dz), l in toes:
        d = Vector((x * dx, 0, dz)).normalized()
        o = Vector((x * 2.0, 0, 0.1))
        c.tube([o + d * 0.7 + Vector((0, 1.1, 0)), o + d * l * 0.55 + Vector((0, 0.62, 0)), o + d * l * 0.85 + Vector((d.z * 0.2, 0.22, -d.x * 0.2)), o + d * l * 1.1 + Vector((d.z * 0.3, -0.12, -d.x * 0.3))], [0.72, 0.5, 0.34, 0.12], count=9, k=0.3)
    c.cut((0, -0.05, 0), (0, -1, 0), 0.02)
    pes[side].sculpt(c, 850, bark, [(lambda p: groove(p, (x * 1.95, 0.1), 3.5, 0.5, 9 + x) - 0.3 + (p[:, 1] < 1.3) * 2, 'RootDark'), (lambda p: p[:, 1] - 0.42 - 0.12 * np.sin(p[:, 0] * 4 + p[:, 2] * 3), 'RootDark')], 55)
    for i in range(8):
        a = i * math.pi / 4 + 0.2
        q = Vector((x * 2.0 + math.cos(a) * 1.42, 3.9 + 0.3 * math.sin(i * 2.0), 0.1 + math.sin(a) * 1.42))
        pernas[side].tuft(q, (math.cos(a) * 0.3, -1, math.sin(a) * 0.3), (math.cos(a), 0.2, math.sin(a)), rng.uniform(1.3, 1.8), 1.0, moss, 'MossGreen', 0.05, 0.36)
    for i in range(4):
        a = i * 1.6 + 0.7
        q = Vector((x * 2.0 + math.cos(a) * 2.0, 0.3, 0.1 + math.sin(a) * 2.0))
        for k in range(4): pes[side].leaf(q, (math.cos(k * 1.6 + i), 1.1, math.sin(k * 1.6 + i)), (math.cos(k), 0.4, math.sin(k)), 0.85, 0.26, 'FernGreen', 0.25, 0.5)


leg(-1)
leg(1)

raiz = b.part('Raiz', None, (1.6, 0, 0), local=True, prop=True)
c = Sdf(0.09)
c.tube([(0, -0.5, 0), (0.12, 0.8, 0.12), (-0.1, 1.9, 0.02), (0.22, 3.25, 0.1)], [0.72, 0.52, 0.32, 0.03], count=9)
for i, (a, y, l) in enumerate(((0.3, 0.5, 1.5), (2.3, 0.8, 1.25), (4.3, 0.3, 1.4), (5.4, 1.3, 0.8))):
    d = Vector((math.cos(a), 0, math.sin(a)))
    c.tube([(0, y - 0.3, 0), d * l * 0.45 + Vector((0, y + 0.05, 0)), d * l * 0.72 + Vector((0, y + 0.95 * l * 0.7, 0))], [0.3, 0.22, 0.03], count=6, k=0.12)
c.warp(barked(0.16, (0, 0), 3.0, 1.4, 2.0))
raiz.sculpt(c, 700, bark, [(lambda p: groove(p, (0, 0), 3.0, 1.4, 2.0) - 0.28, dark), (lambda p: 2.35 - p[:, 1], 'WoodLight')], 55)
for i in range(9):
    a = i * 2 * math.pi / 9
    raiz.rock((math.cos(a) * 1.0, 0.02, math.sin(a) * 1.0), (0.75, 0.55, 0.65), i, 'Dirt' if i % 3 else 'RockMid', (i * 30, i * 50, 12), 6, 0.05)
for i in range(5): raiz.leaf((0.05, 0.9 + i * 0.4, 0.3), (math.cos(i * 2.2), 0.4, math.sin(i * 2.2)), (0, 1, 0), 0.62, 0.36, 'LeafMid' if i % 2 else moss, 0.2, 0.3)

b.save()
if argument() != 'rapido':
    b.pose()
    b.photo('base', zoom=1.35)
    b.photo('rosto', (0, 38), 2, 640, focus=(0, 11.2, 2.5), reach=4.6)
    b.photo('pecas', (15,), props=True)
    b.pose({'BracoE': (-160, 0, -25), 'BracoD': (-160, 0, 25), 'AntebracoE': (-20, 0, 0), 'AntebracoD': (-20, 0, 0)})
    b.photo('raiz', (25,), 8, 640, 1.3)
    b.pose({'PernaE': (-55, 0, -6), 'BracoE': (-40, 0, -30), 'BracoD': (-40, 0, 30), 'AntebracoE': (-20, 0, 0), 'AntebracoD': (-20, 0, 0)})
    b.photo('pisada', (25, 95), 8, 640, 1.3)
