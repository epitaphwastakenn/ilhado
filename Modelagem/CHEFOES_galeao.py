from CHEFOES_escultor import *

b = Boss('galeao_maldito')
b.hot = {'GhostGlow': 'AlienGlowMid', 'FungusGlow': 'GhostGlow', 'CavernMoss': 'AlienGlowDeep', 'CavernMossDark': 'CavernMossDark'}
rng = random.Random(1717)
wood, woodDark, sail, spirit = 'GhostWood', 'GhostWoodDark', 'GhostSail', 'GhostGlow'
gold, goldDark, iron, old = 'AgedGold', 'AgedGoldDark', 'DrillIron', 'OldBone'
moss, mossDark, earth, rust = 'CavernMoss', 'CavernMossDark', 'Dirt', 'Rust'
deepGlow = 'CavernMoss'
plankTones = (wood, wood, woodDark, 'CavernRock', wood, 'GhostWoodDark')

stations = 19
split = 10
rowsHull = 11
keelDeep = -3.4


def smooth(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def sheer(s): return 4.35 + 1.15 * smooth((0.3 - s) / 0.3) + 1.25 * smooth((s - 0.62) / 0.38)


def hull(s, t, side):
    deep = keelDeep + 0.9 * smooth((0.22 - s) / 0.22) + 1.5 * smooth((s - 0.72) / 0.28) ** 1.6
    y = deep + (sheer(s) - deep) * t
    back = -10.4 - 0.1 * max(0.0, y)
    stem = 9.0 + 0.55 * max(0.0, y + 2.4) ** 0.78
    z = back + (stem - back) * s
    plan = 0.74 + 0.26 * smooth(s / 0.32) if s < 0.55 else max(0.0, 1 - ((s - 0.55) / 0.45) ** 2.5) ** 0.85
    belly = (1 - max(0.0, 1 - t / 0.52) ** 2.3) ** 0.62 if t < 0.52 else 1 - 0.17 * ((t - 0.52) / 0.48) ** 1.6
    fine = smooth((0.2 - s) / 0.2) * 0.35 + smooth((s - 0.66) / 0.34) * 0.5
    belly = belly * (1 - fine * max(0.0, 1 - t / 0.72))
    return Vector((side * max(0.08, 3.75 * plan * belly), y, z))


popa = b.part('Popa', None, (0, 0, 0))
proa = b.part('Proa', None, (0, 0, 0))
halves = lambda k: popa if k < split else proa

breach = {(1, k, i) for k, i in ((11, 6), (12, 6), (12, 7), (13, 7), (11, 5), (12, 5), (13, 6))} | {(-1, k, i) for k, i in ((3, 6), (4, 6), (4, 7), (5, 6), (4, 5))} | {(-1, 14, 7), (-1, 14, 6)}
keelGap = {(side, k, i) for side in (-1, 1) for k in range(7, 13) for i in (0, 1)} | {(1, 8, 2), (1, 9, 2), (1, 10, 2), (-1, 9, 2), (-1, 10, 2), (-1, 11, 2)}
missing = breach | keelGap


def strakes(place_, columns, rows, side, lap=0.1, pick=None, skip=(), crease=20, target=halves, thick=0.0):
    tint = random.Random(37 + side * 5 + rows)
    joints = [tint.randint(0, 2) for _ in range(rows)]
    colors = {}
    for i in range(rows):
        for k in range(columns - 1):
            if (side, k, i) in skip: continue
            group = (k + joints[i]) // 3
            if (i, group) not in colors: colors[(i, group)] = tint.choice(plankTones)
            color = pick(k, i) if pick else None
            color = color or colors[(i, group)]
            low, lowNext = place_(k, i, side), place_(k + 1, i, side)
            top, topNext = place_(k, i + 1, side), place_(k + 1, i + 1, side)
            out = Vector((side, 0, 0))
            slack = 0.05 * math.sin(k * 5.1 + i * 2.7)
            a, c = low + out * (lap + slack * 0.5), lowNext + out * (lap + slack * 0.5)
            faces = [(0, 1, 2, 3), (4, 5, 1, 0)]
            points = [a, c, topNext, top, low, lowNext]
            if side > 0: faces = [f[::-1] for f in faces]
            target(k).mesh(points, faces, [color, woodDark], crease)


def hullPoint(k, i, side): return hull(k / (stations - 1), i / rowsHull, side)


def hullPick(k, i):
    if i == 8: return woodDark
    if i == 9: return 'CavernMossDark'
    if i < 3: return (mossDark, woodDark, woodDark)[(k + i) % 3]
    return None


for side in (-1, 1):
    strakes(hullPoint, stations, rowsHull, side, 0.11, hullPick, missing)

for k in range(stations - 1):
    owner = halves(k)
    for i in range(rowsHull):
        for side in (-1, 1):
            if i < 9:
                inner = [hullPoint(kk, ii, side) for kk, ii in ((k, i), (k + 1, i), (k + 1, i + 1), (k, i + 1))]
                inner = [Vector((p.x - side * min(0.5, abs(p.x) * 0.45), p.y + 0.22 * (1 - i / 9), p.z)) for p in inner]
                near = any((side, k + dk, i + di) in missing for dk in (-1, 0, 1) for di in (-1, 0, 1))
                if i < 2 and 7 < k < 12: continue
                far = min([(inner[0] - Vector((0, -1.6, 0.2))).length * 0.55] + [(hullPoint(kk, ii, ss).lerp(hullPoint(kk + 1, ii + 1, ss), 0.5) - inner[0]).length for ss, kk, ii in ((1, 12, 6), (-1, 4, 6), (-1, 14, 7))])
                if near: owner.glow.mesh(inner, [(0, 1, 2, 3) if side < 0 else (3, 2, 1, 0)], spirit if far < 1.15 else deepGlow if far < 2.4 else 'CavernMossDark', 20)
    if any((side, kk, i) in missing for side in (-1, 1) for kk in (k - 1, k) for i in range(rowsHull)):
        for side in (-1, 1):
            rib = [hullPoint(k, i, side) for i in (0, 1, 3, 5, 7, 9)]
            rib = [Vector((p.x - side * 0.16, p.y, p.z)) for p in rib]
            owner.tube(rib, [0.17] * len(rib), old if (k + side) % 3 == 0 else woodDark, 4, 0, 30)

keelLine = [Vector((0, hull(k / (stations - 1), 0, 1).y - 0.12, hull(k / (stations - 1), 0, 1).z)) for k in range(stations)]
popa.tube(keelLine[:split + 1], [0.26] * (split + 1), woodDark, 5, 0, 30, 1.4)
proa.tube(keelLine[split:], [0.26] * (stations - split), woodDark, 5, 0, 30, 1.4)
stemLine = [Vector((0, hull(1, t, 1).y, hull(1, t, 1).z + 0.12)) for t in np.linspace(0, 1, 8)]
stemLine += [Vector((0, 6.0, stemLine[-1].z + 0.7)), Vector((0, 6.55, stemLine[-1].z + 1.7))]
proa.tube(stemLine, [0.3, 0.3, 0.32, 0.34, 0.36, 0.38, 0.4, 0.42, 0.36, 0.2], woodDark, 6, 0, 30, 1.5)

for side in (-1, 1):
    for i, r, color in ((8, 0.17, woodDark), (9, 0.09, gold), (6, 0.12, woodDark)):
        rail = [hullPoint(k, i, side) + Vector((side * 0.12, 0, 0)) for k in range(stations)]
        gaps = [k for k in range(stations - 1) if (side, k, i) in missing or (side, k, i - 1) in missing]
        runs, current = [], []
        for k in range(stations):
            current.append((k, rail[k]))
            if k in gaps:
                runs.append(current)
                current = []
        runs.append(current)
        for run in runs:
            for owner, points in ((popa, [p for k, p in run if k <= split]), (proa, [p for k, p in run if k >= split])):
                if len(points) > 1: owner.tube(points, [r] * len(points), color, 5, 0, 30)


def splinters(owner, p, way, out, count, seed):
    pick = random.Random(seed)
    for _ in range(count):
        d = vec(way) + Vector((pick.uniform(-0.3, 0.3), pick.uniform(-0.35, 0.35), pick.uniform(-0.4, 0.4))) + vec(out) * pick.uniform(0.1, 0.5)
        at = vec(p) + Vector((0, pick.uniform(-0.5, 0.5), pick.uniform(-0.3, 0.3)))
        owner.tuft(at, d, out, pick.uniform(0.6, 1.3), pick.uniform(0.2, 0.36), pick.choice((wood, woodDark, 'CavernRock')), None, pick.uniform(-0.15, 0.2), 0.3, 15)


for side, k, i in sorted(breach):
    p = hullPoint(k, i, side)
    q = hullPoint(k + 1, i + 1, side)
    if (side, k - 1, i) not in missing: splinters(halves(k), p.lerp(hullPoint(k, i + 1, side), 0.5), (0, 0, 1), (side, 0, 0), 3, k * 31 + i)
    if (side, k + 1, i) not in missing: splinters(halves(k), q.lerp(hullPoint(k + 1, i, side), 0.5), (0, 0, -1), (side, 0, 0), 3, k * 17 + i)

for owner, z0, z1 in ((popa, -4.0, 0.62), (proa, 0.62, 4.4)):
    owner.mesh([(-3.0, -0.7, z0), (3.0, -0.7, z0), (3.0, -0.7, z1), (-3.0, -0.7, z1)], [(0, 1, 2, 3)], 'Black', 10)
coracao = b.part('Coracao', 'Popa', (0, -2.35, 0.2), local=True)
heart = Sdf(0.09)
heart.ball((0.32, 0.18, 0.05), (0.62, 0.66, 0.6))
heart.ball((-0.36, 0.28, -0.08), (0.56, 0.6, 0.56), k=0.25)
heart.cap((0, 0.0, 0), (0.12, -0.85, 0.1), 0.52, 0.14, k=0.3)
heart.cap((0.2, 0.6, 0.1), (0.5, 1.15, 0.3), 0.24, 0.16, k=0.15)
heart.cap((-0.25, 0.7, -0.1), (-0.6, 1.2, -0.35), 0.22, 0.14, k=0.15)
coracao.glow.sculpt(heart, 420, spirit, [(lambda p: 0.12 - np.abs(noise3(p, 2.4, 2.0)), 'FungusGlow')], 40, False)
for a in range(5):
    turn_ = a * 2 * math.pi / 5 + 0.3
    coracao.tube([(math.cos(turn_) * 0.6, 0.2, math.sin(turn_) * 0.6), (math.cos(turn_) * 1.3, 0.7, math.sin(turn_) * 1.5), (math.cos(turn_) * 2.1, 0.9, math.sin(turn_) * 2.5)], [0.13, 0.09, 0.05], mossDark, 5, 6, 40)


def deckLine(s): return sheer(s) - 1.05


deckRows = 9
for k in range(1, stations - 2):
    s, n = k / (stations - 1), (k + 1) / (stations - 1)
    for c in range(deckRows):
        u, w = c / deckRows * 2 - 1, (c + 1) / deckRows * 2 - 1
        points = []
        for ss, uu in ((s, u), (s, w), (n, w), (n, u)):
            edge = hull(ss, 0.86, 1)
            points.append(Vector((uu * (edge.x - 0.1), deckLine(ss), edge.z)))
        halves(k).mesh(points, [(3, 2, 1, 0)], (wood, 'CavernRock', wood, woodDark)[(c * 3 + k // 3) % 4], 10)

for side in (-1, 1):
    for k in range(stations - 1):
        s, n = k / (stations - 1), (k + 1) / (stations - 1)
        if (side, k, 9) in missing: continue
        top, topNext = hull(s, 1, side), hull(n, 1, side)
        low, lowNext = Vector((top.x, deckLine(s) - 0.05, top.z)), Vector((topNext.x, deckLine(n) - 0.05, topNext.z))
        shift = Vector((-side * 0.24, 0, 0))
        halves(k).mesh([low + shift, lowNext + shift, topNext + shift, top + shift], [(0, 1, 2, 3) if side > 0 else (3, 2, 1, 0)], woodDark if k % 2 else wood, 10)
        halves(k).box(top.lerp(topNext, 0.5) + shift * 0.5 + Vector((0, 0.06, 0)), (0.46, 0.17, (topNext - top).length + 0.06), goldDark if k % 5 == 2 else woodDark, (0, math.degrees(math.atan2(topNext.x - top.x, topNext.z - top.z)), 0), 0)

for z, half in ((-1.9, 'Popa'), (3.6, 'Proa')):
    owner = b.parts[half]
    y = deckLine((z + 10.6) / 22.5) + 0.12
    owner.box((0, y, z), (2.5, 0.26, 2.0), woodDark, bevel=0.05)
    owner.glow.box((0, y + 0.08, z), (2.1, 0.12, 1.6), spirit, bevel=0)
    for i in range(6): owner.box((-1.0 + i * 0.4, y + 0.14, z), (0.1, 0.1, 1.7), woodDark, bevel=0)
    for i in range(5): owner.box((0, y + 0.15, z - 0.7 + i * 0.35), (2.2, 0.1, 0.1), woodDark, bevel=0)


def castle(owner, z0, z1, y0, y1, w0, w1, rake, columns, rows, pick=None, seed=1):
    def spot(k, i, side):
        s, t = k / (columns - 1), i / rows
        z = z0 + (z1 - z0) * s
        y = y0(z) + (y1 - y0(z)) * t
        narrow = w0(s) + (w1(s) - w0(s)) * t ** 1.3
        return Vector((side * narrow, y, z - rake * max(0, y - 4.6) * (1 - s)))
    for side in (-1, 1): strakes(spot, columns, rows, side, 0.1, pick, (), 20, lambda k: owner)
    return spot


quarterY, poopY, foreY = 6.95, 9.2, 7.35
gunwale = lambda z: sheer(min(1, max(0, (z + 10.9) / 23.0))) - 0.05
quarter = castle(popa, -11.0, -4.7, gunwale, quarterY + 0.95, lambda s: 2.62 + 0.62 * s, lambda s: 2.3 + 0.75 * s, 0.14, 6, 4)
poop = castle(popa, -11.35, -8.0, lambda z: quarterY + 0.9, poopY + 0.95, lambda s: 2.32 + 0.35 * s, lambda s: 2.1 + 0.36 * s, 0.14, 4, 4)
fore = castle(proa, 5.9, 10.9, gunwale, foreY + 0.75, lambda s: 3.42 - 1.55 * s ** 1.7, lambda s: 3.2 - 1.5 * s ** 1.6, -0.02, 5, 3)


def platform(owner, z0, z1, y, w0, w1, strips=7):
    for c in range(strips):
        u, w = c / strips * 2 - 1, (c + 1) / strips * 2 - 1
        points = [Vector((u * w0, y, z0)), Vector((w * w0, y, z0)), Vector((w * w1, y, z1)), Vector((u * w1, y, z1))]
        owner.mesh(points + [p - Vector((0, 0.24, 0)) for p in points], [(3, 2, 1, 0), (4, 5, 6, 7), (2, 6, 5, 1), (0, 4, 7, 3)], (wood, 'CavernRock', woodDark)[c % 3], 10)


platform(popa, -11.0, -4.75, quarterY, 2.4, 3.05)
platform(popa, -11.6, -8.05, poopY, 2.15, 2.42)
platform(proa, 5.95, 10.8, foreY, 3.2, 1.75)


def bulkhead(owner, z, y0, y1, w0, w1, face, door=True, panes=2):
    n = 8
    for c in range(n):
        u, w = c / n * 2 - 1, (c + 1) / n * 2 - 1
        points = [Vector((u * w0, y0, z)), Vector((w * w0, y0, z)), Vector((w * w1, y1, z)), Vector((u * w1, y1, z))]
        owner.mesh(points, [(0, 1, 2, 3) if face > 0 else (3, 2, 1, 0)], (wood, woodDark, 'CavernRock')[(c * 2) % 3], 10)
    owner.box((0, y1, z + face * 0.08), (w1 * 2 + 0.2, 0.24, 0.3), goldDark, bevel=0.05)
    if door:
        owner.box((0, y0 + 1.0, z + face * 0.06), (1.25, 2.1, 0.16), woodDark, bevel=0.05)
        owner.glow.box((0, y0 + 1.42, z + face * 0.14), (0.5, 0.5, 0.06), spirit, (0, 0, 45), 0)
        for x in (-0.36, 0.36): owner.box((x, y0 + 0.95, z + face * 0.16), (0.09, 1.9, 0.07), iron, bevel=0)
    for k in range(panes):
        for side in (-1, 1):
            x = side * (1.35 + k * 0.78)
            if x * side > w1 - 0.4: continue
            window(owner, (x, y0 + (y1 - y0) * 0.52, z + face * 0.04), (0, 0, face), 0.56, 0.86)


def window(owner, p, n, w, h, frame=gold, bars=1):
    m = panel(p, n)
    owner.glow.box((0, 0, 0.03), (w, h, 0.04), spirit, bevel=0, matrix=m)
    for x in (-1, 1): owner.box((x * w / 2, 0, 0.06), (0.1, h + 0.16, 0.16), frame, bevel=0, matrix=m)
    for y in (-1, 1): owner.box((0, y * h / 2, 0.06), (w + 0.2, 0.1, 0.2), frame, bevel=0, matrix=m)
    for i in range(bars): owner.box((0, (i + 1) / (bars + 1) * h - h / 2, 0.07), (w, 0.05, 0.05), woodDark, bevel=0, matrix=m)
    owner.box((0, 0, 0.07), (0.05, h, 0.05), woodDark, bevel=0, matrix=m)


def panel(p, n, up=(0, 1, 0)): return Matrix.Translation(vec(p)) @ aim(n, up)


bulkhead(popa, -4.72, deckLine(0.27) - 0.02, quarterY, 3.2, 3.05, 1, True, 2)
bulkhead(popa, -8.03, quarterY, poopY, 2.62, 2.44, 1, True, 1)
bulkhead(proa, 5.92, deckLine(0.74) - 0.05, foreY, 3.3, 3.2, -1, True, 2)

for owner, spot, columns, rows, color in ((popa, quarter, 6, 4, gold), (popa, poop, 4, 4, gold), (proa, fore, 5, 3, gold)):
    for side in (-1, 1):
        for i, r, tone_ in ((rows, 0.13, color), (rows - 1, 0.08, goldDark)): owner.tube([spot(k, i, side) + Vector((side * 0.08, 0, 0)) for k in range(columns)], [r] * columns, tone_, 5, 0, 30)
for side in (-1, 1):
    for z in (-4.2, -2.4, -0.6, 1.2, 3.0, 4.8):
        s = (z + 10.6) / 22.3
        gem = hull(s, 9.5 / rowsHull, side)
        (popa if z < 0.6 else proa).slab([(gem.x + side * 0.1, gem.y + 0.24, z), (gem.x + side * 0.12, gem.y, z + 0.34), (gem.x + side * 0.1, gem.y - 0.24, z), (gem.x + side * 0.12, gem.y, z - 0.34)], (side, 0, 0), 0.1, gold, 0.02)
    bay = Matrix.Translation((side * 2.72, 6.45, -9.75)) @ turn((0, 90 * side, 0))
    popa.lathe([(0.02, -1.75), (0.16, -1.6), (0.12, -1.45), (0.5, -1.1), (0.98, -0.8), (1.02, -0.66)], lambda i, s: gold if i in (0, 1, 4) else woodDark, 8, 25, bay)
    popa.lathe([(0.94, -0.66), (0.9, 0.78)], woodDark, 8, 25, bay)
    popa.lathe([(1.06, 0.78), (1.04, 0.92), (0.72, 1.3), (0.3, 1.62), (0.1, 1.72), (0.14, 1.9), (0.02, 2.2)], lambda i, s: gold if i in (0, 4, 5) else 'CavernMossDark', 8, 25, bay)
    for k in (-1, 0, 1): window(popa, bay @ Vector((math.sin(k * math.pi / 4) * 0.9, 0.06, math.cos(k * math.pi / 4) * 0.9)), bay.to_3x3() @ Vector((math.sin(k * math.pi / 4), 0, math.cos(k * math.pi / 4))), 0.42, 1.0)
    for k, z in enumerate((-7.6, -6.2)): window(popa, (side * (3.0 + 0.12 * k), 6.35, z), (side, 0.05, 0), 0.62, 0.8)
    window(proa, (side * 3.33, 6.55, 6.9), (side, 0.05, 0.05), 0.6, 0.62)
    window(proa, (side * 3.1, 6.6, 8.2), (side, 0.05, 0.2), 0.6, 0.62)

backZ = lambda y: -10.5 - 0.115 * max(0.0, y) - 0.02
profile = [(-1.6, 0.5), (-0.4, 1.35), (0.8, 2.05), (2.2, 2.55), (3.7, 2.72), (5.3, 2.7), (7.0, 2.46), (8.4, 2.3), (9.6, 2.2), (10.5, 1.8), (11.1, 1.05), (11.35, 0.35)]
for row, ((y0, w0), (y1, w1)) in enumerate(zip(profile, profile[1:])):
    points = [Vector((-w0, y0, backZ(y0))), Vector((w0, y0, backZ(y0))), Vector((w1, y1, backZ(y1))), Vector((-w1, y1, backZ(y1)))]
    popa.mesh(points + [p + Vector((0, 0, 0.35)) for p in points], [(3, 2, 1, 0), (4, 5, 6, 7), (1, 2, 6, 5), (0, 4, 7, 3)], (woodDark, wood)[row % 2], 10)
for side in (-1, 1):
    edge = [Vector((side * w, y, backZ(y) - 0.1)) for y, w in profile]
    popa.tube(edge, [0.2, 0.2, 0.2, 0.22, 0.24, 0.24, 0.22, 0.22, 0.24, 0.24, 0.22, 0.2], gold, 6, 18, 40)
    popa.ball((side * 2.5, 9.75, backZ(9.7) - 0.1), 0.34, gold, detail=1, crease=30)
    popa.tube([(side * 2.75, 4.6, backZ(4.6) - 0.12), (side * 3.05, 3.9, backZ(4) - 0.25), (side * 2.85, 3.2, backZ(3.2) - 0.2), (side * 2.5, 3.45, backZ(3.4) - 0.2)], [0.2, 0.24, 0.18, 0.05], gold, 6, 10, 40)
for y, count, h, wide in ((5.75, 5, 1.25, 0.72), (7.95, 4, 1.05, 0.72)):
    for k in range(count):
        x = (k - (count - 1) / 2) * (wide + 0.22)
        window(popa, (x, y, backZ(y) - 0.05), (0, -0.11, -1), wide, h, gold, 2)
for y, w in ((4.75, 5.7), (6.8, 5.2), (8.85, 4.8)):
    popa.box((0, y, backZ(y) - 0.24), (w, 0.2, 0.62), goldDark, bevel=0.06)
    popa.box((0, y - 0.2, backZ(y) - 0.12), (w - 0.4, 0.2, 0.36), woodDark, bevel=0.06)
for k in range(9): popa.lathe([(0.05, 0), (0.1, 0.16), (0.05, 0.34), (0.08, 0.5)], goldDark, 6, 40, Matrix.Translation(((k - 4) * 0.62, 4.84, backZ(4.8) - 0.48)))
popa.box((0, 5.4, backZ(5.3) - 0.5), (5.3, 0.1, 0.12), gold, bevel=0.03)
crest = skull(True, old)
popa.put(crest, panel((0, 9.35, backZ(9.9) - 0.12), (0, 0.05, -1)) @ place(s=(1.35, 1.35, 0.75)))
for side in (-1, 1): popa.glow.ball((side * 0.27, 9.95, backZ(9.95) - 0.42), (0.17, 0.16, 0.1), spirit, detail=1)
for side in (-1, 1):
    popa.tube([(side * 0.5, 9.4, backZ(9.4) - 0.2), (side * 1.15, 9.7, backZ(9.7) - 0.2), (side * 1.7, 9.55, backZ(9.5) - 0.2), (side * 1.95, 10.0, backZ(10) - 0.2)], [0.18, 0.16, 0.12, 0.04], gold, 6, 9, 40)

leme = b.part('Leme', 'Popa', (0, 0.4, -10.75))
leme.slab([(0, 2.4, -10.75), (0, 2.4, -11.4), (0, 0.2, -11.65), (0, -2.0, -12.0), (0, -3.0, -11.7), (0, -3.0, -10.6), (0, 0.0, -10.65)], (1, 0, 0), 0.34, woodDark, 0.06)
for y in (1.7, 0.1, -1.6): leme.box((0, y, -11.1), (0.46, 0.18, 0.95), iron, bevel=0.03)


def railing(owner, points, height=0.95, step=0.62, color=wood, broken=()):
    points = [vec(p) for p in points]
    total = 0
    for index, (a, c) in enumerate(zip(points, points[1:])):
        length = (c - a).length
        count = max(1, int(length / step))
        if index in broken: continue
        way = math.degrees(math.atan2((c - a).x, (c - a).z))
        owner.box(a.lerp(c, 0.5) + Vector((0, height, 0)), (0.2, 0.13, length + 0.1), woodDark, (-math.degrees(math.atan2(c.y - a.y, Vector((c.x - a.x, 0, c.z - a.z)).length)), way, 0), 0)
        for i in range(count + 1):
            total += 1
            owner.box(a.lerp(c, i / count) + Vector((0, height / 2, 0)), (0.12, height, 0.12), color, (0, way, 0), 0)


railing(popa, [(-2.95, quarterY, -4.85), (-1.2, quarterY, -4.85)])
railing(popa, [(1.2, quarterY, -4.85), (2.95, quarterY, -4.85)])
railing(popa, [(-2.3, poopY, -8.15), (2.3, poopY, -8.15)])
railing(proa, [(-3.05, foreY, 6.05), (3.05, foreY, 6.05)])
for owner, x, z, y0, y1, way in ((popa, 2.3, -4.2, deckLine(0.28), quarterY, 1), (popa, -2.3, -4.2, deckLine(0.28), quarterY, 1), (proa, 2.4, 5.5, deckLine(0.72), foreY, -1)):
    for i in range(7): owner.box((x, y0 + (y1 - y0) * (i + 0.5) / 7, z + way * (6 - i) * 0.2 - way * 0.5), (0.95, 0.1, 0.3), wood, bevel=0)

timao = b.part('Timao', 'Popa', (0, quarterY + 1.25, -6.35))
timao.ring((0, quarterY + 1.25, -6.35), (0, 0, 1), 0.72, 0.075, woodDark, 16, 5)
timao.ring((0, quarterY + 1.25, -6.35), (0, 0, 1), 0.3, 0.06, gold, 10, 5)
for k in range(8):
    a = k * math.pi / 4
    d = Vector((math.cos(a), math.sin(a), 0))
    c = Vector((0, quarterY + 1.25, -6.35))
    timao.rod(c, c + d * 1.02, 0.05, 0.065, wood if k else gold, 5)
popa.box((0, quarterY + 0.65, -6.6), (0.36, 1.35, 0.3), woodDark, bevel=0.06)
popa.rod((0, quarterY + 1.25, -6.7), (0, quarterY + 1.25, -6.3), 0.12, 0.12, gold, 8)


def cannon(geo, scale=1.0, ghost=False):
    piece = Geo()
    body, band = ('MetalDark', gold) if not ghost else ('MetalDark', gold)
    piece.lathe([(0.0, -0.96), (0.12, -0.86), (0.09, -0.74), (0.32, -0.66), (0.3, -0.2), (0.34, -0.14), (0.28, 0.0), (0.22, 1.02), (0.31, 1.2), (0.29, 1.34), (0.19, 1.36), (0.17, 1.1)], lambda i, s: 'Black' if i == 10 else band if i in (4, 5, 7, 8) else body, 7, 35, turn((90, 0, 0)))
    geo.put(piece, place(s=scale))


gunZ = [-7.0, -3.5, 0.0, 3.5, 7.0]
highZ = [-2.3, 1.2, 4.7]
for side, tag in ((-1, 'E'), (1, 'D')):
    low = b.part('Canhoes' + tag, 'Popa', (side * 2.9, 1.9, 0))
    lids = b.part('Tampas' + tag, 'Popa', (side * 3.78, 2.62, 0))
    for z in gunZ:
        s = (z + 10.5) / 21.6
        p = hull(s, 0.665, side)
        yaw = 90 * side
        frame = Matrix.Translation((p.x + side * 0.02, p.y - 0.05, z)) @ turn((0, yaw, 0))
        owner = popa if z < 1 else proa
        owner.box((0, 0, 0.06), (1.12, 1.06, 0.2), goldDark, bevel=0.05, matrix=frame)
        owner.box((0, 0, 0.12), (0.86, 0.8, 0.18), 'Black', bevel=0, matrix=frame)
        cannonGeo = Geo()
        cannon(cannonGeo, 1.12)
        low.put(cannonGeo, frame @ Matrix.Translation((0, -0.03, -0.35)))
        lids.box((0, 0.98 * 0.5 + 0.2, 0.36), (1.0, 0.94, 0.12), woodDark, (-68, 0, 0), 0.04, matrix=frame @ Matrix.Translation((0, 0.28, 0)))
        for x in (-0.3, 0.3): lids.box((x, 0.98 * 0.5 + 0.2, 0.43), (0.09, 0.9, 0.04), iron, (-68, 0, 0), 0, matrix=frame @ Matrix.Translation((0, 0.28, 0)))
    high = b.part('CanhoesAltos' + tag, 'Popa', (side * 2.6, 4.0, 0))
    for z in highZ:
        s = (z + 10.5) / 22.0
        p = hull(s, 0.93, side)
        frame = Matrix.Translation((p.x - side * 0.25, deckLine(s) + 0.62, z)) @ turn((0, 90 * side, 0))
        cannonGeo = Geo()
        cannon(cannonGeo, 0.98)
        cannonGeo.box((0, -0.36, -0.45), (0.62, 0.32, 1.1), woodDark, bevel=0.05)
        for x in (-0.38, 0.38):
            for zz in (-0.8, -0.1): cannonGeo.rod((x - 0.06, -0.48, zz), (x + 0.06, -0.48, zz), 0.17, 0.17, wood, 6)
        high.put(cannonGeo, frame)
        (popa if z < 1 else proa).box((0, -0.05, 0.25), (0.95, 0.9, 0.32), 'Black', bevel=0.03, matrix=frame)

masts = {}


def mast(name, half, foot, top, radius, lean, bands, snapped=False):
    foot, top = vec(foot), vec(top)
    part = b.part(name, half, foot)
    part.tube([foot - Vector((0, 0.6, 0)), foot.lerp(top, 0.33), foot.lerp(top, 0.66), top], [radius, radius * 0.9, radius * 0.72, radius * (0.5 if snapped else 0.3)], lambda t, s: (wood, woodDark)[(s // 2) % 2], 8, 0, 30)
    for t in bands: part.rod(foot.lerp(top, t) - Vector((0, 0.13, 0)), foot.lerp(top, t) + Vector((0, 0.13, 0)), radius * 1.16 * (1 - 0.45 * t), radius * 1.16 * (1 - 0.45 * t), iron, 8)
    if snapped:
        for i in range(6):
            a = i * math.pi / 3
            part.cone(top + Vector((math.cos(a) * radius * 0.3, -0.1, math.sin(a) * radius * 0.3)), (math.cos(a) * 0.25, 1, math.sin(a) * 0.25), radius * 0.22, rng.uniform(0.5, 1.1), wood, 4, 10)
    masts[name] = (foot, top)
    return part


def yard(part, center, half, r, tilt=0, yaw=0, broken=0):
    center = vec(center)
    m = Matrix.Translation(center) @ turn((0, yaw, tilt))
    left, right = -half, half
    if broken > 0: right = half * 0.46
    if broken < 0: left = -half * 0.46
    points = [m @ Vector((left + (right - left) * t, 0, 0)) for t in (0, 0.25, 0.5, 0.75, 1)]
    ends = [r * 0.55, r * 0.9, r, r * 0.9, r * 0.55]
    part.tube(points, ends, woodDark, 6, 0, 30)
    for x in (-0.4, 0.4): part.rod(m @ Vector((x * half * 0.5 - 0.1, 0, 0)), m @ Vector((x * half * 0.5 + 0.1, 0, 0)), r * 1.15, r * 1.15, goldDark, 6)
    return m


def canvas(name, parent, m, width, drop, belly, seed, spread_=1.12, columns=9, rows=7, wounds=4, torn=0.38, edge=None):
    pick = random.Random(seed)
    pivot = m @ Vector((0, 0, 0))
    part = b.part(name, parent, pivot)
    grid, lengths = [], []
    for c in range(columns + 1): lengths.append(1 - torn * pick.random() ** 1.4 * (0.55 + 0.45 * math.sin(c / columns * math.pi)))
    for r in range(rows + 1):
        v = r / rows
        line = []
        for c in range(columns + 1):
            u = c / columns * 2 - 1
            wide = width * (1 + (spread_ - 1) * v)
            sag = belly * (1 - u * u * 0.72) * math.sin(math.pi * min(1, v * 0.86 + 0.04)) ** 0.9
            wobble = 0.05 * math.sin(c * 2.1 + r * 1.3 + seed)
            line.append(m @ Vector((u * wide / 2, -0.12 - drop * v - 0.32 * (1 - u * u) * v * -0.6, sag + wobble)))
        grid.append(line)
    holes = set()
    for _ in range(wounds):
        c, r = pick.randrange(1, columns - 1), pick.randrange(1, rows - 1)
        holes.add((r, c))
        if pick.random() < 0.6: holes.add((r + pick.choice((0, 1)), min(columns - 1, c + pick.choice((0, 1)))))
    patches = {(pick.randrange(0, rows - 2), pick.randrange(0, columns)) for _ in range(3)}
    points = [p for line in grid for p in line]
    index = lambda r, c: r * (columns + 1) + c
    faces, colors = [], []
    for r in range(rows):
        for c in range(columns):
            keepA, keepB = lengths[c] * rows, lengths[c + 1] * rows
            stay = min(keepA, keepB)
            color = old if (r, c) in patches else sail
            if r == rows - 1 or r == rows - 2 and (c * 5 + seed) % 3 == 0: color = 'TundraMoss' if (c + seed) % 2 else wood
            quad = [index(r, c), index(r, c + 1), index(r + 1, c + 1), index(r + 1, c)]
            if (r, c) in holes:
                if (r + c) % 2:
                    faces.append(quad[:3])
                    colors.append(color)
                continue
            if r + 1 <= stay:
                faces.append(quad)
                colors.append(color)
            elif r < max(keepA, keepB) + 0.35:
                middle = (grid[r][c] + grid[r][c + 1]) / 2
                tip = grid[r + 1][c + (0 if keepA > keepB else 1)].lerp(grid[r + 1][c + (1 if keepA > keepB else 0)], pick.uniform(0.1, 0.55))
                points.append(tip + (tip - middle) * pick.uniform(-0.35, 0.3))
                faces.append([quad[0], quad[1], len(points) - 1])
                colors.append(color)
    part.mesh(points, faces, colors, 180)
    part.sheet = True
    return part


grande = mast('MastroGrande', 'Popa', (0, 3.2, -0.55), (0, 21.6, -1.25), 0.56, 0, (0.08, 0.2, 0.36, 0.52, 0.7, 0.88))
frente = mast('MastroProa', 'Proa', (0, 4.6, 6.75), (0, 18.2, 7.1), 0.48, 0, (0.1, 0.3, 0.5, 0.74))
mezena = mast('MastroMezena', 'Popa', (0, 6.4, -7.3), (0.1, 16.8, -7.9), 0.4, 0, (0.12, 0.4, 0.7), True)

m0 = yard(grande, (0, 10.7, -0.05), 6.9, 0.27, 2.5, 13)
canvas('VelaGrande', 'MastroGrande', m0, 12.4, 5.9, 2.5, 3, 1.08, 10, 7, 4, 0.36)
m1 = yard(grande, (0, 15.9, -0.4), 5.2, 0.21, -2, 16)
canvas('VelaGavea', 'MastroGrande', m1, 9.4, 4.8, 2.0, 5, 1.26, 8, 6, 3, 0.26)
m2 = yard(grande, (0, 19.6, -0.75), 3.3, 0.15, 5, 20)
canvas('VelaJoanete', 'MastroGrande', m2, 5.9, 3.3, 1.2, 9, 1.4, 6, 5, 2, 0.32)
m3 = yard(frente, (0, 11.4, 7.5), 5.5, 0.23, -3, 15)
canvas('VelaTraquete', 'MastroProa', m3, 9.8, 4.0, 1.9, 14, 1.05, 8, 6, 3, 0.36)
m4 = yard(frente, (0, 16.0, 7.5), 4.0, 0.18, 4, 18)
canvas('VelaVelacho', 'MastroProa', m4, 7.2, 4.4, 1.6, 21, 1.3, 7, 6, 2, 0.28)
lateen = Matrix.Translation((0, 13.5, -7.3)) @ turn((0, 90, 0)) @ turn((0, 0, -32))
mezena.tube([lateen @ Vector((x, 0, 0)) for x in (-4.4, -2, 0, 2, 4.4)], [0.1, 0.17, 0.19, 0.16, 0.08], woodDark, 6, 0, 30)
latina = b.part('VelaLatina', 'MastroMezena', lateen @ Vector((0, 0, 0)))
gridL, facesL, colorsL = [], [], []
pick = random.Random(44)
for r in range(7):
    for c in range(8):
        u, v = c / 7, r / 6
        head = lateen @ Vector((-4.1 + 8.2 * u, -0.1, 0))
        clew = Vector((0.0, 9.75 + 0.6 * math.sin(u * 3), -12.6 + 7.4 * u))
        low = head.lerp(clew, 0.94 - 0.1 * ((c * 7) % 3))
        p = head.lerp(low, v)
        p.x += 0.75 * math.sin(math.pi * v) * math.sin(math.pi * min(1, u * 1.1))
        gridL.append(p)
for r in range(6):
    for c in range(7):
        if (r, c) in ((2, 3), (3, 3), (4, 5), (5, 1), (5, 4), (1, 5)): continue
        quad = [r * 8 + c, r * 8 + c + 1, (r + 1) * 8 + c + 1, (r + 1) * 8 + c]
        facesL.append(quad if (r, c) not in ((5, 2), (5, 6), (2, 4)) else quad[:3])
        colorsL.append(sail if r < 5 else 'TundraMoss')
latina.mesh(gridL, facesL, colorsL, 180)
latina.sheet = True

gurupes = b.part('Gurupes', 'Proa', (0, 6.3, 11.6))
tipG = Vector((0, 10.4, 20.0))
gurupes.tube([(0, 5.7, 9.9), (0, 7.4, 13.6), tipG], [0.4, 0.33, 0.13], lambda t, s: (wood, woodDark)[(s // 2) % 2], 7, 0, 30)
for t in (0.3, 0.55, 0.8): gurupes.rod(Vector((0, 5.7, 9.9)).lerp(tipG, t), Vector((0, 5.7, 9.9)).lerp(tipG, t + 0.025), 0.42 - 0.24 * t, 0.42 - 0.24 * t, gold, 7)


def jib(name, a, c, foot, seed, holes=()):
    a, c, foot = vec(a), vec(c), vec(foot)
    part = b.part(name, 'Gurupes', a)
    pts, fcs, cls = [], [], []
    rows = 7
    for r in range(rows + 1):
        v = r / rows
        for k in range(4):
            u = k / 3
            p = a.lerp(c, v).lerp(a.lerp(foot, v), u)
            p.x += 0.65 * math.sin(math.pi * v) * math.sin(math.pi * u * 0.9)
            if r == rows and k in (1, 2): p += Vector((0, 0.45 * (k == 1), -0.2))
            pts.append(p)
    for r in range(rows):
        for k in range(3):
            if (r, k) in holes: continue
            if r == 0: quad = [k, (r + 1) * 4 + k + 1, (r + 1) * 4 + k]
            else: quad = [r * 4 + k, r * 4 + k + 1, (r + 1) * 4 + k + 1, (r + 1) * 4 + k]
            fcs.append(quad)
            cls.append(sail if (r * 3 + k + seed) % 9 else old)
    part.mesh(pts, fcs, cls, 180)
    part.sheet = True
    return part


jib('VelaBujarrona', (0, 16.6, 7.9), tipG + Vector((0, -0.3, -0.6)), (0, 8.9, 10.6), 1, ((4, 1), (5, 1), (6, 2)))
jib('VelaGiba', (0, 12.4, 8.0), (0, 8.4, 15.4), (0, 8.0, 10.3), 2, ((5, 0), (3, 1)))


def rope(part, a, c, r=0.05, sag=0.0, color='RootDark'):
    a, c = vec(a), vec(c)
    middle = a.lerp(c, 0.5) - Vector((0, sag, 0))
    points = [a, middle, c] if sag else [a, c]
    part.tube(points, [r] * len(points), color, 3, 5 if sag else 0, 180, caps=(False, False))


def shrouds(part, top, base, side, count=5, rungs=6, seed=3):
    top = vec(top)
    feet = [vec(p) for p in base]
    pick_ = random.Random(seed)
    for p in feet: rope(part, top, p, 0.055)
    for i in range(1, rungs + 1):
        t = 0.18 + 0.76 * i / (rungs + 1)
        first, last = 0, len(feet) - 1
        if pick_.random() < 0.3: last -= pick_.randint(1, 2)
        if pick_.random() < 0.2: first += 1
        if first < last: rope(part, top.lerp(feet[first], t), top.lerp(feet[last], t), 0.04)


for side in (-1, 1):
    feet = [hull((z + 10.5) / 22.2, 0.93, side) + Vector((side * 0.35, 0, 0)) for z in (-3.6, -2.6, -1.6, -0.6)]
    shrouds(grande, (side * 0.35, 14.4, -0.95), feet, side, seed=5 + side)
    popa.box(feet[0].lerp(feet[-1], 0.5) - Vector((side * 0.18, 0.1, 0)), (0.62, 0.16, 3.6), woodDark, bevel=0.04)
    feet = [Vector((side * x, foreY + 0.6, z)) for x, z in ((3.25, 6.3), (3.1, 7.2), (2.8, 8.1))]
    shrouds(frente, (side * 0.3, 13.9, 6.95), feet, side, rungs=5, seed=8 + side)
    feet = [Vector((side * x, poopY + 0.7, z)) for x, z in ((2.35, -8.6), (2.3, -9.5), (2.25, -10.4))]
    shrouds(mezena, (side * 0.2, 14.4, -7.7), feet, side, rungs=4, seed=12 + side)
    rope(grande, m0 @ Vector((side * 6.4, 0, 0)), (side * 0.2, 14.3, -0.9), 0.045)
    rope(grande, m1 @ Vector((side * 4.7, 0, 0)), (side * 0.15, 18.6, -1.0), 0.04)
    rope(frente, m3 @ Vector((side * 5.0, 0, 0)), (side * 0.15, 14.4, 7.0), 0.045)
rope(frente, (0, 17.4, 7.2), tipG - Vector((0, 0.1, 0.4)), 0.055)
rope(frente, (0, 13.9, 7.1), (0, 8.5, 15.8), 0.055)
rope(grande, (0, 15.2, -0.9), (0, 13.4, 6.7), 0.05, 0.5)
rope(grande, (0, 20.6, -1.1), (0, 17.6, 6.9), 0.045, 0.6)
rope(mezena, (0, 16.3, -7.85), (0, 14.2, -1.1), 0.045, 0.5)

nestY = 13.4
grande.lathe([(0.55, nestY - 0.35), (1.25, nestY), (1.32, nestY + 0.12), (1.22, nestY + 0.14), (0.5, nestY + 0.1)], woodDark, 10, 30, Matrix.Translation((0, 0, -0.95)))
for k in range(10):
    a = k * math.pi / 5
    if k == 3: continue
    grande.box((math.sin(a) * 1.24, nestY + 0.55, -0.95 + math.cos(a) * 1.24), (0.3, 0.95, 0.07), wood if k % 2 else woodDark, (0, math.degrees(a), 0), 0)
grande.ring((0, nestY + 0.98, -0.95), (0, 1, 0), 1.27, 0.07, goldDark, 12, 4)
frente.lathe([(0.4, 12.75), (0.9, 13.0), (0.94, 13.1), (0.36, 13.1)], woodDark, 8, 30, Matrix.Translation((0, 0, 6.98)))

flagGrid = [[Vector((0.06 * math.sin(u * 7), 21.35 - 1.5 * v - 0.25 * u + 0.25 * math.sin(u * 5), -1.35 - 3.5 * u * (1 - 0.35 * abs(v - 0.5) * 2 * (u > 0.7)))) for u in np.linspace(0, 1, 10)] for v in np.linspace(0, 1, 5)]
flags = banner(b, 'Bandeira', 'MastroGrande', flagGrid, (0, 3, 6, 9), 'CavernRockDark', 0.05, lambda p: Vector((1, 0, 0)))
for s in (-1, 1):
    m = panel((s * 0.1, 20.75, -3.05), (s, 0, 0))
    flags[1].ball((0, 0, 0), (0.36, 0.34, 0.05), old, detail=1, matrix=m)
    flags[1].box((0, -0.36, 0), (0.4, 0.24, 0.07), old, bevel=0, matrix=m)
    for x in (-0.14, 0.14): flags[1].box((x, -0.02, 0.05), (0.16, 0.15, 0.04), 'Black', bevel=0, matrix=m)
    for roll in (32, -32): flags[1].box((0, -0.62, -0.01), (0.1, 1.2, 0.05), old, (0, 0, roll + 90), 0, matrix=m)


def lantern(part, c, size, ring=True):
    c = vec(c)
    m = Matrix.Translation(c) @ place(s=size)
    part.lathe([(0.12, -0.78), (0.34, -0.66), (0.44, -0.6), (0.4, -0.52)], gold, 6, 20, m)
    part.glow.lathe([(0.3, -0.54), (0.38, -0.1), (0.34, 0.34), (0.16, 0.44)], 'FungusGlow', 6, 20, m)
    part.lathe([(0.52, 0.36), (0.5, 0.44), (0.3, 0.7), (0.12, 0.8), (0.14, 0.9), (0.02, 1.05)], lambda i, s: gold if i in (0, 3, 4) else goldDark, 6, 20, m)
    for k in range(6):
        a = (k + 0.5) * math.pi / 3
        part.rod(m @ Vector((math.cos(a) * 0.42, -0.6, math.sin(a) * 0.42)), m @ Vector((math.cos(a) * 0.43, 0.4, math.sin(a) * 0.43)), 0.04 * size, 0.04 * size, gold, 4)
    if ring: part.ring(m @ Vector((0, 1.12, 0)), (0, 0, 1), 0.13 * size, 0.035 * size, iron, 8, 4)


farolY, farolZ = 13.15, -12.35
popa.tube([(0, 10.6, -11.6), (0, 11.2, -12.1), (0, 11.55, -12.35)], [0.2, 0.16, 0.14], gold, 6, 6, 40)
farol = b.part('Farol', 'Popa', (0, 11.55, farolZ))
lantern(farol, (0, farolY, farolZ), 2.0, False)
farol.lathe([(0.3, 11.5), (0.46, 11.62), (0.26, 11.75)], gold, 8, 30, Matrix.Translation((0, 0, farolZ)))
for side, tag in ((-1, 'E'), (1, 'D')):
    popa.tube([(side * 2.35, 9.75, backZ(9.7)), (side * 2.7, 10.5, backZ(9.7) - 0.35), (side * 2.75, 10.6, backZ(9.7) - 0.6)], [0.09, 0.08, 0.06], gold, 5, 6, 40)
    small = b.part('FarolPopa' + tag, 'Popa', (side * 2.75, 10.55, backZ(9.7) - 0.62))
    lantern(small, (side * 2.75, 9.75, backZ(9.7) - 0.62), 0.7)
    hang = m0 @ Vector((side * 6.3, -0.15, 0))
    low = b.part('Lanterna' + tag, 'MastroGrande', hang)
    rope(low, hang, hang - Vector((0, 0.8, 0)), 0.04)
    lantern(low, hang - Vector((0, 1.45, 0)), 0.62)

sino = b.part('Sino', 'Proa', (0, foreY + 2.35, 6.6))
for side in (-1, 1): proa.tube([(side * 0.85, foreY - 0.1, 6.3), (side * 0.8, foreY + 1.8, 6.3), (side * 0.45, foreY + 2.5, 6.3), (0, foreY + 2.7, 6.3)], [0.13, 0.12, 0.12, 0.12], woodDark, 6, 8, 40)
b.parts['Sino'].pivot = vec((0, foreY + 2.45, 6.3))
sino.lathe([(0.1, 0.0), (0.3, -0.06), (0.36, -0.2), (0.38, -0.65), (0.5, -0.9), (0.6, -1.02), (0.54, -1.06), (0.44, -0.9), (0.3, -0.6), (0.2, -0.3)], lambda i, s: goldDark if i in (2, 5) else gold, 12, 35, Matrix.Translation((0, foreY + 2.42, 6.3)))
sino.rod((0, foreY + 2.2, 6.3), (0, foreY + 1.35, 6.3), 0.04, 0.04, iron, 5)
sino.ball((0, foreY + 1.28, 6.3), 0.14, iron, detail=1)

for side in (-1, 1):
    start = Vector((side * 1.55, 6.0, 10.6))
    proa.tube([start, (side * 1.25, 5.3, 12.2), (side * 0.65, 5.6, 13.6), (side * 0.16, 6.6, 14.6)], [0.16, 0.15, 0.13, 0.08], gold, 6, 10, 40)
    proa.tube([(side * 1.4, 4.2, 10.7), (side * 1.05, 3.7, 12.0), (side * 0.6, 4.2, 13.2), (side * 0.2, 5.3, 14.1)], [0.15, 0.14, 0.12, 0.08], goldDark, 6, 10, 40)
    for t in (0.2, 0.45, 0.7):
        a = Vector((side * (1.5 - 1.1 * t), 5.7 - 0.2 * math.sin(t * 3), 10.7 + 3.4 * t))
        proa.box(a - Vector((0, 0.65, 0.1)), (0.14, 1.4, 0.16), woodDark, (8, 0, side * 10), 0.03)
    proa.tube([(side * 2.0, foreY + 0.1, 9.3), (side * 3.1, foreY + 0.35, 9.9), (side * 3.75, foreY + 0.3, 10.2)], [0.2, 0.18, 0.16], woodDark, 6, 0, 30)
    proa.ring((side * 1.0, 4.7, 11.25), (side * 1, 0, 0.75), 0.24, 0.08, iron, 10, 5)
    eye = hull(0.93, 0.62, side)

figura = b.part('Figura', 'Proa', (0, 4.6, 12.6))
torso = Sdf(0.085)
torso.cap((0, 3.0, 12.6), (0, 4.5, 13.7), 0.32, 0.52, k=0.2)
torso.ball((0, 5.0, 13.95), (0.56, 0.5, 0.42), (28, 0, 0), k=0.3)
torso.cap((0.5, 5.25, 13.9), (0.95, 4.6, 13.35), 0.19, 0.15, k=0.12, sym=True)
torso.cap((0.95, 4.6, 13.35), (0.75, 3.9, 12.6), 0.15, 0.1, k=0.08, sym=True)
torso.cap((0, 5.3, 14.0), (0, 5.85, 14.35), 0.2, 0.18, k=0.15)
figura.sculpt(torso, 760, old, [(lambda p: p[:, 1] - 4.42 - 0.1 * np.sin(p[:, 0] * 14), gold), (lambda p: p[:, 1] - 4.16 - 0.1 * np.sin(p[:, 0] * 14), 'CavernMossDark'), (lambda p: np.minimum(p[:, 1] - 3.72 - 0.08 * np.sin(p[:, 0] * 16 + 1), 0.2) + np.where(p[:, 1] < 3.45, 5, 0), 'CavernMoss')], 40, True)
for i in range(4):
    y = 4.72 + i * 0.17
    figura.tube([(-0.42, y + 0.05, 13.9 + i * 0.05), (-0.2, y - 0.02, 14.22 + i * 0.05), (0, y + 0.03, 14.3 + i * 0.05), (0.2, y - 0.02, 14.22 + i * 0.05), (0.42, y + 0.05, 13.9 + i * 0.05)], [0.05, 0.06, 0.06, 0.06, 0.05], old, 4, 7, 40)
figura.tube([(0, 3.15, 12.66), (0, 2.55, 12.5), (0, 2.0, 12.72), (0, 1.85, 13.15), (0, 2.15, 13.4), (0, 2.42, 13.2)], [0.34, 0.27, 0.2, 0.15, 0.1, 0.03], gold, 6, 14, 40)
for side in (-1, 1): figura.slab([(0, 2.2, 12.55), (side * 0.45, 1.75, 12.35), (side * 0.85, 1.95, 12.1), (side * 0.4, 2.35, 12.35)], (0, 0.7, 0.7), 0.08, gold, 0.02)
cabeca = b.part('CabecaFigura', 'Figura', (0, 5.85, 14.3))
cabeca.put(skull(True, old), Matrix.Translation((0, 5.75, 14.5)) @ turn((10, 0, 0)) @ place(s=(1.02, 1.08, 1.0)))
for side in (-1, 1): cabeca.glow.ball((side * 0.2, 6.18, 14.98), (0.12, 0.11, 0.08), spirit, detail=1)
for k in range(11):
    a = -1.35 + 2.7 * k / 10
    root = Vector((math.sin(a) * 0.45, 6.55 + 0.12 * math.cos(a), 14.42 - 0.35 * math.cos(a * 0.5)))
    sway = Vector((math.sin(a) * 0.95, -0.6 - 0.3 * abs(math.sin(a)), -1.35 - 0.3 * math.cos(a)))
    cabeca.tube([root, root + sway * 0.4 + Vector((0, 0.32, 0)), root + sway * 0.8 + Vector((0, 0.05, 0)), root + sway * 1.25], [0.15, 0.17, 0.12, 0.02], (mossDark, moss, 'KelpDark')[k % 3], 5, 8, 40, 0.6)
for k in range(7):
    a = -1.2 + 2.4 * k / 6
    cabeca.cone((math.sin(a) * 0.5, 6.78, 14.42 + math.cos(a) * 0.42), (math.sin(a) * 0.55, 1, math.cos(a) * 0.4), 0.09, 0.5 if k % 2 else 0.75, gold, 4, 10)
cabeca.ring((0, 6.76, 14.42), (0, 1, 0.1), (0.52, 0.46), 0.075, gold, 14, 5)

for side, k0, seed in ((1, 0, 1), (-1, 0, 2)):
    pick = random.Random(90 + seed)
    for n in range(26):
        s = pick.uniform(0.05, 0.9)
        t = pick.uniform(0.38, 0.56)
        p = hull(s, t, side)
        owner = popa if s < 0.52 else proa
        cell = (side, int(s * (stations - 1)), int(t * rowsHull))
        if cell in missing: continue
        kind = n % 5
        out = Vector((side, 0.1, 0))
        if kind in (0, 3):
            for m_ in range(3):
                q = p + Vector((side * 0.1, pick.uniform(-0.35, 0.35), pick.uniform(-0.4, 0.4)))
                owner.lathe([(0.19, 0), (0.11, 0.17), (0.02, 0.08)], old if m_ % 2 else 'CavernRockLight', 5, 20, Matrix.Translation(q) @ aim(out) @ Matrix.Rotation(math.radians(90), 4, 'X') @ place(s=pick.uniform(0.8, 1.5)))
        elif kind == 1: owner.rock(p + out * 0.12, (0.4, 0.75, 0.95), 200 + n, (earth, 'RockDark')[n % 2], (pick.uniform(0, 60), pick.uniform(0, 90), 0), 6, 0.06)
        elif kind == 2:
            for m_ in range(3):
                q = p + Vector((side * 0.1, 0.4, pick.uniform(-0.5, 0.5)))
                owner.tube([q, q + Vector((side * 0.16, -0.5, 0.06)), q + Vector((side * 0.06, -1.15 - pick.random() * 0.6, -0.1))], [0.11, 0.13, 0.01], (mossDark, 'KelpDark', moss)[m_], 4, 5, 40, 0.45)
        else:
            for m_ in range(3):
                q = p + Vector((side * 0.08, pick.uniform(-0.2, 0.2), pick.uniform(-0.3, 0.3)))
                d = Vector((side * 1, pick.uniform(0.2, 1), pick.uniform(-0.8, 0.8)))
                owner.tube([q, q + d.normalized() * 0.45, q + d.normalized() * 0.75 + Vector((0, 0.2, 0))], [0.09, 0.07, 0.02], 'GeodePurple' if m_ else 'CastleBanner', 5, 0, 40)


def weeds(name, parent, anchors, seed, lengths=(1.2, 2.4)):
    pick = random.Random(seed)
    anchors = [vec(p) for p in anchors]
    part = b.part(name, parent, sum(anchors, Vector()) / len(anchors))
    for p in anchors:
        for m_ in range(2):
            q = p + Vector((pick.uniform(-0.12, 0.12), 0, pick.uniform(-0.15, 0.15)))
            l = pick.uniform(*lengths)
            part.tube([q, q + Vector((pick.uniform(-0.15, 0.15), -l * 0.45, pick.uniform(-0.15, 0.15))), q + Vector((pick.uniform(-0.2, 0.2), -l, pick.uniform(-0.2, 0.2)))], [0.08, 0.13, 0.01], (mossDark, 'KelpDark', 'RootDark', moss)[(m_ + int(p.x * 3)) % 4], 4, 4, 40, 0.4)
    return part


weeds('AlgasGrande', 'MastroGrande', [m0 @ Vector((x, -0.15, 0)) for x in (-5.4, -4.6, -2.2, 1.5, 3.4, 5.2)], 71)
weeds('AlgasProa', 'MastroProa', [m3 @ Vector((x, -0.12, 0)) for x in (-4.4, -2.8, 0.8, 2.6, 4.2)], 72)
weeds('AlgasGurupes', 'Gurupes', [Vector((0, 5.7, 9.9)).lerp(tipG, t) - Vector((0, 0.2, 0)) for t in (0.55, 0.66, 0.77, 0.87, 0.96)], 73, (1.4, 3.2))

ancora = b.part('Ancora', 'Proa', (3.72, foreY + 0.1, 10.2))
c = Vector((3.72, foreY + 0.1, 10.2))


def anchor(geo, c, size=1.0):
    m = Matrix.Translation(c) @ place(s=size)
    piece = Geo()
    piece.ring((0, -0.25, 0), (0, 0, 1), 0.3, 0.075, iron, 12, 5)
    piece.tube([(0, -0.5, 0), (0, -2.0, 0), (0, -3.5, 0)], [0.17, 0.2, 0.28], iron, 6, 0, 30)
    piece.box((0, -0.82, 0), (0.36, 0.42, 2.6), woodDark, bevel=0.07, taper=None)
    for z in (-0.95, -0.4, 0.4, 0.95): piece.box((0, -0.82, z), (0.42, 0.48, 0.12), rust, bevel=0)
    for side in (-1, 1):
        piece.tube([(0, -3.5, 0), (side * 0.75, -3.3, 0), (side * 1.35, -2.75, 0), (side * 1.62, -2.15, 0)], [0.3, 0.24, 0.18, 0.08], iron, 6, 7, 35)
        piece.slab([(side * 1.02, -2.52, 0.0), (side * 1.32, -2.62, 0.46), (side * 1.74, -1.88, 0.0), (side * 1.32, -2.62, -0.46)], (side * 0.75, 0.66, 0), 0.13, rust, 0.03)
    geo.put(piece, m)


anchor(ancora, c)
for k in range(3): ancora.tube([c + Vector((0.1 * k - 0.1, -1.4 - k * 0.5, 0.2)), c + Vector((0.2 - 0.2 * k, -1.9 - k * 0.5, 0.26)), c + Vector((0.1, -2.6 - k * 0.3, 0.22))], [0.07, 0.11, 0.01], (mossDark, moss, 'KelpDark')[k], 4, 5, 40, 0.4)

elo = b.part('Elo', None, (0, 0, 0), prop=True)
elo.ring((0, 0, 0.0), (1, 0, 0), (0.5, 0.26), 0.085, iron, 10, 5)
elo.ring((0, 0, 0.74), (0, 1, 0), (0.26, 0.5), 0.085, rust, 10, 5)

bala = b.part('Bala', None, (0, 0, 0), prop=True)
bala.glow.ball((0, 0, 0), 0.5, spirit, detail=2, crease=10)
for k in range(7):
    a = k * 2 * math.pi / 7
    d = Vector((math.cos(a), math.sin(a), 0))
    bala.glow.tube([d * 0.36 + Vector((0, 0, -0.1)), d * 0.5 + Vector((0, 0, -0.7)), d * 0.18 + Vector((0, 0, -1.7 - 0.5 * (k % 2)))], [0.2, 0.15, 0.0], 'FungusGlow' if k % 2 else spirit, 4, 0, 30)


def sailor(part, seed, hatted=False, coat=False, detail=520):
    s = Sdf(0.055)
    s.cap((0, 1.05, 0), (0, 1.42, 0.03), 0.2, 0.26, k=0.1)
    s.ball((0, 1.8, 0.04), (0.17, 0.2, 0.19), k=0.05)
    s.cap((0, 1.05, 0), (0.05, 0.55, -0.12), 0.2, 0.15, k=0.1)
    s.cap((0.03, 0.6, -0.12), (0.0, 0.0, -0.42), 0.16, 0.03, k=0.12)
    s.cap((-0.05, 0.62, -0.1), (-0.12, 0.12, -0.3), 0.14, 0.03, k=0.1)
    s.cap((-0.25, 1.42, 0), (-0.42, 1.75, 0.05), 0.085, 0.075, k=0.07)
    s.cap((-0.42, 1.75, 0.05), (-0.18, 2.18, 0.1), 0.075, 0.06, k=0.04)
    s.cap((0.25, 1.42, 0), (0.5, 1.3, 0.12), 0.085, 0.075, k=0.07)
    s.cap((0.5, 1.3, 0.12), (0.62, 1.45, 0.46), 0.075, 0.06, k=0.04)
    if coat: s.cap((0, 1.1, -0.02), (0, 0.45, -0.1), 0.24, 0.36, k=0.12)
    part.glow.sculpt(s, detail if not coat else 640, spirit, [(lambda p: 0.78 + 0.12 * np.sin(p[:, 0] * 22) - p[:, 1], 'FungusGlow'), (lambda p: np.abs(p[:, 1] - 1.12) - 0.05, 'CavernMossDark')], 40, False)
    for side in (-1, 1): part.glow.ball((side * 0.07, 1.83, 0.2), (0.045, 0.05, 0.03), 'Black', detail=1)
    part.glow.box((0, 1.7, 0.2), (0.11, 0.045, 0.03), 'Black', bevel=0)
    if hatted:
        part.lathe([(0.0, 2.08), (0.2, 2.06), (0.22, 1.95), (0.44, 1.93), (0.42, 1.9), (0.18, 1.9)], 'CavernMossDark', 8, 30, Matrix.Translation((0, 0, 0.02)))
        part.slab([(-0.46, 1.94, 0.1), (0.46, 1.94, 0.1), (0.3, 2.2, 0.2), (0, 2.28, 0.24), (-0.3, 2.2, 0.2)], (0, 0.2, 1), 0.06, 'CavernMossDark', 0.02)
    else: part.lathe([(0.0, 2.02), (0.16, 1.98), (0.2, 1.88), (0.17, 1.86)], 'CavernMossDark', 7, 30, Matrix.Translation((0, 0, 0.02)))
    blade = [(0.62, 1.45, 0.46), (0.68, 1.62, 0.78), (0.72, 1.92, 1.1), (0.7, 2.2, 1.26)]
    part.glow.tube(blade, [0.03, 0.07, 0.07, 0.0], 'White', 4, 7, 30, 0.35)
    part.ring((0.62, 1.46, 0.5), (0.2, 0.5, 0.8), 0.11, 0.025, gold, 8, 4)


marujo = b.part('Marujo', None, (0, 2.15, 0.1), prop=True)
sailor(marujo, 1)
capitao = b.part('Capitao', 'Popa', (0, quarterY, -7.0))
ghost = Geo()
holder = Part(b, 'tmp', None, (0, 0, 0))
sailor(holder, 2, True, True)
at = Matrix.Translation((0, quarterY + 0.02, -7.15)) @ place(s=1.22)
capitao.put(holder, at)
capitao.glow.put(holder.glow, at)

tripulacao = b.part('Tripulacao', 'Popa', (0, 3.3, 0))
for k, (x, z, way) in enumerate(((-1.9, 0.6, -80), (1.8, -2.9, 95), (1.4, 2.6, 60), (-1.5, -3.2, -110))):
    crew = Part(b, 'tmp', None, (0, 0, 0))
    sailor(crew, 5 + k, k == 1, False, 210)
    spot_ = Matrix.Translation((x, deckLine((z + 10.6) / 22.5) + 0.05, z)) @ turn((0, way, 0)) @ place(s=1.12)
    tripulacao.put(crew, spot_)
    tripulacao.glow.put(crew.glow, spot_)

fogo = b.part('Santelmo', 'MastroGrande', (0, 21.6, -1.25))


def flame(part, p, size, seed):
    p = vec(p)
    pick_ = random.Random(seed)
    for k in range(3):
        a = k * 2.1 + seed
        off = Vector((math.cos(a), 0, math.sin(a))) * 0.16 * size
        top_ = size * (1.0 - 0.22 * k)
        part.glow.tube([p + off * 0.4, p + off + Vector((0, 0.35 * top_, 0)), p + off * 0.6 + Vector((pick_.uniform(-0.1, 0.1) * size, 0.8 * top_, 0)), p + Vector((pick_.uniform(-0.12, 0.12) * size, 1.35 * top_, 0))], [0.1 * size, 0.24 * size, 0.15 * size, 0.0], spirit if k else 'FungusGlow', 4, 6, 30)


flame(fogo, (0, 21.5, -1.25), 1.9, 1)
for side in (-1, 1):
    flame(fogo, m0 @ Vector((side * 6.6, 0.1, 0)), 1.25, 3 + side)
    flame(fogo, m1 @ Vector((side * 4.9, 0.1, 0)), 1.0, 7 + side)
fogoProa = b.part('SantelmoProa', 'MastroProa', (0, 18.2, 7.1))
flame(fogoProa, (0, 18.1, 7.1), 1.6, 5)
for side in (-1, 1): flame(fogoProa, m3 @ Vector((side * 5.2, 0.1, 0)), 1.05, 11 + side)

big = 1.22
for name in ('Figura', 'CabecaFigura'):
    figure = b.parts[name]
    for geo in [figure] + list(figure.extra.values()): geo.v = [Vector((p.x * big, 4.6 + (p.y - 4.6) * big, 12.45 + (p.z - 12.45) * big)) for p in geo.v]
    figure.pivot = Vector((0, 4.6 + (figure.pivot.y - 4.6) * big, 12.45 + (figure.pivot.z - 12.45) * big))


def backs():
    for name, (obj, part) in list(b.objects.items()):
        if not getattr(part, 'sheet', False): continue
        mesh = obj.data.copy()
        mesh.flip_normals()
        copy = bpy.data.objects.new(name + '_verso', mesh)
        bpy.context.scene.collection.objects.link(copy)
        b.objects[name + '_verso'] = (copy, part)


if __name__ == '__main__':
    b.save()
    backs()
    calm = ('Santelmo', 'SantelmoProa')
    mode = argument()
    if mode != 'rapido':
        b.pose()
        if mode in ('', 'tudo', 'geral'): b.photo('geral', (30, 90, 150, 210, 270, 330), 8, 1000, 1.3, hide=calm)
        if mode in ('tudo', 'perto'):
            b.photo('proa', (20, 60), 6, 900, focus=(0, 6, 12), reach=6.5, hide=calm)
            b.photo('popa', (180, 220), 8, 900, focus=(0, 7, -10), reach=7, hide=calm)
            b.photo('conves', (60,), 50, 900, focus=(0, 6, 0), reach=12, hide=calm)
            b.photo('casco', (90, 270), 2, 900, focus=(0, 3, 0), reach=9, hide=calm)
        if mode in ('tudo', 'quilha'): b.photo('quilha', (60, 120), -35, 900, 1.3)
        if mode in ('tudo', 'pecas'):
            b.photo('pecas', (30,), 10, 700, props=True)
