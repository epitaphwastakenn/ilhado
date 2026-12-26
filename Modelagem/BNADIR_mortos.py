from BNADIR_kit import *

skin, dark, meat, deep = M.skin, M.dark, M.meat, M.deep


def frente(n, spin=0.0):
    x = unit(np.cross((0, 1, 0), n))
    return np.stack([x, np.cross(n, x), n], axis=1) @ euler(0, 0, spin)


def broto(pile, glow, m, at, way, size, bone, seed, count=4, rocks=4, layer=None, reach=0.5, thick=0.2):
    spot, n = onto(m, at, way, 0.0, reach, layer)
    side = unit(np.cross(n, (0.2, 1, 0.1)))
    up = np.cross(side, n)
    random = sorte.Random(seed * 41 + 3)
    for i in range(rocks):
        a = math.tau * (i + random.uniform(-0.2, 0.2)) / rocks
        w = size * random.uniform(0.24, 0.34)
        c = spot + (side * math.cos(a) + up * math.sin(a)) * size * 0.3 - n * w * 0.18
        pile.rock(c, (w, w * random.uniform(0.75, 1.1), w * 0.5), seed * 17 + i, bone, casca, 10, facing(n) @ euler(random.uniform(-12, 12), random.uniform(-12, 12), random.uniform(0, 360)))
    cacho(pile, glow, spot, n, size, bone, seed, count, thick, (22, 58), (0, 0, 0), 0)
    return spot, n


def mineiro_turno(body):
    m = M.base(body, 1.05)
    M.trousers(m, body, 'OliveDark', (0.97, 0.97), 0.024, 401, 0.94, dirt='Soot')
    M.shirt(m, body, 'MummyCloth', 0.9, 0.014, 0, 402, neck=(0.085, 0.09, 0.1))
    M.sleeves(m, body, 'MummyCloth', (0.62, 0.9), 0.02, torn=(6, 0), seed=403)
    M.bloody(m, ('camisa', 'mangas'), [((0.06, 1.3, 0.12), (0.09, 0.09, 0.1)), ((-0.14, 1.06, 0.08), (0.05, 0.1, 0.09))], 404)
    m.stain(('camisa', 'mangas', 'pele'), 'Soot', any_of(splash((0.13, 1.14, 0.1), (0.07, 0.09, 0.08), 405, 0.03), splash((-0.08, 1.0, 0.12), (0.09, 0.05, 0.07), 406, 0.03), splash((0.0, 1.22, -0.14), (0.14, 0.12, 0.08), 407, 0.03), splash(body.at('antebracoE'), (0.07, 0.08, 0.08), 408, 0.03)))
    crosta_em(m, ('pele', 'mangas', 'camisa'), [brush(body.at('bracoE') + (0.0, 0.0, 0.0), (0.12, 0.14, 0.13))], 409)
    pile, glow = m.mesh(2400), Pile()
    for s in (-1, 1):
        front = [onto(m, (s * x, y, 0), (0, 0, 1), 0.007)[0] for x, y in ((0.08, 0.945), (0.086, 1.04), (0.09, 1.13), (0.09, 1.22), (0.088, 1.29))]
        over = [onto(m, (s * 0.086, 1.26, 0), (0, 1, z), 0.008)[0] for z in (0.5, -0.1, -0.7)]
        back = [onto(m, (s * x, y, 0), (0, 0, -1), 0.007)[0] for x, y in ((0.08, 1.27), (0.064, 1.17), (0.05, 1.05), (0.055, 0.945))]
        strap(pile, front + over + back, 0.034, 'Leather', follow(m), 0.01, lambda p: vec(0, max(0, p[1] - 1.24) * 9, p[2] * 4))
        pile.block(front[1] + (0, 0, 0.006), (0.042, 0.034, 0.01), 'Brass', 'tronco', 0.003)
    belt(pile, m, 0.935, 0.05, 'CharLeatherDark', 'quadril', 0.005, 'Brass')
    for s, e in lados:
        knee = body.at('canela' + e)
        q, n = onto(m, knee + (0, 0.0, 0), (0, 0.05, 1), 0.006, 0.3)
        pile.block(q, (0.1, 0.13, 0.03), 'Rubber', 'canela' + e, 0.016, facing(n))
        pile.block(q + n * 0.014, (0.066, 0.08, 0.012), 'MetalPlateDark', 'canela' + e, 0.008, facing(n))
        band(pile, m, body.at('coxa' + e), knee, 0.93, 0.022, 'CharLeatherDark', 0.004, 'calca', 12, 0.008)
    pack = onto(m, (0, 0.88, 0), (-0.9, 0, 0.3), 0.016)[0]
    pile.block(pack, (0.05, 0.1, 0.08), 'MetalPlateDark', 'quadril', 0.01, euler(0, 20))
    pile.tube([pack + (0, 0.05, -0.01), (-0.2, 1.1, -0.12), (-0.12, 1.38, -0.17), (-0.03, 1.72, -0.24)], [0.0075] * 4, 'Rubber', 'peito', 5)
    broto(pile, glow, m, body.at('bracoE') + (0, 0.02, 0), (-0.75, 0.8, 0.1), 0.24, 'bracoE', 411, 5, 5, reach=0.3)
    broto(pile, glow, m, (0.07, 1.16, 0), (0.25, 0.1, -1), 0.15, 'peito', 412, 3, 3)
    M.ends(pile, body, ('Leather', skin), seed=41, tone='CharLeatherDark', sole='Rubber', lace='Rope', shaft=0.24, cap='MetalPlateDark', missing=((), (2,)))
    p, g = M.headgear(body, 7, (('Hazard',), dict(kind='capacete', tilt=(-3, 0, 6), band='CharLeatherDark')), hair='CharFurDark', style='aba', nose='osso', eyes=(1, 0.8), grin=1)
    lamp = vec(0, body.m['neck'], 0) + vec(-0.018, 0.452, 0.236)
    lampada(p, g, lamp, (0, 0.08, 1), 'cabeca', 0.95, 'Rubber', 'Brass', lit=False)
    return pile.join(p), glow.join(g)


def catalogador(body):
    m = M.base(body)
    M.trousers(m, body, 'ClothBrown', (0.97, 0.97), seed=421, dirt='StoneDust')
    M.shirt(m, body, 'EyeWhite', 0.9, 0.012)
    M.shirt(m, body, 'KhakiLight', 0.885, 0.032, name='casaco', neck=(0.094, 0.075, 0.115))
    m.box((0.0, 1.02, 0.2), (0.032, 0.34, 0.16), 'peito', 0.004, None, 0.0, cut=True)
    m.cone((0, 1.2, 0.16), (0, 1.38, 0.13), 0.036, 0.094, 'peito', 0.004, cut=True)
    M.sleeves(m, body, 'KhakiLight', (0.74, 0.95), 0.03, torn=(6, 0), seed=422)
    M.bloody(m, ('casaco', 'camisa'), [((-0.09, 1.26, 0.13), (0.08, 0.11, 0.1)), ((0.14, 0.96, 0.09), (0.07, 0.06, 0.09))], 423)
    m.stain(('casaco', 'mangas'), 'StoneDust', any_of(splash((0.1, 1.05, 0.12), (0.08, 0.06, 0.08), 424, 0.03), splash((-0.05, 1.2, -0.14), (0.12, 0.1, 0.08), 425, 0.03)))
    crosta_em(m, ('casaco', 'mangas', 'pele'), [brush((0.17, 1.3, -0.02), (0.13, 0.13, 0.15)), brush(body.at('bracoD'), (0.11, 0.13, 0.12))], 426)
    pile, glow = m.mesh(2400), Pile()
    M.tails(pile, m, body, 'KhakiLight', 'KhakiDark', 0.93, 0.47, 14, 0.05, 427)
    for s, e in lados:
        lapel = [vec(s * 0.074, 1.395, 0.07)] + [onto(m, (s * x, y, 0), (0, 0, 1), 0.008)[0] for x, y in ((0.09, 1.32), (0.07, 1.24), (0.045, 1.17))]
        strap(pile, lapel, 0.034, 'KhakiDark', 'peito', 0.012, lambda p: vec(0, 0.1, 1))
        M.pocket(pile, m, s * 0.115, 0.965, (0.086, 0.092), 'KhakiDark', 'quadril')
    M.pocket(pile, m, -0.1, 1.2, (0.078, 0.08), 'KhakiDark', 'peito')
    for i, (tone, tall) in enumerate((('WoodLight', 0.09), ('Bone', 0.075), ('ClothRed', 0.06))):
        q = onto(m, (-0.08 - 0.02 * i, 1.25, 0), (0, 0, 1), 0.008)[0]
        pile.tube([q - (0, 0.02, 0), q + (0, tall * 0.6, 0)], [0.007, 0.006], tone, 'peito', 6)
        if i == 0: pile.tube([q + (0, tall * 0.6, 0), q + (0, tall * 0.95, 0.002)], [0.009, 0.013], 'BarkDark', 'peito', 6)
    tape = [onto(m, (x, y, 0), (0, 0, 1), 0.016)[0] for x, y in ((-0.075, 1.06), (-0.078, 1.16), (-0.082, 1.27))] + [onto(m, (-0.08, 1.27, 0), (0, 1, z), 0.02)[0] for z in (0.4, -0.3)] + [vec(0.0, 1.44, -0.115)] + [onto(m, (0.08, 1.27, 0), (0, 1, z), 0.02)[0] for z in (-0.3, 0.4)] + [onto(m, (x, y, 0), (0, 0, 1), 0.016)[0] for x, y in ((0.082, 1.27), (0.074, 1.17), (0.068, 1.1), (0.066, 1.02))]
    strap(pile, tape, 0.024, 'Hazard', 'peito', 0.006, lambda p: vec(p[0] * 0.5, max(0, p[1] - 1.3) * 8, p[2] * 4))
    tag, n = plate_on(pile, m, (0.105, 0.97, 0), (0, 0, 1), (0.07, 0.05), 'EyeWhite', 'quadril', 0.016, 0.003, -7, 0.006)
    numeros(pile, tag + n * 0.005, frente(n, -7), '87', 0.026, 'ClothRed', 'quadril')
    lupa = onto(m, (0.01, 1.03, 0), (0, 0, 1), 0.02)[0]
    aro(pile, lupa, np.eye(3), -0.004, 0.005, 0.03, 0.023, 'Brass', 'tronco', 12)
    pile.tube([lupa + (0.02, -0.022, 0), lupa + (0.045, -0.055, 0.002)], [0.007, 0.008], 'WoodDark', 'tronco', 6)
    for s in (-1, 1): pile.tube([lupa + (0, 0.03, 0), onto(m, (s * 0.03, 1.2, 0), (0, 0, 1), 0.02)[0], (s * 0.07, 1.38, 0.08)], [0.004] * 3, 'CharLeatherDark', 'peito', 4)
    broto(pile, glow, m, body.at('bracoD') + (0, 0.02, 0), (0.6, 0.9, -0.15), 0.27, 'bracoD', 431, 5, 5, reach=0.35)
    broto(pile, glow, m, (0.1, 1.24, 0), (0.45, 0.2, -1), 0.2, 'peito', 432, 4, 4)
    M.ends(pile, body, ('EyeWhite', 'EyeWhite'), seed=43, tone='Leather', lace='BarkDark', shaft=0.15, missing=((1,), ()))
    return pile, glow


def escriturario(body):
    m = M.base(body)
    M.trousers(m, body, 'SlateDark', (0.97, 0.7), 0.021, 441, 0.95)
    M.shirt(m, body, 'PlasterSky', 0.915, 0.016)
    M.sleeves(m, body, 'PlasterSky', (0.93, 0.44), 0.024, torn=(0, 7), seed=442)
    M.shirt(m, body, 'Velvet', 0.945, 0.032, name='colete', neck=(0.1, 0.1, 0.12))
    m.cone((0, 1.18, 0.17), (0, 1.38, 0.14), 0.02, 0.1, 'peito', 0.004, cut=True)
    for s in (-1, 1): m.box((s * 0.232, 1.22, 0), (0.075, 0.16, 0.2), 'peito', 0.01, None, 0.04, cut=True)
    M.bloody(m, ('camisa', 'colete', 'mangas'), [((0.02, 1.36, 0.11), (0.1, 0.07, 0.1)), ((-0.13, 1.05, 0.1), (0.05, 0.11, 0.09))], 443)
    crosta_em(m, ('pele', 'mangas'), [brush(mix(body.at('antebracoD'), body.at('maoD'), 0.45), (0.09, 0.19, 0.1))], 444)
    pile, glow = m.mesh(2400), Pile()
    belt(pile, m, 0.928, 0.036, 'CharLeatherDark', 'quadril', 0.006, 'Brass')
    M.tie(pile, m, body, 'AgedGold', 'ClothBrown', 1.16)
    M.collar(pile, m, body, 'EyeWhite')
    for row, y in enumerate((1.17, 1.075, 0.985)):
        for x in ((-0.105, 0.0, 0.105) if row % 2 else (-0.055, 0.055)):
            q, n = onto(m, (x, y, 0), (x * 0.6, 0, 1), 0.004)
            pile.block(q, (0.05, 0.05, 0.007), 'KhakiLight' if row % 2 else 'SlateRock', 'peito' if y > 1.12 else 'tronco', 0.002, facing(n) @ euler(0, 0, 45))
    spot, n = plate_on(pile, m, (0.1, 1.255, 0), (0.1, 0, 1), (0.06, 0.042), 'EyeWhite', 'peito', 0.004, 0.003, 6, 0.01)
    pile.block(spot + n * 0.006 + (0, 0.012, 0), (0.05, 0.01, 0.005), 'ClothRed', 'peito', 0.001, facing(n))
    q = onto(m, (-0.1, 1.24, 0), (-0.1, 0, 1), 0.008)[0]
    for i, tone in enumerate(('ClothBlue', 'ClothRed', 'Black')): pile.tube([q + (0.016 * i - 0.016, -0.02, 0), q + (0.016 * i - 0.016, 0.045, 0)], [0.005, 0.005], tone, 'peito', 5)
    a, b = body.at('antebracoD'), body.at('maoD')
    for i, (t, turn) in enumerate(((0.12, 60), (0.3, 170), (0.36, -40), (0.55, 100), (0.62, 0), (0.8, 210), (0.86, 60), (0.9, -60))):
        w = math.radians(turn)
        d = facing(b - a) @ vec(math.cos(w), math.sin(w), 0)
        p, n = onto(m, mix(a, b, t), d, 0.0, 0.15)
        r = 0.05 + 0.012 * (i % 3)
        pile.rock(p, (r, r * 1.15, r * 0.6), 451 + i, 'antebracoD', casca, 10, facing(n) @ euler(0, 0, 47 * i))
    broto(pile, glow, m, mix(a, b, 0.3), (0.9, 0.35, -0.3), 0.24, 'antebracoD', 455, 5, 0, reach=0.15)
    broto(pile, glow, m, mix(a, b, 0.75), (0.85, 0.1, 0.5), 0.17, 'antebracoD', 456, 3, 0, reach=0.15)
    broto(pile, glow, m, (-0.08, 1.28, 0), (-0.3, 0.7, -1), 0.16, 'peito', 457, 3, 3)
    M.ends(pile, body, (skin, 'NadirCrust'), seed=45, tone='CharLeatherDark', lace='Black', shaft=0.13, missing=((), (3,)))
    return pile, glow


def vigia_museu(body):
    m = M.base(body, 1.05)
    M.trousers(m, body, 'ClothNavy', (0.97, 0.97), seed=461)
    M.shirt(m, body, 'SteelGrayLight', 0.92, 0.018)
    M.sleeves(m, body, 'SteelGrayLight', (0.95, 0.6), 0.024, torn=(0, 7), seed=462)
    M.bloody(m, ('camisa', 'mangas'), [((0.0, 1.36, 0.1), (0.1, 0.07, 0.1)), ((0.12, 0.98, 0.1), (0.07, 0.08, 0.08))], 463)
    m.cover('pele', 'couraca', 'HollowSteel', ('peito', 'tronco'), 0.046)
    m.box((0, 1.6, 0), (0.5, 0.24, 0.5), 'peito', 0.004, None, 0.0, cut=True)
    m.box((0, 0.74, 0), (0.5, 0.27, 0.5), 'tronco', 0.004, None, 0.0, cut=True)
    for s in (-1, 1): m.box((s * 0.25, 1.27, 0), (0.085, 0.16, 0.3), 'peito', 0.008, None, 0.05, cut=True)
    m.stain('couraca', 'HollowSteelDark', any_of(splash((-0.1, 1.1, 0.16), (0.07, 0.1, 0.08), 464, 0.03), splash((0.1, 1.26, 0.12), (0.06, 0.05, 0.08), 465, 0.03), splash((0, 1.2, -0.16), (0.12, 0.16, 0.08), 466, 0.03)))
    m.stain('couraca', 'Rust', any_of(splash((0.13, 1.04, 0.1), (0.05, 0.05, 0.08), 467, 0.025), splash((-0.04, 1.31, 0.16), (0.045, 0.03, 0.06), 468, 0.02)))
    crosta_em(m, ('couraca', 'pele', 'camisa'), [brush((-0.17, 1.24, 0.03), (0.1, 0.16, 0.16))], 469)
    pile, glow = m.mesh(2600), Pile()
    for y in (1.335, 1.02): strap(pile, ring_on(m, y, 26, 0.002, layer='couraca'), 0.02, 'AgedGold', follow(m), 0.01, lambda p: vec(p[0], 0, p[2]))
    crest = onto(m, (0.01, 1.18, 0), (0, 0, 1), 0.006, layer='couraca')[0]
    pile.block(crest + (0, -0.03, 0), (0.034, 0.075, 0.014), 'AgedGold', 'peito', 0.004)
    pile.block(crest + (0, -0.072, 0), (0.08, 0.016, 0.018), 'AgedGold', 'peito', 0.004)
    pile.block(crest + (0, 0.044, 0), (0.044, 0.044, 0.012), 'AgedGold', 'peito', 0.004, euler(0, 0, 45), taper=(0.9, 1))
    for k in (-1, 1): pile.tube([crest + vec(k * 0.045, -0.02, 0), crest + vec(k * 0.066, 0.026, 0), crest + vec(k * 0.045, 0.075, 0)], [0.006, 0.008, 0.004], 'AgedGold', 'peito', 5)
    belt(pile, m, 0.935, 0.05, 'CharLeatherDark', 'quadril', 0.006, 'Brass', layer='camisa')
    shoulder = body.at('bracoD')
    for i in range(3):
        pile.sphere(shoulder + vec(0.012 + 0.02 * i, 0.03 - 0.05 * i, 0), (0.118 + 0.004 * i, 0.088, 0.126 + 0.003 * i), 'HollowSteel' if i % 2 == 0 else 'HollowSteelDark', 'bracoD', euler(0, 0, -24 - 13 * i), 5, 16, False, 0.0, 0.5, 0.0)
    pile.sheet([[shoulder + euler(0, 0, -50) @ vec(math.sin(a) * 0.128, -0.002, math.cos(a) * 0.134) + vec(0.052, -0.07, 0), shoulder + euler(0, 0, -50) @ vec(math.sin(a) * 0.131, -0.018, math.cos(a) * 0.137) + vec(0.052, -0.07, 0)] for a in np.linspace(0, math.tau, 17)], 'AgedGold', 'bracoD', 0.01, 60)
    ring = onto(m, (0, 0.88, 0), (0.95, 0, 0.2), 0.02, layer='calca')[0]
    aro(pile, ring, facing((1, 0, 0.2)), -0.003, 0.003, 0.036, 0.028, 'AgedGoldDark', 'quadril', 12)
    for i in range(4):
        w = math.radians(230 + 26 * i)
        q = ring + vec(0.004, math.sin(w) * 0.032, math.cos(w) * 0.032)
        d = unit(vec(0.1, -1, 0.25 * (i - 1.5)))
        pile.tube([q, q + d * 0.085], [0.0065, 0.006], 'AgedGold' if i % 2 else 'MetalLight', 'quadril', 5)
        pile.block(q + d * 0.08 + (0, 0, 0.011), (0.005, 0.022, 0.022), 'AgedGold' if i % 2 else 'MetalLight', 'quadril', 0.002)
    broto(pile, glow, m, (-0.12, 1.24, 0), (-0.9, 0.5, 0.45), 0.25, 'peito', 471, 5, 5, reach=0.4)
    broto(pile, glow, m, (-0.09, 1.22, 0), (-0.5, 0.35, -1), 0.17, 'peito', 472, 3, 3)
    M.ends(pile, body, (skin, 'Leather'), seed=47, tone='Rubber', lace='MetalDark', shaft=0.22, curl=(30, 26))
    p, g = head(body, seed=9, scale=0.96, hair='ClothGray', style='aba', nose='nariz', eyes=(0.85, 1), grin=-0.5)
    c = vec(0, body.m['neck'], 0) + vec(0, 0.355, -0.02)
    turn = euler(5, 0, -7)
    p.sphere(c + turn @ vec(0, 0.03, 0), (0.212, 0.17, 0.222), 'HollowSteel', 'cabeca', turn, 7, 18, False, 0.0, 0.5, 0.0)
    rows = []
    for a in np.linspace(0, math.tau, 21):
        d = vec(math.sin(a), 0, math.cos(a))
        rows.append([c + turn @ (d * vec(0.208, 1, 0.218) + vec(0, 0.035, 0)), c + turn @ (d * vec(0.25, 1, 0.262) + vec(0, 0.008, 0)), c + turn @ (d * vec(0.302, 1, 0.312) + vec(0, -0.028, 0))])
    p.sheet(rows, 'HollowSteelDark', 'cabeca', 0.014, 60)
    p.sheet([[c + turn @ vec(math.sin(a) * 0.216, 0.04, math.cos(a) * 0.226), c + turn @ vec(math.sin(a) * 0.213, 0.066, math.cos(a) * 0.223)] for a in np.linspace(0, math.tau, 21)], 'AgedGold', 'cabeca', 0.01, 60)
    ridge = [c + turn @ vec(0, 0.03 + math.cos(a) * 0.174, math.sin(a) * 0.226) for a in np.radians([-70, -45, -20, 5, 30, 55, 75])]
    p.tube(ridge, [0.008] + [0.014] * 5 + [0.008], 'HollowSteelDark', 'cabeca', 6, 60, 0.8)
    q = c + turn @ vec(-0.13, 0.13, 0.1)
    n = unit(turn @ vec(-0.6, 0.6, 0.45))
    for i in range(3): p.rock(q + perto(n, 80, 120 * i) * 0.045 - n * 0.012, (0.05, 0.045, 0.026), 481 + i, 'cabeca', casca, 9, facing(n))
    cacho(p, g, q, n, 0.17, 'cabeca', 485, 4, 0.2, (20, 50), (0, 0, 0), 0)
    return pile.join(p), glow.join(g)


def corredor_mina(body):
    m = M.esguio(body)
    chest, waist, hip = body.m['chest'], body.m['waist'], body.m['hip']
    M.trousers(m, body, azul, (0.66, 0.34), 0.02, 501, dirt='Soot', folds=False)
    m.on('calca').box((0, hip + 0.61, 0), (0.5, 0.52, 0.5), 'quadril', 0.003, euler(0, 0, -5), 0.0, cut=True)
    M.bloody(m, ('calca',), [((-0.08, 0.82, 0.08), (0.07, 0.09, 0.08))], 502)
    crosta_em(m, 'pele', [brush(body.at('bracoD') + (0, 0.0, 0), (0.1, 0.13, 0.1)), brush((0, chest + 0.1, -0.12), (0.12, 0.17, 0.08)), brush(body.at('antebracoE'), (0.07, 0.12, 0.08))], 503)
    pile, glow = m.mesh(2700), Pile()
    neck = body.m['neck']
    for i in range(8):
        y = hip + 0.06 + (neck - 0.07 - hip - 0.06) * i / 7
        bone = 'quadril' if y < waist else 'tronco' if y < chest else 'peito'
        spot, n = onto(m, (0, y, 0), (0, 0, -1), -0.012)
        long = 0.09 + 0.11 * math.sin(math.pi * i / 7) + 0.02 * (i % 2)
        gema(pile, glow, spot, spot + unit(vec(0.18 * (-1) ** i, 0.42, -1)) * long, 0.026 + 0.006 * (i % 2), bone, 510 + i, 5, 0.55, 0.8, 1)
    for i, (x, y) in enumerate(((0.055, 0.075), (0.03, 0.04), (0.066, 0.03))): glow.sphere(onto(m, (x, waist + y, 0), (0, 0, 1), 0.002)[0], 0.014 - 0.002 * (i % 2), 'ToxicGlow', 'tronco', None, 4, 7)
    for s, e in lados:
        a, b, c = body.limb(s)[1:4]
        gema(pile, glow, b + (0, 0.0, -0.01), b + (s * 0.03, 0.05, -0.19), 0.026, 'antebraco' + e, 520 + s, 5, 0.5, 0.8, 1)
        hand(pile, body, s, meat, crosta, 1.22, 24, 1.7, 1.75, 0.085, deep, 380, 0.92, seed=8 + s, wrist=0.0235)
        foot(pile, body, s, meat, crosta, 1.1, 300, deep, 0.045, 3, 1.18, 0.031)
        band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.42 if s > 0 else 0.5, 0.03, 'Hazard', 0.006, 'calca', 14, 0.008)
        band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.5 if s > 0 else 0.59, 0.018, 'EyeWhite', 0.006, 'calca', 14, 0.008)
    broto(pile, glow, m, body.at('bracoD'), (0.7, 0.75, -0.2), 0.2, 'bracoD', 531, 4, 4, reach=0.2)
    line = [onto(m, (x, y, 0), (0, 0, 1), 0.008)[0] for x, y in ((-0.075, hip + 0.09), (-0.07, waist + 0.05), (-0.075, chest + 0.02), (-0.085, chest + 0.12))] + [onto(m, (-0.085, chest + 0.1, 0), (0, 1, z), 0.008)[0] for z in (0.4, -0.4)] + [onto(m, (x, y, 0), (0, 0, -1), 0.008)[0] for x, y in ((-0.07, chest + 0.08), (-0.045, waist + 0.08), (-0.05, hip + 0.08))]
    strap(pile, line, 0.036, azul, follow(m), 0.012, lambda p: vec(0, max(0, p[1] - chest - 0.1) * 9, p[2] * 4))
    belt(pile, m, hip + 0.06, 0.034, 'CharLeatherDark', 'quadril', 0.005, 'Brass')
    back = [onto(m, (0, hip + 0.04, 0), (math.sin(a), 0, math.cos(a)), -0.004)[0] for a in np.radians([125, 150, 175, 200, 220])]
    sheet_flap(pile, back, [p * vec(1.15, 0, 1.6) + vec(0, hip - 0.28, 0) for p in back], azul, ('quadril', 'panoT'), 5, 0.09, 541, 0.012, azulEscuro, 0.02, 1.6)
    return pile, glow


def almoxarife(body):
    chest, waist, hip = body.m['chest'], body.m['waist'], body.m['hip']

    def dress(m):
        M.trousers(m, body, azul, (0.97, 0.78), 0.022, 551, hip + 0.09, dirt='Soot', folds=False)
        M.shirt(m, body, 'EyeWhite', waist - 0.04, 0.018, 0, 552, neck=(0.13, 0.1, 0.15))
        M.rasgo_barriga(m, body, 'camisa', 553)
        M.sleeves(m, body, 'EyeWhite', (0.34, 0.3), 0.026, torn=(6, 7), seed=554, gap=0.2, folds=False)
        m.cover('pele', 'colete', 'ClothOrange', ('peito', 'tronco'), 0.04)
        m.ball((0, waist + 0.1, 0.2), (0.27, 0.42, 0.3), 'tronco', 0.01, cut=True)
        for s in (-1, 1): m.box((s * 0.36, chest + 0.05, 0), (0.1, 0.2, 0.3), 'peito', 0.01, None, 0.05, cut=True)
        m.ball((0, body.m['neck'] - 0.02, 0.05), (0.16, 0.12, 0.17), 'peito', 0.01, cut=True)
        m.box((0, waist - 0.42, 0), (0.6, 0.34, 0.6), 'tronco', 0.004, None, 0.0, cut=True)
        M.bloody(m, ('camisa', 'colete', 'mangas'), [((0.06, chest + 0.14, 0.18), (0.13, 0.1, 0.12)), ((-0.24, chest - 0.05, 0.1), (0.08, 0.12, 0.1))], 555)
        crosta_em(m, ('pele', 'camisa', 'colete', 'mangas'), [brush(body.at('bracoE') + (0.05, 0.04, 0), (0.17, 0.16, 0.18))], 556)

        def after(pile, glow, m):
            strap(pile, ring_on(m, waist + 0.02, 30, 0.004, layer='colete', arc=(62, 298)), 0.05, 'Hazard', follow(m), 0.01, lambda p: vec(p[0], 0, p[2]))
            for s in (-1, 1):
                line = [onto(m, (s * 0.19, y, 0), (0, 0, 1), 0.005, 0.5, 'colete')[0] for y in (chest + 0.13, chest + 0.06)]
                pile.block(line[1], (0.075, 0.06, 0.02), 'Rubber' if s > 0 else 'HullRed', 'peito', 0.006)
            path = [onto(m, (0, hip + 0.1, 0), (math.sin(a), 0, math.cos(a)), 0.006, 0.5)[0] for a in np.radians(np.linspace(56, 304, 20))]
            strap(pile, path, 0.05, 'CharLeatherDark', 'quadril', 0.016, lambda p: vec(p[0], 0, p[2]))
            keys = onto(m, (0, hip + 0.03, 0), (0.95, 0, 0.3), 0.03, 0.5)[0]
            aro(pile, keys, facing((1, 0, 0.3)), -0.004, 0.004, 0.05, 0.04, 'Brass', 'quadril', 12)
            for i in range(5): pile.block(keys + vec(0.006, -0.075 - 0.008 * (i % 2), 0.05 * (i - 2) / 2), (0.007, 0.07, 0.014), ('MetalLight', 'Brass')[i % 2], 'quadril', 0.002, euler(9 * (i - 2)))
            shoulder = body.at('bracoE')
            broto(pile, glow, m, shoulder, (-0.6, 0.9, 0.15), 0.34, 'bracoE', 561, 6, 6, reach=0.4)
            broto(pile, glow, m, (-0.12, chest + 0.1, 0), (-0.35, 0.5, -1), 0.26, 'peito', 562, 4, 5)
            for i, (x, y, z, size) in enumerate(((0.3, 0.75, 0.55, 0.17), (-0.72, 0.42, 0.45, 0.14))):
                c = vec(0, waist + 0.055, 0.085)
                d = unit(vec(x, y, z))
                q = c + d * vec(0.375, 0.35, 0.365)
                for k in range(3): pile.rock(q + perto(d, 84, 120 * k + 30) * size * 0.32 - d * 0.02, (size * 0.34, size * 0.3, size * 0.17), 571 + 5 * i + k, 'barriga', casca, 9, facing(d))
                cacho(pile, glow, q, d, size, 'barriga', 581 + i, 4, 0.2, (22, 52), (0, 0, 0), 0)
        return after
    return M.inchar(body, dress, (skin, 'Leather'), ('bota', 'bota'), 'Rubber', 4)


def marreta_cristal(body, seed):
    pile, glow = Pile(), Pile()
    c = body.at('maoD') + vec(0.02, -0.16, 0.04)
    m = Massa(0.017, 0.05)
    m.on('carne', meat)
    m.ball(c + (0, 0.1, 0), (0.24, 0.2, 0.25), 'maoD', 0.08)
    pile.join(m.mesh(700))
    casco(pile, [(c + perto((0, -1, 0), a, w) * 0.17, perto((0, -1, 0), a, w), k) for a, w, k in ((0, 0, 1.2), (52, 20, 1.15), (58, 92, 1.0), (50, 165, 1.2), (60, 238, 1.05), (54, 310, 1.1), (98, 55, 0.95), (104, 130, 1.0), (96, 205, 0.95), (102, 275, 1.0), (100, 345, 0.95))], 0.21, 'maoD', seed)
    for i, (a, w, size) in enumerate(((30, 40, 0.46), (62, 130, 0.42), (70, 250, 0.36), (40, 300, 0.44), (92, 10, 0.34))):
        d = perto((0, -1, 0), a, w)
        cacho(pile, glow, c + d * 0.22, d, size, 'maoD', seed + 3 * i, 4, 0.19, (20, 50), (0, 0, 0), 0)
    a, b = body.at('antebracoD'), body.at('maoD')
    for i in range(11):
        t = 0.32 + 0.055 * i
        w = math.radians(137 * i)
        d = facing(b - a) @ vec(math.cos(w), math.sin(w), 0)
        r = 0.075 + 0.012 * (i % 3)
        pile.rock(mix(a, b, t) + d * 0.205 + vec(0.035, 0, 0.01), (r, r * 1.2, r * 0.6), seed + 50 + i, 'antebracoD', casca, 10, facing(d) @ euler(0, 0, 40 * i))
    return pile, glow


def bruto_mina(body):
    def dress(m):
        M.bermuda(m, body, azul, 601, (0.72, 0.47))
        crosta_em(m, 'pele', [brush(body.at('bracoD') + (0.1, 0.12, 0), (0.34, 0.26, 0.32)), brush((0.1, 2.12, -0.2), (0.34, 0.2, 0.2))], 602, crosta, 0.2, 0.06)

        def after(pile, glow, m):
            belt(pile, m, 1.2, 0.075, 'CharLeatherDark', 'quadril', 0.008, 'Brass', 0.024, layer='calca')
            for s, e in lados:
                band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.46, 0.06, 'Hazard', 0.008, 'calca', 16, 0.01, 0.4)
                band(pile, m, body.at('coxa' + e), body.at('canela' + e), 0.6, 0.034, 'EyeWhite', 0.008, 'calca', 16, 0.01, 0.4)
            q = onto(m, (0, 1.1, 0), (-0.9, 0, 0.5), 0.05, 0.7, 'calca')[0]
            pile.block(q, (0.09, 0.16, 0.14), 'MetalPlateDark', 'quadril', 0.016, euler(0, 30))
            lampada(pile, glow, q + (-0.03, 0.02, 0.08), (-0.3, 0.05, 1), 'quadril', 1.5, 'Rubber', 'Brass', lit=False)
            for i, (at, way, size, bone, count) in enumerate(((body.at('bracoD') + (0.08, 0.1, 0), (0.55, 1, 0.1), 0.6, 'bracoD', 6), (body.at('bracoD') + (0.1, 0.02, 0), (1, 0.35, -0.35), 0.42, 'bracoD', 4), ((0.16, 2.06, -0.1), (0.2, 0.75, -0.8), 0.46, 'peito', 5), ((-0.16, 2.06, -0.1), (-0.35, 0.6, -0.9), 0.3, 'peito', 4))):
                broto(pile, glow, m, at, way, size, bone, 611 + i, count, 6, reach=0.9)
        return after
    return M.massa_bruta(body, dress, marreta_cristal, 620)


looks = {
    'zumbi': {'abismo0': mineiro_turno, 'abismo1': catalogador, 'abismo2': escriturario, 'abismo3': vigia_museu},
    'corredor': {'abismo0': corredor_mina},
    'inchado': {'abismo0': almoxarife},
    'brutal': {'abismo0': bruto_mina}}
