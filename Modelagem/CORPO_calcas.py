import math
import numpy as np
from CORPO_corte import *

ground = 0.7
knee = ground - 0.43


class Flank:
    def __init__(self, torso, tube_):
        self.torso, self.tube, self.side = torso, tube_, tube_.limb.side

    def point(self, shift, y, extra=0.0):
        high = max(0.745, y)
        theta = theta_of(high, arc_of(high, math.pi / 2) + shift)
        a = self.torso.point(self.side * theta, high, extra)
        s = max(0.0, ground - y)
        b = self.tube.point(math.pi / 2 + shift / (self.tube.limb.radius(s) + 0.012), s, extra)
        return lerp(b, a, smooth(0.665, 0.745, y)) if y < 0.745 else a

    def skin(self, shift, y):
        if y >= 0.745: return self.torso.skin(self.side * math.pi / 2, y)
        return mix(self.tube.skin(0, max(0.0, ground - y)), self.torso.skin(self.side * math.pi / 2, 0.745), smooth(0.665, 0.745, y))

    def normal(self, shift, y):
        n = unit(np.cross(self.point(shift + 0.006, y) - self.point(shift - 0.006, y), self.point(shift, y + 0.006) - self.point(shift, y - 0.006)))
        return n if n[0] * self.side > 0 else -n


hidden = False


class Bottom:
    def __init__(self, grow, waist=0.968, end=None, slot='pants', leg_grow=None, step=0.036, dense=(), sides=20, mapped=False, cols=32, leg_slot=None):
        self.c = Cloth()
        self.t = Torso((lambda a, y: lerp(grow(a, y), 0.0045, smooth(0.88, 0.925, y))) if hidden else grow)
        self.mapped = mapped
        c = self.c
        thetas = [k * tau / cols for k in range(cols)]
        self.thetas = thetas
        levels = [0.745, 0.785, 0.825, 0.865, 0.905, 0.94, waist]
        self.ids = shell(c, self.t, thetas, levels, 1001 if mapped else slot, True)
        if mapped:
            for row, y in zip(self.ids, levels):
                for i, theta in zip(row, thetas): map_torso(c, i, theta, y)
        self.legs = []
        half = cols // 2
        bridge = 4
        for side in (1, -1):
            limb = Limb(side, 'leg')
            tube_ = Tube(limb, leg_grow)
            self.legs.append(tube_)
            ring = self.ids[0]
            loop = [ring[i] if side > 0 else ring[-i % cols] for i in range(half + 1)]
            strip = []
            for i in range(bridge):
                f = (i + 1) / (bridge + 1)
                z = lerp(c.p[ring[half]][2], c.p[ring[0]][2], f)
                y = 0.745 - 0.046 * math.sin(math.pi * f) ** 0.6
                strip.append(c.add(V(0, y, z), mix({HIPS: 1.0}, {bone('thigh', 1): 0.5, bone('thigh', -1): 0.5}, 0.4)))
            loop += strip
            count = len(loop)
            angles = []
            for i, index in enumerate(loop):
                p = c.p[index]
                angles.append(math.atan2((p[0] * side - 0.122), p[2]))
            fixed = [angles[0]]
            for a in angles[1:]:
                while a < fixed[-1] - 0.01: a += tau
                fixed.append(a)
            self.count = count
            targets = self.even_angles(fixed)
            rows = [0.02] + rows_between(0.05, end, step, dense)
            points, skins = [], []
            for s in rows:
                blend = smooth(0.0, 0.16, s)
                use = [lerp(a, b, blend) for a, b in zip(fixed, targets)]
                points.append([tube_.point(a, s) for a in use])
                skins.append([tube_.skin(a, s) for a in use])
            lower = [[c.add(p, w) for p, w in zip(row, line_)] for row, line_ in zip(points, skins)]
            if mapped:
                put = map_limb(limb)
                for i, index in enumerate(loop): put(c, index, fixed[i], ground - c.p[index][1])
                for row, s in zip(lower, rows):
                    blend = smooth(0.0, 0.16, s)
                    for i, index in enumerate(row): put(c, index, lerp(fixed[i], targets[i], blend), s)
            tone = (1004 if side > 0 else 1005) if mapped else (leg_slot or slot)
            center = lambda p: p - V(limb.frame(max(0.0, ground - p[1]))[0][0] * side, p[1], 0)
            c.weave([loop] + lower, tone, True, center)
            inner = [c.add(lerp(c.p[i], V(limb.frame(end)[0][0] * side, c.p[i][1] + 0.004, 0), 0.13), c.w[i]) for i in lower[-1]]
            c.weave([lower[-1], inner], 'pantsDark', True, V(0, -1, 0))
            self.angles = targets

    @staticmethod
    def even_angles(angles): return [angles[0] + i * tau / len(angles) for i in range(len(angles))]

    def each(self, func):
        for tube_ in self.legs: func(tube_, tube_.limb.side)

    def ring(self, sides=16): return [k * tau / sides for k in range(sides)]

    def waist(self, low, high, height, slot, ribs=0.0, cols=40):
        if hidden: return
        band(self.c, Torso(lambda a, y: self.t.grow(a, y)), even(0.95, cols), low, high, height, slot, ribs=ribs, inner=-0.012, soft=0.003)

    def belt(self, slot='leather', low=0.93, high=0.962, buckle='brass', loops='pantsTrim', height=0.0055):
        if hidden: return
        self.waist(low, high, height, slot)
        middle = (low + high) / 2
        tall = (high - low) / 2
        if buckle:
            pad(self.c, self.t, 0, middle, 0.023, tall * 1.3, height + 0.0065, buckle, sq=5)
            pad(self.c, self.t, 0, middle, 0.0135, tall * 0.68, height + 0.0078, slot, sq=5)
        if loops:
            for theta in (0.42, 1.15, 2.1, math.pi, -0.42, -1.15, -2.1): pad(self.c, self.t, theta, middle, 0.0055, tall * 1.45, height + 0.0035, loops, sq=6, sides=8)

    def fly(self, slot, low=0.80, high=0.925):
        if hidden: return
        path = [(theta_of(max(0.75, y), 0.021 * smooth(low, low + 0.045, y) ** 0.6), y) for y in spread(low, high, 7)]
        seam(self.c, self.t, path, 0.0021, 0.0018, slot)
        seam(self.c, self.t, [(0.0, y) for y in spread(0.76, high, 6)], 0.0026, 0.002, 'pantsTrim')

    def front_pockets(self, slot, wide=0.085):
        for side in (-1, 1):
            path = []
            for f in spread(0, 1, 8):
                x = lerp(0.112, 0.112 + wide, f)
                y = lerp(0.926, 0.862, 1 - math.sqrt(max(0.0, 1 - f * f)))
                path.append((theta_of(y, side * x), y))
            seam(self.c, self.t, path, 0.0026, 0.0024, slot)

    def back_pockets(self, slot, line_=None, y=0.852, flap=None):
        for side in (-1, 1):
            theta = math.pi - side * 0.6
            pocket(self.c, self.t, theta, y, 0.043, 0.04, 0.0036, slot, flap, 'pantsDark' if flap else None)
            if line_: seam(self.c, self.t, [self.t.locate(theta, y, x, 0.012 - 0.012 * abs(math.sin(x * 78))) for x in spread(-0.036, 0.036, 9)], 0.0018, 0.0052, line_)

    def side_seam(self, slot, end, angle=math.pi / 2, width=0.0024, height=0.0022):
        self.stripe(slot, end, width, height)

    def stripe(self, slot, end, width, height, shift=0.0, square=False, top=0.926):
        if hidden: top = 0.89
        def draw(tube_, side):
            path = [(shift, y) for y in spread(top, 0.62, 9)[:-1] + spread(0.62, ground - end, max(3, int((end - 0.08) / 0.035)))]
            seam(self.c, Flank(self.t, tube_), path, width, height, slot, square)
        self.each(draw)


def leg_folds(marks): return crumple(marks)


def jeans():
    end = ground - 0.082
    marks = crumple([(knee - 0.05, math.pi, 0.012, 0.007), (knee - 0.012, math.pi, 0.012, 0.009), (knee + 0.03, math.pi, 0.012, 0.007), (end - 0.085, 0.3, 0.012, 0.008), (end - 0.055, 2.6, 0.011, 0.008), (0.07, 0.2, 0.014, 0.005)])

    def leg(a, s): return 0.0095 + 0.014 * smooth(knee, end, s) + marks(a, s)

    b = Bottom(lambda a, y: 0.0085, end=end, leg_grow=leg, step=0.05, dense=((knee - 0.08, knee + 0.06, 0.02), (end - 0.11, end, 0.0175)))
    b.belt('leather')
    b.fly('stitching')
    b.front_pockets('stitching')
    b.back_pockets('pants', 'stitching')
    b.side_seam('stitching', end - 0.04)
    b.each(lambda tube_, side: band(b.c, tube_, b.ring(), end + 0.004, end - 0.036, 0.0055, 'pantsTrim', inner=-0.01, soft=0.004))
    return b.c, 0


def bermuda():
    end = 0.215

    def leg(a, s): return 0.0115 + 0.018 * smooth(0.02, end, s) + 0.005 * math.cos(3 * a + 0.6) * smooth(0.08, end, s)

    b = Bottom(lambda a, y: 0.0095 + 0.003 * math.cos(16 * a) * smooth(0.88, 0.94, y), end=end, leg_grow=leg, step=0.034)
    b.waist(0.932, 0.966, 0.005, 'pantsTrim', ribs=0.0018, cols=48)
    for side in () if hidden else (-1, 1):
        path = [b.t.point(side * lerp(0.02, 0.16, f), lerp(0.944, 0.862, f), 0.009 + (0.004 if f < 0.3 else 0)) for f in spread(0, 1, 5)]
        tube(b.c, path, [0.0038] * 5, 'lace', b.t.skin(0, 0.9), 6)
    if not hidden: pad(b.c, b.t, 0, 0.944, 0.009, 0.007, 0.0125, 'lace', sq=2.4, sides=8)
    b.stripe('plainShirt', end - 0.004, 0.0115, 0.0026, 0.0, True, 0.93)
    b.front_pockets('pantsDark', 0.07)
    b.back_pockets('pants')
    b.each(lambda tube_, side: ring_seam(b.c, tube_, b.ring(), end - 0.018, 0.0024, 0.002, 'pantsTrim'))
    return b.c, 1


def cargo_pocket(c, tube_, s, wide=0.055, tall=0.06, depth=0.013, slot='pants', flap='pantsTrim', angle=math.pi / 2, stud='pantsDark'):
    pocket(c, tube_, angle, s, wide, tall, depth, slot, flap, None, bulge=0.002)
    for x in (-wide * 0.55, wide * 0.55):
        u, v = tube_.locate(angle, s, x, tall * 0.55)
        pad(c, tube_, u, v, 0.006, 0.006, depth + 0.0078, stud, sq=2, sides=8, bevel=0.7, sink=-depth)
    seam(c, tube_, [tube_.locate(angle, s, 0, y) for y in spread(-tall * 0.86, tall * 0.3, 4)], 0.003, depth + 0.0036, flap)


def cargo():
    end = ground - 0.175
    marks = crumple([(knee - 0.05, math.pi, 0.012, 0.007), (knee - 0.01, math.pi, 0.012, 0.009), (knee + 0.035, math.pi, 0.012, 0.007), (end - 0.07, 0.4, 0.013, 0.009), (end - 0.035, 2.7, 0.012, 0.009)])

    def leg(a, s): return 0.0125 + 0.012 * smooth(knee - 0.05, end - 0.06, s) - 0.008 * smooth(end - 0.03, end, s) + marks(a, s)

    b = Bottom(lambda a, y: 0.0105, end=end, leg_grow=leg, step=0.05, dense=((knee - 0.08, knee + 0.07, 0.02), (end - 0.1, end, 0.0175)))
    b.belt('canvas', buckle='metalLight')
    b.fly('pantsTrim')
    b.front_pockets('pantsTrim')
    b.back_pockets('pants', flap='pantsTrim')
    b.each(lambda tube_, side: cargo_pocket(b.c, tube_, 0.135))
    b.each(lambda tube_, side: (seam(b.c, tube_, [(a, knee - 0.062) for a in spread(-1.3, 1.3, 9)], 0.0026, 0.0024, 'pantsTrim'), seam(b.c, tube_, [(a, knee + 0.058) for a in spread(-1.3, 1.3, 9)], 0.0026, 0.0024, 'pantsTrim')))
    return b.c, 2


def combate():
    end = ground - 0.175
    marks = crumple([(knee - 0.055, math.pi, 0.012, 0.008), (knee - 0.012, math.pi, 0.012, 0.009), (knee + 0.035, math.pi, 0.012, 0.008), (end - 0.065, 0.4, 0.013, 0.008), (end - 0.032, 2.7, 0.012, 0.008), (0.08, 0.2, 0.014, 0.005)])

    def leg(a, s): return 0.0125 + 0.009 * smooth(knee, end - 0.05, s) - 0.007 * smooth(end - 0.03, end, s) + marks(a, s)

    b = Bottom(lambda a, y: 0.0105, end=end, leg_grow=leg, step=0.05, dense=((knee - 0.08, knee + 0.07, 0.02), (end - 0.1, end, 0.0175)), mapped=True)
    b.belt('combatDark', 0.926, 0.964, buckle='combatPlate', loops='combatPlate', height=0.007)
    b.fly('pantsDark')
    c = b.c

    def guard(tube_, side):
        smoothed = Tube(tube_.limb, lambda a, s: 0.013)
        pad(c, smoothed, 0.0, knee, 0.066, 0.076, 0.019, 'combatDark', sq=3.2, sides=16)
        pad(c, smoothed, 0.0, knee, 0.05, 0.058, 0.0295, 'combatPlate', sq=3, sides=16, dome=0.004)
        for y in (0.026, -0.026): seam(c, smoothed, [smoothed.locate(0.0, knee, x, y) for x in spread(-0.034, 0.034, 5)], 0.0034, 0.033, 'combatDark')
        for y in (0.046, -0.046): band(c, smoothed, b.ring(16), knee - y + 0.0095, knee - y - 0.0095, 0.0075, 'combatDark', inner=-0.01)

    b.each(guard)
    left = b.legs[1]
    cargo_pocket(c, left, 0.13, 0.052, 0.054, 0.012, 'pantsTrim', 'pantsDark', stud='combatDark')
    right = b.legs[0]
    for s in (0.09, 0.165): band(c, right, b.ring(16), s + 0.009, s - 0.009, 0.0065, 'combatDark', inner=-0.01)
    pad(c, right, math.pi / 2, 0.128, 0.046, 0.07, 0.014, 'combatDark', sq=5)
    pocket(c, right, math.pi / 2 + 0.05, 0.142, 0.032, 0.047, 0.032, 'combatPlate', 'combatDark', 'metalDark')
    seam(c, b.t, [(math.pi / 2, y) for y in spread(0.62, 0.93, 6)], 0.011, 0.0075, 'combatDark', True)
    b.back_pockets('pantsTrim', flap='pantsDark')
    return c, 3


def larga():
    end = ground - 0.112
    marks = crumple([(knee - 0.07, 2.6, 0.015, 0.011), (knee - 0.015, 0.4, 0.015, 0.011), (knee + 0.05, 2.9, 0.015, 0.012), (end - 0.1, 0.5, 0.015, 0.011), (end - 0.055, 3.2, 0.014, 0.011), (0.09, 0.2, 0.016, 0.007)])

    def leg(a, s): return 0.0165 + 0.0185 * smooth(0.02, knee, s) + 0.012 * smooth(knee, end - 0.08, s) - 0.032 * smooth(end - 0.05, end, s) + marks(a, s)

    b = Bottom(lambda a, y: 0.0135 + 0.003 * math.cos(12 * a) * smooth(0.87, 0.93, y), end=end, leg_grow=leg, step=0.036, dense=((knee - 0.1, knee + 0.09, 0.018), (end - 0.13, end, 0.016)))
    c = b.c
    b.belt('strapWeb', 0.93, 0.964, buckle='metalDark', loops='pantsDark')
    b.fly('pantsTrim')
    b.front_pockets('stitching', 0.08)
    b.back_pockets('pantsTrim', flap='pantsDark')

    def bags(tube_, side):
        cargo_pocket(c, tube_, 0.13, 0.058, 0.06, 0.018, 'pantsTrim', 'pantsDark', stud='brass')
        pocket(c, tube_, 0.35, 0.2, 0.034, 0.036, 0.009, 'pantsTrim', 'pantsDark', 'brass')
        pocket(c, tube_, math.pi / 2 + 0.1, knee + 0.105, 0.042, 0.042, 0.012, 'pantsTrim', 'pantsDark', 'brass')
        band(c, Tube(tube_.limb, lambda a, s: 0.005), b.ring(16), end + 0.018, end - 0.012, 0.008, 'pantsDark', ribs=0.0016, inner=-0.006)

    b.each(bags)
    right = b.legs[0]
    u, v = right.locate(math.pi / 2, 0.13, 0.02, 0.055)
    p, n, up, across = frame_at(right, u, v)
    skin = right.skin(u, v)
    tube(c, [p + n * 0.012 - up * 0.02, p + n * 0.013 + up * 0.055], [0.0052, 0.0052], 'metalLight', skin, 6)
    tube(c, [p + n * 0.013 + up * 0.052, p + n * 0.013 + up * 0.066 + across * 0.006, p + n * 0.013 + up * 0.07 + across * 0.02], [0.0052, 0.005, 0.004], 'metalLight', skin, 6)
    u2, v2 = right.locate(math.pi / 2, 0.13, -0.022, 0.05)
    p, n, up, across = frame_at(right, u2, v2)
    tube(c, [p + n * 0.013 - up * 0.01, p + n * 0.014 + up * 0.04], [0.0085, 0.0085], 'red', skin, 7)
    if hidden: return c, 4
    path = [b.t.point(lerp(0.5, 1.35, f), 0.925 - 0.085 * math.sin(f * math.pi), 0.0125) for f in spread(0, 1, 13)]
    chain(c, path, 'metalLight', b.t.skin(0.9, 0.86), 0.0042)
    return c, 4


def social():
    end = ground - 0.072
    marks = crumple([(knee - 0.02, math.pi, 0.013, 0.005), (knee + 0.025, math.pi, 0.013, 0.004), (end - 0.045, 0.2, 0.012, 0.006)])

    def leg(a, s):
        crease = 0.0075 * (bell(wrap(a), 0.0, 0.16) + bell(abs(wrap(a)), math.pi, 0.16)) * smooth(0.03, 0.12, s)
        return 0.0095 + 0.0115 * smooth(knee, end, s) + crease + marks(a, s)

    b = Bottom(lambda a, y: 0.0085 + 0.004 * (bell(abs(wrap(a)), 0.55, 0.06)) * smooth(0.93, 0.9, y), end=end, leg_grow=leg, step=0.045, dense=((knee - 0.05, knee + 0.05, 0.018), (end - 0.08, end, 0.016)))
    b.belt('black', 0.934, 0.962, buckle='metalLight', loops='pantsTrim', height=0.004)
    b.fly('pantsTrim')
    for side in (-1, 1):
        seam(b.c, b.t, [(theta_of(y, side * lerp(0.135, 0.178, f)), y) for f, y in zip(spread(0, 1, 5), spread(0.925, 0.845, 5))], 0.0026, 0.0026, 'pantsDark')
        pad(b.c, b.t, math.pi - side * 0.6, 0.872, 0.04, 0.0055, 0.0036, 'pantsDark', sq=6)
        button(b.c, b.t, math.pi - side * 0.6, 0.86, 0.0055, 'pantsDark', 0.004)
    b.side_seam('pantsTrim', end - 0.01)
    return b.c, 5


def macacao():
    end = ground - 0.172
    marks = crumple([(knee - 0.055, math.pi, 0.013, 0.008), (knee - 0.01, math.pi, 0.012, 0.009), (knee + 0.04, math.pi, 0.013, 0.008), (end - 0.07, 0.4, 0.013, 0.009), (end - 0.035, 2.7, 0.012, 0.009)])

    def leg(a, s): return 0.0135 + 0.013 * smooth(knee - 0.05, end - 0.06, s) - 0.008 * smooth(end - 0.03, end, s) + marks(a, s)

    b = Bottom(lambda a, y: 0.0115, end=end, leg_grow=leg, step=0.05, dense=((knee - 0.08, knee + 0.07, 0.02), (end - 0.1, end, 0.018)))
    c = b.c
    b.waist(0.918, 0.964, 0.0095, 'pantsTrim')
    if not hidden: pad(c, b.t, 0, 0.941, 0.017, 0.015, 0.0125, 'brass', sq=5)
    seam(c, b.t, [(0.0, y) for y in spread(0.79, 0.86 if hidden else 0.92, 7)], 0.0036, 0.004, 'brass', True)
    b.front_pockets('pantsDark', 0.08)
    b.back_pockets('pants', flap='pantsTrim')

    def knees(tube_, side):
        pad(c, tube_, 0.0, knee, 0.058, 0.07, 0.0042, 'pantsTrim', sq=5)
        ring = [tube_.locate(0.0, knee, x, y) for x, y in ((-0.049, -0.06), (-0.049, 0.06), (0.049, 0.06), (0.049, -0.06), (-0.049, -0.06))]
        for a, d in zip(ring, ring[1:]): seam(c, tube_, [(lerp(a[0], d[0], f), lerp(a[1], d[1], f)) for f in spread(0, 1, 5)], 0.0018, 0.006, 'stitching')

    b.each(knees)
    right, left = b.legs
    pocket(c, right, math.pi / 2, 0.15, 0.034, 0.058, 0.0065, 'pantsTrim')
    p, n, up, across = frame_at(right, *right.locate(math.pi / 2, 0.15, 0.004, 0.05))
    skin = right.skin(0, 0.12)
    turn = np.array([across, up, n])
    tube(c, [p + n * 0.011 - up * 0.03, p + n * 0.012 + up * 0.03], [0.0062, 0.0062], 'metalLight', skin, 6)
    for x in (-0.0095, 0.0095): box(c, p + n * 0.0125 + up * 0.043 + across * x, (0.0052, 0.0135, 0.0046), 'metalLight', skin, turn, sq=3, sides=8)
    box(c, p + n * 0.0125 + up * 0.032, (0.0135, 0.0062, 0.0046), 'metalLight', skin, turn, sq=3, sides=8)
    seam(c, left, [left.locate(math.pi / 2, 0.13, 0, y) for y in spread(-0.03, 0.03, 5)], 0.0065, 0.013, 'leather', True)
    theta = math.pi - 0.6
    rag = []
    for i, y in enumerate((0.896, 0.86, 0.82, 0.785)):
        rag.append([b.t.point(theta_of(max(0.75, y), arc_of(0.85, theta) + x * (1 + 0.12 * i)), y, 0.012 + 0.005 * math.cos(k * 2.2 + i)) for k, x in enumerate(spread(-0.03, 0.03, 6))])
    skins = [[b.t.skin(theta, 0.85)] * 6 for _ in rag]
    c.grid(rag, skins, 'red', False, V(0, 0, -1))
    c.grid(rag, skins, 'red', False, V(0, 0, 1))
    return c, 6


def moletom():
    end = ground - 0.108
    marks = crumple([(knee - 0.06, math.pi, 0.014, 0.008), (knee - 0.01, math.pi, 0.013, 0.009), (knee + 0.045, math.pi, 0.014, 0.009), (end - 0.085, 0.4, 0.014, 0.01), (end - 0.045, 2.8, 0.013, 0.01)])

    def leg(a, s): return 0.0135 + 0.012 * smooth(0.03, knee, s) + 0.007 * smooth(knee, end - 0.07, s) - 0.021 * smooth(end - 0.04, end, s) + marks(a, s)

    b = Bottom(lambda a, y: 0.0115 + 0.0032 * math.cos(16 * a) * smooth(0.87, 0.93, y), end=end, leg_grow=leg, step=0.038, dense=((knee - 0.09, knee + 0.08, 0.02), (end - 0.12, end, 0.018)))
    c = b.c
    b.waist(0.926, 0.966, 0.006, 'pantsTrim', ribs=0.002, cols=48)
    for side in () if hidden else (-1, 1):
        path = [b.t.point(side * lerp(0.03, 0.12, f), lerp(0.944, 0.84 if side > 0 else 0.856, f), 0.01 + (0.004 if f < 0.3 else 0)) for f in spread(0, 1, 5)]
        tube(c, path, [0.0042] * 5, 'lace', b.t.skin(0, 0.9), 6)
        tube(c, [path[-1], path[-1] - V(0, 0.013, 0)], [0.0054, 0.0052], 'metalLight', b.t.skin(0, 0.86), 6)
    for shift in (-0.018, 0.018): b.stripe('plainShirt', end - 0.02, 0.0062, 0.0026, shift, True)
    b.front_pockets('pantsTrim', 0.075)
    b.back_pockets('pants')
    b.each(lambda tube_, side: band(c, Tube(tube_.limb, lambda a, s: 0.005), b.ring(16), end + 0.024, end - 0.012, 0.0075, 'pantsTrim', ribs=0.0018, inner=-0.006))
    return c, 0


def kilt():
    c = Cloth()
    low = 0.505
    cols = 72

    def spread_at(theta, y):
        a = abs(wrap(theta))
        fold = ((wrap(theta) + math.pi) / tau * 24) % 1.0
        pleat = (fold - 0.5) * 0.016 * smooth(0.94, 0.72, y) * smooth(0.55, 0.9, a)
        return 0.0105 + 0.05 * smooth(0.9, low, y) + pleat

    t = Torso((lambda a, y: lerp(spread_at(a, y), 0.0045, smooth(0.87, 0.925, y))) if hidden else spread_at)
    levels = [low, 0.56, 0.62, 0.68, 0.745, 0.8, 0.86, 0.92, 0.966]
    thetas = [k * tau / cols for k in range(cols)]
    points = [[t.point(a, y) for a in thetas] for y in levels]
    skins = [[skirt_skin(V(around(max(0.745, y), a)[0], y, around(max(0.745, y), a)[2])) for a in thetas] for y in levels]
    ids = [[c.add(p, w) for p, w in zip(row, line_)] for row, line_ in zip(points, skins)]
    half = cols // 2
    for r, y in enumerate(levels):
        for k, theta in enumerate(thetas):
            w = wrap(theta)
            along = 0.2 + (y - low)
            if k <= half: c.map(ids[r][k], 4, (k / half) - 0.5, 0.525 + (y - low) * 0.5)
            if k >= half or k == 0: c.map(ids[r][k], 5, ((k or cols) - cols) / half + 0.5 if k else 0.5, 0.525 + (y - low) * 0.5)
    c.weave(ids, lambda r, k: 1004 if k < half else 1005, True, lambda p: V(p[0], 0, p[2]))
    hem(c, ids[0], 0.012, 'pantsDark', True, 0.004)
    lining = [[c.add(c.p[i] - unit(V(c.p[i][0], 0, c.p[i][2])) * 0.007, c.w[i]) for i in ids[r]] for r in (0, 2, 4)]
    c.weave(lining, 'pantsDark', True, lambda p: V(-p[0], 0, -p[2]))
    smooth_t = Torso(lambda a, y: lerp(0.0105 + 0.05 * smooth(0.9, low, y), 0.0045, smooth(0.87, 0.925, y) if hidden else 0.0))
    seam(c, smooth_t, [(theta_of(max(0.75, y), 0.115), y) for y in spread(low + 0.004, 0.87 if hidden else 0.92, 9)], 0.0045, 0.005, 'pantsDark')
    for y in spread(low + 0.02, 0.6, 4): pad(c, smooth_t, theta_of(0.75, 0.128), y, 0.01, 0.0055, 0.003, 'pantsDark', sq=6, sides=8)
    b = Bottom.__new__(Bottom)
    b.c, b.t = c, smooth_t
    b.belt('leatherDark', 0.922, 0.962, buckle='metalLight', loops=None, height=0.006)
    pad(c, smooth_t, 0.0, 0.815, 0.05, 0.05, 0.018, 'furDark', sq=2.8, sides=16, dome=0.003)
    pad(c, smooth_t, 0.0, 0.845, 0.052, 0.024, 0.0235, 'leather', sq=3.2, sides=14)
    button(c, smooth_t, 0.0, 0.835, 0.008, 'metalLight', 0.027)
    for x in (-0.022, 0.0, 0.022):
        p = smooth_t.point(theta_of(0.79, x), 0.79, 0.019)
        tube(c, [p, p - V(0, 0.034, -0.002)], [0.0052, 0.0082], 'paper', smooth_t.skin(0, 0.8), 6)
    for side in () if hidden else (-1, 1): seam(c, smooth_t, [(side * lerp(0.2, 1.35, f), lerp(0.845, 0.925, f)) for f in spread(0, 1, 9)], 0.0036, 0.006, 'leatherDark')
    for side in (-1, 1):
        limb = Limb(side, 'leg')
        sock = Tube(limb, lambda a, s: lerp(0.0065, 0.0025, smooth(ground - 0.2, ground - 0.135, s)))
        ring = [k * tau / 16 for k in range(16)]
        rows = [knee + 0.075, knee + 0.12, knee + 0.18, ground - 0.2, ground - 0.165, ground - 0.135, ground - 0.1]
        shell_ids = c.grid([[sock.point(a, s) for a in ring] for s in rows], [[sock.skin(a, s) for a in ring] for s in rows], 'fleece', True, lambda p, x=limb: p - V(0.1355 * x.side, p[1], 0))
        band(c, sock, ring, knee + 0.105, knee + 0.066, 0.008, 'fleece', inner=-0.008, soft=0.004)
        pad(c, sock, math.pi / 2, knee + 0.122, 0.0085, 0.02, 0.009, 'red', sq=4, sides=8)
    return c, 7


pieces = {'calca_jeans': jeans, 'bermuda': bermuda, 'calca_cargo': cargo, 'calca_combate': combate, 'calca_larga': larga, 'calca_social': social, 'calca_macacao': macacao, 'calca_moletom': moletom, 'kilt': kilt}


def build(name, covered=False):
    global hidden
    hidden = covered
    try: return pieces[name]()
    finally: hidden = False
