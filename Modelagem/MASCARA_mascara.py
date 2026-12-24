import math, os, random, struct, sys
import bpy, bmesh
from mathutils import Vector, Matrix
from mathutils.geometry import delaunay_2d_cdt
from ilhado_blender import root, reset, preview, gather, linear, palette
import MASCARA_manequim as M

tau = math.pi * 2
stretch = 0.235
tints = {
    'maskTrim': (79, 85, 47), 'mask': (104, 112, 62), 'rubber': (40, 40, 44), 'black': (22, 22, 26), 'metalDark': (62, 64, 74), 'metalLight': (112, 118, 128), 'strapWeb': (74, 76, 86), 'filterBand': (232, 158, 46),
    'visor': (58, 84, 88), 'visorShine': (128, 166, 164), 'crackOne': (58, 84, 88), 'crackTwo': (58, 84, 88), 'crackThree': (58, 84, 88), 'jagged': (196, 216, 214)
}
swatches = {'maskTrim': 'OliveDark', 'mask': 'ClothOlive', 'rubber': 'Rubber', 'black': 'Black', 'metalDark': 'MetalDark', 'metalLight': 'MetalLight', 'strapWeb': 'SteelGrayDark', 'filterBand': 'FilterBand', 'visor': 'VisorGlass', 'visorShine': 'VisorShine', 'crackOne': 'VisorGlass', 'crackTwo': 'VisorGlass', 'crackThree': 'VisorGlass', 'jagged': 'VisorShine'}


def slot(name):
    material = bpy.data.materials.get(name)
    if material: return material
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Base Color'].default_value = tuple(linear(c) for c in tints[name]) + (1.0,)
    shader.inputs['Roughness'].default_value = 0.7
    return material


class Sheet:
    def __init__(self, name):
        self.name, self.points, self.faces, self.slots, self.normals = name, [], [], [], None

    def add(self, p):
        self.points.append(p)
        return len(self.points) - 1

    def face(self, corners, color, out=None):
        corners = [c for i, c in enumerate(corners) if c != corners[i - 1]]
        if len(corners) < 3: return
        if out is not None:
            a, b, c = (self.points[corners[k]] for k in (0, 1, 2))
            n = M.cross(M.minus(b, a), M.minus(c, a))
            if len(corners) > 3: n = M.plus(n, M.cross(M.minus(c, a), M.minus(self.points[corners[3]], a)))
            if M.dot(n, out) < 0: corners = corners[::-1]
        self.faces.append(corners)
        self.slots.append(color)

    def bridge(self, first, second, color, inside, closed=True):
        count = len(first)
        for i in range(count if closed else count - 1):
            j = (i + 1) % count
            ring = [first[i], first[j], second[j], second[i]]
            middle = tuple(sum(self.points[k][a] for k in ring) / 4 for a in range(3))
            self.face(ring, color, M.minus(middle, inside(middle) if callable(inside) else inside))

    def build(self, crease=38):
        mesh = bpy.data.meshes.new(self.name)
        mesh.from_pydata([M.to_blender(p) for p in self.points], [], [f[::-1] for f in self.faces])
        names = sorted(set(self.slots))
        for name in names: mesh.materials.append(slot(name))
        for polygon, color in zip(mesh.polygons, self.slots):
            polygon.material_index = names.index(color)
            polygon.use_smooth = True
        mesh.update()
        if self.normals: mesh.normals_split_custom_set_from_vertices([M.to_blender(n) for n in self.normals])
        else: mesh.set_sharp_from_angle(angle=math.radians(crease))
        obj = bpy.data.objects.new(self.name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        return obj


def spline(points, count, closed=True):
    out = []
    total = len(points)
    spans = total if closed else total - 1
    dense = []
    for i in range(spans):
        pick = lambda k: points[k % total] if closed else points[min(total - 1, max(0, k))]
        a, b, c, d = pick(i - 1), pick(i), pick(i + 1), pick(i + 2)
        for s in range(16):
            t = s / 16
            dense.append(tuple(0.5 * (2 * q + (r - p) * t + (2 * p - 5 * q + 4 * r - e) * t * t + (3 * q - p - 3 * r + e) * t ** 3) for p, q, r, e in zip(a, b, c, d)))
    if not closed: dense.append(tuple(points[-1]))
    lengths = [0.0]
    loop = dense + [dense[0]] if closed else dense
    for a, b in zip(loop, loop[1:]): lengths.append(lengths[-1] + math.dist(a, b))
    k = 0
    for i in range(count):
        goal = lengths[-1] * i / (count if closed else count - 1)
        while k < len(lengths) - 2 and lengths[k + 1] < goal: k += 1
        t = (goal - lengths[k]) / max(1e-9, lengths[k + 1] - lengths[k])
        out.append(tuple(p + (q - p) * t for p, q in zip(loop[k], loop[k + 1])))
    return out


half = [(0.0, 1.669), (0.3, 1.669), (0.62, 1.664), (0.86, 1.65), (0.985, 1.62), (0.975, 1.578), (0.86, 1.549), (0.64, 1.534), (0.42, 1.529), (0.24, 1.532), (0.0, 1.543)]
outline = spline([(a * stretch, y) for a, y in half] + [(-a * stretch, y) for a, y in half[-2:0:-1]], 56)


def inside(polygon, x, y):
    hit = False
    for (ax, ay), (bx, by) in zip(polygon, polygon[1:] + polygon[:1]):
        if (ay > y) != (by > y) and x < (bx - ax) * (y - ay) / (by - ay) + ax: hit = not hit
    return hit


def gap(polygon, x, y):
    best = 9.0
    for (ax, ay), (bx, by) in zip(polygon, polygon[1:] + polygon[:1]):
        dx, dy = bx - ax, by - ay
        t = min(1.0, max(0.0, ((x - ax) * dx + (y - ay) * dy) / max(1e-12, dx * dx + dy * dy)))
        best = min(best, math.hypot(x - ax - dx * t, y - ay - dy * t))
    return best


def lens_point(s, y):
    deep = min(1.0, gap(outline, s, y) / 0.06) if inside(outline, s, y) else 0.0
    return M.over(s / stretch, y, 0.03 + 0.013 * (1 - (1 - deep) ** 2))


def lens_normal(s, y, step=0.004):
    n = M.unit(M.cross(M.minus(lens_point(s, y + step), lens_point(s, y - step)), M.minus(lens_point(s + step, y), lens_point(s - step, y))))
    base = M.normal(s / stretch, y)
    n = n if M.dot(n, base) > 0 else tuple(-c for c in n)
    return M.unit(M.plus(tuple(c * 0.75 for c in n), base, 0.25))


def crack(points, wide):
    pieces = []
    total = len(points) - 1
    for i in range(total):
        (ax, ay), (bx, by) = points[i], points[i + 1]
        dx, dy = bx - ax, by - ay
        size = math.hypot(dx, dy)
        nx, ny = -dy / size, dx / size
        w0, w1 = wide * (1 - 0.8 * i / total) / 2, wide * (1 - 0.8 * (i + 1) / total) / 2
        pieces.append([(ax + nx * w0, ay + ny * w0), (bx + nx * w1, by + ny * w1), (bx - nx * w1, by - ny * w1), (ax - nx * w0, ay - ny * w0)])
    return pieces


def walk(rng, start, angle, length, steps, bend=0.42):
    x, y = start
    points = [(x, y)]
    for _ in range(steps):
        angle += rng.uniform(-bend, bend)
        reach = length / steps * rng.uniform(0.75, 1.25)
        x, y = x + math.cos(angle) * reach, y + math.sin(angle) * reach
        points.append((x, y))
        if gap(outline, x, y) < 0.006 or not inside(outline, x, y): break
    return points


def fractures():
    rng = random.Random(11)
    first, second, third = [], [], []
    hub = (0.088, 1.626)
    for angle, length in ((2.7, 0.07), (4.1, 0.05), (5.7, 0.075), (0.9, 0.04)): first += crack(walk(rng, hub, angle, length, 4), 0.0052)
    for angle, length in ((3.3, 0.2), (4.7, 0.09)): second += crack(walk(rng, hub, angle, length, 7), 0.0056)
    other = (-0.052, 1.578)
    for angle, length in ((0.4, 0.09), (1.9, 0.08), (3.5, 0.09)): second += crack(walk(rng, other, angle, length, 5), 0.0048)
    for angle, length in ((5.4, 0.06), (1.1, 0.16), (2.7, 0.09)): third += crack(walk(rng, other, angle, length, 6), 0.0055)
    for angle, length in ((5.1, 0.09), (0.2, 0.1), (3.75, 0.13)): third += crack(walk(rng, hub, angle, length, 6), 0.005)
    third += crack(walk(rng, (0.0, 1.66), 4.6, 0.12, 6), 0.005)
    return [('crackOne', first), ('crackTwo', second), ('crackThree', third)]


def streaks():
    band = lambda x, w, lean=0.045: [(x + lean, 1.69), (x + w + lean, 1.69), (x + w - lean, 1.51), (x - lean, 1.51)]
    return [band(-0.158, 0.036), band(-0.108, 0.012), band(0.166, 0.013)]


def clip(polygon, keep):
    out = []
    for a, b in zip(polygon, polygon[1:] + polygon[:1]):
        ka, kb = keep(a), keep(b)
        if ka >= 0: out.append(a)
        if ka * kb < 0:
            t = ka / (ka - kb)
            out.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
    return out


def lens(cracked=True, name='visor'):
    shine = [clip(clip(p, lambda q: q[1] - 1.556), lambda q: 1.655 - q[1]) for p in streaks()]
    broken = fractures() if cracked else []
    points, edges, faces = [], [], []

    def polygon(ring):
        start = len(points)
        points.extend(Vector(p) for p in ring)
        faces.append(list(range(start, start + len(ring))))

    polygon(outline)
    for ring in shine: polygon(ring)
    for _, pieces in broken:
        for ring in pieces: polygon(ring)
    for i in range(-13, 14):
        for k in range(0, 10):
            p = (i * 0.0175 + (0.00875 if k % 2 else 0), 1.522 + k * 0.0168)
            if inside(outline, *p) and gap(outline, *p) > 0.008: points.append(Vector(p))
    verts, _, triangles, *_ = delaunay_2d_cdt(points, edges, faces, 0, 1e-5)
    sheet = Sheet(name)
    sheet.normals = []
    for v in verts:
        sheet.add(lens_point(v.x, v.y))
        sheet.normals.append(lens_normal(v.x, v.y))
    for t in triangles:
        x, y = sum(verts[i].x for i in t) / 3, sum(verts[i].y for i in t) / 3
        if not inside(outline, x, y): continue
        color = 'visorShine' if any(inside(p, x, y) for p in shine) else next((stage for stage, pieces in broken if any(inside(p, x, y) for p in pieces)), None) or 'visor'
        sheet.face(list(t), color, M.normal(x / stretch, y))
    return sheet


def frame():
    sheet = Sheet('aro')
    profile = [(-0.005, 0.02), (-0.005, 0.0405), (-0.002, 0.0445), (0.0085, 0.0455), (0.0135, 0.0415), (0.0165, 0.03), (0.0175, 0.008)]
    rings = []
    count = len(outline)
    for i in range(count):
        s, y = outline[i]
        p, n = M.surface(s / stretch, y), M.normal(s / stretch, y)
        before, after = outline[i - 1], outline[(i + 1) % count]
        along = M.unit(M.minus(M.surface(after[0] / stretch, after[1]), M.surface(before[0] / stretch, before[1])))
        out = M.unit(M.cross(along, n))
        middle = M.surface(0, 1.605)
        if M.dot(out, M.minus(p, M.surface(s * 0.7 / stretch, 1.605 + (y - 1.605) * 0.7))) < 0: out = tuple(-c for c in out)
        rings.append([sheet.add(M.plus(M.plus(p, out, b), n, h)) for b, h in profile])
    for i in range(count):
        a, b = rings[i], rings[(i + 1) % count]
        s, y = outline[i]
        core = M.over(s / stretch, y, 0.02)
        for k in range(len(profile) - 1): sheet.face([a[k], b[k], b[k + 1], a[k + 1]], 'rubber', M.minus(tuple((sheet.points[a[k]][c] + sheet.points[b[k + 1]][c]) / 2 for c in range(3)), core))
    return sheet


edge, low, high = M.edge, M.low, M.high


def skirt():
    sheet = Sheet('borracha')
    columns, rows = 34, 12
    grid = []
    for c in range(columns + 1):
        theta = -edge + 2 * edge * c / columns
        wrap = 1 - M.rise(0.55, 1.05, abs(theta))
        bottom, top = low(theta), high(theta)
        line = []
        _, w, d, sq, off = M.head_at(1.402)
        under = (w * 0.74 * M.power(math.sin(theta), sq), 1.3995, off + d * 0.74 * M.power(math.cos(theta), sq))
        rim = M.over(theta, bottom, -0.005)
        line.append(tuple(a + (b - a) * wrap for a, b in zip(rim, under)))
        corner = M.over(theta, bottom, 0.016)
        folded = (corner[0], 1.389, corner[2])
        line.append(tuple(a + (b - a) * wrap for a, b in zip(corner, folded)))
        for r in range(rows + 1):
            v = r / rows
            y = bottom + 0.012 + (top - bottom - 0.012) * v
            side = M.rise(0, 0.16, (edge - abs(theta)))
            line.append(M.over(theta, y, 0.0125 + 0.0095 * min(side, M.rise(0, 0.16, 1 - v), 1)))
        line.append(M.over(theta, top + 0.002, -0.004))
        grid.append([sheet.add(p) for p in line])
    for c in range(columns):
        for r in range(len(grid[0]) - 1):
            ring = [grid[c][r], grid[c + 1][r], grid[c + 1][r + 1], grid[c][r + 1]]
            middle = tuple(sum(sheet.points[k][a] for k in ring) / 4 for a in range(3))
            if 2 < r < len(grid[0]) - 2:
                spots = [(-edge + 2 * edge * k / columns, low(-edge + 2 * edge * k / columns) + 0.012 + (high(-edge + 2 * edge * k / columns) - low(-edge + 2 * edge * k / columns) - 0.012) * (q - 2) / rows) for k in (c, c + 1) for q in (r, r + 1)]
                if all(inside(outline, a * stretch, y) and gap(outline, a * stretch, y) > 0.004 for a, y in spots): continue
            sheet.face(ring, 'maskTrim', M.minus(middle, (0, 1.55, 0)))
    for c, out in ((0, -1), (columns, 1)):
        inner = [sheet.add(M.over(out * (edge + 0.004), 1.0 * M.head_at(sheet.points[k][1])[0] if sheet.points[k][1] > 1.402 else 1.402, -0.004)) for k in grid[c]]
        for r in range(len(inner) - 1): sheet.face([grid[c][r], grid[c][r + 1], inner[r + 1], inner[r]], 'maskTrim', (out, 0, -1))
    return sheet


def ribbon(sheet, path, normals, wide, thick, color, caps=True, flare=None, under=False):
    rings = []
    for i, p in enumerate(path):
        along = M.unit(M.minus(path[min(i + 1, len(path) - 1)], path[max(i - 1, 0)]))
        n = normals[i]
        side = M.unit(M.cross(along, n))
        w = (wide if flare is None else flare(i / (len(path) - 1))) / 2
        rings.append([sheet.add(M.plus(M.plus(p, side, a * w), n, h)) for a, h in ((-1, -0.001 if under else -0.0115), (-1, thick * 0.6), (-0.8, thick), (0.8, thick), (1, thick * 0.6), (1, -0.001 if under else -0.0115))])
    for i, (a, b) in enumerate(zip(rings, rings[1:])):
        core = M.plus(tuple((p + q) / 2 for p, q in zip(path[i], path[i + 1])), normals[i], -0.002)
        for k in range(5): sheet.face([a[k], b[k], b[k + 1], a[k + 1]], color, M.minus(tuple((sheet.points[a[k]][c] + sheet.points[b[k + 1]][c]) / 2 for c in range(3)), core))
        if under: sheet.face([a[5], b[5], b[0], a[0]], color, tuple(-c for c in normals[i]))
    if caps:
        sheet.face(rings[0], color, M.minus(path[0], path[1]))
        sheet.face(rings[-1], color, M.minus(path[-1], path[-2]))


def straps(sunk=False, under=False):
    sheet = Sheet('correias')
    lift = -0.0035 if sunk else 0.0085
    for side in (-1, 1):
        for knots in ([(1.2, 1.628), (1.42, 1.648), (1.75, 1.656), (2.2, 1.658), (2.62, 1.654), (2.95, 1.648)], [(1.2, 1.492), (1.42, 1.474), (1.7, 1.476), (2.1, 1.508), (2.55, 1.556), (2.95, 1.598)]):
            track = spline(knots, 15, closed=False)
            ribbon(sheet, [M.over(side * a, y, lift + (0.0165 - lift) * (1 - M.rise(1.24, 1.42, a))) for a, y in track], [M.normal(side * a, y) for a, y in track], 0.024, 0.0065, 'strapWeb', under=under)
    path, ways = [M.over(0, 1.688, 0.0085)], [M.normal(0, 1.688)]
    for y in (1.7, 1.715, 1.745, 1.775, 1.802, 1.824, 1.84):
        path.append(M.over(0, y, lift))
        ways.append(M.normal(0, y))
    path.append((0, 1.851 + lift, -0.01))
    ways.append((0, 1, 0))
    for y in (1.84, 1.824, 1.802, 1.775, 1.745, 1.715, 1.69, 1.672):
        path.append(M.over(math.pi, y, lift))
        ways.append(M.normal(math.pi, y))
    ribbon(sheet, path, ways, 0.026, 0.0065, 'strapWeb', under=under)
    return sheet


def pad(sunk=False):
    sheet = Sheet('nuca')
    down = 0.0125 if sunk else 0.0
    shape = spline([(0.0, 1.692), (0.2, 1.684), (0.3, 1.655), (0.24, 1.606), (0.1, 1.582), (0.0, 1.58), (-0.1, 1.582), (-0.24, 1.606), (-0.3, 1.655), (-0.2, 1.684)], 28)
    levels = [(1.0, 0.002), (1.0, 0.0125), (0.93, 0.0165), (0.62, 0.0175)]
    rings = [[sheet.add(M.over(math.pi + a * k, 1.637 + (y - 1.637) * k, h - down)) for a, y in shape] for k, h in levels]
    for a, b in zip(rings, rings[1:]): sheet.bridge(a, b, 'rubber', M.over(math.pi, 1.637, 0.004 - down))
    center = sheet.add(M.over(math.pi, 1.637, 0.0175 - down))
    for i in range(len(shape)): sheet.face([rings[-1][i], rings[-1][(i + 1) % len(shape)], center], 'rubber', M.normal(math.pi, 1.637))
    n = M.normal(math.pi, 1.637)
    right, up, out = basis(n)
    for k in range(-1, 2): box(sheet, M.over(math.pi + k * 0.13, 1.637, 0.0175 - down), (right, up, out), (0.0095, 0.052, 0.007), 'black', 0.8)
    return sheet


def basis(axis, up=(0, 1, 0)):
    a = M.unit(axis)
    right = M.unit(M.cross(up, a))
    return right, M.cross(a, right), a


def revolve(sheet, origin, axis, profile, sides, color, spin=0.0, cap=None):
    right, up, a = basis(axis)
    rings = []
    for radius, depth, *_ in profile:
        rings.append([sheet.add(M.plus(M.plus(M.plus(origin, a, depth), right, radius * math.cos(tau * i / sides + spin)), up, radius * math.sin(tau * i / sides + spin))) for i in range(sides)])
    for k in range(len(profile) - 1):
        (r0, d0, *_), (r1, d1, *rest) = profile[k], profile[k + 1]
        tint = rest[0] if rest else color
        for i in range(sides):
            j = (i + 1) % sides
            angle = tau * (i + 0.5) / sides + spin
            radial = M.plus(tuple(c * math.cos(angle) for c in right), up, math.sin(angle))
            out = M.plus(tuple(c * (d1 - d0) for c in radial), a, r0 - r1)
            sheet.face([rings[k][i], rings[k][j], rings[k + 1][j], rings[k + 1][i]], tint, out)
    if cap: sheet.face(rings[-1], cap, a)
    return rings


def box(sheet, center, frame3, size, color, top=1.0):
    right, up, out = frame3
    corners = []
    for d, k in ((-1, 1.0), (1, top)):
        for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1)): corners.append(sheet.add(M.plus(M.plus(M.plus(center, right, x * size[0] / 2 * k), up, y * size[1] / 2 * k), out, d * size[2] / 2)))
    for ring in ((4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)):
        middle = tuple(sum(sheet.points[corners[k]][c] for k in ring) / 4 for c in range(3))
        sheet.face([corners[k] for k in ring], color, M.minus(middle, center))


def snout():
    sheet = Sheet('focinho')
    origin = M.surface(0, 1.466)
    axis = M.unit((0, -0.13, 1))
    right, up, out = basis(axis)
    rings = []
    sides = 28
    for depth, w, h, sq in ((-0.022, 0.1, 0.058, 3.4), (0.022, 0.099, 0.057, 3.4), (0.034, 0.093, 0.053, 3.3), (0.056, 0.073, 0.046, 3.2), (0.0635, 0.066, 0.0425, 3.0), (0.0655, 0.058, 0.0385, 2.8)):
        rings.append([sheet.add(M.plus(M.plus(M.plus(origin, out, depth), right, w * M.power(math.cos(tau * i / sides), sq)), up, h * M.power(math.sin(tau * i / sides), sq) - 0.004 * max(0, depth) / 0.06)) for i in range(sides)])
    for a, b in zip(rings, rings[1:]): sheet.bridge(a, b, 'rubber', lambda p: M.plus(origin, out, min(0.03, M.dot(M.minus(p, origin), out))))
    sheet.face(rings[-1], 'rubber', out)
    front = M.plus(origin, up, -0.002)
    revolve(sheet, front, out, [(0.041, 0.058), (0.041, 0.0735), (0.0375, 0.0775), (0.0325, 0.0775), (0.031, 0.0705)], 20, 'metalDark', math.pi / 20, 'black')
    for k in range(-1, 2):
        wide = 0.052 if k == 0 else 0.043
        box(sheet, M.plus(M.plus(front, up, k * 0.0155), out, 0.0725), (right, up, out), (wide, 0.0075, 0.011), 'metalLight', 0.86)
    for side in (-1, 1):
        for k in range(3): box(sheet, M.plus(M.plus(M.plus(origin, right, side * (0.0735 - 0.0018 * abs(k - 1))), up, (k - 1) * 0.021 - 0.003), out, 0.0435), (M.unit(M.plus(right, out, -side * 0.9)), up, M.unit(M.plus(tuple(side * c for c in right), out, 0.95))), (0.026, 0.0095, 0.012), 'black', 0.8)
    return sheet


def mount(side): return side * 0.83, 1.455


def filters(side):
    sheet = Sheet('filtro')
    theta, y = mount(side)
    n = M.normal(theta, y)
    axis = M.unit((n[0] * 1.0 + side * 0.06, n[1] - 0.2, n[2] * 1.0 + 0.16))
    origin = M.surface(theta, y)
    revolve(sheet, origin, axis, [(0.046, -0.022), (0.046, 0.02), (0.042, 0.0245), (0.042, 0.03)], 18, 'rubber')
    revolve(sheet, origin, axis, [(0.036, 0.0275), (0.05, 0.0275), (0.0545, 0.032), (0.0545, 0.0425), (0.0565, 0.0445, 'filterBand'), (0.0565, 0.0535, 'filterBand'), (0.0545, 0.0555, 'filterBand'), (0.0545, 0.068), (0.05, 0.0725), (0.043, 0.0725), (0.041, 0.0665)], 18, 'mask', 0, 'black')
    right, up, out = basis(axis)
    for k in range(6):
        angle = tau * k / 6 + tau / 12
        ray = M.plus(tuple(c * math.cos(angle) for c in right), up, math.sin(angle))
        across = M.cross(out, ray)
        box(sheet, M.plus(M.plus(origin, out, 0.0675), ray, 0.026), (ray, across, out), (0.026, 0.007, 0.008), 'metalDark', 0.9)
    revolve(sheet, origin, axis, [(0.0135, 0.064), (0.0135, 0.0725), (0.0105, 0.075)], 10, 'metalDark', 0, 'metalDark')
    return sheet


def buckles():
    sheet = Sheet('fivelas')
    for side in (-1, 1):
        for theta, y, lean in ((1.21, 1.629, 0.55), (1.21, 1.491, -0.45)):
            n = M.normal(side * theta, y)
            along = M.unit(M.minus(M.surface(side * (theta + 0.06), y + lean * 0.014), M.surface(side * theta, y)))
            up = M.unit(M.cross(n, along))
            center = M.over(side * theta, y, 0.0245)
            for k in (-1, 0, 1): box(sheet, M.plus(center, along, k * 0.0125), (along, up, n), (0.0058, 0.034, 0.007), 'metalLight', 0.82)
            for k in (-1, 1): box(sheet, M.plus(center, up, k * 0.0155), (along, up, n), (0.0302, 0.0058, 0.0066), 'metalLight', 0.82)
            tab = [M.over(side * t, y - lean * 0.02 * (theta - t) / 0.2, 0.0165) for t in (theta + 0.02, theta - 0.1, theta - 0.24)]
            ribbon(sheet, tab, [M.normal(side * t, y) for t in (theta + 0.02, theta - 0.1, theta - 0.24)], 0.03, 0.0075, 'rubber', True, lambda t: 0.03 + 0.024 * t)
    return sheet


def bead():
    sheet = Sheet('borda')
    track = []
    for i in range(21): track.append((-edge + 0.02 + (2 * edge - 0.04) * i / 20, None, 1))
    points = [(a, high(a) - 0.006) for a, _, _ in track]
    side = [(edge - 0.012, high(edge) - 0.012 - k * (high(edge) - low(edge) - 0.03) / 6) for k in range(7)]
    under = [(a, low(a) + 0.013) for a, _, _ in track[::-1]]
    ring = spline([(a * stretch, y) for a, y in points + side + under + [(-a, y) for a, y in side[::-1]]], 84)
    middle = 1.56
    loops = []
    for i, (s, y) in enumerate(ring):
        before, after = ring[i - 1], ring[(i + 1) % len(ring)]
        p, n = M.over(s / stretch, y, 0.0125), M.normal(s / stretch, y)
        along = M.unit(M.minus(M.surface(after[0] / stretch, after[1]), M.surface(before[0] / stretch, before[1])))
        out = M.unit(M.cross(along, n))
        loops.append([sheet.add(M.plus(M.plus(p, out, b), n, h)) for b, h in ((-0.0062, 0.0), (-0.0042, 0.0052), (0.0, 0.0072), (0.0042, 0.0052), (0.0062, 0.0))])
    for i in range(len(loops)):
        a, b = loops[i], loops[(i + 1) % len(loops)]
        core = M.over(ring[i][0] / stretch, ring[i][1], 0.006)
        for k in range(4): sheet.face([a[k], b[k], b[k + 1], a[k + 1]], 'rubber', M.minus(tuple((sheet.points[a[k]][c] + sheet.points[b[k + 1]][c]) / 2 for c in range(3)), core))
    return sheet


def soft_sheets(): return [skirt(), lens(), frame(), buckles(), bead()]
def strap_sheets(sunk): return [straps(sunk), pad(sunk)]
def rigid_sheets(): return [(snout(), M.surface(0, 1.466)), (filters(-1), M.surface(*mount(-1))), (filters(1), M.surface(*mount(1)))]


def worn(sunk=False, shape=0):
    made = []
    for sheet in soft_sheets() + strap_sheets(sunk):
        if shape: sheet.points = [M.morph(p, shape) for p in sheet.points]
        made.append(sheet.build())
    for sheet, pivot in rigid_sheets():
        shift = M.minus(M.morph(pivot, shape), pivot)
        sheet.points = [M.plus(p, shift) for p in sheet.points]
        made.append(sheet.build())
    return made


def drop(p):
    x, y, z = p
    if y > 1.69: y = 1.69 + (y - 1.69) * 0.32
    if z >= 0.1: return (x, y, z)
    t = (0.1 - z) / 0.34
    return (x * (1 - 0.22 * t), y - 0.13 * t ** 1.6, 0.1 - (0.1 - z) * 0.52)


def lining():
    sheet = skirt()
    keep = [(f, s) for f, s in zip(sheet.faces, sheet.slots)]
    middle = (0, 1.55, 0.02)
    sheet.points = [M.plus(p, M.unit(M.minus(p, middle)), -0.011) for p in sheet.points]
    sheet.faces, sheet.slots = [f[::-1] for f, _ in keep], ['rubber'] * len(keep)
    glass = lens(False)
    start = len(sheet.points)
    sheet.points += [M.plus(p, n, -0.006) for p, n in zip(glass.points, glass.normals)]
    for f in glass.faces:
        sheet.faces.append([i + start for i in f[::-1]])
        sheet.slots.append('visor')
    return sheet


def loose(broken=False):
    size, tilt = 0.64, math.radians(-16)
    sheets = [skirt(), lining(), frame(), buckles(), bead(), straps(False, True), pad()] + [s for s, _ in rigid_sheets()] + ([jagged()] if broken else [lens(False)])
    if broken: sheets[1] = skirt_lining()
    made = []
    for sheet in sheets:
        hanging = sheet.name in ('correias', 'nuca')
        turned = []
        for p in sheet.points:
            x, y, z = drop(p) if hanging else p
            y -= 1.5
            turned.append((-x * size, (y * math.cos(tilt) - z * math.sin(tilt)) * size, -(y * math.sin(tilt) + z * math.cos(tilt)) * size))
        if sheet.normals: sheet.normals = [(-x, y * math.cos(tilt) - z * math.sin(tilt), -(y * math.sin(tilt) + z * math.cos(tilt))) for x, y, z in sheet.normals]
        sheet.points = turned
        made.append(sheet)
    low = min(p[1] for s in made for p in s.points)
    for s in made: s.points = [(x, y - low, z) for x, y, z in s.points]
    return [s.build() for s in made]


def skirt_lining():
    sheet = lining()
    count = len(skirt().faces)
    sheet.faces, sheet.slots = sheet.faces[:count], sheet.slots[:count]
    return sheet


def jagged():
    rng = random.Random(4)
    sheet = Sheet('dentes')
    count = len(outline)
    i = 0
    while i < count:
        step = rng.choice((2, 3, 3, 4))
        a, b = outline[i], outline[min(count, i + step) % count]
        i += step
        if rng.random() < 0.22: continue
        mx, my = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
        reach = rng.uniform(0.12, 0.46)
        tip = (mx + (0 - mx) * reach * 0.6 + rng.uniform(-0.008, 0.008), my + (1.605 - my) * reach * 1.5)
        front = [sheet.add(lens_point(*q)) for q in (a, b, tip)]
        back = [sheet.add(M.plus(lens_point(*q), M.normal(q[0] / stretch, q[1]), -0.006)) for q in (a, b, tip)]
        out = M.normal(mx / stretch, my)
        sheet.face(front, 'visor', out)
        sheet.face(back, 'visor', tuple(-c for c in out))
        core = tuple(sum(sheet.points[k][c] for k in front + back) / 6 for c in range(3))
        for p, q in ((0, 1), (1, 2), (2, 0)):
            ring = [front[p], front[q], back[q], back[p]]
            sheet.face(ring, 'jagged', M.minus(tuple(sum(sheet.points[k][c] for k in ring) / 4 for c in range(3)), core))
    return sheet


def shards():
    made = []
    for index, ring in enumerate(([(-0.5, -0.35), (0.55, -0.2), (0.1, 0.5)], [(-0.35, -0.5), (0.3, -0.42), (0.42, 0.35), (-0.18, 0.5)], [(-0.6, -0.12), (0.62, -0.22), (0.2, 0.2)])):
        sheet = Sheet('caco%d' % index)
        a = [sheet.add((x, y, 0.045)) for x, y in ring]
        b = [sheet.add((x, y, -0.045)) for x, y in ring]
        sheet.bridge(a, b, 'jagged', (0, 0, 0))
        sheet.face(a, 'visor', (0, 0, 1))
        sheet.face(b, 'visor', (0, 0, -1))
        made.append(sheet.build(10))
    return made


def record(path, entries):
    out = bytearray(b'ILHM' + struct.pack('<ii', 1, len(entries)))

    def text(value):
        raw = value.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)

    total = 0
    for name, points, normals, colors, triangles in entries:
        used = sorted(set(colors))
        text(name)
        text('')
        out.extend(struct.pack('<3f', 0, 0, 0) + struct.pack('<iiii', len(points), len(triangles), len(used), 0))
        for color in used: text(color)
        for p, n, c in zip(points, normals, colors): out.extend(struct.pack('<6fi', *p, *n, used.index(c)))
        out.extend(struct.pack('<%di' % len(triangles), *triangles))
        total += len(triangles) // 3
    full = os.path.join(root, 'Assets/Ilhado/Modelos', path + '.bytes')
    open(full, 'wb').write(out)
    print('EXPORTADO', path, 'partes', len(entries), 'triangulos', total)


def by_slot(name, objects):
    piles = {}
    for obj in objects:
        _, points, normals, colors, _, triangles = gather(obj, None)
        for k in range(0, len(triangles), 3):
            corner = triangles[k:k + 3]
            pile = piles.setdefault(colors[corner[0]], ([], [], [], {}))
            for i in corner:
                spot = pile[3].get((id(obj), i))
                if spot is None:
                    spot = pile[3][id(obj), i] = len(pile[0])
                    pile[0].append(points[i])
                    pile[1].append(normals[i])
                pile[2].append(spot)
    return [('%s;%s' % (name, color), pile[0], pile[1], ['White'] * len(pile[0]), pile[2]) for color, pile in sorted(piles.items())]


def whole(name, objects):
    points, normals, colors, triangles = [], [], [], []
    for obj in objects:
        _, p, n, c, _, t = gather(obj, None)
        start = len(points)
        points += p
        normals += n
        colors += [swatches[k] for k in c]
        triangles += [i + start for i in t]
    return (name, points, normals, colors, triangles)


def export():
    entries = by_slot('rosto', [s.build() for s in soft_sheets()])
    entries += by_slot('correias', [s.build() for s in strap_sheets(False)]) + by_slot('correias_baixas', [s.build() for s in strap_sheets(True)])
    for name, (sheet, _) in zip(('focinho', 'filtro_esquerdo', 'filtro_direito'), rigid_sheets()): entries += by_slot(name, [sheet.build()])
    record('JOGADOR/mascara_vestida', entries)
    record('JOGADOR/mascara_gas', [whole('mascara', loose())])
    record('JOGADOR/mascara_quebrada', [whole('mascara', loose(True))] + [whole(o.name.split('.')[0], [o]) for o in shards()])


if __name__ == '__main__':
    reset()
    export()
