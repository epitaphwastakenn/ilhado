from ABISMO_flora_rochas import *


def osso(seed=1, musgo=0.55):
    def pinta(u, v, c, nn):
        q = mistura(mistura('OldBone', 'Bone', 0.35 * max(0, nn[1])), 'DeadWood', 0.12 + 0.28 * sorte(c[0], c[1], c[2], seed))
        return mistura(q, 'CavernMoss' if sorte(c[0], c[2], seed) > 0.5 else 'CavernMossDark', musgo * sobe(0.5, 1.0, nn[1] + 0.4 * ruido(c[0], c[1], c[2], seed)) + 0.5 * sobe(0.7, 0.0, c[1]))
    return pinta


def secao(b, z, y, w, cima, baixo, n, quadra=2.4):
    ids = []
    for s in range(n):
        a = math.tau * s / n
        x, h = math.cos(a), math.sin(a)
        k = (abs(x) ** quadra + abs(h) ** quadra) ** (-1 / quadra)
        ids.append(b.ponto((x * k * w, y + h * k * (cima if h > 0 else baixo), z)))
    return ids


def cranio(b, seed=1, s=1.0):
    b.lume = 'LumeCyan'
    cor = osso(seed)
    n = b.lados(14, 10, 7)
    with b.em((0, 0.1 * s, 0), 0, 9, 5, s):
        partes = [(2.75, 0.62, 0.34, 0.22, 0.2), (2.4, 0.72, 0.52, 0.34, 0.26), (1.7, 0.86, 0.6, 0.42, 0.28), (0.9, 1.06, 0.78, 0.6, 0.32), (0.2, 1.24, 1.08, 0.8, 0.42), (-0.55, 1.32, 1.18, 0.9, 0.5), (-1.25, 1.26, 0.98, 0.78, 0.5), (-1.75, 1.12, 0.6, 0.5, 0.4)]
        if b.nivel == 2: partes = partes[::2] + [partes[-1]]
        rodas = [secao(b, *p, n) for p in partes]
        b.liga(rodas, cor, 0.0, None, 0, True)
        b.tampa(rodas[0], cor, 0.0, None, False, (0, 0.6, 2.95))
        b.tampa(rodas[-1], cor, 0.0, None, True, (0, 1.1, -1.95))
        for x in (-1, 1):
            c = v3(x * 0.93, 1.5, 0.12)
            fora = uni(v3(x, 0.24, 0.42))
            e1 = uni(np.cross(v3(0, 1, 0), fora))
            e2 = np.cross(fora, e1)
            m = b.lados(8, 6, 5)
            borda = [b.ponto(c + (e1 * math.cos(math.tau * i / m) * 0.42 + e2 * math.sin(math.tau * i / m) * 0.33) + fora * 0.1) for i in range(m)]
            fundo = [b.ponto(c + (e1 * math.cos(math.tau * i / m) * 0.27 + e2 * math.sin(math.tau * i / m) * 0.21) + fora * 0.16) for i in range(m)]
            ordem = 1 if np.cross(b.p[borda[1]] - b.p[borda[0]], b.p[fundo[0]] - b.p[borda[0]]) @ (b.giro @ fora) > 0 else -1
            for i in range(m): b.poli([borda[i], borda[(i + 1) % m], fundo[(i + 1) % m], fundo[i]][::ordem], mistura('OldBone', 'Bone', 0.5))
            b.poli(fundo[::ordem], 'DeepBlack', 0.0)
            if b.nivel < 2: b.cristal(tuple(c + fora * 0.1 - v3(0, 0.12, 0)), tuple(fora * 0.6 + v3(0, 0.8, 0.1)), 0.34, 0.07, mistura('LumeBlue', 'LumeCyan', 0.5), lambda u, v, p, nn: 0.35 + 0.5 * u, None, 5, 0.4)
            nariz = [(x * 0.13, 0.98, 2.72), (x * 0.34, 1.03, 2.34), (x * 0.16, 1.14, 2.2)]
            b.face(nariz if np.cross(v3(nariz[1]) - v3(nariz[0]), v3(nariz[2]) - v3(nariz[0]))[1] > 0 else nariz[::-1], 'DeepBlack')
            chifre = curva([(x * 0.72, 1.92, -0.85), (x * 1.25, 2.5, -1.35), (x * 1.6, 2.75, -2.3), (x * 1.45, 2.6, -3.3)], b.lados(8, 5, 3))
            b.tubo(chifre, lambda t: 0.3 * (1 - t) ** 0.8 + 0.02, b.lados(8, 6, 4), lambda u, v, c, nn: mistura('OldBone', 'CavernRockDark', 0.25 + 0.6 * u + 0.12 * (round(u * 14) % 2)), ponta=0.05)
            for k in range(b.lados(7, 4, 0)):
                z = 2.45 - 0.36 * k
                L = 0.52 if k in (0, 2) else 0.34
                w = 0.44 + 0.055 * k
                b.tubo([(x * w, 0.48, z), (x * (w + 0.05), 0.48 - L * 0.55, z + 0.05), (x * (w - 0.02), 0.48 - L, z - 0.03)], [0.09, 0.065, 0.012], 5, lambda u, v, c, nn: mistura('Bone', 'White', 0.35 * (1 - u)), topo=True)
        for x in (-1, 1):
            m = curva([(x * 0.8, 1.3, -1.46), (x * 0.98, 0.66, -1.36), (x * 0.94, 0.02, -0.5), (x * 0.66, -0.06, 1.3), (x * 0.2, 0.0, 2.55)], b.lados(12, 7, 4))
            b.tubo(m, lambda t: 0.2 + 0.05 * math.sin(t * 3), b.lados(7, 5, 4), cor, base=True, achata=1.3)
            for k in range(b.lados(5, 3, 0)): b.tubo([(x * (0.84 - 0.13 * k), 0.12, -0.05 + 0.5 * k), (x * (0.82 - 0.13 * k), 0.46, -0.02 + 0.5 * k)], [0.085, 0.012], 5, 'Bone')
        b.casco([v3(x * w, y, z) for z, w, y0, y1 in ((2.7, 0.4, 0.05, 0.95), (1.0, 0.75, 0.0, 1.62), (-0.5, 1.15, 0.1, 2.2), (-1.8, 0.6, 0.4, 1.6)) for x in (-1, 1) for y in (y0, y1)])
        for x in (-1, 1): b.casco([v3(x * 0.72, 1.92, -0.85) + q for q in (v3(0.25, 0, 0), v3(-0.25, 0, 0), v3(0, 0.25, 0), v3(0, -0.25, 0))] + [v3(x * 1.6, 2.75, -2.3) + q for q in (v3(0.16, 0, 0), v3(-0.16, 0, 0), v3(0, 0.16, 0), v3(0, -0.16, 0))] + [v3(x * 1.45, 2.6, -3.3)])
    b.halo((0, 1.5 * s, 0.6 * s), 1.1 * s, 0.35)
    b.info.update(tronco=round(1.7 * s, 2), comprimento=round(5.6 * s, 2), copa=round(3.1 * s, 2), luz=dict(raio=3.2, forca=0.25, tom=lumes.index('LumeCyan')))


def costela(b, seed=1, H=5.4, W=2.5, quebra=0.0):
    b.lume = 'LumeCyan'
    cor = osso(seed, 0.4)
    corpo = [(0.52, 0.42), (0.6, 0.5), (0.52, 0.42)]
    for x in (-1, 1):
        alto = H * (1 - quebra * (1 if x > 0 else 0))
        pts = [(x * 0.2, H * 0.96, 0), (x * W * 0.62, H * 0.99, -0.06), (x * W * 1.02, H * 0.72, 0.02), (x * W * 1.04, H * 0.36, 0.16), (x * W * 0.78, 0.0, 0.3), (x * W * 0.66, -0.6, 0.34)]
        if quebra and x > 0: pts = pts[:3] + [(x * W * 1.05, H * 0.6, 0.04)]
        linha = curva(pts, b.lados(13, 7, 4))
        b.tubo(linha, lambda t: 0.27 * (1 - 0.45 * t) * (1 + 0.12 * math.sin(t * 9 + seed)), b.lados(8, 6, 4), cor, achata=0.62, ref=(0, 0, 1), base=True)
        m = len(linha)
        for i in range(3):
            q0, q1 = linha[int(i * (m - 1) / 3)], linha[int((i + 1) * (m - 1) / 3)]
            b.casco([p + d for p in (q0, q1) for d in (v3(0.18, 0, 0), v3(-0.18, 0, 0), v3(0, 0.18, 0), v3(0, -0.18, 0), v3(0, 0, 0.16), v3(0, 0, -0.16))])
    vertebra(b, seed, (0, H * 0.96, 0), cor)
    b.info.update(tronco=0.5, vao=round(W, 2), copa=round(W * 1.1, 2))


def vertebra(b, seed=1, onde=(0, 0.42, 0), cor=None, s=1.0):
    b.lume = 'LumeCyan'
    cor = cor or osso(seed)
    n = b.lados(9, 7, 5)
    with b.em(onde, 0, 0, 0, s):
        rodas = [secao(b, z, 0, w, w * 0.92, w * 0.92, n, 2.0) for z, w in ((0.42, 0.4), (0.3, 0.46), (0.0, 0.36), (-0.3, 0.46), (-0.42, 0.4))]
        b.liga(rodas, cor, 0.0, None, 0, True)
        b.tampa(rodas[0], cor, 0.0, None, False)
        b.tampa(rodas[-1], cor, 0.0, None, True)
        b.tubo([(0, 0.3, 0.05), (0, 0.85, -0.12), (0, 1.25, -0.4)], [0.22, 0.15, 0.04], b.lados(6, 5, 4), cor, achata=0.5, ref=(0, 0, 1))
        for x in (-1, 1): b.tubo([(x * 0.3, 0.12, 0), (x * 0.78, 0.3, -0.08), (x * 1.0, 0.34, -0.2)], [0.17, 0.11, 0.04], b.lados(6, 5, 4), cor)
        b.casco([v3(x * 0.42, y, z) for x in (-1, 1) for y in (-0.38, 0.4) for z in (-0.4, 0.4)] + [v3(0, 1.2, -0.38)])
    b.info.setdefault('tronco', 0.75 * s)


def ossinhos(b, seed=1):
    cor = osso(seed)
    for k in range(b.lados(6, 4, 2)):
        a = k * ouro + seed
        o = v3(math.cos(a), 0, math.sin(a)) * 0.5 * math.sqrt(k / 6)
        d = v3(math.cos(a * 1.7), 0.08, math.sin(a * 1.7)) * (0.3 + 0.35 * sorte(k, seed))
        r = 0.035 + 0.02 * sorte(k, seed, 2)
        b.tubo([o - d + v3(0, r, 0), o - d * 0.7 + v3(0, r, 0), o + d * 0.7 + v3(0, r, 0), o + d + v3(0, r, 0)], [r * 1.7, r, r, r * 1.6], b.lados(6, 4, 3), cor, base=True)


madeira = lambda seed=1, tom_=0.0: (lambda u, v, c, nn: mistura(mistura('PlankDark', 'DeadWood', 0.35 + 0.45 * sorte(round(c[0] * 7), round(c[1] * 5), round(c[2] * 7), seed)), 'CavernMossDark', 0.35 * sobe(0.6, 1.0, nn[1]) + tom_))
ferro = lambda seed=1: (lambda u, v, c, nn: mistura('MetalDark', 'Rust', 0.25 + 0.6 * sorte(round(c[0] * 6), round(c[1] * 6), round(c[2] * 6), seed)))


def caixa(b, c, s, cor, giro=(0, 0, 0), topo=1.0, brilho=0.0, lume=None):
    with b.em(c, *giro):
        x, y, z = (q / 2 for q in s)
        e = min(x, y, z) * 0.16
        niveis_ = [(-y, 1.0, e), (-y + e, 1.0, 0), (y - e, topo, 0), (y, topo, e)] if b.nivel == 0 and e > 0.006 else [(-y, 1.0, 0), (y, topo, 0)]
        q = [[b.ponto((sx * (x * f - k), yy, sz * (z * f - k))) for sx, sz in ((1, 1), (-1, 1), (-1, -1), (1, -1))] for yy, f, k in niveis_]
        b.liga(q, cor, brilho, lume)
        b.tampa(q[0], cor, brilho, lume, True)
        b.tampa(q[-1], cor, brilho, lume)


def roda(b, c, r, seed=1, eixo=(1, 0, 0)):
    n = b.lados(12, 8, 6)
    f = ferro(seed)
    with b.em(c, eixo=eixo):
        rodas = [b.anel((v3(0, y, 0), v3(1, 0, 0), v3(0, 0, 1), v3(0, 1, 0)), r * k, n) for y, k in ((-0.06, 0.9), (-0.045, 1.0), (0.02, 1.0), (0.02, 1.18), (0.05, 1.18), (0.05, 0.6))]
        b.liga(rodas, f)
        b.tampa(rodas[0], f, 0.0, None, True)
        b.tampa(rodas[-1], f)


def carrinho(b, seed=1, tombado_=False, carga='ciano'):
    b.lume = gemas[carga]['lume']
    giro = (12, 0, 74) if tombado_ else (0, 0, 0)
    with b.em((0, 0.62 if tombado_ else 0.0, 0), *giro):
        base = 0.0 if not tombado_ else -0.75
        f = ferro(seed)
        for z in (-0.52, 0.52):
            for x in (-0.44, 0.44): roda(b, (x, base + 0.2, z), 0.19, seed + round(z * 2 + x), (1, 0, 0) if x > 0 else (-1, 0, 0))
            b.tubo([(-0.46, base + 0.2, z), (0.46, base + 0.2, z)], 0.035, 5, 'MetalDark')
        for x in (-0.3, 0.3): caixa(b, (x, base + 0.33, 0), (0.12, 0.12, 1.7), f)
        w0, w1, z0, z1, y0, y1 = 0.36, 0.56, 0.62, 0.86, base + 0.4, base + 1.12
        m = lambda w, z, y: [b.ponto((sx * w, y, sz * z)) for sx, sz in ((1, 1), (-1, 1), (-1, -1), (1, -1))]
        fora_ = [m(w0, z0, y0), m(w1, z1, y1), m(w1 + 0.04, z1 + 0.04, y1), m(w1 + 0.04, z1 + 0.04, y1 + 0.07), m(w1 - 0.05, z1 - 0.05, y1 + 0.07), m(w0 - 0.02, z0 - 0.02, y0 + 0.08)]
        b.liga(fora_, lambda u, v, c, nn: mistura('MetalPlateDark', 'Rust', 0.2 + 0.65 * sorte(round(v * 4), round(u * 9), round(c[0] * 4), seed)))
        b.tampa(fora_[0], f, 0.0, None, True)
        b.tampa(fora_[-1], 'MetalDark')
        if b.nivel < 2:
            for z in (-0.45, 0.0, 0.45):
                for x in (-1, 1): caixa(b, (x * 0.475, base + 0.76, z), (0.05, 0.7, 0.07), 'MetalDark', (0, 0, -15 * x))
        if not tombado_:
            for k in range(b.lados(8, 5, 3)):
                a = k * ouro + seed
                o = v3(math.cos(a) * 0.3, base + 1.0, math.sin(a) * 0.5) * v3(math.sqrt((k + 0.5) / 8), 1, math.sqrt((k + 0.5) / 8))
                b.pedra(o, (0.2, 0.15, 0.18), rocha(seed + k), seed + k, 7)
            for k in range(b.lados(8, 5, 3)):
                a = k * ouro + 1.2 + seed
                o = v3(math.cos(a) * 0.32 * math.sqrt(k / 8), base + 1.04, math.sin(a) * 0.55 * math.sqrt(k / 8))
                b.cristal(o, (math.cos(a) * 0.6, 1, math.sin(a) * 0.6), 0.34 + 0.3 * sorte(k, seed), 0.065, corGema(gemas[carga], k, seed), luzGema(k, seed, k % 3 == 0), None, 5, 0.35, 0, 0.12, k)
    if tombado_:
        for k in range(b.lados(10, 6, 3)):
            a = -0.2 + 0.9 * (sorte(k, seed) - 0.5) * 2
            r = 0.9 + 1.2 * sorte(k, seed, 2)
            o = v3(-math.cos(a) * r, 0.02, math.sin(a) * r)
            if k % 2: b.pedra(o + v3(0, 0.05, 0), (0.18, 0.12, 0.15), rocha(seed + k), seed + k, 7)
            else: b.cristal(o, (math.cos(k) * 1.4, 1, math.sin(k) * 1.4), 0.26 + 0.2 * sorte(k, 3), 0.055, corGema(gemas[carga], k, seed), luzGema(k, seed, k % 4 == 0), None, 5, 0.35, 0, 0.12, k)
    b.halo((0, 1.2, 0) if not tombado_ else (-1.0, 0.4, 0), 0.95, 0.5)
    b.casco([v3(x * w, y, z * d) for x in (-1, 1) for z in (-1, 1) for y, w, d in (((0.05, 0.45, 0.7), (1.15, 0.6, 0.9)) if not tombado_ else ((0.0, 0.75, 0.9), (1.05, 0.55, 0.85)))])
    b.info.update(tronco=0.95, copa=1.3 if not tombado_ else 2.0, luz=dict(raio=2.8, forca=0.45, tom=lumes.index(b.lume)))


def trilho(b, seed=1, L=4.0, quebrado=False):
    n = b.lados(7, 7, 4)
    for k in range(n):
        z = -L / 2 + L * (k + 0.5) / n
        if quebrado and k == n - 1: continue
        caixa(b, (0.05 * math.sin(k * 2.1 + seed), 0.03, z), (1.35, 0.13, 0.2), madeira(seed + k), (5 * math.sin(k * 1.7 + seed), 0, 0))
    for x in (-0.44, 0.44):
        pts = [(x, 0.15, -L / 2), (x, 0.15, L / 2)] if not quebrado else [(x, 0.15, -L / 2), (x, 0.15, L * 0.15), (x * (1.1 if x > 0 else 0.9), 0.3 if x > 0 else 0.17, L * 0.36), (x * 1.3, 0.75 if x > 0 else 0.1, L * 0.52)]
        linha = curva(pts, 2 if not quebrado else b.lados(7, 4, 3))
        b.tubo(linha, 0.052, 4, ferro(seed), fase=0.5, base=True, ref=(1, 0, 0))
    b.info.update(tronco=0.7, comprimento=L)


def escora(b, seed=1, W=2.5, H=2.75):
    m = madeira(seed)
    for x in (-1, 1):
        caixa(b, (x * W / 2, H / 2 - 0.35, 0), (0.27, H + 0.7, 0.27), m, (0, 0, 3.5 * x))
        b.casco([v3(x * W / 2 + sx * 0.15, y, sz * 0.15) for sx in (-1, 1) for sz in (-1, 1) for y in (-0.5, H)])
        caixa(b, (x * (W / 2 - 0.42), H - 0.42, 0), (0.15, 1.05, 0.15), m, (0, 0, 45 * x))
    caixa(b, (0, H + 0.02, 0), (W + 0.9, 0.3, 0.31), m, (0, 0, 1.2))
    b.casco([v3(sx * (W / 2 + 0.45), H + sy * 0.15, sz * 0.15) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)])
    lanterna(b, seed, (W * 0.22, H - 0.18, 0), 0.4)
    b.info.update(tronco=round(W / 2 + 0.3, 2), copa=round(W / 2 + 0.5, 2))


def lanterna(b, seed=1, onde=(0, 0, 0), corda=0.3, s=1.0):
    b.lume = 'TorchGlow'
    with b.em(onde, 0, 0, 0, s):
        if corda: b.fita([(0, 0.02, 0), (0, -corda, 0)], 0.02, 'MetalDark', 0.0, None, (0, 0, 1), True)
        y = -corda
        n = b.lados(6, 5, 4)
        disco_ = lambda yy, r: b.anel((v3(0, yy, 0), v3(1, 0, 0), v3(0, 0, 1), v3(0, 1, 0)), r, n)
        teto = [disco_(y - 0.11, 0.15), disco_(y - 0.03, 0.07)]
        b.liga(teto, 'MetalDark')
        b.tampa(teto[1], 'MetalDark')
        b.tampa(teto[0], 'MetalDark', 0.0, None, True)
        vidro = [disco_(y - 0.33, 0.085), disco_(y - 0.22, 0.115), disco_(y - 0.11, 0.09)]
        b.liga(vidro, mistura('Flash', 'TorchGlow', 0.45), 1.0, 'TorchGlow')
        pe = [disco_(y - 0.4, 0.12), disco_(y - 0.33, 0.115)]
        b.liga(pe, 'MetalDark')
        b.tampa(pe[0], 'MetalDark', 0.0, None, True)
        b.tampa(pe[1], 'MetalDark')
        if b.nivel == 0:
            for k in range(4):
                a = math.tau * (k + 0.5) / 4
                b.fita([(math.cos(a) * 0.1, y - 0.33, math.sin(a) * 0.1), (math.cos(a) * 0.132, y - 0.22, math.sin(a) * 0.132), (math.cos(a) * 0.1, y - 0.11, math.sin(a) * 0.1)], 0.018, 'MetalDark', 0.0, None, v3(math.cos(a), 0, math.sin(a)), True)
        b.halo((0, y - 0.22, 0), 1.35, 0.95, 'TorchGlow')
    b.info.update(luz=dict(raio=5.6, forca=0.85, tom=lumes.index('TorchGlow')))


def poste(b, seed=1, H=2.7):
    m = madeira(seed)
    caixa(b, (0, H / 2 - 0.3, 0), (0.15, H + 0.6, 0.15), m, (0, 0, 2.5))
    caixa(b, (0.33, H - 0.18, 0), (0.85, 0.11, 0.11), m, (0, 0, -3))
    caixa(b, (0.2, H - 0.42, 0), (0.09, 0.52, 0.09), m, (0, 0, -42))
    lanterna(b, seed, (0.66, H - 0.24, 0), 0.16)
    for k in range(b.lados(4, 3, 2)): b.pedra((math.cos(k * 1.7) * 0.24, 0.04, math.sin(k * 1.7) * 0.24), (0.2, 0.15, 0.17), rocha(seed + k, musgo=0.6), seed + k, 7)
    b.casco([v3(x * 0.1, y, z * 0.1) for x in (-1, 1) for z in (-1, 1) for y in (-0.3, H)])
    b.info.update(tronco=0.35, copa=0.9)


def barril(b, c=(0, 0, 0), s=1.0, seed=1, giro=(0, 0, 0)):
    n = b.lados(11, 8, 6)
    m = madeira(seed)
    with b.em(c, *giro, escala=s):
        perfil = [(0.0, 0.29), (0.13, 0.345), (0.45, 0.385), (0.77, 0.345), (0.9, 0.29)] if b.nivel < 2 else [(0, 0.3), (0.45, 0.385), (0.9, 0.3)]
        an = lambda y, r: b.anel((v3(0, y, 0), v3(1, 0, 0), v3(0, 0, 1), v3(0, 1, 0)), r, n)
        rodas = [an(y, r) for y, r in perfil]
        b.liga(rodas, m)
        b.tampa(rodas[0], m, 0.0, None, True)
        b.tampa(rodas[-1], m)
        if b.nivel == 0:
            for y0, y1, r0, r1 in ((0.12, 0.2, 0.35, 0.366), (0.7, 0.78, 0.366, 0.35)): b.liga([an(y0, r0), an(y1, r1)], ferro(seed))
        b.casco([v3(math.cos(math.tau * i / 7) * 0.37, y, math.sin(math.tau * i / 7) * 0.37) for i in range(7) for y in (0, 0.9)])


def picareta(b, a, d, seed=1, pa=False):
    a, d = v3(a), v3(d)
    b.tubo([a, a + d], 0.028, 5, madeira(seed), base=True)
    t = uni(d)
    lado = uni(np.cross(t, v3(0, 1, 0.2)))
    p = a + d * 0.95
    if pa: b.face([p - lado * 0.13, p + lado * 0.13, p + lado * 0.11 + t * 0.32, p + t * 0.4, p - lado * 0.11 + t * 0.32], ferro(seed), dupla=True)
    else: b.tubo([p - lado * 0.42 - t * 0.13, p - lado * 0.18, p + lado * 0.18, p + lado * 0.42 - t * 0.13], [0.01, 0.045, 0.045, 0.01], 4, ferro(seed), base=True)


def acampaMina(b, seed=1, tipo='caixas'):
    b.lume = 'TorchGlow'
    m = madeira(seed)
    if tipo == 'caixas':
        for c, s, g in (((0, 0.36, 0), (1.05, 0.72, 0.8), 8), ((1.05, 0.3, 0.3), (0.78, 0.6, 0.66), -22), ((0.12, 1.0, 0.05), (0.78, 0.52, 0.62), -12)):
            caixa(b, c, s, m, (g, 0, 0))
            if b.nivel == 0:
                for k in (-1, 1): caixa(b, (c[0], c[1] + k * s[1] * 0.36, c[2]), (s[0] * 1.03, s[1] * 0.13, s[2] * 1.03), mistura('PlankDark', 'BarkDark', 0.4), (g, 0, 0))
            b.casco([v3(c) + gira(v3(sx * s[0] / 2, sy * s[1] / 2, sz * s[2] / 2), (0, 1, 0), g) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)])
        barril(b, (-0.95, 0, 0.25), 0.95, seed)
        picareta(b, (0.95, 0.0, -0.62), (-0.18, 1.05, 0.3), seed)
        lanterna(b, seed, (0.12, 1.68, 0.05), 0.0, 1.05)
    else:
        barril(b, (0, 0, 0), 1.0, seed)
        barril(b, (0.8, 0, 0.32), 0.92, seed + 2)
        barril(b, (0.1, 0.34, 1.05), 0.95, seed + 4, (30, 90, 0))
        picareta(b, (-0.62, 0.0, 0.25), (0.28, 1.05, -0.12), seed)
        picareta(b, (-0.5, 0.0, 0.5), (0.2, 0.95, -0.3), seed + 1, True)
        lanterna(b, seed, (0, 1.31, 0), 0.0, 1.05)
    b.info.update(tronco=1.35, copa=1.7)


modelosRestos = {
    'cranio_a': (cranio, dict(s=1.15), dict()),
    'costela_a': (costela, dict(), dict()),
    'costela_b': (costela, dict(seed=4, H=4.6, W=2.1, quebra=0.5), dict()),
    'costela_c': (costela, dict(seed=7, H=3.4, W=1.55), dict()),
    'vertebra_a': (vertebra, dict(), dict()),
    'vertebra_b': (vertebra, dict(seed=5, onde=(0, 0.3, 0), s=0.7), dict()),
    'ossinhos_a': (ossinhos, dict(), dict(niveis=(0, 1))),
    'carrinho_a': (carrinho, dict(), dict()),
    'carrinho_b': (carrinho, dict(seed=6, tombado_=True, carga='rosa'), dict()),
    'trilho_a': (trilho, dict(), dict()),
    'trilho_b': (trilho, dict(seed=5, quebrado=True), dict()),
    'escora_a': (escora, dict(), dict()),
    'poste_a': (poste, dict(), dict()),
    'caixas_a': (acampaMina, dict(), dict()),
    'barris_a': (acampaMina, dict(seed=5, tipo='barris'), dict()),
}


if __name__ == '__main__':
    alvo = pedido()
    modelos.clear()
    modelos.update(modelosRestos)
    lista = [n for n in modelos if not alvo or any(n.startswith(a) for a in alvo)]
    modela(lista)
    fotos(lista, 'o', 150.0)
    if 'cranio_a' in feitos and 'costela_a' in feitos and comFoto:
        cena()
        objeto('cranio_a', 'perto', (0, 0, -7.2), 180)
        for k, n in enumerate(('costela_c', 'costela_a', 'costela_a', 'costela_a', 'costela_b', 'costela_c')): objeto(n, 'perto', (0.25 * math.sin(k), 0, -1.8 + 2.1 * k), 180, 1.0 - 0.03 * k)
        for k in range(4): objeto('vertebra_b' if k > 1 else 'vertebra_a', 'perto', (0.5 * math.sin(k * 0.8), 0, 11.5 + 1.5 * k), 180, 1 - 0.12 * k)
        gente(-3.4, -6.5)
        foto('shots/o_ossada.png', (-9.5, 2.6, -14), (0, 2.2, 1.5), 52, (1300, 760))
