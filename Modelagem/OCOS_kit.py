from BDESERTO_anima import *

aco, sombra, brilhoso, malha, breu, fundo = 'HollowSteel', 'HollowSteelDark', 'MetalPlate', 'MetalDark', 'Black', 'AquaDeep'
ouro, ourovelho, pano, panoescuro, couro, courovelho = 'AgedGold', 'AgedGoldDark', 'CastleBanner', 'CastleBannerDark', 'Leather', 'CharLeatherDark'
latao, bronze, zinabre, ferrugem, luz, alva = 'Brass', 'BrassDark', 'Verdigris', 'Rust', 'HollowGlow', 'LumeWhite'
fotos = root.replace('\\', '/') + '/shots/m/'
baixo = ('quadril', 'coxaE', 'coxaD', 'canelaE', 'canelaD', 'peE', 'peD', 'fraldaE', 'fraldaD', 'tabF1', 'tabF2', 'tabT1', 'tabT2')


def spl(t, xs, ys):
    xs, ys = list(xs), [np.asarray(y, float) for y in ys]
    if t <= xs[0]: return ys[0] * 1.0
    if t >= xs[-1]: return ys[-1] * 1.0
    k = next(i for i in range(len(xs) - 1) if t <= xs[i + 1])
    h = xs[k + 1] - xs[k]
    u = (t - xs[k]) / h
    a = (ys[k + 1] - ys[k - 1]) / (xs[k + 1] - xs[k - 1]) * h if k > 0 else ys[k + 1] - ys[k]
    b = (ys[k + 2] - ys[k]) / (xs[k + 2] - xs[k]) * h if k + 2 < len(xs) else ys[k + 1] - ys[k]
    return ys[k] * (2 * u ** 3 - 3 * u * u + 1) + a * (u ** 3 - 2 * u * u + u) + ys[k + 1] * (3 * u * u - 2 * u ** 3) + b * (u ** 3 - u * u)


def corte(a, w, front, back=None, square=2.0, keel=0.0, wide=24.0):
    back = front if back is None else back
    s, c = math.sin(math.radians(a)), math.cos(math.radians(a))
    e = 2.0 / square
    x = math.copysign(abs(s) ** e, s) * w
    z = math.copysign(abs(c) ** e, c) * (front if c > 0 else back)
    return vec(x, 0, z + keel * max(0.0, 1 - abs(a) / wide))


def pinta(pile, points, faces, tones, bone, smooth_):
    points, faces, tones = np.asarray(points, float), np.asarray(faces, int), np.array(tones, dtype=object)
    size = np.linalg.norm(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]), axis=1)
    start = len(pile.faces)
    pile.raw(points, faces, 'White', bone, smooth_)
    pile.colors[start:] = tones[size > 1e-10]
    return pile


def casca(pile, outer, thick, tint, bone, closed=False, mask=None, smooth_=42, dark=breu, edge=None, out=None, dentro=True):
    outer = np.asarray(outer, float)
    n, m = outer.shape[:2]
    dv = np.roll(outer, -1, axis=1) - np.roll(outer, 1, axis=1) if closed else np.gradient(outer, axis=1)
    du = np.gradient(outer, axis=0)
    normal = np.cross(du, dv)
    size = np.linalg.norm(normal, axis=-1, keepdims=True)
    middle = outer.reshape(-1, 3).mean(axis=0)
    way = outer - middle if out is None else np.broadcast_to(vec(*out), outer.shape)
    normal = normal / np.maximum(size, 1e-12)
    flip_ = np.sum(normal * way * (size > 1e-7)) < 0
    if flip_: normal = -normal
    normal = np.where(size > 1e-7, normal, unit(way))
    fat = np.broadcast_to(np.asarray(thick, float), (n, m))[..., None]
    points = np.concatenate([outer.reshape(-1, 3), (outer - normal * fat).reshape(-1, 3)])
    total, cols = n * m, m if closed else m - 1
    there = np.ones((n - 1, cols), bool) if mask is None else np.array([[bool(mask(i, j)) for j in range(cols)] for i in range(n - 1)])
    shade = tint if callable(tint) else (lambda u, v: tint)
    inside_ = dark if callable(dark) else (lambda u, v: dark)
    faces, tones = [], []
    for i in range(n - 1):
        for j in range(cols):
            if not there[i, j]: continue
            k = (j + 1) % m
            a, b, c, d = i * m + j, i * m + k, (i + 1) * m + j, (i + 1) * m + k
            u, v = (i + 0.5) / (n - 1), (j + 0.5) / cols
            tone, low = shade(u, v), inside_(u, v)
            pair = [(a, c, d), (a, d, b)]
            back = [(a + total, d + total, c + total), (a + total, b + total, d + total)]
            if flip_: pair, back = [f[::-1] for f in pair], [f[::-1] for f in back]
            faces += pair + back if dentro else pair
            tones += [tone, tone, low, low] if dentro else [tone, tone]
            heart = points[[a, b, c, d]].mean(axis=0)
            for p, q, ni, nj in ((a, b, i - 1, j), (c, d, i + 1, j), (a, c, i, j - 1), (b, d, i, j + 1)):
                if closed: nj %= cols
                if 0 <= ni < n - 1 and 0 <= nj < cols and there[ni, nj]: continue
                wall = [(p, q, q + total), (p, q + total, p + total)]
                front = np.cross(points[q] - points[p], points[q + total] - points[p]) + np.cross(points[q + total] - points[p], points[p + total] - points[p])
                if front @ ((points[p] + points[q]) / 2 - heart) < 0: wall = [f[::-1] for f in wall]
                faces += wall
                tones += [edge or tone] * 2
    return pinta(pile, points, faces, tones, bone, smooth_)


def fio(pile, path, radius, tone, bone, sides=5, closed=False, flat=1.0, up=(0, 1, 0), smooth_=60, taper=None):
    path = np.asarray(path, float)
    n = len(path)
    points, side = [], None
    for i in range(n):
        t = unit(path[(i + 1) % n] - path[i - 1]) if closed else unit(path[min(n - 1, i + 1)] - path[max(0, i - 1)])
        if side is None:
            side = np.cross(up, t)
            if np.linalg.norm(side) < 1e-3: side = np.cross((0, 0, 1), t)
        side = unit(side - t * (side @ t))
        top = np.cross(t, side)
        r = (radius if np.isscalar(radius) else radius[i]) * (1 if taper is None else taper(i / (n - 1)))
        for s in range(sides):
            a = (s + 0.5) * math.tau / sides
            points.append(path[i] + side * math.cos(a) * r + top * math.sin(a) * r * flat)
    faces = []
    for i in range(n if closed else n - 1):
        k = (i + 1) % n
        for s in range(sides):
            a, b, c, d = i * sides + s, i * sides + (s + 1) % sides, k * sides + s, k * sides + (s + 1) % sides
            faces += [(a, b, d), (a, d, c)]
    if not closed:
        points += [path[0], path[-1]]
        for s in range(sides): faces += [(n * sides, (s + 1) % sides, s), (n * sides + 1, (n - 1) * sides + s, (n - 1) * sides + (s + 1) % sides)]
    tones = [tone] * len(faces) if isinstance(tone, str) else [tone(np.mean([points[k] for k in f], axis=0)) for f in faces]
    return pinta(pile, points, faces, tones, bone, smooth_)


def rebite(pile, spot, normal, r, tone, bone, sides=5, tall=0.62):
    frame, spot = facing(normal, (0.13, 1, 0.21)), vec(*spot)
    ring = lambda w, h: [spot + frame @ vec(math.cos(math.tau * s / sides) * r * w, math.sin(math.tau * s / sides) * r * w, r * h) for s in range(sides)]
    points = ring(1.0, -0.3) + ring(0.92, tall * 0.55) + [spot + frame @ vec(0, 0, r * tall)]
    faces = []
    for s in range(sides):
        n = (s + 1) % sides
        faces += [(s, n, sides + n), (s, sides + n, sides + s), (sides + s, sides + n, 2 * sides)]
    return pile.raw(points, faces, tone, bone, 50)


def lamina(pile, path, wide, half, tone, edge, bone, up=(1, 0, 0), sulco=None, bevel=0.42):
    sections, tones = [], [edge, tone, sulco or tone, sulco or tone, tone, edge] * 2
    for w, h in zip(wide, half):
        k = w * bevel
        ring = [(0, -w), (h, -w + k), (h * 0.72, -w * 0.16), (h * 0.66, 0), (h * 0.72, w * 0.16), (h, w - k), (0, w), (-h, w - k), (-h * 0.72, w * 0.16), (-h * 0.66, 0), (-h * 0.72, -w * 0.16), (-h, -w + k)]
        sections.append(ring)
    tones = [edge, tone, sulco or tone, sulco or tone, tone, edge, edge, tone, sulco or tone, sulco or tone, tone, edge]
    return sweep(pile, path, [[(y, x) for x, y in s] for s in sections], tones, bone, up, 24)


def ruido(size=0.12, seed=1, count=6):
    random = np.random.default_rng(seed)
    waves = [(unit(random.normal(0, 1, 3)) * random.uniform(0.55, 1.7) * math.tau / size / 2, random.uniform(0, math.tau)) for _ in range(count)]
    return lambda p: sum(np.sin(np.asarray(p) @ k + f) for k, f in waves) / count ** 0.5


def mancha(pile, before, campo, tom, de=None, snap=0.16):
    faces = pile.faces[before:]
    if not len(faces): return pile
    chosen = np.ones(len(faces), bool) if de is None else np.isin(pile.colors[before:].astype(str), list(de))
    values = np.zeros(len(pile.points))
    used = np.unique(faces[chosen]) if chosen.any() else np.zeros(0, int)
    if not len(used): return pile
    values[used] = campo(pile.points[used])
    mine = faces[chosen]
    edges = np.concatenate([mine[:, [0, 1]], mine[:, [1, 2]], mine[:, [2, 0]]])
    a, b = values[edges[:, 0]], values[edges[:, 1]]
    cross = a * b < 0
    t = np.where(cross, a / np.where(cross, a - b, 1), 0.5)
    values[edges[cross & (t < snap), 0]] = 0
    values[edges[cross & (t > 1 - snap), 1]] = 0
    points, table, blend_ = [], {}, []
    total = len(pile.points)
    out, tones, normals = [], [], []

    def corta(i, j):
        key = (i, j) if i < j else (j, i)
        if key not in table:
            u = values[key[0]] / (values[key[0]] - values[key[1]])
            table[key] = (total + len(points), u)
            points.append(pile.points[key[0]] * (1 - u) + pile.points[key[1]] * u)
            blend_.append((key[0], key[1], u))
        index, u = table[key]
        return index, u if key == (i, j) else 1 - u

    old, shade = pile.normals[before:], pile.colors[before:]
    for f, face in enumerate(faces):
        v = values[face]
        if not chosen[f] or np.all(v <= 0) or np.all(v >= 0):
            out.append(tuple(face)); normals.append(old[f]); tones.append(tom if chosen[f] and np.all(v >= 0) and np.any(v > 0) else shade[f])
            continue
        ring = []
        for i in range(3):
            j = (i + 1) % 3
            ring.append((int(face[i]), old[f][i], v[i]))
            if v[i] * v[j] < 0:
                index, u = corta(int(face[i]), int(face[j]))
                ring.append((index, unit(old[f][i] * (1 - u) + old[f][j] * u), 0.0))
        for sign, paint in ((1, tom), (-1, shade[f])):
            part = [r for r in ring if r[2] * sign >= 0]
            for i in range(1, len(part) - 1):
                out.append((part[0][0], part[i][0], part[i + 1][0])); normals.append(np.stack([part[0][1], part[i][1], part[i + 1][1]])); tones.append(paint)
    if points:
        pile.points = np.concatenate([pile.points, np.array(points)])
        for name, w in pile.skins.items(): pile.skins[name] = np.concatenate([w, np.array([w[i] * (1 - u) + w[j] * u for i, j, u in blend_])])
    pile.faces = np.concatenate([pile.faces[:before], np.array(out, dtype=int)])
    pile.colors = np.concatenate([pile.colors[:before], np.array(tones, dtype=object)])
    pile.normals = np.concatenate([pile.normals[:before], np.array(normals)])
    return pile


def recorta(pile, before, campo):
    mancha(pile, before, campo, '@fora', None, 0.1)
    keep = np.concatenate([np.ones(before, bool), pile.colors[before:] != '@fora'])
    pile.faces, pile.colors, pile.normals = pile.faces[keep], pile.colors[keep], pile.normals[keep]
    return pile


def patina(pile, before, tom, de, amount=0.45, size=0.12, seed=1, bias=None):
    n = ruido(size, seed)
    return mancha(pile, before, (lambda p: n(p) - amount + (bias(p) if bias else 0)), tom, de)


def riscos(pile, before, lines, tom, de, wide=0.0035):
    def campo(p):
        best = np.full(len(p), 9.0)
        for a, b in lines:
            a, b = vec(*a), vec(*b)
            axis = b - a
            t = np.clip((p - a) @ axis / (axis @ axis), 0, 1)
            best = np.minimum(best, np.linalg.norm(p - a - axis * t[:, None], axis=1) - wide * (1 - (t * 2 - 1) ** 2) ** 0.5)
        return -best
    return mancha(pile, before, campo, tom, de, 0.05)


def tendao(glow, a, b, one, two, count=3, spread=0.03, r=0.0055, seed=1, tone=luz):
    random, a, b = sorte.Random(seed), vec(*a), vec(*b)
    axis = b - a
    frame = facing(axis, (0.2, 0.3, 1))
    size = axis @ axis

    def pele(points):
        t = np.clip((points - a) @ axis / size, 0, 1)
        t = t * t * (3 - 2 * t)
        return {one: 1 - t, two: t}

    for k in range(count):
        ang = math.tau * k / count + random.uniform(-0.5, 0.5)
        out = frame @ vec(math.cos(ang), math.sin(ang), 0) * spread
        twist = frame @ vec(math.cos(ang + 1.6), math.sin(ang + 1.6), 0) * spread
        path = [a + out, a + axis * 0.33 + out * 0.7 + twist * 0.5, a + axis * 0.66 + twist * 0.9, b + twist * 0.8 - out * 0.4]
        fio(glow, path, [r * 0.35, r * 1.2, r, r * 0.3], tone if k % 2 == 0 else 'LumeCyan', pele, 4)
    return glow


def cristais(pile, glow, center, normal, size, bone, seed=1, count=5, tones=('LumeTeal', 'Crystal'), shine=True):
    random, center, n = sorte.Random(seed), vec(*center), unit(vec(*normal))
    frame = facing(n, (0.2, 1, 0.1))
    for i in range(count):
        a, lean = math.tau * i / count + random.uniform(-0.5, 0.5), 0.0 if i == 0 else random.uniform(0.35, 0.8)
        way = unit(frame @ vec(math.cos(a) * lean, math.sin(a) * lean, 1))
        tall, fat = size * (1.0 if i == 0 else random.uniform(0.38, 0.78)), size * (0.17 if i == 0 else random.uniform(0.09, 0.15))
        base = center + frame @ vec(math.cos(a), math.sin(a), 0) * (0 if i == 0 else size * 0.17) - n * size * 0.1
        side = glow if shine and i == 0 and glow is not None else pile
        side.crystal(base, base + way * tall, fat, tones[1] if i % 2 else tones[0], bone, 5, 0.66, random.random() * 3)
    return pile


class Oco(Bicho):
    def __init__(self, name, tall=1.0, wide=1.0):
        super().__init__(name)
        self.tall, self.wide, self.pilhas = tall, wide, {}
        self.bone('quadril', (0, 1.0, 0))
        self.bone('tronco', (0, 1.12, 0), 'quadril')
        self.bone('peito', (0, 1.28, 0), 'tronco')
        self.bone('cabeca', (0, 1.585, 0.0), 'peito')
        self.bone('viseira', (0, 1.8, 0.02), 'cabeca')
        self.bone('chama', (0, 1.76, 0.05), 'cabeca')
        self.bone('nucleo', (0, 1.36, 0.0), 'peito')
        for q, e in lados:
            self.bone('ombreira' + e, (q * 0.225 * wide, 1.49, 0), 'peito')
            self.bone('braco' + e, (q * 0.262 * wide, 1.455, 0), 'peito')
            self.bone('antebraco' + e, (q * 0.33 * wide, 1.165, -0.015), 'braco' + e)
            self.bone('mao' + e, (q * 0.355 * wide, 0.9, 0.02), 'antebraco' + e)
            self.bone('coxa' + e, (q * 0.125, 0.945, 0), 'quadril')
            self.bone('canela' + e, (q * 0.148, 0.535, 0.012), 'coxa' + e)
            self.bone('pe' + e, (q * 0.155, 0.1, -0.02), 'canela' + e)
        self.bone('arma', self.punho('D'), 'maoD')
        self.bone('escudo', self.punho('E') + (-0.075, 0.06, -0.02), 'maoE')

    def punho(self, e):
        wrist, elbow = self.at('mao' + e), self.at('antebraco' + e)
        return wrist + unit(wrist - elbow) * 0.092

    def corrente(self, names, points, parent):
        for name, p in zip(names, points):
            self.bone(name, p, parent)
            parent = name
        return self

    def pilha(self, look, kind='corpo'):
        key = kind + ';' + look
        if key not in self.pilhas: self.pilhas[key] = Pile()
        return self.pilhas[key]

    def par(self, look): return self.pilha(look), self.pilha(look, 'brilho')

    def fecha(self):
        for key, pile in self.pilhas.items():
            if len(pile.faces): self.part(key, pile)
        return self

    def conta(self):
        for key, pile in self.pilhas.items(): print('PECA', self.name, key, len(pile.faces))
        return self


def segue(pile, before, frame, offset):
    pile.points[before:] = pile.points[before:] @ frame.T + vec(*offset)
    return pile


def deslocada(peca, frame, offset, bone, pile, glow=None):
    one, two = Pile(), Pile()
    peca(one, two)
    pile.join(one.moved(frame, offset, bone))
    if glow is not None and len(two.faces): glow.join(two.moved(frame, offset, bone))
    return pile


def emissivo(tone, strength):
    name = '%s.luz%d' % (tone, int(strength * 10))
    material = bpy.data.materials.get(name)
    if material: return material
    material = swatch(tone).copy()
    material.name = name
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Emission Color'].default_value = shader.inputs['Base Color'].default_value
    shader.inputs['Emission Strength'].default_value = strength
    return material


def fosco(tone):
    name = tone + '.fosco'
    material = bpy.data.materials.get(name)
    if material: return material
    material = swatch(tone).copy()
    material.name = name
    next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED').inputs['Emission Strength'].default_value = 0
    return material


def monta(groups, collection):
    for label, pile in groups:
        if not len(pile.faces): continue
        data = bpy.data.meshes.new(label)
        data.from_pydata([(-p[0], -p[2], p[1]) for p in pile.points], [], [tuple(int(i) for i in f[::-1]) for f in pile.faces])
        tones = list(dict.fromkeys(pile.colors))
        for tone in tones: data.materials.append(emissivo(tone, 2.4) if label.startswith('brilho') else fosco(tone))
        slots = {tone: i for i, tone in enumerate(tones)}
        data.polygons.foreach_set('material_index', [slots[c] for c in pile.colors])
        data.polygons.foreach_set('use_smooth', [True] * len(pile.faces))
        normals = unit(pile.normals[:, ::-1].reshape(-1, 3))
        data.normals_split_custom_set([(-n[0], -n[2], n[1]) for n in normals])
        for material in data.materials: material.use_backface_culling = True
        collection.objects.link(bpy.data.objects.new(label, data))


def foto(name, groups, eye, target, lens=50, size=(700, 900), mood='estudio', lamps=(), floor=True):
    scene = bpy.context.scene
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    monta(groups, scene.collection)
    to = lambda q: Vector((-q[0], -q[2], q[1]))

    def light(kind, energy, place=None, aim=None, color=(1, 1, 1), soft=0.4, angle=70):
        data = bpy.data.lights.new('luz', kind)
        data.energy, data.color = energy, color
        obj = bpy.data.objects.new('luz', data)
        if place is not None: obj.location = to(place)
        if kind in ('SPOT', 'POINT'): data.shadow_soft_size = soft
        if kind == 'SPOT': data.spot_size, data.spot_blend = math.radians(angle), 0.5
        if aim is not None: obj.rotation_euler = (to(aim) - to(place)).to_track_quat('-Z', 'Y').to_euler()
        scene.collection.objects.link(obj)

    if floor:
        data = bpy.data.meshes.new('chao')
        data.from_pydata([(-60, -60, 0), (60, -60, 0), (60, 60, 0), (-60, 60, 0)], [], [(0, 1, 2, 3)])
        data.materials.append(fosco('CastleStoneDark' if mood == 'gruta' else 'CastleStone'))
        scene.collection.objects.link(bpy.data.objects.new('chao', data))
    world_ = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world_
    world_.use_nodes = True
    back = next(n for n in world_.node_tree.nodes if n.type == 'BACKGROUND')
    if mood == 'gruta':
        back.inputs[0].default_value, back.inputs[1].default_value = (0.05, 0.13, 0.18, 1), 0.7
        light('SUN', 0.9, (1.5, 6, 3), (0, 0, 0), (0.45, 0.85, 1.0))
        for place, color, energy in (lamps or [((-2.2, 2.3, 1.6), (1, 0.62, 0.28), 90)]): light('POINT', energy, place, None, color, 0.2)
    else:
        back.inputs[0].default_value, back.inputs[1].default_value = (0.36, 0.42, 0.48, 1), 0.75
        light('SUN', 2.7, (2.4, 5, 4.4), (0, 0, 0))
        light('SUN', 0.8, (-3, 2.5, -4), (0, 0, 0), (0.75, 0.88, 1))
    data = bpy.data.cameras.new('camera')
    data.lens, data.clip_end = lens, 300
    camera = bpy.data.objects.new('camera', data)
    camera.location = to(eye)
    camera.rotation_euler = (to(target) - to(eye)).to_track_quat('-Z', 'Y').to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    try: scene.eevee.taa_render_samples = 32
    except AttributeError: pass
    os.makedirs(fotos, exist_ok=True)
    scene.render.filepath = fotos + name + '.png'
    bpy.ops.render.render(write_still=True)
    print('FOTO', scene.render.filepath)


def girado(groups, yaw, at=(0, 0, 0)): return [(label, moved(pile, at, yaw)) for label, pile in groups]


def aparencia(body, look, pose=None, hide=('fio',)):
    out = []
    for label, pile, _ in body.parts:
        fields = label.split(';')
        if fields[1] in (look, 'todos') and fields[0] not in ('escudoq',) + hide: out.append((fields[0], skinned(body, pile, pose) if pose else pile))
    return out


def giro(name, groups, angles=(0, 35, 90, 180), gap=1.5, look=1.02, lens=60, size=(1800, 860), mood='estudio', pitch=0.14, tall=2.5, **rest):
    wide, all_ = gap * (len(angles) - 1), []
    for i, a in enumerate(angles): all_ += girado(groups, -a, (wide / 2 - gap * i, 0, 0))
    far = max(wide + gap * 1.15, tall * size[0] / size[1]) * lens / 36
    foto(name, all_, (0, look + far * pitch, far), (0, look, 0), lens, size, mood, **rest)


def tira(filme, look, clip, count=8, gap=1.3, yaw=50, size=(1900, 520), lens=60, height=0.95, mood='estudio', name=None, times=None):
    _, seconds, loop, stride, _, frames = filme.of(clip)
    times = times or [i / count if loop else i / (count - 1) for i in range(count)]
    wide, all_ = gap * (len(times) - 1), []
    for i, t in enumerate(times): all_ += girado(aparencia(filme.body, look, frames[int(round(t * (len(frames) - 1)))], ("fio",) if filme.body.name != "arqueiro_oco" else ()), yaw, (wide / 2 - gap * i, 0, 0))
    far = (wide + gap * 1.5) * lens / 36
    foto(name or '%s_%s' % (filme.body.name, clip), all_, (0, height + far * 0.13, far), (0, height, 0), lens, size, mood)
