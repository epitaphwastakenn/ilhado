import sys, random
from ilhado_blender import *
import bmesh

styles = {
    'ilha': dict(stone='RockMid', light='RockLight', dark='RockDark', cap='MossRock', metal='MetalDark', stud='Gold', extra='BarkDark', leaf='GrassDark'),
    'tundra': dict(stone='SlateRock', light='TundraRock', dark='SlateDark', cap='Snow', metal='MetalDark', stud='MetalLight', extra='Ice', leaf='IceDark'),
    'deserto': dict(stone='Sandstone', light='PaleRock', dark='RedRockDark', cap='DesertSand', metal='SandstoneDark', stud='Gold', extra='Gold', leaf='DesertSandDark'),
}
ringRadius = 3.85
pillarHeight = 7.6
haloRadius = 1.86
haloHeight = 6.25
cuts = [0.0, 0.15, 0.29, 0.42, 0.545, 0.66, 0.77, 0.88, 1.0]
profile = [(-1, -0.45), (-0.55, -1), (0.55, -1), (1, -0.45), (1, 0.55), (0.5, 1), (-0.5, 1), (-1, 0.55)]
foot = [(-1.25, -0.95), (-0.8, -1.3), (0.8, -1.3), (1.25, -0.95), (1.25, 0.8), (0.8, 1.15), (-0.8, 1.15), (-1.25, 0.8)]


class Layer:
    def __init__(self, name, pivot=(0, 0, 0)):
        self.name, self.pivot = name, Vector(pivot)
        self.points, self.faces, self.colors, self.soft = [], [], [], []

    def take(self, bm, color, smooth=False, paint=None):
        first = len(self.points)
        bm.verts.index_update()
        self.points += [v.co - self.pivot for v in bm.verts]
        for face in bm.faces:
            self.faces.append([first + v.index for v in face.verts])
            self.colors.append(paint(face) if paint else color)
            self.soft.append(smooth)
        bm.free()

    def build(self):
        mesh = bpy.data.meshes.new(self.name)
        mesh.from_pydata([tuple(p) for p in self.points], [], self.faces)
        obj = bpy.data.objects.new(self.name, mesh)
        obj.location = self.pivot
        bpy.context.scene.collection.objects.link(obj)
        names = sorted(set(self.colors))
        for name in names: mesh.materials.append(swatch(name))
        for polygon, color, soft in zip(mesh.polygons, self.colors, self.soft):
            polygon.material_index = names.index(color)
            polygon.use_smooth = soft
        mesh.update()
        return obj


def hull(points):
    bm = bmesh.new()
    for p in points: bm.verts.new(p)
    result = bmesh.ops.convex_hull(bm, input=bm.verts[:])
    loose = [v for v in bm.verts if not v.link_faces]
    if loose: bmesh.ops.delete(bm, geom=loose, context='VERTS')
    bmesh.ops.dissolve_limit(bm, angle_limit=math.radians(1.5), verts=bm.verts[:], edges=bm.edges[:])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    return bm


def solid(layer, points, color, bevel=0.03, chips=(), scar=None, floor=None):
    bm = hull(points)
    marks = []
    for point, normal in chips:
        cut = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=point, plane_no=normal, clear_outer=True)
        rim = [e for e in cut['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
        if not rim: continue
        bmesh.ops.contextual_create(bm, geom=rim)
        marks.append(Vector(normal).normalized())
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    if bevel > 0:
        edges = [e for e in bm.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > math.radians(18) and (floor is None or max(v.co.z for v in e.verts) > floor)]
        bmesh.ops.bevel(bm, geom=edges, offset=bevel, offset_type='OFFSET', segments=1, profile=0.5, affect='EDGES', clamp_overlap=True)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    bm.normal_update()

    def paint(face):
        if scar and any(face.normal.dot(m) > 0.985 for m in marks): return scar
        return color
    layer.take(bm, color, False, paint)


def tube(layer, rows, color, smooth=False):
    bm = bmesh.new()
    rings = [[bm.verts.new(p) for p in row] for row in rows]
    for a, b in zip(rings, rings[1:]):
        for i in range(len(a)): bm.faces.new((a[i], a[(i + 1) % len(a)], b[(i + 1) % len(a)], b[i]))
    bm.faces.new(rings[0])
    bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    layer.take(bm, color, smooth)


def ring(count, radius, z, turn=0.0): return [Vector((math.cos(turn + i * math.tau / count) * radius, math.sin(turn + i * math.tau / count) * radius, z)) for i in range(count)]


def arc(inner, outer, start, end, low, high, steps=2):
    points = []
    for i in range(steps + 1):
        a = start + (end - start) * i / steps
        for radius in (inner, outer):
            for z in (low, high): points.append(Vector((math.cos(a) * radius, math.sin(a) * radius, z)))
    return points


def slab(layer, dice, inner, outer, start, end, gap, low, high, color, scar, wear, steps=2):
    skew = gap * 0.5
    points = []
    for radius, z in ((inner + skew, low), (outer - skew, low), (inner + skew, high), (outer - skew, high)):
        trim = skew / radius
        for i in range(steps + 1):
            a = start + trim + (end - start - trim * 2) * i / steps
            points.append(Vector((math.cos(a) * radius, math.sin(a) * radius, z)))
    chips = []
    if dice.random() < wear:
        a = start + skew / outer if dice.random() < 0.5 else end - skew / outer
        way = Vector((math.cos(a), math.sin(a), 0))
        aside = Vector((-math.sin(a), math.cos(a), 0)) * (-1 if a < (start + end) / 2 else 1)
        corner = way * (outer - skew) + Vector((0, 0, high))
        normal = (way + aside * dice.uniform(0.5, 1.2) + Vector((0, 0, dice.uniform(0.7, 1.3)))).normalized()
        chips.append((corner - normal * dice.uniform(0.05, 0.1), normal))
    solid(layer, points, color, 0.028, chips, scar, low + 0.02)


def spine(t): return Vector((0, -0.32 * math.sin(t * math.pi) + 1.95 * t ** 2.3, 0.3 + pillarHeight * t))


def frame(t):
    ahead = (spine(min(1, t + 0.01)) - spine(max(0, t - 0.01))).normalized()
    side = Vector((1, 0, 0))
    return side, ahead.cross(side).normalized(), ahead


def girth(t):
    rest = max(0, 1 - t)
    return 0.86 * rest ** 0.75 + 0.22, 0.68 * rest ** 0.7 + 0.19


def section(t, scale=1.0, shift=0.0):
    side, inward, ahead = frame(t)
    width, depth = girth(t)
    origin = spine(t) + ahead * shift
    return [origin + side * (x * width * scale) + inward * (y * depth * scale) for x, y in profile]


def face_of(low, high, front):
    a, b = (6, 5) if front else (1, 2)
    corners = [low[a], low[b], high[b], high[a]]
    normal = (corners[1] - corners[0]).cross(corners[3] - corners[0]).normalized()
    if normal.y * (1 if front else -1) < 0: normal.negate()
    return corners, normal


def on_face(corners, u, v): return (corners[0].lerp(corners[1], u)).lerp(corners[3].lerp(corners[2], u), v)


glyphs = [
    [(0.12, 0.5, 0.5, 0.95), (0.5, 0.95, 0.88, 0.5), (0.88, 0.5, 0.5, 0.05), (0.5, 0.05, 0.12, 0.5), (0.5, 0.3, 0.5, 0.7)],
    [(0.5, 0.02, 0.5, 0.98), (0.5, 0.62, 0.12, 0.95), (0.5, 0.62, 0.88, 0.95), (0.18, 0.2, 0.82, 0.2)],
    [(0.15, 0.05, 0.15, 0.95), (0.85, 0.05, 0.85, 0.95), (0.15, 0.95, 0.85, 0.5), (0.15, 0.5, 0.85, 0.05)],
    [(0.5, 0.98, 0.1, 0.55), (0.5, 0.98, 0.9, 0.55), (0.5, 0.6, 0.1, 0.15), (0.5, 0.6, 0.9, 0.15), (0.5, 0.02, 0.5, 0.36)],
    [(0.1, 0.9, 0.9, 0.9), (0.9, 0.9, 0.1, 0.1), (0.1, 0.1, 0.9, 0.1), (0.28, 0.5, 0.72, 0.5)],
    [(0.2, 0.05, 0.5, 0.45), (0.8, 0.05, 0.5, 0.45), (0.5, 0.45, 0.5, 0.72), (0.18, 0.72, 0.82, 0.72), (0.32, 0.95, 0.68, 0.95)],
    [(0.12, 0.1, 0.12, 0.6), (0.12, 0.6, 0.5, 0.95), (0.5, 0.95, 0.88, 0.6), (0.88, 0.6, 0.88, 0.1), (0.5, 0.12, 0.5, 0.62)],
]


def rune(layer, corners, normal, glyph, thick, sunk, proud):
    for u0, v0, u1, v1 in glyph:
        a, b = on_face(corners, u0, v0), on_face(corners, u1, v1)
        way = (b - a).normalized()
        across = way.cross(normal).normalized() * thick
        points = []
        for base in (a - way * thick * 0.7, b + way * thick * 0.7):
            for s in (-1, 1): points += [base + across * s - normal * sunk, base + across * s * 0.8 + normal * proud]
        solid(layer, points, 'Magic', 0)


def tablet(stone, glow, low, high, front, color, glyph, wide, bottom, topmost):
    corners, normal = face_of(low, high, front)
    board = [on_face(corners, u, v) for u, v in ((0.5 - wide / 2, bottom), (0.5 + wide / 2, bottom), (0.5 + wide / 2, topmost), (0.5 - wide / 2, topmost))]
    solid(stone, [p - normal * 0.12 for p in board] + [p + normal * 0.045 for p in board], color, 0.02)
    inner = [p + normal * 0.045 for p in board]
    middle = sum(inner, Vector()) / 4
    height = (inner[3] - inner[0]).length
    width = (inner[1] - inner[0]).length
    size = min(height * 0.8, width * 0.98)
    up = (inner[3] + inner[2] - inner[0] - inner[1]).normalized()
    side = (inner[1] - inner[0]).normalized()
    square = [middle + side * x * size * 0.39 + up * y * size * 0.5 for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    rune(glow, square, normal, glyph, 0.034, 0.03, 0.018)


def crust(solids, name, points): solids.setdefault(name, []).extend(points)


def horn(index, style, dice, stone, glow, cover, solids):
    first = len(stone.points)
    hulls = {}
    low = [Vector((x * 0.96, y * 0.86, -1.6)) for x, y in foot] + [Vector((x * 0.93, y * 0.83, 0.62)) for x, y in foot]
    solid(stone, low, style['dark'], 0.05)
    hulls['pe'] = low
    collar = [Vector((x * 0.9, y * 0.79, 0.55)) for x, y in foot] + [Vector((x * 0.87, y * 0.75, 0.86)) for x, y in foot]
    solid(stone, collar, style['stone'], 0.04)
    hulls['pe'] = low + collar
    heel = [Vector((s * w, y, z)) for s in (-1, 1) for w, y, z in ((0.5, -1.42, -1.6), (0.5, -1.42, 0.5), (0.42, -1.18, 1.5), (0.42, -0.5, 2.05), (0.5, -0.4, -1.6))]
    solid(stone, heel, style['dark'], 0.05, [(Vector((0, -1.2, 1.46)), Vector((0.1, -0.9, 0.6)))], style['stone'])
    hulls['calcanhar'] = heel
    for i, (a, b) in enumerate(zip(cuts, cuts[1:])):
        swell = 1.0 + (0.035 if i % 2 == 0 else -0.015)
        lower, upper = section(a + 0.005, swell), section(b - 0.005, swell * (0.985 if i < 7 else 0.94))
        chips = []
        for _ in range(2 if i < 6 else 1):
            corner = dice.choice([0, 3, 4, 7, 1, 2])
            level, base = (upper, 1) if dice.random() < 0.6 else (lower, -1)
            side, inward, ahead = frame(b if base > 0 else a)
            center = spine(b if base > 0 else a)
            normal = ((level[corner] - center).normalized() + ahead * base * dice.uniform(0.35, 1.0)).normalized()
            chips.append((level[corner] - normal * dice.uniform(0.05, 0.13) * (1.2 - a * 0.7), normal))
        color = style['light'] if i in (2, 5) else style['stone']
        solid(stone, lower + upper, color, 0.035 if i < 6 else 0.022, chips, style['light'] if color != style['light'] else style['stone'])
        hulls['bloco%d' % i] = section(max(0, a - 0.012), swell) + section(min(1, b + 0.012), swell)
        if i in (1, 2, 3, 4, 5): tablet(stone, glow, lower, upper, True, style['dark'], glyphs[(i + index * 2) % 7], 0.98, 0.13, 0.87)
        if i in (2, 4): tablet(stone, glow, lower, upper, False, style['dark'], glyphs[(i + index * 3 + 1) % 7], 0.86, 0.13, 0.87)
        if i in (1, 3, 5, 6, 7):
            corners, normal = face_of(lower, upper, False)
            ahead = (upper[0] - lower[0]).normalized()
            reach = {1: 0.3, 3: 0.52, 5: 0.5, 6: 0.42, 7: 0.3}[i]
            thorn = [on_face(corners, u, v) - normal * 0.1 for u, v in ((0.16, 0.06), (0.84, 0.06), (0.7, 0.8), (0.3, 0.8))]
            waist = [on_face(corners, u, 0.62) + normal * reach * 0.55 + ahead * w for u, w in ((0.32, 0.0), (0.68, 0.0), (0.4, 0.2), (0.6, 0.2))]
            tip = on_face(corners, 0.5, 0.95) + normal * reach + ahead * reach * 0.75
            solid(stone, thorn + waist, style['dark'], 0.02)
            solid(stone, waist + [tip + Vector((0.02, 0, 0)), tip - Vector((0.02, 0, 0))], style['light'], 0.012)
            hulls['bloco%d' % i] += waist + [tip]
    core = [section(0.02 + 0.96 * k / 8, 0.88) for k in range(9)]
    tube(stone, core, style['dark'])
    for t, wide in ((0.29, 1.12), (0.66, 1.14), (0.985, 1.2)):
        band = section(t - 0.021, wide) + section(t + 0.021, wide)
        solid(stone, band, style['metal'], 0.022)
        side, inward, ahead = frame(t)
        width, depth = girth(t)
        for x, y in ((-0.99, 0.05), (0.99, 0.05), (-0.78, 0.8), (0.78, 0.8), (-0.8, -0.74), (0.8, -0.74)):
            center = spine(t) + side * x * width * wide + inward * y * depth * wide
            out = (side * x + inward * y * 0.9).normalized()
            across = ahead.cross(out)
            points = []
            for k in range(6):
                offset = across * math.cos(k * math.tau / 6) * 0.055 + ahead * math.sin(k * math.tau / 6) * 0.055
                points += [center + offset - out * 0.06, center + offset * 0.7 + out * 0.035]
            solid(stone, points, style['stud'], 0)
    side, inward, ahead = frame(1.0)
    width, depth = girth(1.0)
    heart = spine(1.0) + ahead * 0.98
    for x, y in ((-1, 0.12), (1, 0.12), (0, -1)):
        way = (side * x + inward * y).normalized()
        rows = []
        for u, spread, lift, size in ((0, 0.2, -0.1, 0.11), (0.3, 0.42, 0.16, 0.1), (0.6, 0.55, 0.5, 0.08), (0.85, 0.5, 0.86, 0.055), (1, 0.36, 1.14, 0.018)):
            center = spine(1.0) + way * spread + ahead * lift
            across = ahead.cross(way).normalized()
            rows.append([center + across * p * size + way * q * size * 1.25 for p, q in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
        tube(stone, rows, style['metal'])
    up = Vector((0, 0, 1))
    hulls['ponta'] = section(0.96, 1.2) + section(1.0, 1.2)
    for center, axis, size in ((spine(1.0) + ahead * 0.5, ahead, 0.62), (heart + up * 0.1, up, 0.44)):
        across = Vector((1, 0, 0))
        other = axis.cross(across).normalized()
        hulls['ponta'] += [center + across * math.cos(k * math.tau / 8) * size + other * math.sin(k * math.tau / 8) * size for k in range(8)]
    hulls['ponta'].append(heart + up * 1.05)
    turn = Matrix.Rotation(math.tau / 3 * index, 4, 'Z') @ Matrix.Translation((0, -ringRadius, 0))
    dress(style, dice, cover, turn)
    for i in range(first, len(stone.points)): stone.points[i] = turn @ stone.points[i]
    for key, points in hulls.items(): crust(solids, 'Pilar%d_%s' % (index, key), [turn @ p for p in points])
    return turn, heart


def mound(layer, center, wide, deep, tall, turn, color, dice, up=Vector((0, 0, 1))):
    count = 9
    flat = up.cross(Vector((math.cos(turn), math.sin(turn), 0))).normalized()
    other = flat.cross(up).normalized()
    wobble = [dice.uniform(0.82, 1.12) for _ in range(count)]
    rows = []
    for level, share in ((-0.35, 0.96), (0.25, 1.0), (0.72, 0.76), (1.0, 0.36)): rows.append([center + other * math.cos(k * math.tau / count) * wide * share * wobble[k] + flat * math.sin(k * math.tau / count) * deep * share * wobble[k] + up * tall * level for k in range(count)])
    tube(layer, rows, color, True)


def edge(outline, way):
    best = 0
    for (x0, y0), (x1, y1) in zip(outline, outline[1:] + outline[:1]):
        ex, ey = x1 - x0, y1 - y0
        cross = way.x * ey - way.y * ex
        if abs(cross) < 1e-6: continue
        far, along = (x0 * ey - y0 * ex) / cross, (x0 * way.y - y0 * way.x) / cross
        if far > 0 and -1e-6 <= along <= 1 + 1e-6: best = max(best, far)
    return best


def rim(t, angle, scale=1.0):
    side, inward, ahead = frame(t)
    width, depth = girth(t)
    way = Vector((math.cos(angle), math.sin(angle)))
    best = edge(profile, way)
    out = (side * way.x * width + inward * way.y * depth).normalized()
    return spine(t) + side * way.x * best * width * scale + inward * way.y * best * depth * scale, out, ahead


def vine(style, dice, cover, start, sweep, climb):
    rows, spots = [], []
    steps = 14
    center, out, ahead = rim(0.09, start, 1.035)
    flat = Vector((out.x, out.y, 0)).normalized()
    aside = Vector((-flat.y, flat.x, 0)) * (-1 if sweep > 0 else 1)
    for z, extra, slide, size in ((0.3, 0.05, 0.34, 0.05), (0.52, 0.05, 0.24, 0.07), (0.78, 0.045, 0.12, 0.075), (0.9, 0.0, 0.03, 0.075)):
        way = Vector((center.x, center.y)).normalized()
        grown = [(x * (0.93 if z < 0.6 else 0.88), y * (0.83 if z < 0.6 else 0.76)) for x, y in foot]
        reach = edge(grown, way) if z < 0.88 else (Vector((center.x, center.y)).length + edge(grown, way)) / 2
        spots.append((Vector((way.x, way.y, 0)) * (reach + extra) + aside * slide + Vector((0, 0, z)), flat, Vector((0, 0, 1)), size))
    for k in range(steps + 1):
        u = k / steps
        t = 0.1 + climb * u + 0.012 * math.sin(k * 1.9)
        center, out, ahead = rim(t, start + sweep * u, 1.035)
        size = 0.085 * (1 - u) ** 0.7 + 0.016
        spots.append((center, out, ahead, size))
    for k, (center, out, ahead, size) in enumerate(spots):
        way = (spots[min(len(spots) - 1, k + 1)][0] - spots[max(0, k - 1)][0]).normalized()
        side = way.cross(out).normalized()
        upper = side.cross(way).normalized()
        rows.append([center + upper * math.cos(q * math.tau / 6) * size + side * math.sin(q * math.tau / 6) * size for q in range(6)])
        if k < 6: continue
        for _ in range(2):
            lean = (out * dice.uniform(0.5, 1.0) + side * dice.choice([-1, 1]) * dice.uniform(0.5, 1.1) + Vector((0, 0, dice.uniform(-0.4, 0.5)))).normalized()
            root = center + upper * size * 0.6
            wide = lean.cross(out).normalized() * dice.uniform(0.055, 0.085)
            length = dice.uniform(0.2, 0.32)
            thick = wide.cross(lean).normalized() * 0.012
            solid(cover, [root, root + lean * length * 0.45 + wide, root + lean * length * 0.45 - wide, root + lean * length, root + lean * length * 0.45 + thick * 2, root + lean * length * 0.4 - thick], style['leaf'] if dice.random() < 0.7 else style['cap'], 0)
    tube(cover, rows, style['extra'], True)


def dress(style, dice, cover, turn):
    first = len(cover.points)
    cap = style['cap']
    kind = 'neve' if cap == 'Snow' else 'areia' if cap == 'DesertSand' else 'musgo'
    if kind == 'neve':
        for t, angle in ((0.318, -math.pi / 2), (0.318, 0.0), (0.318, math.pi), (0.688, -math.pi / 2)):
            center, out, ahead = rim(t, angle, 1.0)
            mound(cover, center, girth(t)[0] * 0.55, 0.19, 0.13, math.atan2(out.y, out.x) + math.pi / 2, cap, dice, (ahead + out * 0.35).normalized())
        mound(cover, Vector((0, -0.92, 1.69)), 0.36, 0.27, 0.13, math.pi / 2, cap, dice, Vector((0, -0.62, 0.78)).normalized())
        for t in (0.66, 0.985):
            side, inward, ahead = frame(t)
            width, depth = girth(t)
            for x in (-0.42, -0.18, 0.05, 0.3, 0.46):
                top = spine(t) + side * x * width * 1.5 + inward * depth * 1.08 - ahead * 0.13
                length, size = dice.uniform(0.18, 0.46), dice.uniform(0.03, 0.05)
                tube(cover, [[top + Vector((math.cos(k * math.tau / 5) * r, math.sin(k * math.tau / 5) * r, z)) for k in range(5)] for r, z in ((size, 0.05), (size * 0.8, -length * 0.4), (0.004, -length))], style['extra'])
    elif kind == 'musgo':
        mound(cover, Vector((0, -0.92, 1.69)), 0.36, 0.27, 0.08, math.pi / 2, cap, dice, Vector((0, -0.62, 0.78)).normalized())
        for t, angle in ((0.315, dice.uniform(-2.3, -0.9)), (0.315, dice.uniform(-0.4, 0.5)), (0.685, dice.uniform(-2.1, -1.1))):
            center, out, ahead = rim(t, angle, 1.0)
            mound(cover, center, girth(t)[0] * 0.42, 0.15, 0.08, math.atan2(out.y, out.x) + math.pi / 2, cap, dice, (ahead + out * 0.45).normalized())
        for start, sweep, climb in ((dice.uniform(-0.2, 0.2), 2.6, 0.34), (math.pi + dice.uniform(-0.3, 0.3), -2.2, 0.22)): vine(style, dice, cover, start, sweep, climb)
    else:
        mound(cover, Vector((0.1, -1.38, 0.27)), 0.66, 0.34, 0.24, 0, cap, dice)
    for i in range(first, len(cover.points)): cover.points[i] = turn @ cover.points[i]


def base(style, dice, stone, solids):
    tiers = ((3.2, 0.68, 0.3, 'miolo'), (4.75, 0.42, 0.1, 'meio'), (5.35, 0.2, -0.3, 'borda'))
    for radius, top, low, name in tiers:
        core = ring(24, radius - 0.12, low - 0.3) + ring(24, radius - 0.12, top - 0.07)
        solid(stone, core, style['dark'], 0)
        crust(solids, 'Base_' + name, ring(24, radius - 0.02, low - 0.3) + ring(24, radius - 0.02, top))
    for outer, top, count, turn, inner in ((5.35, 0.2, 21, 0.0, 4.6), (4.75, 0.42, 18, math.pi / 18, 3.1)):
        for i in range(count):
            a = turn + i * math.tau / count
            slab(stone, dice, inner, outer, a, a + math.tau / count, 0.06, top - 0.3, top + dice.uniform(-0.014, 0.008), style['light'] if dice.random() < 0.28 else style['stone'], style['dark'], 0.45)
    for i in range(12):
        a = i * math.tau / 12 + math.pi / 12 - math.pi / 2
        slab(stone, dice, 1.2, 3.2, a, a + math.tau / 12, 0.05, 0.4, 0.68 + dice.uniform(-0.01, 0.006), style['light'] if i % 2 else style['stone'], style['dark'], 0.2)
    for level in range(5):
        outer = 5.95 + level * 0.56
        top = -0.08 - level * 0.29
        count = 20 + level * 2
        crust(solids, 'Degrau_%d' % level, ring(24, outer, top - 0.75) + ring(24, outer, top))
        solid(stone, ring(24, outer - 0.35, top - 0.75) + ring(24, outer - 0.35, top - 0.06), style['dark'], 0)
        for i in range(count):
            a = (i + 0.5 * (level % 2) + 0.09 * level) * math.tau / count
            slab(stone, dice, outer - 0.75, outer + dice.uniform(-0.06, 0.05), a, a + math.tau / count, 0.07, top - 0.6, top + dice.uniform(-0.02, 0.01), style['stone'] if dice.random() < 0.6 else style['dark'], style['light'], 0.3, 1)


def rubble(style, dice, stone, cover, solids):
    for i, (angle, distance, size, tall) in enumerate(((47, 5.42, 0.62, 0.78), (163, 5.5, 0.5, 0.52), (286, 5.45, 0.7, 0.95))):
        a = math.radians(angle)
        center = Vector((math.cos(a) * distance, math.sin(a) * distance, 0))
        tilt = Matrix.Rotation(dice.uniform(-0.16, 0.16), 4, 'X') @ Matrix.Rotation(dice.uniform(-0.16, 0.16), 4, 'Y')
        turned = Matrix.Rotation(a + dice.uniform(0.2, 0.6), 4, 'Z')
        points = [center + tilt @ turned @ Vector((x * size * share, y * size * 0.78 * share, z)) for z, share in ((-1.5, 1.06), (tall, 0.9)) for x, y in profile]
        crown = center + tilt @ Vector((0, 0, tall))
        lean = turned @ Vector((dice.choice([-1, 1]) * 0.55, dice.uniform(-0.4, 0.4), 1)).normalized()
        chips = [(crown - lean * 0.14, lean), (crown + turned @ Vector((-0.5 * size, 0.6 * size, -0.05)), (turned @ Vector((-0.7, 0.8, 0.6))).normalized())]
        solid(stone, points, style['stone'] if i % 2 else style['light'], 0.045, chips, style['dark'], -1.4)
        crust(solids, 'Pedra_%d' % i, points)
        mound(cover, crown - lean * 0.15, size * 0.42, size * 0.34, 0.09, a, style['cap'], dice, lean)


def ground(style, dice, cover):
    kind = style['cap']
    for i in range(11):
        a = i * math.tau / 11 + dice.uniform(-0.2, 0.2)
        away = abs((math.degrees(a) + 90 + 60) % 120 - 60)
        level, distance = dice.choice([(0.19, 5.02), (0.19, 5.05), (0.41, 4.45), (0.41, 4.3)])
        if away < 24 and distance < 4.9: continue
        big = 1.5 if kind == 'DesertSand' else 1.0
        mound(cover, Vector((math.cos(a) * distance, math.sin(a) * distance, level)), dice.uniform(0.2, 0.3) * (1.1 if kind == 'DesertSand' else 1), dice.uniform(0.4, 0.8) * big, dice.uniform(0.07, 0.13) * big, a, kind, dice)
    if kind != 'MossRock': return
    for i in range(16):
        a = dice.uniform(0, math.tau)
        distance, level = dice.choice([(4.8, 0.2), (5.36, -0.08), (3.24, 0.42)])
        if abs((math.degrees(a) + 90 + 60) % 120 - 60) < 22: continue
        center = Vector((math.cos(a) * distance, math.sin(a) * distance, level))
        for k in range(5):
            lean = Vector((math.cos(k * 1.3 + a), math.sin(k * 1.3 + a), 0)) * dice.uniform(0.08, 0.16)
            tall = dice.uniform(0.16, 0.3)
            side = Vector((-lean.y, lean.x, 0)).normalized() * 0.022
            tube(cover, [[center + side - lean * 0.05, center - side - lean * 0.05, center + lean * 0.2], [center + lean * 0.6 + side * 0.7 + Vector((0, 0, tall * 0.6)), center + lean * 0.6 - side * 0.7 + Vector((0, 0, tall * 0.6)), center + lean * 0.75 + Vector((0, 0, tall * 0.55))], [center + lean * 1.3 + side * 0.08 + Vector((0, 0, tall)), center + lean * 1.3 - side * 0.08 + Vector((0, 0, tall)), center + lean * 1.32 + Vector((0, 0, tall * 0.98))]], style['leaf'])


def pedestal(style, stone, glow, solids):
    turn = math.pi / 8
    steps = (('sapata', ((0.5, 1.2), (0.92, 1.16)), 'stone', 0.03), ('cintura', ((0.9, 0.84), (1.62, 0.8)), 'light', 0.03), ('labio', ((1.55, 0.9), (1.78, 1.08), (1.9, 1.1)), 'stone', 0.025))
    for name, rows, color, bevel in steps:
        points = [p for z, r in rows for p in ring(8, r, z, turn)]
        solid(stone, points, style[color], bevel)
        crust(solids, 'Pedestal_' + name, points)
    crust(solids, 'Pedestal_labio', ring(8, 1.1, 2.06, turn))
    for i in range(8):
        a, b = turn + i * math.tau / 8, turn + (i + 1) * math.tau / 8
        points = []
        for angle in (a, b):
            for r, z in ((1.1, 1.86), (0.86, 1.86), (1.1, 2.04), (0.92, 2.04)): points.append(Vector((math.cos(angle) * r, math.sin(angle) * r, z)))
        solid(stone, points, style['dark'], 0.012)
        x = Vector((math.cos(a), math.sin(a), 0))
        y = Vector((-x.y, x.x, 0))
        solid(stone, [x * r + y * s * w + Vector((0, 0, z)) for s in (-1, 1) for r, w, z in ((0.98, 0.1, 1.5), (1.14, 0.1, 1.74), (1.16, 0.09, 2.08), (0.98, 0.08, 2.1), (0.9, 0.1, 1.8))], style['metal'], 0.014)
        m = (a + b) / 2
        way = Vector((math.cos(m), math.sin(m), 0))
        side = Vector((-way.y, way.x, 0))
        flat = 0.82 * math.cos(math.pi / 8)
        corners = [way * flat + side * s * 0.17 + Vector((0, 0, z)) for s, z in ((-1, 1.0), (1, 1.0), (1, 1.5), (-1, 1.5))]
        solid(stone, [p - way * 0.1 for p in corners] + [p + way * 0.035 for p in corners], style['dark'], 0.012)
        rune(glow, [p + way * 0.035 + (corners[0].lerp(corners[2], 0.5) - p) * 0.28 for p in corners], way, glyphs[i % 7], 0.018, 0.02, 0.014)
    solid(glow, ring(8, 0.9, 1.82, turn) + ring(8, 0.9, 1.94, turn), 'Magic', 0)


def channels(glow):
    for i in range(3):
        a = -math.pi / 2 + i * math.tau / 3
        way = Vector((math.cos(a), math.sin(a), 0))
        side = Vector((-way.y, way.x, 0))
        for start, end, low, high, width in ((1.12, 3.06, 0.6, 0.694, 0.075),):
            for s in (-1, 1): solid(glow, [way * r + side * (s * 0.17 + q * width * 0.5) + Vector((0, 0, z)) for r in (start, end) for q in (-1, 1) for z in (low, high)], 'Magic', 0)
        gate = a + math.pi / 3
        out = Vector((math.cos(gate), math.sin(gate), 0))
        across = Vector((-out.y, out.x, 0))
        middle = out * 3.96 + Vector((0, 0, 0.42))
        for k in range(20):
            t0, t1 = k * math.tau / 20, (k + 1) * math.tau / 20
            solid(glow, [middle + (out * math.cos(t) + across * math.sin(t)) * r + Vector((0, 0, z)) for t in (t0, t1) for r in (0.53, 0.6) for z in (-0.06, 0.016)], 'Magic', 0)
        square = [middle + out * y * 0.4 + across * x * 0.3 for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        rune(glow, square, Vector((0, 0, 1)), glyphs[(i * 2 + 3) % 7], 0.032, 0.06, 0.016)
    for k in range(48):
        t0, t1 = k * math.tau / 48, (k + 1) * math.tau / 48
        solid(glow, [Vector((math.cos(t) * r, math.sin(t) * r, z)) for t in (t0, t1) for r in (3.17, 3.23) for z in (0.38, 0.6)], 'Magic', 0)


def halo(style, dice, stone, glow):
    count = 9
    for i in range(count):
        a = i * math.tau / count
        span = math.tau / count
        drop = Vector((0, 0, dice.uniform(-0.07, 0.07)))
        tilt = Matrix.Rotation(dice.uniform(-0.07, 0.07), 4, Vector((math.cos(a + span / 2), math.sin(a + span / 2), 0)))
        center = Vector((math.cos(a + span / 2), math.sin(a + span / 2), 0)) * haloRadius
        gap = 0.05 if i % 3 else 0.12

        def place(p): return center + tilt @ (p - center) + drop + stone.pivot
        points = arc(haloRadius - 0.17, haloRadius + 0.2, a + gap, a + span - gap, -0.2, 0.2)
        points += arc(haloRadius - 0.1, haloRadius + 0.12, a + gap, a + span - gap, -0.27, 0.27)
        solid(stone, [place(p) for p in points], style['stone'] if i % 3 else style['light'], 0.02, [(place(center + Vector((0, 0, 0.24)) + Vector((-math.sin(a), math.cos(a), 0)) * -0.5), Vector((-math.cos(a) * 0.2 + math.sin(a), -math.sin(a) * 0.2 - math.cos(a), 0.9)))] if i % 2 else (), style['dark'])
        if i % 3 == 0:
            solid(stone, [place(p) for p in arc(haloRadius - 0.22, haloRadius + 0.25, a + span * 0.4, a + span * 0.6, -0.31, 0.31, 1)], style['metal'], 0.02)
            continue
        way = -center.normalized()
        for face, radius in ((1, haloRadius - 0.17), (-1, haloRadius + 0.2)):
            side = Vector((-way.y, way.x, 0)) * face
            middle = -way * radius * (math.cos(span / 4 - gap / 2) if face > 0 else 1)
            offset = 0.0 if face > 0 else -0.012
            square = [place(middle + side * x * 0.15 + Vector((0, 0, y * 0.13))) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
            rune(glow, square, (tilt @ (way * face)).normalized(), glyphs[(i + (0 if face > 0 else 3)) % 7], 0.02, 0.09, 0.014 + offset)


def crystal(name, pivot):
    layer = Layer(name, pivot)
    solid(layer, [pivot + Vector((math.cos(k * math.tau / 6) * r, math.sin(k * math.tau / 6) * r, z)) for z, r in ((-0.2, 0.25), (0.3, 0.31)) for k in range(6)] + [pivot + Vector((0.02, 0, -0.78)), pivot + Vector((-0.02, 0.01, 1.02))], 'Magic', 0)
    for k in range(3):
        a = k * math.tau / 3 + 0.4
        center = pivot + Vector((math.cos(a) * 0.42, math.sin(a) * 0.42, -0.1 + 0.16 * k))
        solid(layer, [center + Vector((math.cos(q * math.tau / 4) * 0.055, math.sin(q * math.tau / 4) * 0.055, 0)) for q in range(4)] + [center + Vector((0, 0, 0.17)), center - Vector((0, 0, 0.13))], 'Magic', 0)
    return layer


def shell(name, points):
    layer = Layer('Colisao_' + name)
    bm = hull(points)
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
    layer.take(bm, 'White')
    return layer


for index, (name, style) in enumerate(styles.items()):
    if '--' in sys.argv and len(sys.argv) > sys.argv.index('--') + 1 and name not in sys.argv[sys.argv.index('--') + 1:]: continue
    reset()
    solids = {}
    stone, cover, glow = Layer('Pedra'), Layer('Cobertura'), Layer('Canais')
    ringStone, ringGlow = Layer('Anel', (0, 0, haloHeight)), Layer('AnelRunas', (0, 0, haloHeight))
    base(style, random.Random(11), stone, solids)
    ground(style, random.Random(12), cover)
    rubble(style, random.Random(13), stone, cover, solids)
    pedestal(style, stone, glow, solids)
    channels(glow)
    halo(style, random.Random(14), ringStone, ringGlow)
    layers = [stone, cover, glow, ringStone, ringGlow]
    for i in range(3):
        runes = Layer('Runas%d' % i)
        turn, heart = horn(i, style, random.Random(20 + i), stone, runes, cover, solids)
        runes.points = [turn @ p for p in runes.points]
        layers += [runes, crystal('Cristal%d' % i, turn @ heart)]
    visible = [layer.build() for layer in layers]
    hulls = [shell(key, points).build() for key, points in solids.items()]
    export('CHEFES/altar_' + name, visible + hulls)
    for obj in visible: print('PARTE', obj.name, sum(len(p.vertices) - 2 for p in obj.data.polygons))
    print('COLISORES', len(hulls), 'triangulos', sum(len(o.data.polygons) for o in hulls))
    for obj in hulls: obj.hide_render = True
    stage = os.environ.get('ALTAR_FOTOS', os.path.join(root, 'shots'))
    preview(os.path.join(stage, 'altar_' + name + '.png'), (15, 75), 16, 900, visible, zoom=1.35)
    preview(os.path.join(stage, 'altar_' + name + '_perto.png'), (100, 200), 8, 900, visible, zoom=2.1)
