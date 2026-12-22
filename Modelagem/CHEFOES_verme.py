from CHEFOES_escultor import *

b = Boss('verme_areia')
rng = random.Random(66)
flesh, dark, plate, rim, under, edge_ = 'WormDark', 'CharMouth', 'DesertVarnish', 'ScorpionDark', 'SandstoneDark', 'Sandstone'

cabeca = b.part('Cabeca', None, (0, 0, 0))
olhos = b.part('Olhos', 'Cabeca', (0, 0, 0))
furia = b.part('Furia', 'Cabeca', (0, 0, 0))


def round_(a, r, z): return Vector((math.sin(a) * r, math.cos(a) * r, z))


def scale_(geo, a, spanA, stations, thick, color, edge, ridge=0.05, columns=7):
    grid = []
    for z, r in stations:
        line = []
        for c in range(columns):
            u = 2 * c / (columns - 1) - 1
            tuck = 1 - 0.035 * u * u + ridge * max(0, 1 - abs(u) * 2.4)
            line.append(round_(a + u * spanA * 0.5, r * tuck, z + 0.0))
        grid.append(line)
    last = len(stations) - 2
    middle = round_(a, stations[1][1] * 0.6, stations[1][0])
    cloth(geo, grid, lambda t, u, r, c: edge if r >= last else color, thick, 26, lambda p: Vector((p.x, p.y, 0)), rim)


body = [(2.3, -2.35), (2.42, -1.9), (2.28, -1.45), (2.45, -0.95), (2.3, -0.45), (2.42, 0.1), (2.36, 0.65), (2.2, 1.05)]
cabeca.loft([[round_(k * math.pi / 9, r, z) for k in range(18)] for r, z in body], lambda i, k: flesh if i % 2 else dark, 60, True, (True, False))
cabeca.lathe([(2.34, 0), (2.28, 0.45), (2.08, 0.9), (1.72, 1.3), (1.15, 1.68), (0.0, 1.9)], lambda i, k: flesh if i % 2 else dark, 18, 60, Matrix.Translation((0, 0, -1.7)) @ Matrix.Rotation(math.radians(-90), 4, 'X'))
for row, (z0, z1, r0, r1, count) in enumerate(((-2.35, -3.05, 2.3, 2.08, 9), (-2.8, -3.6, 1.98, 1.35, 7))):
    for k in range(count): scale_(cabeca, (k + 0.5 * row) * 2 * math.pi / count, 2 * math.pi / count * 1.1, [(z0, r0), ((z0 + z1) / 2, (r0 + r1) / 2 + 0.16), (z1, r1)], 0.12, plate, edge_, 0.03, 5)
for row, (z0, z1, r0, r1, count, turn_) in enumerate(((1.15, -0.35, 2.42, 2.86, 9, 0.0), (0.0, -1.5, 2.44, 2.94, 9, 0.5), (-1.15, -2.75, 2.42, 2.9, 9, 0.0))):
    for k in range(count):
        a = (k + turn_) * 2 * math.pi / count
        low = math.cos(a) < -0.5
        mid = (z0 + z1) / 2
        scale_(cabeca, a, 2 * math.pi / count * 1.12, [(z0, r0), (mid + 0.2, (r0 + r1) / 2 + 0.05), (z1 + 0.28, r1), (z1, r1 + 0.05)], 0.16, under if low else plate, edge_)
for k in range(12):
    a = (k + 0.5) * math.pi / 6
    if math.cos(a) < -0.8: continue
    big = k % 2 == 0
    root = round_(a, 2.62, -0.35 if big else -1.55)
    out = round_(a, 1, 0)
    l = (2.5 if big else 1.6) * (1.12 if math.cos(a) > 0.6 else 0.9)
    cabeca.tube([root - out * 0.25, root + out * l * 0.28 + Vector((0, 0, -l * 0.28)), root + out * l * 0.42 + Vector((0, 0, -l * 0.72)), root + out * l * 0.3 + Vector((0, 0, -l * 1.12))], [0.42, 0.34, 0.2, 0.0], lambda t, s: 'StoneDust' if t < 0.2 else 'Bone' if t < 0.72 else 'BrassDark', 7, 9, 40, bumps=lambda t, i: 1.0 + 0.09 * (i % 2) if t < 0.6 else 1.0)

funnel = [(2.2, 1.05), (2.36, 1.32), (2.22, 1.55), (1.92, 1.42), (1.62, 0.9), (1.3, 0.2), (1.0, -0.6), (0.75, -1.2)]
cabeca.loft([[round_(k * math.pi / 10, r * (1 + 0.025 * (k % 2)), z) for k in range(20)] for r, z in funnel], lambda i, k: 'Meat' if i < 3 else 'CharTongue' if (i + k // 2) % 2 and i < 5 else 'Meat' if i < 5 else dark, 50, True, (False, False))
start = len(cabeca.f) - 20 * (len(funnel) - 1)
for i in range(start, len(cabeca.f)):
    f = cabeca.f[i]
    pts = [cabeca.v[j] for j in f]
    n = (pts[1] - pts[0]).cross(pts[2] - pts[0])
    center = sum(pts, Vector()) / 4
    ring = (i - start) // 20
    want = Vector((center.x, center.y, 0)).normalized() * (1 if ring < 2 else -1) + Vector((0, 0, 0.6))
    if n.dot(want) < 0: cabeca.f[i] = f[::-1]
cabeca.glow.lathe([(0.0, 0.0), (0.8, 0.02), (0.78, 0.06), (0.0, 0.12)], 'Ember', 14, 40, Matrix.Translation((0, 0, -1.08)) @ Matrix.Rotation(math.radians(90), 4, 'X'))
for ring, (r, z, count, l, w) in enumerate(((2.0, 1.44, 18, 0.95, 0.2), (1.68, 1.0, 16, 0.78, 0.17), (1.36, 0.36, 14, 0.62, 0.14), (1.08, -0.4, 11, 0.46, 0.12))):
    for k in range(count):
        a = (k + 0.5 * (ring % 2)) * 2 * math.pi / count + ring * 0.12
        root = round_(a, r, z)
        cabeca.fang(root, round_(a, -0.72, 0.62), w, l * (1.0 if k % 3 else 1.28), 'Bone', round_(a, -0.18, -0.1) * l, 5, 'CharTeeth', 4)

for side in (-1, 1):
    base = side * math.pi / 2
    for e, (da, z, r) in enumerate(((0.0, 0.42, 0.36), (0.24, -0.05, 0.27), (-0.24, -0.02, 0.27), (0.13, 0.86, 0.2), (-0.13, 0.88, 0.2))):
        p = round_(base + da, 2.66, z)
        out = round_(base + da, 1, 0)
        cabeca.ball(p - out * 0.02, (r * 1.45, r * 1.45, r * 1.45), dark, detail=1)
        olhos.ball(p + out * r * 0.72, r, 'Fire', detail=2)
        olhos.ball(p + out * r * 1.55, (r * 0.32, r * 0.32, r * 0.7), 'Flash', detail=1)
for k in range(9):
    a = (k + 0.5) * 2 * math.pi / 9
    furia.tube([round_(a, 2.62, 1.0), round_(a, 2.78, 0.2), round_(a, 2.92, -0.3)], [0.05, 0.12, 0.06], 'Fire', 5, 6)
    furia.tube([round_(a + math.pi / 9, 2.62, -0.2), round_(a + math.pi / 9, 2.84, -0.9), round_(a + math.pi / 9, 3.0, -1.45)], [0.05, 0.12, 0.06], 'Fire', 5, 6)
furia.ring((0, 0, 1.6), (0, 0, 1), 2.12, 0.09, 'Ember', 24, 5)

petal = Geo()
c = Sdf(0.11)
c.ball((0, 0.02, 0.1), (0.95, 0.5, 0.62))
c.ball((0, 0.12, 1.5), (1.34, 0.46, 1.75), k=0.35)
c.tube([(0, 0.08, 2.5), (0, -0.12, 3.3), (0, -0.72, 3.95)], [0.62, 0.36, 0.04], count=7, k=0.35)
c.cap((0, 0.48, 0.2), (0, 0.4, 2.9), 0.2, 0.12, k=0.18)
c.cap((0.72, 0.36, 0.4), (0.42, 0.34, 2.5), 0.14, 0.09, k=0.14, sym=True)
c.ball((0, -0.5, 1.5), (1.05, 0.52, 1.5), op='-', k=0.12)
petal.sculpt(c, 980, plate, [(lambda p: p[:, 1] - 0.03 + 0.05 * p[:, 2] + 0.12 * np.abs(p[:, 0]), 'Meat'), (lambda p: np.sqrt((p[:, 0] / 0.42) ** 2 + ((p[:, 2] - 1.4) / 1.2) ** 2) - 1 + np.where(p[:, 1] > 0.0, 3, 0), 'CharTongue'), (lambda p: 3.05 - p[:, 2], 'Bone')], 50, True)
for side in (-1, 1):
    for i in range(7):
        t = i / 6
        x = 1.16 * math.sin(math.pi * (0.24 + 0.52 * t)) - 0.12 * t
        petal.fang((side * x, -0.02 - 0.08 * t, 0.42 + 2.35 * t), (-side * 0.42, -1, 0.15), 0.15, 0.6 + 0.24 * math.sin(math.pi * t), 'Bone', (0, 0, 0.05), 5, 'CharTeeth')
    petal.fang((side * 0.95, 0.38, 0.85), (side * 0.75, 0.7, -0.5), 0.22, 0.95, 'Bone', (0, 0, -0.25), 6, 'BrassDark')
for i, l in enumerate((1.15, 0.95, 0.72)): petal.fang((0, 0.52 - 0.05 * i, 0.55 + 0.85 * i), (0, 1, -0.55), 0.24 - 0.03 * i, l, 'Bone', (0, 0, -0.28), 6, 'BrassDark')
for i in range(4):
    rest = Matrix.Rotation(math.radians(45 + i * 90 - 90), 4, 'Z') @ turn((12, 0, 0))
    a = math.radians(45 + i * 90)
    jaw = b.part('Mandibula%d' % i, 'Cabeca', (math.cos(a) * 2.15, math.sin(a) * 2.15, 1.25), rest, True)
    jaw.put(petal)

segment = Geo()
tube_ = [(0.86, 0.6), (0.95, 0.42), (0.87, 0.22), (0.96, 0.0), (0.87, -0.22), (0.95, -0.42), (0.86, -0.6)]
segment.loft([[round_(k * math.pi / 8, r, z) for k in range(16)] for r, z in tube_], lambda i, k: flesh if i % 2 else dark, 60)
segment.ball((0, 0, 0.25), (0.86, 0.86, 0.62), flesh, detail=2)
for k in range(8):
    a = k * math.pi / 4
    low = math.cos(a) < -0.6
    scale_(segment, a, math.pi / 4 * 1.14, [(0.5, 0.95), (0.05, 1.07), (-0.55, 1.16), (-0.74, 1.18)], 0.06, under if low else plate, edge_, 0.05, 5)
for a, l, r in ((0, 0.86, 0.17), (0.78, 0.5, 0.12), (-0.78, 0.5, 0.12)):
    root = round_(a, 1.08, -0.1)
    segment.fang(root, round_(a, 1, -0.75), r, l, 'Bone', round_(a, -0.12, -0.12), 6, 'BrassDark', 4)
for side in (-1, 1): segment.tube([round_(side * 2.2, 1.0, 0.2), round_(side * 2.28, 1.3, 0.12), round_(side * 2.5, 1.42, -0.05)], [0.1, 0.075, 0.0], lambda t, k: rim if t < 0.5 else 'Bone', 5, 5, 40)

tailGeo = Geo()
taper = [(0.98, 0.6), (0.92, 0.3), (0.98, 0.05), (0.78, -0.25), (0.84, -0.45), (0.6, -0.8), (0.64, -0.98), (0.36, -1.45), (0.12, -1.85)]
tailGeo.loft([[round_(k * math.pi / 7, r, z) for k in range(14)] for r, z in taper], lambda i, k: flesh if i % 2 else dark, 60)
for z0, z1, r0, r1, count in ((0.5, -0.5, 1.0, 1.12, 7), (-0.2, -1.05, 0.84, 0.9, 6), (-0.75, -1.55, 0.62, 0.64, 5)):
    for k in range(count): scale_(tailGeo, k * 2 * math.pi / count, 2 * math.pi / count * 1.14, [(z0, r0), ((z0 + z1) / 2, (r0 + r1) / 2 + 0.03), (z1, r1)], 0.06, plate, edge_, 0.05, 5)
for a, l in ((0, 1.5), (2.1, 1.15), (-2.1, 1.15)): tailGeo.tube([round_(a, 0.14, -1.55), round_(a, 0.5, -2.0), round_(a, 0.42, -1.75 - l * 0.75), round_(a, 0.1, -1.75 - l)], [0.16, 0.15, 0.09, 0.0], lambda t, k: 'Bone' if t < 0.7 else 'BrassDark', 6, 8, 40)
for i in range(3): tailGeo.fang((0, 0.98 - 0.24 * i, -0.1 - 0.5 * i), (0, 1, -0.8), 0.14, 0.66 - 0.12 * i, 'Bone', (0, 0, -0.1), 6, 'BrassDark')

sizes = {}
for i in range(13):
    t = i / 12
    r = 2.45 + (0.85 - 2.45) * t ** 1.3
    part = b.part('Segmento%d' % i, None, (0, 0, -2.4 - i * 1.8), local=True)
    part.put(tailGeo if i == 12 else segment) if i in (0, 12) else None
    sizes['Segmento%d' % i] = (r, r, 1.2 if i == 12 else 1.8 / 1.1 * 1.08)

duna = b.part('Duna', None, (0, 0, 0), local=True, prop=True)
d = Sdf(0.26)
d.ball((0, -0.45, 0.2), (3.0, 1.35, 5.0))
d.ball((0, 0.1, 1.9), (1.9, 1.0, 2.2), k=0.8)
for i in range(8):
    a = i * 2 * math.pi / 8
    d.ball((math.sin(a) * 2.2, 0.0, math.cos(a) * 3.9), (0.95, 0.6, 1.1), k=0.5)
d.warp(lambda p, v: v + 0.09 * np.sin(p[..., 2] * 2.8 + np.sin(p[..., 0] * 1.3)))
d.cut((0, -0.3, 0), (0, -1, 0))
duna.sculpt(d, 560, 'DesertSand', [(lambda p: p[:, 1] - 0.25 - 0.12 * np.sin(p[:, 0] * 2 + p[:, 2]), 'DuneShadow'), (lambda p: 0.85 - p[:, 1], 'DuneLight')], 180)
for i in range(9):
    a = i * 2 * math.pi / 9 + 0.2
    duna.rock((math.sin(a) * 2.6, 0.3, math.cos(a) * 4.6), (0.9, 0.72, 0.8), i, 'Sandstone' if i % 2 else 'SandstoneDark', (i * 23, i * 61, 10), 6, 0.07)

b.save()
if argument() != 'rapido':
    for i in range(1, 12):
        source, _ = b.objects['Segmento0']
        copy = source.copy()
        bpy.context.scene.collection.objects.link(copy)
        b.objects['Segmento%d' % i] = (copy, b.parts['Segmento%d' % i])

    def bend(kind):
        shift, angles = {}, {}
        for i in range(13):
            d = 2.4 + i * 1.8
            if kind == 'pe':
                a = min(1.0, d / 13.0)
                z, y = -5.0 * math.sin(a * 1.75) + (0 if d < 13 else -(d - 13) * 0.0), 12 - d * 0.94
                pitch = -72 - 20 * a
            elif kind == 'salto':
                a = d / 14.0
                z, y = -14 * math.sin(a), 9.5 - 14 * (1 - math.cos(a))
                pitch = -math.degrees(a)
            else: z, y, pitch = -d, 3.0 + 0.5 * math.sin(d * 0.5), 0
            shift['Segmento%d' % i] = (0.5 * math.sin(d * 0.5), y, z + d)
            angles['Segmento%d' % i] = (pitch, 0, 0)
        return angles, shift

    opened = {'Mandibula%d' % i: (-40, 0, 0) for i in range(4)}
    a, s = bend('reto')
    b.pose({**a, 'Mandibula0': (-6, 0, 0), 'Mandibula1': (-6, 0, 0), 'Mandibula2': (-6, 0, 0), 'Mandibula3': (-6, 0, 0)}, {**s, 'Cabeca': (0, 3.2, 0)}, sizes)
    b.photo('base', (25, 80, 205), 14, zoom=1.25, hide=('Furia',))
    b.photo('boca', (12,), 4, 640, focus=(0, 3.2, 1.5), reach=5.2, hide=('Furia',))
    a, s = bend('pe')
    b.pose({**a, **opened, 'Cabeca': (28, 0, 0)}, {**s, 'Cabeca': (0, 12, 0)}, sizes)
    b.photo('erguido', (20, 75), 6, 640, 1.25, hide=('Furia',))
    a, s = bend('salto')
    b.pose({**a, **opened, 'Cabeca': (18, 0, 0)}, {**s, 'Cabeca': (0, 9.5, 0)}, sizes)
    b.photo('salto', (80, 35), 6, 640, 1.2)
    b.photo('pecas', (30,), 25, props=True)
