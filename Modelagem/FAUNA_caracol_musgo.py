from FAUNA_areia import *

pele, costas, sola, casca, listra, labio = 'DeepPale', 'DeepSkin', 'VerdigrisDark', 'Verdigris', 'VerdigrisDark', 'MushroomCream'
musgo, relva, ponta = 'CavernMoss', 'CavernGrass', 'CavernGrassTip'
eixo = vec(0, 0.6, -0.12)


def espiral(a):
    g = math.exp(-0.138 * a)
    angle = math.radians(-58) - a
    return eixo + vec(0, math.sin(angle), math.cos(angle)) * 0.325 * g, 0.158 * g, 0.165 + 0.03 * (1 - g) if a > 1.2 else 0.165


def cogumelo(body, glow, spot, n, tall, cap, tone, lean=(0, 0, 0), stem='FungusStem', light=True, dots=True):
    top = spot + unit(n * 0.45 + vec(0, 1, 0) + vec(*lean)) * tall
    body.tube([spot - n * 0.02, mix(spot, top, 0.5) + n * tall * 0.08, top], [cap * 0.3, cap * 0.2, cap * 0.22], stem, 'casca', 7)
    frame = facing(unit(top - spot), (0, 0, 1)) @ euler(90)
    target = glow if light else body
    target.sphere(top - unit(top - spot) * cap * 0.14, (cap, cap * 0.78, cap), tone, 'casca', frame, 4, 10, False, 0.0, 0.54, 0.22)
    body.sphere(top - unit(top - spot) * cap * 0.06, (cap * 0.82, cap * 0.16, cap * 0.82), labio, 'casca', frame, 3, 10)
    if dots:
        for i in range(4):
            a, b = 2.4 * i, 0.4 + 0.2 * i
            d = vec(math.sin(b) * math.cos(a), math.cos(b), math.sin(b) * math.sin(a))
            body.sphere(top - unit(top - spot) * cap * 0.14 + frame @ (d * vec(cap, cap * 0.78, cap)), cap * 0.13, labio, 'casca', None, 4, 6)
    return top


def esculpe(f):
    f.bone('corpo', (0, 0.12, 0))
    f.bone('frente', (0, 0.11, 0.18), 'corpo')
    f.bone('pescoco', (0, 0.17, 0.42), 'frente')
    f.bone('cabeca', (0, 0.33, 0.57), 'pescoco')
    f.bone('olhoE', (-0.045, 0.43, 0.62), 'cabeca', True)
    f.bone('talo2E', (-0.085, 0.54, 0.65), 'olhoE', True)
    f.bone('tentE', (-0.05, 0.325, 0.69), 'cabeca', True)
    f.bone('tras', (0, 0.1, -0.24), 'corpo')
    f.bone('cauda1', (0, 0.065, -0.46), 'tras')
    f.bone('casca', (0, 0.27, -0.04), 'corpo')
    m = Massa(0.0125, 0.06)
    m.on('pele', pele)
    m.chain([(0, 0.03, -0.72), (0, 0.07, -0.47), (0, 0.11, -0.2), (0, 0.125, 0.16), (0, 0.16, 0.4), (0, 0.27, 0.53), (0, 0.36, 0.6)], [0.018, 0.075, 0.135, 0.145, 0.128, 0.108, 0.1], ['cauda1', 'tras', 'corpo', 'frente', 'pescoco', 'pescoco'], 0.08)
    m.ball((0, 0.375, 0.635), (0.104, 0.088, 0.098), 'cabeca', 0.05)
    m.ball((0, 0.335, 0.695), (0.075, 0.052, 0.05), 'cabeca', 0.04)
    for s, e in lados:
        m.cone((s * 0.042, 0.42, 0.62), (s * 0.085, 0.545, 0.65), 0.033, 0.0215, 'olho' + e, 0.025)
        m.cone((s * 0.085, 0.545, 0.65), (s * 0.115, 0.66, 0.685), 0.0205, 0.0195, 'talo2' + e, 0.01)
        m.cone((s * 0.05, 0.325, 0.7), (s * 0.085, 0.3, 0.79), 0.021, 0.0135, 'tent' + e, 0.015)
        for i in range(12):
            z = 0.47 - 0.088 * i
            w = 0.172 * math.sqrt(max(0.05, 1 - ((z + 0.01) / 0.52) ** 2)) + 0.012 * (i % 2)
            m.ball((s * w, 0.028, z), (0.05, 0.03, 0.062), 'frente' if z > 0.12 else 'corpo' if z > -0.24 else 'tras' if z > -0.46 else 'cauda1', 0.04)
    m.box((0, -0.08, 0), (0.6, 0.08, 1.2), 'corpo', 0.001, None, 0.0, cut=True)
    m.stain('pele', costas, ragged(both_of(lambda p: p[:, 1] - 0.16 - 0.3 * np.clip(p[:, 2] - 0.3, 0, 1), lambda p: 0.5 - p[:, 2], lambda p: 0.13 - np.abs(p[:, 0])), 3, 0.08, 0.016))
    pintas = [brush((s * x, y, z), (0.03, r, r)) for s in (-1, 1) for x, y, z, r in ((0.1, 0.2, 0.4, 0.019), (0.12, 0.14, 0.32, 0.023), (0.09, 0.27, 0.5, 0.016), (0.1, 0.34, 0.56, 0.015), (0.1, 0.13, -0.32, 0.02), (0.07, 0.11, -0.44, 0.016), (0.11, 0.15, 0.48, 0.015))]
    m.stain('pele', costas, inside(*pintas))
    m.stain('pele', sola, ragged(lambda p: 0.032 - p[:, 1], 5, 0.07, 0.006))
    m.stain('pele', 'PlasterPink', inside(*pair(brush((0.085, 0.345, 0.69), (0.03, 0.017, 0.026)))))
    body = m.mesh(1300, fine=12)
    k = Massa(0.012, 0.05)
    k.on('casca', casca)
    for i in range(50):
        c, r, wide = espiral(i * math.tau * 2.35 / 49)
        k.ball(c, (wide, r, r), 'casca', 0.012)
    c, r, _ = espiral(0)
    k.ball(c + (0, -0.02, 0.03), (0.178, 0.17, 0.15), 'casca', 0.02)
    shell = list(k.shapes)
    k.ball(eixo, (0.2, 0.05, 0.05), 'casca', 0.02)
    k.on('musgo', musgo)
    random = sorte.Random(6)
    for q in shell[:30]:
        c = q.data['c']
        if c[1] < 0.66: continue
        for s in (-1, 0, 1):
            if random.random() < 0.18: continue
            spot, n = onto(k, c, (s * 1.0 + random.uniform(-0.3, 0.3), 1.0, (c[2] - eixo[2]) * 2), 0.0, 0.5, 'casca')
            k.ball(spot, (random.uniform(0.045, 0.075), 0.022, random.uniform(0.045, 0.07)), 'casca', 0.03, facing(n, (0, 0, 1)) @ euler(90))
    for a in range(5):
        spot, n = onto(k, eixo, (0.5 * (1 if a % 2 else -1), 1.0, 0.5 - 0.3 * a), 0.0, 0.7, 'casca')
        k.ball(spot, (0.085, 0.04, 0.085), 'casca', 0.04)
    sulco = lambda p: np.cos(np.arctan2(p[:, 1] - eixo[1], p[:, 2] - eixo[2]) * 9) * 0.03 - 0.008
    k.stain('casca', listra, both_of(sulco, lambda p: np.abs(p[:, 0]) - 0.05))
    k.stain('musgo', relva, ragged(lambda p: p[:, 1] - 0.9, 8, 0.09, 0.03))
    body.join(k.mesh(1000, fine=16))
    glow = Pile()
    for s, e in lados:
        c = vec(s * 0.118, 0.682, 0.692)
        olho(body, (0.118, 0.682, 0.692), 0.042, 'LumeTeal', 'talo2E', 16, 0, pele, 0.26, 6, (0.5, 0.5), 'EyeWhite', 1.3) if s < 0 else None
    half = body.skins['talo2E'] > 0.99
    right = half & (body.points[:, 0] > 0)
    body.skins['talo2D'][right], body.skins['talo2E'][right] = 1.0, 0.0
    boca = [onto(m, (0, 0.335 + 0.02 * abs(a) ** 2.5, 0.64), (math.sin(a), -0.05, math.cos(a)), 0.0005, 0.3)[0] for a in np.linspace(-0.85, 0.85, 11)]
    body.tube(boca, [0.003] + [0.0048] * 9 + [0.003], 'DeepMaw', 'cabeca', 5)
    place = lambda d: onto(k, eixo, d, -0.004, 0.8)
    for d, tall, cap, tone, lean, light in (((0.25, 1, -0.05), 0.15, 0.085, 'FungusGlow', (0.1, 0, 0), True), ((-0.35, 1, -0.35), 0.11, 0.064, 'FungusGlow', (-0.3, 0, -0.1), True), ((-0.1, 1, 0.42), 0.085, 0.05, 'LumeTeal', (-0.1, 0, 0.3), True), ((0.5, 1, -0.55), 0.085, 0.05, 'FungusCap', (0.3, 0, -0.2), False), ((0.55, 1, 0.3), 0.06, 0.036, 'FungusCap', (0.4, 0, 0), False), ((-0.55, 1, 0.12), 0.055, 0.034, 'LumeTeal', (-0.4, 0, 0), True)):
        spot, n = place(d)
        cogumelo(body, glow, spot, n, tall, cap, tone, lean, light=light)
    for i in range(12):
        d = (random.uniform(-0.75, 0.75), 1, random.uniform(-0.95, 0.65))
        spot, n = place(d)
        for q in range(2): body.spike(spot, spot + unit(n + vec(random.uniform(-0.5, 0.5), 0.5, random.uniform(-0.5, 0.5))) * random.uniform(0.05, 0.095), 0.009, ponta if (i + q) % 3 == 0 else relva, 'casca', 3, tuple(n * 0.006), steps=2, flat=0.5)
    for i in range(3):
        spot, n = place(((-0.6, 0.55, -0.1)[i], 1, (-0.2, -0.1, -0.85)[i]))
        for q in range(5):
            a = math.tau * q / 5 + i
            way = unit(vec(math.cos(a), 0.9, math.sin(a)) + n * 0.5)
            line = [spot, spot + way * 0.055, spot + way * 0.09 + vec(way[0], -0.15, way[2]) * 0.04]
            side = unit(np.cross(way, (0, 1, 0)))
            body.sheet([[line[j] + side * w, line[j] - vec(0, 0.003, 0), line[j] - side * w] for j, w in enumerate((0.004, 0.0135, 0.002))], relva if q % 2 else ponta, 'casca', 0.004)
    for i in range(6):
        spot, n = place(((0.05, -0.25, 0.4, -0.5, 0.15, 0.3)[i], 1, (0.2, 0.1, -0.2, -0.6, -0.75, 0.55)[i]))
        top = spot + unit(n + vec(0, 0.6, 0)) * 0.05
        body.tube([spot, top], [0.0035, 0.003], relva, 'casca', 4)
        glow.sphere(top, 0.0105, 'LumeViolet', 'casca', None, 4, 6)
    for s, e in lados:
        for i in range(7):
            z = 0.42 - 0.125 * i
            spot, n = onto(m, (0, 0.05, z), (s, 0.12, 0), 0.0, 0.5)
            glow.sphere(spot, (0.012, 0.012, 0.005), 'LumeTeal', 'frente' if z > 0.12 else 'corpo' if z > -0.2 else 'tras', facing(n), 4, 7)
    f.part('Brilho', glow)
    f.part('Corpo', body)


def movimentos(f):
    def olhos(t, k=1.0, n=1):
        return dict(olhoE=(7 * k * onda(t, n), 9 * k * onda(t, n, 0.2), 6 * k * onda(t, n * 2)), olhoD=(7 * k * onda(t, n, 0.35), 9 * k * onda(t, n, 0.5), -6 * k * onda(t, n * 2, 0.2)), talo2E=(9 * k * onda(t, n, -0.12), 8 * k * onda(t, n, 0.08), 0), talo2D=(9 * k * onda(t, n, 0.23), 8 * k * onda(t, n, 0.38), 0), tentE=(10 * k * onda(t, n * 2, 0.1), 8 * k * onda(t, n), 0), tentD=(10 * k * onda(t, n * 2, 0.5), 8 * k * onda(t, n, 0.4), 0))

    def parado(t):
        b, s = onda(t, 2), onda(t)
        return Pose((0, 0, 0), dict(**olhos(t, 1.2), pescoco=(2 * b, 7 * s, 0), cabeca=(-2 * b, 9 * onda(t, 1, 0.08), 4 * s), casca=(0.8 * b, 0, 1.4 * s)))

    ciclo(f, 'parado', 5.2, 40, parado)

    def andar(t, k=1.0):
        w = lambda a, d=0: a * k * onda(t, 1, d)
        return Pose((0, 0.006 * (1 + onda(t)), 0), dict(**olhos(t, 0.7), frente=(w(-3.2, 0.1) - 0.6, 0, 0), pescoco=(4 + w(5, 0), 2 * onda(t), 0), cabeca=(-3 + w(-5, -0.05), 0, 2 * onda(t, 1, 0.2)), tras=(w(2.6, 0.35) + 0.4, 0, 0), cauda1=(w(3.5, 0.2) + 1, 0, 0), casca=(w(3.4, 0.55), 0, w(2.2, 0.3))))

    f.clip('andar', 0.32 / 0.25, [andar(i / 30) for i in range(30)], True, 0.32)
    f.clip('correr', 0.36 / 0.4, [andar(i / 26, 1.5) for i in range(26)], True, 0.36)

    def comer(t):
        b = onda(t, 4)
        return Pose((0, 0, 0), dict(**olhos(t, 0.8), pescoco=(34 + 2 * b, 8 * onda(t), 0), cabeca=(6 + 7 * b, 0, 5 * onda(t, 2)), casca=(0.8 * b, 0, 0)))

    q = alcanca(f, comer(0), ('pescoco', 'cabeca'), 0.01, tip=('cabeca', 'mandibula', 'tentE', 'tentD'))
    ciclo(f, 'comer', 3.4, 36, lambda t: Pose((0, 0, 0), vezes(comer(t).turns, ('pescoco', 'cabeca'), q * 0.97)))

    def fechado(t):
        b = onda(t, 2)
        return Pose((0, 0, 0), dict(pescoco=(32, 0, 0), cabeca=(18 + b, 0, 0), olhoE=(-64, 0, 14), olhoD=(-64, 0, -14), talo2E=(-46, 0, 0), talo2D=(-46, 0, 0), tentE=(20, 0, 0), tentD=(20, 0, 0), casca=(3 + 0.9 * b, 0, 0)))

    low = pontos(f, fechado(0), ('cabeca', 'talo2E', 'talo2D', 'olhoE', 'olhoD'))[:, 1].min()
    print('FECHADO', round(low, 3))
    ciclo(f, 'descansar', 5.0, 30, fechado)
    solto, dentro = parado(0), fechado(0)
    dentro.turns['casca'] = vec(9, 0, 0)
    espia = blend(dentro, solto, 0.45)
    f.clip('encolher', 3.4, keyed([(0, solto), (0.28, dentro, quick), (1.5, dentro), (1.9, espia), (2.4, espia), (3.1, solto), (3.4, solto)], 3.4, 50))
    tomba_ = blend(dentro, dentro, 0)
    tomba_.tilt = vec(0, 0, 0)
    tomba_.turns.update(casca=vec(6, 0, -15), pescoco=vec(36, 12, 0), cabeca=vec(20, 0, 16), tentE=vec(30, 0, 0), tentD=vec(30, 0, 0))
    f.clip('morrer', 1.8, keyed([(0, solto), (0.35, soma(solto, pescoco=(-14, 0, 0), casca=(-5, 0, 0)), quick), (1.1, tomba_, heavy), (1.8, tomba_)], 1.8, 34))


if __name__ == '__main__':
    f = bicho('caracol_musgo', esculpe)
    movimentos(f)
    fim(f, receita=dict(trato='rocha', macio=0.014, fio=110, forca=0.34), head=((0, 0.5, 0.65), 0.34), mostra=(('encolher', 0.3), ('comer', 0.1)))
