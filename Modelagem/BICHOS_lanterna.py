from BICHOS_fundo import *

preto, azul = 'DeepBlack', 'DeepBlue'


def corpo_lanterna():
    body = Fundo('lanterna', legs=0, hip=1.12, knee=0.62, ankle=0.17, waist=1.24, chest=1.46, neck=1.74, top=2.3, shoulder=(0.215, 1.62, -0.02), elbow=(0.29, 1.2, -0.08), wrist=(0.315, 0.74, 0.05), stance=0.125)
    for s, e in lados:
        body.bone('coxa' + e, (s * 0.125, 1.1, 0.0), 'quadril')
        body.bone('canela' + e, (s * 0.15, 0.62, 0.13), 'coxa' + e)
        body.bone('pe' + e, (s * 0.15, 0.2, -0.13), 'canela' + e)
    body.bone('haste1', (0, 2.2, 0.13), 'cabeca')
    body.bone('haste2', (0, 2.5, 0.22), 'haste1')
    body.bone('haste3', (0, 2.63, 0.52), 'haste2')
    body.bone('isca', (0, 2.5, 0.8), 'haste3')
    for name, p in (('panoE', (-0.2, 1.62, -0.08)), ('panoD', (0.2, 1.62, -0.08)), ('panoT', (0, 1.66, -0.14)), ('panoF', (0, 1.6, 0.13))): body.bone(name, p, 'peito')
    return body


def cabeca(body, seed=1):
    neck = body.m['neck']
    P = lambda x, y, z: vec(x, neck + y, z)
    pile, glow = Pile(), Pile()
    m = Massa(0.0112, 0.03)
    m.on('pele', preto)
    m.ball(P(0, 0.29, -0.03), (0.245, 0.215, 0.265), 'cabeca', 0.05)
    m.ball(P(0, 0.285, 0.13), (0.225, 0.135, 0.17), 'cabeca', 0.08)
    m.ball(P(0, 0.19, -0.1), (0.24, 0.17, 0.19), 'cabeca', 0.06)
    m.cone(P(0.235, 0.19, 0.0), P(0.15, 0.225, 0.235), 0.05, 0.046, 'cabeca', 0.04, True)
    m.cone(P(0.15, 0.225, 0.235), P(0.0, 0.232, 0.3), 0.046, 0.05, 'cabeca', 0.04, True)
    m.cone(P(0, 0.49, -0.12), P(0, 0.42, 0.18), 0.045, 0.05, 'cabeca', 0.06)
    m.ball(P(0.16, 0.38, 0.13), (0.062, 0.056, 0.062), 'cabeca', 0.03, None, True)
    for x, y, z, r in ((0.2, 0.42, -0.05, 0.035), (0.14, 0.46, 0.03, 0.028), (0.24, 0.33, -0.08, 0.03), (0.08, 0.43, 0.16, 0.022), (0.21, 0.27, 0.12, 0.022)): m.ball(P(x, y, z), r, 'cabeca', 0.02, None, True)
    for s in (-1, 1): m.ball(P(s * 0.194, 0.39, 0.168), (0.038, 0.036, 0.036), 'cabeca', 0.012, cut=True)
    m.ball(P(0, 0.09, 0.14), (0.185, 0.125, 0.25), 'cabeca', 0.02, euler(-10), cut=True)
    m.cone(P(0, -0.12, -0.05), P(0, 0.16, -0.12), 0.09, 0.14, 'cabeca', 0.06)
    m.cone(P(0, -0.14, -0.045), P(0, 0.0, -0.06), 0.09, 0.09, 'peito', 0.03)
    m.stain('pele', azul, ragged(any_of(inside(brush(P(0, 0.47, 0.05), (0.13, 0.08, 0.26))), inside(*pair(brush(P(0.24, 0.3, -0.03), (0.05, 0.09, 0.12))))), seed, 0.1, 0.02))
    m.stain('pele', 'DeepMaw', ragged(both_of(inside(brush(P(0, 0.115, 0.15), (0.225, 0.12, 0.262), euler(-10))), lambda p: p[:, 2] + 0.06), seed + 1, 0.06, 0.008))
    m.stain('pele', 'CharMouth', inside(brush(P(0, 0.09, 0.14), (0.19, 0.13, 0.255), euler(-10))))
    pile.join(m.mesh(1900, fine=5.2))
    for s in (-1, 1): olho(pile, glow, P(s * 0.182, 0.386, 0.148), 0.038, euler(-4, s * 34), 'cabeca', 'RotPale', preto, tilt=s * 26, angry=s * 22, open_=0.34)
    random = sorte.Random(seed)
    for i in range(13):
        a = (i - 6) / 6 * 1.42
        p = P(math.sin(a) * 0.196, 0.205, 0.055 + math.cos(a) * 0.222)
        out = vec(math.sin(a), 0, math.cos(a))
        long = (0.17 if i % 3 == 0 else 0.11 if i % 3 == 1 else 0.07) * random.uniform(0.85, 1.12)
        pile.spike(p + (0, 0.012, 0), p + vec(0, -long, 0) + out * long * 0.16, 0.0145, 'Ice' if i % 3 else 'DeepPale', 'cabeca', 6, tuple(out * long * 0.14), 70, False, 3)
    j = Massa(0.0108, 0.03)
    j.on('pele', preto)
    J = P
    j.cone(J(0.235, 0.18, -0.04), J(0.225, 0.02, 0.17), 0.045, 0.054, 'mandibula', 0.03, True)
    j.cone(J(0.225, 0.02, 0.17), J(0.13, 0.03, 0.375), 0.054, 0.056, 'mandibula', 0.05, True)
    j.cone(J(0.13, 0.03, 0.375), J(0, 0.036, 0.43), 0.056, 0.06, 'mandibula', 0.05, True)
    j.ball(J(0, -0.035, 0.18), (0.215, 0.06, 0.225), 'mandibula', 0.05)
    j.ball(J(0, -0.07, 0.3), (0.12, 0.055, 0.09), 'mandibula', 0.05)
    j.ball(J(0, 0.085, 0.18), (0.192, 0.085, 0.22), 'mandibula', 0.02, cut=True)
    j.stain('pele', azul, ragged(lambda p: J(0, -0.045, 0)[1] - p[:, 1], 4, 0.09, 0.02))
    j.stain('pele', 'DeepMaw', ragged(both_of(inside(brush(J(0, 0.075, 0.18), (0.225, 0.078, 0.26))), lambda p: p[:, 1] - J(0, 0.025, 0)[1]), 3, 0.06, 0.008))
    j.stain('pele', 'CharMouth', inside(brush(J(0, 0.085, 0.18), (0.197, 0.09, 0.225))))
    pile.join(j.mesh(760, fine=5.5))
    for i in range(14):
        a = (i - 6.5) / 6.5 * 1.45
        p = J(math.sin(a) * 0.207, 0.06, 0.165 + math.cos(a) * 0.238)
        out = vec(math.sin(a), 0, math.cos(a))
        long = (0.2 if i % 3 == 1 else 0.13 if i % 3 == 0 else 0.08) * random.uniform(0.85, 1.12)
        pile.spike(p - (0, 0.012, 0), p + vec(0, long, 0) + out * long * 0.2, 0.0155, 'Ice' if i % 3 else 'DeepPale', 'mandibula', 6, tuple(out * long * 0.14), 70, False, 3)
    pile.sphere(P(0, 0.1, -0.07), (0.165, 0.13, 0.1), 'DeepMaw', 'cabeca', None, 6, 11)
    pile.sphere(P(0, 0.045, 0.0), (0.2, 0.075, 0.13), 'CharMouth', 'mandibula', None, 6, 12)
    pile.sphere(P(0, 0.05, -0.085), (0.205, 0.15, 0.075), preto, 'cabeca', None, 7, 12)
    glow.sphere(P(0, 0.105, 0.0), (0.045, 0.05, 0.05), 'DeepGlow', 'cabeca', None, 6, 10)
    for s in (-1, 1):
        a, b = P(s * 0.175, 0.2, -0.03), J(s * 0.165, 0.02, 0.0)
        both = lambda q, a=a, b=b: {'cabeca': np.clip((q[:, 1] - b[1]) / (a[1] - b[1]), 0, 1), 'mandibula': 1 - np.clip((q[:, 1] - b[1]) / (a[1] - b[1]), 0, 1)}
        pile.tube([a, mix(a, b, 0.33), mix(a, b, 0.66), b], [(0.045, 0.11), (0.034, 0.1), (0.034, 0.1), (0.045, 0.11)], 'DeepMaw', both, 8, 70, 1.0, (0, 0, 1))
    pile.sphere(J(0, 0.02, 0.17), (0.075, 0.026, 0.15), 'CharTongue', 'mandibula', euler(-4), 5, 9)
    for i in range(6):
        for s in (-1, 1):
            a = 0.24 + i * 0.27
            spot, n = onto(j, J(0, -0.005, 0.17), (s * math.sin(a), -0.18, math.cos(a)), 0.0, 0.5)
            glow.sphere(spot, (0.0115, 0.0115, 0.006), 'DeepGlow', 'mandibula', facing(n), 4, 7)
    for x, z, long, k in ((-0.09, 0.36, 0.13, 1), (0.0, 0.41, 0.19, 0), (0.1, 0.35, 0.11, 2), (-0.17, 0.24, 0.09, 1), (0.18, 0.25, 0.12, 0)):
        q = onto(j, J(x, 0.0, z), (0, -1, 0.15), -0.006, 0.3)[0]
        tip = q + vec(x * 0.12, -long, 0.03)
        pile.tube([q, mix(q, tip, 0.5) + (0, 0, 0.015), tip], [0.014, 0.0095, 0.006], preto, 'mandibula', 6)
        glow.sphere(tip, 0.0115, 'DeepGlow', 'mandibula', None, 4, 6)
    return m, pile, glow, P


def isca(pile, glow, body):
    a, b, c, d = (body.at(n) for n in ('haste1', 'haste2', 'haste3', 'isca'))
    def pesos(points):
        points = np.asarray(points, float)
        line = [a, b, c, d]
        best, index = None, None
        for i in range(3):
            v = line[i + 1] - line[i]
            t = np.clip((points - line[i]) @ v / (v @ v), 0, 1)
            far = np.linalg.norm(points - line[i] - t[:, None] * v, axis=1)
            if best is None: best, index = far, i + t
            else:
                near = far < best - 1e-6
                best, index = np.where(near, far, best), np.where(near, i + t, index)
        out = {}
        for i, n in enumerate(('haste1', 'haste2', 'haste3')): out[n] = np.clip(1 - np.abs(np.clip(index, 0.5, 2.5) - 0.5 - i), 0, 1)
        return out
    path = [a - (0, 0.06, 0.03), a, mix(a, b, 0.5) + (0, 0.02, -0.03), b, mix(b, c, 0.5) + (0, 0.04, 0), c, mix(c, d, 0.6) + (0, 0.02, 0.03), d + (0, 0.02, 0)]
    pile.tube(path, [0.05, 0.04, 0.03, 0.025, 0.021, 0.018, 0.0155, 0.018], preto, pesos, 7)
    for t in (1.5, 3.4, 5.2):
        i = int(t)
        q = mix(path[i], path[i + 1], t - i)
        pile.sphere(q, 0.029 - 0.002 * i, azul, pesos, None, 5, 8)
    pile.tube([d + (0, 0.045, 0), d + (0, 0.02, 0), d + (0, -0.02, 0), d + (0, -0.045, 0)], [0.026, 0.044, 0.05, 0.05], 'Rubber', 'isca', 9, 40)
    pile.tube([d + (0, -0.045, 0), d + (0, -0.062, 0)], [0.066, 0.066], 'Hazard', 'isca', 10, 30)
    pile.sphere(d + (0, -0.115, 0), (0.04, 0.056, 0.04), 'LureGlow', 'isca', None, 6, 9)
    for i in range(5):
        a_ = math.tau * i / 5
        o = vec(math.cos(a_), 0, math.sin(a_))
        pile.tube([d + o * 0.06 + (0, -0.06, 0), d + o * 0.066 + (0, -0.12, 0), d + o * 0.045 + (0, -0.178, 0), d + (0, -0.196, 0)], [0.0065] * 4, 'MetalLight', 'isca', 5, 60, 1.0, (0.2, 0.1, 1), False)
    ring = [d + (math.cos(math.tau * i / 10) * 0.067, -0.122, math.sin(math.tau * i / 10) * 0.067) for i in range(11)]
    pile.tube(ring, [0.0065] * 11, 'MetalLight', 'isca', 5, 60, 1.0, (0, 1, 0), False)
    for i in range(3):
        a_ = i * 2.1 + 0.4
        o = vec(math.cos(a_), 0, math.sin(a_))
        pile.tube([d + o * 0.03 + (0, 0.02, 0), d + o * 0.06 + (0, -0.03, 0), d + o * 0.058 + (0, -0.075, 0)], [0.018, 0.013, 0.005], preto, 'isca', 6)
    return pile


def tronco(body, seed=1):
    m = Massa(0.0118, 0.045)
    m.on('pele', preto)
    q = body.m
    m.ball((0, 1.55, -0.02), (0.185, 0.15, 0.125), 'peito', 0.05)
    m.ball((0, 1.62, -0.09), (0.15, 0.12, 0.1), 'peito', 0.05)
    m.ball((0, 1.34, 0.0), (0.105, 0.14, 0.085), 'tronco', 0.06)
    m.ball((0, 1.13, -0.005), (0.13, 0.085, 0.1), 'quadril', 0.05)
    m.cone((0.16, 1.625, -0.03), (0.05, 1.72, -0.04), 0.052, 0.055, 'peito', 0.05, True)
    for i in range(5):
        for s in (-1, 1): m.cone((s * 0.03, 1.6 - i * 0.055, 0.11 - i * 0.008), (s * (0.158 - 0.012 * i), 1.565 - i * 0.06, 0.02), 0.011, 0.011, 'peito' if i < 3 else 'tronco', 0.016)
    for i in range(7): m.ball((0, 1.68 - i * 0.082, -0.165 + 0.012 * i + 0.0008 * i * i), (0.03, 0.028, 0.03), 'peito' if i < 3 else 'tronco' if i < 6 else 'quadril', 0.025)
    for s, e in lados:
        a, b, c = body.at('braco' + e), body.at('antebraco' + e), body.at('mao' + e)
        m.ball(a, (0.064, 0.066, 0.064), 'braco' + e, 0.04)
        m.cone(a, b, 0.048, 0.034, 'braco' + e, 0.03)
        m.ball(b, 0.042, 'antebraco' + e, 0.02)
        m.cone(b, c, 0.037, 0.026, 'antebraco' + e, 0.02)
        m.ball(mix(b, c, 0.25), (0.043, 0.09, 0.046), 'antebraco' + e, 0.03)
        a, b, c = body.at('coxa' + e), body.at('canela' + e), body.at('pe' + e)
        m.cone(a, b, 0.082, 0.045, 'coxa' + e, 0.05)
        m.ball(mix(a, b, 0.35) + (0, 0, 0.0), (0.072, 0.14, 0.085), 'coxa' + e, 0.04)
        m.ball(b, 0.05, 'canela' + e, 0.02)
        m.cone(b, c, 0.046, 0.03, 'canela' + e, 0.02)
        m.ball(mix(b, c, 0.28) + (0, 0, -0.022), (0.043, 0.1, 0.047), 'canela' + e, 0.03)
        toe = vec(c[0], 0.045, 0.07)
        m.cone(c, toe, 0.033, 0.034, 'pe' + e, 0.02)
        m.ball(toe + (0, -0.008, 0.02), (0.052, 0.034, 0.05), 'pe' + e, 0.03)
    m.stain('pele', azul, ragged(inside(brush((0, 1.42, 0.1), (0.1, 0.24, 0.09))), seed, 0.09, 0.015))
    m.stain('pele', azul, ragged(any_of(*[lambda p, s=s: np.minimum(p[:, 0] * s - 0.2, 1.02 - p[:, 1]) for s in (-1, 1)]), seed + 2, 0.08, 0.03))
    return m


def garra(pile, body, s):
    e = 'E' if s < 0 else 'D'
    wrist, elbow = body.at('mao' + e), body.at('antebraco' + e)
    down = unit(wrist - elbow)
    ahead = unit(vec(0, 0, 1) - down * down[2])
    side = unit(np.cross(down, ahead)) * -s
    m = Massa(0.009, 0.02)
    m.on('pele', azul)
    m.cone(wrist - down * 0.03, wrist + down * 0.03, 0.027, 0.034, 'mao' + e, 0.02)
    m.ball(wrist + down * 0.07, (0.028, 0.055, 0.048), 'mao' + e, 0.03, np.stack([side, down, ahead], axis=1))
    tips = []
    for i, z in enumerate((0.036, 0.004, -0.03)):
        base = wrist + down * 0.1 + ahead * z
        d1 = unit(down + ahead * z * 5 + side * 0.12)
        d2 = unit(down + ahead * z * 4 - side * 0.35 + ahead * 0.1)
        one = base + d1 * 0.105
        two = one + d2 * 0.09
        m.cone(base, one, 0.0165, 0.0145, 'dedos' + e, 0.014)
        m.ball(one, 0.0175, 'dedos' + e, 0.006)
        m.cone(one, two, 0.0145, 0.012, 'dedos' + e, 0.004)
        tips.append((two, unit(d2 - side * 0.5)))
    base = wrist + down * 0.05 + ahead * 0.045
    one = base + unit(ahead + down * 0.6) * 0.07
    m.cone(base, one, 0.017, 0.013, 'mao' + e, 0.014)
    tips.append((one, unit(down + ahead * 0.5 - side * 0.3)))
    pile.join(m.mesh(560))
    for tip, d in tips: pile.spike(tip - d * 0.006, tip + d * 0.1, 0.0135, 'DeepPale', 'dedos' + e, 6, tuple(-side * -0.012), 70, False, 3)
    foot_ = body.at('pe' + e)
    for i in range(3):
        x = foot_[0] + (i - 1) * 0.04
        a = vec(x, 0.035, 0.1)
        b = vec(foot_[0] + (i - 1) * 0.075, 0.018, 0.2)
        pile.tube([a, mix(a, b, 0.5) + (0, 0.012, 0), b], [0.023, 0.018, 0.013], azul, 'pe' + e, 6)
        pile.spike(b - (0, 0, 0.004), b + (0.0, -0.012, 0.055), 0.0125, 'DeepPale', 'pe' + e, 6, (0, 0.008, 0))
    web = [[vec(foot_[0] + u * 0.02, 0.028, 0.1), vec(foot_[0] + u * 0.055, 0.02, 0.15), vec(foot_[0] + u * 0.07, 0.014, 0.185 - 0.02 * abs(math.sin(u * 3.14)))] for u in np.linspace(-1, 1, 7)]
    pile.sheet(web, preto, 'pe' + e, 0.008, 60)
    return pile


def barbatanas(pile, body):
    spine = [(1.74, -0.17, 0.13, 'peito'), (1.66, -0.195, 0.24, 'peito'), (1.56, -0.18, 0.3, 'peito'), (1.45, -0.155, 0.27, 'tronco'), (1.34, -0.13, 0.2, 'tronco'), (1.24, -0.12, 0.12, 'tronco')]
    rows = []
    for y, z, long, bone in spine:
        a = vec(0, y, z)
        b = a + unit(vec(0, 0.45, -1)) * long
        pile.spike(a, b, 0.0145, 'DeepPale', bone, 6, (0, -0.02, 0))
        rows.append([a + (0, 0, 0.02), mix(a, b, 0.45) + (0, -0.018, 0), mix(a, b, 0.84) + (0, -0.02, 0)])
    pile.sheet(rows, azul, lambda p: {'peito': np.clip((p[:, 1] - 1.42) / 0.12, 0, 1), 'tronco': 1 - np.clip((p[:, 1] - 1.42) / 0.12, 0, 1)}, 0.007, 60)
    for s, e in lados:
        b, c = body.at('antebraco' + e), body.at('mao' + e)
        out = unit(vec(s * 0.35, 0.1, -1))
        rows = []
        for i, t in enumerate((0.02, 0.22, 0.44, 0.66, 0.86)):
            a = mix(b, c, t) + out * 0.025
            long = (0.09, 0.19, 0.17, 0.12, 0.05)[i]
            tip = a + unit(out + vec(0, 0.55, 0)) * long
            if 0 < i < 4: pile.spike(a, tip, 0.009, 'DeepPale', 'antebraco' + e, 5)
            rows.append([a - out * 0.01, mix(a, tip, 0.5), mix(a, tip, 0.88)])
        pile.sheet(rows, azul, 'antebraco' + e, 0.007, 60)
    return pile


def oleado(pile, m, body, seed=1):
    tone, shade = 'ClothYellow', 'BrassDark'
    neck = body.m['neck']
    c = Massa(0.0112, 0.04)
    c.on('gola', tone)
    c.cone((0, neck + 0.0, -0.1), (0, neck - 0.14, -0.045), 0.17, 0.235, 'peito', 0.05)
    c.ball((0, neck - 0.15, -0.045), (0.265, 0.1, 0.185), 'peito', 0.05)
    c.cone((0, neck + 0.2, -0.08), (0, neck - 0.2, -0.04), 0.145, 0.19, 'peito', 0.02, cut=True)
    c.box((0, neck - 0.32, 0), (0.5, 0.13, 0.5), 'peito', 0.01, None, 0.0, cut=True)
    c.ball((0, neck + 0.03, 0.13), (0.245, 0.23, 0.3), 'peito', 0.02, cut=True)
    c.box((0, neck + 0.16, 0), (0.5, 0.2, 0.5), 'peito', 0.02, euler(26), 0.0, cut=True)
    c.stain('gola', shade, ragged(any_of(lambda p: neck - 0.165 - p[:, 1], inside(brush((-0.15, neck - 0.05, -0.12), (0.09, 0.08, 0.08))), inside(brush((0.18, neck - 0.1, 0.06), (0.06, 0.05, 0.08)))), seed, 0.09, 0.03))
    pile.join(c.mesh(700))
    for name, arc, low, n in (('panoT', (118, 242), 0.98, 9), ('panoE', (-112, -58), 1.2, 5), ('panoD', (58, 112), 1.12, 5)):
        rows_top, rows_low = [], []
        for i in range(n):
            a = math.radians(arc[0] + (arc[1] - arc[0]) * i / (n - 1))
            rows_top.append((math.sin(a) * 0.262, neck - 0.165, -0.045 + math.cos(a) * 0.185))
            rows_low.append((math.sin(a) * 0.36, low, -0.07 + math.cos(a) * 0.31))
        sheet_flap(pile, rows_top, rows_low, lambda i, j: shade if j > 0.9 or (j > 0.78 and int(i * 13) % 3 == 0) else 'EyeWhite' if 0.5 < j < 0.62 else tone, ('peito', name), 9, 0.14, seed + len(name) + n, 0.014, shade, 0.03, 1.6, 0.03)
    return pile


def lanterna(body, seed=1):
    m = tronco(body, seed)
    pile, glow = m.mesh(2600), Pile()
    hm, p, g, P = cabeca(body, seed)
    isca(p, g, body)
    for s in (-1, 1): garra(pile, body, s)
    barbatanas(pile, body)
    oleado(pile, m, body, seed)
    for s, e in lados:
        a, b, c = body.at('coxa' + e), body.at('canela' + e), body.at('pe' + e)
        pingos(glow, m, [mix(a, b, t) for t in (0.3, 0.45, 0.6, 0.75)], (s, 0, 0.2), 0.0125, 'coxa' + e)
        pingos(glow, m, [mix(b, c, t) for t in (0.2, 0.4, 0.6)], (s, 0, 0.2), 0.0105, 'canela' + e)
        b, c = body.at('antebraco' + e), body.at('mao' + e)
        out = unit(np.cross(unit(c - b), vec(0, 0, 1)))
        pingos(glow, m, [mix(b, c, t) for t in (0.15, 0.35, 0.55, 0.75)], tuple((out if out[0] * s > 0 else -out) + vec(0, 0, 0.5)), 0.0105, 'antebraco' + e)
    pingos(glow, m, [(s * 0.02, 1.4 - i * 0.055, 0) for i in range(4) for s in (1, -1)], lambda p: (math.copysign(0.8, p[0]), 0, 0.6), 0.0125, 'tronco')
    return pile.join(p), glow.join(g)


atraindo = {'quadril': (24, 0, 0), 'tronco': (20, 0, 0), 'peito': (18, 0, 0), 'cabeca': (-30, 0, 6), 'mandibula': (-16, 0, 0), 'haste1': (8, 0, 0), 'haste2': (-6, 0, 0), 'haste3': (-14, 0, 0), 'isca': (0, 0, 0), 'coxaE': (-66, -6, -6), 'canelaE': (52, 0, 0), 'peE': (-10, 0, 0), 'coxaD': (-52, 6, 6), 'canelaD': (56, 0, 0), 'peD': (-28, 0, 0), 'bracoE': (-52, 0, -12), 'antebracoE': (-88, 0, 0), 'bracoD': (-48, 0, 12), 'antebracoD': (-94, 0, 0), 'maoE': (40, 0, 0), 'maoD': (40, 0, 0)}
bote = {'quadril': (26, 0, 0), 'tronco': (12, 0, 0), 'peito': (8, 0, 0), 'cabeca': (-46, 0, -8), 'mandibula': (48, 0, 0), 'haste1': (-60, 0, 0), 'haste2': (-34, 0, 0), 'haste3': (-20, 0, 0), 'coxaE': (-74, -6, -8), 'canelaE': (40, 0, 0), 'peE': (8, 0, 0), 'coxaD': (-10, 8, 6), 'canelaD': (30, 0, 0), 'peD': (-40, 0, 0), 'bracoE': (-126, 0, -48), 'antebracoE': (-40, 0, 0), 'bracoD': (-112, 0, 52), 'antebracoD': (-52, 0, 0), 'dedosE': (0, 0, 20), 'dedosD': (0, 0, -20)}


def modelo():
    body = corpo_lanterna()
    body.wear('oleado', *lanterna(body, 1))
    return body


if __name__ == '__main__':
    from DEADZONE_base import args
    options = args()
    body = modelo()
    for n, p, _ in body.parts: print(n, len(p.faces))
    if 'exporta' in options: body.finish()
    else:
        mostra('lanterna', [(body, {}, 2.6, 0, 25, None), (body, atraindo, 0.95, 0, 35, None), (body, bote, -0.8, 0, 40, None), (body, {}, -2.5, 0, 205, None)], size=(1900, 860), look=(0, 1.25, 0), eye=(0, 1.5, 9.8), lens=50)
        mostra('lanterna_perto', [(body, atraindo, 0.75, 0, 24, None), (body, bote, -0.75, 0, 24, None)], size=(1500, 800), look=(0, 1.55, 0.3), eye=(0, 1.7, 4.6), lens=50)
