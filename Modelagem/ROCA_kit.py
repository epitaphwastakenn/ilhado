import bmesh, bpy, math, random
from mathutils import Matrix, Vector
from ilhado_blender import *

tau = math.pi * 2


def turn(x=0, y=0, z=0):
    return Matrix.Rotation(math.radians(z), 4, 'Z') @ Matrix.Rotation(math.radians(y), 4, 'Y') @ Matrix.Rotation(math.radians(x), 4, 'X')


def at(x=0, y=0, z=0, rx=0, ry=0, rz=0, s=1.0):
    size = Matrix.Scale(s, 4) if not isinstance(s, tuple) else Matrix.Diagonal((*s, 1))
    return Matrix.Translation((x, y, z)) @ turn(rx, ry, rz) @ size


class Massa:
    def __init__(self):
        self.points, self.faces, self.colors = [], [], []
        self.stack = [Matrix.Identity(4)]

    def em(self, matrix):
        self.stack.append(self.stack[-1] @ matrix)
        return self

    def __enter__(self): return self

    def __exit__(self, *_): self.stack.pop()

    def add(self, points, faces, colors):
        base, m = len(self.points), self.stack[-1]
        self.points += [m @ Vector(p) for p in points]
        self.faces += [tuple(base + i for i in f) for f in faces]
        self.colors += [colors] * len(faces) if isinstance(colors, str) else list(colors)

    def lathe(self, profile, sides, color, shape=None):
        points, faces, colors, rows = [], [], [], []
        paint = color if callable(color) else (lambda i, j: color)
        for i, (radius, height) in enumerate(profile):
            if radius < 1e-5:
                p = Vector((0, 0, height))
                rows.append([len(points)])
                points.append(shape(p, 0, i / (len(profile) - 1)) if shape else p)
                continue
            rows.append(list(range(len(points), len(points) + sides)))
            for j in range(sides):
                spin = tau * j / sides
                p = Vector((math.cos(spin) * radius, math.sin(spin) * radius, height))
                points.append(shape(p, spin, i / (len(profile) - 1)) if shape else p)
        for i in range(len(rows) - 1):
            a, b = rows[i], rows[i + 1]
            for j in range(sides):
                k = (j + 1) % sides
                if len(a) == 1 and len(b) == 1: continue
                f = (a[0], b[k], b[j]) if len(a) == 1 else (a[j], a[k], b[0]) if len(b) == 1 else (a[j], a[k], b[k], b[j])
                faces.append(f)
                colors.append(paint(i, j))
        if len(rows[0]) > 1:
            faces.append(tuple(reversed(rows[0])))
            colors.append(paint(0, 0))
        if len(rows[-1]) > 1:
            faces.append(tuple(rows[-1]))
            colors.append(paint(len(rows) - 2, 0))
        self.add(points, faces, colors)

    def ball(self, place, radii, color, sides=8, rings=5, shape=None):
        radii = radii if isinstance(radii, tuple) else (radii,) * 3
        profile = [(math.sin(math.pi * i / rings), -math.cos(math.pi * i / rings)) for i in range(rings + 1)]
        profile[0], profile[-1] = (0, -1), (0, 1)
        with self.em(Matrix.Translation(place) @ Matrix.Diagonal((*radii, 1))): self.lathe(profile, sides, color, shape)

    def tube(self, path, radii, sides, color, cap=True):
        path = [Vector(p) for p in path]
        radii = radii if isinstance(radii, (list, tuple)) else [radii] * len(path)
        paint = color if callable(color) else (lambda i, j: color)
        points, faces, colors, side = [], [], [], None
        for i, p in enumerate(path):
            along = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
            if side is None: side = along.cross(Vector((0, 0, 1)) if abs(along.z) < 0.9 else Vector((1, 0, 0)))
            side = (side - along * side.dot(along)).normalized()
            up = side.cross(along)
            for j in range(sides): points.append(p + (side * math.cos(tau * j / sides) + up * math.sin(tau * j / sides)) * radii[i])
        for i in range(len(path) - 1):
            for j in range(sides):
                a, b = i * sides + j, i * sides + (j + 1) % sides
                faces.append((a, b, b + sides, a + sides))
                colors.append(paint(i, j))
        faces += [tuple(reversed(range(sides))), tuple(range((len(path) - 1) * sides, len(path) * sides))]
        colors += [paint(0, 0), paint(len(path) - 2, 0)]
        self.add(points, faces, colors)

    def leaf(self, place, spin, pitch, length, width, color, back=None, bend=0.5, steps=2, fold=0.25, thick=None, widest=0.45):
        thick = thick or max(0.004, width * 0.05)
        back = back or color
        points = [Vector((0, 0, 0))]
        faces, colors = [], []
        lift, along, high, last = math.radians(pitch), 0.0, 0.0, None
        rows = []
        for i in range(1, steps + 1):
            u = i / (steps + 1)
            tilt = lift - bend * u * 1.6
            along += math.cos(tilt) * length / (steps + 1)
            high += math.sin(tilt) * length / (steps + 1)
            half = width * 0.5 * (math.sin(math.pi * min(1.0, 0.5 * u / widest if u < widest else 0.5 + 0.5 * (u - widest) / (1 - widest))) * 0.9 + 0.1)
            up = Vector((0, -math.sin(tilt), math.cos(tilt)))
            c = Vector((0, along, high))
            n = len(points)
            points += [c + Vector((-half, 0, 0)) + up * half * fold, c + up * thick * 0.5, c + Vector((half, 0, 0)) + up * half * fold, c - up * thick * 0.5]
            rows.append((n, n + 1, n + 2, n + 3))
        tilt = lift - bend * 1.6
        tip = len(points)
        points.append(Vector((0, along + math.cos(tilt) * length / (steps + 1), high + math.sin(tilt) * length / (steps + 1))))
        a = rows[0]
        faces += [(0, a[1], a[0]), (0, a[2], a[1]), (0, a[0], a[3]), (0, a[3], a[2])]
        colors += [color, color, back, back]
        for a, b in zip(rows, rows[1:]):
            faces += [(a[0], a[1], b[1], b[0]), (a[1], a[2], b[2], b[1]), (a[3], a[0], b[0], b[3]), (a[2], a[3], b[3], b[2])]
            colors += [color, color, back, back]
        b = rows[-1]
        faces += [(b[0], b[1], tip), (b[1], b[2], tip), (b[3], b[0], tip), (b[2], b[3], tip)]
        colors += [color, color, back, back]
        with self.em(Matrix.Translation(place) @ turn(0, 0, spin)): self.add(points, faces, colors)

    def box(self, center, size, color, twist=0):
        x, y, z = (s / 2 for s in size)
        points = [(-x, -y, -z), (x, -y, -z), (x, y, -z), (-x, y, -z), (-x, -y, z), (x, -y, z), (x, y, z), (-x, y, z)]
        faces = [(3, 2, 1, 0), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
        with self.em(at(*center, rz=twist)): self.add(points, faces, color)

    def rosette(self, place, count, length, width, pitch, colors, back=None, bend=0.5, steps=2, spin=0.0, rnd=None, **more):
        for i in range(count):
            j = (rnd.random() - 0.5) if rnd else 0
            self.leaf(place, spin + 360 * i / count + j * 24, pitch + j * 12, length * (1 + j * 0.25), width, colors[i % len(colors)], back, bend, steps, **more)

    def obj(self, name, angle=48, bevel=0):
        mesh = bpy.data.meshes.new(name)
        mesh.from_pydata([tuple(p) for p in self.points], [], self.faces)
        names = sorted(set(self.colors))
        for color in names: mesh.materials.append(swatch(color))
        for polygon, color in zip(mesh.polygons, self.colors): polygon.material_index = names.index(color)
        work = bmesh.new()
        work.from_mesh(mesh)
        bmesh.ops.recalc_face_normals(work, faces=work.faces)
        if bevel: bmesh.ops.bevel(work, geom=[e for e in work.edges if len(e.link_faces) == 2 and e.calc_face_angle() > 0.6], offset=bevel, segments=1, profile=0.7, affect='EDGES', clamp_overlap=True)
        work.to_mesh(mesh)
        work.free()
        for polygon in mesh.polygons: polygon.use_smooth = angle > 0
        if angle: mesh.set_sharp_from_angle(angle=math.radians(angle))
        obj = bpy.data.objects.new(name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        return obj

    @property
    def size(self): return sum(len(f) - 2 for f in self.faces)


def stem(m, top, color='LeafMid', r=0.008, sides=4):
    m.tube([(0, 0, 0), top], [r, r * 0.7], sides, color)


def carrot(m, length, r, fine=1):
    n = 6 + 3 * fine
    m.lathe([(0, -length), (r * 0.3, -length * 0.86), (r * 0.72, -length * 0.5), (r, -length * 0.1), (r * 0.8, 0), (0, 0.004)], n, 'ClothOrange')


def potato(m, r, fine=1, seed=0):
    bump = lambda p, s, u: p * (1 + 0.1 * math.sin(s * 2 + seed) + 0.06 * math.cos(s * 3 + u * 7 + seed))
    m.ball((0, 0, 0), (r * 1.35, r, r * 0.85), lambda i, j: 'PlasterOchre' if (i * 5 + j * 3 + seed) % 7 else 'Rope', 6 + 3 * fine, 4 + 2 * fine, bump)


def tomato(m, r, fine=1):
    lobes = lambda p, s, u: Vector((p.x * (1 + 0.05 * math.cos(s * 5)), p.y * (1 + 0.05 * math.cos(s * 5)), p.z))
    m.ball((0, 0, 0), (r, r, r * 0.84), 'Red', 6 + 4 * fine, 4 + 2 * fine, lobes if fine else None)
    for i in range(3 + 2 * fine): m.leaf((0, 0, r * 0.86), i * 360 / (3 + 2 * fine), 14, r * 0.95, r * 0.4, 'LeafMid', 'LeafDark', 0.45, 1)
    if fine: m.tube([(0, 0, r * 0.75), (0.1 * r, 0, r * 1.12)], r * 0.09, 4, 'LeafDark')


def cob(m, length, r, fine=1):
    n = 7 + 4 * fine
    m.lathe([(r * 0.55, 0), (r * 0.95, length * 0.16), (r, length * 0.45), (r * 0.78, length * 0.8), (0, length)], n, lambda i, j: 'ClothYellow' if (i + j) % 3 else 'Gold')
    for i in range(3): m.leaf((0, 0, -length * 0.05), i * 120 + 40, 78, length * 0.9, r * 2.0, 'CropGreen', 'BirchLeaf', -0.15 if fine else 0.1, 2, 0.5)


def pumpkin(m, r, fine=1):
    ribs = 8 if fine else 6
    n = ribs * 2
    shape = lambda p, s, u: Vector((p.x * (1 - 0.13 * (0.5 - 0.5 * math.cos(s * ribs))), p.y * (1 - 0.13 * (0.5 - 0.5 * math.cos(s * ribs))), p.z * (1 - 0.12 * max(0, 1 - math.hypot(p.x, p.y) / 0.6))))
    m.ball((0, 0, r * 0.72), (r, r, r * 0.74), lambda i, j: 'ClothOrange' if (j + 1) % 4 < 2 else 'JumpOrange', n, 6 if fine else 5, shape)
    m.tube([(0, 0, r * 1.25), (r * 0.05, 0, r * 1.52), (r * 0.2, 0, r * 1.7)], [r * 0.16, r * 0.1, r * 0.12], 5, 'KelpLight')


def onion(m, r, fine=1):
    m.lathe([(0, -r * 0.9), (r * 0.5, -r * 0.78), (r, -r * 0.1), (r * 0.82, r * 0.5), (r * 0.25, r * 1.0), (r * 0.12, r * 1.5), (0, r * 1.6)], 6 + 4 * fine, lambda i, j: 'ClothBrown' if i < 1 else 'PlasterOchre' if j % 3 else 'PlasterPeach')


def strawberry(m, r, fine=1):
    m.lathe([(0, -r * 1.5), (r * 0.5, -r * 1.05), (r * 0.95, -r * 0.2), (r * 0.8, r * 0.35), (0, r * 0.5)], 5 + 4 * fine, 'Red')
    if fine:
        for k in range(12):
            a, z = k * 2.4, -r * (0.95 - k * 0.095)
            w = r * (0.55 + 0.4 * min(1, (z + r * 1.05) / (r * 0.85)))
            m.ball((math.cos(a) * w, math.sin(a) * w, z), r * 0.075, 'BlossomYellow', 4, 2)
    for i in range(3 + 2 * fine): m.leaf((0, 0, r * 0.5), i * 360 / (3 + 2 * fine), 16, r * 1.15, r * 0.6, 'LeafMid', 'LeafLight', 0.5, 1)


def pepper(m, length, fine=1):
    r = length * 0.16
    path = [(0, 0, 0), (0, 0, -length * 0.35), (length * 0.05, 0, -length * 0.7), (length * 0.2, 0, -length)]
    m.tube(path, [r, r * 0.95, r * 0.6, r * 0.1], 5 + 3 * fine, 'Red')
    m.tube([(0, 0, -0.002), (0, 0, length * 0.1), (-length * 0.06, 0, length * 0.24)], [r * 1.05, r * 0.4, r * 0.3], 5 + fine, 'LeafMid')


def sunhead(m, r, fine=1):
    n = 9 + 5 * fine
    for i in range(n): m.leaf((math.cos(tau * i / n) * r * 0.5, math.sin(tau * i / n) * r * 0.5, 0), math.degrees(tau * i / n) - 90, 14, r * 0.62, r * 0.32, 'BlossomYellow', 'Gold', 0.1, 1)
    m.lathe([(0, -r * 0.16), (r * 0.5, -r * 0.1), (r * 0.56, r * 0.04), (r * 0.4, r * 0.12), (0, r * 0.1)], 8 + 4 * fine, lambda i, j: 'LeafMid' if i == 0 else 'BarkDark' if i < 3 else 'ClothBrown')


def ear(m, length, r, grain='Hay', fine=1):
    if fine:
        for i in range(7):
            for k in range(3): m.ball((math.cos(k * tau / 3 + i) * r * 0.55, math.sin(k * tau / 3 + i) * r * 0.55, length * (0.1 + i * 0.125)), (r * 0.5, r * 0.5, length * 0.1), grain if (i + k) % 3 else 'HayDark', 4, 2)
        for k in range(4): m.tube([(0, 0, length * 0.8), (math.cos(k * 1.57) * r * 1.3, math.sin(k * 1.57) * r * 1.3, length * 1.45)], [r * 0.07, r * 0.03], 3, 'Hay')
    else: m.lathe([(0, 0), (r, length * 0.25), (r * 0.8, length * 0.7), (0, length)], 4, lambda i, j: grain if i != 1 or j % 2 else 'HayDark')


def cassava(m, length, r, fine=1):
    path = [(0, 0, 0), (length * 0.03, 0, -length * 0.25), (-length * 0.02, 0, -length * 0.6), (length * 0.05, 0, -length)]
    m.tube(path, [r * 0.55, r, r * 0.8, r * 0.12], 6 + 2 * fine, lambda i, j: 'ClothBrown' if (i + j) % 4 else 'BarkLight')


def cocoa(m, length, fine=1):
    r = length * 0.3
    ribs = lambda p, s, u: Vector((p.x * (1 + 0.09 * math.cos(s * 5)), p.y * (1 + 0.09 * math.cos(s * 5)), p.z))
    m.lathe([(0, -length), (r * 0.5, -length * 0.85), (r, -length * 0.5), (r * 0.85, -length * 0.18), (0, 0)], 10 if fine else 6, lambda i, j: 'Brick' if (j % 2 or not fine) else 'ClothOrange', ribs if fine else None)


def cherry(m, r, color='ClothRed', fine=1): m.ball((0, 0, 0), (r, r, r * 1.08), color, 5 + 3 * fine, 3 + 2 * fine)


def pineapple(m, r, fine=1):
    n = 7 + 4 * fine
    m.lathe([(r * 0.5, 0), (r * 0.95, r * 0.5), (r, r * 1.3), (r * 0.82, r * 2.1), (r * 0.35, r * 2.5), (0, r * 2.5)], n, lambda i, j: 'Gold' if (i + j) % 2 else 'PlasterOchre', (lambda p, s, u: p * (1 + 0.03 * math.cos(s * n / 2 + u * 9))) if fine else None)
    m.rosette((0, 0, r * 2.35), 5 + 2 * fine, r * 1.7, r * 0.5, 66, ['LeafMid', 'LeafDark'], None, 0.5, 1)
    m.rosette((0, 0, r * 2.4), 3 + fine, r * 2.0, r * 0.45, 82, ['LeafLight', 'LeafMid'], None, 0.2, 1, 30)


def beet(m, r, fine=1):
    m.lathe([(0, -r * 2.1), (r * 0.12, -r * 1.4), (r * 0.8, -r * 0.6), (r, 0), (r * 0.6, r * 0.6), (0, r * 0.7)], 7 + 3 * fine, 'Velvet')


def cabbagehead(m, r, light='BirchLeaf', fine=1):
    m.ball((0, 0, r * 0.74), (r * 0.72, r * 0.72, r * 0.7), lambda i, j: light if (i + j) % 3 else 'GrassLight', 7 + 3 * fine, 4 + fine)
    m.rosette((0, 0, r * 0.1), 5 + 2 * fine, r * 1.75, r * 1.25, 30, ['CropGreen', 'FernGreen'], 'BirchLeaf', -0.5, 2, 0, None, fold=0.45)


def lettucehead(m, r, fine=1):
    m.rosette((0, 0, 0), 6 + 2 * fine, r * 1.5, r * 1.1, 22, ['LeafMid', 'LeafLight'], 'BirchLeaf', -0.1, 2, 0, None, fold=0.5)
    m.rosette((0, 0, r * 0.05), 5 + 2 * fine, r * 1.15, r * 0.9, 62, ['LeafLight', 'GrassLight'], 'BirchLeaf', -0.3, 2, 25, None, fold=0.5)
    m.ball((0, 0, r * 0.5), (r * 0.45, r * 0.45, r * 0.5), 'BirchLeaf', 6, 3)


def watermelon(m, r, fine=1):
    n = 12 if fine else 8
    m.ball((0, 0, r * 0.84), (r * 1.25, r * 0.86, r * 0.86), lambda i, j: 'JungleLeafDark' if j % 2 else 'LeafMid', n, 7 if fine else 5)


def prickly(m, r, fine=1):
    m.lathe([(0, 0), (r * 0.6, r * 0.25), (r, r * 1.1), (r * 0.8, r * 1.9), (r * 0.5, r * 2.05), (0, r * 1.92)], 6 + 3 * fine, lambda i, j: 'Velvet' if i >= 3 else 'Berry' if (i + j) % 4 else 'BlossomPink')


def lume(m, g, height, r, fine=1):
    m.lathe([(r * 0.34, 0), (r * 0.24, height * 0.45), (r * 0.3, height * 0.85), (0, height * 0.88)], 5 + 2 * fine, 'FungusStem')
    g.lathe([(0, height * 0.72), (r * 0.9, height * 0.66), (r, height * 0.74), (r * 0.66, height * 0.98), (0, height * 1.08)], 7 + 3 * fine, lambda i, j: 'LumeWhite' if i == 0 else 'LumeCyan' if (i * 3 + j) % 4 else 'LumeTeal')


def crystal(m, g, length, r, fine=1):
    for i, (a, t, s) in enumerate([(0, 6, 1.0), (130, 30, 0.72), (250, 34, 0.62), (60, 48, 0.42)][:3 + fine]):
        with g.em(at(0, 0, 0, t, 0, a, s)): g.lathe([(0, 0), (r, length * 0.18), (r * 0.9, length * 0.7), (0, length)], 5, lambda k, j: 'GeodePink' if (k + j) % 3 == 0 else 'LumeViolet')


def citrus(m, r, fine=1):
    m.ball((0, 0, 0), (r, r, r * 0.95), 'ClothOrange', 7 + 3 * fine, 5 + fine)
    m.ball((0, 0, r * 0.9), (r * 0.16, r * 0.16, r * 0.1), 'LeafDark', 5, 2)


def appleball(m, r, fine=1):
    m.lathe([(0, -r * 0.8), (r * 0.55, -r * 0.9), (r, -r * 0.1), (r * 0.9, r * 0.55), (r * 0.4, r * 0.82), (0, r * 0.62)], 7 + 3 * fine, 'Red')
    m.tube([(0, 0, r * 0.6), (r * 0.12, 0, r * 1.15)], r * 0.07, 3, 'BarkDark')


def bananahand(m, length, fine=1):
    for i in range(5 if fine else 4):
        a = (i - 2) * 26 + 90
        d = Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0))
        path = [d * 0.02, d * length * 0.32 + Vector((0, 0, length * 0.08)), d * length * 0.5 + Vector((0, 0, length * 0.4)), d * length * 0.46 + Vector((0, 0, length * 0.72))]
        m.tube(path, [length * 0.05, length * 0.11, length * 0.1, length * 0.03], 5, lambda k, j: 'ClothYellow' if k else 'CropGreen')
