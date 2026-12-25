from COSTAS_kit import *


def anel(theta, y, rx=0.25, zf=0.203, zb=0.186, n=2.7):
    s, c = math.sin(theta), math.cos(theta)
    x, z = math.copysign(abs(s) ** (2 / n), s) * rx, math.copysign(abs(c) ** (2 / n), c)
    return np.array((x, y, z * (zf if z > 0 else zb)))


def fora(theta):
    a, b = anel(theta - 0.02, 0), anel(theta + 0.02, 0)
    t = unit(b - a)
    return unit(np.array((-t[2], 0, t[0])) * (1 if np.array((-t[2], 0, t[0])) @ anel(theta, 0) > 0 else -1))


def passo(count, meio, reach):
    fine = np.linspace(meio - reach, meio + reach, 400)
    spots = np.array([anel(a, 0) for a in fine])
    along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(spots, axis=0), axis=1))])
    return [float(np.interp(along[-1] * i / (count - 1), along, fine)) for i in range(count)]


def cinto(p, color, y, wide, thick, edge=None, count=24, grow=0.0, tones=None):
    angles = [math.tau * i / count for i in range(count + 1)]
    path = [anel(a, y(a) if callable(y) else y, 0.25 + grow, 0.203 + grow, 0.186 + grow) for a in angles]
    start = len(p.faces)
    p.faixa(path, wide, thick, color, np.array([fora(a) for a in angles]), 60, edge, False)
    if tones:
        for f in range(start, min(len(p.faces), start + count * 12)):
            if (f - start) % 12 // 2 == 2: p.colors[f] = tones[(f - start) // 12 % len(tones)]
    return path


def fivela(p, center, rx, ry, color='Brass', pino='BrassDark', frame=None):
    frame = np.eye(3) if frame is None else frame
    p.aro(center, frame, rx, ry, 0.0065, color, 12, 5, 4)
    p.ficha(np.asarray(center) + frame @ np.array((rx * 0.35, 0, 0.004)), (rx * 1.5, 0.009, 0.009), pino, frame)


def raposa():
    p = Peca()
    fio = curva([(0, 0.895, -0.165), (0.005, 0.825, -0.245), (0.045, 0.74, -0.335), (0.125, 0.68, -0.415), (0.225, 0.68, -0.475), (0.305, 0.755, -0.5), (0.325, 0.87, -0.495), (0.28, 0.975, -0.47), (0.205, 1.035, -0.44)], 33)
    raios = np.interp(np.linspace(0, 1, 33), [0, 0.12, 0.3, 0.5, 0.66, 0.8, 0.92, 1], [0.034, 0.048, 0.086, 0.118, 0.126, 0.102, 0.056, 0.014])
    clay = Clay(0.0105)
    clay.crisp = 0.034
    for i in range(0, 32, 2): clay.cone(fio[i], fio[i + 2], raios[i], raios[i + 2], k=0.012)
    sorte = np.random.default_rng(4)
    for i, a, size in ((9, 100, 0.09), (11, 200, 0.1), (13, 150, 0.12), (14, 260, 0.1), (16, 105, 0.12), (17, 190, 0.13), (19, 130, 0.13), (20, 230, 0.12), (21, 80, 0.11), (22, 170, 0.13), (24, 120, 0.11), (24, 260, 0.11), (15, 20, 0.1), (19, 330, 0.11), (23, 20, 0.11), (26, 190, 0.09), (12, 320, 0.08)):
        t = unit(fio[i + 1] - fio[i - 1])
        s = unit(np.cross((0, 1, 0.01), t))
        d = s * math.sin(math.radians(a)) + np.cross(t, s) * math.cos(math.radians(a))
        base = fio[i] + d * raios[i] * 0.72
        clay.cone(base, base + d * size * 0.5 + t * size * 0.95, 0.054, 0.004, k=0.018)

    def ao_longo(q):
        d = np.linalg.norm(q[:, None, :] - fio[None, :, :], axis=2)
        k = np.argmin(d, axis=1)
        side = q - fio[k]
        return k / 32.0 + 0.0, np.arctan2(side[:, 0], side[:, 1] + side[:, 2] * 0.5), d[np.arange(len(q)), k]

    def ponta(q):
        soft = np.exp(-np.linalg.norm(q[:, None, :] - fio[None, :, :], axis=2) ** 2 / 0.0022)
        t = (soft * np.linspace(0, 1, 33)).sum(axis=1) / np.maximum(1e-9, soft.sum(axis=1))
        _, a, _ = ao_longo(q)
        zig = np.abs((a / math.tau * 7) % 1 - 0.5) * 2
        return t - 0.72 - (zig - 0.5) * 0.12
    clay.paint('CharFur', ponta)
    clay.paint('ClothBrown', lambda q: 0.115 - np.linalg.norm(q - fio[0], axis=1))
    p.massa(clay, 1000, 'ClothOrange')
    p.bloco((0, 0.925, -0.186), (0.075, 0.06, 0.03), 0.01, 'Leather', None, 1)
    p.torno((0, 0.905, -0.165), unit(fio[3] - fio[0]), ((0.05, 0), (0.054, 0.007), (0.054, 0.022), (0.046, 0.028)), 'CharLeatherDark', 12, 50)
    topo = np.array((0.0, 0.915, -0.232))
    for side in (-1, 1):
        asa = [(0, 0.008), (0.03, 0.036), (0.07, 0.04), (0.079, 0.0), (0.066, -0.032), (0.03, -0.024), (0, -0.008)]
        p.placa([(side * x, y) for x, y in asa], 0.024, 'ClothRed', olha((side * 0.3, 0.25, -1)), topo, 0.008, smooth=60, dome=0.008)
        p.placa([(side * x, y) for x, y in ((0.0, 0.0), (0.022, -0.004), (0.052, -0.07), (0.034, -0.066), (0.02, -0.08))], 0.012, 'CrabShell', olha((side * 0.25, 0.1, -1)), topo + (0, 0, 0.006), 0.003)
    p.bola(topo + (0, 0, -0.014), (0.018, 0.02, 0.015), 'CrabShell', None, 5, 8)
    guizo = topo + (0, -0.052, -0.034)
    p.cano([topo + (0, -0.012, -0.022), guizo + (0, 0.026, 0)], 0.005, 'BrassDark', 5)
    p.bola(guizo, 0.031, 'Gold', None, 8, 12)
    p.torno(guizo + (0, -0.004, 0), (0, 1, 0), ((0.0315, -0.004), (0.0335, 0), (0.0315, 0.004)), 'BrassDark', 12, 60)
    p.ficha(guizo + (0, -0.018, -0.0245), (0.007, 0.02, 0.008), 'Black', olha((0, -0.6, -1)))
    p.bola(guizo + (0, -0.011, -0.0285), 0.0065, 'Black', None, 4, 6)
    folha_ = fio[13] + np.array((-0.03, 0.09, -0.075))
    p.pluma(folha_, folha_ + (-0.055, 0.07, -0.03), 0.055, (0.2, 0.4, -0.8), 'JungleGrass', None, 0.01, 0.004, 0.006, ((0, 0.1), (0.12, 0.55), (0.45, 1), (0.8, 0.55), (1, 0.05)))
    return p


def patinho():
    p = Peca()
    amarelo, sombra, bico = 'BlossomYellow', 'BlossomYellowDark', 'ClothOrange'

    def tubo(theta):
        c, s = math.cos(theta), math.sin(theta)
        r = 0.05 + 0.052 * abs(c) ** 1.5 + (0.012 if c > 0 else 0)
        n = 2.5
        rx, rz = 0.222 + r * 0.8, (0.182 if c > 0 else 0.168) + r * 0.78
        return np.array((math.copysign(abs(s) ** (2 / n), s) * rx, 0.94 - 0.012 * c, math.copysign(abs(c) ** (2 / n), c) * rz)), r
    voltas, lados, rows, tones = 32, 9, [], []
    for i in range(voltas + 1):
        a = math.tau * i / voltas
        c, r = tubo(a)
        d = unit(tubo(a + 0.02)[0] - tubo(a - 0.02)[0])
        o = unit(np.cross((0, 1, 0), d))
        if o @ c < 0: o = -o
        rows.append([c + o * math.cos(k) * r * (0.86 if abs(math.sin(a)) > 0.8 else 1) + np.array((0, math.sin(k) * r * 1.04, 0)) for k in (math.tau * (j + 0.5) / lados for j in range(lados))])
        if i < voltas: tones.append('White' if i in (4, 5, 10, 11, 20, 21, 26, 27) else amarelo)
    points, faces, tint = [q for row in rows[:-1] for q in row], [], []
    for i in range(voltas):
        for j in range(lados):
            a, b = i * lados + j, i * lados + (j + 1) % lados
            c, d = (i + 1) % voltas * lados + j, (i + 1) % voltas * lados + (j + 1) % lados
            faces += [(a, b, d), (a, d, c)]
            tint += [tones[i]] * 2
    p.solido(points, faces, tint, 80)
    clay = Clay(0.0088)
    clay.crisp = 0.05
    o = np.array((0, 1.06, 0.335))
    clay.ball(o + (0, 0.03, 0), (0.088, 0.084, 0.086), k=0.03)
    clay.cone(o + (0, -0.055, -0.015), o + (0, 0.0, 0), 0.075, 0.062, k=0.035)
    clay.cone(o + (0, 0.1, -0.02), o + (0.012, 0.142, -0.05), 0.02, 0.007, k=0.016)
    clay.cone(o + (0.0, 0.1, -0.03), o + (-0.016, 0.128, -0.066), 0.016, 0.006, k=0.012)
    cabeca = len(p.points)
    p.massa(clay, 420, amarelo)
    boca = Clay(0.0075)
    boca.ball(o + (0, 0.017, 0.098), (0.05, 0.0165, 0.042), k=0.01)
    boca.ball(o + (0, 0.034, 0.088), (0.027, 0.017, 0.034), k=0.014)
    boca.ball(o + (0, -0.006, 0.085), (0.036, 0.012, 0.034), k=0.004)
    p.massa(boca, 200, bico, True)
    for side in (-1, 1): p.bola(o + (side * 0.0115, 0.044, 0.113), (0.004, 0.003, 0.004), 'BruteDark', None, 3, 5)
    for side in (-1, 1):
        lente = olha((side * 0.34, 0.08, 1))
        p.placa([(-0.036, 0.021), (0.036, 0.024), (0.038, 0.002), (0.02, -0.021), (-0.014, -0.022), (-0.034, -0.004)], 0.014, 'Black', lente, o + (side * 0.041, 0.063, 0.083), 0.004, smooth=40)
        p.ficha(o + np.array((side * 0.041, 0.063, 0.083)) + lente @ np.array((-0.014, 0.008, 0.008)), (0.022, 0.006, 0.003), 'Glass', lente @ euler(0, 0, 28), 0.001)
        p.cano(curva([o + (side * 0.074, 0.075, 0.068), o + (side * 0.092, 0.07, 0.02), o + (side * 0.088, 0.062, -0.025)], 4), 0.0052, 'Black', 5)
    p.cano([o + (-0.016, 0.077, 0.093), o + (0.016, 0.077, 0.093)], 0.0055, 'Black', 5)
    base = o + (0, -0.06, 0)
    p.points[cabeca:] = base + (p.points[cabeca:] - base) * 1.22
    for dx, h, tone in ((0, 0.12, amarelo), (-0.05, 0.07, sombra), (0.05, 0.07, sombra)): p.cano(curva([(dx * 0.6, 0.97, -0.27), (dx * 0.9, 0.99 + h * 0.3, -0.335), (dx * 1.3, 0.99 + h * 0.75, -0.37), (dx * 1.6, 1.0 + h, -0.365)], 6), [(0.05, 0.034), (0.048, 0.034), (0.041, 0.03), (0.031, 0.024), (0.018, 0.015), (0.004, 0.004)], tone, 8, 80, (0, 0, 1))
    for side in (-1, 1):
        for k, (w, y, z) in enumerate(((0.082, 0.0, 0.0), (0.07, -0.022, -0.022))): p.pluma((side * 0.272, 0.985 + y, 0.215), (side * (0.292 + k * 0.004), 0.99 + y * 1.4, 0.05 - z * 1.6), w, (side, 0.25, 0.2), sombra if k else amarelo, None, 0.03, side * 0.0, 0.012)
    pino = np.array((0.15, 1.018, -0.225))
    p.torno(pino, (0.2, 1, -0.3), ((0.017, -0.01), (0.017, 0.006), (0.01, 0.008), (0.01, 0.024), (0.014, 0.026), (0.013, 0.036)), 'White', 9, 40)
    for a in (0.34, -0.34, math.pi - 0.36, math.pi + 0.36):
        c, r = tubo(a)
        n = unit(np.array((c[0] * 0.8, 0.16, c[2])))
        p.placa(estrela(0.03, 5, 0.52), 0.008, 'ClothBlue', olha(n), c + n * (r * 1.0), 0.002)
    return p


def coelho():
    p = Peca()
    q = Peca()
    pelo, claro, dentro = 'ClothPink', 'CharTeeth', 'BlossomPinkDark'
    clay = Clay(0.0068)
    clay.crisp = 0.04
    clay.tint = pelo
    clay.ball((0, 0, 0), (0.077, 0.068, 0.062), k=0.02)
    clay.ball((0.0, -0.112, 0.004), (0.052, 0.062, 0.045), k=0.02)
    orelha = curva([(0.028, 0.05, 0), (0.034, 0.1, 0.004), (0.03, 0.15, 0.004), (0.022, 0.205, 0.0)], 4)
    clay.chain(orelha, [0.021, 0.027, 0.026, 0.012], k=0.018)
    caida = curva([(-0.034, 0.05, 0), (-0.062, 0.1, -0.004), (-0.105, 0.094, -0.012), (-0.128, 0.04, -0.02)], 5)
    clay.chain(caida, [0.02, 0.025, 0.027, 0.028, 0.018], k=0.018)
    clay.chain([(0.04, -0.082, 0), (0.08, -0.12, -0.012), (0.094, -0.158, -0.02)], [0.02, 0.019, 0.024], k=0.012)
    clay.chain([(-0.04, -0.082, 0), (-0.076, -0.126, -0.006), (-0.084, -0.164, -0.016)], [0.02, 0.019, 0.024], k=0.012)
    clay.chain([(0.026, -0.155, 0), (0.036, -0.2, -0.004), (0.04, -0.234, -0.018)], [0.025, 0.022, 0.029], k=0.012)
    clay.chain([(-0.026, -0.155, 0), (-0.032, -0.205, 0.002), (-0.03, -0.242, -0.014)], [0.025, 0.022, 0.029], k=0.012)
    clay.ball((0, -0.135, 0.052), 0.024, k=0.006)
    clay.tint = claro
    clay.ball((0, -0.022, -0.046), (0.038, 0.027, 0.028), k=0.012)
    clay.ball((0, -0.118, -0.018), (0.036, 0.046, 0.032), k=0.008)
    clay.tint = None
    clay.paint(claro, inside(brush((0, -0.135, 0.062), 0.028)))
    clay.paint(dentro, inside(stroke((0.034, 0.085, -0.028), (0.026, 0.17, -0.026), 0.016, 0.01), stroke((-0.1, 0.094, -0.04), (-0.124, 0.05, -0.046), 0.017, 0.012)))
    q.massa(clay, 900, pelo)
    q.placa(oval(0.0155, 0.0165, 12), 0.01, 'Black', olha((0.3, 0.1, -1)), (0.032, 0.012, -0.056), 0.003, smooth=60, dome=0.003)
    q.bola((0.028, 0.019, -0.065), 0.0045, 'White', None, 4, 5)
    for a in (45, -45): q.ficha((-0.034, 0.012, -0.058), (0.034, 0.0072, 0.007), 'Black', olha((-0.32, 0.1, -1)) @ euler(0, 0, a), 0.002)
    q.placa([(-0.011, 0.007), (0.011, 0.007), (0, -0.008)], 0.01, dentro, olha((0, 0.1, -1)), (0, -0.008, -0.074), 0.003, smooth=60)
    q.cano([(0, -0.014, -0.0745), (0, -0.03, -0.073)], 0.0024, 'Black', 4)
    q.cano(curva([(-0.022, -0.028, -0.068), (-0.01, -0.035, -0.072), (0, -0.03, -0.073), (0.01, -0.035, -0.072), (0.022, -0.028, -0.068)], 7), 0.0024, 'Black', 4)
    cor = olha((0.35, 0.12, -1))
    q.placa(coracao(0.02, 14), 0.009, 'ClothRed', cor, (0.02, -0.096, -0.05), 0.003, smooth=60, dome=0.002)
    remendo = olha((-0.55, 0.75, -0.6))
    base = np.array((-0.03, 0.05, -0.036))
    q.placa([(-0.019, -0.016), (0.017, -0.019), (0.02, 0.015), (-0.016, 0.019)], 0.008, 'ClothNavy', remendo, base, 0.002)
    for a, b in (((-0.019, -0.016), (0.017, -0.019)), ((0.017, -0.019), (0.02, 0.015)), ((0.02, 0.015), (-0.016, 0.019)), ((-0.016, 0.019), (-0.019, -0.016))): q.pontos([base + remendo @ np.array((*a, 0.004)), base + remendo @ np.array((*b, 0.004))], remendo[:, 2], 'CharTeeth', 2, 0.011, 0.0034, 0.001, True)
    cen = np.array((-0.092, -0.19, -0.036))
    q.torno(cen + (0.012, 0.028, 0), (-0.35, -1, -0.1), ((0.008, -0.006), (0.019, 0.004), (0.018, 0.02), (0.012, 0.05), (0.004, 0.075)), 'ClothOrange', 8, 60)
    for k, (dx, dz) in enumerate(((0.0, 0), (0.014, 0.006), (-0.008, 0.008))): q.spike(cen + (0.012, 0.03, 0), cen + (0.022 + dx, 0.068, dz), 0.0095, 'LeafMid', 'corpo', 5, (0, 0, 0), 70, False, 2)
    gola = [(math.sin(a) * 0.045, -0.06 + math.cos(a) * 0.004, math.cos(a) * 0.042) for a in np.linspace(0, math.tau, 13)]
    q.cano(gola, 0.0085, 'ClothNavy', 5, 80, caps=False)
    q.giro(euler(0, 0, -7), (0.022, 0.205, 0))
    q.points = q.points * 1.12
    q.giro(olha((0.72, 0, 0.72)), (0, 0, 0), (-0.285, 0.712, -0.185))
    p.join(q)
    laco = q.points[np.argmax(q.points[:, 1])] - (0, 0.024, 0)
    quadro = olha((0.72, 0, 0.72))
    p.aro(laco + (0, 0.012, 0), quadro, 0.021, 0.031, 0.0055, 'MetalLight', 12, 5, 2.6)
    p.ficha(laco + (0, 0.012, 0) + quadro @ np.array((0.021, 0.004, 0)), (0.0145, 0.022, 0.0145), 'Red', quadro, 0.003)
    alto = np.array((-0.222, 0.945, -0.152))
    p.faixa(curva([laco + (0, 0.036, 0.0), (laco + alto) / 2 + (-0.006, 0.022, -0.006), alto], 5), 0.028, 0.009, 'ClothNavy', (-0.72, 0.1, -0.72))
    p.faixa(curva([alto + (0, 0.018, 0.0), alto + (-0.01, -0.012, -0.01), alto + (-0.004, -0.045, -0.004)], 4), 0.046, 0.016, 'Leather', (-0.72, 0.1, -0.72))
    return p


def granada(p, center, frame, kind):
    q = Peca()
    if kind == 'abacate':
        perfil = curva([(0, -0.052), (0.034, -0.045), (0.05, -0.014), (0.043, 0.018), (0.027, 0.042), (0.013, 0.06), (0, 0.064)], 9)
        contorno = np.concatenate([perfil, (perfil * np.array((-1, 1)))[1:-1][::-1]])
        rows = []
        for size, z in ((0.35, 0.044), (0.75, 0.034), (0.96, 0.014), (1.0, -0.006), (0.96, -0.012)): rows.append([np.array((x * size, y * size, z)) for x, y in contorno])
        q.grade(rows, 'JungleLeafDark', smooth=70, tones=['PineDark', 'PineDark', 'JungleLeafDark', 'JungleLeafDark'])
        for size, z, tone in ((0.93, -0.0155, 'MeadowGrass'), (0.74, -0.018, 'PlasterCream')): q.placa(contorno * size + (0, -0.001), 0.007, tone, np.diag([1.0, 1, -1]), (0, 0, z), 0.0015, smooth=60)
        q.bola((0, -0.015, -0.021), (0.021, 0.021, 0.015), 'WoodDark', None, 6, 10)
        for side in (-1, 1): q.bola((side * 0.0075, -0.012, -0.0348), (0.0028, 0.0042, 0.002), 'Black', None, 3, 5)
        q.cano(curva([(-0.006, -0.0215, -0.0345), (0, -0.0245, -0.0352), (0.006, -0.0215, -0.0345)], 3), 0.0014, 'Black', 3)
        topo = 0.058
    elif kind == 'fumo':
        q.torno((0, -0.05, 0), (0, 1, 0), ((0.026, 0), (0.031, 0.005), (0.031, 0.03), (0.0325, 0.031), (0.0325, 0.046), (0.031, 0.047), (0.031, 0.092), (0.026, 0.099)), 'MetalPlateDark', 11, 45, ['MetalPlateDark', 'MetalPlateDark', 'Hazard', 'Hazard', 'Hazard', 'MetalPlateDark', 'MetalPlateDark'])
        topo = 0.046
    else:
        rows = []
        for y, r in ((-0.05, 0.018), (-0.045, 0.031), (-0.021, 0.0405), (-0.0185, 0.0365), (-0.016, 0.042), (0.008, 0.042), (0.0105, 0.0365), (0.013, 0.039), (0.035, 0.029), (0.044, 0.018)):
            rows.append([np.array((math.cos(math.tau * s / 12) * r * (1 if s % 2 else 0.88), y, math.sin(math.tau * s / 12) * r * (1 if s % 2 else 0.88))) for s in range(12)])
        q.grade(rows, 'ClothOlive', smooth=38, tones=['OliveDark', 'OliveLight', 'OliveDark', 'OliveDark', 'ClothOlive', 'OliveDark', 'OliveDark', 'OliveLight', 'OliveDark'])
        topo = 0.042
    q.torno((0, topo, 0), (0, 1, 0), ((0.0155, 0), (0.0155, 0.01), (0.011, 0.012), (0.011, 0.024)), 'MetalDark', 7, 40)
    q.faixa(curva([(0, topo + 0.028, 0.002), (0.012, topo + 0.03, 0), (0.028, topo + 0.012, 0), (0.044 if kind == 'frag' else 0.036, topo - 0.03, 0), (0.05 if kind != 'fumo' else 0.038, topo - 0.06, 0)], 6), 0.014, 0.0045, 'MetalLight' if kind != 'abacate' else 'Brass', lambda v: np.array((1, 0.8, 0)))
    q.aro((-0.02, topo + 0.012, -0.012), olha((-0.45, 0, -1)), 0.0145, 0.0145, 0.0028, 'Gold', 9, 3)
    q.points = q.points * (1.34 if kind != 'abacate' else 1.45)
    q.giro(frame, (0, 0, 0), center)
    p.join(q)


def granadas():
    p = Peca()

    def y(a): return 0.945 - 0.018 * math.cos(a - 0.6)
    cinto(p, 'CharCanvas', y, 0.056, 0.013, 'KhakiDark', 24)
    for side in (-1, 1): p.ficha(anel(side * 0.16, y(0)) + (0, 0, 0.008), (0.012, 0.062, 0.012), 'Leather')
    fivela(p, anel(0, y(0)) + (0, 0, 0.011), 0.041, 0.034)
    for a, kind in ((0.72, 'frag'), (-0.72, 'fumo'), (2.32, 'frag'), (-2.45, 'abacate'), (3.05, 'fumo')):
        n = fora(a)
        spot = anel(a, y(a) - 0.032)
        quadro = np.stack([np.cross((0, 1, 0), -n), np.array((0, 1.0, 0)), -n], axis=1)
        p.bloco(spot + n * 0.012 + (0, -0.026, 0), (0.112, 0.09, 0.036), 0.013, 'KhakiDark' if kind != 'abacate' else 'ClothGreen', quadro, 1)
        centro = spot + n * (0.068 if kind != 'abacate' else 0.056) + (0, 0.006, 0)
        granada(p, centro, quadro @ euler(0, 0, {'frag': 5, 'fumo': -5, 'abacate': -9}[kind]), kind)
        volta = [centro + quadro @ np.array((x, -0.028, z)) for x, z in ((-0.062, 0.058), (-0.062, -0.012), (-0.038, -0.052), (0.038, -0.052), (0.062, -0.012), (0.062, 0.058))]
        if kind != 'abacate': p.faixa(volta, 0.02, 0.007, 'Leather', lambda v, c=centro: (v - c) * np.array((1, 0, 1)))
    for a in (1.62, -1.62, 1.9, -1.9):
        n = fora(a)
        p.torno(anel(a, y(a)) + n * 0.006, n, ((0.0085, 0), (0.0085, 0.003), (0.004, 0.0045)), 'Brass', 7, 40)
    return p


def coldres():
    p = Peca()

    def y(a): return 0.93 + 0.012 * math.cos(a)
    couro, escuro, claro = 'Leather', 'CharLeatherDark', 'BarkLight'
    cinto(p, couro, y, 0.066, 0.014, claro, 24)
    p.placa(oval(0.056, 0.044, 14, 2.8), 0.014, 'Brass', np.eye(3), anel(0, y(0)) + (0, 0, 0.014), 0.005, smooth=50)
    p.placa(estrela(0.036, 5, 0.46), 0.014, 'CharTeeth', np.eye(3), anel(0, y(0)) + (0, 0, 0.023), 0.004, smooth=20)
    for side in (-1, 1): p.bola(anel(0, y(0)) + (side * 0.044, 0, 0.02), 0.0065, 'Red', None, 4, 6)
    for a in passo(9, math.pi, 1.02):
        n = fora(a)
        spot = anel(a, y(a)) + n * 0.012
        p.cano([spot + (0, -0.022, 0), spot + (0, 0.022, 0), spot + (0, 0.026, 0), spot + (0, 0.044, 0), spot + (0, 0.052, 0)], [0.0105, 0.0105, 0.009, 0.007, 0.002], 'Brass', 6, 50, tones=['Brass', 'Brass', 'CopperWorn', 'CopperWorn'])
        p.ficha(spot + n * 0.0085, (0.025, 0.02, 0.008), couro, olha(n), 0.003)
    lado = Peca()
    forma = [(-0.05, 0.075), (0.052, 0.085), (0.056, 0.02), (0.045, -0.06), (0.034, -0.145), (0.012, -0.17), (-0.018, -0.165), (-0.034, -0.13), (-0.046, -0.05), (-0.056, 0.02)]
    quadro = np.stack([np.array((0, 0, 1.0)), np.array((0, 1.0, 0)), np.array((1.0, 0, 0))], axis=1)
    c = np.array((0.283, 0.79, 0.0))
    lado.placa(np.array(forma) * 1.12, 0.012, escuro, quadro, c + (-0.018, 0.004, 0), 0.004, smooth=40)
    lado.placa(forma, 0.034, couro, quadro, c, 0.012, None, escuro, 50, 0.004)
    lado.placa([(-0.054, 0.052), (0.056, 0.058), (0.056, 0.03), (-0.056, 0.024)], 0.042, escuro, quadro, c + (0.002, 0, 0), 0.005, smooth=40)
    lado.torno(c + (0.022, 0.041, 0), (1, 0, 0), ((0.019, 0), (0.02, 0.005), (0.011, 0.009)), 'Brass', 9, 40)
    lado.placa(estrela(0.0105, 5, 0.5), 0.005, 'Red', quadro, c + (0.0315, 0.041, 0), 0.001)
    borda = np.array(forma)[2:]
    for k in range(1, 6):
        a, b = borda[k] * 0.86, borda[k + 1] * 0.86
        lado.pontos([c + quadro @ np.array((a[0], a[1] - 0.004, 0.0175)), c + quadro @ np.array((b[0], b[1] - 0.004, 0.0175))], (1, 0, 0), 'DuneLight', 2, 0.015, 0.0042, 0.0012)
    lado.faixa(curva([(0.262, 0.945, 0.024), (0.274, 0.91, 0.022), (0.276, 0.87, 0.018)], 4), 0.04, 0.012, escuro, (1, 0.1, 0))
    lado.faixa(curva([(0.262, 0.945, -0.024), (0.274, 0.91, -0.022), (0.276, 0.87, -0.018)], 4), 0.026, 0.012, escuro, (1, 0.1, 0))
    for dz in (-0.012, 0.012): lado.cano(curva([c + (0.0, -0.165, dz * 0.5), c + (0.006, -0.2, dz), c + (0.004, -0.235, dz * 1.7)], 4), 0.0042, claro, 4)
    arma = Peca()
    arma.bloco((0, -0.02, 0.012), (0.026, 0.05, 0.075), 0.008, 'MetalLight', None, 1)
    arma.torno((0, -0.018, 0.012), (0, 1, 0), ((0.022, -0.02), (0.024, -0.016), (0.024, 0.014), (0.02, 0.018)), 'MetalPlate', 9, 40)
    arma.bloco((0, 0.024, -0.02), (0.012, 0.024, 0.016), 0.004, 'MetalDark', euler(-28, 0, 0), 1)
    cabo = curva([(0, 0.0, -0.022), (0, 0.032, -0.052), (0, 0.044, -0.09), (0, 0.036, -0.122)], 6)
    arma.cano(cabo, [(0.017, 0.022), (0.0155, 0.019), (0.0165, 0.02), (0.0185, 0.0235), (0.0195, 0.026), (0.0175, 0.022)], 'CharTeeth', 8, 70, redondo=True)
    arma.placa(oval(0.0095, 0.0095, 8), 0.04, 'Gold', quadro, (0, 0.04, -0.075), 0.002, smooth=60)
    arma.aro((0, -0.012, -0.05), quadro, 0.024, 0.02, 0.0036, 'Brass', 9, 4)
    arma.giro(euler(-22, 0, 0), (0, 0, 0), (0.281, 0.888, 0.012))
    lado.join(arma)
    ancora = np.array((0.262, 0.93, 0.0))
    lado.points = ancora + (lado.points - ancora) * np.array((1.02, 1.14, 1.16))
    p.join(lado)
    p.espelha(lado)
    return p


def cantil():
    p = Peca()

    def y(a): return 0.935
    cinto(p, 'ClothOlive', y, 0.054, 0.012, 'OliveDark', 22)
    for i in range(18):
        a = 0.42 + (math.tau - 0.84) * i / 17
        if 1.9 < a < 4.4: continue
        n = fora(a)
        p.torno(anel(a, 0.935) + n * 0.005, n, ((0.0075, 0), (0.0075, 0.003), (0.004, 0.0035)), 'BrassDark', 6, 40)
    p.bloco(anel(0, 0.935) + (0, 0, 0.012), (0.07, 0.056, 0.016), 0.006, 'BrassDark', None, 1)
    p.ficha(anel(0, 0.935) + (0, 0, 0.021), (0.048, 0.034, 0.006), 'Brass', None, 0.004)
    q = Peca()
    q.cano([(-0.19, 0, 0), (0.115, 0, 0)], 0.0165, 'WoodLight', 9, 60)
    for x in (-0.14, 0.06): q.torno((x, 0, 0), (1, 0, 0), ((0.018, 0), (0.019, 0.003), (0.019, 0.013), (0.018, 0.016)), 'WoodDark', 9, 50)
    q.cano([(-0.2, -0.05, 0), (-0.2, 0.05, 0)], 0.015, 'ClothBlack', 8, 70, redondo=True)
    q.torno((-0.2, 0, 0), (1, 0, 0), ((0.02, -0.012), (0.021, 0.0), (0.019, 0.035)), 'MetalDark', 9, 40)
    q.torno((0.1, 0, 0), (1, 0, 0), ((0.02, 0), (0.0235, 0.008), (0.0235, 0.036), (0.018, 0.05)), 'MetalDark', 9, 40)
    lamina = [(0.135, -0.05), (0.15, -0.072), (0.235, -0.076), (0.285, -0.058), (0.33, 0.0), (0.285, 0.058), (0.235, 0.076), (0.15, 0.072), (0.135, 0.05)]
    dobra = lambda v: np.array((v[0], v[1], v[2] - 0.02 * (abs(v[1]) / 0.07) ** 2 + 0.012 * max(0, (v[0] - 0.2) / 0.1) ** 2))
    q.placa(lamina, 0.009, 'OliveDark', np.diag([1.0, 1, -1]), (0, 0, 0), 0.003, 'OliveDark', 'SteelGrayLight', 50, 0.0, dobra)
    q.cano([(0.14, 0, -0.006), (0.225, 0, -0.008)], [(0.012, 0.01), (0.004, 0.003)], 'ClothOlive', 6, 60)
    q.placa(coracao(0.021, 14), 0.004, 'CharTeeth', np.diag([1.0, 1, -1]) @ euler(0, 0, 90), (0.258, 0, -0.0025), 0.001)
    q.giro(euler(0, 0, 9), (0, 0, 0), (-0.055, 0.862, -0.252))
    p.join(q)
    for x in (-0.13, 0.045):
        yy = 0.862 + (x + 0.055) * 0.158
        p.faixa(curva([(x, 0.955, -0.192), (x, 0.93, -0.23), (x, yy + 0.012, -0.277), (x, yy - 0.024, -0.262), (x, yy - 0.012, -0.226), (x, 0.92, -0.198)], 9), 0.03, 0.008, 'Leather', lambda v, k=yy: v - np.array((v[0], k + 0.004, -0.248)))
        p.aro((x, 0.91, -0.254), olha((0, 0.45, -1)), 0.02, 0.0135, 0.004, 'Brass', 8, 4, 4)
    c = np.array((-0.236, 0.79, -0.15))
    quadro = olha((-0.75, 0.06, -0.66))
    garrafa = Peca()
    garrafa.torno((0, 0, -0.034), (0, 0, 1), ((0.05, 0), (0.072, 0.008), (0.081, 0.024), (0.081, 0.044), (0.072, 0.06), (0.05, 0.068)), 'ClothGreen', 16, 60, ['ClothGreen', 'ClothGreen', 'PaintGreen', 'ClothGreen', 'ClothGreen'])
    garrafa.torno((0, 0.075, 0), (0, 1, 0), ((0.022, 0), (0.02, 0.018), (0.017, 0.02), (0.017, 0.026), (0.0235, 0.028), (0.0235, 0.046), (0.019, 0.051)), 'MetalLight', 9, 40, ['MetalLight', 'MetalLight', 'MetalLight', 'CharLeatherDark', 'CharLeatherDark', 'CharLeatherDark'])
    garrafa.faixa([(math.sin(a) * 0.085, math.cos(a) * 0.085, 0) for a in np.linspace(0.35, math.tau - 0.35, 15)], 0.03, 0.007, 'Leather', lambda v: v)
    garrafa.faixa([(-0.074, 0, 0.032), (0, 0.0, 0.04), (0.074, 0, 0.032)], 0.026, 0.007, 'Leather', (0, 0, 1))
    garrafa.torno((0, 0, 0.042), (0, 0, 1), ((0.021, 0), (0.021, 0.004), (0.015, 0.006)), 'Brass', 10, 40)
    corrente(garrafa, curva([(0.022, 0.108, 0), (0.05, 0.1, 0.01), (0.052, 0.078, 0.02)], 8), 4, 0.011, 0.0024, 'MetalLight', (0, 0, 1))
    for i in range(6):
        a = math.tau * i / 6
        garrafa.pluma((-0.028 + math.sin(a) * 0.006, 0.046 + math.cos(a) * 0.006, 0.041), (-0.028 + math.sin(a) * 0.029, 0.046 + math.cos(a) * 0.029, 0.044), 0.02, (0, 0, 1), 'White', None, 0.006, plan=((0, 0.5), (0.6, 1), (1, 0.5)))
    garrafa.bola((-0.028, 0.046, 0.044), (0.0095, 0.0095, 0.006), 'ClothYellow', None, 4, 7)
    garrafa.giro(quadro @ euler(0, 0, 8), (0, 0, 0), c)
    p.join(garrafa)
    for s in (-1, 1):
        a = c + quadro @ np.array((s * 0.036, 0.074, 0.0))
        p.faixa(curva([a, a + (0.004, 0.05, 0.006), anel(math.pi + 0.95 + s * 0.13, 0.94)], 4), 0.016, 0.007, 'Leather', fora(math.pi + 0.95))
    caneca = Peca()
    caneca.torno((0, -0.045, 0), (0, 1, 0), ((0.03, 0), (0.034, 0.004), (0.037, 0.078), (0.041, 0.08), (0.041, 0.085), (0.034, 0.085), (0.031, 0.012)), 'CharLace', 11, 45, ['ClothBlue', 'CharLace', 'ClothBlue', 'ClothBlue', 'ClothBlue', 'SnowShadow'])
    caneca.aro((0, -0.004, -0.043), np.stack([np.array((0, 0, 1.0)), np.array((0, 1.0, 0)), np.array((-1.0, 0, 0))], axis=1), 0.022, 0.026, 0.0052, 'CharLace', 10, 5, 2.4)
    for a, h in ((2.2, 0.0), (0.4, 0.012), (3.9, -0.02)): caneca.bola((math.sin(a) * 0.0345, h, math.cos(a) * 0.0345), (0.008, 0.0065, 0.008), 'ClothBlue', None, 3, 6)
    caneca.giro(olha((0.78, 0, -0.62)) @ euler(0, 180, 0) @ euler(10, 0, -12), (0, 0, 0), (0.226, 0.823, -0.166))
    p.join(caneca)
    p.cano(curva([(0.2, 0.93, -0.165), (0.214, 0.885, -0.2), (0.207, 0.85, -0.2)], 4), 0.006, 'Leather', 5)
    return p


def caveira():
    p = Peca()
    pontos_ = []
    for a in (0.7, 1.95, 3.0):
        n = fora(a)
        p.faixa([anel(a, 0.965) + n * 0.004, anel(a, 0.935) + n * 0.01, anel(a, 0.905) + n * 0.006], 0.036, 0.012, 'ClothBlack', n)
        for h in (0.95, 0.92): p.spike(anel(a, h) + n * 0.012, anel(a, h) + n * 0.036, 0.0105, 'MetalLight', 'corpo', 4, (0, 0, 0), 30, False, 1)
        pontos_.append(anel(a, 0.9) + n * 0.018)
    a, m, b = pontos_
    longa = curva([a, (0.255, 0.835, 0.125), (0.284, 0.795, 0.03), (0.274, 0.835, -0.07), m], 60)
    curta = curva([a + (0, 0.008, 0.002), (0.266, 0.885, 0.1), (0.287, 0.868, 0.02), (0.272, 0.885, -0.07), m + (0, 0.008, 0)], 60)
    queda = np.array((0.158, 0.786, -0.272))
    atras = curva([m, (0.225, 0.835, -0.215), queda, (0.09, 0.835, -0.25), b], 60)
    corrente(p, longa, 11, 0.0245, 0.0066, 'MetalLight', (1, 0, 0), ['SteelGrayLight', 'MetalLight'])
    corrente(p, curta, 8, 0.0215, 0.0052, 'BrassDark', (1, 0, 0), ['Brass', 'BrassDark'])
    corrente(p, atras, 10, 0.0245, 0.0066, 'MetalLight', (0.4, 0, -1), ['SteelGrayLight', 'MetalLight'])
    o = np.array((0, 0, 0.0))
    clay = Clay(0.0072)
    clay.crisp = 0.035
    clay.ball(o + (0, 0.02, 0), (0.07, 0.066, 0.05), k=0.02)
    clay.box(o + (0, -0.046, -0.01), (0.04, 0.03, 0.03), k=0.03, round=0.018)
    clay.ball(o + (0.044, -0.014, -0.03), (0.021, 0.015, 0.014), k=0.016, both=True)
    clay.ball(o + (0.029, 0.006, -0.05), (0.0215, 0.021, 0.024), k=0.006, both=True, cut=True)
    clay.cone(o + (0, -0.022, -0.052), o + (0, -0.01, -0.052), 0.0095, 0.004, k=0.003, cut=True)
    clay.paint('Black', inside(*pair(brush(o + (0.029, 0.006, -0.044), (0.0205, 0.02, 0.022))), brush(o + (0, -0.019, -0.046), (0.0095, 0.013, 0.016))))
    q = Peca()
    q.massa(clay, 500, 'Bone', True)
    q.bola((0.029, 0.005, -0.036), 0.0105, 'Magic', None, 5, 8)
    q.bola((-0.029, 0.005, -0.036), 0.0065, 'Magic', None, 5, 8)
    for i in range(4): q.ficha(((i - 1.5) * 0.0165, -0.066, -0.037), (0.0145, 0.022, 0.012), 'CharTeeth', euler(0, 180, 0), 0.003)
    racha = [(-0.036, 0.085), (-0.026, 0.066), (-0.036, 0.056), (-0.022, 0.036), (-0.03, 0.052), (-0.021, 0.064), (-0.03, 0.082)]
    q.solido([np.array((x, y - 0.004, -0.0505 * math.sqrt(max(0.05, 1 - (x / 0.071) ** 2 - ((y - 0.024) / 0.068) ** 2)) - 0.0008)) for x, y in racha] + [np.array((-0.03, 0.055, -0.03))], [(i, (i + 1) % 7, 7) for i in range(7)] + [(0, 1, 6), (1, 5, 6), (1, 2, 5), (2, 4, 5), (2, 3, 4)], 'Black', 20)
    coroa = []
    for y, r, tone in ((0.066, 0.04, 0), (0.084, 0.044, 0)): coroa.append([np.array((math.sin(math.tau * s / 10) * r, y, math.cos(math.tau * s / 10) * r * 0.82)) for s in range(10)])
    q.grade(coroa, 'Gold', smooth=60)
    for s in range(5):
        a = math.tau * s / 5 + math.pi
        c = np.array((math.sin(a) * 0.041, 0.082, math.cos(a) * 0.034))
        q.spike(c, c + (math.sin(a) * 0.012, 0.036, math.cos(a) * 0.01), 0.013, 'Gold', 'corpo', 5, (0, 0, 0), 40, False, 1)
        q.bola(c + (math.sin(a) * 0.012, 0.038, math.cos(a) * 0.01), 0.0062, 'Red', None, 4, 5)
    q.points = q.points * 1.3
    q.giro(olha((-0.32, 0, 1)) @ euler(0, 0, 8), (0, 0, 0), (0.17, 0.652, -0.29))
    p.join(q)
    p.cano([queda + (0, 0.004, 0), queda + (0.004, -0.03, -0.004)], 0.0075, 'MetalLight', 6)
    trava = np.array((0.284, 0.795, 0.03))
    quadro = olha((1, 0, 0.1))
    p.bloco(trava + (0.002, -0.034, 0), (0.048, 0.042, 0.02), 0.005, 'Brass', quadro, 1)
    p.aro(trava + (0.002, -0.01, 0), quadro, 0.0145, 0.02, 0.0042, 'MetalLight', 9, 4)
    p.bola(trava + (0.002, -0.032, 0) + quadro[:, 2] * 0.0105, (0.005, 0.0065, 0.003), 'Black', None, 4, 6)
    return p


def livro():
    p = Peca()
    q = Peca()
    capa_, escuro, ouro = 'LichPurple', 'BossReserved06', 'Brass'
    w, h, t = 0.182, 0.24, 0.062
    q.bloco((0.004, 0, 0), (w - 0.014, h - 0.022, t - 0.012), 0.006, 'Paper', None, 1)
    for i in range(4): q.ficha((w / 2 - 0.004, 0, -0.018 + i * 0.012), (h - 0.03, 0.0022, 0.004), 'MummyCloth', olha((1, 0, 0), (0, 0, 1)), 0.0005)
    for z in (-1, 1): q.bloco((0, 0, z * (t / 2 - 0.003)), (w, h, 0.012), 0.005, capa_, None, 1)
    lombo = [[np.array((-w / 2 + 0.006 - math.sin(a) * 0.016, y, math.cos(a) * t / 2)) for a in np.linspace(0, math.pi, 7)] + [np.array((-w / 2 + 0.012, y, -t / 2 + 0.008)), np.array((-w / 2 + 0.012, y, t / 2 - 0.008))] for y in (-h / 2, h / 2)]
    q.grade(lombo, escuro, smooth=60)
    for y in (-0.075, -0.0, 0.075): q.grade([[v + np.array((-0.003, y + s * 0.009 - (h / 2 if row else -h / 2), 0)) for v in lombo[row]] for row, s in ((0, -1), (1, 1))], ouro, smooth=60)
    for x in (-1, 1):
        for y in (-1, 1):
            canto = [(0, 0), (-0.052, 0), (-0.04, -0.018), (-0.018, -0.04), (0, -0.052)]
            for z in (-1, 1): q.placa([(x * (w / 2 + 0.003 + a), y * (h / 2 + 0.003 + b)) for a, b in canto], 0.009, ouro, np.diag([1.0, 1, z]), (0, 0, z * (t / 2 + 0.0025)), 0.002, smooth=20)
    c = np.array((0.004, 0.012, -t / 2 - 0.004))
    chapa = np.diag([1.0, 1, -1])
    q.placa(oval(0.062, 0.05, 18, 1.8), 0.012, ouro, chapa, c, 0.004, smooth=50)
    q.placa(oval(0.053, 0.041, 18, 1.8), 0.012, escuro, chapa, c + (0, 0, -0.003), 0.003, smooth=50)
    q.bola(c + (0, 0, -0.004), (0.041, 0.034, 0.022), 'EyeWhite', None, 7, 12)
    olho = unit(np.array((0.12, 0.05, -1)))
    for r, d, tone in ((0.0215, 0.0195, 'Magic'), (0.0155, 0.0215, 'FleaLight')): q.placa(oval(r, r, 12), 0.006, tone, olha(olho), c + (0, 0, -0.004) + olho * d, 0.0015, smooth=60)
    q.placa(oval(0.0052, 0.0145, 10), 0.006, 'Black', olha(olho), c + (0, 0, -0.004) + olho * 0.0238, 0.001, smooth=60)
    q.bola(c + (0, 0, -0.004) + olho * 0.0268 + (-0.0085, 0.009, 0), 0.0038, 'White', None, 4, 5)
    for s, corte in ((1, 0.36), (-1, 0.24)):
        tampa = []
        for i in range(4):
            lat = math.pi * corte * i / 3
            tampa.append([c + np.array((math.sin(lat) * math.cos(m) * 0.046, s * math.cos(lat) * 0.039, -0.004 - math.sin(lat) * math.sin(m) * 0.0275)) for m in np.linspace(-0.25, math.pi + 0.25, 9)])
        q.manto(tampa, lambda i, j: True, 0.005, capa_, capa_)
    for i in range(6):
        y = 0.09 - i * 0.034
        for z in (-1, 1): q.spike((w / 2 - 0.004, y - (0.016 if z > 0 else 0), z * (t / 2 - 0.004)), (w / 2 + 0.016, y - (0.016 if z > 0 else 0), z * 0.006), 0.0115, 'CharTeeth', 'corpo', 5, (0.01, 0, 0), 60, False, 2)
    lingua = curva([(0.03, -h / 2 + 0.03, -0.008), (0.04, -h / 2 - 0.018, -0.012), (0.056, -h / 2 - 0.06, -0.03), (0.082, -h / 2 - 0.092, -0.024), (0.108, -h / 2 - 0.09, -0.014)], 10)
    q.cano(lingua, [(0.022, 0.0085)] * 5 + [(0.025, 0.0085), (0.027, 0.009), (0.026, 0.009), (0.02, 0.008), (0.009, 0.005)], 'CharTongue', 8, 80, (0, 0, 1), redondo=False)
    q.faixa([(w / 2 + 0.022, -0.02, -0.03), (w / 2 + 0.026, -0.02, 0), (w / 2 + 0.022, -0.02, 0.03)], 0.03, 0.008, 'CharLeatherDark', (1, 0, 0))
    for z in (-1, 1): q.faixa([(w / 2 + 0.024, -0.02, z * 0.034), (w / 2 - 0.045, -0.02, z * (t / 2 + 0.005))], 0.03, 0.008, 'CharLeatherDark', (0.3, 0, z))
    q.torno((w / 2 - 0.04, -0.02, -t / 2 - 0.006), (0, 0, -1), ((0.011, 0), (0.011, 0.005), (0.006, 0.008)), 'Gold', 8, 40)
    q.points = q.points * 1.12
    frente = olha((0.75, 0, 0.66)) @ euler(0, 0, -7)
    centro = np.array((-0.277, 0.7, -0.172))
    q.giro(frente, (0, 0, 0), centro)
    p.join(q)
    for a, alvo in ((-1.72, centro + frente @ np.array((-0.075, 0.146, 0))), (-2.45, centro + frente @ np.array((0.075, 0.146, 0)))):
        n = fora(a)
        topo = anel(a, 0.925) + n * 0.008
        p.faixa([anel(a, 0.965) + n * 0.002, anel(a, 0.94) + n * 0.009, anel(a, 0.912) + n * 0.004], 0.034, 0.011, 'CharLeatherDark', n)
        p.aro(np.array(alvo) + (0, 0.002, 0), olha((0.75, 0, 0.66)), 0.014, 0.017, 0.0046, ouro, 9, 4)
        corrente(p, [topo, np.array(alvo) + (0, 0.008, 0)], 4, 0.0145, 0.0038, 'BrassDark', (0.75, 0, 0.66), ['Brass', 'BrassDark'])
    return p


def pergaminho():
    p = Peca()
    c = np.array((0, 0.905, -0.26))
    faixa_ = cinto(p, 'ClothNavy', 0.938, 0.078, 0.014, 'ClothBlue', 24)
    q = Peca()
    q.torno((-0.2, 0, 0), (1, 0, 0), ((0.066, 0), (0.071, 0.005), (0.071, 0.06), (0.073, 0.061), (0.073, 0.339), (0.071, 0.34), (0.071, 0.395), (0.066, 0.4)), 'Paper', 16, 45, ['Paper', 'Paper', 'LabTeal', 'LabTeal', 'LabTeal', 'Paper', 'Paper'])
    for side in (-1, 1):
        q.torno((side * 0.2, 0, 0), (side, 0, 0), ((0.052, 0), (0.044, 0.001), (0.042, 0.004), (0.028, 0.004), (0.026, 0.0)), 'MummyCloth', 14, 40, ['Paper', 'MummyCloth', 'Paper', 'MummyCloth'])
        q.torno((side * 0.2, 0, 0), (side, 0, 0), ((0.021, 0), (0.021, 0.016), (0.034, 0.018), (0.039, 0.026), (0.039, 0.04), (0.03, 0.05), (0.012, 0.054)), 'ClothRed', 8, 45, ['CharLeatherDark', 'Gold', 'Gold', 'ClothRed', 'ClothRed', 'Gold'])
        q.torno((side * 0.145 - 0.006, 0, 0), (1, 0, 0), ((0.0735, 0), (0.077, 0.002), (0.077, 0.01), (0.0735, 0.012)), 'Gold', 12, 50)
    for x, r in ((-0.085, 0.024), (0.085, 0.024)):
        for ang in ((0.9, 2.3) if x > 0 else (1.6,)):
            n = np.array((0, math.cos(ang), -math.sin(ang)))
            q.aro(np.array((x + (0.02 if ang > 2 else -0.01), 0, 0)) + n * 0.0745, olha(n, (1, 0, 0)), r, r, 0.0046, 'Gold', 9, 3)
            q.bola(np.array((x + (0.02 if ang > 2 else -0.01), 0, 0)) + n * 0.073, (0.0085, 0.0085, 0.0085), 'Gold', None, 3, 5)
    for x in (-0.028, 0.028): q.torno((x - 0.007, 0, 0), (1, 0, 0), ((0.074, 0), (0.0815, 0.002), (0.0815, 0.012), (0.074, 0.014)), 'ClothRed', 12, 60)
    no = np.array((0, 0.034, -0.082))
    q.bola(no, (0.03, 0.021, 0.019), 'ClothRed', None, 6, 9)
    for side in (-1, 1):
        laco = curva([no, no + (side * 0.045, 0.034, -0.012), no + (side * 0.088, 0.014, -0.014), no + (side * 0.055, -0.014, -0.012), no], 8)
        q.cano(laco, 0.0085, 'ClothRed', 5, 80)
        ponta = curva([no, no + (side * 0.03, -0.04, -0.018), no + (side * 0.042, -0.105, -0.014)], 5)
        q.cano(ponta, 0.008, 'ClothRed', 5, 80)
        q.torno(ponta[-1] + (0, 0.008, 0), (0, -1, 0), ((0.01, 0), (0.0145, 0.008), (0.011, 0.016), (0.021, 0.05), (0.016, 0.053)), 'ClothRed', 7, 40, ['Gold', 'Gold', 'CrabShell', 'CrabShell'])
    q.giro(euler(0, 0, 5), (0, 0, 0), c)
    p.join(q)
    r = Peca()
    pano = []
    for i in range(9):
        fio = curva([(0, -0.066, -0.028), (0, -0.095, -0.052), (0, -0.15, -0.062), (0, -0.215, -0.066), (0, -0.262, -0.09), (0, -0.25, -0.122)], 9)[i]
        pano.append([fio + (x, 0, 0.004 * math.sin(x * 40)) for x in (-0.105, -0.07, -0.035, 0, 0.035, 0.07, 0.105)])
    r.manto(pano, lambda i, j: True, 0.006, 'Paper', 'MummyCloth')
    meio = np.array((0.0, -0.158, -0.0665))
    chapa = olha((0, 0.03, -1))
    espiral = [meio + chapa @ np.array((math.cos(a) * (0.011 + 0.0056 * a) * 0.94, math.sin(a) * (0.011 + 0.0056 * a) * 0.94, 0.002)) for a in np.linspace(0, math.tau * 1.05, 17)]
    r.faixa(espiral, lambda t: 0.0125 - 0.007 * t, 0.004, 'Black', (0, 0.03, -1))
    for dx in (-0.007, 0.01): r.bola(meio + (dx, 0.004, -0.001), (0.0032, 0.0048, 0.002), 'Black', None, 3, 5)
    r.ficha(meio + chapa @ np.array((-0.066, -0.046, 0.002)), (0.028, 0.028, 0.006), 'ClothRed', chapa, 0.002)
    r.ficha(meio + chapa @ np.array((-0.066, -0.046, 0.005)), (0.012, 0.012, 0.004), 'Paper', chapa, 0.001)
    r.giro(euler(0, 0, 5), (0, 0, 0), c)
    p.join(r)
    for x in (-0.115, 0.115): p.faixa(curva([(x, 0.965, -0.196), (x, 0.988, -0.246), (x * 1.01, 0.955, -0.33), (x, 0.88, -0.338), (x, 0.838, -0.278), (x, 0.88, -0.2)], 9), 0.026, 0.008, 'CharLeatherDark', lambda v: v - np.array((v[0], 0.91, -0.258)))
    n = np.array((1.0, 0, 0))
    lado = np.stack([np.array((0, 0, 1.0)), np.array((0, 1.0, 0)), n], axis=1)
    p.placa([(-0.05, 0.07), (0.05, 0.07), (0.05, -0.05), (0.032, -0.075), (-0.032, -0.075), (-0.05, -0.05)], 0.032, 'ClothNavy', lado, (0.273, 0.835, 0.0), 0.008, None, 'ClothBlack', 40)
    p.placa([(-0.053, 0.03), (0.053, 0.03), (0.046, -0.012), (0, -0.028), (-0.046, -0.012)], 0.012, 'ClothBlack', lado, (0.291, 0.862, 0.0), 0.004)
    p.torno((0.297, 0.85, 0), n, ((0.0085, 0), (0.0085, 0.004), (0.004, 0.006)), 'Gold', 8, 40)
    for z, a in ((-0.022, -8), (0.02, 7)):
        k = Peca()
        k.cano([(0, -0.03, 0), (0, 0.052, 0)], (0.0085, 0.0085), 'ClothBlack', 6, 60)
        for i in range(3): k.torno((0, -0.002 + i * 0.018, 0), (0, 1, 0), ((0.0095, 0), (0.0105, 0.004), (0.0095, 0.008)), 'ClothRed', 6, 60)
        k.aro((0, 0.07, 0), lado, 0.0165, 0.0165, 0.0046, 'MetalLight', 10, 4)
        k.giro(euler(a, 0, 0), (0, 0, 0), (0.274, 0.93, z))
        p.join(k)
    return p


def casaco():
    p = Peca()
    tons = ('ClothRed', 'TimberRedDark', 'CharStrap')
    linhas, colunas = 10, 29

    def pano(u, v):
        a = math.pi + u * 1.98
        s = v ** 1.15
        base = anel(a, 0.965 - 0.02 * abs(u) - v * (0.455 - 0.12 * abs(u) ** 2.2))
        n = fora(a)
        atras = max(0, -math.cos(a))
        aberto = 0.012 + s * (0.035 + 0.125 * atras)
        onda = math.cos(u * 15.7) * 0.02 * s
        return base + n * (aberto + onda)
    rows = [[pano(j / (colunas - 1) * 2 - 1, i / (linhas - 1)) for j in range(colunas)] for i in range(linhas)]

    def xadrez(i, j):
        if i >= linhas - 2: return 'CharStrap'
        a, b = (j // 2) % 2, i % 2
        return tons[a + b]
    p.manto(rows, lambda i, j: True, 0.016, xadrez, 'CrabShell')
    gola = [pano(u, 0.0) + (0, 0.004, 0) for u in np.linspace(-1, 1, 21)]
    grosso = [0.026 + 0.013 * (1 - abs(u)) for u in np.linspace(-1, 1, 21)]
    p.cano(gola, [(g, g * 0.85) for g in grosso], 'ClothRed', 7, 80, tones=[tons[i % 2] for i in range(20)], redondo=True)
    capuz = np.array((0, 0.925, -0.235))
    no = anel(0, 0.945) + (0.012, 0, 0.026)
    for side in (-1, 1):
        ombro = pano(side * 0.98, 0.05)
        manga = curva([ombro] + [anel(side * a, 0.955 - 0.006 * k) + fora(side * a) * 0.02 for k, a in enumerate((1.05, 0.85, 0.62, 0.38))] + [no + (-side * 0.004, 0.004, -0.002)], 9)
        p.cano(manga, [(0.037, 0.03)] * 8 + [(0.026, 0.024)], 'ClothRed', 7, 80, tones=[tons[0], tons[1]] * 4)
        fim = curva([no + (side * 0.006, 0, 0.006), no + (side * 0.045, -0.05, 0.022), no + (side * 0.058, -0.13, 0.016), no + (side * 0.05, -0.215, 0.012)], 9)
        p.cano(fim, [(0.022, 0.02), (0.032, 0.024), (0.037, 0.026), (0.038, 0.026), (0.038, 0.026), (0.038, 0.026), (0.038, 0.026), (0.036, 0.026), (0.034, 0.024)], 'ClothRed', 8, 80, tones=[tons[0], tons[1]] * 4)
        p.torno(fim[-1] + (0, 0.012, 0), unit(fim[-1] - fim[-2]), ((0.036, 0), (0.0385, 0.004), (0.036, 0.034), (0.026, 0.036), (0.022, 0.02)), 'CharStrap', 10, 50, flat=0.76)
        p.bola(fim[-1] + (side * 0.012, 0.004, 0.027), (0.0068, 0.0068, 0.004), 'CharTeeth', None, 4, 7)
    p.bola(no + (0, 0, 0.006), (0.044, 0.04, 0.034), 'ClothRed', None, 7, 10)
    p.cano(curva([no + (-0.036, 0.024, 0.018), no + (0.0, 0.012, 0.043), no + (0.03, -0.03, 0.022)], 6), [(0.022, 0.012)] * 6, 'TimberRedDark', 6, 80, (0, 0, 1))
    etiqueta = pano(0.0, 0.05)
    p.ficha(etiqueta + (0, -0.034, -0.026), (0.055, 0.034, 0.006), 'CharTeeth', olha((0, 0.2, -1)), 0.002)
    for i in range(2): p.ficha(etiqueta + (0, -0.028 - i * 0.011, -0.0305 - i * 0.002), (0.036 - i * 0.012, 0.004, 0.003), 'ClothGray', olha((0, 0.2, -1)), 0.0005)
    def bolso(u, v):
        q = pano(u, v)
        n = unit(np.cross(pano(u + 0.01, v) - pano(u - 0.01, v), pano(u, v + 0.01) - pano(u, v - 0.01)))
        return q, (n if n[2] < 0 else -n)
    q, n = bolso(-0.42, 0.52)
    quadro = olha(n)
    p.placa([(-0.05, 0.055), (0.05, 0.055), (0.05, -0.04), (0.0, -0.062), (-0.05, -0.04)], 0.014, 'TimberRedDark', quadro, q + n * 0.013, 0.003, None, 'CharStrap')
    p.placa([(-0.053, 0.022), (0.053, 0.022), (0.05, -0.006), (0, -0.018), (-0.05, -0.006)], 0.012, 'CharStrap', quadro, q + n * 0.019 + quadro @ np.array((0, 0.038, 0)), 0.003)
    p.bola(q + n * 0.027 + quadro @ np.array((0, 0.036, 0)), (0.0085, 0.0085, 0.005), 'CharTeeth', None, 4, 7)
    q, n = bolso(0.42, 0.5)
    quadro = olha(n) @ euler(0, 0, 8)
    p.placa(estrela(0.047, 5, 0.52), 0.01, 'ClothYellow', quadro, q + n * 0.012, 0.003, smooth=20)
    for i in range(4): p.pontos([q + n * 0.017 + quadro @ np.array((math.sin(a) * 0.024, math.cos(a) * 0.024, 0)) for a in (math.tau * i / 4, math.tau * i / 4 + 0.5)], n, 'CharLeatherDark', 1, 0.012, 0.004)
    return p


pecas = [raposa, patinho, coelho, granadas, coldres, cantil, caveira, livro, pergaminho, casaco]
if __name__ == '__main__': roda(pecas, boneco.hips, 'cintura', 'costas,tres,lado,quina')
