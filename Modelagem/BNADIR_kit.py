from BDESERTO_anima import *
import BDESERTO_kit
import DEADZONE_mortos as M

BDESERTO_kit.rascunho = os.path.join(root, 'shots', 'b')
crosta, vivo, fundo, meio, alvo = 'NadirCrust', 'NadirRed', 'NadirRedDark', 'CastleBanner', 'CharTongue'
glowing.add('CharTongue')
cinza, cinzaEscura = 'StoneDust', 'Gravel'
casca = ('BasaltDark', 'NadirCrust', 'Black')
azul, azulEscuro, faixa = 'DeepSkinDark', 'VisorGlass', 'Hazard'


def perto(axis, angle, turn):
    a = unit(vec(*axis))
    side = np.cross(a, (0.31, 1, 0.17))
    side = unit(side if np.linalg.norm(side) > 1e-3 else np.cross(a, (1, 0, 0)))
    up = np.cross(side, a)
    t, w = math.radians(angle), math.radians(turn)
    return unit(a * math.cos(t) + (side * math.cos(w) + up * math.sin(w)) * math.sin(t))


def gema(pile, glow, base, tip, radius, bone, seed=0, sides=6, waist=0.62, foot=0.72, shine=2, tones=(fundo, meio, 'HullRed'), hot=vivo, spark=True):
    base, tip = vec(*base), vec(*tip)
    random = sorte.Random(seed * 31 + 7)
    frame = facing(tip - base, (0.31, 1, 0.17))
    size = np.linalg.norm(tip - base)
    turn = random.uniform(0, 1)
    low, high = [], []
    for s in range(sides):
        a = (s + turn + random.uniform(-0.14, 0.14)) * math.tau / sides
        w = random.uniform(0.86, 1.12)
        low.append(base + frame @ vec(math.cos(a) * radius * foot * w, math.sin(a) * radius * foot * w, 0))
        high.append(base + frame @ vec(math.cos(a) * radius * w, math.sin(a) * radius * w, size * (waist + random.uniform(-0.12, 0.12))))
    lean = frame @ vec(random.uniform(-0.3, 0.3) * radius, random.uniform(-0.3, 0.3) * radius, 0)
    point = tip + lean
    first = random.randrange(sides)
    bright = {(first + k * (sides // max(1, shine)) + (1 if k % 2 else 0)) % sides for k in range(shine)} if glow is not None else set()
    for s in range(sides):
        n = (s + 1) % sides
        spots, faces = [low[s], low[n], high[n], high[s], point], [(0, 1, 2), (0, 2, 3), (3, 2, 4)]
        middle = sum(spots) / 5 - (base + (tip - base) * 0.5)
        normal = np.cross(spots[1] - spots[0], spots[2] - spots[0])
        if normal @ middle < 0: faces = [f[::-1] for f in faces]
        if s in bright:
            glow.raw(spots, faces, hot, bone)
            if spark and s == first: glow.colors[-1] = alvo
        else: pile.raw(spots, faces, tones[(s + seed) % len(tones)], bone)
    return pile


def pedrinhas(pile, spot, normal, reach, size, bone, seed, count=5, tones=casca, flat=0.55):
    random = sorte.Random(seed * 17 + 3)
    f = facing(normal, (0.13, 1, 0.21))
    for i in range(count):
        a = math.tau * (i + random.uniform(-0.25, 0.25)) / count
        r = reach * random.uniform(0.75, 1.1)
        c = vec(*spot) + f @ vec(math.cos(a) * r, math.sin(a) * r, 0)
        w = size * random.uniform(0.75, 1.25)
        pile.rock(c, (w, w * random.uniform(0.75, 1.1), w * flat), seed * 13 + i, bone, tones, 9, f @ euler(random.uniform(-18, 18), random.uniform(-18, 18), random.uniform(0, 360)))
    return pile


def cacho(pile, glow, spot, normal, size, bone, seed=1, count=6, thick=0.2, spread=(24, 62), lean=(0, 0, 0), crust=5, short=(0.38, 0.78), shine=2):
    random = sorte.Random(seed * 101 + 5)
    n = unit(vec(*normal) + vec(*lean) * 0.6)
    spot = vec(*spot)
    root_ = spot - unit(vec(*normal)) * size * 0.1
    gema(pile, glow, root_, spot + n * size, size * thick, bone, seed, 6, 0.6, 0.78, shine)
    for i in range(count - 1):
        d = perto(n, random.uniform(*spread), 360 * (i + random.uniform(-0.3, 0.3)) / max(1, count - 1))
        d = unit(d + vec(*lean) * 0.25)
        long = size * random.uniform(*short)
        side = d - n * (d @ n)
        gema(pile, glow, root_ + side * size * thick * 0.75, spot + side * size * thick * 0.8 + d * long, long * thick * random.uniform(1.0, 1.35), bone, seed * 7 + i, 5 if long < size * 0.55 else 6, 0.58, 0.8, 1 if long < size * 0.55 else shine, spark=long > 0.1)
    if crust: pedrinhas(pile, spot, normal, size * thick * 1.55, size * thick * 0.95, bone, seed, crust)
    return pile


def casco(pile, spots, size, bone, seed=1, tones=casca, count=13, flat=0.8):
    random = sorte.Random(seed * 37 + 1)
    for i, (c, n, k) in enumerate(spots):
        w = size * k
        pile.rock(c, (w, w * random.uniform(0.85, 1.15), w * flat), seed * 23 + i, bone, tones, count, facing(n) @ euler(random.uniform(-14, 14), random.uniform(-14, 14), random.uniform(0, 360)))
    return pile


def fita(pile, path, normals, widths, tone, skin, thickness=0.007, smooth_=60):
    path, rows = [vec(*p) for p in path], []
    for i in range(len(path)):
        t = unit(path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)])
        n = unit(vec(*normals[i]))
        side = unit(np.cross(t, n))
        rows.append([path[i] - side * widths[i] / 2, path[i] + side * widths[i] / 2])
    return pile.sheet(rows, tone, skin, thickness, smooth_)


def racha(pile, glow, m, spots, wide, skin=None, seed=1, edge=2.6, layer=None, jag=1.0, lift=0.0, reach=0.5, hot=vivo, rim=crosta):
    random = sorte.Random(seed * 53 + 11)
    skin = skin or follow(m)
    fine = []
    for (o0, d0), (o1, d1) in zip(spots, spots[1:]):
        for t in (0.0, 0.34, 0.67): fine.append((mix(o0, o1, t), mix(d0, d1, t)))
    fine.append((vec(*spots[-1][0]), vec(*spots[-1][1])))
    path, normals = [], []
    for i, (o, d) in enumerate(fine):
        p, n = onto(m, o, d, lift, reach, layer)
        path.append(p)
        normals.append(n)
    out = []
    for i, p in enumerate(path):
        t = unit(path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)])
        side = np.cross(t, normals[i])
        out.append(p + side * wide * jag * random.uniform(-1.1, 1.1) * (0 if i in (0, len(path) - 1) else 1))
    n = len(out)
    fat = [wide * (0.25 + 0.75 * math.sin(math.pi * (0.12 + 0.76 * i / (n - 1)))) * random.uniform(0.75, 1.2) for i in range(n)]
    if rim: fita(pile, [p + q * 0.001 for p, q in zip(out, normals)], normals, [w * edge for w in fat], rim, skin, 0.007)
    fita(glow, [p + q * 0.005 for p, q in zip(out, normals)], normals, fat, hot, skin, 0.006)
    return out, normals


def placas(pile, m, spots, size, bone, seed=1, layer=None, tones=casca, flat=0.34, reach=0.5, sink=0.2):
    random = sorte.Random(seed * 71 + 9)
    for i, (o, d) in enumerate(spots):
        p, n = onto(m, o, d, 0.0, reach, layer)
        w = size * random.uniform(0.75, 1.3)
        name = bone if isinstance(bone, str) else bone(p)
        pile.rock(p - n * w * flat * sink, (w, w * random.uniform(0.7, 1.05), w * flat), seed * 19 + i, name, tones, 11, facing(n) @ euler(random.uniform(-8, 8), random.uniform(-8, 8), random.uniform(0, 360)))
    return pile


def tabua(pile, center, size, color, bone, rot=None, bottom=True):
    c, h = vec(*center), vec(*size) / 2
    r = np.eye(3) if rot is None else rot
    points = [c + r @ (h * vec(x, y, z)) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
    faces = [(0, 1, 3), (0, 3, 2), (4, 6, 7), (4, 7, 5), (0, 4, 5), (0, 5, 1), (2, 3, 7), (2, 7, 6), (1, 5, 7), (1, 7, 3)] + ([(0, 2, 6), (0, 6, 4)] if bottom else [])
    points, faces = np.array(points), np.array(faces)
    normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    wrong = np.sum(normal * (points[faces].mean(axis=1) - points.mean(axis=0)), axis=1) < 0
    faces[wrong] = faces[wrong][:, ::-1]
    return pile.raw(points, faces, color, bone)


def numeros(pile, spot, frame, text, tall, tone, bone, depth=0.004):
    table = {'0': 'abcdef', '1': 'bc', '2': 'abged', '3': 'abgcd', '4': 'fgbc', '5': 'afgcd', '6': 'afgedc', '7': 'abc', '8': 'abcdefg', '9': 'abfgcd', '-': 'g'}
    wide = tall * 0.52
    bars = {'a': (0, 0.5, 1), 'b': (0.5, 0.25, 0), 'c': (0.5, -0.25, 0), 'd': (0, -0.5, 1), 'e': (-0.5, -0.25, 0), 'f': (-0.5, 0.25, 0), 'g': (0, 0, 1)}
    for i, letter in enumerate(text):
        middle = (i - (len(text) - 1) / 2) * tall * 0.82
        for key in table[letter]:
            x, y, flat = bars[key]
            size = (wide * 1.1, tall * 0.15, depth) if flat else (tall * 0.15, tall * 0.5, depth)
            tabua(pile, vec(*spot) + frame @ vec(-(middle + x * wide), y * tall * 0.86, 0), size, tone, bone, frame, False)
    return pile


def dono(m):
    def owner(p):
        table = m.weights(np.asarray([p], float))
        return max(table, key=lambda k: table[k][0])
    return owner


def crosta_em(m, layers, brushes, seed=1, tone=crosta, size=0.09, rough=0.035):
    m.stain(layers, tone, ragged(any_of(*[inside(b) for b in brushes]), seed, size, rough))
    return m


def lampada(pile, glow, spot, way, bone, size=1.0, shell='Rubber', ring='MetalLight', light='TorchGlow', lit=True):
    f = facing(way)
    spot = vec(*spot)
    d = f[:, 2]
    pile.block(spot - d * 0.012 * size, np.array([0.078, 0.06, 0.05]) * size, shell, bone, 0.01 * size, f)
    pile.tube([spot + d * 0.008 * size, spot + d * 0.032 * size], [0.029 * size, 0.034 * size], ring, bone, 12, 40)
    if lit: glow.sphere(spot + d * 0.031 * size, np.array([0.026, 0.026, 0.01]) * size, light, bone, f, 4, 12)
    else: pile.sphere(spot + d * 0.031 * size, np.array([0.026, 0.026, 0.009]) * size, 'Black', bone, f, 4, 12)
    return pile


def rebites(pile, center, frame, radius, count, size, tone, bone, start=0.0, tall=0.012):
    for i in range(count):
        a = math.tau * i / count + start
        q = vec(*center) + frame @ vec(math.cos(a) * radius, math.sin(a) * radius, 0)
        pile.tube([q, q + frame[:, 2] * tall], [size, size * 0.85], tone, bone, 6, 30)
    return pile


def aro(pile, center, frame, z0, z1, outer, inner, tone, bone, sides=18, smooth_=35):
    center = vec(*center)
    rows = []
    for i in range(sides + 1):
        a = math.tau * i / sides
        d = frame @ vec(math.cos(a), math.sin(a), 0)
        z = frame[:, 2]
        rows.append([center + d * inner + z * z0, center + d * outer + z * z0, center + d * outer + z * z1, center + d * inner + z * z1, center + d * inner + z * z0])
    grid = np.asarray(rows, float)
    n, k = grid.shape[:2]
    points = grid.reshape(-1, 3)
    faces = []
    for i in range(n - 1):
        for j in range(k - 1):
            a, b, c, d = i * k + j, i * k + j + 1, (i + 1) * k + j, (i + 1) * k + j + 1
            faces += [(a, c, d), (a, d, b)]
    faces = np.array(faces)
    ring = grid.mean(axis=1).repeat(k, axis=0)
    first = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    if np.sum(first * (points[faces].mean(axis=1) - ring[faces[:, 0]])) < 0: faces = faces[:, ::-1]
    return pile.raw(points, faces, tone, bone, smooth_)


def mostra(name, scenes, eye, look=(0, 1.0, 0), lens=48, size=(1700, 900), mood='zona', lamps=None, person_at=None, wall=None):
    piles = [moved(p, at, yaw) for p, at, yaw in scenes]
    if person_at is not None: piles.append(person(person_at, 1.8, 'SteelGrayLight'))
    lamps = lamps if lamps is not None else [((2.6, 3.4, 3.4), 420, (1.0, 0.93, 0.82)), ((-3.6, 2.6, -2.6), 260, (1.0, 0.25, 0.28)), ((-2.2, 1.2, 3.2), 90, (0.55, 0.75, 1.0))]
    shot(name, piles, eye, look, lens, size, mood, lamps, True, wall)


def junta(body, look=None, shine=True):
    out = Pile()
    for label, pile, _ in body.parts:
        kind, name = label.split(';')[:2]
        if look is not None and name not in (look, 'todos'): continue
        if not shine and kind == 'brilho': continue
        out.join(pile)
    return out


def pose_de(body, turns, look=None, moves=None, scales=None):
    return skinned(body, junta(body, look), Pose(turns, moves, scales))


def conta(body):
    total = {}
    for label, pile, _ in body.parts: total[label] = len(pile.faces)
    looks = sorted({k.split(';')[1] for k in total})
    base = sum(v for k, v in total.items() if k.split(';')[1] == 'todos')
    print('TRIANGULOS', body.name, total, {k: base + sum(v for q, v in total.items() if q.split(';')[1] == k) for k in looks if k != 'todos'} or base)
