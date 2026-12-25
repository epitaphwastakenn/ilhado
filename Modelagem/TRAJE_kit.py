from TRAJE_corpo import *

library = load_library()
slot_names, slot_colors = slots()
flat = lambda *a: 0.0


def call(value, *args): return value(*args) if callable(value) else value


def circle(n, r, q=2.0, start=0.0, ry_=None):
    ry_ = r if ry_ is None else ry_
    return [(r * float(power(math.sin(math.radians(start + 360 * i / n)), q)), ry_ * float(power(math.cos(math.radians(start + 360 * i / n)), q))) for i in range(n)]


def star(points, r, inner, start=0.0): return [((r if i % 2 == 0 else r * inner) * math.sin(math.radians(start + 180 * i / points)), (r if i % 2 == 0 else r * inner) * math.cos(math.radians(start + 180 * i / points))) for i in range(points * 2)]


def flower(petals, r, inner=0.5, start=0.0):
    out = []
    for i in range(petals):
        for turn, reach in ((-0.5, inner), (-0.27, 0.93), (0, 1.0), (0.27, 0.93)):
            a = math.radians(start + 360 * (i + turn) / petals)
            out.append((r * reach * math.sin(a), r * reach * math.cos(a)))
    return out


def heart(r):
    out = []
    for i in range(18):
        t = 2 * math.pi * i / 18
        out.append((r * math.sin(t) ** 3 * 1.18, r * (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)) / 16.0))
    return out


def box(w, h, q=5.0, n=16): return [(w * float(power(math.sin(math.tau * (i + 0.5) / n), q)), h * float(power(math.cos(math.tau * (i + 0.5) / n), q))) for i in range(n)]


def spline(marks, values, at):
    out = []
    n = len(values)
    for t in at:
        i = min(n - 2, int(t))
        f = t - i
        a, b, c, d = values[max(0, i - 1)], values[i], values[i + 1], values[min(n - 1, i + 2)]
        out.append(0.5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f ** 3))
    return np.array(out)


def field(point, skin):
    def at(u, v, extra=0.0):
        p = np.asarray(point(u, v), float)
        du, dv = np.asarray(point(u + 0.5, v)) - point(u - 0.5, v), np.asarray(point(u, v + 0.003)) - point(u, v - 0.003)
        n = unit(np.cross(dv, du))
        if n @ (p - np.array((0, p[1], 0))) < 0: n = -n
        return p + n * extra, n, skin(p)
    return at


class Traje:
    def __init__(self):
        self.points, self.skins, self.faces = [], [], []
        self.lift_t = self.lift_a = self.lift_l = flat
        self.crease = 48.0
        self.arms = {side: self.A(side) for side in (-1, 1)}
        self.legs = {side: self.L(side) for side in (-1, 1)}

    def add(self, p, w):
        self.points.append(np.asarray(p, float))
        self.skins.append(one(w) if isinstance(w, str) else np.asarray(w, float))
        return len(self.points) - 1

    def tri(self, a, b, c, slot, out=None):
        if len({a, b, c}) < 3: return
        pa, pb, pc = self.points[a], self.points[b], self.points[c]
        n = np.cross(pb - pa, pc - pa)
        if n @ n < 1e-15: return
        if out is not None and n @ np.asarray(out, float) < 0: b, c = c, b
        self.faces.append((a, b, c, slot))

    def quad(self, a, b, c, d, slot, out=None):
        p = self.points
        if np.sum((p[a] - p[c]) ** 2) <= np.sum((p[b] - p[d]) ** 2):
            self.tri(a, b, c, slot, out)
            self.tri(a, c, d, slot, out)
        else:
            self.tri(a, b, d, slot, out)
            self.tri(b, c, d, slot, out)

    def outward(self, start):
        faces = self.faces[start:]
        if not faces: return
        p = np.array(self.points)
        f = np.array([x[:3] for x in faces])
        c = p[np.unique(f)].mean(0)
        if np.einsum('ij,ij->', p[f[:, 0]] - c, np.cross(p[f[:, 1]] - c, p[f[:, 2]] - c)) < 0: self.faces[start:] = [(a, d, b, s) for a, b, d, s in faces]

    def align(self, ref, ring):
        p, n = self.points, len(ring)
        ca, cb = np.mean([p[i] for i in ref], 0), np.mean([p[i] for i in ring], 0)
        axis = cb - ca
        if axis @ axis < 1e-10: axis = np.cross(p[ref[0]] - ca, p[ref[n // 4]] - ca)
        axis = unit(axis)
        flat_ = lambda ids, c: unit(np.array([p[i] - c - axis * ((p[i] - c) @ axis) for i in ids]))
        a, b = flat_(ref, ca), flat_(ring, cb)
        best = None
        for reverse in (False, True):
            for shift in range(n):
                order = [(shift - i) % n if reverse else (i + shift) % n for i in range(n)]
                score = float(np.sum(a * b[order]))
                if best is None or score > best[0] + 1e-9: best = (score, order)
        return [ring[i] for i in best[1]]

    def bridge(self, low, high, slot, center=None, closed=True):
        c = np.mean([self.points[i] for i in low + high], 0) if center is None else np.asarray(center, float)
        n = len(low)
        for i in range(n if closed else n - 1):
            j = (i + 1) % n
            mid = (self.points[low[i]] + self.points[low[j]] + self.points[high[i]] + self.points[high[j]]) / 4
            self.quad(low[i], low[j], high[j], high[i], call(slot, i), mid - c)

    def fan(self, ring, tip, slot, out):
        for i in range(len(ring)): self.tri(ring[i], ring[(i + 1) % len(ring)], tip, slot, out)

    def suit(self, rows=None, lift=0.008, slot='white', neck=None, low_hem=False, arm=None, arm_lift=0.008, arm_slot=None, leg=None, leg_lift=0.008, leg_slot=None, cuffs=True, ankles=True, soften=0):
        low = 0.745
        rows = sorted(set(rows if rows is not None else column[:12, 0].tolist()) | ({1.215, 1.282, 1.338} if arm is not None else set()))
        top = neck or 1.368
        rows = [y for y in rows if y <= top + 1e-6]
        self.lift_t, self.lift_a, self.lift_l = (lambda a, y: call(lift, a, y)), (lambda a, r: call(arm_lift, a, r)), (lambda a, y: call(leg_lift, a, y))
        first, start = len(self.points), len(self.faces)
        info = {}
        grid = []
        for y in rows:
            ring = []
            for j in range(24):
                p = seat(torso_point(j * 15, y))
                k = self.add(p, torso_skin(p) if y <= 1.355 else blend('Torso', 'Head', 0.15))
                info[k] = ('t', 0, j * 15.0, y)
                ring.append(k)
            grid.append(ring)
        armpit = min(range(len(rows)), key=lambda i: abs(rows[i] - 1.215))
        shoulder_top = min(range(len(rows)), key=lambda i: abs(rows[i] - 1.338))
        slot_t = slot
        for i in range(len(rows) - 1):
            for j in range(24):
                if arm is not None and armpit <= i < shoulder_top and (3 <= j < 9 or 15 <= j < 21): continue
                n = (j + 1) % 24
                mid = (self.points[grid[i][j]] + self.points[grid[i + 1][n]]) / 2
                out = mid - (0, mid[1], 0)
                self.quad(grid[i][j], grid[i][n], grid[i + 1][n], grid[i + 1][j], call(slot_t, j * 15 + 7.5, (rows[i] + rows[i + 1]) / 2), out)
        ends = {'neck': grid[-1], 'hem': grid[0]}
        if arm is not None:
            for side in (-1, 1):
                s = 3 if side > 0 else 15
                loop = [None] * 16
                for i in range(7):
                    loop[i] = grid[armpit][(s + i) % 24]
                    loop[8 + i] = grid[shoulder_top][(s + 6 - i) % 24]
                loop[7], loop[15] = grid[armpit + 1][(s + 6) % 24], grid[armpit + 1][s]
                c = np.mean([self.points[k] for k in loop], 0)
                for k, index in enumerate(loop):
                    p, a = self.points[index], math.radians(337.5 - 22.5 * k)
                    self.points[index] = mix(p, np.array((p[0], c[1] + math.sin(a) * 0.0675, c[2] + side * math.cos(a) * 0.1)), 0.85)
                    self.skins[index] = shared('Torso', 'Shoulder' + tag(side), 'Arm' + tag(side), 0.12)
                previous, before = loop, -0.5
                for r in arm:
                    c, axis, w, d, skin = arm_station(side, r)
                    front, across = ring_frame(axis)
                    ring = []
                    for k in range(16):
                        p = c + ring_offset(front, across, w, d, k * 22.5)
                        index = self.add(p, skin)
                        info[index] = ('a', side, math.degrees(math.atan2(-side * math.sin(math.radians(k * 22.5)), math.cos(math.radians(k * 22.5)))) % 360, r)
                        ring.append(index)
                    ring = self.align(previous, ring)
                    self.bridge(previous, ring, lambda i, ring=ring, r=r, before=before: call(arm_slot or slot, self.middle(info, ring, i), (r + before) / 2), None)
                    previous, before = ring, r
                ends['wrist' + tag(side)] = previous
        if leg is not None:
            crotch = [self.add(p, blend(blend('Hips', 'ThighL', 0.25), 'ThighR', 0.2)) for p in ((0, 0.7245, 0.0795), (0, 0.708, 0.002), (0, 0.7165, -0.0805))]
            for k in crotch: info[k] = ('t', 0, 0.0, 0.745)
            for side in (-1, 1):
                loop = [grid[0][i] if side > 0 else grid[0][(12 + i) % 24] for i in range(13)] + (crotch[::-1] if side > 0 else crotch)
                previous, before = loop, 0.745
                for y in leg:
                    c, axis, w, d, skin = leg_station(side, y)
                    front, across = ring_frame(axis)
                    ring = []
                    for k in range(16):
                        p = c + ring_offset(front, across, w, d, k * 22.5)
                        if y >= 0.6: p = seat(p)
                        index = self.add(p, skin)
                        info[index] = ('l', side, math.degrees(math.atan2(-side * math.sin(math.radians(k * 22.5)), math.cos(math.radians(k * 22.5)))) % 360, y)
                        ring.append(index)
                    ring = self.align(previous, ring)
                    self.bridge(previous, ring, lambda i, ring=ring, y=y, before=before: call(leg_slot or slot, self.middle(info, ring, i), (y + before) / 2), None)
                    previous, before = ring, y
                ends['ankle' + tag(side)] = previous
        normals = np.zeros((len(self.points), 3))
        for a, b, c, _ in self.faces[start:]:
            n = np.cross(self.points[b] - self.points[a], self.points[c] - self.points[a])
            for k in (a, b, c): normals[k] += n
        normals = unit(normals)
        self.info = getattr(self, 'info', {})
        for k in range(first, len(self.points)):
            region, side, a, v = info[k]
            amount = self.lift_t(a, v) if region == 't' else self.lift_a(a, v) if region == 'a' else self.lift_l(a, v)
            self.points[k] = self.points[k] + normals[k] * amount
        self.info.update(info)
        self.ends = ends
        if arm is not None and cuffs:
            for side in (-1, 1): self.turn_in(ends['wrist' + tag(side)], arm_station(side, arm[-1])[0], 0.004, call(arm_slot or slot, 90, arm[-1]))
        if leg is not None and ankles:
            for side in (-1, 1): self.turn_in(ends['ankle' + tag(side)], leg_station(side, leg[-1])[0], 0.004, call(leg_slot or slot, 90, leg[-1]))
        if leg is None and low_hem: self.turn_in(ends['hem'], (0, rows[0], section(rows[0])[3]), 0.004, call(slot, 0, rows[0]))
        self.base = (first, len(self.points))
        return ends

    def middle(self, info, ring, i):
        a, b = info[ring[i]][2], info[ring[(i + 1) % len(ring)]][2]
        if abs(a - b) > 180: a, b = (a + 360 if a < b else a), (b + 360 if b < a else b)
        return (a + b) / 2 % 360

    def turn_in(self, ring, center, keep, slot, deep=0.75):
        center = np.asarray(center, float)
        inner = []
        for k in ring:
            p = self.points[k]
            inner.append(self.add(mix(p, np.array((center[0], p[1], center[2])), 1 - deep) , self.skins[k]))
        c = np.mean([self.points[k] for k in ring], 0)
        n = len(ring)
        body = np.mean([self.points[k] for k in ring], 0)
        for i in range(n):
            j = (i + 1) % n
            self.quad(ring[i], ring[j], inner[j], inner[i], slot, None)
        faces = self.faces[-2 * n:]
        way = np.sign(self.sum_normal(faces) @ (np.array((0, -1.0, 0)) if center[1] < 1.33 else np.array((0, 1.0, 0))))
        if way < 0: self.faces[-2 * n:] = [(a, c_, b, s) for a, b, c_, s in faces]
        return inner

    def sum_normal(self, faces): return sum(np.cross(self.points[b] - self.points[a], self.points[c] - self.points[a]) for a, b, c, _ in faces)

    def T(self, u, v, extra=0.0):
        n = torso_normal(u, min(v, 1.36))
        p = seat(torso_point(u, v)) + n * (self.lift_t(u % 360, v) + extra)
        return p, n, torso_skin(p)

    def bare(self, surf):
        def at(u, v, extra=0.0):
            kept = self.lift_t, self.lift_a, self.lift_l
            self.lift_t = self.lift_a = self.lift_l = flat
            try: return surf(u, v, extra)
            finally: self.lift_t, self.lift_a, self.lift_l = kept
        return at

    def A(self, side):
        def at(u, r, extra=0.0):
            c, axis, w, d, skin = arm_station(side, r)
            front, across = ring_frame(axis)
            a = -side * u
            spot = ring_offset(front, across, w, d, a)
            n = unit(front * math.cos(math.radians(a)) / d + across * math.sin(math.radians(a)) / w)
            return c + spot + n * (self.lift_a(u % 360, r) + extra), n, skin
        return at

    def L(self, side):
        def at(u, y, extra=0.0):
            c, axis, w, d, skin = leg_station(side, y)
            front, across = ring_frame(axis)
            a = -side * u
            spot = ring_offset(front, across, w, d, a)
            n = unit(front * math.cos(math.radians(a)) / d + across * math.sin(math.radians(a)) / w)
            return c + spot + n * (self.lift_l(u % 360, y) + extra), n, skin
        return at

    def band(self, surf, v0, v1, lift, slot, sides=24, profile=((0, -0.004), (0.1, 0.92), (0.9, 0.92), (1, -0.004)), ribs=None, start=0.0, arc=360.0):
        rows = []
        closed = arc >= 359.9
        for t, h in profile:
            ring = []
            for k in range(sides if closed else sides + 1):
                u = start + arc * k / sides
                grow = h if h < 0 else h * call(lift, u, t)
                if ribs and h > 0 and k % 2: grow *= ribs
                p, n, w = surf(u, mix(call(v0, u), call(v1, u), t), grow)
                ring.append(self.add(p, w))
            rows.append(ring)
        c = np.mean([self.points[k] for ring in rows for k in ring], 0)
        for i, (a, b) in enumerate(zip(rows, rows[1:])):
            for k in range(sides):
                n = (k + 1) % len(a)
                u = start + arc * (k + 0.5) / sides
                normal = surf(u, mix(call(v0, u), call(v1, u), 0.5))[1]
                self.quad(a[k], a[n], b[n], b[k], call(slot, u, (profile[i][0] + profile[i + 1][0]) / 2), normal + self.lean(surf, u, v0, v1, profile[i], profile[i + 1]))
        return rows

    def lean(self, surf, u, v0, v1, a, b):
        if a[1] > -0.001 and b[1] > -0.001: return np.zeros(3)
        way = surf(u, call(v1, u))[0] - surf(u, call(v0, u))[0]
        return unit(way) * (-1.5 if a[1] < 0 else 1.5)

    def panel(self, surf, left, right, v0, v1, nu, nv, lift, slot, sink=-0.004, puff=0.0):
        grid = []
        for j in range(nv + 1):
            t = j / nv
            v = mix(v0, v1, t)
            row = []
            for i in range(nu + 1):
                s = i / nu
                u = mix(call(left, v), call(right, v), s)
                grow = call(lift, s, t) + puff * (1 - (2 * s - 1) ** 2) * (1 - (2 * t - 1) ** 2)
                p, n, w = surf(u, v, grow)
                row.append((self.add(p, w), n, u, v, w))
            grid.append(row)
        for j in range(nv):
            for i in range(nu):
                a, b, c, d = grid[j][i], grid[j][i + 1], grid[j + 1][i + 1], grid[j + 1][i]
                self.quad(a[0], b[0], c[0], d[0], call(slot, (i + 0.5) / nu, (j + 0.5) / nv), a[1] + c[1])
        rim = [grid[0][i] for i in range(nu)] + [grid[j][nu] for j in range(nv)] + [grid[nv][nu - i] for i in range(nu)] + [grid[nv - j][0] for j in range(nv)]
        self.skirt_down(surf, rim, sink, call(slot, 0.0, 0.0))
        return grid

    def skirt_down(self, surf, rim, sink, slot):
        low = [self.add(surf(u, v, sink)[0], w) for _, n, u, v, w in rim]
        c = np.mean([self.points[r[0]] for r in rim], 0)
        for i in range(len(rim)):
            j = (i + 1) % len(rim)
            out = self.points[rim[i][0]] + self.points[rim[j][0]] - 2 * c
            n = rim[i][1]
            self.quad(rim[i][0], rim[j][0], low[j], low[i], slot, out - n * (out @ n))

    def stamp(self, surf, u, v, outline, height, slot, spin=0.0, dome=0.0, bevel=0.0, sink=-0.003, side_slot=None, base=0.0, rigid=False, wall=True):
        p, n, w = surf(u, v)
        go = self.shift(surf, u, v)
        up = unit(np.array((0, 1.0, 0)) - n * n[1]) if abs(n[1]) < 0.9 else unit(np.array((0, 0, 1.0)) - n * n[2])
        across = np.cross(up, n)
        c, s = math.cos(math.radians(spin)), math.sin(math.radians(spin))

        def put(x, y, h):
            x, y = x * c + y * s, y * c - x * s
            q, _, k = go(across * x + up * y, h)
            return self.add(q, w if rigid else k)

        top = [put(x * (1 - bevel), y * (1 - bevel), base + height) for x, y in outline]
        center = put(0, 0, base + height + dome)
        self.fan(top, center, slot, n)
        if not wall: return top
        low = [put(x, y, sink) for x, y in outline]
        mid = np.mean([self.points[k] for k in top], 0)
        for i in range(len(top)):
            j = (i + 1) % len(top)
            out = (self.points[low[i]] + self.points[low[j]]) / 2 - mid
            self.quad(top[i], top[j], low[j], low[i], side_slot or slot, out + n * 0.002)
        return top

    def blob(self, c, radii, slot, w, rot=None, q=2.0, e=2.0, stacks=5, slices=10):
        rot = np.eye(3) if rot is None else rot
        c = np.asarray(c, float)
        start = len(self.faces)
        put = lambda x, y, z: self.add(c + rot @ np.array((x, y, z)), w)
        low, high = put(0, -radii[1], 0), put(0, radii[1], 0)
        rings = []
        for i in range(1, stacks):
            a = math.pi * i / stacks
            r, h = float(power(math.sin(a), e)), float(power(-math.cos(a), e))
            rings.append([put(radii[0] * r * float(power(math.sin(math.tau * j / slices), q)), radii[1] * h, radii[2] * r * float(power(math.cos(math.tau * j / slices), q))) for j in range(slices)])
        for j in range(slices):
            n = (j + 1) % slices
            self.faces.append((rings[0][n], rings[0][j], low, slot))
            self.faces.append((rings[-1][j], rings[-1][n], high, slot))
            for a, b in zip(rings, rings[1:]):
                self.faces.append((a[j], a[n], b[n], slot))
                self.faces.append((a[j], b[n], b[j], slot))
        self.outward(start)

    def tube(self, path, radii, slot, w, sides=6, ref=(0, 0, 1), flat_=1.0, caps=True, closed=False):
        path = [np.asarray(p, float) for p in path]
        n = len(path)
        start, rings = len(self.faces), []
        for i, p in enumerate(path):
            a, b = (path[(i - 1) % n], path[(i + 1) % n]) if closed else (path[max(0, i - 1)], path[min(n - 1, i + 1)])
            front, across = ring_frame(b - a, call(ref, i))
            r = radii[i] if hasattr(radii, '__len__') else radii
            skin = w[i] if isinstance(w, list) else w(p) if callable(w) else w
            rings.append([self.add(p + front * math.cos(math.tau * k / sides) * r * flat_ + across * math.sin(math.tau * k / sides) * r, skin) for k in range(sides)])
        pairs = list(zip(rings, rings[1:])) + ([(rings[-1], rings[0])] if closed else [])
        for a, b in pairs:
            for k in range(sides):
                m = (k + 1) % sides
                self.faces.append((a[k], a[m], b[m], slot))
                self.faces.append((a[k], b[m], b[k], slot))
        if caps and not closed:
            for ring, order in ((rings[0], 1), (rings[-1], -1)):
                for k in range(1, sides - 1): self.faces.append((ring[0], ring[k + 1], ring[k], slot) if order > 0 else (ring[0], ring[k], ring[k + 1], slot))
        self.outward(start)
        return rings

    def sheet(self, grid, skins, slot, thick=0.006, back=None, edge=None, closed=False):
        g = np.array(grid, float)
        nu, nv = g.shape[:2]
        du = np.roll(g, -1, 0) - np.roll(g, 1, 0) if closed else np.gradient(g, axis=0)
        n = unit(np.cross(du, np.gradient(g, axis=1)))
        front = [[self.add(g[i, j] + n[i, j] * thick / 2, skins(g[i, j]) if callable(skins) else skins[i][j]) for j in range(nv)] for i in range(nu)]
        rear = [[self.add(g[i, j] - n[i, j] * thick / 2, self.skins[front[i][j]]) for j in range(nv)] for i in range(nu)]
        steps = nu if closed else nu - 1
        for i in range(steps):
            k = (i + 1) % nu
            for j in range(nv - 1):
                s = call(slot, (i + 0.5) / steps, (j + 0.5) / (nv - 1))
                out = n[i, j] + n[k, j + 1]
                self.quad(front[i][j], front[k][j], front[k][j + 1], front[i][j + 1], s, out)
                self.quad(rear[i][j], rear[k][j], rear[k][j + 1], rear[i][j + 1], call(back, (i + 0.5) / steps, (j + 0.5) / (nv - 1)) if back else s, -out)
        rim = [(i, 0, 0, -1) for i in range(steps)] + [(i, nv - 1, 0, 1) for i in range(steps)]
        for i, j, _, way in rim:
            k = (i + 1) % nu
            other = j - way
            out = g[i, j] - g[i, other]
            self.quad(front[i][j], front[k][j], rear[k][j], rear[i][j], edge or call(slot, (i + 0.5) / steps, (j + 0.5) / nv), out)
        if not closed:
            for i, other in ((0, 1), (nu - 1, nu - 2)):
                for j in range(nv - 1): self.quad(front[i][j], front[i][j + 1], rear[i][j + 1], rear[i][j], edge or call(slot, i / nu, (j + 0.5) / (nv - 1)), g[i, j] - g[other, j])
        return front

    def ribbon(self, path, ups, widths, slot, w, thick=0.005, back=None):
        path = [np.asarray(p, float) for p in path]
        grid = []
        for i, p in enumerate(path):
            along = unit(path[min(len(path) - 1, i + 1)] - path[max(0, i - 1)])
            up = np.asarray(ups[i] if isinstance(ups, list) else ups, float)
            across = unit(np.cross(along, up))
            half = widths[i] if hasattr(widths, '__len__') else widths
            grid.append([p - across * half, p, p + across * half])
        skins = w if callable(w) else [[w[i] if isinstance(w, list) else (one(w) if isinstance(w, str) else w)] * 3 for i in range(len(path))]
        return self.sheet(grid, skins, slot, thick, back)

    def shift(self, surf, u, v):
        n = surf(u, v)[1]
        pu = (surf(u + 1, v)[0] - surf(u - 1, v)[0]) / 2
        step = 0.02 if v > 2 or surf in self.arms.values() else 0.004
        pv = (surf(u, v + step)[0] - surf(u, v - step)[0]) / (2 * step)
        m = np.array(((pu @ pu, pu @ pv), (pu @ pv, pv @ pv)))

        back = np.linalg.inv(m)
        origin = surf(u, v)[0]

        def go(move, extra=0.0):
            at, left = np.zeros(2), move
            for _ in range(4):
                at = at + back @ np.array((left @ pu, left @ pv))
                gone = surf(u + at[0], v + at[1])[0] - origin
                left = move - (gone - n * (gone @ n))
                if left @ left < 1e-8: break
            return surf(u + at[0], v + at[1], extra)
        return go

    def strap(self, surf, path, half, lift, slot, steps=16, sink=-0.006, closed=False, round_=0.86, ends=True):
        path = np.array(path, float)
        marks = np.arange(len(path))
        at = np.linspace(0, len(path) - 1, steps + 1)
        line = np.stack([spline(marks, path[:, k], at) for k in range(2)], 1)
        centers = [surf(u, v) for u, v in line]
        rows = []
        for i, (u, v) in enumerate(line):
            a, b = (centers[i - 1 if i else -2][0], centers[(i + 1) % steps][0]) if closed else (centers[max(0, i - 1)][0], centers[min(steps, i + 1)][0])
            n = centers[i][1]
            across = unit(np.cross(unit(b - a), n))
            go = self.shift(surf, u, v)
            h = half[min(len(half) - 1, i)] if hasattr(half, '__len__') else call(half, i / steps)
            top = call(lift, i / steps)
            rows.append([go(across * h * k, e) for k, e in ((-1, sink), (-round_, top), (round_, top), (1, sink))])
        ids = [[self.add(q[0], q[2]) for q in row] for row in rows]
        for i in range(steps):
            for k in range(3): self.quad(ids[i][k], ids[i + 1][k], ids[i + 1][k + 1], ids[i][k + 1], call(slot, (i + 0.5) / steps, k), rows[i][k][1] + rows[i + 1][k + 1][1] + ((rows[i][k][0] - rows[i][3 - k][0]) * 12 if k != 1 else 0))
        if ends and not closed:
            for i, j in ((0, 1), (steps, steps - 1)): self.quad(*ids[i], call(slot, i / steps, 1), centers[i][0] - centers[j][0])
        return line

    def bow(self, c, rot, size, slot, w, knot=None, droop=0.15, flat_=0.45, tails=0.0, tail_slot=None, tail_w=None, spread=0.5, sides=8):
        c = np.asarray(c, float)
        for way in (-1, 1):
            path = [c + rot @ np.array((way * size * t, size * (0.05 * math.sin(t * 3) - droop * t * t), 0.02 * size)) for t in (0.05, 0.25, 0.55, 0.85, 1.05, 1.13)]
            self.tube(path, [size * k for k in (0.12, 0.27, 0.44, 0.5, 0.36, 0.14)], slot, w, sides, rot @ np.array((0, 0, 1.0)), flat_)
            if tails:
                go = [c + rot @ np.array((way * tails * spread * t, -tails * t, size * (0.12 + 0.1 * math.sin(t * 5)))) for t in (0.0, 0.3, 0.65, 1.0)]
                self.ribbon(go, rot @ np.array((0, 0, 1.0)), [size * k for k in (0.12, 0.2, 0.25, 0.27)], tail_slot or slot, tail_w if tail_w is not None else w, 0.007)
        self.blob(c + rot @ np.array((0, 0, size * 0.12)), (size * 0.2, size * 0.24, size * 0.2), knot or slot, w, rot, 2.6, 2.4, 5, 8)

    def spike(self, c, normal, along, height, length, width, slot, w, lean=0.3, rings=3, sides=8, blunt=0.0):
        normal, along = unit(normal), np.asarray(along, float)
        along = unit(along - normal * (along @ normal))
        across = np.cross(normal, along)
        c = np.asarray(c, float)
        start, stack = len(self.faces), []
        for i in range(rings):
            t = i / rings
            k = (1 - t) ** (0.8 if blunt else 1.0)
            if blunt: k = math.sqrt(max(0, 1 - t * t))
            mid = c + normal * height * t + along * lean * height * t * t
            stack.append([self.add(mid + along * math.cos(math.tau * j / sides) * length * k + across * math.sin(math.tau * j / sides) * width * k, w) for j in range(sides)])
        tip = self.add(c + normal * height + along * lean * height, w)
        for a, b in zip(stack, stack[1:]):
            for j in range(sides):
                m = (j + 1) % sides
                self.faces.append((a[j], a[m], b[m], slot))
                self.faces.append((a[j], b[m], b[j], slot))
        for j in range(sides): self.faces.append((stack[-1][j], stack[-1][(j + 1) % sides], tip, slot))
        self.outward(start)

    def leaf(self, c, normal, along, length, width, slot, w, raise_=0.35, fold=0.25, under=None, droop=0.0):
        normal, along = unit(normal), np.asarray(along, float)
        along = unit(along - normal * (along @ normal) + normal * raise_)
        across = unit(np.cross(normal, along))
        up = np.cross(along, across)
        if up @ normal < 0: up = -up
        c = np.asarray(c, float)
        a = self.add(c, w)
        l = self.add(c + along * length * 0.42 + across * width + up * width * fold, w)
        r = self.add(c + along * length * 0.42 - across * width + up * width * fold, w)
        m = self.add(c + along * length * 0.45 - up * width * 0.1, w)
        t = self.add(c + along * length - up * droop * length, w)
        for tri in ((a, l, m), (l, t, m), (t, r, m), (r, a, m)): self.tri(*tri, slot, normal + along * 0.01)
        self.tri(a, l, t, under or slot, -up)
        self.tri(a, t, r, under or slot, -up)

    def shoe(self, side, levels, slot, sides=20, sole=None, z_split=0.112):
        rings = []
        foot, toes, shin = 'Foot' + tag(side), 'Toes' + tag(side), 'Shin' + tag(side)
        for y, back, front, half, q, *more in levels:
            c = (back + front) / 2 if not more else more[0]
            ring = []
            for k in range(sides):
                a = math.tau * k / sides
                s, co = float(power(math.sin(a), q)), float(power(math.cos(a), q))
                z = c + (front - c if co > 0 else c - back) * co
                x = half * s * (1 - 0.1 * max(0, co)) if y < 0.1 else half * s
                skin = blend(foot, toes, smooth(z_split, z_split + 0.05, z)) if y < 0.075 else blend(foot, shin, smooth(0.07, 0.17, y))
                if y > 0.2: skin = leg_station(side, y)[4]
                ring.append(self.add((side * (0.135 + x), y, z), skin))
            rings.append(ring)
        for i, (a, b) in enumerate(zip(rings, rings[1:])):
            y = (levels[i][0] + levels[i + 1][0]) / 2
            for k in range(sides):
                m = (k + 1) % sides
                mid = (self.points[a[k]] + self.points[b[m]]) / 2
                inside = np.array((side * 0.135, mid[1], (levels[i][1] + levels[i][2]) / 2))
                out = mid - inside
                if abs(levels[i][0] - levels[i + 1][0]) < 0.0035: out = np.array((0, 1.0, 0)) if (levels[i][3] > levels[i + 1][3]) else np.array((0, -1.0, 0))
                self.quad(a[k], a[m], b[m], b[k], call(slot, y, 360 * (k + 0.5) / sides), out)
        y = levels[0][0]
        mid = self.add((side * 0.135, y, (levels[0][1] + levels[0][2]) / 2), foot)
        self.fan(rings[0], mid, call(sole or slot, y, 0) if callable(sole or slot) else (sole or slot), (0, -1, 0))
        return rings

    def glove(self, slot, grow=0.004, high=0.80, slot_at=None):
        body = library['Body', 0]
        keep = [t for t in body['t'] if all(slot_of(body['uv'][k]) == 0 for k in t) and body['p'][t][:, 1].max() < high and abs(body['p'][t][:, 0]).min() > 0.2 and body['p'][t][:, 1].min() > 0.4]
        ids, seen = {}, {}
        normals = {}
        for t in keep:
            n = np.cross(body['p'][t[1]] - body['p'][t[0]], body['p'][t[2]] - body['p'][t[0]])
            if n @ body['n'][t].sum(0) < 0: n = -n
            for k in t:
                key = tuple(np.round(body['p'][k], 4))
                normals[key] = normals.get(key, 0) + n
        for t in keep:
            tri = []
            for k in t:
                key = tuple(np.round(body['p'][k], 4))
                if key not in ids: ids[key] = self.add(body['p'][k] + unit(normals[key]) * grow, body['w'][k])
                tri.append(ids[key])
            self.tri(*tri, call(slot_at, np.mean([self.points[i] for i in tri], 0)) if slot_at else slot, body['n'][t].sum(0))
        return len(keep)

    def cloak(self, angles, heights, radius, slot, thick=0.006, back=None, skin=None, edge=None, closed=False):
        grid = [[radius(a, y) for y in call(heights, a)] for a in angles]
        return self.sheet(grid, skin or drape, slot, thick, back, edge, closed)

    def finish(self):
        p = np.array(self.points)
        f = np.array([x[:3] for x in self.faces])
        names = [x[3] for x in self.faces]
        raw = np.cross(p[f[:, 1]] - p[f[:, 0]], p[f[:, 2]] - p[f[:, 0]])
        size = np.linalg.norm(raw, axis=1)
        good = size > 1e-9
        f, raw, names = f[good], unit(raw[good]), [n for n, g in zip(names, good) if g]
        angles = np.zeros(f.shape)
        for k in range(3):
            a, b = unit(p[f[:, (k + 1) % 3]] - p[f[:, k]]), unit(p[f[:, (k + 2) % 3]] - p[f[:, k]])
            angles[:, k] = np.arccos(np.clip(np.sum(a * b, 1), -1, 1))
        near = [[] for _ in range(len(p))]
        for t in range(len(f)):
            for k in range(3): near[f[t, k]].append((t, angles[t, k]))
        limit = math.cos(math.radians(self.crease))
        table, points, normals, weights, tris = {}, [], [], [], []
        skins = np.array(self.skins)
        for t in range(len(f)):
            row = []
            for k in range(3):
                v = f[t, k]
                n = np.zeros(3)
                for other, a in near[v]:
                    if raw[other] @ raw[t] >= limit: n += raw[other] * a
                n = unit(n) if n @ n > 1e-8 else raw[t]
                key = (v, names[t], *np.round(n * 63).astype(int))
                if key not in table:
                    table[key] = len(points)
                    points.append(p[v])
                    normals.append(n)
                    weights.append(skins[v])
                row.append(table[key])
            tris.append(row)
        w = np.array(weights)
        order = np.argsort(-w, 1)[:, 4:]
        np.put_along_axis(w, order, 0, 1)
        w /= w.sum(1, keepdims=True)
        return dict(p=np.array(points), n=np.array(normals), w=w, t=np.array(tris), s=names)


def drape(p, leg=0.8, top=0.88, low=0.66, spread=0.09, knee=1.0):
    x, y, z = p
    if y > 0.93: return torso_skin(p)
    down = (1 - smooth(low, top, y)) * leg
    right = float(smooth(-spread, spread, x))
    high = float(smooth(0.6, 0.74, y))
    shin = (1 - float(smooth(0.34, 0.5, y))) * knee
    out = blend('Hips', 'Torso', smooth(0.875, 1.03, y)) * (1 - down)
    for side, share in (('L', 1 - right), ('R', right)):
        part = one('Leg' + side) * (1 - high) + one('Thigh' + side) * high
        out += (part * (1 - shin) + one('Shin' + side) * shin) * down * share
    return out


def text(value):
    raw = value.encode('utf8')
    return struct.pack('<i', len(raw)) + raw


def write_model(path, sets):
    out = bytearray()
    parts = 0
    for prefix, mesh in sets:
        for slot in sorted(set(mesh['s'])):
            tris = mesh['t'][[i for i, s in enumerate(mesh['s']) if s == slot]]
            used, index = np.unique(tris, return_inverse=True)
            index = index.reshape(-1)
            out += text(prefix + ';' + slot) + text('') + struct.pack('<3f', 0, 0, 0) + struct.pack('<iiii', len(used), len(index), 1, bone_count) + text('White')
            for name in bone_names: out += text(name)
            for k in used: out += struct.pack('<6fi', *mesh['p'][k], *mesh['n'][k], 0)
            out += struct.pack('<%di' % len(index), *index)
            for k in used:
                w = mesh['w'][k]
                top = np.argsort(-w)[:4]
                out += struct.pack('<4i4f', *[int(b) if w[b] > 0 else 0 for b in top], *[float(w[b]) for b in top])
            parts += 1
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, 'wb').write(b'ILHM' + struct.pack('<ii', 1, parts) + bytes(out))


def slot_uv(slot): return ((896 + (slot % 16 + 0.5) * 8) / 1024, (384 + (slot // 16 + 0.5) * 8) / 768)


def patch_library(path, extra):
    data = open(library_path, 'rb').read()
    at = 4
    for _ in range(3): at += 4 + struct.unpack_from('<i', data, at)[0] * 12
    total = struct.unpack_from('<i', data, at)[0]
    table = at + 4
    body = table + total * 14
    shift = len(extra) * 14
    head = bytearray(data[:at] + struct.pack('<i', total + len(extra)))
    for i in range(total):
        g, v, vertices, indices, offset = struct.unpack_from('<BBiii', data, table + i * 14)
        head += struct.pack('<BBiii', g, v, vertices, indices, offset + shift)
    place, tail = len(data) + shift, bytearray()
    for group, variant, mesh in extra:
        n = len(mesh['p'])
        tone = np.zeros(n, int)
        for t, s in zip(mesh['t'], mesh['s']): tone[t] = slot_names[s]
        rows = np.zeros(n, kind_of)
        rows['p'] = np.round(mesh['p'] * 12000)
        rows['n'] = np.round(mesh['n'] * 127)
        rows['uv'] = np.round(np.array([slot_uv(int(s)) for s in tone]) * 65535)
        top = np.argsort(-mesh['w'], 1)[:, :4]
        rows['b'], rows['w'] = top, np.round(np.take_along_axis(mesh['w'], top, 1) * 255)
        chunk = rows.tobytes() + mesh['t'].astype('<u2').tobytes()
        head += struct.pack('<BBiii', group, variant, n, mesh['t'].size, place)
        place += len(chunk)
        tail += chunk
    open(path, 'wb').write(bytes(head) + data[body:] + bytes(tail))
