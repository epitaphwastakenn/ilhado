import sys
from COZINHA_kit import *

wood = ['PlankLight', 'LogLight', 'PlankLight', 'WoodLight']
dark = ['PlankDark', 'WoodDark', 'PlankDark']
plaster = ['PlasterWhite', 'PlasterCream', 'PlasterWhite']
brick = ['Brick', 'RoofTile', 'Brick', 'RoofTileDark']


def table():
    made = [box((0.158, 0.74, 0.05), (-0.64 + 0.16 * k, 0, 0.885), [wood[k % 4]], (0, 0, 0), 0.008) for k in range(9)]
    for x in (-0.64, 0.64):
        for y in (-0.29, 0.29): made.append(box((0.09, 0.09, 0.87), (x, y, 0.435), dark, bevel=0.012))
        made.append(box((0.06, 0.52, 0.09), (x, 0, 0.8), dark, bevel=0.008))
    for y in (-0.3, 0.3): made.append(box((1.22, 0.05, 0.11), (0, y, 0.8), dark, bevel=0.008))
    made += [box((1.3, 0.13, 0.03), (0, -0.21 + 0.14 * k, 0.24), [wood[k]], bevel=0.006) for k in range(4)] + [box((0.07, 0.6, 0.06), (x, 0, 0.2), dark, bevel=0.008) for x in (-0.64, 0.64)]
    made += [lathe([(0, 0), (0.12, 0), (0.15, 0.04), (0.155, 0.16), (0.12, 0.25), (0.135, 0.28), (0.1, 0.275), (0, 0.26)], ['Canvas', 'CharCanvas'], 14, (-0.42, 0.02, 0.255), rows=lambda k: 'White' if k >= 6 else None)]
    made += [lathe([(0, 0), (0.1, 0), (0.16, 0.09), (0.15, 0.09), (0.095, 0.02), (0, 0.02)], ['RoofTile', 'Clay'], 16, (0.02, 0.0, 0.255)), lathe([(0, 0), (0.13, 0), (0.14, 0.16), (0.13, 0.16), (0.12, 0.13), (0, 0.13)], ['WoodLight', 'LogLight'], 14, (0.42, 0.0, 0.255), rows=lambda k: 'ClothRed' if k >= 4 else None)]
    made += [box((0.46, 0.3, 0.024), (0.0, -0.1, 0.922), ['LogLight', 'WoodLight'], (0, 0, 3), 0.008), box((0.15, 0.13, 0.17), (0.56, 0.2, 0.99), dark, (-10, 0, -8), 0.012)]
    for k in range(3): made.append(rod([(0.52 + 0.04 * k, 0.185, 1.06), (0.52 + 0.04 * k, 0.16, 1.15)], [0.01, 0.012], 'ClothBlack', 6, 0.7))
    made += [rod([(-0.58, -0.18, 0.942), (-0.55, -0.12, 0.942), (-0.52, -0.06, 0.942), (-0.4, 0.18, 0.942), (-0.37, 0.24, 0.942), (-0.34, 0.3, 0.942)], [0.012, 0.014, 0.032, 0.032, 0.014, 0.012], ['LogLight', 'PlankLight'], 10)]
    made += [lathe([(0, 0), (0.045, 0), (0.05, 0.12), (0.045, 0.12), (0.04, 0.02), (0, 0.02)], ['PlasterSky', 'RoofBlue'], 14, (-0.62, 0.27, 0.91))]
    for k, (x, y) in enumerate([(-0.64, 0.27), (-0.605, 0.285), (-0.615, 0.25)]): made += [rod([(x, y, 0.95), (x + (x + 0.62) * 1.5, y + (y - 0.27) * 1.5, 1.12)], 0.0055, ['LogLight', 'WoodDark'][k % 2], 6), ball((x + (x + 0.62) * 1.6, y + (y - 0.27) * 1.6, 1.145), (0.017, 0.008, 0.026), ['LogLight', 'WoodDark'][k % 2], 1)]
    for x in (-0.68, 0.68): made.append(box((0.045, 0.045, 0.72), (x, 0.34, 1.25), dark, bevel=0.008))
    made += [box((1.44, 0.05, 0.06), (0, 0.34, 1.58), dark, bevel=0.01), rod([(-0.66, 0.31, 1.47), (0.66, 0.31, 1.47)], 0.01, iron, 7)]
    for k, x in enumerate([-0.42, -0.2, 0.06, 0.3]):
        made.append(torus(0.014, 0.0035, (x, 0.31, 1.462), iron, (0, 90, 0), 9, 4))
        made.append(rod([(x, 0.31, 1.448), (x, 0.315, 1.28)], [0.008, 0.01], dark if k % 2 else iron, 6, 0.6))
        made.append([lambda: ball((x, 0.315, 1.245), (0.036, 0.016, 0.045), ['Brass', 'BrassDark'], 2), lambda: lathe([(0, 0), (0.085, 0), (0.09, 0.02), (0.084, 0.02), (0.078, 0.006), (0, 0.006)], iron, 16, (x, 0.325, 1.19), (90, 0, 0)), lambda: lathe([(0, 0), (0.05, 0.012), (0.062, 0.04), (0.056, 0.04), (0.044, 0.016), (0, 0.008)], ['SteelGrayLight', 'MetalPlate'], 14, (x, 0.33, 1.22), (90, 0, 0)), lambda: box((0.085, 0.012, 0.12), (x, 0.315, 1.23), ['SteelGrayLight', 'MetalPlate'], bevel=0.004)][k]())
    for k in range(5): made.append(ball((0.56 + 0.02 * (k % 2), 0.325, 1.44 - 0.055 * k), (0.03, 0.026, 0.03), ['White', 'FleaLight', 'PlasterPink'], 1, 0.1, seed=k))
    return [join('Corpo', made)]


def churn():
    def stave(p, a, k): return p
    made = [lathe([(0, 0), (0.235, 0), (0.24, 0.02), (0.222, 0.3), (0.185, 0.72), (0.17, 0.74), (0, 0.74)], wood, 18, (0, 0, 0.03))]
    for z, r in [(0.1, 0.238), (0.38, 0.217), (0.66, 0.193)]: made.append(lathe([(r - 0.012, 0), (r + 0.007, 0), (r + 0.003, 0.045), (r - 0.014, 0.045), (r - 0.012, 0)], iron, 18, (0, 0, z)))
    made += [lathe([(0, 0), (0.182, 0), (0.186, 0.012), (0.18, 0.035), (0.05, 0.04), (0.045, 0.075), (0, 0.075)], dark, 18, (0, 0, 0.765))]
    made += [box((0.62, 0.62, 0.035), (0, 0, 0.0175), dark, bevel=0.01)]
    made += [lathe([(0, 0), (0.085, 0), (0.105, 0.15), (0.097, 0.15), (0.092, 0.115), (0, 0.115)], ['MetalPlate', 'SteelGrayLight'], 14, (0.235, -0.215, 0.035), rows=lambda k: 'CharLace' if k >= 4 else None), rod([(0.135, -0.215, 0.18), (0.145, -0.25, 0.245), (0.235, -0.27, 0.27), (0.325, -0.25, 0.245), (0.335, -0.215, 0.18)], 0.006, iron, 6)]
    plunger = [rod([(0, 0, 0.55), (0, 0, 1.22)], 0.019, ['LogLight', 'PlankLight'], 9), ball((0, 0, 1.235), 0.034, dark, 2), rod([(-0.1, 0, 1.13), (0.1, 0, 1.13)], 0.016, dark, 8)]
    return [join('Corpo', made), join('Pilao', plunger)]


def range_oven():
    w, d = 1.36, 0.76
    made = [box((w + 0.06, d + 0.06, 0.1), (0, 0, 0.05), ['StoneBlock', 'StoneBlockDark', 'Concrete'], bevel=0.015)]
    made += [box((0.17, d, 0.76), (x, 0, 0.47), plaster, bevel=0.015) for x in (-0.595, 0.595)]
    made += [box((w - 0.3, 0.05, 0.76), (0, d / 2 - 0.08, 0.47), ['Soot', 'RootDark'], bevel=0.0), box((w - 0.2, 0.05, 0.76), (0, d / 2 - 0.03, 0.47), plaster, bevel=0.0), box((w - 0.3, d, 0.05), (0, 0, 0.125), ['Brick', 'RoofTileDark'], bevel=0.0), box((w - 0.3, d - 0.02, 0.05), (0, 0, 0.395), ['Brick', 'RoofTile', 'RoofTileDark'], bevel=0.005), box((w, d, 0.11), (0, 0, 0.835), plaster, bevel=0.012)]
    for k in range(11): made.append(box((0.088, 0.05, 0.075), (-0.48 + 0.096 * k, -d / 2 - 0.005, 0.795 - 0.0009 * (k - 5) ** 2 * 1.6), [brick[k % 4]], (0, (k - 5) * 1.5, 0), 0.008, 1))
    for side in (-1, 1):
        for k in range(8): made.append(box((0.085, 0.05, 0.072), (side * 0.525, -d / 2 - 0.005, 0.19 + 0.079 * k), [brick[(k + side) % 4]], (0, 0, 0), 0.008, 1))
    made += [box((w + 0.05, d + 0.05, 0.035), (0, 0, 0.907), iron, bevel=0.008)]
    for x in (-0.36, 0.05): made += [torus(0.13, 0.012, (x, -0.04, 0.925), ['MetalPlateDark', 'MetalPlate'], sides=18, tube=6, flat=0.7), torus(0.07, 0.01, (x, -0.04, 0.925), ['MetalPlateDark', 'MetalDark'], sides=14, tube=6, flat=0.7)]
    made += [lathe([(0, 0), (0.085, 0), (0.1, 0.02), (0.1, 0.1), (0.075, 0.15), (0.03, 0.162), (0, 0.165)], ['RoofBlue', 'Tarp', 'RoofBlue'], 16, (-0.36, -0.04, 0.932)), ball((-0.36, -0.04, 1.108), 0.016, 'Brass', 1), rod([(-0.28, -0.04, 1.0), (-0.235, -0.04, 1.02), (-0.2, -0.04, 1.07)], [0.02, 0.014, 0.01], 'RoofBlue', 7), rod([(-0.44, -0.04, 1.05), (-0.43, -0.04, 1.14), (-0.36, -0.04, 1.175), (-0.29, -0.04, 1.14), (-0.28, -0.04, 1.05)], 0.008, iron, 6)]
    made += [lathe([(0, 0), (0.1, 0), (0.1, 0.9), (0.125, 0.91), (0.125, 0.95), (0.1, 0.96), (0.1, 1.05), (0, 1.05)], ['MetalDark', 'ClothBlack', 'MetalPlateDark'], 16, (0.45, 0.17, 0.92)), lathe([(0, 0), (0.17, 0.0), (0.16, 0.02), (0.03, 0.09), (0, 0.09)], iron, 16, (0.45, 0.17, 2.03))]
    for a in (0.5, 2.6, 4.7): made.append(rod([(0.45 + math.cos(a) * 0.08, 0.17 + math.sin(a) * 0.08, 1.95), (0.45 + math.cos(a) * 0.09, 0.17 + math.sin(a) * 0.09, 2.04)], 0.008, iron, 5))
    made += [rod([(-0.5, -d / 2 - 0.055, 0.88), (0.5, -d / 2 - 0.055, 0.88)], 0.011, ['Brass', 'BrassDark'], 8)] + [rod([(x, -d / 2 - 0.02, 0.88), (x, -d / 2 - 0.06, 0.88)], 0.01, 'BrassDark', 6) for x in (-0.47, 0.47)]
    made += [box((0.19, 0.014, 0.2), (0.24, -d / 2 - 0.066, 0.79), ['ClothRed'], bevel=0.005), box((0.19, 0.016, 0.03), (0.24, -d / 2 - 0.066, 0.73), 'White', bevel=0.004)]
    for k, (x, y, a) in enumerate([(-0.25, -0.25, 12), (0.02, -0.27, -8), (0.28, -0.24, 9), (-0.1, -0.17, -20), (0.16, -0.16, 16)]): made.append(rod([(x - 0.15 * math.cos(math.radians(a)), y - 0.15 * math.sin(math.radians(a)), 0.19 + 0.05 * (k > 2)), (x + 0.15 * math.cos(math.radians(a)), y + 0.15 * math.sin(math.radians(a)), 0.19 + 0.05 * (k > 2))], 0.036, ['BarkDark', 'Cinder', 'Soot'], 7))
    glow = [ball((x, y, 0.165 + 0.03 * (k % 2)), (0.06, 0.05, 0.03), ['Ember', 'Fire', 'HotSpark'], 1, 0.4, seed=k) for k, (x, y) in enumerate([(-0.33, -0.3), (-0.14, -0.33), (0.13, -0.33), (0.34, -0.3), (0.0, 0.08), (-0.25, 0.12), (0.24, 0.13)])]
    for k, (x, y, h) in enumerate([(-0.3, -0.2, 0.13), (-0.1, -0.13, 0.15), (0.1, -0.21, 0.14), (0.3, -0.16, 0.12)]): glow.append(lathe([(0, 0), (0.035, 0.02), (0.04, 0.05), (0.018, h * 0.75), (0, h)], ['Fire', 'HotSpark'] if k % 2 else ['Ember', 'Fire'], 7, (x, y, 0.19)))
    return [join('Corpo', made), join('Brilho', glow)]


if __name__ == '__main__':
    for name, build in {'mesa_preparo': table, 'batedeira': churn, 'fogao_lenha': range_oven}.items():
        reset()
        parts = build()
        print('TRI', name, sum(len(p.vertices) - 2 for o in parts for p in o.data.polygons))
        export('COZINHA/' + name, parts)
        preview(os.path.join(root, 'shots/estacoes', name + '.png'), angles=(28, 200), pitch=20, size=620, objects=parts)
