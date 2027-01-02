from FAUNA_areia import *

pelo, dorso, claro, tufo, calo, focinho = 'DesertSandDark', 'PlankLight', 'DuneShadow', 'CharBrass', 'DeadWood', 'PaleRock'
escuro = 'CharFurDark'


def sela(f, m):
    p = Pile()
    banda = ('ClothRed', 'NadirRedDark', 'AgedGold', 'NadirRedDark', 'ClothRed', 'ClothRed', 'TorchGlow', 'ClothNavy', 'TorchGlow', 'ClothRed', 'ClothRed', 'NadirRedDark', 'AgedGold', 'NadirRedDark', 'ClothRed')
    rows, n = [], 13
    for j in range(n):
        a = math.radians(-104 + 208 * j / (n - 1))
        rows.append([onto(m, (0, 1.46, z), (math.sin(a), math.cos(a), 0), 0.026, 1.0)[0] for z in np.linspace(-0.44, 0.36, 16)])
    if np.cross(vec(*rows[9][4]) - rows[8][4], vec(*rows[8][5]) - rows[8][4])[1] < 0: rows = [r[::-1] for r in rows]
    p.sheet(rows, lambda u, v: 'AgedGold' if u < 0.01 or u > 0.99 else banda[int(round(v * 14))], 'corpo', 0.024, 60, 'CharLeatherDark')
    for row in (rows[0], rows[-1]):
        for q in row[1:-1:3]:
            p.sphere(q - (0, 0.03, 0), 0.016, 'AgedGold', 'corpo', None, 4, 6)
            p.tube([q - (0, 0.035, 0), q - (0, 0.07, 0), q - (0, 0.125, 0)], [0.011, 0.02, 0.016], 'ClothRed', 'corpo', 6)
    for z in (0.22, -0.3):
        path = [onto(m, (0, 1.36, z), (math.sin(a), math.cos(a), 0), 0.036, 1.0)[0] for a in np.linspace(math.radians(70), math.radians(290), 19)]
        rows = [[q - (0, 0, 0.03), q + (0, 0, 0.03)] for q in path]
        p.sheet(rows, 'CharLeatherDark', 'corpo', 0.014, 60)
        p.block(onto(m, (0, 1.36, z), (1, -0.25, 0), 0.046, 1.0)[0], (0.02, 0.075, 0.075), 'Brass', 'corpo', 0.006)
    k = Massa(0.014, 0.05)
    k.on('couro', 'Leather')
    k.ball((0, 2.085, -0.08), (0.2, 0.06, 0.24), 'corpo', 0.03)
    k.ball((0, 2.16, -0.3), (0.19, 0.11, 0.05), 'corpo', 0.06, euler(-16))
    k.ball((0, 2.14, 0.13), (0.14, 0.07, 0.05), 'corpo', 0.06, euler(18))
    k.cone((0.1, 2.05, -0.1), (0.25, 1.86, -0.08), 0.06, 0.035, 'corpo', 0.05, True)
    k.cone((0, 1.9, -0.08), (0, 2.07, -0.08), 0.15, 0.17, 'corpo', 0.04)
    k.stain('couro', 'CharLeatherDark', lambda q: 2.055 - q[:, 1])
    p.join(k.mesh(700))
    p.tube([(0, 2.14, 0.14), (0, 2.25, 0.17), (0, 2.31, 0.175)], [0.026, 0.02, 0.024], 'WoodDark', 'corpo', 8)
    p.sphere((0, 2.335, 0.177), 0.036, 'AgedGold', 'corpo', None, 6, 9)
    for s in (-1, 1):
        arc_ = [onto(m, (0, 1.6, z), (s * math.sin(a), math.cos(a), 0), 0.055, 1.0)[0] for z, a in ((0.16, 0.42), (0.2, 0.75), (0.22, 1.1), (0.22, 1.4))]
        p.tube([(s * 0.06, 2.12, 0.14)] + arc_, [0.022, 0.022, 0.022, 0.022, 0.018], 'WoodDark', 'corpo', 7)
        alca = [onto(m, (0, 1.5, 0.12), (s * math.sin(a), math.cos(a), 0), 0.05, 1.0)[0] for a in (0.9, 1.3, 1.62)]
        pe = alca[-1] + (s * 0.02, -0.17, 0.01)
        p.tube(alca + [pe + (0, 0.1, 0)], [0.012, 0.012, 0.012, 0.011], 'CharLeatherDark', 'corpo', 6)
        ring = [pe + vec(0, 0.045 - 0.055 * math.cos(a), 0.0) * (1, 1, 1) + vec(0, 0, 0.055 * math.sin(a)) for a in np.linspace(0, math.tau, 11)]
        p.tube(ring, [0.0095] * 11, 'Brass', 'corpo', 5, caps=False)
        f.bones['estribo' + ('E' if s < 0 else 'D')] = (pe, 'corpo')
        bolsa = onto(m, (0, 1.42, -0.16), (s, 0.05, 0), 0.06, 1.0)[0]
        p.block(bolsa, (0.1, 0.24, 0.26), 'CharCanvas', 'corpo', 0.03)
        p.block(bolsa + (s * 0.035, 0.07, 0), (0.07, 0.12, 0.275), 'Leather', 'corpo', 0.02)
        p.block(bolsa + (s * 0.074, 0.02, 0), (0.012, 0.045, 0.04), 'Brass', 'corpo', 0.004)
    f.part('Sela', p)


def esculpe(f, bebe=False):
    f.bone('corpo', (0, 1.38, 0))
    f.bone('quadril', (0, 1.42, -0.34), 'corpo')
    f.bone('peito', (0, 1.36, 0.28), 'corpo')
    f.bone('pescoco', (0, 1.33, 0.66), 'peito')
    f.bone('pescoco2', (0, 1.3, 1.0), 'pescoco')
    f.bone('pescoco3', (0, 1.62, 1.2), 'pescoco2')
    f.bone('cabeca', (0, 2.0, 1.27), 'pescoco3')
    f.bone('mandibula', (0, 1.99, 1.38), 'cabeca')
    f.bone('orelhaE', (-0.085, 2.12, 1.27), 'cabeca', True)
    f.bone('cauda1', (0, 1.46, -0.8), 'quadril')
    f.bone('cauda2', (0, 1.22, -0.9), 'cauda1')
    f.bone('sela', (0, 2.14, -0.08), 'corpo')
    patas(f, ((0.17, 1.24, 0.44), (0.165, 0.64, 0.49), (0.165, 0.15, 0.49), 0.53), ((0.15, 1.4, -0.52), (0.195, 1.02, -0.42), (0.165, 0.64, -0.74), -0.62))
    m = Massa(0.0155, 0.06)
    m.on('pele', pelo)
    m.ball((0, 1.34, 0.4), (0.235, 0.34, 0.34), 'peito', 0.1)
    m.ball((0, 1.14, 0.46), (0.15, 0.2, 0.22), 'peito', 0.1)
    m.ball((0, 1.37, 0.02), (0.27, 0.315, 0.46), 'corpo', 0.1)
    m.ball((0, 1.45, -0.38), (0.2, 0.225, 0.32), 'quadril', 0.1)
    m.ball((0, 1.47, -0.6), (0.19, 0.2, 0.22), 'quadril', 0.08)
    m.ball((0.1, 1.5, -0.56), (0.09, 0.12, 0.17), 'quadril', 0.08, None, True)
    if bebe: m.cone((0, 1.6, -0.06), (0, 1.77, -0.1), 0.2, 0.1, 'corpo', 0.14)
    else:
        m.cone((0, 1.58, -0.04), (0, 1.84, -0.08), 0.28, 0.175, 'corpo', 0.2)
        m.cone((0, 1.86, -0.07), (0, 1.975, -0.1), 0.15, 0.085, 'corpo', 0.08)
    m.ball((0, 0.975, 0.45), (0.1, 0.05, 0.12), 'peito', 0.03)
    m.chain([(0, 1.36, 0.58), (0, 1.27, 0.86), (0, 1.36, 1.08), (0, 1.64, 1.21), (0, 1.97, 1.27)], [0.215, 0.165, 0.138, 0.112, 0.092], ['pescoco', 'pescoco', 'pescoco2', 'pescoco3'], 0.1)
    for s, e in lados:
        m.ball((s * 0.17, 1.3, 0.42), (0.095, 0.25, 0.17), 'pernaF' + e, 0.07, euler(-8))
        m.cone((s * 0.17, 1.16, 0.4), (s * 0.165, 0.66, 0.48), 0.105, 0.062, 'pernaF' + e, 0.05)
        m.ball((s * 0.17, 1.03, 0.335), (0.045, 0.06, 0.05), 'pernaF' + e, 0.05)
        m.ball((s * 0.165, 0.63, 0.5), (0.07, 0.085, 0.07), 'canelaF' + e, 0.03)
        m.cone((s * 0.165, 0.6, 0.49), (s * 0.165, 0.17, 0.485), 0.05, 0.042, 'canelaF' + e, 0.03)
        m.ball((s * 0.165, 0.15, 0.49), (0.055, 0.06, 0.056), 'canelaF' + e, 0.03)
        m.cone((s * 0.165, 0.13, 0.5), (s * 0.165, 0.06, 0.53), 0.05, 0.06, 'pataF' + e, 0.03)
        m.ball((s * 0.165, 0.046, 0.545), (0.103, 0.046, 0.125), 'pataF' + e, 0.03)
        m.ball((s * 0.15, 1.33, -0.52), (0.115, 0.25, 0.2), 'pernaT' + e, 0.08, euler(-12))
        m.cone((s * 0.17, 1.2, -0.47), (s * 0.19, 1.0, -0.43), 0.13, 0.095, 'pernaT' + e, 0.06)
        m.cone((s * 0.19, 1.02, -0.43), (s * 0.165, 0.66, -0.72), 0.095, 0.052, 'canelaT' + e, 0.04)
        m.ball((s * 0.165, 0.645, -0.745), (0.055, 0.08, 0.062), 'canelaT' + e, 0.03)
        m.cone((s * 0.165, 0.62, -0.735), (s * 0.165, 0.17, -0.665), 0.05, 0.042, 'pataT' + e, 0.03)
        m.ball((s * 0.165, 0.15, -0.66), (0.053, 0.058, 0.055), 'pataT' + e, 0.03)
        m.cone((s * 0.165, 0.13, -0.65), (s * 0.165, 0.06, -0.62), 0.048, 0.058, 'dedosT' + e, 0.03)
        m.ball((s * 0.165, 0.044, -0.605), (0.095, 0.044, 0.115), 'dedosT' + e, 0.03)
        for toe, z in (('pataF', 0.67), ('dedosT', -0.49)): m.box((s * 0.165, 0.05, z + 0.02), (0.008, 0.06, 0.07), toe + e, 0.02, None, 0.004, cut=True)
    m.box((0, -0.06, 0), (1, 0.06, 2), 'corpo', 0.004, None, 0.0, cut=True)
    m.ball((0, 2.06, 1.33), (0.098, 0.1, 0.13), 'cabeca', 0.06)
    m.cone((0, 2.05, 1.4), (0, 1.975, 1.66), 0.083, 0.06, 'cabeca', 0.05)
    m.ball((0, 2.085, 1.44), (0.085, 0.055, 0.1), 'cabeca', 0.05)
    m.cone((0.045, 2.125, 1.36), (0.085, 2.105, 1.47), 0.028, 0.026, 'cabeca', 0.03, True)
    m.ball((0.062, 2.0, 1.44), (0.04, 0.05, 0.075), 'cabeca', 0.04, None, True)
    m.ball((0.033, 1.95, 1.715), (0.038, 0.056, 0.048), 'cabeca', 0.025, euler(12), True)
    m.ball((0.03, 2.0, 1.695), (0.03, 0.026, 0.04), 'cabeca', 0.03, None, True)
    m.ball((0.095, 2.075, 1.455), (0.03, 0.03, 0.032), 'cabeca', 0.03, None, True, True)
    m.cone((0.03, 1.995, 1.742), (0.056, 2.012, 1.7), 0.007, 0.006, 'cabeca', 0.008, True, True)
    m.box((0, 1.93, 1.76), (0.004, 0.05, 0.05), 'cabeca', 0.016, None, 0.002, cut=True)
    m.on('pelo', escuro)
    top = 1.77 if bebe else 1.97
    m.ball((0, top - 0.02, -0.09), (0.1, 0.075, 0.12), 'corpo', 0.03)
    for i in range(8):
        a = math.tau * i / 8
        m.cone((math.sin(a) * 0.05, top + 0.0, -0.09 + math.cos(a) * 0.06), (math.sin(a) * 0.13, top - 0.1 - 0.03 * (i % 2), -0.1 + math.cos(a) * 0.15), 0.048, 0.014, 'corpo', 0.03)
    m.on('tufo', escuro)
    crina(m, [(0, 1.2, 0.78), (0, 1.22, 0.98), (0, 1.38, 1.18), (0, 1.62, 1.27), (0, 1.86, 1.33)], 0.05, (0, -0.045, 0.02), -0.085, ['pescoco', 'pescoco2', 'pescoco2', 'pescoco3'], 0.06, 13, 5)
    crina(m, [(0, 2.13, 1.24), (0, 1.98, 1.185), (0, 1.7, 1.105), (0, 1.435, 0.99), (0, 1.385, 0.87), (0, 1.465, 0.72)], 0.045, (0, 0.006, -0.02), 0.075, ['cabeca', 'pescoco3', 'pescoco2', 'pescoco', 'pescoco'], 0.05, 15, 8)
    for s in (-1, 1): m.cone((s * 0.03, 2.135, 1.32), (s * 0.07, 2.15, 1.23), 0.04, 0.02, 'cabeca', 0.04)
    m.chain([(0, 1.5, -0.76), (0, 1.38, -0.86), (0, 1.16, -0.915)], [0.055, 0.036, 0.028], ['cauda1', 'cauda2'], 0.05)
    for i in range(4):
        a = math.tau * i / 4 + 0.4
        m.cone((0, 1.15, -0.915), (math.sin(a) * 0.045, 0.93 - 0.03 * (i % 2), -0.93 + math.cos(a) * 0.045), 0.036, 0.01, 'cauda2', 0.03)
    m.stain('pele', claro, ragged(any_of(lambda p: 1.14 - p[:, 1] - np.clip(np.abs(p[:, 2]) - 0.5, 0, 1) * 1.1, inside(brush((0, 2.0, 1.52), (0.12, 0.1, 0.16)))), 3, 0.2, 0.05))
    m.stain('pele', dorso, both_of(ragged(lambda p: p[:, 1] - 1.52 + np.abs(p[:, 0]) * 0.4, 6, 0.3, 0.05), lambda p: 0.66 - p[:, 2]))
    m.stain('pele', focinho, inside(brush((0, 1.95, 1.73), (0.1, 0.085, 0.075))))
    m.stain('pele', 'CharLeatherDark', inside(*pair(stroke((0.03, 1.996, 1.745), (0.058, 2.013, 1.7), 0.011, 0.009))))
    m.stain('pele', dorso, inside(*pair(brush((0.088, 2.075, 1.455), (0.045, 0.045, 0.055)))))
    calos = [brush((0, 0.95, 0.45), (0.115, 0.05, 0.135))] + pair(brush((0.165, 0.63, 0.56), (0.055, 0.07, 0.045)), brush((0.19, 1.01, -0.32), (0.06, 0.06, 0.045)), brush((0.17, 1.02, 0.29), (0.045, 0.05, 0.035)), brush((0.165, 0.66, -0.8), (0.04, 0.05, 0.03)))
    m.stain('pele', calo, ragged(inside(*calos), 9, 0.06, 0.012))
    m.stain('pele', calo, lambda p: 0.022 - p[:, 1])
    body = m.mesh(3700, fine=8)
    j = Massa(0.011, 0.03)
    j.on('pele', claro)
    j.cone((0.05, 1.975, 1.4), (0.022, 1.915, 1.64), 0.034, 0.026, 'mandibula', 0.03, True)
    j.ball((0, 1.9, 1.685), (0.04, 0.034, 0.05), 'mandibula', 0.03, euler(14))
    j.ball((0, 1.865, 1.7), (0.032, 0.038, 0.032), 'mandibula', 0.03)
    j.ball((0, 1.955, 1.6), (0.03, 0.022, 0.13), 'mandibula', 0.012, euler(14), cut=True)
    j.stain('pele', 'CharMouth', inside(brush((0, 1.955, 1.6), (0.036, 0.03, 0.14), euler(14))))
    j.stain('pele', focinho, lambda p: p[:, 2] - 1.66)
    body.join(j.mesh(300, fine=8))
    for i in range(4): body.block(((i - 1.5) * 0.013, 1.925, 1.71 - abs(i - 1.5) * 0.006), (0.0125, 0.03, 0.012), 'OldBone', 'mandibula', 0.003, euler(-12))
    olho(body, (0.08, 2.075, 1.45), 0.035, 'CharLeatherDark', 'cabeca', 62, 4, dorso, 0.36, 8, (0.46, 0.34))
    for s in (-1, 1):
        look = euler(4, s * 62, 0)
        for i in range(5):
            u = (i - 2) / 2
            a = vec(s * 0.078, 2.075, 1.45) + look @ vec(u * 0.028, 0.021 - 0.007 * u * u, 0.033)
            body.spike(a, a + look @ vec(u * 0.014, 0.008, 0.026), 0.0045, 'CharLeatherDark', 'cabeca', 4, (0, -0.004, 0), steps=2)
        e = 'E' if s < 0 else 'D'
        concha(body, (s * 0.082, 2.105, 1.27), (s * 0.15, 2.215, 1.235), 0.034, 0.5, (s * 0.45, -0.1, 1), pelo, 'PlasterPeach', 'orelha' + e, 0.6, 0.012, 6, 5)
        for toe, z in (('pataF', 0.655), ('dedosT', -0.5)):
            for d in (-1, 1): body.sphere((s * 0.165 + d * 0.045, 0.045, z), (0.024, 0.021, 0.026), 'BarkDark', toe + e, euler(20), 4, 7)
    f.part('Corpo', body)
    if not bebe: sela(f, m)


def filhote(p):
    q = np.array(p, float)
    y = q[:, 1].copy()
    q[:, 1] = np.where(y < 1.0, y * 0.82, y - 0.18)
    t = np.clip((y - 1.62) / 0.3, 0, 1) * np.clip((q[:, 2] - 0.9) / 0.2, 0, 1)
    t = t * t * (3 - 2 * t)
    c = vec(0, 1.82, 1.3)
    q = q + (q - c) * (0.5 * t)[:, None] * 0.9
    q[:, 2] = np.where(q[:, 2] > 0.7, q[:, 2] - (np.minimum(q[:, 2], 1.1) - 0.7) * 0.25, q[:, 2])
    return q * 0.56


def movimentos(f, k=1.0, bebe=False, walk=1.5, run=10.0):
    base = dict(mandibula=(5, 0, 0))

    def parado(t):
        b, s = onda(t, 2), onda(t)
        chew = onda(t, 8)
        return Pose(vec(0.022 * s, -0.012 + 0.006 * b, 0) * k, dict(corpo=(0.4 * b, 0, 1.0 * s), peito=(-0.9 * b, 0, -0.6 * s), quadril=(0.5 * b, 0, -0.9 * s), pescoco=(1.5 * b, 5 * s, 0), pescoco2=(-2 - 1.5 * b, 8 * onda(t, 1, 0.05), 0), pescoco3=(3 + b, 9 * onda(t, 1, 0.1), 0), cabeca=(-1 - b, 12 * onda(t, 1, 0.14), 2 * s), mandibula=(5 + 3.5 * chew, 5.5 * onda(t, 8, 0.25), 0), orelhaE=(0, 14 * max(0, onda(t, 3)), 0), orelhaD=(0, -14 * max(0, onda(t, 3, 0.4)), 0), cauda1=(0, 0, 9 * onda(t, 2, 0.1)), cauda2=(0, 0, 16 * onda(t, 2, -0.05))))

    def andar(t):
        a, bob = onda(t, 1, 0.02), onda(t, 2, 0.1)
        return Pose(vec(0.04 * a, -0.045 + 0.018 * bob, 0) * k, dict(corpo=(0.8 * bob, 0, 3.6 * a), peito=(1.2 * bob, 2.5 * a, -2.2 * a), quadril=(-1.5 * bob, -3 * a, -2 * a), pescoco=(7 + 4 * bob, -2 * a, -1.5 * a), pescoco2=(2 + 5 * onda(t, 2, 0.02), 0, 0), pescoco3=(-6 - 5 * onda(t, 2, -0.02), 0, 0), cabeca=(-3 - 4 * onda(t, 2, 0.04), 2 * a, 1.5 * a), mandibula=(5 + 3 * onda(t, 2, -0.2), 0, 0), orelhaE=(-6 * bob, 0, 0), orelhaD=(-6 * bob, 0, 0), cauda1=(5, 0, 8 * onda(t, 1, -0.1)), cauda2=(6, 0, 14 * onda(t, 1, -0.2))))

    def correr(t):
        g, c = onda(t, 1, 0.12), onda(t, 1, -0.13)
        return Pose(vec(0, -0.06 + 0.07 * onda(t, 1, 0.36), 0) * k, dict(corpo=(3.5 * g, 0, 2 * c), peito=(-5 * c, 0, 0), quadril=(9 * c + 2, 0, 0), pescoco=(18 - 7 * g, 0, 0), pescoco2=(20 - 6 * onda(t, 1, 0.04), 0, 0), pescoco3=(-8 + 5 * onda(t, 1, -0.04), 0, 0), cabeca=(-24 + 7 * g, 0, 2 * c), mandibula=(13 + 7 * onda(t, 1, -0.2), 0, 0), orelhaE=(-26, 0, 0), orelhaD=(-26, 0, 0), cauda1=(46 + 8 * c, 0, 0), cauda2=(16 + 16 * g, 0, 0)))

    fome = dict(corpo=(3, 0, 0), peito=(5, 0, 0), pescoco=(47, 0, 0), pescoco2=(58, 0, 0), pescoco3=(33, 0, 0), cabeca=(-62, 0, 0))
    nomes = ('pescoco', 'pescoco2', 'pescoco3', 'cabeca')
    q = alcanca(f, Pose(vec(0, -0.05, 0.02) * k, fome), nomes, 0.015 * k)

    def comer(t):
        b = onda(t)
        tug = max(0, onda(t, 2)) ** 2
        return Pose(vec(0, -0.05, 0.02) * k, dict(corpo=(3, 0, 0), peito=(5, 0, 0), pescoco=(47 * q - 3 * tug, 2 * b, 0), pescoco2=(58 * q - 5 * tug, 3 * b, 0), pescoco3=(33 * q, 3 * b, 0), cabeca=(-62 * q + 4 * tug, 0, 4 * b), mandibula=(8 + 6 * onda(t, 6), 6 * onda(t, 6, 0.25), 0), orelhaE=(0, 10 * onda(t, 2), 0), orelhaD=(0, -10 * onda(t, 2, 0.3), 0), cauda1=(0, 0, 10 * onda(t, 1)), cauda2=(0, 0, 15 * onda(t, 1, -0.1))), dict(FE=vec(-0.05, 0, 0.1) * k, FD=vec(0.05, 0, -0.03) * k))

    count = 32
    ciclo(f, 'parado', 5.6, 44, parado)
    stride = 2.05 * k * (0.84 if bebe else 1)
    f.clip('andar', stride / walk, marcha(count, dict(TE=0.0, FE=0.12, TD=0.5, FD=0.62), 0.64, stride, {'F': 0.2 * k, 'T': 0.16 * k}, {'F': 62, 'T': 30}, andar), True, stride)
    stride = 4.7 * k * (0.84 if bebe else 1)
    f.clip('correr', stride / run, marcha(28, dict(TE=0.0, TD=0.1, FE=0.42, FD=0.54), 0.25, stride, {'F': 0.36 * k, 'T': 0.28 * k}, {'F': 84, 'T': 46}, correr, {'F': 0.06 * k, 'T': 0.05 * k}), True, stride)
    ciclo(f, 'comer', 4.4, 40, comer)
    solto = Pose(vec(0, -0.012, 0) * k, base)
    H = lambda n: f.bones[n][0]
    drop = H('corpo')[1] - 0.45 * k

    lift = [0.0]

    def deita(t=0.0, soft=1.0):
        b, s = onda(t, 2), onda(t)
        pose = Pose((0, -drop + 0.006 * b * k, 0), dict(corpo=(0.4 * b, 0, 0), peito=(-1.0 * b, 0, 0), quadril=(-2, 0, 0), pescoco=(-3 + b, 4 * s, 0), pescoco2=(4, 7 * s, 0), pescoco3=(5 + b, 7 * onda(t, 1, 0.05), 0), cabeca=(-3, 10 * onda(t, 1, 0.1), 0), mandibula=(5 + 3.5 * onda(t, 7), 5.5 * onda(t, 7, 0.25), 0), cauda1=vec(28 + lift[0], 0, 14 * s), cauda2=(30, 0, 10 * s), orelhaE=(0, 12 * max(0, onda(t, 3)), 0), orelhaD=(0, -12 * max(0, onda(t, 3, 0.4)), 0)))
        for s_, e in lados:
            x = s_ * 0.19 * k
            dobra(f, pose, 'F' + e, x, 0.075 * k, 0.085 * k, 158, H('pernaFE')[2] - 0.15 * k, H('pernaFE')[2] + 0.45 * k)
            ancora(f, pose, 'T' + e, (s_ * 0.25 * k, 0.09 * k, -0.72 * k), -81)
            pose.turns['dedosT' + e] = (14, 0, 0)
        return pose

    frente = deita()
    rest_ = rabo(f, frente.copy(), ['cauda1', 'cauda2'], 0, 1, 110, 0.004)
    lift[0] = rest_.turns['cauda1'][0] - frente.turns['cauda1'][0]
    frente = deita()
    meio = Pose((0, -0.3 * k, 0.05 * k), dict(corpo=(24, 0, 0), peito=(4, 0, 0), quadril=(-6, 0, 0), pescoco=(-14, 0, 0), pescoco2=(-10, 0, 0), pescoco3=(0, 0, 0), cabeca=(4, 0, 0), mandibula=(14, 0, 0), orelhaE=(-14, 0, 0), orelhaD=(-14, 0, 0), cauda1=(10, 0, 0)))
    for s_, e in lados: dobra(f, meio, 'F' + e, s_ * 0.18 * k, 0.085 * k, 0.1 * k, 118, H('pernaFE')[2] - 0.15 * k, H('pernaFE')[2] + 0.5 * k)
    for s_, e in lados: meio.feet['T' + e] = vec(0, 0, 0.1 * k)
    meio.turns.update(dedosTE=(0, 0, 0), dedosTD=(0, 0, 0))
    ciclo(f, 'descansar', 6.0, 40, deita)
    pega = soma(solto, pescoco=(10, 0, 0), cabeca=(8, 0, 0))
    f.clip('ajoelhar', 2.2, keyed([(0, solto), (0.25, pega), (0.95, meio), (1.15, meio), (1.9, frente), (2.2, frente)], 2.2, 40))
    f.clip('levantar', 2.0, keyed([(0, frente), (0.15, frente), (0.85, meio), (1.0, meio), (1.7, solto), (2.0, solto)], 2.0, 38))
    sobe = Pose(vec(0, 0.1, -0.18) * k, dict(corpo=(-34, 0, 0), peito=(-6, 0, 0), quadril=(12, 0, 0), pescoco=(4, 0, 0), pescoco2=(4, 0, 0), pescoco3=(8, 0, 0), cabeca=(6, 0, 0), mandibula=(28, 0, 0), orelhaE=(-26, 0, 0), orelhaD=(-26, 0, 0), cauda1=(34, 0, 0)), dict(FE=vec(0, 0.95, -0.05) * k, FD=vec(0, 1.12, 0.05) * k, TE=vec(0, 0, 0.16) * k, TD=vec(0, 0, 0.08) * k), pitch=dict(FE=66, FD=50))
    sobe2 = Pose(sobe.move, {**sobe.turns, 'cabeca': (-6, 8, 0), 'pescoco3': (2, 0, 0)}, dict(FE=vec(0, 1.12, 0.05) * k, FD=vec(0, 0.92, -0.02) * k, TE=vec(0, 0, 0.16) * k, TD=vec(0, 0, 0.08) * k), pitch=dict(FE=44, FD=68))
    agacha = Pose(vec(0, -0.16, -0.12) * k, dict(corpo=(-5, 0, 0), quadril=(-4, 0, 0), pescoco=(12, 0, 0), cabeca=(4, 0, 0), mandibula=(8, 0, 0)))
    f.clip('empinar', 1.9, keyed([(0, solto), (0.28, agacha), (0.7, sobe, quick), (1.1, sobe2), (1.5, agacha), (1.9, solto)], 1.9, 38))
    cede = Pose(vec(0, -0.5, 0) * k, dict(corpo=(7, 0, -12), pescoco=(24, 10, 0), pescoco2=(26, 0, 0), pescoco3=(10, 0, 0), cabeca=(10, 0, 0), mandibula=(20, 0, 0)), dict(FE=vec(-0.05, 0, -0.05) * k, FD=vec(0.05, 0, 0.05) * k))
    chao = dict(peito=(3, 0, 0), pescoco=(14, 0, 3), pescoco2=(18, 0, 3), pescoco3=(10, 0, 2), cabeca=(6, 0, 2), mandibula=(16, 0, 0), pernaFE=(-20, 0, 4), canelaFE=(34, 0, 0), pataFE=(24, 0, 0), pernaFD=(-6, 0, 7), canelaFD=(20, 0, 0), pataFD=(20, 0, 0), pernaTE=(-14, 0, 4), canelaTE=(10, 0, 0), pernaTD=(8, 0, 7), canelaTD=(16, 0, 0), cauda1=(10, 0, 0))
    queda = tomba(f, 1, chao, 0.02 * k)
    quica = tomba(f, 1, {**chao, 'pescoco': (8, 0, 0), 'pescoco2': (10, 0, 0)}, -0.03 * k, (0, 0, -5))
    f.clip('morrer', 2.0, keyed([(0, solto), (0.5, cede), (1.15, queda, heavy), (1.32, quica, quick), (1.5, queda), (2.0, queda)], 2.0, 40))


if __name__ == '__main__':
    if '-filhote' not in sys.argv:
        f = bicho('camelo', esculpe)
        movimentos(f)
        fim(f, receita=dict(macio=0.018, fio=110, forca=0.3, pernas=1.0), head=((0, 1.98, 1.45), 0.42))
    if '-adulto' not in sys.argv:
        g = bicho('camelinho', lambda q: (esculpe(q, True), q.warp(filhote)))
        movimentos(g, 0.56, True, 1.3, 7.5)
        fim(g, receita=dict(macio=0.011, fio=190, forca=0.3, pernas=0.55), head=((0, 0.96, 0.74), 0.3))
