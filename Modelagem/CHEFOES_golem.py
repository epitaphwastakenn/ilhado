from CHEFOES_escultor import *

b = Boss('golem_gelo')
b.hot = {'Crystal': 'WaterShallow', 'Ice': 'SlimeLight', 'Frost': 'Goo', 'GhostBlue': 'SlimeLight', 'Xp': 'Goo'}
rng = random.Random(44)
slate, darkStone, pale, iceDeep = 'SlateRock', 'SlateDark', 'StoneBlock', tone['iceDeep']

quadril = b.part('Quadril', None, (0, 6.4, 0))
tronco = b.part('Tronco', 'Quadril', (0, 7.2, 0))
nucleo = b.part('Nucleo', 'Tronco', (0, 11.4, 3.4))
cabeca = b.part('Cabeca', 'Tronco', (0, 15.0, 1.2))
names = {-1: 'Esquerdo', 1: 'Direito'}
bracos = {s: b.part('Braco' + n, 'Tronco', (s * 5.8, 13.6, 0.2)) for s, n in names.items()}
antes = {s: b.part('Antebraco' + n, 'Braco' + n, (s * 6.8, 9.6, 0.6)) for s, n in names.items()}
pernas = {s: b.part('Perna' + n, 'Quadril', (s * 2.5, 6.0, 0)) for s, n in names.items()}
pes = {s: b.part('Pe' + n, 'Perna' + n, (s * 2.75, 0.4, 0.1)) for s, n in names.items()}


def stone(geo, c, size, seed, color=slate, rot=(0, 0, 0), cuts=8, bevel=0.16, snow=True, chop=0.24):
    under = darkStone if color == slate else iceDeep if color in ('GlacierBlue', 'IceDark') else color
    pick = lambda face: 'Snow' if snow and face.normal.y > 0.86 else under if face.normal.y < -0.35 else color
    geo.rock(c, size, seed, pick, rot, cuts, bevel, chop=chop)


def snowcap(geo, c, size, seed, rot=(0, 0, 0)): geo.rock(c, size, seed, lambda face: 'SnowShadow' if face.normal.y < -0.1 else 'Snow', rot, 7, min(size[1] * 0.42, 0.2), chop=0.3)


def spikes(geo, center, d, count, reach, r, length, colors=('Crystal', 'Ice', 'Frost'), open_=0.55, seed=1):
    pick = random.Random(seed)
    center, d = vec(center), vec(d).normalized()
    frame = aim(d)
    geo.crystal(center, d, r, length, list(colors), 'Frost', 6, 0.3)
    for i in range(count):
        a = i * 2 * math.pi / count + pick.uniform(-0.2, 0.2)
        off = frame @ Vector((math.cos(a), math.sin(a), 0))
        k = pick.uniform(0.45, 0.78)
        geo.crystal(center + off * reach, d + off * open_ * pick.uniform(0.7, 1.2), r * pick.uniform(0.45, 0.7), length * k, list(colors), 'Frost' if i % 2 else colors[0], 6, 0.3)


def icicles(geo, points, seed=1):
    pick = random.Random(seed)
    for p in points:
        l, r = pick.uniform(0.7, 1.7), pick.uniform(0.13, 0.24)
        p = vec(p)
        geo.tube([p + Vector((0, 0.15, 0)), p - Vector((0, l * 0.45, 0)), p - Vector((0, l, 0))], [r, r * 0.6, 0.0], lambda t, k: 'GlacierIce' if k % 2 else 'GlacierBlue', 5, 0, 10)


def rune(geo, center, normal, size, strokes, color='Frost', up=(0, 1, 0)):
    frame = Matrix.Translation(vec(center)) @ aim(normal, up) @ place(s=size)
    for (x0, y0), (x1, y1) in strokes:
        a, c = Vector((x0, y0, 0)), Vector((x1, y1, 0))
        mid = (a + c) / 2
        geo.box((0, 0, 0), (0.15, (c - a).length + 0.12, 0.12), color, bevel=0.03, matrix=frame @ Matrix.Translation(mid) @ Matrix.Rotation(-math.atan2((c - a).x, (c - a).y), 4, 'Z'))


glyphs = [[((-0.35, -0.8), (-0.35, 0.8)), ((-0.35, 0.8), (0.4, 0.25)), ((0.4, 0.25), (-0.35, -0.15))], [((0, -0.8), (0, 0.8)), ((-0.45, 0.35), (0, 0.8)), ((0.45, 0.35), (0, 0.8)), ((-0.4, -0.35), (0.4, 0.05))], [((-0.4, -0.8), (-0.4, 0.75)), ((0.4, -0.8), (0.4, 0.75)), ((-0.4, 0.3), (0.4, -0.25))], [((0, -0.8), (0, 0.8)), ((0, 0.45), (0.5, 0.05)), ((0, 0.0), (0.5, -0.4))]]

flesh = Sdf(0.26)
flesh.ball((0, 8.3, 0), (2.9, 2.0, 2.0))
flesh.ball((0, 12.0, -0.1), (4.7, 2.7, 2.6), k=0.8)
flesh.cap((-4.6, 13.7, 0.1), (4.6, 13.7, 0.1), 1.5, k=0.6)
flesh.ball((0, 15.0, 0.7), (1.35, 1.0, 1.2), k=0.5)
tronco.gloss.sculpt(flesh, 420, 'GlacierBlue', [(lambda p: p[:, 1] - 9.4, 'IceDark')], 0, True)

stone(tronco, (0, 8.65, 0.25), (6.3, 2.9, 4.7), 3, slate, (3, 0, 0), 9, 0.2, False)
stone(tronco, (-2.95, 11.95, 0.55), (4.4, 4.7, 5.6), 11, slate, (-4, 6, 3), 9, 0.22)
stone(tronco, (2.95, 11.95, 0.55), (4.4, 4.7, 5.6), 17, slate, (-4, -6, -3), 9, 0.22)
stone(tronco, (0, 12.6, -1.35), (6.6, 4.4, 3.9), 23, darkStone, (6, 0, 0), 9, 0.22)
stone(tronco, (-5.35, 14.1, -0.05), (4.0, 3.3, 4.5), 31, slate, (0, 12, 9), 9, 0.22)
stone(tronco, (5.35, 14.1, -0.05), (4.0, 3.3, 4.5), 37, slate, (0, -12, -9), 9, 0.22)
stone(tronco, (0, 14.2, -0.6), (4.8, 1.4, 3.8), 41, darkStone, (0, 0, 0), 7, 0.18)
for side in (-1, 1):
    stone(tronco, (side * 3.35, 9.0, 1.7), (1.9, 1.7, 1.8), 51 + side, 'IceDark', (10, side * 20, side * 6), 7, 0.14, False)
    stone(tronco, (side * 3.0, 8.9, -1.6), (2.1, 2.0, 1.9), 61 + side, slate, (-8, side * 14, 0), 7, 0.14, False)
snowcap(tronco, (4.9, 15.75, -0.25), (3.3, 0.7, 3.5), 3, (0, 10, -8))
snowcap(tronco, (-5.6, 15.8, 0.3), (2.7, 0.62, 3.0), 5, (0, -16, 9))
snowcap(tronco, (0, 14.95, -1.25), (4.4, 0.62, 2.4), 7, (0, 4, 0))

frame = Vector((0, 11.4, 3.25))
for side in (-1, 1):
    for i in range(4): tronco.box((side * 1.72, 9.62 + i * 0.66, 3.3), (0.72 + 0.12 * (i % 2), 0.6, 1.0 + 0.14 * (i % 2)), pale if i % 2 else 'StoneBlockDark', (0, 0, rng.uniform(-2, 2)), 0.09)
    tronco.box((side * 1.76, 9.12, 3.42), (1.05, 0.42, 1.3), 'StoneBlockDark', bevel=0.09)
    tronco.box((side * 1.76, 12.3, 3.42), (1.0, 0.36, 1.25), 'StoneBlockDark', bevel=0.08)
for i in range(7):
    a = math.radians(-78 + i * 26)
    r = 1.86
    tronco.box((math.sin(a) * r, 12.35 + math.cos(a) * r * 0.92, 3.34 + (0.14 if i == 3 else 0)), (0.86, 0.82 if i != 3 else 1.12, 1.05), pale if i % 2 else 'StoneBlockDark', (0, 0, -math.degrees(a)), 0.09)
tronco.box((0, 9.05, 3.4), (2.7, 0.36, 1.2), pale, bevel=0.09)
tronco.box((0, 11.3, 2.72), (3.0, 4.6, 0.3), 'Black', bevel=0)
for x in (-0.95, -0.32, 0.32, 0.95):
    low = 9.2 if abs(x) > 0.5 else 12.2 + x
    tronco.rod((x, low, 3.55), (x, 13.75 - abs(x) * 0.5, 3.55), 0.075, 0.075, 'MetalDark', 6)
    if abs(x) < 0.5: tronco.cone((x, low, 3.55), (x * 0.4, -1, 0.25), 0.075, 0.42, 'MetalDark', 6)
tronco.rod((-1.35, 12.75, 3.5), (1.35, 12.75, 3.5), 0.075, 0.075, 'MetalDark', 6)
for i, (d, r, l) in enumerate((((0, 1, 0.1), 0.55, 1.55), ((0, -1, 0.1), 0.55, 1.45), ((0.9, 0.5, 0.25), 0.32, 1.15), ((-0.9, 0.45, 0.25), 0.32, 1.1), ((0.75, -0.7, 0.3), 0.28, 1.0), ((-0.78, -0.65, 0.3), 0.28, 1.0), ((0.1, 0.1, 1), 0.34, 0.85))):
    tronco.glow.crystal((0, 11.4, 3.12), d, r, l, ['Crystal', 'Frost', 'Ice'], 'White' if i < 2 else 'Frost', 6, 0.2, 0.3 * i)
for side, k in ((-1, 0), (1, 1)): rune(tronco.glow, (side * 3.55, 12.2, 3.42), (side * 0.12, 0.05, 1), 0.92, glyphs[k])
icicles(tronco, [(x, 9.0, 3.95) for x in (-1.5, -0.9, -0.2, 0.55, 1.2)] + [(-2.6, 13.05 - 3.3, 2.9), (2.7, 9.75, 2.9)], 4)

spikes(tronco.glow, (0.3, 13.9, -2.4), (0.05, 1, -0.5), 6, 0.95, 0.95, 5.6, open_=0.6, seed=5)
spikes(tronco.glow, (2.7, 13.9, -2.0), (0.5, 1, -0.45), 4, 0.7, 0.68, 3.9, open_=0.6, seed=8)
spikes(tronco.glow, (0, 11.0, -3.0), (0, 0.5, -1), 5, 0.72, 0.62, 2.8, open_=0.7, seed=9)
spikes(tronco.glow, (5.9, 15.4, -0.5), (0.45, 1, -0.2), 5, 0.7, 0.68, 3.3, open_=0.6, seed=12)

tower = Geo()
tower.lathe([(1.4, 0), (1.28, 0.5), (1.2, 2.9), (1.42, 3.15), (1.42, 3.6), (1.18, 3.6), (1.1, 3.25)], lambda i, k: ('StoneBlockDark', slate, pale, 'StoneBlockDark', pale, 'Snow')[min(i, 5)], 8, 0)
for r in range(4):
    for k in range(8):
        if (r + k) % 3 == 0: continue
        a = (k + 0.5 * (r % 2)) * math.pi / 4 + math.pi / 8
        n = Vector((math.cos(a), 0, math.sin(a)))
        tower.box(n * 1.2 + Vector((0, 0.72 + r * 0.6, 0)), (0.56, 0.34, 0.16), pale if (r * 3 + k) % 2 else 'StoneBlockDark', (0, 90 - math.degrees(a), 0), 0.05)
for k in range(8):
    if k in (2, 3): continue
    a = k * math.pi / 4 + math.pi / 8
    tower.box((math.cos(a) * 1.28, 3.85, math.sin(a) * 1.28), (0.58, 0.62, 0.34), pale, (0, 90 - math.degrees(a), 0), 0.07)
    tower.box((math.cos(a) * 1.28, 4.2, math.sin(a) * 1.28), (0.6, 0.16, 0.38), 'Snow', (0, 90 - math.degrees(a), 0), 0.05)
seat = place((-3.35, 14.1, -1.55), (-7, 24, 8), 1.02)
tronco.put(tower, seat)
light = Geo()
for a in (0.4, 1.9, 3.5, 5.1):
    n = Vector((math.sin(a), 0, math.cos(a)))
    light.box(n * 1.24 + Vector((0, 1.95, 0)), (0.3, 0.72, 0.16), 'Frost', (0, math.degrees(a), 0), 0.06)
light.crystal((0, 3.1, 0), (0.1, 1, 0), 0.62, 2.3, ['Crystal', 'Ice', 'Frost'], 'Frost', 6, 0.3)
light.crystal((0.5, 3.1, 0.2), (0.5, 1, 0.3), 0.34, 1.3, ['Ice', 'Crystal', 'Frost'], 'Frost', 6, 0.3)
tronco.glow.put(light, seat)
flag = [[Vector((0.95 + 0.06 * math.sin(v * 5), 3.0 - 2.3 * v, -0.4 + 0.8 * u + 0.1 * math.sin(v * 4))) for u in np.linspace(0, 1, 4)] for v in np.linspace(0, 1, 7)]
estandarte = b.part('Estandarte', 'Tronco', seat @ Vector((1.4, 3.0, 0)))
cloth(estandarte, [[seat @ (p + Vector((0.42, 0, 0.0))) for p in line] for line in flag], lambda t, u, r, c: 'RoofBlue' if r < 5 or c != 1 else 'ClothNavy', 0.06, 30, lambda p: Vector((-1, 0, 0.3)))

stone(quadril, (0, 6.35, 0), (6.6, 2.1, 4.1), 71, darkStone, (0, 0, 0), 9, 0.2, False)
stone(quadril, (0, 6.0, 1.75), (2.7, 2.1, 1.6), 73, slate, (6, 0, 0), 8, 0.16, False)
quadril.gloss.rock((0, 7.05, 0), (5.6, 0.95, 3.7), 75, lambda f: 'GlacierBlue', (0, 0, 0), 7, 0.16)
rune(quadril.glow, (0, 6.05, 2.56), (0, -0.08, 1), 0.66, glyphs[1])
icicles(quadril, [(x, 5.05, 1.9 - 0.1 * abs(x)) for x in (-0.95, -0.45, 0.1, 0.6, 1.05)] + [(-2.4, 5.4, 1.6), (2.5, 5.4, 1.6)], 6)
links = 15
for i in range(links):
    t = i / (links - 1)
    p = Vector((-3.2 + 6.4 * t, 6.55 - 0.62 * math.sin(math.pi * t), 1.35 + 1.22 * math.sin(math.pi * t)))
    quadril.ring(p, (0, 0, 1) if i % 2 else (0, 1, 0.3), (0.34, 0.2) if i % 2 else (0.34, 0.2), 0.085, 'MetalPlateDark' if i % 3 else 'Rust', 9, 5)

head = Geo()
stone(head, (0, 16.15, 1.65), (3.1, 2.3, 2.9), 83, slate, (0, 0, 0), 8, 0.18, False, 0.2)
stone(head, (0, 15.05, 2.0), (2.7, 0.95, 2.5), 87, darkStone, (4, 0, 0), 7, 0.14, False, 0.2)
head.box((0, 16.9, 2.95), (3.35, 0.62, 0.85), pale, (-10, 0, 0), 0.12)
for side in (-1, 1):
    head.box((side * 0.85, 16.62, 3.2), (1.5, 0.42, 0.62), 'StoneBlockDark', (-6, 0, side * 13), 0.1)
    head.box((side * 1.42, 15.75, 2.75), (0.62, 1.5, 1.1), pale, (0, side * 12, 0), 0.12)
    head.box((side * 0.7, 15.55, 3.05), (0.72, 0.36, 0.5), slate, (0, side * 8, side * -8), 0.08)
head.box((0, 15.95, 3.32), (0.52, 1.25, 0.56), pale, (-5, 0, 0), 0.1, taper=(0.7, 0.8))
head.box((0, 16.12, 2.92), (2.3, 0.72, 0.4), 'Black', bevel=0)
cabeca.put(head)
for side in (-1, 1): cabeca.glow.box((side * 0.68, 16.12, 3.1), (0.72, 0.3, 0.2), 'Frost', (0, side * 6, side * 12), 0.07)
cabeca.lathe([(1.62, 17.05), (1.72, 17.2), (1.72, 17.62), (1.42, 17.66)], lambda i, k: pale if k % 2 else 'StoneBlockDark', 10, 0, Matrix.Translation((0, 0, 1.6)))
for k in range(10):
    if k == 6: continue
    a = (k + 0.5) * math.pi / 5
    cabeca.box((math.cos(a) * 1.55, 17.92, 1.6 + math.sin(a) * 1.55), (0.62, 0.62, 0.4), pale if k % 2 else 'StoneBlockDark', (0, 90 - math.degrees(a), 0), 0.08)
    cabeca.box((math.cos(a) * 1.55, 18.26, 1.6 + math.sin(a) * 1.55), (0.62, 0.15, 0.42), 'Snow', (0, 90 - math.degrees(a), 0), 0.05)
snowcap(cabeca, (0, 17.6, 1.6), (2.5, 0.5, 2.5), 9)
spikes(cabeca.glow, (0, 17.5, 1.3), (0, 1, -0.2), 5, 0.6, 0.46, 2.4, open_=0.5, seed=15)
icicles(cabeca, [(x, 14.75, 3.1 - 0.18 * abs(x)) for x in (-1.05, -0.7, -0.35, 0.0, 0.35, 0.7, 1.05)], 11)

for side in (-1, 1):
    x = side
    part, fore = bracos[side], antes[side]
    part.gloss.tube([(x * 5.7, 13.7, 0.2), (x * 6.4, 11.4, 0.35), (x * 6.8, 9.5, 0.6)], [1.05, 0.95, 1.0], 'GlacierBlue', 7, 5, 0)
    stone(part, (x * 6.1, 12.75, 0.25), (2.9, 2.2, 3.0), 91 + x, slate, (6, x * 18, x * 9), 8, 0.18, False)
    stone(part, (x * 6.5, 10.9, 0.42), (2.7, 1.7, 2.7), 95 + x, darkStone, (8, x * -14, x * 10), 8, 0.16, False)
    part.box((x * 7.45, 12.75, 0.3), (0.42, 1.8, 2.0), pale, (0, 0, x * 9), 0.12)
    rune(part.glow, (x * 7.72, 12.75, 0.3), (x, -0.15, 0), 0.72, glyphs[2 if x < 0 else 3])
    spikes(part.glow, (x * 7.0, 11.1, -0.85), (x * 0.7, 0.45, -1), 3, 0.42, 0.36, 1.7, open_=0.6, seed=20 + x)
    icicles(part, [(x * 7.3, 10.3, 1.4), (x * 6.7, 10.2, 1.75), (x * 7.5, 10.35, 0.6)], 14 + x)
    fore.gloss.ball((x * 6.8, 9.5, 0.6), (1.15, 1.05, 1.15), 'GlacierBlue', detail=1, crease=0)

fore = antes[-1]
stone(fore, (-6.85, 7.7, 0.75), (3.1, 3.0, 3.1), 101, slate, (4, -12, -3), 9, 0.2, False)
stone(fore, (-6.9, 5.95, 1.1), (3.6, 1.7, 3.5), 103, darkStone, (6, 8, 0), 8, 0.18, False)
stone(fore, (-6.9, 4.5, 1.35), (3.3, 2.0, 3.0), 107, slate, (8, -4, 0), 8, 0.18, False)
for k in range(4):
    fx = -6.9 + (k - 1.5) * 0.86
    stone(fore, (fx, 4.35, 3.0), (0.8, 1.05, 1.3), 111 + k, darkStone, (12, 0, 0), 5, 0.1, False)
    stone(fore, (fx, 3.35, 2.85), (0.76, 1.15, 1.0), 121 + k, slate, (-18, 0, 0), 5, 0.1, False)
stone(fore, (-5.35, 4.2, 2.35), (0.95, 1.7, 1.15), 131, slate, (-14, 10, -22), 6, 0.12, False)
snowcap(fore, (-6.85, 9.0, 0.6), (2.5, 0.5, 2.5), 13)
for i in range(3): fore.box((-8.35 + 0.02 * i, 8.6 - i * 0.85, 0.85), (0.36, 0.62, 1.5 - 0.2 * i), pale, (0, -6, -4), 0.1)
rune(fore.glow, (-6.85, 7.75, 2.36), (0, 0.08, 1), 0.85, glyphs[0])
for i in range(9):
    a = i * 2 * math.pi / 9
    fore.ring((-6.9 + math.cos(a) * 1.92, 6.1, 1.1 + math.sin(a) * 1.85), (0, 1, 0) if i % 2 else (-math.sin(a) * 0.2, 0.1, 1), (0.36, 0.22), 0.09, 'MetalPlateDark', 8, 5) if i % 2 else fore.ring((-6.9 + math.cos(a) * 1.92, 6.1, 1.1 + math.sin(a) * 1.85), (math.cos(a), 0, math.sin(a)), (0.4, 0.24), 0.09, 'MetalPlateDark', 8, 5)

fore = antes[1]
stone(fore, (6.85, 7.75, 0.75), (3.1, 2.9, 3.1), 141, slate, (4, 12, 3), 9, 0.2, False)
fore.gloss.rock((6.9, 5.4, 1.15), (3.5, 3.4, 3.5), 143, lambda f: 'IceDark' if f.normal.y < 0 else 'GlacierBlue', (6, -8, 0), 10, 0.24)
fore.gloss.rock((6.9, 3.95, 1.7), (2.8, 1.7, 2.8), 145, lambda f: iceDeep if f.normal.y < 0 else 'IceDark', (6, 10, 0), 9, 0.2)
snowcap(fore, (6.85, 9.05, 0.6), (2.5, 0.5, 2.5), 17)
muzzle = Vector((6.9, 4.2, 2.6))
for i in range(6):
    a = i * math.pi / 3 + 0.3
    out = Vector((math.cos(a), math.sin(a), 0))
    fore.glow.crystal(muzzle + out * 0.95 + Vector((0, 0, -0.5)), out * 0.22 + Vector((0, 0, 1)), 0.4, 2.3 + 0.35 * (i % 2), ['Ice', 'Crystal', 'Frost'], 'Frost', 6, 0.3)
    fore.box(muzzle + out * 1.35 + Vector((0, 0, -0.55)), (0.8, 0.5, 0.9), pale if i % 2 else 'StoneBlockDark', (0, 0, math.degrees(a) - 90), 0.1)
fore.glow.ball(muzzle + Vector((0, 0, 0.15)), 0.66, 'Frost', detail=1, crease=0)
spikes(fore.glow, (8.2, 7.2, 0.3), (1, 0.55, -0.4), 4, 0.55, 0.55, 2.7, open_=0.6, seed=23)
spikes(fore.glow, (8.0, 5.2, -0.3), (1, 0.2, -0.7), 3, 0.45, 0.42, 1.9, open_=0.6, seed=26)
rune(fore.glow, (6.85, 7.85, 2.36), (0, 0.08, 1), 0.85, glyphs[3])

for side in (-1, 1):
    x = side
    part = pernas[side]
    part.gloss.tube([(x * 2.5, 6.1, 0), (x * 2.65, 3.6, 0.1), (x * 2.75, 1.0, 0.3)], [1.2, 1.15, 1.15], 'IceDark', 7, 4, 0)
    stone(part, (x * 2.6, 4.85, 0.05), (3.0, 2.3, 3.2), 151 + x, slate, (0, x * 8, x * 4), 8, 0.18, False)
    stone(part, (x * 2.7, 2.7, 0.2), (2.8, 1.9, 3.0), 155 + x, darkStone, (0, x * -10, 0), 8, 0.18, False)
    part.box((x * 2.65, 4.75, 1.72), (1.7, 1.75, 0.42), pale, (-3, 0, 0), 0.12)
    part.box((x * 2.65, 4.75, 1.9), (1.05, 1.1, 0.3), 'StoneBlockDark', (-3, 0, 45), 0.1)
    part.glow.box((x * 2.65, 4.75, 2.06), (0.42, 0.42, 0.14), 'Frost', (-3, 0, 45), 0.05)
    foot = pes[side]
    foot.gloss.ball((x * 2.75, 1.5, 0.3), (1.3, 0.9, 1.3), 'IceDark', detail=1, crease=0)
    stone(foot, (x * 2.75, 0.8, 0.55), (3.5, 1.6, 3.9), 161 + x, slate, (0, 0, 0), 8, 0.18, False)
    for k in range(3): stone(foot, (x * 2.75 + (k - 1) * 1.12, 0.55, 2.75), (1.05, 1.1, 1.3), 171 + k + 5 * x, darkStone, (0, 0, 0), 5, 0.12, False)
    snowcap(foot, (x * 2.75, 1.62, 0.9), (2.7, 0.42, 2.6), 19 + x)
    icicles(part, [(x * 2.2, 3.9, 1.6), (x * 3.1, 3.9, 1.6), (x * 3.9, 4.0, 0.3)], 24 + x)
    spikes(part.glow, (x * 3.7, 2.6, -0.5), (x, 0.5, -0.7), 2, 0.35, 0.34, 1.5, open_=0.5, seed=30 + x)

base = b.part('PilarBase', None, (-4, 0, 0), local=True, prop=True)
for k in range(9):
    a = k * 2 * math.pi / 9
    r = 1.9 + 0.35 * (k % 2)
    snowcap(base, (math.cos(a) * r, 0.1, math.sin(a) * r), (1.6, 0.8, 1.4), 40 + k, (8, math.degrees(a), 0)) if k % 2 else stone(base, (math.cos(a) * r, 0.2, math.sin(a) * r), (1.2, 0.95, 1.0), 40 + k, 'IceDark', (15, k * 50, 10), 6, 0.1)
pilar = b.part('Pilar', None, (-4, 0, 0), local=True, prop=True)
blue = ['GlacierBlue', 'Ice', 'IceDark']
pilar.crystal((0, -0.6, 0), (0.02, 1, 0.03), 1.32, 7.9, blue, 'GlacierIce', 7, 0.3, 0.4, 0.8, 0.66)
for i, (dx, dz, r, l) in enumerate(((0.42, 0.18, 0.78, 5.2), (-0.36, -0.3, 0.7, 4.6), (0.12, -0.5, 0.62, 3.9), (-0.42, 0.34, 0.6, 3.5), (0.55, -0.22, 0.5, 2.9))): pilar.crystal((dx * 2.1, -0.6, dz * 2.1), (dx, 1, dz), r, l, [blue[(i + k) % 3] for k in range(3)], 'GlacierIce', 6, 0.3)
for i, (dx, dz, r, l) in enumerate(((0.12, 0.42, 0.4, 5.6), (-0.3, 0.12, 0.32, 5.9), (0.34, -0.4, 0.32, 4.2))): pilar.glow.crystal((dx * 2.4, -0.3, dz * 2.4), (dx * 0.62, 1, dz * 0.62), r, l, ['Crystal', 'Ice', 'Frost'], 'Frost', 6, 0.3)

stand = b.part('CristalBase', None, (4, 0, 0), local=True, prop=True)
for k in range(8):
    a = k * math.pi / 4
    stone(stand, (math.cos(a) * 1.5, 0.3, math.sin(a) * 1.5), (1.25, 1.0 + 0.2 * (k % 2), 1.05), 60 + k, slate if k % 2 else darkStone, (0, -math.degrees(a), 8), 6, 0.1)
snowcap(stand, (0, 0.62, 0), (2.6, 0.62, 2.6), 21)
gem = b.part('CristalGolem', None, (4, 0, 0), local=True, prop=True)
for i, (dx, dz, r, l) in enumerate(((0.6, 0.25, 0.46, 2.6), (-0.55, -0.35, 0.42, 2.2), (0.1, -0.62, 0.36, 1.9), (-0.45, 0.5, 0.36, 1.7))): gem.crystal((dx, 0.35, dz), (dx * 0.8, 1, dz * 0.8), r, l, blue, 'GlacierIce', 6, 0.3)
gem.glow.crystal((0, 0.35, 0), (0, 1, 0), 0.98, 4.5, ['Crystal', 'Frost', 'Ice'], 'Frost', 6, 0.15, 0.2)
gem.glow.crystal((0.4, 0.35, 0.55), (0.35, 1, 0.5), 0.4, 2.4, ['Frost', 'Crystal', 'Ice'], 'White', 6, 0.3)
gem.glow.ring((0, 2.5, 0), (0.25, 1, 0.1), 1.42, 0.07, 'Frost', 20, 4, 0)
for i in range(5):
    a = i * 2 * math.pi / 5
    gem.glow.crystal((math.cos(a) * 1.42, 2.3 + 0.1 * math.sin(a), math.sin(a) * 1.42), (0, 1, 0), 0.13, 0.5, ['Crystal', 'Frost', 'Ice'], 'Frost', 5, 0.1)

b.save()
if argument() != 'rapido':
    b.pose()
    b.photo('base', zoom=1.35)
    b.photo('rosto', (0, 38), 2, 640, focus=(0, 14.8, 2.5), reach=4.4)
    b.photo('pecas', (15,), props=True)
    b.pose({'Tronco': (20, 8, 0), 'Cabeca': (14, 0, 0), 'BracoDireito': (-52, 0, 8), 'AntebracoDireito': (-8, 0, 0), 'BracoEsquerdo': (12, 0, -30), 'AntebracoEsquerdo': (-30, 0, 0), 'PernaEsquerdo': (-18, 0, 0), 'PernaDireito': (14, 0, 0)}, {'Quadril': (0, -1.4, 0)})
    b.photo('raio', (30, 90), 8, 640, 1.3)
    b.pose({'Tronco': (-14, 0, 0), 'Cabeca': (-24, 0, 0), 'BracoDireito': (-150, 0, 34), 'BracoEsquerdo': (-150, 0, -34), 'AntebracoDireito': (-20, 0, 0), 'AntebracoEsquerdo': (-20, 0, 0)})
    b.photo('escudo', (20,), 8, 640, 1.3)
    b.pose({'PernaDireito': (-58, 0, 6), 'Tronco': (-8, 0, 7), 'BracoDireito': (-30, 0, 40), 'BracoEsquerdo': (-30, 0, -40)})
    b.photo('pisada', (40,), 8, 640, 1.3)
