from BICHOS_fundo import *

lona, sombra, cobre, patina = 'DiverCanvas', 'DiverCanvasDark', 'CopperWorn', 'Verdigris'


janelas = (((0, 0, 1), 0.168), ((1, 0.02, 0.12), 0.108), ((-1, 0.02, 0.12), 0.108), ((0, 0.8, 0.72), 0.08))
centro = vec(0, 2.03, 0.0)


def corpo_mergulhador():
    body = Fundo('mergulhador', hip=1.06, knee=0.56, ankle=0.15, waist=1.2, chest=1.42, neck=1.72, top=2.45, shoulder=(0.35, 1.62, -0.01), elbow=(0.45, 1.24, -0.03), wrist=(0.475, 0.9, 0.04), stance=0.19, arms=18, legs=3)
    body.bone('mangueira1', (0, 2.1, -0.32), 'cabeca')
    body.bone('mangueira2', (0, 1.72, -0.56), 'mangueira1')
    body.bone('mangueira3', (0, 1.2, -0.62), 'mangueira2')
    w = body.at('maoE')
    d = unit(w - body.at('antebracoE'))
    body.bone('tentaA', w + d * 0.04, 'maoE')
    body.bone('tentaB', w + d * 0.26, 'tentaA')
    body.bone('tentaC', w + d * 0.46, 'tentaB')
    body.bone('olho', centro + (0, 0, 0.08), 'cabeca')
    return body


def capacete(body, seed=1):
    c = centro
    pile, glow = Pile(), Pile()
    m = Massa(0.0135, 0.04)
    m.on('cobre', cobre)
    m.ball(c, (0.29, 0.3, 0.29), 'cabeca', 0.04)
    m.cone(c + (0, -0.2, 0), c + (0, -0.12, 0), 0.215, 0.24, 'cabeca', 0.05)
    m.box(c + (0, -0.44, 0), (0.4, 0.14, 0.4), 'cabeca', 0.01, None, 0.0, cut=True)
    for d, r in janelas:
        d = unit(vec(*d))
        m.ball(c + d * 0.225, (r + 0.05, r + 0.05, 0.075), 'cabeca', 0.03, facing(d))
    for d, r in janelas:
        d = unit(vec(*d))
        m.cone(c + d * (0.16 + r), c + d * 0.6, r, r, 'cabeca', 0.004, cut=True)
    m.ball(c + (0, 0, 0.04), (0.2, 0.2, 0.2), 'cabeca', 0.004, cut=True)
    m.stain('cobre', patina, ragged(any_of(inside(brush(c + (0.1, 0.27, -0.05), (0.26, 0.12, 0.25))), inside(brush(c + (-0.24, -0.1, -0.12), (0.12, 0.2, 0.2))), inside(brush(c + (0.22, -0.18, 0.12), (0.1, 0.12, 0.12))), inside(brush(c + (0, 0, -0.27), (0.18, 0.2, 0.1)))), seed, 0.12, 0.05))
    m.stain('cobre', 'DeepBlack', inside(brush(c + (0, 0, 0.04), (0.205, 0.205, 0.205))))
    pile.join(m.mesh(1700, fine=4.5))
    for d, r in janelas:
        d = unit(vec(*d))
        f = facing(d)
        lip = 0.318 if r > 0.1 else 0.31
        anel(pile, c, f, 0.25, lip, r + 0.036, r, cobre, 'cabeca', 20 if r > 0.15 else 16, 30, 0.008)
        anel(pile, c, f, lip - 0.012, lip + 0.018, r + 0.047, r - 0.004, 'Brass', 'cabeca', 20 if r > 0.15 else 16, 30, 0.007)
        n = 8 if r > 0.11 else 6
        for i in range(n):
            t = math.tau * (i + 0.5) / n
            q = c + d * (lip + 0.014) + f @ vec(math.cos(t) * (r + 0.022), math.sin(t) * (r + 0.022), 0)
            pile.tube([q, q + d * 0.022], [0.0145, 0.0135], 'BrassDark', 'cabeca', 6, 30)
        if r > 0.15: continue
        pile.sphere(c + d * 0.235, (r * 1.02, r * 1.02, 0.02), 'DeepBlue', 'cabeca', f, 4, 12)
        glow.sphere(c + d * 0.243, (r * 0.62, r * 0.62, 0.02), 'DeepGlow', 'cabeca', f, 4, 11)
        for k in (-1, 0, 1):
            w = math.sqrt(max(0.0, r * r - (k * r * 0.52) ** 2))
            a, b = (c + d * (lip + 0.004) + f @ vec(k * r * 0.52, y * w, 0) for y in (-1, 1))
            pile.tube([a, mix(a, b, 0.5) + d * 0.02, b], [0.0105] * 3, 'Brass', 'cabeca', 5)
    e = body.at('olho') + vec(0, 0, 0.055)
    pile.sphere(e, (0.13, 0.128, 0.085), 'DeepPale', 'olho', None, 8, 14)
    glow.sphere(e + (0, 0, 0.045), (0.098, 0.1, 0.052), 'DeepGlow', 'olho', None, 7, 14)
    pile.sphere(e + (0, 0, 0.088), (0.02, 0.066, 0.014), 'Black', 'olho', None, 6, 8)
    for i, (a, long, w) in enumerate(((200, 0.1, 0.03), (250, 0.11, 0.034), (298, 0.1, 0.032), (28, 0.1, 0.03), (148, 0.1, 0.028), (92, 0.09, 0.03))):
        t = math.radians(a)
        o = vec(math.cos(t), math.sin(t), 0)
        u = unit(np.cross(o, (0, 0, 1))) * (1 if i % 2 else -1)
        q = e + o * 0.075 - (0, 0, 0.02)
        tentaculo(pile, curva([q, q + o * long * 0.5 + (0, 0, 0.035), q + o * long * 0.72 + u * 0.04 + (0, 0, 0.055), q + o * long * 0.45 + u * 0.085 + (0, 0, 0.065)], 7), w, 0.008, 'DeepMaw', clara, 'olho', 7)
    pile.tube([c + (0, 0.05, -0.26), c + (0, 0.08, -0.34)], [0.06, 0.06], 'Brass', 'cabeca', 8, 30)
    pile.tube([c + (-0.15, -0.12, -0.2), c + (-0.2, -0.16, -0.29)], [0.04, 0.04], 'Brass', 'cabeca', 8, 30)
    pile.tube([c + (0.17, 0.2, -0.05), c + (0.21, 0.26, -0.055), c + (0.235, 0.295, -0.06)], [0.03, 0.045, 0.045], 'BrassDark', 'cabeca', 8, 30)
    colonia(pile, m, c + vec(-0.06, 0.1, -0.06), (-0.7, 0.7, -0.25), 0.15, 13, (0.024, 0.05), 'cabeca', seed + 1)
    colonia(pile, m, c + vec(0.05, -0.05, -0.06), (0.6, -0.35, -0.8), 0.1, 6, (0.02, 0.036), 'cabeca', seed + 2)
    for i, a in enumerate((-150, -118, -174, 158, 128)):
        t = math.radians(a)
        d = vec(math.sin(t), 0, math.cos(t))
        top = onto(m, c, d + vec(0, 1.3, 0), 0.004)[0]
        mid = onto(m, c, d + vec(0, 0.2, 0), 0.014)[0]
        alga(pile, [top, mid, c + d * 0.34 + (0, -0.25, 0), c + d * 0.39 + (0, -0.42 - 0.09 * (i % 3), 0)], 0.09 + 0.02 * (i % 2), 'KelpDark' if i % 2 else 'KelpLight', 'cabeca', 0.009, 0.45, seed + i)
    return m, pile, glow


def trincas(which):
    pile = Pile()
    hub = centro + (vec(0.045, -0.035, 0.302) if which == 1 else vec(-0.05, 0.05, 0.303))
    spokes = ((35, 0.1), (118, 0.15), (205, 0.13), (300, 0.1)) if which == 1 else ((10, 0.14), (72, 0.09), (140, 0.08), (190, 0.09), (248, 0.16), (320, 0.17))
    for a, length in spokes:
        t = math.radians(a)
        o = vec(math.cos(t), math.sin(t), 0)
        u = vec(-o[1], o[0], 0)
        line = [hub, hub + o * length * 0.4 + u * 0.012, hub + o * length * 0.72 - u * 0.012, hub + o * length]
        pile.sheet([[q - u * w, q + u * w] for q, w in zip(line, (0.0065, 0.005, 0.004, 0.002))], 'EyeWhite', 'cabeca', 0.003, 30)
    rays = [hub + vec(math.cos(math.radians(a)), math.sin(math.radians(a)), 0) * length * 0.45 for a, length in spokes]
    for a, b in zip(rays, rays[1:] + rays[:1]):
        u = unit(vec(-(b - a)[1], (b - a)[0], 0))
        pile.sheet([[a - u * 0.003, a + u * 0.003], [b - u * 0.003, b + u * 0.003]], 'EyeWhite', 'cabeca', 0.003, 30)
    return pile


def cacos():
    pile = Pile()
    random = sorte.Random(5)
    for i in range(9):
        a = math.tau * i / 9 + random.uniform(-0.12, 0.12)
        wide = random.uniform(0.14, 0.24)
        deep = random.uniform(0.03, 0.075)
        p = [centro + vec(math.cos(a + k * wide) * 0.168, math.sin(a + k * wide) * 0.168, 0.298) for k in (-1, 1)] + [centro + vec(math.cos(a) * (0.168 - deep), math.sin(a) * (0.168 - deep), 0.3)]
        q = [v - vec(0, 0, 0.007) for v in p]
        pile.raw(p + q, [(0, 1, 2), (3, 5, 4), (0, 3, 4), (0, 4, 1), (1, 4, 5), (1, 5, 2), (2, 5, 3), (2, 3, 0)], 'Glass', 'cabeca')
    return pile


def mangueira(pile, body):
    a, b, c = body.at('mangueira1'), body.at('mangueira2'), body.at('mangueira3')
    end = vec(0.06, 0.62, -0.6)
    path = [a + (0, 0.02, 0.02), a + (0, 0, -0.08), mix(a, b, 0.5) + (0, 0.07, -0.06), b, mix(b, c, 0.5), c, mix(c, end, 0.5) + (-0.03, 0, 0), end]
    skin = lambda p: {'mangueira1': np.clip((p[:, 1] - 1.6) / 0.24, 0, 1), 'mangueira2': np.clip(1 - np.abs(p[:, 1] - 1.45) / 0.27, 0, 1) * (p[:, 1] < 1.84) + 1e-4, 'mangueira3': np.clip((1.3 - p[:, 1]) / 0.24, 0, 1)}
    def macio(p):
        table = skin(np.asarray(p, float))
        total = sum(table.values())
        return {k: v / total for k, v in table.items()}
    pile.tube(path, [0.042] * 8, 'Rubber', macio, 8)
    for i in range(len(path) - 1):
        for t in (0.2, 0.7):
            q, w = mix(path[i], path[i + 1], t), unit(path[i + 1] - path[i])
            pile.tube([q - w * 0.014, q + w * 0.014], [0.05, 0.05], 'RoofSlateDark', macio, 8, 30)
    for i in range(5):
        t = math.tau * i / 5
        o = vec(math.cos(t), 0, math.sin(t))
        pile.spike(end + o * 0.03, end + o * 0.055 + (0, -0.09 - 0.03 * (i % 2), 0), 0.02, 'Rubber', 'mangueira3', 5)
    return pile


def ancora(pile, bone, hand, yaw=0.0, down=1.0):
    f = euler(0, yaw)
    at = lambda x, y, z: hand + f @ vec(x, y, z)
    pile.tube([at(0, 0.16, 0), at(0, -0.1, 0), at(0, -0.62, 0), at(0, -0.8, 0)], [0.04, 0.045, 0.058, 0.07], 'MetalDark', bone, 8, 40)
    pile.tube([at(0, 0.2 + 0.075 * math.cos(math.tau * i / 12), 0.075 * math.sin(math.tau * i / 12)) for i in range(13)], [0.019] * 13, 'Rust', bone, 6, 70, 1.0, (1, 0, 0), False)
    pile.tube([at(-0.3, 0.06, 0), at(-0.27, 0.06, 0), at(0.27, 0.06, 0), at(0.3, 0.06, 0)], [0.036, 0.028, 0.028, 0.036], 'Rust', bone, 8, 40, 1.0, (0, 1, 0))
    for s in (-1, 1): pile.sphere(at(s * 0.31, 0.06, 0), 0.05, 'Rust', bone, None, 5, 8)
    arc = [at(0, -0.78 + 0.32 * (1 - math.cos(t)), 0.44 * math.sin(t)) for t in np.linspace(-1.25, 1.25, 11)]
    pile.tube(arc, [0.026, 0.045, 0.056, 0.062, 0.068, 0.075, 0.068, 0.062, 0.056, 0.045, 0.026], 'MetalDark', bone, 8, 50, 1.0, (1, 0, 0))
    for s in (-1, 1):
        t = s * 1.13
        q = at(0, -0.78 + 0.32 * (1 - math.cos(t)), 0.44 * math.sin(t))
        tang = f @ unit(vec(0, 0.32 * math.sin(t) * s, 0.44 * math.cos(t) * s))
        inward = f @ unit(vec(0, 0.9, -s * 0.45))
        frame = np.stack([f @ vec(1, 0, 0), tang, np.cross(f @ vec(1, 0, 0), tang)], axis=1)
        pile.slab([(-0.12, -0.14), (0.12, -0.14), (0.1, 0.03), (0.0, 0.2), (-0.1, 0.03)], 0.045, 'MetalPlateDark', bone, frame, q + inward * 0.03, 0.2, 30)
    pile.block(at(0, -0.74, 0), (0.15, 0.13, 0.15), 'Rust', bone, 0.03)
    for i, (y, a) in enumerate(((-0.5, 20), (-0.56, 160), (-0.42, 250), (-0.66, 60))): craca(pile, at(math.cos(a) * 0.045, y, math.sin(a) * 0.045), f @ vec(math.cos(a), 0, math.sin(a)), 0.026 + 0.006 * (i % 2), bone, i)
    return pile


def elo(pile, center, d, spin, bone, size=1.0, tone='MetalDark'):
    f = facing(d) @ euler(0, 0, spin)
    loop = []
    for i in range(13):
        t = math.tau * i / 12
        loop.append(center + f @ vec(math.cos(t) * 0.03 * size, 0, math.sin(t) * 0.03 * size + (0.022 if math.sin(t) > 0 else -0.022) * size))
    return pile.tube(loop, [0.0115 * size] * 13, tone, bone, 5, 70, 1.0, tuple(f @ vec(0, 1, 0)), False)


def corrente(pile, path, bone, size=1.0):
    path = np.asarray(path, float)
    gaps = np.linalg.norm(np.diff(path, axis=0), axis=1)
    total, step = gaps.sum(), 0.074 * size
    for i in range(int(total / step)):
        far = (i + 0.5) * step
        k = 0
        while k < len(gaps) - 1 and far > gaps[k]: far, k = far - gaps[k], k + 1
        elo(pile, mix(path[k], path[k + 1], far / gaps[k]), path[k + 1] - path[k], 90 * (i % 2), bone if isinstance(bone, str) else bone(path[k]), size)
    return pile


def traje(body, seed=1):
    m = Massa(0.0145, 0.05)
    m.on('lona', lona)
    m.ball((0, 1.5, -0.015), (0.33, 0.22, 0.225), 'peito', 0.07)
    m.ball((0, 1.27, 0.01), (0.285, 0.2, 0.22), 'tronco', 0.08)
    m.ball((0, 1.07, 0.0), (0.3, 0.15, 0.215), 'quadril', 0.07)
    m.cone((0.33, 1.63, -0.015), (0.12, 1.72, -0.02), 0.12, 0.13, 'peito', 0.06, True)
    for s, e in lados:
        a, b, c = body.at('braco' + e), body.at('antebraco' + e), body.at('mao' + e)
        m.ball(a, (0.135, 0.14, 0.135), 'braco' + e, 0.05)
        m.cone(a, b, 0.122, 0.105, 'braco' + e, 0.04)
        m.cone(b, c, 0.112, 0.09, 'antebraco' + e, 0.03)
        for t, r in ((0.38, 0.132), (0.86, 0.128)): fold(m, a, b, t, r, 'braco' + e, 0.034, 9 if t < 0.5 else -8, 0, 0.045)
        fold(m, b, c, 0.32, 0.122, 'antebraco' + e, 0.034, -9, 0, 0.045)
        a, b, c = body.at('coxa' + e), body.at('canela' + e), body.at('pe' + e)
        m.cone(a, b, 0.165, 0.13, 'coxa' + e, 0.05)
        m.cone(b, c, 0.138, 0.118, 'canela' + e, 0.03)
        for t, r, tilt in ((0.5, 0.172, 9), (0.86, 0.156, -8)): fold(m, a, b, t, r, 'coxa' + e, 0.04, tilt, 0, 0.05)
        for t, r, tilt in ((0.3, 0.15, 8), (0.66, 0.146, -9)): fold(m, b, c, t, r, 'canela' + e, 0.036, tilt, 0, 0.045)
    m.stain('lona', sombra, ragged(any_of(lambda p: 0.44 - p[:, 1], inside(brush((0.22, 1.18, 0.16), (0.1, 0.16, 0.12))), inside(brush((-0.2, 1.0, 0.16), (0.12, 0.12, 0.12))), inside(brush(mix(body.at('bracoE'), body.at('antebracoE'), 0.75), (0.12, 0.13, 0.14))), inside(brush((0.05, 1.3, -0.2), (0.2, 0.16, 0.1)))), seed, 0.16, 0.05))
    m.stain('lona', 'KelpDark', ragged(any_of(lambda p: 0.27 - p[:, 1], inside(brush(mix(body.at('antebracoD'), body.at('maoD'), 0.5) + (0.04, 0, -0.04), (0.09, 0.12, 0.1)))), seed + 1, 0.14, 0.05))
    pile = m.mesh(3300, fine=5)
    remendo = [((0.16, 0.86, 0.0), (0.35, 0, 1), (0.13, 0.12), 6), ((-0.12, 1.24, 0), (-0.3, 0, -1), (0.12, 0.13), -9)]
    for q, d, size, spin in remendo:
        spot, n = plate_on(pile, m, q, d, size, 'CharCanvas', dono(m)(vec(*q) + unit(vec(*d)) * 0.18), 0.0, 0.004, spin, 0.012)
    g = Massa(0.013, 0.05)
    g.on('gola', cobre)
    g.ball((0, 1.66, -0.01), (0.385, 0.115, 0.285), 'peito', 0.03)
    g.ball((0, 1.55, 0.02), (0.3, 0.12, 0.27), 'peito', 0.06)
    g.cone((0, 1.68, 0), (0, 1.8, 0), 0.24, 0.22, 'peito', 0.03)
    g.box((0, 1.36, 0), (0.6, 0.13, 0.6), 'peito', 0.02, None, 0.0, cut=True)
    g.box((0, 1.95, 0), (0.6, 0.15, 0.6), 'peito', 0.01, None, 0.0, cut=True)
    g.stain('gola', patina, ragged(any_of(inside(brush((-0.3, 1.66, 0.0), (0.16, 0.14, 0.24))), inside(brush((0.18, 1.62, 0.24), (0.12, 0.08, 0.1))), inside(brush((0.2, 1.68, -0.22), (0.2, 0.1, 0.12)))), seed + 2, 0.14, 0.05))
    pile.join(g.mesh(900, fine=5))
    for i in range(12):
        a = math.tau * (i + 0.5) / 12
        spot, n = onto(g, (0, 1.6, 0), (math.sin(a), 0.12, math.cos(a)), -0.004, 0.6)
        pile.tube([spot, spot + n * 0.03], [0.022, 0.019], 'Brass', 'peito', 6, 30)
    anel(pile, (0, 0, 0), facing((0, 1, 0)), 1.755, 1.81, 0.298, 0.2, 'Brass', 'peito', 20, 30, 0.012)
    for i in range(4):
        a = math.tau * (i + 0.5) / 4
        pile.block((math.sin(a) * 0.3, 1.782, math.cos(a) * 0.3), (0.075, 0.07, 0.03), 'BrassDark', 'peito', 0.008, euler(0, math.degrees(a)))
    return m, g, pile


def luva(pile, body, s, tone='Rubber', scale=1.55, curl=62):
    e = 'E' if s < 0 else 'D'
    hand(pile, body, s, tone, 'Bone', scale, curl, 0.6, 0.95, 0.0, None, 520, 1.25, glove=True, wrist=0.045)
    b, c = body.at('antebraco' + e), body.at('mao' + e)
    d = unit(c - b)
    pile.tube([c - d * 0.09, c - d * 0.03], [0.108, 0.112], 'Brass', 'antebraco' + e, 12, 30)
    pile.tube([c - d * 0.03, c + d * 0.02], [0.086, 0.07], tone, 'mao' + e, 12, 30)
    return pile


def bota(pile, body, s, seed=1):
    e = 'E' if s < 0 else 'D'
    a = body.at('pe' + e)
    x, z = a[0], a[2]
    m = Massa(0.0125, 0.04)
    m.on('couro', 'CharLeatherDark')
    m.cone((x, 0.13, z - 0.005), (x, 0.29, z), 0.13, 0.138, 'canela' + e, 0.03)
    m.ball((x, 0.12, z - 0.01), (0.128, 0.11, 0.135), 'pe' + e, 0.04)
    m.cone((x, 0.13, z + 0.04), (x + s * 0.012, 0.085, z + 0.19), 0.115, 0.095, 'pe' + e, 0.04)
    m.box((x, -0.04, 0.05), (0.4, 0.08, 0.6), 'pe' + e, 0.003, None, 0.0, cut=True)
    m.on('bico', 'Brass').ball((x + s * 0.012, 0.085, z + 0.215), (0.115, 0.085, 0.095), 'pe' + e, 0.01)
    m.box((x, -0.02, 0.05), (0.4, 0.06, 0.6), 'pe' + e, 0.003, None, 0.0, cut=True)
    m.on('chumbo', 'LeadGray').box((x + s * 0.006, 0.026, z + 0.08), (0.135, 0.028, 0.215), 'pe' + e, 0.004, None, 0.02)
    m.box((x, -0.06, 0.05), (0.4, 0.06, 0.6), 'pe' + e, 0.002, None, 0.0, cut=True)
    m.stain('bico', patina, ragged(inside(brush((x - 0.05, 0.13, z + 0.22), (0.07, 0.05, 0.08))), seed + s, 0.06, 0.02))
    pile.join(m.mesh(640, fine=5))
    for i, (y, zz) in enumerate(((0.2, 0.14), (0.27, 0.135))):
        loop = [(x + math.sin(math.tau * k / 14) * 0.142, y, z - 0.004 + math.cos(math.tau * k / 14) * 0.142) for k in range(15)]
        pile.sheet([[vec(*q) + (0, -0.018, 0), vec(*q) + (0, 0.018, 0)] for q in loop][::-1], 'Leather', 'canela' + e, 0.012, 60)
        pile.block((x + s * 0.02, y, z + 0.143), (0.05, 0.046, 0.02), 'Brass', 'canela' + e, 0.006)
    return pile


def tentaculos(pile, body):
    b, w = body.at('antebracoE'), body.at('maoE')
    d = unit(w - b)
    f = facing(d)
    line = [body.at('tentaA'), body.at('tentaB'), body.at('tentaC')]
    marks = [(p - w) @ d for p in line]

    def pesos(points):
        far = (np.asarray(points, float) - w) @ d
        one = np.clip((marks[1] + 0.06 - far) / 0.12, 0, 1)
        three = np.clip((far - marks[2] + 0.06) / 0.12, 0, 1)
        return {'tentaA': one, 'tentaB': np.clip(1 - one - three, 0, 1), 'tentaC': three}

    for a, r, long in ((15, 0.052, 0.62), (88, 0.047, 0.5), (160, 0.052, 0.7), (232, 0.045, 0.46), (300, 0.05, 0.58)):
        t = math.radians(a)
        o, u = f @ vec(math.cos(t), math.sin(t), 0), f @ vec(-math.sin(t), math.cos(t), 0)
        q = w + o * 0.04
        path = curva([q - d * 0.06, q + o * 0.03 + d * long * 0.25, q + o * 0.075 + d * long * 0.55 + u * 0.02, q + o * 0.13 + d * long * 0.82 + u * 0.07, q + o * 0.2 + d * long * 0.9 + u * 0.13, q + o * 0.21 + d * long * 0.78 + u * 0.18], 12)
        tentaculo(pile, path, r, 0.009, 'DeepMaw', clara, pesos, 7, 1.0, tuple(o))
    return pile


def mergulhador(body, seed=1):
    m, g, pile = traje(body, seed)
    glow = Pile()
    hm, p, gl = capacete(body, seed)
    mangueira(p, body)
    for s in (-1, 1): bota(pile, body, s, seed)
    luva(pile, body, 1)
    b, w = body.at('antebracoE'), body.at('maoE')
    d = unit(w - b)
    pile.tube([w - d * 0.1, w - d * 0.04], [0.11, 0.115], 'Brass', 'antebracoE', 12, 30)
    for i in range(9):
        t = math.tau * i / 9
        o = facing(d) @ vec(math.cos(t), math.sin(t), 0)
        pile.spike(w - d * 0.05 + o * 0.09, w + d * (0.05 + 0.04 * (i % 2)) + o * 0.125, 0.04, 'Rubber', 'antebracoE', 5, (0, 0, 0), 60, False, 2, 0.4, 0.3)
    tentaculos(pile, body)
    strap(pile, ring_on(m, 1.13, 26, 0.012), 0.085, 'CharLeatherDark', 'quadril', 0.02, lambda p: vec(p[0], 0, p[2]))
    for a in (-62, -34, 34, 62, 100, -100, 150, -150):
        t = math.radians(a)
        spot, n = onto(m, (0, 1.13, 0), (math.sin(t), 0, math.cos(t)), 0.045)
        pile.block(spot, (0.1, 0.13, 0.055), 'LeadGray', 'quadril', 0.014, facing(n))
    pile.block(onto(m, (0, 1.13, 0), (0, 0, 1), 0.026)[0], (0.12, 0.11, 0.022), 'Brass', 'quadril', 0.008)
    for s in (-1, 1):
        line = [onto(m, (s * 0.13, y, 0), (0, 0, 1), 0.012)[0] for y in (1.46, 1.36, 1.26, 1.17)]
        strap(pile, line, 0.05, 'CharLeatherDark', follow(m), 0.014, lambda p: vec(0, 0, 1))
    spot = vec(0, 1.44, 0.31)
    pile.slab([(-0.13, 0.13), (0.13, 0.13), (0.15, 0.02), (0.0, -0.15), (-0.15, 0.02)][::-1], 0.07, 'LeadGray', 'peito', euler(6), spot, 0.15, 30)
    pile.tube([spot + (0, 0.12, 0.0), spot + (0, 0.2, -0.03)], [0.016, 0.016], 'Brass', 'peito', 6)
    for s in (-1, 1): corrente(pile, [(s * 0.17, 1.63, 0.262), (s * 0.08, 1.58, 0.32), (0.0, 1.6, 0.33)], 'peito', 0.9)
    knife = onto(m, mix(body.at('coxaD'), body.at('canelaD'), 0.4), (1, 0, 0.3), 0.02)[0]
    pile.block(knife + (0, -0.05, 0), (0.035, 0.2, 0.06), 'CharLeatherDark', 'coxaD', 0.01)
    pile.tube([knife + (0, 0.05, 0), knife + (0, 0.16, 0.004)], [0.02, 0.018], 'WoodDark', 'coxaD', 7)
    pile.block(knife + (0, 0.055, 0), (0.03, 0.016, 0.075), 'Brass', 'coxaD', 0.004)
    colonia(pile, g, (0.3, 1.7, 0.02), (0.55, 1, 0.1), 0.13, 9, (0.024, 0.05), 'peito', seed + 5)
    colonia(pile, m, mix(body.at('coxaE'), body.at('canelaE'), 0.45), (-0.6, 0, 1), 0.12, 9, (0.02, 0.04), dono(m), seed + 6)
    a, b = body.at('bracoD'), body.at('antebracoD')
    colonia(pile, m, mix(a, b, 0.45), unit(vec(1, 0.6, 0.35)), 0.13, 9, (0.02, 0.04), dono(m), seed + 7)
    return pile.join(p), glow.join(gl)


def pecas():
    body = Casco('mergulhador_pecas')
    ancora_ = Pile()
    ancora(ancora_, 'raiz', vec(0, 0, 0), 0)
    corda_ = Pile()
    for i in range(5): elo(corda_, vec(0, 0, 0.037 + i * 0.074), vec(0, 0, 1), 90 * (i % 2), 'raiz')
    lente = Pile().sphere(centro + (0, 0, 0.255), (0.17, 0.17, 0.045), 'Glass', 'cabeca', None, 6, 18, False, 0.0, 1.0)
    for name, pile in (('ancora', ancora_), ('elos', corda_), ('trinca1', trincas(1)), ('trinca2', trincas(2)), ('cacos', cacos()), ('vidro', lente)): body.part(name, pile.reskin('raiz'), 'raiz')
    return body


class Casco(Model):
    def __init__(self, name):
        super().__init__(name)
        self.bone('raiz', (0, 0, 0))


passo = {'quadril': (6, 6, 5), 'tronco': (8, -4, 0), 'peito': (10, -10, -3), 'cabeca': (-10, 8, 6), 'coxaE': (-34, -4, -8), 'canelaE': (24, 0, 0), 'peE': (4, 0, 0), 'coxaD': (4, 8, 4), 'canelaD': (18, 0, 0), 'peD': (-20, 0, 0), 'bracoE': (-24, 0, -20), 'antebracoE': (-34, 0, 0), 'bracoD': (10, 0, 12), 'antebracoD': (-18, 0, 0), 'maoD': (30, 0, 0), 'mangueira1': (-8, 0, 0), 'mangueira2': (-14, 0, 6)}
golpe = {'quadril': (-8, 8, 0), 'tronco': (-10, 14, 0), 'peito': (-14, 18, 0), 'cabeca': (12, -24, 0), 'coxaE': (-20, -4, -10), 'canelaE': (24, 0, 0), 'peE': (4, 0, 0), 'coxaD': (26, 10, 8), 'canelaD': (14, 0, 0), 'peD': (-24, 0, 0), 'bracoE': (-70, 0, -30), 'antebracoE': (-40, 0, 0), 'bracoD': (-168, 0, 10), 'antebracoD': (-34, 0, 0), 'maoD': (-30, 0, 0)}

def modelo():
    body = corpo_mergulhador()
    body.wear('traje', *mergulhador(body, 1))
    return body


def na_mao(body):
    body.bake()
    pile = Pile()
    hand_ = body.at('maoD') + unit(body.at('maoD') - body.at('antebracoD')) * 0.12
    ancora(pile, 'maoD', hand_, 90)
    pile.join(trincas(1).reskin('cabeca'))
    body.part('corpo;ancora', pile)
    return body


if __name__ == '__main__':
    from DEADZONE_base import args
    options = args()
    if 'exporta' in options:
        modelo().finish()
        export('BICHOS/mergulhador_pecas', pecas().build())
    else:
        body = na_mao(modelo())
        for n, p, _ in body.parts: print(n, len(p.faces))
        mostra('mergulhador', [(body, {}, 2.6, 0, 22, None), (body, passo, 0.9, 0, 32, None), (body, golpe, -0.95, 0, 20, None), (body, {}, -2.6, 0, 200, None)], size=(1900, 900), look=(0, 1.3, 0), eye=(0, 1.6, 10), lens=52)
        mostra('mergulhador_perto', [(body, passo, 0.7, 0, 14, None), (body, {}, -0.75, 0, 60, None)], size=(1500, 800), look=(0, 1.75, 0.2), eye=(0, 1.9, 4.6), lens=50)
