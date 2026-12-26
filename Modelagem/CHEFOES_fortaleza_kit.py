from CHEFOES_escultor import *

stone, dark, light, mossy, mossDark = 'CastleStone', 'CastleStoneDark', 'CastleStoneLight', 'CavernMoss', 'CavernMossDark'
iron, ironLight, wood, woodDark, plank = 'DrillIron', 'HollowSteelDark', 'PlankDark', 'WoodDark', 'WoodLight'


def frame(c, n, up=(0, 1, 0), roll=0.0): return Matrix.Translation(vec(c)) @ aim(n, up) @ Matrix.Rotation(math.radians(roll), 4, 'Z')


def plate(geo, c, n, w, h, d=0.1, color=stone, up=(0, 1, 0), roll=0.0, slope=0.84, sink=0.05, front=None):
    a, e = w / 2, h / 2
    i, k = max(a - d * 0.9, a * slope * 0.8), max(e - d * 0.9, e * slope * 0.8)
    points = [(-a, -e, -sink), (a, -e, -sink), (a, e, -sink), (-a, e, -sink), (-i, -k, d), (i, -k, d), (i, k, d), (-i, k, d)]
    faces = [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    return geo.mesh(points, faces, [front or color] + [color] * 4, 0, frame(c, n, up, roll))


def slate(geo, a, b, c, d, color, thick=0.0): return geo.mesh([a, b, c, d], [(0, 1, 2, 3)], color, 0)


def extrude(geo, outline, depth, matrix, color, edge=None, back=True, crease=0):
    count = len(outline)
    points = [(x, y, 0.0) for x, y in outline] + [(x, y, depth) for x, y in outline]
    faces = [tuple(range(count, 2 * count))]
    colors = [color]
    if back:
        faces.append(tuple(reversed(range(count))))
        colors.append(color)
    for i in range(count):
        j = (i + 1) % count
        faces.append((i, j, count + j, count + i))
        pick = edge or color
        colors.append(pick(i) if callable(pick) else pick)
    return geo.mesh(points, faces, colors, crease, matrix)


def arch(width, base, spring, count=8, point=0.0):
    half = width / 2
    points = [(half, base), (half, spring)]
    if point <= 0:
        for i in range(1, count): points.append((math.cos(math.pi * i / count) * half, spring + math.sin(math.pi * i / count) * half))
    else:
        r = half * (1 + point)
        top = math.sqrt(r * r - (r - half) ** 2)
        for i in range(1, count // 2 + 1):
            y = top * i / (count // 2)
            points.append((max(0.0, math.sqrt(max(0.0, r * r - y * y)) - (r - half)), spring + y))
        for i in range(count // 2 - 1, 0, -1):
            y = top * i / (count // 2)
            points.append((-max(0.0, math.sqrt(max(0.0, r * r - y * y)) - (r - half)), spring + y))
    points += [(-half, spring), (-half, base)]
    return points


def archTop(width, spring, point=0.0):
    half = width / 2
    if point <= 0: return spring + half
    r = half * (1 + point)
    return spring + math.sqrt(r * r - (r - half) ** 2)


def ringStones(geo, matrix, width, spring, size, deep, colors, count=9, point=0.0, key=1.35, base=None, rough=0.0, seed=1):
    pick = random.Random(seed)
    path = arch(width, spring, spring, 16, point)[1:-1]
    spots = curve([(x, y, 0) for x, y in path], count)
    middle = Vector((0, spring + width * 0.12, 0))
    bevel = 0.05 if size > 0.4 else 0.0

    def block(c, w, h, turnBy, color, d):
        if rough: turnBy += pick.uniform(-rough, rough)
        geo.box((0, 0, 0), (w, h, d * pick.uniform(0.94, 1.08)), color, bevel=bevel, matrix=matrix @ Matrix.Translation(c) @ Matrix.Rotation(turnBy, 4, 'Z'))

    for i, p in enumerate(spots):
        out = (p - middle)
        out.z = 0
        out.normalize()
        k = key if i == count // 2 else 1.0
        near = [spots[j] for j in (i - 1, i + 1) if 0 <= j < count]
        far = sum((q - p).length for q in near) / len(near) * 0.97
        block(p + out * size * 0.5 * k, far, size * k, math.atan2(out.y, out.x) - math.pi / 2, colors[i % len(colors)] if k == 1 else colors[-1], deep * (1.14 if k > 1 else 1))
    if base is not None:
        rows = max(2, int((spring - base) / 0.55))
        for s in (-1, 1):
            for r in range(rows):
                tall = (spring - base) / rows
                block(Vector((s * (width / 2 + size * (0.575 if r % 2 else 0.425)), base + (r + 0.5) * tall, 0)), size * (1.15 if r % 2 else 0.85), tall * 0.95, 0.0, colors[(r + (s > 0)) % len(colors)], deep)


def drip(geo, p, n, w, h, color=mossDark, seed=1):
    pick = random.Random(seed)
    m = frame(p, n)
    xs = [-w / 2, -w / 6, w / 6, w / 2]
    lows = [-h * pick.uniform(0.35, 1.0) for _ in xs]
    points = [(x, 0.05, 0.05) for x in xs] + [(x * 0.92, y, 0.03) for x, y in zip(xs, lows)] + [(x, 0.05, -0.05) for x in xs]
    faces = [(4 + i, 5 + i, 1 + i, i) for i in range(3)] + [(i, i + 1, 9 + i, 8 + i) for i in range(3)]
    return geo.mesh(points, faces, color, 0, m)


def masonry(geo, a, b, y0, y1, outward, seed, density=0.4, size=(0.75, 0.42), depth=0.07, holes=(), colors=(light, dark, 'StoneBlock', dark, 'Concrete')):
    pick = random.Random(seed)
    a, b = Vector((a[0], 0, a[1])), Vector((b[0], 0, b[1]))
    along = b - a
    length = along.length
    along.normalize()
    n = vec(outward).normalized()
    rows = max(1, int((y1 - y0) / size[1]))
    tall = (y1 - y0) / rows
    for r in range(rows):
        columns = max(1, int(length / size[0]))
        wide = length / columns
        for c in range(columns + (r % 2)):
            if pick.random() > density: continue
            t = (c + (0.5 if r % 2 == 0 else 0.0)) * wide
            w = wide * pick.uniform(0.8, 0.96)
            t = min(max(t, w / 2), length - w / 2)
            y = y0 + (r + 0.5) * tall
            if any(abs(t - h[0]) < h[2] / 2 + w / 2 and h[1] - tall * 0.5 < y < h[3] + tall * 0.5 for h in holes): continue
            plate(geo, a + along * t + Vector((0, y, 0)), n, w, tall * 0.9, depth * pick.uniform(0.6, 1.5), pick.choice(colors))


def roundMasonry(geo, center, radius, y0, y1, sides, seed, density=0.35, depth=0.07, rows=None, colors=(light, dark, 'StoneBlock', dark, 'Concrete'), skip=None):
    pick = random.Random(seed)
    rows = rows or max(1, int((y1 - y0) / 0.45))
    tall = (y1 - y0) / rows
    wide = 2 * math.pi * (radius((y0 + y1) / 2) if callable(radius) else radius) / sides
    for r in range(rows):
        for s in range(sides):
            if pick.random() > density: continue
            a = (s + 0.5) * 2 * math.pi / sides
            n = Vector((math.cos(a), 0, math.sin(a)))
            y = y0 + (r + 0.5) * tall
            if skip and skip(math.degrees(a), y): continue
            rr = radius(y) if callable(radius) else radius
            w = wide * pick.uniform(0.55, 0.9)
            shift = Vector((-n.z, 0, n.x)) * pick.uniform(-0.5, 0.5) * (wide * 0.95 - w)
            plate(geo, vec(center) + n * rr * math.cos(math.pi / sides) + shift + Vector((0, y, 0)), n, w, tall * pick.uniform(0.7, 0.9), depth * pick.uniform(0.6, 1.4), pick.choice(colors))


def merlon(geo, c, w, h, d, yaw=0.0, color=stone, cap=light, moss=None, lean=0.0):
    m = place(c, (0, yaw, lean))
    rows = ((w, d, 0.0), (w, d, h * 0.8), (w * 1.14, d * 1.22, h * 0.82), (w * 1.14, d * 1.22, h * 0.95), (w * 0.9, d * 0.8, h * 1.04))
    rings = [[Vector((sx * a / 2, y, sz * b / 2)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for a, b, y in rows]
    geo.loft(rings, lambda i, s: color if i == 0 else moss or cap, 0, True, (False, True), m)


def battlement(geo, a, b, y, w=0.62, h=0.95, d=0.42, gap=0.55, seed=1, broken=0.12, color=stone):
    pick = random.Random(seed)
    a, b = Vector((a[0], y, a[1])), Vector((b[0], y, b[1]))
    length = (b - a).length
    count = max(1, round((length + gap) / (w + gap)))
    yaw = -math.degrees(math.atan2((b - a).z, (b - a).x))
    for i in range(count):
        t = (i + 0.5) / count
        if pick.random() < broken:
            geo.box(a.lerp(b, t) + Vector((0, h * 0.12, 0)), (w * 0.9, h * 0.34, d), dark, (0, yaw, pick.uniform(-12, 12)), 0.0)
            continue
        merlon(geo, a.lerp(b, t), w, h * pick.uniform(0.92, 1.06), d, yaw, color, pick.choice((light, light, stone)), mossy if pick.random() < 0.16 else None, pick.uniform(-1.5, 1.5))


def crown(geo, center, r, y, count, w=0.66, h=0.92, d=0.42, seed=1, broken=0.1, skip=(), start=0.5):
    pick = random.Random(seed)
    center = vec(center)
    for i in range(count):
        if i in skip: continue
        a = (i + start) * 2 * math.pi / count
        p = center + Vector((math.cos(a) * r, y, math.sin(a) * r))
        yaw = 90 - math.degrees(a)
        if pick.random() < broken:
            geo.box(p + Vector((0, h * 0.12, 0)), (w * 0.9, h * 0.34, d), dark, (0, yaw, pick.uniform(-12, 12)), 0.0)
            continue
        merlon(geo, p, w, h * pick.uniform(0.92, 1.08), d, yaw, stone, pick.choice((light, light, stone)), mossy if pick.random() < 0.18 else None, pick.uniform(-2, 2))


def corbels(geo, center, r, y, count, size=(0.34, 0.5, 0.5), color=dark, start=0.5):
    center = vec(center)
    for i in range(count):
        a = (i + start) * 2 * math.pi / count
        n = Vector((math.cos(a), 0, math.sin(a)))
        plate(geo, center + n * r + Vector((0, y, 0)), n, size[0], size[1], size[2], color, slope=0.9, sink=0.1)


def crack(geo, points, width, color='LumeCyan', normal=(0, 0, 1), lift=0.03, taper=True):
    path = [vec(p) for p in points]
    n = vec(normal).normalized()
    last = len(path) - 1
    vertices, faces = [], []
    for i, p in enumerate(path):
        tangent = (path[min(last, i + 1)] - path[max(0, i - 1)]).normalized()
        side = n.cross(tangent).normalized()
        w = width * (math.sin(math.pi * (i + 0.35) / (last + 0.7)) if taper else 1.0) * 0.5
        vertices += [p - side * w + n * lift, p + side * w + n * lift]
    for i in range(last): faces.append((i * 2, i * 2 + 1, i * 2 + 3, i * 2 + 2))
    a, b_, c = vertices[0], vertices[1], vertices[3]
    if (b_ - a).cross(c - a).dot(n) < 0: faces = [f[::-1] for f in faces]
    return geo.mesh(vertices, faces, color, 0)


def wander(a, b, count, amount, seed, normal=(0, 0, 1)):
    pick = random.Random(seed)
    a, b_ = vec(a), vec(b)
    side = vec(normal).cross((b_ - a).normalized()).normalized()
    return [a.lerp(b_, i / (count - 1)) + side * (pick.uniform(-amount, amount) if 0 < i < count - 1 else 0) for i in range(count)]


def shard(geo, p, d, r, length, seed=0, colors=('LumeCyan', 'LumeBlue', 'LumeTeal'), tip='LumeWhite', sides=5): geo.crystal(p, d, r, length, list(colors), tip, sides, 0.3, seed * 1.7)


def cluster(geo, p, d, count, r, length, seed=1, open_=0.6, colors=('LumeCyan', 'LumeBlue', 'LumeTeal')):
    pick = random.Random(seed)
    p, d = vec(p), vec(d).normalized()
    m = aim(d)
    shard(geo, p, d, r, length, seed, colors)
    for i in range(count):
        a = i * 2 * math.pi / count + pick.uniform(-0.3, 0.3)
        out = m @ Vector((math.cos(a), math.sin(a), 0))
        shard(geo, p + out * r * 1.1, d + out * open_ * pick.uniform(0.6, 1.2), r * pick.uniform(0.4, 0.7), length * pick.uniform(0.4, 0.75), seed + i, colors)


def vine(geo, points, r, color=mossDark, leaf=mossy, leaves=6, seed=1):
    pick = random.Random(seed)
    geo.tube(points, [r, r * 0.8, r * 0.4], color, 4, max(4, len(points) * 2), 60)
    path = curve(points, 24)
    for i in range(leaves):
        p = path[pick.randrange(2, 24)]
        d = Vector((pick.uniform(-1, 1), pick.uniform(-0.7, 0.4), pick.uniform(-1, 1)))
        geo.leaf(p, d, (0, 1, 0.3), pick.uniform(0.28, 0.5), 0.24, leaf if pick.random() < 0.6 else 'CavernGrass')


def root(geo, p, d, length, r, seed=1, color='RootDark', sides=5, sag=0.5):
    pick = random.Random(seed)
    p, d = vec(p), vec(d).normalized()
    points = [p]
    for i in range(1, 5):
        d = (d + Vector((pick.uniform(-0.35, 0.35), -sag * 0.5, pick.uniform(-0.35, 0.35)))).normalized()
        points.append(points[-1] + d * length / 4)
    geo.tube(points, [r, r * 0.75, r * 0.5, r * 0.28, 0.0], color, sides, 6, 50)


def bolt(geo, length=5.2, r=0.17):
    geo.tube([(0, 0, -length * 0.5), (0, 0, length * 0.42)], [r, r], lambda t, s: wood if s % 2 else woodDark, 6, 0, 30)
    geo.lathe([(r * 1.35, 0), (r * 1.35, 0.3)], iron, 6, 0, Matrix.Translation((0, 0, length * 0.3)) @ Matrix.Rotation(math.radians(90), 4, 'X'))
    geo.lathe([(r * 1.35, 0), (r * 1.35, 0.22)], iron, 6, 0, Matrix.Translation((0, 0, -length * 0.1)) @ Matrix.Rotation(math.radians(90), 4, 'X'))
    head = Matrix.Translation((0, 0, length * 0.42)) @ Matrix.Rotation(math.radians(90), 4, 'X')
    geo.lathe([(r * 1.5, -0.05), (r * 2.5, 0.22), (r * 1.1, 0.75), (0.0, 1.25)], lambda i, s: ironLight if s % 2 else 'HollowSteel', 4, 0, head)
    for k in range(3):
        a = k * 2 * math.pi / 3 + math.pi / 2
        out = Vector((math.cos(a), math.sin(a), 0))
        geo.slab([out * r * 0.8 + Vector((0, 0, -length * 0.5)), out * (r + 0.42) + Vector((0, 0, -length * 0.55)), out * (r + 0.42) + Vector((0, 0, -length * 0.4)), out * r * 0.8 + Vector((0, 0, -length * 0.28))], out.cross(Vector((0, 0, 1))), 0.05, 'CastleBanner', 0.01)
