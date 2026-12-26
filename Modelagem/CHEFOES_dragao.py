from DRAGAO_kit import *

rockL, rockM, rockD = 'CavernRockLight', 'CavernRock', 'CavernRockDark'
bone, pale, dusk, deep = 'OldBone', 'AlienPale', 'AlienShellLight', 'BossReserved06'
purple, violet, pink, white, blue = 'GeodePurple', 'LumeViolet', 'GeodePink', 'LumeWhite', 'VeilBlue'
gemA, gemB, gemC = [purple, violet, pink, white], [purple, pink, purple, pink], [violet, blue, violet, white]
armor = (rockL, rockM, purple)
flanks = (rockM, rockD, purple)
plain = (rockL, rockM, rockD)
scute = (pale, dusk, purple)
sides = {'E': -1, 'D': 1}

s = Skin('dragao_geodo')
s.bone('Corpo', None, (0, 6.0, 0))
s.bone('Peito', 'Corpo', (0, 6.1, 1.2))
s.bone('Quadril', 'Corpo', (0, 6.0, -1.4))
neckCount, neckStep, neckStart, neckY = 7, 1.25, 4.0, 6.9
tailCount, tailStep, tailStart, tailY = 12, 1.25, -4.9, 6.0
for i in range(neckCount): s.bone('Pescoco%d' % i, 'Peito' if i == 0 else 'Pescoco%d' % (i - 1), (0, neckY, neckStart + neckStep * i))
headAt = Vector((0, neckY, neckStart + neckStep * neckCount))
s.bone('Cabeca', 'Pescoco%d' % (neckCount - 1), headAt)
s.bone('Mandibula', 'Cabeca', headAt + Vector((0, -0.42, 0.35)))
for i in range(tailCount): s.bone('Cauda%d' % i, 'Quadril' if i == 0 else 'Cauda%d' % (i - 1), (0, tailY, tailStart - tailStep * i))
heart, heartFace = Vector((0, 4.85, 4.25)), Vector((0, -0.24, 1)).normalized()
for n, x in sides.items(): s.bone('Costela' + n, 'Peito', heart + Vector((x * 1.5, 0, -0.35)))
front = {'Braco': (2.0, 5.5, 2.7), 'Antebraco': (2.5, 3.2, 1.6), 'Mao': (2.45, 1.05, 2.3), 'Garra': (2.45, 0.42, 2.85)}
hind = {'Coxa': (1.75, 5.6, -2.9), 'Canela': (2.45, 3.55, -1.5), 'Jarrete': (2.25, 1.75, -3.75), 'Pe': (2.3, 0.42, -3.1)}
wing = {'S': (1.5, 7.55, 2.1), 'C': (4.7, 7.85, 1.0), 'W': (8.9, 8.05, 2.8)}
rays = {1: [(12.3, 7.95, 2.6), (15.3, 7.8, 1.3), (17.6, 7.6, -0.9)], 2: [(11.6, 7.9, 0.0), (14.0, 7.7, -3.0), (15.4, 7.5, -6.2)], 3: [(10.3, 7.85, -1.4), (11.3, 7.6, -5.0), (11.6, 7.4, -8.4)], 4: [(8.6, 7.8, -1.6), (8.0, 7.55, -5.0), (7.2, 7.35, -8.0)]}


def side(p, x): return Vector((p[0] * x, p[1], p[2]))


for n, x in sides.items():
    for chain, first in ((front, 'Peito'), (hind, 'Quadril')):
        owner = first
        for name, p in chain.items(): owner = s.bone(name + n, owner, side(p, x))
    s.bone('Asa' + n, 'Peito', side(wing['S'], x))
    s.bone('AsaAnte' + n, 'Asa' + n, side(wing['C'], x))
    s.bone('AsaPunho' + n, 'AsaAnte' + n, side(wing['W'], x))
    for k, joints in rays.items():
        s.bone('Dedo%da%s' % (k, n), 'AsaPunho' + n, side(wing['W'], x))
        s.bone('Dedo%db%s' % (k, n), 'Dedo%da%s' % (k, n), side(joints[0], x))
        s.bone('Dedo%dc%s' % (k, n), 'Dedo%db%s' % (k, n), side(joints[1], x))

hide = 'Couro'
trunk = [(4.5, 6.75, 1.3, 1.1, 1.55), (3.5, 6.35, 1.95, 1.6, 2.3), (2.3, 6.1, 2.3, 1.85, 2.6), (0.9, 6.05, 2.1, 1.75, 2.3), (-0.6, 6.05, 1.75, 1.6, 1.8), (-2.0, 6.0, 1.8, 1.65, 1.6), (-3.4, 6.0, 1.7, 1.55, 1.45), (-4.9, 6.0, 1.25, 1.2, 1.15)]


def trunkAt(z):
    for a, b in zip(trunk, trunk[1:]):
        if a[0] >= z >= b[0]:
            t = (a[0] - z) / (a[0] - b[0])
            return [lerp(p, q, t) for p, q in zip(a, b)]
    return trunk[0] if z > trunk[0][0] else trunk[-1]


def oval(z, yc, w, up, down, angle):
    c, k = math.cos(angle), math.sin(angle)
    x = math.copysign(abs(c) ** 0.85, c) * w
    y = yc + math.copysign(abs(k) ** 0.9, k) * (up if k > 0 else down)
    return Vector((x, y, z))


def onTrunk(z, degrees):
    a = math.radians(degrees)
    p = oval(*trunkAt(z), a)
    q = oval(*trunkAt(z), a + 0.05)
    ahead = oval(*trunkAt(z - 0.2), a)
    n = (ahead - p).cross(q - p)
    if n.dot(Vector((p.x, p.y - trunkAt(z)[1], 0))) < 0: n = -n
    return p, n.normalized()


def trunkWeight(p):
    if p.z > 0.9: return (('Peito', 1.0),)
    if p.z > 0.1: return (('Peito', smooth((p.z - 0.1) / 0.8)), ('Corpo', 1 - smooth((p.z - 0.1) / 0.8)))
    if p.z > -0.9: return (('Corpo', 1.0),)
    if p.z > -1.7: return (('Corpo', smooth((p.z + 1.7) / 0.8)), ('Quadril', 1 - smooth((p.z + 1.7) / 0.8)))
    return (('Quadril', 1.0),)


def bestTrunk(z): return 'Peito' if z > 0.5 else 'Corpo' if z > -1.3 else 'Quadril'


rng = random.Random(7)
body = Geo()
body.loft([[oval(*row, (k + 0.5) * 2 * math.pi / 12) for k in range(12)] for row in trunk], rockD, 0)
s.add(hide, body, trunkWeight)

for r, z in enumerate(np.arange(4.2, -4.8, -1.12)):
    width = trunkAt(z)[2]
    for k, degrees in enumerate((90, 58, 27, -3) if r % 2 == 0 else (74, 42, 12, -18)):
        for x in ((0,) if degrees == 90 else (-1, 1)):
            a = degrees if x >= 0 else 180 - degrees
            p, n = onTrunk(z, a)
            size = (0.62 + width * 0.32) * (1.12 if degrees > 50 else 0.96)
            g = Geo()
            d = Vector((0, -0.12 if degrees < 60 else 0.02, -1))
            plate(g, p + n * 0.02, d, n, 1.75, size * 1.25, 0.3 if degrees > 30 else 0.24, armor if degrees > 20 else flanks, back=0.3, lift=0.06, mid=0.5)
            s.add(hide, g, bestTrunk(z - 0.6))

for r, z in enumerate(np.arange(3.0, -4.9, -0.86)):
    p, n = onTrunk(z, -90)
    g = Geo()
    w = trunkAt(z)[2]
    plate(g, p + n * 0.02, (0, 0, -1), n, 1.25, w * 1.42, 0.2, scute, ridge=0.25, front=0.86, back=0.72, lift=0.04)
    s.add(hide, g, bestTrunk(z - 0.4))


def chainWeight(prefix, start, step, count, before, sign=1, after=None):
    def weigh(p):
        t = (p.z - start) * sign / step
        i = int(math.floor(t))
        f = t - i
        names = [before] + [prefix % k for k in range(count)] + ([after] if after else [])
        at = min(max(i + 1, 0), len(names) - 1)
        if f < 0.3 and at > 0: return ((names[at], 0.5 + 0.5 * f / 0.3), (names[at - 1], 0.5 - 0.5 * f / 0.3))
        if f > 0.7 and at < len(names) - 1: return ((names[at], 1 - 0.5 * (f - 0.7) / 0.3), (names[at + 1], 0.5 * (f - 0.7) / 0.3))
        return ((names[at], 1.0),)
    return weigh


def neckRadius(t): return lerp(1.22, 0.7, t ** 0.8)


core = Geo()
rings = []
for i in range(15):
    t = i / 14
    z = lerp(neckStart - 0.4, headAt.z + 0.2, t)
    r = neckRadius(t) * (0.93 if i % 2 else 1.0)
    rings.append([Vector((math.cos((k + 0.5) * math.pi / 4) * r, neckY - 0.1 + math.sin((k + 0.5) * math.pi / 4) * r * 1.08, z)) for k in range(8)])
core.loft(rings, lambda i, k: purple if i % 2 else deep, 0)
s.add(hide, core, chainWeight('Pescoco%d', neckStart, neckStep, neckCount, 'Peito', 1, 'Cabeca'))

for i in range(neckCount):
    t = (i + 0.5) / neckCount
    r = neckRadius(t)
    z = neckStart + neckStep * (i + 1) + 0.12
    owner = 'Pescoco%d' % i
    g = Geo()
    for degrees, wide, thick, look in ((90, 1.0, 0.3, armor), (40, 0.98, 0.26, armor), (-6, 0.96, 0.22, flanks), (-46, 0.86, 0.18, flanks)):
        for x in ((0,) if degrees == 90 else (-1, 1)):
            a = math.radians(degrees if x >= 0 else 180 - degrees)
            n = Vector((math.cos(a), math.sin(a), 0.0))
            p = Vector((n.x * r * 0.98, neckY - 0.1 + n.y * r * 1.06, z))
            plate(g, p, (0, 0, -1), n, 1.5, r * wide, thick, look, back=0.42, lift=0.1, mid=0.55)
    under = Vector((0, neckY - 0.1 - r * 1.1, z - 0.1))
    plate(g, under, (0, 0, -1), (0, -1, 0), 1.3, r * 1.05, 0.2, scute, ridge=0.25, front=0.85, back=0.7, lift=0.05)
    s.add(hide, g, owner)
    c = Geo()
    height = lerp(1.9, 1.15, t) * (1.0 + 0.12 * (i % 2))
    horn(c, (0, neckY + r * 0.86, z - 0.95), (0, 1, -0.72), 0.25 * height ** 0.6, height, gemA[:3], white, 6, (0, 0, -0.08))
    for x in (-1, 1): horn(c, (x * r * 0.42, neckY + r * 0.8, z - 1.0), (x * 0.55, 1, -0.7), 0.15 * height ** 0.6, height * 0.55, gemB[:3], pink, 5)
    s.add(hide, c, owner)


def tailRadius(t): return lerp(1.12, 0.3, t ** 0.85)


core = Geo()
rings = []
for i in range(25):
    t = i / 24
    z = lerp(tailStart + 0.4, tailStart - tailStep * tailCount, t)
    r = tailRadius(t) * (0.92 if i % 2 else 1.0)
    rings.append([Vector((math.cos((k + 0.5) * math.pi / 3) * r, tailY + math.sin((k + 0.5) * math.pi / 3) * r, z)) for k in range(6)])
core.loft(rings, lambda i, k: purple if i % 2 else deep, 0)
s.add(hide, core, chainWeight('Cauda%d', tailStart, tailStep, tailCount, 'Quadril', -1))

for i in range(tailCount):
    t = (i + 0.4) / tailCount
    r = tailRadius(t)
    z = tailStart - tailStep * i + 0.1
    g = Geo()
    for degrees, wide, look in ((90, 1.1, armor), (28, 1.12, armor), (-30, 1.05, flanks)):
        for x in ((0,) if degrees == 90 else (-1, 1)):
            a = math.radians(degrees if x >= 0 else 180 - degrees)
            n = Vector((math.cos(a), math.sin(a), 0.0))
            plate(g, Vector((n.x * r * 0.96, tailY + n.y * r, z)), (0, 0, -1), n, 1.5, r * wide, 0.12 + 0.16 * r, look, back=0.34, lift=0.09, mid=0.5)
    plate(g, (0, tailY - r * 1.0, z), (0, 0, -1), (0, -1, 0), 1.35, r * 1.15, 0.12, scute, ridge=0.25, front=0.85, back=0.65, lift=0.04)
    if i < tailCount - 1:
        height = lerp(1.7, 0.55, t) * (1.1 if i % 2 == 0 else 0.8)
        horn(g, (0, tailY + r * 0.85, z - 0.75), (0, 1, -0.85), 0.22 * height ** 0.6, height, gemA[:3], white, 6)
        if i < 7:
            for x in (-1, 1): horn(g, (x * r * 0.5, tailY + r * 0.7, z - 0.85), (x * 0.6, 1, -0.8), 0.13 * height ** 0.6, height * 0.5, gemB[:3], pink, 5)
    s.add(hide, g, 'Cauda%d' % i)

mace = Geo()
tip = Vector((0, tailY, tailStart - tailStep * tailCount - 0.2))
for k in range(9):
    a = k * 2 * math.pi / 9
    n = Vector((math.cos(a), math.sin(a), 0.12)).normalized()
    plate(mace, tip + n * 0.36 + Vector((0, 0, 0.75)), n * 0.62 + Vector((0, 0, -1)), n, 1.75 + 0.35 * (k % 3), 0.85, 0.3, armor, front=0.5, back=0.5, mid=0.55, lift=-0.16, seed=50 + k)
for k, (r, z, color) in enumerate(((1.0, -0.62, bone), (0.88, -0.6, pale), (0.76, -0.56, dusk))): mace.ring(tip + Vector((0, 0, z)), (0, 0, -1), r, 0.12, color, 14, 5, 0)
mace.ball(tip + Vector((0, 0, -0.35)), (0.85, 0.85, 0.5), deep, detail=1, crease=0)
cluster(mace, tip + Vector((0, 0, -0.5)), (0, 0.1, -1), 10, 0.5, 0.46, 3.4, [gemA[:3], gemC[:3], gemB[:3]], 0.7, 3)
s.add(hide, mace, 'Cauda%d' % (tailCount - 1))


def limb(points, radii, look=(rockL, rockM, rockD), sides_=8, count=0, flat=1.0):
    g = Geo()
    g.tube(points, radii, rockM, sides_, count, 0, flat)
    return shade(g, *look)


def spur(g, p, d, r, length, shades=None, tip_=None, sides_=6): return horn(g, p, d, r, length, (shades or gemB)[:3], tip_ or white, sides_)


def shingles(g, p, d, n, rows, width, length, thick, look, bulge=0.2, narrow=0.08, seed=0):
    p, d, n = vec(p), vec(d).normalized(), vec(n).normalized()
    for i in range(rows):
        at = p + d * length * 0.66 * i + n * bulge * math.sin(math.pi * (i + 0.6) / (rows + 0.2))
        plate(g, at, d, n + d * (0.22 * (i - (rows - 1) / 2) / max(1, rows - 1)), length, width * (1 - narrow * i), thick, look, front=0.74, back=0.42 + 0.1 * (i % 2), mid=0.52, lift=0.07, rough=0.05, seed=seed + i)


for n, x in sides.items():
    a, b, c, e = (side(front[k], x) for k in ('Braco', 'Antebraco', 'Mao', 'Garra'))
    g = limb([a + Vector((-x * 0.5, 1.0, 0.0)), a + Vector((x * 0.05, 0.35, 0.05)), a.lerp(b, 0.35) + Vector((x * 0.12, 0, 0.12)), a.lerp(b, 0.72) + Vector((0, 0, 0.05)), b + Vector((0, -0.25, 0.02))], [0.9, 1.3, 1.18, 0.82, 0.66], flat=1.15)
    boulder(g, a + Vector((-x * 0.42, 0.85, 0.0)), (2.1, 1.9, 2.15), 181, plain, (0, 0, x * 20), 9, 0)
    shingles(g, a + Vector((x * 0.78, 1.5, 0.42)), (x * 0.06, -1, -0.24), (x, 0.12, 0.35), 4, 1.5, 1.3, 0.34, armor, 0.26, 0.07, 101)
    shingles(g, a + Vector((x * 0.74, 1.3, -0.62)), (x * 0.06, -1, -0.05), (x, 0.12, -0.5), 3, 1.35, 1.3, 0.3, armor, 0.24, 0.08, 111)
    shingles(g, a + Vector((x * 0.32, 1.1, 1.12)), (x * 0.1, -1, -0.32), (x * 0.45, 0.1, 1), 3, 1.25, 1.2, 0.28, flanks, 0.14, 0.08, 121)
    plate(g, a + Vector((x * 0.35, 0.7, -0.95)), (x * 0.1, -1, 0.1), (x * 0.6, 0.1, -1), 1.9, 1.2, 0.3, flanks, back=0.3, mid=0.4, seed=4)
    s.add(hide, g, 'Braco' + n)
    spike = Geo()
    cluster(spike, a + Vector((x * 0.85, 1.35, -0.3)), (x * 0.75, 1, -0.6), 5, 0.42, 0.34, 2.1, [gemA[:3], gemB[:3], gemC[:3]], 0.6, 11 + x)
    s.add(hide, spike, 'Braco' + n)
    g = limb([b + Vector((0, 0.35, -0.12)), b.lerp(c, 0.22) + Vector((x * 0.08, 0, 0.02)), b.lerp(c, 0.55) + Vector((x * 0.04, 0, 0.05)), b.lerp(c, 0.85), c + Vector((0, -0.12, 0.05))], [0.66, 0.9, 0.78, 0.52, 0.5])
    plate(g, b + Vector((x * 0.1, 0.5, -0.5)), (0, -1, 0.3), (x * 0.2, 0.1, -1), 2.1, 1.25, 0.34, armor, back=0.35, seed=5)
    plate(g, b + Vector((x * 0.55, 0.25, 0.15)), (0, -1, 0.28), (x, 0, 0.3), 2.0, 1.2, 0.3, armor, back=0.35, seed=6)
    plate(g, b + Vector((x * 0.1, 0.05, 0.62)), (0, -1, 0.22), (x * 0.1, 0.1, 1), 1.75, 1.05, 0.26, flanks, back=0.35, seed=7)
    spur(g, b + Vector((x * 0.1, 0.2, -0.6)), (x * 0.25, 0.5, -1), 0.3, 1.7, gemA)
    spur(g, b + Vector((x * 0.35, -0.3, -0.55)), (x * 0.5, 0.35, -1), 0.2, 1.05, gemB, pink)
    s.add(hide, g, 'Antebraco' + n)
    g = limb([c + Vector((0, 0.18, -0.05)), c.lerp(e, 0.6), e + Vector((0, 0.05, 0.1))], [0.52, 0.6, 0.66], sides_=7)
    plate(g, c + Vector((0, 0.3, 0.38)), (0, -0.75, 0.75), (0, 0.8, 0.8), 1.25, 1.1, 0.24, armor, back=0.5, seed=8)
    s.add(hide, g, 'Mao' + n)
    a, b, c, e = (side(hind[k], x) for k in ('Coxa', 'Canela', 'Jarrete', 'Pe'))
    g = limb([a + Vector((-x * 0.45, 0.85, -0.2)), a + Vector((x * 0.02, 0.2, -0.1)), a.lerp(b, 0.35) + Vector((x * 0.1, 0.1, -0.05)), a.lerp(b, 0.75), b + Vector((0, -0.2, 0.08))], [1.0, 1.5, 1.4, 0.98, 0.74], flat=1.2)
    boulder(g, a + Vector((-x * 0.36, 0.7, -0.18)), (2.35, 2.05, 2.4), 187, plain, (0, 0, x * 20), 9, 0)
    shingles(g, a + Vector((x * 0.95, 1.4, 0.1)), (x * 0.08, -1, 0.42), (x, 0.12, 0.3), 4, 1.7, 1.45, 0.36, armor, 0.34, 0.07, 131)
    shingles(g, a + Vector((x * 0.92, 1.3, -1.05)), (x * 0.08, -1, 0.42), (x, 0.12, -0.45), 4, 1.6, 1.4, 0.34, armor, 0.34, 0.08, 141)
    shingles(g, a + Vector((x * 0.35, 0.9, -1.55)), (x * 0.1, -1, 0.34), (x * 0.45, 0.1, -1), 3, 1.4, 1.3, 0.3, flanks, 0.2, 0.08, 151)
    plate(g, a + Vector((x * 0.25, 0.75, 0.95)), (x * 0.12, -1, 0.5), (x * 0.35, 0.3, 1), 2.1, 1.3, 0.3, armor, back=0.35, mid=0.42, seed=12)
    cluster(g, a + Vector((x * 0.8, 1.35, -0.85)), (x * 0.6, 1, -0.9), 5, 0.42, 0.34, 2.0, [gemA[:3], gemC[:3], gemB[:3]], 0.6, 17 + x)
    s.add(hide, g, 'Coxa' + n)
    g = limb([b + Vector((0, 0.25, 0.18)), b.lerp(c, 0.2) + Vector((0, 0.0, -0.05)), b.lerp(c, 0.42) + Vector((0, 0.0, -0.12)), b.lerp(c, 0.8), c + Vector((0, -0.05, 0.0))], [0.74, 0.96, 0.86, 0.52, 0.46])
    plate(g, b + Vector((0, 0.55, 0.6)), (0, -0.8, -0.72), (x * 0.15, 0.6, 0.9), 2.1, 1.35, 0.34, armor, back=0.35, seed=13)
    plate(g, b + Vector((x * 0.62, 0.25, 0.05)), (0, -0.68, -0.82), (x, 0.1, 0.1), 2.3, 1.25, 0.3, armor, back=0.3, seed=14)
    spur(g, b + Vector((x * 0.1, 0.35, 0.65)), (x * 0.25, 0.8, 0.8), 0.24, 1.15, gemC)
    s.add(hide, g, 'Canela' + n)
    g = limb([c + Vector((0, 0.15, -0.05)), c.lerp(e, 0.5), e + Vector((0, 0.05, 0.1))], [0.52, 0.5, 0.64], sides_=7)
    spur(g, c + Vector((0, 0.05, -0.38)), (0, 0.6, -1), 0.26, 1.35, gemA)
    plate(g, c + Vector((0, 0.15, 0.42)), (0, -1, 0.35), (0, 0.35, 1), 1.5, 1.0, 0.24, armor, back=0.5, seed=15)
    s.add(hide, g, 'Jarrete' + n)
    for name, e, big in (('Garra', side(front['Garra'], x), 1.12), ('Pe', side(hind['Pe'], x), 1.25)):
        g = Geo()
        boulder(g, e + Vector((0, 0.05, 0.1)), (1.45 * big, 0.92, 1.4 * big), 31 + x, plain, (0, 0, 0), 7, 0.1)
        for k, angle in enumerate((-36, 0, 36)):
            way = Vector((math.sin(math.radians(angle)), 0, math.cos(math.radians(angle))))
            knuckle = e + way * 0.74 * big
            boulder(g, knuckle + Vector((0, 0.14, 0)), (0.7 * big, 0.74, 0.92 * big), 41 + k, plain, (-6, angle, 0), 5, 0.07)
            boulder(g, knuckle + way * 0.66 * big + Vector((0, 0.02, 0)), (0.56 * big, 0.56, 0.7 * big), 51 + k, (rockM, rockD, rockD), (10, angle, 0), 5, 0.06)
            claw = knuckle + way * 0.92 * big + Vector((0, 0.12, 0))
            g.fang(claw, way + Vector((0, 0.18, 0)), 0.25 * big, 1.25 * big, violet, (0, -0.86, 0), 5, white, 4)
        back_ = e + Vector((0, 0.1, -0.6 * big))
        g.fang(back_, (0, 0.1, -1), 0.2 * big, 0.95 * big, violet, (0, -0.56, 0), 5, white, 4)
        s.add(hide, g, name + n)

rim = Geo()
basis = aim(heartFace)
for k in range(12):
    a = k * 2 * math.pi / 12 + 0.2
    off = basis @ Vector((math.cos(a) * 1.5, math.sin(a) * 1.72, 0))
    big = 0.95 + 0.28 * ((k * 5) % 3)
    boulder(rim, heart + off - heartFace * 0.15, (0.9 * big, 0.95, 1.25), 61 + k, plain, (0, 0, math.degrees(a)), 7, 0.1)
for k, (r, z, color) in enumerate(((1.34, 0.36, bone), (1.24, 0.42, pale), (1.13, 0.4, dusk))): rim.ring(heart + heartFace * z, heartFace, (r, r * 1.18), 0.13, color, 20, 5, 0)
bowl = [(1.12, 0.36), (0.96, -0.02), (0.62, -0.28), (0.0, -0.36)]
rows = [[heart + basis @ Vector((math.cos(k * math.pi / 8) * r, math.sin(k * math.pi / 8) * r * 1.18, z)) for k in range(16)] for r, z in bowl]
hollow = Geo()
for i in range(3):
    for k in range(16):
        n_ = (k + 1) % 16
        hollow.mesh([rows[i][k], rows[i][n_], rows[i + 1][n_], rows[i + 1][k]], [(0, 1, 2, 3)], (purple, deep, purple)[i], 0)
s.add(hide, hollow, 'Peito')
for k in range(16):
    a = k * 2 * math.pi / 16 + 0.1
    out = basis @ Vector((math.cos(a), math.sin(a) * 1.18, 0))
    gem(rim, heart + out * 1.04 + heartFace * 0.1, -out * (0.85 - 0.3 * (k % 2)) + heartFace * 0.75, 0.17, 0.62 + 0.2 * (k % 3), (gemB if k % 2 else gemA)[:3], pink, 5)
s.add(hide, rim, 'Peito')
beat = Geo()
for i, (d, r, l) in enumerate((((0, 1, 0.35), 0.4, 1.05), ((0, -1, 0.35), 0.4, 1.0), ((1, 0.3, 0.4), 0.34, 0.85), ((-1, 0.3, 0.4), 0.34, 0.85), ((0.75, -0.7, 0.5), 0.28, 0.75), ((-0.75, -0.7, 0.5), 0.28, 0.75), ((0.1, 0.05, 1), 0.4, 0.95), ((0.5, 0.75, 0.7), 0.24, 0.8), ((-0.5, 0.75, 0.7), 0.24, 0.8))):
    gem(beat, heart + heartFace * 0.1, d, r, l, [white, pink, white], white, 6, 0.1)
s.add(hide, beat, 'Peito')
for n, x in sides.items():
    g = Geo()
    for k, (y, l) in enumerate(((1.12, 0.92), (0.4, 1.12), (-0.36, 1.12), (-1.06, 0.9))):
        p = heart + basis @ Vector((x * 1.62, y * 1.12, -0.1))
        m = heart + basis @ Vector((x * 1.28, y * 1.02, 0.78))
        q = heart + basis @ Vector((x * (1.62 - l * 1.28), y * 0.82, 0.92))
        g.tube([p, m, q], [0.3, 0.25, 0.05], lambda t, k_: bone if t > 0.62 else rockM, 6, 6, 0)
    shade(g, rockL, rockM, rockD)
    s.add(hide, g, 'Costela' + n)
for x in (-1, 1):
    g = Geo()
    plate(g, (x * 1.0, 6.75, 4.25), (x * 0.62, -1, -0.02), (x * 0.45, 0.25, 1), 2.6, 1.7, 0.45, armor, front=0.5, back=0.35, mid=0.45, seed=21)
    plate(g, (x * 0.95, 3.75, 4.0), (x * 0.3, 0.1, -1), (x * 0.5, -1, 0.3), 2.2, 1.4, 0.3, flanks, front=0.6, back=0.35, mid=0.45, seed=22)
    s.add(hide, g, 'Peito')

for i, (z, h, r) in enumerate(((3.2, 1.9, 0.36), (2.3, 2.3, 0.4), (1.3, 1.7, 0.34), (0.3, 1.4, 0.3), (-0.7, 1.4, 0.3), (-1.7, 1.8, 0.34), (-2.8, 2.3, 0.4), (-3.9, 2.0, 0.36))):
    p, _ = onTrunk(z, 90)
    g = Geo()
    horn(g, p - Vector((0, 0.2, 0)), (0, 1, -0.62), r, h, (gemA if i % 2 else gemC)[:3], white, 6)
    if i % 2 or z < -2 or z > 2:
        for x in (-1, 1): horn(g, p + Vector((x * 0.42, -0.25, -0.1)), (x * 0.5, 1, -0.7), r * 0.6, h * 0.58, gemB[:3], pink, 6)
    s.add(hide, g, bestTrunk(z))

skull = [
    (-0.6, [(0, 0.86), (0.5, 0.8), (0.95, 0.4), (1.0, -0.2), (0.7, -0.62), (0, -0.66)]),
    (0.3, [(0, 1.12), (0.58, 1.1), (1.24, 0.66), (1.4, -0.06), (1.04, -0.5), (0, -0.52)]),
    (1.1, [(0, 1.06), (0.52, 1.03), (1.16, 0.7), (1.16, 0.06), (1.0, -0.44), (0, -0.46)]),
    (1.75, [(0, 0.8), (0.36, 0.77), (0.76, 0.42), (0.86, 0.0), (0.85, -0.4), (0, -0.42)]),
    (2.5, [(0, 0.6), (0.28, 0.57), (0.54, 0.27), (0.62, -0.05), (0.66, -0.36), (0, -0.38)]),
    (3.2, [(0, 0.64), (0.29, 0.61), (0.52, 0.29), (0.56, -0.05), (0.57, -0.36), (0, -0.38)]),
    (3.8, [(0, 0.48), (0.21, 0.44), (0.39, 0.17), (0.42, -0.1), (0.39, -0.4), (0, -0.44)]),
    (4.2, [(0, 0.08), (0.1, 0.06), (0.18, -0.08), (0.19, -0.28), (0.13, -0.68), (0, -0.74)])]


def halfLoft(geo, stations, colors, at):
    rings = []
    for z, half in stations:
        ring = [Vector((x, y, z)) + at for x, y in half]
        ring += [Vector((-x, y, z)) + at for x, y in half[-2:0:-1]]
        rings.append(ring)
    count = len(stations[0][1])
    total = 2 * count - 2
    return geo.loft(rings, lambda i, k: colors[k if k < count - 1 else total - 1 - k], 0)


head = Geo()
halfLoft(head, skull, [rockL, rockM, rockD, rockM, deep], headAt)
def lipAt(stations, z, index=4):
    for (z0, h0), (z1, h1) in zip(stations, stations[1:]):
        if z0 <= z <= z1: return [lerp(a, b, (z - z0) / (z1 - z0)) for a, b in zip(h0[index], h1[index])]
    return stations[-1][1][index]


for x in (-1, 1):
    plate(head, headAt + Vector((x * 0.5, 0.62, 2.28)), (x * 0.4, 0.4, -1), (x * 0.62, 1, 0.42), 2.15, 0.86, 0.36, armor, front=0.28, back=0.8, mid=0.6, rough=0.02, seed=31)
    plate(head, headAt + Vector((x * 1.1, 0.08, 1.12)), (x * 0.42, -0.16, -1), (x, 0.2, 0.15), 1.75, 1.0, 0.3, armor, front=0.42, back=0.35, rough=0.03, seed=32)
    plate(head, headAt + Vector((x * 0.56, 0.14, 3.3)), (x * 0.22, 0.03, -1), (x, 0.45, 0.05), 1.85, 0.5, 0.15, flanks, front=0.35, back=0.35, rough=0.03, seed=33)
    plate(head, headAt + Vector((x * 0.95, -0.3, 0.75)), (x * 0.25, -0.1, -1), (x, -0.25, 0.0), 1.5, 0.66, 0.22, flanks, front=0.5, back=0.4, rough=0.03, seed=34)
    socket = [(0.7, 0.3, 2.16), (0.98, 0.6, 1.74), (1.22, 0.5, 1.12), (1.08, 0.1, 1.34), (0.86, 0.06, 1.88)]
    head.slab([headAt + side(p, x) + Vector((0, 0, 0.03)) for p in socket], (x * 0.9, 0.05, 0.42), 0.12, 'Black', 0.01)
    eye = [(0.77, 0.27, 2.06), (0.98, 0.5, 1.7), (1.16, 0.44, 1.26), (1.04, 0.2, 1.48), (0.89, 0.15, 1.84)]
    head.slab([headAt + side(p, x) + Vector((x * 0.07, 0, 0.06)) for p in eye], (x * 0.9, 0.05, 0.42), 0.12, pink, 0.01)
    iris = [(0.84, 0.28, 1.95), (0.98, 0.43, 1.7), (1.07, 0.38, 1.44), (0.98, 0.23, 1.62)]
    head.slab([headAt + side(p, x) + Vector((x * 0.12, 0, 0.09)) for p in iris], (x * 0.9, 0.05, 0.42), 0.1, white, 0.01)
    slit = [(0.93, 0.21, 1.78), (0.93, 0.33, 1.785), (0.97, 0.45, 1.71), (0.985, 0.33, 1.69), (0.97, 0.2, 1.72)]
    head.slab([headAt + side(p, x) + Vector((x * 0.13, 0, 0.1)) for p in slit], (x * 0.9, 0.05, 0.42), 0.1, 'Black', 0.004)
    nostril = [(0.31, 0.47, 3.66), (0.43, 0.3, 3.74), (0.49, 0.29, 3.42), (0.4, 0.46, 3.34)]
    head.slab([headAt + side(p, x) + Vector((x * -0.02, -0.02, 0)) for p in nostril], (x * 0.8, 0.7, 0.15), 0.07, 'Black', 0.01)
    plate(head, headAt + side((0.27, 0.5, 3.86), x), (x * 0.05, 0.14, -1), (x * 0.25, 1, 0.25), 1.0, 0.34, 0.2, plain, front=0.5, back=0.4, rough=0.02, seed=36)
plate(head, headAt + Vector((0, 0.62, 3.1)), (0, 0.08, -1), (0, 1, 0.1), 2.2, 0.62, 0.22, armor, front=0.45, back=0.4, rough=0.03, seed=35)
crown = Geo()
for x in (-1, 1):
    for p, d, r, l, shades, tip_, bow in (((1.0, 1.14, 0.75), (0.34, 0.42, -1), 0.32, 3.3, gemA[:3], white, (0.02, 0.1, 0)), ((0.6, 1.0, -0.1), (0.24, 0.55, -1), 0.44, 4.3, gemC[:3], white, (0.03, 0.12, 0)), ((1.14, 0.6, 0.05), (0.66, 0.16, -1), 0.36, 3.1, gemA[:3], white, (0, 0.08, 0)), ((1.28, 0.08, 0.05), (0.95, -0.14, -0.95), 0.27, 2.2, gemC[:3], white, (0, 0.05, -0.05)), ((1.08, -0.36, 0.2), (0.85, -0.5, -0.85), 0.2, 1.4, gemB[:3], pink, (0, 0, -0.1)), ((1.22, 0.88, 0.4), (0.8, 0.6, -0.8), 0.17, 1.3, gemB[:3], pink, (0, 0, -0.1))):
        horn(crown, headAt + side(p, x), side(d, x), r, l, shades, tip_, 6, side(bow, x), None, 0.8, 0.22, 0.6, 0.7)
    for p, z in (((1.0, 1.06, 0.9), 0.62), ((0.6, 0.96, 0.1), 0.74), ((1.14, 0.54, 0.2), 0.6), ((1.28, 0.04, 0.2), 0.48)): boulder(crown, headAt + side(p, x), (z, z * 0.8, z * 1.15), 70 + int(z * 10), plain, (0, x * 20, x * 20), 6, 0.06)
horn(crown, headAt + Vector((0, 1.02, 0.2)), (0, 0.85, -1), 0.3, 2.5, gemA[:3], white, 6, (0, 0.05, 0))
horn(crown, headAt + Vector((0, 1.0, 0.9)), (0, 1, -1), 0.19, 1.2, gemB[:3], pink, 6)
horn(crown, headAt + Vector((0, 0.72, 2.62)), (0, 1, -0.95), 0.14, 0.85, gemA[:3], white, 6)
horn(crown, headAt + Vector((0, 0.66, 3.2)), (0, 1, -0.6), 0.19, 1.35, gemC[:3], white, 6, (0, 0, -0.12))
for x in (-1, 1): horn(crown, headAt + Vector((x * 0.16, 0.62, 3.1)), (x * 0.5, 1, -0.7), 0.11, 0.62, gemB[:3], pink, 5)
head.put(crown)
for x in (-1, 1):
    for z, l in ((4.0, 0.5), (3.62, 0.86), (3.22, 0.42), (2.82, 0.6), (2.42, 0.38), (2.0, 0.5), (1.58, 0.32), (1.2, 0.28)):
        wide, low = lipAt(skull, z)
        head.fang(headAt + Vector((x * (wide - 0.13), low + 0.05, z)), (x * 0.05, -1, 0.06), 0.105, l, lambda t, k: purple if t < 0.3 else white, (0, 0, -0.1), 5, None, 4)
for k in range(5): gem(head, headAt + Vector((lerp(-0.5, 0.5, k / 4), -0.42, 0.9)), (0, -0.5, 1), 0.12, 0.5, gemB[:3], pink, 5)
s.add(hide, head, 'Cabeca')

jawAt = s.pivot('Mandibula')
jaw = Geo()
jawShape = [
    (-0.35, [(0, 0.1), (0.55, 0.12), (1.0, 0.1), (0.98, -0.36), (0.55, -0.5), (0, -0.52)]),
    (0.7, [(0, -0.02), (0.6, 0.0), (0.92, 0.04), (0.9, -0.44), (0.52, -0.66), (0, -0.7)]),
    (1.6, [(0, -0.06), (0.44, -0.04), (0.66, 0.0), (0.64, -0.36), (0.38, -0.54), (0, -0.58)]),
    (2.6, [(0, -0.06), (0.32, -0.04), (0.48, 0.0), (0.46, -0.32), (0.3, -0.48), (0, -0.52)]),
    (3.4, [(0, -0.02), (0.18, 0.0), (0.29, 0.05), (0.27, -0.34), (0.16, -0.56), (0, -0.6)])]
halfLoft(jaw, jawShape, [deep, purple, rockM, rockD, dusk], jawAt)
for x in (-1, 1):
    plate(jaw, jawAt + Vector((x * 0.42, -0.12, 3.1)), (x * 0.16, -0.02, -1), (x, -0.1, 0.0), 2.8, 0.62, 0.2, armor, front=0.4, back=0.6, rough=0.03, seed=41)
    for z, l in ((3.22, 0.78), (2.85, 0.4), (2.48, 0.56), (2.1, 0.36), (1.72, 0.46), (1.34, 0.3), (0.98, 0.26)):
        wide, low = lipAt(jawShape, z, 2)
        jaw.fang(jawAt + Vector((x * (wide - 0.12), low - 0.06, z)), (x * 0.04, 1, 0.06), 0.095, l, lambda t, k: purple if t < 0.3 else white, (0, 0, -0.08), 5, None, 4)
    horn(jaw, jawAt + Vector((x * 0.86, -0.36, 0.3)), (x * 0.7, -0.6, -0.9), 0.24, 1.6, gemA[:3], white, 6)
    horn(jaw, jawAt + Vector((x * 0.62, -0.48, 1.0)), (x * 0.5, -0.9, -0.7), 0.16, 1.0, gemB[:3], pink, 5)
    horn(jaw, jawAt + Vector((x * 0.24, -0.46, 2.7)), (x * 0.3, -1, -0.45), 0.13, 0.8, gemB[:3], pink, 5)
horn(jaw, jawAt + Vector((0, -0.52, 3.1)), (0, -1, -0.12), 0.18, 1.3, gemC[:3], white, 6)
horn(jaw, jawAt + Vector((0, -0.5, 2.0)), (0, -1, -0.5), 0.14, 0.85, gemA[:3], white, 6)
s.add(hide, jaw, 'Mandibula')

glass = 'Vidro'


def along(points):
    lengths = [0.0]
    for a, b in zip(points, points[1:]): lengths.append(lengths[-1] + (b - a).length)
    return [l / lengths[-1] for l in lengths]


def onPath(points, marks, t):
    t = min(1.0, max(0.0, t))
    for i in range(len(points) - 1):
        if t <= marks[i + 1] or i == len(points) - 2: return points[i].lerp(points[i + 1], (t - marks[i]) / max(1e-6, marks[i + 1] - marks[i]))


def pathWeight(names, marks, t, blend=0.07):
    t = min(1.0, max(0.0, t))
    for i, name in enumerate(names):
        if t > marks[i + 1] and i < len(names) - 1: continue
        if i > 0 and t < marks[i] + blend:
            k = 0.5 + 0.5 * (t - marks[i]) / blend
            return [(name, k), (names[i - 1], 1 - k)]
        if i < len(names) - 1 and t > marks[i + 1] - blend:
            k = 0.5 + 0.5 * (marks[i + 1] - t) / blend
            return [(name, k), (names[i + 1], 1 - k)]
        return [(name, 1.0)]


def clip(poly, point, normal):
    out = []
    for a, b in zip(poly, poly[1:] + poly[:1]):
        da, db = (a - point) @ normal, (b - point) @ normal
        if da <= 0: out.append(a)
        if da * db < 0: out.append(a + (b - a) * (da / (da - db)))
    return out


def shards(near, far, rowsOf, scale, seed, scallop=0.17, first=0.07, up=Vector((0, 1, 0)), tint=0.0, torn=0.05):
    pointsA, marksA, namesA = near
    pointsB, marksB, namesB = far
    pick = random.Random(seed)
    spots = []
    for v, count in rowsOf:
        for k in range(count): spots.append(np.array([((k + 0.5) / count + pick.uniform(-0.3, 0.3) / count) * scale[0], (v + pick.uniform(-0.05, 0.05)) * scale[1]]))
    last = rowsOf[-1][0]
    for i, spot in enumerate(spots):
        cell = [np.array(p, float) for p in ((0, first * scale[1]), (scale[0], first * scale[1]), (scale[0], scale[1]), (0, scale[1]))]
        for j, other in enumerate(spots):
            if i == j: continue
            cell = clip(cell, (spot + other) * 0.5, other - spot)
            if len(cell) < 3: break
        if len(cell) < 3: continue
        u, v = spot[0] / scale[0], spot[1] / scale[1]
        limit = 1 - scallop * math.sin(math.pi * min(1, max(0, u))) + pick.uniform(-torn, torn)
        if v > last - 0.12:
            point = np.array([spot[0] + pick.uniform(-0.12, 0.12) * scale[0], limit * scale[1]])
            for way in (1, -1):
                cell = clip(cell, point, np.array([way * pick.uniform(0.25, 1.15), 1.0]))
                if len(cell) < 3: break
            if len(cell) < 3: continue
        corners = []
        for q in cell:
            uu, vv = q[0] / scale[0], q[1] / scale[1]
            corners.append((onPath(pointsA, marksA, vv).lerp(onPath(pointsB, marksB, vv), uu), uu, vv))
        middle = sum((c[0] for c in corners), Vector()) / len(corners)
        size = sum((c[0] - middle).length for c in corners) / len(corners)
        if size < 0.12: continue
        n = Vector()
        for a, b in zip(corners, corners[1:] + corners[:1]): n += (a[0] - middle).cross(b[0] - middle)
        n.normalize()
        if n.dot(up) < 0: n = -n
        outer = [c[0] + (middle - c[0]).normalized() * min(0.07, size * 0.12) for c in corners]
        edge = min(0.17, size * 0.2)
        inner = [p + (middle - p).normalized() * edge for p in outer]
        thick = 0.05
        count = len(outer)
        lifted = pick.uniform(0.0, 0.05)
        vertices = [p + n * lifted for p in outer] + [p + n * (thick + lifted) for p in inner] + [p - n * (thick - lifted) for p in inner]
        faces, paint = [], []
        t = min(1.0, max(0.0, v + tint + pick.uniform(-0.2, 0.2)))
        shade_ = white if t < 0.12 else pink if t < 0.34 else violet if t < 0.6 else purple if pick.random() < 0.72 else blue
        lip = {white: white, pink: white, violet: pink, purple: violet, blue: violet}[shade_]
        order = list(range(count))
        faces.append([count + k for k in order])
        faces.append([2 * count + k for k in order[::-1]])
        paint += [shade_, shade_]
        for k in range(count):
            m = (k + 1) % count
            faces.append([k, m, count + m, count + k])
            faces.append([m, k, 2 * count + k, 2 * count + m])
            paint += [lip, lip]
        a, b, c = vertices[count], vertices[count + 1], vertices[count + 2]
        if (b - a).cross(c - a).dot(n) < 0: faces = [f[::-1] for f in faces]
        g = Geo()
        g.mesh(vertices, faces, paint, 0)
        flat = [(uu, vv) for _, uu, vv in corners]
        middleFlat = (sum(f[0] for f in flat) / count, sum(f[1] for f in flat) / count)

        def weigh(p, flat=flat, places=[c[0] for c in corners], stiff=0.45, middleFlat=middleFlat):
            best = min(range(len(places)), key=lambda k: (places[k] - p).length)
            uu, vv = lerp(flat[best][0], middleFlat[0], stiff), lerp(flat[best][1], middleFlat[1], stiff)
            uu = min(1.0, max(0.0, uu))
            total = {}
            for name, w in pathWeight(namesA, marksA, vv): total[name] = total.get(name, 0) + w * (1 - uu)
            for name, w in pathWeight(namesB, marksB, vv): total[name] = total.get(name, 0) + w * uu
            return list(total.items())
        s.add(glass, g, weigh)


for n, x in sides.items():
    a, b, w = (side(wing[k], x) for k in 'SCW')
    g = limb([a + Vector((-x * 0.4, -0.3, 0.0)), a.lerp(b, 0.3) + Vector((0, 0.08, 0)), a.lerp(b, 0.8), b], [0.78, 0.68, 0.5, 0.52], sides_=8)
    plate(g, a + Vector((x * 0.1, 0.45, 0.15)), b - a, (0, 1, 0.15), 3.0, 1.25, 0.3, armor, back=0.35, mid=0.4)
    plate(g, a + Vector((x * 0.2, 0.1, 0.55)), b - a, (0, 0.2, 1), 2.8, 0.95, 0.24, flanks, back=0.35, mid=0.4)
    s.add(hide, g, 'Asa' + n)
    g = limb([b, b.lerp(w, 0.25) + Vector((0, 0.05, 0)), b.lerp(w, 0.8), w], [0.52, 0.5, 0.36, 0.42], sides_=8)
    plate(g, b + Vector((x * 0.05, 0.4, 0.05)), w - b, (0, 1, 0.1), 4.1, 0.95, 0.26, armor, back=0.35, mid=0.35)
    plate(g, b + Vector((x * 0.1, 0.05, 0.42)), w - b, (-x * 0.35, 0.15, 1), 3.9, 0.7, 0.2, flanks, back=0.35, mid=0.35)
    cluster(g, b + Vector((-x * 0.05, 0.3, -0.1)), (-x * 0.35, 1, -0.4), 4, 0.3, 0.26, 1.5, [gemA[:3], gemB[:3]], 0.6, 23 + x)
    s.add(hide, g, 'AsaAnte' + n)
    g = Geo()
    boulder(g, w, (1.1, 0.9, 1.1), 81 + x, plain, (0, 0, 0), 8, 0.12)
    g.fang(w + Vector((-x * 0.05, 0.15, 0.4)), (-x * 0.25, 0.35, 1), 0.3, 2.1, violet, (-x * 0.2, -0.75, -0.2), 6, white, 5)
    cluster(g, w + Vector((x * 0.05, 0.3, 0.05)), (x * 0.1, 1, 0.1), 4, 0.3, 0.24, 1.35, [gemA[:3], gemC[:3]], 0.7, 27 + x)
    s.add(hide, g, 'AsaPunho' + n)
    paths = {}
    for k, joints in rays.items():
        points = [w] + [side(p, x) for p in joints]
        marks = along(points)
        names = ['Dedo%d%s%s' % (k, part, n) for part in 'abc']
        paths[k] = (points, marks, names)
        for i, (p, q) in enumerate(zip(points, points[1:])):
            r0, r1 = ((0.3, 0.2), (0.19, 0.12), (0.12, 0.02))[i]
            if k == 1: r0, r1 = r0 * 1.25, r1 * 1.25
            g = Geo()
            g.tube([p, p.lerp(q, 0.12), p.lerp(q, 0.6), q], [r0 * 1.15, r0 * 0.92, lerp(r0, r1, 0.55), r1], rockM, 6, 0, 0)
            shade(g, rockL, rockM, rockD)
            if i < 2:
                way = (q - p).normalized()
                gem(g, q - way * 0.25 + Vector((0, r1 * 0.4, 0)), way + Vector((0, 0.75, 0.35)), r1 * 0.95, 1.15 - 0.25 * i, gemA[:3], white, 5)
                gem(g, q - way * 0.55 + Vector((0, r1 * 0.3, 0)), way + Vector((0, 0.9, -0.2)), r1 * 0.6, 0.65 - 0.15 * i, gemB[:3], pink, 5)
            else: gem(g, q - (q - p).normalized() * 0.35, q - p, 0.12, 1.1, gemA[:3], white, 5)
            s.add(hide, g, names[i])
    flank = [w, b, a + Vector((x * 0.15, -0.15, -0.75)), side((1.75, 6.95, -1.6), x), side((1.75, 6.75, -4.2), x)]
    flankMarks = along(flank)
    flankNames = ['AsaAnte' + n, 'Asa' + n, 'Corpo', 'Quadril']
    rowsOf = [(0.17, 2), (0.4, 3), (0.64, 4), (0.88, 4)]
    shards(paths[1], paths[2], rowsOf, (7.6, 9.2), 5 + x)
    shards(paths[2], paths[3], rowsOf, (7.6, 9.2), 15 + x)
    shards(paths[3], paths[4], rowsOf, (7.2, 9.2), 25 + x)
    shards(paths[4], (flank, flankMarks, flankNames), [(0.14, 1), (0.3, 3), (0.5, 4), (0.71, 5), (0.91, 5)], (9.0, 10.5), 35 + x, 0.2)
    lead = ([a + Vector((x * 0.3, 0.1, 0.5)), w + Vector((-x * 0.4, 0, 0.35))], [0.0, 1.0], ['Asa' + n])
    trail = ([a + Vector((x * 0.3, 0, 0.3)), b + Vector((0, 0, 0.4)), w + Vector((-x * 0.4, 0, 0.2))], along([a, b, w]), ['Asa' + n, 'AsaAnte' + n])
    front_ = ([a + Vector((x * 0.2, 0.05, 1.0)), a.lerp(w, 0.45) + Vector((0, 0, 0.75)), w + Vector((-x * 0.3, 0, 0.35))], [0, 0.45, 1.0], ['Asa' + n, 'AsaAnte' + n])
    shards(front_, trail, [(0.12, 1), (0.3, 1), (0.48, 1), (0.66, 1), (0.84, 1)], (1.6, 7.6), 45 + x, 0.0, 0.03, tint=0.2)


def stand(crouch=0.55, neckGoal=(0, 9.1, 9.6), look=(0, -0.14, 1), jaw=7, wings='dobrada', tail=None, body=(0, 0, 0), chest=(0, 0, 0), hips=(0, 0, 0), feet=None, lift=0.0, ribs=0, legs=True, paws=(0, 0, 0)):
    r = Rig(s)
    r.put('Corpo', spin(body), Vector((0, 6.0 - crouch + lift, 0)))
    r.bend('Peito', chest)
    r.bend('Quadril', hips)
    for n, x in sides.items(): r.bend('Costela' + n, (0, x * ribs, 0))
    base = r.at('Peito', s.pivot('Pescoco0'))
    chestR = r.world['Peito'][0]
    goal, look = vec(neckGoal) + Vector((0, lift, 0)), vec(look).normalized()
    t0 = chestR @ Vector((0, 0.55, 1)).normalized()
    length = neckStep * neckCount
    size = length
    for _ in range(24):
        pts = []
        for i in range(41):
            t = i / 40
            h00, h10, h01, h11 = 2 * t ** 3 - 3 * t ** 2 + 1, t ** 3 - 2 * t ** 2 + t, -2 * t ** 3 + 3 * t ** 2, t ** 3 - t ** 2
            pts.append(base * h00 + t0 * size * h10 + goal * h01 + look * size * h11)
        total = sum((q - p).length for p, q in zip(pts, pts[1:]))
        size *= (length / total) ** 1.5
    marks = [0.0]
    for p, q in zip(pts, pts[1:]): marks.append(marks[-1] + (q - p).length)
    joints = []
    for i in range(neckCount + 1):
        d = marks[-1] * i / neckCount
        k = min(max(int(np.searchsorted(marks, d, side='right')) - 1, 0), len(pts) - 2)
        joints.append(pts[k].lerp(pts[k + 1], (d - marks[k]) / max(1e-6, marks[k + 1] - marks[k])))
    up = chestR @ Vector((0, 1, 0))
    for i in range(neckCount):
        way = (joints[i + 1] - joints[i]).normalized()
        up = (up - way * up.dot(way)).normalized()
        r.world['Pescoco%d' % i] = (frame(way, up), joints[i])
    r.world['Cabeca'] = (frame(look), joints[-1])
    r.bend('Mandibula', (jaw, 0, 0))
    curve_ = tail or [(-12, 6)] * 2 + [(-7, 8)] * 3 + [(3, 9)] * 3 + [(9, 7)] * 4
    for i in range(tailCount): r.bend('Cauda%d' % i, (curve_[i][0], curve_[i][1], 0))
    spots = feet or {'GarraE': (-2.85, 0.42, 3.6), 'GarraD': (2.95, 0.42, 2.5), 'PeE': (-2.75, 0.42, -3.9), 'PeD': (2.7, 0.42, -2.7)}
    for n, x in sides.items():
        for upper, lower, end, toes, chain, knee, owner in (('Braco', 'Antebraco', 'Mao', 'Garra', front, (x * 0.35, 0.1, -1), 'Peito'), ('Coxa', 'Canela', 'Jarrete', 'Pe', hind, (x * 0.4, 0.2, 1), 'Quadril')):
            if not legs:
                bent = {'Braco': (38, 0, x * 8), 'Antebraco': (-62, 0, 0), 'Mao': (40, 0, 0), 'Garra': (35, 0, 0), 'Coxa': (52, 0, x * 6), 'Canela': (28, 0, 0), 'Jarrete': (-10, 0, 0), 'Pe': (40, 0, 0)}
                for name in (upper, lower, end, toes): r.bend(name + n, bent[name])
                continue
            foot = vec(spots[toes + n])
            ankle = foot + (side(chain[end], x) - side(chain[toes], x))
            got = r.reach(upper + n, lower + n, end + n, ankle, knee)
            r.world[end + n] = (frame(foot - got, (0, 1, 0.2)) @ frame(side(chain[toes], x) - side(chain[end], x), (0, 1, 0.2)).transposed(), got)
            r.world[toes + n] = (spin(paws), foot)
        wingPose(r, n, x, wingPoses[wings] if isinstance(wings, str) else wings)
    return r


wingPoses = {
    'aberta': {'arm': (3.2, 0.9, -1.1), 'fore': (4.2, 0.9, 1.8), 'up': (0, 1, 0), 'f1': (3.4, 0.35, -0.2), 'f2': (2.7, 0.1, -2.8), 'f3': (1.4, -0.1, -4.2), 'f4': (-0.3, -0.25, -4.4), 'flex': (5, 7), 'curl': (0, 0)},
    'dobrada': {'arm': (1.3, 1.3, -2.7), 'fore': (0.55, 0.15, 4.5), 'up': (1, 0.55, 0.0), 'f1': (0.02, -1.5, -3.4), 'f2': (0.0, -1.12, -3.5), 'f3': (-0.03, -0.78, -3.6), 'f4': (-0.06, -0.46, -3.6), 'flex': (7, 9), 'curl': (-6, -14)},
    'armada': {'arm': (2.4, 2.4, -0.2), 'fore': (3.1, 3.3, 0.9), 'up': (-0.55, 0.65, -0.75), 'f1': (2.6, 2.4, 0.2), 'f2': (3.4, 0.4, -0.3), 'f3': (2.9, -1.6, -0.6), 'f4': (1.5, -3.0, -0.9), 'flex': (-8, -10), 'curl': (0, 0)},
    'alta': {'arm': (2.3, 2.7, -0.9), 'fore': (3.4, 3.0, 1.3), 'up': (-0.7, 0.75, -0.1), 'f1': (2.3, 2.7, -0.3), 'f2': (1.9, 1.7, -2.4), 'f3': (1.0, 0.7, -3.9), 'f4': (-0.1, -0.2, -4.4), 'flex': (-4, -6), 'curl': (0, 0)},
    'baixa': {'arm': (3.0, -0.8, -0.6), 'fore': (3.9, -1.8, 1.6), 'up': (0.45, 0.9, 0.15), 'f1': (2.9, -2.0, 0.2), 'f2': (2.3, -1.7, -2.6), 'f3': (1.2, -1.1, -4.1), 'f4': (-0.2, -0.6, -4.4), 'flex': (12, 16), 'curl': (0, 0)}}


def wingPose(r, n, x, pose):
    s_ = r.skin
    pr, pp = r.world['Peito']
    up = pr @ side(pose['up'], x)
    at = pp + pr @ (s_.pivot('Asa' + n) - s_.pivot('Peito'))
    for name, following, way in (('Asa', 'AsaAnte', 'arm'), ('AsaAnte', 'AsaPunho', 'fore')):
        rest = s_.pivot(following + n) - s_.pivot(name + n)
        now = pr @ side(pose[way], x)
        r.world[name + n] = (frame(now, up) @ frame(rest, (0, 1, 0)).transposed(), at)
        at = at + r.world[name + n][0] @ rest
    r.world['AsaPunho' + n] = (r.world['AsaAnte' + n][0], at)
    for k in (1, 2, 3, 4):
        rest = s_.pivot('Dedo%db%s' % (k, n)) - s_.pivot('Dedo%da%s' % (k, n))
        now = pr @ side(pose['f%d' % k], x)
        turn_ = frame(now, up) @ frame(rest, (0, 1, 0)).transposed()
        r.world['Dedo%da%s' % (k, n)] = (turn_, at)
        axis = Vector((0, 1, 0)).cross(rest).normalized()
        for part, bow, hook in (('b', pose['flex'][0], pose['curl'][0]), ('c', pose['flex'][1], pose['curl'][1])):
            turn_ = turn_ @ Matrix.Rotation(math.radians(bow), 3, axis) @ Matrix.Rotation(math.radians(hook * x), 3, 'Y')
            r.put('Dedo%d%s%s' % (k, part, n), turn_)


def wall(seed, width=3.4, tall=3.1):
    g = Geo()
    pick = random.Random(seed)
    for k in range(7):
        x = lerp(-width * 0.46, width * 0.46, k / 6)
        high = tall * (1.0 - 0.32 * abs(k - 3) / 3) * pick.uniform(0.82, 1.12)
        lean = Vector((x * 0.16 + pick.uniform(-0.1, 0.1), 1, pick.uniform(-0.16, 0.16)))
        horn(g, (x, -0.35, pick.uniform(-0.18, 0.18)), lean, pick.uniform(0.42, 0.56), high + 0.35, (gemA, gemC, gemB)[(k + seed) % 3][:3], white if k % 2 else pink, 6, (0, 0, 0), None, 0.85, 0.3, 0.68, 0.8)
    for k in range(9):
        x, z = pick.uniform(-width * 0.5, width * 0.5), (1 if k % 2 else -1) * pick.uniform(0.42, 0.72)
        horn(g, (x, -0.2, z), (x * 0.22, 1, z * 0.85), pick.uniform(0.18, 0.3), pick.uniform(0.9, 1.7), (gemB, gemA, gemC)[k % 3][:3], (white, pink)[k % 2], 5)
    for k in range(8):
        a = k * 2 * math.pi / 8 + 0.3
        boulder(g, (math.cos(a) * width * 0.48, 0.05, math.sin(a) * 0.8), (pick.uniform(0.8, 1.3), pick.uniform(0.5, 0.85), pick.uniform(0.7, 1.0)), seed * 20 + k, plain, (pick.uniform(-12, 12), pick.uniform(0, 180), pick.uniform(-12, 12)), 6, 0)
    return g


for k in range(3): s.prop('Parede%d' % k, wall(k + 1))
sprout = Geo()
cluster(sprout, (0, -0.25, 0), (0.06, 1, 0.04), 7, 0.46, 0.42, 2.6, [gemA[:3], gemC[:3], gemB[:3]], 0.62, 4)
for k in range(7):
    a = k * 2 * math.pi / 7
    boulder(sprout, (math.cos(a) * 0.95, 0.06, math.sin(a) * 0.95), (0.8, 0.5, 0.7), 210 + k, plain, (8, -math.degrees(a), 0), 6, 0)
s.prop('Broto', sprout)

spire = Geo()
horn(spire, (0, -1.2, 0), (0.02, 1, 0.015), 2.75, 23.6, [purple, violet, purple, pink], white, 8, (0, 0, 0), 0.2, 0.92, 0.3, 0.66, 0.84)
for k, (a, l, r, o) in enumerate(((0.3, 15.5, 1.35, 0.1), (1.35, 11.5, 1.2, 0.16), (2.3, 13.6, 1.3, 0.11), (3.35, 9.4, 1.15, 0.2), (4.2, 12.6, 1.25, 0.13), (5.4, 10.2, 1.15, 0.18))):
    out = Vector((math.cos(a), 0, math.sin(a)))
    horn(spire, out * 1.75 + Vector((0, -1.0, 0)), out * o + Vector((0, 1, 0)), r, l, (gemA, gemC, gemB)[k % 3][:3], white if k % 2 else pink, 7, (0, 0, 0), None, 0.9, 0.28, 0.7, 0.82)
for k in range(14):
    a = k * 2 * math.pi / 14 + 0.2
    out = Vector((math.cos(a), 0, math.sin(a)))
    horn(spire, out * (3.3 + 0.5 * (k % 2)) + Vector((0, -0.6, 0)), out * 0.55 + Vector((0, 1, 0)), 0.5 + 0.14 * (k % 3), 2.6 + 1.3 * ((k * 5) % 3), (gemB, gemA, gemC)[k % 3][:3], (white, pink)[k % 2], 6)
for k in range(16):
    a = k * 2 * math.pi / 16
    boulder(spire, (math.cos(a) * 4.5, 0.15, math.sin(a) * 4.5), (2.1, 1.5 + 0.5 * (k % 3), 1.8), 230 + k, plain, (10, -math.degrees(a) + 90, 0), 8, 0.12)
for k, (r, y, color) in enumerate(((3.85, 0.5, bone), (3.6, 0.62, pale), (3.36, 0.6, dusk))): spire.ring((0, y, 0), (0, 1, 0), r, 0.24, color, 24, 5, 0)
s.prop('Obelisco', spire)

fall = Geo()
pick = random.Random(12)
rings = []
for k, (y, r) in enumerate(((3.6, 1.5), (2.9, 1.16), (2.3, 1.22), (1.5, 0.86), (0.7, 0.9), (0.0, 0.58), (-0.7, 0.52), (-1.3, 0.3))):
    drift = Vector((pick.uniform(-0.08, 0.08), 0, pick.uniform(-0.08, 0.08)))
    rings.append([Vector((math.cos(m * math.pi / 4 + 0.12 * k) * r * pick.uniform(0.82, 1.14), y + pick.uniform(-0.16, 0.16), math.sin(m * math.pi / 4 + 0.12 * k) * r * pick.uniform(0.82, 1.14))) + drift for m in range(8)])
fall.loft(rings, rockM, 0)
shade(fall, rockL, rockM, rockD)
for k in range(5):
    a = k * 2 * math.pi / 5 + 0.4
    out = Vector((math.cos(a), 0, math.sin(a)))
    horn(fall, out * 0.42 + Vector((0, 1.2 - 0.3 * k, 0)), out * 0.42 + Vector((0, -1, 0)), 0.24, 1.5, gemB[:3], pink, 5)
horn(fall, (0, -0.7, 0), (0, -1, 0), 0.52, 3.2, gemA[:3], white, 6, (0, 0, 0), 0.3, 0.9, 0.2, 0.62, 0.7)
s.prop('Estalactite', fall)

for k in range(3):
    shard = Geo()
    outline = [[(-0.42, -0.5), (0.3, -0.62), (0.5, 0.1), (0.05, 0.85), (-0.35, 0.3)], [(-0.3, -0.7), (0.36, -0.4), (0.22, 0.75), (-0.2, 0.5)], [(-0.5, -0.2), (0.1, -0.6), (0.55, -0.15), (0.1, 0.6)]][k]
    outer = [Vector((x, 0, z)) for x, z in outline]
    inner = [p * 0.72 for p in outer]
    count = len(outer)
    vertices = outer + [p + Vector((0, 0.06, 0)) for p in inner] + [p - Vector((0, 0.06, 0)) for p in inner]
    faces, paint = [[count + i for i in range(count)], [2 * count + i for i in range(count)][::-1]], [violet, purple]
    for i in range(count):
        m = (i + 1) % count
        faces += [[i, m, count + m, count + i], [m, i, 2 * count + i, 2 * count + m]]
        paint += [pink, white]
    shard.mesh(vertices, faces, paint, 0)
    s.prop('Caco%d' % k, shard)

chunk = Geo()
boulder(chunk, (0, 0, -0.12), (1.0, 0.8, 0.6), 301, plain, (0, 0, 0), 7, 0.08)
for k, (x, y) in enumerate(((0, 0), (0.24, 0.16), (-0.24, 0.12), (0.06, -0.24), (-0.18, -0.2))): horn(chunk, (x, y, 0.1), (x * 1.4, y * 1.4, 1), 0.13, 0.5, gemB[:3], white if k % 2 else pink, 5)
s.prop('Pedaco', chunk)

def valentine(scale, z, count=22, jitter=0.0, seed=3):
    pick = random.Random(seed)
    ring = []
    for k in range(count):
        a = k * 2 * math.pi / count + 0.0001
        x = 16 * math.sin(a) ** 3
        y = 13 * math.cos(a) - 5 * math.cos(2 * a) - 2 * math.cos(3 * a) - math.cos(4 * a)
        wide = scale * (1 + pick.uniform(-jitter, jitter))
        ring.append(Vector((x / 16 * 0.27 * wide, 0.29 + (y + 2.5) / 14.5 * 0.255 * wide, z + pick.uniform(-jitter, jitter) * 0.12)))
    return ring


scar = Geo()
pick = random.Random(61)
for row in (-1, 1):
    z = -4.4
    while z < 4.4:
        size = pick.uniform(0.7, 1.35)
        x = row * pick.uniform(1.35, 1.75)
        boulder(scar, (x, 0.02, z), (size, size * pick.uniform(0.55, 0.85), size * pick.uniform(0.9, 1.4)), int(1000 + z * 10 + row), plain, (pick.uniform(-18, 18), pick.uniform(0, 180), row * pick.uniform(-26, -6)), 6, 0)
        z += size * pick.uniform(0.62, 0.9)
    for k in range(7):
        z = pick.uniform(-4.2, 4.2)
        horn(scar, (row * pick.uniform(0.95, 1.5), -0.15, z), (row * 0.7, 1, pick.uniform(-0.4, 0.4)), pick.uniform(0.1, 0.17), pick.uniform(0.5, 1.05), (gemA, gemB, gemC)[k % 3][:3], (white, pink)[k % 2], 5)
for k in range(9):
    z0 = -4.5 + k
    ring = [Vector((x + pick.uniform(-0.12, 0.12), y, z)) for x, y, z in ((-1.25, 0.24, z0), (-0.5, 0.08, z0 + 0.1), (0.5, 0.08, z0), (1.25, 0.24, z0 + 0.1))]
    following = [Vector((x + pick.uniform(-0.12, 0.12), y, z)) for x, y, z in ((-1.25, 0.24, z0 + 1.06), (-0.5, 0.08, z0 + 1.06), (0.5, 0.08, z0 + 1.06), (1.25, 0.24, z0 + 1.06))]
    for m in range(3): scar.mesh([ring[m], ring[m + 1], following[m + 1], following[m]], [(0, 3, 2, 1)], (rockD, deep, rockD)[m], 0)
s.prop('Sulco', scar)

relic = Geo()
husk = Geo()
husk.loft([valentine(0.3, -0.19), valentine(0.66, -0.165, 22, 0.05, 1), valentine(0.92, -0.09, 22, 0.05, 2), valentine(1.03, 0.0, 22, 0.05, 3), valentine(1.0, 0.055, 22, 0.02, 4)], rockM, 0, True, (True, False))
relic.put(shade(husk, rockL, rockM, rockD, 0.35, -0.35))
relic.loft([valentine(1.0, 0.055, 22, 0.02, 4), valentine(0.93, 0.075), valentine(0.85, 0.078), valentine(0.77, 0.074), valentine(0.69, 0.066), valentine(0.62, 0.05), valentine(0.52, -0.03), valentine(0.2, -0.06)], lambda i, k: (rockL, bone, pale, dusk, purple, deep, purple)[min(i, 6)], 0, True, (False, True))
for k in range(22):
    p = valentine(0.6, 0.03)[k]
    inward = (Vector((0, 0.27, 0)) - Vector((p.x, p.y, 0))).normalized()
    horn(relic, p, inward * 0.75 + Vector((0, 0, 0.8 + 0.3 * (k % 2))), 0.024 + 0.004 * (k % 3), 0.085 + 0.022 * ((k * 7) % 3), (gemB if k % 2 else gemA)[:3], pink if k % 2 else white, 5)
for d, r, l in (((0, 1, 0.9), 0.036, 0.13), ((0.9, 0.5, 0.9), 0.034, 0.12), ((-0.9, 0.5, 0.9), 0.034, 0.12), ((0.45, -0.9, 0.9), 0.032, 0.12), ((-0.45, -0.9, 0.9), 0.03, 0.11), ((0.06, 0.05, 1), 0.042, 0.15)): horn(relic, (0, 0.27, -0.02), d, r, l, [white, pink, white], white, 6)
for p, d, r, l in (((-0.15, 0.5, -0.04), (-0.35, 1, -0.15), 0.034, 0.17), ((0.13, 0.52, -0.03), (0.3, 1, -0.05), 0.04, 0.22), ((0.2, 0.46, -0.08), (0.8, 1, -0.3), 0.028, 0.12), ((0.02, 0.43, -0.09), (0.0, 1, -0.5), 0.03, 0.14), ((-0.25, 0.36, -0.06), (-1, 0.25, -0.2), 0.026, 0.11), ((0.13, 0.16, -0.06), (1, -0.5, -0.2), 0.024, 0.1)): horn(relic, p, d, r, l, gemA[:3], white, 5)
s.prop('Reliquia', relic)

for k in range(3):
    nail = Geo()
    pick = random.Random(90 + k)
    horn(nail, (0, -0.05, 0), (0.05, 1, 0.03), 0.07, 0.42, (gemA, gemC, gemB)[k][:3], white, 6)
    for m in range(3):
        a = m * 2.1 + k
        out = Vector((math.cos(a), 0, math.sin(a)))
        horn(nail, out * 0.05 + Vector((0, -0.04, 0)), out * 0.7 + Vector((0, 1, 0)), 0.042, pick.uniform(0.17, 0.28), (gemB, gemA, gemC)[(k + m) % 3][:3], pink if m % 2 else white, 5)
    s.prop('Cravo%d' % k, nail)


print('MODELO')
s.build()
for m in s.objects[glass].data.materials: m['vidro'] = True
task = argument('fotos')
if 'exporta' in sys.argv: s.export()
dark = 'escuro' in sys.argv
light = [((0, 5.2, 7.5), 900, (1.0, 0.45, 0.85)), ((0, 9, 3), 500, (0.7, 0.45, 1.0))] if dark else []
if 'rapido' not in sys.argv:
    r = stand()
    s.pose(r.world)
    if task in ('fotos', 'parado'): shoot(s, 'parado', [orbit((0, 5.6, 0.5), 27, a, h, 52) for a, h in ((28, 7), (90, 7), (152, 11), (0, 5))], dark, man=(6, 0, 9), lamps=light)
    if task in ('fotos', 'parado'): shoot(s, 'jogador', [((3.5, 1.7, 21), (0, 6.8, 3), 72)], dark, man=(-4, 0, 15), lamps=light)
    if task in ('fotos', 'rosto'): shoot(s, 'rosto', [((5.2, 10.6, 16.5), (0.2, 10.6, 9.6), 42), ((10.5, 10.4, 10.4), (0, 10.4, 9.4), 40), ((0, 9.4, 18), (0, 10.4, 9), 40), ((3, 3.8, 11), (0, 5.2, 4), 50)], dark, man=None, lamps=light)
    r = stand(crouch=-0.6, neckGoal=(0, 12.8, 6.8), look=(0, -0.3, 1), jaw=32, wings='armada', chest=(-16, 0, 0), ribs=55)
    s.pose(r.world)
    if task in ('fotos', 'asas'): shoot(s, 'asas', [((5, 1.8, 25), (0, 9, 0), 72), orbit((0, 8, 0), 34, 60, 14, 52)], dark, man=(5, 0, 14), lamps=light)
    r = stand(lift=13, crouch=0, neckGoal=(0, 7.6, 12.0), look=(0, -0.15, 1), jaw=10, wings='aberta', body=(4, 0, 0), legs=False, tail=[(2, 2)] * 6 + [(-3, 3)] * 6)
    s.pose(r.world)
    if task in ('fotos', 'voo'): shoot(s, 'voo', [((9, 1.8, 24), (0, 18, 0), 75), ((20, 26, 26), (0, 18, 0), 50)], dark, man=(9, 0, 18), lamps=[((0, 17, 8), 900, (1.0, 0.45, 0.85))] if dark else [])
    if task in ('fotos', 'pecas'):
        for obj in s.objects.values(): obj.hide_render = True
        spots = {'Parede0': (-9, 0, 0), 'Parede1': (-5.4, 0, 0), 'Parede2': (-1.8, 0, 0), 'Broto': (2.2, 0, 0), 'Estalactite': (6, 4.2, 0), 'Caco0': (9, 1, 0), 'Caco1': (10.4, 1, 0), 'Caco2': (11.6, 1, 0), 'Pedaco': (13, 0.6, 0), 'Sulco': (2, 0, 6)}
        shown = []
        for name, p in spots.items():
            obj, _ = s.shape('foto' + name, [(s.props[name], None)], [])
            obj.location = (-p[0], -p[2], p[1])
            shown.append(obj)
        shoot(s, 'pecas', [((2, 3.2, 17), (2, 1.8, 0), 62)], dark, man=(4, 0, 1))
        for obj in shown: obj.hide_render = True
        obj, _ = s.shape('fotoObelisco', [(s.props['Obelisco'], None)], [])
        shoot(s, 'obelisco', [((6, 2, 26), (0, 10, 0), 62)], dark, size=(600, 700), man=(5, 0, 9))
        obj.hide_render = True
        obj, _ = s.shape('fotoReliquia', [(s.props['Reliquia'], None)], [])
        shoot(s, 'reliquia', [((0.35, 0.5, 1.3), (0, 0.3, 0), 36), ((-1.0, 0.7, 0.9), (0, 0.3, 0), 36)], dark, size=(600, 600), man=None)
