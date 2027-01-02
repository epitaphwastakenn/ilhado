import math, os, struct, sys
import numpy as np
from PIL import Image
from scipy.interpolate import PchipInterpolator
from scipy.ndimage import gaussian_filter, distance_transform_edt

here = os.path.dirname(os.path.abspath(__file__))
root = os.path.dirname(here)
modelos = os.path.join(root, 'Assets/Ilhado/Modelos/PESCA')
arte = os.path.join(root, 'Assets/Ilhado/Art/Pesca')
shots = os.path.join(root, 'shots/peixes')
wide, high, columns, rows = 1024, 512, 2, 8
patch = 128
tau = math.tau


def curve(points):
    p = np.array(points, float)
    return PchipInterpolator(p[:, 0], p[:, 1], extrapolate=True)


def rgb(value):
    if isinstance(value, str): return np.array([int(value[i:i + 2], 16) for i in (0, 2, 4)], float) / 255
    return np.array(value, float)


def smooth(a, b, x):
    k = np.clip((x - a) / (b - a), 0, 1)
    return k * k * (3 - 2 * k)


def blend(base, color, k):
    return base + (rgb(color) - base) * np.asarray(k)[..., None]


def ramp(u, stops):
    out = np.zeros(u.shape + (3,))
    keys = np.array([s[0] for s in stops], float)
    cols = np.array([rgb(s[1]) for s in stops])
    for i in range(3): out[..., i] = np.interp(u, keys, cols[:, i])
    return out


def noise(shape, scale, seed):
    field = gaussian_filter(np.random.default_rng(seed).normal(size=shape), scale, mode='wrap')
    return field / (np.abs(field).max() + 1e-9)


class Mesh:
    def __init__(self):
        self.p, self.t, self.f, self.names = [], [], [], []

    def closed(self, points, uvs, faces, name):
        points = np.array(points, float)
        tris = []
        for f in faces:
            for i in range(1, len(f) - 1): tris.append((f[0], f[i], f[i + 1]))
        tris = np.array(tris)
        a, b, c = (points[tris[:, i]] for i in range(3))
        area = np.linalg.norm(np.cross(b - a, c - a), axis=1)
        tris = tris[area > 1e-12]
        edges = {}
        for t in tris:
            for i in range(3):
                e = (t[i], t[(i + 1) % 3])
                edges[e] = edges.get(e, 0) + 1
        for (i, j), n in edges.items():
            if n != 1 or edges.get((j, i), 0) != 1: raise ValueError('%s: aresta aberta ou virada %s %s' % (name, points[i].round(4), points[j].round(4)))
        a, b, c = (points[tris[:, i]] for i in range(3))
        if np.einsum('ij,ij->i', a, np.cross(b, c)).sum() < 0: tris = tris[:, [0, 2, 1]]
        base = sum(len(q) for q in self.p)
        self.p.append(points), self.t.append(np.array(uvs, float)), self.f.append(tris + base), self.names.append(name)

    def done(self, sharp=50):
        p, t, f = np.concatenate(self.p), np.concatenate(self.t), np.concatenate(self.f)
        a, b, c = (p[f[:, i]] for i in range(3))
        n = np.cross(b - a, c - a)
        flat = n / np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-12)
        around = [[] for _ in p]
        for i, tri in enumerate(f):
            for v in tri: around[v].append(i)
        limit = math.cos(math.radians(sharp))
        seen, points, normals, uvs, faces = {}, [], [], [], []
        for i, tri in enumerate(f):
            corner = []
            for v in tri:
                near = [j for j in around[v] if flat[j] @ flat[i] > limit]
                m = n[near].sum(0)
                m = m / max(np.linalg.norm(m), 1e-12)
                key = (int(v),) + tuple(np.round(m, 3))
                if key not in seen:
                    seen[key] = len(points)
                    points.append(p[v]), normals.append(m), uvs.append(t[v])
                corner.append(seen[key])
            faces.append(corner)
        return np.array(points), np.array(normals), np.array(uvs), np.array(faces)


def grid_closed(front, back, uvf, uvb):
    n, m = len(front), len(front[0])
    points, uvs, faces, ids = [], [], [], {}
    for side, (g, u) in enumerate(((front, uvf), (back, uvb))):
        for i in range(n):
            for j in range(m):
                edge = i in (0, n - 1) or j in (0, m - 1)
                key = (0 if edge else side, i, j)
                if key not in ids:
                    ids[key] = len(points)
                    points.append((np.array(front[i][j]) + np.array(back[i][j])) / 2 if edge else g[i][j])
                    uvs.append(u[i][j])
    at = lambda s, i, j: ids[(0 if i in (0, n - 1) or j in (0, m - 1) else s, i, j)]
    for i in range(n - 1):
        for j in range(m - 1):
            turn = (i, j) in ((n - 2, 0), (0, m - 2))
            for s in (0, 1):
                quad = [at(s, i, j), at(s, i + 1, j), at(s, i + 1, j + 1), at(s, i, j + 1)]
                if turn: quad = quad[1:] + quad[:1]
                faces.append(tuple(quad if s == 0 else [quad[0], quad[3], quad[2], quad[1]]))
    return points, uvs, faces


def fill(canvas, mask, attrs, tri, values):
    lo, hi = np.floor(tri.min(0)).astype(int) - 1, np.ceil(tri.max(0)).astype(int) + 2
    lo = np.maximum(lo, 0)
    hi = np.minimum(hi, [mask.shape[1], mask.shape[0]])
    if (hi <= lo).any(): return
    x, y = np.meshgrid(np.arange(lo[0], hi[0]) + 0.5, np.arange(lo[1], hi[1]) + 0.5)
    (ax, ay), (bx, by), (cx, cy) = tri
    d = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
    if abs(d) < 1e-9: return
    wa = ((by - cy) * (x - cx) + (cx - bx) * (y - cy)) / d
    wb = ((cy - ay) * (x - cx) + (ax - cx) * (y - cy)) / d
    wc = 1 - wa - wb
    inside = (wa > -0.03) & (wb > -0.03) & (wc > -0.03)
    box = np.s_[lo[1]:hi[1], lo[0]:hi[0]]
    for k in range(attrs.shape[2]):
        v = wa * values[0][k] + wb * values[1][k] + wc * values[2][k]
        attrs[box + (k,)] = np.where(inside, v, attrs[box + (k,)])
    mask[box] |= inside


class Fish:
    def __init__(self, name, length, up, low, thick, paint, body=0.8, eye=(0.12, 0.3, 0.05), iris=('d8b84a', '8a6a20'), fins=(), tail=None, side_fin=None, belly_fin=None, extra=None, square=1.0, glow=None, bend=0.03, seed=1):
        self.__dict__.update(locals())
        self.up, self.low, self.thick = curve(up), curve(low), curve(thick)
        self.scale = min((wide - patch - 24) / 1.0, 1e9)
        self.mesh = Mesh()
        self.fin_list = []

    def x(self, t): return 0.5 - self.body * np.asarray(t, float)

    def uv(self, x, z):
        return np.array([(0.5 - x) * self.scale + 10, high * self.middle - z * self.scale])

    def build(self):
        self.middle = 0.5
        self.assemble()
        reach = max(np.abs(np.where(t[:, 0] < wide - patch, t[:, 1] - high / 2, 0)).max() for t in self.mesh.t)
        if reach <= high / 2 - 10: return
        self.scale *= (high / 2 - 11) / reach
        self.mesh = Mesh()
        self.assemble()

    def assemble(self):
        self.paint_fins, self.eyes = [], []
        self.trunk()
        for f in self.fins: self.flat_fin(**f)
        self.tail_kind = self.tail.get('kind') if self.tail else None
        if self.tail: self.caudal(**self.tail)
        if self.side_fin: self.pair_fin(patch_row=1, **self.side_fin)
        if self.belly_fin: self.pair_fin(patch_row=2, **self.belly_fin)
        if self.eye: self.eyeball(*self.eye)
        if self.extra: self.extra(self)

    def trunk(self):
        rings, sides = 30, 20
        ts = np.concatenate([[0.0, 0.012, 0.03], np.linspace(0.06, 1, rings - 3)])
        points, uvs, faces = [], [], []
        for t in ts:
            u, l, w = float(self.up(t)), float(self.low(t)), float(self.thick(t)) * (0.4 if t == 1 else 1)
            for k in range(sides):
                a = tau * k / sides
                s, c = math.sin(a), math.cos(a)
                z = (u if s > 0 else l) * s
                y = w * math.copysign(abs(c) ** self.square, c)
                points.append((self.x(t), y, z)), uvs.append(self.uv(self.x(t), z))
        for i in range(len(ts) - 1):
            for k in range(sides):
                n = (k + 1) % sides
                faces.append((i * sides + k, i * sides + n, (i + 1) * sides + n, (i + 1) * sides + k))
        for ring, order in ((0, -1), (len(ts) - 1, 1)):
            mid = len(points)
            row = [ring * sides + k for k in range(sides)]
            c = np.mean([points[i] for i in row], axis=0)
            c[0] += 0.004 if ring == 0 else -0.004
            points.append(tuple(c)), uvs.append(self.uv(c[0], c[2]))
            for k in range(sides):
                a, b = row[k], row[(k + 1) % sides]
                faces.append((mid, b, a) if order < 0 else (mid, a, b))
        self.mesh.closed(points, uvs, faces, 'corpo')

    def sheet(self, base, tips, half, name, uv_of, kind, levels=(0, 0.3, 0.68, 1.0)):
        base, tips = np.array(base, float), np.array(tips, float)
        n = len(base)
        front, back, uf = [], [], []
        way = np.zeros(3)
        for i in range(n):
            j, k = max(0, i - 1), min(n - 1, i + 1)
            way += np.cross(base[k] - base[j] + (tips[k] - tips[j]) * 0.5, tips[i] - base[i])
        way /= np.linalg.norm(way)
        for i in range(n):
            ridge = 1.0 if i % 2 == 0 else 0.45
            rowf, rowb, rowu = [], [], []
            for s in levels:
                q = base[i] + (tips[i] - base[i]) * s
                h = half * (1 - s) ** 0.7 * ridge + half * 0.06
                rowf.append(q + way * h), rowb.append(q - way * h), rowu.append(uv_of(q, i / (n - 1), s))
            front.append(rowf), back.append(rowb), uf.append(rowu)
        points, uvs, faces = grid_closed(front, back, uf, uf)
        self.mesh.closed(points, uvs, faces, name)
        self.paint_fins.append((np.array(uf), n, len(levels), kind, levels))

    def flat_fin(self, a, b, shape, side=1, lean=0.35, spread=0.25, n=13, kind=None, sink=0.8, jag=0.0, name='nadadeira'):
        heights = curve(shape)
        base, tips = [], []
        for i in range(n):
            k = i / (n - 1)
            t = a + (b - a) * k
            edge = float(self.up(t)) if side > 0 else -float(self.low(t))
            h = float(heights(k)) * (1 - (jag if i % 2 else 0))
            x = float(self.x(t))
            base.append((x, 0, edge * sink)), tips.append((x - h * (lean + spread * k), 0, edge + side * h))
        self.sheet(base, tips, max(0.006, float(self.thick((a + b) / 2)) * 0.12), name, lambda q, k, s: self.uv(q[0], q[2]), kind)

    def caudal(self, reach, span, notch, power=1.4, n=17, kind=None, drop=0.0, jag=0.0):
        x0 = float(self.x(0.95))
        h = (float(self.up(0.97)) + float(self.low(0.97))) / 2 * 0.9
        base, tips = [], []
        for i in range(n):
            u = 1 - 2 * i / (n - 1)
            depth = reach * (1 - notch * (1 - abs(u) ** power)) * (1 - (jag if i % 2 else 0))
            if notch < 0: depth = reach * (1 + notch * abs(u) ** 2.2)
            base.append((x0, 0, u * h)), tips.append((x0 - 0.05 * self.body - depth, 0, u * span + drop * depth))
        self.sheet(base, tips, max(0.007, float(self.thick(0.96)) * 0.55), 'cauda', lambda q, k, s: self.uv(q[0], q[2]), kind)

    def pair_fin(self, t, z, long, tall, patch_row, out=0.42, lean=0.25, n=9, kind=None, point=0.35):
        for s in (1, -1):
            u, l, w = float(self.up(t)), float(self.low(t)), float(self.thick(t))
            v = z / (u if z > 0 else l) if abs(z) > 0 else 0
            y = w * math.sqrt(max(0.05, 1 - min(0.97, v * v))) * s
            base, tips = [], []
            for i in range(n):
                k = i / (n - 1)
                size = long * (1 - (1 - point) * k ** 1.1) * (0.8 + 0.2 * math.sin(math.pi * min(1, k + 0.35)))
                b = np.array((float(self.x(t)) - k * tall * 0.12, y * 0.72, z - k * tall * 0.42 + tall * 0.2))
                way = np.array((-1.0, s * out, -lean - k * 0.75))
                base.append(b), tips.append(b + way / np.linalg.norm(way) * size)
            origin = np.array([wide - patch + 6, patch_row * patch + 6.0])
            self.sheet(base, tips, 0.006, 'par', lambda q, k, g, o=origin: o + np.array([g, k]) * (patch - 12), kind)

    def eyeball(self, t, v, size):
        u, l, w = float(self.up(t)), float(self.low(t)), float(self.thick(t))
        z = v * (u if v > 0 else l)
        origin = np.array([wide - patch / 2, patch / 2.0])
        for s in (1, -1):
            slope = (float(self.thick(t + 0.02)) - float(self.thick(t - 0.02))) / (0.04 * self.body)
            normal = np.array([slope * 0.8, s * math.sqrt(max(0.1, 1 - v * v)), v * 0.7 * w / max(u, 0.01) * 2])
            normal /= np.linalg.norm(normal)
            c = np.array([float(self.x(t)), s * w * math.sqrt(max(0.05, 1 - v * v)) ** self.square, z]) - normal * size * 0.22
            a = np.cross(normal, (0, 0, 1.0))
            a /= np.linalg.norm(a)
            b = np.cross(normal, a)
            n, rings = 14, [(1.0, -0.25), (1.0, 0.1), (0.86, 0.38), (0.55, 0.6)]
            points, uvs, faces = [], [], []
            for r, lift in rings:
                for k in range(n):
                    g = tau * k / n
                    points.append(c + (a * math.cos(g) + b * math.sin(g)) * r * size + normal * lift * size)
                    q = a * math.cos(g) + b * math.sin(g)
                    uvs.append(origin + np.array([-q[0], -q[2]]) * r * (patch / 2 - 6))
            for i in range(len(rings) - 1):
                for k in range(n): faces.append((i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k))
            for i, lift in ((0, -0.25), (len(rings) - 1, 0.68)):
                m = len(points)
                points.append(c + normal * lift * size), uvs.append(origin)
                for k in range(n): faces.append((m, i * n + (k + 1) % n, i * n + k) if i == 0 else (m, i * n + k, i * n + (k + 1) % n))
            self.mesh.closed(points, uvs, faces, 'olho')

    def tube(self, path, radius, spot, sides=7, name='tubo'):
        path = np.array(path, float)
        points, uvs, faces = [], [], []
        up = None
        for i, p in enumerate(path):
            way = path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]
            way /= np.linalg.norm(way)
            if up is None: up = np.cross(way, (0.3, 1, 0.2))
            up = up - way * (up @ way)
            up /= np.linalg.norm(up)
            side = np.cross(way, up)
            r = radius[i] if hasattr(radius, '__len__') else radius
            for k in range(sides): points.append(p + (up * math.cos(tau * k / sides) + side * math.sin(tau * k / sides)) * r), uvs.append(spot)
        for i in range(len(path) - 1):
            for k in range(sides): faces.append((i * sides + k, i * sides + (k + 1) % sides, (i + 1) * sides + (k + 1) % sides, (i + 1) * sides + k))
        faces.append(tuple(reversed(range(sides)))), faces.append(tuple(range((len(path) - 1) * sides, len(path) * sides)))
        self.mesh.closed(points, uvs, faces, name)

    def spike(self, at, normal, r, h, spot, sides=5):
        a = np.cross(normal, (0.31, 0.2, 0.93))
        a /= np.linalg.norm(a)
        b = np.cross(normal, a)
        points = [at - normal * r + (a * math.cos(tau * k / sides) + b * math.sin(tau * k / sides)) * r for k in range(sides)] + [at + normal * h]
        faces = [(k, (k + 1) % sides, sides) for k in range(sides)] + [tuple(reversed(range(sides)))]
        self.mesh.closed(points, [spot] * (sides + 1), faces, 'espinho')

    def picture(self):
        x, y = np.meshgrid(np.arange(wide) + 0.5, np.arange(high) + 0.5)
        t = (x - 10) / self.scale / self.body
        z = (high * self.middle - y) / self.scale
        c = np.clip(t, 0, 1)
        u = np.where(z > 0, z / np.maximum(self.up(c), 1e-3), z / np.maximum(self.low(c), 1e-3))
        self.px, self.py, self.pz = x, y, z
        color = self.paint(self, np.clip(t, -0.02, 1.02), np.clip(u, -1, 1), z)
        glow = np.zeros((high, wide))
        if self.glow is not None: glow = self.glow(self, t, u, z)
        for uvs, n, m, kind, levels in self.paint_fins:
            mask = np.zeros((high, wide), bool)
            attrs = np.zeros((high, wide, 2))
            for i in range(n - 1):
                for j in range(m - 1):
                    q = [(uvs[a][b], (a / (n - 1), levels[b])) for a, b in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))]
                    for tri in ((0, 1, 2), (0, 2, 3)): fill(None, mask, attrs, np.array([q[k][0] for k in tri]), [q[k][1] for k in tri])
            body = (np.abs(u) < 0.985) & (t < 1.0) & (t > 0) & (x < wide - patch)
            mask &= ~body
            grown = distance_transform_edt(~mask, return_indices=True)
            near = (grown[0] < 7) & ~body
            k, s = (attrs[..., i][tuple(grown[1])] for i in (0, 1))
            tone, shine = self.fin_paint(kind, k, s, n)
            color[near] = tone[near]
            if kind is self.tail_kind:
                k = smooth(0.9, 0.985, t + 0.035 * np.sin(u * 9) * (np.abs(u) < 1)) * body
                color = color + (tone - color) * k[..., None]
            glow[near] = shine[near]
        if self.eye: self.eye_paint(color, glow)
        self.color, self.light = np.clip(color, 0, 1) * 0.86, np.clip(glow, 0, 1)

    def fin_paint(self, kind, k, s, n):
        kind = kind or {}
        a, b = rgb(kind.get('base', '808080')), rgb(kind.get('tip', kind.get('base', 'a0a0a0')))
        rays = kind.get('rays', 14)
        out = a + (b - a) * (np.clip(s, 0, 1) ** kind.get('fade', 0.8))[..., None]
        wave = 0.5 + 0.5 * np.cos(tau * k * rays)
        split = 0.5 + 0.5 * np.cos(tau * k * rays * 2)
        line = np.where(s > 0.55, np.maximum(wave, split * smooth(0.55, 0.8, s)), wave)
        out = out * (0.78 + 0.34 * line ** 2.2)[..., None]
        if 'rim' in kind: out = blend(out, kind['rim'], smooth(0.8, 0.9, s))
        if 'dots' in kind:
            tone, across, along = kind['dots']
            g = np.cos(tau * k * across + (np.floor(s * along) % 2) * math.pi) * 0.5 + 0.5
            h = np.sin(math.pi * ((s * along) % 1))
            out = blend(out, tone, smooth(0.62, 0.78, g * h))
        if 'bars' in kind:
            tone, count = kind['bars']
            out = blend(out, tone, smooth(0.15, 0.5, np.sin(tau * s * count)) * 0.8)
        return out, np.full(s.shape, kind.get('glow', 0.0)) * (0.35 + 0.65 * line)

    def eye_paint(self, color, glow):
        box = np.s_[0:patch, wide - patch:wide]
        x, y = np.meshgrid(np.arange(patch) + 0.5 - patch / 2, np.arange(patch) + 0.5 - patch / 2)
        r = np.hypot(x, y) / (patch / 2 - 6)
        a = np.arctan2(y, x)
        out = np.ones((patch, patch, 3)) * rgb(self.iris[0])
        out = blend(out, self.iris[1], smooth(0.5, 0.95, r) * 0.9 + 0.12 * np.sin(a * 17) * (r < 0.95))
        out = blend(out, 'f4ead0', smooth(0.04, 0.0, np.abs(r - 0.56)) * 0.45)
        out = blend(out, '0b0c10', smooth(0.54, 0.49, np.hypot(x * 1.0, y * 0.94) / (patch / 2 - 6)))
        out = blend(out, '14161a', smooth(0.86, 0.95, r))
        out = blend(out, 'ffffff', smooth(0.15, 0.09, np.hypot(x + 13, y + 15) / (patch / 2 - 6)))
        out = blend(out, 'cfe4f0', smooth(0.09, 0.04, np.hypot(x - 12, y - 14) / (patch / 2 - 6)) * 0.6)
        color[box] = out
        if len(self.iris) > 2: glow[box] = self.iris[2] * smooth(0.5, 0.56, r) * smooth(0.95, 0.85, r)

    def scales(self, color, size=11.0, force=0.16, start=0.24, belly=-0.8, light=0.6):
        x, y = self.px, self.py
        row = np.floor(y / (size * 0.5))
        out, best = np.zeros(x.shape), np.full(x.shape, -1.0)
        t = (x - 10) / self.scale / self.body
        for shift in (0, 1, 2):
            r = row + shift - 1
            cy = (r + 0.5) * size * 0.5
            cx = (np.floor(x / size - (r % 2) * 0.5) + 0.5 + (r % 2) * 0.5) * size
            for dx in (-size, 0, size):
                d = np.hypot((x - cx - dx) * 0.92, y - cy) / (size * 0.62)
                front = -(cx + dx)
                inside = d < 1
                take = inside & ((best < 0) | (front > self.order if hasattr(self, 'order') else inside))
                self.order = np.where(take, front, getattr(self, 'order', np.full(x.shape, -1e9)))
                out = np.where(take, d, out)
                best = np.where(take, 1, best)
        del self.order
        edge = smooth(0.72, 1.0, out)
        hot = smooth(0.62, 0.2, out)
        u = np.where(self.pz > 0, 1.0, self.pz / np.maximum(self.low(np.clip(t, 0, 1)), 1e-3))
        k = smooth(start, start + 0.05, t) * smooth(1.0, 0.92, t) * smooth(belly - 0.12, belly + 0.15, u)
        return color * (1 - edge * force * k + hot * force * light * k)[..., None]

    def head(self, color, t, u, gill=0.23, mouth=(0.0, -0.05, 0.075, -0.3), dark='20242a', face=None, lip=None):
        z = self.pz
        if face is not None: color = blend(color, face, smooth(gill + 0.012, gill - 0.02, t + 0.05 * u * u) * 0.8)
        edge = t + 0.055 * (u + 0.1) ** 2 - gill
        color = blend(color, dark, smooth(0.008, 0.0, np.abs(edge)) * 0.55 * smooth(0.98, 0.7, np.abs(u)))
        color = color * (1 - 0.22 * (smooth(0.05, 0.0, edge) * (edge > 0)))[..., None]
        color = color * (1 + 0.1 * smooth(0.03, 0.0, np.abs(edge + 0.02)))[..., None]
        inner = t + 0.05 * (u + 0.15) ** 2 - gill * 0.78
        color = blend(color, dark, smooth(0.004, 0.0, np.abs(inner)) * 0.28 * smooth(0.55, 0.3, np.abs(u + 0.12)))
        t0, u0, t1, u1 = mouth
        k = np.clip((t - t0) / (t1 - t0), 0, 1)
        z0 = u0 * float(self.low(max(t0, 0.02))) if u0 < 0 else u0 * float(self.up(max(t0, 0.02)))
        z1 = u1 * float(self.low(t1)) if u1 < 0 else u1 * float(self.up(t1))
        line = z0 + (z1 - z0) * k ** 1.5
        reach = (t > t0 - 0.03) & (t < t1)
        if lip is not None: color = blend(color, lip, smooth(0.016, 0.009, np.abs(z - line)) * reach * 0.75)
        color = blend(color, '1a1216', smooth(0.0052, 0.002, np.abs(z - line)) * reach)
        return color

    def shade(self, color, t, u, belly=0.14, back=0.12):
        light = 1 - back * smooth(0.6, 1.0, u) - belly * smooth(-0.65, -1.0, u)
        return color * (light * (1 + 0.05 * noise((high, wide), 9, self.seed)))[..., None]

    def export(self, index):
        p, n, uv, f = self.mesh.done()
        t = np.clip((0.5 - p[:, 0]) / self.body, 0, 1.3)
        p, n = p.copy(), n.copy()
        p[:, 2] += self.bend * (t - 0.45) ** 2 * 2.2 - self.bend * 0.3
        p[:, 1] += self.bend * 0.7 * np.sin(t * 3.4)
        p *= self.length
        p[:, 1] -= p[:, 1].min()
        if (uv < 0).any() or (uv[:, 0] > wide).any() or (uv[:, 1] > high).any(): raise ValueError(self.name + ': pintura fora do quadro')
        a, b, c = (p[f[:, i]] for i in range(3))
        side = np.einsum('ij,ij->i', np.cross(b - a, c - a), n[f].sum(1))
        if (side <= 0).any(): raise ValueError('%s: %d faces viradas' % (self.name, (side <= 0).sum()))
        col, row = index % columns, index // columns
        q = np.empty_like(uv)
        q[:, 0] = (uv[:, 0] + col * wide) / (columns * wide)
        q[:, 1] = 1 - (uv[:, 1] + row * high) / (rows * high)
        self.out = (p, n, uv, q, f)
        return p, n, q, f


def write(path, parts):
    out = bytearray(b'ILHM' + struct.pack('<ii', 2, len(parts)))
    def text(v):
        raw = v.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)
    for name, p, n, q, f in parts:
        text(name), text('')
        out.extend(struct.pack('<3f', 0, 0, 0) + struct.pack('<iiii', len(p), f.size, 0, 0))
        rows_ = np.concatenate([p, n, q], axis=1).astype('<f4')
        out.extend(rows_.tobytes() + f.astype('<i4').tobytes())
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, 'wb').write(out)


def paleta():
    import re
    text = open(os.path.join(root, 'Assets/Ilhado/Scripts/Core/Palette.cs'), encoding='utf8').read()
    names = re.findall(r'\b([A-Za-z]\w*)\b', re.search(r'enum Swatch\s*\{(.*?)\}', text, re.S).group(1))
    values = re.findall(r'new Color32\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)', text.split('colors', 1)[1])
    return names[:len(values)], np.array(values[:len(names)], float) / 255


def write_plain(path, name, p, uv, f, texture):
    names, table = paleta()
    keep = [i for i, n in enumerate(names) if not n.startswith(('Water', 'Lume', 'Plaster', 'Cloth', 'Lamp', 'Glow', 'Laser'))]
    middle = uv[f].mean(1).astype(int)
    tone = texture[np.clip(middle[:, 1], 0, high - 1), np.clip(middle[:, 0], 0, wide - 1)]
    pick = np.argmin(((tone[:, None] - table[keep][None]) ** 2).sum(-1), axis=1)
    used = sorted(set(pick.tolist()))
    corners = p[f].reshape(-1, 3)
    a, b, c = (p[f[:, i]] for i in range(3))
    n = np.cross(b - a, c - a)
    n = np.repeat(n / np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-12), 3, axis=0)
    out = bytearray(b'ILHM' + struct.pack('<ii', 1, 1))
    for v in [name, '']:
        raw = v.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)
    out.extend(struct.pack('<3f', 0, 0, 0) + struct.pack('<iiii', len(corners), len(corners), len(used), 0))
    for i in used:
        raw = names[keep[i]].encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)
    row = np.zeros(len(corners), dtype=[('p', '<f4', 3), ('n', '<f4', 3), ('c', '<i4')])
    row['p'], row['n'], row['c'] = corners, n, np.repeat([used.index(i) for i in pick], 3)
    out.extend(row.tobytes() + np.arange(len(corners), dtype='<i4').tobytes())
    open(path, 'wb').write(out)


def render(p, n, uv, f, texture, size=(900, 520), turn=0.0, tilt=62.0, roll=0.0, scale=None):
    a, e, r = math.radians(turn), math.radians(tilt), math.radians(roll)
    fore = np.array([math.sin(a) * math.cos(e), math.sin(e), math.cos(a) * math.cos(e) * -1])
    right = np.cross((0, 0, 1.0) if tilt > 80 else (0, 1.0, 0), fore)
    if np.linalg.norm(right) < 1e-6: right = np.array((1.0, 0, 0))
    right /= np.linalg.norm(right)
    up = np.cross(fore, right)
    if tilt > 80: right, up = -right if right[0] < 0 else right, up
    q = np.stack([p @ right, p @ up, p @ fore], axis=1)
    lo, hi = q.min(0), q.max(0)
    k = scale or min(size[0] * 0.9 / (hi[0] - lo[0]), size[1] * 0.9 / (hi[1] - lo[1]))
    s = (q[:, :2] - (lo[:2] + hi[:2]) / 2) * k
    s[:, 0] += size[0] / 2
    s[:, 1] = size[1] / 2 - s[:, 1]
    image = np.ones((size[1], size[0], 3)) * np.array([0.42, 0.47, 0.52])
    depth = np.full((size[1], size[0]), -1e9)
    backs = np.zeros((size[1], size[0]), bool)
    sun = np.array([0.35, 0.8, 0.45]) / np.linalg.norm([0.35, 0.8, 0.45])
    face = np.cross(p[f[:, 1]] - p[f[:, 0]], p[f[:, 2]] - p[f[:, 0]])
    for i, tri in enumerate(f):
        v = s[tri]
        x0, y0 = np.maximum(np.floor(v.min(0)).astype(int), 0)
        x1, y1 = np.minimum(np.ceil(v.max(0)).astype(int) + 1, size)
        if x1 <= x0 or y1 <= y0: continue
        x, y = np.meshgrid(np.arange(x0, x1) + 0.5, np.arange(y0, y1) + 0.5)
        (ax, ay), (bx, by), (cx, cy) = v
        d = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
        if abs(d) < 1e-9: continue
        wa = ((by - cy) * (x - cx) + (cx - bx) * (y - cy)) / d
        wb = ((cy - ay) * (x - cx) + (ax - cx) * (y - cy)) / d
        w = np.stack([wa, wb, 1 - wa - wb], axis=-1)
        z = w @ q[tri, 2]
        hit = (w > -1e-4).all(-1) & (z > depth[y0:y1, x0:x1])
        if not hit.any(): continue
        depth[y0:y1, x0:x1][hit] = z[hit]
        bad = face[i] @ fore < 0
        backs[y0:y1, x0:x1][hit] = bad
        if bad:
            image[y0:y1, x0:x1][hit] = (1, 0, 1)
            continue
        t = w[hit] @ uv[tri]
        m = w[hit] @ n[tri]
        m /= np.linalg.norm(m, axis=1, keepdims=True)
        tx, ty = np.clip(t[:, 0], 0, texture.shape[1] - 1).astype(int), np.clip(t[:, 1], 0, texture.shape[0] - 1).astype(int)
        lit = 0.42 + 0.68 * np.clip(m @ sun, 0, 1)
        half = sun + fore
        half /= np.linalg.norm(half)
        image[y0:y1, x0:x1][hit] = texture[ty, tx] * lit[:, None] + (0.16 * np.clip(m @ half, 0, 1) ** 28)[:, None]
    solid = (backs[:-1, :-1] & backs[1:, :-1] & backs[:-1, 1:] & backs[1:, 1:]).sum()
    return np.clip(image, 0, 1), int(solid)
