import ARMADURA_faz as Z
from ARMADURA_kit import *

names = [n for n in K.palette if n not in {'Neon', 'Electric', 'Magic', 'Flash', 'Water', 'WaterShallow', 'WaterDeep', 'Crystal'}]
tones = np.array([K.palette[n] for n in names], dtype=float)
source = open(os.path.join(K.root, 'Modelagem/CORPO_itens.py'), encoding='utf8').read()
helpers = {'np': np}
exec(source[source.index('def finer'):source.index('def dye')], helpers)
F = Z.F


def colored(mesh, colors, base, limit):
    flat, mapped = F.colors_of(mesh, colors)
    plain = ~mapped[mesh.tris[:, 0]]
    p, t, c = [mesh.p], [mesh.tris[plain]], [flat[mesh.tris[plain][:, 0]]]
    if (~plain).any():
        tone = lambda spot: Z.paint(base)(spot[:, 0] * 1024, spot[:, 1] * 768) if limit < 0.03 else np.tile(np.array(base, float), (len(spot), 1))
        q, uv, tris = helpers['finer'](mesh.p, mesh.uv, mesh.tris[~plain], limit, tone)
        p.append(q)
        t.append(tris + len(mesh.p))
        c.append(tone(uv[tris].mean(1)))
    return np.concatenate(p), np.concatenate(t), np.concatenate(c)


swaps = {'armorSteel': 'HollowSteel', 'armorSteelDark': 'RoofSlate', 'outfitSteel': 'SteelGrayLight', 'outfitGoldDeep': 'AgedGold', 'nadirRock': 'RoofSlateDark', 'nadirRockLight': 'SlateRock', 'nadirCyan': 'HollowGlow', 'nadirViolet': 'LumeViolet'}


def save(name, kind, p, tris, colors):
    kept = (((tones[None] - colors[:, None]) * np.array([0.9, 1.2, 0.8])) ** 2).sum(2).argmin(1) if len(colors) < 40000 else np.array([(((tones - c) * np.array([0.9, 1.2, 0.8])) ** 2).sum(1).argmin() for c in colors])
    folder = os.path.join(K.root, 'Logs/armaduras')
    os.makedirs(folder, exist_ok=True)
    np.savez(os.path.join(folder, '%s_%s.npz' % (kind, name)), p=p, tris=tris, tone=kept, names=np.array(names))


def main():
    Z.P.mail.__defaults__ = (0.05,)
    built = Z.garments()
    F.poses['varal'] = {6: (0, 0, -20), 9: (0, 0, 20), 12: (0, 0, -4), 15: (0, 0, 4)}
    for set_, (m, tints, hat, vest, pants) in Z.sets.items():
        colors = table(**tints)
        for name, group, variant in (('elmo', 'Hat', hat), ('cota' if m is Z.A else 'manto', 'Shirt', hat), ('peitoral' if m is Z.A else 'couraca', 'Vest', vest), ('grevas', 'Pants', pants)):
            for slot, swatch in swaps.items(): colors[K.slots[slot]] = K.palette[swatch]
            mesh = built[Z.G(group), variant]
            if group == 'Pants': mesh = join(mesh, built[49, pants])
            p, n = F.posed(mesh, 'varal') if group != 'Hat' else (mesh.p, mesh.n)
            mesh = K.Mesh(p, n, mesh.uv, mesh.w, mesh.tris)
            for kind, limit in (('icone', 0.016), ('chao', 0.09)):
                q, tris, tone = colored(mesh, colors, tints['shirt'], limit)
                if name == 'couraca' and kind == 'icone':
                    far = (q[:, 2] < -0.235) & (np.hypot(q[:, 0], q[:, 1] - 1.31) > 0.28)
                    q = q.copy()
                    q[far] = V(0, 1.24, -0.28) + (q[far] - V(0, 1.31, -0.28)) * 0.74
                used = np.unique(tris)
                q = q - (q[used].max(0) + q[used].min(0)) / 2
                if kind == 'icone': q = q * np.array([-1, 1, -1])
                elif group == 'Hat': q = q * np.array([-1, 1, -1]) * 0.55
                else: q = np.stack([-q[:, 0], q[:, 2] * 0.55, q[:, 1]], 1) * 0.55
                if kind == 'chao': q[:, 1] -= q[used][:, 1].min() - 0.004
                save(name + '_' + set_, kind, q, tris, tone)
                print(kind, name, set_, len(tris))


main()
