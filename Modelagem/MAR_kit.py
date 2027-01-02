import math, os, struct, sys
import numpy as np
from PIL import Image
from scipy.interpolate import PchipInterpolator

here = os.path.dirname(os.path.abspath(__file__))
root = os.path.dirname(here)
fauna = os.path.join(root, 'Assets/Ilhado/Modelos/FAUNA')
tau = math.tau
rascunho = int(os.environ.get('RASCUNHO', '1'))


def vec(*v): return np.array(v, float)


def unit(v):
    v = np.asarray(v, float)
    return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-12)


def curva(points):
    p = np.array(points, float)
    f = [PchipInterpolator(p[:, 0], p[:, i]) for i in range(1, p.shape[1])]
    lo, hi = p[0, 0], p[-1, 0]
    if len(f) == 1: return lambda t: f[0](np.clip(t, lo, hi))
    return lambda t: np.stack([g(np.clip(t, lo, hi)) for g in f], -1)


def rgb(value):
    if isinstance(value, str): return np.array([int(value[i:i + 2], 16) for i in (0, 2, 4)], float) / 255
    return np.array(value, float)


def suave(a, b, x):
    k = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1)
    return k * k * (3 - 2 * k)


def mistura(base, color, k): return base + (rgb(color) - base) * np.asarray(k)[..., None]


def faixa(u, stops):
    keys, cols = np.array([s[0] for s in stops], float), np.array([rgb(s[1]) for s in stops])
    return np.stack([np.interp(u, keys, cols[:, i]) for i in range(3)], -1)


def sorteio(cell, seed):
    h = (cell[..., 0] * 374761393 + cell[..., 1] * 668265263 + cell[..., 2] * 2147483647 + seed * 974634777) & 0xffffffff
    h = ((h ^ (h >> 13)) * 1274126177) & 0xffffffff
    return ((h ^ (h >> 16)) & 0xffff) / 65535.0


def ruido(p, size, seed=0):
    q = np.asarray(p, float) / np.asarray(size, float)
    cell = np.floor(q).astype(np.int64)
    f = q - cell
    f = f * f * (3 - 2 * f)
    out = 0
    for i in range(8):
        d = np.array([i & 1, i >> 1 & 1, i >> 2 & 1])
        w = np.prod(np.where(d == 1, f, 1 - f), axis=-1)
        out = out + w * sorteio(cell + d, seed)
    return out * 2 - 1


def nuvem(p, size, seed=0, steps=4):
    size = np.asarray(size, float)
    total = sum(0.5 ** i for i in range(steps))
    return sum(ruido(p, size * 0.5 ** i, seed + i * 17) * 0.5 ** i for i in range(steps)) / total


def pintas(p, size, seed=0):
    q = np.asarray(p, float) / np.asarray(size, float)
    cell = np.floor(q).astype(np.int64)
    best, who = np.full(q.shape[:-1], 9.0), np.zeros(q.shape[:-1])
    for i in range(27):
        d = np.array([i % 3 - 1, i // 3 % 3 - 1, i // 9 - 1])
        c = cell + d
        spot = c + 0.2 + 0.6 * np.stack([sorteio(c, seed + k) for k in range(3)], -1)
        r = np.linalg.norm(q - spot, axis=-1)
        near = r < best
        best, who = np.where(near, r, best), np.where(near, sorteio(c, seed + 9), who)
    return best, who


def euler(x=0.0, y=0.0, z=0.0):
    a, b, c = math.radians(x), math.radians(y), math.radians(z)
    rx = np.array([[1, 0, 0], [0, math.cos(a), -math.sin(a)], [0, math.sin(a), math.cos(a)]])
    ry = np.array([[math.cos(b), 0, math.sin(b)], [0, 1, 0], [-math.sin(b), 0, math.cos(b)]])
    rz = np.array([[math.cos(c), -math.sin(c), 0], [math.sin(c), math.cos(c), 0], [0, 0, 1]])
    return ry @ rx @ rz


def quat(m):
    k = np.array([[m[0, 0] - m[1, 1] - m[2, 2], 0, 0, 0], [m[0, 1] + m[1, 0], m[1, 1] - m[0, 0] - m[2, 2], 0, 0], [m[0, 2] + m[2, 0], m[1, 2] + m[2, 1], m[2, 2] - m[0, 0] - m[1, 1], 0], [m[2, 1] - m[1, 2], m[0, 2] - m[2, 0], m[1, 0] - m[0, 1], m[0, 0] + m[1, 1] + m[2, 2]]]) / 3.0
    w, v = np.linalg.eigh(k)
    q = v[:, np.argmax(w)]
    return q if q[3] >= 0 else -q


class Bicho:
    def __init__(self, name, length, size=(1024, 1024)):
        self.name, self.length, self.size = name, length, size
        self.bones, self.pieces, self.clips = {}, [], []
        self.image, self.light = np.zeros((size[1], size[0], 4)), None
        self.image[..., 3] = 1
        self.shelf = None

    def osso(self, name, pivot, parent=None, both=False):
        if both:
            for side, sign in (('E', -1), ('D', 1)):
                up = parent + side if parent + side in self.bones else parent
                self.osso(name + side, (pivot[0] * sign, pivot[1], pivot[2]), up)
            return self
        self.bones[name] = (vec(*pivot), parent)
        return self

    def espinha(self, chain):
        self.chain = chain
        names = [c[0] for c in chain]
        home = names.index('corpo')
        for i in range(home, -1, -1): self.osso(names[i], chain[i][1], None if i == home else names[i + 1])
        for i in range(home + 1, len(names)): self.osso(names[i], chain[i][1], names[i - 1])
        cuts = np.array([chain[i][1][2] if i < home else chain[i + 1][1][2] for i in range(len(chain) - 1)])
        gaps = np.abs(np.diff(cuts))
        half = [0.48 * min(gaps[max(0, i - 1)], gaps[min(len(gaps) - 1, i)]) for i in range(len(cuts))]
        self.names, self.cuts, self.half = names, cuts, half
        return self

    def dorso(self, p):
        z = p[:, 2]
        out, rest = {}, np.ones(len(z))
        for i, name in enumerate(self.names[:-1]):
            k = suave(self.cuts[i] + self.half[i], self.cuts[i] - self.half[i], z)
            out[name] = rest * (1 - k)
            rest = rest * k
        out[self.names[-1]] = rest
        return out

    def lugar(self, w, h):
        cw, ch = (w + 7) // 4, (h + 7) // 4
        if self.shelf is None: self.shelf = np.zeros((self.size[1] // 4, self.size[0] // 4), int)
        sums = np.pad(self.shelf.cumsum(0).cumsum(1), ((1, 0), (1, 0)))
        if ch >= sums.shape[0] or cw >= sums.shape[1]: raise ValueError('%s: peca maior que a textura' % self.name)
        free = np.argwhere(sums[ch:, cw:] - sums[:-ch, cw:] - sums[ch:, :-cw] + sums[:-ch, :-cw] == 0)
        if not len(free): raise ValueError('%s: textura cheia em %d x %d' % (self.name, w, h))
        row, col = free[0]
        self.shelf[row:row + ch, col:col + cw] = 1
        return col * 4 + 2, row * 4 + 2, w, h

    def casca(self, surface, us, vs, size, paint, skin, caps=(True, True), part='Corpo', label='peca', rect=None, rows=None, meio=None, **info):
        us, vs = np.array(us, float), np.array(vs, float)
        rect = rect or self.lugar(*size)
        x, y, w, h = rect
        if paint is not None:
            cut = rascunho if w * h > 20000 else 1
            V, U = np.meshgrid(np.linspace(0, 1, w // cut), np.linspace(0, 1, h // cut))
            P, data = surface(U, V)
            du, dv = np.gradient(P, axis=0), np.gradient(P, axis=1)
            info = dict(info, p=P, u=U, v=V, n=unit(np.cross(dv, du)), **data)
            made = paint(info)
            if cut > 1:
                wide = lambda a: None if a is None else np.broadcast_to(a, (h // cut, w // cut) + np.shape(a)[2:])[np.minimum(np.arange(h) // cut, h // cut - 1)][:, np.minimum(np.arange(w) // cut, w // cut - 1)]
                made = tuple(wide(a) for a in made) if isinstance(made, tuple) else wide(made)
            color, alpha, glow = (made + (None, None))[:3] if isinstance(made, tuple) else (made, None, None)
            box = np.s_[y - 2:y + h + 2, x - 2:x + w + 2]
            pad = lambda a: np.pad(a, [(2, 2), (2, 2)] + [(0, 0)] * (a.ndim - 2), mode='edge')
            self.image[box + (slice(0, 3),)] = pad(np.clip(color, 0, 1))
            if alpha is not None: self.image[box + (3,)] = pad(np.clip(np.broadcast_to(alpha, (h, w)), 0, 1))
            if glow is not None:
                if self.light is None: self.light = np.zeros((self.size[1], self.size[0], 3))
                self.light[box] = pad(np.clip(glow, 0, 1))
        V, U = np.meshgrid(vs, us)
        P, _ = surface(U, V)
        if rows is not None: U = np.broadcast_to(np.array(rows, float)[:, None], U.shape)
        n, m = len(us), len(vs)
        points = P.reshape(-1, 3)
        uv = np.stack([x + 0.5 + V * (w - 1), y + 0.5 + U * (h - 1)], -1).reshape(-1, 2)
        faces = []
        at = lambda i, j: i * m + j
        for i in range(n - 1):
            for j in range(m - 1):
                a, b, c, d = at(i, j), at(i, j + 1), at(i + 1, j + 1), at(i + 1, j)
                if np.linalg.norm(points[a] - points[c]) <= np.linalg.norm(points[b] - points[d]): faces += [(a, b, c), (a, c, d)]
                else: faces += [(a, b, d), (b, c, d)]
        for k, (row, want) in enumerate(((0, caps[0]), (n - 1, caps[1]))):
            if not want: continue
            mid = len(points)
            ring = [at(row, j) for j in range(m)]
            points = np.vstack([points, points[ring[:-1]].mean(0)])
            uv = np.vstack([uv, uv[ring[m // 2 if meio is None else meio]]])
            for j in range(m - 1): faces.append((mid, ring[j + 1], ring[j]) if k == 0 else (mid, ring[j], ring[j + 1]))
        return self.junta(points, uv, faces, skin, part, label)

    def junta(self, points, uv, faces, skin, part='Corpo', label='peca'):
        points, uv, faces = np.array(points, float), np.array(uv, float), np.array(faces)
        keys, weld = {}, np.zeros(len(points), int)
        for i, k in enumerate(map(tuple, np.round(points / (self.length * 2e-5)).astype(int))): weld[i] = keys.setdefault(k, len(keys))
        w = weld[faces]
        faces = faces[(w[:, 0] != w[:, 1]) & (w[:, 1] != w[:, 2]) & (w[:, 0] != w[:, 2])]
        w = weld[faces]
        edges = {}
        for t in w:
            for i in range(3): edges[(t[i], t[(i + 1) % 3])] = edges.get((t[i], t[(i + 1) % 3]), 0) + 1
        bad = sum(1 for (i, j), n in edges.items() if edges.get((j, i), 0) != n)
        if bad: print('ABERTA', self.name, label, bad, 'arestas')
        a, b, c = (points[faces[:, i]] for i in range(3))
        if np.einsum('ij,ij->i', a - points.mean(0), np.cross(b - a, c - a)).sum() < 0: faces = faces[:, [0, 2, 1]]
        weights = skin(points) if callable(skin) else {skin: np.ones(len(points))}
        self.pieces.append(dict(part=part, label=label, p=points, uv=uv, f=faces, w=weights))
        return self

    def bola(self, center, radii, axis, size, paint, skin, rows=7, sides=10, part='Corpo', label='bola', cover=1.0, up=(0, 1, 0), rect=None):
        z = unit(axis)
        x = np.cross(up, z)
        x = unit(x if np.linalg.norm(x) > 1e-4 else np.cross((0, 0, 1.0), z))
        y = np.cross(z, x)
        r = np.broadcast_to(np.asarray(radii, float), 3)

        def surface(U, V):
            a, g = U * math.pi * cover, V * tau
            p = np.asarray(center) + x * (np.sin(a) * np.cos(g) * r[0])[..., None] + y * (np.sin(a) * np.sin(g) * r[1])[..., None] + z * (np.cos(a) * r[2])[..., None]
            return p, dict(a=a, g=g)
        us = np.linspace(0, 1, rows) ** 0.9
        return self.casca(surface, us, np.linspace(0, 1, sides + 1), size, paint, skin, (False, cover < 1), part, label, rect)

    def asa(self, le, te, thick, us, size, paint, skin, sides=6, mirror=False, label='nadadeira', part='Corpo', flare=0.9, rect=None, both=False, sharp=1.7, belly=1.0, wave=None, hand=1):
        if both:
            for sign, side in ((-1, 'E'), (1, 'D')):
                mine = lambda p, side=side: skin(p, side)
                flip = lambda f, sign=sign: (lambda s: f(s) * vec(sign, 1, 1))
                self.asa(flip(le), flip(te), thick, us, size, paint, mine, sides, False, label + side, part, flare, None, False, sharp, belly, wave, sign)
            return self

        def surface(U, V):
            A, B = le(U), te(U)
            e = 1e-3
            span = unit((le(np.clip(U + e, 0, 1)) + te(np.clip(U + e, 0, 1))) - (le(np.clip(U - e, 0, 1)) + te(np.clip(U - e, 0, 1))))
            chord = B - A
            long = np.linalg.norm(chord, axis=-1)
            normal = unit(np.cross(span, chord)) * hand
            c = np.abs(1 - 2 * V) ** sharp
            h = 2.6 * np.sqrt(c) * (1 - c)
            side = np.where(V < 0.5, 1.0, -belly)
            fat = thick(U) * (1 + flare * np.exp(-(U / 0.07) ** 2))
            p = A + chord * c[..., None] + normal * (h * side * fat)[..., None]
            if wave is not None: p = p + wave(U, V, c)
            return p, dict(s=U, c=c, side=side, long=long)
        k = np.linspace(0, 0.5, sides + 1)
        return self.casca(surface, us, np.concatenate([k, 0.5 + k[1:]]), size, paint, skin, (True, True), part, label, rect)

    def cano(self, path, radius, us, sides, size, paint, skin, label='cano', part='Corpo', flat=1.0, up=(0, 1, 0.01), rect=None, rib=None, caps=(True, True)):
        def surface(U, V):
            e = 2e-3
            p = path(U)
            way = unit(path(np.clip(U + e, 0, 1)) - path(np.clip(U - e, 0, 1)))
            side = unit(np.cross(np.broadcast_to(up, way.shape), way))
            top = np.cross(way, side)
            g = V * tau - math.pi / 2
            r = radius(U)
            if rib is not None: r = r * rib(U, V)
            return p + side * (np.cos(g) * r)[..., None] + top * (np.sin(g) * r * flat)[..., None], dict(s=U, g=g)
        return self.casca(surface, us, np.linspace(0, 1, sides + 1), size, paint, skin, caps, part, label, rect)

    def normais(self, pieces, sharp=52):
        p = np.concatenate([q['p'] for q in pieces])
        base, f = 0, []
        for q in pieces:
            f.append(q['f'] + base)
            base += len(q['p'])
        f = np.concatenate(f)
        uv = np.concatenate([q['uv'] for q in pieces])
        names = list(self.bones)
        w = np.zeros((len(p), len(names)))
        base = 0
        for q in pieces:
            for name, k in q['w'].items(): w[base:base + len(q['p']), names.index(name)] += k
            base += len(q['p'])
        keys, weld = {}, np.zeros(len(p), int)
        for i, k in enumerate(map(tuple, np.round(p / (self.length * 2e-5)).astype(int))): weld[i] = keys.setdefault(k, len(keys))
        a, b, c = (p[f[:, i]] for i in range(3))
        big = np.cross(b - a, c - a)
        flat = unit(big)
        around = [[] for _ in keys]
        for i, t in enumerate(f):
            for v in t: around[weld[v]].append(i)
        limit = math.cos(math.radians(sharp))
        seen, rows, normals, faces = {}, [], [], []
        for i, t in enumerate(f):
            corner = []
            for v in t:
                near = [j for j in around[weld[v]] if flat[j] @ flat[i] > limit]
                m = unit(big[near].sum(0)) if near else flat[i]
                key = (int(v),) + tuple(np.round(m, 2))
                if key not in seen:
                    seen[key] = len(rows)
                    rows.append(v), normals.append(m)
                corner.append(seen[key])
            faces.append(corner)
        rows = np.array(rows)
        return p[rows], np.array(normals), uv[rows], w[rows], np.array(faces)

    def clipe(self, name, seconds, poses, loop=False, stride=0.0):
        self.clips.append((name, seconds, loop, stride * self.length, poses))
        return self

    def salva(self):
        os.makedirs(fauna, exist_ok=True)
        L, names = self.length, list(self.bones)
        groups = {}
        for q in self.pieces: groups.setdefault(q['part'], []).append(q)
        out = bytearray(b'ILHM' + struct.pack('<ii', 2, len(names) + len(groups)))

        def text(v, into=None):
            raw = v.encode('utf8')
            (out if into is None else into).extend(struct.pack('<i', len(raw)) + raw)
        for name, (pivot, parent) in self.bones.items():
            text(name), text(parent or '')
            out.extend(struct.pack('<3f', *(pivot * L)) + struct.pack('<iiii', 0, 0, 0, 0))
        total = 0
        for part, pieces in groups.items():
            p, n, uv, w, f = self.normais(pieces)
            q = np.stack([uv[:, 0] / self.size[0], 1 - uv[:, 1] / self.size[1]], -1)
            text(part), text('')
            out.extend(struct.pack('<3f', 0, 0, 0) + struct.pack('<iiii', len(p), f.size, 0, len(names)))
            for name in names: text(name)
            out.extend(np.concatenate([p * L, n, q], 1).astype('<f4').tobytes() + f.astype('<i4').tobytes())
            order = np.argsort(-w, axis=1)[:, :4]
            best = np.take_along_axis(w, order, 1)
            if best.shape[1] < 4: raise ValueError('poucos ossos')
            best = best / best.sum(1, keepdims=True)
            row = np.zeros(len(p), np.dtype([('b', '<i4', 4), ('w', '<f4', 4)]))
            row['b'], row['w'] = order, best
            out.extend(row.tobytes())
            total += len(f)
            low, high = (p * L).min(0), (p * L).max(0)
            print(self.name, part, len(f), 'triangulos', len(p), 'pontos', 'tamanho', (high - low).round(2), 'z', low[2].round(2), high[2].round(2))
        open(os.path.join(fauna, self.name + '.bytes'), 'wb').write(out)
        picture = (np.clip(self.image, 0, 1) * 255 + 0.5).astype(np.uint8)
        see = any(part.startswith('Vidro') for part in groups)
        Image.fromarray(picture if see else picture[..., :3]).save(os.path.join(fauna, self.name + '.png'), optimize=True)
        if self.light is not None: Image.fromarray((np.clip(self.light, 0, 1) * 255 + 0.5).astype(np.uint8)).save(os.path.join(fauna, self.name + '_luz.png'), optimize=True)
        mov = bytearray(b'ILHA' + struct.pack('<ii', 1, len(names)))
        for name in names: text(name, mov)
        mov.extend(struct.pack('<i', len(self.clips)))
        for name, seconds, loop, stride, poses in self.clips:
            text(name, mov)
            mov.extend(struct.pack('<fifi', seconds, 1 if loop else 0, stride, len(poses)))
            before = None
            for pose in poses:
                lost = set(pose) - set(names) - {'mover', 'giro'}
                if lost: raise ValueError('%s %s: osso %s' % (self.name, name, lost))
                turns = []
                for i, bone in enumerate(names):
                    m = euler(*pose.get(bone, (0, 0, 0)))
                    turns.append(quat(euler(*pose.get('giro', (0, 0, 0))) @ m if i == 0 else m))
                turns = np.array(turns)
                if before is not None: turns[np.sum(turns * before, 1) < 0] *= -1
                before = turns
                mov.extend(struct.pack('<3f', *(vec(*pose.get('mover', (0, 0, 0))) * L)))
                mov.extend(turns.astype('<f4').tobytes())
        open(os.path.join(fauna, self.name + '_mov.bytes'), 'wb').write(mov)
        print('SALVO', self.name, total, 'triangulos', len(names), 'ossos', [c[0] for c in self.clips], len(out) // 1024, 'kB')
        return self


class Tronco:
    def __init__(self, top, bottom, wide, head=0.5, tail=-0.43, mid=0.5, round=(1.0, 1.0), mouth=None, bulge=None):
        self.top, self.bottom, self.wide = curva(top), curva(bottom), curva(wide)
        self.mid = curva(mid) if isinstance(mid, list) else (lambda t: np.full(np.shape(t), float(mid)))
        self.er = curva(round) if isinstance(round, list) else (lambda t: np.broadcast_to(np.array(round, float), np.shape(t) + (2,)))
        self.head, self.tail, self.mouth, self.bulge = head, tail, mouth, bulge

    def z(self, t): return self.head + (self.tail - self.head) * np.asarray(t, float)

    def t(self, z): return (np.asarray(z, float) - self.head) / (self.tail - self.head)

    def full(self, t, q):
        a = q * tau - math.pi / 2
        top, low, w = self.top(t), self.bottom(t), self.wide(t)
        mid = low + (top - low) * self.mid(t)
        e = self.er(t)
        s, c = np.sin(a), np.cos(a)
        x = w * np.sign(c) * np.abs(c) ** e[..., 0]
        y = mid + np.where(s > 0, top - mid, mid - low) * np.sign(s) * np.abs(s) ** e[..., 1]
        p = np.stack([x, y, self.z(t)], -1)
        return p if self.bulge is None else self.bulge(p, t, q)

    def lip(self, t):
        m = self.mouth
        t = np.clip(t, m['t0'], m['t1'])
        top, low, w, e = self.top(t), self.bottom(t), self.wide(t), self.er(t)
        mid = low + (top - low) * self.mid(t)
        if 'line' in m:
            y = np.clip(m['line'](t), low + 1e-5, top - 1e-5)
            s = np.where(y < mid, -((mid - y) / (mid - low)), (y - mid) / (top - mid))
            a = np.sign(s) * np.arcsin(np.abs(s) ** (1 / e[..., 1]))
        else:
            k = (m['t1'] - t) / (m['t1'] - m['t0'])
            x = m['half'] * np.sqrt(np.maximum(0.0, 1 - k ** m.get('round', 2.0)))
            x = np.clip(x, m['half'] * 0.04, w * 0.985)
            a = -np.arccos((x / w) ** (1 / e[..., 0]))
        return (a + math.pi / 2) / tau

    def turn(self, t, v):
        if self.mouth is None: return v
        qs, ql = self.mouth.get('share', 0.2), self.lip(t)
        k = np.where(v > 0.5, 1 - v, v)
        q = np.where(k <= qs, k / qs * ql, ql + (k - qs) / (0.5 - qs) * (0.5 - ql))
        return np.where(v > 0.5, 1 - q, q)

    def skin(self, U, V):
        t = U
        p = self.full(t, self.turn(t, V))
        inside = np.zeros(np.shape(U))
        m = self.mouth
        if m is not None:
            qs = m.get('share', 0.2)
            k = np.where(V > 0.5, V - 1, V)
            g = np.clip(k / qs, -1, 1)
            here_ = (t >= (m['t0'] + 5e-7 if m['t0'] > 0 else -1)) & (t <= m['t1'] + 5e-7) & (np.abs(k) < qs - 1e-9)
            lip = self.full(t, self.lip(t))
            fade = np.sqrt(np.clip((t - m['t0']) / (0.3 * (m['t1'] - m['t0'])), 0, 1))
            roof = np.stack([lip[..., 0] * g, lip[..., 1] + m['roof'] * fade * np.sqrt(1 - g * g), p[..., 2]], -1)
            p = np.where(here_[..., None], roof, p)
            inside = here_ * (t < m['t1'] - 0.0025) * (t > m['t0'] + (0.0025 if m['t0'] > 0 else 0.009))
        return p, dict(t=t, q=self.turn(t, V), inside=inside)

    def jaw(self, U, V):
        m = self.mouth
        t = m['t0'] + (m['t1'] - m['t0']) * U
        qs = m.get('share', 0.2)
        k = np.where(V > 0.5, V - 1, V)
        outer = np.abs(k) <= qs + 1e-9
        p = self.full(t, self.turn(t, np.where(outer, V, 0)))
        lip = self.full(t, self.lip(t))
        g = np.clip((0.5 - np.abs(k)) / (0.5 - qs), 0, 1) * np.sign(k + 1e-12)
        fade = np.sqrt(np.clip(U / 0.3, 0, 1))
        low = self.bottom(t)
        dip = np.minimum(m['floor'], (lip[..., 1] - low) * 0.6) * fade
        tongue = m.get('tongue', 0.0) * np.exp(-(g / 0.45) ** 2) * suave(0.12, 0.35, U)
        floor = np.stack([lip[..., 0] * g, lip[..., 1] - dip * np.sqrt(1 - g * g) + tongue, p[..., 2]], -1)
        return np.where(outer[..., None], p, floor), dict(t=t, q=self.turn(t, V), inside=(1 - outer.astype(float)) * (t > m['t0'] + 0.006), g=g)

    def nasce(self, b, size, paint, rings=34, low=4, high=6, jawsize=None, jawpaint=None, jawrings=9, skin=None, label='tronco', bone='boca', ts=None, caps=(True, True)):
        m = self.mouth
        qs = m.get('share', 0.2) if m else 0.2
        side = np.concatenate([np.linspace(0, qs, low + 1), np.linspace(qs, 0.5, high + 1)[1:]])
        vs = np.concatenate([side, 1 - side[::-1][1:]])
        if ts is None: ts = np.concatenate([[0, 0.006, 0.02, 0.042], np.linspace(0.07, 1, rings - 4)])
        ts = list(ts)
        if m:
            inner = list(m['t0'] + (m['t1'] - m['t0']) * np.linspace(0, 1, jawrings) ** m.get('pack', 1.2))
            ts = [t for t in ts if t < m['t0'] - 0.004 or t > m['t1'] + 0.01] + inner + [m['t1'] + 1e-6, m['t1'] + 2e-6]
            if m['t0'] > 0: ts.append(m['t0'] + 1e-6)
            ts = sorted(set(ts))
        skin = skin or b.dorso
        rows = np.array(ts, float)
        if m:
            rows[np.abs(rows - m['t1'] - 2e-6) < 1e-7] = m['t1'] + 0.001
            rows[np.abs(rows - m['t1'] - 5e-7) < 7e-7] = m['t1'] - 0.005
        b.casca(self.skin, ts, vs, size, paint, skin, caps, label=label, rows=rows)
        if not m: return self
        us = (np.array(inner) - m['t0']) / (m['t1'] - m['t0'])

        def jawskin(p):
            k = suave(0, m.get('soft', 0.22), (m['t1'] - self.t(p[:, 2])) / (m['t1'] - m['t0']))
            out = {n: w * (1 - k) for n, w in skin(p).items()}
            out[bone] = out.get(bone, 0) + k
            return out
        b.casca(self.jaw, us, vs, jawsize, jawpaint or paint, jawskin, label='boca', meio=0)
        return self

    def point(self, t, q, out=0.0):
        t, q = np.array(float(t)), np.array(float(q))
        e = 2e-3
        p = self.full(t, q)
        n = unit(np.cross(self.full(t, q + e) - self.full(t, q - e), self.full(t - e, q) - self.full(t + e, q)))
        mid = vec(0, float((self.top(t) + self.bottom(t)) / 2), p[2])
        if n @ (p - mid) < 0: n = -n
        return p + n * out, n

    def at(self, t, y):
        top, low = float(self.top(t)), float(self.bottom(t))
        qs = np.linspace(0.02, 0.48, 400)
        ys = self.full(np.full(400, float(t)), qs)[:, 1]
        return float(qs[np.argmin(np.abs(ys - y))])


def olho(b, body, t, y, r, iris=('3a2a1c', '120c08'), white='d8d4c8', skin='cabeca', sink=0.45, flat=0.75, pupil=0.45, ring='101010', slit=None, size=56):
    q = body.at(t, y)
    for sign in (1, -1):
        p, n = body.point(t, q)
        p, n = p * vec(sign, 1, 1), n * vec(sign, 1, 1)

        def paint(i):
            a = i['a'] / (math.pi / 2)
            c = np.zeros(a.shape + (3,)) + rgb(white)
            c = mistura(c, iris[0], suave(0.84, 0.76, a))
            c = mistura(c, iris[1], suave(0.52, 0.78, a) * suave(0.86, 0.8, a) * 0.7)
            fx, fy = np.cos(i['g']) * a, np.sin(i['g']) * a
            d = a if slit is None else np.hypot(fx / slit, fy)
            c = mistura(c, '050506', suave(pupil + 0.05, pupil - 0.05, d))
            c = mistura(c, ring, suave(0.86, 1.0, a))
            return mistura(c, 'ffffff', suave(0.17, 0.1, np.hypot(fx - 0.22, fy - 0.34)) * 0.95)
        b.bola(p - n * r * sink, (r, r, r * flat * 1.3), n, (size, size), paint, skin, 6, 10, label='olho')
    return p


def dentes(b, body, n, tall, half, side, color='efe9da', t_end=0.8, lean=0.0, upper=True, alternate=0.0, jut=0.15, pack=1.5):
    m = body.mouth
    rect = b.lugar(6, 6)
    x, y, w, h = rect
    b.image[y - 2:y + 8, x - 2:x + 8, :3] = rgb(color)
    for sign in (1, -1):
        for i in range(n):
            u = (i + 0.5) / n * t_end
            t = m['t0'] + (m['t1'] - m['t0']) * u ** pack
            e = 0.004
            a, c = (body.full(np.array(v), body.lip(np.array(v))) for v in (min(t + e, m['t1']), max(t - e, m['t0'])))
            p = body.full(np.array(t), body.lip(np.array(t)))
            way = unit((a - c)) * vec(sign, 1, 1)
            p = p * vec(sign, 1, 1)
            inward = unit(vec(-p[0], 0, body.z(m['t1']) - p[2]))
            down = vec(0, -1.0 if upper else 1.0, 0)
            k = (1 - 0.45 * u) * (1 - alternate * (i % 2))
            base = p + inward * half * 0.9 - down * tall * 0.3
            thick = inward * half * 0.5
            tip = base + down * tall * 1.3 * k + inward * (lean - jut) * tall + way * half * 0.35
            P = [base - way * half * k + thick, base + way * half * k + thick, base - thick * 1.1, tip]
            F = [(0, 1, 2), (0, 3, 1), (1, 3, 2), (2, 3, 0)]
            b.junta(P, [(x + 3, y + 3)] * 4, F, side if not callable(side) else side(t), label='dente')
    return b


def nada(b, count, amp, waves, axis, beat=1.0, extra=None, tail=0.06, lag=0.0, sink=1.0):
    chain = b.chain
    names = [c[0] for c in chain]
    home = names.index('corpo')
    z = np.array([c[1][2] for c in chain])
    head, back = 0.5, z[-1] - tail
    size = curva(amp)
    out = []
    for i in range(count):
        ph = tau * i / count

        def d(at): return float(size((head - at) / (head + 0.5))) * beat * math.sin(ph - tau * waves * (head - at))
        slopes = []
        for j, name in enumerate(names):
            if j < home: a, c = z[j], (z[j - 1] if j else head)
            elif j == home: a, c = z[j + 1], (z[j - 1] if j else head)
            else: a, c = (z[j + 1] if j + 1 < len(z) else back), z[j]
            slopes.append(math.degrees(math.atan((d(c) - d(a)) / (c - a))))
        pose = {}
        for j, name in enumerate(names):
            up = None if j == home else (j + 1 if j < home else j - 1)
            turn = slopes[j] - (0 if up is None else slopes[up])
            pose[name] = (-turn, 0, 0) if axis == 'x' else (0, turn, 0)
        pose['mover'] = (0, d(0.0) * sink, 0) if axis == 'x' else (d(0.0) * sink, 0, 0)
        if extra: soma(pose, extra(i / count))
        out.append(pose)
    return out


def soma(pose, more):
    for name, e in more.items(): pose[name] = tuple(np.array(pose.get(name, (0, 0, 0)), float) + np.array(e, float))
    return pose


def par(name, x=0, y=0, z=0): return {name + 'D': (x, y, z), name + 'E': (x, -y, -z)}


def quadros(keys, count, loop=False, base=None):
    out = []
    for i in range(count):
        t = i / (count if loop else count - 1)
        k = 0
        while k + 2 < len(keys) and t >= keys[k + 1][0]: k += 1
        a, c = keys[k], keys[k + 1]
        u = min(1.0, max(0.0, (t - a[0]) / max(1e-6, c[0] - a[0])))
        u = {'suave': u * u * (3 - 2 * u), 'rapido': 1 - (1 - u) ** 3, 'pesado': u ** 2.2}[c[2] if len(c) > 2 else 'suave']
        pose = {n: tuple(np.array(a[1].get(n, (0, 0, 0)), float) * (1 - u) + np.array(c[1].get(n, (0, 0, 0)), float) * u) for n in set(a[1]) | set(c[1])}
        if base: soma(pose, base[i % len(base)])
        out.append(pose)
    return out


def onda(t, cycles=1, offset=0.0): return math.sin(tau * (t * cycles + offset))


def haste(b, names, cuts, half, measure=lambda p: np.abs(p[:, 0]), root=None):
    def skin(p, side=''):
        m = measure(p)
        out, rest = {}, np.ones(len(p))
        for i, cut in enumerate(cuts):
            k = suave(cut - half[i], cut + half[i], m)
            if i == 0 and root is None:
                for n, w in b.dorso(p).items(): out[n] = out.get(n, 0) + w * (1 - k)
            else:
                n = root if i == 0 else names[i - 1].format(side)
                out[n] = out.get(n, 0) + rest * (1 - k)
            rest = rest * k
        n = names[-1].format(side)
        out[n] = out.get(n, 0) + rest
        return out
    return skin


def troca(f, **more): return lambda i: f(dict(i, **more))

def cauda(b, paint, span, front, root, sweep, tip, notch, y, size, bone='leque', thick=0.011, arch=0.0, serra=0.0, rows=15, sides=5, belly=1.0, point=1.7):
    def borda(s, back):
        x = (np.asarray(s, float) * 2 - 1)
        a = np.abs(x)
        lead = front - sweep * a ** 0.9 - 0.25 * sweep * a ** 4
        long = root * (1 - a ** point) * (1 - 0.35 * a) + tip * a
        trail = lead - long
        if back:
            trail = trail + notch * np.exp(-(a / 0.07) ** 2) - 0.35 * sweep * 0
            if serra: trail = trail + serra * np.sin(a * 46) * suave(0.1, 0.25, a) * suave(1, 0.8, a)
        return np.stack([x * span, y + arch * (1 - a ** 2), trail if back else lead], -1)
    fat = lambda s: thick * np.maximum(0.1, 1 - np.abs(np.asarray(s) * 2 - 1) ** 0.8 * 0.9)
    wide = span * 0.42

    def skin(p):
        k = suave(wide * 0.5, wide * 1.5, np.abs(p[:, 0]))
        back = b.dorso(p)
        body = suave(0.0, 0.25, np.abs(p[:, 0]) / span)
        out = {n: w * (1 - body) * (1 - k) for n, w in back.items()}
        out[bone] = out.get(bone, 0) + body * (1 - k)
        out[bone + 'E'], out[bone + 'D'] = k * (p[:, 0] < 0), k * (p[:, 0] >= 0)
        return out
    a = np.sin(np.linspace(-1, 1, rows) * math.pi / 2)
    b.asa(lambda s: borda(s, False), lambda s: borda(s, True), fat, (a + 1) / 2, size, paint, skin, sides, label='leque', flare=0.0, belly=belly)



def mamifero(b, amp, waves, slow, fast, still, fin, swing=1.0, yawn=24, bend=1.0, heavy=1.0):
    tips = lambda t, k: {'lequeE': (0, 0, -k * onda(t, 1, 0.12)), 'lequeD': (0, 0, k * onda(t, 1, 0.12))}
    seconds, count, beat, stride = slow
    b.clipe('nadar', seconds, nada(b, count, amp, waves, 'x', beat, lambda t: {**tips(t, 7 * swing), **fin(t, 'nadar')}), True, stride)
    seconds, count, beat, stride = fast
    b.clipe('correr', seconds, nada(b, count, amp, waves * 1.05, 'x', beat, lambda t: {**tips(t, 12 * swing), **fin(t, 'correr')}), True, stride)
    seconds, count, beat = still
    calm = nada(b, count, amp, waves * 0.8, 'x', beat, lambda t: {**fin(t, 'parado'), 'cabeca': (3 * onda(t, 1, 0.3), 4 * bend * onda(t), 0), 'cauda2': (0, 3 * bend * onda(t, 1, 0.3), 0)})
    b.clipe('parado', seconds, calm, True, 0.2)
    k, h = bend, heavy
    b.clipe('comer', 1.2 * h, quadros([(0, {}), (0.25, {'boca': (yawn, 0, 0), 'cabeca': (-10 * k, 10 * k, 0), 'peito': (-4 * k, 6 * k, 0)}), (0.42, {'boca': (yawn * 1.15, 0, 0), 'cabeca': (4 * k, -14 * k, 0)}, 'rapido'), (0.5, {'cabeca': (6 * k, -16 * k, 0)}, 'rapido'), (0.68, {'boca': (yawn * 0.35, 0, 0), 'cabeca': (0, 8 * k, 0)}), (0.8, {'cabeca': (0, 6 * k, 0)}), (1, {})], int(26 * h ** 0.5) + 4, base=calm))
    b.clipe('soprar', 1.6 * h, quadros([(0, {}), (0.3, {'cabeca': (-9 * k, 0, 0), 'peito': (-7 * k, 0, 0), 'cauda1': (5 * k, 0, 0)}), (0.42, {'cabeca': (-10 * k, 0, 0), 'peito': (-6 * k, 0, 0), 'cauda1': (5 * k, 0, 0)}), (0.75, {'cabeca': (10 * k, 0, 0), 'peito': (9 * k, 0, 0), 'cauda1': (-7 * k, 0, 0), 'cauda2': (-6 * k, 0, 0)}), (1, {})], int(30 * h ** 0.5) + 4, base=calm))
    limp = {'giro': (0, 0, 168), 'cabeca': (-8 * k, 7 * k, 0), 'peito': (-5 * k, 5 * k, 0), 'boca': (yawn * 0.5, 0, 0), 'cauda1': (5 * k, 8 * k, 0), 'cauda2': (9 * k, 8 * k, 0), 'cauda3': (12 * k, 5 * k, 0), 'leque': (20 * k, 0, 0), **par('nad', 0, 0, 30)}
    b.clipe('morrer', 2.6 * h, quadros([(0, {}), (0.12, {'cabeca': (-14 * k, -12 * k, 0), 'cauda1': (-10 * k, 12 * k, 0), 'cauda2': (-12 * k, 10 * k, 0), 'leque': (-20 * k, 0, 0), 'boca': (yawn * 0.8, 0, 0), 'giro': (0, 0, 10)}, 'rapido'), (0.3, {'cabeca': (8 * k, 10 * k, 0), 'cauda1': (10 * k, -10 * k, 0), 'cauda2': (12 * k, -6 * k, 0), 'giro': (0, 0, 50)}), (1, limp)], int(40 * h ** 0.5) + 4))
    return calm


def salto(b, seconds, count, k=1.0, roll=0.0):
    f = lambda y, z: par('nad', 0, y, z)
    g = lambda a: {'giro': (0, 0, roll * a)}
    b.clipe('saltar', seconds, quadros([
        (0, {'peito': (-5 * k, 0, 0), 'cabeca': (-6 * k, 0, 0), 'cauda1': (-9 * k, 0, 0), 'cauda2': (-12 * k, 0, 0), 'cauda3': (-12 * k, 0, 0), 'leque': (-16 * k, 0, 0), **f(25, -18)}),
        (0.2, {'peito': (-3 * k, 0, 0), 'cauda1': (8 * k, 0, 0), 'cauda2': (10 * k, 0, 0), 'cauda3': (12 * k, 0, 0), 'leque': (18 * k, 0, 0), **f(25, -14), **g(0.1)}, 'rapido'),
        (0.5, {'peito': (10 * k, 0, 0), 'cabeca': (8 * k, 0, 0), 'cauda1': (-9 * k, 0, 0), 'cauda2': (-9 * k, 0, 0), 'cauda3': (-7 * k, 0, 0), 'leque': (-4 * k, 0, 0), **f(5, -6), **g(0.5)}),
        (0.8, {'peito': (8 * k, 0, 0), 'cabeca': (6 * k, 0, 0), 'cauda1': (-4 * k, 0, 0), 'cauda2': (-3 * k, 0, 0), 'leque': (-14 * k, 0, 0), **f(20, -14), **g(0.9)}),
        (1, {'cauda1': (-5 * k, 0, 0), 'cauda2': (-8 * k, 0, 0), 'cauda3': (-8 * k, 0, 0), 'leque': (-10 * k, 0, 0), **f(25, -16), **g(1)})], count))


def tubarao(b, amp, slow, fast, still, yawn=34):
    fin = lambda t, k: par('nad', 2 * onda(t, 1, 0.3), 0, k * onda(t, 1, 0.2))
    b.clipe('nadar', slow[0], nada(b, slow[1], amp, 0.95, 'y', slow[2], lambda t: {**fin(t, 2), 'giro': (0, 0, 2.5 * onda(t, 1, 0.1))}), True, slow[3])
    b.clipe('correr', fast[0], nada(b, fast[1], amp, 1.05, 'y', fast[2], lambda t: {**par('nad', 0, 8, -6), 'giro': (0, 0, 4 * onda(t, 1, 0.1))}), True, fast[3])
    calm = nada(b, still[1], amp, 0.85, 'y', still[2], lambda t: {**fin(t, 4), 'boca': (2.5 + 2.5 * onda(t, 2), 0, 0)})
    b.clipe('parado', still[0], calm, True, 0.5)
    b.clipe('atacar', 1.1, quadros([(0, {}), (0.22, {'cabeca': (-8, 10, 0), 'peito': (-5, 12, 0), 'cauda1': (0, 10, 0), 'cauda2': (0, 12, 0), 'cauda3': (0, 10, 0), 'boca': (6, 0, 0), **par('nad', 0, 10, 12), 'mover': (0, 0, -0.03)}), (0.42, {'cabeca': (-24, -4, 0), 'peito': (-8, -6, 0), 'cauda1': (0, -12, 0), 'cauda2': (0, -14, 0), 'boca': (yawn * 1.25, 0, 0), **par('nad', 0, 16, -12), 'mover': (0, 0, 0.1)}, 'rapido'), (0.5, {'cabeca': (4, 0, 0), 'boca': (0, 0, 0), 'cauda1': (0, 10, 0), 'cauda3': (0, 12, 0), 'mover': (0, 0, 0.12)}, 'rapido'), (0.6, {'cabeca': (4, 20, 8), 'peito': (0, 12, 0), 'cauda1': (0, -12, 0), 'cauda2': (0, -12, 0), 'mover': (0, 0, 0.1)}), (0.7, {'cabeca': (2, -20, -8), 'peito': (0, -12, 0), 'cauda1': (0, 12, 0), 'cauda2': (0, 12, 0), 'mover': (0, 0, 0.08)}), (0.82, {'cabeca': (0, 12, 4), 'peito': (0, 6, 0), 'cauda1': (0, -8, 0), 'mover': (0, 0, 0.04)}), (1, {})], 34))
    b.clipe('comer', 1.6, quadros([(0, {}), (0.18, {'cabeca': (-14, 0, 0), 'boca': (yawn, 0, 0)}), (0.28, {'cabeca': (6, 0, 0)}, 'rapido'), (0.4, {'cabeca': (2, 20, 8), 'peito': (0, 10, 0), 'cauda1': (0, -10, 0), 'boca': (4, 0, 0)}), (0.52, {'cabeca': (2, -20, -8), 'peito': (0, -10, 0), 'cauda1': (0, 10, 0), 'boca': (3, 0, 0)}), (0.64, {'cabeca': (2, 18, 6), 'peito': (0, 9, 0), 'cauda1': (0, -9, 0), 'boca': (4, 0, 0)}), (0.8, {'cabeca': (-5, 0, 0), 'boca': (yawn * 0.45, 0, 0)}), (0.88, {}), (1, {})], 40, base=calm))
    limp = {'giro': (0, 0, 172), 'cabeca': (-6, 10, 0), 'peito': (0, 9, 0), 'boca': (yawn * 0.5, 0, 0), 'cauda1': (3, 12, 0), 'cauda2': (6, 14, 0), 'cauda3': (6, 12, 0), 'leque': (4, 12, 0), **par('nad', 0, 0, 26)}
    b.clipe('morrer', 3.0, quadros([(0, {}), (0.1, {'cabeca': (-10, -18, 0), 'peito': (0, -14, 0), 'cauda1': (0, 18, 0), 'cauda2': (0, 20, 0), 'cauda3': (0, 16, 0), 'boca': (yawn * 0.8, 0, 0)}, 'rapido'), (0.22, {'cabeca': (0, 16, 0), 'peito': (0, 12, 0), 'cauda1': (0, -16, 0), 'cauda2': (0, -18, 0), 'giro': (0, 0, 25)}), (0.36, {'cabeca': (0, -8, 0), 'cauda1': (0, 10, 0), 'cauda2': (0, 10, 0), 'giro': (0, 0, 70)}), (1, limp)], 48))
