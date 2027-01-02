from BICHOS_fera import *
import FAUNA_areia_tinta as tinta

pasta = shots + 'areia/'


def corrente(self, points, radii, bone='corpo', k=0.05, both=False):
    for i in range(len(points) - 1): self.cone(points[i], points[i + 1], radii[i], radii[i + 1], bone if isinstance(bone, str) else bone[i], k if i == 0 else min(0.03, radii[i] * 0.3), both)
    return self


Massa.chain = corrente
atual = dict(bicho=None)


class Bicho(Fera):
    def __init__(self, name):
        super().__init__(name)
        self.root, self.lids, self.sono = 'corpo', {}, ('descansar', 'morrer')
        atual['bicho'] = self

    def frames(self, pose):
        extra = {}
        for leg, hip, knee, foot, sole, pole in self.legs:
            toe = 'dedos' + leg
            if toe in self.bones and toe not in pose.turns: extra[toe] = (-0.85 * pose.pitch.get(leg, 0.0), 0, 0)
        if not extra: return super().frames(pose)
        copy = Pose(pose.move, {**pose.turns, **extra}, pose.feet, pose.tilt, pose.pitch, pose.scales, pose.limp)
        return super().frames(copy)

    def save(self):
        self.parts = [(l, p if b is None else p.reskin(b), None) for l, p, b in self.parts]
        tinta.pinta(self, **self.receita)
        tinta.grava(self)
        names = list(self.bones)
        out = bytearray(b'ILHA' + struct.pack('<ii', 1, len(names)))

        def text(value):
            raw = value.encode('utf8')
            out.extend(struct.pack('<i', len(raw)) + raw)

        for name in names: text(name)
        out.extend(struct.pack('<i', len(self.clips)))
        for name, seconds, loop, stride, poses in self.clips:
            text(name)
            out.extend(struct.pack('<fifi', seconds, 1 if loop else 0, stride, len(poses)))
            before = None
            for pose in poses:
                frames, local = self.frames(pose)
                out.extend(struct.pack('<3f', *(frames[names[0]][1] - self.bones[names[0]][0])))
                turns = np.array([quat(local[n]) for n in names])
                if before is not None: turns[np.sum(turns * before, axis=1) < 0] *= -1
                before = turns
                out.extend(struct.pack('<%df' % (len(names) * 4), *turns.reshape(-1)))
        open(os.path.join(root, 'Assets/Ilhado/Modelos/FAUNA', self.name + '_mov.bytes'), 'wb').write(out)
        print('MOVIMENTO', self.name, 'ossos', len(names), [(c[0], round(c[1], 2), len(c[4])) for c in self.clips], len(out) // 1024, 'kB')
        return self

    def clip(self, name, seconds, poses, loop=False, stride=0.0):
        n = len(poses)
        for i, pose in enumerate(poses):
            t = i / max(1, n - 1)
            if name == 'descansar': k = 0.9 - 0.3 * max(0.0, 1 - abs(t - 0.5) / 0.08)
            elif name == 'morrer': k = min(1.0, max(0.0, (t - 0.25) / 0.3))
            elif seconds > 1.8 and loop: k = max(max(0.0, 1 - abs(t - w) * seconds / 0.14) for w in (0.27, 0.68))
            else: k = 0.0
            for lid, (axis, reach) in self.lids.items(): pose.turns[lid] = eixos(tinta.FAUNA_kit.about(axis, reach * k))
        return super().clip(name, seconds, poses, loop, stride)

    receita = {}

    def warp(self, change):
        for name, (pivot, parent) in list(self.bones.items()): self.bones[name] = (change(pivot[None])[0], parent)
        self.legs = [(n, h, k, t, change(sole[None])[0], pole) for n, h, k, t, sole, pole in self.legs]
        for label, pile, bone in self.parts: pile.points = change(pile.points)
        return self


def bicho(name, sculpt):
    import pickle
    path = guardados + name + '.pickle'
    if '-mov' in sys.argv and os.path.exists(path):
        data = pickle.load(open(path, 'rb'))
        f = Bicho(name)
        f.bones, f.legs = data['bones'], data['legs']
        for label, fields, bone in data['parts']:
            pile = Pile()
            pile.__dict__.update(fields)
            f.part(label, pile, bone)
        return f
    f = Bicho(name)
    sculpt(f)
    guarda(f)
    f.parts = [p for p in f.parts if len(p[1].faces)]
    print('MALHA', name, sum(len(p.faces) for _, p, _ in f.parts), {label: len(p.faces) for label, p, _ in f.parts})
    return f


def patas(f, frente, tras, pole=True):
    (sf, ef, wf, zf), (st, et, wt, zt) = frente, tras
    f.bone('pernaFE', (-sf[0], sf[1], sf[2]), 'peito', True)
    f.bone('canelaFE', (-ef[0], ef[1], ef[2]), 'pernaFE', True)
    f.bone('pataFE', (-wf[0], wf[1], wf[2]), 'canelaFE', True)
    f.bone('pernaTE', (-st[0], st[1], st[2]), 'quadril', True)
    f.bone('canelaTE', (-et[0], et[1], et[2]), 'pernaTE', True)
    f.bone('pataTE', (-wt[0], wt[1], wt[2]), 'canelaTE', True)
    f.bone('dedosTE', (-wt[0], wt[1] * 0.24, wt[2] + (zt - wt[2]) * 0.65), 'pataTE', True)
    for s, e in lados:
        f.leg('F' + e, 'pernaF' + e, 'canelaF' + e, 'pataF' + e, (s * wf[0], 0, zf))
        f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * wt[0], 0, zt), (0, 0, 1) if pole else None)


def globo(pile, c, r, look, iris, rest, bone, pupil, sides=14, rim=50):
    stops = [(0, 0), (1, 0), (rim, None), (78, None), (118, None), (180, None)]
    points, faces, tint = [], [], []
    for k, (a, _) in enumerate(stops):
        for i in range(sides):
            turn = math.tau * i / sides
            if k == 1:
                flat = vec(math.cos(turn) * pupil[0], math.sin(turn) * pupil[1], 0)
                d = vec(flat[0], flat[1], math.sqrt(max(0.0, 1 - flat @ flat)))
            else:
                q = math.radians(a)
                d = vec(math.sin(q) * math.cos(turn), math.sin(q) * math.sin(turn), math.cos(q))
            points.append(c + look @ (d * r))
    for k in range(5):
        for i in range(sides):
            a, b = k * sides + i, k * sides + (i + 1) % sides
            for f in ((a, a + sides, b + sides), (a, b + sides, b)):
                if k == 0 and len({a, b} & set(f)) == 2: continue
                faces.append(f)
                tint.append('EyeBlack' if k == 0 else iris if k == 1 else rest)
    points, faces = np.array(points), np.array(faces)
    flat = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    keep = np.linalg.norm(flat, axis=1) > 1e-14
    faces, flat, tint = faces[keep], flat[keep], np.array(tint, dtype=object)[keep]
    wrong = np.sum(flat * (points[faces].mean(axis=1) - c), axis=1) < 0
    faces[wrong] = faces[wrong][:, ::-1]
    return pile.add(points, faces, tint, unit(points[faces] - c), {bone: np.ones(len(points))})


def olho(pile, center, r, iris, bone, yaw, pitch=0.0, lid=None, open_=0.4, tilt=0.0, pupil=(0.36, 0.4), rest='EyeBlack', gleam=1.0):
    for s in (-1, 1):
        look = euler(pitch, s * yaw, 0)
        c = vec(center[0] * s, center[1], center[2])
        globo(pile, c, r, look, iris or rest, rest, bone, pupil)
        pile.sphere(c + look @ vec(0.3 * r, 0.42 * r, r * 0.86), r * 0.16 * gleam, 'White', bone, look, 4, 7)
        if lid:
            f, name = atual['bicho'], 'palpebra' + ('E' if s < 0 else 'D')
            f.bone(name, c, bone if s < 0 else other(bone))
            f.lids[name] = (look @ vec(1, 0, 0), 62)
            pile.lid(c, r, lid, name, open_, tilt * s, 22, s * yaw, False, 1.16, 0.12, 4, 12)
    return pile


def concha(pile, base, tip, wide, cup, front, tone, inner, bone, point=0.55, thickness=0.01, rows=8, columns=7, curl=0.0, rim=True, redonda=False):
    base, tip, front = vec(*base), vec(*tip), vec(*front)
    up = unit(tip - base)
    front = unit(front - up * (front @ up))
    side = np.cross(front, up)
    grid = []
    for i in range(rows):
        t = i / (rows - 1)
        w = wide * max(0.05, math.sin(math.pi * (0.16 + 0.84 * t ** point * 0.985)) ** 0.75) if not redonda else wide * math.sqrt(max(0.02, 1 - ((t - 0.48) / 0.535) ** 2))
        line = []
        for j in range(columns):
            u = 2 * j / (columns - 1) - 1
            line.append(base + (tip - base) * t + side * (u * w * (1 - 0.12 * abs(u))) + front * (cup * w * u * u - curl * t * t * np.linalg.norm(tip - base)))
        grid.append(line)
    paint = (lambda u, v: tone if rim and (v < 0.01 or v > 0.99 or u > 0.99) else inner)
    return pile.sheet(grid, paint, bone, thickness, 70, tone)


def ancora(f, pose, leg, ankle, pitch=0.0):
    name, hip, knee, foot, sole, pole = next(l for l in f.legs if l[0] == leg)
    pose.pitch[leg] = pitch
    pose.feet[leg] = vec(*ankle) - sole - euler(pitch, 0, 0) @ (f.bones[foot][0] - sole)
    return pose


def dobra(f, pose, leg, x, knee_y, ankle_y, pitch, low, high):
    name, hip, knee, foot, sole, pole = next(l for l in f.legs if l[0] == leg)
    best = None
    for z in np.linspace(low, high, 41):
        ancora(f, pose, leg, (x, ankle_y, z), pitch)
        y = f.frames(pose)[0][knee][1][1]
        if best is None or abs(y - knee_y) < best[0]: best = (abs(y - knee_y), z)
    ancora(f, pose, leg, (x, ankle_y, best[1]), pitch)
    return pose


def pontos(f, pose, bones):
    out = []
    for (label, pile, bone), (_, shown) in zip(f.parts, f.posed(pose)):
        if label.startswith('Sela'): continue
        weight = sum((pile.skins[b] for b in bones if b in pile.skins), np.zeros(len(pile.points)))
        out.append(shown.points[weight > 0.5])
    return np.concatenate(out)


def vezes(turns, names, k):
    return {n: vec(*e) * (k if n in names else 1) for n, e in turns.items()}


def alcanca(f, pose, names, target=0.01, low=0.3, high=1.7, tip=('cabeca', 'mandibula')):
    for _ in range(14):
        k = (low + high) / 2
        test = Pose(pose.move, vezes(pose.turns, names, k), pose.feet, pose.tilt, pose.pitch)
        if pontos(f, test, tip)[:, 1].min() > target: low = k
        else: high = k
    return (low + high) / 2


def tomba(f, side, turns, sink=0.008, tilt=(0, 0, 0)):
    pose = deitado(f, side, 1.0, turns, tilt)
    low = min(p.points[:, 1].min() for l, p in f.posed(pose) if not l.startswith('Sela'))
    pose.move[1] -= low + sink
    return pose


def rabo(f, pose, names, axis=0, sign=1, top=110, target=0.0):
    first = vec(*pose.turns.get(names[0], (0, 0, 0)))
    for k in np.linspace(0, top, 23):
        turn = first.copy()
        turn[axis] += sign * k
        pose.turns[names[0]] = turn
        if pontos(f, pose, names)[:, 1].min() >= target: break
    return pose


def crina(m, path, radius, out, tip, bones, k=0.03, count=10, seed=1, wide=0.25):
    random = sorte.Random(seed)
    path = [vec(*q) for q in path]
    for i in range(count):
        t = i / (count - 1) * (len(path) - 1)
        a = min(int(t), len(path) - 2)
        base = mix(path[a], path[a + 1], t - a)
        way = unit(path[a + 1] - path[a])
        side = random.uniform(-wide, wide)
        bone = bones if isinstance(bones, str) else bones[min(a, len(bones) - 1)]
        m.cone(base, base + vec(*out) * random.uniform(0.8, 1.1) + vec(side * radius, 0, 0) + way * tip, radius, radius * 0.25, bone, k)
    return m


def quadrupede(f, c, pose=None):
    G = lambda name, rest: c.get(name, rest)
    L = c['perna']
    base = G('base', {})
    extra = G('extra', lambda clip, t: {})
    tail = [n for n in f.bones if n.startswith('cauda')]
    stand = G('assenta', -0.03) * L

    def junta(clip, t, turns):
        out = {n: vec(*e) for n, e in base.items()}
        for source in (turns, extra(clip, t)):
            for n, e in source.items():
                if n in f.bones: out[n] = out.get(n, vec(0, 0, 0)) + vec(*e)
        return out

    def parado(t):
        b, s = onda(t, 2), onda(t)
        turns = dict(corpo=(0.5 * b, 0, 1.0 * s), peito=(-1.3 * b, 0, -0.6 * s), quadril=(0.7 * b, 0, -0.9 * s), pescoco=(1.5 * b, 9 * s, 0), cabeca=(-1.5 * b, 14 * onda(t, 1, 0.1), 3 * s))
        for i, n in enumerate(tail): turns[n] = (1.5 * b, (5 + 3 * i) * onda(t, 1, -0.1 * i), 0)
        return Pose((0.04 * L * s, stand + 0.012 * L * b, 0), junta('parado', t, turns))

    def andar(t):
        a, bob = onda(t, 1, 0.05), onda(t, 2, 0.1)
        turns = dict(corpo=(0.6 * bob, 0, 2.2 * a), peito=(1.5 * bob, 4 * a, -3 * a), quadril=(-1.5 * bob, -4.5 * a, 2.5 * a), pescoco=(4 + 3 * bob, -4 * a, 1.5 * a), cabeca=(-4 - 3 * onda(t, 2, 0.02), 0, 0))
        for i, n in enumerate(tail): turns[n] = (2 * bob, (6 + 3 * i) * onda(t, 1, -0.1 * i), 0)
        return Pose((0.03 * L * a, stand - 0.04 * L + 0.025 * L * bob, 0), junta('andar', t, turns))

    def correr(t):
        g, w = onda(t, 1, 0.12), onda(t, 1, -0.13)
        r = G('galope', 1.0)
        turns = dict(corpo=(5 * g * r, 0, 1.5 * w), peito=(-9 * w * r - 2, 0, -1.5 * w), quadril=(15 * w * r + 4, 0, 0), pescoco=(8 - 8 * g * r + 4 * w, 0, 0), cabeca=(-10 + 4 * g, 0, 0))
        for i, n in enumerate(tail): turns[n] = ((10 if i == 0 else 3) + 9 * onda(t, 1, -0.13 - 0.12 * i), 0, 0)
        return Pose((0, stand * 1.4 + 0.08 * L * onda(t, 1, 0.36), 0), junta('correr', t, turns))

    ciclo(f, 'parado', G('calma', 4.0), 36, parado)
    W, R = G('passo', 1.25) * L, G('salto', 3.4) * L
    fold = G('dobra', (66, 34))
    f.clip('andar', W / c['anda'], marcha(26, G('fases', dict(TE=0.0, FE=0.24, TD=0.5, FD=0.74)), 0.63, W, {'F': 0.16 * L, 'T': 0.13 * L}, {'F': fold[0], 'T': fold[1]}, andar), True, W)
    f.clip('correr', R / c['corre'], marcha(24, dict(TE=0.0, TD=0.1, FE=0.44, FD=0.55), G('apoio', 0.26), R, {'F': 0.28 * L, 'T': 0.24 * L}, {'F': 84, 'T': 46}, correr, {'F': 0.06 * L, 'T': 0.05 * L}), True, R)
    names = [n for n in ('pescoco', 'pescoco2') if n in f.bones]
    feet = dict(FE=vec(-0.06, 0, 0.16) * L, FD=vec(0.06, 0, -0.04) * L)

    def baixa(q, c):
        turns = dict(corpo=vec(4 + 14 * c, 0, 0), quadril=vec(-3 - 8 * c, 0, 0), peito=vec(5 + 5 * c, 0, 0))
        for n, e in zip(names, (62, 40)): turns[n] = vec(e * q, 0, 0)
        total = sum(turns[n][0] for n in turns if n != 'quadril')
        turns['cabeca'] = vec(G('mira', 48) - total, 0, 0)
        return Pose((0, stand - (0.04 + 0.22 * c) * L, 0), turns, feet)

    target = G('chao', 0.012 * L)
    for c_ in np.linspace(0, 1, 11):
        found = [q for q in np.linspace(0.3, G('verga', 1.6), 27) if pontos(f, baixa(q, c_), ('cabeca', 'mandibula'))[:, 1].min() <= target]
        if found: break
    q_ = found[0] if found else G('verga', 1.6)
    print('COMER', f.name, 'agacha %.1f pescoco %.2f' % (c_, q_), 'alcanca' if found else 'NAO ALCANCA')

    def comer(t):
        tug = max(0, onda(t, 2)) ** 2
        s = onda(t)
        pose = baixa(q_ * (1 - 0.06 * tug), c_)
        for n, e in extra('comer', t).items():
            if n in f.bones: pose.turns[n] = pose.turns.get(n, vec(0, 0, 0)) + vec(*e)
        pose.turns['mandibula'] = vec(7 + 7 * onda(t, 6), 0, 0)
        pose.turns['cabeca'] = pose.turns['cabeca'] + vec(-4 * tug, 5 * s, 4 * s)
        for i, n in enumerate(tail): pose.turns[n] = pose.turns.get(n, vec(0, 0, 0)) + vec(0, 7 * onda(t, 1, -0.1 * i), 0)
        return pose

    ciclo(f, 'comer', G('mastiga', 3.0), 36, comer)
    solto = Pose((0, stand, 0), junta('solto', 0, {}))
    trunk = pontos(f, Pose(), ('corpo', 'peito', 'quadril'))[:, 1].min()
    drop = trunk - 0.004 * L
    thick = G('grossura', 0.085) * L
    H = lambda n: f.bones[n][0]

    def deita(t):
        b, s = onda(t, 2), onda(t)
        out = Pose((0, -drop + 0.008 * L * b, 0), junta('descansar', t, dict(corpo=(0, 0, 1.5), peito=(-1.5 * b, 0, 0), pescoco=(8 + b, 8 * s, 0), cabeca=(-4, 8 * onda(t, 1, 0.08), 0))))
        for side, e in lados:
            hip, knee, foot = H('pernaF' + e), H('canelaF' + e), H('pataF' + e)
            upper, lower = np.linalg.norm(hip - knee), np.linalg.norm(knee - foot)
            if G('casco', False): dobra(f, out, 'F' + e, foot[0] * 1.1, thick, thick * 1.1, 152, hip[2] - 0.3 * lower, hip[2] + lower)
            else: dobra(f, out, 'F' + e, foot[0] * 1.15, thick, foot[1], 0, hip[2] + 0.1 * lower, hip[2] + 1.25 * lower)
            shin = H('pataT' + e)
            ancora(f, out, 'T' + e, (shin[0] * 1.5, thick, H('pernaT' + e)[2] + G('jarrete', -0.28) * L), -85 if G('casco', False) else -74)
            out.turns['dedosT' + e] = vec(12 if G('casco', False) else 66, 0, 0)
        if lift: out.turns[tail[0]] = out.turns.get(tail[0], vec(0, 0, 0)) + vec(lift[0], 0, 0)
        return out

    lift = []
    for _ in range(3):
        names_ = [n for n in f.bones if n[:5] in ('perna', 'canel', 'dedos', 'patas', 'corpo', 'quadr', 'peito')]
        under = pontos(f, deita(0), names_)[:, 1].min()
        if under > -0.01 * L: break
        drop += under * 0.7
    if tail:
        rest_ = deita(0)
        before = vec(*rest_.turns.get(tail[0], (0, 0, 0)))[0]
        lift.append(rabo(f, rest_, tail, 0, 1, 110, 0.004 * L).turns[tail[0]][0] - before)
    ciclo(f, 'descansar', G('sono', 4.6), 30, deita)
    cede = Pose((0, -0.34 * L, 0), junta('morrer', 0, dict(corpo=(6, 0, -12), pescoco=(16, 10, 0), cabeca=(12, 0, -8), mandibula=(14, 0, 0))), dict(FE=vec(-0.1, 0, -0.1) * L, FD=vec(0.06, 0, 0.1) * L))
    lie = junta('morto', 0, dict(peito=(4, 0, 0), pescoco=(12, 0, 3), cabeca=(6, 0, 2), mandibula=(12, 0, 0), pernaFE=(-20, 0, 4), canelaFE=(24, 0, 0), pataFE=(18, 0, 0), pernaFD=(-4, 0, 7), canelaFD=(10, 0, 0), pataFD=(18, 0, 0), pernaTE=(-10, 0, 4), canelaTE=(8, 0, 0), pernaTD=(10, 0, 7), canelaTD=(14, 0, 0)))
    if tail: lie.update(rabo(f, tomba(f, 1, {**lie, tail[0]: vec(0, 0, 0)}), tail, 2 if f.bones[tail[0]][0][1] - f.bones[tail[-1]][0][1] > f.bones[tail[0]][0][2] - f.bones[tail[-1]][0][2] else 1, 1 if f.bones[tail[0]][0][1] - f.bones[tail[-1]][0][1] > f.bones[tail[0]][0][2] - f.bones[tail[-1]][0][2] else -1, 60, 0.0).turns)
    queda = tomba(f, 1, lie)
    quica = tomba(f, 1, {**lie, 'pescoco': lie.get('pescoco', vec(0, 0, 0)) * 0.5}, -0.05 * L, (0, 0, -6))
    f.clip('morrer', 1.5, keyed([(0, solto), (0.3, cede, quick), (0.8, queda, heavy), (0.93, quica, quick), (1.08, queda), (1.5, queda)], 1.5, 34))
    return solto


def ciclo(f, name, seconds, count, body):
    return f.clip(name, seconds, [body(i / count) for i in range(count)], True)


def assoalho(f, name, give=0.006):
    for clip, seconds, loop, stride, poses in f.clips:
        if clip != name: continue
        for pose in poses:
            low = min(p.points[:, 1].min() for l, p in f.posed(pose) if not l.startswith('Sela'))
            if low < -give: pose.move = pose.move - vec(0, low + give, 0)


def apelido(f, old, new):
    clip, seconds, loop, stride, poses = next(c for c in f.clips if c[0] == old)
    f.clips.append((new, seconds, loop, stride, poses))


def confere(f):
    for name, seconds, loop, stride, poses in f.clips:
        low = (9, 0, '')
        for i in range(0, len(poses), max(1, len(poses) // 8)):
            for (label, pile, bone), (_, shown) in zip(f.parts, f.posed(poses[i])):
                if label.startswith('Sela'): continue
                k = int(shown.points[:, 1].argmin())
                if shown.points[k, 1] < low[0]: low = (shown.points[k, 1], i, max(pile.skins, key=lambda n: pile.skins[n][k]))
        print('CHAO', f.name, name, '%.3f quadro %d %s' % low)
    for n in ('andar', 'correr'):
        if f.legs: desliza(f, n)


def eixos(m):
    return vec(math.degrees(math.asin(max(-1, min(1, -m[1, 2])))), math.degrees(math.atan2(m[0, 2], m[2, 2])), math.degrees(math.atan2(m[1, 0], m[1, 1])))


def folha(f, clips=True, lens=60, gap=None, reach=None, count=6, head=None, mostra=()):
    if '-sem' in sys.argv: return
    os.makedirs(pasta, exist_ok=True)
    rest = Pose()
    plain, bare = tinta.monta(f, rest, saddle=True), tinta.monta(f, rest)
    everything = np.concatenate([q[0] for q in bare])
    low, high = everything.min(axis=0), everything.max(axis=0)
    center, span = (low + high) / 2, np.linalg.norm(high - low) * 0.5 if reach is None else reach
    out = []
    views = [('a', (0.45, 0.2, 1)), ('b', (1, 0.1, 0.02)), ('c', (-0.5, 0.35, -1)), ('d', (0.15, -1, 0.35)), ('e', (0, 0.1, 1))]
    for tag_, d in views:
        path = pasta + f.name + '_v' + tag_ + '.png'
        tinta.foto(f, path, [plain if tag_ == 'c' else bare], center + unit(vec(*d)) * span * lens / 20.0, center, lens, (520, 520), tag_ != 'd')
        out.append(path)
    if head:
        c, size = head
        for tag_, d in (('f', (0.62, 0.12, 1)), ('g', (1, 0.15, 0.15))):
            path = pasta + f.name + '_v' + tag_ + '.png'
            tinta.foto(f, path, [bare], vec(*c) + unit(vec(*d)) * size * lens / 20.0, c, lens, (520, 520))
            out.append(path)
    for i, (name, t) in enumerate(mostra):
        poses = next(c[4] for c in f.clips if c[0] == name)
        shown = tinta.monta(f, poses[int(t * (len(poses) - 1))])
        cloud = np.concatenate([q[0] for q in shown])
        a, b = cloud.min(axis=0), cloud.max(axis=0)
        path = pasta + f.name + '_vz%d.png' % i
        tinta.foto(f, path, [shown], (a + b) / 2 + unit(vec(0.75, 0.42, 1)) * np.linalg.norm(b - a) * 0.5 * lens / 20.0, (a + b) / 2, lens, (520, 520))
        out.append(path)
    if clips:
        for name, seconds, loop, stride, poses in f.clips:
            if name in [g[0] for g in f.clips if g[4] is poses][1:]: continue
            n = len(poses)
            picks = [poses[int(round(i * (n if loop else n - 1) / (count if loop else count - 1))) % n] for i in range(count)]
            wide = (high[2] - low[2]) * 1.12 if gap is None else gap
            groups = [tinta.monta(f, p, vec(0, 0, (i - (count - 1) / 2) * wide)) for i, p in enumerate(picks)]
            path = pasta + f.name + '_m_' + name + '.png'
            look = vec(0, (high[1] + low[1]) * 0.5, 0)
            tinta.foto(f, path, groups, look + unit(vec(1, 0.14, 0.12)) * wide * count / 2 * 1.06 * lens / 18.0, look, lens, (1560, 420))
            out.append(path)
    open(pasta + f.name + '.txt', 'w').write('\n'.join(out))


def fim(f, firmes=('morrer',), receita=None, **options):
    f.receita = receita or {}
    for name in firmes: assoalho(f, name)
    confere(f)
    f.save()
    folha(f, **options)
