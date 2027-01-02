import os, sys
import numpy as np
import MAFIA_pecas as T
import CORPO_kit as K, CORPO_calcas as B

sys.argv = [sys.argv[0], 'nada']
import CORPO_foto as F
source = open(os.path.join(K.root, 'Modelagem/CORPO_itens.py'), encoding='utf8').read().replace('\nmain()\n', '\n')
space = {'__name__': 'itens'}
exec(compile(source, 'CORPO_itens', 'exec'), space)
folder = os.path.join(K.root, 'Logs/itens')
os.makedirs(folder, exist_ok=True)
for old in os.listdir(folder): os.remove(os.path.join(folder, old))
F.poses['varal'] = {6: (0, 0, -30), 9: (0, 0, 30), 12: (0, 0, -5), 15: (0, 0, 5)}
F.poses['deitada'] = {6: (0, 0, -24), 9: (0, 0, 24), 12: (0, 0, -7), 15: (0, 0, 7)}
makers = {**{n: ('shirt', lambda m=m: m(False).mesh()) for n, m, _ in T.shirts.values()}, **{n: ('pants', lambda n=n: B.build(n)[0].mesh()) for n, _ in T.pants.values()}, **{n: ('vest', lambda m=m: m().mesh()) for n, m, _ in T.vests.values()}}
wide = {1: 31, 4: 13, 5: 13}


def bands(mesh, colors, base):
    p, w, out, tones = list(mesh.p), list(mesh.n), [], []
    u, v = mesh.uv[:, 0] * 1024, mesh.uv[:, 1] * 768
    for tri in mesh.tris:
        i = tri[0]
        region = next((g for g in wide if K.regions[g][0] <= u[i] < K.regions[g][0] + K.regions[g][2] and K.regions[g][1] <= v[i] < K.regions[g][1] + K.regions[g][3]), None)
        if region is None:
            out.append(tuple(tri))
            tones.append(colors[i])
            continue
        x, _, size = K.regions[region][:3]
        phase = [((u[k] - x - 4) / (size - 8) - 0.5) * wide[region] + 100.25 for k in tri]
        low, high = min(phase), max(phase)
        cuts = sorted(c for n in range(int(low) - 1, int(high) + 2) for c in (n, n + 0.13) if low + 1e-4 < c < high - 1e-4)
        left = [(p[k], w[k], f) for k, f in zip(tri, phase)]
        for edge in cuts + [None]:
            if edge is None: near, far = left, []
            else:
                near, far = [], []
                for a, b in zip(left, left[1:] + left[:1]):
                    (near if a[2] <= edge else far).append(a)
                    if (a[2] <= edge) != (b[2] <= edge):
                        t = (edge - a[2]) / (b[2] - a[2])
                        middle = (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, edge)
                        near.append(middle)
                        far.append(middle)
            left = far
            if len(near) < 3: continue
            start = len(p)
            p += [q[0] for q in near]
            w += [q[1] for q in near]
            inside = (sum(q[2] for q in near) / len(near)) % 1.0 < 0.13
            for k in range(1, len(near) - 1):
                out.append((start, start + k, start + k + 1))
                tones.append(np.array(base) + (T.chalk - np.array(base)) * 0.6 if inside else np.array(base, dtype=float))
    return np.array(p), np.array(w), np.array(out), np.array(tones)


for name, (slot, make) in makers.items():
    base = T.tints[name]
    table, mesh = T.table(**{slot: base}), make()
    for kind, pose in (('icone', 'varal'), ('chao', 'deitada')):
        posed = space['pose'](mesh, pose)
        colors, _ = F.colors_of(posed, table)
        p, n, tris, colors = bands(posed, colors, base)
        if kind == 'icone':
            tris = np.concatenate([tris, tris[:, ::-1] + len(p)])
            colors = np.concatenate([colors, colors * 0.55])
            p = np.concatenate([p, p - n * 0.0012])
        if kind == 'chao':
            tris = np.concatenate([tris, tris[:, ::-1] + len(p)])
            colors = np.concatenate([colors, np.tile(np.array(base) * 0.5, (len(colors), 1))])
            p = np.concatenate([p, p * np.array([0.98, 1, 0.98])])
        middle = (p.max(0) + p.min(0)) / 2
        if kind == 'icone': q = (p - middle) * np.array([-1, 1, -1])
        else:
            q = (p - middle) * 0.5
            q = np.stack([-q[:, 0], q[:, 2] * 0.45, q[:, 1]], 1)
            q[:, 1] -= q[:, 1].min() - 0.004
        space['save'](folder, name, kind, q, tris, colors)
    print(name, len(tris))
