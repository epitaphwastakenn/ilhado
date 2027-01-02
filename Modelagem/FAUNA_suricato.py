from FAUNA_areia import *

pelo, risca, claro, mascara = 'DuneShadow', 'CharFurDark', 'CharFur', 'BarkDark'


def esculpe(f):
    f.bone('corpo', (0, 0.15, 0))
    f.bone('quadril', (0, 0.152, -0.05), 'corpo')
    f.bone('peito', (0, 0.15, 0.045), 'corpo')
    f.bone('pescoco', (0, 0.165, 0.105), 'peito')
    f.bone('cabeca', (0, 0.198, 0.142), 'pescoco')
    f.bone('mandibula', (0, 0.19, 0.162), 'cabeca')
    f.bone('orelhaE', (-0.029, 0.2, 0.143), 'cabeca', True)
    f.bone('cauda1', (0, 0.155, -0.115), 'quadril')
    f.bone('cauda2', (0, 0.135, -0.18), 'cauda1')
    f.bone('cauda3', (0, 0.115, -0.25), 'cauda2')
    patas(f, ((0.027, 0.14, 0.085), (0.032, 0.088, 0.072), (0.031, 0.026, 0.094), 0.104), ((0.025, 0.145, -0.072), (0.036, 0.098, -0.046), (0.032, 0.048, -0.104), -0.08))
    m = Massa(0.0035, 0.014)
    m.on('pele', pelo)
    m.ball((0, 0.15, 0.07), (0.034, 0.041, 0.058), 'peito', 0.02)
    m.ball((0, 0.147, 0.0), (0.037, 0.042, 0.07), 'corpo', 0.02)
    m.ball((0, 0.15, -0.07), (0.038, 0.042, 0.05), 'quadril', 0.02)
    m.cone((0, 0.158, 0.09), (0, 0.198, 0.145), 0.029, 0.024, 'pescoco', 0.02)
    m.ball((0, 0.207, 0.155), (0.031, 0.029, 0.033), 'cabeca', 0.012)
    m.ball((0.018, 0.195, 0.165), (0.015, 0.014, 0.018), 'cabeca', 0.012, None, True)
    m.cone((0, 0.2, 0.178), (0, 0.193, 0.214), 0.016, 0.0085, 'cabeca', 0.014)
    m.ball((0.03, 0.203, 0.144), (0.006, 0.011, 0.01), 'orelhaE', 0.005, None, False)
    m.shapes[-1].bone = 'orelhaD'
    m.ball((-0.03, 0.203, 0.144), (0.006, 0.011, 0.01), 'orelhaE', 0.005)
    for s, e in lados:
        m.cone((s * 0.025, 0.145, 0.082), (s * 0.032, 0.09, 0.073), 0.021, 0.0125, 'pernaF' + e, 0.014)
        m.cone((s * 0.032, 0.088, 0.073), (s * 0.031, 0.026, 0.094), 0.0115, 0.0085, 'canelaF' + e, 0.007)
        m.cone((s * 0.031, 0.02, 0.096), (s * 0.031, 0.011, 0.11), 0.0095, 0.0095, 'pataF' + e, 0.006)
        m.ball((s * 0.027, 0.135, -0.07), (0.022, 0.034, 0.034), 'pernaT' + e, 0.014, euler(-15))
        m.cone((s * 0.032, 0.115, -0.06), (s * 0.036, 0.098, -0.048), 0.023, 0.017, 'pernaT' + e, 0.01)
        m.cone((s * 0.036, 0.096, -0.048), (s * 0.032, 0.05, -0.1), 0.016, 0.009, 'canelaT' + e, 0.007)
        m.cone((s * 0.032, 0.048, -0.103), (s * 0.032, 0.014, -0.087), 0.0095, 0.009, 'pataT' + e, 0.006)
        m.cone((s * 0.032, 0.011, -0.085), (s * 0.032, 0.0095, -0.06), 0.0095, 0.0095, 'dedosT' + e, 0.006)
        for leg, z in (('pataF', 0.114), ('dedosT', -0.055)):
            for k in (-1, 0, 1): m.cone((s * 0.031 + k * 0.006, 0.01, z - 0.006), (s * 0.031 + k * 0.0075, 0.007, z + 0.006), 0.0055, 0.005, leg + e, 0.003)
    m.chain([(0, 0.156, -0.1), (0, 0.137, -0.18), (0, 0.116, -0.25), (0, 0.1, -0.31)], [0.02, 0.0125, 0.0095, 0.007], ['cauda1', 'cauda2', 'cauda3'], 0.014)
    m.box((0, -0.05, 0), (0.3, 0.05, 0.6), 'corpo', 0.001, None, 0.0, cut=True)
    m.stain('pele', claro, ragged(any_of(lambda p: 0.122 - p[:, 1] - np.clip(np.abs(p[:, 0]) - 0.022, 0, 1) * 4 - np.clip(-p[:, 2] - 0.11, 0, 1) * 4, inside(brush((0, 0.16, 0.13), (0.026, 0.035, 0.03)), brush((0, 0.2, 0.165), (0.05, 0.02, 0.045)))), 3, 0.03, 0.004))
    faixas = [brush((0, 0.19, z), (0.05, 0.034, 0.0062)) for z in (-0.095, -0.07, -0.045, -0.02, 0.005, 0.03)]
    m.stain('pele', risca, both_of(inside(*faixas), lambda p: p[:, 1] - 0.158 + 0.006 * np.sin(p[:, 2] * 500)))
    m.stain('pele', mascara, inside(*pair(brush((0.021, 0.2115, 0.174), (0.0135, 0.0125, 0.019), euler(0, 0, -25)))))
    m.stain('pele', mascara, any_of(lambda p: -0.272 - p[:, 2], inside(*pair(brush((0.034, 0.203, 0.144), (0.008, 0.016, 0.014))))))
    body = m.mesh(3100, fine=4)
    j = Massa(0.0026, 0.008)
    j.on('pele', claro)
    j.cone((0, 0.189, 0.166), (0, 0.1845, 0.204), 0.0125, 0.006, 'mandibula', 0.008)
    body.join(j.mesh(140, fine=8))
    body.sphere((0, 0.1965, 0.2205), (0.0072, 0.006, 0.006), 'EyeBlack', 'cabeca', euler(-14), 5, 9)
    olho(body, (0.0195, 0.2125, 0.1765), 0.0078, 'BruteDark', 'cabeca', 32, -4, mascara, 0.28, 10, (0.5, 0.5), gleam=1.5)
    for s, e in lados:
        for leg, z, size in (('pataF', 0.119, 0.016), ('dedosT', -0.05, 0.009)):
            for k in (-1, 0, 1): body.spike((s * 0.031 + k * 0.0075, 0.0075, z), (s * 0.031 + k * 0.009, 0.0025, z + size), 0.0026, 'CharLeatherDark', leg + e, 4, (0, 0.002, 0), steps=2)
        for k in (-1, 0, 1): body.spike((s * 0.01, 0.1935 + 0.002 * k, 0.213), (s * 0.034, 0.194 + 0.007 * k, 0.209), 0.0007, mascara, 'cabeca', 3, steps=1)
    f.part('Corpo', body)


def movimentos(f):
    def extra(clip, t):
        if clip == 'parado': return dict(cabeca=(0, 16 * onda(t, 2, 0.1), 0), orelhaE=(0, 12 * onda(t, 3), 0), cauda1=(-8, 0, 0))
        if clip == 'andar': return dict(cauda1=(26, 0, 0), cauda2=(14, 0, 0))
        if clip == 'correr': return dict(cauda1=(30, 0, 0), cauda2=(10, 0, 0))
        if clip == 'descansar': return dict(pescoco=(16, 24, 0), cabeca=(10, 10, 8), cauda1=(-6, 30, 0), cauda2=(4, 38, 0), cauda3=(6, 38, 0))
        if clip == 'morto': return dict(cauda1=(0, 20, 0))
        return {}

    solto = quadrupede(f, dict(perna=0.14, anda=1.0, corre=5.0, passo=1.75, salto=4.3, calma=3.0, extra=extra))

    lift = [0.0]

    def em_pe(t, up=1.0):
        b = onda(t, 3)
        turn = dict(quadril=(4, 0, 0), peito=(5 + b, 0, 0), pescoco=(38, 0, 0), cabeca=(36, 0, 0), cauda1=vec(56 + lift[0], 0, 0), cauda2=(-18, 0, 0), cauda3=(-14, 0, 0))
        pose = Pose((0, 0.052, -0.095), {**turn, 'corpo': (-80, 0, 0)}, dict(TE=(-0.006, 0, 0.004), TD=(0.006, 0, 0.004)))
        for s, e in lados: ancora(f, pose, 'F' + e, (s * 0.019, 0.196 + 0.002 * b, -0.032), 84)
        return pose

    def sentinela(t):
        pose = em_pe(t)
        stops = [(0, 0), (0.1, 0), (0.17, 48), (0.38, 52), (0.46, -8), (0.56, -8), (0.64, -56), (0.86, -50), (0.94, 0), (1, 0)]
        for (a, u), (b, v) in zip(stops, stops[1:]):
            if a <= t <= b: yaw = u + (v - u) * ease((t - a) / (b - a))
        nod = 3 * onda(t, 4)
        pose.turns['pescoco'] = vec(38, 0, -yaw * 0.35)
        pose.turns['cabeca'] = vec(36 + nod, yaw * 0.7, 0)
        pose.turns['corpo'] = vec(-80 + 0.8 * onda(t, 2), yaw * 0.08, 0)
        return pose

    alto = rabo(f, em_pe(0), ['cauda1', 'cauda2', 'cauda3'], 0, 1, 60)
    lift[0] = alto.turns['cauda1'][0] - 56
    f.clip('levantar', 0.5, keyed([(0, solto), (0.1, soma(solto, corpo=(6, 0, 0), cabeca=(10, 0, 0))), (0.38, soma(alto, corpo=(-6, 0, 0)), quick), (0.5, alto)], 0.5, 14))
    ciclo(f, 'sentinela', 7.0, 64, sentinela)
    grita = soma(alto, corpo=(-5, 0, 0), pescoco=(-10, 0, 0), cabeca=(-18, 0, 0), mandibula=(26, 0, 0))
    f.clip('avisar', 1.1, keyed([(0, alto), (0.1, grita, quick), (0.22, alto), (0.36, grita, quick), (0.5, alto), (0.64, grita, quick), (0.82, alto), (1.1, alto)], 1.1, 30))

    apelido(f, 'sentinela', 'vigiar')

    def cavar(t):
        a = onda(t, 2)
        pose = Pose((0, -0.022, 0.004), dict(corpo=(13, 0, 0), quadril=(-8, 0, 0), peito=(6, 3 * a, 0), pescoco=(26, 4 * a, 0), cabeca=(6 + 3 * onda(t, 4), 0, 4 * a), cauda1=(34, 9 * a, 0), cauda2=(10, 8 * a, 0)))
        for e, shift in (('E', 0), ('D', 0.25)):
            u = t * 2 + shift * 2
            pose.feet['F' + e] = vec(0, 0.018 * max(0, onda(u)), 0.018 * onda(u, 1, 0.25) + 0.012)
            pose.pitch['F' + e] = 16 + 22 * onda(u, 1, 0.4)
        return pose

    ciclo(f, 'cavar', 0.5, 24, cavar)


if __name__ == '__main__':
    f = bicho('suricato', esculpe)
    movimentos(f)
    fim(f, receita=dict(macio=0.0045, fio=520, forca=0.34, pernas=0.1), head=((0, 0.2, 0.165), 0.065), gap=0.42, mostra=(('sentinela', 0.25), ('avisar', 0.11)))
