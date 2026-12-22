from CHEFOES_escultor import *

b = Boss('caranguejo_colossal')
rng = random.Random(12)
red, shell, deep, cream, spot = 'CrabRed', 'CrabShell', tone['crabDeep'], 'MummyCloth', 'ClothOrange'

corpo = b.part('Corpo', None, (0, 0, 0))
olhos = b.part('Olhos', 'Corpo', (0, 7.0, 3.5))
garras = {-1: b.part('GarraE', None, (-4.2, 4.8, 3.6)), 1: b.part('GarraD', None, (4.2, 4.8, 3.6))}
pincas = {-1: b.part('PincaE', 'GarraE', (-6.6, 6.1, 11.9)), 1: b.part('PincaD', 'GarraD', (6.6, 6.1, 11.9))}

s = Sdf(0.19)
s.ball((0, 5.5, -0.2), (6.0, 2.2, 4.5))
s.tube([(-5.75, 5.25, 0.6), (-4.7, 5.45, 3.0), (-2.6, 5.6, 4.35), (0, 5.65, 4.75), (2.6, 5.6, 4.35), (4.7, 5.45, 3.0), (5.75, 5.25, 0.6)], [0.42, 0.55, 0.6, 0.62, 0.6, 0.55, 0.42], count=19, k=0.5)
s.ball((0, 7.0, 1.2), (1.75, 0.95, 2.1), k=0.3)
s.ball((2.75, 6.85, 0.9), (1.7, 0.95, 1.9), rot=(0, 25, -8), k=0.22, sym=True)
s.ball((1.55, 6.95, -2.1), (1.5, 0.9, 1.5), k=0.22, sym=True)
s.ball((4.35, 6.05, -0.9), (1.3, 0.95, 1.7), k=0.25, sym=True)
s.ball((0, 6.4, -3.6), (1.9, 0.9, 1.0), k=0.25)
s.ball((0, 4.15, 0.1), (4.5, 1.4, 3.7), k=0.4)
for z in (2.6, 0.9, -0.8, -2.5): s.ball((4.35, 4.6, z), (0.95, 0.82, 0.74), k=0.25, sym=True)
s.ball((3.9, 4.7, 3.4), (1.15, 1.0, 1.0), k=0.3, sym=True)
s.ball((0, 4.35, 4.75), (1.5, 0.75, 0.7), op='-', k=0.2)


def speckle(p): return 0.42 - noise3(p, 1.15, 3.0) + np.where(p[:, 1] < 6.2, 3, 0) * 1.0


hull = Geo().sculpt(s, 2600, red, [(lambda p: p[:, 1] - 5.12 - 0.12 * np.sin(p[:, 0] * 2.2), shell), (lambda p: p[:, 1] - 4.5, cream), (speckle, spot), (lambda p: np.where((p[:, 2] > 3.9) & (p[:, 1] < 5.4), np.sqrt((p[:, 0] / 1.6) ** 2 + ((p[:, 1] - 4.35) / 0.78) ** 2) - 1, 3.0), 'CharMouth')], 60, True)
corpo.put(hull)
for i in range(5):
    z = 2.55 - i * 1.2
    corpo.tube([s.cast((0, 4.2, z), (math.sin(a), -math.cos(a), 0), 6) for a in np.linspace(-1.05, 1.05, 11)], [0.12, 0.3, 0.34, 0.3, 0.12], 'Bone', 6, 0, 60, 0.6)
for side in (-1, 1):
    for i, (x, z, l) in enumerate(((1.2, 5.05, 0.75), (2.4, 4.75, 0.95), (3.55, 4.1, 1.15), (4.55, 3.2, 1.35), (5.35, 2.1, 1.6), (5.9, 0.75, 2.0), (5.95, -0.75, 1.65), (5.55, -2.15, 1.3), (4.6, -3.45, 1.05))):
        d = Vector((side * x * 0.9, 0.35, z * 0.85 + 0.9))
        corpo.fang((side * x * 0.97, 5.45, z * 0.95), d, 0.42 if i > 1 else 0.3, l, shell, Vector((0, 0.35, 0.3)) * l * 0.4, 7, cream, 5)
    for i, (x, y, z, l) in enumerate(((0.95, 8.0, 2.05, 0.75), (2.2, 7.75, 1.95, 0.85), (3.6, 7.35, 1.2, 0.95), (4.6, 6.8, -0.4, 0.95), (3.1, 7.5, -0.5, 0.7))):
        hit = s.cast((side * x, 5, z), (0, 1, 0), 5)
        corpo.fang(hit - Vector((0, 0.12, 0)), (side * 0.3, 1, 0.35), 0.34, l, shell, (0, 0, -0.15), 7, cream, 4)


def barnacle(size, tint):
    geo = Geo()
    n = 10
    ring = lambda r, y, dr=0, dy=0: [Vector((math.cos(2 * math.pi * k / n) * (r + dr * (k % 2)), y + dy * (k % 2), math.sin(2 * math.pi * k / n) * (r + dr * (k % 2)))) for k in range(n)]
    points = ring(1.0, -0.15, 0.2) + ring(0.78, 0.45, 0.12) + ring(0.5, 0.92, 0.03, 0.16) + ring(0.33, 0.8, 0.02, 0.1) + ring(0.2, 0.42) + [Vector((0, 0.4, 0))]
    faces, colors = [], []
    for row, pair in enumerate((('Bone', tint), ('Bone', tint), (tint, tint), ('SandstoneDark', 'SandstoneDark'))):
        for k in range(n):
            j = (k + 1) % n
            faces.append([row * n + k, (row + 1) * n + k, (row + 1) * n + j, row * n + j])
            colors.append(pair[(k // 2) % 2])
    for k in range(n):
        faces.append([4 * n + k, 5 * n, 4 * n + (k + 1) % n])
        colors.append('EyeBlack')
    geo.mesh(points, faces, colors, 28)
    return geo


clumps = [Vector((-3.2, 7, 2.2)), Vector((4.2, 6.4, -1.8)), Vector((-1.8, 7.2, -2.9)), Vector((2.4, 7, 2.8)), Vector((-4.8, 6, -1.4))]
for p, n in surface(hull, 0.62, 5, lambda p, n: p.y > 5.7 and n.y > 0.2 and min((p - c).length for c in clumps) < 1.45, 26):
    corpo.put(barnacle(1, 'Paper'), Matrix.Translation(p) @ aim(n) @ Matrix.Rotation(math.radians(90), 4, 'X') @ place(s=rng.uniform(0.24, 0.5)))


def coral(target, p, d, size, color, depth=3):
    p, d = vec(p), vec(d).normalized()
    end = p + d * size + Vector((rng.uniform(-0.1, 0.1), 0, rng.uniform(-0.1, 0.1))) * size
    target.tube([p, end], [size * 0.2, size * 0.14], color, 5, 0, 60)
    if depth == 0:
        target.ball(end, size * 0.2, color, detail=1)
        return
    for k in range(2 if depth < 3 else 3):
        side = Vector((rng.uniform(-1, 1), 0.2, rng.uniform(-1, 1))).normalized()
        coral(target, end, d + side * 0.62, size * 0.72, color, depth - 1)


coral(corpo, s.cast((-3.4, 5, -1.6), (0, 1, 0), 5), (-0.35, 1, -0.1), 0.95, 'ClothPink', 2)
coral(corpo, s.cast((3.9, 5, 1.5), (0, 1, 0), 5), (0.4, 1, 0.2), 0.85, 'ClothYellow', 2)
coral(corpo, s.cast((-1.2, 5, 3.3), (0, 1, 0), 5), (-0.2, 1, 0.3), 0.5, 'ClothPink', 1)
star = Geo()
for i in range(5):
    a = i * 2 * math.pi / 5
    d = Vector((math.sin(a), 0, math.cos(a)))
    star.tube([d * 0.05, d * 0.5, d * 1.0], [0.3, 0.2, 0.05], 'CactusFlower', 6, 0, 50, 0.55)
corpo.put(star, Matrix.Translation(s.cast((2.2, 5, 0.6), (0, 1, 0), 5) + Vector((0, 0.03, 0))) @ turn((6, 20, -14)) @ place(s=0.62))
algas = b.part('Algas', 'Corpo', (0, 5.6, -4.1))
for i, x in enumerate((-4.1, -3.2, -2.3, -1.2, 1.4, 2.5, 3.4, 4.3)):
    z = -4.35 * math.sqrt(max(0.05, 1 - (x / 6.2) ** 2)) - 0.1
    l = 2.2 + 1.1 * math.sin(i * 2.1)
    algas.ribbon([(x, 5.7, z), (x + 0.12, 5.0, z - 0.5), (x - 0.1, 5.0 - l * 0.5, z - 0.62), (x + 0.16, 5.0 - l, z - 0.5)], [0.42, 0.5, 0.42, 0.12], 'LeafDark' if i % 2 else 'TreantMoss', (0, 0.1, -1), 0.05, 8)

for side in (-1, 1):
    corpo.gloss.tube([(side * 0.35, 5.0, 4.75), (side * 0.75, 4.5, 5.15), (side * 0.62, 3.75, 5.2), (side * 0.3, 3.3, 5.0)], [0.3, 0.42, 0.38, 0.16], shell, 7, 9, 50, 0.7)
    corpo.gloss.tube([(side * 1.25, 4.95, 4.65), (side * 1.55, 4.35, 5.0), (side * 1.25, 3.65, 5.05)], [0.25, 0.32, 0.12], red, 7, 7, 50, 0.7)
    for i in range(4): corpo.fang((side * 0.46, 4.55 - i * 0.28, 5.32), (-side * 0.6, -0.2, 0.5), 0.1, 0.32, cream, (0, 0, 0), 5)
    corpo.tube([(side * 0.7, 5.55, 5.1), (side * 1.5, 6.6, 6.3), (side * 2.9, 6.9, 7.2), (side * 4.1, 6.3, 7.6)], [0.12, 0.08, 0.055, 0.02], shell, 5, 12, 60)
for i in range(9):
    corpo.gel.ball((rng.uniform(-0.9, 0.9), rng.uniform(3.3, 4.6), rng.uniform(5.15, 5.6)), rng.uniform(0.12, 0.3), 'Frost', detail=1)

wreck = Geo()


def rib(z, u, inner=0.0):
    t = (z + 3.2) / 6.4
    wide = 1.55 * math.sin(math.pi * min(1, 0.32 + 0.68 * (1 - t) ** 0.8)) ** 0.7 if t > 0.0 else 1.4
    wide = 1.5 * (1 - max(0, t - 0.45) ** 1.7 * 2.6) - inner
    deepness = 1.75 - 0.35 * t - inner
    a = u * math.pi * 0.52
    return Vector((math.sin(a) * max(0.04, wide), 1.15 - math.cos(a) * deepness + 0.5 * max(0, t - 0.4), z + (0.75 * abs(math.sin(a)) if t > 0.9 else 0)))


for side in (-1, 1):
    for k in range(6):
        if (side, k) in ((1, 2), (-1, 4)): spans = [(-3.1, -1.4), (0.6, 3.1)]
        elif (side, k) == (1, 4): spans = [(-0.4, 3.1)]
        else: spans = [(-3.2 + rng.uniform(0, 0.8), 3.15)]
        for z0, z1 in spans:
            u = side * (k + 0.5) / 6
            path = [rib(z, u) for z in np.linspace(z0, z1, 7)]
            wreck.ribbon(path, 0.4, ('PlankLight', 'PlankDark', 'WoodDark')[(k + (side > 0)) % 3], lambda p: (p.x, p.y - 1.4, 0), 0.09, 0, 20)
for z in (-3.0, -2.1, -1.2, -0.3, 0.6, 1.5):
    wreck.tube([rib(z, u, 0.1) for u in np.linspace(-1.06, 1.06, 11)], 0.1, 'WoodDark', 5, 0, 40)
wreck.tube([(0, -0.65, -3.4), (0, -0.62, 1.0), (0, -0.15, 2.9), (0, 1.1, 3.95), (0, 2.0, 4.35)], [0.16, 0.17, 0.17, 0.15, 0.1], 'BarkDark', 6, 13, 40)
for side in (-1, 1): wreck.ribbon([rib(z, side * 1.03) + Vector((side * 0.04, 0.05, 0)) for z in np.linspace(-2.6, 3.2, 8)], 0.26, 'ClothRed' if side < 0 else 'WoodDark', (0, 1, 0), 0.12)
for i in range(5): wreck.box((rng.uniform(-0.05, 0.05), 1.0, -1.9 + i * 0.62), (2.5 - 0.12 * i, 0.09, 0.5), 'PlankDark' if i % 2 else 'PlankLight', (0, rng.uniform(-3, 3), 0), 0.02)
wreck.tube([(0, -0.4, 0.2), (0.02, 2.4, 0.18), (-0.02, 4.7, 0.2), (0.06, 6.05, 0.25)], [0.2, 0.19, 0.16, 0.12], 'WoodLight', 8, 9, 50)
wreck.tube([(-1.55, 3.7, 0.4), (0, 3.95, 0.42), (1.25, 4.1, 0.4)], [0.07, 0.11, 0.08], 'WoodDark', 6)
for i in range(3): wreck.ring((0, 3.95 + (i - 1) * 0.09, 0.3), (0, 1, 0.1), 0.2, 0.05, 'Rope', 10, 5)
wreck.lathe([(0.36, 4.75), (0.5, 4.85), (0.56, 5.35), (0.5, 5.4), (0.42, 4.95)], lambda i, k: 'PlankDark' if k % 3 else 'PlankLight', 12, 20)
sail = []
for r in range(5):
    t = r / 4
    sail.append([Vector((-1.35 + 2.4 * u, 3.68 + 0.36 * u - t * (1.9 - 0.9 * abs(math.sin(u * 9))), 0.5 + 0.35 * math.sin(t * 2.4) * (0.6 + 0.4 * math.sin(u * 3)))) for u in np.linspace(0, 1, 9)])
pennant = []
for r in range(4):
    v = r / 3
    pennant.append([Vector((0.1 + 1.85 * u, 6.0 - 1.05 * v * (1 - 0.18 * u) - 0.1 * u, 0.25 + 0.2 * math.sin(u * 6.5) * u)) for u in np.linspace(0, 1, 8)])
for z in (-1, 1): wreck.tube([(0.05, 5.6, 0.25), (0.5 * z, 2.6, 1.6), (0.75 * z, 1.35, 2.3)], 0.035, 'Rope', 4, 7, 60)
chest = Geo()
chest.box((0, 0.32, 0), (1.15, 0.62, 0.75), 'WoodLight', bevel=0.05)
chest.tube([(-0.575, 0.62, 0), (0.575, 0.62, 0)], [0.4, 0.4], 'WoodDark', 10, 0, 30, 0.8)
for x in (-0.42, 0.42): chest.box((x, 0.4, 0), (0.12, 0.98, 0.84), 'Gold', bevel=0.03)
chest.box((0, 0.62, 0.42), (0.24, 0.26, 0.1), 'Gold', bevel=0.03)
wreck.put(chest, place((0.35, 1.05, -1.3), (4, 24, 0), 0.95))
spotMatrix = place((0.75, 7.15, -1.15), (-9, 152, 11), 1.2)
corpo.put(wreck, spotMatrix)
cloths = banner(b, 'Bandeira', 'Corpo', pennant, (0, 2, 5, 7), 'ClothBlack', 0.045, lambda p: spotMatrix.to_3x3() @ Vector((0, 0, 1)), spotMatrix)
for sgn in (1, -1): cloths[1].put(skull(False), spotMatrix @ place((1.0, 5.3, 0.25 + 0.09 * sgn), (0, 0 if sgn > 0 else 180, 0), (0.42, 0.42, 0.16)))
vela = b.part('Vela', 'Corpo', spotMatrix @ Vector((-0.1, 3.85, 0.48)))
cloth(vela, [[spotMatrix @ p for p in line] for line in sail], lambda t, u, r, c: 'Canvas' if (c + r) % 5 else 'ClothWhite', 0.05, 30, lambda p: spotMatrix.to_3x3() @ Vector((0, 0, 1)))
for i in range(5): corpo.tube([(1.9 - i * 0.55, 7.45, -3.2 + 0.1 * i), (2.3 - i * 0.6, 7.9 - 0.1 * i, -1.5), (1.2 - i * 0.5, 7.5, 0.6)], 0.04, 'Rope', 4, 7, 60) if i % 2 else None

for side in (-1, 1):
    base = Vector((side * 1.1, 6.75, 3.35))
    top = Vector((side * 1.52, 9.35, 4.05))
    olhos.tube([base, base.lerp(top, 0.35) + Vector((side * 0.08, 0, 0.12)), base.lerp(top, 0.7) + Vector((side * 0.05, 0, 0.05)), top], [0.52, 0.4, 0.34, 0.42], lambda t, k: shell if int(t * 9) % 2 else red, 8, 10, 40, bumps=lambda t, i: 1.0 + 0.12 * (i % 2))
    turnEye = (9, side * 7, 0)
    eye = Vector((side * 1.53, 9.72, 4.2))
    olhos.gloss.ball(eye, 0.86, 'EyeWhite', detail=3)
    m = turn(turnEye)
    olhos.glow.ball(eye + m @ Vector((-side * 0.05, 0, 0.4)), (0.64, 0.64, 0.5), 'Gold', turnEye, 3)
    olhos.gloss.ball(eye + m @ Vector((-side * 0.05, 0, 0.62)), (0.5, 0.2, 0.33), 'EyeBlack', turnEye, 2)
    lid = Sdf(0.075)
    lid.ball(eye, 0.99)
    lid.ball(eye, 0.875, op='-', k=0.02)
    lid.cut(eye + Vector((0, 0.5, 0)), (side * 0.55, -1, -0.26), 0.04)
    olhos.sculpt(lid, 300, red, [(lambda p, e=eye: p[:, 1] - e.y - 0.62 + 0 * p[:, 0], red)], 50)
    for i in range(3): olhos.fang(eye + Vector((side * (0.1 + i * 0.32), 0.92 - i * 0.12, -0.1)), (side * (0.15 + i * 0.4), 1, -0.25), 0.17, 0.62 - i * 0.08, shell, (0, 0, -0.1), 6, cream)


def limb(side):
    geo = Geo()
    gloss = Geo()
    pick = lambda t, k: cream if k in (4, 5, 6) else red
    knee = Vector((side * 2.6, 2.0, 0))
    ankle = Vector((side * 3.72, -2.75, 0.02))
    tip = Vector((side * 4.0, -4.62, 0))
    geo.ball((side * 0.1, 0.0, 0), (0.8, 0.72, 0.72), shell, detail=2)
    geo.tube([(side * 0.15, 0.08, 0), (side * 1.0, 0.85, 0), (side * 2.0, 1.6, 0), knee], [0.6, 0.98, 0.9, 0.6], lambda t, k: red if t < 0.88 else cream, 9, 9, 45, 0.78)
    geo.ball(knee, (0.72, 0.7, 0.62), shell, detail=2)
    geo.tube([knee, (side * 3.05, 0.75, 0), (side * 3.42, -1.2, 0.02), ankle], [0.56, 0.82, 0.68, 0.46], lambda t, k: cream if t < 0.1 else red if t < 0.62 else shell, 9, 11, 45, 0.76)
    geo.ball(ankle, (0.52, 0.5, 0.46), shell, detail=1)
    geo.tube([ankle, (side * 3.95, -3.6, 0.02), tip], [0.45, 0.32, 0.03], lambda t, k: shell if t < 0.35 else deep, 7, 7, 45)
    for t, l in ((0.3, 0.62), (0.55, 0.78), (0.8, 0.66)):
        p = Vector((side * 0.15, 0.08, 0)).lerp(knee, t) + Vector((-side * 0.42, 0.62, 0))
        geo.fang(p, (-side * 0.45, 1, 0), 0.24, l, shell, (side * 0.1, 0, 0), 6, cream)
    for t, l in ((0.2, 0.6), (0.45, 0.68), (0.7, 0.5)):
        p = knee.lerp(ankle, t) + Vector((side * (0.62 - t * 0.2), 0.1, 0))
        geo.fang(p, (side * 1, 0.35, 0), 0.2, l, shell, (0, -0.1, 0), 6, cream)
    for z in (-0.32, 0.3): geo.put(barnacle(1, 'Paper'), Matrix.Translation(Vector((side * 1.55, 1.92, z))) @ turn((z * 60, 0, side * 40)) @ place(s=0.2))
    return geo


for side, name in ((-1, 'PernaE'), (1, 'PernaD')):
    model = limb(side)
    for k, (z, yaw) in enumerate(((2.6, 28), (0.9, 10), (-0.8, -10), (-2.5, -28))):
        part = b.part(name + str(k), None, (side * 4.6, 4.6, z), (0, -side * yaw, 0), True)
        part.put(model)


def claw(side, crusher):
    part, tip = garras[side], pincas[side]
    o = Vector((side * 4.2, 4.8, 3.6))
    m = Matrix.Translation(o)
    x = side
    elbow, wrist, palm = Vector((x * 1.8, 0.8, 2.6)), Vector((x * 2.2, 0.6, 5.0)), Vector((x * 2.3, 0.75, 7.0))
    arm_ = Geo()
    arm_.ball((x * 0.1, 0.05, 0.05), (0.95, 0.9, 0.95), shell, detail=2)
    arm_.tube([(0, 0, 0), (x * 0.8, 0.5, 1.1), elbow], [0.74, 1.04, 0.86], red, 9, 7, 45, 0.92)
    arm_.ball(elbow, (0.98, 0.95, 0.98), shell, detail=2)
    arm_.tube([elbow, elbow.lerp(wrist, 0.5) + Vector((x * 0.12, 0.08, 0)), wrist], [0.8, 1.08, 0.82], red, 9, 7, 45)
    arm_.ring(wrist, (0, 0, 1), 0.88, 0.17, cream, 14, 6)
    for i, (t, l) in enumerate(((0.2, 0.8), (0.55, 1.0), (0.9, 0.85))): arm_.fang(elbow.lerp(wrist, t) + Vector((x * 0.62, 0.62, 0)), (x * 0.7, 1, 0.1), 0.3, l, shell, (0, 0, -0.1), 6, cream)
    arm_.fang((x * 1.05, 1.45, 1.3), (x * 0.3, 1, 0), 0.32, 0.9, shell, (0, 0, -0.1), 6, cream)
    part.put(arm_, m)
    c = Sdf(0.15)
    bulk = 1.12 if crusher else 0.98
    c.ball(palm, (1.75 * bulk, 1.42 * bulk, 2.05))
    c.ball(palm + Vector((x * 0.5, 0.42, -0.5)), (1.25 * bulk, 1.15 * bulk, 1.35), k=0.4)
    c.ball(palm + Vector((-x * 0.55, 0.35, -0.3)), (1.05, 1.05, 1.35), k=0.4)
    c.tube([(x * 2.45, 0.05, 8.2), (x * 2.35, -0.32, 9.7), (x * 2.1, -0.38, 10.9), (x * 1.85, 0.05, 11.75)], [0.92 * bulk, 0.76 * bulk, 0.5, 0.1], count=11, k=0.4)
    c.ball((x * 2.4, 1.5, 9.1), (1.0, 0.62, 1.05), op='-', k=0.2)
    part.sculpt(c, 820, red, [(lambda p: 9.35 - p[:, 2] + 0.35 * np.sin(p[:, 0] * 3), shell), (lambda p: 10.95 - p[:, 2], deep), (lambda p: 0.36 - noise3(p, 1.5, 8.0 * side) + np.where((p[:, 1] < 0.9) | (p[:, 2] > 8.6), 3, 0), spot), (lambda p: p[:, 1] + 0.42 + np.where(p[:, 2] > 8.4, 3, 0), cream)], 60, False, 1, m)
    for i in range(5 if crusher else 7):
        t = i / (4 if crusher else 6)
        p = Vector((x * 2.42, 0.72, 8.75)).lerp(Vector((x * 2.08, 0.1, 11.0)), t)
        if crusher: part.ball(o + p, (0.36 - 0.12 * t, 0.36 - 0.1 * t, 0.36 - 0.12 * t), cream, detail=1)
        else: part.fang(o + p, (0, 1, 0.1), 0.19 - 0.05 * t, 0.62 - 0.25 * t, cream, (0, 0, 0), 5)
    for i, (y, z, l) in enumerate(((1.95, 5.9, 0.95), (2.25, 6.9, 1.15), (2.02, 7.95, 0.9))): part.fang(o + Vector((x * (2.95 - i * 0.06), y * bulk ** 0.8, z)), (x * 0.45, 1, -0.05), 0.36, l, shell, (0, 0, -0.18), 7, cream, 4)
    for i in range(4): part.fang(o + Vector((x * (3.85 * bulk ** 0.5 - i * 0.05), 0.95 - 0.12 * i, 5.9 + i * 0.75)), (x, 0.25, 0.1), 0.26, 0.62, shell, (0, 0, 0), 6, cream)
    for k in range(5):
        spotAt = c.cast(palm, (x * rng.uniform(0.2, 1), rng.uniform(0.3, 1), rng.uniform(-0.8, 0.3)), 5)
        part.put(barnacle(1, 'Paper'), m @ Matrix.Translation(spotAt) @ aim(spotAt - palm) @ Matrix.Rotation(math.radians(90), 4, 'X') @ place(s=rng.uniform(0.2, 0.34)))
    q = o + Vector((x * 2.4, 1.3, 8.3))
    finger = Sdf(0.12)
    finger.ball(q + Vector((0, 0.05, 0.15)), (0.86 * bulk, 0.72, 0.9))
    finger.tube([q + Vector((0, 0.15, 0.3)), q + Vector((-x * 0.05, 0.62, 1.4)), q + Vector((-x * 0.18, 0.5, 2.5)), q + Vector((-x * 0.38, -0.25, 3.4))], [0.8 * bulk, 0.68 * bulk, 0.46, 0.08], count=11, k=0.3)
    tip.sculpt(finger, 520, shell, [(lambda p, z=q.z: z + 2.35 - p[:, 2], deep), (lambda p, z=q.z: p[:, 2] - z - 0.62 + 0.2 * np.sin(p[:, 0] * 3), red)], 60)
    for i in range(4 if crusher else 6):
        t = i / (3 if crusher else 5)
        p = q + Vector((-x * 0.05, 0.0, 0.85)).lerp(Vector((-x * 0.26, -0.02, 2.85)), t)
        if crusher: tip.ball(p, 0.3 - 0.1 * t, cream, detail=1)
        else: tip.fang(p, (0, -1, 0.1), 0.17 - 0.04 * t, 0.52 - 0.2 * t, cream, (0, 0, 0), 5)
    for i, l in enumerate((0.75, 0.6)): tip.fang(q + Vector((x * 0.1, 0.82 + 0.2 * i, 0.55 + i * 0.85)), (x * 0.25, 1, 0), 0.26, l, shell, (0, 0, -0.1), 6, cream)


claw(-1, False)
claw(1, True)

anchor = Geo()
anchor.tube([(0, 0, 0), (0, -2.3, 0)], [0.13, 0.16], 'MetalDark', 7)
anchor.tube([(-1.0, -1.45, 0), (-0.72, -2.15, 0), (0, -2.5, 0), (0.72, -2.15, 0), (1.0, -1.45, 0)], [0.05, 0.17, 0.2, 0.17, 0.05], 'MetalDark', 7, 13, 50)
anchor.tube([(-0.62, -0.35, 0), (0.62, -0.35, 0)], [0.1, 0.1], 'Rust', 6)
anchor.ring((0, 0.2, 0), (0, 0, 1), 0.22, 0.07, 'Rust', 12, 5)
for i in range(4): anchor.ring((0.03 * i, 0.55 + i * 0.32, 0), (1, 0, 0) if i % 2 == 0 else (0, 0, 1), (0.13, 0.21), 0.05, 'MetalPlateDark', 9, 5)
garras[-1].put(anchor, place((-7.15, 3.95, 8.0), (0, 80, 0), 0.92))
garras[-1].ring((-6.42, 5.45, 8.0), (0, 0, 1), (1.78, 1.5), 0.13, 'MetalPlateDark', 18, 6)

b.save()
if argument() != 'rapido':
    b.pose()
    b.photo('base', zoom=1.35)
    b.photo('rosto', (0, 40), 6, 640, focus=(0, 6.6, 4.5), reach=5.4)
    b.pose({'GarraD': (-38, 30, 0), 'PincaD': (-42, 0, 0), 'GarraE': (-4, 5, 0)})
    b.photo('garra', (20, 80), 14, 640, 1.3)
    b.pose({'GarraD': (-45, 15, 0), 'GarraE': (-45, -15, 0), 'PincaD': (-40, 0, 0), 'PincaE': (-40, 0, 0)})
    b.photo('rugido', (10, 150), 10, 640, 1.3)
