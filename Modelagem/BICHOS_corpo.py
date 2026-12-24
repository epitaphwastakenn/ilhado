from BICHOS_kit import *
import random as sorte

lados = ((-1, 'E'), (1, 'D'))
joined = {'quadril': ('tronco', 'coxaE', 'coxaD'), 'tronco': ('quadril', 'peito'), 'peito': ('tronco', 'cabeca', 'bracoE', 'bracoD'), 'cabeca': ('peito', 'mandibula'), 'mandibula': ('cabeca',)}
for lado in 'ED': joined.update({'braco' + lado: ('peito', 'antebraco' + lado), 'antebraco' + lado: ('braco' + lado, 'mao' + lado), 'mao' + lado: ('antebraco' + lado, 'dedos' + lado), 'dedos' + lado: ('mao' + lado,), 'coxa' + lado: ('quadril', 'canela' + lado), 'canela' + lado: ('coxa' + lado, 'pe' + lado), 'pe' + lado: ('canela' + lado,)})


def mix(a, b, t):
    return vec(*a) + (vec(*b) - vec(*a)) * t


def slab(axis, low, high):
    return lambda p: np.minimum(p[:, axis] - low, high - p[:, axis])


def along(a, b, low, high):
    a, b = vec(*a), vec(*b)
    size = np.linalg.norm(b - a)
    axis = (b - a) / size
    return lambda p: np.minimum((p - a) @ axis - low * size, high * size - (p - a) @ axis)


def both_of(*fields):
    return lambda p: np.min(np.stack([f(p) for f in fields]), axis=0)


def any_of(*fields):
    return lambda p: np.max(np.stack([f(p) for f in fields]), axis=0)


def opposite(field):
    return lambda p: -field(p)


def ragged(field, seed=1, size=0.05, depth=0.02):
    random = np.random.default_rng(seed)
    waves = [(unit(random.normal(0, 1, 3)) * random.uniform(0.8, 1.9) * math.tau / size / 2, random.uniform(0, math.tau)) for _ in range(5)]
    return lambda p: field(p) + sum(np.sin(p @ k + f) for k, f in waves) * depth / 2.6


def without_crumbs(count, faces, least=16):
    owner = list(range(count))

    def find(i):
        while owner[i] != i:
            owner[i] = owner[owner[i]]
            i = owner[i]
        return i

    for a, b, c in faces.tolist():
        owner[find(b)] = find(a)
        owner[find(c)] = find(a)
    group = np.array([find(f[0]) for f in faces.tolist()])
    names, sizes = np.unique(group, return_counts=True)
    return np.isin(group, names[sizes >= min(least, sizes.max())])


class Massa(Clay):
    def __init__(self, voxel=0.011, soft=0.045):
        super().__init__(voxel, soft)
        self.names, self.tones, self.joins, self.stains, self.now = [], {}, {}, [], None

    def on(self, name, tone=None, k=0.0):
        if name not in self.names:
            self.names.append(name)
            self.joins[name] = k
        if tone: self.tones[name] = tone
        self.now = name
        return self

    def put(self, shape, both):
        for s in [shape, shape.mirrored()] if both else [shape]:
            s.layer = self.now
            self.shapes.append(s)
        return self

    def of(self, name, bones=None):
        return [s for s in self.shapes if s.layer == name and not s.cut and (bones is None or s.bone in bones)]

    def cover(self, source, name, tone, bones, grow=0.02, k=None, blend=0.0):
        self.on(name, tone, blend)
        for s in self.of(source, bones):
            d = dict(s.data)
            g = grow(s) if callable(grow) else grow
            if s.kind == 'cone': d['ra'], d['rb'] = d['ra'] + g, d['rb'] + g
            else:
                d['s'] = d['s'] + g
                if s.kind == 'box': d['round'] = min(d['round'] + g, float(np.min(d['s'])))
            self.put(Shape(s.kind, d, s.k if k is None else k, s.bone), False)
        return self

    def level(self, name, p):
        total = None
        for s in self.shapes:
            if s.layer != name: continue
            d = s.distance(p)
            if s.cut: total = d * 0 + 1.0 if total is None else -smooth_min(-total, d, s.k)
            else: total = d if total is None else smooth_min(total, d, s.k)
        return total

    def value(self, p):
        total = None
        for name in self.names:
            d = self.level(name, p)
            if d is not None: total = d if total is None else smooth_min(total, d, self.joins[name])
        return total

    def owner(self, name, rest=None):
        mine = (name,) if isinstance(name, str) else name
        rest = [n for n in (self.names if rest is None else rest) if n not in mine and self.of(n)]
        def field(p):
            if not rest: return np.ones(len(p))
            return np.min(np.stack([self.level(n, p) for n in rest]), axis=0) - np.min(np.stack([self.level(n, p) for n in mine]), axis=0)
        return field

    def gradient(self, p, h=0.004):
        shape = p.shape
        p = p.reshape(-1, 3)
        steps = np.concatenate([np.eye(3), -np.eye(3)]) * h
        v = self.value((p[None] + steps[:, None]).reshape(-1, 3)).reshape(6, -1)
        return unit((v[:3] - v[3:]).T).reshape(shape)

    def near(self, name, bones):
        def field(p):
            mine, rest = self.of(name, bones), [s for s in self.of(name) if s.bone not in bones]
            if not rest: return np.ones(len(p))
            return np.min(np.stack([s.distance(p) for s in rest]), axis=0) - np.min(np.stack([s.distance(p) for s in mine]), axis=0)
        return field

    def stain(self, name, tone, field):
        self.stains.append((name, tone, field))
        return self

    def mesh(self, triangles, symmetric=False, relax=1, tighten=3, fine=4.5):
        low, high = self.bounds()
        n = np.ceil((high - low) / self.voxel).astype(int) + 1
        axes = [low[i] + np.arange(n[i]) * self.voxel for i in range(3)]
        step = 4
        coarse = [axes[i][0] + (np.arange(-(-n[i] // step)) * step + (step - 1) / 2) * self.voxel for i in range(3)]
        rough = self.value(np.stack(np.meshgrid(*coarse, indexing='ij'), axis=-1))
        for i in range(3): rough = np.repeat(rough, step, axis=i)
        field = rough[:n[0], :n[1], :n[2]].astype(np.float32)
        close = np.argwhere(np.abs(field) < self.voxel * step * 1.7)
        for part in np.array_split(close, max(1, len(close) // 200000)): field[part[:, 0], part[:, 1], part[:, 2]] = self.value(np.stack([axes[i][part[:, i]] for i in range(3)], axis=-1))
        grid = openvdb.FloatGrid(self.voxel * 4)
        grid.copyFromArray(field)
        points, quads = grid.convertToQuads(isovalue=0.0)
        points = points.astype(float) * self.voxel + low
        points, faces = decimated(points, quads, triangles, relax)
        for _ in range(tighten): points -= np.clip(self.value(points), -self.voxel, self.voxel)[:, None] * self.gradient(points)
        if symmetric: points, faces = mirrored_half(points, faces, self.voxel * 0.5)
        base = self.tones[self.names[0]]
        colors = np.array([base] * len(faces), dtype=object)

        def pull(spots):
            for _ in range(2): spots = spots - np.clip(self.value(spots), -self.voxel, self.voxel)[:, None] * self.gradient(spots)
            return spots

        jobs = []
        for i, name in enumerate(self.names):
            under = [n for n in self.names[:i] if self.tones[n] != self.tones[name]]
            if under and self.of(name): jobs.append((self.tones[name], self.owner(name, under), fine * 1.5))
        for name, tone, paint in self.stains: jobs.append((tone, both_of(paint, self.owner(name)), fine))
        for tone, paint, size in jobs:
            points, faces, colors = refined(points, faces, colors, paint, pull, self.voxel * size, 2)
            points, faces, colors = stained(points, faces, colors, paint(points), tone)
        for _ in range(2): points -= np.clip(self.value(points), -self.voxel, self.voxel)[:, None] * self.gradient(points)
        keep = without_crumbs(len(points), faces)
        return self.dress(points, faces[keep], colors[keep])

    def dress(self, points, faces, colors):
        flat = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
        keep = np.linalg.norm(flat, axis=1) > 1e-9
        faces, colors, flat = faces[keep], colors[keep], unit(flat[keep])
        normals = self.gradient(points)
        corner = normals[faces]
        middle = points[faces].mean(axis=1, keepdims=True)
        inner = points[faces] * 0.72 + middle * 0.28
        sampled = self.gradient(inner.reshape(-1, 3)).reshape(-1, 3, 3)
        sharp = np.sum(corner * sampled, axis=-1) < 0.86
        corner = np.where(sharp[..., None], sampled, corner)
        bad = np.sum(corner * flat[:, None, :], axis=-1) < 0.35
        corner = np.where(bad[..., None], np.broadcast_to(flat[:, None, :], corner.shape), corner)
        return Pile().add(points, faces, colors, corner, self.weights(points))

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
        for i, name in enumerate(names):
            close = joined.get(name)
            if close is None: continue
            for k, rest in enumerate(names):
                if k != i and rest in joined and rest not in close: table[owner == i, k] = 0
        table[table < 0.04] = 0
        table /= table.sum(axis=1, keepdims=True)
        return {names[i]: table[:, i] for i in range(len(names))}


class Corpo(Model):
    def __init__(self, name, folder='DEADZONE', hip=0.87, knee=0.47, ankle=0.1, waist=0.98, chest=1.13, neck=1.36, top=1.85, shoulder=(0.205, 1.275, -0.01), elbow=(0.262, 1.02, -0.02), wrist=(0.28, 0.785, 0.005), stance=0.11, arms=32, legs=5):
        super().__init__(name)
        self.folder, self.sealed, self.baked, self.spread = folder, set(), False, (arms, legs)
        self.m = dict(hip=hip, knee=knee, ankle=ankle, waist=waist, chest=chest, neck=neck, top=top, shoulder=shoulder, elbow=elbow, wrist=wrist, stance=stance)
        self.bone('quadril', (0, hip, 0))
        self.bone('tronco', (0, waist, 0), 'quadril')
        self.bone('peito', (0, chest, 0), 'tronco')
        self.bone('cabeca', (0, neck, 0.0), 'peito')
        self.bone('mandibula', (0, neck + 0.16, 0.02), 'cabeca')
        for s, e in lados:
            root_, top_ = vec(s * shoulder[0], shoulder[1], shoulder[2]), vec(s * stance, hip - 0.02, 0)
            arm = lambda *p: root_ + euler(0, 0, s * arms) @ (vec(s * p[0], p[1], p[2]) - root_)
            leg = lambda *p: top_ + euler(0, 0, s * legs) @ (vec(s * p[0], p[1], p[2]) - top_)
            self.bone('braco' + e, root_, 'peito')
            self.bone('antebraco' + e, arm(*elbow), 'braco' + e)
            self.bone('mao' + e, arm(*wrist), 'antebraco' + e)
            self.bone('dedos' + e, arm(wrist[0], wrist[1] - 0.085, wrist[2] + 0.005), 'mao' + e)
            self.bone('coxa' + e, top_, 'quadril')
            self.bone('canela' + e, leg(stance + 0.012, knee, 0.015), 'coxa' + e)
            self.bone('pe' + e, leg(stance + 0.014, ankle, -0.01), 'canela' + e)

    def at(self, bone):
        return self.bones[bone][0]

    def limb(self, s):
        e = 'E' if s < 0 else 'D'
        return e, self.at('braco' + e), self.at('antebraco' + e), self.at('mao' + e), self.at('coxa' + e), self.at('canela' + e), self.at('pe' + e)

    def wear(self, look, body=None, glow=None, kind='corpo', sealed=False):
        if sealed: self.sealed.add(look)
        if body is not None: self.part(kind + ';' + look + (';fechado' if sealed else ''), body)
        if glow is not None and len(glow.faces): self.part(('brilho' if kind == 'corpo' else 'olhos') + ';' + look, glow)
        return self

    def bake(self):
        if self.baked: return self
        self.baked = True
        arms, legs = self.spread
        turns = {}
        for s, e in lados: turns.update({'braco' + e: (0, 0, -s * arms), 'coxa' + e: (0, 0, -s * legs), 'pe' + e: (0, 0, s * legs)})
        frames = pose_frames(self.bones, turns)
        self.parts = [(label, pose_pile(pile, self.bones, turns), bone) for label, pile, bone in self.parts]
        self.bones = {name: (frames(name)[1], parent) for name, (_, parent) in self.bones.items()}
        return self

    def finish(self, shots=True):
        self.bake()
        plain = dict(self.bones)
        made = self.build()
        for obj in made:
            if obj.type == 'EMPTY' and obj.name in plain: obj.name = 'osso;' + obj.name
        export(self.folder + '/' + self.name, made)
        return made


def flesh(m, body, skin='RotSkin', lean=1.0, layer='pele', arms=True, legs=True, belly=0.0):
    at = body.at
    q = body.m
    m.on(layer, skin)
    chest, waist, hip, neck = q['chest'], q['waist'], q['hip'], q['neck']
    wide = q['shoulder'][0]
    m.box((0, chest + 0.075, 0.0), (wide * 0.82 * lean, 0.115, 0.108 * lean), 'peito', 0.05, None, 0.085)
    m.ball((0, chest + 0.13, -0.045), (wide * 0.8 * lean, 0.09, 0.085), 'peito', 0.06)
    m.ball((0, waist + 0.03, 0.004 + belly * 0.4), (0.13 * lean + belly * 0.4, 0.125, 0.096 * lean + belly), 'tronco', 0.06)
    m.ball((0, hip + 0.015, -0.004), (0.15 * lean, 0.09, 0.115 * lean), 'quadril', 0.06)
    m.cone((wide * 0.82, q['shoulder'][1] + 0.005, -0.015), (0.045, neck - 0.005, -0.02), 0.05, 0.05, 'peito', 0.05, True)
    for s, e in lados:
        if arms:
            a, b, c = at('braco' + e), at('antebraco' + e), at('mao' + e)
            m.ball(a + (s * 0.004, -0.004, 0), (0.07 * lean, 0.072 * lean, 0.07 * lean), 'braco' + e, 0.04)
            m.cone(a, b, 0.062 * lean, 0.046 * lean, 'braco' + e, 0.03)
            m.ball(mix(a, b, 0.42) + (s * 0.002, 0, 0.012), (0.054 * lean, 0.085, 0.056 * lean), 'braco' + e, 0.03)
            m.cone(b, c, 0.047 * lean, 0.034 * lean, 'antebraco' + e, 0.025)
            m.ball(mix(b, c, 0.28) + (s * 0.004, 0, 0.004), (0.05 * lean, 0.075, 0.053 * lean), 'antebraco' + e, 0.03)
        if legs:
            a, b, c = at('coxa' + e), at('canela' + e), at('pe' + e)
            m.cone(a, b, 0.094 * lean, 0.064 * lean, 'coxa' + e, 0.04)
            m.ball(b + (0, 0.0, 0.012), (0.063 * lean, 0.06, 0.063 * lean), 'canela' + e, 0.03)
            m.cone(b, c, 0.06 * lean, 0.044 * lean, 'canela' + e, 0.03)
            m.ball(mix(b, c, 0.3) + (0, 0, -0.022), (0.055 * lean, 0.1, 0.055 * lean), 'canela' + e, 0.04)
    return m


def fold(m, a, b, t, radius, bone, thick=0.022, tilt=0.0, turn=0.0, k=0.02, flat=1.0):
    frame = facing(vec(*b) - vec(*a), (0, 0, 1) if abs(unit(vec(*b) - vec(*a))[1]) > 0.7 else (0, 1, 0)) @ euler(tilt, turn)
    return m.ball(mix(a, b, t), (radius, radius * flat, thick), bone, k, frame)


def notches(m, center, radius, y, bone, count=7, seed=1, deep=0.07, wide=0.03, flat=1.0, k=0.004, arc=(0, 360)):
    random = sorte.Random(seed)
    center = vec(*center)
    for i in range(count):
        a = math.radians(arc[0] + (arc[1] - arc[0]) * (i + random.uniform(0.2, 0.8)) / count)
        d = vec(math.sin(a), 0, math.cos(a) * flat)
        tall = deep * random.uniform(0.5, 1.15)
        base = vec(center[0], y, center[2]) + d * radius
        m.cone(base - (0, 0.02, 0), base + (0, tall, 0) - d * 0.01, wide * random.uniform(0.8, 1.2), 0.003, bone, k, cut=True)
    return m


def hand(pile, body, side, skin='RotSkin', nail='Bone', scale=1.0, curl=28, spread=1.0, length=1.0, claw=0.026, dark=None, triangles=460, palm=1.0, fingers=4, missing=(), seed=1, glove=False, wrist=0.034):
    s = side
    e = 'E' if s < 0 else 'D'
    slim, wrist, elbow = wrist, body.at('mao' + e), body.at('antebraco' + e)
    down = unit(wrist - elbow)
    ahead = unit(vec(0, 0, 1) - down * down[2])
    inside = unit(np.cross(down, ahead)) * 1.0
    if inside[0] * s > 0: inside = -inside
    m = Massa(0.0062 * scale, 0.022 * scale)
    m.on('pele', skin)
    P = lambda d, z, i: wrist + (down * d + ahead * z + inside * i) * scale
    m.cone(P(-0.03, 0, 0), P(0.02, 0.002, 0), slim * scale, slim * scale, 'mao' + e, 0.02)
    m.ball(P(0.052, 0.002, 0.002), np.array([0.026, 0.046, 0.044]) * scale * (palm, 1, palm), 'mao' + e, 0.03 * scale, np.stack([inside, down, ahead], axis=1))
    knuckles = []
    for i in range(fingers):
        u = i - (fingers - 1) / 2
        z = -u * 0.0235 * palm * (4 / fingers)
        reach = (1.0 - 0.09 * abs(u - 0.4)) * length
        bend = math.radians(curl * (0.8 + 0.12 * i))
        fan = -u * 0.1 * spread
        base = P(0.082 - abs(u) * 0.004, z, 0.0)
        d1 = unit(down * math.cos(bend * 0.5) + inside * math.sin(bend * 0.5) + ahead * fan)
        d2 = unit(down * math.cos(bend * 1.5) + inside * math.sin(bend * 1.5) + ahead * fan * 1.2)
        d3 = unit(down * math.cos(bend * 2.2) + inside * math.sin(bend * 2.2) + ahead * fan * 1.2)
        fat = 0.0145 * (4 / fingers) ** 0.6
        if i in missing:
            tip = base + d1 * 0.018 * scale
            m.cone(base, tip, fat * 1.02 * scale, fat * 0.95 * scale, 'dedos' + e, 0.012 * scale)
            pile.spike(tip, tip + d1 * 0.016 * scale, 0.0065 * scale, 'Bone', 'dedos' + e, 6)
            continue
        one = base + d1 * 0.04 * reach * scale
        two = one + d2 * 0.032 * reach * scale
        three = two + d3 * 0.024 * reach * scale
        m.cone(base, one, fat * 1.04 * scale, fat * scale, 'dedos' + e, 0.012 * scale)
        m.ball(one, fat * 1.1 * scale, 'dedos' + e, 0.006 * scale)
        m.cone(one, two, fat * 0.96 * scale, fat * 0.9 * scale, 'dedos' + e, 0.005 * scale)
        m.cone(two, three, fat * 0.9 * scale, fat * 0.74 * scale, 'dedos' + e, 0.005 * scale)
        knuckles.append((three, d3, inside))
    bend = math.radians(curl * 0.7)
    base = P(0.034, 0.034, 0.004)
    d1 = unit(down * 0.72 + ahead * 0.72 + inside * 0.25)
    d2 = unit(down * 0.95 + ahead * (0.35 - bend * 0.3) + inside * (0.3 + bend * 0.5))
    one = base + d1 * 0.036 * scale * length
    two = one + d2 * 0.032 * scale * length
    m.cone(base, one, 0.0185 * scale, 0.016 * scale, 'mao' + e, 0.018 * scale)
    m.cone(one, two, 0.0158 * scale, 0.0118 * scale, 'dedos' + e, 0.006 * scale)
    knuckles.append((two, d2, inside))
    if dark: m.stain('pele', dark, ragged(lambda p: (p - P(0.088, 0, 0)) @ down, seed, 0.05 * scale, 0.02 * scale))
    pile.join(m.mesh(triangles))
    if not glove:
        for tip, d, i in knuckles: pile.spike(tip - d * 0.004 * scale, tip + unit(d + i * 0.35) * claw * scale, 0.0098 * scale, nail, 'dedos' + e, 6, tuple(-i * 0.003 * scale), 70, False, 3, 0.7)
    return pile


def foot(pile, body, side, skin='RotSkin', nail='Bone', scale=1.0, triangles=360, dark=None, claw=0.012, toes=4, long=1.0, shin=0.045):
    e = 'E' if side < 0 else 'D'
    a = body.at('pe' + e)
    m = Massa(0.0075 * scale, 0.03)
    m.on('pele', skin)
    x = a[0]
    turn = side * 0.02 * scale
    m.cone(a + (0, 0.05, 0.0), a + (0, -0.01, 0.0), shin * scale, shin * 1.02 * scale, 'canela' + e, 0.03)
    m.ball((x, 0.045 * scale, a[2] - 0.022 * scale), np.array([0.045, 0.043, 0.05]) * scale, 'pe' + e, 0.03)
    m.cone((x, 0.07 * scale, a[2] + 0.02 * scale), (x + turn, 0.032 * scale, a[2] + 0.125 * scale * long), 0.045 * scale, 0.03 * scale, 'pe' + e, 0.03)
    m.ball((x + turn, 0.031 * scale, a[2] + 0.112 * scale * long), np.array([0.054, 0.029, 0.045]) * scale, 'pe' + e, 0.03)
    tips = []
    for i in range(toes):
        u = i / max(1, toes - 1)
        w = (0.022 if i == 0 else 0.0155 - 0.0012 * i) * scale * (4 / toes) ** 0.5
        px = x + turn - side * (0.037 - 0.076 * u) * scale
        pz = a[2] + (0.158 - 0.034 * u * u) * scale * long
        m.cone((px, 0.026 * scale, pz - 0.035 * scale), (px, w * 0.98, pz), w, w * 0.92, 'pe' + e, 0.008)
        tips.append((px, w, pz))
    m.box((x, -0.05, 0.05), (0.3, 0.05, 0.5), 'pe' + e, 0.004, None, 0.0, cut=True)
    if dark: m.stain('pele', dark, ragged(lambda p: p[:, 2] - a[2] - 0.1 * scale * long, 5, 0.06 * scale, 0.02 * scale))
    pile.join(m.mesh(triangles))
    for px, w, pz in tips: pile.spike((px, w * 1.25, pz + w * 0.55), (px, w * 0.7, pz + w * 0.8 + claw * scale), w * 0.66, nail, 'pe' + e, 6, (0, 0.002, 0), 70, False, 2, 0.6, 0.3)
    return pile


def boot(pile, body, side, tone='CharLeatherDark', sole='Black', shaft=0.2, lace=None, cap=None, trim=None, scale=1.0, triangles=430, grow=0.0, worn=False):
    e = 'E' if side < 0 else 'D'
    a = body.at('pe' + e)
    x, z = a[0], a[2]
    turn = side * 0.012 * scale
    m = Massa(0.0078 * scale, 0.03)
    m.on('couro', tone)
    top = vec(x, shaft, z + 0.0)
    g = grow
    m.cone((x, 0.09 * scale, z), top, (0.056 + g) * scale, (0.062 + g) * scale, 'pe' + e if shaft < 0.17 else 'canela' + e, 0.03)
    m.ball((x, 0.07 * scale, z - 0.018 * scale), np.array([0.056 + g, 0.066, 0.058 + g]) * scale, 'pe' + e, 0.03)
    m.cone((x, 0.092 * scale, z + 0.02 * scale), (x + turn, 0.055 * scale, z + 0.13 * scale), (0.05 + g) * scale, (0.04 + g) * scale, 'pe' + e, 0.03)
    m.ball((x + turn, 0.052 * scale, z + 0.138 * scale), np.array([0.057 + g, 0.045, 0.057 + g]) * scale, 'pe' + e, 0.03)
    m.box(top + (0, 0.1, 0), (0.2, 0.1, 0.2), 'pe' + e, 0.004, euler(5), 0.0, cut=True)
    m.ball(top + (0, 0.012, 0), np.array([0.05 + g, 0.03, 0.05 + g]) * scale, 'pe' + e, 0.004, cut=True)
    m.box((x, -0.036, 0.05), (0.3, 0.06, 0.5), 'pe' + e, 0.004, None, 0.0, cut=True)
    m.on('sola', sole)
    m.ball((x + turn, 0.02, z + 0.128 * scale), np.array([0.06 + g, 0.028 / scale, 0.074 + g]) * scale, 'pe' + e, 0.02)
    m.box((x + turn * 0.6, 0.016, z + 0.05 * scale), np.array([0.05 + g, 0.018 / scale, 0.09 + g * 0.6]) * scale, 'pe' + e, 0.02, None, 0.012)
    m.box((x + turn * 0.2, 0.02, z - 0.022 * scale), np.array([0.046 + g, 0.024 / scale, 0.046 + g * 0.6]) * scale, 'pe' + e, 0.01, None, 0.014)
    m.box((x, -0.05, 0.05), (0.3, 0.05, 0.5), 'pe' + e, 0.002, None, 0.0, cut=True)
    if cap: m.stain('couro', cap, lambda p: p[:, 2] - z - 0.128 * scale)
    if trim: m.stain('couro', trim, lambda p: p[:, 1] - shaft + 0.03)
    pile.join(m.mesh(triangles))
    if lace:
        for i in range(3):
            t = i / 2
            c = vec(x + turn * t * 0.5, (0.142 - 0.036 * t) * scale + g, z + (0.055 + 0.04 * t) * scale + g * 0.6)
            pile.block(c, (0.055 * scale, 0.011 * scale, 0.013 * scale), lace, 'pe' + e, 0.003, euler(40))
    return pile


def sheet_flap(pile, top, bottom, tone, bones, rows=5, torn=0.05, seed=1, thickness=0.012, back=None, bulge=0.0, hold=1.0, wave=0.0, over=None):
    random = sorte.Random(seed)
    grid = []
    top, bottom = [vec(*q) for q in top], [vec(*q) for q in bottom]
    outside = vec(*(sum(top) / len(top)))
    if np.cross(top[-1] - top[0], bottom[0] - top[0]) @ vec(outside[0], 0, outside[2]) < 0: top, bottom = top[::-1], bottom[::-1]
    for a, b in zip(top, bottom):
        a, b = vec(*a), vec(*b)
        out = unit(vec((a[0] + b[0]) / 2, 0, (a[2] + b[2]) / 2 + 1e-6))
        drop = random.uniform(-torn, torn)
        ripple = random.uniform(-wave, wave)
        line = []
        for i in range(rows):
            t = i / (rows - 1)
            p = a + (b - a) * t + out * (bulge * math.sin(math.pi * t * 0.5) + ripple * t)
            p[1] += drop * t * t
            if over is not None and i:
                d = unit(vec(p[0], 0, p[2]))
                skin_ = onto(over, (0, p[1], 0), d, 0.0, 0.45)[0]
                short = math.hypot(skin_[0], skin_[2]) + 0.022 - math.hypot(p[0], p[2])
                if short > 0: p = p + d * short
            line.append(p)
        grid.append(line)
    tall = max(np.max(np.array(grid)[:, 0, 1]), 1e-6)
    low = np.min(np.array(grid)[:, :, 1])

    def skin(points):
        points = np.asarray(points, float)
        t = np.clip((tall - points[:, 1]) / (tall - low) * hold, 0, 1)
        if isinstance(bones, str): return {bones: np.ones(len(points))}
        first, second = bones
        return {first: 1 - t, second: t} if first != second else {first: np.ones(len(points))}

    return pile.sheet(grid, tone, skin, thickness, 60, back)


def side_of(a, b, side):
    axis = unit(vec(*b) - vec(*a))
    return axis, unit(vec(side, 0, 0) - axis * axis[0] * side)


def strap(pile, path, wide, tone, skin, thickness=0.012, normal=None):
    path = np.asarray(path, float)
    rows = []
    for i in range(len(path)):
        t = unit(path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)])
        n = unit(normal(path[i])) if normal else unit(vec(path[i][0], 0, path[i][2]))
        side = unit(np.cross(t, n))
        rows.append([path[i] - side * wide / 2, path[i] + side * wide / 2])
    return pile.sheet(rows, tone, skin, thickness, 60)


def onto(m, origin, direction, lift=0.0, reach=0.5, layer=None):
    direction = unit(vec(*direction))
    value = (lambda q: m.level(layer, q)) if layer else m.value
    steps = np.linspace(0, reach, 90)
    depth = value(vec(*origin) + direction * steps[:, None])
    solid = np.nonzero(depth < 0)[0]
    after = np.nonzero((depth >= 0) & (np.arange(90) > (solid[0] if len(solid) else 90)))[0]
    far = 0.0
    if len(after):
        i = after[0]
        far = steps[i - 1] + (steps[i] - steps[i - 1]) * depth[i - 1] / (depth[i - 1] - depth[i])
    elif len(solid): far = reach
    spot = vec(*origin) + direction * far
    h = 0.004
    probes = np.concatenate([np.eye(3), -np.eye(3)]) * h
    v = value(spot + probes)
    n = unit(v[:3] - v[3:])
    return spot + n * lift, n


def ring_on(m, y, count=28, lift=0.006, center=(0, 0), tilt=0.0, arc=(-180, 180), layer=None):
    path = []
    for i in range(count + 1):
        a = math.radians(arc[0] + (arc[1] - arc[0]) * i / count)
        d = vec(math.sin(a), 0, math.cos(a))
        spot, n = onto(m, (center[0], y + tilt * math.cos(a), center[1]), d, lift, 0.5, layer)
        path.append(spot)
    return path


def band(pile, m, a, b, t, wide, tone, lift=0.007, layer=None, count=14, thickness=0.008, reach=0.12):
    a, b = vec(*a), vec(*b)
    frame, c = facing(b - a), a + (b - a) * t
    path = [onto(m, c, frame @ vec(math.cos(x), math.sin(x), 0), lift, reach, layer)[0] for x in np.linspace(0, math.tau, count + 1)]
    axis = frame[:, 2]
    rows = [[q - axis * wide / 2, q + axis * wide / 2] for q in path]
    if np.cross(rows[1][0] - rows[0][0], rows[0][1] - rows[0][0]) @ (rows[0][0] - c) < 0: rows = rows[::-1]
    return pile.sheet(rows, tone, follow(m), thickness, 60)


def digits(pile, spot, frame, text, tall, tone, bone, depth=0.004):
    table = {'0': 'abcdef', '1': 'bc', '2': 'abged', '3': 'abgcd', '4': 'fgbc', '5': 'afgcd', '6': 'afgedc', '7': 'abc', '8': 'abcdefg', '9': 'abfgcd', '-': 'g'}
    wide = tall * 0.52
    bars = {'a': (0, 0.5, 1), 'b': (0.5, 0.25, 0), 'c': (0.5, -0.25, 0), 'd': (0, -0.5, 1), 'e': (-0.5, -0.25, 0), 'f': (-0.5, 0.25, 0), 'g': (0, 0, 1)}
    for i, letter in enumerate(text):
        middle = (i - (len(text) - 1) / 2) * tall * 0.82
        for key in table[letter]:
            x, y, flat = bars[key]
            size = (wide * 1.1, tall * 0.15, depth) if flat else (tall * 0.15, tall * 0.5, depth)
            pile.block(vec(*spot) + frame @ vec(-(middle + x * wide), y * tall * 0.86, 0), size, tone, bone, 0.0008, frame)
    return pile


def belt(pile, m, y, wide, tone, bone, lift=0.007, buckle=None, thickness=0.016, tilt=0.0, count=26, layer=None):
    path = ring_on(m, y, count, lift, (0, 0), tilt, (-180, 180), layer)
    outer = lambda p: vec(p[0], 0, p[2])
    strap(pile, path, wide, tone, bone, thickness, outer)
    if buckle:
        spot, n = onto(m, (0, y + tilt, 0), (0, 0, 1), lift + thickness * 0.4)
        pile.block(spot, (wide * 1.3, wide * 1.25, 0.014), buckle, bone if isinstance(bone, str) else 'quadril', 0.004)
        pile.block(spot + (0, 0, 0.006), (wide * 0.75, wide * 0.7, 0.01), tone, bone if isinstance(bone, str) else 'quadril', 0.002)
    return pile


def plate_on(pile, m, origin, direction, size, tone, bone, lift=0.0, bevel=0.004, spin=0.0, depth=0.014, up=(0, 1, 0)):
    spot, n = onto(m, origin, direction, lift)
    pile.block(spot, (size[0], size[1], depth), tone, bone, min(bevel, depth * 0.4), facing(n, up) @ euler(0, 0, spin))
    return spot, n


def gash(m, layer, center, size, rim='RotFlesh', core='RotFleshDark', depth=0.012, bone='cabeca', rot=None, seed=1, edge=0.014):
    size = vec(*size)
    m.on(layer)
    m.ball(center, size * (0.86, 0.86, 1.0), bone, 0.012, rot, cut=True)
    m.stain(layer, rim, ragged(inside(brush(center, size + edge, rot)), seed, 0.05, 0.008))
    m.stain(layer, core, ragged(inside(brush(center, size * 0.92, rot)), seed + 1, 0.05, 0.005))
    return m


def tooth(pile, center, size, tone, bone, rot, down=True):
    w, h, d = vec(*size) / 2
    y = -h if down else h
    points = [(-w * 0.86, -y, -d), (w * 0.86, -y, -d), (w * 0.86, -y, d), (-w * 0.86, -y, d), (-w, y * 0.3, -d), (w, y * 0.3, -d), (w, y * 0.3, d * 1.15), (-w, y * 0.3, d * 1.15), (-w * 0.7, y, -d * 0.4), (w * 0.7, y, -d * 0.4), (w * 0.7, y, d * 0.6), (-w * 0.7, y, d * 0.6)]
    points = vec(*center) + np.array(points) @ rot.T
    faces = []
    for k in (0, 4):
        for i in range(4): faces += [(k + i, k + (i + 1) % 4, k + 4 + (i + 1) % 4), (k + i, k + 4 + (i + 1) % 4, k + 4 + i)]
    faces += [(8, 9, 10), (8, 10, 11)]
    faces = np.array(faces)
    normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    wrong = np.sum(normal * (points[faces].mean(axis=1) - points.mean(axis=0)), axis=1) < 0
    faces[wrong] = faces[wrong][:, ::-1]
    return pile.raw(points, faces, tone, bone, 40)


def eyeball(pile, glow, center, radius, look, ball, eye, lid, bone='cabeca', angry=24, open_=0.33, pupil='Black'):
    front = facing(look @ vec(0, 0, 1)) @ euler(90)
    pile.sphere(center, radius, ball, bone, front, 5, 10, False, 0.0, 0.62)
    glow.sphere(center + look @ vec(0, 0, radius * 0.81), (radius * 0.56, radius * 0.56, radius * 0.24), eye, bone, look, 5, 12)
    if pupil: pile.sphere(center + look @ vec(0, 0, radius * 0.99), (radius * 0.17, radius * 0.19, radius * 0.1), pupil, bone, look, 3, 6)
    if lid: pile.lid(center, radius, lid, bone, open_, angry, 26, 0, False, 1.22, 0.1, 4, 12)


def head(body, skin='RotSkin', dark='RotSkinDark', eye='ToxicGlow', scale=1.0, gaunt=0.6, nose='osso', eyes=(1, 1), sockets='RotFleshDark', hair=None, style='ralo', ears=(1, 1), jaw=1.0, teeth='CharTeeth', gum='RotFleshDark', gape=0.0, wounds=(), grin=0.0, seed=1, triangles=1500, neck=True, lip=None, ball='RotPale', brow=1.0, wide=1.0, place=None):
    base = vec(0, body.m['neck'], 0) if place is None else vec(*place)
    S = scale
    P = lambda x, y, z: base + vec(x * wide, y, z) * S
    R = lambda *v: vec(*v) * vec(wide, 1, 1) * S
    pile, glow = Pile(), Pile()
    m = Massa(0.0088 * S, 0.028 * S)
    m.on('pele', skin)
    m.ball(P(0, 0.325, -0.022), R(0.196, 0.166, 0.202), 'cabeca', 0.05 * S)
    m.box(P(0, 0.25, 0.02), R(0.172 - 0.012 * gaunt, 0.1, 0.15), 'cabeca', 0.07 * S, None, 0.075 * S)
    m.cone(P(-0.138, 0.316 + 0.026 * brow, 0.124), P(-0.022, 0.313 - 0.016 * brow, 0.183), 0.034 * S, 0.033 * S, 'cabeca', 0.022 * S, True)
    m.ball(P(0.132, 0.215, 0.112), R(0.046, 0.032, 0.05), 'cabeca', 0.035 * S, None, True)
    m.ball(P(0, 0.158, 0.105), R(0.094, 0.046, 0.082), 'cabeca', 0.035 * S)
    m.ball(P(0.168, 0.292, 0.075), R(0.03 + 0.01 * gaunt, 0.05, 0.05), 'cabeca', 0.04 * S, None, True, True)
    m.ball(P(0.142, 0.15, 0.085), R(0.03 + 0.022 * gaunt, 0.034, 0.06), 'cabeca', 0.026 * S, None, True, True)
    for (s, e), there in zip(lados, eyes):
        m.ball(P(s * 0.08, 0.258, 0.188), R(0.05, 0.043, 0.05), 'cabeca', 0.02 * S, euler(0, 0, s * 12), cut=True)
        m.stain('pele', dark, inside(brush(P(s * 0.081, 0.256, 0.17), R(0.074, 0.062, 0.1), euler(0, 0, s * 12))))
        m.stain('pele', sockets, inside(brush(P(s * 0.08, 0.258, 0.18), R(0.052, 0.045, 0.075), euler(0, 0, s * 12))))
    if nose == 'osso':
        m.cone(P(0, 0.262, 0.176), P(0, 0.236, 0.194), 0.017 * S, 0.02 * S, 'cabeca', 0.018 * S)
        for s in (-1, 1): m.ball(P(s * 0.0125, 0.206, 0.196), R(0.0115, 0.022, 0.03), 'cabeca', 0.004 * S, euler(0, 0, s * -14), cut=True)
        m.stain('pele', 'Black', inside(*pair(brush(P(0.0125, 0.206, 0.186), R(0.0135, 0.024, 0.034), euler(0, 0, -14)))))
    else:
        m.cone(P(0, 0.27, 0.178), P(0, 0.218, 0.214), 0.017 * S, 0.026 * S, 'cabeca', 0.02 * S)
        m.ball(P(0.021, 0.208, 0.198), R(0.017, 0.014, 0.019), 'cabeca', 0.012 * S, None, True)
        if nose == 'torto': m.ball(P(-0.024, 0.222, 0.218), R(0.022, 0.03, 0.026), 'cabeca', 0.004 * S, cut=True)
    m.box(P(0, 0.112, 0.15), R(0.088, 0.026 + gape * 0.02, 0.11), 'cabeca', 0.01 * S, None, 0.02 * S, cut=True)
    m.stain('pele', 'CharMouth', both_of(lambda p: P(0, 0.143 + gape * 0.015, 0)[1] - p[:, 1], inside(brush(P(0, 0.115, 0.125), R(0.1, 0.05, 0.1)))))
    if grin:
        side = math.copysign(1, grin)
        m.on('pele').cone(P(side * 0.07, 0.136, 0.17), P(side * 0.15, 0.176, 0.07), 0.021 * S, 0.012 * S, 'cabeca', 0.006 * S, cut=True)
        m.stain('pele', gum, ragged(inside(stroke(P(side * 0.066, 0.138, 0.17), P(side * 0.152, 0.178, 0.075), 0.036 * S, 0.026 * S)), seed, 0.05 * S, 0.012 * S))
    m.stain('pele', lip or gum, ragged(both_of(inside(brush(P(0, 0.142, 0.16), R(0.09, 0.017, 0.07))), lambda p: p[:, 1] - P(0, 0.135, 0)[1]), seed, 0.04 * S, 0.012 * S))
    m.stain('pele', dark, both_of(ragged(inside(brush(P(-0.1 if seed % 2 else 0.1, 0.4, 0.07), R(0.055, 0.035, 0.09)), brush(P(0.17 if seed % 2 else -0.17, 0.36, -0.03), R(0.05, 0.04, 0.05)), brush(P(0.14 if seed % 3 else -0.14, 0.11, 0.09), R(0.045, 0.035, 0.06))), seed, 0.07 * S, 0.014 * S), opposite(inside(brush(P(0, 0.258, 0.18), R(0.15, 0.06, 0.09))))))
    for (s, e), there in zip(lados, ears):
        if there < 1: 
            m.ball(P(s * 0.182, 0.245, -0.012), R(0.022, 0.03, 0.026), 'cabeca', 0.012 * S)
            m.stain('pele', gum, inside(brush(P(s * 0.2, 0.245, -0.012), R(0.02, 0.022, 0.018))))
            continue
        m.ball(P(s * 0.198, 0.25, -0.012), R(0.02, 0.05, 0.036), 'cabeca', 0.012 * S, euler(0, s * 24, s * -10))
        m.ball(P(s * 0.216, 0.25, 0.004), R(0.013, 0.031, 0.02), 'cabeca', 0.006 * S, euler(0, s * 24, s * -10), cut=True)
        m.stain('pele', dark, inside(brush(P(s * 0.213, 0.25, 0.006), R(0.018, 0.032, 0.021), euler(0, s * 24, s * -10))))
    if neck:
        m.cone(P(0, -0.075, -0.018), P(0, 0.17, -0.03), 0.072 * S, 0.078 * S, 'cabeca', 0.045 * S)
        m.cone(P(0.03, -0.06, 0.035), P(0.085, 0.15, -0.005), 0.018 * S, 0.02 * S, 'cabeca', 0.02 * S, True)
        m.on('pele').cone(P(0, -0.09, -0.018), P(0, -0.02, -0.02), 0.07 * S, 0.066 * S, 'peito', 0.03 * S)
    for w in wounds: w(m, P, R)
    if hair: hairdo(m, pile, P, R, S, hair, style, seed, 'panoC' if 'panoC' in body.bones else 'cabeca')
    pile.join(m.mesh(triangles, fine=6))

    for (s, e), there in zip(lados, eyes):
        if not there: continue
        c = P(s * 0.078, 0.257, 0.143)
        eyeball(pile, glow, c, 0.041 * S * there, euler(-2 + 3 * s, s * 7), ball, eye, dark, 'cabeca', s * 24 * brow, 0.33 if there >= 1 else 0.4)

    random = sorte.Random(seed)
    top = 0.152 + gape * 0.01
    count = 8
    for i in range(count):
        if random.random() < 0.14: continue
        u = (i - (count - 1) / 2) / (count / 2)
        a = u * 1.05
        p = P(math.sin(a) * 0.084, top, 0.092 + math.cos(a) * 0.084)
        size = R(0.021, random.uniform(0.026, 0.04) * (1.25 if i in (2, 5) else 1), 0.013)
        tooth(pile, p - (0, size[1] * 0.42, 0), size, teeth if random.random() < 0.7 else 'Bone', 'cabeca', euler(0, math.degrees(a), random.uniform(-7, 7)))

    if grin:
        side = math.copysign(1, grin)
        for i in range(3):
            t = 0.3 + 0.27 * i
            p = P(side * (0.07 + 0.062 * t), 0.15 + 0.034 * t, 0.158 - 0.075 * t)
            tooth(pile, p, R(0.02, 0.028, 0.012), teeth, 'cabeca', euler(0, side * (38 + 16 * i), side * -8))

    j = Massa(0.0078 * S, 0.03 * S)
    j.on('pele', skin)
    d = -0.016 * gape
    J = lambda x, y, z: P(x * jaw, y + d, z)
    j.cone(J(0.14, 0.165, 0.0), J(0.108, 0.082, 0.098), 0.034 * S, 0.036 * S, 'mandibula', 0.02 * S, True)
    j.cone(J(0.108, 0.082, 0.098), J(0.0, 0.066, 0.156), 0.036 * S, 0.036 * S, 'mandibula', 0.03 * S, True)
    j.ball(J(0, 0.05, 0.158), R(0.05, 0.036, 0.036), 'mandibula', 0.03 * S)
    j.ball(J(0, 0.072, 0.06), R(0.1 * jaw, 0.024, 0.09), 'mandibula', 0.02 * S)
    j.ball(J(0, 0.128, 0.075), R(0.082 * jaw, 0.036, 0.086), 'mandibula', 0.012 * S, cut=True)
    j.stain('pele', dark, lambda p: P(0, 0.046 + d, 0)[1] - p[:, 1])
    j.stain('pele', gum, both_of(inside(brush(J(0, 0.112, 0.08), R(0.108 * jaw, 0.034, 0.108))), lambda p: p[:, 1] - J(0, 0.094, 0)[1], lambda p: p[:, 2] - J(0, 0, 0.05)[2]))
    j.stain('pele', 'CharMouth', inside(brush(J(0, 0.128, 0.075), R(0.084 * jaw, 0.04, 0.09))))
    pile.join(j.mesh(420, fine=5.5))
    pile.sphere(J(0, 0.1, 0.08), R(0.044, 0.012, 0.066), 'CharTongue', 'mandibula', euler(8), 5, 9)
    count = 7
    for i in range(count):
        if random.random() < 0.18: continue
        u = (i - (count - 1) / 2) / (count / 2)
        a = u * 1.1
        p = J(math.sin(a) * 0.088, 0.1, 0.066 + math.cos(a) * 0.098)
        size = R(0.021, random.uniform(0.026, 0.038) * (1.25 if i in (1, 5) else 1), 0.0125)
        tooth(pile, p + (0, size[1] * 0.4, 0), size, teeth if random.random() < 0.7 else 'Bone', 'mandibula', euler(-6, math.degrees(a), random.uniform(-7, 7)), False)
    for s in (-1, 1):
        for i in range(1):
            a, b = P(s * 0.094, 0.165, 0.05), J(s * 0.088, 0.09, 0.05)
            both = lambda q, a=a, b=b: {'cabeca': np.clip((q[:, 1] - b[1]) / (a[1] - b[1]), 0, 1), 'mandibula': 1 - np.clip((q[:, 1] - b[1]) / (a[1] - b[1]), 0, 1)}
            pile.tube([a, (a + b) / 2 - (s * 0.007 * S, 0, 0.004 * S), b], [0.02 * S, 0.012 * S, 0.02 * S], gum, both, 6)
    return pile, glow


def hairdo(m, pile, P, R, S, tone, style, seed, sway='cabeca'):
    random = sorte.Random(seed * 7 + 3)
    m.on('cabelo', tone)

    def spot(turn, fall, lift=1.0):
        a, b = math.radians(turn), math.radians(fall)
        return P(math.sin(a) * math.sin(b) * 0.2 * lift, 0.328 + math.cos(b) * 0.17 * lift, -0.026 + math.cos(a) * math.sin(b) * 0.206 * lift)

    def lock(turn, start, stop, fat, drift=0.0, tip=1.05, bone='cabeca'):
        steps = np.linspace(0, 1, 5)
        points = [spot(turn + drift * t * t, start + (stop - start) * t, 1.0 + (tip - 1.0) * t * t + 0.035 * math.sin(math.pi * t)) for t in steps]
        radii = [fat * w * S for w in (0.8, 1.0, 0.95, 0.66, 0.16)]
        for k in range(4): m.cone(points[k], points[k + 1], radii[k], radii[k + 1], bone, 0.009 * S if k == 0 else 0.004 * S)

    if style != 'falho':
        m.ball(P(0, 0.33, -0.026), R(0.201, 0.17, 0.207), 'cabeca', 0.02 * S)
        if style in ('longo', 'coque'):
            for s in (-1, 1): m.cone(P(s * 0.17, 0.34, 0.03), P(s * 0.192, 0.21, 0.02), 0.045 * S, 0.034 * S, 'cabeca', 0.03 * S)
        m.box(P(0, 0.2, 0.17), R(0.17, 0.158, 0.13), 'cabeca', 0.03 * S, euler(-10), 0.06 * S, cut=True)
        m.box(P(0, 0.055, 0.0), R(0.3, 0.15, 0.3), 'cabeca', 0.02 * S, euler(-14), 0.02 * S, cut=True)
        for s in (-1, 1): m.ball(P(s * 0.2, 0.235, 0.0), R(0.05, 0.075, 0.06), 'cabeca', 0.01 * S, cut=True)
    if style in ('ralo', 'monge'): m.ball(P(0.03, 0.51, 0.05), R(0.16, 0.1, 0.17), 'cabeca', 0.02 * S, euler(0, 0, -10), cut=True)
    if style in ('ralo', 'monge'):
        for i in range(13): lock(74 + 212 * i / 12 + random.uniform(-5, 5), 58 + 6 * (i % 2), random.uniform(112, 132) if 1 < i < 11 else 104, 0.036, random.uniform(-8, 8), 1.07)
        if style == 'ralo':
            for x in (-28, 8, 40): lock(x + 180, -4, -58 - random.uniform(0, 16), 0.016, 18, 1.03)
    if style == 'aba':
        for i in range(13): lock(74 + 212 * i / 12 + random.uniform(-5, 5), 84, random.uniform(114, 134) if 1 < i < 11 else 108, 0.03, random.uniform(-6, 6), 1.06)
    if style == 'franja':
        for i in range(12): lock(66 + 228 * i / 11 + random.uniform(-5, 5), 12, random.uniform(112, 130) if 1 < i < 10 else 100, 0.043, random.uniform(-6, 6), 1.08)
        for i, (turn, stop) in enumerate(((52, 60), (28, 66), (4, 70), (-20, 76), (-42, 84))): lock(turn, 8, stop, 0.046, -24, 1.13)
    if style == 'falho':
        for i in range(15):
            turn = 58 + 244 * i / 14 + random.uniform(-6, 6)
            if random.random() < 0.3: continue
            lock(turn, random.uniform(14, 52), random.uniform(104, 128), 0.034, random.uniform(-14, 14), 1.08)
        for turn, stop in ((26, 66), (-22, 72)): lock(turn, 22, stop, 0.03, -20, 1.12)
    if style == 'longo':
        for i in range(9): lock(72 + 216 * i / 8, 6, 88, 0.05, random.uniform(-5, 5), 1.02)
        for turn, stop in ((46, 78), (20, 60), (-16, 62), (-44, 80)): lock(turn, 4, stop, 0.044, turn * 0.5, 1.05)
        top, low = P(0, 0.24, 0)[1], 0.16 * S
        hang = lambda p: {'cabeca': 1 - np.clip((top - p[:, 1]) / low, 0, 1), sway: np.clip((top - p[:, 1]) / low, 0, 1)} if sway != 'cabeca' else {'cabeca': np.ones(len(p))}
        for i in range(17):
            a = math.radians(60 + 240 * i / 16 + random.uniform(-4, 4))
            d = vec(math.sin(a), 0, math.cos(a))
            r = 0.184 + 0.014 * (i % 2)
            q, end = P(d[0] * r, 0.32, -0.03 + d[2] * r), P(d[0] * (r - 0.01), random.uniform(-0.11, 0.02), -0.045 + d[2] * (r - 0.01))
            pile.tube([q, mix(q, end, 0.35) + d * 0.022 * S, mix(q, end, 0.75) + d * 0.014 * S, end], [(0.036 * S, 0.02 * S), (0.044 * S, 0.024 * S), (0.034 * S, 0.02 * S), (0.004 * S, 0.004 * S)], tone, hang, 6, 70, 1.0, tuple(d))
    if style == 'coque':
        bun = P(0, 0.44, -0.2)
        for turn in (-150, -110, -72, -40, -14, 14, 40, 72, 110, 150):
            stop = 62 if abs(turn) < 45 else 96
            points = [spot(turn, stop, 1.0), mix(spot(turn, stop * 0.55, 1.05), bun, 0.18), mix(spot(turn * 1.1, stop * 0.4, 1.02), bun, 0.6)]
            for k in range(2): m.cone(points[k], points[k + 1], (0.02, 0.036, 0.03)[k] * S, (0.036, 0.03)[k] * S, 'cabeca', 0.008 * S)
        for i in range(5):
            a = math.tau * i / 5
            m.ball(bun + vec(math.cos(a) * 0.034, math.sin(a) * 0.034, -0.012) * S, R(0.046, 0.046, 0.05), 'cabeca', 0.006 * S)
        pile.tube([P(0, 0.392, -0.15), P(0, 0.424, -0.184)], [0.064 * S, 0.062 * S], 'ClothRed', 'cabeca', 9)
        for turn in (96, -100, 168): lock(turn, 86, 128, 0.018, 10, 1.1)


def trim(m, a, b, t, bone, count=0, deep=0.06, seed=1, reach=0.4, radius=0.115, wide=0.03, tilt=0.0):
    a, b = vec(*a), vec(*b)
    axis = unit(b - a)
    edge = a + (b - a) * t
    frame = facing(axis) @ euler(tilt)
    m.box(edge + frame @ vec(0, 0, reach), (radius, radius, reach), bone, 0.003, frame, 0.0, cut=True)
    random = sorte.Random(seed)
    for i in range(count):
        turn = math.tau * (i + random.uniform(0.15, 0.85)) / count
        d = frame @ vec(math.cos(turn), math.sin(turn), 0)
        tall = deep * random.uniform(0.45, 1.2)
        m.cone(edge + d * radius * 0.75 + axis * 0.02, edge + d * radius * 0.35 - axis * tall, wide * random.uniform(0.8, 1.25), 0.003, bone, 0.003, cut=True)
    return m


def hem(m, y, bone='quadril', count=0, deep=0.06, seed=1, radius=0.17, wide=0.03, flat=0.72, tilt=0.0):
    m.box(euler(tilt) @ vec(0, -0.5, 0) + vec(0, y, 0), (0.5, 0.5, 0.5), bone, 0.003, euler(tilt), 0.0, cut=True)
    if count: notches(m, (0, 0, 0), radius, y, bone, count, seed, deep, wide, flat)
    return m


def ribs(m, body, side, y0, y1, count=4, wide=0.15, depth=0.1, tone='Bone', radius=0.0125, layer='osso', bone='peito', front=150, back=35):
    m.on(layer, tone)
    for i in range(count):
        y = y0 + (y1 - y0) * i / max(1, count - 1)
        grow = 0.9 + 0.12 * math.sin(math.pi * (i + 0.7) / count)
        path = [(side * math.sin(math.radians(a)) * wide * grow, y - 0.03 * (1 - math.cos(math.radians(a))) / 2, -math.cos(math.radians(a)) * depth * grow) for a in np.linspace(back, front, 5)]
        for k in range(4): m.cone(path[k], path[k + 1], radius, radius, bone, 0.004)
    return m


def splash(center, size, seed=1, rough=0.02, rot=None):
    return ragged(inside(brush(center, size, rot)), seed, 0.08, rough)


def dome_hat(pile, body, tone, kind='capacete', scale=1.0, badge=None, tilt=(0, 0, 0), band=None):
    c = vec(0, body.m['neck'], 0) + vec(0, 0.335, -0.02) * scale
    S = scale
    turn = euler(*tilt)
    Q = lambda x, y, z: c + turn @ (vec(x, y, z) * S)
    if kind == 'capacete':
        pile.sphere(Q(0, 0.03, 0), np.array([0.224, 0.19, 0.234]) * S, tone, 'cabeca', turn, 7, 18, False, 0.0, 0.5, 0.06)
        rings = []
        for i in range(19):
            a = math.tau * i / 18 + math.pi
            wide = 1.12 + 0.12 * max(0, math.cos(a)) ** 2
            rings.append([Q(math.sin(a) * 0.212, 0.036, math.cos(a) * 0.222), Q(math.sin(a) * 0.224 * wide, 0.014, math.cos(a) * 0.234 * wide)])
        pile.sheet(rings, tone, 'cabeca', 0.014 * S, 60)
        for x in (-0.075, 0, 0.075):
            arc = [Q(x, 0.03 + math.cos(a) * 0.19 * math.sqrt(1 - (x / 0.224) ** 2) - 0.002, math.sin(a) * 0.234 * math.sqrt(1 - (x / 0.224) ** 2)) for a in np.radians([-66, -44, -22, 0, 22, 44, 62])]
            pile.tube(arc, [0.006 * S] + [0.014 * S] * 5 + [0.006 * S], tone, 'cabeca', 6, 70, 0.7)
        if badge:
            spot = Q(0, 0.1, 0.228)
            pile.block(spot, (0.07 * S, 0.055 * S, 0.012 * S), badge, 'cabeca', 0.004, turn @ euler(-22))
        if band: pile.sheet([[Q(math.sin(a) * 0.226, 0.038, math.cos(a) * 0.236), Q(math.sin(a) * 0.224, 0.062, math.cos(a) * 0.234)] for a in np.linspace(-math.pi, math.pi, 25)], band, 'cabeca', 0.01 * S, 60)
        return pile
    m = Massa(0.009 * S, 0.03)
    m.on('casco', tone)
    if kind == 'bone':
        m.ball(Q(0, 0.03, -0.005), np.array([0.216, 0.17, 0.222]) * S, 'cabeca', 0.02 * S, turn)
        m.box(Q(0, -0.12, 0), np.array([0.3, 0.13, 0.3]) * S, 'cabeca', 0.004, turn, 0.0, cut=True)
        m.on('aba', band or tone)
        m.ball(Q(0, 0.004, 0.2), np.array([0.165, 0.018, 0.13]) * S, 'cabeca', 0.01 * S, turn @ euler(10))
        m.on('casco')
        m.ball(Q(0, 0.198, 0), 0.018 * S, 'cabeca', 0.01 * S)
    elif kind == 'touca':
        m.ball(Q(0, 0.035, -0.03), np.array([0.222, 0.2, 0.236]) * S, 'cabeca', 0.02 * S, turn)
        m.box(Q(0, -0.12, 0), np.array([0.3, 0.13, 0.3]) * S, 'cabeca', 0.004, turn @ euler(-8), 0.0, cut=True)
    pile.join(m.mesh(620, fine=6))
    if kind == 'touca':
        rows = []
        for i in range(25):
            a = math.tau * i / 24 + math.pi
            rows.append([Q(math.sin(a) * 0.222, y - 0.02 + math.cos(a) * 0.033, math.cos(a) * 0.236 - 0.03) for y in (0.0, 0.055)])
        pile.sheet(rows, band or tone, 'cabeca', 0.02 * S, 60)
    if badge:
        spot, n = onto(m, Q(0, 0.09, 0), turn @ vec(0, 0.15, 1), 0.002)
        pile.block(spot, (0.07 * S, 0.055 * S, 0.012 * S), badge, 'cabeca', 0.004, facing(n))
    return pile


def pose_frames(bones, turns):
    frames = {}

    def frame(name):
        if name in frames: return frames[name]
        pivot, parent = bones[name]
        spin, base = np.eye(3), pivot
        if parent:
            up, origin = frame(parent)
            spin, base = up, origin + up @ (pivot - bones[parent][0])
        frames[name] = (spin @ euler(*turns.get(name, (0, 0, 0))), base)
        return frames[name]

    return frame


def pose_pile(pile, bones, turns, offset=(0, 0, 0)):
    frame = pose_frames(bones, turns)
    out = np.zeros_like(pile.points)
    spun = np.zeros_like(pile.normals)
    for name, w in pile.skins.items():
        spin, base = frame(name)
        out += w[:, None] * ((pile.points - bones[name][0]) @ spin.T + base)
        spun += w[pile.faces][:, :, None] * (pile.normals @ spin.T)
    made = Pile()
    made.points, made.faces, made.colors, made.normals, made.skins = out + vec(*offset), pile.faces, pile.colors, unit(spun), pile.skins
    return made
