import math
import numpy as np
from CORPO_corte import *

full = arm_total
elbow = arm_steps[8]


class Top:
    def __init__(self, tight, grow, hem_y=0.875, neck=1.372, cols=40, open_gap=None, slot='shirt', mapped=False, step=0.036, dense=(), top=None, skin=torso_skin, tail=None):
        self.c, self.tight, self.slot, self.mapped = Cloth(), tight, slot, mapped
        self.t = Torso(grow, tight, skin)
        self.hem_y = hem_y
        self.gap = open_gap
        neck_at = top or (lambda theta: neck)
        ys = rows_between(hem_y, 1.335, step, dense) + [1.35, 1.362]
        self.levels = []
        for i, y in enumerate(ys):
            lift = 1 - smooth(hem_y, hem_y + 0.14, y)
            self.levels.append(lambda theta, y=y, lift=lift: min(y + (tail(theta) * lift if tail else 0.0), neck_at(theta)))
        self.levels.append(neck_at)
        if open_gap: self.thetas = None
        else: self.thetas = even(1.05, cols)
        self.cols = cols
        if open_gap:
            rows, skins = [], []
            for level in self.levels:
                row, line_ = [], []
                for k in range(cols + 1):
                    f = k / cols
                    y = level(0.3 if f < 0.5 else -0.3)
                    g = open_gap(y)
                    half = arc_table(min(1.33, max(0.75, y)))[1][-1]
                    u = lerp(g, 2 * half - g, f)
                    theta = theta_of(min(1.33, max(0.75, y)), u if u <= half else u - 2 * half)
                    y = level(theta)
                    row.append((theta, y))
                rows.append(row)
            self.uv = rows
            points = [[self.t.point(*q) for q in row] for row in rows]
            skins = [[self.t.skin(*q) for q in row] for row in rows]
            self.ids = self.c.grid(points, skins, self.tone, False, lambda p: V(p[0], 0, p[2]))
        else:
            self.ids = shell(self.c, self.t, self.thetas, self.levels, self.tone, True)
            self.uv = [[(theta, level(theta)) for theta in self.thetas] for level in self.levels]
        if mapped:
            for row, line_ in zip(self.ids, self.uv):
                for i, (theta, y) in zip(row, line_): map_torso(self.c, i, theta, y)

    def tone(self, r, k):
        if callable(self.slot): return self.slot(self, r, k)
        return 1001 if self.mapped else self.slot

    def edge(self, slot='shirtTrim', depth=0.012, lift=0.004): hem(self.c, self.ids[0], depth, slot, self.gap is None, lift)

    def front_edge(self, slot='shirtTrim', depth=0.012, width=0.012, height=0.0035):
        for k in (0, self.cols):
            path = [row[k] for row in self.uv]
            other = 1 if k == 0 else k - 1
            col = [row[k] for row in self.ids]
            inner = []
            for i, (theta, y) in zip(col, path):
                n = self.t.normal(theta, y)
                inner.append(self.c.add(self.c.p[i] - n * depth, self.c.w[i]))
            away = self.c.p[col[2]] - self.c.p[self.ids[2][other]]
            self.c.weave([col, inner], slot, False, away)

    def stitch(self, level, slot='shirtTrim', width=0.0022, height=0.0016):
        ring_seam(self.c, self.t, self.thetas, level, width, height, slot)

    def sleeves(self, end, grow, slot='shirt', sides=16, step=0.03, dense=(), cuff=None, start=-0.034, mapped=False, detail=None, levels=None):
        part = Cloth()
        limb = Limb(1, 'arm')
        wide = lambda angle, s: grow(angle, s) - 0.007 * smooth(0.004, -0.034, s)
        tube_ = Tube(limb, wide)
        angles = [k * tau / sides for k in range(sides)]
        levels = [start, start * 0.4] + (levels or rows_between(0.0, end, step, dense))
        rows = [[tube_.point(a, s) for a in angles] for s in levels]
        skins = [[tube_.skin(a, s) for a in angles] for s in levels]
        tone = (lambda r, k: slot(levels[r], angles[k])) if callable(slot) else 1002 if mapped else slot

        def out(p):
            s = min(range(len(arms)), key=lambda i: abs(arms[i][0][1] - p[1]) + (0.05 if i < 2 and p[0] > 0.3 else 0))
            return p - V(*arms[s][0])

        ids = part.grid(rows, skins, tone, True, out)
        if mapped:
            put = map_limb(limb)
            for row, s in zip(ids, levels):
                for i, a in zip(row, angles): put(part, i, a, s)
        if cuff is None:
            center = V(*limb.frame(end)[0])
            inner = [part.add(center + (part.p[i] - center) * 0.86 + V(0, 0.004, 0), part.w[i]) for i in ids[-1]]
            part.weave([ids[-1], inner], 'shirtDark', True, V(0, -1, 0))
        else: cuff(part, tube_, angles)
        if detail: detail(part, tube_)
        self.c.append(part)
        self.c.append(part, True)
        return tube_

    def patch_skin(self, theta, y): return self.t.skin(theta, y)


def rib_cuff(a, b, height=0.004, slot='shirtTrim', ribs=0.0014, sides=20):
    def make(part, surface, angles):
        base = Tube(surface.limb, lambda angle, s: 0.004)
        band(part, base, [k * tau / sides for k in range(sides)], b, a, height, slot, ribs=ribs, inner=-0.004)
    return make


def fold_cuff(a, b, height=0.004, slot='shirtTrim', stud=None):
    def make(part, surface, angles):
        band(part, surface, angles, b, a, height, slot, inner=-0.012, soft=0.002)
        if stud: button(part, surface, math.pi * 0.75, (a + b) / 2, 0.0055, stud, height + 0.004)
    return make


def zipper(top, low, high, slot='metalLight', cloth='shirtTrim', wide=0.0075, pull=None, theta=0.0):
    ys = spread(low, high, 12)
    for side in (-1, 1): seam(top.c, top.t, [(theta + side * wide / 0.16, y) for y in ys], 0.0045, 0.0045, cloth)
    seam(top.c, top.t, [(theta, y) for y in ys], 0.0035, 0.0042, slot, True)
    if pull:
        p, n, up, right = frame_at(top.t, theta, pull)
        box(top.c, p + n * 0.0085 - up * 0.008, (0.0052, 0.0125, 0.0022), slot, top.t.skin(theta, pull), np.array([right, up, n]), sq=3)


def heart(top, theta, y, size, slot, height):
    p, n, up, right = frame_at(top.t, theta, y)
    skin = top.t.skin(theta, y)
    ring = []
    for k in range(14):
        a = k * tau / 14
        x = 16 * math.sin(a) ** 3 / 16
        z = (13 * math.cos(a) - 5 * math.cos(2 * a) - 2 * math.cos(3 * a) - math.cos(4 * a)) / 16
        ring.append((x * size, z * size))
    low = [top.c.add(p + right * x + up * z + n * (height - 0.004), skin) for x, z in ring]
    high = [top.c.add(p + right * x * 0.86 + up * z * 0.86 + n * height, skin) for x, z in ring]
    top.c.weave([low, high], slot, True, lambda q: q - p)
    top.c.cap(high, p + n * (height + 0.0008), slot, n)


def camiseta(tight):
    folds = drape([((0.27, 1.19), (0.13, 1.09), 0.013, 0.0055), ((0.25, 1.06), (0.12, 0.98), 0.012, 0.0045), ((0.3, 1.0), (0.2, 0.93), 0.012, 0.004)])

    def grow(theta, y): return 0.0085 + 0.011 * smooth(1.08, 0.9, y) + folds(theta, y) + 0.0035 * math.cos(5 * theta + 0.6) * smooth(1.0, 0.88, y)

    t = Top(tight, grow, hem_y=0.872, step=0.031)
    t.edge()
    t.stitch(0.889)
    marks = crumple([(0.09, 2.6, 0.012, 0.004), (0.125, 0.6, 0.011, 0.004)])
    t.sleeves(arm_steps[6] + 0.018, lambda a, s: 0.0105 + 0.0075 * smooth(0.06, 0.17, s) + marks(a, s), step=0.022, detail=lambda part, tube_: (ring_seam(part, tube_, [k * tau / 16 for k in range(16)], 0.012, 0.0026, 0.002, 'shirtTrim'), ring_seam(part, tube_, [k * tau / 16 for k in range(16)], arm_steps[6] + 0.004, 0.0022, 0.0016, 'shirtTrim')))
    neck_rib(t.c, t.t, 'shirtTrim', 0.03, 0.006)
    if not tight:
        pocket(t.c, t.t, 0.62, 1.2, 0.03, 0.033, 0.0035, 'shirt')
        seam(t.c, t.t, [(*t.t.locate(0.62, 1.2, x, 0.024),) for x in spread(-0.029, 0.029, 5)], 0.0022, 0.0058, 'shirtTrim')
        heart(t, 0.62, 1.193, 0.0125, 'shirtDark', 0.0055)
    return t.c


def moletom(tight):
    folds = drape([((0.28, 1.18), (0.12, 1.12), 0.015, 0.008), ((0.29, 1.02), (0.14, 0.96), 0.014, 0.007), ((0.24, 1.09), (0.33, 0.99), 0.013, 0.006)])

    def grow(theta, y): return 0.016 + 0.014 * bell(y, 0.95, 0.045) - 0.008 * smooth(0.925, 0.9, y) + folds(theta, y)

    t = Top(tight, grow, hem_y=0.902, step=0.03, neck=1.368)
    band(t.c, Torso(lambda a, y: 0.012), even(0.9, 48), 0.868, 0.912, 0.004, 'shirtTrim', ribs=0.002, inner=-0.008)
    marks = crumple([(elbow - 0.055, 3.4, 0.012, 0.007), (elbow - 0.01, 0.3, 0.012, 0.008), (elbow + 0.04, 0.0, 0.012, 0.007), (0.13, 0.4, 0.014, 0.005), (full - 0.075, 1.2, 0.013, 0.008), (full - 0.045, 3.6, 0.012, 0.007)])
    t.sleeves(full - 0.018, lambda a, s: 0.0165 + marks(a, s) + 0.009 * smooth(full - 0.16, full - 0.06, s) - 0.012 * smooth(full - 0.035, full - 0.018, s), step=0.026, dense=((elbow - 0.09, elbow + 0.07, 0.014), (full - 0.1, full, 0.013)), cuff=rib_cuff(full - 0.026, full + 0.012, 0.007), detail=lambda part, tube_: ring_seam(part, tube_, [k * tau / 16 for k in range(16)], 0.02, 0.003, 0.0026, 'shirtTrim'))
    if not tight:
        kangaroo(t)
    hood(t)
    for side in (-1, 1):
        path = [t.t.point(side * lerp(0.24, 0.3, f), lerp(1.352, 1.2 if side > 0 else 1.215, f), 0.0065 + (0.006 if f < 0.2 else 0.0)) for f in spread(0, 1, 6)]
        skin = t.t.skin(side * 0.26, 1.28)
        tube(t.c, path, [0.0044] * 6, 'lace', skin, 6)
        tube(t.c, [path[-1], path[-1] + V(0, -0.016, 0.0)], [0.0056, 0.0052], 'metalLight', skin, 6)
    return t.c


def kangaroo(t):
    c, s = t.c, t.t
    rows, skins, slot = [], [], 'shirt'
    outline = [(0.945, 0.112), (0.985, 0.116), (1.0, 0.112), (1.06, 0.07), (1.068, 0.062)]
    for y, half in outline:
        row, line_ = [], []
        for f in spread(-1, 1, 13):
            theta = theta_of(y, f * half)
            puff = 0.011 * (1 - abs(f) ** 4) * smooth(0.94, 0.965, y) + 0.004
            row.append(s.point(theta, y, puff if y not in (0.945, 1.068) else 0.003))
            line_.append(s.skin(theta, y))
        rows.append(row)
        skins.append(line_)
    c.grid(rows, skins, 'shirt', False, V(0, 0, 1))
    for side in (-1, 1):
        path = [(theta_of(y, side * half * 0.97), y) for y, half in ((0.996, 0.112), (1.015, 0.1), (1.035, 0.087), (1.06, 0.07))]
        seam(c, s, path, 0.0052, 0.0125, 'shirtTrim')
        seam(c, s, [(theta_of(y, side * 0.114), y) for y in (0.943, 0.965, 0.99)], 0.0028, 0.007, 'shirtTrim')
    seam(c, s, [(theta_of(1.064, x), 1.064) for x in spread(-0.066, 0.066, 7)], 0.0035, 0.007, 'shirtTrim')


def hood(t, slot='shirt', inner='shirtDark', size=1.0, trim=None):
    c = t.c
    columns, sides = 20, 12
    rows, skins = [], []
    for i in range(columns):
        f = i / (columns - 1)
        theta = lerp(0.2, tau - 0.2, f)
        a = abs(wrap(theta))
        behind = smooth(1.2, 2.7, a)
        y = descend(theta, lerp(0.034, 0.045, behind))
        base = t.t.point(theta, y, 0.0)
        n = unit(V(math.sin(theta), 0, math.cos(theta)))
        thick = lerp(0.016, 0.034, behind) * size * lerp(0.55, 1.0, smooth(0.0, 0.12, min(f, 1 - f)))
        tall = lerp(0.02, 0.045, behind) * size * lerp(0.6, 1.0, smooth(0.0, 0.12, min(f, 1 - f)))
        center = base + n * (thick * 0.55 + 0.012 * behind) + V(0, tall * lerp(0.35, -0.12, behind), 0)
        center[1] = min(center[1], 1.386 - tall * 0.5)
        row = []
        for k in range(sides):
            b = k * tau / sides
            up, side = math.cos(b), math.sin(b)
            hang = -0.075 * behind ** 2 * max(0.0, -up) * size * (0.55 + 0.45 * math.cos(wrap(theta - math.pi) * 1.3))
            pinch = 0.62 if side < 0 else 1.0
            row.append(center + n * (thick * side * pinch + (0.012 * behind * max(0.0, -up))) + V(0, tall * up + hang, 0))
        rows.append(row)
        skin = mix({TORSO: 1.0}, {HEAD: 1.0}, 0.06)
        skins.append([skin] * sides)
    ids = [[c.add(p, w) for p, w in zip(row, line_)] for row, line_ in zip(rows, skins)]
    centers = [sum(row) / sides for row in rows]
    for i in range(columns - 1):
        for k in range(sides):
            j = (k + 1) % sides
            q = [ids[i][k], ids[i][j], ids[i + 1][j], ids[i + 1][k]]
            middle = sum(c.p[v] for v in q) / 4
            tone = inner if k in (9, 10) else (trim if trim and k in (11, 0) else slot)
            c.quad(*q, tone, middle - (centers[i] + centers[i + 1]) / 2)
    for row, center, other in ((ids[0], centers[0], centers[1]), (ids[-1], centers[-1], centers[-2])):
        d = unit(center - other)
        c.cap(row, center + d * 0.008, slot, d)


def jaqueta(tight):
    folds = drape([((0.28, 1.19), (0.13, 1.13), 0.014, 0.006), ((0.29, 1.03), (0.15, 0.965), 0.013, 0.007), ((0.2, 1.0), (0.32, 1.07), 0.013, 0.005)])

    def grow(theta, y): return 0.0165 + 0.012 * bell(y, 0.945, 0.04) - 0.008 * smooth(0.925, 0.9, y) + folds(theta, y)

    t = Top(tight, grow, hem_y=0.902, step=0.031, neck=1.37)
    band(t.c, Torso(lambda a, y: 0.012), even(0.9, 48), 0.866, 0.914, 0.0045, 'shirtDark', ribs=0.002, inner=-0.008)
    marks = crumple([(elbow - 0.05, 3.4, 0.012, 0.006), (elbow - 0.012, 0.2, 0.011, 0.008), (elbow + 0.035, 0.0, 0.012, 0.007), (full - 0.07, 1.2, 0.013, 0.007), (0.12, 0.5, 0.013, 0.005)])

    def arm(part, tube_):
        ring = [k * tau / 16 for k in range(16)]
        ring_seam(part, tube_, ring, 0.02, 0.0034, 0.0032, 'shirtTrim')
        pad(part, tube_, math.pi * 1.02, elbow + 0.004, 0.036, 0.05, 0.005, 'shirtTrim', sq=2.8)

    t.sleeves(full - 0.018, lambda a, s: 0.0155 + marks(a, s) + 0.007 * smooth(full - 0.16, full - 0.06, s) - 0.01 * smooth(full - 0.035, full - 0.018, s), step=0.027, dense=((elbow - 0.09, elbow + 0.07, 0.014), (full - 0.1, full, 0.014)), cuff=rib_cuff(full - 0.026, full + 0.012, 0.007, 'shirtDark'), detail=arm)
    zipper(t, 0.87, 1.34, pull=1.27)
    collar(t.c, t.t, 'shirtTrim', gap=0.11, fall=0.05, tip=0.082, lift=0.012)
    if not tight:
        for side in (-1, 1):
            pocket(t.c, t.t, side * 0.62, 1.19, 0.042, 0.04, 0.006, 'shirt', 'shirtTrim', 'metalLight')
            a = [(*t.t.locate(side * 0.72, 1.02, side * lerp(-0.018, 0.018, f), lerp(0.045, -0.045, f)),) for f in spread(0, 1, 6)]
            seam(t.c, t.t, a, 0.0075, 0.005, 'shirtTrim')
            seam(t.c, t.t, a, 0.0028, 0.0068, 'metalLight', True)
    for side in (-1, 1):
        yoke = [(theta_of(1.25, side * u), 1.262 + 0.012 * math.cos(u * 14)) for u in spread(0.05, 0.27, 9)]
        if not tight: seam(t.c, t.t, yoke, 0.0026, 0.0024, 'shirtTrim')
    seam(t.c, t.t, [(theta_of(1.26, u) if abs(u) < 0.62 else 0, 1.262) for u in [x + 0.33 for x in spread(0.03, 0.6, 15)]], 0.0026, 0.0024, 'shirtTrim')
    return t.c




def combate(tight):
    folds = drape([((0.28, 1.19), (0.12, 1.12), 0.012, 0.006), ((0.3, 1.04), (0.14, 0.97), 0.012, 0.006)])

    def grow(theta, y): return 0.0085 + 0.004 * smooth(1.05, 0.9, y) + folds(theta, y)

    t = Top(tight, grow, hem_y=0.878, step=0.036, slot=lambda top, r, k: 'shirtTrim' if abs(abs(wrap(top.thetas[k] + 0.06)) - math.pi / 2) < 0.5 or r > 10 else 'shirt')
    t.edge()
    marks = crumple([(elbow - 0.055, 3.4, 0.011, 0.006), (elbow + 0.045, 0.0, 0.011, 0.007), (0.1, 0.4, 0.013, 0.005), (full - 0.06, 1.2, 0.012, 0.006)])

    def arm(part, tube_):
        ring = [k * tau / 16 for k in range(16)]
        ring_seam(part, tube_, ring, 0.006, 0.003, 0.0026, 'combatDark')
        pad(part, tube_, math.pi, elbow, 0.046, 0.054, 0.012, 'combatDark', sq=3, rim='combatPlate')
        for lift in (-0.026, 0.0, 0.026): seam(part, tube_, [tube_.locate(math.pi, elbow, x, lift) for x in spread(-0.03, 0.03, 5)], 0.0034, 0.0155, 'combatPlate')
        pocket(part, tube_, math.pi / 2, 0.105, 0.036, 0.042, 0.007, 'shirtTrim', 'shirtDark')
        pad(part, tube_, math.pi / 2, 0.112, 0.02, 0.013, 0.0095, 'gearCoyote', sq=5)

    t.sleeves(full - 0.004, lambda a, s: 0.0125 + marks(a, s) - 0.004 * smooth(full - 0.05, full - 0.01, s), step=0.028, dense=((elbow - 0.09, elbow + 0.07, 0.015), (full - 0.08, full, 0.016)), cuff=fold_cuff(full - 0.022, full + 0.008, 0.0045, 'combatDark'), detail=arm, mapped=True)
    if not tight: zipper(t, 1.2, 1.35, pull=1.215, cloth='shirtDark')
    c = t.c
    band(c, t.t, even(1.3, 40), lambda a: descend(a, 0.034), lambda a: 1.391, 0.009, 'shirtTrim', inner=-0.006)
    for side in (-1, 1): seam(c, t.t, [(side * theta_of(y, 0.255 + 0.03 * math.sin((y - 0.88) * 9)), y) for y in spread(0.88, 1.2, 9)], 0.0028, 0.0024, 'shirtDark')
    for side in (-1, 1): sheet(c, t.t, [side * a for a in (1.05, 1.25, 1.57, 1.9, 2.1)], [1.3, 1.325, 1.342], 'combatDark', 0.004, 0.006)
    return c


def casaco(tight):
    folds = drape([((0.3, 1.19), (0.18, 1.1), 0.014, 0.007), ((0.33, 0.98), (0.3, 0.72), 0.02, 0.007), ((0.48, 0.95), (0.52, 0.7), 0.022, 0.009)])

    def grow(theta, y):
        a = abs(wrap(theta))
        return 0.0175 + 0.02 * smooth(1.0, 0.62, y) + 0.004 * smooth(1.05, 0.98, y) + folds(theta, y) + 0.007 * math.cos(9 * theta) * smooth(0.95, 0.68, y) * smooth(0.6, 1.3, a)

    opening = lambda y: lerp(0.052, 0.036, smooth(0.9, 1.1, y)) + 0.062 * smooth(0.94, 0.62, y) + 0.012 * smooth(1.18, 1.34, y)
    t = Top(tight, grow, hem_y=0.63, step=0.043, open_gap=opening, neck=1.37, cols=40)
    c = t.c
    t.edge('coatLining', 0.022, 0.0)
    t.front_edge('shirtTrim', 0.012)
    inner = Torso(lambda a, y: 0.0085 + 0.002 * math.cos(14 * a))
    sheet(c, inner, [theta_of(1.05, x) for x in spread(-0.105, 0.105, 7)], [0.862, 0.95, 1.04, 1.14, 1.24, 1.32, 1.372], 'combatPlate', 0.0, 0.0)
    seam(c, inner, [(theta_of(0.94, x), 0.94) for x in spread(-0.1, 0.1, 7)], 0.014, 0.004, 'leatherDark', True)
    pad(c, inner, 0, 0.94, 0.019, 0.017, 0.008, 'metalLight', sq=5)
    band(c, inner, spread(-0.9, 0.9, 13), lambda a: descend(a, 0.03), 1.39, 0.006, 'combatPlate', closed=False, inner=-0.004)
    marks = crumple([(elbow - 0.055, 3.4, 0.012, 0.006), (elbow - 0.01, 0.2, 0.012, 0.008), (elbow + 0.04, 0.0, 0.012, 0.007), (0.13, 0.5, 0.013, 0.005)])

    def arm(part, tube_):
        ring_seam(part, tube_, [k * tau / 16 for k in range(16)], 0.016, 0.0032, 0.003, 'shirtTrim')
        for s in (full - 0.052, full - 0.034): button(part, tube_, math.pi * 0.72, s, 0.0055, 'brass', 0.0085)

    t.sleeves(full + 0.002, lambda a, s: 0.0165 + marks(a, s) + 0.008 * smooth(full - 0.2, full, s), step=0.03, dense=((elbow - 0.09, elbow + 0.07, 0.015),), cuff=fold_cuff(full - 0.066, full + 0.006, 0.0055, 'shirtTrim'), detail=arm)
    collar(c, t.t, 'shirtTrim', gap=0.34, fall=0.062, tip=0.1, lift=0.012, crest=0.004, under='coatLining', wide=0.004)
    for side in (-1, 1):
        rows, skins, uv = [], [], []
        for y in (0.655, 0.72, 0.79, 0.86, 0.93, 1.0, 1.07, 1.14, 1.21, 1.27, 1.32):
            wide = lerp(0.034, 0.05, smooth(0.64, 0.95, y)) + 0.012 * bell(y, 1.2, 0.06)
            row = []
            for f in (0.0, 0.1, 0.5, 0.92, 1.0):
                yy = min(1.33, max(0.75, y))
                theta = side * theta_of(yy, opening(y) - 0.004 + wide * f)
                row.append((theta, y, -0.004 if f in (0.0, 1.0) else 0.0075))
            uv.append(row)
        c.grid([[t.t.point(*q) for q in row] for row in uv], [[t.t.skin(q[0], q[1]) for q in row] for row in uv], 'coatLining', False, V(0, 0, 1))
        spot = lambda y, f=0.5: side * theta_of(min(1.33, max(0.75, y)), opening(y) + 0.024 * f * 2)
        lifted = Torso(lambda a, y: t.t.grow(a, y) + 0.0065, False)
        if not tight: pocket(c, lifted, spot(1.105), 1.105, 0.0175, 0.02, 0.005, 'coatLining', 'shirtDark')
        pocket(c, lifted, spot(0.85), 0.85, 0.017, 0.021, 0.005, 'coatLining', 'shirtDark')
        skin = lifted.skin(spot(0.9), 0.9)
        if side > 0:
            chain(c, [lifted.point(spot(0.872 - 0.016 * math.sin(f * math.pi)) + side * 0.0, 0.868 + 0.055 * f - 0.02 * math.sin(f * math.pi), 0.0095) for f in spread(0, 1, 7)], 'gold', skin, 0.0034)
            button(c, lifted, spot(0.93), 0.932, 0.0105, 'gold', 0.0065)
            button(c, lifted, spot(0.93), 0.932, 0.0072, 'paper', 0.0078)
        else:
            for k, tone in enumerate(('metalLight', 'red', 'metalLight')):
                base = lifted.point(spot(0.87, 0.28 + k * 0.24), 0.868, 0.006)
                tube(c, [base, base + V(0, 0.026 - k * 0.004, 0)], [0.0032, 0.0032], tone, skin, 6)
        for y in (0.99,): pocket(c, t.t, side * 1.1, y - 0.04, 0.052, 0.052, 0.012, 'shirt', 'shirtTrim', 'brass')
        if not tight: pocket(c, t.t, side * 0.86, 1.19, 0.034, 0.034, 0.007, 'shirt', 'shirtTrim', 'brass')
    seam(c, t.t, [(math.pi, y) for y in spread(0.64, 1.2, 12)], 0.003, 0.003, 'shirtTrim')
    sheet(c, t.t, [math.pi + a for a in spread(-0.62, 0.62, 9)], [1.0, 1.018, 1.036], 'shirtTrim', 0.006, 0.008)
    for side in (-1, 1): button(c, t.t, math.pi + side * 0.5, 1.018, 0.007, 'brass', 0.0105)
    return c


def xadrez(tight):
    folds = drape([((0.28, 1.19), (0.12, 1.1), 0.013, 0.0075), ((0.29, 1.03), (0.13, 0.96), 0.013, 0.0065), ((0.5, 1.2), (0.36, 1.05), 0.014, 0.007)])

    def grow(theta, y): return 0.0115 + 0.0085 * smooth(1.06, 0.88, y) + folds(theta, y) + 0.004 * math.cos(6 * theta + 0.4) * smooth(1.0, 0.86, y)

    neck = lambda theta: 1.366 - 0.075 * max(0.0, 1 - abs(arc_of(1.33, theta)) / 0.05)
    tail = lambda theta: 0.024 * (1 - math.cos(2 * theta)) / 2 - 0.004
    t = Top(tight, grow, hem_y=0.862, step=0.034, mapped=True, top=neck, tail=tail)
    c = t.c
    t.edge('shirtDark')
    marks = crumple([(elbow - 0.055, 3.4, 0.012, 0.007), (elbow - 0.01, 0.2, 0.012, 0.007), (elbow + 0.04, 0.0, 0.012, 0.007), (0.12, 0.5, 0.013, 0.005), (full - 0.07, 1.2, 0.012, 0.006)])
    t.sleeves(full - 0.022, lambda a, s: 0.013 + marks(a, s) + 0.005 * smooth(full - 0.16, full - 0.06, s), step=0.028, dense=((elbow - 0.09, elbow + 0.07, 0.015), (full - 0.09, full, 0.016)), cuff=fold_cuff(full - 0.034, full + 0.006, 0.0045, 'shirtTrim', 'plainShirt'), mapped=True, detail=lambda part, tube_: ring_seam(part, tube_, [k * tau / 16 for k in range(16)], 0.014, 0.003, 0.0026, 'shirtDark'))
    tee = Torso(lambda a, y: 0.004)
    sheet(c, tee, [theta_of(1.3, x) for x in spread(-0.1, 0.1, 7)], [1.26, 1.3, 1.335, 1.355, 1.37], 'plainShirt', 0.0, 0.0)
    band(c, tee, spread(-1.0, 1.0, 11), lambda a: descend(a, 0.026), lambda a: descend(a, 0.004), 0.006, 'plainShirt', closed=False)
    sheet(c, t.t, [theta_of(1.0, x) for x in (-0.013, 0.0, 0.013)], spread(0.862, 1.29, 9), 'shirtTrim', 0.0035, 0.006)
    if not tight:
        for y in (0.9, 0.975, 1.05, 1.125, 1.2, 1.268): button(c, t.t, 0.0, y, 0.006, 'plainShirt', 0.0068)
        for side in (-1, 1): pocket(c, t.t, side * 0.62, 1.19, 0.038, 0.038, 0.004, 'shirtTrim', 'shirtDark', 'plainShirt')
    collar(c, t.t, 'shirtTrim', gap=0.3, fall=0.044, tip=0.074, lift=0.009)
    seam(c, t.t, [(math.pi + a, 1.29) for a in spread(-1.0, 1.0, 15)], 0.0026, 0.0024, 'shirtDark')
    return c


def florida(tight):
    folds = drape([((0.28, 1.18), (0.13, 1.08), 0.014, 0.008), ((0.3, 1.03), (0.18, 0.93), 0.014, 0.007), ((0.5, 1.2), (0.38, 1.04), 0.015, 0.008)])

    def grow(theta, y): return 0.0135 + 0.017 * smooth(1.12, 0.87, y) + folds(theta, y) + 0.005 * math.cos(5 * theta + 0.8) * smooth(1.02, 0.87, y)

    neck = lambda theta: 1.366 - 0.155 * max(0.0, 1 - abs(arc_of(1.3, theta)) / 0.062)
    t = Top(tight, grow, hem_y=0.858, step=0.034, mapped=True, top=neck)
    c = t.c
    t.edge('shirtDark')
    t.stitch(0.876, 'shirtTrim')
    marks = crumple([(0.09, 2.6, 0.012, 0.005), (0.13, 0.6, 0.012, 0.005)])
    end = arm_steps[6] + 0.045
    t.sleeves(end, lambda a, s: 0.0135 + 0.0135 * smooth(0.05, 0.2, s) + marks(a, s), step=0.024, mapped=True, detail=lambda part, tube_: (ring_seam(part, tube_, [k * tau / 16 for k in range(16)], 0.012, 0.0028, 0.0024, 'shirtDark'), ring_seam(part, tube_, [k * tau / 16 for k in range(16)], end - 0.02, 0.0024, 0.002, 'shirtTrim')))
    sheet(c, t.t, [theta_of(1.0, x) for x in (-0.012, 0.0, 0.012)], spread(0.858, 1.205, 8), 'shirtTrim', 0.0035, 0.006)
    if not tight:
        for y in (0.9, 0.975, 1.05, 1.125, 1.19): button(c, t.t, 0.0, y, 0.0065, 'plainShirt', 0.007)
        pocket(c, t.t, 0.62, 1.17, 0.036, 0.038, 0.004, 'shirtTrim')
    for side in (-1, 1):
        rows = []
        for y, a, b in ((1.205, 0.004, 0.016), (1.235, 0.012, 0.062), (1.27, 0.026, 0.092), (1.3, 0.038, 0.1), (1.325, 0.048, 0.094)):
            rows.append([(side * theta_of(y, lerp(a, b, f)), y, 0.0095 if 0 < f < 1 else 0.004) for f in (0.0, 0.06, 0.5, 0.94, 1.0)])
        c.grid([[t.t.point(*q) for q in row] for row in rows], [[t.t.skin(q[0], q[1]) for q in row] for row in rows], 'shirtTrim', False, V(0, 0, 1))
    collar(c, t.t, 'shirtTrim', gap=0.42, fall=0.048, tip=0.05, lift=0.0125)
    return c


def regata(tight):
    folds = drape([((0.28, 1.13), (0.12, 1.06), 0.013, 0.006), ((0.29, 1.02), (0.14, 0.95), 0.013, 0.006), ((0.5, 1.12), (0.4, 1.0), 0.014, 0.006)])

    def grow(theta, y): return 0.0075 + 0.0095 * smooth(1.08, 0.88, y) + folds(theta, y) + 0.003 * math.cos(6 * theta) * smooth(1.0, 0.88, y)

    def top(theta):
        x = abs(around(1.23, theta)[0])
        a = abs(wrap(theta))
        if a < math.pi / 2: return lerp(lerp(1.2, 1.262, smooth(0.02, 0.1, x)), 1.165, smooth(0.135, 0.212, x))
        return lerp(lerp(1.245, 1.275, smooth(0.02, 0.1, x)), 1.165, smooth(0.135, 0.212, x))

    t = Top(tight, grow, hem_y=0.868, step=0.034, top=top, cols=64)
    c = t.c
    t.edge()
    t.stitch(0.886)
    for side in (-1, 1): strap(c, t.t, 0.078, lambda s: lerp(0.168, 0.152, math.sin(s * math.pi)), 1.2, 1.215, 0.0015, 'shirt', side, steps=14, across=2, rim='shirtTrim')
    path = []
    for k in range(64):
        theta = t.thetas[k]
        x = abs(around(1.23, theta)[0])
        path.append((theta, top(theta), x))
    for sign in (0, 1):
        scoop = sorted([(wrap(a - math.pi * sign), y) for a, y, x in path if x < 0.092 and (abs(wrap(a)) < math.pi / 2) == (sign == 0)])
        seam(c, t.t, [(a + math.pi * sign, y - 0.003) for a, y in scoop], 0.005, 0.0042, 'shirtTrim')
    for side in (-1, 1):
        under = sorted([(abs(wrap(a)), y) for a, y, x in path if x > 0.15 and wrap(a) * side > 0])
        seam(c, t.t, [(a * side, y - 0.003) for a, y in under], 0.005, 0.0042, 'shirtTrim')
    return c


def terno(tight):
    folds = drape([((0.29, 1.17), (0.18, 1.09), 0.012, 0.0045), ((0.12, 1.08), (0.24, 1.05), 0.011, 0.0045), ((0.12, 1.06), (0.24, 0.99), 0.011, 0.0045)])

    def grow(theta, y): return 0.0125 - 0.003 * bell(y, 1.05, 0.06) + 0.011 * smooth(1.0, 0.82, y) + folds(theta, y)

    def opening(y):
        if y >= 1.07: return 0.004 + 0.086 * smooth(1.05, 1.37, y) ** 0.8
        return 0.004 + 0.05 * smooth(1.02, 0.8, y) ** 1.6

    t = Top(tight, grow, hem_y=0.805, step=0.036, open_gap=opening, neck=1.37, cols=40)
    c = t.c
    t.edge('shirtDark', 0.012, 0.004)
    t.front_edge('shirtTrim', 0.008)
    shirt = Torso(lambda a, y: 0.006)
    sheet(c, shirt, [theta_of(1.1, x) for x in spread(-0.115, 0.115, 9)], [0.9, 0.98, 1.05, 1.12, 1.19, 1.26, 1.31, 1.34, 1.372], 'plainShirt', 0.0, 0.0)
    marks = crumple([(elbow - 0.03, 3.4, 0.012, 0.005), (elbow + 0.02, 0.2, 0.012, 0.006), (0.1, 0.5, 0.012, 0.004)])

    def arm(part, tube_):
        ring_seam(part, tube_, [k * tau / 16 for k in range(16)], 0.01, 0.003, 0.0028, 'shirtTrim')
        for s in (full - 0.05, full - 0.036, full - 0.022): button(part, tube_, math.pi * 0.78, s, 0.0048, 'shirtDark', 0.0035)
        band(part, Tube(tube_.limb, lambda a, s: 0.0045), [k * tau / 16 for k in range(16)], full + 0.012, full - 0.02, 0.0035, 'plainShirt', inner=-0.004)

    t.sleeves(full - 0.008, lambda a, s: 0.0125 + marks(a, s), step=0.032, dense=((elbow - 0.06, elbow + 0.05, 0.016),), detail=arm)
    for side in (-1, 1):
        rows = []
        for y, wide in ((1.075, 0.003), (1.12, 0.03), (1.17, 0.052), (1.22, 0.068), (1.252, 0.074), (1.258, 0.046), (1.285, 0.05), (1.305, 0.062), (1.33, 0.05)):
            g = opening(y)
            rows.append([(side * theta_of(y, g + wide * f - 0.002), y, 0.0085 if 0 < f < 1 else 0.003) for f in (0.0, 0.08, 0.5, 0.93, 1.0)])
        c.grid([[t.t.point(*q) for q in row] for row in rows], [[t.t.skin(q[0], q[1]) for q in row] for row in rows], 'shirtTrim', False, V(0, 0, 1))
        pad(c, t.t, side * 0.86, 0.915, 0.044, 0.0125, 0.006, 'shirtTrim', sq=6)
    collar(c, t.t, 'shirtTrim', gap=0.62, fall=0.05, tip=0.05, lift=0.0135)
    collar(c, shirt, 'plainShirt', gap=0.2, fall=0.03, tip=0.056, lift=0.0075)
    knot = shirt.point(0, 1.326, 0.013)
    skin = shirt.skin(0, 1.3)
    rows, skins = [], []
    for y, half, lift in ((1.345, 0.0165, 0.012), (1.336, 0.0185, 0.0205), (1.312, 0.0115, 0.0165), (1.308, 0.0095, 0.009), (1.29, 0.0125, 0.0105), (1.2, 0.0185, 0.011), (1.09, 0.0245, 0.0115), (1.055, 0.026, 0.0115), (1.025, 0.004, 0.0105)):
        row = []
        for f, up in ((-1, -0.006), (-0.96, 0.0), (0, 0.0055), (0.96, 0.0), (1, -0.006)): row.append(shirt.point(theta_of(min(1.33, y), half * f), y, lift + up))
        rows.append(row)
        skins.append([shirt.skin(0, y)] * 5)
    c.grid(rows, skins, 'silkTie', False, V(0, 0, 1))
    if not tight:
        button(c, t.t, theta_of(1.06, 0.018), 1.062, 0.0078, 'shirtDark', 0.007)
        pad(c, t.t, 0.74, 1.2, 0.024, 0.0045, 0.0045, 'shirtTrim', sq=6, tilt=6)
        for x, tall in ((-0.01, 0.014), (0.002, 0.019), (0.013, 0.013)):
            u, v = t.t.locate(0.74, 1.206, x, tall * 0.4)
            pad(c, t.t, u, v, 0.0068, tall * 0.62, 0.0036, 'plainShirt', sq=1.6, sides=6, tilt=x * -900)
    seam(c, t.t, [(math.pi, y) for y in spread(0.81, 1.33, 12)], 0.0026, 0.0022, 'shirtTrim')
    return c


def macacao(tight):
    folds = drape([((0.28, 1.19), (0.13, 1.11), 0.013, 0.007), ((0.29, 1.03), (0.13, 0.965), 0.013, 0.007), ((0.5, 1.2), (0.36, 1.05), 0.014, 0.007)])

    def grow(theta, y): return 0.013 + 0.012 * bell(y, 0.965, 0.045) - 0.004 * smooth(0.93, 0.9, y) + folds(theta, y)

    t = Top(tight, grow, hem_y=0.915, step=0.036, neck=1.37)
    c = t.c
    t.edge('shirtTrim', 0.02, 0.0)
    marks = crumple([(0.09, 2.6, 0.012, 0.005), (0.14, 0.5, 0.012, 0.006)])
    end = elbow - 0.03

    def arm(part, tube_):
        ring_seam(part, tube_, [k * tau / 16 for k in range(16)], 0.013, 0.003, 0.0028, 'shirtTrim')

    t.sleeves(end, lambda a, s: 0.0135 + 0.006 * smooth(0.05, 0.2, s) + marks(a, s), step=0.026, detail=arm, cuff=lambda part, tube_, angles: (band(part, tube_, angles, end + 0.004, end - 0.04, 0.0075, 'shirtTrim', inner=-0.012, soft=0.004), ring_seam(part, tube_, angles, end - 0.02, 0.0024, 0.0092, 'shirtDark')))
    zipper(t, 0.93, 1.335, slot='brass', pull=1.285)
    collar(c, t.t, 'shirtTrim', gap=0.16, fall=0.046, tip=0.078, lift=0.0105)
    if not tight:
        pocket(c, t.t, 0.62, 1.185, 0.04, 0.042, 0.0055, 'shirt', 'shirtTrim', 'brass')
        for x, tone in ((-0.012, 'red'), (0.0, 'metalLight')):
            u, v = t.t.locate(0.62, 1.236, x, 0)
            p = t.t.point(u, v, 0.007)
            tube(c, [p - V(0, 0.012, 0), p + V(0, 0.012, 0)], [0.0034, 0.0034], tone, t.t.skin(u, v), 6)
        pad(c, t.t, -0.62, 1.2, 0.038, 0.019, 0.0045, 'plainShirt', sq=6, rim='red')
        seam(c, t.t, [t.t.locate(-0.62, 1.2, x, 0.002 + 0.004 * math.sin(x * 420)) for x in spread(-0.022, 0.022, 9)], 0.0018, 0.0062, 'red')
    pad(c, t.t, 0.35, 1.03, 0.02, 0.014, 0.0014, 'shirtDark', sq=2, sides=9, tilt=20)
    seam(c, t.t, [(math.pi + a, 1.27) for a in spread(-1.0, 1.0, 13)], 0.0028, 0.0024, 'shirtTrim')
    for side in (-1, 1): seam(c, t.t, [(math.pi + side * lerp(0.62, 0.5, f), lerp(1.27, 0.93, f)) for f in spread(0, 1, 8)], 0.0028, 0.0024, 'shirtTrim')
    return c


def inverno(tight):
    tall = 0.0885
    low = 0.812

    def grow(theta, y):
        f = ((y - low) / tall) % 1.0
        puff = math.sin(math.pi * f) ** 0.6
        wave = 0.0022 * math.sin(theta * 13 + math.floor((y - low) / tall) * 2.1)
        return 0.0195 + (0.0195 + wave) * puff - 0.012 * smooth(1.3, 1.36, y) + 0.004 * smooth(0.95, 0.82, y)

    rows = []
    y = low
    while y < 1.345:
        rows += [y, y + tall * 0.16, y + tall * 0.5, y + tall * 0.84]
        y += tall
    t = Top(tight, grow, hem_y=low, step=0.05, neck=1.366, cols=36)
    c = Cloth()
    t.c = c
    t.levels = [r for r in rows if r < 1.35] + [1.352, 1.366]
    t.ids = shell(c, t.t, t.thetas, t.levels, 'shirt', True)
    t.uv = [[(theta, level) for theta in t.thetas] for level in t.levels]
    t.edge('shirtTrim', 0.024, 0.0)
    pitch = 0.0835

    def arm_grow(a, s):
        f = ((s - 0.012) / pitch) % 1.0
        return 0.0155 + 0.0165 * math.sin(math.pi * f) ** 0.6 - 0.009 * smooth(full - 0.03, full - 0.005, s)

    levels = []
    s = 0.012
    while s < full - 0.05:
        levels += [s, s + pitch * 0.15, s + pitch * 0.5, s + pitch * 0.85]
        s += pitch
    levels = [q for q in levels if q < full - 0.02] + [full - 0.014]
    t.sleeves(full - 0.014, arm_grow, levels=levels, cuff=rib_cuff(full - 0.022, full + 0.012, 0.0065, 'shirtDark'))
    for side in (-1, 1): seam(c, t.t, [(theta_of(max(0.75, y), side * 0.022), y) for y in spread(low, 1.34, 17)], 0.008, 0.0055, 'shirtTrim', True)
    seam(c, t.t, [(0.0, y) for y in spread(low, 1.34, 17)], 0.0045, 0.0075, 'metalLight', True)
    p, n, up, right = frame_at(t.t, 0, 1.28)
    box(c, p + n * 0.013 - up * 0.01, (0.0065, 0.015, 0.003), 'metalLight', t.t.skin(0, 1.28), np.array([right, up, n]), sq=3)
    if not tight:
        for side in (-1, 1):
            pad(c, t.t, side * 0.74, 0.96, 0.05, 0.054, 0.0075, 'shirtTrim', sq=5)
            pad(c, t.t, side * 0.74, 1.004, 0.054, 0.016, 0.0125, 'shirtDark', sq=6)
            button(c, t.t, side * 0.74, 1.0, 0.007, 'metalLight', 0.0155)
    hood(t, 'shirt', 'fleece', 1.12, 'fleece')
    ruff(t)
    return c


def ruff(t):
    c = t.c
    columns, sides = 34, 7
    rows, skins, centers = [], [], []
    for i in range(columns):
        theta = lerp(0.3, tau - 0.3, i / (columns - 1))
        a = abs(wrap(theta))
        behind = smooth(1.2, 2.7, a)
        y = descend(theta, lerp(0.05, 0.064, behind))
        n = unit(V(math.sin(theta), 0, math.cos(theta)))
        p = t.t.point(theta, y, 0.011 + 0.026 * behind)
        p[1] = min(1.383, p[1] + 0.008 + 0.018 * behind)
        size = lerp(0.0165, 0.023, behind) * (1.14 if i % 2 else 0.84) * (0.7 if i in (0, columns - 1) else 1)
        rows.append([p + (n * math.cos(k * tau / sides) + V(0, 1, 0) * math.sin(k * tau / sides)) * size * (1.12 if (k + i) % 2 else 0.92) for k in range(sides)])
        skins.append([mix({TORSO: 1.0}, {HEAD: 1.0}, 0.06)] * sides)
        centers.append(p)
    ids = [[c.add(p, w) for p, w in zip(row, line_)] for row, line_ in zip(rows, skins)]
    for i in range(columns - 1):
        for k in range(sides):
            q = [ids[i][k], ids[i][(k + 1) % sides], ids[i + 1][(k + 1) % sides], ids[i + 1][k]]
            c.quad(*q, 'fleece', sum(c.p[v] for v in q) / 4 - (centers[i] + centers[i + 1]) / 2)
    for row, center, other in ((ids[0], centers[0], centers[1]), (ids[-1], centers[-1], centers[-2])):
        d = unit(center - other)
        c.cap(row, center + d * 0.01, 'fleece', d)


def poncho(tight):
    c = Cloth()
    cols = 56
    neck_d = 0.024
    rows_n = 13

    def rim(theta):
        a = abs(wrap(theta))
        side = math.sin(a) ** 2
        return lerp(0.832 if a < math.pi / 2 else 0.822, 0.985, side ** 0.8)

    def place(theta, f):
        a = wrap(theta)
        sx, cz = math.sin(a), math.cos(a)
        start_y = descend(theta, neck_d)
        p0 = around(start_y, theta) + outward(start_y, theta) * 0.012
        end_y = rim(theta)
        reach_x, reach_z = 0.445, 0.232
        x1, z1 = reach_x * sup(sx, 2.5), reach_z * sup(cz, 2.3)
        crown = V(lerp(p0[0], x1, 0.62), 1.352 - 0.012 * abs(sx) ** 2 - 0.05 * abs(cz) ** 2, lerp(p0[2], z1, 0.72))
        end = V(x1 * (1.0 if abs(sx) > 0.5 else 1.0), end_y, z1 * 1.04)
        if f < 0.34:
            g = f / 0.34
            p = lerp(p0, crown, g) + V(0, 0.008 * math.sin(g * math.pi), 0)
        else:
            g = (f - 0.34) / 0.66
            bend = math.sin(g * math.pi / 2)
            p = V(lerp(crown[0], end[0], bend ** 0.8), lerp(crown[1], end[1], g ** 1.18), lerp(crown[2], end[2], bend ** 0.8))
        wave = 0.012 * math.cos(a * 11 + 0.5) * smooth(0.45, 1.0, f) + 0.007 * math.cos(a * 5) * smooth(0.4, 1.0, f)
        return p + V(sx, 0, cz) * wave

    def skin(theta, f, p):
        side = 1 if p[0] >= 0 else -1
        base = torso_skin(V(p[0] * 0.55, min(1.35, max(0.9, p[1])), p[2]))
        base = {k: v for k, v in base.items() if k in (HIPS, TORSO, HEAD)}
        total = sum(base.values())
        base = {k: v / total for k, v in base.items()}
        over = smooth(0.17, 0.34, abs(p[0]))
        lateral = mix({bone('shoulder', side): 1.0}, {bone('arm', side): 1.0}, smooth(0.24, 0.36, abs(p[0])) * smooth(1.36, 1.2, p[1]))
        return mix(base, lateral, over * 0.9)

    thetas = [(k + 0.5) * tau / cols - math.pi for k in range(cols)]
    fs = [0.0, 0.1, 0.22, 0.34, 0.42, 0.5, 0.56, 0.62, 0.69, 0.76, 0.8, 0.86, 0.93, 1.0]
    points = [[place(a, f) for a in thetas] for f in fs]
    if tight:
        for r, f in enumerate(fs):
            for k, a in enumerate(thetas):
                p = points[r][k]
                x = abs(p[0])
                y = min(1.345, max(0.78, p[1]))
                w, d, sq, off = section(y)[1:]
                if x > w * 0.97: continue
                near = off + math.copysign(d * max(0.0, 1 - (x / w) ** sq) ** (1 / sq) + 0.0125, p[2])
                hold = (1 - smooth(0.19, 0.222, x)) * smooth(0.95, 0.99, p[1]) * smooth(0.18, 0.4, f)
                points[r][k] = lerp(p, V(p[0], p[1], near), hold)
    skins = [[skin(a, f, p) for a, p in zip(thetas, row)] for f, row in zip(fs, points)]
    bands = {3: 'stripeRust', 5: 'stripeStraw', 6: 'stripeTeal', 7: 'stripeStraw', 9: 'stripeRust', 11: 'stripeStraw'}
    ids = c.grid(points, skins, lambda r, k: bands.get(r, 'shirt'), True, lambda p: V(p[0], 0.12, p[2]))
    inner = [[c.add(c.p[i] - unit(V(c.p[i][0], 0, c.p[i][2])) * 0.006 - V(0, 0.004, 0), c.w[i]) for i in ids[r]] for r in (-1, -3, -5, -7)]
    c.weave([ids[-1]] + inner, 'shirtDark', True, lambda p: V(-p[0], 0, -p[2]))
    for k in range(cols):
        a, b = ids[-1][k], ids[-1][(k + 1) % cols]
        d = c.p[b] - c.p[a]
        out = unit(V(c.p[a][0], 0, c.p[a][2]))
        left, right = c.p[a] + d * 0.2, c.p[a] + d * 0.8
        tip = (left + right) / 2 + V(0, -0.03 - 0.005 * (k % 2), 0) + out * 0.003
        base = [c.add(q, c.w[a]) for q in (left + out * 0.002 + V(0, 0.004, 0), right + out * 0.002 + V(0, 0.004, 0), right - out * 0.004, left - out * 0.004)]
        apex = c.add(tip, c.w[a])
        c.tri(base[0], base[1], apex, 'stripeStraw', out)
        c.tri(base[2], base[3], apex, 'stripeStraw', -out)
    ring = Torso(lambda a, y: 0.012)
    band(c, ring, even(1.3, 36), lambda a: descend(a, neck_d + 0.014), lambda a: descend(a, neck_d - 0.014), 0.0065, 'shirtTrim', inner=-0.012)
    return c


pieces = {'camiseta': camiseta, 'jaqueta': jaqueta, 'moletom': moletom, 'blusa_combate': combate, 'casaco_ladrao': casaco, 'camisa_xadrez': xadrez, 'camisa_florida': florida, 'regata': regata, 'terno': terno, 'macacao': macacao, 'casaco_inverno': inverno, 'poncho': poncho}
