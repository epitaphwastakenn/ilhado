from FAUNA_areia import *

fogo, sol, azul, mar, ventre, listra = 'BruteLight', 'Gold', 'ClothBlue', 'LabTeal', 'DuneLight', 'ClothNavy'


def esculpe(f):
    f.bone('corpo', (0, 0.072, 0))
    f.bone('quadril', (0, 0.07, -0.05), 'corpo')
    f.bone('peito', (0, 0.076, 0.045), 'corpo')
    f.bone('pescoco', (0, 0.086, 0.115), 'peito')
    f.bone('cabeca', (0, 0.108, 0.158), 'pescoco')
    f.bone('mandibula', (0, 0.1, 0.17), 'cabeca')
    f.bone('golaE', (-0.018, 0.102, 0.142), 'pescoco', True)
    f.bone('golaC', (0, 0.118, 0.142), 'pescoco')
    f.bone('cauda1', (0, 0.07, -0.125), 'quadril')
    f.bone('cauda2', (0, 0.06, -0.205), 'cauda1')
    f.bone('cauda3', (0, 0.046, -0.285), 'cauda2')
    f.bone('cauda4', (0, 0.032, -0.365), 'cauda3')
    patas(f, ((0.036, 0.078, 0.082), (0.084, 0.098, 0.064), (0.1, 0.022, 0.09), 0.1), ((0.03, 0.072, -0.085), (0.083, 0.104, -0.05), (0.098, 0.03, -0.108), -0.085), False)
    m = Massa(0.0038, 0.014)
    m.on('pele', azul)
    m.ball((0, 0.077, 0.07), (0.046, 0.036, 0.055), 'peito', 0.018)
    m.ball((0, 0.07, 0.0), (0.054, 0.035, 0.085), 'corpo', 0.018)
    m.ball((0, 0.07, -0.085), (0.039, 0.032, 0.05), 'quadril', 0.018)
    m.cone((0, 0.083, 0.11), (0, 0.108, 0.158), 0.03, 0.025, 'pescoco', 0.016)
    m.ball((0, 0.12, 0.18), (0.034, 0.024, 0.034), 'cabeca', 0.012)
    m.ball((0.022, 0.113, 0.175), (0.0165, 0.016, 0.024), 'cabeca', 0.01, None, True)
    m.cone((0, 0.115, 0.2), (0, 0.108, 0.24), 0.0225, 0.0125, 'cabeca', 0.014)
    m.cone((0.018, 0.1355, 0.172), (0.0225, 0.132, 0.2), 0.008, 0.007, 'cabeca', 0.008, True)
    for s, e in lados:
        m.cone((s * 0.034, 0.078, 0.082), (s * 0.084, 0.098, 0.064), 0.0165, 0.012, 'pernaF' + e, 0.01)
        m.cone((s * 0.084, 0.098, 0.064), (s * 0.1, 0.025, 0.089), 0.0115, 0.0085, 'canelaF' + e, 0.006)
        m.cone((s * 0.1, 0.016, 0.092), (s * 0.102, 0.009, 0.108), 0.0095, 0.009, 'pataF' + e, 0.006)
        m.cone((s * 0.03, 0.073, -0.085), (s * 0.083, 0.104, -0.05), 0.022, 0.0165, 'pernaT' + e, 0.012)
        m.cone((s * 0.083, 0.104, -0.05), (s * 0.098, 0.032, -0.105), 0.0155, 0.0095, 'canelaT' + e, 0.006)
        m.cone((s * 0.098, 0.027, -0.107), (s * 0.099, 0.012, -0.092), 0.0095, 0.009, 'pataT' + e, 0.006)
        m.cone((s * 0.099, 0.009, -0.09), (s * 0.101, 0.008, -0.07), 0.009, 0.0085, 'dedosT' + e, 0.005)
        for leg, x, z in (('pataF', 0.102, 0.106), ('dedosT', 0.101, -0.073)):
            for k in range(-2, 3):
                way = euler(0, s * 8 + k * 24) @ vec(0, 0, 1)
                size = 0.027 - 0.003 * abs(k)
                m.cone((s * x, 0.008, z), vec(s * x, 0.0055, z) + way * size, 0.0052, 0.0036, leg + e, 0.004)
    m.chain([(0, 0.071, -0.115), (0, 0.06, -0.205), (0, 0.046, -0.285), (0, 0.032, -0.365), (0, 0.014, -0.45)], [0.029, 0.0205, 0.0145, 0.0095, 0.004], ['cauda1', 'cauda2', 'cauda3', 'cauda4'], 0.014)
    m.box((0, -0.05, 0), (0.3, 0.05, 0.6), 'corpo', 0.001, None, 0.0, cut=True)
    m.stain('pele', mar, ragged(both_of(lambda p: 0.03 - p[:, 2] - 0.2 * np.abs(p[:, 0]), lambda p: -0.05 - p[:, 2]), 4, 0.05, 0.008))
    m.stain('pele', listra, both_of(lambda p: -0.14 - p[:, 2], lambda p: 0.0095 - np.abs(((p[:, 2] / 0.048) % 1) - 0.5) * 0.048))
    m.stain('pele', fogo, ragged(both_of(lambda p: p[:, 2] - 0.04 + 0.3 * np.abs(p[:, 0]), lambda p: 0.047 - np.abs(p[:, 0]) + 0.1 * np.clip(p[:, 2] - 0.12, 0, 1)), 5, 0.05, 0.008))
    m.stain('pele', 'CrabRed', ragged(both_of(lambda p: p[:, 2] - 0.15, lambda p: p[:, 1] - 0.118), 6, 0.03, 0.004))
    dots = [brush((0.0, 0.11, 0.055 - 0.032 * i), (0.0085, 0.02, 0.0085)) for i in range(5)] + pair(*[brush((0.03 + 0.006 * (i % 2), 0.092, 0.04 - 0.032 * i), (0.0085, 0.018, 0.0075)) for i in range(4)])
    m.stain('pele', sol, inside(*dots))
    m.stain('pele', ventre, lambda p: 0.05 - p[:, 1] - np.clip(np.abs(p[:, 0]) - 0.04, 0, 1) * 9 - np.clip(-p[:, 2] - 0.1, 0, 1) * 0.6 + np.clip(p[:, 2] - 0.12, 0, 1) * 0.55)
    body = m.mesh(2700, fine=6)
    j = Massa(0.0028, 0.01)
    j.on('pele', ventre)
    j.ball((0, 0.1, 0.182), (0.027, 0.009, 0.026), 'mandibula', 0.01)
    j.cone((0, 0.0995, 0.19), (0, 0.098, 0.231), 0.0185, 0.01, 'mandibula', 0.012)
    j.box((0, 0.1185, 0.2), (0.05, 0.012, 0.07), 'mandibula', 0.002, None, 0.002, cut=True)
    j.stain('pele', 'CharMouth', lambda p: p[:, 1] - 0.1045)
    body.join(j.mesh(200, fine=8))
    olho(body, (0.0245, 0.1265, 0.19), 0.0105, sol, 'cabeca', 58, -4, 'CrabRed', 0.28, 8, (0.4, 0.4), gleam=1.4)
    for i in range(13):
        a = math.radians(-132 + 264 * i / 12)
        bone = 'golaC' if abs(a) < math.radians(38) else 'golaE' if a < 0 else 'golaD'
        way = vec(math.sin(a), math.cos(a), 0)
        base = vec(0, 0.106, 0.146) + way * (0.021, 0.0175, 0)
        size = 0.062 if i % 2 == 0 else 0.043
        tip = base + way * size + vec(0, 0, -0.03)
        side = unit(np.cross(way, (0, 0, 1)))
        grid = []
        for k, w in enumerate((0.0105, 0.0125, 0.0085, 0.0012)):
            mid = mix(base, tip, k / 3) + vec(0, 0, 0.004 * math.sin(math.pi * k / 3))
            grid.append([mid + side * w, mid + vec(0, 0, 0.0035 * (1 - k / 3)), mid - side * w])
        body.sheet(grid, lambda u, v: sol if u < 0.6 else fogo, bone, 0.0042, 60, fogo)
    for i in range(9):
        z = 0.1 - 0.027 * i
        spot, n = onto(m, (0, 0.07, z), (0, 1, 0), -0.002, 0.2)
        body.spike(spot, spot + (0, 0.017 - 0.001 * i, -0.011), 0.0055, fogo if i < 4 else sol, 'peito' if z > 0.03 else 'corpo' if z > -0.06 else 'quadril', 5, steps=2, flat=0.5)
    f.part('Corpo', body)


def movimentos(f):
    def extra(clip, t):
        wave = lambda a, k=0: a * onda(t, 1, -0.1 * k)
        if clip == 'parado':
            look = ease(max(0, min(1, 3 * onda(t))))
            return dict(pescoco=(-8, 0, 0), cabeca=(4, 20 * look, 10 * look), golaE=(0, -10, 0), golaD=(0, 10, 0), cauda1=(4, 0, 0))
        if clip == 'andar': return dict(corpo=(0, 9 * onda(t, 1, 0.1), 0), peito=(0, 9 * onda(t, 1, 0.05), 0), quadril=(0, -12 * onda(t, 1, 0.05), 0), pescoco=(-4, -12 * onda(t, 1, 0.05), 0), cauda1=(6, wave(14, 0), 0), cauda2=(0, wave(18, 1), 0), cauda3=(0, wave(20, 2), 0), cauda4=(0, wave(20, 3), 0))
        if clip == 'descansar': return dict(pescoco=(6, 0, 0), cabeca=(6, 0, 0), cauda1=(6, 24, 0), cauda2=(4, 26, 0), cauda3=(4, 28, 0), cauda4=(4, 26, 0), golaE=(0, -24, 0), golaD=(0, 24, 0), golaC=(-24, 0, 0))
        return {}

    solto = quadrupede(f, dict(perna=0.1, anda=0.9, corre=5.0, passo=1.5, salto=3.0, calma=4.2, extra=extra, fases=dict(TE=0.0, FE=0.5, TD=0.5, FD=0.0), mira=26, grossura=0.14, assenta=0.0, verga=1.0, dobra=(40, 26)))
    f.clips = [c for c in f.clips if c[0] not in ('correr', 'descansar')]
    stride = 0.52

    def em_pe(t):
        a, b = onda(t, 1, 0.05), onda(t, 2, 0.1)
        pose = Pose((0.006 * a, 0.062 + 0.008 * b, -0.055), dict(corpo=(-52 + 2 * b, 7 * a, 5 * a), peito=(-4, -6 * a, 0), quadril=(8, 9 * a, 0), pescoco=(22 - 2 * b, 0, 0), cabeca=(26, 0, -4 * a), mandibula=(16, 0, 0), cauda1=(38, 12 * a, 0), cauda2=(18, 16 * onda(t, 1, -0.08), 0), cauda3=(12, 18 * onda(t, 1, -0.16), 0), cauda4=(8, 20 * onda(t, 1, -0.24), 0), golaE=(0, 42, 0), golaD=(0, -42, 0), golaC=(38, 0, 0)))
        for s, e in lados:
            pose.feet['F' + e] = vec(-s * 0.018, 0.098 + 0.012 * s * a, -0.068)
            pose.pitch['F' + e] = 60
            pose.feet['T' + e] = vec(-s * 0.05, 0, 0.0)
        return pose

    f.clip('correr', stride / 5.0, marcha(20, dict(TE=0.0, TD=0.5), 0.3, stride, 0.055, 70, em_pe, 0.01), True, stride)
    drop = pontos(f, Pose(), ('corpo', 'peito', 'quadril'))[:, 1].min() - 0.002

    def deita(t):
        b = onda(t, 2)
        return Pose((0, -drop + 0.0015 * b, 0), {n: vec(*e) for n, e in {**extra('descansar', t), 'peito': (-3 + b, 0, 0), 'cauda1': (5, 24, 0), 'cauda2': (4, 26, 0), 'cauda3': (4, 28, 0), 'cauda4': (4, 26, 0)}.items()}, dict(FE=(-0.012, 0, 0.012), FD=(0.012, 0, -0.01), TE=(-0.012, 0, 0.0), TD=(0.012, 0, -0.02)))

    ciclo(f, 'descansar', 4.4, 28, deita)

    def flexao(t):
        u = 0.5 - 0.5 * math.cos(math.tau * t * 4)
        on = ease(min(1, t * 7, (1 - t) * 6))
        pose = Pose((0, (0.024 * u - 0.016) * on, 0), dict(corpo=(-9 * u * on, 0, 0), peito=(-3 * u * on, 0, 0), pescoco=(-10 * on, 0, 0), cabeca=((6 - 10 * u) * on, 0, 0), mandibula=(12 * on, 0, 0), golaE=(0, 52 * on, 0), golaD=(0, -52 * on, 0), golaC=(48 * on, 0, 0), cauda1=(10 * on, 12 * onda(t, 2) * on, 0), cauda2=(8 * on, 14 * onda(t, 2, -0.1) * on, 0)))
        return pose

    f.clip('flexao', 2.6, [flexao(i / 64) for i in range(65)])


if __name__ == '__main__':
    f = bicho('lagarto_sol', esculpe)
    movimentos(f)
    fim(f, receita=dict(trato='escama', macio=0.007, fio=420, forca=0.22, escama=0.0075), head=((0, 0.115, 0.18), 0.085), mostra=(('correr', 0.2), ('flexao', 0.5)))
