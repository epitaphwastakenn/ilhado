from CHEFOES_escultor import *

b = Boss('escorpiao_imperador')
rng = random.Random(55)
shell, ridge, soft, gold, dim = 'CharLens', 'SlateDark', 'ScorpionAmber', 'Gold', 'BrassDark'

corpo = b.part('Corpo', None, (0, 0, 0))
furia = b.part('Furia', 'Corpo', (0, 0, 0))
olhos = b.part('Olhos', 'Corpo', (0, 0, 0))

belly = Sdf(0.2)
belly.ball((0, 2.75, 3.0), (2.35, 1.05, 2.4))
belly.ball((0, 2.85, -1.6), (2.45, 1.15, 4.3), k=0.6)
belly.ball((0, 3.35, -5.2), (1.35, 0.95, 1.35), k=0.5)
for z in (2.3, 0.8, -0.7, -2.2): belly.ball((2.05, 2.75, z), (0.62, 0.55, 0.5), k=0.2, sym=True)
corpo.sculpt(belly, 700, soft, [(lambda p: p[:, 1] - 2.15, 'ScorpionDark')], 180, True)

plates = [(1.75, -0.35, 2.75, 1.62), (0.2, -1.75, 2.9, 1.72), (-1.2, -3.0, 2.8, 1.66), (-2.45, -4.15, 2.55, 1.5), (-3.65, -5.2, 2.18, 1.28), (-4.75, -6.15, 1.72, 1.02)]
bases = [2.75, 2.8, 2.86, 2.95, 3.05, 3.15]


def arch(z, wide, high, y, reach=100, count=15, keel=0.14):
    line = []
    for a in np.linspace(-reach, reach, count):
        r = math.radians(a)
        bump = 1 + keel * max(0, 1 - abs(a) / 13) + keel * 0.7 * max(0, 1 - abs(abs(a) - 48) / 13)
        line.append(Vector((math.sin(r) * wide * bump, y + math.cos(r) * high * bump, z)))
    return line


for i, ((front, rear, wide, high), y) in enumerate(zip(plates, bases)):
    grid = []
    for t, w, h in ((0.0, 0.9, 0.86), (0.35, 0.985, 0.97), (0.72, 1.03, 1.03), (0.86, 1.06, 1.07), (1.0, 1.07, 1.09)): grid.append(arch(front + (rear - front) * t, wide * w, high * h, y))
    cloth(corpo.gloss, grid, lambda t, u, r, c: gold if r == 3 else ridge if c in (3, 6, 7, 10) else shell, 0.17, 24, lambda p, z=(front + rear) / 2, y=y: p - Vector((0, y, z)), dim)
    for a in (-48, 48): corpo.gloss.fang((math.sin(math.radians(a)) * wide * 1.1, y + math.cos(math.radians(a)) * high * 1.1, rear + 0.35), (math.sin(math.radians(a)) * 0.6, 0.6, -0.85), 0.24, 0.95 - 0.06 * i, gold, (0, 0.1, 0), 6)
    corpo.gloss.fang((0, y + high * 1.16, rear + 0.4), (0, 0.8, -0.8), 0.28, 1.15 - 0.07 * i, gold, (0, 0.18, 0), 6)
    line = arch(rear + 0.03, wide * 1.02, high * 1.02, y, 92, 13, 0.1)
    furia.tube([p + Vector((0, 0, -0.1)) for p in line], 0.13, 'Fire', 5)

h = Sdf(0.14)
h.ball((0, 3.35, 3.35), (2.55, 1.05, 2.35))
h.ball((1.35, 3.25, 4.55), (1.25, 0.82, 1.15), k=0.4, sym=True)
h.ball((0, 4.05, 3.15), (0.85, 0.72, 1.35), k=0.35)
h.cap((0.55, 4.2, 4.2), (2.05, 3.75, 4.4), 0.24, 0.2, k=0.2, sym=True)
h.ball((0, 3.2, 5.95), (0.55, 0.62, 0.75), op='-', k=0.2)
h.cut((0, 2.55, 0), (0, -1, 0), 0.1)
corpo.gloss.sculpt(h, 1300, shell, [(lambda p: 3.02 - p[:, 1] + 0.0 * p[:, 0] if False else p[:, 1] - 2.95, dim), (lambda p: np.abs(np.abs(p[:, 0]) - 1.15 - 0.22 * (p[:, 2] - 3.2)) - 0.11 + np.where(p[:, 1] < 3.3, 3, 0), gold), (lambda p: np.sqrt((p[:, 0] / 0.42) ** 2 + ((p[:, 2] - 3.0) / 1.15) ** 2) - 1 + np.where(p[:, 1] < 4.0, 3, 0), ridge)], 60, True)

for side in (-1, 1):
    corpo.gloss.ball((side * 0.52, 4.62, 3.95), (0.42, 0.4, 0.42), shell, detail=2)
    olhos.ball((side * 0.56, 4.66, 4.14), (0.3, 0.27, 0.27), 'Red', detail=2)
    olhos.ball((side * 0.58, 4.7, 4.36), (0.09, 0.15, 0.07), 'Flash', detail=1)
    corpo.gloss.tube([(side * 0.1, 4.82, 4.35), (side * 0.6, 5.08, 4.2), (side * 1.05, 5.02, 3.75)], [0.12, 0.2, 0.08], gold, 6, 7, 50)
    for e in range(3): olhos.ball((side * (1.5 + e * 0.32), 3.86 - e * 0.14, 5.02 - e * 0.34), 0.19 - e * 0.02, 'Red', detail=1)
    jaw = Sdf(0.08)
    jaw.ball((side * 0.62, 2.95, 5.55), (0.5, 0.5, 0.72))
    jaw.tube([(side * 0.72, 2.95, 6.0), (side * 0.78, 2.82, 6.6), (side * 0.36, 2.62, 7.0)], [0.34, 0.24, 0.05], count=6, k=0.12)
    jaw.tube([(side * 0.42, 2.85, 6.0), (side * 0.28, 2.72, 6.45), (side * 0.2, 2.58, 6.75)], [0.2, 0.14, 0.04], count=5, k=0.08)
    corpo.gloss.sculpt(jaw, 260, soft, [(lambda p: 6.28 - p[:, 2], 'Black')], 60)
    for i in range(3): corpo.fang((side * 0.5, 2.8 - 0.0 * i, 6.2 + i * 0.2), (-side * 0.7, -0.3, 0.3), 0.06, 0.24, 'Bone', (0, 0, 0), 4)
    corpo.gloss.fang((side * 2.2, 3.4, 4.6), (side * 1, 0.25, 0.6), 0.3, 1.1, gold, (0, 0.2, 0.1), 7)
    corpo.gloss.fang((side * 2.45, 3.3, 3.6), (side * 1, 0.3, 0.1), 0.28, 1.0, gold, (0, 0.2, 0), 7)

crest = Vector((0, 4.05, 2.35))
for i in range(-4, 5):
    a = math.radians(i * 19)
    l = 3.3 - 0.24 * abs(i) ** 1.25
    root = crest + Vector((math.sin(a) * 1.15, math.cos(a) * 0.42 - 0.15 * abs(i) * 0.4, 0))
    d = Vector((math.sin(a) * 1.05, math.cos(a), -0.42)).normalized()
    side = d.cross(Vector((0, 0, 1))).normalized()
    w = 0.44 - 0.02 * abs(i)
    outline = [root - side * w * 0.55, root + side * w * 0.55, root + d * l * 0.45 + side * w, root + d * l * 0.72 + side * w * 0.72, root + d * l, root + d * l * 0.72 - side * w * 0.72, root + d * l * 0.45 - side * w]
    corpo.gloss.slab(outline, Vector((0, 0.42, 1)), 0.2, gold if i % 2 == 0 else 'Brass', 0.07, 0, dim)
    corpo.gloss.slab([root.lerp(p, 0.8) + Vector((0, 0.04, 0.1)) for p in outline], Vector((0, 0.42, 1)), 0.14, 'ClothNavy' if i % 2 == 0 else 'RoofBlue', 0.04)
    corpo.glow.ball(root + d * l * 0.52 + Vector((0, 0.06, 0.2)), (0.17, 0.26, 0.12), 'Red' if i % 2 == 0 else 'Xp', (0, 0, -math.degrees(a)), 1, 0)
    furia.box(root + d * l * 0.52 + Vector((0, 0.1, 0.26)), (0.12, l * 0.62, 0.06), 'Fire', (-22, 0, -math.degrees(a)), 0.02)
corpo.gloss.tube([crest + Vector((math.sin(a) * 1.5, math.cos(a) * 0.62 - 0.1, 0.12)) for a in np.linspace(-1.75, 1.75, 17)], 0.24, gold, 7, 0, 50)
for k in range(9):
    a = -1.6 + k * 0.4
    corpo.gloss.ball(crest + Vector((math.sin(a) * 1.5, math.cos(a) * 0.62 - 0.02, 0.34)), 0.13, 'Coin', detail=1)
cobra = [Vector((0, 4.75, 2.9)), Vector((0, 5.15, 3.35)), Vector((0, 5.55, 3.2)), Vector((0, 5.95, 3.28)), Vector((0, 6.1, 3.62))]
corpo.gloss.tube(cobra, [0.13, 0.2, 0.3, 0.2, 0.08], gold, 7, 11, 50, 0.6)
for side in (-1, 1): corpo.glow.ball((side * 0.1, 6.1, 3.52), 0.055, 'Red', detail=1)
for side in (-1, 1): furia.tube([(side * 0.9, 4.15, 4.9), (side * 1.45, 4.12, 3.9), (side * 1.75, 3.98, 2.9), (side * 1.9, 3.75, 2.0)], [0.05, 0.1, 0.1, 0.05], 'Red', 5, 9)


def joint(geo, p, r, color=soft): geo.gloss.ball(p, r, color, detail=1, crease=180)


hips = (2.3, 0.8, -0.7, -2.2)
splay = (1.6, 0.5, -0.6, -1.7)
for s in range(2):
    x = -1 if s == 0 else 1
    for i in range(4):
        leg = b.part('Perna%d' % (s * 4 + i), 'Corpo', (x * 2.2, 2.85, hips[i]), local=True)
        knee, ankle, foot = Vector((x * 3.1, 2.1, splay[i] * 0.5)), Vector((x * 4.75, -0.75, splay[i] * 0.82)), Vector((x * 5.6, -2.8, splay[i]))
        joint(leg, (0, 0, 0), 0.58)
        leg.gloss.tube([(x * 0.1, 0, 0), Vector((x * 1.2, 0.95, splay[i] * 0.2)), Vector((x * 2.3, 1.72, splay[i] * 0.38)), knee], [0.44, 0.66, 0.6, 0.42], lambda t, k: gold if t > 0.86 else shell, 8, 9, 45, 0.72)
        joint(leg, knee, 0.47)
        leg.gloss.tube([knee, knee.lerp(ankle, 0.4) + Vector((x * 0.16, 0.1, 0)), ankle], [0.42, 0.54, 0.34], lambda t, k: gold if 0.1 < t < 0.24 else shell, 8, 9, 45, 0.74)
        joint(leg, ankle, 0.35)
        leg.gloss.tube([ankle, ankle.lerp(foot, 0.5) + Vector((x * 0.1, 0, 0)), foot], [0.32, 0.26, 0.03], lambda t, k: shell if t < 0.55 else gold, 7, 7, 45)
        for t, l in ((0.35, 0.55), (0.62, 0.65), (0.85, 0.5)): leg.gloss.fang(Vector((0, 0, 0)).lerp(knee, t) + Vector((-x * 0.26, 0.5, 0)), (-x * 0.5, 1, 0), 0.13, l, ridge, (0, 0, 0), 5)
        for t in (0.3, 0.55, 0.8): leg.gloss.fang(knee.lerp(ankle, t) + Vector((x * 0.38, 0.16, 0)), (x, 0.5, 0), 0.1, 0.46, ridge, (0, 0, 0), 5)
        leg.gloss.fang(knee + Vector((x * 0.05, 0.3, 0)), (x * 0.25, 1, 0), 0.2, 0.75, gold, (0, 0, 0), 6)

for s in range(2):
    x = -1 if s == 0 else 1
    o = Vector((x * 2.0, 3.0, 4.6))
    claw = b.part('Garra%d' % s, 'Corpo', o, local=True)
    elbow, wrist = Vector((x * 1.9, 0.7, 2.3)), Vector((x * 1.35, 0.4, 4.35))
    joint(claw, (0, 0, 0), 0.68)
    claw.gloss.tube([(0, 0, 0), Vector((x * 1.05, 0.5, 1.05)), elbow], [0.56, 0.84, 0.66], lambda t, k: gold if t > 0.84 else shell, 9, 8, 45, 0.86)
    joint(claw, elbow, 0.7)
    claw.gloss.tube([elbow, elbow.lerp(wrist, 0.5) + Vector((x * 0.16, 0.05, 0)), wrist], [0.62, 0.88, 0.72], lambda t, k: gold if t < 0.16 else shell, 9, 8, 45)
    joint(claw, wrist, 0.7)
    for t, l in ((0.35, 0.7), (0.75, 0.8)): claw.gloss.fang(elbow.lerp(wrist, t) + Vector((x * 0.55, 0.55, 0)), (x * 0.7, 1, 0), 0.2, l, gold, (0, 0, -0.1), 6)
    c = Sdf(0.11)
    c.ball((x * 1.4, 0.4, 5.6), (1.28, 0.98, 1.6))
    c.ball((x * 1.75, 0.45, 5.9), (1.0, 0.85, 1.35), k=0.3)
    c.tube([(x * 1.95, 0.36, 6.6), (x * 2.2, 0.38, 7.9), (x * 1.9, 0.36, 8.9), (x * 1.25, 0.32, 9.6)], [0.62, 0.5, 0.33, 0.04], count=9, k=0.25)
    c.ball((x * 1.0, 0.4, 7.35), (0.42, 0.6, 0.6), op='-', k=0.15)
    claw.gloss.sculpt(c, 900, shell, [(lambda p: 8.55 - p[:, 2], gold), (lambda p, x=x: np.abs(p[:, 0] * x - 1.55 - 0.1 * np.sin(p[:, 2] * 2.0)) - 0.13 + np.where((p[:, 1] < 0.7) | (p[:, 2] > 7.4), 3, 0), gold), (lambda p: p[:, 1] + 0.05, dim)], 60)
    for t in range(6): claw.gloss.fang((x * (1.86 - 0.11 * max(0, t - 2)), 0.36, 7.25 + t * 0.34), (-x, 0, 0.15), 0.12, 0.38 - 0.03 * t, 'Bone', (0, 0, 0), 5)
    claw.gloss.ball((x * 1.55, 1.28, 5.7), (0.5, 0.22, 0.62), gold, (0, 0, -x * 8), 2, 40)
    claw.glow.ball((x * 1.56, 1.44, 5.7), (0.27, 0.17, 0.36), 'Red', (0, 0, -x * 8), 1, 0)
    for k in range(3): claw.gloss.fang((x * 2.55, 0.62, 4.9 + k * 0.72), (x, 0.55, -0.1), 0.19, 0.72, gold, (0, 0, 0), 6)
    finger = b.part('Pinca%d' % s, 'Garra%d' % s, (x * 0.85, 0.35, 7.0), local=True)
    f = Sdf(0.09)
    f.ball((x * 0.08, 0, 0), (0.46, 0.55, 0.5))
    f.tube([(x * 0.05, 0, 0.1), (-x * 0.22, 0.02, 1.05), (-x * 0.02, 0.0, 1.95), (x * 0.36, -0.02, 2.6)], [0.44, 0.38, 0.26, 0.04], count=9, k=0.15)
    finger.gloss.sculpt(f, 380, shell, [(lambda p: 1.62 - p[:, 2], gold)], 60)
    for t in range(5): finger.gloss.fang((x * (0.08 + 0.02 * t), 0.0, 0.55 + t * 0.34), (x, 0, 0.15), 0.1, 0.34 - 0.03 * t, 'Bone', (0, 0, 0), 5)

lengths = (3.0, 2.8, 2.6, 2.4, 2.2, 2.0, 1.8)
radii = (1.1, 1.0, 0.92, 0.84, 0.76, 0.68, 0.6)
parent, at = 'Corpo', (0, 3.8, -6.2)
rest = (-25, 5, 38, 72, 108, 140, 168)
for i, (l, r) in enumerate(zip(lengths, radii)):
    part = b.part('Cauda%d' % i, parent, at, local=True)
    joint(part, (0, 0.02, 0), r * 0.8)
    main = shell if i < 5 else gold
    profile = [(0.72, 0.03), (0.95, 0.14), (1.06, 0.4), (1.02, 0.68), (1.12, 0.84), (0.96, 0.95), (0.7, 1.0)]
    rings = []
    for w, t in profile:
        ring = []
        for k in range(12):
            a = (k + 0.5) * math.pi / 6
            keel = 1.12 if k in (1, 4, 7, 10) else 0.97
            ring.append(Vector((math.cos(a) * r * w * keel, l * t, math.sin(a) * r * w * keel * 0.94)))
        rings.append(ring)
    part.gloss.loft(rings, lambda q, k, main=main: gold if q == 4 else ridge if main == shell and k in (0, 3, 6, 9) else main, 24)
    for t, size in ((0.32, 0.8), (0.72, 1.0)): part.gloss.fang((0, l * t, -r * 0.92), (0, 0.45, -1), 0.17 * r + 0.08, (0.62 + 0.32 * r) * size, gold if main == shell else shell, (0, 0.15, 0), 6)
    for side in (-1, 1): part.gloss.fang((side * r * 0.86, l * 0.8, -r * 0.42), (side, 0.5, -0.5), 0.12 * r + 0.05, 0.5 * r + 0.15, gold if main == shell else shell, (0, 0.1, 0), 5)
    parent, at = 'Cauda%d' % i, (0, l, 0)

sting = b.part('Ferrao', parent, at, (35, 0, 0), local=True)
veneno = b.part('Veneno', 'Ferrao', (0, 0, 0), local=True)
joint(sting, (0, 0.02, 0), 0.5)
c = Sdf(0.08)
c.ball((0, 0.85, -0.06), (0.88, 0.9, 0.92))
c.cap((0, 1.45, -0.05), (0, 1.75, -0.1), 0.5, 0.36, k=0.3)
c.ball((0.72, 0.8, 0.2), (0.34, 0.5, 0.42), op='-', k=0.08, sym=True)
sting.gloss.sculpt(c, 520, gold, [(lambda p: np.sqrt(((np.abs(p[:, 0]) - 0.7) / 0.42) ** 2 + ((p[:, 1] - 0.8) / 0.58) ** 2 + ((p[:, 2] - 0.2) / 0.5) ** 2) - 1, 'Black'), (lambda p: np.abs(p[:, 1] - 1.42) - 0.09, dim)], 60, True)
for side in (-1, 1): veneno.ball((side * 0.5, 0.8, 0.18), (0.26, 0.42, 0.34), 'Poison', detail=2)
sting.gloss.tube([(0, 1.6, -0.08), (0, 2.0, -0.2), (0, 2.25, -0.1)], [0.36, 0.25, 0.16], shell, 8, 6, 50)
veneno.tube([(0, 2.18, -0.14), (0, 2.4, 0.0), (0, 2.68, 0.3)], [0.17, 0.12, 0.0], 'Poison', 7, 6, 50)
veneno.ball((0, 2.72, 0.42), (0.1, 0.1, 0.1), 'Goo', detail=1)
for i in range(4):
    a = i * math.pi / 2 + math.pi / 4
    sting.gloss.fang((math.cos(a) * 0.62, 1.2, math.sin(a) * 0.62 - 0.06), (math.cos(a), 0.7, math.sin(a)), 0.14, 0.6, shell, (0, 0.1, 0), 5)

duna = b.part('Duna', None, (-9, 0, 0), local=True, prop=True)
d = Sdf(0.3)
d.ball((0, -0.5, 0), (4.4, 1.5, 5.4))
for i in range(9):
    a = i * 2 * math.pi / 9
    d.ball((math.sin(a) * 3.0, 0.05 + 0.18 * (i % 3), math.cos(a) * 3.9), (1.15, 0.72, 1.15), k=0.5)
d.warp(lambda p, v: v + 0.09 * np.sin(p[..., 2] * 3.2 + np.sin(p[..., 0] * 1.3)))
d.cut((0, -0.3, 0), (0, -1, 0))
duna.sculpt(d, 620, 'DesertSand', [(lambda p: p[:, 1] - 0.28 - 0.12 * np.sin(p[:, 0] * 2 + p[:, 2]), 'DuneShadow'), (lambda p: 0.88 - p[:, 1], 'DuneLight')], 180)
for i in range(11):
    a = i * 2 * math.pi / 11 + 0.2
    duna.rock((math.sin(a) * 3.5, 0.32, math.cos(a) * 4.4), (0.95, 0.75, 0.85), i, 'Sandstone' if i % 2 else 'SandstoneDark', (i * 23, i * 61, 10), 6, 0.07)

tornado = b.part('Tornado', None, (9, 0, 0), local=True, prop=True)
for k in range(7):
    start, turns = k * 2 * math.pi / 7, 1.25
    path, wide = [], []
    for t in np.linspace(0, 1, 23):
        y = 0.1 + 9.8 * t
        r = 0.55 + 3.7 * t ** 1.35 + 0.16 * math.sin(t * 9 + k)
        a = start - t * turns * 2 * math.pi
        path.append(Vector((math.sin(a) * r, y, math.cos(a) * r)))
        wide.append(0.35 + 1.25 * t)
    tornado.ribbon(path, wide, ('DesertSand', 'DuneLight', 'DesertSandDark', 'Sandstone')[k % 4], lambda p: (p.x, -1.2, p.z), 0.09, 0, 180)
for k in range(5):
    start = k * 2 * math.pi / 5 + 0.3
    path = []
    for t in np.linspace(0.04, 0.96, 17):
        r = 0.3 + 2.5 * t ** 1.3
        a = start - t * 2.6 * math.pi
        path.append(Vector((math.sin(a) * r, 0.1 + 9.6 * t, math.cos(a) * r)))
    tornado.ribbon(path, [0.3, 0.6, 0.95], 'SandstoneDark' if k % 2 else 'DuneShadow', lambda p: (p.x, -1.2, p.z), 0.08, 0, 180)
for i in range(18):
    a, y = i * 2.4, 0.8 + i * 0.5
    r = 1.1 + y * 0.42 + 0.5 * (i % 3)
    p = Vector((math.sin(a) * r, y, math.cos(a) * r))
    if i % 3 == 0: tornado.box(p, (0.9, 0.12, 0.2), 'PlankDark', (i * 37, i * 53, i * 20), 0.02)
    else: tornado.rock(p, (0.55, 0.45, 0.5), i, 'Sandstone' if i % 2 else 'SandstoneDark', (i * 37, i * 53, 0), 5, 0.04)

b.save()
if argument() != 'rapido':
    def tail(angles): return {'Cauda%d' % i: ((a - (angles[i - 1] if i else 0)), 0, 0) for i, a in enumerate(angles)}
    stay = ('Furia',)
    b.pose(tail(rest))
    b.photo('base', zoom=1.25, hide=stay)
    b.photo('rosto', (0, 35), 12, 640, focus=(0, 4.2, 4.6), reach=4.2, hide=stay)
    b.photo('pecas', (15,), props=True)
    b.pose(tail((-50, -26, 10, 52, 98, 144, 186)))
    b.photo('furia', (30,), 14, 640, 1.2)
    strike = tail((-14, 28, 62, 92, 112, 126, 138))
    b.pose({**strike, 'Corpo': (7, 0, 0), 'Garra0': (-8, 0, 0), 'Garra1': (-8, 0, 0), 'Pinca0': (0, 26, 0), 'Pinca1': (0, -26, 0)})
    b.photo('ferrao', (35, 90), 10, 640, 1.2, hide=stay)
    b.pose({**tail(rest), 'Garra0': (-24, -38, 0), 'Garra1': (-24, 38, 0), 'Pinca0': (0, 46, 0), 'Pinca1': (0, -46, 0)})
    b.photo('garra', (20,), 14, 640, 1.2, hide=stay)
