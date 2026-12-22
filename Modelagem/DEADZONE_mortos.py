from DEADZONE_props import *

theme[0] = 'morto'
reliefs['morto'] = lambda x, z: 0.0


class Flesh(Kit):
    order = []

    def __init__(self, name):
        super().__init__(name)
        self.layer = self.bm.verts.layers.deform.verify()
        self.segments = [('quadril', Vector((0, 0.95, 0)), Vector((0, 1.0, 0)))]
        self.hardness = 5.0

    def on(self, *names):
        self.segments = [(n, *bones[n]) for n in names]
        return self

    def vert(self, p):
        v = self.bm.verts.new(self.m @ Vector(p))
        self.weigh(v)
        return v

    def weigh(self, v):
        found = []
        for name, a, b in self.segments:
            d = b - a
            t = max(0.0, min(1.0, (v.co - a).dot(d) / max(1e-9, d.length_squared)))
            found.append((1.0 / ((v.co - (a + d * t)).length ** self.hardness + 1e-7), name))
        found.sort(reverse=True)
        found = found[:3]
        total = sum(w for w, _ in found)
        for w, name in found:
            if w / total < 0.04: continue
            if name not in Flesh.order: Flesh.order.append(name)
            v[self.layer][Flesh.order.index(name)] = w / total

    def fix(self):
        for v in self.bm.verts:
            if len(v[self.layer]) == 0: self.weigh(v)

    def box(self, *a, **b):
        super().box(*a, **b)
        self.fix()

    def blob(self, *a, **b):
        super().blob(*a, **b)
        self.fix()

    def hull(self, *a, **b):
        super().hull(*a, **b)
        self.fix()

    def bake(self, smooth_angle=None, weld=0.0):
        self.fix()
        obj = super().bake(smooth_angle, weld)
        if obj is None: return None
        for name in Flesh.order: obj.vertex_groups.new(name=name)
        obj['pele'] = True
        return obj


bones = {}
parents = {}


def rig(scale=1.0, hip=0.95, knee=0.5, chest=1.25, neck=1.5, head=1.86, shoulder=(0.2, 1.45), elbow=(0.27, 1.17, 0.0), wrist=(0.29, 0.9, 0.04), hand=(0.3, 0.72, 0.06), stance=0.1, extra=()):
    bones.clear()
    parents.clear()
    Flesh.order = []
    V = lambda *p: Vector(p) * scale
    bones['quadril'] = (V(0, hip, 0), V(0, hip + 0.1, 0))
    bones['tronco'] = (V(0, hip + 0.1, 0), V(0, chest, 0))
    bones['peito'] = (V(0, chest, 0), V(0, neck, 0))
    bones['cabeca'] = (V(0, neck, 0.01), V(0, head, 0.03))
    bones['mandibula'] = (V(0, neck + 0.09, 0.03), V(0, neck + 0.05, 0.13))
    parents.update({'quadril': '', 'tronco': 'quadril', 'peito': 'tronco', 'cabeca': 'peito', 'mandibula': 'cabeca'})
    for s, e in ((-1, 'E'), (1, 'D')):
        bones['braco' + e] = (V(s * shoulder[0], shoulder[1], 0), V(s * elbow[0], elbow[1], elbow[2]))
        bones['antebraco' + e] = (V(s * elbow[0], elbow[1], elbow[2]), V(s * wrist[0], wrist[1], wrist[2]))
        bones['mao' + e] = (V(s * wrist[0], wrist[1], wrist[2]), V(s * hand[0], hand[1], hand[2]))
        bones['coxa' + e] = (V(s * stance, hip - 0.02, 0), V(s * (stance + 0.01), knee, 0.02))
        bones['canela' + e] = (V(s * (stance + 0.01), knee, 0.02), V(s * (stance + 0.01), 0.09, -0.01))
        bones['pe' + e] = (V(s * (stance + 0.01), 0.09, -0.01), V(s * (stance + 0.02), 0.04, 0.15))
        parents.update({'braco' + e: 'peito', 'antebraco' + e: 'braco' + e, 'mao' + e: 'antebraco' + e, 'coxa' + e: 'quadril', 'canela' + e: 'coxa' + e, 'pe' + e: 'canela' + e})
    for name, parent, a, b in extra:
        bones[name] = (V(*a), V(*b))
        parents[name] = parent


def blotch(seed, main, dark, meat=None, spread=0.3, wound=0.42):
    def paint(i, s):
        n = noise.noise(Vector((i * 0.42 + seed * 3.7, s * 0.55, seed * 1.3)))
        if meat and noise.noise(Vector((i * 0.36 + 40 + seed, s * 0.5, seed * 2.1))) > wound: return meat
        return dark if n > spread else main
    return paint


def belt(k, y, rx, rz, h, color, buckle=None, n=14):
    k.on('quadril')
    k.rings([ellipse(y - h / 2, rx - 0.02, rz - 0.02, 0, n), ellipse(y - h / 2, rx, rz, 0, n), ellipse(y + h / 2, rx, rz, 0, n), ellipse(y + h / 2, rx - 0.02, rz - 0.02, 0, n)], color, (False, False), True)
    if buckle: k.box((0, y, rz + 0.004), (0.05, h * 1.25, 0.014), buckle, bevel=0.004)


def ellipse(y, rx, rz, cz=0.0, n=12, cx=0.0, wob=None): return [(cx + math.cos(math.tau * k / n) * rx * (1 + (wob(k) if wob else 0)), y, cz + math.sin(math.tau * k / n) * rz * (1 + (wob(k) if wob else 0))) for k in range(n)]


def mouth(k, g, y, z, w=0.085, skin='RotSkin', teeth=6, open_=0.03, seed=1):
    rng = random.Random(seed)
    k.on('cabeca')
    k.box((0, y + 0.018, z - 0.012), (w * 2, 0.045 + open_, 0.05), 'Black', bevel=0.008)
    for i in range(teeth):
        if rng.random() < 0.18: continue
        u = -w * 0.82 + 1.64 * w * i / (teeth - 1)
        k.box((u, y + 0.038 + open_ * 0.5, z + 0.012 - abs(u) * 0.25), (w * 0.24, 0.03 + 0.012 * rng.random(), 0.014), 'CharTeeth' if rng.random() < 0.6 else 'Bone', (0, 0, rng.uniform(-8, 8)), 0.003)
    k.on('mandibula')
    k.box((0, y - 0.028 - open_ * 0.6, z - 0.028), (w * 1.9, 0.055, 0.1), skin, (0, 6, 0), 0.018)
    for i in range(teeth):
        if rng.random() < 0.25: continue
        u = -w * 0.75 + 1.5 * w * i / (teeth - 1)
        k.box((u, y + 0.006 - open_ * 0.6, z + 0.012 - abs(u) * 0.25), (w * 0.22, 0.028, 0.014), 'CharTeeth', (0, 0, rng.uniform(-8, 8)), 0.003)


def eyes(k, g, y, z, dx, r, seed=1, skin='RotSkinDark', both=True, color='ToxicGlow'):
    k.on('cabeca')
    for s in (-1, 1):
        k.blob((s * dx, y, z - 0.012), (r * 1.55, r * 1.35, r * 0.8), 'Black', 1, 0.05, seed + s, True)
        k.box((s * dx, y + r * 1.5, z - 0.004), (r * 3.2, r * 0.7, r * 1.5), skin, (0, 0, s * -16), r * 0.3)
        if both or s > 0:
            g.on('cabeca')
            g.blob((s * dx, y - r * 0.1, z + 0.004), (r * 0.62, r * 0.62, r * 0.5), color, 1, 0, 1, True)


def claw_hand(k, s, e, length=0.1, skin='RotSkin', nail='Bone', spread=1.0, seed=1, scale=1.0):
    rng = random.Random(seed)
    k.on('mao' + e)
    a, b = bones['mao' + e]
    d = (b - a).normalized()
    side = Vector((0, 0, 1))
    palm = a + d * 0.045 * scale
    k.blob(palm, (0.03 * scale, 0.05 * scale, 0.042 * scale), skin, 1, 0.03, seed, True)
    for i in range(4):
        base = palm + d * 0.035 * scale + side * (i - 1.5) * 0.021 * scale
        mid = base + (d + Vector((-s * 0.25, 0, (i - 1.5) * 0.14 * spread))).normalized() * length * 0.55
        tip = mid + (d + Vector((-s * 0.55, 0, 0.15 + (i - 1.5) * 0.12 * spread))).normalized() * length * 0.5
        k.path([base, mid, tip], [0.0125 * scale, 0.011 * scale, 0.008 * scale], 5, skin)
        k.tube(tip, tip + (tip - mid).normalized() * length * 0.34, 0.008 * scale, 0.001, 5, nail)
    thumb = palm + side * 0.036 * scale
    k.path([thumb, thumb + (d * 0.6 + side * 0.8).normalized() * length * 0.45, thumb + (d + side * 0.4).normalized() * length * 0.8], [0.013 * scale, 0.011 * scale, 0.005 * scale], 5, skin)


def limb(k, chain, radii, color, sides=8, steps=5, caps=(True, True), jag=0.0, seed=1, cut=None):
    rng = random.Random(seed)
    k.on(*chain)
    pts, rs = [], []
    joints = [bones[c][0] for c in chain] + [bones[chain[-1]][1]]
    n = len(joints) - 1
    for i in range(n):
        for s in range(steps):
            t = s / steps
            pts.append(joints[i].lerp(joints[i + 1], t))
            q = (i + t) / n * (len(radii) - 1)
            a = int(q)
            rs.append(radii[a] + (radii[min(a + 1, len(radii) - 1)] - radii[a]) * (q - a))
    pts.append(joints[-1])
    rs.append(radii[-1])
    if cut is not None:
        m = max(2, int(len(pts) * cut))
        pts, rs = pts[:m], rs[:m]
    rows = []
    for i, p in enumerate(pts):
        axis = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        u = axis.cross(Vector((0, 0, 1))).normalized()
        w = axis.cross(u)
        rows.append([p + (u * math.cos(math.tau * q / sides) + w * math.sin(math.tau * q / sides)) * rs[i] + (axis * rng.uniform(-jag, jag * 0.4) if jag and i == len(pts) - 1 else Vector()) for q in range(sides)])
    k.rings(rows, color, caps, True)


def shoe(k, e, color='CharLeatherDark', sole='Black', bare=False, skin='RotSkin'):
    k.on('pe' + e)
    a, b = bones['pe' + e]
    x = a.x
    s = -1 if e == 'E' else 1
    if bare:
        k.blob((x, 0.045, 0.045), (0.045, 0.045, 0.115), skin, 1, 0.02, 3, True, False, 0, -0.04)
        for i in range(4): k.blob((x - 0.032 + i * 0.021, 0.022, 0.15 - 0.008 * abs(i - 1)), (0.013, 0.014, 0.022), skin, 0)
        return
    k.box((x, 0.016, 0.052), (0.1, 0.032, 0.262), sole, bevel=0.012)
    k.hull([(x + sx * w, y, z) for sx in (-1, 1) for w, y, z in ((0.044, 0.028, -0.072), (0.05, 0.028, 0.06), (0.036, 0.028, 0.176), (0.044, 0.085, 0.07), (0.028, 0.062, 0.165), (0.046, 0.12, -0.06), (0.04, 0.125, 0.028))], color)
    k.tube((x, 0.09, -0.018), (x, 0.185, -0.012), 0.058, 0.056, 9, color)


def torso(k, rows, color, n=12, skip=None, smooth=True, caps=(True, True), seed=1, both=False, jag=0.0):
    rng = random.Random(seed)
    k.on('quadril', 'tronco', 'peito')
    rings = []
    for i, row in enumerate(rows):
        y, rx, rz, cz = row
        rings.append([(p[0], p[1] + (rng.uniform(-jag, jag * 0.4) if jag and i == 0 else 0), p[2]) for p in ellipse(y, rx, rz, cz, n)])
    if skip is None: return k.rings(rings, color, caps, smooth)
    for i in range(len(rings) - 1):
        for s in range(n):
            if skip(i, s): continue
            q = [rings[i][s], rings[i][(s + 1) % n], rings[i + 1][(s + 1) % n], rings[i + 1][s]]
            c = color(i, s) if callable(color) else color
            k.face(q[::-1], c, smooth, True)


def ribs(k, side, y0=1.18, y1=1.4, n=4, r=0.17, depth=0.115, color='Bone', back=-0.09, front=0.115):
    k.on('peito', 'tronco')
    for i in range(n):
        y = y0 + (y1 - y0) * i / (n - 1)
        w = r * (0.9 + 0.13 * math.sin(math.pi * (i + 0.6) / n))
        pts = [(side * math.sin(math.radians(a)) * w, y - 0.018 * math.cos(math.radians(a)), -math.cos(math.radians(a)) * depth) for a in range(12, 172, 26)]
        k.path(pts, 0.0125, 5, color)


def face(k, g, skin='RotSkin', dark='RotSkinDark', hair=None, seed=1, both=True, y=1.68, open_=0.03, scale=1.0, ear=True):
    rng = random.Random(seed)
    k.on('cabeca')
    k.blob((0, y + 0.02, 0.0), (0.118 * scale, 0.142 * scale, 0.138 * scale), lambda d: dark if d.y < -0.35 or noise.noise(Vector(d) * 2.2 + Vector((seed, 0, 0))) > 0.32 else skin, 2, 0.025, seed, True, False, 1.6)
    k.box((0, y - 0.03, 0.095 * scale), (0.16 * scale, 0.05, 0.07), skin, bevel=0.02)
    k.box((0, y + 0.0, 0.142 * scale), (0.026, 0.045, 0.03), 'Black', bevel=0.008)
    for s in (-1, 1): k.box((s * 0.062 * scale, y - 0.012, 0.118 * scale), (0.05, 0.035, 0.05), skin, (0, 0, s * 14), 0.014)
    eyes(k, g, y + 0.035, 0.122 * scale, 0.048 * scale, 0.021, seed, dark, both)
    mouth(k, g, y - 0.075, 0.118 * scale, 0.055 * scale, skin, 6, open_, seed)
    if ear:
        k.on('cabeca')
        for s in (-1, 1): k.box((s * 0.122 * scale, y + 0.005, -0.005), (0.022, 0.06, 0.04), skin, (s * 18, 0, 0), 0.008)
    k.box((-0.062, y + 0.085, 0.09), (0.05, 0.05, 0.02), 'RotFlesh', (-30, 30, 10), 0.008)
    if hair:
        for i in range(17):
            a, b = rng.uniform(0, math.tau), rng.uniform(0.15, 1.05)
            d = Vector((math.sin(b) * math.cos(a), math.cos(b), math.sin(b) * math.sin(a)))
            if d.z > 0.5 or rng.random() < 0.2: continue
            p = Vector((0, y + 0.02, 0)) + Vector((d.x * 0.118, d.y * 0.142, d.z * 0.138)) * scale * 0.96
            k.tube(p - d * 0.01, p + (d * 0.55 + Vector((rng.uniform(-0.4, 0.4), -0.85, -0.35))).normalized() * rng.uniform(0.05, 0.1), 0.036, 0.008, 5, hair)
    k.on('cabeca', 'peito')
    k.tube((0, y - 0.21, -0.005), (0, y - 0.075, 0.0), 0.056, 0.055, 9, dark)
    for s in (-1, 1): k.tube((s * 0.03, y - 0.2, 0.035), (s * 0.05, y - 0.08, 0.04), 0.014, None, 5, skin)


BODY = [(0.88, 0.13, 0.095, 0.0), (0.97, 0.15, 0.105, 0.0), (1.08, 0.135, 0.092, 0.0), (1.2, 0.155, 0.105, 0.0), (1.34, 0.182, 0.118, 0.0), (1.44, 0.17, 0.11, 0.0), (1.5, 0.095, 0.075, 0.0), (1.55, 0.055, 0.055, 0.0)]


def mutation(k, g, scale=1.0, seed=1):
    for q, (name, base, direction, L) in enumerate((('brotoA', (0.06, 1.38, -0.1), (0.7, 0.75, -0.6), 0.62), ('brotoB', (-0.09, 1.3, -0.1), (-0.8, 0.5, -0.7), 0.7), ('brotoC', (0.0, 1.15, -0.09), (0.1, 0.55, -1), 0.44))):
        k.on(name)
        a = Vector(base) * scale
        d = Vector(direction).normalized()
        bend = Vector((0, 0.5, 0.75))
        pts = [a, a + d * L * 0.35, a + d * L * 0.62 + bend * L * 0.16, a + d * L * 0.7 + bend * L * 0.45]
        k.path(pts, [0.065 * scale, 0.05 * scale, 0.034 * scale, 0.004], 6, 'RotFlesh')
        k.path([pts[2], pts[3]], [0.036 * scale, 0.002], 5, 'Bone')
        g.on(name)
        for t in (0.2, 0.5): g.blob(pts[0].lerp(pts[1], t) + Vector((0, 0.045 * scale, -0.02)), 0.03 * scale, 'ToxicGlow', 0)


SPROUTS = (('brotoA', 'peito', (0.06, 1.38, -0.1), (0.3, 1.6, -0.3)), ('brotoB', 'peito', (-0.09, 1.3, -0.1), (-0.4, 1.5, -0.3)), ('brotoC', 'peito', (0.0, 1.15, -0.09), (0.05, 1.3, -0.4)))


def walker(name, shirt='ClothBlue', pants='ClothNavy', hair='BarkDark', style='camisa', seed=1, tie=None):
    k, g = Flesh('corpo;' + name), Flesh('brilho;' + name)
    skin, dark = 'RotSkin', 'RotSkinDark'
    coat = style == 'jaleco'
    suit = style == 'traje'
    tone = blotch(seed, skin, dark, 'RotFlesh', 0.24, 0.4)
    torso(k, BODY, lambda i, s: 'RotFleshDark' if i in (2, 3) and s in (6, 7, 8) and not suit else tone(i, s))
    if not suit: ribs(k, -1, 1.14, 1.36, 4, 0.162, 0.108)
    if suit:
        rows = [(0.86, 0.165, 0.13, 0), (0.98, 0.19, 0.15, 0), (1.1, 0.175, 0.135, 0), (1.26, 0.2, 0.15, 0), (1.4, 0.215, 0.145, 0), (1.5, 0.14, 0.11, 0)]
        torso(k, rows, shirt, 14, lambda i, s: i == 1 and s in (2, 3), jag=0)
        k.on('peito')
        with k.frame(0.0, 1.35, 0.15, 0, -4): trefoil(k, 0.06, 'Black')
        k.box((0.0, 1.35, 0.146), (0.15, 0.15, 0.012), 'Hazard', bevel=0.004)
        k.tube((0, 1.06, -0.17), (0, 1.44, -0.17), 0.075, None, 10, 'MetalPlateDark')
        k.blob((0, 1.44, -0.17), 0.075, 'MetalPlateDark', 1, 0, 1, True)
        k.path([(0.03, 1.46, -0.16), (0.14, 1.56, -0.12), (0.15, 1.56, 0.02), (0.07, 1.6, 0.12)], 0.022, 6, 'Rubber')
        k.on('cabeca')
        k.blob((0, 1.7, -0.01), (0.165, 0.195, 0.175), lambda d: 'CharLens' if d.z > 0.62 and abs(d.y - 0.1) < 0.42 and (d.x > -0.1 or d.y > 0.2) else 'Black' if d.z > 0.62 and abs(d.y - 0.1) < 0.42 else shirt, 2, 0, 2, True)
        k.tube((0.05, 1.6, 0.14), (0.06, 1.58, 0.21), 0.042, 0.05, 9, 'ClothOlive')
        g.on('cabeca')
        g.blob((-0.052, 1.72, 0.142), (0.022, 0.022, 0.014), 'ToxicGlow', 1, 0, 1, True)
        k.on('peito', 'cabeca')
        k.tube((0, 1.48, 0), (0, 1.6, 0), 0.12, 0.13, 10, shirt)
        belt(k, 0.97, 0.2, 0.158, 0.05, 'Rubber', 'MetalLight')
    else:
        face(k, g, skin, dark, hair, seed, seed % 3 != 0, open_=0.02 + 0.03 * (seed % 2))
        hem = 0.6 if coat else 0.9
        rows = ([(0.56, 0.235, 0.19, -0.01), (0.72, 0.215, 0.17, 0)] if coat else []) + [(0.88 if not coat else 0.9, 0.172, 0.13, 0), (1.0, 0.172, 0.125, 0), (1.12, 0.158, 0.114, 0), (1.24, 0.175, 0.124, 0), (1.36, 0.2, 0.134, 0), (1.45, 0.186, 0.124, 0), (1.51, 0.105, 0.088, 0)]
        off = 2 if coat else 0
        torn = {(off + 2, 6), (off + 2, 7), (off + 3, 6), (off + 3, 7), (off + 3, 8), (off + 4, 7)} | ({(0, 1), (0, 5), (1, 5), (0, 9)} if coat else {(0, 4), (0, 9)})
        front = (lambda i, s: (i, s) in torn or coat and s in (2, 3) and i < 6) if coat else (lambda i, s: (i, s) in torn)
        torso(k, rows, lambda i, s: 'Blood' if (i * 5 + s * 3 + seed) % 13 == 0 else shirt, 12, front, jag=0.06, seed=seed)
        if coat:
            torso(k, [(0.9, 0.155, 0.112, 0), (1.08, 0.146, 0.101, 0), (1.24, 0.163, 0.112, 0), (1.44, 0.172, 0.114, 0)], 'ClothBlue' if seed % 2 else 'PlasterMint', 12, None, caps=(False, False))
            k.on('peito')
            k.box((0.1, 1.33, 0.13), (0.07, 0.09, 0.012), 'EyeWhite', (-8, 0, 0), 0.004)
        if tie:
            k.on('peito', 'tronco')
            k.box((0.01, 1.3, 0.137), (0.055, 0.26, 0.014), tie, (0, 4, 6), 0.004)
        if style == 'colete':
            k.on('peito', 'tronco')
            for s in (-1, 1):
                k.box((s * 0.088, 1.23, 0.135), (0.125, 0.42, 0.075), 'LifeVest', (s * 9, 0, 0), 0.028)
                k.box((s * 0.088, 1.2, 0.176), (0.13, 0.035, 0.01), 'EyeWhite')
            k.box((0, 1.24, -0.125), (0.3, 0.4, 0.06), 'LifeVest', bevel=0.025)
            k.path([(-0.09, 1.42, 0.12), (-0.115, 1.53, 0.0), (0, 1.55, -0.1), (0.115, 1.53, 0.0), (0.09, 1.42, 0.12)], 0.045, 7, 'LifeVest')
            k.on('tronco')
            k.rings([ellipse(1.1, 0.186, 0.148), ellipse(1.14, 0.188, 0.15)], 'Black', (False, False), True)
            g.on('peito')
            g.blob((0.13, 1.4, 0.15), 0.02, 'Red', 0)
        if style == 'farda':
            k.on('peito', 'tronco')
            torso(k, [(1.1, 0.178, 0.142, 0), (1.2, 0.192, 0.15, 0), (1.34, 0.212, 0.158, 0), (1.42, 0.19, 0.14, 0)], 'ClothOlive', 12)
            k.on('peito', 'tronco')
            for q in range(3): k.box((-0.1 + q * 0.1, 1.15, 0.152), (0.08, 0.1, 0.04), 'ClothKhaki', bevel=0.012)
            k.on('cabeca')
            k.blob((0, 1.735, -0.01), (0.15, 0.115, 0.165), 'ClothOlive', 1, 0, 1, True, False, 0, -0.02)
        if style == 'jaleco' and seed % 2 == 0:
            k.on('cabeca')
            k.tube((0, 1.78, -0.01), (0, 1.86, -0.015), 0.135, 0.125, 12, 'LabWhite')
    for s, e in ((-1, 'E'), (1, 'D')):
        limb(k, ['braco' + e, 'antebraco' + e], [0.054, 0.047, 0.038, 0.041, 0.028], lambda i, q: 'RotFlesh' if e == 'D' and i in (6, 7) and q in (2, 3) else tone(i + 9 * s, q), 8, 5)
        if e == 'D' and not suit:
            k.on('antebraco' + e)
            a, b = bones['antebraco' + e]
            k.tube(a.lerp(b, 0.24) + Vector((0.016, 0, 0.026)), a.lerp(b, 0.8) + Vector((0.01, 0, 0.022)), 0.012, None, 5, 'Bone')
        claw_hand(k, s, e, 0.085, skin if not suit else 'Rubber', seed=seed + s)
        k.on('peito', 'braco' + e)
        k.blob(bones['braco' + e][0] + Vector((s * -0.018, -0.012, 0)), (0.066, 0.056, 0.068), shirt, 2, 0, 1, True)
        long_ = coat or suit
        limb(k, ['braco' + e, 'antebraco' + e], [0.076, 0.068, 0.062, 0.06, 0.054] if long_ else [0.074, 0.07, 0.064, 0.06], shirt, 9, 5, (False, False), 0.035, seed + s, None if long_ and e == 'E' else 0.78 if long_ else 0.42)
        limb(k, ['coxa' + e, 'canela' + e], [0.082, 0.07, 0.05, 0.05, 0.036], lambda i, q: tone(i + 30 * s, q), 8, 5)
        limb(k, ['coxa' + e, 'canela' + e], [0.1, 0.09, 0.075, 0.072, 0.066] if not suit else [0.112, 0.1, 0.09, 0.09, 0.082], pants, 9, 5, (True, False), 0.05, seed + s + 4, None if suit else 0.64 if e == 'E' else 0.93)
        shoe(k, e, 'Rubber' if suit else 'CharLeatherDark', bare=e == 'E' and not suit and seed % 2 == 1, skin=skin)
    k.on('quadril', 'coxaE', 'coxaD')
    k.blob((0, 0.93, 0), (0.165, 0.09, 0.122), pants, 1, 0, 1, True)
    if not suit: belt(k, 0.975, 0.179, 0.137, 0.036, 'CharLeatherDark', 'MetalLight')
    mutation(k, g, 1.0, seed)
    return k.bake(42), g.bake()


def runner(name, rag='ClothRed'):
    k, g = Flesh('corpo;' + name), Flesh('brilho;' + name)
    skin, dark = 'RotPale', 'RotSkin'
    torso(k, [(0.9, 0.11, 0.08, 0), (0.99, 0.118, 0.085, 0), (1.08, 0.088, 0.062, 0), (1.18, 0.11, 0.08, 0), (1.32, 0.152, 0.108, 0), (1.42, 0.15, 0.1, 0), (1.5, 0.075, 0.06, 0), (1.54, 0.045, 0.045, 0)], lambda i, s: 'RotFlesh' if i in (2, 3) and s in (2, 3, 4) else blotch(3, skin, dark, 'RotFlesh', 0.26, 0.44)(i, s))
    ribs(k, -1, 1.17, 1.4, 5, 0.142, 0.1)
    ribs(k, 1, 1.17, 1.4, 5, 0.142, 0.1)
    k.on('quadril', 'tronco', 'peito')
    for i in range(8):
        y = 0.98 + i * 0.066
        k.box((0, y, -0.085 - 0.02 * math.sin(i * 0.5)), (0.035, 0.034, 0.06), 'Bone', (0, 24, 0), 0.01)
    k.on('cabeca')
    k.blob((0, 1.7, -0.02), (0.1, 0.13, 0.155), lambda d: 'RotFlesh' if noise.noise(Vector(d) * 2.6) > 0.3 else skin, 2, 0.02, 4, True, False, 1.4)
    k.box((0, 1.655, 0.1), (0.13, 0.05, 0.06), skin, bevel=0.018)
    k.box((0, 1.69, 0.132), (0.022, 0.04, 0.03), 'Black', bevel=0.006)
    eyes(k, g, 1.725, 0.108, 0.043, 0.024, 3, dark, True, 'ToxicGlow')
    mouth(k, g, 1.59, 0.112, 0.056, skin, 7, 0.085, 5)
    k.on('cabeca', 'peito')
    k.tube((0, 1.48, -0.005), (0, 1.62, 0.0), 0.042, 0.045, 8, dark)
    g.on('tronco')
    for i in range(5): g.blob((0.05 - i * 0.022, 1.1 + i * 0.05, 0.088 + 0.014 * math.sin(i)), 0.016 + 0.006 * (i % 2), 'ToxicGlow', 0)
    for s, e in ((-1, 'E'), (1, 'D')):
        limb(k, ['braco' + e, 'antebraco' + e], [0.042, 0.034, 0.028, 0.032, 0.02], blotch(5 + s, skin, dark, 'RotFlesh', 0.24, 0.38), 7, 5)
        k.on('antebraco' + e)
        a, b = bones['antebraco' + e]
        k.tube(a + Vector((0, 0, -0.02)), a + Vector((s * 0.02, 0.05, -0.13)), 0.022, 0.002, 5, 'Bone')
        claw_hand(k, s, e, 0.17, skin, 'Black', 1.5, 7 + s, 1.05)
        limb(k, ['coxa' + e, 'canela' + e], [0.07, 0.056, 0.04, 0.044, 0.026], blotch(8 + s, skin, dark, 'RotFlesh', 0.24, 0.38), 7, 5)
        shoe(k, e, bare=True, skin=skin)
        limb(k, ['coxa' + e, 'canela' + e], [0.088, 0.082, 0.07], rag, 8, 5, (True, False), 0.06, 9 + s, 0.36)
    k.on('quadril')
    k.blob((0, 0.94, 0), (0.128, 0.075, 0.1), rag, 1, 0.02, 1, True)
    k.on('quadril', 'coxaD')
    for i in range(3): k.face([(0.05 + i * 0.03, 0.93, -0.1), (0.1 + i * 0.03, 0.93, -0.09), (0.09 + i * 0.05, 0.66 + 0.05 * i, -0.15)], rag, False, True)
    mutation(k, g, 0.9, 3)
    return k.bake(42), g.bake()


def bloater(name, cloth='ClothGray', pants='ClothNavy'):
    k, g = Flesh('corpo;' + name), Flesh('brilho;' + name)
    skin, dark = 'RotSkin', 'RotSkinDark'
    k.on('barriga')
    k.blob((0, 1.08, 0.07), (0.44, 0.42, 0.42), lambda d: 'RotFlesh' if noise.noise(Vector(d) * 2.4 + Vector((5, 1, 2))) > 0.26 else (dark if noise.noise(Vector(d) * 3.1) > 0.2 else skin), 3, 0.012, 6, True, False, 1.1)
    k.on('quadril', 'tronco', 'peito')
    torso(k, [(0.8, 0.2, 0.15, 0), (0.95, 0.27, 0.22, 0), (1.15, 0.29, 0.22, 0), (1.35, 0.28, 0.18, -0.01), (1.48, 0.22, 0.14, -0.01), (1.56, 0.1, 0.09, 0)], blotch(4, skin, dark, 'RotFlesh', 0.2, 0.45))
    k.on('peito')
    torso(k, [(1.2, 0.36, 0.3, 0.0), (1.33, 0.325, 0.235, 0), (1.46, 0.26, 0.17, 0), (1.55, 0.12, 0.11, 0)], cloth, 12, lambda i, s: (i, s) in ((0, 2), (0, 3), (0, 4), (0, 8), (1, 3), (0, 11)), jag=0.08, seed=3)
    face(k, g, skin, dark, None, 8, True, 1.68, 0.045, 1.12, False)
    k.on('cabeca', 'peito')
    k.blob((0, 1.56, 0.06), (0.15, 0.085, 0.13), skin, 1, 0.03, 4, True)
    rng = random.Random(6)
    for i in range(30):
        d = Vector((rng.uniform(-1, 1), rng.uniform(-0.75, 0.85), rng.uniform(-0.35, 1))).normalized()
        p = Vector((0, 1.08, 0.07)) + Vector((d.x * 0.44, d.y * 0.42, d.z * 0.42)) * 0.985
        r = rng.uniform(0.022, 0.062)
        k.on('barriga')
        k.blob(p, r * 1.28, 'RotFlesh', 0, 0.05, i, True)
        g.on('barriga')
        g.blob(p + d * r * 0.62, r * 0.86, 'ToxicGlow' if i % 3 else 'ToxicLight', 1 if r > 0.045 else 0, 0.0, i, True)
    for s, e in ((-1, 'E'), (1, 'D')):
        limb(k, ['braco' + e, 'antebraco' + e], [0.1, 0.085, 0.066, 0.07, 0.05], blotch(11 + s, skin, dark, 'RotFlesh', 0.2, 0.42), 9, 5)
        k.on('peito', 'braco' + e)
        k.blob(bones['braco' + e][0], (0.115, 0.1, 0.11), cloth, 1, 0, 1, True)
        claw_hand(k, s, e, 0.09, skin, seed=11 + s, scale=1.35)
        limb(k, ['coxa' + e, 'canela' + e], [0.155, 0.13, 0.1, 0.1, 0.08], pants, 10, 5, (True, False), 0.03, 5 + s, 0.86)
        limb(k, ['coxa' + e, 'canela' + e], [0.14, 0.11, 0.085, 0.085, 0.06], skin, 9, 5)
        shoe(k, e, bare=True, skin=dark)
        g.on('braco' + e)
        a, b = bones['braco' + e]
        for i in range(3): g.blob(a.lerp(b, 0.2 + i * 0.3) + Vector((s * 0.085, 0, 0.03)), 0.028, 'ToxicGlow', 1, 0, 1, True)
    return k.bake(42), g.bake()


def brute(name, cloth='ClothOlive'):
    k, g = Flesh('corpo;' + name), Flesh('brilho;' + name)
    skin, dark, meat = 'RotSkinDark', 'RotSkin', 'RotFlesh'
    k.on('quadril', 'tronco', 'peito')
    paint = blotch(6, skin, dark, meat, 0.26, 0.3)
    rows = [(1.02, 0.27, 0.23, 0), (1.18, 0.31, 0.26, 0), (1.36, 0.31, 0.26, 0.0), (1.58, 0.42, 0.33, -0.02), (1.82, 0.55, 0.4, -0.05), (2.04, 0.56, 0.4, -0.08), (2.22, 0.42, 0.33, -0.09), (2.34, 0.2, 0.2, -0.05)]
    torso(k, rows, paint, 16)
    k.on('peito')
    k.blob((-0.4, 2.08, -0.08), (0.26, 0.24, 0.27), skin, 2, 0.02, 3, True, False, 1.2)
    k.blob((0.5, 2.12, -0.08), (0.42, 0.38, 0.4), lambda d: meat if noise.noise(Vector(d) * 2.2) > 0.18 else skin, 2, 0.02, 4, True, False, 1.4)
    k.blob((0.05, 2.18, -0.3), (0.42, 0.27, 0.26), skin, 2, 0.02, 5, True, False, 1.3)
    for i in range(9):
        a = -0.55 + i * 0.14
        base = Vector((a * 0.9 + 0.08, 2.24 - abs(a) * 0.35, -0.42))
        k.tube(base, base + Vector((a * 0.25, 0.26 + 0.1 * (i % 2), -0.26)), 0.055, 0.004, 6, 'Bone')
    k.box((0, 1.86, 0.33), (0.36, 0.42, 0.1), 'RotFleshDark', bevel=0.05)
    g.on('coracao')
    g.blob((0, 1.86, 0.33), (0.155, 0.175, 0.13), lambda d: 'ToxicGlow' if noise.noise(Vector(d) * 3) > -0.1 else 'ToxicLight', 2, 0.03, 7, True, False, 1.5)
    k.on('peito')
    for q in range(6):
        a = math.tau * q / 6
        k.path([(math.cos(a) * 0.12, 1.86 + math.sin(a) * 0.14, 0.4), (math.cos(a) * 0.24, 1.86 + math.sin(a) * 0.26, 0.385), (math.cos(a) * 0.36, 1.86 + math.sin(a) * 0.36, 0.33)], [0.026, 0.022, 0.012], 5, 'RotFleshDark')
    for s, e in ((-1, 'E'), (1, 'D')):
        k.on('placa' + e)
        for i in range(4):
            y = 1.68 + i * 0.12
            w = 0.36 - abs(i - 1.5) * 0.03
            k.path([(s * w, y + 0.02, 0.24), (s * w * 0.72, y, 0.42), (s * 0.03, y - 0.02, 0.475)], [0.05, 0.052, 0.038], 6, 'Bone')
    k.on('cabeca')
    k.blob((0.0, 2.34, 0.26), (0.16, 0.17, 0.19), lambda d: meat if noise.noise(Vector(d) * 2.3 + Vector((3, 0, 0))) > 0.2 else skin, 2, 0.02, 9, True, False, 1.3)
    k.box((0, 2.395, 0.4), (0.27, 0.06, 0.1), skin, (0, 14, 0), 0.025)
    for s in (-1, 1):
        k.blob((s * 0.07, 2.345, 0.42), (0.042, 0.034, 0.03), 'Black', 1, 0, 1, True)
        g.on('cabeca')
        g.blob((s * 0.07, 2.345, 0.442), (0.02, 0.018, 0.014), 'ToxicGlow', 1, 0, 1, True)
    k.box((0, 2.3, 0.445), (0.035, 0.05, 0.03), 'Black', bevel=0.008)
    k.box((0, 2.245, 0.41), (0.19, 0.075, 0.07), 'Black', bevel=0.012)
    for i in range(6): k.tube((-0.08 + i * 0.032, 2.285, 0.44), (-0.08 + i * 0.032, 2.235, 0.447), 0.015, 0.004, 5, 'CharTeeth')
    k.on('mandibula')
    k.box((0, 2.175, 0.37), (0.23, 0.08, 0.19), skin, (0, 8, 0), 0.03)
    for i in range(5): k.tube((-0.08 + i * 0.04, 2.2, 0.445), (-0.08 + i * 0.04, 2.265, 0.455), 0.017, 0.004, 5, 'CharTeeth')
    for s in (-1, 1): k.tube((s * 0.105, 2.19, 0.43), (s * 0.13, 2.33, 0.48), 0.026, 0.004, 6, 'Bone')
    limb(k, ['bracoE', 'antebracoE'], [0.17, 0.14, 0.105, 0.115, 0.08], paint, 10, 5)
    claw_hand(k, -1, 'E', 0.22, skin, 'Bone', 1.2, 21, 2.0)
    limb(k, ['bracoD', 'antebracoD'], [0.27, 0.25, 0.23, 0.3, 0.27], paint, 12, 6)
    k.on('maoD')
    a, b = bones['maoD']
    k.blob(a.lerp(b, 0.35), (0.33, 0.34, 0.36), lambda d: 'Bone' if noise.noise(Vector(d) * 2.1 + Vector((8, 0, 0))) > 0.05 else meat, 2, 0.03, 13, True, False, 1.8)
    rng = random.Random(14)
    for i in range(15):
        d = Vector((rng.uniform(-1, 1), rng.uniform(-1, 0.5), rng.uniform(-1, 1))).normalized()
        p = a.lerp(b, 0.35) + d * 0.29
        k.tube(p, p + d * rng.uniform(0.14, 0.32), 0.065, 0.004, 6, 'Bone')
    k.on('antebracoD')
    a, b = bones['antebracoD']
    with k.frame(*(a.lerp(b, 0.45) + Vector((0.23, 0.02, 0.04))), 80, 0, 12): 
        k.box((0, 0, 0), (0.5, 0.62, 0.05), 'MetalPlate', bevel=0.02)
        for q in (-0.2, 0.2): k.box((0, q, 0.03), (0.44, 0.07, 0.02), 'Hazard')
    g.on('antebracoD', 'bracoD')
    for i in range(7):
        t = i / 6
        p = bones['bracoD'][0].lerp(bones['bracoD'][1], t) if i < 4 else a.lerp(b, (i - 3) / 4)
        g.blob(p + Vector((0.08 * math.sin(i * 2), 0.05, 0.235)), 0.05 + 0.02 * (i % 2), 'ToxicGlow', 1, 0, i, True)
    for s, e in ((-1, 'E'), (1, 'D')):
        limb(k, ['coxa' + e, 'canela' + e], [0.215, 0.185, 0.135, 0.15, 0.1], paint, 10, 5)
        limb(k, ['coxa' + e, 'canela' + e], [0.235, 0.212, 0.165], cloth, 10, 5, (True, False), 0.09, 30 + s, 0.5)
        k.on('pe' + e)
        x = bones['pe' + e][0].x
        k.blob((x, 0.075, 0.07), (0.125, 0.085, 0.22), skin, 1, 0.02, 5, True, False, 0, -0.07)
        for q in range(3): k.tube((x - 0.07 + q * 0.07, 0.06, 0.25), (x - 0.085 + q * 0.085, 0.02, 0.37), 0.034, 0.006, 6, 'Bone')
    k.on('quadril')
    k.blob((0, 1.08, 0), (0.3, 0.16, 0.25), cloth, 1, 0.02, 1, True)
    belt(k, 1.16, 0.322, 0.272, 0.075, 'CharLeatherDark', 'MetalPlate', 16)
    for q, (name_, base, direction, L) in enumerate((('tentaculoA', (0.32, 2.16, -0.3), (0.75, 0.9, -0.5), 1.15), ('tentaculoB', (-0.3, 2.14, -0.32), (-0.95, 0.7, -0.4), 1.25), ('tentaculoC', (0.12, 2.0, -0.4), (0.35, 0.35, -1), 0.95), ('tentaculoD', (-0.14, 1.86, -0.38), (-0.5, 0.1, -1), 0.9))):
        k.on(name_)
        g.on(name_)
        p0, d = Vector(base), Vector(direction).normalized()
        curl = Vector((0, 0.35, 0.9))
        pts = [p0, p0 + d * L * 0.3, p0 + d * L * 0.56 + curl * L * 0.08, p0 + d * L * 0.74 + curl * L * 0.26, p0 + d * L * 0.78 + curl * L * 0.52]
        k.path(pts, [0.1, 0.085, 0.065, 0.045, 0.006], 7, meat)
        k.tube(pts[3], pts[4] + (pts[4] - pts[3]) * 0.3, 0.05, 0.003, 6, 'Bone')
        for t in range(3): g.blob(pts[t].lerp(pts[t + 1], 0.5) + Vector((0, 0.07 - 0.015 * t, -0.03)), 0.042 - 0.008 * t, 'ToxicGlow', 0)
    return k.bake(42), g.bake()


BRUTE = (('coracao', 'peito', (0, 1.86, 0.33), (0, 1.9, 0.4)), ('placaE', 'peito', (-0.34, 1.86, 0.24), (-0.1, 1.86, 0.46)), ('placaD', 'peito', (0.34, 1.86, 0.24), (0.1, 1.86, 0.46)), ('tentaculoA', 'peito', (0.32, 2.16, -0.3), (0.9, 2.8, -0.5)), ('tentaculoB', 'peito', (-0.3, 2.14, -0.32), (-1.0, 2.7, -0.5)), ('tentaculoC', 'peito', (0.12, 2.0, -0.4), (0.4, 2.3, -1.1)), ('tentaculoD', 'peito', (-0.14, 1.86, -0.38), (-0.5, 1.9, -1.1)))

casts = {
    'zumbi': (lambda: rig(extra=SPROUTS), [
        lambda: walker('ilha0', 'ClothWhite', 'ClothNavy', 'BarkDark', 'colete', 1), lambda: walker('ilha1', 'AirlinerTeal', 'ClothBlack', 'WoodDark', 'camisa', 2, 'AirlinerOrange'), lambda: walker('ilha2', 'HazmatSuit', 'HazmatSuit', None, 'traje', 4),
        lambda: walker('tundra0', 'LabWhite', 'LabWhite', None, 'jaleco', 2), lambda: walker('tundra1', 'ClothOlive', 'ClothOlive', 'BarkDark', 'farda', 5), lambda: walker('tundra2', 'LeadGray', 'LeadGray', None, 'traje', 6),
        lambda: walker('deserto0', 'JumpOrange', 'JumpOrange', None, 'camisa', 3), lambda: walker('deserto1', 'LabWhite', 'ClothGray', 'WoodDark', 'jaleco', 7), lambda: walker('deserto2', 'HazmatSuit', 'HazmatSuit', None, 'traje', 8)]),
    'corredor': (lambda: rig(elbow=(0.29, 1.13, -0.02), wrist=(0.31, 0.78, 0.02), hand=(0.32, 0.6, 0.05), shoulder=(0.17, 1.43), extra=SPROUTS), [lambda: runner('ilha0', 'AirlinerTeal'), lambda: runner('tundra0', 'LabWhite'), lambda: runner('deserto0', 'JumpOrange')]),
    'inchado': (lambda: rig(hip=0.86, knee=0.46, chest=1.25, neck=1.54, head=1.86, shoulder=(0.29, 1.44), elbow=(0.44, 1.16, 0.02), wrist=(0.47, 0.9, 0.08), hand=(0.48, 0.72, 0.1), stance=0.17, extra=(('barriga', 'tronco', (0, 1.08, 0.02), (0, 1.1, 0.3)),)), [lambda: bloater('ilha0', 'LifeVest', 'ClothNavy'), lambda: bloater('tundra0', 'LabWhite', 'ClothGray'), lambda: bloater('deserto0', 'JumpOrange', 'JumpOrange')]),
    'brutal': (lambda: rig(hip=1.1, knee=0.58, chest=1.55, neck=2.18, head=2.5, shoulder=(0.5, 2.06), elbow=(0.78, 1.5, 0.02), wrist=(0.82, 0.94, 0.14), hand=(0.83, 0.62, 0.2), stance=0.22, extra=BRUTE), [lambda: brute('ilha0', 'ClothNavy'), lambda: brute('tundra0', 'ClothOlive'), lambda: brute('deserto0', 'JumpOrange')]),
}


def fix_brute():
    bones['cabeca'] = (Vector((0, 2.2, 0.12)), Vector((0, 2.45, 0.3)))
    bones['mandibula'] = (Vector((0, 2.21, 0.26)), Vector((0, 2.17, 0.46)))


if __name__ == '__main__':
    options = args()
    wanted = [o for o in options if o in casts] or list(casts)
    for who in wanted:
        make, looks = casts[who]
        reset()
        make()
        if who == 'brutal': fix_brute()
        objects = []
        for look in looks: objects.append(look())
        for name, (a, b) in bones.items():
            e = bpy.data.objects.new('osso;' + name, None)
            e.location = flip @ a
            bpy.context.scene.collection.objects.link(e)
        bpy.context.view_layer.update()
        for name, parent in parents.items():
            if not parent: continue
            child = bpy.data.objects['osso;' + name]
            child.parent = bpy.data.objects['osso;' + parent]
            child.matrix_parent_inverse = bpy.data.objects['osso;' + parent].matrix_world.inverted()
        bpy.context.view_layer.update()
        if 'exporta' in options: export('DEADZONE/' + who)
        if 'foto' in options:
            studio((0.5, 0.56, 0.5), 0.75, 2.6, (52, 30))
            step_ = 1.15 if who != 'brutal' else 2.6
            if who == 'inchado': step_ = 1.5
            shown = objects if who == 'zumbi' else objects[:1]
            for i, pair in enumerate(shown):
                for o in pair:
                    if o: o.location.x -= (i - (len(shown) - 1) / 2) * step_
            for pair in objects:
                if pair not in shown:
                    for o in pair:
                        if o: o.hide_render = True
            tall = 2.9 if who == 'brutal' else 1.9
            wide = step_ * len(shown)
            d = max(tall * 1.5, wide * 0.92)
            photo(who + '_frente', (0.2 * d, tall * 0.75, d), (0, tall * 0.5, 0), 36, (1500 if who == 'zumbi' else 700, 640))
            photo(who + '_costas', (-0.5 * d, tall * 0.85, -d * 0.9), (0, tall * 0.52, 0), 36, (1500 if who == 'zumbi' else 700, 640))
            if who == 'zumbi': photo('zumbi_perto', (step_ * 3.4, 1.62, 2.5), (step_ * 3.4, 1.2, 0), 34, (900, 640))
