import bmesh, bpy, math, sys
from mathutils import Matrix, Quaternion, Vector
from ilhado_blender import *

tau = math.pi * 2


def build(name, points, faces, colors, angle=42, bevel=0, segments=1):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([tuple(p) for p in points], [], [f for f in faces])
    names = sorted(set(colors))
    for color in names: mesh.materials.append(swatch(color))
    for polygon, color in zip(mesh.polygons, colors): polygon.material_index = names.index(color)
    work = bmesh.new()
    work.from_mesh(mesh)
    bmesh.ops.remove_doubles(work, verts=work.verts, dist=0.0002)
    bmesh.ops.recalc_face_normals(work, faces=work.faces)
    if bevel: bmesh.ops.bevel(work, geom=[e for e in work.edges if len(e.link_faces) == 2 and e.calc_face_angle() > 0.6], offset=bevel, segments=segments, profile=0.7, affect='EDGES', clamp_overlap=True)
    work.to_mesh(mesh)
    work.free()
    for polygon in mesh.polygons: polygon.use_smooth = angle > 0
    if angle: mesh.set_sharp_from_angle(angle=math.radians(angle))
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def place(obj, position=(0, 0, 0), turn=(0, 0, 0), scale=1.0):
    matrix = Matrix.Translation(position) @ Matrix.Rotation(math.radians(turn[2]), 4, 'Z') @ Matrix.Rotation(math.radians(turn[1]), 4, 'Y') @ Matrix.Rotation(math.radians(turn[0]), 4, 'X') @ Matrix.Scale(scale, 4)
    obj.data.transform(matrix)
    return obj


def lathe(name, profile, sides, color, angle=42, shape=None, closed=True):
    points, faces, colors = [], [], []
    for i, (radius, height) in enumerate(profile):
        for j in range(sides):
            spin = tau * j / sides
            point = Vector((math.cos(spin) * radius, math.sin(spin) * radius, height))
            points.append(shape(point, spin, i / (len(profile) - 1)) if shape else point)
    paint = color if callable(color) else (lambda i, j: color)
    for i in range(len(profile) - 1):
        for j in range(sides):
            a, b = i * sides + j, i * sides + (j + 1) % sides
            faces.append((a, b, b + sides, a + sides))
            colors.append(paint(i, j))
    if closed:
        if profile[0][0] > 0.0005:
            faces.append(tuple(reversed(range(sides))))
            colors.append(paint(0, 0))
        if profile[-1][0] > 0.0005:
            faces.append(tuple(range((len(profile) - 1) * sides, len(profile) * sides)))
            colors.append(paint(len(profile) - 2, 0))
    return build(name, points, tidy(points, faces), colors, angle)


def tidy(points, faces):
    return faces


def tube(name, path, radii, sides, color, angle=42, flat=1.0, spin=0.0):
    path = [Vector(p) for p in path]
    points, faces, colors = [], [], []
    side = None
    for i, point in enumerate(path):
        along = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
        if side is None: side = along.cross(Vector((0, 0, 1)) if abs(along.z) < 0.9 else Vector((1, 0, 0))).normalized()
        side = (side - along * side.dot(along)).normalized()
        up = side.cross(along)
        for j in range(sides):
            turn = tau * j / sides + spin
            points.append(point + side * math.cos(turn) * radii[i] + up * math.sin(turn) * radii[i] * flat)
    paint = color if callable(color) else (lambda i, j: color)
    for i in range(len(path) - 1):
        for j in range(sides):
            a, b = i * sides + j, i * sides + (j + 1) % sides
            faces.append((a, b, b + sides, a + sides))
            colors.append(paint(i, j))
    faces.append(tuple(reversed(range(sides))))
    colors.append(paint(0, 0))
    faces.append(tuple(range((len(path) - 1) * sides, len(path) * sides)))
    colors.append(paint(len(path) - 2, 0))
    return build(name, points, faces, colors, angle)


def box(name, size, color, bevel=0.0, position=(0, 0, 0), turn=(0, 0, 0), segments=1):
    x, y, z = size[0] / 2, size[1] / 2, size[2] / 2
    points = [(-x, -y, -z), (x, -y, -z), (x, y, -z), (-x, y, -z), (-x, -y, z), (x, -y, z), (x, y, z), (-x, y, z)]
    faces = [(3, 2, 1, 0), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    return place(build(name, points, faces, [color] * 6, 35, bevel, segments), position, turn)


def leaf(name, length, width, color, back=None, bend=0.25, fold=0.35, thick=0.0025, steps=5, tip=0.0):
    points, faces, colors = [], [], []
    for i in range(steps + 1):
        u = i / steps
        half = width * 0.5 * max(tip if i == steps else 0.0, math.sin(math.pi * (0.12 + 0.88 * u) ** 0.8)) + 0.0006
        droop = -bend * length * u * u
        for x, lift in ((-half, half * fold), (0, 0), (half, half * fold)): points.append(Vector((x, -length * u, droop + lift + thick)))
        for x, lift in ((-half, half * fold), (0, 0), (half, half * fold)): points.append(Vector((x, -length * u, droop + lift - thick)))
    for i in range(steps):
        a, b = i * 6, i * 6 + 6
        for k in (0, 1):
            faces += [(a + k, a + k + 1, b + k + 1, b + k), (a + 3 + k + 1, a + 3 + k, b + 3 + k, b + 3 + k + 1)]
            colors += [color, back or color]
        faces += [(a + 3, a, b, b + 3), (a + 2, a + 5, b + 5, b + 2)]
        colors += [back or color] * 2
    faces += [(0, 3, 4, 1), (1, 4, 5, 2)]
    colors += [color] * 2
    e = steps * 6
    faces += [(e + 1, e + 4, e + 3, e), (e + 2, e + 5, e + 4, e + 1)]
    colors += [color] * 2
    return build(name, points, faces, colors, 50)


def maca():
    profile = [(0.0, 0.010), (0.018, 0.002), (0.034, 0.008), (0.048, 0.030), (0.054, 0.056), (0.050, 0.080), (0.036, 0.096), (0.020, 0.097), (0.008, 0.088), (0.0, 0.083)]
    def lobes(point, spin, u):
        grow = 1 + 0.035 * math.cos(spin * 5) * (1 - abs(u * 2 - 1) * 0.4)
        return Vector((point.x * grow, point.y * grow, point.z + 0.0022 * math.cos(spin * 5) * (1 if 0.6 < u < 0.95 else -0.8 if u < 0.25 else 0)))
    lathe('Corpo', profile, 15, lambda i, j: 'ClothRed' if i >= 7 else 'Red', 60, lobes)
    tube('Cabo', [(0, 0, 0.084), (0.003, 0, 0.104), (0.011, 0, 0.122)], [0.0038, 0.0034, 0.0046], 6, 'BarkDark')
    place(leaf('Folha', 0.062, 0.034, 'LeafLight', 'LeafMid', 0.3, 0.4), (0.006, -0.002, 0.110), (-14, 0, 62))


def banana():
    starts = []
    def one(name, turn, lift, size, tilt):
        path, radii = [], []
        steps = 9
        for i in range(steps + 1):
            u = i / steps
            bow = math.radians(-58 + 116 * u)
            path.append(Vector((0, math.sin(bow) * 0.112, 0.112 * (1 - math.cos(bow)))))
            radii.append(0.0245 * max(0.16, math.sin(math.pi * (0.06 + 0.88 * u)) ** 0.55))
        radii[0], radii[1] = 0.0078, 0.0115
        radii[-1] = 0.0065
        obj = tube(name, path, [r * size for r in radii], 6, lambda i, j: 'WoodDark' if i == steps - 1 else 'CropGreen' if i == 0 else 'ClothYellow' if j % 3 else 'Gold', 24, 1.0, 0.3)
        place(obj, (0, 0.092, -0.0), (0, 0, 0))
        place(obj, (0, 0, 0), (0, tilt, 0))
        place(obj, (0, 0, lift), (0, 0, turn))
        matrix = Matrix.Translation((0, 0, lift)) @ Matrix.Rotation(math.radians(turn), 4, 'Z') @ Matrix.Rotation(math.radians(tilt), 4, 'Y') @ Matrix.Translation((0, 0.092, 0))
        starts.append((matrix @ path[0], (matrix.to_3x3() @ (path[0] - path[1])).normalized()))
    one('Banana1', -17, 0.024, 1.0, -58)
    one('Banana2', 4, 0.030, 1.03, -40)
    one('Banana3', 22, 0.030, 0.96, -20)
    lathe('Coroa', [(0.0, -0.004), (0.017, 0.0), (0.019, 0.010), (0.012, 0.024), (0.009, 0.034), (0.0, 0.035)], 7, lambda i, j: 'WoodDark' if i > 3 else 'CropGreen')
    middle = sum((point for point, _ in starts), Vector()) / 3
    out = sum((way for _, way in starts), Vector()).normalized()
    bpy.data.objects['Coroa'].data.transform(Matrix.Translation(middle - out * 0.007) @ Vector((0, 0, 1)).rotation_difference(out).to_matrix().to_4x4())
    made = list(bpy.context.scene.objects)
    for obj in made: place(obj, (0, 0, 0), (0, 180, 0))
    settle(made)


def coco():
    radius, cut = 0.066, 0.62
    outside = [(math.cos(a) * radius, math.sin(a) * radius * 0.96 + radius * 0.96) for a in [math.radians(-90 + (90 + 34) * k / 7) for k in range(8)]]
    outside[0] = (0.0, 0.0)
    rim, top = outside[-1]
    profile = outside + [(rim - 0.004, top + 0.002), (rim - 0.013, top + 0.001), (rim - 0.016, top - 0.010), (0.0, top - 0.011)]
    def fibers(point, spin, u):
        grow = 1 + (0.022 * math.sin(spin * 7 + point.z * 60) if u < 0.62 else 0)
        return Vector((point.x * grow, point.y * grow, point.z))
    def paint(i, j):
        if i < 7: return 'ClothBrown' if (i * 5 + j * 3) % 7 else 'TreantBark'
        if i == 7: return 'WoodDark'
        if i < 10: return 'White'
        return 'Frost'
    lathe('Casca', profile, 14, paint, 38, fibers)
    lid = [(0.0, 0.0), (0.020, 0.002), (0.036, 0.009), (0.047, 0.021), (0.044, 0.023), (0.034, 0.022), (0.020, 0.012), (0.0, 0.009)]
    place(lathe('Tampa', lid, 12, lambda i, j: 'ClothBrown' if i < 3 else 'WoodDark' if i == 3 else 'White', 40), (0.082, -0.030, 0.004), (0, 24, 20))
    tube('Canudo', [(-0.012, 0.008, top - 0.012), (-0.026, 0.016, top + 0.040), (-0.031, 0.018, top + 0.056), (-0.052, 0.012, top + 0.070)], [0.0046] * 4, 7, lambda i, j: 'ClothRed' if i % 2 == 0 else 'White', 60)


def carrot(prefix, length, radius):
    rows = [(0.0, 0.0), (0.15, 0.02), (0.42, 0.10), (0.56, 0.20), (0.52, 0.215), (0.68, 0.34), (0.80, 0.47), (0.76, 0.485), (0.90, 0.62), (1.0, 0.80), (0.96, 0.92), (0.62, 0.985), (0.30, 0.965), (0.0, 0.955)]
    obj = lathe(prefix + 'Raiz', [(r * radius, h * length) for r, h in rows], 10, lambda i, j: 'BruteDark' if i in (3, 6) else 'CropGreen' if i > 10 else 'ClothOrange', 50)
    made = [obj]
    for k, (spin, lean, size) in enumerate(((0, 16, 1.0), (72, 34, 0.86), (150, 28, 0.95), (222, 38, 0.8), (292, 30, 0.9))):
        blade = leaf(prefix + 'Rama%d' % k, 0.094 * size, 0.024, 'CropGreen' if k % 2 else 'LeafMid', 'LeafDark', 0.22, 0.5)
        place(blade, (0, 0, 0), (-90 + lean, 0, spin))
        made.append(place(blade, (0, 0, length * 0.95)))
    return made


def cenoura():
    for obj in carrot('A', 0.185, 0.033): place(place(obj, (0, 0, 0), (96.5, 0, 0)), (0.022, -0.052 + 0.092, 0.030), (0, 0, 14))
    for obj in carrot('B', 0.150, 0.027): place(place(obj, (0, 0, 0), (97, 0, 0)), (-0.040, 0.050, 0.024), (0, 0, -24))


def cob(length, radius, roasted):
    rows, sides = 11, 11
    points, faces, colors = [], [], []
    def ring(u): return radius * (1 - 0.62 * max(0, (u - 0.55) / 0.45) ** 2.2) * (0.90 + 0.10 * min(1, u / 0.1))
    centers = []
    for i in range(rows):
        for j in range(sides):
            u0, u1 = i / rows, (i + 1) / rows
            a0, a1 = tau * j / sides, tau * (j + 1) / sides
            corner = [Vector((math.cos(a) * ring(u), math.sin(a) * ring(u), u * length)) for u, a in ((u0, a0), (u0, a1), (u1, a1), (u1, a0))]
            middle = sum(corner, Vector()) / 4
            out = Vector((middle.x, middle.y, 0)).normalized()
            raised = [middle + (c - middle) * 0.62 + out * radius * 0.17 for c in corner]
            base = len(points)
            points += corner + raised
            seed = (i * 7 + j * 13 + i * j * 5) % 11
            color = ('TreantBark' if seed in (0, 5) and 2 < i < 9 else 'BruteDark' if seed in (3, 8) else 'ScorpionAmber' if seed % 2 else 'Gold') if roasted else ('Gold' if seed % 3 else 'BlossomYellow')
            faces.append((base + 4, base + 5, base + 6, base + 7))
            colors.append(color)
            for k in range(4):
                faces.append((base + k, base + (k + 1) % 4, base + 4 + (k + 1) % 4, base + 4 + k))
                colors.append(color)
    obj = build('Espiga', points, faces, colors, 80)
    cap = lathe('Ponta', [(ring(1) * 1.0, length), (ring(1) * 0.7, length + radius * 0.22), (0.0, length + radius * 0.3)], sides, 'BruteDark' if roasted else 'BlossomYellow')
    foot = lathe('Pe', [(0.0, -radius * 0.25), (radius * 0.5, -radius * 0.22), (ring(0), 0.0)], sides, 'Hay' if not roasted else 'ScorpionAmber')
    return [obj, cap, foot]


def milho():
    made = cob(0.165, 0.031, False)
    for k, (spin, lean, long, wide, bend) in enumerate(((10, 3, 0.150, 0.074, 0.10), (100, 7, 0.124, 0.074, 0.22), (190, 2, 0.158, 0.076, 0.08), (280, 8, 0.116, 0.074, 0.26), (55, 18, 0.100, 0.052, 0.42), (235, 20, 0.096, 0.052, 0.42))):
        husk = leaf('Palha%d' % k, long, wide, 'BirchLeaf' if k < 4 else 'LeafLight', 'CropGreen' if k < 4 else 'LeafMid', bend, 0.62, 0.0018, 7)
        place(husk, (0, 0, 0), (0, 180, 0))
        place(husk, (0, 0, 0), (-90 - lean, 0, 0))
        place(husk, (0, 0.033 if k < 4 else 0.036, -0.012))
        made.append(place(husk, (0, 0, 0), (0, 0, spin)))
    made.append(place(lathe('Talo', [(0.0, -0.034), (0.011, -0.034), (0.013, -0.018), (0.034, -0.010), (0.034, -0.002), (0.0, 0.0)], 8, lambda i, j: 'BirchLeaf'), (0, 0, 0)))
    for obj in made: place(place(obj, (0, 0, 0), (78, 0, 0)), (0, 0.070, 0.040), (0, 0, 16))


def milho_assado():
    made = cob(0.165, 0.032, True)
    made.append(tube('Espeto', [(0, 0, -0.075), (0, 0, 0.0), (0, 0, 0.176), (0, 0, 0.196)], [0.0062, 0.0062, 0.0056, 0.0018], 7, 'WoodLight', 50))
    for obj in made: place(place(obj, (0, 0, 0), (90, 0, 0)), (0, 0.075, 0.037), (0, 0, 18))
    place(box('Manteiga', (0.030, 0.026, 0.013), 'Flash', 0.0035), (0.0244, 0.0, 0.0755), (4, -4, 34))
    place(box('Derretida', (0.032, 0.042, 0.010), 'BlossomYellow', 0.004), (0.0250, -0.002, 0.0672), (0, 0, 18))


def fish_body(paint):
    profile = [(0.0, -0.105), (0.020, -0.099), (0.034, -0.080), (0.044, -0.050), (0.047, -0.014), (0.042, 0.026), (0.030, 0.062), (0.016, 0.090), (0.010, 0.104), (0.0, 0.108)]
    return lathe('Peixe', profile, 12, paint, 50, lambda p, s, u: Vector((p.x * 0.52, p.y, p.z)))


def peixe_assado():
    made = [fish_body(lambda i, j: 'WoodDark' if i in (3, 5) and j not in (0, 6) else 'ScorpionAmber' if j in (7, 8, 9, 10) else 'WoodLight' if i > 0 else 'BruteDark')]
    def fin(name, shape, color, thick):
        count = len(shape)
        points = [Vector((-thick, y, z)) for y, z in shape] + [Vector((thick, y, z)) for y, z in shape]
        faces = [tuple(range(count)), tuple(reversed(range(count, count * 2)))] + [(k, k + count, (k + 1) % count + count, (k + 1) % count) for k in range(count)]
        return build(name, points, faces, [color] * len(faces), 30)
    made.append(fin('Cauda', [(0.006, 0.092), (0.046, 0.140), (0.040, 0.152), (0.010, 0.136), (-0.010, 0.136), (-0.040, 0.152), (-0.046, 0.140), (-0.006, 0.092)], 'BruteDark', 0.0045))
    made.append(fin('Dorso', [(0.036, -0.038), (0.062, -0.012), (0.056, 0.036), (0.034, 0.046)], 'BruteDark', 0.0035))
    made.append(fin('Ventre', [(-0.034, 0.012), (-0.056, 0.034), (-0.034, 0.050)], 'BruteDark', 0.0035))
    for side in (-1, 1):
        made.append(place(lathe('Olho%d' % side, [(0.0, 0.0), (0.009, 0.0), (0.0085, 0.003), (0.0, 0.0045)], 9, 'EyeWhite'), (side * 0.0165, 0.012, -0.074), (0, side * 90, 0)))
        made.append(place(lathe('Pupila%d' % side, [(0.0, 0.0), (0.0042, 0.0), (0.0, 0.0018)], 7, 'EyeBlack'), (side * 0.0208, 0.012, -0.074), (0, side * 90, 0)))
    made.append(tube('Espeto', [(0, 0, -0.165), (0, 0, -0.150), (0, 0, 0.176), (0, 0, 0.190)], [0.0016, 0.0050, 0.0054, 0.0050], 7, 'PlankLight', 50))
    for obj in made: place(place(obj, (0, 0, 0), (0, 90, 0)), (0, 0, 0), (74, 0, 0))
    settle(made)


def settle(objects):
    low = min((v.co.z for o in objects for v in o.data.vertices))
    for obj in objects: obj.data.transform(Matrix.Translation((0, 0, -low)))


def stick(target, origin, direction, sink):
    start = Vector(origin) + Vector(direction).normalized() * 0.3
    hit, point, normal, _ = target.ray_cast(start, -Vector(direction).normalized())
    if not hit: raise ValueError('sem superficie em ' + target.name)
    return Matrix.Translation(point - normal * sink) @ Vector((0, 0, 1)).rotation_difference(normal).to_matrix().to_4x4()


def mushroom(name, height, cap, colors, sides=12, squash=1.0):
    stem = lathe(name + 'Pe', [(0.0, 0.0), (cap * 0.36, 0.002), (cap * 0.40, height * 0.12), (cap * 0.27, height * 0.45), (cap * 0.27, height * 0.72)], sides, colors[1], 60)
    base = height * 0.62
    rise = cap * 0.92 * squash
    profile = [(cap * 0.26, base + rise * 0.10), (cap * 0.80, base + rise * 0.02), (cap * 0.97, base), (cap, base + rise * 0.16), (cap * 0.90, base + rise * 0.50), (cap * 0.64, base + rise * 0.82), (cap * 0.32, base + rise * 0.97), (0.0, base + rise)]
    top = lathe(name + 'Chapeu', profile, sides, lambda i, j: colors[2] if i < 2 else colors[3] if i == 2 else colors[0], 46, None, False)
    return [stem, top]


def cogumelo():
    brown = ('WoodLight', 'MushroomCream', 'PlasterOchre', 'BruteDark')
    for obj in mushroom('A', 0.100, 0.052, brown, 14): place(obj, (0.004, 0.012, 0.0), (-4, 5, 0))
    for obj in mushroom('B', 0.070, 0.036, brown, 12): place(obj, (-0.054, -0.022, 0.0), (10, -14, 0))
    for obj in mushroom('C', 0.050, 0.027, brown, 11): place(obj, (0.046, -0.040, 0.0), (14, 14, 0))
    for name, spots in (('AChapeu', ((-0.5, -0.8, 1.0, 0.0085), (0.45, -0.5, 1.5, 0.0070), (-0.2, 0.7, 1.3, 0.0080), (0.9, 0.3, 0.9, 0.0060), (0.75, -1.0, 0.55, 0.0065), (-1.0, 0.1, 0.8, 0.0062))), ('BChapeu', ((-0.3, -0.7, 1.0, 0.0058), (0.5, -0.1, 1.4, 0.0048), (-0.8, 0.4, 0.9, 0.0050))), ('CChapeu', ((0.1, -0.6, 1.1, 0.0046), (-0.5, 0.3, 1.2, 0.0040)))):
        cap = bpy.data.objects[name]
        middle = sum((v.co for v in cap.data.vertices), Vector()) / len(cap.data.vertices)
        for k, (x, y, z, size) in enumerate(spots):
            obj = lathe(name + 'Pinta%d' % k, [(0.0, -0.002), (size, -0.0015), (size * 0.82, 0.0018), (0.0, 0.0028)], 8, 'MushroomCream', 60)
            obj.data.transform(stick(cap, middle, (x, y, z), 0.0004))


def cogumelo_assado():
    toasted = ('BruteDark', 'ScorpionAmber', 'PlasterOchre', 'WoodDark')
    made = []
    for k, z in enumerate((-0.066, -0.002, 0.062)):
        pair = mushroom('M%d' % k, 0.056, 0.035 - 0.002 * k, toasted, 12, 0.9)
        for obj in pair:
            place(obj, (0, 0, -0.034))
            place(obj, (0, 0, 0), (0, 0, 40 * k))
            made.append(place(obj, (z, 0, 0.0), (-16 + 14 * k, 0, 0)))
        cap = pair[1]
        middle = sum((v.co for v in cap.data.vertices), Vector()) / len(cap.data.vertices)
        for j in (-1, 0, 1):
            for m in range(5):
                lean = math.radians(-52 + 26 * m)
                mark = box('Marca%d%d%d' % (k, j, m), (0.0052, 0.0155, 0.0022), 'Soil')
                mark.data.transform(stick(cap, middle + Vector((j * 0.0145, 0, 0)), (j * 0.25, math.sin(lean), math.cos(lean)), 0.0002))
                made.append(mark)
    made.append(tube('Espeto', [(-0.140, 0, 0), (-0.125, 0, 0), (0.115, 0, 0), (0.135, 0, 0)], [0.0014, 0.0046, 0.005, 0.0046], 7, 'PlankLight', 50))
    settle(made)
    for obj in made: place(obj, (0, 0, 0), (0, 0, 16))


def pao():
    steps, sides = 12, 14
    points, faces, colors = [], [], []
    for i in range(steps + 1):
        u = i / steps
        x = -0.105 + 0.21 * u
        swell = max(0.0, 1 - abs(2 * u - 1) ** 2.5) ** 0.5
        for j in range(sides):
            spin = tau * j / sides + math.pi / sides
            y, z = math.cos(spin) * 0.045 * swell, math.sin(spin)
            z = z * 0.043 * swell if z > 0 else z * 0.026 * swell
            points.append(Vector((x, y, z + 0.026)))
    for i in range(steps):
        for j in range(sides):
            a, b = i * sides + j, i * sides + (j + 1) % sides
            faces.append((a, b, b + sides, a + sides))
            low = j >= 8 and j <= 12
            colors.append('Hay' if low else 'WoodLight' if i in (0, 11) else 'ScorpionAmber')
    build('Miolo', points, faces, colors, 60)
    slit, crust = [], []
    for i in range(9):
        u = i / 8
        x = -0.072 + 0.144 * u
        wide = 0.0155 * math.sin(math.pi * (0.04 + 0.92 * u)) ** 0.7
        top = 0.026 + 0.043 * max(0.0, 1 - abs(x / 0.105) ** 2.5) ** 0.5
        slit.append((x, wide, top))
    points, faces, colors = [], [], []
    for x, wide, top in slit:
        points += [Vector((x, -wide, top - 0.0075)), Vector((x, -wide * 0.5, top + 0.0030)), Vector((x, wide * 0.55, top + 0.0040)), Vector((x, wide, top - 0.0045))]
    for i in range(8):
        for k in range(3):
            faces.append((i * 4 + k, i * 4 + k + 1, i * 4 + 5 + k, i * 4 + 4 + k))
            colors.append('MushroomCream')
    build('Corte', points, faces, colors, 60)
    points, faces, colors = [], [], []
    for x, wide, top in slit:
        swell = max(0.0, 1 - abs(x / 0.105) ** 2.5) ** 0.5
        edge = wide * 1.95 + 0.001
        rise = (wide / 0.0155) ** 1.4
        points += [Vector((x, wide * 0.42, top + 0.0020)), Vector((x, wide * 0.66, top + 0.0105 * rise)), Vector((x, wide * 1.15, top + 0.0070 * rise - 0.001)), Vector((x, edge, 0.026 + 0.043 * swell * max(0.0, 1 - (edge / (0.045 * swell)) ** 2) ** 0.5 - 0.0012))]
    for i in range(8):
        for k in range(3):
            faces.append((i * 4 + k, i * 4 + k + 1, i * 4 + 5 + k, i * 4 + 4 + k))
            colors.append('WoodLight' if k < 2 else 'ScorpionAmber')
        faces.append((i * 4 + 3, i * 4, i * 4 + 4, i * 4 + 7))
        colors.append('ScorpionAmber')
    build('Pestana', points, faces, colors, 40)


def chocolate():
    made = [box('Base', (0.086, 0.165, 0.011), 'ClothBrown', 0.0025, (0, 0, 0.0075))]
    for row in range(3):
        for column in (-1, 1):
            made.append(box('Quadro%d%d' % (row, column), (0.036, 0.0245, 0.0125), 'ClothBrown', 0.0045, (column * 0.0205, -0.0660 + row * 0.0285, 0.0165)))
    made.append(box('Papel', (0.092, 0.092, 0.0225), 'ClothRed', 0.0035, (0, 0.0435, 0.0118)))
    made.append(box('Faixa', (0.0935, 0.030, 0.0240), 'Gold', 0.0035, (0, 0.048, 0.0118)))
    points, faces, colors = [], [], []
    teeth = 9
    outline = []
    for side in range(2):
        z = 0.0238 if side == 0 else -0.0002
        for k in range(teeth):
            x = -0.0465 + 0.093 * k / (teeth - 1)
            outline.append((x, z, (0.0125 if k % 2 else 0.004) + 0.003 * ((k * 5) % 3)))
    for x, z, reach in outline: points += [Vector((x, 0.002, z)), Vector((x * 1.01, -reach, z + (0.0014 if z > 0 else 0.0)))]
    for side in range(2):
        for k in range(teeth - 1):
            a = (side * teeth + k) * 2
            faces.append((a, a + 1, a + 3, a + 2))
            colors.append('Paper')
    left, right = 0, (teeth - 1) * 2
    for a, b in ((left, teeth * 2), (right, teeth * 2 + right)):
        faces.append((a, a + 1, b + 1, b))
        colors.append('Paper')
    foil = build('Aluminio', points, faces, colors, 0)
    solid = foil.modifiers.new('Casca', 'SOLIDIFY')
    solid.thickness = 0.0016
    made.append(foil)
    for obj in bpy.context.scene.objects: place(obj, (0, 0, 0), (0, 0, 14))


def ensopado():
    bowl = [(0.0, 0.0), (0.040, 0.0), (0.044, 0.004), (0.043, 0.012), (0.066, 0.026), (0.084, 0.050), (0.090, 0.074), (0.0885, 0.079), (0.083, 0.079), (0.080, 0.070), (0.0, 0.068)]
    def paint(i, j): return 'WoodDark' if i < 3 else 'BruteDark' if i == 9 else 'PlankLight' if i in (6, 7, 8) else 'WoodLight'
    lathe('Tigela', bowl, 18, paint, 38)
    lathe('Caldo', [(0.0785, 0.0705), (0.050, 0.0722), (0.0, 0.0728)], 18, lambda i, j: 'ScorpionAmber' if (i + j) % 5 == 0 else 'BruteDark', 60, None, False)
    for k, (x, y, spin, tilt) in enumerate(((0.030, -0.036, 20, 16), (-0.040, 0.010, 70, -14), (0.010, 0.046, 0, 12), (-0.006, -0.012, 40, -8))):
        slice_ = lathe('Cenoura%d' % k, [(0.0, -0.006), (0.0135, -0.006), (0.0150, 0.0), (0.0135, 0.006), (0.0, 0.0066)], 10, lambda i, j: 'ClothOrange' if i < 3 else 'BruteLight', 45)
        place(slice_, (x, y, 0.0770), (tilt, tilt * 0.6, spin))
    for k, (x, y, spin) in enumerate(((-0.030, -0.036, 24), (0.046, 0.014, 60), (-0.018, 0.034, 10))): place(box('Carne%d' % k, (0.029, 0.024, 0.021), 'WoodDark', 0.006), (x, y, 0.0775), (10, -8, spin))
    for k, (x, y, spin) in enumerate(((0.012, -0.056, 10), (-0.056, -0.012, 40), (0.036, 0.040, 70))): place(box('Batata%d' % k, (0.024, 0.021, 0.019), 'Hay', 0.0055), (x, y, 0.0765), (-8, 12, spin))
    for k, (x, y, spin) in enumerate(((0.014, 0.014, 20), (-0.030, -0.010, 120), (0.032, -0.010, 230), (-0.002, -0.036, 300))): place(leaf('Cheiro%d' % k, 0.021, 0.013, 'LeafLight', 'LeafMid', 0.1, 0.3, 0.0012, 3), (x, y, 0.0815 if k == 0 else 0.0790), (0, 0, spin))
    path = [Vector((0.026, 0.020, 0.070)), Vector((0.050, 0.038, 0.090)), Vector((0.078, 0.059, 0.112)), Vector((0.106, 0.080, 0.133)), Vector((0.126, 0.095, 0.147))]
    tube('Colher', path, [0.0060, 0.0052, 0.0055, 0.0070, 0.0062], 8, 'PlankLight', 60, 0.65)


def suco():
    wide, deep, tall = 0.076, 0.052, 0.118
    box('Caixa', (wide, deep, tall), 'ClothOrange', 0.004, (0, 0, tall / 2))
    box('Topo', (wide * 1.004, deep * 1.006, 0.020), 'White', 0.004, (0, 0, tall - 0.010))
    box('Fundo', (wide * 1.004, deep * 1.006, 0.014), 'LeafMid', 0.004, (0, 0, 0.007))
    box('Dobra', (wide * 0.98, 0.012, 0.004), 'Paper', 0.0012, (0, 0.012, tall + 0.0015))
    front = -deep / 2
    place(lathe('Laranja', [(0.0, 0.0), (0.0245, 0.0), (0.0245, 0.0024), (0.0215, 0.0036), (0.0, 0.0036)], 16, lambda i, j: 'BruteLight' if i < 3 else 'BlossomYellow', 30), (0, front + 0.0004, 0.056), (90, 0, 0))
    for k in range(8):
        spin = tau * k / 8 + 0.2
        points = [Vector((math.cos(spin + d) * r, math.sin(spin + d) * r, 0.0046)) for r, d in ((0.0040, 0.0), (0.0190, -0.30), (0.0190, 0.30))]
        lower = [Vector((p.x, p.y, 0.0030)) for p in points]
        gomo = build('Gomo%d' % k, points + lower, [(0, 1, 2), (5, 4, 3), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], ['BruteLight'] * 5, 20)
        place(gomo, (0, front + 0.0004, 0.056), (90, 0, 0))
    folha = leaf('Folha', 0.028, 0.017, 'LeafLight', 'LeafMid', 0.0, 0.2, 0.0014, 4)
    place(folha, (0, 0, 0), (90, 0, 0))
    place(folha, (0, 0, 0), (0, 130, 0))
    place(folha, (0.007, front - 0.0036, 0.0795))
    tube('Canudo', [(-0.018, -0.008, tall - 0.004), (-0.020, -0.008, tall + 0.040), (-0.023, -0.008, tall + 0.050), (-0.044, -0.010, tall + 0.062)], [0.0040] * 4, 8, lambda i, j: 'White' if i != 1 else 'ClothRed', 60)
    for obj in list(bpy.context.scene.objects): place(obj, (0, 0, 0), (0, 0, -8))


foods = {f.__name__: f for f in (maca, banana, coco, cenoura, milho, milho_assado, peixe_assado, cogumelo, cogumelo_assado, pao, chocolate, ensopado, suco)}
chosen = [a for a in sys.argv[sys.argv.index('--') + 1:]] or list(foods)
for name in chosen:
    reset()
    foods[name]()
    for obj in bpy.context.scene.objects: place(obj, (0, 0, 0), (0, 0, 180))
    export('JOGADOR/' + name)
    preview('shots/comida/%s.png' % name, angles=(200, 20), pitch=32, size=420)
