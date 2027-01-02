from MAR_retrato import *

cena = [('baleia_jubarte', 'nadar', 4, (48, 6)), ('tubarao_tigre', 'atacar', 14, (38, -6)), ('orca', 'nadar', 8, (50, 8)), ('golfinho', 'saltar', 18, (60, 6)), ('tubarao_martelo', 'nadar', 10, (40, 14)), ('narval', 'nadar', 6, (52, 10)), ('jamanta', 'nadar', 12, (38, 28)), ('arraia', 'nadar', 8, (35, 35)), ('tartaruga_marinha', 'nadar', 4, (48, 20)), ('polvo', 'nadar', 10, (40, 22)), ('agua_viva', 'nadar', 10, (30, 6)), ('peixe_boi', 'comer', 12, (42, 8)), ('enguia_lume', 'atacar', 13, (48, 10))]
for name, clip, frame, (yaw, pitch) in cena:
    if len(sys.argv) > 1 and '--' in sys.argv and sys.argv[sys.argv.index('--') + 1:] and sys.argv[sys.argv.index('--') + 1] != '-foto' and name not in sys.argv: continue
    limpa()
    made = posa(abre(name), clip, frame)
    view = gira(0, pitch) @ gira(yaw)
    points = np.concatenate([p for _, p, *_ in made])
    q = np.stack([-points[:, 0], -points[:, 2], points[:, 1]], 1) @ view.T
    low, high = q.min(0), q.max(0)
    mid = (low + high) / 2
    poe(name, made, view, (-mid[0], -mid[1], -mid[2]))
    size = max((high[0] - low[0]) / 1.5, high[2] - low[2])
    deep = high[1] - mid[1]
    luz('SUN', 3.6, (28, 10, 20), (0.85, 0.97, 1))
    luz('SUN', 0.8, (110, 0, -50), (0.4, 0.75, 1))
    dark = name == 'enguia_lume'
    bate(os.path.join(shots, 'c_' + name + '.png'), (960, 640), (0, 0, 0), eye=(0, -(size * 2.6 + deep), size * 0.05), lens=80, back=(0.02, 0.05, 0.07) if dark else (0.06, 0.24, 0.34), power=0.9)
print('CARTAZ')
