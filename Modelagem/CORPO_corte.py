import math
import numpy as np
from CORPO_kit import *

front, back = 0.0, math.pi


class Torso:
    def __init__(self, grow, tight=False, skin=torso_skin, low=0.0):
        self.raw, self.tight, self.skinner, self.low = grow, tight, skin, low

    def grow(self, theta, y):
        g = self.raw(theta, y)
        if self.tight and g > 0.0105: g = lerp(g, 0.0105, smooth(0.958, 0.985, y) * (1 - smooth(1.352, 1.366, y)))
        return g

    def point(self, theta, y, extra=0.0):
        n = outward(min(1.388, max(y, 0.75)), theta)
        if y < 0.9: n = unit(V(n[0], n[1] * 0.2, n[2]))
        return seat(around(y, theta)) + n * (self.grow(theta, y) + extra)

    def skin(self, theta, y): return self.skinner(around(y, theta))

    def normal(self, theta, y):
        a = self.point(theta + 0.03, y) - self.point(theta - 0.03, y)
        b = self.point(theta, min(1.39, y + 0.006)) - self.point(theta, y - 0.006)
        n = unit(np.cross(b, a))
        return n if n @ outward(min(1.388, max(y, 0.75)), theta) > 0 else -n

    def locate(self, theta, y, du, dv): return theta_of(min(1.33, max(y + dv, 0.75)), arc_of(min(1.33, max(y + dv, 0.75)), theta) + du), y + dv


class Tube:
    def __init__(self, limb, grow): self.limb, self.grower = limb, grow

    def grow(self, angle, s): return self.grower(angle, s)

    def point(self, angle, s, extra=0.0):
        g = self.grower(angle, s) + extra
        p = self.limb.point(s, angle, g)
        if self.limb.kind == 'leg': p = V(self.limb.side * max(0.004 + extra, p[0] * self.limb.side), p[1], p[2])
        return p

    def skin(self, angle, s): return self.limb.skin(s)

    def normal(self, angle, s):
        a = self.point(angle + 0.06, s) - self.point(angle - 0.06, s)
        b = self.point(angle, s + 0.006) - self.point(angle, s - 0.006)
        n = unit(np.cross(a, b))
        c = self.limb.frame(s)[0]
        return n if n @ (self.point(angle, s) - V(c[0] * self.limb.side, c[1], c[2])) > 0 else -n

    def locate(self, angle, s, du, dv): return angle + du / max(0.03, self.limb.radius(s) + 0.01), s - dv


def frame_at(surface, u, v):
    n = surface.normal(u, v)
    up = unit(V(0, 1, 0) - n * n[1])
    return surface.point(u, v), n, up, np.cross(n, up)


def shell(c, surface, thetas, levels, slot, closed=True, maps=None, flip_out=True):
    rows, skins = [], []
    for r in range(len(levels)):
        row, line = [], []
        for theta in thetas:
            y = levels[r](theta) if callable(levels[r]) else levels[r]
            row.append(surface.point(theta, y))
            line.append(surface.skin(theta, y))
        rows.append(row)
        skins.append(line)
    out = (lambda p: V(p[0], 0.0, p[2])) if isinstance(surface, Torso) else (lambda p: p - V(surface.limb.frame(max(0, surface.limb.kind == 'leg' and legs[0][0][1] - p[1] or 0.1))[0][0] * surface.limb.side, p[1], 0))
    ids = c.grid(rows, skins, slot, closed, out)
    if maps:
        for r in range(len(levels)):
            for k, theta in enumerate(thetas):
                y = levels[r](theta) if callable(levels[r]) else levels[r]
                maps(c, ids[r][k], theta, y)
    return ids


def map_torso(c, vertex, theta, y):
    total = arc_table(min(1.36, max(0.75, y)))[1][-1]
    c.map(vertex, 1, arc_of(min(1.36, max(0.75, y)), theta) / (2 * total), y)


def map_limb(limb):
    first = (2 if limb.side > 0 else 3) if limb.kind == 'arm' else (4 if limb.side > 0 else 5)

    def put(c, vertex, angle, s):
        turn = wrap(angle)
        across = wrap(turn - math.pi / 2) / tau if limb.kind == 'arm' else turn / tau * limb.side
        if limb.kind == "arm" and limb.side < 0: across = -across
        c.map(vertex, first, across, limb.along(s))
    return put


def hem(c, ids, depth, slot, closed=True, lift=0.0, out=None):
    ring = []
    count = len(ids)
    middle = sum(c.p[i] for i in ids) / count
    for i in ids:
        d = c.p[i] - middle
        d = unit(V(d[0], 0, d[2])) if out is None else out(c.p[i])
        ring.append(c.add(c.p[i] - d * depth + V(0, lift, 0), c.w[i]))
    c.weave([ids, ring], slot, closed, V(0, -1, 0) if out is None else V(0, -1, 0))
    return ring


def band(c, surface, thetas, low, high, grow, slot, inner=-0.006, soft=0.0025, ribs=0.0, closed=True, sink=None):
    at = lambda level, theta: level(theta) if callable(level) else level
    rows, skins = [], []
    profile = [(0.0, inner), (0.0, grow - soft * 0.6), (0.2, grow), (0.8, grow), (1.0, grow - soft * 0.6), (1.0, inner)] if soft > 0.0025 else [(0.0, inner), (0.0, grow), (1.0, grow), (1.0, inner)]
    last = len(profile) - 1
    for t, g in profile:
        row, line = [], []
        for k, theta in enumerate(thetas):
            v = lerp(at(low, theta), at(high, theta), t)
            extra = g - (ribs if k % 2 and g > 0 else 0.0)
            row.append(surface.point(theta, v, extra))
            line.append(surface.skin(theta, v))
        rows.append(row)
        skins.append(line)
    if isinstance(surface, Torso): out = lambda p: V(p[0], 0, p[2])
    else:
        axis = surface.limb.frame((at(low, 0) + at(high, 0)) / 2)[0]
        out = lambda p: V(p[0] - axis[0] * surface.limb.side, 0, p[2] - axis[2])
    ids = [[c.add(p, w) for p, w in zip(a, b)] for a, b in zip(rows, skins)]
    c.weave(ids[1:last], slot, closed, out)
    c.weave(ids[0:2], slot, closed, rows[0][0] - rows[last][0])
    c.weave(ids[last - 1:], slot, closed, rows[last][0] - rows[0][0])
    if not closed:
        for k in (0, len(thetas) - 1):
            side = [row[k] for row in ids]
            other = 1 if k == 0 else k - 1
            away = c.p[side[2]] - c.p[ids[2][other]]
            for i in range(1, last): c.tri(side[0], side[i], side[i + 1], slot, away)
    return ids


def pad(c, surface, u, v, w, h, height, slot, sq=4.5, tilt=0.0, sides=12, top=None, bevel=0.82, sink=0.004, rim=None, dome=0.0, skin=None):
    rings = [(1.0, -sink), (1.0, height * 0.55), (0.5 + bevel / 2, height * 0.93), (bevel, height)]
    ids = []
    ca, sa = math.cos(math.radians(tilt)), math.sin(math.radians(tilt))
    cu, cv = surface.locate(u, v, 0, 0)
    base = skin or surface.skin(cu, cv)
    for scale, lift in rings:
        ring = []
        for k in range(sides):
            a = k * tau / sides + (tau / sides / 2)
            x, y = w * sup(math.cos(a), sq), h * sup(math.sin(a), sq)
            m = min(w, h)
            x -= math.copysign(m * (1 - scale), x) if abs(x) > m * (1 - scale) else x
            y -= math.copysign(m * (1 - scale), y) if abs(y) > m * (1 - scale) else y
            x, y = x * ca - y * sa, x * sa + y * ca
            pu, pv = surface.locate(u, v, x, y)
            ring.append(c.add(surface.point(pu, pv, lift), base if skin else surface.skin(pu, pv)))
        ids.append(ring)
    center = surface.point(cu, cv, height + dome)
    origin = surface.point(cu, cv, -0.05)
    c.weave(ids[:3], rim or slot, True, lambda p: p - origin)
    c.weave(ids[2:4], slot, True, lambda p: p - origin)
    apex = c.add(center, base)
    n = surface.normal(cu, cv)
    for k in range(sides): c.tri(ids[-1][k], ids[-1][(k + 1) % sides], apex, top or slot, n)
    return ids


def button(c, surface, u, v, size, slot, height=0.004): return pad(c, surface, u, v, size, size, height, slot, sq=2, sides=8, bevel=0.7, sink=0.001)


def pocket(c, surface, u, v, w, h, depth, slot, flap=None, stud=None, tilt=0.0, bulge=0.0):
    pad(c, surface, u, v, w, h, depth, slot, tilt=tilt, dome=bulge)
    if flap:
        ca, sa = math.cos(math.radians(tilt)), math.sin(math.radians(tilt))
        up = h * 0.72
        pu, pv = surface.locate(u, v, -sa * up, ca * up)
        pad(c, surface, pu, pv, w * 1.07, h * 0.34, depth + 0.0045, flap, tilt=tilt, sq=5)
        if stud:
            pu, pv = surface.locate(u, v, -sa * (up - h * 0.12), ca * (up - h * 0.12))
            pad(c, surface, pu, pv, 0.0052, 0.0052, depth + 0.0075, stud, sq=2, sides=8, bevel=0.7, sink=-depth)


def seam(c, surface, path, width, height, slot, square=False):
    points = [surface.point(u, v) for u, v in path]
    left, top, right, skins = [], [], [], []
    for i, (u, v) in enumerate(path):
        t = unit(points[min(i + 1, len(path) - 1)] - points[max(i - 1, 0)])
        n = surface.normal(u, v)
        s = unit(np.cross(t, n))
        skins.append(surface.skin(u, v))
        left.append(points[i] - s * width - n * 0.0015)
        right.append(points[i] + s * width - n * 0.0015)
        top.append((points[i] - s * width * 0.6 + n * height, points[i] + s * width * 0.6 + n * height) if square else points[i] + n * height)
    rows = [left, [t[0] for t in top], [t[1] for t in top], right] if square else [left, top, right]
    middle = surface.normal(*path[len(path) // 2])
    c.grid(rows, [skins] * len(rows), slot, False, middle)


def ring_seam(c, surface, thetas, level, width, height, slot):
    path = [(theta, level(theta) if callable(level) else level) for theta in thetas]
    seam(c, surface, path + [path[0]], width, height, slot)


def tube(c, points, radii, slot, skins, sides=6, capped=True):
    rows, lines = [], []
    last = None
    for i, p in enumerate(points):
        t = unit(points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)])
        if last is None: last = unit(np.cross(t, V(0.3, 0.2, 1) if abs(t[2]) < 0.9 else V(1, 0, 0)))
        a = unit(last - t * (last @ t))
        b = np.cross(t, a)
        last = a
        r = radii[i] if hasattr(radii, '__len__') else radii
        rows.append([p + (a * math.cos(k * tau / sides) + b * math.sin(k * tau / sides)) * r for k in range(sides)])
        lines.append([skins[i] if isinstance(skins, list) else skins] * sides)
    ids = [[c.add(p, w) for p, w in zip(row, line)] for row, line in zip(rows, lines)]
    flip = None
    for r in range(len(ids) - 1):
        for k in range(sides):
            q = [ids[r][k], ids[r][(k + 1) % sides], ids[r + 1][(k + 1) % sides], ids[r + 1][k]]
            middle = sum(c.p[i] for i in q) / 4
            c.quad(*q, slot, middle - (points[r] + points[r + 1]) / 2)
    if capped:
        for end, inner in ((0, 1), (-1, -2)):
            d = unit(points[end] - points[inner])
            c.cap(ids[end], points[end] + d * (radii[end] if hasattr(radii, '__len__') else radii) * 0.5, slot, d)
    return ids


def box(c, center, half, slot, skin, turn=None, sq=5.0, sides=12, top=None):
    axes = turn if turn is not None else np.eye(3)
    rows = []
    for level, scale in ((-1, 0.72), (-0.8, 1.0), (0.8, 1.0), (1, 0.72)):
        ring = []
        for k in range(sides):
            a = (k + 0.5) * tau / sides
            m = min(half[0], half[1])
            x, y = half[0] * sup(math.cos(a), sq), half[1] * sup(math.sin(a), sq)
            x -= math.copysign(m * (1 - scale) * 0.6, x)
            y -= math.copysign(m * (1 - scale) * 0.6, y)
            ring.append(c.add(center + axes[0] * x + axes[1] * y + axes[2] * half[2] * level, skin))
        rows.append(ring)
    c.weave(rows, slot, True, lambda p: p - center)
    for ring, sign in ((rows[0], -1), (rows[-1], 1)):
        apex = c.add(center + axes[2] * half[2] * sign, skin)
        for k in range(sides): c.tri(ring[k], ring[(k + 1) % sides], apex, (top or slot) if sign > 0 else slot, axes[2] * sign)


def descend(theta, distance, start=1.386, offset=0.0):
    y, gone = start, 0.0
    p = around(y, theta)
    while gone < distance and y > 1.1:
        q = around(y - 0.0015, theta)
        gone += float(np.linalg.norm(q - p))
        p, y = q, y - 0.0015
    return y


def collar(c, surface, slot, gap=0.1, fall=0.045, tip=0.075, lift=0.009, crest=0.0, under=None, columns=28, corner=0.5, stand=1.391, thick=0.004, wide=0.0):
    thetas = [gap + (tau - 2 * gap) * i / (columns - 1) for i in range(columns)]
    rows, skins = [], []

    def place(theta, d, up):
        y = descend(theta, d)
        return surface.point(theta, y, up), surface.skin(theta, y)

    lines = [[] for _ in range(7)]
    weights = [[] for _ in range(7)]
    for theta in thetas:
        a = abs(wrap(theta))
        reach = lerp(tip, fall, smooth(gap, gap + corner, a)) * (1 + 0.0)
        top, skin = place(theta, 0.004, 0.0)
        n = V(math.sin(theta), 0, math.cos(theta))
        ridge = V(top[0], stand + crest, top[2]) + n * (0.012 + wide)
        rest = [(top - n * 0.004 + V(0, -0.012, 0), skin), (ridge - n * 0.007 - V(0, 0.006, 0), skin), (ridge, skin)]
        mid, ms = place(theta, reach * 0.55, lift + 0.004)
        edge, es = place(theta, reach, lift)
        low, ls = place(theta, reach * 0.985, lift - thick)
        rest += [(mid, ms), (edge, es), (low, ls), place(theta, reach * 0.5, -0.004)]
        for k, (p, w) in enumerate(rest):
            lines[k].append(p)
            weights[k].append(w)
    ids = [[c.add(p, w) for p, w in zip(row, line)] for row, line in zip(lines, weights)]
    c.weave(ids[0:3], slot, False, lambda p: V(-p[0], 0.05, -p[2]))
    c.weave(ids[2:5], slot, False, lambda p: V(p[0], 0.25, p[2]))
    c.weave(ids[4:7], under or slot, False, lambda p: V(p[0] * 0.2, -1, p[2] * 0.2))
    for k in (0, columns - 1):
        side = [row[k] for row in ids]
        away = c.p[side[4]] - c.p[ids[4][1 if k == 0 else k - 1]]
        for i in range(2, 6): c.tri(side[0], side[i], side[i + 1], slot, away)
    return ids


def neck_rib(c, surface, slot, wide=0.03, height=0.007, columns=48, drop=None, ribs=0.0012):
    thetas = even(1.3, columns)
    low = lambda theta: descend(theta, wide + (drop(theta) if drop else 0.0))
    high = lambda theta: descend(theta, 0.002 + (drop(theta) if drop else 0.0))
    return band(c, surface, thetas, low, high, height, slot, ribs=ribs, soft=0.003)


def ridges(u, y, folds):
    total = 0.0
    for (u0, y0), (u1, y1), width, height in folds:
        dx, dy = u1 - u0, y1 - y0
        t = min(1.0, max(0.0, ((u - u0) * dx + (y - y0) * dy) / (dx * dx + dy * dy)))
        d = math.hypot(u - u0 - dx * t, y - y0 - dy * t)
        total += 1.4 * height * math.exp(-(d / width) ** 2) * math.sin(math.pi * min(1.0, 0.12 + t * 0.88)) ** 0.5
    return total


def drape(folds):
    def at(theta, y):
        yy = min(1.33, max(y, 0.75))
        u = arc_of(yy, theta)
        return ridges(abs(u), y, folds)
    return at


def crumple(marks):
    def at(angle, s):
        total = 0.0
        for where, center, width, height in marks:
            wave = where + 0.02 * math.sin(angle * 1.0 + center)
            total += 1.25 * height * bell(s, wave, width) * (0.35 + 0.65 * max(0.0, math.cos(wrap(angle - center))))
        return total
    return at


def rows_between(a, b, step, dense=()):
    out = [a]
    while out[-1] + step * 0.5 < b:
        here = out[-1]
        size = step
        for low, high, fine in dense:
            if low <= here < high: size = fine
        out.append(min(b, here + size))
    if b - out[-1] > 1e-4: out.append(b)
    return out


def shoulder_theta(x, y):
    w, sq = section(y)[1], section(y)[3]
    return math.asin(min(1.0, (min(1.0, x / w)) ** (sq / 2)))


def shoulder_peak(x):
    low, high = 1.3, 1.392
    for _ in range(24):
        middle = (low + high) / 2
        if section(middle)[1] > x: low = middle
        else: high = middle
    return low


def over_shoulder(surface, x, t, y_front, y_back, side=1, extra=0.0):
    peak = shoulder_peak(x)
    if t < 0.5:
        f = math.sin(t * math.pi)
        y = lerp(y_front, peak, f)
        theta = shoulder_theta(x, y)
    else:
        f = math.sin(t * math.pi)
        y = lerp(y_back, peak, f)
        theta = math.pi - shoulder_theta(x, y)
    return surface.point(side * theta, y, extra), surface.skin(side * theta, y)


def strap(c, surface, inner, outer, y_front, y_back, thick, slot, side=1, steps=14, across=3, lift=0.0, rim=None):
    at = lambda edge, t: edge(t) if callable(edge) else edge
    rows, skins = [], []
    for i in range(steps + 1):
        t = i / steps
        row, line_ = [], []
        a, b = at(inner, t), at(outer, t)
        front_, back_ = (y(0) if callable(y) else y for y in (y_front, y_back))
        for k, (f, up) in enumerate([(0.0, lift - 0.004), (0.02, lift + thick * 0.8)] + [(f, lift + thick) for f in spread(0.14, 0.86, across)] + [(0.98, lift + thick * 0.8), (1.0, lift - 0.004)]):
            p, w = over_shoulder(surface, lerp(a, b, f), t, front_, back_, side, up)
            row.append(p)
            line_.append(w)
        rows.append(row)
        skins.append(line_)
    last = len(rows[0]) - 2
    c.grid(rows, skins, (lambda r, k: rim if rim and k in (0, 1, last - 1, last) else slot), False, V(0, 1, 0))


def sheet(c, surface, thetas, levels, slot, extra=0.0, depth=0.008, rim=None):
    at = lambda v, k: v(k) if callable(v) else v
    uv = [[(theta, at(level, theta)) for theta in thetas] for level in levels]
    lift = extra if callable(extra) else (lambda theta, y: extra)
    ids = [[c.add(surface.point(a, b, lift(a, b)), surface.skin(a, b)) for a, b in row] for row in uv]
    middle = surface.normal(*uv[len(uv) // 2][len(thetas) // 2])
    n = lambda p: V(p[0], 0.15, p[2]) if isinstance(surface, Torso) else middle
    c.weave(ids, slot, False, n)
    if depth:
        loop = [(0, k) for k in range(len(thetas))] + [(r, len(thetas) - 1) for r in range(1, len(levels))] + [(len(levels) - 1, k) for k in range(len(thetas) - 2, -1, -1)] + [(r, 0) for r in range(len(levels) - 2, 0, -1)]
        outer = [ids[r][k] for r, k in loop]
        inner = [c.add(surface.point(*uv[r][k], lift(*uv[r][k]) - depth), c.w[ids[r][k]]) for r, k in loop]
        core = sum(c.p[i] for i in outer) / len(outer)
        c.weave([outer, inner], rim or slot, True, lambda p: p - core)
    return uv, ids


def chain(c, points, slot, skin, radius=0.0035):
    for i, p in enumerate(points):
        d = unit(points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)])
        tube(c, [p - d * radius, p + d * radius], [radius, radius], slot, skin, 5)
