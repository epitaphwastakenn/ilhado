from BNADIR_kit import *

tronco_ = ('peito', 'tronco', 'quadril')


class Mineiro(Corpo):
    def at(self, bone):
        return self.bones[bone][0]


def esqueleto():
    b = Mineiro('mineiro_cristal', 'BICHOS', hip=0.88, knee=0.47, waist=0.99, chest=1.15, neck=1.385, shoulder=(0.232, 1.3, -0.015), elbow=(0.3, 1.03, -0.035), wrist=(0.318, 0.79, 0.0), stance=0.122)
    b.bones.pop('dedosD')
    top = b.at('bracoD')
    turn = euler(0, 0, b.spread[0])
    b.arm = lambda x, y, z: top + turn @ (vec(x, y, z) - top)
    b.way = lambda x, y, z: turn @ vec(x, y, z)
    for name, p, parent in (('cachoA', (0.21, 1.37, -0.06), 'peito'), ('cachoB', (-0.03, 1.22, -0.12), 'peito'), ('cachoC', (-0.17, 0.74, -0.03), 'coxaE')): b.bone(name, p, parent)
    for name, p in (('panoE', (-0.15, 0.93, 0.0)), ('panoD', (0.15, 0.93, 0.0)), ('panoT', (0, 0.94, -0.12)), ('panoF', (0, 0.94, 0.12))): b.bone(name, p, 'quadril')
    b.bone('cabo', (-0.05, 1.3, -0.16), 'peito')
    return b


def carne(b, lean=1.08, belly=0.0, skin=cinza):
    m = Massa(0.0112, 0.04)
    flesh(m, b, skin, lean, belly=belly)
    m.shapes = [s for s in m.shapes if s.bone != 'antebracoD']
    a, c = b.at('antebracoD'), b.at('maoD')
    m.on('pele').ball(a, (0.058, 0.058, 0.058), 'antebracoD', 0.03)
    return m


def braco_pedra(m, b):
    a, c = b.at('antebracoD'), b.at('maoD')
    m.on('pedra', crosta, 0.02)
    m.cone(mix(b.at('bracoD'), a, 0.7), a, 0.056, 0.074, 'bracoD', 0.03)
    m.cone(a, c, 0.074, 0.072, 'antebracoD', 0.03)
    return m


def pedras_do_braco(b, pile):
    a, c = b.at('antebracoD'), b.at('maoD')
    D = b.way
    turn = lambda w: D(math.sin(math.radians(w)), 0, math.cos(math.radians(w)))
    casco(pile, [(a + turn(w) * 0.03 + D(0, 0.02, 0), turn(w) + D(0, 0.5, 0), k) for w, k in ((70, 0.95), (200, 0.9), (-40, 0.8))], 0.085, 'antebracoD', 3)
    casco(pile, [(mix(a, c, t) + turn(w) * 0.042, turn(w), k) for t, w, k in ((0.3, 20, 0.95), (0.28, 130, 1.05), (0.36, 250, 0.95), (0.62, -50, 1.0), (0.6, 75, 1.1), (0.66, 190, 1.05))], 0.088, 'antebracoD', 5)
    casco(pile, [(c + turn(w) * 0.036 + D(0, 0.012 + 0.02 * (i % 2), 0), turn(w) - D(0, 0.35, 0), k) for i, (w, k) in enumerate(((10, 1.0), (100, 1.08), (190, 0.95), (285, 1.05)))], 0.088, 'maoD', 7)
    casco(pile, [(mix(b.at('bracoD'), a, t) + turn(w) * 0.05, turn(w), k) for t, w, k in ((0.8, 110, 0.9), (0.74, 230, 0.75), (0.68, 40, 0.6))], 0.07, 'bracoD', 9)


def picareta(b, pile, glow):
    c = b.at('maoD')
    P, D = b.arm, b.way
    top, end = P(0.318, 0.8, 0.0), P(0.33, 0.055, 0.02)
    pile.tube([top, mix(top, end, 0.5) + D(0.004, 0, 0.006), end], [(0.019, 0.026), (0.018, 0.024), (0.02, 0.028)], 'WoodDark', 'maoD', 8, 50)
    for t in (0.36, 0.41, 0.46): pile.tube([mix(top, end, t - 0.012), mix(top, end, t + 0.012)], [(0.024, 0.031)] * 2, 'Leather', 'maoD', 8, 30)
    hub = P(0.33, 0.075, 0.02)
    pile.block(hub, (0.062, 0.088, 0.085), 'MetalDark', 'maoD', 0.012, euler(0, 0, b.spread[0]))
    for z, h in ((-1, 0.0), (1, 0.0)): pile.tube([hub + D(0.03 * z, 0.0, 0), hub + D(0.038 * z, 0, 0)], [0.012, 0.01], 'Rust', 'maoD', 6, 30)
    line = [(0, 0.0), (-0.1, 0.004), (-0.2, 0.03), (-0.3, 0.078), (-0.37, 0.128)]
    pile.tube([hub + D(0, y, z) for z, y in line], [(0.024, 0.036), (0.022, 0.03), (0.018, 0.024), (0.012, 0.016), (0.003, 0.004)], 'MetalDark', 'maoD', 6, 30, 1.0, tuple(D(1, 0, 0)))
    pile.tube([hub + D(0, y, z) for z, y in ((-0.215, 0.036), (-0.3, 0.078), (-0.37, 0.128))], [(0.0185, 0.023), (0.0135, 0.0175), (0.004, 0.005)], 'MetalLight', 'maoD', 6, 30, 1.0, tuple(D(1, 0, 0)))
    pile.tube([hub + D(0, y, z) for z, y in ((0, 0), (0.09, 0.004), (0.15, 0.018))], [(0.024, 0.036), (0.022, 0.03), (0.019, 0.026)], 'MetalDark', 'maoD', 6, 30, 1.0, tuple(D(1, 0, 0)))
    gema(pile, glow, hub + D(0, 0.012, 0.12), hub + D(0, 0.115, 0.4), 0.044, 'maoD', 41, 6, 0.4, 0.8, 2)
    for i, (x, y, z, dx, dy, dz, L, r) in enumerate(((0.0, 0.0, 0.13, 0.5, 0.45, 0.6, 0.15, 0.024), (0.0, 0.01, 0.13, -0.55, 0.3, 0.6, 0.13, 0.021), (0.0, -0.02, 0.1, 0.1, -0.7, 0.5, 0.09, 0.019), (0.0, 0.03, 0.05, 0.3, 0.8, 0.2, 0.12, 0.02))):
        q = hub + D(x, y, z)
        gema(pile, glow, q, q + unit(D(dx, dy, dz)) * L, r, 'maoD', 50 + i, 5, 0.55, 0.8, 1)
    pedrinhas(pile, hub + D(0, 0.004, 0.09), D(0, 0.1, 1), 0.038, 0.03, 'maoD', 9, 5)
    for i, (t, a, L, r) in enumerate(((0.02, 20, 0.17, 0.03), (0.04, 130, 0.13, 0.026), (0.03, 235, 0.16, 0.029), (0.1, 300, 0.11, 0.02), (0.12, 80, 0.1, 0.018), (0.2, 190, 0.09, 0.016))):
        w = math.radians(a)
        q = mix(top, end, t)
        gema(pile, glow, q + D(math.cos(w) * 0.035, 0.03, math.sin(w) * 0.035), q + D(math.cos(w) * 0.06, -L, math.sin(w) * 0.06), r, 'maoD', 60 + i, 6 if i < 3 else 5, 0.45, 0.85, 1 if i else 2)


def manopla(b, m, pile, glow):
    a, c = b.at('antebracoD'), b.at('maoD')
    D = b.way
    for i, (t, w, L, r, up) in enumerate(((0.05, 75, 0.2, 0.034, 0.75), (0.2, 150, 0.17, 0.03, 0.6), (0.32, 30, 0.25, 0.04, 0.55), (0.5, 105, 0.19, 0.032, 0.35), (0.62, 200, 0.15, 0.028, 0.25), (0.72, 55, 0.2, 0.034, 0.1), (0.88, 140, 0.13, 0.024, -0.2))):
        k = math.radians(w)
        out = D(math.sin(k), 0, -math.cos(k))
        q = mix(a, c, t) + out * 0.08
        gema(pile, glow, q, q + unit(out + D(0, up, 0)) * L, r, 'antebracoD', 80 + i, 6, 0.55, 0.85, 2 if L > 0.18 else 1)
    pedras_do_braco(b, pile)
    for k, line in enumerate((((0.02, -25), (0.2, 5), (0.42, -10), (0.62, 25), (0.92, 5)), ((0.42, -10), (0.52, -45), (0.72, -60)), ((0.2, 5), (0.32, 45), (0.5, 60)), ((0.1, 165), (0.4, 190), (0.7, 160)))):
        path = []
        for t, w in line:
            w = math.radians(w)
            path.append(mix(a, c, t) + D(math.sin(w), 0, math.cos(w)) * (0.098 + 0.012 * (len(path) % 2)))
        glow.tube(path, [0.007] + [0.014] * (len(path) - 2) + [0.006], vivo, 'antebracoD', 5, 40)


def contagio(m, pile, glow, layers=('camisa', 'mangas', 'pele')):
    racha(pile, glow, m, [((0, 1.33, 0), (0.75, 0.2, 1)), ((0, 1.27, 0), (0.42, 0, 1)), ((0, 1.2, 0), (0.28, 0, 1)), ((0, 1.1, 0), (0.45, 0, 1))], 0.012, None, 21)
    racha(pile, glow, m, [((0, 1.27, 0), (0.42, 0, 1)), ((0, 1.255, 0), (0.05, 0, 1)), ((0, 1.29, 0), (-0.25, 0, 1))], 0.009, None, 22)
    racha(pile, glow, m, [((0, 1.3, 0), (0.6, 0.1, -1)), ((0, 1.18, 0), (0.42, 0, -1)), ((0, 1.06, 0), (0.55, 0, -1)), ((0, 0.98, 0), (0.3, 0, -1))], 0.012, None, 23)


def agrupados(b, pile, glow):
    cacho(pile, glow, b.at('cachoA') + (0.0, -0.01, 0.0), (0.5, 1.0, -0.5), 0.4, 'cachoA', 3, 7, 0.17, (22, 58), (0.12, 0.1, -0.1), 6)
    cacho(pile, glow, b.at('cachoB') + (0.0, 0, 0.0), (-0.12, 0.5, -1), 0.31, 'cachoB', 8, 6, 0.18, (24, 60), (0, 0.4, 0), 6)
    cacho(pile, glow, b.at('cachoC'), (-1, 0.35, -0.25), 0.19, 'cachoC', 12, 5, 0.2, (24, 58), (0, 0.3, 0), 5)


def macacao(b, tone=azul, shade=azulEscuro, right=0.4):
    m = carne(b)
    M.trousers(m, b, tone, (0.97, 0.97), 0.026, 21, dirt=None)
    M.shirt(m, b, tone, None, 0.026, blend=0.01, neck=(0.086, 0.07, 0.1))
    M.sleeves(m, b, tone, (0.95, right), 0.028, torn=(0, 8), seed=22)
    for layer in ('camisa', 'mangas'):
        m.on(layer).ball((0.215, 1.36, -0.05), (0.1, 0.075, 0.1), 'peito', 0.004, cut=True)
    m.on('camisa').ball((-0.03, 1.235, -0.16), (0.095, 0.105, 0.075), 'peito', 0.004, cut=True)
    for i in range(6):
        a = math.tau * (i + 0.3) / 6
        m.cone((-0.03 + math.cos(a) * 0.07, 1.235 + math.sin(a) * 0.08, -0.16), (-0.03 + math.cos(a) * 0.14, 1.235 + math.sin(a) * 0.16, -0.14), 0.026, 0.003, 'peito', 0.003, cut=True)
    m.stain(('camisa', 'mangas', 'calca'), shade, ragged(any_of(lambda p: 0.3 - p[:, 1], inside(brush((-0.12, 1.02, 0.13), (0.1, 0.09, 0.09))), inside(brush((0.1, 0.62, 0.1), (0.09, 0.1, 0.09))), inside(brush((-0.02, 0.98, -0.14), (0.16, 0.1, 0.08)))), 23, 0.13, 0.04))
    braco_pedra(m, b)
    crosta_em(m, ('camisa', 'mangas', 'pele'), [brush((0.22, 1.35, -0.02), (0.135, 0.115, 0.15)), brush((-0.03, 1.22, -0.14), (0.14, 0.15, 0.09)), brush(mix(b.at('bracoD'), b.at('antebracoD'), 0.85), (0.1, 0.13, 0.1))], 24)
    crosta_em(m, ('calca',), [brush((-0.18, 0.72, -0.02), (0.1, 0.13, 0.13)), brush(mix(b.at('canelaE'), b.at('peE'), 0.6), (0.1, 0.14, 0.1))], 25)
    return m


def cinto(pile, m, b, layer, tone='CharLeatherDark'):
    belt(pile, m, 0.955, 0.05, tone, 'quadril', 0.006, 'MetalLight', layer=layer)
    spot, n = onto(m, (0, 0.945, 0), (-0.72, 0, -0.7), 0.04)
    f = facing(n)
    pile.block(spot, (0.12, 0.15, 0.07), 'Rubber', 'quadril', 0.014, f)
    pile.block(spot + f @ vec(0, 0.055, 0.006), (0.126, 0.04, 0.07), 'MetalDark', 'quadril', 0.008, f)
    pile.block(spot + f @ vec(0, -0.02, 0.036), (0.05, 0.05, 0.006), faixa, 'quadril', 0.002, f)
    return spot + f @ vec(0.02, 0.075, 0)


def fio(pile, b, m, start, neck_end, tone='Rubber'):
    a = onto(m, (0, 1.05, 0), (-0.45, 0, -1), 0.012)[0]
    c = onto(m, (0, 1.24, 0), (-0.55, 0, -1), 0.014)[0]
    end = vec(*neck_end)
    skin = lambda p: {'quadril': np.clip((1.04 - p[:, 1]) / 0.08, 0, 1), 'peito': np.clip((p[:, 1] - 0.96) / 0.08, 0, 1) * np.clip((1.45 - p[:, 1]) / 0.1, 0, 1), 'cabeca': np.clip((p[:, 1] - 1.35) / 0.1, 0, 1)}
    pile.tube([start, a, c, vec(-0.12, 1.4, -0.17), mix((-0.12, 1.4, -0.17), end, 0.6) + (0, 0.02, -0.05), end], [0.0085] * 6, tone, skin, 6)


def joelheira(pile, m, b, tone='Rubber', trim_=faixa):
    for s, e in lados:
        a, c = b.at('canela' + e), b.at('pe' + e)
        spot, n = onto(m, a + (0, 0.0, 0), (0, 0, 1), 0.006)
        f = facing(n)
        pile.sphere(spot - n * 0.012, (0.062, 0.075, 0.032), tone, 'canela' + e, f, 5, 10)
        for y in (-0.03, 0.03): pile.block(spot + f @ vec(0, y, 0.016), (0.07, 0.014, 0.012), 'MetalDark', 'canela' + e, 0.003, f)
        band(pile, m, b.at('coxa' + e), a, 0.97, 0.024, 'CharLeatherDark', 0.004, 'calca', 11, 0.008, 0.16)
        band(pile, m, a, c, 0.14, 0.024, 'CharLeatherDark', 0.004, 'calca', 11, 0.008, 0.16)


def extremos(pile, b, boot_='Rubber', glove='Leather', size=1.24):
    hand(pile, b, -1, glove or cinza, 'Bone', size, 34, 1.0, 1.05, 0.02, None if glove else cinzaEscura, 340, 1.1, seed=2, glove=glove is not None)
    for s in (-1, 1): boot(pile, b, s, boot_, 'Black', 0.25, None, 'MetalDark' if s > 0 else crosta, None, 1.08, 270, 0.004)
    foot_ = b.at('peE')
    for i, (x, y, z, k) in enumerate(((-0.05, 0.02, 0.05, 1.0), (0.03, 0.03, 0.06, 0.8), (-0.066, 0.05, -0.02, 1.1), (0.0, 0.09, 0.055, 0.9))): pile.rock(foot_ + (x, y, z), (0.036 * k, 0.034 * k, 0.026 * k), 700 + i, 'peE' if y < 0.06 else 'canelaE', casca, 9)


def perfurador(b):
    m = macacao(b)
    pile, glow = m.mesh(1950, fine=8), Pile()
    for s, e in lados:
        for t, tone, w in ((0.6, faixa, 0.034), (0.73, 'EyeWhite', 0.018)):
            if s < 0: band(pile, m, b.at('antebraco' + e), b.at('mao' + e), t - 0.2, w, tone, 0.004, 'mangas', 11, 0.008, 0.1)
            band(pile, m, b.at('coxa' + e), b.at('canela' + e), t, w, tone, 0.004, 'calca', 11, 0.008, 0.16)
        front = [onto(m, (s * x, y, 0), (0, 0, 1), 0.007)[0] for x, y in ((0.105, 0.97), (0.102, 1.06), (0.1, 1.16), (0.098, 1.25), (0.094, 1.32))]
        back = [onto(m, (s * x, y, 0), (0, 0, -1), 0.007)[0] for x, y in ((0.09, 1.34), (0.075, 1.24), (0.055, 1.14), (0.06, 1.05), (0.075, 0.97))]
        if s < 0:
            over = [onto(m, (s * 0.092, 1.28, 0), (0, 1, z), 0.008)[0] for z in (0.5, -0.1, -0.7)]
            strap(pile, front + over + back, 0.036, 'Leather', follow(m), 0.01, lambda p: vec(0, max(0, p[1] - 1.27) * 9, p[2] * 4))
        else:
            strap(pile, front[:4], 0.036, 'Leather', follow(m), 0.01, lambda p: vec(0, 0, 1))
            strap(pile, back[2:], 0.036, 'Leather', follow(m), 0.01, lambda p: vec(0, 0, -1))
    strap(pile, ring_on(m, 1.12, 20, 0.012, layer='camisa'), 0.04, faixa, follow(m), 0.009, lambda p: vec(p[0], 0, p[2]))
    strap(pile, ring_on(m, 1.12, 20, 0.0165, layer='camisa'), 0.014, 'EyeWhite', follow(m), 0.009, lambda p: vec(p[0], 0, p[2]))
    pile.tube([onto(m, (-0.1, 1.275, 0), (0, 0, 1), 0.02)[0] + vec(math.cos(a) * 0.022, math.sin(a) * 0.022, 0) for a in np.linspace(0, math.tau, 11)], [0.006] * 11, 'MetalLight', 'peito', 5, 60, 1.0, (0, 0, 1), False)
    M.pocket(pile, m, -0.155, 1.2, (0.075, 0.08), azulEscuro, 'peito')
    spot, n = plate_on(pile, m, (-0.026, 1.205, 0), (0, 0, 1), (0.078, 0.036), 'EyeWhite', 'peito', 0.003, 0.003, 5, 0.01)
    numeros(pile, spot + n * 0.006, facing(n) @ euler(0, 0, 5), '317', 0.022, 'Black', 'peito')
    start = cinto(pile, m, b, 'camisa')
    joelheira(pile, m, b)
    contagio(m, pile, glow)
    extremos(pile, b)
    manopla(b, m, pile, glow)
    p, g = rosto(b)
    fio(pile, b, m, start, (-0.02, b.m['neck'] + 0.36, -0.235))
    return pile.join(p), glow.join(g)


def cristais_no_rosto(b, pile, glow, spots, scale=1.0, seed=300):
    base = vec(0, b.m['neck'], 0)
    for i, (x, y, z, dx, dy, dz, L, r) in enumerate(spots):
        q = base + vec(x, y, z) * scale
        gema(pile, glow, q, q + unit(vec(dx, dy, dz)) * L, r, 'cabeca', seed + i, 6 if L > 0.12 else 5, 0.52, 0.8, 2 if L > 0.12 else 1)


def rosto(b):
    def corte(m, P, R):
        m.stain('pele', crosta, ragged(inside(brush(P(0.13, 0.27, 0.09), R(0.105, 0.12, 0.13)), brush(P(0.1, 0.13, 0.1), R(0.07, 0.06, 0.08))), 7, 0.06, 0.02))
    p, g = head(b, cinza, cinzaEscura, vivo, 0.98, 0.85, 'torto', (1, 0), 'Black', None, 'ralo', (1, 0), 1.02, 'Bone', 'MangeDeep', 0.7, (corte,), 0.0, 5, 850, True, 'MangeDeep', 'Black', 1.2)
    dome_hat(p, b, 'DrillPaint', 'capacete', 1.03, None, (3, 0, -4), 'CharLeatherDark')
    base = vec(0, b.m['neck'], 0)
    cristais_no_rosto(b, p, g, ((0.082, 0.26, 0.15, 0.35, 0.18, 1.0, 0.19, 0.036), (0.11, 0.3, 0.13, 0.8, 0.55, 0.75, 0.16, 0.028), (0.125, 0.21, 0.12, 0.9, -0.15, 0.7, 0.13, 0.025), (0.07, 0.2, 0.16, 0.15, -0.35, 1.0, 0.1, 0.02), (0.05, 0.3, 0.17, -0.2, 0.35, 1.0, 0.09, 0.018), (0.16, 0.25, 0.05, 1.0, 0.1, 0.15, 0.14, 0.026), (0.14, 0.4, 0.03, 0.75, 1.0, 0.0, 0.24, 0.042), (0.09, 0.45, -0.05, 0.3, 1.0, -0.35, 0.18, 0.034), (0.17, 0.4, -0.06, 1.0, 0.55, -0.4, 0.17, 0.03)))
    pedrinhas(p, base + (0.135, 0.455, -0.02), (0.6, 1, -0.1), 0.055, 0.034, 'cabeca', 31, 7)
    spot = base + vec(-0.012, 0.455, 0.225)
    lampada(p, g, spot, (0, 0.1, 1), 'cabeca', 1.15)
    p.sheet([[base + vec(math.sin(a) * 0.236, 0.375 + y, -0.02 + math.cos(a) * 0.246) for y in (0.0, 0.03)] for a in np.linspace(-1.6, 1.6, 15)], 'CharLeatherDark', 'cabeca', 0.01, 60)
    return p, g


def respirador(b):
    tone, shade = 'DiverCanvas', 'DiverCanvasDark'
    m = carne(b, 1.1)
    M.trousers(m, b, 'ClothBrown', (0.97, 0.97), 0.026, 31, dirt=None)
    M.shirt(m, b, tone, 0.9, 0.044, blend=0.02, neck=None)
    m.cone((0, 1.28, -0.012), (0, 1.44, -0.02), 0.135, 0.125, 'peito', 0.03)
    M.sleeves(m, b, tone, (0.94, 0.42), 0.042, torn=(0, 8), seed=32, gap=0.08)
    for layer in ('camisa', 'mangas'): m.on(layer).ball((0.215, 1.37, -0.05), (0.1, 0.08, 0.1), 'peito', 0.004, cut=True)
    m.on('camisa').ball((-0.02, 1.2, -0.19), (0.115, 0.16, 0.085), 'peito', 0.004, cut=True)
    for i in range(8):
        a = math.tau * (i + 0.3) / 8
        m.cone((-0.02 + math.cos(a) * 0.085, 1.2 + math.sin(a) * 0.12, -0.19), (-0.02 + math.cos(a) * 0.17, 1.2 + math.sin(a) * 0.23, -0.16), 0.03, 0.003, 'peito', 0.003, cut=True)
    m.stain(('camisa', 'mangas'), shade, ragged(any_of(inside(brush((-0.14, 1.0, 0.14), (0.1, 0.13, 0.1))), inside(brush((0.12, 1.2, 0.15), (0.07, 0.1, 0.08))), inside(brush(b.at('antebracoE'), (0.09, 0.1, 0.09))), inside(brush((0.1, 0.96, -0.14), (0.12, 0.1, 0.09)))), 33, 0.13, 0.04))
    m.stain('calca', 'CharLeatherDark', ragged(lambda p: 0.34 - p[:, 1], 34, 0.15, 0.04))
    braco_pedra(m, b)
    crosta_em(m, ('camisa', 'mangas', 'pele'), [brush((0.22, 1.36, -0.02), (0.14, 0.12, 0.16)), brush((-0.02, 1.2, -0.17), (0.18, 0.22, 0.1)), brush(mix(b.at('bracoD'), b.at('antebracoD'), 0.85), (0.11, 0.13, 0.11))], 35)
    crosta_em(m, ('calca',), [brush((-0.18, 0.72, -0.02), (0.11, 0.14, 0.14))], 36)
    pile, glow = m.mesh(1950, fine=8), Pile()
    M.tails(pile, m, b, tone, shade, 0.95, 0.66, 8, 0.05, 37, 1.12)
    line = [onto(m, (0.0, y, 0), (0, 0, 1), 0.006, layer='camisa')[0] for y in np.linspace(1.36, 0.95, 8)]
    strap(pile, line, 0.05, shade, follow(m), 0.013, lambda p: vec(0, 0, 1))
    for y in (1.29, 1.18, 1.07, 0.98):
        q = onto(m, (0.0, y, 0), (0, 0, 1), 0.017, layer='camisa')[0]
        pile.block(q, (0.07, 0.026, 0.012), 'MetalDark', 'tronco' if y < 1.15 else 'peito', 0.004)
    belt(pile, m, 0.98, 0.055, 'CharLeatherDark', 'quadril', 0.008, 'Brass', layer='camisa')
    spot, n = onto(m, (0, 0.95, 0), (-0.85, 0, 0.5), 0.045)
    f = facing(n)
    pile.block(spot, (0.09, 0.13, 0.075), 'Leather', 'quadril', 0.014, f)
    pile.block(spot + f @ vec(0, 0.045, 0.034), (0.096, 0.05, 0.014), 'CharLeatherDark', 'quadril', 0.004, f)
    for i, x in enumerate((-0.028, 0.0, 0.028)): pile.tube([spot + f @ vec(x, 0.05, -0.01), spot + f @ vec(x * 1.2, 0.13, -0.006)], [0.011, 0.011], 'HullRed', 'quadril', 7, 40)
    for x in (-0.028, 0.0, 0.028): pile.tube([spot + f @ vec(x * 1.2, 0.13, -0.006), spot + f @ vec(x * 1.6, 0.17, 0.004)], [0.003, 0.002], 'Rope', 'quadril', 4)
    for s in (-1, 1): M.pocket(pile, m, s * 0.12, 1.12, (0.095, 0.09), shade, 'peito', tone)
    coil = onto(m, (0, 0.95, 0), (0.8, 0, -0.55), 0.03)
    f = facing(coil[1])
    for k in range(3): pile.tube([coil[0] + f @ vec(math.cos(a) * (0.075 - 0.006 * k), math.sin(a) * (0.085 - 0.006 * k) - 0.03, 0.012 * k) for a in np.linspace(0, math.tau, 13)], [0.011] * 13, 'Rope', 'quadril', 6, 60, 1.0, tuple(f[:, 2]), False)
    contagio(m, pile, glow)
    for i, (x, y, dy, L, r) in enumerate(((0.04, 1.32, 0.9, 0.24, 0.042), (-0.075, 1.3, 0.8, 0.2, 0.036), (0.05, 1.2, 0.45, 0.22, 0.04), (-0.09, 1.17, 0.35, 0.19, 0.034), (0.03, 1.08, 0.1, 0.18, 0.034), (-0.06, 1.05, -0.05, 0.15, 0.03))):
        q = onto(m, (x, y, 0), (0, 0, -1), -0.03)[0]
        gema(pile, glow, q, q + unit(vec(x * 2.5, dy, -1)) * L, r, 'peito' if y > 1.12 else 'tronco', 330 + i, 6, 0.55, 0.8, 2)
    extremos(pile, b, 'CharLeatherDark', 'Rubber', 1.3)
    manopla(b, m, pile, glow)
    p, g = mascara(b)
    return pile.join(p), glow.join(g)


def mascara(b):
    neck = b.m['neck']
    base = vec(0, neck, 0)
    m = Massa(0.0092, 0.03)
    m.on('pano', 'ClothBrown')
    m.ball(base + (0, 0.3, -0.02), (0.192, 0.182, 0.2), 'cabeca', 0.03)
    m.cone(base + (0, 0.17, -0.02), base + (0, -0.06, -0.018), 0.155, 0.135, 'cabeca', 0.05)
    m.ball(base + (0, 0.17, 0.05), (0.14, 0.09, 0.13), 'cabeca', 0.05)
    m.ball(base + (0, -0.03, -0.01), (0.17, 0.06, 0.15), 'peito', 0.04)
    for t, tilt in ((0.0, 6), (0.05, -5)): m.ball(base + (0, t, 0.0), (0.158, 0.026, 0.142), 'cabeca', 0.02, euler(tilt))
    m.on('capacete', 'CharLeatherDark')
    m.ball(base + (0, 0.355, -0.025), (0.214, 0.17, 0.224), 'cabeca', 0.02)
    m.box(base + (0, 0.215, 0), (0.3, 0.13, 0.3), 'cabeca', 0.004, euler(-6), 0.0, cut=True)
    m.on('aba', 'CharLeatherDark', 0.01).ball(base + (0, 0.352, 0.1), (0.2, 0.02, 0.17), 'cabeca', 0.01, euler(12))
    m.on('borracha', 'Rubber', 0.006)
    m.ball(base + (0, 0.17, 0.135), (0.092, 0.082, 0.078), 'cabeca', 0.03)
    m.ball(base + (0, 0.235, 0.17), (0.04, 0.05, 0.036), 'cabeca', 0.03)
    m.stain(('pano', 'capacete'), crosta, ragged(inside(brush(base + (0.17, 0.33, 0.05), (0.1, 0.16, 0.14))), 8, 0.07, 0.025))
    m.stain('capacete', 'Leather', ragged(inside(brush(base + (-0.1, 0.47, 0.06), (0.1, 0.06, 0.1)), brush(base + (-0.02, 0.4, -0.22), (0.12, 0.08, 0.06))), 9, 0.08, 0.03))
    p, g = m.mesh(1050, fine=8), Pile()
    for s in (-1, 1):
        d = unit(vec(s * 0.78, -0.25, 0.72))
        q = base + vec(s * 0.075, 0.15, 0.185)
        f = facing(d)
        p.tube([q - d * 0.012, q + d * 0.018], [0.04, 0.044], 'Rubber', 'cabeca', 12, 40)
        p.tube([q + d * 0.018, q + d * 0.058], [0.05, 0.05], 'MetalDark', 'cabeca', 14, 40)
        p.tube([q + d * 0.058, q + d * 0.066], [0.05, 0.036], 'MetalLight', 'cabeca', 14, 40)
        for k in range(5): p.block(q + d * 0.067 + f @ vec(0, (k - 2) * 0.014, 0), (0.05, 0.005, 0.006), 'Black', 'cabeca', 0.001, f)
    for k, y in enumerate((0.145, 0.165, 0.185)): p.block(base + (0, y, 0.212 - 0.002 * k), (0.036, 0.007, 0.008), 'MetalDark', 'cabeca', 0.002)
    for s in (-1, 1):
        turn = euler(-3, s * 17)
        c = base + vec(s * 0.082, 0.268, 0.168)
        aro(p, c, turn, 0.0, 0.034, 0.063, 0.048, 'Brass', 'cabeca', 16)
        p.sphere(c, (0.052, 0.052, 0.02), 'Black', 'cabeca', turn, 4, 14)
        if s < 0:
            g.sphere(c + turn @ vec(0.002, -0.003, 0.012), (0.024, 0.024, 0.014), vivo, 'cabeca', turn, 4, 12)
            for a, r in ((30, 0.044), (150, 0.04), (265, 0.044)): p.tube([c + turn @ vec(0.004, 0.0, 0.026), c + turn @ vec(math.cos(math.radians(a)) * r, math.sin(math.radians(a)) * r, 0.024)], [0.0018, 0.0014], 'EyeWhite', 'cabeca', 4)
    p.block(base + (0, 0.272, 0.196), (0.036, 0.02, 0.016), 'Brass', 'cabeca', 0.004)
    p.sheet([[base + vec(math.sin(a) * 0.206, 0.25 + 0.03 * math.cos(a) * 0 + y, -0.02 + math.cos(a) * 0.212) for y in (0.0, 0.04)] for a in np.linspace(0.75, math.tau - 0.75, 19)], 'CharLeatherDark', 'cabeca', 0.012, 60)
    cristais_no_rosto(b, p, g, ((0.084, 0.268, 0.17, 0.3, 0.12, 1.0, 0.17, 0.038), (0.1, 0.285, 0.165, 0.85, 0.5, 0.8, 0.13, 0.026), (0.075, 0.25, 0.17, 0.1, -0.5, 1.0, 0.09, 0.02), (0.11, 0.25, 0.16, 0.9, -0.3, 0.7, 0.1, 0.022), (0.15, 0.42, 0.02, 0.8, 0.9, 0.1, 0.24, 0.042), (0.17, 0.36, -0.06, 1.0, 0.35, -0.3, 0.19, 0.034), (0.09, 0.49, -0.04, 0.3, 1.0, -0.25, 0.17, 0.032), (0.18, 0.31, 0.06, 1.0, 0.1, 0.35, 0.12, 0.026)), 1.0, 340)
    pedrinhas(p, base + (0.165, 0.42, -0.01), (0.8, 0.7, 0), 0.06, 0.036, 'cabeca', 32, 7)
    lampada(p, g, base + vec(-0.02, 0.43, 0.205), (0, 0.12, 1), 'cabeca', 1.2, 'Brass', 'BrassDark')
    return p, g


def coroado(b):
    m = carne(b, 1.1)
    chest = b.m['chest']
    M.trousers(m, b, azul, (0.97, 0.7), 0.014, 41, 0.965, dirt=None)
    m.stain('calca', azulEscuro, ragged(any_of(lambda p: 0.3 - p[:, 1], inside(brush((0.13, 0.6, 0.1), (0.1, 0.1, 0.1)))), 42, 0.13, 0.04))
    c = vec(0.005, chest + 0.06, 0.12)
    m.on('pele').ball(c, (0.105, 0.125, 0.105), 'peito', 0.012, cut=True)
    for i in range(9):
        a = math.tau * (i + 0.2) / 9
        L = 0.05 + 0.035 * (i % 3)
        m.cone(c + (math.cos(a) * 0.08, math.sin(a) * 0.1, 0.0), c + (math.cos(a) * (0.1 + L), math.sin(a) * (0.12 + L), 0.0), 0.024, 0.004, 'peito', 0.004, cut=True)
    m.stain('pele', cinzaEscura, ragged(any_of(inside(brush((-0.12, 1.0, 0.08), (0.09, 0.1, 0.1))), inside(brush((0.05, 1.1, -0.12), (0.16, 0.16, 0.09))), inside(brush(mix(b.at('bracoE'), b.at('antebracoE'), 0.5), (0.08, 0.13, 0.08)))), 43, 0.12, 0.04))
    braco_pedra(m, b)
    crosta_em(m, ('pele',), [brush(c, (0.145, 0.165, 0.13)), brush((0.22, 1.34, -0.02), (0.16, 0.15, 0.17)), brush((-0.02, 1.2, -0.13), (0.16, 0.18, 0.09)), brush(mix(b.at('bracoD'), b.at('antebracoD'), 0.7), (0.11, 0.18, 0.11)), brush((0.1, 1.36, 0.02), (0.13, 0.09, 0.12))], 44)
    crosta_em(m, ('calca',), [brush((-0.18, 0.72, -0.02), (0.11, 0.14, 0.14))], 45)
    pile, glow = m.mesh(1950, fine=8), Pile()
    random = sorte.Random(9)
    glow.sphere(c + (0, 0, -0.045), (0.07, 0.085, 0.03), vivo, 'peito', None, 5, 10)
    for i in range(22):
        a = random.uniform(0, math.tau)
        k = math.sqrt(random.uniform(0.02, 1))
        q = c + vec(math.cos(a) * 0.098 * k, math.sin(a) * 0.116 * k, -0.075 + 0.075 * k * k)
        d = unit(vec(-math.cos(a) * k * 0.85, -math.sin(a) * k * 0.85, 1.0))
        gema(pile, glow, q - d * 0.015, q + d * random.uniform(0.045, 0.095), random.uniform(0.012, 0.021), 'peito', 400 + i, 5, 0.5, 0.9, 1, spark=False)
    placas(pile, m, [(c, (math.cos(a), math.sin(a), 0.25)) for a in np.linspace(0, math.tau, 12)[:-1]], 0.036, 'peito', 11, 'pele', casca, 0.5, 0.4, 0.1)
    path = [onto(m, (0, 0.965, 0), (math.sin(a), 0, math.cos(a)), 0.012, 0.5, 'pele')[0] + (0, 0.008 * math.sin(a * 5), 0) for a in np.linspace(-math.pi, math.pi, 23)]
    pile.tube(path, [(0.034, 0.042) if i % 3 else (0.028, 0.036) for i in range(23)], azulEscuro, 'quadril', 7, 70, 1.0, (0, 1, 0), False)
    knot = onto(m, (0.03, 0.95, 0), (0, 0, 1), 0.045, 0.5, 'pele')[0]
    pile.sphere(knot, (0.045, 0.04, 0.035), azul, 'quadril', None, 5, 9)
    for s in (-1, 1): pile.sheet([[knot + vec(s * (0.012 + 0.03 * t) + w * 0.035, -0.32 * t, 0.012 + 0.03 * math.sin(t * 3)) for w in (-1, 1)] for t in np.linspace(0, 1, 6)], azul if s < 0 else azulEscuro, lambda p: {'quadril': np.clip((p[:, 1] - 0.8) / 0.12, 0, 1), 'panoF': 1 - np.clip((p[:, 1] - 0.8) / 0.12, 0, 1)}, 0.016, 60)
    for s in (-1, 1):
        front = [onto(m, (s * x, y, 0), (0, 0, 1), 0.007)[0] for x, y in ((0.1, 0.98), (0.12, 1.07))]
        if s < 0:
            hang = [front[0], front[0] + vec(-0.05, -0.08, 0.04), front[0] + vec(-0.06, -0.22, 0.05), front[0] + vec(-0.03, -0.3, 0.03)]
            strap(pile, hang, 0.034, 'Leather', 'quadril', 0.01, lambda p: vec(-0.3, 0, 1))
    racha(pile, glow, m, [(c + (0.08, 0.08, -0.12), (0.5, 0.3, 1)), ((0.1, 1.33, 0), (0.4, 0.2, 1)), ((0.06, 1.4, 0), (0.6, 0.0, 1))], 0.014, None, 51, 0)
    racha(pile, glow, m, [(c + (-0.06, -0.08, -0.12), (-0.4, -0.2, 1)), ((0, 1.08, 0), (-0.5, 0, 1)), ((0, 1.0, 0), (-0.62, 0, 1))], 0.012, None, 52)
    racha(pile, glow, m, [(c + (-0.07, 0.05, -0.12), (-0.6, 0.2, 1)), ((0, 1.27, 0), (-0.75, 0, 1)), ((0, 1.3, 0), (-1, 0, 0.6))], 0.011, None, 53)
    racha(pile, glow, m, [((0, 1.3, 0), (0.6, 0.1, -1)), ((0, 1.18, 0), (0.42, 0, -1)), ((0, 1.06, 0), (0.55, 0, -1))], 0.013, None, 54, 0)
    hand(pile, b, -1, cinza, 'Black', 1.3, 26, 1.25, 1.2, 0.05, crosta, 340, seed=4)
    for s in (-1, 1): boot(pile, b, s, 'Rubber', 'Black', 0.23, None, 'MetalDark' if s > 0 else crosta, None, 1.08, 270, 0.004)
    band(pile, m, b.at('antebracoE'), b.at('maoE'), 0.7, 0.05, 'ClothWhite', 0.004, 'pele', 12, 0.01, 0.1)
    manopla(b, m, pile, glow)
    p, g = coroa(b)
    return pile.join(p), glow.join(g)


def coroa(b):
    neck = b.m['neck']
    base = vec(0, neck, 0)
    m = Massa(0.0092, 0.03)
    m.on('pele', cinza)
    m.cone(base + (0, -0.075, -0.018), base + (0, 0.13, -0.02), 0.078, 0.082, 'cabeca', 0.04)
    m.cone(base + (0, -0.09, -0.018), base + (0, -0.02, -0.02), 0.078, 0.072, 'peito', 0.03)
    m.ball(base + (0, 0.15, -0.03), (0.13, 0.075, 0.13), 'cabeca', 0.04)
    m.stain('pele', crosta, ragged(lambda p: p[:, 1] - neck - 0.11, 6, 0.06, 0.03))
    p, g = m.mesh(520, fine=5), Pile()
    j = Massa(0.008, 0.03)
    j.on('pele', cinza)
    J = lambda x, y, z: base + vec(x, y - 0.012, z)
    j.cone(J(0.135, 0.155, 0.0), J(0.108, 0.076, 0.1), 0.034, 0.036, 'mandibula', 0.02, True)
    j.cone(J(0.108, 0.076, 0.1), J(0, 0.058, 0.158), 0.036, 0.038, 'mandibula', 0.03, True)
    j.ball(J(0, 0.066, 0.06), (0.1, 0.026, 0.09), 'mandibula', 0.02)
    j.ball(J(0, 0.125, 0.075), (0.082, 0.038, 0.088), 'mandibula', 0.012, cut=True)
    j.stain('pele', cinzaEscura, lambda q: neck + 0.03 - q[:, 1])
    j.stain('pele', 'MangeDeep', inside(brush(J(0, 0.12, 0.075), (0.098, 0.04, 0.1))))
    p.join(j.mesh(420, fine=5.5))
    random = sorte.Random(4)
    for i in range(8):
        a = (i - 3.5) / 4 * 1.12
        tooth(p, J(math.sin(a) * 0.088, 0.105, 0.066 + math.cos(a) * 0.098), (0.02, random.uniform(0.026, 0.04), 0.0125), 'Bone', 'mandibula', euler(-6, math.degrees(a), random.uniform(-7, 7)), False)
    top = base + vec(0, 0.15, -0.02)
    g.sphere(top + (0, 0.05, 0.03), (0.085, 0.07, 0.085), vivo, 'cabeca', None, 5, 10)
    crown = ((0.0, 0.03, 0.0, 0.05, 1.0, 0.12, 0.42, 0.07), (0.07, 0.02, 0.04, 0.6, 1.0, 0.45, 0.33, 0.055), (-0.075, 0.02, 0.03, -0.62, 1.0, 0.4, 0.35, 0.058), (0.02, 0.02, 0.09, 0.15, 0.62, 1.0, 0.25, 0.05), (-0.05, 0.0, 0.09, -0.4, 0.4, 1.0, 0.2, 0.04), (0.08, 0.0, 0.07, 0.8, 0.35, 0.85, 0.2, 0.038), (0.1, 0.0, -0.04, 1.0, 0.7, -0.3, 0.27, 0.05), (-0.1, 0.0, -0.04, -1.0, 0.75, -0.35, 0.25, 0.048), (0.03, 0.02, -0.09, 0.2, 0.85, -0.9, 0.3, 0.055), (-0.05, 0.02, -0.08, -0.4, 1.0, -0.7, 0.24, 0.045), (0.0, 0.0, 0.11, 0.0, 0.05, 1.0, 0.13, 0.03), (-0.1, -0.01, 0.05, -1.0, 0.1, 0.6, 0.15, 0.03))
    for i, (x, y, z, dx, dy, dz, L, r) in enumerate(crown):
        q = top + vec(x, y, z)
        gema(p, g, q - unit(vec(dx, dy, dz)) * 0.03, q + unit(vec(dx, dy, dz)) * L, r, 'cabeca', 450 + i, 6, 0.55, 0.78, 2)
    pedrinhas(p, base + (0, 0.165, -0.015), (0, 1, 0), 0.125, 0.045, 'cabeca', 35, 13)
    hat = Pile()
    turn = euler(-20, 26, 30)
    c = top + vec(-0.13, 0.215, -0.02)
    hat.sphere(c, (0.208, 0.176, 0.218), 'EyeWhite', 'cabeca', turn, 7, 18, False, 0.0, 0.5, 0.06)
    hat.sphere(c + turn @ vec(0, -0.004, 0), (0.196, 0.164, 0.206), 'KhakiDark', 'cabeca', turn, 6, 16, False, 0.0, 0.5, 0.05)
    rings = []
    for i in range(19):
        a = math.tau * i / 18 + math.pi
        wide = 1.12 + 0.12 * max(0, math.cos(a)) ** 2
        rings.append([c + turn @ vec(math.sin(a) * 0.197, 0.006, math.cos(a) * 0.207), c + turn @ vec(math.sin(a) * 0.21 * wide, -0.016, math.cos(a) * 0.22 * wide)])
    hat.sheet(rings, 'EyeWhite', 'cabeca', 0.014, 60)
    for x in (-0.07, 0.0, 0.07):
        arc_ = [c + turn @ vec(x, math.cos(a) * 0.177 * math.sqrt(1 - (x / 0.21) ** 2), math.sin(a) * 0.218 * math.sqrt(1 - (x / 0.21) ** 2)) for a in np.radians([-60, -40, -20, 0, 20, 40, 58])]
        hat.tube(arc_, [0.006] + [0.013] * 5 + [0.006], 'EyeWhite', 'cabeca', 6, 70, 0.7)
    lampada(hat, None, c + turn @ vec(0.0, 0.085, 0.205), turn @ vec(0, 0.12, 1), 'cabeca', 1.1, lit=False)
    p.join(hat)
    return p, g


makes = {'a': perfurador, 'b': respirador, 'c': coroado}


def mineiro(which=('a', 'b', 'c')):
    b = esqueleto()
    pile, glow = Pile(), Pile()
    agrupados(b, pile, glow)
    picareta(b, pile, glow)
    b.part('corpo;todos', pile)
    b.part('brilho;todos', glow)
    for name in which:
        body, shine = makes[name](b)
        b.part('corpo;' + name, body)
        b.part('brilho;' + name, shine)
    return b.bake()


curvo = {'quadril': (4, 0, -3), 'tronco': (12, 0, 5), 'peito': (14, 0, 4), 'cabeca': (-14, 6, 10), 'mandibula': (14, 0, 0), 'bracoE': (-24, 0, -10), 'antebracoE': (-34, 0, 0), 'bracoD': (6, 0, 14), 'antebracoD': (-6, 0, 0), 'coxaE': (-8, 0, -4), 'canelaE': (6, 0, 0), 'coxaD': (-16, 0, 4), 'canelaD': (22, 0, 0)}


if __name__ == '__main__':
    options = [a for a in sys.argv if a in makes]
    b = mineiro(options or ('a', 'b', 'c'))
    conta(b)
    if '-foto' in sys.argv:
        names = options or ['a', 'b', 'c']
        front = [(pose_de(b, curvo, n), ((len(names) - 1) * 0.65 - 1.3 * i, 0, 0), 16) for i, n in enumerate(names)]
        back = [(pose_de(b, curvo, n), ((len(names) - 1) * 0.65 - 1.3 * i, 0, 0), 200) for i, n in enumerate(names)]
        mostra('min_frente' + ''.join(options), front, (0.3, 1.35, 5.4), (0, 0.98, 0), 46, (1700, 950))
        mostra('min_costas' + ''.join(options), back, (0.3, 1.35, 5.4), (0, 0.98, 0), 46, (1700, 950))
        mostra('min_claro' + ''.join(options), front, (0.3, 1.35, 5.4), (0, 0.98, 0), 46, (1700, 950), 'claro', ())
    if '-perto' in sys.argv:
        for n in options or 'abc': mostra('min_perto_' + n, [(pose_de(b, curvo, n), (0.42, 0, 0), 22), (pose_de(b, curvo, n), (-0.5, 0, 0), -38)], (0.0, 1.6, 2.1), (0, 1.38, 0), 36, (1500, 850))
    clean()
    b.finish()
