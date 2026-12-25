import math, os
import bpy, bmesh
from mathutils import Matrix, Vector, noise as noises
from ilhado_blender import swatch, root
from DECOR_kit import Shape, curve
import MASCARA_manequim as M

tau = math.tau
crown = 1.851


def clamp(v, a=0.0, b=1.0): return max(a, min(b, v))
def mix(a, b, t): return a + (b - a) * t


def ease(a, b, v):
    t = clamp((v - a) / (b - a))
    return t * t * (3 - 2 * t)


def spin(axis, degrees): return Matrix.Rotation(math.radians(degrees), 4, axis)
def move(x, y, z): return Matrix.Translation((x, y, z))
def power(v, n): return math.copysign(abs(v) ** (2.0 / n), v)


def around(theta, front, temple, side, back):
    a = abs((math.degrees(theta) + 180) % 360 - 180)
    if a < 34: return mix(front, temple, ease(0, 34, a))
    if a < 88: return mix(temple, side, ease(34, 88, a))
    return mix(side, back, ease(88, 180, a))


def hatline(theta, drop=0.0): return around(theta, 1.716, 1.7, 1.668, 1.632) - drop


def wall(theta, z):
    p = M.surface(theta, min(z, crown))
    return Vector((p[0], -p[2], p[1]))


profiles = {}


def dome(theta, s, low):
    key = (round(theta, 4), round(low, 4))
    if key not in profiles:
        line = [wall(theta, crown - (crown - low) * (k / 48) ** 2) for k in range(49)]
        line[0] = Vector((0, 0.01, crown))
        size = [0.0]
        for a, b in zip(line, line[1:]): size.append(size[-1] + (b - a).length)
        profiles[key] = (line, size)
    line, size = profiles[key]
    goal = clamp(s) * size[-1]
    for k in range(48):
        if size[k + 1] >= goal:
            return line[k].lerp(line[k + 1], (goal - size[k]) / max(1e-9, size[k + 1] - size[k]))
    return line[-1]


def dome_normal(theta, s, line):
    low = line(theta) if callable(line) else line
    if s < 0.03: return Vector((0, 0, 1))
    e = 0.02
    along = dome(theta, min(1, s + e), low) - dome(theta, s - e, low)
    side = dome(theta + 0.03, s, low) - dome(theta - 0.03, s, low)
    n = side.cross(along).normalized()
    out = dome(theta, s, low) - Vector((0, 0.01, 1.6))
    return -n if n.dot(out) < 0 else n


def over(theta, s, lift, line=hatline):
    low = line(theta) if callable(line) else line
    return dome(theta, s, low) + dome_normal(theta, s, line) * lift


def skin(theta, z, lift=0.0):
    p = M.over(theta, z, lift)
    return Vector((p[0], -p[2], p[1]))


def frame(place, out, up=(0, 0, 1)):
    z = Vector(out).normalized()
    x = Vector(up).cross(z)
    x = Vector((1, 0, 0)) if x.length < 1e-4 else x.normalized()
    y = z.cross(x)
    turn = Matrix((x, y, z)).transposed().to_4x4()
    return Matrix.Translation(place) @ turn


def hoop(rings, u, v, wave=None):
    last = len(rings) - 1
    f = clamp(v) * last
    k = min(last - 1, int(f))
    t = f - k
    pick = lambda i: rings[max(0, min(last, i))]

    def flow(get):
        a, b, c, d = (get(pick(k + n)) for n in (-1, 0, 1, 2))
        return 0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)

    center, normal = flow(lambda r: Vector(r[0])), flow(lambda r: Vector(r[1]).normalized()).normalized()
    radius = max(0, flow(lambda r: r[2]))
    y = (Vector((0, 1, 0)) - normal * normal.y).normalized()
    x = y.cross(normal)
    a = u * tau
    p = center + (x * math.sin(a) - y * math.cos(a)) * radius
    return wave(p, a, v) if wave else p


class Peca(Shape):
    def __init__(self):
        super().__init__()
        self.soft = self.bm.edges.layers.int.new('liso')

    def melt(self, before, limit=80):
        self.bm.faces.ensure_lookup_table()
        for face in self.bm.faces[before:]: face.normal_update()
        for edge in {e for face in self.bm.faces[before:] for e in face.edges}:
            if len(edge.link_faces) == 2 and edge.calc_face_angle(0) < math.radians(limit): edge[self.soft] = 1

    def grid(self, point, across, down, color, wrap=True, flip=False, place=None, start=False, end=False):
        piece = bmesh.new()
        columns = across if wrap else across + 1
        rows = []
        for j in range(down + 1):
            row = [Vector(point(i / across, j / down)) for i in range(columns)]
            if max((p - row[0]).length for p in row) < 1e-5: rows.append([piece.verts.new(row[0])] * columns)
            else: rows.append([piece.verts.new(p) for p in row])
        pick = color if callable(color) else (lambda u, v: color)
        for j in range(down):
            for i in range(across):
                k = (i + 1) % columns if wrap else i + 1
                ring = [rows[j][i], rows[j][k], rows[j + 1][k], rows[j + 1][i]]
                if flip: ring.reverse()
                ring = [v for n, v in enumerate(ring) if v is not ring[n - 1]]
                if len(ring) < 3: continue
                try: face = piece.faces.new(ring)
                except ValueError: continue
                face.material_index = self.slot(pick((i + 0.5) / across, (j + 0.5) / down))
        for closed, row, v in ((start, rows[0], 0.0), (end, rows[-1], 1.0)):
            if closed and len(set(row)) > 2: piece.faces.new(row if (v == 0.0) == flip else row[::-1]).material_index = self.slot(pick(0.0, v))
        self.take(piece, place or Matrix.Identity(4))

    def solid(self, point, across, down, color, wrap=True, place=None, start=False, end=False):
        before = len(self.bm.faces)
        self.grid(point, across, down, color, wrap, False, place, start, end)
        self.bm.faces.ensure_lookup_table()
        made = self.bm.faces[before:]
        bmesh.ops.recalc_face_normals(self.bm, faces=made)

    def ball(self, center, size, color, across=12, down=8, turn=None, square=2.0, cut=(0.0, 1.0), bend=None):
        size = (size, size, size) if isinstance(size, (int, float)) else size

        def point(u, v):
            a, b = u * tau, math.pi * mix(cut[0], cut[1], v)
            p = Vector((power(math.sin(b), square) * power(math.cos(a), square) * size[0], power(math.sin(b), square) * power(math.sin(a), square) * size[1], power(math.cos(b), square) * size[2]))
            return bend(p) if bend else p

        before = len(self.bm.faces)
        self.solid(point, across, down, color, True, Matrix.Translation(center) @ (turn.to_4x4() if turn else Matrix.Identity(4)), cut[0] > 0, cut[1] < 1)
        self.melt(before)

    def loft(self, rings, sides, color, place=None, start=True, end=True, phase=0.0):
        last = len(rings) - 1

        def point(u, v):
            center, wide, deep, square = rings[round(v * last)][:4]
            a = (u + phase / sides) * tau
            return Vector(center) + Vector((power(math.sin(a), square) * wide, -power(math.cos(a), square) * deep, 0))

        pick = color if callable(color) else (lambda u, v: rings[min(last, int(v * last) + 1)][4] if len(rings[0]) > 4 else color)
        self.solid(point, sides, last, pick, True, place, start, end)

    def sweep(self, points, radii, sides, color, up=(0, 0, 1), flat=1.0, tip=True, square=2.0, twist=0.0, place=None):
        points = [Vector(p) for p in points]
        last = len(points) - 1
        radii = radii if isinstance(radii, (list, tuple)) else [radii] * (last + 1)
        frames, normal = [], None
        for i, p in enumerate(points):
            along = (points[min(last, i + 1)] - points[max(0, i - 1)]).normalized()
            if normal is None: normal = Vector(up)
            normal = normal - along * normal.dot(along)
            normal = along.orthogonal().normalized() if normal.length < 1e-4 else normal.normalized()
            frames.append((p, normal.copy(), along.cross(normal)))

        def point(u, v):
            i = round(v * last)
            p, n, s = frames[i]
            a = u * tau + twist * v
            return p + (n * power(math.cos(a), square) * flat + s * power(math.sin(a), square)) * radii[i]

        before = len(self.bm.faces)
        self.solid(point, sides, last, color, True, place, True, True)
        self.melt(before)

    def tuft(self, base, tip, wide, color, bend=(0, 0, 0), flat=0.45, sides=5, steps=4, up=(0, 0, 1), belly=0.3, root_size=0.6):
        a, b, c = Vector(base), Vector(tip), Vector(bend)
        points = [a.lerp(b, k / steps) + c * math.sin(math.pi * k / steps) for k in range(steps + 1)]
        radii = [wide * (mix(root_size, 1, ease(0, belly, k / steps)) if k / steps < belly else max(0.03, (1 - (k / steps - belly) / (1 - belly)) ** 0.8)) for k in range(steps + 1)]
        self.sweep(points, radii, sides, color, up, flat)

    def shell(self, line, lift, color, columns=40, rows=12, rim=None, inner=-0.004, wrap=True, start=0.0):
        low = line if callable(line) else (lambda theta: line)
        height = lift if callable(lift) else (lambda theta, s: lift)

        def point(u, v): return over(u * tau, mix(start, 1, v), height(u * tau, mix(start, 1, v)), low)

        self.grid(point, columns, rows, color, True, False)
        self.bm.faces.ensure_lookup_table()
        made = self.bm.faces[-1]
        out = made.calc_center_median() - Vector((0, 0.01, 1.6))
        made.normal_update()
        if made.normal.dot(out) < 0:
            for face in self.bm.faces[-columns * rows:]: face.normal_flip()
        if rim is None: return

        def edge(u, v): return over(u * tau, 1.0, mix(height(u * tau, 1.0), inner, v), low)

        before = len(self.bm.faces)
        self.grid(edge, columns, 1, rim, True, False)
        self.bm.faces.ensure_lookup_table()
        test = self.bm.faces[before]
        test.normal_update()
        if test.normal.z > 0:
            for face in self.bm.faces[before:]: face.normal_flip()

    def organic(self, parts, faces, color, voxel=0.011, relax=6, place=None):
        scratch = Peca()
        for part in parts: part(scratch)
        mesh = bpy.data.meshes.new('molde')
        scratch.bm.to_mesh(mesh)
        scratch.bm.free()
        obj = bpy.data.objects.new('molde', mesh)
        bpy.context.scene.collection.objects.link(obj)
        remesh = obj.modifiers.new('voxel', 'REMESH')
        remesh.mode = 'VOXEL'
        remesh.voxel_size = voxel
        smooth = obj.modifiers.new('liso', 'SMOOTH')
        smooth.factor, smooth.iterations = 0.5, relax
        shrink = obj.modifiers.new('leve', 'DECIMATE')
        bpy.context.view_layer.update()
        graph = bpy.context.evaluated_depsgraph_get()
        shrink.ratio = 1.0
        graph.update()
        total = len(obj.evaluated_get(graph).to_mesh().loop_triangles) or len(obj.evaluated_get(graph).data.polygons) * 2
        shrink.ratio = clamp(faces / max(1, total), 0.002, 1)
        shrink.use_symmetry = False
        graph.update()
        ready = bpy.data.meshes.new_from_object(obj.evaluated_get(graph))
        piece = bmesh.new()
        piece.from_mesh(ready)
        pick = color if callable(color) else (lambda p, n: color)
        piece.normal_update()
        for face in piece.faces: face.material_index = self.slot(pick(face.calc_center_median(), face.normal))
        bpy.data.objects.remove(obj, do_unlink=True)
        self.take(piece, place or Matrix.Identity(4))

    def hoops(self, rings, sides, color, start=False, end=False, wave=None, place=None):
        last = len(rings) - 1

        def point(u, v): return hoop(rings, u, v, wave)

        self.solid(point, sides, last, color, True, place, start, end)

    def stitches(self, points, size, color, gap=0.45, lift=None):
        for i in range(len(points) - 1):
            a, b = Vector(points[i]), Vector(points[i + 1])
            middle, half = (a + b) / 2, (b - a) * (1 - gap) / 2
            self.beam(middle - half, middle + half, size, size * 0.8, color, 0)

    def dot(self, place, out, size, color, tall=0.4, sides=9, down=3, up=(0, 0, 1)):
        size = (size, size) if isinstance(size, (int, float)) else size
        turn = frame(place, out, up)
        self.ball((0, 0, 0), (size[0], size[1], min(size) * tall), color, sides, down, None, 2.0, (0, 0.6), lambda p: turn @ p)

    def finish(self, name, sharp=40):
        for material in self.colors: swatch(material).use_backface_culling = True
        bmesh.ops.remove_doubles(self.bm, verts=list(self.bm.verts), dist=0.00002)
        obj = self.done(name, sharp)
        soft = obj.data.attributes.get('liso')
        for edge, value in zip(obj.data.edges, [item.value for item in soft.data]):
            if value: edge.use_edge_sharp = False
        obj.data.attributes.remove(obj.data.attributes['liso'])
        return obj


def triangles(obj): return sum(len(p.vertices) - 2 for p in obj.data.polygons)
