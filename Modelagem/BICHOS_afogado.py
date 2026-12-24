from BICHOS_fundo import *
from DEADZONE_mortos import trousers


def corpo_afogado():
    body = Fundo('afogado', hip=0.9, knee=0.48, ankle=0.1, waist=1.0, chest=1.16, neck=1.4, top=1.9, shoulder=(0.225, 1.305, -0.01), elbow=(0.292, 0.985, -0.025), wrist=(0.318, 0.675, 0.01), stance=0.118)
    for name, p in (('panoE', (-0.14, 0.95, 0.0)), ('panoD', (0.14, 0.95, 0.0)), ('panoT', (0, 0.96, -0.12)), ('panoF', (0, 0.96, 0.12))): body.bone(name, p, 'quadril')
    body.bone('panoC', (0, 1.66, -0.15), 'cabeca')
    return body


def cabeca(body, seed=1, eyes=(1, 1), kelp=True, crust=0, torn=False):
    neck = body.m['neck']
    P = lambda x, y, z: vec(x, neck + y, z)
    pile, glow = Pile(), Pile()
    m = Massa(0.0092, 0.028)
    m.on('pele', pele)
    m.ball(P(0, 0.33, -0.01), (0.168, 0.17, 0.19), 'cabeca', 0.05)
    m.ball(P(0, 0.235, 0.045), (0.145, 0.12, 0.15), 'cabeca', 0.06)
    m.ball(P(0, 0.4, 0.07), (0.115, 0.075, 0.1), 'cabeca', 0.05)
    m.ball(P(0.11, 0.268, 0.098), (0.066, 0.062, 0.062), 'cabeca', 0.03, None, True)
    m.cone(P(0.128, 0.17, 0.035), P(0.05, 0.17, 0.168), 0.034, 0.032, 'cabeca', 0.03, True)
    m.ball(P(0.148, 0.2, 0.0), (0.03, 0.055, 0.05), 'cabeca', 0.03, None, True, True)
    m.ball(P(0, 0.262, 0.2), (0.03, 0.05, 0.03), 'cabeca', 0.03)
    if crust: m.ball(P(crust * 0.12, 0.36, 0.05), (0.095, 0.12, 0.13), 'cabeca', 0.05)
    for s in (-1, 1): m.ball(P(s * 0.014, 0.222, 0.216), (0.008, 0.024, 0.02), 'cabeca', 0.004, euler(0, 0, s * -12), cut=True)
    for s, there in zip((-1, 1), eyes):
        if there: m.ball(P(s * 0.112, 0.27, 0.152), (0.048, 0.044, 0.04), 'cabeca', 0.014, euler(0, s * 22, s * 14), cut=True)
    m.box(P(0, 0.12, 0.13), (0.098, 0.045, 0.12), 'cabeca', 0.012, None, 0.025, cut=True)
    if torn: m.cone(P(0.08, 0.14, 0.17), P(0.165, 0.2, 0.05), 0.026, 0.012, 'cabeca', 0.006, cut=True)
    m.cone(P(0, -0.09, -0.02), P(0, 0.17, -0.03), 0.074, 0.074, 'cabeca', 0.045)
    m.cone(P(0.03, -0.07, 0.035), P(0.085, 0.14, -0.005), 0.017, 0.019, 'cabeca', 0.02, True)
    m.on('pele').cone(P(0, -0.1, -0.02), P(0, -0.02, -0.02), 0.07, 0.066, 'peito', 0.03)
    for i in range(3):
        for s in (-1, 1): m.cone(P(s * 0.066, 0.075 - i * 0.034, 0.05 - i * 0.006), P(s * 0.092, 0.095 - i * 0.034, -0.035), 0.0075, 0.0095, 'cabeca', 0.003, cut=True)
    m.stain('pele', 'DeepMaw', inside(*[q for i in range(3) for q in pair(stroke(P(0.064, 0.074 - i * 0.034, 0.05 - i * 0.006), P(0.092, 0.095 - i * 0.034, -0.036), 0.0105, 0.0125))]))
    m.stain('pele', escura, any_of(ragged(inside(brush(P(0.06, 0.46, -0.04), (0.12, 0.08, 0.14))), seed, 0.09, 0.02), inside(*[brush(P(s * 0.114, 0.268, 0.14), (0.072, 0.064, 0.06), euler(0, s * 22, s * 14)) for s, there in zip((-1, 1), eyes) if there])))
    m.stain('pele', 'DeepMaw', inside(*[brush(P(s * 0.112, 0.27, 0.15), (0.05, 0.046, 0.05), euler(0, s * 22, s * 14)) for s, there in zip((-1, 1), eyes) if there]))
    m.stain('pele', clara, ragged(both_of(inside(brush(P(0, 0.17, 0.12), (0.13, 0.045, 0.12))), lambda p: p[:, 1] - P(0, 0.15, 0)[1]), seed, 0.05, 0.012))
    if torn: m.stain('pele', 'DeepMaw', ragged(inside(stroke(P(0.075, 0.14, 0.17), P(0.168, 0.203, 0.05), 0.04, 0.026)), seed, 0.05, 0.01))
    m.stain('pele', 'CharMouth', both_of(lambda p: P(0, 0.152, 0)[1] - p[:, 1], inside(brush(P(0, 0.12, 0.11), (0.112, 0.05, 0.115)))))
    if crust: m.stain('pele', 'MummyCloth', ragged(inside(brush(P(crust * 0.14, 0.36, 0.04), (0.105, 0.15, 0.15))), seed + 2, 0.06, 0.025))
    if kelp:
        m.on('alga', 'KelpDark', 0.008)
        m.ball(P(0.0, 0.345, -0.028), (0.183, 0.176, 0.198), 'cabeca', 0.02)
        m.ball(P(0.02, 0.27, 0.16), (0.2, 0.2, 0.15), 'cabeca', 0.02, cut=True)
        m.ball(P(-0.05, 0.42, 0.15), (0.09, 0.1, 0.1), 'cabeca', 0.02, cut=True)
        m.box(P(0, 0.12, 0), (0.3, 0.13, 0.3), 'cabeca', 0.02, euler(-10), 0.0, cut=True)
        m.stain('alga', 'KelpLight', ragged(both_of(inside(brush(P(0.05, 0.5, -0.02), (0.05, 0.12, 0.2))), lambda p: p[:, 1] - P(0, 0.38, 0)[1]), seed, 0.05, 0.03))
    pile.join(m.mesh(1500, fine=5.2))
    for s, there in zip((-1, 1), eyes):
        if not there: continue
        look = euler(6, s * 24)
        c = P(s * 0.108, 0.268, 0.112)
        olho(pile, glow, c, 0.046 * there, look, 'cabeca', tilt=s * 18, angry=s * 16, open_=0.29)
    random = sorte.Random(seed)
    for i in range(11):
        u = (i - 5) / 5
        a = u * 1.15
        p = P(math.sin(a) * 0.09, 0.158, 0.075 + math.cos(a) * 0.098)
        long = random.uniform(0.032, 0.064) * (1.25 if abs(i - 5) == 2 else 1)
        pile.spike(p, p + vec(math.sin(a) * 0.012, -long, math.cos(a) * 0.014), 0.0085, 'CharTeeth', 'cabeca', 5, (0, 0, 0.004), 70, False, 2)
    j = Massa(0.0082, 0.03)
    j.on('pele', pele)
    J = lambda x, y, z: P(x, y - 0.012, z)
    j.cone(J(0.128, 0.165, 0.0), J(0.098, 0.052, 0.1), 0.03, 0.033, 'mandibula', 0.02, True)
    j.cone(J(0.098, 0.052, 0.1), J(0.0, 0.034, 0.172), 0.033, 0.035, 'mandibula', 0.03, True)
    j.ball(J(0, 0.036, 0.075), (0.092, 0.026, 0.09), 'mandibula', 0.02)
    j.ball(J(0, 0.098, 0.085), (0.075, 0.036, 0.085), 'mandibula', 0.012, cut=True)
    j.stain('pele', clara, lambda p: J(0, 0.024, 0)[1] - p[:, 1])
    j.stain('pele', 'CharMouth', inside(brush(J(0, 0.1, 0.085), (0.088, 0.046, 0.1))))
    pile.join(j.mesh(420, fine=5.5))
    for i in range(10):
        u = (i - 4.5) / 4.5
        a = u * 1.2
        p = J(math.sin(a) * 0.092, 0.062, 0.076 + math.cos(a) * 0.1)
        long = random.uniform(0.032, 0.07)
        pile.spike(p, p + vec(math.sin(a) * 0.014, long, math.cos(a) * 0.012), 0.0085, 'CharTeeth', 'mandibula', 5, (0, 0, 0.005), 70, False, 2)
    pile.sphere(J(0, 0.076, 0.085), (0.04, 0.013, 0.07), 'DeepBlack', 'mandibula', euler(8), 5, 9)
    for s in (-1, 1):
        a, b = P(s * 0.108, 0.168, 0.06), J(s * 0.094, 0.066, 0.066)
        both = lambda q, a=a, b=b: {'cabeca': np.clip((q[:, 1] - b[1]) / (a[1] - b[1]), 0, 1), 'mandibula': 1 - np.clip((q[:, 1] - b[1]) / (a[1] - b[1]), 0, 1)}
        pile.tube([a, (a + b) / 2 - (s * 0.008, 0, 0.004), b], [0.02, 0.011, 0.02], 'DeepMaw', both, 6)
    return m, pile, glow, P


def cabeleira(pile, m, P, seed=1, count=13, front=(-62, -38, -84, 66, 88), root=0.3, out=0.0):
    random = sorte.Random(seed * 3 + 1)
    drop = P(0, 0.26, 0)[1]

    def cair(points):
        points = np.asarray(points, float)
        t = np.clip((drop - points[:, 1]) / 0.12, 0, 1) * (points[:, 2] < 0.05)
        return {'cabeca': 1 - t, 'panoC': t}

    for i in range(count):
        a = math.radians(98 + 164 * (i + 0.5) / count + random.uniform(-7, 7))
        d = vec(math.sin(a), 0, math.cos(a))
        long = random.choice((0.12, 0.2, 0.3, 0.36)) + random.uniform(0, 0.06)
        top = onto(m, P(0, root + 0.04, -0.02), d + vec(0, 0.25, 0), 0.002 + out, 0.4)[0]
        mid = onto(m, P(0, root - 0.06, -0.02), d, 0.014 + out, 0.4)[0]
        low = P(d[0] * 0.2, 0.08 - long * 0.2, -0.03 + d[2] * 0.2)
        end = P(d[0] * 0.22, 0.06 - long, -0.05 + d[2] * 0.23)
        wide = random.uniform(0.055, 0.075) if i % 3 else random.uniform(0.1, 0.13)
        alga(pile, [top, mid, low, end], wide, 'KelpLight' if i % 4 == 1 else 'KelpDark', cair, 0.008, 0.45, seed * 10 + i)
    for a0 in front:
        a = math.radians(a0)
        top = onto(m, P(0, 0.36, 0.0), (math.sin(a) * 0.75, 0.7, math.cos(a) * 0.6), 0.0 + out, 0.4)[0]
        brow = onto(m, P(0, 0.35, 0.0), (math.sin(a), 0.0, math.cos(a)), 0.014 + out, 0.4)[0]
        cheek = onto(m, P(0, 0.22, 0.0), (math.sin(a), 0, math.cos(a)), 0.03 + out, 0.4)[0]
        reach = random.uniform(-0.2, 0.02)
        alga(pile, [top, brow, cheek, vec(cheek[0] * 1.03, P(0, reach, 0)[1], cheek[2] * 0.95)], random.uniform(0.05, 0.08), 'KelpDark' if abs(a0) > 60 else 'KelpLight', 'cabeca', 0.008, 0.45, seed * 20 + int(a0))
    return pile


def tronco(body, seed=1):
    m = Massa(0.0114, 0.042)
    flesh(m, body, pele, 0.98, belly=0.035)
    chest, waist = body.m['chest'], body.m['waist']
    m.ball((0.0, waist, 0.07), (0.125, 0.105, 0.085), 'tronco', 0.05)
    m.ball((-0.15, chest + 0.2, -0.07), (0.115, 0.095, 0.1), 'peito', 0.06)
    m.ball((-0.21, chest + 0.235, -0.055), (0.085, 0.085, 0.095), 'peito', 0.05)
    for i in range(4):
        for s in (-1, 1): m.cone((s * 0.05, chest + 0.1 - i * 0.045, 0.118 - i * 0.004), (s * 0.158, chest + 0.075 - i * 0.05, 0.04), 0.0075, 0.0075, 'peito', 0.012, cut=True)
    m.stain('pele', clara, ragged(inside(brush((0, waist + 0.03, 0.1), (0.105, 0.19, 0.12)), brush((0, chest + 0.11, 0.1), (0.075, 0.08, 0.07))), seed, 0.1, 0.02))
    for s, e in lados: m.stain('pele', escura, ragged(both_of(along(body.at('antebraco' + e), body.at('mao' + e), 0.4, 3), lambda p, s=s: p[:, 0] * s - 0.2), seed + s, 0.08, 0.03))
    m.stain('pele', escura, ragged(inside(brush((-0.17, chest + 0.18, -0.09), (0.18, 0.16, 0.15)), brush((0.1, chest + 0.02, -0.14), (0.08, 0.12, 0.08)), brush(mix(body.at('bracoD'), body.at('antebracoD'), 0.6), (0.08, 0.07, 0.08))), seed + 4, 0.1, 0.03))
    m.stain('pele', 'MummyCloth', ragged(inside(brush((-0.2, chest + 0.27, -0.06), (0.125, 0.09, 0.115))), seed + 5, 0.07, 0.03))
    return m


def garra(pile, body, s, seed=1, scale=1.42):
    hand(pile, body, s, escura, 'CharTeeth', scale, 16, 2.5, 1.35, 0.05, None, 480, 1.12, 4, (), seed)
    e = 'E' if s < 0 else 'D'
    wrist, elbow = body.at('mao' + e), body.at('antebraco' + e)
    down = unit(wrist - elbow)
    ahead = unit(vec(0, 0, 1) - down * down[2])
    side = unit(np.cross(down, ahead)) * -s
    P = lambda d, z, i: wrist + (down * d + ahead * z + side * i) * scale
    rows = [[P(0.07, z * 0.7, 0.002), P(0.115, z * 0.98, 0.006), P(0.145 - 0.018 * abs(math.sin(z * 100)), z * 1.25, 0.014)] for z in np.linspace(0.042, -0.042, 9)]
    return pile.sheet(rows, 'DeepBlue', 'dedos' + e, 0.007, 60)


def recife(pile, body, m, seed=1, layer='pele'):
    hump = vec(-0.19, body.m['chest'] + 0.26, -0.06)
    colonia(pile, m, hump, (-0.35, 1, -0.15), 0.115, 12, (0.03, 0.066), dono(m), seed + 7, None, 0.72)
    colonia(pile, m, hump + (0.05, -0.05, 0), (0.1, 0.35, -1), 0.13, 8, (0.022, 0.042), dono(m), seed + 6, None, 0.8)
    a, b = body.at('bracoE'), body.at('antebracoE')
    colonia(pile, m, mix(a, b, 0.3), unit(vec(-1, 0.9, -0.1)), 0.1, 8, (0.018, 0.036), dono(m), seed + 8)
    for q, d, size, spin in (((-0.12, 0.27, 0.0), (-0.1, 0.7, 1), 0.056, 20), ((-0.19, 0.25, 0.02), (-0.5, 0.5, 1), 0.048, -24), ((-0.075, 0.24, 0.02), (0.1, 0.4, 1), 0.042, 50)):
        spot, n = onto(m, vec(q[0], body.m['chest'] + q[1], q[2]), d, -0.004, 0.4)
        mexilhao(pile, spot, n, size, 'peito', spin)
    return pile


def luzes(glow, body, m, chest=True):
    for s, e in lados:
        b, c = body.at('antebraco' + e), body.at('mao' + e)
        out = unit(np.cross(unit(c - b), vec(0, 0, 1))) * s
        if out[0] * s < 0: out = -out
        pingos(glow, m, [mix(b, c, t) for t in (0.1, 0.32, 0.54, 0.76)], tuple(out + vec(0, 0, 0.35)), 0.0115, 'antebraco' + e)
    if chest: pingos(glow, m, [(s * 0.03, 1.22 - i * 0.062, 0) for i in range(5) for s in (1, -1)], lambda p: (math.copysign(0.85, p[0]), 0, 0.6), 0.0125, 'peito')
    return glow


def sondador(body, seed=1):
    m = tronco(body, seed)
    tone = 'JumpOrange'
    trousers(m, body, tone, (0.62, 0.97), 0.026, seed + 3, dirt='KelpDark')
    m.stain('calca', 'Rust', ragged(inside(brush((-0.12, 0.72, 0.09), (0.08, 0.13, 0.08)), brush((0.15, 0.55, 0.02), (0.08, 0.1, 0.1))), seed, 0.09, 0.03))
    m.on('laco', tone, 0.01)
    m.ball((0, 0.962, -0.0), (0.186, 0.046, 0.148), 'quadril', 0.02)
    m.cone((-0.13, 0.96, 0.09), (0.13, 0.975, 0.09), 0.044, 0.044, 'quadril', 0.02)
    m.ball((0.02, 0.95, 0.158), (0.05, 0.045, 0.038), 'quadril', 0.012)
    pile, glow = m.mesh(2600), Pile()
    for x, w, low in ((-0.045, 0.1, 0.56), (0.085, 0.105, 0.62)):
        grid = []
        for i in range(6):
            t = i / 5
            c = vec(x * (0.6 + 0.7 * t), 0.945 - (0.945 - low) * t, 0.18 + 0.03 * math.sin(t * 2.4))
            grid.append([c - (w * (0.35 + 0.65 * t) / 2, 0, 0.006), c + (0, 0, 0.014), c + (w * (0.35 + 0.65 * t) / 2, 0, -0.006)])
        pile.sheet(grid[::-1], tone, 'panoF', 0.02, 60)
        c = vec(x * 1.18, low + 0.075, 0.194)
        pile.sheet([[c + vec(-w * 0.52, -0.02, 0.002), c + vec(0, -0.02, 0.024), c + vec(w * 0.52, -0.02, 0.002)], [c + vec(-w * 0.5, 0.02, 0.0), c + vec(0, 0.02, 0.022), c + vec(w * 0.5, 0.02, 0.0)]], 'Hazard', 'panoF', 0.03, 60)
    for s, e in lados: band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.72, 0.036, 'Hazard', layer='calca')
    band(pile, m, body.at('coxaD'), body.at('canelaD'), 0.83, 0.02, 'EyeWhite', layer='calca')
    for s in (-1, 1): garra(pile, body, s, seed + s)
    boot(pile, body, 1, 'CharLeatherDark', 'Rubber', 0.2, 'Hazard', scale=1.18)
    foot(pile, body, -1, escura, 'CharTeeth', 1.3, 420, None, 0.03, 4, 1.25)
    recife(pile, body, m, seed)
    luzes(glow, body, m)
    corda(pile, m, 1.1, 0.13)
    return pile, glow


def corda(pile, m, y, tilt, layer=None, bone=None, thick=0.0155):
    rope = []
    for i in range(31):
        a = math.tau * i / 30
        d = vec(math.sin(a), 0, math.cos(a))
        rope.append(onto(m, (0, y + tilt * math.sin(a - 0.5), 0), d, thick * 0.75, 0.5, layer)[0])
    return pile.tube(rope, [thick] * 31, 'Rope', bone or follow(m), 6, 70, 1.0, (0, 1, 0), False)


def naufrago(body, seed=1):
    m = tronco(body, seed + 20)
    trousers(m, body, 'ClothNavy', (0.44, 0.4), 0.026, seed + 5, 0.94, dirt=None)
    m.stain('calca', 'DeepBlack', ragged(inside(brush((0.1, 0.78, 0.09), (0.09, 0.1, 0.08)), brush((-0.12, 0.7, -0.08), (0.08, 0.1, 0.08))), seed, 0.09, 0.03))
    m.cover('pele', 'colete', 'LifeVest', ('peito', 'tronco'), 0.05, blend=0.0)
    m.box((0, 0.5, 0), (0.5, 0.52, 0.5), 'tronco', 0.01, None, 0.0, cut=True)
    m.ball((0, body.m['neck'] + 0.02, 0.03), (0.115, 0.12, 0.13), 'peito', 0.02, cut=True)
    m.box((0.0, 1.2, 0.2), (0.012, 0.4, 0.16), 'peito', 0.015, None, 0.0, cut=True)
    for s in (-1, 1): m.ball((s * 0.255, 1.22, -0.01), (0.09, 0.15, 0.12), 'peito', 0.02, cut=True)
    m.ball((-0.22, 1.42, -0.05), (0.15, 0.13, 0.17), 'peito', 0.01, cut=True)
    m.stain('colete', 'BrassDark', ragged(any_of(lambda p: 1.055 - p[:, 1], inside(brush((0.12, 1.2, 0.15), (0.07, 0.06, 0.08)))), seed + 1, 0.09, 0.03))
    pile, glow = m.mesh(2700), Pile()
    for y in (1.1, 1.23): 
        strap(pile, ring_on(m, y, 26, 0.006, layer='colete'), 0.03, 'CharStrap', follow(m), 0.012, lambda p: vec(p[0], 0, p[2]))
        spot, n = onto(m, (0.045, y, 0), (0, 0, 1), 0.016, layer='colete')
        pile.block(spot, (0.055, 0.044, 0.016), 'ClothBlack', 'peito' if y > 1.15 else 'tronco', 0.004, facing(n))
    for s in (-1, 1): plate_on(pile, m, (s * 0.1, 1.315, 0), (0, 0.1, 1), (0.05, 0.034), 'EyeWhite', 'peito', 0.002, 0.003, s * -8, 0.008)
    spot, n = onto(m, (-0.11, 1.17, 0), (0, 0, 1), 0.014, layer='colete')
    pile.tube([spot, spot + (0, -0.045, 0.004)], [0.013, 0.013], 'ClothRed', 'peito', 6)
    for s in (-1, 1):
        garra(pile, body, s, seed + s + 3)
        foot(pile, body, s, escura, 'CharTeeth', 1.3, 400, None, 0.03, 4, 1.25)
    recife(pile, body, m, seed + 30)
    luzes(glow, body, m, False)
    corda(pile, m, 0.955, 0.012, None, 'quadril', 0.017)
    end = onto(m, (0.09, 0.95, 0), (0.2, 0, 1), 0.02)[0]
    pile.tube([end, end + (0.02, -0.08, 0.03), end + (0.0, -0.2, 0.03), end + (0.02, -0.33, 0.015)], [0.017, 0.016, 0.015, 0.018], 'Rope', 'panoF', 6)
    return pile, glow


def pescado(body, seed=1):
    from DEADZONE_mortos import shirt, sleeves
    m = tronco(body, seed + 40)
    trousers(m, body, 'ClothOlive', (0.97, 0.7), 0.024, seed + 7, 0.95, dirt='KelpDark')
    shirt(m, body, 'DeepBlue', 0.9, 0.018, 6, seed + 8, neck=(0.105, 0.11, 0.12))
    sleeves(m, body, 'DeepBlue', (0.4, 0.62), 0.024, torn=(6, 6), seed=seed + 9)
    m.stain('camisa', 'DeepBlack', ragged(inside(brush((0.07, 1.02, 0.12), (0.09, 0.1, 0.08)), brush((-0.08, 1.2, -0.12), (0.1, 0.1, 0.08))), seed, 0.09, 0.03))
    m.on('camisa').ball((0.1, 1.09, 0.13), (0.05, 0.07, 0.06), 'tronco', 0.006, cut=True)
    pile, glow = m.mesh(2700), Pile()
    rings = {}
    levels = [1.33, 1.25, 1.17, 1.09, 1.01, 0.93]
    count = 14
    for k, y in enumerate(levels):
        line = []
        for i in range(count):
            a = math.tau * (i + 0.5 * (k % 2)) / count
            sag = -0.014 * math.cos(a * 2 + 1)
            line.append(onto(m, (0, y + sag, 0), (math.sin(a), 0.0, math.cos(a)), 0.014, 0.6, 'camisa' if y > 0.92 else None)[0])
        rings[k] = line
    skin_ = follow(m)
    torso = lambda p: {k: v for k, v in skin_(p).items()}
    for k in range(len(levels) - 1):
        for i in range(count):
            for step in (0, 1):
                j = (i + step - (0 if k % 2 else 1)) % count
                a, b = rings[k][i], rings[k + 1][j]
                if np.linalg.norm(a - b) > 0.24: continue
                pile.tube([a, b], [0.0068, 0.0068], 'Rope', torso, 4, 80, 1.0, (0.1, 0.2, 1), False)
    for k, i, tone in ((0, 2, 'ClothRed'), (0, 9, 'EyeWhite'), (2, 0, 'ClothRed'), (5, 3, 'EyeWhite'), (5, 6, 'ClothRed'), (5, 11, 'ClothRed'), (3, 10, 'EyeWhite')):
        spot = rings[k][i]
        d = unit(vec(spot[0], 0.1, spot[2]))
        pile.sphere(spot + d * 0.026, (0.034, 0.045, 0.034), tone, 'peito' if k < 2 else 'tronco' if k < 4 else 'quadril', None, 6, 8)
    for s in (-1, 1): garra(pile, body, s, seed + s + 5)
    boot(pile, body, -1, 'PaintGreen', 'Rubber', 0.26, None, scale=1.18)
    foot(pile, body, 1, escura, 'CharTeeth', 1.3, 420, None, 0.03, 4, 1.25)
    recife(pile, body, m, seed + 50)
    luzes(glow, body, m, False)
    for i, a in enumerate((150, 205, 95, -80)):
        t = math.radians(a)
        d = vec(math.sin(t), 0, math.cos(t))
        spot = onto(m, (0, 0.93, 0), d, 0.02, 0.6)[0]
        alga(pile, [spot + (0, 0.05, 0), spot, spot + d * 0.05 + (0, -0.2, 0), spot + d * 0.05 + (0, -0.36 - 0.06 * (i % 2), 0)], 0.09, 'KelpDark' if i % 2 else 'KelpLight', 'panoT' if d[2] < -0.3 else 'panoD' if d[0] > 0 else 'panoE', 0.009, 0.4, seed + i, tuple(d))
    return pile, glow


def cara(body, which):
    if which == 0:
        m, pile, glow, P = cabeca(body, 1)
        cabeleira(pile, m, P, 1)
        colonia(pile, m, P(-0.15, 0.42, -0.03), (-1, 0.6, 0.0), 0.08, 6, (0.018, 0.034), 'cabeca', 9)
    elif which == 1:
        m, pile, glow, P = cabeca(body, 5, (0, 1.12), True, -1)
        cabeleira(pile, m, P, 5, 8, (74, 96), 0.3)
        colonia(pile, m, P(-0.12, 0.36, 0.06), (-0.75, 0.3, 0.8), 0.115, 15, (0.022, 0.05), 'cabeca', 4, None, 0.7)
        colonia(pile, m, P(-0.08, 0.42, -0.02), (-0.5, 1, -0.1), 0.1, 9, (0.02, 0.044), 'cabeca', 6, None, 0.75)
        for q, d, size, spin in (((-0.13, 0.22, 0.06), (-0.8, -0.1, 0.8), 0.042, 10), ((-0.16, 0.24, 0.0), (-1, -0.1, 0.1), 0.046, -30)):
            spot, n = onto(m, P(*q) * vec(0.3, 1, 1), d, -0.004, 0.4)
            mexilhao(pile, spot, n, size, 'cabeca', spin)
    else:
        m, pile, glow, P = cabeca(body, 8, (0.9, 1), False, 0, True)
        cabeleira(pile, m, P, 8, 12, (-70, 58, 82), 0.27, 0.01)
        dome_hat(pile, body, 'Hazard', 'capacete', 0.98, None, (-7, 0, 9), 'Rubber')
        colonia(pile, m, P(0.12, 0.3, -0.05), (1, 0.1, -0.2), 0.06, 4, (0.016, 0.026), 'cabeca', 12)
    return pile, glow


andar = {'quadril': (12, 6, 3), 'tronco': (14, -4, 3), 'peito': (18, -8, 5), 'cabeca': (-34, 12, 16), 'mandibula': (20, 0, 5), 'coxaE': (-42, -4, -4), 'canelaE': (28, 0, 0), 'peE': (4, 0, 0), 'coxaD': (6, 10, 3), 'canelaD': (22, 0, 0), 'peD': (-24, 0, 0), 'bracoE': (-64, 10, -10), 'antebracoE': (-30, 0, 0), 'maoE': (-18, 0, 0), 'bracoD': (-26, -8, 12), 'antebracoD': (-34, 0, 0), 'dedosE': (0, 0, -10), 'dedosD': (0, 0, 10)}


def afogado(looks=(0, 1, 2), heads=(0, 1, 2)):
    body = corpo_afogado()
    makes = (('sondador', sondador), ('naufrago', naufrago), ('pescado', pescado))
    for i in looks: body.wear(makes[i][0], *makes[i][1](body))
    for i in heads: body.wear('h%d' % i, *cara(body, i), kind='cabeca')
    return body


if __name__ == '__main__':
    from DEADZONE_base import args
    options = args()
    body = afogado()
    for n, p, _ in body.parts: print(n, len(p.faces))
    if 'exporta' in options: body.finish()
    else:
        row = []
        for i, look in enumerate(('sondador', 'naufrago', 'pescado')):
            x = 2.7 - i * 2.6
            row += [(body, andar, x, 0, 22, (look, 'h%d' % i)), (body, {}, x - 1.15, 0, 200 if 'costas' not in options else 100, (look, 'h%d' % i))]
        mostra('afogado', row, size=(2000, 760), look=(0, 0.95, 0), eye=(0, 1.35, 9.0), lens=50)
        close = [(body, andar, 1.1 - i * 1.1, 0, 12, (look, 'h%d' % i)) for i, look in enumerate(('sondador', 'naufrago', 'pescado'))]
        mostra('afogado_perto', close, size=(1500, 700), look=(0, 1.35, 0.2), eye=(0, 1.5, 4.2), lens=50)
