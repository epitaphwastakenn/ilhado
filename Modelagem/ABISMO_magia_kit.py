import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *
import random

folder = os.path.join(root, 'shots', 'modelos')
os.makedirs(folder, exist_ok=True)
photos = '--fotos' in sys.argv


def mix(a, b, t): return a + (b - a) * t


def smooth(t):
    t = max(0.0, min(1.0, t))
    return t * t * (3 - 2 * t)


def shot(name, eye, target, fov=None, width=None, up=(0, 1, 0), size=(760, 760), cave=False):
    scene = studio(size, (0.018, 0.035, 0.055) if cave else (0.36, 0.43, 0.5), 1.0 if cave else 0.75)
    if cave: made = [light('SUN', 0.9, (math.radians(48), 0, math.radians(35)), (0.55, 0.85, 1.0)), light('SUN', 0.35, (math.radians(65), 0, math.radians(215)), (1.0, 0.7, 0.4))]
    else: made = [light('SUN', 3.0, (math.radians(48), 0, math.radians(35))), light('SUN', 1.0, (math.radians(65), 0, math.radians(215)))]
    data = bpy.data.cameras.new('camera')
    if width:
        data.type = 'ORTHO'
        data.ortho_scale = width * 0.001
    else:
        data.sensor_fit = 'VERTICAL'
        data.angle_y = math.radians(fov)
    data.clip_start, data.clip_end = 0.005, 50
    camera = bpy.data.objects.new('camera', data)
    a, b = flip @ (Vector(eye) * 0.001), flip @ (Vector(target) * 0.001)
    ahead = (b - a).normalized()
    top = (flip.to_3x3() @ Vector(up)).normalized()
    side = ahead.cross(top).normalized()
    top = side.cross(ahead)
    camera.matrix_world = Matrix.Translation(a) @ Matrix((side, top, -ahead)).transposed().to_4x4()
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.filepath = os.path.join(folder, name + '.png')
    bpy.ops.render.render(write_still=True)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
    print('FOTO', name)


def arc(center, radius, start, end, steps, plane='xz'):
    out = []
    for i in range(steps + 1):
        a = math.radians(mix(start, end, i / steps))
        x, y = math.cos(a) * radius, math.sin(a) * radius
        out.append(Vector(center) + (Vector((x, 0, y)) if plane == 'xz' else Vector((x, y, 0)) if plane == 'xy' else Vector((0, x, y))))
    return out


def hoop(p, color, center, radius, width, depth, axis=(0, 0, 1), sides=40, start=0, end=360, edge=None):
    bm = bmesh.new()
    turn = Vector((0, 0, 1)).rotation_difference(Vector(axis).normalized()).to_matrix().to_4x4()
    whole = abs(end - start) >= 359.9
    rings = []
    count = sides if whole else sides + 1
    for i in range(count):
        a = math.radians(mix(start, end, i / sides))
        ahead = Vector((math.cos(a), math.sin(a), 0))
        ring = []
        for r, z in ((radius - width / 2, -depth / 2), (radius + width / 2, -depth / 2), (radius + width / 2, depth / 2), (radius - width / 2, depth / 2)): ring.append(bm.verts.new(ahead * r + Vector((0, 0, z))))
        rings.append(ring)
    face_color, edge_color = p.color(color), p.color(edge or color)
    for i in range(count if whole else count - 1):
        a, b = rings[i], rings[(i + 1) % count]
        for k in range(4): bm.faces.new((a[k], a[(k + 1) % 4], b[(k + 1) % 4], b[k])).material_index = edge_color if k % 2 else face_color
    if not whole:
        bm.faces.new(rings[0]).material_index = face_color
        bm.faces.new(rings[-1]).material_index = face_color
    bmesh.ops.transform(bm, matrix=Matrix.Translation(Vector(center)) @ turn, verts=bm.verts)
    p.merge(bm)


def quartz(p, colors, base, axis, radius, length, sides=6, tip=0.34, root=0.12, lean=0.18, squash=1.0, seed=1, waist=1.0):
    rng = random.Random(seed)
    bm = bmesh.new()
    turn = Vector((0, 0, 1)).rotation_difference(Vector(axis).normalized()).to_matrix().to_4x4()
    spin01 = rng.random() * math.tau
    lows, highs = [], []
    for i in range(sides):
        a = math.tau * i / sides + spin01 + (rng.random() - 0.5) * 0.22
        r = radius * (0.9 + 0.2 * rng.random())
        x, y = math.cos(a) * r, math.sin(a) * r * squash
        lows.append(bm.verts.new((x * waist, y * waist, length * root * (0.75 + 0.5 * rng.random()))))
        highs.append(bm.verts.new((x, y, length * (1 - tip) * (0.93 + 0.14 * rng.random()))))
    foot = bm.verts.new((0, 0, 0))
    top = bm.verts.new((radius * lean * (rng.random() - 0.5) * 2, radius * lean * (rng.random() - 0.5) * 2, length))
    for i in range(sides):
        j = (i + 1) % sides
        shade = colors[(i * 2 + (i // 3)) % len(colors)]
        bm.faces.new((lows[i], lows[j], highs[j], highs[i])).material_index = p.color(shade)
        bm.faces.new((highs[i], highs[j], top)).material_index = p.color(colors[(i + 1) % len(colors)])
        bm.faces.new((lows[j], lows[i], foot)).material_index = p.color(colors[(i + 2) % len(colors)])
    bmesh.ops.transform(bm, matrix=Matrix.Translation(Vector(base)) @ turn, verts=bm.verts)
    p.merge(bm)


def leaf(p, color, base, ahead, up, length, width, thick=3.0, curl=0.0, edge=None):
    base, ahead, up = Vector(base), Vector(ahead).normalized(), Vector(up).normalized()
    side = ahead.cross(up).normalized()
    up = side.cross(ahead).normalized()
    bm = bmesh.new()
    rows = []
    for t, w in ((0.0, 0.16), (0.22, 0.74), (0.45, 1.0), (0.72, 0.66), (1.0, 0.03)):
        middle = base + ahead * (length * t) + up * (curl * t * t)
        half = width * 0.5 * w
        rows.append([bm.verts.new(middle - side * half), bm.verts.new(middle + up * thick * (0.4 + 0.6 * w)), bm.verts.new(middle + side * half), bm.verts.new(middle - up * thick * 0.35 * w)])
    a, b = p.color(color), p.color(edge or color)
    for i in range(1, len(rows)):
        for k in range(4): bm.faces.new((rows[i - 1][k], rows[i - 1][(k + 1) % 4], rows[i][(k + 1) % 4], rows[i][k])).material_index = a if k < 2 else b
    bm.faces.new(rows[0]).material_index = a
    bm.faces.new(rows[-1]).material_index = a
    p.merge(bm)


def ribbon(p, color, path, widths, normal, thick=1.2, back=None):
    path = [Vector(v) for v in path]
    if not hasattr(widths, '__len__'): widths = [widths] * len(path)
    if len(widths) != len(path): widths = ramp(widths, len(path))
    bm = bmesh.new()
    rows = []
    for i, at in enumerate(path):
        ahead = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
        n = Vector(normal(i / (len(path) - 1)) if callable(normal) else normal)
        n = (n - ahead * n.dot(ahead)).normalized()
        side = ahead.cross(n)
        half = widths[i] / 2
        rows.append([bm.verts.new(at - side * half + n * thick / 2), bm.verts.new(at + side * half + n * thick / 2), bm.verts.new(at + side * half - n * thick / 2), bm.verts.new(at - side * half - n * thick / 2)])
    a, b = p.color(color), p.color(back or color)
    for i in range(1, len(rows)):
        for k in range(4): bm.faces.new((rows[i - 1][k], rows[i - 1][(k + 1) % 4], rows[i][(k + 1) % 4], rows[i][k])).material_index = b if k == 2 else a
    bm.faces.new(rows[0]).material_index = a
    bm.faces.new(rows[-1]).material_index = a
    p.merge(bm)


def wind(p, color, low, high, radius, turns, lift=2.2, core=None, bulge=0.0, seam=None):
    shape = lambda k: radius * (1 + bulge * math.sin(k * math.pi))
    if core: p.lathe([(low, 0, core), (low, radius * 0.94, core), ((low + high) / 2, shape(0.5) * 0.96, core), (high, radius * 0.94, core), (high, 0, core)], sides=12)
    pitch = (high - low) / (turns + 1)
    bm = bmesh.new()
    count = int(turns * 14)
    rows = []
    for i in range(count + 1):
        k = i / count
        a = k * turns * math.tau
        z, r = low + pitch * (0.5 + k * turns), shape(k)
        fade = min(1, i / 3, (count - i) / 3)
        ring = []
        for across, up in ((-0.5, -1.5), (-0.44, lift * 0.55), (-0.1, lift), (0.36, lift * 0.75), (0.5, -1.5)): ring.append(bm.verts.new((math.cos(a) * (r + up * fade), math.sin(a) * (r + up * fade), z + across * pitch)))
        rows.append(ring)
    main, line = p.color(color), p.color(seam or color)
    for i in range(1, len(rows)):
        for k in range(4): bm.faces.new((rows[i - 1][k], rows[i - 1][k + 1], rows[i][k + 1], rows[i][k])).material_index = line if k == 0 else main
    p.merge(bm)


def beads(p, color, points, radius, sides=6):
    for at in points: p.gem([color], at, radius, radius, radius, sides=sides, waist=radius * 0.35)
