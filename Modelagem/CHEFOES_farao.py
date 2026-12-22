from CHEFOES_escultor import *

b = Boss('farao_lich')
rng = random.Random(88)
gold, brass, lapis, navy, purple, night, linen = 'Gold', 'Brass', 'RoofBlue', 'ClothNavy', 'LichPurple', tone['royalDeep'], 'MummyCloth'

corpo = b.part('Corpo', None, (0, 0, 0))
manto = b.part('Manto', 'Corpo', (0, 3.4, 0))
cabeca = b.part('Cabeca', 'Corpo', (0, 6.8, 0))
olhos = b.part('Olhos', 'Cabeca', (0, 6.8, 0))
furia = b.part('Furia', 'Corpo', (0, 0, 0))


def feather(geo, root, d, n, length, width, main, tip, thick=0.12):
    root, d, n = vec(root), vec(d).normalized(), vec(n).normalized()
    side = n.cross(d).normalized()
    outline = [root - side * width * 0.3, root + side * width * 0.3, root + d * length * 0.6 + side * width * 0.52, root + d * length * 0.9 + side * width * 0.36, root + d * length, root + d * length * 0.9 - side * width * 0.36, root + d * length * 0.6 - side * width * 0.52]
    geo.slab(outline, n, thick, main, 0.04, 0)
    inner = [root.lerp(p, 0.93) + n * thick * 0.55 for p in outline]
    middle = root + d * length * 0.72 + n * thick * 0.55
    geo.slab([middle + (p - middle) * 0.62 for p in inner[2:7]], n, thick * 0.5, tip, 0.03, 0)


s = Sdf(0.13)
s.ball((0, 5.45, 0), (1.62, 1.15, 0.98))
s.cap((0, 4.7, 0), (0, 3.4, 0), 1.02, 1.12, k=0.5)
s.ball((1.45, 6.0, 0), (0.75, 0.55, 0.72), k=0.4, sym=True)
s.cap((0, 6.2, 0), (0, 7.0, 0.05), 0.55, 0.5, k=0.3)
s.ball((0.05, 4.95, 0.95), (0.82, 0.92, 0.72), op='-', k=0.12)
chest = Geo().sculpt(s, 1000, linen, [(lambda p: np.where(p[:, 2] > 0.1, np.sqrt(((p[:, 0] - 0.05) / 0.84) ** 2 + ((p[:, 1] - 4.95) / 0.95) ** 2) - 1, 3.0), night), (lambda p: np.sin(p[:, 1] * 9 + p[:, 0] * 1.6 + np.sin(p[:, 2] * 2)) + 0.72 + np.where((p[:, 2] > 0.2) & (np.abs(p[:, 0]) < 0.95) & (np.abs(p[:, 1] - 4.95) < 1.05), 3, 0), 'StoneDust')], 60)
corpo.put(chest)
corpo.glow.ball((0.05, 4.95, 0.36), (0.42, 0.56, 0.32), 'LichGlow', detail=2)
corpo.glow.ball((0.05, 4.95, 0.58), (0.2, 0.28, 0.16), 'White', detail=1)
for i, y in enumerate((5.62, 5.28, 4.94, 4.6, 4.26)):
    w = 0.92 - 0.05 * abs(i - 1.5)
    for side in (-1, 1): corpo.tube([(0.05 + side * w, y + 0.12, 0.62), (0.05 + side * w * 0.72, y - 0.02, 1.02), (0.05 + side * 0.1, y - 0.12, 1.14)], [0.12, 0.11, 0.09], 'Bone', 6, 7, 60)
corpo.tube([(0.05, 5.75, 1.04), (0.05, 4.9, 1.16), (0.05, 4.12, 1.02)], [0.14, 0.12, 0.09], 'Bone', 6, 7, 50)
for i in range(6):
    y0, tilt = 3.75 + i * 0.36, (0.22, -0.28)[i % 2]
    span = (0.95, 2 * math.pi - 0.95) if i in (1, 2, 3, 4, 5) else (0, 2 * math.pi)
    path = []
    for a in np.linspace(span[0], span[1], 19):
        way = Vector((math.sin(a), 0, math.cos(a)))
        path.append(s.cast((0, y0 + tilt * math.sin(a + i), 0), way, 4) + way * 0.03)
    corpo.ribbon(path, 0.3, ('Bone', 'Paper', linen)[i % 3], lambda p: (p.x, 0, p.z), 0.07)

rowsOf = [(0.68, 6.78), (0.92, 6.7), (1.2, 6.6), (1.5, 6.46), (1.82, 6.28), (2.14, 6.04), (2.3, 5.86)]
collar = []
for r, y in rowsOf: collar.append([Vector((math.sin(a) * r * 1.06, y - 0.24 * r * abs(math.cos(a)) ** 2 * 0.55, math.cos(a) * r * 0.8)) for a in np.linspace(0, 2 * math.pi, 33)])
cloth(corpo.gloss, collar, lambda t, u, r, c: (gold, lapis if c % 2 else navy, gold, 'ClothRed' if c % 2 else 'HullRed', gold, 'Crystal' if c % 2 else lapis)[r], 0.1, 25, lambda p: Vector((p.x * 0.3, 1, p.z * 0.3)), brass)
for k in range(28):
    a = k * 2 * math.pi / 28
    p = Vector((math.sin(a) * 2.42, 5.84 - 0.24 * 2.3 * abs(math.cos(a)) ** 2 * 0.55, math.cos(a) * 1.83))
    corpo.gloss.fang(p, (math.sin(a) * 0.2, -1, math.cos(a) * 0.2), 0.13, 0.42, gold if k % 2 else brass, (0, 0, 0), 6)
corpo.gloss.ball((0, 5.86, 1.86), (0.34, 0.26, 0.16), gold, detail=2, crease=40)
corpo.glow.ball((0, 5.87, 2.0), (0.2, 0.15, 0.1), 'LichGlow', detail=1, crease=0)

disc = Vector((0, 8.75, -1.3))
sun = b.part('Disco', 'Corpo', disc)
sun.gloss.ring(disc, (0, 0, 1), 1.78, 0.2, gold, 32, 6, 40)
sun.gloss.ring(disc, (0, 0, 1), 1.32, 0.08, brass, 28, 5, 40)
sun.glow.ring(disc + Vector((0, 0, 0.06)), (0, 0, 1), 1.54, 0.05, 'LichGlow', 28, 4, 30)
for k in range(16):
    a = k * math.pi / 8
    d = Vector((math.sin(a), math.cos(a), 0))
    big = k % 2 == 0
    feather(sun.gloss, disc + d * 1.9, d, (0, 0, 1), 1.15 if big else 0.72, 0.42 if big else 0.3, gold if big else brass, navy if big else 'ClothRed', 0.14)
for side in (-1, 1):
    wing = b.part('AsaE' if side < 0 else 'AsaD', 'Corpo', (side * 1.45, 8.55, -1.38))
    for layer, (count, l, w, z, colors) in enumerate(((8, 3.3, 0.72, -1.52, (gold, navy)), (6, 2.2, 0.62, -1.36, (lapis, gold)), (4, 1.35, 0.52, -1.2, ('ClothRed', gold)))):
        for k in range(count):
            t = k / (count - 1)
            a = math.radians(66 + 66 * t)
            d = Vector((side * math.sin(a), math.cos(a), -0.1))
            root = Vector((side * (1.45 + 0.35 * t), 8.6 - 1.15 * t, z))
            feather(wing.gloss, root, d, (0, 0, 1), l * (1 - 0.36 * t), w, colors[0], colors[1], 0.11)
            if layer == 0: feather(wing.gloss, root + Vector((0, 0, -0.07)), d, (0, 0, -1), l * (1 - 0.36 * t) * 0.98, w * 0.9, lapis if k % 2 else navy, gold, 0.06)
    wing.gloss.tube([(side * 1.6, 8.8, -1.25), (side * 2.8, 8.95, -1.3), (side * 4.2, 8.7, -1.4), (side * 5.0, 8.85, -1.5)], [0.24, 0.2, 0.14, 0.03], gold, 7, 11, 50)
    corpo.gloss.tube([(side * 1.4, 5.9, -0.7), (side * 1.55, 7.2, -1.3), (side * 1.5, 8.0, -1.35)], [0.12, 0.11, 0.1], brass, 6, 7, 50)

furia.ring(disc + Vector((0, 0, 0.12)), (0, 0, 1), 1.78, 0.1, 'Magic', 28, 4, 30)
for k in range(8):
    a = k * math.pi / 4
    if math.cos(a) < -0.72: continue
    d = Vector((math.sin(a), math.cos(a), 0))
    furia.fang(disc + d * 2.0 + Vector((0, 0, 0.1)), d, 0.13, 1.5, 'Magic', (0, 0, 0), 5, 'LichGlow')
for side in (-1, 1):
    for i in range(4): furia.box((side * (1.12 + 0.06 * i), 4.2 + i * 0.42, 0.78 - 0.05 * i), (0.09, 0.28, 0.06), 'LichGlow', (0, side * 42, side * 14), 0.02)
    furia.tube([(side * 0.42, 7.92, 0.86), (side * 0.82, 8.12, 0.86), (side * 1.05, 8.62, 0.62)], [0.1, 0.09, 0.0], 'Magic', 5, 7)

skirt = []
for r in range(9):
    t = r / 8
    y = 3.55 - 4.75 * t
    line = []
    for c in range(41):
        a = c * 2 * math.pi / 40
        pleat = 1 + (0.02 + 0.06 * t) * (1 if c % 2 else -1)
        ragged = 0.32 * math.sin(c * 2.7) + 0.22 * math.sin(c * 5.1) if r == 8 else 0
        line.append(Vector((math.sin(a) * (1.22 + 0.98 * t ** 0.85) * pleat, y + ragged, math.cos(a) * (1.12 + 0.98 * t ** 0.85) * pleat)))
    skirt.append(line)
cloth(manto, skirt, lambda t, u, r, c: linen if c % 2 else 'Paper', 0.07, 30, lambda p: Vector((p.x, 0, p.z)), 'StoneDust')
cape = []
for r in range(10):
    t = r / 9
    line = []
    for c in range(33):
        u = c / 32
        a = math.radians(48 + 264 * u)
        fold = 0.18 * t * math.sin(u * math.pi * 13)
        ragged = 0.42 * math.sin(c * 1.9) + 0.26 * math.sin(c * 4.3) if r == 9 else 0
        line.append(Vector((math.sin(a) * (1.42 + 1.22 * t ** 0.9 + fold), 3.72 - 5.05 * t + ragged, math.cos(a) * (1.32 + 1.22 * t ** 0.9 + fold))))
    cape.append(line)
cloth(manto, cape, lambda t, u, r, c: gold if c in (0, 31) or r == 7 else night if (c // 2) % 2 else purple, 0.1, 32, lambda p: Vector((p.x, 0, p.z)), night)
manto.gloss.tube([Vector((math.sin(a) * 1.36, 3.5 - 0.1 * math.cos(a), math.cos(a) * 1.26)) for a in np.linspace(0, 2 * math.pi, 25)], 0.2, gold, 7, 0, 40, caps=(False, False))
for k in range(12):
    a = k * math.pi / 6 + 0.26
    manto.gloss.ball((math.sin(a) * 1.54, 3.5 - 0.1 * math.cos(a), math.cos(a) * 1.44), (0.12, 0.16, 0.1), lapis if k % 2 else 'ClothRed', (0, math.degrees(a), 0), 1, 30)
scarab = Vector((0, 3.38, 1.5))
manto.gloss.ball(scarab, (0.4, 0.5, 0.2), lapis, detail=2, crease=40)
manto.gloss.box(scarab + Vector((0, 0.02, 0.2)), (0.05, 0.75, 0.06), gold, bevel=0.01)
for side in (-1, 1):
    for k in range(3): feather(manto.gloss, scarab + Vector((side * 0.32, 0.1 - 0.12 * k, -0.02)), (side, 0.55 - 0.4 * k, 0), (0, 0, 1), 0.95 - 0.12 * k, 0.26, gold, 'ClothRed', 0.07)
manto.glow.ball(scarab + Vector((0, 0.52, 0.06)), 0.17, 'LichGlow', detail=1, crease=0)
sash = [Vector((0, 3.1 - 4.3 * t, 1.42 + 0.92 * t ** 0.85 + 0.06 * math.sin(t * 7))) for t in np.linspace(0, 1, 13)]
manto.ribbon(sash, [0.95, 1.1, 1.25], lambda t, k: gold if int(t * 12) % 4 == 0 else purple, (0, 0.1, 1), 0.1, 0, 25)
for i, t in enumerate((0.18, 0.36, 0.54, 0.72)):
    p = Vector((0, 3.1 - 4.3 * t, 1.56 + 0.92 * t ** 0.85))
    if i % 2 == 0:
        manto.gloss.ring(p + Vector((0, 0.2, 0)), (0, 0.2, 1), (0.13, 0.19), 0.045, gold, 12, 4)
        manto.gloss.box(p + Vector((0, -0.18, 0.03)), (0.09, 0.42, 0.07), gold, (-12, 0, 0), 0.02)
        manto.gloss.box(p + Vector((0, -0.05, 0.02)), (0.4, 0.09, 0.07), gold, (-12, 0, 0), 0.02)
    else:
        manto.gloss.ball(p, (0.32, 0.15, 0.06), gold, (-12, 0, 0), 2, 40)
        manto.glow.ball(p + Vector((0, 0, 0.05)), (0.12, 0.12, 0.05), 'LichGlow', detail=1)
for i in range(5): furia.box((0, 2.35 - i * 0.78, 1.74 + 0.17 * i), (0.7, 0.07, 0.06), 'Magic', (-12, 0, 0), 0.02)

manto.lathe([(1.6, -0.12), (1.6, 0.05), (0.0, 0.3)], 'Black', 18, 40)
alma = b.part('Alma', 'Manto', (0, 0.2, 0))
for k in range(9):
    a = k * 2 * math.pi / 9
    r = 1.15 if k % 3 else 0.35
    root = Vector((math.sin(a) * r, 0.25, math.cos(a) * r))
    l = 2.0 + 0.45 * math.sin(k * 2.3)
    curl = Vector((math.cos(a) * 0.4, 0, -math.sin(a) * 0.4)) * (1 if k % 2 else -1)
    alma.glow.tube([root, root + Vector((0, -l * 0.35, 0)) + curl * 0.6, root + Vector((0, -l * 0.7, 0)) - curl * 0.3, root + Vector((0, -l, 0)) + curl], [0.34, 0.3, 0.17, 0.0], lambda t, s: 'LichGlow' if t < 0.4 else 'Magic' if k % 2 else 'LichGlow', 6, 11, 60)
for i in range(7):
    a = i / 7 * 2 * math.pi + 0.3
    wrap = b.part('Faixa%d' % i, 'Manto', (math.sin(a) * 2.2, 3.4 - 4.2, math.cos(a) * 2.2), (0, math.degrees(a), 0), True)
    l = 1.5 + 0.5 * math.sin(i * 2.1)
    path = [Vector((0.09 * math.sin(t * 6 + i), 0.12 - l * t, 0.08 + 0.12 * math.sin(t * 5 + i * 1.3))) for t in np.linspace(0, 1, 9)]
    wrap.ribbon(path, [0.52, 0.5, 0.42, 0.16], ('Bone', linen, 'Paper')[i % 3], (0, 0, 1), 0.07, 0, 25)
    wrap.ribbon([p + Vector((0.16, 0.1, -0.1)) for p in path[:7]], [0.3, 0.3, 0.12], linen if i % 2 else 'StoneDust', (0.3, 0, 1), 0.06, 0, 25)
    if i % 2 == 0: wrap.gloss.lathe([(0.0, -0.13), (0.13, -0.05), (0.13, 0.06), (0.0, 0.15)], gold, 8, 30, Matrix.Translation(path[-1]))

mask = Sdf(0.055)
mask.ball((0, 7.78, 0.12), (0.7, 0.92, 0.74))
mask.ball((0, 7.16, 0.42), (0.34, 0.24, 0.32), k=0.16)
mask.cap((0, 8.0, 0.82), (0, 7.62, 1.0), 0.09, 0.13, k=0.1)
mask.cap((0.14, 8.16, 0.8), (0.56, 8.12, 0.58), 0.09, 0.07, k=0.09, sym=True)
mask.ball((0.46, 7.56, 0.6), (0.2, 0.17, 0.16), k=0.12, sym=True)
mask.cap((-0.2, 7.33, 0.8), (0.2, 7.33, 0.8), 0.075, k=0.07)
mask.ball((0.3, 7.92, 0.84), (0.21, 0.11, 0.22), op='-', k=0.04, sym=True)
mask.cap((-0.2, 7.33, 0.95), (0.2, 7.33, 0.95), 0.03, op='-', k=0.03)
mask.add(lambda p: 0.14 - p[..., 0] + 0.32 * np.maximum(0, p[..., 1] - 7.72) - 0.09 * np.abs(((p[..., 1] * 3.1) % 1.0) - 0.5) * 2 + np.where(p[..., 1] > 8.2, 3, 0) + np.where(p[..., 2] < 0.05, 3, 0), (0.0, 6.7, -0.1), (1.0, 8.3, 1.4), op='-', k=0.02)
cabeca.gloss.sculpt(mask, 1500, gold, [(lambda p: np.where(p[:, 2] > 0.3, np.sqrt(((np.abs(p[:, 0]) - 0.31) / 0.27) ** 2 + ((p[:, 1] - 7.92) / 0.14) ** 2) - 1, 3.0), navy), (lambda p: np.where((p[:, 2] > 0.3) & (np.abs(p[:, 0]) > 0.42), np.abs(p[:, 1] - 7.94 + 0.1 * (np.abs(p[:, 0]) - 0.42)) - 0.055, 3.0), navy), (lambda p: np.where(p[:, 2] > 0.55, np.sqrt((p[:, 0] / 0.27) ** 2 + ((p[:, 1] - 7.33) / 0.085) ** 2) - 1, 3.0), brass)], 60)
cabeca.put(skull(), place((0.04, 7.16, 0.12), (0, 6, 0), (1.18, 1.32, 1.08)))
crack = [(-0.02, 8.12, 0.86), (0.08, 8.3, 0.74), (0.0, 8.44, 0.64), (0.12, 8.6, 0.48)]
cabeca.tube(crack, [0.02, 0.035, 0.03, 0.01], 'Black', 4, 0, 60)

nemes = Sdf(0.075)
nemes.ball((0, 8.2, -0.12), (0.98, 0.78, 0.9))
nemes.ball((0.98, 7.78, -0.18), (0.44, 0.92, 0.42), k=0.35, sym=True)
nemes.cap((0.92, 7.3, 0.22), (0.78, 6.2, 0.92), 0.32, 0.3, k=0.25, sym=True)
nemes.cap((0, 7.9, -0.75), (0, 6.5, -0.95), 0.5, 0.3, k=0.35)
nemes.ball((0, 7.72, 0.62), (0.72, 0.78, 0.74), op='-', k=0.08)
cabeca.gloss.sculpt(nemes, 4200, gold, [(lambda p: np.sin((p[:, 1] + 0.32 * np.abs(p[:, 0]) - 0.12 * p[:, 2]) * 10.5), navy), (lambda p: np.where(p[:, 2] > 0.3, np.abs(p[:, 1] - 8.42 + 0.1 * p[:, 0] ** 2) - 0.1 + np.where(np.abs(p[:, 0]) > 0.86, 3, 0), 3.0), gold)], 60, True)
for side in (-1, 1): cabeca.gloss.rod((side * 0.78, 6.02, 0.98), (side * 0.77, 5.84, 1.08), 0.29, 0.26, gold, 10, 0.03)
snake = [(0, 8.42, 0.78), (0, 8.62, 1.12), (0, 8.95, 0.98), (0, 9.32, 1.0), (0, 9.5, 1.28)]
cabeca.gloss.tube(snake, [0.1, 0.16, 0.3, 0.2, 0.05], lambda t, k: lapis if 0.35 < t < 0.6 and k in (1, 2) else gold, 8, 13, 50, 0.5)
for side in (-1, 1): cabeca.glow.ball((side * 0.09, 9.49, 1.2), 0.055, 'Red', detail=1)
cabeca.gloss.ring((0, 8.5, -0.05), (0, 1, 0.08), (0.98, 0.9), 0.1, gold, 24, 6)
beard = [(0, 7.0, 0.78), (0, 6.5, 0.98), (0, 5.98, 1.12), (0, 5.62, 1.36)]
cabeca.gloss.tube(beard, [0.17, 0.19, 0.21, 0.13], lambda t, k: gold if int(t * 11) % 2 else navy, 8, 12, 40, 0.8)

olhos.ball((-0.3, 7.92, 0.7), (0.17, 0.085, 0.09), 'LichGlow', (0, -14, 0), 2)
olhos.ball((0.3, 7.76, 0.52), (0.2, 0.2, 0.16), 'LichGlow', detail=2)
olhos.ball((0.31, 7.76, 0.67), (0.08, 0.09, 0.05), 'White', detail=1)
olhos.tube([(0.36, 7.82, 0.62), (0.62, 8.02, 0.66), (0.78, 8.42, 0.5)], [0.09, 0.07, 0.0], 'LichGlow', 5, 7, 50)
for x in (-0.09, 0.09): olhos.ball((x, 9.49, 1.21), 0.05, 'Red', detail=1)

for i, x in enumerate((-1, 1)):
    name = 'BracoE' if i == 0 else 'BracoD'
    arm = b.part(name, 'Corpo', (x * 2.0, 6.0, 0), local=True)
    elbow, wrist = Vector((0, -2.2, 0.2)), Vector((0, -4.2, 0.5))
    a = Sdf(0.09)
    a.ball((0, 0, 0), (0.52, 0.48, 0.52))
    a.cap((0, -0.2, 0), elbow, 0.4, 0.3, k=0.15)
    a.ball(elbow, 0.34, k=0.1)
    arm.sculpt(a, 360, linen, [(lambda p: np.sin(p[:, 1] * 11 + p[:, 0] * 3) + 0.6, 'StoneDust')], 60)
    for off in (-0.13, 0.13): arm.tube([elbow + Vector((off, -0.1, 0)), elbow.lerp(wrist, 0.5) + Vector((off * 1.5, 0, 0)), wrist + Vector((off * 0.8, 0, 0))], [0.13, 0.095, 0.12], 'Bone', 6, 7, 60)
    for k in range(4):
        t = 0.12 + 0.2 * k
        q = elbow.lerp(wrist, t)
        arm.ribbon([q + Vector((math.cos(w) * 0.3, 0.12 * math.sin(w + k), math.sin(w) * 0.24)) for w in np.linspace(0, 2 * math.pi, 11)], 0.2, ('Bone', 'Paper', linen)[k % 3], lambda p, q=q: p - q, 0.06)
    tail_ = elbow.lerp(wrist, 0.45) + Vector((0, 0, -0.24))
    arm.ribbon([tail_, tail_ + Vector((0.06, -0.62, -0.26)), tail_ + Vector((-0.05, -1.2, -0.16)), tail_ + Vector((0.08, -1.7, -0.3))], [0.3, 0.3, 0.1], linen, (0, 0, -1), 0.06, 8)
    arm.gloss.lathe([(0.34, 0), (0.42, 0.08), (0.4, 0.5), (0.47, 0.72), (0.38, 0.76)], lambda r, k: gold if r != 1 else lapis if k % 2 else navy, 12, 30, Matrix.Translation(wrist + Vector((0, 0.12, -0.02))) @ turn((8, 0, 0)))
    arm.glow.ball(wrist + Vector((0, 0.46, 0.42)), (0.13, 0.17, 0.08), 'LichGlow', detail=1, crease=0)
    arm.ball(wrist + Vector((0, -0.34, 0.06)), (0.3, 0.32, 0.2), 'Bone', detail=2)
    for f in range(4):
        fx = -0.24 + 0.16 * f
        knuckle, mid, tip = wrist + Vector((fx, -0.58, 0.12)), wrist + Vector((fx * 1.25, -0.92, 0.3)), wrist + Vector((fx * 1.2, -1.2, 0.26 + 0.06 * (f % 2)))
        arm.tube([knuckle, mid, tip], [0.085, 0.075, 0.06], 'Bone', 5, 5, 50)
        arm.gloss.fang(tip, (0, -1, 0.12), 0.075, 0.42, gold, (0, 0, 0.12), 5)
        if f in (1, 2): arm.gloss.ring(knuckle.lerp(mid, 0.45), mid - knuckle, 0.09, 0.035, gold, 8, 4)
    thumb = wrist + Vector((-x * 0.28, -0.35, 0.12))
    arm.tube([thumb, thumb + Vector((-x * 0.2, -0.28, 0.16)), thumb + Vector((-x * 0.16, -0.55, 0.3))], [0.09, 0.08, 0.05], 'Bone', 5, 5, 50)
    for r in range(3):
        grid = []
        for t in np.linspace(0, 1, 5):
            lift = 0.62 - 0.4 * r
            line = []
            for w in np.linspace(-1.25, 1.25, 9):
                reach = 0.55 + 0.62 * t + 0.13 * r
                line.append(Vector((x * (0.05 + reach * math.cos(w * 0.55) * 0.95), lift - 0.62 * t * t - 0.16 * r + 0.18 * math.cos(w), math.sin(w) * (0.72 + 0.1 * r + 0.12 * t))))
            grid.append(line)
        cloth(arm.gloss, grid, lambda t, u, q, c, r=r: gold if q in (0, 3) or r == 0 and q == 1 else lapis if c % 2 else navy, 0.09, 30, lambda p: Vector((x, 1.2, 0)), brass)
    arm.gloss.ball((x * 0.42, 0.72, 0), (0.42, 0.3, 0.42), gold, detail=2, crease=40)
    arm.glow.ball((x * 0.52, 0.95, 0.0), (0.2, 0.16, 0.2), 'LichGlow' if x < 0 else 'Magic', detail=1, crease=0)
    arm.gloss.tube([(x * 0.5, 0.75, -0.25), (x * 1.15, 1.35, -0.35), (x * 1.45, 2.1, -0.2)], [0.2, 0.14, 0.0], gold, 6, 8, 50)

magic = b.part('Magia', 'BracoD', (0, 0, 0), local=True)
magic.ball((0, -4.75, 0.72), 0.3, 'LichGlow', detail=2)
for k in range(5):
    a = k * 2 * math.pi / 5
    root = Vector((math.cos(a) * 0.2, -4.65, 0.72 + math.sin(a) * 0.2))
    magic.tube([root, root + Vector((math.cos(a) * 0.3, 0.3, math.sin(a) * 0.3)), root + Vector((math.cos(a + 0.8) * 0.26, 0.85, math.sin(a + 0.8) * 0.26))], [0.13, 0.1, 0.0], 'LichGlow' if k % 2 else 'Magic', 5, 6, 50)

staff = b.part('Cajado', 'BracoE', (0, -4.4, 0.6), local=True)
staff.gloss.tube([(0, -3.5, 0), (0, 5.3, 0)], [0.13, 0.13], 'Black', 8, 0, 40)
for k in range(8): staff.gloss.lathe([(0.17, -0.12), (0.2, -0.06), (0.2, 0.06), (0.17, 0.12)], gold if k % 2 else lapis, 10, 30, Matrix.Translation((0, -2.9 + k * 1.12, 0)))
staff.gloss.tube([(math.cos(t * 9) * 0.2, 0.9 + t * 1.55, math.sin(t * 9) * 0.2) for t in np.linspace(0, 2.7, 34)], [0.1, 0.1, 0.09, 0.05], gold, 6, 0, 50)
staff.gloss.cone((0, -3.4, 0), (0, -1, 0), 0.17, 0.85, gold, 7)
staff.gloss.lathe([(0.16, 5.0), (0.34, 5.2), (0.38, 5.38), (0.22, 5.52)], lambda i, k: gold if i != 1 else navy, 12, 30)
staff.gloss.ring((0, 6.35, 0), (0, 0, 1), (0.95, 1.05), 0.14, gold, 26, 6, 45)
for side in (-1, 1):
    staff.gloss.tube([(side * 0.42, 5.4, 0), (side * 1.25, 5.75, 0), (side * 1.62, 6.6, 0), (side * 1.35, 7.5, 0)], [0.17, 0.2, 0.14, 0.0], gold, 7, 11, 50)
    for k in range(3): feather(staff.gloss, (side * (0.32 + 0.1 * k), 5.38 - 0.16 * k, 0), (side, 0.18 - 0.34 * k, 0), (0, 0, 1), 1.05 - 0.14 * k, 0.26, gold, lapis, 0.09)
feather(staff.gloss, (0, 7.38, 0), (0, 1, 0), (0, 0, 1), 0.85, 0.4, gold, 'ClothRed', 0.12)
orb = b.part('Orbe', 'Cajado', (0, 6.35, 0), local=True)
orb.ball((0, 0, 0), 0.56, 'LichGlow', detail=2)
orb.ball((0, 0, 0.06), 0.36, 'White', detail=1)
for k in range(5):
    a = k * 2 * math.pi / 5
    orb.crystal((math.cos(a) * 0.76, -0.1 + 0.16 * (k % 2), math.sin(a) * 0.76), (0, 1, 0), 0.075, 0.3, ['LichGlow', 'Crystal', 'LichGlow'], 'White', 5, 0.1)

b.save()
if argument() != 'rapido':
    lift = {'Corpo': (0, 2.2, 0)}
    calm = ('Furia',)
    idle = {'BracoE': (-22, 0, -8), 'BracoD': (-8, 0, 8)}
    b.pose(idle, lift)
    b.photo('base', zoom=1.25, hide=calm)
    b.photo('rosto', (0, 35), 4, 640, focus=(0, 9.8, 0.4), reach=2.7, hide=calm)
    b.photo('baixo', (20,), -16, 640, 1.3, focus=(0, 3.2, 0), reach=4.2, hide=calm)
    b.pose({'BracoE': (-55, 0, -72), 'BracoD': (-55, 0, 72), 'Corpo': (-12, 0, 0), 'Cabeca': (-25, 0, 0)}, lift)
    b.photo('furia', (15,), 6, 640, 1.2)
    b.pose({'BracoE': (-80, 0, -4), 'BracoD': (22, 0, 20), 'Cajado': (70, 0, 0), 'Corpo': (6, 0, 0)}, lift)
    b.photo('maldicao', (40, 90), 6, 640, 1.2, hide=calm)
