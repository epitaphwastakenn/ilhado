from AR_kit import *

which = [a for a in args if a in ('missil', 'bomba', 'municao20', 'item_missil', 'item_bomba')] or ['missil', 'bomba', 'municao20', 'item_missil', 'item_bomba']
for name in which:
    reset()
    part = Part(name)
    if name == 'missil': missile(part, (0, 0, 0))
    elif name == 'bomba': bomb(part, (0, 0, 0))
    elif name == 'item_missil':
        missile(part, (0, 0.17, 0), 1.15, 0.062)
        for z in (-0.3, 0.26):
            block(part, (0, 0.05, z), (0.3, 0.1, 0.08), 'PlankDark', 0.012)
            for s in (-1, 1): block(part, (s * 0.115, 0.12, z), (0.05, 0.08, 0.08), 'PlankDark', 0.01)
    elif name == 'item_bomba':
        bomb(part, (0, 0.19, 0), 0.92, 0.125)
        for z in (-0.2, 0.2):
            block(part, (0, 0.035, z), (0.36, 0.07, 0.09), 'PlankDark', 0.012)
            for s in (-1, 1): block(part, (s * 0.13, 0.08, z), (0.06, 0.07, 0.09), 'PlankDark', 0.01)
    else:
        block(part, (0, 0.13, 0), (0.24, 0.26, 0.44), 'ClothOlive', 0.016)
        block(part, (0, 0.268, 0), (0.26, 0.03, 0.46), 'ClothOlive', 0.01)
        block(part, (0, 0.15, 0), (0.246, 0.07, 0.3), 'Hazard', 0.004)
        for s in (-1, 1):
            block(part, (0, 0.2, s * 0.226), (0.09, 0.07, 0.018), 'MetalDark', 0.006)
            tube(part, [(-0.05, 0.25, s * 0.236), (-0.05, 0.29, s * 0.24), (0.05, 0.29, s * 0.24), (0.05, 0.25, s * 0.236)], 0.009, 'MetalDark', 5)
        for k in range(3):
            at = Vector((-0.07 + k * 0.07, 0.285, 0))
            lathe(part, at + Vector((0, 0.03, -0.16)), [(0.0, 0), (0.028, 0.0), (0.028, 0.2), (0.02, 0.215), (0.02, 0.23, 'MetalPlateDark'), (0.017, 0.29, 'Red'), (0.0, 0.335, 'Red')], 'Brass', (0, 0, 1), 10)
    parts = [part.build()]
    report(parts)
    if 'exporta' in args: export('AR/' + name, parts)
    if 'fotos' in args:
        cull()
        os.makedirs(shots, exist_ok=True)
        preview(os.path.join(shots, 'item_' + name + '.png'), (35,), 24, 420)
