from BICHOS_corpo import *

skin, dark, meat, deep = 'RotSkin', 'RotSkinDark', 'RotFlesh', 'RotFleshDark'
torso_ = ('peito', 'tronco', 'quadril')
arms_ = ('bracoE', 'bracoD', 'antebracoE', 'antebracoD')
legs_ = ('coxaE', 'coxaD', 'canelaE', 'canelaD', 'quadril')


class Morto(Corpo):
    def __init__(self, name, **q):
        super().__init__(name, **q)
        hip, waist, chest, neck = self.m['hip'], self.m['waist'], self.m['chest'], self.m['neck']
        for name_, parent, p in (('brotoA', 'peito', (0.07, chest + 0.12, -0.09)), ('brotoB', 'peito', (-0.09, chest + 0.05, -0.09)), ('brotoC', 'tronco', (0.0, waist + 0.06, -0.08))): self.bone(name_, p, parent)
        for name_, p in (('panoE', (-0.14, hip + 0.05, 0.0)), ('panoD', (0.14, hip + 0.05, 0.0)), ('panoT', (0, hip + 0.06, -0.12)), ('panoF', (0, hip + 0.06, 0.12))): self.bone(name_, p, 'quadril')
        self.bone('panoG', (0, chest + 0.17, 0.12), 'peito')
        self.bone('panoC', (0, neck + 0.2, -0.14), 'cabeca')


def sprouts(body, scale=1.0):
    pile, glow = Pile(), Pile()
    for name, d, L, bend in (('brotoA', (0.75, 0.8, -0.55), 0.62, (0.05, 0.35, 0.95)), ('brotoB', (-0.85, 0.55, -0.6), 0.7, (-0.05, 0.4, 0.95)), ('brotoC', (0.15, 0.5, -1), 0.46, (0.0, 0.8, 0.5))):
        a, d, bend, L = body.at(name), unit(vec(*d)), unit(vec(*bend)), L * scale
        p = [a, a + d * L * 0.3, a + d * L * 0.6 + bend * L * 0.12, a + d * L * 0.72 + bend * L * 0.42]
        pile.tube(p, [0.052 * scale, 0.04 * scale, 0.032 * scale, 0.02 * scale], meat, name, 7, 70, 0.85)
        for t in (0.12, 0.5): pile.tube([mix(p[1], p[2], t), mix(p[1], p[2], t + 0.22)], [0.046 * scale, 0.043 * scale], deep, name, 7, 70, 0.85)
        pile.sphere(p[3], 0.03 * scale, deep, name, None, 5, 7)
        pile.spike(p[3], p[3] + bend * L * 0.42 + vec(0, -0.08, 0) * L, 0.024 * scale, 'Bone', name, 6, tuple(vec(0, 0.05, 0.02) * L))
        for t in (0.25, 0.62): glow.sphere(mix(p[0], p[1], t) + vec(0, 0.036, -0.006) * scale, 0.021 * scale, 'ToxicGlow', name, None, 4, 7)
    return pile, glow


def base(body, lean=1.0, belly=0.0):
    m = Massa(0.0112, 0.04)
    flesh(m, body, skin, lean, belly=belly)
    return m


def sleeves(m, body, tone, ends=(0.96, 0.96), grow=0.022, name='mangas', torn=(0, 0), seed=1, gap=0.11, folds=True):
    m.cover('pele', name, tone, arms_ + ('peito',), grow, blend=0.012)
    m.box((0, 1.1, 0), (gap, 0.6, 0.5), 'peito', 0.003, None, 0.0, cut=True)
    for (s, e), end, rips in zip(lados, ends, torn):
        _, a, b, c, _, _, _ = body.limb(s)
        if end <= 0.5: trim(m, a, b, end * 2, 'braco' + e, rips, 0.05, seed + s, 0.6, 0.12)
        else:
            trim(m, b, c, (end - 0.5) * 2, 'antebraco' + e, rips, 0.055, seed + s, 0.4, 0.1)
            if folds: fold(m, a, b, 0.98, 0.056 + grow, 'antebraco' + e, 0.014, 12, 0, 0.014)
        if folds and end > 0.3: fold(m, a, b, 0.55, 0.06 + grow, 'braco' + e, 0.013, -14, 0, 0.012)
    return m


def shirt(m, body, tone, y=0.9, grow=0.018, torn=0, seed=1, name='camisa', neck=(0.082, 0.07, 0.1), blend=0.0):
    m.cover('pele', name, tone, torso_, grow, blend=blend)
    m.ball((0, body.m['hip'] + 0.05, 0.0), (0.153 + grow, 0.06, 0.112 + grow), 'quadril', 0.03)
    if y: hem(m, y, 'quadril', torn, 0.1, seed, 0.17, 0.036)
    if neck: m.ball((0, body.m['neck'] + 0.03, 0.035), neck, 'peito', 0.01, cut=True)
    return m


def trousers(m, body, tone, ends=(0.97, 0.97), grow=0.02, seed=1, top=None, dirt='Mud', name='calca', folds=True):
    m.cover('pele', name, tone, legs_, lambda s: grow + (0.008 if s.bone.startswith('canela') else 0))
    if top: m.box((0, top + 0.5, 0), (0.5, 0.5, 0.5), 'quadril', 0.003, None, 0.0, cut=True)
    for (s, e), end in zip(lados, ends):
        _, _, _, _, a, b, c = body.limb(s)
        torn = end < 0.95
        if end < 0.5: trim(m, a, b, end * 2, 'coxa' + e, 7, 0.08, seed + s, 0.6, 0.12)
        else: trim(m, b, c, (end - 0.5) * 2, 'canela' + e, 7 if torn else 0, 0.08, seed + s, 0.3, 0.11)
        if folds and end > 0.55: fold(m, a, b, 0.96, 0.072 + grow, 'canela' + e, 0.018, 14, 0, 0.025)
        if folds and end > 0.9: fold(m, b, c, 0.8, 0.056 + grow, 'canela' + e, 0.018, -10, 0, 0.018)
    if dirt: m.stain(name, dirt, ragged(lambda p: 0.21 - p[:, 1], seed, 0.22, 0.05))
    return m


def bloody(m, names, spots, seed=1, tone=deep):
    m.stain(names, tone, any_of(*[splash(c, s, seed + i, 0.03) for i, (c, s) in enumerate(spots)]))


def open_side(m, body, side=1, layers=('camisa',), seed=2, y=-0.03):
    c = vec(side * 0.118, body.m['chest'] + y, 0.078)
    for layer in layers: m.on(layer).ball(c, (0.088, 0.092, 0.088), 'tronco', 0.004, cut=True)
    m.on('pele').ball(c, (0.072, 0.074, 0.05), 'tronco', 0.01, cut=True)
    m.stain('pele', meat, splash(c, (0.105, 0.105, 0.09), seed, 0.012))
    m.stain('pele', deep, splash(c, (0.08, 0.082, 0.075), seed, 0.008))
    ribs(m, body, side, c[1] - 0.05, c[1] + 0.05, 3, 0.15, 0.11, radius=0.0115, bone='tronco', front=158, back=70)


def ends(pile, body, hands=(skin, skin), shoes=('bota', 'bota'), tone='CharLeatherDark', seed=1, curl=(26, 38), missing=((), ()), shaft=0.19, lace='Rope', glove=False, sole='Black', brim=None, cap=None, size=1.16):
    for i, (s, e) in enumerate(lados):
        flesh_ = hands[i] == skin
        hand(pile, body, s, hands[i], 'Bone', size, curl[i], 1.1, 1.14, 0.024, dark if flesh_ else None, 330, missing=missing[i], seed=seed + i, glove=not flesh_)
        if shoes[i] == 'bota': boot(pile, body, s, tone, sole, shaft, lace, cap, brim, triangles=330)
        elif shoes[i] == 'pe': foot(pile, body, s, skin, 'Bone', 1.08, 300, dark)


def tie(pile, m, body, tone, shade, low=0.99, loose=0.02):
    y = body.m['chest'] + 0.185
    pile.block(onto(m, (0.004, y, 0), (0, 0, 1), 0.012)[0], (0.046, 0.04, 0.03), shade, 'peito', 0.008, euler(-14, 0, 6), taper=(1.25, 1))
    rows = []
    for i in range(7):
        t = i / 6
        c = onto(m, (0.004 + loose * t, y - 0.02 - (y - 0.02 - low) * t, 0), (0, 0, 1), 0.012 + 0.012 * t)[0]
        w = 0.018 + 0.016 * min(1, t * 1.3)
        rows.append([c + (w, 0, 0), c - (w, 0, 0)] if i < 6 else [c + (0.002, -0.012, 0), c - (0.002, 0.012, 0)])
    pile.sheet(rows, lambda i, j: shade if i in (1, 3) else tone, lambda p: {'peito': 1 - np.clip((y - p[:, 1]) / 0.12, 0, 1), 'panoG': np.clip((y - p[:, 1]) / 0.12, 0, 1)}, 0.011, 60)


def tails(pile, m, body, tone, inner, top, low, open_=20, torn=0.05, seed=3, flare=1.22, split=6, deep_=-0.007, thickness=0.014, closed_=False):
    groups = ([('panoF', np.linspace(-open_ - 4, open_ + 4, 5))] if closed_ else []) + [('panoD', np.linspace(open_, 118, 6)), ('panoT', np.linspace(112, 248, 8)), ('panoE', np.linspace(242, 360 - open_, 6))]
    for i, (bone, angles) in enumerate(groups):
        spot = [onto(m, (0, top, 0), (math.sin(math.radians(a)), 0, math.cos(math.radians(a))), deep_)[0] for a in angles]
        end = [vec(p[0] * flare, low, p[2] * flare) for p in spot]
        sheet_flap(pile, spot, end, tone, ('quadril', bone), 6, torn, seed + i, thickness, inner, 0.026 + 0.008 * (i % 2), 1.6, 0.01, m)


def pocket(pile, m, x, y, size, tone, bone, flap=None, back=False, spin=0.0):
    spot, n = plate_on(pile, m, (x, y, 0), (x * 0.4, 0, -1 if back else 1), size, tone, bone, 0.0, 0.004, spin, 0.016)
    if flap: pile.block(spot + n * 0.007 + vec(0, size[1] * 0.36, 0), (size[0] * 1.06, size[1] * 0.32, 0.012), flap, bone, 0.004, facing(n) @ euler(0, 0, spin))
    return spot, n


def jaleco(body):
    m = base(body)
    trousers(m, body, 'SteelGrayDark', seed=3)
    shirt(m, body, 'PlasterSky', 0.88, 0.012)
    shirt(m, body, 'LabWhite', 0.885, 0.032, name='casaco', neck=(0.092, 0.07, 0.11))
    m.box((0.0, 1.0, 0.2), (0.05, 0.34, 0.16), 'peito', 0.004, None, 0.0, cut=True)
    m.cone((0, 1.2, 0.16), (0, 1.38, 0.13), 0.05, 0.1, 'peito', 0.004, cut=True)
    sleeves(m, body, 'LabWhite', (0.95, 0.74), 0.03, torn=(0, 7), seed=4)
    bloody(m, ('casaco', 'camisa'), [((0.1, 1.2, 0.14), (0.07, 0.12, 0.1)), ((-0.16, 0.98, 0.08), (0.08, 0.07, 0.09))], 5)
    m.stain('mangas', deep, splash(body.at('antebracoD') + (0.02, -0.08, 0.03), (0.09, 0.07, 0.09), 7, 0.02))
    pile = m.mesh(2400)
    tails(pile, m, body, 'LabWhite', 'Marble', 0.93, 0.5, 20, 0.06, 11)
    for s, e in lados:
        lapel = [vec(s * 0.074, 1.395, 0.07)] + [onto(m, (s * x, y, 0), (0, 0, 1), 0.008)[0] for x, y in ((0.094, 1.32), (0.076, 1.23), (0.064, 1.15))]
        strap(pile, lapel, 0.036, 'Marble', 'peito', 0.012, lambda p: vec(0, 0.1, 1))
        pocket(pile, m, s * 0.12, 0.965, (0.078, 0.082), 'Marble', 'quadril')
    pocket(pile, m, -0.108, 1.21, (0.07, 0.07), 'Marble', 'peito')
    for i, tone in enumerate(('ClothRed', 'ClothNavy')): pile.block(onto(m, (-0.095 - 0.024 * i, 1.255, 0), (0, 0, 1), 0.006)[0], (0.012, 0.05, 0.012), tone, 'peito', 0.003)
    spot, n = plate_on(pile, m, (0.115, 1.2, 0), (0, 0, 1), (0.062, 0.078), 'EyeWhite', 'peito', 0.003, 0.004, 9, 0.01)
    pile.block(spot + n * 0.006 + (0, 0.022, 0), (0.05, 0.016, 0.006), 'ClothRed', 'peito', 0.002, facing(n) @ euler(0, 0, 9))
    pile.block(spot + n * 0.006 + (-0.012, -0.012, 0), (0.022, 0.03, 0.006), dark, 'peito', 0.002, facing(n) @ euler(0, 0, 9))
    tie(pile, m, body, 'ClothRed', 'Velvet')
    ends(pile, body, seed=3, missing=((), (3,)), lace='CharLeatherDark')
    return pile, Pile()


def guarda(body):
    m = base(body, 1.04)
    trousers(m, body, 'ClothNavy', (0.97, 0.7), seed=5)
    shirt(m, body, 'SteelGrayLight', 0.93, 0.018)
    sleeves(m, body, 'SteelGrayLight', (0.4, 0.4), 0.024, torn=(0, 5), seed=6)
    shirt(m, body, 'ClothBlack', 0.965, 0.036, name='colete', neck=(0.12, 0.12, 0.13))
    for s in (-1, 1): m.box((s * 0.235, 1.2, 0), (0.075, 0.2, 0.2), 'peito', 0.01, None, 0.04, cut=True)
    bloody(m, ('camisa', 'colete'), [((-0.05, 1.32, 0.1), (0.11, 0.09, 0.1))], 8)
    bloody(m, ('mangas',), [(body.at('bracoD') + (0.03, -0.09, 0.03), (0.07, 0.08, 0.08))], 9)
    pile, glow = m.mesh(2400), Pile()
    belt(pile, m, 0.935, 0.05, 'CharLeatherDark', 'quadril', 0.004, 'Brass')
    for x in (-0.085, 0.0, 0.085): pocket(pile, m, x, 1.045, (0.07, 0.085), 'MetalDark', 'tronco', 'Rubber')
    pocket(pile, m, 0.085, 1.215, (0.09, 0.05), 'MetalDark', 'peito')
    pile.block(onto(m, (0.085, 1.215, 0), (0, 0, 1), 0.012)[0], (0.07, 0.03, 0.006), 'Hazard', 'peito', 0.002)
    radio = onto(m, (-0.1, 1.235, 0), (0, 0, 1), 0.012)[0]
    pile.block(radio, (0.045, 0.075, 0.03), 'Rubber', 'peito', 0.005)
    pile.tube([radio + (0.014, 0.03, 0), radio + (0.02, 0.1, 0.004)], [0.006, 0.004], 'Rubber', 'peito', 6)
    glow.block(radio + (-0.01, 0.022, 0.016), (0.009, 0.009, 0.006), 'ToxicGlow', 'peito', 0.002)
    hip = onto(m, (0, 0.86, 0), (1, 0, 0.1), 0.014)[0]
    pile.block(hip, (0.035, 0.12, 0.07), 'CharLeatherDark', 'quadril', 0.01)
    pile.block(hip + (0.004, 0.062, 0.006), (0.024, 0.05, 0.042), 'MetalDark', 'quadril', 0.006, euler(-14))
    baton = onto(m, (0, 0.92, 0), (-1, 0, -0.1), 0.016)[0]
    pile.tube([baton + (0, 0.05, 0), baton + (-0.014, -0.24, 0.03)], [0.014, 0.013], 'Rubber', 'quadril', 8)
    ends(pile, body, seed=5, tone='Rubber', lace='MetalDark', shaft=0.22, curl=(34, 24))
    p, g = head(body, seed=3, hair='CharFurDark', style='aba', nose='nariz', eyes=(1, 0.8), grin=-0.6)
    dome_hat(p, body, 'ClothNavy', 'bone', 1.0, 'Brass', (6, 10, 4), 'ClothBlack')
    return pile.join(p), glow.join(g)


def cobaia(body):
    m = base(body, 0.96)
    trousers(m, body, 'PlasterCream', (0.72, 0.97), 0.021, 7, dirt='KhakiDark')
    shirt(m, body, 'PlasterCream', None, 0.021, blend=0.01)
    sleeves(m, body, 'PlasterCream', (0.96, 0.36), 0.026, torn=(0, 7), seed=8)
    open_side(m, body, 1, ('camisa', 'calca'))
    bloody(m, ('camisa', 'calca'), [((0.11, 0.98, 0.1), (0.09, 0.1, 0.09)), ((0.1, 0.8, 0.08), (0.04, 0.12, 0.09)), ((-0.05, 1.3, 0.12), (0.06, 0.07, 0.08))], 6)
    pile, glow = m.mesh(2400), Pile()
    spot, n = plate_on(pile, m, (-0.075, 1.2, 0), (0, 0, 1), (0.115, 0.06), 'Rubber', 'peito', 0.002, 0.003, 0, 0.01)
    digits(pile, spot + n * 0.006, facing(n), '317', 0.036, 'EyeWhite', 'peito')
    for s, e in lados:
        band(pile, m, body.at('braco' + e), body.at('antebraco' + e), 0.36, 0.04, 'ClothOrange', layer='mangas', reach=0.1)
        band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.6, 0.045, 'ClothOrange', layer='calca')
    line = [onto(m, (0.0, y, 0), (0, 0, 1), 0.004)[0] for y in np.linspace(1.28, 0.9, 7)]
    strap(pile, line, 0.018, 'KhakiDark', 'tronco', 0.008, lambda p: vec(0, 0, 1))
    pile.tube([(0.084 * math.sin(a), 1.335 + 0.012 * math.cos(a), -0.012 + 0.086 * math.cos(a)) for a in np.linspace(0, math.tau, 17)], [0.021] * 17, 'MetalPlateDark', 'peito', 7, 60, 1.0, (0, 1, 0), False)
    pile.block((0, 1.347, 0.09), (0.06, 0.04, 0.03), 'MetalDark', 'peito', 0.006)
    glow.block((0.012, 1.35, 0.106), (0.018, 0.012, 0.006), 'ToxicGlow', 'peito', 0.002)
    ends(pile, body, seed=7, shoes=('pe', 'pe'), missing=((3,), ()))
    return pile, glow


def traje(body):
    m = base(body)
    tone = 'HazmatSuit'
    trousers(m, body, tone, (0.97, 0.97), 0.036, 9)
    shirt(m, body, tone, None, 0.036, blend=0.02, neck=None)
    sleeves(m, body, tone, (0.95, 0.95), 0.036, seed=9, gap=0.05)
    neck = body.m['neck']
    m.on('capuz', tone, 0.02).ball((0, neck + 0.25, -0.012), (0.222, 0.255, 0.236), 'cabeca', 0.03)
    m.cone((0, neck + 0.1, -0.01), (0, neck - 0.09, -0.01), 0.16, 0.15, 'peito', 0.05)
    m.box((0, neck + 0.265, 0.21), (0.152, 0.082, 0.07), 'cabeca', 0.006, None, 0.05, cut=True)
    m.on('rosto', skin).ball((0, neck + 0.25, -0.03), (0.2, 0.22, 0.19), 'cabeca')
    for s in (-1, 1): m.ball((s * 0.08, neck + 0.258, 0.176), (0.05, 0.045, 0.05), 'cabeca', 0.02, cut=True)
    m.stain('rosto', dark, inside(*pair(brush((0.08, neck + 0.256, 0.16), (0.076, 0.066, 0.1)))))
    m.stain('rosto', deep, inside(*pair(brush((0.08, neck + 0.258, 0.17), (0.054, 0.047, 0.08)))))
    m.stain('capuz', 'Rubber', inside(Shape('box', {'c': vec(0, neck + 0.265, 0.21), 's': vec(0.176, 0.106, 0.12), 'r': np.eye(3), 'round': 0.06}, 0, '')))
    bloody(m, ('camisa', 'calca'), [((-0.08, 1.02, 0.12), (0.1, 0.12, 0.1)), ((0.1, 0.72, 0.08), (0.06, 0.1, 0.09))], 10)
    m.on('camisa').ball((-0.085, 1.0, 0.14), (0.05, 0.065, 0.06), 'tronco', 0.004, cut=True)
    m.stain('pele', meat, splash((-0.085, 1.0, 0.1), (0.05, 0.05, 0.06), 3, 0.01))
    pile, glow = m.mesh(2400), Pile()
    for s, r in ((-1, 0.034), (1, 0.042)): eyeball(pile, glow, vec(s * 0.078, neck + 0.262, 0.122), r, euler(0, -s * 4), 'RotPale', 'ToxicGlow', dark, 'cabeca', s * 24)
    for x0, y0, x1, y1, w in ((-0.15, 0.31, -0.075, 0.345, 0.05), (0.06, 0.345, 0.15, 0.3, 0.045), (0.152, 0.22, 0.09, 0.19, 0.04), (-0.15, 0.215, -0.05, 0.188, 0.035)):
        a, b = vec(x0, neck + y0, 0), vec(x1, neck + y1, 0)
        q = [a, b, (a + b) / 2 + vec(0.01, 0.262 + neck - (a[1] + b[1]) / 2, 0) * vec(1, 0.75, 0)]
        q = [vec(p[0], p[1], 0.215 - abs(p[0]) * 0.32) for p in q]
        q += [p - vec(0, 0, 0.007) for p in q]
        pile.raw(q, [(0, 1, 2), (3, 5, 4), (0, 3, 4), (0, 4, 1), (1, 4, 5), (1, 5, 2), (2, 5, 3), (2, 3, 0)] if (q[1] - q[0])[0] * (q[2] - q[0])[1] - (q[1] - q[0])[1] * (q[2] - q[0])[0] > 0 else [(0, 2, 1), (3, 4, 5), (0, 4, 3), (0, 1, 4), (1, 5, 4), (1, 2, 5), (2, 3, 5), (2, 0, 3)], 'CharLens', 'cabeca')
    filter_ = vec(0, neck + 0.115, 0.2)
    pile.tube([filter_, filter_ + (0, -0.012, 0.05)], [0.05, 0.056], 'Rubber', 'cabeca', 12, 40)
    pile.tube([filter_ + (0, -0.012, 0.05), filter_ + (0, -0.02, 0.085)], [0.042, 0.042], 'ClothOlive', 'cabeca', 12, 40)
    for y in (1.0, 1.14): strap(pile, ring_on(m, y, 26, 0.005, layer='camisa'), 0.026, 'Rubber', 'tronco' if y < 1.1 else 'peito', 0.012, lambda p: vec(p[0], 0, p[2]))
    pile.tube([(0, 1.0, -0.2), (0, 1.03, -0.2), (0, 1.28, -0.2), (0, 1.32, -0.2)], [0.06, 0.078, 0.078, 0.05], 'MetalPlateDark', 'peito', 12, 50)
    pile.tube([(0, 1.31, -0.2), (0, 1.36, -0.2)], [0.022, 0.022], 'Brass', 'peito', 8)
    pile.block((0, 1.15, -0.14), (0.13, 0.2, 0.05), 'Rubber', 'peito', 0.01)
    hose = lambda p: {'peito': np.clip((1.52 - p[:, 1]) / 0.16, 0, 1), 'cabeca': 1 - np.clip((1.52 - p[:, 1]) / 0.16, 0, 1)}
    pile.tube([(0.0, 1.35, -0.2), (0.1, 1.38, -0.2), (0.2, 1.37, -0.1), (0.235, 1.38, 0.03), (0.17, 1.42, 0.16), (0.06, 1.47, 0.215)], [0.021] * 6, 'Rubber', hose, 8)
    spot, n = plate_on(pile, m, (0.0, 1.235, 0), (0, 0, 1), (0.11, 0.11), 'Hazard', 'peito', 0.002, 0.004, 0, 0.012)
    trefoil(pile, spot + n * 0.0075, facing(n), 0.046, 'Black', 'peito')
    ends(pile, body, ('Rubber', 'Rubber'), seed=9, tone='Rubber', lace=None, shaft=0.24, size=1.24)
    return pile, glow


def headgear(body, seed, hat=None, **spec):
    p, g = head(body, seed=seed, scale=0.96, **spec)
    if hat: dome_hat(p, body, *hat[0], **hat[1])
    return p, g


def capuz(m, body, tone, wide=1.0, name='capuz', open_=(0.146, 0.175), lean=-6):
    neck = body.m['neck']
    m.on(name, tone, 0.012)
    m.ball((0, neck + 0.275, -0.03), (0.232 * wide, 0.225, 0.245), 'cabeca', 0.03)
    m.cone((0, neck + 0.16, -0.03), (0, neck - 0.075, -0.02), 0.19 * wide, 0.155, 'cabeca', 0.05)
    m.ball((0, neck + 0.12, 0.035), (0.192 * wide, 0.12, 0.165), 'cabeca', 0.05)
    m.cone((0, neck + 0.02, -0.02), (0, neck - 0.09, -0.012), 0.15, 0.15, 'peito', 0.04)
    m.ball((0, neck + 0.315, 0.045), (0.206 * wide, 0.17, 0.18), 'cabeca', 0.04)
    m.ball((0, neck + 0.2, 0.17), (open_[0], open_[1], 0.17), 'cabeca', 0.02, euler(lean), cut=True)
    m.ball((0, neck + 0.235, -0.02), (0.196 * wide, 0.19, 0.2), 'cabeca', 0.01, cut=True)


def sondador(body):
    m = base(body, 1.05)
    tone = 'ClothOrange'
    trousers(m, body, tone, (0.97, 0.74), 0.022, 21)
    shirt(m, body, tone, None, 0.022, blend=0.01)
    sleeves(m, body, tone, (0.95, 0.72), 0.026, torn=(0, 7), seed=22)
    bloody(m, ('camisa', 'calca'), [((-0.1, 1.14, 0.12), (0.08, 0.13, 0.1)), ((-0.09, 0.9, 0.12), (0.05, 0.12, 0.09))], 23)
    m.stain(('camisa', 'mangas', 'calca'), 'Soot', any_of(splash((0.12, 1.02, 0.1), (0.07, 0.06, 0.08), 24, 0.03), splash((0.13, 0.6, 0.08), (0.07, 0.09, 0.07), 25, 0.03), splash((-0.3, 1.0, 0), (0.05, 0.07, 0.08), 26, 0.03)))
    pile, glow = m.mesh(2400), Pile()
    for s, e in lados:
        band(pile, m, body.at('braco' + e), body.at('antebraco' + e), 0.62, 0.034, 'Hazard', layer='mangas', reach=0.1)
        band(pile, m, body.at('braco' + e), body.at('antebraco' + e), 0.76, 0.02, 'EyeWhite', layer='mangas', reach=0.1)
        band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.72, 0.036, 'Hazard', layer='calca')
        band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.83, 0.02, 'EyeWhite', layer='calca')
        line = [onto(m, (s * 0.088, y, 0), (0, 0, 1), 0.007, layer='camisa')[0] for y in (1.3, 1.22, 1.14, 1.06, 0.98)]
        strap(pile, line, 0.034, 'Hazard', follow(m), 0.008, lambda p: vec(p[0] * 1.5, 0, 1))
        line = [onto(m, (s * 0.088, y, 0), (0, 0, -1), 0.007, layer='camisa')[0] for y in (0.98, 1.06, 1.14, 1.22, 1.3)]
        strap(pile, line, 0.034, 'Hazard', follow(m), 0.008, lambda p: vec(p[0] * 1.5, 0, -1))
    belt(pile, m, 0.945, 0.048, 'CharLeatherDark', 'quadril', 0.005, 'MetalLight', layer='camisa')
    hip = onto(m, (0, 0.87, 0), (0.92, 0, 0.35), 0.016)[0]
    pile.block(hip, (0.05, 0.1, 0.09), 'Leather', 'quadril', 0.012, euler(0, -20))
    pile.tube([hip + (0, 0.03, 0.02), hip + (0.004, 0.11, 0.03)], [0.013, 0.012], 'ClothRed', 'quadril', 7)
    pile.block(hip + (0.0, 0.085, -0.02), (0.012, 0.09, 0.022), 'MetalLight', 'quadril', 0.003)
    ends(pile, body, (skin, 'Leather'), seed=21, tone='BrassDark', sole='Rubber', lace='Hazard', shaft=0.22)
    p, g = headgear(body, 3, (('Hazard',), dict(kind='capacete', tilt=(4, 0, -5), band='Rubber')), hair='BarkDark', style='aba', nose='torto', eyes=(0.8, 1), grin=1)
    lamp = vec(0, body.m['neck'], 0) + vec(0.02, 0.45, 0.235)
    p.block(lamp - (0, 0, 0.012), (0.075, 0.055, 0.05), 'Rubber', 'cabeca', 0.01)
    p.tube([lamp + (0, 0, 0.01), lamp + (0, 0, 0.03)], [0.026, 0.03], 'MetalLight', 'cabeca', 10, 40)
    p.sphere(lamp + (0, 0, 0.029), (0.022, 0.022, 0.008), 'EyeWhite', 'cabeca', None, 4, 10)
    return pile.join(p), glow.join(g)


def capa(body):
    m = base(body)
    tone = 'ClothYellow'
    trousers(m, body, 'OliveDark', (0.97, 0.97), 0.022, 31)
    shirt(m, body, tone, 0.9, 0.036, blend=0.0, neck=None)
    m.cone((0.0, 1.16, 0.0), (0.0, 0.92, 0.0), 0.135, 0.175, 'quadril', 0.06)
    hem(m, 0.9)
    sleeves(m, body, tone, (0.93, 0.93), 0.038, seed=32, gap=0.09)
    capuz(m, body, tone)
    bloody(m, ('camisa',), [((0.04, 1.28, 0.15), (0.1, 0.13, 0.1)), ((0.02, 1.08, 0.16), (0.05, 0.1, 0.08))], 33)
    pile = m.mesh(2600)
    tails(pile, m, body, tone, 'HayDark', 0.935, 0.56, 7, 0.05, 34, 1.16)
    line = [onto(m, (0.0, y, 0), (0, 0, 1), 0.006, layer='camisa')[0] for y in np.linspace(1.25, 0.92, 7)]
    strap(pile, line, 0.05, 'HayDark', follow(m), 0.012, lambda p: vec(0, 0, 1))
    for y in (1.2, 1.1, 1.0, 0.93):
        q = onto(m, (0.0, y, 0), (0, 0, 1), 0.016, layer='camisa')[0]
        pile.tube([q - (0.034, 0, 0), q + (0.034, 0, 0)], [0.009, 0.009], 'WoodDark', 'tronco' if y < 1.15 else 'peito', 6)
    for s in (-1, 1): pocket(pile, m, s * 0.115, 0.99, (0.085, 0.075), tone, 'tronco', 'HayDark')
    for s, e in lados: band(pile, m, body.at('antebraco' + e), body.at('mao' + e), 0.8, 0.03, 'HayDark', layer='mangas')
    ends(pile, body, seed=31, tone='PineDark', sole='Rubber', lace=None, shaft=0.27, brim='MossRock', missing=((), (0, 1)))
    p, g = head(body, seed=4, scale=0.96, hair=None, nose='osso', eyes=(1, 1), ears=(0, 0), gaunt=1.0)
    return pile.join(p), g


def regata(body):
    m = base(body, 1.06)
    trousers(m, body, 'Denim', (0.97, 0.66), 0.02, 41, 0.93)
    shirt(m, body, 'ClothWhite', 0.9, 0.012, 0, 42, neck=(0.105, 0.13, 0.12))
    for s in (-1, 1): m.box((s * 0.215, 1.24, 0), (0.075, 0.13, 0.2), 'peito', 0.01, None, 0.05, cut=True)
    open_side(m, body, -1, ('camisa',), 43)
    bloody(m, ('camisa',), [((-0.1, 1.04, 0.1), (0.1, 0.12, 0.09)), ((0.03, 1.24, 0.12), (0.05, 0.1, 0.08))], 44)
    m.stain('camisa', 'KhakiLight', any_of(splash((0.1, 1.06, 0.1), (0.07, 0.09, 0.08), 45, 0.03), splash((0.0, 1.1, -0.12), (0.1, 0.12, 0.08), 46, 0.03)))
    for c, z in ((body.at('bracoD') + (0.03, -0.1, 0.03), (0.05, 0.07, 0.06)), (body.at('coxaE') * 1.0 + (0, -0.6, 0.05), (0.06, 0.05, 0.05))):
        m.stain('pele', meat, splash(c, z, 47, 0.015))
        m.stain('pele', deep, splash(c, vec(*z) * 0.7, 47, 0.01))
    pile = m.mesh(2400)
    belt(pile, m, 0.915, 0.042, 'CharLeatherDark', 'quadril', 0.004, 'Brass')
    for s in (-1, 1):
        front = [onto(m, (s * x, y, 0), (0, 0, 1), 0.006)[0] for x, y in ((0.085, 0.93), (0.09, 1.02), (0.092, 1.12), (0.09, 1.22), (0.088, 1.3))]
        over = [onto(m, (s * 0.088, 1.26, 0), (0, 1, z), 0.008)[0] for z in (0.5, -0.1, -0.7)]
        back = [onto(m, (s * x, y, 0), (0, 0, -1), 0.006)[0] for x, y in ((0.085, 1.28), (0.075, 1.18), (0.065, 1.06), (0.07, 0.93))]
        if s > 0: front = front[:3]
        strap(pile, front + (over + back if s < 0 else []), 0.03, 'ClothRed', follow(m), 0.009, (lambda p: vec(0, max(0, p[1] - 1.24) * 9, p[2] * 4)))
    ends(pile, body, seed=41, shoes=('bota', 'pe'), tone='Leather', shaft=0.17, missing=((), ()))
    tag = onto(m, (0.0, 1.235, 0), (0, 0, 1), 0.006)[0]
    pile.block(tag, (0.024, 0.034, 0.006), 'MetalLight', 'peito', 0.002)
    for s in (-1, 1): pile.tube([tag + (0, 0.015, 0)] + [onto(m, (s * x, y, 0), (0, 0, 1), 0.004)[0] for x, y in ((0.03, 1.28), (0.055, 1.32))], [0.0035] * 3, 'MetalLight', 'peito', 4)
    return pile, Pile()


def supervisor(body):
    m = base(body)
    trousers(m, body, 'ClothBrown', (0.72, 0.97), 0.02, 51, 0.94)
    shirt(m, body, 'ClothKhaki', 0.915, 0.02, 0, 52)
    sleeves(m, body, 'ClothKhaki', (0.42, 0.9), 0.026, torn=(6, 0), seed=53)
    bloody(m, ('camisa', 'mangas'), [((0.09, 1.3, 0.1), (0.11, 0.08, 0.1)), ((0.13, 1.14, 0.1), (0.05, 0.12, 0.09))], 54)
    m.stain('mangas', 'KhakiDark', any_of(splash(body.at('bracoE') + (0.05, -0.14, 0), (0.06, 0.08, 0.1), 55, 0.02)))
    pile = m.mesh(2400)
    belt(pile, m, 0.925, 0.04, 'CharLeatherDark', 'quadril', 0.006, 'Brass')
    tie(pile, m, body, 'ClothNavy', 'ClothBlue', 1.02, -0.05)
    pocket(pile, m, -0.1, 1.22, (0.075, 0.075), 'ClothKhaki', 'peito', 'KhakiDark')
    for i, tone in enumerate(('MetalLight', 'ClothRed')): pile.block(onto(m, (-0.09 - 0.022 * i, 1.268, 0), (0, 0, 1), 0.008)[0], (0.01, 0.04, 0.01), tone, 'peito', 0.002)
    collar(pile, m, body, 'KhakiLight')
    clip = onto(m, (0, 0.9, 0), (-0.9, 0, 0.4), 0.014)[0]
    pile.block(clip, (0.03, 0.06, 0.05), 'Rubber', 'quadril', 0.006, euler(0, 24))
    wrist = mix(body.at('antebracoE'), body.at('maoE'), 0.88)
    band(pile, m, body.at('antebracoE'), body.at('maoE'), 0.86, 0.022, 'Leather', 0.004)
    axis, out = side_of(body.at('antebracoE'), body.at('maoE'), -1)
    pile.tube([wrist + out * 0.036, wrist + out * 0.052], [0.021, 0.021], 'Brass', 'maoE', 10, 40)
    pile.tube([wrist + out * 0.05, wrist + out * 0.0535], [0.0165, 0.0165], 'EyeWhite', 'maoE', 10, 40)
    ends(pile, body, seed=51, tone='CharLeatherDark', lace='Black', shaft=0.15, missing=((1, 2), ()))
    return pile, Pile()


def collar(pile, m, body, tone, y=1.335, spread=0.05):
    for s in (-1, 1):
        rows = []
        for a in np.linspace(168, 18, 8):
            d = vec(math.sin(math.radians(a)) * s, 0, math.cos(math.radians(a)))
            top = vec(d[0] * 0.09, y + 0.06 - 0.035 * max(0, d[2]), -0.014 + d[2] * 0.09)
            low = vec(d[0] * 0.128, y + 0.012 - 0.03 * max(0, d[2]), -0.014 + d[2] * 0.128)
            if a < 40: low = low + vec(s * 0.012, -0.028, 0.012)
            rows.append([top, low] if s > 0 else [low, top])
        pile.sheet(rows, tone, 'peito', 0.013, 50)


def operador(body):
    m = base(body)
    tone = 'LabWhite'
    trousers(m, body, tone, (0.97, 0.97), 0.024, 61, dirt='SnowShadow')
    shirt(m, body, tone, None, 0.024, blend=0.01)
    sleeves(m, body, tone, (0.95, 0.95), 0.028, seed=62)
    bloody(m, ('camisa', 'mangas'), [((0.02, 1.3, 0.13), (0.07, 0.1, 0.09)), ((-0.12, 1.02, 0.1), (0.07, 0.07, 0.08))], 63)
    bloody(m, ('mangas',), [(body.at('maoE') + (0, 0.06, 0), (0.07, 0.08, 0.08)), (body.at('maoD') + (0, 0.04, 0), (0.07, 0.06, 0.08))], 64)
    pile, glow = m.mesh(2400), Pile()
    line = [onto(m, (0.0, y, 0), (0, 0, 1), 0.005, layer='camisa')[0] for y in np.linspace(1.24, 0.92, 7)]
    strap(pile, line, 0.03, 'Marble', follow(m), 0.01, lambda p: vec(0, 0, 1))
    for y in (1.21, 1.11, 1.01): pile.tube([onto(m, (0, y, 0), (0, 0, 1), 0.007, layer='camisa')[0], onto(m, (0, y, 0), (0, 0, 1), 0.016, layer='camisa')[0]], [0.011, 0.009], 'MetalPlate', 'tronco' if y < 1.1 else 'peito', 8, 40)
    pocket(pile, m, -0.098, 1.215, (0.08, 0.08), 'Marble', 'peito', 'SnowShadow')
    pile.tube([onto(m, (-0.108, 1.25, 0), (0, 0, 1), 0.008)[0] + (0, -0.03, 0), onto(m, (-0.108, 1.25, 0), (0, 0, 1), 0.008)[0] + (0, 0.022, 0)], [0.008, 0.008], 'Rubber', 'peito', 7)
    glow.sphere(onto(m, (-0.108, 1.25, 0), (0, 0, 1), 0.008)[0] + (0, 0.026, 0), 0.0075, 'ToxicGlow', 'peito', None, 4, 6)
    spot, n = plate_on(pile, m, (0.1, 1.22, 0), (0, 0, 1), (0.07, 0.045), 'ClothBlue', 'peito', 0.003, 0.003, 4, 0.01)
    digits(pile, spot + n * 0.006, facing(n), '04', 0.024, 'EyeWhite', 'peito')
    belt(pile, m, 0.945, 0.036, 'Marble', 'quadril', 0.004, 'MetalPlate', layer='camisa')
    mask = vec(0.0, 1.305, 0.165)
    pile.sphere(mask, (0.056, 0.046, 0.046), 'MetalDark', 'peito', euler(20), 6, 10)
    for s in (-1, 1):
        d = unit(vec(s * 0.8, -0.35, 0.55))
        pile.tube([mask + d * 0.035, mask + d * 0.062], [0.026, 0.028], 'MetalPlateDark', 'peito', 9, 40)
        pile.tube([mask + d * 0.062, mask + d * 0.074], [0.03, 0.03], 'ClothRed', 'peito', 9, 40)
        pile.tube([mask + (s * 0.05, 0.01, -0.01), (s * 0.115, 1.345, 0.06), (s * 0.1, 1.38, -0.06)], [0.005] * 3, 'ClothGray', 'peito', 5)
    ends(pile, body, ('EyeWhite', skin), seed=61, tone='ClothWhite', sole='ClothGray', lace=None, shaft=0.16)
    p, g = headgear(body, 5, (('LabWhite',), dict(kind='touca', tilt=(-4, 0, 4), band='Marble')), hair='CharFurDark', style='aba', nose='nariz', eyes=(1, 1), grin=-1)
    return pile.join(p), glow.join(g)


def casaco(body):
    m = base(body, 1.05)
    tone = 'ClothRed'
    trousers(m, body, 'SlateDark', (0.97, 0.97), 0.03, 71, dirt='SnowShadow')
    shirt(m, body, tone, 0.86, 0.05, neck=None)
    m.ball((0, 0.93, 0), (0.2, 0.1, 0.165), 'quadril', 0.05)
    hem(m, 0.85)
    sleeves(m, body, tone, (0.93, 0.93), 0.044, seed=72, gap=0.1)
    for y in (1.02, 1.14, 1.255):
        m.on('camisa').cone((0, y, 0), (0, y + 0.001, 0), 0.001, 0.001, 'tronco', 0.0)
    for s, e in lados:
        for t in (0.35, 0.72): fold(m, body.at('braco' + e), body.at('antebraco' + e), t, 0.108, 'braco' + e, 0.034, 0, 0, 0.012)
        for t in (0.3, 0.68): fold(m, body.at('antebraco' + e), body.at('mao' + e), t, 0.094, 'antebraco' + e, 0.032, 0, 0, 0.012)
    capuz(m, body, tone, 1.08)
    m.on('camisa').ball((-0.1, 1.08, 0.15), (0.06, 0.08, 0.05), 'tronco', 0.004, cut=True)
    m.on('forro', 'CharFur').ball((-0.1, 1.08, 0.105), (0.06, 0.08, 0.05), 'tronco')
    bloody(m, ('camisa', 'forro'), [((-0.07, 1.02, 0.15), (0.08, 0.1, 0.09)), ((0.07, 1.3, 0.14), (0.07, 0.07, 0.09))], 73)
    pile = m.mesh(2600)
    neck = body.m['neck']
    for i in range(26):
        a = math.tau * i / 26
        d = vec(math.sin(a), math.cos(a), 0)
        c = onto(m, (d[0] * 0.165, neck + 0.195 + d[1] * 0.195, -0.02), (0, 0, 1), -0.012, 0.4, 'capuz')[0]
        pile.spike(c - d * 0.022, c + d * (0.052 if i % 2 else 0.036) + vec(0, 0, 0.03 if i % 2 else 0.042), 0.034, 'CharFur' if i % 2 else 'MummyCloth', 'cabeca', 6, (0, 0, 0.012), 70, False, 3, 0.8, 0.1, (0, 0, 1))
    line = [onto(m, (0.0, y, 0), (0, 0, 1), 0.006, layer='camisa')[0] for y in np.linspace(1.25, 0.87, 8)]
    strap(pile, line, 0.03, 'Rubber', follow(m), 0.012, lambda p: vec(0, 0, 1))
    for y in (1.18, 1.02): strap(pile, ring_on(m, y, 26, 0.004, layer='camisa'), 0.022, 'Velvet', follow(m), 0.012, lambda p: vec(p[0], 0, p[2]))
    for s in (-1, 1): pocket(pile, m, s * 0.125, 0.94, (0.1, 0.085), tone, 'quadril', 'Velvet')
    ends(pile, body, ('ClothBlack', 'ClothBlack'), seed=71, tone='WinterShade', sole='Rubber', lace='MetalDark', shaft=0.26, size=1.26, brim='CharFur')
    p, g = head(body, seed=6, scale=0.96, hair=None, nose='osso', eyes=(1, 1), ears=(0, 0), gaunt=1.0, dark='WolfDark')
    for i in range(5): p.spike(vec(-0.05 + 0.025 * i, neck + 0.075, 0.175 - abs(i - 2) * 0.012), vec(-0.05 + 0.025 * i, neck + (0.0 if i % 2 else 0.02), 0.18 - abs(i - 2) * 0.012), 0.009, 'GlacierIce', 'mandibula', 5)
    return pile.join(p), g


def eletricista(body):
    m = base(body, 1.03)
    trousers(m, body, 'RoofBlue', (0.97, 0.7), 0.024, 81)
    shirt(m, body, 'ClothGray', None, 0.014)
    sleeves(m, body, 'ClothGray', (0.36, 0.94), 0.02, torn=(6, 0), seed=82)
    m.cover('pele', 'peitilho', 'RoofBlue', torso_, 0.026)
    m.box((0, 1.4, 0), (0.5, 0.19, 0.5), 'peito', 0.003, None, 0.0, cut=True)
    for s in (-1, 1): m.box((s * 0.25, 1.24, 0), (0.135, 0.14, 0.3), 'peito', 0.004, None, 0.03, cut=True)
    m.box((0, 1.24, -0.2), (0.3, 0.17, 0.17), 'peito', 0.004, None, 0.02, cut=True)
    bloody(m, ('camisa', 'peitilho'), [((0.08, 1.27, 0.1), (0.1, 0.09, 0.1)), ((0.12, 1.06, 0.1), (0.05, 0.1, 0.08))], 83)
    pile = m.mesh(2500)
    for s in (-1, 1):
        path = [onto(m, (s * 0.088, y, 0), (0, 0, 1), 0.006)[0] for y in (1.175, 1.23, 1.28)] + [onto(m, (s * 0.084, 1.25, 0), (0, 1, z), 0.008)[0] for z in (0.5, -0.1, -0.7)] + [onto(m, (s * x, y, 0), (0, 0, -1), 0.007)[0] for x, y in ((0.078, 1.27), (0.066, 1.18), (0.055, 1.07))]
        strap(pile, path, 0.036, 'RoofBlue', follow(m), 0.011, lambda p: vec(0, max(0, p[1] - 1.22) * 9, p[2] * 4))
        pile.block(path[0] + (0, 0.006, 0.006), (0.044, 0.034, 0.012), 'Brass', 'peito', 0.004)
        pocket(pile, m, s * 0.1, 0.79, (0.085, 0.09), 'ClothNavy', 'quadril')
    pocket(pile, m, 0.0, 1.13, (0.12, 0.085), 'ClothNavy', 'peito', 'RoofBlue')
    belt(pile, m, 0.945, 0.05, 'Leather', 'quadril', 0.005, 'Brass', layer='peitilho')
    for i, (a, tone) in enumerate(((62, 'ClothRed'), (82, 'Hazard'), (278, 'MetalLight'), (298, 'ClothRed'))):
        d = vec(math.sin(math.radians(a)), 0, math.cos(math.radians(a)))
        q = onto(m, (0, 0.88, 0), d, 0.014, 0.3, 'calca')[0]
        pile.block(q, (0.048, 0.085, 0.03), 'CharLeatherDark', 'quadril', 0.006, euler(0, a))
        pile.tube([q + (0, 0.01, 0), q + (0, 0.085, 0) + d * 0.006], [0.011, 0.012], tone, 'quadril', 7)
    ends(pile, body, ('Rubber', skin), seed=81, tone='CharLeatherDark', shaft=0.2, lace='Hazard')
    return pile, Pile()


def paciente(body):
    m = base(body, 0.95)
    shirt(m, body, 'PlasterMint', 0.9, 0.024, neck=(0.1, 0.08, 0.12))
    sleeves(m, body, 'PlasterMint', (0.34, 0.34), 0.034, seed=92, folds=False)
    m.on('faixas', 'Paper')
    e, a, b, c, h, j, k = body.limb(1)
    for t in (0.1, 0.3, 0.5, 0.7): fold(m, b, c, t, 0.058 - 0.014 * t, 'antebraco' + e, 0.027, (12, -10, 8, -14)[int(t * 5)], 8, 0.004)
    e, a, b, c, h, j, k = body.limb(-1)
    for t in (0.16, 0.36, 0.56): fold(m, j, k, t, 0.07 - 0.012 * t, 'canela' + e, 0.036, (12, -10, 8)[int(t * 5) % 3], 6, 0.004)
    bloody(m, ('camisa',), [((0.03, 1.05, 0.12), (0.1, 0.12, 0.09)), ((-0.08, 1.3, 0.1), (0.07, 0.06, 0.09))], 93)
    bloody(m, ('faixas',), [(mix(b * (-1, 1, 1), c * (-1, 1, 1), 0.45), (0.06, 0.05, 0.06)), (mix(j, k, 0.3) + (0, 0, 0.05), (0.05, 0.05, 0.05))], 94)
    for q, z in ((body.at('coxaD') + (0.03, -0.24, 0.07), (0.05, 0.08, 0.05)), (body.at('canelaD') + (0, -0.12, 0.05), (0.035, 0.06, 0.04))):
        m.stain('pele', meat, splash(q, z, 95, 0.015))
        m.stain('pele', deep, splash(q, vec(*z) * 0.68, 95, 0.01))
    pile = m.mesh(2400)
    tails(pile, m, body, 'PlasterMint', 'PineLight', 0.935, 0.56, 24, 0.045, 96, 1.2, closed_=True)
    for x, y in ((0.08, 1.2), (-0.09, 1.14), (0.06, 1.0), (-0.05, 0.98), (-0.1, 1.24), (0.11, 1.1)): pile.block(onto(m, (x, y, 0), (0, 0, 1), 0.0025, layer='camisa')[0], (0.018, 0.018, 0.006), 'PineMid', 'tronco' if y < 1.1 else 'peito', 0.002, euler(0, 0, 45))
    band(pile, m, body.at('antebracoE'), body.at('maoE'), 0.86, 0.024, 'EyeWhite', 0.004)
    arm = mix(body.at('antebracoE'), body.at('maoE'), 0.3) + vec(0.0, 0, 0.052)
    pile.tube([arm, arm + (0, 0.02, 0.03), arm + (-0.03, -0.1, 0.05), arm + (-0.02, -0.26, 0.03), arm + (0.02, -0.36, 0.05)], [0.007] * 5, 'GlacierIce', 'antebracoE', 6)
    pile.block(arm, (0.034, 0.026, 0.012), 'EyeWhite', 'antebracoE', 0.004)
    ends(pile, body, seed=91, shoes=('pe', 'pe'), missing=((), (2, 3)))
    return pile, Pile()


def trefoil(pile, center, frame, r, tone, bone):
    for i in range(3):
        a0 = math.radians(30 + 120 * i)
        ring = [(math.cos(a0 + math.radians(x)) * r, math.sin(a0 + math.radians(x)) * r) for x in (-30, -10, 10, 30)] + [(math.cos(a0 + math.radians(x)) * r * 0.32, math.sin(a0 + math.radians(x)) * r * 0.32) for x in (30, -30)]
        points = [vec(*center) + frame @ vec(x, y, 0) for x, y in ring]
        pile.raw(points, [(0, 1, 2), (0, 2, 3), (0, 3, 4), (0, 4, 5)], tone, bone)
    points = [vec(*center) + frame @ vec(math.cos(math.tau * i / 10) * r * 0.2, math.sin(math.tau * i / 10) * r * 0.2, 0) for i in range(10)]
    pile.raw(points, [(0, i, i + 1) for i in range(1, 9)], tone, bone)


heads = [
    dict(hair='BarkDark', style='ralo'),
    dict(hair='WoodDark', style='franja', nose='nariz', eyes=(1, 0.75)),
    dict(hair='CharFurDark', style='falho', ears=(0, 1), nose='torto', grin=1),
    dict(hair='WoodLight', style='longo', nose='nariz', gaunt=0.9),
    dict(eyes=(1, 0), hair=None, grin=-1),
    dict(hair='ClothGray', style='coque', nose='nariz')]

def esguio(body, tone='RotPale'):
    q, at = body.m, body.at
    m = Massa(0.0108, 0.04)
    m.on('pele', tone)
    chest, waist, hip, neck = q['chest'], q['waist'], q['hip'], q['neck']
    m.box((0, chest + 0.07, 0.0), (0.135, 0.125, 0.098), 'peito', 0.05, None, 0.08)
    m.ball((0, chest + 0.13, -0.055), (0.145, 0.1, 0.075), 'peito', 0.05)
    m.ball((0, waist + 0.02, -0.018), (0.088, 0.12, 0.064), 'tronco', 0.05)
    m.ball((0, hip + 0.012, -0.006), (0.105, 0.068, 0.082), 'quadril', 0.045)
    m.ball((0.085, hip + 0.045, 0.045), (0.035, 0.04, 0.03), 'quadril', 0.03, None, True)
    m.cone((0.14, q['shoulder'][1] + 0.01, -0.02), (0.04, neck, -0.03), 0.038, 0.04, 'peito', 0.045, True)
    m.cone((0.012, chest + 0.155, 0.095), (0.135, chest + 0.19, 0.045), 0.013, 0.014, 'peito', 0.012, True)
    cage = []
    for i in range(6):
        y = chest + 0.125 - 0.04 * i
        for s in (-1, 1): cage.append(('peito' if i < 4 else 'tronco', [onto(m, (0, y - 0.028 * (1 - math.cos(math.radians(a))) / 2, 0), (s * math.sin(math.radians(a)), 0, -math.cos(math.radians(a))), 0.0005)[0] for a in (30, 62, 92, 118, 142, 163)]))
    bars = [Shape('cone', {'a': path[k], 'b': path[k + 1], 'ra': 0.013, 'rb': 0.013}, 0.007, bone) for bone, path in cage for k in range(5)]
    for bar in bars: m.put(bar, False)
    m.stain('pele', skin, both_of(slab(1, waist + 0.02, chest + 0.135), opposite(inside(*bars)), lambda p: 0.145 - np.abs(p[:, 0])))
    for s, e in lados:
        a, b, c, h, j, k = body.limb(s)[1:]
        m.ball(a, (0.056, 0.058, 0.056), 'braco' + e, 0.03)
        m.cone(a, b, 0.046, 0.032, 'braco' + e, 0.025)
        m.ball(mix(a, b, 0.38) + (0, 0, 0.012), (0.041, 0.075, 0.043), 'braco' + e, 0.025)
        m.ball(b + (0, 0, -0.012), (0.034, 0.036, 0.038), 'antebraco' + e, 0.015)
        m.cone(b, c, 0.034, 0.024, 'antebraco' + e, 0.018)
        m.ball(mix(b, c, 0.26) + (s * 0.004, 0, 0.0), (0.04, 0.085, 0.043), 'antebraco' + e, 0.025)
        m.cone(h, j, 0.064, 0.043, 'coxa' + e, 0.03)
        m.ball(mix(h, j, 0.35) + (0, 0, 0.016), (0.056, 0.12, 0.062), 'coxa' + e, 0.03)
        m.ball(j + (0, 0, 0.012), (0.045, 0.044, 0.048), 'canela' + e, 0.018)
        m.cone(j, k, 0.042, 0.032, 'canela' + e, 0.02)
        m.ball(mix(j, k, 0.28) + (0, 0, -0.018), (0.042, 0.09, 0.045), 'canela' + e, 0.03)
        m.stain('pele', meat, both_of(ragged(along(b, c, 0.3, 1.4), 7 + s, 0.09, 0.03), m.near('pele', ('antebraco' + e, 'mao' + e))))
        m.stain('pele', meat, both_of(ragged(along(j, k, 0.42, 1.4), 9 + s, 0.09, 0.03), m.near('pele', ('canela' + e, 'pe' + e))))
    c = vec(0.05, waist + 0.05, 0.06)
    m.on('pele').ball(c, (0.052, 0.07, 0.04), 'tronco', 0.01, cut=True)
    m.stain('pele', meat, splash(c, (0.085, 0.1, 0.07), 4, 0.012))
    m.stain('pele', deep, splash(c, (0.06, 0.076, 0.06), 4, 0.008))
    return m


def garras(pile, glow, body, m, seed=1):
    waist, chest, neck = body.m['waist'], body.m['chest'], body.m['neck']
    for i in range(9):
        y = body.m['hip'] + 0.05 + (neck - 0.05 - body.m['hip'] - 0.05) * i / 8
        bone = 'quadril' if y < waist else 'tronco' if y < chest else 'peito'
        spot, n = onto(m, (0, y, 0), (0, 0, -1), -0.01)
        long = 0.05 + 0.04 * math.sin(math.pi * i / 8)
        pile.spike(spot, spot + vec(0, -0.018, -long), 0.022, 'Bone', bone, 6, (0, 0.008, 0), 70, False, 3, 0.7)
    for i, (x, y) in enumerate(((0.055, 0.075), (0.03, 0.04), (0.066, 0.03), (0.046, 0.0))):
        spot, n = onto(m, (x, waist + y, 0), (0, 0, 1), 0.002)
        glow.sphere(spot, 0.014 - 0.002 * (i % 2), 'ToxicGlow', 'tronco', None, 4, 7)
    for s, e in lados:
        a, b, c = body.limb(s)[1:4]
        d = unit(b - a)
        pile.spike(b + (0, 0.01, -0.02), b + (s * 0.02, 0.03, -0.15), 0.02, 'Bone', 'antebraco' + e, 6, (0, -0.012, 0))
        hand(pile, body, s, meat, 'Black', 1.22, 24, 1.7, 1.75, 0.085, deep, 380, 0.92, seed=seed + s, wrist=0.0235)
        foot(pile, body, s, meat, 'Black', 1.1, 300, deep, 0.045, 3, 1.18, 0.031)


def macacao_rasgado(body):
    m = esguio(body)
    trousers(m, body, 'ClothOrange', (0.3, 0.44), 0.02, 101, dirt=None, folds=False)
    m.on('calca').box((0, body.m['hip'] + 0.6, 0), (0.5, 0.52, 0.5), 'quadril', 0.003, euler(0, 0, 5), 0.0, cut=True)
    bloody(m, ('calca',), [((0.1, 0.8, 0.08), (0.07, 0.09, 0.08))], 102)
    pile, glow = m.mesh(2700), Pile()
    garras(pile, glow, body, m, 5)
    hip = body.m['hip']
    for s, e in lados: band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.36, 0.03, 'Hazard', 0.006, 'calca', 14, 0.008)
    back = [onto(m, (0, hip + 0.04, 0), (math.sin(a), 0, math.cos(a)), -0.004)[0] for a in np.radians([130, 150, 170, 190, 215])]
    sheet_flap(pile, back, [p * vec(1.15, 0, 1.6) + vec(0, hip - 0.3, 0) for p in back], 'ClothOrange', ('quadril', 'panoT'), 5, 0.09, 103, 0.012, 'BruteDark', 0.02, 1.6)
    belt(pile, m, hip + 0.055, 0.03, 'Rubber', 'quadril', 0.004)
    return pile, glow


def camisa_forca(body):
    m = esguio(body)
    chest, waist = body.m['chest'], body.m['waist']
    trousers(m, body, 'MummyCloth', (0.62, 0.36), 0.02, 111, dirt='Mud', folds=False)
    m.cover('pele', 'camisa', 'Canvas', ('peito', 'tronco'), 0.016)
    hem(m, waist + 0.04, 'tronco', 7, 0.1, 112, 0.12, 0.034)
    m.ball((0, body.m['neck'] + 0.02, 0.03), (0.08, 0.07, 0.1), 'peito', 0.01, cut=True)
    m.ball((-0.1, chest + 0.02, 0.1), (0.06, 0.075, 0.09), 'peito', 0.004, cut=True)
    sleeves(m, body, 'Canvas', (0.44, 0.66), 0.02, torn=(7, 7), seed=113, folds=False)
    bloody(m, ('camisa',), [((0.05, chest + 0.12, 0.1), (0.07, 0.09, 0.08)), ((-0.1, chest + 0.02, 0.08), (0.085, 0.1, 0.09))], 114)
    pile, glow = m.mesh(2700), Pile()
    garras(pile, glow, body, m, 6)
    for y, bone in ((chest + 0.12, 'peito'), (chest + 0.02, 'peito')):
        strap(pile, ring_on(m, y, 26, 0.004, layer='camisa'), 0.026, 'Leather', follow(m), 0.011, lambda p: vec(p[0], 0, p[2]))
        pile.block(onto(m, (0.035, y, 0), (0, 0, 1), 0.012, layer='camisa')[0], (0.034, 0.036, 0.012), 'MetalLight', bone, 0.004)
    for s, e in lados:
        a, b, c = body.limb(s)[1:4]
        edge = mix(a, b, 0.86) if s < 0 else mix(b, c, 0.3)
        limb = 'braco' + e if s < 0 else 'antebraco' + e
        axis, out = side_of(a if s < 0 else b, b if s < 0 else c, s)
        pile.sheet([[edge + out * x + axis * y + vec(0, 0, z * w) for x, y, w in ((0.03, 0, 1), (0.05, 0.13, 1.1), (0.045, 0.27 + 0.03 * (z > 0), 1.2))] for z in (-0.014, 0.014)], 'Leather', limb, 0.009)
        pile.block(edge + out * 0.047 + axis * 0.25, (0.02, 0.034, 0.04), 'MetalLight', limb, 0.004, np.stack([out, -axis, vec(0, 0, 1)], axis=1))
    return pile, glow


def cobaia_solta(body):
    m = esguio(body)
    chest, waist = body.m['chest'], body.m['waist']
    trousers(m, body, 'PlasterCream', (0.4, 0.64), 0.02, 121, dirt='KhakiDark', folds=False)
    m.cover('pele', 'camisa', 'PlasterCream', ('peito', 'tronco'), 0.016)
    m.box((0, chest - 0.4, 0), (0.4, 0.42, 0.4), 'peito', 0.003, euler(0, 0, -24), 0.0, cut=True)
    notches(m, (0, 0, 0), 0.12, chest + 0.02, 'peito', 7, 122, 0.08, 0.03)
    m.ball((0, body.m['neck'] + 0.02, 0.03), (0.09, 0.08, 0.11), 'peito', 0.01, cut=True)
    m.box((0.2, chest + 0.2, 0), (0.1, 0.3, 0.3), 'peito', 0.004, euler(0, 0, 14), 0.0, cut=True)
    sleeves(m, body, 'PlasterCream', (0.4, 0.02), 0.02, torn=(7, 0), seed=123, folds=False)
    bloody(m, ('camisa', 'calca', 'mangas'), [((-0.05, chest + 0.12, 0.1), (0.07, 0.07, 0.08)), ((0.05, body.m['hip'], 0.1), (0.07, 0.08, 0.08))], 124)
    pile, glow = m.mesh(2700), Pile()
    garras(pile, glow, body, m, 7)
    y = body.m['neck'] - 0.03
    pile.tube([(0.076 * math.sin(a), y + 0.012 * math.cos(a), -0.02 + 0.08 * math.cos(a)) for a in np.linspace(0, math.tau, 17)], [0.02] * 17, 'MetalPlateDark', 'peito', 7, 60, 1.0, (0, 1, 0), False)
    glow.block((0.0, y + 0.012, 0.08), (0.03, 0.014, 0.008), 'Red', 'peito', 0.002)
    for i, (x, t) in enumerate(((-0.05, 'Rubber'), (0.05, 'ClothRed'))): pile.tube([(x, y, -0.075), (x * 1.6, y - 0.09, -0.15), (x * 1.9, y - 0.26, -0.13 - 0.02 * i)], [0.007] * 3, t, 'peito', 5)
    for s, e in lados:
        c, frame = body.at('mao' + e), facing(body.at('antebraco' + e) - body.at('mao' + e))
        pile.tube([c + frame @ vec(0.036 * math.sin(a), 0.036 * math.cos(a), 0.05) for a in np.linspace(0, math.tau, 13)], [0.013] * 13, 'MetalPlate', 'antebraco' + e, 6, 60, 1.0, tuple(frame[:, 2]), False)
    return pile, glow


def marujo(body):
    m = esguio(body)
    chest, waist, hip = body.m['chest'], body.m['waist'], body.m['hip']
    trousers(m, body, 'ClothNavy', (0.44, 0.7), 0.02, 131, dirt=None, folds=False)
    m.cover('pele', 'camisa', 'EyeWhite', ('peito', 'tronco'), 0.016)
    hem(m, waist + 0.07, 'tronco', 8, 0.11, 132, 0.12, 0.034, 0.72, 9)
    m.ball((0, body.m['neck'] + 0.02, 0.03), (0.092, 0.09, 0.11), 'peito', 0.01, cut=True)
    m.ball((0.03, chest - 0.02, 0.12), (0.075, 0.1, 0.09), 'peito', 0.004, cut=True)
    sleeves(m, body, 'EyeWhite', (0.3, 0.46), 0.02, torn=(7, 7), seed=133, folds=False)
    bloody(m, ('camisa', 'mangas'), [((0.03, chest + 0.03, 0.1), (0.095, 0.14, 0.09))], 134)
    pile, glow = m.mesh(2600), Pile()
    garras(pile, glow, body, m, 8)
    for s, e in lados:
        a, b, c = body.limb(s)[1:4]
        for t in ((0.22, 0.42) if s < 0 else (0.22, 0.42, 0.62, 0.82)): band(pile, m, a, b, t, 0.028, 'ClothNavy', 0.004, 'mangas', 12, 0.008, 0.09)
    for i in range(4):
        y = chest - 0.045 + 0.052 * i
        arc = [math.radians(a) for a in np.linspace(52, 336, 23)]
        strap(pile, [onto(m, (0, y, 0), (math.sin(a), 0, math.cos(a)), 0.004, 0.3, 'camisa')[0] for a in arc], 0.026, 'ClothNavy', follow(m), 0.008, lambda p: vec(p[0], 0, p[2]))
    path = [onto(m, (0, hip + 0.055, 0), (math.sin(a), 0, math.cos(a)), 0.012)[0] for a in np.linspace(-math.pi, math.pi, 21)]
    pile.tube(path, [0.013] * 21, 'Rope', 'quadril', 6, 70, 1.0, (0, 1, 0), False)
    knot = onto(m, (0.05, hip + 0.055, 0), (0, 0, 1), 0.018)[0]
    pile.sphere(knot, 0.022, 'Rope', 'quadril', None, 5, 7)
    for x, low in ((0.03, 0.16), (-0.02, 0.21)): pile.tube([knot, knot + (x * 0.6, -low * 0.5, 0.02), knot + (x, -low, 0.012)], [0.011, 0.011, 0.012], 'Rope', 'quadril', 6)
    return pile, glow


def rasgado(body, seed, brain=False, hair=None, style='ralo', **spec):
    def crane(m, P, R):
        m.on('pele').ball(P(0.02, 0.5, 0.0), R(0.14, 0.085, 0.16), 'cabeca', 0.008, None, cut=True)
        m.stain('pele', 'Bone', inside(brush(P(0.02, 0.5, 0.0), R(0.155, 0.1, 0.175))))
        m.on('miolo', meat)
        for x in (-0.03, 0.065):
            for z in (-0.09, -0.03, 0.03, 0.085): m.ball(P(x, 0.448 - abs(z) * 0.32, z), R(0.054, 0.042, 0.036), 'cabeca', 0.006)
    p, g = head(body, 'RotPale', skin, seed=seed, scale=0.9, gape=1.0, jaw=0.94, nose='osso', wounds=(crane,) if brain else (), hair=hair, style=style, gaunt=1.2, wide=0.92, ball='Black', sockets='Black', **spec)
    neck = body.m['neck']
    for i in range(8):
        a = (i - 3.5) / 3.5 * 1.0
        c = vec(math.sin(a) * 0.076, neck + 0.132, 0.082 + math.cos(a) * 0.078)
        if i in (1, 2, 5, 6): p.spike(c, c + (math.sin(a) * 0.012, -0.066, 0.012), 0.0105, 'CharTeeth', 'cabeca', 5)
        c = vec(math.sin(a) * 0.074, neck + 0.074, 0.062 + math.cos(a) * 0.088)
        if i in (0, 3, 4, 7): p.spike(c, c + (math.sin(a) * 0.016, 0.062, 0.014), 0.0105, 'CharTeeth', 'mandibula', 5)
    return p, g


def mordaca(body, seed):
    p, g = rasgado(body, seed, hair='CharFurDark', style='falho')
    neck = body.m['neck']
    N = lambda x, y, z: vec(x * 0.9, neck + y * 0.9, z * 0.9)
    for x in (-0.07, -0.024, 0.024, 0.07): p.tube([N(x, 0.17, 0.2 - abs(x) * 0.5), N(x * 1.05, 0.11, 0.232 - abs(x) * 0.5), N(x, 0.045, 0.21 - abs(x) * 0.5)], [0.008] * 3, 'MetalPlate', 'cabeca', 6)
    for y in (0.17, 0.045):
        p.sheet([[N(math.sin(a) * (0.12 + 0.35 * y), y - 0.013, 0.02 + math.cos(a) * 0.182), N(math.sin(a) * (0.12 + 0.35 * y), y + 0.013, 0.02 + math.cos(a) * 0.182)] for a in np.radians(np.linspace(-84, 84, 11))], 'MetalPlateDark', 'cabeca', 0.012, 60)
    for s in (-1, 1): p.sheet([[N(s * math.sin(a) * 0.206, 0.1 + 0.05 * k - 0.016, math.cos(a) * 0.205 - 0.012), N(s * math.sin(a) * 0.206, 0.1 + 0.05 * k + 0.016, math.cos(a) * 0.205 - 0.012)][::s] for k, a in enumerate(np.radians([64, 95, 130, 165]))], 'Leather', 'cabeca', 0.011, 60)
    return p, g


def corredor(only=None, which=None):
    body = Morto('corredor', hip=0.93, knee=0.5, ankle=0.1, waist=1.04, chest=1.19, neck=1.43, top=1.86, shoulder=(0.17, 1.365, -0.01), elbow=(0.255, 1.06, -0.03), wrist=(0.275, 0.735, 0.0), stance=0.09)
    for i, make in enumerate((lambda: rasgado(body, 3, True), lambda: rasgado(body, 6, hair='WolfDark', style='longo', eyes=(1, 0.8)), lambda: mordaca(body, 9))):
        if not only or i in only: body.wear('h%d' % i, *make(), kind='cabeca')
    for name, make in (('todos0', macacao_rasgado), ('ilha0', marujo), ('tundra_deserto0', camisa_forca), ('deserto0', cobaia_solta)):
        if not which or name in which: body.wear(name, *make(body))
    return body


def barrigudo(body, tone=skin):
    q, at = body.m, body.at
    chest, waist, hip, neck = q['chest'], q['waist'], q['hip'], q['neck']
    m = Massa(0.0135, 0.05)
    m.on('pele', tone)
    m.box((0, chest + 0.1, -0.02), (0.235, 0.13, 0.15), 'peito', 0.07, None, 0.1)
    m.ball((0.1, chest + 0.075, 0.11), (0.11, 0.085, 0.08), 'peito', 0.05, None, True)
    m.ball((0, waist + 0.02, -0.03), (0.235, 0.19, 0.18), 'tronco', 0.08)
    m.ball((0, hip + 0.0, -0.01), (0.25, 0.13, 0.19), 'quadril', 0.07)
    m.cone((0.2, q['shoulder'][1] + 0.03, -0.03), (0.05, neck + 0.03, -0.03), 0.085, 0.085, 'peito', 0.07, True)
    for s, e in lados:
        a, b, c, h, j, k = body.limb(s)[1:]
        m.ball(a, (0.112, 0.112, 0.112), 'braco' + e, 0.05)
        m.cone(a, b, 0.1, 0.078, 'braco' + e, 0.05)
        m.ball(mix(a, b, 0.6) + (s * 0.02, -0.03, -0.02), (0.085, 0.1, 0.09), 'braco' + e, 0.04)
        m.cone(b, c, 0.076, 0.05, 'antebraco' + e, 0.03)
        m.ball(mix(b, c, 0.35) + (s * 0.01, 0, 0), (0.075, 0.09, 0.078), 'antebraco' + e, 0.03)
        m.cone(h, j, 0.152, 0.1, 'coxa' + e, 0.06)
        m.ball(mix(h, j, 0.4) + (s * 0.02, 0, 0), (0.135, 0.15, 0.14), 'coxa' + e, 0.05)
        m.cone(j, k, 0.096, 0.072, 'canela' + e, 0.03)
        m.ball(mix(j, k, 0.4) + (0, 0, -0.015), (0.095, 0.12, 0.1), 'canela' + e, 0.03)
    c = vec(0, waist + 0.09, 0.16)
    m.ball(c, (0.2, 0.21, 0.15), 'tronco', 0.03, cut=True)
    m.stain('pele', meat, splash(c, (0.235, 0.245, 0.2), 4, 0.02))
    m.stain('pele', deep, splash(c, (0.2, 0.21, 0.17), 5, 0.015))
    return m


def pancudo(body, tone=skin, seed=6):
    waist = body.m['waist']
    c = vec(0, waist + 0.055, 0.085)
    m = Massa(0.0135, 0.05)
    m.on('pele', tone)
    m.ball(c, (0.385, 0.36, 0.375), 'barriga', 0.05)
    m.ball(c + (0, -0.13, 0.05), (0.35, 0.265, 0.34), 'barriga', 0.1)
    m.ball(c + (0.17, 0.06, 0.2), (0.17, 0.17, 0.16), 'barriga', 0.09)
    m.ball(c + (-0.16, -0.1, 0.24), (0.16, 0.15, 0.13), 'barriga', 0.08)
    m.ball(c + (0, -0.15, 0.415), (0.032, 0.026, 0.04), 'barriga', 0.02, cut=True)
    random = sorte.Random(seed)
    veins = []
    for i in range(7):
        a = math.tau * i / 7 + random.uniform(-0.3, 0.3)
        path = []
        for t in np.linspace(0.35, 1.35, 9):
            d = vec(math.sin(a + 0.25 * math.sin(t * 5 + i)) * math.sin(t), math.cos(a + 0.25 * math.sin(t * 5 + i)) * math.sin(t), math.cos(t))
            path.append(onto(m, c, d, 0.002, 0.7)[0])
        veins.append(path)
    m.on('veia', 'ToxicDark', 0.012)
    for path in veins:
        for k in range(8): m.cone(path[k], path[k + 1], 0.0135 - 0.001 * k, 0.0125 - 0.001 * k, 'barriga', 0.004)
    split = [onto(m, c, unit(vec(x, y, 0.8)), 0.0, 0.7, 'pele')[0] for x, y in ((0.3, 0.36), (0.24, 0.16), (0.3, -0.05), (0.2, -0.24))]
    m.on('pele')
    for k in range(3): m.cone(split[k], split[k + 1], 0.03 - 0.006 * abs(k - 1), 0.03 - 0.006 * abs(k - 0.6), 'barriga', 0.01, cut=True)
    cut = [stroke(split[k], split[k + 1], 0.056 - 0.01 * abs(k - 1), 0.056 - 0.01 * abs(k - 0.6)) for k in range(3)]
    m.stain('pele', meat, ragged(inside(*cut), 5, 0.08, 0.014))
    m.stain('pele', dark, both_of(ragged(inside(brush(c + (0, -0.36, 0.1), (0.5, 0.2, 0.5)), brush(c + (-0.3, 0.16, 0.1), (0.13, 0.12, 0.2))), 7, 0.16, 0.04)))
    pile, glow = m.mesh(1500), Pile()
    for k in range(3):
        a, b = split[k], split[k + 1]
        n = unit((a + b) / 2 - c)
        glow.tube([a - n * 0.012, (a + b) / 2 - n * 0.008, b - n * 0.012], [0.017, 0.024 if k == 1 else 0.019, 0.017], 'ToxicLight', 'barriga', 7)
        for t in (0.2, 0.7):
            q = mix(a, b, t)
            side = unit(np.cross(b - a, n))
            pile.tube([q - side * 0.045 + n * 0.004, q + n * 0.014, q + side * 0.045 + n * 0.004], [0.007] * 3, 'RotFleshDark', 'barriga', 5)
    spots = [(0.62, 0.42, 0.7, 0.062), (0.5, 0.62, 0.62, 0.04), (-0.62, 0.3, 0.72, 0.056), (-0.42, 0.5, 0.75, 0.036), (-0.75, 0.1, 0.5, 0.044), (-0.18, -0.5, 0.85, 0.05), (0.62, -0.5, 0.6, 0.052), (0.88, 0.05, 0.2, 0.05), (-0.92, -0.1, 0.05, 0.056), (-0.8, 0.42, -0.1, 0.04), (0.9, 0.36, -0.12, 0.042), (-0.02, 0.72, 0.7, 0.036)]
    for x, y, z, r in spots:
        spot, n = onto(m, c, (x, y, z), 0.0, 0.7)
        frame = facing(n)
        pile.sphere(spot - n * r * 0.35, (r * 1.45, r * 1.45, r * 0.95), meat, 'barriga', frame, 5, 9)
        glow.sphere(spot + n * r * 0.22, (r, r, r * 0.86), 'ToxicGlow' if r > 0.045 else 'ToxicLight', 'barriga', frame, 6, 9)
    return m, pile, glow


def bolhas(pile, glow, body, m, seed=1):
    for s, e in lados:
        a, b, c = body.limb(s)[1:4]
        for t, turn, r in ((0.3, 60, 0.034), (0.62, 95, 0.042), (0.85, 35, 0.026)):
            d = vec(math.sin(math.radians(turn)) * s, 0.1, math.cos(math.radians(turn)))
            spot, n = onto(m, mix(a, b, t), d, 0.0, 0.2)
            pile.sphere(spot - n * r * 0.35, (r * 1.4, r * 1.4, r * 0.9), meat, 'braco' + e, facing(n), 4, 8)
            glow.sphere(spot + n * r * 0.2, (r, r, r * 0.85), 'ToxicGlow', 'braco' + e, facing(n), 5, 8)


def inchar(body, dress, hands=(skin, skin), shoes=('pe', 'pe'), boots_='Rubber', seed=1):
    m = barrigudo(body)
    after = dress(m)
    pile = m.mesh(2300)
    b_, belly, glow = pancudo(body, seed=6 + seed)
    pile.join(belly)
    waist, chest = body.m['waist'], body.m['chest']
    ribs_ = Massa(0.012, 0.05)
    for s in (-1, 1): ribs(ribs_, body, s, waist + 0.06, chest + 0.02, 3, 0.215, 0.18, bone='tronco', radius=0.015, front=150, back=70)
    pile.join(ribs_.mesh(500))
    for i in range(5):
        a = 0.5 * i
        pile.tube([(-0.1 + 0.045 * i, waist - 0.03 + 0.03 * math.sin(i * 2), 0.03), (-0.08 + 0.045 * i, waist - 0.02 + 0.05 * math.cos(i * 2), 0.085), (-0.06 + 0.045 * i, waist - 0.04 - 0.02 * math.sin(i), 0.04)], [0.026, 0.03, 0.026], meat, 'tronco', 7)
    bolhas(pile, glow, body, m, seed)
    for i, (s, e) in enumerate(lados):
        hand(pile, body, s, hands[i], 'Bone', 1.5, 26, 1.2, 0.92, 0.026, dark if hands[i] == skin else None, 360, 1.15, seed=seed + i, glove=hands[i] != skin, wrist=0.036)
        if shoes[i] == 'pe': foot(pile, body, s, skin, 'Bone', 1.5, 320, dark, 0.014, 4, 1.0, 0.05)
        else: boot(pile, body, s, boots_, 'Black', 0.2, None, scale=1.42, grow=0.004, triangles=340)
    if after: after(pile, glow, m)
    return pile, glow


def rasgo_barriga(m, body, name, seed, low=0.0, wide=0.33):
    chest = body.m['chest']
    m.on(name).ball((0, body.m['waist'] + 0.05 + low, 0.13), (wide, 0.27, 0.3), 'tronco', 0.004, cut=True)
    notches(m, (0, 0, 0.05), 0.29, body.m['waist'] + 0.24 + low, 'tronco', 9, seed, 0.12, 0.045, 0.9, 0.004, (-85, 85))


def cozinheiro(body):
    chest, waist, hip = body.m['chest'], body.m['waist'], body.m['hip']

    def dress(m):
        trousers(m, body, 'ClothNavy', (0.97, 0.8), 0.02, 201, hip + 0.09, folds=False)
        shirt(m, body, 'ClothWhite', waist - 0.06, 0.022, 0, 202, neck=(0.13, 0.1, 0.15))
        rasgo_barriga(m, body, 'camisa', 203)
        sleeves(m, body, 'ClothWhite', (0.36, 0.3), 0.028, torn=(7, 6), seed=204, gap=0.2, folds=False)
        bloody(m, ('camisa', 'mangas'), [((0.05, chest + 0.12, 0.18), (0.14, 0.1, 0.12)), ((-0.2, chest, 0.1), (0.08, 0.1, 0.1))], 205)

        def after(pile, glow, m):
            path = [onto(m, (0, hip + 0.1, 0), (math.sin(a), 0, math.cos(a)), 0.006, 0.5)[0] for a in np.radians(np.linspace(60, 300, 18))]
            strap(pile, path, 0.034, 'ClothRed', 'quadril', 0.012, lambda p: vec(p[0], 0, p[2]))
            for s in (-1, 1): sheet_flap(pile, [onto(m, (0, hip + 0.08, 0), (math.sin(a) * s, 0, math.cos(a)), 0.012, 0.5)[0] for a in np.radians((14, 34, 56, 76))], [vec(s * x, hip - 0.36, z) for x, z in ((0.08, 0.3), (0.18, 0.29), (0.28, 0.24), (0.33, 0.12))], 'Marble', ('quadril', 'panoD' if s > 0 else 'panoE'), 5, 0.06, 206 + s, 0.013, 'ClothGray', 0.02, 1.5)
            for s, e in lados: band(pile, m, body.at('braco' + e), body.at('antebraco' + e), 0.3, 0.02, 'ClothNavy', 0.006, 'mangas', reach=0.16)
        return after
    return inchar(body, dress, (skin, skin), ('bota', 'pe'), 'Rubber', 1)


def tecnico(body):
    chest, waist, hip = body.m['chest'], body.m['waist'], body.m['hip']

    def dress(m):
        trousers(m, body, 'LabWhite', (0.97, 0.97), 0.022, 211, None, dirt='SnowShadow', folds=False)
        shirt(m, body, 'LabWhite', None, 0.024, 0, 212, neck=(0.13, 0.1, 0.15))
        rasgo_barriga(m, body, 'camisa', 213, 0.02, 0.35)
        m.on('calca').ball((0, waist + 0.05, 0.13), (0.35, 0.27, 0.3), 'tronco', 0.004, cut=True)
        sleeves(m, body, 'LabWhite', (0.93, 0.62), 0.03, torn=(0, 7), seed=214, gap=0.2, folds=False)
        bloody(m, ('camisa', 'mangas', 'calca'), [((-0.04, chest + 0.13, 0.18), (0.12, 0.1, 0.12)), ((0.17, hip - 0.12, 0.16), (0.1, 0.13, 0.12))], 215)

        def after(pile, glow, m):
            for s in (-1, 1):
                for y in (chest + 0.12, chest + 0.03):
                    q = onto(m, (s * 0.15, y, 0), (0, 0, 1), 0.006, 0.5)[0]
                    pile.tube([q, q + (-s * 0.05, -0.03, 0.02)], [0.006, 0.003], 'Marble', 'peito', 5)
                    pile.tube([q, q + (0, 0, 0.008)], [0.012, 0.011], 'MetalPlate', 'peito', 8, 40)
            spot, n = plate_on(pile, m, (0.165, chest + 0.16, 0), (0, 0, 1), (0.09, 0.055), 'ClothBlue', 'peito', 0.004, 0.003, 0, 0.012)
            digits(pile, spot + n * 0.008, facing(n), '11', 0.03, 'EyeWhite', 'peito')
            glow.tube([onto(m, (-0.17, chest + 0.16, 0), (0, 0, 1), 0.01)[0] + (0, k * 0.03, 0) for k in (-1, 1)], [0.009, 0.009], 'ToxicGlow', 'peito', 6)
        return after
    return inchar(body, dress, (skin, 'EyeWhite'), ('bota', 'bota'), 'ClothWhite', 2)


def vigia(body):
    chest, waist, hip = body.m['chest'], body.m['waist'], body.m['hip']

    def dress(m):
        trousers(m, body, 'ClothNavy', (0.8, 0.97), 0.022, 221, hip + 0.08, dirt='KhakiDark', folds=False)
        shirt(m, body, 'SteelGrayLight', waist - 0.05, 0.022, 0, 222, neck=(0.13, 0.1, 0.15))
        rasgo_barriga(m, body, 'camisa', 223)
        sleeves(m, body, 'SteelGrayLight', (0.4, 0.4), 0.03, torn=(6, 0), seed=224, gap=0.2, folds=False)
        bloody(m, ('camisa', 'mangas'), [((0.03, chest + 0.14, 0.18), (0.15, 0.09, 0.12))], 225)

        def after(pile, glow, m):
            path = [onto(m, (0, hip + 0.1, 0), (math.sin(a), 0, math.cos(a)), 0.006, 0.5)[0] for a in np.radians(np.linspace(52, 308, 20))]
            strap(pile, path, 0.05, 'CharLeatherDark', 'quadril', 0.016, lambda p: vec(p[0], 0, p[2]))
            q = onto(m, (0, hip + 0.03, 0), (1, 0, 0.1), 0.02, 0.5)[0]
            pile.block(q, (0.045, 0.14, 0.09), 'CharLeatherDark', 'quadril', 0.01)
            spot, n = plate_on(pile, m, (0.16, chest + 0.15, 0), (0, 0, 1), (0.06, 0.07), 'Brass', 'peito', 0.004, 0.006, 45, 0.016)
            pile.sheet([[q_, q_ + vec(0.03 * (-1) ** i * 0 - 0.012, -0.01, 0.0)] for i, q_ in enumerate([onto(m, (0.004, y, 0), (0, 0, 1), 0.01, 0.5)[0] for y in np.linspace(chest + 0.2, chest + 0.1, 4)])], 'ClothBlack', 'peito', 0.012, 60)
            for s, e in lados: band(pile, m, body.at('braco' + e), body.at('antebraco' + e), 0.42, 0.05, 'ClothNavy', 0.006, 'mangas', reach=0.16)
        return after
    return inchar(body, dress, (skin, skin), ('bota', 'bota'), 'Rubber', 3)


def papada(body, seed, **spec):
    p, g = head(body, skin, dark, seed=seed, scale=1.02, gaunt=-0.6, jaw=1.08, neck=False, gape=0.6, **spec)
    neck = body.m['neck']
    m = Massa(0.0115, 0.04)
    m.on('pele', skin)
    m.ball((0, neck + 0.045, 0.05), (0.19, 0.085, 0.165), 'cabeca', 0.05)
    m.ball((0, neck - 0.03, 0.03), (0.215, 0.09, 0.185), 'peito', 0.03)
    m.cone((0, neck - 0.1, -0.03), (0, neck + 0.16, -0.03), 0.14, 0.13, 'cabeca', 0.05)
    m.stain('pele', dark, ragged(lambda q: 0.012 - np.abs(q[:, 1] - neck - 0.004 - 0.02 * np.abs(q[:, 0]) / 0.2), seed, 0.1, 0.006))
    p.join(m.mesh(420))
    for x, y, z, r in ((0.15, 0.3, 0.1, 0.03), (-0.13, 0.42, 0.06, 0.036), (0.1, 0.13, 0.148, 0.02)):
        c = vec(x, neck + y * 1.02, z)
        n = unit(vec(x, (y - 0.28) * 1.2, z))
        p.sphere(c, (r * 1.4, r * 1.4, r), meat, 'cabeca', facing(n), 4, 8)
        g.sphere(c + n * r * 0.5, (r, r, r * 0.8), 'ToxicGlow', 'cabeca', facing(n), 5, 8)
    return p, g


def inchado(only=None, which=None):
    body = Morto('inchado', hip=0.84, knee=0.45, ankle=0.12, waist=0.99, chest=1.2, neck=1.46, top=1.94, shoulder=(0.285, 1.375, -0.02), elbow=(0.43, 1.1, 0.0), wrist=(0.465, 0.84, 0.05), stance=0.165, arms=14, legs=3)
    body.bone('barriga', (0, 1.08, 0.02), 'tronco')
    for i, spec in enumerate((dict(hair=None, eyes=(0.7, 1.15)), dict(hair='CharFurDark', style='monge', nose='nariz', eyes=(1.1, 0)), dict(hair='WoodDark', style='ralo', nose='torto', eyes=(0.8, 1), grin=1))):
        if not only or i in only: body.wear('h%d' % i, *papada(body, 11 + i, **spec), kind='cabeca')
    for name, make in (('todos0', cozinheiro), ('tundra_deserto0', tecnico), ('ilha_deserto0', vigia)):
        if not which or name in which: body.wear(name, *make(body))
    return body


gallop = {'quadril': (62, 0, 2), 'tronco': (4, 0, 0), 'peito': (0, 5, 0), 'cabeca': (-58, 0, 8), 'mandibula': (30, 0, 0), 'bracoE': (-110, 0, -8), 'antebracoE': (-20, 0, 0), 'bracoD': (-60, 0, 8), 'antebracoD': (-40, 0, 0), 'maoE': (36, 0, 0), 'maoD': (36, 0, 0), 'coxaE': (-100, 0, -5), 'canelaE': (60, 0, 0), 'coxaD': (-50, 0, 5), 'canelaD': (50, 0, 0)}


looks = {'ilha0': sondador, 'ilha1': capa, 'ilha2': regata, 'ilha_deserto3': supervisor, 'tundra0': operador, 'tundra1': casaco, 'todos2': eletricista, 'tundra3': paciente, 'deserto0': jaleco, 'deserto1': guarda, 'deserto2': cobaia, 'deserto3': traje}


def zumbi(only=None, which=None):
    body = Morto('zumbi')
    for i, spec in enumerate(heads):
        if only and i not in only: continue
        body.wear('h%d' % i, *head(body, seed=i + 1, scale=0.96, **spec), kind='cabeca')
    for name, make in looks.items():
        if which and name not in which: continue
        body.wear(name, *make(body), sealed=make in (sondador, capa, operador, casaco, guarda, traje))
    return body


def colosso(body, tone=dark, light=skin):
    m = Massa(0.0185, 0.07)
    m.on('pele', tone)
    m.box((0, 1.98, -0.06), (0.42, 0.24, 0.27), 'peito', 0.12, None, 0.17)
    m.ball((-0.02, 2.14, -0.2), (0.46, 0.22, 0.27), 'peito', 0.12)
    m.ball((0.2, 2.02, 0.16), (0.24, 0.17, 0.13), 'peito', 0.06, None, True)
    m.ball((0.31, 1.72, -0.08), (0.17, 0.26, 0.2), 'peito', 0.12, None, True)
    m.ball((0, 1.46, 0.0), (0.27, 0.27, 0.215), 'tronco', 0.12)
    for y in (1.36, 1.49, 1.62): m.ball((0.075, y, 0.175), (0.082, 0.062, 0.06), 'tronco', 0.03, None, True)
    m.ball((0, 1.14, -0.01), (0.27, 0.17, 0.215), 'quadril', 0.1)
    m.cone((-0.3, 2.13, -0.08), (-0.06, 2.24, 0.03), 0.15, 0.13, 'peito', 0.1)
    m.cone((0.34, 2.17, -0.08), (0.06, 2.24, 0.03), 0.18, 0.13, 'peito', 0.1)
    a, b, c, h, j, k = body.limb(-1)[1:]
    m.ball(a + (0.0, 0.0, 0), (0.2, 0.19, 0.2), 'bracoE', 0.07)
    m.cone(a, b, 0.155, 0.105, 'bracoE', 0.06)
    m.ball(mix(a, b, 0.45) + (0, 0, 0.05), (0.125, 0.19, 0.13), 'bracoE', 0.06)
    m.ball(mix(a, b, 0.5) + (-0.02, 0, -0.06), (0.12, 0.2, 0.11), 'bracoE', 0.06)
    m.cone(b, c, 0.108, 0.07, 'antebracoE', 0.05)
    m.ball(mix(b, c, 0.3) + (-0.02, 0, 0.0), (0.12, 0.2, 0.125), 'antebracoE', 0.05)
    a, b, c, h, j, k = body.limb(1)[1:]
    m.ball(a + (0.05, 0.06, -0.02), (0.33, 0.31, 0.32), 'bracoD', 0.09)
    m.ball(a + (0.16, 0.22, -0.02), (0.17, 0.15, 0.18), 'bracoD', 0.06)
    m.cone(a, b, 0.24, 0.17, 'bracoD', 0.08)
    m.ball(mix(a, b, 0.5) + (0.03, 0, 0.08), (0.19, 0.24, 0.17), 'bracoD', 0.07)
    m.cone(b, c, 0.185, 0.2, 'antebracoD', 0.07)
    m.ball(mix(b, c, 0.45) + (0.04, 0, 0.02), (0.205, 0.25, 0.2), 'antebracoD', 0.08)
    frame = facing(c - b)
    for i in range(8):
        d = frame @ vec(math.cos(math.tau * i / 8), math.sin(math.tau * i / 8), 0)
        swirl = frame @ vec(math.cos(math.tau * (i + 0.7) / 8), math.sin(math.tau * (i + 0.7) / 8), 0)
        m.chain([mix(b, c, 0.02) + d * 0.1, mix(b, c, 0.42) + (d + swirl) * 0.092 + (0.03, 0, 0), mix(b, c, 1.0) + swirl * 0.15], [0.055, 0.082, 0.06], 'antebracoD', 0.022)
    for i in range(5):
        t = -0.7 + 0.42 * i
        m.chain([a + (-0.22 + 0.03 * i, 0.24, 0.14 - 0.1 * abs(t)), a + (0.02 + 0.1 * t, 0.2 - 0.05 * i, 0.27 - 0.05 * abs(t)), a + (0.17 + 0.05 * t, -0.16, 0.2 - 0.09 * i)], [0.05, 0.085, 0.05], 'bracoD', 0.025)
    for s, e in lados:
        h, j, k = body.limb(s)[4:]
        m.cone(h + (0, 0.02, 0), j, 0.205, 0.13, 'coxa' + e, 0.08)
        m.ball(mix(h, j, 0.42) + (s * 0.03, 0, 0.04), (0.175, 0.24, 0.175), 'coxa' + e, 0.07)
        m.ball(j + (0, 0, 0.03), (0.125, 0.12, 0.125), 'canela' + e, 0.04)
        m.cone(j, k, 0.125, 0.085, 'canela' + e, 0.05)
        m.ball(mix(j, k, 0.3) + (0, 0, -0.045), (0.12, 0.18, 0.12), 'canela' + e, 0.05)
    c = vec(0, 1.84, 0.3)
    m.on('pele').ball(c, (0.215, 0.255, 0.2), 'peito', 0.03, cut=True)
    m.stain('pele', light, any_of(inside(brush((0, 1.48, 0.2), (0.2, 0.26, 0.2))), inside(*pair(brush((0.2, 2.0, 0.26), (0.2, 0.16, 0.13))))))
    m.stain('pele', meat, ragged(inside(brush((0.62, 2.12, 0.1), (0.4, 0.22, 0.26)), brush(body.at('antebracoD') + (0.05, -0.3, 0.0), (0.4, 0.26, 0.4))), 3, 0.24, 0.05))
    m.stain('pele', meat, splash(c, (0.27, 0.31, 0.24), 4, 0.03))
    m.stain('pele', deep, splash(c, (0.22, 0.26, 0.24), 5, 0.02))
    veins = []
    for path, bone in (([(-0.09, 1.64, 0.24), (-0.17, 1.5, 0.22), (-0.14, 1.36, 0.22)], 'tronco'), ([(0.1, 1.62, 0.24), (0.2, 1.52, 0.2), (0.19, 1.38, 0.18)], 'tronco')):
        spots = []
        for t in np.linspace(0, 1, 7):
            q = mix(path[0], path[1], t * 2) if t < 0.5 else mix(path[1], path[2], t * 2 - 1)
            for _ in range(4): q = q - m.value(q[None])[0] * m.gradient(q[None])[0]
            spots.append(q - m.gradient(q[None])[0] * 0.005)
        veins.append((bone, spots))
    m.on('veia', 'ToxicDark', 0.015)
    for bone, spots in veins:
        thick = [0.007 + 0.021 * math.sin(math.pi * (0.12 + 0.88 * i / 6)) for i in range(7)]
        for i in range(6): m.cone(spots[i], spots[i + 1], thick[i], thick[i + 1], bone, 0.012)
    return m


def coracao(pile, glow, body):
    c = body.at('coracao')
    m = Massa(0.014, 0.05)
    m.on('carne', 'ToxicLight')
    m.ball(c + (0.01, 0.0, 0.0), (0.125, 0.145, 0.105), 'coracao', 0.03)
    m.ball(c + (-0.05, 0.075, 0.01), (0.075, 0.07, 0.07), 'coracao', 0.03)
    m.ball(c + (0.06, 0.085, 0.0), (0.06, 0.06, 0.06), 'coracao', 0.03)
    m.stain('carne', 'ToxicGlow', ragged(inside(brush(c + (0.02, -0.01, 0.08), (0.095, 0.105, 0.1))), 5, 0.1, 0.02))
    glow.join(m.mesh(420))
    for a, tip in (((-0.05, 0.13, 0.0), (-0.1, 0.25, -0.06)), ((0.05, 0.13, 0.0), (0.09, 0.26, -0.06)), ((0.1, -0.04, 0.0), (0.24, -0.1, -0.05)), ((-0.1, -0.05, 0.0), (-0.21, -0.06, -0.04)), ((0.0, -0.13, 0.0), (0.03, -0.25, -0.05))):
        pile.tube([c + a, mix(c + a, c + tip, 0.5) + (0, 0, 0.03), c + tip], [0.03, 0.024, 0.03], meat, 'coracao', 7)


def placas(pile, body):
    for s, e in lados:
        name = 'placa' + e
        base_ = body.at(name)
        m = Massa(0.013, 0.05)
        m.on('osso', 'Bone')
        for i in range(4):
            y = 1.665 + i * 0.118
            grow = (0.94, 1.0, 1.0, 0.9)[i]
            path = [(s * 0.31 * grow, y + 0.035, 0.13), (s * 0.275 * grow, y + 0.02, 0.27), (s * 0.17 * grow, y, 0.375), (s * 0.032, y - 0.022, 0.415)]
            for k in range(3): m.cone(path[k], path[k + 1], (0.04, 0.043, 0.04, 0.03)[k], (0.043, 0.04, 0.03, 0.02)[k], name, 0.012)
        m.cone((s * 0.05, 1.63, 0.405), (s * 0.046, 2.03, 0.405), 0.024, 0.026, name, 0.03)
        m.stain('osso', meat, ragged(lambda p, s=s: s * p[:, 0] - 0.262, 8, 0.1, 0.03))
        pile.join(m.mesh(620))


def tentaculos(body):
    pile, glow = Pile(), Pile()
    for name, d, L, curl in (('tentaculoA', (0.8, 0.85, -0.5), 1.25, (0.1, 0.3, 0.95)), ('tentaculoB', (-0.95, 0.75, -0.4), 1.35, (-0.1, 0.35, 0.93)), ('tentaculoC', (0.4, 0.3, -1), 1.0, (0.5, 0.5, 0.7)), ('tentaculoD', (-0.55, 0.05, -1), 0.95, (-0.5, 0.45, 0.72))):
        a, d, curl = body.at(name), unit(vec(*d)), unit(vec(*curl))
        points = [a - d * 0.05, a + d * L * 0.16, a + d * L * 0.34 + vec(0, 0.03, 0), a + d * L * 0.52 + curl * L * 0.05, a + d * L * 0.66 + curl * L * 0.17, a + d * L * 0.72 + curl * L * 0.34]
        radii = [0.115, 0.095, 0.078, 0.064, 0.05, 0.036]
        pile.tube(points, radii, meat, name, 9, 70)
        for i in range(1, 5):
            for t in (0.0, 0.5): pile.tube([mix(points[i], points[i + 1], t), mix(points[i], points[i + 1], t + 0.2)], [radii[i] * (1.1 - 0.1 * t), radii[i] * (1.06 - 0.1 * t)], deep, name, 9, 70)
        tip = points[-1]
        pile.spike(tip - curl * 0.02, tip + curl * L * 0.3 + vec(0, -0.12, 0) * L, 0.05, 'Bone', name, 7, (0, 0.05, 0.02))
        for i in range(4):
            q = mix(points[i], points[i + 1], 0.5)
            glow.sphere(q + vec(0, radii[i] * 0.85, 0.02), 0.045 - 0.007 * i, 'ToxicGlow', name, None, 5, 8)
    return pile, glow


def marreta(body, kind, seed):
    pile, glow = Pile(), Pile()
    c = body.at('maoD') + vec(0.01, -0.12, 0.03)
    m = Massa(0.017, 0.05)
    m.on('carne', meat)
    m.ball(c + (0, 0.02, 0), (0.27, 0.25, 0.28), 'maoD', 0.08)
    m.ball(c + (0.1, -0.12, 0.08), (0.18, 0.15, 0.18), 'maoD', 0.07)
    m.ball(c + (-0.1, -0.1, 0.05), (0.17, 0.16, 0.18), 'maoD', 0.07)
    m.on('osso', 'Bone', 0.02)
    random = sorte.Random(seed)
    if kind != 'concreto':
        for d in ((0.5, -0.85, 0.2), (-0.35, -0.9, 0.35), (0.1, -0.7, 0.75), (0.75, -0.35, 0.6), (-0.6, -0.4, 0.65)):
            d = unit(vec(*d))
            m.ball(c + d * 0.21, (0.105, 0.105, 0.09), 'maoD', 0.02, facing(d))
    if kind == 'concreto':
        m.on('bloco', 'Concrete')
        frame = euler(12, 24, 16)
        m.box(c + (0.02, -0.14, 0.04), (0.27, 0.22, 0.24), 'maoD', 0.02, frame, 0.02)
        for i in range(6):
            q = c + (0.02, -0.14, 0.04) + frame @ vec(random.choice((-1, 1)) * 0.27, random.uniform(-0.22, 0.22), random.choice((-1, 1)) * 0.24)
            m.ball(q, (0.08, 0.07, 0.08), 'maoD', 0.01, cut=True)
        m.stain('bloco', 'ConcreteDark', ragged(lambda p: c[1] - 0.24 - p[:, 1], 3, 0.3, 0.06))
        m.stain('bloco', deep, any_of(splash(c + (0.1, -0.26, 0.26), (0.16, 0.1, 0.14), 4, 0.04)))
    pile.join(m.mesh(1100))
    if kind == 'concreto':
        for x, y, z, dx, dy, dz in ((0.2, -0.3, 0.1, 0.4, -0.6, 0.3), (0.05, -0.34, 0.2, 0.1, -0.7, 0.6), (-0.15, -0.3, 0.05, -0.5, -0.7, 0.1), (0.28, -0.05, 0.15, 0.9, 0.1, 0.3), (-0.05, -0.33, -0.1, -0.1, -0.8, -0.5)):
            a = c + (x, y, z)
            d = unit(vec(dx, dy, dz))
            pile.tube([a - d * 0.1, a + d * 0.12, a + d * 0.2 + vec(0.03, 0.04, 0.02), a + d * 0.25 + vec(0.08, 0.05, 0.02)], [0.017] * 4, 'Rust', 'maoD', 6)
    else:
        for i in range(11):
            a = math.tau * i / 11 + random.uniform(-0.2, 0.2)
            tilt = random.uniform(-0.85, 0.35)
            d = unit(vec(math.cos(a), tilt, math.sin(a)))
            b = c + d * 0.2
            pile.spike(b, b + d * random.uniform(0.16, 0.3), 0.062, 'Bone', 'maoD', 7, tuple(vec(0, 0.02, 0)))
    if kind == 'corrente':
        a, b = body.at('antebracoD'), body.at('maoD')
        for turn in range(36):
            t = turn / 35
            q = mix(a, b, 0.14 + 0.66 * t)
            ang = t * math.tau * 2.1
            r = 0.25 + 0.012 * math.sin(t * math.pi)
            spot = q + vec(math.cos(ang) * r + 0.025, 0, math.sin(ang) * r + 0.012)
            frame = facing(vec(-math.sin(ang), -0.12, math.cos(ang))) @ euler(0, 0, 90 * (turn % 2))
            ring = [spot + frame @ vec(math.cos(w) * 0.03, 0, math.sin(w) * 0.062) for w in np.linspace(0, math.tau, 7)]
            pile.tube(ring, [0.014] * 7, 'Rust' if turn % 5 else 'MetalPlateDark', 'antebracoD', 4, 70, 1.0, tuple(frame @ vec(0, 1, 0)), False)
        for i in range(4):
            q = c + (0.24, -0.16 - 0.075 * i, -0.06)
            pile.tube([q + vec(math.cos(w) * 0.026 * (i % 2), math.sin(w) * 0.044, math.cos(w) * 0.026 * (1 - i % 2)) for w in np.linspace(0, math.tau, 9)], [0.0125] * 9, 'Rust', 'maoD', 5, 70, 1.0, (1, 0, 0) if i % 2 == 0 else (0, 0, 1), False)
    return pile, glow


def massa_bruta(body, dress, arm, seed):
    m = colosso(body)
    after = dress(m)
    pile, glow = m.mesh(4200), Pile()
    coracao(pile, glow, body)
    placas(pile, body)
    p, g = marreta(body, arm, seed)
    pile.join(p)
    glow.join(g)
    for i in range(8):
        t = i / 7
        x = -0.36 + 0.92 * t
        spot, n = onto(m, (x, 2.02, -0.2), (0.25 * x, 0.55, -0.8), -0.02, 0.7)
        pile.spike(spot, spot + unit(n + vec(0, 0.45, -0.1)) * (0.2 + 0.13 * math.sin(math.pi * t) + 0.05 * (i % 2)), 0.062, 'Bone', 'peito' if x < 0.42 else 'bracoD', 7, (0, 0.03, 0.02))
    for i in range(7):
        spot, n = onto(m, (0.0, 1.3 + 0.1 * i, 0), (0, 0, -1), -0.02, 0.7)
        pile.spike(spot, spot + vec(0, -0.03, -0.12), 0.04, 'Bone', 'tronco' if i < 3 else 'peito', 6)
    for t, turn, r in ((0.12, 40, 0.07), (0.3, 72, 0.055), (0.55, 28, 0.062), (0.75, 60, 0.045)):
        spot, n = onto(m, mix(body.at('bracoD'), body.at('antebracoD'), t), (math.sin(math.radians(turn)), 0.15, math.cos(math.radians(turn))), 0.0, 0.6)
        pile.sphere(spot - n * r * 0.35, (r * 1.45, r * 1.45, r * 0.95), deep, 'bracoD', facing(n), 5, 9)
        glow.sphere(spot + n * r * 0.22, (r, r, r * 0.86), 'ToxicGlow', 'bracoD', facing(n), 6, 9)
    hand(pile, body, -1, dark, 'Bone', 2.25, 26, 1.4, 1.25, 0.075, deep, 480, 1.1, seed=seed, wrist=0.034)
    for s, e in lados: foot(pile, body, s, dark, 'Bone', 2.05, 380, deep, 0.07, 3, 1.05, 0.042)
    after(pile, glow, m)
    return pile, glow


def bermuda(m, body, tone, seed, ends=(0.74, 0.46)):
    trousers(m, body, tone, ends, 0.028, seed, 1.23, dirt=None, folds=False)
    for (s, e), end in zip(lados, ends):
        h, j, k = body.limb(s)[4:]
        if end < 0.5: trim(m, h, j, end * 2, 'coxa' + e, 8, 0.13, seed + 3 * s, 0.8, 0.23, 0.055)
        else: trim(m, j, k, (end - 0.5) * 2, 'canela' + e, 8, 0.13, seed + 3 * s, 0.6, 0.21, 0.055)
    bloody(m, ('calca',), [((0.1, 0.98, 0.22), (0.13, 0.16, 0.14))], seed)


def bruto_conves(body):
    def dress(m):
        bermuda(m, body, 'ClothOrange', 301)

        def after(pile, glow, m):
            belt(pile, m, 1.2, 0.075, 'CharLeatherDark', 'quadril', 0.008, 'MetalPlate', 0.024, layer='calca')
            for s, e in lados: band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.5, 0.06, 'Hazard', 0.008, 'calca', 16, 0.01, 0.4)
            line = [onto(m, (x, y, 0.0), (0, 0, 1), 0.012, 0.7)[0] for x, y in ((-0.17, 1.24), (-0.2, 1.4), (-0.24, 1.56))]
            strap(pile, line, 0.075, 'ClothOrange', follow(m), 0.016, lambda p: vec(p[0], 0, 0.3))
            back = [onto(m, (x, y, 0.0), (0, 0, -1), 0.012, 0.7)[0] for x, y in ((-0.17, 1.24), (-0.18, 1.42), (-0.2, 1.62), (-0.23, 1.8))]
            strap(pile, back, 0.075, 'ClothOrange', follow(m), 0.016, lambda p: vec(p[0], 0, -0.3))
            hook = onto(m, (0.05, 2.0, -0.1), (-0.8, 0.5, -0.3), -0.03, 0.8)[0]
            pile.tube([hook, hook + (-0.1, 0.12, -0.03), hook + (-0.2, 0.1, -0.04), hook + (-0.23, 0.0, -0.03), hook + (-0.16, -0.06, -0.02)], [0.022, 0.022, 0.022, 0.018, 0.004], 'MetalLight', 'peito', 7)
        return after
    return massa_bruta(body, dress, 'corrente', 31)


def bruto_reator(body):
    def dress(m):
        bermuda(m, body, 'LabWhite', 311, (0.46, 0.76))
        m.stain('calca', 'SnowShadow', ragged(lambda p: 0.6 - p[:, 1], 312, 0.3, 0.05))

        def after(pile, glow, m):
            belt(pile, m, 1.2, 0.07, 'Rubber', 'quadril', 0.008, 'MetalLight', 0.024, layer='calca')
            for x, y, dx, dy, dz, long in ((-0.2, 2.05, -0.3, 0.75, 0.35, 0.34), (-0.34, 1.95, -0.7, 0.45, 0.2, 0.28), (0.16, 1.45, 0.45, 0.1, 0.8, 0.22)):
                spot = onto(m, (x * 0.6, y, 0.0), (dx, dy * 0.3, dz), -0.05, 0.8)[0]
                d = unit(vec(dx, dy, dz))
                bone = 'peito' if y > 1.6 else 'tronco'
                pile.tube([spot, spot + d * long, spot + d * long * 1.2 + vec(0.02, -0.05, 0.03)], [0.018, 0.018, 0.017], 'Rust', bone, 6)
                pile.sphere(spot + d * 0.045, (0.05, 0.05, 0.03), meat, bone, facing(d), 4, 8)
            e, a, b, c, h, j, k = body.limb(-1)
            band(pile, m, a, b, 0.6, 0.12, 'EyeWhite', 0.008, None, 16, 0.012, 0.19)
            q = onto(m, mix(a, b, 0.6), (-0.6, 0, 0.8), 0.02, 0.4)[0]
            n = unit(vec(-0.6, 0, 0.8))
            pile.block(q, (0.1, 0.1, 0.012), 'Hazard', 'bracoE', 0.004, facing(n))
            trefoil(pile, q + n * 0.0075, facing(n), 0.042, 'Black', 'bracoE')
        return after
    return massa_bruta(body, dress, 'concreto', 32)


def bruto_cobaia(body):
    def dress(m):
        bermuda(m, body, 'PlasterCream', 321, (0.72, 0.62))

        def after(pile, glow, m):
            belt(pile, m, 1.2, 0.07, 'Leather', 'quadril', 0.008, 'MetalLight', 0.024, layer='calca')
            a, b = body.at('antebracoD'), body.at('maoD')
            q = onto(m, mix(a, b, 0.4), (0.95, 0, 0.32), 0.02, 0.6)[0]
            n = unit(vec(0.95, 0.0, 0.32))
            frame = facing(n) @ euler(0, 0, 10)
            pile.block(q, (0.46, 0.6, 0.05), 'MetalPlate', 'antebracoD', 0.016, frame)
            for y in (-0.2, 0.2): pile.block(q + frame @ vec(0, y, 0.028), (0.4, 0.07, 0.016), 'Hazard', 'antebracoD', 0.004, frame)
            digits(pile, q + frame @ vec(0, 0, 0.0265), frame, '09', 0.15, 'Black', 'antebracoD', 0.006)
            for x in (-0.19, 0.19):
                for y in (-0.26, 0.26): pile.tube([q + frame @ vec(x, y, 0.02), q + frame @ vec(x, y, 0.036)], [0.02, 0.018], 'MetalPlateDark', 'antebracoD', 6, 40)
            for y in (-0.12, 0.14): band(pile, m, a, b, 0.4 - y * 1.1, 0.05, 'Rubber', 0.008, None, 18, 0.016, 0.5)
            e, a, b, c, h, j, k = body.limb(-1)
            band(pile, m, b, c, 0.84, 0.11, 'MetalPlateDark', 0.004, None, 16, 0.03, 0.3)
            for i in range(5):
                q = c + (-0.085, 0.02 - 0.07 * i, 0.0)
                pile.tube([q + vec(math.cos(w) * 0.024 * (i % 2), math.sin(w) * 0.042, math.cos(w) * 0.024 * (1 - i % 2)) for w in np.linspace(0, math.tau, 9)], [0.012] * 9, 'MetalPlate', 'antebracoE', 5, 70, 1.0, (1, 0, 0) if i % 2 == 0 else (0, 0, 1), False)
            for i, x in enumerate((-0.16, -0.05, 0.08)):
                spot, d = onto(m, (x, 1.95, 0), (0, 0.15, -1), 0.0, 0.8)
                pile.tube([spot - d * 0.02, spot + d * 0.05], [0.045, 0.04], 'MetalPlateDark', 'peito', 9, 40)
                pile.tube([spot + d * 0.05, spot + d * 0.1], [0.026, 0.026], 'GlacierIce', 'peito', 8)
                glow.tube([spot + d * 0.055, spot + d * 0.095], [0.028, 0.028], 'ToxicGlow', 'peito', 8)
        return after
    return massa_bruta(body, dress, 'osso', 33)


def carranca(body, seed, mask=False, **spec):
    place = (0, 2.045, 0.2)
    p, g = head(body, dark, deep, seed=seed, scale=0.98, gaunt=0.9, jaw=1.12, neck=False, gape=0.5, place=place, sockets='Black', ball='Black', brow=1.4, **spec)
    P = lambda x, y, z: vec(*place) + vec(x, y, z) * 0.98
    m = Massa(0.015, 0.05)
    m.on('pele', dark)
    m.cone(P(0, 0.16, -0.05), P(0, -0.02, -0.17), 0.155, 0.17, 'cabeca', 0.05)
    p.join(m.mesh(300))
    for s in (-1, 1):
        p.spike(P(s * 0.085, 0.075, 0.13), P(s * 0.13, 0.225, 0.19), 0.026, 'Bone', 'mandibula', 7, (s * 0.015, 0, 0.02))
        p.spike(P(s * 0.05, 0.085, 0.155), P(s * 0.055, 0.175, 0.19), 0.017, 'Bone', 'mandibula', 6, (0, 0, 0.01))
    if mask:
        N = lambda a, y: P(math.sin(a) * (0.125 + 0.36 * y), y, 0.02 + math.cos(a) * 0.19)
        for y in (0.055, 0.17): p.sheet([[N(a, y - 0.016), N(a, y + 0.016)] for a in np.radians(np.linspace(-92, 92, 13))], 'MetalPlateDark', 'cabeca', 0.016, 60)
        for x in (-50, -17, 17, 50): p.tube([N(math.radians(x), 0.06) + (0, 0, 0.004), N(math.radians(x), 0.11) + (0, 0, 0.022), N(math.radians(x), 0.165) + (0, 0, 0.004)], [0.011] * 3, 'MetalPlate', 'cabeca', 6)
        p.block(P(0.0, 0.4, 0.165), (0.16, 0.08, 0.02), 'MetalPlate', 'cabeca', 0.006, euler(-30))
        for x in (-0.055, 0.055): p.tube([P(x, 0.4, 0.17), P(x, 0.412, 0.19)], [0.014, 0.012], 'Rust', 'cabeca', 6, 40)
    return p, g


def brutal(only=None, which=None):
    body = Corpo('brutal', hip=1.12, knee=0.6, ankle=0.17, waist=1.24, chest=1.58, neck=2.18, top=2.5, shoulder=(0.5, 2.05, -0.06), elbow=(0.74, 1.5, -0.02), wrist=(0.8, 0.98, 0.1), stance=0.22, arms=6, legs=3)
    body.bones['cabeca'] = (vec(0, 2.16, 0.08), 'peito')
    body.bones['mandibula'] = (vec(0, 2.2, 0.22), 'cabeca')
    body.bone('coracao', (0, 1.84, 0.27), 'peito')
    body.bone('placaE', (-0.31, 1.84, 0.14), 'peito')
    body.bone('placaD', (0.31, 1.84, 0.14), 'peito')
    for name, p in (('tentaculoA', (0.32, 2.12, -0.32)), ('tentaculoB', (-0.3, 2.1, -0.34)), ('tentaculoC', (0.14, 1.9, -0.34)), ('tentaculoD', (-0.16, 1.78, -0.3))): body.bone(name, p, 'peito')
    for i, spec in enumerate((dict(hair=None, ears=(0, 1)), dict(hair=None, ears=(0, 0), mask=True), dict(hair='CharFurDark', style='falho', eyes=(1, 0.7), ears=(1, 0), grin=1))):
        if not only or i in only: body.wear('h%d' % i, *carranca(body, 21 + i, **spec), kind='cabeca')
    for name, make in (('ilha0', bruto_conves), ('tundra0', bruto_reator), ('deserto0', bruto_cobaia)):
        if not which or name in which: body.wear(name, *make(body))
    return body


walk = {'quadril': (7, 4, 2), 'tronco': (7, -4, 3), 'peito': (7, -6, 4), 'cabeca': (-6, 14, 12), 'mandibula': (16, 0, 4), 'coxaE': (-30, -4, -2), 'canelaE': (22, 0, 0), 'coxaD': (16, 8, 2), 'canelaD': (22, 0, 0), 'peD': (-14, 0, 0), 'bracoE': (-70, 10, -8), 'antebracoE': (-26, 0, 0), 'bracoD': (-44, -8, 10), 'antebracoD': (-40, 0, 0)}


def show(body, label, poses=({}, walk), gap=0.95, size=(1800, 620), lens=50, far=8.4):
    from DEADZONE_base import studio, photo
    body.bake()
    parts = {n: p for n, p, _ in body.parts}
    names = [n.split(';')[1] for n in parts if n.startswith('corpo;')]
    hats = [n.split(';')[1] for n in parts if n.startswith('cabeca;')]
    stage = Corpo('foto')
    stage.bones = body.bones
    total = len(names) * len(poses)
    k = 0
    for i, name in enumerate(names):
        for pose in poses:
            x = -(k - (total - 1) / 2) * gap
            k += 1
            wear = ['corpo;' + name, 'corpo;' + name + ';fechado', 'brilho;' + name]
            if hats and name not in body.sealed: wear += ['cabeca;' + hats[i % len(hats)], 'olhos;' + hats[i % len(hats)]]
            for w in wear:
                if w in parts: stage.part(w + str(k), pose_pile(parts[w], body.bones, pose, (x, 0, 0)))
    stage.build()
    studio((0.5, 0.56, 0.5), 0.75, 2.6, (52, 30))
    photo(label + '_frente', (0.0, 1.3, far), (0, 0.95, 0), lens, size)
    photo(label + '_costas', (-0.8, 1.5, -far), (0, 0.95, 0), lens, size)


if __name__ == '__main__':
    from DEADZONE_base import args
    options = args()
    wanted = [o for o in options if o in looks] or list(looks)
    if 'exporta' in options:
        for name, make, extra in (('zumbi', zumbi, sprouts), ('corredor', corredor, None), ('inchado', inchado, None), ('brutal', brutal, tentaculos)):
            if len(options) > 1 and name not in options: continue
            body = make()
            if extra: body.wear('brotos', *extra(body))
            body.finish()
    elif 'corredor' in options: show(corredor([int(o) for o in options if o.isdigit()], [o for o in options if o[-1] == '0' and len(o) > 2]), 'corredor', ({}, gallop), 1.15, (1800, 620), 50, 8.4)
    elif 'inchado' in options: show(inchado([int(o) for o in options if o.isdigit()], [o for o in options if o[-1] == '0' and len(o) > 2]), 'inchado', ({}, walk), 1.25, (1800, 620), 50, 8.4)
    elif 'brutal' in options: show(brutal([int(o) for o in options if o.isdigit()], [o for o in options if o[-1] == '0' and len(o) > 2]), 'brutal', ({}, dict(walk, bracoD=(-10, 0, 8), placaE=(-10, 74, 8), placaD=(-10, -74, -8))), 2.2, (1800, 620), 40, 11)
    else: show(zumbi([int(o) for o in options if o.isdigit()] or [1, 4], wanted), options[0] if options else 'z')
