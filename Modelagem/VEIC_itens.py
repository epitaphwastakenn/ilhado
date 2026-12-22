import sys
from VEIC_kit import *


def can():
    parts = [box((0, 0.2, 0), (0.33, 0.40, 0.16), 'ClothRed', 0.035)]
    for s in (-1, 1):
        parts += [beam((-0.115, 0.075, s * 0.079), (0.115, 0.325, s * 0.079), 0.026, 0.012, 'TimberRed', 0.004, (0, 0, 1)), beam((0.115, 0.075, s * 0.079), (-0.115, 0.325, s * 0.079), 0.026, 0.012, 'TimberRed', 0.004, (0, 0, 1))]
        parts += [box((0, 0.2, s * 0.085), (0.10, 0.10, 0.016), 'ClothYellow', 0.006), box((0, 0.2, s * 0.094), (0.034, 0.05, 0.004), 'ClothBlack', 0)]
    belt = box((0, 0.2, 0), (0.338, 0.4, 0.168), 'TimberRed', 0.036)
    for v in belt.data.vertices: v.co.z = 0.191 if v.co.z < 0.2 else 0.209
    parts += [belt]
    for z in (-0.045, 0, 0.045): parts += [tube([(-0.10, 0.395, z), (-0.075, 0.445, z), (0.035, 0.445, z), (0.06, 0.395, z)], 0.011, 'TimberRed', 6)]
    parts += [drum((0.118, 0.412, 0), 0.034, 0.05, 'MetalPlateDark', (0.35, 1, 0), 12, 0.008), drum((0.13, 0.437, 0), 0.038, 0.022, 'ClothBlack', (0.35, 1, 0), 12, 0.006), box((0.095, 0.452, 0), (0.07, 0.014, 0.03), 'MetalPlate', 0.004, (0, 0, -14))]
    return parts


def kit():
    parts = [box((0, 0.095, 0), (0.42, 0.17, 0.2), 'ClothBlue', 0.02), box((0, 0.195, 0), (0.43, 0.05, 0.21), 'RoofBlue', 0.018), box((0, 0.172, 0), (0.434, 0.01, 0.214), 'ClothBlack', 0)]
    parts += [tube([(-0.09, 0.215, 0), (-0.09, 0.27, 0), (0.09, 0.27, 0), (0.09, 0.215, 0)], 0.013, 'MetalPlate', 8), tube([(-0.07, 0.27, 0), (0.07, 0.27, 0)], 0.019, 'ClothBlack', 8)]
    for x in (-0.13, 0.13): parts += [box((x, 0.172, -0.108), (0.04, 0.055, 0.014), 'MetalPlate', 0.004), box((x, 0.158, -0.116), (0.026, 0.016, 0.008), 'MetalLight', 0.002)]
    parts += [box((x, 0.09, z), (0.03, 0.172, 0.03), 'MetalPlateDark', 0.006) for x in (-0.2, 0.2) for z in (-0.09, 0.09)]
    parts += [box((0, 0.085, -0.103), (0.13, 0.07, 0.008), 'ClothYellow', 0.004)]
    key = [(-0.045, 0.085), (0.045, 0.085)]
    parts += [beam((key[0][0], key[0][1], -0.109), (key[1][0], key[1][1], -0.109), 0.014, 0.006, 'ClothBlack', 0, (0, 1, 0))] + [drum((x, 0.085, -0.109), 0.016, 0.006, 'ClothBlack', (0, 0, 1), 10, 0.001) for x in (-0.045, 0.045)]
    return parts


reset()
join('Galao', can())
export('VEIC/galao')
if '--foto' in sys.argv: preview('shots/modelos/item_galao.png', angles=(28, 208), pitch=20, size=420)
reset()
join('Kit', kit())
export('VEIC/kit')
if '--foto' in sys.argv: preview('shots/modelos/item_kit.png', angles=(208, 28), pitch=24, size=420)
