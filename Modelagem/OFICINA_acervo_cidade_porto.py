from OFICINA_acervo_vila_kit import *
from ABISMO_marcenaria import escrita, medida_texto
from OFICINA_acervo_ferragem import Fina, refaz, ordena, paraf, parafs, quatro, argolaCano, chapaR, onda, despeja, cacos, cabecaRefletor, inox, redondo

chamas = {'p_poste_rua': (0, 6.55, 1.75), 'p_poste_praca': (0, 3.1, 0.32), 'p_ponto_onibus': (0, 2.3, 0.1), 'p_orelhao': (0, 2.02, 0.12), 'p_refletor_cais': (0, 8.3, 0.75)}
cinza, claro, escuro = 'Concrete', 'CastleStoneLight', 'ConcreteDark'


def coisa(nome, *medidas, **op): return peca('p_' + nome, *medidas, **op)


def folhaDupla(k, pts, cor): k.face(pts, cor, both=True)


def fronde(k, base, giro, comp, sobe, cai, cor, cor2, n=9, larg=0.62):
    g = math.radians(giro)
    d, lado = Vector((math.sin(g), 0, math.cos(g))), Vector((math.cos(g), 0, -math.sin(g)))
    p = lambda t: Vector(base) + d * comp * t * (1 - 0.12 * t * t) + Vector((0, sobe * math.sin(min(1.0, t * 1.25) * math.pi * 0.62) - cai * t ** 2.4, 0))
    k.path([p(i / 5) for i in range(6)], [0.05, 0.04, 0.032, 0.024, 0.016, 0.006], 4, 'JungleGrassDark', (False, False), False)
    for i in range(n):
        t = 0.1 + 0.86 * i / (n - 1)
        a, c = p(t), p(min(1.0, t + 0.115))
        w = larg * math.sin(math.pi * min(0.97, 0.18 + 0.78 * t)) ** 0.7
        for s in (-1, 1):
            ponta = p(min(1.0, t + 0.16)) + lado * s * w + Vector((0, -0.3 * w - 0.16 * t, 0))
            folhaDupla(k, [a, c, ponta], cor if (i + (s > 0)) % 3 else cor2)


@coisa('coqueiro', 0.6, 0.6, 7.6, solido=[(-0.2, 0, -0.2, 0.2, 5.5, 0.2)], variantes=4, familia='rua')
def coqueiro(b, i, alto=None):
    k, rng = b.k, random.Random(40 + i)
    h, entorta, giro = alto or (6.6, 7.6, 5.6, 8.4)[i], (0.9, 1.5, 0.5, 1.2)[i], rng.uniform(0, math.tau)
    p = lambda t: Vector((math.sin(giro) * entorta * t * t, h * t, math.cos(giro) * entorta * t * t))
    n = 11
    aneis = []
    for q in range(n):
        for t, r in ((q / n, 0.155), ((q + 0.86) / n, 0.185)):
            c, raio_ = p(t), r * (1.5 - 0.65 * min(1, t * 6)) * (1 - 0.32 * t)
            aneis.append([c + Vector((math.cos(math.tau * j / 7) * raio_, 0, math.sin(math.tau * j / 7) * raio_)) for j in range(7)])
    k.rings(aneis, lambda a, _: 'BarkGray' if a % 2 == 0 else 'BarkDark', smooth=False)
    topo = p(1.0)
    m = (10, 11, 9, 11)[i]
    for q in range(m): fronde(k, topo + Vector((0, -0.05, 0)), 360 * q / m + rng.uniform(-12, 12), rng.uniform(2.5, 3.2), rng.uniform(0.5, 1.25), rng.uniform(1.5, 2.6), 'PalmLeaf', 'JungleLeafLight')
    for q in range(3): fronde(k, topo, 120 * q + 30, 1.6, 1.7, 0.2, 'JungleLeafLight', 'PalmLeaf', 6, 0.4)
    fronde(k, topo - Vector((0, 0.12, 0)), giro * 57 + 90, 2.2, 0.0, 3.0, 'HayDark', 'Hay', 7, 0.45)
    for q in range(5): k.blob(topo + Vector((math.cos(q * 1.26) * 0.24, -0.22 - 0.05 * (q % 2), math.sin(q * 1.26) * 0.24)), 0.13, ('JungleGrass', 'BarkLight', 'JungleGrassDark')[q % 3], 0, 0, q)


def copa(k, c, r, cores, semente, n=11):
    rng = random.Random(semente)
    for i in range(n):
        a, e = i * 2.39996, math.asin(max(-0.35, 1 - 1.3 * (i + 0.5) / n))
        p = Vector((math.cos(a) * math.cos(e), math.sin(e) * 0.72, math.sin(a) * math.cos(e))) * r * 0.62 * rng.uniform(0.85, 1.12)
        q = r * rng.uniform(0.36, 0.47)
        cor = cores[i % (len(cores) - 1)]
        k.blob((c[0] + p.x, c[1] + p.y, c[2] + p.z), (q * 1.1, q * 0.86, q * 1.1), lambda d, cor=cor: cor if d.y > -0.2 else cores[-1], 1 if i < 3 else 0, 0.16, semente * 9 + i)
        for _ in range(7):
            d = Vector((rng.uniform(-1, 1), rng.uniform(-0.6, 1), rng.uniform(-1, 1))).normalized()
            if d.dot(p) < 0: d = -d
            m, lado = Vector(c) + p + Vector((d.x * 1.1, d.y * 0.86, d.z * 1.1)) * q * 0.93, d.cross(Vector((0, 1, 0.2))).normalized()
            s, cai = rng.uniform(0.2, 0.34), d + Vector((0, -0.35, 0))
            folhaDupla(k, [m - lado * s * 0.42, m + cai * s * 0.55 - lado * s * 0.1, m + cai * s, m + lado * s * 0.42], rng.choice(cores[:-1]))


@coisa('arvore_rua', 1.0, 1.0, 6.2, solido=[(-0.24, 0, -0.24, 0.24, 3.0, 0.24)], variantes=4, familia='rua')
def arvoreRua(b, i, r=1.0):
    k, rng = b.k, random.Random(70 + i)
    cores = (('LeafLight', 'LeafMid', 'LeafMid', 'LeafDark'), ('BlossomYellow', 'BlossomYellow', 'BlossomYellowDark'), ('LeafMid', 'BushGreen', 'LeafDark'), ('BlossomPink', 'BlossomPink', 'BlossomPinkDark'))[i]
    h = 3.0 * r + rng.uniform(0, 0.4)
    k.path([(0, -0.1, 0), (0.05, h * 0.35, 0.03), (-0.04, h * 0.7, 0.06), (0.03, h, 0)], [0.27, 0.19, 0.17, 0.15], 7, 'BarkGray' if i % 2 else 'BarkDark')
    for a, y, c in ((0.4, 0.62, 1.25), (2.5, 0.7, 1.35), (4.4, 0.76, 1.15)): k.path([(0, h * y, 0.04), (math.cos(a) * c * 0.6, h * y + 0.6, math.sin(a) * c * 0.6), (math.cos(a) * c, h + 0.55, math.sin(a) * c)], [0.11, 0.085, 0.05], 5, 'BarkGray' if i % 2 else 'BarkDark', (False, True))
    copa(k, (0, h + 1.15, 0), 2.0 * r, cores, 5 + i)


@coisa('canteiro_arvore', 1.7, 1.7, 0.3, solido=[(-0.85, 0, -0.85, 0.85, 0.24, -0.65), (-0.85, 0, 0.65, 0.85, 0.24, 0.85), (-0.85, 0, -0.65, -0.65, 0.24, 0.65), (0.65, 0, -0.65, 0.85, 0.24, 0.65)], familia='rua')
def canteiroArvore(b):
    k = b.k
    for s in (-1, 1):
        cx(k, 0, 0, s * 0.75, 1.7, 0.26, 0.2, claro, 'b')
        cx(k, s * 0.75, 0, 0, 0.2, 0.26, 1.3, claro, 'btf')
    k.quad((-0.66, 0.17, -0.66), (-0.66, 0.17, 0.66), (0.66, 0.17, 0.66), (0.66, 0.17, -0.66), 'Soil')
    rng = random.Random(3)
    for i in range(9):
        x, z = rng.uniform(-0.55, 0.55), rng.uniform(-0.55, 0.55)
        if math.hypot(x, z) > 0.32: b.d.blob((x, 0.22, z), (0.14, 0.09, 0.14), ('JungleGrass', 'BushGreen', 'JungleGrassDark')[i % 3], 0, 0.2, i)


@refaz('p_poste_rua', 0.60, 4.24, 7.62, 'poste de concreto com luminária, cruzetas, isoladores e, na segunda variante, transformador', fora=True, centra='', solido=[(-0.14, 0, -0.14, 0.14, 7.4, 0.14)], pegada=(-0.22, 0, -0.22, 0.22, 7.6, 0.22), variantes=2, familia='rua')
def posteRua(p, rng, i, luz=True):
    raio = lambda y: 0.17 - 0.0085 * y
    p.torno([(0.2, 0), (0.2, 0.09), (0.185, 0.12), (raio(0.12), 0.13), (raio(3), 3), (raio(7.42), 7.42), (raio(7.42) - 0.02, 7.45)], 'Concrete', 12, tampas=(False, True))
    for y in (1.66, 5.86, 6.02): p.torno([(raio(y) + 0.006, y), (raio(y) + 0.006, y + 0.045)], 'SteelGrayDark', 12, em='d')
    chapaR(p, 0, 1.92, raio(1.9) - 0.006, 0.13, 0.012, 0.2, 0.012, 'Hazard', 0.002, 2, 'd', 'z', False)
    p.texto('%d' % (214 + i * 37), (0, 1.95, raio(1.9) + 0.0085), 0.055, 'Rubber', em='d')
    p.bloco(-0.04, 1.85, raio(1.9) + 0.005, 0.04, 1.875, raio(1.9) + 0.008, 'Rubber', em='d')
    for q in range(7):
        y, s = 3.0 + q * 0.38, 1 if q % 2 else -1
        p.cano([(s * (raio(y) - 0.02), y, 0), (s * (raio(y) + 0.13), y, 0), (s * (raio(y) + 0.13), y + 0.03, 0)], 0.011, 'SteelGrayDark', 5, em='d')
    p.cano([(-0.05, 0, -raio(0) - 0.018), (-0.05, 2.0, -raio(2) - 0.02), (-0.04, 5.6, -raio(5.6) - 0.012)], 0.022, 'SteelGrayLight', 6)
    for y in (7.0, 6.4):
        r = raio(y)
        p.bloco(-0.05, y - 0.055, -0.86, 0.05, y + 0.055, 0.86, 'WoodDark', 0.014)
        for z in (-0.82, 0.82): p.bloco(-0.053, y - 0.058, z - 0.012, 0.053, y + 0.058, z + 0.012, 'SteelGrayDark', em='d')
        for x in (-1, 1):
            p.bloco(*ordena(x * 0.05, x * (r + 0.014))[:1], y - 0.075, -r * 0.75, ordena(x * 0.05, x * (r + 0.014))[1], y + 0.075, r * 0.75, 'SteelGrayDark', 0.006)
            for z in (-0.04, 0.04): paraf(p, x * (r + 0.014), y, z, 0.014, inox, 'x', x)
        for s in (-1, 1):
            p.barra((0.058, y - 0.02, s * 0.5), (0.058, y - 0.36, s * raio(y - 0.36) * 0.6), 0.008, 0.035, 'SteelGrayDark')
            for z in (0.72, 0.36):
                p.torno([(0.011, y + 0.04), (0.011, y + 0.17)], 'SteelGrayDark', 6, (0, 0, s * z), em='d')
                p.torno([(0.03, y + 0.115), (0.052, y + 0.125), (0.05, y + 0.165), (0.03, y + 0.185), (0.044, y + 0.21), (0.042, y + 0.24), (0.022, y + 0.258), (0.022, y + 0.285), (0.034, y + 0.3), (0.028, y + 0.33), (0.01, y + 0.34)], 'Leather', 10, (0, 0, s * z))
    if luz:
        for y in (5.84, 6.02): p.torno([(0.0, 0), (0.028, 0), (0.028, raio(y) + 0.04)][1:], 'SteelGrayDark', 8, (0, y, 0), 'z')
        p.cano([(0, 5.72, raio(5.8) + 0.035), (0, 6.14, raio(6.1) + 0.035), (0, 6.56, 0.42), (0, 6.76, 0.9), (0, 6.8, 1.42)], 0.034, 'SteelGrayLight', 8, 0.16)
        p.cano([(0, 6.18, raio(6.2)), (0, 6.66, 0.7)], 0.011, 'SteelGrayDark', 5, em='d')
        casca = lambda z, w, a, c: [(math.cos(math.tau * (q + 0.5) / 12) * w, 6.77 + (a if math.sin(math.tau * (q + 0.5) / 12) > 0 else c) * math.sin(math.tau * (q + 0.5) / 12), z) for q in range(12)]
        p.aneis([casca(1.32, 0.045, 0.045, 0.045), casca(1.42, 0.06, 0.06, 0.055), casca(1.5, 0.12, 0.085, 0.05), casca(1.68, 0.165, 0.1, 0.05), casca(1.9, 0.165, 0.09, 0.05), casca(2.04, 0.12, 0.06, 0.045), casca(2.11, 0.05, 0.02, 0.025)], 'SteelGrayDark', liso=True)
        fundo = lambda y, e: [(math.cos(math.tau * (q + 0.5) / 12) * 0.13 * e, y, 1.79 + math.sin(math.tau * (q + 0.5) / 12) * 0.21 * e) for q in range(12)]
        p.aneis([fundo(6.755, 1.0), fundo(6.715, 1.0), fundo(6.675, 0.8), fundo(6.655, 0.4)], 'Flash', liso=True, em='g')
        p.torno([(0.03, 6.85), (0.03, 6.91), (0.02, 6.925)], 'BossReserved02', 8, (0, 0, 1.58), em='d')
        p.bloco(-0.13, 6.79, 1.6, 0.13, 6.8, 1.612, 'MetalLight', em='d')
    if i:
        x, y = 0.0, 4.72
        with p.frame(0, 0, 0, 180):
            z = 0.42
            for v in (0.18, 0.62):
                p.bloco(-0.05, y + v, raio(y) - 0.02, 0.05, y + v + 0.07, z - 0.2, 'SteelGrayDark', 0.008)
                p.torno([(raio(y + v) + 0.008, y + v), (raio(y + v) + 0.008, y + v + 0.07)], 'SteelGrayDark', 12)
            p.torno([(0.2, y), (0.225, y + 0.03), (0.225, y + 0.8), (0.24, y + 0.81), (0.24, y + 0.84), (0.2, y + 0.88), (0.08, y + 0.93)], 'SteelGrayLight', 16, (0, 0, z))
            for q in range(9):
                a = math.radians(-120 + q * 30)
                with p.frame(0, 0, z, math.degrees(a)): p.bloco(-0.006, y + 0.1, 0.21, 0.006, y + 0.7, 0.275, 'SteelGrayLight')
            for s in (-1, 0, 1):
                p.torno([(0.028, y + 0.86), (0.04, y + 0.92), (0.024, y + 0.95), (0.036, y + 0.98), (0.02, y + 1.01), (0.03, y + 1.04), (0.012, y + 1.08)], 'Leather', 8, (s * 0.12, 0, z))
                p.cano([(s * 0.12, y + 1.06, z), (s * 0.1, y + 1.3, z - 0.02), (s * 0.03, 6.36, 0.36)], 0.008, 'Rubber', 4, em='d')
            chapaR(p, 0, y + 0.45, z + 0.222, 0.12, 0.012, 0.08, 0.01, 'Hazard', 0.002, 1, 'd', 'z', False)


@refaz('p_poste_praca', 0.56, 0.52, 4.12, 'poste de praça de ferro fundido com lanterna sextavada', fora=True, centra='', solido=[(-0.12, 0, -0.12, 0.12, 4.0, 0.12)], familia='rua')
def postePraca(p, rng, i):
    cor, escuro_ = 'TrinitMid', 'TrinitDark'
    oito = lambda r, y: [(math.cos(math.tau * (q + 0.5) / 8) * r, y, math.sin(math.tau * (q + 0.5) / 8) * r) for q in range(8)]
    p.aneis([oito(0.25, 0), oito(0.25, 0.07), oito(0.225, 0.1), oito(0.2, 0.12), oito(0.17, 0.46), oito(0.19, 0.48), oito(0.19, 0.53), oito(0.13, 0.58)], cor)
    p.torno([(0.13, 0.57), (0.145, 0.61), (0.13, 0.65), (0.085, 0.7), (0.08, 0.78)], cor, 16)
    raia = lambda r, y: [(math.cos(math.tau * q / 24) * r * (1 if q % 2 else 0.86), y, math.sin(math.tau * q / 24) * r * (1 if q % 2 else 0.86)) for q in range(24)]
    p.aneis([raia(0.082, 0.76), raia(0.064, 2.86)], cor, (False, False))
    p.torno([(0.066, 2.84), (0.088, 2.87), (0.088, 2.91), (0.062, 2.95), (0.05, 3.08), (0.06, 3.12), (0.1, 3.17), (0.115, 3.2), (0.06, 3.24), (0.05, 3.32), (0.12, 3.4), (0.135, 3.43)], cor, 14)
    p.torno([(0.074, 1.76), (0.086, 1.78), (0.086, 1.82), (0.072, 1.84)], escuro_, 14)
    p.cano([(-0.25, 3.0, 0), (0.25, 3.0, 0)], 0.013, cor, 6)
    for s in (-1, 1): p.bola((s * 0.255, 3.0, 0), 0.024, cor, 0)
    seis = lambda r, y: [(math.cos(math.tau * q / 6) * r, y, math.sin(math.tau * q / 6) * r) for q in range(6)]
    p.aneis([seis(0.12, 3.42), seis(0.14, 3.44), seis(0.14, 3.465), seis(0.12, 3.475)], cor)
    p.aneis([seis(0.112, 3.47), seis(0.185, 3.83)], 'Flash', em='g')
    for a, c in zip(seis(0.124, 3.46), seis(0.199, 3.845)): p.barra(a, c, 0.018, 0.018, cor)
    p.aneis([seis(0.2, 3.825), seis(0.245, 3.835), seis(0.25, 3.86), seis(0.17, 3.93), seis(0.09, 3.985), seis(0.08, 4.0)], cor)
    p.torno([(0.07, 3.99), (0.075, 4.01), (0.045, 4.03), (0.022, 4.05), (0.03, 4.075), (0.008, 4.12)], cor, 10)
    for q in range(4): paraf(p, math.cos(math.tau * (q + 0.5) / 4) * 0.215, 0.1, math.sin(math.tau * (q + 0.5) / 4) * 0.215, 0.018, 'SteelGrayDark', 'y')
    p.bloco(-0.055, 0.2, 0.15, 0.055, 0.4, 0.186, escuro_, 0.008, em='d')


@refaz('p_banco_praca', 1.92, 0.76, 0.90, 'banco de praça de ripas com pés de ferro fundido', solido=[(-0.95, 0, -0.3, 0.95, 0.46, 0.3), (-0.95, 0.46, -0.34, 0.95, 0.86, -0.16)], centra='', frente=0.4, familia='rua', variantes=2)
def bancoPraca(p, rng, i):
    ferro_ = ('TrinitDark', 'MetalDark')[i]
    curva = [(0.27, 0.4), (0.2, 0.425), (0.08, 0.415), (-0.04, 0.4), (-0.15, 0.4), (-0.215, 0.44), (-0.245, 0.53), (-0.275, 0.66), (-0.315, 0.8), (-0.35, 0.88)]
    for x in (-0.76, 0, 0.76):
        p.cano([(x, y - 0.024, z) for z, y in curva], 0.021, ferro_, 8)
        p.cano([(x, 0.02, 0.27), (x, 0.13, 0.2), (x, 0.3, 0.22), (x, 0.385, 0.2)], [0.03, 0.022, 0.022, 0.026], ferro_, 8)
        p.cano([(x, 0.02, -0.29), (x, 0.13, -0.2), (x, 0.28, -0.19), (x, 0.4, -0.2)], [0.03, 0.022, 0.022, 0.026], ferro_, 8)
        p.cano([(x, 0.16, 0.2), (x, 0.25, 0.09), (x, 0.27, 0.0), (x, 0.25, -0.09), (x, 0.16, -0.2)], 0.015, ferro_, 6)
        argolaCano(p, (x, 0.33, 0.0), 0.05, 0.011, ferro_, 'x', 10, 5)
        for z in (0.28, -0.3): p.torno([(0.05, 0), (0.05, 0.015), (0.03, 0.028)], ferro_, 10, (x, 0, z))
        if x: p.cano([(x, 0.4, 0.24), (x, 0.54, 0.27), (x, 0.64, 0.24), (x, 0.65, 0.1), (x, 0.64, -0.1), (x, 0.62, -0.25)], [0.018, 0.018, 0.022, 0.026, 0.022, 0.018], ferro_, 8)
    tons = (('WoodLight', 'PlankLight'), ('PlankDark', 'WoodLight'))[i]
    pontos = [(0.25, 0.41, -12), (0.165, 0.42, 6), (0.08, 0.413, 6), (-0.005, 0.404, 4), (-0.09, 0.4, 0), (-0.236, 0.49, 104), (-0.258, 0.58, 105), (-0.283, 0.675, 107), (-0.315, 0.775, 110), (-0.345, 0.862, 112)]
    for q, (z, y, g) in enumerate(pontos):
        with p.frame(0, y, z, 0, -g if q < 5 else -g): p.bloco(-0.95, 0.0, -0.036 if q < 5 else -0.036, 0.95, 0.026, 0.036, tons[q % 2], 0.007)
        for x in (-0.76, 0, 0.76):
            with p.frame(x, y, z, 0, -g): paraf(p, 0, 0.026, 0, 0.01, 'Brass', 'y')


@refaz('p_banco_concreto', 1.8, 0.5, 0.46, 'banco de concreto com pés perfilados', centra='', frente=0.3, familia='rua', variantes=2)
def bancoConcreto(p, rng, i):
    for s in (-1, 1):
        p.prisma([(-0.19, 0), (0.19, 0), (0.19, 0.05), (0.14, 0.1), (0.12, 0.22), (0.15, 0.31), (0.2, 0.345), (0.2, 0.365), (-0.2, 0.365), (-0.2, 0.345), (-0.15, 0.31), (-0.12, 0.22), (-0.14, 0.1), (-0.19, 0.05)], 'x', s * 0.6 - 0.1, s * 0.6 + 0.1, 'Concrete', encolhe=0.012)
    perfil = lambda x, e=0.0: [(x, y, z) for z, y in ((-0.25 + e, 0.375 + e), (-0.235 + e, 0.36 + e), (0.235 - e, 0.36 + e), (0.25 - e, 0.375 + e), (0.25 - e, 0.435 - e), (0.225 - e, 0.46 - e), (0.1, 0.452 - e), (-0.1, 0.452 - e), (-0.225 + e, 0.46 - e), (-0.25 + e, 0.435 - e))]
    p.aneis([perfil(-0.9, 0.014), perfil(-0.886), perfil(0.886), perfil(0.9, 0.014)], 'CastleStoneLight' if i == 0 else 'Concrete')
    for x in (-0.3, 0.3): p.bloco(x - 0.004, 0.4, 0.2495, x + 0.004, 0.43, 0.2525, 'ConcreteDark', em='d')
    if i: p.bloco(-0.45, 0.4, 0.248, 0.45, 0.425, 0.256, 'LabTeal', em='d')


@coisa('jardineira', 2.2, 0.8, 0.95, solido=[(-1.1, 0, -0.4, 1.1, 0.5, 0.4)], variantes=3, familia='rua')
def jardineira(b, i):
    k, rng = b.m, random.Random(i + 2)
    k.rings([[(-1.0, 0, -0.32), (1.0, 0, -0.32), (1.0, 0, 0.32), (-1.0, 0, 0.32)], [(-1.1, 0.5, -0.4), (1.1, 0.5, -0.4), (1.1, 0.5, 0.4), (-1.1, 0.5, 0.4)], [(-1.0, 0.5, -0.3), (1.0, 0.5, -0.3), (1.0, 0.5, 0.3), (-1.0, 0.5, 0.3)], [(-1.0, 0.4, -0.3), (1.0, 0.4, -0.3), (1.0, 0.4, 0.3), (-1.0, 0.4, 0.3)]], lambda a, _: cinza if a < 2 else 'Soil', (False, True), False)
    flor = (('BlossomPink', 'White'), ('BlossomYellow', 'ClothOrange'), ('Red', 'BlossomPink'))[i]
    for q in range(11):
        x, z = -0.88 + q * 0.176, rng.uniform(-0.15, 0.15)
        h = rng.uniform(0.12, 0.2)
        k.blob((x, 0.46 + h * 0.6, z), (0.17, h, 0.17), ('BushGreen', 'LeafMid', 'JungleGrassDark')[q % 3], 0, 0.15, q)
        for _ in range(3): k.blob((x + rng.uniform(-0.12, 0.12), 0.46 + h * 1.55, z + rng.uniform(-0.13, 0.13)), 0.045, flor[q % 2], 0, 0, q)


@refaz('p_orelhao', 0.88, 0.90, 2.26, 'orelhão de fibra com telefone público', solido=[(-0.1, 0, -0.32, 0.1, 1.1, -0.12), (-0.4, 1.1, -0.38, 0.4, 2.2, 0.0)], centra='', frente=0.5, variantes=2, familia='rua')
def orelhao(p, rng, i):
    cor, borda = (('AirlinerOrange', 'JumpOrange'), ('LabTeal', 'AirlinerTeal'))[i]
    p.torno([(0.15, 0), (0.15, 0.025), (0.07, 0.05), (0.055, 0.09), (0.05, 1.2)], 'SteelGrayDark', 14, (0, 0, -0.24))
    for q in range(4): paraf(p, math.cos(math.tau * (q + 0.5) / 4) * 0.115, 0.032, -0.24 + math.sin(math.tau * (q + 0.5) / 4) * 0.115, 0.016, inox, 'y')
    n, cy = 22, 1.62
    def anel(prof, r, e=0.0):
        pts = []
        for q in range(n):
            a = math.tau * q / n
            u, v = math.cos(a), math.sin(a)
            recuo = 0.26 * max(0.0, -v) ** 1.5 * (1 - prof)
            z = 0.42 - 0.84 * prof - recuo
            pts.append((u * (0.43 * r - e), cy + v * ((0.62 if v > 0 else 0.53) * r - e), max(z, -0.42) if not e else max(z, -0.395)))
        return pts
    fora_ = [(0.0, 1.0), (0.2, 1.0), (0.42, 0.95), (0.62, 0.84), (0.8, 0.66), (0.93, 0.42), (1.0, 0.14)]
    p.aneis([anel(t, r, 0.026) for t, r in ((0.94, 0.4), (0.8, 0.64), (0.62, 0.83), (0.42, 0.945), (0.2, 1.0), (0.0, 0.998))] + [anel(t, r) for t, r in fora_], lambda a, q: 'EyeWhite' if a < 5 else borda if a == 5 else cor, liso=True)
    p.cano(anel(0.0, 0.985), 0.016, borda, 6, fechado=True)
    p.torno([(0.055, 1.16), (0.1, 1.19), (0.1, 1.215), (0.05, 1.23)], 'SteelGrayDark', 12, (0, 0, -0.24))
    with p.frame(0, 0, 0.1):
        p.bloco(-0.1, 1.42, -0.45, 0.1, 1.8, -0.22, 'SteelGrayDark')
        p.bloco(-0.185, 1.33, -0.27, 0.185, 1.9, -0.22, 'SteelGrayDark', 0.012)
        p.bloco(-0.16, 1.36, -0.24, 0.16, 1.87, -0.12, 'BossReserved03', 0.018)
        p.bloco(-0.145, 1.38, -0.125, 0.145, 1.85, -0.114, 'SteelGrayLight')
        p.bloco(-0.01, 1.74, -0.116, 0.12, 1.81, -0.109, 'CharLens')
        p.bloco(0.0, 1.762, -0.11, 0.09, 1.788, -0.1075, 'LightBladeGreen', em='g')
        for a in range(3):
            for c in range(4): p.bloco(0.0 + a * 0.042, 1.53 + c * 0.044, -0.116, 0.032 + a * 0.042, 1.564 + c * 0.044, -0.104, 'EyeWhite' if c or a == 1 else 'Hazard', em='d')
        p.bloco(-0.01, 1.42, -0.116, 0.12, 1.485, -0.105, 'CharLens', 0.0)
        p.bloco(0.045, 1.445, -0.107, 0.075, 1.45, -0.103, 'Hazard', em='d')
        p.bloco(-0.118, 1.76, -0.118, -0.058, 1.79, -0.075, 'Rubber', 0.006)
        p.bloco(-0.118, 1.545, -0.118, -0.058, 1.575, -0.075, 'Rubber', 0.006)
        p.cano([(-0.088, 1.5, -0.052), (-0.088, 1.545, -0.066), (-0.088, 1.67, -0.05), (-0.088, 1.795, -0.066), (-0.088, 1.84, -0.052)], [0.036, 0.034, 0.019, 0.034, 0.036], 'Rubber', 10)
        p.cano([(-0.088, 1.5, -0.056), (-0.09, 1.38, -0.05), (-0.05, 1.27, -0.06), (0.05, 1.26, -0.09), (0.11, 1.33, -0.12), (0.11, 1.385, -0.14)], 0.009, 'MetalLight', 6, 0.03)
    p.torno([(0.09, 2.115), (0.11, 2.15), (0.11, 2.2)], 'SteelGrayLight', 14, (0, 0, 0.1))
    p.torno([(0.04, 2.098), (0.085, 2.106), (0.09, 2.12)], 'Flash', 14, (0, 0, 0.1), em='g')


@refaz('p_ponto_onibus', 4.0, 1.74, 2.78, 'abrigo de ônibus com banco, vidro, mapa e letreiro', fora=True, centra='', solido=[(-1.95, 0, -0.75, 1.95, 2.6, -0.6), (-1.6, 0, -0.6, 1.6, 0.46, -0.15), (-2.0, 2.5, -0.85, 2.0, 2.75, 0.85)], frente=0.6, familia='rua')
def pontoOnibus(p, rng, i):
    cor, escuro_ = 'LabTeal', 'VerdigrisDark'
    for x in (-1.86, 0, 1.86):
        p.torno([(0.1, 0), (0.1, 0.025), (0.058, 0.04), (0.055, 0.06), (0.055, 2.4)], cor, 14, (x, 0, -0.68))
        p.prisma([(-0.7, 2.18), (-0.64, 2.18), (-0.3, 2.42), (0.72, 2.52), (0.72, 2.56), (-0.7, 2.46)], 'x', x - 0.03, x + 0.03, cor)
        for a in range(4): paraf(p, x + math.cos(math.tau * (a + 0.5) / 4) * 0.078, 0.025, -0.68 + math.sin(math.tau * (a + 0.5) / 4) * 0.078, 0.011, inox, 'y')
    perfil = lambda x: [(x, 2.47 + 0.16 * math.sin((z + 0.84) / 1.68 * math.pi * 0.62) + e, z) for e, zs in ((0, (-0.84, -0.5, -0.1, 0.3, 0.6, 0.82)), (0.045, (0.82, 0.6, 0.3, -0.1, -0.5, -0.84))) for z in zs]
    p.aneis([perfil(-2.0), perfil(2.0)], lambda a, q: 'EyeWhite' if q < 5 else cor if q in (5, 11) else 'PlasterSky', liso=False)
    for q in range(9):
        x = -1.98 + q * 0.495
        p.cano([(x, 2.52 + 0.16 * math.sin((z + 0.84) / 1.68 * math.pi * 0.62), z) for z in (-0.83, -0.5, -0.1, 0.3, 0.6, 0.81)], 0.014, 'SteelGrayLight', 5, em='d')
    p.cano([(-2.0, 2.5, -0.85), (2.0, 2.5, -0.85)], 0.032, escuro_, 8)
    p.cano([(-1.86, 2.48, -0.84), (-1.96, 2.3, -0.72), (-1.96, 0.06, -0.72)], 0.024, escuro_, 8, 0.08)
    for a, c in ((-1.8, -0.06), (0.06, 1.8)):
        m = (a + c) / 2
        chapaR(p, m, 0.72, -0.695, c - a, 0.026, 0.72, 0.03, 'EyeWhite', 0.005, 2, eixo='z')
        p.bloco(a + 0.05, 0.56, -0.668, c - 0.05, 0.6, -0.664, cor, em='d')
        chapaR(p, m, 1.68, -0.688, c - a, 0.012, 1.12, 0.03, 'Glass', 0.002, 2, 'v', 'z', False)
        for y in (1.115, 2.245): p.bloco(a - 0.02, y - 0.02, -0.7, c + 0.02, y + 0.02, -0.664, cor, 0.006)
    for x in (-1.3, 0, 1.3):
        p.prisma([(-0.6, 0.36), (-0.1, 0.38), (-0.1, 0.405), (-0.6, 0.405)], 'x', x - 0.025, x + 0.025, escuro_)
        p.cano([(x, 0, -0.3), (x, 0.38, -0.34)], [0.035, 0.028], escuro_, 8)
        p.torno([(0.07, 0), (0.07, 0.016)], escuro_, 12, (x, 0, -0.3), em='d')
        p.cano([(x, 0.39, -0.58), (x, 0.64, -0.55), (x, 0.66, -0.18), (x, 0.4, -0.14)], 0.016, inox, 8, 0.07)
    for q in range(4): p.bloco(-1.6, 0.4, -0.575 + q * 0.118, 1.6, 0.44, -0.475 + q * 0.118, 'WoodLight' if q % 2 else 'PlankLight', 0.009)
    for x in (-1.3, 0, 1.3): parafs(p, [(x + 0.05, 0.44, -0.525 + q * 0.118) for q in range(4)], 0.01, inox, 'y')
    chapaR(p, 1.4, 1.68, -0.68, 0.62, 0.065, 0.96, 0.03, 'SteelGrayDark', 0.008, 2, eixo='z')
    p.bloco(1.13, 1.24, -0.617, 1.67, 2.12, -0.612, 'Paper')
    p.bloco(1.16, 1.98, -0.613, 1.64, 2.09, -0.609, cor)
    p.texto('LINHAS', (1.4, 2.035, -0.607), 0.055, 'EyeWhite', em='d')
    for q, c in enumerate(('Red', 'BossReserved07', 'TrinitMid')): p.cano([(1.2 + q * 0.05, 1.3, -0.609 + q * 0.0055), (1.2 + q * 0.12, 1.55 + q * 0.05, -0.609 + q * 0.0055), (1.42 + q * 0.05, 1.7, -0.609 + q * 0.0055), (1.6, 1.62 + q * 0.12, -0.609 + q * 0.0055)], 0.006, c, 4, em='d')
    p.bloco(-1.3, 2.44, 0.02, 1.3, 2.52, 0.12, 'SteelGrayLight')
    p.bloco(-1.2, 2.415, 0.035, 1.2, 2.445, 0.105, 'Flash', em='g')
    for x in (-1.86, 0, 1.86): p.bloco(x - 0.04, 2.5, 0.68, x + 0.04, 2.6, 0.83, cor)
    chapaR(p, 0, 2.63, 0.81, 2.3, 0.05, 0.29, 0.04, cor, 0.008, 2, eixo='z')
    chapaR(p, 0, 2.63, 0.857, 2.22, 0.006, 0.22, 0.03, 'EyeWhite', 0.002, 2, eixo='z', liso=False)
    p.texto('PORTO COQUEIRO', (0.12, 2.63, 0.865), 0.12, 'BossReserved02', largura=1.7, em='d')
    chapaR(p, -0.96, 2.63, 0.861, 0.17, 0.005, 0.17, 0.03, 'BossReserved02', 0.001, 2, eixo='z', liso=False)
    p.bloco(-1.02, 2.585, 0.865, -0.9, 2.68, 0.868, 'EyeWhite', em='d')
    p.bloco(-1.01, 2.63, 0.867, -0.91, 2.665, 0.87, 'BossReserved02', em='d')


@refaz('p_lixeira_rua', 0.46, 0.54, 1.0, 'papeleira de rua no poste, com tampa e boca', centra='', familia='rua', variantes=3)
def lixeiraRua(p, rng, i):
    cor, escuro_ = (('AirlinerOrange', 'JumpOrange'), ('TrinitMid', 'TrinitDark'), ('BossReserved07', 'BossReserved02'))[i]
    p.torno([(0.1, 0), (0.1, 0.018), (0.036, 0.03), (0.03, 0.04), (0.03, 0.96), (0.018, 0.985)], 'SteelGrayDark', 12, (0, 0, -0.16))
    for q in range(4): paraf(p, math.cos(math.tau * (q + 0.5) / 4) * 0.07, 0.018, -0.16 + math.sin(math.tau * (q + 0.5) / 4) * 0.07, 0.011, inox, 'y')
    q4 = lambda w, d, y, z=0.05: [(a, y, z + c) for a, c in redondo(w, d, 0.07, 3)]
    p.aneis([q4(0.3, 0.24, 0.3), q4(0.33, 0.27, 0.315), q4(0.4, 0.33, 0.7), q4(0.425, 0.355, 0.705), q4(0.425, 0.355, 0.735), q4(0.385, 0.315, 0.735), q4(0.37, 0.3, 0.6)], lambda a, q: 'Rubber' if a >= 5 else escuro_ if a in (2, 3, 4) else cor, liso=False)
    for x in (-0.1, 0, 0.1): p.prisma([(0.18, 0.36), (0.1975, 0.36), (0.2195, 0.62), (0.2, 0.62)], 'x', x - 0.012, x + 0.012, escuro_, em='d')
    for s in (-1, 1): p.bloco(*ordena(s * 0.175, s * 0.2)[:1], 0.72, -0.1, ordena(s * 0.175, s * 0.2)[1], 0.86, 0.02, cor, 0.006)
    p.aneis([q4(0.43, 0.36, 0.85), q4(0.445, 0.375, 0.865), q4(0.43, 0.36, 0.9), q4(0.32, 0.25, 0.945), q4(0.14, 0.1, 0.96)], cor, liso=True)
    p.bloco(-0.17, 0.72, -0.13, 0.17, 0.87, -0.105, cor)
    for y in (0.42, 0.66): p.bloco(-0.05, y, -0.2, 0.05, y + 0.035, -0.08, 'SteelGrayDark', 0.006)
    with p.frame(0, 0.655, 0.203, 0, -4): p.texto('LIXO', (0, 0.0, 0.012), 0.05, 'EyeWhite', em='d')
    p.bola((0.06, 0.665, 0.07), 0.095, 'Paper', 1, em='d', liso=False, treme=0.18, seed=i + 2)
    p.bola((-0.08, 0.64, 0.02), 0.08, 'LogLight', 1, em='d', liso=False, treme=0.2, seed=i + 5)


def sacoAmarrado(p, x, z, r, h, cor, semente, giro=0, tomba=0):
    rng = random.Random(semente)
    n, fase, dobras_ = 20, rng.uniform(0, 6), rng.choice((5, 6, 7))
    def anel(t, raio, crista):
        pts = []
        for q in range(n):
            a = math.tau * q / n
            f = 1 + crista * math.sin(a * dobras_ + fase + t * 1.5) + 0.06 * math.sin(a * 2 + fase * 2) + 0.05 * math.sin(a * 3 + t * 5)
            pts.append((math.cos(a) * raio * f, t * h, math.sin(a) * raio * f))
        return pts
    with p.frame(x, 0, z, giro):
        niveis = ((0.0, 0.72, 0.03), (0.05, 0.9, 0.035), (0.2, 1.0, 0.03), (0.4, 0.98, 0.035), (0.6, 0.82, 0.06), (0.76, 0.54, 0.12), (0.87, 0.26, 0.2), (0.93, 0.13, 0.22), (0.965, 0.1, 0.1))
        p.aneis([anel(t, r * e, c) for t, e, c in niveis], cor, liso=True)
        p.cano([(math.cos(math.tau * q / 8) * r * 0.125, h * 0.955, math.sin(math.tau * q / 8) * r * 0.125) for q in range(8)], r * 0.035, 'Hazard' if semente % 2 else 'EyeWhite', 5, fechado=True)
        topo = lambda t, e: [(math.cos(math.tau * q / 10) * r * e * (1 + 0.3 * (q % 2)), h * t + 0.018 * (q % 3), math.sin(math.tau * q / 10) * r * e * (1 + 0.3 * (q % 2))) for q in range(10)]
        p.aneis([topo(0.96, 0.09), topo(1.04, 0.16), topo(1.12, 0.24), topo(1.07, 0.12)], cor, liso=False)


@refaz('p_saco_lixo', 0.98, 0.78, 0.58, 'sacos de lixo amarrados', familia='rua', centra='xz', variantes=3)
def sacoLixo(p, rng, i):
    cores = ('Black', 'EyeBlack', 'BossReserved05', 'Black')
    for q, (x, z, r, h) in enumerate(((-0.2, 0.04, 0.27, 0.48), (0.24, -0.08, 0.23, 0.42), (0.12, 0.24, 0.16, 0.28))[:3 if i else 2]): sacoAmarrado(p, x, z, r, h, cores[(q + i) % 4], q * 3 + i, 40 * q)
    if i == 1:
        with p.frame(0.34, 0, 0.27, 24): p.bloco(-0.09, 0, -0.07, 0.09, 0.15, 0.07, 'LogLight', 0.006)


@refaz('p_cacamba', 3.36, 1.82, 1.42, 'caçamba de entulho com alças de içar e carga', familia='rua', centra='', variantes=2, solido=[(-1.6, 0, -0.85, 1.6, 1.1, 0.85)])
def cacamba(p, rng, i):
    cor, escura = (('MechaYellow', 'DrillPaint'), ('BossReserved07', 'BossReserved02'))[i]
    for x in (-0.6, 0.6): p.bloco(x - 0.06, 0, -0.74, x + 0.06, 0.1, 0.74, 'SteelGrayDark', 0.01)
    casca = lambda y, e: [(s * (0.98 + 0.64 * (y - 0.09) / 1.01 - e), y, t * (0.8 - e)) for s, t in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    p.aneis([casca(0.09, 0), casca(1.1, 0), casca(1.1, 0.03), casca(0.4, 0.03)], cor, (True, False))
    for z in (-1, 1): p.cano([(-1.64, 1.1, z * 0.82), (1.64, 1.1, z * 0.82)], 0.042, cor, 10)
    for x in (-1, 1): p.cano([(x * 1.64, 1.1, -0.82), (x * 1.64, 1.1, 0.82)], 0.042, cor, 10)
    for z in (-1, 1):
        for x in (-0.75, 0, 0.75): p.aneis([[(x * f + a, y, z * (0.79 + e)) for a, e in ((-0.05, 0), (-0.035, 0.05), (0.035, 0.05), (0.05, 0))] for y, f in ((0.12, 0.82), (1.07, 1.1))], cor)
        for x in (-1.05, 1.05):
            p.torno([(0.05, 0.78 * z), (0.05, 0.86 * z), (0.075, 0.865 * z), (0.075, 0.885 * z)], 'SteelGrayDark', 12, (x, 0.82, 0), 'z')
            p.bloco(x - 0.1, 0.72, ordena(z * 0.79, z * 0.81)[0], x + 0.1, 0.92, ordena(z * 0.79, z * 0.81)[1], escura, 0.006)
        with p.frame(0, 0, 0, 0 if z > 0 else 180):
            chapaR(p, 0.375, 0.6, 0.795, 0.6, 0.012, 0.3, 0.02, 'EyeWhite', 0.003, 1, 'd', 'z', False)
            p.texto('ENTULHO', (0.375, 0.655, 0.81), 0.1, 'Rubber', em='d', largura=0.47)
            p.texto('555-0142', (0.375, 0.53, 0.81), 0.075, 'Red', em='d', largura=0.4)
            for x in (-0.6, -0.42, -0.24): p.prisma([(x, 0.52), (x + 0.09, 0.52), (x + 0.15, 0.68), (x + 0.06, 0.68)], 'z', 0.798, 0.803, 'Red', em='d')
    monte = lambda x, z: 1.0 + 0.24 * (1 - (x / 1.6) ** 2) * (1 - (z / 0.82) ** 2) + 0.035 * math.sin(x * 5.1 + i) * math.cos(z * 7.3)
    xs, zs = [-1.57 + 3.14 * q / 10 for q in range(11)], [-0.77 + 1.54 * q / 6 for q in range(7)]
    p.folha([[(x, monte(x, z), z) for z in zs] for x in xs][::-1], ('Scree', 'Soil')[i], 0.03, liso=False)
    lista = [(rng.uniform(-1.25, 1.25), 0, rng.uniform(-0.55, 0.55), rng.uniform(0.07, 0.17), rng.choice(('Concrete', 'ConcreteDark', 'Concrete', 'StoneDust'))) for _ in range(12)]
    cacos(p, rng, [(x, monte(x, z) + s * 0.12, z, s, c) for x, _, z, s, c in lista])
    for q in range(9):
        x, z = rng.uniform(-1.3, 1.3), rng.uniform(-0.55, 0.55)
        p.caixa((x, monte(x, z) + 0.03, z), (0.22, 0.075, 0.105), rng.choice(('Brick', 'Brick', 'RoofTile')), 0.008, (rng.uniform(0, 180), rng.uniform(-25, 25), rng.uniform(-20, 20)))
    for a, c in (((-1.2, 1.08, -0.4), (0.3, 1.4, 0.25)), ((-0.9, 1.1, 0.5), (0.5, 1.33, -0.3)), ((0.2, 1.12, 0.3), (1.5, 1.24, 0.5))): p.barra(a, c, 0.13, 0.026, rng.choice(('PlankLight', 'PlankDark', 'WoodLight')), 0.0)
    p.cano([(0.9, 1.05, -0.5), (1.1, 1.32, -0.35), (1.42, 1.36, -0.1)], 0.012, 'Rust', 5, 0.08, em='d')


@refaz('p_hidrante', 0.44, 0.42, 0.82, 'hidrante de coluna com bocas, porcas e correntes', centra='', familia='rua', variantes=2)
def hidrante(p, rng, i):
    cor, boca = (('Red', 'Brass'), ('Hazard', 'SteelGrayLight'))[i]
    p.torno([(0.17, 0), (0.17, 0.035), (0.105, 0.045), (0.1, 0.1), (0.16, 0.115), (0.16, 0.145), (0.105, 0.16), (0.1, 0.5), (0.115, 0.52), (0.155, 0.53), (0.155, 0.56), (0.13, 0.575), (0.125, 0.62), (0.1, 0.68), (0.06, 0.72), (0.04, 0.73)], cor, 18)
    for q in range(8):
        a = math.tau * (q + 0.5) / 8
        p.torno([(0.013, 0.14), (0.013, 0.16)], 'SteelGrayDark', 6, (math.cos(a) * 0.14, 0, math.sin(a) * 0.14), em='d', liso=False)
        p.torno([(0.012, 0.555), (0.012, 0.58)], 'SteelGrayDark', 6, (math.cos(a) * 0.143, 0, math.sin(a) * 0.143), em='d', liso=False)
        if q % 2 == 0: p.cano([(math.cos(a) * 0.126, 0.6, math.sin(a) * 0.126), (math.cos(a) * 0.1, 0.685, math.sin(a) * 0.1), (math.cos(a) * 0.05, 0.728, math.sin(a) * 0.05)], 0.009, cor, 5)
    p.torno([(0.042, 0.725), (0.042, 0.745), (0.03, 0.75)], cor, 12)
    p.torno([(0.032, 0.745), (0.03, 0.8), (0.022, 0.815)], boca, 5, liso=False)
    for s in (-1, 1):
        c = (0, 0.4, 0)
        p.torno([(0.058, s * 0.08), (0.058, s * 0.13), (0.072, s * 0.135), (0.072, s * 0.15)], cor, 14, c, 'x')
        p.torno([(0.062, s * 0.148), (0.064, s * 0.19), (0.05, s * 0.2)], boca, 14, c, 'x')
        p.torno([(0.024, s * 0.198), (0.022, s * 0.218)], boca, 5, c, 'x', liso=False)
        p.cano([(s * 0.17, 0.338, 0.01), (s * 0.15, 0.27, 0.03), (s * 0.125, 0.25, 0.04), (s * 0.095, 0.29, 0.05)], 0.0055, 'SteelGrayDark', 5, em='d')
    c = (0, 0.36, 0)
    p.torno([(0.075, 0.07), (0.075, 0.13), (0.092, 0.135), (0.092, 0.152)], cor, 16, c, 'z')
    p.torno([(0.082, 0.15), (0.084, 0.188), (0.068, 0.198)], boca, 16, c, 'z')
    p.torno([(0.026, 0.196), (0.024, 0.21)], boca, 5, c, 'z', liso=False)


@refaz('p_placa_rua', 0.88, 0.16, 2.76, 'placa de esquina com nome da rua dos dois lados', fora=True, centra='', solido=[(-0.05, 0, -0.05, 0.05, 2.7, 0.05)], familia='rua')
def placaRua(p, rng, i, rua='AVENIDA CENTRAL', outra=''):
    p.torno([(0.075, 0), (0.075, 0.03), (0.048, 0.05), (0.043, 0.06), (0.038, 2.68), (0.05, 2.69), (0.05, 2.71), (0.03, 2.735), (0.012, 2.76)], 'SteelGrayLight', 12)
    for y, t in ((2.53, rua), (2.25, outra)):
        if not t: continue
        chapaR(p, 0, y, -0.043, 0.88, 0.086, 0.25, 0.03, 'EyeWhite', 0.008, 2, eixo='z', liso=False)
        for s in (-1, 1):
            with p.frame(0, 0, 0, 0 if s > 0 else 180):
                chapaR(p, 0, y, 0.041, 0.85, 0.005, 0.22, 0.022, 'BossReserved02', 0.001, 2, eixo='z', liso=False)
                p.texto(t, (0, y + 0.018, 0.0475), 0.085, 'EyeWhite', largura=0.68, em='d')
                p.bloco(-0.3, y - 0.075, 0.045, 0.3, y - 0.067, 0.0475, 'EyeWhite', em='d')
                for x in (-0.395, 0.395): paraf(p, x, y, 0.046, 0.011, inox)
        for v in (-0.135, 0.125): p.torno([(0.048, y + v), (0.05, y + v + 0.005), (0.048, y + v + 0.012)], 'SteelGrayDark', 12)


@refaz('p_placa_pare', 0.66, 0.14, 2.52, 'placa de trânsito: PARE, 40 ou estacionamento', fora=True, centra='', solido=[(-0.05, 0, -0.05, 0.05, 2.5, 0.05)], variantes=3, familia='rua')
def placaPare(p, rng, i):
    p.torno([(0.066, 0), (0.066, 0.03), (0.04, 0.045), (0.036, 0.05), (0.034, 2.38), (0.02, 2.395)], 'SteelGrayLight', 12)
    n = (8, 24, 24)[i]
    giro = 0.5 if i == 0 else 0
    disco = lambda r: [(math.cos(math.tau * (q + giro) / n) * r, 2.18 + math.sin(math.tau * (q + giro) / n) * r) for q in range(n)]
    p.prisma(disco(0.33), 'z', 0.04, 0.052, 'SteelGrayLight')
    if i == 0:
        p.prisma(disco(0.328), 'z', 0.05, 0.0545, 'EyeWhite')
        p.prisma(disco(0.303), 'z', 0.054, 0.057, 'Red')
        p.texto('PARE', (0, 2.18, 0.0595), 0.19, 'EyeWhite', largura=0.47)
    else:
        p.prisma(disco(0.328), 'z', 0.05, 0.0545, 'Red')
        p.prisma(disco(0.262), 'z', 0.054, 0.057, 'EyeWhite')
        p.texto(('40', 'E')[i - 1], (0, 2.2 if i == 1 else 2.18, 0.0595), 0.22 if i == 1 else 0.28, 'Rubber', largura=0.36)
        if i == 1: p.texto('km/h', (0, 2.035, 0.0595), 0.06, 'Rubber', em='d')
    for y in (2.02, 2.34):
        p.bloco(-0.2, y - 0.018, 0.03, 0.2, y + 0.018, 0.042, 'SteelGrayDark')
        p.torno([(0.041, y - 0.018), (0.041, y + 0.018)], 'SteelGrayDark', 12, em='d')
    for x in (-0.045, 0.045): p.bloco(x - 0.012, 2.0, -0.012, x + 0.012, 2.36, 0.034, 'SteelGrayDark', em='d')


def caixaSinal(p, aceso=1):
    p.bloco(-0.16, 0, -0.1, 0.16, 0.98, 0.1, 'Rubber', 0.025)
    chapaR(p, 0, 0.49, 0.06, 0.44, 0.012, 1.12, 0.05, 'EyeWhite', 0.002, 2, 'd', 'z', False)
    chapaR(p, 0, 0.49, 0.068, 0.41, 0.012, 1.09, 0.045, 'Rubber', 0.002, 2, 'd', 'z', False)
    for q, cor in enumerate(('JungleGrassDark', 'BrassDark', 'RotFlesh')):
        c = (0, 0.18 + q * 0.31, 0)
        p.torno([(0.128, 0.085), (0.128, 0.115), (0.112, 0.12), (0.106, 0.105)], 'MetalDark', 16, c, 'z', (False, False))
        p.torno([(0.108, 0.1), (0.1, 0.118), (0.06, 0.135), (0.01, 0.141)], ('LightBladeGreen', 'HotSpark', 'LightBladeRed')[q] if q == aceso else cor, 14, c, 'z', em='g' if q == aceso else 'k')
        arco = lambda z, r: [(math.cos(math.radians(-25 + 230 * k / 10)) * r, c[1] + math.sin(math.radians(-25 + 230 * k / 10)) * r, z) for k in range(11)]
        p.folha([arco(0.1, 0.119), arco(0.24, 0.121)], 'Rubber', 0.008)


@refaz('p_semaforo', 0.90, 5.66, 5.56, 'semáforo de braço com dois focos de viseira', fora=True, centra='', solido=[(-0.1, 0, -0.1, 0.1, 5.2, 0.1)], pegada=(-0.22, 0, -0.22, 0.22, 5.4, 0.22), familia='rua')
def semaforo(p, rng, i):
    cor = 'MechaYellow'
    p.torno([(0.21, 0), (0.21, 0.025), (0.12, 0.03), (0.11, 0.1), (0.09, 0.14), (0.085, 1.2)], cor, 14)
    for q in range(3): p.torno([(0.0935, 0.3 + q * 0.36), (0.0935, 0.48 + q * 0.36)], 'Rubber', 14)
    p.torno([(0.085, 1.19), (0.07, 5.32), (0.075, 5.34), (0.075, 5.38), (0.02, 5.42)], cor, 14)
    for g in range(4): p.torno([(0.018, 0.02), (0.018, 0.045), (0.009, 0.05), (0.009, 0.07)], inox, 6, (math.cos(math.tau * (g + 0.5) / 4) * 0.165, 0, math.sin(math.tau * (g + 0.5) / 4) * 0.165), em='d', liso=False)
    p.bloco(-0.16, 1.32, -0.075, -0.075, 1.72, 0.075, 'SteelGrayLight', 0.012)
    p.torno([(0.012, -0.17), (0.012, -0.158)], 'Rubber', 8, (0, 1.52, 0.03), 'x', em='d')
    p.cano([(0, 5.0, 0), (0, 5.28, 0.32), (0, 5.4, 1.0), (0, 5.44, 2.72)], [0.058, 0.055, 0.05, 0.042], cor, 12, 0.25)
    p.torno([(0.05, 2.7), (0.05, 2.74), (0.02, 2.76)], cor, 12, (0, 5.44, 0), 'z')
    p.cano([(0, 5.36, 0.06), (0, 5.43, 0.9)], 0.012, inox, 5, em='d')
    for z in (2.52, 2.68): p.cano([(0, 5.44, z), (0, 5.16, z)], 0.016, 'SteelGrayDark', 8)
    p.bloco(-0.05, 5.15, 2.48, 0.05, 5.19, 2.72, 'SteelGrayDark', 0.006)
    with p.frame(0, 4.19, 2.6, -90): caixaSinal(p)
    with p.frame(0.2, 2.5, 0, 90): caixaSinal(p)
    for y in (2.62, 3.34):
        p.torno([(0.088, y - 0.03), (0.088, y + 0.03)], 'SteelGrayDark', 14)
        p.bloco(0.06, y - 0.025, -0.03, 0.12, y + 0.025, 0.03, 'SteelGrayDark')


def roda(k, x, y, z, r, w, murcha=False):
    k.torneia([(r * 0.62, -w / 2), (r * 0.95, -w / 2), (r, -w * 0.3), (r, w * 0.3), (r * 0.95, w / 2), (r * 0.62, w / 2), (r * 0.56, w * 0.32), (r * 0.2, w * 0.3)], lambda a, _: 'Rubber' if a < 5 else 'SteelGrayDark', 12, (x, y, z), 'x', (True, True), False)
    k.torneia([(r * 0.62, -w / 2 - 0.004), (r * 0.5, -w / 2 - 0.02)], 'SteelGrayDark', 10, (x, y, z), 'x')


@coisa('carcaca_carro', 1.96, 4.24, 1.47, variantes=4, familia='rua', solido=[(-0.88, 0, -2.0, 0.88, 0.85, 2.0), (-0.72, 0.85, -1.25, 0.72, 1.42, 0.7)])
def carcacaCarro(b, i):
    k, rng = b.k, random.Random(i * 3 + 1)
    cor = ('PlasterSky', 'Rust', 'PlasterCream', 'HullRed')[i]
    ferrugem = 'Rust' if i != 1 else 'Soot'
    perfil = [(-2.02, 0.42), (-2.05, 0.72), (-1.95, 0.88), (-1.25, 0.93), (0.75, 0.93), (1.9, 0.82), (2.05, 0.66), (2.03, 0.42)]
    corpo = lambda x, f=1.0, sobe=0.0: [(x, y + sobe * (y > 0.6), z * f) for z, y in perfil]
    k.rings([corpo(-0.88, 0.975), corpo(-0.82, 1.0, 0.02), corpo(0.82, 1.0, 0.02), corpo(0.88, 0.975)], lambda a, j: ferrugem if (a * 5 + j * 3 + i) % 7 == 0 else cor, smooth=False)
    k.quina(-0.8, 0.24, -1.95, 0.8, 0.43, 1.95, 'MetalDark', '', None, 0)
    base, teto = [(-0.8, 0.93, -1.3), (0.8, 0.93, -1.3), (0.8, 0.93, 0.78), (-0.8, 0.93, 0.78)], [(-0.64, 1.4, -0.95), (0.64, 1.4, -0.95), (0.64, 1.4, 0.18), (-0.64, 1.4, 0.18)]
    k.rings([[(x * 1.0, 1.37, z) for x, _, z in teto], [(x * 0.96, 1.45, z * 0.96) for x, _, z in teto]], cor if i != 2 else ferrugem, smooth=False)
    for p, q in zip(base, teto): k.viga(p, (q[0], 1.4, q[2]), 0.075, 0.06, cor, 0)
    for s in (-1, 1): k.viga((s * 0.8, 0.93, -0.25), (s * 0.64, 1.4, -0.32), 0.07, 0.05, cor, 0)
    k.quad((-0.76, 0.936, -1.26), (-0.76, 0.936, 0.74), (0.76, 0.936, 0.74), (0.76, 0.936, -1.26), 'Black')
    for s in (-0.38, 0.38):
        fofo(b.d, s, 0.72, -0.35, 0.52, 0.52, 0.16, 'Leather', 0.3, (0, -10, 0))
        k.torneia([(0.13, 0), (0.12, 0.03)], 'EyeWhite' if s > 0 else 'Black', 9, (s * 1.55, 0.66, 2.03), 'z')
    b.d.argola((-0.38, 1.02, 0.42), 0.16, 0.016, 'Black', 9, 'z')
    for z in (-2.06, 2.07): cx(k, 0, 0.4, z, 1.7, 0.13, 0.09, 'SteelGrayLight' if i % 2 else 'SteelGrayDark')
    b.d.quina(-0.26, 0.55, 2.03, 0.26, 0.68, 2.075, 'SteelGrayLight', '', None, 0)
    for q, (x, z) in enumerate(((-0.84, -1.3), (0.84, -1.3), (-0.84, 1.3), (0.84, 1.3))):
        k.torneia([(0.4, -0.03), (0.4, 0.03)], 'Black', 12, (x * 1.028, 0.42, z), 'x', liso=False)
        if (q + i) % 4: roda(k, x, 0.31, z, 0.31, 0.2)
        else: cx(k, x * 0.95, 0, z, 0.36, 0.22, 0.3, 'Brick')
    if i % 2 == 0: b.d.box((0.1, 1.08, 1.32), (1.5, 0.045, 1.2), ferrugem, (0, 38, 0))


@coisa('caixote_peixe', 0.9, 0.6, 0.72, familia='cais', variantes=2)
def caixotePeixe(b, i):
    k = b.m
    for n, (x, y) in enumerate(((0, 0), (0.02, 0.24), (-0.02, 0.48))):
        cor = ('ClothBlue', 'ClothYellow', 'LabTeal')[(n + i) % 3]
        for z in (-0.27, 0.27): cx(k, x, y, z, 0.84, 0.23, 0.04, cor)
        for s in (-1, 1): cx(k, x + s * 0.4, y, 0, 0.04, 0.23, 0.5, cor)
        k.quad((x - 0.39, y + 0.17, -0.25), (x - 0.39, y + 0.17, 0.25), (x + 0.39, y + 0.17, 0.25), (x + 0.39, y + 0.17, -0.25), 'Ice' if n == 2 else 'Black')
    for q in range(5):
        with k.frame(-0.28 + q * 0.13, 0.68, 0.02 * (q % 3), 10 * q): k.rings([[(0, 0.0, -0.2)] * 1 + [(0.02, 0.03, -0.18), (-0.02, 0.03, -0.18)], [(0, -0.02, 0), (0.045, 0.02, 0), (-0.045, 0.02, 0)], [(0, 0, 0.16), (0.012, 0.012, 0.16), (-0.012, 0.012, 0.16)], [(0, -0.01, 0.22), (0.05, 0.012, 0.24), (-0.05, 0.012, 0.24)]], 'SteelGrayLight', smooth=False)


@coisa('amarrador', 0.5, 0.5, 0.62, familia='cais')
def amarrador(b):
    b.k.torneia([(0.25, 0), (0.25, 0.05), (0.15, 0.08), (0.14, 0.38), (0.22, 0.46), (0.23, 0.55), (0.15, 0.62)], 'MetalDark', 10)
    b.d.argola((0, 0.2, 0), 0.17, 0.035, 'Rope', 10, 'y', 5)
    b.d.argola((0, 0.27, 0), 0.165, 0.035, 'Rope', 10, 'y', 5)


@coisa('corda_rolo', 0.9, 0.9, 0.3, familia='cais', solido=None)
def cordaRolo(b):
    for y, r in ((0.05, 0.38), (0.13, 0.36), (0.21, 0.37), (0.05, 0.27), (0.13, 0.26)): b.m.argola((0, y, 0), r, 0.05, 'Rope', 12, 'y', 5)
    b.m.path([(0.36, 0.22, 0), (0.42, 0.1, 0.12), (0.4, 0.045, 0.32), (0.2, 0.045, 0.42)], 0.045, 5, 'Rope')


@coisa('ancora', 1.7, 0.28, 2.5, familia='cais', solido=[(-0.6, 0, -0.2, 0.6, 2.4, 0.2)])
def ancora(b):
    k, cor = b.k, 'Rust'
    k.viga((0, 0.2, 0), (0, 2.15, 0), 0.17, 0.15, 'MetalDark')
    k.viga((-0.6, 1.78, 0), (0.6, 1.78, 0), 0.11, 0.11, 'MetalDark')
    for s in (-1, 1):
        k.path([(0, 0.105, 0), (s * 0.42, 0.18, 0), (s * 0.68, 0.5, 0), (s * 0.76, 0.82, 0)], [0.11, 0.1, 0.085, 0.05], 6, 'MetalDark')
        k.chapa([(s * 0.55, 0.62), (s * 0.85, 0.66), (s * 0.76, 1.02)], -0.12, 0.12, cor)
    k.argola((0, 2.3, 0), 0.15, 0.04, cor, 10, 'z', 5)


cargas = ('HullRed', 'BossReserved07', 'TrinitMid', 'JumpOrange', 'LabTeal', 'Rust')
marcas = ('MARÉ ALTA', 'COQUEIRO', 'ATLAS SUL', 'BRISA', 'PORTOLUZ', 'LONGE MAR')


def conteinerCorpo(b, cor, marca, aberto=False):
    p = Fina()
    conteinerCaixa(p, {'ClothOrange': 'JumpOrange'}.get(cor, cor), marca, aberto)
    despeja(b, p)


def folhaConteiner(p, d, cor, escura):
    p.bloco(*ordena(d * 0.01, d * 1.1)[:1], 0.15, -0.028, ordena(d * 0.01, d * 1.1)[1], 2.43, 0.018, cor, 0.006)
    p.bloco(*ordena(d * 0.0, d * 1.115)[:1], 0.14, -0.034, ordena(d * 0.0, d * 1.115)[1], 2.44, -0.022, 'Rubber')
    p.bloco(*ordena(d * 0.03, d * 1.08)[:1], 0.17, -0.044, ordena(d * 0.03, d * 1.08)[1], 2.41, -0.03, escura, 0.006)
    for y in (0.34, 0.78, 1.22, 1.66, 2.1): chapaR(p, d * 0.555, y + 0.08, 0.015, 0.98, 0.014, 0.24, 0.03, cor, 0.008, 1, eixo='z', liso=False)
    for x in (0.3, 0.8):
        p.cano([(d * x, 0.1, 0.055), (d * x, 2.49, 0.055)], 0.017, 'SteelGrayLight', 8)
        for y in (0.2, 0.92, 1.75, 2.36): p.bloco(d * x - 0.045, y, 0.012, d * x + 0.045, y + 0.055, 0.078, escura, 0.006)
        for y in (0.1, 2.46): p.bloco(d * x - 0.03, y - 0.025, 0.02, d * x + 0.03, y + 0.035, 0.08, 'SteelGrayDark', 0.006)
        p.barra((d * x, 1.12 + 0.12 * (x > 0.5), 0.075), (d * (x + (0.24 if x < 0.5 else -0.24)), 1.1 + 0.12 * (x > 0.5), 0.08), 0.014, 0.04, 'SteelGrayLight', em='d')
    for y in (0.35, 0.95, 1.65, 2.25): p.bloco(*ordena(d * 1.02, d * 1.138)[:1], y, -0.018, ordena(d * 1.02, d * 1.138)[1], y + 0.09, 0.034, escura, 0.006)


def conteinerCaixa(p, cor, marca, aberto=False, numero=0):
    L, W, h = 3.03, 1.22, 2.59
    escura = {'HullRed': 'BossReserved04', 'BossReserved07': 'BossReserved02', 'TrinitMid': 'TrinitDark', 'JumpOrange': 'HullRed', 'LabTeal': 'VerdigrisDark', 'Rust': 'CharLeatherDark'}.get(cor, 'SteelGrayDark')
    for x in (-1, 1):
        for z in (-1, 1):
            a, c = ordena(x * L, x * (L - 0.15)), ordena(z * W, z * (W - 0.12))
            p.bloco(a[0], 0.11, c[0], a[1], h - 0.11, c[1], cor, 0.01)
            for y in (0, h - 0.12):
                p.bloco(ordena(x * (L + 0.004), x * (L - 0.18))[0], y, ordena(z * (W + 0.004), z * (W - 0.16))[0], ordena(x * (L + 0.004), x * (L - 0.18))[1], y + 0.12, ordena(z * (W + 0.004), z * (W - 0.16))[1], escura, 0.012)
                for eixo, q in (('z', (x * (L - 0.09), y + 0.06, z * (W + 0.0035))), ('x', (x * (L + 0.0035), y + 0.06, z * (W - 0.08)))): p.torno([(0.034, 0), (0.03, 0.002 * (z if eixo == 'z' else x))], 'CharLens', 8, q, eixo, (False, True), em='d')
    for z in (-1, 1):
        c = ordena(z * W, z * (W - 0.09))
        p.bloco(-L + 0.17, 0.01, c[0], L - 0.17, 0.172, c[1], cor, 0.008)
        p.bloco(-L + 0.17, h - 0.1, c[0], L - 0.17, h - 0.01, c[1], cor, 0.008)
        for x in (-0.95, 0.95): p.bloco(x - 0.18, 0.025, ordena(z * (W + 0.002), z * (W - 0.02))[0], x + 0.18, 0.125, ordena(z * (W + 0.002), z * (W - 0.02))[1], 'CharLens', em='d')
        n = 20
        pts = onda(n, (2 * L - 0.28) / n, 0.045, -L + 0.14)
        linhas = [[(x, y, z * (W - 0.012 - f)) for x, f in pts] for y in (0.167, h - 0.095)]
        p.folha(linhas if z < 0 else linhas[::-1], cor, 0.012, avesso=escura if aberto else cor, liso=False)
        with p.frame(0, 0, 0, 0 if z > 0 else 180):
            chapaR(p, -0.35, 1.72, W - 0.055, 3.5, 0.052, 0.72, 0.03, cor, 0.006, 1, eixo='z', liso=False)
            p.texto(marca, (-0.35, 1.72, W + 0.0005), 0.42, 'EyeWhite', largura=2.95)
            chapaR(p, 2.28, 2.08, W - 0.055, 0.98, 0.052, 0.3, 0.02, cor, 0.006, 1, 'd', 'z', False)
            p.texto('ILHU %d' % (204518 + numero * 7331), (2.28, 2.08, W + 0.0005), 0.1, 'EyeWhite', em='d', largura=0.8)
    pts = onda(9, (2 * W - 0.22) / 9, 0.045, -W + 0.11)
    p.folha([[(-L + 0.03 + f, y, x) for x, f in pts] for y in (0.1, h - 0.06)][::1], cor, 0.012, avesso=cor, liso=False)
    p.bloco(-L, 0.01, -W + 0.15, -L + 0.1, 0.16, W - 0.15, cor, 0.008)
    p.bloco(-L, h - 0.1, -W + 0.15, -L + 0.1, h - 0.01, W - 0.15, cor, 0.008)
    pts = onda(16, (2 * L - 0.1) / 16, 0.018, -L + 0.05)
    p.folha([[(x, h - 0.012 - f, z) for x, f in pts] for z in (W - 0.06, -W + 0.06)][::-1], cor, 0.012, avesso=escura if aberto else cor, liso=False)
    p.bloco(-L + 0.05, 0.07, -W + 0.08, L - 0.05, 0.144, W - 0.08, 'PlankDark')
    p.bloco(L - 0.1, 0.01, -W + 0.15, L, 0.13, W - 0.15, cor, 0.008)
    p.bloco(L - 0.1, h - 0.14, -W + 0.15, L, h - 0.01, W - 0.15, cor, 0.008)
    if aberto:
        for q in range(9): p.bloco(-L + 0.06, 0.143, -W + 0.09 + q * 0.258, L - 0.06, 0.158, -W + 0.335 + q * 0.258, ('PlankDark', 'WoodDark', 'PlankDark')[q % 3])
        for z in (-1, 1):
            with p.frame(L - 0.05, 0, z * (W + 0.092), 180 if z > 0 else 0): folhaConteiner(p, 1 if z > 0 else -1, cor, escura)
            for y in (0.35, 0.95, 1.65, 2.25): p.bloco(L - 0.075, y, ordena(z * (W - 0.02), z * (W + 0.1))[0], L - 0.035, y + 0.09, ordena(z * (W - 0.02), z * (W + 0.1))[1], escura)
        for x in (-1.8, -0.4, 1.0):
            for z in (-1, 1): argolaCano(p, (x, 1.3, z * (W - 0.062)), 0.045, 0.009, 'SteelGrayLight', 'z', 10, 5, 'd')
    else:
        for z in (-1, 1):
            with p.frame(L - 0.045, 0, z * (W - 0.1), 90): folhaConteiner(p, z, cor, escura)
        p.bloco(L - 0.03, 1.36, 0.42, L - 0.008, 1.5, 0.66, 'Paper', em='d')


@refaz('p_conteiner', 6.14, 2.5, 2.6, 'contêiner de 20 pés fechado, porta em +x', fora=True, centra='', familia='cais', variantes=6)
def conteiner(p, rng, i): conteinerCaixa(p, cargas[i], marcas[i], numero=i)


@refaz('p_conteiner_aberto', 6.14, 2.82, 2.6, 'contêiner aberto em +x, folhas viradas contra os lados', fora=True, centra='', familia='cais', variantes=3, solido=[(-3.03, 0, -1.22, 3.0, 0.16, 1.22), (-3.03, 0, -1.22, 3.03, 2.59, -1.08), (-3.03, 0, 1.08, 3.03, 2.59, 1.22), (-3.03, 0, -1.22, -2.93, 2.59, 1.22), (-3.03, 2.5, -1.22, 3.03, 2.59, 1.22), (1.85, 0.1, -1.39, 3.0, 2.45, -1.2), (1.85, 0.1, 1.2, 3.0, 2.45, 1.39)])
def conteinerAberto(p, rng, i): conteinerCaixa(p, cargas[(i + 3) % 6], marcas[(i + 3) % 6], True, i + 6)


@refaz('p_refletor_cais', 1.72, 0.92, 8.86, 'mastro de cais com dois refletores, base aparafusada e escada', fora=True, centra='', solido=[(-0.16, 0, -0.16, 0.16, 8.5, 0.16)], pegada=(-0.35, 0, -0.35, 0.35, 8.8, 0.35), familia='cais')
def refletorCais(p, rng, i):
    p.bloco(-0.35, 0, -0.35, 0.35, 0.28, 0.35, 'Concrete', 0.04)
    p.bloco(-0.22, 0.27, -0.22, 0.22, 0.305, 0.22, 'SteelGrayDark', 0.008)
    for x, y, z in quatro(0, 0.305, 0, 0.17, 0.17, 'y'): p.torno([(0.024, y), (0.024, y + 0.028), (0.013, y + 0.03), (0.013, y + 0.06)], inox, 6, (x, 0, z), em='d', liso=False)
    raio = lambda y: 0.115 - 0.0055 * y
    p.torno([(raio(0.3), 0.3), (raio(4.4), 4.4), (raio(8.5), 8.5), (0.05, 8.53)], 'SteelGrayLight', 14)
    for y in (2.9, 5.8): p.torno([(raio(y) + 0.008, y), (raio(y) + 0.008, y + 0.05)], 'SteelGrayDark', 14)
    for g in (0, 90, 180, 270):
        with p.frame(0, 0, 0, g): p.prisma([(0.1, 0.3), (0.205, 0.3), (0.205, 0.33), (0.1, 0.52)], 'x', -0.008, 0.008, 'SteelGrayDark')
    chapaR(p, 0, 0.86, raio(0.86) - 0.012, 0.13, 0.02, 0.28, 0.03, 'SteelGrayDark', 0.005, 2, 'k', 'z')
    paraf(p, 0, 0.96, raio(0.86) + 0.008, 0.01, inox)
    for q in range(13):
        y = 2.5 + q * 0.42
        p.cano([(-0.02, y, -raio(y) + 0.02), (-0.15, y, -raio(y) - 0.02), (-0.15, y + 0.03, -raio(y) - 0.02)] if q % 2 else [(0.02, y, -raio(y) + 0.02), (0.15, y, -raio(y) - 0.02), (0.15, y + 0.03, -raio(y) - 0.02)], 0.011, 'SteelGrayDark', 5, em='d')
    p.bloco(-0.8, 8.3, -0.045, 0.8, 8.39, 0.045, 'SteelGrayDark', 0.01)
    for s in (-1, 1):
        p.barra((s * 0.06, 7.95, 0), (s * 0.5, 8.31, 0), 0.03, 0.03, 'SteelGrayDark')
        cabecaRefletor(p, s * 0.52, 8.62, 0.06, 32)
        p.torno([(0.02, 8.38), (0.02, 8.43)], inox, 8, (s * 0.52, 0, 0.04), em='d')
        p.cano([(s * 0.5, 8.55, -0.1), (s * 0.42, 8.42, -0.12), (s * 0.24, 8.4, -0.02), (s * 0.05, 8.35, -0.04)], 0.009, 'Rubber', 5, em='d')


def guardaSolLona(p, y, r, cores, n=8, queda=0.42, aba=0.13, haste='SteelGrayLight'):
    def ponto(t, a, e=0.0):
        k = (a * n / math.tau) % 1
        cava = math.sin(math.pi * k)
        raio = r * t * (1 - 0.045 * cava * t)
        return (math.cos(a) * raio, y - queda * t ** 1.35 - 0.05 * cava * t * t - e, math.sin(a) * raio)
    m = 3
    volta_ = [math.tau * q / (n * m) for q in range(n * m)]
    ts = (0.05, 0.35, 0.7, 1.0)
    for g in range(n):
        ang = [math.tau * (g + k / m) / n for k in range(m + 1)]
        linhas = [[ponto(t, a if k < m else a - 1e-6) for k, a in enumerate(ang)] for t in ts]
        borda_ = linhas[-1]
        linhas.append([(x * 1.002, v - aba * (0.75 + 0.25 * math.sin(math.pi * k / m)), z * 1.002) for k, (x, v, z) in enumerate(borda_)])
        p.folha([l[::-1] for l in linhas], cores[g % len(cores)], 0.008)
        a = math.tau * g / n
        p.cano([ponto(t, a, 0.016) for t in (0.04, 0.5, 0.99)], 0.007, haste, 5, em='d')
        x, v, z = ponto(0.52, a, 0.02)
        p.cano([(x, v, z), (math.cos(a) * 0.035, y - 0.52, math.sin(a) * 0.035)], 0.006, haste, 5, em='d')
    p.torno([(0.045, y - 0.045), (0.07, y - 0.03), (0.06, y - 0.004), (0.02, y + 0.012), (0.016, y + 0.05), (0.004, y + 0.075)], cores[0], 12)
    p.torno([(0.045, y - 0.56), (0.045, y - 0.5)], haste, 10)


@refaz('p_mesa_guarda_sol', 2.64, 2.64, 2.52, 'mesa redonda de bar com guarda-sol', familia='rua', variantes=3, centra='', solido=[(-0.45, 0, -0.45, 0.45, 0.74, 0.45)], tampos=((0.74, -0.42, 0.42, -0.42, 0.42),))
def mesaGuardaSol(p, rng, i):
    p.torno([(0.26, 0), (0.28, 0.02), (0.28, 0.07), (0.24, 0.1), (0.06, 0.12), (0.045, 0.2)], 'Concrete', 18)
    p.torno([(0.42, 0.7), (0.5, 0.705), (0.505, 0.722), (0.495, 0.738), (0.47, 0.74), (0.05, 0.74)], 'EyeWhite', 24)
    p.torno([(0.44, 0.66), (0.455, 0.66), (0.455, 0.71), (0.44, 0.71)], 'WinterShade', 24, tampas=(False, False))
    for q in range(4):
        a = math.tau * (q + 0.5) / 4
        u, v = math.cos(a), math.sin(a)
        with p.frame(0, 0, 0, -math.degrees(a)): p.prisma([(0.4, 0), (0.445, 0), (0.38, 0.4), (0.39, 0.71), (0.27, 0.71), (0.32, 0.4)], 'z', -0.022, 0.022, 'EyeWhite')
    p.torno([(0.024, 0.1), (0.024, 2.46)], 'SteelGrayLight', 10)
    p.torno([(0.036, 1.12), (0.036, 1.2)], 'SteelGrayDark', 10, em='d')
    p.cano([(0.03, 1.16, 0), (0.075, 1.16, 0)], 0.008, 'SteelGrayDark', 6, em='d')
    guardaSolLona(p, 2.44, 1.31, (('Red', 'EyeWhite'), ('RoofBlue', 'EyeWhite'), ('ClothYellow', 'EyeWhite'))[i])


@refaz('p_cadeira_plastico', 0.60, 0.60, 0.86, 'cadeira de plástico de bar, monobloco', familia='rua', variantes=3, frente=0.0)
def cadeiraPlastico(p, rng, i):
    cor = ('EyeWhite', 'MechaYellow', 'Red')[i]
    zs, xs = (0.24, 0.215, 0.12, 0.0, -0.12, -0.2), (-1, -0.6, 0, 0.6, 1)
    alto = lambda z, u: (0.4 if z > 0.23 else 0.428 if z > 0.2 else 0.425 - (0.12 - z) * 0.07) - 0.012 * (1 - u * u)
    p.folha([[(u * (0.215 + 0.02 * (z + 0.2)), alto(z, u), z) for u in xs] for z in zs], cor, 0.014)
    costa = lambda y: -0.2 - (y - 0.42) * 0.22
    arco = lambda y: 0.205 + 0.03 * math.sin((y - 0.4) * 5)
    for q in range(5):
        u = -0.128 + q * 0.064
        p.folha([[(u + e * (0.02 + 0.004 * (y > 0.6)), y, costa(y) - 0.028 * (1 - (u / 0.2) ** 2)) for e in (-1, 1)] for y in (0.405, 0.5, 0.62, 0.72, 0.775)], cor, 0.011)
    p.folha([[(u * arco(0.78), y + 0.022 * (1 - u * u), costa(y) - 0.028 * (1 - u * u)) for u in (-1, -0.8, -0.4, 0, 0.4, 0.8, 1)] for y in (0.755, 0.8, 0.838)], cor, 0.014)
    for s in (-1, 1):
        p.folha([[(s * (arco(y) - w), y, costa(y) + (0.004 if w else 0.02)) for w in (0, 0.036)] for y in (0.4, 0.52, 0.64, 0.76, 0.8)], cor, 0.014)
        for z0, z1, t in ((0.27, 0.2, 0.615), (-0.27, -0.2, 0.42)):
            canto = lambda y, f: [(s * (0.265 - 0.028 * f + a), y, (z0 + (z1 - z0) * f) + (1 if z0 > 0 else -1) * c) for a, c in ((0.012, 0.012), (-0.038 - 0.01 * f, 0.012), (-0.038 - 0.01 * f, 0.0), (0.0, 0.0), (0.0, -0.045 - 0.012 * f), (0.012, -0.045 - 0.012 * f))]
            p.aneis([canto(0, 0), canto(t * 0.5, 0.5), canto(t, 1)], cor)
        p.folha([[(s * (0.243 + w), y, z) for w in (-0.032, 0.0, 0.03)] for z, y in ((0.25, 0.585), (0.225, 0.618), (0.1, 0.628), (-0.06, 0.632), (-0.18, 0.64), (-0.245, 0.655))], cor, 0.014)


@refaz('p_banca_jornal', 3.24, 2.22, 2.86, 'banca de jornal com revistas, letreiro e toldo', fora=True, centra='', familia='rua', solido=[(-1.5, 0, -1.05, 1.5, 2.5, 0.35), (-1.6, 2.35, 0.35, 1.6, 2.6, 1.05)], frente=0.3)
def bancaJornal(p, rng, i):
    cor, escura = 'TrinitMid', 'TrinitDark'
    p.bloco(-1.48, 0, -1.04, 1.48, 0.1, 0.33, 'ConcreteDark', 0.012)
    chapaR(p, 0, 0.09, -0.36, 2.92, 2.36, 1.32, 0.09, cor, 0.01, 3)
    for y in (0.62, 1.9):
        for z, w in ((-1.024, 2.7),): p.bloco(-1.35, y, z - 0.004, 1.35, y + 0.03, z + 0.012, escura, em='d')
    for x in (-0.68, 0.0, 0.68): chapaR(p, x, 1.28, -1.028, 0.6, 0.014, 1.1, 0.04, escura, 0.004, 2, eixo='z', liso=False)
    for s in (-1, 1):
        with p.frame(s * 1.456, 0, -0.36, 90 * s):
            chapaR(p, 0, 1.36, 0, 0.86, 0.03, 1.24, 0.03, 'SteelGrayLight', 0.006, 2, eixo='z', liso=False)
            p.bloco(-0.38, 0.79, 0.028, 0.38, 1.93, 0.034, ('BossReserved07', 'Red')[s > 0])
            p.texto(('GAZETA', 'REVISTA')[s > 0], (0, 1.78, 0.036), 0.12, 'EyeWhite', em='d', largura=0.6)
            p.torno([(0.23, 0.032), (0.22, 0.037)], ('MechaYellow', 'EyeWhite')[s > 0], 18, (0, 1.38, 0), 'z', em='d')
            p.prisma([(-0.38, 0.79), (0.38, 0.79), (0.38, 1.12), (0.16, 1.24), (-0.05, 1.08), (-0.38, 1.22)], 'z', 0.033, 0.0385, ('TrinitMid', 'BossReserved02')[s > 0], em='d')
    teto = lambda y, e: [(a, y, -0.36 + c) for a, c in redondo(3.06 - e * 2, 1.48 - e * 2, 0.14, 3)]
    p.aneis([teto(2.43, 0.05), teto(2.45, 0), teto(2.55, 0), teto(2.58, 0.04), teto(2.68, 0.24), teto(2.71, 0.4)], 'SteelGrayDark', liso=False)
    p.bloco(-1.36, 0.94, 0.27, 1.36, 2.16, 0.302, 'CharLens')
    for x in (-1.38, 1.38): p.bloco(x - 0.035, 0.5, 0.29, x + 0.035, 2.2, 0.5, escura, 0.008)
    capas = ('BossReserved07', 'Red', 'MechaYellow', 'EyeWhite', 'ClothPink', 'LabTeal', 'JungleGrass', 'JumpOrange', 'AlienShellLight')
    for l in range(4):
        y = 0.86 + l * 0.34
        z = 0.44 - l * 0.035
        p.bloco(-1.35, y - 0.024, z - 0.12, 1.35, y, z + 0.03, 'SteelGrayLight')
        p.bloco(-1.35, y - 0.02, z + 0.026, 1.35, y + 0.045, z + 0.034, 'SteelGrayLight')
        for q in range(11):
            x = -1.225 + q * 0.245
            c = capas[(q * 4 + l * 5 + rng.randint(0, 2)) % 9]
            d = capas[(q * 2 + l * 3 + 1) % 9]
            with p.frame(x, y, z - 0.005, rng.uniform(-2, 2), -13):
                h = rng.uniform(0.265, 0.295)
                p.bloco(-0.105, 0, -0.008, 0.105, h, 0.006, c)
                p.bloco(-0.092, h - 0.068, 0.005, 0.092, h - 0.018, 0.0112, 'EyeWhite' if c != 'EyeWhite' else 'Red', em='d')
                if q % 3 == 0: p.torno([(0.055, 0.005), (0.052, 0.0112)], d if d != c else 'Paper', 10, (0.02, h * 0.42, 0), 'z', (False, True), em='d', liso=False)
                elif q % 3 == 1: p.prisma([(-0.092, 0.05), (0.092, 0.05), (0.05, h * 0.6), (-0.02, h * 0.45)], 'z', 0.005, 0.0112, d if d != c else 'Paper', em='d')
                else: p.bloco(-0.07, 0.06, 0.005, 0.03, h * 0.62, 0.0112, d if d != c else 'Paper', em='d')
    p.bloco(-1.36, 0.5, 0.29, 1.36, 0.62, 0.42, 'WoodLight', 0.01)
    p.bloco(-1.36, 0.6, 0.29, 1.36, 0.62, 0.52, 'WoodLight', 0.006)
    for q in range(5):
        x = -1.05 + q * 0.52
        for k in range(rng.randint(2, 5)):
            with p.frame(x + rng.uniform(-0.01, 0.01), 0.62 + k * 0.024, 0.41, rng.uniform(-4, 4)): p.bloco(-0.17, 0, -0.1, 0.17, 0.023, 0.1, 'Paper', topo=None)
        p.bloco(x - 0.14, 0.62, 0.507, x + 0.14, 0.632, 0.5125, 'StoneDust', em='d')
    n = 10
    for q in range(n):
        x0, x1 = -1.56 + q * 0.312, -1.248 + q * 0.312
        xm = (x0 + x1) / 2
        p.folha([[(x0, y, z), (xm, y - 0.008, z), (x1, y, z)] for y, z in ((2.39, 0.29), (2.33, 0.55), (2.24, 0.85), (2.17, 1.03))] + [[(x0, 2.05, 1.045), (xm, 2.0, 1.046), (x1, 2.05, 1.045)]], 'ClothGreen' if q % 2 else 'EyeWhite', 0.012)
    p.cano([(-1.56, 2.155, 1.02), (1.56, 2.155, 1.02)], 0.014, 'SteelGrayDark', 6)
    for x in (-1.42, 1.42): p.cano([(x, 2.155, 1.02), (x, 1.96, 0.3)], 0.013, 'SteelGrayDark', 6)
    chapaR(p, 0, 2.62, 0.3, 2.2, 0.09, 0.36, 0.05, escura, 0.01, 3, eixo='z')
    chapaR(p, 0, 2.62, 0.387, 2.1, 0.008, 0.27, 0.04, 'EyeWhite', 0.002, 3, eixo='z', liso=False)
    p.texto('BANCA DO CAIS', (0, 2.62, 0.398), 0.16, 'HullRed', largura=1.7, em='d')
    for x in (-0.8, 0.8): p.bloco(x - 0.03, 2.44, 0.22, x + 0.03, 2.6, 0.32, 'SteelGrayDark')


@refaz('p_carrinho_coco', 1.90, 1.12, 2.34, 'carrinho de coco com toldo, rodas de raio, isopor e cocos', familia='rua', centra='', solido=[(-0.75, 0, -0.4, 0.75, 1.0, 0.4)], frente=0.4, variantes=2)
def carrinhoCoco(p, rng, i):
    cor, pano = (('TrinitLight', 'ClothGreen'), ('BossReserved03', 'ClothBlue'))[i]
    chapaR(p, 0, 0.36, 0, 1.42, 0.58, 0.76, 0.05, cor, 0.012, 3)
    for z in (-1, 1): p.bloco(-0.72, 0.4, ordena(z * 0.37, z * 0.395)[0], 0.72, 0.45, ordena(z * 0.37, z * 0.395)[1], 'EyeWhite', 0.006)
    chapaR(p, 0, 0.93, 0, 1.54, 0.045, 0.88, 0.05, 'SteelGrayLight', 0.01, 3)
    for z in (-1, 1):
        c = (0.34, 0.29, z * 0.445)
        p.torno([(0.25, -0.022), (0.283, -0.02), (0.29, 0), (0.283, 0.02), (0.25, 0.022), (0.25, -0.022)], 'Rubber', 22, c, 'z', (False, False))
        p.torno([(0.245, -0.014), (0.255, -0.014), (0.255, 0.014), (0.245, 0.014), (0.245, -0.014)], 'SteelGrayLight', 22, c, 'z', (False, False))
        for q in range(10): p.barra((c[0], c[1], c[2]), (c[0] + math.cos(math.tau * q / 10) * 0.25, c[1] + math.sin(math.tau * q / 10) * 0.25, c[2]), 0.01, 0.01, 'SteelGrayLight', em='d')
        p.torno([(0.04, -0.035), (0.04, 0.035), (0.02, 0.045)], 'Brass', 10, c, 'z')
        p.bloco(0.3, 0.24, ordena(z * 0.33, z * 0.385)[0], 0.38, 0.4, ordena(z * 0.33, z * 0.385)[1], 'SteelGrayDark')
    p.cano([(0.34, 0.29, -0.45), (0.34, 0.29, 0.45)], 0.016, 'SteelGrayDark', 8)
    for z in (-0.28, 0.28):
        p.cano([(-0.56, 0.4, z), (-0.6, 0.0, z)], [0.024, 0.02], 'SteelGrayDark', 8)
    p.cano([(-0.7, 0.8, -0.28), (-0.93, 0.86, -0.28), (-0.93, 0.86, 0.28), (-0.7, 0.8, 0.28)], 0.017, 'SteelGrayLight', 8, 0.06)
    p.cano([(-0.93, 0.86, -0.16), (-0.93, 0.86, 0.16)], 0.024, 'Rubber', 10)
    for x in (-0.68, 0.68):
        for z in (-0.36, 0.36): p.cano([(x, 0.96, z), (x, 2.085, z)], 0.017, 'SteelGrayLight', 8)
        p.cano([(x, 2.0, -0.5), (x, 2.29, 0), (x, 2.0, 0.5)], 0.014, 'SteelGrayLight', 6)
    p.cano([(-0.86, 2.29, 0), (0.86, 2.29, 0)], 0.016, 'SteelGrayLight', 8)
    n = 8
    for q in range(n):
        x0, x1 = -0.88 + q * 1.76 / n, -0.88 + (q + 1) * 1.76 / n
        xm = (x0 + x1) / 2
        linha = lambda y, z: [(x0, y, z), (xm, y - 0.006, z), (x1, y, z)]
        p.folha([linha(1.9, -0.545), linha(2.01, -0.54), linha(2.17, -0.27), linha(2.315, 0), linha(2.17, 0.27), linha(2.01, 0.54), [(x0, 1.9, 0.545), (xm, 1.865, 0.546), (x1, 1.9, 0.545)]], pano if q % 2 else 'EyeWhite', 0.01)
    p.bloco(-0.66, 0.97, -0.33, 0.02, 1.06, 0.3, 'EyeWhite', 0.012)
    p.bloco(-0.62, 1.055, -0.29, -0.02, 1.066, 0.26, 'Ice')
    def coco(x, y, z, r, cor_, aberto):
        with p.frame(x, y, z, rng.uniform(0, 360), 0 if aberto else rng.uniform(-25, 25)):
            tres = lambda f, h: [(math.cos(math.tau * k / 12) * r * f * (1 + 0.07 * math.cos(math.tau * k / 4)), h * r, math.sin(math.tau * k / 12) * r * f * (1 + 0.07 * math.cos(math.tau * k / 4))) for k in range(12)]
            p.aneis([tres(0.3, -1.1), tres(0.75, -0.8), tres(1.0, -0.1), tres(0.92, 0.45), tres(0.6, 0.95)] + ([tres(0.5, 0.98), tres(0.3, 0.9)] if aberto else [tres(0.2, 1.15)]), (lambda a, k: 'EyeWhite' if a >= 4 else cor_) if aberto else cor_, liso=True)
            if aberto: p.cano([(0, r * 0.9, 0), (0.01, r * 1.7, 0.01), (0.04, r * 2.0, 0.02)], 0.005, 'Red', 5, em='d')
            else: p.torno([(0.02, r * 1.1), (0.026, r * 1.22), (0.01, r * 1.26)], 'BarkLight', 6, em='d')
    tons = ('JungleGrass', 'GrassDark', 'JungleGrassDark')
    for q in range(6): coco(-0.52 + 0.2 * (q % 3), 1.155, -0.16 + 0.27 * (q // 3), 0.1, tons[q % 3], False)
    for q in range(2): coco(-0.42 + 0.21 * q, 1.31, -0.03, 0.095, tons[(q + 1) % 3], False)
    for x, z in ((0.3, 0.24), (0.52, 0.18)): coco(x, 1.075, z, 0.095, tons[int(x * 10) % 3], True)
    p.bloco(0.2, 0.973, -0.3, 0.6, 0.995, -0.04, 'WoodLight', 0.006)
    with p.frame(0.38, 0.998, -0.17, 20):
        p.prisma([(-0.2, -0.03), (0.05, -0.03), (0.05, 0.02), (-0.16, 0.02)], 'y', 0, 0.006, 'MetalLight')
        p.bloco(0.045, -0.004, -0.028, 0.17, 0.014, 0.014, 'Leather', 0.005)
    chapaR(p, 0, 0.7, 0.376, 1.24, 0.018, 0.27, 0.05, 'EyeWhite', 0.004, 3, eixo='z', liso=False)
    p.texto('COCO GELADO', (0, 0.7, 0.397), 0.13, 'TrinitDark', largura=1.0, em='d')


@refaz('p_caixa_agua', 1.56, 1.56, 1.27, 'caixa de água de fibra com tampa, nervuras e registro', fora=True, centra='', familia='telhado')
def caixaAgua(p, rng, i):
    cor, escura, n = 'BossReserved07', 'BossReserved02', 32
    for z in (-0.4, 0.0, 0.4): p.bloco(-0.62, 0, z - 0.05, 0.62, 0.06, z + 0.05, 'WoodDark', 0.008)
    anel = lambda r, y, c=0.0: [(math.cos(math.tau * q / n) * r * (1 - c * (q % 4 == 0)), y, math.sin(math.tau * q / n) * r * (1 - c * (q % 4 == 0))) for q in range(n)]
    p.aneis([anel(0.55, 0.055), anel(0.57, 0.075, 0.03), anel(0.63, 0.5, 0.03), anel(0.645, 0.52), anel(0.65, 0.56), anel(0.64, 0.58, 0.03), anel(0.69, 0.93, 0.03), anel(0.7, 0.94), anel(0.735, 0.95), anel(0.735, 0.985), anel(0.7, 0.99)], cor, liso=True)
    p.torno([(0.75, 0.97), (0.76, 0.985), (0.755, 1.03), (0.72, 1.06), (0.5, 1.13), (0.3, 1.16), (0.29, 1.19), (0.25, 1.215), (0.05, 1.23)], cor, 32)
    for g in range(8):
        with p.frame(0, 0, 0, g * 45): p.prisma([(0.31, 1.155), (0.7, 1.062), (0.7, 1.078), (0.31, 1.18)], 'x', -0.02, 0.02, escura, em='d')
    for g in (0, 120, 240):
        with p.frame(0, 0, 0, g + 20): p.cano([(-0.05, 0.93, 0.7), (-0.05, 0.9, 0.765), (0.05, 0.9, 0.765), (0.05, 0.93, 0.7)], 0.01, 'SteelGrayDark', 6, 0.02, em='d')
    p.torno([(0.07, 0.55), (0.07, 0.6), (0.032, 0.605), (0.03, 0.7)], 'EyeWhite', 12, (0, 0.17, 0), 'x')
    p.cano([(0.69, 0.17, 0), (0.745, 0.17, 0), (0.745, 0.0, 0)], 0.028, 'EyeWhite', 10, 0.04)
    p.torno([(0.036, 0.655), (0.036, 0.69)], 'Brass', 8, (0, 0.17, 0), 'x', em='d')
    p.barra((0.672, 0.2, -0.045), (0.672, 0.2, 0.045), 0.014, 0.01, 'Red', em='d')
    chapaR(p, 0, 0.76, 0.622, 0.5, 0.05, 0.24, 0.04, 'EyeWhite', 0.006, 2, 'd', 'z', False)
    p.texto('1000 L', (0, 0.76, 0.675), 0.11, escura, em='d', largura=0.38)


def antenaEspinha(p, y, z0, z1, n, w0, w1, cor, em='k'):
    p.cano([(0, y, z0), (0, y, z1)], 0.013, cor, 8, em=em)
    for q in range(n):
        t = q / (n - 1)
        z, w = z0 + 0.04 + (z1 - z0 - 0.08) * t, w0 + (w1 - w0) * t
        if q == 1:
            argola = [(w, y + 0.016, z), (w + 0.02, y + 0.04, z), (w, y + 0.064, z), (-w, y + 0.064, z), (-w - 0.02, y + 0.04, z), (-w, y + 0.016, z)]
            p.cano(argola, 0.007, cor, 5, fechado=True, em=em)
            p.bloco(-0.035, y - 0.03, z - 0.03, 0.035, y + 0.022, z + 0.03, 'Rubber', 0.006)
        else:
            p.cano([(-w, y + 0.016, z), (w, y + 0.016, z)], 0.0065, cor, 5, em=em)
            p.bloco(-0.018, y - 0.004, z - 0.014, 0.018, y + 0.026, z + 0.014, 'SteelGrayDark', em='d')


@refaz('p_antena_tv', 0.98, 1.24, 2.34, 'antena de TV de telhado', fora=True, centra='', familia='telhado', solido=None)
def antenaTvPorto(p, rng, i):
    p.bloco(-0.09, 0, -0.09, 0.09, 0.012, 0.09, 'SteelGrayDark')
    p.torno([(0.032, 0.01), (0.032, 0.12), (0.02, 0.125), (0.019, 2.28), (0.012, 2.32)], 'SteelGrayLight', 8)
    for q in range(3):
        a = math.tau * q / 3 + 0.4
        p.cano([(math.cos(a) * 0.42, 0.008, math.sin(a) * 0.42), (0, 0.72, 0)], 0.009, 'SteelGrayDark', 5)
        p.torno([(0.035, 0), (0.035, 0.012)], 'SteelGrayDark', 8, (math.cos(a) * 0.42, 0, math.sin(a) * 0.42), em='d')
    antenaEspinha(p, 2.1, -0.6, 0.6, 7, 0.46, 0.22, 'SteelGrayLight')
    p.bloco(-0.03, 2.06, -0.035, 0.03, 2.13, 0.035, 'SteelGrayDark')
    antenaEspinha(p, 1.74, -0.3, 0.3, 4, 0.2, 0.13, 'SteelGrayLight')
    p.cano([(0.01, 2.08, -0.38), (0.024, 1.95, -0.1), (0.024, 1.2, 0.012), (0.024, 0.1, 0.015), (0.1, 0.012, 0.05)], 0.006, 'Rubber', 5, em='d')


@coisa('barco_pesca', 3.4, 9.0, 4.6, familia='cais', variantes=3, solido=[(-1.45, 0.0, -4.2, 1.45, 1.35, 2.2), (-0.9, 0.2, 2.2, 0.9, 1.5, 3.7), (-1.0, 1.3, -2.9, 1.0, 3.4, -0.6)])
def barcoPesca(b, i):
    k = b.k
    cor, faixa_, casa_ = (('ClothBlue', 'EyeWhite', 'PlasterWhite'), ('PaintGreen', 'ClothYellow', 'PlasterCream'), ('HullRed', 'EyeWhite', 'PlasterSky'))[i]
    secoes = []
    for t in (-1, -0.72, -0.35, 0.05, 0.4, 0.7, 0.9, 1.0):
        w = 1.5 * (1 - max(0, t) ** 2.4) * (0.86 + 0.14 * (1 + min(0, t))) + 0.05
        f, alto = 0.0 + 0.85 * max(0, t) ** 3 + 0.25 * max(0, -t) ** 3, 1.25 + 0.75 * max(0, t) ** 2 + 0.12 * max(0, -t)
        z = t * 4.4
        secoes.append([(w, alto, z), (w * 1.0, alto - 0.28, z), (w * 0.9, alto * 0.5 + f * 0.5, z), (w * 0.35, f, z), (-w * 0.35, f, z), (-w * 0.9, alto * 0.5 + f * 0.5, z), (-w, alto - 0.28, z), (-w, alto, z)])
    k.rings(secoes, lambda a, q: faixa_ if q in (0, 6) else 'WoodLight' if q == 7 else 'HullRed' if q in (2, 3, 4) and i != 2 else cor, (True, True), False)
    dentro = [[(x * 0.93, y + 0.16, z) for x, y, z in (s[0], s[-1])] for s in secoes[:-1]]
    for (p, q), (r, s), a, c in zip(dentro, dentro[1:], secoes, secoes[1:]):
        for m, n, u, v, l in ((p, r, a[0], c[0], 1), (q, s, a[-1], c[-1], -1)): k.face([u, v, n, m] if l > 0 else [m, n, v, u], cor, both=True)
    k.quina(-1.0, 1.24, -2.9, 1.0, 3.15, -0.6, casa_)
    k.quina(-1.18, 3.15, -3.1, 1.18, 3.27, -0.3, cor)
    for x0, x1 in ((-0.85, -0.08), (0.08, 0.85)):
        k.quina(x0, 2.2, -0.61, x1, 2.85, -0.58, 'EyeWhite', '', None, 0)
        b.v.quina(x0 + 0.06, 2.26, -0.585, x1 - 0.06, 2.79, -0.57, 'Glass', '', None, 0)
    for s in (-1, 1):
        b.v.quina(s * 1.0, 2.2, -2.3, s * 1.012, 2.8, -1.3, 'Glass', '', None, 0)
        for t in (-0.9, 0.2): b.d.argola((s * 1.6, 0.8, t * 2), 0.24, 0.09, 'Rubber', 9, 'x', 5)
    k.torneia([(0.06, 1.3), (0.045, 4.6)], 'WoodLight', 7, (0, 0, 0.3))
    k.viga((0, 1.9, 0.35), (0, 3.5, 2.4), 0.07, 0.07, 'WoodLight')
    for s in (-1, 1): b.d.path([(0, 4.45, 0.3), (s * 1.35, 1.45, -0.2)], 0.012, 3, 'Black', (False, False), False)
    b.d.path([(0, 4.45, 0.3), (0, 2.1, 4.1)], 0.012, 3, 'Black', (False, False), False)
    b.d.path([(0, 4.3, 0.3), (0, 3.5, 2.4), (0, 1.9, 2.3)], 0.012, 3, 'Black', (False, False), False)
    k.torneia([(0.2, -0.35), (0.2, 0.35)], 'MetalDark', 8, (0, 1.6, 1.3), 'x')
    b.d.blob((0.5, 1.5, 0.6), (0.4, 0.22, 0.5), 'RoofGreen', 1, 0.2, 3)
    escrita(b, ('ESTRELA', 'DONA LUZ', 'VENTANIA')[i], 0.0, 0.9, -4.41, 180, 0.24, 'EyeWhite')


def fio(o, a, c, cai=0.5, r=0.02, cor='Black', nome='fios'):
    def faz():
        p, q = Vector(a), Vector(c)
        m = p.lerp(q, 0.5)
        bloco('%s_%d_%d' % (nome, round(m.x / 40), round(m.z / 40))).d.path([p.lerp(q, i / 7) - Vector((0, math.sin(math.pi * i / 7) * cai, 0)) for i in range(8)], r, 3, cor, (False, False), False)
    o.depois.append(faz)


def rede_eletrica(o, postes, yaw):
    lado = Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
    for (x0, z0), (x1, z1) in zip(postes, postes[1:]):
        for s in (-0.72, 0.72):
            for y in (7.32, 6.72): fio(o, (x0 + lado.x * s, y, z0 + lado.z * s), (x1 + lado.x * s, y, z1 + lado.z * s), 0.45)


def lencol(b, w, h, cor, rng):
    n, fase, vento = 8, rng.uniform(0, math.tau), rng.uniform(-0.09, 0.09)
    onda = lambda t, v: math.sin(fase + t * 11) * 0.055 * v + vento * v * v
    p = lambda i, v, s: (-w / 2 + w * i / n * (1 - 0.04 * v), 0.015 - h * v - math.sin(fase + i * 1.7) * 0.018 * v, onda(i / n, v) + s * 0.012)
    b.d.rings([[p(i, v, 1) for v in (1.0, 0.45, 0.0)] + [p(i, v, -1) for v in (0.0, 0.45, 1.0)] for i in range(n + 1)], cor, smooth=False)
    for x in (-w * 0.42, 0, w * 0.42): b.d.tijolo(x - 0.012, -0.03, -0.018, x + 0.012, 0.05, 0.018, 'WoodLight')


def varal_roupa(o, a, c, y=5.2, semente=1):
    def faz():
        rng, p, q = random.Random(semente), Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
        L, yaw = (q - p).length, math.degrees(math.atan2(q.x - p.x, q.z - p.z)) - 90
        b = bloco('varal_%d_%d' % (round(p.x / 40), round(p.z / 40)))
        ponto = lambda t: p.lerp(q, t) - Vector((0, math.sin(math.pi * t) * 0.35, 0))
        b.d.path([ponto(i / 10) for i in range(11)], 0.014, 3, 'Rope', (False, False), False)
        u = 0.9
        while u < L - 1.1:
            w, h, tipo = rng.uniform(0.45, 1.0), rng.uniform(0.5, 0.95), rng.randrange(3)
            c0, cor = ponto((u + w / 2) / L), rng.choice(('EyeWhite', 'ClothBlue', 'PlasterPink', 'ClothYellow', 'Red', 'PlasterMint', 'Denim', 'ClothOrange', 'PlasterSky'))
            with b.frame(c0.x, c0.y, c0.z, yaw):
                if tipo == 1: pts = [(-0.2, -0.62), (0.2, -0.62), (0.2, -0.2), (0.36, -0.28), (0.42, -0.12), (0.2, 0.02), (-0.2, 0.02), (-0.42, -0.12), (-0.36, -0.28), (-0.2, -0.2)]
                else: pts = [(-0.21, -0.85), (-0.03, -0.85), (0, -0.3), (0.03, -0.85), (0.21, -0.85), (0.19, 0.02), (-0.19, 0.02)]
                lencol(b, w, h, cor, rng) if tipo == 0 else [b.d.face([(x, v, z) for x, v in (parte if z > 0 else parte[::-1])], cor) for z in (-0.012, 0.012) for parte in ((pts[:3] + pts[5:7] + [pts[9]], [pts[2], pts[3], pts[4], pts[5]], [pts[6], pts[7], pts[8], pts[9]]) if tipo == 1 else (pts[:3] + pts[6:], pts[2:6] + pts[6:][:0]))]
            u += (0.9 if tipo == 1 else 0.5 if tipo == 2 else w) + rng.uniform(0.15, 0.5)
    o.depois.append(faz)


def toldo(b, x, y, z, yaw, w, sai=1.2, cai=0.5, cores=('Red', 'EyeWhite'), camada='k'):
    k, n = getattr(b, camada), max(3, round(w / 0.42))
    with b.frame(x, y, z, yaw):
        for i in range(n):
            x0, x1 = -w / 2 + w * i / n, -w / 2 + w * (i + 1) / n
            k.rings([[(x0, -0.03, 0.02), (x1, -0.03, 0.02), (x1, 0.02, 0.02), (x0, 0.02, 0.02)], [(x0, -cai - 0.03, sai), (x1, -cai - 0.03, sai), (x1, -cai + 0.02, sai), (x0, -cai + 0.02, sai)]], cores[i % 2], smooth=False)
            k.chapa([(x0, -cai + 0.02), (x0, -cai - 0.16), ((x0 + x1) / 2, -cai - 0.24), (x1, -cai - 0.16), (x1, -cai + 0.02)], sai - 0.012, sai + 0.012, cores[i % 2])
        for s in (-1, 1): b.d.viga((s * (w / 2 - 0.05), -cai - 0.06, sai - 0.04), (s * (w / 2 - 0.05), -cai - 0.25, 0.02), 0.03, 0.03, 'SteelGrayDark', 0)


def letreiro(b, texto, x, y, z, yaw, w, h=0.7, fundo='PlasterCream', letra='ClothNavy', borda='WoodDark', camada='k'):
    with b.frame(x, y, z, yaw):
        getattr(b, camada).quina(-w / 2, -h / 2, 0, w / 2, h / 2, 0.08, borda)
        b.d.quina(-w / 2 + 0.06, -h / 2 + 0.06, 0.06, w / 2 - 0.06, h / 2 - 0.06, 0.092, fundo, '', None, 0)
        escrita(b, texto, 0, 0, 0.106, 0, h * 0.46, letra, largura=w - 0.4)


if __name__ == '__main__':
    pedidos = ['p_' + a for a in args() if 'p_' + a in acervo]
    meus = pedidos or [n for n, p in acervo.items() if n.startswith('p_')]
    for n in meus:
        for e in confere_peca(n): print('ERRO', e)
    grandes = [n for n in meus if max(acervo[n].w, acervo[n].d, acervo[n].h) > 3.4]
    pequenos = [n for n in meus if n not in grandes]
    if grandes: vitrine(grandes, 'acervo/porto_grandes', 5, 7.0, (2000, 1250))
    if pequenos: vitrine(pequenos, 'acervo/porto_pequenos', 7, 2.6, (2000, 1250))
