import pickle
import time
from VULTO_kit import *
import VULTO_rosto as rosto

started = time.time()
reset()
with open(os.path.join(root, 'shots', 'alto.pkl'), 'rb') as store: high, bones, marks = pickle.load(store)
size = 2048
names = ['casaco', 'forro', 'fundo', 'camisa', 'lapela', 'lapela', 'gola', 'colarinho', 'gravata', 'no', 'painel', 'bolso', 'bolso', 'lenco', 'botao', 'botao']
names += ['manga', 'punho', 'botao', 'botao', 'botao'] * 2 + ['calca', 'calca', 'sola', 'sapato', 'sola', 'sapato', 'mao', 'mao', 'cabeca', 'olho', 'olho', 'couro', 'fios']
assert len(names) == len(high.parts), len(high.parts)
goals = {'casaco': 5400, 'forro': 500, 'fundo': 58, 'camisa': 450, 'lapela': 520, 'gola': 1100, 'colarinho': 1000, 'gravata': 320, 'no': 420, 'painel': 380, 'bolso': 110, 'lenco': 80, 'botao': 56, 'manga': 2700, 'punho': 220, 'calca': 2300, 'sola': 160, 'sapato': 700, 'mao': 1500, 'cabeca': 10500, 'olho': 400, 'couro': 2600}
weights = {'cabeca': 2.5, 'couro': 1.7, 'gola': 1.25, 'lapela': 1.25, 'colarinho': 1.35, 'gravata': 1.35, 'no': 1.9, 'camisa': 1.1, 'calca': 0.72, 'forro': 0.18, 'fundo': 0.15, 'sola': 0.5, 'botao': 1.2, 'olho': 1.5, 'mao': 1.35, 'sapato': 0.9}
reach = {'casaco': 0.009, 'manga': 0.008, 'couro': 0.012, 'calca': 0.008}
strandCount, strandKept = 10500, 1450


def piece(k):
    a, n, f, m = high.parts[k]
    skins = np.stack([high.skins.get(b, np.zeros(len(high.points)))[a:a + n] for b in bones], axis=1)
    return {'p': high.points[a:a + n], 'n': high.normals[a:a + n], 'f': high.faces[f:f + m] - a, 'c': high.colors[a:a + n], 's': high.shade[a:a + n], 'look': high.looks[a], 'w': skins / np.maximum(skins.sum(axis=1, keepdims=True), 1e-9)}


def welded(points, faces):
    key, first, back = np.unique(np.round(points, 6), axis=0, return_index=True, return_inverse=True)
    faces = back.reshape(-1)[faces]
    good = (faces[:, 0] != faces[:, 1]) & (faces[:, 1] != faces[:, 2]) & (faces[:, 0] != faces[:, 2])
    return points[first], faces[good]


def solid(points, faces):
    data = bpy.data.meshes.new('peca')
    data.from_pydata(points.tolist(), [], faces.tolist())
    data.validate()
    obj = bpy.data.objects.new('peca', data)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def lighter(points, faces, goal):
    if len(faces) <= goal: return points, faces
    obj = solid(points, faces)
    change = obj.modifiers.new('menos', 'DECIMATE')
    change.ratio = goal / len(faces)
    ready = obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
    ready.calc_loop_triangles()
    p = np.array([v.co[:] for v in ready.vertices])
    f = np.array([t.vertices[:] for t in ready.loop_triangles])
    bpy.data.objects.remove(obj, do_unlink=True)
    return p, f


def regions(name, points, faces):
    middle = points[faces].mean(axis=1)
    normal = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    x, y, z = middle.T
    if name == 'casaco': return (z > -0.006).astype(int)
    if name == 'forro': return (z > -0.006).astype(int)
    if name == 'manga': return (z > np.interp(y, [1.0, 1.55], [-0.02, -0.012])).astype(int) if x.mean() < 0 else (normal[:, 0] > 0).astype(int)
    if name == 'calca': return (z > 0).astype(int)
    if name == 'cabeca':
        ear = (np.abs(x) > 0.0700) & (np.abs(y - 1.774) < 0.038) & (z > -0.040) & (z < 0.008)
        behind = ear & (normal[:, 2] < 0)
        return np.where(behind, 3 + (x > 0), np.where(z < -0.02, 1 + (x > 0), 0))
    if name == 'couro': return np.where(z < -0.045, 1, 0)
    if name in ('mao', 'olho', 'no', 'punho'): return (normal[:, 2] > 0).astype(int) if name != 'mao' else (normal[:, 0] > 0).astype(int)
    return np.zeros(len(faces), int)


def cut_edges(faces, region, points):
    flat = unit(np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]]))
    owner, out = {}, set()
    for f, (a, b, c) in enumerate(faces.tolist()):
        for i, j in ((a, b), (b, c), (c, a)):
            key = (min(i, j), max(i, j))
            if key in owner:
                if region[owner[key]] != region[f]: out.add(key)
            else: owner[key] = f
    return out


def unwrapped(items):
    objects = []
    for item in items:
        obj = solid(item['p'], item['f'])
        data = obj.data
        assert len(data.polygons) == len(item['f']), item['name']
        cuts = cut_edges(item['f'], regions(item['name'], item['p'], item['f']), item['p'])
        for edge in data.edges: edge.use_seam = (min(edge.vertices), max(edge.vertices)) in cuts
        data.uv_layers.new(name='uv')
        objects.append(obj)
    for o in bpy.context.scene.objects: o.select_set(o in objects)
    bpy.context.view_layer.objects.active = objects[0]
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.unwrap(method='ANGLE_BASED', fill_holes=False, margin=0.001)
    bpy.ops.uv.select_all(action='SELECT')
    bpy.ops.uv.average_islands_scale()
    bpy.ops.object.mode_set(mode='OBJECT')
    for item, obj in zip(items, objects):
        layer = obj.data.uv_layers[0].data
        uv = np.zeros(len(layer) * 2)
        layer.foreach_get('uv', uv)
        layer.foreach_set('uv', uv * weights.get(item['name'], 1.0))
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.uv.select_all(action='SELECT')
    bpy.ops.uv.pack_islands(rotate=True, margin=0.0035)
    bpy.ops.object.mode_set(mode='OBJECT')
    for item, obj in zip(items, objects):
        layer = obj.data.uv_layers[0].data
        uv = np.zeros(len(layer) * 2)
        layer.foreach_get('uv', uv)
        order = np.array([p.vertices[:] for p in obj.data.polygons])
        assert (order == item['f']).all(), item['name']
        item['uv'] = uv.reshape(-1, 3, 2) * 0.985 + 0.012
        bpy.data.objects.remove(obj, do_unlink=True)


def corners(item):
    points, faces, uv = item['p'], item['f'], item['uv']
    spots, split, normals = shaded(points, faces, item['angle'])
    assert len(split) == len(faces), item['name']
    key = np.column_stack([split.reshape(-1).astype(float), np.round(uv.reshape(-1, 2), 6)])
    _, first, back = np.unique(key, axis=0, return_index=True, return_inverse=True)
    item['p'], item['n'] = spots[split.reshape(-1)[first]], normals[split.reshape(-1)[first]]
    item['t'], item['f'] = uv.reshape(-1, 2)[first], back.reshape(-1, 3)
    p, f, t = item['p'], item['f'], item['t']
    e, g = p[f[:, 1]] - p[f[:, 0]], p[f[:, 2]] - p[f[:, 0]]
    u, v = t[f[:, 1]] - t[f[:, 0]], t[f[:, 2]] - t[f[:, 0]]
    area = u[:, 0] * v[:, 1] - v[:, 0] * u[:, 1]
    safe = np.where(np.abs(area) < 1e-14, 1e-14, area)[:, None]
    way, over = (e * v[:, 1:] - g * u[:, 1:]) / safe, (g * u[:, :1] - e * v[:, :1]) / safe
    big = np.linalg.norm(np.cross(e, g), axis=1)[:, None]
    along, across = np.zeros_like(p), np.zeros_like(p)
    for c in range(3):
        np.add.at(along, f[:, c], unit(way) * big)
        np.add.at(across, f[:, c], unit(over) * big)
    along = unit(along - item['n'] * np.sum(along * item['n'], axis=1)[:, None])
    hand = np.where(np.sum(np.cross(item['n'], along) * across, axis=1) < 0, -1.0, 1.0)
    item['tan'] = np.column_stack([along, hand])


def bary(p, a, b, c):
    e, g, h = b - a, c - a, p - a
    ee, eg, gg = np.sum(e * e, axis=1), np.sum(e * g, axis=1), np.sum(g * g, axis=1)
    he, hg = np.sum(h * e, axis=1), np.sum(h * g, axis=1)
    whole = np.maximum(ee * gg - eg * eg, 1e-18)
    v, w = (gg * he - eg * hg) / whole, (ee * hg - eg * he) / whole
    out = np.clip(np.column_stack([1 - v - w, v, w]), 0, 1)
    return out / out.sum(axis=1, keepdims=True)


def cover(item):
    rows = []
    uv = item['t'][item['f']] * size - 0.5
    for f, (a, b, c) in enumerate(uv):
        low, top = np.floor(np.minimum(np.minimum(a, b), c)).astype(int), np.ceil(np.maximum(np.maximum(a, b), c)).astype(int)
        x, y = np.meshgrid(np.arange(max(0, low[0]), min(size - 1, top[0]) + 1), np.arange(max(0, low[1]), min(size - 1, top[1]) + 1))
        x, y = x.ravel(), y.ravel()
        area = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
        if abs(area) < 1e-9: continue
        v = ((x - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (y - a[1])) / area
        w = ((b[0] - a[0]) * (y - a[1]) - (x - a[0]) * (b[1] - a[1])) / area
        keep = (v > -0.002) & (w > -0.002) & (v + w < 1.002)
        if keep.any(): rows.append(np.column_stack([x[keep], y[keep], np.full(keep.sum(), f), 1 - v[keep] - w[keep], v[keep], w[keep]]))
    return np.concatenate(rows)


def sources(item, name, k):
    own = [piece(k)]
    if name == 'cabeca': own += [piece(len(names) - 2), piece(len(names) - 1)]
    if name == 'couro': own += [piece(len(names) - 1)]
    p, n, f, c, s, before = [], [], [], [], [], 0
    for part in own:
        p.append(part['p']); n.append(part['n']); c.append(part['c']); s.append(part['s']); f.append(part['f'] + before)
        before += len(part['p'])
    return np.concatenate(p), np.concatenate(n), np.concatenate(f), np.concatenate(c), np.concatenate(s), len(own[0]['f'])


def sampled(tree, spots, normals, far, owned, flat):
    index, place = np.zeros(len(spots), int), np.zeros_like(spots)
    for i in range(len(spots)):
        n = Vector(normals[i])
        at = Vector(spots[i]) + n * far
        left, found = far * 2.2, None
        for _ in range(3):
            hit = tree.ray_cast(at, -n, left)
            if hit[0] is None: break
            if flat[hit[2]] @ normals[i] > 0.05: found = hit; break
            at = hit[0] - n * 1e-5
            left -= hit[3] + 1e-5
            if left <= 0: break
        if found is None: found = tree.find_nearest(Vector(spots[i]))
        index[i], place[i] = found[2], found[0][:]
    return index, place


items = []
for k, name in enumerate(names):
    if name == 'fios': continue
    part = piece(k)
    p, f = part['p'], part['f']
    if name == 'cabeca':
        rest = p - rosto.sink
        ear = (np.abs(rest[:, 0]) > 0.0705) & (np.abs(rest[:, 1] - 1.788) < 0.037) & (rest[:, 2] > -0.040) & (rest[:, 2] < 0.010)
        m = np.where(ear, 0.0, rosto.hairline(rest))
        f = f[~((m[f] > 0.016).all(axis=1)) & (p[f][:, :, 1].max(axis=1) > 1.555)]
    if name == 'couro':
        rest = p - rosto.sink
        p = p + rosto.scalp_normal(rest) * (0.24 * np.maximum(rosto.thickness(rest), 0) - 0.0004)[:, None]
    p, f = lighter(*welded(p, f), goals[name])
    p, f = welded(p, f)
    base = np.maximum(part['c'].max(axis=0), 1e-4)
    items.append({'k': k, 'name': name, 'p': p, 'f': f, 'base': base, 'angle': 180.0 if name in ('cabeca', 'couro', 'mao', 'olho', 'casaco', 'manga', 'calca', 'sapato', 'no') else 62.0})
print('MALHAS', sum(len(i['f']) for i in items), round(time.time() - started, 1), 's')
unwrapped(items)
for item in items: corners(item)
print('ABERTO', round(time.time() - started, 1), 's')

tint, bend, seen = np.zeros((size, size, 4)), np.zeros((size, size, 3)), np.zeros((size, size), bool)
bend[:] = (0, 0, 1)
tint[:] = 1
body = Body()
for item in items:
    name, part = item['name'], piece(item['k'])
    p, n, f, c, s, owned = sources(item, name, item['k'])
    tree = BVHTree.FromPolygons(p.tolist(), f.tolist())
    flat = unit(np.cross(p[f[:, 1]] - p[f[:, 0]], p[f[:, 2]] - p[f[:, 0]]))
    if name == 'cabeca': item['base'] = np.maximum(c.max(axis=0), 1e-4)
    if name == 'couro': item['base'] = np.maximum(c.max(axis=0), 1e-4)
    texels = cover(item)
    x, y, face, share = texels[:, 0].astype(int), texels[:, 1].astype(int), texels[:, 2].astype(int), texels[:, 3:]

    def mixed(values): return np.einsum('ij,ijk->ik', share, values[item['f'][face]])

    spot, normal, tangent = mixed(item['p']), unit(mixed(item['n'])), mixed(item['tan'])
    far = reach.get(name, 0.004)
    index, place = sampled(tree, spot, normal, far, owned, flat)
    if name == 'cabeca':
        rest = spot - rosto.sink
        ear = (np.abs(rest[:, 0]) > 0.0705) & (np.abs(rest[:, 1] - 1.788) < 0.037) & (rest[:, 2] > -0.040) & (rest[:, 2] < 0.010)
        near = (np.abs(rosto.hairline(rest)) < 0.012) & ~ear
        loose = ~near & (index >= owned)
        if loose.any():
            own = BVHTree.FromPolygons(p.tolist(), f[:owned].tolist())
            index[loose], place[loose] = sampled(own, spot[loose], normal[loose], far, owned, flat)
    a, b, d = f[index].T
    mix = bary(place, p[a], p[b], p[d])

    def picked(values): return (values[a] * mix[:, :1] + values[b] * mix[:, 1:2] + values[d] * mix[:, 2:])

    fine = unit(picked(n))
    along = unit(tangent[:, :3] - normal * np.sum(tangent[:, :3] * normal, axis=1)[:, None])
    across = np.cross(normal, along) * np.where(tangent[:, 3:] < 0, -1.0, 1.0)
    local = np.column_stack([np.sum(fine * along, axis=1), np.sum(fine * across, axis=1), np.maximum(np.sum(fine * normal, axis=1), np.where(rosto.hairline(spot - rosto.sink) < 0.012, 0.75, 0.40) if name == 'couro' else 0.03)])
    bend[y, x] = unit(local)
    tint[y, x, :3] = np.clip(picked(c) / item['base'], 0, 1)
    tint[y, x, 3] = picked(s[:, None])[:, 0]
    seen[y, x] = True
    own = BVHTree.FromPolygons(part['p'].tolist(), part['f'].tolist())
    found = [own.find_nearest(Vector(q)) for q in item['p']]
    tri = part['f'][[h[2] for h in found]]
    mix = bary(np.array([h[0][:] for h in found]), *(part['p'][tri[:, i]] for i in range(3)))
    skins = np.einsum('ij,ijk->ik', mix, part['w'][tri])
    look = (0.58, 0.30) if name == 'couro' else part['look']
    body.add(item['p'], item['f'], item['n'], item['base'], look, lambda _, w=skins: {b: w[:, i] for i, b in enumerate(bones)})
    item['size'] = len(texels)
    print(f"{name:10} {len(item['f']):6} tri {len(texels) / size / size * 100:5.1f}% da textura")
print('ASSADO', round(time.time() - started, 1), 's, usado', round(seen.mean() * 100, 1), '%')

tangents, uvs = np.concatenate([i['tan'] for i in items]), np.concatenate([i['t'] for i in items])
part = piece(len(names) - 1)
table = np.arange(strandCount * 14).reshape(7, 2, strandCount)
rng = np.random.default_rng(5)
roots = part['p'][table[0, 0]] - rosto.sink
edge = np.exp(-(rosto.hairline(roots) / 0.006) ** 2)
line = np.exp(-((roots[:, 0] - rosto.part - 0.10 * (0.05 - roots[:, 2])) / 0.006) ** 2) * (roots[:, 1] > 1.86)
chance = 0.25 + 2.6 * edge * (0.45 + smoothstep(-0.05, 0.03, roots[:, 2])) + 0.8 * line
kept = rng.choice(strandCount, strandKept, replace=False, p=chance / chance.sum())
steps = [0, 2, 4, 6]
chosen = table[steps][:, :, kept]
p, n, c, s = (part[key][chosen.reshape(-1)] for key in ('p', 'n', 'c', 's'))
grid = np.arange(chosen.size).reshape(chosen.shape)
tris = np.concatenate([np.concatenate([np.column_stack([grid[k, 0], grid[k, 1], grid[k + 1, 1]]), np.column_stack([grid[k, 0], grid[k + 1, 1], grid[k + 1, 0]])]) for k in range(len(steps) - 1)])
wrong = np.sum(np.cross(p[tris[:, 1]] - p[tris[:, 0]], p[tris[:, 2]] - p[tris[:, 0]]) * n[tris].sum(axis=1), axis=1) < 0
tris[wrong] = tris[wrong][:, ::-1]
middle = (p.reshape(len(steps), 2, -1, 3).mean(axis=1, keepdims=True) + 0 * p.reshape(len(steps), 2, -1, 3)).reshape(-1, 3)
p = middle + (p - middle) * 1.2 + n * 0.0003
body.add(p, tris, n, lambda _: c, part['look'], 'cabeca')
tangents = np.concatenate([tangents, np.column_stack([unit(np.cross(n, (0.13, 0.98, 0.11))), np.ones(len(p))])])
uvs = np.concatenate([uvs, np.full((len(p), 2), 4.0 / size)])
body.shade = np.concatenate([np.ones(len(body.points) - len(p)), s])
body.tangents, body.uvs = tangents, uvs

fringe = seen.copy()
for _ in range(10):
    total, many = np.zeros((size, size, 7)), np.zeros((size, size))
    both = np.concatenate([tint, bend], axis=2)
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        there = np.roll(fringe, (dy, dx), (0, 1))
        total += np.roll(both, (dy, dx), (0, 1)) * there[:, :, None]
        many += there
    fresh = ~fringe & (many > 0)
    both[fresh] = total[fresh] / many[fresh][:, None]
    tint, bend = both[:, :, :4], both[:, :, 4:]
    fringe |= fresh
tint[:10, :10], bend[:10, :10] = 1, (0, 0, 1)


def stored(name, values):
    image = bpy.data.images.new(name, size, size, alpha=True)
    image.colorspace_settings.name = 'Non-Color'
    image.alpha_mode = 'CHANNEL_PACKED'
    image.pixels.foreach_set(values.astype(np.float32).ravel())
    image.filepath_raw = os.path.join(root, 'Assets/Ilhado/Modelos/VULTO', name + '.png')
    image.file_format = 'PNG'
    image.save()


light = np.where(tint[:, :, :3] <= 0.0031308, tint[:, :, :3] * 12.92, 1.055 * np.maximum(tint[:, :, :3], 1e-6) ** (1 / 2.4) - 0.055)
stored('figura_cor', np.concatenate([light, tint[:, :, 3:]], axis=2))
stored('figura_relevo', np.concatenate([bend / np.maximum(np.linalg.norm(bend, axis=2, keepdims=True), 1e-6) * 0.5 + 0.5, np.ones((size, size, 1))], axis=2))
write('VULTO/figura', bones, {'corpo': body}, marks)
print('TOTAL', len(body.faces), 'triangulos', len(body.points), 'vertices', round(time.time() - started, 1), 's')
