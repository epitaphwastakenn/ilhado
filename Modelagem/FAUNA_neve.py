import FAUNA_kit as kit
from FAUNA_kit import *
import BICHOS_fera
from ilhado_blender import load_palette

stand_velho = BICHOS_fera.stand
largura = 1900


cores = load_palette()
novas = []
junta_antiga = Pile.join


def tinta(nome):
    return np.array(cores[nome][:3], float)


def junta(self, pile):
    start = len(self.faces)
    zonas = list(getattr(self, 'zonas', [])) + [(a + start, b + start, *rest) for a, b, *rest in getattr(pile, 'zonas', [])]
    out = junta_antiga(self, pile)
    self.zonas = zonas
    if out is not None and out is not self: out.zonas = zonas
    return out


Pile.join = junta


def mole(field, width):
    out = lambda p: field(p)
    out.mole = width
    return out


class Barro(Massa):
    def __init__(self, voxel=0.011, soft=0.045, suave=None, pelo=0.16, fio=150, peso=1.0):
        super().__init__(voxel, soft)
        self.suave, self.pelo, self.fio, self.peso = voxel * 0.6 if suave is None else suave, pelo, fio, peso

    gola = None

    def emenda(self, m, P, back, wide, top=9.0):
        self.gola = (m.tom, P, back, wide, top)
        return self

    def mesh(self, triangles, symmetric=False, relax=1, tighten=3, fine=4.5):
        stains, self.stains = self.stains, []
        pile = super().mesh(triangles, symmetric, relax, tighten, fine)
        base, soft, hair, scale = tinta(self.tones['pele']), self.suave, self.pelo, self.fio

        def tone(p, n):
            out = flat(p, base)
            rough = grain(p * (1, 1, 0.3), 1.1 / soft, 5) - 0.5
            for _, name, field in stains:
                edge = getattr(field, 'mole', soft)
                out = tinge(out, tinta(name), ramp(-edge, edge, field(p) + rough * edge * 1.7))
            if hair:
                out = out * (1 + hair * (kit.fios(p, scale, 2) - 0.5) * 2)[:, None]
                out = out * (1 + 0.07 * (grain(p, scale * 0.07, 9) - 0.5) * 2)[:, None]
            out = np.clip(out * (1 + 0.05 * n[:, 1])[:, None], 0, 255)
            if self.gola is None: return out
            other, P, back, wide, top = self.gola
            blend_ = ramp(back + wide, back - wide, ((p - P.o) @ P.r)[:, 2] / P.s + (rough * 0.6) * wide)[:, None] * ramp(top + wide, top - wide, ((p - P.o) @ P.r)[:, 1] / P.s)[:, None]
            return out * (1 - blend_) + other(p, n) * blend_

        self.tom = tone
        pile.zonas = [(0, len(pile.faces), tone, self.peso)]
        return pile


class Corpo3:
    pass


class Bicho(kit.Bicho):
    def part(self, label, pile, bone=None):
        for name, pivot, axis in novas: self.bone(name, pivot, 'cabeca')
        self.lids = {name: axis for name, _, axis in novas}
        novas.clear()
        taken = np.zeros(len(pile.faces), bool)
        jobs = []
        for a, b, tone, weight in getattr(pile, 'zonas', []):
            pick = np.arange(a, b)
            taken[pick] = True
            jobs.append((pick, tone, weight))
        names = np.array(pile.colors, dtype=object)
        for name in dict.fromkeys(names[~taken]): jobs.append((np.nonzero(~taken & (names == name))[0], lambda p, n, c=tinta(name): flat(p, c), 1.0))
        t = kit.Tinta(self.name)
        for pick, tone, weight in jobs:
            used, back = np.unique(pile.faces[pick], return_inverse=True)
            sub = Corpo3()
            sub.points, sub.faces, sub.normals = pile.points[used], back.reshape(-1, 3), pile.normals[pick]
            t.add('Corpo', sub, tone, '', (0, 0, 0), None, weight, 0, 0.5)
            t.parts[-1]['skins'] = {k: v[used] for k, v in pile.skins.items()}
            t.parts[-1]['lens'] = None
        t.paint(self.size)
        os.makedirs(pasta, exist_ok=True)
        target = os.path.join(pasta, self.name + '.png')
        os.replace(os.path.join(root, 'Assets/Ilhado/Art/Chefes', self.name + '.png'), target)
        self.paper = t
        self.paper.image.filepath = target

    def posed(self, pose, offset=(0, 0, 0), yaw=0.0):
        made = []
        for points, faces, normals, uv in self.monta(pose, offset, yaw):
            copy = Corpo3()
            copy.points, copy.faces, copy.normals, copy.uv, copy.dono = points, faces, normals, uv, self
            made.append(('Corpo', copy))
        return made

    def olhar(self):
        for clip, seconds, loop, stride, poses in self.clips:
            n = len(poses)
            for i, pose in enumerate(poses):
                t = i / n
                k = 0.0
                if loop and not stride: k = max(max(0.0, 1 - abs(t - w) * seconds / 0.16) for w in ((0.31, 0.36, 0.8) if seconds > 4 else (0.55,)))
                if clip == 'descansar': k = max(k, self.sono)
                if clip == 'morrer': k = min(1.0, max(0.0, (t - 0.45) * 5))
                for name, axis in self.lids.items(): pose.turns[name] = angles(about(axis, 82 * min(1.0, k * 1.25)))
        return self

    def salva(self):
        self.olhar()
        return self.exporta()

    sono = 0.55

    def ritmo(self, name, speed, stride, phases, duty, lift, fold, body, count=28, reach=0.0, land=-8):
        return self.clip(name, stride / speed, marcha(count, phases, duty, stride, lift, fold, body, reach, land), True, stride)

    def volta(self, name, seconds, pose, count=30):
        return self.clip(name, seconds, [pose(i / count) for i in range(count)], True)

    def cena(self, name, frames, count=None):
        return self.clip(name, frames[-1][0], keyed(frames, frames[-1][0], count or max(16, int(frames[-1][0] * 20))))


def vira(made, frame, offset):
    out = []
    for label, pile in made:
        copy = Corpo3()
        copy.__dict__.update(pile.__dict__)
        copy.points, copy.normals = pile.points @ frame.T + vec(*offset), pile.normals @ frame.T
        out.append((label, copy))
    return out


def stand(made, collection):
    for label, pile in made:
        if not hasattr(pile, 'uv'):
            stand_velho([(label, pile)], collection)
            continue
        p, faces, n = pile.points, pile.faces, pile.normals[:, ::-1].reshape(-1, 3)
        data = bpy.data.meshes.new('b')
        data.from_pydata(np.stack([-p[:, 0], -p[:, 2], p[:, 1]], axis=1).tolist(), [], faces[:, ::-1].tolist())
        data.uv_layers.new().data.foreach_set('uv', pile.uv[:, ::-1].reshape(-1).astype(np.float32))
        data.polygons.foreach_set('use_smooth', [True] * len(faces))
        data.normals_split_custom_set(np.stack([-n[:, 0], -n[:, 2], n[:, 1]], axis=1).tolist())
        data.materials.append(pile.dono.material())
        collection.objects.link(bpy.data.objects.new('b', data))


BICHOS_fera.stand = stand


def folha(fera, clips=None, count=7, yaw=62, name=None, wide=None, tall=None, rest=None, views=True):
    rest = rest or fera.clips[0][4][0]
    base = np.concatenate([p.points for _, p in fera.posed(rest)])
    size = np.ptp(base, axis=0)
    wide = wide or max(size[2], size[0]) * 1.04
    tall = tall or size[1] * 1.45
    rows = [c for c in fera.clips if clips is None or c[0] in clips]
    groups, floors = [], []
    line, drop = 0, 0.0
    if views:
        for i, (pitch, turn) in enumerate(((0, 0), (0, 90), (0, 180), (0, 32), (90, 180), (-90, 0))):
            frame = euler(pitch, 0, 0) @ euler(0, turn, 0)
            made = fera.posed(rest)
            spots = base @ frame.T
            middle = (spots.min(axis=0) + spots.max(axis=0)) / 2
            x = ((count - 1) / 2 - i * (count - 1) / 5) * wide
            groups.append(vira(made, frame, (x - middle[0], tall * 0.45 - middle[1] if pitch else 0, -middle[2])))
        line = 1
    for clip, seconds, loop, stride, poses in rows:
        n = len(poses)
        picks = [poses[int(round(i * (n if loop else n - 1) / (count if loop else count - 1))) % n] for i in range(count)]
        top = max(p.points[:, 1].max() for q in picks for _, p in fera.posed(q))
        drop += max(0.0, top * 1.06 - tall) + max(0.0, -min(p.points[:, 1].min() for q in picks for _, p in fera.posed(q)) - 0.05 * tall)
        for i, pose in enumerate(picks): groups.append(fera.posed(pose, (((count - 1) / 2 - i) * wide, -line * tall - drop, 0), yaw))
        floors.append(-line * tall - drop)
        line += 1
    print('FILEIRAS', fera.name, [c[0] for c in rows])
    scene = bpy.context.scene
    for o in list(scene.objects): bpy.data.objects.remove(o, do_unlink=True)
    for made in groups: stand(made, scene.collection)
    to = lambda q: Vector((-q[0], -q[2], q[1]))
    for y in floors + ([0.0] if views else []):
        slab_ = Pile()
        slab_.block((0, y - 0.012 * tall, 0), (wide * count * 1.1, 0.02 * tall, wide * 0.5), 'RockDark', 'x', 0.001)
        stand([('chao', slab_)], scene.collection)
    for way, energy in (((2.0, 5, 4.5), 2.7), ((-3, 2, 3), 0.9), ((0, -4, 2), 0.5)):
        data = bpy.data.lights.new('luz', 'SUN')
        data.energy = energy
        obj = bpy.data.objects.new('luz', data)
        obj.rotation_euler = (-to(way)).to_track_quat('-Z', 'Y').to_euler()
        scene.collection.objects.link(obj)
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    back = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    back.inputs[0].default_value, back.inputs[1].default_value = (0.26, 0.34, 0.42, 1), 0.8
    span, high = wide * count * 1.02, tall * line * 1.02 + drop
    data = bpy.data.cameras.new('camera')
    data.type, data.ortho_scale, data.clip_end = 'ORTHO', max(span, high), 500
    camera = bpy.data.objects.new('camera', data)
    target = vec(0, tall * (0.95 - line / 2) - drop / 2, 0)
    camera.location = to(target + unit(vec(0, 0.1, 1)) * 60)
    camera.rotation_euler = (to(target) - camera.location).to_track_quat('-Z', 'Y').to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = largura, int(largura * high / span)
    shoot(shots + 'folha_%s.jpg' % (name or fera.name))


def shoot(path):
    scene = bpy.context.scene
    scene.view_settings.view_transform = 'Standard'
    scene.render.engine = 'BLENDER_EEVEE'
    scene.render.image_settings.file_format = 'JPEG'
    scene.render.image_settings.quality = 88
    os.makedirs(os.path.dirname(path), exist_ok=True)
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


def retrato(fera, pose=None, size=(1500, 560), name=None, spots=None):
    pose = pose or fera.clips[0][4][0]
    frames, _ = fera.frames(pose)
    head = frames['cabeca'][1]
    cloud = np.concatenate([p.points for _, p in fera.posed(pose)])
    span = np.linalg.norm(np.ptp(cloud, axis=0)) * 0.34 if spots is None else spots
    groups = [vira(fera.posed(pose), euler(0, a, 0), vec((1 - i) * span * 1.3, 0, 0) - euler(0, a, 0) @ head) for i, a in enumerate((8, 48, 90))]
    scene_shot(shots + 'cara_%s.png' % (name or fera.name), groups, (0, span * 0.35, span * 11), (0, -span * 0.12, 0), 70, size, 'estudio', floor=False)


def perto(m, p, layer=None):
    shapes = [s for s in m.shapes if not s.cut and (layer is None or s.layer == layer)]
    return shapes[int(np.argmin([float(np.ravel(s.distance(np.array([p], float)))[0]) for s in shapes]))].bone


def mechas(m, count, seed, axis, angles, radius, way=(0, -0.5, -1.0), long=1.7, out=0.12, k=0.07, skip=None, layer=None, tip=0.01):
    random = sorte.Random(seed)
    made = []
    for i in range(count):
        z = axis[0] + (axis[1] - axis[0]) * ((i * 0.618 + random.uniform(0, 0.15)) % 1.0)
        y = axis[2] if len(axis) < 4 else axis[2] + (axis[3] - axis[2]) * (z - axis[0]) / (axis[1] - axis[0])
        a = math.radians(random.uniform(*angles)) * random.choice((1, -1))
        if skip and skip(a, z): continue
        r = random.uniform(radius * 0.75, radius * 1.25)
        q, n = onto(m, (0, y, z), (math.sin(a), math.cos(a), 0), -r * 0.35, 1.4, layer)
        made.append((q, unit(n * out + unit(vec(*way)) + vec(random.uniform(-0.2, 0.2), 0, 0)), r, perto(m, q, layer)))
    for q, d, r, bone in made: m.cone(q, q + d * r * random.uniform(long * 0.8, long * 1.2), r, tip, bone, k)
    return m


def olhos(pile, m, start, way, r, iris='EyeBlack', rim='Black', bone='cabeca', sink=0.45, pupil=0.0, opened=0.34, tilt=0.0, pitch=20, ahead=0.35, shine=0.24, frame=None, rings=6, sides=10, lower=False, place=None):
    for side in (-1, 1):
        o = vec(start[0] * side, start[1], start[2])
        d = vec(way[0] * side, way[1], way[2])
        if place is not None: o, d = place.p(*o), place.d(*d)
        spot, n = onto(m, o, d, 0.0, 0.8)
        front = vec(0, 0, 1) if place is None else place.d(0, 0, 1)
        fr = facing(unit(n * (1 - ahead) + front * ahead))
        c = spot - n * r * sink
        pile.sphere(c, r, iris, bone, fr, rings, sides)
        if pupil: pile.sphere(c + fr @ vec(0, 0, r * 0.84), (r * pupil, r * pupil, r * 0.2), 'EyeBlack', bone, fr, 6, 12)
        if shine:
            lift = 0.95 if not pupil else 1.03
            pile.sphere(c + fr @ unit(vec(0.34, 0.5, 0.95)) * r * lift, r * shine, 'EyeWhite', bone, fr, 3, 6)
            pile.sphere(c + fr @ unit(vec(-0.4, -0.35, 0.95)) * r * lift, r * shine * 0.5, 'EyeWhite', bone, fr, 3, 5)
        if rim:
            lid_ = fr @ euler(0, 0, tilt * side) @ euler(pitch, 0, 0)
            name = 'palpebra' + ('E' if side < 0 else 'D')
            world = [c, fr[:, 0]]
            novas.append((name, *world))
            pile.sphere(c, r * 1.14, rim, name, lid_, 4, sides, False, 0.0, opened, 0.1)
            if lower: pile.sphere(c, r * 1.12, rim, bone, fr @ euler(-pitch * 0.5 + 180, 0, 0), 3, sides, False, 0.0, opened * 0.8, 0.1)
    return pile


def orbita(m, start, way, r, tone, place=None, grow=(1.7, 1.35), shift=(0, 0), layer='pele'):
    for side in (-1, 1):
        o, d = vec(start[0] * side, start[1], start[2]), vec(way[0] * side, way[1], way[2])
        if place is not None: o, d = place.p(*o), place.d(*d)
        spot, n = onto(m, o, d, 0.0, 0.8)
        fr = facing(n)
        m.stain(layer, tone, inside(brush(spot + fr @ vec(shift[0] * side * r, shift[1] * r, 0), (r * grow[0], r * grow[1], r * 2.5), fr)))
    return m


def mistura(pile, trades, seed=1, size=(0.06, 0.05, 0.16)):
    random = np.random.default_rng(seed)
    middle = pile.points[pile.faces].mean(axis=1) / vec(*size)
    waves = [(random.normal(0, 1, 3) * 1.7, random.uniform(0, math.tau)) for _ in range(6)]
    noise = sum(np.sin(middle @ k + f) for k, f in waves) / 1.75
    colors = np.array(pile.colors, dtype=object)
    for old, new, cut in trades: colors[(np.array(pile.colors, dtype=object) == old) & ((noise > cut) if cut > 0 else (noise < cut))] = new
    pile.colors = colors if isinstance(pile.colors, np.ndarray) else list(colors)
    return pile


def mista(a, **turns):
    return {**a, **turns}


def cresce(f, size):
    f.bones = {n: (vec(*p) * size, up) for n, (p, up) in f.bones.items()}
    f.legs = [(a, b, c, d, sole * size, pole) for a, b, c, d, sole, pole in f.legs]
    for q in f.paper.parts: q['points'] = q['points'] * size
    done = {}
    for _, _, _, _, poses in f.clips:
        for pose in poses: done[id(pose)] = pose
    for pose in done.values(): pose.move, pose.feet = pose.move * size, {k: vec(*v) * size for k, v in pose.feet.items()}
    f.clips = [(n, sec * size if stride else sec, loop, stride * size, poses) for n, sec, loop, stride, poses in f.clips]
    return f


def faz(fera, foto=True, spots=None):
    fera.salva()
    for c in fera.clips:
        if c[3] and fera.legs: desliza(fera, c[0])
    if '-semfoto' in sys.argv or not foto: return
    folha(fera)
    retrato(fera, spots=spots)
