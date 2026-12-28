from OFICINA_acervo_vila_kit import *


@peca('mesa_taverna', 2.0, 0.9, 0.78, tampos=[(0.78, -0.92, 0.92, -0.38, 0.38)])
def mesaTaverna(b): mesa(b.m, 2.0, 0.9, 0.78, 4, (-0.68, 0.68))


@peca('mesa_longa', 4.0, 1.0, 0.78, tampos=[(0.78, -1.9, 1.9, -0.42, 0.42)])
def mesaLonga(b): mesa(b.m, 4.0, 1.0, 0.78, 4, (-1.6, 0, 1.6), escuras, 'BarkDark', 2)


@peca('mesa_redonda', 1.24, 1.24, 0.77, tampos=[(0.77, -0.42, 0.42, -0.42, 0.42)])
def mesaRedonda(b):
    k = b.m
    k.torneia([(0.55, 0.69), (0.62, 0.705), (0.62, 0.745), (0.6, 0.77)], 'PlankDark', 16)
    k.torneia([(0.47, 0.769), (0.46, 0.777)], 'PlankLight', 16, tampas=(False, True))
    k.torneia([(0.1, 0.12), (0.12, 0.2), (0.07, 0.28), (0.1, 0.45), (0.06, 0.58), (0.14, 0.695)], 'WoodDark', 10)
    for i in range(4):
        with k.frame(0, 0, 0, i * 90 + 45): k.rings([[(-0.045, 0.24, 0.04), (0.045, 0.24, 0.04), (0.045, 0.12, 0.04), (-0.045, 0.12, 0.04)], [(-0.04, 0.12, 0.3), (0.04, 0.12, 0.3), (0.04, 0.03, 0.3), (-0.04, 0.03, 0.3)], [(-0.045, 0.07, 0.42), (0.045, 0.07, 0.42), (0.045, 0, 0.42), (-0.045, 0, 0.42)]], 'WoodDark')


@peca('mesa_pequena', 0.7, 0.7, 0.74, tampos=[(0.74, -0.3, 0.3, -0.3, 0.3)])
def mesaPequena(b):
    k = b.m
    tabuas(k, -0.35, 0.68, -0.35, 0.35, 0.74, 0.35, 3, 'z', medias, 3)
    for x in (-0.27, 0.27):
        for z in (-0.27, 0.27): perna(k, x, z, 0.69, 0.05, 0.075, 'WoodDark')
        cx(k, x, 0.6, 0, 0.03, 0.09, 0.5, 'WoodDark')
    for z in (-0.27, 0.27): cx(k, 0, 0.6, z, 0.5, 0.09, 0.03, 'WoodDark')
    cx(k, 0, 0.2, 0, 0.53, 0.035, 0.53, 'PlankDark')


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


@peca('banco', 2.0, 0.36, 0.46, frente=0.3)
def banco(b):
    k = b.m
    tabuas(k, -1.0, 0.4, -0.18, 1.0, 0.46, 0.18, 2, 'z', medias, 1)
    for x in (-0.76, 0.76):
        with k.frame(x, 0, 0, 90): k.chapa([(-0.16, 0), (-0.07, 0), (-0.04, 0.09), (0.04, 0.09), (0.07, 0), (0.16, 0), (0.125, 0.405), (-0.125, 0.405)], -0.035, 0.035, 'WoodDark')
    k.quina(-0.84, 0.21, -0.025, 0.84, 0.29, 0.025, 'WoodDark')


def banquinho(k, r, h, pe, cor='PlankDark'):
    k.torneia([(r * 0.88, h - 0.055), (r, h - 0.04), (r, h - 0.015), (r * 0.93, h)], cor, 12)
    for i in range(3 if h < 0.6 else 4):
        a = math.tau * i / (3 if h < 0.6 else 4) + 0.5
        k.tube((math.cos(a) * pe, 0, math.sin(a) * pe), (math.cos(a) * r * 0.6, h - 0.05, math.sin(a) * r * 0.6), 0.024, 0.03, 6, 'WoodDark')


@peca('banqueta', 0.42, 0.42, 0.46)
def banqueta(b): banquinho(b.m, 0.19, 0.46, 0.18)


@peca('banqueta_alta', 0.44, 0.44, 0.74)
def banquetaAlta(b):
    banquinho(b.m, 0.18, 0.74, 0.19)
    b.m.argola((0, 0.26, 0), 0.155, 0.014, ferro, 12, 'y', 4)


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


@peca('armario', 1.24, 0.65, 2.1, frente=0.6)
def armario(b):
    k = b.m
    k.quina(-0.57, 0.1, -0.3, 0.57, 1.98, 0.26, 'WoodDark')
    k.quina(-0.6, 0, -0.31, 0.6, 0.11, 0.29, 'BarkDark')
    k.quina(-0.62, 1.97, -0.31, 0.62, 2.04, 0.31, 'BarkDark')
    k.chapa([(-0.5, 2.03), (0.5, 2.03), (0.3, 2.07), (0, 2.1), (-0.3, 2.07)], -0.02, 0.27, 'BarkDark')
    for l in (-1, 1):
        x0, x1 = (0.01, 0.53) if l > 0 else (-0.53, -0.01)
        k.quina(x0, 0.15, 0.26, x1, 1.92, 0.285, 'PlankDark', 't')
        for y0, y1 in ((0.23, 0.9), (1.0, 1.84)): k.almofada(x0 + 0.07, x1 - 0.07, y0, y1, 0.285, 0.018, 0.04, 1, 'RoofShingle', 'WoodDark')
        puxador(k, l * 0.05, 0.96, 0.285)
        for y in (0.35, 1.72): cx(k, l * 0.545, y, 0.272, 0.035, 0.12, 0.034, latao, ch=0)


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


@peca('tapete_redondo', 2.0, 2.0, 0.035, solido=None)
def tapeteRedondo(b):
    for r, y, cor in ((1.0, 0.012, 'ClothNavy'), (0.88, 0.018, 'AgedGold'), (0.8, 0.024, 'CastleRoof'), (0.36, 0.03, 'AgedGold'), (0.28, 0.036, 'ClothNavy')): b.m.torneia([(r, 0 if r == 1.0 else y - 0.006), (r - 0.006, y)], cor, 24, tampas=(False, True), liso=False)


@peca('tapete_corredor', 1.2, 3.0, 0.035, solido=None)
def tapeteCorredor(b):
    tapete(b.m, 1.2, 2.86, 'CastleBannerDark', 'AgedGold', 'CastleBanner')
    franja(b.m, 1.2, 2.86)
    for z in (-0.86, 0, 0.86):
        losangoChao(b.m, 0, z, 0.6, 0.72, 0.031, 'AgedGold')
        losangoChao(b.m, 0, z, 0.5, 0.6, 0.037, 'CastleBannerDark')


def moldura(k, w, h, t=0.07, cor='AgedGoldDark', fio='AgedGold', fundo='PlasterSky'):
    for y in (0, h - t): k.quina(-w / 2, y, 0, w / 2, y + t, 0.05, cor)
    for x in (-w / 2, w / 2 - t): k.quina(x, t, 0, x + t, h - t, 0.044, cor)
    i = t - 0.012
    for x0, y0, x1, y1 in ((-w / 2 + i, i, w / 2 - i, t + 0.009), (-w / 2 + i, h - t - 0.009, w / 2 - i, h - i), (-w / 2 + i, t, -w / 2 + t + 0.009, h - t), (w / 2 - t - 0.009, t, w / 2 - i, h - t)): k.quina(x0, y0, 0.02, x1, y1, 0.055, fio, 't', None, 0)
    k.quina(-w / 2 + t, t, 0, w / 2 - t, h - t, 0.012, fundo, 'edbct', None, 0)


@peca('quadro_a', 1.2, 0.06, 0.8, onde='parede', solido=None)
def quadroA(b):
    k = b.m
    moldura(k, 1.2, 0.8, fundo='CavernRock')
    k.chapa([(-0.53, 0.07), (0.53, 0.07), (0.53, 0.32), (0.34, 0.5), (0.2, 0.36), (-0.06, 0.6), (-0.3, 0.34), (-0.42, 0.42), (-0.53, 0.3)], 0.012, 0.019, 'CavernRockDark')
    k.chapa([(-0.53, 0.07), (0.53, 0.07), (0.53, 0.2), (0.2, 0.25), (-0.2, 0.17), (-0.53, 0.24)], 0.019, 0.026, 'CavernMoss')
    k.chapa([(0.22, 0.22), (0.3, 0.18), (0.38, 0.22), (0.35, 0.38), (0.3, 0.46), (0.25, 0.38)], 0.026, 0.033, 'LumeCyan')
    k.chapa([(-0.3 + 0.055 * math.cos(math.tau * i / 10), 0.6 + 0.055 * math.sin(math.tau * i / 10)) for i in range(10)], 0.012, 0.018, 'LumeWhite')


@peca('quadro_b', 0.76, 0.06, 1.0, onde='parede', solido=None)
def quadroB(b):
    k = b.m
    moldura(k, 0.76, 1.0, fundo='PineDark')
    k.chapa([(-0.27, 0.07), (0.27, 0.07), (0.25, 0.32), (0.09, 0.44), (-0.09, 0.44), (-0.25, 0.32)], 0.012, 0.019, 'CastleBanner')
    k.chapa([(-0.06, 0.36), (0.06, 0.36), (0.055, 0.5), (-0.055, 0.5)], 0.012, 0.024, 'SkinDark')
    k.chapa([(-0.15, 0.42), (0.15, 0.42), (0.16, 0.66), (0.08, 0.76), (-0.08, 0.76), (-0.16, 0.66)], 0.012, 0.018, 'BarkDark')
    k.chapa([(-0.05, 0.47), (0.05, 0.47), (0.1, 0.55), (0.1, 0.67), (-0.1, 0.67), (-0.1, 0.55)], 0.018, 0.031, 'SkinDark')
    k.chapa([(-0.11, 0.67), (0.11, 0.67), (0.13, 0.79), (0.065, 0.73), (0, 0.8), (-0.065, 0.73), (-0.13, 0.79)], 0.018, 0.035, 'AgedGold')
    k.chapa([(-0.1, 0.4), (0, 0.32), (0.1, 0.4), (0.06, 0.41), (0, 0.365), (-0.06, 0.41)], 0.019, 0.03, 'AgedGold')
    for l in (-1, 1): k.chapa([(l * 0.045 - 0.014, 0.585), (l * 0.045 + 0.014, 0.585), (l * 0.045 + 0.014, 0.602), (l * 0.045 - 0.014, 0.602)], 0.031, 0.034, 'BarkDark')


@peca('quadro_c', 0.9, 0.06, 0.7, onde='parede', solido=None)
def quadroC(b):
    k = b.m
    moldura(k, 0.9, 0.7, cor='WoodDark', fundo='PlasterPeach')
    k.chapa([(-0.38, 0.07), (0.38, 0.07), (0.38, 0.24), (-0.38, 0.24)], 0.012, 0.018, 'IceDark')
    k.chapa([(-0.2, 0.17), (0.17, 0.17), (0.25, 0.27), (-0.26, 0.27)], 0.018, 0.026, 'WoodDark')
    k.chapa([(-0.015, 0.27), (0.01, 0.27), (0.01, 0.59), (-0.015, 0.59)], 0.012, 0.022, 'BarkDark')
    k.chapa([(0.02, 0.3), (0.2, 0.31), (0.02, 0.57)], 0.012, 0.024, 'ClothWhite')
    k.chapa([(-0.025, 0.31), (-0.025, 0.52), (-0.19, 0.31)], 0.012, 0.024, 'Canvas')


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
    k.quina(-0.12, 0.6, 0.13, 0.12, 1.4, 0.134, 'Soot', 't', None, 0)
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


@peca('criado_mudo', 0.5, 0.44, 0.62, tampos=[(0.62, -0.22, 0.22, -0.18, 0.18)])
def criadoMudo(b):
    k = b.m
    cx(k, 0, 0.57, 0, 0.5, 0.05, 0.43, 'PlankDark')
    cx(k, 0, 0.3, -0.015, 0.43, 0.27, 0.36, 'WoodDark')
    gaveta(k, -0.19, 0.19, 0.34, 0.54, 0.165, 1)
    for x in (-0.19, 0.19):
        for z in (-0.17, 0.14): perna(k, x, z, 0.31, 0.035, 0.06, 'WoodDark')
    cx(k, 0, 0.12, -0.015, 0.4, 0.03, 0.34, 'PlankDark')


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
