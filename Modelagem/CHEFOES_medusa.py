from MEDUSA_kit import *

b = Boss('medusa_lume')
rng = random.Random(41)
hover = 7.8
step = 2 * math.pi / lobes

corpo = b.part('Corpo', None, (0, 0, 0))
sino = b.part('Sino', 'Corpo', (0, 0, 0))
dentro = b.part('Dentro', 'Corpo', (0, 0, 0))
torre = b.part('Torre', 'Corpo', (0, 2.0, 0))
sineta = b.part('Sineta', 'Corpo', (0, 1.5, 0))
veu = b.part('Veu', None, (0, 0, 0), prop=True)
renda = b.part('Renda', None, (0, 0, 0), prop=True)
fio = b.part('Fio', None, (0, 0, 0), prop=True)


def dome():
    around = lobes * 6
    spots = [0.0, 0.07, 0.14, 0.215, 0.29, 0.365, 0.44, 0.515, 0.59, 0.66, 0.725, 0.785, 0.84, 0.895, 0.948, 1.0]
    vertices, faces, paint = [skin(0, 0.0)], [], []
    for s in spots[1:]:
        for k in range(around): vertices.append(skin(k * 2 * math.pi / around, s))
    for k in range(around):
        n = (k + 1) % around
        faces.append((0, 1 + k, 1 + n))
        paint.append('LumeCyan')
    for i in range(len(spots) - 2):
        s = (spots[i + 1] + spots[i + 2]) / 2
        for k in range(around):
            n = (k + 1) % around
            a, c, d, e = 1 + i * around + k, 1 + i * around + n, 1 + (i + 1) * around + n, 1 + (i + 1) * around + k
            u = abs(((k + 0.5) % 6) / 6 * 2 - 1)
            glass = 0.42 < s < 0.94 and u < 0.74 * (1 - max(0, (0.66 - s) / 0.24) ** 1.9)
            if s < 0.18: color = 'LumeCyan'
            elif s < 0.3: color = 'VeilBlue' if u < 0.5 else 'LumeBlue'
            elif glass: color = 'LumeViolet' if u < 0.4 else 'VeilBlue'
            elif s > 0.94: color = 'LumeCyan'
            elif s > 0.8: color = 'LumeBlue'
            else: color = 'LumeBlueDeep' if u > 0.5 else 'VeilDeep' if s > 0.4 else 'LumeBlueDeep'
            if (k + i) % 2: faces += [(a, e, c), (c, e, d)]
            else: faces += [(a, e, d), (a, d, c)]
            paint += [color, color]
    sino.gel.mesh(vertices, faces, paint, 0)


def arch(theta, wide, base, spring, top, count=8):
    left, right = [], []
    for q in np.linspace(0, 1, count):
        s = base + (top - base) * q
        rise = max(0.0, (spring - s) / (spring - top))
        u = wide * (1 - rise ** 1.9)
        left.append((theta - u, s))
        right.append((theta + u, s))
    return left + right[::-1][1:]


def tracery():
    light = sino.glow
    for k in range(lobes):
        a = k * step
        trace(light, [(a, s) for s in np.linspace(0.2, 0.985, 15)], [0.03, 0.045, 0.06, 0.075], [0.04, 0.06, 0.08], lambda t: 'LumeBlue' if t < 0.7 else 'LumeCyan')
        c = a + step / 2
        trace(light, arch(c, step * 0.37, 0.95, 0.68, 0.42, 11), [0.05, 0.085, 0.05], 0.06, 'LumeCyan')
        eye = skin(c, 0.36, 0.02)
        out = normal(c, 0.36)
        light.ball(eye, (0.13, 0.13, 0.13), 'LumeWhite', detail=1, crease=0)
        tip = skin(a, 1.0)
        light.ball(tip + Vector((0, -0.08, 0)), (0.17, 0.21, 0.17), 'LumeWhite', detail=1, crease=0)
        trace(light, arch(c, step * 0.44, 0.34, 0.27, 0.17, 7), 0.035, 0.04, 'LumeBlue')
    for k in range(44):
        q, s = k * 2.399963, 0.2 + 0.19 * ((k * 0.618) % 1)
        if abs(((q / step) % 1) - 0.0) < 0.1: continue
        size = 0.035 + 0.035 * ((k * 0.37) % 1)
        light.ball(skin(q, s, 0.015), (size, size, size), 'LumeWhite' if k % 3 == 0 else 'LumeCyan', detail=0, crease=0)
    trace(light, [(q, 0.165) for q in np.linspace(0, 2 * math.pi, lobes * 4 + 1)[:-1]], 0.07, 0.06, 'LumeCyan', True)
    lip = [(q, 0.995) for q in np.linspace(0, 2 * math.pi, lobes * 6 + 1)[:-1]]
    trace(light, lip, 0.05, 0.05, 'LumeCyan', True)


def crown():
    top = skin(0, 0).y
    sino.gel.lathe([(1.12, top - 0.3), (0.74, top + 0.06), (0.46, top + 0.34), (0.3, top + 0.62), (0.1, top + 0.8)], 'LumeBlue', 12, 0)
    sino.glow.crystal((0, top + 0.1, 0), (0.02, 1, 0.03), 0.3, 2.3, ['LumeCyan', 'LumeWhite', 'LumeBlue'], 'LumeWhite', 6, 0.1, neck=0.8, shoulder=0.4)
    for ring, (count, r, tall, wide, lean) in enumerate(((6, 0.62, 1.35, 0.19, 0.3), (10, 1.12, 0.78, 0.14, 0.7))):
        for k in range(count):
            a = (k + 0.5 * ring) * 2 * math.pi / count
            out = Vector((math.sin(a), 0, math.cos(a)))
            sino.glow.crystal(Vector((0, top - 0.02 - 0.22 * ring, 0)) + out * r, out * lean + Vector((0, 1, 0)), wide, tall * (1 if k % 2 else 0.78), ['LumeCyan', 'LumeBlue', 'LumeViolet', 'LumeCyan', 'LumeWhite'], 'LumeWhite', 5, 0.1, shoulder=0.45)


def hollow():
    around = lobes * 4
    count = len(lining) * 2 - 1
    vertices, faces, paint = [], [], []
    for i in range(count - 1):
        r, y = line(lining, i / (count - 1))
        for k in range(around):
            a = k * 2 * math.pi / around
            wide = r * (1 + 0.05 * (1 - i / count) * (lobe(a) ** 0.62 - 0.5))
            hang = 0.62 * max(0, 1 - i / 2.0) * lobe(a) ** 1.25
            vertices.append(Vector((math.sin(a) * wide, y - hang, math.cos(a) * wide)))
    top = len(vertices)
    vertices.append(Vector((0, line(lining, 1)[1], 0)))
    bands = ('LumeBlue', 'VeilBlue', 'LumeViolet', 'VeilDeep')
    for i in range(count - 2):
        for k in range(around):
            n = (k + 1) % around
            a, c, d, e = i * around + k, i * around + n, (i + 1) * around + n, (i + 1) * around + k
            color = 'LumeCyan' if i == 0 else bands[(i // 2 + (k // 4) % 2) % 4]
            if (k + i) % 2: faces += [(a, e, c), (c, e, d)]
            else: faces += [(a, d, c), (a, e, d)]
            paint += [color, color]
    for k in range(around):
        faces.append(((count - 2) * around + (k + 1) % around, (count - 2) * around + k, top))
        paint.append('LumeCyan')
    dentro.gel.mesh(vertices, faces, paint, 0)
    for k in range(lobes):
        a = k * step
        out = Vector((math.sin(a), 0, math.cos(a)))
        path, ways = [], []
        for t in np.linspace(0.04, 0.86, 10):
            r, y = line(lining, t)
            e = line(lining, min(1, t + 0.03))
            d = Vector((out.x * (e[0] - r), e[1] - y, out.z * (e[0] - r)))
            n = out.cross(Vector((0, 1, 0))).cross(d).normalized()
            if n.dot(-out - Vector((0, 0.4, 0))) < 0: n = -n
            path.append(out * (r * 0.985) + Vector((0, y, 0)) + n * 0.03)
            ways.append(n)
        strip(dentro.glow, path, ways, [0.09, 0.07, 0.05], 0.05, 'LumeCyan' if k % 2 else 'LumeWhite')
    for t, w in ((0.3, 0.05), (0.58, 0.05)):
        r, y = line(lining, t)
        path = [Vector((math.sin(q) * r * 0.985, y, math.cos(q) * r * 0.985)) for q in np.linspace(0, 2 * math.pi, 33)[:-1]]
        strip(dentro.glow, path, [Vector((-p.x, -2.4, -p.z)).normalized() for p in path], w, 0.05, 'LumeBlue', True)
    for k in range(5):
        a = k * 2 * math.pi / 5
        out, side = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a)))
        path = [out * (1.75 - math.cos(q) * 0.55) + side * math.sin(q) * 0.72 + Vector((0, 5.02 + 0.22 * math.cos(q), 0)) for q in np.linspace(-2.35, 2.35, 13)]
        dentro.glow.tube(path, [0.08, 0.15, 0.2, 0.15, 0.08], lambda t, s: 'GeodePink' if s % 2 else 'LumeViolet', 5, 0, 0, 0.8, bumps=lambda t, i: 1.2 if i % 2 else 0.84)


def stone(target, c, size, seed, color='CastleStone', rot=(0, 0, 0), bevel=0.05): target.rock(c, size, seed, color, rot, 4, bevel, 0, 0.12)


def shaft(x, z, bottom, top, seed):
    torre.lathe([(0.3, bottom + 0.1), (0.31, top - 0.3)], lambda i, s: 'CastleStone' if s % 2 else 'CastleStoneLight', 8, 0, Matrix.Translation((x, 0, z)))
    for k, y in enumerate(np.arange(bottom + 0.55, top - 0.4, 0.62)): torre.lathe([(0.3, y - 0.03), (0.335, y - 0.02), (0.335, y + 0.04), (0.3, y + 0.05)], 'CastleStoneDark', 8, 0, Matrix.Translation((x, 0, z)))
    stone(torre, (x, bottom, z), (0.74, 0.55, 0.7), seed, 'CastleStoneDark', (seed * 13 % 30, seed * 40, 8), 0.05)
    stone(torre, (x + 0.12, bottom - 0.32, z - 0.08), (0.42, 0.36, 0.44), seed + 5, 'CastleStone', (30, seed * 70, 18), 0.04)


def capital(x, z, y):
    torre.box((x, y - 0.17, z), (0.66, 0.16, 0.66), 'CastleStoneDark', bevel=0.05)
    torre.box((x, y - 0.03, z), (0.86, 0.17, 0.86), 'CastleStoneLight', bevel=0.05)


def ogive(half, base, spring, tip, count):
    return [Vector((half * (1 - max(0, (y - spring) / (tip - spring)) ** 1.9), y, 0)) for y in [base] + list(np.linspace(spring, tip, count))]


def belfry():
    h, eaves = 1.36, 3.12
    corners = ((-1, -1), (1, -1), (1, 1), (-1, 1))
    for i, (x, z) in enumerate(corners):
        bottom = -0.5 - 0.22 * (i % 3)
        if i == 2:
            shaft(x * h, z * h, bottom, 1.15, i + 2)
            stone(torre, (x * h, 0.98, z * h), (0.62, 0.42, 0.6), 21, 'CastleStoneLight', (12, 30, -14), 0.04)
            continue
        shaft(x * h, z * h, bottom, 2.0, i + 2)
        capital(x * h, z * h, 1.9)
    for side in range(4):
        frame = Matrix.Rotation(side * math.pi / 2, 4, 'Y')
        ruined = side in (0, 1)
        inner = ogive(0.98, 1.95, 1.98, 2.86, 6)
        outline = [Vector((-1.66, 1.95, 0)), Vector((-1.66, eaves, 0)), Vector((1.66, eaves, 0)), Vector((1.66, 1.95, 0))] + inner + [Vector((-p.x, p.y, 0)) for p in inner[::-1][1:]]
        if side == 0: outline = [Vector((-1.66, 1.95, 0)), Vector((-1.66, eaves, 0)), Vector((1.66, eaves, 0)), Vector((1.66, 2.82, 0)), Vector((1.3, 2.62, 0)), Vector((0.95, 2.78, 0)), Vector((0.62, 2.6, 0))] + [p for p in inner if p.x < 0.55] + [Vector((-p.x, p.y, 0)) for p in inner[::-1][1:]]
        if side == 1: outline = [Vector((-1.66, 2.86, 0)), Vector((-1.66, eaves, 0)), Vector((1.66, eaves, 0)), Vector((1.66, 1.95, 0))] + inner + [Vector((-p.x, p.y, 0)) for p in inner[::-1][1:] if p.x < 0.5] + [Vector((-0.7, 2.55, 0)), Vector((-1.05, 2.74, 0)), Vector((-1.35, 2.6, 0))]
        wall = Geo().slab(outline, (0, 0, 1), 0.42, 'CastleStone', 0.03, 0)
        torre.put(wall, frame @ Matrix.Translation((0, 0, h)))
        rib = [p for p in inner if side != 0 or p.x < 0.55]
        for way in (1, -1):
            if way > 0 and side == 0: path = rib
            elif way < 0 and side == 1: path = [p for p in inner if p.x < 0.5]
            else: path = inner
            if len(path) > 1: torre.tube([frame @ Vector((p.x * way, p.y, h + 0.2)) for p in path], 0.1, 'CastleStoneLight', 4, 0, 0)
        if not ruined: torre.glow.ball(frame @ Vector((0, 3.0 - 0.02, h + 0.27)), (0.1, 0.12, 0.06), 'TorchGlow', detail=1, crease=0)
    torre.box((0, eaves + 0.1, 0), (3.62, 0.2, 3.62), 'CastleStoneDark', bevel=0.05)
    torre.box((0, eaves + 0.27, 0), (3.84, 0.15, 3.84), 'CastleStoneLight', bevel=0.05)
    foot, peak = eaves + 0.34, 5.86
    steps = [(0.0, 1.62), (0.1, 1.3), (0.28, 0.98), (0.48, 0.7), (0.68, 0.43), (0.86, 0.19), (1.0, 0.03)]
    for side in range(4):
        frame = Matrix.Rotation(side * math.pi / 2, 4, 'Y')
        for r in range(len(steps) - 1):
            (t0, w0), (t1, w1) = steps[r], steps[r + 1]
            y0, y1 = foot + (peak - foot) * t0, foot + (peak - foot) * t1
            tiles = max(1, 6 - r)
            for k in range(tiles):
                if (side, r, k) in ((0, 0, 4), (0, 1, 3), (0, 1, 4), (0, 2, 3), (1, 0, 0), (1, 1, 0), (2, 2, 1)): continue
                u0, u1 = -1 + 2 * k / tiles, -1 + 2 * (k + 1) / tiles
                drop = 0.05 * ((k * 3 + r + side) % 3)
                quad = [Vector((u0 * w0, y0 - drop, w0 + 0.09)), Vector((u1 * w0, y0 - drop, w0 + 0.09)), Vector((u1 * w1, y1 + 0.04, w1 + 0.02)), Vector((u0 * w1, y1 + 0.04, w1 + 0.02))]
                n = (quad[1] - quad[0]).cross(quad[3] - quad[0]).normalized()
                torre.put(Geo().loft([[frame @ (p - n * 0.1) for p in quad], [frame @ p for p in quad]], ('CastleRoof', 'CastleRoofDark', 'CastleRoof')[(k + r + side) % 3], 0))
        ridge = [frame @ Vector((w + 0.05, foot + (peak - foot) * t + 0.02, w + 0.05)) for t, w in steps]
        torre.gloss.tube(ridge, [0.09, 0.08, 0.07, 0.06, 0.05], 'AgedGold', 4, 0, 0)
        spot = frame @ Vector((1.68, eaves + 0.34, 1.68))
        if side != 3:
            torre.box(spot + Vector((0, 0.2, 0)), (0.36, 0.42, 0.36), 'CastleStoneLight', bevel=0.04)
            torre.lathe([(0.27, 0.4), (0.03, 0.98)], 'CastleStoneDark', 4, 0, Matrix.Translation(spot))
            torre.gloss.ball(spot + Vector((0, 1.02, 0)), 0.085, 'AgedGold', detail=1, crease=40)
        else: stone(torre, spot + Vector((0, 0.1, 0)), (0.42, 0.3, 0.4), 33, 'CastleStoneLight', (8, 20, 6), 0.04)
        if side != 1:
            at = frame @ Matrix.Translation((0, foot + 0.3, 1.16))
            torre.box((0, 0.1, 0), (0.62, 0.62, 0.5), 'CastleStoneDark', bevel=0.04, matrix=at)
            for way in (-1, 1): torre.box((way * 0.2, 0.52, 0.04), (0.56, 0.09, 0.66), 'CastleRoofDark', (0, 0, -way * 48), 0.02, matrix=at)
            torre.glow.slab([at @ Vector(p) for p in ((-0.17, -0.12, 0.27), (0.17, -0.12, 0.27), (0.17, 0.16, 0.27), (0, 0.4, 0.27), (-0.17, 0.16, 0.27))], frame @ Vector((0, 0, 1)), 0.05, 'TorchGlow', 0.01)
    torre.lathe([(1.86, foot - 0.02), (1.1, foot + 0.72), (0.2, peak - 0.35)], 'GhostWoodDark', 4, 0, Matrix.Rotation(0, 4, 'Y'))
    torre.gloss.lathe([(0.08, peak - 0.1), (0.2, peak + 0.02), (0.08, peak + 0.12), (0.05, peak + 0.26)], 'AgedGold', 8, 20)
    torre.box((0, 1.98, 0), (0.3, 0.32, 2.9), 'GhostWoodDark', (0, 0, 0), 0.04)
    torre.box((0.0, 1.7, 0.0), (2.5, 0.26, 0.3), 'GhostWood', (0, 0, -3), 0.04)
    for side in (-1, 1): torre.gloss.box((side * 0.42, 1.7, 0), (0.12, 0.36, 0.4), 'BrassDark', (0, 0, -3), 0.02)
    for i, (x, y, z, s) in enumerate(((-2.1, -0.75, -0.9, 0.55), (1.7, -1.1, -1.75, 0.42), (2.35, 0.55, 1.75, 0.62), (1.75, 1.75, 2.15, 0.4), (2.9, 1.5, 0.7, 0.34), (-1.5, -1.15, 1.95, 0.36), (2.75, -0.35, -0.5, 0.44), (-2.75, 1.1, 0.7, 0.38), (0.4, -0.9, -2.55, 0.4), (-1.0, 1.0, 2.75, 0.3))): stone(torre, (x, y, z), (s, s * 0.8, s * 1.1), 11 + i, ('CastleStone', 'CastleStoneDark', 'CastleStoneLight')[i % 3], (i * 37 % 60, i * 71 % 360, i * 23 % 50))
    for i, (x, y, z, h_) in enumerate(((-1.36, 0.35, 1.72, 0.42), (-1.72, 0.95, -1.36, 0.36), (1.36, 0.1, -1.74, 0.5), (1.74, 1.1, -1.2, 0.34), (1.36, 1.24, 1.4, 0.46), (-1.74, -0.2, 1.2, 0.34), (-1.3, 0.9, -1.72, 0.3))):
        foot_ = Vector((x, y, z))
        if i != 4: torre.box(foot_, (0.34, 0.1, 0.34), 'CastleStoneDark', (0, i * 20, 0), 0.03)
        torre.rod(foot_ + Vector((0, 0.05, 0)), foot_ + Vector((0, h_, 0)), 0.085, 0.07, 'OldBone', 7)
        torre.glow.ball(foot_ + Vector((0, h_ + 0.13, 0)), (0.06, 0.14, 0.06), 'TorchGlow', detail=1, crease=0)


def tendons():
    for i, (a, t, x, y, z) in enumerate(((20, 0.42, -1.3, 2.2, 1.5), (75, 0.5, 1.6, 2.4, 1.0), (135, 0.4, 1.5, 0.6, -1.5), (190, 0.52, 0.2, 3.1, -1.8), (240, 0.4, -1.5, 0.2, -1.5), (300, 0.48, -1.7, 1.4, 1.2), (350, 0.62, 0.4, 3.3, 1.8), (110, 0.64, 1.7, 3.3, -0.4))):
        r, h = line(lining, t)
        q = math.radians(a)
        start, end = Vector((math.sin(q) * r, h, math.cos(q) * r)), Vector((x, y, z))
        middle = start.lerp(end, 0.5) + Vector((0, -0.55, 0))
        dentro.glow.tube([start, middle, end], [0.24, 0.09, 0.06, 0.13], 'LumeViolet' if i % 2 else 'VeilBlue', 5, 8, 0)


def clapper():
    pivot = Vector((0, 1.5, 0))
    shape = [(0.0, 0.62), (0.22, 0.62), (0.5, 0.52), (0.7, 0.28), (0.78, -0.05), (0.84, -0.5), (0.93, -0.95), (1.1, -1.35), (1.34, -1.62), (1.42, -1.76), (1.36, -1.84), (1.18, -1.78), (0.98, -1.5), (0.8, -1.0), (0.7, -0.4), (0.5, 0.1), (0.0, 0.2)]
    tint = lambda i, s: 'AgedGoldDark' if i in (2, 5, 9) else 'BrassDark' if i > 10 else 'AgedGold'
    at = Matrix.Translation(pivot + Vector((0, -0.95, 0)))
    sineta.gloss.lathe(shape, tint, 20, 24, at)
    for y, r in ((-0.12, 0.8), (-0.62, 0.88), (-1.42, 1.17)): sineta.gloss.ring(pivot + Vector((0, y - 0.95, 0)), (0, 1, 0), r, 0.045, 'Brass', 20, 4, 30)
    for side in (-1, 1): sineta.gloss.tube([pivot + Vector((side * 0.2, -0.38, 0)), pivot + Vector((side * 0.34, -0.1, 0)), pivot + Vector((side * 0.2, 0.16, 0)), pivot + Vector((0, 0.24, 0))], [0.09, 0.1, 0.1, 0.08], 'AgedGoldDark', 6, 7, 40)
    for k in range(14):
        a = k * 2 * math.pi / 14
        out = Vector((math.sin(a), 0, math.cos(a)))
        c = pivot + Vector((0, -1.95, 0)) + out * 0.985
        tall = (0.24, 0.16, 0.24, 0.2)[k % 4]
        sineta.glow.box(c, (0.05, tall, 0.05), 'TorchGlow', (0, math.degrees(a), (0, 24, -18, 0)[k % 4]), 0)
        if k % 2: sineta.glow.box(c + Vector((0, 0.08 * (1 if k % 4 == 1 else -1), 0)), (0.17, 0.045, 0.05), 'TorchGlow', (0, math.degrees(a), 0), 0)
    crack = [(0.18, -0.9), (0.24, -1.2), (0.16, -1.45), (0.27, -1.75), (0.2, -2.05), (0.3, -2.35)]
    points = []
    for a, y in crack:
        r = np.interp(-(y + 0.95), [-0.5, 0.05, 0.5, 0.95, 1.35], [0.62, 0.79, 0.85, 0.94, 1.1])
        points.append(pivot + Vector((math.sin(a) * r, y, math.cos(a) * r)))
    strip(sineta.glow, points, [Vector((p.x, 0, p.z)).normalized() for p in points], [0.02, 0.05, 0.04, 0.05, 0.03], 0.035, 'LumeWhite')
    heart = pivot + Vector((0, -2.55, 0))
    sineta.rod(pivot + Vector((0, -0.9, 0)), heart + Vector((0, 0.4, 0)), 0.06, 0.08, 'BrassDark', 6)
    core = b.part('Lume', 'Sineta', heart)
    core.glow.ball(heart, (0.52, 0.6, 0.52), 'LumeWhite', detail=1, crease=0)
    for k in range(6):
        a = k * math.pi / 3
        out = Vector((math.sin(a), 0, math.cos(a)))
        core.glow.crystal(heart + out * 0.3 + Vector((0, -0.1, 0)), out * 0.8 + Vector((0, -0.65, 0)), 0.12, 0.52, ['LumeCyan', 'LumeWhite', 'TorchGlow'], 'LumeWhite', 5, 0.1)
    core.glow.crystal(heart + Vector((0, -0.25, 0)), (0, -1, 0), 0.2, 0.85, ['LumeWhite', 'LumeCyan', 'LumeWhite'], 'LumeWhite', 6, 0.05)


def lace(t, u, r, c):
    edge = abs(u)
    if edge > 0.7: return 'LumeWhite' if t < 0.22 else 'GeodePink' if t < 0.52 else 'LumeViolet' if t < 0.8 else 'LumeCyan'
    if edge > 0.35: return 'LumeCyan' if t < 0.16 else 'LumeViolet' if t < 0.62 else 'VeilBlue'
    return 'VeilBlue' if t < 0.4 else 'LumeBlueDeep'


dome()
tracery()
crown()
hollow()
belfry()
tendons()
clapper()
veil(veu, 42, 9, [0.22, 0.55, 0.95, 1.2, 1.25, 1.1, 0.8, 0.45, 0.04], [0.03, 0.25, 0.5, 0.64, 0.66, 0.56, 0.42, 0.24, 0.01], lace)
veil(renda, 26, 5, [0.14, 0.36, 0.52, 0.52, 0.42, 0.28, 0.03], [0.03, 0.2, 0.34, 0.38, 0.32, 0.2, 0.01], lambda t, u, r, c: 'LumeWhite' if abs(u) > 0.5 else 'LumeCyan' if t < 0.4 else 'LumeViolet')
thread(fio, 36, 5, [0.11, 0.08, 0.06, 0.048, 0.036, 0.022], 12, lambda t, bead: 'LumeWhite' if bead else 'LumeBlue' if t < 0.4 else 'LumeViolet' if t < 0.75 else 'LumeCyan', 1.75)

b.save()


def idle_nodes(k, wind=0.0):
    a = k * step / 2
    out = Vector((math.sin(a), 0, math.cos(a)))
    side = Vector((math.cos(a), 0, -math.sin(a)))
    length = (8.8, 5.2, 7.6, 6.1)[k % 4]
    root = squeeze(skin(a, 1.0), wind)
    nodes = []
    for i in range(10):
        t = i / 9
        sway = side * math.sin(t * 4.2 + k * 1.7) * 0.75 * t + out * (0.6 * math.sin(t * 3.1 + k) - 0.9 * t) * t
        nodes.append(root + Vector((0, -length * t, 0)) + sway)
    return nodes, out


def veil_nodes(k, count, radius, length):
    a = (k + 0.5) * 2 * math.pi / count
    out = Vector((math.sin(a), 0, math.cos(a)))
    side = Vector((math.cos(a), 0, -math.sin(a)))
    nodes = []
    for i in range(9):
        t = i / 8
        nodes.append(out * (radius + 0.5 * math.sin(t * 2.6) + 0.3 * math.sin(t * 3.6 + k)) + side * math.sin(t * 3.4 + k * 2.1) * 0.5 * t + Vector((0, 0.15 - length * t, 0)))
    return nodes, out


def dress(c=0.0, lift=hover, spread_=1.0):
    for name in [o.name for o in bpy.data.objects if o.name.startswith('pose_')]: bpy.data.objects.remove(bpy.data.objects[name], do_unlink=True)
    for obj, part in b.objects.values(): obj.hide_render = True
    raise_ = Vector((0, lift, 0))

    def put(name, source, picker, bend=False):
        geo = Geo()
        geo.mesh([(squeeze(p, c) if bend else p) + raise_ for p in source.v], source.f, list(source.c), list(source.a))
        return bare('pose_' + name, geo, picker)

    force = {'LumeWhite': 1.7, 'LumeCyan': 1.0, 'LumeBlue': 0.7, 'GeodePink': 0.9, 'LumeViolet': 0.8}
    put('vidro', sino.gel, lambda color: gel(color, 0.36, 0.7), True)
    put('traco', sino.glow, lambda color: shining(color, force.get(color, 1), True), True)
    put('forro', dentro.gel, lambda color: gel(color, 0.62, 0.42), True)
    put('canais', dentro.glow, lambda color: shining(color, force.get(color, 1) * 0.8, True), True)
    put('torre', torre, swatch)
    put('torre_metal', torre.gloss, swatch)
    put('torre_luz', torre.glow, lambda color: shining(color, 6))
    put('sineta', sineta, swatch)
    put('sineta_metal', sineta.gloss, swatch)
    put('sineta_luz', sineta.glow, lambda color: shining(color, 4))
    put('lume', b.parts['Lume'].glow, lambda color: shining(color, 5))
    whole = Geo()
    for k in range(lobes * 2):
        nodes, out = idle_nodes(k, c)
        whole.put(drape(fio, nodes, out))
    put('fios', whole, lambda color: shining(color, force.get(color, 1)))
    folds = Geo()
    for k in range(5):
        nodes, out = veil_nodes(k, 5, 2.7 * spread_, 7.6)
        folds.put(drape(veu, nodes, out, 5.0, 2.4, k * 1.9))
        nodes, out = veil_nodes(k + 0.5, 5, 3.5 * spread_, 5.0)
        folds.put(drape(renda, nodes, out, 4.0, 3.0, k * 1.3 + 1))
    put('veus', folds, lambda color: gel(color, 0.55, 0.75, 0.95, True))


lamps = (((0, hover - 1.9, 0), (1.0, 0.72, 0.38), 700, 0.5), ((0, hover + 1.4, 0), (1.0, 0.66, 0.34), 900, 0.4), ((0, hover + 3.0, 3.2), (1.0, 0.66, 0.34), 500, 0.4), ((0, hover - 0.5, 0), (0.45, 0.62, 1.0), 2500, 3.0))
front = [('frente', (3, 6.5, 30), (0, 8.4, 0), 40), ('perto', (9, 9.5, 17), (0, 9.6, 0), 42), ('jogador', (4.5, 1.7, 14), (0, 7.4, 0), 66), ('baixo', (1.2, 1.7, 4.8), (0, 8.2, 0), 84), ('cima', (12, 21, 16), (0, 9.5, 0), 40), ('longe', (14, 1.7, 40), (0, 7.5, 0), 40)]
wanted = argument('').split(',')
if 'nada' not in wanted:
    dress()
    chosen = [v for v in front if v[0] in wanted] or front
    studio('medusa', chosen, lamps=lamps)
