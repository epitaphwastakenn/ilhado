import math
import numpy as np
from CORPO_corte import *


def panel(c, surface, half_low, half_high, low, high, slot, rim, extra, depth, behind=False, cols=11, rows=7, corner=0.02, bow=0.0):
    ys = spread(low, high, rows)
    thetas = spread(-1, 1, cols)
    uv = []
    for r, y in enumerate(ys):
        f = r / (rows - 1)
        half = lerp(half_low, half_high, smooth(0.45, 0.85, f))
        cut = corner if r in (0, rows - 1) else 0.0
        row = []
        for q in thetas:
            yy = min(1.33, y)
            theta = theta_of(yy, q * (half - cut))
            row.append(((math.pi - theta if behind else theta), y))
        uv.append(row)
    if behind: uv = [row[::-1] for row in uv]
    puff = lambda q, r: extra + bow * (1 - q * q) * math.sin(math.pi * min(1, max(0, r / (rows - 1))))
    ids = []
    for r, row in enumerate(uv):
        line_ = []
        for k, (a, y) in enumerate(row):
            edge = r in (0, rows - 1) or k in (0, cols - 1)
            line_.append(c.add(surface.point(a, y, puff(thetas[k], r) - (0.0045 if edge else 0.0)), surface.skin(a, y)))
        ids.append(line_)
    c.weave(ids, slot, False, lambda p: V(p[0], 0.1, p[2]))
    loop = [(0, k) for k in range(cols)] + [(r, cols - 1) for r in range(1, rows)] + [(rows - 1, k) for k in range(cols - 2, -1, -1)] + [(r, 0) for r in range(rows - 2, 0, -1)]
    outer = [ids[r][k] for r, k in loop]
    inner = [c.add(surface.point(*uv[r][k], extra - depth), c.w[ids[r][k]]) for r, k in loop]
    core = sum(c.p[i] for i in outer) / len(outer)
    c.weave([outer, inner], rim, True, lambda p: p - core)


def webbing(c, surface, half, levels, extra, slot, behind=False, width=0.0055):
    for y in levels:
        path = []
        for q in spread(-1, 1, 11):
            theta = theta_of(min(1.33, y), q * half)
            path.append((math.pi - theta if behind else theta, y))
        seam(c, Lifted(surface, extra), path, width, 0.0028, slot, True)


class Lifted:
    def __init__(self, surface, extra): self.surface, self.extra = surface, extra
    def point(self, u, v, extra=0.0): return self.surface.point(u, v, extra + self.extra)
    def skin(self, u, v): return self.surface.skin(u, v)
    def normal(self, u, v): return self.surface.normal(u, v)
    def locate(self, u, v, du, dv): return self.surface.locate(u, v, du, dv)


def magazine(c, surface, x, y, wide, tall, deep, slot, flap, stud='black'):
    theta = theta_of(y, x)
    pad(c, surface, theta, y, wide, tall, deep, slot, sq=5, bevel=0.78)
    u, v = surface.locate(theta, y, 0, tall * 0.62)
    pad(c, surface, u, v, wide * 1.06, tall * 0.42, deep + 0.0045, flap, sq=5)
    u, v = surface.locate(theta, y, 0, tall * 0.18)
    pad(c, surface, u, v, wide * 0.3, tall * 0.16, deep + 0.0075, stud, sq=5, sides=8)


def radio(c, surface, theta, y, lift=0.0):
    p, n, up, across = frame_at(surface, theta, y)
    skin = surface.skin(theta, y)
    turn = np.array([across, up, n])
    base = p + n * (0.013 + lift)
    box(c, base, (0.0185, 0.031, 0.0125), 'black', skin, turn)
    box(c, base + n * 0.0125 + up * 0.009, (0.011, 0.0085, 0.0025), 'metalDark', skin, turn, sides=8)
    for x in (-0.006, 0.006): box(c, base + n * 0.0125 - up * 0.011 + across * x, (0.0038, 0.0038, 0.0025), 'red' if x > 0 else 'metalLight', skin, turn, sides=8, sq=2)
    top = base + up * 0.028 + across * 0.0105
    tube(c, [top, top + V(0, 0.03, 0), top + V(0, 0.082, -0.006)], [0.0052, 0.0046, 0.0034], 'black', skin, 6)


def cummerbund(c, surface, low, high, extra, slot, start=0.14, bands=3, cols=9, behind=0.14):
    total = arc_table(1.05)[1][-1]
    for side in (-1, 1):
        tall = (high - low) / bands
        for i in range(bands):
            a, b = low + tall * i + 0.0025, low + tall * (i + 1) - 0.0025
            thetas = [side * theta_of(1.05, u) for u in spread(start, total - behind, cols)]
            sheet(c, surface, thetas, [a, (a + b) / 2, b], slot, extra, 0.009)


def shoulders(c, surface, inner, outer, y_front, y_back, thick, slot, pads=None, lift=0.0, steps=14):
    for side in (-1, 1):
        strap(c, surface, inner, outer, y_front, y_back, thick, slot, side, steps, 2, lift)
        if pads: strap(c, surface, inner - 0.006, outer + 0.006, lerp(y_front, 1.36, 0.45), lerp(y_back, 1.36, 0.45), thick + 0.006, pads, side, max(8, steps - 4), 2, lift + 0.001)


def tatico():
    c = Cloth()
    t = Torso(lambda a, y: 0.013)
    panel(c, t, 0.152, 0.108, 0.968, 1.292, 'vest', 'vestTrim', 0.017, 0.016, corner=0.012, bow=0.004)
    panel(c, t, 0.156, 0.118, 0.968, 1.31, 'vest', 'vestTrim', 0.016, 0.016, True, corner=0.012, bow=0.003)
    cummerbund(c, t, 0.985, 1.12, 0.009, 'vestTrim')
    shoulders(c, t, 0.078, 0.13, 1.265, 1.275, 0.013, 'vestTrim', 'vest', 0.004)
    front_ = Lifted(t, 0.018)
    webbing(c, t, 0.092, (1.185, 1.215), 0.019, 'vestTrim')
    webbing(c, t, 0.12, (1.02, 1.06, 1.1, 1.14, 1.18), 0.0175, 'vestTrim', True)
    for x in (-0.088, 0.0, 0.088): magazine(c, front_, x, 1.055, 0.037, 0.058, 0.026, 'vest', 'vestTrim')
    pad(c, front_, theta_of(1.25, -0.045), 1.25, 0.034, 0.019, 0.0045, 'vestTrim', sq=6)
    pad(c, front_, theta_of(1.25, -0.045), 1.25, 0.022, 0.011, 0.0062, 'gearCoyote', sq=6)
    radio(c, front_, theta_of(1.225, 0.078), 1.222)
    box_at = math.pi - 0.95
    pocket(c, Lifted(t, 0.007), math.pi / 2 + 0.25, 1.05, 0.034, 0.05, 0.022, 'vest', 'vestTrim', 'black')
    pad(c, Lifted(t, 0.017), math.pi, 1.262, 0.03, 0.007, 0.011, 'vestTrim', sq=5)
    return c


def policia():
    c = Cloth()
    t = Torso(lambda a, y: 0.0135 + 0.002 * math.cos(4 * a) * 0)
    panel(c, t, 0.17, 0.125, 0.958, 1.302, 'vest', 'vestTrim', 0.013, 0.014, corner=0.016, bow=0.003, cols=13)
    panel(c, t, 0.17, 0.13, 0.958, 1.318, 'vest', 'vestTrim', 0.013, 0.014, True, corner=0.016, bow=0.003, cols=13)
    cummerbund(c, t, 0.972, 1.13, 0.0075, 'vestTrim', 0.155, 2, behind=0.155)
    shoulders(c, t, 0.074, 0.142, 1.262, 1.28, 0.012, 'vest', None, 0.003)
    for behind in (False, True): webbing(c, t, 0.152, (0.99, 1.012), 0.0135, 'reflective', behind, 0.0085)
    front_ = Lifted(t, 0.0145)
    pad(c, front_, theta_of(1.24, 0.058), 1.236, 0.05, 0.017, 0.004, 'plainShirt', sq=6)
    letters(c, front_, theta_of(1.24, 0.058), 1.236, 0.041, 0.0095, 0.0052, 'vestTrim')
    back_ = Lifted(t, 0.014)
    pad(c, back_, math.pi, 1.225, 0.094, 0.03, 0.004, 'plainShirt', sq=6, sides=16)
    letters(c, back_, math.pi, 1.225, 0.08, 0.0175, 0.0052, 'vestTrim')
    badge(c, front_, theta_of(1.23, -0.066), 1.228)
    for x in (-0.085, 0.085): pocket(c, front_, theta_of(1.08, x), 1.085, 0.044, 0.036, 0.013, 'vestTrim', 'vest', 'metalLight')
    side = theta_of(1.15, 0.088)
    tube(c, [front_.point(theta_of(1.16, 0.065), 1.155, 0.008), front_.point(theta_of(1.16, 0.115), 1.155, 0.008)], [0.0058, 0.0058], 'metalLight', front_.skin(0.5, 1.15), 7)
    webbing(c, t, 0.15, (1.19,), 0.0125, 'vestTrim', False, 0.004)
    return c


glyphs = {'P': [(0, 0, 0, 1), (0, 1, 1, 1), (1, 1, 1, 0.5), (1, 0.5, 0, 0.5)], 'O': [(0, 0, 0, 1), (0, 1, 1, 1), (1, 1, 1, 0), (1, 0, 0, 0)], 'L': [(0, 1, 0, 0), (0, 0, 1, 0)], 'I': [(0.5, 0, 0.5, 1)], 'C': [(1, 1, 0, 1), (0, 1, 0, 0), (0, 0, 1, 0)], 'A': [(0, 0, 0, 1), (0, 1, 1, 1), (1, 1, 1, 0), (0, 0.45, 1, 0.45)]}


def letters(c, surface, theta, y, half, tall, height, slot, word='POLICIA'):
    pitch = 2 * half / len(word)
    wide = pitch * 0.6
    for i, letter in enumerate(word):
        x0 = -half + pitch * (i + 0.2)
        for ax, ay, bx, by in glyphs[letter]:
            path = [surface.locate(theta, y, -x0 - lerp(ax, bx, f) * wide, (lerp(ay, by, f) - 0.5) * 2 * tall) for f in (0, 1)]
            points = [surface.point(u, v, height) for u, v in path]
            d = unit(points[1] - points[0])
            n = surface.normal(*path[0])
            s = np.cross(d, n) * tall * 0.17
            skin = surface.skin(*path[0])
            points = [points[0] - d * tall * 0.17, points[1] + d * tall * 0.17]
            ids = [c.add(q, skin) for q in (points[0] - s, points[0] + s, points[1] + s, points[1] - s)]
            c.quad(*ids, slot, n)


def badge(c, surface, theta, y, size=0.027):
    p, n, up, across = frame_at(surface, theta, y)
    skin = surface.skin(theta, y)
    ring = []
    for i in range(12):
        a = i * tau / 12 + math.pi / 2
        r = size * (1.0 if i % 2 == 0 else 0.66)
        ring.append((math.cos(a) * r, math.sin(a) * r))
    low = [c.add(p + across * x + up * z - n * 0.002, skin) for x, z in ring]
    high = [c.add(p + across * x * 0.9 + up * z * 0.9 + n * 0.0055, skin) for x, z in ring]
    c.weave([low, high], 'gold', True, lambda q: q - p)
    c.cap(high, p + n * 0.0095, 'gold', n)
    pad(c, surface, theta, y, size * 0.36, size * 0.36, 0.011, 'brass', sq=2, sides=8)


def pesado():
    c = Cloth()
    t = Torso(lambda a, y: 0.0155)
    panel(c, t, 0.178, 0.142, 0.95, 1.3, 'vest', 'vestTrim', 0.0195, 0.022, corner=0.018, bow=0.006, cols=13)
    panel(c, t, 0.18, 0.15, 0.95, 1.318, 'vest', 'vestTrim', 0.0195, 0.022, True, corner=0.018, bow=0.005, cols=13)
    plate = Lifted(t, 0.0245)
    panel(c, plate, 0.126, 0.088, 1.035, 1.27, 'combatPlate', 'combatDark', 0.0105, 0.012, corner=0.026, bow=0.003, cols=9, rows=6)
    panel(c, plate, 0.13, 0.1, 1.02, 1.282, 'combatPlate', 'combatDark', 0.0095, 0.012, True, corner=0.026, bow=0.003, cols=9, rows=6)
    for y in (1.105, 1.175): webbing(c, plate, 0.112, (y,), 0.0125, 'combatDark', False, 0.0062)
    for y in (1.09, 1.15, 1.21): webbing(c, plate, 0.114, (y,), 0.0115, 'combatDark', True, 0.0062)
    pad(c, Lifted(plate, 0.012), 0.0, 1.232, 0.034, 0.0135, 0.0045, 'gearCoyote', sq=6)
    total = arc_table(1.05)[1][-1]
    for side in (-1, 1):
        middle = theta_of(1.05, total / 2)
        sheet(c, t, [side * theta_of(1.05, u) for u in spread(0.165, total - 0.165, 9)], [0.965, 1.0, 1.08, 1.13, 1.142], 'vestTrim', 0.014, 0.016)
        pad(c, Lifted(t, 0.014), side * middle, 1.052, 0.066, 0.064, 0.012, 'combatPlate', sq=5, rim='combatDark')
        for y in (1.01, 1.095): seam(c, Lifted(t, 0.0145), [(side * theta_of(1.05, u), y) for u in spread(0.17, total - 0.17, 11)], 0.0085, 0.0145, 'combatDark', True)
        for y in (1.01, 1.095): pad(c, Lifted(t, 0.026), side * theta_of(1.05, 0.185), y, 0.0125, 0.0125, 0.007, 'metalDark', sq=5, sides=8)
    shoulders(c, t, 0.074, 0.146, 1.25, 1.27, 0.018, 'vestTrim', None, 0.006)
    for side in (-1, 1): pauldron(c, side)
    guard(c, t)
    apron(c, t)
    return c


def pauldron(c, side):
    limb = Limb(side, 'arm')
    cover = Tube(limb, lambda a, s: 0.024 + 0.004 * smooth(0.0, 0.1, s))
    for k, (start, end, grow) in enumerate(((-0.012, 0.062, 0.006), (0.05, 0.118, 0.0))):
        angles = [math.pi / 2 + a for a in spread(-1.28, 1.28, 11)]
        levels = spread(start, end, 5)
        points = [[cover.point(a, s, grow + (0.0 if 0 < i < 10 and 0 < r < 4 else -0.004)) for i, a in enumerate(angles)] for r, s in enumerate(levels)]
        skins = [[cover.skin(a, s) for a in angles] for s in levels]
        middle = V(0.3 * side, 1.18, 0)
        ids = c.grid(points, skins, 'vest' if k == 0 else 'vestTrim', False, lambda p: p - middle)
        loop = [(0, i) for i in range(11)] + [(r, 10) for r in range(1, 5)] + [(4, i) for i in range(9, -1, -1)] + [(r, 0) for r in range(3, 0, -1)]
        outer = [ids[r][i] for r, i in loop]
        inner = [c.add(cover.point(angles[i], levels[r], grow - 0.016), c.w[ids[r][i]]) for r, i in loop]
        core = sum(c.p[i] for i in outer) / len(outer)
        c.weave([outer, inner], 'combatDark', True, lambda p: p - core)
        under = [[c.add(cover.point(a, s, grow - 0.012), cover.skin(a, s)) for a in angles] for s in (levels[0], levels[2], levels[4])]
        c.weave(under, 'combatDark', False, lambda p: middle - p)
    band(c, cover, [k * tau / 16 for k in range(16)], 0.1, 0.086, -0.0005, 'combatDark', inner=-0.02, soft=0.001)


def guard(c, t):
    thetas = [0.62 + (tau - 1.24) * i / 21 for i in range(22)]
    rows, skins = [], []
    profile = [(0.075, 0.012, 0.0), (0.074, 0.026, 0.004), (0.052, 0.032, 0.02), (0.03, 0.03, 0.03), (0.03, 0.014, 0.028), (0.05, 0.004, 0.004)]
    for d, up, tall in profile:
        row, line_ = [], []
        for i, theta in enumerate(thetas):
            fade = smooth(0.0, 0.18, min(i, 21 - i) / 21)
            y = descend(theta, d)
            p = t.point(theta, y, up * lerp(0.7, 1, fade))
            p[1] = min(1.39, p[1] + tall * lerp(0.35, 1, fade))
            row.append(p)
            line_.append(t.skin(theta, min(1.355, y)))
        rows.append(row)
        skins.append(line_)
    ids = [[c.add(p, w) for p, w in zip(row, line_)] for row, line_ in zip(rows, skins)]
    c.weave(ids[0:4], 'vestTrim', False, lambda p: V(p[0], 0.1, p[2]))
    c.weave(ids[3:6], 'combatDark', False, lambda p: V(-p[0], 0.2, -p[2]))
    for k in (0, 21):
        side = [row[k] for row in ids]
        away = c.p[side[1]] - c.p[ids[1][1 if k == 0 else 20]]
        for i in range(1, 5): c.tri(side[0], side[i], side[i + 1], 'vestTrim', away)


def apron(c, t):
    low = Torso(lambda a, y: 0.03 + 0.012 * smooth(0.9, 0.72, y))
    uv = []
    for y, half in ((0.965, 0.07), (0.92, 0.078), (0.86, 0.08), (0.8, 0.074), (0.76, 0.062), (0.745, 0.045)):
        uv.append([(theta_of(max(0.75, y), q * half), y) for q in spread(-1, 1, 7)])
    ids = [[c.add(low.point(a, y, -0.004 if k in (0, 6) or r == 5 else 0.0), {HIPS: 1.0} if y < 0.93 else low.skin(a, y)) for k, (a, y) in enumerate(row)] for r, row in enumerate(uv)]
    c.weave(ids, 'vest', False, V(0, 0, 1))
    loop = [(0, k) for k in range(7)] + [(r, 6) for r in range(1, 6)] + [(5, k) for k in range(5, -1, -1)] + [(r, 0) for r in range(4, 0, -1)]
    outer = [ids[r][k] for r, k in loop]
    inner = [c.add(low.point(*uv[r][k], -0.017), c.w[ids[r][k]]) for r, k in loop]
    core = sum(c.p[i] for i in outer) / len(outer)
    c.weave([outer, inner], 'vestTrim', True, lambda p: p - core)
    back_ = [[c.add(low.point(*uv[r][k], -0.013), c.w[ids[r][k]]) for k in range(0, 7, 2)] for r in range(6)]
    c.weave(back_, 'combatDark', False, V(0, 0, -1))
    for y in (0.9, 0.84): seam(c, low, [(theta_of(y, x), y) for x in spread(-0.068, 0.068, 7)], 0.006, 0.0035, 'combatDark', True)


def ladrao():
    c = Cloth()
    t = Torso(lambda a, y: 0.013)
    base = Lifted(t, 0.007)
    panel(c, t, 0.186, 0.17, 0.985, 1.17, 'vest', 'vestTrim', 0.0085, 0.01, corner=0.014, cols=13, rows=5)
    for side in (-1, 1):
        strap(c, t, lambda s: lerp(0.064, 0.09, math.sin(s * math.pi)), lambda s: lerp(0.1, 0.126, math.sin(s * math.pi)), 1.155, 1.06, 0.0075, 'vestTrim', side, 16, 2, 0.003)
        pad(c, Lifted(t, 0.012), side * theta_of(1.235, 0.09), 1.235, 0.02, 0.0115, 0.006, 'metalDark', sq=5, sides=8)
    total = arc_table(1.05)[1][-1]
    band(c, t, even(1.05, 36), 1.0, 1.04, 0.006, 'vestTrim', inner=-0.004)
    panel(c, t, 0.088, 0.075, 0.99, 1.13, 'vest', 'vestTrim', 0.012, 0.014, True, corner=0.018, cols=7, rows=5)
    for k, x in enumerate((-0.14, -0.047, 0.047, 0.14)):
        tall = 0.044 if k in (0, 3) else 0.05
        pocket(c, base, theta_of(1.03, x), 1.03, 0.042, tall, 0.026, 'vest', 'vestTrim', 'brass', bulge=0.003)
    for x in (-0.11, 0.0, 0.11): pocket(c, base, theta_of(1.125, x), 1.128, 0.046, 0.032, 0.017, 'vestTrim', 'vest', 'brass')
    for side in (-1, 1): pocket(c, Lifted(t, 0.004), side * (math.pi / 2 + 0.16), 1.03, 0.056, 0.062, 0.034, 'vest', 'vestTrim', 'brass', bulge=0.003)
    sack = Lifted(t, 0.01)
    pad(c, sack, math.pi, 1.06, 0.075, 0.066, 0.036, 'vest', sq=4, sides=16, dome=0.004)
    pad(c, sack, math.pi, 1.098, 0.079, 0.028, 0.042, 'vestTrim', sq=5, sides=14)
    for x in (-0.04, 0.04): pad(c, sack, math.pi + theta_of(1.08, x), 1.075, 0.0075, 0.018, 0.0455, 'leather', sq=6, sides=8)
    skin = base.skin(0, 1.1)
    p, n, up, across = frame_at(base, theta_of(1.128, 0.11), 1.158)
    turn = np.array([across, up, n])
    for k in range(3): box(c, p + n * (0.007 + k * 0.0042) + up * (0.012 + 0.003 * k) + across * (0.003 * k - 0.003), (0.026, 0.017, 0.0016), 'leaf' if k % 2 == 0 else 'paper', skin, turn, sides=8, sq=7)
    chain(c, [base.point(theta_of(1.07, lerp(-0.075, -0.012, f)), 1.078 - 0.036 * math.sin(f * math.pi), 0.0335) for f in spread(0, 1, 10)], 'gold', skin, 0.0036)
    p, n, up, across = frame_at(sack, math.pi + 0.06, 1.13)
    d = unit(across * 0.8 + up * 0.62)
    e = unit(np.cross(n, d))
    q = p + n * 0.047
    tube(c, [q - d * 0.135, q + d * 0.135, q + d * 0.158 + e * 0.012, q + d * 0.168 + e * 0.034], [0.0066, 0.0066, 0.0064, 0.0048], 'red', sack.skin(math.pi, 1.1), 7)
    for f in (-0.055, 0.055): seam(c, Lifted(sack, 0.041), [(math.pi + theta_of(1.1, x), 1.128 + f * 0.62 * (-1) + dy) for x, dy in ((f - 0.012, 0.028), (f, 0.0), (f + 0.012, -0.028))], 0.0062, 0.013, 'leather', True)
    return c


def cacador():
    c = Cloth()
    folds = drape([((0.27, 1.17), (0.17, 1.08), 0.013, 0.005)])
    t = Torso(lambda a, y: 0.0185 + 0.0165 * smooth(1.03, 0.955, y) + folds(a, y))
    low = 0.922

    def opening(y): return 0.03 + 0.03 * smooth(1.12, 1.34, y) + 0.018 * smooth(1.0, 0.92, y)

    def side_top(x): return lerp(1.33, 1.165, smooth(0.13, 0.215, x))

    total = lambda y: arc_table(min(1.33, y))[1][-1]
    rows, cols = 9, 13
    for side in (-1, 1):
        uv = []
        for r in range(rows):
            f = r / (rows - 1)
            row = []
            for k in range(cols):
                q = k / (cols - 1)
                y0 = lerp(low, 1.17, min(1, f * 1.0))
                u = lerp(opening(lerp(low, 1.33, f)), total(1.05) - 0.0, q)
                theta = theta_of(1.05, u)
                x = abs(around(1.23, theta)[0])
                top = lerp(1.328, 1.165, smooth(0.13, 0.215, x))
                y = lerp(low, top, f)
                row.append((side * theta, y))
            uv.append(row)
        ids = [[c.add(t.point(*q), t.skin(*q)) for q in row] for row in uv]
        c.weave(ids, lambda r, k: 'vestTrim' if r >= 6 and k > 6 else 'vest', False, lambda p: V(p[0], 0.05, p[2]))
        inner = [[c.add(t.point(*q, -0.007), t.skin(*q)) for q in row] for row in uv]
        c.weave([[row[0] for row in ids], [row[0] for row in inner]], 'vestTrim', False, V(-side, 0, 0.4))
        c.weave([ids[0], inner[0]], 'vestTrim', False, V(0, -1, 0))
        c.weave([ids[-1], inner[-1]], 'vestTrim', False, V(0, 1, 0))
        c.weave([[row[0] for row in inner], [row[2] for row in inner]], 'vestTrim', False, V(0, 0, -1))
        seam(c, t, [uv[r][0] for r in range(rows)], 0.0062, 0.0042, 'leather', True)
        seam(c, t, [(a, y - 0.002) for a, y in uv[-1]], 0.005, 0.004, 'leather', True)
        seam(c, t, [(a, y + 0.006) for a, y in uv[0]], 0.005, 0.0035, 'leather', True)
        strap(c, t, 0.076, 0.15, 1.27, 1.27, 0.0015, 'vest', side, 14, 2, 0.0)
        strap(c, t, 0.083, 0.146, 1.318, 1.318, 0.0075, 'leather', side, 8, 2, 0.0) if side > 0 else None
        front_ = Lifted(t, 0.001)
        pocket(c, front_, side * theta_of(1.0, 0.125), 1.0, 0.054, 0.05, 0.017, 'vest', 'vestTrim', 'brass', bulge=0.002)
        loops(c, front_, side, 1.172)
    pocket(c, Lifted(t, 0.001), math.pi, 1.02, 0.12, 0.066, 0.02, 'vestTrim', 'vest', 'brass', bulge=0.003)
    seam(c, t, [(math.pi, y) for y in spread(1.1, 1.3, 6)], 0.0028, 0.0024, 'vestTrim')
    pad(c, t, math.pi, 1.2, 0.052, 0.03, 0.0035, 'orange', sq=5)
    return c


def loops(c, surface, side, y):
    seam(c, surface, [(side * theta_of(y, x), y - 0.004) for x in spread(0.052, 0.176, 9)], 0.0115, 0.0035, 'leatherDark', True)
    for i in range(5):
        x = 0.066 + i * 0.0235
        theta = side * theta_of(y, x)
        p, n, up, across = frame_at(surface, theta, y)
        skin = surface.skin(theta, y)
        q = p + n * 0.0085
        tube(c, [q - up * 0.0205, q + up * 0.021], [0.0083, 0.0083], 'red', skin, 7)
        tube(c, [q - up * 0.029, q - up * 0.0195], [0.0092, 0.0092], 'brass', skin, 7)


def salva_vidas():
    c = Cloth()

    def grow(a, y): return 0.0145

    t = Torso(grow)
    levels = [(0.965, 1.055), (1.062, 1.152), (1.159, 1.262)]
    total = arc_table(1.1)[1][-1]
    for side in (-1, 1):
        for i, (low, high) in enumerate(levels):
            foam(c, t, side, 0.009, 0.15 if i < 2 else 0.128, low, high, 0.044 if i < 2 else 0.039)
    for i, (low, high) in enumerate(((0.965, 1.09), (1.097, 1.215), (1.222, 1.318))): foam(c, t, 0, -0.158 if i < 2 else -0.14, 0.158 if i < 2 else 0.14, low, high, 0.031, True)
    for side in (-1, 1): strap(c, t, 0.066, 0.146, 1.24, 1.27, 0.026, 'vest', side, 12, 3, 0.001, 'vestTrim')
    sides_ = Lifted(t, 0.0)
    for side in (-1, 1): sheet(c, t, [side * theta_of(1.05, u) for u in spread(0.13, total - 0.13, 8)], [0.985, 1.04, 1.1, 1.13], 'black', 0.003, 0.007)
    ring = lambda y: [(theta, y) for theta in even(1.05, 40)]
    for y, lift in ((1.01, 0.0), (1.107, 0.0)):
        def bulk(a, yy):
            u = abs(arc_of(1.1, a))
            if u < total * 0.6: return 0.0145 + lerp(0.047, 0.009, smooth(0.138, 0.178, u))
            return 0.0145 + lerp(0.009, 0.033, smooth(total - 0.185, total - 0.15, u))

        puffed = Torso(bulk)
        path = ring(y)
        seam(c, puffed, path + [path[0]], 0.0105, 0.0042, 'black', True)
        pad(c, puffed, 0.0, y, 0.024, 0.0155, 0.0115, 'combatPlate', sq=5)
        pad(c, puffed, 0.0, y, 0.0105, 0.0095, 0.014, 'black', sq=5, sides=8)
    front_ = Torso(lambda a, y: 0.0145 + 0.04)
    for side in (-1, 1): pad(c, front_, side * theta_of(1.21, 0.07), 1.213, 0.04, 0.0135, 0.0045, 'reflective', sq=6)
    back_ = Torso(lambda a, y: 0.0145 + 0.031)
    for side in (-1, 1): pad(c, back_, math.pi + side * theta_of(1.27, 0.075), 1.27, 0.044, 0.012, 0.0045, 'reflective', sq=6)
    p = front_.point(theta_of(1.16, 0.085), 1.165, 0.004)
    skin = front_.skin(0.5, 1.15)
    tube(c, [p, p + V(0.004, -0.03, 0.006), p + V(0.002, -0.055, 0.006)], [0.0022, 0.0022, 0.0022], 'black', skin, 5)
    tube(c, [p + V(-0.012, -0.062, 0.008), p + V(0.014, -0.062, 0.008)], [0.0075, 0.0068], 'stripeStraw', skin, 7)
    return c


def foam(c, t, side, start, end, low, high, thick, behind=False):
    cols, rows = (11, 7) if behind else (9, 7)
    ids, uv = [], []
    for r in range(rows):
        g = r / (rows - 1)
        row, line_ = [], []
        for k in range(cols):
            q = k / (cols - 1)
            u = lerp(start, end, q)
            y = lerp(low, high, g)
            ex, ey = min(q, 1 - q) * abs(end - start), min(g, 1 - g) * (high - low)
            round_ = (1 - (1 - min(1, ex / 0.022)) ** 2) ** 0.5 * (1 - (1 - min(1, ey / 0.022)) ** 2) ** 0.5
            theta = theta_of(1.1, u)
            theta = math.pi - theta if behind else (side or 1) * theta
            row.append((theta, y, -0.004 + (thick + 0.004) * max(0.0, round_)))
        uv.append(row)
    c.grid([[t.point(*q) for q in row] for row in uv], [[t.skin(q[0], q[1]) for q in row] for row in uv], 'vest', False, V(0, 0, -1 if behind else 1))


pieces = {'colete_tatico': tatico, 'colete_policia': policia, 'colete_pesado': pesado, 'bolsa_ladrao': ladrao, 'colete_cacador': cacador, 'colete_salva_vidas': salva_vidas}
