import os, sys, importlib
import bpy
import MASCARA_manequim as M
import CABECA_kit as K
import CABECA_lista as L

args = sys.argv[sys.argv.index('--') + 1:]
K.reset()
pieces = K.library()
wanted = args[0].split(',') if args and args[0] != 'todos' else list(L.items)
full = 'solto' in args
for name in wanted:
    item = L.items[name]
    K.tint(*item['cor'])
    K.clear()
    K.Mold.ground = False
    folder = os.path.join(K.root, 'shots/blender')
    if full:
        K.Mold.ground = True
        for mold in K.settle(item['forma'](), item['escala'], 0 if item['grupo'] == 'Backpack' else 180): mold.build()
        K.shoot(folder + '/s_' + name, ((25, 24), (150, 24), (210, 10)), (0, 0.13, 0) if item['grupo'] != 'Backpack' else (0, 0.24, 0), 0.5 if item['grupo'] != 'Backpack' else 0.75, size=360)
        continue
    K.dummy(pieces, **item['boneco'])
    molds = item['forma']()
    total = sum(len(f) - 2 for m in molds for f in m.faces)
    for mold in molds:
        if not mold.name.endswith('_colete'): mold.build()
    print('PECA', name, 'triangulos', total)
    if item['grupo'] == 'Backpack': K.shoot(folder + '/v_' + name, (150, 200, 270, 25), (0, 1.12, 0), 1.45, size=440)
    else: K.shoot(folder + '/v_' + name, (20, 90, 200, (-35, 26)), (0, item.get('altura', 1.64), 0), item.get('campo', 0.92), size=440)
