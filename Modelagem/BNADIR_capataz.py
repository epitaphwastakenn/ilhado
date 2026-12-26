from BNADIR_kit import *

oleado, oleadoEscuro, colete = 'DiverCanvas', 'DiverCanvasDark', 'JumpOrange'
tinta, tintaGasta, ferro, ferroEscuro = 'DrillPaint', 'DrillPaintDark', 'SteelGrayDark', 'DrillIron'
ombro = vec(0.6, 2.42, -0.1)
cotovelo = vec(0.66, 3.62, -0.3)
ponta = vec(0.6, 3.72, 1.05)
centroLampada = vec(0, 2.89, 0.2)


class Capataz(Corpo):
    def at(self, bone):
        return self.bones[bone][0]


def esqueleto():
    b = Capataz('capataz', 'BICHOS', hip=1.36, knee=0.74, ankle=0.2, waist=1.52, chest=1.92, neck=2.44, top=3.0, shoulder=(0.6, 2.24, -0.06), elbow=(0.84, 1.68, -0.04), wrist=(0.9, 1.12, 0.1), stance=0.27, arms=10, legs=3)
    for name in ('dedosD', 'maoD', 'antebracoD', 'bracoD'): b.bones.pop(name)
    b.bones['cabeca'] = (vec(0, 2.44, 0.06), 'peito')
    b.bones['mandibula'] = (vec(0, 2.5, 0.1), 'cabeca')
    b.bone('chama', centroLampada, 'cabeca')
    b.bone('giro', ombro, 'peito')
    b.bone('lanca1', ombro + (0, 0.2, 0), 'giro')
    b.bone('lanca2', cotovelo, 'lanca1')
    b.bone('polia', ponta, 'lanca2')
    b.bone('pistaoA', ombro + (0, 0.16, 0.24), 'giro')
    b.bone('pistaoB', mix(ombro, cotovelo, 0.72) + (0, 0, 0.13), 'lanca1')
    for name, p in (('panoE', (-0.33, 1.42, 0.02)), ('panoD', (0.33, 1.42, 0.02)), ('panoT', (0, 1.44, -0.26))): b.bone(name, p, 'quadril')
    for name, p in (('trofeu1', (-0.36, 1.34, 0.2)), ('trofeu2', (-0.44, 1.34, -0.04))): b.bone(name, p, 'quadril')
    b.bone('apito', (0, 2.2, 0.34), 'peito')
    return b


def anel_em(m, y, count=30, lift=0.01, arc=(-180, 180), layer=None, tilt=0.0, center=(0, 0), reach=0.95):
    path = []
    for i in range(count + 1):
        a = math.radians(arc[0] + (arc[1] - arc[0]) * i / count)
        path.append(onto(m, (center[0], y + tilt * math.cos(a), center[1]), (math.sin(a), 0, math.cos(a)), lift, reach, layer)[0])
    return path


def massa(b):
    m = Massa(0.0195, 0.07)
    m.on('pele', cinza)
    m.box((0, 2.08, -0.06), (0.48, 0.27, 0.29), 'peito', 0.13, None, 0.18)
    m.ball((-0.02, 2.27, -0.22), (0.5, 0.23, 0.29), 'peito', 0.13)
    m.ball((0.22, 2.1, 0.16), (0.26, 0.18, 0.14), 'peito', 0.07, None, True)
    m.ball((0.33, 1.78, -0.08), (0.19, 0.3, 0.22), 'peito', 0.13, None, True)
    m.ball((0, 1.62, 0.09), (0.37, 0.3, 0.32), 'tronco', 0.14)
    m.ball((0, 1.48, 0.1), (0.35, 0.22, 0.31), 'tronco', 0.1)
    m.ball((0, 1.34, 0.0), (0.33, 0.2, 0.26), 'quadril', 0.12)
    m.cone((0, 2.26, -0.04), (0, 2.5, 0.08), 0.24, 0.2, 'peito', 0.12)
    a, f, h = b.at('bracoE'), b.at('antebracoE'), b.at('maoE')
    m.ball(a + (0.02, 0.03, 0), (0.24, 0.23, 0.24), 'bracoE', 0.09)
    m.cone(a, f, 0.19, 0.14, 'bracoE', 0.07)
    m.ball(mix(a, f, 0.45) + (-0.01, 0, 0.06), (0.16, 0.24, 0.155), 'bracoE', 0.07)
    m.ball(mix(a, f, 0.5) + (-0.03, 0, -0.07), (0.15, 0.24, 0.135), 'bracoE', 0.07)
    m.cone(f, h, 0.145, 0.095, 'antebracoE', 0.06)
    m.ball(mix(f, h, 0.32) + (-0.02, 0, 0.01), (0.165, 0.25, 0.17), 'antebracoE', 0.06)
    for s, e in lados:
        k, j, p = b.at('coxa' + e), b.at('canela' + e), b.at('pe' + e)
        m.cone(k + (0, 0.02, 0), j, 0.235, 0.155, 'coxa' + e, 0.09)
        m.ball(mix(k, j, 0.42) + (s * 0.03, 0, 0.03), (0.2, 0.28, 0.2), 'coxa' + e, 0.08)
        m.ball(j + (0, 0, 0.03), (0.15, 0.14, 0.15), 'canela' + e, 0.05)
        m.cone(j, p, 0.15, 0.11, 'canela' + e, 0.06)
        m.ball(mix(j, p, 0.32) + (0, 0, -0.045), (0.145, 0.21, 0.145), 'canela' + e, 0.06)
    return m


def roupa(b, m):
    legs = ('coxaE', 'coxaD', 'canelaE', 'canelaD', 'quadril')
    m.cover('pele', 'calca', 'ClothBrown', legs, 0.03)
    m.box((0, 2.0, 0), (0.8, 0.46, 0.8), 'quadril', 0.004, None, 0.0, cut=True)
    for s, e in lados:
        j, p = b.at('canela' + e), b.at('pe' + e)
        fold(m, j, p, 0.55, 0.165, 'canela' + e, 0.04, 9, 0, 0.05)
        fold(m, b.at('coxa' + e), j, 0.8, 0.2, 'coxa' + e, 0.045, -9, 0, 0.06)
        m.box(p + (0, -0.12, 0.03), (0.4, 0.2, 0.4), 'canela' + e, 0.004, None, 0.0, cut=True)
    m.cover('pele', 'casaco', oleado, ('peito', 'tronco', 'quadril', 'bracoE'), 0.05, blend=0.02)
    m.box((0, 1.0, 0), (0.8, 0.28, 0.8), 'quadril', 0.004, None, 0.0, cut=True)
    m.cone((0.0, 1.2, 0.62), (0.0, 2.1, 0.52), 0.24, 0.17, 'tronco', 0.01, cut=True)
    m.cone((0.0, 2.1, 0.5), (0.0, 2.5, 0.38), 0.17, 0.26, 'peito', 0.01, cut=True)
    m.ball((0, 2.56, 0.1), (0.3, 0.17, 0.3), 'peito', 0.02, cut=True)
    m.ball(ombro + (0.06, 0.02, 0), (0.33, 0.28, 0.33), 'peito', 0.02, cut=True)
    m.box((0.95, 2.1, 0), (0.42, 0.5, 0.6), 'peito', 0.01, None, 0.0, cut=True)
    a, f = b.at('bracoE'), b.at('antebracoE')
    trim(m, a, f, 0.96, 'bracoE', 9, 0.17, 5, 0.8, 0.26, 0.07)
    m.on('camisa', 'ClothWhite')
    for source in list(m.of('pele', ('tronco', 'peito'))):
        d = dict(source.data)
        g = 0.018
        if source.kind == 'cone': d['ra'], d['rb'] = d['ra'] + g, d['rb'] + g
        else: d['s'] = d['s'] + g
        if source.kind == 'box': d['round'] = min(d['round'] + g, float(np.min(d['s'])))
        m.put(Shape(source.kind, d, source.k, source.bone), False)
    m.box((0, 1.0, 0), (0.8, 0.3, 0.8), 'quadril', 0.004, None, 0.0, cut=True)
    m.ball((0.3, 2.3, 0.1), (0.34, 0.3, 0.42), 'peito', 0.01, cut=True)
    m.ball((0.02, 2.46, 0.24), (0.2, 0.17, 0.2), 'peito', 0.01, cut=True)
    for k in range(6):
        t = math.tau * (k + 0.4) / 6
        m.cone((0.16 + math.cos(t) * 0.16, 2.08 + math.sin(t) * 0.14, 0.32), (0.16 + math.cos(t) * 0.34, 2.08 + math.sin(t) * 0.3, 0.32), 0.05, 0.005, 'peito', 0.004, cut=True)
    m.on('colete', colete, 0.0)
    for source in list(m.of('casaco', ('tronco', 'peito'))):
        d = dict(source.data)
        g = 0.028
        if source.kind == 'cone': d['ra'], d['rb'] = d['ra'] + g, d['rb'] + g
        else: d['s'] = d['s'] + g
        if source.kind == 'box': d['round'] = min(d['round'] + g, float(np.min(d['s'])))
        m.put(Shape(source.kind, d, source.k, source.bone), False)
    m.box((0, 1.2, 0), (0.8, 0.26, 0.8), 'tronco', 0.004, None, 0.0, cut=True)
    m.cone((0.0, 1.3, 0.62), (0.0, 2.2, 0.52), 0.3, 0.24, 'tronco', 0.01, cut=True)
    m.cone((0.0, 2.2, 0.5), (0.0, 2.6, 0.35), 0.24, 0.34, 'peito', 0.01, cut=True)
    m.ball((0, 2.56, 0.0), (0.36, 0.19, 0.36), 'peito', 0.02, cut=True)
    m.ball(b.at('bracoE') + (-0.03, -0.05, 0), (0.24, 0.36, 0.36), 'peito', 0.02, cut=True)
    m.ball(ombro + (0.0, 0.0, 0), (0.36, 0.36, 0.42), 'peito', 0.02, cut=True)
    m.box((0.98, 2.0, 0), (0.46, 0.6, 0.6), 'peito', 0.01, None, 0.0, cut=True)
    for k in range(5):
        x = 0.32 * math.sin(k * 1.4)
        m.cone((x, 1.44, -0.4 if k % 2 else 0.42), (x * 0.9, 1.44 + 0.1 + 0.05 * (k % 3), -0.4 if k % 2 else 0.42), 0.06, 0.006, 'tronco', 0.004, cut=True)
    return m


def tingir(b, m):
    c = ombro
    m.stain(('casaco',), oleadoEscuro, ragged(any_of(lambda p: 1.32 - p[:, 1], inside(brush((-0.45, 1.75, 0.1), (0.14, 0.2, 0.2))), inside(brush(b.at('antebracoE'), (0.3, 0.22, 0.3))), inside(brush((0.1, 1.42, -0.34), (0.3, 0.16, 0.14)))), 5, 0.24, 0.07))
    m.stain('calca', 'CharLeatherDark', ragged(any_of(lambda p: 0.55 - p[:, 1], inside(brush((0.3, 1.0, 0.18), (0.16, 0.16, 0.12)))), 6, 0.24, 0.06))
    m.stain('camisa', 'KhakiLight', ragged(any_of(inside(brush((-0.05, 1.6, 0.42), (0.18, 0.16, 0.14))), inside(brush((-0.1, 2.12, 0.34), (0.1, 0.12, 0.1)))), 7, 0.16, 0.05))
    m.stain('colete', 'BruteDark', ragged(any_of(lambda p: 1.56 - p[:, 1], inside(brush((-0.36, 2.02, 0.2), (0.12, 0.16, 0.16))), inside(brush((-0.1, 2.2, -0.45), (0.18, 0.14, 0.12)))), 8, 0.18, 0.05))
    m.stain('pele', cinzaEscura, ragged(any_of(inside(brush(mix(b.at('antebracoE'), b.at('maoE'), 0.5) + (-0.08, 0, 0), (0.12, 0.2, 0.16)))), 9, 0.16, 0.05))
    m.stain(('pele', 'camisa', 'casaco', 'colete'), crosta, ragged(any_of(inside(brush(c + (0, 0.0, 0.02), (0.44, 0.42, 0.44))), inside(brush((0.26, 1.98, 0.3), (0.2, 0.3, 0.2))), inside(brush((0.24, 1.98, -0.36), (0.22, 0.32, 0.16)))), 10, 0.22, 0.09))
    m.stain(('calca',), crosta, ragged(any_of(inside(brush(b.at('canelaD') + (0.05, -0.05, 0.0), (0.24, 0.27, 0.26)))), 11, 0.18, 0.06))
    m.stain('pele', crosta, ragged(inside(brush(b.at('maoE') + (0, 0.02, 0), (0.17, 0.19, 0.17))), 12, 0.14, 0.05))
    return m


def trelica(pile, a, c, wide0, wide1, bays, bone, tone=tinta, shade=tintaGasta, up=(0, 0, 1), chord=0.021, brace=0.012):
    a, c = vec(*a), vec(*c)
    axis = unit(c - a)
    x = unit(np.cross(vec(*up), axis))
    y = np.cross(axis, x)
    corner = lambda t, i: mix(a, c, t) + (x * (1 if i in (0, 3) else -1) + y * (1 if i in (0, 1) else -1)) * (wide0 + (wide1 - wide0) * t) / 2
    for i in range(4): pile.tube([corner(0, i), corner(0.5, i), corner(1, i)], [chord] * 3, tone, bone, 4, 30)
    for k in range(bays):
        t0, t1 = k / bays, (k + 1) / bays
        for i in range(4):
            j = (i + 1) % 4
            p, q = (corner(t0, i), corner(t1, j)) if (k + i) % 2 == 0 else (corner(t0, j), corner(t1, i))
            pile.tube([p, q], [brace, brace], shade, bone, 4, 30, 1.0, tuple(axis), False)
    for t in (0.0, 1.0):
        for i in range(4): pile.tube([corner(t, i), corner(t, (i + 1) % 4)], [chord * 0.9] * 2, tone, bone, 4, 30, 1.0, tuple(axis), False)
    return corner


def listras(pile, a, c, t0, t1, wide, bone, count=5, up=(0, 0, 1)):
    a, c = vec(*a), vec(*c)
    axis = unit(c - a)
    x = unit(np.cross(vec(*up), axis))
    y = np.cross(axis, x)
    f = np.stack([x, axis, np.cross(x, axis)], axis=1)
    for s in (-1, 1):
        for i in range(count):
            t = t0 + (t1 - t0) * (i + 0.5) / count
            tabua(pile, mix(a, c, t) + x * s * wide / 2, (0.012, np.linalg.norm(c - a) * (t1 - t0) / count, wide * 0.92), faixa if i % 2 == 0 else 'Black', bone, f)


def guindaste(b, pile, glow):
    g, e, p = ombro, cotovelo, ponta
    level = facing((0, 1, 0))
    aro(pile, g, level, -0.06, 0.04, 0.29, 0.0, ferroEscuro, 'peito', 16)
    rebites(pile, g + (0, 0.04, 0), level, 0.245, 10, 0.026, 'MetalLight', 'peito', 0.2, 0.024)
    aro(pile, g, level, 0.04, 0.1, 0.21, 0.0, ferro, 'giro', 14)
    pile.block(g + (0, 0.2, 0), (0.34, 0.22, 0.36), tinta, 'giro', 0.03, None, False, (0.88, 0.85))
    for s in (-1, 1):
        pile.block(g + (s * 0.165, 0.3, -0.02), (0.045, 0.3, 0.24), tintaGasta, 'giro', 0.014)
        pile.tube([g + (s * 0.14, 0.2, 0.0), g + (s * 0.225, 0.2, 0.0)], [0.075, 0.07], ferro, 'giro', 10, 30)
        pile.tube([g + (s * 0.225, 0.2, 0.0), g + (s * 0.25, 0.2, 0.0)], [0.04, 0.032], 'MetalLight', 'giro', 6, 30)
    trelica(pile, g + (0, 0.2, 0), e, 0.23, 0.19, 5, 'lanca1')
    listras(pile, g + (0, 0.2, 0), e, 0.68, 0.96, 0.2, 'lanca1', 5)
    pile.block(mix(g + (0, 0.2, 0), e, 0.04), (0.2, 0.16, 0.2), tintaGasta, 'lanca1', 0.02)
    for s in (-1, 1):
        pile.tube([e + (s * 0.09, 0, 0), e + (s * 0.17, 0, 0)], [0.1, 0.092], ferro, 'lanca1', 12, 30)
        pile.tube([e + (s * 0.17, 0, 0), e + (s * 0.195, 0, 0)], [0.045, 0.036], 'MetalLight', 'lanca1', 6, 30)
    trelica(pile, e + (0, 0.0, 0.04), p - (0, 0, 0.06), 0.19, 0.1, 6, 'lanca2', up=(0, 1, 0))
    listras(pile, e, p, 0.8, 0.97, 0.115, 'lanca2', 4, (0, 1, 0))
    for s in (-1, 1): pile.block(p + (s * 0.052, -0.01, -0.02), (0.022, 0.17, 0.24), tintaGasta, 'lanca2', 0.008)
    pile.tube([p + (-0.036, 0, 0), p + (0.036, 0, 0)], [0.098, 0.098], ferro, 'polia', 14, 30)
    for s in (-1, 1): pile.tube([p + (s * 0.026, 0, 0), p + (s * 0.044, 0, 0)], [0.112, 0.112], ferroEscuro, 'polia', 14, 30)
    pile.tube([p + (-0.09, 0, 0), p + (0.09, 0, 0)], [0.03, 0.03], 'MetalLight', 'polia', 6, 30)
    for i, (t, a, k) in enumerate(((0.16, 40, 1.0), (0.24, 200, 0.8), (0.42, 120, 0.75), (0.5, 300, 0.7))):
        q = mix(g + (0, 0.2, 0), e, t)
        w = math.radians(a)
        d = vec(math.cos(w), 0.45, math.sin(w))
        cacho(pile, glow, q + vec(math.cos(w), 0, math.sin(w)) * 0.08, d, 0.24 * k, 'lanca1', 60 + i, 4, 0.2, (24, 58), (0, 0.2, 0), 4)
    pa, pb = b.at('pistaoA'), b.at('pistaoB')
    d = unit(pb - pa)
    pile.tube([pa - d * 0.03, pa + d * 0.44], [0.044, 0.044], ferro, 'pistaoA', 9, 30)
    pile.tube([pa + d * 0.42, pa + d * 0.48], [0.054, 0.054], ferroEscuro, 'pistaoA', 9, 30)
    pile.sphere(pa, 0.056, ferroEscuro, 'pistaoA', None, 5, 8)
    pile.tube([pb, pb - d * 0.56], [0.022, 0.022], 'MetalLight', 'pistaoB', 7, 30)
    pile.sphere(pb, 0.05, ferroEscuro, 'pistaoB', None, 5, 8)


def guincho(b, pile, glow, m):
    c = vec(0.08, 2.1, -0.56)
    pile.block(c + (0, 0.0, 0.1), (0.66, 0.5, 0.07), ferroEscuro, 'peito', 0.02, euler(-6))
    for x in (-0.28, 0.28):
        for y in (-0.2, 0.2): pile.tube([c + (x, y, 0.07), c + (x, y, 0.035)], [0.026, 0.022], 'MetalLight', 'peito', 6, 30)
    pile.tube([c + (-0.24, 0.05, -0.06), c + (0.14, 0.05, -0.06)], [0.095, 0.095], ferro, 'peito', 12, 30)
    for i in range(8): pile.tube([c + (-0.215 + 0.046 * i, 0.05, -0.06), c + (-0.177 + 0.046 * i, 0.05, -0.06)], [0.118, 0.118], 'Rope' if i % 2 else 'KhakiDark', 'peito', 12, 40)
    for x in (-0.25, 0.15): pile.tube([c + (x - 0.02, 0.05, -0.06), c + (x + 0.02, 0.05, -0.06)], [0.17, 0.17], tinta, 'peito', 14, 30)
    pile.block(c + (0.3, 0.02, -0.05), (0.24, 0.3, 0.24), tintaGasta, 'peito', 0.03)
    for y in (-0.08, -0.03, 0.02, 0.07, 0.12): tabua(pile, c + (0.3, y, -0.05), (0.262, 0.018, 0.262), ferro, 'peito')
    q = c + vec(0.36, 0.16, -0.08)
    pile.tube([q, q + (0.0, 0.16, 0), q + (0.02, 0.36, -0.04), q + (0.06, 0.5, -0.1)], [0.04, 0.04, 0.04, 0.046], 'Rust', 'peito', 9, 50)
    pile.tube([q + (0.056, 0.485, -0.095), q + (0.066, 0.52, -0.11)], [0.054, 0.054], ferroEscuro, 'peito', 9, 30)
    b.escape = q + vec(0.066, 0.53, -0.112)
    spot = c + vec(-0.05, -0.18, -0.02)
    pile.block(spot, (0.34, 0.12, 0.09), ferro, 'peito', 0.014)
    for i in range(5): tabua(pile, spot + vec(-0.13 + 0.065 * i, 0, -0.047), (0.034, 0.12, 0.008), faixa if i % 2 == 0 else 'Black', 'peito', euler(0, 0, 24))


def ombreira(b, pile, glow, m):
    c = ombro
    turn = lambda a, y=0.0: unit(vec(math.sin(math.radians(a)), y, math.cos(math.radians(a))))
    casco(pile, [(c + turn(a, y) * r, turn(a, y), k) for a, y, r, k in ((20, 0.1, 0.27, 1.0), (75, 0.2, 0.28, 1.1), (130, 0.1, 0.28, 1.05), (185, 0.15, 0.27, 1.0), (245, 0.5, 0.27, 0.8), (300, 0.45, 0.28, 0.85), (50, -0.7, 0.3, 1.1), (110, -0.75, 0.3, 1.15), (165, -0.6, 0.31, 1.05), (350, -0.55, 0.32, 1.0))], 0.17, 'peito', 41)
    casco(pile, [(vec(0.46, 2.02, 0.2), vec(0.7, 0, 1), 1.0), (vec(0.52, 1.86, 0.02), vec(1, 0, 0.2), 1.05), (vec(0.44, 1.96, -0.26), vec(0.6, 0, -1), 1.0), (vec(0.28, 2.14, 0.3), vec(0.3, 0.1, 1), 0.8), (vec(0.47, 1.68, 0.08), vec(1, 0, 0.3), 0.75), (vec(0.44, 1.7, -0.16), vec(1, 0, -0.5), 0.7)], 0.145, 'peito', 45)
    cacho(pile, glow, c + (0.24, 0.02, -0.12), (1, 0.55, -0.5), 0.52, 'peito', 21, 7, 0.17, (22, 56), (0, 0.4, 0), 6)
    cacho(pile, glow, c + (0.16, -0.1, 0.24), (0.7, 0.35, 1), 0.36, 'peito', 22, 6, 0.18, (24, 58), (0, 0.3, 0), 5)
    cacho(pile, glow, vec(0.5, 1.94, -0.18), (1, 0.1, -0.7), 0.34, 'peito', 23, 6, 0.18, (24, 58), (0, 0.3, 0), 5)
    cacho(pile, glow, vec(-0.22, 2.46, -0.34), (-0.3, 1, -0.6), 0.4, 'peito', 24, 6, 0.17, (22, 56), (0, 0.2, 0), 6)
    for y, x, L in ((2.3, -0.06, 0.26), (2.1, -0.02, 0.0), (1.86, -0.12, 0.0)):
        if L: cacho(pile, glow, vec(x, y + 0.2, -0.42), (0, 0.9, -0.8), L, 'peito', 25, 5, 0.18, (24, 58), (0, 0.3, 0), 5)
    racha(pile, glow, m, [((0, 2.24, 0), (0.55, 0, 1)), ((0, 2.12, 0), (0.3, 0, 1)), ((0, 2.0, 0), (0.05, 0, 1)), ((0, 1.86, 0), (0.16, 0, 1)), ((0, 1.7, 0), (-0.02, 0, 1))], 0.026, None, 31, 2.4, None, 1.0, 0.0, 0.95)
    racha(pile, glow, m, [((0, 2.0, 0), (0.05, 0, 1)), ((0, 2.02, 0), (-0.2, 0, 1)), ((0, 1.94, 0), (-0.42, 0, 1))], 0.02, None, 32, 2.4, None, 1.0, 0.0, 0.95)
    racha(pile, glow, m, [((0, 2.1, 0), (-0.25, 0, -1)), ((0, 1.92, 0), (-0.4, 0, -1)), ((0, 1.74, 0), (-0.2, 0, -1)), ((0, 1.58, 0), (-0.34, 0, -1))], 0.024, None, 33, 2.4, None, 1.0, 0.0, 0.95)


def abas(b, pile, m):
    for i, (bone, a0, a1, low, n) in enumerate((('panoD', 24, 112, 0.62, 7), ('panoT', 106, 254, 0.5, 11), ('panoE', 248, 336, 0.58, 7))):
        angles = np.linspace(a0, a1, n)
        top = [onto(m, (0, 1.4, 0), (math.sin(math.radians(a)), 0, math.cos(math.radians(a))), -0.012, 0.95)[0] for a in angles]
        end = [vec(p[0] * 1.24, low + 0.05 * math.sin(k * 2.1 + i), p[2] * 1.3) for k, p in enumerate(top)]
        sheet_flap(pile, top, end, oleado, ('quadril', bone), 7, 0.11, 60 + i, 0.026, oleadoEscuro, 0.045 + 0.012 * (i % 2), 1.7, 0.02)


def colete_faixas(pile, m):
    for y in (1.7, 2.0):
        arc_ = (34, 326) if y < 1.9 else (76, 262)
        path = anel_em(m, y, 24 if y < 1.9 else 14, 0.012, arc_, 'colete')
        strap(pile, path, 0.085, faixa, follow(m), 0.012, lambda p: vec(p[0], 0, p[2]))
        path = anel_em(m, y, 24 if y < 1.9 else 14, 0.019, arc_, 'colete')
        strap(pile, path, 0.034, 'EyeWhite', follow(m), 0.012, lambda p: vec(p[0], 0, p[2]))
    line = [onto(m, (-0.27, y, 0), (0, 0, 1), 0.014, 0.95, 'colete')[0] for y in (1.74, 1.86, 1.98, 2.1, 2.2)]
    strap(pile, line, 0.085, faixa, follow(m), 0.012, lambda p: vec(-0.2, 0, 1))
    line = [onto(m, (-0.27, y, 0), (0, 0, 1), 0.021, 0.95, 'colete')[0] for y in (1.74, 1.86, 1.98, 2.1, 2.2)]
    strap(pile, line, 0.034, 'EyeWhite', follow(m), 0.012, lambda p: vec(-0.2, 0, 1))
    spot, n = onto(m, (-0.36, 1.87, 0), (-0.35, 0, 1), 0.012, 0.95, 'colete')
    f = facing(n)
    pile.block(spot, (0.15, 0.11, 0.014), 'EyeWhite', 'peito', 0.004, f)
    pile.block(spot + n * 0.008 + f @ vec(0, 0.036, 0), (0.15, 0.036, 0.008), 'HullRed', 'peito', 0.002, f)
    numeros(pile, spot + n * 0.0095 + f @ vec(0, -0.018, 0), f, '01', 0.046, 'Black', 'peito')


def cinto_do_chefe(b, pile, glow, m):
    path = anel_em(m, 1.42, 30, 0.022)
    strap(pile, path, 0.12, 'CharLeatherDark', 'quadril', 0.03, lambda p: vec(p[0], 0, p[2]))
    q = onto(m, (0, 1.42, 0), (0, 0, 1), 0.05, 0.95)[0]
    pile.block(q, (0.2, 0.17, 0.03), 'Brass', 'quadril', 0.012)
    pile.block(q + (0, 0, 0.012), (0.12, 0.09, 0.02), 'CharLeatherDark', 'quadril', 0.006)
    for i, (name, tone, turn) in enumerate((('trofeu1', 'DrillPaint', (14, -30, 10)), ('trofeu2', 'EyeWhite', (6, -84, -8)))):
        at = b.at(name)
        r = euler(*turn)
        out = unit(vec(at[0], 0, at[2]))
        c = at + vec(0, -0.24, 0) + out * 0.1
        pile.tube([at + out * 0.03, mix(at, c, 0.5) + out * 0.03, c + (0, 0.1, 0)], [0.011] * 3, 'Rope', name, 5)
        pile.sphere(c, (0.2, 0.17, 0.21), tone, name, r, 5, 14, False, 0.0, 0.5, 0.07)
        rings = []
        for k in range(15):
            a = math.tau * k / 14
            wide = 1.12 + 0.12 * max(0, math.cos(a)) ** 2
            rings.append([c + r @ vec(math.sin(a) * 0.19, 0.006, math.cos(a) * 0.2), c + r @ vec(math.sin(a) * 0.2 * wide, -0.014, math.cos(a) * 0.21 * wide)])
        pile.sheet(rings, tone, name, 0.014, 60)
        lampada(pile, None, c + r @ vec(0, 0.07, 0.2), r @ vec(0, 0.12, 1), name, 1.1, lit=False)
        if i == 0:
            hole = c + r @ vec(-0.09, 0.12, 0.11)
            pile.rock(hole, (0.04, 0.032, 0.02), 71, name, ('Black', 'Black', 'Black'), 8, facing(r @ unit(vec(-0.09, 0.12, 0.11))))
    spot, n = onto(m, (0, 1.3, 0), (0.85, 0, 0.62), 0.05, 0.95)
    f = facing(n) @ euler(0, 0, -6)
    pile.block(spot + (0, -0.08, 0), (0.24, 0.34, 0.022), 'WoodDark', 'quadril', 0.006, f)
    pile.block(spot + (0, -0.09, 0) + n * 0.014, (0.2, 0.28, 0.008), 'Paper', 'quadril', 0.002, f)
    for k in range(6): tabua(pile, spot + (0, -0.09, 0) + n * 0.0195 + f @ vec(-0.02 + 0.012 * (k % 2), 0.09 - 0.034 * k, 0), (0.12 + 0.02 * (k % 3), 0.008, 0.003), 'ClothNavy' if k % 4 else 'HullRed', 'quadril', f, False)
    pile.block(spot + (0, 0.065, 0) + n * 0.016, (0.09, 0.04, 0.026), 'MetalLight', 'quadril', 0.006, f)
    a = b.at('apito')
    pile.tube([onto(m, (s * x, y, 0), (0, 0, 1), 0.02, 0.95)[0] for s, x, y in ((-1, 0.2, 2.36), (-1, 0.12, 2.26))] + [a], [0.008] * 3, 'HullRed', 'peito', 5)
    pile.tube([a, a + (0, -0.07, 0.01)], [0.026, 0.026], 'Brass', 'apito', 8, 40)
    pile.tube([a + (-0.04, -0.09, 0.012), a + (0.03, -0.09, 0.012)], [0.038, 0.038], 'Brass', 'apito', 10, 40)
    pile.block(a + (0.06, -0.075, 0.012), (0.07, 0.028, 0.04), 'Brass', 'apito', 0.006)


def bota_grande(pile, b, s, tone='Rubber'):
    e = 'E' if s < 0 else 'D'
    a = b.at('pe' + e)
    x, z = a[0], a[2]
    m = Massa(0.017, 0.05)
    m.on('couro', tone)
    m.cone((x, 0.19, z), (x, 0.5, z), 0.165, 0.18, 'canela' + e, 0.04)
    m.ball((x, 0.16, z - 0.02), (0.165, 0.15, 0.175), 'pe' + e, 0.05)
    m.cone((x, 0.17, z + 0.05), (x + s * 0.02, 0.11, z + 0.25), 0.145, 0.12, 'pe' + e, 0.05)
    m.box((x, 0.6, z), (0.4, 0.1, 0.4), 'canela' + e, 0.004, euler(5), 0.0, cut=True)
    m.box((x, -0.06, 0.05), (0.5, 0.09, 0.8), 'pe' + e, 0.003, None, 0.0, cut=True)
    m.on('bico', 'MetalDark' if s < 0 else crosta).ball((x + s * 0.02, 0.11, z + 0.28), (0.15, 0.11, 0.125), 'pe' + e, 0.01)
    m.box((x, -0.06, 0.05), (0.5, 0.09, 0.8), 'pe' + e, 0.003, None, 0.0, cut=True)
    m.on('sola', 'Black').ball((x + s * 0.018, 0.03, z + 0.25), (0.165, 0.05, 0.175), 'pe' + e, 0.03)
    m.ball((x, 0.03, z - 0.03), (0.155, 0.05, 0.17), 'pe' + e, 0.03)
    m.box((x + s * 0.01, 0.026, z + 0.1), (0.13, 0.03, 0.16), 'pe' + e, 0.04, None, 0.02)
    m.box((x, -0.08, 0.05), (0.5, 0.08, 0.8), 'pe' + e, 0.002, None, 0.0, cut=True)
    pile.join(m.mesh(520, fine=7))
    loop = [(x + math.sin(math.tau * k / 14) * 0.187, 0.42, z + math.cos(math.tau * k / 14) * 0.187) for k in range(15)]
    pile.sheet([[vec(*q) + (0, -0.024, 0), vec(*q) + (0, 0.024, 0)] for q in loop][::-1], 'CharLeatherDark', 'canela' + e, 0.016, 60)
    pile.block((x + s * 0.03, 0.42, z + 0.19), (0.07, 0.07, 0.022), 'MetalLight', 'canela' + e, 0.008)


def perna_pedra(b, pile, glow, m):
    j, p = b.at('canelaD'), b.at('peD')
    turn = lambda a, y=0.0: unit(vec(math.sin(math.radians(a)), y, math.cos(math.radians(a))))
    casco(pile, [(j + turn(a, y) * 0.13 + (0, h, 0), turn(a, y), k) for a, y, h, k in ((10, 0.2, 0.02, 1.0), (75, 0.1, 0.0, 1.05), (130, 0, -0.06, 0.95), (-45, 0, -0.08, 0.9), (30, -0.2, -0.17, 0.95), (95, 0, -0.2, 0.9))], 0.12, 'canelaD', 51)
    cacho(pile, glow, j + (0.17, 0.02, 0.02), (1, 0.35, 0.2), 0.27, 'canelaD', 26, 5, 0.19, (24, 58), (0, 0.4, 0), 4)
    for i, (x, y, z, k) in enumerate(((0.1, 0.1, 0.2, 1.0), (-0.04, 0.17, 0.18, 0.8), (0.14, 0.2, 0.02, 1.1))): pile.rock(p + (x, y - 0.1, z), (0.075 * k, 0.07 * k, 0.055 * k), 520 + i, 'peD', casca, 10)


def punho(b, pile, glow, m):
    hand(pile, b, -1, cinza, 'Black', 2.75, 30, 1.25, 1.15, 0.05, crosta, 520, 1.15, seed=8, wrist=0.036)
    f, h = b.at('antebracoE'), b.at('maoE')
    d = unit(h - f)
    casco(pile, [(h + d * 0.2 + vec(x, 0.02, z), vec(-1, 0, 0), k) for x, z, k in ((-0.075, 0.1, 0.62), (-0.085, 0.025, 0.7), (-0.08, -0.05, 0.62))], 0.085, 'maoE', 57)
    racha(pile, glow, m, [(mix(f, h, 0.2), (-1, 0, 0.6)), (mix(f, h, 0.5), (-1, 0, 0.2)), (mix(f, h, 0.8), (-1, 0, 0.5)), (mix(f, h, 0.98), (-1, 0, 0.1))], 0.02, 'antebracoE', 34, 2.4, None, 1.0, 0.0, 0.4)
    rows = []
    c = mix(f, h, 0.84)
    fr = facing(d)
    for k in range(17):
        a = math.tau * k / 16
        r = fr @ vec(math.cos(a), math.sin(a), 0)
        q = onto(m, c, r, 0.012, 0.4)[0]
        rows.append([q - d * 0.045, q + d * 0.045])
    if np.cross(rows[1][0] - rows[0][0], rows[0][1] - rows[0][0]) @ (rows[0][0] - c) < 0: rows = rows[::-1]
    pile.sheet(rows, 'Leather', 'antebracoE', 0.018, 60)
    w = onto(m, c, (-1, 0, 0.5), 0.03, 0.4)[0]
    n = unit(vec(-1, 0, 0.5))
    pile.tube([w, w + n * 0.03], [0.058, 0.054], 'Brass', 'antebracoE', 14, 30)
    pile.tube([w + n * 0.03, w + n * 0.033], [0.045, 0.045], 'EyeWhite', 'antebracoE', 14, 30)
    g = facing(n)
    for a, L in ((-95, 0.032), (40, 0.022)): pile.tube([w + n * 0.036, w + n * 0.036 + g @ vec(math.cos(math.radians(a)) * L, math.sin(math.radians(a)) * L, 0)], [0.004, 0.003], 'Black', 'antebracoE', 4)


def lampiao(b, pile, glow):
    c = centroLampada
    up = facing((0, 1, 0), (0, 0, 1))
    base = c + (0, -0.24, 0)
    m = Massa(0.0155, 0.05)
    m.on('pele', cinza)
    m.cone((0, 2.36, 0.02), (0, 2.5, 0.12), 0.205, 0.215, 'cabeca', 0.05)
    m.ball((0, 2.5, 0.1), (0.24, 0.09, 0.24), 'cabeca', 0.05)
    m.stain('pele', crosta, ragged(inside(brush((0.16, 2.47, 0.02), (0.18, 0.16, 0.24)), brush((0, 2.6, 0.12), (0.34, 0.07, 0.34))), 14, 0.12, 0.05))
    pile.join(m.mesh(420, fine=7))
    j = Massa(0.0135, 0.05)
    j.on('pele', cinza)
    P = lambda x, y, z: vec(x, 2.45 + y, 0.15 + z)
    j.cone(P(0.21, 0.09, -0.02), P(0.17, -0.02, 0.17), 0.055, 0.062, 'mandibula', 0.04, True)
    j.cone(P(0.17, -0.02, 0.17), P(0, -0.05, 0.27), 0.062, 0.068, 'mandibula', 0.05, True)
    j.ball(P(0, -0.03, 0.12), (0.17, 0.045, 0.15), 'mandibula', 0.03)
    j.ball(P(0, 0.06, 0.13), (0.135, 0.06, 0.15), 'mandibula', 0.015, cut=True)
    j.stain('pele', 'MangeDeep', inside(brush(P(0, 0.05, 0.13), (0.16, 0.06, 0.17))))
    pile.join(j.mesh(420, fine=6))
    random = sorte.Random(12)
    for i in range(9):
        a = (i - 4) / 4.5 * 1.15
        if i in (2, 6): continue
        tooth(pile, P(math.sin(a) * 0.15, 0.028, 0.12 + math.cos(a) * 0.145), (0.04, random.uniform(0.055, 0.08), 0.024), 'Bone', 'mandibula', euler(-6, math.degrees(a), random.uniform(-7, 7)), False)
    barba = Massa(0.0145, 0.05)
    barba.on('pelo', 'SteelGrayLight')
    for i, (x, long, fat) in enumerate(((-0.215, 0.2, 0.05), (-0.15, 0.3, 0.058), (-0.075, 0.4, 0.064), (0.0, 0.47, 0.068), (0.075, 0.4, 0.064), (0.15, 0.28, 0.058), (0.215, 0.18, 0.05))):
        a = P(x, -0.105 + 0.2 * (abs(x) / 0.215) ** 2.4, 0.275 - 3.4 * x * x)
        z = P(x * 0.62 + 0.02 * math.sin(i * 2), -0.1 - long, 0.3 - 1.4 * x * x)
        barba.cone(a, mix(a, z, 0.45) + (0, 0, 0.035), fat, fat * 0.92, 'mandibula', 0.02)
        barba.cone(mix(a, z, 0.45) + (0, 0, 0.035), z, fat * 0.92, 0.012, 'mandibula', 0.01)
    barba.stain('pelo', 'SteelGrayDark', ragged(lambda p: 2.08 - p[:, 1], 15, 0.1, 0.06))
    pile.join(barba.mesh(900, fine=7))
    aro(pile, base, up, -0.12, -0.02, 0.245, 0.0, 'BrassDark', 'cabeca', 18)
    aro(pile, base, up, -0.02, 0.035, 0.265, 0.14, 'Brass', 'cabeca', 18)
    rebites(pile, base + (0, -0.07, 0), up, 0.0, 0, 0.01, 'Brass', 'cabeca')
    for k in range(8):
        a = math.tau * (k + 0.5) / 8
        d = vec(math.sin(a), 0, math.cos(a))
        pile.tube([base + d * 0.238 + (0, 0.02, 0), base + d * 0.25 + (0, 0.23, 0), base + d * 0.238 + (0, 0.44, 0)], [0.0145] * 3, 'BrassDark', 'cabeca', 6, 40)
    aro(pile, base + (0, 0.23, 0), up, -0.012, 0.012, 0.264, 0.24, 'BrassDark', 'cabeca', 18)
    top = base + vec(0, 0.44, 0)
    aro(pile, top, up, -0.02, 0.035, 0.265, 0.0, 'Brass', 'cabeca', 18)
    pile.tube([top + (0, 0.035, 0), top + (0, 0.09, 0), top + (0, 0.13, 0), top + (0, 0.17, 0)], [0.215, 0.2, 0.15, 0.09], 'BrassDark', 'cabeca', 16, 40)
    for k in range(6):
        a = math.tau * k / 6
        d = vec(math.sin(a), 0, math.cos(a))
        pile.block(top + d * 0.207 + (0, 0.062, 0), (0.05, 0.022, 0.012), 'Black', 'cabeca', 0.003, facing(d))
    turn = euler(-7, 14, 9)
    h = top + vec(0.012, 0.13, -0.01)
    H = lambda x, y, z: h + turn @ vec(x, y, z)
    pile.sphere(h, (0.29, 0.23, 0.31), 'EyeWhite', 'cabeca', turn, 7, 18, False, 0.0, 0.5, 0.06)
    rings = []
    for i in range(21):
        a = math.tau * i / 20 + math.pi
        wide = 1.13 + 0.15 * max(0, math.cos(a)) ** 2
        rings.append([H(math.sin(a) * 0.275, 0.008, math.cos(a) * 0.295), H(math.sin(a) * 0.29 * wide, -0.022, math.cos(a) * 0.31 * wide)])
    pile.sheet(rings, 'EyeWhite', 'cabeca', 0.02, 60)
    for x in (-0.1, 0, 0.1):
        k = math.sqrt(1 - (x / 0.29) ** 2)
        pile.tube([H(x, math.cos(a) * 0.232 * k, math.sin(a) * 0.312 * k) for a in np.radians([-62, -40, -18, 4, 26, 46, 60])], [0.008] + [0.019] * 5 + [0.008], 'EyeWhite', 'cabeca', 6, 70, 0.7)
    q = H(0, 0.1, 0.285)
    f = turn @ euler(-22)
    pile.block(q, (0.13, 0.085, 0.018), 'HullRed', 'cabeca', 0.006, f)
    numeros(pile, q + f @ vec(0, 0, 0.011), f, '01', 0.052, 'EyeWhite', 'cabeca')
    for i, (x, y, z, dx, dy, dz, L, r) in enumerate(((0.17, 0.15, -0.08, 0.7, 1, -0.3, 0.3, 0.052), (0.21, 0.1, 0.02, 1, 0.7, 0.1, 0.22, 0.042), (0.1, 0.2, -0.1, 0.25, 1, -0.5, 0.22, 0.042))):
        g = H(x, y, z)
        gema(pile, glow, g - unit(vec(dx, dy, dz)) * 0.05, g + unit(vec(dx, dy, dz)) * L, r, 'cabeca', 610 + i, 6, 0.56, 0.85, 2)
    pedrinhas(pile, H(0.17, 0.155, -0.05), turn @ vec(0.7, 1, -0.2), 0.08, 0.045, 'cabeca', 61, 6)
    pile.tube([base + (0, -0.02, 0), base + (0, 0.06, 0)], [0.08, 0.05], 'BrassDark', 'cabeca', 10, 40)


def fogo(b):
    c = centroLampada
    pile = Pile()
    foot = c + (0, -0.17, 0)
    gema(pile, pile, foot, foot + (0.01, 0.34, 0.01), 0.075, 'chama', 91, 6, 0.5, 0.6, 6, (vivo,) * 3, vivo)
    for i, (dx, dz, L, r) in enumerate(((0.6, 0.2, 0.2, 0.042), (-0.6, 0.3, 0.22, 0.045), (0.1, -0.7, 0.19, 0.04), (0.05, 0.7, 0.17, 0.038), (-0.45, -0.5, 0.16, 0.034))):
        d = unit(vec(dx, 1.5, dz))
        gema(pile, pile, foot + vec(dx, 0, dz) * 0.05, foot + vec(dx, 0, dz) * 0.05 + d * L, r, 'chama', 95 + i, 5, 0.5, 0.7, 5, (vivo,) * 3, vivo if i % 2 else alvo)
    return pile


def vidro(cracks=0):
    c = centroLampada
    pile = Pile()
    if cracks == 0:
        pile.tube([c + (0, -0.21, 0), c + (0, 0.2, 0)], [0.205, 0.205], 'Glass', 'cabeca', 18, 70, 1.0, (0, 0, 1), False)
        return pile
    random = sorte.Random(cracks * 7)
    if cracks < 3:
        hubs = ((8, 0.03), (-46, -0.06), (150, 0.02)) if cracks == 1 else ((30, -0.08), (-20, 0.1), (75, 0.05), (-120, -0.02), (200, 0.08))
        for a, y in hubs:
            for k in range(5):
                w = math.tau * k / 5 + random.uniform(-0.3, 0.3)
                long = random.uniform(0.07, 0.15)
                line = []
                for t in (0, 0.4, 0.75, 1):
                    ang = math.radians(a) + math.cos(w + 0.35 * math.sin(t * 7)) * long * t / 0.2
                    line.append(c + vec(math.sin(ang) * 0.2075, max(-0.2, min(0.19, y + math.sin(w) * long * t)), math.cos(ang) * 0.2075))
                pile.sheet([[p - (0, q, 0), p + (0, q, 0)] if abs(math.sin(w)) < 0.7 else [p - unit(np.cross(p - c, (0, 1, 0))) * q, p + unit(np.cross(p - c, (0, 1, 0))) * q] for p, q in zip(line, (0.007, 0.0055, 0.004, 0.002))], 'EyeWhite', 'cabeca', 0.003, 30)
        return pile
    for k in range(22):
        a = math.tau * (k + random.uniform(-0.25, 0.25)) / 22
        low = k % 2 == 0
        tall = random.uniform(0.05, 0.13)
        y = -0.21 if low else 0.2
        p = [c + vec(math.sin(a + s * 0.13) * 0.205, y, math.cos(a + s * 0.13) * 0.205) for s in (-1, 1)] + [c + vec(math.sin(a) * 0.205, y + (tall if low else -tall), math.cos(a) * 0.205)]
        inner = [v - unit(vec(v[0] - c[0], 0, v[2] - c[2])) * 0.007 for v in p]
        pile.raw(p + inner, [(0, 1, 2), (0, 2, 1), (3, 4, 5), (3, 5, 4)], 'Glass', 'cabeca')
    return pile


def capataz():
    b = esqueleto()
    m = massa(b)
    roupa(b, m)
    tingir(b, m)
    pile, glow = m.mesh(3500, fine=7), Pile()
    b.massa = m
    abas(b, pile, m)
    colete_faixas(pile, m)
    cinto_do_chefe(b, pile, glow, m)
    ombreira(b, pile, glow, m)
    guindaste(b, pile, glow)
    guincho(b, pile, glow, m)
    punho(b, pile, glow, m)
    for s in (-1, 1): bota_grande(pile, b, s)
    perna_pedra(b, pile, glow, m)
    lampiao(b, pile, glow)
    b.part('corpo;todos', pile)
    b.part('brilho;todos', glow)
    b.part('chama;todos', fogo(b))
    b.part('vidro;inteiro', vidro())
    b.part('vidro;trinca1', vidro(1))
    b.part('vidro;trinca2', vidro(2))
    b.part('vidro;cacos', vidro(3))
    b.bake()
    return b


class Pecas(Model):
    def __init__(self, name):
        super().__init__(name)
        self.bone('raiz', (0, 0, 0))


def gancho():
    pile = Pile()
    pile.block((0, -0.13, 0), (0.17, 0.26, 0.11), tinta, 'raiz', 0.03)
    for s in (-1, 1):
        pile.block((s * 0.09, -0.13, 0), (0.024, 0.3, 0.17), ferroEscuro, 'raiz', 0.012)
        pile.tube([(s * 0.1, -0.1, 0), (s * 0.125, -0.1, 0)], [0.05, 0.044], 'MetalLight', 'raiz', 8, 30)
        for i in range(4): pile.block((s * 0.104, -0.22 + 0.055 * i, 0), (0.008, 0.054, 0.13), faixa if i % 2 == 0 else 'Black', 'raiz', 0.002)
    pile.tube([(0, 0.03, 0), (0, -0.02, 0)], [0.03, 0.045], ferro, 'raiz', 8, 30)
    pile.tube([(0, -0.26, 0), (0, -0.33, 0)], [0.05, 0.045], ferro, 'raiz', 9, 30)
    c = vec(0, -0.52, 0.0)
    arc_ = [(0, -0.31, 0.0), (0, -0.37, -0.02)] + [tuple(c + vec(0, math.sin(a) * 0.17, math.cos(a) * 0.17)) for a in np.radians([150, 180, 210, 240, 270, 300, 330, 358, 384])]
    pile.tube(arc_, [0.042, 0.045, 0.05, 0.056, 0.062, 0.066, 0.066, 0.06, 0.05, 0.034, 0.008], 'MetalDark', 'raiz', 8, 50, 1.0, (1, 0, 0))
    glow = Pile()
    for i, (a, L) in enumerate(((245, 0.13), (285, 0.16), (318, 0.11))):
        w = math.radians(a)
        d = vec(0.35 * (-1) ** i, math.sin(w), math.cos(w))
        q = c + vec(0, math.sin(w), math.cos(w)) * 0.19
        gema(pile, glow, q, q + unit(d) * L, 0.028, 'raiz', 700 + i, 5, 0.55, 0.85, 1)
    return pile, glow


def carga():
    pile, glow = Pile(), Pile()
    pile.rock((0, 0, 0), (0.52, 0.46, 0.5), 801, 'raiz', casca, 26)
    casco(pile, [(perto((0, 1, 0), a, w) * 0.38, perto((0, 1, 0), a, w), k) for a, w, k in ((50, 20, 1.0), (75, 110, 1.1), (60, 200, 0.95), (80, 290, 1.05), (130, 60, 1.0), (125, 170, 1.05), (135, 280, 0.9), (170, 0, 0.9))], 0.22, 'raiz', 803)
    for i, (a, w, L) in enumerate(((62, 60, 0.36), (85, 160, 0.42), (70, 250, 0.34), (110, 330, 0.4), (140, 110, 0.36), (150, 240, 0.32))):
        d = perto((0, 1, 0), a, w)
        cacho(pile, glow, d * 0.42, d, L, 'raiz', 810 + i, 4, 0.19, (24, 56), (0, 0, 0), 3)
    for i, (a, w) in enumerate(((40, 330), (100, 40), (95, 215), (150, 10))):
        d = perto((0, 1, 0), a, w)
        q = d * 0.4
        side = unit(np.cross(d, (0, 1, 0.3)))
        pile.tube([q - d * 0.1, q + d * 0.18, q + d * 0.28 + side * 0.06, q + d * 0.34 + side * 0.16], [0.02] * 4, 'Rust', 'raiz', 6)
    for k in range(2):
        r = euler(0, 90 * k + 20)
        loop = [r @ vec(math.sin(a) * 0.57, math.cos(a) * 0.52, 0) for a in np.linspace(0, math.tau, 17)]
        pile.tube(loop, [0.024] * 17, ferro, 'raiz', 6, 60, 1.0, tuple(r @ vec(0, 0, 1)), False)
    pile.tube([(0, 0.5, 0), (0, 0.6, 0)], [0.05, 0.05], ferroEscuro, 'raiz', 8, 30)
    pile.tube([(math.cos(a) * 0.075, 0.66 + math.sin(a) * 0.075, 0) for a in np.linspace(0, math.tau, 11)], [0.02] * 11, ferro, 'raiz', 6, 60, 1.0, (0, 0, 1), False)
    return pile, glow


def pedra_do_teto():
    pile, glow = Pile(), Pile()
    pile.rock((0, 0, 0), (0.3, 0.42, 0.28), 901, 'raiz', casca, 20)
    casco(pile, [(vec(0.12, -0.2, 0.05), vec(0.5, -1, 0.2), 1.0), (vec(-0.1, 0.16, 0.1), vec(-0.6, 0.6, 0.6), 0.9), (vec(0.0, 0.1, -0.16), vec(0, 0.2, -1), 1.0)], 0.2, 'raiz', 903)
    cacho(pile, glow, vec(0.02, -0.3, 0.0), (0, -1, 0), 0.5, 'raiz', 905, 6, 0.19, (18, 44), (0, 0, 0), 4)
    cacho(pile, glow, vec(-0.2, 0.05, 0.1), (-1, 0.2, 0.5), 0.26, 'raiz', 906, 4, 0.2, (24, 56), (0, 0, 0), 3)
    return pile, glow


def pecas():
    p = Pecas('capataz_pecas')
    for name, (pile, glow) in (('gancho', gancho()), ('carga', carga()), ('teto', pedra_do_teto())):
        p.part(name, pile, 'raiz')
        p.part(name + '_brilho', glow, 'raiz')
    cabo = Pile()
    cabo.tube([(0, 0, 0), (0, 0, 0.5), (0, 0, 1)], [0.02] * 3, 'SteelGrayDark', 'raiz', 6, 60, 1.0, (0, 1, 0), False)
    p.part('cabo', cabo, 'raiz')
    return p


def solto(b, pile, at, yaw=0.0, frame=None):
    out = moved(pile, at, yaw)
    return out


def ergue_lanca(b, p, alvo_, pole=(0.0, 0.6, -1.0)):
    bend(b, p, ('lanca1', 'lanca2', 'polia'), vec(*alvo_), pole)
    return p


pose_base = {'quadril': (6, 0, 0), 'tronco': (12, 0, 3), 'peito': (16, 0, 3), 'cabeca': (-20, 0, 0), 'mandibula': (10, 0, 0), 'bracoE': (-16, 0, -10), 'antebracoE': (-30, 0, 0), 'dedosE': (10, 0, 0), 'coxaE': (-12, 0, -4), 'canelaE': (14, 0, 0), 'peE': (-2, 0, 0), 'coxaD': (-4, 0, 6), 'canelaD': (12, 0, 0), 'peD': (-8, 0, 0)}


def cena(b, p, hook=True, load=False):
    whole = Pile()
    for label, pile, _ in b.parts:
        if not label.startswith('vidro'): whole.join(pile)
    out = skinned(b, whole, p)
    if not hook: return out
    tip = world(b, p)['polia'][1]
    g, gl = gancho()
    drop = tip + vec(0, -1.15, 0.0)
    line = Pile().tube([tip, drop], [0.02, 0.02], 'SteelGrayDark', 'x', 6)
    for q in (g, gl): line.join(moved(q, drop))
    out.points, out.faces, out.colors, out.normals = np.concatenate([out.points, line.points]), np.concatenate([out.faces, line.faces + len(out.points)]), np.concatenate([out.colors, line.colors]), np.concatenate([out.normals, line.normals])
    out.skins = {'raiz': np.ones(len(out.points))}
    return out


if __name__ == '__main__':
    b = capataz()
    conta(b)
    pc = pecas()
    print('PECAS', {n: len(q.faces) for n, q, _ in pc.parts})
    if '-foto' in sys.argv:
        p = ergue_lanca(b, Pose(pose_base, {'quadril': (0, -0.05, 0)}), (0.75, 3.0, 1.0))
        one = cena(b, p)
        lamps = [((3.0, 4.4, 4.6), 900, (1.0, 0.93, 0.82)), ((-4.6, 3.6, -3.2), 600, (1.0, 0.25, 0.28)), ((-3.2, 1.4, 4.2), 200, (0.55, 0.75, 1.0)), ((0.0, 2.6, 0.9), 40, (1.0, 0.35, 0.3))]
        mostra('cap_frente', [(one, (1.5, 0, 0), 24), (one, (-2.1, 0, 0), 205)], (0.2, 1.9, 9.4), (0, 1.62, 0), 46, (1700, 950), 'zona', lamps, (3.6, 0, 0.6))
        mostra('cap_claro', [(one, (1.5, 0, 0), -30), (one, (-2.1, 0, 0), 100)], (0.2, 1.9, 9.4), (0, 1.62, 0), 46, (1700, 950), 'claro', (), (3.6, 0, 0.6))
        mostra('cap_perto', [(one, (0.0, 0, 0), 22)], (0.35, 2.7, 3.3), (0.1, 2.35, 0), 36, (1500, 950), 'zona', lamps)
    if '-pecas' in sys.argv:
        g, gl = gancho()
        c, cl = carga()
        t, tl = pedra_do_teto()
        shown = [(Pile().join(g).join(gl), (1.1, 0.8, 0), 40), (Pile().join(c).join(cl), (0, 0.75, 0), 20), (Pile().join(t).join(tl), (-1.25, 0.8, 0), 0)]
        mostra('cap_pecas', shown, (0, 1.2, 3.8), (0, 0.65, 0), 40, (1500, 800))
    clean()
    pc.finish(shots=False)
    clean()
    b.finish()
