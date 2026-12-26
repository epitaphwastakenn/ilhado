from CHEFOES_escultor import *

steel, deep, light = 'HollowSteel', 'HollowSteelDark', 'BorealFurDark'
gold, brass = 'AgedGold', 'AgedGoldDark'
red, wine = 'CastleBanner', 'CastleBannerDark'
void, wax, waxDark = 'Black', 'OldBone', 'MummyCloth'
lume, core, blue = 'HollowGlow', 'LumeWhite', 'LumeBlue'
tau = 2 * math.pi

b = Boss('rei_oco')
rng = random.Random(1987)

quadril = b.part('Quadril', None, (0, 4.75, 0))
peito = b.part('Peito', 'Quadril', (0, 5.3, 0))
elmo = b.part('Elmo', 'Peito', (0, 7.95, 0))
coroa = b.part('Coroa', 'Elmo', (0, 9.86, 0.05))
chama = b.part('Chama', 'Elmo', (0, 8.45, 0.1))
brasa = b.part('Brasa', 'Peito', (0, 5.9, -0.15))
sides = {'E': -1, 'D': 1}
shoulder, elbowDrop, wristDrop = Vector((2.34, 7.2, -0.05)), 2.0, 1.95
hip, kneeDrop, ankleDrop = Vector((1.0, 4.45, 0.0)), 2.1, 2.2
lower, rise = 0.38, 0.73
arm = {}
for tag, side in sides.items():
    arm['Ombro' + tag] = b.part('Ombro' + tag, 'Peito', Vector((side * 2.12, 7.32, -0.05)) - peito.pivot, local=True)
    arm['Braco' + tag] = b.part('Braco' + tag, 'Peito', Vector((side * shoulder.x, shoulder.y, shoulder.z)) - peito.pivot, local=True)
    arm['Antebraco' + tag] = b.part('Antebraco' + tag, 'Braco' + tag, (0, -elbowDrop, 0), local=True)
    arm['Mao' + tag] = b.part('Mao' + tag, 'Antebraco' + tag, (0, -wristDrop, 0), local=True)
    arm['Dedos' + tag] = b.part('Dedos' + tag, 'Mao' + tag, (0, -0.82, 0.04), local=True)
    arm['Pontas' + tag] = b.part('Pontas' + tag, 'Dedos' + tag, (0, -0.42, 0), local=True)
    arm['Polegar' + tag] = b.part('Polegar' + tag, 'Mao' + tag, (side * 0.3, -0.3, 0.1), local=True)
    arm['Coxa' + tag] = b.part('Coxa' + tag, 'Quadril', Vector((side * hip.x, hip.y, hip.z)) - quadril.pivot, local=True)
    arm['Canela' + tag] = b.part('Canela' + tag, 'Coxa' + tag, (0, -kneeDrop, 0), local=True)
    arm['Pe' + tag] = b.part('Pe' + tag, 'Canela' + tag, (0, -ankleDrop, 0), local=True)
espada = b.part('Espada', 'MaoD', (0, -0.72, 0.3), (0, 0, -90), local=True)


def ringPoints(c, rx, rz, count=24, start=0.0, arc=1.0, wave=None):
    c = vec(c)
    points = []
    for i in range(count + (0 if arc >= 1 else 1)):
        a = start + arc * tau * i / count
        lift = wave(a) if wave else 0
        points.append(c + Vector((math.sin(a) * rx, lift, math.cos(a) * rz)))
    return points


def hoop(geo, points, r, color, sides=6, crease=45, closed=True):
    points = list(points) + ([points[0]] if closed else [])
    rows = []
    count = len(points)
    for i, p in enumerate(points):
        near, far = points[(i - 1) % (count - 1)] if closed else points[max(0, i - 1)], points[(i + 1) % (count - 1)] if closed else points[min(count - 1, i + 1)]
        tangent = (far - near).normalized()
        up = Vector((0, 1, 0)) if abs(tangent.y) < 0.9 else Vector((0, 0, 1))
        side = up.cross(tangent).normalized()
        top = tangent.cross(side)
        size = spread(r, i / (count - 1))
        rows.append([p + side * math.cos((s + 0.5) * tau / sides) * size + top * math.sin((s + 0.5) * tau / sides) * size for s in range(sides)])
    return geo.loft(rows, color, crease, True, (not closed, not closed))


def lame(geo, low, high, colors, thick=0.09, count=24, start=0.0, arc=1.0, scallop=0.0, teeth=8, rows=4, belly=0.0, crease=34, inner=void):
    (cl, rl, zl), (ch, rh, zh) = low, high
    cl, ch = vec(cl), vec(ch)
    grid = []
    for r in range(rows):
        t = r / (rows - 1)
        c = ch.lerp(cl, t)
        bulge = 1 + belly * math.sin(t * math.pi)
        line = []
        for i in range(count + 1):
            a = start + arc * tau * i / count
            drop = -scallop * abs(math.sin(a * teeth / 2)) * t * t
            line.append(c + Vector((math.sin(a) * (rh + (rl - rh) * t) * bulge, drop, math.cos(a) * (zh + (zl - zh) * t) * bulge)))
        grid.append(line)
    middle = (cl + ch) / 2
    cloth(geo, grid, colors, thick, crease, lambda p: Vector((p.x - middle.x, 0.1, p.z - middle.z)), inner)
    return grid[-1], grid[0]


def leaf(geo, p, up, out, length, width, thick, color, curl=0.0, bevel=0.02, bend=0.0):
    p, up, out = vec(p), vec(up).normalized(), vec(out).normalized()
    side = out.cross(up).normalized()
    out = up.cross(side).normalized() * -1 if up.cross(side).dot(out) < 0 else up.cross(side).normalized()
    shape = [(-0.5, 0), (-0.62, 0.17), (-0.5, 0.36), (-0.22, 0.52), (-0.24, 0.7), (0.0, 1.0), (0.2, 0.72), (0.34, 0.5), (0.58, 0.3), (0.62, 0.14), (0.5, 0)]
    count = len(shape)
    front, back = [], []
    for x, y in shape:
        q = p + side * (x * width + curl * width * math.sin(y * 3.0)) + up * y * length + out * bend * y * y * length
        front.append(q)
    ridge = [p + up * y * length + side * curl * width * math.sin(y * 3.0) + out * (bend * y * y * length) for y in (0.0, 0.3, 0.62, 0.9)]
    vertices, faces, colors = [], [], []
    half = thick * 0.5
    for sign in (1, -1):
        base = len(vertices)
        vertices += [q for q in front]
        vertices += [q + out * sign * half * (1.6, 1.5, 1.0, 0.3)[i] for i, q in enumerate(ridge)]
        links = [(0, 1, 0), (1, 2, 1), (2, 3, 1), (3, 4, 2), (4, 5, 3), (5, 6, 3), (6, 7, 2), (7, 8, 1), (8, 9, 1), (9, 10, 0)]
        for i, k, r in links:
            face = (base + i, base + k, base + count + r)
            faces.append(face if sign > 0 else face[::-1])
            colors.append(color if not isinstance(color, tuple) else color[0 if i < 5 else 1])
        for i, k, r, s in ((2, 2, 0, 1), (4, 4, 1, 2), (4, 4, 2, 3), (6, 6, 3, 2), (7, 7, 2, 1), (9, 9, 1, 0)):
            face = (base + i, base + count + s, base + count + r) if i <= 5 else (base + i, base + count + s, base + count + r)
            faces.append(face if sign > 0 else face[::-1])
            colors.append(color if not isinstance(color, tuple) else color[0 if i < 5 else 1])
    a, c, d = (vec(vertices[i]) for i in faces[0])
    if (c - a).cross(d - a).dot(out) < 0: faces = [f[::-1] for f in faces]
    return geo.mesh(vertices, faces, colors, 12)


def plaque(geo, outline, frame, thick, color, bevel=0.03, edge=None):
    points = [frame @ Vector((x, y, 0)) for x, y in outline]
    normal = frame.to_3x3() @ Vector((0, 0, 1))
    return geo.slab(points, normal, thick, color, bevel, 0, edge)


def candle(part, p, up, height, r, tag, seed=0, drip=None):
    p, up = vec(p), vec(up).normalized()
    pick = random.Random(seed)
    frame = Matrix.Translation(p) @ aim(up) @ Matrix.Rotation(math.radians(90), 4, 'X')
    top = height
    part.lathe([(r * 1.35, -0.04), (r * 1.18, height * 0.14), (r, height * 0.4), (r * 0.94, top - 0.04), (r * 1.05, top), (r * 0.55, top - 0.05)], lambda i, s: wax if i < 4 else waxDark, 8, 50, frame)
    for k in range(2):
        a = pick.uniform(0, tau)
        d = Vector((math.cos(a), 0, math.sin(a)))
        part.tube([frame @ (d * r * 0.98 + Vector((0, top - 0.02, 0))), frame @ (d * r * 1.12 + Vector((0, top * 0.72, 0))), frame @ (d * r * 1.1 + Vector((0, top * pick.uniform(0.25, 0.5), 0)))], [r * 0.2, r * 0.26, r * 0.34], wax, 5, 0, 60)
    part.rod(frame @ Vector((0, top - 0.06, 0)), frame @ Vector((r * 0.1, top + 0.07, 0)), 0.02, 0.014, void, 4)
    spot = frame @ Vector((0, top + 0.05, 0))
    b.part('Vela' + tag, part.name, spot)
    return spot


outer = Sdf(0.07)
outer.ball((0, 6.88, 0.0), (1.92, 1.16, 1.14))
outer.ball((1.32, 7.22, -0.1), (0.86, 0.6, 0.84), k=0.35, sym=True)
outer.ball((0, 5.95, 0), (1.2, 1.0, 0.98), k=0.35)
outer.cap((0, 5.7, 0), (0, 5.2, 0), 0.92, 1.0, k=0.2)
outer.ball((0.68, 7.0, 0.64), (0.74, 0.6, 0.52), k=0.25, sym=True)
outer.cap((0, 7.4, 0.96), (0, 5.6, 1.0), 0.14, k=0.28)
wound = Vector((0.0, 6.44, 0))


def tear(x, y):
    dx, dy = x - wound.x, y - wound.y
    a = np.arctan2(dy, dx)
    r = np.sqrt((dx / 0.68) ** 2 + (dy / 0.93) ** 2)
    edge = 1 + 0.13 * np.sin(a * 5 + 0.6) + 0.12 * np.sin(a * 9 + 2.1) + 0.06 * np.sin(a * 17)
    return r / edge


shell = Sdf(0.07)
shell.ops = list(outer.ops)
shell.warp(lambda p, old: np.maximum(old, -(old + 0.16)))
shell.cap((0, 7.3, -0.05), (0, 9.0, -0.05), 0.84, op='-', k=0.03)
shell.cap((1.74, 7.02, -0.05), (3.8, 7.02, -0.05), 0.8, op='-', k=0.03, sym=True)
shell.cut((0, 5.32, 0), (0, -1, 0), 0.02)
shell.warp(lambda p, old: np.maximum(old, np.where(p[..., 2] > 0.25, (1 - tear(p[..., 0], p[..., 1])) * 0.55, -5.0)))
inside = lambda p: outer.value(p) + 0.085
waistline = lambda p: p[:, 1] - 6.02 - 0.16 * np.abs(p[:, 0])
peito.gloss.sculpt(shell, 3000, steel, [(waistline, deep), (lambda p: np.where((p[:, 1] < 5.98) & (p[:, 1] > 5.46), np.sin(np.arctan2(p[:, 0], p[:, 2]) * 11) - 0.35, 2.0) * -1 + np.where((p[:, 1] < 5.98) & (p[:, 1] > 5.46), 0.0, 5.0), steel), (lambda p: np.where(p[:, 2] < -0.2, np.abs(p[:, 0]) - 0.2, 2.0), deep), (inside, void)], 42)


def onChest(x, y, lift=0.03):
    p = outer.cast((x, y, 0.1), (0, 0, 1), 3)
    return p + Vector((x * 0.25, 0, 1)).normalized() * lift


def rim(a, limit):
    r = 1.0
    while tear(np.array(wound.x + math.cos(a) * 0.68 * r), np.array(wound.y + math.sin(a) * 0.93 * r)) < limit: r += 0.02
    return r


halo = [[], [], []]
for i in range(61):
    a = i * tau / 60
    x, y = wound.x + math.cos(a) * 1.2, wound.y + 0.02 + math.sin(a) * 1.16
    clear = tear(np.array(x), np.array(y)) > 1.16 and y > 5.42
    if clear: halo[-1].append(onChest(x, y, 0.02))
    elif halo[-1]: halo.append([])
for path in halo:
    if len(path) > 4: peito.gloss.ribbon(path, 0.1, gold, lambda p: (p.x * 0.35, 0.05, 1), 0.05, 0, 30)
for k in range(20):
    a = (k + 0.5) * tau / 20
    long = k % 2 == 0
    start, end = 1.3, 1.78 if long else 1.52
    path = [(wound.x + math.cos(a) * s_, wound.y + math.sin(a) * s_ * 0.96) for s_ in np.linspace(start, end, 4)]
    path = [q for q in path if abs(q[0]) < 1.62 and 6.1 < q[1] < 7.72]
    if len(path) > 2: peito.gloss.ribbon([onChest(*q, 0.02) for q in path], [0.1, 0.08, 0.05] if long else 0.055, gold if long else brass, lambda p: (p.x * 0.35, 0.1, 1), 0.045, 0, 30)
for k in range(12):
    a = k * tau / 12 + 0.2
    r = rim(a, 1.0)
    p0, p1 = (onChest(wound.x + math.cos(a + o) * 0.68 * r, wound.y + math.sin(a + o) * 0.93 * r, -0.02) for o in (-0.19, 0.19))
    middle = (p0 + p1) / 2
    out = Vector((math.cos(a) * 0.5, math.sin(a) * 0.5, 0.0))
    reach = 0.32 + 0.26 * abs(math.sin(k * 2.3))
    tip = middle + out * reach + Vector((0, 0, reach * 1.15))
    bend = middle.lerp(tip, 0.5) - out * 0.06 + Vector((0, 0, 0.1))
    w = (p1 - p0) * 0.32
    normal = (tip - middle).cross(p1 - p0).normalized() * 0.045
    front = [p0, p1, bend + w, tip, bend - w]
    vertices = [q + normal for q in front] + [q - normal for q in front]
    faces = [(0, 1, 2, 4), (4, 2, 3), (6, 5, 9, 7), (7, 9, 8), (1, 6, 7, 2), (2, 7, 8, 3), (3, 8, 9, 4), (4, 9, 5, 0)]
    peito.gloss.mesh(vertices, faces, [void, void, steel, light, light, light, light, light], 10)

hoop(peito.gloss, ringPoints((0, 7.86, -0.05), 0.92, 0.9, 24, wave=lambda a: -0.1 * math.cos(a)), 0.11, gold, 6)
for side in (-1, 1):
    ring = [Vector((side * 1.97, 7.02 + math.cos(a) * 0.84, -0.05 + math.sin(a) * 0.84)) for a in np.linspace(0, tau, 21)[:-1]]
    hoop(peito.gloss, ring, 0.085, brass, 5)
hoop(peito.gloss, ringPoints((0, 5.36, 0), 1.04, 1.04, 24), 0.1, gold, 6)
for k in range(12):
    a = (k + 0.5) * tau / 12
    peito.gloss.rivet((math.sin(a) * 1.07, 5.56, math.cos(a) * 1.07), (math.sin(a), 0, math.cos(a)), 0.05, gold)
for side in (-1, 1):
    for y in (6.05, 6.5):
        p = outer.cast((0, y, -0.12), (side, 0, -0.12), 4)
        peito.box(p + Vector((side * 0.01, 0, 0)), (0.1, 0.15, 0.6), 'Leather', (0, side * 8, 0), 0.03)
        peito.gloss.box(p + Vector((side * 0.05, 0, 0.16)), (0.07, 0.2, 0.18), gold, (0, side * 8, 0), 0.02)

for row, (r, y, z, length, tilt) in enumerate(((1.24, 7.86, -0.42, 0.66, 0.7), (1.44, 7.64, -0.46, 0.8, 0.35))):
    for k in range(13 + row):
        a = math.radians(-86 + 172 * k / (12 + row))
        d = Vector((math.sin(a), 0, -math.cos(a)))
        p = Vector((0, y - 0.1 * abs(math.sin(a)), z)) + Vector((d.x * r * 1.25, 0, d.z * r * 0.86))
        tail_ = (k * 2 + row) % 5 == 1
        peito.tuft(p - d * 0.2 + Vector((0, 0.1, 0)), (d * 1.0 + Vector((0, tilt * 0.4 - 0.55, 0))), (d * 0.5 + Vector((0, 1, 0))), length * rng.uniform(0.9, 1.12), 0.56, 'BorealFur' if not tail_ else waxDark, void if tail_ else 'BorealFur' if row else wax, 0.35, 0.42, 30)

small = 0.92
for i, (y0, r0, y1, r1) in enumerate(((7.6, 0.98, 7.94, 0.8), (7.84, 0.86, 8.16, 0.7), (8.04, 0.76, 8.34, 0.62))):
    edge, _ = lame(elmo.gloss, ((0, y0, -0.05), r0, r0 * 0.96), ((0, y1, -0.05), r1, r1 * 0.98), lambda t, u, r, c: deep if i % 2 else steel, 0.07, 20, rows=3, belly=0.03)
    hoop(elmo.gloss, edge[:-1], 0.045, gold if i != 1 else brass, 5)
elmo.lathe([(0.68, 7.76), (0.68, 7.82), (0.0, 7.88)], void, 14, 40, Matrix.Translation((0, 0, -0.05)))

helm = Sdf(0.05)
helm.ball((0, 8.86, -0.08), (0.78, 0.98, 0.88))
helm.ball((0, 8.22, -0.52), (0.76, 0.4, 0.52), k=0.3)
helm.cap((0.5, 8.62, 0.44), (0.25, 8.0, 0.8), 0.2, 0.11, k=0.34, sym=True)
helm.ball((0, 7.98, 0.62), (0.3, 0.16, 0.3), k=0.2)
bowl = Sdf(0.05)
bowl.ops = list(helm.ops)
bowl.warp(lambda p, old: np.maximum(old, -(old + 0.1)))
bowl.cut((0, 9.38, 0.3), (0, 1, 0.2), 0.02)
gape = lambda y: np.interp(y, [7.98, 8.12, 8.4, 8.78, 9.06, 9.3], [0.0, 0.12, 0.36, 0.55, 0.6, 0.5])
brow = lambda x: 8.98 + 0.4 * np.abs(x)
bowl.warp(lambda p, old: np.maximum(old, np.where((p[..., 2] > 0.1) & (p[..., 1] < brow(p[..., 0])), (gape(p[..., 1]) - np.abs(p[..., 0])) * 0.8, -5.0)))
elmo.gloss.sculpt(bowl, 1500, steel, [(lambda p: np.where(p[:, 2] < 0.3, np.abs(p[:, 0]) - 0.13, 2.0), deep), (lambda p: np.where((p[:, 1] < 8.5) & (p[:, 2] < 0.0), np.sin(p[:, 1] * 24), 2.0), deep), (lambda p: helm.value(p) + 0.055, void)], 45)
trim = [(float(gape(y)) + 0.025, y) for y in (8.0, 8.15, 8.4, 8.6, 8.8, 9.0, 9.14, 9.2)] + [(0.36, float(brow(0.36)) + 0.03), (0.17, float(brow(0.17)) + 0.03)]
left = [helm.cast((-x, y, 0.05), (0, 0, 1), 3) + Vector((0, 0, 0.01)) for x, y in trim]
right = [helm.cast((x, y, 0.05), (0, 0, 1), 3) + Vector((0, 0, 0.01)) for x, y in trim]
top_ = [helm.cast((0, float(brow(0)) + 0.03, 0.05), (0, 0, 1), 3) + Vector((0, 0, 0.04))]
elmo.gloss.tube(left + top_ + right[::-1], 0.052, gold, 5, 0, 50)
rimTop = [helm.cast((0, 9.36, -0.08), (math.sin(a), 0, math.cos(a)), 3) for a in np.linspace(0, tau, 25)[:-1]]
hoop(elmo.gloss, [p + Vector((0, 0.04 - 0.2 * (p.z - 0.3), 0)) for p in rimTop], 0.075, gold, 6)
ridge = [helm.cast((0, 8.5, -0.08), (0, math.sin(t), -math.cos(t)), 3) + Vector((0, math.sin(t), -math.cos(t))) * 0.02 for t in np.linspace(-0.5, 0.85, 7)]
elmo.gloss.tube(ridge, [0.05, 0.09, 0.09, 0.05], gold, 5, 0, 40)
gem = helm.cast((0, 9.2, 0), (0, 0, 1), 3)
leaf(elmo.gloss, gem + Vector((0, -0.12, 0.02)), (0, 1, -0.12), (0, 0, 1), 0.52, 0.26, 0.14, gold)
elmo.glow.ball(gem + Vector((0, 0.05, 0.1)), (0.07, 0.1, 0.05), lume, detail=1, crease=0)
for side in (-1, 1):
    root = helm.cast((0, 8.9, -0.12), (side, 0, 0), 3)
    elmo.gloss.rivet(root + Vector((side * 0.03, 0, 0)), (side, 0, 0), 0.14, gold)
    for k, (rise_, reach, size) in enumerate(((52, 1.0, 0.28), (26, 0.84, 0.25), (0, 0.64, 0.21))):
        d = Vector((side * 0.26, math.sin(math.radians(rise_)), -math.cos(math.radians(rise_))))
        leaf(elmo.gloss, root + Vector((side * 0.05, 0, 0)), d, (side, 0, 0.1), reach, size, 0.12, gold if k != 1 else brass, 0.12)

ringRows = [(0.98, 0.0), (1.05, 0.05), (0.985, 0.11), (0.965, 0.33), (1.03, 0.38), (0.98, 0.45), (0.84, 0.45), (0.8, 0.2), (0.84, 0.0), (0.98, 0.0)]
crownAt = Vector((0, 9.86, 0.05))
coroa.gloss.loft([[crownAt + Vector((math.sin(a) * r, y, math.cos(a) * r)) for a in np.linspace(0, tau, 25)[:-1]] for r, y in ringRows], lambda i, s_: brass if i in (6, 7, 8) else brass if i == 2 and (s_ // 2) % 2 else gold, 32, True, (False, False))
for k in range(8):
    a = k * tau / 8
    out = Vector((math.sin(a), 0, math.cos(a)))
    big = k % 2 == 0
    foot = crownAt + out * 0.96 + Vector((0, 0.36, 0))
    if k == 5: plaque(coroa.gloss, [(-0.15, 0), (-0.17, 0.2), (-0.1, 0.42), (-0.02, 0.34), (0.05, 0.5), (0.11, 0.3), (0.16, 0.16), (0.15, 0)], Matrix.Translation(foot) @ aim(out), 0.11, gold, 0.02, light)
    else: leaf(coroa.gloss, foot, (out * 0.2 + Vector((0, 1, 0))), out, 1.55 if k == 0 else 1.22 if big else 0.74, 0.46 if big else 0.32, 0.16 if big else 0.13, gold if big else brass, 0.1 if k % 4 else 0.0, bend=0.1)
    if big:
        coroa.gloss.ring(crownAt + out * 1.01 + Vector((0, 0.22, 0)), out, (0.15, 0.19), 0.04, gold, 10, 4)
        coroa.glow.ball(crownAt + out * 1.01 + Vector((0, 0.22, 0)), (0.11, 0.14, 0.09), blue if k else lume, (0, math.degrees(a), 0), 1, 0)
    else: coroa.gloss.box(crownAt + out * 1.0 + Vector((0, 0.22, 0)), (0.16, 0.16, 0.08), brass, (0, math.degrees(a), 45), 0.02)
for k, (slot, height, r) in enumerate(((0.5, 0.5, 0.13), (1.5, 0.34, 0.12), (2.5, 0.62, 0.14), (3.5, 0.28, 0.12), (4.5, 0.52, 0.13), (5.5, 0.4, 0.12), (6.5, 0.66, 0.14), (7.5, 0.3, 0.12))):
    a = slot * tau / 8
    out = Vector((math.sin(a), 0, math.cos(a)))
    candle(coroa, crownAt + out * 0.92 + Vector((0, 0.42, 0)), (out.x * 0.05, 1, out.z * 0.05), height, r, 'C%d' % k, k + 3)
    pick = random.Random(k * 7 + 1)
    for j in range(2):
        shift = Vector((math.cos(a), 0, -math.sin(a))) * pick.uniform(-0.11, 0.11)
        fall = pick.uniform(0.25, 0.62)
        p = crownAt + out * 1.02 + shift + Vector((0, 0.44, 0))
        coroa.tube([p - out * 0.08 + Vector((0, 0.04, 0)), p + Vector((0, -0.02, 0)), p + out * 0.03 + Vector((0, -fall * 0.6, 0)), p + out * 0.02 + Vector((0, -fall, 0))], [0.04, 0.045, 0.04, 0.06], wax, 4, 0, 60)

chama.glow.tube([(0, 7.9, 0.1), (0, 8.2, 0.18), (0.02, 8.6, 0.22), (-0.05, 9.0, 0.14), (0.04, 9.45, 0.02), (0.0, 10.1, -0.02)], [0.1, 0.24, 0.31, 0.25, 0.14, 0.0], blue, 10, 14, 80)
chama.glow.tube([(0, 8.05, 0.36), (0.02, 8.4, 0.46), (-0.03, 8.78, 0.4), (0.03, 9.2, 0.2)], [0.06, 0.18, 0.15, 0.0], lume, 9, 10, 80)
chama.glow.tube([(0, 8.18, 0.5), (0, 8.46, 0.58), (0.02, 8.78, 0.5)], [0.03, 0.09, 0.0], core, 8, 8, 80)
brasa.glow.ball((0, 5.62, -0.1), (0.55, 0.08, 0.45), blue, detail=2)
for k in range(9):
    a = k * 2.4
    q = 0.12 + 0.3 * (k / 9) ** 0.5
    brasa.glow.fang((math.sin(a) * q * 1.2, 5.6, -0.1 + math.cos(a) * q), (math.sin(a) * 0.12, 1, 0.05), 0.13 - 0.05 * (k / 9), 0.75 * (1 - 0.6 * (k / 9)) + 0.1, blue if k % 3 else lume, (0.06 * (-1) ** k, 0, 0), 6)

quadril.gloss.loft([[Vector((math.sin(a) * r, y, math.cos(a) * r * 0.98)) for a in np.linspace(0, tau, 23)[:-1]] for r, y in ((0.94, 5.32), (1.12, 5.3), (1.17, 5.14), (1.12, 4.98), (0.94, 4.96))], lambda i, s_: 'Leather' if i in (1, 2) else gold, 40, True, (False, False))
for k in range(12):
    a = (k + 0.5) * tau / 12
    if abs(math.sin(a)) < 0.3 and math.cos(a) > 0: continue
    quadril.gloss.box((math.sin(a) * 1.18, 5.14, math.cos(a) * 1.16), (0.19, 0.19, 0.09), gold, (0, math.degrees(a), 45), 0.03)
quadril.gloss.ball((0, 5.14, 1.18), (0.4, 0.34, 0.13), gold, detail=2, crease=30)
leaf(quadril.gloss, (0, 4.92, 1.28), (0, 1, 0.0), (0, 0, 1), 0.7, 0.34, 0.12, brass)
quadril.glow.ball((0, 5.08, 1.36), (0.07, 0.1, 0.05), lume, detail=1, crease=0)
for i, (y0, r0, y1, r1) in enumerate(((4.64, 1.32, 5.04, 1.08), (4.32, 1.5, 4.76, 1.26))):
    edge, _ = lame(quadril.gloss, ((0, y0, 0), r0, r0 * 0.9), ((0, y1, 0), r1, r1 * 0.92), lambda t, u, r, c: deep, 0.08, 22, rows=3, belly=0.03)
    hoop(quadril.gloss, edge[:-1], 0.05, brass, 5)
quadril.lathe([(0.9, 5.2), (0.9, 5.24), (0.0, 5.16)], void, 14, 40)
quadril.lathe([(1.12, 4.62), (1.12, 4.6), (0.0, 4.7)], void, 14, 40)


def tasset(angle, width, top, length, reach, main, trimmed=True, broken=0):
    a = math.radians(angle)
    out, side = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a)))
    grid = []
    profile = [(0.0, 0.84), (0.2, 1.0), (0.55, 1.0), (0.82, 0.76), (1.0, 0.16)]
    if broken: profile = [(0.0, 0.84), (0.2, 1.0), (0.42, 1.0), (0.62, 0.96)]
    pick = random.Random(broken)
    for i, (t, w) in enumerate(profile):
        line = []
        for u in np.linspace(-1, 1, 7):
            snap = pick.uniform(-0.2, 0.16) if broken and i == len(profile) - 1 else 0
            line.append(out * (reach + 0.3 * t + 0.24 * (1 - u * u)) + side * u * width * 0.5 * w + Vector((0, top - length * t + snap, 0)))
        grid.append(line)
    cloth(quadril.gloss, grid, lambda t, u, r, c: main if 0 < c < 5 else deep if main != deep else 'CavernRockDark', 0.09, 26, lambda p: out, void)
    if trimmed:
        edge = [line[0] for line in grid] + ([] if broken else [line[-1] for line in grid][::-1])
        quadril.gloss.tube([p + out * 0.02 for p in edge], 0.045, gold, 5, 0, 50)
        middle = out * (reach + 0.3 + 0.3 * 0.36) + Vector((0, top - length * 0.36, 0))
        if not broken: leaf(quadril.gloss, middle + Vector((0, -0.3, 0)), (0, 1, 0), out, 0.72, 0.34, 0.1, gold)
    for u in (-0.6, 0.6): quadril.gloss.rivet(grid[1][1 if u < 0 else 5] + out * 0.05, out, 0.06, brass)


for side in (-1, 1):
    tasset(side * 35, 1.22, 4.3, 1.5, 1.24, steel)
    tasset(side * 90, 1.24, 4.3, 1.62, 1.3, steel if side > 0 else deep, side > 0, 0 if side > 0 else 5)
    tasset(side * 144, 1.2, 4.3, 1.35, 1.22, deep, False)
cloth0 = [[Vector((x * (0.46 + 0.05 * math.sin(y * 2.1)), y + (0.12 * abs(x) if y > 2 else 0), 1.46 + 0.24 * (4.3 - y) / 2.6 + 0.05 * math.cos(x * 5))) for x in (-1, -0.84, -0.3, 0.3, 0.84, 1)] for y in np.linspace(4.42, 1.55, 10)]
cloth0[-1] = [p + Vector((0, (-0.1, -0.34, 0.16, -0.5, 0.22, -0.2)[i], 0)) for i, p in enumerate(cloth0[-1])]
panos = banner(b, 'Pano', 'Quadril', [[line[c] for line in cloth0] for c in range(6)], (0, 3, 6, 9), lambda t, u, r, c: gold if r in (0, 4) else red, 0.05, lambda p: Vector((0, 0, 1)))
leaf(panos[0], (0, 3.42, 1.66), (0, 1, -0.09), (0, 0, 1), 0.86, 0.4, 0.07, gold)
for x in (-0.24, 0.24): leaf(panos[0], (x, 3.42, 1.64), (x * 1.1, 1, -0.09), (0, 0, 1), 0.52, 0.22, 0.06, brass)
leaf(panos[1], (0, 2.62, 1.73), (0, 1, -0.09), (0, 0, 1), 0.6, 0.3, 0.07, gold)
for part in [quadril] + panos:
    for geo in [part] + list(part.extra.values()): geo.v = [p - Vector((0, lower, 0)) for p in geo.v]
    part.pivot = part.pivot - Vector((0, lower, 0))


def arch(w, h, count=9, peak=0.0, floor=-0.5):
    points = []
    for a in np.linspace(0, math.pi, count):
        s_ = math.sin(a)
        points.append((math.cos(a) * w, floor + s_ * h + peak * max(0, 1 - abs(math.cos(a)) * 2.4)))
    return points


for tag, side in sides.items():
    coxa, canela, pe = arm['Coxa' + tag], arm['Canela' + tag], arm['Pe' + tag]
    coxa.gloss.loft([[Vector((math.sin(a) * r, y, math.cos(a) * r * 1.06)) for a in np.linspace(0, tau, 17)[:-1]] for r, y in ((0.0, 0.06), (0.46, 0.04), (0.62, -0.16), (0.68, -0.5), (0.6, -1.0), (0.5, -1.36), (0.42, -1.4), (0.0, -1.24))], lambda i, s_: void if i in (0, 6) else deep if i < 5 else brass, 40, True, (False, False))
    plate_ = [[Vector((math.sin(a) * (0.72 - 0.12 * t), -0.28 - 0.98 * t, math.cos(a) * (0.79 - 0.13 * t))) for a in np.linspace(-1.05, 1.05, 7)] for t in np.linspace(0, 1, 3)]
    cloth(coxa.gloss, plate_, lambda t, u, r, c: light if c in (2, 3) else steel, 0.07, 24, lambda p: Vector((p.x, 0, p.z)), void)
    hoop(coxa.gloss, ringPoints((0, -1.36, 0), 0.51, 0.54, 16), 0.05, gold, 5)
    knee = Sdf(0.055)
    knee.ball((0, 0.02, 0.1), (0.54, 0.54, 0.52))
    knee.ball((side * 0.5, 0.0, 0.0), (0.2, 0.46, 0.42), k=0.12)
    knee.cap((0, 0.12, 0.52), (0, 0.42, 0.72), 0.15, 0.04, k=0.14)
    knee.warp(lambda p, old: np.maximum(old, -(old + 0.12)))
    knee.cut((0, 0, -0.14), (0, 0, -1), 0.02)
    canela.gloss.sculpt(knee, 420, steel, [(lambda p: np.abs(p[:, 0]) - 0.1, light), (lambda p: np.abs(p[:, 1] + 0.06) - 0.055, gold), (lambda p: p[:, 2] + 0.05, void)], 40)
    leaf(canela.gloss, (side * 0.64, -0.2, 0.02), (side * 0.6, 0.85, -0.35), (side, 0, 0.2), 0.86, 0.44, 0.12, gold, 0.08)
    greave = [(0.0, -0.3, 0), (0.42, -0.34, 0.0), (0.52, -0.42, 0.0), (0.58, -0.86, -0.05), (0.49, -1.36, -0.03), (0.4, -1.8, 0.02), (0.44, -1.96, 0.03), (0.36, -1.98, 0.03), (0.0, -1.9, 0.03)]
    canela.gloss.loft([[Vector((math.sin(a) * r * 0.94, y, math.cos(a) * r + push)) for a in np.linspace(0, tau, 17)[:-1]] for r, y, push in greave], lambda i, s_: void if i in (0, 7) else gold if i == 5 else deep, 40, True, (False, False))
    front = [[Vector((math.sin(a) * w, y, 0.1 + math.cos(a) * d + (0.07 if abs(a) < 0.1 else 0))) for a in np.linspace(-1.1, 1.1, 7)] for y, w, d in ((-0.36, 0.6, 0.56), (-0.86, 0.62, 0.54), (-1.38, 0.52, 0.47), (-1.84, 0.44, 0.42))]
    cloth(canela.gloss, front, lambda t, u, r, c: light if c in (2, 3) else steel, 0.07, 20, lambda p: Vector((p.x, 0, p.z)), void)
    hoop(canela.gloss, front[0], 0.05, gold, 5, closed=False)
    stations = [(-0.62, 0.3, 0.42, 0.0), (-0.4, 0.45, 0.66, 0.0), (-0.06, 0.52, 0.8, 0.02), (0.3, 0.54, 0.72, 0.05), (0.66, 0.53, 0.54, 0.06), (1.02, 0.47, 0.42, 0.06), (1.38, 0.36, 0.32, 0.05), (1.74, 0.2, 0.22, 0.04), (2.12, 0.02, 0.1, 0.0)]
    curl = lambda z: 0.3 * max(0.0, (z - 1.25) / 0.87) ** 2
    ring = lambda i, grow: [Vector((x * (1 + grow), y + curl(stations[i][0]) + grow * 0.3, stations[i][0])) for x, y in arch(stations[i][1], stations[i][2], 9, stations[i][3])]
    for k, (first, last, color) in enumerate(((0, 3, steel), (3, 4, deep), (4, 5, steel), (5, 6, deep), (6, 8, steel))):
        rows = [ring(i, 0.09 * (1 - (i - first) / max(1, last - first)) if k else 0.05) for i in range(first, last + 1)]
        if k: rows[0] = [p + Vector((0, 0, -0.12)) for p in rows[0]]
        cloth(pe.gloss, rows, lambda t, u, r, c, color=color: light if c in (3, 4) and color == steel else color, 0.06, 26, lambda p: Vector((p.x, p.y + 0.5, 0)), void)
        if k in (1, 3, 4): hoop(pe.gloss, [p + Vector((0, 0.015, 0)) for p in rows[0]], 0.036, gold if k != 3 else brass, 4, closed=False)
    pe.loft([[Vector((x * w, -0.5 + (0.0 if s_ == 0 else 0.1) + curl(z) * (0.7 if s_ == 0 else 0.9), z)) for x, s_ in ((-1, 0), (1, 0), (1, 1), (-1, 1))] for z, w in ((-0.62, 0.3), (-0.4, 0.46), (0.3, 0.54), (1.02, 0.47), (1.74, 0.2), (2.1, 0.03))], 'Leather', 20)
    leaf(pe.gloss, (0, -0.42 + 0.28, 1.98), (0, 0.5, 1), (0, 1, -0.4), 0.55, 0.2, 0.12, gold)
    collar = [[Vector((math.sin(a) * r, y, -0.06 + math.cos(a) * r)) for a in np.linspace(0, tau, 15)] for y, r in ((0.3, 0.47), (0.12, 0.42), (-0.02, 0.46))]
    cloth(pe.gloss, collar, steel, 0.06, 34, lambda p: Vector((p.x, 0, p.z + 0.06)), void)
    pe.lathe([(0.38, 0.12), (0.38, 0.16), (0.0, 0.1)], void, 12, 40, Matrix.Translation((0, 0, -0.06)))
    hoop(pe.gloss, collar[0][:-1], 0.045, gold, 5)
    leaf(pe.gloss, (0, -0.16, -0.6), (0, 0.5, -1), (0, 1, 0.3), 0.62, 0.26, 0.1, gold)

    braco, ante, mao, dedos, pontas, polegar, ombro = (arm[n + tag] for n in ('Braco', 'Antebraco', 'Mao', 'Dedos', 'Pontas', 'Polegar', 'Ombro'))
    braco.gloss.loft([[Vector((math.sin(a) * r, y, math.cos(a) * r)) for a in np.linspace(0, tau, 15)[:-1]] for r, y in ((0.0, 0.12), (0.4, 0.1), (0.52, -0.14), (0.52, -0.6), (0.46, -1.0), (0.42, -1.26), (0.36, -1.3), (0.0, -1.16))], lambda i, s_: void if i in (0, 6) else deep if i < 5 else brass, 40, True, (False, False))
    hoop(braco.gloss, ringPoints((0, -1.24, 0), 0.45, 0.45, 14), 0.055, gold, 5)
    elbow = Sdf(0.055)
    elbow.ball((0, 0.0, -0.06), (0.47, 0.5, 0.48))
    elbow.cap((0, 0.02, -0.46), (0, 0.1, -0.86), 0.16, 0.03, k=0.14)
    elbow.warp(lambda p, old: np.maximum(old, -(old + 0.11)))
    elbow.cut((0, 0, 0.2), (0, -0.3, 1), 0.02)
    ante.gloss.sculpt(elbow, 360, steel, [(lambda p: 0.1 - p[:, 2] - 0.1, steel), (lambda p: 0.13 - p[:, 2], void)], 40)
    fan = [(math.sin(a) * r, math.cos(a) * r) for a, r in ((-2.4, 0.42), (-1.9, 0.62), (-1.45, 0.5), (-0.95, 0.72), (-0.5, 0.58), (0.0, 0.86), (0.5, 0.58), (0.95, 0.72), (1.45, 0.5), (1.9, 0.62), (2.4, 0.42), (3.14, 0.34))]
    plaque(ante.gloss, fan, Matrix.Translation((side * 0.46, 0.02, -0.05)) @ aim((side, 0.1, -0.15)), 0.12, gold, 0.04, brass)
    ante.gloss.rivet((side * 0.54, 0.02, -0.05), (side, 0.1, -0.15), 0.17, deep)
    ante.gloss.loft([[Vector((math.sin(a) * r, y, math.cos(a) * r)) for a in np.linspace(0, tau, 15)[:-1]] for r, y in ((0.0, -0.36), (0.38, -0.4), (0.46, -0.5), (0.48, -0.86), (0.38, -1.5), (0.32, -1.86), (0.26, -1.9), (0.0, -1.84))], lambda i, s_: void if i in (0, 6) else deep, 40, True, (False, False))
    hoop(ante.gloss, ringPoints((0, -0.48, 0), 0.47, 0.47, 14), 0.05, gold, 5)
    cuff = [[Vector((math.sin(a) * r, y - (0.15 * abs(math.sin(a * 2)) if r > 0.66 else 0), math.cos(a) * r)) for a in np.linspace(0, tau, 17)] for y, r in ((-0.82, 0.78), (-1.12, 0.63), (-1.46, 0.47), (-1.84, 0.39))]
    cloth(ante.gloss, cuff, lambda t, u, r, c: steel if c % 4 else light, 0.075, 34, lambda p: Vector((p.x, 0.1, p.z)), void)
    hoop(ante.gloss, cuff[0][:-1], 0.055, gold, 5)
    hoop(ante.gloss, ringPoints((0, -1.8, 0), 0.42, 0.42, 14), 0.05, brass, 5)
    for k in range(4):
        a = k * tau / 4 + tau / 8
        d = Vector((math.sin(a), 0, math.cos(a)))
        leaf(ante.gloss, d * 0.51 + Vector((0, -1.5, 0)), (d * 0.46 + Vector((0, 1, 0))), d, 0.5, 0.2, 0.08, gold)

    mao.gloss.box((0, -0.42, 0.0), (0.68, 0.78, 0.3), deep, (0, 0, 0), 0.08, 30, (0.82, 0.9))
    backHand = [[Vector((x, y, -0.13 - 0.1 * math.cos(x * 2.4))) for x in np.linspace(-0.4, 0.4, 5)] for y in (-0.08, -0.34, -0.6, -0.84)]
    cloth(mao.gloss, backHand, lambda t, u, r, c: steel, 0.07, 30, lambda p: Vector((0, 0, -1)), void)
    mao.gloss.box((0, -0.79, -0.13), (0.8, 0.13, 0.26), gold, (8, 0, 0), 0.04, 30)
    for f in range(4): mao.gloss.cone((-0.285 + f * 0.19, -0.8, -0.24), (0, -0.35, -1), 0.075, 0.18, gold, 5, 20)
    for f, (long, wide) in enumerate(((0.42, 0.17), (0.46, 0.18), (0.44, 0.175), (0.36, 0.16))):
        x = 0.285 - f * 0.19 if side > 0 else -0.285 + f * 0.19
        dedos.gloss.box((x, -long * 0.5, 0), (wide, long, 0.2), steel, (0, 0, 0), 0.045, 30)
        dedos.gloss.box((x, -0.04, -0.06), (wide * 1.12, 0.14, 0.18), brass, (0, 0, 0), 0.03, 30)
        pontas.gloss.box((x, -long * 0.42, 0.0), (wide * 0.92, long * 0.84, 0.18), deep, (0, 0, 0), 0.045, 30, None)
        pontas.gloss.cone((x, -long * 0.74, -0.01), (0, -1, 0.25), wide * 0.48, 0.3, steel, 5, 20)
    polegar.gloss.box((side * 0.1, -0.16, 0.06), (0.19, 0.4, 0.2), steel, (0, 0, side * 32), 0.05, 30)
    polegar.gloss.box((side * 0.28, -0.44, 0.1), (0.17, 0.34, 0.18), deep, (0, 0, side * 20), 0.045, 30)
    polegar.gloss.cone((side * 0.34, -0.6, 0.11), (side * 0.3, -1, 0.2), 0.08, 0.24, steel, 5, 20)


def dome(part, side, rows, r, colors, start=-112, end=112, lift=0.0, thick=0.1, count=13):
    grid = []
    for phi in rows:
        f = math.radians(phi)
        line = []
        for psi in np.linspace(math.radians(start), math.radians(end), count):
            peak = 1 + 0.1 * max(0, 1 - abs(psi) * 1.9)
            line.append(Vector((side * (math.cos(f) * math.cos(psi) * r[0] * peak), lift + math.sin(f) * r[1], math.cos(f) * math.sin(psi) * r[2])))
        grid.append(line)
    cloth(part.gloss, grid, colors, thick, 30, lambda p: Vector((p.x, p.y + 0.3, p.z)), void)
    return grid


left, right = arm['OmbroE'], arm['OmbroD']
for part, side, size in ((left, -1, 1.2), (right, 1, 1.08)):
    top = dome(part, side, (88, 64, 40, 12), (1.36 * size, 0.94 * size, 1.26 * size), lambda t, u, r, c: light if c in (5, 6) and r else steel, lift=-0.04)
    hoop(part.gloss, top[-1], 0.075, gold, 6, closed=False)
    two = dome(part, side, (20, 0, -18), (1.44 * size, 1.06 * size, 1.2 * size), lambda t, u, r, c: deep, -84, 84, lift=-0.32, count=11)
    hoop(part.gloss, two[-1], 0.055, brass, 5, closed=False)
    three = dome(part, side, (0, -16, -32), (1.36 * size, 1.1 * size, 1.04 * size), lambda t, u, r, c: steel if r == 0 else deep, -66, 66, lift=-0.62, count=11)
    hoop(part.gloss, three[-1], 0.055, gold, 5, closed=False)
    for k in range(7):
        psi, f = math.radians(-78 + k * 26), math.radians(20)
        p = Vector((side * math.cos(f) * math.cos(psi) * 1.43 * size, -0.04 + math.sin(f) * 0.98 * size, math.cos(f) * math.sin(psi) * 1.33 * size))
        part.gloss.rivet(p, (p.x, p.y + 0.1, p.z), 0.065, gold)
    guard = []
    for t in np.linspace(0, 1, 4):
        line = []
        for u in np.linspace(-1, 1, 9):
            tall = (1.32 if side < 0 else 1.05) * (1 - 0.62 * abs(u - 0.22) ** 1.6)
            line.append(Vector((side * (-0.62 + 0.42 * (1 - u * u) * 0.5 + 0.3 * t ** 1.5), 0.62 + tall * t, u * 0.98 * size)))
        guard.append(line)
    cloth(part.gloss, guard, lambda t, u, r, c: steel if r else deep, 0.09, 30, lambda p: Vector((side, 0.1, 0)), wine)
    hoop(part.gloss, [p + Vector((0, 0.02, 0)) for p in guard[-1]], 0.06, gold, 5, closed=False)
for k, (reach, size, tilt) in enumerate(((2.3, 1.0, 50), (1.85, 0.86, 27), (1.4, 0.7, 4))):
    t = math.radians(tilt)
    d = Vector((math.cos(t) * 0.92, math.sin(t), -0.2 - 0.1 * k))
    p = Vector((0.52 + 0.26 * k, 0.74 - 0.34 * k, -0.22 - 0.1 * k))
    leaf(right.gloss, p, d, (0.25, 0.1, 1), reach, size, 0.28, (steel, deep), 0.1, bend=0.0)
    leaf(right.gloss, p + Vector((0.1, 0, 0.1)), d, (0.25, 0.1, 1), reach * 0.72, size * 0.36, 0.24, gold, 0.1)
pool = Sdf(0.07)
pool.ball((-0.5, 0.9, 0.0), (0.72, 0.2, 0.72))
for k in range(9):
    a = k * tau / 9 + 0.3
    way = Vector((math.cos(a), 0, math.sin(a)))
    run = 0.5 + 0.36 * abs(math.sin(k * 1.9))
    p0, p1 = Vector((-0.5, 0.86, 0)) + way * 0.55, Vector((-0.5, 0.68, 0)) + way * (0.7 + run * 0.56) - Vector((0, run * 0.5, 0))
    pool.cap(p0, p1, 0.13, 0.1, k=0.12)
left.sculpt(pool, 600, wax, [(lambda p: p[:, 1] - 0.42, waxDark)], 60)
for k, (x, z, height, r) in enumerate(((-0.42, 0.02, 0.98, 0.19), (-0.74, 0.3, 0.64, 0.16), (-0.84, -0.26, 0.76, 0.165), (-0.34, -0.4, 0.5, 0.15), (-0.26, 0.42, 0.42, 0.15), (-1.04, 0.04, 0.4, 0.14))):
    candle(left, (x, 0.98 - 0.14 * abs(x + 0.5), z), (-0.06 * (x + 0.5), 1, 0.08 * z), height, r, 'E%d' % k, k + 40)


def link(geo, p, d, up, r=0.15, thick=0.045, color=deep):
    frame = Matrix.Translation(vec(p)) @ aim(d, up)
    rows = []
    for i in range(8):
        a = i * tau / 8
        middle = Vector((math.sin(a) * r * 0.72, 0, math.cos(a) * r * 1.25))
        out = Vector((math.sin(a), 0, math.cos(a)))
        rows.append([frame @ (middle + out * math.cos(s_ * tau / 3) * thick + Vector((0, math.sin(s_ * tau / 3) * thick, 0))) for s_ in range(3)])
    rows.append(rows[0])
    geo.loft(rows, color, 60, True, (False, False))


def chain(geo, points, color=deep, step=0.32, r=0.165, thick=0.052):
    points = [vec(p) for p in points]
    total = sum((q - p).length for p, q in zip(points, points[1:]))
    path = curve(points, max(3, int(total / step) + 1))
    for i in range(len(path) - 1):
        d = path[i + 1] - path[i]
        side = d.cross(Vector((0, 1, 0)))
        if side.length < 0.05: side = Vector((1, 0, 0))
        up = side.normalized()
        link(geo, (path[i] + path[i + 1]) / 2, d, up if i % 2 else d.cross(up), r, thick, color)


ante = arm['AntebracoE']
chain(ante.gloss, [(math.sin(t * tau * 1.7) * (0.6 - 0.05 * t), -0.62 - 0.52 * t, math.cos(t * tau * 1.7) * (0.6 - 0.05 * t)) for t in np.linspace(0, 1, 24)])
corrente = b.part('Corrente', 'AntebracoE', (-0.45, -1.2, -0.32), local=True)
chain(corrente.gloss, [(0, 0, 0), (-0.06, -0.8, -0.06), (0.02, -1.6, 0.04)])
corrente.gloss.ring((0.02, -1.86, 0.05), (1, 0, 0), 0.26, 0.07, brass, 12, 5)

for sign in (1, -1):
    stations = [(0.95, 0.46, 0.13), (1.5, 0.56, 0.16), (3.0, 0.54, 0.15), (3.3, 0.45, 0.15), (3.55, 0.53, 0.14), (5.4, 0.48, 0.12), (6.9, 0.42, 0.09), (7.7, 0.25, 0.05), (8.35, 0.0, 0.0)]
    vertices, faces, colors = [], [], []
    for i, (y, w, h) in enumerate(stations):
        right_ = 0.52 if i == 3 else w
        vertices += [Vector((-w, y, 0)), Vector((-w * 0.62, y, sign * h)), Vector((-w * 0.2, y, sign * h * 0.62)), Vector((w * 0.2, y, sign * h * 0.62)), Vector((right_ * 0.62, y, sign * h)), Vector((right_, y, 0))]
    for i in range(len(stations) - 1):
        for k, color in enumerate((light, steel, deep, steel, light)):
            quad = (i * 6 + k, i * 6 + k + 1, (i + 1) * 6 + k + 1, (i + 1) * 6 + k)
            faces.append(quad if sign > 0 else quad[::-1])
            colors.append(color)
    espada.gloss.mesh(vertices, faces, colors, 14)
for sign in (1, -1):
    z = sign * 0.105

    def stroke(a, c, w=0.05):
        d = Vector((c[0] - a[0], c[1] - a[1], 0))
        espada.glow.box(((a[0] + c[0]) / 2, (a[1] + c[1]) / 2, z), (w, d.length, 0.03), lume, (0, 0, -math.degrees(math.atan2(d.x, d.y))), 0)

    def drop(y, w, h):
        points = [(0, y - h * 0.42), (w, y - h * 0.08), (0, y + h * 0.58), (-w, y - h * 0.08)]
        faces = [(0, 1, 2, 3)] if sign > 0 else [(3, 2, 1, 0)]
        espada.glow.mesh([Vector((px, py, z + sign * 0.012)) for px, py in points], faces, [lume], 0)
    for y in (1.62, 3.42, 5.22): drop(y, 0.1, 0.62)
    for y in (2.4, 4.2):
        stroke((-0.1, y - 0.17), (0, y - 0.02))
        stroke((0.1, y - 0.17), (0, y - 0.02))
        stroke((-0.1, y + 0.05), (0, y + 0.2))
        stroke((0.1, y + 0.05), (0, y + 0.2))
    for y in (2.92, 4.72): stroke((0, y - 0.13), (0, y + 0.13), 0.055)
    for x, h in ((-0.1, 0.2), (0, 0.34), (0.1, 0.2)): stroke((x, 5.86), (x * 0.8, 5.86 + h), 0.045)
    stroke((-0.12, 5.86), (0.12, 5.86), 0.045)
espada.gloss.box((0, 0.86, 0), (0.94, 0.36, 0.44), gold, (0, 0, 0), 0.1, 30)
for side in (-1, 1):
    espada.gloss.tube([(side * 0.3, 0.86, 0), (side * 0.9, 0.82, 0), (side * 1.4, 1.0, 0), (side * 1.76, 1.44, 0)], [0.21, 0.18, 0.15, 0.0], gold, 7, 9, 45, 0.8, up=(0, 0, 1))
    leaf(espada.gloss, (side * 0.72, 0.9, 0), (side * 0.35, 1, 0), (0, 0, 1), 0.68, 0.32, 0.16, brass, 0.06 * side)
    leaf(espada.gloss, (side * 0.98, 0.74, 0), (side * 0.6, -1, 0), (0, 0, 1), 0.55, 0.28, 0.14, brass, -0.06 * side)
for sign in (1, -1):
    espada.gloss.ring((0, 0.88, sign * 0.24), (0, 0, 1), 0.17, 0.045, brass, 12, 4)
    espada.glow.ball((0, 0.88, sign * 0.24), (0.13, 0.13, 0.07), lume, detail=1, crease=0)
espada.tube([(0, 0.72, 0), (0, 0.1, 0), (0, -1.1, 0)], [0.15, 0.17, 0.14], lambda t, s_: wine if int(t * 15) % 2 else 'Leather', 7, 16, 40)
espada.gloss.lathe([(0.12, -1.34), (0.22, -1.26), (0.24, -1.16), (0.14, -1.06)], gold, 9, 30)
for k in range(5):
    a = k * tau / 5
    d = Vector((math.sin(a), 0, math.cos(a)))
    espada.gloss.tube([d * 0.16 + Vector((0, -1.3, 0)), d * 0.32 + Vector((0, -1.54, 0)), d * 0.27 + Vector((0, -1.78, 0)), Vector((0, -1.96, 0))], [0.045, 0.05, 0.05, 0.05], gold, 4, 6, 50)
espada.gloss.cone((0, -1.92, 0), (0, -1, 0), 0.1, 0.28, gold, 6)
b.part('VelaP0', 'Espada', (0, -1.76, 0))


def mantle():
    geo = Geo()
    rows, columns = 18, 25
    grid = []
    for r in range(rows):
        t = r / (rows - 1)
        line = []
        for c in range(columns):
            u = c / (columns - 1) * 2 - 1
            wide = 1.75 + 1.7 * t ** 0.85
            fold = 0.24 * t ** 0.7 * math.cos(u * 16 + 0.6)
            y = 7.72 - 8.3 * t + 0.22 * (1 - abs(u)) * (1 - t)
            z = -1.28 - 0.5 * math.sin(t * 2.2) - 0.9 * t ** 2 + 0.62 * u * u * (1 - 0.35 * t) + fold
            line.append(Vector((u * wide, max(0.06 - rise, y), z - (0.35 * t if y < 0.1 - rise else 0))))
        grid.append(line)
    points = [p for line in grid for p in line]
    ragged = [3, 1, 2, 4, 1, 0, 3, 2, 1, 2, 4, 2, 0, 1, 3, 2, 0, 2, 4, 1, 2, 1, 3, 1]
    faces, colors = [], []
    for r in range(rows - 1):
        for c in range(columns - 1):
            if r >= rows - 1 - ragged[c]: continue
            faces.append([r * columns + c, r * columns + c + 1, (r + 1) * columns + c + 1, (r + 1) * columns + c])
            colors.append(wax if c in (0, columns - 2) else gold if c in (1, columns - 3) else red)
    for c in range(columns - 1):
        r = rows - 1 - ragged[c]
        if r >= rows - 1: continue
        faces.append([r * columns + c, r * columns + c + 1, (r + 1) * columns + c + (c % 2)])
        colors.append(wine)
    size = len(points)
    vertices = points + [p + Vector((0, 0, 0.05)) for p in points]
    layer = faces + [[i + size for i in f[::-1]] for f in faces]
    geo.mesh(vertices, layer, colors + [wine for _ in faces], 50)
    a, c_, d = (vertices[i] for i in layer[0][:3])
    if (c_ - a).cross(d - a).z > 0: geo.f = [f[::-1] for f in geo.f]
    return geo


b.save()


def scene(mood):
    s = bpy.context.scene
    s.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else s.render.engine
    for o in [o for o in s.objects if o.get('cena')]: bpy.data.objects.remove(o, do_unlink=True)
    world = s.world or bpy.data.worlds.new('mundo')
    s.world = world
    world.use_nodes = True
    sky = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    night = mood == 'caverna'
    sky.inputs[0].default_value = (0.02, 0.075, 0.1, 1) if night else (0.36, 0.46, 0.56, 1)
    sky.inputs[1].default_value = 0.9 if night else 0.75

    def lamp(kind, energy, rotation=None, place_=None, color=(1, 1, 1), size=0.5):
        data = bpy.data.lights.new('luz', kind)
        data.energy = energy
        data.color = color
        if kind == 'SUN': data.angle = 0.02
        else: data.shadow_soft_size = size
        o = bpy.data.objects.new('luz', data)
        o['cena'] = 1
        if rotation: o.rotation_euler = [math.radians(a) for a in rotation]
        if place_: o.location = (-place_[0], -place_[2], place_[1])
        s.collection.objects.link(o)
    if night:
        lamp('SUN', 0.85, (38, 0, 160), color=(0.35, 0.85, 1.0))
        lamp('SUN', 0.35, (60, 0, 20), color=(0.4, 0.6, 1.0))
        lamp('POINT', 260, place_=(0, 9.6, 1.8), color=(0.35, 0.85, 1.0))
    else:
        lamp('SUN', 3.4, (52, 0, 40))
        lamp('SUN', 0.8, (60, 0, 220))
    floor = bpy.data.meshes.new('chao')
    floor.from_pydata([(-90, -90, 0), (90, -90, 0), (90, 90, 0), (-90, 90, 0)], [], [(0, 1, 2, 3)])
    floor.materials.append(swatch('CavernRock' if night else 'CastleStone'))
    o = bpy.data.objects.new('chao', floor)
    o['cena'] = 1
    s.collection.objects.link(o)
    man = bpy.data.meshes.new('gente')
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector((v.co.x * 0.55, v.co.y * 0.35, (v.co.z + 0.5) * 1.8))
    bm.to_mesh(man)
    bm.free()
    man.materials.append(swatch('ClothRed'))
    o = bpy.data.objects.new('gente', man)
    o['cena'] = 1
    o.location = (4.4, -3.6, 0)
    s.collection.objects.link(o)


def bloom(path, amount=0.9):
    from PIL import Image, ImageFilter, ImageChops
    image = Image.open(path).convert('RGB')
    bright = image.point(lambda v: max(0, v - 190) * 3)
    glow = Image.new('RGB', image.size)
    for r in (3, 9, 24): glow = ImageChops.add(glow, bright.filter(ImageFilter.GaussianBlur(r)).point(lambda v: int(v * amount * 0.5)))
    ImageChops.screen(image, glow).save(path)


def shoot(name, eye, look, lens=40, size=(900, 900), mood='dia', glow=False):
    os.makedirs(shots, exist_ok=True)
    s = bpy.context.scene
    scene(mood)
    data = bpy.data.cameras.new('camera')
    data.lens = lens
    data.clip_end = 400
    camera = bpy.data.objects.new('camera', data)
    camera['cena'] = 1
    to = lambda p: Vector((-p[0], -p[2], p[1]))
    camera.location = to(eye)
    camera.rotation_euler = (to(look) - to(eye)).to_track_quat('-Z', 'Y').to_euler()
    s.collection.objects.link(camera)
    s.camera = camera
    s.render.resolution_x, s.render.resolution_y = size
    s.view_settings.view_transform = 'Standard'
    path = os.path.join(shots, 'rei_%s.png' % name)
    s.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print('FOTO', path)
    return path


def dress():
    cape = b.part('Capa', 'Peito', (0, 5.3, 0))
    cape.put(mantle())
    b.objects['Capa'] = (b.solid('Capa', cape, cape.origin()), cape)
    for name, part in list(b.parts.items()):
        if not name.startswith('Vela'): continue
        spot = part.pivot
        tongue = Geo().tube([spot + Vector((0, -0.02, 0)), spot + Vector((0, 0.09, 0)), spot + Vector((0.01, 0.2, 0)), spot + Vector((0, 0.38, 0))], [0.02, 0.075, 0.055, 0.0], lume, 6)
        b.objects[name] = (b.solid(name, tongue, spot), part)


mode = argument() if __name__ == '__main__' else 'rapido'
if mode != 'rapido':
    dress()
    relaxed = {'BracoE': (6, 0, -16), 'BracoD': (-34, 0, 14), 'AntebracoE': (-22, 0, 0), 'AntebracoD': (-46, 0, 0), 'MaoD': (0, 90, 0), 'DedosD': (-72, 0, 0), 'PontasD': (-78, 0, 0), 'DedosE': (-18, 0, 0), 'PontasE': (-22, 0, 0), 'CoxaE': (-4, 0, -5), 'CoxaD': (-10, 0, 6), 'CanelaD': (8, 0, 0), 'PeE': (4, 0, 5), 'PeD': (2, 0, -6), 'Elmo': (6, 0, 0)}
    b.pose(relaxed, {'Quadril': (0, rise, 0)})
    if mode in ('', 'dia'):
        for name, angle in (('frente', 12), ('lado', 90), ('costas', 196), ('tres', 52)):
            a = math.radians(angle)
            shoot('dia_' + name, (math.sin(a) * 23, 6.6, math.cos(a) * 23), (0, 5.8, 0), 44)
    if mode in ('', 'perto'):
        shoot('perto_rosto', (1.8, 9.2 + rise, 6.0), (0, 9.2 + rise, 0), 40)
        shoot('perto_peito', (-2.6, 7.4 + rise, 6.4), (0, 6.6 + rise, 0), 36)
        shoot('perto_pernas', (3.6, 2.6, 7.6), (0, 2.6, 0), 36)
        shoot('perto_ombro', (-6.6, 9.4 + rise, 3.4), (-1.9, 7.9 + rise, 0), 40)
    if mode in ('', 'noite'):
        shoot('noite_olho', (1.4, 1.75, 13.5), (0, 6.0, 0), 24, (900, 900), 'caverna')
        shoot('noite_longe', (-11, 1.8, 26), (0, 6.0, 0), 36, (1200, 750), 'caverna')
