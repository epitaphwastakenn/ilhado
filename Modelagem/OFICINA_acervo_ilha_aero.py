from OFICINA_acervo_cidade_kit import *

teal, laranja, creme = 'AirlinerTeal', 'AirlinerOrange', 'PlasterCream'
coresMala = ('Leather', 'ClothNavy', 'TimberRed', 'PaintGreen', 'ClothKhaki', 'AirlinerTeal', 'ClothBlack', 'PlasterOchre')
voos = (('CA 204', 'PORTO COQUEIRO', '07:40', 'PARTIU'), ('CA 118', 'BAÍA DO SOL', '08:15', 'PARTIU'), ('CA 310', 'SERRA AZUL', '09:05', 'CANCELADO'), ('CA 052', 'ILHA DAS GARÇAS', '09:30', 'CANCELADO'), ('CA 777', 'CAPITAL', '10:10', 'EMBARQUE'), ('CA 421', 'ENSEADA VERDE', '10:45', 'CANCELADO'), ('CA 096', 'PONTA NEGRA', '11:20', 'CANCELADO'), ('CA 233', 'CAPITAL', '12:00', 'CANCELADO'))


def malaEm(p, x, y, z, w, h, d, cor, giro=0, deitada=False):
    with p.frame(x, y, z, giro):
        p.bloco(-w / 2, 0, -d / 2, w / 2, h, d / 2, cor, 0.03)
        for s in (-0.3, 0.3): p.bloco(w * s - 0.025, 0.012, -d / 2 - 0.006, w * s + 0.025, h + 0.006, d / 2 + 0.006, 'Leather' if cor != 'Leather' else 'WoodDark')
        if deitada: p.cano([(-0.09, h * 0.5, d / 2), (-0.08, h * 0.5, d / 2 + 0.05), (0.08, h * 0.5, d / 2 + 0.05), (0.09, h * 0.5, d / 2)], 0.012, 'ClothBlack', 5)
        else: p.cano([(-0.09, h, 0), (-0.08, h + 0.05, 0), (0.08, h + 0.05, 0), (0.09, h, 0)], 0.012, 'ClothBlack', 5)


def rodinha(p, x, z, r=0.06, cor='Rubber', y=None):
    p.torno([(r, -0.02), (r, 0.02)], cor, 10, (x, r if y is None else y, z), 'x')


def pneu(p, x, y, z, r, w, calota='SteelGrayLight', em='k'):
    p.torno([(r * 0.62, -w / 2), (r * 0.94, -w / 2), (r, -w * 0.28), (r, w * 0.28), (r * 0.94, w / 2), (r * 0.62, w / 2)], 'Rubber', 18, (x, y, z), 'x', em=em)
    p.torno([(r * 0.6, -w * 0.4), (r * 0.6, w * 0.4)], calota, 12, (x, y, z), 'x', em=em)


@cid('aero_checkin', 2.30, 1.20, 2.62, 'balcão de check-in com balança e placa; passageiro em +z', frente=0.8, variantes=4, tampos=[(1.08, -1.0, 0.1, 0.0, 0.3)], luz=(0, 2.1, 0.5), brilho=('LabWhite', 5.0, 0.9), solido=[(-1.15, 0, -0.35, 0.3, 1.1, 0.4), (0.3, 0, -0.5, 1.15, 0.4, 0.6)])
def checkin(p, rng, i):
    p.bloco(-1.12, 0, -0.3, 0.28, 0.1, 0.34, 'SteelGrayDark')
    p.bloco(-1.11, 0.1, -0.29, 0.27, 0.98, 0.36, 'PlasterWhite', 0.02)
    for q in range(7): p.bloco(-1.08 + q * 0.19, 0.14, 0.36, -0.95 + q * 0.19, 0.94, 0.385, 'WoodLight' if q % 2 else 'PlankDark')
    p.bloco(-1.15, 0.98, -0.02, 0.3, 1.04, 0.42, 'Marble', 0.015)
    p.bloco(-1.15, 0.74, -0.36, 0.28, 0.78, 0.0, 'WoodLight')
    p.bloco(0.36, 0, -0.52, 1.1, 0.3, 0.6, 'SteelGrayLight', 0.02)
    p.bloco(0.42, 0.3, -0.5, 1.04, 0.33, 0.56, 'Rubber')
    p.bloco(0.32, 0, -0.52, 0.36, 0.62, 0.6, 'SteelGrayDark')
    p.torno([(0.17, 0), (0.17, 0.09), (0.15, 0.1)], 'SteelGrayDark', 14, (0.16, 1.26, 0.3), 'z')
    p.disco((0.16, 1.26, 0.405), 0.145, 'EyeWhite', 14)
    p.barra((0.16, 1.26, 0.41), (0.08, 1.36, 0.41), 0.012, 0.006, 'ClothRed')
    p.bloco(0.12, 1.04, 0.24, 0.2, 1.12, 0.32, 'SteelGrayDark')
    for x in (-1.08, 1.06): p.bloco(x - 0.025, 1.04 if x < 0 else 0.3, -0.28, x + 0.025, 2.62, -0.22, 'SteelGrayLight')
    p.bloco(-1.13, 2.18, -0.32, 1.11, 2.62, -0.18, teal if i % 2 else 'ClothNavy', 0.01)
    p.bloco(-1.13, 2.14, -0.33, 1.11, 2.18, -0.17, laranja)
    p.texto(('COQUEIRO AÉREA', 'BAGAGENS', 'EMBARQUE', 'INFORMAÇÕES')[i], (-0.12, 2.4, -0.176), 0.17, 'EyeWhite', em='g', largura=1.5)
    p.texto(str(i + 1), (0.86, 2.4, -0.176), 0.26, 'EyeWhite', em='g')
    if i != 2: malaEm(p, 0.72, 0.33, 0.05, 0.55, 0.42, 0.2, coresMala[i], 8)
    p.bloco(-0.82, 0.78, -0.3, -0.4, 1.02, -0.04, 'SteelGrayDark', 0.02)
    p.bloco(-0.78, 0.8, -0.31, -0.44, 1.0, -0.3, 'CharLens')


@cid('aero_esteira', 2.00, 1.16, 0.79, 'esteira de bagagem, 2 m em x; enfileire', solido=[(-1.0, 0, -0.58, 1.0, 0.4, 0.58)], centra='', variantes=6)
def esteira(p, rng, i):
    for x in (-0.7, 0.7):
        for z in (-0.44, 0.44): p.bloco(x - 0.04, 0, z - 0.04, x + 0.04, 0.24, z + 0.04, 'SteelGrayDark')
    p.bloco(-1.0, 0.22, -0.5, 1.0, 0.34, 0.5, 'SteelGrayDark')
    p.bloco(-1.0, 0.34, -0.46, 1.0, 0.36, 0.46, 'Rubber')
    for s in (-1, 1): p.bloco(-1.0, 0.2, min(s * 0.48, s * 0.58), 1.0, 0.42, max(s * 0.48, s * 0.58), 'SteelGrayLight', 0.015)
    for q in range(4): p.bloco(-0.98 + q * 0.5, 0.36, -0.46, -0.96 + q * 0.5, 0.365, 0.46, 'ClothBlack')
    if i % 3 != 2: malaEm(p, rng.uniform(-0.5, -0.2), 0.366, rng.uniform(-0.1, 0.1), 0.62, 0.2, 0.44, coresMala[(i * 3) % 8], rng.uniform(-25, 25), True)
    if i % 2: malaEm(p, rng.uniform(0.35, 0.55), 0.366, rng.uniform(-0.1, 0.1), 0.5, 0.36, 0.2, coresMala[(i * 5 + 2) % 8], rng.uniform(50, 110))


@cid('aero_esteira_curva', 1.16, 1.16, 0.42, 'canto de esteira: entra por -x, sai por -z', centra='')
def esteiraCurva(p, rng, i):
    c, n = (-0.58, -0.58), 6
    pt = lambda q, r, y: (c[0] + math.sin(math.radians(90 * q / n)) * r, y, c[1] + math.cos(math.radians(90 * q / n)) * r)
    for r0, r1, y0, y1, cor in ((0.12, 1.04, 0.2, 0.36, 'Rubber'), (0.0, 0.12, 0.2, 0.42, 'SteelGrayLight'), (1.04, 1.16, 0.2, 0.42, 'SteelGrayLight')):
        p.aneis([[pt(q, max(r0, 0.004), y0), pt(q, r1, y0), pt(q, r1, y1), pt(q, max(r0, 0.004), y1)] for q in range(n + 1)], cor)
    for a in (20, 70): p.bloco(c[0] + math.sin(math.radians(a)) * 0.7 - 0.05, 0, c[1] + math.cos(math.radians(a)) * 0.7 - 0.05, c[0] + math.sin(math.radians(a)) * 0.7 + 0.05, 0.22, c[1] + math.cos(math.radians(a)) * 0.7 + 0.05, 'SteelGrayDark')


@cid('aero_carrossel', 5.20, 2.60, 0.95, 'carrossel de bagagem oval com malas esquecidas', centra='', solido=[(-2.6, 0, -0.8, 2.6, 0.45, 0.8), (-1.8, 0, -1.3, 1.8, 0.45, 1.3)])
def carrossel(p, rng, i):
    def volta(r, y, n=8): return [(s * 1.3 + math.sin(math.radians(a)) * r, y, math.cos(math.radians(a)) * r) for s, g in ((1, 0), (-1, 180)) for a in [g + 180 * q / n for q in range(n + 1)]]
    p.aneis([volta(1.22, 0), volta(1.22, 0.2), volta(1.3, 0.22), volta(1.3, 0.34)], 'SteelGrayLight', (False, False))
    p.aneis([volta(1.3, 0.34), volta(1.24, 0.36), volta(0.62, 0.52)], 'Rubber', (False, False))
    p.aneis([volta(0.62, 0.52), volta(0.6, 0.6), volta(0.5, 0.62)], teal, (False, True))
    for q in range(24):
        t = q / 24
        a = volta(1.23, 0.372, 11)[q]
        c = volta(0.64, 0.525, 11)[q]
        p.barra(a, c, 0.02, 0.008, 'ClothBlack')
    p.bloco(-0.5, 0.6, -0.12, 0.5, 0.95, 0.12, 'ClothNavy', 0.02)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180): p.texto('BAGAGEM 1', (0, 0.78, 0.124), 0.14, 'EyeWhite', em='g', largura=0.9)
    for x, z, g, q in ((-1.5, 0.95, 10, 0), (0.4, 0.94, -12, 3), (1.5, -0.95, 170, 5), (-0.6, -0.96, 185, 7), (2.25, 0.2, 80, 2)):
        with p.frame(x, 0.42, z, g, 14): malaEm(p, 0, 0, 0, 0.6, 0.2, 0.42, coresMala[q], 0, True)


@cid('aero_painel_voos', 7.20, 0.37, 2.05, 'painel de voos pendurado, aceso nas duas faces', onde='teto', solido=None, centra='', luz=(0, -1.3, 1.0), brilho=('TorchGlow', 9.0, 1.1))
def painelVoos(p, rng, i):
    for x in (-3.0, 3.0): p.cano([(x, -0.3, 0), (x, 0, 0)], 0.03, 'SteelGrayDark', 6)
    p.bloco(-3.6, -2.05, -0.16, 3.6, -0.3, 0.16, 'SteelGrayDark', 0.03)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            p.bloco(-3.5, -0.62, 0.16, 3.5, -0.36, 0.18, teal)
            p.texto('PARTIDAS', (3.3, -0.49, 0.184), 0.17, 'EyeWhite', em='g', alinha='esquerda')
            p.texto('DEPARTURES', (1.7, -0.49, 0.184), 0.1, 'EyeWhite', alinha='esquerda')
            p.texto('10:07', (-3.3, -0.49, 0.184), 0.18, 'TorchGlow', em='g', alinha='direita')
            for q, (voo, rumo, hora, nota) in enumerate(voos):
                y = -0.75 - q * 0.162
                p.bloco(-3.5, y - 0.07, 0.16, 3.5, y + 0.07, 0.172, 'ClothBlack')
                for txt, x, cor in ((voo, 3.35, 'TorchGlow'), (rumo, 2.2, 'EyeWhite'), (hora, -0.85, 'TorchGlow'), (nota, -1.85, 'LightBladeRed' if nota == 'CANCELADO' else 'LightBladeGreen' if nota == 'EMBARQUE' else 'EyeWhite')): p.texto(txt, (x, y, 0.176), 0.095, cor, em='g', alinha='esquerda')


@cid('aero_longarina', 2.59, 0.65, 0.90, 'quatro cadeiras de saguão presas numa barra', frente=0.6, variantes=4, familia='assento')
def longarina(p, rng, i):
    cor = (laranja, teal, 'PlasterOchre', 'TimberRed')[i]
    p.bloco(-1.25, 0.3, -0.06, 1.25, 0.37, 0.04, 'SteelGrayDark')
    for x in (-0.95, 0.95):
        p.bloco(x - 0.03, 0.03, -0.04, x + 0.03, 0.3, 0.02, 'SteelGrayDark')
        p.bloco(x - 0.04, 0, -0.3, x + 0.04, 0.035, 0.28, 'SteelGrayLight')
    for q in range(4):
        x = -0.96 + q * 0.64
        p.folha([[(x + u * 0.28, y + abs(u) ** 2 * 0.03, z) for u in (-1, -0.4, 0.4, 1)] for z, y in ((0.3, 0.4), (0.24, 0.425), (-0.1, 0.39), (-0.2, 0.44), (-0.27, 0.62), (-0.33, 0.86))], cor, 0.03)
    for x in (-1.28, 0.0, 1.28): p.cano([(x, 0.35, -0.16), (x, 0.6, -0.16), (x, 0.6, 0.16), (x, 0.35, 0.16)], 0.016, 'SteelGrayLight', 5, 0.04)


@cid('aero_poltronas', 1.63, 0.84, 1.16, 'três poltronas de avião; frente em +z', centra='', solido=[(-0.8, 0, -0.3, 0.8, 0.46, 0.3), (-0.8, 0.46, -0.36, 0.8, 1.14, -0.14)], variantes=4, familia='assento')
def poltronas(p, rng, i):
    cor, pano = (('ClothNavy', 'AirlinerTeal'), ('AirlinerTeal', 'ClothNavy'))[i % 2]
    for x in (-0.55, 0.55): p.bloco(x - 0.03, 0, -0.22, x + 0.03, 0.3, 0.22, 'SteelGrayDark')
    for q in range(3):
        x = -0.52 + q * 0.52
        p.bloco(x - 0.235, 0.28, -0.24, x + 0.235, 0.45, 0.3, cor, 0.03)
        with p.frame(x, 0.42, -0.24, 0, -9):
            p.bloco(-0.225, 0, -0.07, 0.225, 0.74, 0.06, cor, 0.035)
            p.bloco(-0.17, 0.48, 0.055, 0.17, 0.72, 0.07, 'PlasterWhite' if (q + i) % 3 else pano)
            p.bloco(-0.17, 0.14, -0.1, 0.17, 0.36, -0.07, 'SteelGrayDark')
    for x in (-0.79, -0.26, 0.26, 0.79): p.bloco(x - 0.022, 0.3, -0.24, x + 0.022, 0.62, 0.2, 'SteelGrayLight')
    if i == 2: malaEm(p, 0.5, 0.45, 0.06, 0.4, 0.26, 0.2, 'TimberRed', 10)
    if i == 3: p.folha([[(x, y, z) for x in (-0.75, -0.5, -0.3)] for y, z in ((0.47, 0.0), (0.47, 0.32), (0.2, 0.34))], 'PlasterOchre', 0.012)


@cid('aero_portico', 1.34, 0.53, 2.35, 'pórtico detector de metais; passa-se por dentro em z', centra='', solido=[(-0.67, 0, -0.25, -0.5, 2.3, 0.25), (0.5, 0, -0.25, 0.67, 2.3, 0.25)])
def portico(p, rng, i):
    for s in (-1, 1): p.bloco(min(s * 0.5, s * 0.67), 0, -0.25, max(s * 0.5, s * 0.67), 2.1, 0.25, 'PlasterWhite', 0.02)
    p.bloco(-0.67, 2.1, -0.25, 0.67, 2.35, 0.25, 'ClothNavy', 0.02)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            p.texto('SEGURANÇA', (0, 2.22, 0.254), 0.11, 'EyeWhite', em='g')
            p.bloco(-0.61, 1.3, 0.25, -0.56, 1.9, 0.262, 'LightBladeGreen', em='g')


@cid('aero_raiox', 1.13, 3.20, 1.50, 'máquina de raio X de bagagem, comprida em z', centra='', solido=[(-0.55, 0, -1.6, 0.55, 0.82, 1.6), (-0.55, 0.8, -0.62, 0.55, 1.5, 0.62)])
def raioX(p, rng, i):
    p.bloco(-0.42, 0.1, -1.55, 0.42, 0.66, 1.55, 'SteelGrayDark', 0.02)
    p.bloco(-0.44, 0.66, -1.6, 0.44, 0.7, 1.6, 'Rubber')
    for s in (-1, 1): p.bloco(min(s * 0.44, s * 0.54), 0.6, -1.58, max(s * 0.44, s * 0.54), 0.8, 1.58, 'SteelGrayLight', 0.015)
    p.bloco(-0.55, 0.7, -0.62, 0.55, 1.5, 0.62, 'PlasterCream', 0.04)
    for s in (-1, 1):
        for q in range(6): p.bloco(-0.42 + q * 0.14, 0.72, s * 0.63 - 0.006, -0.29 + q * 0.14, 1.24, s * 0.63 + 0.006, 'ClothBlack')
        p.bloco(-0.45, 1.24, s * 0.63 - 0.015, 0.45, 1.32, s * 0.63 + 0.015, teal)
        for z in (-1.3, 1.3): p.bloco(s * 0.38 - 0.04, 0, z - 0.04, s * 0.38 + 0.04, 0.1, z + 0.04, 'SteelGrayDark')
    p.bloco(0.55, 0.98, -0.3, 0.562, 1.34, 0.3, 'LumeTeal', em='g')
    malaEm(p, 0.02, 0.7, 1.16, 0.56, 0.2, 0.4, coresMala[1], 8, True)
    malaEm(p, -0.05, 0.7, -1.15, 0.3, 0.36, 0.5, coresMala[0], 4)


@cid('aero_carrinho', 0.58, 1.00, 1.00, 'carrinho de bagagem de passageiro', variantes=4)
def carrinho(p, rng, i):
    for x, z in ((-0.24, 0.42), (0.24, 0.42), (0, -0.4)): rodinha(p, x, z)
    p.cano([(-0.27, 0.13, 0.48), (-0.27, 0.13, -0.36), (0.27, 0.13, -0.36), (0.27, 0.13, 0.48)], 0.018, inox, 6, 0.05, fechado=True)
    for q in range(5): p.barra((-0.27, 0.13, -0.2 + q * 0.15), (0.27, 0.13, -0.2 + q * 0.15), 0.014, 0.014, inox)
    p.cano([(-0.25, 0.13, -0.36), (-0.25, 0.98, -0.48), (0.25, 0.98, -0.48), (0.25, 0.13, -0.36)], 0.018, inox, 6, 0.06)
    p.bloco(-0.24, 0.6, -0.46, 0.24, 0.8, -0.435, (teal, laranja)[i % 2])
    if i < 3:
        malaEm(p, 0, 0.15, 0.12, 0.5, 0.24, 0.62, coresMala[i], 4, True)
        if i: malaEm(p, 0.02, 0.4, 0.08, 0.44, 0.2, 0.5, coresMala[i + 3], -8, True)


@cid('aero_malas', 1.58, 0.73, 0.82, 'pilha de malas abandonadas', variantes=4)
def malas(p, rng, i):
    for q, (x, y, z, w, h, d, g, dt) in enumerate(((-0.42, 0, 0.05, 0.62, 0.24, 0.46, 12, True), (-0.38, 0.245, 0.03, 0.56, 0.22, 0.42, -8, True), (0.28, 0, -0.14, 0.62, 0.5, 0.24, 4, False), (0.3, 0, 0.26, 0.5, 0.36, 0.2, -10, False), (-0.36, 0.47, 0.02, 0.4, 0.28, 0.18, 24, False), (0.66, 0, 0.2, 0.2, 0.42, 0.44, 16, False))[:6 - (i % 2)]): malaEm(p, x, y, z, w, h, d, coresMala[(q * 3 + i * 2) % 8], g, dt)


@cid('aero_trator_malas', 1.36, 2.50, 1.60, 'trator de rampa que puxa os carrinhos de mala; frente em +z', fora=True, solido=[(-0.65, 0, -1.25, 0.65, 0.95, 1.25)])
def tratorMalas(p, rng, i):
    p.bloco(-0.62, 0.28, -1.2, 0.62, 0.72, 1.2, 'MechaYellow', 0.05)
    p.bloco(-0.58, 0.72, 0.3, 0.58, 0.98, 1.16, 'MechaYellow', 0.05)
    p.bloco(-0.63, 0.3, -1.25, 0.63, 0.44, -1.2, 'ClothBlack')
    for z in (-0.78, 0.8):
        for s in (-1, 1): pneu(p, s * 0.58, 0.32, z, 0.32, 0.2)
    p.bloco(-0.5, 0.72, -0.72, 0.5, 0.86, -0.22, 'ClothBlack', 0.03)
    p.bloco(-0.5, 0.86, -0.84, 0.5, 1.25, -0.72, 'ClothBlack', 0.03)
    p.cano([(-0.2, 0.9, 0.36), (-0.2, 1.22, 0.1)], 0.02, 'SteelGrayDark', 6)
    with p.frame(-0.2, 1.22, 0.1, 0, -40): p.torno([(0.19, -0.015), (0.19, 0.015)], 'ClothBlack', 14, (0, 0, 0), 'y')
    for s in (-1, 1): p.bloco(s * 0.4 - 0.09, 0.62, 1.2, s * 0.4 + 0.09, 0.78, 1.23, 'Flash')
    p.cano([(0.5, 0.7, -1.1), (0.5, 1.5, -1.1)], 0.02, 'SteelGrayDark', 5)
    p.bola((0.5, 1.54, -1.1), 0.06, 'HotSpark', 1)


@cid('aero_carreta_malas', 1.50, 2.87, 1.45, 'carreta de malas coberta de rampa, comprida em z', fora=True, variantes=3, solido=[(-0.75, 0, -1.3, 0.75, 1.2, 1.3)])
def carretaMalas(p, rng, i):
    p.bloco(-0.72, 0.36, -1.25, 0.72, 0.48, 1.25, 'SteelGrayDark')
    for z in (-0.85, 0.85):
        for s in (-1, 1): pneu(p, s * 0.55, 0.22, z, 0.22, 0.14)
    for x in (-0.7, 0.7):
        for z in (-1.22, 1.22): p.bloco(x - 0.025, 0.48, z - 0.025, x + 0.025, 1.42, z + 0.025, 'SteelGrayLight')
    p.bloco(-0.75, 1.4, -1.28, 0.75, 1.45, 1.28, (teal, laranja, teal)[i])
    p.cano([(0, 0.4, 1.25), (0, 0.3, 1.42)], 0.03, 'SteelGrayDark', 5)
    for z in (-1.22, 1.22):
        for y in (0.72, 1.0): p.barra((-0.7, y, z), (0.7, y, z), 0.02, 0.02, 'SteelGrayLight')
    for q in range(4 if i < 2 else 1):
        malaEm(p, (-0.3, 0.32)[q % 2], 0.48, -0.78 + (q // 2) * 0.85 + 0.2 * (q % 2), 0.55, 0.26, 0.66, coresMala[(q * 3 + i) % 8], 6 - q * 4, True)
        if q < 3: malaEm(p, (-0.28, 0.3)[q % 2], 0.745, -0.7 + (q // 2) * 0.85 + 0.15 * (q % 2), 0.5, 0.24, 0.55, coresMala[(q * 5 + i + 3) % 8], -9 + q * 7, True)


@cid('aero_console', 2.20, 0.96, 1.31, 'mesa de controle com tela de radar redonda; operador em -z', centra='', variantes=3, luz=(0, 1.3, -0.4), brilho=('LumeTeal', 3.5, 0.7), solido=[(-1.1, 0, -0.35, 1.1, 1.0, 0.5)])
def consoleTorre(p, rng, i):
    p.prisma([(-0.28, 0), (0.48, 0), (0.48, 0.95), (0.3, 1.02), (-0.42, 0.78), (-0.42, 0.7), (-0.28, 0.66)], 'x', -1.1, 1.1, 'PlasterMint', encolhe=0.015)
    with p.frame(0, 0.9, -0.06, 180, -18):
        with p.frame(0, 0, 0, 0, -90):
            if i != 2:
                p.torno([(0.3, 0), (0.3, 0.02), (0.26, 0.035)], 'SteelGrayDark', 20, (0, 0.05, 0), 'z')
                p.disco((0, 0.05, 0.043), 0.24, 'LumeTeal', 20, em='g')
                for r in (0.08, 0.16): p.anel((0, 0.05, 0.047), r, r + 0.008, 'LumeCyan', 18, em='g')
                p.barra((0, 0.05, 0.049), (0.17, 0.2, 0.049), 0.012, 0.004, 'LumeWhite', em='g')
            else:
                for a in range(2): p.bloco(-0.32 + a * 0.34, -0.12, 0, -0.02 + a * 0.34, 0.2, 0.03, 'CharLens')
            for s in (-1, 1):
                for q in range(4):
                    for t in range(3): p.bloco(s * (0.45 + q * 0.14) - 0.04, -0.16 + t * 0.13, 0, s * (0.45 + q * 0.14) + 0.04, -0.09 + t * 0.13, 0.022, ('HotSpark', 'LightBladeGreen', 'SteelGrayDark', 'EyeWhite', 'LightBladeRed')[(q * 2 + t + i) % 5], em='g' if (q + t + i) % 3 == 0 else 'k')
    p.cano([(-0.8, 0.98, 0.28), (-0.8, 1.2, 0.22), (-0.72, 1.3, 0.05)], 0.012, 'SteelGrayDark', 5, 0.05)
    p.torno([(0.02, 0), (0.028, 0.06)], 'ClothBlack', 8, (-0.72, 1.28, 0.03), 'z')
    p.bloco(0.5, 1.0, 0.1, 0.95, 1.03, 0.38, 'Paper')


@cid('aero_telescopio', 0.43, 0.65, 1.50, 'luneta de moeda do terraço; olha para +z', fora=True, variantes=2)
def telescopio(p, rng, i):
    p.torno([(0.22, 0), (0.22, 0.05), (0.07, 0.1), (0.06, 1.05), (0.09, 1.1)], (teal, laranja)[i], 14)
    with p.frame(0, 1.32, 0, 0, 6):
        p.bloco(-0.17, -0.18, -0.2, 0.17, 0.16, 0.16, 'SteelGrayLight', 0.05)
        for s in (-1, 1):
            p.torno([(0.07, 0.14), (0.08, 0.34), (0.065, 0.34)], 'SteelGrayDark', 12, (s * 0.09, 0, 0), 'z')
            p.torno([(0.04, -0.3), (0.045, -0.18)], 'ClothBlack', 10, (s * 0.07, 0.02, 0), 'z')
    p.bloco(-0.05, 1.16, 0.16, 0.05, 1.22, 0.172, 'Brass')


@cid('aero_galley', 2.10, 0.72, 2.02, 'copa de avião com fornos e gavetas', frente=0.6, variantes=2)
def galley(p, rng, i):
    p.bloco(-1.05, 0, -0.34, 1.05, 0.92, 0.3, 'SteelGrayLight', 0.01)
    p.bloco(-1.05, 0.92, -0.36, 1.05, 0.97, 0.36, 'Marble')
    p.bloco(-1.05, 0.97, -0.36, 1.05, 1.3, -0.28, 'SteelGrayDark')
    p.bloco(-1.05, 1.3, -0.36, 1.05, 2.02, 0.1, 'PlasterCream', 0.01)
    for q in range(4):
        x = -1.03 + q * 0.515
        folhaPorta(p, x, 0.08, x + 0.515, 0.9, 0.3, 'SteelGrayLight' if (q + i) % 2 else 'PlasterCream', puxa=(x + 0.257, 0.8, 0.2, False))
        folhaPorta(p, x, 1.34, x + 0.515, 1.98, 0.1, (teal, 'PlasterCream')[(q + i) % 2], puxa=(x + 0.257, 1.42, 0.16, False))
    p.torno([(0.09, 0), (0.09, 0.26), (0.05, 0.3)], 'SteelGrayDark', 12, (-0.6, 0.97, -0.05))
    for q in range(3): p.torno([(0.035, 0), (0.042, 0.09)], 'PlasterWhite', 8, (0.2 + q * 0.12, 0.97, 0.1))


@cid('aero_carrinho_servico', 0.42, 0.90, 1.18, 'carrinho de serviço de bordo', variantes=2)
def carrinhoServico(p, rng, i):
    for x in (-0.15, 0.15):
        for z in (-0.34, 0.34): rodinha(p, x, z, 0.05)
    p.bloco(-0.2, 0.1, -0.41, 0.2, 0.96, 0.41, 'SteelGrayLight', 0.015)
    p.bloco(-0.21, 0.96, -0.43, 0.21, 1.0, 0.43, teal)
    for s in (-1, 1): folhaPorta(p, -0.18, 0.14, 0.18, 0.92, 0.41 if s > 0 else -0.43, 'PlasterCream', puxa=(0, 0.8, 0.16, False) if s > 0 else None)
    for q in range(3): p.torno([(0.032, 0), (0.032, 0.05 + 0.1 * (q % 2)), (0.015, 0.06 + 0.12 * (q % 2))], ('PaintGreen', 'Brass', 'EyeWhite')[q], 8, (-0.1 + q * 0.1, 1.0, -0.15 + q * 0.14))


def manche(p, x):
    p.cano([(x, 0, 0), (x, 0.55, -0.06), (x, 0.7, -0.16)], 0.025, 'SteelGrayDark', 6, 0.1)
    p.cano([(x - 0.16, 0.86, -0.18), (x - 0.15, 0.7, -0.17), (x + 0.15, 0.7, -0.17), (x + 0.16, 0.86, -0.18)], 0.018, 'ClothBlack', 6, 0.04)


@cid('aero_painel_cabine', 3.24, 1.00, 1.28, 'painel de comando do avião com manches; pilotos em -z', centra='', luz=(0, 1.2, -0.7), brilho=('TorchGlow', 4.0, 0.9), solido=[(-1.65, 0, -0.05, 1.65, 1.2, 0.5)])
def painelCabine(p, rng, i):
    p.prisma([(0.5, 0), (0.5, 1.2), (0.3, 1.28), (-0.12, 1.24), (-0.06, 0.62), (0.06, 0.58), (0.1, 0)], 'x', -1.62, 1.62, 'SteelGrayDark', encolhe=0.02)
    with p.frame(0, 0.92, -0.09, 180, 5):
        for q in range(12):
            for t in range(2):
                x, y = -1.45 + q * 0.264, -0.14 + t * 0.26
                r = 0.1 if q not in (5, 6) else 0.07
                p.torno([(r, 0), (r, 0.018), (r * 0.88, 0.02)], 'ClothBlack', 12, (x, y, 0), 'z')
                p.disco((x, y, 0.0215), r * 0.84, 'CharLens', 12)
                a = rng.uniform(0, math.tau)
                p.barra((x, y, 0.025), (x + math.cos(a) * r * 0.7, y + math.sin(a) * r * 0.7, 0.025), 0.01, 0.004, 'TorchGlow' if (q + t) % 3 else 'LightBladeGreen', em='g')
    p.bloco(-0.22, 0, -0.5, 0.22, 0.7, 0.1, 'SteelGrayDark', 0.02)
    for q in range(4): p.barra((-0.13 + q * 0.085, 0.7, -0.25), (-0.13 + q * 0.085, 0.86, -0.2 + 0.03 * q), 0.03, 0.02, ('EyeWhite', 'ClothBlack', 'ClothRed', 'EyeWhite')[q])
    for x in (-0.95, 0.95): manche(p, x)


@cid('aero_poltrona_piloto', 0.64, 0.74, 1.22, 'poltrona de piloto; frente em +z', familia='assento')
def poltronaPiloto(p, rng, i):
    p.bloco(-0.12, 0, -0.16, 0.12, 0.3, 0.16, 'SteelGrayDark')
    p.bloco(-0.26, 0.3, -0.25, 0.26, 0.46, 0.32, 'ClothBrown', 0.04)
    with p.frame(0, 0.44, -0.25, 0, -8):
        p.bloco(-0.25, 0, -0.08, 0.25, 0.56, 0.06, 'ClothBrown', 0.04)
        p.bloco(-0.15, 0.58, -0.06, 0.15, 0.78, 0.05, 'ClothBrown', 0.03)
        for s in (-1, 1): p.bloco(s * 0.13 - 0.02, 0.05, 0.06, s * 0.13 + 0.02, 0.56, 0.068, 'ClothKhaki')
    for s in (-1, 1): p.bloco(s * 0.29 - 0.03, 0.62, -0.22, s * 0.29 + 0.03, 0.67, 0.14, 'ClothBlack')


def motorRadial(p, x=0, y=0, z=0, cor='SteelGrayDark', em='k', raio=0.55):
    with p.frame(x, y, z):
        p.torno([(raio * 0.42, -0.5), (raio * 0.5, -0.45), (raio * 0.5, 0.3), (raio * 0.3, 0.5)], cor, 14, (0, 0, 0), 'z', em=em)
        for q in range(9):
            a = math.tau * q / 9
            c, s = math.cos(a), math.sin(a)
            p.cano([(c * raio * 0.45, s * raio * 0.45, 0), (c * raio * 0.95, s * raio * 0.95, 0)], raio * 0.17, 'SteelGrayLight', 7, em=em)
            for t in (0.6, 0.72, 0.84): p.cano([(c * raio * t, s * raio * t, 0), (c * raio * (t + 0.03), s * raio * (t + 0.03), 0)], raio * 0.215, 'SteelGrayDark', 7, em=em)
            p.cano([(c * raio * 0.9, s * raio * 0.9, -0.1), (c * raio * 0.6, s * raio * 0.6, -0.42)], 0.03, 'CopperWorn', 5, em=em)
        p.torno([(0.07, 0.45), (0.07, 0.72)], 'SteelGrayLight', 8, (0, 0, 0), 'z', em=em)


@cid('aero_motor', 1.43, 1.59, 1.91, 'motor de avião no cavalete com rodas', fora=True)
def motorPeca(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 0.66 - 0.05, 0.12, -0.75, s * 0.66 + 0.05, 0.24, 0.75, 'MechaYellow')
        p.barra((s * 0.66, 0.2, -0.6), (s * 0.3, 1.2, -0.42), 0.08, 0.08, 'MechaYellow')
        p.barra((s * 0.66, 0.2, 0.5), (s * 0.3, 1.2, -0.38), 0.08, 0.08, 'MechaYellow')
        for z in (-0.65, 0.65): p.torno([(0.1, -0.03), (0.1, 0.03)], 'Rubber', 10, (s * 0.66, 0.1, z), 'x')
    for z in (-0.65, 0.65): p.bloco(-0.66, 0.14, z - 0.04, 0.66, 0.22, z + 0.04, 'MechaYellow')
    p.bloco(-0.34, 1.12, -0.5, 0.34, 1.28, -0.36, 'MechaYellow')
    motorRadial(p, 0, 1.25, 0.12, raio=0.68)


def helice(p, x, y, z, r, pas=4, cor='SteelGrayDark', giro=0.3, em='k', bico=laranja):
    with p.frame(x, y, z):
        p.torno([(0.17, -0.08), (0.17, 0.1), (0.12, 0.3), (0.02, 0.42)], bico, 12, (0, 0, 0), 'z', em=em)
        for q in range(pas):
            a = giro + math.tau * q / pas
            u, v = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
            n = Vector((0, 0, 1))
            seg = lambda t, w, inc: [tuple(u * t + v * w * s * math.cos(inc) + n * (w * s * math.sin(inc) + e)) for s, e in ((-1, 0), (0, 0.03), (1, 0), (0, -0.02))]
            p.aneis([seg(0.12, 0.05, 0.9), seg(r * 0.35, 0.12, 0.6), seg(r * 0.75, 0.12, 0.4), seg(r * 0.93, 0.09, 0.3)], cor, em=em)
            p.aneis([seg(r * 0.93, 0.09, 0.3), seg(r, 0.05, 0.3)], 'Hazard', em=em)


@cid('aero_helices', 2.50, 0.89, 1.31, 'hélices no cavalete da oficina', fora=False)
def helices(p, rng, i):
    for x in (-1.1, 1.1):
        for s in (-1, 1): p.barra((x, 0, s * 0.3), (x, 1.0, 0), 0.06, 0.06, 'PlankDark')
    p.bloco(-1.25, 0.96, -0.05, 1.25, 1.06, 0.05, 'PlankDark')
    for q, x in enumerate((-0.6, 0.55)):
        with p.frame(x, 0.68, 0.14, 0, 0, 0): helice(p, 0, 0, 0, 0.62, 3, 'SteelGrayLight', 0.5 + q, bico='SteelGrayDark')


@cid('aero_tanque', 7.40, 2.90, 3.59, 'tanque deitado de querosene nos berços de concreto, comprido em x', fora=True, variantes=2, solido=[(-3.6, 0.5, -1.35, 3.6, 3.4, 1.35)], centra='')
def tanqueGrande(p, rng, i):
    p.torno([(0.5, -3.7), (1.1, -3.58), (1.4, -3.3), (1.4, 3.3), (1.1, 3.58), (0.5, 3.7)], 'PlasterWhite', 20, (0, 1.95, 0), 'x')
    for x in (-2.2, 2.2): p.prisma([(-1.3, 0), (1.3, 0), (1.3, 1.2), (0.95, 0.9), (0.4, 0.62), (-0.4, 0.62), (-0.95, 0.9), (-1.3, 1.2)], 'x', x - 0.22, x + 0.22, 'Concrete')
    for x in (-1.2, 1.2): p.torno([(1.415, -0.09), (1.415, 0.09)], (laranja, teal)[i], 20, (x, 1.95, 0), 'x')
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180): p.texto(('QUEROSENE', 'GASOLINA')[i], (0, 1.95, 1.425), 0.32, 'ClothNavy', largura=1.9)
    p.torno([(0.3, 0), (0.3, 0.18), (0.34, 0.2), (0.34, 0.26)], 'SteelGrayDark', 12, (0, 3.33, 0))
    p.cano([(2.9, 0.9, 0.6), (2.9, 0.35, 0.9), (2.9, 0.35, 1.45)], 0.07, 'SteelGrayDark', 8, 0.15)


@cid('aero_bomba', 0.90, 0.64, 1.72, 'bomba de combustível de pista com mangueira enrolada', fora=True, frente=0.0)
def bombaPista(p, rng, i):
    p.bloco(-0.45, 0, -0.32, 0.45, 0.12, 0.32, 'Concrete')
    p.bloco(-0.4, 0.12, -0.26, 0.4, 1.45, 0.24, laranja, 0.04)
    p.bloco(-0.42, 1.45, -0.28, 0.42, 1.72, 0.26, 'PlasterWhite', 0.03)
    p.texto('AVIAÇÃO', (0, 1.58, 0.264), 0.12, 'ClothNavy', largura=0.7)
    p.torno([(0.13, 0), (0.13, 0.03)], 'EyeWhite', 16, (-0.18, 1.2, 0.235), 'z')
    p.barra((-0.18, 1.2, 0.268), (-0.12, 1.28, 0.268), 0.012, 0.006, 'ClothRed')
    for r in (0.2, 0.24, 0.28): p.cano([(0.12 + math.cos(math.tau * q / 14) * r, 0.62 + math.sin(math.tau * q / 14) * r, 0.27) for q in range(14)], 0.022, 'Rubber', 5, fechado=True)
    p.torno([(0.09, 0), (0.09, 0.08)], 'SteelGrayDark', 10, (0.12, 0.62, 0.23), 'z')


def cabineCaminhao(p, z0, z1, cor, w=1.18, alto=2.45, vidro='CharLens'):
    p.prisma([(z0, 0.55), (z0, alto), (z1 - 0.45, alto), (z1 - 0.12, 1.55), (z1, 1.45), (z1, 0.55)], 'x', -w, w, cor, encolhe=0.05)
    p.barra((0, alto - 0.12, z1 - 0.4), (0, 1.62, z1 - 0.12), w * 1.8, 0.03, vidro)
    for s in (-1, 1):
        a, c = sorted((s * w, s * (w + 0.012)))
        p.prisma([(z0 + 0.25, 1.5), (z0 + 0.25, alto - 0.18), (z1 - 0.62, alto - 0.18), (z1 - 0.34, 1.5)], 'x', a, c, vidro)
        p.bloco(s * 0.8 - 0.14, 0.85, z1, s * 0.8 + 0.14, 1.08, z1 + 0.03, 'Flash')
        p.bloco(min(s * w, s * (w + 0.2)), 1.5, z1 - 0.5, max(s * w, s * (w + 0.2)), 1.85, z1 - 0.44, 'SteelGrayDark')
    p.bloco(-0.55, 0.8, z1, 0.55, 1.15, z1 + 0.025, 'SteelGrayDark')
    p.bloco(-w - 0.02, 0.45, z1 - 0.1, w + 0.02, 0.68, z1 + 0.12, 'SteelGrayLight', 0.02)


@cid('aero_bombeiro', 2.76, 7.34, 3.17, 'caminhão de bombeiros de pista com canhão de água; frente em +z', fora=True, solido=[(-1.2, 0, -3.6, 1.2, 2.6, 3.6)])
def bombeiro(p, rng, i):
    p.bloco(-0.9, 0.5, -3.5, 0.9, 0.72, 3.3, 'MetalDark')
    cabineCaminhao(p, 1.7, 3.55, 'ClothRed')
    p.bloco(-1.18, 0.7, -3.55, 1.18, 2.35, 1.6, 'ClothRed', 0.05)
    p.bloco(-1.2, 1.28, -3.56, 1.2, 1.44, 1.61, 'EyeWhite')
    for s in (-1, 1):
        a, c = sorted((s * 1.18, s * 1.205))
        for q in range(3):
            p.bloco(a, 1.5, -3.35 + q * 1.62, c, 2.25, -1.9 + q * 1.62, 'SteelGrayLight')
            for t in range(4): p.bloco(*sorted((s * 1.2, s * 1.215))[:1], 1.55 + t * 0.18, -3.33 + q * 1.62, sorted((s * 1.2, s * 1.215))[1], 1.57 + t * 0.18, -1.92 + q * 1.62, 'SteelGrayDark')
        for z in (-2.5, -1.2, 2.55): pneu(p, s * 1.03, 0.56, z, 0.56, 0.36, 'ClothRed')
        with p.frame(0, 0, 0, 90 * s): p.texto('BOMBEIROS', (0.9 * s, 1.0, 1.19), 0.3, 'EyeWhite', largura=2.2)
        for x in (0.62,): p.barra((s * x, 2.5, -3.4), (s * x, 2.5, 0.9), 0.06, 0.08, inox)
    for q in range(12): p.barra((-0.62, 2.5, -3.2 + q * 0.36), (0.62, 2.5, -3.2 + q * 0.36), 0.04, 0.04, inox)
    p.torno([(0.28, 2.45), (0.28, 2.6), (0.18, 2.7)], 'SteelGrayDark', 12, (0, 0, 2.2))
    p.cano([(0, 2.68, 2.2), (0, 2.95, 2.25), (0, 3.1, 3.1)], (0.1, 0.1, 0.07), 'SteelGrayLight', 8, 0.1)
    for s in (-1, 1): p.bloco(s * 0.75 - 0.22, 2.43, 2.55, s * 0.75 + 0.22, 2.62, 2.8, 'LightBladeRed', em='g')
    p.bloco(-0.4, 0.8, -3.6, 0.4, 1.2, -3.55, 'SteelGrayLight')


@cid('aero_tanqueiro', 2.64, 6.54, 2.66, 'caminhão-tanque que abastece os aviões; frente em +z', fora=True, solido=[(-1.2, 0, -3.2, 1.2, 2.6, 3.2)])
def tanqueiro(p, rng, i):
    p.bloco(-0.8, 0.5, -3.1, 0.8, 0.72, 2.9, 'MetalDark')
    cabineCaminhao(p, 1.55, 3.15, teal, 1.12, 2.35)
    p.aneis([[(math.cos(math.tau * (q + 0.5) / 16) * 1.15 * e, 1.6 + math.sin(math.tau * (q + 0.5) / 16) * 0.86 * e, z) for q in range(16)] for z, e in ((-3.15, 0.86), (-3.05, 1), (1.3, 1), (1.4, 0.86))], 'PlasterWhite', liso=True)
    for z in (-2.0, -0.4): p.aneis([[(math.cos(math.tau * (q + 0.5) / 16) * 1.165, 1.6 + math.sin(math.tau * (q + 0.5) / 16) * 0.875, z + e) for q in range(16)] for e in (-0.06, 0.06)], laranja)
    for s in (-1, 1):
        for z in (-2.3, -1.2, 2.3): pneu(p, s * 0.95, 0.5, z, 0.5, 0.32)
        with p.frame(0, 0, 0, 90 * s): p.texto('INFLAMÁVEL', (1.2 * s, 1.62, 1.162), 0.26, 'ClothRed', largura=1.35)
    p.bloco(-0.4, 2.42, -2.6, 0.4, 2.52, 0.9, 'SteelGrayDark')
    p.torno([(0.2, 0), (0.2, 0.14)], 'SteelGrayDark', 10, (0, 2.52, -0.8))


@cid('aero_biruta', 0.86, 6.32, 5.47, 'biruta listrada no mastro; vento para +z', fora=True, centra='', solido=[(-0.12, 0, -0.12, 0.12, 5.2, 0.12)], pegada=(-0.5, 0, -0.5, 0.5, 5.3, 0.5))
def biruta(p, rng, i):
    p.torno([(0.45, 0), (0.4, 0.22), (0.09, 0.26), (0.06, 5.3)], 'PlasterWhite', 10)
    p.torno([(0.09, 1.6), (0.09, 2.4)], 'ClothRed', 10)
    p.anel((0, 5.05, 0.28), 0.38, 0.43, 'SteelGrayDark', 14)
    for a in (0, 90, 180, 270): p.barra((0, 5.05, 0.02), (math.cos(math.radians(a)) * 0.4, 5.05 + math.sin(math.radians(a)) * 0.4, 0.28), 0.02, 0.02, 'SteelGrayDark')
    for q in range(6):
        cor = 'ClothOrange' if q % 2 == 0 else 'PlasterWhite'
        rs = lambda t: 0.4 - 0.036 * t
        linhas = [[(math.cos(math.tau * s / 12) * rs(t), 5.05 - 0.014 * t * t + math.sin(math.tau * s / 12) * rs(t), 0.28 + t * 0.48) for s in range(12)] for t in (q, q + 1)]
        p.aneis(linhas, cor, (False, False), True)
        p.aneis([[(x, y, z) for x, y, z in l] for l in linhas], cor, (False, False), True, avesso=True)


@cid('aero_placa_taxi', 1.70, 0.27, 0.95, 'placa de pista acesa', fora=True, solido=None, variantes=4)
def placaTaxi(p, rng, i):
    for x in (-0.6, 0.6): p.bloco(x - 0.04, 0, -0.04, x + 0.04, 0.3, 0.04, 'SteelGrayDark')
    p.bloco(-0.85, 0.3, -0.13, 0.85, 0.95, 0.13, 'Hazard' if i < 2 else 'ClothBlack', 0.02)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180): p.texto(('A >', 'B >', '09-27', 'PÁTIO')[i], (0, 0.63, 0.134), 0.36, 'ClothBlack' if i < 2 else 'Hazard', em='k' if i < 2 else 'g', largura=1.45)


@cid('aero_localizador', 9.30, 1.10, 2.30, 'fileira de antenas de pouso no fim da pista', fora=True, solido=[(-4.4, 0, -0.1, 4.4, 1.6, 0.1)])
def localizador(p, rng, i):
    for q in range(7):
        x = -4.2 + q * 1.4
        p.bloco(x - 0.2, 0, -0.2, x + 0.2, 0.15, 0.2, 'Concrete')
        p.cano([(x, 0.1, 0), (x, 2.3, 0)], 0.045, laranja if q % 2 else 'PlasterWhite', 6)
        p.barra((x, 2.2, -0.55), (x, 2.2, 0.55), 0.05, 0.05, 'SteelGrayLight')
        for t in range(4): p.barra((x - 0.45 + t * 0.05, 2.25, -0.45 + t * 0.3), (x + 0.45 - t * 0.05, 2.25, -0.45 + t * 0.3), 0.025, 0.025, 'SteelGrayLight')
    p.bloco(-4.3, 1.3, -0.04, 4.3, 1.38, 0.04, 'SteelGrayDark')


@cid('aero_cerca', 3.12, 0.10, 2.50, 'cerca de aeroporto, módulo de 3 m em x; repetir a cada 3,06', fora=True, centra='', solido=[(-1.53, 0, -0.05, 1.53, 2.3, 0.05)], pegada=(-1.5, 0, -0.05, 1.5, 2.4, 0.05))
def cerca(p, rng, i):
    p.bloco(-1.56, 0, -0.05, -1.46, 2.5, 0.05, 'SteelGrayLight')
    for y in (0.12, 2.2): p.bloco(-1.46, y, -0.02, 1.5, y + 0.045, 0.02, 'SteelGrayLight')
    for q in range(7):
        x = -1.46 + q * 0.424
        for s in (-1, 1):
            a, c = (x, x + 0.424) if s > 0 else (x + 0.424, x)
            for y0, y1 in ((0.14, 1.17), (1.17, 2.2)): p.barra((a, y0, 0), (c, y1, 0), 0.018, 0.012, 'SteelGrayDark')
            a, c = c, a
    for y in (2.34, 2.46): p.barra((-1.5, y, 0), (1.54, y, 0), 0.014, 0.014, 'SteelGrayDark')


@cid('aero_calcos', 0.86, 0.47, 0.18, 'calços de roda amarelos com corda', fora=True, solido=None)
def calcos(p, rng, i):
    for x in (-0.3, 0.3): p.prisma([(-0.22, 0), (0.22, 0), (0.0, 0.18)], 'x', x - 0.13, x + 0.13, 'Hazard')
    p.cano([(-0.3, 0.03, 0.2), (0, 0.02, 0.24), (0.3, 0.03, 0.2)], 0.014, 'Rope', 5, 0.1)


@cid('aero_farda_bombeiro', 2.41, 0.52, 2.00, 'cabideiro com casacos e capacetes de bombeiro', frente=0.6)
def fardaBombeiro(p, rng, i):
    p.bloco(-1.2, 0, -0.26, 1.2, 0.08, 0.26, 'SteelGrayDark')
    for x in (-1.18, -0.4, 0.4, 1.18): p.bloco(x - 0.025, 0.08, -0.26, x + 0.025, 2.0, 0.24, 'ClothRed')
    p.bloco(-1.2, 1.7, -0.26, 1.2, 1.75, 0.24, 'ClothRed')
    for q in range(3):
        x = -0.79 + q * 0.79
        p.torno([(0.17, 1.76), (0.2, 1.78), (0.14, 1.8), (0.13, 1.88), (0.07, 1.96)], ('Hazard', 'ClothRed', 'Hazard')[q], 12, (x, 0, 0))
        p.aneis([[(x + sx * w, y, sz * d) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w, d in ((0.62, 0.25, 0.1), (1.2, 0.22, 0.09), (1.5, 0.2, 0.07), (1.6, 0.08, 0.04))], 'ClothKhaki')
        for y in (0.74, 1.12): p.bloco(x - 0.255, y, -0.108, x + 0.255, y + 0.06, 0.108, 'Hazard')
        for s in (-1, 1): p.bloco(x + s * 0.1 - 0.06, 0.08, -0.1, x + s * 0.1 + 0.06, 0.4, 0.14, 'ClothBlack', 0.02)


@cid('aero_mangueira', 0.76, 0.75, 0.35, 'mangueira de incêndio enrolada no chão', variantes=2, solido=None)
def mangueiraRolo(p, rng, i):
    for q in range(3): p.cano([(math.cos(math.tau * s / 14) * (0.34 - q * 0.07), 0.045 + q * 0.02, math.sin(math.tau * s / 14) * (0.34 - q * 0.07)) for s in range(14)], 0.045, ('ClothRed', 'PlasterCream')[i], 6, fechado=True)
    p.torno([(0.04, 0), (0.05, 0.12), (0.03, 0.3)], 'Brass', 8, (0.05, 0.05, 0.05))


@cid('aero_globo', 0.84, 0.80, 1.48, 'globo terrestre grande de saguão', frente=0.0)
def globo(p, rng, i):
    p.torno([(0.32, 0), (0.3, 0.06), (0.06, 0.12), (0.05, 0.55), (0.12, 0.6)], 'WoodDark', 14)
    with p.frame(0, 1.05, 0, 30, 23):
        p.bola((0, 0, 0), 0.4, 'PlasterSky', 2)
        for a, e, r in ((10, 20, 0.2), (60, -15, 0.16), (130, 30, 0.24), (200, -20, 0.15), (260, 10, 0.22), (320, -35, 0.13)):
            d = Vector((math.cos(math.radians(e)) * math.sin(math.radians(a)), math.sin(math.radians(e)), math.cos(math.radians(e)) * math.cos(math.radians(a))))
            p.bola(tuple(d * 0.27), (r * 0.9, r * 0.8, r * 0.9), ('PaintGreen', 'PlasterOchre')[a % 20 == 0], 1)
        p.cano([(math.sin(math.tau * s / 20) * 0.44, math.cos(math.tau * s / 20) * 0.44, 0) for s in range(20)], 0.016, 'Brass', 5, fechado=True)


@cid('aero_maquete', 2.20, 1.20, 1.45, 'maquete do aeroporto na redoma', frente=0.6)
def maquete(p, rng, i):
    p.bloco(-1.05, 0, -0.55, 1.05, 0.75, 0.55, 'WoodDark', 0.02)
    p.bloco(-1.1, 0.75, -0.6, 1.1, 0.82, 0.6, 'WoodLight', 0.01)
    p.bloco(-1.0, 0.82, -0.5, 1.0, 0.83, 0.5, 'PaintGreen')
    p.bloco(-0.95, 0.83, 0.2, 0.95, 0.838, 0.34, 'ClothBlack')
    p.bloco(-0.7, 0.83, -0.18, 0.7, 0.836, 0.2, 'Concrete')
    for q in range(3):
        n = 6
        p.aneis([[(-0.21 + q * 0.21 + math.cos(math.pi * s / n) * 0.1, 0.83 + math.sin(math.pi * s / n) * 0.1, z) for s in range(n + 1)] for z in (-0.42, -0.2)], 'PlasterWhite')
    p.torno([(0.03, 0.83), (0.03, 1.08), (0.055, 1.1), (0.055, 1.15)], 'PlasterWhite', 10, (0.45, 0, -0.3))
    p.bloco(-0.66, 0.83, -0.42, -0.42, 0.95, -0.2, 'SteelGrayLight')
    for x0, z0, x1, z1 in ((-1.08, -0.58, 1.08, -0.57), (-1.08, 0.57, 1.08, 0.58), (-1.08, -0.58, -1.07, 0.58), (1.07, -0.58, 1.08, 0.58)): p.bloco(x0, 0.82, z0, x1, 1.45, z1, 'Glass', em='v')


@cid('aero_cinzeiro', 0.31, 0.31, 0.70, 'cinzeiro de pé de saguão', solido=None)
def cinzeiro(p, rng, i): p.torno([(0.14, 0), (0.14, 0.03), (0.03, 0.05), (0.03, 0.56), (0.15, 0.62), (0.16, 0.7), (0.12, 0.66)], 'Brass', 12)


@cid('aero_pendente', 1.50, 1.50, 4.22, 'pendente de disco dos anos 60 para sala alta', onde='teto', solido=None, centra='', luz=(0, -4.4, 0), brilho=('TorchGlow', 16.0, 3.0))
def pendente(p, rng, i):
    p.cano([(0, 0, 0), (0, -3.6, 0)], 0.018, 'SteelGrayDark', 5)
    for y, r in ((-3.62, 0.3), (-3.85, 0.72), (-4.05, 0.5)): p.torno([(r * 0.3, y + 0.08), (r, y), (r * 0.98, y - 0.02), (r * 0.3, y + 0.05)], ('PlasterWhite', laranja, 'PlasterWhite')[(-3.62, -3.85, -4.05).index(y)], 20)
    p.bola((0, -4.06, 0), 0.15, 'TorchGlow', 1, em='g')


@cid('aero_aviso', 1.80, 0.11, 0.42, 'placa pendurada de sinalização', onde='teto', solido=None, centra='', variantes=8)
def aviso(p, rng, i):
    texto = ('EMBARQUE', 'DESEMBARQUE', 'ALFÂNDEGA', 'LANCHONETE', 'TERRAÇO', 'PORTÃO 1', 'PORTÃO 2', 'SANITÁRIOS')[i]
    for x in (-0.7, 0.7): p.cano([(x, 0, 0), (x, -0.08, 0)], 0.012, 'SteelGrayDark', 5)
    p.bloco(-0.9, -0.42, -0.05, 0.9, -0.08, 0.05, 'ClothNavy' if i not in (3, 4) else teal, 0.01)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180): p.texto(texto, (0, -0.25, 0.054), 0.18, 'EyeWhite', em='g', largura=1.65)


grupos = {
    'aero_saguao': ['aero_checkin', 'aero_esteira', 'aero_esteira_curva', 'aero_carrossel', 'aero_longarina', 'aero_portico', 'aero_raiox', 'aero_carrinho', 'aero_malas', 'aero_globo', 'aero_maquete', 'aero_cinzeiro', 'aero_telescopio'],
    'aero_alto': ['aero_painel_voos', 'aero_pendente', 'aero_aviso'],
    'aero_bordo': ['aero_poltronas', 'aero_galley', 'aero_carrinho_servico', 'aero_painel_cabine', 'aero_poltrona_piloto', 'aero_console', 'aero_farda_bombeiro', 'aero_mangueira', 'aero_helices', 'aero_motor'],
    'aero_patio': ['aero_bombeiro', 'aero_tanqueiro', 'aero_tanque', 'aero_bomba', 'aero_biruta', 'aero_trator_malas', 'aero_carreta_malas', 'aero_placa_taxi', 'aero_localizador', 'aero_calcos', 'aero_cerca']}

if __name__ == '__main__': trabalha(__file__, grupos)
