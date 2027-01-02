import pickle
import BICHOS_corpo
import DOM_kit
from BICHOS_fera import *
from DOM_kit import Studio, rgb, grain, ramp, flat, line
from DOM_kit import mix as tinge
from mathutils.kdtree import KDTree

fotos = root.replace('\\', '/') + '/shots/fauna/'
pasta = os.path.join(root, 'Assets/Ilhado/Modelos/FAUNA')
arte = pasta
plain = BICHOS_corpo.decimated
lens = dict(center=None)


def zoomed(points, back=False):
    for center, gain, reach in lens['center']:
        off = points - center
        far = np.linalg.norm(off, axis=1)
        if back:
            table = np.linspace(0, 9, 9000)
            near = np.interp(far, table * (1 + gain * np.exp(-(table / reach) ** 2)), table)
        else: near = far * (1 + gain * np.exp(-(far / reach) ** 2))
        points = center + off * (near / np.maximum(far, 1e-9))[:, None]
    return points


def decimated(points, quads, triangles, relax):
    if lens['center'] is None: return plain(points, quads, triangles, relax)
    out, faces = plain(zoomed(points), quads, triangles, relax)
    for center, gain, reach in lens['center'][::-1]:
        keep, lens['center'] = lens['center'], [(center, gain, reach)]
        out = zoomed(out, True)
        lens['center'] = keep
    return out, faces


BICHOS_corpo.decimated = decimated


def angles(r):
    return tuple(math.degrees(a) for a in (math.asin(max(-1, min(1, -r[1, 2]))), math.atan2(r[0, 2], r[2, 2]), math.atan2(r[1, 0], r[1, 1])))


def about(axis, degrees):
    axis, a = unit(vec(*axis)), math.radians(degrees)
    k = np.array([[0, -axis[2], axis[1]], [axis[2], 0, -axis[0]], [-axis[1], axis[0], 0]])
    return np.eye(3) + k * math.sin(a) + k @ k * (1 - math.cos(a))


def fios(p, scale=150, seed=1, deep=0.0):
    body = 0.5 * grain(p * (1, 0.8, 0.16), scale, seed) + 0.5 * grain(p * (1, 0.9, 0.14), scale * 2.3, seed + 7)
    leg = 0.5 * grain(p * (1, 0.16, 1), scale, seed + 3) + 0.5 * grain(p * (1, 0.14, 1), scale * 2.3, seed + 9)
    k = ramp(deep + 0.04, deep - 0.04, p[:, 1]) if deep else np.zeros(len(p))
    return body * (1 - k) + leg * k


def semeia(pile, radius, seed=1, keep=None, tries=26000):
    random = np.random.default_rng(seed)
    a, b, c = (pile.points[pile.faces[:, i]] for i in range(3))
    way = np.cross(b - a, c - a)
    size = np.linalg.norm(way, axis=1)
    pick = random.choice(len(size), tries, p=size / size.sum())
    u, v = random.random((2, tries))
    u, v = np.where(u + v > 1, 1 - u, u), np.where(u + v > 1, 1 - v, v)
    spots = a[pick] + (b - a)[pick] * u[:, None] + (c - a)[pick] * v[:, None]
    normals = way[pick] / size[pick][:, None]
    if keep is not None:
        good = keep(spots, normals)
        spots, normals = spots[good], normals[good]
    reach = radius(spots, normals)
    alive, out = np.ones(len(spots), bool), []
    for i in range(len(spots)):
        if not alive[i]: continue
        out.append(i)
        alive &= np.linalg.norm(spots - spots[i], axis=1) > reach[i]
    return spots[out], normals[out], reach[out]


def perto(p, seeds):
    tree = KDTree(len(seeds))
    for i, s in enumerate(seeds): tree.insert(s, i)
    tree.balance()
    found = [tree.find(q) for q in p]
    return np.array([f[1] for f in found], int), np.array([f[2] for f in found])


def celulas(p, seeds):
    tree = KDTree(len(seeds))
    for i, s in enumerate(seeds): tree.insert(s, i)
    tree.balance()
    found = [tree.find_n(q, 2) for q in p]
    return np.array([f[0][1] for f in found], int), np.array([f[1][2] - f[0][2] for f in found])


class Tinta(Studio):
    def unwrap(self, margin, angle=62):
        keep = [q['points'] for q in self.parts]
        for q in self.parts:
            if q.get('lens'):
                lens['center'] = q['lens']
                q['points'] = zoomed(q['points'])
        super().unwrap(margin, angle)
        for q, p in zip(self.parts, keep): q['points'] = p


class Bicho(Fera):
    def __init__(self, name, size=1024):
        super().__init__(name)
        self.root, self.size, self.layers, self.zoom, self.paper = 'corpo', size, [], None, None

    def quadrupede(self, corpo, quadril, peito, pescoco, cabeca, mandibula, orelha, cauda, frente, tras, pole=None):
        for name, spot, parent in (('corpo', corpo, None), ('quadril', quadril, 'corpo'), ('peito', peito, 'corpo'), ('pescoco', pescoco, 'peito'), ('cabeca', cabeca, 'pescoco'), ('mandibula', mandibula, 'cabeca')): self.bone(name, spot, parent)
        if orelha: self.bone('orelhaE', flip(orelha), 'cabeca', True)
        for i, spot in enumerate(cauda): self.bone('cauda%d' % (i + 1), spot, 'cauda%d' % i if i else 'quadril')
        for tag, (top, mid, low, sole), parent in (('F', frente, 'peito'), ('T', tras, 'quadril')):
            self.bone('perna%sE' % tag, flip(top), parent, True)
            self.bone('canela%sE' % tag, flip(mid), 'perna%sE' % tag, True)
            self.bone('pata%sE' % tag, flip(low), 'canela%sE' % tag, True)
            for s, e in lados: self.leg(tag + e, 'perna%s%s' % (tag, e), 'canela%s%s' % (tag, e), 'pata%s%s' % (tag, e), (s * sole[0], sole[1], sole[2]), None if pole is None else (s * pole[0], pole[1], pole[2]))
        return self

    def massa(self, voxel=0.008, soft=0.03, tone='White'):
        m = Massa(voxel, soft)
        m.on('pele', tone)
        return m

    def layer(self, pile, tone, density=1.0, shade=1.0, zoom=None):
        self.layers.append((pile, tone, density, shade, zoom))
        return self

    def malha(self, m, triangles, zoom=None, symmetric=True, relax=1):
        lens['center'] = [(vec(*c), g, r) for c, g, r in zoom] if zoom else None
        pile = m.mesh(triangles, symmetric, relax)
        lens['center'] = None
        return pile

    def olho(self, center, radius, look, iris=((190, 130, 40), (90, 50, 20)), pupil=0.42, white=(70, 50, 40), lid=(120, 90, 60), slit=1.0, bone='cabeca', share=0.72, both=True, up=(0, 1, 0), open_=118, rim=(20, 15, 12), shine=0.2, brava=0.0, luz=None):
        for side in (1, -1) if both else (1,):
            e = 'D' if side > 0 else 'E'
            c, d = vec(center[0] * side, center[1], center[2]), unit(vec(look[0] * side, look[1], look[2]))
            b = bone if side > 0 else other(bone)
            r = np.cross(up, d)
            r = unit(r)
            u = np.cross(d, r)
            ball = Pile().sphere(c, radius, 'White', b, np.stack([r, d, -u], axis=1), 9, 14)

            def tone(p, n, c=c, d=d, r=r, u=u):
                q = unit(p - c)
                x, y = q @ r, q @ u
                far = np.hypot(x, y) + (q @ d < 0) * 2
                out = flat(p, white)
                k = np.clip(far / share, 0, 1)
                ring = tinge(flat(p, iris[0]), iris[1], ramp(0.45, 1.0, k) + 0.25 * grain(np.stack([np.arctan2(y, x) * 2.6, far * 0, far * 0], axis=1), 3, 2))
                out = np.where((far < share)[:, None], ring, out)
                out = tinge(out, rim, line(far - share, 0.07))
                hole = np.hypot(x / slit, y) < pupil
                out = tinge(out, (8, 6, 6), ramp(pupil + 0.05, pupil - 0.03, np.hypot(x / slit, y)))
                spark = np.hypot(x - 0.26, y - 0.34)
                out = tinge(out, (255, 255, 250), ramp(shine + 0.04, shine - 0.04, spark))
                return tinge(out, (225, 235, 240), ramp(0.13, 0.06, np.hypot(x + 0.28, y + 0.3)) * 0.7)
            self.layer(ball, tone, 3.2, 0.35)
            if luz is not None:
                def glow(p, n, c=c, d=d, r=r, u=u):
                    q = unit(p - c)
                    far = np.hypot(q @ r, q @ u) + (q @ d < 0) * 2
                    return flat(p, luz) * (ramp(share, share * 0.8, far) * (1 - 0.35 * ramp(pupil, pupil * 0.8, np.hypot((q @ r) / slit, q @ u))))[:, None]
                self.glows = getattr(self, 'glows', {})
                self.glows[len(self.layers) - 1] = glow
            if lid is None: continue
            name = 'palpebra' + e
            self.bone(name, c, b)
            pole = unit(about(r, -open_) @ d - r * side * brava)
            cap = Pile().sphere(c, radius * 1.13, 'White', name, facing(np.cross(r, pole), pole), 6, 14, False, 0.0, 0.5, 0.1)
            self.layer(cap, (lambda p, n, lid=lid: flat(p, lid) * (0.85 + 0.3 * grain(p, 300, 2))[:, None]), 2.0, 0.4)
            self.lids = getattr(self, 'lids', {})
            self.lids[name] = r
        return self

    def pisca(self, amount=1.0, reach=88):
        return {name: angles(about(r, reach * amount)) for name, r in self.lids.items()}

    def esculpe(self, make):
        path = fotos + self.name + '.pickle'
        os.makedirs(fotos, exist_ok=True)
        if '-mov' in sys.argv and os.path.exists(path):
            self.__dict__.update(pickle.load(open(path, 'rb')))
            self.paper.image = bpy.data.images.load(os.path.join(arte, self.name + '.png'))
            return self
        make(self)
        t = Tinta(self.name)
        for pile, tone, density, shade, zoom in self.layers:
            t.add('Corpo', pile, tone, '', (0, 0, 0), None, density, 0, shade)
            t.parts[-1]['lens'] = [(vec(*c), g, r) for c, g, r in zoom] if zoom else None
            t.parts[-1]['skins'] = pile.skins
        t.paint(self.size)
        self.acende(t)
        bend = getattr(self, 'entorta', None)
        if bend:
            for q in t.parts: q['points'] = bend(q['points'])
            self.bones = {name: (bend(pivot[None])[0], parent) for name, (pivot, parent) in self.bones.items()}
        os.makedirs(arte, exist_ok=True)
        old = os.path.join(root, 'Assets/Ilhado/Art/Chefes', self.name + '.png')
        target = os.path.join(arte, self.name + '.png')
        if os.path.exists(target): os.remove(target)
        os.rename(old, target)
        for q in t.parts: q['tone'] = None
        t.picture = None
        image, t.image = t.image, None
        self.layers, self.paper = [], t
        pickle.dump({k: getattr(self, k) for k in ('bones', 'legs', 'paper', 'lids') if hasattr(self, k)}, open(path, 'wb'))
        t.image = image
        print('BICHO', self.name, 'triangulos', sum(len(q['faces']) for q in t.parts))
        return self

    def acende(self, t, size=512):
        target = os.path.join(arte, self.name + '_luz.png')
        if os.path.exists(target): os.remove(target)
        if not getattr(self, 'glows', None): return
        picture = np.zeros((size, size, 4), np.float32)
        picture[..., 3] = 1
        for i, glow in self.glows.items():
            q = t.parts[i]
            for tri, spots in zip(q['uv'] * size, q['points'][q['faces']]):
                lo, hi = np.maximum(np.floor(tri.min(0)).astype(int) - 1, 0), np.minimum(np.ceil(tri.max(0)).astype(int) + 2, size)
                x, y = np.meshgrid(np.arange(lo[0], hi[0]) + 0.5, np.arange(lo[1], hi[1]) + 0.5)
                (ax, ay), (bx, by), (cx, cy) = tri
                d = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
                if abs(d) < 1e-9 or x.size == 0: continue
                wa = ((by - cy) * (x - cx) + (cx - bx) * (y - cy)) / d
                wb = ((cy - ay) * (x - cx) + (ax - cx) * (y - cy)) / d
                inside_ = (wa > -0.05) & (wb > -0.05) & (wa + wb < 1.05)
                if not inside_.any(): continue
                p = wa[inside_][:, None] * spots[0] + wb[inside_][:, None] * spots[1] + (1 - wa - wb)[inside_][:, None] * spots[2]
                box = picture[lo[1]:hi[1], lo[0]:hi[0]]
                box[inside_, :3] = np.maximum(box[inside_, :3], glow(p, None) / 255)
        image = bpy.data.images.new(self.name + '_luz', size, size)
        image.pixels.foreach_set(picture.ravel())
        image.filepath_raw, image.file_format = target, 'PNG'
        image.save()

    def exporta(self):
        os.makedirs(pasta, exist_ok=True)
        out = bytearray(b'ILHM' + struct.pack('<ii', 2, len(self.bones) + 1))

        def text(v, out=out):
            raw = v.encode('utf8')
            out.extend(struct.pack('<i', len(raw)) + raw)

        for name, (pivot, parent) in self.bones.items():
            text(name), text(parent or '')
            out.extend(struct.pack('<3f', *pivot) + struct.pack('<iiii', 0, 0, 0, 0))
        names = list(self.bones)
        parts = self.paper.parts
        rows = np.concatenate([np.concatenate([q['points'][q['faces']], q['normals'], q['uv']], axis=2).reshape(-1, 8) for q in parts])
        table = np.concatenate([np.stack([np.asarray(q['skins'].get(b, np.zeros(len(q['points']))), float) for b in names], axis=1)[q['faces']].reshape(-1, len(names)) for q in parts])
        _, first, back = np.unique(np.round(rows, 5), axis=0, return_index=True, return_inverse=True)
        tri = back.ravel().astype('<i4')
        text('Corpo'), text('')
        out.extend(struct.pack('<3f', 0, 0, 0) + struct.pack('<iiii', len(first), len(tri), 0, len(names)))
        for b in names: text(b)
        out.extend(rows[first].astype('<f4').tobytes() + tri.tobytes())
        w = table[first]
        order = np.argsort(-w, axis=1)[:, :4]
        w = np.take_along_axis(w, order, axis=1)
        w /= np.maximum(w.sum(1, keepdims=True), 1e-9)
        raw = np.zeros(len(first), np.dtype([('b', '<i4', 4), ('w', '<f4', 4)]))
        raw['b'], raw['w'] = order, w
        out.extend(raw.tobytes())
        open(os.path.join(pasta, self.name + '.bytes'), 'wb').write(out)
        self.movimento()
        everything = np.concatenate([q['points'] for q in parts])
        print('EXPORTADO', self.name, 'triangulos', len(tri) // 3, 'pontos', len(first), 'medida', (everything.max(0) - everything.min(0)).round(2), 'base', round(float(everything[:, 1].min()), 3))
        return self

    def movimento(self):
        names = list(self.bones)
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
        open(os.path.join(pasta, self.name + '_mov.bytes'), 'wb').write(out)

    def monta(self, pose=None, offset=(0, 0, 0), yaw=0.0):
        frames, _ = self.frames(pose or Pose())
        spin = euler(0, yaw, 0)
        made = []
        for q in self.paper.parts:
            p, spun = np.zeros_like(q['points']), np.zeros_like(q['normals'])
            for name, w in q['skins'].items():
                turn, base = frames[name]
                p += w[:, None] * ((q['points'] - self.bones[name][0]) @ turn.T + base)
                spun += w[q['faces']][:, :, None] * (q['normals'] @ turn.T)
            made.append((p @ spin.T + vec(*offset), q['faces'], unit(spun) @ spin.T, q['uv']))
        return made

    def chao(self, pose, deep=0.004, lift=None):
        out = pose.copy()
        low = min(q[0][:, 1].min() for q in self.monta(pose)) if lift is None else -lift
        out.move = out.move + vec(0, -low - (deep if lift is None else 0), 0)
        return out

    def frames(self, pose):
        out, local = super().frames(pose)
        if not getattr(pose, 'giro', 0): return out, local
        spin = euler(0, pose.giro, 0)
        local[self.root] = spin @ local[self.root]
        return {name: (spin @ turn, spin @ base) for name, (turn, base) in out.items()}, local

    def firma(self, poses, deep=0.01):
        out = []
        for pose in poses:
            low = min(q[0][:, 1].min() for q in self.monta(pose))
            out.append(self.chao(pose, 0, -low - deep) if low < -deep else pose)
        return out

    def clip(self, name, seconds, poses, loop=False, stride=0.0):
        return super().clip(name, seconds, self.firma(poses) if name == 'morrer' else poses, loop, stride)

    def deita(self, poses, deep=0.004):
        low = min(min(q[0][:, 1].min() for q in self.monta(p)) for p in poses[::3])
        return [self.chao(p, 0, -low - deep) for p in poses]

    def material(self):
        found = bpy.data.materials.get(self.name)
        if found: return found
        material = bpy.data.materials.new(self.name)
        material.use_nodes = True
        material.use_backface_culling = True
        shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
        node = material.node_tree.nodes.new('ShaderNodeTexImage')
        node.image = self.paper.image
        material.node_tree.links.new(node.outputs['Color'], shader.inputs['Base Color'])
        shader.inputs['Roughness'].default_value = 0.78
        return material

    def foto(self, path, groups, eye, target, zoom=60, size=(700, 560), floor=True, water=None):
        data = []
        scene_shot(path, [], eye, target, zoom, (8, 8), 'estudio', (), floor)
        scene = bpy.context.scene
        for made in groups:
            for p, faces, normals, uv in made:
                data = bpy.data.meshes.new('b')
                data.from_pydata(np.stack([-p[:, 0], -p[:, 2], p[:, 1]], axis=1).tolist(), [], faces[:, ::-1].tolist())
                layer = data.uv_layers.new()
                layer.data.foreach_set('uv', uv[:, ::-1].reshape(-1).astype(np.float32))
                data.polygons.foreach_set('use_smooth', [True] * len(faces))
                n = normals[:, ::-1].reshape(-1, 3)
                data.normals_split_custom_set(np.stack([-n[:, 0], -n[:, 2], n[:, 1]], axis=1).tolist())
                data.materials.append(self.material())
                scene.collection.objects.link(bpy.data.objects.new('b', data))
        if water is not None:
            data = bpy.data.meshes.new('agua')
            data.from_pydata([(-40, -40, water), (40, -40, water), (40, 40, water), (-40, 40, water)], [], [(0, 1, 2, 3)])
            data.materials.append(swatch('ClothNavy'))
            scene.collection.objects.link(bpy.data.objects.new('agua', data))
        scene.render.resolution_x, scene.render.resolution_y = size
        bpy.ops.render.render(write_still=True)
        return path

    def folha(self, head, reach=0.3, columns=6, gap=None, rows=None, water=None):
        for old in os.listdir(fotos):
            if old.startswith(self.name + '_') and old.endswith('.png'): os.remove(fotos + old)
        rest = self.monta(next((c[4][0] for c in self.clips if c[0] == 'parado'), None))
        everything = np.concatenate([q[0] for q in rest])
        low, high = everything.min(0), everything.max(0)
        middle, span = (low + high) / 2, np.linalg.norm(high - low) / 2
        for i, (turn, lift) in enumerate(((0, 0.1), (90, 0.05), (180, 0.15), (35, 0.25), (140, 0.5), (30, -1.4))):
            way = unit(vec(math.sin(math.radians(turn)), lift, math.cos(math.radians(turn))))
            self.foto(fotos + '%s_a%d.png' % (self.name, i), [rest], middle + way * span * 3.55, middle, 60, (600, 480), lift > 0)
        for i, turn in enumerate((32, 90)):
            way = unit(vec(math.sin(math.radians(turn)), 0.12, math.cos(math.radians(turn))))
            self.foto(fotos + '%s_b%d.png' % (self.name, i), [rest], vec(*head) + way * reach * 3.6, head, 60, (900, 720))
        wide = gap or max(high[2] - low[2], high[1] - low[1]) * 1.12
        for clip, seconds, loop, stride, poses in self.clips:
            if rows and clip not in rows: continue
            n = len(poses)
            picks = [poses[int(round(i * (n if loop else n - 1) / (columns if loop else columns - 1))) % n] for i in range(columns)]
            turn = math.radians(68)
            side = vec(math.cos(turn), 0, -math.sin(turn))
            groups = [self.monta(pose, side * ((columns - 1) / 2 - i) * wide * 0.86, 0) for i, pose in enumerate(picks)]
            span_ = wide * 0.86 * columns / 2
            look = vec(0, (high[1] + low[1]) * 0.5, 0)
            self.foto(fotos + '%s_c_%s.png' % (self.name, clip), groups, look + unit(vec(math.sin(turn), 0.13, math.cos(turn))) * span_ * 3.45, look, 60, (1500, 250), True, water.get(clip) if water else None)
        return self

    def confere(self):
        for clip, seconds, loop, stride, poses in self.clips:
            if stride: desliza(self, clip)
            low = min(min(q[0][:, 1].min() for q in self.monta(p)) for p in poses[::3])
            print('CLIPE', clip, '%.2fs' % seconds, 'passo %.2f' % stride, 'velocidade %.2f' % (stride / seconds), 'mais baixo %.3f' % low)
        return self

    def fim(self, head, reach=0.3, **options):
        self.exporta().confere()
        if '-semfoto' not in sys.argv: self.folha(head, reach, **options)
        return self


def andadura(f, walk, run, stride, leap, base, gait=None, rush=None, duty=0.64, lift=0.07, high=0.14, sway=3.0, bob=0.01, drop=0.01, tail=8, nod=3, gallop=12, still=0.03, spring=0.05, fold=45, count=24, body=None, rush_duty=0.3, tails=3, perk=18):
    def tails_(t, a, amount, turns, lift_=0):
        for i in range(tails):
            b = vec(*turns.get('cauda%d' % (i + 1), (0, 0, 0)))
            turns['cauda%d' % (i + 1)] = b + vec(lift_ * (1 if i == 0 else 0.3), a * amount * onda(t, 1, -0.1 * i), 0)

    def anda(t):
        a, b = onda(t, 1, 0.05), onda(t, 2, 0.1)
        turns = {k: vec(*v) for k, v in base.items()}
        for name, e in dict(corpo=(0, 0, sway * 0.7 * a), peito=(nod * 0.4 * b, sway * a, -sway * a), quadril=(0, -sway * 1.2 * a, sway * a), pescoco=(nod * b, -sway * 0.8 * a, 0), cabeca=(-nod * b, -sway * 0.4 * a, 0)).items(): turns[name] = vec(*turns.get(name, (0, 0, 0))) + vec(*e)
        tails_(t, 1, tail, turns)
        return Pose((0.3 * bob * a, -drop + bob * b, 0), turns)

    def corre(t):
        g, c = onda(t, 1, 0.12), onda(t, 1, -0.13)
        turns = {k: vec(*v) for k, v in base.items()}
        for name, e in dict(corpo=(gallop * 0.4 * g, 0, 1.5 * c), peito=(-gallop * 0.7 * c, 0, 0), quadril=(gallop * c, 0, 0), pescoco=(-gallop * 0.5 * g + gallop * 0.4 * c, 0, 0), cabeca=(gallop * 0.2 * g - 4, 0, 0), orelhaE=(-24, 0, 0), orelhaD=(-24, 0, 0)).items(): turns[name] = vec(*turns.get(name, (0, 0, 0))) + vec(*e)
        tails_(t, 0.6, tail, turns, perk + 8 * c)
        return Pose((0, spring * onda(t, 1, 0.36) - drop, 0), turns)

    f.clip('andar', stride / walk, marcha(count, gait or dict(TE=0.0, FE=0.24, TD=0.5, FD=0.74), duty, stride, lift, fold, anda), True, stride)
    f.clip('correr', leap / run, marcha(count, rush or dict(TE=0.0, TD=0.1, FE=0.44, FD=0.55), rush_duty, leap, high, fold * 1.5, corre), True, leap)
    return f


def com(pose, **turns):
    return Pose(pose.move, {**pose.turns, **turns}, pose.feet, pose.tilt, pose.pitch, pose.scales, pose.limp)


def piscada(f, t, when=(0.3, 0.72), wide=0.035, closed=0.0):
    k = max([closed] + [max(0.0, 1 - abs(t - w) / wide) for w in when])
    return f.pisca(min(1.0, k * 1.3))


def esfinge(front=0.26, back=0.14, roll=-66, wide=0.01, slide=0.0):
    return dict(feet=dict(FE=(-wide, 0.0, front), FD=(wide, 0.0, front - 0.02), TE=(-wide * 2, 0.0, back), TD=(wide * 2, 0.0, back)), pitch=dict(FE=0, FD=0, TE=roll, TD=roll))


def ponta(pile, base, tip, radius, bone, sides=4, flat=1.0, up=(0, 0, 1)):
    base, tip = vec(*base), vec(*tip)
    frame = facing(tip - base, up)
    ring = [base + frame[:, 0] * math.cos(a) * radius * flat + frame[:, 1] * math.sin(a) * radius for a in (math.tau * (i + 0.5) / sides for i in range(sides))]
    faces = [(i, (i + 1) % sides, sides) for i in range(sides)] + [(0, i + 1, i) for i in range(1, sides - 1)]
    return pile.raw(ring + [tip], faces, 'White', bone, 50)


def crina(m, spots, heights, bones, wide=0.032, lean=0.5, seed=3):
    random = np.random.default_rng(seed)
    for share, size in ((0.35, 1.0), (0.8, 0.58)):
        line_ = [vec(*q) + (0, h * share * random.uniform(0.94, 1.06), -h * share * lean) for q, h in zip(spots, heights)]
        for i in range(len(line_) - 1): m.cone(line_[i], line_[i + 1], wide * size, wide * size, bones[i], wide * 0.9)
    return m
