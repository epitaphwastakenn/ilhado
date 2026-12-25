import os, sys
import CABECA_kit as K
import CABECA_lista as L

args = sys.argv[sys.argv.index('--') + 1:]
K.reset()
pieces = K.library()
hairs = [int(h) for h in args[1].split(',')] if len(args) > 1 else list(range(1, 32))
folder = os.path.join(K.root, 'shots/blender/cabelos')
os.makedirs(folder, exist_ok=True)
for name in args[0].split(','):
    item = L.items[name]
    K.tint(*item['cor'])
    K.Mold.ground = False
    for hair in hairs:
        K.clear()
        look = dict(item['boneco'])
        if look.get('hair', 1) >= 0: look['hair'] = hair
        if 'hat' not in look: look['hat'] = -1
        K.dummy(pieces, **look)
        for mold in item['forma'](): mold.build()
        K.shoot('%s/%s_%02d' % (folder, name, hair), ((20, 60, 200, 110)[hair % 4],), (0, 1.62, 0), 0.9, size=200)
