from FAUNA_neve import *


def ossos(f, tabela):
    f.root = 'corpo'
    for name, pivot, parent in tabela: f.bone(name, pivot, parent, name.endswith('E'))


def pernas(f, xF, zF, xT, zT, poloF=None, poloT=None):
    for s, e in lados:
        f.leg('F' + e, 'pernaF' + e, 'canelaF' + e, 'pataF' + e, (s * xF, 0, zF), poloF)
        f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * xT, 0, zT), poloT)


def basico(f, c):
    h, pes, cab = c['h'], c['pescoco'], c.get('cabeca', 0)
    rabo = lambda x, y=0.0: {n: (x, y, 0) for n in ('cauda1', 'cauda2') if n in f.bones}
    base = dict(pescoco=(pes, 0, 0), cabeca=(cab, 0, 0))

    def parado(t):
        b, s = onda(t, 2), onda(t)
        twitch = max(0.0, onda(t, 1, 0.1)) ** 8 * onda(t, 12)
        return Pose((0.01 * h * s, (-0.012 + 0.006 * b) * h, 0), dict(corpo=(0.4 * b, 0, 0.8 * s), peito=(-1.0 * b, 0, 0), pescoco=(pes + 1.5 * b, 9 * s, 0), cabeca=(cab - 1.5 * b, 14 * onda(t, 1, 0.07), 3 * s), mandibula=(0.5, 0, 0), orelhaE=(0, 26 * twitch, 0), orelhaD=(0, -9 * onda(t, 2, 0.3), 0), **rabo(2 * b, 9 * onda(t, 2))))

    def andar(t):
        a, bob = onda(t, 1, 0.05), onda(t, 2, 0.08)
        return Pose((0.02 * a * h, (-0.04 + 0.014 * bob) * h, 0), dict(corpo=(0.8 * bob, 0, 2.4 * a), peito=(1.2 * bob, 3 * a, -2 * a), quadril=(-1.2 * bob, -4 * a, 2 * a), pescoco=(pes + 5 + 4 * bob, -2 * a, 0), cabeca=(cab - 3 - 3 * bob, 0, 0), orelhaE=(4 * bob, 0, 0), orelhaD=(4 * bob, 0, 0), **rabo(3 * bob, 8 * a)))

    def correr(t):
        g, q = onda(t, 1, 0.12), onda(t, 1, -0.13)
        flex = c.get('flexao', 1.0)
        return Pose((0, (-0.05 + 0.08 * onda(t, 1, 0.36)) * h, 0), dict(corpo=(5 * g, 0, 0), peito=(-7 * q * flex, 0, 0), quadril=(15 * q * flex, 0, 0), pescoco=(pes + c.get('corrida', 16) - 7 * g, 0, 0), cabeca=(cab - c.get('corrida', 16) * 0.8 + 5 * g, 0, 0), mandibula=(5, 0, 0), orelhaE=(-26, 0, 0), orelhaD=(-26, 0, 0), **rabo(c.get('raboCorre', 0) + 9 * g)))

    def comer(t):
        b, s = onda(t, 7), onda(t)
        return Pose((0, -c['baixa'], 0.02 * h), dict(corpo=(c.get('inclina', 5), 0, 0), peito=(c.get('inclina', 5) * 1.6, 0, 0), quadril=(-c.get('inclina', 5), 0, 0), pescoco=(c['come'] + 2 * onda(t, 2), 7 * s, 0), cabeca=(c['comeCabeca'] - 2 * onda(t, 2), 4 * s, 0), mandibula=(4 + 5 * b, 0, 0), orelhaE=(0, 14 * max(0, s) ** 4 * onda(t, 9), 0), orelhaD=(0, -8 * s, 0), **rabo(0, 6 * onda(t, 3))), dict(FE=(-0.03 * h, 0, 0.14 * h), FD=(0.03 * h, 0, -0.03 * h)))

    def descansar(t):
        b, s = onda(t, 2), onda(t)
        return Pose((0, -c['deita'] + 0.006 * b * h, 0), dict(corpo=(0.5 * b, 0, 2), peito=(-1.0 * b, 0, 0), pescoco=(pes + c.get('sono', 4) + 2 * b, 12 + 4 * s, 0), cabeca=(cab - b, 8 * onda(t, 1, 0.1), 3 * s), mandibula=(1.5 + 2 * onda(t, 5), 0, 0), orelhaE=(0, 8 * s, 0), orelhaD=(0, 20 * max(0.0, onda(t, 1, 0.3)) ** 8 * onda(t, 12), 0), **rabo(-4, 14)), c['dobra'])

    f.volta('parado', 4.8, parado, 40)
    f.ritmo('andar', c['anda'], c['passo'], c.get('faseAnda', dict(TE=0.0, FE=0.24, TD=0.5, FD=0.74)), 0.62, c['ergue'], c['vira'], andar, 28)
    f.ritmo('correr', c['corre'], c['salto'], dict(TE=0.0, TD=0.1, FE=0.42, FD=0.53), 0.24, {k: v * 1.9 for k, v in c['ergue'].items()}, {k: v * 1.25 for k, v in c['vira'].items()}, correr, 26)
    f.volta('comer', 4.4, comer, 56)
    f.volta('descansar', 5.6, descansar, 44)
    calma = Pose((0, -0.012 * h, 0), {**base, **rabo(0)})
    alta = {**base, 'pescoco': (pes - c.get('alto', 12), 0, 0), 'cabeca': (cab + c.get('alto', 12) * 0.6, 0, 0), 'orelhaE': (8, 0, 0), 'orelhaD': (8, 0, 0), **rabo(8)}
    vigia = lambda y: Pose((0, 0.0, -0.01 * h), {**alta, 'pescoco': (alta['pescoco'][0], y * 0.5, 0), 'cabeca': (alta['cabeca'][0], y, 0)})
    f.cena('alerta', [(0, calma), (0.22, vigia(0), quick), (0.9, vigia(0)), (1.15, vigia(34), quick), (1.8, vigia(34)), (2.1, vigia(-34), quick), (2.7, vigia(-34)), (3.2, calma)], 52)
    cede = Pose((0, -c['deita'] * 0.55, 0.02 * h), {**base, 'corpo': (5, 0, -6), 'pescoco': (pes + 6, -8, 0), 'mandibula': (14, 0, 0)}, dict(FE=(-0.07 * h, 0, 0.14 * h), FD=(0.08 * h, 0, 0.1 * h), TE=(-0.04 * h, 0, 0.05 * h), TD=(0.05 * h, 0, 0.05 * h)))
    chao = dict(peito=(3, 3, 0), quadril=(-3, -3, 0), pescoco=(pes + 14, 4, 0), cabeca=(cab, 0, c.get('caiCabeca', 6)), mandibula=(8, 0, 0), orelhaE=(8, 0, 0), pernaFE=(-16, 0, 3), canelaFE=(18, 0, 0), pernaFD=(-30, 0, -10), canelaFD=(30, 0, 0), pernaTE=(8, 0, 3), canelaTE=(-14, 0, 0), pernaTD=(20, 0, -9), canelaTD=(-26, 0, 0), **rabo(0))
    queda = deitado(f, 1, c['lado'], chao)
    f.cena('morrer', [(0, calma), (0.35, cede, quick), (0.6, cede), (1.05, queda, heavy), (1.18, deitado(f, 1, c['lado'] * 1.14, {**chao, 'pescoco': (pes + 6, 2, 0)}, (0, 0, -5))), (1.36, queda), (2.0, queda)], 40)
    return calma


def rena(nome='rena', macho=True):
    f = Bicho(nome)
    ossos(f, [('corpo', (0, 1.0, -0.05), None), ('quadril', (0, 1.02, -0.38), 'corpo'), ('peito', (0, 1.02, 0.26), 'corpo'), ('pescoco', (0, 1.08, 0.46), 'peito'), ('cabeca', (0, 1.42, 0.82), 'pescoco'), ('mandibula', (0, 1.38, 0.86), 'cabeca'), ('orelhaE', (-0.085, 1.5, 0.78), 'cabeca'), ('galhada', (0, 1.52, 0.8), 'cabeca'), ('cauda1', (0, 1.1, -0.72), 'quadril'),
        ('pernaFE', (-0.15, 0.94, 0.34), 'peito'), ('canelaFE', (-0.155, 0.52, 0.37), 'pernaFE'), ('pataFE', (-0.155, 0.13, 0.35), 'canelaFE'), ('pernaTE', (-0.14, 0.98, -0.44), 'quadril'), ('canelaTE', (-0.15, 0.52, -0.62), 'pernaTE'), ('pataTE', (-0.15, 0.13, -0.54), 'canelaTE')])
    pernas(f, 0.155, 0.39, 0.15, -0.5)
    m = Barro(0.0165, 0.05, 0.03, 0.17, 110)
    m.on('pele', 'DeadWood')
    m.ball((0, 1.02, 0.24), (0.225, 0.285, 0.3), 'peito', 0.1)
    m.ball((0, 1.16, 0.26), (0.12, 0.17, 0.24), 'peito', 0.1)
    m.ball((0, 0.99, -0.1), (0.245, 0.265, 0.36), 'corpo', 0.12)
    m.ball((0, 1.04, -0.42), (0.215, 0.25, 0.3), 'quadril', 0.12)
    m.cone((0, 1.14, -0.68), (0, 1.03, -0.79), 0.065, 0.03, 'cauda1', 0.03)
    m.chain([(0, 1.1, 0.42), (0, 1.24, 0.62), (0, 1.38, 0.8)], [0.215, 0.155, 0.11], 'pescoco', 0.1)
    for p, d, r in (((0, 1.2, 0.72), (0, -0.2, 0.03), 0.1), ((0.05, 1.1, 0.64), (0.02, -0.24, 0.02), 0.11), ((-0.05, 1.07, 0.62), (-0.02, -0.25, 0.0), 0.11), ((0, 1.0, 0.56), (0, -0.25, -0.03), 0.12), ((0, 1.27, 0.8), (0, -0.14, 0.03), 0.075)): m.cone(p, vec(*p) + d, r, 0.02, 'pescoco' if p[2] > 0.6 else 'peito', 0.07)
    for s, e in lados:
        m.cone((s * 0.13, 1.0, 0.32), (s * 0.155, 0.72, 0.35), 0.13, 0.078, 'pernaF' + e, 0.08)
        m.cone((s * 0.155, 0.72, 0.35), (s * 0.155, 0.52, 0.37), 0.07, 0.05, 'pernaF' + e, 0.03)
        m.cone((s * 0.155, 0.52, 0.37), (s * 0.155, 0.16, 0.345), 0.046, 0.036, 'canelaF' + e, 0.02)
        m.ball((s * 0.13, 0.9, -0.42), (0.12, 0.24, 0.2), 'pernaT' + e, 0.08)
        m.cone((s * 0.14, 0.78, -0.42), (s * 0.15, 0.53, -0.6), 0.115, 0.052, 'pernaT' + e, 0.05)
        m.cone((s * 0.15, 0.54, -0.62), (s * 0.15, 0.16, -0.545), 0.05, 0.037, 'canelaT' + e, 0.02)
        for z, b in ((0.35, 'pataF'), (-0.54, 'pataT')):
            m.cone((s * 0.152, 0.16, z), (s * 0.152, 0.075, z + 0.035), 0.041, 0.047, b + e, 0.02)
            m.cone((s * 0.152, 0.1, z - 0.03), (s * 0.152, 0.065, z - 0.055), 0.02, 0.014, b + e, 0.012)
    mechas(m, 12, 4, (-0.5, 0.4, 0.95), (120, 175), 0.05, (0, -0.8, -0.7), 1.8)
    m.stain('pele', 'CharFur', ragged(any_of(inside(brush((0, 1.08, 0.66), (0.24, 0.34, 0.27), euler(-38))), inside(brush((0, 0.74, -0.06), (0.2, 0.1, 0.5))), inside(brush((0, 1.0, -0.8), (0.17, 0.24, 0.13)))), 3, 0.16, 0.035))
    m.stain('pele', 'AshBark', ragged(any_of(both_of(lambda p: 0.66 - p[:, 1], lambda p: p[:, 1] - 0.2)), 5, 0.14, 0.03))
    m.stain('pele', 'CharFurDark', ragged(inside(stroke((0, 1.34, 0.25), (0, 1.3, -0.55), 0.1, 0.09)), 8, 0.2, 0.04))
    m.stain('pele', 'CharFur', both_of(lambda p: 0.2 - p[:, 1], lambda p: p[:, 1] - 0.105))
    skin = m.mesh(2900)
    for s, e in lados:
        for z, b in ((0.39, 'pataF'), (-0.5, 'pataT')):
            for q in (-1, 1): skin.tube([(s * 0.152 + q * 0.026, 0.1, z - 0.005), (s * 0.152 + q * 0.03, 0.05, z + 0.01), (s * 0.152 + q * 0.031, 0.0, z + 0.022)], [0.031, 0.037, 0.041], 'Soot', b + e, 7, 50, 1.25, (1, 0, 0))

    b = 'cabeca'
    P = Place((0, 1.42, 0.82), euler(24), 1.0)
    k = Barro(0.0095, 0.03, 0.008, 0.14, 190, 1.8)
    k.on('pele', 'DeadWood')
    P.cone(k, (0, -0.01, -0.01), (0, -0.11, -0.07), 0.092, 0.08, 'pescoco', 0.05)
    P.ball(k, (0, 0.015, 0.03), (0.088, 0.1, 0.12), b, 0.04)
    P.cone(k, (0, -0.005, 0.09), (0, -0.022, 0.3), 0.078, 0.055, b, 0.05)
    P.ball(k, (0, -0.02, 0.325), (0.058, 0.054, 0.05), b, 0.03)
    P.cone(k, (0.04, 0.06, 0.1), (0.072, 0.045, 0.06), 0.028, 0.03, b, 0.025, both=True)
    P.ball(k, (0.055, -0.045, 0.06), (0.045, 0.06, 0.08), b, 0.03, both=True)
    for s, e in lados:
        m0, m1 = P.p(s * 0.075, 0.06, -0.035), P.p(s * 0.215, 0.085, -0.085)
        k.cone(m0, mix(m0, m1, 0.55), 0.024, 0.041, 'orelha' + e, 0.015)
        k.cone(mix(m0, m1, 0.55), m1, 0.04, 0.008, 'orelha' + e, 0.01)
        k.ball(mix(m0, m1, 0.58) + P.d(0, 0, 0.034), (0.046, 0.021, 0.024), 'orelha' + e, 0.008, P.r @ euler(0, s * 18, s * 8), cut=True)
        k.stain('pele', 'CharFur', inside(brush(mix(m0, m1, 0.58) + P.d(0, 0, 0.026), (0.055, 0.03, 0.026), P.r @ euler(0, s * 18, s * 8))))
    P.box(k, (0, -0.1, 0.25), (0.08, 0.028, 0.13), b, 0.01, euler(4), 0.01, cut=True)
    k.stain('pele', 'AshBark', ragged(inside(P.stroke((0, 0.05, 0.1), (0, -0.01, 0.36), 0.05, 0.085)), 4, 0.08, 0.01))
    k.stain('pele', 'CharFur', ragged(any_of(inside(P.brush((0, -0.025, 0.37), (0.075, 0.07, 0.035))), inside(P.brush((0, -0.1, 0.02), (0.11, 0.055, 0.12)))), 4, 0.05, 0.008))
    orbita(k, (0.03, 0.03, 0.06), (0.9, 0.1, 0.42), 0.021, 'RootDark', P)
    k.stain('pele', 'Black', any_of(*[inside(P.brush((s * 0.03, -0.006, 0.368), (0.012, 0.016, 0.02))) for s in (1, -1)]))
    k.emenda(m, P, -0.03, 0.035, 0.04)
    head = k.mesh(1000, fine=6)
    j = Barro(0.009, 0.03)
    j.on('pele', 'CharFur')
    P.cone(j, (0.04, -0.075, 0.07), (0.016, -0.078, 0.31), 0.03, 0.026, 'mandibula', 0.03, both=True)
    P.ball(j, (0, -0.076, 0.31), (0.038, 0.026, 0.038), 'mandibula', 0.02)
    j.stain('pele', 'CharMouth', inside(P.brush((0, -0.05, 0.22), (0.03, 0.015, 0.1))))
    head.join(j.mesh(180, fine=8))
    olhos(head, k, (0.03, 0.03, 0.06), (0.9, 0.1, 0.42), 0.02, 'EyeBlack', 'RootDark', sink=0.45, opened=0.34, tilt=-10, pitch=14, ahead=0.15, place=P, rings=5)
    if macho:
        horn = Pile()
        for s, e in lados:
            to = lambda q: vec(q[0] * s, q[1], q[2])
            beam = [(0.045, 1.5, 0.77), (0.1, 1.64, 0.67), (0.2, 1.84, 0.58), (0.29, 2.04, 0.6), (0.31, 2.2, 0.71), (0.26, 2.32, 0.84)]
            horn.tube([to(q) for q in beam], [0.034, 0.031, 0.028, 0.025, 0.021, 0.007], 'CharFurDark', 'galhada', 7, 70)
            horn.sphere(to((0.045, 1.495, 0.77)), (0.035, 0.02, 0.035), 'DeadWood', 'galhada', None, 4, 8)
            ramos = [([(0.06, 1.53, 0.76), (0.07, 1.57, 0.92), (0.045, 1.64, 1.04)], [0.018, 0.02, 0.014]), ([(0.05, 1.63, 1.02), (0.05, 1.72, 1.08)], [0.014, 0.004]), ([(0.05, 1.62, 1.02), (0.02, 1.64, 1.13)], [0.014, 0.004]), ([(0.06, 1.58, 0.95), (0.09, 1.56, 1.06)], [0.012, 0.004]),
                ([(0.12, 1.68, 0.655), (0.17, 1.73, 0.8), (0.17, 1.84, 0.9)], [0.019, 0.017, 0.012]), ([(0.17, 1.82, 0.885), (0.2, 1.93, 0.92)], [0.012, 0.004]), ([(0.17, 1.81, 0.88), (0.15, 1.85, 1.0)], [0.012, 0.004]), ([(0.27, 1.98, 0.59), (0.31, 2.03, 0.48), (0.3, 2.11, 0.41)], [0.015, 0.012, 0.004]),
                ([(0.31, 2.14, 0.67), (0.34, 2.28, 0.66), (0.33, 2.37, 0.69)], [0.015, 0.011, 0.004]), ([(0.3, 2.22, 0.74), (0.32, 2.36, 0.78)], [0.014, 0.004]), ([(0.28, 2.28, 0.8), (0.25, 2.41, 0.84)], [0.011, 0.004])]
            for path, radii in ramos: horn.tube([to(q) for q in path], [r * 1.3 for r in radii], 'CharFurDark' if len(path) > 2 else 'Bone', 'galhada', 6, 70)
        head.join(horn)
    skin.join(head)
    f.part('Corpo', skin)
    calma = basico(f, dict(h=1.0, pescoco=6, cabeca=-4, anda=1.5, passo=1.5, corre=10.0, salto=3.7, ergue={'F': 0.15, 'T': 0.13}, vira={'F': 52, 'T': 46}, baixa=0.06, come=74, comeCabeca=-18, deita=0.6, dobra=dict(FE=(0, 0.02, -0.16), FD=(0, 0.02, -0.02), TE=(-0.08, 0.02, 0.34), TD=(0.1, 0.02, 0.3)), lado=0.2, caiCabeca=-24 if macho else 4, corrida=16))
    funga = dict(pescoco=(58, 0, 0), cabeca=(-14, 0, 0), corpo=(4, 0, 2), peito=(6, 0, 0), quadril=(-4, 0, 0))
    cava = lambda y, z, p: Pose((-0.02, -0.05, -0.03), funga, dict(FE=(-0.04, 0, 0.04), FD=(0, y, z)), pitch=dict(FD=p))
    f.cena('cavar', [(0, calma), (0.5, cava(0, 0, 0)), (0.7, cava(0.3, 0.3, 20), quick), (0.85, cava(0.0, 0.26, 0), heavy), (1.02, cava(0.03, -0.2, 40)), (1.25, cava(0.3, 0.3, 20), quick), (1.4, cava(0.0, 0.26, 0), heavy), (1.57, cava(0.03, -0.2, 40)), (1.8, cava(0.3, 0.3, 20), quick), (1.95, cava(0.0, 0.26, 0), heavy), (2.12, cava(0.03, -0.2, 40)), (2.5, Pose((0, -0.06, 0), {**funga, 'pescoco': (76, 0, 0)}, dict(FE=(-0.04, 0, 0.1)))), (3.3, Pose((0, -0.06, 0), {**funga, 'pescoco': (74, 8, 0), 'mandibula': (8, 0, 0)}, dict(FE=(-0.04, 0, 0.1)))), (4.0, calma)], 84)
    return f if macho else cresce(f, 0.88)


def raposa():
    f = Bicho('raposa_artica')
    ossos(f, [('corpo', (0, 0.3, -0.02), None), ('quadril', (0, 0.3, -0.15), 'corpo'), ('peito', (0, 0.31, 0.1), 'corpo'), ('pescoco', (0, 0.34, 0.18), 'peito'), ('cabeca', (0, 0.41, 0.28), 'pescoco'), ('mandibula', (0, 0.385, 0.3), 'cabeca'), ('orelhaE', (-0.045, 0.465, 0.265), 'cabeca'), ('cauda1', (0, 0.32, -0.25), 'quadril'), ('cauda2', (0, 0.29, -0.42), 'cauda1'),
        ('pernaFE', (-0.055, 0.28, 0.14), 'peito'), ('canelaFE', (-0.06, 0.155, 0.12), 'pernaFE'), ('pataFE', (-0.06, 0.04, 0.14), 'canelaFE'), ('pernaTE', (-0.055, 0.28, -0.17), 'quadril'), ('canelaTE', (-0.062, 0.135, -0.245), 'pernaTE'), ('pataTE', (-0.062, 0.035, -0.2), 'canelaTE')])
    pernas(f, 0.06, 0.16, 0.062, -0.175)
    m = Barro(0.0066, 0.02, 0.014, 0.07, 260)
    m.on('pele', 'Snow')
    m.ball((0, 0.305, 0.1), (0.1, 0.11, 0.13), 'peito', 0.04)
    m.ball((0, 0.3, -0.03), (0.098, 0.1, 0.15), 'corpo', 0.05)
    m.ball((0, 0.305, -0.16), (0.098, 0.105, 0.115), 'quadril', 0.05)
    m.chain([(0, 0.325, 0.16), (0, 0.365, 0.22), (0, 0.4, 0.27)], [0.1, 0.085, 0.066], 'pescoco', 0.04)
    for s, e in lados:
        m.cone((s * 0.05, 0.29, 0.13), (s * 0.06, 0.155, 0.12), 0.05, 0.029, 'pernaF' + e, 0.03)
        m.cone((s * 0.06, 0.155, 0.12), (s * 0.06, 0.045, 0.135), 0.027, 0.023, 'canelaF' + e, 0.015)
        m.ball((s * 0.06, 0.024, 0.155), (0.028, 0.024, 0.038), 'pataF' + e, 0.014)
        m.ball((s * 0.052, 0.255, -0.15), (0.05, 0.085, 0.075), 'pernaT' + e, 0.03)
        m.cone((s * 0.056, 0.22, -0.15), (s * 0.062, 0.14, -0.235), 0.05, 0.026, 'pernaT' + e, 0.02)
        m.cone((s * 0.062, 0.137, -0.243), (s * 0.062, 0.045, -0.205), 0.025, 0.021, 'canelaT' + e, 0.012)
        m.ball((s * 0.062, 0.022, -0.178), (0.027, 0.022, 0.038), 'pataT' + e, 0.014)
        m.box((s * 0.06, -0.05, 0), (0.1, 0.05, 0.5), 'pataF' + e, 0.004, None, 0.0, cut=True)
    m.chain([(0, 0.32, -0.24), (0, 0.31, -0.32), (0, 0.295, -0.41)], [0.045, 0.072, 0.086], 'cauda1', 0.03)
    m.chain([(0, 0.295, -0.41), (0, 0.275, -0.52), (0, 0.27, -0.64)], [0.086, 0.076, 0.016], 'cauda2', 0.03)
    for p, d, r, b in (((0, 0.3, 0.23), (0, -0.1, 0.01), 0.055, 'pescoco'), ((0.04, 0.27, 0.2), (0.01, -0.085, 0.0), 0.05, 'peito'), ((-0.04, 0.27, 0.2), (-0.01, -0.085, 0.0), 0.05, 'peito'), ((0.03, 0.36, -0.44), (0.05, 0.03, -0.1), 0.045, 'cauda2'), ((-0.04, 0.27, -0.46), (-0.04, -0.03, -0.09), 0.045, 'cauda2'), ((0.02, 0.22, -0.4), (0.01, -0.04, -0.09), 0.04, 'cauda1')): m.cone(p, vec(*p) + d, r, 0.006, b, 0.025)
    mechas(m, 10, 4, (-0.16, 0.16, 0.29), (120, 178), 0.024, (0, -0.8, -0.7), 1.9, k=0.02, tip=0.004)
    m.stain('pele', 'SnowMid', ragged(any_of(lambda p: 0.1 - p[:, 1], inside(brush((0, 0.2, 0.0), (0.08, 0.04, 0.2)))), 3, 0.08, 0.015))
    m.stain('pele', 'SnowShadow', ragged(inside(stroke((0, 0.27, -0.6), (0, 0.27, -0.68), 0.04, 0.04)), 3, 0.06, 0.01))
    skin = m.mesh(2700, fine=8)
    for s, e in lados:
        for z, b in ((0.186, 'pataF'), (-0.146, 'pataT')):
            for u in (-1, 0, 1): skin.spike((s * 0.061 + u * 0.014, 0.017, z), (s * 0.061 + u * 0.016, 0.006, z + 0.018), 0.0055, 'Soot', b + e, 4, steps=1)
    b = 'cabeca'
    P = Place((0, 0.41, 0.28), euler(6), 1.0)
    k = Barro(0.0052, 0.016, 0.0035, 0.06, 420, 1.8)
    k.on('pele', 'Snow')
    P.cone(k, (0, 0, -0.01), (0, -0.03, -0.055), 0.064, 0.048, 'pescoco', 0.02)
    P.ball(k, (0, 0.01, 0.01), (0.067, 0.06, 0.066), b, 0.02)
    P.cone(k, (0, -0.004, 0.045), (0, -0.016, 0.12), 0.036, 0.0175, b, 0.03)
    for s in (1, -1):
        P.cone(k, (s * 0.045, -0.012, 0.012, 0.022), (s * 0.088, -0.045, -0.025), 0.036, 0.005, b, 0.02)
        P.cone(k, (s * 0.04, -0.03, 0.008), (s * 0.058, -0.078, -0.015), 0.034, 0.005, b, 0.02)
    for s, e in lados:
        q = vec(s * 0.041, 0.048, -0.008)
        P.cone(k, q, q + (s * 0.013, 0.062, -0.004), 0.029, 0.01, 'orelha' + e, 0.012)
        P.ball(k, q + (s * 0.011, 0.034, 0.026), (0.016, 0.034, 0.017), 'orelha' + e, 0.005, euler(-8, 0, s * -12), cut=True)
        k.stain('pele', 'BorealFurDark', inside(P.brush(q + (s * 0.01, 0.032, 0.022), (0.019, 0.037, 0.019), euler(-8, 0, s * -12))))
    P.box(k, (0, -0.046, 0.085), (0.04, 0.014, 0.05), b, 0.005, euler(6), 0.004, cut=True)
    orbita(k, (0.015, 0.01, 0.03), (0.55, 0.16, 0.8), 0.0125, 'BorealFurDark', P, (1.45, 1.1))
    k.stain('pele', 'SnowMid', ragged(inside(P.stroke((0, 0.03, 0.05), (0, 0.0, 0.11), 0.012, 0.012)), 3, 0.04, 0.003))
    k.emenda(m, P, -0.02, 0.02, 0.035)
    head = k.mesh(1250, fine=6)
    j = Barro(0.005, 0.015)
    j.on('pele', 'SnowMid')
    P.cone(j, (0.02, -0.034, 0.03), (0.005, -0.0355, 0.103), 0.015, 0.0105, 'mandibula', 0.012, both=True)
    j.stain('pele', 'CharMouth', inside(P.brush((0, -0.022, 0.07), (0.012, 0.007, 0.04))))
    head.join(j.mesh(150, fine=8))
    local = Pile()
    local.sphere((0, -0.01, 0.137), (0.0115, 0.009, 0.009), 'EyeBlack', b, euler(-15), 5, 8)
    local.sphere((0, -0.026, 0.07), (0.009, 0.004, 0.03), 'CharTongue', 'mandibula', None, 3, 6)
    P.put(head, local)
    olhos(head, k, (0.015, 0.01, 0.03), (0.55, 0.16, 0.8), 0.0125, 'Gold', 'Soot', sink=0.5, pupil=0.6, opened=0.32, tilt=-20, pitch=16, ahead=0.3, shine=0.28, place=P, rings=5)
    skin.join(head)
    f.part('Corpo', skin)
    h = 0.32
    calma = basico(f, dict(h=h, pescoco=2, cabeca=2, anda=1.5, passo=0.62, faseAnda=dict(TE=0.0, FD=0.04, TD=0.5, FE=0.54), corre=8.0, salto=1.75, ergue={'F': 0.05, 'T': 0.045}, vira={'F': 50, 'T': 44}, baixa=0.045, come=52, comeCabeca=6, inclina=9, deita=0.185, sono=18, dobra=dict(FE=(0, 0, 0.1), FD=(0, 0, 0.08), TE=(-0.03, 0, 0.1), TD=(0.03, 0, 0.1)), lado=0.1, flexao=1.35, corrida=14, raboCorre=10))

    def farejar(t):
        s = onda(t)
        return Pose((0, -0.03, 0.01), dict(corpo=(6, 0, 0), peito=(8, 0, 0), quadril=(-4, 0, 0), pescoco=(44, 16 * s, 0), cabeca=(-6 + 3 * onda(t, 10), 10 * onda(t, 1, 0.1), 0), cauda1=(-8, 8 * s, 0), orelhaE=(10, 0, 0), orelhaD=(10, 0, 0)), dict(FE=(0, 0, 0.03)))

    f.volta('farejar', 2.8, farejar, 44)
    ar = lambda y, z, tilt, **t: Pose((0, y, z), dict(dict(corpo=(tilt, 0, 0)), **t), limp=1.0)
    ouve = Pose((0, 0.0, -0.01), dict(pescoco=(-4, 0, 0), cabeca=(22, 0, 24), orelhaE=(10, 0, 0), orelhaD=(10, 0, 0), cauda1=(6, 0, 0)))
    ouve2 = Pose((0, 0.0, -0.01), dict(pescoco=(-4, 0, 0), cabeca=(24, 0, -24), orelhaE=(10, 0, 0), orelhaD=(10, 0, 0), cauda1=(6, 0, 0)))
    mola = Pose((0, -0.11, -0.05), dict(corpo=(-6, 0, 0), quadril=(-6, 0, 0), pescoco=(8, 0, 0), cabeca=(12, 0, 0), cauda1=(-10, 0, 0), orelhaE=(8, 0, 0), orelhaD=(8, 0, 0)))
    sobe = ar(0.3, 0.1, -52, pescoco=(20, 0, 0), cabeca=(26, 0, 0), pernaFE=(-30, 0, 0), pernaFD=(-36, 0, 0), canelaFE=(70, 0, 0), canelaFD=(74, 0, 0), pernaTE=(46, 0, 0), pernaTD=(50, 0, 0), canelaTE=(-20, 0, 0), canelaTD=(-20, 0, 0), cauda1=(-26, 0, 0), cauda2=(-14, 0, 0))
    topo = ar(0.62, 0.28, 12, peito=(12, 0, 0), quadril=(-22, 0, 0), pescoco=(30, 0, 0), cabeca=(24, 0, 0), pernaFE=(-20, 0, 0), pernaFD=(-16, 0, 0), canelaFE=(50, 0, 0), canelaFD=(50, 0, 0), pernaTE=(20, 0, 0), pernaTD=(26, 0, 0), canelaTE=(-44, 0, 0), canelaTD=(-44, 0, 0), cauda1=(10, 0, 0), cauda2=(12, 0, 0))
    desce = ar(0.42, 0.4, 72, pescoco=(-2, 0, 0), cabeca=(6, 0, 0), mandibula=(10, 0, 0), pernaFE=(-70, 0, 0), pernaFD=(-76, 0, 0), pernaTE=(26, 0, 0), pernaTD=(20, 0, 0), cauda1=(-12, 0, 0), cauda2=(10, 0, 0))
    enfia = lambda k, y=-0.08: ar(y, 0.4, 76, pescoco=(-4, 0, 0), cabeca=(4, 0, 0), pernaFE=(-52, 0, 0), pernaFD=(-56, 0, 0), pernaTE=(24 + 34 * k, 0, 0), pernaTD=(24 - 34 * k, 0, 0), canelaTE=(-30 * k, 0, 0), canelaTD=(30 * k, 0, 0), cauda1=(-10, 22 * k, 0), cauda2=(-8, 18 * k, 0))
    sai = Pose((0, -0.02, 0.1), dict(corpo=(8, 0, 0), pescoco=(30, 0, 0), cabeca=(-6, 0, 0), mandibula=(8, 0, 0)), dict(FE=(0, 0, 0.1), FD=(0, 0, 0.12), TE=(0, 0, 0.1), TD=(0, 0, 0.08)))
    sacode = lambda k: Pose((0, -0.01, 0.02), dict(pescoco=(0, 0, 16 * k), cabeca=(0, 10 * k, 30 * k), peito=(0, 0, 8 * k), corpo=(0, 0, -6 * k), orelhaE=(0, 0, 24 * k), orelhaD=(0, 0, 24 * k), cauda1=(0, 20 * k, 0)))
    f.cena('mergulhar', [(0, calma), (0.35, ouve, quick), (0.75, ouve), (0.95, ouve2, quick), (1.35, ouve2), (1.7, mola), (1.85, mola), (2.05, sobe, quick), (2.3, topo, quick), (2.52, desce, heavy), (2.6, enfia(0), lambda t: t), (2.8, enfia(0.8)), (3.0, enfia(-0.8)), (3.2, enfia(0.8)), (3.4, enfia(-0.6)), (3.6, enfia(0, -0.05)), (4.0, sai), (4.3, sacode(0)), (4.4, sacode(1)), (4.52, sacode(-1)), (4.64, sacode(1)), (4.76, sacode(-1)), (4.9, sacode(0)), (5.3, calma)], 130)
    return f


def lebre():
    f = Bicho('lebre_artica')
    ossos(f, [('corpo', (0, 0.17, -0.03), None), ('quadril', (0, 0.16, -0.09), 'corpo'), ('peito', (0, 0.19, 0.06), 'corpo'), ('pescoco', (0, 0.22, 0.1), 'peito'), ('cabeca', (0, 0.275, 0.14), 'pescoco'), ('mandibula', (0, 0.26, 0.15), 'cabeca'), ('orelhaE', (-0.02, 0.315, 0.125), 'cabeca'), ('cauda1', (0, 0.14, -0.19), 'quadril'),
        ('pernaFE', (-0.036, 0.17, 0.09), 'peito'), ('canelaFE', (-0.038, 0.1, 0.07), 'pernaFE'), ('pataFE', (-0.038, 0.025, 0.09), 'canelaFE'), ('pernaTE', (-0.052, 0.155, -0.1), 'quadril'), ('canelaTE', (-0.066, 0.095, -0.02), 'pernaTE'), ('pataTE', (-0.066, 0.03, -0.13), 'canelaTE')])
    pernas(f, 0.038, 0.1, 0.066, -0.06)
    m = Barro(0.0046, 0.014, 0.01, 0.06, 330)
    m.on('pele', 'White')
    m.ball((0, 0.185, 0.05), (0.064, 0.075, 0.085), 'peito', 0.03)
    m.ball((0, 0.17, -0.03), (0.073, 0.082, 0.105), 'corpo', 0.035)
    m.ball((0, 0.155, -0.11), (0.08, 0.09, 0.09), 'quadril', 0.035)
    m.chain([(0, 0.21, 0.09), (0, 0.245, 0.12), (0, 0.27, 0.14)], [0.06, 0.05, 0.042], 'pescoco', 0.025)
    m.ball((0, 0.15, -0.205), (0.034, 0.036, 0.032), 'cauda1', 0.01)
    for s, e in lados:
        m.cone((s * 0.034, 0.17, 0.085), (s * 0.038, 0.1, 0.072), 0.032, 0.02, 'pernaF' + e, 0.018)
        m.cone((s * 0.038, 0.1, 0.072), (s * 0.038, 0.03, 0.088), 0.019, 0.015, 'canelaF' + e, 0.01)
        m.ball((s * 0.038, 0.0145, 0.1), (0.017, 0.0145, 0.026), 'pataF' + e, 0.008)
        m.ball((s * 0.058, 0.125, -0.085), (0.036, 0.062, 0.068), 'pernaT' + e, 0.018)
        m.cone((s * 0.066, 0.09, -0.035), (s * 0.066, 0.032, -0.125), 0.028, 0.018, 'canelaT' + e, 0.012)
        m.cone((s * 0.066, 0.02, -0.13), (s * 0.068, 0.017, 0.005), 0.018, 0.021, 'pataT' + e, 0.01)
        m.box((s * 0.06, -0.03, 0), (0.1, 0.03, 0.4), 'pataT' + e, 0.003, None, 0.0, cut=True)
    for p, d, r, b in (((0, 0.2, 0.13), (0, -0.055, 0.015), 0.036, 'peito'), ((0.025, 0.18, 0.115), (0.01, -0.05, 0.012), 0.032, 'peito'), ((-0.025, 0.18, 0.115), (-0.01, -0.05, 0.012), 0.032, 'peito')): m.cone(p, vec(*p) + d, r, 0.004, b, 0.015)
    m.stain('pele', 'SnowMid', ragged(any_of(inside(stroke((0, 0.27, 0.0), (0, 0.25, -0.14), 0.03, 0.03)), lambda p: 0.028 - p[:, 1]), 3, 0.05, 0.008))
    skin = m.mesh(2000, fine=8)
    b = 'cabeca'
    P = Place((0, 0.275, 0.14), euler(8), 1.0)
    k = Barro(0.0037, 0.011, 0.0026, 0.05, 520, 1.7)
    k.on('pele', 'White')
    P.cone(k, (0, 0, -0.005), (0, -0.025, -0.03), 0.04, 0.03, 'pescoco', 0.014)
    P.ball(k, (0, 0.006, 0.01), (0.04, 0.041, 0.046), b, 0.014)
    P.cone(k, (0, -0.004, 0.035), (0, -0.011, 0.066), 0.03, 0.02, b, 0.018)
    P.ball(k, (0.0115, -0.016, 0.071), (0.0145, 0.0125, 0.014), b, 0.007, both=True)
    P.ball(k, (0.026, -0.012, 0.03), (0.02, 0.022, 0.024), b, 0.012, both=True)
    for s, e in lados:
        r = P.r @ euler(-10, 0, s * -11)
        q = P.p(s * 0.017, 0.036, -0.012)
        for t, wide in ((0.018, 0.0135), (0.05, 0.0195), (0.085, 0.0185), (0.118, 0.0115)): k.ball(q + r @ vec(0, t, 0), (wide, 0.026, 0.0095), 'orelha' + e, 0.01, r)
        for t in (0.035, 0.06, 0.085): k.ball(q + r @ vec(0, t, 0.0115), (0.0115, 0.024, 0.0075), 'orelha' + e, 0.006, r, cut=True)
        k.stain('pele', 'PlasterPink', inside(brush(q + r @ vec(0, 0.058, 0.009), (0.0125, 0.05, 0.007), r)))
        k.stain('pele', 'Soot', ragged(along(q, q + r @ vec(0, 0.15, 0), 0.72, 1.3), 3, 0.03, 0.002))
    orbita(k, (0.012, 0.008, 0.016), (0.93, 0.14, 0.34), 0.0105, 'SnowShadow', P, (1.35, 1.35))
    k.emenda(m, P, -0.012, 0.012, 0.022)
    head = k.mesh(1250, fine=5)
    j = Barro(0.0037, 0.01)
    j.on('pele', 'SnowMid')
    P.cone(j, (0.008, -0.027, 0.03), (0.003, -0.027, 0.063), 0.011, 0.009, 'mandibula', 0.008, both=True)
    head.join(j.mesh(90, fine=8))
    local = Pile()
    local.sphere((0, -0.004, 0.083), (0.0062, 0.0048, 0.0045), 'PlasterPink', b, euler(-20), 4, 7)
    for s in (-1, 1):
        local.block((s * 0.0024, -0.026, 0.0775), (0.0042, 0.009, 0.0025), 'CharTeeth', b, 0.0006)
        for q in range(3): local.spike((s * 0.018, -0.013 - 0.004 * q, 0.077), (s * 0.062, -0.01 - 0.014 * q, 0.07), 0.0011, 'SnowShadow', b, 3, (0, -0.003, 0), steps=1)
    P.put(head, local)
    olhos(head, k, (0.012, 0.008, 0.016), (0.93, 0.14, 0.34), 0.0105, 'RootDark', 'SnowShadow', sink=0.42, pupil=0.68, opened=0.26, pitch=8, ahead=0.12, shine=0.3, place=P, rings=5)
    skin.join(head)
    f.part('Corpo', skin)
    h = 0.17

    def parado(t):
        b, s = onda(t, 3), onda(t)
        gira = onda(t, 1, 0.2)
        return Pose((0, 0.0015 * b, 0), dict(corpo=(0.6 * b, 0, 0), pescoco=(-3, 10 * s, 0), cabeca=(3 + 1.6 * onda(t, 16) * max(0.0, s), 12 * onda(t, 1, 0.08), 0), orelhaE=(4, 34 * max(0.0, gira) ** 2, 3), orelhaD=(4 - 16 * max(0.0, -gira) ** 2, -30 * max(0.0, -gira) ** 2, -3), cauda1=(0, 5 * onda(t, 5), 0)))

    def pulo(alto, dobra):
        def pose(t):
            g, q = onda(t, 1, 0.08), onda(t, 1, -0.13)
            return Pose((0, alto * (0.5 + 0.5 * onda(t, 1, 0.37)) - 0.014, 0), dict(corpo=(dobra * 0.55 * g - 4, 0, 0), peito=(-dobra * 0.5 * q, 0, 0), quadril=(dobra * q, 0, 0), pescoco=(4 - dobra * 0.3 * g, 0, 0), cabeca=(-dobra * 0.25 * g, 0, 0), orelhaE=(-dobra * 1.6 - 10 * g, 0, 0), orelhaD=(-dobra * 1.6 - 10 * g, 0, 0), cauda1=(-10 * g, 0, 0)))
        return pose

    f.volta('parado', 4.6, parado, 60)
    fases = dict(TE=0.0, TD=0.02, FE=0.5, FD=0.58)
    f.ritmo('andar', 1.2, 0.52, fases, 0.42, {'F': 0.045, 'T': 0.05}, {'F': 50, 'T': 46}, pulo(0.035, 16), 24)
    f.ritmo('correr', 8.5, 2.3, dict(TE=0.0, TD=0.03, FE=0.44, FD=0.54), 0.11, {'F': 0.1, 'T': 0.11}, {'F': 70, 'T': 70}, pulo(0.15, 30), 26, {'F': 0.01, 'T': 0.02})

    def comer(t):
        b, s = onda(t, 12), onda(t)
        return Pose((0, -0.014, 0.012), dict(corpo=(12, 0, 0), peito=(14, 0, 0), pescoco=(36, 8 * s, 0), cabeca=(4 + b, 5 * s, 0), mandibula=(5 + 5 * b, 0, 0), orelhaE=(-14, 10 * s, 0), orelhaD=(-14, 10 * s, 0)), dict(FE=(0, 0, 0.012), FD=(0, 0, 0.012)))

    def descansar(t):
        b = onda(t, 3)
        return Pose((0, -0.052 + 0.002 * b, 0), dict(corpo=(2 + 0.8 * b, 0, 0), pescoco=(10 + b, 0, 0), cabeca=(-6, 4 * onda(t), 0), orelhaE=(-62, 0, 6), orelhaD=(-62 + 40 * max(0.0, onda(t, 1, 0.2)) ** 6, 0, -6)), dict(FE=(0, 0, 0.05), FD=(0, 0, 0.05), TE=(0, 0, 0.02), TD=(0, 0, 0.02)))

    f.volta('comer', 3.2, comer, 56)
    f.volta('descansar', 5.0, descansar, 40)
    calma = Pose((0, 0, 0), dict(pescoco=(-3, 0, 0), cabeca=(3, 0, 0), orelhaE=(4, 0, 3), orelhaD=(4, 0, -3)))
    ereta = lambda y: Pose((0, 0.045, -0.03), dict(corpo=(-52, 0, 0), peito=(-8, 0, 0), quadril=(18, 0, 0), pescoco=(32, y * 0.4, 0), cabeca=(26, y, 0), orelhaE=(8, 0, 2), orelhaD=(8, 0, -2)), dict(FE=(0.006, 0.17, -0.02), FD=(-0.006, 0.175, -0.02)), pitch=dict(FE=50, FD=50))
    f.cena('alerta', [(0, calma), (0.28, ereta(0), quick), (0.9, ereta(0)), (1.1, ereta(38), quick), (1.7, ereta(38)), (1.95, ereta(-38), quick), (2.6, ereta(-38)), (2.8, ereta(0)), (3.2, calma)], 64)
    f.clips.append(('levantar',) + f.clips[-1][1:])
    salta = Pose((0, 0.16, 0), dict(corpo=(-10, 0, 20), orelhaE=(-40, 0, 0), orelhaD=(-40, 0, 0), pernaTE=(40, 0, 0), pernaTD=(40, 0, 0)), limp=1.0)
    chao = dict(pescoco=(10, 0, 0), cabeca=(0, 0, 6), orelhaE=(-50, 0, 0), orelhaD=(-40, 0, 0), pernaFE=(-20, 0, 0), pernaFD=(-34, 0, -8), pernaTE=(20, 0, 0), pernaTD=(34, 0, -8), canelaTE=(-20, 0, 0), pataTE=(30, 0, 0), pataTD=(30, 0, 0))
    queda = deitado(f, 1, 0.072, chao)
    f.cena('morrer', [(0, calma), (0.16, salta, quick), (0.5, queda, heavy), (0.6, deitado(f, 1, 0.088, chao, (0, 0, -8))), (0.72, queda), (1.3, queda)], 30)
    return f


if __name__ == '__main__':
    lista = dict(rena=(lambda: rena(), 0.6), femea=(lambda: rena('rena_femea', False), 0.5), raposa=(raposa, 0.24), lebre=(lebre, 0.17))
    for name, (make, spots) in lista.items():
        if any(a in sys.argv for a in lista) and name not in sys.argv: continue
        faz(make(), spots=spots)
