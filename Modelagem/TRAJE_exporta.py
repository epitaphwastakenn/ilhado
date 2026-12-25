import sys
from TRAJE_foto import *
from TRAJE_manga import sleeve, view_elbow, view_wrist
import TRAJE_trajes as todos

target = os.path.join(root, 'Assets/Ilhado/Modelos/COSM/trajes.bytes')
outfit_group, right_group, left_group = 44, 47, 48


view_dir = lambda side: view_elbow * (side, 1, 1)
view_wrist_of = lambda side: view_wrist * (side, 1, 1)


def pack(path, sets):
    names = sorted({s for _, _, mesh in sets for s in mesh['s']})
    out = bytearray(b'ITRJ' + struct.pack('<i', len(names)))
    for name in names: out += text(name)
    out += struct.pack('<i', len(sets))
    layout = np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('s', 'u1'), ('b', 'u1', 4), ('w', 'u1', 4)])
    for kind, variant, mesh in sets:
        n = len(mesh['p'])
        rows = np.zeros(n, layout)
        rows['p'], rows['n'] = np.round(mesh['p'] * 12000), np.round(mesh['n'] * 127)
        for t, s in zip(mesh['t'], mesh['s']): rows['s'][t] = names.index(s)
        top = np.argsort(-mesh['w'], 1)[:, :4]
        amount = np.take_along_axis(mesh['w'], top, 1)
        rows['b'], rows['w'] = np.where(amount > 0, top, 0), np.round(amount * 255)
        out += struct.pack('<BBii', kind, variant, n, mesh['t'].size) + rows.tobytes() + mesh['t'].astype('<u2').tobytes()
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, 'wb').write(bytes(out))
    print('EXPORTADO', path, len(out) // 1024, 'KB')


def build_all():
    sets = []
    for index in range(1, 11):
        make, _, _, slot, lift = todos.trajes[index]
        t = make()
        mesh = t.finish()
        sets.append((0, index, mesh))
        arms = make(True) if make.__name__ == 'kimono' else t
        views = [sleeve(arms, side, slot, lift) for side in (1, -1)]
        sets += [(1, index, views[0]), (2, index, views[1])]
        print(index, make.__name__, len(mesh['t']), 'tri, mangas', [len(v['t']) for v in views])
    return sets


if __name__ == '__main__':
    sets = build_all()
    pack(target, sets)
    patch_library(os.path.join(root, 'Logs/parts_trajes.bytes'), [((outfit_group, right_group, left_group)[kind], variant, mesh) for kind, variant, mesh in sets])
    cells = []
    for index in range(1, 11):
        items = []
        for side, name, kind in ((1, 'ViewArmRight', 1), (-1, 'ViewArmLeft', 2)):
            arm = library[name, 0]
            glove, slot = todos.trajes[index][2], todos.trajes[index][3]
            m = np.array((side, 1, 1))
            colors = []
            for t in arm['t']:
                along = (arm['p'][t].mean(0) - view_wrist_of(side)) @ (view_dir(side)) / 0.514
                colors.append(tone(slot) if along > 0.03 else tone(glove) if glove else skin_tone)
            shift = np.array((side * 0.13, 0, 0))
            items.append(dict(p=arm['p'] + shift, n=arm['n'], w=arm['w'], t=arm['t'], c=np.array(colors, float)))
            view = next(mesh for k, v, mesh in sets if k == kind and v == index)
            items.append(dict(dressed(view), p=view['p'] + shift))
        cells.append((items, dict(yaw=158, pitch=34, center=(0, -0.05, -0.16), span=0.44, size=(420, 330), floor=False)))
    sheet('shots/mangas.png', shoot_all(cells, 5), 5)
