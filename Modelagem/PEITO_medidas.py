import os
os.environ.setdefault('ILHADO_PARTS', os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'Logs/CharacterParts.bytes'))
from TRAJE_corpo import *

cloth = load_library()


def raio(keys, start, way):
    start, way = np.asarray(start, float), unit(np.asarray(way, float))
    best = np.full(len(start), np.nan)
    side = unit(np.cross(way, (0.3, 0.5, 0.81)))
    up = np.cross(way, side)
    for key in keys:
        m = cloth[key]
        p = m['p']
        q = np.stack((p @ side, p @ up, p @ way), 1)[m['t']]
        s = np.stack((start @ side, start @ up, start @ way), 1)
        a, b, c = q[:, 0], q[:, 1], q[:, 2]
        area = (b[:, 0] - a[:, 0]) * (c[:, 1] - a[:, 1]) - (b[:, 1] - a[:, 1]) * (c[:, 0] - a[:, 0])
        good = np.abs(area) > 1e-12
        a, b, c, area = a[good], b[good], c[good], area[good]
        for i, o in enumerate(s):
            u = ((b[:, 0] - o[0]) * (c[:, 1] - o[1]) - (b[:, 1] - o[1]) * (c[:, 0] - o[0])) / area
            v = ((c[:, 0] - o[0]) * (a[:, 1] - o[1]) - (c[:, 1] - o[1]) * (a[:, 0] - o[0])) / area
            hit = (u >= -1e-6) & (v >= -1e-6) & (u + v <= 1 + 1e-6)
            if hit.any(): best[i] = np.nanmax((best[i], (u * a[:, 2] + v * b[:, 2] + (1 - u - v) * c[:, 2])[hit].max()))
    return best


if __name__ == '__main__':
    sets = {'camiseta': [('Shirt', 0), ('Body', 0)], 'jaqueta': [('Shirt', 1)], 'moletom': [('Shirt', 2)], 'inverno': [('Shirt', 10)], 'colete0': [('Vest', 0)], 'alca1': [('Straps', 1)]}
    ys, xs = [1.34, 1.32, 1.3, 1.28, 1.24, 1.2, 1.16, 1.12, 1.08, 1.04], [0, .03, .06, .09, .12, .15, .18, .21]
    for name, keys in sets.items():
        print('FRENTE', name, xs)
        for y in ys: print(y, np.round(raio(keys, [(x, y, 0) for x in xs], (0, 0, 1)), 3))
    for name, keys in sets.items():
        if name == 'camiseta': keys = keys[:1]
        print('TOPO', name, [.1, .12, .14, .16, .18, .2, .22])
        for z in (.12, .08, .04, 0, -.04, -.08, -.12, -.15): print(z, np.round(raio(keys, [(x, 1.2, z) for x in (.1, .12, .14, .16, .18, .2, .22)], (0, 1, 0)), 3))
    print('COSTAS')
    for name, keys in sets.items(): print(name, [np.round(-raio(keys, [(x, y, 0) for x in (0, .05, .1)], (0, 0, -1)), 3).tolist() for y in (1.4, 1.38, 1.36, 1.34, 1.3)])
