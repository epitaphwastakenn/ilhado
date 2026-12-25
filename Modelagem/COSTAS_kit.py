from mathutils.geometry import tessellate_polygon
from BICHOS_kit import *
import COSTAS_boneco as boneco


def curva(points, count):
    points = np.asarray(points, float)
    along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(points, axis=0), axis=1))])
    padded = np.concatenate([points[:1] * 2 - points[1:2], points, points[-1:] * 2 - points[-2:-1]])
    out = []
    for s in np.linspace(0, along[-1], count):
        i = int(np.clip(np.searchsorted(along, s, side='right') - 1, 0, len(points) - 2))
        t = (s - along[i]) / max(1e-9, along[i + 1] - along[i])
        a, b, c, d = padded[i], padded[i + 1], padded[i + 2], padded[i + 3]
        out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t))
    return np.array(out)


def olha(forward, up=(0, 1, 0)):
    forward = unit(forward)
    if np.linalg.norm(np.cross(up, forward)) < 1e-3: up = (0, 1, 0) if abs(forward[1]) < 0.9 else (1, 0, 0)
    return facing(forward, up)


def coracao(size, count=22):
    out = []
    for i in range(count):
        t = math.tau * (i + 0.5) / count
        out.append((16 * math.sin(t) ** 3, 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)))
    return np.array(out) / 17 * size


def estrela(size, points=5, inner=0.5):
    return np.array([(math.sin(math.pi * i / points) * size * (1 if i % 2 == 0 else inner), math.cos(math.pi * i / points) * size * (1 if i % 2 == 0 else inner)) for i in range(points * 2)])


def oval(rx, ry, count=16, shape=2.0):
    out = []
    for i in range(count):
        a = math.tau * (i + 0.5) / count
        x, y = math.sin(a), math.cos(a)
        k = (abs(x) ** shape + abs(y) ** shape) ** (-1 / shape)
        out.append((x * k * rx, y * k * ry))
    return np.array(out)


def recuo(outline, amount):
    outline = np.asarray(outline, float)
    area = sum(outline[i][0] * outline[(i + 1) % len(outline)][1] - outline[(i + 1) % len(outline)][0] * outline[i][1] for i in range(len(outline)))
    before, after = np.roll(outline, 1, axis=0), np.roll(outline, -1, axis=0)
    a, b = unit(outline - before), unit(after - outline)
    na, nb = np.stack([-a[:, 1], a[:, 0]], axis=1), np.stack([-b[:, 1], b[:, 0]], axis=1)
    middle = unit(na + nb)
    scale = 1 / np.maximum(0.45, np.sum(middle * na, axis=1))
    return outline + middle * scale[:, None] * amount * (1 if area > 0 else -1)


class Peca(Pile):
    def solido(self, points, faces, color, smooth=50):
        points, faces = np.asarray(points, float), np.asarray(faces, int)
        a, b, c = points[faces[:, 0]], points[faces[:, 1]], points[faces[:, 2]]
        middle = points.mean(axis=0)
        turned = np.sum(np.cross(a - middle, b - middle) * (c - middle)) < 0
        tints = np.array(color, dtype=object) if isinstance(color, (list, np.ndarray)) else None
        if turned: faces = faces[:, ::-1]
        keep = np.linalg.norm(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]), axis=1) > 1e-10
        start = len(self.faces)
        self.raw(points, faces, 'White' if tints is not None else color, 'corpo', smooth)
        if tints is not None: self.colors[start:] = tints[keep]
        return self

    def grade(self, rings, color, closed=True, caps=True, smooth=50, tones=None):
        rings = np.asarray(rings, float)
        rows, columns = rings.shape[:2]
        points, faces, tint = list(rings.reshape(-1, 3)), [], []
        for i in range(rows - 1):
            tone = tones[i] if tones else color
            for j in range(columns if closed else columns - 1):
                a, b = i * columns + j, i * columns + (j + 1) % columns
                c, d = a + columns, b + columns
                faces += [(a, b, d), (a, d, c)]
                tint += [tone, tone]
        if caps:
            points += [rings[0].mean(axis=0), rings[-1].mean(axis=0)]
            last = (rows - 1) * columns
            for j in range(columns):
                k = (j + 1) % columns
                faces += [(len(points) - 2, k, j), (len(points) - 1, last + j, last + k)]
                tint += [tones[0] if tones else color, tones[-1] if tones else color]
        return self.solido(points, faces, tint if tones else color, smooth)

    def ficha(self, center, size, color, rot=None, bevel=0.0015):
        center, h = np.asarray(center, float), np.asarray(size, float) / 2
        rot = np.eye(3) if rot is None else rot
        b = min(bevel, h[0] * 0.6, h[1] * 0.6)
        points = [center + rot @ np.array([x * w, y * t, z]) for w, t, z in ((h[0], h[1], -h[2]), (h[0], h[1], h[2] * 0.3), (h[0] - b, h[1] - b, h[2])) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        faces = [(8, 9, 10), (8, 10, 11), (0, 2, 1), (0, 3, 2)]
        for l in (0, 4):
            for i in range(4):
                j = (i + 1) % 4
                faces += [(l + i, l + j, l + j + 4), (l + i, l + j + 4, l + i + 4)]
        return self.solido(points, faces, color, 30)

    def bola(self, center, radii, color, rot=None, rings=7, sides=12, smooth=80):
        radii = np.array([radii] * 3, float) if np.isscalar(radii) else np.asarray(radii, float)
        rot = np.eye(3) if rot is None else rot
        center = np.asarray(center, float)
        rows = []
        for i in range(1, rings):
            lat = math.pi * i / rings
            rows.append([center + rot @ (np.array([math.sin(lat) * math.cos(math.tau * s / sides), math.cos(lat), math.sin(lat) * math.sin(math.tau * s / sides)]) * radii) for s in range(sides)])
        points = [p for row in rows for p in row] + [center + rot @ np.array([0, radii[1], 0]), center - rot @ np.array([0, radii[1], 0])]
        faces, count = [], len(rows)
        for i in range(count - 1):
            for s in range(sides):
                a, b = i * sides + s, i * sides + (s + 1) % sides
                faces += [(a, b, b + sides), (a, b + sides, a + sides)]
        for s in range(sides): faces += [(len(points) - 2, (s + 1) % sides, s), (len(points) - 1, (count - 1) * sides + s, (count - 1) * sides + (s + 1) % sides)]
        return self.solido(points, faces, color, smooth)

    def bloco(self, center, size, radius, color, rot=None, seg=2, puff=0.0, taper=(1.0, 1.0), shear=(0.0, 0.0), smooth=50):
        center, half = np.asarray(center, float), np.asarray(size, float) / 2
        radius = min(radius, min(half) * 0.999)
        rot = np.eye(3) if rot is None else rot
        core, rows = half - radius, []
        for v in (1, -1):
            for i in range(seg + 1):
                lat = math.pi / 2 * (i / seg if v > 0 else 1 + i / seg)
                row = []
                for q in range(4):
                    for j in range(seg + 1):
                        lon = math.pi / 2 * (q + j / seg)
                        n = np.array([math.sin(lat) * math.cos(lon), math.cos(lat), math.sin(lat) * math.sin(lon)])
                        sign = np.array([1 if q in (0, 3) else -1, v, 1 if q in (0, 1) else -1])
                        p = core * sign + n * radius
                        if puff:
                            u = p / half
                            p = p + np.array([u[0] * (1 - abs(u[1]) ** 2 * 0.9), u[1] * (1 - abs(u[0]) ** 2 * 0.9), u[2] * (1 - abs(u[0]) ** 2.4 * 0.7) * (1 - abs(u[1]) ** 2.4 * 0.7)]) * puff
                        up = (p[1] / half[1] + 1) / 2
                        p[0] = p[0] * (1 + (taper[0] - 1) * up) + shear[0] * up
                        p[2] = p[2] * (1 + (taper[1] - 1) * up) + shear[1] * up
                        row.append(center + rot @ p)
                rows.append(row)
        return self.grade(rows, color, True, True, smooth)

    def almofada(self, center, size, color, rot=None, sides=16, rings=8, shape=3.2, tall=2.6, smooth=80):
        center, half = np.asarray(center, float), np.asarray(size, float) / 2
        rot = np.eye(3) if rot is None else rot
        rows = []
        for i in range(rings + 1):
            a = math.pi * (0.04 + 0.92 * i / rings)
            y, r = math.cos(a), math.sin(a)
            k = (abs(y) ** tall + abs(r) ** tall) ** (-1 / tall)
            rows.append([center + rot @ np.array([x * r * k * half[0], y * k * half[1], z * r * k * half[2]]) for x, z in oval(1, 1, sides, shape)])
        return self.grade(rows, color, True, True, smooth)

    def cano(self, path, radii, color, sides=8, smooth=60, up=(0, 0, 1), caps=True, shape=2.0, tones=None, redondo=False, spin=0.5):
        path = np.asarray(path, float)
        radii = [radii] * len(path) if np.isscalar(radii) or isinstance(radii, tuple) else list(radii)
        side, rows = None, []
        frames = []
        for i in range(len(path)):
            t = unit(path[min(len(path) - 1, i + 1)] - path[max(0, i - 1)])
            if side is None:
                side = np.cross(up, t)
                if np.linalg.norm(side) < 1e-3: side = np.cross((1, 0, 0.1), t)
            side = unit(side - t * (side @ t))
            frames.append((t, side, np.cross(t, side)))

        def anel(p, frame, r, scale=1.0):
            wide, tall = (r, r) if np.isscalar(r) else r
            out = []
            for s in range(sides):
                a = (s + spin) * math.tau / sides
                x, y = math.cos(a), math.sin(a)
                k = (abs(x) ** shape + abs(y) ** shape) ** (-1 / shape)
                out.append(p + frame[1] * x * k * wide * scale + frame[2] * y * k * tall * scale)
            return out

        def menor(r): return r if np.isscalar(r) else min(r)
        if redondo:
            r = menor(radii[0])
            rows += [anel(path[0] - frames[0][0] * r * 0.85, frames[0], radii[0], 0.45), anel(path[0] - frames[0][0] * r * 0.5, frames[0], radii[0], 0.85)]
        rows += [anel(p, f, r) for p, f, r in zip(path, frames, radii)]
        if redondo:
            r = menor(radii[-1])
            rows += [anel(path[-1] + frames[-1][0] * r * 0.5, frames[-1], radii[-1], 0.85), anel(path[-1] + frames[-1][0] * r * 0.85, frames[-1], radii[-1], 0.45)]
            if tones: tones = [tones[0]] * 2 + list(tones) + [tones[-1]] * 2
        return self.grade(rows, color, True, caps, smooth, tones)

    def torno(self, base, axis, profile, color, sides=14, smooth=40, tones=None, flat=1.0, up=(0, 0, 1)):
        frame = olha(axis, up)
        base = np.asarray(base, float)
        rows = [[base + frame @ np.array([math.cos(math.tau * (s + 0.5) / sides) * r, math.sin(math.tau * (s + 0.5) / sides) * r * flat, h]) for s in range(sides)] for r, h in profile]
        return self.grade(rows, color, True, True, smooth, tones)

    def aro(self, center, frame, rx, ry, thick, color, seg=16, sides=6, shape=2.0, smooth=70, start=0.0, turn=1.0):
        center = np.asarray(center, float)
        wide, tall = (thick, thick) if np.isscalar(thick) else thick
        loop = oval(rx, ry, seg, shape)
        if turn < 1:
            loop = np.array([oval(rx, ry, 720, shape)[int((start + turn * i / (seg - 1)) * 720) % 720] for i in range(seg)])
        rows = []
        for i in range(seg):
            a, b = (loop[(i + 1) % seg], loop[i - 1]) if turn >= 1 else (loop[min(seg - 1, i + 1)], loop[max(0, i - 1)])
            t = unit(a - b)
            n = np.array([t[1], -t[0]])
            if n @ loop[i] < 0: n = -n
            rows.append([center + frame @ np.array([loop[i][0] + n[0] * math.cos(c) * wide, loop[i][1] + n[1] * math.cos(c) * wide, math.sin(c) * tall]) for c in (math.tau * (s + 0.5) / sides for s in range(sides))])
        if turn >= 1: rows.append(rows[0])
        if turn < 1: return self.grade(rows, color, True, True, smooth)
        points, faces = [p for row in rows[:-1] for p in row], []
        for i in range(seg):
            for s in range(sides):
                a, b = i * sides + s, i * sides + (s + 1) % sides
                c, d = (i + 1) % seg * sides + s, (i + 1) % seg * sides + (s + 1) % sides
                faces += [(a, b, d), (a, d, c)]
        return self.solido(points, faces, color, smooth)

    def placa(self, outline, thick, color, frame=None, center=(0, 0, 0), bevel=0.004, back=None, rim=None, smooth=35, dome=0.0, bend=None):
        outline = np.asarray(outline, float)
        frame = np.eye(3) if frame is None else frame
        center, count, h = np.asarray(center, float), len(outline), thick / 2
        inner = recuo(outline, bevel)
        cut = min(bevel, h * 0.8)
        layers = [(inner, h), (outline, h - cut), (outline, -h + cut), (inner, -h)]

        def leva(q, z):
            p = np.array([q[0], q[1], z])
            if bend is not None: p = bend(p)
            return center + frame @ p
        points = [leva(q, z) for ring, z in layers for q in ring]
        faces, tint = [], []
        for l in range(3):
            for s in range(count):
                n = (s + 1) % count
                a, b, c, d = l * count + s, l * count + n, (l + 1) * count + s, (l + 1) * count + n
                faces += [(a, c, d), (a, d, b)]
                tint += [(rim or color)] * 2
        area = sum(outline[i][0] * outline[(i + 1) % count][1] - outline[(i + 1) % count][0] * outline[i][1] for i in range(count))
        if dome:
            middle = inner.mean(axis=0)
            ring = middle + (inner - middle) * 0.55
            base = len(points)
            points += [leva(q, h + dome * 0.75) for q in ring] + [leva(middle, h + dome)]
            for s in range(count):
                n = (s + 1) % count
                faces += [(s, n, base + n), (s, base + n, base + s), (base + s, base + n, base + count)]
                tint += [color] * 3
        else:
            for t in tessellate_polygon([[Vector((q[0], q[1], 0)) for q in inner]]):
                p, q, r = (inner[i] for i in t)
                up = (q[0] - p[0]) * (r[1] - p[1]) - (q[1] - p[1]) * (r[0] - p[0]) > 0
                faces.append(tuple(t) if up == (area > 0) else tuple(t)[::-1])
                tint.append(color)
        for t in tessellate_polygon([[Vector((q[0], q[1], 0)) for q in inner]]):
            p, q, r = (inner[i] for i in t)
            up = (q[0] - p[0]) * (r[1] - p[1]) - (q[1] - p[1]) * (r[0] - p[0]) > 0
            t = tuple(t) if up != (area > 0) else tuple(t)[::-1]
            faces.append(tuple(3 * count + i for i in t))
            tint.append(back or color)
        return self.solido(points, faces, tint, smooth)

    def faixa(self, path, wide, thick, color, out, smooth=50, edge=None, caps=True):
        path = np.asarray(path, float)
        count, rows = len(path), []
        for i in range(count):
            t = unit(path[min(count - 1, i + 1)] - path[max(0, i - 1)])
            n = np.asarray(out(path[i]) if callable(out) else out[i] if np.ndim(out) == 2 else out, float)
            n = unit(n - t * (n @ t))
            side = np.cross(n, t)
            w = (wide(i / (count - 1)) if callable(wide) else wide) / 2
            h = (thick(i / (count - 1)) if callable(thick) else thick) / 2
            c = min(w * 0.45, h * 1.6)
            rows.append([path[i] + side * x + n * y for x, y in ((-w, -h), (-w, h * 0.25), (-w + c, h), (w - c, h), (w, h * 0.25), (w, -h))])
        start = len(self.faces)
        self.grade(rows, color, True, caps, smooth)
        if edge is None: return self
        for f in range(start, min(len(self.faces), start + (count - 1) * 12)):
            if (f - start) % 12 // 2 in (0, 1, 3, 4): self.colors[f] = edge
        return self

    def pontos(self, path, out, color, count, size=0.012, wide=0.0035, lift=0.0015, cross=False):
        path = curva(path, count * 2 + 1) if len(path) > 2 else np.linspace(path[0], path[1], count * 2 + 1)
        for i in range(count):
            p = path[i * 2 + 1]
            t = unit(path[i * 2 + 2] - path[i * 2])
            n = np.asarray(out(p) if callable(out) else out, float)
            n = unit(n - t * (n @ t))
            if cross: t = np.cross(n, t)
            s = np.cross(n, t)
            p = p + n * lift
            points = [p + t * size / 2, p - t * size / 2, p + s * wide / 2 - n * 0.001, p - s * wide / 2 - n * 0.001, p + n * wide * 0.7, p - n * wide]
            self.solido(points, [(0, 2, 4), (2, 1, 4), (1, 3, 4), (3, 0, 4), (2, 0, 5), (1, 2, 5), (3, 1, 5), (0, 3, 5)], color, 20)
        return self

    def pena(self, base, tip, wide, normal, color, tipcolor=None, thick=0.012, rows=6, bend=0.0, split=0.72, point=0.55, quill=None):
        base, tip = np.asarray(base, float), np.asarray(tip, float)
        way = tip - base
        size = np.linalg.norm(way)
        way = way / size
        n = unit(np.asarray(normal, float) - way * (np.asarray(normal, float) @ way))
        s = np.cross(n, way)
        rings, tones = [], []
        for i in range(rows + 1):
            t = i / rows
            grow = (0.42 + 0.58 * math.sin(min(1.0, t / 0.55) * math.pi / 2)) * (1 if t < 0.62 else max(0.02, 1 - ((t - 0.62) / 0.38) ** (1.2 + point * 2)))
            w, h = wide / 2 * grow, thick / 2 * (0.4 + 0.6 * min(1, grow * 1.4))
            c = base + way * size * t + s * bend * math.sin(t * math.pi * 0.6) + n * 0.0
            rings.append([c - s * w - n * h * 0.5, c - s * w * 0.45 + n * h * 0.45, c + n * h, c + s * w * 0.45 + n * h * 0.45, c + s * w - n * h * 0.5, c - n * h * 0.9])
            if i < rows: tones.append(tipcolor if tipcolor and t + 0.5 / rows > split else color)
        self.grade(rings, color, True, True, 34, tones)
        return self

    def pluma(self, base, tip, wide, normal, color, tipcolor=None, thick=0.022, bend=0.0, arch=0.0, plan=((0, 0.5), (0.3, 0.86), (0.6, 1.0), (0.8, 0.88), (0.93, 0.56), (1.0, 0.16)), tinge=3):
        base, tip = np.asarray(base, float), np.asarray(tip, float)
        size = np.linalg.norm(tip - base)
        way = (tip - base) / size
        n = unit(np.asarray(normal, float) - way * (np.asarray(normal, float) @ way))
        s = np.cross(n, way)
        rings, tones = [], []
        for i, (t, w) in enumerate(plan):
            c = base + way * size * t + s * bend * math.sin(t * math.pi) + n * arch * math.sin(t * math.pi)
            w, h = w * wide / 2, thick / 2 * (0.45 + 0.55 * w)
            rings.append([c - s * w - n * h * 0.2, c + n * h, c + s * w - n * h * 0.2, c - n * h * 0.8])
            if i: tones.append(tipcolor if tipcolor and i >= tinge else color)
        return self.grade(rings, color, True, True, 62, tones)

    def manto(self, spots, mask, thick, tone, back, smooth=70):
        spots = np.asarray(spots, float)
        rows, columns = spots.shape[:2]
        normal = unit(np.cross(np.gradient(spots, axis=0), np.gradient(spots, axis=1)))
        if normal[..., 2].mean() > 0: normal = -normal
        top, low = spots + normal * thick / 2, spots - normal * thick / 2
        points = np.concatenate([top.reshape(-1, 3), low.reshape(-1, 3)])
        size, faces, tint, edges = rows * columns, [], [], {}
        probe = np.cross(top[1, 0] - top[0, 0], top[1, 1] - top[0, 0]) @ normal[0, 0]
        for i in range(rows - 1):
            for j in range(columns - 1):
                if not mask(i, j): continue
                a, b, c, d = i * columns + j, i * columns + j + 1, (i + 1) * columns + j, (i + 1) * columns + j + 1
                loop = [a, c, d, b] if probe > 0 else [a, b, d, c]
                for k in ((0, 1, 2), (0, 2, 3)):
                    faces.append(tuple(loop[q] for q in k))
                    tint.append(tone(i, j) if callable(tone) else tone)
                    faces.append(tuple(loop[q] + size for q in k[::-1]))
                    tint.append(back(i, j) if callable(back) else back)
                for q in range(4): edges[(loop[q], loop[(q + 1) % 4])] = tone(i, j) if callable(tone) else tone
        for (a, b), color in edges.items():
            if (b, a) in edges: continue
            faces += [(a, a + size, b + size), (a, b + size, b)]
            tint += [color] * 2
        faces = np.array(faces)
        keep = np.linalg.norm(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]), axis=1) > 1e-10
        start = len(self.faces)
        self.raw(points, faces, 'White', 'corpo', smooth)
        self.colors[start:] = np.array(tint, dtype=object)[keep]
        return self

    def massa(self, clay, triangles, base, symmetric=False, relax=1, tighten=4):
        return self.join(clay.mesh(triangles, base, symmetric, relax, tighten))

    def espelha(self, other_piece):
        start = len(self.points)
        self.add(flip(other_piece.points), other_piece.faces[:, ::-1], other_piece.colors, flip(other_piece.normals.reshape(-1, 3)).reshape(-1, 3, 3)[:, ::-1], other_piece.skins)
        return self

    def curvado(self, change, step=0.0006):
        corner = self.points[self.faces]
        flat = corner.reshape(-1, 3)
        n = self.normals.reshape(-1, 3)
        a = unit(np.where(np.abs(n[:, 1:2]) < 0.9, np.stack([-n[:, 2], np.zeros(len(n)), n[:, 0]], axis=1), np.stack([np.zeros(len(n)), n[:, 2], -n[:, 1]], axis=1)))
        b = np.cross(n, a)
        moved = change(flat)
        turned = unit(np.cross(change(flat + a * step) - moved, change(flat + b * step) - moved))
        self.points, self.normals = change(self.points), turned.reshape(-1, 3, 3)
        return self

    def giro(self, frame, pivot=(0, 0, 0), offset=(0, 0, 0)):
        pivot = np.asarray(pivot, float)
        self.points = (self.points - pivot) @ frame.T + pivot + np.asarray(offset, float)
        self.normals = self.normals @ frame.T
        return self

    def objeto(self, label, change=None, spots=None):
        spots = self.points if spots is None else spots
        points = spots if change is None else change(spots)
        normals = self.normals.reshape(-1, 3) if change is None else (change(self.normals.reshape(-1, 3)) - change(np.zeros((1, 3))))
        data = bpy.data.meshes.new(label)
        data.from_pydata([(-p[0], -p[2], p[1]) for p in points], [], [tuple(int(i) for i in f[::-1]) for f in self.faces])
        tones = list(dict.fromkeys(self.colors))
        for tone in tones: data.materials.append(swatch(tone))
        slots = {tone: i for i, tone in enumerate(tones)}
        data.polygons.foreach_set('material_index', [slots[c] for c in self.colors])
        data.polygons.foreach_set('use_smooth', [True] * len(self.faces))
        turned = unit(normals.reshape(-1, 3, 3)[:, ::-1].reshape(-1, 3))
        data.normals_split_custom_set([(-n[0], -n[2], n[1]) for n in turned])
        obj = bpy.data.objects.new(label, data)
        bpy.context.scene.collection.objects.link(obj)
        return obj


def gruda(clay, spots, lift=0.0, rounds=14):
    p = np.array(spots, float)
    for _ in range(rounds): p = p - clay.value(p)[:, None] * clay.gradient(p, 0.0015) * 0.9
    n = clay.gradient(p, 0.0015)
    return p + n * lift, n


def corrente(peca, path, count, size, thick, color, out, tones=None):
    path = np.asarray(path, float)
    along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(path, axis=0), axis=1))])
    for i in range(count):
        s = along[-1] * (i + 0.5) / count
        spot = np.array([np.interp(s, along, path[:, k]) for k in range(3)])
        way = unit(np.array([np.interp(s + 0.004, along, path[:, k]) - np.interp(s - 0.004, along, path[:, k]) for k in range(3)]))
        n = np.asarray(out(spot) if callable(out) else out, float)
        n = unit(n - way * (n @ way))
        if i % 2: n = np.cross(way, n)
        peca.aro(spot, np.stack([np.cross(way, n), way, n], axis=1), size * 0.58, size, thick, tones[i % len(tones)] if tones else color, 8, 4, 2.6, 80)
    return peca


def alcas(peca, color='CharLeatherDark', edge=None, wide=0.044, thick=0.014, x=0.135, from_y=1.27, from_z=-0.2, low=1.14, pad=None, buckle='Brass', steps=12, raiz=None):
    for side in (-1, 1):
        raiz = x + 0.012 if raiz is None else raiz
        path = curva([(side * raiz, from_y - 0.05, from_z), (side * (raiz * 0.35 + (x + 0.012) * 0.65), from_y + 0.05, from_z + 0.006), (side * (x + 0.01), 1.372, -0.142), (side * (x + 0.008), 1.411, -0.06), (side * (x + 0.006), 1.404, 0.03), (side * (x + 0.004), 1.357, 0.112), (side * x, 1.28, 0.172), (side * (x - 0.004), 1.2, 0.192), (side * (x - 0.008), low, 0.178)], steps + 1)
        center = np.array([side * x, 1.24, -0.02])

        def fora(p): return (p - center) * np.array([0.12, 1, 1])
        peca.faixa(path, wide, thick, color, fora, edge=edge)
        if pad: peca.faixa(path[steps // 5:steps * 2 // 3 + 1], wide * 1.28, thick * 1.6, pad, fora)
        if buckle:
            at = steps * 3 // 4
            out = unit(fora(path[at]))
            peca.aro(path[at] + out * thick * 0.5, olha(out, path[at + 1] - path[at - 1]), wide * 0.62, wide * 0.42, 0.0048, buckle, 8, 4, 4.0)
    return peca


def bandoleira(peca, side, color, wide=0.05, thick=0.013, edge=None, buckle='Brass', tones=None, back=((0.1, 1.27, -0.2), (0.215, 0.98, -0.175)), steps=22):
    top, end = back[:2]
    rest = [(-side * q[0], q[1], q[2]) for q in back[2:]]
    path = curva([(side * top[0], top[1], top[2]), (side * 0.128, 1.355, -0.165), (side * 0.148, 1.412, -0.06), (side * 0.146, 1.403, 0.035), (side * 0.118, 1.33, 0.142), (side * 0.03, 1.2, 0.203), (-side * 0.08, 1.085, 0.208), (-side * 0.175, 1.005, 0.165), (-side * 0.236, 0.965, 0.06), (-side * 0.246, 0.958, -0.05), (-side * end[0], end[1], end[2])] + rest, steps + 1)
    center = np.array([0, 1.12, 0.01])

    def fora(p):
        n = (p - center) * np.array([1, 0.1, 1])
        lift = np.clip((p[1] - 1.3) / 0.09, 0, 1)
        return unit(n) * (1 - lift) + np.array([0, 1, 0.15 * np.sign(p[2])]) * lift
    start = len(peca.faces)
    peca.faixa(path, wide, thick, color, fora, edge=edge)
    if tones:
        for f in range(start, min(len(peca.faces), start + steps * 12)):
            row, part = (f - start) // 12, (f - start) % 12 // 2
            if part == 2: peca.colors[f] = tones[row % len(tones)]
    if buckle:
        at = steps * 2 // 5
        out = unit(fora(path[at]))
        peca.aro(path[at] + out * thick * 0.5, olha(out, path[at + 1] - path[at - 1]), wide * 0.66, wide * 0.46, 0.0052, buckle, 8, 4, 4.0)
    return path


def luzes(turn):
    scene = bpy.context.scene
    for item in [o for o in scene.objects if o.type == 'LIGHT']: bpy.data.objects.remove(item, do_unlink=True)
    for energy, lift, around, soft in ((3.4, 48, 38, 0.06), (1.0, 20, -70, 0.4), (1.3, 35, 170, 0.2)):
        data = bpy.data.lights.new('luz', 'SUN')
        data.energy, data.angle = energy, soft
        light = bpy.data.objects.new('luz', data)
        a, b = math.radians(turn + around), math.radians(lift)
        way = Vector((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b)))
        light.rotation_euler = way.to_track_quat('Z', 'Y').to_euler()
        scene.collection.objects.link(light)


def estudio(width, height):
    scene = bpy.context.scene
    world = bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    background.inputs[0].default_value, background.inputs[1].default_value = (0.36, 0.45, 0.56, 1), 0.75
    data = bpy.data.cameras.new('camera')
    camera = bpy.data.objects.new('camera', data)
    scene.collection.objects.link(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = width, height
    scene.view_settings.view_transform = 'Standard'
    scene.render.film_transparent = False
    return camera


def foto(camera, path, turn, lift, center, tall):
    scene = bpy.context.scene
    a, b = math.radians(-90 - turn), math.radians(lift)
    way = Vector((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b)))
    camera.data.type = 'PERSP'
    camera.data.lens = 85
    camera.data.sensor_fit = 'VERTICAL'
    camera.data.sensor_height = 24
    far = tall / 2 / math.tan(math.atan(12 / 85))
    middle = Vector((-center[0], -center[2], center[1]))
    camera.location = middle + way * far
    camera.rotation_euler = way.to_track_quat('Z', 'Y').to_euler()
    luzes(-90 - turn)
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


vistas = {
    'costas': ('para', 180, 8, (0, 0.99, 0), 2.0), 'tres': ('para', 215, 12, (0, 0.99, 0), 2.0), 'lado': ('para', 270, 6, (0, 0.99, 0), 2.0), 'frente': ('para', 0, 8, (0, 0.99, 0), 2.0), 'quina': ('para', 38, 10, (0, 0.99, 0), 2.0),
    'corre': ('corre', 250, 10, (0, 1.0, 0), 2.2), 'agacha': ('agacha', 235, 14, (0, 0.72, 0), 1.9), 'deita': ('deita', 235, 24, (0, 0.35, -0.1), 2.3), 'arma': ('arma', 200, 12, (0, 0.99, 0), 2.0),
    'perto': ('para', 200, 10, (0, 1.12, -0.1), 1.15), 'pertolado': ('para', 135, 12, (0, 1.12, -0.1), 1.15), 'cintura': ('para', 25, 8, (0, 0.88, 0), 1.0), 'cinturacostas': ('para', 205, 10, (0, 0.88, 0), 1.0), 'cinturalado': ('para', 285, 8, (0, 0.88, 0), 1.0)}


def folha(pieces, names, bone, folder, shape='normal', wear=None, width=420, height=560):
    wear = wear or boneco.outfit(shirt=1, hair=1)
    os.makedirs(folder, exist_ok=True)
    scene = bpy.context.scene
    camera = estudio(width, height)
    dolls = {}
    for stance in dict.fromkeys(vistas[n][0] for n in names): dolls[stance] = boneco.put(wear, shape, stance)
    for label, piece in pieces:
        for stance, doll in dolls.items():
            for other_stance, others in dolls.items():
                for item in others: item.hide_render = other_stance != stance
            where = boneco.pose(stance)
            obj = piece.objeto(label, lambda p: boneco.carried(p, where, bone), boneco.vestida(piece.points, shape, bone)) if piece is not None else None
            for name in names:
                if vistas[name][0] != stance: continue
                foto(camera, os.path.join(folder, '%s_%s.png' % (label, name)), *vistas[name][1:])
            if obj: bpy.data.objects.remove(obj, do_unlink=True)


def confere(label, piece, skip=0):
    points = piece.points[piece.faces]
    area = np.linalg.norm(np.cross(points[:, 1] - points[:, 0], points[:, 2] - points[:, 0]), axis=1)
    low, high = piece.points.min(axis=0), piece.points.max(axis=0)
    print('%-12s tri %4d  tons %d  x %.2f..%.2f  y %.2f..%.2f  z %.2f..%.2f  finos %d' % (label, len(piece.faces), len(set(piece.colors)), low[0], high[0], low[1], high[1], low[2], high[2], int((area < 1e-7).sum())))


def grava(label, piece):
    obj = piece.objeto('peca')
    export('COSM/' + label, [obj])
    bpy.data.objects.remove(obj, do_unlink=True)


def roda(makers, bone, prefix, rest):
    args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
    options = dict(a.split('=', 1) for a in args if '=' in a)
    wanted = [int(n) for n in options.get('so', ','.join(str(i + 1) for i in range(len(makers)))).split(',')]
    reset()
    made = []
    for number in wanted:
        piece = makers[number - 1]()
        label = '%s_%02d' % (prefix, number)
        confere(label, piece)
        made.append((label, piece))
    if 'grava' in args:
        for label, piece in made: grava(label, piece)
    names = options.get('vistas', rest).split(',')
    if 'sem' in args: return
    wear = boneco.outfit(shirt=int(options.get('camisa', 1)), vest=int(options['colete']) if 'colete' in options else None, hair=int(options.get('cabelo', 1)))
    folha(made, names, bone, os.path.join(root, 'shots/m', options.get('pasta', prefix)), options.get('corpo', 'normal'), wear, int(options.get('largura', 420)), int(options.get('altura', 560)))
