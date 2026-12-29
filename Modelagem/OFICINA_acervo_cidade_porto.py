from OFICINA_acervo_vila_kit import *
from ABISMO_marcenaria import escrita, medida_texto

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


def cabecaLuz(b, y, z, w=0.3, d=0.72):
    b.k.rings([[(-w / 2, y + 0.02, z - d / 2), (w / 2, y + 0.02, z - d / 2), (w / 2, y + 0.02, z + d / 2), (-w / 2, y + 0.02, z + d / 2)], [(-w / 2, y + 0.1, z - d / 2), (w / 2, y + 0.1, z - d / 2), (w / 2, y + 0.08, z + d / 2), (-w / 2, y + 0.08, z + d / 2)], [(-w * 0.3, y + 0.19, z - d * 0.42), (w * 0.3, y + 0.19, z - d * 0.42), (w * 0.3, y + 0.15, z + d * 0.36), (-w * 0.3, y + 0.15, z + d * 0.36)]], 'SteelGrayDark', smooth=False)
    b.g.quina(-w * 0.38, y - 0.02, z - d * 0.38, w * 0.38, y + 0.021, z + d * 0.38, 'Flash', 'c', None, 0)


@coisa('poste_rua', 0.44, 0.44, 7.6, solido=[(-0.14, 0, -0.14, 0.14, 7.4, 0.14)], variantes=2, familia='rua')
def posteRua(b, i, luz=True):
    k = b.k
    k.torneia([(0.21, 0), (0.21, 0.14), (0.17, 0.2), (0.145, 1.0), (0.105, 7.6)], 'Concrete', 8)
    for y in (1.6, 6.0): k.torneia([(0.15, y), (0.15, y + 0.07)], 'SteelGrayDark', 8)
    for z in (-1, 1):
        for y in (7.0, 6.4): b.d.torneia([(0.035, 0), (0.05, 0.04), (0.03, 0.07), (0.05, 0.1), (0.02, 0.14)], 'HullRed', 6, (0, y + 0.05, z * 0.72))
    for y in (7.0, 6.4): k.quina(-0.05, y - 0.05, -0.85, 0.05, y + 0.05, 0.85, 'WoodDark')
    if luz:
        k.path([(0, 5.9, 0.08), (0, 6.5, 0.45), (0, 6.75, 1.1), (0, 6.74, 1.5)], [0.045, 0.045, 0.04, 0.035], 6, 'SteelGrayDark')
        cabecaLuz(b, 6.62, 1.72)
    if i: b.d.torneia([(0.26, 0), (0.29, 0.05), (0.29, 0.78), (0.24, 0.86), (0.08, 0.95)], 'SteelGrayLight', 9, (0.42, 5.1, 0))
    if i: b.d.quina(0.1, 5.35, -0.05, 0.2, 5.8, 0.05, 'MetalDark')


@coisa('poste_praca', 0.5, 0.5, 4.1, solido=[(-0.12, 0, -0.12, 0.12, 4.0, 0.12)], familia='rua')
def postePraca(b):
    k, cor = b.k, 'PaintGreen'
    k.torneia([(0.23, 0), (0.23, 0.1), (0.17, 0.16), (0.15, 0.5), (0.1, 0.62), (0.075, 0.8), (0.065, 3.2), (0.11, 3.28), (0.06, 3.36), (0.14, 3.44)], cor, 8)
    b.g.torneia([(0.12, 3.44), (0.19, 3.86)], 'Flash', 6, tampas=(False, False), liso=False)
    k.torneia([(0.27, 3.86), (0.25, 3.92), (0.09, 4.03), (0.04, 4.1)], cor, 8)
    for q in range(6):
        a = math.tau * (q + 0.5) / 6
        k.viga((math.cos(a) * 0.125, 3.44, math.sin(a) * 0.125), (math.cos(a) * 0.2, 3.88, math.sin(a) * 0.2), 0.025, 0.025, cor, 0)


@coisa('banco_praca', 1.9, 0.68, 0.86, solido=[(-0.95, 0, -0.3, 0.95, 0.46, 0.3), (-0.95, 0.46, -0.34, 0.95, 0.86, -0.16)], frente=0.4, familia='rua')
def bancoPraca(b):
    k = b.m
    for s in (-1, 1):

        cx(k, s * 0.72, 0, 0.02, 0.12, 0.4, 0.5, cinza, ch=0.02)
        k.viga((s * 0.72, 0.36, -0.22), (s * 0.72, 0.86, -0.32), 0.09, 0.05, 'PaintGreen')
    for i in range(4): cx(k, 0, 0.4, -0.15 + i * 0.125, 1.88, 0.045, 0.1, ('PlankDark', 'WoodLight')[i % 2])
    for i in range(3): k.quina(-0.94, 0.52 + i * 0.12, -0.25 - i * 0.024, 0.94, 0.61 + i * 0.12, -0.215 - i * 0.024, ('PlankDark', 'WoodLight')[i % 2])


@coisa('banco_concreto', 1.8, 0.5, 0.46, frente=0.3, familia='rua')
def bancoConcreto(b):
    for s in (-1, 1): cx(b.m, s * 0.6, 0, 0, 0.24, 0.36, 0.4, cinza, 'b', ch=0.03)
    cx(b.m, 0, 0.36, 0, 1.8, 0.1, 0.5, claro, ch=0.025)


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


@coisa('orelhao', 0.84, 0.9, 2.24, solido=[(-0.1, 0, -0.32, 0.1, 1.1, -0.12), (-0.4, 1.1, -0.38, 0.4, 2.2, 0.0)], frente=0.5, variantes=2, familia='rua')
def orelhao(b, i):
    k, cor = b.m, ('ClothOrange', 'LabTeal')[i]
    k.torneia([(0.13, 0), (0.13, 0.04), (0.055, 0.07), (0.055, 1.3)], 'SteelGrayDark', 8, (0, 0, -0.24))
    n, aneis = 12, []
    for f, r in ((0.0, 1.0), (0.24, 1.0), (0.5, 0.86), (0.72, 0.55), (0.82, 0.16)): aneis.append([(math.cos(math.tau * j / n) * 0.41 * r, 1.62 + math.sin(math.tau * j / n) * 0.6 * r * (1.0 if math.sin(math.tau * j / n) > 0 else 0.86), 0.42 - f) for j in range(n)])
    dentro = [[(x * 0.93, 1.62 + (y - 1.62) * 0.94, max(z, -0.34)) for x, y, z in a] for a in aneis[:4]]
    k.rings(dentro[::-1] + aneis, lambda a, _: 'EyeWhite' if a < 3 else cor, (True, True), True)
    cx(k, 0, 1.38, -0.24, 0.3, 0.42, 0.16, 'SteelGrayLight')
    cx(k, -0.09, 1.42, -0.13, 0.07, 0.3, 0.06, 'Black')
    k.quad((0.0, 1.5, -0.15), (0.13, 1.5, -0.15), (0.13, 1.68, -0.15), (0.0, 1.68, -0.15), 'MetalDark')
    k.path([(-0.09, 1.43, -0.12), (-0.05, 1.22, -0.05), (0.06, 1.24, -0.1), (0.1, 1.4, -0.16)], 0.012, 4, 'MetalLight')


@coisa('ponto_onibus', 4.0, 1.7, 2.75, solido=[(-1.95, 0, -0.75, 1.95, 2.6, -0.6), (-1.6, 0, -0.6, 1.6, 0.46, -0.15), (-2.0, 2.5, -0.85, 2.0, 2.75, 0.85)], frente=0.6, familia='rua')
def pontoOnibus(b):
    k = b.k
    for x in (-1.85, 0, 1.85): k.quina(x - 0.06, 0, -0.74, x + 0.06, 2.5, -0.62, 'LabTeal')
    k.rings([[(-2, 2.5, -0.85), (2, 2.5, -0.85), (2, 2.62, 0.85), (-2, 2.62, 0.85)], [(-2, 2.62, -0.85), (2, 2.62, -0.85), (2, 2.75, 0.85), (-2, 2.75, 0.85)]], lambda a, j: 'PlasterWhite' if j != 2 else 'LabTeal', smooth=False)
    k.quina(-1.8, 0.3, -0.7, 1.8, 1.1, -0.66, 'PlasterWhite')
    b.v.quina(-1.8, 1.16, -0.69, 1.8, 2.3, -0.67, 'Glass', '', None, 0)
    for i in range(3): cx(k, 0, 0.42, -0.5 + i * 0.13, 3.2, 0.045, 0.11, 'PlankDark')
    for x in (-1.3, 1.3): cx(k, x, 0, -0.38, 0.1, 0.42, 0.34, 'SteelGrayDark')
    b.d.quina(1.1, 1.25, -0.655, 1.72, 2.1, -0.635, 'Paper')
    b.d.quad((1.15, 1.7, -0.625), (1.67, 1.7, -0.625), (1.67, 2.05, -0.625), (1.15, 2.05, -0.625), 'ClothBlue')
    b.g.quina(-1.2, 2.42, -0.06, 1.2, 2.47, 0.06, 'Flash', '', None, 0)
    escrita(b, 'PORTO COQUEIRO', 0, 2.685, 0.862, 0, 0.09, 'EyeWhite')


@coisa('lixeira_rua', 0.44, 0.44, 0.98, familia='rua', variantes=2)
def lixeiraRua(b, i):
    k, cor = b.m, ('ClothOrange', 'PaintGreen')[i]
    k.torneia([(0.17, 0), (0.17, 0.03), (0.05, 0.05), (0.05, 0.2), (0.15, 0.22), (0.21, 0.92), (0.22, 0.98), (0.17, 0.98), (0.16, 0.7)], lambda a, _: 'SteelGrayDark' if a < 3 else cor if a < 7 else 'Black', 10)
    k.blob((0.04, 0.8, 0.02), (0.13, 0.09, 0.12), 'Paper', 0, 0.3, 4)


@coisa('saco_lixo', 0.96, 0.74, 0.55, familia='rua', variantes=3)
def sacoLixo(b, i):
    rng = random.Random(i)
    for q, (x, z, r) in enumerate(((-0.17, 0.02, 0.29), (0.21, -0.07, 0.25), (0.06, 0.18, 0.19))[:3 if i else 2]):
        cor = ('Black', 'ClothBlack', 'ClothNavy')[(q + i) % 3]
        b.m.blob((x, r * 0.72, z), (r, r * 0.8, r), cor, 1, 0.12, q + i, False, False, 0, -r * 0.72)
        b.m.torneia([(0.05, 0), (0.03, 0.05), (0.07, 0.13)], cor, 6, (x + 0.02, r * 1.44, z))


@coisa('cacamba', 3.3, 1.7, 1.35, familia='rua', variantes=2, solido=[(-1.6, 0, -0.85, 1.6, 1.1, 0.85)])
def cacamba(b, i):
    k, cor = b.m, ('MechaYellow', 'ClothBlue')[i]
    fora = [[(-0.95, 0.1, z), (0.95, 0.1, z), (1.6, 1.1, z), (-1.6, 1.1, z)] for z in (-0.8, 0.8)]
    k.rings(fora, cor, smooth=False)
    k.quad((-1.52, 1.106, -0.72), (-1.52, 1.106, 0.72), (1.52, 1.106, 0.72), (1.52, 1.106, -0.72), 'Soil')
    for z in (-0.82, 0.82): cx(k, 0, 1.04, z, 3.3, 0.1, 0.07, cor)
    for x in (-1.6, 1.6): cx(k, x, 1.04, 0, 0.08, 0.1, 1.6, cor)
    for x in (-0.6, 0.6): cx(k, x, 0, 0, 0.18, 0.11, 1.5, 'MetalDark')
    for z in (-0.82, 0.82):
        for x in (-0.55, 0.55): k.viga((x * 0.9, 0.12, z), (x * 1.3, 1.05, z), 0.09, 0.05, cor)
    rng = random.Random(i + 8)
    for q in range(9): k.box((rng.uniform(-1.2, 1.2), 1.13, rng.uniform(-0.5, 0.5)), (rng.uniform(0.2, 0.7), rng.uniform(0.1, 0.24), rng.uniform(0.15, 0.4)), rng.choice(('PlasterCream', 'Brick', 'PlankDark', 'Concrete', 'Paper')), (rng.uniform(0, 90), rng.uniform(-20, 20), 0))
    k.blob((0.7, 1.12, 0.1), (0.3, 0.2, 0.3), 'Black', 1, 0.15, 5)


@coisa('hidrante', 0.42, 0.4, 0.8, familia='rua')
def hidrante(b):
    k = b.m
    k.torneia([(0.16, 0), (0.16, 0.06), (0.11, 0.08), (0.11, 0.52), (0.15, 0.54), (0.15, 0.58), (0.12, 0.6), (0.1, 0.7), (0.035, 0.74), (0.035, 0.8)], 'Red', 9)
    k.torneia([(0.06, -0.21), (0.06, 0.21)], 'Red', 8, (0, 0.42, 0), 'x')
    k.torneia([(0.075, 0.1), (0.075, 0.2)], 'Brass', 8, (0, 0.4, 0), 'z')


@coisa('placa_rua', 0.86, 0.16, 2.75, solido=[(-0.05, 0, -0.05, 0.05, 2.7, 0.05)], familia='rua')
def placaRua(b, rua='AVENIDA CENTRAL', outra=''):
    b.k.torneia([(0.045, 0), (0.045, 2.75)], 'SteelGrayLight', 7)
    for y, t in ((2.42, rua), (2.14, outra)):
        if not t: continue
        b.k.quina(-0.43, y, -0.055, 0.43, y + 0.24, 0.055, 'ClothNavy', '', None, 0)
        for g in (0, 180): escrita(b, t, 0, y + 0.12, 0.058 if g == 0 else -0.058, g, 0.1, 'EyeWhite', largura=0.76)


@coisa('placa_pare', 0.64, 0.14, 2.5, solido=[(-0.05, 0, -0.05, 0.05, 2.5, 0.05)], variantes=3, familia='rua')
def placaPare(b, i):
    b.k.torneia([(0.035, 0), (0.035, 2.2)], 'SteelGrayLight', 7)
    n = (8, 14, 14)[i]
    disco = lambda r: [(math.cos(math.tau * (q + 0.5) / n) * r, 2.18 + math.sin(math.tau * (q + 0.5) / n) * r) for q in range(n)]
    b.k.chapa(disco(0.32), 0.03, 0.05, 'Red', 'SteelGrayDark')
    if i:
        b.d.chapa(disco(0.25), 0.05, 0.054, 'EyeWhite')
        escrita(b, ('40', 'E')[i - 1], 0, 2.18, 0.057, 0, 0.24, 'Black')
    else: escrita(b, 'PARE', 0, 2.18, 0.053, 0, 0.17, 'EyeWhite')


@coisa('semaforo', 0.44, 0.44, 5.4, solido=[(-0.1, 0, -0.1, 0.1, 5.2, 0.1)], familia='rua')
def semaforo(b):
    k = b.k
    k.torneia([(0.17, 0), (0.17, 0.1), (0.09, 0.14), (0.075, 5.3)], 'MechaYellow', 8)
    k.path([(0, 5.1, 0), (0, 5.3, 0.5), (0, 5.35, 2.7)], [0.06, 0.055, 0.045], 6, 'MechaYellow')
    for y, z in ((4.2, 2.6), (2.5, 0.0)):
        x = 0.22 if z == 0 else 0
        with b.frame(x, y, z, -90 if z else 90):
            cx(k, 0, 0, 0, 0.3, 0.98, 0.22, 'MetalDark')
            for q, cor in enumerate(('JungleGrassDark', 'BrassDark', 'Red')):
                k.torneia([(0.105, 0.11), (0.115, 0.24)], 'MetalDark', 8, (0, 0.18 + q * 0.31, 0), 'z')
                (b.g if q == 1 else b.d).torneia([(0.095, 0.24), (0.07, 0.262)], 'HotSpark' if q == 1 else cor, 8, (0, 0.18 + q * 0.31, 0), 'z')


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


cargas = ('HullRed', 'ClothBlue', 'PaintGreen', 'ClothOrange', 'LabTeal', 'Rust')
marcas = ('MARE ALTA', 'COQUEIRO', 'ATLAS SUL', 'BRISA', 'PORTOLUZ', 'LONGE MAR')


def conteinerCorpo(b, cor, marca, aberto=False, comp=6.06, w=2.44, h=2.59):
    k = b.k
    L, W = comp / 2, w / 2
    for x in (-L + 0.08, L - 0.08):
        for z in (-W + 0.08, W - 0.08): k.quina(x - 0.08, 0, z - 0.08, x + 0.08, h, z + 0.08, cor)
    for z in (-W + 0.06, W - 0.06):
        for y in (0, h - 0.13): k.quina(-L + 0.16, y, z - 0.06, L - 0.16, y + 0.13, z + 0.06, cor)
    n = 22
    for s in (-1, 1):
        pts = [(-L + 0.16 + (2 * L - 0.32) * i / n, s * (W - (0.05 if i % 4 in (1, 2) else 0.11))) for i in range(n + 1)]
        for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
            q = [(x0, 0.13, z0), (x1, 0.13, z1), (x1, h - 0.13, z1), (x0, h - 0.13, z0)]
            k.quad(*(q if s > 0 else q[::-1]), cor)
            if aberto: k.quad(*(q[::-1] if s > 0 else q), 'SteelGrayDark')
    k.quina(-L, h - 0.06, -W + 0.1, L, h - 0.012, W - 0.1, cor, 'b' if not aberto else '')
    k.quina(-L + 0.05, 0.06, -W + 0.1, L - 0.05, 0.16, W - 0.1, 'PlankDark')
    k.quina(-L + 0.02, 0.13, -W + 0.16, -L + 0.08, h - 0.06, W - 0.16, cor)
    if not aberto: k.quina(L - 0.14, 0.13, -W + 0.1, L - 0.08, h - 0.1, W - 0.1, 'Black', '', None, 0)
    for x in ((L,) if not aberto else ()):
        for s in (-1, 1):
            k.quina(x - 0.07, 0.13, min(0.01 * s, s * (W - 0.16)), x - 0.02, h - 0.13, max(0.01 * s, s * (W - 0.16)), cor)
            for t in (0.3, 0.75): b.d.torneia([(0.02, 0.2), (0.02, h - 0.2)], 'SteelGrayLight', 5, (x + 0.005, 0, s * t))
            b.d.quina(x - 0.01, 1.05, s * 0.3 - 0.02, x + 0.03, 1.1, s * 0.75 + 0.02 * s, 'SteelGrayLight', '', None, 0)
    if aberto:
        for s in (-1, 1):
            with b.frame(L - 0.02, 0, s * (W - 0.1), -s * 24):
                k.quina(0, 0.13, -0.03, 1.12, h - 0.13, 0.03, cor)
                b.solido(0, 0.1, -0.04, 1.12, h - 0.13, 0.04)
    for s in (-1, 1): escrita(b, marca, -s * 0.4, h * 0.62, s * (W - 0.035), 0 if s > 0 else 180, 0.5, 'EyeWhite', largura=3.6)


@coisa('conteiner', 6.1, 2.5, 2.6, familia='cais', variantes=6)
def conteiner(b, i): conteinerCorpo(b, cargas[i], marcas[i])


@coisa('conteiner_aberto', 6.1, 2.5, 2.6, familia='cais', variantes=3, solido=[(-3.03, 0, -1.22, 3.0, 0.16, 1.22), (-3.03, 0, -1.22, 3.03, 2.59, -1.08), (-3.03, 0, 1.08, 3.03, 2.59, 1.22), (-3.03, 0, -1.22, -2.93, 2.59, 1.22), (-3.03, 2.5, -1.22, 3.03, 2.59, 1.22)])
def conteinerAberto(b, i): conteinerCorpo(b, cargas[(i + 3) % 6], marcas[(i + 3) % 6], True)


@coisa('refletor_cais', 0.7, 0.7, 8.8, solido=[(-0.16, 0, -0.16, 0.16, 8.5, 0.16)], familia='cais')
def refletorCais(b):
    k = b.k
    cx(k, 0, 0, 0, 0.7, 0.3, 0.7, cinza, 'b')
    k.torneia([(0.13, 0.3), (0.08, 8.4)], 'SteelGrayLight', 8)
    k.quina(-0.75, 8.35, -0.05, 0.75, 8.45, 0.05, 'SteelGrayDark')
    for x in (-0.5, 0.5):
        with b.frame(x, 8.42, 0.12, 0, 28):
            cx(k, 0, 0, 0, 0.44, 0.34, 0.24, 'SteelGrayDark')
            b.g.quad((-0.18, 0.04, 0.132), (0.18, 0.04, 0.132), (0.18, 0.3, 0.132), (-0.18, 0.3, 0.132), 'Flash')


@coisa('mesa_guarda_sol', 2.6, 2.6, 2.5, familia='rua', variantes=3, solido=[(-0.45, 0, -0.45, 0.45, 0.74, 0.45)], tampos=((0.74, -0.42, 0.42, -0.42, 0.42),))
def mesaGuardaSol(b, i):
    k = b.m
    k.torneia([(0.3, 0), (0.3, 0.05), (0.05, 0.08), (0.05, 0.7), (0.5, 0.71), (0.5, 0.74)], 'EyeWhite', 12, liso=False)
    k.torneia([(0.025, 0.74), (0.025, 2.4)], 'SteelGrayLight', 6)
    cores = (('Red', 'EyeWhite'), ('ClothBlue', 'EyeWhite'), ('ClothYellow', 'EyeWhite'))[i]
    n = 12
    anel = lambda r, y: [(math.cos(math.tau * q / n) * r, y, math.sin(math.tau * q / n) * r) for q in range(n)]
    k.rings([anel(1.28, 1.95), anel(1.3, 2.1), anel(0.7, 2.34), anel(0.03, 2.5)], lambda a, q: cores[q % 2], (False, True), False)
    k.rings([anel(1.27, 1.95), anel(1.27, 2.08), anel(0.68, 2.31), anel(0.03, 2.46)][::-1], lambda a, q: cores[q % 2], (True, False), False, True)


@coisa('cadeira_plastico', 0.56, 0.56, 0.84, familia='rua', variantes=2, frente=0.0)
def cadeiraPlastico(b, i):
    k, cor = b.m, ('EyeWhite', 'ClothYellow')[i]
    for x in (-0.22, 0.22):
        for z, t in ((0.22, 0.6), (-0.2, 0.6)): k.viga((x * 1.12, 0, z * 1.12), (x, t, z), 0.045, 0.04, cor)
        k.quina(x * 1.08 - 0.03, 0.6, -0.24, x * 1.08 + 0.03, 0.64, 0.24, cor)
    k.quina(-0.23, 0.4, -0.22, 0.23, 0.435, 0.24, cor)
    k.box((0, 0.63, -0.245), (0.46, 0.4, 0.035), cor, (0, -8, 0), 0.015)


@coisa('banca_jornal', 3.0, 2.1, 2.75, familia='rua', solido=[(-1.5, 0, -1.05, 1.5, 2.5, 0.35), (-1.6, 2.35, 0.35, 1.6, 2.6, 1.05)], frente=0.3)
def bancaJornal(b):
    k = b.k
    k.quina(-1.45, 0, -1.02, 1.45, 2.5, 0.3, 'PaintGreen')
    k.rings([[(-1.5, 2.5, -1.05), (1.5, 2.5, -1.05), (1.5, 2.5, 0.36), (-1.5, 2.5, 0.36)], [(-1.5, 2.62, -1.05), (1.5, 2.62, -1.05), (1.5, 2.62, 0.36), (-1.5, 2.62, 0.36)], [(-1.1, 2.75, -0.7), (1.1, 2.75, -0.7), (1.1, 2.75, 0.05), (-1.1, 2.75, 0.05)]], 'SteelGrayDark', smooth=False)
    for i in range(10):
        x0, x1 = -1.5 + i * 0.3, -1.2 + i * 0.3
        k.rings([[(x0, 2.42, 0.32), (x1, 2.42, 0.32), (x1, 2.46, 0.32), (x0, 2.46, 0.32)], [(x0, 2.2, 1.04), (x1, 2.2, 1.04), (x1, 2.24, 1.04), (x0, 2.24, 1.04)]], ('ClothGreen', 'EyeWhite')[i % 2], smooth=False)
    k.quina(-1.3, 0.75, 0.29, 1.3, 2.1, 0.32, 'Black', '', None, 0)
    rng = random.Random(6)
    for l in range(3):
        k.quina(-1.3, 0.8 + l * 0.42, 0.3, 1.3, 0.83 + l * 0.42, 0.42, 'SteelGrayLight', '', None, 0)
        for q in range(9):
            x, cor = -1.17 + q * 0.29, rng.choice(('ClothBlue', 'Red', 'ClothYellow', 'Paper', 'PlasterPink', 'LabTeal', 'ClothGreen'))
            with b.frame(x, 0.835 + l * 0.42, 0.38, 0, -10):
                b.d.quina(-0.115, 0, -0.012, 0.115, 0.31, 0.012, cor, '', None, 0)
                b.d.quad((-0.09, 0.22, 0.018), (0.09, 0.22, 0.018), (0.09, 0.28, 0.018), (-0.09, 0.28, 0.018), 'EyeWhite')

    escrita(b, 'JORNAIS', 0, 0.45, 0.305, 0, 0.3, 'EyeWhite')


@coisa('carrinho_coco', 1.86, 1.0, 2.3, familia='rua', solido=[(-0.75, 0, -0.4, 0.75, 1.0, 0.4)], frente=0.4)
def carrinhoCoco(b):
    k = b.m
    k.quina(-0.7, 0.32, -0.38, 0.7, 0.95, 0.38, 'PlasterMint')
    k.quina(-0.76, 0.95, -0.43, 0.76, 1.0, 0.43, 'SteelGrayLight')
    for z in (-0.41, 0.41): k.torneia([(0.27, -0.03), (0.27, 0.03)], 'Rubber', 12, (0.35, 0.27, z), 'z', liso=False)
    cx(k, -0.55, 0, 0, 0.06, 0.33, 0.5, 'SteelGrayDark')
    for x in (-0.68, 0.68):
        for z in (-0.35, 0.35): k.viga((x, 1.0, z), (x, 2.0, z), 0.035, 0.035, 'SteelGrayLight', 0)
    for i in range(6):
        x0, x1 = -0.85 + i * 1.7 / 6, -0.85 + (i + 1) * 1.7 / 6
        k.rings([[(x0, 2.0, -0.5), (x1, 2.0, -0.5), (x1, 2.28, 0), (x0, 2.28, 0)], [(x0, 2.0, 0.5), (x1, 2.0, 0.5), (x1, 2.3, 0.01), (x0, 2.3, 0.01)]], ('ClothGreen', 'EyeWhite')[i % 2], smooth=False)
    for i in range(8): k.blob((-0.5 + 0.2 * (i % 4) + 0.1 * (i // 4), 1.1, -0.12 + 0.2 * (i // 4)), 0.115, ('JungleGrass', 'JungleGrassDark')[i % 2], 1, 0, i, True)
    escrita(b, 'COCO GELADO', 0, 0.66, 0.384, 0, 0.17, 'PaintGreen', largura=1.2)


@coisa('caixa_agua', 1.5, 1.5, 1.25, familia='telhado')
def caixaAgua(b):
    b.k.torneia([(0.58, 0), (0.72, 0.95), (0.75, 0.96), (0.75, 1.03), (0.6, 1.16), (0.2, 1.25)], 'ClothBlue', 14)
    b.k.tube((0.6, 0.12, 0), (0.75, 0.12, 0), 0.03, None, 5, 'EyeWhite')


@coisa('antena_tv', 0.9, 1.2, 2.3, familia='telhado', solido=None)
def antenaTv(b):
    k = b.k
    k.torneia([(0.022, 0), (0.022, 2.3)], 'SteelGrayLight', 5)
    k.viga((0, 2.1, -0.6), (0, 2.1, 0.6), 0.025, 0.025, 'SteelGrayLight', 0)
    for i in range(6): k.viga((-0.45 + i * 0.04, 2.1, -0.55 + i * 0.22), (0.45 - i * 0.04, 2.1, -0.55 + i * 0.22), 0.015, 0.015, 'SteelGrayLight', 0)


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
