import math, os, struct
import bpy, bmesh
from mathutils import Matrix, Vector
from ilhado_blender import root, reset, gather, linear, palette
import MASCARA_manequim as M

tau = math.pi * 2
M.library = next(p for p in (os.path.join(root, 'Assets/Ilhado/Meshes/Player/CharacterParts.bytes'), os.path.join(root, 'shots/CharacterParts.bytes')) if os.path.exists(p))


def library(): return M.load()


def clear():
    for obj in list(bpy.data.objects): bpy.data.objects.remove(obj, do_unlink=True)
    for mesh in list(bpy.data.meshes): bpy.data.meshes.remove(mesh)


def dummy(pieces, hair=1, hat=-1, mask=False, body=False, beard=0, flaps=False, eyes=0, ears=True, face=0, brows=0, nose=0, wear=()):
    low = -1 if body else 1.2
    change = (lambda p: M.morph(p, face)) if face else None
    group = 'HairUnderFlaps' if flaps else 'HairUnderHat' if hat >= 0 else 'Hair'
    parts = [('Body', 0), ('EyeRight', eyes), ('EyeLeft', eyes), ('Brows', brows)]
    if not mask: parts += [('Nose', nose), ('Mouth', 0)]
    if ears: parts.append(('EarsUnderHat' if hat >= 0 else 'Ears', 0))
    if hair >= 0: parts.append((group, hair))
    if beard: parts.append(('BeardUnderCloth' if mask else 'Beard', beard))
    if body: parts += [('FootRight', 0), ('FootLeft', 0), ('Shirt', 0), ('Pants', 0)]
    parts += list(wear)
    return [M.put(pieces, g, v, change, low) for g, v in parts]


def shoot(path, angles, center, span, pitch=8, size=420):
    scene = bpy.context.scene
    made = []

    def light(energy, rotation):
        data = bpy.data.lights.new('luz', 'SUN')
        data.energy = energy
        data.angle = 0.1
        lamp = bpy.data.objects.new('luz', data)
        lamp.rotation_euler = rotation
        scene.collection.objects.link(lamp)
        made.append(lamp)
        return lamp

    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    background.inputs[0].default_value = (0.36, 0.42, 0.5, 1)
    background.inputs[1].default_value = 0.75
    data = bpy.data.cameras.new('camera')
    data.type = 'ORTHO'
    data.ortho_scale = span
    camera = bpy.data.objects.new('camera', data)
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.resolution_x = scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    middle = Vector(M.to_blender(center))
    files = []
    key, fill = light(3.0, (0, 0, 0)), light(0.8, (0, 0, 0))
    for i, angle in enumerate(angles):
        lift = pitch
        if isinstance(angle, tuple): angle, lift = angle
        turn, up = math.radians(angle - 90), math.radians(lift)
        direction = Vector((math.cos(turn) * math.cos(up), math.sin(turn) * math.cos(up), math.sin(up)))
        camera.location = middle + direction * 6
        camera.rotation_euler = (-direction).to_track_quat('-Z', 'Y').to_euler()
        key.rotation_euler = (math.radians(46), 0, turn + math.radians(90 - 38))
        fill.rotation_euler = (math.radians(70), 0, turn + math.radians(90 + 60))
        scene.render.filepath = '%s_%d.png' % (path, i)
        bpy.ops.render.render(write_still=True)
        files.append(scene.render.filepath)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
    return files


charcoal, charcoal_dark, olive, olive_dark = (54, 57, 60), (37, 39, 42), (92, 97, 66), (66, 71, 48)
shades = {
    'white': ((255, 255, 255), 'White'), 'black': ((22, 22, 26), 'Black'), 'leather': ((110, 70, 44), 'Leather'), 'leatherDark': ((86, 54, 34), 'CharLeatherDark'), 'rubber': ((40, 40, 44), 'Rubber'),
    'metalLight': ((112, 118, 128), 'MetalLight'), 'metalDark': ((62, 64, 74), 'MetalDark'), 'gold': ((255, 212, 64), 'Gold'), 'lens': ((34, 40, 54), 'CharLens'), 'glass': ((170, 220, 236), 'Glass'), 'fur': ((236, 224, 200), 'CharFur'),
    'tie': ((190, 52, 52), 'ClothRed'), 'lace': ((244, 244, 238), 'CharLace'), 'strap': ((46, 46, 54), 'CharStrap'), 'canvas': ((196, 174, 128), 'CharCanvas'), 'red': ((232, 52, 52), 'Red'), 'star': ((222, 44, 44), 'CharStar'), 'brass': ((216, 172, 84), 'CharBrass'),
    'furDark': ((150, 118, 86), 'CharFurDark'), 'strapWeb': ((74, 76, 86), 'SteelGrayDark'), 'cord': ((110, 78, 52), 'Leather'), 'visor': ((58, 84, 88), 'VisorGlass'), 'visorShine': ((128, 166, 164), 'VisorShine'),
    'gearDark': (charcoal, 'LeadGray'), 'gearDarker': (charcoal_dark, 'ClothBlack'), 'gearOlive': (olive, 'ClothOlive'), 'gearOliveDark': (olive_dark, 'OliveDark'), 'wine': ((112, 32, 46), 'Velvet'), 'wineDark': ((80, 22, 34), 'TimberRedDark'),
    'straw': ((228, 194, 116), 'Hay'), 'strawDark': ((190, 150, 80), 'HayDark'), 'wicker': ((178, 128, 76), 'LogLight'), 'wickerDark': ((130, 88, 50), 'WoodDark'), 'mirror': ((240, 132, 48), 'JumpOrange'), 'mirrorLight': ((255, 196, 96), 'BlossomYellow'),
    'school': ((62, 116, 206), 'ClothBlue'), 'schoolLight': ((255, 206, 70), 'BlossomYellow'),
}
tinted = {}


def tint(main, dark, **colors):
    tinted.clear()
    for name in ('hat', 'glasses', 'mask', 'backpack'):
        tinted[name] = (palette[main], main)
        tinted[name + 'Trim'] = (tuple(int(c * 0.76) for c in palette[main]), dark)
    for name, value in colors.items(): tinted[name] = value


def shade(name): return tinted.get(name) or shades[name]


def dye(name):
    rgb = shade(name)[0]
    key = 'cor_%s_%d_%d_%d' % ((name,) + tuple(rgb))
    material = bpy.data.materials.get(key)
    if material: return material
    material = bpy.data.materials.new(key)
    material.use_nodes = True
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Base Color'].default_value = tuple(linear(c) for c in rgb) + (1.0,)
    shader.inputs['Roughness'].default_value = 0.8
    return material


class Mold:
    ground = False
    weld = False
    light = False

    def __init__(self, name='corpo', crease=40):
        self.name, self.crease, self.points, self.faces, self.slots = name, crease, [], [], []

    def add(self, p):
        self.points.append(tuple(p))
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
            middle = self.middle(ring)
            tone = color(i) if callable(color) else color
            self.face(ring, tone, M.minus(middle, inside(middle) if callable(inside) else inside))

    def middle(self, ring): return tuple(sum(self.points[k][a] for k in ring) / len(ring) for a in range(3))

    def warp(self, change, start=0):
        self.points[start:] = [tuple(change(p)) for p in self.points[start:]]

    def build(self):
        mesh = bpy.data.meshes.new(self.name)
        mesh.from_pydata([M.to_blender(p) for p in self.points], [], [f[::-1] for f in self.faces])
        names = sorted(set(self.slots))
        for name in names: mesh.materials.append(dye(name))
        for polygon, color in zip(mesh.polygons, self.slots):
            polygon.material_index = names.index(color)
            polygon.use_smooth = True
        if self.weld:
            bm = bmesh.new()
            bm.from_mesh(mesh)
            bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0004)
            bm.to_mesh(mesh)
            bm.free()
        mesh.update()
        mesh.set_sharp_from_angle(angle=math.radians(self.crease))
        obj = bpy.data.objects.new(self.name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        return obj


def bend(angle, y):
    _, width, deep, square, _ = M.head_at(max(y, 1.402))
    side, front = math.sin(angle) / max(1e-4, width), math.cos(angle) / max(1e-4, deep)
    return math.atan2(math.copysign(abs(side) ** (square / 2), side), math.copysign(abs(front) ** (square / 2), front))


def skin(angle, y): return M.surface(bend(angle, y), y)
def skin_normal(angle, y): return M.normal(bend(angle, y), y)
def around(angle, front, temple, side, back): return M.around(bend(angle, 1.65), front, temple, side, back)
def lerp(a, b, t): return a + (b - a) * t
def mix(a, b, t): return tuple(p + (q - p) * t for p, q in zip(a, b))
def scaled(a, k): return tuple(p * k for p in a)
def norm(a): return M.unit(a)
def length(a): return math.sqrt(M.dot(a, a))
rise, bell = M.rise, M.bell


def basis(axis, up=(0, 1, 0)):
    a = norm(axis)
    if abs(M.dot(a, up)) > 0.98: up = (0, 0, 1) if abs(a[2]) < 0.9 else (1, 0, 0)
    right = norm(M.cross(up, a))
    return right, M.cross(a, right), a


def spline(points, count, closed=False):
    total = len(points)
    dense = []
    for i in range(total if closed else total - 1):
        pick = lambda k: points[k % total] if closed else points[min(total - 1, max(0, k))]
        a, b, c, d = pick(i - 1), pick(i), pick(i + 1), pick(i + 2)
        for s in range(14):
            t = s / 14
            dense.append(tuple(0.5 * (2 * q + (r - p) * t + (2 * p - 5 * q + 4 * r - e) * t * t + (3 * q - p - 3 * r + e) * t ** 3) for p, q, r, e in zip(a, b, c, d)))
    if not closed: dense.append(tuple(points[-1]))
    loop = dense + [dense[0]] if closed else dense
    lengths = [0.0]
    for a, b in zip(loop, loop[1:]): lengths.append(lengths[-1] + math.dist(a, b))
    out, k = [], 0
    for i in range(count):
        goal = lengths[-1] * i / (count if closed else count - 1)
        while k < len(lengths) - 2 and lengths[k + 1] < goal: k += 1
        t = (goal - lengths[k]) / max(1e-9, lengths[k + 1] - lengths[k])
        out.append(mix(loop[k], loop[k + 1], t))
    return out


def meridian(theta, low, high, steps, surface=skin, normal=skin_normal):
    pole = high is None
    end = 1.8505 if pole else max(low, high)
    dense = []
    for k in range(41):
        y = lerp(low, end, k / 40)
        dense.append((surface(theta, y), normal(theta, min(y, 1.849)) if not (pole and k == 40) else (0.0, 1.0, 0.0)))
    lengths = [0.0]
    for (a, _), (b, _) in zip(dense, dense[1:]): lengths.append(lengths[-1] + math.dist(a, b))
    out, k = [], 0
    for i in range(steps + 1):
        goal = lengths[-1] * i / steps
        while k < 39 and lengths[k + 1] < goal: k += 1
        t = (goal - lengths[k]) / max(1e-9, lengths[k + 1] - lengths[k])
        out.append((mix(dense[k][0], dense[k + 1][0], t), norm(mix(dense[k][1], dense[k + 1][1], t))))
    return out


def shell(mold, bottom, thick, paint, top=None, columns=48, rows=12, span=None, rim=None, under=-0.004, surface=skin, normal=skin_normal, lining='gearDarker', only=None):
    closed = span is None
    start, stop = span or (-math.pi, math.pi)
    count = columns if closed else columns + 1
    pole = top is None
    grid, base = [], []
    for c in range(count):
        theta = lerp(start, stop, c / columns)
        line = meridian(theta, bottom(theta), None if pole else top(theta), rows, surface, normal)
        used = line[:-1] if pole else line
        base.append(line)
        grid.append([mold.add(M.plus(p, n, thick(theta, r / rows))) for r, (p, n) in enumerate(used)])
    height = len(grid[0])
    tone = lambda t, v: paint(t, v) if callable(paint) else paint
    edge = rim or tone(0.0, 0.0)
    for c in range(columns):
        n = (c + 1) % count
        theta = lerp(start, stop, (c + 0.5) / columns)
        for r in range(height - 1):
            ring = [grid[c][r], grid[n][r], grid[n][r + 1], grid[c][r + 1]]
            mold.face(ring, tone(theta, (r + 0.5) / rows), M.plus(base[c][r][1], base[n][r + 1][1]))
    if pole:
        apex = mold.add(M.plus((0, 1.851, -0.01), (0, 1, 0), thick(0.0, 1.0)))
        for c in range(columns): mold.face([grid[c][-1], grid[(c + 1) % count][-1], apex], tone(lerp(start, stop, (c + 0.5) / columns), 1.0), (0, 1, 0))

    def close(row, other, k):
        lip = [mold.add(M.plus(base[c][k][0], base[c][k][1], under)) for c in range(count)]
        for c in range(columns):
            n = (c + 1) % count
            if only and not only(lerp(start, stop, (c + 0.5) / columns)): continue
            mold.face([grid[c][row], grid[n][row], lip[n], lip[c]], edge, M.minus(mold.points[grid[c][row]], mold.points[grid[c][other]]))

    close(0, 1, 0)
    if not pole: close(height - 1, height - 2, rows)
    if not closed:
        for c, o in ((0, 1), (count - 1, count - 2)):
            lip = [mold.add(M.plus(base[c][r][0], base[c][r][1], under)) for r in range(height)]
            for r in range(height - 1): mold.face([grid[c][r], grid[c][r + 1], lip[r + 1], lip[r]], edge, M.minus(mold.points[grid[c][r]], mold.points[grid[o][r]]))
    if Mold.ground and lining:
        inner = [[mold.add(M.plus(base[c][r][0], base[c][r][1], 0.002)) for r in range(height)] for c in range(count)]
        for c in range(columns):
            n = (c + 1) % count
            for r in range(height - 1): mold.face([inner[c][r], inner[n][r], inner[n][r + 1], inner[c][r + 1]], lining, scaled(base[c][r][1], -1))
        if pole:
            apex = mold.add((0, 1.853, -0.01))
            for c in range(columns): mold.face([inner[c][-1], inner[(c + 1) % count][-1], apex], lining, (0, -1, 0))
    return grid


def onhead(theta, y, lift=0.0): return M.plus(skin(theta, y), skin_normal(theta, y), lift)


def track(knots, count, lift=0.0, closed=False, surface=skin, normal=skin_normal):
    points, ups = [], []
    for theta, y, more in spline([tuple(k) if len(k) == 3 else tuple(k) + (0.0,) for k in knots], count, closed):
        up = normal(theta, min(y, 1.849))
        points.append(M.plus(surface(theta, y), up, lift + more))
        ups.append(up)
    return points, ups


def tangent(path, i, closed):
    last = len(path) - 1
    if closed: return norm(M.minus(path[(i + 1) % len(path)], path[i - 1]))
    return norm(M.minus(path[min(last, i + 1)], path[max(0, i - 1)]))


def tube(mold, path, radius, color, sides=8, closed=False, caps=True, up=None, flat=1.0):
    radii = radius if isinstance(radius, (list, tuple)) else [radius] * len(path)
    rings, side = [], None
    for i, p in enumerate(path):
        t = tangent(path, i, closed)
        if side is None: side = norm(M.cross(up or ((0, 1, 0) if abs(t[1]) < 0.9 else (0, 0, 1)), t))
        side = norm(M.minus(side, scaled(t, M.dot(side, t))))
        high = M.cross(t, side)
        rings.append([mold.add(M.plus(M.plus(p, side, radii[i] * math.cos(tau * k / sides)), high, radii[i] * flat * math.sin(tau * k / sides))) for k in range(sides)])
    for a in range(len(path) - 1): mold.bridge(rings[a], rings[a + 1], color, mix(path[a], path[a + 1], 0.5))
    if closed:
        first = mold.points[rings[-1][0]]
        shift = min(range(sides), key=lambda k: math.dist(mold.points[rings[0][k]], first))
        mold.bridge(rings[-1], rings[0][shift:] + rings[0][:shift], color, mix(path[-1], path[0], 0.5))
    if closed or not caps: return rings
    for ring, end, other, r in ((rings[0], path[0], path[1], radii[0]), (rings[-1], path[-1], path[-2], radii[-1])):
        away = norm(M.minus(end, other))
        tip = mold.add(M.plus(end, away, r * 0.5))
        for k in range(sides): mold.face([ring[k], ring[(k + 1) % sides], tip], color, away)
    return rings


def ribbon(mold, path, ups, width, thick, color, closed=False, sink=0.0, caps=True, edge=None):
    wide = width if callable(width) else lambda t: width
    rings = []
    last = len(path) - 1
    for i, p in enumerate(path):
        t = tangent(path, i, closed)
        up = norm(M.minus(ups[i], scaled(t, M.dot(ups[i], t))))
        side = norm(M.cross(t, up))
        w = wide(i / max(1, last)) / 2
        r = min(thick * 0.45, w * 0.4)
        rings.append([mold.add(M.plus(M.plus(p, side, a), up, h)) for a, h in ((-w + r * 0.4, -sink), (-w, thick * 0.35), (-w + r, thick), (w - r, thick), (w, thick * 0.35), (w - r * 0.4, -sink))])
    for a, b in list(zip(range(last), range(1, last + 1))) + ([(last, 0)] if closed else []):
        core = mix(M.plus(path[a], ups[a], thick * 0.3), M.plus(path[b], ups[b], thick * 0.3), 0.5)
        for k in range(6):
            ring = [rings[a][k], rings[b][k], rings[b][(k + 1) % 6], rings[a][(k + 1) % 6]]
            mold.face(ring, edge if edge and k in (0, 1, 3, 4) else color, M.minus(mold.middle(ring), core))
    if closed or not caps: return rings
    mold.face(rings[0], edge or color, M.minus(path[0], path[1]))
    mold.face(rings[-1], edge or color, M.minus(path[-1], path[-2]))
    return rings


def revolve(mold, origin, axis, profile, sides, color, spin=0.0, cap=None, up=(0, 1, 0), back=None, stretch=(1.0, 1.0)):
    right, high, a = basis(axis, up)
    rings = []
    for radius, depth, *_ in profile: rings.append([mold.add(M.plus(M.plus(M.plus(origin, a, depth), right, radius * stretch[0] * math.cos(tau * i / sides + spin)), high, radius * stretch[1] * math.sin(tau * i / sides + spin))) for i in range(sides)])
    for k in range(len(profile) - 1):
        (r0, d0, *_), (r1, d1, *rest) = profile[k], profile[k + 1]
        tone = rest[0] if rest else color
        for i in range(sides):
            j = (i + 1) % sides
            angle = tau * (i + 0.5) / sides + spin
            radial = M.plus(scaled(right, math.cos(angle)), high, math.sin(angle))
            mold.face([rings[k][i], rings[k][j], rings[k + 1][j], rings[k + 1][i]], tone, M.plus(scaled(radial, d1 - d0), a, r0 - r1))
    if cap: mold.face(rings[-1], cap, a)
    if back: mold.face(rings[0], back, scaled(a, -1))
    return rings


def rbox(mold, center, frame, dims, color, bevel=0.3, segments=1, taper=1.0, face=None):
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        k = taper if v.co.z > 0 else 1.0
        v.co = Vector((v.co.x * dims[0] * k, v.co.y * dims[1] * k, v.co.z * dims[2]))
    bmesh.ops.bevel(bm, geom=list(bm.edges) + list(bm.verts), offset=min(dims) * bevel, segments=segments, profile=0.5, affect='EDGES')
    bm.normal_update()
    right, high, out = frame
    index = {v: mold.add(M.plus(M.plus(M.plus(center, right, v.co.x), high, v.co.y), out, v.co.z)) for v in bm.verts}
    for f in bm.faces:
        n = f.normal
        way = M.plus(M.plus(scaled(right, n.x), high, n.y), out, n.z)
        mold.face([index[v] for v in f.verts], face if face and n.z > 0.95 else color, way)
    bm.free()


def blob(mold, center, radii, color, frame=((1, 0, 0), (0, 1, 0), (0, 0, 1)), square=2.0, tall=2.0, rings=7, sides=14, bump=None):
    right, high, out = frame
    lines = []
    for r in range(1, rings):
        phi = math.pi * r / rings - math.pi / 2
        ring = []
        for k in range(sides):
            t = tau * k / sides
            c = M.power(math.cos(phi), tall)
            p = (radii[0] * c * M.power(math.cos(t), square), radii[1] * M.power(math.sin(phi), tall), radii[2] * c * M.power(math.sin(t), square))
            if bump: p = scaled(p, bump(phi, t))
            ring.append(mold.add(M.plus(M.plus(M.plus(center, right, p[0]), high, p[1]), out, p[2])))
        lines.append(ring)
    for a, b in zip(lines, lines[1:]): mold.bridge(a, b, color, center)
    for ring, s in ((lines[0], -1), (lines[-1], 1)):
        tip = mold.add(M.plus(center, high, s * radii[1] * (bump(s * math.pi / 2, 0) if bump else 1)))
        for k in range(sides): mold.face([ring[k], ring[(k + 1) % sides], tip], color, scaled(high, s))


def plate(mold, spot, outline, height, color, lift=0.0, bevel=0.35, edge=None, dome=0.0, sink=0.004, rings=1):
    count = len(outline)
    cx, cy = sum(p[0] for p in outline) / count, sum(p[1] for p in outline) / count
    start = 1.0 - bevel * 0.35
    levels = [(1.0, -sink), (1.0, height * (1 - bevel)), (start, height)]
    levels += [(start * (1 - k / (rings + 1)), height + dome * (1 - (1 - k / (rings + 1)) ** 2)) for k in range(1, rings + 1)]
    loops = []
    for k, h in levels:
        ring = []
        for x, y in outline:
            p, n = spot(cx + (x - cx) * k, cy + (y - cy) * k)
            ring.append(mold.add(M.plus(p, n, lift + h)))
        loops.append(ring)
    core, n = spot(cx, cy)
    for i, (a, b) in enumerate(zip(loops, loops[1:])):
        if i < 2: mold.bridge(a, b, edge or color, M.plus(core, n, lift - sink))
        else:
            for k in range(count): mold.face([a[k], a[(k + 1) % count], b[(k + 1) % count], b[k]], color, n)
    tip = mold.add(M.plus(core, n, lift + height + dome))
    for k in range(count): mold.face([loops[-1][k], loops[-1][(k + 1) % count], tip], color, n)


def headspot(theta, y, turn=0.0, surface=skin, normal=skin_normal, lift=0.045):
    step = 0.02
    over = lambda a, h: M.plus(surface(a, h), normal(a, h), lift)
    around = math.dist(over(theta + step, y), over(theta - step, y)) / (2 * step)
    tall = max(0.25, math.dist(over(theta, min(y + 0.022, 1.845)), over(theta, y - 0.022)) / (min(y + 0.022, 1.845) - y + 0.022))
    c, s = math.cos(turn), math.sin(turn)

    def spot(u, v):
        t, h = theta + (u * c - v * s) / around, min(y + (u * s + v * c) / tall, 1.849)
        return surface(t, h), normal(t, h)
    return spot


def flatspot(center, frame):
    right, high, out = frame
    return lambda u, v: (M.plus(M.plus(center, right, u), high, v), out)


def oval(w, h, square=2.0, count=20, x=0.0, y=0.0): return [(x + w * M.power(math.cos(tau * k / count), square), y + h * M.power(math.sin(tau * k / count), square)) for k in range(count)]


def star(radius, inner=0.42, arms=5): return [((radius if i % 2 == 0 else radius * inner) * math.cos(math.pi / 2 + i * math.pi / arms), (radius if i % 2 == 0 else radius * inner) * math.sin(math.pi / 2 + i * math.pi / arms)) for i in range(arms * 2)]


def headframe(theta, y): return basis(skin_normal(theta, y))
def hatline(t): return around(t, 1.716, 1.7, 1.668, 1.632)


torso_column = [(0.745, 0.222, 0.142, 2.4, 0.0), (0.8, 0.228, 0.152, 2.6, 0.0), (0.86, 0.234, 0.16, 2.7, -0.002), (0.925, 0.229, 0.16, 2.7, 0.004), (0.955, 0.226, 0.161, 2.7, 0.007), (1.0, 0.222, 0.164, 2.7, 0.012), (1.07, 0.222, 0.167, 2.7, 0.016), (1.15, 0.224, 0.164, 2.7, 0.016), (1.215, 0.232, 0.156, 2.7, 0.01), (1.282, 0.252, 0.147, 2.7, 0.002), (1.338, 0.238, 0.133, 2.6, -0.004), (1.368, 0.15, 0.112, 2.3, -0.01)]


def torso_at(y):
    if y <= torso_column[0][0]: return torso_column[0]
    for a, b in zip(torso_column, torso_column[1:]):
        if y <= b[0]: return tuple(p + (q - p) * (y - a[0]) / (b[0] - a[0]) for p, q in zip(a, b))
    return torso_column[-1]


def torso(theta, y):
    _, width, depth, square, offset = torso_at(y)
    return (width * M.power(math.sin(theta), square), y, offset + depth * M.power(math.cos(theta), square))


def torso_normal(theta, y, step=0.004):
    n = norm(M.cross(norm(M.minus(torso(theta, y + step), torso(theta, y - step))), norm(M.minus(torso(theta + step, y), torso(theta - step, y)))))
    radial = M.minus(torso(theta, y), (0, y, torso_at(y)[4]))
    return scaled(n, -1) if M.dot(n, radial) < 0 else n


def text(out, value):
    raw = value.encode('utf8')
    out.extend(struct.pack('<i', len(raw)) + raw)


def clean(entry):
    name, points, normals, colors, triangles = entry
    normals, kept, good = list(normals), [], {}
    for i in range(0, len(triangles), 3):
        a, b, c = triangles[i:i + 3]
        way = M.cross(M.minus(points[b], points[a]), M.minus(points[c], points[a]))
        if M.dot(way, way) < 1e-18: continue
        kept += [a, b, c]
        for k in (a, b, c): good.setdefault(k, norm(way))
    for i, n in enumerate(normals):
        if not 0.9 < length(n) < 1.1: normals[i] = good.get(i, (0.0, 1.0, 0.0))
    return name, points, normals, colors, kept


def record(path, entries):
    entries = [clean(e) for e in entries]
    out = bytearray(b'ILHM' + struct.pack('<ii', 1, len(entries)))
    total = 0
    for name, points, normals, colors, triangles in entries:
        used = sorted(set(colors))
        text(out, name)
        text(out, '')
        out.extend(struct.pack('<3f', 0, 0, 0) + struct.pack('<iiii', len(points), len(triangles), len(used), 0))
        for color in used: text(out, color)
        for p, n, c in zip(points, normals, colors): out.extend(struct.pack('<6fi', *p, *n, used.index(c)))
        out.extend(struct.pack('<%di' % len(triangles), *triangles))
        total += len(triangles) // 3
    full = os.path.join(root, 'Assets/Ilhado/Modelos', path + '.bytes')
    os.makedirs(os.path.dirname(full), exist_ok=True)
    open(full, 'wb').write(out)
    return total


def slotname(color): return color.split('_')[1] if color.startswith('cor_') else color


def worn_entries(molds):
    piles = {}
    for mold in molds:
        obj = mold.build()
        _, points, normals, colors, _, triangles = gather(obj, None)
        for k in range(0, len(triangles), 3):
            corner = triangles[k:k + 3]
            pile = piles.setdefault((mold.name, slotname(colors[corner[0]])), ([], [], [], {}))
            for i in corner:
                spot = pile[3].get((id(mold), i))
                if spot is None:
                    spot = pile[3][id(mold), i] = len(pile[0])
                    pile[0].append(points[i])
                    pile[1].append(normals[i])
                pile[2].append(spot)
        bpy.data.objects.remove(obj, do_unlink=True)
    return [('%s;%s' % key, pile[0], pile[1], ['White'] * len(pile[0]), pile[2]) for key, pile in sorted(piles.items())]


def loose_entry(molds):
    points, normals, colors, triangles = [], [], [], []
    for mold in molds:
        obj = mold.build()
        _, p, n, c, _, t = gather(obj, None)
        start = len(points)
        points += p
        normals += n
        colors += [shade(slotname(k))[1] for k in c]
        triangles += [i + start for i in t]
        bpy.data.objects.remove(obj, do_unlink=True)
    return ('item', points, normals, colors, triangles)


def settle(molds, scale, turn=180.0, pitch=0.0):
    a, b = math.radians(turn), math.radians(pitch)
    for mold in molds:
        spun = []
        for x, y, z in mold.points:
            y, z = y * math.cos(b) - z * math.sin(b), y * math.sin(b) + z * math.cos(b)
            spun.append(((x * math.cos(a) + z * math.sin(a)) * scale, y * scale, (z * math.cos(a) - x * math.sin(a)) * scale))
        mold.points = spun
    everything = [p for m in molds for p in m.points]
    low = min(p[1] for p in everything)
    mx, mz = [(min(p[i] for p in everything) + max(p[i] for p in everything)) / 2 for i in (0, 2)]
    for mold in molds: mold.points = [(x - mx, y - low, z - mz) for x, y, z in mold.points]
    return molds


def slim(molds, budget, keep=0.016):
    whole = Mold('item', 46)
    whole.weld = any(m.weld for m in molds)
    for mold in molds:
        start = len(whole.points)
        whole.points += mold.points
        whole.faces += [[i + start for i in f] for f in mold.faces]
        whole.slots += mold.slots
    obj = whole.build()
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bm.verts.ensure_lookup_table()
    seen, tiny = set(), []
    for v in bm.verts:
        if v in seen: continue
        island, line = [], [v]
        seen.add(v)
        while line:
            w = line.pop()
            island.append(w)
            for e in w.link_edges:
                o = e.other_vert(w)
                if o not in seen:
                    seen.add(o)
                    line.append(o)
        low = [min(w.co[i] for w in island) for i in range(3)]
        high = [max(w.co[i] for w in island) for i in range(3)]
        if math.dist(low, high) < keep: tiny += island
    bmesh.ops.delete(bm, geom=tiny, context='VERTS')
    bmesh.ops.triangulate(bm, faces=bm.faces)
    total = len(bm.faces)
    bm.to_mesh(obj.data)
    bm.free()
    if total > budget:
        cut = obj.modifiers.new('corte', 'DECIMATE')
        cut.ratio = budget / total
        graph = bpy.context.evaluated_depsgraph_get()
        fresh = bpy.data.meshes.new_from_object(obj.evaluated_get(graph))
        obj.modifiers.clear()
        obj.data = fresh
    obj.data.polygons.foreach_set('use_smooth', [True] * len(obj.data.polygons))
    obj.data.set_sharp_from_angle(angle=math.radians(46))
    return obj


def slim_entry(obj):
    _, points, normals, colors, _, triangles = gather(obj, None)
    return ('item', points, normals, [shade(slotname(c))[1] for c in colors], triangles)
