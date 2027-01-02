from BICHOS_kit import *
import bmesh
from mathutils.bvhtree import BVHTree


def rgb(*v):
    return np.array(v, float)


def grain(p, scale, seed=0):
    q = np.asarray(p, float) * scale + seed * 17.31
    cell = np.floor(q).astype(np.int64)
    t = q - cell
    t = t * t * (3 - 2 * t)
    out = np.zeros(len(q))
    for i in range(8):
        d = np.array([i & 1, i >> 1 & 1, i >> 2 & 1])
        c = cell + d
        h = (c[:, 0] * 73856093 ^ c[:, 1] * 19349663 ^ c[:, 2] * 83492791 ^ seed * 2654435) & 0xffffff
        h = (h * 1103515245 + 12345 >> 8) & 0xffff
        out += np.prod(np.where(d == 1, t, 1 - t), axis=1) * (h / 65535)
    return out


def ramp(a, b, v):
    t = np.clip((v - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def mix(base, color, k):
    return base + (np.asarray(color, float) - base) * np.asarray(k)[:, None]


def flat(p, color):
    return np.tile(np.asarray(color, float), (len(p), 1))


def line(value, width, soft=0.35):
    return 1 - ramp(width * (1 - soft), width * (1 + soft), np.abs(value))


def bone_skin(name):
    return lambda p: {name: np.ones(len(p))}


class Studio:
    def __init__(self, name):
        self.name, self.parts = name, []

    def add(self, name, pile, tone, parent='', pivot=(0, 0, 0), skin=None, density=1.0, group=0, shade=1.0):
        self.parts.append(dict(name=name, points=np.asarray(pile.points, float), faces=np.asarray(pile.faces, int), normals=np.asarray(pile.normals, float), tone=tone, parent=parent, pivot=np.asarray(pivot, float), skin=skin, density=density, group=group, shade=shade))
        return self

    def light(self, rays=30, reach=0.22):
        k = np.arange(rays) + 0.5
        z = 1 - 2 * k / rays
        a = math.pi * (1 + 5 ** 0.5) * k
        ways = np.stack([np.cos(a) * np.sqrt(1 - z * z), z, np.sin(a) * np.sqrt(1 - z * z)], axis=1)
        for group in sorted({q['group'] for q in self.parts}):
            mine = [q for q in self.parts if q['group'] == group]
            base, points, faces = 0, [], []
            for q in mine:
                points.append(q['points'])
                faces.append(q['faces'] + base)
                base += len(q['points'])
            tree = BVHTree.FromPolygons(np.concatenate(points).tolist(), np.concatenate(faces).tolist())
            for q in mine:
                soft = np.zeros_like(q['points'])
                for c in range(3): np.add.at(soft, q['faces'][:, c], q['normals'][:, c])
                soft = unit(soft)
                shade = np.zeros(len(soft))
                for i, (p, n) in enumerate(zip(q['points'], soft)):
                    front = ways[ways @ n > 0.12]
                    start = Vector(p + n * 0.004)
                    dark = 0.0
                    for w in front:
                        hit = tree.ray_cast(start, Vector(w), reach)
                        if hit[0] is not None: dark += 1 - hit[3] / reach
                    shade[i] = dark / max(1, len(front))
                q['ao'] = shade * q['shade']

    def unwrap(self, margin, angle=62):
        data = bpy.data.meshes.new('uv')
        points, faces, base = [], [], 0
        for k, q in enumerate(self.parts):
            points.append(q['points'] * q['density'] + (k * 9, 0, 0))
            faces.append(q['faces'] + base)
            base += len(q['points'])
        data.from_pydata(np.concatenate(points).tolist(), [], np.concatenate(faces).tolist())
        obj = bpy.data.objects.new('uv', data)
        bpy.context.scene.collection.objects.link(obj)
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        bpy.ops.object.mode_set(mode='EDIT')
        bpy.ops.mesh.select_all(action='SELECT')
        bpy.ops.uv.smart_project(angle_limit=math.radians(angle), island_margin=margin, correct_aspect=False, scale_to_bounds=False)
        bpy.ops.object.mode_set(mode='OBJECT')
        uv = np.empty(len(data.loops) * 2, np.float32)
        data.uv_layers.active.data.foreach_get('uv', uv)
        loops = np.empty(len(data.loops), np.int32)
        data.loops.foreach_get('vertex_index', loops)
        uv, loops = uv.reshape(-1, 3, 2).astype(float), loops.reshape(-1, 3)
        whole = np.concatenate(faces)
        if len(whole) != len(loops) or (np.sort(whole, axis=1) != np.sort(loops, axis=1)).any(): raise ValueError('uv fora de ordem')
        turn = np.argmax(loops[:, None, :] == whole[:, :, None], axis=2)
        uv = np.take_along_axis(uv, turn[:, :, None].repeat(2, axis=2), axis=1)
        bpy.data.objects.remove(obj, do_unlink=True)
        at = 0
        for q in self.parts:
            q['uv'] = uv[at:at + len(q['faces'])]
            at += len(q['faces'])

    def crossed(self, size=1024):
        taken, extra = np.zeros((size, size), bool), 0
        for q in self.parts:
            for tri in q['uv'] * size:
                lo, hi = np.maximum(np.floor(tri.min(0)).astype(int), 0), np.minimum(np.ceil(tri.max(0)).astype(int) + 1, size)
                x, y = np.meshgrid(np.arange(lo[0], hi[0]) + 0.5, np.arange(lo[1], hi[1]) + 0.5)
                (ax, ay), (bx, by), (cx, cy) = tri
                d = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
                if abs(d) < 1e-9 or x.size == 0: continue
                wa = ((by - cy) * (x - cx) + (cx - bx) * (y - cy)) / d
                wb = ((cy - ay) * (x - cx) + (ax - cx) * (y - cy)) / d
                inside = (wa > 0.04) & (wb > 0.04) & (wa + wb < 0.96)
                box = np.s_[lo[1]:hi[1], lo[0]:hi[0]]
                extra += int((taken[box] & inside).sum())
                taken[box] |= inside
        return extra

    def paint(self, size, margin=0.0025):
        self.light()
        best = None
        for angle in (62, 54, 46, 38, 30):
            self.unwrap(margin, angle)
            extra = self.crossed()
            print('DESDOBRA', angle, 'sobreposto', extra)
            if best is None or extra < best[0]: best = (extra, [q['uv'] for q in self.parts])
            if extra < 12: break
        for q, uv in zip(self.parts, best[1]): q['uv'] = uv
        attrs, owner = np.zeros((size, size, 7), np.float32), np.full((size, size), -1, np.int16)
        for slack in (-0.06, -0.001):
            for k, q in enumerate(self.parts):
                corner = np.concatenate([q['points'][q['faces']], q['normals'], q['ao'][q['faces']][:, :, None]], axis=2)
                for tri, value in zip(q['uv'] * size, corner):
                    lo = np.maximum(np.floor(tri.min(0)).astype(int) - 1, 0)
                    hi = np.minimum(np.ceil(tri.max(0)).astype(int) + 2, size)
                    x, y = np.meshgrid(np.arange(lo[0], hi[0]) + 0.5, np.arange(lo[1], hi[1]) + 0.5)
                    (ax, ay), (bx, by), (cx, cy) = tri
                    d = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
                    if abs(d) < 1e-9 or x.size == 0: continue
                    wa = ((by - cy) * (x - cx) + (cx - bx) * (y - cy)) / d
                    wb = ((cy - ay) * (x - cx) + (ax - cx) * (y - cy)) / d
                    wc = 1 - wa - wb
                    inside = (wa > slack) & (wb > slack) & (wc > slack)
                    box = np.s_[lo[1]:hi[1], lo[0]:hi[0]]
                    made = wa[..., None] * value[0] + wb[..., None] * value[1] + wc[..., None] * value[2]
                    attrs[box][inside] = made[inside]
                    owner[box][inside] = k
        picture = np.zeros((size, size, 3), np.float32)
        for k, q in enumerate(self.parts):
            here = owner == k
            a = attrs[here].astype(float)
            if not len(a): continue
            tone = q['tone'](a[:, :3], unit(a[:, 3:6]))
            shade = 1 - 0.62 * ramp(0.12, 0.85, a[:, 6])
            picture[here] = np.clip(tone * (shade[:, None] ** np.array([0.9, 1.0, 1.02])), 0, 255)
        used = owner >= 0
        print('PINTURA uso', round(float(used.mean()), 2))
        for _ in range(8):
            total, count = np.zeros_like(picture), np.zeros((size, size), np.float32)
            for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
                near = np.roll(used, (dy, dx), (0, 1))
                total += np.roll(picture, (dy, dx), (0, 1)) * near[..., None]
                count += near
            grow = ~used & (count > 0)
            picture[grow] = total[grow] / count[grow][:, None]
            used |= grow
        self.picture, self.size = picture, size
        image = bpy.data.images.new(self.name, size, size)
        pixels = np.ones((size, size, 4), np.float32)
        pixels[..., :3] = picture / 255
        image.pixels.foreach_set(pixels.ravel())
        path = os.path.join(root, 'Assets/Ilhado/Art/Chefes', self.name + '.png')
        os.makedirs(os.path.dirname(path), exist_ok=True)
        image.filepath_raw, image.file_format = path, 'PNG'
        image.save()
        self.image = image
        return self

    def write(self, folder='BICHOS'):
        path = os.path.join(root, 'Assets/Ilhado/Modelos', folder, self.name + '.bytes')
        names = []
        for q in self.parts:
            if q['name'] not in names: names.append(q['name'])
        out = bytearray(b'ILHM' + struct.pack('<ii', 2, len(names)))

        def text(v):
            raw = v.encode('utf8')
            out.extend(struct.pack('<i', len(raw)) + raw)

        total = 0
        for name in names:
            mine = [q for q in self.parts if q['name'] == name]
            pivot = mine[0]['pivot']
            rows = np.concatenate([np.concatenate([q['points'][q['faces']] - pivot, q['normals'], q['uv']], axis=2).reshape(-1, 8) for q in mine])
            skinned = mine[0]['skin'] is not None
            bones = []
            if skinned:
                maps = [q['skin'](q['points']) for q in mine]
                for m in maps: bones += [b for b in m if b not in bones]
                table = np.concatenate([np.stack([np.asarray(m.get(b, np.zeros(len(q['points']))), float) for b in bones], axis=1)[q['faces']].reshape(-1, len(bones)) for q, m in zip(mine, maps)])
            _, first, back = np.unique(np.round(rows, 5), axis=0, return_index=True, return_inverse=True)
            tri = back.ravel().astype('<i4')
            text(name), text(mine[0]['parent'])
            out.extend(struct.pack('<3f', *pivot) + struct.pack('<iiii', len(first), len(tri), 0, len(bones)))
            for b in bones: text(b)
            out.extend(rows[first].astype('<f4').tobytes() + tri.tobytes())
            if skinned:
                w = table[first]
                order = np.argsort(-w, axis=1)[:, :4]
                w = np.take_along_axis(w, order, axis=1)
                if order.shape[1] < 4: order, w = np.pad(order, ((0, 0), (0, 4 - order.shape[1]))), np.pad(w, ((0, 0), (0, 4 - w.shape[1])))
                w /= np.maximum(w.sum(1, keepdims=True), 1e-9)
                raw = np.zeros(len(first), np.dtype([('b', '<i4', 4), ('w', '<f4', 4)]))
                raw['b'], raw['w'] = order, w
                out.extend(raw.tobytes())
            total += len(tri) // 3
            print('  ', name, len(tri) // 3)
        os.makedirs(os.path.dirname(path), exist_ok=True)
        open(path, 'wb').write(out)
        print('EXPORTADO', self.name, 'triangulos', total)

    def stage(self, skip=(), move=None):
        material = bpy.data.materials.new(self.name)
        material.use_nodes = True
        shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
        node = material.node_tree.nodes.new('ShaderNodeTexImage')
        node.image = self.image
        material.node_tree.links.new(node.outputs['Color'], shader.inputs['Base Color'])
        shader.inputs['Roughness'].default_value = 0.8
        made = []
        for q in self.parts:
            if q['name'] in skip: continue
            data = bpy.data.meshes.new(q['name'])
            p = q['points'] + ((move or {}).get(q['name'], (0, 0, 0)))
            data.from_pydata(np.stack([-p[:, 0], -p[:, 2], p[:, 1]], axis=1).tolist(), [], q['faces'].tolist())
            layer = data.uv_layers.new()
            n = q['normals'].reshape(-1, 3)
            order = np.empty(len(data.loops), np.int32)
            data.loops.foreach_get('vertex_index', order)
            layer.data.foreach_set('uv', q['uv'].reshape(-1).astype(np.float32))
            data.normals_split_custom_set(np.stack([-n[:, 0], -n[:, 2], n[:, 1]], axis=1).tolist())
            data.materials.append(material)
            obj = bpy.data.objects.new(q['name'], data)
            bpy.context.scene.collection.objects.link(obj)
            made.append(obj)
        return made
