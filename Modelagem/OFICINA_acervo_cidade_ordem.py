from OFICINA_acervo_cidade_kit import *


def barras(p, x0, x1, y0, y1, passo=0.125, r=0.012, cor='MetalDark'):
    n = max(1, round((x1 - x0) / passo))
    for q in range(1, n):
        x = x0 + (x1 - x0) * q / n
        p.cano([(x, y0, 0), (x, y1, 0)], r, cor, 6)


def quadroGrade(p, x0, x1, y0, y1, e=0.05, cor='SteelGrayDark', meio=()):
    armacao(p, x0, x1, y0, y1, -e / 2, e / 2, e, cor)
    for y in meio: p.bloco(x0 + e * 0.5, y - 0.025, -0.018, x1 - e * 0.5, y + 0.025, 0.018, cor, 0.006)
    barras(p, x0 + e * 0.5, x1 - e * 0.5, y0 + e * 0.5, y1 - e * 0.5)


@cid('grade_cela', 2.00, 0.05, 2.60, 'módulo de grade, 2 x 2,6 m; enfileire em x')
def gradeCela(p, rng, i): quadroGrade(p, -1.0, 1.0, 0, 2.6, meio=(0.9, 1.75))


def portaCela(p, giro):
    for x in (-0.69, 0.69): p.bloco(x - 0.03, 0, -0.03, x + 0.03, 2.6, 0.03, 'SteelGrayDark', 0.006)
    p.bloco(-0.67, 2.3, -0.028, 0.67, 2.36, 0.028, 'SteelGrayDark', 0.006)
    p.bloco(-0.67, 2.54, -0.028, 0.67, 2.6, 0.028, 'SteelGrayDark', 0.006)
    barras(p, -0.66, 0.66, 2.35, 2.55)
    with p.frame(-0.65, 0, 0, giro):
        with p.frame(0.65, 0, 0):
            quadroGrade(p, -0.64, 0.64, 0.03, 2.28, 0.045, 'MetalPlateDark', (1.55,))
            p.bloco(0.36, 0.95, -0.03, 0.64, 1.25, 0.03, 'MetalPlateDark', 0.008)
            for s in (-1, 1):
                p.torno([(0.035, 0.028), (0.03, 0.036)], 'Brass', 10, (0.53, 1.1, 0), 'z') if s > 0 else p.torno([(0.035, -0.028), (0.03, -0.036)], 'Brass', 10, (0.53, 1.1, 0), 'z')
                p.bloco(0.525, 1.075, s * 0.036 - 0.004, 0.535, 1.105, s * 0.036 + 0.004, 'ClothBlack')
            alca(p, 0.42, 1.1, 0.028, 0.18, 'MetalLight', True, 0.01, 0.05)
    for y in (0.35, 1.95): p.cano([(-0.66, y, 0.03), (-0.66, y + 0.14, 0.03)], 0.02, 'MetalLight', 8)


@cid('porta_cela', 1.44, 0.13, 2.60, 'porta de cela trancada, 1,44 m; encaixa em grade_cela')
def portaCelaFechada(p, rng, i): portaCela(p, 0)


@cid('porta_cela_aberta', 1.56, 2.58, 2.60, 'porta de cela aberta para +z, passagem de 1,3 m', centra='', solido=[(-0.72, 0, -0.03, -0.62, 2.6, 0.03), (0.66, 0, -0.03, 0.72, 2.6, 0.03), (-0.72, 0, 0.02, -0.58, 2.3, 1.32)], pegada=(-0.72, 0, -0.05, 0.72, 2.6, 1.32), frente=0.5)
def portaCelaAberta(p, rng, i): portaCela(p, -92)


@cid('mesa_policial', 1.72, 0.84, 1.22, 'mesa de delegado; quem trabalha senta em +z', tampos=[(0.76, -0.3, 0.3, -0.05, 0.32)], frente=0.8)
def mesaPolicial(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 0.56 - 0.22, 0, -0.34, s * 0.56 + 0.22, 0.06, 0.3, 'ClothBlack')
        p.bloco(s * 0.56 - 0.24, 0.055, -0.36, s * 0.56 + 0.24, 0.72, 0.33, 'WoodDark', 0.01)
        for q in range(3): folhaPorta(p, s * 0.56 - 0.23, 0.07 + q * 0.212, s * 0.56 + 0.23, 0.282 + q * 0.212, 0.328, 'WoodLight', puxa=(s * 0.56, 0.176 + q * 0.212, 0.12, False, 'Brass'))
    p.bloco(-0.34, 0.2, -0.35, 0.34, 0.7, -0.32, 'WoodDark')
    p.bloco(-0.86, 0.72, -0.42, 0.86, 0.762, 0.42, 'WoodLight', 0.012)
    p.bloco(-0.42, 0.759, -0.12, 0.42, 0.768, 0.36, 'PaintGreen')
    ZM_moveis.telefone(p, 0.62, 0.762, 0.05, 10, 'ClothBlack')
    ZM_moveis.luminaria(p, -0.64, 0.762, -0.12, 200, 'PaintGreen', True)
    for q in range(3):
        with p.frame(0.6, 0.762 + q * 0.022, -0.24, 4 - q * 5): p.bloco(-0.13, 0, -0.1, 0.13, 0.021, 0.1, ('KhakiLight', 'PlasterPeach', 'KhakiLight')[q])
    with p.frame(-0.12, 0.762, -0.28, 180):
        p.prisma([(-0.03, 0), (0.04, 0), (0.0, 0.085), (-0.02, 0.085)], 'x', -0.17, 0.17, 'WoodDark')
        with p.frame(0, 0.042, 0.0215, 0, -25): p.texto('DELEGADO', (0, 0, 0.0035), 0.038, 'Brass', largura=0.28)
    papel(p, 0.05, 0.769, 0.14, 8)
    p.cano([(-0.2, 0.775, 0.2), (-0.1, 0.775, 0.1)], 0.005, 'ClothNavy', 5)


@cid('balcao_hotel', 2.72, 0.86, 1.18, 'recepção de hotel com campainha e livro, 2,6 m; hóspede em +z', tampos=[(1.12, -1.2, -0.2, -0.05, 0.3)], frente=0.9)
def balcaoHotel(p, rng, i):
    p.bloco(-1.28, 0, -0.36, 1.28, 0.1, 0.3, 'ClothBlack')
    p.bloco(-1.3, 0.095, -0.38, 1.3, 1.06, 0.3, 'WoodDark', 0.012)
    p.bloco(-1.36, 1.05, -0.12, 1.36, 1.12, 0.4, 'Marble', 0.014)
    p.bloco(-1.33, 0.78, -0.46, 1.33, 0.82, -0.36, 'WoodLight', 0.01)
    for q in range(5):
        x = -1.04 + q * 0.52
        p.bloco(x - 0.22, 0.2, 0.298, x + 0.22, 0.94, 0.318, 'WoodLight', 0.008)
        p.bloco(x - 0.17, 0.25, 0.316, x + 0.17, 0.89, 0.328, 'WoodDark', 0.006)
    for x in (-1.3, -0.78, -0.26, 0.26, 0.78, 1.3): p.bloco(x - 0.018, 0.1, 0.29, x + 0.018, 1.055, 0.334, 'Brass', 0.006)
    p.torno([(0.05, 1.12), (0.05, 1.128), (0.045, 1.14), (0.03, 1.162), (0.008, 1.17), (0.008, 1.18)], lambda q, s: 'ClothBlack' if q == 0 else 'Brass', 14, (0.3, 0, 0.2))
    with p.frame(0.75, 1.121, 0.12, 180):
        p.bloco(-0.24, 0, -0.16, 0.24, 0.012, 0.16, 'TimberRed')
        for s in (-1, 1):
            with p.frame(s * 0.115, 0.012, 0): pagina(p, 0.22, 0.29, 7, seed=4 + s)


@cid('escaninho_chaves', 1.56, 0.18, 1.03, 'escaninho com chaves numeradas; base a 1,1 m', onde='parede')
def escaninhoChaves(p, rng, i):
    p.bloco(-0.75, 0, 0, 0.75, 0.95, 0.03, 'WoodDark')
    armacao(p, -0.78, 0.78, -0.03, 1.0, 0, 0.18, 0.035, 'WoodLight')
    for q in range(1, 6): p.bloco(-0.78 + q * 0.26 - 0.008, 0, 0.02, -0.78 + q * 0.26 + 0.008, 0.97, 0.165, 'WoodLight')
    for q in range(1, 4): p.bloco(-0.75, q * 0.243 - 0.008, 0.02, 0.75, q * 0.243 + 0.008, 0.168, 'WoodLight')
    for a in range(6):
        for c in range(4):
            x, y = 0.65 - a * 0.26, 0.77 - c * 0.243
            p.bloco(x - 0.03, y + 0.165, 0.168, x + 0.03, y + 0.195, 0.175, 'Brass')
            if rng.random() < 0.72:
                p.cano([(x, y + 0.14, 0.03), (x, y + 0.14, 0.07), (x, y + 0.155, 0.075)], 0.005, 'Brass', 5)
                p.bloco(x - 0.022, y + 0.045, 0.056, x + 0.022, y + 0.12, 0.066, ('TimberRed', 'ClothNavy')[c % 2], 0.0)
                p.bloco(x - 0.004, y + 0.0, 0.058, x + 0.004, y + 0.05, 0.064, 'MetalLight')
            elif rng.random() < 0.7:
                with p.frame(x, y + 0.012, 0.09, 0, 0, 6): p.bloco(-0.07, 0, -0.05, 0.07, 0.006, 0.05, 'PlasterCream')


grupos = {'ordem_a': ['grade_cela', 'porta_cela', 'porta_cela_aberta', 'mesa_policial', 'balcao_hotel', 'escaninho_chaves']}

@cid('armario_armas', 1.28, 0.53, 2.05, 'armário gradeado com fuzis e pistolas', frente=0.8)
def armarioArmas(p, rng, i):
    p.bloco(-0.6, 0, -0.22, 0.6, 0.12, 0.2, 'ClothBlack')
    p.bloco(-0.62, 0.115, -0.24, 0.62, 0.5, 0.22, 'OliveDark', 0.01)
    for q in range(2): folhaPorta(p, -0.61 + q * 0.61, 0.13, q * 0.61, 0.49, 0.218, 'ClothOlive', puxa=(-0.305 + q * 0.61, 0.33, 0.14, False))
    p.bloco(-0.62, 0.5, -0.24, 0.62, 1.95, -0.2, 'OliveDark')
    for x in (-0.62, 0.58): p.bloco(x, 0.5, -0.2, x + 0.04, 1.95, 0.22, 'OliveDark')
    p.bloco(-0.64, 1.94, -0.25, 0.64, 2.05, 0.24, 'OliveDark', 0.01)
    p.bloco(-0.58, 0.5, -0.2, 0.58, 0.53, 0.18, 'WoodDark')
    p.bloco(-0.58, 1.3, -0.2, 0.1, 1.36, -0.07, 'WoodDark')
    from OFICINA_acervo_mer_obra import fuzil
    for q in range(4):
        with p.frame(-0.46 + q * 0.16, 0.53, 0.0, 0, -6): fuzil(p)
    p.bloco(0.14, 0.53, -0.2, 0.17, 1.94, 0.12, 'WoodDark')
    for q in range(3):
        y = 0.85 + q * 0.36
        p.bloco(0.17, y - 0.025, -0.2, 0.58, y, 0.12, 'WoodDark')
        for t in range(2):
            with p.frame(0.28 + t * 0.19, y + 0.001, 0.02, 0):
                p.bloco(-0.07, 0.075, -0.012, 0.07, 0.105, 0.012, 'MetalDark', 0.0)
                p.prisma([(0.02, 0.0), (0.06, 0.0), (0.05, 0.08), (0.012, 0.08)], 'z', -0.011, 0.011, 'ClothBlack')
    for q in range(3): p.bloco(0.2 + q * 0.12, 0.531, -0.1, 0.3 + q * 0.12, 0.61, 0.08, ('ClothOlive', 'KhakiDark', 'ClothOlive')[q])
    for s in (0, 1):
        x0 = -0.6 + s * 0.602
        for a, c, d, e in ((x0, 0.52, x0 + 0.03, 1.94), (x0 + 0.568, 0.52, x0 + 0.598, 1.94), (x0 + 0.03, 0.52, x0 + 0.568, 0.55), (x0 + 0.03, 1.91, x0 + 0.568, 1.94), (x0 + 0.03, 1.21, x0 + 0.568, 1.235)): p.bloco(a, c, 0.2, d, e, 0.235, 'MetalPlateDark')
        for q in range(1, 6): p.cano([(x0 + 0.03 + q * 0.09, 0.54, 0.217), (x0 + 0.03 + q * 0.09, 1.92, 0.217)], 0.006, 'MetalLight', 5)
    p.bloco(-0.05, 1.14, 0.234, 0.05, 1.27, 0.262, 'Brass', 0.008)
    p.bloco(-0.005, 1.18, 0.261, 0.005, 1.21, 0.267, 'ClothBlack')


@cid('quadro_investigacao', 2.00, 0.06, 1.30, 'mural de cortiça com fotos e barbante; base a 0,9 m', onde='parede', solido=None)
def quadroInvestigacao(p, rng, i):
    w, h = 1.9, 1.2
    p.bloco(-w / 2, 0, 0, w / 2, h, 0.02, 'LogEnd')
    for x0, y0, x1, y1 in ((-w / 2 - 0.05, -0.05, w / 2 + 0.05, 0), (-w / 2 - 0.05, h, w / 2 + 0.05, h + 0.05), (-w / 2 - 0.05, 0, -w / 2, h), (w / 2, 0, w / 2 + 0.05, h)): p.bloco(x0, y0, 0, x1, y1, 0.04, 'WoodDark', 0.007)
    pinos = []
    for x, y, t, g in ((0.7, 0.95, 'f', 5), (0.25, 0.9, 'f', -4), (-0.7, 0.92, 'f', 6), (-0.2, 0.55, 'm', 0), (0.72, 0.4, 'p', -6), (0.35, 0.3, 'p', 7), (-0.72, 0.35, 'f', -3), (-0.55, 0.62, 'n', 8), (0.45, 0.62, 'n', -9)):
        with p.frame(x, y, 0.02, 0, 0, g):
            if t == 'f':
                p.bloco(-0.1, -0.13, 0, 0.1, 0.11, 0.0055, claro)
                p.bloco(-0.085, -0.075, 0.003, 0.085, 0.095, 0.0105, 'SteelGrayDark')
                p.torno([(0.032, 0.008), (0.03, 0.0145)], 'PlasterPeach', 12, (0, 0.035, 0), 'z')
                p.prisma([(-0.06, -0.074), (0.06, -0.074), (0.045, -0.015), (-0.045, -0.015)], 'z', 0.008, 0.0142, ('ClothNavy', 'TimberRed', 'PaintGreen')[int(abs(x * 10)) % 3])
            elif t == 'm':
                p.bloco(-0.26, -0.2, 0, 0.26, 0.2, 0.0055, 'PlasterMint')
                p.prisma([(-0.26, -0.2), (0.1, -0.2), (0.02, -0.05), (-0.1, 0.02), (-0.26, 0.05)], 'z', 0.002, 0.0098, 'PlasterSky')
                for a, c in (((-0.05, -0.02, 0.008), (0.26, 0.1, 0.008)), ((0.1, 0.2, 0.008), (0.05, -0.1, 0.008))): p.barra(a, c, 0.012, 0.005, 'PlasterOchre')
                p.torno([(0.035, 0.0095), (0.03, 0.0125)], 'ClothRed', 14, (0.08, 0.04, 0), 'z')
            elif t == 'p':
                p.bloco(-0.09, -0.12, 0, 0.09, 0.12, 0.0055, 'Paper')
                for q in range(5): p.bloco(-0.07, 0.07 - q * 0.035, 0.003, 0.07 - 0.03 * (q % 2), 0.08 - q * 0.035, 0.0098, 'StoneDust')
            else: p.bloco(-0.05, -0.05, 0, 0.05, 0.05, 0.0065, 'MechaYellow')
            topo = 0.09 if t in 'fp' else 0.035 if t == 'n' else 0.04
            p.torno([(0.006, 0.004), (0.006, 0.02), (0.012, 0.022), (0.011, 0.032)], 'ClothRed', 8, (0.08 if t == 'm' else 0, topo, 0), 'z')
        pinos.append((x + (0.08 if t == 'm' else 0), y + topo, 0.046))
    for a, c in ((0, 3), (1, 3), (2, 3), (4, 3), (6, 3), (0, 1), (5, 4)): p.cano([pinos[a], pinos[c]], 0.0035, 'ClothRed', 4)


@cid('ficha_altura', 1.20, 0.03, 1.30, 'quadro de medir altura; base a 0,9 m', onde='parede', solido=None)
def fichaAltura(p, rng, i):
    p.bloco(-0.6, 0.9, 0, 0.6, 2.2, 0.015, claro)
    for q in range(13):
        y = 0.92 + q * 0.0965
        p.bloco(-0.58, y, 0.014, 0.58 if q % 2 == 0 else 0.3, y + 0.012, 0.021, 'ClothBlack')
        if q % 2 == 0: p.texto('1,%02d' % (q * 10) if q < 10 else '%d,%02d' % (1 + q // 10, (q % 10) * 10), (-0.47, y + 0.055, 0.0205), 0.055, 'ClothBlack')


@cid('mastro_bandeira', 4.07, 0.90, 7.13, 'mastro de 7 m com a bandeira do porto', solido=[(-0.45, 0, -0.45, 0.45, 0.4, 0.45), (-0.06, 0.3, -0.06, 0.06, 7.0, 0.06)], pegada=(-0.5, 0, -0.5, 0.5, 6.9, 0.5), centra='', fora=True)
def mastroBandeira(p, rng, i):
    p.bloco(-0.45, 0, -0.45, 0.45, 0.2, 0.45, 'Concrete', 0.02)
    p.bloco(-0.3, 0.2, -0.3, 0.3, 0.4, 0.3, 'Concrete', 0.02)
    p.cano([(0, 0.35, 0), (0, 7.0, 0)], [0.05, 0.03], claro, 10)
    p.torno([(0.02, 6.98), (0.06, 7.03), (0.06, 7.08), (0.01, 7.13)], 'Brass', 12)
    bandeira(p, 0.03, 5.55, 0, 2.0, 1.3)
    p.cano([(0.06, 6.88, 0.0), (0.075, 1.2, 0.0)], 0.005, claro, 4, em='d')
    p.bloco(0.04, 1.12, -0.03, 0.08, 1.22, 0.03, 'MetalDark', em='d')


def bandeira(p, x, y, z, w, h):
    n = 14
    onda = lambda u: 0.13 * math.sin(u * 5.2) * (0.25 + 0.75 * u)
    cai = lambda u: -0.12 * u * u
    for a, c, cor in ((0.0, 0.3, 'AirlinerTeal'), (0.3, 0.38, claro), (0.38, 1.0, 'ClothNavy')):
        p.folha([[(x + w * q / n, y + h * t + cai(q / n), z + onda(q / n)) for q in range(n + 1)] for t in (a, c)][::-1], cor, 0.014)
    u = 0.36
    for s in (0, 1):
        with p.frame(x + w * u, y + h * 0.69 + cai(u), z + onda(u) - 0.007, math.degrees(math.atan2(-(onda(u + 0.02) - onda(u - 0.02)), 0.04 * w)) + s * 180):
            for q in range(8):
                a = math.tau * q / 8
                p.prisma([(math.cos(a - 0.2) * 0.17, math.sin(a - 0.2) * 0.17), (math.cos(a + 0.2) * 0.17, math.sin(a + 0.2) * 0.17), (math.cos(a) * 0.27, math.sin(a) * 0.27)], 'z', 0.0, 0.022, 'PlasterOchre')
            p.torno([(0.14, 0), (0.14, 0.024)], 'PlasterOchre', 16, eixo='z')


@cid('bandeira_sala', 0.59, 0.47, 2.38, 'bandeira em mastro de gabinete')
def bandeiraSala(p, rng, i):
    p.torno([(0.18, 0), (0.18, 0.03), (0.06, 0.07), (0.03, 0.12)], 'WoodDark', 16)
    p.cano([(0, 0.08, 0), (0, 2.25, 0)], 0.016, 'Brass', 8)
    p.torno([(0.012, 2.24), (0.035, 2.28), (0.004, 2.38)], 'Brass', 8)
    for a, c, cor in ((0.0, 0.3, 'AirlinerTeal'), (0.3, 0.37, claro), (0.37, 1.0, 'ClothNavy')):
        n = 9
        lin = []
        for t in (a, c):
            y = 0.85 + 1.3 * t
            r = 0.05 + 0.2 * (1 - t)
            lin.append([(math.sin(math.radians(-100 + 200 * q / n)) * r * (1.15 if q % 2 else 0.8), y, 0.0 + math.cos(math.radians(-100 + 200 * q / n)) * r * (1.15 if q % 2 else 0.8)) for q in range(n + 1)])
        p.folha(lin, cor, 0.012, liso=False)


@cid('pulpito', 0.78, 0.54, 1.47, 'púlpito com microfone e brasão; orador em -z', frente=0.4)
def pulpito(p, rng, i):
    p.bloco(-0.36, 0, -0.26, 0.36, 0.07, 0.28, 'WoodDark', 0.012)
    p.prisma([(-0.27, 0.065), (0.27, 0.065), (0.33, 1.08), (-0.33, 1.08)], 'z', 0.02, 0.22, 'WoodLight', encolhe=0.012)
    for s in (-1, 1): p.prisma([(s * 0.25, 0.065), (s * 0.29, 0.065), (s * 0.35, 1.08), (s * 0.31, 1.08)], 'z', -0.22, 0.235, 'WoodDark')
    p.prisma([(-0.26, 1.06), (0.27, 1.16), (0.27, 1.2), (-0.26, 1.1)], 'x', -0.39, 0.39, 'WoodDark', encolhe=0.008)
    with p.frame(0, 1.128, -0.02, 0, -10.7):
        p.bloco(-0.33, 0.0, -0.235, 0.33, 0.03, -0.22, 'Brass')
        papel(p, 0.05, 0.026, -0.03, 180, 2)
    p.torno([(0.15, 0.218), (0.16, 0.228), (0.14, 0.24)], 'Brass', 20, (0, 0.66, 0), 'z')
    p.torno([(0.13, 0.236), (0.125, 0.246)], 'ClothNavy', 20, (0, 0.66, 0), 'z')
    for q in range(8):
        a = math.tau * q / 8
        p.prisma([(math.cos(a - 0.25) * 0.05, 0.66 + math.sin(a - 0.25) * 0.05), (math.cos(a + 0.25) * 0.05, 0.66 + math.sin(a + 0.25) * 0.05), (math.cos(a) * 0.11, 0.66 + math.sin(a) * 0.11)], 'z', 0.24, 0.254, 'Brass')
    p.cano([(-0.2, 1.17, 0.18), (-0.2, 1.33, 0.16), (-0.17, 1.42, 0.03)], 0.007, 'MetalDark', 6, 0.08)
    with p.frame(-0.168, 1.43, 0.01, 0, 20): p.torno([(0.012, 0.03), (0.024, 0.0), (0.024, -0.05), (0.012, -0.065)], 'ClothBlack', 10, eixo='z')


@cid('urna', 0.42, 0.35, 0.41, 'urna de voto com fenda', onde='tampo')
def urna(p, rng, i):
    p.bloco(-0.2, 0, -0.15, 0.2, 0.3, 0.15, 'ClothNavy', 0.008)
    p.bloco(-0.21, 0.29, -0.16, 0.21, 0.33, 0.16, 'WoodLight', 0.01)
    p.bloco(-0.09, 0.327, -0.012, 0.09, 0.335, 0.012, 'ClothBlack')
    p.prisma([(-0.07, 0.32), (0.05, 0.32), (0.06, 0.4), (-0.06, 0.41)], 'z', -0.004, 0.003, claro)
    p.bloco(-0.12, 0.09, 0.148, 0.12, 0.21, 0.157, claro)
    p.texto('VOTE', (0, 0.15, 0.1605), 0.07, 'ClothRed', largura=0.2)
    p.torno([(0.018, 0.158), (0.018, 0.182)], 'Brass', 10, (0, 0.29, 0), 'z')
    p.cano([(-0.013, 0.295, 0.17), (-0.013, 0.325, 0.17), (0.013, 0.325, 0.17), (0.013, 0.295, 0.17)], 0.004, inox, 5)


@cid('cofre_grande', 1.10, 1.03, 1.70, 'cofre da prefeitura, fechado', frente=0.8)
def cofreGrande(p, rng, i):
    for x in (-0.42, 0.42):
        for z in (-0.32, 0.32): p.torno([(0.06, 0), (0.06, 0.07)], 'MetalDark', 10, (x, 0, z))
    p.bloco(-0.55, 0.06, -0.45, 0.55, 1.7, 0.36, 'SlateDark', 0.035)
    p.bloco(-0.5, 0.12, 0.355, 0.5, 1.64, 0.375, 'ClothBlack')
    p.bloco(-0.48, 0.14, 0.365, 0.48, 1.62, 0.45, 'SlateRock', 0.025)
    for x0, y0, x1, y1 in ((-0.42, 0.2, 0.42, 0.215), (-0.42, 1.545, 0.42, 1.56), (-0.42, 0.215, -0.405, 1.545), (0.405, 0.215, 0.42, 1.545)): p.bloco(x0, y0, 0.445, x1, y1, 0.4555, 'Brass')
    for y in (0.35, 0.88, 1.41): p.torno([(0.035, y - 0.09), (0.04, y - 0.08), (0.04, y + 0.08), (0.035, y + 0.09)], 'MetalLight', 12, (-0.5, 0, 0.42))
    p.torno([(0.09, 0.448), (0.09, 0.462), (0.075, 0.468), (0.05, 0.47), (0.045, 0.5), (0.035, 0.505)], lambda q, s: 'Brass' if q < 2 else inox, 24, (0.05, 1.14, 0), 'z')
    for q in range(12):
        a = math.tau * q / 12
        p.barra((0.05 + math.cos(a) * 0.058, 1.14 + math.sin(a) * 0.058, 0.4685), (0.05 + math.cos(a) * 0.072, 1.14 + math.sin(a) * 0.072, 0.4685), 0.004, 0.006, 'ClothBlack')
    c = (0.05, 0.8)
    p.torno([(0.06, 0.445), (0.06, 0.47), (0.03, 0.48), (0.03, 0.56)], inox, 14, (*c, 0), 'z')
    for q in range(5):
        a = math.tau * q / 5 + math.pi / 2
        p.cano([(c[0], c[1], 0.545), (c[0] + math.cos(a) * 0.19, c[1] + math.sin(a) * 0.19, 0.545)], 0.014, inox, 8)
        p.bola((c[0] + math.cos(a) * 0.2, c[1] + math.sin(a) * 0.2, 0.545), 0.028, 'ClothBlack', 1)
    p.bloco(-0.16, 1.38, 0.448, 0.26, 1.48, 0.4565, 'Brass')
    p.texto('FORTE & FILHOS', (0.05, 1.43, 0.46), 0.045, 'ClothBlack', largura=0.38)


def retratoGente(p, w, h, i):
    pele, cabelo, roupa_ = (('PlasterPeach', 'SteelGrayLight', 'ClothBlack'), ('SkinDark', 'ClothBlack', 'TimberRed'), ('Skin', 'WoodDark', 'ClothNavy'))[i]
    p.bloco(-w / 2, 0, 0.0, w / 2, h, 0.012, ('PaintGreen', 'PlasterOchre', 'VerdigrisDark')[i])
    p.prisma([(-w * 0.42, 0.001), (w * 0.42, 0.001), (w * 0.34, h * 0.26), (w * 0.12, h * 0.34), (-w * 0.12, h * 0.34), (-w * 0.34, h * 0.26)], 'z', 0.008, 0.02, roupa_)
    p.prisma([(-w * 0.09, h * 0.33), (0, h * 0.14), (w * 0.09, h * 0.33)], 'z', 0.015, 0.0255, claro)
    p.bloco(-w * 0.06, h * 0.31, 0.01, w * 0.06, h * 0.45, 0.024, pele)
    oval = lambda rx, ry, cy, n=16: [(math.cos(math.tau * q / n) * rx, cy + math.sin(math.tau * q / n) * ry) for q in range(n)]
    p.prisma(oval(w * 0.2, h * 0.2, h * 0.62), 'z', 0.01, 0.022, cabelo)
    p.prisma(oval(w * 0.155, h * 0.17, h * 0.57), 'z', 0.015, 0.03, pele)
    for s in (-1, 1):
        p.bloco(s * w * 0.07 - 0.008, h * 0.59, 0.028, s * w * 0.07 + 0.008, h * 0.605, 0.0365, 'ClothBlack')
        p.bloco(s * w * 0.07 - 0.02, h * 0.63, 0.028, s * w * 0.07 + 0.02, h * 0.64, 0.0365, cabelo)
    p.bloco(-0.008, h * 0.53, 0.028, 0.008, h * 0.58, 0.037, 'PlasterOchre' if i == 1 else 'PlasterPink')
    if i == 0: p.prisma([(-w * 0.1, h * 0.495), (0, h * 0.52), (w * 0.1, h * 0.495), (0, h * 0.505)], 'z', 0.028, 0.037, cabelo)
    p.bloco(-w * 0.06, h * 0.475, 0.028, w * 0.06, h * 0.484, 0.036, 'TimberRed')
    if i == 0: p.prisma([(-w * 0.32, h * 0.26), (-w * 0.2, h * 0.3), (w * 0.24, 0.002), (w * 0.1, 0.002)], 'z', 0.017, 0.0275, 'PlasterOchre')


@cid('retrato', 0.70, 0.06, 0.88, 'retrato oficial de prefeito inventado; base a 1,4 m', onde='parede', solido=None, variantes=3)
def retrato(p, rng, i):
    w, h = 0.56, 0.74
    retratoGente(p, w, h, i)
    for x0, y0, x1, y1 in ((-w / 2 - 0.07, -0.07, w / 2 + 0.07, 0), (-w / 2 - 0.07, h, w / 2 + 0.07, h + 0.07), (-w / 2 - 0.07, 0, -w / 2, h), (w / 2, 0, w / 2 + 0.07, h)):
        p.bloco(x0, y0, 0, x1, y1, 0.045, 'AgedGold', 0.012)
    p.bloco(-0.11, -0.055, 0.043, 0.11, -0.02, 0.052, 'Brass')
    p.texto(('1954 - 1962', '1970 - 1978', '1983 - 1991')[i], (0, -0.0375, 0.0555), 0.018, 'ClothBlack')


@cid('carrinho_bagagem', 1.10, 0.60, 1.85, 'carrinho dourado de hotel com malas', frente=0.4)
def carrinhoBagagem(p, rng, i):
    for x in (-0.42, 0.42):
        for z in (-0.2, 0.2): p.torno([(0.06, x - 0.018), (0.06, x + 0.018)], 'ClothBlack', 14, (0, 0.0605, z), 'x')
    p.bloco(-0.55, 0.12, -0.3, 0.55, 0.17, 0.3, 'Brass', 0.012)
    p.bloco(-0.52, 0.168, -0.27, 0.52, 0.18, 0.27, 'Velvet')
    for z in (-0.26, 0.26): p.cano([(-0.5, 0.16, z), (-0.5, 1.45, z), (-0.35, 1.72, z * 0.6), (0, 1.8, 0)], 0.017, 'Brass', 8, 0.2)
    for z in (-0.26, 0.26): p.cano([(0.5, 0.16, z), (0.5, 1.45, z), (0.35, 1.72, z * 0.6), (0, 1.8, 0)], 0.017, 'Brass', 8, 0.2)
    p.bola((0, 1.81, 0), 0.04, 'Brass', 1)
    for x, z, w, h, d, c, y in ((-0.2, 0, 0.56, 0.2, 0.42, 'TimberRed', 0.18), (-0.18, 0.01, 0.5, 0.17, 0.38, 'KhakiDark', 0.38), (-0.2, 0, 0.36, 0.14, 0.28, 'AirlinerTeal', 0.55)):
        laje(p, x, y, z, w, h, d, 0.035, c, 0.012, 2)
        for s in (-1, 1): p.bloco(x + s * w * 0.32 - 0.014, y + 0.004, z - d / 2 - 0.004, x + s * w * 0.32 + 0.014, y + h + 0.004, z + d / 2 + 0.005, 'Leather')
        alca(p, x, y + h / 2, z + d / 2, 0.11, 'Leather', False, 0.009, 0.03)
    with p.frame(0.3, 0.18, 0, 90):
        laje(p, 0, 0, 0, 0.44, 0.5, 0.18, 0.03, 'ClothNavy', 0.012, 2)
        p.cano([(-0.06, 0.495, 0), (-0.06, 0.54, 0), (0.06, 0.54, 0), (0.06, 0.495, 0)], 0.01, 'Leather', 6, 0.02)


@cid('sofa_saguao', 2.13, 0.83, 0.85, 'sofá de couro capitonê', frente=0.6, variantes=2)
def sofaSaguao(p, rng, i):
    cor, esc = (('TimberRed', 'TimberRedDark'), ('PaintGreen', 'PineDark'))[i]
    for x in (-0.9, 0.9):
        for z in (-0.28, 0.3): p.torno([(0.022, 0), (0.035, 0.05), (0.03, 0.1)], 'WoodDark', 10, (x, 0, z))
    p.bloco(-1.0, 0.09, -0.36, 1.0, 0.3, 0.37, esc, 0.02)
    rolo = lambda a, b, y, z: p.torno([(0.07, a), (0.09, a + 0.012), (0.09, b - 0.012), (0.07, b)], cor, 14, (0, y, z), 'x')
    p.bloco(-1.0, 0.28, -0.4, 1.0, 0.75, -0.24, cor, 0.02)
    rolo(-1.04, 1.04, 0.76, -0.33)
    for s in (-1, 1):
        p.bloco(min(s * 0.88, s * 1.04), 0.1, -0.36, max(s * 0.88, s * 1.04), 0.6, 0.38, cor, 0.02)
        p.torno([(0.075, -0.38), (0.095, -0.365), (0.095, 0.385), (0.075, 0.4)], cor, 14, (s * 0.97, 0.62, 0), 'z')
        p.torno([(0.05, 0.398), (0.03, 0.41)], 'Brass', 12, (s * 0.97, 0.62, 0), 'z')
        for q in range(7): p.torno([(0.009, 0.378), (0.006, 0.388)], 'Brass', 6, (s * 0.97, 0.14 + q * 0.055, 0), 'z')
    for q in range(2): coxim(p, -0.435 + q * 0.87, 0.29, 0.07, 0.86, 0.17, 0.62, cor, esc, 0.05, 0.25)
    for a in range(9):
        for c in range(2):
            x = -0.76 + a * 0.19 + (0.095 if c else 0)
            if x > 0.8: continue
            p.torno([(0.016, -0.243), (0.01, -0.232)], esc, 8, (x, 0.53 + c * 0.12, 0), 'z')
    for a in range(8):
        for d in (-1, 1): p.barra((-0.76 + a * 0.19 + (0 if d > 0 else 0.19), 0.53, -0.2405), (-0.665 + a * 0.19, 0.65, -0.2405), 0.006, 0.006, esc)


@cid('piano_saguao', 1.54, 1.11, 1.21, 'piano de armário com banqueta; pianista em +z', frente=0.6)
def pianoSaguao(p, rng, i):
    p.bloco(-0.74, 0.0, -0.4, 0.74, 0.1, -0.02, 'WoodDark', 0.01)
    p.bloco(-0.74, 0.09, -0.42, 0.74, 1.16, -0.08, 'TimberRedDark', 0.012)
    p.bloco(-0.77, 1.15, -0.44, 0.77, 1.2, -0.05, 'WoodDark', 0.012)
    for s in (-1, 1):
        p.bloco(min(s * 0.68, s * 0.75), 0.6, -0.1, max(s * 0.68, s * 0.75), 0.8, 0.2, 'TimberRedDark', 0.012)
        p.torno([(0.03, 0), (0.04, 0.04), (0.025, 0.1), (0.045, 0.35), (0.03, 0.5), (0.045, 0.6)], 'WoodDark', 10, (s * 0.7, 0, 0.15))
        p.bloco(min(s * 0.68, s * 0.74), 0.0, -0.05, max(s * 0.68, s * 0.74), 0.06, 0.2, 'WoodDark', 0.008)
    p.bloco(-0.68, 0.6, -0.1, 0.68, 0.68, 0.2, 'TimberRedDark', 0.01)
    p.bloco(-0.66, 0.678, 0.02, 0.66, 0.705, 0.18, claro)
    n = 42
    for q in range(1, n): p.bloco(-0.66 + q * 1.32 / n - 0.0015, 0.7, 0.02, -0.66 + q * 1.32 / n + 0.0015, 0.7065, 0.181, 'ClothGray')
    for q in range(n):
        if q % 7 in (2, 6): continue
        x = 0.66 - (q + 1) * 1.32 / n
        p.bloco(x - 0.009, 0.7, 0.02, x + 0.009, 0.722, 0.11, 'ClothBlack')
    p.bloco(-0.68, 0.7, -0.09, 0.68, 0.76, 0.015, 'WoodDark', 0.008)
    with p.frame(0, 0.86, -0.045, 0, -12):
        p.bloco(-0.3, 0, -0.012, 0.3, 0.02, 0.05, 'WoodDark')
        for s in (-1, 1): p.bloco(s * 0.105 - 0.1, 0.02, 0.0, s * 0.105 + 0.1, 0.28, 0.008, 'Paper')
        for s in (-1, 1):
            for q in range(5): p.bloco(s * 0.105 - 0.08, 0.06 + q * 0.042, 0.006, s * 0.105 + 0.08, 0.066 + q * 0.042, 0.0125, 'StoneDust')
    for s in (-1, 1): p.bloco(s * 0.42 - 0.17, 0.2, -0.082, s * 0.42 + 0.17, 0.54, -0.07, 'WoodDark', 0.006)
    for x in (-0.05, 0.05): p.bloco(x - 0.018, 0.04, -0.03, x + 0.018, 0.055, 0.09, 'Brass')
    for x in (-0.18, 0.18):
        for z in (0.42, 0.62): pezinho(p, x, z, 0.42, 0.018, 0.013, 'WoodDark', 0.015)
    p.bloco(-0.22, 0.4, 0.37, 0.22, 0.45, 0.67, 'WoodDark', 0.01)
    coxim(p, 0, 0.45, 0.52, 0.42, 0.05, 0.28, 'Velvet', None, 0.03, 0.4)


@cid('espreguicadeira_hotel', 0.65, 1.85, 0.89, 'espreguiçadeira com toalha; pés em +z', frente=0.0, fora=True, variantes=3)
def espreguicadeiraHotel(p, rng, i):
    cor = ('PlasterOchre', 'AirlinerTeal', 'ClothRed')[i]
    for x in (-0.3, 0.3):
        p.bloco(x - 0.025, 0.24, -0.9, x + 0.025, 0.3, 0.95, claro, 0.01)
        for z in (-0.7, 0.8): p.bloco(x - 0.025, 0, z - 0.025, x + 0.025, 0.25, z + 0.025, claro, 0.006)
    for z in (-0.7, 0.8): p.bloco(-0.28, 0.12, z - 0.015, 0.28, 0.16, z + 0.015, claro)
    for q in range(10): p.bloco(-0.3, 0.297, -0.18 + q * 0.112, 0.3, 0.315, -0.09 + q * 0.112, claro)
    with p.frame(0, 0.305, -0.2, 0, 42):
        for x in (-0.29, 0.29): p.bloco(x - 0.02, -0.015, -0.78, x + 0.02, 0.012, 0.0, claro, 0.006)
        for q in range(6): p.bloco(-0.29, 0.0, -0.76 + q * 0.125, 0.29, 0.016, -0.66 + q * 0.125, claro)
        coxim(p, 0, 0.016, -0.38, 0.54, 0.06, 0.74, cor, claro, 0.04, 0.3)
        coxim(p, 0, 0.075, -0.63, 0.4, 0.07, 0.2, claro, None, 0.04, 0.5)
    coxim(p, 0, 0.315, 0.38, 0.54, 0.06, 1.08, cor, claro, 0.04, 0.2)
    p.folha([[(x, y, z) for x, y in ((-0.3, 0.2), (-0.285, 0.386), (0.285, 0.386), (0.3, 0.17))][::-1] for z in (0.42, 0.6, 0.78)][::-1], ('PlasterSky', 'PlasterPeach', claro)[i], 0.012)


@cid('guarda_sol', 2.64, 2.64, 2.72, 'guarda-sol listrado de 2,6 m', solido=[(-0.22, 0, -0.22, 0.22, 0.12, 0.22), (-0.04, 0.1, -0.04, 0.04, 2.4, 0.04)], pegada=(-0.25, 0, -0.25, 0.25, 2.4, 0.25), centra='', fora=True, variantes=3)
def guardaSol(p, rng, i):
    cor = ('ClothRed', 'BossReserved05', 'PlasterOchre')[i]
    p.torno([(0.23, 0), (0.23, 0.07), (0.05, 0.12)], 'Concrete', 16)
    p.cano([(0, 0.1, 0), (0, 2.6, 0)], 0.022, claro, 8)
    n, R = 12, 1.3
    perfil = [(0.03, 2.62), (R * 0.4, 2.5), (R * 0.75, 2.3), (R, 2.05)]
    for q in range(n):
        a0, a1 = math.tau * q / n, math.tau * (q + 1) / n
        m = (a0 + a1) / 2
        c = (cor, 'PlasterWhite')[q % 2]
        p.folha([[(math.cos(a) * r * f, y, math.sin(a) * r * f) for a, f in ((a0, 1), (m, 0.95), (a1, 1))] for r, y in perfil], c, 0.014, liso=False)
        p.folha([[(math.cos(a) * r, y, math.sin(a) * r) for a, r, y in ((a0, R, 2.05), (m, R * 0.95, 2.05), (a1, R, 2.05))], [(math.cos(a) * r, y, math.sin(a) * r) for a, r, y in ((a0, R * 1.005, 1.97), (m, R * 0.955, 1.9), (a1, R * 1.005, 1.97))]], c, 0.012, liso=False)
        p.cano([(0, 2.2, 0), (math.cos(a0) * R * 0.62, 2.36, math.sin(a0) * R * 0.62)], 0.007, claro, 4, em='d')
    p.torno([(0.04, 2.16), (0.04, 2.24)], claro, 10)
    p.torno([(0.03, 2.6), (0.04, 2.65), (0.01, 2.72)], cor, 10)


def aguaPiscina(b, i):
    from ABISMO_base import tanque
    b.a.quad((-2.12, 0.33, -1.32), (-2.12, 0.33, 1.32), (2.12, 0.33, 1.32), (2.12, 0.33, -1.32), 'WaterShallow')
    tanque(b, 0, 0.33, 0, 2.12, 1.32, 0.29, redondo=False)


@cid('piscina_pequena', 5.04, 3.44, 0.97, 'piscina rasa de azulejo com água viva; borda de 0,4 m, sai-se sem pular', solido=[(-2.5, 0, -1.7, 2.5, 0.4, -1.3), (-2.5, 0, 1.3, 2.5, 0.4, 1.7), (-2.5, 0, -1.3, -2.1, 0.4, 1.3), (2.1, 0, -1.3, 2.5, 0.4, 1.3), (-2.1, 0, -1.3, 2.1, 0.04, 1.3)], centra='', fora=True, depois=aguaPiscina)
def piscinaPequena(p, rng, i):
    for x0, z0, x1, z1 in ((-2.48, -1.68, 2.48, -1.3), (-2.48, 1.3, 2.48, 1.68), (-2.48, -1.3, -2.1, 1.3), (2.1, -1.3, 2.48, 1.3)): p.bloco(x0, 0, z0, x1, 0.35, z1, 'PlasterWhite')
    for x0, z0, x1, z1 in ((-2.52, -1.72, 2.52, -1.27), (-2.52, 1.27, 2.52, 1.72), (-2.52, -1.27, -2.07, 1.27), (2.07, -1.27, 2.52, 1.27)): p.bloco(x0, 0.34, z0, x1, 0.4, z1, 'FloorTile', 0.012)
    p.bloco(-2.1, 0, -1.3, 2.1, 0.04, 1.3, 'PlasterSky')
    for q in range(1, 14): p.bloco(-2.1 + q * 0.3 - 0.006, 0.038, -1.3, -2.1 + q * 0.3 + 0.006, 0.0455, 1.3, claro, em='d')
    for q in range(1, 9): p.bloco(-2.1, 0.038, -1.3 + q * 0.29 - 0.006, 2.1, 0.0452, -1.3 + q * 0.29 + 0.006, claro, em='d')
    for s in (-1, 1):
        p.bloco(-2.08, 0.27, min(s * 1.285, s * 1.302), 2.08, 0.34, max(s * 1.285, s * 1.302), 'BossReserved05', em='d')
        p.bloco(min(s * 2.485, s * 2.476), 0.0, -1.6, max(s * 2.485, s * 2.476), 0.09, 1.6, 'BossReserved05', em='d')
    for z in (-0.25, 0.25): p.cano([(2.35, 0.39, z), (2.35, 0.95, z), (2.0, 0.95, z), (1.95, 0.05, z)], 0.02, inox, 8, 0.16)
    p.cano([(math.cos(math.tau * s / 18) * 0.28 - 1.0, 0.36, math.sin(math.tau * s / 18) * 0.28 + 0.3) for s in range(18)], 0.075, 'ClothRed', 8, fechado=True, em='d')


@cid('porta_elevador', 1.70, 0.12, 2.60, 'porta de elevador parado com mostrador; só enfeite', onde='parede', solido='caixa')
def portaElevador(p, rng, i):
    p.bloco(-0.85, 0, 0, -0.62, 2.35, 0.09, 'Marble', 0.01)
    p.bloco(0.62, 0, 0, 0.85, 2.35, 0.09, 'Marble', 0.01)
    p.bloco(-0.85, 2.15, 0, 0.85, 2.6, 0.091, 'Marble', 0.01)
    for s in (-1, 1):
        x0, x1 = sorted((s * 0.004, s * 0.62))
        p.bloco(x0, 0.02, 0, x1, 2.15, 0.035, 'Brass')
        for q in range(4): p.bloco(min(s * (0.07 + q * 0.14), s * (0.15 + q * 0.14)), 0.12, 0.033, max(s * (0.07 + q * 0.14), s * (0.15 + q * 0.14)), 2.05, 0.044, 'BrassDark')
        for y in (0.75, 1.4): p.bloco(x0 + 0.03, y, 0.034, x1 - 0.03, y + 0.05, 0.052, 'Brass')
    p.bloco(-0.62, 0, 0, 0.62, 0.025, 0.1, 'MetalLight')
    meia = [(math.cos(math.pi * q / 14) * 0.27, 2.24 + math.sin(math.pi * q / 14) * 0.27) for q in range(15)]
    p.prisma(meia, 'z', 0.085, 0.105, 'Brass')
    p.prisma([(x * 0.9, 2.255 + (y - 2.24) * 0.88) for x, y in meia], 'z', 0.1, 0.111, 'PlasterCream')
    for q in range(6):
        a = math.pi * (0.1 + 0.8 * q / 5)
        p.texto(str(q) if q else 'T', (math.cos(a) * 0.19, 2.255 + math.sin(a) * 0.19, 0.1145), 0.045, 'ClothBlack')
    p.barra((0, 2.265, 0.115), (math.cos(1.1) * 0.14, 2.265 + math.sin(1.1) * 0.14, 0.115), 0.008, 0.012, 'ClothRed')
    p.bloco(-0.77, 1.08, 0.088, -0.7, 1.24, 0.1, 'Brass')
    p.torno([(0.016, 0.098), (0.014, 0.11)], 'HotSpark', 12, (-0.735, 1.19, 0), 'z', em='g')
    p.torno([(0.016, 0.098), (0.014, 0.11)], 'PlasterCream', 12, (-0.735, 1.13, 0), 'z')
    with p.frame(0, 1.25, 0.05, 0, 0, 5):
        p.bloco(-0.22, -0.1, 0, 0.22, 0.1, 0.012, claro)
        p.texto('PARADO', (0, 0.025, 0.0155), 0.075, 'ClothRed')
        p.texto('USE A ESCADA', (0, -0.055, 0.0155), 0.032, 'ClothBlack')


grupos['ordem_b'] = ['armario_armas', 'quadro_investigacao', 'ficha_altura', 'bandeira_sala', 'pulpito', 'urna', 'cofre_grande', 'retrato']
grupos['hotel'] = ['carrinho_bagagem', 'sofa_saguao', 'piano_saguao', 'espreguicadeira_hotel', 'guarda_sol', 'piscina_pequena', 'porta_elevador', 'mastro_bandeira']


if __name__ == '__main__': trabalha(__file__, grupos)
