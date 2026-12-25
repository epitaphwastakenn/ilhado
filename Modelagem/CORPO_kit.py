import math, os, re, struct
import numpy as np

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
scripts = os.path.join(root, 'Assets/Ilhado/Scripts')
library = os.path.join(root, 'Logs/ref/CharacterParts.bytes')
groups = ['Body', 'Face', 'Hair', 'HairUnderHat', 'Beard', 'Hat', 'Glasses', 'Mask', 'Shirt', 'Vest', 'Backpack', 'Pants', 'Relic', 'Gear', 'EyeRight', 'EyeLeft', 'Brows', 'Nose', 'Mouth', 'Ears', 'EarsUnderHat', 'HairUnderFlaps', 'BeardUnderCloth', 'BeardUnderGas', 'FootRight', 'FootLeft', 'SockRight', 'SockLeft', 'Underwear', 'Earrings', 'Piercing', 'FaceGear', 'Necklace', 'WristRight', 'WristLeft', 'Ring', 'ViewArmRight', 'ViewArmLeft', 'ViewWristRight', 'ViewWristLeft', 'ViewRing', 'ViewCuffRight', 'ViewCuffLeft', 'Straps', 'CosmeticOutfit', 'CosmeticHair', 'CosmeticHairUnderHat']
tau = math.pi * 2

column = [(0.745, 0.222, 0.142, 2.4, 0.0), (0.8, 0.228, 0.152, 2.6, 0.0), (0.86, 0.234, 0.16, 2.7, -0.002), (0.925, 0.229, 0.16, 2.7, 0.004), (0.955, 0.226, 0.161, 2.7, 0.007), (1.0, 0.222, 0.164, 2.7, 0.012), (1.07, 0.222, 0.167, 2.7, 0.016), (1.15, 0.224, 0.164, 2.7, 0.016), (1.215, 0.232, 0.156, 2.7, 0.01), (1.282, 0.252, 0.147, 2.7, 0.002), (1.338, 0.238, 0.133, 2.6, -0.004), (1.368, 0.15, 0.112, 2.3, -0.01), (1.392, 0.094, 0.088, 2.0, -0.006)]
arms = [((0.2568, 1.2715, 0.0), (0.97, -0.242, 0.0), 0.0658, 0.0955), ((0.2793, 1.2621, 0.0), (0.848, -0.53, 0.0), 0.072, 0.0915), ((0.2987, 1.247, 0.0), (0.643, -0.766, 0.0), 0.0753, 0.0885), ((0.3122, 1.226, 0.0), (0.375, -0.927, 0.0), 0.077, 0.0865), ((0.3171, 1.2, 0.0), (0.1045, -0.9945, 0.0), 0.0785, 0.0855), ((0.3172, 1.166, 0.0), (0.0, -1.0, 0.0), 0.0785, 0.0845), ((0.316, 1.125, 0.0), (0.0, -1.0, 0.0), 0.0775, 0.082), ((0.313, 1.062, 0.0), (0.0, -1.0, 0.0), 0.0745, 0.0775), ((0.31, 1.02, -0.002), (0.0, -1.0, 0.0), 0.072, 0.074), ((0.31, 0.98, 0.0), (0.0, -1.0, 0.0), 0.07, 0.072), ((0.31, 0.912, 0.003), (0.0, -1.0, 0.0), 0.0635, 0.066), ((0.31, 0.843, 0.002), (0.0, -1.0, 0.0), 0.049, 0.0535), ((0.31, 0.787, 0.001), (0.0, -1.0, 0.0), 0.0385, 0.0455)]
legs = [((0.126, 0.7, 0.0), 0.116, 0.12), ((0.131, 0.62, 0.0), 0.113, 0.116), ((0.134, 0.53, 0.005), 0.104, 0.106), ((0.135, 0.47, 0.008), 0.098, 0.1), ((0.135, 0.43, 0.01), 0.096, 0.098), ((0.135, 0.39, 0.006), 0.094, 0.096), ((0.136, 0.305, -0.008), 0.0945, 0.0985), ((0.1355, 0.205, -0.0065), 0.0805, 0.0835), ((0.135, 0.122, 0.0), 0.0685, 0.0715)]
crotch = [(0.0, 0.7245, 0.0795), (0.0, 0.708, 0.002), (0.0, 0.7165, -0.0805)]
shoulder_share = [0.24, 0.4, 0.57, 0.74, 0.88, 0.97]

HIPS, TORSO, HEAD = 1, 2, 3
joints = {'arm': (6, 9), 'forearm': (7, 10), 'hand': (8, 11), 'leg': (12, 15), 'shin': (13, 16), 'foot': (14, 17), 'shoulder': (18, 19), 'thigh': (20, 21), 'toes': (32, 33)}
swap = {a: b for pair in joints.values() for a, b in (pair, pair[::-1])}
swap.update({22: 27, 27: 22, 23: 28, 28: 23, 24: 29, 29: 24, 25: 30, 30: 25, 26: 31, 31: 26})


def bone(name, side): return joints[name][1 if side > 0 else 0]
def V(*a): return np.array(a, dtype=float)


def unit(v):
    v = np.asarray(v, dtype=float)
    size = math.sqrt(float(v @ v))
    return v / size if size > 1e-12 else v


def lerp(a, b, t): return a + (b - a) * t


def smooth(a, b, v):
    t = min(1.0, max(0.0, (v - a) / (b - a)))
    return t * t * (3 - 2 * t)


def bell(v, center, width): return math.exp(-((v - center) / width) ** 2)
def sup(value, sq): return math.copysign(abs(value) ** (2.0 / max(0.5, sq)), value)


def curve(knots, v):
    if v <= knots[0][0]: return knots[0][1]
    for (a, p), (b, q) in zip(knots, knots[1:]):
        if v <= b: return p + (q - p) * smooth(a, b, v)
    return knots[-1][1]


def line(knots, v):
    if v <= knots[0][0]: return knots[0][1]
    for (a, p), (b, q) in zip(knots, knots[1:]):
        if v <= b: return p + (q - p) * (v - a) / (b - a)
    return knots[-1][1]


def spread(a, b, n): return [a + (b - a) * i / (n - 1) for i in range(n)]
def wrap(a): return (a + math.pi) % tau - math.pi


def mix(a, b, t):
    out = {k: w * (1 - t) for k, w in a.items()}
    for k, w in b.items(): out[k] = out.get(k, 0.0) + w * t
    return {k: w for k, w in out.items() if w > 1e-5}


def with_bone(w, b, t): return mix(w, {b: 1.0}, min(1.0, max(0.0, t)))


def section(y):
    if y < 0.745: return (y, 0.222 + (0.745 - y) * 0.12, 0.142 + (0.745 - y) * 0.02, 2.4, 0.002)
    for a, b in zip(column, column[1:]):
        if y <= b[0]:
            t = (y - a[0]) / (b[0] - a[0])
            return tuple(p + (q - p) * t for p, q in zip(a, b))
    return column[-1]


def seat(p):
    if p[2] > -0.04 or p[1] > 0.95: return p
    high = (p[1] - 0.79) / (0.075 if p[1] > 0.79 else 0.085)
    bulge = math.exp(-high * high) * min(1.0, max(0.0, (-0.04 - p[2]) / 0.06))
    aside = (abs(p[0]) - 0.1) / 0.062
    cleft = p[0] / 0.03
    return V(p[0], p[1], p[2] - bulge * (0.024 * math.exp(-aside * aside) - 0.006 * math.exp(-cleft * cleft)))


def around(y, theta):
    _, w, d, sq, off = section(y)
    return V(w * sup(math.sin(theta), sq), y, off + d * sup(math.cos(theta), sq))


def outward(y, theta, step=0.004):
    n = np.cross(unit(around(y + step, theta) - around(y - step, theta)), unit(around(y, theta + step) - around(y, theta - step)))
    n = unit(n)
    radial = around(y, theta) - V(0, y, section(y)[4])
    return -n if n @ radial < 0 else n


arcs = {}


def arc_table(y):
    key = round(y, 2)
    if key not in arcs:
        angles = np.linspace(0, math.pi, 97)
        points = np.array([around(key, a) for a in angles])
        lengths = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(points, axis=0), axis=1))])
        arcs[key] = (angles, lengths)
    return arcs[key]


def arc_of(y, theta):
    angles, lengths = arc_table(y)
    t = wrap(theta)
    return math.copysign(float(np.interp(abs(t), angles, lengths)), t)


def theta_of(y, arc):
    angles, lengths = arc_table(y)
    total = lengths[-1]
    a = arc
    while a > total: a -= 2 * total
    while a < -total: a += 2 * total
    return math.copysign(float(np.interp(abs(a), lengths, angles)), a)


def even(y, n): return [theta_of(y, (i / n - 0.5) * 2 * arc_table(y)[1][-1]) for i in range(n)]


def column_skin(p):
    side = 1 if p[0] >= 0 else -1
    across = abs(p[0])
    w = mix({HIPS: 1.0}, {TORSO: 1.0}, smooth(0.875, 1.03, p[1]))
    w = with_bone(w, bone('shoulder', side), smooth(0.17, 0.25, across) * smooth(1.14, 1.25, p[1]) * 0.3)
    return with_bone(w, bone('thigh', side), (1 - smooth(0.72, 0.88, p[1])) * smooth(0.01, 0.13, across) * 0.62)


def torso_skin(p):
    if p[1] > 1.355: return mix({TORSO: 1.0}, {HEAD: 1.0}, smooth(1.36, 1.41, p[1]) * 0.7)
    if p[1] >= 0.745: return column_skin(p)
    return skirt_skin(p)


def skirt_skin(p, reach=1.0):
    top = column_skin(V(p[0], max(p[1], 0.745), p[2]))
    if p[1] >= 0.745: return top
    right = smooth(-0.075, 0.075, p[0])
    drop = max(0.0, legs[0][0][1] - max(p[1], 0.5))
    pair = mix(Limb(-1, 'leg').skin(drop), Limb(1, 'leg').skin(drop), right)
    return mix(top, pair, smooth(0.75, 0.69, p[1]) * reach)


def shared(a, b, c, t): return mix({a: 1.0}, {b: 1.0}, t * 2) if t < 0.5 else mix({b: 1.0}, {c: 1.0}, t * 2 - 1)


def arm_skin_at(side, ring):
    arm, fore = bone('arm', side), bone('forearm', side)
    if ring < 0: return shared(TORSO, bone('shoulder', side), arm, 0.12)
    if ring < 6: return shared(TORSO, bone('shoulder', side), arm, shoulder_share[ring])
    if ring == 7: return mix({arm: 1.0}, {fore: 1.0}, 0.14)
    if ring == 8: return mix({arm: 1.0}, {fore: 1.0}, 0.5)
    if ring == 9: return mix({arm: 1.0}, {fore: 1.0}, 0.86)
    if ring >= 12: return mix({fore: 1.0}, {bone('hand', side): 1.0}, 0.35)
    return {arm: 1.0} if ring < 8 else {fore: 1.0}


def leg_skin_at(side, ring):
    leg, shin = bone('leg', side), bone('shin', side)
    if ring <= 0: return shared(HIPS, bone('thigh', side), leg, 0.64)
    if ring == 1: return shared(HIPS, bone('thigh', side), leg, 0.93)
    if ring in (3, 4, 5): return mix({leg: 1.0}, {shin: 1.0}, {3: 0.15, 4: 0.5, 5: 0.85}[ring])
    if ring >= 8: return mix({shin: 1.0}, {bone('foot', side): 1.0}, 0.35)
    return {leg: 1.0} if ring < 3 else {shin: 1.0}


arm_steps = [0.0]
for first, second in zip(arms, arms[1:]): arm_steps.append(arm_steps[-1] + math.dist(first[0], second[0]))
arm_total = arm_steps[-1]


class Limb:
    def __init__(self, side, kind):
        self.side, self.kind = side, kind
        self.steps = arm_steps if kind == 'arm' else [legs[0][0][1] - leg[0][1] for leg in legs]

    def frame(self, s):
        if self.kind == 'arm':
            if s < 0: return V(0.2568 + s * 0.97, 1.2715 - s * 0.1, 0), V(0.97, -0.242, 0), 0.0658, 0.0955
            i, t = self.find(s)
            a, b = arms[i], arms[i + 1]
            extra = max(0.0, s - self.steps[-1])
            return lerp(V(*a[0]), V(*b[0]), t) + V(0, -extra, 0), unit(lerp(V(*a[1]), V(*b[1]), t)), lerp(a[2], b[2], t), lerp(a[3], b[3], t)
        i, t = self.find(s)
        a, b = legs[i], legs[i + 1]
        extra = max(0.0, s - self.steps[-1])
        center = lerp(V(*a[0]), V(*b[0]), t) + V(0, -extra if s >= 0 else -s, 0)
        return center, V(0, -1, 0), lerp(a[1], b[1], t), lerp(a[2], b[2], t)

    def find(self, s):
        s = min(max(s, 0.0), self.steps[-1])
        for i in range(len(self.steps) - 1):
            if s <= self.steps[i + 1] + 1e-9: return i, (s - self.steps[i]) / (self.steps[i + 1] - self.steps[i])
        return len(self.steps) - 2, 1.0

    def skin(self, s):
        at = arm_skin_at if self.kind == 'arm' else leg_skin_at
        if self.kind == 'arm' and s < 0: return mix(at(self.side, 0), at(self.side, -1), min(1.0, -s / 0.026))
        i, t = self.find(s)
        return mix(at(self.side, i), at(self.side, i + 1), t)

    def point(self, s, angle, grow=0.0, deep=None):
        center, axis, side, front = self.frame(s)
        facing = unit(V(0, 0, 1) - axis * axis[2])
        aside = unit(np.cross(facing, axis))
        p = center + facing * ((front + (grow if deep is None else deep)) * sup(math.cos(angle), 2.2)) + aside * ((side + grow) * sup(math.sin(angle), 2.2))
        if self.kind == 'leg' and s < 0.09: p = seat(p)
        return V(p[0] * self.side, p[1], p[2])

    def normal(self, s, angle, grow=0.0):
        step = 0.01
        a = self.point(s, angle + 0.05, grow) - self.point(s, angle - 0.05, grow)
        b = self.point(s + step, angle, grow) - self.point(s - step, angle, grow)
        n = unit(np.cross(a, b))
        center = self.frame(s)[0]
        radial = self.point(s, angle, grow) - V(center[0] * self.side, center[1], center[2])
        return -n if n @ radial < 0 else n

    def along(self, s): return arm_total - s if self.kind == 'arm' else legs[0][0][1] - s
    def radius(self, s): return sum(self.frame(s)[2:4]) / 2


def slots_table():
    table = {}
    folder = os.path.join(scripts, 'Player')
    for name in ('CharacterLook.cs', 'CharacterLookClothes.cs'):
        text = open(os.path.join(folder, name), encoding='utf8').read()
        for key, value in re.findall(r'public const int (\w+) = (-?\d+);', text): table[key] = int(value)
    return table


slots = slots_table()


def load_palette():
    text = open(os.path.join(scripts, 'Core/Palette.cs'), encoding='utf8').read()
    names = re.findall(r'\b([A-Za-z]\w*)\b', re.search(r'enum Swatch\s*\{(.*?)\}', text, re.S).group(1))
    values = re.findall(r'new Color32\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)', text.split('colors', 1)[1])
    return {name: tuple(int(c) for c in value) for name, value in zip(names, values)}


palette = load_palette()


def shade(color, k): return tuple(min(255.0, c * k) for c in color)
def tint(color, k): return tuple(c + (255 - c) * k for c in color)


def fill_slots(shirt=(200, 200, 200), pants=(90, 110, 150), vest=(110, 120, 70), skin=(232, 178, 138), hair=(92, 58, 38)):
    text = open(os.path.join(scripts, 'Player/CharacterLook.cs'), encoding='utf8').read()
    cloth = open(os.path.join(scripts, 'Player/CharacterLookClothes.cs'), encoding='utf8').read()
    colors = [(255, 0, 255)] * 256
    fixed = re.findall(r'Swatch\.(\w+)', re.search(r'fixedSwatches =\s*\{(.*?)\};', text, re.S).group(1))
    gear = re.findall(r'Swatch\.(\w+)', re.search(r'gearSwatches =\s*\{(.*?)\};', text, re.S).group(1))
    extra = re.findall(r'Color32\((\d+), (\d+), (\d+)', re.search(r'extraColors =\s*\{(.*?)\};', text, re.S).group(1))
    dressed = re.findall(r'Color32\((\d+), (\d+), (\d+)', re.search(r'clothColors =\s*\{(.*?)\};', cloth, re.S).group(1))
    for i, name in enumerate(fixed): colors[64 + i] = palette[name]
    for i, value in enumerate(extra): colors[160 + i] = tuple(int(c) for c in value)
    for i, name in enumerate(gear): colors[200 + i] = palette[name]
    for i, value in enumerate(dressed): colors[100 + i] = tuple(int(c) for c in value)
    colors[0], colors[1], colors[46], colors[47], colors[53], colors[54] = skin, shade(skin, 0.84), shade(skin, 0.62), tint(skin, 0.28), skin, tint(skin, 0.2)
    colors[2] = colors[34] = (70, 44, 30)
    colors[35] = colors[36] = (44, 28, 20)
    colors[3], colors[4], colors[52], colors[5], colors[37] = hair, shade(hair, 0.74), shade(hair, 0.55), shade(hair, 0.82), shade(hair, 0.62)
    colors[32] = colors[40] = (206, 120, 100)
    colors[48], colors[49], colors[50], colors[51] = shade(skin, 0.92), shade(skin, 0.6), (30, 22, 18), (110, 44, 44)
    for base, color, dark in ((16, shirt, 18), (19, pants, 21), (22, vest, None), (24, (190, 50, 50), None), (26, (80, 90, 60), None), (28, (40, 40, 40), None), (30, (150, 40, 40), None)):
        colors[base], colors[base + 1] = color, shade(color, 0.76)
        if dark: colors[dark] = shade(color, 0.58)
    return np.array(colors, dtype=float)


class Cloth:
    def __init__(self):
        self.p, self.w, self.f, self.s, self.maps, self.soft = [], [], [], [], {}, set()

    def add(self, p, w):
        self.p.append(np.asarray(p, dtype=float))
        self.w.append(w)
        return len(self.p) - 1

    def slot(self, name): return name if isinstance(name, int) else slots[name]

    def tri(self, a, b, c, slot, out=None):
        n = np.cross(self.p[b] - self.p[a], self.p[c] - self.p[a])
        if float(n @ n) < 1e-14: return
        if out is not None and n @ out < 0: b, c = c, b
        self.f.append((a, b, c))
        self.s.append(self.slot(slot))

    def quad(self, a, b, c, d, slot, out=None):
        ac, bd = self.p[a] - self.p[c], self.p[b] - self.p[d]
        if ac @ ac <= bd @ bd:
            self.tri(a, b, c, slot, out)
            self.tri(a, c, d, slot, out)
        else:
            self.tri(a, b, d, slot, out)
            self.tri(b, c, d, slot, out)

    def grid(self, points, skins, slot, closed=False, out=None, flip=False):
        ids = [[self.add(p, w) for p, w in zip(row, line)] for row, line in zip(points, skins)]
        return self.weave(ids, slot, closed, out, flip)

    def weave(self, ids, slot, closed=False, out=None, flip=False):
        rows, cols = len(ids), len(ids[0])
        spans = cols if closed else cols - 1
        vote = 0.0
        if out is not None:
            for r in range(rows - 1):
                for c in range(spans):
                    a, b, d, e = ids[r][c], ids[r][(c + 1) % cols], ids[r + 1][(c + 1) % cols], ids[r + 1][c]
                    n = np.cross(self.p[d] - self.p[a], self.p[e] - self.p[b])
                    center = (self.p[a] + self.p[b] + self.p[d] + self.p[e]) / 4
                    vote += float(n @ (out(center) if callable(out) else out))
            flip = vote < 0
        for r in range(rows - 1):
            for c in range(spans):
                a, b, d, e = ids[r][c], ids[r][(c + 1) % cols], ids[r + 1][(c + 1) % cols], ids[r + 1][c]
                tone = slot(r, c) if callable(slot) else slot
                if tone is None: continue
                if flip: self.quad(a, e, d, b, tone)
                else: self.quad(a, b, d, e, tone)
        return ids

    def cap(self, ring, tip, slot, out):
        apex = self.add(tip, self.w[ring[0]])
        for i in range(len(ring)): self.tri(ring[i], ring[(i + 1) % len(ring)], apex, slot, out)

    def map(self, vertex, group, across, along): self.maps[vertex, group] = (across, along)

    def append(self, other, mirrored=False):
        base = len(self.p)
        flip = V(-1, 1, 1)
        self.p += [p * flip if mirrored else p for p in other.p]
        self.w += [{swap.get(k, k): v for k, v in w.items()} if mirrored else w for w in other.w]
        self.f += [((a + base, c + base, b + base) if mirrored else (a + base, b + base, c + base)) for a, b, c in other.f]
        self.s += [{1002: 1003, 1003: 1002, 1004: 1005, 1005: 1004, 1012: 1013, 1013: 1012}.get(s, s) for s in other.s] if mirrored else other.s
        self.soft |= {i + base for i in other.soft}
        for (vertex, group), (across, along) in other.maps.items():
            if mirrored: group = {2: 3, 3: 2, 4: 5, 5: 4, 8: 9, 9: 8}.get(group, group)
            self.maps[vertex + base, group] = (-across if mirrored else across, along)
        return self

    def twin(self):
        copy = Cloth()
        copy.append(self)
        copy.append(self, True)
        return copy

    def mesh(self, crease=50):
        points = np.array(self.p)
        faces = np.array(self.f, dtype=int)
        a, b, c = points[faces[:, 0]], points[faces[:, 1]], points[faces[:, 2]]
        normals = np.cross(b - a, c - a)
        normals /= np.maximum(np.linalg.norm(normals, axis=1, keepdims=True), 1e-12)

        def corner(p, q, r):
            u, v = q - p, r - p
            u /= np.maximum(np.linalg.norm(u, axis=1, keepdims=True), 1e-12)
            v /= np.maximum(np.linalg.norm(v, axis=1, keepdims=True), 1e-12)
            return np.arccos(np.clip((u * v).sum(1), -1, 1))

        angle = np.stack([corner(a, b, c), corner(b, c, a), corner(c, a, b)], 1)
        touching = [[] for _ in range(len(points))]
        for t, face in enumerate(self.f):
            for k in range(3): touching[face[k]].append((t, angle[t, k]))
        limit = math.cos(math.radians(crease))
        seen, out_p, out_n, out_uv, out_w, out_i = {}, [], [], [], [], []
        for t, face in enumerate(self.f):
            slot = self.s[t]
            coords = self.corner_uv(face, slot)
            for k in range(3):
                v = face[k]
                bar = -0.5 if v in self.soft else limit
                n = np.zeros(3)
                for other, share in touching[v]:
                    if normals[other] @ normals[t] >= bar: n = n + normals[other] * share
                n = unit(n) if n @ n > 1e-10 else normals[t]
                key = (v, int(round(n[0] * 60)), int(round(n[1] * 60)), int(round(n[2] * 60)), coords[k])
                index = seen.get(key)
                if index is None:
                    index = seen[key] = len(out_p)
                    out_p.append(points[v])
                    out_n.append(n)
                    out_uv.append(coords[k])
                    out_w.append(self.w[v])
                out_i.append(index)
        return Mesh(np.array(out_p), np.array(out_n), np.array(out_uv), out_w, np.array(out_i, dtype=int).reshape(-1, 3))

    def corner_uv(self, face, slot):
        if slot < 1000: return [palette_uv(slot)] * 3
        group = {1012: 8, 1013: 9}.get(slot, slot - 1000)
        raw = [self.maps[v, group] for v in face]
        anchor = next((u for u, _ in raw if abs(u) < 0.499), 0.0)
        out = []
        for u, along in raw:
            while u - anchor > 0.5: u -= 1
            while anchor - u > 0.5: u += 1
            out.append(mapped_uv(group, u, along))
        return out


regions = {1: (512, 0, 512, 384, 0.7, 1.4), 2: (0, 384, 224, 384, -0.17, 0.55), 3: (224, 384, 224, 384, -0.17, 0.55), 4: (448, 384, 224, 384, -0.2, 0.76), 5: (672, 384, 224, 384, -0.2, 0.76), 8: (0, 0, 448, 768, -0.17, 0.9), 9: (448, 0, 448, 768, -0.17, 0.9)}
girths = {1: 1.3, 2: 0.44, 3: 0.44, 4: 0.62, 5: 0.62}


def palette_uv(slot): return (round((896 + (slot % 16 + 0.5) * 8) / 1024, 7), round((384 + (slot // 16 + 0.5) * 8) / 768, 7))


def mapped_uv(group, across, along):
    x, y, w, h, low, high = regions[group]
    u = min(1.02, max(-0.02, 0.5 + across))
    v = min(1.0, max(0.0, (along - low) / (high - low)))
    return (round((x + 4 + u * (w - 8)) / 1024, 6), round((y + 4 + v * (h - 8)) / 768, 6))


class Mesh:
    def __init__(self, p, n, uv, w, tris):
        self.p, self.n, self.uv, self.tris = p, n, uv, tris
        self.w = w

    def matrix(self):
        out = np.zeros((len(self.p), 34))
        for i, w in enumerate(self.w):
            for b, k in w.items(): out[i, b] += k
        return out / np.maximum(out.sum(1, keepdims=True), 1e-9)


def read_library(path=library):
    data = open(path, 'rb').read()
    at = 4
    for _ in range(3): at += 4 + struct.unpack_from('<i', data, at)[0] * 12
    head = at
    total = struct.unpack_from('<i', data, at)[0]
    at += 4
    pieces = {}
    kind = np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('uv', '<u2', 2), ('b', 'u1', 4), ('w', 'u1', 4)])
    for i in range(total):
        group, variant, vertices, indices, offset = struct.unpack_from('<BBiii', data, at + i * 14)
        raw = np.frombuffer(data, kind, vertices, offset)
        tris = np.frombuffer(data, '<u2', indices, offset + vertices * 21)
        pieces[group, variant] = (raw, tris)
    return data[:head], pieces


def piece_mesh(piece):
    raw, tris = piece
    n = raw['n'].astype(float)
    n /= np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-9)
    w = [{int(b): k / 255.0 for b, k in zip(bs, ws) if k > 0} for bs, ws in zip(raw['b'], raw['w'])]
    return Mesh(raw['p'] / 12000.0, n, raw['uv'] / 65535.0, w, tris.reshape(-1, 3).astype(int))


def pack(mesh):
    kind = np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('uv', '<u2', 2), ('b', 'u1', 4), ('w', 'u1', 4)])
    raw = np.zeros(len(mesh.p), kind)
    raw['p'] = np.rint(mesh.p * 12000)
    raw['n'] = np.rint(mesh.n * 127)
    raw['uv'] = np.rint(np.clip(mesh.uv, 0, 1) * 65535)
    for i, w in enumerate(mesh.w):
        top = sorted(w.items(), key=lambda pair: -pair[1])[:4]
        total = sum(k for _, k in top)
        for j, (b, k) in enumerate(top):
            raw['b'][i, j] = b
            raw['w'][i, j] = int(round(k / total * 255))
    if len(mesh.p) > 65535: raise ValueError('peca grande demais')
    return raw, mesh.tris.reshape(-1).astype('<u2')


def write_library(path, header, pieces):
    keys = list(pieces)
    out = bytearray(header + struct.pack('<i', len(keys)))
    offset = len(out) + len(keys) * 14
    for key in keys:
        raw, tris = pieces[key]
        out += struct.pack('<BBiii', key[0], key[1], len(raw), len(tris), offset)
        offset += len(raw) * 21 + len(tris) * 2
    for key in keys:
        raw, tris = pieces[key]
        out += raw.tobytes() + tris.tobytes()
    open(path, 'wb').write(out)
    return len(out)
