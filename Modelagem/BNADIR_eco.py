from BNADIR_kit import *


class Pecas(Model):
    def __init__(self, name):
        super().__init__(name)
        self.bone('raiz', (0, 0, 0))


def lasca(length, wide, thick, seed):
    pile = Pile()
    random = sorte.Random(seed)
    lean = random.uniform(-0.12, 0.12) * length
    ring = [(0.0, 0.28), (0.3, 1.0), (0.72, 0.72)]
    points, faces = [], []
    for t, w in ring:
        c = vec(lean * t * t, 0, length * t)
        points += [c + vec(wide * w, 0, 0), c + vec(0, thick * w, 0), c - vec(wide * w * 0.8, 0, 0), c - vec(0, thick * w, 0)]
    points += [vec(lean, 0, length), vec(0, 0, -length * 0.08)]
    for i in range(2):
        for s in range(4):
            a, b, c, d = i * 4 + s, i * 4 + (s + 1) % 4, (i + 1) * 4 + s, (i + 1) * 4 + (s + 1) % 4
            faces += [(a, b, d), (a, d, c)]
    for s in range(4): faces += [(8 + s, 8 + (s + 1) % 4, 12), ((s + 1) % 4, s, 13)]
    points, faces = np.array(points), np.array(faces)
    normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    wrong = np.sum(normal * (points[faces].mean(axis=1) - points.mean(axis=0)), axis=1) < 0
    faces[wrong] = faces[wrong][:, ::-1]
    return pile.raw(points, faces, lambda p: vivo if p[1] > 0 and p[0] > 0 else fundo if p[1] > 0 else crosta, 'raiz')


def garra():
    pile = Pile()
    for i, (x, turn, tilt, L) in enumerate(((-0.045, -13, 4, 0.5), (0.0, 0, 0, 0.62), (0.045, 13, 5, 0.52), (0.07, 46, -8, 0.3))):
        blade = lasca(L, 0.032, 0.016, 30 + i)
        f = euler(tilt, turn, 0)
        pile.join(blade.moved(f, (x, 0, 0.02)))
    return pile


def nucleo():
    pile = Pile()
    for i in range(6):
        d = perto((0, 1, 0), (0, 70, 95, 120, 150, 180)[i], 137 * i)
        gema(pile, pile, d * 0.01, d * (0.15 if i else 0.2), 0.045, 'raiz', 60 + i, 5, 0.5, 0.7, 5, (vivo,) * 3)
    return pile


def broto():
    pile, glow = Pile(), Pile()
    cacho(pile, glow, vec(0, -0.12, 0), (0, 1, 0), 0.92, 'raiz', 71, 5, 0.17, (10, 34), (0, 0, 0), 3)
    cacho(pile, glow, vec(0.12, -0.08, 0.06), (0.55, 1, 0.3), 0.46, 'raiz', 72, 3, 0.2, (12, 40), (0, 0, 0), 3)
    for i in range(6):
        a = math.tau * (i + 0.3 * (i % 2)) / 6
        pile.rock((math.cos(a) * 0.2, 0.01, math.sin(a) * 0.2), (0.11, 0.07 + 0.02 * (i % 3), 0.1), 740 + i, 'raiz', casca, 8)
    return pile, glow


def casulo():
    pile, glow = Pile(), Pile()
    random = sorte.Random(12)
    for i in range(17):
        a = math.radians(137.5 * i + 20)
        d = vec(math.sin(a), 0, math.cos(a))
        near = 0.2 + 0.23 * random.random()
        front = max(0.0, d[2])
        tall = (0.62 + 0.62 * random.random()) * (1.0 - 0.28 * front)
        way = unit(vec(d[0] * random.uniform(0.08, 0.5), 1, d[2] * random.uniform(0.08, 0.5)))
        base = d * near + vec(0, -0.08, 0)
        gema(pile, glow, base, base + way * tall, 0.065 + 0.075 * tall * random.uniform(0.7, 1.1), 'raiz', 900 + i, 5 if tall < 0.8 else 6, 0.62, 0.78, 1 if i % 2 else 2)
    for i in range(6):
        a = math.radians(60 * i + 25)
        d = vec(math.sin(a), 0, math.cos(a))
        cacho(pile, glow, d * 0.5 + vec(0, 0.0, 0), unit(vec(d[0] * 0.8, 0.9, d[2] * 0.8)), 0.34 + 0.06 * (i % 3), 'raiz', 930 + i, 3, 0.2, (18, 44), (0, 0, 0), 0)
    for i in range(16):
        a = math.radians(137.5 * i)
        r = 0.3 + 0.32 * ((i * 0.618) % 1)
        w = 0.1 + 0.07 * random.random()
        pile.rock((math.sin(a) * r, 0.01, math.cos(a) * r), (w, w * 0.62, w * 0.95), 960 + i, 'raiz', casca, 9)
    return pile, glow


def pecas():
    p = Pecas('eco_pecas')
    corpo, brilho = casulo()
    p.part('casulo', corpo, 'raiz')
    p.part('casulo_brilho', brilho, 'raiz')
    corpo, brilho = broto()
    p.part('broto', corpo, 'raiz')
    p.part('broto_brilho', brilho, 'raiz')
    p.part('garra', garra(), 'raiz')
    p.part('nucleo_brilho', nucleo(), 'raiz')
    for i, (L, w) in enumerate(((0.3, 0.05), (0.22, 0.045), (0.16, 0.035))): p.part('lasca%d' % (i + 1), lasca(L, w, w * 0.6, 50 + i), 'raiz')
    return p


if __name__ == '__main__':
    p = pecas()
    print('PECAS', {n: len(q.faces) for n, q, _ in p.parts})
    if '-casulo' in sys.argv:
        import BNADIR_mineiro as N
        import BNADIR_mineiro_anima as A
        b = N.mineiro('a')
        f, _ = A.filme(b)
        c, g = casulo()
        one = skinned(b, junta(b, 'a'), f.of('fundido')[5][0])
        whole = Pile().join(c).join(g)
        for q in (one, whole): q.skins = {'raiz': np.ones(len(q.points))}
        both = Pile().join(one).join(whole)
        mostra('casulo', [(both, (0.75, 0, 0), 25), (both, (-0.75, 0, 0), 200)], (0, 1.5, 4.2), (0, 0.9, 0), 40, (1400, 800))
    if '-foto' in sys.argv: mostra('eco_pecas', [(q.reskin('raiz'), (0.9 - 0.45 * i, 0.4, 0), 40) for i, (n, q, _) in enumerate(p.parts)], (0, 1.1, 2.2), (0, 0.4, 0), 40, (1400, 600))
    clean()
    p.finish(shots=False)
