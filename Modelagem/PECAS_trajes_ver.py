import sys, pickle
from PECAS_trajes_kit import *

shots = os.path.join(root, 'shots')
others = {'top': [(74, 120, 196), (214, 90, 120), (190, 60, 60), (120, 40, 48), (150, 96, 160), (206, 120, 48), (196, 160, 84), (58, 62, 84)], 'jacket': [(38, 104, 108), (120, 34, 44), (150, 34, 48), (178, 134, 60), (224, 120, 56)], 'pants': [(150, 104, 190), (118, 150, 190), (150, 44, 60), (30, 96, 104), (120, 34, 44), (92, 70, 58), (120, 34, 44), (190, 120, 50), (178, 134, 60), (62, 70, 92)], 'shoes': [(150, 104, 190), (240, 170, 190), (40, 40, 48), (150, 40, 50), (120, 34, 44), (110, 74, 50), (120, 70, 44), (178, 134, 60), (62, 70, 92)]}


def tables():
    from PECAS_trajes_camisas import tops
    out = {'top': tops}
    try:
        from PECAS_trajes_jaquetas import jackets
        out['jacket'] = jackets
    except ImportError: pass
    try:
        from PECAS_trajes_baixo import bottoms, shoes
        out['pants'], out['shoes'] = bottoms, shoes
    except ImportError: pass
    return out


front_files = {'CALCAS': 'calcas', 'JAQUETAS': 'jaquetas', 'CAMISAS': 'camisas'}
group_of = {'top': 50, 'jacket': 52, 'pants': 53, 'shoes': 55}


def read_front(front):
    base = os.path.join(os.path.dirname(root), front, 'Assets/Ilhado')
    data, at = open(os.path.join(base, 'Modelos/COSM/pecas_%s.bytes' % front_files[front]), 'rb').read(), 8
    names, out = [], {}
    for _ in range(struct.unpack_from('<i', data, 4)[0]):
        size = struct.unpack_from('<i', data, at)[0]
        names.append(data[at + 4:at + 4 + size].decode())
        at += 4 + size
    layout = np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('s', 'u1'), ('b', 'u1', 4), ('w', 'u1', 4)])
    total, at = struct.unpack_from('<i', data, at)[0], at + 4
    for _ in range(total):
        group, variant, points, indices = struct.unpack_from('<BBii', data, at)
        rows = np.frombuffer(data, layout, points, at + 10)
        tris = np.frombuffer(data, '<u2', indices, at + 10 + points * 18).reshape(-1, 3).astype(int)
        at += 10 + points * 18 + indices * 2
        weights = np.zeros((points, bone_count))
        for k in range(4): np.add.at(weights, (np.arange(points), rows['b'][:, k]), rows['w'][:, k] / 255.0)
        out[group, variant] = dict(p=rows['p'] / 12000.0, n=unit(rows['n'].astype(float)), w=weights / np.maximum(1e-6, weights.sum(1, keepdims=True)), t=tris, s=[names[k] for k in rows['s'][tris[:, 0]]])
    text_ = open(os.path.join(base, 'Scripts/Core/CosmeticTints%s.cs' % front), encoding='utf8').read()
    tints = {(slot.lower(), int(n)): tuple(map(int, rgb)) for slot, n, *rgb in re.findall(r'CosmeticSlot\.(\w+), (\d+), new Color32\((\d+), (\d+), (\d+)', text_)}
    return out, tints


fronts, made = {}, {}


def guest(kind, number, snug=False):
    front = 'CALCAS' if kind in ('pants', 'shoes') else 'JAQUETAS' if kind == 'jacket' else 'CAMISAS'
    if front not in fronts: fronts[front] = read_front(front)
    meshes, tints = fronts[front]
    return meshes[group_of[kind] + (1 if snug else 0), number], tints[kind, number]


def piece(kind, number, snug=False):
    key = kind, number, snug
    if key not in made:
        entry = tables()[kind][number]
        made[key] = (entry[0](True) if snug else entry[0]()).finish()
    return made[key]


def dress(wear, hair=1, colors=None, snug_top=None, snug_pants=None, glove=None):
    tight_top = snug_top if snug_top is not None else ('jacket' in wear or wear.get('pants') in (3, 4) and wear.get('top') != 3)
    tight_pants = snug_pants if snug_pants is not None else 'jacket' in wear
    out = person({}, hair, [('FootRight', 0), ('FootLeft', 0)] if 'shoes' not in wear else [], glove)
    for kind, number in wear.items():
        snug = tight_top if kind == 'top' else tight_pants if kind == 'pants' else False
        mesh, color = (piece(kind, number, snug), tables()[kind][number][1]) if number in tables()[kind] else guest(kind, number, snug)
        color = (colors or {}).get(kind) or color
        out.append(painted(mesh, kind, color))
    return out


views = ((0, 5), (38, 9), (90, 5), (180, 7))


def turnaround(name, wears, colors=None, size=(300, 440), hair=None, **more):
    jobs, table_ = [], []
    for k, wear in enumerate(wears):
        items = place(dress(wear, (22 if k % 2 else 1) if hair is None else hair, colors[k] if colors else None, **more))
        jobs += [(items, dict(yaw=y, pitch=p, size=size, span=2.0, center=(0, 0.93, 0))) for y, p in views]
    sheet(os.path.join(shots, name + '.png'), shoot_all(jobs, 8), 8)


pose_views = (('correndo', 60, 8, 1.95, (0, 0.9, 0)), ('agachado', 35, 8, 1.6, (0, 0.62, 0)), ('deitado', 60, 22, 2.0, (0, 0.2, -0.3)), ('sentado', 50, 10, 1.6, (0, 1.05, 0.15)), ('mirando', 25, 8, 1.7, (0, 1.0, 0)), ('bracos_altos', 20, 8, 1.95, (0, 1.0, 0)))


def poses(name, wears, size=(330, 330), **more):
    jobs = []
    for wear in wears:
        items = dress(wear, 1, **more)
        jobs += [(place(items, q), dict(yaw=y, pitch=p, size=size, span=s, center=c)) for q, y, p, s, c in pose_views]
    sheet(os.path.join(shots, name + '.png'), shoot_all(jobs, 6), 6)


def bodies(name, wears, size=(330, 600), yaw=30, **more):
    jobs = []
    for wear in wears:
        items = dress(wear, 1, **more)
        jobs += [(place(items, 'parado', k), dict(yaw=yaw, pitch=8, size=size, span=2.0, center=(0, 0.93, 0), scale=1)) for k in range(1, 7)]
    sheet(os.path.join(shots, name + '.png'), shoot_all(jobs, 6), 12)


def count(kind):
    for number, entry in tables()[kind].items():
        amounts = [len(piece(kind, number, s)['t']) for s in ((False, True) if kind in ('top', 'pants') else (False,))]
        print(kind, number, entry[0].__name__, amounts)


sets = [dict(top=1, pants=1, shoes=1), dict(top=2, pants=2, shoes=2), dict(top=3, pants=3, shoes=3), dict(jacket=1, pants=4, shoes=4), dict(top=4, pants=5, shoes=5), dict(top=5, jacket=2, pants=6, shoes=6), dict(jacket=3, pants=7, shoes=7), dict(top=6, pants=8, shoes=6), dict(top=7, jacket=4, pants=9, shoes=8), dict(top=8, jacket=5, pants=10, shoes=9)]
mixes = [dict(top=1, jacket=2, pants=7, shoes=9), dict(top=3, jacket=1, pants=5, shoes=4), dict(top=8, jacket=2, pants=9, shoes=5), dict(top=7, pants=3, shoes=7), dict(top=5, pants=4, shoes=6), dict(top=4, jacket=4, pants=2, shoes=2), dict(top=6, jacket=3, pants=1, shoes=3), dict(top=2, pants=10, shoes=5), dict(top=3, jacket=5, pants=6, shoes=8), dict(top=6, jacket=2, pants=8, shoes=1)]


def boots():
    jobs = []
    for pants in (11, 12, 13, 15, 16, 18):
        for shoe in (3, 5, 6, 7, 8, 9):
            items = place(dress(dict(pants=pants, shoes=shoe)), 'agachado' if len(sys.argv) > 2 else 'parado')
            jobs.append((items, dict(yaw=32, pitch=12, size=(330, 330), span=0.72, center=(0, 0.28, 0.02), scale=1)))
    sheet(os.path.join(shots, 'botas_calcas%s.png' % ('_agachado' if len(sys.argv) > 2 else '')), shoot_all(jobs, 6), 6)


def neighbours():
    wears = [dict(top=1, jacket=6, pants=11, shoes=12), dict(top=2, jacket=9, pants=12, shoes=1), dict(top=3, jacket=12, pants=3, shoes=3), dict(top=4, jacket=17, pants=5, shoes=6), dict(top=5, jacket=10, pants=16, shoes=6), dict(top=6, jacket=7, pants=8, shoes=14), dict(top=7, jacket=14, pants=18, shoes=8), dict(top=8, jacket=18, pants=10, shoes=9), dict(top=13, jacket=1, pants=13, shoes=4), dict(top=11, jacket=2, pants=11, shoes=6), dict(top=17, jacket=4, pants=9, shoes=8), dict(top=20, jacket=3, pants=14, shoes=7), dict(top=10, pants=3, shoes=11), dict(top=16, pants=4, shoes=4), dict(top=15, jacket=5, pants=12, shoes=9), dict(top=4, pants=17, shoes=5)]
    jobs = [(place(dress(w, snug_top=True if 'jacket' in w or w['pants'] in (3, 4, 17) and w['top'] != 3 else None)), dict(yaw=y, pitch=p, size=(300, 440), span=2.0, center=(0, 0.93, 0), scale=1)) for w in wears for y, p in ((28, 8), (180, 7))]
    sheet(os.path.join(shots, 'vizinhos.png'), shoot_all(jobs, 6), 8)


def seams():
    wears = [dict(top=n, jacket=j) for n, j in ((6, 3), (6, 1), (3, 1), (3, 5), (1, 3), (4, 4), (7, 2), (5, 1), (2, 5), (8, 3))]
    jobs = [(place(dress(w), 'parado', k), dict(yaw=y, pitch=12, size=(300, 300), span=0.8, center=(0, 1.12, 0), floor=False)) for w in wears for y, k in ((25, 0), (160, 0), (25, 4), (25, 6))]
    sheet(os.path.join(shots, 'costuras.png'), shoot_all(jobs, 6), 8)


def details():
    jobs = []
    coat, mail_ = dress(sets[5]), dress(sets[0])
    jobs += [(place(coat, 'deitado'), dict(yaw=y, pitch=p, size=(420, 420), span=0.95, center=(0, 0.35, 0.25), floor=False)) for y, p in ((60, 14), (0, 12), (140, 24))]
    jobs += [(place(mail_, 'bracos_altos'), dict(yaw=y, pitch=p, size=(420, 420), span=0.8, center=(0, 1.3, 0), floor=False)) for y, p in ((20, 4), (75, -10), (170, 0))]
    jobs += [(place(dress(sets[6]), 'bracos_altos'), dict(yaw=y, pitch=p, size=(420, 420), span=0.8, center=(0, 1.3, 0), floor=False)) for y, p in ((20, 4), (75, -10), (170, 0))]
    jobs += [(place(dress(sets[2]), q), dict(yaw=y, pitch=10, size=(420, 420), span=1.2, center=(0, c, 0), floor=False)) for q, y, c in (('agachado', 35, 0.6), ('sentado', 35, 0.9), ('correndo', 60, 0.7))]
    low = [(sets[3], 'bracos_altos', 0), (sets[1], 'parado', 20), (sets[5], 'parado', 20)]
    jobs += [(place(dress(w), q), dict(yaw=y, pitch=-28, size=(420, 420), span=1.1, center=(0, 0.95, 0), floor=False)) for w, q, y in low]
    sheet(os.path.join(shots, 'detalhes.png'), shoot_all(jobs, 8), 6)


def main():
    if sys.argv[1] == 'detalhes': return details()
    if sys.argv[1] == 'costuras': return seams()
    if sys.argv[1] == 'botas': return boots()
    if sys.argv[1] == 'vizinhos': return neighbours()
    if sys.argv[1] in ('conjuntos', 'misturas'):
        chosen = sets if sys.argv[1] == 'conjuntos' else mixes
        first, last = (int(x) for x in sys.argv[3].split('-'))
        name = '%s_%s_%d' % (sys.argv[1], sys.argv[2], first)
        chosen = chosen[first - 1:last]
        if sys.argv[2] == 'gira': return turnaround(name, chosen)
        return (poses if sys.argv[2] == 'poses' else bodies)(name, chosen)
    kind, mode = sys.argv[1], sys.argv[2]
    which = [int(x) for x in sys.argv[3].split(',')] if len(sys.argv) > 3 else list(tables()[kind])
    if mode == 'conta': return count(kind)
    if mode == 'gira':
        wears, colors = [], []
        for n in which:
            wears += [{kind: n}, {kind: n}]
            colors += [None, {kind: others[kind][n - 1]}]
        turnaround(kind + '_gira_' + '_'.join(map(str, which)), wears, colors)
    if mode == 'pe':
        jobs = []
        for n in which:
            for color in (None, others['shoes'][n - 1]):
                items = place(dress({'shoes': n}, 1, {'shoes': color} if color else None))
                jobs += [(items, dict(yaw=y, pitch=p, size=(280, 230), span=0.46, center=(0, 0.16, 0.04))) for y, p in ((0, 14), (40, 18), (90, 8), (180, 14))]
        sheet(os.path.join(shots, 'shoes_perto.png'), shoot_all(jobs, 6), 8)
    if mode == 'justa': turnaround(kind + '_justa_' + '_'.join(map(str, which)), [{kind: n} for n in which], None, snug_top=True, snug_pants=True)
    if mode == 'poses': poses(kind + '_poses_' + '_'.join(map(str, which)), [{kind: n} for n in which])
    if mode == 'corpos': bodies(kind + '_corpos_' + '_'.join(map(str, which)), [{kind: n} for n in which])


if __name__ == '__main__': main()
