from COSTAS_kit import *


def ursinho():
    p = Peca()
    pelo, claro, dentro, linha = 'PlankLight', 'CharFur', 'DesertSand', 'CharLeatherDark'
    clay = Clay(0.0085)
    clay.crisp = 0.045
    clay.tint = pelo
    clay.ball((0, 1.045, -0.315), (0.165, 0.175, 0.135), k=0.02)
    clay.ball((0, 1.02, -0.2), (0.14, 0.14, 0.07), k=0.05)
    clay.ball((0, 1.335, -0.405), (0.172, 0.15, 0.14), k=0.035)
    clay.ball((0.132, 1.462, -0.392), (0.062, 0.062, 0.036), k=0.018, both=True)
    clay.ball((0.132, 1.466, -0.436), (0.036, 0.036, 0.026), k=0.008, both=True, cut=True)
    arm = curva([(0.105, 1.2, -0.27), (0.142, 1.33, -0.2), (0.15, 1.404, -0.09), (0.148, 1.408, 0.03), (0.146, 1.345, 0.135), (0.142, 1.262, 0.186)], 7)
    clay.chain(arm, [0.052, 0.046, 0.04, 0.04, 0.042, 0.046, 0.054], k=0.04, both=True)
    clay.cone((0.095, 0.965, -0.36), (0.135, 0.925, -0.455), 0.066, 0.058, k=0.03, both=True)
    clay.ball((0.14, 0.932, -0.482), (0.062, 0.068, 0.034), k=0.02, both=True)
    clay.tint = dentro
    clay.ball((0, 1.05, -0.375), (0.118, 0.125, 0.086), k=0.012)
    clay.tint = claro
    clay.ball((0, 1.297, -0.525), (0.078, 0.058, 0.044), k=0.02)
    clay.tint = None
    clay.paint(claro, inside(brush((0.132, 1.468, -0.44), (0.04, 0.04, 0.034)), brush((-0.132, 1.468, -0.44), (0.04, 0.04, 0.034))))
    p.massa(clay, 720, pelo, True)
    for side in (-1, 1):
        sola = np.array([side * 0.142, 0.932, -0.514])
        p.placa(oval(0.034, 0.03, 12) + (0, -0.014), 0.008, claro, olha((0, 0, -1)), sola, 0.003, smooth=60)
        for dx, dy in ((-0.03, 0.026), (0, 0.037), (0.03, 0.026)): p.bola(sola + (dx, dy, 0.002), (0.0135, 0.0135, 0.008), claro, None, 3, 6)
        pata = np.array([side * 0.142, 1.258, 0.232])
        p.bola(pata, (0.021, 0.02, 0.009), claro, None, 4, 9)
    p.placa(coracao(0.026, 16), 0.02, linha, olha((0, 0.25, -1)), (0, 1.318, -0.566), 0.006, smooth=60)
    p.cano(curva([(0, 1.292, -0.571), (0, 1.274, -0.571)], 3), 0.0032, linha, 5)
    p.cano(curva([(-0.036, 1.276, -0.562), (-0.018, 1.264, -0.568), (0, 1.274, -0.571), (0.018, 1.264, -0.568), (0.036, 1.276, -0.562)], 9), 0.0034, linha, 5)
    olho = olha((-0.32, 0.12, -1))
    p.placa(oval(0.025, 0.025, 14), 0.014, 'Black', olho, (-0.072, 1.363, -0.53), 0.004, smooth=60, dome=0.004)
    p.bola((-0.08, 1.372, -0.541), 0.006, 'White', None, 4, 6)
    outro = olha((0.32, 0.12, -1))
    p.placa(oval(0.032, 0.032, 14), 0.012, 'ClothBlue', outro, (0.072, 1.363, -0.528), 0.004, smooth=60)
    p.aro(np.array((0.072, 1.363, -0.528)) + outro @ np.array((0, 0, 0.007)), outro, 0.025, 0.025, 0.004, 'Stained', 12, 4)
    for turn in (45, 135): p.bloco(np.array((0.072, 1.363, -0.528)) + outro @ np.array((0, 0, 0.007)), (0.03, 0.005, 0.005), 0.002, 'CharTeeth', outro @ euler(0, 0, turn), 1)
    zipper, lados = gruda(clay, curva([(-0.108, 1.085, -0.418), (-0.06, 1.045, -0.444), (0, 1.03, -0.452), (0.06, 1.045, -0.444), (0.108, 1.085, -0.418)], 13), 0.002)
    p.faixa(zipper, 0.034, 0.01, linha, lados)
    for i in range(1, 12):
        n = lados[i]
        p.ficha(zipper[i] + n * 0.0075, (0.0095, 0.02, 0.009), 'Brass', olha(n, np.cross(n, unit(zipper[i + 1] - zipper[i - 1]))))
    pull = zipper[1] + lados[1] * 0.012
    quadro = olha(lados[1])
    p.ficha(pull, (0.024, 0.026, 0.014), 'Brass', quadro, 0.004)
    p.aro(pull + quadro @ np.array((0, -0.034, 0.001)), quadro, 0.0125, 0.023, 0.0044, 'BrassDark', 8, 4)
    (centro,), (n,) = gruda(clay, [(0.066, 1.143, -0.427)], 0.002)
    frente = olha(n)
    p.placa(coracao(0.036, 16), 0.012, 'ClothRed', frente, centro, 0.004, smooth=60, dome=0.003)
    for q in coracao(0.027, 9): p.pontos([centro + frente @ np.array((q[0] - 0.004, q[1], 0.007)), centro + frente @ np.array((q[0] + 0.004, q[1], 0.007))], n, 'CharTeeth', 1, 0.009, 0.0034)
    laco = np.array((0, 1.203, -0.452))
    for side in (-1, 1):
        asa = [(0, 0.006), (0.028, 0.03), (0.062, 0.034), (0.07, 0), (0.062, -0.03), (0.028, -0.024), (0, -0.006)]
        p.placa([(side * x, y) for x, y in asa], 0.022, 'ClothRed', olha((side * 0.25, 0, -1)), laco, 0.007, smooth=60, dome=0.008)
        p.placa([(side * x, y) for x, y in ((0.026, 0.006), (0.054, 0.014), (0.054, -0.011), (0.026, -0.005))], 0.006, 'CrabShell', olha((side * 0.25, 0, -1)), laco + (0, 0, -0.016), 0.002)
    p.bola(laco + (0, 0, -0.012), (0.017, 0.02, 0.015), 'CrabShell', None, 6, 10)
    return p


def anjo():
    p = Peca()
    asa = Peca()
    ossos = curva([(0.055, 1.2, -0.245), (0.1, 1.37, -0.29), (0.19, 1.53, -0.33), (0.305, 1.6, -0.345), (0.405, 1.55, -0.34), (0.45, 1.44, -0.33)], 25)

    def borda(t): return ossos[int(round(t * 24))]
    longas = [(1.0, (0.515, 1.21, -0.3), 0.13), (0.93, (0.5, 1.06, -0.305), 0.135), (0.84, (0.445, 0.93, -0.31), 0.14), (0.71, (0.355, 0.835, -0.31), 0.14), (0.55, (0.25, 0.785, -0.3), 0.135), (0.36, (0.14, 0.79, -0.285), 0.125)]
    for i, (t, ponta, w) in enumerate(longas): asa.pluma(borda(t) + (0, -0.03, 0.022 - i * 0.004), ponta, w, (0.12, 0.05, -1), 'Snow', 'BossReserved00', 0.026, 0.022, 0.014)
    medias = [(0.96, (0.47, 1.29, -0.35), 0.125), (0.84, (0.425, 1.165, -0.36), 0.13), (0.68, (0.34, 1.08, -0.365), 0.13), (0.5, (0.235, 1.035, -0.352), 0.125), (0.32, (0.14, 1.045, -0.33), 0.115)]
    for i, (t, ponta, w) in enumerate(medias): asa.pluma(borda(t) + (0, -0.015, -0.012 - i * 0.003), ponta, w, (0.12, 0.05, -1), 'White', 'SnowMid', 0.028, 0.014, 0.012, tinge=4)
    curtas = [(0.9, (0.41, 1.385, -0.392), 0.115), (0.74, (0.345, 1.305, -0.4), 0.12), (0.55, (0.25, 1.262, -0.392), 0.12), (0.36, (0.155, 1.23, -0.368), 0.11)]
    for i, (t, ponta, w) in enumerate(curtas): asa.pluma(borda(t) + (0, 0, -0.03), ponta, w, (0.12, 0.05, -1), 'White', None, 0.034, 0.008, 0.012)
    asa.cano(ossos[::3], [0.03, 0.036, 0.043, 0.049, 0.053, 0.053, 0.048, 0.04, 0.028], 'White', 8, 80, redondo=True)
    asa.bola(borda(0.06) + (0.012, -0.01, -0.012), (0.05, 0.06, 0.045), 'White', None, 6, 9)
    p.join(asa)
    p.espelha(asa)
    p.bloco((0, 1.19, -0.215), (0.19, 0.2, 0.09), 0.03, 'CharFur', None, 2)
    p.placa(estrela(0.088, 12, 0.7), 0.02, 'BrassDark', olha((0, 0, -1)), (0, 1.19, -0.325), 0.006, smooth=20)
    p.placa(oval(0.06, 0.06, 16), 0.032, 'Gold', olha((0, 0, -1)), (0, 1.19, -0.336), 0.009, smooth=60)
    p.placa(coracao(0.037, 18), 0.018, 'BlossomPink', olha((0, 0, -1)), (0, 1.193, -0.357), 0.006, smooth=70, dome=0.007)
    p.cano([(0, 1.19, -0.24), (0, 1.19, -0.32)], 0.04, 'BrassDark', 8)
    alcas(p, 'CharFur', 'Brass', 0.044, 0.014, 0.135, 1.25, -0.2, 1.13, None, 'Gold', raiz=0.07)
    return p


def morcego():
    p = Peca()
    asa = Peca()
    osso, pele, sombra, garra = 'ClothBlack', 'Velvet', 'BossReserved04', 'Bone'
    raiz, cotovelo, punho = np.array((0.045, 1.17, -0.225)), np.array((0.2, 1.4, -0.345)), np.array((0.385, 1.62, -0.385))
    dedos = [
        curva([punho, (0.53, 1.6, -0.4), (0.635, 1.47, -0.385), (0.655, 1.31, -0.355)], 9),
        curva([punho, (0.485, 1.5, -0.43), (0.545, 1.33, -0.435), (0.535, 1.1, -0.395)], 9),
        curva([punho, (0.41, 1.45, -0.44), (0.42, 1.22, -0.455), (0.365, 0.95, -0.415)], 9),
        curva([cotovelo, (0.225, 1.25, -0.4), (0.225, 1.08, -0.41), (0.185, 0.92, -0.37)], 9),
        curva([raiz, (0.06, 1.1, -0.265), (0.06, 1.02, -0.275), (0.05, 0.93, -0.255)], 9)]
    braco = curva([raiz, (0.11, 1.3, -0.3), cotovelo, (0.29, 1.5, -0.375), punho], 17)

    def pano(a, b, barra=0.24, fundo=0.045, colunas=5):
        rows = []
        for i in range(7):
            row = []
            for j in range(colunas + 1):
                u = j / colunas
                reach = 1 - barra * math.sin(math.pi * u) ** 0.8
                at = i / 6 * reach * 8
                k = min(7, int(at))
                pa = a[k] + (a[k + 1] - a[k]) * (at - k)
                pb = b[k] + (b[k + 1] - b[k]) * (at - k)
                spot = pa + (pb - pa) * u
                spot = spot + np.array((0, 0, 1)) * fundo * math.sin(math.pi * u) * min(1, i / 2)
                row.append(spot)
            rows.append(row)
        asa.sheet(rows, lambda s, t: sombra if s > 0.8 or (t < 0.12 and s > 0.05) else pele, 'corpo', 0.009, 60, 'BossReserved06')
    pano(dedos[1], dedos[0])
    pano(dedos[2], dedos[1])
    meio = [dedos[3][i] for i in range(9)]
    topo = np.concatenate([[braco[8]], meio[1:]])
    alto = np.concatenate([[punho], dedos[2][1:]])
    pano(np.array(topo), np.array(alto), barra=0.2)
    baixo = np.concatenate([[raiz], dedos[4][1:]])
    pano(baixo, np.array(topo), barra=0.2, colunas=4)
    asa.cano(braco[::2], np.interp(np.linspace(0, 1, 9), [0, 0.12, 0.36, 0.5, 0.64, 0.88, 1], [0.036, 0.034, 0.022, 0.031, 0.021, 0.023, 0.034]), osso, 6, 80, redondo=True)
    for i, dedo in enumerate(dedos[:4]):
        asa.cano(dedo, np.interp(np.linspace(0, 1, 9), [0, 0.25, 0.375, 0.5, 0.625, 0.75, 0.875, 1], [0.02, 0.013, 0.018, 0.0125, 0.0115, 0.0155, 0.0095, 0.005]), osso, 5, 80)
        fim, rumo = dedo[-1], unit(dedo[-1] - dedo[-2])
        asa.spike(fim - rumo * 0.012, fim + rumo * 0.045, 0.009, garra, 'corpo', 5, (0, 0, 0.004), 70, False, 2)
    asa.spike(punho + (-0.005, 0.015, 0), punho + (0.012, 0.115, -0.03), 0.021, garra, 'corpo', 6, (-0.016, 0, 0), 70, False, 3)
    asa.cano([punho + (-0.004, 0.008, 0), punho + (-0.002, 0.034, -0.004)], [0.027, 0.0235], 'MetalDark', 8)
    p.join(asa)
    p.espelha(asa)
    corte = [np.array(q) for q in ((0.445, 1.36, -0.462), (0.475, 1.25, -0.452))]
    p.placa([(-0.034, -0.04), (0.03, -0.046), (0.038, 0.032), (-0.028, 0.042)], 0.008, 'LichPurple', olha((0.1, 0.06, -1), (0.25, 1, 0)), (-0.478, 1.27, -0.446), 0.002)
    for a, b in (((-0.034, -0.04), (0.03, -0.046)), ((0.03, -0.046), (0.038, 0.032)), ((0.038, 0.032), (-0.028, 0.042)), ((-0.028, 0.042), (-0.034, -0.04))):
        quadro = olha((0.1, 0.06, -1), (0.25, 1, 0))
        p.pontos([np.array((-0.478, 1.27, -0.451)) + quadro @ np.array((*a, 0)), np.array((-0.478, 1.27, -0.451)) + quadro @ np.array((*b, 0))], (0.1, 0.06, -1), 'Bone', 4, 0.017, 0.005, 0.002, True)
    p.bloco((0, 1.13, -0.212), (0.13, 0.25, 0.08), 0.03, osso, None, 2)
    p.placa([(0, 0.115), (0.034, 0.05), (0.078, 0.066), (0.05, 0.0), (0.03, -0.05), (0, -0.115), (-0.03, -0.05), (-0.05, 0.0), (-0.078, 0.066), (-0.034, 0.05)], 0.022, 'MetalPlateDark', olha((0, 0, -1)), (0, 1.135, -0.262), 0.007, smooth=25)
    p.crystal((0, 1.085, -0.276), (0, 1.185, -0.276), 0.024, 'Red', 'corpo', 6, 0.5, 0.0, False, 'Blood')
    alcas(p, osso, None, 0.042, 0.014, 0.13, 1.25, -0.19, 1.13, None, 'MetalLight', raiz=0.05)
    return p


def casco():
    p = Peca()
    centro, raio = np.array((0, 1.1, -0.19)), np.array((0.272, 0.3, 0.225))

    def pele(u, v, lift=0.0):
        r = math.hypot(u, v)
        a = min(math.pi / 2, r * math.pi / 2)
        d = np.array((u / r, v / r)) if r > 1e-6 else np.zeros(2)
        n = np.array((d[0] * math.sin(a), d[1] * math.sin(a), -math.cos(a)))
        return centro + n * raio + unit(n / raio) * lift
    rows = []
    for r in (0.02, 0.25, 0.5, 0.72, 0.9, 1.0): rows.append([pele(math.sin(math.tau * s / 24) * r, math.cos(math.tau * s / 24) * r) for s in range(24)])
    rows.append([centro + np.array((math.sin(math.tau * s / 24) * raio[0] * 0.95, math.cos(math.tau * s / 24) * raio[1] * 0.95, 0.03)) for s in range(24)])
    p.grade(rows, 'Hay', smooth=80)

    def escudo(pontos, lift, tone, topo):
        pontos = np.asarray(pontos, float)
        meio = pontos.mean(axis=0)
        pontos = meio + (pontos - meio) * 0.93
        camadas = [[pele(*(meio + (q - meio) * size), up) for q in pontos] for size, up in ((1.0, -0.004), (0.96, lift * 0.75), (0.8, lift), (0.42, lift * 1.2))]
        count = len(pontos)
        points = [q for ring in camadas for q in ring] + [pele(*meio, lift * 1.25)]
        faces, tint = [], []
        for l in range(3):
            for s in range(count):
                n = (s + 1) % count
                a, b, c, d = l * count + s, l * count + n, (l + 1) * count + s, (l + 1) * count + n
                faces += [(a, b, d), (a, d, c)]
                tint += [tone if l < 2 else topo] * 2
        for s in range(count):
            faces.append((3 * count + s, 3 * count + (s + 1) % count, 4 * count))
            tint.append(topo)
        f = faces[-1]
        if np.cross(points[f[1]] - points[f[0]], points[f[2]] - points[f[0]]) @ (pele(*meio, 0.1) - pele(*meio, 0.0)) < 0: faces = [g[::-1] for g in faces]
        start = len(p.faces)
        p.raw(points, faces, 'White', 'corpo', 38)
        p.colors[start:] = np.array(tint, dtype=object)[:len(p.colors) - start]
    escuro, claro = ('PineDark', 'PineMid'), ('JungleGrassDark', 'JungleGrass')
    escudo([(-0.17, 0.17), (0.17, 0.17), (0.27, -0.03), (0.17, -0.23), (-0.17, -0.23), (-0.27, -0.03)], 0.026, *escuro)
    escudo([(-0.17, -0.23), (0.17, -0.23), (0.24, -0.43), (0.15, -0.62), (-0.15, -0.62), (-0.24, -0.43)], 0.024, *claro)
    escudo([(-0.15, -0.62), (0.15, -0.62), (0.18, -0.84), (0, -0.89), (-0.18, -0.84)], 0.02, *escuro)
    for side in (-1, 1):
        escudo([(side * x, y) for x, y in ((0.27, -0.03), (0.17, 0.17), (0.26, 0.36), (0.52, 0.36), (0.63, 0.1), (0.52, -0.06))], 0.024, *(claro if side < 0 else escuro))
        escudo([(side * x, y) for x, y in ((0.27, -0.03), (0.52, -0.06), (0.62, -0.24), (0.5, -0.46), (0.24, -0.43), (0.17, -0.23))], 0.024, *(escuro if side < 0 else claro))
        escudo([(side * x, y) for x, y in ((0.52, -0.06), (0.63, 0.1), (0.89, 0.08), (0.88, -0.17), (0.62, -0.24))], 0.018, *claro)
        escudo([(side * x, y) for x, y in ((0.62, -0.24), (0.88, -0.17), (0.79, -0.42), (0.64, -0.61), (0.5, -0.46))], 0.018, *escuro)
        escudo([(side * x, y) for x, y in ((0.24, -0.43), (0.5, -0.46), (0.64, -0.61), (0.42, -0.79), (0.18, -0.84), (0.15, -0.62))], 0.02, *claro)
        escudo([(side * x, y) for x, y in ((0.63, 0.1), (0.52, 0.36), (0.72, 0.52), (0.84, 0.33), (0.89, 0.08))], 0.018, *escuro)
    for i in range(16):
        a = math.tau * (i + 0.5) / 16
        m = np.array((math.sin(a) * raio[0], math.cos(a) * raio[1], 0.0)) * 1.02 + centro + (0, 0, -0.018)
        rumo = unit(np.array((math.sin(a) / raio[0], math.cos(a) / raio[1], 0)))
        p.bloco(m, (0.104, 0.052, 0.066), 0.022, 'DuneLight' if i % 2 else 'DuneShadow', np.stack([np.cross(rumo, (0, 0, 1)), rumo, np.array((0, 0, 1.0))], axis=1), 1, smooth=70)
    p.spike((0, 0.83, -0.22), (0.014, 0.725, -0.31), 0.038, 'PineMid', 'corpo', 7, (0, 0, -0.014), 80, False, 3)
    alto = 0.6
    mar = []
    for r, lift in ((0.46, -0.004), (0.445, 0.02), (0.36, 0.031), (0.285, 0.032), (0.27, 0.038), (0.23, 0.039), (0.21, 0.052), (0.13, 0.07), (0.05, 0.08)):
        onda = 0.07 if r > 0.22 else 0.04
        mar.append([pele(math.sin(math.tau * s / 22) * r * (1 + onda * math.sin(s * 1.43 + r * 9)) * 1.08, alto + math.cos(math.tau * s / 22) * r * 0.84 * (1 + onda * math.sin(s * 1.43 + r * 9)), lift) for s in range(22)])
    p.grade(mar, 'Sand', smooth=48, tones=['WaterDeep', 'WaterDeep', 'WaterShallow', 'White', 'White', 'SandWet', 'Sand', 'Sand'])
    raiz = pele(-0.02, alto + 0.02, 0.06)
    tronco = curva([raiz, raiz + (-0.026, 0.1, -0.022), raiz + (-0.006, 0.2, -0.045), raiz + (0.045, 0.285, -0.055)], 8)
    p.cano(tronco, [0.03, 0.025, 0.023, 0.0215, 0.0205, 0.0195, 0.019, 0.0195], 'WoodLight', 7, 60, tones=['WoodDark', 'WoodLight', 'WoodDark', 'WoodLight', 'WoodDark', 'WoodLight', 'WoodDark'])
    copa = tronco[-1] + (0, 0.008, 0)
    for i in range(7):
        a = math.tau * i / 7 + 0.35
        rumo = np.array((math.sin(a), 0, math.cos(a) * 0.72))
        fio = curva([copa, copa + rumo * 0.09 + (0, 0.055, 0), copa + rumo * 0.17 + (0, 0.02, 0), copa + rumo * 0.2 + (0, -0.066, 0)], 5)
        lado = unit(np.cross(rumo, (0, 1, 0)))
        folhas = [[q - lado * w + (0, -w * 0.55, 0), q + (0, 0.007, 0), q + lado * w + (0, -w * 0.55, 0), q + (0, -0.004, 0)] for q, w in zip(fio, (0.014, 0.04, 0.043, 0.03, 0.003))]
        p.grade(folhas, 'PalmLeaf' if i % 2 else 'LeafMid', smooth=30)
    for dx, dz in ((0.024, 0.012), (-0.02, 0.014), (0.002, -0.026)): p.bola(copa + (dx, -0.018, dz), 0.0195, 'CharLeatherDark', None, 5, 7)
    casca = pele(0.2, alto - 0.03, 0.05)
    p.bola(casca, (0.03, 0.02, 0.022), 'Red', None, 5, 8)
    for side in (-1, 1):
        p.bola(casca + (side * 0.04, 0.014, -0.01), (0.014, 0.017, 0.012), 'Red', None, 4, 6)
        p.cano([casca + (side * 0.011, 0.012, -0.012), casca + (side * 0.013, 0.036, -0.016)], 0.004, 'Red', 4)
        p.bola(casca + (side * 0.013, 0.04, -0.018), 0.009, 'EyeBlack', None, 4, 6)
    alcas(p, 'Leather', None, 0.046, 0.015, 0.135, 1.24, -0.19, 1.13, None, 'Brass')
    return p


def radio():
    p = Peca()
    corpo, escuro, claro, metal = 'ClothOlive', 'OliveDark', 'OliveLight', 'MetalDark'
    p.bloco((0, 1.12, -0.285), (0.35, 0.37, 0.175), 0.03, corpo, None, 2)
    for x in (-0.158, 0.158):
        for y in (1.288,): p.bloco((x, y, -0.355), (0.05, 0.05, 0.05), 0.016, escuro, None, 1)
    p.bloco((0, 1.235, -0.377), (0.29, 0.115, 0.026), 0.01, metal, None, 1)
    p.placa(oval(0.043, 0.043, 12), 0.02, 'MetalPlateDark', olha((0, 0, -1)), (0.088, 1.236, -0.393), 0.005, smooth=50)
    p.placa(oval(0.035, 0.035, 12), 0.012, 'LureGlow', olha((0, 0, -1)), (0.088, 1.236, -0.4), 0.003, smooth=50)
    for i in range(5):
        a = math.radians(-60 + i * 30)
        p.ficha(np.array((0.088, 1.226, -0.408)) + np.array((-math.sin(a) * 0.027, math.cos(a) * 0.027, 0)), (0.0035, 0.01, 0.004), 'Black', euler(0, 180, 0) @ euler(0, 0, -math.degrees(a)), 0.001)
    p.ficha((0.08, 1.24, -0.409), (0.0045, 0.04, 0.005), 'Red', euler(0, 180, 0) @ euler(0, 0, 28), 0.001)
    for x, y, r, tone in ((0.012, 1.258, 0.017, 'CharLace'), (0.012, 1.212, 0.017, 'CharLace'), (-0.036, 1.235, 0.026, 'MetalLight')):
        p.torno((x, y, -0.388), (0, 0, -1), ((r * 1.15, 0), (r * 1.15, 0.006), (r, 0.008), (r * 0.92, 0.026), (r * 0.7, 0.03)), tone, 8)
        p.ficha((x, y + r * 0.45, -0.419), (0.005, r * 0.8, 0.004), 'Black', euler(0, 180, 0), 0.001)
    for i in range(4): p.ficha((-0.1, 1.2 + i * 0.023, -0.392), (0.062, 0.012, 0.012), 'Black', euler(0, 180, 0), 0.003)
    p.bola((0.012, 1.283, -0.392), (0.009, 0.009, 0.01), 'Red', None, 5, 8)
    p.bloco((0, 1.055, -0.388), (0.315, 0.2, 0.05), 0.022, 'CharCanvas', None, 2, 0.006)
    p.bloco((0, 1.128, -0.402), (0.325, 0.08, 0.044), 0.018, 'KhakiDark', None, 1)
    for x in (-0.09, 0.09):
        p.faixa(curva([(x, 1.13, -0.425), (x, 1.08, -0.426), (x, 1.02, -0.424), (x, 0.978, -0.41)], 4), 0.028, 0.009, 'Leather', (0, 0, -1))
        p.aro((x, 1.068, -0.432), olha((0, 0, -1)), 0.02, 0.016, 0.0045, 'Brass', 8, 4, 4)
    p.pontos([(-0.148, 1.097, -0.424), (0.148, 1.097, -0.424)], (0, 0, -1), 'CharFur', 8, 0.015, 0.0045)
    p.placa(estrela(0.036, 5, 0.48), 0.007, 'CharTeeth', olha((0, 0, -1), (0.18, 1, 0)), (0, 1.032, -0.4185), 0.002)
    rolo = [(-0.215, 0.912, -0.3), (0.215, 0.912, -0.3)]
    p.cano(rolo, 0.062, 'ClothBrown', 12, 50)
    for side in (-1, 1):
        p.torno((side * 0.212, 0.912, -0.3), (side, 0, 0), ((0.056, 0), (0.055, 0.007), (0.04, 0.008), (0.038, 0.004), (0.024, 0.004), (0.022, 0.009), (0.009, 0.01)), 'WoodLight', 9, 40, ['WoodLight', 'WoodLight', 'ClothBrown', 'ClothBrown', 'WoodLight', 'WoodLight'])
        p.torno((side * 0.12 - 0.014, 0.912, -0.3), (1, 0, 0), ((0.066, 0), (0.069, 0.004), (0.066, 0.028)), 'Leather', 9)
        p.ficha((side * 0.12, 0.92, -0.37), (0.022, 0.028, 0.012), 'Brass', euler(0, 180, 0), 0.004)
    fone = Peca()
    fone.cano(curva([(0, 0.09, -0.012), (0, 0.045, 0.012), (0, -0.045, 0.012), (0, -0.09, -0.012)], 6), [(0.019, 0.015)] * 6, 'Black', 6, 70, redondo=True)
    for y in (0.088, -0.088):
        fone.torno((0, y, 0.006), (0, 0, -1), ((0.028, 0), (0.034, 0.008), (0.034, 0.026), (0.028, 0.034)), 'ClothBlack', 8)
        fone.torno((0, y, -0.026), (0, 0, -1), ((0.022, 0), (0.021, 0.006)), 'MetalLight', 8)
    fone.giro(olha((1, 0, 0.55)) @ euler(0, 180, 10), (0, 0, 0), (0.214, 1.135, -0.305))
    p.join(fone)
    p.bloco((0.187, 1.165, -0.3), (0.03, 0.03, 0.06), 0.008, metal, None, 1)
    fio = []
    for i in range(37):
        t = i / 36
        base = curva([(0.222, 1.035, -0.3), (0.235, 0.975, -0.33), (0.19, 0.985, -0.39), (0.165, 1.08, -0.4), (0.15, 1.18, -0.395)], 37)[i]
        a = t * math.tau * 7
        fio.append(base + np.array((math.cos(a) * 0.012, 0, math.sin(a) * 0.012)) * (1 if 0.05 < t < 0.95 else 0.3))
    p.cano(fio, 0.0046, 'Black', 3, 180)
    base = np.array((-0.125, 1.3, -0.3))
    p.torno(base, (0, 1, 0), ((0.026, 0), (0.026, 0.012), (0.018, 0.016), (0.018, 0.034), (0.013, 0.038), (0.012, 0.07), (0.009, 0.075)), metal, 7)
    antena = curva([base + (0, 0.07, 0), base + (-0.008, 0.3, -0.01), base + (-0.05, 0.56, -0.035), base + (-0.15, 0.78, -0.07)], 12)
    p.cano(antena, np.linspace(0.0095, 0.005, 12), 'MetalLight', 4, 180)
    p.bola(antena[-1], 0.016, 'Red', None, 5, 8)
    topo = antena[8]
    pano = []
    for i in range(7):
        t = i / 6
        meio = topo + np.array((-0.012 - 0.135 * t, -0.03 - 0.02 * t + math.sin(t * 5) * 0.012, math.sin(t * 6.5) * 0.016 - 0.02 * t))
        alto = 0.042 * (1 - t) + 0.001
        pano.append([meio + (0, alto, 0), meio + (0, 0, 0.002), meio - (0, alto, 0)])
    p.sheet(pano, 'JumpOrange', 'corpo', 0.007, 60)
    p.cano([antena[7] * 0.4 + antena[8] * 0.6, antena[8] * 0.6 + antena[9] * 0.4], 0.0115, 'CharLace', 7)
    p.cano(curva([(-0.05, 1.3, -0.3), (-0.045, 1.342, -0.3), (0.045, 1.342, -0.3), (0.05, 1.3, -0.3)], 6), 0.0105, 'Black', 5, 70)
    alcas(p, 'OliveDark', None, 0.05, 0.015, 0.138, 1.28, -0.2, 1.12, 'ClothOlive', 'MetalLight', 9)
    return p


def brinquedo():
    p = Peca()
    q = Peca()
    cor, faixa, doce, raio = 'JumpOrange', 'ClothBlue', 'ClothYellow', 0.078
    q.torno((0, -0.4, 0), (0, 1, 0), ((0.05, 0.02), (0.1, 0), (0.108, 0.012), (0.1, 0.05), (raio, 0.085), (raio, 0.2), (raio + 0.006, 0.205), (raio + 0.006, 0.235), (raio, 0.24), (raio, 0.53), (raio + 0.006, 0.535), (raio + 0.006, 0.565), (raio + 0.002, 0.57), (0.094, 0.6), (0.1, 0.612), (0.1, 0.655), (0.092, 0.667), (0.072, 0.66), (0.066, 0.62)), cor, 16, 40, ['Black', faixa, faixa, faixa, cor, 'White', 'White', 'White', cor, 'White', 'White', 'White', faixa, faixa, faixa, faixa, faixa, 'Black'])
    q.placa(estrela(0.05, 5, 0.5), 0.012, doce, euler(0, 180, 0), (0, 0.045, -raio), 0.004, smooth=25)
    for y in (-0.085, 0.09): q.placa(oval(0.013, 0.013, 8), 0.01, 'White', euler(0, 180, 0), (0, y, -raio), 0.003, smooth=60)
    foguete = [(0.05, 0.2), (0.062, 0.26), (0.066, 0.33), (0.064, 0.4), (0.055, 0.455), (0.056, 0.46), (0.044, 0.492), (0.026, 0.515), (0.013, 0.522), (0.012, 0.56)]
    q.torno((0, 0, 0), (0, 1, 0), foguete, 'White', 14, 50, ['White', 'White', 'White', 'White', 'Red', 'Red', 'Red', 'Red', 'CharLace'])
    q.torno((0, 0, 0), (0, 1, 0), ((0.012, 0.545), (0.02, 0.552), (0.03, 0.572), (0.054, 0.594), (0.068, 0.604), (0.066, 0.61), (0.046, 0.602), (0.01, 0.585)), 'Red', 14, 60, ['Red'] * 5 + ['CrabShell'] * 2)
    for side in (-1, 1):
        olho = np.array((side * 0.026, 0.375, -0.053))
        q.bola(olho, (0.022, 0.027, 0.017), 'EyeWhite', None, 6, 9)
        q.bola(olho + (side * -0.004, 0.004, -0.0125), (0.0105, 0.014, 0.0075), 'EyeBlack', None, 5, 7)
        q.bola((side * 0.047, 0.335, -0.045), (0.011, 0.0075, 0.006), 'CharBlush', euler(0, side * 45, 0), 4, 6)
    boca = [(-0.026, 0.336), (0.026, 0.336), (0.02, 0.318), (0.008, 0.308), (-0.008, 0.308), (-0.02, 0.318)]
    q.placa(boca, 0.012, 'CharMouth', np.diag([1.0, 1, -1]), (0, 0, -0.064), 0.003, smooth=30)
    q.placa([(-0.02, 0.335), (0.02, 0.335), (0.018, 0.328), (-0.018, 0.328)], 0.006, 'White', np.diag([1.0, 1, -1]), (0, 0, -0.07), 0.001, smooth=30)
    for i in range(4):
        r = euler(0, 45 + i * 90, 0)
        q.placa([(0.07, -0.33), (0.145, -0.4), (0.155, -0.455), (0.07, -0.425)], 0.02, doce, r, (0, 0, 0), 0.006, smooth=40)
    q.bloco((0, -0.12, -0.125), (0.042, 0.052, 0.12), 0.016, faixa, euler(-14, 0, 0), 2)
    q.bloco((0, -0.03, -0.1), (0.018, 0.022, 0.05), 0.007, 'Red', euler(10, 0, 0), 1)
    q.bloco((0, 0.18, -0.11), (0.042, 0.05, 0.085), 0.016, faixa, None, 2)
    q.aro((0.105, 0.115, 0), np.stack([np.array((1.0, 0, 0)), np.array((0, 0, 1.0)), np.array((0, -1.0, 0))], axis=1), 0.03, 0.03, 0.007, doce, 12, 5)
    q.bloco((0.079, 0.115, 0), (0.02, 0.05, 0.03), 0.006, doce, None, 1)
    for k, tone in enumerate(('LeafLight', 'BlossomPink')):
        x = -0.1 - k * 0.045
        y = -0.1 - k * 0.03
        q.cano([(x, y - 0.13, -0.03), (x, y + 0.1, -0.03)], 0.014, tone, 7, 70)
        q.torno((x, y + 0.09, -0.03), (0, 1, 0), ((0.008, 0), (0.012, 0.012), (0.034, 0.036), (0.032, 0.042), (0.006, 0.026)), 'Red', 10, 60)
        q.torno((x, y - 0.15, -0.03), (0, 1, 0), ((0.012, 0), (0.021, 0.006), (0.021, 0.026), (0.014, 0.034)), 'White', 8, 50)
    q.bloco((-0.105, -0.07, -0.02), (0.13, 0.03, 0.05), 0.01, faixa, None, 1)
    q.points = q.points * 1.12
    q.giro(euler(0, 0, -34), (0, 0, 0), (-0.03, 1.1, -0.325))
    p.join(q)
    p.bloco((0, 1.15, -0.215), (0.2, 0.2, 0.09), 0.03, 'ClothNavy', None, 2)
    etiqueta = np.array((-0.27, 0.93, -0.385))
    p.cano(curva([(-0.24, 0.905, -0.4), (-0.262, 0.935, -0.405), etiqueta + (0, -0.004, 0)], 5), 0.003, 'CharLace', 4)
    p.placa([(-0.036, -0.1), (0.036, -0.1), (0.036, -0.02), (0.014, 0.008), (-0.014, 0.008), (-0.036, -0.02)], 0.008, 'White', olha((-0.25, 0.1, -1), (0.12, 1, 0)), etiqueta, 0.002)
    p.placa(estrela(0.022, 8, 0.7) + (0, -0.055), 0.006, 'Red', olha((-0.25, 0.1, -1), (0.12, 1, 0)), etiqueta + (-0.0015, 0, -0.006), 0.002)
    alcas(p, 'ClothBlue', None, 0.048, 0.016, 0.135, 1.25, -0.2, 1.13, None, 'ClothYellow', raiz=0.07)
    return p


def espada():
    p = Peca()
    q = Peca()
    aco, escuro, brilho = 'BossReserved05', 'RoofSlateDark', 'Crystal'
    chapa = np.diag([1.0, 1, -1])
    fio = curva([(-0.15, -0.09), (-0.166, -0.28), (-0.185, -0.5), (-0.192, -0.72), (-0.165, -0.9), (-0.1, -1.02), (0.0, -1.1), (0.075, -1.12)], 13)
    dorso = np.array([(0.105, -1.0), (0.128, -0.9), (0.13, -0.81), (0.082, -0.79), (0.128, -0.735), (0.132, -0.52), (0.095, -0.47), (0.07, -0.485), (0.082, -0.435), (0.128, -0.4), (0.124, -0.2), (0.11, -0.03)])
    q.placa(np.concatenate([fio + (0.034, 0.012), dorso, [(-0.11, -0.03)]]), 0.05, aco, chapa, (0, 0, 0), 0.014, None, 'SteelGrayDark', 25)
    dentro = np.stack([fio[:, 0] + 0.056 + 0.02 * np.clip((-fio[:, 1] - 0.8) / 0.3, 0, 1), fio[:, 1] + 0.05 * np.clip((-fio[:, 1] - 0.7) / 0.35, 0, 1)], axis=1)
    faces, points = [], []
    for k in range(len(fio)):
        a, c = fio[k], dentro[k]
        points += [np.array((a[0], a[1], 0)), np.array((c[0], c[1], -0.029)), np.array((c[0], c[1], 0.029))]
    for k in range(len(fio) - 1):
        a, d = k * 3, k * 3 + 3
        faces += [(a, d, d + 1), (a, d + 1, a + 1), (a, a + 2, d + 2), (a, d + 2, d), (a + 1, d + 1, d + 2), (a + 1, d + 2, a + 2)]
    last = (len(fio) - 1) * 3
    q.solido(points, faces + [(0, 1, 2), (last, last + 2, last + 1)], 'SteelGrayLight', 25)
    veio = [(0.0, -0.1), (0.03, -0.2), (0.0, -0.27), (0.045, -0.37), (0.008, -0.46), (0.05, -0.56), (0.0, -0.66), (0.034, -0.78), (0.0, -0.93)]
    largo = [0.004, 0.02, 0.026, 0.024, 0.032, 0.026, 0.032, 0.022, 0.003]
    for face in (-1, 1):
        for grow, lift, tone in ((1.75, 0.0235, escuro), (1.0, 0.0285, brilho)):
            linha = [(x - w * grow, y) for (x, y), w in zip(veio, largo)] + [(x + w * grow, y - 0.018) for (x, y), w in list(zip(veio, largo))[::-1]]
            q.placa(linha, 0.012, tone, np.diag([1.0, 1, face]), (-0.012, 0, face * lift), 0.004, smooth=20)
    for x, y, a, size, wide in ((0.1, -0.46, -62, 0.17, 0.036), (0.095, -0.5, -95, 0.125, 0.03), (0.1, -0.42, -35, 0.12, 0.027), (0.085, -0.8, -80, 0.12, 0.028), (0.09, -0.77, -48, 0.085, 0.021)):
        for z in (-0.35, 0.12) if size > 0.15 else (-0.2,):
            d = unit(np.array((-math.sin(math.radians(a)), math.cos(math.radians(a)), z)))
            q.crystal(np.array((x, y, z * 0.05)) - d * 0.03, np.array((x, y, z * 0.05)) + d * size * (1 if z < 0 else 0.7), wide, brilho, 'corpo', 6, 0.62, 0.0, False, 'GlacierBlue')
    guarda = [(-0.03, -0.05), (0.03, -0.05), (0.11, -0.03), (0.19, 0.035), (0.235, 0.125), (0.178, 0.085), (0.11, 0.05), (0.04, 0.055), (-0.04, 0.055), (-0.11, 0.05), (-0.178, 0.085), (-0.235, 0.125), (-0.19, 0.035), (-0.11, -0.03)]
    q.placa(guarda, 0.084, 'BrassDark', chapa, (0, 0.0, 0), 0.018, None, 'Brass', 30)
    for face in (-1, 1):
        q.placa(oval(0.044, 0.044, 12), 0.02, 'Brass', np.diag([1.0, 1, face]), (0, 0.0, face * 0.043), 0.007, smooth=50)
        q.bola((0, 0.0, face * 0.052), (0.03, 0.03, 0.018), brilho, None, 4, 8, 25)
    q.cano([(0, 0.04, 0), (0, 0.34, 0)], (0.024, 0.026), 'CharLeatherDark', 7, 60)
    for i in range(5): q.torno((0, 0.06 + i * 0.053, 0), (0.0, 1, 0.22 * (1 if i % 2 else -1)), ((0.026, 0), (0.0315, 0.007), (0.0315, 0.032), (0.026, 0.039)), 'ClothRed' if i % 2 == 0 else 'Velvet', 8, 50)
    q.torno((0, 0.33, 0), (0, 1, 0), ((0.028, 0), (0.038, 0.008), (0.038, 0.024), (0.026, 0.032)), 'Brass', 9, 40)
    q.crystal((0, 0.35, 0), (0, 0.45, 0), 0.035, brilho, 'corpo', 6, 0.45, 0.0, False, 'GlacierBlue')
    for k, (fim, onda, tone) in enumerate((((0.2, 0.16, -0.06), 0.032, 'ClothRed'), ((0.27, 0.28, -0.02), -0.03, 'Velvet'))):
        fita, topo = [], np.array((0.01, 0.335, -0.028))
        for i in range(8):
            t = i / 7
            c = topo + (np.array(fim) - (0, 0.335, 0)) * t + np.array((0, math.sin(t * 6.3) * onda, math.sin(t * 5 + k) * 0.024))
            w = 0.019 + 0.013 * t
            fita.append([c + (0, w, 0), c + (0, -w, 0)])
        fita[-1][0] = fita[-1][0] + np.array((0.026, 0, 0))
        q.manto(fita, lambda i, j: True, 0.007, tone, tone)
    for i, (y, tilt) in enumerate(((-0.065, 0.02), (-0.105, -0.018), (-0.15, 0.014))):
        volta = [(-0.158, y - tilt, 0), (-0.13, y - tilt, -0.034), (0.112, y + tilt, -0.034), (0.128, y + tilt, 0), (0.112, y + tilt, 0.034), (-0.13, y - tilt, 0.034), (-0.158, y - tilt, 0)]
        q.faixa(volta, 0.05, 0.01, 'MummyCloth' if i % 2 == 0 else 'Bone', lambda v: v * np.array((0.6, 0, 1)) + (0.0001, 0, 0), 40)
    solta = curva([(0.1, -0.165, -0.036), (0.15, -0.2, -0.045), (0.165, -0.27, -0.035), (0.2, -0.33, -0.05)], 6)
    q.faixa(solta, lambda t: 0.042 - 0.01 * t, 0.007, 'MummyCloth', (0.2, 0.2, -1))
    q.faixa([(-0.186, -0.6, -0.012), (-0.13, -0.6, -0.043), (0.12, -0.6, -0.043), (0.142, -0.6, 0), (0.12, -0.6, 0.036)], 0.056, 0.014, 'CharLeatherDark', lambda v: v * np.array((0.6, 0, 1)), 40)
    q.aro((0.045, -0.6, -0.054), olha((0, 0, -1)), 0.03, 0.038, 0.0065, 'Brass', 8, 4, 4)
    q.giro(euler(0, 0, -29), (0, 0, 0), (0.205, 1.37, -0.325))
    p.join(q)
    p.bloco((0.03, 1.12, -0.215), (0.2, 0.34, 0.11), 0.03, 'CharLeatherDark', euler(0, 0, -29), 1)
    bandoleira(p, 1, 'CharLeatherDark', 0.056, 0.015, 'Leather', 'Brass', None, ((0.1, 1.27, -0.2), (0.215, 0.98, -0.175), (0.09, 1.02, -0.215)))
    return p


def katanas():
    p = Peca()

    def espada_(tone, claro, cabo, z):
        q = Peca()

        def arco(t): return np.array((0.045 * math.sin(math.pi * min(1, max(0, t))) , -0.76 * t, 0))
        bainha = [arco(t) for t in np.linspace(0.015, 1, 7)]
        q.cano(bainha, (0.032, 0.02), tone, 8, 60, tones=[tone, claro, tone, tone, tone, 'Brass'])
        q.cano([arco(1.0) + (0, 0.012, 0), arco(1.0) + (-0.003, -0.012, 0)], [(0.035, 0.023), (0.024, 0.016)], 'Brass', 8)
        q.torno((0, -0.004, 0), (0, 1, 0), ((0.036, -0.03), (0.036, 0)), 'Brass', 9, 40, flat=0.68)
        q.placa(oval(0.066, 0.055, 12, 2.6), 0.014, 'BrassDark', np.stack([np.array((1.0, 0, 0)), np.array((0, 0, 1.0)), np.array((0, -1.0, 0))], axis=1), (0, 0.012, 0), 0.004, None, 'Gold', 40)
        q.cano([(0, 0.02, 0), (-0.006, 0.15, 0), (-0.018, 0.285, 0)], (0.0275, 0.0195), 'CharFur', 8, 60)
        for i in range(4):
            y = 0.052 + i * 0.062
            x = -0.018 * (y / 0.285) ** 1.5
            for side in (-1, 1):
                for face in (-1, 1): q.cano([(x - 0.028, y - side * 0.03, face * 0.0125), (x, y, face * 0.0215), (x + 0.028, y + side * 0.03, face * 0.0125)], [(0.011, 0.0065)] * 3, cabo, 4, 60, (0, 0, 1), False, 3.0, spin=0.5)
        q.cano([(-0.017, 0.275, 0), (-0.02, 0.305, 0)], [(0.031, 0.0225), (0.026, 0.018)], 'Gold', 8)
        return q
    direita = espada_('ClothRed', 'CrabShell', 'ClothBlack', 0).giro(euler(0, 0, -36), (0, 0, 0), (0.235, 1.375, -0.29))
    esquerda = espada_('ClothNavy', 'ClothBlue', 'Velvet', 0)
    esquerda = Peca().espelha(esquerda).giro(euler(0, 0, 36), (0, 0, 0), (-0.235, 1.375, -0.345))
    p.join(direita)
    p.join(esquerda)
    p.bloco((0, 1.1, -0.215), (0.19, 0.24, 0.09), 0.03, 'ClothBlack', None, 2)
    meio = np.array((0, 1.085, -0.4))
    m = Peca()
    for side in (-1, 1):
        laco = curva([(0, 0.0, 0.0), (side * 0.07, 0.075, 0.004), (side * 0.135, 0.07, 0.006), (side * 0.13, 0.005, 0.006), (side * 0.06, -0.015, 0.004), (0, 0, 0)], 11)
        m.cano(laco, 0.0125, 'ClothOrange', 5, 80)
        ponta = curva([(side * 0.02, -0.03, 0.004), (side * 0.072, -0.12, 0.0), (side * 0.062, -0.205, 0.002)], 6)
        m.cano(ponta, 0.0115, 'ClothOrange', 5, 80)
        m.torno(ponta[-1] + (0, 0.012, 0), (0, -1, 0), ((0.013, 0), (0.018, 0.01), (0.013, 0.02), (0.027, 0.07), (0.02, 0.075)), 'ClothRed', 8, 40, ['Gold', 'Gold', 'ClothRed', 'ClothRed'])
    m.giro(np.eye(3), (0, 0, 0), meio + (0, 0.03, 0.012))
    p.join(m)
    clay = Clay(0.0078)
    clay.crisp = 0.04
    o = meio + (0, 0.01, -0.012)
    clay.tint = 'CharTeeth'
    clay.ball(o + (0, 0.012, 0), (0.09, 0.09, 0.046), k=0.02)
    clay.ball(o + (0, -0.062, -0.006), (0.064, 0.046, 0.042), k=0.035)
    clay.cone(o + (0.018, 0.042, -0.042), o + (0.068, 0.074, -0.03), 0.017, 0.012, k=0.012, both=True)
    clay.ball(o + (0.052, -0.022, -0.026), (0.026, 0.022, 0.02), k=0.02, both=True)
    clay.ball(o + (0, -0.008, -0.052), (0.016, 0.02, 0.017), k=0.014)
    clay.ball(o + (0.039, 0.019, -0.054), (0.022, 0.012, 0.022), k=0.004, rot=euler(0, 0, 20), both=True, cut=True)
    clay.ball(o + (0, -0.066, -0.062), (0.044, 0.016, 0.022), k=0.005, cut=True)
    clay.tint = None
    clay.paint('Black', inside(*pair(brush(o + (0.039, 0.018, -0.04), (0.0235, 0.0135, 0.02), euler(0, 0, 20))), brush(o + (0, -0.066, -0.05), (0.045, 0.0165, 0.018))))
    clay.paint('ClothRed', inside(*pair(stroke(o + (0.02, 0.046, -0.054), o + (0.072, 0.08, -0.032), 0.0125, 0.008), stroke(o + (0.062, -0.012, -0.04), o + (0.05, -0.052, -0.04), 0.009, 0.003)), brush(o + (0, 0.078, -0.04), (0.012, 0.026, 0.03))))
    p.massa(clay, 420, 'CharTeeth', True)
    for side in (-1, 1):
        p.spike(o + (side * 0.052, 0.072, -0.006), o + (side * 0.098, 0.185, -0.018), 0.023, 'ClothRed', 'corpo', 6, (side * 0.022, -0.006, 0), 70, False, 3)
        p.spike(o + (side * 0.029, -0.083, -0.036), o + (side * 0.033, -0.043, -0.062), 0.0105, 'Gold', 'corpo', 5, (0, 0, 0), 70, False, 2)
        p.bola(o + (side * 0.037, 0.016, -0.038), 0.0075, 'Fire', None, 4, 6)
    for i in range(4): p.ficha(o + ((i - 1.5) * 0.0135, -0.058, -0.043), (0.0115, 0.013, 0.01), 'White', euler(0, 180, 0), 0.002)
    alcas(p, 'ClothBlack', None, 0.044, 0.014, 0.13, 1.25, -0.19, 1.13, None, 'Gold', raiz=0.07)
    return p


def capa():
    p = Peca()
    colunas, linhas = 25, 8
    pontas = [0.02, 0.15, 0.03, 0.21, 0.08, 0.0, 0.17, 0.32, 0.1, 0.02, 0.14, 0.04, 0.2, 0.09, 0.0, 0.16, 0.26, 0.08, 0.01, 0.15, 0.34, 0.12, 0.0, 0.18, 0.05]

    def corpo(u, v, lift=0.0):
        def raw(u, v):
            y = 1.36 - v
            wide = 0.215 + 0.1 * min(1, v / 0.3) + 0.12 * max(0, v - 0.25)
            z = -0.2 - 0.05 * smooth_(0, 0.2, v) - 0.155 * smooth_(0.1, 0.46, v) - 0.045 * smooth_(0.5, 0.95, v)
            fold = smooth_(0.02, 0.8, v)
            wave = math.cos(u * math.pi * 3.5) * 0.036 * fold
            return np.array((u * wide + math.sin(u * math.pi * 3.5) * 0.012 * fold, y - 0.035 * u * u * (1 - min(1, v)), z + wave + 0.085 * u * u * (1 - 0.35 * fold)))
        q = raw(u, v)
        if not lift: return q
        n = unit(np.cross(raw(u + 0.01, v) - raw(u - 0.01, v), raw(u, v + 0.01) - raw(u, v - 0.01)))
        return q + (n if n[2] < 0 else -n) * lift

    def smooth_(a, b, x):
        t = min(1.0, max(0.0, (x - a) / (b - a)))
        return t * t * (3 - 2 * t)
    pano = []
    for i in range(linhas):
        fila = []
        for j in range(colunas):
            u = j / (colunas - 1) * 2 - 1
            fim = 0.9 - pontas[j] * 0.8 - 0.08 * u * u
            fila.append(corpo(u, fim * (i / (linhas - 1)) ** 0.92))
        pano.append(fila)
    buraco = {(5, 4), (4, 18)}
    p.manto(pano, lambda i, j: (i, j) not in buraco, 0.012, lambda i, j: 'ClothBlack' if i >= linhas - 2 else 'RoofSlateDark', lambda i, j: 'Velvet' if i < linhas - 2 else 'BossReserved04')
    for k in range(3):
        a, b = (-0.42 + k * 0.27, 0.3 + k * 0.035), (0.0 + k * 0.27, 0.62 + k * 0.035)
        fora, dentro = [], []
        for size, lift, lista in ((1.0, 0.0085, fora), (0.62, 0.014, dentro)):
            for i in range(7):
                t = i / 6
                c = (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t)
                w = math.sin(math.pi * (0.03 + 0.94 * t)) * 0.052 * size
                lista.append([corpo(c[0] + w * 0.75 * s, c[1] - w * 0.42 * s, h) for s, h in ((-1, lift - 0.006), (-0.72, lift), (0.72, lift), (1, lift - 0.006))])
        for lista, tone in ((fora, 'Black'), (dentro, 'Blood')): p.grade([[*r, r[-1] * 0.5 + r[0] * 0.5 + (0, 0, 0.012)] for r in lista], tone, True, True, 40)
    remendo = [corpo(u, v, 0.0095) for u, v in ((0.42, 0.24), (0.62, 0.25), (0.6, 0.37), (0.41, 0.36))]
    meio = sum(remendo) / 4
    n = unit(np.cross(remendo[1] - remendo[0], remendo[3] - remendo[0]))
    n = n if n[2] < 0 else -n
    p.solido([q + n * 0.004 for q in remendo] + [q - n * 0.012 for q in remendo], [(0, 1, 2), (0, 2, 3), (4, 6, 5), (4, 7, 6)] + [f for i in range(4) for f in ((i, i + 4, (i + 1) % 4 + 4), (i, (i + 1) % 4 + 4, (i + 1) % 4))], 'BossReserved06', 20)
    for i in range(4): p.pontos([remendo[i] + n * 0.004, remendo[(i + 1) % 4] + n * 0.004], n, 'Bone', 4, 0.017, 0.0048, 0.002, True)
    gola = curva([(-0.115, 1.285, 0.19), (-0.19, 1.35, 0.1), (-0.215, 1.365, -0.02), (-0.18, 1.362, -0.13), (-0.09, 1.352, -0.2), (0, 1.35, -0.215), (0.09, 1.352, -0.2), (0.18, 1.362, -0.13), (0.215, 1.365, -0.02), (0.19, 1.35, 0.1), (0.115, 1.285, 0.19)], 21)
    p.cano(gola[::2], [0.03] + [0.042] * 9 + [0.03], 'WolfDark', 6, 80, redondo=True)
    centro = np.array((0, 1.28, -0.01))
    sorte = np.random.default_rng(11)
    for camada, (count, tone, size, grosso, up) in enumerate(((17, 'WolfDark', 0.15, 0.05, -1.1), (15, 'WolfGray', 0.122, 0.047, -0.5), (13, 'SteelGrayLight', 0.092, 0.039, 0.0))):
        for i in range(count):
            t = (i + 0.5 * (camada % 2) + 0.3) / count
            at = min(19.99, t * 20)
            k = int(at)
            spot = gola[k] + (gola[k + 1] - gola[k]) * (at - k)
            fora = unit((spot - centro) * np.array((1, 0, 1)))
            rumo = unit(fora + np.array((0, up + sorte.uniform(-0.1, 0.1), 0)) + unit(gola[k + 1] - gola[k]) * sorte.uniform(-0.3, 0.3))
            comprimento = size * sorte.uniform(0.88, 1.14) * (0.78 if spot[2] > 0.1 else 1.0)
            base = spot - rumo * 0.004 + (0, 0.008 * camada, 0)
            p.cano([base, base + rumo * comprimento * 0.5 + (0, 0.014, 0), base + rumo * comprimento + (0, -0.012, 0)], [(grosso, grosso * 0.55), (grosso * 0.78, grosso * 0.42), (0.004, 0.003)], tone, 5, 80, np.cross(rumo, unit(gola[k + 1] - gola[k])))
    for side in (-1, 1):
        p.torno((side * 0.108, 1.285, 0.2), (side * 0.25, 0.1, 1), ((0.034, 0), (0.036, 0.008), (0.026, 0.018), (0.012, 0.022)), 'Brass', 10, 45, ['BrassDark', 'Brass', 'Red'])
    corrente(p, curva([(-0.09, 1.272, 0.215), (-0.045, 1.235, 0.226), (0, 1.222, 0.23), (0.045, 1.235, 0.226), (0.09, 1.272, 0.215)], 30), 6, 0.0205, 0.005, 'Brass', (0, 0, 1))
    return p


def violao():
    p = Peca()
    q = Peca()
    perfil = curva([(0, -0.235), (0.1, -0.225), (0.168, -0.165), (0.182, -0.09), (0.152, -0.015), (0.112, 0.045), (0.112, 0.085), (0.137, 0.14), (0.13, 0.195), (0.08, 0.232), (0, 0.238)], 15)
    contorno = np.concatenate([perfil, (perfil * np.array((-1, 1)))[1:-1][::-1]])
    frente = np.diag([1.0, 1, -1])
    q.placa(contorno, 0.094, 'TimberRedDark', frente, (0, 0, 0), 0.01, 'Leather', 'TimberRedDark', 50)
    q.placa(recuo(contorno, 0.002), 0.014, 'CharFur', frente, (0, 0, -0.045), 0.004, None, 'CharFur', 50)
    q.placa(recuo(contorno, 0.013), 0.012, 'WoodLight', frente, (0, 0, -0.049), 0.003, None, 'WoodDark', 50)
    q.placa(recuo(contorno, 0.036), 0.012, 'FilterBand', frente, (0, 0, -0.0515), 0.003, None, 'WoodLight', 50)
    boca = np.array((0, 0.045, -0.059))
    for r, tone, z in ((0.062, 'CharFur', 0), (0.056, 'LabTeal', -0.002), (0.05, 'CharFur', -0.004), (0.045, 'Black', -0.006)): q.placa(oval(r, r, 12), 0.006, tone, frente, boca + (0, 0, z), 0.001, smooth=60)
    q.bloco((0, -0.125, -0.063), (0.115, 0.026, 0.016), 0.006, 'CharLeatherDark', None, 1)
    q.bloco((0, -0.121, -0.072), (0.085, 0.006, 0.008), 0.002, 'CharTeeth', None, 1)
    q.bloco((0, 0.405, -0.052), (0.052, 0.38, 0.03), 0.01, 'WoodDark', None, 1)
    q.bloco((0, 0.36, -0.068), (0.048, 0.47, 0.012), 0.004, 'CharLeatherDark', None, 1)
    for i in range(7): q.cano([(-0.0235, 0.565 - i * 0.052 + i * i * 0.0011, -0.0745), (0.0235, 0.565 - i * 0.052 + i * i * 0.0011, -0.0745)], 0.003, 'Brass', 4)
    for i in (2, 4, 6): q.placa(oval(0.0065, 0.0065, 8), 0.005, 'CharTeeth', frente, (0, 0.59 - i * 0.049 + i * i * 0.0011, -0.0745), 0.001)
    mao = [(-0.026, 0.0), (0.026, 0.0), (0.047, 0.045), (0.043, 0.155), (0.018, 0.168), (0, 0.155), (-0.018, 0.168), (-0.043, 0.155), (-0.047, 0.045)]
    q.placa(mao, 0.026, 'WoodDark', frente @ euler(8, 0, 0), (0, 0.592, -0.052), 0.005, None, 'Leather', 40)
    q.bloco((0, 0.598, -0.073), (0.05, 0.009, 0.014), 0.003, 'CharTeeth', None, 1)
    for side in (-1, 1):
        for i in range(3):
            y = 0.64 + i * 0.04
            q.cano([(side * 0.04, y, -0.056), (side * 0.064, y, -0.056)], 0.004, 'Brass', 5)
            q.bola((side * 0.073, y, -0.056), (0.0125, 0.015, 0.0085), 'CharFur', None, 4, 6)
            q.torno((side * 0.026, y, -0.064), (0, 0, -1), ((0.0075, 0), (0.0075, 0.012), (0.004, 0.014)), 'Brass', 6)
    for i in range(5):
        x = (i - 2) * 0.0085
        q.cano([(x * 1.35, -0.12, -0.0765), (x, 0.6, -0.081)], 0.002, 'CharTeeth', 3, 180, caps=False)
    solta = curva([(0.026, 0.645, -0.078), (0.06, 0.72, -0.1), (0.12, 0.7, -0.09), (0.105, 0.64, -0.1), (0.07, 0.655, -0.115), (0.085, 0.69, -0.12)], 15)
    q.cano(solta[::2], 0.0026, 'CharTeeth', 3, 180)
    flor = np.array((-0.078, 0.112, -0.07))
    for i in range(5):
        a = math.tau * i / 5
        d = np.array((math.sin(a), math.cos(a), 0))
        q.pluma(flor + (0, 0, 0.002), flor + d * 0.05 + (0, 0, -0.012), 0.046, (0, 0, -1), 'CactusFlower' if i % 2 else 'BlossomPink', None, 0.012, 0, 0.004, ((0, 0.3), (0.45, 0.9), (0.8, 0.95), (1, 0.5)))
    q.bola(flor + (0, 0, -0.012), (0.012, 0.012, 0.01), 'BlossomPinkDark', None, 4, 7)
    q.cano([flor + (0, 0, -0.014), flor + (0.008, 0.01, -0.042)], 0.0032, 'BlossomYellow', 5)
    q.bola(flor + (0.009, 0.011, -0.044), 0.0065, 'BlossomYellow', None, 4, 6)
    for d, tone in (((-0.03, -0.045), 'JungleLeafLight'), ((-0.055, -0.012), 'JungleGrassDark')): q.pluma(flor + (0, 0, 0.004), flor + (*d, 0.0), 0.032, (0, 0, -1), tone, None, 0.01, plan=((0, 0.4), (0.4, 1), (0.8, 0.6), (1, 0.1)))
    sol = np.array((0.105, -0.135, -0.0585))
    q.placa(estrela(0.042, 9, 0.68), 0.006, 'ClothOrange', frente, sol, 0.0015)
    q.placa(oval(0.025, 0.025, 14), 0.008, 'ClothYellow', frente, sol + (0, 0, -0.001), 0.002)
    q.placa(coracao(0.03, 16), 0.006, 'ClothRed', frente @ euler(0, 0, 18), (-0.108, -0.14, -0.0585), 0.0015)
    q.placa([(-0.034, -0.02), (0.034, -0.02), (0.034, 0.02), (-0.034, 0.02)], 0.006, 'LabTeal', frente @ euler(0, 0, -14), (-0.075, -0.185, -0.0585), 0.0015)
    q.placa([(-0.02, -0.006), (0.0, 0.01), (0.012, 0.0), (0.024, 0.008), (0.024, -0.011), (-0.02, -0.011)], 0.006, 'CharTeeth', frente @ euler(0, 0, -14), (-0.075, -0.185, -0.0605), 0.0015)
    q.points = q.points * 1.1
    q.giro(euler(0, 0, 33), (0, 0, 0), (0.05, 1.05, -0.29))
    p.join(q)
    caminho = bandoleira(p, -1, 'ClothNavy', 0.058, 0.013, 'ClothRed', None, ['ClothYellow', 'LabTeal', 'ClothRed', 'LabTeal'], ((0.07, 1.2, -0.25), (0.17, 0.92, -0.25)), 20)
    return p


pecas = [ursinho, anjo, morcego, casco, radio, brinquedo, espada, katanas, capa, violao]
if __name__ == '__main__': roda(pecas, boneco.torso, 'costas', 'costas,tres,lado,quina')
