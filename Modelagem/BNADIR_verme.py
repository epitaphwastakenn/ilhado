from BNADIR_kit import *

carne_, carneEscura, barriga = 'WormSkin', 'WormDark', 'MangeSkinPale'
segmentos, passo_seg, laminas = 16, 0.25, 5
comprimento = segmentos * passo_seg
luz, luzFria = 'LumeWhite', 'LumeCyan'


def raio(s):
    t = s / comprimento
    return 0.07 + 0.155 * min(1, t / 0.45) ** 0.7 + 0.03 * smooth((t - 0.7) / 0.3)


def esqueleto():
    m = Model('verme_lume')
    for i in range(segmentos): m.bone('s%d' % i, (0, i * passo_seg, 0), None if i == 0 else 's%d' % (i - 1))
    m.bone('cabeca', (0, comprimento, 0), 's%d' % (segmentos - 1))
    for k in range(laminas):
        a = math.tau * k / laminas
        m.bone('lamina%d' % k, (math.sin(a) * 0.2, comprimento + 0.05, math.cos(a) * 0.2), 'cabeca')
    return m


def pesos(points):
    y = np.asarray(points, float)[:, 1]
    out = {}
    place = np.clip(y / passo_seg - 0.5, 0, segmentos)
    low = np.floor(place).astype(int)
    t = place - low
    t = t * t * (3 - 2 * t)
    for i in range(segmentos + 1):
        w = np.where(low == i, 1 - t, 0) + np.where(low + 1 == i, t, 0)
        if i == segmentos: w = np.where(place >= segmentos, 1.0, w)
        if np.any(w > 0): out['cabeca' if i == segmentos else 's%d' % i] = w
    return out


def corpo(pile, glow):
    sides = 12
    rings, tones = [], []
    for i in range(segmentos):
        for f, k in ((0.0, 0.84), (0.32, 1.0), (0.7, 0.99)):
            y = (i + f) * passo_seg
            rings.append((y, raio(y) * k))
            tones.append(f)
    rings.append((comprimento, raio(comprimento) * 0.9))
    tones.append(0.0)
    points = [(math.sin(math.tau * s / sides) * r, y, math.cos(math.tau * s / sides) * r) for y, r in rings for s in range(sides)]
    faces, tint = [], []
    for i in range(len(rings) - 1):
        for s in range(sides):
            a, b_ = i * sides + s, i * sides + (s + 1) % sides
            c, d = a + sides, b_ + sides
            faces += [(a, b_, d), (a, d, c)]
            front = math.cos(math.tau * (s + 0.5) / sides)
            tone = carneEscura if tones[i] > 0.5 else barriga if front > 0.55 else carne_
            tint += [tone] * 2
    points.append((0, -0.05, 0))
    for s in range(sides):
        faces.append((len(points) - 1, (s + 1) % sides, s))
        tint.append(carneEscura)
    points, faces = np.array(points), np.array(faces)
    flat = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    middle = points[faces].mean(axis=1) * vec(1, 0, 1)
    if np.sum(flat[:-sides] * middle[:-sides]) < 0: faces = faces[:, ::-1]
    start = len(pile.faces)
    pile.raw(points, faces, 'White', pesos, 60)
    pile.colors[start:] = np.array(tint, dtype=object)[-(len(pile.colors) - start):]


def armadura(pile, glow):
    random = sorte.Random(5)
    for i in range(segmentos):
        y0 = (i + 0.02) * passo_seg
        r = raio(y0 + passo_seg * 0.4)
        bone = 's%d' % i
        n = 8
        half = math.radians(116)
        low, mid, lip = [], [], []
        for k in range(n + 1):
            a = math.pi + (k / n * 2 - 1) * half
            d = vec(math.sin(a), 0, math.cos(a))
            edge = abs(k / n * 2 - 1)
            jag = random.uniform(-0.02, 0.028) if 0 < k < n else 0
            fat = 1 - 0.55 * edge ** 3
            low.append(vec(0, y0 - 0.01, 0) + d * (r * 0.98 + 0.006))
            mid.append(vec(0, y0 + 0.1, 0) + d * (r + 0.05 * fat))
            lip.append(vec(0, y0 + passo_seg * (0.92 - 0.35 * edge ** 2) + jag, 0) + d * (r + 0.075 * fat + (0.012 if k % 2 else 0)))
        inner = [p - unit(vec(p[0], 0, p[2])) * 0.03 for p in lip]
        spots = low + mid + lip + inner + low
        faces, tint = [], []
        m = n + 1
        for row in range(4):
            for k in range(n):
                a, b_, c, d = row * m + k, row * m + k + 1, (row + 1) * m + k, (row + 1) * m + k + 1
                faces += [(a, c, d), (a, d, b_)]
                dice = random.random()
                tone = 'MangeDeep' if row == 3 else 'NadirRedDark' if row == 2 else casca[0] if dice < 0.24 else casca[1] if dice < 0.72 else 'DrillIron'
                tint += [tone] * 2
        points, faces = np.array(spots), np.array(faces)
        flat = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
        out = points[faces].mean(axis=1) - vec(0, y0, 0)
        body = np.arange(len(faces)) < n * 4
        if np.sum(flat[body] * (out[body] * vec(1, 0, 1))) < 0: faces = faces[:, ::-1]
        start = len(pile.faces)
        pile.raw(points, faces, 'White', bone)
        pile.colors[start:] = np.array(tint, dtype=object)[:len(pile.colors) - start]
        for s in (-1, 1):
            a = math.radians(s * 58)
            q = vec(math.sin(a) * r * 0.97, y0 + 0.11, math.cos(a) * r * 0.97)
            d = unit(vec(math.sin(a), 0, math.cos(a)))
            glow.sphere(q + d * 0.004, (0.02, 0.05, 0.012), vivo, bone, facing(d), 4, 7)
            if i > 1:
                h = vec(math.sin(math.radians(s * 34)) * r, y0 + 0.12, math.cos(math.radians(s * 34)) * r)
                w = unit(vec(h[0], 0, h[2]))
                pile.spike(h - w * 0.02, h + w * 0.075 + (0, 0.035, 0), 0.017, 'Bone', bone, 5, (0, -0.012, 0), 60, False, 2)
        if i in (3, 5, 7, 9, 11, 13, 15):
            size = 0.14 + 0.012 * i
            cacho(pile, glow, vec(0.03 * (-1) ** i, y0 + 0.12, -r - 0.03), (0.2 * (-1) ** i, 0.75, -1), size, bone, 40 + i, 3, 0.2, (26, 60), (0, 0, 0), 3)


def cabeca(m, pile, glow):
    top = comprimento
    n = 14
    lip = []
    for ring, (y, r, tone) in enumerate(((0.0, 0.225, carne_), (0.05, 0.25, carneEscura), (0.08, 0.215, 'MangeDeep'), (0.03, 0.15, 'MangeDeep'), (-0.08, 0.1, 'CharMouth'))):
        lip.append([vec(math.sin(math.tau * k / n) * r, top + y, math.cos(math.tau * k / n) * r) for k in range(n)])
    points = [p for row in lip for p in row]
    faces, tint = [], []
    for row in range(4):
        for k in range(n):
            a, b_, c, d = row * n + k, row * n + (k + 1) % n, (row + 1) * n + k, (row + 1) * n + (k + 1) % n
            faces += [(a, b_, d), (a, d, c)]
            tint += [(carneEscura, 'MangeDeep', 'MangeSore', 'CharMouth')[row]] * 2
    points, faces = np.array(points), np.array(faces)
    flat = np.cross(points[faces[0][1]] - points[faces[0][0]], points[faces[0][2]] - points[faces[0][0]])
    if flat @ (points[faces[0]].mean(axis=0) * vec(1, 0, 1)) < 0: faces = faces[:, ::-1]
    start = len(pile.faces)
    pile.raw(points, faces, 'White', 'cabeca', 50)
    pile.colors[start:] = np.array(tint, dtype=object)
    for r, y, count, L in ((0.205, 0.078, 13, 0.07), (0.155, 0.04, 9, 0.06)):
        for k in range(count):
            a = math.tau * (k + 0.5) / count
            d = vec(math.sin(a), 0, math.cos(a))
            pile.spike(vec(0, top + y, 0) + d * r, vec(0, top + y + L * 0.55, 0) + d * (r - L), 0.017, 'Bone', 'cabeca', 5, (0, 0.012, 0), 60, False, 2)
    glow.sphere((0, top - 0.03, 0), (0.115, 0.075, 0.115), luz, 'cabeca', None, 5, 12)
    for k in range(laminas):
        lamina(pile, glow, m, k)


def lamina(pile, glow, m, k):
    a = math.tau * k / laminas
    out, side = vec(math.sin(a), 0, math.cos(a)), vec(math.cos(a), 0, -math.sin(a))
    base = m.bones['lamina%d' % k][0] - out * 0.2
    bone = 'lamina%d' % k
    rows = ((0.0, 0.235, 34, 0.05), (0.12, 0.262, 36, 0.06), (0.26, 0.215, 34, 0.055), (0.42, 0.13, 30, 0.045), (0.58, 0.035, 20, 0.02))
    outer, inner = [], []
    for y, r, half, thick in rows:
        line, back = [], []
        for w in (-1, -0.45, 0, 0.45, 1):
            t = math.radians(half) * w
            d = out * math.cos(t) + side * math.sin(t)
            keel = 0.022 * (1 - abs(w)) if y < 0.5 else 0
            line.append(base + vec(0, y, 0) + d * (r + keel))
            back.append(base + vec(0, y + 0.004, 0) + d * max(0.004, r - thick * (1 - 0.55 * abs(w))))
        outer.append(line)
        inner.append(back)

    def tint(u, v, face):
        w = abs(v * 2 - 1)
        if face == 1: return 'MangeSore' if u < 0.55 else fundo
        if face == 2: return 'BasaltDark'
        return ('BasaltDark', crosta, 'DrillIron')[int(u * 4 + (w > 0.5)) % 3]

    solid(pile, outer, inner, tint, bone, 20)
    tip = base + vec(0, 0.55, 0) + out * 0.03
    pile.spike(tip, tip + vec(0, 0.1, 0) - out * 0.03, 0.02, 'Bone', bone, 5, (0, 0, 0), 60, False, 2)
    veia = [base + vec(0, y + 0.004, 0) + out * (max(0.004, r - thick) - 0.006) for y, r, half, thick in rows[:4]]
    glow.tube(veia, [0.013, 0.011, 0.008, 0.003], vivo, bone, 5, 60)
    for w in (-1, 1):
        path = []
        for (y, r, half, thick) in rows[:4]:
            t = math.radians(half + 1.5) * w
            path.append(base + vec(0, y + 0.02, 0) + (out * math.cos(t) + side * math.sin(t)) * (r - 0.008))
        glow.tube(path, [0.007, 0.011, 0.01, 0.005], vivo, bone, 5, 60)
        for j in range(3):
            y, r, half, thick = rows[1 + j]
            t = math.radians(half - 6) * w
            q = base + vec(0, y, 0) + (out * math.cos(t) + side * math.sin(t)) * (r - thick * 0.5)
            pile.spike(q, q - out * 0.06 - side * w * 0.03 + vec(0, 0.02, 0), 0.013, 'Bone', bone, 4, (0, 0, 0), 60, False, 1)
    gema(pile, glow, base + vec(0, 0.1, 0) + out * 0.25, base + vec(0, 0.26, 0) + out * 0.36, 0.034, bone, 70 + k, 5, 0.5, 0.85, 1)


def verme():
    m = esqueleto()
    pile, glow = Pile(), Pile()
    corpo(pile, glow)
    armadura(pile, glow)
    cabeca(m, pile, glow)
    m.part('corpo;todos', pile)
    m.part('brilho;todos', glow)
    return m


class Pecas(Model):
    def __init__(self, name):
        super().__init__(name)
        self.bone('raiz', (0, 0, 0))


def toca():
    pile, glow = Pile(), Pile()
    random = sorte.Random(3)
    n = 11
    for i in range(n):
        a = math.tau * (i + random.uniform(-0.2, 0.2)) / n
        d = vec(math.sin(a), 0, math.cos(a))
        w = random.uniform(0.13, 0.2)
        tilt = facing(unit(d * 0.75 + vec(0, 1, 0)), tuple(d))
        tones = ('Concrete', 'ConcreteDark', 'BasaltDark') if i % 3 == 0 else casca
        pile.rock(d * random.uniform(0.34, 0.4) + vec(0, 0.03, 0), (w, w * 0.9, w * 0.42), 200 + i, 'raiz', tones, 11, tilt @ euler(0, 0, random.uniform(0, 360)))
    for i in range(9):
        a = math.tau * (i + random.uniform(-0.3, 0.3)) / 9
        d = vec(math.sin(a), 0, math.cos(a))
        w = random.uniform(0.04, 0.08)
        pile.rock(d * random.uniform(0.55, 0.78) + vec(0, w * 0.3, 0), (w, w * 0.8, w * 0.7), 230 + i, 'raiz', casca if i % 2 else ('Concrete', 'ConcreteDark', 'BasaltDark'), 8)
    disc = [vec(math.sin(math.tau * k / 16) * 0.33, 0.012, math.cos(math.tau * k / 16) * 0.33) for k in range(16)] + [vec(0, 0.012, 0)]
    pile.raw(disc, [(16, k, (k + 1) % 16) for k in range(16)], 'Black', 'raiz')
    for i in range(7):
        a = math.tau * (i + random.uniform(-0.25, 0.25)) / 7
        path, r = [], 0.3
        for j in range(5):
            path.append(vec(math.sin(a) * r, 0.02, math.cos(a) * r))
            r += random.uniform(0.09, 0.17)
            a += random.uniform(-0.18, 0.18)
        rows = []
        for j, p in enumerate(path):
            t = unit(path[min(4, j + 1)] - path[max(0, j - 1)])
            s = vec(t[2], 0, -t[0]) * (0.03 * (1 - j / 4.4))
            rows.append([p - s, p + s])
        pile.sheet([[r_[0] * vec(1, 0, 1) - (r_[1] - r_[0]) * 0.6 + vec(0, 0.008, 0), r_[1] * vec(1, 0, 1) + (r_[1] - r_[0]) * 0.6 + vec(0, 0.008, 0)] for r_ in rows], crosta, 'raiz', 0.006, 30)
        glow.sheet(rows, vivo, 'raiz', 0.006, 30)
    return pile, glow


def semente():
    pile, glow = Pile(), Pile()
    glow.rock((0, 0, 0), 0.115, 5, 'raiz', (luz, luz, luzFria), 14)
    for i in range(7):
        a, w = (40, 90, 140)[i % 3], 360 * i / 7
        d = perto((0, 1, 0), a, w)
        gema(pile, glow, d * 0.08, d * 0.21, 0.034, 'raiz', 20 + i, 5, 0.45, 0.8, 1)
    return pile, glow


def bolo():
    glow = Pile()
    glow.rock((0, 0, 0), (0.21, 0.19, 0.21), 8, 'raiz', (luz, luzFria, luzFria), 18)
    return glow


def pecas():
    p = Pecas('verme_pecas')
    for name, (pile, glow) in (('toca', toca()), ('semente', semente())):
        p.part(name, pile, 'raiz')
        p.part(name + '_brilho', glow, 'raiz')
    p.part('bolo_brilho', bolo(), 'raiz')
    return p


def dobra(m, hole, normal, head, aim, out, abre=0.0, front=None, power=(1.0, 0.8)):
    hole, normal, head, aim = vec(*hole), unit(vec(*normal)), vec(*head), unit(vec(*aim))
    k = np.linalg.norm(head - hole)
    p1, p2 = hole + normal * k * power[0], head - aim * k * power[1]
    ts = np.linspace(0, 1, 120)
    curve_ = np.array([(1 - t) ** 3 * hole + 3 * (1 - t) ** 2 * t * p1 + 3 * (1 - t) * t * t * p2 + t ** 3 * head for t in ts])
    lens = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(curve_, axis=0), axis=1))])
    total = lens[-1]
    at = lambda s: np.array([np.interp(s, lens, curve_[:, i]) for i in range(3)])
    frames = {}
    front = unit(vec(*front)) if front is not None else aim
    for i in range(segmentos + 1):
        name = 'cabeca' if i == segmentos else 's%d' % i
        s = total - (segmentos - i) * passo_seg
        if s < 0:
            frames[name] = (np.eye(3), hole, 0.0)
            continue
        p = at(s)
        t = unit(at(min(total, s + 0.06)) - at(max(0, s - 0.06))) if i < segmentos else aim
        z = front - t * (front @ t)
        z = unit(z if np.linalg.norm(z) > 0.05 else vec(0, 1, 0) - t * t[1])
        frames[name] = (np.stack([np.cross(t, z), t, z], axis=1), p, min(1.0, 0.35 + s * 3))
    turn, p, _ = frames['cabeca']
    for k in range(laminas):
        a = math.tau * k / laminas
        axis = vec(math.cos(a), 0, -math.sin(a))
        local = m.bones['lamina%d' % k][0] - m.bones['cabeca'][0]
        frames['lamina%d' % k] = (turn @ spin(axis, abre), p + turn @ local, 1.0)
    return frames


def pose(m, frames):
    whole = Pile()
    for _, q, _ in m.parts: whole.join(q)
    out, spun = np.zeros_like(whole.points), np.zeros_like(whole.normals)
    for name, w in whole.skins.items():
        if not np.any(w): continue
        turn, at, size = frames[name]
        out += w[:, None] * (((whole.points - m.bones[name][0]) * size) @ turn.T + at)
        spun += w[whole.faces][:, :, None] * (whole.normals @ turn.T)
    made = Pile()
    made.points, made.faces, made.colors, made.normals, made.skins = out, whole.faces, whole.colors, unit(spun), {'raiz': np.ones(len(out))}
    return made


if __name__ == '__main__':
    m = verme()
    print('TRIANGULOS verme', [len(q.faces) for _, q, _ in m.parts])
    pc = pecas()
    print('PECAS', {n: len(q.faces) for n, q, _ in pc.parts})
    if '-foto' in sys.argv:
        t, tg = toca()
        hole_ = Pile().join(t).join(tg)
        cobra = pose(m, dobra(m, (0, 0, 0), (0, 1, 0), (-0.1, 1.65, 0.55), (0, -0.12, 1), 2.3, 62))
        fechado = pose(m, dobra(m, (0, 0, 0), (0, 1, 0), (0.1, 1.75, 0.2), (0.1, 0.1, 1), 2.3, 4))
        bote = pose(m, dobra(m, (0, 0, 0), (0, 1, 0), (0.0, 1.05, 2.4), (0, -0.25, 1), 2.3, 48, power=(0.75, 0.5)))
        mostra('ver_a', [(cobra, (1.5, 0, 0), 28), (hole_, (1.5, 0, 0), 28), (fechado, (0.1, 0, 0), -38), (hole_, (0.1, 0, 0), 10), (bote, (-1.7, 0, -0.6), 62), (hole_, (-1.7, 0, -0.6), 0)], (0.0, 1.5, 6.6), (0, 0.95, 0), 44, (1700, 900), 'zona', None, (3.0, 0, 0))
        mostra('ver_b', [(cobra, (0.6, 0, 0), 16), (fechado, (-0.8, 0, 0), 150)], (0.2, 1.9, 3.1), (0, 1.35, 0), 36, (1600, 950))
        mostra('ver_pecas', [(hole_, (0.7, 0, 0), 0), (Pile().join(semente()[0]).join(semente()[1]), (-0.5, 0.3, 0.4), 0), (bolo(), (-1.1, 0.3, 0.3), 0)], (0, 1.5, 2.4), (0, 0.1, 0), 40, (1500, 700))
        parede = pose(m, dobra(m, (0, 1.7, -1.2), (0, 0, 1), (0.5, 1.45, 0.1), (0.75, -0.2, 0.75), 2.2, 60))
        furo = moved(hole_, (0, 0, 0))
        furo.points, furo.normals = furo.points @ euler(90).T + vec(0, 1.7, -1.2), furo.normals @ euler(90).T
        mostra('ver_parede', [(parede, (0, 0, 0), 0), (furo, (0, 0, 0), 0)], (2.6, 1.7, 4.2), (0.1, 1.45, -0.4), 40, (1500, 900), 'zona', None, None, (-6, 6, -1.24, 4))
    clean()
    pc.finish(shots=False)
    clean()
    made = m.build()
    for obj in made:
        if obj.type == 'EMPTY' and obj.name in m.bones: obj.name = 'osso;' + obj.name
    export('BICHOS/verme_lume', made)
