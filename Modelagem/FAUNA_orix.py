from FAUNA_areia import *

pelo, claro, preto, chifre, sombra = 'StoneDust', 'ClothWhite', 'ClothBlack', 'CharStrap', 'KhakiLight'


def esculpe(f):
    f.bone('corpo', (0, 1.02, 0))
    f.bone('quadril', (0, 1.05, -0.26), 'corpo')
    f.bone('peito', (0, 1.02, 0.2), 'corpo')
    f.bone('pescoco', (0, 1.12, 0.48), 'peito')
    f.bone('pescoco2', (0, 1.28, 0.66), 'pescoco')
    f.bone('cabeca', (0, 1.44, 0.8), 'pescoco2')
    f.bone('mandibula', (0, 1.39, 0.87), 'cabeca')
    f.bone('orelhaE', (-0.07, 1.5, 0.79), 'cabeca', True)
    f.bone('cauda1', (0, 1.12, -0.64), 'quadril')
    f.bone('cauda2', (0, 0.88, -0.72), 'cauda1')
    patas(f, ((0.125, 1.0, 0.38), (0.12, 0.49, 0.4), (0.12, 0.12, 0.4), 0.43), ((0.11, 1.06, -0.4), (0.15, 0.75, -0.33), (0.12, 0.5, -0.58), -0.5))
    m = Massa(0.0135, 0.05)
    m.on('pele', pelo)
    m.ball((0, 1.0, 0.33), (0.175, 0.265, 0.26), 'peito', 0.08)
    m.ball((0, 1.19, 0.28), (0.085, 0.09, 0.2), 'peito', 0.08)
    m.ball((0, 0.99, 0.0), (0.198, 0.235, 0.38), 'corpo', 0.08)
    m.ball((0, 1.05, -0.38), (0.168, 0.2, 0.25), 'quadril', 0.08)
    m.chain([(0, 1.08, 0.46), (0, 1.27, 0.66), (0, 1.44, 0.8)], [0.19, 0.125, 0.086], ['pescoco', 'pescoco2'], 0.08)
    m.ball((0, 1.475, 0.86), (0.073, 0.08, 0.095), 'cabeca', 0.04)
    m.cone((0, 1.455, 0.91), (0, 1.315, 1.1), 0.068, 0.045, 'cabeca', 0.04)
    m.ball((0, 1.305, 1.105), (0.046, 0.04, 0.045), 'cabeca', 0.03)
    m.cone((0.035, 1.53, 0.88), (0.066, 1.495, 0.94), 0.022, 0.02, 'cabeca', 0.02, True)
    for s, e in lados:
        m.ball((s * 0.12, 1.02, 0.36), (0.075, 0.2, 0.13), 'pernaF' + e, 0.05, euler(-10))
        m.cone((s * 0.125, 0.9, 0.35), (s * 0.12, 0.5, 0.395), 0.08, 0.046, 'pernaF' + e, 0.04)
        m.ball((s * 0.12, 0.49, 0.402), (0.046, 0.06, 0.05), 'canelaF' + e, 0.02)
        m.cone((s * 0.12, 0.47, 0.4), (s * 0.12, 0.14, 0.395), 0.036, 0.03, 'canelaF' + e, 0.02)
        m.ball((s * 0.12, 0.125, 0.4), (0.04, 0.042, 0.042), 'canelaF' + e, 0.015)
        m.cone((s * 0.12, 0.11, 0.405), (s * 0.12, 0.07, 0.425), 0.034, 0.036, 'pataF' + e, 0.015)
        m.ball((s * 0.11, 1.0, -0.4), (0.095, 0.2, 0.165), 'pernaT' + e, 0.06, euler(-14))
        m.cone((s * 0.13, 0.9, -0.36), (s * 0.15, 0.75, -0.335), 0.115, 0.078, 'pernaT' + e, 0.05)
        m.cone((s * 0.15, 0.76, -0.335), (s * 0.12, 0.51, -0.565), 0.078, 0.042, 'canelaT' + e, 0.03)
        m.ball((s * 0.12, 0.5, -0.583), (0.04, 0.058, 0.045), 'canelaT' + e, 0.02)
        m.cone((s * 0.12, 0.48, -0.575), (s * 0.12, 0.14, -0.53), 0.037, 0.031, 'pataT' + e, 0.02)
        m.ball((s * 0.12, 0.125, -0.527), (0.039, 0.042, 0.042), 'pataT' + e, 0.015)
        m.cone((s * 0.12, 0.11, -0.522), (s * 0.12, 0.07, -0.505), 0.034, 0.036, 'dedosT' + e, 0.015)
    m.on('casco', 'Soot')
    for s, e in lados:
        for bone, z in (('pataF', 0.43), ('dedosT', -0.5)):
            for d in (-1, 1):
                m.cone((s * 0.12 + d * 0.016, 0.075, z), (s * 0.12 + d * 0.02, 0.018, z + 0.035), 0.026, 0.028, bone + e, 0.008)
                m.ball((s * 0.12 + d * 0.019, 0.018, z), (0.027, 0.022, 0.045), bone + e, 0.01)
    m.box((0, -0.08, 0), (0.6, 0.08, 1.2), 'corpo', 0.001, None, 0.0, cut=True)
    m.on('pele')
    m.ball((0.066, 1.48, 0.925), (0.022, 0.021, 0.026), 'cabeca', 0.016, None, True, True)
    m.cone((0.024, 1.335, 1.14), (0.042, 1.35, 1.11), 0.006, 0.005, 'cabeca', 0.006, True, True)
    m.on('crina', preto)
    crina(m, [(0, 1.545, 0.76), (0, 1.4, 0.66), (0, 1.3, 0.5), (0, 1.285, 0.3)], 0.026, (0, 0.02, -0.018), 0.05, ['pescoco2', 'pescoco', 'peito'], 0.02, 12, 4, 0.3)
    m.chain([(0, 1.14, -0.6), (0, 1.0, -0.7), (0, 0.86, -0.725)], [0.04, 0.022, 0.024], ['cauda1', 'cauda2'], 0.03)
    for i in range(6):
        a = math.tau * i / 6
        m.cone((0, 0.88, -0.723), (math.sin(a) * 0.045, 0.5 - 0.04 * (i % 2), -0.74 + math.cos(a) * 0.045), 0.03, 0.007, 'cauda2', 0.02)
    flank = lambda p: 0.045 - np.abs(p[:, 1] - 0.865 - 0.35 * np.clip(p[:, 2] - 0.2, 0, 1) - 0.25 * np.clip(-p[:, 2] - 0.2, 0, 1))
    leg = lambda p: np.abs(p[:, 0]) - 0.09
    m.stain('pele', claro, any_of(lambda p: 0.855 - p[:, 1] - 0.35 * np.clip(p[:, 2] - 0.2, 0, 1) + 0.25 * np.clip(-p[:, 2] - 0.2, 0, 1), inside(brush((0, 1.4, 0.96), (0.16, 0.16, 0.2)))))
    m.stain('pele', preto, both_of(flank, lambda p: 0.44 - np.abs(p[:, 2] + 0.02)))
    m.stain('pele', preto, both_of(any_of(both_of(lambda p: p[:, 1] - 0.56, lambda p: 0.84 - p[:, 1], lambda p: p[:, 2] - 0.2), both_of(lambda p: p[:, 1] - 0.56, lambda p: 0.9 + 0.3 * (p[:, 2] + 0.5) - p[:, 1], lambda p: -0.22 - p[:, 2])), lambda p: np.abs(p[:, 0]) - 0.055))
    for bone, z in (('F', 0.37), ('T', -0.55)): m.stain('pele', preto, inside(*pair(brush((0.12, 0.3, z + 0.05), (0.022, 0.1, 0.03)))))
    m.stain('pele', preto, any_of(inside(brush((0, 1.42, 1.04), (0.042, 0.12, 0.07), euler(-38))), inside(*pair(stroke((0.05, 1.56, 0.9), (0.066, 1.47, 0.93), 0.022, 0.026), stroke((0.066, 1.47, 0.93), (0.06, 1.36, 0.95), 0.026, 0.02))), inside(brush((0, 1.555, 0.87), (0.06, 0.03, 0.05)))))
    body = m.mesh(3500, fine=9)
    j = Massa(0.008, 0.02)
    j.on('pele', claro)
    j.cone((0.032, 1.395, 0.89), (0.014, 1.285, 1.065), 0.032, 0.024, 'mandibula', 0.02, True)
    j.ball((0, 1.272, 1.08), (0.032, 0.022, 0.032), 'mandibula', 0.02)
    body.join(j.mesh(200, fine=9))
    body.sphere((0, 1.315, 1.143), (0.034, 0.024, 0.018), 'Soot', 'cabeca', euler(20), 5, 9)
    olho(body, (0.06, 1.48, 0.925), 0.0225, 'CharLeatherDark', 'cabeca', 62, 0, preto, 0.3, 8, (0.52, 0.34), gleam=1.3)
    for s, e in lados:
        base, tip = vec(s * 0.034, 1.545, 0.845), vec(s * 0.135, 2.28, 0.46)
        path, size = [], []
        for i in range(19):
            t = i / 18
            path.append(mix(base, tip, t) + vec(0, 0.035, 0.03) * math.sin(math.pi * t))
            size.append((0.0265 * (1 - t) ** 0.7 + 0.003) * (1.1 if i % 2 and i < 13 else 0.95))
        body.tube(path, size, lambda p: chifre if p[1] < 2.05 else 'AshBark', 'cabeca', 7, 40)
        concha(body, (s * 0.066, 1.495, 0.79), (s * 0.19, 1.6, 0.735), 0.042, 0.6, (s * 0.35, -0.25, 1), pelo, claro, 'orelha' + e, 0.62, 0.01, 7, 5, 0.04)
        body.spike((s * 0.13, 1.545, 0.767), (s * 0.196, 1.605, 0.73), 0.012, preto, 'orelha' + e, 5, steps=2)
    f.part('Corpo', body)


def movimentos(f):
    base = dict(pescoco=(0, 0, 0), mandibula=(2, 0, 0))

    def extra(clip, t):
        flick = dict(orelhaE=(0, 22 * max(0, onda(t, 3)), 0), orelhaD=(0, -22 * max(0, onda(t, 3, 0.35)), 0))
        if clip == 'parado': return dict(**flick, cauda1=(0, 0, 14 * onda(t, 2)), cauda2=(0, 0, 20 * onda(t, 2, -0.12)))
        if clip == 'andar': return dict(pescoco=(4, 0, 0), pescoco2=(3 * onda(t, 2), 0, 0))
        if clip == 'correr': return dict(pescoco=(8, 0, 0), pescoco2=(-6, 0, 0), cabeca=(4, 0, 0), orelhaE=(-24, 0, 0), orelhaD=(-24, 0, 0), cauda1=(34, 0, 0), cauda2=(20, 0, 0))
        if clip == 'comer': return flick
        if clip == 'descansar': return dict(mandibula=(4 + 4 * onda(t, 6), 5 * onda(t, 6, 0.25), 0), pescoco=(-6, 0, 0), cauda1=(24, 0, 0), cauda2=(30, 0, 0), **flick)
        if clip == 'morto': return dict(pescoco=(0, 0, 2), cabeca=(-4, 0, 2))
        return {}

    solto = quadrupede(f, dict(perna=0.95, anda=1.5, corre=10.0, passo=1.45, salto=3.7, base=base, extra=extra, casco=True, grossura=0.055, calma=4.6, jarrete=-0.3, mira=30, dobra=(60, 28)))
    pe = dict(FE=(-0.03, 0, 0.12), FD=(0.03, 0, 0.0), TE=(0, 0, -0.04), TD=(0, 0, 0.08))
    mira = Pose((0, -0.14, -0.1), dict(corpo=(4, 0, 0), peito=(6, 0, 0), quadril=(-6, 0, 0), pescoco=(44, 0, 0), pescoco2=(30, 0, 0), cabeca=(38, 0, 0), orelhaE=(-34, 0, 0), orelhaD=(-34, 0, 0), cauda1=(30, 0, 0)), pe)
    espeta = Pose((0, -0.08, 0.34), dict(corpo=(-4, 0, 0), peito=(-4, 0, 0), quadril=(2, 0, 0), pescoco=(42, 0, 0), pescoco2=(26, 0, 0), cabeca=(36, 0, 0), mandibula=(8, 0, 0), orelhaE=(-40, 0, 0), orelhaD=(-40, 0, 0), cauda1=(50, 0, 0), cauda2=(20, 0, 0)), dict(FE=(-0.03, 0, 0.42), FD=(0.03, 0, 0.3), TE=(0, 0, 0.0), TD=(0, 0, 0.14)))
    ergue = soma(espeta, pescoco=(-46, 0, 0), pescoco2=(-26, 0, 0), cabeca=(-20, 0, 14), corpo=(-4, 0, 0))
    f.clip('atacar', 1.2, keyed([(0, solto), (0.38, mira, quick), (0.5, mira), (0.62, espeta, heavy), (0.76, ergue, quick), (0.88, ergue), (1.2, solto)], 1.2, 30))

    def raspar(t):
        on = ease(min(1, t * 6, (1 - t) * 6))
        pose = blend(solto, mira, on)
        u = onda(t, 3)
        pose.feet['FD'] = pose.feet.get('FD', vec(0, 0, 0)) + vec(0, 0.14 * max(0, u), -0.17 * onda(t, 3, 0.25)) * on
        pose.pitch['FD'] = 42 * max(0, u) * on
        pose.turns['cabeca'] = pose.turns['cabeca'] + vec(0, 0, 9 * onda(t, 2) * on)
        return pose

    f.clip('raspar', 2.1, [raspar(i / 50) for i in range(51)])
    apelido(f, 'raspar', 'avisar')


if __name__ == '__main__':
    f = bicho('orix', esculpe)
    movimentos(f)
    fim(f, receita=dict(macio=0.011, fio=150, forca=0.22, pernas=0.8), head=((0, 1.55, 0.88), 0.42), mostra=(('comer', 0), ('atacar', 0.53)))
