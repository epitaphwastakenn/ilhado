import sys
from ilhado_blender import *
import bmesh


def finish(name, bm, colors, sharp=38, smooth=True):
    mesh = bpy.data.meshes.new(name)
    bm.normal_update()
    bm.to_mesh(mesh)
    bm.free()
    for color in colors: mesh.materials.append(swatch(color))
    for polygon in mesh.polygons: polygon.use_smooth = smooth
    if smooth: mesh.set_sharp_from_angle(angle=math.radians(sharp))
    mesh.validate()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


class Sketch:
    def __init__(self):
        self.bm = bmesh.new()
        self.colors = []

    def slot(self, color):
        if color not in self.colors: self.colors.append(color)
        return self.colors.index(color)

    def done(self, name, sharp=38, smooth=True):
        return finish(name, self.bm, self.colors, sharp, smooth)

    def take(self, piece, place, color=None):
        piece.transform(place)
        table = {}
        for vertex in piece.verts: table[vertex] = self.bm.verts.new(vertex.co)
        for face in piece.faces:
            corners = [table[v] for v in face.verts]
            if place.determinant() < 0: corners.reverse()
            try: made = self.bm.faces.new(corners)
            except ValueError: continue
            made.material_index = self.slot(color) if color else face.material_index
        piece.free()

    def box(self, center, size, color, bevel=0.0, turn=None, taper=None):
        piece = bmesh.new()
        bmesh.ops.create_cube(piece, size=1.0)
        for v in piece.verts:
            v.co.x *= size[0]
            v.co.y *= size[1]
            v.co.z *= size[2]
            if taper and v.co.z > 0:
                v.co.x *= taper[0]
                v.co.y *= taper[1]
        if bevel > 0: bmesh.ops.bevel(piece, geom=list(piece.edges), offset=bevel, segments=1, affect='EDGES', profile=0.5)
        place = Matrix.Translation(center) @ (turn.to_4x4() if turn else Matrix.Identity(4))
        self.take(piece, place, color)

    def lathe(self, profile, sides, place=None, close=(True, True), phase=0.0):
        piece = bmesh.new()
        rings = []
        for radius, height, color in profile:
            if radius <= 0.0005:
                rings.append([piece.verts.new((0, 0, height))])
                continue
            rings.append([piece.verts.new((math.cos(math.tau * (i + phase) / sides) * radius, math.sin(math.tau * (i + phase) / sides) * radius, height)) for i in range(sides)])
        for k in range(len(rings) - 1):
            low, high, index = rings[k], rings[k + 1], self.slot(profile[k + 1][2])
            for i in range(sides):
                j = (i + 1) % sides
                if len(low) == 1 and len(high) == 1: continue
                if len(low) == 1: face = piece.faces.new((low[0], high[j], high[i]))
                elif len(high) == 1: face = piece.faces.new((low[i], low[j], high[0]))
                else: face = piece.faces.new((low[i], low[j], high[j], high[i]))
                face.material_index = index
        if close[0] and len(rings[0]) > 1:
            piece.faces.new(list(reversed(rings[0]))).material_index = self.slot(profile[0][2])
        if close[1] and len(rings[-1]) > 1:
            piece.faces.new(rings[-1]).material_index = self.slot(profile[-1][2])
        self.take(piece, place or Matrix.Identity(4))

    def tube(self, points, radius, sides, color, closed=False, flat=1.0, caps=True):
        points = [Vector(p) for p in points]
        radii = radius if isinstance(radius, (list, tuple)) else [radius] * len(points)
        piece = bmesh.new()
        rings = []
        count = len(points)
        normal = None
        for i, point in enumerate(points):
            before = points[(i - 1) % count] if closed or i > 0 else point
            after = points[(i + 1) % count] if closed or i < count - 1 else point
            along = (after - before).normalized()
            if normal is None:
                normal = along.orthogonal().normalized()
                if abs(along.z) < 0.9: normal = (Vector((0, 0, 1)) - along * along.z).normalized()
            else:
                normal = (normal - along * normal.dot(along)).normalized()
            side = along.cross(normal)
            rings.append([piece.verts.new(point + (normal * math.cos(math.tau * (k + 0.5) / sides) * flat + side * math.sin(math.tau * (k + 0.5) / sides)) * radii[i]) for k in range(sides)])
        for i in range(count if closed else count - 1):
            low, high = rings[i], rings[(i + 1) % count]
            for k in range(sides): piece.faces.new((low[k], low[(k + 1) % sides], high[(k + 1) % sides], high[k]))
        if caps and not closed:
            piece.faces.new(list(reversed(rings[0])))
            piece.faces.new(rings[-1])
        self.take(piece, Matrix.Identity(4), color)

    def ring(self, center, radius, thickness, color, sides=12, around=4, turn=None, flat=1.0):
        points = []
        for i in range(sides):
            angle = math.tau * i / sides
            offset = Vector((math.cos(angle) * radius, math.sin(angle) * radius, 0))
            if turn: offset = turn @ offset
            points.append(Vector(center) + offset)
        self.tube(points, thickness, around, color, True, flat)

    def blob(self, center, size, color, seed, rough=0.16, detail=1):
        piece = bmesh.new()
        bmesh.ops.create_icosphere(piece, subdivisions=detail, radius=1.0)
        for i, v in enumerate(piece.verts):
            wobble = 1 + rough * (((math.sin(seed * 12.9898 + i * 78.233) * 43758.5453) % 1.0) - 0.5) * 2
            v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2])) * wobble
        self.take(piece, Matrix.Translation(center), color)

    def rivet(self, center, facing, radius, color):
        turn = Vector(facing).to_track_quat('Z', 'Y').to_matrix().to_4x4()
        self.lathe([(radius, 0.0, color), (radius * 0.82, radius * 0.45, color), (radius * 0.35, radius * 0.7, color)], 6, Matrix.Translation(center) @ turn, (False, True))


def spin(axis, degrees): return Matrix.Rotation(math.radians(degrees), 3, axis)


def curve(points, steps):
    points = [Vector(p) for p in points]
    result = []
    for i in range(len(points) - 1):
        a = points[i - 1] if i > 0 else points[i] * 2 - points[i + 1]
        b, c = points[i], points[i + 1]
        d = points[i + 2] if i + 2 < len(points) else c * 2 - b
        for k in range(steps):
            t = k / steps
            result.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t))
    result.append(points[-1])
    return result


def empty(name, place):
    obj = bpy.data.objects.new(name, None)
    obj.location = place
    bpy.context.scene.collection.objects.link(obj)
    return obj


def flame(sketch, base, width, height, lean=(0, 0), seed=0):
    x, y, z = base
    outer = [(width * 0.34, 0.0, 'Ember'), (width * 0.5, height * 0.16, 'Fire'), (width * 0.46, height * 0.34, 'Fire'), (width * 0.27, height * 0.62, 'Fire'), (width * 0.1, height * 0.86, 'Fire'), (0.0, height, 'Ember')]
    piece = Sketch()
    piece.lathe(outer, 7, None, (True, False), 0.3)
    for v in piece.bm.verts:
        t = v.co.z / height
        twist = 0.9 * t
        px, py = v.co.x, v.co.y
        v.co.x = px * math.cos(twist) - py * math.sin(twist) + lean[0] * t * t + math.sin(t * 5 + seed) * width * 0.06 * t
        v.co.y = px * math.sin(twist) + py * math.cos(twist) + lean[1] * t * t
    for face in piece.bm.faces: face.material_index = sketch.slot(piece.colors[face.material_index])
    sketch.take(piece.bm, Matrix.Translation((x, y, z)))


def wrapped_head(sketch, base, axis, radius, height):
    turn = Vector(axis).to_track_quat('Z', 'Y').to_matrix().to_4x4()
    place = Matrix.Translation(base) @ turn
    sketch.lathe([(radius * 0.62, -height * 0.12, 'Rope'), (radius * 0.82, 0.0, 'ClothBrown'), (radius * 0.9, height * 0.2, 'ClothBrown'), (radius * 0.98, height * 0.24, 'CharCanvas'), (radius * 1.04, height * 0.44, 'CharCanvas'), (radius * 1.0, height * 0.48, 'ClothBrown'), (radius * 1.05, height * 0.68, 'ClothBrown'), (radius * 0.98, height * 0.72, 'Soot'), (radius * 0.9, height * 0.92, 'Soot'), (radius * 0.6, height, 'Soot')], 9, place)
    return place


def wall_torch():
    reset()
    s = Sketch()
    s.box((0, -0.013, 0), (0.125, 0.026, 0.34), 'MetalDark', 0.012)
    s.box((0, -0.03, 0), (0.07, 0.014, 0.25), 'MetalPlateDark', 0.006)
    for z in (-0.14, 0.14): s.rivet((0, -0.025, z), (0, -1, 0), 0.017, 'MetalLight')
    s.tube(curve([(0, -0.03, -0.075), (0, -0.09, -0.115), (0, -0.155, -0.1), (0, -0.185, -0.035)], 4), 0.0145, 6, 'MetalDark')
    s.tube(curve([(0, -0.03, 0.075), (0, -0.085, 0.09), (0, -0.14, 0.06)], 4), 0.0125, 6, 'MetalDark')
    s.tube(curve([(0, -0.085, -0.112), (0, -0.075, -0.155), (0, -0.105, -0.175), (0, -0.125, -0.15), (0, -0.108, -0.136)], 3), [0.0125] * 10 + [0.011, 0.0095, 0.008], 6, 'MetalDark')
    lean = Vector((0, -math.sin(math.radians(17)), math.cos(math.radians(17))))
    foot = Vector((0, -0.128, -0.205))
    turn = lean.to_track_quat('Z', 'Y').to_matrix().to_4x4()
    s.lathe([(0.012, 0.0, 'WoodDark'), (0.024, 0.025, 'WoodDark'), (0.027, 0.2, 'WoodLight'), (0.031, 0.34, 'WoodLight')], 8, Matrix.Translation(foot) @ turn)
    for along, wide in ((0.115, 0.036), (0.255, 0.04)):
        s.lathe([(wide, -0.016, 'MetalPlateDark'), (wide + 0.005, -0.011, 'MetalPlateDark'), (wide + 0.005, 0.011, 'MetalPlateDark'), (wide, 0.016, 'MetalPlateDark')], 10, Matrix.Translation(foot + lean * along) @ turn)
    head = foot + lean * 0.335
    wrapped_head(s, head, lean, 0.054, 0.145)
    basket = head + lean * 0.075
    s.ring(head + lean * 0.018, 0.056, 0.0075, 'MetalDark', 10, 4, turn.to_3x3(), 1.5)
    s.ring(basket + lean * 0.028, 0.076, 0.0085, 'MetalDark', 10, 4, turn.to_3x3(), 1.5)
    for i in range(5):
        angle = math.tau * (i + 0.5) / 5
        out = turn.to_3x3() @ Vector((math.cos(angle), math.sin(angle), 0))
        s.tube([head + lean * 0.012 + out * 0.055, basket + lean * 0.026 + out * 0.076, basket + lean * 0.075 + out * 0.09], [0.0075, 0.0075, 0.004], 5, 'MetalDark')
    s.done('Corpo')
    top = head + lean * 0.135
    g = Sketch()
    g.blob(top + lean * 0.004, (0.043, 0.043, 0.02), 'Ember', 3, 0.2)
    g.blob(top + lean * 0.014 + Vector((0.01, 0.006, 0)), (0.024, 0.024, 0.014), 'Fire', 8, 0.2)
    g.done('Brilho')
    f = Sketch()
    flame(f, top, 0.15, 0.27, (0.0, 0.015), 1)
    f.done('Chamas')
    empty('Fogo', top - Vector((0, 0, 0.015)))
    empty('Luz', (0, -0.5, top.z + 0.18))
    export('LUZ/tocha_parede')


def floor_torch():
    reset()
    s = Sketch()
    for i in range(2):
        turn = spin('Z', 45 + i * 90)
        s.box((0, 0, 0.045 + i * 0.002), (0.62, 0.085, 0.075), 'WoodDark', 0.014, turn)
    for i in range(4):
        turn = spin('Z', 45 + i * 90)
        s.box(turn @ Vector((0.285, 0, 0.012)), (0.09, 0.1, 0.03), 'BarkDark', 0.008, turn)
        a, b = turn @ Vector((0.21, 0, 0.08)), turn @ Vector((0.035, 0, 0.36))
        s.tube([a, b], 0.0215, 4, 'WoodLight')
    s.lathe([(0.044, 0.06, 'WoodDark'), (0.044, 0.09, 'WoodDark'), (0.038, 0.5, 'WoodLight'), (0.0365, 0.86, 'WoodLight'), (0.04, 1.2, 'WoodLight')], 8)
    for z in (0.36, 0.385, 0.41): s.ring((0, 0, z), 0.041, 0.0135, 'Rope', 9, 5)
    for z, wide in ((0.78, 0.041), (1.12, 0.043)):
        s.lathe([(wide, z - 0.022, 'MetalPlateDark'), (wide + 0.007, z - 0.015, 'MetalPlateDark'), (wide + 0.007, z + 0.015, 'MetalPlateDark'), (wide, z + 0.022, 'MetalPlateDark')], 10)
    wrapped_head(s, (0, 0, 1.2), (0, 0, 1), 0.066, 0.18)
    s.ring((0, 0, 1.2), 0.062, 0.009, 'MetalDark', 10, 4, None, 1.6)
    s.ring((0, 0, 1.325), 0.1, 0.0105, 'MetalDark', 12, 4, None, 1.6)
    for i in range(6):
        angle = math.tau * i / 6
        out = Vector((math.cos(angle), math.sin(angle), 0))
        s.tube([Vector((0, 0, 1.12)) + out * 0.045, Vector((0, 0, 1.2)) + out * 0.066, Vector((0, 0, 1.325)) + out * 0.1, Vector((0, 0, 1.43)) + out * 0.112], [0.009, 0.009, 0.009, 0.0045], 5, 'MetalDark')
    s.done('Corpo')
    g = Sketch()
    g.blob((0, 0, 1.374), (0.055, 0.055, 0.024), 'Ember', 5, 0.2)
    g.blob((0.012, 0.008, 1.39), (0.032, 0.03, 0.016), 'Fire', 9, 0.2)
    g.done('Brilho')
    f = Sketch()
    flame(f, (0, 0, 1.375), 0.2, 0.36, (0.02, 0), 2)
    f.done('Chamas')
    empty('Fogo', (0, 0, 1.355))
    empty('Luz', (0, 0, 1.66))
    export('LUZ/tocha_chao')


def storm_lantern(s, g, d, base, scale, paint='HullRed', handle=True):
    x, y, z = base
    k = scale

    def at(height): return z + height * k

    def shape(profile): return [(r * k, h * k, c) for r, h, c in profile]
    place = Matrix.Translation(base)
    s.lathe(shape([(0.086, 0.0, 'MetalDark'), (0.092, 0.006, 'MetalDark'), (0.092, 0.018, 'MetalDark'), (0.1, 0.026, paint), (0.103, 0.05, paint), (0.094, 0.072, paint), (0.068, 0.084, paint), (0.046, 0.088, 'BrassDark'), (0.046, 0.1, 'Brass'), (0.056, 0.104, 'Brass'), (0.056, 0.116, 'Brass'), (0.03, 0.12, 'BrassDark')]), 12, place)
    s.lathe(shape([(0.018, 0.0, 'Brass'), (0.021, 0.004, 'Brass'), (0.021, 0.016, 'Brass'), (0.014, 0.02, 'Brass')]), 8, Matrix.Translation((x + 0.062 * k, y, at(0.074))) @ spin('Y', 24).to_4x4())
    s.lathe(shape([(0.05, 0.262, 'BrassDark'), (0.062, 0.268, paint), (0.067, 0.28, paint), (0.058, 0.3, paint), (0.044, 0.312, 'MetalDark'), (0.044, 0.33, 'MetalDark'), (0.074, 0.334, paint), (0.07, 0.348, paint), (0.03, 0.37, paint), (0.0, 0.374, paint)]), 12, place)
    for side in (-1, 1):
        points = [(x + side * 0.088 * k, y, at(0.05)), (x + side * 0.112 * k, y, at(0.075)), (x + side * 0.116 * k, y, at(0.15)), (x + side * 0.114 * k, y, at(0.24)), (x + side * 0.094 * k, y, at(0.285)), (x + side * 0.05 * k, y, at(0.292))]
        s.tube(curve(points, 3), 0.0105 * k, 6, paint)
    for h, r in ((0.158, 0.076), (0.232, 0.071)): s.ring((x, y, at(h)), r * k, 0.0042 * k, 'MetalDark', 12, 4)
    for i in range(4):
        angle = math.tau * (i + 0.5) / 4
        out = Vector((math.cos(angle), math.sin(angle), 0))
        s.tube([Vector((x, y, at(0.112))) + out * 0.056 * k, Vector((x, y, at(0.158))) + out * 0.076 * k, Vector((x, y, at(0.2))) + out * 0.081 * k, Vector((x, y, at(0.232))) + out * 0.071 * k, Vector((x, y, at(0.27))) + out * 0.052 * k], 0.0038 * k, 4, 'MetalDark')
    if handle:
        points = []
        for i in range(11):
            angle = math.pi * i / 10
            points.append((x - math.cos(angle) * 0.108 * k, y, at(0.272) + math.sin(angle) * 0.2 * k))
        s.tube(points, 0.0055 * k, 5, 'MetalPlateDark')
        s.tube([(x - 0.036 * k, y, at(0.4715)), (x + 0.036 * k, y, at(0.4715))], 0.0125 * k, 6, 'WoodDark')
    glass = [(0.045, 0.116), (0.063, 0.142), (0.071, 0.172), (0.067, 0.206), (0.053, 0.24), (0.046, 0.266)]
    warm = ['HotSpark', 'HotSpark', 'Flash', 'Flash', 'HotSpark', 'Fire']
    g.lathe([(r * k, h * k, c) for (r, h), c in zip(glass, warm)], 12, place, (False, False))
    d.lathe([(r * k - 0.0052, h * k, 'Glass') for r, h in glass], 12, place, (False, False))


def core(name, base, scale):
    c = Sketch()
    k = scale
    c.lathe([(0.012 * k, 0.0, 'Fire'), (0.022 * k, 0.018 * k, 'Flash'), (0.019 * k, 0.04 * k, 'Flash'), (0.0, 0.082 * k, 'Flash')], 7, Matrix.Translation(base), (True, False))
    return c.done(name)


def table_lantern():
    reset()
    s, g, d = Sketch(), Sketch(), Sketch()
    storm_lantern(s, g, d, (0, 0, 0), 1.12)
    s.done('Corpo')
    g.done('Vidro')
    d.done('Apagado')
    core('Brilho', (0, 0, 0.142), 1.12)
    empty('Luz', (0, 0, 0.5))
    export('LUZ/lampiao_mesa')


def house_lantern(s, g, d, top, scale):
    x, y, z = top
    k = scale
    sides = 6
    place = Matrix.Translation(top)

    def shape(profile): return [(r * k, h * k, c) for r, h, c in profile]
    s.lathe(shape([(0.0, 0.0, 'MetalDark'), (0.03, -0.004, 'MetalDark'), (0.034, -0.02, 'MetalDark'), (0.03, -0.034, 'MetalDark'), (0.05, -0.044, 'MetalDark'), (0.135, -0.094, 'MetalPlateDark'), (0.15, -0.1, 'MetalDark'), (0.15, -0.114, 'MetalDark'), (0.116, -0.118, 'MetalDark')])[::-1], sides, place, (True, False))
    for i in range(sides):
        low, high = [Vector((math.cos(math.tau * i / sides) * r * k, math.sin(math.tau * i / sides) * r * k, h * k)) + Vector(top) for r, h in ((0.092, -0.325), (0.118, -0.112))]
        s.tube([low, high], 0.0092 * k, 4, 'MetalDark')
    s.lathe(shape([(0.0, -0.392, 'Brass'), (0.014, -0.384, 'Brass'), (0.018, -0.372, 'Brass'), (0.012, -0.36, 'Brass'), (0.05, -0.352, 'MetalDark'), (0.1, -0.338, 'MetalPlateDark'), (0.108, -0.332, 'MetalDark'), (0.108, -0.318, 'MetalDark'), (0.09, -0.316, 'MetalDark')]), sides, place, (False, True))
    for h, r in ((-0.218, 0.1055),):
        for i in range(sides):
            a, b = [Vector((math.cos(math.tau * j / sides) * r * k, math.sin(math.tau * j / sides) * r * k, h * k)) + Vector(top) for j in (i, i + 1)]
            s.tube([a, b], 0.0055 * k, 4, 'MetalDark')
    s.lathe(shape([(0.026, -0.316, 'Paper'), (0.026, -0.262, 'Paper'), (0.018, -0.256, 'Paper')]), 7, place, (False, True))
    panes = [(0.0875, -0.316), (0.1115, -0.118)]
    glow = [(0.0875, -0.316, 'HotSpark'), (0.0915, -0.284, 'HotSpark'), (0.1, -0.214, 'Flash'), (0.1065, -0.158, 'HotSpark'), (0.1115, -0.118, 'Fire')]
    g.lathe([(r * k, h * k, c) for r, h, c in glow], sides, place, (False, False))
    d.lathe([(r * k - 0.006, h * k, 'Glass') for r, h in panes], sides, place, (False, False))


def chain(s, top, links, size, color='MetalPlateDark'):
    x, y, z = top
    for i in range(links):
        center = Vector((x, y, z - size * 0.62 - i * size * 1.02))
        turn = spin('Z', 90 if i % 2 else 0)
        points = []
        for j in range(8):
            angle = math.tau * j / 8
            points.append(center + turn @ Vector((math.cos(angle) * size * 0.36, 0, math.sin(angle) * size * 0.66)))
        s.tube(points, size * 0.115, 5, color, True)
    return z - links * size * 1.02 - size * 0.24


def ceiling_lantern():
    reset()
    m = Sketch()
    m.lathe([(0.052, -0.045, 'MetalDark'), (0.084, -0.02, 'MetalDark'), (0.09, 0.0, 'MetalDark')], 10)
    for i in range(3):
        angle = math.tau * (i + 0.25) / 3
        m.rivet((math.cos(angle) * 0.068, math.sin(angle) * 0.068, -0.031), (math.cos(angle) * 0.6, math.sin(angle) * 0.6, -1), 0.0105, 'MetalLight')
    m.tube(curve([(0, 0, -0.04), (0, 0, -0.062), (0.018, 0, -0.082), (0, 0, -0.1), (-0.017, 0, -0.084)], 3), 0.0075, 5, 'MetalLight')
    m.done('Corpo')
    s, g, d = Sketch(), Sketch(), Sketch()
    low = chain(s, (0, 0, -0.082), 3, 0.066)
    s.ring((0, 0, low - 0.004), 0.026, 0.0065, 'MetalLight', 9, 4, spin('X', 90))
    top = (0, 0, low - 0.026)
    house_lantern(s, g, d, top, 1.18)
    pivot = Vector((0, 0, -0.09))
    made = [s.done('Pendente'), g.done('Vidro'), d.done('Apagado'), core('Brilho', (0, 0, top[2] - 0.258 * 1.18), 1.1)]
    for obj in made: hang(obj, pivot)
    empty('Luz', (0, 0, top[2] - 0.2))
    export('LUZ/lampiao_teto')


def hang(obj, pivot):
    for v in obj.data.vertices: v.co -= pivot
    obj.location = pivot
    bpy.context.view_layer.update()


def lamp_post():
    reset()
    s = Sketch()
    s.box((0, 0, 1.27), (0.15, 0.15, 2.54), 'WoodDark', 0.022)
    s.box((0, 0, 2.555), (0.2, 0.2, 0.045), 'BarkDark', 0.012)
    s.box((0, 0, 2.605), (0.15, 0.15, 0.07), 'BarkDark', 0.012, None, (0.25, 0.25))
    for i in range(4):
        turn = spin('Z', i * 90)
        s.box(turn @ Vector((0, -0.105, 0.2)), (0.1, 0.075, 0.4), 'WoodLight', 0.014, turn @ spin('X', -9))
    for i in range(7):
        angle = math.tau * (i + 0.3) / 7
        s.blob((math.cos(angle) * 0.225, math.sin(angle) * 0.225, 0.045), (0.105, 0.09, 0.075), ('RockMid', 'RockDark', 'RockLight')[i % 3], i + 2, 0.18)
    s.box((0, -0.36, 2.34), (0.09, 0.92, 0.095), 'WoodLight', 0.014)
    s.box((0, -0.27, 2.09), (0.07, 0.62, 0.07), 'WoodLight', 0.012, spin('X', -45))
    s.box((0, -0.801, 2.34), (0.104, 0.05, 0.109), 'MetalDark', 0.008)
    for x in (-1, 1):
        s.rivet((x * 0.0745, 0.0, 2.34), (x, 0, 0), 0.02, 'MetalLight')
    for z in (1.62, 1.655, 1.69): s.ring((0, 0, z), 0.0985, 0.0165, 'Rope', 8, 5)
    s.tube(curve([(0, -0.68, 2.295), (0, -0.68, 2.262), (0.02, -0.68, 2.238), (0, -0.68, 2.218), (-0.02, -0.68, 2.236)], 3), 0.0085, 5, 'MetalPlateDark')
    s.done('Corpo')
    p, g, d = Sketch(), Sketch(), Sketch()
    storm_lantern(p, g, d, (0, -0.68, 1.53), 1.5, 'HullRed', True)
    pivot = Vector((0, -0.68, 2.24))
    made = [p.done('Pendente'), g.done('Vidro'), d.done('Apagado'), core('Brilho', (0, -0.68, 1.53 + 0.128 * 1.5), 1.5)]
    for obj in made: hang(obj, pivot)
    empty('Luz', (0, -0.68, 1.82))
    export('LUZ/poste_madeira')


def brazier():
    reset()
    s = Sketch()
    s.lathe([(0.0, 0.44, 'Soot'), (0.13, 0.452, 'MetalDark'), (0.26, 0.52, 'MetalDark'), (0.335, 0.62, 'MetalDark'), (0.36, 0.7, 'MetalDark'), (0.385, 0.704, 'MetalPlateDark'), (0.392, 0.728, 'MetalPlateDark'), (0.37, 0.746, 'MetalPlateDark'), (0.342, 0.738, 'MetalPlateDark'), (0.315, 0.66, 'Soot'), (0.0, 0.64, 'Soot')], 12, None, (False, False))
    for i in range(12):
        angle = math.tau * (i + 0.5) / 12
        if i % 2: s.rivet((math.cos(angle) * 0.382, math.sin(angle) * 0.382, 0.716), (math.cos(angle), math.sin(angle), 0), 0.0135, 'MetalLight')
    for i in range(3):
        turn = spin('Z', 90 + i * 120)
        points = [turn @ Vector(p) for p in ((0.352, 0, 0.69), (0.4, 0, 0.56), (0.325, 0, 0.36), (0.3, 0, 0.2), (0.365, 0, 0.055), (0.43, 0, 0.022))]
        s.tube(curve(points, 3), [0.024] * 13 + [0.023, 0.021, 0.019], 6, 'MetalDark')
        s.blob(turn @ Vector((0.442, 0, 0.026)), (0.038, 0.034, 0.026), 'MetalPlateDark', i, 0.0)
        tip = [turn @ Vector(p) for p in ((0.378, 0, 0.72), (0.41, 0, 0.79), (0.392, 0, 0.86), (0.35, 0, 0.875), (0.345, 0, 0.84))]
        s.tube(curve(tip, 3), [0.017] * 7 + [0.015, 0.0135, 0.012, 0.0105, 0.009, 0.008], 6, 'MetalDark')
    s.ring((0, 0, 0.215), 0.297, 0.0145, 'MetalPlateDark', 15, 5)
    for i in range(3):
        turn = spin('Z', 90 + i * 120)
        s.tube([turn @ Vector((0.29, 0, 0.215)), Vector((0, 0, 0.215))], 0.012, 5, 'MetalPlateDark')
    s.lathe([(0.04, 0.2, 'MetalDark'), (0.05, 0.208, 'MetalDark'), (0.05, 0.222, 'MetalDark'), (0.04, 0.23, 'MetalDark')], 8)
    for i in range(9):
        angle = i * 2.399
        reach = 0.05 + 0.024 * i
        s.blob((math.cos(angle) * reach, math.sin(angle) * reach, 0.665 + 0.012 * (i % 3)), (0.058, 0.05, 0.04), 'Soot' if i % 3 else 'Black', i + 20, 0.24)
    for i in range(4):
        turn = spin('Z', 20 + i * 90)
        a, b = turn @ Vector((-0.27, 0.05, 0.705)), turn @ Vector((0.12, -0.02, 0.835 + 0.012 * i))
        s.tube([a, (a + b) / 2 + Vector((0, 0, 0.012)), b], [0.042, 0.04, 0.034], 7, 'BarkDark' if i % 2 else 'BarkLight')
    s.done('Corpo')
    g = Sketch()
    for i in range(10):
        angle = i * 2.399 + 0.9
        reach = 0.03 + 0.021 * i
        g.blob((math.cos(angle) * reach, math.sin(angle) * reach, 0.682 + 0.014 * (i % 2)), (0.044, 0.04, 0.03), 'Ember' if i % 3 else 'Fire', i + 40, 0.22)
    g.done('Brilho')
    f = Sketch()
    flame(f, (0, 0, 0.69), 0.36, 0.56, (0.03, 0), 1)
    flame(f, (0.13, 0.06, 0.69), 0.2, 0.32, (0.03, 0.02), 3)
    flame(f, (-0.12, -0.07, 0.69), 0.22, 0.38, (-0.03, 0), 5)
    f.done('Chamas')
    empty('Fogo', (0, 0, 0.72))
    empty('Luz', (0, 0, 1.55))
    export('LUZ/braseiro')


models = {'tocha_parede': wall_torch, 'tocha_chao': floor_torch, 'lampiao_mesa': table_lantern, 'lampiao_teto': ceiling_lantern, 'poste_madeira': lamp_post, 'braseiro': brazier}
asked = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
for key, build in models.items():
    if asked and key not in asked: continue
    build()
    hidden = [o for o in bpy.context.scene.objects if o.name in ('Apagado',)]
    for obj in hidden: obj.hide_render = True
    preview(os.path.join(root, 'shots/modelos/' + key + '.png'), angles=(25, 115, 205), size=560)
