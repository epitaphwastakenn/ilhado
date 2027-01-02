from FAUNA_neve import *


def pena(pile, root_, way, long, wide, bone, tone, normal=(0, 0, -1), thick=0.0055, both=True, lift=0.0, blunt=0.84):
    way, normal = unit(vec(*way)), unit(vec(*normal))
    side = np.cross(way, normal)
    outline = [(-0.3, 0.0), (0.3, 0.0), (0.5, 0.45), (0.47, 0.78), (0.28, 0.95), (0.0, 1.0), (-0.28, 0.95), (-0.47, 0.78), (-0.5, 0.45)]
    piece = Pile().slab([(x * wide, y * long) for x, y in outline], thick, 'White', bone, np.stack([side, way, np.cross(side, way)], axis=1), vec(*root_) + normal * lift, 0.3, 30, both)
    o = vec(*root_)

    def paint(p, n, o=o, way=way, side=side):
        q = p.copy()
        q[:, 0] = np.where(p[:, 0] * o[0] < 0, -p[:, 0], p[:, 0])
        along_, across = (q - o) @ way / long, (q - o) @ side / wide
        out = flat(p, tinta('CharLace'))
        bars = np.sin(along_ * tone[0] * math.tau + 0.9 * np.abs(across) * 1.4 + o[0] * 9)
        out = tinge(out, tinta('SteelGrayDark'), ramp(0.62, 0.86, bars) * ramp(0.16, 0.3, along_) * tone[1])
        out = tinge(out, tinta('WinterShade'), line(across, 0.05) * 0.8)
        return out * (1 + 0.07 * (kit.fios(p, 300, 2) - 0.5))[:, None]

    piece.zonas = [(0, len(piece.faces), paint, 1.1)]
    pile.join(piece)


def telhas(p, n):
    a = np.arctan2(np.abs(p[:, 0]), -p[:, 2] + 0.03)
    down = np.clip((0.405 - p[:, 1]) / 0.3, 0, 1)
    v = 7.0 * down ** 0.72 + a * 0.35
    out = flat(p, tinta('CharLace'))
    best = np.full(len(p), 9.0)
    for lag in (1, 0):
        row = np.floor(v) - lag
        wide = 5.2
        u = a * wide + 0.5 * (row % 2)
        side = (u - np.floor(u)) * 2 - 1
        length = v - row
        edge = 1.55 - 0.5 * side ** 2
        mine = length < edge
        tone = flat(p, tinta('CharLace')) * (0.93 + 0.07 * length)[:, None]
        tone = tinge(tone, tinta('SteelGrayDark'), line(length - edge + 0.34, 0.13) * 0.95 * ramp(1.0, 0.7, np.abs(side)))
        tone = tinge(tone, tinta('WinterShade'), line(side, 0.07) * 0.5)
        tone = tinge(tone, tinta('LeadGray'), line(length - edge, 0.06) * 0.55)
        out = np.where(mine[:, None], tone, out)
    return np.clip(out * (1 + 0.05 * (kit.fios(p, 320, 2) - 0.5))[:, None], 0, 255)


def guarda_asa(m, pile):
    body = [s for s in m.shapes if not s.cut and not s.bone.startswith(('asa', 'ponta'))]
    solid = lambda q: np.min(np.stack([s.distance(q) for s in body]), axis=0)
    S, E, W = vec(0.085, 0.37, 0.033), vec(0.185, 0.385, 0.033), vec(0.32, 0.37, 0.033)
    near = {b: pile.points[pile.skins[b] > 0.5] for b in ('asaD', 'asa2D', 'pontaD')}
    random = np.random.default_rng(3)

    def cost(x):
        one, two, three = euler(*x[:3]), euler(*x[3:6]), euler(*x[6:])
        elbow = S + one @ (E - S)
        wrist = elbow + two @ (W - E)
        out = 0.0
        for q in ((near['asaD'] - S) @ one.T + S, (near['asa2D'] - E) @ two.T + elbow, (near['pontaD'] - W) @ three.T + wrist):
            d = np.maximum(0, solid(q) + 0.006)
            out += 2 * d.max() + 2 * d.mean()
        return out

    best = None
    for start in range(160):
        x = random.uniform(-180, 180, 9)
        c = cost(x)
        if best is None or c < best[0]: best = (c, x)
    pool = [best] + [(cost(x), x) for x in random.uniform(-180, 180, (700, 9))]
    pool = sorted(pool, key=lambda q: q[0])[:8]
    for i, (c, x) in enumerate(pool):
        step = 60.0
        for k in range(420):
            y = x + random.normal(0, step, 9) * (random.random(9) < 0.4)
            d = cost(y)
            if d < c: c, x = d, y
            else: step = max(1.5, step * 0.988)
        pool[i] = (c, x)
    c, x = min(pool, key=lambda q: q[0])
    print('ASA GUARDADA sobra', round(c, 4))
    return euler(*x[:3]), euler(*x[3:6]), euler(*x[6:])


def coruja():
    f = Bicho('coruja_neve')
    f.sombra = 0.12
    f.root = 'corpo'
    f.bone('corpo', (0, 0.25, 0.0))
    f.bone('quadril', (0, 0.18, -0.01), 'corpo')
    f.bone('cauda1', (0, 0.13, -0.075), 'quadril')
    f.bone('peito', (0, 0.32, 0.0), 'corpo')
    f.bone('pescoco', (0, 0.4, 0.0), 'peito')
    f.bone('cabeca', (0, 0.43, 0.005), 'pescoco')
    f.bone('mandibula', (0, 0.43, 0.06), 'cabeca')
    f.bone('capaE', (-0.1, -0.35, 0.0), 'peito', True)
    f.bone('asaE', (-0.085, 0.37, 0.033), 'peito', True)
    f.bone('asa2E', (-0.185, 0.385, 0.033), 'asaE', True)
    f.bone('pontaE', (-0.32, 0.37, 0.033), 'asa2E', True)
    f.bone('pernaTE', (-0.045, 0.16, 0.0), 'quadril', True)
    f.bone('canelaTE', (-0.05, 0.095, 0.018), 'pernaTE', True)
    f.bone('pataTE', (-0.05, 0.032, 0.0), 'canelaTE', True)
    for s, e in lados: f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.05, 0, 0.012))
    m = Barro(0.0058, 0.016, 0.0035, 0.06, 260)
    m.on('pele', 'CharLace')
    m.ball((0, 0.31, 0.002), (0.121, 0.118, 0.115), 'peito', 0.04)
    m.ball((0, 0.235, 0.004), (0.126, 0.125, 0.121), 'corpo', 0.04)
    m.ball((0, 0.175, -0.008), (0.106, 0.09, 0.104), 'quadril', 0.04)
    m.cone((0, 0.16, -0.045), (0, 0.095, -0.1), 0.05, 0.022, 'cauda1', 0.03)
    m.cone((0, 0.36, 0.0), (0, 0.42, 0.003), 0.088, 0.07, 'pescoco', 0.03)
    for s, e in lados:
        m.cone((s * 0.042, 0.165, 0.0), (s * 0.05, 0.095, 0.014), 0.054, 0.043, 'pernaT' + e, 0.02)
        m.cone((s * 0.05, 0.095, 0.014), (s * 0.05, 0.035, 0.002), 0.042, 0.036, 'canelaT' + e, 0.01)
        m.ball((s * 0.05, 0.021, 0.012), (0.037, 0.024, 0.039), 'pataT' + e, 0.012)
        for k in range(7):
            a = k * math.tau / 7
            m.cone((s * 0.05 + 0.03 * math.sin(a), 0.062, 0.004 + 0.03 * math.cos(a)), (s * 0.05 + 0.046 * math.sin(a), 0.016, 0.008 + 0.046 * math.cos(a)), 0.017, 0.004, 'canelaT' + e, 0.008)
        for u in (-1, 0, 1): m.cone((s * 0.05 + u * 0.012, 0.016, 0.02), (s * 0.05 + u * 0.024, 0.0115, 0.056 - abs(u) * 0.007), 0.0155, 0.0125, 'pataT' + e, 0.008)
        m.cone((s * 0.05, 0.015, -0.005), (s * 0.05, 0.011, -0.03), 0.011, 0.009, 'pataT' + e, 0.008)
        m.box((s * 0.05, -0.03, 0), (0.1, 0.03, 0.3), 'pataT' + e, 0.002, None, 0.0, cut=True)
        m.ball((s * 0.098, 0.325, 0.012), (0.036, 0.06, 0.042), 'peito', 0.03)
        m.cone((s * 0.07, 0.365, 0.035), (s * 0.185, 0.383, 0.033), 0.032, 0.021, 'asa' + e, 0.02)
        m.cone((s * 0.185, 0.383, 0.033), (s * 0.32, 0.37, 0.033), 0.02, 0.014, 'asa2' + e, 0.008)
        m.cone((s * 0.32, 0.37, 0.033), (s * 0.385, 0.345, 0.033), 0.0135, 0.007, 'ponta' + e, 0.006)
    random = sorte.Random(4)
    marks = []
    for i in range(210):
        y, a = random.uniform(0.15, 0.37), random.uniform(-3.1, 3.1)
        q, n = onto(m, (0, y, 0), (math.sin(a), 0, math.cos(a)), 0, 0.2)
        if abs(q[0]) > 0.125 or any(np.linalg.norm(q - o) < 0.026 for o, _ in marks): continue
        marks.append((q, facing(n)))
    m.stain('pele', 'SteelGrayDark', any_of(*[inside(brush(q + (0, 0.004 * math.cos(i), 0), (0.0105, 0.0032, 0.01), fr)) for i, (q, fr) in enumerate(marks)]))
    skin = m.mesh(1250)
    for s, e in lados:
        for u, z, dz in ((-1, 0.061, 1), (0, 0.068, 1), (1, 0.061, 1), (0, -0.038, -1)):
            tip = vec(s * 0.05 + u * 0.0245, 0.012, z)
            skin.spike(tip, tip + (u * 0.003, -0.0115, 0.018 * dz), 0.0058, 'Soot', 'pataT' + e, 5, (0, 0.005, 0), steps=2)
    for i in range(6):
        u = i / 5
        a = math.radians(-84 + 66 * u)
        pena(skin, (0.315 + 0.065 * u, 0.366 - 0.02 * u, 0.033), (math.cos(a), math.sin(a), 0), 0.19 + 0.045 * math.sin(math.pi * (0.2 + 0.7 * u)), 0.05 - 0.008 * u, 'pontaD', (2.2, 0.65), lift=0.0022 * (i % 2) + 0.0006 * i)
    for i in range(6):
        u = i / 5
        pena(skin, (0.155 + 0.155 * u, 0.375, 0.033), (0.2 + 0.1 * u, -1, 0), 0.17 + 0.02 * u, 0.05, 'asa2D', (2.0, 0.65), lift=0.0025 * (i % 2) + 0.0006 * i)
    for i in range(3):
        u = i / 2
        pena(skin, (0.155 + 0.19 * u, 0.383, 0.029), (0.22 + 0.15 * u, -1, 0), 0.088, 0.078, 'asa2D' if u < 0.85 else 'pontaD', (1.3, 0.55), lift=0.0065 + 0.002 * (i % 2), thick=0.005)
    for i in range(5):
        u = (i - 2) / 2
        pena(skin, (0.016 * u, 0.125, -0.085 - 0.004 * (2 - abs(i - 2))), (0.34 * u, -1, -0.62), 0.112 - 0.012 * abs(u), 0.05, 'cauda1', (2.2, 0.8), (0, 0.5, -0.85), both=False, lift=0.0025 * (i % 2))
    global guardada
    guardada = guarda_asa(m, skin)
    for s, e in lados:
        capa = Barro(0.0052, 0.012, 0.003, 0.0, 300, 1.5)
        capa.on('pele', 'CharLace')
        c = 'capa' + e
        back = 0.0 if s > 0 else 0.008
        for i, (x, y, z) in enumerate(((0.012, 0.072, -0.15), (-0.002, 0.082, -0.146), (0.026, 0.088, -0.142))):
            capa.cone((s * 0.108, 0.215, -0.05), (s * 0.078, 0.14, -0.108), 0.036, 0.024, c, 0.012)
            capa.cone((s * 0.078, 0.14, -0.108), (s * -x if i else s * -0.014, y, z + back), 0.023, 0.005, c, 0.009)
        capa.ball((s * 0.117, 0.235, -0.022), (0.02, 0.085, 0.07), c, 0.01, euler(0, s * 14, s * 4) @ euler(24, 0, 0))
        capa.ball((s * 0.12, 0.28, -0.004), (0.022, 0.07, 0.064), c, 0.006, euler(0, s * 8, s * 5) @ euler(14, 0, 0))
        capa.ball((s * 0.106, 0.335, 0.006), (0.028, 0.058, 0.055), c, 0.012, euler(0, 0, s * 20))
        shell = capa.mesh(430)
        shell.zonas = [(0, len(shell.faces), telhas, 1.5)]
        skin.join(shell)
    b = 'cabeca'
    P = Place((0, 0.43, 0.005), None, 1.0)
    k = Barro(0.005, 0.014, 0.003, 0.05, 420, 1.9)
    k.on('pele', 'CharLace')
    P.cone(k, (0, 0.02, -0.005), (0, -0.03, -0.008), 0.072, 0.064, 'pescoco', 0.02)
    P.ball(k, (0, 0.042, 0.0), (0.083, 0.076, 0.08), b, 0.025)
    for s in (1, -1):
        P.ball(k, (s * 0.034, 0.036, 0.055), (0.042, 0.046, 0.026), b, 0.012, euler(0, s * 20, 0))
        P.ball(k, (s * 0.034, 0.039, 0.089), (0.025, 0.027, 0.0155), b, 0.012, euler(0, s * 20, 0), cut=True)
        P.cone(k, (s * 0.012, 0.055, 0.078), (s * 0.052, 0.074, 0.062), 0.012, 0.013, b, 0.012)
    P.cone(k, (0, 0.045, 0.07), (0, 0.012, 0.082), 0.012, 0.015, b, 0.012)
    k.stain('pele', 'WinterShade', any_of(*[inside(P.brush((s * 0.035, 0.037, 0.08), (0.029, 0.031, 0.03), euler(0, s * 20, 0))) for s in (1, -1)]))
    dots = []
    for i in range(70):
        a, h = random.uniform(-2.2, 2.2), random.uniform(0.35, 1.3)
        q, n = onto(k, P.p(0, 0.042, 0), (math.sin(a) * math.cos(h), math.sin(h), -math.cos(a) * math.cos(h)), 0, 0.2)
        if any(np.linalg.norm(q - o) < 0.019 for o, _ in dots): continue
        dots.append((q, facing(n)))
    k.stain('pele', 'SteelGrayDark', any_of(*[inside(brush(q, (0.006, 0.0026, 0.008), fr)) for q, fr in dots]))
    k.emenda(m, P, -0.2, 0.01)
    head = k.mesh(1080)
    local = Pile()
    local.tube([(0, 0.032, 0.083), (0, 0.022, 0.099), (0, 0.006, 0.103), (0, -0.006, 0.097)], [0.0085, 0.0105, 0.0065, 0.0012], 'Soot', b, 8, 70)
    local.tube([(0, 0.014, 0.085), (0, 0.006, 0.0935), (0, 0.001, 0.095)], [0.008, 0.0055, 0.0012], 'LeadGray', 'mandibula', 7, 70)
    P.put(head, local)
    olhos(head, k, (0.034, 0.039, 0.02), (0.18, 0.0, 1.0), 0.0205, 'Gold', 'Soot', sink=0.2, pupil=0.56, opened=0.27, tilt=-16, pitch=2, ahead=0.75, shine=0.24, place=P, rings=7, sides=14)
    skin.join(head)
    f.part('Corpo', skin)
    vida(f)
    return f


def vida(f):
    one, two, three = guardada

    def dobra(open_=0.0, lift=0.0):
        k = ease(min(1.0, max(0.0, open_)))
        turns = dict(asa=euler(0, lift * k, 0) @ between(one, np.eye(3), k), asa2=between(one.T @ two, np.eye(3), k), ponta=between(two.T @ three, np.eye(3), k))
        flat_ = np.diag([-1.0, 1.0, 1.0])
        out = capas(k)
        for name, r in turns.items(): out[name + 'D'], out[name + 'E'] = angles(r), angles(flat_ @ r @ flat_)
        return out

    def capas(k):
        inside_ = 7.0 * min(1.0, k * 1.8)
        return dict(capaD=(0, 0, inside_), capaE=(0, 0, -inside_))

    def parado(t):
        b, s = onda(t, 2), onda(t)
        olha = ease(min(1, max(0, (t - 0.1) / 0.06))) - ease(min(1, max(0, (t - 0.34) / 0.06)))
        outro = ease(min(1, max(0, (t - 0.5) / 0.07))) - ease(min(1, max(0, (t - 0.82) / 0.07)))
        return Pose((0, 0, 0), dict(corpo=(0.5 * b, 0, 0.8 * s), peito=(-1 * b, 0, 0), pescoco=(0, 34 * olha - 40 * outro, 0), cabeca=(2, 40 * olha - 50 * outro, 14 * olha), **dobra()))

    f.volta('parado', 6.5, parado, 90)

    def andar(t):
        a, b = onda(t), onda(t, 2, 0.1)
        return Pose((0.016 * a, -0.006 + 0.004 * b, 0), dict(corpo=(6, 0, -8 * a), pescoco=(-4 + 4 * b, 0, 4 * a), cabeca=(-2, 0, 4 * a), **dobra()))

    f.ritmo('andar', 0.5, 0.2, dict(TE=0.0, TD=0.5), 0.6, 0.03, 20, andar, 22)
    voa = dict(corpo=(74, 0, 0), peito=(0, 0, 0), pescoco=(-26, 0, 0), cabeca=(-46, 0, 0), quadril=(4, 0, 0), cauda1=(28, 0, 0), pernaTE=(50, 0, 0), pernaTD=(50, 0, 0), canelaTE=(10, 0, 0), canelaTD=(10, 0, 0), pataTE=(40, 0, 0), pataTD=(40, 0, 0))

    def asas(up, tip, sweep=0.0):
        return dict(capas(1.0), asaD=(0, up, -sweep), asaE=(0, -up, sweep), asa2D=(0, tip * 0.5, 0), asa2E=(0, -tip * 0.5, 0), pontaD=(0, tip, sweep), pontaE=(0, -tip, -sweep))

    def voar(t):
        u, d = onda(t), onda(t, 1, -0.17)
        return Pose((0, -0.028 * u, 0), {**voa, 'corpo': (74 - 3 * d, 0, 0), 'cabeca': (-46 + 3 * d, 0, 0), **asas(8 + 40 * u, 26 * d, 6)}, limp=1.0)

    def planar(t):
        a, b = onda(t), onda(t, 2)
        return Pose((0, 0.01 * a, 0), {**voa, 'corpo': (76, 0, 4 * a), 'cabeca': (-48, 14 * a, -4 * a), **asas(10 + 1.5 * b, 5 + 3 * b, 3)}, limp=1.0)

    f.clip('voar', 0.78, [voar(i / 26) for i in range(26)], True, 0.78 * 8)
    f.clips.append(('correr',) + f.clips[-1][1:])
    f.volta('planar', 3.0, planar, 30)
    calma = parado(0.0)
    freia = lambda up, tip: Pose((0, 0.16, -0.02), dict(corpo=(6, 0, 0), pescoco=(8, 0, 0), cabeca=(8, 0, 0), cauda1=(50, 0, 0), pernaTE=(-34, 0, 0), pernaTD=(-34, 0, 0), canelaTE=(10, 0, 0), canelaTD=(10, 0, 0), pataTE=(-10, 0, 0), pataTD=(-10, 0, 0), **asas(up, tip)), limp=1.0)
    toca = Pose((0, -0.035, 0), dict(corpo=(20, 0, 0), pescoco=(-8, 0, 0), cabeca=(-8, 0, 0), **dobra(0.9, 30)))
    f.cena('pousar', [(0, voar(0.25)), (0.3, freia(40, 20), quick), (0.5, freia(-20, -24)), (0.7, freia(44, 24)), (0.86, freia(-10, -18)), (1.0, toca, heavy), (1.3, Pose((0, 0, 0), dict(corpo=(4, 0, 0), **dobra(0.15, 10)))), (1.6, calma)], 46)
    f.cena('decolar', [(0, calma), (0.25, Pose((0, -0.05, 0), dict(corpo=(24, 0, 0), pescoco=(-10, 0, 0), cabeca=(-10, 0, 0), **dobra(0.95, 50))), quick), (0.42, Pose((0, 0.1, 0.02), {**voa, 'corpo': (34, 0, 0), 'cabeca': (-20, 0, 0), 'pescoco': (-10, 0, 0), **asas(-40, -24)}, limp=1.0), heavy), (0.62, Pose((0, 0.08, 0), {**voa, 'corpo': (58, 0, 0), **asas(50, 24)}, limp=1.0)), (0.85, voar(0.75)), (1.05, voar(0.25))], 32)
    gira = lambda y, z=0: Pose((0, 0, 0), dict(pescoco=(0, y * 0.45, 0), cabeca=(2, y * 0.55, z), **dobra()))
    f.cena('girar', [(0, calma), (0.5, gira(100)), (1.0, gira(178)), (1.9, gira(178)), (2.5, gira(0)), (3.1, gira(-178)), (3.9, gira(-178, 0)), (4.5, gira(0)), (4.9, gira(8, 42)), (5.6, gira(8, 42)), (6.0, calma)], 110)

    def comer(t):
        b, puxa = onda(t, 4), max(0.0, onda(t, 2)) ** 3
        return Pose((0, -0.02, 0), dict(corpo=(40 - 10 * puxa, 0, 0), quadril=(-30 + 8 * puxa, 0, 0), peito=(14, 0, 0), pescoco=(30 - 20 * puxa, 0, 0), cabeca=(26 - 14 * puxa, 0, 10 * b * (1 - puxa)), mandibula=(8 + 10 * b, 0, 0), **dobra()))

    def descansar(t):
        b = onda(t, 2)
        return Pose((0, -0.034 + 0.0015 * b, 0), dict(corpo=(-3 + 0.5 * b, 0, 0), peito=(2 - b, 0, 0), pescoco=(8, 0, 0), cabeca=(8 + b, 8, 5), **dobra()))

    f.volta('comer', 3.2, comer, 44)
    f.volta('descansar', 5.0, descansar, 36)
    tomba = deitado(f, 1, 0.1, dict(pescoco=(10, 0, 10), cabeca=(6, 20, 10), pernaTE=(20, 0, 0), pernaTD=(30, 0, 0), canelaTE=(-20, 0, 0), **dobra()), (70, 0, -30))
    f.cena('morrer', [(0, calma), (0.25, Pose((0, 0.02, 0), dict(cabeca=(-20, 0, 0), **dobra(0.8, 40))), quick), (0.7, tomba, heavy), (1.4, tomba)], 30)


if __name__ == '__main__':
    f = coruja()
    faz(f, spots=0.26)
    poses = {c[0]: c[4] for c in f.clips}
    scene_shot(shots + 'coruja_pousada.png', [f.posed(poses['parado'][0], yaw=38)], (0, 0.42, 2.1), (0, 0.27, 0), 85, (900, 900), 'neve')
    scene_shot(shots + 'coruja_voando.png', [f.posed(poses['voar'][4], yaw=52)], (0, 0.95, 2.7), (0, 0.27, 0), 75, (900, 900), 'neve', floor=False)
