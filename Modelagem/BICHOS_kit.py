import math
import sys
import numpy as np
import openvdb
from ilhado_blender import *


def vec(*values):
    return np.array(values, dtype=float)


def unit(v):
    v = np.asarray(v, dtype=float)
    size = np.linalg.norm(v, axis=-1, keepdims=True)
    return v / np.maximum(size, 1e-12)


def euler(x=0.0, y=0.0, z=0.0):
    a, b, c = math.radians(x), math.radians(y), math.radians(z)
    rx = np.array([[1, 0, 0], [0, math.cos(a), -math.sin(a)], [0, math.sin(a), math.cos(a)]])
    ry = np.array([[math.cos(b), 0, math.sin(b)], [0, 1, 0], [-math.sin(b), 0, math.cos(b)]])
    rz = np.array([[math.cos(c), -math.sin(c), 0], [math.sin(c), math.cos(c), 0], [0, 0, 1]])
    return ry @ rx @ rz


def facing(forward, up=(0, 1, 0)):
    f = unit(forward)
    r = np.cross(up, f)
    if np.linalg.norm(r) < 1e-5: r = np.cross((0, 0, 1), f)
    r = unit(r)
    return np.stack([r, np.cross(f, r), f], axis=1)


def flip(p):
    return np.asarray(p, dtype=float) * np.array([-1.0, 1.0, 1.0])


def other(bone):
    if bone.endswith('E'): return bone[:-1] + 'D'
    if bone.endswith('D'): return bone[:-1] + 'E'
    return bone


class Shape:
    def __init__(self, kind, data, k, bone, cut=False, tint=None):
        self.kind, self.data, self.k, self.bone, self.cut, self.tint = kind, data, k, bone, cut, tint

    def mirrored(self):
        d = dict(self.data)
        if self.kind == 'cone': d['a'], d['b'] = flip(d['a']), flip(d['b'])
        else:
            d['c'] = flip(d['c'])
            m = np.diag([-1.0, 1.0, 1.0])
            d['r'] = m @ d['r'] @ m
        return Shape(self.kind, d, self.k, other(self.bone), self.cut, self.tint)

    def distance(self, p):
        d = self.data
        if self.kind == 'ball':
            q = (p - d['c']) @ d['r']
            k0 = np.linalg.norm(q / d['s'], axis=-1)
            k1 = np.linalg.norm(q / (d['s'] * d['s']), axis=-1)
            return np.where(k1 > 1e-9, k0 * (k0 - 1.0) / np.maximum(k1, 1e-9), -np.min(d['s']))
        if self.kind == 'box':
            q = np.abs((p - d['c']) @ d['r']) - (d['s'] - d['round'])
            return np.linalg.norm(np.maximum(q, 0.0), axis=-1) + np.minimum(np.max(q, axis=-1), 0.0) - d['round']
        a, b, ra, rb = d['a'], d['b'], d['ra'], d['rb']
        ba = b - a
        l2 = float(ba @ ba)
        rr = ra - rb
        a2 = l2 - rr * rr
        if a2 <= 1e-10 or l2 < 1e-12:
            big, r = (a, ra) if ra > rb else (b, rb)
            return np.linalg.norm(p - big, axis=-1) - r
        il2 = 1.0 / l2
        pa = p - a
        y = pa @ ba
        z = y - l2
        cross = pa * l2 - np.expand_dims(y, -1) * ba
        x2 = np.sum(cross * cross, axis=-1)
        y2 = y * y * l2
        z2 = z * z * l2
        k = math.copysign(1.0, rr) * rr * rr * x2
        first = np.sqrt(np.maximum(x2 + z2, 0)) * il2 - rb
        second = np.sqrt(np.maximum(x2 + y2, 0)) * il2 - ra
        third = (np.sqrt(np.maximum(x2 * a2 * il2, 0)) + y * rr) * il2 - ra
        sz = np.sign(z) * a2 * z2
        sy = np.sign(y) * a2 * y2
        return np.where(sz > k, first, np.where(sy < k, second, third))


def smooth_min(a, b, k):
    if k <= 1e-6: return np.minimum(a, b)
    h = np.maximum(k - np.abs(a - b), 0.0) / k
    return np.minimum(a, b) - h * h * k * 0.25


class Clay:
    def __init__(self, voxel=0.012, soft=0.05):
        self.voxel, self.soft, self.shapes, self.paints, self.tint, self.crisp, self.lips = voxel, soft, [], [], None, voxel * 4.5, 0.0

    def put(self, shape, both):
        shape.tint = self.tint
        self.shapes.append(shape)
        if both: self.shapes.append(shape.mirrored())
        return self

    def ball(self, c, s, bone='corpo', k=0.05, rot=None, both=False, cut=False):
        s = np.array([s, s, s], dtype=float) if np.isscalar(s) else np.array(s, dtype=float)
        return self.put(Shape('ball', {'c': np.array(c, dtype=float), 's': s, 'r': np.eye(3) if rot is None else rot}, k, bone, cut), both)

    def box(self, c, s, bone='corpo', k=0.05, rot=None, round=0.03, both=False, cut=False):
        return self.put(Shape('box', {'c': np.array(c, dtype=float), 's': np.array(s, dtype=float), 'r': np.eye(3) if rot is None else rot, 'round': round}, k, bone, cut), both)

    def cone(self, a, b, ra, rb, bone='corpo', k=0.05, both=False, cut=False):
        return self.put(Shape('cone', {'a': np.array(a, dtype=float), 'b': np.array(b, dtype=float), 'ra': ra, 'rb': rb}, k, bone, cut), both)

    def chain(self, points, radii, bone='corpo', k=0.05, both=False):
        for i in range(len(points) - 1):
            name = bone if isinstance(bone, str) else bone[i]
            self.cone(points[i], points[i + 1], radii[i], radii[i + 1], name, k if i == 0 else 0.0 if k == 0 else 0.03, both)
        return self

    def paint(self, color, field):
        self.paints.append((color, field))
        return self

    def value(self, p):
        total = None
        for s in self.shapes:
            d = s.distance(p)
            if s.cut: total = -smooth_min(-total, d, s.k)
            else: total = d if total is None else smooth_min(total, d, s.k)
        return total

    def gradient(self, p, h=0.004):
        g = np.zeros_like(p)
        for i in range(3):
            step = np.zeros(3)
            step[i] = h
            g[:, i] = self.value(p + step) - self.value(p - step)
        return unit(g)

    def bounds(self):
        low, high = np.full(3, 1e9), np.full(3, -1e9)
        for s in self.shapes:
            if s.cut: continue
            d = s.data
            if s.kind == 'cone':
                for c, r in ((d['a'], d['ra']), (d['b'], d['rb'])): low, high = np.minimum(low, c - r), np.maximum(high, c + r)
            else:
                reach = np.abs(d['r']) @ d['s'] if s.kind == 'box' else np.sqrt((d['r'] ** 2) @ (d['s'] ** 2))
                low, high = np.minimum(low, d['c'] - reach), np.maximum(high, d['c'] + reach)
        return low - self.voxel * 4, high + self.voxel * 4

    def mesh(self, triangles, base, symmetric=True, relax=2, tighten=3):
        low, high = self.bounds()
        n = np.ceil((high - low) / self.voxel).astype(int) + 1
        axes = [low[i] + np.arange(n[i]) * self.voxel for i in range(3)]
        field = np.empty(tuple(n), dtype=np.float32)
        gy, gz = np.meshgrid(axes[1], axes[2], indexing='ij')
        slab = np.stack([np.zeros_like(gy), gy, gz], axis=-1)
        for i in range(n[0]):
            slab[..., 0] = axes[0][i]
            field[i] = self.value(slab)
        grid = openvdb.FloatGrid(self.voxel * 4)
        grid.copyFromArray(field)
        points, quads = grid.convertToQuads(isovalue=0.0)
        points = points.astype(float) * self.voxel + low
        points, faces = decimated(points, quads, triangles, relax)
        for _ in range(tighten): points -= np.clip(self.value(points), -self.voxel, self.voxel)[:, None] * self.gradient(points)
        if symmetric: points, faces = mirrored_half(points, faces, self.voxel * 0.5)
        colors = np.array([base] * len(faces), dtype=object)
        def pull(spots):
            for _ in range(2): spots = spots - np.clip(self.value(spots), -self.voxel, self.voxel)[:, None] * self.gradient(spots)
            return spots

        solid = [s for s in self.shapes if not s.cut]
        tones = [t for t in dict.fromkeys(s.tint for s in solid) if t and t != base]

        def nearest(tone):
            mine, rest = [s for s in solid if s.tint == tone], [s for s in solid if s.tint != tone]
            return lambda p: np.min(np.stack([s.distance(p) for s in rest]), axis=0) - np.min(np.stack([s.distance(p) for s in mine]), axis=0)

        for color, paint in [(t, nearest(t)) for t in tones] + self.paints:
            if self.crisp: points, faces, colors = refined(points, faces, colors, paint, pull, self.crisp)
            points, faces, colors = stained(points, faces, colors, paint(points), color)
        for _ in range(2): points -= np.clip(self.value(points), -self.voxel, self.voxel)[:, None] * self.gradient(points)
        out = Pile()
        normals = self.gradient(points)
        corner = normals[faces]
        middle = points[faces].mean(axis=1, keepdims=True)
        inner = points[faces] * 0.72 + middle * 0.28
        sampled = self.gradient(inner.reshape(-1, 3)).reshape(-1, 3, 3)
        sharp = np.sum(corner * sampled, axis=-1) < 0.86
        corner = np.where(sharp[..., None], sampled, corner)
        flat = unit(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]))
        bad = np.sum(corner * flat[:, None, :], axis=-1) < 0.2
        corner = np.where(bad[..., None], np.broadcast_to(flat[:, None, :], corner.shape), corner)
        out.add(points, faces, colors, corner, self.weights(points))
        return out

    def weights(self, points):
        near = {}
        for s in self.shapes:
            if s.cut and (not self.lips or s.bone == 'corpo'): continue
            d = np.abs(s.distance(points)) - self.lips if s.cut else s.distance(points)
            near[s.bone] = np.minimum(near[s.bone], d) if s.bone in near else d
        names = list(near)
        table = np.stack([near[n] for n in names], axis=1)
        table = np.exp(-(table - table.min(axis=1, keepdims=True)) / self.soft)
        table[table < 0.03] = 0
        table /= table.sum(axis=1, keepdims=True)
        return {names[i]: table[:, i] for i in range(len(names))}


def decimated(points, quads, triangles, relax):
    data = bpy.data.meshes.new('massa')
    data.from_pydata(points.tolist(), [], quads.tolist())
    obj = bpy.data.objects.new('massa', data)
    bpy.context.scene.collection.objects.link(obj)
    if relax:
        soften = obj.modifiers.new('a', 'SMOOTH')
        soften.factor, soften.iterations = 0.5, relax
    split = obj.modifiers.new('t', 'TRIANGULATE')
    split.min_vertices = 4
    total = len(quads) * 2
    if triangles < total:
        cut = obj.modifiers.new('d', 'DECIMATE')
        cut.ratio = triangles / total
    graph = bpy.context.evaluated_depsgraph_get()
    result = obj.evaluated_get(graph).to_mesh()
    result.calc_loop_triangles()
    out = np.array([v.co[:] for v in result.vertices], dtype=float)
    faces = np.array([t.vertices[:] for t in result.loop_triangles], dtype=int)
    obj.evaluated_get(graph).to_mesh_clear()
    bpy.data.objects.remove(obj, do_unlink=True)
    a, b, c = out[faces[:, 0]], out[faces[:, 1]], out[faces[:, 2]]
    if np.sum(np.cross(b - a, c - a) * (a - out.mean(axis=0))) < 0: faces = faces[:, ::-1]
    return out, faces


def stained(points, faces, colors, values, color):
    values = values.astype(float).copy()
    edges = np.concatenate([faces[:, [0, 1]], faces[:, [1, 2]], faces[:, [2, 0]]])
    a, b = values[edges[:, 0]], values[edges[:, 1]]
    cross = a * b < 0
    t = np.where(cross, a / np.where(cross, a - b, 1), 0.5)
    values[edges[cross & (t < 0.16), 0]] = 0
    values[edges[cross & (t > 0.84), 1]] = 0
    spots, table, out, tint = [p for p in points], {}, [], []

    def between(i, j):
        key = (i, j) if i < j else (j, i)
        if key not in table:
            u = values[i] / (values[i] - values[j])
            table[key] = len(spots)
            spots.append(points[i] + (points[j] - points[i]) * u)
        return table[key]

    for face, old in zip(faces, colors):
        v = values[face]
        if np.all(v >= 0) and np.any(v > 0): out.append(tuple(face)); tint.append(color); continue
        if np.all(v <= 0): out.append(tuple(face)); tint.append(old); continue
        ring = []
        for i in range(3):
            j = (i + 1) % 3
            ring.append((face[i], v[i]))
            if v[i] * v[j] < 0: ring.append((between(face[i], face[j]), 0.0))
        for sign, paint in ((1, color), (-1, old)):
            part = [index for index, value in ring if value * sign >= 0]
            for i in range(1, len(part) - 1): out.append((part[0], part[i], part[i + 1])); tint.append(paint)
    return np.array(spots), np.array(out, dtype=int), np.array(tint, dtype=object)


def mirrored_half(points, faces, snap):
    points = points.copy()
    points[np.abs(points[:, 0]) < snap, 0] = 0
    edges = np.concatenate([faces[:, [0, 1]], faces[:, [1, 2]], faces[:, [2, 0]]])
    for _ in range(6):
        a, b = points[edges[:, 0], 0], points[edges[:, 1], 0]
        cross = a * b < 0
        t = np.where(cross, a / np.where(cross, a - b, 1), 0.5)
        near = np.concatenate([edges[cross & (t < 0.18), 0], edges[cross & (t > 0.82), 1]])
        if len(near) == 0: break
        points[near, 0] = 0
    colors = np.array(['x'] * len(faces), dtype=object)
    points, faces, side = stained(points, faces, colors, points[:, 0], 'y')
    points[np.abs(points[:, 0]) < 1e-6, 0] = 0
    keep = faces[side == 'y']
    used = np.unique(keep)
    remap = np.full(len(points), -1)
    remap[used] = np.arange(len(used))
    half, keep = points[used], remap[keep]
    middle = half[:, 0] <= 1e-6
    half[middle, 0] = 0
    twin = np.where(middle, np.arange(len(half)), 0)
    twin[~middle] = len(half) + np.arange(int((~middle).sum()))
    return np.concatenate([half, flip(half[~middle])]), np.concatenate([keep, twin[keep][:, ::-1]])


def refined(points, faces, colors, field, pull, size, rounds=3):
    for _ in range(rounds):
        value = field(points)[faces]
        crossing = (value.min(axis=1) < 0) & (value.max(axis=1) > 0)
        marks = {}
        spots = []
        for face in faces[crossing]:
            for i in range(3):
                a, b = int(face[i]), int(face[(i + 1) % 3])
                key = (a, b) if a < b else (b, a)
                if key in marks or np.linalg.norm(points[a] - points[b]) <= size: continue
                marks[key] = len(points) + len(spots)
                spots.append((points[a] + points[b]) / 2)
        if not spots: break
        points = np.concatenate([points, pull(np.array(spots))])
        out, tint = [], []
        for face, color in zip(faces, colors):
            a, b, c = (int(i) for i in face)
            ab, bc, ca = (marks.get((min(i, j), max(i, j))) for i, j in ((a, b), (b, c), (c, a)))
            cut = [ab, bc, ca]
            count = sum(m is not None for m in cut)
            if count == 0: parts = [(a, b, c)]
            elif count == 3: parts = [(a, ab, ca), (ab, b, bc), (ca, bc, c), (ab, bc, ca)]
            else:
                while cut[0] is None or (count == 2 and cut[1] is None):
                    a, b, c = b, c, a
                    cut = [cut[1], cut[2], cut[0]]
                ab, bc = cut[0], cut[1]
                if count == 1: parts = [(a, ab, c), (ab, b, c)]
                elif np.linalg.norm(points[a] - points[bc]) < np.linalg.norm(points[ab] - points[c]): parts = [(ab, b, bc), (a, ab, bc), (a, bc, c)]
                else: parts = [(ab, b, bc), (a, ab, c), (ab, bc, c)]
            out += parts
            tint += [color] * len(parts)
        faces, colors = np.array(out, dtype=int), np.array(tint, dtype=object)
    return points, faces, colors


class Pile:
    def __init__(self):
        self.points, self.faces, self.colors, self.normals, self.skins = np.zeros((0, 3)), np.zeros((0, 3), int), np.zeros(0, object), np.zeros((0, 3, 3)), {}

    def add(self, points, faces, colors, normals, skins):
        before = len(self.points)
        self.faces = np.concatenate([self.faces, np.asarray(faces, int) + before])
        self.points = np.concatenate([self.points, points])
        self.colors = np.concatenate([self.colors, np.asarray(colors, object)])
        self.normals = np.concatenate([self.normals, normals])
        for name in set(self.skins) | set(skins):
            old = self.skins.get(name, np.zeros(before))
            self.skins[name] = np.concatenate([old, skins.get(name, np.zeros(len(points)))])
        return self

    def join(self, pile):
        return self.add(pile.points, pile.faces, pile.colors, pile.normals, pile.skins)

    def raw(self, points, faces, color, bone, smooth=None):
        points, faces = np.asarray(points, float), np.asarray(faces, int)
        flat = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
        keep = np.linalg.norm(flat, axis=1) > 1e-10
        faces, flat = faces[keep], unit(flat[keep])
        normals = np.repeat(flat[:, None, :], 3, axis=1)
        if smooth is not None:
            soft = np.zeros_like(points)
            area = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
            limit = math.cos(math.radians(smooth))
            normals = normals.copy()
            owners = [[] for _ in range(len(points))]
            for f, face in enumerate(faces):
                for v in face: owners[v].append(f)
            for f, face in enumerate(faces):
                for c, v in enumerate(face):
                    total = sum((area[g] for g in owners[v] if flat[g] @ flat[f] >= limit), np.zeros(3))
                    if np.linalg.norm(total) > 1e-12: normals[f, c] = unit(total)
        tint = [color] * len(faces) if isinstance(color, str) else [color(points[f].mean(axis=0)) for f in faces]
        skins = {bone: np.ones(len(points))} if isinstance(bone, str) else bone(points)
        return self.add(points, faces, tint, normals, skins)

    def tube(self, path, radii, color, bone, sides=8, smooth=70, flat=1.0, up=(0, 1, 0), caps=True, both=False, twist=0.0):
        path = np.asarray(path, float)
        count = len(path)
        rings = []
        side = None
        for i in range(count):
            t = unit(path[min(count - 1, i + 1)] - path[max(0, i - 1)])
            if side is None:
                side = np.cross(up, t)
                if np.linalg.norm(side) < 1e-3: side = np.cross((0, 0, 1), t)
            side = unit(side - t * (side @ t))
            top = np.cross(t, side)
            r = radii[i]
            wide, tall = (r, r * flat) if np.isscalar(r) else r
            angles = [(s + 0.5) * math.tau / sides + twist * i for s in range(sides)]
            rings.append([path[i] + side * math.cos(a) * wide + top * math.sin(a) * tall for a in angles])
        points = [p for ring in rings for p in ring]
        faces = []
        for i in range(count - 1):
            for s in range(sides):
                a, b = i * sides + s, i * sides + (s + 1) % sides
                c, d = a + sides, b + sides
                faces += [(a, b, d), (a, d, c)]
        if caps:
            points += [path[0], path[-1]]
            for s in range(sides):
                faces.append((len(points) - 2, (s + 1) % sides, s))
                last = (count - 1) * sides
                faces.append((len(points) - 1, last + s, last + (s + 1) % sides))
        self.raw(points, faces, color, bone, smooth)
        if both: self.raw(flip(np.array(points)), np.array(faces)[:, ::-1], color if isinstance(color, str) else (lambda p: color(flip(p))), other(bone) if isinstance(bone, str) else bone, smooth)
        return self

    def spike(self, base, tip, radius, color, bone, sides=7, bend=(0, 0, 0), smooth=70, both=False, steps=3, flat=1.0, blunt=0.06, up=(0, 1, 0)):
        base, tip, bend = np.asarray(base, float), np.asarray(tip, float), np.asarray(bend, float)
        path, radii = [], []
        for i in range(steps + 1):
            t = i / steps
            path.append(base + (tip - base) * t + bend * 4 * t * (1 - t))
            radii.append(radius * max(blunt, (1 - t) ** 0.85))
        return self.tube(path, radii, color, bone, sides, smooth, flat, up, True, both)

    def crystal(self, base, tip, radius, color, bone, sides=6, waist=0.72, spin=0.0, both=False, cap=None):
        base, tip = np.asarray(base, float), np.asarray(tip, float)
        frame = facing(tip - base, (0.3, 1, 0.2))
        size = np.linalg.norm(tip - base)
        rings = [(0.0, 0.8), (waist, 1.0), (1.0, 0.0)]
        points, faces = [], []
        for along, wide in rings[:2]:
            for s in range(sides):
                a = (s + spin) * math.tau / sides
                points.append(base + frame @ np.array([math.cos(a) * radius * wide, math.sin(a) * radius * wide, size * along]))
        points.append(tip)
        for s in range(sides):
            a, b = s, (s + 1) % sides
            faces += [(a, b, b + sides), (a, b + sides, a + sides), (a + sides, b + sides, 2 * sides)]
        tone = color if isinstance(color, str) else color
        self.raw(points, faces, tone, bone)
        if cap is not None:
            count = len(faces)
            for i in range(count): self.colors[len(self.colors) - count + i] = cap if i % 3 == 2 else color
        if both: self.crystal(flip(base), flip(tip), radius, color, other(bone), sides, waist, spin, False, cap)
        return self

    def rock(self, center, radii, seed, bone, tones=('RockLight', 'RockMid', 'RockDark'), count=15, rot=None, both=False):
        import bmesh
        center = np.asarray(center, float)
        radii = np.array([radii] * 3, float) if np.isscalar(radii) else np.asarray(radii, float)
        rot = np.eye(3) if rot is None else rot
        random = np.random.default_rng(seed)
        golden = math.pi * (3 - math.sqrt(5))
        cloud = []
        for i in range(count):
            y = 1 - 2 * (i + 0.5) / count
            r = math.sqrt(1 - y * y)
            a = golden * i + seed
            cloud.append(unit(np.array([math.cos(a) * r, y, math.sin(a) * r]) + random.normal(0, 0.16, 3)) * random.uniform(0.86, 1.08))
        shape = bmesh.new()
        for q in cloud: shape.verts.new(tuple(q))
        bmesh.ops.convex_hull(shape, input=shape.verts)
        bmesh.ops.triangulate(shape, faces=shape.faces)
        shape.verts.ensure_lookup_table()
        shape.verts.index_update()
        points = np.array([v.co[:] for v in shape.verts])
        faces = np.array([[v.index for v in f.verts] for f in shape.faces])
        shape.free()
        normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
        wrong = np.sum(normal * points[faces].mean(axis=1), axis=1) < 0
        faces[wrong] = faces[wrong][:, ::-1]
        points = center + (points * radii) @ rot.T
        flat = unit(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]))
        start = len(self.colors)
        self.raw(points, faces, tones[1], bone)
        self.colors[start:] = np.array([tones[0] if n[1] > 0.55 else tones[2] if n[1] < -0.1 else tones[1] for n in flat], dtype=object)[:len(self.colors) - start]
        if both:
            before = len(self.colors)
            self.raw(flip(points), faces[:, ::-1], tones[1], other(bone))
            self.colors[before:] = self.colors[start:before]
        return self

    def sphere(self, center, radii, color, bone, rot=None, rings=8, sides=12, both=False, top=0.0, bottom=1.0, shell=0.0, smooth=80):
        center = np.asarray(center, float)
        radii = np.array([radii] * 3, float) if np.isscalar(radii) else np.asarray(radii, float)
        rot = np.eye(3) if rot is None else rot
        points, faces = [], []

        def layer(scale):
            start = len(points)
            for i in range(rings + 1):
                lat = math.pi * (top + (bottom - top) * i / rings)
                for s in range(sides):
                    lon = math.tau * s / sides
                    points.append(center + rot @ (np.array([math.sin(lat) * math.cos(lon), math.cos(lat), math.sin(lat) * math.sin(lon)]) * radii * scale))
            return start

        def skin(start, invert):
            for i in range(rings):
                for s in range(sides):
                    a, b = start + i * sides + s, start + i * sides + (s + 1) % sides
                    c, d = a + sides, b + sides
                    pair = [(a, b, d), (a, d, c)]
                    faces.extend([f[::-1] for f in pair] if invert else pair)

        first = layer(1.0)
        skin(first, False)
        if shell > 0:
            second = layer(1.0 - shell)
            for s in range(sides):
                a, b = first + rings * sides + s, first + rings * sides + (s + 1) % sides
                c, d = second + rings * sides + s, second + rings * sides + (s + 1) % sides
                faces.extend([(a, b, d), (a, d, c)])
        self.raw(points, faces, color, bone, smooth)
        if both: self.sphere(flip(center), radii, color if isinstance(color, str) else (lambda p: color(flip(p))), other(bone), np.diag([-1.0, 1, 1]) @ rot @ np.diag([-1.0, 1, 1]), rings, sides, False, top, bottom, shell, smooth)
        return self

    def lid(self, center, radii, color, bone, open=0.45, tilt=0.0, pitch=0.0, yaw=0.0, both=False, grow=1.1, shell=0.09, rings=5, sides=16):
        radii = np.array([radii] * 3, float) if np.isscalar(radii) else np.asarray(radii, float)
        rot = euler(0, yaw, 0) @ euler(0, 0, tilt) @ euler(pitch, 0, 0)
        return self.sphere(center, radii * grow, color, bone, rot, rings, sides, both, 0.0, open, shell)

    def slab(self, outline, thickness, color, bone, frame=None, center=(0, 0, 0), bevel=0.25, smooth=30, both=False, back=None, dome=0.0):
        outline = np.asarray(outline, float)
        frame = np.eye(3) if frame is None else frame
        center = np.asarray(center, float)
        count = len(outline)
        middle = outline.mean(axis=0)
        inner = middle + (outline - middle) * (1 - bevel)
        h = thickness / 2
        layers = [(inner, h + dome * 0.6), (outline, h * 0.35), (outline, -h * 0.35), (inner, -h)]
        points = [center + frame @ np.array([q[0], q[1], z]) for ring, z in layers for q in ring]
        points += [center + frame @ np.array([middle[0], middle[1], h + dome]), center + frame @ np.array([middle[0], middle[1], -h])]
        faces = []
        for s in range(count):
            n = (s + 1) % count
            for l in range(3):
                a, b, c, d = l * count + s, l * count + n, (l + 1) * count + s, (l + 1) * count + n
                faces += [(a, c, d), (a, d, b)]
            faces.append((4 * count, s, n))
            faces.append((4 * count + 1, 3 * count + n, 3 * count + s))
        faces = np.array(faces)
        area = sum(outline[i][0] * outline[(i + 1) % count][1] - outline[(i + 1) % count][0] * outline[i][1] for i in range(count))
        if area < 0: faces = faces[:, ::-1]
        self.raw(points, faces, color, bone, smooth)
        if both: self.raw(flip(np.array(points)), faces[:, ::-1], color, other(bone), smooth)
        return self

    def block(self, center, size, color, bone, bevel=0.03, rot=None, both=False, taper=(1.0, 1.0), shear=0.0):
        center, half = np.asarray(center, float), np.asarray(size, float) / 2
        rot = np.eye(3) if rot is None else rot
        points, index = [], {}
        for sx in (-1, 1):
            for sy in (-1, 1):
                for sz in (-1, 1):
                    for axis in range(3):
                        q = half - bevel
                        q[axis] = half[axis]
                        q = q * np.array([sx, sy, sz])
                        grow = (q[1] / half[1] + 1) / 2
                        q[0] *= 1 + (taper[0] - 1) * grow
                        q[2] *= 1 + (taper[1] - 1) * grow
                        q[2] += shear * grow
                        index[(sx, sy, sz, axis)] = len(points)
                        points.append(center + rot @ q)
        faces = []

        def ring(ids):
            quad = [index[i] for i in ids]
            for i in range(1, len(quad) - 1): faces.append((quad[0], quad[i], quad[i + 1]))

        for axis in range(3):
            u, v = (axis + 1) % 3, (axis + 2) % 3
            for s in (-1, 1):
                loop = []
                for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                    sign = [0, 0, 0]
                    sign[axis], sign[u], sign[v] = s, a, b
                    loop.append((*sign, axis))
                ring(loop if s > 0 else loop[::-1])
            for a in (-1, 1):
                for b in (-1, 1):
                    loop = []
                    for end, side in ((-1, u), (1, u), (1, v), (-1, v)):
                        sign = [0, 0, 0]
                        sign[axis], sign[u], sign[v] = end, a, b
                        loop.append((*sign, side))
                    ring(loop)
        for sx in (-1, 1):
            for sy in (-1, 1):
                for sz in (-1, 1): ring([(sx, sy, sz, 0), (sx, sy, sz, 1), (sx, sy, sz, 2)])
        points, faces = np.array(points), np.array(faces)
        normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
        wrong = np.sum(normal * (points[faces].mean(axis=1) - points.mean(axis=0)), axis=1) < 0
        faces[wrong] = faces[wrong][:, ::-1]
        self.raw(points, faces, color, bone)
        if both: self.raw(flip(points), faces[:, ::-1], color, other(bone))
        return self

    def sheet(self, rows, color, bone, thickness=0.012, smooth=60, back=None, both=False):
        grid = np.asarray(rows, float)
        n, m = grid.shape[:2]
        du = np.gradient(grid, axis=0)
        dv = np.gradient(grid, axis=1)
        normal = unit(np.cross(du, dv))
        top, low = grid + normal * thickness / 2, grid - normal * thickness / 2
        points = np.concatenate([top.reshape(-1, 3), low.reshape(-1, 3)])
        faces, tint = [], []
        size = n * m

        def shade(i, j):
            return color if isinstance(color, str) else color(i / max(1, n - 2), j / max(1, m - 2))

        for i in range(n - 1):
            for j in range(m - 1):
                a, b, c, d = i * m + j, i * m + j + 1, (i + 1) * m + j, (i + 1) * m + j + 1
                tone = shade(i, j)
                faces += [(a, c, d), (a, d, b)]
                tint += [tone, tone]
                faces += [(a + size, d + size, c + size), (a + size, b + size, d + size)]
                tint += [back or tone] * 2
        rim = [(0, j, 0, j + 1) for j in range(m - 1)] + [(i, m - 1, i + 1, m - 1) for i in range(n - 1)] + [(n - 1, j + 1, n - 1, j) for j in range(m - 1)] + [(i + 1, 0, i, 0) for i in range(n - 1)]
        for i0, j0, i1, j1 in rim:
            a, b = i0 * m + j0, i1 * m + j1
            tone = shade(min(i0, i1, n - 2), min(j0, j1, m - 2))
            faces += [(a, b, b + size), (a, b + size, a + size)]
            tint += [tone, tone]
        faces = np.array(faces)
        start = len(self.faces)
        flat = np.linalg.norm(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]), axis=1) > 1e-10
        self.raw(points, faces, 'White', bone, smooth)
        self.colors[start:] = np.array(tint, dtype=object)[flat]
        if both:
            start = len(self.faces)
            self.raw(flip(points), faces[:, ::-1], 'White', other(bone) if isinstance(bone, str) else bone, smooth)
            self.colors[start:] = np.array(tint, dtype=object)[flat]
        return self

    def moved(self, frame, offset, bone=None):
        self.points = self.points @ frame.T + np.asarray(offset, float)
        self.normals = self.normals @ frame.T
        if bone: self.skins = {bone: np.ones(len(self.points))}
        return self

    def split(self, tones):
        chosen = np.isin(self.colors.astype(str), list(tones))
        out = Pile()
        used = np.unique(self.faces[chosen])
        remap = np.full(len(self.points), -1)
        remap[used] = np.arange(len(used))
        out.add(self.points[used], remap[self.faces[chosen]], self.colors[chosen], self.normals[chosen], {k: v[used] for k, v in self.skins.items()})
        rest = np.unique(self.faces[~chosen])
        remap[:] = -1
        remap[rest] = np.arange(len(rest))
        self.faces, self.colors, self.normals = remap[self.faces[~chosen]], self.colors[~chosen], self.normals[~chosen]
        self.points, self.skins = self.points[rest], {k: v[rest] for k, v in self.skins.items()}
        return out

    def reskin(self, bone):
        self.skins = {bone: np.ones(len(self.points))}
        return self


def jelly(tone):
    name = tone + '.gel'
    material = bpy.data.materials.get(name)
    if material: return material
    material = swatch(tone).copy()
    material.name = name
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Alpha'].default_value = 0.72
    shader.inputs['Roughness'].default_value = 0.2
    if hasattr(material, 'surface_render_method'): material.surface_render_method = 'BLENDED'
    if hasattr(material, 'use_transparency_overlap'): material.use_transparency_overlap = False
    material.use_backface_culling = True
    return material


def follow(clay):
    return lambda points: clay.weights(np.asarray(points, float))


def inside(*shapes):
    def field(p):
        return -np.min(np.stack([s.distance(p) for s in shapes]), axis=0)
    return field


def brush(c, s, rot=None):
    s = np.array([s, s, s], dtype=float) if np.isscalar(s) else np.array(s, dtype=float)
    return Shape('ball', {'c': np.array(c, dtype=float), 's': s, 'r': np.eye(3) if rot is None else rot}, 0, '')


def stroke(a, b, ra, rb):
    return Shape('cone', {'a': np.array(a, dtype=float), 'b': np.array(b, dtype=float), 'ra': ra, 'rb': rb}, 0, '')


def pair(*shapes):
    out = []
    for s in shapes: out += [s, Shape(s.kind, s.data, 0, 'E').mirrored()]
    return out


class Model:
    def __init__(self, name):
        reset()
        self.name, self.bones, self.parts = name, {}, []

    def bone(self, name, pivot, parent=None, both=False):
        self.bones[name] = (np.array(pivot, float), parent)
        if both: self.bones[other(name)] = (flip(pivot), None if parent is None else other(parent) if other(parent) in self.bones else parent)
        return self

    def part(self, label, pile, bone=None):
        self.parts.append((label, pile, bone))
        return self

    def swell(self, bones, pivot, scale):
        pivot = np.array(pivot, float)
        for name in bones: self.bones[name] = (pivot + (self.bones[name][0] - pivot) * scale, self.bones[name][1])
        for label, pile, bone in self.parts:
            weight = np.ones(len(pile.points)) if bone in bones else sum((pile.skins[b] for b in bones if b in pile.skins), np.zeros(len(pile.points)))
            pile.points = pile.points + (pile.points - pivot) * ((scale - 1) * weight)[:, None]
        return self

    def build(self):
        made, empties = [], {}
        scene = bpy.context.scene.collection
        for name, (pivot, parent) in self.bones.items():
            empty = bpy.data.objects.new(name, None)
            empty.empty_display_size = 0.05
            empty.location = (-pivot[0], -pivot[2], pivot[1])
            scene.objects.link(empty)
            empties[name] = empty
            made.append(empty)
        bpy.context.view_layer.update()
        for name, (pivot, parent) in self.bones.items():
            if parent is None: continue
            empties[name].parent = empties[parent]
            empties[name].matrix_parent_inverse = empties[parent].matrix_world.inverted()
        for label, pile, bone in self.parts:
            pivot = self.bones[bone][0] if bone else np.zeros(3)
            local = pile.points - pivot
            data = bpy.data.meshes.new(label)
            data.from_pydata([(-p[0], -p[2], p[1]) for p in local], [], [tuple(int(i) for i in f[::-1]) for f in pile.faces])
            tones = list(dict.fromkeys(pile.colors))
            for tone in tones: data.materials.append(jelly(tone) if label.startswith('Gel') else swatch(tone))
            slots = {tone: i for i, tone in enumerate(tones)}
            data.polygons.foreach_set('material_index', [slots[c] for c in pile.colors])
            data.polygons.foreach_set('use_smooth', [True] * len(pile.faces))
            normals = unit(pile.normals[:, ::-1].reshape(-1, 3))
            data.normals_split_custom_set([(-n[0], -n[2], n[1]) for n in normals])
            obj = bpy.data.objects.new(label, data)
            obj.location = (-pivot[0], -pivot[2], pivot[1])
            scene.objects.link(obj)
            if bone:
                bpy.context.view_layer.update()
                obj.parent = empties[bone]
                obj.matrix_parent_inverse = empties[bone].matrix_world.inverted()
            else:
                obj['pele'] = True
                for name in self.bones:
                    group = obj.vertex_groups.new(name=name)
                    table = pile.skins.get(name)
                    if table is None: continue
                    for i in np.nonzero(table > 0.001)[0]: group.add([int(i)], float(table[i]), 'REPLACE')
                missing = set(pile.skins) - set(self.bones)
                if missing: raise ValueError('osso ausente: ' + ', '.join(sorted(missing)))
            made.append(obj)
        bpy.context.view_layer.update()
        total = sum(len(pile.faces) for _, pile, _ in self.parts)
        everything = np.concatenate([pile.points for _, pile, _ in self.parts])
        print(self.name, 'triangulos', total, [len(pile.faces) for _, pile, _ in self.parts], 'de', np.round(everything.min(axis=0), 2), 'ate', np.round(everything.max(axis=0), 2))
        return made

    def finish(self, angles=(25, 90, 205, 0), pitch=12, size=560, zoom=1.35, shots=True):
        made = self.build()
        export('BICHOS/' + self.name, made)
        if shots and '-sem' not in sys.argv: preview(root.replace('\\', '/') + '/shots/m/' + self.name + '.png', angles, pitch, size, None, zoom)
