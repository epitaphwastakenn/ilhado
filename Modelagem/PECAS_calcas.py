import sys
import PECAS_calcas_kit as kit
from PECAS_calcas_modelos import pants
from PECAS_calcas_pes import shoes

target = kit.os.path.join(kit.root, 'Assets/Ilhado/Modelos/COSM/pecas_calcas.bytes')
tintsPath = kit.os.path.join(kit.root, 'Assets/Ilhado/Scripts/Core/CosmeticTintsCALCAS.cs')
partsPath = kit.os.path.join(kit.root, 'Assets/Ilhado/Scripts/Player/CharacterModel.cs')


def groupNumbers():
    text = open(partsPath, encoding='utf8').read()
    names = kit.re.findall(r'\b([A-Z]\w*)\b', kit.re.search(r'enum CharacterPartGroup[^{]*\{(.*?)\}', text, kit.re.S).group(1))
    return {name: i for i, name in enumerate(names)}


def pack(path, sets):
    names = sorted({s for _, _, mesh in sets for s in mesh['s']})
    out = bytearray(b'ITRJ' + kit.struct.pack('<i', len(names)))
    for name in names: out += kit.text(name)
    out += kit.struct.pack('<i', len(sets))
    layout = kit.np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('s', 'u1'), ('b', 'u1', 4), ('w', 'u1', 4)])
    for group, variant, mesh in sets:
        n = len(mesh['p'])
        rows = kit.np.zeros(n, layout)
        rows['p'], rows['n'] = kit.np.round(mesh['p'] * 12000), kit.np.round(mesh['n'] * 127)
        for t, s in zip(mesh['t'], mesh['s']): rows['s'][t] = names.index(s)
        top = kit.np.argsort(-mesh['w'], 1)[:, :4]
        amount = kit.np.take_along_axis(mesh['w'], top, 1)
        rows['b'], rows['w'] = kit.np.where(amount > 0, top, 0), kit.np.round(amount * 255)
        out += kit.struct.pack('<BBii', group, variant, n, mesh['t'].size) + rows.tobytes() + mesh['t'].astype('<u2').tobytes()
    kit.os.makedirs(kit.os.path.dirname(path), exist_ok=True)
    open(path, 'wb').write(bytes(out))
    print('EXPORTADO', path, len(sets), 'malhas', len(out) // 1024, 'KB')


def writeTints():
    rows = [('Pants', index, color) for index, (_, color) in sorted(pants.items())] + [('Shoes', index, color) for index, (_, color) in sorted(shoes.items())]
    lines = ['using UnityEngine;', '', 'namespace Ilhado', '{', '    public static class CosmeticTintsCALCAS', '    {', '        public static readonly (CosmeticSlot slot, int variant, Color32 color)[] list =', '        {']
    lines += ['            (CosmeticSlot.%s, %d, new Color32(%d, %d, %d, 255))%s' % (slot, index, *color, ',' if i < len(rows) - 1 else '') for i, (slot, index, color) in enumerate(rows)]
    open(tintsPath, 'w', encoding='utf8', newline='\n').write('\n'.join(lines + ['        };', '    }', '}', '']))


def main():
    group = groupNumbers()
    sets = []
    for index, (make, _) in sorted(pants.items()):
        for name, snug in (('CosmeticPants', False), ('CosmeticPantsSnug', True)):
            mesh = make(snug).finish()
            sets.append((group[name], index, mesh))
            print(name, index, make.__name__, len(mesh['t']), 'tri', len(mesh['p']), 'pontos, y', round(mesh['p'][:, 1].min(), 3), 'a', round(mesh['p'][:, 1].max(), 3))
    for index, (make, _) in sorted(shoes.items()):
        mesh = make().finish()
        sets.append((group['CosmeticShoes'], index, mesh))
        print('CosmeticShoes', index, make.__name__, len(mesh['t']), 'tri', len(mesh['p']), 'pontos, y', round(mesh['p'][:, 1].min(), 3), 'a', round(mesh['p'][:, 1].max(), 3))
    pack(target, sets)
    writeTints()


if __name__ == '__main__': main()
