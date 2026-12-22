from CHEFOES_escultor import *

b = Boss('yeti_tita')
fur, shade, deep, skin, snow = 'YetiFur', tone['furShade'], tone['furDeep'], 'YetiSkin', 'Snow'
b.hot = {'Crystal': 'WaterShallow', 'Ice': 'SlimeLight', 'Frost': 'Goo', 'GhostBlue': 'SlimeLight', 'Xp': 'Goo'}
rng = random.Random(4)

quadril = b.part('Quadril', None, (0, 4.3, 0))
tronco = b.part('Tronco', 'Quadril', (0, 4.8, 0))
cabeca = b.part('Cabeca', 'Tronco', (0, 10.4, 1.4))
mandibula = b.part('Mandibula', 'Cabeca', (0, 11, 2.6))
bracoE = b.part('BracoEsquerdo', 'Tronco', (-4.7, 9.5, 0.4))
bracoD = b.part('BracoDireito', 'Tronco', (4.7, 9.5, 0.4))
anteE = b.part('AntebracoEsquerdo', 'BracoEsquerdo', (-5.7, 6, 1))
anteD = b.part('AntebracoDireito', 'BracoDireito', (5.7, 6, 1))
pernaE = b.part('PernaEsquerdo', 'Quadril', (-2.3, 4.2, 0))
pernaD = b.part('PernaDireito', 'Quadril', (2.3, 4.2, 0))
peE = b.part('PeEsquerdo', 'PernaEsquerdo', (-2.5, 0.4, 0.1))
peD = b.part('PeDireito', 'PernaDireito', (2.5, 0.4, 0.1))
bola = b.part('BolaNaMao', 'AntebracoDireito', (5.5, 1.5, 2.4))


def coat(target, source, spacing, length, width, colors, keep=None, flow=(0, -1, 0), seed=1, lift=0.35, bend=0.3, out=0.0):
    for p, n in surface(source, spacing, seed, keep):
        way = flow(p, n) if callable(flow) else Vector(flow)
        d = way - n * way.dot(n)
        if d.length < 0.15: d = way
        d = (d.normalized() + n * lift).normalized()
        size = rng.uniform(0.82, 1.2)
        pick = colors(p, n) if callable(colors) else colors
        main, tip = pick if isinstance(pick, tuple) else (pick, None)
        target.tuft(p - n * 0.12 + n * out, d, n, length * size, width * size, main, tip, bend, 0.34, 28)


def skinChest(p):
    x, y, z = p[:, 0], p[:, 1], p[:, 2]
    return np.where(z > 0.9, np.sqrt((x / (2.35 + 0.5 * np.clip((y - 7) / 3, 0, 1))) ** 2 + ((y - 7.75) / 2.35) ** 2) - 1, 3.0)


s = Sdf(0.2)
s.ball((0, 6.5, 0.35), (3.35, 2.4, 2.75))
s.ball((0, 8.6, 0.05), (4.15, 2.7, 3.0), k=0.8)
s.ball((0, 10.35, -1.0), (3.5, 1.9, 2.3), k=0.9)
s.ball((3.7, 9.8, -0.1), (1.9, 1.75, 1.9), k=0.9, sym=True)
s.ball((1.45, 8.85, 2.35), (1.6, 1.25, 0.95), rot=(0, 0, -8), k=0.3, sym=True)
for y, w in ((7.35, 0.85), (6.55, 0.82), (5.8, 0.75)): s.ball((0.82, y, 2.72), (w, 0.46, 0.5), k=0.22, sym=True)
body = Geo().sculpt(s, 2300, fur, [(lambda p: p[:, 1] - 5.9 - 0.4 * p[:, 2], shade), (skinChest, skin)], 180, True)
tronco.put(body)
for side in (-1, 1): tronco.tube([(side * 1.55, 9.2, 3.28), (side * 0.6, 8.5, 3.38), (side * 0.15, 7.9, 3.3)] if side > 0 else [(-2.2, 9.6, 2.85), (-1.5, 8.9, 3.36), (-0.95, 8.1, 3.2)], [0.03, 0.1, 0.03], deep if side > 0 else 'Meat', 5, 7)


def mantle(p, n):
    return snow if p.y > 9.9 else fur if p.y > 7.9 else shade


def chestFree(p, n):
    if p.y < 4.9: return False
    return skinChest(np.array([p[:]]))[0] > 0.14


def torsoFlow(p, n):
    return Vector((p.x * 0.12, -1, -0.25 if p.z < 1 else 0.05))


coat(tronco, body, 1.12, 2.25, 1.42, mantle, chestFree, torsoFlow, 3, 0.26, 0.3)
for i in range(17):
    a = math.radians(-80 + i * 10)
    edge = Vector((math.sin(a) * 2.75, 9.55 + math.cos(a) * 0.75, 2.35 + math.cos(a) * 0.5))
    tronco.tuft(edge, (math.sin(a) * 0.35, -1, 0.42), (0, 0.35, 1), rng.uniform(1.5, 2.05), 1.0, fur, snow, 0.12, 0.36)
for i in range(11):
    a = math.radians(-70 + i * 14)
    edge = Vector((math.sin(a) * 2.2, 10.35 + math.cos(a) * 0.45, 2.1 + math.cos(a) * 0.6))
    tronco.tuft(edge, (math.sin(a) * 0.5, -0.9, 0.6), (0, 0.5, 1), rng.uniform(1.5, 1.9), 1.05, snow, None, 0.15, 0.36)

ice = ['Ice', 'Ice', 'IceDark']
clusters = [((0.3, 11.2, -2.2), (0.05, 1, -0.55), 0.62, 3.9), ((-1.15, 10.9, -2.3), (-0.42, 1, -0.6), 0.48, 2.9), ((1.6, 10.8, -2.2), (0.5, 1, -0.55), 0.5, 3.1), ((-0.35, 9.9, -3.05), (-0.1, 0.7, -1), 0.46, 2.5), ((0.95, 9.4, -3.05), (0.3, 0.55, -1), 0.38, 1.9), ((-2.5, 10.7, -1.7), (-0.75, 1, -0.5), 0.42, 2.3), ((2.75, 10.6, -1.5), (0.85, 1, -0.4), 0.38, 2.0), ((-1.3, 8.6, -3.0), (-0.35, 0.35, -1), 0.34, 1.5), ((0.2, 8.1, -3.15), (0, 0.2, -1), 0.36, 1.5)]
for i, (p, d, r, length) in enumerate(clusters):
    tronco.glow.crystal(p, d, r, length, ['Crystal', 'Ice', 'Frost'], 'Frost', 6, 0.3)
    if i < 7:
        side = Vector(d).cross(Vector((0.3, 0.2, 1))).normalized()
        tronco.glow.crystal(Vector(p) + side * r * 1.1, Vector(d) + side * 0.5, r * 0.55, length * 0.5, ['Ice', 'Crystal', 'Ice'], 'Crystal', 5, 0.3)

s = Sdf(0.2)
s.ball((0, 4.7, -0.05), (3.35, 1.45, 2.6))
s.ball((1.9, 4.1, 0), (1.5, 1.2, 1.6), k=0.6, sym=True)
s.ball((0, 5.1, -0.1), (3.3, 1.25, 2.62), k=0.3)
hips = Geo().sculpt(s, 460, shade, [], 180, True)
quadril.put(hips)
belt = [Vector((math.sin(a) * 3.36, 4.92 - 0.16 * math.cos(a), math.cos(a) * 2.7 - 0.02)) for a in np.linspace(0, 2 * math.pi, 25)]
quadril.ribbon(belt, 0.62, 'Leather', lambda p: (p.x, 0, p.z * 1.4), 0.16)
quadril.ribbon([p + Vector((p.x, 0, p.z)) * 0.012 + Vector((0, 0.2, 0)) for p in belt], 0.1, 'Bone', lambda p: (p.x, 0, p.z * 1.4), 0.17)
for x, size, tilt in ((0, 1.0, 0), (-1.55, 0.78, 14), (1.5, 0.82, -12)):
    z = 2.72 * math.sqrt(1 - (x / 3.42) ** 2)
    quadril.put(skull(), place((x, 4.35, z + 0.1), (8, math.degrees(math.atan2(x, z)) * 0.8, tilt), size))
for i in range(22):
    a = i * 2 * math.pi / 22
    p = Vector((math.sin(a) * 3.2, 4.7, math.cos(a) * 2.5))
    if abs(p.x) < 1.9 and p.z > 0: continue
    quadril.tuft(p, (p.x * 0.12, -1, p.z * 0.14), (p.x, 0.2, p.z), rng.uniform(1.4, 1.9), 1.15, shade, None, 0.1, 0.34)
for x, w, l in ((-0.62, 0.66, 1.9), (0.0, 0.72, 2.25), (0.62, 0.66, 2.0)):
    quadril.ribbon([(x, 4.75, 2.66), (x * 1.05, 4.1, 2.95), (x * 1.15, 4.75 - l, 3.0)], [w, w * 1.05, w * 0.7], 'ClothBrown' if x else 'Leather', (0, 0.1, 1), 0.07, 5)


def arm(target, side):
    m = Matrix.Diagonal((side, 1, 1, 1))
    s = Sdf(0.19)
    s.ball((4.85, 9.35, 0.35), (1.75, 1.75, 1.75))
    s.cap((4.9, 8.9, 0.4), (5.7, 6.1, 1), 1.45, 1.12, k=0.6)
    s.ball((5.65, 7.6, 1.5), (0.95, 1.3, 0.8), k=0.4)
    geo = Geo().sculpt(s, 620, fur, [(lambda p: p[:, 1] - 7.1, shade)], 180)
    target.put(geo, m)
    hair = Geo()
    rows(hair, (4.75, 10.75, 0.35), (5.75, 6.7, 0.95), [0.95, 1.75, 1.7, 1.5, 1.2], 5, [7, 9, 9, 9, 8], [2.0, 2.1, 1.8], [1.45, 1.35, 1.2], lambda t, p: snow if t < 0.35 else fur if t < 0.8 else shade, 21, 0.3, 0.3, lambda p, n: p.x > 3.7 or p.y > 10.2, (1, 1), Vector((0.12, -1, 0)))
    target.put(hair, m)


def forearm(target, side):
    m = Matrix.Diagonal((side, 1, 1, 1))
    s = Sdf(0.17)
    s.cap((5.7, 6.05, 1), (5.88, 3.4, 1.5), 1.12, 1.62)
    s.ball((5.55, 5.0, 1.5), (1.3, 1.6, 1.25), k=0.4)
    geo = Geo().sculpt(s, 560, shade, [], 180)
    target.put(geo, m)
    hair = Geo()
    rows(hair, (5.68, 6.35, 0.98), (5.88, 3.55, 1.5), [1.0, 1.42, 1.62, 1.52], 5, [8, 9, 10, 10, 11], [1.75, 1.85, 1.5], [1.2, 1.3, 1.15], lambda t, p: shade if t < 0.4 else deep if t < 0.9 else (fur, snow), 33, 0.3, 0.3)
    target.put(hair, m)
    s = Sdf(0.11)
    s.ball((5.9, 2.15, 1.7), (1.22, 1.0, 1.12))
    for k in range(4):
        x = 4.98 + k * 0.6
        bow = 0.12 * (1.5 - abs(k - 1.5))
        s.tube([(x, 1.95, 2.45), (x + 0.02, 1.35 - bow * 0.3, 2.95 + bow), (x + 0.03, 0.82, 2.5 + bow), (x + 0.03, 0.95, 1.95)], [0.34, 0.39, 0.35, 0.29], k=0.1)
    s.tube([(4.95, 2.25, 1.9), (4.55, 1.75, 2.5), (4.85, 1.45, 3.0)], [0.42, 0.42, 0.33], k=0.16)
    hand = Geo().sculpt(s, 1050, skin, [(lambda p: 0.62 - p[:, 1] + 0.75 * (p[:, 2] < 2.2), 'YetiSkin'), (lambda p: np.sqrt((p[:, 0] - 5.9) ** 2 + (p[:, 1] - 2.4) ** 2 * 1.4) - 0.62 + np.where(p[:, 2] > 2.0, 0, 9), deep)], 60)
    target.put(hand, m)
    for k in range(4):
        x = 5.0 + k * 0.6
        bow = 0.12 * (1.5 - abs(k - 1.5))
        nails = Geo().fang((x, 1.38, 3.22 + bow), (0, -0.35, 1), 0.2, 0.62, tone['iceDeep'], (0, -0.24, 0), 6, 'Ice')
        target.put(nails, m)
    target.put(Geo().fang((4.86, 1.42, 3.24), (0.12, -0.2, 1), 0.19, 0.55, tone['iceDeep'], (0, -0.2, 0), 6, 'Ice'), m)


arm(bracoE, -1)
arm(bracoD, 1)
forearm(anteE, -1)
forearm(anteD, 1)
anteE.ribbon([Vector((-5.9 + math.sin(a) * 1.62, 3.62 + 0.1 * math.cos(a * 2), 1.5 + math.cos(a) * 1.62)) for a in np.linspace(0, 2 * math.pi, 17)], 0.66, 'MetalDark', lambda p: (p.x + 5.9, 0, p.z - 1.5), 0.22, 0, 30)
for i in range(6):
    a = i * math.pi / 3 + 0.3
    out = Vector((math.sin(a), 0, math.cos(a)))
    anteE.rivet(Vector((-5.9, 3.62, 1.5)) + out * 1.83, out, 0.14, 'MetalPlate')
link = Vector((-7.35, 3.3, 2.2))
corrente = b.part('Corrente', 'AntebracoEsquerdo', link + Vector((0, 0.3, 0)))
for i in range(5):
    corrente.ring(link, (1, 0, 0) if i % 2 else (0, 0.3, 1), (0.2, 0.3), 0.075, 'MetalLight' if i % 2 else 'MetalPlateDark', 10, 5)
    link = link + Vector((-0.04 + 0.05 * i, -0.42, 0.06))


def leg(target, foot, side):
    m = Matrix.Diagonal((side, 1, 1, 1))
    s = Sdf(0.17)
    s.cap((2.3, 4.0, 0.05), (2.45, 2.5, 0.35), 1.65, 1.3)
    s.cap((2.45, 2.5, 0.35), (2.5, 1.0, 0.2), 1.25, 1.08, k=0.4)
    geo = Geo().sculpt(s, 440, shade, [], 180)
    target.put(geo, m)
    hair = Geo()
    rows(hair, (2.4, 4.1, 0.1), (2.5, 1.75, 0.27), [1.5, 1.42, 1.2, 1.05], 4, [9, 9, 9, 9], [1.6, 1.6, 1.25], [1.25, 1.2, 1.05], lambda t, p: shade if t < 0.4 else deep if t < 0.9 else (fur, snow), 41, 0.3, 0.3)
    target.put(hair, m)
    s = Sdf(0.11)
    s.ball((2.5, 0.62, 0.75), (1.15, 0.62, 1.5))
    s.ball((2.5, 0.6, -0.55), (0.85, 0.6, 0.7), k=0.3)
    s.ball((2.5, 1.15, 0.25), (0.98, 0.75, 0.98), k=0.4)
    for k in range(4): s.ball((1.7 + k * 0.54, 0.4, 2.15 - abs(k - 1.3) * 0.13), (0.33, 0.4, 0.55), k=0.1)
    s.cut((0, 0.02, 0), (0, -1, 0), 0.05)
    foot.put(Geo().sculpt(s, 620, skin, [(lambda p: p[:, 1] - 0.16, deep)], 60), m)
    for k in range(4): foot.put(Geo().fang((1.7 + k * 0.54, 0.42, 2.55 - abs(k - 1.3) * 0.13), (0, 0.05, 1), 0.2, 0.62, tone['iceDeep'], (0, -0.3, 0), 6, 'Ice'), m)


leg(pernaE, peE, -1)
leg(pernaD, peD, 1)

s = Sdf(0.12)
s.ball((0, 12.1, 1.85), (1.85, 1.75, 1.75))
s.ball((0, 11.2, 1.4), (1.7, 1.2, 1.4), k=0.5)
s.cap((-1.1, 12.7, 3.2), (1.1, 12.7, 3.2), 0.42, k=0.35)
s.cap((0.12, 12.38, 3.86), (1.3, 12.92, 3.4), 0.34, 0.36, k=0.14, sym=True)
s.ball((0, 11.5, 3.45), (1.12, 0.72, 0.9), k=0.35)
s.ball((0.98, 11.72, 3.1), (0.55, 0.45, 0.5), k=0.25, sym=True)
s.cap((0, 12.35, 3.75), (0, 11.95, 4.12), 0.24, 0.3, k=0.14)
s.ball((0.3, 11.86, 4.08), (0.26, 0.2, 0.26), k=0.1, sym=True)
s.ball((0.64, 12.17, 3.8), (0.4, 0.22, 0.4), op='-', k=0.09, sym=True)
s.ball((0, 10.98, 3.6), (0.92, 0.42, 1.05), op='-', k=0.06)
s.ball((0.27, 11.78, 4.3), (0.13, 0.09, 0.13), op='-', k=0.05, sym=True)
face = Geo().sculpt(s, 1500, fur, [(lambda p: np.where(p[:, 2] > 2.35, np.sqrt((p[:, 0] / 1.52) ** 2 + ((p[:, 1] - 11.85) / 1.42) ** 2) - 1, 3.0), skin), (lambda p: np.where((p[:, 2] > 2.4) & (p[:, 1] < 11.5), np.sqrt((p[:, 0] / 0.9) ** 2 + ((p[:, 1] - 10.98) / 0.42) ** 2) - 1, 3.0), 'CharMouth'), (lambda p: np.where(p[:, 2] > 3.2, np.sqrt(((np.abs(p[:, 0]) - 0.62) / 0.47) ** 2 + ((p[:, 1] - 12.2) / 0.3) ** 2) - 1, 3.0), deep), (lambda p: np.where(p[:, 2] > 3.93, np.sqrt((p[:, 0] / 0.52) ** 2 + ((p[:, 1] - 11.88) / 0.24) ** 2) - 1, 3.0), tone['iceDeep'])], 70, True)
cabeca.put(face)
for side in (-1, 1):
    cabeca.glow.ball((side * 0.63, 12.16, 3.62), (0.27, 0.16, 0.15), 'Frost', (0, side * 8, side * 16), 2)
    cabeca.ball((side * 0.59, 12.15, 3.76), (0.07, 0.12, 0.05), 'EyeBlack', detail=1)
    for i in range(4): cabeca.tuft((side * (0.2 + i * 0.36), 12.52 + i * 0.13, 4.02 - i * 0.12), (side * 1.0, 0.42, 0.1 - i * 0.1), (0, 0.45, 1), 0.72 + i * 0.12, 0.46, fur, snow, 0.12, 0.5)
    cabeca.fang((side * 0.62, 11.2, 4.08), (side * 0.04, -1, 0.06), 0.15, 0.62, 'CharTeeth', (0, 0, 0.05))
    cabeca.fang((side * 0.98, 11.28, 3.72), (side * 0.06, -1, 0.02), 0.11, 0.4, 'CharTeeth')
    for i in range(3): cabeca.fang((side * (0.14 + i * 0.16), 11.22, 4.24 - i * 0.05), (0, -1, 0.05), 0.085, 0.27, 'CharTeeth')
    for i, (y, z, l) in enumerate(((12.75, 3.0, 1.3), (12.2, 3.0, 1.45), (11.6, 2.95, 1.55), (11.05, 2.85, 1.6))):
        cabeca.tuft((side * (1.5 - i * 0.05), y, z), (side * 0.72, -0.85, -0.05), (side, 0.2, 0.7), l, 0.95, fur, snow, 0.2, 0.36)
        cabeca.tuft((side * (1.72 - i * 0.03), y - 0.1, z - 0.75), (side * 0.7, -0.9, -0.3), (side, 0.2, 0.2), l * 1.15, 1.05, shade if i % 2 else fur, snow, 0.2, 0.36)
for i in range(7):
    t = i / 6
    p = Vector((0, 13.02 + math.sin(t * math.pi * 0.62 + 0.2) * 0.85, 3.3 - t * 3.1))
    for x in (-0.55, 0, 0.55): cabeca.tuft(p + Vector((x * 1.15, -abs(x) * 0.35, 0)), (x * 0.7, 0.8 - t * 0.9, -0.75), (x * 0.5, 1, 0.3 - t), rng.uniform(1.4, 1.8), 1.0, snow if x == 0 else fur, snow, 0.35, 0.36)
for p, n in surface(face, 0.95, 8, lambda p, n: p.z < 1.9 and p.y > 11.0):
    d = Vector((p.x * 0.2, -0.9, -0.5))
    cabeca.tuft(p - n * 0.1, d - n * d.dot(n) + n * 0.3, n, rng.uniform(1.5, 1.9), 1.25, fur, snow, 0.3, 0.34)


def horn(side, full):
    path = [(side * 1.45, 12.85, 1.9), (side * 2.6, 13.35, 1.35), (side * 3.65, 13.1, 0.75), (side * 4.15, 12.1, 0.95), (side * 3.95, 11.15, 1.9), (side * 3.75, 11.0, 2.95)]
    radii = [0.62, 0.64, 0.56, 0.44, 0.28, 0.03]
    count = 25
    if not full:
        path, radii, count = path[:3] + [(side * 3.95, 12.72, 0.76)], [0.62, 0.64, 0.58, 0.54], 15
    cabeca.tube(path, radii, lambda t, s: ('MummyCloth' if int(t * count) % 2 else 'Bone') if t < 0.86 or not full else 'BrassDark', 9, count, 22, 0.88, bumps=lambda t, i: 1.0 + 0.085 * (1 if i % 2 else -0.6) if 0 < i < count - 3 else 1.0)
    if not full:
        end = Vector(path[-1])
        for i in range(5):
            a = i * 2 * math.pi / 5
            cabeca.cone(end + Vector((0, math.cos(a) * 0.26, math.sin(a) * 0.26)) - Vector((side * 0.15, 0, 0)), (side * 0.6, -0.5 + math.cos(a) * 0.2, math.sin(a) * 0.3), 0.24, 0.34 + 0.3 * (i % 2), 'StoneDust', 4, 5)


horn(1, True)
horn(-1, False)
cabeca.ring((-3.05, 13.28, 1.05), (-1, -0.12, -0.55), 0.63, 0.1, 'Gold', 14, 5)
cabeca.ring((2.35, 13.27, 1.47), (1, 0.42, -0.5), 0.68, 0.11, 'Gold', 14, 5)

s = Sdf(0.11)
s.ball((0, 10.55, 3.3), (1.32, 0.62, 1.12))
s.ball((0, 10.42, 4.02), (0.75, 0.48, 0.5), k=0.25)
s.cap((1.0, 10.85, 2.5), (1.02, 10.7, 3.5), 0.42, 0.36, k=0.2, sym=True)
s.ball((0, 11.05, 3.35), (0.82, 0.42, 1.0), op='-', k=0.08)
mandibula.sculpt(s, 760, skin, [(lambda p: np.sqrt((p[:, 0] / 0.84) ** 2 + ((p[:, 2] - 3.35) / 1.0) ** 2) - 1 + np.where(p[:, 1] < 10.6, 3, 0), 'CharMouth')], 70, True)
mandibula.ball((0, 10.72, 3.45), (0.5, 0.14, 0.85), 'Meat', (-6, 0, 0), 2)
for side in (-1, 1):
    mandibula.fang((side * 0.86, 10.78, 4.0), (side * 0.22, 1, 0.22), 0.24, 1.35, 'CharTeeth', (-side * 0.12, 0, -0.25), 7, 'White', 5)
    for i in range(3): mandibula.fang((side * (0.16 + i * 0.2), 10.8, 4.3 - i * 0.07), (0, 1, 0.05), 0.085, 0.28, 'CharTeeth')
    for i in range(3): mandibula.tuft((side * (0.55 + i * 0.42), 10.3 + i * 0.12, 3.95 - i * 0.45), (side * 0.28, -1, 0.2 - i * 0.12), (side * 0.5, 0, 1 - i * 0.3), 1.9 - i * 0.1, 0.92, fur, snow, 0.05, 0.36)
for i, x in enumerate((-0.34, 0.34, 0.0)): mandibula.tuft((x, 10.12 - (i == 2) * 0.1, 4.15 + (i == 2) * 0.12), (x * 0.3, -1, 0.18), (0, 0.1, 1), 2.1 + (i == 2) * 0.35, 0.9, snow if i == 2 else fur, snow, 0.05, 0.36)
for x, z, l in ((-0.95, 3.9, 1.05), (-0.45, 4.35, 1.4), (0.12, 4.5, 1.05), (0.55, 4.3, 1.5), (1.05, 3.75, 0.9)):
    mandibula.glow.tube([(x, 9.35, z), (x, 9.35 - l * 0.5, z), (x + 0.02, 9.35 - l, z)], [0.17, 0.1, 0.0], lambda t, k: 'Ice' if t < 0.5 else 'Frost', 6, 0, 20)

ballSdf = Sdf(0.16).ball((0, 0, 0), 1.86)
for i in range(11):
    d = Vector((rng.uniform(-1, 1), rng.uniform(-1, 1), rng.uniform(-1, 1))).normalized()
    ballSdf.ball(d * 1.5, rng.uniform(0.55, 0.85), k=0.3)
snowball = Geo().sculpt(ballSdf, 520, 'Snow', [(lambda p: p[:, 1] + 0.5 + 0.3 * np.sin(p[:, 0] * 2), 'SnowShadow')], 180)
for i in range(9):
    d = Vector((rng.uniform(-1, 1), rng.uniform(-1, 1), rng.uniform(-1, 1))).normalized()
    snowball.rock(d * 1.98, (0.85, 0.65, 0.75), i, 'TundraRock' if i % 3 else 'Ice', (i * 40, i * 71, 0), 6, 0.06)
bola.put(snowball, Matrix.Translation((5.5, 1.5, 2.4)))
rolante = b.part('BolaRolante', None, (-3, 1, 0), local=True, prop=True)
rolante.put(snowball, place(s=0.48))
gelo = b.part('Estalactite', None, (2, 0, 0), local=True, prop=True)
gelo.rock((0, 5.75, 0), (2.5, 0.95, 2.2), 3, 'TundraRock', (6, 20, -5), 8, 0.1)
gelo.rock((0.35, 6.2, -0.2), (1.9, 0.6, 1.7), 5, 'Snow', (-4, 50, 6), 8, 0.12)
gelo.glow.tube([(0, 5.6, 0), (0.06, 4.6, 0.02), (0.02, 3.2, 0), (0.04, 1.6, 0), (0, 0, 0)], [1.02, 0.86, 0.56, 0.3, 0.0], lambda t, k: ('Ice', 'Crystal', 'Ice', 'IceDark', 'Ice', 'Frost', 'Ice')[k % 7], 7, 0, 5, bumps=lambda t, i: 1.1 if i == 1 else 1.0)
for i, (x, z, l, r) in enumerate(((0.75, 0.3, 3.0, 0.4), (-0.7, -0.35, 2.4, 0.38), (0.2, -0.8, 1.9, 0.32), (-0.45, 0.72, 2.7, 0.34), (0.95, -0.5, 1.4, 0.24))):
    gelo.glow.tube([(x, 5.6, z), (x * 1.04, 5.6 - l * 0.5, z * 1.04), (x * 0.98, 5.6 - l, z)], [r, r * 0.6, 0.0], lambda t, k: 'Frost' if k % 2 else 'Ice', 6, 0, 5)

b.save()
if argument() != 'rapido':
    stay = ('BolaNaMao',)
    b.pose()
    b.photo('base', zoom=1.3, hide=stay)
    b.photo('rosto', (0, 40), 4, 640, focus=(0, 11.8, 2.4), reach=3.4, hide=stay)
    b.photo('pecas', (20,), props=True)
    b.pose({'Tronco': (-14, 0, 0), 'Cabeca': (-26, 0, 0), 'Mandibula': (42, 0, 0), 'BracoEsquerdo': (-25, 0, -78), 'BracoDireito': (-25, 0, 78), 'AntebracoEsquerdo': (-45, 0, 0), 'AntebracoDireito': (-45, 0, 0)})
    b.photo('rugido', (15, 60), 8, 640, 1.4, hide=stay)
    b.pose({'Tronco': (28, 0, 0), 'Cabeca': (10, 0, 0), 'Mandibula': (30, 0, 0), 'BracoEsquerdo': (-72, 0, -6), 'BracoDireito': (-72, 0, 6), 'PernaEsquerdo': (-12, 0, 0), 'PernaDireito': (-12, 0, 0)}, {'Quadril': (0, -1.1, 0)})
    b.photo('soco', (25, 90), 8, 640, 1.4, hide=stay)
    b.pose({'Tronco': (-10, 22, 0), 'Cabeca': (-6, -18, 0), 'BracoEsquerdo': (-62, 0, -12), 'BracoDireito': (160, 0, 12), 'AntebracoDireito': (-40, 0, 0)})
    b.photo('bola', (20,), 8, 640, 1.4)
