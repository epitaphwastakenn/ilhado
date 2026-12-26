from CHEFOES_escultor import *
import CHEFOES_escultor as escultor
from ilhado_blender import glowing

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
album = os.path.join(root, 'shots', 'modelos')


def lerp(a, b, t): return a + (b - a) * t


def smooth(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def frame(forward, up=(0, 1, 0)): return aim(forward, up).to_3x3()


def spin(euler): return turn(euler).to_3x3()


def plate(geo, p, d, n, length, width, thick, colors, ridge=0.55, front=0.62, back=0.12, mid=0.42, lift=0.0, sink=0.35, skew=0.0, rough=0.055, seed=None):
    p, d, n = vec(p), vec(d).normalized(), vec(n).normalized()
    side = n.cross(d).normalized()
    n = d.cross(side).normalized()
    top, flank, edge = colors
    half = width * 0.5
    pick = random.Random(seed if seed is not None else int(abs(p.x * 131 + p.y * 71 + p.z * 37 + length * 11) * 1000))
    rows = [(0.0, front, 0.55), (mid, 1.0, 1.0), (1.0, back, 0.62)]
    vertices, faces, paint = [], [], []
    for t, w, h in rows:
        base = p + d * length * t + n * (lift * t * t * length) + side * skew * length * t * t
        slip = [pick.uniform(-rough, rough) * length for _ in range(5)]
        wide = [1 + pick.uniform(-rough, rough) * 2 for _ in range(2)]
        vertices += [base - side * half * w * wide[0] * 0.94 - n * thick * sink + d * slip[0], base - side * half * w * wide[0] + n * thick * (1 - ridge) * h + d * slip[0], base + n * thick * h + d * slip[2] + side * pick.uniform(-rough, rough) * width, base + side * half * w * wide[1] + n * thick * (1 - ridge) * h + d * slip[4], base + side * half * w * wide[1] * 0.94 - n * thick * sink + d * slip[4]]
    for i in range(2):
        a, b = i * 5, i * 5 + 5
        faces += [(a, a + 1, b + 1, b), (a + 1, a + 2, b + 2, b + 1), (a + 2, a + 3, b + 3, b + 2), (a + 3, a + 4, b + 4, b + 3), (a + 4, a, b, b + 4)]
        paint += [edge, top if i == 0 else flank, top if i == 0 else flank, edge, edge]
    faces += [(4, 3, 2, 1, 0), (10, 11, 12, 13, 14)]
    paint += [edge, edge]
    a, b, c = vertices[1], vertices[2], vertices[7]
    if (b - a).cross(c - a).dot(n) < 0: faces = [f[::-1] for f in faces]
    return geo.mesh(vertices, faces, paint, 0)


def gem(geo, p, d, r, length, shades, tip=None, sides=6, lean=0.16, turn_=None, neck=0.8, shoulder=0.72):
    start = len(geo.c)
    geo.crystal(p, d, r, length, shades, tip or shades[-1], sides, lean, turn_, neck, shoulder)
    if tip == 'LumeWhite':
        for k in range(sides):
            if k % 3 == 1: geo.c[start + 2 * k + 1] = 'GeodePink'
    return geo


def horn(geo, p, d, r, length, shades, tip='LumeWhite', sides=6, bend=(0, 0, 0), turn_=None, base=0.72, waist=0.3, taper=0.62, at=0.78):
    p, d, bend = vec(p), vec(d).normalized(), vec(bend)
    basis = aim(d)
    turn_ = (p.x * 3.1 + p.z * 1.7) if turn_ is None else turn_
    rings = []
    for t, size in ((0.0, base), (waist, 1.0), (at, taper)):
        ring = []
        for k in range(sides):
            a = turn_ + k * 2 * math.pi / sides
            wide = r * size * (1.0 + 0.14 * math.cos(a * 2 + turn_))
            slope = 0.05 * math.sin(a + turn_) * length * (1 if t else 0)
            ring.append(p + basis @ Vector((math.cos(a) * wide, math.sin(a) * wide, t * length + slope)) + bend * t * t * length)
        rings.append(ring)
    end = p + d * length + bend * length
    vertices = rings[0] + rings[1] + rings[2] + [end]
    faces, colors = [], []
    for i in range(2):
        for k in range(sides):
            m = (k + 1) % sides
            faces.append((i * sides + k, i * sides + m, (i + 1) * sides + m, (i + 1) * sides + k))
            colors.append(shades[(k + i) % len(shades)])
    for k in range(sides):
        m = (k + 1) % sides
        faces.append((2 * sides + k, 2 * sides + m, 3 * sides))
        colors.append(tip if k % 3 != 1 else shades[-1])
    faces.append(tuple(reversed(range(sides))))
    colors.append(shades[0])
    a, b, c = vertices[0], vertices[1], vertices[sides]
    if (b - a).cross(c - a).dot((a + b) / 2 - p) < 0: faces = [f[::-1] for f in faces]
    return geo.mesh(vertices, faces, colors, 0)


def cluster(geo, center, d, count, reach, r, length, palettes, open_=0.55, seed=1, sides=6, low=0.42, high=0.8):
    pick = random.Random(seed)
    center, d = vec(center), vec(d).normalized()
    basis = aim(d)
    horn(geo, center, d, r, length, palettes[0], 'LumeWhite', sides, taper=0.72)
    for i in range(count):
        a = i * 2 * math.pi / count + pick.uniform(-0.25, 0.25)
        off = basis @ Vector((math.cos(a), math.sin(a), 0))
        k = pick.uniform(low, high)
        shades = palettes[(i + 1) % len(palettes)]
        horn(geo, center + off * reach * pick.uniform(0.8, 1.15), d + off * open_ * pick.uniform(0.7, 1.25), r * pick.uniform(0.5, 0.78), length * k, shades, 'LumeWhite' if i % 2 else shades[-1], sides, taper=0.75)


def boulder(geo, c, size, seed, shades, rot=(0, 0, 0), cuts=8, bevel=0.14, chop=0.26):
    light, mid, dark = shades
    pick = lambda face: light if face.normal.y > 0.55 else dark if face.normal.y < -0.3 else mid
    return geo.rock(c, size, seed, pick, rot, cuts, bevel, chop=chop)


def shade(geo, light, mid, dark, high=0.5, low=-0.25):
    result = []
    for face, color in zip(geo.f, geo.c):
        if color != mid:
            result.append(color)
            continue
        a, b, c = (vec(geo.v[i]) for i in face[:3])
        n = (b - a).cross(c - a)
        n = n.normalized().y if n.length > 1e-9 else 0
        result.append(light if n > high else dark if n < low else mid)
    geo.c = result
    return geo


class Skin:
    def __init__(self, name):
        reset()
        self.name = name
        self.bones, self.order, self.layers, self.objects, self.rest = {}, [], {}, {}, {}
        self.props = {}

    def bone(self, name, parent, pivot):
        self.bones[name] = (parent, vec(pivot))
        self.order.append(name)
        return name

    def pivot(self, name): return self.bones[name][1]

    def add(self, layer, geo, weigh):
        self.layers.setdefault(layer, []).append((geo, weigh if callable(weigh) else (lambda p, w=weigh: ((w, 1.0),))))
        return geo

    def prop(self, name, geo): self.props[name] = geo

    def shape(self, name, pieces, bones, shift=(0, 0, 0)):
        index = {b: i for i, b in enumerate(bones)}
        mesh = bpy.data.meshes.new(name)
        bm = bmesh.new()
        deform = bm.verts.layers.deform.verify() if bones else None
        crease = bm.faces.layers.float.new('dobra')
        colors, total = [], 0
        shift = vec(shift)
        for geo, weigh in pieces:
            geo.f = [list(f) for f in geo.f]
            orient(geo)
            made = []
            for p in geo.v:
                q = p - shift
                v = bm.verts.new((-q.x, -q.z, q.y))
                if bones:
                    for bone, w in weigh(p):
                        if w > 0.001: v[deform][index[bone]] = w
                made.append(v)
            for face, color, angle in zip(geo.f, geo.c, geo.a):
                order = [made[i] for i in reversed(face)]
                if len(set(order)) < 3: continue
                try: fresh = bm.faces.new(order)
                except ValueError: continue
                if color not in colors: colors.append(color)
                fresh.material_index = colors.index(color)
                fresh[crease] = angle
                fresh.smooth = True
                total += len(face) - 2
        bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=0.0005)
        bm.normal_update()
        for edge in bm.edges:
            if len(edge.link_faces) != 2: continue
            limit = min(edge.link_faces[0][crease], edge.link_faces[1][crease])
            if limit < 180 and math.degrees(edge.calc_face_angle(0)) > limit: edge.smooth = False
        bm.faces.layers.float.remove(crease)
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
        bm.to_mesh(mesh)
        bm.free()
        for color in colors: mesh.materials.append(swatch(color))
        obj = bpy.data.objects.new(name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        for bone in bones: obj.vertex_groups.new(name=bone)
        if bones: obj['pele'] = True
        print('  %-20s %6d' % (name, total))
        return obj, total

    def build(self):
        total = 0
        for layer, pieces in self.layers.items():
            obj, count = self.shape(layer, pieces, self.order)
            total += count
            self.objects[layer] = obj
            size = len(obj.data.vertices)
            points = np.zeros(size * 3, np.float32)
            obj.data.vertices.foreach_get('co', points)
            points = points.reshape(-1, 3)
            who, much = np.zeros((size, 4), int), np.zeros((size, 4))
            for i, v in enumerate(obj.data.vertices):
                pairs = sorted(((g.weight, g.group) for g in v.groups), reverse=True)[:4]
                s = sum(w for w, _ in pairs) or 1.0
                for k, (w, g) in enumerate(pairs): who[i, k], much[i, k] = g, w / s
            self.rest[layer] = (np.stack([-points[:, 0], points[:, 2], -points[:, 1]], -1).astype(float), who, much)
        print('TOTAL', self.name, total)
        return total

    def export(self):
        made = {}
        for name in self.order:
            parent, pivot = self.bones[name]
            empty = bpy.data.objects.new(name, None)
            empty.location = (-pivot.x, -pivot.z, pivot.y)
            bpy.context.scene.collection.objects.link(empty)
            if parent:
                empty.parent = made[parent]
                bpy.context.view_layer.update()
                empty.matrix_parent_inverse = made[parent].matrix_world.inverted()
            made[name] = empty
        pieces = [self.objects[k] for k in self.objects]
        extra = []
        for name, geo in self.props.items():
            obj, _ = self.shape(name, [(geo, None)], [])
            extra.append(obj)
        bpy.context.view_layer.update()
        export('CHEFOES/' + self.name, list(made.values()) + pieces + extra)
        for obj in list(made.values()) + extra: bpy.data.objects.remove(obj, do_unlink=True)

    def pose(self, world):
        matrices = np.zeros((len(self.order), 3, 4))
        for i, name in enumerate(self.order):
            r, p = world[name]
            pivot = self.bones[name][1]
            shift = vec(p) - r @ pivot
            for a in range(3):
                for c in range(3): matrices[i, a, c] = r[a][c]
                matrices[i, a, 3] = shift[a]
        for layer, obj in self.objects.items():
            points, who, much = self.rest[layer]
            full = np.concatenate([points, np.ones((len(points), 1))], -1)
            out = np.zeros_like(points)
            for k in range(4): out += (np.einsum('nij,nj->ni', matrices[who[:, k]], full) * much[:, k:k + 1])
            flat = np.stack([-out[:, 0], -out[:, 2], out[:, 1]], -1).astype(np.float32).reshape(-1)
            obj.data.vertices.foreach_set('co', flat)
            obj.data.update()
        bpy.context.view_layer.update()


def dress(dark):
    for material in bpy.data.materials:
        if not material.use_nodes: continue
        shader = next((n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'), None)
        if shader is None: continue
        name = material.name.split('.')[0]
        color = tuple(linear_of(name)) + (1.0,)
        glass = material.get('vidro', False)
        hot = name in glowing or name in ('GeodePurple', 'LumeBlueDeep', 'VeilDeep')
        strength = {'LumeWhite': 1.5, 'GeodePink': 1.1, 'LumeViolet': 0.8, 'GeodePurple': 0.5}.get(name, 0.7) if hot else 0.0
        shader.inputs['Emission Color'].default_value = color
        shader.inputs['Emission Strength'].default_value = strength * (1.35 if dark else 0.8) * (0.8 if glass else 1.0)
        shader.inputs['Roughness'].default_value = 0.25 if hot else 0.8
        if glass:
            shader.inputs['Alpha'].default_value = 0.72
            material.surface_render_method = 'BLENDED'


def linear_of(name):
    from ilhado_blender import linear
    return [linear(c) for c in palette.get(name, (255, 0, 255))]


def bloom(path, amount=0.55):
    image = bpy.data.images.load(path)
    w, h = image.size
    data = np.array(image.pixels[:], np.float32).reshape(h, w, 4)
    rgb = data[..., :3]
    lum = rgb.max(-1, keepdims=True)
    hot = rgb * np.clip((lum - 0.62) / 0.38, 0, 1)
    glow = np.zeros_like(rgb)
    for radius in (4, 12, 30):
        kernel = np.exp(-0.5 * (np.arange(-radius * 2, radius * 2 + 1) / radius) ** 2)
        kernel /= kernel.sum()
        soft = np.apply_along_axis(lambda r: np.convolve(r, kernel, 'same'), 0, hot)
        glow += np.apply_along_axis(lambda r: np.convolve(r, kernel, 'same'), 1, soft)
    data[..., :3] = np.clip(1 - (1 - rgb) * (1 - np.clip(glow * amount, 0, 1)), 0, 1)
    image.pixels = data.reshape(-1)
    image.save()
    bpy.data.images.remove(image)


def shoot(skin, name, views, dark=False, size=(900, 600), ground=True, man=(0, 0, 0), lamps=(), extra=()):
    os.makedirs(album, exist_ok=True)
    scene = bpy.context.scene
    dress(dark)
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    sky = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    sky.inputs[0].default_value = (0.012, 0.03, 0.05, 1) if dark else (0.36, 0.46, 0.56, 1)
    sky.inputs[1].default_value = 1.0 if dark else 0.75
    made = []
    suns = ((0.35, (30, 0, 30), (0.45, 0.75, 1.0)), (0.12, (65, 0, 230), (0.7, 0.5, 1.0))) if dark else ((3.4, (52, 0, 40), (1, 1, 1)), (0.8, (60, 0, 220), (1, 1, 1)))
    for energy, rotation, color in suns:
        data = bpy.data.lights.new('luz', 'SUN')
        data.energy, data.angle, data.color = energy, 0.02, color
        light = bpy.data.objects.new('luz', data)
        light.rotation_euler = [math.radians(a) for a in rotation]
        scene.collection.objects.link(light)
        made.append(light)
    for p, energy, color in lamps:
        data = bpy.data.lights.new('lampada', 'POINT')
        data.energy, data.color, data.shadow_soft_size = energy, color, 0.6
        light = bpy.data.objects.new('lampada', data)
        light.location = (-p[0], -p[2], p[1])
        scene.collection.objects.link(light)
        made.append(light)
    if man is not None:
        body = bpy.data.meshes.new('gente')
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1.0)
        for v in bm.verts: v.co = Vector((v.co.x * 0.6, v.co.y * 0.4, (v.co.z + 0.5) * 1.8))
        bm.to_mesh(body)
        bm.free()
        body.materials.append(swatch('ClothRed'))
        person = bpy.data.objects.new('gente', body)
        person.location = (-man[0], -man[2], man[1])
        scene.collection.objects.link(person)
        made.append(person)
    if ground:
        floor = bpy.data.meshes.new('chao')
        floor.from_pydata([(-160, -160, 0), (160, -160, 0), (160, 160, 0), (-160, 160, 0)], [], [(0, 1, 2, 3)])
        floor.materials.append(swatch('CavernMossDark' if dark else 'CavernRockLight'))
        plane = bpy.data.objects.new('chao', floor)
        scene.collection.objects.link(plane)
        made.append(plane)
    data = bpy.data.cameras.new('camera')
    camera = bpy.data.objects.new('camera', data)
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    try: scene.eevee.taa_render_samples = 24
    except AttributeError: pass
    files = []
    for i, view in enumerate(views):
        eye, target, fov = view[:3]
        eye, target = Vector((-eye[0], -eye[2], eye[1])), Vector((-target[0], -target[2], target[1]))
        data.type = 'ORTHO' if fov < 0 else 'PERSP'
        if fov < 0: data.ortho_scale = -fov
        else: data.angle = math.radians(fov)
        data.clip_end = 600
        camera.location = eye
        camera.rotation_euler = (target - eye).to_track_quat('-Z', 'Y').to_euler()
        path = os.path.join(album, '%s_%s_%d.png' % (skin.name, name, i))
        scene.render.filepath = path
        bpy.ops.render.render(write_still=True)
        if dark: bloom(path)
        files.append(path)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
    print('FOTOS', len(files), files[0])
    return files


def orbit(center, distance, angle, height, fov):
    a = math.radians(angle)
    c = vec(center)
    return (c.x + math.sin(a) * distance, height, c.z + math.cos(a) * distance), tuple(c), fov


class Rig:
    def __init__(self, skin):
        self.skin = skin
        self.world = {}

    def put(self, bone, r, p=None):
        parent, pivot = self.skin.bones[bone]
        if p is None:
            pr, pp = self.world[parent]
            p = pp + pr @ (pivot - self.skin.pivot(parent))
        self.world[bone] = (r, vec(p))
        return self.world[bone]

    def at(self, bone, point):
        r, p = self.world[bone]
        return p + r @ (vec(point) - self.skin.pivot(bone))

    def bend(self, bone, euler=(0, 0, 0)):
        parent = self.skin.bones[bone][0]
        return self.put(bone, self.world[parent][0] @ spin(euler))

    def reach(self, upper, lower, end, goal, pole):
        s = self.skin
        parent, pivot = s.bones[upper]
        pr, pp = self.world[parent]
        a = pp + pr @ (pivot - s.pivot(parent))
        goal, pole = vec(goal), vec(pole).normalized()
        rest1, rest2 = s.pivot(lower) - pivot, s.pivot(end) - s.pivot(lower)
        l1, l2 = rest1.length, rest2.length
        way = goal - a
        d = min(max(way.length, abs(l1 - l2) + 0.05), (l1 + l2) * 0.995)
        way.normalize()
        side = pole - way * pole.dot(way)
        side.normalize()
        cos = (l1 * l1 + d * d - l2 * l2) / (2 * l1 * d)
        knee = a + way * (l1 * cos) + side * (l1 * math.sqrt(max(0, 1 - cos * cos)))
        foot = a + way * d
        whole = rest1 + rest2
        restSide = rest1 - whole * (rest1.dot(whole) / whole.length_squared)
        restSide.normalize()
        for bone, rest, now in ((upper, rest1, knee - a), (lower, rest2, foot - knee)):
            r = frame(now, side) @ frame(rest, restSide).transposed()
            self.world[bone] = (r, a if bone == upper else knee)
        return foot
