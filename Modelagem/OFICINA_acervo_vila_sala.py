from OFICINA_acervo_vila_kit import *
from OFICINA_acervo_forma_casa import *


def molduraVila(p, w, h):
    frisa(p, -w / 2, 0, w / 2, h, ((0, 0), (0, 0.028), (0.007, 0.042), (0.02, 0.052), (0.032, 0.046), (0.04, 0.034), (0.05, 0.038), (0.056, 0.032), (0.06, 0.012)), ('RootDark', 'WoodDark', 'RoofShingle', 'WoodDark', 'RootDark', 'AgedGold', 'Brass', 'AgedGoldDark'))
    for sx in (-1, 1):
        for y, sy in ((0, 1), (h, -1)):
            for a, b, r in ((0.026, 0.026, 0.018), (0.062, 0.024, 0.011), (0.024, 0.062, 0.011)): p.torno([(r, 0.044), (r * 0.8, 0.054), (r * 0.3, 0.058)], 'AgedGold', 10, (sx * (w / 2 - a), y + sy * b, 0), 'z', em='d')


@peca('mesa_taverna', 2.0, 0.9, 0.78, tampos=[(0.78, -0.92, 0.92, -0.38, 0.38)])
def mesaTaverna(b): mesa(b.m, 2.0, 0.9, 0.78, 4, (-0.68, 0.68))


@peca('mesa_longa', 4.0, 1.0, 0.78, tampos=[(0.78, -1.9, 1.9, -0.42, 0.42)])
def mesaLonga(b): mesa(b.m, 4.0, 1.0, 0.78, 4, (-1.6, 0, 1.6), escuras, 'BarkDark', 2)


@fino('mesa_redonda', 1.24, 1.24, 0.77, 'mesa redonda de tábuas com aro, coluna torneada e quatro pés curvos', tampos=[(0.77, -0.42, 0.42, -0.42, 0.42)], familia='vila', variantes=2)
def mesaRedonda(p, rng, i):
    claro, escuro, pe = (('PlankLight', 'LogLight', 'WoodDark'), ('PlankDark', 'WoodDark', 'RootDark'))[i]
    n, r, larg = 7, 0.545, 1.09 / 7
    for k in range(n):
        a, c = -r + k * larg + 0.0015, -r + (k + 1) * larg - 0.0015
        lado = lambda z, s: s * math.sqrt(max(0.0, r * r - z * z))
        borda = [(lado(a + (c - a) * q / 4, -1), a + (c - a) * q / 4) for q in range(5)] + [(lado(c + (a - c) * q / 4, 1), c + (a - c) * q / 4) for q in range(5)]
        borda = [q for j, q in enumerate(borda) if math.dist(q, borda[j - 1]) > 0.004]
        laminaFina(p, borda, 0.032, escuro if k in (1, 4) else claro, lambda u, v, t: (u, 0.736 + t, v), 0.003)
    aro = [(0.543, 0.7), (0.606, 0.7), (0.617, 0.71), (0.617, 0.752), (0.606, 0.766), (0.555, 0.77), (0.543, 0.765)]
    p.aneis([[(math.cos(math.tau * k / 40) * q, y, math.sin(math.tau * k / 40) * q) for k in range(40)] for q, y in aro], pe, (False, False))
    p.torno([(0.55, 0.722), (0.55, 0.737)], pe, 32)
    for g in (0, 90):
        c, s = math.cos(math.radians(g)), math.sin(math.radians(g))
        p.barra((-0.5 * c, 0.705, -0.5 * s), (0.5 * c, 0.705, 0.5 * s), 0.07, 0.04, pe)
    p.torno([(0.05, 0.1), (0.085, 0.12), (0.095, 0.17), (0.09, 0.22), (0.062, 0.25), (0.052, 0.28), (0.07, 0.31), (0.098, 0.37), (0.1, 0.42), (0.075, 0.5), (0.05, 0.56), (0.048, 0.6), (0.07, 0.625), (0.075, 0.645), (0.12, 0.68), (0.12, 0.692)], pe, 22)
    for k in range(4):
        a = math.radians(k * 90 + 45)
        c, s = math.cos(a), math.sin(a)
        curva = suaveFina([(0.04 * c, 0.2, 0.04 * s), (0.16 * c, 0.2, 0.16 * s), (0.28 * c, 0.13, 0.28 * s), (0.38 * c, 0.05, 0.38 * s), (0.47 * c, 0.028, 0.47 * s)], 4)
        varreFina(p, curva, 0.055, 0.055, pe, (-s, 0, c), r=0.012)
        p.torno([(0.032, 0), (0.036, 0.01), (0.03, 0.03)], 'Brass', 12, (0.455 * c, 0, 0.455 * s))


@fino('mesa_pequena', 0.7, 0.7, 0.74, tampos=[(0.74, -0.3, 0.3, -0.3, 0.3)], familia='vila', variantes=3)
def mesaPequena(p, rng, i):
    m, topo, gav = (('WoodDark', 'PlankLight', 'PlankDark'), ('BirchBark', 'LogLight', 'BirchBark'), ('RootDark', 'RoofShingle', 'WoodDark'))[i]
    for k in range(5):
        x = -0.28 + k * 0.14
        p.bloco(x - 0.0692, 0.708, -0.35, x + 0.0692, 0.74, 0.35, topo if (k * 3 + i) % 4 else {'PlankLight': 'LogLight', 'LogLight': 'PlankLight', 'RoofShingle': 'WoodDark'}[topo], 0.006)
    for sx in (-1, 1):
        for sz in (-1, 1):
            p.bloco(sx * 0.285 - 0.03, 0.56, sz * 0.285 - 0.03, sx * 0.285 + 0.03, 0.71, sz * 0.285 + 0.03, m, 0.006)
            torneadaFina(p, sx * 0.285, sz * 0.285, 0, 0.565, 0.029, m, (0, 0), 12, perfil=((0, 0.5), (0.05, 0.72), (0.09, 0.95), (0.12, 0.6), (0.15, 0.62), (0.45, 0.98), (0.72, 0.84), (0.8, 0.66), (0.84, 1.0), (0.88, 1.0), (0.91, 0.72), (0.96, 1.02), (1.0, 1.02)))
        p.bloco(sx * 0.295 - 0.011, 0.595, -0.26, sx * 0.295 + 0.011, 0.708, 0.26, m)
    p.bloco(-0.26, 0.595, -0.306, 0.26, 0.708, -0.284, m)
    p.bloco(-0.26, 0.595, 0.284, 0.26, 0.708, 0.302, m)
    p.bloco(-0.2, 0.612, 0.3, 0.2, 0.698, 0.313, gav, 0.006)
    p.torno([(0.008, 0.31), (0.008, 0.32), (0.015, 0.328), (0.013, 0.337), (0.003, 0.34)], 'Brass', 12, (0, 0.655, 0), 'z')


def espaldar(k, w, z, y0, y1, cor, s=0.05, inclina=0.05):
    for x in (-w / 2 + s / 2, w / 2 - s / 2): k.viga((x, y0, z), (x, y1, z - inclina), s, s, cor)


@peca('cadeira', 0.46, 0.5, 0.96, frente=0.35)
def cadeira(b):
    k = b.m
    tabuas(k, -0.225, 0.43, -0.2, 0.225, 0.47, 0.245, 3, 'x', medias, 1)
    for x in (-0.18, 0.18):
        perna(k, x, 0.2, 0.44, 0.042, 0.055, 'WoodDark')
        cx(k, x, 0.2, 0, 0.028, 0.045, 0.38, 'WoodDark')
        k.viga((x, 0, -0.2), (x, 0.45, -0.185), 0.05, 0.05, 'WoodDark')
        k.viga((x, 0.44, -0.185), (x, 0.93, -0.22), 0.05, 0.05, 'WoodDark')
    cx(k, 0, 0.26, 0.2, 0.34, 0.045, 0.028, 'WoodDark')
    for y, h, z in ((0.58, 0.07, -0.197), (0.7, 0.07, -0.206)): cx(k, 0, y, z, 0.34, h, 0.024, 'PlankDark')
    k.chapa([(-0.21, 0.83), (0.21, 0.83), (0.21, 0.9), (0.12, 0.945), (-0.12, 0.945), (-0.21, 0.9)], -0.24, -0.19, 'PlankDark')


@peca('cadeira_alta', 0.62, 0.62, 1.42, frente=0.4)
def cadeiraAlta(b):
    k = b.m
    cx(k, 0, 0.36, 0, 0.58, 0.08, 0.56, 'WoodDark')
    fofo(k, 0, 0.43, 0.02, 0.48, 0.09, 0.47, 'CastleBanner')
    for x in (-0.26, 0.26):
        torneada(k, x, 0.24, 0.37, 0.034, 'WoodDark')
        torneada(k, x, 0.24, 0.27, 0.028, 'WoodDark', 0.43)
        cx(k, x, 0.68, 0.01, 0.07, 0.05, 0.56, 'WoodDark')
        k.quina(x - 0.035, 0, -0.29, x + 0.035, 1.3, -0.22, 'WoodDark')
        k.torneia([(0.026, 0), (0.042, 0.03), (0.04, 0.065), (0.01, 0.1)], 'AgedGold', 8, (x, 1.3, -0.255))
    cx(k, 0, 0.44, -0.255, 0.46, 0.8, 0.045, 'BarkDark')
    fofo(k, 0, 0.56, -0.215, 0.38, 0.6, 0.06, 'CastleBanner')
    k.chapa([(-0.23, 1.22), (0.23, 1.22), (0.23, 1.29), (0.1, 1.33), (0, 1.4), (-0.1, 1.33), (-0.23, 1.29)], -0.28, -0.225, 'WoodDark')
    losango(k, 0, 1.3, -0.225, 0.07, 0.11, 'AgedGold', 0.012)


@fino('banco', 2.0, 0.37, 0.46, frente=0.3, familia='vila', variantes=2)
def banco(p, rng, i):
    topo, pe = (('PlankLight', 'WoodDark'), ('PlankDark', 'RootDark'))[i]
    for s in (-1, 1):
        borda = [(-1.0, s * 0.006), (-0.99, s * 0.165), (-0.6, s * 0.18), (-0.15, s * 0.172), (0.3, s * 0.182), (0.7, s * 0.174), (0.985, s * 0.168), (1.0, s * 0.006)]
        laminaFina(p, borda, 0.055, topo if s > 0 or i else 'LogLight', lambda u, v, t: (u, 0.405 + t, v), 0.009)
    for s in (-1, 1):
        x = s * 0.68
        perfil = [(-0.15, 0), (-0.065, 0), (-0.04, 0.05), (0.04, 0.05), (0.065, 0), (0.15, 0), (0.125, 0.14), (0.085, 0.24), (0.1, 0.33), (0.145, 0.406), (-0.145, 0.406), (-0.1, 0.33), (-0.085, 0.24), (-0.125, 0.14)]
        laminaFina(p, perfil, 0.055, pe, lambda u, v, t, x=x: (x - 0.0275 + t, v, u), 0.007)
        varreFina(p, [(x + s * 0.02, 0.2, 0), (x + s * 0.11, 0.2, 0)], 0.028, 0.075, pe, (0, 0, 1))
        p.bloco(x + s * 0.052 - 0.012, 0.15, -0.012, x + s * 0.052 + 0.012, 0.255, 0.012, topo, 0.0, em='d')
        for z in (-0.09, 0.09): p.torno([(0.012, 0.455), (0.0105, 0.4615)], pe, 8, (x, 0, z), em='d')
    varreFina(p, [(-0.67, 0.2, 0), (0.67, 0.2, 0)], 0.032, 0.09, pe, (0, 0, 1))


def banquinho(k, r, h, pe, cor='PlankDark'):
    k.torneia([(r * 0.88, h - 0.055), (r, h - 0.04), (r, h - 0.015), (r * 0.93, h)], cor, 12)
    for i in range(3 if h < 0.6 else 4):
        a = math.tau * i / (3 if h < 0.6 else 4) + 0.5
        k.tube((math.cos(a) * pe, 0, math.sin(a) * pe), (math.cos(a) * r * 0.6, h - 0.05, math.sin(a) * r * 0.6), 0.024, 0.03, 6, 'WoodDark')


@fino('banqueta', 0.42, 0.42, 0.46, familia='vila', variantes=3)
def banqueta(p, rng, i):
    m, topo = ('WoodDark', 'BirchBark', 'RoofShingle')[i], ('PlankLight', 'LabTeal', 'PlankDark')[i]
    n = 3 if i != 1 else 4
    p.torno([(0.03, 0.408), (0.165, 0.41), (0.186, 0.418), (0.192, 0.43), (0.19, 0.448), (0.178, 0.458), (0.15, 0.459), (0.09, 0.452), (0.002, 0.449)], topo, 20)
    if i == 2: p.torno([(0.1925, 0.424), (0.194, 0.431), (0.1925, 0.438)], 'BarkDark', 20, em='d')
    pes_ = []
    for k in range(n):
        a = math.tau * k / n + (math.pi / 4 if n == 4 else 0.52)
        c, s = math.cos(a), math.sin(a)
        torneadaFina(p, c * 0.115, s * 0.115, 0, 0.416, 0.02, m, (c * 0.062, s * 0.062), 10)
        pes_.append((c, s))
        p.torno([(0.012, 0.452), (0.011, 0.4585)], 'WoodDark' if i != 1 else 'BirchBark', 8, (c * 0.115, 0, s * 0.115), em='d')
    for k in range(n):
        (c, s), (u, v) = pes_[k], pes_[(k + 1) % n]
        y = 0.16 + 0.03 * (k % 2)
        r = 0.115 + 0.062 * (1 - y / 0.416)
        p.cano([(c * r, y, s * r), ((c + u) * r / 2, y, (s + v) * r / 2), (u * r, y, v * r)], [0.0085, 0.012, 0.0085], m, 8)


@fino('banqueta_alta', 0.44, 0.44, 0.74, familia='vila', variantes=4)
def banquetaAlta(p, rng, i):
    volta = lambda r, y, n=24: [(math.cos(math.tau * k / n) * r, y, math.sin(math.tau * k / n) * r) for k in range(n)]
    if i == 1:
        p.torno([(0.2, 0), (0.203, 0.008), (0.19, 0.018), (0.12, 0.03), (0.05, 0.045), (0.034, 0.06), (0.03, 0.09), (0.03, 0.4), (0.022, 0.405), (0.022, 0.63), (0.05, 0.645), (0.13, 0.655), (0.13, 0.662)], cromado, 24)
        p.cano(volta(0.155, 0.25), 0.01, cromado, 8, fechado=True)
        for k in range(3): p.cano([(math.cos(k * 2.094) * 0.025, 0.25, math.sin(k * 2.094) * 0.025), (math.cos(k * 2.094) * 0.155, 0.25, math.sin(k * 2.094) * 0.155)], 0.0075, cromado, 7)
        p.torno([(0.165, 0.655), (0.186, 0.66), (0.19, 0.672), (0.19, 0.7), (0.184, 0.708)], cromado, 24)
        p.torno([(0.186, 0.7), (0.188, 0.715), (0.17, 0.734), (0.12, 0.74), (0.03, 0.734), (0.002, 0.733)], 'CrabShell', 24)
        p.torno([(0.013, 0.732), (0.008, 0.738)], 'CastleBannerDark', 10, em='d')
        return
    m, topo, n = ('WoodDark', None, 'WoodLight', 'RoofShingle')[i], ('PlankLight', None, 'Hay', 'ClothNavy')[i], 4
    if i == 2:
        p.torno([(0.14, 0.69), (0.178, 0.692), (0.187, 0.704), (0.187, 0.72), (0.176, 0.73), (0.168, 0.728)], m, 20)
        p.torno([(0.172, 0.726), (0.13, 0.7345), (0.09, 0.7365), (0.05, 0.7375), (0.002, 0.738)], lambda q, k: ('Hay', 'HayDark')[(q + k) % 2], 20)
    elif i == 3:
        p.torno([(0.12, 0.67), (0.18, 0.672), (0.185, 0.682), (0.18, 0.692)], m, 20)
        p.torno([(0.176, 0.69), (0.187, 0.7), (0.186, 0.716), (0.165, 0.732), (0.1, 0.74), (0.002, 0.741)], topo, 20)
        for k in range(20): prego(p, math.cos(k * math.tau / 20) * 0.183, 0.695, math.sin(k * math.tau / 20) * 0.183, 0.005, 'Brass', 'y', 0.008, 5)
    else: p.torno([(0.03, 0.682), (0.16, 0.684), (0.18, 0.692), (0.185, 0.704), (0.183, 0.722), (0.172, 0.733), (0.14, 0.736), (0.08, 0.729), (0.002, 0.727)], topo, 20)
    for k in range(n):
        a = math.tau * (k + 0.5) / n
        c, s = math.cos(a), math.sin(a)
        torneadaFina(p, c * 0.11, s * 0.11, 0, 0.69, 0.0205, m, (c * 0.085, s * 0.085), 10)
        b = a + math.tau / n
        r = lambda y: 0.11 + 0.085 * (1 - y / 0.69)
        for y in ((0.42, 0.5)[k % 2],): p.cano([(c * r(y), y, s * r(y)), (math.cos(b) * r(y), y, math.sin(b) * r(y))], 0.0095, m, 7)
    p.cano(volta(0.173, 0.245, 20), 0.0105, 'BrassDark' if i == 0 else 'SteelGrayDark', 7, fechado=True)


@peca('poltrona', 0.88, 0.86, 1.08, frente=0.45)
def poltrona(b):
    k = b.m
    for x in (-0.34, 0.34):
        for z in (-0.33, 0.33): k.torneia([(0.028, 0), (0.045, 0.12)], 'BarkDark', 8, (x, 0, z))
    cx(k, 0, 0.11, 0, 0.84, 0.07, 0.8, 'WoodDark')
    fofo(k, 0, 0.17, 0.02, 0.62, 0.16, 0.76, 'CastleBannerDark', 0.15)
    fofo(k, 0, 0.3, 0.04, 0.58, 0.16, 0.7, 'CastleBanner', 0.35)
    for x in (-0.35, 0.35):
        fofo(k, x, 0.17, 0.02, 0.15, 0.36, 0.76, 'CastleBannerDark', 0.12)
        k.torneia([(0.07, 0), (0.088, 0.02), (0.088, 0.74), (0.07, 0.76)], 'CastleBanner', 10, (x, 0.56, -0.36), 'z')
        k.torneia([(0.035, 0), (0.02, 0.012)], 'AgedGold', 8, (x, 0.56, 0.399), 'z', (False, True))
    with k.frame(0, 0.17, -0.235, 0, -7):
        fofo(k, 0, 0, 0, 0.82, 0.86, 0.17, 'CastleBannerDark', 0.3)
        fofo(k, 0, 0.27, 0.07, 0.56, 0.52, 0.11, 'CastleBanner', 0.4)
        for x in (-0.13, 0.13):
            for y in (0.42, 0.62): k.cravo(x, y, 0.124, 0.018, 0.01, 'z', 1, 'AgedGold')


def almofadas(k, x0, x1, y0, y1, z, n, cor='PlankDark', borda='WoodDark'):
    passo = (x1 - x0) / n
    for i in range(n): k.almofada(x0 + passo * i + 0.045, x0 + passo * (i + 1) - 0.045, y0, y1, z, 0.022, 0.035, 1, cor, borda)


@peca('balcao', 2.0, 0.66, 1.08, tampos=[(1.08, -1.0, 1.0, -0.26, 0.26)])
def balcao(b):
    k = b.m
    tabuas(k, -1.0, 1.01, -0.33, 1.0, 1.08, 0.33, 2, 'z', ('PlankLight', 'LogLight'), 1, 0)
    k.quina(-1.0, 0, 0.2, 1.0, 1.01, 0.26, 'WoodDark', 'c', None, 0)
    k.quina(-1.0, 0, 0.26, 1.0, 0.12, 0.29, 'BarkDark', 't')
    k.quina(-1.0, 0.94, 0.26, 1.0, 1.01, 0.3, 'BarkDark', 'tc')
    almofadas(k, -1.0, 1.0, 0.19, 0.87, 0.26, 3)
    for x in (-0.97, 0.97): k.quina(x - 0.03, 0, -0.28, x + 0.03, 1.01, 0.2, 'WoodDark', 'fc', None, 0)
    k.quina(-0.94, 0.04, -0.25, 0.94, 0.08, 0.2, 'PlankDark', 'edf')
    k.quina(-0.94, 0.5, -0.25, 0.94, 0.54, 0.2, 'PlankDark', 'edf')
    for i, x in enumerate((-0.75, -0.6, -0.45, 0.2, 0.36)): pote(k, x, 0.54, -0.06, 0.06, 0.2, ('Clay', 'PlasterCream', 'ClothNavy')[i % 3])
    for x in (0.6, 0.72): garrafa(k, x, 0.54, -0.08)


@peca('balcao_canto', 0.66, 0.66, 1.08, tampos=[(1.08, -0.3, 0.26, -0.3, 0.26)])
def balcaoCanto(b):
    k = b.m
    k.quina(-0.33, 1.01, -0.33, 0.33, 1.08, 0.33, 'PlankLight')
    k.quina(-0.33, 0, 0.2, 0.26, 1.01, 0.26, 'WoodDark', 'cd', None, 0)
    k.quina(0.2, 0, -0.33, 0.26, 1.01, 0.2, 'WoodDark', 'cf', None, 0)
    for giro, x0, x1 in ((0, -0.33, 0.26), (90, -0.26, 0.33)):
        with k.frame(0, 0, 0, giro):
            k.quina(x0, 0, 0.26, x1, 0.12, 0.29, 'BarkDark', 'ted')
            k.quina(x0, 0.94, 0.26, x1, 1.01, 0.3, 'BarkDark', 'tced')
            almofadas(k, x0, x1, 0.19, 0.87, 0.26, 1)
    k.quina(0.21, 0, 0.21, 0.305, 1.01, 0.305, 'BarkDark')


def movel(k, w, d, h, prateleiras, lado='WoodDark', fundo='BarkDark', chapa='PlankDark', topo=True):
    for x in (-w / 2 + 0.025, w / 2 - 0.025): k.quina(x - 0.025, 0, -d / 2, x + 0.025, h - 0.05, d / 2, lado)
    k.quina(-w / 2 + 0.05, 0.08, -d / 2, w / 2 - 0.05, h - 0.05, -d / 2 + 0.03, fundo, 'edbc', None, 0)
    for y in prateleiras: k.quina(-w / 2 + 0.05, y - 0.035, -d / 2 + 0.03, w / 2 - 0.05, y, d / 2 - 0.012, chapa, 'edt')
    k.quina(-w / 2 + 0.05, 0, d / 2 - 0.05, w / 2 - 0.05, prateleiras[0] - 0.035, d / 2 - 0.02, lado, 'ed', None, 0)
    if topo: k.quina(-w / 2 - 0.03, h - 0.05, -d / 2, w / 2 + 0.03, h, d / 2 + 0.03, lado)


@peca('prateleira_fundo', 2.0, 0.42, 2.1)
def prateleiraFundo(b):
    k = b.m
    rng = random.Random(4)
    movel(k, 1.94, 0.38, 2.1, (0.12, 0.72, 1.12, 1.52))
    k.quina(-0.03, 0.12, -0.16, 0.03, 2.05, 0.17, 'WoodDark')
    for x in (-0.68, -0.27, 0.27, 0.68): barrilEm(k, (x, 0.35, -0.14), 0.19, 0.3, 'z', 10, simples=True)
    for x in (-0.68, -0.27, 0.27, 0.68):
        for l in (-1, 1): k.quina(x + l * 0.13 - 0.025, 0.12, -0.12, x + l * 0.13 + 0.025, 0.23, 0.12, 'BarkDark', 'b')
        k.tube((x, 0.26, 0.15), (x, 0.26, 0.2), 0.012, 0.012, 6, latao)
    for y, tipo in ((0.72, 0), (1.12, 1), (1.52, 2)):
        for lado in (-1, 1):
            x = lado * 0.5 - 0.36
            while x < lado * 0.5 + 0.37:
                if tipo == 0: caneca(k, x, y, 0.02, 1.2, -60, cheia=False, n=6)
                elif (tipo + (lado > 0)) % 2: garrafa(k, x, y, 0.0, rng.choice(('JungleGrassDark', 'CharMouth', 'VerdigrisDark', 'BrassDark')), rng.uniform(0.95, 1.2), n=6)
                else: pote(k, x, y, 0.0, 0.066, rng.uniform(0.2, 0.27), rng.choice(('Clay', 'PlasterCream', 'ClothNavy')), n=6)
                x += 0.25 + rng.random() * 0.03


@peca('estante_livros', 1.2, 0.42, 2.2, variantes=2)
def estanteLivros(b, i):
    k = b.m
    rng = random.Random(7 + i)
    ys = (0.12, 0.54, 0.94, 1.34, 1.74)
    movel(k, 1.14, 0.38, 2.2, ys)
    for n, y in enumerate(ys):
        if (n + i) % 4 == 2:
            livros(k, -0.5, 0.12, y, -0.13, 0.12, 0.32, rng)
            tomo(k, 0.32, y, 0.0, 0.26, 0.06, 0.2, 5, rng.choice(capas))
            tomo(k, 0.31, y + 0.06, 0.0, 0.23, 0.05, 0.18, -8, rng.choice(capas))
            continue
        livros(k, -0.51, 0.51, y, -0.13, 0.12, 0.33, rng, rng.uniform(0.74, 0.98))


@peca('estante_potes', 1.2, 0.42, 1.9)
def estantePotes(b):
    k = b.m
    rng = random.Random(3)
    ys = (0.12, 0.56, 0.98, 1.4)
    movel(k, 1.14, 0.38, 1.9, ys, 'PlankDark', 'RoofShingleDark', 'PlankLight')
    for n, y in enumerate(ys):
        m = (3, 4, 6, 5)[n]
        for i in range(m):
            x = -0.48 + 0.96 * (i + 0.5) / m
            r = min(0.42 / m, 0.13)
            if (i + n) % 5 == 4: garrafa(k, x, y, 0.0, 'VerdigrisDark', 1.1)
            else: pote(k, x, y, 0.0, r, rng.uniform(0.2, 0.34), rng.choice(('Clay', 'PlasterCream', 'CastleRoof', 'AdobeDark', 'CastleBanner')), rng.choice(('Canvas', 'Leather')))


@fino('armario', 1.24, 0.65, 2.1, frente=0.6, familia='vila', variantes=2)
def armario(p, rng, i):
    m, f, e = (('WoodDark', 'PlankDark', 'RootDark'), ('RoofShingle', 'PlankLight', 'WoodDark'))[i]
    for sx in (-1, 1):
        for sz in (-0.24, 0.22): p.torno([(0.03, 0), (0.044, 0.012), (0.052, 0.04), (0.036, 0.07), (0.046, 0.09)], e, 14, (sx * 0.52, 0, sz))
    caixa_ = lambda y, w, d, z=-0.02: [(sx * w / 2, y, z + sz * d / 2) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    p.aneis([caixa_(0.08, 1.16, 0.58), caixa_(0.086, 1.2, 0.61), caixa_(0.15, 1.2, 0.61), caixa_(0.17, 1.14, 0.57)], e)
    p.bloco(-0.56, 0.165, -0.3, 0.56, 1.94, 0.25, m)
    p.aneis([caixa_(1.93, 1.13, 0.57), caixa_(1.95, 1.16, 0.59), caixa_(1.97, 1.17, 0.6), caixa_(1.985, 1.22, 0.63), caixa_(2.01, 1.235, 0.64), caixa_(2.022, 1.22, 0.63)], e)
    topo = [(-0.52, 2.02), (0.52, 2.02), (0.44, 2.034), (0.3, 2.05), (0.12, 2.088), (0, 2.1), (-0.12, 2.088), (-0.3, 2.05), (-0.44, 2.034)]
    laminaFina(p, topo, 0.05, e, lambda u, v, t: (u, v, 0.22 + t), 0.007)
    p.torno([(0.03, 0.268), (0.026, 0.276), (0.008, 0.28)], 'AgedGoldDark', 14, (0, 2.056, 0), 'z', em='d')
    for sx in (-1, 1):
        for z0, z1, y0, y1 in ((-0.24, 0.2, 0.25, 0.95), (-0.24, 0.2, 1.05, 1.85)):
            with p.frame(sx * 0.56, 0, 0, 90 * sx): almofadaPorta(p, z0 if sx < 0 else -z1, y0, z1 if sx < 0 else -z0, y1, -0.004, 0.016, f, 0.03)
        p.torno([(0.026, 0.18), (0.03, 0.2)], e, 12, (sx * 0.535, 0, 0.255)); torneadaFina(p, sx * 0.535, 0.255, 0.2, 1.9, 0.026, e, (0, 0), 14); p.torno([(0.03, 1.9), (0.026, 1.925)], e, 12, (sx * 0.535, 0, 0.255))
        x0, x1 = (0.004, 0.505) if sx > 0 else (-0.505, -0.004)
        p.bloco(x0, 0.185, 0.246, x1, 1.92, 0.272, m, 0.006)
        for y0, y1 in ((0.25, 0.86), (0.94, 1.12), (1.2, 1.85)):
            frisa(p, x0 + 0.055, y0, x1 - 0.055, y1, ((0, 0.271), (0.004, 0.281), (0.014, 0.283), (0.024, 0.2715)), e)
            almofadaPorta(p, x0 + 0.085, y0 + 0.03, x1 - 0.085, y1 - 0.03, 0.268, 0.016, f, 0.02)
        xp = sx * 0.032
        p.aneis([[(xp + u, 1.03 + v, z) for u, v in cantosFina(w, h, 0.012, 2)] for z, w, h in ((0.27, 0.036, 0.14), (0.276, 0.034, 0.138))], 'BrassDark')
        p.torno([(0.008, 0.275), (0.008, 0.29), (0.017, 0.298), (0.015, 0.31), (0.003, 0.314)], 'Brass', 12, (xp, 1.055, 0), 'z')
        for y in (0.4, 1.03, 1.7): p.cano([(sx * 0.507, y - 0.04, 0.268), (sx * 0.507, y + 0.04, 0.268)], 0.008, 'BrassDark', 8, em='d')


def gaveta(k, x0, x1, y0, y1, z, puxadores=2, cor='PlankDark'):
    k.almofada(x0, x1, y0, y1, z, 0.022, 0.022, 1, cor, 'RoofShingle')
    for i in range(puxadores): puxador(k, x0 + (x1 - x0) * (0.5 if puxadores == 1 else 0.24 + 0.52 * i), (y0 + y1) / 2, z + 0.022)


@peca('comoda', 1.14, 0.54, 0.9, tampos=[(0.9, -0.52, 0.52, -0.22, 0.22)], frente=0.5)
def comoda(b):
    k = b.m
    k.quina(-0.53, 0.09, -0.26, 0.53, 0.85, 0.21, 'WoodDark')
    k.quina(-0.57, 0.84, -0.27, 0.57, 0.9, 0.26, 'PlankDark')
    for x in (-0.48, 0.48):
        for z in (-0.2, 0.17): perna(k, x, z, 0.1, 0.05, 0.08, 'BarkDark')
    for y in (0.12, 0.36): gaveta(k, -0.49, 0.49, y, y + 0.215, 0.21)
    for x0 in (-0.49, 0.01): gaveta(k, x0, x0 + 0.48, 0.6, 0.81, 0.21, 1)


@peca('arca', 1.1, 0.56, 0.62, tampos=[(0.58, -0.5, 0.1, -0.22, 0.22)], frente=0.4)
def arca(b):
    k = b.m
    tabuas(k, -0.5, 0.07, -0.24, 0.5, 0.5, 0.24, 3, 'y', escuras, 1, 0)
    for x in (-0.44, 0.44): cx(k, x, 0, 0, 0.1, 0.08, 0.5, 'BarkDark')
    k.quina(-0.54, 0.5, -0.27, 0.54, 0.58, 0.27, 'PlankDark')
    for x in (-0.3, 0.3):
        cx(k, x, 0.08, 0.243, 0.06, 0.42, 0.014, ferro, ch=0)
        cx(k, x, 0.485, 0.272, 0.06, 0.07, 0.014, ferro, ch=0)
    cx(k, 0, 0.42, 0.245, 0.1, 0.1, 0.02, ferro, ch=0)
    fofo(k, 0.3, 0.578, 0, 0.34, 0.04, 0.4, 'CastleRoof', 0.3)


def tapete(k, w, d, fora, faixa, dentro, desenho=None):
    k.quina(-w / 2, 0, -d / 2, w / 2, 0.01, d / 2, fora, 'b', None, 0)
    k.quina(-w / 2 + 0.1, 0.01, -d / 2 + 0.1, w / 2 - 0.1, 0.017, d / 2 - 0.1, faixa, 'b', None, 0)
    k.quina(-w / 2 + 0.16, 0.017, -d / 2 + 0.16, w / 2 - 0.16, 0.024, d / 2 - 0.16, dentro, 'b', None, 0)


def losangoChao(k, x, z, w, d, y, cor): k.pol([(x, y, z + d / 2), (x + w / 2, y, z), (x, y, z - d / 2), (x - w / 2, y, z)], cor)


def franja(k, w, d, cor='Canvas'):
    n = round(w / 0.16)
    for l in (-1, 1):
        for i in range(n):
            x = -w / 2 + w * (i + 0.5) / n
            k.quina(x - 0.045, 0, min(l * d / 2, l * (d / 2 + 0.07)), x + 0.045, 0.007, max(l * d / 2, l * (d / 2 + 0.07)), cor, 'b', None, 0)


@peca('tapete_grande', 3.0, 2.0, 0.035, solido=None)
def tapeteGrande(b):
    k = b.m
    with k.frame(0, 0, 0, 90):
        tapete(k, 2.0, 2.86, 'CastleBannerDark', 'AgedGold', 'CastleBanner')
        franja(k, 2.0, 2.86)
    losangoChao(k, 0, 0, 1.5, 1.0, 0.031, 'AgedGold')
    losangoChao(k, 0, 0, 1.36, 0.88, 0.037, 'ClothNavy')
    losangoChao(k, 0, 0, 0.5, 0.32, 0.043, 'AgedGold')
    for x in (-1.0, 1.0): losangoChao(k, x, 0, 0.3, 0.5, 0.031, 'ClothNavy')


@fino('tapete_redondo', 2.0, 2.0, 0.035, solido=None, familia='vila', variantes=3)
def tapeteRedondo(p, rng, i):
    n = 48
    a, b, c, d = (('ClothNavy', 'AgedGold', 'CastleBanner', 'Bone'), ('LabTeal', 'Bone', 'CrabRed', 'BlossomYellow'), ('MummyCloth', 'ClothBrown', 'Bone', 'CrabShell'))[i]
    faixas = [(0.95, a), (0.92, b), (0.87, a), (0.82, 0), (0.77, a), (0.73, b), (0.69, c), (0.6, 1), (0.52, 2), (0.44, 1), (0.36, c), (0.32, b), (0.27, a), (0.2, 3), (0.12, d), (0.05, b), (0.002, b)]
    def cor(q, k):
        if q < 1: return a
        v = faixas[min(q - 1, len(faixas) - 2)][1]
        if v == 0: return d if k % 4 < 2 else a
        if v == 1: return b if k % 6 in (1, 4) else d if k % 6 in (2, 3) else c
        if v == 2: return a if k % 6 in (2, 3) else d if k % 6 in (1, 4) else c
        if v == 3: return d if k % 8 < 4 else c
        return v
    p.aneis([[(math.cos(math.tau * k / n) * r, y, math.sin(math.tau * k / n) * r) for k in range(n)] for r, y in [(0.95, 0), (0.951, 0.017)] + [(r - (0.004 if q == 0 else 0), 0.021) for q, (r, _) in enumerate(faixas)]], lambda q, k: cor(q, k), (False, False))
    for k in range(72):
        t, m = math.tau * k / 72, 0.028
        l = 0.985 + 0.015 * math.sin(k * 5.3)
        q = [(math.cos(t - m) * 0.945, 0.012, math.sin(t - m) * 0.945), (math.cos(t + m) * 0.945, 0.012, math.sin(t + m) * 0.945), (math.cos(t + m * 0.9) * l, 0.004, math.sin(t + m * 0.9) * l), (math.cos(t - m * 0.9) * l, 0.004, math.sin(t - m * 0.9) * l)]
        p.face(q[::-1] if (Vector(q[1]) - Vector(q[0])).cross(Vector(q[2]) - Vector(q[0])).y < 0 else q, 'Bone', 'd')


@fino('tapete_corredor', 1.2, 3.0, 0.035, solido=None, familia='vila', variantes=3)
def tapeteCorredor(p, rng, i):
    a, b, c, d, e = (('CastleBanner', 'AgedGold', 'CastleBannerDark', 'Bone', 'ClothNavy'), ('ClothNavy', 'Bone', 'DeepBlue', 'BruteLight', 'CrabShell'), ('LabTeal', 'Bone', 'VerdigrisDark', 'BlossomYellow', 'CrabRed'))[i]
    nx, nz = 24, 58
    def cor(x, z):
        u, v = min(x, nx - 1 - x), min(z, nz - 1 - z)
        q, m, n = min(u, v), abs(x - 11.5), abs((z - 1) % 14 - 6.5 if 0 < z < 57 else 9)
        if q == 0: return c
        if q == 1: return b
        if q == 2: return e if (x + z) % 4 < 2 else d
        if q == 3: return b
        r = m + n * 0.95
        if r < 1.8: return b
        if r < 3.2: return e
        if r < 4.4: return d
        if r < 6.4: return c
        if r < 7.5: return b
        return a if not (m > 6 and n > 5.2) else d
    w, l = 1.2, 2.88
    bordaTapete(p, w, l, c)
    tecidoFina(p, w, l, 0.021, nx, nz, cor)
    franjas(p, l, w, 'Bone', 0.058, 30, i, eixo='z')


def moldura(k, w, h, t=0.07, cor='AgedGoldDark', fio='AgedGold', fundo='PlasterSky'):
    for y in (0, h - t): k.quina(-w / 2, y, 0, w / 2, y + t, 0.05, cor)
    for x in (-w / 2, w / 2 - t): k.quina(x, t, 0, x + t, h - t, 0.044, cor)
    i = t - 0.012
    for x0, y0, x1, y1 in ((-w / 2 + i, i, w / 2 - i, t + 0.009), (-w / 2 + i, h - t - 0.009, w / 2 - i, h - i), (-w / 2 + i, t, -w / 2 + t + 0.009, h - t), (w / 2 - t - 0.009, t, w / 2 - i, h - t)): k.quina(x0, y0, 0.02, x1, y1, 0.055, fio, 't', None, 0)
    k.quina(-w / 2 + t, t, 0, w / 2 - t, h - t, 0.012, fundo, 'edbct', None, 0)


@fino('quadro_a', 1.2, 0.06, 0.8, onde='parede', solido=None, familia='vila')
def quadroA(p, rng, i):
    molduraVila(p, 1.2, 0.8)
    t = Pintura(p, -0.54, 0.06, 0.54, 0.74, 0.012, 0.0017)
    t.faixas(0.3, 1.0, ('BossReserved05', 'CavernRock', 'BossReserved06', 'DeepBlue', 'CharLens'))
    t.bola(0.26, 0.76, 0.075, 'CavernRock', 24)
    t.bola(0.26, 0.76, 0.055, 'LumeWhite', 24)
    for u, v in ((0.5, 0.9), (0.62, 0.82), (0.08, 0.9), (0.74, 0.93), (0.9, 0.84), (0.42, 0.78)): t.bola(u, v, 0.004, 'LumeWhite', 6, sobe=False)
    t.sobe()
    t.pol([(0, 0.3), (0, 0.52), (0.1, 0.6), (0.18, 0.52), (0.3, 0.42), (0.44, 0.56), (0.56, 0.74), (0.62, 0.68), (0.72, 0.8), (0.86, 0.56), (0.93, 0.6), (1, 0.52), (1, 0.3)], 'CavernRockDark')
    t.pol([(0.56, 0.74), (0.62, 0.68), (0.72, 0.8), (0.76, 0.73), (0.7, 0.68), (0.66, 0.6), (0.6, 0.62), (0.53, 0.58), (0.51, 0.66)], 'CavernRockLight', False)
    t.pol([(0.1, 0.6), (0.18, 0.52), (0.13, 0.5), (0.06, 0.52)], 'CavernRockLight')
    t.onda(0.2, [(q / 20, 0.36 + 0.035 * math.sin(q * 0.8) + 0.02 * math.sin(q * 2.1)) for q in range(21)], 'VerdigrisDark')
    t.faixas(0.0, 0.3, ('CharLens', 'DeepBlue', 'CavernRock'))
    for q in range(7):
        l = 0.035 + 0.02 * (q % 3) + q * 0.005
        t.pol([(0.26 - l, 0.27 - q * 0.036), (0.26 + l, 0.272 - q * 0.036), (0.26 + l * 0.7, 0.257 - q * 0.036), (0.26 - l * 0.8, 0.258 - q * 0.036)], 'LumeWhite' if q % 2 == 0 else 'Frost', False)
    t.sobe()
    t.onda(0, [(q / 20, 0.05 + 0.13 * max(0, (q - 10) / 10) ** 1.4 + 0.012 * math.sin(q * 1.6)) for q in range(21)], 'PineDark')
    for u, v, s in ((0.8, 0.13, 1.0), (0.9, 0.16, 1.25), (0.72, 0.09, 0.75)):
        t.ret(u - 0.006, v - 0.03, u + 0.006, v + 0.08 * s, 'BarkDark', False)
        for k in range(4): t.pol([(u - (0.06 - k * 0.012) * s, v + (0.05 + k * 0.075) * s), (u + (0.06 - k * 0.012) * s, v + (0.05 + k * 0.075) * s), (u, v + (0.17 + k * 0.075) * s)], ('PineDark', 'TrinitDark')[k % 2])


@fino('quadro_b', 0.76, 0.06, 1.0, onde='parede', solido=None, familia='vila')
def quadroB(p, rng, i):
    molduraVila(p, 0.76, 1.0)
    t = Pintura(p, -0.32, 0.06, 0.32, 0.94, 0.012, 0.0017)
    t.faixas(0, 1, ('TrinitDark', 'PineDark', 'PineMid', 'PineDark', 'TrinitDark'))
    t.pol([(0.68, 1), (1, 1), (1, 0.2), (0.9, 0.3), (0.86, 0.7)], 'CastleBanner')
    for u in (0.8, 0.92): t.traco([(u, 1.0), (u + 0.06, 0.7), (u + 0.08, 0.35)], 0.016, 'CastleBannerDark', False)
    t.sobe()
    t.pol([(0.04, 0), (0.96, 0), (0.93, 0.16), (0.84, 0.27), (0.66, 0.36), (0.34, 0.36), (0.16, 0.27), (0.07, 0.16)], 'CastleBanner')
    for s in (-1, 1): t.pol([(0.5 + s * a, b) for a, b in ((0.34, 0.27), (0.42, 0.18), (0.44, 0.0), (0.3, 0.0), (0.27, 0.16))], 'CastleBannerDark', False)
    t.sobe()
    t.pol([(0.3, 0.355), (0.7, 0.355), (0.66, 0.24), (0.58, 0.18), (0.5, 0.165), (0.42, 0.18), (0.34, 0.24)], 'Skin')
    t.traco([(0.3, 0.36), (0.34, 0.24), (0.42, 0.18), (0.5, 0.163), (0.58, 0.18), (0.66, 0.24), (0.7, 0.36)], 0.03, 'Bone')
    t.pol([(0.27, 0.7), (0.29, 0.84), (0.4, 0.92), (0.6, 0.92), (0.71, 0.84), (0.73, 0.7), (0.72, 0.5), (0.66, 0.4), (0.34, 0.4), (0.28, 0.5)], 'BarkDark')
    t.pol([(0.42, 0.33), (0.58, 0.33), (0.575, 0.5), (0.425, 0.5)], 'DuneShadow')
    t.pol([(0.5 + math.sin(a) * (0.165 if math.cos(a) > -0.2 else 0.165 - 0.07 * (-math.cos(a) - 0.2)), 0.61 + math.cos(a) * 0.155) for a in (math.tau * q / 26 for q in range(26))], 'Skin')
    t.pol([(0.5, 0.455), (0.58, 0.475), (0.64, 0.55), (0.66, 0.64), (0.62, 0.6), (0.57, 0.52)], 'DuneShadow')
    t.pol([(0.33, 0.6), (0.32, 0.72), (0.4, 0.8), (0.6, 0.8), (0.68, 0.72), (0.67, 0.6), (0.63, 0.7), (0.5, 0.765), (0.37, 0.7)], 'BarkDark')
    t.traco([(0.36, 0.8), (0.45, 0.86), (0.56, 0.87)], 0.008, 'WoodDark', fino=True)
    for s in (-1, 1):
        t.bola(0.5 + s * 0.073, 0.615, 0.029, 'EyeWhite', 14, 0.55, sobe=False)
        t.traco([(0.5 + s * 0.035, 0.65), (0.5 + s * 0.075, 0.66), (0.5 + s * 0.115, 0.645)], 0.007, 'BarkDark', False)
        t.bola(0.5 + s * 0.17, 0.52, 0.014, 'AgedGold', 10, 1.4, sobe=False)
    t.sobe()
    for s in (-1, 1): t.bola(0.5 + s * 0.071, 0.615, 0.014, 'PineDark', 12, sobe=False)
    t.pol([(0.49, 0.63), (0.507, 0.63), (0.523, 0.565), (0.5, 0.557), (0.482, 0.563)], 'DuneShadow', False)
    t.pol([(0.45, 0.52), (0.48, 0.529), (0.5, 0.524), (0.52, 0.529), (0.55, 0.52), (0.52, 0.505), (0.48, 0.505)], 'CrabShell')
    t.traco([(0.45, 0.52), (0.5, 0.516), (0.55, 0.52)], 0.004, 'CharMouth')
    for q in range(11):
        a = math.pi * (0.1 + 0.8 * q / 10)
        t.bola(0.5 + math.cos(a) * 0.125, 0.39 - math.sin(a) * 0.075, 0.0135, 'EyeWhite', 10, sobe=False)
    t.sobe()
    t.bola(0.5, 0.295, 0.024, 'AgedGold', 14)
    t.bola(0.5, 0.295, 0.014, 'PineLight', 12)


@fino('quadro_c', 0.9, 0.06, 0.7, onde='parede', solido=None, familia='vila')
def quadroC(p, rng, i):
    molduraVila(p, 0.9, 0.7)
    t = Pintura(p, -0.39, 0.06, 0.39, 0.64, 0.012, 0.0017)
    t.faixas(0.3, 1.0, ('DuneLight', 'PlasterPeach', 'GlacierIce', 'IceDark', 'BossReserved05'))
    for u, v, s in ((0.18, 0.72, 1.2), (0.84, 0.8, 1.0), (0.72, 0.62, 0.8)):
        for a, b, q in ((-0.07, 0, 0.045), (0, 0.025, 0.065), (0.07, 0.004, 0.05), (0.12, -0.01, 0.03)): t.bola(u + a * s, v + b * s, q * s, 'CharLace', 16, 0.65, sobe=False)
    t.sobe()
    t.faixas(0.0, 0.32, ('DeepBlue', 'BossReserved05', 'CavernRockLight'))
    t.pol([(0.2, 0.32), (0.18, 0.4), (0.28, 0.37), (0.68, 0.37), (0.8, 0.42), (0.92, 0.47), (0.78, 0.36), (0.72, 0.2), (0.28, 0.2)], 'BarkDark')
    t.pol([(0.195, 0.345), (0.76, 0.345), (0.755, 0.325), (0.2, 0.325)], 'AgedGold')
    for q in range(7): t.ret(0.29 + q * 0.06, 0.262, 0.315 + q * 0.06, 0.292, 'DeepBlack', False)
    t.sobe()
    for u, h in ((0.33, 0.8), (0.5, 0.93), (0.66, 0.82)):
        t.ret(u - 0.005, 0.36, u + 0.005, h, 'WoodDark', False)
        t.pol([(u, h), (u + 0.07, h - 0.012), (u, h - 0.028)], 'CrabShell', False)
    t.sobe()
    for u, h in ((0.33, 0.8), (0.5, 0.93), (0.66, 0.82)):
        for q in range(3):
            y0 = 0.42 + (h - 0.48) * q / 3
            y1, l = y0 + (h - 0.48) / 3 - 0.018, 0.078 - q * 0.014
            t.pol([(u - l * 1.08, y0), (u - l * 0.5, y0 + 0.018), (u + l * 0.7, y0 + 0.018), (u + l * 1.22, y0 + 0.004), (u + l * 1.22, (y0 + y1) / 2), (u + l * 0.95, y1), (u - l * 0.9, y1), (u - l * 0.75, (y0 + y1) / 2)], ('EyeWhite', 'Bone')[q % 2], False)
    t.sobe()
    t.pol([(0.7, 0.42), (0.9, 0.465), (0.68, 0.78)], 'Bone')
    t.traco([(0.9, 0.465), (0.66, 0.82)], 0.004, 'BarkDark')
    for q, (v, c) in enumerate(((0.2, 'BossReserved05'), (0.11, 'DeepBlue'))):
        pts = [(k / 26, v + 0.03 * math.sin(k * 0.8 + q)) for k in range(27)]
        t.onda(0, pts, c)
        for k in range(1, 26, 3): t.pol([(pts[k][0] - 0.035, pts[k][1] - 0.022), (pts[k][0], pts[k][1] + 0.004), (pts[k][0] + 0.04, pts[k][1] - 0.02), (pts[k][0], pts[k][1] - 0.012)], 'Frost', False)
        t.sobe()


@peca('espelho', 0.74, 0.06, 1.1, onde='parede', solido=None)
def espelho(b):
    k = b.m
    oval = lambda r: [(math.cos(math.tau * i / 16) * r * 0.62, 0.5 + math.sin(math.tau * i / 16) * r * 0.86) for i in range(16)]
    k.chapa(oval(0.58), 0, 0.04, 'AgedGold', 'AgedGoldDark', 0.02)
    k.chapa(oval(0.49), 0.03, 0.046, 'GlacierIce', 'AgedGoldDark')
    k.chapa([(-0.2, 0.42), (-0.12, 0.38), (0.15, 0.78), (0.07, 0.8)], 0.046, 0.0475, 'Snow')
    k.chapa([(-0.16, 0.97), (0.16, 0.97), (0.1, 1.05), (0, 1.1), (-0.1, 1.05)], 0, 0.055, 'AgedGold', 'AgedGoldDark', 0.012)


@peca('relogio', 0.56, 0.4, 2.12)
def relogio(b):
    k = b.m
    cx(k, 0, 0, 0, 0.54, 0.12, 0.38, 'BarkDark')
    cx(k, 0, 0.12, 0, 0.48, 0.4, 0.33, 'WoodDark')
    k.almofada(-0.18, 0.18, 0.18, 0.46, 0.165, 0.018, 0.035, 1, 'PlankDark', 'BarkDark')
    cx(k, 0, 0.52, 0, 0.36, 0.95, 0.26, 'WoodDark')
    k.quina(-0.12, 0.6, 0.13, 0.12, 1.4, 0.14, 'Soot', 't', None, 0)
    for x in (-0.135, 0.135): cx(k, x, 0.585, 0.138, 0.03, 0.83, 0.03, 'PlankDark')
    for y in (0.585, 1.39): cx(k, 0, y, 0.138, 0.24, 0.03, 0.03, 'PlankDark')
    k.tube((0, 0.85, 0.142), (0, 1.39, 0.142), 0.008, sides=5, color=latao)
    k.torneia([(0.065, 0), (0.05, 0.014)], latao, 12, (0, 0.8, 0.134), 'z')
    cx(k, 0, 1.47, 0, 0.5, 0.5, 0.34, 'WoodDark')
    k.torneia([(0.21, 0), (0.2, 0.02)], latao, 16, (0, 1.72, 0.17), 'z')
    k.torneia([(0.178, 0.02), (0.177, 0.026)], 'Paper', 16, (0, 1.72, 0.17), 'z', (False, True))
    for i in range(12):
        a = math.tau * i / 12
        with k.frame(math.sin(a) * 0.15, 1.72 + math.cos(a) * 0.15, 0.197, 0, 0, -math.degrees(a)): k.quina(-0.006, -0.016, 0, 0.006, 0.016, 0.003, 'BarkDark', 't', None, 0)
    for a, c in ((55, 0.09), (-40, 0.13)):
        with k.frame(0, 1.72, 0.202, 0, 0, -a): k.quina(-0.007, -0.02, 0, 0.007, c, 0.004, 'Soot', 't', None, 0)
    cx(k, 0, 1.97, 0, 0.56, 0.05, 0.4, 'BarkDark')
    k.chapa([(-0.24, 2.02), (0.24, 2.02), (0.1, 2.06), (0, 2.12), (-0.1, 2.06)], -0.05, 0.15, 'WoodDark')


@peca('cabide', 0.62, 0.62, 1.86, solido=[(-0.2, 0, -0.2, 0.2, 1.8, 0.2)])
def cabide(b):
    k = b.m
    k.torneia([(0.045, 0.1), (0.03, 0.3), (0.028, 1.6), (0.045, 1.66), (0.03, 1.72), (0.05, 1.79), (0.02, 1.86)], 'WoodDark', 8)
    for i in range(3):
        a = math.tau * i / 3 + 0.5
        k.path([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.02, 0.2), (0.14, 0.13), (0.27, 0.025))], [0.03, 0.028, 0.025], 6, 'WoodDark')
    for i in range(4):
        a = math.tau * i / 4 + 0.4
        k.path([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.01, 1.55), (0.15, 1.58), (0.22, 1.68))], [0.018, 0.016, 0.02], 5, 'WoodDark')
    a = 0.4 + math.tau / 4
    with k.frame(math.cos(a) * 0.15, 0, math.sin(a) * 0.15, -math.degrees(a) + 90):
        n = 16
        k.rings([[(math.cos(math.tau * i / n) * w * (1.0 if i % 2 else 0.86), y, math.sin(math.tau * i / n) * d * (1.0 if i % 2 else 0.62)) for i in range(n)] for w, d, y in ((0.27, 0.13, 0.42), (0.24, 0.12, 0.9), (0.2, 0.1, 1.3), (0.15, 0.09, 1.5), (0.05, 0.05, 1.62))], lambda i, _: 'CastleBannerDark' if i == 0 else 'CastleBanner')
        k.torneia([(0.12, 1.5), (0.13, 1.54), (0.05, 1.64)], 'CastleBannerDark', 8)
    a = 0.4
    k.torneia([(0.16, 0), (0.165, 0.012), (0.085, 0.025), (0.09, 0.04), (0.08, 0.13), (0.05, 0.145)], lambda i, _: 'AgedGold' if i == 2 else 'ClothNavy', 12, (math.cos(a) * 0.14, 1.665, math.sin(a) * 0.14))


@peca('cortina_par', 2.2, 0.16, 2.3, onde='parede', solido=None)
def cortinaPar(b):
    k = b.m
    k.torneia([(0.02, 0), (0.02, 2.0)], latao, 8, (-1.0, 2.22, 0.08), 'x')
    for l in (-1, 1):
        k.torneia([(0.02, 0), (0.045, 0.03), (0.04, 0.07), (0.01, 0.1)] if l > 0 else [(0.01, -0.1), (0.04, -0.07), (0.045, -0.03), (0.02, 0)], latao, 8, (l * 1.0, 2.22, 0.08), 'x')
        cx(k, l * 0.93, 2.17, 0.04, 0.05, 0.1, 0.08, latao)
        cortina(k, *((0.44, 0.92) if l > 0 else (-0.92, -0.44)), 0.0, 2.21, 0.09, 0.034, 4, 'CastleBanner', 0.022, (0.45, 0.5, l * 0.1))
        fofo(k, l * 0.78, 0.96, 0.08, 0.27, 0.07, 0.11, 'AgedGold', 0.2)


def cama(k, w, d, manta, cabeceira=1.1, almofadasN=2, madeira='WoodDark', painel='PlankDark'):
    z0, z1 = -d / 2, d / 2
    for x in (-w / 2 + 0.045, w / 2 - 0.045):
        cx(k, x, 0, z0 + 0.045, 0.09, cabeceira, 0.09, madeira)
        k.torneia([(0.03, 0), (0.05, 0.03), (0.02, 0.08)], madeira, 8, (x, cabeceira - 0.002, z0 + 0.045))
        cx(k, x, 0, z1 - 0.045, 0.09, 0.62, 0.09, madeira)
        k.torneia([(0.03, 0), (0.05, 0.03), (0.02, 0.08)], madeira, 8, (x, 0.618, z1 - 0.045))
        k.quina(x - 0.025, 0.2, z0 + 0.09, x + 0.025, 0.4, z1 - 0.09, madeira)
    tabuas(k, -w / 2 + 0.09, 0.25, z0 + 0.02, w / 2 - 0.09, cabeceira - 0.1, z0 + 0.065, 3 if w > 1.2 else 2, 'x', (painel, 'RoofShingle'), 1)
    cx(k, 0, cabeceira - 0.12, z0 + 0.045, w - 0.17, 0.09, 0.07, madeira)
    cx(k, 0, 0.22, z1 - 0.045, w - 0.17, 0.32, 0.045, painel)
    fofo(k, 0, 0.3, 0, w - 0.13, 0.24, d - 0.2, 'PlasterWhite', 0.2)
    m0 = z0 + d * 0.33
    fofo(k, 0, 0.32, (m0 + z1 - 0.08) / 2, w - 0.08, 0.26, z1 - 0.08 - m0, manta, 0.3)
    fofo(k, 0, 0.35, m0 + 0.04, w - 0.06, 0.25, 0.24, 'ClothWhite', 0.22)
    pw = (w - 0.2) / almofadasN
    for i in range(almofadasN): fofo(k, -w / 2 + 0.1 + pw * (i + 0.5), 0.515, z0 + 0.3, pw - 0.04, 0.14, 0.38, 'PlasterWhite', 0.42, (0, 12, 0))


@peca('cama_casal', 1.66, 2.14, 1.24)
def camaCasal(b):
    cama(b.m, 1.66, 2.14, 'CastleBanner', 1.16)
    b.m.quina(-0.8, 0.578, 0.25, 0.8, 0.592, 0.42, 'AgedGold', 'b', None, 0)


@peca('cama_solteiro', 1.0, 2.06, 1.04)
def camaSolteiro(b): cama(b.m, 1.0, 2.06, 'CastleRoof', 0.96, 1)


@peca('beliche', 1.04, 2.1, 1.86)
def beliche(b):
    k = b.m
    for x in (-0.47, 0.47):
        for z in (-1.0, 1.0): cx(k, x, 0, z, 0.09, 1.86, 0.09, 'WoodDark')
        for y in (0.24, 1.2): k.quina(x - 0.025, y, -0.96, x + 0.025, y + 0.16, 0.96, 'WoodDark')
        k.quina(x - 0.02, 1.62, -0.96, x + 0.02, 1.68, -0.1 if x > 0 else 0.96, 'WoodDark')
    for y in (0.24, 1.2):
        for z in (-1.0, 1.0): k.quina(-0.43, y, z - 0.025, 0.43, y + 0.16, z + 0.025, 'WoodDark')
        k.quina(-0.45, y + 0.04, -0.97, 0.45, y + 0.09, 0.97, 'PlankDark')
        fofo(k, 0, y + 0.08, 0, 0.88, 0.17, 1.9, 'Canvas', 0.25)
        fofo(k, 0, y + 0.1, 0.27, 0.9, 0.18, 1.32, 'PineDark' if y < 1 else 'CastleRoof', 0.25)
        fofo(k, 0, y + 0.23, -0.72, 0.7, 0.12, 0.34, 'PlasterWhite', 0.42)
        cx(k, 0, y + 0.42, -1.0, 0.86, 0.1, 0.035, 'PlankDark')
    k.quina(0.448, 1.3, -0.15, 0.492, 1.69, -0.1, 'WoodDark')
    for z in (0.1, 0.5): k.quina(0.475, 0, z - 0.025, 0.52, 1.7, z + 0.025, 'PlankDark')
    for y in (0.35, 0.65, 0.95, 1.25, 1.53): k.quina(0.48, y, 0.12, 0.515, y + 0.045, 0.48, 'PlankLight')


@peca('cama_palha', 0.98, 2.0, 0.46)
def camaPalha(b):
    k = b.m
    for x in (-0.45, 0.45): k.quina(x - 0.035, 0, -0.98, x + 0.035, 0.2, 0.98, 'PlankDark')
    for z in (-0.96, 0.96): k.quina(-0.415, 0, z - 0.035, 0.415, 0.24 if z < 0 else 0.2, z + 0.035, 'WoodDark')
    fofo(k, 0, 0.02, 0, 0.84, 0.28, 1.86, 'Hay', 0.3)
    rng = random.Random(2)
    for i in range(14):
        z, l = -0.85 + 1.7 * i / 13, 1 if i % 2 else -1
        k.viga((l * 0.36, 0.22, z), (l * 0.46, 0.225 + rng.random() * 0.05, z + rng.uniform(-0.08, 0.08)), 0.03, 0.012, 'HayDark', 0)
    fofo(k, 0.0, 0.2, 0.3, 0.88, 0.13, 1.1, 'ClothBrown', 0.35, (2, 0, 0))
    k.quina(-0.42, 0.331, 0.0, 0.42, 0.338, 0.08, 'ClothKhaki', 'b', None, 0)
    fofo(k, 0, 0.27, -0.66, 0.6, 0.15, 0.34, 'Canvas', 0.4, (4, 8, 0))


@fino('criado_mudo', 0.5, 0.44, 0.62, tampos=[(0.62, -0.22, 0.22, -0.18, 0.18)], familia='vila', variantes=2)
def criadoMudo(p, rng, i):
    m, f, d = (('WoodDark', 'PlankDark', 'RoofShingle'), ('RoofShingle', 'PlankLight', 'WoodDark'))[i]
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.018, 0), (0.026, 0.012), (0.032, 0.035), (0.024, 0.055), (0.03, 0.075)], m, 12, (sx * 0.19, 0, sz * 0.155))
    p.bloco(-0.235, 0.07, -0.2, 0.235, 0.105, 0.198, m, 0.008)
    p.bloco(-0.22, 0.1, -0.195, 0.22, 0.585, 0.18, m, 0.0)
    for sx in (-1, 1): p.bloco(sx * 0.215 - 0.014, 0.105, 0.17, sx * 0.215 + 0.014, 0.58, 0.196, d, 0.006)
    p.aneis([[(u, y, v) for u, v in cantosFina(w, q, 0.02, 2)] for y, w, q in ((0.58, 0.45, 0.39), (0.588, 0.49, 0.43), (0.6, 0.5, 0.44), (0.612, 0.5, 0.44), (0.62, 0.485, 0.425))], m)
    p.bloco(-0.195, 0.435, 0.178, 0.195, 0.568, 0.196, f, 0.006)
    p.bloco(-0.195, 0.118, 0.178, 0.195, 0.42, 0.196, f, 0.006)
    p.aneis([[(u, 0.27 + v, z) for u, v in cantosFina(w, h, 0.003)] for w, h, z in ((0.31, 0.22, 0.194), (0.29, 0.2, 0.203), (0.25, 0.16, 0.2), (0.235, 0.145, 0.205))], d, (False, True))
    for x, y in ((0.0, 0.5), (0.165, 0.29)):
        p.torno([(0.02, 0.195), (0.018, 0.2), (0.006, 0.202)], 'BrassDark', 10, (x, y, 0), 'z', em='d')
        p.torno([(0.006, 0.2), (0.0065, 0.209), (0.013, 0.215), (0.01, 0.222), (0.002, 0.224)], 'Brass', 10, (x, y, 0), 'z')
    for y in (0.17, 0.37): p.cano([(-0.2, y - 0.018, 0.198), (-0.2, y + 0.018, 0.198)], 0.006, 'Brass', 7, em='d')


@peca('biombo', 1.76, 0.32, 1.76, solido=[(-0.86, 0, -0.15, 0.86, 1.76, 0.15)])
def biombo(b):
    k = b.m
    for i, giro in enumerate((24, -24, 24)):
        with k.frame((i - 1) * 0.565, 0, 0, giro):
            for x in (-0.28, 0.28): cx(k, x, 0, 0, 0.05, 1.7, 0.045, 'WoodDark')
            for y, h in ((0.12, 0.06), (0.55, 0.05), (1.6, 0.06)): cx(k, 0, y, 0, 0.51, h, 0.035, 'WoodDark')
            k.quina(-0.255, 0.17, -0.01, 0.255, 1.61, 0.01, 'PlasterCream', 'edbc', None, 0)
            k.chapa([(-0.28, 1.655), (0.28, 1.655), (0.14, 1.73), (0, 1.755), (-0.14, 1.73)], -0.02, 0.02, 'WoodDark')
            for l in (0, 180):
                with k.frame(0, 0, 0, l):
                    losango(k, 0, 1.1, 0.01, 0.26, 0.6, 'CastleBanner', 0.006)
                    losango(k, 0, 1.1, 0.016, 0.12, 0.3, 'AgedGold', 0.006)
                    k.quina(-0.2, 0.25, 0.01, 0.2, 0.47, 0.016, 'CastleBanner', 't', None, 0)


@peca('bacia', 0.6, 0.48, 1.12)
def bacia(b):
    k = b.m
    cx(k, 0, 0.72, 0, 0.58, 0.05, 0.46, 'PlankDark')
    for x in (-0.23, 0.23):
        for z in (-0.17, 0.17): perna(k, x, z, 0.73, 0.04, 0.055, 'WoodDark')
    cx(k, 0, 0.62, 0, 0.44, 0.1, 0.33, 'WoodDark')
    cx(k, 0, 0.16, 0, 0.48, 0.03, 0.36, 'PlankDark')
    vaso(k, 0.03, 0.77, 0.03, [(0.09, 0), (0.17, 0.06), (0.2, 0.11)], 'PlasterWhite', 12, esp=0.014)
    k.torneia([(0.155, 0.075), (0.154, 0.078)], 'Ice', 12, (0.03, 0.77, 0.03), tampas=(False, True))
    vaso(k, -0.05, 0.19, 0, [(0.07, 0), (0.1, 0.1), (0.05, 0.22), (0.07, 0.29)], 'PlasterWhite', 10, esp=0.012)
    k.quina(-0.28, 0.77, -0.225, 0.28, 1.1, -0.19, 'WoodDark')
    k.quina(-0.2, 0.82, -0.19, 0.2, 1.05, -0.184, 'GlacierIce', 't', None, 0)
