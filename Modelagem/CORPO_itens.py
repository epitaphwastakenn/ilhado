import math, os, re, sys
import numpy as np
import CORPO_kit as K
import CORPO_foto as F
import CORPO_padroes as P
import CORPO_camisas, CORPO_calcas, CORPO_coletes

tints = dict(re.findall(r'\("(\w+)", ClothingSlot\.\w+, \d+, Swatch\.(\w+)\)', open(os.path.join(K.scripts, 'Game/AutoPilot76CORPO.cs'), encoding='utf8').read()))
patterns = {'camisa_xadrez': P.plaid, 'camisa_florida': P.floral, 'blusa_combate': P.camo, 'calca_combate': P.camo, 'kilt': P.tartan}
glowing = {'Fire', 'Ember', 'Neon', 'Electric', 'Magic', 'LichGlow', 'Flash', 'Xp', 'AlienGlowMid', 'AlienGlowDeep', 'DrillHot', 'DrillCore', 'ToxicGlow', 'DeepGlow', 'LureGlow', 'MangeGlow', 'HotSpark', 'CoreBlue', 'LightBlade', 'LightBladeGreen', 'LightBladeRed', 'Crystal', 'Water', 'WaterShallow', 'WaterDeep'}
names = [n for n in K.palette if n not in glowing]
tones = np.array([K.palette[n] for n in names], dtype=float)
weights = np.array([0.9, 1.2, 0.8])


def nearest(color): return int((((tones - color) * weights) ** 2).sum(1).argmin())


def finer(p, uv, tris, limit, tone):
    p, uv, tris = p, uv, np.asarray(tris)
    done = []
    for _ in range(9):
        a, b, c = tris[:, 0], tris[:, 1], tris[:, 2]
        size = np.maximum(np.maximum(np.linalg.norm(p[a] - p[b], axis=1), np.linalg.norm(p[b] - p[c], axis=1)), np.linalg.norm(p[c] - p[a], axis=1))
        spots = [uv[a] * u + uv[b] * v + uv[c] * (1 - u - v) for u, v in ((0.8, 0.1), (0.1, 0.8), (0.1, 0.1), (0.45, 0.45), (0.45, 0.1), (0.1, 0.45), (0.34, 0.33))]
        seen = np.stack([tone(s) for s in spots])
        mixed = (np.abs(seen - seen[-1:]).max((0, 2)) > 14) | (size > 0.07)
        split = mixed & (size > limit)
        done.append(tris[~split])
        tris = tris[split]
        if not len(tris): break
        edges = np.sort(np.concatenate([tris[:, [0, 1]], tris[:, [1, 2]], tris[:, [2, 0]]]), axis=1)
        keys, back = np.unique(edges, axis=0, return_inverse=True)
        back = back.reshape(-1)
        start = len(p)
        p = np.concatenate([p, (p[keys[:, 0]] + p[keys[:, 1]]) / 2])
        uv = np.concatenate([uv, (uv[keys[:, 0]] + uv[keys[:, 1]]) / 2])
        n = len(tris)
        d, e, f = start + back[:n], start + back[n:2 * n], start + back[2 * n:]
        a, b, c = tris[:, 0], tris[:, 1], tris[:, 2]
        tris = np.concatenate([np.stack(q, 1) for q in ((a, d, f), (d, b, e), (f, e, c), (d, e, f))])
    done.append(tris)
    return p, uv, np.concatenate(done)


def dye(name, mesh_uv, base):
    u, v = mesh_uv[:, 0] * 1024, mesh_uv[:, 1] * 768
    out = np.zeros((len(u), 3))
    for g, (x, y, w, h, lo, hi) in K.regions.items():
        if g > 5: continue
        m = (u >= x) & (u < x + w) & (v >= y) & (v < y + h)
        if not m.any(): continue
        a = (u[m] - x - 4) / (w - 8) - 0.5
        b = (v[m] - y - 4) / (h - 8) * (hi - lo) + lo
        if name == 'kilt': out[m] = P.tartan(a * 0.72, 0.505 + (b - 0.525) * 2, base)
        else: out[m] = patterns[name](a * K.girths[g], b, base)
    return out


def painted(name, mesh, table, limit):
    base = np.array(K.palette[tints[name]], dtype=float)
    colors, mapped = F.colors_of(mesh, table)
    p, uv = mesh.p, mesh.uv
    flat = ~mapped[mesh.tris[:, 0]]
    parts_p, parts_t, parts_c = [p], [mesh.tris[flat]], [colors[mesh.tris[flat][:, 0]]]
    if (~flat).any():
        q, quv, qt = finer(p, uv, mesh.tris[~flat], limit, lambda spot: dye(name, spot, base))
        middle = quv[qt].mean(1)
        parts_p.append(q)
        parts_t.append(qt + len(p))
        parts_c.append(dye(name, middle, base))
    return np.concatenate(parts_p), np.concatenate(parts_t), np.concatenate(parts_c)


def model(name):
    slot = 'shirt' if name in CORPO_camisas.pieces else 'pants' if name in CORPO_calcas.pieces else 'vest'
    base = K.palette[tints[name]]
    table = K.fill_slots(**{slot: base})
    if slot == 'shirt': mesh = CORPO_camisas.pieces[name](False).mesh()
    elif slot == 'pants': mesh = CORPO_calcas.build(name)[0].mesh()
    else: mesh = CORPO_coletes.pieces[name]().mesh()
    if name == 'kilt':
        keep = (mesh.p[mesh.tris][:, :, 1] > 0.47).all(1)
        mesh.tris = mesh.tris[keep]
    F.poses['varal'] = {6: (0, 0, -30), 9: (0, 0, 30), 12: (0, 0, -5), 15: (0, 0, 5)}
    F.poses['deitada'] = {6: (0, 0, -24), 9: (0, 0, 24), 12: (0, 0, -7), 15: (0, 0, 7)}
    if name == 'poncho': F.poses['varal'] = F.poses['deitada'] = {6: (0, 0, -8), 9: (0, 0, 8)}
    return mesh, table


def base_of(name): return K.palette[tints[name]]


def pose(mesh, name):
    p, n = F.posed(mesh, name)
    copy = K.Mesh(p, n, mesh.uv, mesh.w, mesh.tris)
    return copy


def save(folder, name, kind, p, tris, colors):
    pick = np.array([nearest(c) for c in colors])
    np.savez(os.path.join(folder, '%s_%s.npz' % (kind, name)), p=p, tris=tris, tone=pick, names=np.array(names))


def main():
    folder = os.path.join(K.root, 'Logs/itens')
    os.makedirs(folder, exist_ok=True)
    wanted = [a for a in sys.argv[1:]] or list(tints)
    for name in wanted:
        mesh, table = model(name)
        up = pose(mesh, 'varal')
        p, tris, colors = painted(name, up, table, 0.019)
        middle = (p[np.unique(tris)].max(0) + p[np.unique(tris)].min(0)) / 2
        q = (p - middle) * np.array([-1, 1, -1])
        save(folder, name, 'icone', q, tris, colors)
        print('icone', name, len(tris))
        flat = pose(mesh, 'deitada')
        p, tris, colors = painted(name, flat, table, 0.062)
        used = np.unique(tris)
        if name != 'poncho':
            tris = np.concatenate([tris, tris[:, ::-1] + len(p)])
            colors = np.concatenate([colors, np.tile(np.array(base_of(name)) * 0.5, (len(colors), 1))])
            p = np.concatenate([p, p * np.array([0.98, 1, 0.98])])
        middle = (p[used].max(0) + p[used].min(0)) / 2
        q = (p - middle) * 0.5
        q = np.stack([-q[:, 0], q[:, 2] * 0.45, q[:, 1]], 1)
        q[:, 1] -= q[used][:, 1].min() - 0.004
        save(folder, name, 'chao', q, tris, colors)
        print(name, tints[name], len(tris))


main()
