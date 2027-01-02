from FAUNA_neve import *


def esqueleto(f, d):
    f.root = 'corpo'
    f.bone('corpo', (0, 0.88, -0.05))
    f.bone('quadril', (0, 0.86, -0.42), 'corpo')
    f.bone('peito', (0, 0.94, 0.22), 'corpo')
    f.bone('pescoco', d['pescoco'], 'peito')
    f.bone('cabeca', d['cabeca'], 'pescoco')
    f.bone('mandibula', vec(*d['cabeca']) + (0, -0.05, 0.05), 'cabeca')
    f.bone('orelhaE', vec(*d['cabeca']) + (-0.13, 0.13, 0.0), 'cabeca', True)
    f.bone('cauda1', (0, 0.96, -0.84), 'quadril')
    f.bone('pernaFE', (-0.22, 0.9, 0.42), 'peito', True)
    f.bone('canelaFE', (-0.27, 0.5, 0.37), 'pernaFE', True)
    f.bone('pataFE', (-0.28, 0.14, 0.45), 'canelaFE', True)
    f.bone('dedosFE', (-0.28, 0.06, 0.6), 'pataFE', True)
    f.bone('pernaTE', (-0.2, 0.8, -0.5), 'quadril', True)
    f.bone('canelaTE', (-0.26, 0.45, -0.36), 'pernaTE', True)
    f.bone('pataTE', (-0.26, 0.13, -0.6), 'canelaTE', True)
    for s, e in lados:
        f.leg('F' + e, 'pernaF' + e, 'canelaF' + e, 'pataF' + e, (s * 0.28, 0, 0.5))
        f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.26, 0, -0.5))


def patas(m, w=1.0):
    for s, e in lados:
        m.cone((s * 0.2, 0.94, 0.4), (s * 0.27, 0.52, 0.37), 0.2, 0.145, 'pernaF' + e, 0.12)
        m.cone((s * 0.27, 0.52, 0.37), (s * 0.28, 0.16, 0.44), 0.14, 0.108 * w, 'canelaF' + e, 0.05)
        m.ball((s * 0.28, 0.085, 0.5), (0.118 * w, 0.09, 0.14), 'pataF' + e, 0.05)
        m.ball((s * 0.2, 0.74, -0.47), (0.19, 0.3, 0.27), 'pernaT' + e, 0.1)
        m.cone((s * 0.22, 0.66, -0.44), (s * 0.26, 0.44, -0.37), 0.19, 0.135, 'pernaT' + e, 0.08)
        m.cone((s * 0.26, 0.44, -0.37), (s * 0.26, 0.16, -0.58), 0.13, 0.092 * w, 'canelaT' + e, 0.05)
        m.cone((s * 0.26, 0.085, -0.61), (s * 0.26, 0.07, -0.42), 0.09 * w, 0.095 * w, 'pataT' + e, 0.05)
        for k in range(5):
            u = k - 2
            m.cone((s * 0.28 + u * 0.043 * w, 0.075, 0.57), (s * 0.28 + u * 0.05 * w, 0.045, 0.655 - abs(u) * 0.016), 0.038 * w, 0.034 * w, 'dedosF' + e, 0.018)
            m.cone((s * 0.26 + u * 0.034 * w, 0.065, -0.38), (s * 0.26 + u * 0.04 * w, 0.042, -0.31 - abs(u) * 0.012), 0.034 * w, 0.032 * w, 'pataT' + e, 0.016)
        m.box((s * 0.28, -0.1, 0.0), (0.3, 0.1, 1.4), 'pataF' + e, 0.008, None, 0.0, cut=True)


def garras(pile, tone, front, back, w=1.0):
    for s, e in lados:
        for k in range(5):
            u = k - 2
            tip = vec(s * 0.28 + u * 0.05 * w, 0.052, 0.672 - abs(u) * 0.016)
            pile.spike(tip, tip + (u * 0.006, -0.042, front), 0.016, tone, 'dedosF' + e, 5, (0, 0.016, 0), steps=2, flat=1.3)
            tip = vec(s * 0.26 + u * 0.04 * w, 0.046, -0.292 - abs(u) * 0.012)
            pile.spike(tip, tip + (0, -0.032, back), 0.013, tone, 'pataT' + e, 4, (0, 0.008, 0), steps=1)


def cara(f, m, P, c):
    b = 'cabeca'
    k = Barro(0.0105, 0.035, 0.008, c['pelo'], 170, 1.9)
    k.on('pele', c['base'])
    long, wide = c['focinho'], c['largo']
    P.ball(k, (0, 0.03, 0.02), (0.165 * wide, 0.15, 0.175), b, 0.05)
    P.ball(k, (0, 0.085, 0.07), (0.12 * wide, 0.085, 0.11), b, 0.05)
    P.ball(k, (0.1 * wide, -0.03, 0.04), (0.085, 0.09, 0.1), b, 0.05, both=True)
    P.cone(k, (0, 0.0, 0.0), (0, -0.02, -0.16), 0.145 * wide, 0.1, 'pescoco', 0.06)
    P.cone(k, (0, -0.005, 0.14), (0, -0.022, long - 0.05), 0.092, 0.064, b, 0.06)
    P.cone(k, (0, 0.03 + c['testa'], 0.12), (0, 0.018, long - 0.04), 0.045, 0.036, b, 0.045)
    P.ball(k, (0.032, -0.042, long - 0.055), (0.042, 0.04, 0.062), b, 0.03, both=True)
    P.cone(k, (0.035, 0.1, 0.135), (0.1, 0.075, 0.12), 0.03, 0.032, b, 0.03, both=True)
    for s, e in lados:
        spot = (s * 0.118 * wide, 0.155, -0.01)
        P.ball(k, spot, (c['orelha'], c['orelha'] * 1.05, 0.034), 'orelha' + e, 0.025, euler(0, s * 28, s * -20))
        P.ball(k, vec(*spot) + (s * 0.016, 0.006, 0.038), (c['orelha'] * 0.62, c['orelha'] * 0.66, 0.028), 'orelha' + e, 0.01, euler(0, s * 28, s * -20), cut=True)
        k.stain('pele', c['ouvido'], inside(P.brush(vec(*spot) + (s * 0.014, 0.004, 0.034), (c['orelha'] * 0.66, c['orelha'] * 0.7, 0.03), euler(0, s * 28, s * -20))))
    P.box(k, (0, -0.115, 0.25), (0.13, 0.045, 0.2), b, 0.014, euler(3), 0.012, cut=True)
    P.ball(k, (0, -0.07, 0.24), (0.05, 0.034, 0.1), b, 0.014, cut=True)
    k.stain('pele', c['cara'], ragged(inside(P.brush((0, -0.03, long - 0.04), (0.11, 0.1, c['claro'])), P.stroke((0, 0.06, 0.1), (0, 0.02, long), 0.05, 0.05)), 4, 0.07, 0.012))
    k.stain('pele', c['boca'], inside(P.brush((0, -0.075, 0.22), (0.075, 0.032, 0.17))))
    k.stain('pele', c['labio'], any_of(inside(P.stroke((0.06, -0.074, 0.12), (0.036, -0.074, long - 0.02), 0.014, 0.012)), inside(P.stroke((-0.06, -0.074, 0.12), (-0.036, -0.074, long - 0.02), 0.014, 0.012))))
    orbita(k, (0.045 * wide, 0.052, 0.07), (0.5, 0.1, 0.85), 0.0215 * P.s, c['sombra'], P)
    for s in (1, -1):
        for q, way, r in (((0.1 * wide, -0.02, 0.0), (0.035, -0.07, -0.045), 0.085), ((0.07 * wide, -0.06, 0.0), (0.02, -0.09, -0.02), 0.075), ((0.11 * wide, 0.04, -0.04), (0.025, -0.05, -0.055), 0.08)): P.cone(k, (q[0] * s, q[1], q[2]), ((q[0] + way[0]) * s, q[1] + way[1], q[2] + way[2]), r, 0.03, b, 0.05)
    k.emenda(m, P, -0.05, 0.05, 0.1)
    head = k.mesh(c['malha'], fine=7)
    j = Barro(0.01, 0.03, 0.006, c['pelo'] * 0.6, 170, 1.6)
    j.on('pele', c['queixo'])
    P.cone(j, (0.066, -0.078, 0.06), (0.022, -0.09, long - 0.075), 0.036, 0.024, 'mandibula', 0.03, both=True)
    P.ball(j, (0, -0.09, long - 0.07), (0.036, 0.025, 0.036), 'mandibula', 0.03)
    P.ball(j, (0, -0.088, 0.14), (0.06, 0.028, 0.12), 'mandibula', 0.03)
    P.ball(j, (0, -0.062, 0.18), (0.038, 0.026, 0.13), 'mandibula', 0.01, cut=True)
    j.stain('pele', c['base'], ragged(lambda p: 0.17 - ((p - P.o) @ P.r)[:, 2] / P.s, 5, 0.1, 0.02))
    j.stain('pele', c['boca'], inside(P.brush((0, -0.06, 0.18), (0.046, 0.032, 0.14))))
    head.join(j.mesh(300, fine=8))
    local = Pile()
    local.sphere((0, -0.072, 0.17), (0.03, 0.012, 0.1), 'CharTongue', 'mandibula', euler(3), 4, 8)
    nose = vec(0, 0.012, long + 0.006)
    local.sphere(nose, (0.042, 0.031, 0.028), c['nariz'], b, euler(-16), 6, 10)
    for s in (-1, 1):
        local.sphere(nose + (s * 0.02, -0.006, 0.021), (0.011, 0.008, 0.007), 'Black', b, euler(0, s * 30, 0), 3, 6)
        local.spike((s * 0.036, -0.058, long - 0.06), (s * 0.038, -0.093, long - 0.056), 0.011, 'CharTeeth', b, 5, (0, 0, 0.004), steps=1)
        local.spike((s * 0.027, -0.088, long - 0.078), (s * 0.029, -0.044, long - 0.072), 0.01, 'CharTeeth', 'mandibula', 5, steps=1)
        for q in range(3): local.spike((s * (0.043 + q * 0.004), -0.064, long - 0.095 - q * 0.026), (s * (0.043 + q * 0.004), -0.085, long - 0.095 - q * 0.026), 0.01, 'CharTeeth', b, 4, steps=1)
    P.put(head, local)
    olhos(head, k, (0.045 * wide, 0.052, 0.07), (0.5, 0.1, 0.85), 0.024 * P.s, c['iris'], c['palpebra'], sink=0.6, pupil=0.62, opened=0.36, tilt=-14, pitch=22, ahead=0.25, place=P)
    return head


def movimentos(f, c):
    lento, baixo = c['anda'], c['cabecaBaixa']
    base = dict(pescoco=(baixo, 0, 0), cabeca=(2, 0, 0))

    def parado(t):
        b, s = onda(t, 2), onda(t)
        twitch = max(0.0, onda(t, 1, 0.1)) ** 8 * onda(t, 14)
        return Pose((0.018 * s, -0.012 + 0.008 * b, 0), dict(corpo=(0.4 * b, 0, 1.2 * s), peito=(-1.2 * b, 0, -0.5 * s), quadril=(0.6 * b, 0, -1.0 * s), pescoco=(baixo + 3 + 2 * b, 9 * s, 0), cabeca=(3 - 2 * b, 12 * onda(t, 1, 0.07), 3 * s), mandibula=(1 + 1.5 * b, 0, 0), orelhaE=(0, 18 * twitch, 0), orelhaD=(0, -7 * onda(t, 3, 0.3), 0), cauda1=(0, 8 * onda(t, 3), 0)))

    def andar(t):
        a, bob = onda(t, 1, 0.05), onda(t, 2, 0.08)
        return Pose((0.045 * a, -0.035 + 0.016 * bob, 0), dict(corpo=(1.0 * bob, 0, 4.5 * a), peito=(1.6 * bob, 6 * a, -4 * a), quadril=(-1.6 * bob, -7 * a, 4 * a), pescoco=(baixo + 9 + 4 * bob, -6 * a, 2 * a), cabeca=(-2 - 3 * bob, -3 * a, 4 * onda(t, 1, -0.1)), mandibula=(3 + 2 * bob, 0, 0), orelhaE=(4 * bob, 0, 0), orelhaD=(4 * bob, 0, 0), cauda1=(0, 10 * a, 0)))

    def correr(t):
        g, q = onda(t, 1, 0.12), onda(t, 1, -0.13)
        return Pose((0, -0.03 + 0.075 * onda(t, 1, 0.36), 0), dict(corpo=(5 * g, 0, 2 * q), peito=(-9 * q - 2, 0, 0), quadril=(17 * q + 3, 0, 0), pescoco=(baixo + 4 - 9 * g, 0, 0), cabeca=(-6 + 6 * g, 0, 3 * q), mandibula=(12 + 5 * q, 0, 0), orelhaE=(-30, 0, 0), orelhaD=(-30, 0, 0), cauda1=(-10, 0, 0)))

    f.volta('parado', 4.6, parado, 36)
    f.ritmo('andar', lento, 1.24, dict(TE=0.0, FE=0.22, TD=0.5, FD=0.72), 0.65, {'F': 0.11, 'T': 0.09}, {'F': 52, 'T': 34}, andar)
    f.ritmo('correr', c['corre'], 3.3, dict(TE=0.0, TD=0.11, FE=0.45, FD=0.57), 0.27, {'F': 0.2, 'T': 0.19}, {'F': 74, 'T': 50}, correr, 26, {'F': 0.06, 'T': 0.06})

    bicho = Pose((0, -0.012, 0), base)

    def comer(t):
        b, s = onda(t, 6), onda(t)
        puxa = max(0.0, onda(t, 2)) ** 3
        return Pose((0.01 * s, -0.11, 0.05), dict(corpo=(9, 0, 1.5 * s), peito=(15, 0, 0), quadril=(-8, 0, 0), pescoco=(c['come'] - 9 * puxa, 7 * s, 0), cabeca=(c['comeCabeca'] + 4 * puxa, 6 * s, 9 * puxa), mandibula=(9 + 8 * b, 0, 0), orelhaE=(6, 6 * s, 0), orelhaD=(6, -6 * s, 0)), dict(FE=(-0.05, 0, 0.12), FD=(0.05, 0, -0.03)))

    f.volta('comer', 4.0, comer, 48)

    def descansar(t):
        b, s = onda(t, 2), onda(t)
        return Pose((0, -0.41 + 0.008 * b, 0), dict(corpo=(1 + 0.6 * b, 0, 3), peito=(4 - 1.6 * b, 0, -1), quadril=(-3 + b, 0, -2), pescoco=(c['deita'] + 1.5 * b, 7 + 3 * s, 0), cabeca=(-4 - b, 5 * s, 6), orelhaE=(5, 0, 0), orelhaD=(5 + 12 * max(0.0, onda(t, 1, 0.3)) ** 8 * onda(t, 12), 0, 0)), dict(FE=(-0.05, 0, 0.3), FD=(0.05, 0, 0.24), TE=(-0.14, 0, 0.28), TD=(0.14, 0, 0.3)))

    f.volta('descansar', 5.6, descansar, 36)

    pe = dict(TE=(-0.07, 0, 0.08), TD=(0.07, 0, 0.08))
    brava = dict(orelhaE=(-28, 0, 0), orelhaD=(-28, 0, 0))
    alto = dict(brava, corpo=(-66, 0, 0), quadril=(14, 0, 0), peito=(-8, 0, 0), pescoco=(44, 0, 0), cabeca=(26, 0, 0), mandibula=(3, 0, 0), orelhaE=(0, 0, 0), orelhaD=(0, 0, 0))
    mao = dict(pe, FE=(0.03, 0.93, -0.12), FD=(-0.03, 0.97, -0.1))
    de = dict(FE=34, FD=38)
    junta = Pose((0, -0.16, -0.18), dict(corpo=(-9, 0, 0), quadril=(-6, 0, 0), peito=(-3, 0, 0), pescoco=(baixo, 0, 0)), dict(pe, FE=(0, 0, 0.04), FD=(0, 0, 0.04)))
    meio = Pose((0, 0.06, -0.28), mista(alto, corpo=(-38, 0, 0), pescoco=(28, 0, 0), cabeca=(12, 0, 0)), dict(pe, FE=(0, 0.42, 0.0), FD=(0, 0.48, 0.0)), pitch=dict(FE=30, FD=30))
    empe = Pose((0, 0.2, -0.37), alto, mao, pitch=de)
    olha = Pose((0.05, 0.21, -0.37), mista(alto, pescoco=(42, 20, 0), cabeca=(18, 16, 4), corpo=(-67, 0, 3)), mao, pitch=de)
    olha2 = Pose((-0.05, 0.2, -0.37), mista(alto, pescoco=(42, -20, 0), cabeca=(18, -16, -4), corpo=(-67, 0, -3)), mao, pitch=de)
    enche = Pose((0, 0.22, -0.38), mista(alto, peito=(-12, 0, 0), pescoco=(50, 0, 0), cabeca=(32, 0, 0), mandibula=(8, 0, 0)), mao, pitch=de)
    ruge = Pose((0, 0.2, -0.34), mista(alto, **mista(brava, corpo=(-62, 0, 0), pescoco=(34, 0, 0), cabeca=(12, 0, 0), mandibula=(36, 0, 0))), dict(pe, FE=(-0.14, 1.15, 0.0), FD=(0.14, 1.2, 0.02)), pitch=dict(FE=-10, FD=-14))
    ruge2 = Pose((0, 0.2, -0.34), mista(ruge.turns, pescoco=(32, 14, 0), cabeca=(10, 8, 8), mandibula=(40, 0, 0)), ruge.feet, pitch=ruge.pitch)
    ruge3 = Pose((0, 0.2, -0.34), mista(ruge.turns, pescoco=(32, -14, 0), cabeca=(10, -8, -8), mandibula=(38, 0, 0)), ruge.feet, pitch=ruge.pitch)
    cai = Pose((0, -0.14, 0.05), dict(corpo=(7, 0, 0), peito=(8, 0, 0), quadril=(-9, 0, 0), pescoco=(baixo + 12, 0, 0), cabeca=(-6, 0, 0), mandibula=(8, 0, 0)), dict(pe, FE=(-0.03, 0, 0.14), FD=(0.03, 0, 0.14)))
    f.cena('levantar', [(0, bicho), (0.4, junta), (0.8, meio), (1.25, empe, quick), (1.9, olha), (2.6, olha2), (2.95, enche), (3.2, ruge, quick), (3.55, ruge2), (3.95, ruge3), (4.3, ruge), (4.6, empe), (4.95, meio), (5.2, cai, heavy), (5.45, cai), (6.0, bicho)], 110)

    urra = Pose((0, -0.02, -0.07), mista(brava, corpo=(-4, 0, 0), peito=(-7, 0, 0), quadril=(3, 0, 0), pescoco=(baixo - 20, 0, 0), cabeca=(-12, 0, 0), mandibula=(36, 0, 0)), dict(FE=(-0.07, 0, 0.1), FD=(0.07, 0, 0.1)))
    f.cena('rugir', [(0, bicho), (0.35, urra, quick), (0.7, Pose(urra.move, mista(urra.turns, pescoco=(baixo - 16, 14, 0), cabeca=(-10, 8, 7)), urra.feet)), (1.15, Pose(urra.move, mista(urra.turns, pescoco=(baixo - 16, -14, 0), cabeca=(-10, -8, -7)), urra.feet)), (1.5, urra), (2.1, bicho)], 42)

    arma = Pose((-0.08, -0.03, -0.14), mista(brava, corpo=(-7, 9, 7), peito=(-10, 16, 7), quadril=(3, 0, -4), pescoco=(baixo - 6, -16, 0), cabeca=(-6, -12, 0), mandibula=(24, 0, 0)), dict(FD=(0.26, 0.95, 0.16), FE=(-0.08, 0, 0.08), TE=(-0.05, 0, 0), TD=(0.06, 0, -0.06)), pitch=dict(FD=-30))
    corta = Pose((-0.06, -0.1, 0.17), mista(brava, corpo=(7, -11, -4), peito=(7, -20, -7), quadril=(-5, 0, 0), pescoco=(baixo, 17, 0), cabeca=(-10, 10, 0), mandibula=(32, 0, 0)), dict(FD=(-0.36, 0.36, 0.5), FE=(-0.1, 0, 0.12), TE=(-0.05, 0, 0), TD=(0.06, 0, -0.06)), pitch=dict(FD=20))
    baixa = Pose((-0.04, -0.09, 0.15), mista(corta.turns, peito=(8, -14, -3), mandibula=(14, 0, 0)), dict(corta.feet, FD=(-0.28, 0, 0.34)))
    f.cena('atacar', [(0, bicho), (0.38, arma, quick), (0.5, arma), (0.64, corta, heavy), (0.8, baixa, quick), (0.95, baixa), (1.35, bicho)], 34)

    def farejar(t):
        fung, s = onda(t, 9), onda(t)
        alta = c['fareja']
        return Pose((0.012 * s, -0.015, 0.02), dict(corpo=(-2 if alta < 0 else 4, 0, s), peito=(-4 if alta < 0 else 6, 0, 0), pescoco=(baixo + alta + 5 * onda(t, 2), 15 * s, 0), cabeca=((-10 if alta < 0 else 6) + 2.4 * fung, 9 * onda(t, 1, 0.1), 0), mandibula=(2 + fung, 0, 0), orelhaE=(6, 0, 0), orelhaD=(6, 0, 0)))

    f.volta('farejar', 3.4, farejar, 50)
    if c.get('nada'):
        def nadar(t):
            a, bob = onda(t), onda(t, 2)
            return Pose((0.02 * a, -0.1 + 0.02 * bob, 0), dict(corpo=(-5 + bob, 0, 3 * a), peito=(-3, 3 * a, -2 * a), quadril=(7, -3 * a, 0), pescoco=(baixo - 20, -3 * a, 0), cabeca=(5 - bob, 0, -2 * a), mandibula=(3, 0, 0), orelhaE=(-16, 0, 0), orelhaD=(-16, 0, 0),
                pernaFE=(-32 - 42 * a, 0, 0), canelaFE=(-18 + 26 * onda(t, 1, 0.25), 0, 0), pataFE=(26 + 26 * onda(t, 1, 0.1), 0, 0), pernaFD=(-32 + 42 * a, 0, 0), canelaFD=(-18 - 26 * onda(t, 1, 0.25), 0, 0), pataFD=(26 - 26 * onda(t, 1, 0.1), 0, 0),
                pernaTE=(44 + 9 * a, 0, 0), canelaTE=(12, 0, 0), pataTE=(44 + 8 * a, 0, 0), pernaTD=(44 - 9 * a, 0, 0), canelaTD=(12, 0, 0), pataTD=(44 - 8 * a, 0, 0)), limp=1.0)
        f.volta('nadar', 1.35, nadar, 28)

    cede = Pose((0, -0.32, 0.03), dict(corpo=(7, 0, -6), peito=(6, 0, -4), quadril=(-4, 0, 0), pescoco=(baixo - 8, -8, 0), cabeca=(-10, 0, -8), mandibula=(22, 0, 0)), dict(FE=(-0.1, 0, 0.2), FD=(0.12, 0, 0.14), TE=(-0.06, 0, 0.06), TD=(0.08, 0, 0.06)))
    chao = dict(peito=(4, 4, 0), quadril=(-4, -4, 0), pescoco=(baixo + 8, 6, 0), cabeca=(6, 0, 12), mandibula=(12, 0, 0), orelhaE=(10, 0, 0), orelhaD=(10, 0, 20), pernaFE=(-22, 0, 4), canelaFE=(-20, 0, 0), pataFE=(34, 0, 0), pernaFD=(-40, 0, -14), canelaFD=(-18, 0, 0), pataFD=(30, 0, 0), pernaTE=(-8, 0, 4), canelaTE=(22, 0, 0), pataTE=(10, 0, 0), pernaTD=(-26, 0, -12), canelaTD=(36, 0, 0), pataTD=(10, 0, 0))
    queda = deitado(f, 1, 0.33, chao)
    f.cena('morrer', [(0, bicho), (0.45, cede, quick), (0.8, cede), (1.35, queda, heavy), (1.5, deitado(f, 1, 0.365, mista(chao, pescoco=(baixo, 2, 0)), (0, 0, -4))), (1.7, queda), (2.3, queda)], 46)


def pardo():
    f = Bicho('urso_pardo')
    esqueleto(f, dict(pescoco=(0, 1.0, 0.6), cabeca=(0, 1.02, 0.9)))
    c = dict(base='WoodDark', cara='CharFurDark', sombra='CharLeatherDark', ouvido='RootDark', boca='CharMouth', labio='Soot', queixo='CharFurDark', nariz='EyeBlack', iris='BarkDark', palpebra='RootDark', focinho=0.335, largo=1.06, testa=0.0, orelha=0.06, pelo=0.18, claro=0.12, malha=1900, anda=1.3, corre=8.0, cabecaBaixa=6, come=44, comeCabeca=4, deita=14, fareja=22)
    m = Barro(0.019, 0.055, 0.035, 0.2, 90)
    m.on('pele', 'WoodDark')
    m.ball((0, 0.9, 0.3), (0.33, 0.37, 0.4), 'peito', 0.1)
    m.ball((0, 1.14, 0.27), (0.19, 0.19, 0.28), 'peito', 0.12)
    m.ball((0, 0.85, -0.1), (0.34, 0.35, 0.44), 'corpo', 0.14)
    m.ball((0, 0.84, -0.46), (0.33, 0.34, 0.38), 'quadril', 0.12)
    m.chain([(0, 1.0, 0.5), (0, 1.0, 0.72), (0, 1.0, 0.92)], [0.27, 0.225, 0.165], 'pescoco', 0.13)
    m.cone((0, 0.96, -0.8), (0, 0.9, -0.9), 0.07, 0.04, 'cauda1', 0.04)
    patas(m)
    mechas(m, 26, 3, (-0.75, 0.6, 0.9), (20, 100), 0.06, long=2.3)
    mechas(m, 16, 5, (-0.55, 0.5, 0.8), (130, 180), 0.065, (0, -0.9, -0.6), 2.0)
    mechas(m, 10, 8, (0.5, 0.85, 1.0), (30, 175), 0.06, (0, -0.7, -0.9), 2.2)
    for s, e in lados:
        for p, d, r, b in (((0.3, 0.5, 0.28), (0.03, -0.09, -0.11), 0.06, 'canelaF'), ((0.3, 0.34, 0.33), (0.02, -0.09, -0.08), 0.05, 'canelaF'), ((0.27, 0.48, -0.56), (0.02, -0.08, -0.12), 0.07, 'pernaT'), ((0.26, 0.28, -0.6), (0.01, -0.07, -0.08), 0.05, 'canelaT')): m.cone((p[0] * s, p[1], p[2]), ((p[0] + d[0]) * s, p[1] + d[1], p[2] + d[2]), r, 0.01, b + e, 0.05)
    m.stain('pele', 'BarkDark', ragged(lambda p: 0.58 - p[:, 1], 9, 0.25, 0.08))
    m.stain('pele', 'CharFurDark', ragged(inside(brush((0, 1.24, 0.22), (0.24, 0.17, 0.36)), stroke((0, 1.18, 0.0), (0, 1.14, -0.5), 0.11, 0.08)), 7, 0.22, 0.05))
    m.stain('pele', 'RootDark', ragged(any_of(lambda p: 0.44 - p[:, 1], inside(brush((0, 0.5, -0.05), (0.26, 0.16, 0.6)))), 6, 0.2, 0.06))
    skin = m.mesh(3200)
    skin.join(cara(f, m, Place((0, 1.02, 0.9), euler(7), 1.12), c))
    garras(skin, 'Bone', 0.085, 0.045)
    f.part('Corpo', skin)
    movimentos(f, c)
    return f


def polar():
    f = Bicho('urso_polar')
    esqueleto(f, dict(pescoco=(0, 0.98, 0.6), cabeca=(0, 1.03, 1.12)))
    c = dict(base='CharLace', cara='CharLace', sombra='WinterShade', ouvido='WinterShade', boca='CharMouth', labio='Soot', queixo='BirchBark', nariz='EyeBlack', iris='RootDark', palpebra='Soot', focinho=0.36, largo=0.9, testa=-0.012, orelha=0.043, pelo=0.06, claro=0.1, malha=1900, anda=1.4, corre=8.2, cabecaBaixa=4, come=33, comeCabeca=-2, deita=16, fareja=-24, nada=True)
    m = Barro(0.0195, 0.055, 0.035, 0.07, 90)
    m.on('pele', 'CharLace')
    m.ball((0, 0.88, 0.3), (0.31, 0.35, 0.4), 'peito', 0.12)
    m.ball((0, 0.86, -0.1), (0.35, 0.36, 0.46), 'corpo', 0.16)
    m.ball((0, 0.92, -0.46), (0.35, 0.37, 0.39), 'quadril', 0.14)
    m.chain([(0, 0.96, 0.48), (0, 0.98, 0.82), (0, 1.01, 1.13)], [0.265, 0.19, 0.145], 'pescoco', 0.14)
    m.cone((0, 1.0, -0.8), (0, 0.92, -0.92), 0.07, 0.04, 'cauda1', 0.05)
    patas(m, 1.16)
    mechas(m, 20, 13, (-0.7, 0.5, 0.88), (30, 110), 0.055, long=2.2)
    mechas(m, 18, 15, (-0.55, 0.5, 0.8), (130, 180), 0.06, (0, -0.8, -0.7), 2.1)
    mechas(m, 9, 18, (0.55, 1.0, 0.98, 1.0), (60, 180), 0.05, (0, -0.6, -0.9), 2.2)
    for s, e in lados:
        for p, d, r, b in (((0.3, 0.5, 0.28), (0.03, -0.1, -0.1), 0.065, 'canelaF'), ((0.3, 0.32, 0.33), (0.02, -0.1, -0.08), 0.055, 'canelaF'), ((0.27, 0.48, -0.56), (0.02, -0.09, -0.12), 0.075, 'pernaT'), ((0.26, 0.28, -0.6), (0.01, -0.09, -0.08), 0.055, 'canelaT')): m.cone((p[0] * s, p[1], p[2]), ((p[0] + d[0]) * s, p[1] + d[1], p[2] + d[2]), r, 0.01, b + e, 0.05)
    m.stain('pele', 'BirchBark', ragged(any_of(lambda p: 0.3 - p[:, 1], inside(brush((0, 0.47, -0.05), (0.27, 0.13, 0.62)), brush((0, 0.8, -0.92), (0.2, 0.25, 0.14)))), 6, 0.2, 0.06))
    skin = m.mesh(3200)
    skin.join(cara(f, m, Place((0, 1.03, 1.12), euler(8), 1.06), c))
    garras(skin, 'Soot', 0.055, 0.035, 1.16)
    f.part('Corpo', skin)
    movimentos(f, c)
    return cresce(f, 1.1)


if __name__ == '__main__':
    for name, make in (('pardo', pardo), ('polar', polar)):
        if any(a in sys.argv for a in ('pardo', 'polar')) and name not in sys.argv: continue
        faz(make(), spots=0.52)
