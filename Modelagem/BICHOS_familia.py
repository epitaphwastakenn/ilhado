from BICHOS_fera import *
import runpy

nomes = ('lobo_mutante', 'alce_mutante', 'urso_mutante', 'liquidador')
feras = {n: esculpido(n) for n in nomes}
grupo = runpy.run_path(os.path.join(root, 'Modelagem', 'BICHOS_corvos_mutantes.py'), run_name='escultura')


def linha(path, mood, lamps=()):
    groups = []
    for name, x, z, yaw in (('urso_mutante', -2.9, -0.9, 24), ('alce_mutante', 1.0, -1.1, -20), ('lobo_mutante', -0.7, 1.0, 14), ('liquidador', 3.1, 0.3, -18)): groups.append(feras[name].posed(Pose(), (x, 0, z), yaw))
    pose, places = grupo['bando'](True, 3, 0.9, (0, 2.5, 0))
    places = {n: q + vec(4.2, 0, -0.6) for n, q in places.items()}
    groups.append(grupo['solto'](grupo['f'], pose, places))
    groups.append([(l, p.moved(np.eye(3), (-1.2 + 0.25, 0, 2.0))) for l, p in person()] if mood == 'escala' else [])
    scene_shot(path, groups, (0.2, 1.7, 9.2), (0.35, 1.25, 0), 42, (1700, 860), 'estudio' if mood == 'escala' else mood, lamps)


linha(shots + 'familia_estudio.png', 'escala')
linha(shots + 'familia_zona.png', 'zona', [((0.0, 5.2, 3.6), (0, 0.6, 0.2), 900, (1, 0.95, 0.82)), ((-5.0, 3.4, -4.5), (0, 1.2, 0), 700, (0.35, 0.75, 1.0)), ((6.0, 3.0, -4.0), (1.5, 1.2, 0), 420, (0.35, 0.75, 1.0))])
