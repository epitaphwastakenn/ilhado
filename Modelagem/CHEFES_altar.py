import sys, random
from ilhado_blender import *
import bmesh

styles = {
    'ilha': dict(stone='RockMid', light='RockLight', dark='RockDark', trim='RockDark', cap='MossRock', metal='MetalDark'),
    'tundra': dict(stone='SlateRock', light='TundraRock', dark='SlateDark', trim='IceDark', cap='Snow', metal='MetalDark'),
    'deserto': dict(stone='Sandstone', light='PaleRock', dark='RedRockDark', trim='SandstoneDark', cap='DesertSand', metal='Gold'),
}
ringRadius = 3.85
pillarHeight = 7.6


def finish(name, bm, colors, bevel=0.0, smooth=False, angle=40):
    mesh = bpy.data.meshes.new(name)
    bm.normal_update()
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    for color in colors: mesh.materials.append(swatch(color))
    for polygon in mesh.polygons: polygon.use_smooth = smooth
    if bevel > 0:
        modifier = obj.modifiers.new('chanfro', 'BEVEL')
        modifier.width = bevel
        modifier.segments = 1
        modifier.limit_method = 'ANGLE'
        modifier.angle_limit = math.radians(angle)
        modifier.harden_normals = False
    return obj


def prism(bm, points, low, high, color=0, inset=0.0, top=None):
    bottom = [bm.verts.new((x, y, low)) for x, y in points]
    cx = sum(p[0] for p in points) / len(points)
    cy = sum(p[1] for p in points) / len(points)
    upper = []
    for x, y in points:
        dx, dy = cx - x, cy - y
        length = math.hypot(dx, dy) or 1
        upper.append(bm.verts.new((x + dx / length * inset, y + dy / length * inset, high)))
    faces = [bm.faces.new(list(reversed(bottom)))]
    lid = bm.faces.new(upper)
    faces.append(lid)
    for i in range(len(points)):
        j = (i + 1) % len(points)
        faces.append(bm.faces.new((bottom[i], bottom[j], upper[j], upper[i])))
    for face in faces: face.material_index = color
    if top is not None: lid.material_index = top
    return faces


def ring(count, radius, turn=0.0):
    return [(math.cos(turn + i * math.tau / count) * radius, math.sin(turn + i * math.tau / count) * radius) for i in range(count)]


def wedge(inner, outer, start, end, gap, steps=2):
    points = []
    trim = gap / outer * 0.5
    for i in range(steps + 1):
        a = start + trim + (end - start - trim * 2) * i / steps
        points.append((math.cos(a) * (outer - gap * 0.5), math.sin(a) * (outer - gap * 0.5)))
    trim = gap / inner * 0.5
    for i in range(steps, -1, -1):
        a = start + trim + (end - start - trim * 2) * i / steps
        points.append((math.cos(a) * (inner + gap * 0.5), math.sin(a) * (inner + gap * 0.5)))
    return points


def base(style, seed):
    dice = random.Random(seed)
    bm = bmesh.new()
    prism(bm, ring(24, 5.35), -2.4, 0.06, 2, 0.1)
    prism(bm, ring(24, 4.86), 0.0, 0.34, 2)
    prism(bm, ring(24, 3.2), 0.3, 0.6, 2)
    count = 18
    for i in range(count):
        a = i * math.tau / count
        shade = dice.choice([0, 0, 1])
        prism(bm, wedge(4.3, 5.3, a, a + math.tau / count, 0.07), 0.0, 0.2 + dice.uniform(-0.025, 0.02), shade, 0.02)
    count = 15
    for i in range(count):
        a = i * math.tau / count + 0.1
        middle = math.degrees(a + math.pi / count + math.pi / 2) % 120
        if min(middle, 120 - middle) < 9: continue
        shade = dice.choice([0, 0, 0, 1])
        prism(bm, wedge(3.12, 4.72, a, a + math.tau / count, 0.07), 0.2, 0.42 + dice.uniform(-0.02, 0.02), shade, 0.02)
    count = 12
    for i in range(count):
        a = i * math.tau / count
        prism(bm, wedge(1.35, 3.1, a + (0.065 if i % 4 == 1 else 0), a + math.tau / count - (0.065 if i % 4 == 0 else 0), 0.07), 0.5, 0.68 + dice.uniform(-0.015, 0.015), dice.choice([0, 1, 0]), 0.02)
    for i in range(9):
        a = dice.uniform(0, math.tau)
        distance = dice.uniform(5.3, 6.1)
        size = dice.uniform(0.22, 0.5)
        chunk = [(math.cos(a) * distance + math.cos(t + a) * size * dice.uniform(0.7, 1.1), math.sin(a) * distance + math.sin(t + a) * size * dice.uniform(0.7, 1.1)) for t in [k * math.tau / 5 for k in range(5)]]
        prism(bm, chunk, -0.7, size * dice.uniform(0.35, 0.7), dice.choice([0, 2]), size * 0.22)
    return finish('Base', bm, [style['stone'], style['light'], style['dark']], 0.035)


def drift(bm, x, y, z, width, depth, height, turn, color):
    rows = []
    for level, share in ((0.0, 1.0), (0.55, 0.78), (1.0, 0.34)):
        rows.append([bm.verts.new((x + math.cos(turn) * math.cos(t) * width * share - math.sin(turn) * math.sin(t) * depth * share, y + math.sin(turn) * math.cos(t) * width * share + math.cos(turn) * math.sin(t) * depth * share, z + level * height)) for t in [k * math.tau / 9 for k in range(9)]])
    for a, b in zip(rows, rows[1:]):
        for i in range(9): bm.faces.new((a[i], a[(i + 1) % 9], b[(i + 1) % 9], b[i])).material_index = color
    bm.faces.new(rows[-1]).material_index = color


def dressing(style, seed):
    dice = random.Random(seed + 5)
    bm = bmesh.new()
    for i in range(10):
        a = i * math.tau / 10 + dice.uniform(-0.2, 0.2)
        level, distance = dice.choice([(0.14, 4.95), (0.14, 5.0), (0.36, 4.5), (-0.05, 5.5)])
        drift(bm, math.cos(a) * distance, math.sin(a) * distance, level, dice.uniform(0.22, 0.4), dice.uniform(0.45, 1.0), dice.uniform(0.09, 0.17), a, 0)
    return finish('Cobertura', bm, [style['cap']], 0, True)


def channels():
    bm = bmesh.new()
    for i in range(3):
        a = -math.pi / 2 + i * math.tau / 3
        for start, end, low, high, width in ((1.05, 3.2, 0.55, 0.665, 0.1), (3.12, 3.6, 0.35, 0.45, 0.1)):
            side = Vector((-math.sin(a), math.cos(a))) * width
            way = Vector((math.cos(a), math.sin(a)))
            points = [way * start - side, way * end - side, way * end + side, way * start + side]
            prism(bm, [(p.x, p.y) for p in points], low, high)
    for radius, level in ((3.1, 0.62),):
        for i in range(36):
            a, b = i * math.tau / 36, (i + 1) * math.tau / 36
            points = [(math.cos(a) * (radius - 0.045), math.sin(a) * (radius - 0.045)), (math.cos(a) * (radius + 0.045), math.sin(a) * (radius + 0.045)), (math.cos(b) * (radius + 0.045), math.sin(b) * (radius + 0.045)), (math.cos(b) * (radius - 0.045), math.sin(b) * (radius - 0.045))]
            prism(bm, points, 0.5, level)
    return finish('Canais', bm, ['Magic'])


def spine(t):
    lean = 0.32 * math.sin(t * math.pi) * -1 + 1.95 * t ** 2.3
    return Vector((0, lean, 0.3 + pillarHeight * t))


def frame(t):
    ahead = (spine(min(1, t + 0.01)) - spine(max(0, t - 0.01))).normalized()
    side = Vector((1, 0, 0))
    return side, ahead.cross(side).normalized() * -1, ahead


def girth(t):
    width = 0.86 * (1 - t) ** 0.75 + 0.22
    depth = 0.68 * (1 - t) ** 0.7 + 0.19
    return width, depth


profile = [(-1, -0.45), (-0.55, -1), (0.55, -1), (1, -0.45), (1, 0.55), (0.5, 1), (-0.5, 1), (-1, 0.55)]


def section(bm, t, scale=1.0, shift=0.0):
    side, inward, ahead = frame(t)
    width, depth = girth(t)
    origin = spine(t) + ahead * shift
    return [bm.verts.new(origin + side * (x * width * scale) + inward * (y * depth * scale)) for x, y in profile]


def tube(bm, rows, color, cap=True):
    for a, b in zip(rows, rows[1:]):
        for i in range(len(a)):
            j = (i + 1) % len(a)
            bm.faces.new((a[i], a[j], b[j], b[i])).material_index = color
    if not cap: return
    bm.faces.new(list(reversed(rows[0]))).material_index = color
    bm.faces.new(rows[-1]).material_index = color


def pillar(style, seed):
    dice = random.Random(seed + 9)
    bm = bmesh.new()
    cuts = [0.0, 0.17, 0.33, 0.48, 0.62, 0.75, 0.87, 1.0]
    for i, (a, b) in enumerate(zip(cuts, cuts[1:])):
        swell = 1.0 + (0.035 if i % 2 == 0 else -0.02)
        tube(bm, [section(bm, a + 0.006, swell), section(bm, (a + b) / 2, swell * 1.015), section(bm, b - 0.006, swell)], 0 if i % 3 else 1)
    tube(bm, [section(bm, 0.0, 0.86), section(bm, 0.5, 0.86), section(bm, 0.985, 0.86)], 2)
    foot = [(-1.25, -0.95), (-0.8, -1.3), (0.8, -1.3), (1.25, -0.95), (1.25, 0.8), (0.8, 1.15), (-0.8, 1.15), (-1.25, 0.8)]
    prism(bm, [(x * 0.92, y * 0.8) for x, y in foot], -2.2, 0.55, 2, 0.06)
    prism(bm, [(x * 0.82, y * 0.7) for x, y in foot], 0.5, 0.82, 0, 0.05)
    for t in (0.335, 0.755):
        tube(bm, [section(bm, t - 0.022, 1.13), section(bm, t, 1.2), section(bm, t + 0.022, 1.13)], 3)
    for side in (-1, 1):
        rows = []
        for k in range(5):
            u = k / 4
            t = 0.86 + 0.14 * u
            right, inward, ahead = frame(t)
            width, depth = girth(t)
            center = spine(t) + right * side * (width * 0.75 + 0.42 * math.sin(u * math.pi * 0.62)) + ahead * (0.1 + u * 0.95)
            size = 0.17 * (1 - u) + 0.035
            rows.append([bm.verts.new(center + right * x * size + inward * y * size * 1.2) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
        tube(bm, rows, 3)
    return finish('Pilar', bm, [style['stone'], style['light'], style['dark'], style['metal']], 0.03)


def stroke(bm, face, t0, x0, t1, x1, thick):
    def place(t, x, out):
        side, inward, ahead = frame(t)
        width, depth = girth(t)
        return spine(t) + side * x * width + inward * (depth * 1.05 * face + out * face)
    a, b = place(t0, x0, 0), place(t1, x1, 0)
    way = (b - a).normalized()
    side, inward, ahead = frame((t0 + t1) / 2)
    across = way.cross(inward).normalized() * thick
    low = [a - way * thick * 0.6 - across, b + way * thick * 0.6 - across, b + way * thick * 0.6 + across, a - way * thick * 0.6 + across]
    out = inward * face * 0.045
    lower = [bm.verts.new(p - out) for p in low]
    upper = [bm.verts.new(p + out) for p in low]
    faces = [upper if face > 0 else list(reversed(upper))]
    for i in range(4):
        j = (i + 1) % 4
        faces.append([lower[i], lower[j], upper[j], upper[i]])
    for item in faces: bm.faces.new(item)


glyphs = [
    [(0.0, -0.34, 1.0, -0.34), (0.0, 0.34, 1.0, 0.34), (0.5, -0.34, 0.75, 0.34)],
    [(0.0, 0.0, 1.0, 0.0), (0.72, 0.0, 0.42, 0.36), (0.72, 0.0, 0.42, -0.36)],
    [(0.0, -0.32, 0.5, 0.32), (0.5, 0.32, 1.0, -0.32), (0.18, 0.3, 0.82, 0.3)],
    [(0.0, 0.0, 0.42, 0.0), (0.42, 0.0, 1.0, 0.34), (0.42, 0.0, 1.0, -0.34)],
]


def runes():
    bm = bmesh.new()
    for face in (1, -1):
        for k, (low, high) in enumerate(((0.17, 0.29), (0.38, 0.49), (0.53, 0.63), (0.66, 0.73))):
            for t0, x0, t1, x1 in glyphs[(k + (0 if face > 0 else 1)) % 4]:
                stroke(bm, face, low + (high - low) * t0, x0, low + (high - low) * t1, x1, 0.052)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return finish('Runas', bm, ['Magic'])


def crystal():
    bm = bmesh.new()
    levels = ((-0.72, 0.02), (-0.2, 0.27), (0.28, 0.33), (1.05, 0.02))
    rows = [[bm.verts.new((math.cos(i * math.tau / 6 + 0.26 * n) * radius, math.sin(i * math.tau / 6 + 0.26 * n) * radius, z)) for i in range(6)] for n, (z, radius) in enumerate(levels)]
    tube(bm, rows, 0)
    obj = finish('Cristal', bm, ['Magic'])
    side, inward, ahead = frame(1.0)
    obj.location = spine(1.0) + ahead * 0.98
    return obj


def pedestal(style):
    bm = bmesh.new()
    tube(bm, [[bm.verts.new((x, y, z)) for x, y in ring(8, r, math.pi / 8)] for z, r in ((0.5, 1.12), (0.82, 1.06), (0.9, 0.7), (1.35, 0.56), (1.62, 0.72), (1.78, 1.02), (1.98, 1.06))], 0, False)
    tube(bm, [[bm.verts.new((x, y, z)) for x, y in ring(8, r, math.pi / 8)] for z, r in ((1.98, 1.06), (2.0, 0.86), (1.86, 0.8))], 1, False)
    for i in range(8):
        a = i * math.tau / 8
        x, y = math.cos(a) * 0.95, math.sin(a) * 0.95
        prism(bm, [(x + math.cos(a + t) * 0.12, y + math.sin(a + t) * 0.12) for t in (0.8, 2.36, 3.92, 5.5)], 1.7, 2.16, 2, 0.05)
    return finish('Pedestal', bm, [style['stone'], style['dark'], style['metal']], 0.025)


def core():
    bm = bmesh.new()
    prism(bm, ring(8, 0.82, math.pi / 8), 1.8, 1.9)
    for i in range(4):
        a = i * math.tau / 4 + math.pi / 4
        x, y = math.cos(a), math.sin(a)
        side = Vector((-y, x)) * 0.06
        points = [(x * 0.52 - side.x, y * 0.52 - side.y), (x * 0.70 - side.x, y * 0.70 - side.y), (x * 0.70 + side.x, y * 0.70 + side.y), (x * 0.52 + side.x, y * 0.52 + side.y)]
        prism(bm, points, 0.92, 1.3)
    return finish('Nucleo', bm, ['Magic'])


for index, (name, style) in enumerate(styles.items()):
    reset()
    parts = [base(style, index), dressing(style, index), channels(), pillar(style, index), runes(), crystal(), pedestal(style), core()]
    export('CHEFES/altar_' + name, parts)
    for obj in parts:
        if obj.name not in ('Pilar', 'Runas', 'Cristal'): continue
        for k in range(3):
            twin = obj.copy() if k else obj
            if k: bpy.context.scene.collection.objects.link(twin)
            twin.matrix_world = Matrix.Rotation(math.tau / 3 * k, 4, 'Z') @ Matrix.Translation((0, -ringRadius, 0)) @ Matrix.Translation(obj.location if not k else crystalHome if obj.name == 'Cristal' else (0, 0, 0))
            if k == 0 and obj.name == 'Cristal': crystalHome = tuple(twin.matrix_world.translation - Vector((0, -ringRadius, 0)))
    preview(os.path.join(root, 'shots/altar_' + name + '.png'), (15, 75), 16, 900, zoom=1.25)
