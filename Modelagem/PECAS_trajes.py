import sys
from PECAS_trajes_kit import *
from PECAS_trajes_camisas import tops
from PECAS_trajes_jaquetas import jackets
from PECAS_trajes_baixo import bottoms, shoes
from TRAJE_exporta import pack

target = os.path.join(root, 'Assets/Ilhado/Modelos/COSM/pecas_trajepecas.bytes')
table_path = os.path.join(root, 'Assets/Ilhado/Scripts/Core/CosmeticTintsTRAJEPECAS.cs')
part_groups = dict(top=50, topSnug=51, jacket=52, pants=53, pantsSnug=54, shoes=55, right=47, left=48)
limits = dict(top=3500, topSnug=3500, jacket=3500, pants=3000, pantsSnug=3000, shoes=2400, right=600, left=600)
jacket_view = 100
colors = [('Top', tops), ('Jacket', jackets), ('Pants', bottoms), ('Shoes', shoes)]


def sleeves(make, slot, lift):
    t = make(True) if make.__name__ in ('kimono', 'breastplate') else make()
    return [sleeve(t, side, slot, lift) for side in (1, -1)]


def build_all():
    out = []
    for n, (make, _, lift) in tops.items():
        out += [('top', n, make().finish()), ('topSnug', n, make(True).finish())]
        out += [(k, n, mesh) for k, mesh in zip(('right', 'left'), sleeves(make, 'shirtDark' if n == 6 else 'shirt', lift))]
    for n, (make, _, lift) in jackets.items():
        out.append(('jacket', n, make().finish()))
        out += [(k, jacket_view + n, mesh) for k, mesh in zip(('right', 'left'), sleeves(make, 'jacketDark' if n == 4 else 'jacket', lift))]
    for n, (make, _) in bottoms.items(): out += [('pants', n, make().finish()), ('pantsSnug', n, make(True).finish())]
    for n, (make, _) in shoes.items(): out.append(('shoes', n, make().finish()))
    return out


def write_table():
    lines = ['using UnityEngine;', '', 'namespace Ilhado', '{', '    public static class CosmeticTintsTRAJEPECAS', '    {', '        public static readonly (CosmeticSlot slot, int variant, Color32 color)[] list =', '        {']
    lines += ['            (CosmeticSlot.%s, %d, new Color32(%d, %d, %d, 255)),' % (slot, n, *entry[1]) for slot, table_ in colors for n, entry in table_.items()]
    lines[-1] = lines[-1][:-1]
    open(table_path, 'w', encoding='utf8', newline='\n').write('\n'.join(lines + ['        };', '    }', '}', '']))
    print('TABELA', table_path, len(lines) - 8)


def check(made):
    known = {name for names in tint_names.values() for name in names}
    for kind, n, mesh in made:
        amount, low, size = len(mesh['t']), mesh['p'].min(0), np.abs(mesh['p']).max()
        used = np.count_nonzero(mesh['w'] > 0, 1).max()
        notes = ['TRIANGULOS'] if amount > limits[kind] else []
        if len(mesh['p']) > 65535 or size > 2.7: notes.append('TAMANHO')
        if used > 4 or not np.isfinite(mesh['p']).all() or not np.isfinite(mesh['n']).all(): notes.append('PESOS')
        if any(s not in slot_names for s in mesh['s']): notes.append('TOM')
        tinted = sum(s in known for s in mesh['s']) / amount
        print('%-10s %3d %5d tri  tingido %2d%%  pe %.3f %s' % (kind, n, amount, tinted * 100, low[1], ' '.join(notes)))


def view_sheet(made):
    cells = []
    for number, (table_, kind) in [(n, (tops, 'top')) for n in tops] + [(jacket_view + n, (jackets, 'jacket')) for n in jackets]:
        items = []
        for side, name, group in ((1, 'ViewArmRight', 'right'), (-1, 'ViewArmLeft', 'left')):
            arm, shift = library[name, 0], np.array((side * 0.13, 0, 0))
            items.append(dict(p=arm['p'] + shift, n=arm['n'], w=arm['w'], t=arm['t'], c=np.tile(np.array(skin_tone, float), (len(arm['t']), 1))))
            mesh = next(m for k, v, m in made if k == group and v == number)
            items.append(dict(painted(mesh, kind, table_[number % 100][1]), p=mesh['p'] + shift))
        cells.append((items, dict(yaw=158, pitch=34, center=(0, -0.05, -0.16), span=0.44, size=(360, 290), floor=False)))
    sheet(os.path.join(root, 'shots/mangas.png'), shoot_all(cells, 6), 5)


if __name__ == '__main__':
    made = build_all()
    check(made)
    pack(target, [(part_groups[kind], n, mesh) for kind, n, mesh in made])
    write_table()
    if 'mangas' in sys.argv: view_sheet(made)
