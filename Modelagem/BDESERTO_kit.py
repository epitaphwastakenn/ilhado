from BICHOS_corpo import *

shell, rim, skin, dark, pale, meat, deep, light = 'AlienShell', 'AlienShellLight', 'AlienSkin', 'AlienSkinDark', 'AlienPale', 'AlienFlesh', 'AlienFleshDark', 'LichGlow'
rascunho = os.path.abspath(os.path.join(root, '..', '..', 'rascunho', 'BDESERTO', 'f'))


def smooth(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def curve(t, *keys):
    if t <= keys[0][0]: return keys[0][1]
    for (a, u), (b, v) in zip(keys, keys[1:]):
        if t <= b: return u + (v - u) * smooth((t - a) / max(1e-9, b - a))
    return keys[-1][1]


def line(t, *keys):
    return float(np.interp(t, [k[0] for k in keys], [k[1] for k in keys]))


def spin(axis, angle):
    x, y, z = unit(vec(*axis))
    c, s = math.cos(math.radians(angle)), math.sin(math.radians(angle))
    k = 1 - c
    return np.array([[c + x * x * k, x * y * k - z * s, x * z * k + y * s], [y * x * k + z * s, c + y * y * k, y * z * k - x * s], [z * x * k - y * s, z * y * k + x * s, c + z * z * k]])


def eulers(m):
    x = math.asin(max(-1.0, min(1.0, -m[1, 2])))
    return math.degrees(x), math.degrees(math.atan2(m[0, 2], m[2, 2])), math.degrees(math.atan2(m[1, 0], m[1, 1]))


def solid(pile, outer, inner, tint, bone, smooth_=50):
    outer, inner = np.asarray(outer, float), np.asarray(inner, float)
    n, m = outer.shape[:2]
    points = np.concatenate([outer.reshape(-1, 3), inner.reshape(-1, 3)])
    size, faces, tones = n * m, [], []
    for i in range(n - 1):
        for j in range(m - 1):
            a, b, c, d = i * m + j, i * m + j + 1, (i + 1) * m + j, (i + 1) * m + j + 1
            u, v = (i + 0.5) / (n - 1), (j + 0.5) / (m - 1)
            faces += [(a, c, d), (a, d, b), (a + size, d + size, c + size), (a + size, b + size, d + size)]
            tones += [tint(u, v, 0)] * 2 + [tint(u, v, 1)] * 2
    edge = [(0, j, 0, j + 1) for j in range(m - 1)] + [(i, m - 1, i + 1, m - 1) for i in range(n - 1)] + [(n - 1, j + 1, n - 1, j) for j in range(m - 1)] + [(i + 1, 0, i, 0) for i in range(n - 1)]
    for i0, j0, i1, j1 in edge:
        a, b = i0 * m + j0, i1 * m + j1
        faces += [(a, b, b + size), (a, b + size, a + size)]
        tones += [tint((i0 + i1) / 2 / (n - 1), (j0 + j1) / 2 / (m - 1), 2)] * 2
    points, faces, tones = np.array(points), np.array(faces), np.array(tones, dtype=object)
    middle = outer.reshape(-1, 3).mean(axis=0) - inner.reshape(-1, 3).mean(axis=0)
    first = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    lift = np.repeat((outer - inner)[:-1, :-1].reshape(-1, 3), 2, axis=0)
    top = np.zeros(len(faces), bool)
    for k in range(0, (n - 1) * (m - 1)): top[k * 4:k * 4 + 2] = True
    if np.sum(first[top] * lift) < 0: faces = faces[:, ::-1]
    ground = np.linalg.norm(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]), axis=1) > 1e-10
    start = len(pile.faces)
    pile.raw(points, faces, 'White', bone, smooth_)
    pile.colors[start:] = tones[ground]
    return pile


def frame_of(axis, out):
    a = unit(vec(*axis))
    o = vec(*out)
    o = unit(o - a * (o @ a))
    return a, o, np.cross(a, o)


def petal(pile, glow, origin, axis, out, length, wide, bone, half=58.0, thick=0.02, belly=0.36, base=0.42, tip=0.02, curl=0.0, ridge=0.35, rows=9, cols=7, teeth=0, tooth=0.05, veins=True, inside=None, edge=None, gap=0.0, notch=0.0, spots=0):
    a, o, s = frame_of(axis, out)
    origin = vec(*origin)
    inside = inside or meat

    def radius(u):
        r = base + (1 - base) * math.sin(min(1.0, u / belly) * math.pi / 2) if u < belly else tip + (1 - tip) * math.cos((u - belly) / (1 - belly) * math.pi / 2) ** 0.8
        return wide * r

    def spot(u, v, lift):
        f = math.radians(half) * (v * 2 - 1) * (1 - notch * u ** 3)
        r = radius(u)
        bump = ridge * thick * max(0.0, 1 - abs(v * 2 - 1) * 2.4) * math.sin(math.pi * min(1, u * 1.05)) if lift > 0 else 0
        fat = thick * (0.45 + 0.55 * math.sin(math.pi * v)) * (0.35 + 0.65 * math.sin(math.pi * min(1.0, u * 0.9 + 0.12)))
        d = o * math.cos(f) + s * math.sin(f)
        return origin + a * (length * u) + d * (r + (fat + bump if lift > 0 else 0)) + o * (curl * u ** 2.4)

    us = [i / (rows - 1) for i in range(rows)]
    inner_ = np.linspace(0.07, 0.93, cols - 2)
    vs = [0.0] + list(inner_) + [1.0]
    outer = [[spot(u, v, 1) for v in vs] for u in us]
    inner = [[spot(u, v, 0) for v in vs] for u in us]

    def tint(u, v, side):
        w = abs(v * 2 - 1)
        if side == 0: return rim if w > 1 - 1.2 / (cols - 1) or u > 1 - 1.0 / (rows - 1) else shell
        if side == 2: return edge or rim
        return deep if u < 0.2 or w < 0.22 else inside

    solid(pile, outer, inner, tint, bone)
    if veins and glow is not None:
        for v0, u0, u1 in ((0.5, 0.18, 0.82), (0.24, 0.3, 0.62), (0.76, 0.3, 0.62)):
            path = [spot(u, 0.5 + (v0 - 0.5) * (0.5 + 1.0 * (u - u0) / (u1 - u0) * 0.7), 0) - (o * math.cos(math.radians(half) * (v0 * 2 - 1)) + s * math.sin(math.radians(half) * (v0 * 2 - 1))) * thick * 0.12 for u in np.linspace(u0, u1, 5)]
            glow.tube(path, [thick * k for k in (0.2, 0.3, 0.26, 0.18, 0.06)], light, bone, 5, 70)
    for i in range(teeth):
        for q in (0, 1):
            u = 0.3 + 0.6 * i / max(1, teeth - 1)
            p = spot(u, 0.035 if q == 0 else 0.965, 0)
            f = math.radians(half) * (-1 if q == 0 else 1)
            d = o * math.cos(f) + s * math.sin(f)
            size = tooth * (0.65 + 0.35 * math.sin(math.pi * u))
            pile.spike(p + d * thick * 0.1, p - d * size * 0.85 + a * size * 0.45, size * 0.24, 'Bone', bone, 5, tuple(-a * size * 0.12), 70, False, 2)
    for i in range(spots):
        u = 0.3 + 0.42 * i / max(1, spots - 1)
        p, q = spot(u, 0.5, 1), spot(u, 0.5, 0)
        n = unit(p - q)
        lantern(pile, glow, p - n * thick * 0.25, n, thick * (0.62 - 0.1 * i), bone)
    return spot


def tier(pile, spot, u0, u1, bone, lift=0.05, low=0.016, wide=(0.08, 0.92), point=0.12, rows=5, cols=11, tone=shell, edge=rim, keel=0.0, taper=0.0, under=dark):
    def place(i, j, top):
        w = 2 * j / (cols - 1) - 1
        s = i / (rows - 1)
        start = u0 + point * abs(w) ** 1.5
        u = start + (u1 - start) * s
        half = (wide[1] - wide[0]) / 2 * (1 - taper * s)
        v = (wide[0] + wide[1]) / 2 + w * half
        c = spot(u, v, 1)
        n = unit(np.cross(spot(min(1, u + 0.02), v, 1) - spot(max(0, u - 0.02), v, 1), spot(u, min(1, v + 0.02), 1) - spot(u, max(0, v - 0.02), 1)))
        out = spot(0.3, 0.5, 1) - spot(0.3, 0.5, 0)
        n = n if n @ out > 0 or n @ (c - spot(u, v, 0)) > 0 else -n
        h = lift + (low - lift) * s ** 0.8
        return c + n * ((h * (1 - 0.35 * abs(w) ** 4) + keel * max(0, 1 - abs(w) * 3.2) * (1 - 0.5 * s)) if top else -0.012)

    outer, inner = [[place(i, j, True) for j in range(cols)] for i in range(rows)], [[place(i, j, False) for j in range(cols)] for i in range(rows)]
    return solid(pile, outer, inner, lambda u, v, side: edge if side == 2 or side == 0 and u < 1.05 / (rows - 1) else tone if side == 0 else under, bone, 42)


def lantern(pile, glow, center, normal, size, bone, ring=shell, tone=light, tall=0.75):
    frame = facing(normal, (0.13, 1, 0.21))
    center = vec(*center)
    if ring: pile.sphere(center, (size * 1.42, size * 1.42, size * 0.5), ring, bone, frame, 4, 9)
    glow.sphere(center + frame[:, 2] * size * 0.16, (size, size, size * tall), tone, bone, frame, 5, 9)


def plate(pile, center, along, out, size, bone, arc=70.0, lift=0.02, thick=0.018, rows=5, cols=9, tip=0.35, sag=0.0, tone=shell, edge=rim, under=dark, point=0.0):
    a, o, s = frame_of(along, out)
    center = vec(*center)
    length, wide = size

    def spot(u, v, top):
        w = v * 2 - 1
        narrow = 1 - tip * u ** 2
        f = math.radians(arc) * w * narrow
        reach = length * (u - 0.5) * (1 - point * abs(w) ** 1.6)
        r = wide + lift * u + (thick * (1 - 0.5 * abs(w) ** 3) * (0.6 + 0.4 * math.sin(math.pi * u)) if top else 0)
        return center + a * reach + (o * math.cos(f) + s * math.sin(f)) * r - o * wide - o * (sag * u * u)

    us, vs = [i / (rows - 1) for i in range(rows)], [j / (cols - 1) for j in range(cols)]
    outer, inner = [[spot(u, v, True) for v in vs] for u in us], [[spot(u, v, False) for v in vs] for u in us]
    return solid(pile, outer, inner, lambda u, v, side: (edge if u > 1 - 1.1 / (rows - 1) or side == 2 else tone) if side != 1 else under, bone, 55)


def sweep(pile, path, sections, tones, bone, up=(0, 0, 1), smooth_=40):
    path = np.asarray(path, float)
    n, k = len(path), len(sections[0])
    points = []
    for i in range(n):
        d = unit(path[min(n - 1, i + 1)] - path[max(0, i - 1)])
        a = unit(np.cross(up, d))
        b = np.cross(d, a)
        points += [path[i] + a * x + b * y for x, y in sections[i]]
    faces, tint = [], []
    for i in range(n - 1):
        for s in range(k):
            a, b, c, d = i * k + s, i * k + (s + 1) % k, (i + 1) * k + s, (i + 1) * k + (s + 1) % k
            faces += [(a, b, d), (a, d, c)]
            tint += [tones[s]] * 2
    points += [path[0], path[-1]]
    for s in range(k):
        faces += [(n * k, (s + 1) % k, s), (n * k + 1, (n - 1) * k + s, (n - 1) * k + (s + 1) % k)]
        tint += [tones[0]] * 2
    points, faces, tint = np.array(points), np.array(faces), np.array(tint, dtype=object)
    middle = np.repeat(path, k, axis=0)
    first = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    body = slice(0, (n - 1) * k * 2)
    if np.sum(first[body] * (points[faces[body, 0]] - middle[faces[body, 0]])) < 0: faces = faces[:, ::-1]
    keep = np.linalg.norm(first, axis=1) > 1e-10
    start = len(pile.faces)
    pile.raw(points, faces, 'White', bone, smooth_)
    pile.colors[start:] = tint[keep]
    return pile


def claw(pile, base, tip, radius, bone, tone=shell, point='Bone', bend=(0, 0, 0), sides=6, flat=1.0, split=0.55, up=(0, 1, 0)):
    base, tip, bend = vec(*base), vec(*tip), vec(*bend)
    at = lambda t: base + (tip - base) * t + bend * 4 * t * (1 - t)
    fat = lambda t: radius * max(0.05, (1 - t) ** 0.8)
    a, b = np.linspace(0, split, 4), np.linspace(split - 0.02, 1, 4)
    pile.tube([at(t) for t in a], [fat(t) for t in a], tone, bone, sides, 70, flat, up)
    pile.tube([at(t) for t in b], [fat(t) * 0.86 for t in b], point, bone, sides, 70, flat, up)
    return pile


class Carne(Massa):
    def __init__(self, body, voxel=0.011, soft=0.045):
        super().__init__(voxel, soft)
        self.body = body

    def weights(self, points):
        near = {}
        for s in self.shapes:
            if s.cut: continue
            d = s.distance(points)
            near[s.bone] = np.minimum(near[s.bone], d) if s.bone in near else d
        names = list(near)
        table = np.stack([near[n] for n in names], axis=1)
        owner = table.argmin(axis=1)
        kin = np.array([[a == b or self.body.bones[a][1] == b or self.body.bones[b][1] == a for b in names] for a in names])
        table = np.where(kin[owner], np.exp(-(table - table.min(axis=1, keepdims=True)) / self.soft), 0)
        table[table < 0.04] = 0
        table /= table.sum(axis=1, keepdims=True)
        return {names[i]: table[:, i] for i in range(len(names))}


class Bicho(Model):
    folder = 'BICHOS'

    def __init__(self, name):
        super().__init__(name)

    def at(self, bone):
        return self.bones[bone][0]

    def finish(self):
        plain = dict(self.bones)
        made = self.build()
        for obj in made:
            if obj.type == 'EMPTY' and obj.name in plain: obj.name = 'osso;' + obj.name
        export(self.folder + '/' + self.name, made)
        return made


def person(at=(0, 0, 0), tall=1.8, tone='SteelGrayDark'):
    pile = Pile()
    x, y, z = at
    pile.sphere((x, y + tall - 0.14, z), (0.11, 0.14, 0.12), tone, 'raiz')
    pile.tube([(x, y + 0.85, z), (x, y + 1.2, z), (x, y + tall - 0.33, z)], [(0.16, 0.1), (0.2, 0.12), (0.17, 0.1)], tone, 'raiz', 10)
    for s in (-1, 1):
        pile.tube([(x + s * 0.1, y, z), (x + s * 0.09, y + 0.86, z)], [0.06, 0.09], tone, 'raiz', 8)
        pile.tube([(x + s * 0.23, y + tall - 0.4, z), (x + s * 0.27, y + 0.8, z)], [0.055, 0.04], tone, 'raiz', 8)
    return pile


def clean(keep=('CAMERA',)):
    for obj in list(bpy.data.objects): bpy.data.objects.remove(obj, do_unlink=True)


def shot(name, piles, eye, look, lens=35, size=(900, 700), mood='claro', lamps=(), floor=True, wall=None):
    clean()
    scene = bpy.context.scene
    stage = Model.__new__(Model)
    stage.name, stage.bones, stage.parts = 'foto', {'raiz': (np.zeros(3), None)}, []
    for i, pile in enumerate(piles):
        copy = Pile()
        copy.points, copy.faces, copy.colors, copy.normals = pile.points, pile.faces, pile.colors, pile.normals
        copy.skins = {'raiz': np.ones(len(pile.points))}
        stage.part('p%d' % i, copy)
    if floor:
        ground = Pile()
        r = 60
        ground.raw([(-r, 0, -r), (-r, 0, r), (r, 0, r), (r, 0, -r)], [(0, 1, 2), (0, 2, 3)], 'ConcreteDark' if mood == 'escuro' else 'Concrete', 'raiz')
        stage.part('chao', ground)
    if wall is not None:
        back = Pile()
        x0, x1, z, h = wall
        back.raw([(x0, 0, z), (x1, 0, z), (x1, h, z), (x0, h, z)], [(0, 1, 2), (0, 2, 3), (0, 2, 1), (0, 3, 2)], 'LabTeal', 'raiz')
        stage.part('parede', back)
    stage.build()
    for material in bpy.data.materials: material.use_backface_culling = True
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    back = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    tones = {'claro': ((0.42, 0.45, 0.48, 1), 0.8), 'escuro': ((0.05, 0.06, 0.08, 1), 0.35), 'zona': ((0.2, 0.21, 0.2, 1), 0.5)}
    back.inputs[0].default_value, back.inputs[1].default_value = tones[mood]
    place = lambda p: Vector((-p[0], -p[2], p[1]))
    if mood == 'claro':
        for energy, turn in ((2.6, (48, 0, 215)), (0.7, (62, 0, 30))):
            data = bpy.data.lights.new('sol', 'SUN')
            data.energy = energy
            sun = bpy.data.objects.new('sol', data)
            sun.rotation_euler = [math.radians(v) for v in turn]
            scene.collection.objects.link(sun)
    for p, power, tone in lamps:
        data = bpy.data.lights.new('lampada', 'POINT')
        data.energy, data.color, data.shadow_soft_size = power, tone, 0.12
        lamp = bpy.data.objects.new('lampada', data)
        lamp.location = place(p)
        scene.collection.objects.link(lamp)
    data = bpy.data.cameras.new('camera')
    data.lens, data.clip_end = lens, 300
    camera = bpy.data.objects.new('camera', data)
    camera.location = place(eye)
    camera.rotation_euler = (place(look) - place(eye)).to_track_quat('-Z', 'Y').to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    try: scene.eevee.taa_render_samples = 24
    except AttributeError: pass
    os.makedirs(rascunho, exist_ok=True)
    scene.render.filepath = os.path.join(rascunho, name + '.png')
    bpy.ops.render.render(write_still=True)
    print('FOTO', name)


def moved(pile, at=(0, 0, 0), yaw=0.0):
    out = Pile()
    turn = euler(0, yaw)
    out.points, out.faces, out.colors, out.normals, out.skins = pile.points @ turn.T + vec(*at), pile.faces, pile.colors, pile.normals @ turn.T, pile.skins
    return out


def joined(body, look=None):
    out = Pile()
    for label, pile, _ in body.parts:
        if look is None or label.split(';')[1] in (look, 'todos'): out.join(pile)
    return out


def posed(body, turns, offset=(0, 0, 0), look=None):
    from BDESERTO_anima import skinned, Pose
    return moved(skinned(body, joined(body, look), Pose(turns)), offset)
