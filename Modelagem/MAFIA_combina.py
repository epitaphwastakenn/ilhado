import os
import numpy as np
import MAFIA_pecas as T, MAFIA_ver as W, CORPO_kit as K, CORPO_foto as F
from CORPO_kit import lerp

arm = {6, 7, 8, 9, 10, 11, 18, 19} | set(range(22, 32))
_, main = K.read_library()


def load(path):
    data = open(os.path.join(K.root, 'Assets/Ilhado/Modelos/CORPO', path), 'rb').read()
    import struct
    kind = np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('uv', '<u2', 2), ('b', 'u1', 4), ('w', 'u1', 4)])
    out = {}
    for i in range(struct.unpack_from('<i', data)[0]):
        g, v, n, m, at = struct.unpack_from('<BBiii', data, 4 + i * 14)
        out[g, v] = (np.frombuffer(data, kind, n, at), np.frombuffer(data, '<u2', m, at + n * 21))
    return out


lib = {**main, **load('roupas_trajes.bytes'), **load('roupas_mafia.bytes')}
for name in os.listdir(os.path.join(K.root, 'Assets/Ilhado/Modelos/CORPO')):
    if name.startswith('roupas') and name.endswith('.bytes') and 'mafia' not in name: lib = {**load(name), **lib}
get = lambda g, v: K.piece_mesh(lib[K.groups.index(g) if isinstance(g, str) else g, v])
on_arm = lambda w: sum(k for b, k in w.items() if b in arm) > 0.5


def squeeze(p, hem=0.43, girth=0.94):
    hold = min(1, max(0, (p[1] - hem + 0.09) / 0.1))
    reach = ((abs(p[0]) / (0.25 * girth)) ** 2.7 + (abs(p[2]) / (0.168 * girth)) ** 2.7) ** (1 / 2.7)
    if hold <= 0 or reach <= 1: return p
    k = lerp(1, 1 / reach, hold)
    return np.array([p[0] * k, p[1], p[2] * k])


def inv(a, b, v): return min(1, max(0, (v - a) / (b - a)))


def tighten(p, w):
    if p[1] < 0.72 or p[1] > 1.3 or p[2] > 0 and abs(p[0]) < 0.1 or on_arm(w): return p
    y = p[1]
    if y > 1.07:
        t = inv(1.07, 1.282, y)
        a, o, d = lerp(0.222, 0.252, t), lerp(0.016, 0.002, t), lerp(0.167, 0.147, t)
    else: a, o, d = lerp(0.234, 0.222, inv(0.93, 1, y)), lerp(0, 0.016, inv(0.86, 1.02, y)), lerp(0.16, 0.167, inv(0.92, 1.07, y))
    z = p[2] - o
    r = ((abs(p[0]) / (a + 0.012)) ** 2.7 + (abs(z) / (d + 0.012)) ** 2.7) ** (1 / 2.7)
    return p if r <= 1 else np.array([p[0] / r, y, o + z / r])


def under(mesh, shirt=True, keep=False):
    limit = 0.86 if keep else 0.0
    cut = np.array([shirt and mesh.p[i][1] > limit and on_arm(mesh.w[i]) for i in range(len(mesh.p))])
    p = np.array([squeeze(q) for q in mesh.p])
    if shirt: p = np.array([tighten(q, w) for q, w in zip(p, mesh.w)])
    return K.Mesh(p, mesh.n, mesh.uv, mesh.w, np.array([t for t in mesh.tris if not cut[t].all()]))


if __name__ == '__main__':
    coat = get('Vest', 18)
    table = T.table(shirt=(190, 60, 50), pants=(90, 140, 90), vest=T.coat)
    looks = [('inverno', 10, 0), ('moletom+kilt', 2, 8), ('poncho', 11, 4), ('manto', 22, 19), ('nadir', 13, 10), ('ladrao', 4, 6), ('xadrez', 5, 21), ('camiseta', 0, 21)]
    cells, labels = [], []
    for name, s, q in looks:
        pieces = [under(get('Shirt', s + 64)), under(get('Pants', q + 64 if (11, q + 64) in lib else q), False), coat]
        for pose, yaw in (('parado', 25), ('correndo', 215)):
            cells.append(W.look(pieces, pose, yaw, 6, (0, 0.9, 0), 1.75, table, 360))
            labels.append(name)
    shirt, low = get('Shirt', 24 + 64), get('Pants', 21 + 64)
    table2 = T.table(shirt=T.suit, pants=T.suit, vest=(110, 120, 70))
    for v in (0, 2, 4, 17):
        for yaw in (25, 205): cells.append(W.look([shirt, low, get('Vest', v)], 'parado', yaw, 6, (0, 0.95, 0), 1.5, table2, 360)); labels.append('colete %d' % v)
    view = T.table(shirt=T.suit, vest=T.coat)
    for kinds in ((24,), (24, 40)):
        for yaw, pitch in ((180, 35), (120, 15), (0, 30), (60, 10)):
            ph = F.Photo(360, 360, yaw, pitch, (0.03, -0.06, -0.13), 0.42)
            for g, n in [('ViewArmRight', 0)] + [('ViewCuffRight', k) for k in kinds]:
                m = get(g, n)
                colors, mapped = F.colors_of(m, view)
                ph.draw(m.p, m.n, m.tris, colors)
            cells.append(ph.image()); labels.append('primeira')
    F.sheet(cells, 8, W.out + 'combina.png', labels)
