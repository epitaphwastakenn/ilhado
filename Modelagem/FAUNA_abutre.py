from FAUNA_areia import *

pena, dorso, voo, gola, couro, sombra = 'BarkDark', 'RootDark', 'Soot', 'CharFur', 'WormSkin', 'MangeSkin'
ombro, cotovelo, pulso, dedo = vec(0.1, 0.54, 0.08), vec(0.31, 0.55, 0.03), vec(0.57, 0.56, 0.11), vec(0.69, 0.557, 0.1)


def penugem(p, base, way, size, wide, tone, bone, up=(0, 1, 0), droop=0.06, blunt=0.55, back=None, rows=4):
    base, way, up = vec(*base), unit(vec(*way)), vec(*up)
    side = unit(np.cross(up, way))
    up = np.cross(way, side)
    grid = []
    for i in range(rows):
        t = i / (rows - 1)
        w = wide * (0.5 + 0.5 * math.sin(math.pi * min(0.5, t * 1.1))) * (1 if t < 0.8 else 1 - (1 - blunt) * (t - 0.8) / 0.2)
        mid = base + way * size * t - up * size * droop * t * t
        grid.append([mid - side * w - up * w * 0.16, mid + way * (0.05 * size if i == rows - 1 else 0), mid + side * w - up * w * 0.16])
    return p.sheet(grid, tone, bone, 0.005, 70, back)


def esculpe(f):
    f.bone('corpo', (0, 0.42, 0))
    f.bone('quadril', (0, 0.38, -0.08), 'corpo')
    f.bone('peito', (0, 0.46, 0.06), 'corpo')
    f.bone('pescoco', (0, 0.56, 0.13), 'peito')
    f.bone('pescoco2', (0, 0.62, 0.195), 'pescoco')
    f.bone('cabeca', (0, 0.7, 0.215), 'pescoco2')
    f.bone('mandibula', (0, 0.712, 0.262), 'cabeca')
    f.bone('cauda1', (0, 0.335, -0.215), 'quadril')
    for s, e in lados:
        flat = vec(s, 1, 1)
        f.bone('asa' + e, ombro * flat, 'peito')
        f.bone('antebraco' + e, cotovelo * flat, 'asa' + e)
        f.bone('ponta' + e, pulso * flat, 'antebraco' + e)
    for s, e in lados:
        f.bone('pernaT' + e, (s * 0.068, 0.36, -0.005), 'quadril')
        f.bone('canelaT' + e, (s * 0.078, 0.235, 0.05), 'pernaT' + e)
        f.bone('pataT' + e, (s * 0.075, 0.045, 0.01), 'canelaT' + e)
        f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.075, 0, 0.02), (0, 0, 1))
    m = Massa(0.0068, 0.03)
    m.on('pele', pena)
    m.ball((0, 0.415, -0.02), (0.112, 0.125, 0.175), 'corpo', 0.05, euler(-34))
    m.ball((0, 0.475, 0.07), (0.113, 0.125, 0.115), 'peito', 0.05)
    m.ball((0, 0.365, -0.145), (0.08, 0.07, 0.125), 'quadril', 0.05, euler(-32))
    m.cone((0, 0.34, -0.19), (0, 0.305, -0.265), 0.05, 0.026, 'cauda1', 0.03)
    m.chain([(0, 0.55, 0.11), (0, 0.615, 0.19), (0, 0.695, 0.212)], [0.06, 0.042, 0.034], ['pescoco', 'pescoco2'], 0.03)
    m.ball((0, 0.735, 0.24), (0.039, 0.039, 0.05), 'cabeca', 0.02)
    m.cone((0.018, 0.757, 0.262), (0.033, 0.75, 0.24), 0.012, 0.013, 'cabeca', 0.014, True)
    m.cone((0.034, 0.712, 0.225), (0.041, 0.668, 0.228), 0.012, 0.007, 'cabeca', 0.012, True)
    for s, e in lados:
        m.ball((s * 0.07, 0.34, 0.0), (0.052, 0.085, 0.07), 'pernaT' + e, 0.04, euler(20))
        m.cone((s * 0.075, 0.28, 0.035), (s * 0.078, 0.2, 0.045), 0.038, 0.02, 'pernaT' + e, 0.02)
        for a, b, ra, rb, bone in ((ombro - vec(0.02, 0, 0), cotovelo, 0.046, 0.029, 'asa'), (cotovelo, pulso, 0.029, 0.021, 'antebraco'), (pulso, dedo, 0.021, 0.01, 'ponta')):
            m.cone(a * vec(s, 1, 1), b * vec(s, 1, 1), ra, rb, bone + e, 0.025)
    m.on('gola', gola)
    for i in range(15):
        a = math.tau * i / 15
        ring = vec(math.sin(a) * 0.056, 0.578 - math.cos(a) * 0.03, 0.148 + math.cos(a) * 0.05)
        m.cone(ring, ring + vec(math.sin(a) * 0.034, -0.026 - 0.008 * (i % 2), math.cos(a) * 0.03 - 0.012), 0.022, 0.008, 'pescoco', 0.012)
    m.stain('pele', dorso, both_of(ragged(lambda p: (p[:, 1] - 0.47) * 0.8 - (p[:, 2] - 0.0) * 0.7, 5, 0.08, 0.016), lambda p: 0.15 - p[:, 2]))
    m.stain('pele', couro, both_of(lambda p: p[:, 1] - 0.572, lambda p: p[:, 2] - 0.1, lambda p: 0.1 - np.abs(p[:, 0])))
    m.stain('pele', sombra, ragged(any_of(inside(*pair(brush((0.03, 0.742, 0.262), (0.022, 0.015, 0.02)))), inside(brush((0, 0.66, 0.185), (0.02, 0.05, 0.02)))), 4, 0.03, 0.005))
    body = m.mesh(1900, fine=8)
    b = Massa(0.0036, 0.01)
    b.on('bico', 'CharLeatherDark')
    b.cone((0, 0.735, 0.275), (0, 0.728, 0.332), 0.0215, 0.0145, 'cabeca', 0.01)
    b.cone((0, 0.728, 0.332), (0, 0.694, 0.348), 0.0135, 0.0035, 'cabeca', 0.012)
    b.box((0, 0.694, 0.3), (0.03, 0.018, 0.04), 'cabeca', 0.003, None, 0.004, cut=True)
    b.stain('bico', 'OldBone', lambda p: p[:, 2] - 0.316)
    body.join(b.mesh(240, fine=7))
    j = Massa(0.0036, 0.01)
    j.on('bico', 'CharLeatherDark')
    j.cone((0, 0.707, 0.262), (0, 0.704, 0.328), 0.0145, 0.0055, 'mandibula', 0.008)
    body.join(j.mesh(90, fine=8))
    olho(body, (0.0295, 0.743, 0.262), 0.0095, 'BruteDark', 'cabeca', 60, 0, couro, 0.33, 14, (0.45, 0.45), gleam=1.4)
    for s, e in lados:
        body.tube([(s * 0.078, 0.235, 0.05), (s * 0.077, 0.14, 0.026), (s * 0.075, 0.045, 0.01), (s * 0.075, 0.024, 0.014)], [0.016, 0.0115, 0.0115, 0.013], 'WinterShade', 'canelaT' + e, 7)
        for a, size in ((-28, 0.066), (0, 0.078), (28, 0.066), (180, 0.046)):
            way = euler(0, a + s * 6) @ vec(0, 0, 1)
            o = vec(s * 0.075, 0.02, 0.014)
            body.tube([o, o + way * size * 0.5 + (0, 0.001, 0), o + way * size + (0, -0.007, 0)], [0.0125, 0.0105, 0.009], 'WinterShade', 'pataT' + e, 6)
            body.spike(o + way * size + (0, -0.006, 0), o + way * (size + 0.024) + (0, -0.016, 0), 0.007, 'Soot', 'pataT' + e, 5, (0, 0.005, 0), steps=2)
        F = vec(s, 1, 1)
        for i in range(8):
            a = math.radians(-96 + 104 * (i / 7) ** 0.9)
            base = mix(pulso, dedo, (i / 7) ** 0.8) + vec(0, -0.002 - 0.0012 * (i % 2), -0.004)
            penugem(body, base * F, vec(s * math.cos(a), 0.0, math.sin(a)), (0.25 + 0.115 * math.sin(i / 7 * 2.1)), 0.026, voo, 'ponta' + e, (0, 1, 0), 0.05, 0.4)
        for i in range(8):
            t = i / 7
            penugem(body, (mix(cotovelo, pulso, 0.02 + 0.95 * t) + vec(0, -0.004 - 0.0015 * (i % 2), -0.006)) * F, vec(s * 0.1 * (t - 0.3), -0.02, -1), 0.235 + 0.02 * t, 0.031, voo, 'antebraco' + e)
        for i in range(5):
            t = i / 4
            penugem(body, (mix(ombro, cotovelo, 0.12 + 0.82 * t) + vec(0, -0.002 - 0.0015 * (i % 2), -0.012)) * F, vec(-s * 0.05, -0.06, -1), 0.21, 0.034, dorso, 'asa' + e)
        for i in range(7):
            t = i / 6
            penugem(body, (mix(cotovelo, pulso, t) + vec(0, 0.012 + 0.0012 * (i % 2), 0.004)) * F, vec(0, -0.05, -1), 0.125, 0.029, 'CharFurDark', 'antebraco' + e, droop=0.05, rows=3)
        for i in range(4): penugem(body, (mix(ombro, cotovelo, 0.2 + 0.75 * i / 3) + vec(0, 0.02, 0.0)) * F, vec(0, -0.12, -1), 0.12, 0.036, pena, 'asa' + e, droop=0.04, rows=3)
        for i in range(3): penugem(body, (mix(pulso, dedo, 0.05 + 0.3 * i) + vec(0, 0.01, 0.002)) * F, vec(s * (0.15 + 0.35 * i), -0.03, -1), 0.115, 0.027, 'CharFurDark', 'ponta' + e, droop=0.05, rows=3)
    for i in range(7):
        u = (i - 3) / 3
        penugem(body, (u * 0.022, 0.315 - 0.002 * (i % 2) - 0.004 * abs(u), -0.235), vec(u * 0.42, -0.42, -1), 0.235 - 0.03 * abs(u), 0.027, voo, 'cauda1', (0, 1, -0.4), 0.03)
    f.part('Corpo', body)


def base_(d, t):
    d, t = unit(vec(*d)), vec(*t)
    t = unit(t - d * (d @ t))
    return np.stack([d, t, np.cross(d, t)], axis=1)


retos = [base_(b - a, (0, 0, -1)) for a, b in ((ombro, cotovelo), (cotovelo, pulso), (pulso, dedo))]
espelho = np.diag([-1.0, 1.0, 1.0])
fechada = [((0.12, -0.5, -0.86), (0.2, -0.85, 0.5)), ((0.06, 0.34, 0.94), (0.14, -0.93, 0.34)), ((-0.03, -0.42, -0.9), (0.12, -0.9, 0.42))]
aberta = [((1, 0.06, -0.1), (0, -0.02, -1)), ((1, 0.06, 0.25), (0, -0.02, -1)), ((1, 0.06, 0.0), (0, -0.02, -1))]
meia = [((0.72, 0.15, -0.68), (-0.5, -0.5, -0.7)), ((0.72, 0.12, 0.68), (0.45, -0.5, -0.7)), ((0.72, -0.1, -0.68), (-0.4, -0.5, -0.7))]


def asas(pose, left, right=None, mundo=False):
    pose.asa = []
    lean = euler(*vec(*pose.turns.get('corpo', (0, 0, 0)))) @ euler(*vec(*pose.turns.get('peito', (0, 0, 0))))
    for s, e, target in ((1, 'D', right or left), (-1, 'E', left)):
        if mundo:
            way = lean if s > 0 else espelho @ lean @ espelho
            target = [(way.T @ vec(*d), way.T @ vec(*t)) for d, t in target]
        pose.asa.append(target)
        before = np.eye(3)
        for name, rest, (d, t) in zip(('asa', 'antebraco', 'ponta'), retos, target):
            m = base_(d, t) @ rest.T
            if s < 0: m = espelho @ m @ espelho
            pose.turns[name + e] = eixos(before.T @ m)
            before = m
    return pose


def voo_em(frames, seconds, count):
    out = []
    for i in range(count):
        t = seconds * i / (count - 1)
        k = 0
        while k + 2 < len(frames) and t >= frames[k + 1][0]: k += 1
        a, b = frames[k], frames[k + 1]
        u = (b[2] if len(b) > 2 else ease)(min(1.0, max(0.0, (t - a[0]) / (b[0] - a[0]))))
        out.append(asas(blend(a[1], b[1], u), mistura(a[1].asa[1], b[1].asa[1], u), mistura(a[1].asa[0], b[1].asa[0], u)))
    return out


def mistura(a, b, t):
    return [(vec(*p) * (1 - t) + vec(*q) * t, vec(*u) * (1 - t) + vec(*v) * t) for (p, u), (q, v) in zip(a, b)]


def bate(u, lift=0.5):
    h, late, tip = math.sin(u), math.sin(u - 0.7), math.sin(u - 1.3)
    fold = max(0.0, math.cos(u))
    return [((1, lift * 1.35 * h + 0.1, -0.1 - 0.35 * fold), (0, -0.1 - 0.3 * math.cos(u), -1)), ((1, lift * 1.5 * late + 0.05, 0.25 + 0.4 * fold), (0, -0.05 - 0.35 * math.cos(u), -1)), ((1, lift * 1.9 * tip, 0.0 - 0.7 * fold), (-0.5 * fold, -0.3 * math.cos(u - 0.5), -1))]


def movimentos(f):
    def solto(t=0.0):
        b, s = onda(t, 2), onda(t)
        pose = Pose((0, -0.008 + 0.003 * b, 0), dict(corpo=(0.6 * b, 0, 0.8 * s), pescoco=(6 + 2 * b, 8 * s, 0), pescoco2=(4, 12 * s, 0), cabeca=(4, 24 * onda(t, 1, 0.07), 5 * onda(t, 2)), cauda1=(-4 + 2 * b, 0, 0)))
        return asas(pose, fechada)

    ciclo(f, 'parado', 4.4, 40, solto)
    calmo = solto()

    def andar(t):
        a, bob = onda(t, 1, 0.05), onda(t, 2, 0.1)
        pose = Pose((0.012 * a, -0.02 + 0.008 * bob, 0), dict(corpo=(4 + 2 * bob, 5 * a, 7 * a), pescoco=(10 + 7 * bob, -4 * a, -4 * a), pescoco2=(6, 0, 0), cabeca=(-8 - 7 * bob, 0, -3 * a), cauda1=(0, 0, 4 * a)))
        return asas(pose, mistura(fechada, meia, 0.06 + 0.04 * bob))

    f.clip('andar', 0.34 / 0.8, marcha(24, dict(TE=0.0, TD=0.5), 0.6, 0.34, 0.06, 46, andar), True, 0.34)

    def voar(t):
        u = math.tau * t
        pose = Pose((0, -0.035 * math.sin(u - 0.4), 0), dict(corpo=(36 + 3 * math.cos(u), 0, 0), pescoco=(-8, 0, 0), pescoco2=(4 - 3 * math.cos(u), 0, 0), cabeca=(-26, 0, 0), cauda1=(10 + 5 * math.cos(u), 0, 0), pernaTE=(34, 0, 0), pernaTD=(34, 0, 0), canelaTE=(46, 0, 0), canelaTD=(46, 0, 0), pataTE=(56, 0, 0), pataTD=(56, 0, 0)), limp=1.0)
        return asas(pose, bate(u), None, True)

    def planar(t):
        s, b = onda(t), onda(t, 2, 0.1)
        pose = Pose((0, 0.02 * s, 0), dict(corpo=(38 + b, 0, 7 * s), pescoco=(-4, 0, 0), pescoco2=(6, 0, 0), cabeca=(-20 + 6 * b, 20 * onda(t, 1, 0.2), -6 * s), cauda1=(12, 0, -12 * onda(t, 1, 0.1)), pernaTE=(36, 0, 0), pernaTD=(36, 0, 0), canelaTE=(48, 0, 0), canelaTD=(48, 0, 0), pataTE=(58, 0, 0), pataTD=(58, 0, 0)), limp=1.0)
        wing = lambda q: [((1, 0.16 + 0.03 * q, -0.06), (0, -0.04, -1)), ((1, 0.1 + 0.04 * q, 0.2), (0, -0.04, -1)), ((1, 0.28 + 0.1 * q, 0.02), (0, -0.05, -1))]
        return asas(pose, wing(b + s), wing(b - s), True)

    f.clip('correr', 7.2 / 9.0, [voar(i / 24) for i in range(24)], True, 7.2)
    f.clip('voar', 7.2 / 9.0, [voar(i / 24) for i in range(24)], True, 7.2)
    ciclo(f, 'planar', 4.6, 40, planar)

    def come(t):
        u = (t * 3) % 1
        pull = ease(min(1, max(0, (u - 0.45) / 0.2))) * ease(min(1, max(0, (1 - u) / 0.25)))
        side = onda(t)
        pose = Pose((0, -0.07 - 0.01 * pull, -0.03 * pull), dict(corpo=(40 - 10 * pull, 0, 0), pescoco=(42 - 14 * pull, 8 * side, 0), pescoco2=(34 - 22 * pull, 0, 0), cabeca=(-12 + 8 * pull, 0, 14 * side * pull), mandibula=(14 * (1 - pull), 0, 0), cauda1=(8, 0, 0)))
        return asas(pose, mistura(fechada, meia, 0.16 + 0.3 * pull))

    ciclo(f, 'comer', 3.0, 48, come)

    def dorme(t):
        b = onda(t, 2)
        pose = Pose((0, -0.17 + 0.003 * b, 0), dict(corpo=(8 + 0.8 * b, 0, 0), pescoco=(20, 0, 0), pescoco2=(-34, 0, 0), cabeca=(34 + b, 14, 0), cauda1=(18, 0, 0)))
        return asas(pose, fechada)

    ciclo(f, 'descansar', 4.4, 30, dorme)

    def toma_sol(t):
        b, s = onda(t, 2), onda(t)
        pose = Pose((0, -0.008, 0), dict(corpo=(-6 + b, 0, 1.5 * s), pescoco=(-4, 8 * s, 0), pescoco2=(-6, 6 * s, 0), cabeca=(4, 20 * onda(t, 1, 0.1), 0), cauda1=(-8, 0, 0)))
        sun = [((1, 0.22 + 0.02 * b, -0.2), (-0.1, -0.75, -0.65)), ((1, 0.06 + 0.03 * b, 0.35), (0.05, -0.75, -0.65)), ((1, -0.16, 0.0), (-0.1, -0.8, -0.6))]
        return asas(pose, sun, None, True)

    f.clip('abrir_asa', 0.9, voo_em([(0, calmo), (0.25, asas(calmo.copy(), mistura(fechada, meia, 0.8))), (0.9, toma_sol(0))], 0.9, 20))
    ciclo(f, 'tomar_sol', 4.0, 30, toma_sol)
    chega, freia, toca = voar(0.2), voar(0.25), solto()
    freia = Pose((0, 0.12, -0.04), dict(corpo=(-20, 0, 0), pescoco=(12, 0, 0), pescoco2=(10, 0, 0), cabeca=(6, 0, 0), cauda1=(-34, 0, 0), pernaTE=(-34, 0, 0), pernaTD=(-34, 0, 0), canelaTE=(24, 0, 0), canelaTD=(24, 0, 0)), limp=1.0)
    alto = asas(freia.copy(), [((1, 0.5, 0.1), (0, -0.8, -0.6)), ((1, 0.35, 0.5), (0, -0.85, -0.5)), ((1, 0.3, 0.2), (0, -0.85, -0.5))], None, True)
    baixo = asas(freia.copy(), [((1, -0.1, 0.45), (0, -0.6, -0.8)), ((1, -0.25, 0.6), (0, -0.6, -0.8)), ((1, -0.3, 0.3), (0, -0.6, -0.8))], None, True)
    pisa = asas(Pose((0, -0.09, 0.02), dict(corpo=(14, 0, 0), pescoco=(8, 0, 0), cabeca=(-8, 0, 0), cauda1=(6, 0, 0))), [((1, 0.45, -0.2), (0, -0.4, -0.9)), ((1, 0.4, 0.3), (0, -0.4, -0.9)), ((1, 0.35, 0), (0, -0.4, -0.9))], None, True)
    arruma = asas(solto().copy(), mistura(fechada, meia, 0.8))
    f.clip('pousar', 1.5, voo_em([(0, chega), (0.25, alto), (0.4, baixo), (0.55, alto), (0.7, baixo), (0.85, pisa, quick), (1.15, arruma), (1.5, calmo)], 1.5, 44))
    encolhe = asas(Pose((0, -0.12, -0.02), dict(corpo=(20, 0, 0), pescoco=(0, 0, 0), cabeca=(-14, 0, 0))), [((1, 0.75, -0.2), (0, -0.3, -1)), ((1, 0.7, 0.2), (0, -0.3, -1)), ((1, 0.7, 0), (0, -0.3, -1))], None, True)
    empurra = asas(Pose((0, 0.16, 0.05), dict(corpo=(16, 0, 0), cabeca=(-14, 0, 0), cauda1=(-10, 0, 0), pernaTE=(20, 0, 0), pernaTD=(20, 0, 0), canelaTE=(10, 0, 0), canelaTD=(10, 0, 0), pataTE=(40, 0, 0), pataTD=(40, 0, 0)), limp=1.0), [((1, -0.5, 0.2), (0, 0.1, -1)), ((1, -0.55, 0.4), (0, 0.1, -1)), ((1, -0.5, 0.1), (0, 0.1, -1))], None, True)
    f.clip('decolar', 0.95, voo_em([(0, calmo), (0.32, encolhe, quick), (0.55, empurra, heavy), (0.95, voar(0.2))], 0.95, 28))
    cai = asas(Pose((0, -0.16, 0), dict(corpo=(26, 0, -24), pescoco=(20, 0, 0), pescoco2=(20, 0, 0), cabeca=(10, 0, 0), mandibula=(20, 0, 0))), mistura(fechada, meia, 0.9))
    largada = [((1, -0.02, -0.35), (0, 0.12, -1)), ((1, -0.02, 0.35), (0, 0.12, -1)), ((1, -0.02, -0.2), (0, 0.12, -1))]
    fim_ = asas(Pose((0, -0.3, 0), dict(corpo=(38, 0, 0), pescoco=(18, 22, 0), pescoco2=(2, 26, 0), cabeca=(-12, 20, 40), mandibula=(20, 0, 0), cauda1=(-14, 0, 0), pernaTE=(50, 0, -14), pernaTD=(50, 0, 14), canelaTE=(24, 0, 0), canelaTD=(24, 0, 0), pataTE=(50, 0, 0), pataTD=(50, 0, 0)), limp=1.0), largada, None, True)
    low = min(p.points[:, 1].min() for _, p in f.posed(fim_))
    fim_.move[1] -= low
    f.clip('morrer', 1.3, voo_em([(0, calmo), (0.3, cai, quick), (0.7, fim_, heavy), (1.3, fim_)], 1.3, 28))


if __name__ == '__main__':
    f = bicho('abutre', esculpe)
    movimentos(f)
    fim(f, receita=dict(trato='pena', macio=0.006, fio=240, forca=0.5), head=((0, 0.7, 0.24), 0.16), gap=1.15, mostra=(('parado', 0), ('planar', 0.1), ('tomar_sol', 0), ('morrer', 1)))
