import sys, time
import CORPO_foto as F
import CORPO_padroes as P
from ARMADURA_kit import *
import ARMADURA_cavaleiro as A
import ARMADURA_nadir as N

under, cape = 64, 192
G = K.groups.index
sets = {'cavaleiro': (A, {'shirt': (92, 101, 118), 'pants': (52, 46, 48)}, 12, 6, 9), 'nadir': (N, {'shirt': (42, 44, 58), 'pants': (34, 35, 46)}, 13, 7, 10)}


def garments(names=None):
    out = {}
    for name, (m, tints, hat, vest, pants) in sets.items():
        if names and name not in names: continue
        shirt = m.cota if m is A else m.manto
        out[G('Hat'), hat] = m.elmo()
        out[G('Shirt'), hat] = shirt(False)
        out[G('Shirt'), hat + under] = shirt(True)
        if m is N: out[G('Shirt'), hat + cape] = m.capa()
        out[G('Vest'), vest] = m.peitoral() if m is A else m.couraca()
        out[G('Pants'), pants] = m.grevas(False)
        out[G('Pants'), pants + under] = m.grevas(True)
        out[49, pants] = m.escarpes() if m is A else m.garras()
        right = m.punho()
        out[G('ViewCuffRight'), hat] = right.mesh(40 if m is A else 26)
        out[G('ViewCuffLeft'), hat] = K.Cloth().append(right, True).mesh(40 if m is A else 26)
    return out


def paint(base):
    base = np.array(base, dtype=float)

    def tone(u, v):
        out = np.tile(base, (len(u), 1))
        for g, (x, y, w, h, lo, hi) in K.regions.items():
            if g > 5: continue
            m = (u >= x) & (u < x + w) & (v >= y) & (v < y + h)
            if m.any(): out[m] = P.mail(((u[m] - x - 4) / (w - 8) - 0.5) * K.girths[g], (v[m] - y - 4) / (h - 8) * (hi - lo) + lo, base)
        return out
    return tone


def shots(built, names, views, path, size=(400, 640), span=1.98, columns=6, center=(0, 1.1, 0), pick=None):
    cells = []
    for name in names:
        m, tints, hat, vest, pants = sets[name]
        colors = table(**tints)
        for yaw, pose, extra in views:
            keys = [(G('Shirt'), hat + under), (G('Pants'), pants + under), (49, pants), (G('Vest'), vest), (G('Hat'), hat)]
            if m is N and not extra: keys.append((G('Shirt'), hat + cape))
            photo = F.Photo(*size, yaw=yaw, pitch=8, center=center, span=span)
            F.scene(photo, colors, [built[k] for k in keys if not pick or k[0] in pick], pose, extra, paint(tints['shirt']) if m is A else None, head=False)
            cells.append(photo.image())
    F.sheet(cells, columns, path)


if __name__ == '__main__':
    start = time.time()
    names = [a for a in sys.argv[1:] if not a.startswith('-')] or list(sets)
    built = garments(names)
    for key, mesh in built.items(): print(K.groups[key[0]] if key[0] < 47 else 'Shoes', key[1], len(mesh.p), 'vert', len(mesh.tris), 'tri', mesh.p.min(0).round(2), mesh.p.max(0).round(2))
    if len(names) == 2:
        folder = os.path.join(K.root, 'Assets/Ilhado/Modelos/CORPO')
        print('KB', K.write_library(os.path.join(folder, 'roupas_cavaleiro.bytes'), b'', {k: K.pack(m) for k, m in built.items()}) // 1024)
    print('tempo', round(time.time() - start, 1))
    if '-foto' in sys.argv:
        shots(built, names, [(180, None, ()), (145, None, ()), (90, None, ()), (0, None, ()), (150, 'correndo', ()), (150, 'agachado', ())], os.path.join(K.root, 'Logs/arm_%s.png' % '_'.join(names)), span=2.45, center=(0, 1.13, 0), size=(440, 640))
        shots(built, names, [(28, None, ())], os.path.join(K.root, 'Logs/arm_perto.png'), span=2.3, center=(0, 1.16, 0), size=(900, 1000), columns=2)
