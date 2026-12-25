import math
import numpy as np
from CORPO_corte import *

elbow_way = unit(V(0.16, -0.26, -1.0))
wrist = V(0.006, -0.008, -0.036)
marks = [0.012, 0.04, 0.085, 0.16, 0.27, 0.38, 0.44]
sizes = [(0.0291, 0.0281), (0.0297, 0.0282), (0.034, 0.031), (0.0365, 0.034), (0.0385, 0.036), (0.04, 0.0375), (0.0385, 0.036)]
shrink = 0.514
last = 0.45


class Forearm:
    def __init__(self, grow): self.grower = grow

    def frame(self, d):
        side = float(np.interp(d, marks, [s[0] for s in sizes]))
        front_ = float(np.interp(d, marks, [s[1] for s in sizes]))
        axis = -elbow_way
        up = unit(V(0, 1, 0) - axis * axis[1])
        return wrist + elbow_way * d, up, np.cross(axis, up), side, front_

    def point(self, angle, d, extra=0.0):
        c, up, across, side, front_ = self.frame(d)
        g = self.grower(angle, d) + extra
        return c + up * ((front_ + g) * sup(math.cos(angle), 2.3)) + across * ((side + g) * sup(math.sin(angle), 2.3))

    def skin(self, angle, d): return {0: 1.0}

    def normal(self, angle, d):
        n = unit(np.cross(self.point(angle + 0.06, d) - self.point(angle - 0.06, d), self.point(angle, d + 0.004) - self.point(angle, d - 0.004)))
        return n if n @ (self.point(angle, d) - self.frame(d)[0]) > 0 else -n

    def locate(self, angle, d, du, dv): return angle + du / 0.045, d + dv


ring = [k * tau / 18 for k in range(18)]


def wrap_band(c, surface, a, b, height, slot, ribs=0.0, inner=-0.01):
    sides = 24 if ribs else 18
    angles = [k * tau / sides for k in range(sides)]
    profile = [(a, inner), (a, height * 0.7), (lerp(a, b, 0.2), height), (lerp(a, b, 0.8), height), (b, height * 0.7), (b, inner)]
    ids = [[c.add(surface.point(q, d, g - (ribs if k % 2 and g > 0 else 0)), {0: 1.0}) for k, q in enumerate(angles)] for d, g in profile]
    c.weave(ids[1:5], slot, True, lambda p: p - (wrist + elbow_way * ((p - wrist) @ elbow_way)))
    c.weave(ids[:2], slot, True, -elbow_way)
    c.weave(ids[4:], slot, True, elbow_way)


def sleeve(grow, start, slot='shirt', mapped=False, rows=None):
    c = Cloth()
    surface = Forearm(grow)
    levels = rows or [start] + rows_between(start + 0.014, last, 0.03, ((0.27, 0.41, 0.016),))
    ids = [[c.add(surface.point(a, d), {0: 1.0}) for a in ring] for d in levels]
    away = lambda p: p - (wrist + elbow_way * ((p - wrist) @ elbow_way))
    if mapped:
        outer = V(0, 1, 0)
        across = np.cross(elbow_way, outer)
        for row, d in zip(ids, levels):
            center = sum(c.p[i] for i in row) / len(row)
            for i in row:
                e = c.p[i] - center
                c.map(i, 8, math.atan2(float(e @ across), float(e @ outer)) / tau, d / shrink)
    c.weave(ids, 1012 if mapped else slot, True, away)
    inner = [c.add(lerp(c.p[i], surface.frame(start)[0], 0.16) + elbow_way * 0.004, {0: 1.0}) for i in ids[0]]
    c.weave([ids[0], inner], 'shirtDark', True, -elbow_way)
    c.cap(ids[-1], wrist + elbow_way * (last + 0.012), 'shirtDark', elbow_way)
    return c, surface


def wrinkles(marks_):
    def at(angle, d): return sum(h * bell(d + 0.008 * math.sin(angle + k), at_, w) * (0.35 + 0.65 * max(0.0, math.cos(angle - k))) for at_, w, h, k in marks_)
    return at


def ribbed(cuff, extra=0.0):
    folds = wrinkles([(0.105, 0.012, 0.0055, 1.0), (0.14, 0.012, 0.005, 4.0), (0.3, 0.013, 0.006, 0.5), (0.35, 0.013, 0.006, 3.2)])
    c, s = sleeve(lambda a, d: 0.0035 + 0.0105 * smooth(0.066, 0.1, d) + extra + folds(a, d), 0.066)
    wrap_band(c, Forearm(lambda a, d: 0.0015), 0.034, 0.074, 0.0065, cuff, 0.0014)
    return c


def jaqueta(): return ribbed('shirtDark')
def moletom(): return ribbed('shirtTrim', 0.0012)


def combate():
    folds = wrinkles([(0.12, 0.012, 0.004, 1.0), (0.3, 0.013, 0.005, 0.5), (0.35, 0.013, 0.005, 3.2)])
    c, s = sleeve(lambda a, d: 0.0055 + folds(a, d), 0.06, mapped=True)
    wrap_band(c, s, 0.042, 0.074, 0.0035, 'combatDark')
    pad(c, s, 0.5, 0.058, 0.012, 0.009, 0.0062, 'combatPlate', sq=5, sides=10)
    return c


def casaco():
    folds = wrinkles([(0.16, 0.013, 0.004, 1.0), (0.3, 0.013, 0.006, 0.5), (0.35, 0.013, 0.006, 3.2)])
    c, s = sleeve(lambda a, d: 0.0125 + folds(a, d), 0.05)
    wrap_band(c, s, 0.046, 0.105, 0.0045, 'shirtTrim')
    for d in (0.062, 0.08): button(c, s, 0.75, d, 0.0052, 'brass', 0.0075)
    return c


def xadrez():
    folds = wrinkles([(0.12, 0.012, 0.005, 1.0), (0.16, 0.012, 0.004, 4.0), (0.3, 0.013, 0.006, 0.5), (0.35, 0.013, 0.006, 3.2)])
    c, s = sleeve(lambda a, d: 0.006 + 0.004 * smooth(0.08, 0.12, d) + folds(a, d), 0.062, mapped=True)
    wrap_band(c, s, 0.042, 0.086, 0.0038, 'shirtTrim')
    button(c, s, 0.7, 0.064, 0.005, 'plainShirt', 0.0062)
    return c


def terno():
    folds = wrinkles([(0.3, 0.013, 0.004, 0.5), (0.35, 0.013, 0.004, 3.2)])
    c, s = sleeve(lambda a, d: 0.008 + folds(a, d), 0.068)
    wrap_band(c, Forearm(lambda a, d: 0.0015), 0.046, 0.08, 0.0035, 'plainShirt')
    for d in (0.08, 0.094, 0.108): button(c, s, 0.75, d, 0.0045, 'shirtDark', 0.0035)
    return c


def inverno():
    pitch = 0.075
    start = 0.07
    rows = [start]
    for i in range(6): rows += [start + pitch * (i + f) for f in (0.15, 0.5, 0.85, 1.0)]
    rows = [r for r in rows if r <= last]
    c, s = sleeve(lambda a, d: 0.006 + 0.015 * math.sin(math.pi * (((d - start) / pitch) % 1.0)) ** 0.6, start, rows=rows)
    wrap_band(c, Forearm(lambda a, d: 0.0015), 0.036, 0.078, 0.006, 'shirtDark', 0.0014)
    return c


pieces = {'jaqueta': jaqueta, 'moletom': moletom, 'blusa_combate': combate, 'casaco_ladrao': casaco, 'camisa_xadrez': xadrez, 'terno': terno, 'casaco_inverno': inverno}
