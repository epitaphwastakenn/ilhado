from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma_casa import *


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


def retratoGente(p, w, h, i, x0=None, y0=0.0, z=0.012, passo=0.0017):
    x0 = -w / 2 if x0 is None else x0
    t = Pintura(p, x0, y0, x0 + w, y0 + h, z, passo)
    pele, sombra, cabelo, brilho_, terno, lapela = (('Skin', 'DuneShadow', 'SteelGrayLight', 'WinterShade', 'CharLens', 'DeepBlue'), ('SkinDark', 'SandstoneDark', 'DeepBlack', 'CavernRockDark', 'WoodDark', 'BarkDark'), ('Skin', 'SkinDark', 'BarkDark', 'WoodDark', 'DeepBlue', 'BossReserved05'))[i]
    k = w / h
    t.faixas(0, 1, (('PineDark', 'PineMid', 'VerdigrisDark', 'PineDark'), ('BruteDark', 'AgedGoldDark', 'AgedGold', 'AgedGoldDark'), ('CastleBannerDark', 'CastleBanner', 'CastleBanner', 'CastleBannerDark'))[i])
    t.pol([(0.0, 1), (0.22, 1), (0.16, 0.7), (0.2, 0.4), (0.08, 0.2), (0, 0.18)], ('CastleBanner', 'PineDark', 'DeepBlue')[i], False)
    t.pol([(0.09, 1), (0.13, 1), (0.08, 0.7), (0.1, 0.4), (0.05, 0.3), (0.05, 0.7)], ('CastleBannerDark', 'PineMid', 'DeepBlack')[i])
    t.pol([(0.02, 0), (0.98, 0), (0.95, 0.17), (0.86, 0.26), (0.62, 0.345), (0.38, 0.345), (0.14, 0.26), (0.05, 0.17)], terno)
    t.pol([(0.38, 0.35), (0.62, 0.35), (0.5, 0.04)], 'EyeWhite')
    t.pol([(0.405, 0.3), (0.595, 0.3), (0.585, 0.5), (0.415, 0.5)], sombra)
    for s in (-1, 1): t.pol([(0.5 + s * a, b) for a, b in ((0.1, 0.375), (0.155, 0.345), (0.13, 0.25), (0.02, 0.0), (0.0, 0.0), (0.035, 0.12))], lapela, False)
    t.sobe()
    for s in (-1, 1): t.pol([(0.5 + s * a, b) for a, b in ((0.0, 0.29), (0.095, 0.37), (0.075, 0.265))], 'EyeWhite', False)
    t.sobe()
    t.pol([(0.47, 0.3), (0.53, 0.3), (0.52, 0.262), (0.545, 0.1), (0.5, 0.05), (0.455, 0.1), (0.48, 0.262)], ('CrabShell', 'PineMid', 'AgedGold')[i])
    for q in range(3): t.pol([(0.465 + 0.004 * q, 0.2 - q * 0.045), (0.53, 0.225 - q * 0.045), (0.53, 0.21 - q * 0.045), (0.463 + 0.004 * q, 0.185 - q * 0.045)], 'EyeWhite', False)
    t.sobe()
    for s in (-1, 1): t.bola(0.5 + s * 0.17, 0.605, 0.035, sombra, 12, 1.35, sobe=False)
    t.sobe()
    rosto = [(0.5 + math.sin(a) * (0.17 if math.cos(a) > -0.2 else 0.17 - 0.05 * (-math.cos(a) - 0.2)), 0.62 + math.cos(a) * 0.175) for a in (math.tau * q / 26 for q in range(26))]
    cab = {0: [(0.325, 0.6), (0.31, 0.7), (0.35, 0.8), (0.44, 0.845), (0.56, 0.845), (0.65, 0.8), (0.69, 0.7), (0.675, 0.6)], 1: [(0.31, 0.62), (0.295, 0.74), (0.34, 0.84), (0.46, 0.89), (0.58, 0.88), (0.68, 0.82), (0.705, 0.72), (0.69, 0.62)], 2: [(0.32, 0.6), (0.3, 0.72), (0.36, 0.84), (0.5, 0.875), (0.66, 0.85), (0.7, 0.72), (0.68, 0.6)]}[i]
    t.pol(cab, cabelo)
    t.pol(rosto, pele)
    t.pol([(0.5, 0.445), (0.6, 0.47), (0.655, 0.55), (0.67, 0.64), (0.64, 0.72), (0.62, 0.6), (0.58, 0.51)], sombra)
    franja = {0: [(0.335, 0.66), (0.34, 0.745), (0.42, 0.805), (0.58, 0.81), (0.66, 0.745), (0.665, 0.66), (0.64, 0.72), (0.56, 0.77), (0.44, 0.77), (0.36, 0.72)], 1: [(0.33, 0.64), (0.33, 0.76), (0.4, 0.82), (0.6, 0.82), (0.67, 0.76), (0.67, 0.64), (0.645, 0.72), (0.57, 0.755), (0.43, 0.755), (0.355, 0.72)], 2: [(0.33, 0.64), (0.33, 0.76), (0.42, 0.83), (0.6, 0.82), (0.67, 0.75), (0.67, 0.65), (0.64, 0.73), (0.52, 0.775), (0.4, 0.71), (0.355, 0.72)]}[i]
    t.pol(franja, cabelo)
    t.traco([(0.38, 0.8), (0.46, 0.832), (0.55, 0.828)], 0.007, brilho_, fino=True)
    for s in (-1, 1):
        t.bola(0.5 + s * 0.072, 0.625, 0.029, 'EyeWhite', 14, 0.55, sobe=False)
        t.pol([(0.5 + s * a, b) for a, b in ((0.03, 0.668), (0.07, 0.682), (0.115, 0.668), (0.115, 0.658), (0.07, 0.668), (0.03, 0.655))], cabelo if i else 'SteelGrayDark', False)
    t.sobe()
    for s in (-1, 1): t.bola(0.5 + s * 0.07, 0.625, 0.0145, ('BossReserved05', 'BarkDark', 'PineDark')[i], 12, sobe=False)
    t.sobe()
    for s in (-1, 1): t.bola(0.5 + s * 0.07, 0.625, 0.007, 'DeepBlack', 8, sobe=False)
    t.pol([(0.488, 0.65), (0.508, 0.65), (0.53, 0.56), (0.515, 0.548), (0.485, 0.55), (0.478, 0.56), (0.498, 0.57)], sombra, False)
    t.pol([(0.44, 0.508), (0.475, 0.519), (0.5, 0.514), (0.525, 0.519), (0.56, 0.508), (0.525, 0.493), (0.5, 0.49), (0.475, 0.493)], 'CharTongue' if i != 1 else 'CrabShell')
    t.traco([(0.44, 0.508), (0.5, 0.505), (0.56, 0.508)], 0.005, 'CharMouth')
    if i == 0: t.pol([(0.415, 0.52), (0.45, 0.545), (0.5, 0.54), (0.55, 0.545), (0.585, 0.52), (0.54, 0.525), (0.5, 0.52), (0.46, 0.525)], cabelo)
    if i == 1:
        for s in (-1, 1): t.traco([(0.5 + s * 0.072 + math.cos(a) * 0.044, 0.622 + math.sin(a) * 0.038 * k) for a in (math.tau * q / 16 for q in range(17))], 0.007, 'DeepBlack', False)
        t.traco([(0.472, 0.627), (0.5, 0.633), (0.528, 0.627)], 0.006, 'DeepBlack')
    if i != 1:
        t.pol([(0.09, 0.225), (0.2, 0.28), (0.74, 0.0), (0.56, 0.0)], 'PineMid' if i == 0 else 'AgedGold')
        t.pol([(0.127, 0.244), (0.163, 0.262), (0.68, 0.0), (0.62, 0.0)], 'BlossomYellow' if i == 0 else 'CastleBanner')
    return t


@fino('retrato', 0.70, 0.06, 0.88, 'retrato oficial de prefeito inventado; base a 1,4 m', onde='parede', solido=None, variantes=3)
def retrato(p, rng, i):
    w, h = 0.70, 0.88
    frisa(p, -w / 2, 0, w / 2, h, ((0, 0), (0, 0.026), (0.008, 0.038), (0.02, 0.05), (0.032, 0.052), (0.044, 0.042), (0.052, 0.034), (0.06, 0.036), (0.066, 0.03), (0.07, 0.012)), ('AgedGoldDark', 'AgedGoldDark', 'AgedGold', 'Brass', 'AgedGold', 'AgedGoldDark', 'AgedGoldDark', 'AgedGold', 'AgedGoldDark'))
    for sx in (-1, 1):
        for y, sy in ((0, 1), (h, -1)):
            for a, b, r in ((0.036, 0.036, 0.024), (0.08, 0.03, 0.016), (0.03, 0.08, 0.016), (0.115, 0.028, 0.011), (0.028, 0.115, 0.011)):
                p.torno([(r, 0.04), (r * 0.85, 0.052), (r * 0.45, 0.057), (r * 0.2, 0.054)], 'AgedGold', 10, (sx * (w / 2 - a), y + sy * b, 0), 'z', em='d')
    retratoGente(p, w - 0.14, h - 0.14, i, y0=0.07)
    p.bloco(-0.11, 0.012, 0.045, 0.11, 0.052, 0.0555, 'Brass', 0.0)
    p.texto(('1954 - 1962', '1970 - 1978', '1983 - 1991')[i], (0, 0.032, 0.0565), 0.018, 'DeepBlack', largura=0.18, em='d')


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


def aguaPiscina(b, i):
    from ABISMO_base import tanque
    b.a.quad((-2.12, 0.33, -1.32), (-2.12, 0.33, 1.32), (2.12, 0.33, 1.32), (2.12, 0.33, -1.32), 'WaterShallow')
    tanque(b, 0, 0.33, 0, 2.12, 1.32, 0.29, redondo=False)


grupos['ordem_b'] = ['armario_armas', 'quadro_investigacao', 'ficha_altura', 'bandeira_sala', 'pulpito', 'urna', 'cofre_grande', 'retrato']
grupos['hotel'] = ['sofa_saguao', 'mastro_bandeira']


if __name__ == '__main__': trabalha(__file__, grupos)
