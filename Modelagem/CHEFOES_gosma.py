from CHEFOES_escultor import *

b = Boss('rei_gosma')
rng = random.Random(9)
light, dark, deep, shine = 'SlimeLight', 'SlimeDark', tone['gooDeep'], tone['gooShine']

corpo = b.part('Corpo', None, (0, 0, 0))
olhos = b.part('Olhos', 'Corpo', (0, 6.4, 5.0))
boca = b.part('Boca', 'Corpo', (0, 4.3, 5.1))
coroa = b.part('Coroa', None, (0, 9.25, 0))
joias = b.part('Joias', 'Coroa', (0, 9.25, 0))

s = Sdf(0.2)
s.ball((0, 4.75, 0), (5.1, 4.95, 5.1))
s.ball((0, 2.0, 0), (5.75, 2.3, 5.75), k=1.6)
for i in range(13):
    a = i * 2 * math.pi / 13 + 0.12
    r = 5.35 + 0.3 * math.sin(i * 2.3)
    size = 1.25 + 0.3 * math.sin(i * 1.7 + 1)
    s.ball((math.sin(a) * r, 0.42, math.cos(a) * r), (size, 0.62, size), k=0.55)
for i, (x, y, l) in enumerate(((-4.1, 6.2, 1.9), (4.25, 5.7, 2.2), (3.1, 7.6, 1.4), (-2.9, 7.9, 1.2), (4.9, 4.2, 1.7), (-4.95, 4.4, 1.5))):
    z = math.sqrt(max(0.1, 1 - (x / 5.2) ** 2 - ((y - 4.75) / 5.0) ** 2)) * 5.1
    s.cap((x * 0.99, y, z * 0.99), (x * 1.06, y - l, z * 1.06 + 0.1), 0.3, 0.52, k=0.55)
s.cap((0.55, 7.42, 4.85), (3.05, 8.12, 3.3), 0.5, 0.46, k=0.42, sym=True)
s.ball((3.1, 4.5, 4.35), (1.25, 1.0, 0.9), k=0.7, sym=True)
s.cap((0, 2.55, 5.35), (0, 2.5, 5.45), 1.0, k=1.0)
s.ball((0, 4.3, 6.2), (2.55, 0.95, 0.95), op='-', k=0.35)
s.ball((1.6, 6.35, 5.65), (1.35, 1.3, 0.85), op='-', k=0.3, sym=True)
s.tube([(5.0, 4.6, 1.9), (6.35, 4.5, 3.0), (6.6, 5.5, 3.7)], [0.95, 0.72, 0.68], count=7, k=0.7)
s.ball((6.62, 5.75, 3.75), (0.82, 0.78, 0.82), k=0.25)
s.cut((0, 0.0, 0), (0, -1, 0), 0.05)


def wave(p): return p[:, 1] - 2.5 - 0.42 * np.sin(np.arctan2(p[:, 0], p[:, 2]) * 5) - 0.2 * np.sin(np.arctan2(p[:, 0], p[:, 2]) * 11 + 1)


corpo.gel.sculpt(s, 3800, light, [(wave, dark), (lambda p: p[:, 1] - 0.62 - 0.12 * np.sin(np.arctan2(p[:, 0], p[:, 2]) * 7), deep)], 180)

core = Sdf(0.24)
core.ball((0, 4.3, -0.5), (3.35, 3.6, 3.3))
core.ball((0, 1.7, -0.3), (4.0, 1.5, 3.9), k=1.2)
corpo.sculpt(core, 520, deep, [], 180)
dentro = b.part('Dentro', 'Corpo', (0, 3.6, 0))
for i in range(16):
    d = Vector((rng.uniform(-1, 1), rng.uniform(-0.55, 0.75), rng.uniform(-0.35, 1))).normalized()
    if abs(d.x) < 0.3 and d.y > -0.3: continue
    hit = s.cast((0, 4.2, 0), d)
    dentro.ball(hit - d * rng.uniform(0.35, 0.7), rng.uniform(0.12, 0.27), shine, detail=1)


def inside(d, depth): return s.cast((0, 3.6, 0), Vector(d)) - Vector(d).normalized() * depth


bones = Geo()
for d, size, spin in (((0.95, -0.12, 0.75), 1.15, 25), ((-0.9, -0.28, 0.95), 1.0, -30), ((0.35, -0.42, 1), 0.95, 12), ((-1, 0.35, 0.3), 1.05, -70)):
    p = inside(d, 0.62)
    dentro.put(skull(), place(p - Vector((0, 0.5 * size, 0)), (rng.uniform(-18, 10), math.degrees(math.atan2(d[0], d[2])), spin * 0.6), size))
for d, spin in (((0.75, 0.2, 0.8), 50), ((-0.7, 0.05, 0.9), -35), ((0.9, -0.42, 0.45), 75), ((-0.35, -0.5, 1), 95), ((-1, -0.35, 0.35), 20), ((1, 0.35, 0.1), 130)):
    p = inside(d, 0.5)
    dentro.put(bone(1.3, 0.11), place(p, (0, math.degrees(math.atan2(d[0], d[2])), spin)) @ Matrix.Translation((0, -0.6, 0)))
for i in range(26):
    d = Vector((rng.uniform(-1, 1), rng.uniform(-0.75, 0.15), rng.uniform(-0.1, 1))).normalized()
    p = inside(d, rng.uniform(0.28, 0.6))
    dentro.put(Geo().lathe([(0.2, -0.035), (0.23, 0), (0.2, 0.035)], 'Coin', 9), place(p, (rng.uniform(0, 180), rng.uniform(0, 180), rng.uniform(0, 180))))

blade = Geo()
blade.slab([(-0.16, 0, 0), (0.17, 0, 0), (0.3, 1.2, 0), (0.24, 2.3, 0), (-0.12, 2.75, 0), (0.02, 1.9, 0), (-0.02, 1.0, 0)], (0, 0, 1), 0.09, 'MetalPlate', 0.03)
blade.box((0, -0.05, 0), (0.75, 0.13, 0.22), 'Gold', bevel=0.04)
blade.rod((0, -0.1, 0), (0, -0.62, 0), 0.1, 0.09, 'Leather', 7)
blade.ball((0, -0.68, 0), 0.14, 'Gold', detail=1)
dentro.put(blade, place(inside((1, 0.05, 0.55), 0.62), (12, 62, 38), 1.15))
keg = Geo()
keg.lathe([(0.52, -0.8), (0.66, -0.35), (0.7, 0), (0.66, 0.35), (0.52, 0.8)], 'PlankLight', 11)
for y in (-0.55, 0.55): keg.lathe([(0.645, y - 0.1), (0.655, y + 0.1)], 'MetalDark', 11)
dentro.put(keg, place(inside((-1, -0.05, 0.6), 0.95), (25, 20, 52), 0.95))

rows_, columns = 13, 25
sheet = []
for r in range(rows_):
    t = r / (rows_ - 1)
    line = []
    for c in range(columns):
        u = c / (columns - 1)
        lon = math.radians(108 + 144 * u)
        y = 8.35 - 7.9 * t ** 0.92
        way = Vector((math.sin(lon), 0, math.cos(lon)))
        at = s.cast((0, y, 0), way, 9)
        fold = 0.2 * t * math.sin(u * math.pi * 11) + 0.06 * math.sin(u * math.pi * 23)
        trail = max(0, t - 0.72) * 3.2 * (1 - abs(u - 0.5) * 0.7)
        line.append(at + way * (0.24 + fold + trail * 0.75))
    sheet.append(line)
cloth(corpo, sheet, lambda t, u, r, c: 'Gold' if (r >= rows_ - 2 or c == 0 or c == columns - 2) else 'ClothRed' if (c // 2) % 2 else 'Velvet', 0.12, 32, lambda p: (p.x, 0.2, p.z), None)

for layer, (radius, height, count) in enumerate(((0.62, 0.0, 26), (0.5, 0.42, 22))):
    for i in range(count):
        lon = math.radians(66 + 228 * i / (count - 1))
        way = Vector((math.sin(lon), 0, math.cos(lon)))
        sink = 0.9 * max(0, abs(180 - math.degrees(lon)) - 70) / 45
        at = s.cast((0, 8.35 + height - sink, 0), way, 9)
        corpo.tuft(at + way * 0.42 + Vector((0, 0.42, 0)), way * 0.75 + Vector((0, -1, 0)), way + Vector((0, 0.5, 0)), 1.35 - layer * 0.2, 0.95, 'ClothWhite', None, 0.25, 0.5)
        if layer == 0 and i % 2: corpo.tuft(at + way * 1.12 + Vector((0, -0.12, 0)), way * 0.62 + Vector((0, -1, 0)), way + Vector((0, 0.5, 0)), 0.55, 0.3, 'ClothBlack', None, 0.2, 0.5)
for side in (-1, 1):
    lon = math.radians(66 * side)
    way = Vector((math.sin(lon), 0, math.cos(lon)))
    at = s.cast((0, 7.5, 0), way, 9) + way * 0.72
    corpo.gloss.ball(at, (0.62, 0.62, 0.3), 'Gold', (0, math.degrees(lon), 0), 2, 40)
    corpo.glow.ball(at + way * 0.3, (0.4, 0.4, 0.22), 'Red', (0, math.degrees(lon), 0), 1, 0)
    for i in range(6):
        a = i * math.pi / 3
        off = turn((0, math.degrees(lon), 0)) @ Vector((math.cos(a) * 0.6, math.sin(a) * 0.6, 0.06))
        corpo.gloss.ball(at + off, 0.12, 'Coin', detail=1)

rod = Vector((6.68, 5.75, 3.82))
axis = Vector((0.12, 1, 0.1)).normalized()
corpo.gloss.tube([rod - axis * 3.4, rod - axis * 3.1, rod - axis * 0.2, rod + axis * 2.7], [0.16, 0.13, 0.13, 0.13], 'Gold', 8, 0, 40)
for t in (-3.35, -1.6, 1.4, 2.55): corpo.gloss.ball(rod + axis * t, (0.24, 0.17, 0.24), 'Brass', detail=1)
head = rod + axis * 3.15
corpo.glow.ball(head, 0.55, 'Magic', detail=1, crease=0)
for i in range(4):
    a = i * math.pi / 2 + 0.4
    out = Vector((math.cos(a), 0, math.sin(a)))
    corpo.gloss.tube([head - axis * 0.62 + out * 0.12, head - axis * 0.1 + out * 0.72, head + axis * 0.62 + out * 0.36, head + axis * 0.95 + out * 0.02], [0.1, 0.12, 0.1, 0.05], 'Gold', 6, 9, 50)
corpo.gloss.cone(head + axis * 0.9, axis, 0.14, 0.5, 'Gold', 6)

for side in (-1, 1):
    turnEye = (0, side * 13, 0)
    spot = Vector((side * 1.6, 6.35, 4.95))
    eye = turn(turnEye)
    olhos.ball(spot, (1.24, 1.2, 0.72), 'EyeWhite', turnEye, 3)
    olhos.ball(spot + eye @ Vector((-side * 0.18, -0.1, 0.5)), (0.66, 0.72, 0.33), 'BlossomYellow', turnEye, 2)
    olhos.ball(spot + eye @ Vector((-side * 0.18, -0.1, 0.62)), (0.25, 0.56, 0.27), 'EyeBlack', turnEye, 2)
    olhos.ball(spot + eye @ Vector((-side * 0.18 + 0.2, 0.26, 0.86)), (0.15, 0.16, 0.08), 'White', turnEye, 1)
    lid = Sdf(0.09)
    lid.ball(spot, (1.34, 1.3, 0.84), rot=turnEye)
    lid.ball(spot, (1.2, 1.16, 0.66), rot=turnEye, op='-', k=0.02)
    slope = Vector((side * 0.5, -1, -0.12))
    lid.cut(spot + Vector((0, 0.36, 0)), slope, 0.04)
    lid.cut(spot + Vector((0, 0, -0.1)), (0, 0, -1), 0.04)
    olhos.sculpt(lid, 260, dark, [], 50)

mouth = Sdf(0.11)
mouth.ball((0, 4.3, 5.75), (2.62, 1.02, 0.62))
mouth.ball((0, 4.3, 6.35), (2.3, 0.78, 0.92), op='-', k=0.12)
boca.sculpt(mouth, 620, deep, [(lambda p: np.where(p[:, 2] > 5.2, np.sqrt((p[:, 0] / 2.34) ** 2 + ((p[:, 1] - 4.3) / 0.8) ** 2) - 1, 3.0), 'CharMouth')], 60, True)
tongue = Sdf(0.1)
tongue.ball((0.35, 3.85, 5.75), (1.15, 0.32, 0.55))
tongue.cap((0.45, 3.85, 5.95), (0.55, 3.35, 6.55), 0.5, 0.52, k=0.3)
tongue.cap((0.5, 4.2, 6.2), (0.6, 3.3, 7.1), 0.04, op='-', k=0.12)
boca.sculpt(tongue, 240, 'CharTongue', [], 180)
for i, (x, l, r) in enumerate(((-1.95, 0.42, 0.2), (-1.5, 0.85, 0.27), (-0.98, 0.5, 0.23), (-0.5, 0.62, 0.25), (0.02, 0.5, 0.23), (0.52, 0.66, 0.25), (1.02, 0.46, 0.22), (1.52, 0.92, 0.28), (1.96, 0.4, 0.2))):
    y = 4.3 + 0.84 * math.sqrt(1 - (x / 2.45) ** 2)
    boca.fang((x, y - 0.02, 5.84 - 0.12 * abs(x)), (x * 0.03, -1, 0.08), r, l, 'Gold' if i == 3 else 'CharTeeth', (0, 0, -0.05), 6)
for x, l in ((-1.75, 0.45), (-1.2, 0.62), (-0.65, 0.36), (1.4, 0.55), (1.85, 0.4)):
    y = 4.3 - 0.84 * math.sqrt(1 - (x / 2.45) ** 2)
    boca.fang((x, y + 0.02, 5.84 - 0.12 * abs(x)), (x * 0.03, 1, 0.08), 0.2, l, 'CharTeeth', (0, 0, -0.05), 6)

crown = Geo()
crown.lathe([(2.36, 9.12), (2.52, 9.16), (2.52, 9.42), (2.4, 9.48), (2.44, 10.05), (2.62, 10.12), (2.62, 10.36), (2.5, 10.42), (2.3, 10.4), (2.2, 9.3), (2.3, 9.12)], lambda i, s: 'Brass' if i in (0, 1, 5, 6) else 'Gold' if i < 8 else 'BrassDark', 24, 30)
for i in range(8):
    a = i * math.pi / 4
    big = i % 2 == 0
    out = Vector((math.sin(a), 0, math.cos(a)))
    side = Vector((math.cos(a), 0, -math.sin(a)))
    base = out * 2.55 + Vector((0, 10.35, 0))
    tall = 1.75 if big else 1.05
    lean = out * 0.42
    if i == 3: lean = out * 1.15 - side * 0.5
    w = 0.62 if big else 0.44
    points = [base - side * w, base + side * w, base + side * w * 0.42 + lean * 0.45 + Vector((0, tall * 0.42, 0)), base + side * w * 0.78 + lean * 0.62 + Vector((0, tall * 0.62, 0)), base + lean + Vector((0, tall, 0)), base - side * w * 0.78 + lean * 0.62 + Vector((0, tall * 0.62, 0)), base - side * w * 0.42 + lean * 0.45 + Vector((0, tall * 0.42, 0))]
    crown.slab(points, out + Vector((0, -0.2, 0)), 0.24, 'Gold', 0.07, 0, 'Brass')
    crown.ball(base + lean * 1.02 + Vector((0, tall + 0.12, 0)), 0.23 if big else 0.17, 'CharTeeth' if not big else 'Coin', detail=2)
for i in range(16):
    a = (i + 0.5) * math.pi / 8
    crown.ball((math.sin(a) * 2.6, 10.24, math.cos(a) * 2.6), 0.115, 'CharTeeth', detail=1)
coroa.gloss.put(crown)
cap = Sdf(0.14)
cap.ball((0, 10.1, 0), (2.25, 1.25, 2.25))
for i in range(8):
    a = (i + 0.5) * math.pi / 4
    cap.cap((math.sin(a) * 2.3, 10.2, math.cos(a) * 2.3), (0, 11.5, 0), 0.12, 0.1, op='-', k=0.35)
cap.cut((0, 9.5, 0), (0, -1, 0))
coroa.sculpt(cap, 420, 'Velvet', [], 180)
coroa.gloss.ball((0, 11.45, 0), 0.42, 'Gold', detail=2)
coroa.gloss.box((0, 12.2, 0), (0.2, 1.05, 0.16), 'Gold', bevel=0.05)
coroa.gloss.box((0, 12.32, 0), (0.72, 0.2, 0.16), 'Gold', bevel=0.05)
for i in range(8):
    a = i * math.pi / 4
    out = Vector((math.sin(a), 0, math.cos(a)))
    at = out * 2.46 + Vector((0, 9.77, 0))
    color = 'Red' if i == 0 else ('Magic', 'Xp', 'Red', 'Neon')[i % 4]
    size = 0.4 if i % 2 == 0 else 0.26
    coroa.gloss.ball(at, (size * 1.25, size * 1.25, 0.14), 'Brass', (0, math.degrees(a), 0), 2, 40)
    joias.ball(at + out * 0.1, (size, size, 0.2), color, (0, math.degrees(a), 45), 1, 0)

b.save()
if argument() != 'rapido':
    swatch('SlimeLight')
    for name in ('SlimeLight', 'SlimeDark', deep, shine, 'White'):
        m = swatch(name)
    b.pose()
    for obj in [o for k, (o, p) in b.objects.items() if k.endswith('_Gel')]:
        for slot in obj.material_slots:
            m = slot.material.copy()
            slot.material = m
            shader = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
            shader.inputs['Alpha'].default_value = 0.66
            shader.inputs['Roughness'].default_value = 0.12
            m.use_backface_culling = True
    b.photo('base', zoom=1.35)
    b.photo('rosto', (0, 35), 4, 640, focus=(0, 6, 4), reach=5.2)
    b.pose(None, None, {'Corpo': (1.15, 0.72, 1.15), 'Boca': (1, 0.4, 1)})
    b.photo('agacha', (15,), 8, 640, zoom=1.2)
    b.pose(None, None, {'Corpo': (0.9, 1.16, 0.9), 'Boca': (1, 1.6, 1), 'Olhos': (1, 0.15, 1)})
    b.photo('salto', (15,), 8, 640, zoom=1.2)
