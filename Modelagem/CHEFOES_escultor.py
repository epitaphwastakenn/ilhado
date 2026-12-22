import math, os, random, sys
import bmesh, bpy
import numpy as np
import openvdb
from mathutils import Euler, Matrix, Quaternion, Vector
from ilhado_blender import export, palette, reset, swatch

flip = Matrix(((-1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))
back = flip.inverted()
shots = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'shots', 'modelos')
layers = {'': None, 'Brilho': 'glow', 'Polido': 'gloss', 'Gel': 'gel'}


def vec(p): return p if isinstance(p, Vector) else Vector(p)


def turn(euler):
    x, y, z = (math.radians(a) for a in euler)
    return Matrix.Rotation(y, 4, 'Y') @ Matrix.Rotation(x, 4, 'X') @ Matrix.Rotation(z, 4, 'Z')


def place(p=(0, 0, 0), euler=(0, 0, 0), s=1.0):
    size = (s, s, s) if isinstance(s, (int, float)) else s
    return Matrix.Translation(vec(p)) @ turn(euler) @ Matrix.Diagonal((*size, 1))


def aim(direction, up=(0, 1, 0)):
    forward = vec(direction).normalized()
    side = vec(up).cross(forward)
    if side.length < 1e-4: side = Vector((1, 0, 0)).cross(forward)
    if side.length < 1e-4: side = Vector((0, 0, 1)).cross(forward)
    side.normalize()
    top = forward.cross(side)
    return Matrix((side, top, forward)).transposed().to_4x4()


def curve(points, count):
    points = [vec(p) for p in points]
    if len(points) == 2: return [points[0].lerp(points[1], i / (count - 1)) for i in range(count)]
    lengths = [0.0]
    for a, b in zip(points, points[1:]): lengths.append(lengths[-1] + (b - a).length)
    result = []
    for i in range(count):
        d = lengths[-1] * i / (count - 1)
        k = min(max(np.searchsorted(lengths, d, side='right') - 1, 0), len(points) - 2)
        t = (d - lengths[k]) / max(1e-6, lengths[k + 1] - lengths[k])
        p0, p1, p2, p3 = points[max(0, k - 1)], points[k], points[k + 1], points[min(len(points) - 1, k + 2)]
        result.append(0.5 * ((2 * p1) + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (3 * p1 - p0 - 3 * p2 + p3) * t ** 3))
    return result


def spread(values, t):
    if isinstance(values, (int, float)): return values
    x = t * (len(values) - 1)
    k = min(int(x), len(values) - 2)
    return values[k] + (values[k + 1] - values[k]) * (x - k)


class Sdf:
    def __init__(self, h=0.15):
        self.h = h
        self.ops = []

    def add(self, f, low, high, k=0.3, op='+', sym=False):
        low, high = np.array(low, float), np.array(high, float)
        if sym:
            reach = max(abs(low[0]), abs(high[0]))
            low[0], high[0] = -reach, reach
        self.ops.append((f, low, high, k, op, sym))
        return self

    def ball(self, c, r, rot=None, **o):
        c = np.array(c, float)
        r = np.array((r, r, r) if isinstance(r, (int, float)) else r, float)
        m = None if rot is None else np.array(turn(rot).to_3x3())

        def f(p):
            q = p - c
            if m is not None: q = q @ m
            a = np.sqrt(((q / r) ** 2).sum(-1))
            b = np.sqrt(((q / (r * r)) ** 2).sum(-1))
            return np.where(a < 1e-5, -r.min(), a * (a - 1.0) / np.maximum(b, 1e-6))
        reach = r if m is None else np.full(3, r.max())
        return self.add(f, c - reach, c + reach, **o)

    def cap(self, a, b, ra, rb=None, **o):
        a, b = np.array(a, float), np.array(b, float)
        rb = ra if rb is None else rb
        axis = b - a
        size = max(1e-9, float(axis @ axis))

        def f(p):
            t = np.clip(((p - a) @ axis) / size, 0, 1)
            return np.sqrt(((p - a - t[..., None] * axis) ** 2).sum(-1)) - (ra + (rb - ra) * t)
        reach = max(ra, rb)
        return self.add(f, np.minimum(a, b) - reach, np.maximum(a, b) + reach, **o)

    def tube(self, points, radii, count=0, **o):
        path = curve(points, count) if count else [vec(p) for p in points]
        path = [np.array(p) for p in path]
        size = [spread(radii, i / (len(path) - 1)) for i in range(len(path))]

        def f(p):
            best = None
            for a, b, ra, rb in zip(path, path[1:], size, size[1:]):
                axis = b - a
                t = np.clip(((p - a) @ axis) / max(1e-9, float(axis @ axis)), 0, 1)
                d = np.sqrt(((p - a - t[..., None] * axis) ** 2).sum(-1)) - (ra + (rb - ra) * t)
                best = d if best is None else np.minimum(best, d)
            return best
        reach = max(size)
        return self.add(f, np.min(path, axis=0) - reach, np.max(path, axis=0) + reach, **o)

    def box(self, c, size, rot=None, r=0.1, **o):
        c, half = np.array(c, float), np.array(size, float) * 0.5
        m = None if rot is None else np.array(turn(rot).to_3x3())

        def f(p):
            q = p - c
            if m is not None: q = q @ m
            q = np.abs(q) - (half - r)
            return np.sqrt((np.maximum(q, 0) ** 2).sum(-1)) + np.minimum(q.max(-1), 0) - r
        reach = half if m is None else np.full(3, float(np.linalg.norm(half)))
        return self.add(f, c - reach, c + reach, **o)

    def cut(self, point, normal, k=0.05):
        point, normal = np.array(point, float), np.array(vec(normal).normalized())
        self.ops.append((lambda p: (p - point) @ normal, None, None, k, 'plane', False))
        return self

    def warp(self, f):
        self.ops.append((f, None, None, 0, 'warp', False))
        return self

    def value(self, points):
        p = np.atleast_2d(np.array([tuple(x) for x in points], float))
        total = np.full(len(p), 50.0)
        for f, a, b, k, op, sym in self.ops:
            if op == 'warp':
                total = f(p, total)
                continue
            q = p.copy()
            if sym: q[:, 0] = np.abs(q[:, 0])
            d = f(q)
            if op == '+':
                t = np.clip(0.5 + 0.5 * (total - d) / max(k, 1e-6), 0, 1)
                total = total + (d - total) * t - k * t * (1 - t)
            else:
                d = -d if op == '-' else d
                t = np.clip(0.5 - 0.5 * (total - d) / max(k, 1e-6), 0, 1)
                total = total + (d - total) * t + k * t * (1 - t)
        return total

    def cast(self, start, way, reach=14.0, steps=160):
        start, way = vec(start), vec(way).normalized()
        path = [start + way * reach * i / steps for i in range(steps + 1)]
        values = self.value(path)
        outside = [i for i in range(steps) if values[i] <= 0 < values[i + 1]]
        if not outside: return start
        i = outside[-1]
        return path[i].lerp(path[i + 1], float(values[i] / (values[i] - values[i + 1])))

    def solve(self):
        h = self.h
        lows = np.array([op[1] - op[3] for op in self.ops if op[4] == '+'])
        highs = np.array([op[2] + op[3] for op in self.ops if op[4] == '+'])
        low = lows.min(0) - 4 * h
        size = np.ceil((highs.max(0) + 4 * h - low) / h).astype(int) + 1
        axes = [low[i] + np.arange(size[i]) * h for i in range(3)]
        grid = np.full(size, 4 * h, np.float32)
        for f, a, b, k, op, sym in self.ops:
            if a is None: window = tuple(slice(0, n) for n in size)
            else:
                first = np.clip(np.floor((a - low) / h - 4 - k / h), 0, size - 1).astype(int)
                last = np.clip(np.ceil((b - low) / h + 5 + k / h), 1, size).astype(int)
                window = tuple(slice(i, j) for i, j in zip(first, last))
            p = np.stack(np.meshgrid(*[axes[i][window[i]] for i in range(3)], indexing='ij'), -1)
            if op == 'warp':
                grid[window] = f(p, grid[window])
                continue
            if sym: p[..., 0] = np.abs(p[..., 0])
            d = f(p)
            old = grid[window]
            if op == '+':
                t = np.clip(0.5 + 0.5 * (old - d) / max(k, 1e-6), 0, 1)
                grid[window] = old + (d - old) * t - k * t * (1 - t)
            else:
                d = -d if op == '-' else d
                t = np.clip(0.5 - 0.5 * (old - d) / max(k, 1e-6), 0, 1)
                grid[window] = old + (d - old) * t + k * t * (1 - t)
        grid = np.clip(grid, -4 * h, 4 * h).astype(np.float32)
        volume = openvdb.FloatGrid(4 * h)
        volume.copyFromArray(grid)
        volume.transform = openvdb.createLinearTransform(voxelSize=h)
        points, quads = volume.convertToQuads(isovalue=0.0)
        return points.astype(float) + low, quads.astype(int)


def simplify(points, faces, triangles, mirror=False, smooth=1):
    mesh = bpy.data.meshes.new('barro')
    mesh.from_pydata([tuple(p) for p in points], [], [tuple(int(i) for i in f) for f in faces])
    obj = bpy.data.objects.new('barro', mesh)
    bpy.context.scene.collection.objects.link(obj)
    if smooth:
        relax = obj.modifiers.new('alisa', 'SMOOTH')
        relax.factor = 0.5
        relax.iterations = smooth
    reduce = obj.modifiers.new('reduz', 'DECIMATE')
    reduce.ratio = min(1.0, triangles / max(1, 2 * len(faces)))
    reduce.use_collapse_triangulate = True
    if mirror:
        reduce.use_symmetry = True
        reduce.symmetry_axis = 'X'
    graph = bpy.context.evaluated_depsgraph_get()
    result = obj.evaluated_get(graph).to_mesh()
    result.calc_loop_triangles()
    vertices = np.array([v.co[:] for v in result.vertices])
    tris = np.array([t.vertices[:] for t in result.loop_triangles])
    obj.evaluated_get(graph).to_mesh_clear()
    bpy.data.objects.remove(obj, do_unlink=True)
    bpy.data.meshes.remove(mesh)
    a, b, c = vertices[tris[:, 0]], vertices[tris[:, 1]], vertices[tris[:, 2]]
    volume = (np.cross(b, c) * a).sum()
    if volume < 0: tris = tris[:, ::-1]
    return vertices, tris


def stain(vertices, tris, base, rules):
    bm = bmesh.new()
    made = [bm.verts.new(p) for p in vertices]
    color = bm.faces.layers.int.new('cor')
    names = [base]
    for t in tris:
        try: bm.faces.new([made[i] for i in t])
        except ValueError: pass
    for f, name in rules:
        bm.verts.ensure_lookup_table()
        bm.verts.index_update()
        points = np.array([v.co[:] for v in bm.verts])
        value = np.asarray(f(points), float)
        for edge in bm.edges:
            a, b = edge.verts[0].index, edge.verts[1].index
            va, vb = value[a], value[b]
            if va * vb >= 0: continue
            t = va / (va - vb)
            if t < 0.12: value[a] = 0
            elif t > 0.88: value[b] = 0
        signs = {v: value[v.index] for v in bm.verts}
        for edge in list(bm.edges):
            a, b = edge.verts
            va, vb = signs[a], signs[b]
            if va * vb >= 0: continue
            _, fresh = bmesh.utils.edge_split(edge, a, va / (va - vb))
            signs[fresh] = 0.0
        for face in list(bm.faces):
            zeros = [v for v in face.verts if signs[v] == 0]
            if len(face.verts) == 3: continue
            if len(zeros) >= 2:
                for i in range(len(zeros)):
                    for j in range(i + 1, len(zeros)):
                        a, b = zeros[i], zeros[j]
                        if any(b in e.verts for e in a.link_edges): continue
                        try:
                            bmesh.utils.face_split(face, a, b)
                            break
                        except ValueError: continue
                    else: continue
                    break
        if name not in names: names.append(name)
        slot = names.index(name)
        for face in bm.faces:
            total = [signs[v] for v in face.verts]
            if min(total) < 0 and max(total) <= 0: face[color] = slot
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 3])
    bm.verts.index_update()
    vertices = [v.co.copy() for v in bm.verts]
    faces = [[v.index for v in f.verts] for f in bm.faces]
    colors = [names[f[color]] for f in bm.faces]
    bm.free()
    return vertices, faces, colors


class Geo:
    def __init__(self):
        self.v, self.f, self.c, self.a = [], [], [], []

    def mesh(self, vertices, faces, colors, crease=40, matrix=None):
        start = len(self.v)
        m = matrix
        self.v.extend(vec(p) if m is None else m @ vec(p) for p in vertices)
        flipped = m is not None and m.determinant() < 0
        for i, face in enumerate(faces):
            order = [start + int(k) for k in face]
            self.f.append(order[::-1] if flipped else order)
            self.c.append(colors if isinstance(colors, str) else colors[i])
            self.a.append(crease if isinstance(crease, (int, float)) else crease[i])
        return self

    def put(self, other, matrix=None, recolor=None):
        matrix = matrix or Matrix.Identity(4)
        colors = [recolor.get(c, c) for c in other.c] if recolor else other.c
        return self.mesh(other.v, other.f, list(colors), list(other.a), matrix)

    def mirror(self, other): return self.put(other).put(other, Matrix.Diagonal((-1, 1, 1, 1)))

    def sculpt(self, sdf, triangles, base, rules=(), crease=180, mirror=False, smooth=1, matrix=None):
        points, quads = sdf.solve()
        vertices, tris = simplify(points, quads, triangles, mirror, smooth)
        return self.mesh(*stain(vertices, tris, base, list(rules)), crease, matrix)

    def bm(self, bm, colors, crease=0, matrix=None):
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.verts.index_update()
        names = colors if callable(colors) else (lambda face: colors)
        self.mesh([v.co.copy() for v in bm.verts], [[v.index for v in f.verts] for f in bm.faces], [names(f) for f in bm.faces], crease, matrix)
        bm.free()
        return self

    def loft(self, rings, colors, crease=40, closed=True, caps=(True, True), matrix=None):
        count, sides = len(rings), len(rings[0])
        vertices = [p for ring in rings for p in ring]
        faces, paint = [], []
        pick = colors if callable(colors) else (lambda i, s: colors)
        for i in range(count - 1):
            for s in range(sides if closed else sides - 1):
                n = (s + 1) % sides
                faces.append((i * sides + s, i * sides + n, (i + 1) * sides + n, (i + 1) * sides + s))
                paint.append(pick(i, s))
        for end, cap in enumerate(caps):
            if not cap: continue
            row = 0 if end == 0 else count - 1
            order = [row * sides + s for s in range(sides)]
            faces.append(order[::-1] if end == 0 else order)
            paint.append(pick(0 if end == 0 else count - 2, 0))
        middle = sum((vec(p) for p in vertices), Vector()) / len(vertices)
        volume = 0
        for face in faces:
            for k in range(1, len(face) - 1):
                a, b, c = (vec(vertices[face[x]]) - middle for x in (0, k, k + 1))
                volume += a.dot(b.cross(c))
        if volume < 0: faces = [f[::-1] for f in faces]
        return self.mesh(vertices, faces, paint, crease, matrix)

    def tube(self, points, radii, colors, sides=8, count=0, crease=60, flat=1.0, up=(0, 1, 0), caps=(True, True), spin=0.0, bumps=None):
        path = curve(points, count) if count else [vec(p) for p in points]
        rings, side = [], None
        last = len(path) - 1
        for i, p in enumerate(path):
            tangent = (path[min(last, i + 1)] - path[max(0, i - 1)]).normalized()
            if side is None:
                side = vec(up).cross(tangent)
                if side.length < 1e-3: side = Vector((0, 0, 1)).cross(tangent)
                if side.length < 1e-3: side = Vector((1, 0, 0)).cross(tangent)
            side = (side - tangent * side.dot(tangent)).normalized()
            top = tangent.cross(side)
            t = i / last
            r = max(spread(radii, t), 0.004)
            if bumps: r *= bumps(t, i)
            ring = []
            for s in range(sides):
                angle = (s + 0.5) * 2 * math.pi / sides + spin * t
                ring.append(p + side * math.cos(angle) * r + top * math.sin(angle) * r * flat)
            rings.append(ring)
        pick = colors if callable(colors) else (lambda t, s: colors)
        return self.loft(rings, lambda i, s: pick((i + 0.5) / last, s), crease, True, caps)

    def cone(self, p, d, r, length, color, sides=6, crease=30, tip=None):
        p, d = vec(p), vec(d).normalized()
        pick = color if tip is None else (lambda t, s: color if t < 0.5 else tip)
        if tip is None: return self.tube([p, p + d * length], [r, 0.0], pick, sides, 0, crease)
        return self.tube([p, p + d * length * 0.55, p + d * length], [r, r * 0.45, 0.0], pick, sides, 0, crease)

    def fang(self, p, d, r, length, color, bend=(0, 0, 0), sides=6, tip=None, count=4):
        p, d = vec(p), vec(d).normalized()
        points = [p + d * length * t + vec(bend) * t * t for t in np.linspace(0, 1, count)]
        pick = color if tip is None else (lambda t, s: color if t < 0.6 else tip)
        return self.tube(points, [r * (1 - t) ** 0.8 for t in np.linspace(0, 1, count)], pick, sides, 0, 50)

    def tuft(self, p, d, n, length, width, color, tip=None, bend=0.25, thick=0.32, crease=25):
        p, d, n = vec(p), vec(d).normalized(), vec(n).normalized()
        side = n.cross(d)
        if side.length < 1e-4: side = Vector((1, 0, 0)).cross(d)
        side.normalize()
        n = d.cross(side).normalized()
        stations = ((0.0, 0.62, 0.55), (0.34, 1.0, 1.0), (0.7, 0.62, 0.62))
        vertices, faces, colors = [], [], []
        for t, w, h in stations:
            middle = p + d * length * t - n * (bend * length * t * t) + n * (thick * width * 0.18)
            vertices += [middle - side * width * 0.5 * w, middle + n * thick * width * h, middle + side * width * 0.5 * w]
        vertices.append(p + d * length - n * bend * length)
        for i in range(2):
            for s in range(3):
                faces.append((i * 3 + s, i * 3 + (s + 1) % 3, i * 3 + 3 + (s + 1) % 3, i * 3 + 3 + s))
                colors.append(color)
        for s in range(3):
            faces.append((6 + s, 6 + (s + 1) % 3, 9))
            colors.append(tip or color)
        a, b, c = vertices[0], vertices[1], vertices[4]
        if (b - a).cross(c - a).dot(n - side) < 0: faces = [f[::-1] for f in faces]
        return self.mesh(vertices, faces, colors, crease)

    def leaf(self, p, d, n, length, width, color, fold=0.25, droop=0.2):
        p, d, n = vec(p), vec(d).normalized(), vec(n).normalized()
        side = n.cross(d).normalized()
        n = d.cross(side).normalized()
        middle = p + d * length * 0.45 - n * droop * length * 0.2
        end = p + d * length - n * droop * length
        left, right = middle - side * width * 0.5 + n * fold * width * 0.5, middle + side * width * 0.5 + n * fold * width * 0.5
        under = middle - n * width * 0.16
        return self.mesh([p, left, end, right, middle, under], [(0, 4, 1), (1, 4, 2), (0, 3, 4), (4, 3, 2), (0, 1, 5), (1, 2, 5), (0, 5, 3), (5, 2, 3)], color, 10)

    def crystal(self, p, d, r, length, color, tip=None, sides=6, lean=0.18, spin=None, neck=0.75, shoulder=0.72):
        p, d = vec(p), vec(d).normalized()
        frame = aim(d)
        spin = (p.x * 3.1 + p.z * 1.7) if spin is None else spin
        rings = []
        for at, size in ((0.0, neck), (shoulder, 1.0)):
            ring = []
            for s in range(sides):
                angle = spin + s * 2 * math.pi / sides
                wide = r * size * (1.0 + 0.16 * math.cos(angle * 2 + spin))
                slope = 0.1 * math.sin(angle + spin) * length * (1 if at else 0)
                ring.append(p + frame @ Vector((math.cos(angle) * wide, math.sin(angle) * wide, at * length + slope)))
            rings.append(ring)
        end = p + frame @ Vector((r * lean * math.cos(spin), r * lean * math.sin(spin), length))
        vertices = rings[0] + rings[1] + [end]
        faces, colors = [], []
        for s in range(sides):
            n = (s + 1) % sides
            faces.append((s, n, sides + n, sides + s))
            colors.append(color if not isinstance(color, (list, tuple)) else color[s % len(color)])
            faces.append((sides + s, sides + n, 2 * sides))
            colors.append(tip or (color if not isinstance(color, (list, tuple)) else color[(s + 1) % len(color)]))
        faces.append(tuple(reversed(range(sides))))
        colors.append(colors[0])
        a, b, c = vertices[0], vertices[1], vertices[sides]
        if (b - a).cross(c - a).dot((a + b) / 2 - p) < 0: faces = [f[::-1] for f in faces]
        return self.mesh(vertices, faces, colors, 0)

    def rock(self, c, size, seed, colors, rot=(0, 0, 0), cuts=9, bevel=0.12, crease=0, chop=0.26, segments=1):
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=2.0)
        rng = random.Random(seed)
        for _ in range(cuts):
            n = Vector((rng.uniform(-1, 1), rng.uniform(-1, 1), rng.uniform(-1, 1)))
            if n.length < 0.2: continue
            n.normalize()
            reach = sum(abs(x) for x in n)
            at = n * reach * (1 - rng.uniform(chop * 0.45, chop))
            cut = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=at, plane_no=n, clear_outer=True)
            edges = [e for e in cut['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
            if edges: bmesh.ops.contextual_create(bm, geom=edges)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.05)
        scale = Vector(size) * 0.5
        for v in bm.verts: v.co = Vector((v.co.x * scale.x, v.co.y * scale.y, v.co.z * scale.z))
        bmesh.ops.dissolve_limit(bm, angle_limit=0.02, verts=bm.verts, edges=bm.edges)
        if bevel > 0: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=bevel, segments=segments, profile=0.6, affect='EDGES', clamp_overlap=True)
        return self.bm(bm, colors, crease, place(c, rot))

    def box(self, c, size, color, rot=(0, 0, 0), bevel=0.06, crease=0, taper=None, segments=1, matrix=None):
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1.0)
        for v in bm.verts:
            v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
            if taper and v.co.y > 0: v.co = Vector((v.co.x * taper[0], v.co.y, v.co.z * taper[1]))
        if bevel > 0: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=min(bevel, min(size) * 0.45), segments=segments, profile=0.5, affect='EDGES', clamp_overlap=True)
        spot = place(c, rot)
        return self.bm(bm, color, crease, spot if matrix is None else matrix @ spot)

    def ball(self, c, r, color, rot=(0, 0, 0), detail=2, crease=180, matrix=None):
        bm = bmesh.new()
        bmesh.ops.create_icosphere(bm, subdivisions=detail, radius=1.0)
        r = (r, r, r) if isinstance(r, (int, float)) else r
        spot = place(c, rot, r)
        pick = (lambda face: color(face.calc_center_median())) if callable(color) else color
        return self.bm(bm, pick, crease, spot if matrix is None else matrix @ spot)

    def rod(self, a, b, ra, rb, color, sides=10, bevel=0.0, crease=40):
        a, b = vec(a), vec(b)
        rb = ra if rb is None else rb
        if bevel <= 0: return self.tube([a, b], [ra, rb], color, sides, 0, crease)
        d = (b - a).normalized()
        return self.tube([a, a + d * bevel, b - d * bevel, b], [ra - bevel, ra, rb, rb - bevel], color, sides, 0, crease)

    def lathe(self, profile, colors, sides=12, crease=35, matrix=None, squash=1.0):
        rings = [[Vector((math.cos((s + 0.5) * 2 * math.pi / sides) * r, y, math.sin((s + 0.5) * 2 * math.pi / sides) * r * squash)) for s in range(sides)] for r, y in ((max(r, 0.003), y) for r, y in profile)]
        pick = colors if isinstance(colors, str) or callable(colors) else (lambda i, s: colors[i % len(colors)])
        return self.loft(rings, pick, crease, True, (True, True), matrix)

    def ring(self, c, axis, radius, thick, color, sides=20, cross=6, crease=60, flat=1.0, arc=1.0, start=0.0):
        frame = aim(axis)
        c = vec(c)
        full = arc >= 1.0
        count = sides if full else sides + 1
        rows = []
        for i in range(count):
            a = start + arc * 2 * math.pi * i / sides
            out = Vector((math.cos(a), math.sin(a), 0))
            size = radius if isinstance(radius, (int, float)) else math.sqrt((out.x * radius[0]) ** 2 + (out.y * radius[1]) ** 2)
            row = []
            for s in range(cross):
                b = (s + 0.5) * 2 * math.pi / cross
                row.append(c + frame @ (out * (size + math.cos(b) * thick) + Vector((0, 0, math.sin(b) * thick * flat))))
            rows.append(row)
        if full: rows.append(rows[0])
        return self.loft(rows, color, crease, True, (not full, not full))

    def ribbon(self, points, width, color, normals, thick=0.05, count=0, crease=20, taper=None):
        path = curve(points, count) if count else [vec(p) for p in points]
        last = len(path) - 1
        rings = []
        for i, p in enumerate(path):
            tangent = (path[min(last, i + 1)] - path[max(0, i - 1)]).normalized()
            n = vec(normals(p) if callable(normals) else normals)
            n = (n - tangent * n.dot(tangent)).normalized()
            side = n.cross(tangent)
            w = spread(width, i / last) * 0.5
            rings.append([p - side * w + n * thick * 0.3, p + n * thick, p + side * w + n * thick * 0.3, p + side * w - n * thick * 0.5, p - side * w - n * thick * 0.5])
        pick = color if callable(color) else (lambda t, s: color)
        return self.loft(rings, lambda i, s: pick((i + 0.5) / last, s), crease)

    def slab(self, outline, normal, thick, color, bevel=0.05, crease=0, edge=None):
        n = vec(normal).normalized()
        points = [vec(p) for p in outline]
        middle = sum(points, Vector()) / len(points)
        near = [p + n * thick * 0.5 - (p - middle).normalized() * bevel for p in points]
        rows = [[p - n * thick * 0.5 for p in points], [p + n * (thick * 0.5 - bevel) for p in points], near]
        return self.loft(rows, (lambda i, s: color if edge is None or i else edge), crease)

    def rivet(self, p, n, r, color):
        frame = Matrix.Translation(vec(p)) @ aim(n) @ Matrix.Rotation(math.radians(90), 4, 'X')
        return self.lathe([(r, -r * 0.2), (r, r * 0.25), (r * 0.6, r * 0.6)], color, 6, 20, frame)


def surface(geo, spacing, seed=1, keep=None, limit=4000):
    rng = random.Random(seed)
    spots, total = [], 0.0
    table = []
    for face in geo.f:
        a = geo.v[face[0]]
        for k in range(1, len(face) - 1):
            b, c = geo.v[face[k]], geo.v[face[k + 1]]
            n = (b - a).cross(c - a)
            if n.length < 1e-8: continue
            total += n.length * 0.5
            table.append((total, a, b, c, n.normalized()))
    ends = [row[0] for row in table]
    taken = {}
    tries = int(min(60000, total / (spacing * spacing) * 14))
    for _ in range(tries):
        row = table[min(len(table) - 1, int(np.searchsorted(ends, rng.random() * total)))]
        u, v = rng.random(), rng.random()
        if u + v > 1: u, v = 1 - u, 1 - v
        p = row[1] + (row[2] - row[1]) * u + (row[3] - row[1]) * v
        if keep and not keep(p, row[4]): continue
        cell = tuple(int(math.floor(x / spacing)) for x in p)
        near = (taken.get((cell[0] + i, cell[1] + j, cell[2] + k), ()) for i in (-1, 0, 1) for j in (-1, 0, 1) for k in (-1, 0, 1))
        if any((q - p).length < spacing for group in near for q in group): continue
        taken.setdefault(cell, []).append(p)
        spots.append((p, row[4]))
        if len(spots) >= limit: break
    return spots


def orient(geo):
    owner = list(range(len(geo.v)))

    def root(i):
        while owner[i] != i:
            owner[i] = owner[owner[i]]
            i = owner[i]
        return i

    for face in geo.f:
        a = root(face[0])
        for i in face[1:]: owner[root(i)] = a
    shells = {}
    for k, face in enumerate(geo.f): shells.setdefault(root(face[0]), []).append(k)
    turned = 0
    for faces in shells.values():
        edges, volume = {}, 0.0
        center = geo.v[geo.f[faces[0]][0]]
        for k in faces:
            f = geo.f[k]
            for a, c in zip(f, f[1:] + f[:1]): edges[(min(a, c), max(a, c))] = edges.get((min(a, c), max(a, c)), 0) + 1
            for i in range(1, len(f) - 1): volume += (geo.v[f[0]] - center).dot((geo.v[f[i]] - center).cross(geo.v[f[i + 1]] - center))
        if volume >= 0 or any(n != 2 for n in edges.values()): continue
        turned += 1
        for k in faces: geo.f[k] = geo.f[k][::-1]
    return turned


class Part(Geo):
    def __init__(self, boss, name, parent, pivot, rest=(0, 0, 0), local=False):
        super().__init__()
        self.boss, self.name, self.parent, self.pivot, self.rest, self.local = boss, name, parent, vec(pivot), rest, local
        self.prop = False
        self.extra = {}

    def layer(self, name):
        if name not in self.extra: self.extra[name] = Geo()
        return self.extra[name]

    @property
    def glow(self): return self.layer('Brilho')

    @property
    def gloss(self): return self.layer('Polido')

    @property
    def gel(self): return self.layer('Gel')

    def origin(self): return Vector() if self.local else self.pivot

    def offset(self):
        if self.parent is None or self.local: return self.pivot
        owner = self.boss.parts[self.parent]
        return self.pivot - (owner.pivot if not owner.local else Vector())


class Boss:
    def __init__(self, name):
        reset()
        self.name = name
        self.parts = {}
        self.objects = {}
        self.hot = {}
        self.shine = ()

    def part(self, name, parent=None, pivot=(0, 0, 0), rest=(0, 0, 0), local=False, prop=False):
        part = Part(self, name, parent, pivot, rest, local)
        part.prop = prop
        self.parts[name] = part
        return part

    def solid(self, name, geo, origin):
        mesh = bpy.data.meshes.new(name)
        bm = bmesh.new()
        made = [bm.verts.new((-(p.x - origin.x), -(p.z - origin.z), p.y - origin.y)) for p in geo.v]
        colors = sorted(set(geo.c))
        crease = bm.faces.layers.float.new('dobra')
        for face, color, angle in zip(geo.f, geo.c, geo.a):
            order = [made[i] for i in reversed(face)]
            if len(set(order)) < 3: continue
            try: fresh = bm.faces.new(order)
            except ValueError: continue
            fresh.material_index = colors.index(color)
            fresh[crease] = angle
            fresh.smooth = True
        bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=0.0005)
        bm.normal_update()
        for edge in bm.edges:
            if len(edge.link_faces) != 2: continue
            limit = min(edge.link_faces[0][crease], edge.link_faces[1][crease])
            if limit < 180 and math.degrees(edge.calc_face_angle(0)) > limit: edge.smooth = False
        bm.faces.layers.float.remove(crease)
        loose = [v for v in bm.verts if not v.link_faces]
        bmesh.ops.delete(bm, geom=loose, context='VERTS')
        bm.to_mesh(mesh)
        bm.free()
        for color in colors:
            swatch(color).use_backface_culling = True
            mesh.materials.append(swatch(color))
        obj = bpy.data.objects.new(name, mesh)
        obj.location = (-origin.x, -origin.z, origin.y)
        bpy.context.scene.collection.objects.link(obj)
        return obj

    def save(self):
        total = 0
        for part in self.parts.values():
            for suffix, geo in [('', part)] + sorted(part.extra.items()):
                if not geo.f: continue
                geo.f = [list(f) for f in geo.f]
                turned = orient(geo)
                if suffix == 'Brilho' or part.name in self.shine: geo.c = [self.hot.get(c, c) for c in geo.c]
                name = part.name + ('_' + suffix if suffix else '')
                if turned: print('  desvirou', turned, 'cascas em', name)
                self.objects[name] = (self.solid(name, geo, part.origin()), part)
                count = sum(len(f) - 2 for f in geo.f)
                total += count
                print('  %-24s %6d' % (name, count))
        print('TOTAL', self.name, total)
        for part in self.parts.values():
            if part.name in self.objects: continue
            empty = bpy.data.objects.new(part.name, None)
            origin = part.origin()
            empty.location = (-origin.x, -origin.z, origin.y)
            bpy.context.scene.collection.objects.link(empty)
        bpy.context.view_layer.update()
        export('CHEFOES/' + self.name)

    def worlds(self, angles=None, shift=None, scales=None):
        angles, shift, scales = angles or {}, shift or {}, scales or {}
        world = {}
        for part in self.parts.values():
            base = world[part.parent] if part.parent else Matrix.Identity(4)
            euler = angles.get(part.name)
            matrix = base @ Matrix.Translation(part.offset() + vec(shift.get(part.name, (0, 0, 0)))) @ (part.rest if isinstance(part.rest, Matrix) else turn(part.rest))
            if euler is not None: matrix = matrix @ turn(euler)
            if part.name in scales: matrix = matrix @ place(s=scales[part.name])
            world[part.name] = matrix
        return world

    def fuse(self, names, angles, shift, voxel, triangles):
        world = self.worlds(angles, shift)
        points, faces = [], []
        for name in names:
            part = self.parts[name]
            for geo in [part] + list(part.extra.values()):
                start = len(points)
                points += [world[name] @ (p - part.origin()) for p in geo.v]
                faces += [[start + i for i in f] for f in geo.f]
        mesh = bpy.data.meshes.new('fusao')
        mesh.from_pydata([tuple(p) for p in points], [], faces)
        obj = bpy.data.objects.new('fusao', mesh)
        bpy.context.scene.collection.objects.link(obj)
        remesh = obj.modifiers.new('voxel', 'REMESH')
        remesh.mode = 'VOXEL'
        remesh.voxel_size = voxel
        graph = bpy.context.evaluated_depsgraph_get()
        solid = obj.evaluated_get(graph).to_mesh()
        vertices = np.array([v.co[:] for v in solid.vertices])
        polygons = [list(p.vertices) for p in solid.polygons]
        obj.evaluated_get(graph).to_mesh_clear()
        bpy.data.objects.remove(obj, do_unlink=True)
        return simplify(vertices, polygons, triangles, False, 2)

    def pose(self, angles=None, shift=None, scales=None):
        world = self.worlds(angles, shift, scales)
        for name, (obj, part) in self.objects.items():
            obj.matrix_world = flip @ world[part.name] @ back
        bpy.context.view_layer.update()

    def photo(self, name, angles=(20, 110, 200, 290), pitch=12, size=640, zoom=1.0, focus=None, reach=None, hide=(), props=False):
        os.makedirs(shots, exist_ok=True)
        scene = bpy.context.scene
        world = scene.world or bpy.data.worlds.new('mundo')
        scene.world = world
        world.use_nodes = True
        sky = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
        sky.inputs[0].default_value = (0.36, 0.46, 0.56, 1)
        sky.inputs[1].default_value = 0.75
        made = []
        for energy, rotation in ((3.4, (52, 0, 40)), (0.8, (60, 0, 220))):
            data = bpy.data.lights.new('luz', 'SUN')
            data.energy = energy
            data.angle = 0.02
            light = bpy.data.objects.new('luz', data)
            light.rotation_euler = [math.radians(a) for a in rotation]
            scene.collection.objects.link(light)
            made.append(light)
        shown = {key for key, (obj, part) in self.objects.items() if part.name not in hide and (part.prop if props else not part.prop)}
        meshes = [obj for key, (obj, part) in self.objects.items() if key in shown]
        for key, (obj, part) in self.objects.items(): obj.hide_render = key not in shown
        corners = [o.matrix_world @ Vector(c) for o in meshes for c in o.bound_box]
        low = Vector(min(c[i] for c in corners) for i in range(3))
        high = Vector(max(c[i] for c in corners) for i in range(3))
        center = (low + high) / 2 if focus is None else Vector((-focus[0], -focus[2], focus[1]))
        span = (high - low).length / 2 * 1.02 / zoom if reach is None else reach
        man = bpy.data.meshes.new('gente')
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1.0)
        for v in bm.verts: v.co = Vector((v.co.x * 0.6, v.co.y * 0.4, (v.co.z + 0.5) * 1.8))
        bm.to_mesh(man)
        bm.free()
        man.materials.append(swatch('ClothRed'))
        person = bpy.data.objects.new('gente', man)
        person.location = (low.x - 1.2, low.y - 0.6, 0)
        scene.collection.objects.link(person)
        made.append(person)
        ground = bpy.data.meshes.new('chao')
        ground.from_pydata([(-90, -90, 0), (90, -90, 0), (90, 90, 0), (-90, 90, 0)], [], [(0, 1, 2, 3)])
        ground.materials.append(swatch('SnowShadow' if self.name in ('yeti_tita', 'lobo_alfa', 'golem_gelo') else 'DesertSand' if self.name in ('escorpiao_imperador', 'verme_areia', 'mecha_bandido', 'farao_lich') else 'GrassMid'))
        floor = bpy.data.objects.new('chao', ground)
        scene.collection.objects.link(floor)
        floor.hide_render = pitch < 0
        made.append(floor)
        data = bpy.data.cameras.new('camera')
        data.type = 'ORTHO'
        data.ortho_scale = span * 2
        camera = bpy.data.objects.new('camera', data)
        scene.collection.objects.link(camera)
        made.append(camera)
        scene.camera = camera
        scene.render.resolution_x = scene.render.resolution_y = size
        scene.view_settings.view_transform = 'Standard'
        files = []
        for i, angle in enumerate(angles):
            a, lift = math.radians(angle - 90), math.radians(pitch)
            direction = Vector((math.cos(a) * math.cos(lift), math.sin(a) * math.cos(lift), math.sin(lift)))
            camera.location = center + direction * (span * 4 + 1)
            camera.rotation_euler = (-direction).to_track_quat('-Z', 'Y').to_euler()
            data.clip_end = span * 12 + 200
            path = os.path.join(shots, '%s_%s_%d.png' % (self.name, name, i))
            scene.render.filepath = path
            bpy.ops.render.render(write_still=True)
            files.append(path)
        for item in made: bpy.data.objects.remove(item, do_unlink=True)
        return files


def banner(boss, name, parent, grid, cuts, colors, thick, outward, matrix=None):
    made = []
    for i, (first, last) in enumerate(zip(cuts, cuts[1:])):
        piece = [[(matrix @ vec(p)) if matrix else vec(p) for p in line[first:last + 1]] for line in grid]
        middle = sum((line[0] for line in piece), Vector()) / len(piece)
        part = boss.part('%s%d' % (name, i), parent if i == 0 else '%s%d' % (name, i - 1), middle)
        cloth(part, piece, colors, thick, 35, outward)
        made.append(part)
    return made


def argument(default=''):
    return sys.argv[sys.argv.index('--') + 1] if '--' in sys.argv and len(sys.argv) > sys.argv.index('--') + 1 else default


def noise3(p, scale=1.0, seed=0.0):
    x, y, z = p[..., 0] * scale + seed, p[..., 1] * scale + seed * 1.7, p[..., 2] * scale + seed * 0.6
    return (np.sin(x * 1.7 + np.sin(y * 1.3)) + np.sin(y * 1.9 + np.sin(z * 1.1)) + np.sin(z * 1.6 + np.sin(x * 1.5))) / 3.0


tone = {'furShade': 'BossReserved00', 'furDeep': 'BossReserved01', 'gooDeep': 'BossReserved02', 'gooShine': 'BossReserved03', 'crabDeep': 'BossReserved04', 'ghostDeep': 'BossReserved05', 'royalDeep': 'BossReserved06', 'iceDeep': 'BossReserved07'}


def skull(jaw=True, color='Bone', dark='EyeBlack'):
    geo = Geo()
    s = Sdf(0.075)
    s.ball((0, 0.58, -0.08), (0.5, 0.5, 0.56))
    s.ball((0, 0.24, 0.3), (0.34, 0.3, 0.28), k=0.12)
    s.ball((0.3, 0.32, 0.22), 0.17, k=0.1, sym=True)
    s.ball((0.2, 0.44, 0.5), (0.15, 0.15, 0.2), op='-', k=0.05, sym=True)
    s.ball((0, 0.24, 0.6), (0.07, 0.11, 0.14), op='-', k=0.03)
    geo.sculpt(s, 300, color, [(lambda p: np.minimum(np.sqrt(((np.abs(p[:, 0]) - 0.2) / 0.155) ** 2 + ((p[:, 1] - 0.44) / 0.15) ** 2) - 1, 5) + np.where(p[:, 2] < 0.2, 9, 0), dark)], 50, True)
    for i in range(6): geo.box((-0.2 + i * 0.08, 0.0, 0.46 - abs(i - 2.5) * 0.02), (0.065, 0.12, 0.06), 'CharTeeth', bevel=0)
    if jaw:
        geo.tube([(-0.32, 0.12, 0.08), (-0.26, -0.12, 0.32), (0, -0.16, 0.48), (0.26, -0.12, 0.32), (0.32, 0.12, 0.08)], [0.07, 0.09, 0.1, 0.09, 0.07], color, 5, 0, 30)
        for i in range(5): geo.box((-0.16 + i * 0.08, -0.06, 0.45 - abs(i - 2) * 0.03), (0.06, 0.1, 0.05), 'CharTeeth', bevel=0)
    return geo


def bone(length=1.0, r=0.09, color='Bone'):
    geo = Geo()
    geo.tube([(0, 0, 0), (0, length * 0.15, 0), (0, length * 0.85, 0), (0, length, 0)], [r * 1.3, r, r, r * 1.3], color, 6)
    for y in (0, length):
        for side in (-1, 1): geo.ball((side * r, y, 0), r * 1.25, color, detail=1)
    return geo


def rows(target, a, b, radii, count, around, length, width, colors, seed=1, flare=0.28, lean=0.3, keep=None, ellipse=(1.0, 1.0), drop=None, bend=0.12, first=0.0):
    a, b = vec(a), vec(b)
    axis = (b - a).normalized()
    side = axis.cross(Vector((0, 0, 1)))
    if side.length < 0.1: side = axis.cross(Vector((1, 0, 0)))
    side.normalize()
    front = axis.cross(side).normalized()
    rng = random.Random(seed)
    for i in range(count):
        t = first + (1 - first) * i / max(1, count - 1)
        middle = a.lerp(b, t)
        r = spread(radii, t)
        total = around if isinstance(around, int) else around[i]
        for k in range(total):
            angle = (k + 0.5 * (i % 2) + rng.uniform(-0.12, 0.12)) * 2 * math.pi / total
            out = (side * math.cos(angle) * ellipse[0] + front * math.sin(angle) * ellipse[1])
            p = middle + out * r
            out.normalize()
            if keep and not keep(p, out): continue
            way = (drop or axis)
            d = (way + out * (flare + lean * 0.3)).normalized()
            size = rng.uniform(0.88, 1.14)
            pick = colors(t, p) if callable(colors) else colors
            main, tip = pick if isinstance(pick, tuple) else (pick, None)
            target.tuft(p - out * spread(width, t) * 0.12, d, out, spread(length, t) * size, spread(width, t) * size, main, tip, bend, 0.32, 28)


def cloth(target, grid, colors, thick=0.08, crease=40, outward=None, inner=None):
    count, columns = len(grid), len(grid[0])
    points = [vec(p) for line in grid for p in line]
    faces, paint = [], []
    for r in range(count - 1):
        for c in range(columns - 1):
            faces.append([r * columns + c, r * columns + c + 1, (r + 1) * columns + c + 1, (r + 1) * columns + c])
            paint.append(colors(r / (count - 1), c / (columns - 1), r, c) if callable(colors) else colors)
    normals = [Vector() for _ in points]
    for f in faces:
        n = (points[f[1]] - points[f[0]]).cross(points[f[3]] - points[f[0]]) + (points[f[3]] - points[f[2]]).cross(points[f[1]] - points[f[2]])
        for i in f: normals[i] += n
    middle = sum(points, Vector()) / len(points)
    total = sum(n.normalized().dot((p - middle) if outward is None else outward(p)) for n, p in zip(normals, points) if n.length > 0)
    if total < 0:
        faces = [f[::-1] for f in faces]
        normals = [-n for n in normals]
    normals = [n.normalized() if n.length > 1e-9 else Vector((0, 1, 0)) for n in normals]
    size = len(points)
    under = [p - n * thick for p, n in zip(points, normals)]
    shell = faces + [[i + size for i in f[::-1]] for f in faces]
    shades = paint + [inner or color for color in paint]
    edge = [r * columns for r in range(count)] + [(count - 1) * columns + c for c in range(1, columns)] + [r * columns + columns - 1 for r in range(count - 2, -1, -1)] + [c for c in range(columns - 2, 0, -1)]
    for a, b in zip(edge, edge[1:] + edge[:1]):
        quad = [a, b, b + size, a + size]
        out = (points[a] + points[b]) / 2 - middle
        n = (points[b] - points[a]).cross(under[b] - points[a])
        shell.append(quad if n.dot(out) > 0 else quad[::-1])
        near = next((k for k, f in enumerate(faces) if a in f and b in f), 0)
        shades.append(paint[near])
    return target.mesh(points + under, shell, shades, crease)
