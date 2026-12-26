from SILHUETA_foto import *


def surface(m, y, direction, x=None):
    p = m['p'][m['t']]
    lo, hi = p[:, :, 1].min(1), p[:, :, 1].max(1)
    p = p[(lo <= y) & (hi >= y)]
    best = np.nan
    for tri in p:
        cut = []
        for a, b in ((0, 1), (1, 2), (2, 0)):
            u, v = tri[a], tri[b]
            if (u[1] - y) * (v[1] - y) <= 0 and abs(u[1] - v[1]) > 1e-9: cut.append(u + (v - u) * (y - u[1]) / (v[1] - u[1]))
        for q in cut:
            if direction == 'lado' and abs(q[2]) < 0.05: best = np.nanmax((best, abs(q[0])))
            if direction == 'frente' and abs(abs(q[0]) - x) < 0.02: best = np.nanmax((best, q[2]))
            if direction == 'tras' and abs(abs(q[0]) - x) < 0.02: best = np.nanmax((best, -q[2]))
    return best


def main():
    heights = [1.0, 0.96, 0.92, 0.88, 0.84, 0.8, 0.77, 0.745, 0.72, 0.7, 0.66, 0.62, 0.57, 0.53, 0.47, 0.43]
    print('%-16s' % 'peca', *['%5.0f' % (h * 1000) for h in heights])
    keys = [('Body', 0), ('Underwear', 0), ('Underwear', 2), ('Underwear', 4)] + [('Pants', i) for i in range(9)] + [('Shirt', i) for i in (0, 5, 10, 11)] + [('CosmeticOutfit', i) for i in range(1, 11)]
    for side, x in (('lado', 0), ('frente', 0.0), ('frente', 0.13), ('tras', 0.11)):
        print(side, x)
        for k in keys:
            if k not in library: continue
            m = dict(library[k])
            arms = m['w'][:, groups_of['armL'] + groups_of['armR'] + [3, 4, 5]].sum(1)
            t = m['t'][(arms[m['t']] < 0.3).all(1)]
            m['t'] = t
            print('%-16s' % (k[0] + str(k[1])), *['%5.0f' % (surface(m, h, side, x) * 1000) for h in heights])


if __name__ == '__main__': main()
