from FAUNA_neve import *


def leao(nome, size, macho, c):
    f = Bicho(nome)
    f.root = 'corpo'
    g = 1.16 if macho else 1.0
    f.bone('corpo', (0, 0.4, -0.18))
    f.bone('quadril', (0, 0.26, -0.56), 'corpo')
    f.bone('cauda1', (0, 0.16, -0.84), 'quadril')
    f.bone('peito', (0, 0.52, 0.12), 'corpo')
    f.bone('pescoco', (0, 0.72, 0.28), 'peito')
    f.bone('cabeca', (0, 0.94, 0.42), 'pescoco')
    f.bone('mandibula', (0, 0.9, 0.46), 'cabeca')
    f.bone('pernaFE', (-0.2, 0.46, 0.16), 'peito', True)
    f.bone('canelaFE', (-0.31, 0.26, 0.08), 'pernaFE', True)
    f.bone('pataFE', (-0.35, 0.06, 0.12), 'canelaFE', True)
    f.bone('pernaTE', (-0.13, 0.19, -0.7), 'quadril', True)
    f.bone('canelaTE', (-0.19, 0.12, -0.84), 'pernaTE', True)
    f.bone('pataTE', (-0.22, 0.05, -0.76), 'canelaTE', True)
    for s, e in lados:
        f.leg('F' + e, 'pernaF' + e, 'canelaF' + e, 'pataF' + e, (s * 0.37, 0, 0.14))
        f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.24, 0, -0.7))
    m = Barro(0.0155, 0.05, 0.03, c['fio'], 150)
    m.on('pele', c['base'])
    m.ball((0, 0.53, 0.12), (0.25 * g, 0.28 * g, 0.24), 'peito', 0.1)
    m.ball((0, 0.4, -0.14), (0.27 * g, 0.28 * g, 0.34), 'corpo', 0.12, euler(-22))
    m.ball((0, 0.26, -0.48), (0.23 * g, 0.21, 0.3), 'quadril', 0.12, euler(-14))
    m.cone((0, 0.2, -0.66), (0, 0.12, -0.9), 0.15, 0.05, 'cauda1', 0.08)
    m.cone((0, 0.12, -0.9), (0, 0.1, -0.98), 0.045, 0.02, 'cauda1', 0.03)
    thick = 1.32 if macho else 1.0
    m.chain([(0, 0.62, 0.2), (0, 0.78, 0.31), (0, 0.93, 0.41)], [0.21 * thick, 0.155 * thick, 0.112 * (1.14 if macho else 1)], 'pescoco', 0.1)
    for s, e in lados:
        m.cone((s * 0.17, 0.47, 0.16), (s * 0.31, 0.27, 0.09), 0.12 * g, 0.07, 'pernaF' + e, 0.08)
        m.cone((s * 0.31, 0.27, 0.09), (s * 0.35, 0.07, 0.12), 0.066, 0.046, 'canelaF' + e, 0.04)
        for i in range(5):
            u = i / 4
            a = vec(s * 0.345, 0.05, 0.145 - 0.085 * u)
            b_ = vec(s * (0.64 - 0.16 * u), 0.022, 0.1 - 0.3 * u)
            m.cone(a, mix(a, b_, 0.55) + (0, 0.006, 0), 0.046, 0.036, 'pataF' + e, 0.03)
            m.cone(mix(a, b_, 0.55) + (0, 0.006, 0), b_, 0.036, 0.016, 'pataF' + e, 0.022)
        m.cone((s * 0.1, 0.21, -0.66), (s * 0.19, 0.125, -0.84), 0.1, 0.062, 'pernaT' + e, 0.07)
        m.cone((s * 0.19, 0.12, -0.84), (s * 0.22, 0.05, -0.76), 0.056, 0.042, 'canelaT' + e, 0.04)
        for i in range(5):
            u = (i - 2) / 2
            tip = vec(s * (0.34 + 0.07 * u), 0.02, -0.44 - 0.055 * abs(u) - 0.04 * u)
            m.cone((s * (0.225 + 0.02 * u), 0.045, -0.77), tip, 0.04, 0.0155, 'pataT' + e, 0.022)
    if macho:
        mechas(m, 16, 5, (0.08, 0.28, 0.6, 0.76), (50, 150), 0.07, (0, -0.9, -0.35), 1.7, 0.05)
    m.box((0, -0.08, 0), (1, 0.08, 2), 'corpo', 0.012, None, 0.0, cut=True)
    m.stain('pele', c['barriga'], ragged(any_of(inside(stroke((0, 0.72, 0.42), (0, 0.3, 0.26), 0.15, 0.16)), inside(stroke((0, 0.3, 0.26), (0, 0.06, -0.3), 0.16, 0.14))), 5, 0.25, 0.05))
    if macho: m.stain('pele', c['juba'], ragged(inside(brush((0, 0.78, 0.26), (0.4, 0.46, 0.36), euler(-34))), 4, 0.16, 0.05))
    m.stain('pele', c['escuro'], ragged(any_of(*[any_of(inside(stroke((s * 0.35, 0.08, 0.12), (s * 0.62, 0.02, -0.04), 0.11, 0.16)), inside(stroke((s * 0.21, 0.06, -0.8), (s * 0.35, 0.02, -0.46), 0.08, 0.13))) for s in (1, -1)]), 4, 0.1, 0.02))
    skin = m.mesh(3500)

    b = 'cabeca'
    P = Place((0, 0.94, 0.42), euler(6), 1.16 if macho else 1.0)
    k = Barro(0.0094, 0.03, 0.006, c['fio'], 210, 2.0)
    k.on('pele', c['cara'])
    P.cone(k, (0, 0.0, -0.01), (0, -0.11, -0.06), 0.1, 0.085, 'pescoco', 0.05)
    P.ball(k, (0, 0.015, 0.02), (0.108, 0.1, 0.125), b, 0.04)
    if macho:
        P.ball(k, (0, 0.095, 0.0), (0.05, 0.06, 0.1), b, 0.05)
        P.ball(k, (0, -0.05, 0.02), (0.11, 0.08, 0.1), b, 0.05)
    P.cone(k, (0, -0.002, 0.09), (0, -0.016, 0.2), 0.076, 0.052, b, 0.04)
    P.ball(k, (0.03, -0.032, 0.212), (0.041, 0.035, 0.045), b, 0.02, both=True)
    P.cone(k, (0.045, 0.06, 0.095), (0.078, 0.045, 0.075), 0.022, 0.024, b, 0.025, both=True)
    P.box(k, (0, -0.094, 0.165), (0.09, 0.03, 0.12), b, 0.01, euler(4), 0.008, cut=True)
    P.ball(k, (0, -0.064, 0.17), (0.036, 0.022, 0.065), b, 0.01, cut=True)
    for s, e in lados: P.cone(k, (s * 0.1, 0.012, -0.002), (s * 0.125, -0.018, -0.045), 0.0145, 0.006, b, 0.008)
    k.stain('pele', c['focinho'], ragged(inside(P.brush((0, -0.03, 0.225), (0.085, 0.06, 0.075))), 4, 0.05, 0.008))
    if macho: k.stain('pele', c['juba'], ragged(inside(P.brush((0, 0.12, -0.01), (0.075, 0.075, 0.12))), 4, 0.06, 0.012))
    orbita(k, (0.03, 0.028, 0.045), (0.72, 0.12, 0.68), 0.022 * P.s, c['orbita'], P, (1.5, 1.3))
    k.stain('pele', 'CharMouth', inside(P.brush((0, -0.066, 0.16), (0.05, 0.02, 0.08))))
    k.stain('pele', 'Black', any_of(inside(P.stroke((0, -0.014, 0.265), (0, -0.06, 0.25), 0.005, 0.005)), *[inside(P.stroke((s * 0.03, -0.0655, 0.24), (s * 0.06, -0.06, 0.12), 0.0055, 0.0055)) for s in (1, -1)]))
    k.emenda(m, P, -0.05, 0.05)
    head = k.mesh(1700)
    j = Barro(0.009, 0.03, 0.005, c['fio'], 210, 1.6)
    j.on('pele', c['cara'])
    P.cone(j, (0.05, -0.07, 0.04), (0.018, -0.075, 0.19), 0.036, 0.024, 'mandibula', 0.03, both=True)
    P.ball(j, (0, -0.073, 0.195), (0.034, 0.023, 0.032), 'mandibula', 0.02)
    P.ball(j, (0, -0.075, 0.09), (0.058, 0.032, 0.09), 'mandibula', 0.02)
    P.ball(j, (0, -0.052, 0.14), (0.03, 0.018, 0.072), 'mandibula', 0.008, cut=True)
    j.stain('pele', 'CharMouth', inside(P.brush((0, -0.05, 0.14), (0.036, 0.022, 0.08))))
    head.join(j.mesh(320))
    local = Pile()
    local.sphere((0, -0.058, 0.135), (0.024, 0.01, 0.062), 'CharTongue', 'mandibula', None, 4, 8)
    nose = vec(0, 0.008, 0.25)
    local.sphere(nose, (0.026, 0.0185, 0.017), 'EyeBlack', b, euler(-20), 5, 10)
    for s in (-1, 1):
        local.sphere(nose + (s * 0.011, -0.002, 0.0145), (0.005, 0.0075, 0.004), 'Black', b, euler(0, 0, s * 25), 3, 5)
        for q in range(6):
            base = vec(s * (0.045 + 0.007 * (q % 2)), -0.018 - 0.0085 * q, 0.245 - 0.007 * (q % 3))
            local.spike(base, base + vec(s * (0.1 + 0.014 * (q % 2)), -0.022 - 0.013 * q, 0.006 - 0.012 * q), 0.0028, 'BirchBark', b, 3, (0, -0.014, 0), steps=2)
        local.spike((s * 0.026, -0.056, 0.222), (s * 0.027, -0.083, 0.224), 0.0075, 'CharTeeth', b, 5, steps=1)
        local.spike((s * 0.02, -0.062, 0.2), (s * 0.021, -0.036, 0.204), 0.0065, 'CharTeeth', 'mandibula', 5, steps=1)
    P.put(head, local)
    olhos(head, k, (0.03, 0.028, 0.045), (0.72, 0.12, 0.68), 0.0225 * P.s, 'EyeBlack', c['orbita'], sink=0.45, opened=0.3, tilt=-8, pitch=10, ahead=0.25, shine=0.28, place=P, rings=6, sides=12)
    skin.join(head)
    for s, e in lados:
        for i in (1, 2, 3):
            u = (i - 2) / 2
            tip = vec(s * (0.315 + 0.06 * u), 0.034, -0.52 - 0.03 * u)
            skin.spike(tip, tip + (s * 0.006, 0.004, 0.022), 0.007, 'Soot', 'pataT' + e, 4, steps=1)
    f.part('Corpo', skin)
    vida(f)
    return cresce(f, size)


def vida(f):
    junto = lambda a=0.0: dict(pernaTE=(0, 0, 0), pernaTD=(0, 0, 0))

    def parado(t):
        b, s = onda(t, 2), onda(t)
        alto = max(0.0, onda(t, 1, 0.1))
        return Pose((0.01 * s, 0.006 * b, 0), dict(corpo=(-1 - 0.8 * b, 0, 1.2 * s), peito=(-2 - 1.4 * b, 3 * s, 0), pescoco=(-4 - 6 * alto, 10 * s, 0), cabeca=(4 - 5 * alto, 16 * onda(t, 1, 0.08), 5 * s), mandibula=(1, 0, 0), cauda1=(0, 5 * onda(t, 3), 0)))

    def andar(t):
        a, b = onda(t, 1, 0.05), onda(t, 2, 0.08)
        return Pose((0.045 * a, -0.02 + 0.018 * b, 0), dict(corpo=(1.5 * b, 5 * a, 5 * a), peito=(-2 + 2 * b, 6 * a, -3 * a), quadril=(0, -12 * a, 0), cauda1=(0, -12 * a, 0), pescoco=(-2 + 4 * b, -9 * a, -4 * a), cabeca=(4 - 4 * b, -4 * a, 6 * a), mandibula=(1, 0, 0)))

    def correr(t):
        g, q = onda(t, 1, 0.1), onda(t, 1, -0.12)
        return Pose((0, 0.05 * onda(t, 1, 0.34) - 0.02, 0), dict(corpo=(9 * g, 0, 0), peito=(-10 * q, 0, 0), quadril=(16 * q, 0, 0), cauda1=(6 * g, 0, 0), pescoco=(8 + 10 * q, 0, 0), cabeca=(-6 - 8 * g, 0, 0), mandibula=(9 + 4 * q, 0, 0)))

    f.volta('parado', 5.2, parado, 46)
    f.ritmo('andar', 0.9, 0.62, dict(FE=0.0, FD=0.5, TD=0.18, TE=0.68), 0.6, {'F': 0.085, 'T': 0.05}, {'F': 22, 'T': 10}, andar, 30)
    f.ritmo('correr', 4.0, 1.7, dict(FE=0.0, FD=0.03, TE=0.47, TD=0.5), 0.34, {'F': 0.13, 'T': 0.12}, {'F': 34, 'T': 14}, correr, 26)

    tras = lambda a=0.0, d=0.0: dict(pernaTE=(0, 0, 0), canelaTE=(4, 168 + d, 0), pataTE=(0, 0, 4 * a), pernaTD=(0, 0, 0), canelaTD=(4, -168 + d, 0), pataTD=(0, 0, -4 * a))

    def nadar(t):
        r = onda(t, 1, -0.1)
        bate, puxa = 40 * onda(t, 1, 0.05), 30 * onda(t, 1, 0.3)
        a = onda(t, 1, -0.2)
        return Pose((0, 0.03 * r, 0), dict(corpo=(20 + 2 * r, 0, 0), peito=(6 - 3 * r, 0, 0), pescoco=(18 + 2 * r, 0, 0), cabeca=(-30 - 2 * r, 0, 0), mandibula=(0, 0, 0), quadril=(-14 + 6 * a, 0, 0), cauda1=(-4 + 7 * a, 0, 0),
            pernaFE=(puxa, -26, bate - 12), canelaFE=(0, -10, 0.5 * bate - 24), pataFE=(0.5 * puxa, 0, 0.35 * bate), pernaFD=(puxa, 26, 12 - bate), canelaFD=(0, 10, 24 - 0.5 * bate), pataFD=(0.5 * puxa, 0, -0.35 * bate), **tras(a, 8 * onda(t))), limp=1.0)

    f.clip('nadar', 1.3, [nadar(i / 32) for i in range(32)], True, 3.0)

    def comer(t):
        b, s = onda(t, 5), onda(t)
        joga = max(0.0, onda(t, 1, -0.3)) ** 4
        return Pose((0, -0.03 * (1 - joga), 0), dict(corpo=(6 - 9 * joga, 0, 0), peito=(20 - 30 * joga, 0, 0), pescoco=(44 - 62 * joga, 6 * s, 0), cabeca=(18 - 52 * joga, 5 * s, 9 * onda(t, 3) * (1 - joga)), mandibula=(8 + 8 * b, 0, 0)), dict(FE=(-0.04, 0, 0), FD=(0.04, 0, 0)))

    f.volta('comer', 3.6, comer, 50)

    def descansar(t):
        b, s = onda(t, 2), onda(t)
        return Pose((0, -0.13 + 0.007 * b, 0), dict(corpo=(17, 0, 2), peito=(15 - 1.5 * b, 3, 0), pescoco=(20, 10 + 2 * s, 5), cabeca=(-30 - b, 8, 12 + 2 * s), mandibula=(0, 0, 0), quadril=(-12, 4, 0), cauda1=(-2, 4 * s, 0)), dict(FE=(-0.1, 0, 0.04), FD=(0.1, 0, 0.04)))

    f.volta('descansar', 6.0, descansar, 48)
    calma = parado(0.0)
    alto = Pose((0, 0.03, -0.02), dict(corpo=(-7, 0, 0), peito=(-12, 0, 0), pescoco=(-16, 0, 0), cabeca=(-8, 0, 0), mandibula=(2, 0, 0), quadril=(5, 0, 0)), dict(FE=(-0.02, 0, 0), FD=(0.02, 0, 0)))
    late = lambda y=0, k=1.0: Pose((0, 0.0, 0.05 * k), dict(corpo=(-2, 0, 0), peito=(-4, 0, 0), pescoco=(2, y * 0.5, 0), cabeca=(-20, y, 0), mandibula=(30 * k, 0, 0), quadril=(3, 0, 0)), alto.feet)
    f.cena('latir', [(0, calma), (0.3, alto, quick), (0.42, late(), quick), (0.58, alto), (0.72, late(8), quick), (0.88, alto), (1.02, late(-8), quick), (1.18, alto), (1.34, late(), quick), (1.55, late(0, 0.8)), (2.1, calma)], 52)
    f.cena('levantar', [(0, calma), (0.5, alto, quick), (1.0, com(alto, cabeca=(-16, 22, 0), pescoco=(-20, 14, 0))), (1.7, com(alto, cabeca=(-16, -22, 0), pescoco=(-20, -14, 0))), (2.2, alto), (2.8, calma)], 50)
    fungar = lambda s: com(alto, pescoco=(-20, 18 * s, 10 * s), cabeca=(-14, 24 * s, 16 * s), mandibula=(30, 0, 0), peito=(-12, 8 * s, 0))
    f.cena('avisar', [(0, calma), (0.35, alto, quick), (0.6, fungar(1)), (0.9, fungar(-1)), (1.2, fungar(1)), (1.5, fungar(-1)), (1.75, alto), (2.3, calma)], 48)
    arma = Pose((0, 0.02, -0.12), dict(corpo=(-8, 0, 0), peito=(-14, 12, 0), pescoco=(-22, 10, 0), cabeca=(-4, 8, 0), mandibula=(26, 0, 0)), alto.feet)
    bote = Pose((0, -0.06, 0.24), dict(corpo=(8, 0, 0), peito=(20, -6, 0), pescoco=(34, -8, 0), cabeca=(-34, -6, 8), mandibula=(40, 0, 0), quadril=(-8, 0, 0)), dict(FE=(-0.02, 0, 0.16), FD=(0.02, 0, 0.14)))
    f.cena('atacar', [(0, calma), (0.4, arma, quick), (0.52, arma), (0.68, bote, heavy), (0.76, com(bote, mandibula=(4, 0, 0)), quick), (0.95, com(bote, mandibula=(4, 0, 0), cabeca=(-34, 8, -10))), (1.4, calma)], 36)
    cede = Pose((0, -0.06, 0.02), dict(corpo=(6, 0, -5), peito=(10, 0, 0), pescoco=(18, -6, 0), cabeca=(-16, 0, 0), mandibula=(20, 0, 0)), dict(FE=(-0.08, 0, 0.02), FD=(0.1, 0, 0.02)))
    chao = Pose((0, -0.15, 0.02), dict(corpo=(21, 0, 9), peito=(20, 0, 4), pescoco=(24, 10, 10), cabeca=(-36, 8, 34), mandibula=(12, 0, 0), quadril=(-15, 0, -4), cauda1=(-4, 0, 0)), dict(FE=(-0.16, 0, 0.0), FD=(0.16, 0, -0.06)))
    f.cena('morrer', [(0, calma), (0.4, alto, quick), (0.75, cede), (1.2, chao, heavy), (1.34, Pose((0, -0.13, 0.02), chao.turns, chao.feet)), (1.55, chao), (2.1, chao)], 42)


if __name__ == '__main__':
    femea = dict(base='CharFurDark', barriga='Rope', juba='', escuro='RootDark', cara='CharFurDark', focinho='Rope', orbita='RootDark', fio=0.07)
    macho = dict(base='BarkDark', barriga='BarkDark', juba='CharFurDark', escuro='Soot', cara='BarkDark', focinho='CharFurDark', orbita='CharLeatherDark', fio=0.13)
    for name, make in (('femea', lambda: leao('leao_marinho', 1.05, False, femea)), ('macho', lambda: leao('leao_marinho_macho', 1.34, True, macho))):
        if any(a in sys.argv for a in ('femea', 'macho')) and name not in sys.argv: continue
        faz(make(), spots=0.5)
