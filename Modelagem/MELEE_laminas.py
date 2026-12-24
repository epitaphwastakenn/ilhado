import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

steel, edge, dark, deep = 'MetalPlate', 'SnowShadow', 'MetalPlateDark', 'MetalDark'
upright = Matrix(((1, 0, 0, 0), (0, 0, 1, 0), (0, -1, 0, 0), (0, 0, 0, 1)))


def lamina(p, sections, flat=steel, trim=edge, spine=None, tip=None):
    bm = bmesh.new()
    face_color, edge_color, spine_color = p.color(flat), p.color(trim), p.color(spine or trim)
    last = None
    for z, low, high, half, bevel_low, bevel_high in sections:
        points = [(0.3, low), (half, low + bevel_low), (half, high - bevel_high), (0.3, high), (-0.3, high), (-half, high - bevel_high), (-half, low + bevel_low), (-0.3, low)]
        ring = [bm.verts.new((x, y, z)) for x, y in points]
        if last:
            for i in range(8):
                face = bm.faces.new((last[i], last[(i + 1) % 8], ring[(i + 1) % 8], ring[i]))
                face.material_index = edge_color if i in (0, 7, 6) else spine_color if i in (2, 3, 4) else face_color
        else:
            bm.faces.new(ring).material_index = face_color
        last = ring
    bm.faces.new(last).material_index = edge_color
    p.merge(bm)


def straight(p, start, end, wide, half, point, narrow=0.72, trim=edge, flat=steel, belly=None):
    rows = []
    steps = 7
    for i in range(steps + 1):
        k = i / steps
        w = wide * (1 + (narrow - 1) * k)
        if belly: w *= belly(k)
        rows.append((start + (end - start) * k, -w, w, half * (1 - 0.35 * k), w * 0.42, w * 0.42))
    w = rows[-1][2]
    rows += [(end + point * 0.45, -w * 0.72, w * 0.72, half * 0.6, w * 0.34, w * 0.34), (end + point * 0.8, -w * 0.36, w * 0.36, half * 0.45, w * 0.18, w * 0.18), (end + point, -0.8, 0.8, 0.4, 0.3, 0.3)]
    lamina(p, rows, flat, trim)


def inlay(p, color, start, end, wide, half, taper=0.6):
    for side in (-1, 1):
        points = [(start, -wide), (start - wide, 0), (start, wide), (end, wide * taper), (end + wide, 0), (end, -wide * taper)]
        p.plate(color, points, 0.9, 0.5, x=side * half)


def wrapped(p, color, low, high, radius, turns, thick=3.2, base='CharLeatherDark', flat=0.85):
    p.lathe([(low, 0, base), (low, radius * 0.94, base), ((low + high) / 2, radius, base), (high, radius * 0.94, base), (high, 0, base)], sides=10)
    path = []
    count = turns * 10
    for i in range(count + 1):
        a = i / count * math.tau * turns
        k = i / count
        r = radius * (0.94 + 0.06 * math.sin(k * math.pi)) + 0.2
        path.append((math.cos(a) * r, math.sin(a) * r, low + 4 + (high - low - 8) * k))
    p.sweep(color, path, thick, sides=5, flat=flat)


def stand(p):
    bmesh.ops.transform(p.bm, matrix=upright, verts=p.bm.verts)
    p.pivot = Vector((upright @ p.pivot.to_4d())[:3])
    return p.finish()


def photos(name, length):
    if '--fotos' not in sys.argv: return
    folder = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'shots', 'modelos', name)
    middle = length * 0.42
    shoot(folder + '_1.png', (3000, middle, 0), (0, middle, 0), width=length * 1.35, size=(420, 760), up=(0, 1, 0))
    shoot(folder + '_2.png', (1700, middle + 500, 2300), (0, middle, 0), width=length * 1.35, size=(420, 760), up=(0, 1, 0))
    shoot(folder + '_3.png', (2200, 700, 1500), (0, 60, 0), width=420, size=(620, 760), up=(0, 1, 0))
    shoot(folder + '_4.png', (-1500, 900, -2100), (0, 60, 0), width=420, size=(620, 760), up=(0, 1, 0))


def close(name, pieces, length):
    triangles(pieces)
    export('MELEE/' + name)
    photos(name, length)


def espada_curta():
    p = Peca('Corpo', smooth=34)
    swell = lambda k: 1.0 - 0.2 * math.sin(min(1, k * 1.7) * math.pi) + 0.24 * max(0, math.sin((k - 0.35) / 0.65 * math.pi) if k > 0.35 else 0)
    straight(p, 62, 420, 31, 6.4, 128, narrow=0.98, belly=swell)
    inlay(p, dark, 92, 330, 7, 6.1, 0.8)
    p.block('Brass', (0, 0, 53), (30, 116, 20), bevel=5, taper=(0.86, 0.94))
    p.block('BrassDark', (0, 0, 40), (36, 88, 9), bevel=3)
    p.lathe([(-52, 0, 'WoodDark'), (-52, 13, 'WoodDark'), (-40, 16.5, 'WoodDark'), (-28, 14, 'WoodDark'), (-16, 17, 'WoodDark'), (-4, 14, 'WoodDark'), (8, 17, 'WoodDark'), (20, 14.4, 'WoodDark'), (34, 18, 'WoodDark'), (38, 18, 'WoodDark'), (38, 0, 'WoodDark')], sides=10)
    for z in (-28, -4, 20): p.ring('Brass', (0, 0, z), (0, 0, 1), 16.4, 12, 4, sides=10, bevel=1)
    p.lathe([(-98, 0, 'WoodDark'), (-96, 11, 'WoodDark'), (-86, 23, 'WoodLight'), (-74, 26, 'WoodLight'), (-62, 22, 'WoodDark'), (-54, 13, 'WoodDark'), (-52, 0, 'WoodDark')], sides=12)
    p.lathe([(-107, 0, 'Brass'), (-105, 6, 'Brass'), (-97, 9, 'Brass'), (-94, 0, 'Brass')], sides=8)
    close('espada_curta', [stand(p)], 700)


def espada_longa():
    p = Peca('Corpo', smooth=34)
    straight(p, 70, 800, 25, 5.6, 100, narrow=0.68)
    inlay(p, dark, 96, 560, 6.5, 5.1, 0.7)
    p.block(dark, (0, 0, 63), (17, 62, 26), bevel=4, taper=(0.7, 0.8))
    for side in (-1, 1):
        p.sweep(deep, [(0, side * 6, 47), (0, side * 60, 48), (0, side * 104, 53), (0, side * 124, 60)], [11.5, 9, 8.4, 11], sides=6, flat=0.85, up=(1, 0, 0))
        p.gem([dark, steel], (0, side * 128, 62), 12, 10, 10, sides=6, waist=3)
    p.gem(['ClothNavy', 'ClothBlue'], (0, 0, 49), 15, 11, 11, sides=6, waist=4)
    wrapped(p, 'ClothBlue', -156, 36, 15.5, 13)
    p.ring(dark, (0, 0, -58), (0, 0, 1), 18.5, 12, 7, sides=12)
    p.ring(deep, (0, 0, 34), (0, 0, 1), 19, 12, 8, sides=12)
    p.lathe([(-162, 0, deep), (-162, 12, deep), (-155, 13, deep), (-153, 0, deep)], sides=10)
    p.ring(dark, (0, 0, -181), (1, 0, 0), 29, 0.6, 22, sides=16, bevel=5)
    p.ring('Brass', (0, 0, -181), (1, 0, 0), 14, 0.6, 27, sides=12, bevel=3)
    close('espada_longa', [stand(p)], 1120)


def montante():
    p = Peca('Corpo', smooth=34)
    straight(p, 210, 1040, 40, 7.4, 150, narrow=0.8)
    lamina(p, [(66, -21, 21, 9, 6, 6), (214, -23, 23, 9, 7, 7)], dark, deep)
    for side in (-1, 1):
        p.plate(steel, [(196, side * 18), (232, side * 78), (212, side * 74), (168, side * 18)], 6, 2.4, edge=edge)
    inlay(p, deep, 246, 760, 9, 6.6, 0.6)
    for side in (-1, 1):
        p.sweep(deep, [(0, side * 8, 48), (0, side * 90, 48), (0, side * 142, 60), (0, side * 164, 86), (0, side * 152, 108)], [14, 11, 10, 9, 5], sides=6, flat=0.9, up=(1, 0, 0))
        p.ring(deep, (side * 20, 0, 52), (0, 0.25, 1), 27, 20, 7, sides=14, bevel=2)
    p.block(deep, (0, 0, 52), (34, 56, 34), bevel=7)
    p.gem(['HullRed', 'ClothRed'], (0, 0, 52), 20, 12, 12, sides=6, waist=5)
    wrapped(p, 'ClothRed', -262, 34, 17, 18, thick=3.6)
    for z in (-118, 32): p.ring('BrassDark', (0, 0, z), (0, 0, 1), 21, 14, 9, sides=12)
    p.lathe([(-330, 0, 'BrassDark'), (-326, 9, 'BrassDark'), (-316, 24, deep), (-300, 31, deep), (-282, 25, deep), (-268, 14, 'BrassDark'), (-258, 14, 'BrassDark'), (-258, 0, deep)], sides=8, turn=math.pi / 8)
    close('montante', [stand(p)], 1540)


def alabarda():
    p = Peca('Corpo', smooth=34)
    p.lathe([(-700, 0, 'WoodDark'), (-700, 15, 'WoodDark'), (-300, 16.5, 'WoodDark'), (300, 16.5, 'WoodDark'), (800, 15, 'WoodDark'), (800, 0, 'WoodDark')], sides=8, turn=math.pi / 8)
    p.lathe([(-742, 0, dark), (-736, 7, dark), (-704, 17, dark), (-676, 18.5, dark), (-674, 0, dark)], sides=8, turn=math.pi / 8)
    wrapped(p, 'CharLeatherDark', -70, 80, 18, 11, base='Leather')
    wrapped(p, 'CharLeatherDark', 330, 470, 18, 11, base='Leather')
    for side in (-1, 1): p.block(dark, (side * 15, 0, 660), (5, 19, 230), bevel=2)
    for z in (590, 650): p.ring('Brass', (0, 0, z), (0, 0, 1), 22, 14, 9, sides=8)
    p.block(deep, (0, 0, 846), (38, 46, 150), bevel=8, taper=(0.8, 0.8))
    crescent = [(790, -22), (804, -70), (744, -128), (742, -162), (800, -186), (858, -194), (918, -188), (976, -164), (972, -130), (906, -78), (896, -22)]
    p.plate(steel, crescent, 7, 5.5, edge=edge)
    for side in (-1, 1): p.plate(dark, [(828, -62), (838, -112), (866, -118), (880, -66)], 1.1, 0.6, x=side * 7)
    p.sweep(steel, [(0, 20, 858), (0, 74, 860), (0, 122, 842), (0, 150, 806), (0, 158, 772)], [18, 15, 11, 7, 0.6], sides=4, flat=0.42, up=(1, 0, 0))
    lamina(p, [(915, -14, 14, 12, 5, 5), (950, -18, 18, 10, 8, 8), (1010, -24, 24, 7, 11, 11), (1120, -15, 15, 5.5, 7, 7), (1236, -1, 1, 0.6, 0.4, 0.4)], steel, edge)
    for n in range(9):
        a = math.tau * n / 9
        p.sweep('ClothRed' if n % 3 else 'HullRed', [(math.cos(a) * 15, math.sin(a) * 15, 772), (math.cos(a) * 27, math.sin(a) * 27, 738), (math.cos(a) * 30, math.sin(a) * 30, 690 - (n % 3) * 12)], [5, 8, 1.6], sides=5)
    p.ring('Brass', (0, 0, 776), (0, 0, 1), 23, 14, 12, sides=8)
    close('alabarda', [stand(p)], 2020)


def martelo_guerra():
    p = Peca('Corpo', smooth=34)
    p.lathe([(-330, 0, 'WoodDark'), (-330, 16, 'WoodDark'), (0, 17.5, 'WoodDark'), (620, 16.5, 'WoodDark'), (620, 0, 'WoodDark')], sides=8, turn=math.pi / 8)
    p.lathe([(-372, 0, deep), (-368, 14, deep), (-352, 25, dark), (-332, 25, dark), (-318, 18, deep), (-316, 0, deep)], sides=8, turn=math.pi / 8)
    wrapped(p, 'ClothBrown', -290, -40, 18.5, 17, base='Leather')
    wrapped(p, 'ClothBrown', 60, 300, 18.5, 17, base='Leather')
    for side in (-1, 1): p.block(dark, (side * 17, 0, 520), (6, 22, 190), bevel=2)
    for z in (438, 500): p.ring('BrassDark', (0, 0, z), (0, 0, 1), 24, 14, 11, sides=8)
    p.block(deep, (0, 0, 680), (76, 86, 104), bevel=12)
    p.block('BrassDark', (0, 0, 680), (84, 40, 64), bevel=8)
    with p.under(Matrix.Translation((0, -43, 680)) @ spin(90, 0, 0)):
        p.lathe([(0, 0, dark), (0, 40, dark), (22, 46, dark), (30, 62, steel), (96, 66, steel), (108, 58, edge), (108, 0, edge)], sides=8, turn=math.pi / 8)
        p.ring('BrassDark', (0, 0, 42), (0, 0, 1), 69, 50, 13, sides=8, bevel=3)
    with p.under(Matrix.Translation((0, 43, 680)) @ spin(-90, 0, 0)):
        p.lathe([(0, 0, dark), (0, 36, dark), (18, 38, dark), (60, 24, steel), (138, 0, edge)], sides=4, turn=math.pi / 4)
    p.lathe([(728, 0, dark), (728, 24, dark), (746, 21, dark), (806, 0, edge)], sides=4, turn=math.pi / 4)
    close('martelo_guerra', [stand(p)], 1180)


def lamina_luz(name, glow, accent):
    p = Peca('Corpo', smooth=34)
    p.lathe([(-128, 0, deep), (-126, 13, deep), (-116, 18, steel), (-104, 18, steel), (-100, 15, deep), (-92, 15, deep), (-88, 17, steel), (86, 17, steel), (92, 14, deep), (104, 14, deep), (110, 20, steel), (130, 22, steel), (142, 19, edge), (142, 12, deep), (128, 11, deep), (126, 0, deep)], sides=14)
    for z in range(-78, 6, 14): p.ring('CharSole', (0, 0, z), (0, 0, 1), 20, 15, 8, sides=14, bevel=2)
    for n in range(3):
        a = math.tau * n / 3 + math.pi / 2
        with p.under(spin(0, 0, math.degrees(a))):
            p.plate(steel, [(96, 17), (112, 27), (150, 27), (166, 20), (150, 17)], 5.5, 2, edge=edge)
    p.block(deep, (0, 18, 44), (18, 14, 46), bevel=4)
    p.block(accent, (0, 25, 52), (9, 6, 14), bevel=2)
    p.block('Brass', (0, 25, 33), (9, 5, 8), bevel=2)
    p.ring(accent, (0, 0, 22), (0, 0, 1), 18.6, 14, 5, sides=14, bevel=1)
    p.ring('Brass', (0, 0, -110), (1, 0, 0), 0.8, 0.4, 4, sides=6, bevel=0.1)
    blade = Peca('Fio', (0, 0, 136), smooth=40)
    blade.lathe([(130, 0, glow), (132, 13, glow), (950, 13, glow), (972, 10.5, glow), (985, 6, glow), (990, 0, glow)], sides=10)
    close(name, [stand(p), stand(blade)], 1130)


def skin(p, rings, paint, ends=(None, None)):
    bm = bmesh.new()
    made = [[bm.verts.new(v) for v in ring] for ring in rings]
    for i in range(1, len(made)):
        for k in range(len(made[i])):
            j = (k + 1) % len(made[i])
            bm.faces.new((made[i - 1][k], made[i - 1][j], made[i][j], made[i][k])).material_index = p.color(paint(i - 1, k))
    for ring, color in zip((made[0], made[-1]), ends):
        if color: bm.faces.new(ring).material_index = p.color(color)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    p.merge(bm)


venom_streaks = ['VenomDark', 'LeafDark', 'Cactus', 'PalmLeaf', 'Cactus', 'JungleGrass', 'LeafDark', 'JungleLeafDark', 'VenomDark', 'VenomDeep', 'VenomDark']


def between(keys, z):
    for (a, low), (b, high) in zip(keys, keys[1:]):
        if z <= b: return [x + (y - x) * max(0, (z - a) / (b - a)) for x, y in zip(low, high)]
    return keys[-1][1]


def venom_blade(p):
    rows = [(98, 30, 13), (150, 29.6, 13), (210, 27.6, 12.4), (268, 26, 12), (330, 28.2, 12.6), (400, 31, 13), (500, 31, 13), (588, 30, 12), (630, 25.2, 10.6), (668, 20.4, 8.8), (696, 16, 7), (728, 0.7, 0.5)]
    widths = [(98, (0.42, 0.14, 0.2, 0.02, 0.2, 0.32, 0.12, 0.1, 0.16, 0.24, 0.1)), (210, (0.3, 0.14, 0.22, 0.05, 0.24, 0.32, 0.12, 0.1, 0.18, 0.26, 0.1)), (310, (0.05, 0.1, 0.2, 0.12, 0.28, 0.4, 0.14, 0.12, 0.2, 0.3, 0.11)), (400, (0.04, 0.08, 0.16, 0.17, 0.28, 0.42, 0.14, 0.12, 0.2, 0.31, 0.11)), (588, (0.04, 0.06, 0.16, 0.2, 0.3, 0.38, 0.14, 0.12, 0.2, 0.29, 0.11)), (668, (0.12, 0.16, 0.12, 0.06, 0.2, 0.34, 0.18, 0.16, 0.24, 0.3, 0.12)), (696, (0.3, 0.3, 0.06, 0.01, 0.06, 0.2, 0.24, 0.2, 0.26, 0.28, 0.1))]
    rings = []
    for z, wide, half in rows:
        shares = between(widths, z)
        cuts = [1 - 2 * sum(shares[:i]) / sum(shares) for i in range(len(shares))]
        rings.append([(side * half * max(0, 1 - abs(t) ** 2.3) ** 0.62, side * t * wide, z) for side in (1, -1) for t in cuts])
    skin(p, rings, lambda i, k: venom_streaks[k % 11] if i < len(rows) - 2 else ('VenomDark', 'VenomDeep')[k % 11 > 5], ('VenomDark', 'VenomDark'))


def venom_grip(p, low, high):
    sides, step, lean = 8, 19, 22
    reach = [21.5, 20, 21.5, 20]
    rings, kinds = [], []
    for n in range(-2, int((high - low) / step) + 1):
        for shift, sink, kind in ((0, 0, 'strip'), (10, 0, 'wall'), (12, 1.8, 'groove'), (17, 1.8, 'wall')):
            around = [(math.tau * k / sides, reach[k % 4] - sink, low + n * step + shift + min(k % 4, 4 - k % 4) / 2 * lean) for k in range(sides)]
            rings.append([(math.cos(a) * r, math.sin(a) * r, min(high, max(low, z))) for a, r, z in around])
            kinds.append(kind)
    lit = ['ClothGreen', 'PineLight', 'PineMid', 'ClothGreen']
    skin(p, rings, lambda i, k: lit[k % 4] if kinds[i] == 'strip' else 'VenomDeep' if kinds[i] == 'groove' else 'VenomDark')


def venom_guard(p, sections, colors):
    rings = []
    for (y1, z1), (y2, z2), half in sections:
        at = lambda k, x: (x, y1 + (y2 - y1) * k, z1 + (z2 - z1) * k)
        rings.append([at(0, 0), at(0.26, half), at(0.76, half * 0.8), at(1, 0), at(0.76, -half * 0.8), at(0.26, -half)])
    skin(p, rings, lambda i, k: colors[i][min(k, 5 - k)], (colors[0][0], colors[-1][0]))


def presa_venenosa():
    p = Peca('Corpo', smooth=38)
    venom_blade(p)
    venom_grip(p, -100, 48)
    hilt = Peca('Guarda', smooth=16)
    dark, mid, lit, shine = 'VenomMoss', 'VenomLime', 'VenomLimeLight', 'ToxicLight'
    left = [((-122, 137), (-114, 147), 3.5), ((-101, 100), (-93, 125), 11), ((-50, 62), (-43, 110), 17), ((-24, 48), (-24, 114), 30)]
    right = [((26, 48), (26, 114), 30), ((53, 66), (43, 111), 18), ((96, 107), (89, 130), 12), ((119, 141), (111, 152), 3.5)]
    venom_guard(hilt, left + right, [[mid, lit, shine], [mid, lit, shine], [dark, mid, lit], [dark, mid, lit], [dark, lit, lit], [mid, lit, shine], [mid, lit, shine]])
    ring = lambda z, r, sides, turn=0: [(math.cos(math.tau * (k + turn) / sides) * r, math.sin(math.tau * (k + turn) / sides) * r, z) for k in range(sides)]
    skin(hilt, [ring(33, 21, 8, 0.5), ring(43, 30, 8, 0.5), ring(62, 31, 8, 0.5), ring(80, 20, 8, 0.5)], lambda i, k: dark, (dark, dark))
    skin(hilt, [ring(-90, 20, 7), ring(-108, 30, 7), ring(-134, 33, 7), ring(-154, 27, 7), ring(-172, 12, 7)], lambda i, k: [shine if k % 3 == 0 else lit, lit if k % 2 else mid, mid if k % 2 else dark, dark][i], (mid, dark))
    close('presa_venenosa', [stand(p), stand(hilt)], 920)


def espada_do_heroi():
    p = Peca('Corpo', smooth=34)
    straight(p, 92, 830, 30, 7, 130, narrow=0.86, flat='SnowShadow', trim='LabWhite')
    lamina(p, [(70, -36, 36, 10, 10, 10), (112, -34, 34, 10, 10, 10), (156, -16, 16, 8.4, 6, 6), (182, -1, 1, 7.2, 0.5, 0.5)], 'Gold', 'Brass')
    inlay(p, 'CoreBlue', 196, 640, 5, 6.5, 0.6)
    for side in (-1, 1):
        for x in (-1, 1):
            for z in (700, 736): p.gem(['CoreBlue'], (x * 5.2, 0, z), 5, 9, 9, sides=4, squash=0.9)
        feathers = [((8, 40), (72, 46), (150, 92), (190, 168), 17), ((8, 34), (70, 30), (132, 54), (166, 108), 14), ((8, 28), (58, 14), (104, 22), (132, 56), 11)]
        for i, (a, b, c, d, size) in enumerate(feathers):
            path = spline([(0, side * y, z) for y, z in (a, b, c, d)], 5)
            p.sweep('ClothBlue' if i != 1 else 'RoofBlue', path, [size * 0.8, size, size, size * 0.92, size * 0.7, 0.8], sides=6, flat=0.46 + i * 0.12, up=(1, 0, 0))
        for i, (a, b, c, d, size) in enumerate(feathers[:1]):
            path = spline([(0, side * y, z - 13) for y, z in (a, b, c, d)], 5)[:-3]
            p.sweep('Gold', path, [4, 5.4, 5, 3.4, 0.6], sides=6, up=(1, 0, 0))
    p.block('Gold', (0, 0, 46), (36, 52, 50), bevel=9, taper=(0.9, 0.86))
    for x in (-1, 1): p.gem(['CoreBlue', 'Xp'], (x * 16, 0, 48), 14, 17, 17, sides=6, waist=3, squash=1)
    wrapped(p, 'ClothNavy', -146, 24, 15.5, 12, base='ClothBlue')
    for z in (-62, 22): p.ring('Gold', (0, 0, z), (0, 0, 1), 19, 12, 7, sides=12)
    p.lathe([(-196, 0, 'Gold'), (-192, 9, 'Gold'), (-180, 21, 'Gold'), (-168, 24, 'Brass'), (-156, 18, 'Gold'), (-146, 13, 'Gold'), (-144, 0, 'Gold')], sides=8, turn=math.pi / 8)
    p.gem(['CoreBlue'], (0, 0, -198), 8, 9, 12, sides=6, waist=2)
    close('espada_do_heroi', [stand(p)], 1180)


wanted = [a for a in sys.argv[sys.argv.index('--') + 1:] if not a.startswith('--')] if '--' in sys.argv else []
makers = {
    'espada_curta': espada_curta,
    'espada_longa': espada_longa,
    'montante': montante,
    'alabarda': alabarda,
    'martelo_guerra': martelo_guerra,
    'lamina_azul': lambda: lamina_luz('lamina_azul', 'LightBlade', 'LightBlade'),
    'lamina_verde': lambda: lamina_luz('lamina_verde', 'LightBladeGreen', 'LightBladeGreen'),
    'lamina_vermelha': lambda: lamina_luz('lamina_vermelha', 'LightBladeRed', 'LightBladeRed'),
    'presa_venenosa': presa_venenosa,
    'espada_do_heroi': espada_do_heroi,
}
for name in wanted or makers:
    reset()
    makers[name]()
