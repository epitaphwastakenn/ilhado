import BICHOS_fera
from GADO_kit import *
import GADO_kit
from DOM_kit import Studio, grain, ramp, flat
from DOM_kit import mix as tinge

pasta = os.path.join(root, 'Assets/Ilhado/Modelos/FAUNA')
cor = lambda name: np.array(palette[name], float)


def fios(p, scale, seed=1, low=0.5):
    body = 0.55 * grain(p * (1, 0.8, 0.15), scale, seed) + 0.45 * grain(p * (1, 0.9, 0.13), scale * 2.2, seed + 7)
    leg = 0.55 * grain(p * (1, 0.15, 1), scale, seed + 3) + 0.45 * grain(p * (1, 0.13, 1), scale * 2.2, seed + 9)
    k = ramp(low + 0.05, low - 0.05, p[:, 1])
    return body * (1 - k) + leg * k


def pele(m, scale=150, edge=0.02, soft=0.004, streak=0.26, low=0.5, kind='pelo', bare=('casco', 'ubere', 'couro'), shift=(0, 0, 0), firme=('CharMouth',)):
    def tone(p, n):
        p = p - vec(*shift)
        hair = fios(p, scale, 3, low) if kind != 'crina' else 0.5 * grain(p * (1, 0.045, 0.5), scale, 2) + 0.5 * grain(p * (1, 0.035, 0.5), scale * 2.1, 5)
        rim = edge
        if hasattr(m, 'fino'): rim = edge * (1 - 0.72 * ramp(m.fino[1], m.fino[1] * 0.7, np.linalg.norm(p - m.fino[0], axis=1)))
        live = [name for name in m.names if m.of(name)]
        owner = np.zeros(len(p), int)
        if len(live) > 1:
            rest = np.stack([m.level(name, p) for name in live[1:]])
            close = rest.min(axis=0) < 0.05
            if close.any(): owner[close] = np.argmin(np.concatenate([m.level(live[0], p[close])[None], rest[:, close]]), axis=0)
        out = np.stack([cor(m.tones[name]) for name in live])[owner]
        for name, color, field in m.stains:
            if name not in live: continue
            here = owner == live.index(name)
            if not here.any(): continue
            v = np.full(len(p), -1.0)
            v[here] = field(p[here])
            out = tinge(out, cor(color), ramp(-soft, soft, v + (hair - 0.5) * (rim if color not in firme else 0)) * here)
        if kind == 'la':
            curl = np.abs(grain(p, scale * 0.42, 4) - 0.5) * 2
            return out * (0.8 + 0.3 * curl ** 0.6 + 0.06 * (grain(p, scale, 8) - 0.5))[:, None]
        if kind == 'crina': out = out + 30 * (ramp(0.5, 0.78, hair) * (0.35 + 0.65 * ramp(-0.2, 0.9, n[:, 1] + 0.4)))[:, None]
        naked = np.isin(owner, [live.index(name) for name in bare if name in live])
        force = np.where(naked, 0.1, streak if kind != 'crina' else 0.75)
        wide = 1 + 0.16 * (grain(p, scale * 0.045, 11) - 0.5)
        return out * ((1 + force * (hair - 0.5)) * wide * (0.97 + 0.07 * n[:, 1]))[:, None]
    GADO_kit.tintas.append(tone)
    return '@%d' % (len(GADO_kit.tintas) - 1)


class Tela(Studio):
    reach = 0.2

    def light(self, rays=30, reach=None):
        super().light(rays, self.reach)

    def unwrap(self, margin, angle=62):
        gain = 2.0 / max(1e-6, max(np.ptp(q['points'], axis=0).max() for q in self.parts))
        keep = [q['points'] for q in self.parts]
        for k, q in enumerate(self.parts): q['points'] = (q['points'] * gain * q['density'] - (k * 9, 0, 0)) / q['density']
        super().unwrap(margin, angle)
        for q, p in zip(self.parts, keep): q['points'] = p


def parte_de(pile, chosen):
    out = Pile()
    used = np.unique(pile.faces[chosen])
    remap = np.full(len(pile.points), -1)
    remap[used] = np.arange(len(used))
    out.points, out.faces, out.normals = pile.points[used], remap[pile.faces[chosen]], pile.normals[chosen]
    return out


def assa(f, file, size=1024, like=None, fine=1.9, body=1.0):
    t = Tela(file)
    spots, size_ = [], f.data.get('escala', 1.0)
    t.reach = 0.13 * max(np.ptp(np.concatenate([p.points for _, p, _ in f.parts]), axis=0))
    for group, (label, pile, bone) in enumerate(f.parts):
        face = sum((pile.skins.get(n, 0) for n in ('cabeca', 'mandibula')), np.zeros(len(pile.points)))[pile.faces].mean(axis=1) > 0.6
        pile.uv = np.zeros((len(pile.faces), 3, 2))
        painted = np.array([str(c).startswith('@') for c in pile.colors])
        plain = [c for c in dict.fromkeys(pile.colors[~painted])]
        jobs = [(c, pile.colors == c) for c in dict.fromkeys(pile.colors[painted])] + [(c, pile.colors == c) for c in plain]
        for c, chosen in jobs:
            for near in (False, True):
                mine = chosen & (face == near)
                if not mine.any(): continue
                if c.startswith('@'): tone = GADO_kit.tintas[int(c[1:])]
                else: tone = lambda p, n, c=cor(c): flat(p, c) * (0.95 + 0.1 * grain(p, 260 / max(0.3, t.reach * 4), 3))[:, None]
                t.add(label, parte_de(pile, mine), lambda p, n, tone=tone: tone(p / size_, n), '', (0, 0, 0), None, (fine if near else body) * (0.75 if label in ('Sela', 'Cabresto') else 1.0), group, f.data.get('sombra', 0.9) if c not in ('EyeBlack', 'White') else 0.2)
                spots.append((pile, mine))
    if like is not None:
        t.unwrap = lambda margin, angle=62: [q.__setitem__('uv', pile.uv_like[mine]) for q, (pile, mine) in zip(t.parts, spots)]
        for (_, pile, _), (_, other_, _) in zip(f.parts, like.parts):
            if len(pile.faces) != len(other_.faces) or np.abs(pile.points - other_.points).max() > 1e-6: raise ValueError('malha diferente da primeira: ' + file)
            pile.uv_like = other_.uv
    t.paint(size, 0.002)
    for q, (pile, mine) in zip(t.parts, spots): pile.uv[mine] = q['uv']
    os.makedirs(pasta, exist_ok=True)
    target = os.path.join(pasta, file + '.png')
    if os.path.exists(target): os.remove(target)
    os.rename(os.path.join(root, 'Assets/Ilhado/Art/Chefes', file + '.png'), target)
    for _, pile, _ in f.parts:
        pile.png = target
        pile.__dict__.pop('uv_like', None)
    f.data['png'] = target
    return f


def material(path):
    name = 'pintura_' + os.path.basename(path)
    found = bpy.data.materials.get(name)
    if found: return found
    made = bpy.data.materials.new(name)
    made.use_nodes = True
    made.use_backface_culling = True
    shader = next(n for n in made.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    node = made.node_tree.nodes.new('ShaderNodeTexImage')
    node.image = bpy.data.images.load(path)
    made.node_tree.links.new(node.outputs['Color'], shader.inputs['Base Color'])
    shader.inputs['Roughness'].default_value = 0.8
    return made


plain_stand = BICHOS_fera.stand


def stand(made, collection):
    for label, pile in made:
        if not hasattr(pile, 'uv'):
            plain_stand([(label, pile)], collection)
            continue
        data = bpy.data.meshes.new(label)
        data.from_pydata([(-p[0], -p[2], p[1]) for p in pile.points], [], [tuple(int(i) for i in f[::-1]) for f in pile.faces])
        data.materials.append(material(pile.png))
        layer = data.uv_layers.new()
        layer.data.foreach_set('uv', pile.uv[:, ::-1].reshape(-1).astype(np.float32))
        data.polygons.foreach_set('use_smooth', [True] * len(pile.faces))
        normals = unit(pile.normals[:, ::-1].reshape(-1, 3))
        data.normals_split_custom_set([(-n[0], -n[2], n[1]) for n in normals])
        collection.objects.link(bpy.data.objects.new(label, data))


BICHOS_fera.stand = stand


def escreve(f, file):
    from FACES_confere import ensure
    out = bytearray()

    def text(v):
        raw = v.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)

    out.extend(b'ILHM' + struct.pack('<ii', 2, len(f.bones) + len(f.parts)))
    for name, (pivot, parent) in f.bones.items():
        text(name), text(parent or '')
        out.extend(struct.pack('<3f', *pivot) + struct.pack('<iiii', 0, 0, 0, 0))
    names = list(f.bones)
    total = 0
    for label, pile, bone in f.parts:
        rows = np.concatenate([pile.points[pile.faces], pile.normals, pile.uv], axis=2).reshape(-1, 8)
        table = np.stack([np.asarray(pile.skins.get(b, np.zeros(len(pile.points))), float) for b in names], axis=1)[pile.faces].reshape(-1, len(names))
        _, first, back = np.unique(np.round(rows, 5), axis=0, return_index=True, return_inverse=True)
        tri = back.ravel().astype('<i4')
        text(label), text('')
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
        total += len(tri) // 3
    path = os.path.join(pasta, file + '.bytes')
    open(path, 'wb').write(out)
    cloud = np.concatenate([p.points for _, p, _ in f.parts])
    print('EXPORTADO', file, 'triangulos', total, [(l, len(p.faces)) for l, p, _ in f.parts], 'medida', np.ptp(cloud, axis=0).round(2), 'base %.3f' % cloud[:, 1].min())
    return path


GADO_kit.pele, GADO_kit.assa, GADO_kit.escreve = pele, assa, escreve
