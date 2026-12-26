import os
import struct
import sys
import bpy
os.environ.setdefault('ILHADO_PARTES', os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'Logs', 'CharacterParts.bytes'))
import ilhado_blender
ilhado_blender.glowing.clear()
from ilhado_blender import reset
import COSM_chapeus_fotos as F
import MASCARA_manequim as M
import COSM_chapeus2 as C
M.groups += ['Extra%d' % k for k in range(len(M.groups), 80)]

cast = {11: dict(hair=0, tone=0, skin=0), 12: dict(hair=9, tone=6, skin=4), 13: dict(hair=17, tone=1, skin=1), 14: dict(hair=28, tone=3, skin=0), 15: dict(hair=23, tone=1, skin=3), 16: dict(hair=35, tone=1, skin=4), 17: dict(hair=3, tone=1, skin=2), 18: dict(hair=16, tone=2, skin=0), 19: dict(hair=8, tone=0, skin=3), 20: dict(hair=20, tone=3, skin=2)}


def sheets(hats, name='folha'):
    numbers = sorted(hats)
    for start in range(0, len(numbers), 2):
        copies = []
        pair = numbers[start:start + 2]
        for row, number in enumerate(pair):
            group = F.head(rule=C.hidden[number], shirt=0, **cast[number]) + [hats[number]]
            hats[number].hide_render = False
            copies += F.stage(group, [(x, 0, -row * 1.3) for x in (-1.5, -0.5, 0.5, 1.5)], (0, -35, -90, 180))
            F.hide(group)
        F.shoot('chapeus2/%s_%s.png' % (name, '_'.join(str(n) for n in pair)), (0, 0, 1.9 - 0.65 * (len(pair) - 1)), 4.1, (2000, 634 * len(pair)), 7)
        F.drop(copies)


def showcase(hats):
    copies = []
    for number, hat in hats.items():
        group = F.head(rule=C.hidden[number], shirt=0, **cast[number]) + [hat]
        column, row = (number - 11) % 5, (number - 11) // 5
        copies += F.stage(group, [((column - 2) * 1.12, 0, -row * 1.36)], [-24])
        F.hide(group)
    F.shoot('chapeus2/vitrine.png', (0, 0, 1.225), 5.6, (2400, 1290), 6)
    F.drop(copies)


def fitting(hats, looks, name):
    for number, hat in hats.items():
        copies = []
        for k, look in enumerate(looks):
            group = F.head(rule=C.hidden[number], **look) + [hat]
            copies += F.stage(group, [((k % 7 - 3) * 1.0, 0, -(k // 7) * 1.12)], [-32 if k % 2 else 28])
            F.hide(group)
        rows = (len(looks) + 6) // 7
        F.shoot('chapeus2/%s_%02d.png' % (name, number), (0, 0, 1.84 - 0.56 * (rows - 1)), 7.1, (2400, 372 * rows), 6)
        F.drop(copies)


def piece(name):
    data = open(os.path.join(M.root, 'Assets/Ilhado/Modelos/COSM', name + '.bytes'), 'rb').read()
    at = 12

    def text():
        nonlocal at
        size = struct.unpack_from('<i', data, at)[0]
        at += 4 + size
        return data[at - size:at].decode('utf8')

    text(), text()
    pivot = struct.unpack_from('<3f', data, at)
    vertices, corners, tones, _ = struct.unpack_from('<4i', data, at + 12)
    at += 28
    names = [text() for _ in range(tones)]
    points, slots = [], []
    for i in range(vertices):
        x, y, z, _, _, _, k = struct.unpack_from('<6fi', data, at + i * 28)
        points.append((-x - pivot[0], -z - pivot[2], y + pivot[1]))
        slots.append(k)
    order = struct.unpack_from('<%di' % corners, data, at + vertices * 28)
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(points, [], [order[i:i + 3] for i in range(0, corners, 3)])
    for tone in names: mesh.materials.append(ilhado_blender.swatch(tone))
    for polygon in mesh.polygons: polygon.material_index = slots[polygon.vertices[0]]
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def backs(hats):
    ready = {k: piece('costas_%02d' % k) for k in range(1, 11)}
    F.hide(ready.values())
    copies = []
    for number, hat in hats.items():
        back = ready[(number * 3) % 10 + 1]
        back.hide_render = False
        group = F.head(rule=C.hidden[number], hair=0 if number % 2 else 3, tone=number % 7) + [hat, back]
        column, row = (number - 11) % 5, (number - 11) // 5
        copies += F.stage(group, [((column * 2 - 4.5) * 1.0, 0, -row * 1.7), ((column * 2 - 3.5) * 1.0, 0, -row * 1.7)], [-90, 150])
        F.hide(group)
    F.shoot('chapeus2/costas.png', (0, 0, 0.85), 10.2, (2500, 860), 6)
    F.drop(copies)


def nape(hats):
    for number, hat in hats.items():
        low = [v.co for v in hat.data.vertices if v.co.z < 1.5]
        points = [v.co for v in hat.data.vertices]
        print('NUCA', number, 'ok' if not [p for p in low if p.y > 0.22] else 'INVADE', 'abaixo de 1,5:', len(low), 'fundo %.3f' % max(p.y for p in points), 'base %.3f' % min(p.z for p in points), 'topo %.3f' % max(p.z for p in points), 'lado %.3f' % max(abs(p.x) for p in points))


gear = [dict(hair=0, mask=1, skin=0), dict(hair=5, tone=1, mask=1, skin=1), dict(hair=0, ears=5, skin=4), dict(hair=0, ears=3, glasses=1, skin=2), dict(hair=9, tone=2, glasses=2, mask=0), dict(hair=0, mask=7), dict(hair=0, mask=8, beard=12, ears=2)]
volume = [dict(hair=k, tone=k % 7, skin=k % 5) for k in (3, 5, 11, 14, 17, 20, 28, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 13, 12, 26, 10)]

if __name__ == '__main__':
    reset()
    words = sys.argv[sys.argv.index('--') + 1:]
    numbers = [int(w) for w in words if w.isdigit()] or list(range(11, 21))
    hats = {number: C.build(number) for number in numbers}
    F.hide(hats.values())
    if 'folhas' in words: sheets(hats)
    if 'encaixe' in words: fitting(hats, gear, 'encaixe')
    if 'volume' in words: fitting(hats, volume, 'volume')
    if 'vitrine' in words: showcase(hats)
    if 'costas' in words: nape(hats), backs(hats)
