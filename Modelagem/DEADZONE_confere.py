import struct, sys
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from ilhado_blender import root


def load(name):
    data = open(root + '/Assets/Ilhado/Modelos/' + name + '.bytes', 'rb').read()
    at = [12]

    def take(kind, count):
        out = np.frombuffer(data, kind, count, at[0])
        at[0] += out.nbytes
        return out

    def text():
        size = int(take('<i4', 1)[0])
        at[0] += size
        return data[at[0] - size:at[0]].decode('utf8')

    parts = []
    for _ in range(struct.unpack_from('<i', data, 8)[0]):
        label, parent = text(), text()
        pivot = take('<f4', 3)
        points, corners, colors, bones = (int(v) for v in take('<i4', 4))
        tones = [text() for _ in range(colors)]
        names = [text() for _ in range(bones)]
        table = take(np.dtype([('p', '<f4', 3), ('n', '<f4', 3), ('c', '<i4')]), points)
        faces = take('<i4', corners).reshape(-1, 3)
        skin = take(np.dtype([('b', '<i4', 4), ('w', '<f4', 4)]), points) if bones else None
        if corners: parts.append((label, table['p'].astype(float) + pivot, table['n'].astype(float), np.array(tones)[table['c']], faces, names, skin))
    return parts


def pieces(points, faces):
    _, ids = np.unique(np.round(points, 5), axis=0, return_inverse=True)
    ids = ids.reshape(-1)
    owner = np.arange(ids.max() + 1)

    def find(i):
        while owner[i] != i:
            owner[i] = owner[owner[i]]
            i = owner[i]
        return i

    for a, b, c in ids[faces]:
        x, y, z = find(a), find(b), find(c)
        owner[y] = x
        owner[find(z)] = x
    group = np.array([find(ids[f[0]]) for f in faces])
    return [np.nonzero(group == g)[0] for g in np.unique(group)], ids


def polygons(points, faces):
    return BVHTree.FromPolygons([Vector(p) for p in points], [tuple(int(i) for i in f) for f in faces])


def check(name):
    bad = 0
    parts = load(name)
    bodies = [p for p in parts if p[0].split(';')[0] in ('corpo', 'cabeca')]
    for label, points, normals, tones, faces, names, skin in bodies:
        shine = [p for p in parts if p[0].split(';')[0] == {'corpo': 'brilho', 'cabeca': 'olhos'}[label.split(';')[0]] and p[0].split(';')[1] == label.split(';')[1]]
        side = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
        size = np.linalg.norm(side, axis=1)
        facing = np.sum(side * normals[faces].sum(axis=1), axis=1)
        turned = facing < 0
        groups, ids = pieces(points, faces)
        mixed = [g for g in groups if 0.02 < turned[g][size[g] > 1e-8].mean() < 0.98] if len(groups) else []
        zero = int((np.abs(np.linalg.norm(normals, axis=1) - 1) > 0.05).sum())
        loose = []
        for g in groups:
            rest = np.setdiff1d(np.arange(len(faces)), g)
            if len(rest) == 0: continue
            tree = polygons(points, faces[rest])
            if tree.overlap(polygons(points, faces[g])): continue
            spots = points[np.unique(faces[g])]
            gap = min(tree.find_nearest(Vector(p))[3] or 0 for p in spots)
            if gap > 0.006: loose.append((round(gap, 3), tones[faces[g][0][0]], len(g), np.round(spots.mean(axis=0), 2).tolist()))
        for other in shine:
            tree = polygons(points, faces)
            for g in pieces(other[1], other[4])[0]:
                if tree.overlap(polygons(other[1], other[4][g])): continue
                spots = other[1][np.unique(other[4][g])]
                gap = min(tree.find_nearest(Vector(p))[3] or 0 for p in spots)
                if gap > 0.006: loose.append((round(gap, 3), 'brilho', len(g), np.round(spots.mean(axis=0), 2).tolist()))
        flat = 0
        open_ = 0
        for g in groups:
            table = {}
            for f in ids[faces[g]]:
                for i in range(3):
                    key = tuple(sorted((int(f[i]), int(f[(i + 1) % 3]))))
                    if key[0] != key[1]: table[key] = table.get(key, 0) + 1
            single = sum(v == 1 for v in table.values())
            if single > 2 and single > len(table) * 0.02: open_ += 1
        print('%-9s %-26s %6d triangulos  %3d pecas  soltas %d  abertas %d  avesso misturado %d  normal ruim %d' % (name.split('/')[1], label, len(faces), len(groups), len(loose), open_, len(mixed), zero))
        for item in loose: print('      SOLTA', *item)
        bad += len(loose) + zero
    return bad


if __name__ == '__main__':
    names = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
    print('achados', sum(check(name) for name in names or ['DEADZONE/zumbi', 'DEADZONE/corredor', 'DEADZONE/inchado', 'DEADZONE/brutal']))
