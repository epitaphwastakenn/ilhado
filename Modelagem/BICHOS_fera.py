from BICHOS_corpo import *
from mathutils.bvhtree import BVHTree

brilho = 'MangeGlow'
tag = 'JumpOrange'


class Place:
    def __init__(self, origin, rot=None, scale=1.0):
        self.o, self.r, self.s = vec(*origin), np.eye(3) if rot is None else rot, scale

    def p(self, x, y, z):
        return self.o + self.r @ (vec(x, y, z) * self.s)

    def d(self, x, y, z):
        return self.r @ vec(x, y, z)

    def sides(self, both):
        return (1, -1) if both else (1,)

    def ball(self, m, c, s, bone, k=0.03, rot=None, both=False, cut=False):
        s = vec(s, s, s) if np.isscalar(s) else vec(*s)
        rot = np.eye(3) if rot is None else rot
        for side in self.sides(both):
            flat = np.diag([side, 1.0, 1.0])
            m.ball(self.p(c[0] * side, c[1], c[2]), s * self.s, bone, k * self.s, self.r @ flat @ rot @ flat, False, cut)
        return self

    def cone(self, m, a, b, ra, rb, bone, k=0.03, both=False, cut=False):
        for side in self.sides(both): m.cone(self.p(a[0] * side, a[1], a[2]), self.p(b[0] * side, b[1], b[2]), ra * self.s, rb * self.s, bone, k * self.s, False, cut)
        return self

    def box(self, m, c, s, bone, k=0.02, rot=None, round=0.01, both=False, cut=False):
        rot = np.eye(3) if rot is None else rot
        for side in self.sides(both):
            flat = np.diag([side, 1.0, 1.0])
            m.box(self.p(c[0] * side, c[1], c[2]), vec(*s) * self.s, bone, k * self.s, self.r @ flat @ rot @ flat, round * self.s, False, cut)
        return self

    def brush(self, c, s, rot=None):
        s = vec(s, s, s) if np.isscalar(s) else vec(*s)
        return brush(self.p(*c), s * self.s, self.r if rot is None else self.r @ rot)

    def stroke(self, a, b, ra, rb):
        return stroke(self.p(*a), self.p(*b), ra * self.s, rb * self.s)

    def put(self, pile, local):
        local.points = local.points * self.s
        return pile.join(local.moved(self.r, self.o))


def tufts(m, spots, bone, k=0.04):
    for (x, y, z), (dx, dy, dz), r in spots: m.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.008, bone, k)
    return m


def tumor(m, glow, centers, bone, layer='pele', lift=0.0, open_=True, seed=1, tone=brilho):
    random = sorte.Random(seed)
    m.on(layer)
    for i, (c, r) in enumerate(centers):
        m.ball(c, r, bone, r * 0.7)
        if not open_: continue
        spot, n = onto(m, vec(*c), unit(vec(random.uniform(-1, 1), random.uniform(0.2, 1), random.uniform(-0.6, 0.6)) + unit(vec(c[0], 0.6 * abs(c[0]) + 0.05, 0.0)) * 1.4), 0.0, 0.7, layer)
        frame = facing(n)
        m.ball(spot + n * r * 0.1, (r * 0.44, r * 0.6, r * 0.42), bone, r * 0.12, frame, cut=True)
        glow.sphere(spot - n * r * 0.22, (r * 0.42, r * 0.58, r * 0.3), tone, bone, frame, 5, 9)
        m.stain(layer, 'MangeSore', inside(brush(spot, (r * 0.62, r * 0.8, r * 0.7), frame)))
    return m


def tagged(pile, spot, frame, bone, number, tone=tag, size=1.0):
    spot = vec(*spot)
    pile.block(spot + frame @ (vec(0, -0.028, 0) * size), np.array([0.05, 0.06, 0.008]) * size, tone, bone, 0.003 * size, frame)
    pile.block(spot + frame @ (vec(0, 0.004, 0) * size), np.array([0.018, 0.018, 0.016]) * size, 'LeadGray', bone, 0.003 * size, frame)
    digits(pile, spot + frame @ (vec(0, -0.03, 0.0058) * size), frame, number, 0.026 * size, 'Black', bone, 0.0024 * size)
    return pile


def solve(root, knee, foot, goal, pole=None):
    upper, lower = knee - root, foot - knee
    a, b = np.linalg.norm(upper), np.linalg.norm(lower)
    line = goal - root
    size = np.linalg.norm(line)
    distance = min(max(size, abs(a - b) * 1.05 + 0.001), (a + b) * 0.996)
    direction = line / max(size, 1e-9)
    rest = unit(foot - root)
    if pole is None:
        side = upper - rest * (upper @ rest)
        pole = arc(rest, direction) @ side
    pole = pole - direction * (pole @ direction)
    pole = unit(pole)
    along_ = (a * a - b * b + distance * distance) / (2 * distance)
    high = math.sqrt(max(0.0, a * a - along_ * along_))
    bend = direction * along_ + pole * high
    return arc(upper, bend), arc(lower, direction * distance - bend), root + direction * distance


def arc(a, b):
    a, b = unit(vec(*a)), unit(vec(*b))
    axis = np.cross(a, b)
    s, c = np.linalg.norm(axis), a @ b
    if s < 1e-8: return np.eye(3) if c > 0 else np.diag([1.0, -1.0, -1.0])
    k = axis / s
    skew = np.array([[0, -k[2], k[1]], [k[2], 0, -k[0]], [-k[1], k[0], 0]])
    return np.eye(3) + skew * s + skew @ skew * (1 - c)


def quat(m):
    t = np.trace(m)
    if t > 0:
        s = math.sqrt(t + 1.0) * 2
        q = [(m[2, 1] - m[1, 2]) / s, (m[0, 2] - m[2, 0]) / s, (m[1, 0] - m[0, 1]) / s, 0.25 * s]
    else:
        i = int(np.argmax(np.diag(m)))
        j, k = (i + 1) % 3, (i + 2) % 3
        s = math.sqrt(max(1e-12, 1.0 + m[i, i] - m[j, j] - m[k, k])) * 2
        q = [0.0] * 4
        q[i] = 0.25 * s
        q[j] = (m[j, i] + m[i, j]) / s
        q[k] = (m[k, i] + m[i, k]) / s
        q[3] = (m[k, j] - m[j, k]) / s
    q = np.array(q)
    return q / np.linalg.norm(q)


def matrix(q):
    x, y, z, w = q
    return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]])


def between(a, b, t):
    if t <= 0: return a
    if t >= 1: return b
    p, q = quat(a), quat(b)
    if p @ q < 0: q = -q
    return matrix(unit(p * (1 - t) + q * t))


class Pose:
    def __init__(self, move=(0, 0, 0), turns=None, feet=None, tilt=(0, 0, 0), pitch=None, scales=None, limp=0.0):
        self.move, self.turns, self.feet, self.tilt, self.pitch, self.scales, self.limp = vec(*move), dict(turns or {}), dict(feet or {}), vec(*tilt), dict(pitch or {}), dict(scales or {}), limp

    def plus(self, **turns):
        out = self.copy()
        for name, e in turns.items(): out.turns[name] = vec(*out.turns.get(name, (0, 0, 0))) + vec(*e)
        return out

    def copy(self):
        return Pose(self.move, {k: vec(*v) for k, v in self.turns.items()}, {k: vec(*v) for k, v in self.feet.items()}, self.tilt, self.pitch, self.scales, self.limp)


def blend(a, b, t):
    keys = lambda x, y: set(x) | set(y)
    zero = vec(0, 0, 0)
    out = Pose(a.move + (b.move - a.move) * t, None, None, a.tilt + (b.tilt - a.tilt) * t, limp=a.limp + (b.limp - a.limp) * t)
    for k in keys(a.turns, b.turns): out.turns[k] = vec(*a.turns.get(k, zero)) * (1 - t) + vec(*b.turns.get(k, zero)) * t
    for k in keys(a.feet, b.feet): out.feet[k] = vec(*a.feet.get(k, zero)) * (1 - t) + vec(*b.feet.get(k, zero)) * t
    for k in keys(a.pitch, b.pitch): out.pitch[k] = a.pitch.get(k, 0.0) * (1 - t) + b.pitch.get(k, 0.0) * t
    for k in keys(a.scales, b.scales): out.scales[k] = a.scales.get(k, 1.0) * (1 - t) + b.scales.get(k, 1.0) * t
    return out


ease = lambda t: t * t * (3 - 2 * t)
quick = lambda t: 1 - (1 - t) ** 3
heavy = lambda t: t ** 2.4


def keyed(frames, seconds, count, loop=False):
    out = []
    for i in range(count):
        t = seconds * i / (count if loop else count - 1)
        k = 0
        while k + 2 < len(frames) and t >= frames[k + 1][0]: k += 1
        a, b = frames[k], frames[k + 1]
        u = min(1.0, max(0.0, (t - a[0]) / max(1e-6, b[0] - a[0])))
        shape = b[2] if len(b) > 2 else ease
        out.append(blend(a[1], b[1], shape(u)))
    return out


class Fera(Model):
    def __init__(self, name):
        super().__init__(name)
        self.legs, self.clips, self.root = [], [], None

    def leg(self, name, hip, knee, foot, sole, pole=None):
        self.legs.append((name, hip, knee, foot, vec(*sole), pole))
        return self

    def frames(self, pose):
        out, local, fixed = {}, {}, {}
        tilt = euler(*pose.tilt)
        chains = {hip: (name, knee, foot, sole, pole) for name, hip, knee, foot, sole, pole in self.legs}
        for name, (pivot, parent) in self.bones.items():
            turn = euler(*pose.turns.get(name, (0, 0, 0)))
            up, origin = (tilt, tilt @ pivot + pose.move) if parent is None else (out[parent][0], out[parent][1] + out[parent][0] @ (pivot - self.bones[parent][0]))
            if name in chains and pose.limp < 1:
                leg, knee, foot, sole, pole = chains[name]
                ankle = self.bones[foot][0]
                roll = euler(pose.pitch.get(leg, 0.0), 0, 0)
                goal = sole + vec(*pose.feet.get(leg, (0, 0, 0))) + roll @ (ankle - sole)
                one, two, _ = solve(origin, origin + self.bones[knee][0] - pivot, origin + ankle - pivot, goal, None if pole is None else up @ vec(*pole))
                fixed[name], fixed[knee], fixed[foot] = up.T @ one, one.T @ two, two.T @ roll
            if name in fixed: turn = between(fixed[name], turn, pose.limp)
            out[name] = (up @ turn, origin)
            local[name] = turn if parent is not None else tilt @ turn
        return out, local

    def posed(self, pose, offset=(0, 0, 0), yaw=0.0):
        frames, _ = self.frames(pose)
        spin = euler(0, yaw, 0)
        made = []
        for label, pile, bone in self.parts:
            skins = pile.skins if bone is None else {bone: np.ones(len(pile.points))}
            out, spun = np.zeros_like(pile.points), np.zeros_like(pile.normals)
            for name, w in skins.items():
                turn, base = frames[name]
                size = pose.scales.get(name, 1.0)
                out += w[:, None] * ((pile.points - self.bones[name][0]) * size @ turn.T + base)
                spun += w[pile.faces][:, :, None] * (pile.normals @ turn.T)
            copy = Pile()
            copy.points, copy.faces, copy.colors, copy.normals, copy.skins = out @ spin.T + vec(*offset), pile.faces, pile.colors, unit(spun) @ spin.T, {}
            made.append((label, copy))
        return made

    def clip(self, name, seconds, poses, loop=False, stride=0.0):
        self.clips.append((name, seconds, loop, stride, poses))
        return self

    def save(self):
        made = self.build()
        export('BICHOS/' + self.name, made)
        names = list(self.bones)
        path = os.path.join(root, 'Assets/Ilhado/Modelos/BICHOS', self.name + '_mov.bytes')
        out = bytearray(b'ILHA' + struct.pack('<ii', 1, len(names)))

        def text(value):
            raw = value.encode('utf8')
            out.extend(struct.pack('<i', len(raw)) + raw)

        for name in names: text(name)
        out.extend(struct.pack('<i', len(self.clips)))
        for name, seconds, loop, stride, poses in self.clips:
            text(name)
            out.extend(struct.pack('<fifi', seconds, 1 if loop else 0, stride, len(poses)))
            before = None
            for pose in poses:
                frames, local = self.frames(pose)
                out.extend(struct.pack('<3f', *(frames[names[0]][1] - self.bones[names[0]][0])))
                turns = np.array([quat(local[n]) for n in names])
                if before is not None: turns[np.sum(turns * before, axis=1) < 0] *= -1
                before = turns
                out.extend(struct.pack('<%df' % (len(names) * 4), *turns.reshape(-1)))
        open(path, 'wb').write(out)
        print('MOVIMENTO', self.name, 'ossos', len(names), 'movimentos', [(c[0], len(c[4])) for c in self.clips], len(out) // 1024, 'kB')
        return self


def emissive(tone, strength):
    name = '%s.luz%d' % (tone, int(strength * 10))
    material = bpy.data.materials.get(name)
    if material: return material
    material = swatch(tone).copy()
    material.name = name
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Emission Color'].default_value = shader.inputs['Base Color'].default_value
    shader.inputs['Emission Strength'].default_value = strength
    return material


def stand(made, collection):
    for label, pile in made:
        data = bpy.data.meshes.new(label)
        data.from_pydata([(-p[0], -p[2], p[1]) for p in pile.points], [], [tuple(int(i) for i in f[::-1]) for f in pile.faces])
        tones = list(dict.fromkeys(pile.colors))
        for tone in tones: data.materials.append(emissive(tone, 1.6) if label.startswith('Brilho') else emissive(tone, 1.0) if label.startswith('Olhos') else swatch(tone))
        slots = {tone: i for i, tone in enumerate(tones)}
        data.polygons.foreach_set('material_index', [slots[c] for c in pile.colors])
        data.polygons.foreach_set('use_smooth', [True] * len(pile.faces))
        normals = unit(pile.normals[:, ::-1].reshape(-1, 3))
        data.normals_split_custom_set([(-n[0], -n[2], n[1]) for n in normals])
        obj = bpy.data.objects.new(label, data)
        collection.objects.link(obj)


def person():
    p = Pile()
    p.tube([(0, 0.02, 0), (0, 0.9, 0)], [0.15, 0.17], 'ClothNavy', 'x', 8)
    p.tube([(0, 0.9, 0), (0, 1.42, 0)], [0.2, 0.22], 'ClothOlive', 'x', 8)
    p.sphere((0, 1.63, 0), (0.17, 0.2, 0.18), 'Skin', 'x')
    return [('pessoa', p)]


def scene_shot(path, groups, eye, target, lens=40, size=(960, 640), mood='estudio', lamps=(), floor=True):
    scene = bpy.context.scene
    for o in list(scene.objects): bpy.data.objects.remove(o, do_unlink=True)
    for made in groups: stand(made, scene.collection)
    to = lambda q: Vector((-q[0], -q[2], q[1]))

    def light(kind, energy, place=None, aim=None, color=(1, 1, 1), size_=0.6, angle=70):
        data = bpy.data.lights.new('luz', kind)
        data.energy, data.color = energy, color
        obj = bpy.data.objects.new('luz', data)
        if place is not None: obj.location = to(place)
        if kind in ('SPOT', 'POINT'): data.shadow_soft_size = size_
        if kind == 'SPOT': data.spot_size, data.spot_blend = math.radians(angle), 0.5
        if aim is not None: obj.rotation_euler = (to(aim) - (to(place) if place is not None else to((0, 0, 0)))).to_track_quat('-Z', 'Y').to_euler()
        scene.collection.objects.link(obj)

    if floor:
        tone = 'ConcreteDark' if mood == 'zona' else 'Concrete'
        data = bpy.data.meshes.new('chao')
        data.from_pydata([(-40, -40, 0), (40, -40, 0), (40, 40, 0), (-40, 40, 0)], [], [(0, 1, 2, 3)])
        data.materials.append(swatch(tone))
        scene.collection.objects.link(bpy.data.objects.new('chao', data))
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    back = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    if mood == 'zona':
        back.inputs[0].default_value, back.inputs[1].default_value = (0.035, 0.055, 0.075, 1), 0.9
        for place, aim, energy, color in (lamps or [((1.2, 3.4, 2.2), (0, 0.4, 0.4), 260, (1, 0.95, 0.82)), ((-3.2, 2.4, -3.0), (0, 0.8, 0), 150, (0.35, 0.75, 1.0))]): light('SPOT', energy, place, aim, color, 0.35, 95)
    elif mood == 'neve':
        back.inputs[0].default_value, back.inputs[1].default_value = (0.42, 0.5, 0.56, 1), 0.75
        light('SUN', 1.6, (3, 6, 4), (0, 0, 0), (1, 0.97, 0.9))
    else:
        back.inputs[0].default_value, back.inputs[1].default_value = (0.32, 0.42, 0.52, 1), 0.7
        light('SUN', 3.0, (2.6, 5, 4), (0, 0, 0))
        light('SUN', 0.8, (-3, 3, -4), (0, 0, 0))
    data = bpy.data.cameras.new('camera')
    data.lens, data.clip_end = lens, 200
    camera = bpy.data.objects.new('camera', data)
    camera.location = to(eye)
    camera.rotation_euler = (to(target) - to(eye)).to_track_quat('-Z', 'Y').to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    for name in ('BLENDER_EEVEE', 'BLENDER_EEVEE_NEXT'):
        try:
            scene.render.engine = name
            break
        except TypeError: pass
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


shots = root.replace('\\', '/') + '/shots/m/'


def turnaround(fera, pose=None, size=560, angles=(28, 90, 205, 0), mood='estudio', reach=None, look=None, name=None, lens=60):
    pose = pose or Pose()
    everything = np.concatenate([p.points for _, p in fera.posed(pose)])
    low, high = everything.min(axis=0), everything.max(axis=0)
    center = (low + high) / 2 if look is None else vec(*look)
    span = np.linalg.norm(high - low) * 0.5 if reach is None else reach
    out = []
    for i, a in enumerate(angles):
        d = vec(math.sin(math.radians(a)), 0.22, math.cos(math.radians(a)))
        path = shots + '%s_%s%d.png' % (fera.name, (name or mood)[:16], i)
        scene_shot(path, [fera.posed(pose)], center + unit(d) * span * lens / 23.0, center, lens, (size, size), mood)
        out.append(path)
    return out


def film(fera, name, poses, columns=None, gap=None, size=(1500, 520), angle=90, mood='estudio', lens=60, look=0.6, step=0.0):
    width = max(np.ptp(np.concatenate([p.points for _, p in fera.posed(poses[0])]), axis=0)[[0, 2]]) if gap is None else gap
    turn = math.radians(angle)
    side = vec(math.cos(turn), 0, -math.sin(turn))
    groups = []
    n = len(poses)
    for i, pose in enumerate(poses): groups.append(fera.posed(pose, side * ((n - 1) / 2 - i) * width))
    span = width * n / 2 * 1.04
    d = vec(math.sin(turn), 0.16, math.cos(turn))
    path = shots + '%s_%s.png' % (fera.name, name)
    scene_shot(path, groups, vec(0, look, 0) + unit(d) * span * lens / 18.0, (0, look, 0), lens, size, mood)
    return path


guardados = root.replace('\\', '/') + '/shots/m/'


def pecas(points, faces):
    keys, index = {}, np.zeros(len(points), int)
    for i, p in enumerate(np.round(points, 4)): index[i] = keys.setdefault(tuple(p), len(keys))
    boss = list(range(len(keys)))

    def find(a):
        while boss[a] != a:
            boss[a] = boss[boss[a]]
            a = boss[a]
        return a

    for a, b, c in index[faces]:
        for x, y in ((a, b), (b, c)):
            x, y = find(x), find(y)
            if x != y: boss[x] = y
    return np.array([find(index[f[0]]) for f in faces])


def folga(points, mine, rest):
    spots = points[np.unique(mine)]
    low, high = spots.min(axis=0) - 0.12, spots.max(axis=0) + 0.12
    near = rest[np.all((points[rest].max(axis=1) >= low) & (points[rest].min(axis=1) <= high), axis=1)]
    if not len(near): return 9.0
    cloud = [tuple(p) for p in points]
    tree, own = (BVHTree.FromPolygons(cloud, [tuple(int(i) for i in t) for t in side]) for side in (near, mine))
    if own.overlap(tree): return 0.0
    return min(tree.find_nearest(tuple(p))[3] or 9.0 for p in spots[::max(1, len(spots) // 60)])


def limpa(fera, keep=('BrilhoTanque',), small=90, gap=0.009):
    start, points, faces, owner = 0, [], [], []
    for i, (label, pile, bone) in enumerate(fera.parts):
        points.append(pile.points)
        faces.append(pile.faces + start)
        owner += [i] * len(pile.faces)
        start += len(pile.points)
    points, faces, owner = np.concatenate(points), np.concatenate(faces), np.array(owner)
    groups = pecas(points, faces)
    names, counts = np.unique(groups, return_counts=True)
    gone = np.zeros(len(faces), bool)
    for g, count in zip(names, counts):
        mine = groups == g
        if count > small or fera.parts[owner[np.nonzero(mine)[0][0]]][0] in keep: continue
        if folga(points, faces[mine], faces[~mine & ~gone]) > gap: gone |= mine
    for i, (label, pile, bone) in enumerate(fera.parts):
        stay = ~gone[owner == i]
        pile.faces, pile.colors, pile.normals = pile.faces[stay], pile.colors[stay], pile.normals[stay]
    print(fera.name, 'restos tirados', int(gone.sum()), 'faces')


def guarda(fera):
    import pickle
    limpa(fera)
    os.makedirs(guardados, exist_ok=True)
    data = dict(name=fera.name, root=fera.root, bones=fera.bones, legs=fera.legs, parts=[(label, dict(pile.__dict__), bone) for label, pile, bone in fera.parts])
    pickle.dump(data, open(guardados + fera.name + '.pickle', 'wb'))
    return fera


def esculpido(name):
    import pickle, runpy
    path, source = guardados + name + '.pickle', os.path.join(root, 'Modelagem', 'BICHOS_' + name + '.py')
    if not os.path.exists(path) or os.path.getmtime(path) < os.path.getmtime(source): runpy.run_path(source, run_name='escultura')
    data = pickle.load(open(path, 'rb'))
    f = Fera(data['name'])
    f.root, f.bones, f.legs = data['root'], data['bones'], data['legs']
    for label, fields, bone in data['parts']:
        pile = Pile()
        pile.__dict__.update(fields)
        f.part(label, pile, bone)
    return f


def passo(p, duty, stride, lift, fold=50, land=-8, reach=0.0):
    p = p % 1.0
    sweep = duty * stride
    if p < duty:
        u = p / duty
        roll = max(0.0, (u - 0.72) / 0.28) ** 1.6 * fold * 0.55
        return vec(0, 0, sweep * (0.5 - u) + reach), roll
    u = (p - duty) / (1 - duty)
    along_ = -0.5 + ease(u) + 0.06 * math.sin(math.pi * u)
    up = math.sin(math.pi * u ** 0.85) ** 0.9 * lift
    roll = fold * (0.55 + 0.45 * math.sin(math.pi * min(1, u * 1.7))) * max(0.0, 1 - u * 1.25) + land * math.sin(math.pi * u) * max(0.0, u - 0.55) * 2.2
    return vec(0, up, sweep * along_ + reach), roll


def marcha(count, phases, duty, stride, lift, fold, body, reach=0.0, land=-8):
    out = []
    for i in range(count):
        t = i / count
        pose = body(t)
        for leg, start in phases.items():
            g = lambda v: v[leg[0]] if isinstance(v, dict) else v
            shift, roll = passo(t - start, g(duty), stride, g(lift), g(fold), g(land), g(reach))
            pose.feet[leg] = pose.feet.get(leg, vec(0, 0, 0)) + shift
            pose.pitch[leg] = pose.pitch.get(leg, 0.0) + roll
        out.append(pose)
    return out


def onda(t, cycles=1, offset=0.0):
    return math.sin(math.tau * (t * cycles + offset))


def deitado(fera, side, height, turns, tilt=(0, 0, 0), slide=(0, 0, 0)):
    lean = vec(tilt[0], tilt[1], tilt[2] + 90 * side)
    pivot = fera.bones[fera.root][0]
    return Pose(vec(0, height, 0) + slide - euler(*lean) @ pivot, turns, None, lean, None, None, 1.0)


def soma(pose, **turns):
    return pose.plus(**turns)


def tira(fera, name, count=8, columns=8, **options):
    for clip, seconds, loop, stride, poses in fera.clips:
        if clip != name: continue
        n = len(poses)
        picks = [poses[int(round(i * (n if loop else n - 1) / (count if loop else count - 1))) % n] for i in range(count)]
        return film(fera, 'mov_' + name, picks, **options)


def desliza(fera, name):
    for clip, seconds, loop, stride, poses in fera.clips:
        if clip != name: continue
        n = len(poses)
        worst, low = 0.0, 9.0
        for leg, hip, knee, foot, sole, pole in fera.legs:
            marks = []
            for i, pose in enumerate(poses):
                turn, base = fera.frames(pose)[0][foot]
                marks.append(base + turn @ (sole - fera.bones[foot][0]) + vec(0, 0, stride * i / n))
            low = min(low, min(q[1] for q in marks))
            for i in range(n - 1):
                if marks[i][1] < 0.012 and marks[i + 1][1] < 0.012: worst = max(worst, abs(marks[i + 1][2] - marks[i][2]))
        print('PASSO', fera.name, name, 'escorrega %.3f' % worst, 'mais baixo %.3f' % low)
