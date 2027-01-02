from BICHOS_fera import *
import pickle

tintas = []


def barbas(base, way, across, long, wide, tone, tip, at=0.6, path=None):
    from DOM_kit import grain, ramp, mix as tinge
    one, two = np.array(palette[tone], float), np.array(palette[tip or tone], float)
    def barba(p, n):
        if path is None: u, v = (p - base) @ way / long, (p - base) @ across / wide
        else:
            far = np.linalg.norm(p[:, None] - path[None], axis=2)
            i = far.argmin(axis=1)
            u, v = i / (len(path) - 1), np.einsum('ij,ij->i', p - path[i], across[i]) / wide
        v = np.abs(v)
        noise = grain(p, 5 / wide, 3)
        out = tinge(np.tile(one, (len(p), 1)), two, ramp(at - 0.05, at + 0.05, u + 0.16 * (noise - 0.5)))
        rows = np.sin((u * long / wide + v * 0.9) * 26)
        shade = (1 + 0.07 * rows + 0.14 * (noise - 0.5)) * (1 - 0.3 * ramp(0.66, 1.0, v)) * (1 - 0.3 * ramp(0.86, 1.0, u)) * (0.8 + 0.2 * ramp(0.0, 0.3, u))
        return out * (shade * (1 + 0.28 * ramp(0.11, 0.04, v)))[:, None]
    tintas.append(barba)
    return '@%d' % (len(tintas) - 1)


filhotes = {'vaca': 'bezerro', 'porco': 'leitao', 'ovelha': 'cordeiro', 'cavalo': 'potro'}


def rx(a):
    return euler(a, 0, 0)


def solve3(hip, stifle, hock, foot, goal, share=0.94):
    u1, u2, u3 = stifle - hip, hock - stifle, foot - hock
    line = lambda f: u1 + rx(f) @ u2 + rx(f * (1 - share)) @ u3
    size = lambda f: np.linalg.norm(line(f))
    low = max(np.arange(-70, 1, 2.0), key=size)
    want, high = np.linalg.norm(goal - hip), 125.0
    if want >= size(low): f = low
    elif want <= size(high): f = high
    else:
        a, b = low, high
        for _ in range(26):
            f = (a + b) / 2
            if size(f) > want: a = f
            else: b = f
    turn = arc(line(f), goal - hip)
    return turn, turn @ rx(f), turn @ rx(f * (1 - share))


class Argila(Massa):
    def __init__(self, bicho, voxel=0.012, soft=0.045, smooth=5):
        super().__init__(voxel, soft)
        self.bicho, self.smooth = bicho, smooth

    def hops(self, a, b):
        def line(n):
            out = [n]
            while self.bicho.bones[n][1]:
                n = self.bicho.bones[n][1]
                out.append(n)
            return out
        one, two = line(a), line(b)
        meet = next(n for n in one if n in two)
        return one.index(meet) + two.index(meet)

    def weights(self, points):
        near = {}
        for s in self.shapes:
            if s.cut: continue
            d = s.distance(points)
            near[s.bone] = np.minimum(near[s.bone], d) if s.bone in near else d
        names = list(near)
        table = np.stack([near[n] for n in names], axis=1)
        table = np.exp(-(table - table.min(axis=1, keepdims=True)) / self.soft)
        owner = table.argmax(axis=1)
        for i, a in enumerate(names):
            for k, b in enumerate(names):
                if k != i and (self.hops(a, b) > 2 or a[-1] + b[-1] in ('ED', 'DE') and a[:-1] == b[:-1]): table[owner == i, k] = 0
        table[table < 0.04] = 0
        table /= table.sum(axis=1, keepdims=True)
        return {names[i]: table[:, i] for i in range(len(names))}

    def pinta(self, triangles, relax=1, **look):
        stains, self.stains = self.stains, []
        tones, self.tones = self.tones, {name: 'White' for name in self.tones}
        pile = self.mesh(triangles, relax=relax)
        self.stains, self.tones = stains, tones
        pile.colors = np.array([pele(self, **look)] * len(pile.faces), dtype=object)
        return pile

    def dress(self, points, faces, colors):
        pile = super().dress(points, faces, colors)
        names = list(pile.skins)
        table = np.stack([pile.skins[n] for n in names], axis=1)
        f = pile.faces
        a, b = np.concatenate([f[:, 0], f[:, 1], f[:, 2], f[:, 1], f[:, 2], f[:, 0]]), np.concatenate([f[:, 1], f[:, 2], f[:, 0], f[:, 0], f[:, 1], f[:, 2]])
        count = np.maximum(np.bincount(a, minlength=len(pile.points)), 1)[:, None]
        for _ in range(self.smooth):
            total = np.zeros_like(table)
            np.add.at(total, a, table[b])
            table = table * 0.45 + total / count * 0.55
        table[table < 0.03] = 0
        table /= np.maximum(table.sum(axis=1, keepdims=True), 1e-9)
        pile.skins = {n: table[:, i] for i, n in enumerate(names)}
        return pile


class Bicho(Fera):
    def __init__(self, name):
        super().__init__(name)
        self.chains, self.data, self.wings = {}, {}, {}

    def front(self, e, sole):
        self.chains['pernaF' + e] = ('F' + e, 'frente', vec(*sole))
        return self

    def hind(self, e, sole):
        self.chains['pernaT' + e] = ('T' + e, 'tras', vec(*sole))
        return self

    def bird(self, e, sole):
        self.chains['perna' + e] = (e, 'ave', vec(*sole))
        return self

    def foot_of(self, chain):
        leg, kind, sole = chain
        return ('pata' if kind == 'ave' else 'dedos') + leg

    def frames(self, pose):
        out, local, world = {}, {}, {}
        tilt = euler(*pose.tilt)
        at = lambda n: self.bones[n][0]
        for name, (pivot, parent) in self.bones.items():
            turn = euler(*pose.turns.get(name, (0, 0, 0)))
            up, origin = (tilt, tilt @ pivot + pose.move) if parent is None else (out[parent][0], out[parent][1] + out[parent][0] @ (pivot - at(parent)))
            if name in self.chains and pose.limp < 1:
                leg, kind, sole = self.chains[name]
                roll = rx(pose.pitch.get(leg, 0.0))
                place = sole + vec(*pose.feet.get(leg, (0, 0, 0)))
                if kind == 'ave':
                    knee, foot = 'canela' + leg, 'pata' + leg
                    goal = place + roll @ (at(foot) - sole)
                    one, two, _ = solve(origin, origin + at(knee) - pivot, origin + at(foot) - pivot, goal, vec(0, 0, -1))
                    world.update({name: one, knee: two, foot: roll})
                else:
                    shin, pastern, hoof = 'canela' + leg, 'pata' + leg, 'dedos' + leg
                    bend = roll @ rx(pose.pitch.get(leg + 'q', 0.0))
                    goal = place + roll @ (at(hoof) - sole) + bend @ (at(pastern) - at(hoof))
                    world.update({pastern: bend, hoof: roll})
                    if kind == 'frente':
                        one, two, _ = solve(origin, origin + at(shin) - pivot, origin + at(pastern) - pivot, goal, vec(0, 0, 1))
                        world.update({name: one, shin: two})
                    else:
                        one, two, three = solve3(origin, origin + at('joelho' + leg) - pivot, origin + at(shin) - pivot, origin + at(pastern) - pivot, goal)
                        world.update({name: one, 'joelho' + leg: two, shin: three})
            if name in self.wings: turn = self.wing_turn(name, pose, up)
            if name in world: turn = between(up.T @ world[name], turn, pose.limp)
            out[name] = (up @ turn, origin)
            local[name] = turn if parent is not None else tilt @ turn
        return out, local

    def wing_turn(self, name, pose, up):
        side = 1 if name.endswith('D') else -1
        open_, flap, bend = pose.turns.get('voo' + name[-1], pose.turns.get('voo', (0, 0, 0)))
        path, lag = self.wings[name]
        parent = self.bones[name][1]
        flat = np.diag([side, 1.0, 1.0])
        def world(key):
            if key not in self.wings: return np.eye(3)
            fan, lag = self.wings[key][0], self.wings[key][1]
            lift = np.diag([1.0, 1.0, 1.0]) if open_ <= 0 else euler(0, 0, flap * lag[0] - bend * lag[1])
            return lift @ between(np.eye(3), fan, max(0.0, min(1.0, open_)))
        return flat @ world(parent).T @ world(name) @ flat

    def posed(self, pose, offset=(0, 0, 0), yaw=0.0):
        made = super().posed(pose, offset, yaw)
        for (label, copy), (_, pile, _) in zip(made, self.parts):
            if hasattr(pile, 'uv'): copy.uv, copy.png = pile.uv, pile.png
        return made

    def grava(self, file=None, moves=None, folder='FAUNA'):
        file = file or self.name
        escreve(self, file)
        if self.data.get('piscar'): pisca(self)
        if not self.clips: return self
        names = list(self.bones)
        path = os.path.join(root, 'Assets/Ilhado/Modelos', folder, (moves or file) + '_mov.bytes')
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
        open(path, 'wb').write(out)
        print('MOVIMENTO', file, 'ossos', len(names), 'clipes', [(c[0], round(c[1], 2), round(c[3], 2)) for c in self.clips], len(out) // 1024, 'kB')
        return self

    def world(self, pose, bone, point):
        turn, base = self.frames(pose)[0][bone]
        return base + turn @ (vec(*point) - self.bones[bone][0])


def pisca(f):
    for name, seconds, loop, stride, poses in f.clips:
        n = len(poses)
        for i, pose in enumerate(poses):
            t = i / n * seconds
            close = 1.0 if name == 'morrer' and i > n * 0.6 else max([max(0.0, 1 - abs(t - at) / 0.16) for at in ((0.9, 2.7, 3.0) if seconds > 2.5 else ())] + [0.72 if name == 'descansar' else 0.0])
            for bone, axis in f.data['piscar'].items(): pose.turns[bone] = angulos(gira_em(axis, 62 * close))
    return f


def gira_em(axis, degrees):
    axis, a = unit(vec(*axis)), math.radians(degrees)
    k = np.array([[0, -axis[2], axis[1]], [axis[2], 0, -axis[0]], [-axis[1], axis[0], 0]])
    return np.eye(3) + k * math.sin(a) + k @ k * (1 - math.cos(a))


def angulos(r):
    return tuple(math.degrees(a) for a in (math.asin(max(-1, min(1, -r[1, 2]))), math.atan2(r[0, 2], r[2, 2]), math.atan2(r[1, 0], r[1, 1])))


def guarda_bicho(f, file=None, size=1024, like=None):
    if 'png' not in f.data:
        limpa(f)
        assa(f, file or f.name, size, like)
    os.makedirs(guardados, exist_ok=True)
    data = dict(name=file or f.name, root=f.root, bones=f.bones, chains=f.chains, data=f.data, wings=f.wings, parts=[(label, dict(pile.__dict__), bone) for label, pile, bone in f.parts])
    pickle.dump(data, open(guardados + 'gado_' + data['name'] + '.pickle', 'wb'))
    print('ESCULPIDO', data['name'], [(l, len(p.faces)) for l, p, _ in f.parts])
    return f


def abre_bicho(name, only=None):
    data = pickle.load(open(guardados + 'gado_' + name + '.pickle', 'rb'))
    f = Bicho(name)
    f.root, f.bones, f.chains, f.data, f.wings = data['root'], data['bones'], data['chains'], data['data'], data['wings']
    for label, fields, bone in data['parts']:
        pile = Pile()
        pile.__dict__.update(fields)
        f.part(label, pile, bone)
    return f


def esqueleto(f, b, legs=True):
    f.root = 'corpo'
    for name, parent in (('corpo', None), ('quadril', 'corpo'), ('peito', 'corpo'), ('pescoco', 'peito'), ('pescoco2', 'pescoco'), ('cabeca', 'pescoco2'), ('mandibula', 'cabeca')):
        f.bone(name, b[name], parent)
    f.bone('orelhaE', b['orelha'], 'cabeca', True)
    for i, c in enumerate(b['cauda']): f.bone('cauda%d' % (i + 1), c, 'quadril' if i == 0 else 'cauda%d' % i)
    if not legs: return f
    for name, parent in (('ombroF', 'peito'), ('pernaF', 'ombroF'), ('canelaF', 'pernaF'), ('pataF', 'canelaF'), ('dedosF', 'pataF'), ('pernaT', 'quadril'), ('joelhoT', 'pernaT'), ('canelaT', 'joelhoT'), ('pataT', 'canelaT'), ('dedosT', 'pataT')):
        for s, e in lados: f.bone(name + e, (s * b[name][0], b[name][1], b[name][2]), parent if parent in ('peito', 'quadril') else parent + e)
    for s, e in lados:
        f.front(e, (s * b['pontaF'][0], 0, b['pontaF'][1]))
        f.hind(e, (s * b['pontaT'][0], 0, b['pontaT'][1]))
    return f


def curva(points, count):
    points = np.array(points, float)
    n = len(points)
    out = []
    for t in np.linspace(0, n - 1, count):
        i = min(int(t), n - 2)
        u = t - i
        p = [points[max(0, min(n - 1, j))] for j in (i - 1, i, i + 1, i + 2)]
        out.append(0.5 * (2 * p[1] + (p[2] - p[0]) * u + (2 * p[0] - 5 * p[1] + 4 * p[2] - p[3]) * u * u + (3 * p[1] - p[0] - 3 * p[2] + p[3]) * u ** 3))
    return np.array(out)


def orelha(pile, base, tip, wide, tone, inner, bone, face=(0, 0, 1), cup=0.5, thick=0.01, rows=6, droop=(0, 0, 0), shape=(0.55, 0.95, 1.0, 0.78, 0.42, 0.06), side=True):
    for s in ((-1, 1) if side else (1,)):
        flat = np.diag([s, 1.0, 1.0])
        a, b, look, drop = flat @ vec(*base), flat @ vec(*tip), flat @ vec(*face), flat @ vec(*droop)
        axis = unit(b - a)
        look = unit(look - axis * (look @ axis))
        across = np.cross(axis, look)
        grid = []
        for i in range(rows):
            t = i / (rows - 1)
            c = a + (b - a) * t + drop * t * t
            w = wide * np.interp(t, np.linspace(0, 1, len(shape)), shape)
            grid.append([c + across * w * u + look * w * cup * (u * u - 0.5) for u in np.linspace(-1, 1, 5)])
        grid = np.array(grid)
        normal = np.cross(grid[1, 2] - grid[0, 2], grid[0, 3] - grid[0, 1])
        ahead = normal @ look > 0
        pile.sheet(grid, inner if ahead else tone, bone + ('E' if s < 0 else 'D') if side else bone, thick, 70, tone if ahead else inner)
    return pile


def pena(pile, base, way, up, long, wide, tone, bone, bend=0.0, thick=0.16, shape=((0, 0.35), (0.3, 1.0), (0.72, 0.9), (1.0, 0.12)), tip=None, side=0.0):
    way, base = unit(vec(*way)), vec(*base)
    up = unit(vec(*up) - way * (vec(*up) @ way))
    across = np.cross(up, way)
    points, faces = [], []
    for t, w in shape:
        c = base + way * long * t + up * bend * long * t * t + across * side * long * t * t
        h = wide * w * thick + 0.0006
        points += [c + across * wide * w - up * h * 0.5, c + up * h, c - across * wide * w - up * h * 0.5, c - up * h * 0.9]
    n = len(shape)
    for i in range(n - 1):
        for k in range(4):
            a, b, c, d = i * 4 + k, i * 4 + (k + 1) % 4, i * 4 + 4 + k, i * 4 + 4 + (k + 1) % 4
            faces += [(a, c, d), (a, d, b)]
    faces += [(0, 1, 2), (0, 2, 3), (4 * n - 4, 4 * n - 2, 4 * n - 3), (4 * n - 4, 4 * n - 1, 4 * n - 2)]
    points, faces = np.array(points), np.array(faces)
    normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    volume = np.sum(normal * (points[faces[:, 0]] - points.mean(axis=0)))
    if volume < 0: faces = faces[:, ::-1]
    color = barbas(base, way, across, long, wide, tone, tip)
    return pile.raw(points, faces, color, bone, 50)


def olho(pile, m, origin, way, r, bone, iris='WoodDark', lid='Black', deep=0.5, tall=1.0, open_=0.36, tilt=-10, long=1.15, back=None, layer=None, glint=True, blink=None):
    for s in (-1, 1):
        flat = np.diag([s, 1.0, 1.0])
        spot, n = onto(m, flat @ vec(*origin), flat @ vec(*way), 0.0, 0.6, layer)
        frame = facing(n)
        c = spot - n * r * deep
        size = vec(r * long, r * tall, r)
        pile.sphere(c, size, 'EyeBlack', bone, frame @ rx(90), 5, 10)
        if iris:
            pile.sphere(c + n * r * 0.52, (r * 0.7, r * 0.7 * tall, r * 0.56), iris, bone, frame, 4, 9)
            pile.sphere(c + n * r * 0.72, (r * 0.44, r * 0.46 * tall, r * 0.42), 'EyeBlack', bone, frame, 4, 8)
        if glint: pile.sphere(c + frame @ (vec(-s * 0.22 * r, 0.34 * r * tall, 0.94 * r)), (r * 0.17, r * 0.17, r * 0.12), 'White', bone, frame, 3, 6)
        if lid:
            turn, name = frame @ euler(0, 0, s * tilt) @ rx(-14), bone
            if blink is not None:
                name = 'palpebra' + ('E' if s < 0 else 'D')
                blink.bone(name, c, bone)
                blink.data.setdefault('piscar', {})[name] = tuple(np.cross(turn[:, 1], n))
            pile.sphere(c, size * 1.17, lid, name, turn, 4, 10, False, 0.0, open_, 0.12)
    return pile


def casco(m, x, sole, pastern, r, bone, tone='Soot', split=False, tall=None, spread=0.0):
    side = math.copysign(1, x)
    tall = pastern[1] * 0.5 if tall is None else tall
    m.on('casco', tone)
    for u in ((-1, 1) if split else (0,)):
        w = r * (0.56 if split else 1.0)
        off = u * r * 0.52
        top = vec(x + off * 0.85, tall, mix((0, 0, sole - r * 0.9), (0, 0, pastern[2]), 0.25)[2])
        low = vec(x + off, w * 0.1, sole - r * (1.05 if not split else 0.85))
        m.cone(top, low, w * 0.84, w * 1.06, bone, 0.008)
        if split: m.cone(low, low + vec(-u * w * 0.25, 0, r * 0.55), w * 0.95, w * 0.55, bone, 0.01)
    m.box((x, -0.25, sole), (r * 3, 0.25, r * 5), bone, 0.002, None, 0.0, cut=True)
    m.on('pele')
    return m


def corta_chao(m, layer, bone, x, z, size=0.2):
    m.on(layer)
    return m.box((x, -0.25, z), (size, 0.25, size), bone, 0.002, None, 0.0, cut=True)


def encolhe(f, name, body, leg, head, hip, girth=1.0, muzzle=0.9, pitch=45, tail=1.0, limb=1.15, neck=1.0):
    limpa(f)
    assa(f, name)
    old = {n: p.copy() for n, (p, _) in f.bones.items()}
    parents = {n: q for n, (_, q) in f.bones.items()}
    legs = ('perna', 'joelho', 'canela', 'pata', 'dedos', 'ombro')
    new = {}
    top = leg * hip
    for n, p in old.items():
        q = parents[n]
        if n.startswith(legs):
            new[n] = vec(p[0] * body * girth, p[1] * leg if p[1] <= hip else top + (p[1] - hip) * body, p[2] * body)
        elif n in ('corpo', 'quadril', 'peito'): new[n] = vec(p[0], top + (p[1] - hip) * body if p[1] > hip else p[1] * leg, p[2] * body)
        else:
            rate = head if q in ('cabeca', 'mandibula') else body * tail if n.startswith('cauda') and q != 'quadril' else body * neck
            new[n] = new[q] + (p - old[q]) * rate
    follow = {'pescoco': 'pescoco2', 'pescoco2': 'cabeca'}
    for e in 'ED':
        for a, b in (('pernaF', 'canelaF'), ('canelaF', 'pataF'), ('pataF', 'dedosF'), ('pernaT', 'joelhoT'), ('joelhoT', 'canelaT'), ('canelaT', 'pataT'), ('pataT', 'dedosT')): follow[a + e] = b + e
    maps = {}
    for n in old:
        if n in follow:
            v, w = old[follow[n]] - old[n], new[follow[n]] - new[n]
            axis, wide = unit(v), body * (limb if n.startswith(legs) else 1.0)
            maps[n] = arc(v, w) @ (np.eye(3) * wide + np.outer(axis, axis) * (np.linalg.norm(w) / np.linalg.norm(v) - wide))
        elif n in ('cabeca', 'mandibula'):
            axis = rx(pitch) @ vec(0, 0, 1)
            maps[n] = head * (np.eye(3) + np.outer(axis, axis) * (muzzle - 1))
        elif n.startswith(('orelha', 'palpebra')): maps[n] = np.eye(3) * head
        elif n.startswith('dedos'): maps[n] = np.diag([body * limb, leg, body * limb])
        elif n.startswith('cauda'): maps[n] = np.eye(3) * body * tail
        else: maps[n] = np.diag([body * girth, body, body])
    for label, pile, bone in f.parts:
        skins = pile.skins if bone is None else {bone: np.ones(len(pile.points))}
        out, spun = np.zeros_like(pile.points), np.zeros_like(pile.normals)
        for n, w in skins.items():
            out += w[:, None] * (new[n] + (pile.points - old[n]) @ maps[n].T)
            spun += w[pile.faces][:, :, None] * (pile.normals @ np.linalg.inv(maps[n]))
        pile.points, pile.normals = out, unit(spun)
    f.bones = {n: (new[n], parents[n]) for n in old}
    for key, (leg_, kind, sole) in list(f.chains.items()):
        hoof = 'dedos' + leg_
        f.chains[key] = (leg_, kind, vec(new[hoof][0], 0, new[hoof][2] + (sole[2] - old[hoof][2]) * body * limb))
    for key in ('boca',):
        if key in f.data:
            bone, p = f.data[key]
            f.data[key] = (bone, new[bone] + maps[bone] @ (vec(*p) - old[bone]))
    low = min(pile.points[:, 1].min() for _, pile, _ in f.parts)
    print('FILHOTE', name, 'mais baixo %.3f' % low)
    f.name = name
    return f


def repinta(pile, old, new, where):
    spots = where(pile.points[pile.faces].mean(axis=1)) & (pile.colors == old)
    pile.colors[spots] = new
    return pile


def gira(made, frame, offset):
    out = []
    for label, pile in made:
        copy = Pile()
        copy.points, copy.faces, copy.colors, copy.normals, copy.skins = pile.points @ frame.T + vec(*offset), pile.faces, pile.colors, pile.normals @ frame.T, {}
        if hasattr(pile, 'uv'): copy.uv, copy.png = pile.uv, pile.png
        out.append((label, copy))
    return out


def mostra(f, name=None, hide=(), pose=None, size=(1900, 1000), lens=70, more=()):
    made = [(l, p) for l, p in f.posed(pose or Pose()) if l not in hide]
    cloud = np.concatenate([p.points for _, p in made])
    mid = (cloud.min(axis=0) + cloud.max(axis=0)) / 2
    made = gira(made, np.eye(3), -mid)
    wide = np.ptp(cloud, axis=0)
    w, h = max(wide[0], wide[2]) * 1.06, max(wide[1], wide[0] * 0.9) * 1.1
    groups, spots = [], [(0, 0, -90), (1, 0, -35), (2, 0, 0), (0, 1, 180), (1, 1, 140), (2, 1, None)]
    for i, j, yaw in spots:
        frame = euler(0, yaw, 0) if yaw is not None else euler(0, 0, 90) @ euler(-90, 0, 0) if False else euler(0, 0, -90) @ euler(-90, 0, 0)
        groups.append(gira(made, frame, ((1 - i) * w, (0.5 - j) * h, 0)))
    far = max(w * 1.5, h * 1.9) * lens / 18.0 * 1.06
    path = shots + 'gado_%s.png' % (name or f.name)
    scene_shot(path, groups, (0, far * 0.16, far), (0, 0, 0), lens, size, 'estudio', floor=False)
    return path


def retrato(f, name, look, span, angles=(-35, 0, -90), hide=(), pose=None, size=(1800, 620), pitch=0.12, lens=70):
    made = [(l, p) for l, p in f.posed(pose or Pose()) if l not in hide]
    made = gira(made, np.eye(3), -vec(*look))
    groups = [gira(made, euler(0, a, 0), (((len(angles) - 1) / 2 - i) * span * 1.05, 0, 0)) for i, a in enumerate(angles)]
    path = shots + 'gado_%s.png' % name
    far = span * len(angles) / 2 * lens / 18.0
    scene_shot(path, groups, (0, far * pitch, far), (0, 0, 0), lens, size, 'estudio', floor=False)
    return path


def rolo(f, name, clips=None, count=8, hide=(), size=(1900, 250), gap=None, angle=90, look=None):
    strips = []
    for clip, seconds, loop, stride, poses in f.clips:
        if clips and clip not in clips: continue
        n = len(poses)
        picks = [poses[int(round(i * (n if loop else n - 1) / (count if loop else count - 1))) % n] for i in range(count)]
        groups, turn = [], math.radians(angle)
        cloud = np.concatenate([p.points for l, p in f.posed(Pose()) if l not in hide])
        width = (np.ptp(cloud, axis=0)[2] * 1.02 if gap is None else gap)
        side = vec(math.cos(turn), 0, -math.sin(turn))
        for i, pose in enumerate(picks): groups.append([(l, p) for l, p in f.posed(pose, side * ((count - 1) / 2 - i) * width) if l not in hide])
        high = cloud[:, 1].max() * 0.5 if look is None else look
        span = width * count / 2 * 1.02
        d = unit(vec(math.sin(turn), 0.12, math.cos(turn)))
        path = shots + 'gado_%s_%s.png' % (name, clip)
        scene_shot(path, groups, vec(0, high, 0) + d * span * 60 / 18.0, (0, high, 0), 60, size, 'estudio')
        strips.append(path)
    return strips


def escorrega(f):
    for clip, seconds, loop, stride, poses in f.clips:
        if not stride: continue
        n, worst, low = len(poses), 0.0, 9.0
        for chain in f.chains.values():
            foot, marks = f.foot_of(chain), []
            for i, pose in enumerate(poses):
                marks.append(f.world(pose, foot, chain[2]) + vec(0, 0, stride * i / n))
            low = min(low, min(q[1] for q in marks))
            limit = 0.012 * max(0.25, f.data.get('k', 1.0))
            for i in range(n - 1):
                if marks[i][1] < limit and marks[i + 1][1] < limit: worst = max(worst, abs(marks[i + 1][2] - marks[i][2]))
        print('PASSO', f.name, clip, 'velocidade %.2f' % (stride / seconds), 'escorrega %.3f' % worst, 'mais baixo %.3f' % low)
