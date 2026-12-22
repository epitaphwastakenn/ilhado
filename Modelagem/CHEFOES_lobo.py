from CHEFOES_escultor import *

b = Boss('lobo_alfa')
b.hot = {'Crystal': 'WaterShallow', 'Ice': 'SlimeLight', 'Frost': 'Goo', 'GhostBlue': 'SlimeLight', 'Xp': 'Goo'}
rng = random.Random(33)
coat, night, pale, mid = tone['ghostDeep'], 'SlateDark', tone['furShade'], tone['furDeep']

corpo = b.part('Corpo', None, (0, 5.4, 0))
cabeca = b.part('Cabeca', 'Corpo', (0, 6.8, 3.6))
mandibula = b.part('Mandibula', 'Cabeca', (0, 6.85, 5.2))
cauda = b.part('Cauda', 'Corpo', (0, 6.0, -4.4))
ponta = b.part('PontaCauda', 'Cauda', (0, 6.3, -6.9))
sides = {-1: 'Esquerda', 1: 'Direita'}
frente = {s: b.part('PataFrente' + n, 'Corpo', (s * 1.35, 5.4, 2.4)) for s, n in sides.items()}
canela = {s: b.part('CanelaFrente' + n, 'PataFrente' + n, (s * 1.45, 3.0, 2.6)) for s, n in sides.items()}
tras = {s: b.part('PataTras' + n, 'Corpo', (s * 1.35, 5.4, -3.0)) for s, n in sides.items()}
jarrete = {s: b.part('CanelaTras' + n, 'PataTras' + n, (s * 1.45, 2.4, -3.9)) for s, n in sides.items()}


def flame(geo, p, d, length, width, bend, colors=('GhostBlue', 'Crystal')):
    p, d = vec(p), vec(d).normalized()
    bend = vec(bend)
    points = [p, p + d * length * 0.33 + bend * 0.12, p + d * length * 0.68 + bend * 0.45, p + d * length + bend]
    geo.tube(points, [width * 0.42, width * 0.5, width * 0.3, 0.0], lambda t, k: colors[0] if t < 0.52 else colors[1], 5, 7, 40, 0.5)


s = Sdf(0.15)
s.ball((0, 5.55, 1.75), (1.72, 2.15, 2.25))
s.ball((0, 5.75, -1.0), (1.22, 1.35, 2.3), k=0.7)
s.ball((0, 5.7, -3.0), (1.45, 1.6, 1.65), k=0.6)
s.cap((0, 6.3, 2.0), (0, 7.35, 4.1), 1.5, 1.12, k=0.6)
s.ball((0.95, 6.6, 1.9), (0.8, 1.1, 1.2), k=0.5, sym=True)
s.ball((0, 4.3, 2.6), (0.95, 0.9, 1.1), k=0.6)
body = Geo().sculpt(s, 1500, coat, [(lambda p: 6.75 - p[:, 1] + 0.25 * np.sin(p[:, 2] * 3.1) + 0.12 * p[:, 2], night), (lambda p: p[:, 1] - 4.55 + 0.2 * np.sin(p[:, 2] * 4.0), mid)], 180, True)
corpo.put(body)
soul = Sdf(0.14)
soul.ball((0, 5.35, -0.1), (1.62, 1.3, 1.75))
corpo.glow.sculpt(soul, 260, 'Crystal', [(lambda p: p[:, 1] - 5.0 + 0.3 * np.sin(p[:, 2] * 5), 'GhostBlue')], 180, True)
for side in (-1, 1):
    for i, z in enumerate((1.35, 0.68, 0.0, -0.68, -1.34)):
        reach = 1.0 - 0.06 * i
        arc = []
        for a in np.linspace(0.12, 2.35, 9):
            way = Vector((side * math.sin(a), math.cos(a), 0))
            hit = s.cast((0, 5.5, z - 0.16 * a), way, 4)
            deep_ = soul.cast((0, 5.5, z - 0.16 * a), way, 4)
            arc.append(hit if (hit - Vector((0, 5.5, 0))).length > (deep_ - Vector((0, 5.5, 0))).length else deep_)
        arc = [p + Vector((side * 0.05, 0, 0)) for p in arc]
        corpo.tube(arc, [0.2, 0.19, 0.17, 0.14, 0.05], 'Bone', 6, 0, 60, 0.75)
for i in range(11):
    z = 2.6 - i * 0.62
    top = s.cast((0, 5.7, z), (0, 1, 0), 5)
    corpo.rock(top + Vector((0, 0.02, 0)), (0.5, 0.42, 0.5), i, 'Bone', (0, 0, 0), 4, 0.06)
    corpo.fang(top + Vector((0, 0.1, 0)), (0, 1, -0.75), 0.2, 1.15 - 0.045 * i, 'Bone', (0, 0, -0.22), 5, 'MummyCloth')


def fur(target, geo, spacing, length, width, color, keep, flow, seed, tip=None):
    for p, n in surface(geo, spacing, seed, keep):
        d = vec(flow)
        d = d - n * d.dot(n)
        if d.length < 0.1: continue
        size = rng.uniform(0.85, 1.15)
        target.tuft(p - n * 0.1, d.normalized() + n * 0.24, n, length * size, width * size, color(p) if callable(color) else color, tip, 0.22, 0.32)


fur(corpo, body, 0.66, 1.35, 0.86, lambda p: night if p.y > 6.55 else coat, lambda p, n: (p.z > 1.35 or p.z < -1.75) and p.y > 4.2 and abs(p.x) > 0.25, (0, -0.42, -1), 5)
juba = [b.part('Juba%d' % r, 'Corpo', (0, 6.3, z)) for r, z in enumerate((3.75, 3.05, 2.3))]
for side in (-1, 1):
    for r, (z, y0, count) in enumerate(((3.75, 7.2, 6), (3.05, 6.95, 7), (2.3, 6.6, 7))):
        for i in range(count):
            a = 0.25 + i * 2.35 / count
            way = Vector((side * math.sin(a), math.cos(a), 0))
            hit = s.cast((0, y0 - 0.35, z), way, 5)
            corpo.tuft(hit - way * 0.15, way * 0.62 + Vector((0, -0.12, -1)), way, 1.75 - r * 0.1, 1.05, night if a < 1.2 else coat, None, 0.12, 0.34)
            if i < 5: flame(juba[r].glow, hit - way * 0.1 + Vector((0, 0, -0.35)), way * 0.75 + Vector((0, 0.25, -1)), 2.3 - 0.17 * i - 0.18 * r, 0.62, Vector((0, 0.75, -0.35)), ('GhostBlue', 'Crystal') if (i + r) % 2 else ('Crystal', 'Frost'))
for r, z in enumerate((3.6, 2.9, 2.1, 1.3)): flame(juba[min(r, 2)].glow, s.cast((0, 6, z), (0, 1, 0), 5) - Vector((0, 0.1, 0)), (0, 1, -0.75), 2.2, 0.62, (0, 0.55, -0.75), ('Crystal', 'Frost'))

h = Sdf(0.1)
h.ball((0, 7.75, 4.65), (1.12, 1.02, 1.3))
h.tube([(0, 7.55, 5.3), (0, 7.42, 6.4), (0, 7.28, 7.35)], [0.82, 0.62, 0.5], count=7, k=0.4)
h.cap((0.25, 8.05, 5.75), (0.95, 8.4, 5.05), 0.24, 0.27, k=0.18, sym=True)
h.ball((0.95, 7.45, 4.95), (0.5, 0.52, 0.75), k=0.3, sym=True)
h.cap((0, 7.95, 5.6), (0, 7.68, 7.2), 0.24, 0.2, k=0.16)
h.ball((0, 7.55, 7.62), (0.34, 0.27, 0.27), k=0.1)
h.ball((0.62, 7.92, 5.72), (0.36, 0.26, 0.4), op='-', k=0.07, sym=True)
h.ball((0.19, 7.5, 7.86), (0.12, 0.14, 0.16), op='-', k=0.04, sym=True)
h.box((0, 6.4, 6.6), (3, 1.0, 4), r=0.02, op='-', k=0.1)
h.ball((0.72, 7.15, 6.25), (0.2, 0.17, 0.6), op='-', k=0.08, sym=True)


def mask(p): return np.where(p[:, 1] > 6.7, 4.62 - p[:, 2] + 0.9 * np.maximum(0, 7.72 - p[:, 1]) + 0.13 * np.sin(p[:, 0] * 11) + 0.1 * np.sin(p[:, 1] * 9), 3.0)


skullHead = Geo().sculpt(h, 1500, night, [(lambda p: 7.35 - p[:, 1] - 0.3 * np.abs(p[:, 0]), night), (mask, 'Bone'), (lambda p: np.where(p[:, 2] > 5.0, np.sqrt(((np.abs(p[:, 0]) - 0.62) / 0.4) ** 2 + ((p[:, 1] - 7.93) / 0.29) ** 2) - 1, 3.0), 'gooDeep' if False else tone['gooDeep']), (lambda p: np.where(p[:, 2] > 7.62, np.sqrt((p[:, 0] / 0.4) ** 2 + ((p[:, 1] - 7.52) / 0.2) ** 2) - 1, 3.0), 'Black'), (lambda p: p[:, 1] - 6.96 + np.where(p[:, 2] < 5.0, 2, 0), tone['gooDeep'])], 60, True)
cabeca.put(skullHead)
for side in (-1, 1):
    cabeca.glow.ball((side * 0.62, 7.92, 5.52), (0.27, 0.19, 0.2), 'Xp', (0, side * 14, side * 18), 2)
    cabeca.glow.ball((side * 0.66, 7.92, 5.66), (0.11, 0.11, 0.09), 'White', detail=1)
    flame(cabeca.glow, (side * 0.82, 7.98, 5.42), (side * 0.75, 0.42, -0.7), 1.25, 0.3, (0, 0.35, -0.3), ('Xp', 'Crystal'))
    ear = [Vector((side * 0.62, 8.35, 4.5)), Vector((side * 0.98, 9.25, 4.28)), Vector((side * 1.18, 10.1, 3.78))]
    cabeca.tube(ear, [0.48, 0.38, 0.02], night, 6, 6, 40, 0.42, up=(side, 0, 0.2))
    cabeca.tube([p + Vector((side * 0.05, -0.02, 0.17)) for p in ear[:2]] + [Vector((side * 1.12, 9.8, 4.02))], [0.27, 0.22, 0.0], mid, 5, 5, 40, 0.35, up=(side, 0, 0.2))
    cabeca.fang((side * 0.36, 7.0, 7.28), (side * 0.1, -1, 0.06), 0.15, 0.78, 'CharTeeth', (0, 0, -0.14), 6)
    for i, (z, l) in enumerate(((6.95, 0.26), (6.68, 0.3), (6.4, 0.42), (6.1, 0.34), (5.82, 0.28))): cabeca.fang((side * (0.42 + 0.05 * i), 7.0, z), (side * 0.08, -1, 0), 0.1, l, 'CharTeeth', (0, 0, 0), 5)
    cabeca.fang((side * 0.14, 7.02, 7.62), (0, -1, 0.1), 0.07, 0.24, 'CharTeeth', (0, 0, 0), 5)
    for i, (y, z, l) in enumerate(((8.35, 4.35, 1.5), (7.85, 4.5, 1.7), (7.35, 4.62, 1.75), (6.95, 4.7, 1.45))):
        cabeca.tuft((side * (0.82 + 0.09 * math.sin(i * 1.3)), y, z), (side * 0.72, -0.12 - 0.12 * i, -0.9), (side, 0.3 - 0.2 * i, 0.3), l, 0.9, night if i < 2 else coat, None, 0.15, 0.36)
        if i in (1, 2): flame(cabeca.glow, (side * 1.05, y, z - 0.35), (side * 0.85, 0.05, -0.9), 1.9, 0.42, (0, 0.5, -0.2), ('GhostBlue', 'Crystal'))
for i in range(5): cabeca.tuft((0.24 * (i % 2 * 2 - 1) if i else 0, 8.72 - 0.05 * i, 4.9 - i * 0.32), (0, 0.55, -0.95), (0, 1, 0.3), 1.35, 0.72, night, None, 0.18, 0.36)
crack = [(0.12, 8.42, 5.62), (0.3, 8.25, 5.95), (0.18, 7.98, 6.3), (0.36, 7.8, 6.7)]
cabeca.tube([h.cast(Vector((0, 7.4, p[2])), Vector((p[0], p[1] - 7.4, 0)), 3) for p in crack], [0.02, 0.045, 0.045, 0.02], tone['gooDeep'], 4, 0, 60)

j = Sdf(0.09)
j.tube([(0.62, 6.95, 5.0), (0.5, 6.62, 5.7), (0.36, 6.5, 6.6), (0.16, 6.52, 7.25)], [0.36, 0.33, 0.28, 0.24], count=9, sym=True)
j.ball((0, 6.5, 6.3), (0.42, 0.2, 1.05), k=0.15)
j.ball((0, 6.45, 7.2), (0.34, 0.24, 0.27), k=0.12)
mandibula.sculpt(j, 480, 'Bone', [(lambda p: p[:, 2] - 5.6 + 0.12 * np.sin(p[:, 1] * 12), night), (lambda p: 6.62 - p[:, 1] + 3 * np.maximum(0, np.abs(p[:, 0]) - 0.34) + np.where(p[:, 2] < 5.6, 3, 0), tone['gooDeep'])], 60, True)
mandibula.glow.ball((0, 6.78, 5.35), (0.42, 0.22, 0.5), 'Xp', detail=1)
mandibula.tube([(0, 6.72, 5.5), (0, 6.75, 6.4), (0.04, 6.72, 7.05)], [0.3, 0.28, 0.12], 'SlimeDark', 6, 6, 60, 0.4)
for side in (-1, 1):
    mandibula.fang((side * 0.27, 6.66, 7.2), (side * 0.12, 1, 0.08), 0.12, 0.62, 'CharTeeth', (0, 0, -0.12), 6)
    for i, (z, l) in enumerate(((6.85, 0.22), (6.58, 0.28), (6.3, 0.34), (6.0, 0.26))): mandibula.fang((side * (0.36 + 0.05 * i), 6.72, z), (side * 0.06, 1, 0), 0.085, l, 'CharTeeth', (0, 0, 0), 5)
for i in range(3): flame(mandibula.glow, ((i - 1) * 0.18, 6.35, 6.9 - 0.25 * abs(i - 1)), ((i - 1) * 0.3, -1, -0.45), 0.85, 0.26, (0, -0.05, -0.35), ('GhostBlue', 'Crystal'))

t = Sdf(0.13)
t.tube([(0, 6.0, -4.0), (0, 6.15, -5.0), (0, 6.3, -6.2), (0, 6.32, -7.1)], [0.5, 0.62, 0.78, 0.7], count=8)
tail = Geo().sculpt(t, 240, night, [], 180)
cauda.put(tail)
rows(cauda, (0, 6.05, -4.5), (0, 6.3, -6.7), [0.42, 0.6, 0.72], 4, 7, 1.55, 0.86, lambda k, p: night if p.y > 6.1 else coat, 3, 0.32, 0.3)
for i in range(7):
    a = i * 2 * math.pi / 7
    ponta.tuft((math.cos(a) * 0.42, 6.3 + math.sin(a) * 0.42, -7.0), (math.cos(a) * 0.32, math.sin(a) * 0.32, -1), (math.cos(a), math.sin(a), 0), 1.7, 0.85, coat, None, 0.05, 0.4)
chama = b.part('ChamaCauda', 'PontaCauda', (0, 6.32, -7.1))
for i, (a, l, w) in enumerate(((1.57, 3.7, 0.95), (0.7, 3.1, 0.8), (2.44, 3.1, 0.8), (0, 2.7, 0.75), (3.14, 2.7, 0.75), (-0.9, 2.5, 0.7), (-2.2, 2.5, 0.7), (-1.57, 2.2, 0.7))):
    flame(chama.glow, (math.cos(a) * 0.3, 6.32 + math.sin(a) * 0.3, -7.15), (math.cos(a) * 0.42, math.sin(a) * 0.36 + 0.08, -1), l, w, (0, 0.62, -0.1), ('GhostBlue', 'Crystal') if i % 2 else ('Crystal', 'Frost'))


def paw(geo, glow, x, z):
    c = Sdf(0.085)
    c.ball((x, 0.42, z), (0.58, 0.4, 0.66))
    for k in range(4): c.ball((x - 0.42 + k * 0.28, 0.3, z + 0.62 - abs(k - 1.5) * 0.1), (0.2, 0.27, 0.36), k=0.07)
    c.cut((0, 0.0, 0), (0, -1, 0), 0.02)
    geo.sculpt(c, 300, mid, [(lambda p: p[:, 1] - 0.13, night)], 60)
    for k in range(4): glow.fang((x - 0.42 + k * 0.28, 0.3, z + 0.9 - abs(k - 1.5) * 0.1), (0, -0.05, 1), 0.1, 0.42, 'Crystal', (0, -0.16, 0), 5, 'Frost')


for side in (-1, 1):
    x = side
    c = Sdf(0.13)
    c.ball((x * 1.42, 5.1, 2.3), (0.82, 1.5, 1.15))
    c.cap((x * 1.45, 4.4, 2.4), (x * 1.45, 3.0, 2.6), 0.74, 0.5, k=0.4)
    geo = Geo().sculpt(c, 360, coat, [(lambda p: 6.0 - p[:, 1], night)], 180)
    frente[side].put(geo)
    fur(frente[side], geo, 0.62, 1.15, 0.8, lambda p: night if p.y > 5.7 else coat, lambda p, n: p.x * x > 1.3 and p.y > 3.2, (0, -1, -0.45), 11 + x)
    c = Sdf(0.1)
    c.tube([(x * 1.45, 3.1, 2.55), (x * 1.45, 1.9, 2.72), (x * 1.45, 0.6, 2.8)], [0.5, 0.38, 0.36], count=6)
    canela[side].sculpt(c, 240, coat, [(lambda p: p[:, 1] - 1.35 + 0.16 * np.sin(p[:, 0] * 9 + p[:, 2] * 7), mid)], 180)
    paw(canela[side], canela[side].glow, x * 1.45, 3.05)
    canela[side].tuft((x * 1.45, 3.1, 2.2), (0, -0.7, -1), (0, 0.4, -1), 1.1, 0.6, night, None, 0.1, 0.4)
    for i in range(3): flame(canela[side].glow, (x * 1.45 + (i - 1) * 0.24, 0.95 + 0.42 * i, 2.45), ((i - 1) * 0.3, 0.35, -1), 1.35 - 0.12 * i, 0.36, (0, 0.5, -0.1), ('GhostBlue', 'Crystal'))
    c = Sdf(0.13)
    c.ball((x * 1.35, 4.75, -2.85), (0.9, 1.7, 1.45))
    c.cap((x * 1.42, 3.9, -3.0), (x * 1.45, 2.4, -3.9), 0.86, 0.44, k=0.4)
    geo = Geo().sculpt(c, 380, coat, [(lambda p: 5.75 - p[:, 1], night)], 180)
    tras[side].put(geo)
    fur(tras[side], geo, 0.64, 1.2, 0.82, lambda p: night if p.y > 5.5 else coat, lambda p, n: p.x * x > 1.25 and p.y > 2.9, (0, -1, -0.5), 17 + x)
    c = Sdf(0.1)
    c.tube([(x * 1.45, 2.5, -3.9), (x * 1.45, 1.5, -3.75), (x * 1.45, 0.6, -3.3)], [0.44, 0.35, 0.35], count=6)
    jarrete[side].sculpt(c, 220, coat, [(lambda p: p[:, 1] - 1.35 + 0.16 * np.sin(p[:, 0] * 9 + p[:, 2] * 7), mid)], 180)
    paw(jarrete[side], jarrete[side].glow, x * 1.45, -3.05)
    jarrete[side].tuft((x * 1.45, 2.65, -4.1), (0, -0.1, -1), (0, 1, -0.3), 0.8, 0.5, night, None, 0.1, 0.4)
    for i in range(3): flame(jarrete[side].glow, (x * 1.45 + (i - 1) * 0.24, 0.95 + 0.4 * i, -3.75), ((i - 1) * 0.3, 0.35, -1), 1.3 - 0.12 * i, 0.36, (0, 0.5, -0.1), ('GhostBlue', 'Crystal'))

eco = b.part('Eco', None, (0, 0, 0), local=True, prop=True)
dash = {'Cabeca': (6, 0, 0), 'Mandibula': (28, 0, 0), 'Cauda': (-40, 0, 0), 'PontaCauda': (-10, 0, 0)}
for side, name in sides.items():
    dash['PataFrente' + name] = (-62, 0, 0)
    dash['CanelaFrente' + name] = (8, 0, 0)
    dash['PataTras' + name] = (62, 0, 0)
    dash['CanelaTras' + name] = (-6, 0, 0)
vertices, tris = b.fuse([n for n in b.parts if n != 'Eco'], dash, {}, 0.17, 1500)
eco.mesh(vertices, tris, 'GhostBlue', 180)

b.save()
if argument() != 'rapido':
    b.pose()
    b.photo('base', zoom=1.35)
    b.photo('rosto', (0, 38, 90), 4, 640, focus=(0, 7.6, 5.6), reach=2.9)
    b.photo('eco', (60,), props=True)
    b.pose({'Corpo': (2, 0, 0), **dash}, {'Corpo': (0, -0.3, 0)})
    b.photo('investida', (40, 100), 8, 640, 1.3)
    sit = {'Corpo': (-26, 0, 0), 'Cabeca': (-48, 0, 0), 'Mandibula': (34, 0, 0), 'Cauda': (10, 10, 0), 'PontaCauda': (8, 0, 0)}
    for name in sides.values(): sit.update({'PataFrente' + name: (26, 0, 0), 'PataTras' + name: (-34, 0, 0), 'CanelaTras' + name: (70, 0, 0)})
    b.pose(sit, {'Corpo': (0, -0.9, 0)})
    b.photo('uivo', (40, 90), 8, 640, 1.3)
