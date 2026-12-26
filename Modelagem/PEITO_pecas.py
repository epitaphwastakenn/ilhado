from PEITO_kit import *


def laco():
    p, q = Peca(), Peca()

    def asa(side, t, a, grow=1.0, depth=1.0, flare=0.03):
        h = np.interp(t, [0, 0.12, 0.45, 0.8, 1], [0.026, 0.04, 0.086, 0.103, 0.097]) * grow
        d = np.interp(t, [0, 0.2, 0.55, 0.85, 1], [0.02, 0.03, 0.043, 0.036, 0.026]) * depth
        c, s = math.cos(a), math.sin(a)
        k = (abs(c) ** 2.4 + abs(s) ** 2.4) ** (-1 / 2.4)
        prega = 1 + 0.16 * math.cos(a * 6) * (1 - t) ** 1.5
        y, z = s * k * h, c * k * d * prega
        x = 0.018 + 0.178 * t * (0.96 + 0.04 * grow) + flare * (abs(y) / 0.1) ** 1.6 * t ** 2
        z += (tela(x, 1.235) - tela(0, 1.235)) * 0.75
        return np.array((side * x, y - 0.004 * t, z))
    for side in (-1, 1):
        rings, tones, sides = [], [], 18
        for t in (0, 0.12, 0.28, 0.46, 0.64, 0.82, 0.95, 1.0): rings.append([asa(side, t, math.tau * s / sides) for s in range(sides)])
        meio = np.mean(rings[-1], axis=0)
        rings.append([meio + (v - meio) * np.array((1, 0.86, 0.62)) - (side * 0.002, 0, 0) for v in rings[-1]])
        rings.append([meio + (v - meio) * np.array((1, 0.7, 0.4)) - (side * 0.06, 0, 0) for v in rings[-3]])
        q.grade(rings, 'ClothRed', True, True, 60, ['ClothRed'] * 6 + ['ClothYellow', 'ClothYellow', 'Blood'])
        for t, a in ((0.3, 1.0), (0.36, -0.35), (0.6, 0.55), (0.62, -0.95), (0.86, 1.02), (0.87, 0.0), (0.88, -1.0)):
            a = math.atan2(math.sin(a), max(0.12, math.cos(a)))
            spot, e = asa(side, t, a), 0.02
            n = unit(np.cross(asa(side, t + e, a) - asa(side, t - e, a), asa(side, t, a + e) - asa(side, t, a - e)))
            n = n if n[2] > 0 else -n
            r = 0.0135 + 0.005 * t
            q.placa(oval(r, r, 10), 0.008, 'ClothYellow', olha(n), spot - n * 0.001, 0.002, smooth=60, dome=0.002)
        for a in (0.98, 0.52, 0.08, -0.36, -0.82, -1.12):
            base, ponta = np.array((side * 0.03, a * 0.02, -0.024)), np.array((side * (0.226 + 0.012 * abs(a)), a * 0.118, -0.05))
            q.pluma(base, ponta, 0.066, (0, 0, 1), 'LabTeal', None, 0.012, 0, 0.012, ((0, 0.4), (0.7, 0.8), (0.92, 0.86), (1.0, 0.42)))
        for a, fim in ((0.62, 0.42), (0.06, 0.34), (-0.52, 0.46)):
            prega = [asa(side, u, a) for u in np.linspace(0.1, fim, 5)]
            q.cano([v + (0, 0, 0.0005) for v in prega], [0.005, 0.0055, 0.0045, 0.003, 0.0006], 'Blood', 4, 60)
    q.bloco((0, 0, 0.01), (0.066, 0.09, 0.078), 0.024, 'ClothRed', None, 2, 0.008)
    for x in (-0.013, 0.013): q.cano([(x * 1.1, 0.044, 0.03), (x * 0.7, 0.024, 0.056), (x * 0.5, 0, 0.0595), (x * 0.7, -0.024, 0.056), (x * 1.1, -0.044, 0.03)], [0.002, 0.0042, 0.005, 0.0042, 0.002], 'Blood', 4, 60)
    p.join(posto(q, euler(-4, 0, 7), (0, 1.232, tela(0, 1.235) + 0.052)))
    p.faixa(volta(0.05, 1.262, 0.02, 25), 0.026, 0.01, 'ClothRed', fora, edge='ClothYellow')
    return p


def medalhas():
    p = Peca()

    def prende(q, x, y, lift, spin=0.0): p.join(posto(q, olha(normal(x, y) * (1, 0.3, 1)) @ euler(0, 0, spin), pele(x, y, lift)))

    def roseta(q, r, pregas, tone, z, furo=0.4):
        rows = []
        for size, fundo, onda in ((furo, -0.005, 0), (0.97, -0.007, 0), (1.0, 0.0, 0.0045), (furo, 0.004, 0.002)):
            rows.append([(math.sin(math.pi * k / pregas) * r * size * (1 - 0.035 * (k % 2) * (size > 0.5)), math.cos(math.pi * k / pregas) * r * size * (1 - 0.035 * (k % 2) * (size > 0.5)), z + fundo + onda * (1 if k % 2 else -1)) for k in range(pregas * 2)])
        q.grade(rows, tone, True, True, 20)
    barras = [('ClothRed', 'ClothYellow'), ('ClothNavy', 'White'), ('ClothGreen', 'ClothOrange'), ('LichPurple', 'Gold'), ('ClothBlue', 'ClothRed'), ('ClothYellow', 'ClothBlack')]
    for i, (a, b) in enumerate(barras):
        q = Peca()
        q.ficha((0, 0, 0), (0.05, 0.0235, 0.013), a, None, 0.002)
        q.ficha((0, 0, 0.002), (0.019, 0.0237, 0.0135), b, None, 0.001)
        prende(q, -0.047 - (i % 3) * 0.052, 1.329 - (i // 3) * 0.026, 0.02)
    for i, (a, b, forma) in enumerate((('ClothRed', 'White', 'estrela'), ('ClothBlue', 'ClothYellow', 'palma'), ('LichPurple', 'BlossomPink', 'coracao'))):
        q, tall, w = Peca(), 0.046, 0.05
        for x, wide, tone in ((-w * 0.34, w * 0.33, a), (0, w * 0.36, b), (w * 0.34, w * 0.33, a)): q.ficha((x, -tall / 2, 0), (wide, tall, 0.008), tone, None, 0.001)
        q.bloco((0, 0.002, 0.001), (w * 1.12, 0.013, 0.015), 0.004, 'Brass', None, 1)
        q.placa([(-w * 0.5, -tall + 0.001), (0, -tall - 0.016), (w * 0.5, -tall + 0.001)], 0.0075, b, None, (0, 0, 0), 0.001)
        o = np.array((0, -tall - 0.043, 0.006))
        if forma == 'estrela':
            q.placa(estrela(0.043, 5, 0.5), 0.014, 'Gold', None, o, 0.003, smooth=20, dome=0.007)
            disco(q, o + (0, 0, 0.011), np.eye(3), 0.012, 0.007, 'Red', 8)
        if forma == 'palma':
            disco(q, o, np.eye(3), 0.037, 0.014, 'Gold', 12)
            disco(q, o + (0, 0, 0.004), np.eye(3), 0.029, 0.011, 'WaterShallow', 12)
            q.cano([o + (0.006, -0.024, 0.011), o + (0, -0.002, 0.011), o + (-0.003, 0.008, 0.011)], 0.0042, 'WoodDark', 4)
            for dx, dy in ((-0.021, 0.0), (-0.017, 0.017), (0.005, 0.022), (0.016, 0.009)): q.cano([o + (-0.003, 0.008, 0.012), o + (dx, dy, 0.011)], [0.0062, 0.0022], 'LeafMid', 4)
        if forma == 'coracao': q.placa(coracao(0.041, 16), 0.015, 'Gold', None, o, 0.003, smooth=60), q.placa(coracao(0.029, 14), 0.014, 'BlossomPinkDark', None, o + (0, 0, 0.004), 0.003, smooth=60, dome=0.005)
        prende(q, -0.026 - i * 0.067, 1.278 - (i % 2) * 0.012, 0.028 + (i % 2) * 0.008, (-3, 2, 5)[i])
    r = Peca()
    for side, tall in ((-1, 0.102), (1, 0.088)):
        r.placa([(-0.024, 0), (0.024, 0), (0.03, -tall), (0, -tall + 0.022), (-0.03, -tall)], 0.008, 'ClothRed', euler(0, 0, side * 20), (side * 0.02, -0.04, -0.008), 0.0015)
        r.placa([(-0.007, 0), (0.007, 0), (0.008, -tall + 0.014), (-0.008, -tall + 0.014)], 0.004, 'ClothYellow', euler(0, 0, side * 20), (side * 0.02, -0.04, -0.003), 0.001)
    roseta(r, 0.082, 16, 'TimberRed', 0.0)
    roseta(r, 0.068, 13, 'ClothRed', 0.009)
    disco(r, (0, 0, 0.013), np.eye(3), 0.05, 0.016, 'Gold', 12)
    disco(r, (0, 0, 0.017), np.eye(3), 0.042, 0.013, 'CharFur', 12)
    r.placa(estrela(0.038, 5, 0.52), 0.011, 'Gold', None, (0, -0.001, 0.025), 0.003, smooth=20, dome=0.007)
    prende(r, -0.03, 1.108, 0.036, 5)
    ordem = Peca()
    ordem.placa(estrela(0.062, 8, 0.62), 0.014, 'SteelGrayLight', None, (0, 0, 0), 0.004, smooth=15, dome=0.006)
    ordem.placa(estrela(0.045, 8, 0.6), 0.012, 'White', euler(0, 0, 22.5), (0, 0, 0.007), 0.003, smooth=15, dome=0.004)
    disco(ordem, (0, 0, 0.013), np.eye(3), 0.026, 0.014, 'Gold', 12)
    disco(ordem, (0, 0, 0.016), np.eye(3), 0.02, 0.013, 'ClothNavy', 12)
    ordem.bola((0, -0.002, 0.024), (0.0095, 0.0065, 0.005), 'CrabRed', None, 4, 8)
    for s in (-1, 1): ordem.bola((s * 0.0115, 0.0065, 0.024), (0.0045, 0.0055, 0.004), 'CrabRed', None, 3, 6)
    prende(ordem, 0.122, 1.135, 0.036, -6)
    for path in (curva([(0.168, 1.352, 0.108), pele(0.152, 1.265, 0.034), pele(0.1, 1.198, 0.034), pele(0.045, 1.235, 0.03), pele(0.026, 1.31, 0.024)], 20), curva([(0.176, 1.352, 0.094), pele(0.178, 1.235, 0.03), pele(0.115, 1.155, 0.046), pele(0.035, 1.19, 0.03), pele(0.016, 1.312, 0.022)], 20)): p.cano(path, 0.0092, 'Gold', 5, 70, tones=['Gold', 'Brass'] * 12)
    for dx, tall in ((0.006, 0.07), (0.034, 0.05)):
        topo, fim = pele(0.012 + dx, 1.3, 0.034), pele(0.012 + dx * 1.3, 1.3 - tall, 0.04)
        p.cano([topo, fim], 0.0065, 'Brass', 5)
        p.torno(fim, (0, -1, 0), ((0.0075, 0), (0.012, 0.007), (0.01, 0.03), (0.003, 0.04)), 'Gold', 7)
    p.bloco((0.17, 1.359, 0.082), (0.068, 0.018, 0.08), 0.007, 'Gold', euler(28, 0, -14), 1)
    disco(p, pele(0.022, 1.314, 0.028), quadro(0.022, 1.314), 0.021, 0.014, 'Gold', 10, dome=0.005)
    return p


def havaiano():
    p = Peca()

    def flor(center, out, size, a, miolo, spin, petals=5, fundo=None):
        frame = olha(out) @ euler(0, 0, spin)
        for k in range(petals):
            d = frame @ np.array((math.sin(math.tau * k / petals), math.cos(math.tau * k / petals), 0))
            p.pluma(center + d * size * 0.08 - frame[:, 2] * 0.002, center + d * size + frame[:, 2] * size * 0.12, size * 1.05, frame[:, 2], a, None, 0.016, 0, 0.007, ((0, 0.34), (0.68, 1.0), (1, 0.42)))
        p.bola(center + frame[:, 2] * 0.008, (size * 0.22, size * 0.22, size * 0.16), miolo, frame, 3, 6)
    lado = [(0.078, 1.12, tela(0.078, 1.12) + 0.034), (0.128, 1.2, tela(0.128, 1.2) + 0.04), (0.15, 1.285, tela(0.15, 1.285) + 0.034), (0.166, 1.356, 0.092), (0.178, 1.392, 0.0), (0.15, 1.386, -0.09), (0.08, 1.368, -0.155)]
    path = curva([(0, 1.09, tela(0, 1.09) + 0.03)] + lado + [(0, 1.358, -0.172)] + [(-a, b, c) for a, b, c in lado[::-1]] + [(0, 1.09, tela(0, 1.09) + 0.03)], 21)
    cores = [('BlossomPink', 'ClothYellow'), ('ClothYellow', 'ClothOrange'), ('White', 'ClothYellow'), ('ClothOrange', 'CharFur')]
    p.cano(path[::2], 0.011, 'LeafDark', 4, 70, caps=False)
    for i in range(1, 20):
        spot = path[i]
        out = fora(spot) + np.array((0, 0.5 if spot[1] > 1.34 else 0.05, 0))
        atras = spot[2] < 0.02
        size = 0.043 if atras else 0.05
        flor(spot + unit(out) * 0.006, out, size, *cores[i % 4], i * 31, 4 if spot[2] < -0.05 else 5)
        way = unit(path[min(20, i + 1)] - path[i - 1])
        side = np.cross(unit(out), way)
        if not atras:
            for s in ((-1, 1) if i % 2 else (1,)): p.pluma(spot, spot + side * s * 0.056 + way * 0.026, 0.036, out, 'JungleLeafLight' if s > 0 else 'LeafMid', None, 0.008, plan=((0, 0.4), (0.45, 1), (1, 0.08)))
    centro, out = np.array((0, 1.083, tela(0, 1.09) + 0.048)), np.array((0, 0.12, 1.0))
    flor(centro, out, 0.076, 'ClothRed', 'Blood', 0)
    frame = olha(out)
    haste = curva([centro + (0, 0, 0.008), centro + (0.012, 0.016, 0.03), centro + (0.03, 0.02, 0.046)], 5)
    p.cano(haste, [0.006, 0.005, 0.0045, 0.004, 0.0035], 'BlossomYellow', 5)
    for k in range(5): p.bola(haste[2 + k % 3] + np.array((math.cos(k * 2.5), math.sin(k * 2.5), 0.2)) * 0.008, 0.0045, 'ClothYellow', None, 3, 5)
    for s in (-1, 1): p.pluma(centro - (0, 0, 0.014), centro + (s * 0.1, -0.03, -0.022), 0.056, (0, 0, 1), 'JungleGrassDark', None, 0.01, 0, 0.01, ((0, 0.4), (0.45, 1), (1, 0.08)))
    return p


def abacaxi():
    p, q = Peca(), Peca()
    corpo = lambda a, v, lift=0.0: np.array((math.sin(a) * (0.062 + lift) * math.cos(v) ** 0.75, math.sin(v) * (0.08 + lift), math.cos(a) * (0.043 + lift) * math.cos(v) ** 0.75))
    q.bola((0, 0, 0), (0.062, 0.08, 0.043), 'BrassDark', None, 8, 14)
    for row in range(-3, 4):
        v = row * 0.37
        for k in range(12):
            a = math.tau * (k + 0.5 * (row % 2)) / 12
            if math.cos(a) < -0.3: continue
            if abs(row) == 3 and k % 2: continue
            du, dv = math.tau / 24 * 0.9, 0.34
            pts = [corpo(a + x * du, max(-1.45, min(1.45, v + y * dv)), 0.0015) for x, y in ((0, -1), (1, 0), (0, 1), (-1, 0))] + [corpo(a, v, 0.0105)]
            q.raw(pts, [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)] if np.cross(pts[1] - pts[0], pts[4] - pts[0]) @ corpo(a, v) > 0 else [(1, 0, 4), (2, 1, 4), (3, 2, 4), (0, 3, 4)], 'Gold' if (row + k) % 3 else 'Coin', 'corpo', None)
    for camada, (count, tall, open_, tone) in enumerate(((7, 0.056, 0.055, 'JungleGrassDark'), (6, 0.078, 0.036, 'LeafMid'), (4, 0.096, 0.014, 'LeafLight'))):
        for k in range(count):
            a = math.tau * (k + camada * 0.37) / count
            d = np.array((math.sin(a), 0, math.cos(a) * 0.6))
            base = np.array((0, 0.072, 0)) + d * 0.014
            meio, ponta = base + d * open_ * 0.45 + (0, tall * 0.6, 0), base + d * open_ * 1.15 + (0, tall, 0)
            lado = unit(np.cross(d, (0, 1, 0)))
            q.grade([[c - lado * w - d * 0.001, c + d * w * 0.5, c + lado * w - d * 0.001, c - d * w * 0.3] for c, w in ((base, 0.009), (meio, 0.013), (ponta, 0.001))], tone, True, True, 30)
    lente = np.array([(-0.028, 0.012), (0.026, 0.014), (0.024, -0.007), (0.01, -0.021), (-0.012, -0.021), (-0.026, -0.008)])
    for side in (-1, 1):
        frame = olha((side * 0.42, 0, 1))
        c = np.array((side * 0.03, 0.026, 0.05))
        q.placa(lente * (side, 1) * 1.08, 0.014, 'Black', frame, c, 0.004, smooth=30)
        q.placa([(side * x, y) for x, y in ((0.004, 0.009), (0.015, 0.01), (0.001, -0.013), (-0.008, -0.013))], 0.0025, 'VisorShine', frame, c + frame[:, 2] * 0.0073, 0.0005)
        q.cano([np.array((side * 0.054, 0.034, 0.04)), np.array((side * 0.066, 0.034, 0.002))], 0.0045, 'Black', 5)
    q.bloco((0, 0.033, 0.055), (0.024, 0.009, 0.012), 0.003, 'Black', None, 1)
    boca = [(-0.03, -0.024), (0.03, -0.024), (0.025, -0.041), (0.01, -0.05), (-0.01, -0.05), (-0.025, -0.041)]
    q.placa(boca, 0.02, 'CharMouth', None, (0, 0, 0.043), 0.003, smooth=30)
    for k in range(4): q.ficha(((k - 1.5) * 0.0135, -0.0295, 0.053), (0.0125, 0.012, 0.008), 'White' if k != 2 else 'Crystal', None, 0.0015)
    q.aro((0, 0.163, 0.002), np.eye(3), 0.0165, 0.0165, 0.0062, 'Gold', 10, 5)
    q.points = q.points * 1.12
    q.giro(euler(-6, 0, -5), (0, 0, 0), (0, 1.108, tela(0, 1.12) + 0.07))
    p.join(q)
    caminho = volta(0.026, 1.262, 0.036, 41)
    corrente(p, caminho, 30, 0.0265, 0.0088, 'Gold', fora, ['Gold', 'Brass'])
    return p


def bandoleiras():
    p = Peca()

    def caminho(side):
        frente = [(side * 0.142, 1.385, 0.03), (side * 0.134, 1.348, 0.122), (side * 0.085, 1.272, tela(0.085, 1.272) + 0.028), (0, 1.178, tela(0, 1.178) + (0.028 if side > 0 else 0.036)), (-side * 0.092, 1.09, tela(0.092, 1.09) + 0.03), (-side * 0.176, 1.025, tela(0.176, 1.025) + 0.03)]
        tras = [(-side * 0.246, 0.992, 0.06), (-side * 0.252, 1.0, -0.05), (-side * 0.19, 1.05, -0.158), (-side * 0.06, 1.17, -0.185), (side * 0.06, 1.29, -0.182), (side * 0.138, 1.376, -0.1), (side * 0.146, 1.392, -0.03)]
        return curva(frente + tras + [frente[0]], 37)

    def rumo(q):
        lift = np.clip((q[1] - 1.33) / 0.05, 0, 1)
        return unit((q - (0, 1.15, 0)) * np.array((1, 0.05, 1))) * (1 - lift) + np.array((0, 1, 0.12 * np.sign(q[2]))) * lift
    for side in (-1, 1):
        path = caminho(side)
        p.faixa(path, 0.058, 0.012, 'Leather', rumo, edge='CharLeatherDark', caps=False)
        along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(path, axis=0), axis=1))])
        dentro = [i for i in range(len(path)) if path[i][2] > 0.1]
        ini, fim = along[dentro[0]] - 0.01, along[dentro[-1]] + 0.012
        count = 12
        for i in range(count):
            s = ini + (fim - ini) * (i + 0.5) / count
            c = np.array([np.interp(s, along, path[:, k]) for k in range(3)])
            if np.hypot(c[0], c[1] - 1.178) < 0.062: continue
            way = unit(np.array([np.interp(s + 0.01, along, path[:, k]) - np.interp(s - 0.01, along, path[:, k]) for k in range(3)]))
            n = unit(rumo(c) - way * (rumo(c) @ way))
            up = np.cross(way, n)
            up = up if up[1] > 0 else -up
            o = c + n * 0.0165
            if side > 0 and i == 8:
                p.cano([o - up * 0.045, o + up * 0.034, o + up * 0.05], [0.0088, 0.0088, 0.0015], 'ClothYellow', 6, 40, tones=['ClothYellow', 'CharFur'])
                p.torno(o - up * 0.045, -up, ((0.0092, 0), (0.0092, 0.007), (0.0085, 0.008), (0.0085, 0.018), (0.006, 0.02)), 'CharLace', 6, 40, ['SteelGrayLight', 'SteelGrayLight', 'BlossomPink', 'BlossomPink'])
            elif side < 0 and i == 3:
                p.cano(curva([o - up * 0.034, o, o + up * 0.03, o + up * 0.05 + way * 0.012], 6), [0.011, 0.0125, 0.011, 0.0085, 0.005, 0.0015], 'Red', 7, 70, redondo=True)
                p.torno(o - up * 0.036, -up, ((0.0115, 0), (0.009, 0.006), (0.0028, 0.009), (0.0024, 0.02)), 'LeafMid', 6)
            else: p.torno(o, up, ((0.0142, -0.043), (0.0142, -0.035), (0.013, -0.033), (0.013, 0.02), (0.0095, 0.03), (0.0022, 0.058)), 'Brass', 7, 45, ['BrassDark', 'BrassDark', 'Brass', 'Brass', 'CopperWorn'])
            p.ficha(o + n * 0.001, (0.033, 0.019, 0.031), 'CharLeatherDark', np.stack([np.cross(up, n), up, n], axis=1), 0.007)
    centro = np.array((0, 1.178, tela(0, 1.178) + 0.064))
    p.torno(centro - (0, 0, 0.024), (0, 0, 1), ((0.054, 0), (0.062, 0.006), (0.062, 0.016), (0.055, 0.022), (0.047, 0.022), (0.045, 0.017)), 'SteelGrayDark', 16, 40, ['DrillIron', 'DrillIron', 'SteelGrayDark', 'SteelGrayLight', 'SteelGrayDark'])
    p.placa(estrela(0.05, 5, 0.48), 0.014, 'Gold', None, centro + (0, -0.002, 0.0), 0.004, smooth=18, dome=0.01)
    return p


def cachecol():
    p = Peca()
    cor, escuro, claro = 'ClothRed', 'TimberRed', 'CharFur'

    def volta_(y, r, z, alto): return curva([(0.0, y, z), (0.105, y + 0.03, z - 0.035), (0.176 * r, 1.36 + alto, 0.07), (0.192 * r, 1.386 + alto, -0.02), (0.155 * r, 1.384 + alto, -0.104), (0, 1.368 + alto, -0.176), (-0.155 * r, 1.384 + alto, -0.104), (-0.192 * r, 1.386 + alto, -0.02), (-0.176 * r, 1.36 + alto, 0.07), (-0.105, y + 0.03, z - 0.035), (0.0, y, z)], 27)

    def manga(path, tall, wide, tone, dobra=0.13):
        rings = []
        for i in range(len(path) - 1):
            t = unit(path[(i + 1) % (len(path) - 1)] - path[i - 1 if i else len(path) - 2])
            out = unit(fora(path[i]) - t * (fora(path[i]) @ t))
            up = np.cross(t, out)
            ring = []
            for s in range(10):
                a = math.tau * (s + 0.5) / 10
                k = 1 + dobra * math.cos(a * 3 + i * 0.55)
                ring.append(path[i] + out * math.cos(a) * wide * k + up * math.sin(a) * tall * k)
            rings.append(ring)
        rings.append(rings[0])
        p.grade(rings, tone, True, False, 75)
    manga(volta_(1.262, 1.0, tela(0, 1.26) + 0.036, -0.012), 0.036, 0.029, cor)
    manga(volta_(1.305, 0.9, tela(0, 1.3) + 0.03, 0.006), 0.026, 0.026, escuro)

    def ponta(path, ups, larg, listras, franja, grosso=0.013):
        path = curva(path, 15)
        ups = np.stack([np.interp(np.linspace(0, 1, 15), np.linspace(0, 1, len(ups)), np.array(ups, float)[:, k]) for k in range(3)], axis=1)
        rings, tones = [], []
        for i in range(15):
            t = i / 14
            way = unit(path[min(14, i + 1)] - path[max(0, i - 1)])
            up = unit(ups[i] - way * (ups[i] @ way))
            n = np.cross(way, up)
            w = larg(t) / 2
            onda = 0.006 * math.sin(i * 1.3)
            rings.append([path[i] + up * w - n * grosso * 0.3, path[i] + up * w * 0.4 + n * (grosso * 0.5 + onda), path[i] - up * w * 0.4 + n * (grosso * 0.5 - onda), path[i] - up * w - n * grosso * 0.3, path[i] - up * w * 0.4 - n * (grosso * 0.5 + onda), path[i] + up * w * 0.4 - n * (grosso * 0.5 - onda)])
            if i < 14: tones.append(claro if i in listras else cor)
        p.grade(rings, cor, True, True, 60, tones)
        way, up = unit(path[-1] - path[-2]), unit(ups[-1] - unit(path[-1] - path[-2]) * (ups[-1] @ unit(path[-1] - path[-2])))
        for k in range(franja):
            base = path[-1] + up * larg(1) * ((k + 0.5) / franja - 0.5) * 0.92
            p.cano([base - way * 0.004, base + way * 0.026 + up * 0.004 * (k % 3 - 1), base + way * (0.05 + 0.008 * (k % 2)) + up * 0.007 * (k % 3 - 1)], [0.0078, 0.0088, 0.003], claro if k % 2 else cor, 5)
    ponta([(-0.05, 1.282, tela(0.05, 1.28) + 0.03), (-0.062, 1.215, tela(0.062, 1.215) + 0.044), (-0.052, 1.14, tela(0.052, 1.14) + 0.036), (-0.078, 1.065, tela(0.078, 1.065) + 0.04)], [(1, 0.1, 0), (1, 0.05, 0.1), (1, 0.12, -0.12), (1, 0.2, 0.1)], lambda t: 0.07 + 0.04 * t, (8, 9, 12), 7)
    ponta([(-0.11, 1.372, -0.118), (-0.215, 1.402, -0.142), (-0.33, 1.462, -0.17), (-0.44, 1.452, -0.185), (-0.55, 1.4, -0.2), (-0.68, 1.45, -0.215)], [(0, 0.6, -0.8), (0, 0.8, -0.6), (0.2, 1, -0.3), (0.1, 1, 0.3), (0.15, 1, 0.35), (-0.1, 1, -0.1)], lambda t: 0.062 + 0.085 * t, (8, 9, 12), 8)
    z = tela(0.05, 1.27)
    p.cano(curva([(-0.036, 1.33, z + 0.012), (-0.04, 1.318, z + 0.05), (-0.052, 1.275, z + 0.07), (-0.058, 1.232, z + 0.056), (-0.058, 1.222, z + 0.024)], 9), [(0.036, 0.013), (0.041, 0.015), (0.043, 0.016), (0.042, 0.016), (0.041, 0.016), (0.042, 0.016), (0.043, 0.016), (0.042, 0.015), (0.038, 0.013)], cor, 10, 70, (0, 0, 1), True, 2.6)
    for dx in (-0.016, 0.004, 0.022): p.cano(curva([(-0.04 + dx, 1.314, z + 0.064), (-0.052 + dx, 1.275, z + 0.083), (-0.058 + dx, 1.236, z + 0.069)], 5), [0.0012, 0.004, 0.0046, 0.004, 0.0012], escuro, 4, 60)
    return p


def arminho():
    p = Peca()
    lado = [(0.05, 1.258, tela(0.05, 1.258) + 0.036), (0.108, 1.308, tela(0.108, 1.308) + 0.042), (0.166, 1.35, 0.104), (0.194, 1.37, 0.03), (0.196, 1.374, -0.05), (0.162, 1.366, -0.122), (0.088, 1.352, -0.172)]
    path = curva(lado + [(0, 1.346, -0.186)] + [(-a, b, c) for a, b, c in lado[::-1]], 33)
    clay = Clay(0.0098)
    clay.crisp = 0
    for i, spot in enumerate(path):
        r = 0.049 if 2 < i < 30 else 0.041
        clay.ball(spot + (0, 0.003 * (-1) ** i, 0), (r, r * 0.95, r), k=0.02)
        if i % 3 == 1 and 1 < i < 31: clay.ball(spot + fora(spot) * 0.024 + (0, 0.004, 0), 0.035, k=0.014)
    p.massa(clay, 760, 'White', True, 1)
    dentro = [v + unit((np.array((0, v[1], 0)) - v) * (1, 0, 1)) * 0.036 + (0, 0.012, 0) for v in path[1:-1]]
    p.cano(dentro[::2], 0.02, 'Velvet', 6, 80, redondo=True)
    sorte = np.random.default_rng(4)
    count = 29
    for i in range(count):
        at = min(31.99, (i + 0.5) / count * 32)
        k = int(at)
        spot = path[k] + (path[k + 1] - path[k]) * (at - k)
        way = unit(path[k + 1] - path[k])
        rumo = unit(unit(fora(spot) * (1, 0.2, 1)) * 0.55 + np.array((0, -1.0, 0)) + way * sorte.uniform(-0.2, 0.2))
        tall, grosso = 0.06 * sorte.uniform(0.9, 1.15), 0.033
        base = spot + rumo * 0.012
        fio = [base, base + rumo * tall * 0.6, base + rumo * tall * 1.1 + fora(spot) * 0.004]
        p.cano(fio, [(grosso, grosso * 0.8), (grosso * 0.8, grosso * 0.6), (0.003, 0.002)], 'Snow' if i % 2 else 'SnowMid', 6, 80, way)
    for i in range(1, 32, 2):
        rumo = unit(fora(path[i]) * (1, 0.2, 1) + np.array((0, 0.55 if i // 2 % 2 else -0.25, 0)))
        (spot,), (n,) = gruda(clay, [path[i] + rumo * 0.05], 0.0)
        baixo = unit(np.array((0, -1.0, 0)) + n * n[1])
        p.pluma(spot - baixo * 0.016, spot + baixo * 0.026, 0.022, n, 'Black', None, 0.012, 0, 0.003, ((0, 0.2), (0.62, 1), (1, 0.2)))
    c = np.array((0, 1.226, tela(0, 1.23) + 0.066))
    for s, tall in ((-1, 0.075), (1, 0.094)):
        corda = curva([c + (s * 0.03, -0.012, -0.012), c + (s * 0.044, -0.045, -0.012), c + (s * 0.038, -tall, -0.014)], 6)
        p.cano(corda, 0.0065, 'Brass', 5)
        p.torno(corda[-1] + (0, 0.006, 0), (0, -1, 0), ((0.008, 0), (0.0165, 0.008), (0.0165, 0.018), (0.012, 0.022), (0.022, 0.066), (0.018, 0.07)), 'Gold', 8, 40, ['Gold', 'Gold', 'BrassDark', 'Gold', 'Brass'])
    antes = len(p.points)
    coroa = [(-0.056, -0.03), (0.056, -0.03), (0.06, -0.01), (0.086, 0.05), (0.041, 0.02), (0.0, 0.074), (-0.041, 0.02), (-0.086, 0.05), (-0.06, -0.01)]
    p.placa(coroa, 0.03, 'Gold', None, c, 0.007, smooth=30, rim='Brass')
    p.bloco(c + (0, -0.024, 0.008), (0.128, 0.022, 0.034), 0.008, 'Brass', None, 1)
    for x, y in ((0.086, 0.054), (0, 0.079), (-0.086, 0.054)): p.bola(c + (x, y, 0.002), 0.0135, 'White', None, 5, 8)
    p.placa(oval(0.022, 0.027, 8), 0.022, 'Red', None, c + (0, 0.013, 0.014), 0.007, smooth=20, dome=0.007)
    for s in (-1, 1): p.placa(estrela(0.0135, 4, 0.72), 0.012, 'GlacierBlue', None, c + (s * 0.042, 0.0, 0.014), 0.004, smooth=20, dome=0.004)
    for x in (-0.045, -0.015, 0.015, 0.045): p.bola(c + (x, -0.024, 0.026), 0.0068, 'White' if abs(x) > 0.03 else 'Red', None, 3, 6)
    p.points[antes:] = c + (p.points[antes:] - c) * 1.14
    return p


def capivara():
    p = Peca()
    pelo, focinho, escuro = 'LogLight', 'WoodLight', 'CharLeatherDark'
    pano, barra = 'LabTeal', 'ClothYellow'
    clay = Clay(0.0072)
    clay.crisp = 0.03
    clay.tint = pelo
    base = tela(0, 1.1)
    c = np.array((0, 1.215, base + 0.066))
    clay.ball(c + (0, -0.09, -0.012), (0.078, 0.1, 0.05), k=0.02)
    clay.box(c + (0, 0.012, 0.0), (0.062, 0.05, 0.05), k=0.03, round=0.036)
    clay.box(c + (0, -0.004, 0.058), (0.046, 0.038, 0.034), k=0.03, round=0.026)
    clay.ball(c + (0.053, 0.056, -0.018), (0.019, 0.02, 0.013), k=0.008, both=True)
    clay.cone(c + (0.062, -0.075, 0.03), c + (0.052, -0.104, 0.064), 0.021, 0.018, k=0.014, both=True)
    clay.cone(c + (0.068, -0.15, 0.012), c + (0.082, -0.178, 0.056), 0.026, 0.024, k=0.014, both=True)
    clay.tint = None
    clay.paint(focinho, inside(brush(c + (0, -0.008, 0.104), (0.05, 0.036, 0.034))))
    clay.paint(escuro, inside(*pair(brush(c + (0.053, 0.06, -0.006), (0.0115, 0.0125, 0.012)), brush(c + (0.085, -0.187, 0.07), (0.03, 0.022, 0.016)), brush(c + (0.049, -0.109, 0.076), (0.024, 0.018, 0.012)))))
    p.massa(clay, 900, pelo, True)
    (nariz,), (n,) = gruda(clay, [c + (0, 0.014, 0.1)], 0.0)
    p.bloco(nariz + (0, -0.002, -0.004), (0.046, 0.022, 0.018), 0.008, escuro, euler(-10, 0, 0), 2)
    for s in (-1, 1):
        p.bola(nariz + (s * 0.0115, -0.001, 0.0045), (0.0045, 0.0035, 0.0025), 'Black', None, 3, 6)
        (olho,), (m,) = gruda(clay, [c + (s * 0.05, 0.027, 0.05)], 0.0)
        frame = olha(m * (1, 0.2, 1))
        p.placa(oval(0.0145, 0.0125, 12), 0.01, 'Black', frame, olho, 0.003, smooth=60, dome=0.003)
        p.bola(olho + frame @ np.array((0.004 * s, 0.002, 0.008)), 0.0032, 'White', None, 3, 5)
        p.placa([(-0.0165, 0.0), (0.0165, 0.0), (0.014, 0.011), (0, 0.0165), (-0.014, 0.011)], 0.014, pelo, frame, olho + m * 0.0015, 0.003, smooth=50)
        (bochecha,), (m,) = gruda(clay, [c + (s * 0.05, -0.008, 0.07)], 0.0)
        p.placa(oval(0.0125, 0.0085, 10), 0.004, 'CharBlush', olha(m), bochecha, 0.001, smooth=60)
        p.cano(curva([nariz + (0, -0.014, 0.0), nariz + (s * 0.007, -0.026, -0.001), nariz + (s * 0.019, -0.022, -0.004)], 5), 0.0024, escuro, 4)
    laranja = c + (0.004, 0.079, -0.004)
    p.bola(laranja, (0.03, 0.026, 0.03), 'ClothOrange', None, 7, 11)
    p.cano([laranja + (0, 0.022, 0), laranja + (0.003, 0.032, 0)], 0.003, 'LeafDark', 4)
    p.pluma(laranja + (0.002, 0.026, 0), laranja + (0.034, 0.036, 0.012), 0.02, (0, 1, 0.3), 'LeafLight', None, 0.005, 0, 0.004, ((0, 0.3), (0.45, 1), (1, 0.08)))
    rings = []
    for y, w, d, f in ((-0.052, 0.094, 0.05, 0.004), (-0.066, 0.099, 0.056, 0.004), (-0.1, 0.1, 0.062, 0.006), (-0.14, 0.092, 0.062, 0.006), (-0.166, 0.07, 0.052, 0.002), (-0.18, 0.036, 0.03, -0.006)):
        rings.append([c + (x, y - 0.012 * (abs(x) < 0.05) * (y > -0.07), z - 0.012 + f) for x, z in oval(w, d, 20, 2.6)])
    p.grade(rings, pano, True, True, 60, [barra, pano, pano, pano, pano])
    p.placa(coracao(0.026, 16), 0.008, 'BlossomPink', None, c + (0, -0.116, 0.059), 0.002, smooth=60, dome=0.003)
    for s in (-1, 1):
        for y in (-0.085, -0.146): p.placa(oval(0.0085, 0.0085, 8), 0.005, 'CharFur', olha((s * 0.75, 0, 1)), c + (s * 0.063, y, 0.0445 if y > -0.1 else 0.041), 0.001, smooth=60)
        p.torno(c + (s * 0.088, -0.062, 0.012), (s * 0.8, 0, 1), ((0.013, 0), (0.013, 0.008), (0.009, 0.011)), 'Brass', 9)
    p.faixa(volta(0.072, 1.135, 0.038, 33), 0.036, 0.014, pano, fora, edge=barra)
    return p


def corda():
    p, q = Peca(), Peca()
    base = (0, 0.004)
    q.placa(coracao(0.126, 28), 0.046, 'Brass', None, (0, 0, 0), 0.01, 'BrassDark', 'BrassDark', 50)
    q.placa(coracao(0.108, 26) + base, 0.03, 'DrillIron', None, (0, 0, 0.0095), 0.003, None, 'Brass', 50)
    q.placa(coracao(0.1, 24) + base, 0.02, 'Ember', None, (0, 0, 0.0185), 0.0025, None, 'Blood', 70, 0.02)
    q.placa(coracao(0.05, 18) + (0, 0.014), 0.012, 'Fire', None, (0, 0, 0.0425), 0.005, None, 'Ember', 70, 0.007)

    def engrenagem(center, r, dentes, tone, thick=0.009, spin=0.0, frame=None):
        pts = []
        for k in range(dentes):
            for d, g in ((-0.32, 0.8), (-0.2, 1.0), (0.2, 1.0), (0.32, 0.8)):
                a = math.tau * (k + d + spin) / dentes
                pts.append((math.sin(a) * r * g, math.cos(a) * r * g))
        q.placa(pts, thick, tone, frame, center, 0.0015, smooth=20)
        q.torno(np.asarray(center, float), (0, 0, 1), ((r * 0.36, 0.002), (r * 0.36, thick * 0.9), (r * 0.2, thick * 1.1)), 'DrillIron', 7)
    engrenagem((-0.074, 0.026, 0.036), 0.036, 9, 'Gold', 0.01)
    engrenagem((-0.045, -0.034, 0.039), 0.028, 8, 'CopperWorn', 0.01, 0.4)
    for a in np.linspace(0, 1, 13)[:-1]:
        k = int(a * 28)
        v = coracao(0.117, 28)[k]
        q.bola((v[0], v[1] + 0.002, 0.0225), (0.0065, 0.0065, 0.005), 'Gold', None, 3, 6)
    for path, r, tone in (([(-0.036, 0.078, 0.0), (-0.04, 0.12, 0.002), (-0.066, 0.142, 0.004), (-0.1, 0.13, 0.0)], 0.0165, 'CopperWorn'), ([(0.032, 0.076, 0.0), (0.026, 0.116, 0.002), (0.034, 0.148, 0.002)], 0.0195, 'CopperWorn')):
        fio = curva(path, 7)
        q.cano(fio, r, tone, 8, 70)
        for i, f in ((1, 1.28), (6, 1.35)):
            t = unit(fio[min(6, i + 1)] - fio[i - 1])
            q.torno(fio[i] - t * 0.005, t, ((r * f, 0), (r * f, 0.012), (r * 0.7, 0.012), (r * 0.7, 0.006)), 'Gold', 9, 40, ['Gold', 'Gold', 'Ember'])
    eixo = np.array((0.098, 0.018, 0.008))
    q.torno(eixo, (1, 0, 0), ((0.02, 0), (0.02, 0.012), (0.0095, 0.014), (0.0095, 0.05), (0.014, 0.052), (0.014, 0.062)), 'SteelGrayLight', 8, 40, ['Brass', 'Brass', 'SteelGrayLight', 'SteelGrayLight', 'Gold'])
    for s in (-1, 1): q.aro(eixo + (0.07, s * 0.0275, 0.0), np.eye(3), 0.0235, 0.0235, (0.0085, 0.0075), 'Gold', 12, 5)
    q.bloco(eixo + (0.066, 0, 0), (0.024, 0.024, 0.016), 0.005, 'Gold', None, 1)
    q.giro(olha((0, -0.04, 1)) @ euler(0, 0, 5), (0, 0, 0), (-0.008, 1.165, tela(0, 1.168) + 0.037))
    p.join(q)
    p.faixa(volta(0.07, 1.22, 0.022, 31), 0.034, 0.012, 'CharLeatherDark', fora, edge='Leather')
    for s in (-1, 1):
        cinta = curva([pele(s * 0.05, 1.12, 0.022), pele(s * 0.13, 1.09, 0.022), pele(s * 0.195, 1.075, 0.024), (s * 0.243, 1.065, 0.06), (s * 0.25, 1.065, -0.01), (s * 0.236, 1.07, -0.09), (s * 0.155, 1.08, -0.158), (0, 1.085, -0.178)], 13)
        p.faixa(cinta, 0.036, 0.012, 'CharLeatherDark', lambda v: v * np.array((1, 0, 1)), edge='Leather')
        p.aro(cinta[3] + normal(s * 0.15, 1.09) * 0.007, quadro(s * 0.15, 1.09), 0.021, 0.024, 0.0045, 'Brass', 8, 4, 4)
    return p


def gorjal():
    p = Peca()
    ferro, claro, sombra = 'DrillIron', 'SteelGrayDark', 'Black'
    for k, (topo, base, lift, tone) in enumerate(((1.0, 0.36, 0.028, ferro), (0.5, -0.12, 0.038, claro), (0.02, -0.55, 0.047, ferro))):
        rows = []
        for i in range(21):
            u = (i / 20 * 2 - 1) * (1.0 - k * 0.13)
            a = u * math.radians(112)
            linha = []
            for t in (topo, (topo + base) / 2, base):
                r = 0.158 + 0.03 * (1 - t)
                x, frente = math.sin(a) * (r + 0.012), math.cos(a)
                y = 1.372 + 0.012 * t - max(0, frente) ** 1.3 * (0.052 + 0.062 * (1 - t)) - (1 - t) * 0.022 * abs(math.sin(a))
                z = tela(min(abs(x), 0.2), y) + lift if frente > 0.35 else None
                lado = frente * (0.13 + 0.03 * (1 - t)) + 0.0
                if z is None: z = lado + lift * 0.5
                else: z = z * min(1, (frente - 0.35) / 0.3) + (lado + lift * 0.5) * (1 - min(1, (frente - 0.35) / 0.3))
                linha.append((x, y, z))
            rows.append(linha)
        rows = np.array(rows)
        frente, tras = rows, rows - np.array([[unit((v[0], 0.4, v[2])) * 0.012 for v in linha] for linha in rows])
        p.grade([[*a, *b[::-1]] for a, b in zip(frente, tras)], tone, True, True, 40)
        for i in range(1, 20, 3):
            v = rows[i][2] * 0.75 + rows[i][1] * 0.25
            p.bola(v + unit((v[0], 0, v[2])) * 0.002, 0.0062, 'SteelGrayLight', None, 3, 6)
    faixa_ = volta(0.1, 1.335, 0.014, 41, 0.004)
    p.faixa(faixa_, 0.044, 0.016, sombra, fora, edge=ferro)
    for i, size in ((2, 0.07), (5, 0.095), (8, 0.115), (11, 0.11), (14, 0.09), (17, 0.07)):
        for spot, s in ((faixa_[i], 1), (faixa_[40 - i], -1)):
            out = unit(fora(spot) * (1, 0, 1))
            d = unit(out + np.array((s * 0.25, 0.42 if i > 3 else 0.1, 0.0)))
            p.torno(spot, d, ((0.0225, 0), (0.019, 0.02)), claro, 6, 30)
            p.spike(spot + d * 0.012, spot + d * (size + 0.012), 0.017, 'SteelGrayLight', 'corpo', 5, (0, -0.004, 0), 25, False, 2)
    c, antes = np.array((0, 1.21, tela(0, 1.2) + 0.056)), len(p.points)
    clay = Clay(0.0068)
    clay.crisp = 0.025
    osso = 'Bone'
    clay.tint = osso
    clay.ball(c + (0, 0.012, -0.006), (0.058, 0.05, 0.038), k=0.02)
    clay.box(c + (0, -0.03, 0.004), (0.036, 0.026, 0.028), k=0.02, round=0.014)
    clay.cone(c + (0.018, 0.02, 0.03), c + (0.052, 0.03, 0.014), 0.012, 0.011, k=0.01, both=True)
    clay.ball(c + (0.042, -0.016, 0.012), (0.016, 0.013, 0.014), k=0.012, both=True)
    clay.ball(c + (0.0255, 0.0, 0.036), (0.0165, 0.013, 0.02), k=0.004, rot=euler(0, 0, 16), both=True, cut=True)
    clay.ball(c + (0, -0.02, 0.038), (0.007, 0.011, 0.012), k=0.003, cut=True)
    clay.tint = None
    clay.paint(sombra, inside(*pair(brush(c + (0.0255, 0.0, 0.03), (0.0165, 0.0135, 0.02), euler(0, 0, 16))), brush(c + (0, -0.02, 0.032), (0.0075, 0.0115, 0.012))))
    p.massa(clay, 400, osso, True)
    for s in (-1, 1):
        p.bola(c + (s * 0.0245, 0.0, 0.024), 0.0066, 'Magic', None, 4, 7)
        chifre = curva([c + (s * 0.04, 0.036, -0.004), c + (s * 0.078, 0.058, 0.004), c + (s * 0.098, 0.036, 0.016), c + (s * 0.088, 0.006, 0.026)], 8)
        p.cano(chifre, [0.0165, 0.016, 0.0145, 0.013, 0.011, 0.0085, 0.0055, 0.0015], 'BossReserved06', 7, 60, tones=['CharLeatherDark', 'BossReserved06', 'Black', 'BossReserved06', 'Black', 'BossReserved06', 'BossReserved06'])
    for i in range(6): p.spike(c + ((i - 2.5) * 0.0105, -0.045, 0.026 - abs(i - 2.5) * 0.003), c + ((i - 2.5) * 0.0105, -0.066 - 0.01 * (i in (0, 5)), 0.027 - abs(i - 2.5) * 0.003), 0.0058, 'CharTeeth', 'corpo', 5, (0, 0, 0), 60, False, 2)
    p.crystal(c + (0, -0.064, 0.008), c + (0, -0.176, 0.01), 0.032, 'Magic', 'corpo', 6, 0.42, 0.0, False, 'LichPurple')
    p.crystal(c + (0, -0.066, 0.008), c + (0, -0.03, 0.006), 0.0225, 'Magic', 'corpo', 6, 0.1, 0.0, False, 'Magic')
    for s in (-1, 1): p.crystal(c + (s * 0.014, -0.066, 0.004), c + (s * 0.058, -0.128, 0.006), 0.0155, 'Magic', 'corpo', 5, 0.45, 0.0, False, 'LichPurple')
    p.points[antes:] = c + (p.points[antes:] - c) * 1.14
    return p


def babador():
    p = Peca()

    def plano(q):
        x, y, z = q
        w = np.clip((abs(x) - 0.05) / 0.14, 0, 1)
        fundo = max(tela(np.clip(x, -0.2, 0.2), np.clip(y + 1.2, 1.0, 1.34)) + 0.018, 0.0) * 0.45 + (tela(0, np.clip(y + 1.2, 1.0, 1.34)) + 0.018 - 0.03 * w * w) * 0.55
        return np.array((x, y, fundo + z))
    contorno = curva([(0.075, 0.118), (0.105, 0.128), (0.135, 0.108), (0.165, 0.05), (0.178, -0.04), (0.158, -0.118), (0.1, -0.158), (0, -0.17), (-0.1, -0.158), (-0.158, -0.118), (-0.178, -0.04), (-0.165, 0.05), (-0.135, 0.108), (-0.105, 0.128), (-0.075, 0.118), (-0.045, 0.082), (0, 0.068), (0.045, 0.082), (0.075, 0.118)], 41)[:-1]

    def pano(outline, thick, tone, z, rim=None, dentro=None):
        outline = np.asarray(outline, float)
        meio = np.array((0, -0.03))
        camadas = []
        for size, h in ((1.0, -thick / 2), (1.0, thick * 0.2), (0.985, thick / 2), (0.9, thick / 2), (0.6, thick / 2), (0.3, thick / 2)): camadas.append([plano((*(meio + (v - meio) * size), z + h)) for v in outline])
        p.grade(camadas, tone, True, True, 60, [rim or tone, rim or tone, rim or tone, tone, tone])
    pano(contorno, 0.012, 'White', 0.0, 'ClothRed')
    for k in range(0, 40, 2):
        v = contorno[k]
        fim = (np.array((0, -0.03)) - v)
        a, b = v + fim * 0.13, contorno[(k + 1) % 40] + (np.array((0, -0.03)) - contorno[(k + 1) % 40]) * 0.13
        m = (a + b) / 2
        t = (b - a) * 0.55
        p.cano([plano((*(m - t), 0.0065)), plano((*(m + t), 0.0065))], 0.0028, 'ClothRed', 4, 60)
    q = Peca()
    casca, claro, sombra = 'Red', 'JumpOrange', 'CrabShell'
    q.almofada((0, 0.012, 0.004), (0.074, 0.1, 0.044), casca, None, 12, 6, 2.3, 2.2)
    q.cano(curva([(0, 0.05, 0.02), (0, 0.02, 0.026), (0, -0.02, 0.0235)], 5), 0.0024, sombra, 4)
    for i in range(5):
        w = 0.058 - i * 0.0055
        q.almofada((0, -0.042 - i * 0.0165, 0.004), (w, 0.0255, 0.034 - i * 0.003), casca if i % 2 else claro, None, 10, 4, 2.4, 2.2)
    for k, a in enumerate((-62, -31, 0, 31, 62)): q.pluma((0, -0.114, 0.003), np.array((math.sin(math.radians(a)) * 0.05, -0.114 - math.cos(math.radians(a)) * 0.042, 0.004)), 0.036, (0, 0, 1), casca if k % 2 else claro, None, 0.016, 0, 0.004, ((0, 0.35), (0.6, 0.95), (1, 0.55)))
    for s in (-1, 1):
        braco = curva([(s * 0.03, 0.034, 0.006), (s * 0.062, 0.022, 0.009), (s * 0.09, 0.044, 0.01), (s * 0.086, 0.072, 0.01)], 7)
        q.cano(braco, [0.0085, 0.009, 0.0095, 0.01, 0.0095, 0.009, 0.0095], casca, 6, 70)
        garra = np.array((s * 0.085, 0.098, 0.012))
        q.almofada(garra, (0.05, 0.062, 0.034), casca, euler(0, 0, s * 10), 10, 5, 2.2, 2.2)
        q.spike(garra + (s * 0.014, 0.018, 0), garra + (s * 0.004, 0.066, 0.002), 0.0165, casca, 'corpo', 6, (s * 0.012, 0, 0), 70, False, 3)
        q.spike(garra + (-s * 0.012, 0.016, 0), garra + (-s * 0.024, 0.05, 0.002), 0.0125, claro, 'corpo', 6, (-s * 0.006, 0, 0), 70, False, 3)
        for k in range(3): q.cano(curva([(s * 0.03, 0.002 - k * 0.014, 0.004), (s * 0.062, 0.004 - k * 0.02, 0.012), (s * 0.08, -0.018 - k * 0.022, 0.003)], 4), [0.0052, 0.0052, 0.0042, 0.0018], sombra, 5, 70)
        q.cano(curva([(s * 0.012, 0.058, 0.01), (s * 0.026, 0.092, 0.012), (s * 0.03, 0.12, 0.01), (s * 0.05, 0.136, 0.008)], 7), [0.0034, 0.0032, 0.003, 0.0028, 0.0025, 0.002, 0.0012], sombra, 4)
        q.cano([(s * 0.018, 0.05, 0.02), (s * 0.02, 0.064, 0.03)], 0.0048, casca, 5)
        q.bola((s * 0.02, 0.068, 0.033), 0.0128, 'EyeWhite', None, 5, 8)
        q.bola((s * 0.017, 0.069, 0.0435), (0.0062, 0.0068, 0.0042), 'Black', None, 4, 6)
    q.cano(curva([(-0.014, 0.03, 0.026), (0, 0.021, 0.0285), (0.014, 0.03, 0.026)], 5), 0.0026, 'Blood', 4)
    q.points = q.points * 1.04
    q.giro(euler(0, 0, 0), (0, 0, 0), (0, -0.022, 0.016))
    q.points = np.array([plano(v) for v in q.points])
    q.normals = q.normals
    p.join(Peca().join(q).giro(np.eye(3), (0, 0, 0), (0, 0, 0)))
    p.points = p.points + np.array((0, 1.2, 0))
    tira = volta(0.1, 1.31, 0.02, 27)
    p.faixa(tira, 0.022, 0.009, 'ClothRed', fora)
    o = np.array((0, 1.357, -0.172))
    for s in (-1, 1):
        p.placa([(s * x, y) for x, y in ((0, 0.006), (0.026, 0.026), (0.058, 0.022), (0.062, -0.012), (0.03, -0.018), (0, -0.006))], 0.012, 'ClothRed', olha((s * 0.2, 0.1, -1)), o, 0.004, smooth=60, dome=0.004)
        p.faixa(curva([o + (s * 0.004, -0.004, 0), o + (s * 0.026, -0.05, -0.008), o + (s * 0.03, -0.095, -0.002)], 5), 0.018, 0.007, 'ClothRed', (0, 0, -1))
    p.bola(o + (0, 0, -0.006), (0.012, 0.014, 0.011), 'CrabShell', None, 5, 8)
    return p


def cuco():
    p, q = Peca(), Peca()
    madeira, escura, clara = 'WoodLight', 'WoodDark', 'LogEnd'
    casa = [(-0.076, -0.085), (0.076, -0.085), (0.076, 0.042), (0, 0.105), (-0.076, 0.042)]
    q.placa(casa, 0.062, madeira, None, (0, 0, 0), 0.006, None, escura, 25)
    for y in (-0.05, -0.016, 0.018): q.ficha((0, y, 0.0305), (0.146, 0.004, 0.004), escura, None, 0.001)
    for s in (-1, 1):
        a = math.degrees(math.atan2(0.063, 0.076))
        q.bloco((s * 0.046, 0.0895, 0.006), (0.136, 0.02, 0.092), 0.007, 'RoofRed', euler(0, 0, -s * a), 1)
        for k in range(4):
            t = 0.12 + k * 0.25
            q.placa(oval(0.0145, 0.0145, 8), 0.01, 'CharFur', None, (s * (0.012 + 0.09 * t), 0.106 - 0.0745 * t, 0.0525), 0.002, smooth=60)
        folha = np.array((s * 0.079, -0.05, 0.026))
        for d, tone in (((s * 0.034, 0.042), 'LeafMid'), ((s * 0.046, 0.008), 'JungleLeafLight'), ((s * 0.03, -0.028), 'LeafMid')): q.pluma(folha + (-s * 0.008, 0, 0), folha + (*d, 0.0), 0.032, (0, 0, 1), tone, None, 0.012, 0, 0.004, ((0, 0.4), (0.45, 1), (1, 0.1)))
        q.bola(folha + (s * 0.002, 0, 0.01), 0.0095, 'Red', None, 4, 7)
    m = np.array((0, -0.03, 0.034))
    disco(q, m, np.eye(3), 0.054, 0.014, escura, 14)
    disco(q, m + (0, 0, 0.003), np.eye(3), 0.047, 0.013, 'CharFur', 14)
    for k in range(12):
        a = math.tau * k / 12
        q.ficha(m + (math.sin(a) * 0.038, math.cos(a) * 0.038, 0.0105), (0.0052 if k % 3 == 0 else 0.0032, 0.013 if k % 3 == 0 else 0.008, 0.004), escura if k % 3 else 'ClothRed', euler(0, 0, -math.degrees(a)), 0.0008)
    for a, tall, wide in ((-50, 0.024, 0.0065), (62, 0.034, 0.005)): q.placa([(-wide * 0.5, -0.006), (wide * 0.5, -0.006), (wide, tall * 0.6), (0, tall), (-wide, tall * 0.6)], 0.004, 'Black', euler(0, 0, a), m + (0, 0, 0.0125), 0.0008)
    q.bola(m + (0, 0, 0.0145), (0.006, 0.006, 0.004), 'Brass', None, 4, 7)
    porta = np.array((0, 0.052, 0.03))
    q.placa([(-0.024, -0.022), (0.024, -0.022), (0.024, 0.01), (0.013, 0.024), (-0.013, 0.024), (-0.024, 0.01)], 0.008, 'Black', None, porta, 0.002)
    for s in (-1, 1): q.placa([(0, -0.022), (s * 0.023, -0.022), (s * 0.023, 0.012), (0, 0.024)], 0.005, 'RoofGreen', euler(0, -s * 62, 0), porta + (s * 0.025, 0, 0.006), 0.001)
    q.bloco(porta + (0, -0.025, 0.012), (0.062, 0.007, 0.03), 0.002, escura, None, 1)
    mola = []
    for i in range(15):
        t = i / 14
        mola.append(porta + np.array((math.cos(i * 1.4) * 0.0095, math.sin(i * 1.4) * 0.0095 - 0.002, 0.004 + 0.034 * t)))
    q.cano(mola, 0.0028, 'SteelGrayLight', 3, 180)
    o = porta + (0, 0.002, 0.058)
    q.bola(o, (0.0225, 0.0225, 0.024), 'ClothBlue', None, 6, 10)
    q.bola(o + (0, -0.007, 0.007), (0.0175, 0.016, 0.0185), 'CharFur', None, 5, 8)
    for s in (-1, 1):
        q.bola(o + (s * 0.0105, 0.007, 0.0185), (0.0055, 0.0065, 0.004), 'Black', None, 4, 6)
        q.bola(o + (s * 0.0095, 0.0095, 0.022), 0.0018, 'White', None, 3, 4)
        q.pluma(o + (s * 0.018, 0.002, 0.002), o + (s * 0.043, 0.014, -0.006), 0.022, (0, 0.3, 1), 'ClothNavy', None, 0.008, 0, 0.003, ((0, 0.5), (0.5, 1), (1, 0.25)))
    for dy, up in ((0.003, 0.01), (-0.005, -0.012)): q.spike(o + (0, dy, 0.02), o + (0, dy + up * 0.55, 0.044), 0.0068, 'ClothOrange', 'corpo', 5, (0, 0, 0), 40, False, 2)
    for k in range(3): q.spike(o + ((k - 1) * 0.004, 0.019, 0.002), o + ((k - 1) * 0.013, 0.04 - 0.006 * abs(k - 1), -0.002), 0.0052, 'ClothRed', 'corpo', 5, (0, 0, 0), 60, False, 2)
    for x, tall in ((-0.034, 0.052), (0.034, 0.028)):
        topo = np.array((x, -0.086, 0.012))
        for i in range(int(tall / 0.0125)): q.aro(topo + (0, -0.006 - i * 0.0125, 0), euler(0, 90 * (i % 2), 0), 0.005, 0.0085, 0.0022, 'Brass', 6, 3)
        pinha = topo + (0, -tall - 0.002, 0)
        q.torno(pinha, (0, -1, 0), ((0.004, 0), (0.0135, 0.006), (0.0105, 0.013), (0.0165, 0.018), (0.012, 0.027), (0.0155, 0.031), (0.0095, 0.04), (0.011, 0.043), (0.002, 0.054)), escura, 6, 30, ['CharLeatherDark', clara, 'CharLeatherDark', clara, 'CharLeatherDark', clara, 'CharLeatherDark', clara])
    q.points = q.points * 1.08
    q.giro(olha((0, -0.02, 1)) @ euler(0, 0, 3), (0, 0, 0), (0, 1.178, tela(0, 1.16) + 0.045))
    p.join(q)
    elos(p, volta(0.05, 1.262, 0.03, 41), 18, 0.029, 0.007, fora, ['Brass', 'BrassDark'])
    return p


pecas = [laco, medalhas, havaiano, abacaxi, bandoleiras, cachecol, arminho, capivara, corda, gorjal, babador, cuco]
if __name__ == '__main__': roda(pecas, boneco.torso, 'peito', 'frente')
