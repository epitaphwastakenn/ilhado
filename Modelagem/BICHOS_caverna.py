from BICHOS_fera import *
import bmesh
import BICHOS_fera
import ilhado_blender

ilhado_blender.glowing.clear()

rocha = ('CavernRockLight', 'CavernRock', 'CavernRockDark')
rosa = ('LumeWhite', 'GeodePink', 'GeodePurple')
violeta = ('GeodePink', 'LumeViolet', 'GeodePurple')
azul = ('LumeWhite', 'LumeCyan', 'LumeBlue')
claridade = unit(vec(0.35, 1.0, 0.45))


def tom(n, tones, jitter=0.0, high=0.5, low=-0.12):
    v = n @ claridade + jitter
    return tones[0] if v > high else tones[1] if v > low else tones[2]


def recolore(pile, start, tones, seed=1, jitter=0.12, high=0.5, low=-0.12):
    random = np.random.default_rng(seed)
    a, b, c = (pile.points[pile.faces[start:, i]] for i in range(3))
    flat = unit(np.cross(b - a, c - a))
    noise = random.uniform(-jitter, jitter, len(flat))
    pile.colors[start:] = np.array([tom(n, tones, j, high, low) for n, j in zip(flat, noise)], dtype=object)
    return pile


def casca(pile, points, bone, tones=rocha, seed=1, jitter=0.1, smooth=None, high=0.5, low=-0.12):
    shape = bmesh.new()
    for q in points: shape.verts.new(tuple(q))
    made = bmesh.ops.convex_hull(shape, input=shape.verts)
    loose = [v for v in shape.verts if not v.link_faces]
    bmesh.ops.delete(shape, geom=loose, context='VERTS')
    bmesh.ops.triangulate(shape, faces=shape.faces)
    shape.verts.ensure_lookup_table()
    shape.verts.index_update()
    spots = np.array([v.co[:] for v in shape.verts])
    faces = np.array([[v.index for v in f.verts] for f in shape.faces])
    shape.free()
    normal = np.cross(spots[faces[:, 1]] - spots[faces[:, 0]], spots[faces[:, 2]] - spots[faces[:, 0]])
    wrong = np.sum(normal * (spots[faces].mean(axis=1) - spots.mean(axis=0)), axis=1) < 0
    faces[wrong] = faces[wrong][:, ::-1]
    start = len(pile.faces)
    pile.raw(spots, faces, tones[1], bone, smooth)
    return recolore(pile, start, tones, seed, jitter, high, low)


def pedra(pile, center, radii, seed, bone, tones=rocha, count=18, rot=None, rough=0.14, jitter=0.1):
    random = np.random.default_rng(seed)
    radii = vec(radii, radii, radii) if np.isscalar(radii) else vec(*radii)
    rot = np.eye(3) if rot is None else rot
    golden = math.pi * (3 - math.sqrt(5))
    cloud = []
    for i in range(count):
        y = 1 - 2 * (i + 0.5) / count
        r = math.sqrt(1 - y * y)
        a = golden * i + seed
        cloud.append(vec(*center) + rot @ (unit(vec(math.cos(a) * r, y, math.sin(a) * r) + random.normal(0, rough, 3)) * random.uniform(0.86, 1.08) * radii))
    return casca(pile, cloud, bone, tones, seed, jitter)


def cristal(pile, base, tip, radius, tones, bone, seed=1, sides=6, waist=0.7, foot=0.74, crooked=0.28, jitter=0.16, high=0.42, low=-0.2, both=False):
    random = sorte.Random(seed)
    base, tip = vec(*base), vec(*tip)
    size = np.linalg.norm(tip - base)
    frame = facing(tip - base, (0.23, 0.9, 0.31))
    turn = random.uniform(0, math.tau)
    wide = [random.uniform(0.8, 1.14) for _ in range(sides)]
    tall = [waist + random.uniform(-0.09, 0.09) for _ in range(sides)]
    ring = lambda along, grow: [base + frame @ vec(math.cos(turn + s * math.tau / sides) * radius * grow * wide[s], math.sin(turn + s * math.tau / sides) * radius * grow * wide[s], size * (along if np.isscalar(along) else along[s])) for s in range(sides)]
    points = ring(0.0, foot) + ring(tall, 1.0)
    shift = frame @ vec(random.uniform(-1, 1) * radius * crooked, random.uniform(-1, 1) * radius * crooked, 0)
    points += [tip + shift, base - frame @ vec(0, 0, size * 0.04)]
    faces = []
    for s in range(sides):
        n = (s + 1) % sides
        faces += [(s, n, n + sides), (s, n + sides, s + sides), (s + sides, n + sides, 2 * sides), (n, s, 2 * sides + 1)]
    points, faces = np.array(points), np.array(faces)
    normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    wrong = np.sum(normal * (points[faces].mean(axis=1) - (base + tip) / 2), axis=1) < 0
    faces[wrong] = faces[wrong][:, ::-1]
    start = len(pile.faces)
    pile.raw(points, faces, tones[1], bone, 4)
    random_ = np.random.default_rng(seed)
    flat = unit(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]))
    side = random_.uniform(-jitter, jitter, sides + 1)
    group = [sides if i % 4 == 3 else i // 4 for i in range(len(faces))]
    lift = [0.22 if i % 4 == 2 else 0.0 for i in range(len(faces))]
    pile.colors[start:] = np.array([tom(n, tones, side[g] + l, high, low) for n, g, l in zip(flat, group, lift)], dtype=object)[:len(pile.colors) - start]
    if both: cristal(pile, flip(base), flip(tip), radius, tones, other(bone), seed + 77, sides, waist, foot, crooked, jitter, high, low)
    return pile


def drusa(pile, center, normal, radius, count, seed, tones, bone, long=(0.35, 0.8), fat=0.2, fan=0.9, sides=5, sink=0.06, frame=None):
    random = sorte.Random(seed)
    normal = unit(vec(*normal))
    frame = facing(normal) if frame is None else frame
    golden = math.pi * (3 - math.sqrt(5))
    for i in range(count):
        r = math.sqrt((i + 0.35) / count)
        a = golden * i + seed
        out = frame @ vec(math.cos(a), math.sin(a), 0)
        spot = vec(*center) + out * r * radius
        way = unit(normal + out * r * fan + frame @ vec(random.uniform(-0.2, 0.2), random.uniform(-0.2, 0.2), 0))
        size = radius * (long[1] + (long[0] - long[1]) * r) * random.uniform(0.75, 1.25)
        cristal(pile, spot - normal * sink * radius, spot + way * size, radius * fat * random.uniform(0.75, 1.25) * (1.1 - 0.4 * r), tones, bone, seed * 31 + i, sides)
    return pile


def chapa(pile, rows, bone, thickness=0.05, tones=rocha, seed=1, jitter=0.1, smooth=16, high=0.5, low=-0.12):
    start = len(pile.faces)
    pile.sheet(rows, 'White', bone, thickness, smooth)
    return recolore(pile, start, tones, seed, jitter, high, low)


def prisma(pile, path, radii, tones, bone, sides=6, seed=1, flat=1.0, up=(0, 1, 0), jitter=0.1, twist=0.0, caps=True, high=0.5, low=-0.12, smooth=6):
    start = len(pile.faces)
    pile.tube(path, radii, 'White', bone, sides, smooth, flat, up, caps, False, twist)
    return recolore(pile, start, tones, seed, jitter, high, low)


luzes = (((2.6, 4.2, 3.4), (0, 0.6, 0), 520, (0.55, 0.86, 1.0)), ((-3.6, 2.2, -2.6), (0, 0.7, 0), 360, (0.38, 0.5, 1.0)), ((3.0, 1.2, -2.4), (0, 0.5, 0), 120, (1.0, 0.68, 0.36)))


def retrato(fera, pose=None, angles=(32, 90, 205, 0), size=620, look=None, reach=None, name='gruta', lens=60, high=0.22, person_=None):
    pose = pose or Pose()
    everything = np.concatenate([p.points for _, p in fera.posed(pose)])
    low, top = everything.min(axis=0), everything.max(axis=0)
    center = (low + top) / 2 if look is None else vec(*look)
    span = np.linalg.norm(top - low) * 0.5 if reach is None else reach
    grow = max(1.0, span / 1.3)
    lamps = [(vec(*p) * grow, vec(*a) * grow, e * grow * grow, c) for p, a, e, c in luzes]
    out = []
    for i, a in enumerate(angles):
        d = vec(math.sin(math.radians(a)), high, math.cos(math.radians(a)))
        path = shots + '%s_%s%d.png' % (fera.name, name, i)
        groups = [fera.posed(pose)]
        if person_ is not None: groups.append([(l, movido(p, person_)) for l, p in person()])
        scene_shot(path, groups, center + unit(d) * span * lens / 23.0, center, lens, (size, size), 'zona', lamps)
        out.append(path)
    return out


def movido(pile, offset):
    copy = Pile()
    copy.points, copy.faces, copy.colors, copy.normals, copy.skins = pile.points + vec(*offset), pile.faces, pile.colors, pile.normals, {}
    return copy



def rachadura(pile, m, points, tone, bone, wide=0.012, lift=0.004):
    return pile.tube([vec(*p) for p in points], [wide * (0.5 if i in (0, len(points) - 1) else 1.0) for i in range(len(points))], tone, bone, 4, 60, 0.6)


def material_vivo(label, tone):
    return emissive(tone, 1.6) if label.startswith('Brilho') else emissive(tone, 0.32) if label.startswith('Cristal') else swatch(tone)


def monta(made, collection):
    for label, pile in made:
        data = bpy.data.meshes.new(label)
        data.from_pydata([(-p[0], -p[2], p[1]) for p in pile.points], [], [tuple(int(i) for i in f[::-1]) for f in pile.faces])
        tones = list(dict.fromkeys(pile.colors))
        for tone in tones: data.materials.append(material_vivo(label, tone))
        slots = {tone: i for i, tone in enumerate(tones)}
        data.polygons.foreach_set('material_index', [slots[c] for c in pile.colors])
        data.polygons.foreach_set('use_smooth', [True] * len(pile.faces))
        normals = unit(pile.normals[:, ::-1].reshape(-1, 3))
        data.normals_split_custom_set([(-n[0], -n[2], n[1]) for n in normals])
        obj = bpy.data.objects.new(label, data)
        collection.objects.link(obj)


BICHOS_fera.stand = monta


def espiral(count, seed=0, rough=0.0):
    random = np.random.default_rng(seed)
    golden = math.pi * (3 - math.sqrt(5))
    out = []
    for i in range(count):
        y = 1 - 2 * (i + 0.5) / count
        r = math.sqrt(1 - y * y)
        a = golden * i + seed * 0.7
        out.append(unit(vec(math.cos(a) * r, y, math.sin(a) * r) + random.normal(0, rough, 3)))
    return np.array(out)


def rachada(pile, center, radii, count, bone, tones=rocha, seed=1, gap=0.1, thick=0.16, bulge=0.05, skip=None, rot=None, rough=0.12, jitter=0.12, corners=9):
    rot = np.eye(3) if rot is None else rot
    center, radii = vec(*center), vec(*radii)
    seeds = espiral(count, seed, rough)
    cloud = espiral(4200, seed + 3)
    owner = np.argmax(cloud @ seeds.T, axis=1)
    random = np.random.default_rng(seed + 5)
    kept = []
    for i, s in enumerate(seeds):
        if skip is not None and skip(s): continue
        mine = cloud[owner == i]
        middle = unit(mine.mean(axis=0))
        frame = facing(middle)
        flat = (mine - middle) @ frame
        ring = []
        for k in range(corners):
            a = math.tau * k / corners
            far = flat[:, 0] * math.cos(a) + flat[:, 1] * math.sin(a)
            ring.append(mine[int(np.argmax(far))])
        high = 1 + random.uniform(0, bulge)
        points = [unit(middle + (q - middle) * (1 - gap)) * high for q in ring] + [unit(middle + (q - middle) * (1 - gap * 1.7)) * (high - thick) for q in ring] + [middle * (high + bulge * random.uniform(0.4, 1.3))]
        name = bone(middle) if callable(bone) else bone
        casca(pile, [center + rot @ (q * radii) for q in points], name, tones, seed + i * 7, jitter)
        kept.append((middle, high))
    return kept


def angulos(m):
    a = math.asin(max(-1.0, min(1.0, -m[1, 2])))
    return math.degrees(a), math.degrees(math.atan2(m[0, 2], m[2, 2])), math.degrees(math.atan2(m[1, 0], m[1, 1]))


def ambos(**turns):
    out = {}
    for name, e in turns.items():
        out[name + 'E'] = e
        out[name + 'D'] = (e[0], -e[1], -e[2])
    return out


def aba(cai, onda_=0.0, t=0.0):
    return dict(abaF=(cai + onda_ * onda(t), 0, 0), abaT=(-cai + onda_ * onda(t, 1, 0.3), 0, 0), abaE=(0, 0, cai + onda_ * onda(t, 1, 0.15)), abaD=(0, 0, -cai - onda_ * onda(t, 1, 0.45)))
