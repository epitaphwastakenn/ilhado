import math, random
import MASCARA_manequim as M
import CABECA_kit as K
from CABECA_kit import Mold, tube, ribbon, revolve, rbox, blob, plate, oval, spline, lerp, mix, norm, scaled, rise, bell, tau

pi = math.pi
back = K.torso(pi, 1.12)[2]
face = ((-1, 0, 0), (0, 1, 0), (0, 0, -1))


class Bag:
    def __init__(self, center, half, p=3.4, q=4.0, change=None):
        self.center, self.half, self.p, self.q, self.change = center, half, p, q, change

    def world(self, p):
        if self.change: p = self.change(p)
        return M.plus(self.center, p)

    def at(self, u, phi, lift=0.0):
        a, b, c = self.half
        r = max(0.0, 1 - min(1.0, abs(u) / a) ** self.q) ** (1 / self.q)
        spot = lambda x, f: self.world((x, b * r * M.power(math.sin(f), self.p), c * r * M.power(math.cos(f), self.p)))
        p = spot(u, phi)
        if not lift: return p
        return M.plus(p, self.way(p, u, phi), lift)

    def way(self, p, u, phi):
        a, b, c = self.half
        x = p[0] - self.center[0], p[1] - self.center[1], p[2] - self.center[2]
        g = tuple(math.copysign(abs(v / h) ** (self.p - 1) / h, v) for v, h in zip(x, (a, b, c)))
        return norm((g[0] * 0.8, g[1], g[2]))

    def front(self, u, v):
        a, b, c = self.half
        r = max(0.0, 1 - min(1.0, abs(u) / a) ** self.q) ** (1 / self.q)
        z = -c * max(0.0, r ** self.p - min(1.0, abs(v) / b) ** self.p) ** (1 / self.p)
        p = self.world((u, v, z))
        return p, self.way(p, u, 0)

    def side(self, s, y, z):
        a, b, c = self.half
        k = min(1.0, (min(1.0, abs(y) / b) ** self.p + min(1.0, abs(z) / c) ** self.p) ** (1 / self.p))
        p = self.world((s * a * max(0.0, 1 - k ** self.q) ** (1 / self.q), y, z))
        return p, norm((s, 0.15 * y / b, 0.25 * z / c))

    def build(self, m, color, sides=28, rings=14):
        a, b, c = self.half
        loops = []
        for i in range(1, rings):
            psi = pi * i / rings - pi / 2
            u = a * M.power(math.sin(psi), self.q)
            r = M.power(math.cos(psi), self.q)
            loops.append([m.add(self.world((u, b * r * M.power(math.sin(tau * k / sides), self.p), c * r * M.power(math.cos(tau * k / sides), self.p)))) for k in range(sides)])
        for x, y in zip(loops, loops[1:]):
            for k in range(sides):
                j = (k + 1) % sides
                quad = [x[k], x[j], y[j], y[k]]
                middle = m.middle(quad)
                tone = color(M.minus(middle, self.center)) if callable(color) else color
                m.face(quad, tone, M.minus(middle, self.center))
        for loop, s in ((loops[0], -1), (loops[-1], 1)):
            tip = m.add(self.world((s * a, 0, 0)))
            tone = color((s * a, 0, 0)) if callable(color) else color
            for k in range(sides): m.face([loop[k], loop[(k + 1) % sides], tip], tone, (s, 0, 0))
        return self

    def piping(self, m, u, radius, color, lift=0.0005, count=30):
        for s in (-1, 1): tube(m, [self.at(s * u, tau * k / count, lift) for k in range(count)], radius, color, 5, True)

    def cover(self, m, wide, start, stop, height, color, columns=12, rows=14, edge=None, round_end=0.0):
        grid, base = [], []
        for i in range(rows + 1):
            t = i / rows
            phi = lerp(start, stop, t)
            w = wide * (1 - round_end * rise(0.8, 1.0, t))
            grid.append([m.add(self.at(lerp(-w, w, k / columns), phi, height)) for k in range(columns + 1)])
            base.append([m.add(self.at(lerp(-w * 1.012, w * 1.012, k / columns), phi, -0.004)) for k in range(columns + 1)])
        for i in range(rows):
            for k in range(columns):
                quad = [grid[i][k], grid[i][k + 1], grid[i + 1][k + 1], grid[i + 1][k]]
                m.face(quad, color, M.minus(m.middle(quad), self.center))
        rim = edge or color
        for line, inner, away in (([g[0] for g in grid], [g[0] for g in base], (-1, 0, 0)), ([g[-1] for g in grid], [g[-1] for g in base], (1, 0, 0)), (grid[0], base[0], (0, -1, 0)), (grid[-1], base[-1], (0, -1, 0))):
            for i in range(len(line) - 1): m.face([line[i], line[i + 1], inner[i + 1], inner[i]], rim, away)
        if edge:
            path = [grid[i][0] for i in range(rows + 1)] + grid[-1][1:-1] + [grid[i][-1] for i in range(rows, -1, -1)]
            tube(m, [m.points[i] for i in path], 0.0038, edge, 5)

    def belt(self, m, u, start, stop, width, thick, color, count=16, lift=0.0):
        phis = [lerp(start, stop, k / (count - 1)) for k in range(count)]
        path = [self.at(u, f, lift) for f in phis]
        ribbon(m, path, [self.way(p, u, f) for p, f in zip(path, phis)], width, thick, color, sink=0.005)

    def round(self, m, v, width, thick, color, lift=0.0, count=22, span=1.0):
        a, b, c = self.half
        path, ups = [], []
        for k in range(count):
            t = lerp(-1, 1, k / (count - 1)) * pi / 2 * span
            r = max(0.0, 1 - min(1.0, abs(v) / b) ** self.p) ** (1 / self.p)
            n = norm((math.sin(t) * abs(math.sin(t)) ** 0.4, 0, -abs(math.cos(t)) ** 1.4))
            p = self.world((a * r * M.power(math.sin(t), 3.6), v, -c * r * M.power(math.cos(t), 3.6)))
            path.append(M.plus(p, n, lift))
            ups.append(n)
        ribbon(m, path, ups, width, thick, color, sink=0.006)


def zipper(m, spot, line, radius=0.0042, pull=None):
    path = [M.plus(*spot(u, v), 0.0014) for u, v in line]
    tube(m, path, radius, 'metalDark', 5)
    if pull is None: return
    p, n = spot(*line[pull])
    rbox(m, M.plus(M.plus(p, n, 0.0075), (0, -0.012, 0)), K.basis(n), (0.0105, 0.028, 0.0045), 'metalLight')


def arch(w, h, low, count=17, square=3.0):
    pts = [(w * M.power(math.cos(lerp(0, pi, k / (count - 1))), square), h * M.power(math.sin(lerp(0, pi, k / (count - 1))), square)) for k in range(count)]
    return [(w, low)] + pts + [(-w, low)]


def handle(m, top, wide=0.05, high=0.036, radius=0.0085, color='strap'):
    tube(m, spline([M.plus(top, (-wide, -0.012, 0)), M.plus(top, (-wide * 0.85, high * 0.75, 0)), M.plus(top, (0, high, 0)), M.plus(top, (wide * 0.85, high * 0.75, 0)), M.plus(top, (wide, -0.012, 0))], 11), radius, color, 7)


def buckle(m, p, n, width=0.03, color='metalDark', tall=0.024):
    frame = K.basis(n)
    rbox(m, M.plus(p, n, 0.005), frame, (width, tall, 0.0095), color)
    rbox(m, M.plus(p, n, 0.0095), frame, (width * 0.6, tall * 0.45, 0.004), 'gearDarker')


def pouch(m, spot, w, h, deep, color, trim, x=0.0, y=0.0, flap=True, snap=True, square=5.0, zip=False):
    plate(m, spot, oval(w, h, square, 24, x, y), deep, color, bevel=0.42, dome=deep * 0.14, rings=1, sink=0.012)
    if flap:
        plate(m, spot, [(x + a, y + b) for a, b in ((-w * 1.05, h * 0.98), (0, h * 1.03), (w * 1.05, h * 0.98), (w * 1.06, h * 0.35), (w * 0.8, h * 0.18), (0, h * 0.12), (-w * 0.8, h * 0.18), (-w * 1.06, h * 0.35))], deep + 0.0095, trim, bevel=0.2, rings=1, sink=0.012, dome=0.002)
        if snap:
            p, n = spot(x, y + h * 0.3)
            revolve(m, M.plus(p, n, deep + 0.0085), n, [(0.0085, 0), (0.0085, 0.0035), (0.005, 0.005)], 10, 'brass', cap='brass')
    if zip:
        path = [M.plus(*spot(x + w * 0.86 * lerp(-1, 1, k / 10), y + h * 0.56 - 0.006 * (lerp(-1, 1, k / 10)) ** 2), deep + 0.001) for k in range(11)]
        tube(m, path, 0.0038, 'metalDark', 5)
        p, n = spot(x + w * 0.7, y + h * 0.5)
        rbox(m, M.plus(M.plus(p, n, deep + 0.0065), (0, -0.011, 0)), K.basis(n), (0.009, 0.025, 0.004), 'metalLight')


def bottle(m, at, radius, tall, glass, lid):
    revolve(m, at, (0, 1, 0), [(radius * 0.9, 0), (radius, 0.008), (radius, tall * 0.72), (radius * 0.62, tall * 0.84), (radius * 0.55, tall * 0.86, lid), (radius * 0.55, tall, lid)], 12, glass, cap=lid, back=glass)


def small():
    m = Mold(crease=44)
    taper = lambda p: (p[0] * (1 - 0.13 * rise(-0.05, 0.19, p[1])), p[1], p[2] * (1 - 0.2 * rise(0.0, 0.19, p[1])) if p[2] < 0 else p[2])
    bag = Bag((0, 1.135, back - 0.078), (0.158, 0.186, 0.086), 3.0, 3.6, taper).build(m, lambda p: 'backpackTrim' if p[1] < -0.095 else 'backpack')
    bag.piping(m, 0.141, 0.0052, 'backpackTrim')
    zipper(m, bag.front, arch(0.112, 0.142, -0.02), pull=3)
    pouch(m, lambda u, v: bag.front(u, v), 0.098, 0.066, 0.034, 'backpack', 'backpackTrim', 0, -0.066, False, zip=True)
    plate(m, bag.front, oval(0.029, 0.0175, 6, 16, 0, 0.066), 0.0035, 'lace', rings=0)
    plate(m, bag.front, [(-0.019, 0.061), (-0.008, 0.074), (-0.001, 0.066), (0.007, 0.0765), (0.019, 0.061)], 0.0052, 'backpack', rings=0)
    handle(m, bag.at(0, pi / 2 - 0.35), 0.04, 0.034)
    for s in (-1, 1):
        spot = lambda y, z, s=s: bag.side(s, z, y)
        plate(m, lambda u, v, s=s: bag.side(s, v, u), oval(0.056, 0.058, 5, 18, -0.002, -0.082), 0.017, 'gearDark', bevel=0.4, rings=1, sink=0.012)
    p, _ = bag.side(1, -0.125, -0.002)
    bottle(m, M.plus(p, (0.012, 0, 0)), 0.027, 0.145, 'glass', 'school')
    return [m]


def roll(m, center, radius, half, color, belts=(), belt='strap', core='gearDark', sides=14):
    for s in (-1, 1): revolve(m, center, (s, 0, 0), [(radius, 0), (radius, half - 0.01), (radius * 0.94, half), (radius * 0.72, half + 0.001, core), (radius * 0.66, half - 0.004, core), (radius * 0.36, half - 0.004, color), (radius * 0.3, half - 0.001, core)], sides, color, cap=core)
    for u in belts:
        path = [M.plus(center, (u, (radius + 0.001) * math.sin(tau * k / 20), (radius + 0.001) * math.cos(tau * k / 20))) for k in range(20)]
        ribbon(m, path, [norm((0, math.sin(tau * k / 20), math.cos(tau * k / 20))) for k in range(20)], 0.021, 0.0055, belt, True, 0.004)


def rucksack(m, center, half, lid=True, rows=2):
    lump = lambda p: (p[0] * (1 + 0.05 * bell(p[1], -0.09, 0.1)), p[1], p[2] * (1 + 0.09 * bell(p[1], -0.08, 0.1)) if p[2] < 0 else p[2])
    bag = Bag(center, half, 3.4, 4.2, lump).build(m, 'backpack')
    bag.piping(m, half[0] * 0.93, 0.0055, 'backpackTrim')
    low = -half[1] * 0.4
    pouch(m, bag.front, half[0] * 0.6, half[1] * 0.4, 0.05, 'backpack', 'backpackTrim', 0, low, True, False)
    for s in (-1, 1):
        spot = lambda u, v, s=s: bag.side(s, v, u)
        pouch(m, spot, 0.064, half[1] * 0.56, 0.05, 'backpack', 'backpackTrim', -0.004, -half[1] * 0.28, True, True)
    return bag


def military():
    m = Mold(crease=42)
    half = (0.183, 0.205, 0.102)
    bag = rucksack(m, (0, 1.13, back - 0.1), half)
    bag.cover(m, 0.186, 0.34 * pi, 1.17 * pi - 0.0, 0.0135, 'backpackTrim', 12, 16, 'gearOliveDark', 0.12)
    for s in (-1, 1):
        u = s * 0.082
        bag.belt(m, u, 0.4 * pi, 1.19 * pi, 0.026, 0.0055, 'strap', 18, 0.0135)
        p, n = bag.front(u, -0.002)
        q, w = bag.front(u, 0.012)
        buckle(m, M.plus(q, w, 0.0185), w, 0.036)
        ribbon(m, [M.plus(*bag.front(u, -0.002 - 0.017 * k), 0.0135 - 0.001 * k) for k in range(4)], [w] * 4, 0.022, 0.0045, 'strap')
    for k in range(3):
        v = -0.052 - 0.032 * k
        path = [M.plus(*bag.front(lerp(-0.098, 0.098, i / 8), v), 0.0545) for i in range(9)]
        ribbon(m, path, [(0, 0, -1)] * 9, 0.0125, 0.0035, 'gearOliveDark', sink=0.004)
        for i in range(1, 8, 2): rbox(m, M.plus(path[i], (0, 0, -1), 0.003), face, (0.0065, 0.0145, 0.004), 'backpackTrim')
    roll(m, (0, 0.902, back - 0.092), 0.058, 0.19, 'canvas', (-0.115, 0.115), core='backpackTrim')
    handle(m, bag.at(0, pi / 2 - 0.45, 0.012), 0.042, 0.03)
    return [m]


def parachute():
    m = Mold(crease=42)
    half = (0.183, 0.165, 0.1)
    bag = rucksack(m, (0, 1.085, back - 0.1), half)
    chute = Bag((0, 1.352, back - 0.113), (0.197, 0.112, 0.105), 3.0, 4.0).build(m, 'canvas')
    chute.piping(m, 0.182, 0.0062, 'furDark')
    for s in (-1, 1):
        chute.belt(m, s * 0.118, 0.02 * pi, 1.72 * pi, 0.028, 0.0065, 'strap', 26)
        p, n = chute.front(s * 0.118, 0.018)
        buckle(m, M.plus(p, n, 0.006), n, 0.038)
    plate(m, chute.front, [(-0.074, 0.058), (0.074, 0.058), (0.068, -0.03), (0, -0.064), (-0.068, -0.03)], 0.0125, 'mirror', rings=1, dome=0.003)
    p, n = chute.front(0, -0.036)
    revolve(m, M.plus(p, n, 0.0135), n, [(0.0105, 0), (0.0105, 0.005), (0.006, 0.007)], 10, 'metalLight', cap='metalLight')
    for k in range(3):
        path = [M.plus(*chute.front(lerp(-0.036 + 0.008 * k, 0.036 - 0.008 * k, i / 4), 0.04 - 0.017 * k), 0.0145) for i in range(5)]
        ribbon(m, path, [(0, 0, -1)] * 5, 0.0075, 0.0024, 'lace', sink=0.002)
    p, n = chute.side(1, 0.0, -0.02)
    ring = [M.plus(M.plus(p, (0.0165, 0, 0)), (0.004 * math.sin(3 * tau * k / 18), 0.036 * math.sin(tau * k / 18), 0.0235 * math.cos(tau * k / 18))) for k in range(18)]
    tube(m, ring, 0.0082, 'red', 7, True)
    rbox(m, M.plus(p, (0.0085, 0.034, 0)), ((0, 0, 1), (0, 1, 0), (1, 0, 0)), (0.028, 0.02, 0.018), 'metalDark')
    return [m]


def trek():
    m = Mold(crease=42)
    half = (0.172, 0.262, 0.104)
    swell = lambda p: (p[0] * (1 - 0.1 * rise(0.05, 0.27, p[1]) - 0.05 * rise(-0.1, -0.27, p[1])), p[1], p[2])
    bag = Bag((0, 1.2, back - 0.106), half, 3.4, 4.0, swell).build(m, lambda p: 'backpackTrim' if p[1] < -0.15 else 'backpack')
    bag.piping(m, 0.158, 0.0056, 'backpackTrim')
    lid = Bag((0, 1.467, back - 0.112), (0.184, 0.056, 0.119), 3.0, 3.8).build(m, 'gearDark', 24, 12)
    lid.piping(m, 0.168, 0.005, 'backpack')
    zipper(m, lid.front, [(lerp(0.12, -0.12, k / 10), 0.004) for k in range(11)], pull=1)
    plate(m, bag.front, [(-0.107, 0.055), (0.107, 0.055), (0.115, -0.09), (0.1, -0.135), (-0.1, -0.135), (-0.115, -0.09)], 0.042, 'backpack', bevel=0.4, rings=1, dome=0.006, sink=0.012)
    zipper(m, lambda u, v: (M.plus(*bag.front(u, v), 0.045), bag.front(u, v)[1]), arch(0.08, 0.03, -0.09, 15), pull=2)
    plate(m, bag.front, [(-0.042, -0.062), (0.0, -0.022), (0.042, -0.062), (0.02, -0.062), (0.0, -0.044), (-0.02, -0.062)], 0.0525, 'lace', rings=0)
    for s in (-1, 1):
        bag.belt(m, s * 0.128, 0.42 * pi, 1.44 * pi, 0.02, 0.005, 'strap', 18)
        p, n = bag.front(s * 0.128, 0.135)
        buckle(m, M.plus(p, n, 0.004), n, 0.028)
        spot = lambda u, v, s=s: bag.side(s, v, u)
        plate(m, spot, oval(0.066, 0.078, 5, 20, -0.004, -0.145), 0.02, 'gearDark', bevel=0.4, rings=1, sink=0.012)
        for v in (0.05, 0.145):
            path = [M.plus(*bag.side(s, v, lerp(0.078, -0.09, i / 7)), 0.002) for i in range(8)]
            ribbon(m, path, [bag.side(s, v, lerp(0.078, -0.09, i / 7))[1] for i in range(8)], 0.014, 0.0045, 'strap', sink=0.004)
    p, _ = bag.side(1, -0.2, -0.01)
    bottle(m, M.plus(p, (0.016, 0, 0)), 0.031, 0.2, 'metalLight', 'gearDarker')
    coil, _ = bag.side(-1, 0.02, -0.02)
    for k in range(3):
        ring = [M.plus(coil, (-0.013 - 0.0042 * math.sin(3 * a + k), 0.07 * math.sin(a) - 0.05, (0.034 + 0.0045 * k) * math.cos(a) + 0.002 * k)) for a in [tau * i / 16 for i in range(16)]]
        tube(m, ring, 0.0085, 'strawDark' if k % 2 else 'straw', 5, True)
    blob(m, M.plus(coil, (-0.017, 0.018, 0)), (0.014, 0.011, 0.046), 'straw', rings=6, sides=10)
    roll(m, (0, 1.565, back - 0.118), 0.056, 0.215, 'school', (-0.12, 0.12), core='visorShine')
    roll(m, (0, 0.905, back - 0.098), 0.062, 0.176, 'gearOlive', (-0.1, 0.1), core='gearOliveDark')
    p, n = bag.front(-0.143, -0.17)
    cup = M.plus(p, (0.0, -0.034, -0.05))
    revolve(m, cup, (0, 1, 0), [(0.024, 0), (0.0265, 0.004), (0.028, 0.046), (0.0245, 0.046), (0.023, 0.008)], 14, 'metalLight', cap='metalDark', back='metalLight')
    tube(m, [M.plus(cup, (-0.027, 0.036, 0)), M.plus(cup, (-0.044, 0.032, 0)), M.plus(cup, (-0.044, 0.014, 0)), M.plus(cup, (-0.026, 0.01, 0))], 0.0038, 'metalLight', 6)
    return [m]


def assault():
    m = Mold(crease=38)
    lean = lambda p: (p[0] * (1 - 0.08 * rise(0.05, 0.2, p[1])), p[1], p[2] * (1 - 0.18 * rise(0.03, 0.2, p[1])) if p[2] < 0 else p[2])
    bag = Bag((0, 1.145, back - 0.064), (0.152, 0.2, 0.07), 4.2, 5.0, lean).build(m, 'gearDark')
    bag.piping(m, 0.14, 0.0052, 'gearDarker')
    zipper(m, bag.front, arch(0.122, 0.168, -0.12), pull=2)
    plate(m, bag.front, [(-0.102, 0.018), (0.102, 0.018), (0.108, -0.1), (0.094, -0.15), (-0.094, -0.15), (-0.108, -0.1)], 0.032, 'gearDark', bevel=0.35, rings=1, dome=0.002, sink=0.012, edge='gearDarker')
    for k in range(4):
        v = -0.018 - 0.033 * k
        path = [M.plus(*bag.front(lerp(-0.094, 0.094, i / 8), v), 0.0325) for i in range(9)]
        ribbon(m, path, [(0, 0, -1)] * 9, 0.017, 0.0032, 'gearOlive', sink=0.004)
        for i in range(0, 9, 2): rbox(m, M.plus(path[i], (0, 0, -1), 0.0028), face, (0.0055, 0.0195, 0.0035), 'gearOliveDark')
    plate(m, bag.front, oval(0.05, 0.027, 7, 20, 0, 0.085), 0.0042, 'gearOlive', rings=0, edge='gearOliveDark')
    plate(m, bag.front, [(-0.026, 0.078), (0, 0.098), (0.026, 0.078), (0.026, 0.087), (0, 0.107), (-0.026, 0.087)], 0.0062, 'gearDarker', rings=0)
    plate(m, bag.front, [(-0.026, 0.063), (0, 0.083), (0.026, 0.063), (0.026, 0.072), (0, 0.092), (-0.026, 0.072)], 0.0062, 'gearDarker', rings=0)
    for s in (-1, 1):
        for v in (0.075, -0.085):
            path = [M.plus(*bag.side(s, v, lerp(0.05, -0.062, i / 6)), 0.002) for i in range(7)]
            ribbon(m, path, [bag.side(s, v, lerp(0.05, -0.062, i / 6))[1] for i in range(7)], 0.02, 0.005, 'gearDarker', sink=0.004)
            p, n = bag.side(s, v, -0.012)
            rbox(m, M.plus(p, n, 0.0085), K.basis(n), (0.03, 0.028, 0.0095), 'gearDarker')
        plate(m, lambda u, v, s=s: bag.side(s, v, u), oval(0.04, 0.05, 5, 16, 0.0, -0.005), 0.014, 'gearOlive', bevel=0.35, rings=0, sink=0.012)
    handle(m, bag.at(0, pi / 2 - 0.4), 0.044, 0.03, 0.0095, 'gearDarker')
    return [m]


def sling(knots, lift, width, thick, color, trim=None, name='alca', count=64):
    m = Mold(name, 40)
    raw = spline([(a, y) for a, y in knots], count, False)[:-1]
    skin, ups, path = [], [], []
    for a, y in raw:
        low = min(y, 1.335)
        n = K.torso_normal(a, low)
        top = rise(1.3, 1.345, y)
        up = norm(mix(n, norm(M.plus((0, 1.3, 0), n, 0.5)), top))
        p = K.torso(a, low)
        p = (p[0], max(p[1], y), p[2])
        skin.append(p)
        ups.append(up)
        path.append(M.plus(p, up, lift))
    total = len(path)
    for _ in range(6): path = [scaled(M.plus(M.plus(path[i - 1], path[i], 2), path[(i + 1) % total]), 0.25) for i in range(total)]
    path = [M.plus(p, up, max(0.0, lift - M.dot(M.minus(p, s), up))) for p, s, up in zip(path, skin, ups)]
    ribbon(m, path, ups, width, thick, color, True, 0.004, edge=trim)
    return m, path, ups


def loot():
    m = Mold(crease=52)
    rng = random.Random(4)

    def droop(p):
        x, y, z = p
        fat = 1 + 0.12 * bell(y, -0.1, 0.12) - 0.34 * rise(0.06, 0.26, y)
        x, z = x * fat, z * (fat if z < 0 else 1)
        lump = 0.012 * math.sin(x * 31 + 1) * math.sin(y * 27) + 0.008 * math.sin(x * 17 - y * 23)
        return (x + 0.09 * rise(0.05, 0.3, y), y, z - lump if z < -0.05 else z)
    bag = Bag((-0.01, 1.075, back - 0.152), (0.232, 0.262, 0.158), 2.5, 2.8, droop).build(m, 'gearDark', 32, 18)
    neck = (0.079, 1.33, back - 0.142)
    rows = [(0.066, -0.022), (0.05, 0.012), (0.043, 0.03), (0.06, 0.054), (0.088, 0.082), (0.094, 0.09), (0.074, 0.088), (0.04, 0.06)]
    sides = 24
    loops = []
    for i, (r, h) in enumerate(rows):
        loop = []
        for k in range(sides):
            a = tau * k / sides
            wave = 1 + (0.15 if i > 2 else 0.07) * (1 if k % 2 else -1)
            loop.append(m.add(M.plus(neck, (r * wave * math.cos(a) + h * 0.22, h + (0.008 * math.sin(3 * a) if i > 3 else 0), r * wave * 0.9 * math.sin(a)))))
        loops.append(loop)
    for i, (a, b) in enumerate(zip(loops, loops[1:])):
        for k in range(sides):
            quad = [a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k]]
            core = M.plus(neck, (rows[i][1] * 0.22, rows[i][1], 0))
            m.face(quad, 'gearDark' if i < 5 else 'gearDarker', M.minus(m.middle(quad), core) if i < 5 else M.plus(scaled(M.minus(m.middle(quad), core), -1), (0, 1, 0), 0.04))
    for h in (0.021, 0.036):
        tube(m, [M.plus(neck, (0.05 * math.cos(tau * k / 20) + h * 0.22, h + 0.003 * math.sin(tau * k / 20), 0.0455 * math.sin(tau * k / 20))) for k in range(20)], 0.0082, 'wine', 7, True)
    knot = M.plus(neck, (0.006, 0.028, -0.054))
    blob(m, knot, (0.016, 0.014, 0.012), 'wine', rings=6, sides=10)
    for s, low in ((-1, 0.075), (1, 0.095)): tube(m, spline([knot, M.plus(knot, (s * 0.022, -0.02, -0.018)), M.plus(knot, (s * 0.03, -low, -0.03))], 7), [0.0062] * 6 + [0.0095], 'wine', 6)
    goblet = M.plus(neck, (0.03, 0.068, -0.012))
    revolve(m, goblet, (0.25, 1, -0.1), [(0.012, -0.01), (0.012, 0.022), (0.031, 0.042), (0.036, 0.075), (0.032, 0.075), (0.026, 0.05)], 14, 'gold', cap='brass')
    bar = M.plus(neck, (-0.022, 0.088, 0.012))
    rbox(m, bar, K.basis(norm((0.1, 0.35, -1)), (0.35, 1, 0)), (0.034, 0.085, 0.024), 'gold', 0.25, taper=0.82)
    p = M.plus(neck, (0.012, 0.075, 0.03))
    tube(m, [p, M.plus(p, (0.03, 0.09, 0.012))], 0.0155, 'lace', 10)
    tube(m, [M.plus(p, (0.018, 0.054, 0.007)), M.plus(p, (0.022, 0.066, 0.009))], 0.0172, 'red', 10)
    patch = [(-0.155, 0.02), (-0.075, 0.034), (-0.062, -0.052), (-0.142, -0.064)]
    plate(m, bag.front, patch, 0.0042, 'wine', 0.001, rings=1)
    for i in range(4):
        a, b = patch[i], patch[(i + 1) % 4]
        for t in (0.25, 0.75):
            u, v = mix(a, b, t)
            away = norm((b[1] - a[1], a[0] - b[0], 0))
            if away[0] * (u + 0.108) + away[1] * (v + 0.015) < 0: away = scaled(away, -1)
            q0, n0 = bag.front(u - away[0] * 0.008, v - away[1] * 0.008)
            q1, n1 = bag.front(u + away[0] * 0.011, v + away[1] * 0.011)
            tube(m, [M.plus(q0, n0, 0.0062), M.plus(q1, n1, 0.0035)], 0.0024, 'lace', 5)
    spot = lambda u, v: bag.front(u, v)
    plate(m, spot, oval(0.063, 0.063, 2, 26, 0.045, -0.075), 0.005, 'lace', 0.0012, rings=1)
    plate(m, spot, oval(0.055, 0.055, 2, 26, 0.045, -0.075), 0.0065, 'wineDark', 0.0012, rings=1)
    gem = [(-0.044, 0.012), (-0.025, 0.032), (0.025, 0.032), (0.044, 0.012), (0.0, -0.042)]
    shifted = lambda pts: [(0.045 + a, -0.075 + b) for a, b in pts]
    plate(m, spot, shifted(gem), 0.0088, 'glass', 0.0012, rings=0)
    plate(m, spot, shifted([(-0.02, 0.01), (-0.011, 0.026), (0.011, 0.026), (0.02, 0.01), (0.0, -0.031)]), 0.0112, 'lace', 0.0012, rings=0)
    straps = []
    knots = [(-1.28, 1.346), (-0.8, 1.325), (-0.42, 1.262), (0.0, 1.165), (0.5, 1.075), (1.1, 1.0), (1.75, 0.968), (2.35, 0.99), (2.85, 1.06), (3.35, 1.17), (3.8, 1.27), (4.2, 1.335), (4.6, 1.347), (-1.28 + tau, 1.346)]
    if Mold.ground: return [m]
    for name, lift in (('alca', 0.0125), ('alca_colete', 0.0365)):
        strap, path, ups = sling(knots, lift, 0.052, 0.0095, 'wine', 'wineDark', name)
        at = 14
        way = norm(M.minus(path[at + 1], path[at - 1]))
        frame = (norm(M.cross(way, ups[at])), way, ups[at])
        rbox(strap, M.plus(path[at], ups[at], 0.0085), frame, (0.066, 0.034, 0.0125), 'metalDark')
        rbox(strap, M.plus(path[at], ups[at], 0.014), frame, (0.046, 0.017, 0.006), 'metalLight')
        straps.append(strap)
    return [m] + straps


def school():
    m = Mold(crease=44)
    taper = lambda p: (p[0] * (1 - 0.1 * rise(0.0, 0.2, p[1])), p[1], p[2] * (1 - 0.14 * rise(0.03, 0.2, p[1])) if p[2] < 0 else p[2])
    bag = Bag((0, 1.145, back - 0.084), (0.164, 0.2, 0.09), 2.8, 3.4, taper).build(m, 'backpack')
    bag.piping(m, 0.144, 0.0062, 'schoolLight')
    zipper(m, bag.front, arch(0.118, 0.155, 0.0), pull=4)
    pouch(m, bag.front, 0.106, 0.075, 0.038, 'schoolLight', 'backpackTrim', 0, -0.078, False, square=4, zip=True)
    face_spot = lambda u, v: (M.plus(*bag.front(u, v), 0.042), bag.front(u, v)[1])
    for x in (-0.03, 0.03): plate(m, face_spot, oval(0.0088, 0.012, 2, 12, x, -0.084), 0.0028, 'gearDarker', rings=0)
    smile = [face_spot(0.028 * math.sin(t), -0.098 - 0.02 * math.cos(t)) for t in [lerp(-1.25, 1.25, k / 8) for k in range(9)]]
    tube(m, [M.plus(p, n, 0.0012) for p, n in smile], 0.0034, 'gearDarker', 5)
    for x in (-0.054, 0.054): plate(m, face_spot, oval(0.0105, 0.0068, 2, 12, x, -0.102), 0.0024, 'mirror', rings=0)
    spot = lambda u, v: bag.front(u - 0.045, v + 0.075)
    plate(m, spot, K.star(0.0235, 0.5), 0.005, 'lace', rings=0)
    spot2 = lambda u, v: bag.front(u + 0.05, v + 0.052)
    plate(m, spot2, oval(0.0165, 0.0165, 2, 16), 0.005, 'mirror', rings=0)
    plate(m, spot2, oval(0.008, 0.008, 2, 12), 0.0068, 'lace', rings=0)
    handle(m, bag.at(0, pi / 2 - 0.35), 0.042, 0.036, 0.0088, 'schoolLight')
    for s in (-1, 1): plate(m, lambda u, v, s=s: bag.side(s, v, u), oval(0.058, 0.062, 5, 18, -0.002, -0.088), 0.018, 'backpackTrim', bevel=0.4, rings=1, sink=0.012)
    for x, tall, tone, tip in ((0.0, 0.16, 'schoolLight', 'gearDarker'), (-0.018, 0.142, 'red', 'gearDarker')):
        p, _ = bag.side(-1, -0.1, x)
        q = M.plus(p, (-0.009, 0, 0))
        revolve(m, q, (-0.1, 1, 0.08 * (1 if x else -1)), [(0.0078, 0), (0.0078, tall - 0.022), (0.0028, tall - 0.004, 'canvas'), (0.0012, tall, tip)], 6, tone)
    p, _ = bag.side(1, -0.14, 0.0)
    bottle(m, M.plus(p, (0.012, 0, 0)), 0.026, 0.13, 'mirror', 'lace')
    charm = M.plus(*bag.front(0.112, -0.03), 0.012)
    tube(m, spline([charm, M.plus(charm, (0.004, -0.018, -0.012)), M.plus(charm, (0.004, -0.036, -0.018))], 5), 0.0026, 'metalLight', 5)
    blob(m, M.plus(charm, (0.004, -0.053, -0.018)), (0.0165, 0.0155, 0.0135), 'wine', rings=6, sides=10)
    for s in (-1, 1): blob(m, M.plus(charm, (0.004 + s * 0.0115, -0.0405, -0.018)), (0.0068, 0.0068, 0.0055), 'wine', rings=5, sides=8)
    return [m]


def basket():
    m = Mold(crease=30)
    center = (0, 1.0, back - 0.106)
    sides, rows = (20, 7) if Mold.light else (40, 13)
    tall = 0.295

    def spot(a, h, lift=0.0):
        grow = lerp(0.84, 1.06, h) + 0.05 * math.sin(pi * h)
        x, z = 0.168 * grow * M.power(math.sin(a), 3.2), 0.099 * lerp(0.92, 1.04, h) * M.power(math.cos(a), 3.2)
        n = norm((M.power(math.sin(a), 1.5) / 1.0, -0.12, M.power(math.cos(a), 1.5)))
        return M.plus(M.plus(center, (x, h * tall, z)), n, lift)

    even = []
    raw = [spot(tau * k / 720, 0.5) for k in range(721)]
    lengths = [0.0]
    for p, q in zip(raw, raw[1:]): lengths.append(lengths[-1] + math.dist(p, q))
    k = 0
    for i in range(sides):
        goal = lengths[-1] * i / sides
        while lengths[k + 1] < goal: k += 1
        even.append(tau * (k + (goal - lengths[k]) / max(1e-9, lengths[k + 1] - lengths[k])) / 720)
    loops = []
    for r in range(rows + 1):
        loops.append([m.add(spot(even[i], r / rows, 0.0062 * (1 if (i + r) % 2 else -0.35))) for i in range(sides)])
    for r in range(rows):
        for i in range(sides):
            j = (i + 1) % sides
            quad = [loops[r][i], loops[r][j], loops[r + 1][j], loops[r + 1][i]]
            tone = 'wicker' if (i // 1 + r) % 2 else 'wickerDark'
            if r in ((2, 5) if Mold.light else (4, 9)): tone = 'straw' if (i + r) % 2 else 'wicker'
            m.face(quad, tone, M.minus(m.middle(quad), (0, m.middle(quad)[1], center[2])))
    m.face(loops[0], 'wickerDark', (0, -1, 0))
    for h, r, tone in ((0.0, 0.0105, 'wickerDark'), (1.0, 0.0135, 'wicker')):
        for phase in (0, pi):
            if Mold.light and phase: continue
            turns = 20 if Mold.light else 60
            path = [M.plus(spot(tau * k / turns, h), (0, 0.0055 * math.sin(tau * k / turns * 15 + phase), 0)) for k in range(turns)]
            path = [M.plus(p, norm((p[0], 0, p[2] - center[2])), 0.0055 * math.cos(tau * k / turns * 15 + phase)) for k, p in enumerate(path)]
            tube(m, path, r if Mold.light else r * 0.72, tone if phase else 'wickerDark', 5, True)
    cloth = Mold('corpo', 30)
    grid = []
    count = 18 if Mold.light else 36
    for r, (k, h) in enumerate(((1.105, -0.064), (1.12, -0.02), (1.085, 0.02), (0.93, 0.036), (0.7, 0.045), (0.4, 0.056), (0.14, 0.058))):
        ring = []
        for i in range(count):
            a = tau * i / count
            p = spot(a, 1.0)
            wave = 0.014 * math.sin(a * 6) * (1 if r == 0 else 0.4 if r == 1 else 0) + 0.006 * math.sin(a * 5 + r * 2) * (1 if r > 2 else 0)
            ring.append(cloth.add((p[0] * k, p[1] + h + wave, center[2] + (p[2] - center[2]) * k * (1.03 if r < 2 else 1))))
        grid.append(ring)
    for r in range(len(grid) - 1):
        for i in range(count):
            quad = [grid[r][i], grid[r][(i + 1) % count], grid[r + 1][(i + 1) % count], grid[r + 1][i]]
            cloth.face(quad, ('tie' if (i // (1 if Mold.light else 2) + r) % 2 else 'lace'), M.minus(cloth.middle(quad), (0, 1.22, center[2])))
    cloth.face(grid[-1], 'lace', (0, 1, 0))
    for x, z, lean, far in ((0.075, 0.012, 0.32, 0.17), (0.035, -0.028, 0.12, 0.15)):
        base = (x, 1.29, center[2] + z)
        way = norm((lean, 1, -0.12))
        path = [M.plus(base, way, far * t / 7) for t in range(8)]
        tube(m, path, [0.028 * (0.72 + 0.28 * math.sin(pi * min(1, t / 7 + 0.12))) if t < 7 else 0.013 for t in range(8)], 'canvas', 10)
        for t in (2.6, 3.9, 5.2):
            q = M.plus(base, way, far * t / 7)
            rbox(m, M.plus(q, (0, 0.002, -0.0262)), K.basis((0, 0.1, -1), norm((0.8, 1, 0))), (0.0075, 0.031, 0.006), 'fur')
    leaf = (-0.075, 1.3, center[2] - 0.01)
    for k, (dx, dz, h) in enumerate(((-0.034, 0, 0.1), (0.0, -0.022, 0.125), (0.03, 0.014, 0.09), (-0.012, 0.024, 0.115))):
        tip = M.plus(leaf, (dx, h, dz))
        tube(m, spline([leaf, mix(leaf, tip, 0.55), tip], 5), 0.0042, 'gearOlive', 5)
        blob(m, tip, (0.021, 0.029, 0.0125), 'gearOlive' if k % 2 else 'gearOliveDark', rings=5, sides=8)
    for s in (-1, 1):
        a = pi + s * 0.62
        path = [spot(a, h, 0.0085) for h in (0.98, 0.8, 0.6, 0.42)]
        ribbon(m, path, [(0, 0, -1)] * 4, 0.026, 0.0055, 'leather', sink=0.008, edge='leatherDark')
        buckle(m, M.plus(path[2], (0, 0, -1), 0.004), (0, 0, -1), 0.036, 'brass')
    return [m, cloth]


def satchel():
    m = Mold(crease=40)
    lean = math.radians(-9)
    home = (0.045, 0.935, back - 0.062)

    def tilt(p):
        x, y = p[0], p[1]
        return (x * math.cos(lean) - y * math.sin(lean), x * math.sin(lean) + y * math.cos(lean), p[2])
    bag = Bag(home, (0.158, 0.112, 0.052), 3.8, 4.4, tilt).build(m, 'leather', 24, 12)
    bag.piping(m, 0.146, 0.0052, 'leatherDark')
    bag.cover(m, 0.153, 0.42 * pi, 1.3 * pi, 0.0085, 'leather', 12, 16, 'leatherDark', 0.16)
    for s in (-1, 1):
        u = s * 0.078
        bag.belt(m, u, 0.62 * pi, 1.345 * pi, 0.021, 0.0048, 'leatherDark', 12, 0.0085)
        p, n = bag.front(u, -0.052)
        buckle(m, M.plus(p, n, 0.0115), n, 0.031, 'brass', 0.026)
    spot = lambda x, y: bag.front(x, y + 0.022)
    plate(m, spot, oval(0.0275, 0.0275, 2, 20), 0.0125, 'leatherDark', rings=0, sink=0.002)
    for k in range(4):
        a = pi / 2 + k * pi / 2
        r = 0.0215
        plate(m, spot, [(r * math.cos(a), r * math.sin(a)), (0.0065 * math.cos(a + pi / 4), 0.0065 * math.sin(a + pi / 4)), (0.0, 0.0), (0.0065 * math.cos(a - pi / 4), 0.0065 * math.sin(a - pi / 4))], 0.0148, 'brass', rings=0, sink=0.002)
    paper, n = bag.front(-0.1, 0.1)
    if Mold.ground: return [m]
    knots = [(-1.28, 1.346), (-0.8, 1.32), (-0.42, 1.245), (0.0, 1.135), (0.5, 1.035), (1.0, 0.96), (1.5, 0.915), (2.1, 0.93), (2.6, 1.0), (3.1, 1.1), (3.55, 1.21), (3.95, 1.3), (4.4, 1.345), (-1.28 + tau, 1.346)]
    straps = []
    for name, lift in (('alca', 0.0115), ('alca_colete', 0.0355)):
        strap, path, ups = sling(knots, lift, 0.03, 0.0072, 'leather', 'leatherDark', name)
        at = 13
        way = norm(M.minus(path[at + 1], path[at - 1]))
        frame = (norm(M.cross(way, ups[at])), way, ups[at])
        rbox(strap, M.plus(path[at], ups[at], 0.007), frame, (0.042, 0.03, 0.0095), 'brass')
        rbox(strap, M.plus(path[at], ups[at], 0.011), frame, (0.024, 0.016, 0.006), 'leatherDark')
        straps.append(strap)
    return [m] + straps
