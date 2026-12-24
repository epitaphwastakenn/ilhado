from BICHOS_fera import *


def confere(name):
    f = esculpido(name)
    points, faces, labels = [], [], []
    start = 0
    for label, pile, bone in f.parts:
        points.append(pile.points)
        faces.append(pile.faces + start)
        labels += [label] * len(pile.faces)
        start += len(pile.points)
        flat = np.cross(pile.points[pile.faces[:, 1]] - pile.points[pile.faces[:, 0]], pile.points[pile.faces[:, 2]] - pile.points[pile.faces[:, 0]])
        size = np.linalg.norm(flat, axis=1)
        agree = np.sum(unit(flat) * unit(pile.normals.mean(axis=1)), axis=1)
        wrong = (agree < -0.2) & (size > 1e-7)
        if wrong.any(): print('  AVESSO', name, label, 'area %.6f' % (size[wrong].sum() / 2), 'cores', sorted(set(pile.colors[wrong])), 'centro', np.round(pile.points[pile.faces[wrong]].mean(axis=(0, 1)), 2))
        print(name, label, 'faces', len(pile.faces), 'avesso', int(np.sum((agree < -0.2) & (size > 1e-7))), 'sem peso', int(np.sum(sum(pile.skins.values()) < 0.98)))
    points, faces = np.concatenate(points), np.concatenate(faces)
    groups = pecas(points, faces)
    names, counts = np.unique(groups, return_counts=True)
    loose = 0
    for g, count in zip(names, counts):
        gap = folga(points, faces[groups == g], faces[groups != g])
        if gap > 0.012:
            loose += 1
            print('  SOLTA', name, labels[int(np.nonzero(groups == g)[0][0])], 'faces', count, 'folga %.3f' % gap, 'centro', np.round(points[np.unique(faces[groups == g])].mean(axis=0), 2))
    print(name, 'pecas', len(names), 'soltas', loose)


if __name__ == '__main__':
    for n in [a for a in sys.argv[sys.argv.index('--') + 1:]] or ('lobo_mutante', 'alce_mutante', 'corvos_mutantes', 'liquidador', 'urso_mutante'): confere(n)
