from FAUNA_areia import *

pelo, dorso, claro, miolo, ponta = 'DuneLight', 'DesertSandDark', 'CharLace', 'PlasterPeach', 'BarkDark'


def esculpe(f):
    f.bone('corpo', (0, 0.185, 0))
    f.bone('quadril', (0, 0.19, -0.05), 'corpo')
    f.bone('peito', (0, 0.185, 0.05), 'corpo')
    f.bone('pescoco', (0, 0.205, 0.11), 'peito')
    f.bone('cabeca', (0, 0.257, 0.15), 'pescoco')
    f.bone('mandibula', (0, 0.25, 0.185), 'cabeca')
    f.bone('orelhaE', (-0.033, 0.298, 0.158), 'cabeca', True)
    f.bone('cauda1', (0, 0.2, -0.125), 'quadril')
    f.bone('cauda2', (0, 0.17, -0.2), 'cauda1')
    f.bone('cauda3', (0, 0.135, -0.275), 'cauda2')
    patas(f, ((0.032, 0.172, 0.098), (0.036, 0.108, 0.078), (0.035, 0.033, 0.104), 0.114), ((0.032, 0.18, -0.085), (0.044, 0.118, -0.054), (0.037, 0.06, -0.122), -0.094))
    m = Massa(0.0042, 0.016)
    m.on('pele', pelo)
    m.ball((0, 0.183, 0.078), (0.043, 0.053, 0.062), 'peito', 0.02)
    m.ball((0, 0.186, 0.0), (0.042, 0.046, 0.085), 'corpo', 0.02)
    m.ball((0, 0.19, -0.082), (0.044, 0.05, 0.054), 'quadril', 0.02)
    m.cone((0, 0.2, 0.105), (0, 0.262, 0.158), 0.04, 0.034, 'pescoco', 0.02)
    m.ball((0, 0.275, 0.17), (0.049, 0.041, 0.046), 'cabeca', 0.016)
    m.cone((0.03, 0.262, 0.18), (0.056, 0.25, 0.155), 0.024, 0.008, 'cabeca', 0.016, True)
    m.cone((0, 0.263, 0.2), (0, 0.2535, 0.25), 0.0245, 0.0105, 'cabeca', 0.018)
    crina(m, [(0, 0.23, 0.172), (0, 0.19, 0.145), (0, 0.15, 0.115)], 0.022, (0, -0.012, 0.012), 0.016, ['pescoco', 'peito'], 0.014, 7, 3, 1.2)
    for s, e in lados:
        m.cone((s * 0.03, 0.18, 0.094), (s * 0.036, 0.11, 0.079), 0.027, 0.0145, 'pernaF' + e, 0.016)
        m.cone((s * 0.036, 0.108, 0.079), (s * 0.035, 0.033, 0.104), 0.0135, 0.0095, 'canelaF' + e, 0.008)
        m.cone((s * 0.035, 0.028, 0.105), (s * 0.035, 0.014, 0.119), 0.0115, 0.0125, 'pataF' + e, 0.008)
        m.ball((s * 0.033, 0.168, -0.082), (0.027, 0.045, 0.043), 'pernaT' + e, 0.016, euler(-15))
        m.cone((s * 0.04, 0.14, -0.066), (s * 0.044, 0.117, -0.056), 0.026, 0.0185, 'pernaT' + e, 0.012)
        m.cone((s * 0.044, 0.116, -0.056), (s * 0.037, 0.063, -0.117), 0.018, 0.0095, 'canelaT' + e, 0.008)
        m.cone((s * 0.037, 0.06, -0.121), (s * 0.037, 0.018, -0.1), 0.0105, 0.0105, 'pataT' + e, 0.007)
        m.cone((s * 0.037, 0.0145, -0.097), (s * 0.037, 0.0125, -0.078), 0.012, 0.0125, 'dedosT' + e, 0.007)
        for leg, z in (('pataF', 0.126), ('dedosT', -0.071)):
            for k in (-1, 0, 1): m.ball((s * 0.036 + k * 0.0085, 0.0105, z - abs(k) * 0.003), (0.0062, 0.0092, 0.01), leg + e, 0.004)
    m.chain([(0, 0.2, -0.11), (0, 0.172, -0.2), (0, 0.137, -0.275), (0, 0.1, -0.345)], [0.021, 0.04, 0.04, 0.011], ['cauda1', 'cauda2', 'cauda3'], 0.016)
    for i in range(8):
        a = math.tau * i / 8
        m.cone((math.sin(a) * 0.026, 0.148 + math.cos(a) * 0.026, -0.25), (math.sin(a) * 0.036, 0.112 + math.cos(a) * 0.034, -0.315), 0.017, 0.004, 'cauda3', 0.01)
    m.box((0, -0.05, 0), (0.3, 0.05, 0.6), 'corpo', 0.001, None, 0.0, cut=True)
    m.stain('pele', dorso, both_of(ragged(any_of(lambda p: p[:, 1] - 0.212 + np.clip(-p[:, 2] - 0.12, 0, 1) * 0.42 - np.clip(p[:, 2] - 0.1, 0, 1) * 1.5, inside(brush((0, 0.315, 0.14), (0.03, 0.02, 0.05)))), 5, 0.05, 0.007), lambda p: 0.32 + p[:, 2]))
    m.stain('pele', claro, ragged(any_of(lambda p: 0.152 - p[:, 1] - np.clip(np.abs(p[:, 0]) - 0.026, 0, 1) * 3 - np.clip(-p[:, 2] - 0.13, 0, 1) * 4, inside(brush((0, 0.195, 0.145), (0.034, 0.055, 0.045)), *pair(brush((0.032, 0.262, 0.19), (0.032, 0.02, 0.035))))), 3, 0.035, 0.005))
    m.stain('pele', dorso, inside(*pair(stroke((0.024, 0.277, 0.214), (0.013, 0.263, 0.236), 0.007, 0.0045))))
    m.stain('pele', ponta, ragged(lambda p: -0.306 - p[:, 2], 7, 0.02, 0.006))
    body = m.mesh(3600, fine=7)
    j = Massa(0.003, 0.01)
    j.on('pele', claro)
    j.cone((0, 0.25, 0.188), (0, 0.2435, 0.236), 0.018, 0.0075, 'mandibula', 0.01)
    body.join(j.mesh(150, fine=8))
    body.sphere((0, 0.2575, 0.2585), (0.0095, 0.0075, 0.0075), 'EyeBlack', 'cabeca', euler(-14), 5, 9)
    olho(body, (0.0265, 0.279, 0.2), 0.0135, 'CharLeatherDark', 'cabeca', 34, -3, dorso, 0.2, -6, (0.56, 0.56), gleam=1.5)
    for s, e in lados:
        concha(body, (s * 0.036, 0.294, 0.155), (s * 0.108, 0.448, 0.135), 0.046, 0.62, (s * 0.35, -0.1, 1), dorso, miolo, 'orelha' + e, 0.72, 0.0055, 10, 7, 0.06)
        for leg, z in (('pataF', 0.134), ('dedosT', -0.063)):
            for k in (-1, 0, 1): body.spike((s * 0.036 + k * 0.0088, 0.0085, z - abs(k) * 0.003), (s * 0.036 + k * 0.0095, 0.003, z + 0.009), 0.0024, 'CharLeatherDark', leg + e, 4, (0, 0.001, 0), steps=2)
        for k in (-1, 0, 1): body.spike((s * 0.012, 0.2525 + 0.002 * k, 0.246), (s * 0.05, 0.252 + 0.011 * k, 0.238), 0.0008, ponta, 'cabeca', 3, steps=1)
    f.part('Corpo', body)


def movimentos(f):
    def extra(clip, t):
        if clip == 'parado':
            a, b = max(0, onda(t, 2)) ** 2, max(0, onda(t, 2, 0.4)) ** 2
            return dict(orelhaE=(6 * a, -44 * a + 16 * b, 0), orelhaD=(6 * b, 44 * b - 16 * a, 0), cabeca=(0, 0, 9 * onda(t, 1, 0.2)), cauda1=(-22, 0, 0))
        if clip == 'andar': return dict(orelhaE=(4 * onda(t, 2), 0, 0), orelhaD=(4 * onda(t, 2), 0, 0), cauda1=(4, 0, 0))
        if clip == 'correr': return dict(orelhaE=(-44, 0, -8), orelhaD=(-44, 0, 8), cauda1=(18, 0, 0), cauda2=(12, 0, 0))
        if clip == 'comer': return dict(orelhaE=(0, 16 * onda(t, 3), 0), orelhaD=(0, -16 * onda(t, 3, 0.2), 0), cauda1=(-10, 0, 0))
        if clip == 'descansar': return dict(pescoco=(20, 46, 0), cabeca=(14, 34, 10), cauda1=(-18, 42, 0), cauda2=(6, 46, 0), cauda3=(8, 46, 0), orelhaE=(-26 + 10 * max(0, onda(t, 2)), 0, -10), orelhaD=(-26, 0, 10))
        if clip in ('morrer', 'morto'): return dict(orelhaE=(-20, 0, 0), orelhaD=(-20, 0, 0))
        return {}

    solto = quadrupede(f, dict(perna=0.18, anda=1.3, corre=7.5, passo=1.75, salto=4.8, calma=3.6, extra=extra))

    def cavar(t):
        a = onda(t, 2)
        pose = Pose((0, -0.034, 0.008), dict(corpo=(17, 0, 0), quadril=(-11, 0, 0), peito=(6, 4 * a, 0), pescoco=(18, 4 * a, 0), cabeca=(0 + 3 * onda(t, 4), 0, 4 * a), orelhaE=(-30, 0, -6), orelhaD=(-30, 0, 6), cauda1=(38, 10 * a, 0), cauda2=(16, 9 * a, 0), cauda3=(6, 9 * a, 0)))
        for e, shift in (('E', 0), ('D', 0.5)):
            pose.feet['F' + e] = vec(0, 0.032 * max(0, onda(t, 2, shift)), 0.026 * onda(t, 2, shift + 0.25) + 0.02)
            pose.pitch['F' + e] = 18 + 26 * onda(t, 2, shift + 0.4)
        return pose

    ciclo(f, 'cavar', 0.46, 24, cavar)
    escuta = soma(solto, pescoco=(-8, 0, 0), cabeca=(4, 0, 22), orelhaE=(10, -38, 0), orelhaD=(10, 38, 0))
    escuta2 = soma(solto, pescoco=(-8, 0, 0), cabeca=(4, 0, -24), orelhaE=(10, 24, 0), orelhaD=(10, -24, 0))
    f.clip('escutar', 2.4, keyed([(0, solto), (0.25, escuta, quick), (1.0, escuta), (1.25, escuta2, quick), (2.0, escuta2), (2.4, solto)], 2.4, 40))


if __name__ == '__main__':
    f = bicho('feneco', esculpe)
    movimentos(f)
    fim(f, receita=dict(macio=0.007, fio=460, forca=0.3, pernas=0.12), head=((0, 0.31, 0.17), 0.17), mostra=(('parado', 0.12), ('descansar', 0)))
