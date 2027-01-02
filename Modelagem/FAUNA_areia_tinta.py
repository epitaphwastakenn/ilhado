import FAUNA_kit
from FAUNA_kit import Studio, rgb, grain, ramp, flat, KDTree, celulas, semeia
from ilhado_blender import palette
from BICHOS_fera import *

lisos = ('EyeBlack', 'White', 'EyeWhite', 'CharTeeth', 'OldBone', 'Brass', 'AgedGold', 'NadirRedDark', 'WinterShade', 'GeodePink', 'GeodePurple', 'FungusCapDark', 'DeepMaw')
pastaFauna = os.path.join(root, 'Assets/Ilhado/Modelos/FAUNA')
cor = lambda name: np.array(palette[name][:3], float) * (255.0 if max(palette[name][:3]) <= 1.0 else 1.0)


class Tela(Studio):
    reach = 0.2

    def light(self, rays=26, reach=None):
        super().light(rays, self.reach)


def peca(pile, keep):
    used = np.unique(pile.faces[keep])
    remap = np.full(len(pile.points), -1)
    remap[used] = np.arange(len(used))
    out = Pile()
    out.add(pile.points[used], remap[pile.faces[keep]], pile.colors[keep], pile.normals[keep], {k: v[used] for k, v in pile.skins.items()})
    return out


def separa(f):
    out = []
    for label, pile, bone in f.parts:
        name = 'Sela' if label.startswith('Sela') else 'Corpo'
        glow = label.startswith('Brilho')
        groups = pecas(pile.points, pile.faces)
        kinds, back, counts = np.unique(groups, return_inverse=True, return_counts=True)
        back = back.ravel()
        smooth = np.zeros(len(kinds), bool)
        for i in range(len(kinds)):
            tones = set(pile.colors[back == i])
            smooth[i] = counts[i] < 14 or (counts[i] < 420 and bool(tones & set(lisos)))
        solid = smooth[back] | glow
        if solid.any():
            for tone in sorted(set(pile.colors[solid])): out.append((name, peca(pile, solid & (pile.colors == tone)), tone, glow))
        if (~solid).any():
            head = pile.skins.get('cabeca', np.zeros(len(pile.points))) + pile.skins.get('mandibula', np.zeros(len(pile.points)))
            near = (head[pile.faces].mean(axis=1) > 0.5) & ~solid
            for keep in (near, ~near & ~solid):
                if keep.any(): out.append((name, peca(pile, keep), None, near is keep))
    return out


def espalha(piles, count, seed=3):
    random = np.random.default_rng(seed)
    corners = np.concatenate([p.points[p.faces] for p in piles])
    tones = np.concatenate([p.colors for p in piles])
    size = np.linalg.norm(np.cross(corners[:, 1] - corners[:, 0], corners[:, 2] - corners[:, 0]), axis=1)
    pick = random.choice(len(size), count, p=size / size.sum())
    u, v = random.random((2, count))
    u, v = np.where(u + v > 1, 1 - u, u), np.where(u + v > 1, 1 - v, v)
    a, b, c = corners[pick].transpose(1, 0, 2)
    table = {t: cor(t) for t in set(tones)}
    spots = a + (b - a) * u[:, None] + (c - a) * v[:, None]
    return spots, np.array([table[t] for t in tones[pick]])


def pinta(f, trato='pelo', macio=0.012, fio=150, forca=0.34, escama=0.0, rasga=0.6, size=1024, pernas=0.0, tom=None, noite=None):
    groups = separa(f)
    t = Tela(f.name)
    everything = np.concatenate([p.points for _, p, _, _ in groups])
    t.reach = 0.11 * float(np.linalg.norm(everything.max(0) - everything.min(0)))
    for name in ('Corpo', 'Sela'):
        soft = [p for n, p, tone, _ in groups if n == name and tone is None]
        if not soft: continue
        spots, colors = espalha(soft, 46000)
        tree = KDTree(len(spots))
        for i, s in enumerate(spots): tree.insert(s, i)
        tree.balance()
        seeds = None
        if escama and name == 'Corpo':
            whole = Pile()
            for p in soft: whole.join(p)
            seeds = semeia(whole, lambda s, n: np.full(len(s), escama), 5)[0]
        cloth = name == 'Sela'

        def tone(p, n, tree=tree, colors=colors, seeds=seeds, cloth=cloth):
            blur = macio * (0.35 if cloth else 1)
            bend = np.stack([grain(p, fio * 0.5, 31 + k) - 0.5 for k in range(3)], axis=1) * 2 * blur * (0 if cloth else rasga)
            look = p + bend
            out = np.zeros((len(p), 3))
            for i, q in enumerate(look):
                found = tree.find_n(q, 9)
                w = np.exp(-np.array([(d / blur) ** 2 for _, _, d in found])) + 1e-6
                out[i] = w @ colors[[k for _, k, _ in found]] / w.sum()
            wide = grain(p, fio * 0.045, 11) - 0.5
            if cloth: out = out * (0.9 + 0.2 * grain(p, 240, 4))[:, None]
            elif trato == 'pelo': out = out * (1 - forca / 2 + forca * FAUNA_kit.fios(p, fio, 2, pernas))[:, None]
            elif trato == 'pena': out = out * (1 - forca / 2 + forca * (0.6 * grain(p * (1, 1, 0.12), fio, 3) + 0.4 * grain(p, fio * 0.35, 5)))[:, None]
            else: out = out * (1 - forca / 2 + forca * (0.5 * grain(p, fio, 3) + 0.5 * grain(p, fio * 0.3, 8)))[:, None]
            if seeds is not None:
                cell, edge = celulas(p, seeds)
                rnd = np.random.default_rng(4).uniform(0.88, 1.12, len(seeds))
                out = out * (rnd[cell] * (0.7 + 0.3 * ramp(0.0, escama * 0.22, edge)))[:, None]
            out = out * (1 + 0.16 * wide)[:, None] * (0.95 + 0.07 * n[:, 1])[:, None]
            return tom(p, n, out) if tom and not cloth else out

        for n, pile, solid, flag in groups:
            if n == name and solid is None:
                t.add(n, pile, tone, '', (0, 0, 0), None, 1.55 if flag and not cloth else 0.6 if cloth else 1.0, 1 if cloth else 0, 1.0)
                t.parts[-1].update(skins=pile.skins, glow=None)
    for name, pile, solid, glow in groups:
        if solid is None: continue
        shiny = solid in ('EyeBlack', 'White')
        t.add(name, pile, lambda p, n, c=cor(solid), shiny=shiny: flat(p, c) * (1.0 if shiny else (0.92 + 0.16 * grain(p, fio, 6))[:, None]), '', (0, 0, 0), None, 1.0, 1 if name == 'Sela' else 0, 0.2 if glow or shiny else 0.7)
        t.parts[-1].update(skins=pile.skins, glow=cor(solid) if glow else cor('HotSpark') * 0.6 if solid == noite else None)
    t.paint(size)
    target = os.path.join(pastaFauna, f.name + '.png')
    if os.path.exists(target): os.remove(target)
    os.rename(os.path.join(root, 'Assets/Ilhado/Art/Chefes', f.name + '.png'), target)
    f.paper = t
    if any(q['glow'] is not None for q in t.parts): luz(f, t, size)
    return f


def luz(f, t, size):
    picture, used = np.zeros((size, size, 3), np.float32), np.zeros((size, size), bool)
    for q in t.parts:
        if q['glow'] is None: continue
        for tri in q['uv'] * size:
            lo = np.maximum(np.floor(tri.min(0)).astype(int) - 2, 0)
            hi = np.minimum(np.ceil(tri.max(0)).astype(int) + 3, size)
            x, y = np.meshgrid(np.arange(lo[0], hi[0]) + 0.5, np.arange(lo[1], hi[1]) + 0.5)
            (ax, ay), (bx, by), (cx, cy) = tri
            d = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
            if abs(d) < 1e-9: continue
            wa = ((by - cy) * (x - cx) + (cx - bx) * (y - cy)) / d
            wb = ((cy - ay) * (x - cx) + (ax - cx) * (y - cy)) / d
            near = 1.0 / max(3.0, math.sqrt(abs(d)))
            inside = (wa > -near) & (wb > -near) & (wa + wb < 1 + near)
            picture[lo[1]:hi[1], lo[0]:hi[0]][inside] = q['glow'] * 0.8
    image = bpy.data.images.new(f.name + '_luz', size, size)
    pixels = np.ones((size, size, 4), np.float32)
    pixels[..., :3] = picture / 255
    image.pixels.foreach_set(pixels.ravel())
    image.filepath_raw, image.file_format = os.path.join(pastaFauna, f.name + '_luz.png'), 'PNG'
    image.save()
    t.glow = image


def grava(f):
    out = bytearray(b'ILHM' + struct.pack('<ii', 2, len(f.bones) + len({q['name'] for q in f.paper.parts})))

    def text(v):
        raw = v.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)

    for name, (pivot, parent) in f.bones.items():
        text(name), text(parent or '')
        out.extend(struct.pack('<3f', *pivot) + struct.pack('<iiii', 0, 0, 0, 0))
    names = list(f.bones)
    for label in ('Corpo', 'Sela'):
        parts = [q for q in f.paper.parts if q['name'] == label]
        if not parts: continue
        rows = np.concatenate([np.concatenate([q['points'][q['faces']], q['normals'], q['uv']], axis=2).reshape(-1, 8) for q in parts])
        table = np.concatenate([np.stack([np.asarray(q['skins'].get(b, np.zeros(len(q['points']))), float) for b in names], axis=1)[q['faces']].reshape(-1, len(names)) for q in parts])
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
        print('PECA', f.name, label, 'triangulos', len(tri) // 3, 'pontos', len(first))
    open(os.path.join(pastaFauna, f.name + '.bytes'), 'wb').write(out)


def material(f):
    found = bpy.data.materials.get(f.name)
    if found: return found
    made = FAUNA_kit.Bicho.material(f)
    if hasattr(f.paper, 'glow'):
        tree = made.node_tree
        shader = next(n for n in tree.nodes if n.type == 'BSDF_PRINCIPLED')
        node = tree.nodes.new('ShaderNodeTexImage')
        node.image = f.paper.glow
        tree.links.new(node.outputs['Color'], shader.inputs['Emission Color'])
        shader.inputs['Emission Strength'].default_value = 1.2
    return made


def monta(f, pose=None, offset=(0, 0, 0), saddle=False):
    keep = f.paper.parts
    f.paper.parts = [q for q in keep if saddle or q['name'] != 'Sela']
    made = FAUNA_kit.Bicho.monta(f, pose, offset)
    f.paper.parts = keep
    return made


def foto(f, path, groups, eye, target, zoom, size, floor=True):
    f.material = lambda: material(f)
    return FAUNA_kit.Bicho.foto(f, path, groups, eye, target, zoom, size, floor)
