import os, sys
import numpy as np
import TRAJES_pecas as T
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
makers = {**{n: ('shirt', lambda m=m: m(False).mesh()) for n, m, _ in T.shirts.values()}, **{n: ('pants', lambda n=n: B.build(n)[0].mesh()) for n, _ in T.pants.values()}, **{n: ('vest', lambda m=m: m().mesh()) for n, m in T.vests.values()}}
for name, (slot, make) in makers.items():
    base = T.tints[name]
    table, mesh = T.table(**{slot: base}), make()
    for kind, pose in (('icone', 'varal'), ('chao', 'deitada')):
        posed = space['pose'](mesh, pose)
        colors, _ = F.colors_of(posed, table)
        p, tris, colors = posed.p, posed.tris, colors[posed.tris[:, 0]]
        if kind == 'icone':
            tris = np.concatenate([tris, tris[:, ::-1] + len(p)])
            colors = np.concatenate([colors, colors * 0.55])
            p = np.concatenate([p, p - posed.n * 0.0012])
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
