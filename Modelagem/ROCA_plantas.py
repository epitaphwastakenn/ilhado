import sys
from ROCA_kit import *

spots = {1: [(0, 0)], 2: [(0.0, -0.37), (0.0, 0.37)], 4: [(-0.375, -0.375), (0.375, -0.375), (-0.375, 0.375), (0.375, 0.375)]}


def broto(m, rnd, a='LeafLight', b='LeafMid', s=1.0):
    stem(m, (0, 0, 0.07 * s), 'LeafLight', 0.008 * s)
    for i in range(2): m.leaf((0, 0, 0.065 * s), 180 * i, 28, 0.1 * s, 0.055 * s, a, b, 0.3, 1)
    m.leaf((0, 0, 0.07 * s), 90, 64, 0.075 * s, 0.035 * s, b, a, 0.2, 1)


def capim(m, rnd, s, colors, count=5, tall=0.5, width=0.035, bend=0.6):
    for i in range(count): m.leaf((0, 0, 0), 360 * i / count + rnd.random() * 30, 74 + rnd.random() * 10, tall * s * (0.8 + rnd.random() * 0.4), width, colors[i % len(colors)], None, bend, 2)


def cereal(m, rnd, s, ripe, grain='Hay', tall=0.78):
    blade = ['HayDark', 'Hay'] if ripe else ['LeafMid', 'CropGreen']
    for i in range(3):
        a = rnd.random() * tau
        top = (math.cos(a) * 0.11 * s, math.sin(a) * 0.11 * s, tall * s * (0.9 + rnd.random() * 0.2))
        m.tube([(math.cos(a) * 0.03, math.sin(a) * 0.03, 0), top], [0.007, 0.005], 3, 'HayDark' if ripe else 'LeafMid')
        if s > 0.8:
            with m.em(at(*top, rx=math.sin(a) * -16, ry=math.cos(a) * 16)): ear(m, 0.17, 0.03, grain if ripe else 'CropGreen', 0)
    for i in range(3): m.leaf((0, 0, 0), i * 120 + rnd.random() * 60, 70, 0.48 * s, 0.032, blade[i % 2], None, 0.7, 1)


def trigo(m, g, e, rnd):
    if e == 0: capim(m, rnd, 1, ['LeafLight', 'LeafMid'], 3, 0.15, 0.022, 0.3)
    elif e == 1: capim(m, rnd, 1, ['LeafLight', 'CropGreen'], 5, 0.4, 0.03)
    else: cereal(m, rnd, 1.0 if e == 3 else 0.88, e == 3)


def arroz(m, g, e, rnd):
    if e == 0: capim(m, rnd, 1, ['LeafLight'], 3, 0.16, 0.02, 0.2)
    elif e == 1: capim(m, rnd, 1, ['LeafLight', 'GrassLight'], 5, 0.42, 0.024, 0.4)
    else:
        capim(m, rnd, 1, ['BirchLeaf', 'CropGreen'] if e == 3 else ['LeafMid', 'LeafLight'], 3, 0.58, 0.026, 0.7)
        for i in range(3):
            a = rnd.random() * 360
            with m.em(at(rz=a)):
                m.tube([(0, 0, 0), (0, 0.05, 0.4), (0, 0.16, 0.5)], 0.006, 3, 'CropGreen')
                if e == 3:
                    for k in range(3): m.ball((0.012 * (k % 2 * 2 - 1), 0.15 + k * 0.045, 0.49 - k * 0.055), (0.024, 0.026, 0.042), 'Hay' if k % 2 else 'PlasterCream', 4, 2)


def cenoura(m, g, e, rnd):
    if e == 0: return broto(m, rnd)
    s = (0, 0.55, 0.9, 1.0)[e]
    for i in range(5 if e < 3 else 6):
        a = i * 60 + rnd.random() * 20
        m.leaf((0, 0, 0.02), a, 68, 0.44 * s, 0.13 * s, ('LeafMid', 'FernGreen', 'LeafLight')[i % 3], 'LeafDark', 0.6, 2)
    if e == 3: m.ball((0, 0, 0.025), (0.062, 0.062, 0.06), 'ClothOrange', 7, 4)


def beterraba(m, g, e, rnd):
    if e == 0: return broto(m, rnd, 'LeafMid', 'Velvet')
    s = (0, 0.55, 0.85, 1.0)[e]
    for i in range(6):
        a = i * 60 + rnd.random() * 20
        d = (math.sin(math.radians(-a)) * 0.05 * s, math.cos(math.radians(-a)) * 0.05 * s, 0.14 * s)
        m.tube([(0, 0, 0.02), d], 0.009 * s, 3, 'Berry')
        m.leaf(d, a, 62, 0.3 * s, 0.15 * s, 'LeafDark' if i % 2 else 'LeafMid', 'Velvet', 0.7, 2)
    if e == 3: m.ball((0, 0, 0.02), (0.075, 0.075, 0.065), 'Velvet', 8, 4)


def batata(m, g, e, rnd):
    if e == 0: return broto(m, rnd, 'LeafMid', 'LeafDark')
    s = (0, 0.5, 0.85, 1.0)[e]
    for i in range(3):
        a = i * 120 + rnd.random() * 30
        top = Vector((math.cos(math.radians(a)) * 0.13 * s, math.sin(math.radians(a)) * 0.13 * s, 0.34 * s))
        m.tube([(0, 0, 0), top], 0.012 * s, 3, 'LeafMid')
        m.rosette(top, 4, 0.19 * s, 0.13 * s, 12, ['LeafMid', 'LeafDark'], None, 0.5, 1, a, rnd)
        m.leaf(top * 0.55, a, 20, 0.2 * s, 0.12 * s, 'LeafDark', None, 0.5, 1)
        if e >= 2: m.lathe_flor(top + Vector((0, 0, 0.04)), 0.035, 'White', 'BlossomYellow')
    if e == 3:
        for k in range(3):
            with m.em(at(math.cos(k * 2.2 + 0.5) * 0.17, math.sin(k * 2.2 + 0.5) * 0.17, 0.035, rz=k * 70)): potato(m, 0.055, 0, k)


def flor(self, place, r, petal, heart):
    with self.em(Matrix.Translation(place)):
        for i in range(5): self.leaf((0, 0, 0), i * 72, 24, r, r * 0.75, petal, None, 0.1, 1)
        self.ball((0, 0, r * 0.12), (r * 0.32, r * 0.32, r * 0.2), heart, 5, 2)


Massa.lathe_flor = flor


def tomate(m, g, e, rnd):
    if e == 0: return broto(m, rnd)
    s = (0, 0.5, 0.9, 1.0)[e]
    if e >= 2: m.tube([(0.03, 0, 0), (0.03, 0, 1.0)], 0.014, 4, 'WoodLight')
    m.tube([(0, 0, 0), (0.02, 0.02, 0.4 * s), (-0.01, 0, 0.88 * s)], [0.014, 0.012, 0.007], 4, 'LeafMid')
    for i in range(8 if e > 1 else 5): m.leaf((0, 0, (0.14 + i * 0.1) * s), i * 137, 22, 0.34 * s * (1.15 - i * 0.05), 0.22 * s, ('LeafMid', 'LeafDark', 'LeafLight')[i % 3], None, 0.7, 2 if e < 3 else 1)
    if e == 2:
        for i in range(3): m.lathe_flor((math.cos(i * 2.1) * 0.12, math.sin(i * 2.1) * 0.12, 0.36 + i * 0.15), 0.035, 'BlossomYellow', 'Gold')
    if e == 3:
        for i in range(5):
            with m.em(at(math.cos(i * 2.4) * 0.13, math.sin(i * 2.4) * 0.13, 0.24 + i * 0.13)): tomato(m, 0.056, 0)


def pimenta(m, g, e, rnd):
    if e == 0: return broto(m, rnd)
    s = (0, 0.5, 0.9, 1.0)[e]
    m.tube([(0, 0, 0), (0, 0, 0.3 * s)], 0.014, 4, 'LeafMid')
    for i in range(3):
        a = i * 120
        top = Vector((math.cos(math.radians(a)) * 0.13 * s, math.sin(math.radians(a)) * 0.13 * s, 0.45 * s))
        m.tube([(0, 0, 0.22 * s), top], 0.009, 3, 'LeafMid')
        m.rosette(top, 4, 0.17 * s, 0.085 * s, 30, ['LeafMid', 'JungleLeafLight'], 'LeafDark', 0.5, 1, a, rnd)
        if e == 3:
            for k in range(2):
                with m.em(at(top.x * (1.2 - k * 0.7), top.y * (1.2 - k * 0.7), top.z - 0.04, rz=a + k * 90)): pepper(m, 0.14, 0)
    if e == 2: m.lathe_flor((0, 0, 0.5), 0.035, 'White', 'BirchLeaf')


def milho(m, g, e, rnd):
    if e == 0: return capim(m, rnd, 1, ['LeafLight', 'LeafMid'], 3, 0.18, 0.03, 0.3)
    s = (0, 0.42, 0.85, 1.0)[e]
    ripe = e == 3
    m.tube([(0, 0, 0), (0.01, 0, 1.0 * s), (0, 0, 1.75 * s)], [0.024, 0.019, 0.008], 5, 'CropGreen' if not ripe else 'BirchLeaf')
    for i in range(7 if e > 1 else 5): m.leaf((0, 0, (0.12 + i * 0.2) * s), i * 180 + rnd.random() * 50 - 25, 58, 0.62 * s, 0.085 * (0.6 + 0.4 * s), ('CropGreen', 'LeafMid', 'CropGreen')[i % 3] if not ripe or i > 2 else 'HayDark', None, 1.05, 2)
    if e >= 2:
        for i in range(4): m.leaf((0, 0, 1.68 * s), i * 90, 62, 0.25 * s, 0.018, 'Hay', None, 0.5, 1)
    if ripe:
        for i in range(2):
            with m.em(at(0.03 * (1 - 2 * i), 0, 0.72 + i * 0.26, ry=24 * (1 - 2 * i))): cob(m, 0.24, 0.042, 0)


def abobora(m, g, e, rnd):
    if e == 0: return broto(m, rnd, s=1.5)
    s = (0, 0.5, 0.9, 1.0)[e]
    for k in range(3):
        a = k * 120 + 20
        with m.em(at(rz=a)):
            m.tube([(0, 0, 0.03), (0.28 * s, 0.1 * s, 0.06), (0.58 * s, 0, 0.03)], [0.016, 0.013, 0.007], 4, 'LeafMid')
            for i in range(4):
                p = Vector((0.13 + i * 0.14, 0.06 * (1 if i % 2 else -1), 0)) * s
                m.tube([p, p + Vector((0, 0, 0.17 * s))], 0.008, 3, 'LeafMid')
                m.leaf(p + Vector((0, -0.09 * s, 0.15 * s)), rnd.random() * 90 - 45, 14, 0.34 * s, 0.33 * s, 'LeafMid' if i % 2 else 'LeafDark', None, 0.4, 2)
            if e == 2: m.lathe_flor((0.42 * s, 0.1, 0.1), 0.08, 'ClothOrange', 'Gold')
    if e == 3:
        for x, y, r in ((0.36, -0.3, 0.2), (-0.38, 0.18, 0.23), (0.12, 0.44, 0.15)):
            with m.em(at(x, y, 0.0, rz=x * 300)): pumpkin(m, r, 0)


def melancia(m, g, e, rnd):
    if e == 0: return broto(m, rnd, 'FernGreen', 'LeafMid', 1.4)
    s = (0, 0.5, 0.9, 1.0)[e]
    for k in range(4):
        with m.em(at(rz=k * 90 + 12)):
            m.tube([(0, 0, 0.03), (0.28 * s, 0.08 * s, 0.05), (0.62 * s, 0, 0.03)], [0.013, 0.01, 0.006], 4, 'FernGreen')
            for i in range(4): m.leaf((0.12 * s + i * 0.14 * s, 0, 0.05), (i % 2) * 180 + rnd.random() * 30, 34, 0.3 * s, 0.22 * s, 'FernGreen' if i % 2 else 'JungleLeafLight', 'LeafDark', 0.6, 2)
            if e == 2: m.lathe_flor((0.4 * s, 0.05, 0.1), 0.045, 'BlossomYellow', 'Gold')
    if e == 3:
        for x, y, r, a in ((0.33, -0.28, 0.19, 30), (-0.34, 0.26, 0.21, 110)):
            with m.em(at(x, y, 0, rz=a)): watermelon(m, r, 0)


def cebola(m, g, e, rnd):
    if e == 0: return capim(m, rnd, 1, ['LeafLight', 'LeafMid'], 2, 0.14, 0.018, 0.1)
    s = (0, 0.55, 0.9, 1.0)[e]
    for i in range(5):
        a = i * 72 + rnd.random() * 20
        d = Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0))
        m.tube([(0, 0, 0.02), d * 0.05 * s + Vector((0, 0, 0.26 * s)), d * (0.13 if e < 3 else 0.2) * s + Vector((0, 0, (0.42 if e < 3 else 0.3) * s))], [0.014, 0.012, 0.003], 4, ('LeafMid', 'FernGreen')[i % 2] if e < 3 else ('CropGreen', 'Hay')[i % 2])
    if e >= 2:
        with m.em(at(0, 0, 0.035)): onion(m, 0.055 if e == 2 else 0.085, 0)


def alface(m, g, e, rnd):
    if e == 0: return broto(m, rnd)
    if e == 1: return m.rosette((0, 0, 0.01), 6, 0.13, 0.09, 44, ['LeafLight', 'LeafMid'], 'BirchLeaf', -0.1, 1, 0, rnd, fold=0.4)
    with m.em(at(0, 0, 0.01, s=0.8 if e == 2 else 1)): lettucehead(m, 0.215, 0)


def repolho(m, g, e, rnd):
    if e == 0: return broto(m, rnd, 'CropGreen', 'FernGreen')
    m.rosette((0, 0, 0.01), 6, (0.16, 0.27, 0.31)[e - 1], (0.1, 0.2, 0.23)[e - 1], 30, ['FernGreen', 'PricklyPear'], 'CropGreen', 0.1, 2, 0, rnd, fold=0.35)
    if e >= 2:
        with m.em(at(0, 0, 0.02, s=0.85 if e == 2 else 1.4)): cabbagehead(m, 0.14, 'BirchLeaf', 0)


def morango(m, g, e, rnd):
    if e == 0: return broto(m, rnd)
    s = (0, 0.6, 0.95, 1.0)[e]
    for i in range(6):
        a = i * 60 + rnd.random() * 20
        d = Vector((math.sin(math.radians(-a)), math.cos(math.radians(-a)), 0))
        p = d * 0.09 * s + Vector((0, 0, 0.13 * s))
        m.tube([(0, 0, 0.01), p], 0.006, 3, 'CropGreen')
        for k in (-50, 0, 50): m.leaf(p, a + k, 16, 0.11 * s, 0.085 * s, 'LeafMid' if i % 2 else 'LeafDark', 'LeafLight', 0.4, 1)
    if e == 2:
        for i in range(2): m.lathe_flor((math.cos(i * 2.2) * 0.1, math.sin(i * 2.2) * 0.1, 0.2), 0.04, 'White', 'BlossomYellow')
    if e == 3:
        for i in range(5):
            with m.em(at(math.cos(i * 1.26) * 0.2, math.sin(i * 1.26) * 0.2, 0.075, rx=20)): strawberry(m, 0.042, 0)


def girassol(m, g, e, rnd):
    if e == 0: return broto(m, rnd, s=1.2)
    s = (0, 0.42, 0.86, 1.0)[e]
    m.tube([(0, 0, 0), (0.02, 0, 0.8 * s), (0, -0.05, 1.5 * s)], [0.022, 0.018, 0.014], 5, 'CropGreen')
    for i in range(6): m.leaf((0, 0, (0.18 + i * 0.19) * s), i * 137, 32, 0.32 * s, 0.2 * s, 'LeafMid' if i % 2 else 'LeafDark', 'LeafLight', 0.8, 2)
    if e == 2: m.ball((0, -0.06, 1.5 * s), (0.08, 0.06, 0.09), 'LeafMid', 7, 4)
    if e == 3:
        with m.em(at(0, -0.06, 1.5, rx=68, rz=rnd.random() * 30 - 15)): sunhead(m, 0.25, 0)


def mandioca(m, g, e, rnd):
    if e == 0: return m.tube([(0, 0, 0), (0.02, 0, 0.12)], [0.018, 0.014], 5, 'ClothBrown') or broto(m, rnd)
    s = (0, 0.5, 0.88, 1.0)[e]
    m.tube([(0, 0, 0), (0.03, 0, 0.5 * s), (0, 0.03, 0.95 * s)], [0.022, 0.018, 0.012], 5, 'BarkLight')
    for i in range(6 if e > 1 else 4):
        a = i * 137
        z = (0.45 + i * 0.1) * s
        d = Vector((math.sin(math.radians(-a)), math.cos(math.radians(-a)), 0))
        p = d * 0.2 * s + Vector((0, 0, z + 0.08))
        m.tube([(0, 0, z), p], 0.007, 3, 'Berry')
        for k in (-80, -40, 0, 40, 80): m.leaf(p, a + k, 4, 0.19 * s, 0.05 * s, 'LeafMid' if i % 2 else 'JungleLeafLight', 'LeafDark', 0.5, 1)
    if e == 3:
        for k in range(3):
            with m.em(at(math.cos(k * 2.1) * 0.03, math.sin(k * 2.1) * 0.03, 0.07, 72, 0, k * 120)): cassava(m, 0.24, 0.036, 0)


def cana(m, g, e, rnd):
    if e == 0: return capim(m, rnd, 1, ['LeafLight', 'LeafMid'], 3, 0.24, 0.03, 0.3)
    s = (0, 0.42, 0.85, 1.0)[e]
    for i in range(3):
        a = i * 120 + rnd.random() * 30
        d = Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0))
        h = 1.75 * s * (0.88 + rnd.random() * 0.2)
        path = [d * 0.05 + d * 0.09 * k / 5 + Vector((0, 0, h * k / 5)) for k in range(6)]
        m.tube(path, [0.026 if k % 2 else 0.022 for k in range(6)], 5, lambda k, j: ('BirchLeaf', 'CropGreen')[k % 2] if e < 3 else ('BirchLeaf', 'PlasterOchre')[k % 2])
        for k in range(4): m.leaf(path[5 - k // 2], a + k * 95, 66, 0.62 * s, 0.045, 'LeafMid' if k % 2 else 'CropGreen', None, 1.1, 2)


def arbusto(m, rnd, height, spread, leaf, colors, limbs=4, trunk='BarkLight', rows=3, per=4):
    tips = []
    m.tube([(0, 0, 0), (0, 0, height * 0.5)], [0.028 * height + 0.008, 0.02 * height + 0.006], 5, trunk)
    for i in range(limbs):
        a = i * 360 / limbs + rnd.random() * 30
        d = Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0))
        end = d * spread + Vector((0, 0, height * (0.72 + rnd.random() * 0.25)))
        start = Vector((0, 0, height * (0.15 + 0.28 * (i % 2))))
        m.tube([start, start.lerp(end, 0.55) + Vector((0, 0, height * 0.04)), end], [0.014 * height + 0.005, 0.01 * height + 0.004, 0.004], 4, trunk)
        for k in range(rows):
            p = start.lerp(end, 0.45 + 0.55 * k / max(1, rows - 1))
            tips.append(p)
            m.rosette(p, per, leaf, leaf * 0.5, 20, colors, None, 0.6, 1, a + k * 40, rnd)
    m.rosette((0, 0, height * 0.5), per, leaf * 1.1, leaf * 0.5, 50, colors, None, 0.5, 1, 20, rnd)
    return tips


def cafe(m, g, e, rnd):
    if e == 0: return broto(m, rnd, 'LeafMid', 'LeafDark', 1.3)
    s = (0, 0.5, 0.88, 1.0)[e]
    tips = arbusto(m, rnd, 1.05 * s, 0.33 * s, 0.2 * s, ['LeafDark', 'JungleLeafDark', 'LeafMid'], 5, 'BarkLight', 3, 4)
    for i, p in enumerate(tips):
        if e == 2 and i % 2: m.lathe_flor(p + Vector((0, 0, 0.03)), 0.045, 'White', 'PlasterCream')
        if e == 3:
            for k in range(3):
                with m.em(Matrix.Translation(p + Vector((math.cos(k * 2.1 + i) * 0.045, math.sin(k * 2.1 + i) * 0.045, -0.02)))): cherry(m, 0.025, 'Red' if (i + k) % 4 else 'ClothRed', 0)


def mirtilo(m, g, e, rnd):
    if e == 0: return broto(m, rnd, 'LeafMid', 'FernGreen', 1.1)
    s = (0, 0.5, 0.88, 1.0)[e]
    tips = arbusto(m, rnd, 0.68 * s, 0.3 * s, 0.13 * s, ['FernGreen', 'LeafMid', 'PricklyPear'], 6, 'Brick', 2, 5)
    for i, p in enumerate(tips):
        if e == 2 and i % 2: m.ball(p + Vector((0, 0, -0.02)), (0.02, 0.02, 0.028), 'ClothPink', 5, 3)
        if e == 3:
            for k in range(3):
                with m.em(Matrix.Translation(p + Vector((math.cos(k * 2.1 + i) * 0.05, math.sin(k * 2.1 + i) * 0.05, 0.0)))): cherry(m, 0.032, 'ClothBlue' if (i + k) % 3 else 'ClothNavy', 0)


def cacau(m, g, e, rnd):
    if e == 0: return broto(m, rnd, 'JungleLeafLight', 'Brick', 1.8)
    s = (0, 0.5, 0.88, 1.0)[e]
    arbusto(m, rnd, 2.0 * s, 0.55 * s, 0.34 * s, ['JungleLeafDark', 'JungleLeafLight', 'LeafDark'], 6, 'BarkDark', 3, 5)
    if e == 2:
        for i in range(4): m.lathe_flor((math.cos(i * 1.6) * 0.06, math.sin(i * 1.6) * 0.06, 0.4 + i * 0.14), 0.04, 'BlossomPink', 'White')
    if e == 3:
        for i in range(6):
            with m.em(at(math.cos(i * 2.2) * 0.1, math.sin(i * 2.2) * 0.1, 0.5 + i * 0.13, ry=14, rz=i * 126)): cocoa(m, 0.2, 0)


def abacaxi(m, g, e, rnd):
    if e == 0: return m.rosette((0, 0, 0), 5, 0.14, 0.03, 58, ['LeafLight', 'LeafMid'], None, 0.3, 1, 0, rnd)
    s = (0, 0.6, 0.95, 1.0)[e]
    m.rosette((0, 0, 0), 9, 0.42 * s, 0.055 * s, 38, ['LeafMid', 'FernGreen', 'PricklyPear'], 'LeafDark', 0.5, 2, 0, rnd)
    m.rosette((0, 0, 0.02), 6, 0.36 * s, 0.05 * s, 64, ['LeafLight', 'FernGreen'], 'LeafDark', 0.5, 2, 20, rnd)
    if e == 2: m.ball((0, 0, 0.2), (0.05, 0.05, 0.07), 'Berry', 7, 4)
    if e == 3:
        m.tube([(0, 0, 0), (0, 0, 0.2)], 0.022, 5, 'CropGreen')
        with m.em(at(0, 0, 0.18)): pineapple(m, 0.078, 0)


def cacto_fruta(m, g, e, rnd):
    def pad(x, z, r, lean, spin, color='Cactus'):
        with m.em(at(x, 0, z, 0, lean, 0) @ at(rz=spin)): m.ball((0, 0, r * 0.95), (r * 0.72, r * 0.2, r), lambda i, j: color if (i * 2 + j) % 5 else 'PricklyPear', 8, 5)
    if e == 0: return pad(0, 0, 0.09, 0, 0, 'PricklyPear')
    s = (0, 0.55, 0.9, 1.0)[e]
    a = rnd.random() * 180
    with m.em(at(rz=a)):
        pad(0, -0.03, 0.24 * s, 0, 0)
        pad(-0.1 * s, 0.34 * s, 0.19 * s, -34, 20, 'PricklyPear')
        pad(0.1 * s, 0.36 * s, 0.2 * s, 30, -15)
        if e >= 2:
            pad(-0.26 * s, 0.6 * s, 0.15 * s, -12, 50)
            pad(0.22 * s, 0.68 * s, 0.15 * s, 8, 30, 'PricklyPear')
        if e == 2: m.lathe_flor((0.24, 0, 0.9), 0.06, 'BlossomYellow', 'Gold')
        if e == 3:
            for x, z, l in ((-0.3, 0.87, -18), (-0.37, 0.82, -46), (0.25, 0.95, 8), (0.33, 0.9, 38), (0.06, 0.72, -12), (-0.19, 0.68, 12)):
                with m.em(at(x, 0, z, 0, l, 0)): prickly(m, 0.036, 0)


def cogumelo_lume(m, g, e, rnd):
    if e == 0:
        for i in range(3): g.ball((math.cos(i * 2.1) * 0.05, math.sin(i * 2.1) * 0.05, 0.015), (0.018, 0.018, 0.025), 'LumeCyan', 5, 3)
        return m.ball((0, 0, 0), (0.07, 0.07, 0.02), 'CavernMoss', 7, 3)
    s = (0, 0.45, 0.8, 1.0)[e]
    m.ball((0, 0, 0), (0.15 * s, 0.15 * s, 0.03), 'CavernMoss', 8, 3)
    for i, (x, y, h, r) in enumerate([(0, 0, 0.42, 0.14), (0.13, 0.05, 0.27, 0.1), (-0.1, 0.1, 0.22, 0.085), (-0.04, -0.13, 0.17, 0.07)]):
        with m.em(at(x * s, y * s, 0, 8 - i * 5, i * 6, i * 50, s)):
            with g.em(at(x * s, y * s, 0, 8 - i * 5, i * 6, i * 50, s)): lume(m, g, h, r, 0)


def raiz_cristal(m, g, e, rnd):
    if e == 0: return crystal(m, g, 0.12, 0.022, 0)
    s = (0, 0.5, 0.85, 1.0)[e]
    m.rosette((0, 0, 0), 6, 0.26 * s, 0.09 * s, 26, ['LabTeal', 'CavernMoss'], 'DeepBlue', 0.5, 2, 0, rnd)
    crystal(m, g, 0.46 * s, 0.062 * s, 1 if e > 1 else 0)
    if e == 3:
        with g.em(at(0.14, 0.1, 0, 14, 12, 80)): crystal(m, g, 0.28, 0.045, 0)


def copa(m, rnd, height, radius, colors, blobs):
    for x, y, z, r in blobs:
        seed = rnd.random() * 9
        m.ball((x * radius, y * radius, height + z * radius), (r * radius, r * radius, r * radius * 0.82), lambda i, j: colors[(i * 7 + j * 5 + i * j + int(seed)) % len(colors)], 9, 6, lambda p, s, u: p * (1 + 0.17 * math.sin(s * 4 + seed + u * 5) * math.sin(u * 3.1416) + 0.07 * math.cos(s * 7 - u * 9)))
        for k in range(11):
            a, b = rnd.random() * tau, rnd.random() * 1.5 - 0.35
            d = Vector((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b)))
            m.leaf(Vector((x * radius, y * radius, height + z * radius)) + d * r * radius * 0.9, math.degrees(a) - 90, 30, radius * 0.3, radius * 0.19, colors[k % len(colors)], None, 0.4, 1)


moita = [(0, 0, 0.35, 0.78), (0.62, 0.1, 0, 0.58), (-0.5, 0.42, 0.02, 0.6), (-0.2, -0.6, -0.02, 0.58)]


def fruteira(m, rnd, e, colors, blossom, fruit, trunk='BarkLight'):
    if e == 0: return broto(m, rnd, 'LeafMid', 'LeafLight', 2.2)
    s = (0, 0.42, 0.86, 1.0)[e]
    m.tube([(0, 0, -0.05), (0.03, 0.02, 0.55 * s), (-0.02, 0, 1.25 * s)], [0.1 * s, 0.065 * s, 0.05 * s], 7, trunk)
    for i in range(3):
        a = i * 2.1 + 0.3
        m.tube([(0, 0, 0.95 * s), (math.cos(a) * 0.42 * s, math.sin(a) * 0.42 * s, 1.5 * s)], [0.04 * s, 0.018 * s], 5, trunk)
    radius, height = 0.78 * s, 1.72 * s
    copa(m, rnd, height, radius, colors, moita if e > 1 else moita[:1] + [(0.2, 0.2, -0.3, 0.5)])
    if e < 2: return
    for i in range(12 if e == 2 else 18):
        x, y, z, r = moita[i % 4]
        a, b = i * 2.4, (i % 5) * 0.3 - 0.5
        d = Vector((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b)))
        p = Vector((x * radius, y * radius, height + z * radius)) + d * r * radius * (1.02 if e == 3 else 1.0)
        if any(o != moita[i % 4] and (p - Vector((o[0] * radius, o[1] * radius, height + o[2] * radius))).length < o[3] * radius * 0.8 for o in moita): p += Vector((d.x, d.y, 0)).normalized() * 0.16
        if e == 2: m.lathe_flor(p, 0.075, blossom, 'BlossomYellow')
        else:
            with m.em(Matrix.Translation(p)): fruit(m, 0.085, 0)


def maca(m, g, e, rnd): fruteira(m, rnd, e, ['LeafMid', 'LeafMid', 'LeafLight', 'BushGreen'], 'BlossomPink', appleball)


def laranja(m, g, e, rnd): fruteira(m, rnd, e, ['LeafDark', 'BushGreen', 'LeafDark', 'JungleLeafLight'], 'White', citrus, 'BarkDark')


def palma(m, rnd, top, count, length, width, colors, pitch, bend, cuts=5):
    for i in range(count):
        a = 360 * i / count + rnd.random() * 14
        k = 1 - 0.12 * (i % 2)
        m.leaf(top, a, pitch + (i % 3) * 14, length * k, width, colors[i % len(colors)], colors[(i + 1) % len(colors)], bend, 4, 0.35, widest=0.5)


def banana(m, g, e, rnd):
    if e == 0: return capim(m, rnd, 1, ['LeafLight', 'LeafMid'], 3, 0.34, 0.11, 0.3)
    s = (0, 0.42, 0.86, 1.0)[e]
    m.tube([(0, 0, -0.04), (0.02, 0, 0.9 * s), (0, 0, 1.7 * s)], [0.12 * s, 0.09 * s, 0.065 * s], 8, lambda i, j: 'CropGreen' if (i + j) % 3 else 'BirchLeaf')
    palma(m, rnd, (0, 0, 1.66 * s), 8, 1.25 * s, 0.38 * s, ['LeafLight', 'LeafMid', 'CropGreen'], 48, 1.0)
    if e == 2:
        m.tube([(0, 0, 1.4), (0.2, 0, 1.52), (0.3, 0, 1.36), (0.3, 0, 1.12)], [0.035, 0.03, 0.026, 0.022], 5, 'CropGreen')
        m.lathe_bico((0.3, 0, 0.86), 0.3)
    if e == 3:
        m.tube([(0, 0, 1.6), (0.24, 0, 1.62), (0.36, 0, 1.35), (0.37, 0, 0.85)], [0.04, 0.035, 0.03, 0.018], 5, 'CropGreen')
        for i in range(4):
            with m.em(at(0.36, 0, 1.12 - i * 0.1 + 0.1, rz=i * 90)): bananahand(m, 0.24, 0)
        m.lathe_bico((0.37, 0, 0.68), 0.2)


def bico(self, place, h):
    with self.em(Matrix.Translation(place)): self.lathe([(0, 0), (h * 0.24, h * 0.3), (h * 0.26, h * 0.6), (0, h)], 7, lambda i, j: 'Velvet' if j % 3 else 'Berry')


Massa.lathe_bico = bico


def tamara(m, g, e, rnd):
    if e == 0: return capim(m, rnd, 1, ['PalmLeaf', 'FernGreen'], 4, 0.36, 0.04, 0.3)
    s = (0, 0.36, 0.84, 1.0)[e]
    tall = 2.5 * s
    path = [(0.02 * math.sin(k), 0, tall * k / 8 - 0.04) for k in range(9)]
    m.tube(path, [(0.13 if k % 2 else 0.108) * (0.55 + 0.45 * s) for k in range(9)], 7, lambda i, j: 'ClothBrown' if i % 2 else 'BarkLight')
    for i in range(11 if e > 1 else 7):
        a = i * 137.5
        with m.em(at(0, 0, tall - 0.06, rz=a)):
            lift = 62 - (i % 4) * 22
            m.leaf((0, 0, 0), 0, lift, 1.35 * s, 0.13 * s, 'PalmLeaf', 'FernGreen', 1.15, 4, 1.3, widest=0.4)
            m.leaf((0, 0, 0.01), 9, lift + 4, 1.15 * s, 0.1 * s, 'FernGreen', 'PalmLeaf', 1.05, 3, -0.7, widest=0.4)
    if e >= 2:
        for i in range(4):
            a = i * 1.57 + 0.5
            d = Vector((math.cos(a), math.sin(a), 0))
            end = Vector((0, 0, tall - 0.42)) + d * 0.34
            m.tube([(0, 0, tall - 0.1), Vector((0, 0, tall - 0.06)) + d * 0.24, end], [0.02, 0.017, 0.012], 4, 'Gold')
            for k in range(7 if e == 3 else 3): m.ball(end + Vector((math.cos(k * 2.4) * 0.05, math.sin(k * 2.4) * 0.05, 0.1 - k * 0.036)), (0.045, 0.045, 0.06), ('ClothBrown', 'Brick', 'ClothOrange')[k % 3] if e == 3 else 'BirchLeaf', 5, 3)


per = {1: 'abobora melancia cacau tamara maca laranja banana'.split(), 2: 'cafe mirtilo cacto_fruta raiz_cristal'.split()}
plantas = {f.__name__: f for f in (trigo, cenoura, batata, tomate, milho, abobora, cebola, alface, morango, pimenta, girassol, arroz, mandioca, cana, cacau, cafe, abacaxi, beterraba, mirtilo, repolho, tamara, melancia, cacto_fruta, cogumelo_lume, raiz_cristal, maca, laranja, banana)}
ground = 0.075


def ladrilho(name, e):
    m, g = Massa(), Massa()
    count = next((k for k, v in per.items() if name in v), 4)
    places = spots[count]
    if name in ('trigo', 'arroz'): places = [(x, y) for x in (-0.47, -0.28, 0.28, 0.47) for y in (-0.6, -0.3, 0, 0.3, 0.6)]
    for i, (x, y) in enumerate(places):
        rnd = random.Random(name + str(i * 7 + 3))
        jx, jy = ((rnd.random() - 0.5) * 0.08, (rnd.random() - 0.5) * 0.08) if count > 1 else (0, 0)
        place = at(x + jx, y + jy, ground, rz=rnd.random() * 360, s=0.92 + rnd.random() * 0.16 if count > 1 else 1.0)
        with m.em(place):
            with g.em(place): plantas[name](m, g, e, rnd)
    return m, g


def terra(wet):
    m = Massa()
    nx, ny = 12, 9
    rnd = random.Random(5)
    points, faces, colors = [], [], []
    for j in range(ny + 1):
        for i in range(nx + 1):
            x, y = -0.75 + 1.5 * i / nx, -0.75 + 1.5 * j / ny
            z = 0.055 + 0.05 * math.cos(tau * (abs(x) - 0.375) / 0.75)
            if 0 < i < nx and 0 < j < ny: z += (rnd.random() - 0.5) * 0.035
            points.append((x + (0 if i in (0, nx) else (rnd.random() - 0.5) * 0.05), y + (0 if j in (0, ny) else (rnd.random() - 0.5) * 0.06), z))
    dark, mid, light = ('RootDark', 'CharLeatherDark', 'RootDark') if wet else ('Soil', 'RootDark', 'Leather')
    for j in range(ny):
        for i in range(nx):
            a = j * (nx + 1) + i
            faces.append((a, a + 1, a + nx + 2, a + nx + 1))
            groove = abs(abs(-0.75 + 1.5 * (i + 0.5) / nx) - 0.375) > 0.24
            colors.append(mid if groove else light if rnd.random() < 0.1 else dark)
    rim = [i for i in range(nx + 1)] + [j * (nx + 1) + nx for j in range(1, ny + 1)] + [ny * (nx + 1) + i for i in range(nx - 1, -1, -1)] + [j * (nx + 1) for j in range(ny - 1, 0, -1)]
    base = len(points)
    points += [(points[i][0], points[i][1], -0.28) for i in rim]
    for k in range(len(rim)):
        n = (k + 1) % len(rim)
        faces.append((rim[n], rim[k], base + k, base + n))
        colors.append(dark)
    faces.append(tuple(reversed(range(base, base + len(rim)))))
    colors.append(dark)
    m.add(points, faces, colors)
    for k in range(7):
        x, y = rnd.random() * 1.3 - 0.65, rnd.random() * 1.3 - 0.65
        m.ball((x, y, 0.06 + 0.05 * math.cos(tau * (abs(x) - 0.375) / 0.75)), (0.03 + rnd.random() * 0.02,) * 2 + (0.022,), dark if k % 2 else light, 5, 3)
    return m


def moldura():
    m = Massa()
    for a in range(4):
        with m.em(at(rz=a * 90)):
            m.box((0, 0.735, 0), (1.5, 0.03, 0.02), 'White')
            m.box((-0.6, 0.71, 0.03), (0.3, 0.08, 0.05), 'White')
            m.box((-0.71, 0.6, 0.031), (0.08, 0.3, 0.05), 'White')
    return m


def pivo(obj, place):
    place = Vector(place)
    obj.data.transform(Matrix.Translation(-place))
    obj.location = place


def corvo():
    m = Massa()
    m.lathe([(0, 0), (0.05, 0.03), (0.085, 0.13), (0.075, 0.23), (0.04, 0.31), (0, 0.33)], 9, lambda i, j: 'ClothBlack' if (i + j) % 4 else 'ClothNavy')
    for o in range(len(m.points)):
        p = m.points[o]
        m.points[o] = Vector((p.x, -(p.z - 0.16) * 0.95, 0.19 + p.y * 0.95 + (p.z - 0.16) * 0.35))
    for k in (-14, 0, 14): m.leaf((0, 0.13, 0.15), k, -14, 0.2, 0.06, 'Black', 'ClothBlack', 0.0, 1)
    for s in (-1, 1):
        m.tube([(0.03 * s, 0.0, 0.14), (0.035 * s, -0.01, 0.0)], 0.007, 4, 'MetalDark')
        for k in (-28, 0, 28): m.tube([(0.035 * s, -0.01, 0.006), (0.035 * s + math.sin(math.radians(k)) * 0.05, -0.01 - math.cos(math.radians(k)) * 0.05, 0.004)], [0.006, 0.003], 3, 'MetalDark')
    m.obj('corpo')
    h = Massa()
    h.ball((0, -0.17, 0.28), (0.052, 0.062, 0.05), lambda i, j: 'ClothBlack', 9, 6)
    h.tube([(0, -0.205, 0.28), (0, -0.26, 0.272), (0, -0.305, 0.252)], [0.024, 0.017, 0.004], 5, 'MetalDark')
    for s in (-1, 1):
        h.ball((0.042 * s, -0.195, 0.295), 0.0115, 'EyeWhite', 6, 4)
        h.ball((0.05 * s, -0.2, 0.296), 0.0065, 'EyeBlack', 5, 3)
    pivo(h.obj('cabeca'), (0, -0.12, 0.24))
    for s, name in ((1, 'esquerda'), (-1, 'direita')):
        w = Massa()
        for k in range(5): w.leaf((0.05 * s, -0.06 + k * 0.03, 0.235), -90 * s - s * (k * 13 - 14), 2, 0.3 - k * 0.03, 0.09, 'ClothBlack' if k % 2 else 'Black', 'ClothNavy', 0.15, 2)
        pivo(w.obj(name), (0.05 * s, 0, 0.235))


def coelho():
    m = Massa()
    fur = lambda i, j: 'CharFurDark' if (i * 2 + j) % 5 else 'ClothBrown'
    m.ball((0, 0.09, 0.14), (0.1, 0.13, 0.13), fur, 10, 7)
    m.ball((0, -0.06, 0.13), (0.078, 0.1, 0.095), fur, 9, 6)
    m.ball((0, 0.22, 0.13), 0.042, 'White', 7, 5)
    for s in (-1, 1):
        m.ball((0.075 * s, 0.1, 0.085), (0.042, 0.08, 0.075), 'CharFurDark', 7, 5)
        m.ball((0.08 * s, 0.03, 0.02), (0.027, 0.075, 0.02), 'AdobeLight', 6, 4)
        m.tube([(0.042 * s, -0.11, 0.1), (0.042 * s, -0.13, 0.02)], [0.026, 0.02], 6, 'CharFurDark')
        m.ball((0.042 * s, -0.145, 0.016), (0.022, 0.034, 0.016), 'AdobeLight', 6, 4)
    m.obj('corpo')
    h = Massa()
    h.ball((0, -0.17, 0.235), (0.066, 0.082, 0.064), fur, 9, 6)
    h.ball((0, -0.238, 0.218), (0.034, 0.03, 0.028), 'AdobeLight', 7, 4)
    h.ball((0, -0.266, 0.23), 0.0095, 'ClothPink', 5, 3)
    for s in (-1, 1):
        h.leaf((0.03 * s, -0.14, 0.28), 180 + 160 * s * 0 + 12 * s, 100, 0.19, 0.062, 'ClothPink', 'CharFurDark', -0.15, 2, 0.3, 0.014)
        h.ball((0.054 * s, -0.205, 0.25), 0.0145, 'EyeBlack', 7, 5)
        h.ball((0.063 * s, -0.212, 0.256), 0.0045, 'White', 4, 3)
    pivo(h.obj('cabeca'), (0, -0.11, 0.2))


def main():
    args = sys.argv[sys.argv.index('--') + 1:]
    photo = '-semfoto' not in args
    chosen = [a for a in args if not a.startswith('-')] or list(plantas) + ['terra', 'corvo', 'coelho']
    shots = []
    for name in chosen:
        reset()
        if name == 'terra':
            terra(False).obj('seca')
            terra(True).obj('molhada')
            moldura().obj('moldura', 0)
        elif name in ('corvo', 'coelho'): globals()[name]()
        else:
            sizes = []
            for e in range(4):
                m, g = ladrilho(name, e)
                if m.faces: m.obj('e%d' % e)
                if g.faces: g.obj('g%d' % e)
                sizes.append(m.size + g.size)
            print('PLANTA', name, sizes, 'altura %.2f' % max(p.z for p in m.points + g.points))
        export('ROCA/' + (name if name in ('terra', 'corvo', 'coelho') else 'planta_' + name))
    if not photo: return
    names = [n for n in chosen if n in plantas]
    for page in range(0, len(names), 7):
        reset()
        for r, name in enumerate(names[page:page + 7]):
            for e in range(4):
                m, g = ladrilho(name, e)
                soil = terra(e % 2 == 1)
                for o in [soil.obj('t')] + ([m.obj('m')] if m.faces else []) + ([g.obj('g')] if g.faces else []): o.location = (r * 2.3, -e * 2.3, 0)
        bpy.context.view_layer.update()
        preview(root + '/shots/roca/plantas%d.png' % (page // 7), angles=(20,), pitch=34, size=1500, zoom=1.45)
    if 'corvo' in chosen or 'coelho' in chosen:
        reset()
        corvo()
        old = list(bpy.context.scene.objects)
        coelho()
        for o in bpy.context.scene.objects:
            if o not in old: o.location.x += 0.6
        preview(root + '/shots/roca/praga.png', angles=(40, 130), pitch=18, size=700)


if __name__ == '__main__': main()
