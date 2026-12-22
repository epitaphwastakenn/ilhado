import bmesh
from ilhado_blender import *

paint, dark, light = 'ClothRed', 'TimberRed', 'MushroomRed'
trim, black, glass = 'MetalPlateDark', 'Black', 'Glass'


def P(x, y, z):
    return Vector((-x, -z, y))


def lerp(a, b, t):
    return a + (b - a) * t


def curve(points, at):
    if at <= points[0][0]: return points[0][1]
    for (a, va), (b, vb) in zip(points, points[1:]):
        if at <= b: return lerp(va, vb, (at - a) / (b - a)) if b > a else vb
    return points[-1][1]


def mesh(name, verts, faces, colors, center=None, both=False):
    data = bpy.data.meshes.new(name)
    data.from_pydata([P(*v) for v in verts], [], faces)
    names = []
    for color in colors:
        if color not in names: names.append(color)
    for color in names: data.materials.append(swatch(color))
    for poly, color in zip(data.polygons, colors): poly.material_index = names.index(color)
    obj = bpy.data.objects.new(name, data)
    bpy.context.scene.collection.objects.link(obj)
    bm = bmesh.new()
    bm.from_mesh(data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0004)
    bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=0.0004)
    if center is None:
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    else:
        for face in bm.faces:
            middle = face.calc_center_median()
            anchor = center(middle) if callable(center) else P(*center)
            if face.normal.dot(middle - anchor) < 0: face.normal_flip()
    if both:
        extra = bmesh.ops.duplicate(bm, geom=list(bm.faces))['geom']
        bmesh.ops.reverse_faces(bm, faces=[g for g in extra if isinstance(g, bmesh.types.BMFace)])
    bm.to_mesh(data)
    bm.free()
    return obj


def sharp(obj, angle=34):
    data = obj.data
    for poly in data.polygons: poly.use_smooth = True
    data.set_sharp_from_angle(angle=math.radians(angle))
    return obj


def bevel(obj, width, segments=1, angle=30):
    m = obj.modifiers.new('chanfro', 'BEVEL')
    m.width = width
    m.segments = segments
    m.limit_method = 'ANGLE'
    m.angle_limit = math.radians(angle)
    m.harden_normals = False
    return obj


def apply(obj):
    bpy.ops.object.select_all(action='DESELECT')
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    if obj.modifiers: bpy.ops.object.convert(target='MESH')
    return bpy.context.object


def box(center, size, color, chamfer=0.02, turn=None, top=None, taper=None):
    x, y, z = (s / 2 for s in size)
    tx, tz = taper or (1, 1)
    verts = [(-x, -y, -z), (x, -y, -z), (x, -y, z), (-x, -y, z), (-x * tx, y, -z * tz), (x * tx, y, -z * tz), (x * tx, y, z * tz), (-x * tx, y, z * tz)]
    if turn: verts = [rotate(v, turn) for v in verts]
    verts = [(v[0] + center[0], v[1] + center[1], v[2] + center[2]) for v in verts]
    faces = [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    obj = mesh('caixa', verts, faces, [color, top or color, color, color, color, color])
    if chamfer > 0: bevel(obj, min(chamfer, min(size) * 0.45))
    return sharp(apply(obj), 20)


def rotate(v, turn):
    x, y, z = v
    rx, ry, rz = (math.radians(a) for a in turn)
    x, y = x * math.cos(rz) - y * math.sin(rz), x * math.sin(rz) + y * math.cos(rz)
    y, z = y * math.cos(rx) - z * math.sin(rx), y * math.sin(rx) + z * math.cos(rx)
    x, z = x * math.cos(ry) + z * math.sin(ry), -x * math.sin(ry) + z * math.cos(ry)
    return (x, y, z)


def beam(a, b, width, depth, color, chamfer=0.012, side=(1, 0, 0)):
    a, b = Vector(a), Vector(b)
    along = (b - a).normalized()
    right = Vector(side)
    right = (right - along * right.dot(along)).normalized()
    ahead = along.cross(right)
    verts = []
    for end in (a, b):
        for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1)): verts.append(tuple(end + right * (sx * width / 2) + ahead * (sz * depth / 2)))
    obj = mesh('viga', verts, [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], [color] * 6)
    if chamfer > 0: bevel(obj, chamfer)
    return sharp(apply(obj), 20)


def tube(path, radius, color, sides=8, caps=True):
    path = [Vector(p) for p in path]
    verts, faces = [], []
    up = Vector((0, 1, 0))
    for i, point in enumerate(path):
        along = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
        base = up if abs(along.dot(up)) < 0.95 else Vector((1, 0, 0))
        right = along.cross(base).normalized()
        top = right.cross(along)
        for s in range(sides):
            angle = s * math.tau / sides
            verts.append(tuple(point + right * (math.cos(angle) * radius) + top * (math.sin(angle) * radius)))
    for i in range(len(path) - 1):
        for s in range(sides): faces.append((i * sides + s, i * sides + (s + 1) % sides, (i + 1) * sides + (s + 1) % sides, (i + 1) * sides + s))
    if caps:
        faces.append(tuple(range(sides)))
        faces.append(tuple((len(path) - 1) * sides + s for s in range(sides)))
    return sharp(mesh('tubo', verts, faces, [color] * len(faces)), 40)


def lathe(center, profile, colors, sides=20, axis=(1, 0, 0), angle=30):
    axis = Vector(axis).normalized()
    base = Vector((0, 1, 0)) if abs(axis.y) < 0.9 else Vector((0, 0, 1))
    right = axis.cross(base).normalized()
    top = right.cross(axis)
    center = Vector(center)
    verts, faces, tones = [], [], []
    for radius, along in profile:
        for s in range(sides):
            a = s * math.tau / sides
            verts.append(tuple(center + axis * along + (right * math.cos(a) + top * math.sin(a)) * max(radius, 0.0)))
    for i in range(len(profile) - 1):
        for s in range(sides):
            faces.append((i * sides + s, i * sides + (s + 1) % sides, (i + 1) * sides + (s + 1) % sides, (i + 1) * sides + s))
            tones.append(colors[i] if isinstance(colors, (list, tuple)) else colors)
    return sharp(mesh('torno', verts, faces, tones), angle)


def drum(center, radius, depth, color, axis=(1, 0, 0), sides=16, chamfer=0.01, cap=None):
    profile = [(0, -depth / 2), (radius - chamfer, -depth / 2), (radius, -depth / 2 + chamfer), (radius, depth / 2 - chamfer), (radius - chamfer, depth / 2), (0, depth / 2)]
    return lathe(center, profile, [cap or color, color, color, color, cap or color], sides, axis)


def loft(sections, colors, center, closed=False, caps=(False, False), cap_color=None):
    count = len(sections[0])
    verts = [v for section in sections for v in section]
    faces, tones = [], []
    span = count if closed else count - 1
    for i in range(len(sections) - 1):
        for j in range(span):
            k = (j + 1) % count
            faces.append((i * count + j, i * count + k, (i + 1) * count + k, (i + 1) * count + j))
            tones.append(colors(i, j) if callable(colors) else colors[j] if isinstance(colors, (list, tuple)) else colors)
    for end, wanted in enumerate(caps):
        if not wanted: continue
        start = 0 if end == 0 else (len(sections) - 1) * count
        faces.append(tuple(start + j for j in range(count)))
        tones.append(cap_color or tones[0])
    return mesh('casca', verts, faces, tones, center)


def mirror(obj):
    twin = obj.copy()
    twin.data = obj.data.copy()
    bpy.context.scene.collection.objects.link(twin)
    for v in twin.data.vertices: v.co.x = -v.co.x
    twin.data.flip_normals()
    return twin


def both(objects):
    objects = list(objects) if isinstance(objects, (list, tuple)) else [objects]
    return objects + [mirror(o) for o in objects]


def pane(corners, color=glass, double=False, flip_from=(0, 1.0, 0)):
    return mesh('vidro', corners, [tuple(range(len(corners)))], [color], flip_from, double)


def plate(corners, normal, thick, color, chamfer=0.008, edge=None):
    normal = Vector(normal).normalized() * thick
    front = [tuple(Vector(c)) for c in corners]
    back = [tuple(Vector(c) - normal) for c in corners]
    n = len(corners)
    faces = [tuple(range(n)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    obj = mesh('chapa', front + back, faces, [color, edge or color] + [edge or color] * n)
    if chamfer > 0: bevel(obj, chamfer)
    return sharp(apply(obj), 20)


def ribbon(path, normals, width, lift, color, along=(0, 0, 1)):
    along = Vector(along).normalized()
    verts, faces = [], []
    for point, normal in zip(path, normals):
        base = Vector(point) + Vector(normal).normalized() * lift
        verts += [tuple(base - along * width / 2), tuple(base + along * width / 2)]
    for i in range(len(path) - 1): faces.append((2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2))
    obj = mesh('friso', verts, faces, [color] * len(faces))
    reference = P(*normals[0]) - P(0, 0, 0)
    for poly in obj.data.polygons:
        if poly.normal.dot(reference) < 0: poly.flip()
    return obj


def join(name, objects, pivot=(0, 0, 0)):
    objects = [apply(o) for o in objects if o is not None]
    bpy.ops.object.select_all(action='DESELECT')
    for o in objects: o.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    if len(objects) > 1: bpy.ops.object.join()
    obj = bpy.context.object
    obj.name = name
    bpy.context.scene.cursor.location = P(*pivot)
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    return obj


def point(name, at):
    obj = bpy.data.objects.new(name, None)
    obj.location = P(*at)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def seat(center, width, back, cloth, seam, recline=12, head=True, depth=0.5):
    x, y, z = center
    parts = [box((x, y - 0.2, z + 0.06), (width, 0.17, depth), cloth, 0.05, (-5, 0, 0))]
    parts += [box((x + s * (width / 2 - 0.05), y - 0.13, z + 0.07), (0.1, 0.13, depth - 0.04), seam, 0.035, (-5, 0, 0)) for s in (-1, 1)]
    r = math.radians(recline)
    middle = (x, y - 0.12 + math.cos(r) * back / 2, z - 0.19 - math.sin(r) * back / 2)
    parts += [box(middle, (width - 0.02, back, 0.15), cloth, 0.05, (-recline, 0, 0))]
    parts += [box((x + s * (width / 2 - 0.05), middle[1] - 0.02, middle[2] + 0.055), (0.1, back - 0.1, 0.1), seam, 0.035, (-recline, 0, 0)) for s in (-1, 1)]
    if head:
        top = (x, y - 0.12 + math.cos(r) * (back + 0.13), z - 0.17 - math.sin(r) * (back + 0.13))
        parts += [box(top, (width * 0.52, 0.18, 0.11), seam, 0.04, (-recline, 0, 0))]
        parts += [tube([(x + s * 0.06, top[1] - 0.16, top[2] - 0.0), (x + s * 0.06, top[1] - 0.02, top[2])], 0.012, 'MetalLight', 6) for s in (-1, 1)]
    return parts


def wheel(name, center, radius, width, rim, cap, side, holes=5, sides=22, rugged=False):
    x, y, z = center
    s = side
    half = width / 2
    inner = radius * 0.62
    profile = [(0, -half * 0.5), (inner, -half * 0.5), (inner, -half * 0.86), (radius * 0.86, -half), (radius * 0.97, -half * 0.8), (radius, -half * 0.55), (radius, half * 0.55), (radius * 0.97, half * 0.8), (radius * 0.86, half), (inner * 1.06, half * 0.92), (inner, half * 0.84), (inner * 0.94, half * 0.5), (inner * 0.8, half * 0.42), (inner * 0.46, half * 0.7), (inner * 0.3, half * 0.74), (inner * 0.26, half * 0.9), (0, half * 0.94)]
    tones = [trim, trim, 'Rubber', 'Rubber', 'ClothBlack', 'ClothBlack', 'ClothBlack', 'Rubber', 'Rubber', rim, rim, rim, rim, rim, cap, cap]
    parts = [lathe(center, [(r, a * s) for r, a in profile], tones, sides)]
    for i in range(holes):
        a = i * math.tau / holes + 0.3
        parts.append(drum((x + s * half * 0.6, y + math.sin(a) * inner * 0.62, z + math.cos(a) * inner * 0.62), inner * 0.15, 0.03, black, (1, 0, 0), 8, 0.004))
    for i in range(holes):
        a = i * math.tau / holes + 0.3 + math.pi / holes
        parts.append(drum((x + s * half * 0.76, y + math.sin(a) * inner * 0.34, z + math.cos(a) * inner * 0.34), inner * 0.05, 0.03, trim, (1, 0, 0), 6, 0.002))
    treads = 18 if rugged else 22
    for i in range(treads):
        a = i * math.tau / treads
        out = radius * (1.0 if rugged else 0.996)
        size = (width * (0.86 if rugged else 0.78), 0.05 if rugged else 0.012, radius * (0.16 if rugged else 0.1))
        block = box((0, 0, 0), size, 'Rubber' if rugged else 'Rubber', 0.008 if rugged else 0)
        turn = Matrix.Rotation(a, 4, 'X')
        for v in block.data.vertices:
            local = turn @ (v.co + P(0, out, 0))
            v.co = local + P(x, y, z)
        parts.append(block)
    return join(name, parts, center)


class Shell:
    def __init__(self, **values):
        self.__dict__.update(values)

    def belt(self, z): return curve(self.belts, z)
    def top(self, z): return curve(self.tops, z)
    def crown(self, z): return curve(self.crowns, z)

    def side(self, y, z):
        b, t = self.belt(z), self.top(z)
        points = [(self.floor, self.half * 0.925), (self.floor + 0.08, self.half * 0.972), (self.floor + 0.24, self.half), (min(self.floor + 0.42, b - 0.05), self.half), (b, self.half * self.shoulder), (t, self.half * self.shoulder - self.ledge)]
        return curve(points, y) * curve(self.tapers, z)

    def low(self, z):
        for c in self.axles:
            d = abs(z - c)
            if d < self.arch - 0.001: return max(self.floor, self.hub + math.sqrt(self.arch * self.arch - d * d))
        return self.floor

    def stations(self, first, last, extra=()):
        marks = {first, last} | {z for z in extra if first <= z <= last}
        for c in self.axles:
            for i in range(11): marks.add(round(c + self.arch * math.cos(math.pi * i / 10), 4))
            marks.add(round(c + self.arch + 0.002, 4))
            marks.add(round(c - self.arch - 0.002, 4))
        return sorted(z for z in marks if first <= z <= last)

    def skin(self, first, last, extra=(), colors=None):
        sections = []
        for z in self.stations(first, last, extra):
            y0 = self.low(z)
            levels = [self.floor, self.floor + 0.08, self.floor + 0.24, min(self.floor + 0.42, self.belt(z) - 0.05), self.belt(z), self.top(z)]
            sections.append([(self.side(max(y, y0), z), max(y, y0), z) for y in levels])
        return loft(sections, colors or [dark, paint, paint, paint, light], lambda m: Vector((0, m.y, 0.6)))

    def arches(self, lip=trim, out=0.024, tall=0.066, only=None):
        parts = []
        for c in only or self.axles:
            ring = [(c + self.arch * math.cos(math.pi * i / 12), self.hub + self.arch * math.sin(math.pi * i / 12)) for i in range(13)]
            ring = [(ring[0][0], self.floor + 0.02)] + ring + [(ring[-1][0], self.floor + 0.02)]
            edge = []
            for z, y in ring:
                x = self.side(max(y, self.floor), z)
                n = math.hypot(y - self.hub, z - c)
                oy, oz = ((y - self.hub) / n, (z - c) / n) if y >= self.hub else (0, math.copysign(1, z - c))
                edge.append([(x - 0.06, y, z), (x + out, y, z), (x + out, y + oy * tall * 0.7, z + oz * tall * 0.7), (x - 0.004, y + oy * tall, z + oz * tall)])
            parts.append(sharp(loft(edge, [lip] * 3, lambda m, c=c: P(0.6, 0.3, c)), 40))
            well = loft([[(self.side(max(y, self.floor), z) - 0.03, y, z), (self.well, y, z)] for z, y in ring], black, (0, 0, 0))
            for poly in well.data.polygons:
                if poly.normal.dot(P(0.7, self.hub, c) - poly.center) < 0: poly.flip()
            parts.append(well)
            parts.append(mesh('fundo', [(self.well, y, z) for z, y in ring], [tuple(range(len(ring)))], [black], (0, 0.6, c)))
        return parts

    def hood(self, first, last, extra=(), colors=None, rise=(0.8, 0.55, 0.72, 0.86)):
        zs = sorted({first, last} | {z for z in extra if first < z < last})
        a, b, c, d = rise
        sections = []
        for z in zs:
            x, t, k = self.side(self.top(z), z), self.top(z), self.crown(z)
            sections.append([(x, t, z), (x * a, lerp(t, k, b), z), (x * c, lerp(t, k, d), z), (x * 0.36, lerp(t, k, 0.97), z), (0, k, z)])
        return loft(sections, colors or [light, paint, paint, paint], lambda m: Vector((0, m.y, 0.2)))

    def cap(self, z, color=paint, crowned=True, rise=(0.8, 0.55, 0.72, 0.86), inside=(0, 0.6, 0)):
        t, k = self.top(z), self.crown(z)
        x = self.side(t, z)
        a, b, c, d = rise
        head = [(0, k, z), (x * 0.36, lerp(t, k, 0.97), z), (x * c, lerp(t, k, d), z), (x * a, lerp(t, k, b), z)] if crowned else [(0, t, z)]
        ys = [t, self.belt(z), min(self.floor + 0.42, self.belt(z) - 0.05), self.floor + 0.24, self.floor + 0.08, self.floor]
        points = head + [(self.side(y, z), y, z) for y in ys] + [(0, self.floor, z)]
        return mesh('tampa', points, [tuple(range(len(points)))], [color], inside)

    def seam(self, z, y0, y1, width=0.014, steps=8, color=black, lift=0.0025):
        ys = [lerp(y0, y1, i / steps) for i in range(steps + 1)]
        return ribbon([(self.side(y, z), y, z) for y in ys], [(1, 0.1, 0)] * len(ys), width, lift, color)

    def seam_line(self, y, z0, z1, width=0.014, lift=0.0025, color=black, steps=6):
        zs = [lerp(z0, z1, i / steps) for i in range(steps + 1)]
        return ribbon([(self.side(y, z), y, z) for z in zs], [(1, 0.05, 0)] * len(zs), width, lift, color, (0, 1, 0))


def slab_roof(front, back, width, base, height, crown=0.035, colors=None):
    def section(z, drop, narrow):
        w = width * narrow
        return [(0, base, z), (w * 0.86, base, z), (w * 0.975, base - 0.012, z), (w, base + height * 0.42 - drop * 0.5, z), (w * 0.925, base + height - drop, z), (w * 0.62, base + height + crown * 0.7 - drop, z), (0, base + height + crown - drop, z)]
    zs = [(front + 0.03, height * 0.6, 0.985), (front - 0.03, height * 0.2, 1), (front - 0.16, 0, 1), ((front + back) / 2, -0.006, 1), (back + 0.16, 0, 1), (back + 0.02, height * 0.22, 1), (back - 0.04, height * 0.62, 0.985)]
    sections = [section(z, drop, narrow) for z, drop, narrow in zs]
    pick = colors or ('ClothWhite', dark, light, paint)
    return loft(sections, lambda i, j: pick[0] if j < 2 else pick[1] if j == 2 else pick[2] if j == 3 else pick[3], lambda m: Vector((0, m.y, base + height * 0.4)), False, (True, True), pick[3])


def number_plate(y, z, s, letters=7):
    parts = [box((0, y, z), (0.42, 0.125, 0.018), 'White', 0.006)]
    parts += [box((-0.135 + i * 0.045 + (0.02 if i > 2 else 0), y - 0.008, z + s * 0.011), (0.026, 0.06, 0.004), 'ClothNavy', 0) for i in range(letters)]
    return parts + [box((0, y + 0.047, z + s * 0.011), (0.4, 0.02, 0.004), 'ClothBlue', 0)]


def steering_wheel(center, tilt, radius=0.178, rim=0.0165, spokes=(0, 180, 270), color=black):
    c = Vector(center)
    t = math.radians(tilt)
    axis = Vector((0, math.sin(t), -math.cos(t))).normalized()
    right = Vector((1, 0, 0))
    up = axis.cross(right)
    if up.y < 0: up = -up
    ring = [c + (right * math.cos(i * math.tau / 20) + up * math.sin(i * math.tau / 20)) * radius for i in range(21)]
    parts = [tube([tuple(p) for p in ring], rim, color, 7, False)]
    parts += [drum(tuple(c - axis * 0.012), 0.052, 0.036, 'MetalDark', tuple(axis), 14, 0.01), drum(tuple(c + axis * 0.012), 0.026, 0.012, 'MetalPlate', tuple(axis), 10, 0.003)]
    for a in spokes:
        d = right * math.cos(math.radians(a)) + up * math.sin(math.radians(a))
        parts.append(beam(tuple(c + d * 0.04 - axis * 0.01), tuple(c + d * (radius - 0.008)), 0.036, 0.014, 'MetalDark', 0.004, tuple(axis.cross(d))))
    return parts


def gauge(center, radius, face='ClothWhite', needle=-35, facing=(0, 0, 1)):
    x, y, z = center
    parts = [drum((x, y, z), radius, 0.008, face, facing, 14, 0.002)]
    if needle is not None: parts.append(box((x + 0.008, y + 0.008, z - 0.006), (0.006, radius * 0.88, 0.004), 'Red', 0, (0, 0, needle)))
    return parts


def lit_gauge(center, radius, needle=-35):
    x, y, z = center
    parts = [drum((x, y, z - 0.002), radius * 0.92, 0.008, 'BrassDark', (0, 0, 1), 14, 0.002)]
    if needle is not None: parts.append(box((x + 0.008, y + 0.008, z - 0.0085), (0.006, radius * 0.84, 0.003), 'Red', 0, (0, 0, needle)))
    return parts


def needle(name, center, radius):
    x, y, z = center
    parts = [box((x, y + radius * 0.32, z - 0.0085), (radius * 0.13, radius * 0.94, 0.003), 'Red', 0), drum((x, y, z - 0.0095), radius * 0.17, 0.006, black, (0, 0, 1), 10, 0.001)]
    return join(name, parts, (x, y, z))


def eye_view(path, eye, looks=((0, -4),), fov=80, size=(960, 540), hide=('Vidro',)):
    scene = bpy.context.scene
    made = []
    for energy, turn in ((3.2, (48, 0, 35)), (1.1, (65, 0, 215))):
        data = bpy.data.lights.new('luz', 'SUN')
        data.energy = energy
        light = bpy.data.objects.new('luz', data)
        light.rotation_euler = [math.radians(a) for a in turn]
        scene.collection.objects.link(light)
        made.append(light)
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    background.inputs[0].default_value = (0.42, 0.56, 0.7, 1)
    background.inputs[1].default_value = 0.9
    data = bpy.data.cameras.new('olho')
    data.sensor_fit = 'VERTICAL'
    data.angle = math.radians(fov)
    data.clip_start = 0.05
    camera = bpy.data.objects.new('olho', data)
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    hidden = [bpy.data.objects[n] for n in hide if n in bpy.data.objects]
    for o in hidden: o.hide_render = True
    for i, (yaw, pitch) in enumerate(looks):
        a, b = math.radians(yaw), math.radians(pitch)
        direction = P(math.sin(a) * math.cos(b), math.sin(b), math.cos(a) * math.cos(b))
        camera.location = P(*eye)
        camera.rotation_euler = direction.to_track_quat('-Z', 'Y').to_euler()
        scene.render.filepath = '%s_%d.png' % (os.path.splitext(path)[0], i)
        bpy.ops.render.render(write_still=True)
    for o in hidden: o.hide_render = False
    for item in made: bpy.data.objects.remove(item, do_unlink=True)


def seal(names=('Corpo', 'Interior', 'Lona', 'Chassi'), eyes=(), rays=96):
    from mathutils.bvhtree import BVHTree
    bpy.context.view_layer.update()
    solid = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o.name in names]
    verts, polys = [], []
    for o in solid:
        first = len(verts)
        verts += [o.matrix_world @ v.co for v in o.data.vertices]
        polys += [tuple(first + i for i in p.vertices) for p in o.data.polygons]
    tree = BVHTree.FromPolygons(verts, polys)
    golden = math.pi * (3 - math.sqrt(5))
    ways = []
    for i in range(rays):
        z = 1 - 2 * (i + 0.5) / rays
        r = math.sqrt(1 - z * z)
        ways.append(Vector((math.cos(golden * i) * r, math.sin(golden * i) * r, z)))
    ways = [w for w in ways if w.z > -0.35]
    looks = [P(*e) for e in eyes]

    def seen(point, normal):
        start = point + normal * 0.0015
        count = 0
        for way in ways:
            if way.dot(normal) < 0.08: continue
            if tree.ray_cast(start, way, 40.0)[0] is None: count += 1
            if count > 1: return True
        for eye in looks:
            path = eye - start
            if path.normalized().dot(normal) < 0.05: continue
            if tree.ray_cast(start, path.normalized(), path.length - 0.01)[0] is None: return True
        return False

    for o in solid:
        bm = bmesh.new()
        bm.from_mesh(o.data)
        bm.faces.ensure_lookup_table()
        turn = o.matrix_world.to_3x3()
        flip, twin = [], []
        for face in bm.faces:
            normal = (turn @ face.normal).normalized()
            middle = o.matrix_world @ face.calc_center_median()
            spots = [middle] + [middle.lerp(o.matrix_world @ v.co, 0.72) for v in list(face.verts)[:6]]
            if not any(seen(s, -normal) for s in spots): continue
            (twin if any(seen(s, normal) for s in spots) else flip).append(face)
        extra = bmesh.ops.duplicate(bm, geom=twin)['geom'] if twin else []
        bmesh.ops.reverse_faces(bm, faces=flip + [g for g in extra if isinstance(g, bmesh.types.BMFace)])
        bm.to_mesh(o.data)
        bm.free()
        sharp(o, 32)
        print('VEDADO', o.name, 'virou', len(flip), 'dobrou', len(twin), 'de', len(o.data.polygons))
