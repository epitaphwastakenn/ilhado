import sys
import bpy
import CABECA_kit as K
import CABECA_lista as L

args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
photos = 'fotos' in args
K.reset()
wanted = [a for a in args if a != 'fotos']
for name in wanted[0].split(',') if wanted else list(L.items):
    item = L.items[name]
    K.tint(*item['cor'])
    K.Mold.ground = False
    worn = K.record('ROUPA/' + name + '_vestida', K.worn_entries(item['forma']()))
    K.Mold.ground = True
    rest = lambda: K.settle(item['forma'](), item['escala'], 0 if item['grupo'] == 'Backpack' else 180)
    icon = K.loose_entry(rest())
    K.clear()
    K.Mold.light = True
    low = K.slim(rest(), L.budget(name), 0.007 if 'bandana' in name else 0.016)
    K.Mold.light = False
    loose = K.record('ROUPA/' + name, [K.slim_entry(low), ('icone',) + icon[1:]])
    if photos: K.shoot('%s/shots/blender/b_%s' % (K.root, name), ((150, 24), (30, 20)), (0, 0.13 if item['grupo'] != 'Backpack' else 0.27, 0), 0.5 if item['grupo'] != 'Backpack' else 0.75, size=300)
    print('SAIU', name, worn, loose - len(icon[4]) // 3)
