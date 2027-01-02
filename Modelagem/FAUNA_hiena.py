from FAUNA_areia import *

pelo, mancha, claro, escuro, crista = 'Rope', 'RootDark', 'Canvas', 'AshBark', 'DeadWood'


def esculpe(f):
    f.bone('corpo', (0, 0.66, 0))
    f.bone('quadril', (0, 0.61, -0.16), 'corpo')
    f.bone('peito', (0, 0.68, 0.14), 'corpo')
    f.bone('pescoco', (0, 0.76, 0.34), 'peito')
    f.bone('cabeca', (0, 0.88, 0.56), 'pescoco')
    f.bone('mandibula', (0, 0.84, 0.64), 'cabeca')
    f.bone('orelhaE', (-0.07, 0.965, 0.585), 'cabeca', True)
    f.bone('cauda1', (0, 0.64, -0.39), 'quadril')
    f.bone('cauda2', (0, 0.5, -0.47), 'cauda1')
    patas(f, ((0.1, 0.68, 0.27), (0.115, 0.42, 0.2), (0.115, 0.12, 0.27), 0.31), ((0.085, 0.58, -0.28), (0.115, 0.37, -0.19), (0.1, 0.19, -0.365), -0.285))
    m = Massa(0.011, 0.04)
    m.on('pele', pelo)
    m.ball((0, 0.67, 0.24), (0.14, 0.195, 0.2), 'peito', 0.06)
    m.ball((0, 0.79, 0.2), (0.085, 0.075, 0.17), 'peito', 0.06)
    m.ball((0, 0.63, 0.0), (0.137, 0.155, 0.25), 'corpo', 0.07)
    m.ball((0, 0.595, -0.24), (0.115, 0.13, 0.18), 'quadril', 0.06)
    m.cone((0, 0.74, 0.32), (0, 0.875, 0.56), 0.15, 0.108, 'pescoco', 0.07)
    m.ball((0, 0.905, 0.63), (0.095, 0.085, 0.105), 'cabeca', 0.04)
    m.cone((0, 0.885, 0.7), (0, 0.86, 0.835), 0.068, 0.052, 'cabeca', 0.045)
    m.ball((0.062, 0.865, 0.66), (0.042, 0.055, 0.06), 'cabeca', 0.035, None, True)
    m.cone((0.03, 0.965, 0.67), (0.07, 0.94, 0.7), 0.024, 0.022, 'cabeca', 0.025, True)
    m.ball((0.026, 0.855, 0.83), (0.026, 0.03, 0.03), 'cabeca', 0.02, None, True)
    for s, e in lados:
        m.ball((s * 0.1, 0.66, 0.25), (0.07, 0.15, 0.105), 'pernaF' + e, 0.05, euler(-14))
        m.cone((s * 0.105, 0.6, 0.24), (s * 0.115, 0.42, 0.2), 0.072, 0.052, 'pernaF' + e, 0.04)
        m.cone((s * 0.115, 0.42, 0.2), (s * 0.115, 0.13, 0.265), 0.048, 0.035, 'canelaF' + e, 0.025)
        m.ball((s * 0.115, 0.115, 0.27), (0.038, 0.045, 0.04), 'pataF' + e, 0.02)
        m.cone((s * 0.115, 0.09, 0.275), (s * 0.115, 0.045, 0.31), 0.037, 0.044, 'pataF' + e, 0.02)
        m.ball((s * 0.085, 0.53, -0.27), (0.072, 0.13, 0.12), 'pernaT' + e, 0.05, euler(-16))
        m.cone((s * 0.1, 0.47, -0.23), (s * 0.115, 0.37, -0.195), 0.078, 0.055, 'pernaT' + e, 0.04)
        m.cone((s * 0.115, 0.37, -0.195), (s * 0.1, 0.2, -0.355), 0.053, 0.032, 'canelaT' + e, 0.025)
        m.cone((s * 0.1, 0.19, -0.363), (s * 0.1, 0.075, -0.31), 0.034, 0.033, 'pataT' + e, 0.018)
        m.cone((s * 0.1, 0.06, -0.3), (s * 0.1, 0.043, -0.27), 0.036, 0.041, 'dedosT' + e, 0.02)
        for leg, x, z in (('pataF', 0.115, 0.342), ('dedosT', 0.1, -0.24)):
            for q in range(4):
                u = q - 1.5
                m.cone((s * x + u * 0.021, 0.042, z - 0.025), (s * x + u * 0.026, 0.024, z + 0.018 - abs(u) * 0.01), 0.022, 0.0205, leg + e, 0.01)
    m.box((0, -0.08, 0), (0.5, 0.08, 1), 'corpo', 0.002, None, 0.0, cut=True)
    m.ball((0.058, 0.925, 0.712), (0.024, 0.02, 0.024), 'cabeca', 0.014, None, True, True)
    m.on('crista', crista)
    crina(m, [(0, 0.975, 0.55), (0, 0.935, 0.44), (0, 0.885, 0.3), (0, 0.83, 0.12), (0, 0.745, -0.06)], 0.042, (0, 0.045, -0.02), 0.06, ['pescoco', 'pescoco', 'peito', 'corpo'], 0.03, 15, 4, 0.5)
    m.chain([(0, 0.655, -0.37), (0, 0.55, -0.45), (0, 0.45, -0.485)], [0.042, 0.03, 0.028], ['cauda1', 'cauda2'], 0.03)
    for i in range(6):
        a = math.tau * i / 6
        m.cone((0, 0.46, -0.48), (math.sin(a) * 0.04, 0.3 - 0.02 * (i % 2), -0.5 + math.cos(a) * 0.04), 0.03, 0.007, 'cauda2', 0.02)
    random = sorte.Random(12)
    dots = []
    for i in range(76):
        s = -1 if i % 2 else 1
        z = 0.34 - 0.68 * ((i // 2) + random.uniform(0.1, 0.9)) / 38
        y = random.uniform(0.5, 0.78) + 0.16 * z
        spot, n = onto(m, (0, y, z), (s, random.uniform(-0.1, 0.25), 0), 0, 0.4, 'pele')
        if any(np.linalg.norm(spot - q.data['c']) < 0.066 for q in dots): continue
        dots.append(brush(spot, (0.045, random.uniform(0.02, 0.032), random.uniform(0.02, 0.03))))
    for s in (-1, 1):
        for a, b in (((0.19, 0.5, 0.24), 0.02), ((0.17, 0.46, -0.2), 0.02), ((0.17, 0.56, -0.28), 0.022), ((0.18, 0.58, 0.25), 0.022), ((0.14, 0.34, -0.24), 0.016), ((0.17, 0.35, 0.22), 0.016)): dots.append(brush((s * a[0], a[1], a[2]), (0.08, b, b)))
    m.stain('pele', claro, ragged(any_of(lambda p: 0.53 - p[:, 1] - np.clip(np.abs(p[:, 0]) - 0.085, 0, 1) * 4, inside(brush((0, 0.76, 0.5), (0.09, 0.09, 0.13)))), 3, 0.1, 0.02))
    m.stain('pele', mancha, inside(*dots))
    m.stain('pele', escuro, ragged(any_of(lambda p: 0.12 - p[:, 1], lambda p: p[:, 2] - 0.755), 6, 0.07, 0.014))
    m.stain('pele', escuro, inside(*pair(brush((0.055, 0.927, 0.705), (0.032, 0.024, 0.036)))))
    body = m.mesh(3000, fine=7)
    j = Massa(0.008, 0.02)
    j.on('pele', escuro)
    j.cone((0.045, 0.83, 0.65), (0.022, 0.808, 0.815), 0.034, 0.024, 'mandibula', 0.02, True)
    j.ball((0, 0.806, 0.815), (0.034, 0.022, 0.028), 'mandibula', 0.02)
    j.ball((0, 0.845, 0.75), (0.028, 0.02, 0.1), 'mandibula', 0.008, euler(8), cut=True)
    j.stain('pele', 'CharMouth', inside(brush((0, 0.85, 0.75), (0.034, 0.026, 0.11), euler(8))))
    body.join(j.mesh(260, fine=8))
    body.sphere((0, 0.836, 0.76), (0.022, 0.008, 0.07), 'CharTongue', 'mandibula', euler(8), 4, 8)
    body.sphere((0, 0.885, 0.882), (0.027, 0.021, 0.018), 'EyeBlack', 'cabeca', euler(-14), 5, 9)
    for s in (-1, 1):
        body.spike((s * 0.03, 0.845, 0.852), (s * 0.032, 0.797, 0.858), 0.0095, 'CharTeeth', 'cabeca', 5, steps=1)
        body.spike((s * 0.024, 0.815, 0.832), (s * 0.026, 0.858, 0.838), 0.0085, 'CharTeeth', 'mandibula', 5, steps=1)
        for q in range(3): body.spike((s * (0.036 + 0.004 * q), 0.843, 0.81 - q * 0.032), (s * (0.037 + 0.004 * q), 0.82, 0.808 - q * 0.032), 0.0095, 'CharTeeth', 'cabeca', 4, steps=1)
    olho(body, (0.055, 0.926, 0.705), 0.0205, 'BruteDark', 'cabeca', 38, -3, escuro, 0.32, 14, (0.42, 0.42), gleam=1.3)
    for s, e in lados:
        concha(body, (s * 0.066, 0.95, 0.59), (s * 0.128, 1.065, 0.565), 0.05, 0.5, (s * 0.4, -0.1, 1), crista, 'MangeSkinPale', 'orelha' + e, 0.8, 0.011, 7, 6, 0.05, True, True)
        for leg, x, z in (('pataF', 0.115, 0.342), ('dedosT', 0.1, -0.24)):
            for q in range(4):
                u = q - 1.5
                tip = vec(s * x + u * 0.026, 0.026, z + 0.032 - abs(u) * 0.01)
                body.spike(tip, tip + (0, -0.02, 0.022), 0.008, 'Soot', leg + e, 4, (0, 0.003, 0), steps=2)
    f.part('Corpo', body)


def movimentos(f):
    base = dict(pescoco=(9, 0, 0), cabeca=(-5, 0, 0), mandibula=(3, 0, 0))

    def extra(clip, t):
        if clip == 'parado': return dict(mandibula=(5 + 4 * onda(t, 4), 0, 0), orelhaE=(0, 12 * max(0, onda(t, 2)), 0), orelhaD=(0, -12 * max(0, onda(t, 3)), 0))
        if clip == 'andar': return dict(pescoco=(10, 0, 0), cabeca=(-10, 4 * onda(t), 0), mandibula=(6 + 3 * onda(t, 2), 0, 0))
        if clip == 'correr': return dict(mandibula=(14 + 6 * onda(t, 1, -0.2), 0, 0), orelhaE=(-26, 0, 0), orelhaD=(-26, 0, 0), cauda1=(34, 0, 0))
        if clip == 'descansar': return dict(pescoco=(8, 0, 0), cauda1=(20, 24, 0), orelhaE=(0, 10 * max(0, onda(t, 3)), 0))
        return {}

    solto = quadrupede(f, dict(perna=0.6, anda=1.5, corre=7.8, passo=1.75, salto=3.9, base=base, extra=extra, mira=52))
    pe = dict(FE=(0, 0, 0.04), FD=(0, 0, 0.0), TE=(0, 0, 0.0), TD=(0, 0, 0.06))
    puxa = Pose((0, -0.11, -0.12), dict(corpo=(-2, 0, 0), peito=(-4, 0, 0), quadril=(-6, 0, 0), pescoco=(-10, 10, 0), cabeca=(-12, 6, 0), mandibula=(40, 0, 0), orelhaE=(-38, 0, 0), orelhaD=(-38, 0, 0), cauda1=(40, 0, 0)), pe)
    morde = Pose((0, -0.09, 0.2), dict(corpo=(6, 0, 0), peito=(8, 0, 0), quadril=(-6, 0, 0), pescoco=(16, -6, 0), cabeca=(-20, -4, 14), mandibula=(2, 0, 0), orelhaE=(-44, 0, 0), orelhaD=(-44, 0, 0), cauda1=(46, 0, 0)), dict(FE=(0, 0, 0.2), FD=(0, 0, 0.1), TE=(0, 0, 0), TD=(0, 0, 0.06)))
    sacode = soma(morde, pescoco=(0, 18, 0), cabeca=(0, 14, -30))
    f.clip('atacar', 1.0, keyed([(0, solto), (0.3, puxa, quick), (0.38, puxa), (0.47, morde, heavy), (0.58, sacode), (0.7, morde), (1.0, solto)], 1.0, 26))

    def risada(t):
        on = min(1, t * 7, (1 - t) * 6)
        h = onda(t, 9)
        s = onda(t, 2)
        return blend(solto, Pose((0, -0.04 + 0.012 * h, -0.02), dict(corpo=(-2 + 1.2 * h, 0, 0), peito=(-4 + 2 * h, 0, 0), pescoco=(-16 + 4 * h, 8 * s, 0), cabeca=(-14 + 5 * onda(t, 9, 0.1), 6 * s, 9 * s), mandibula=(23 + 11 * onda(t, 9, 0.2), 0, 0), orelhaE=(-20, 0, 0), orelhaD=(-20, 0, 0), cauda1=(44 + 5 * h, 0, 0), cauda2=(10, 0, 0)), pe), ease(on))

    f.clip('risada', 2.2, [risada(i / 55) for i in range(56)])
    apelido(f, 'risada', 'avisar')
    passos = next(c for c in f.clips if c[0] == 'andar')
    baixo = []
    for pose in passos[4]:
        low = pose.plus(pescoco=(20, 0, 0), cabeca=(-12, 0, 0), orelhaE=(-26, 0, 0), orelhaD=(-26, 0, 0), peito=(4, 0, 0))
        low.move = pose.move - vec(0, 0.085, 0)
        baixo.append(low)
    f.clip('espreitar', passos[3] / 1.1, baixo, True, passos[3])


if __name__ == '__main__':
    f = bicho('hiena', esculpe)
    movimentos(f)
    fim(f, receita=dict(macio=0.012, fio=190, forca=0.4, pernas=0.45, noite='BruteDark'), head=((0, 0.92, 0.67), 0.24), mostra=(('risada', 0.4), ('atacar', 0.34)))
