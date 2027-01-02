import sys
from ROCA_kit import *
from ROCA_plantas import plantas, broto, fruteira, per


def maco(m, draw, places):
    for p in places:
        with m.em(at(*p)): draw(m)


def i_trigo(m, g):
    rnd = random.Random(2)
    for i in range(7):
        a, r = i * 2.4, 0.01 + 0.004 * i
        x, y = math.cos(a) * r, math.sin(a) * r
        m.tube([(x * 1.5, y * 1.5, 0), (x * 0.7, y * 0.7, 0.13), (x * 2.2, y * 2.2, 0.27)], 0.0032, 4, 'HayDark' if i % 2 else 'Hay')
        with m.em(at(x * 2.2, y * 2.2, 0.265, rx=math.degrees(-y * 9), ry=math.degrees(x * 9))): ear(m, 0.09, 0.013, 'Hay' if i % 3 else 'Gold', 0 if i % 2 else 1)
    m.tube([(0.024 * math.cos(t * tau / 8), 0.024 * math.sin(t * tau / 8), 0.13) for t in range(9)], 0.006, 4, 'ClothRed')


def i_arroz(m, g):
    for i in range(6):
        a = i * 1.05
        d = Vector((math.cos(a), math.sin(a), 0))
        m.tube([d * 0.014, d * 0.01 + Vector((0, 0, 0.14)), d * 0.05 + Vector((0, 0, 0.24)), d * 0.1 + Vector((0, 0, 0.2))], 0.003, 4, 'CropGreen')
        for k in range(7): m.ball(d * (0.045 + k * 0.011) + Vector((0.006 * (k % 2 * 2 - 1), 0, 0.245 - k * 0.009 - (k > 4) * 0.01)), (0.009, 0.009, 0.014), 'PlasterCream' if k % 3 else 'Hay', 5, 3)
    m.tube([(0.02 * math.cos(t * tau / 8), 0.02 * math.sin(t * tau / 8), 0.11) for t in range(9)], 0.005, 4, 'Rope')


def i_batata(m, g):
    for p, s in (((-0.045, 0, 0.036, 0, 0, 20), 0), ((0.05, 0.02, 0.034, 0, 0, 110), 3), ((0.0, 0.03, 0.09, 12, 0, 60), 5)):
        with m.em(at(*p)): potato(m, 0.042, 1, s)


def i_tomate(m, g):
    with m.em(at(0, 0, 0.048)): tomato(m, 0.055, 1)


def i_abobora(m, g): pumpkin(m, 0.17, 1)


def i_cebola(m, g):
    with m.em(at(0, 0, 0.05)): onion(m, 0.055, 1)
    for i in range(5): m.tube([(0, 0, 0.004), (math.cos(i * 1.26) * 0.02, math.sin(i * 1.26) * 0.02, -0.006)], 0.0018, 3, 'OldBone')


def i_alface(m, g): lettucehead(m, 0.12, 1)


def i_morango(m, g):
    for x, y, a in ((-0.032, 0, 20), (0.034, 0.012, -25), (0.0, -0.04, 5)):
        with m.em(at(x, y, 0.05, a, a * 0.5)): strawberry(m, 0.031, 1)


def i_pimenta(m, g):
    for x, a in ((-0.02, -14), (0.022, 16)):
        with m.em(at(x, 0, 0.17, 0, a, a * 4)): pepper(m, 0.155, 1)


def i_girassol(m, g):
    m.tube([(0, 0.02, 0), (0, 0.03, 0.16), (0, 0, 0.25)], [0.009, 0.009, 0.011], 6, 'CropGreen')
    m.leaf((0, 0.03, 0.1), 60, 30, 0.1, 0.06, 'LeafMid', 'LeafDark', 0.5)
    with m.em(at(0, -0.012, 0.27, 72)): sunhead(m, 0.11, 1)


def i_mandioca(m, g):
    for x, a, l in ((-0.03, -10, 0.27), (0.03, 9, 0.3), (0.0, 2, 0.24)):
        with m.em(at(x, 0.0 if x else 0.03, 0.3, 0, a)): cassava(m, l, 0.03, 1)
    m.tube([(-0.035, 0, 0.29), (0, 0.01, 0.335), (0.035, 0, 0.29)], [0.012, 0.018, 0.012], 6, 'BarkLight')


def i_cana(m, g):
    for x, y, l, a in ((-0.024, 0, 0.42, -4), (0.024, 0.006, 0.45, 5), (0.0, 0.036, 0.4, 1)):
        with m.em(at(x, y, 0, 0, a)):
            m.tube([(0, 0, l * k / 8) for k in range(9)], [0.021 if k % 2 else 0.018 for k in range(9)], 8, lambda k, j: 'BirchLeaf' if k % 2 else 'CropGreen')
            m.ball((0, 0, l), (0.0165, 0.0165, 0.004), 'PlasterCream', 8, 2)
    m.tube([(0.052 * math.cos(t * tau / 10), 0.01 + 0.045 * math.sin(t * tau / 10), 0.2) for t in range(11)], 0.006, 4, 'Rope')


def i_cacau(m, g):
    with m.em(at(-0.03, 0, 0.19, 0, -12)): cocoa(m, 0.19, 1)
    with m.em(at(0.075, 0.0, 0.06, 74, 0, 60)):
        m.lathe([(0, -0.085), (0.03, -0.07), (0.052, -0.02), (0.056, 0.0), (0, 0.0)], 10, lambda i, j: 'PlasterPeach' if i == 3 else 'Brick' if j % 2 else 'ClothOrange')
        for k in range(7): m.ball((math.cos(k * 1.05) * 0.03 * (k > 0), math.sin(k * 1.05) * 0.03 * (k > 0), 0.005), (0.013, 0.013, 0.012), 'PlasterCream' if k % 3 else 'ClothBrown', 6, 4)


def i_cafe(m, g):
    m.tube([(-0.08, 0, 0.03), (0, 0, 0.055), (0.09, 0, 0.045)], [0.006, 0.005, 0.003], 5, 'BarkLight')
    for k in range(9):
        with m.em(at(-0.055 + k * 0.014, math.sin(k * 2.2) * 0.024, 0.045 + math.cos(k * 2.2) * 0.016)): cherry(m, 0.0165, 'Red' if k % 4 else 'CropGreen', 1)
    m.leaf((0.02, 0, 0.06), 20, 24, 0.1, 0.045, 'LeafDark', 'LeafMid', 0.4, 3)
    m.leaf((-0.03, 0, 0.055), 165, 20, 0.09, 0.042, 'JungleLeafDark', 'LeafMid', 0.4, 3)


def i_abacaxi(m, g): pineapple(m, 0.062, 1)


def i_beterraba(m, g):
    with m.em(at(0, 0, 0.115)):
        beet(m, 0.056, 1)
        for i in range(5):
            a = i * 72
            d = Vector((-math.sin(math.radians(a)), math.cos(math.radians(a)), 0)) * 0.03 + Vector((0, 0, 0.09))
            m.tube([(0, 0, 0.03), d], 0.006, 4, 'Berry')
            m.leaf(d, a, 66, 0.12, 0.05, 'LeafMid' if i % 2 else 'LeafDark', 'Velvet', 0.4)


def i_mirtilo(m, g):
    for k in range(13):
        ring = 0 if k == 0 else 1 if k < 7 else 2
        r = (0, 0.03, 0.02)[ring]
        z = (0.016, 0.016, 0.038)[ring]
        with m.em(at(math.cos(k * 1.047) * r, math.sin(k * 1.047) * r, z, rx=k * 30)):
            cherry(m, 0.0165, 'ClothBlue' if k % 3 else 'ClothNavy', 0)
            m.ball((0, 0, 0.0165), (0.006, 0.006, 0.003), 'ClothNavy', 5, 2)
    m.leaf((0.02, 0.02, 0.05), 30, 24, 0.06, 0.034, 'FernGreen', 'LeafDark', 0.4)
    m.leaf((-0.01, 0.02, 0.05), 160, 24, 0.055, 0.032, 'LeafMid', 'LeafDark', 0.4)


def i_repolho(m, g): cabbagehead(m, 0.115, 'BirchLeaf', 1)


def i_tamara(m, g):
    m.tube([(0, 0, 0.2), (0.01, 0, 0.14), (0, 0, 0.03)], [0.007, 0.006, 0.004], 5, 'Gold')
    for k in range(14):
        a, z = k * 2.4, 0.16 - k * 0.0105
        m.ball((math.cos(a) * 0.026, math.sin(a) * 0.026, z), (0.0155, 0.0155, 0.023), ('ClothBrown', 'Brick', 'CharLeatherDark')[k % 3], 6, 4)


def i_melancia(m, g):
    watermelon(m, 0.15, 1)
    m.tube([(0.185, 0, 0.13), (0.215, 0, 0.15), (0.21, 0.02, 0.17)], 0.006, 4, 'CropGreen')


def i_cacto_fruta(m, g):
    for x, y, a, s in ((-0.03, 0, -12, 1), (0.034, 0.01, 14, 0.92)):
        with m.em(at(x, y, 0, 0, a, 0, s)):
            prickly(m, 0.034, 1)
            for k in range(7): m.ball((math.cos(k * 2.4) * 0.032, math.sin(k * 2.4) * 0.032, 0.02 + k * 0.006), 0.0028, 'PlasterCream', 4, 2)


def i_cogumelo_lume(m, g): cogs(m, g, 1)


def cogs(m, g, fine):
    for x, y, h, r, a in ((0, 0, 0.15, 0.05, 4), (0.045, 0.01, 0.1, 0.034, 16), (-0.03, 0.03, 0.08, 0.03, -14)):
        with m.em(at(x, y, 0, 0, a)):
            with g.em(at(x, y, 0, 0, a)): lume(m, g, h, r, fine)
    m.ball((0, 0.01, 0), (0.045, 0.04, 0.012), 'CavernMoss', 8, 3)


def i_raiz_cristal(m, g):
    crystal(m, g, 0.19, 0.027, 1)
    m.tube([(0, 0, 0.02), (0.01, 0, -0.03), (-0.01, 0.01, -0.08)], [0.024, 0.014, 0.002], 6, 'DeepBlue')
    for k in range(3): m.tube([(0, 0, 0), (math.cos(k * 2.1) * 0.03, math.sin(k * 2.1) * 0.03, -0.035)], [0.008, 0.0015], 4, 'LabTeal')


def i_laranja(m, g):
    with m.em(at(0, 0, 0.054)): citrus(m, 0.056, 1)
    m.leaf((0, 0, 0.108), 40, 22, 0.058, 0.03, 'LeafMid', 'LeafDark', 0.5, 3)


icones = {'trigo': lambda m, g: ear(m, 0.05, 0.0085, 'Hay', 0), 'cenoura': lambda m, g: carrot(m, 0.05, 0.011, 0), 'batata': None, 'tomate': lambda m, g: tomato(m, 0.02, 0), 'milho': lambda m, g: cob(m, 0.046, 0.012, 0), 'abobora': lambda m, g: pumpkin(m, 0.022, 0), 'cebola': lambda m, g: onion(m, 0.017, 0), 'alface': lambda m, g: lettucehead(m, 0.025, 0), 'morango': lambda m, g: strawberry(m, 0.018, 0), 'pimenta': lambda m, g: pepper(m, 0.05, 0), 'girassol': lambda m, g: sunhead(m, 0.027, 0), 'arroz': lambda m, g: ear(m, 0.048, 0.008, 'PlasterCream', 0), 'cana': lambda m, g: m.tube([(0, 0, -0.025), (0, 0, 0), (0, 0, 0.028)], [0.007, 0.0085, 0.007], 6, 'BirchLeaf'), 'mandioca': lambda m, g: cassava(m, 0.055, 0.009, 0), 'cafe': lambda m, g: cherry(m, 0.013, 'Red', 0), 'abacaxi': lambda m, g: pineapple(m, 0.013, 0), 'beterraba': lambda m, g: beet(m, 0.018, 0), 'mirtilo': lambda m, g: cherry(m, 0.016, 'ClothBlue', 0), 'repolho': lambda m, g: cabbagehead(m, 0.022, 'BirchLeaf', 0), 'melancia': lambda m, g: watermelon(m, 0.02, 0), 'cacto_fruta': lambda m, g: prickly(m, 0.015, 0), 'cogumelo_lume': lambda m, g: lume(m, g, 0.045, 0.017, 0), 'raiz_cristal': lambda m, g: crystal(m, g, 0.045, 0.008, 0)}
graos = {'trigo': 'Hay', 'cenoura': 'ClothBrown', 'tomate': 'PlasterCream', 'milho': 'Gold', 'abobora': 'PlasterCream', 'cebola': 'ClothBlack', 'alface': 'OldBone', 'morango': 'PlasterOchre', 'pimenta': 'PlasterCream', 'girassol': 'ClothGray', 'arroz': 'Canvas', 'cafe': 'BirchLeaf', 'beterraba': 'ClothBrown', 'mirtilo': 'Brick', 'repolho': 'BarkDark', 'melancia': 'ClothBlack', 'cogumelo_lume': 'LumeTeal', 'raiz_cristal': 'GeodePink'}
panos = ['ClothRed', 'PaintGreen', 'ClothBlue', 'ClothOrange', 'LabTeal', 'ClothYellow', 'Velvet', 'RoofBlue']


def saquinho(name):
    def draw(m, g):
        band = panos[list(graos).index(name) % len(panos)]
        fold = lambda p, s, u: Vector((p.x * (1 + 0.05 * math.cos(s * 6) * u), p.y * (1 + 0.05 * math.cos(s * 6) * u), p.z))
        m.lathe([(0.03, 0), (0.05, 0.012), (0.055, 0.045), (0.043, 0.082), (0.036, 0.094), (0.05, 0.112), (0.053, 0.117), (0.046, 0.117), (0.036, 0.104), (0, 0.101)], 14, lambda i, j: band if i == 3 else graos[name] if i == 8 else 'Canvas' if i < 3 else 'Rope' if i == 4 else 'PlasterCream', fold)
        for k in range(8): m.ball((math.cos(k * 2.4) * 0.006 * (k % 5 + 0.4), math.sin(k * 2.4) * 0.006 * (k % 5 + 0.4), 0.106), (0.0075, 0.0055, 0.0048), graos[name], 5, 3)
        m.ball((0, -0.053, 0.046), (0.03, 0.006, 0.031), 'ClothWhite', 10, 4)
        pose = at(0, -0.0585, 0.046 + (0.022 if name in ('cenoura', 'pimenta') else -0.02 if name not in ('tomate', 'cebola', 'morango', 'cafe', 'beterraba', 'mirtilo', 'girassol') else 0), 90 if name == 'girassol' else 0, s=(0.8, 0.35, 0.82) if name != 'girassol' else 0.85)
        with m.em(pose):
            with g.em(pose): icones[name](m, g)
    return draw


def vaso(m, top=0.1, r=0.055):
    m.lathe([(r * 0.68, 0), (r, top * 0.82), (r * 1.14, top * 0.82), (r * 1.14, top), (r * 0.94, top), (r * 0.9, top * 0.9), (0, top * 0.92)], 12, lambda i, j: 'Soil' if i >= 5 else 'Clay' if i != 2 else 'Brick')


def muda(name):
    def draw(m, g):
        vaso(m)
        rnd = random.Random(name)
        with m.em(at(0, 0, 0.09)):
            m.tube([(0, 0, 0), (0.004, 0, 0.09), (0, 0, 0.16)], [0.006, 0.005, 0.003], 5, 'BarkLight')
            if name == 'banana':
                for i in range(5): m.leaf((0, 0, 0.1), i * 72, 52, 0.17, 0.06, 'LeafLight' if i % 2 else 'LeafMid', 'CropGreen', 0.9, 3)
            elif name == 'tamara':
                for i in range(7): m.leaf((0, 0, 0.1), i * 51, 50, 0.19, 0.022, 'PalmLeaf', 'FernGreen', 1.0, 3)
            else:
                for i in range(9): m.leaf((0, 0, 0.05 + i * 0.013), i * 137, 30, 0.075, 0.042, {'maca': 'LeafLight', 'laranja': 'LeafDark', 'cacau': 'JungleLeafLight'}.get(name, 'LeafMid') if i % 2 else 'LeafMid', 'LeafDark', 0.5)
        m.box((0.075, -0.02, 0.15), (0.006, 0.01, 0.14), 'WoodLight', 20)
        m.box((0.075, -0.028, 0.2), (0.062, 0.007, 0.05), 'PlasterCream', 20)
        fruits = {'maca': lambda: appleball(m, 0.016, 0), 'laranja': lambda: citrus(m, 0.016, 0), 'banana': lambda: bananahand(m, 0.03, 0), 'tamara': lambda: m.ball((0, 0, 0), (0.01, 0.01, 0.016), 'Brick', 6, 4), 'cacau': lambda: cocoa(m, 0.035, 0)}
        with m.em(at(0.073, -0.034, 0.217 if name == 'cacau' else 0.19 if name == 'banana' else 0.2, s=(1, 0.5, 1))): fruits[name]()
    return draw


def s_batata(m, g):
    with m.em(at(0, 0, 0.038)): potato(m, 0.045, 1, 2)
    for k, (x, y) in enumerate(((0.01, 0.0), (-0.03, 0.01), (0.035, -0.01))):
        m.tube([(x, y, 0.065), (x * 1.2, y, 0.095)], [0.006, 0.004], 5, 'BirchLeaf')
        for i in range(2): m.leaf((x * 1.2, y, 0.093), 180 * i + k * 50, 36, 0.032, 0.018, 'LeafLight', 'LeafMid', 0.3, 1)


def s_mandioca(m, g):
    for x, y, z, l in ((-0.024, 0, 0.018, 0.19), (0.024, 0, 0.018, 0.2), (0, 0, 0.055, 0.185)):
        with m.em(at(x, -l / 2, z, -90)):
            m.tube([(0, 0, l * k / 6) for k in range(7)], [0.0185 if k % 2 else 0.016 for k in range(7)], 8, lambda k, j: 'BarkLight' if k % 2 else 'ClothBrown')
            m.ball((0, 0, l), (0.012, 0.012, 0.003), 'PlasterCream', 7, 2)
            m.ball((0, 0, 0), (0.012, 0.012, 0.003), 'PlasterCream', 7, 2)
    for y in (-0.05, 0.05): m.tube([(0.052 * math.cos(t * tau / 9), y, 0.033 + 0.045 * math.sin(t * tau / 9)) for t in range(10)], 0.005, 4, 'Rope')


def s_cana(m, g):
    for x, a in ((-0.024, -6), (0.02, 7)):
        with m.em(at(x, 0, 0, 0, a)):
            m.tube([(0, 0, 0.03 * k) for k in range(6)], [0.016 if k % 2 else 0.014 for k in range(6)], 7, lambda k, j: 'BirchLeaf' if k % 2 else 'CropGreen')
            for k in range(2): m.leaf((0, 0, 0.06 + k * 0.06), 90 + 180 * k, 58, 0.11, 0.016, 'LeafLight', 'LeafMid', 0.5)


def s_abacaxi(m, g):
    m.lathe([(0, 0), (0.024, 0.004), (0.03, 0.022), (0.02, 0.04), (0, 0.042)], 10, lambda i, j: 'PlasterOchre' if (i + j) % 2 else 'Gold')
    m.rosette((0, 0, 0.03), 8, 0.14, 0.024, 50, ['LeafMid', 'FernGreen'], 'LeafDark', 0.4, 2)
    m.rosette((0, 0, 0.034), 5, 0.15, 0.022, 76, ['LeafLight', 'LeafMid'], 'LeafDark', 0.3, 2, 20)


def s_cacto(m, g):
    vaso(m, 0.075, 0.05)
    m.ball((0, 0, 0.14), (0.05, 0.015, 0.07), lambda i, j: 'Cactus' if (i * 2 + j) % 5 else 'PricklyPear', 10, 7)
    m.ball((0.045, 0, 0.19), (0.026, 0.011, 0.034), 'PricklyPear', 8, 5)
    for k in range(10): m.ball((math.sin(k * 2.4) * 0.034, -0.014, 0.1 + k * 0.009), 0.0024, 'PlasterCream', 4, 2)


def couro(m, g):
    n = 20
    rim = [(0.15 + 0.026 * math.cos(tau * i / n * 4 + 0.4) + 0.012 * math.cos(tau * i / n * 7)) for i in range(n)]
    pts, faces, colors = [], [], []
    for z, k in ((0.012, 1), (0.006, 1.03), (0, 1)):
        for i in range(n):
            a = tau * i / n
            pts.append((math.cos(a) * rim[i] * k * 1.1, math.sin(a) * rim[i] * k * 0.9, z + 0.014 * max(0, math.sin(a * 3))))
    top = len(pts)
    pts += [(math.cos(tau * i / n) * rim[i] * 0.55, math.sin(tau * i / n) * rim[i] * 0.5, 0.018) for i in range(n)] + [(0, 0, 0.02)]
    for i in range(n):
        j = (i + 1) % n
        faces += [(i, j, top + j, top + i), (top + i, top + j, top + n), (n + i, n + j, j, i), (2 * n + i, 2 * n + j, n + j, n + i)]
        colors += ['Leather' if i % 5 else 'ClothBrown', 'SkinDark' if i % 6 == 0 else 'Leather', 'CharLeatherDark', 'CharLeatherDark']
    faces.append(tuple(reversed(range(2 * n, 3 * n))))
    colors.append('SkinDark')
    m.add(pts, faces, colors)


def la(m, g):
    m.ball((0, 0, 0.07), (0.074, 0.074, 0.07), 'ClothWhite', 12, 8)
    for k in range(7):
        with m.em(at(0, 0, 0.07, k * 47, k * 31, k * 20)): m.tube([(math.cos(tau * t / 14) * (0.0745 - abs(k - 3) * 0.004), math.sin(tau * t / 14) * (0.0745 - abs(k - 3) * 0.004), (k - 3) * 0.011) for t in range(15)], 0.0065, 4, 'PlasterCream' if k % 2 else 'ClothWhite')
    m.tube([(0.06, -0.03, 0.03), (0.1, -0.05, 0.008), (0.14, -0.02, 0.007), (0.15, 0.03, 0.007)], 0.006, 5, 'ClothWhite')


def pena(m, g):
    m.tube([(0, 0, 0), (0.004, 0, 0.1), (0.016, 0, 0.22)], [0.0035, 0.0028, 0.001], 5, 'PlasterCream')
    for s in (-1, 1):
        edge = [(0.002, 0.05), (0.022, 0.056), (0.033, 0.085), (0.035, 0.12), (0.032, 0.155), (0.022, 0.19), (0.0, 0.228)]
        rows = [(0.004 * min(1, z / 0.1) + 0.012 * max(0, z - 0.1) / 0.12, z) for _, z in edge]
        pts = []
        for (w, z), (x, _) in zip(edge, rows): pts += [(x, -0.0022, z), (x, 0.0022, z), (x + s * w, 0.006, z - (0.014 if w > 0.01 else 0))]
        faces, colors = [], []
        for k in range(len(edge) - 1):
            p, q = k * 3, k * 3 + 3
            tone = 'ClothWhite' if k < 3 else 'SteelGrayLight' if k == 3 else 'ClothGray'
            faces += [(p, p + 2, q + 2, q), (p + 2, p + 1, q + 1, q + 2), (p + 1, p, q, q + 1)]
            colors += [tone] * 3
        faces += [(0, 1, 2), (18, 20, 19)]
        m.add(pts, faces, colors + ['ClothWhite', 'ClothGray'])


def leite(m, g):
    m.lathe([(0.032, 0), (0.038, 0.006), (0.039, 0.1), (0.03, 0.128), (0.017, 0.15), (0.017, 0.166), (0.021, 0.168), (0.021, 0.177), (0, 0.177)], 14, lambda i, j: 'ClothWhite' if i < 5 else 'ClothBlue' if i > 5 else 'PlasterCream')
    m.lathe([(0.0398, 0.035), (0.0402, 0.036), (0.0402, 0.083), (0.0398, 0.084)], 14, 'PlasterSky')
    for x, z, r in ((-0.008, 0.062, 0.013), (0.014, 0.05, 0.009), (0.008, 0.072, 0.007)): m.ball((x, -0.0395, z), (r, 0.0025, r * 0.8), 'ClothBlack', 8, 3)


def ovo(m, g): m.lathe([(0, 0), (0.013, 0.003), (0.0235, 0.014), (0.0265, 0.029), (0.021, 0.048), (0.011, 0.06), (0, 0.064)], 14, 'PlasterPeach')


def trufa(m, g):
    bump = lambda p, s, u: p * (1 + 0.09 * math.sin(s * 5 + u * 9) + 0.07 * math.cos(s * 3 - u * 13))
    m.ball((-0.01, 0, 0.034), (0.042, 0.038, 0.034), lambda i, j: 'CharLeatherDark' if (i + j * 2) % 5 else 'ClothBrown', 13, 9, bump)
    with m.em(at(0.045, -0.02, 0.018, 78, 0, 30)):
        m.lathe([(0, -0.004), (0.027, -0.004), (0.028, 0.003), (0, 0.003)], 11, lambda i, j: 'SkinDark' if i == 2 else 'CharLeatherDark')
        for k in range(5): m.box((math.cos(k * 1.9) * 0.011, math.sin(k * 1.9) * 0.011, 0.0032), (0.017, 0.0022, 0.0016), 'PlasterCream', k * 57)


def gordura(m, g):
    pts = [(-0.07, -0.045, 0), (0.07, -0.045, 0), (0.075, 0.045, 0), (-0.07, 0.045, 0), (-0.066, -0.04, 0.05), (0.064, -0.042, 0.055), (0.068, 0.04, 0.05), (-0.064, 0.04, 0.056)]
    m.add(pts, [(3, 2, 1, 0), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], ['PlasterPeach', 'PlasterCream', 'PlasterPeach', 'PlasterCream', 'PlasterPeach', 'PlasterCream'])
    m.box((0, 0, 0.001), (0.15, 0.097, 0.012), 'CharFurDark')
    for x in (-0.03, 0.03): m.box((x, 0, 0.027), (0.007, 0.092, 0.061), 'Rope')
    m.ball((0.03, 0, 0.06), (0.012, 0.014, 0.008), 'Rope', 6, 4)


def frasco(m, g, r, tall, liquid, cap, label=None, glows=False):
    m.lathe([(r * 0.86, 0), (r, tall * 0.06), (r, tall * 0.16)], 12, 'ClothWhite')
    (g if glows else m).lathe([(r * 0.99, tall * 0.15), (r * 1.0, tall * 0.5), (r * 0.99, tall * 0.62)], 12, liquid)
    m.lathe([(r, tall * 0.61), (r * 0.9, tall * 0.7), (r * 0.5, tall * 0.78), (r * 0.5, tall * 0.84)], 12, 'ClothWhite')
    m.lathe([(r * 0.6, tall * 0.82), (r * 0.6, tall * 0.97), (r * 0.5, tall), (0, tall)], 10, cap)


def veneno(m, g):
    frasco(m, g, 0.036, 0.13, lambda i, j: 'VenomLime' if (i + j) % 3 else 'VenomLimeLight', 'BarkLight')
    m.ball((0, -0.036, 0.05), (0.018, 0.0035, 0.018), 'PlasterCream', 9, 3)
    m.ball((0, -0.039, 0.054), (0.0095, 0.002, 0.009), 'ClothBlack', 7, 3)
    for s in (-1, 1): m.ball((0.0038 * s, -0.041, 0.054), (0.002, 0.001, 0.0025), 'PlasterCream', 5, 2)
    m.box((0, -0.039, 0.044), (0.008, 0.003, 0.006), 'ClothBlack')


def dente(m, g):
    pts = [(-0.034, 0.008, 0.018), (0.034, 0.008, 0.018), (0.02, 0.006, 0.055), (0.012, 0, 0.11), (-0.02, 0.006, 0.055), (0, -0.012, 0.022), (0.002, -0.011, 0.055), (0, 0.013, 0.022), (0.002, 0.011, 0.055)]
    m.add(pts, [(0, 5, 6, 4), (5, 1, 2, 6), (4, 6, 3), (6, 2, 3), (7, 0, 4, 8), (1, 7, 8, 2), (8, 4, 3), (2, 8, 3), (0, 7, 1, 5)], ['ClothWhite', 'Bone', 'ClothWhite', 'Bone', 'Bone', 'ClothWhite', 'Bone', 'ClothWhite', 'OldBone'])
    for s in (-1, 1): m.ball((0.02 * s, 0, 0.014), (0.019, 0.013, 0.016), 'OldBone', 8, 5)
    for s in (-1, 1):
        for k in range(4): m.ball((0.029 * s - (k * 0.0045 * s) + k * 0.001, 0.004, 0.027 + k * 0.012), (0.004, 0.0035, 0.005), 'Bone', 4, 2)


def caranguejo(m, g):
    for s, x in ((1, 0.045), (-1, -0.045)):
        with m.em(at(x, 0.0, 0.024, 0, 0, 24 * s)):
            m.ball((0, 0.03, 0), (0.032, 0.045, 0.022), lambda i, j: 'CrabRed' if (i + j) % 4 else 'CrabShell', 10, 6)
            m.leaf((0.013 * s, 0.058, 0.002), -14 * s, 6, 0.105, 0.05, 'CrabRed', 'CrabShell', 0.1, 2, 0.1, 0.018)
            m.leaf((-0.018 * s, 0.056, 0.0), 26 * s, 4, 0.082, 0.036, 'CrabShell', 'CrabRed', 0.1, 2, 0.1, 0.013)
            m.tube([(0, 0, 0), (0, -0.028, -0.004)], [0.016, 0.013], 8, 'CrabRed')
            m.ball((0, -0.036, -0.004), (0.015, 0.014, 0.0135), 'ClothWhite', 8, 4)


def gosma(m, g):
    frasco(m, g, 0.04, 0.115, lambda i, j: 'LumeCyan' if (i * 2 + j) % 3 else 'LumeTeal', 'MetalDark', None, True)
    for k in range(4): g.ball((math.cos(k * 2.1) * 0.041, math.sin(k * 2.1) * 0.041, 0.03 + k * 0.012), 0.006, 'LumeWhite', 6, 4)


def geodo(m, g):
    n = 12
    bump = lambda p, s, u: Vector((p.x * (1 + 0.06 * math.sin(s * 5)), p.y * (1 + 0.06 * math.cos(s * 4)), p.z))
    m.lathe([(0, 0), (0.05, 0.008), (0.088, 0.036), (0.098, 0.066), (0.088, 0.07), (0.07, 0.045), (0.04, 0.028), (0, 0.024)], n, lambda i, j: 'SlateRock' if i < 2 and (i + j) % 3 else 'SlateDark' if i < 4 else 'GeodePurple', bump)
    for k in range(17):
        a, r = k * 2.4, 0.014 + 0.0155 * math.sqrt(k)
        with m.em(at(math.cos(a) * r, math.sin(a) * r, 0.022 + r * r * 4.5, math.sin(a) * 26, -math.cos(a) * 26, k * 40)): m.lathe([(0.009, 0), (0.009, 0.014), (0, 0.027 + 0.008 * (k % 3))], 5, 'GeodePink' if k % 3 == 0 else 'GeodePurple' if k % 3 == 1 else 'LumeViolet')


def feno(m, g):
    rnd = random.Random(4)
    nx, ny, nz = 6, 4, 3
    m.box((0, 0, 0.085), (0.3, 0.17, 0.165), 'Hay')
    for k in range(46):
        side = k % 5
        u, v = rnd.random() - 0.5, rnd.random() - 0.5
        p = [(u * 0.28, -0.085, 0.085 + v * 0.15), (u * 0.28, 0.085, 0.085 + v * 0.15), (0.15, u * 0.15, 0.085 + v * 0.15), (-0.15, u * 0.15, 0.085 + v * 0.15), (u * 0.28, v * 0.15, 0.168)][side]
        spin = (180, 0, -90, 90, rnd.random() * 360)[side]
        m.leaf(p, spin + rnd.random() * 80 - 40, rnd.random() * 50 - 15, 0.045 + rnd.random() * 0.03, 0.009, 'HayDark' if k % 3 == 0 else 'Gold' if k % 7 == 0 else 'Hay', None, 0.2, 1)
    for x in (-0.07, 0.07): m.tube([(x, -0.089, 0.0), (x, -0.09, 0.168), (x, 0.0, 0.172), (x, 0.09, 0.168), (x, 0.089, 0.0)], 0.005, 4, 'ClothRed')


def adubo(m, g):
    fold = lambda p, s, u: Vector((p.x * (1 + 0.05 * math.cos(s * 5 + 1)), p.y * (1 + 0.06 * math.cos(s * 4)), p.z))
    m.lathe([(0.07, 0), (0.096, 0.02), (0.1, 0.09), (0.085, 0.17), (0.092, 0.195), (0.098, 0.2), (0.084, 0.2), (0.072, 0.18), (0.04, 0.196), (0, 0.205)], 14, lambda i, j: 'RootDark' if i == 7 else 'Soil' if i > 7 else 'Rope' if (i + j) % 6 == 0 else 'Canvas', fold)
    m.ball((0, -0.098, 0.1), (0.05, 0.008, 0.05), 'PaintGreen', 12, 4)
    for s in (-1, 1): m.leaf((0, -0.108, 0.085), -50 * s, 64, 0.045, 0.024, 'LeafLight', 'LeafMid', 0.2, 2)
    with m.em(at(0.1, -0.06, 0.0)): m.ball((0, 0, 0.008), (0.045, 0.035, 0.022), lambda i, j: 'RootDark' if (i + j) % 3 else 'Soil', 9, 4)
    m.rosette((0.1, -0.06, 0.026), 2, 0.035, 0.02, 34, ['LeafLight'], None, 0.3, 1)


def enxada(m, g):
    m.tube([(0, 0.004, 0), (0, 0, 0.3), (0, -0.006, 0.7), (0, 0.004, 1.1), (0, 0, 1.3)], [0.019, 0.0165, 0.0165, 0.017, 0.0195], 9, lambda i, j: 'WoodLight' if (i * 3 + j) % 7 else 'BarkLight')
    m.ball((0, 0.004, 0.0), (0.021, 0.021, 0.014), 'WoodDark', 9, 4)
    m.lathe([(0.0225, 1.19), (0.0245, 1.2), (0.0245, 1.27), (0.0225, 1.28)], 10, 'MetalDark')
    m.tube([(0, 0.0, 1.24), (0, -0.055, 1.265), (0, -0.1, 1.24)], [0.016, 0.014, 0.012], 7, 'MetalDark')
    top, low = 0.055, 0.092
    pts = []
    for y, z, w, t in ((-0.085, 1.262, top, 0.007), (-0.135, 1.205, 0.078, 0.006), (-0.165, 1.13, low, 0.004), (-0.178, 1.06, low * 0.97, 0.0008)):
        for s in (-1, 1): pts += [(s * w, y - t, z), (s * w, y + t, z)]
    faces, colors = [], []
    for k in range(3):
        a, b = k * 4, k * 4 + 4
        edge = 'MetalLight' if k == 2 else 'SteelGrayLight' if k == 1 else 'MetalDark'
        faces += [(a, a + 2, b + 2, b), (a + 3, a + 1, b + 1, b + 3), (a + 1, a, b, b + 1), (a + 2, a + 3, b + 3, b + 2)]
        colors += [edge] * 4
    faces += [(1, 3, 2, 0), (12, 14, 15, 13)]
    colors += ['MetalDark', 'MetalLight']
    m.add(pts, faces, colors)


def regador(m, g):
    m.lathe([(0.1, 0), (0.108, 0.008), (0.102, 0.016), (0.096, 0.17), (0.1, 0.178), (0.1, 0.188), (0.088, 0.188), (0.086, 0.176), (0, 0.174)], 16, lambda i, j: 'MetalDark' if i in (1, 4, 5) else 'WaterShallow' if i >= 7 else 'PaintGreen')
    m.lathe([(0.1005, 0.082), (0.104, 0.086), (0.104, 0.1), (0.1, 0.104)], 16, 'Gold')
    with m.em(Matrix.Identity(4)):
        m.tube([(0, -0.085, 0.045), (0, -0.15, 0.085), (0, -0.235, 0.205)], [0.026, 0.021, 0.0155], 9, 'PaintGreen')
        with m.em(at(0, -0.232, 0.2, 52)): m.lathe([(0.016, 0), (0.046, 0.04), (0.049, 0.044), (0.047, 0.05), (0, 0.056)], 12, lambda i, j: 'Gold' if i >= 2 else 'PaintGreen')
    m.tube([(0, 0.09, 0.05), (0, 0.16, 0.08), (0, 0.172, 0.15), (0, 0.13, 0.215), (0, 0.04, 0.262), (0, -0.045, 0.25), (0, -0.085, 0.185)], 0.0105, 7, 'MetalDark')


def tesoura(m, g):
    for s in (-1, 1):
        pts = [(0.006 * s, 0.003 * s, 0.14), (0.036 * s, 0.003 * s, 0.15), (0.024 * s, 0.002 * s, 0.25), (0.002 * s, 0.001 * s, 0.33), (-0.008 * s, 0.002 * s, 0.22)]
        t = 0.0045
        n = len(pts)
        both = [(x, y * 1.6 - t / 2, z) for x, y, z in pts] + [(x, y * 1.6 + t / 2, z) for x, y, z in pts]
        m.add(both, [tuple(range(n)), tuple(reversed(range(n, 2 * n)))] + [(i, n + i, n + (i + 1) % n, (i + 1) % n) for i in range(n)], ['SteelGrayLight', 'SteelGrayLight'] + ['MetalLight'] * n)
        m.tube([(0.02 * s, 0, 0.15), (0.042 * s, 0, 0.1), (0.04 * s, 0, 0.045), (0.022 * s, 0, 0.01), (0, 0, 0.0)], [0.0075, 0.0085, 0.0095, 0.0085, 0.008], 7, lambda i, j: 'ClothRed' if i in (1, 2) else 'MetalDark')


def balde(m, g):
    n = 14
    m.lathe([(0.088, 0), (0.092, 0.01), (0.118, 0.2), (0.122, 0.212), (0.108, 0.212), (0.084, 0.03), (0, 0.03)], n, lambda i, j: ('WoodLight', 'PlankLight', 'BarkLight')[j % 3] if i != 3 else 'WoodLight')
    for z, r in ((0.045, 0.1), (0.155, 0.1145)): m.lathe([(r - 0.002, z), (r + 0.0035, z + 0.002), (r + 0.0055, z + 0.02), (r + 0.0005, z + 0.022)], n, 'MetalDark')
    for s in (-1, 1): m.box((0.12 * s, 0, 0.205), (0.012, 0.04, 0.05), 'MetalDark')
    m.tube([(0.125 * math.cos(tau * t / 20), 0, 0.212 + 0.125 * math.sin(tau * t / 20)) for t in range(11)], 0.0055, 6, 'MetalDark')
    m.tube([(0.04, 0, 0.331), (0, 0, 0.338), (-0.04, 0, 0.331)], [0.012, 0.0135, 0.012], 8, 'WoodDark')


def laco(m, g):
    for k in range(4):
        r = 0.115 - 0.012 * (k % 2) + 0.004 * k
        m.tube([(math.cos(tau * t / 20) * r, math.sin(tau * t / 20) * r * 0.94, 0.012 + k * 0.014 + 0.004 * math.sin(t * 1.9 + k)) for t in range(21)], 0.0088, 6, lambda i, j: 'Rope' if (i + j + k) % 3 else 'HayDark')
    m.ball((0.115, 0, 0.036), (0.022, 0.027, 0.034), 'ClothRed', 9, 6)
    m.tube([(0.115, 0.02, 0.05), (0.17, 0.07, 0.03), (0.2, 0.02, 0.012), (0.19, -0.07, 0.009), (0.14, -0.13, 0.009)], 0.0088, 6, lambda i, j: 'Rope' if (i + j) % 3 else 'HayDark')
    m.ball((0.138, -0.134, 0.01), (0.014, 0.014, 0.012), 'HayDark', 7, 4)


def sela(m, g):
    nx, ny = 10, 10
    def surf(u, v, lift=0.0):
        a = (u - 0.5) * 2
        b = (v - 0.5) * 2
        rise = 0.085 * max(0, b) ** 2.2 + 0.075 * max(0, -b) ** 2.4
        width = 0.2 - 0.045 * (1 - abs(b)) 
        angle = a * 1.32
        return Vector((math.sin(angle) * width, b * 0.235, 0.27 + rise * math.cos(angle) ** 2 - (1 - math.cos(angle)) * 0.24 + lift * math.cos(angle))) + Vector((math.sin(angle) * lift, 0, 0))
    def sheet(a0, a1, b0, b1, lift, thick, color, edge):
        pts, faces, colors = [], [], []
        for t in (lift + thick, lift):
            for j in range(ny + 1):
                for i in range(nx + 1): pts.append(surf(a0 + (a1 - a0) * i / nx, b0 + (b1 - b0) * j / ny, t))
        w = nx + 1
        off = w * (ny + 1)
        for j in range(ny):
            for i in range(nx):
                a = j * w + i
                faces += [(a, a + 1, a + w + 1, a + w), (off + a + w, off + a + w + 1, off + a + 1, off + a)]
                colors += [color(i, j) if callable(color) else color, edge]
        rim = [i for i in range(w)] + [j * w + nx for j in range(1, ny + 1)] + [ny * w + i for i in range(nx - 1, -1, -1)] + [j * w for j in range(ny - 1, 0, -1)]
        for k in range(len(rim)):
            a, b = rim[k], rim[(k + 1) % len(rim)]
            faces.append((b, a, off + a, off + b))
            colors.append(edge)
        m.add(pts, faces, colors)
    sheet(-0.02, 1.02, 0.0, 1.0, -0.014, 0.012, lambda i, j: 'ClothRed' if i not in (0, 9) and j not in (0, 9) else 'Gold', 'Velvet')
    sheet(0.13, 0.87, 0.1, 0.93, 0.002, 0.02, lambda i, j: 'Leather', 'CharLeatherDark')
    sheet(0.3, 0.7, 0.2, 0.82, 0.02, 0.012, 'ClothBrown', 'CharLeatherDark')
    m.tube([(0, -0.175, 0.32), (0, -0.205, 0.38), (0, -0.215, 0.405)], [0.024, 0.015, 0.016], 8, 'CharLeatherDark')
    m.ball((0, -0.216, 0.415), (0.027, 0.027, 0.013), 'ClothBrown', 10, 5)
    for s in (-1, 1):
        m.box((0.19 * s, -0.02, 0.075), (0.009, 0.034, 0.17), 'CharLeatherDark')
        m.tube([(0.192 * s, -0.055, -0.06), (0.192 * s, -0.045, 0.005), (0.192 * s, -0.02, 0.022), (0.192 * s, 0.005, 0.005), (0.192 * s, 0.015, -0.06)], 0.0065, 6, 'Brass')
        m.box((0.192 * s, -0.02, -0.063), (0.05, 0.085, 0.011), 'Brass')
    m.points = [p - Vector((0, 0, 0.3)) for p in m.points]


ferramentas = ('enxada', 'regador', 'tesoura_tosa', 'balde', 'laco', 'sela')
itens = {}
for name, f in list(globals().items()):
    if name.startswith('i_'): itens[name[2:]] = f
for name in graos: itens['semente_' + name] = saquinho(name)
for name in ('maca', 'laranja', 'banana', 'tamara', 'cacau'): itens['semente_' + name] = muda(name)
itens.update(batata_semente=s_batata, semente_mandioca=s_mandioca, semente_cana=s_cana, semente_abacaxi=s_abacaxi, semente_cacto_fruta=s_cacto)
itens.update(couro=couro, la=la, pena=pena, leite=leite, ovo=ovo, trufa=trufa, gordura=gordura, veneno=veneno, dente_tubarao=dente, carne_caranguejo=caranguejo, gosma_lume=gosma, casca_geodo=geodo, feno=feno, adubo=adubo, enxada=enxada, regador=regador, tesoura_tosa=tesoura, balde=balde, laco=laco, sela=sela)


def monta(name):
    m, g = Massa(), Massa()
    itens[name](m, g)
    return [x.obj(n) for x, n in ((m, 'corpo'), (g, 'brilho')) if x.faces], m.size + g.size


def main():
    args = sys.argv[sys.argv.index('--') + 1:]
    chosen = [a for a in args if not a.startswith('-')] or list(itens)
    sizes = {}
    for name in chosen:
        reset()
        objs, sizes[name] = monta(name)
        if name not in ferramentas:
            for o in objs: o.data.transform(turn(0, 0, 180))
        export('ROCA/' + name)
    print('TAMANHOS', sizes)
    if '-semfoto' in args: return
    for page in range(0, len(chosen), 24):
        reset()
        for k, name in enumerate(chosen[page:page + 24]):
            objs, _ = monta(name)
            bpy.context.view_layer.update()
            corners = [o.matrix_world @ Vector(c) for o in objs for c in o.bound_box]
            low = Vector(min(c[i] for c in corners) for i in range(3))
            high = Vector(max(c[i] for c in corners) for i in range(3))
            s = 1.0 / max((high - low).x, (high - low).y, (high - low).z * 0.9)
            for o in objs:
                o.scale = (s, s, s)
                o.location = Vector((-(k % 6) * 1.25, (k // 6) * 0.0, -(k // 6) * 1.35)) - (low + high) / 2 * s
        bpy.context.view_layer.update()
        preview(root + '/shots/roca/itens%d.png' % (page // 24), angles=(20,), pitch=22, size=1500, zoom=1.3)


if __name__ == '__main__': main()
