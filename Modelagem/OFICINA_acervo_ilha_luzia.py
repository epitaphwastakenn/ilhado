from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_ferragem import refaz, paraf, quatro

ouro, velho, cal = 'Gold', 'AgedGold', 'PlasterWhite'


def imagem(p, x, y, z, h, manto='ClothBlue', veste='PlasterWhite', aura=True, pele='Skin', detalhe=True):
    s = h / 1.0
    with p.frame(x, y, z, 0, 0, 0, s):
        p.torno([(0.2, 0), (0.21, 0.03), (0.17, 0.06), (0.17, 0.1)], velho, 10)
        p.torno([(0.17, 0.1), (0.15, 0.3), (0.115, 0.52), (0.13, 0.66), (0.12, 0.74), (0.05, 0.79)], veste, 10)
        p.aneis([[(math.cos(math.radians(a)) * r, yy, -math.sin(math.radians(a)) * r * 0.9 - 0.01) for a in range(-20, 201, 20)] + [(math.cos(math.radians(a)) * r * 0.86, yy, -math.sin(math.radians(a)) * r * 0.76 - 0.01) for a in range(200, -21, -20)] for r, yy in ((0.2, 0.11), (0.18, 0.35), (0.16, 0.6), (0.15, 0.74), (0.09, 0.8))], manto, (True, True))
        p.torno([(0.035, 0.77), (0.045, 0.8), (0.066, 0.85), (0.062, 0.91), (0.02, 0.95)], pele, 10)
        p.torno([(0.074, 0.82), (0.076, 0.89), (0.052, 0.955), (0.01, 0.97)], manto, 10, (0, 0, -0.036))
        for q in (-1, 1): p.cano([(q * 0.13, 0.68, 0.02), (q * 0.15, 0.55, 0.08), (q * 0.05, 0.56, 0.16)], [0.036, 0.032, 0.022], veste, 6)
        p.torno([(0.02, 0), (0.075, 0.012), (0.075, 0.022)], ouro, 10, (0, 0.575, 0.17))
        if detalhe: p.torno([(0.165, -0.006), (0.192, 0.0), (0.185, 0.02), (0.16, 0.026)], ouro, 10, (0, 0.108, 0), tampas=(False, False))
        if aura:
            for q in range(9):
                a = math.radians(-20 + 220 * q / 8)
                p.barra((math.cos(a) * 0.09, 0.88 + math.sin(a) * 0.09, -0.06), (math.cos(a) * 0.15, 0.88 + math.sin(a) * 0.15, -0.06), 0.014, 0.012, ouro)


def torcida(p, x, y0, y1, z, r, cor=ouro, folha=velho, n=10):
    p.bloco(x - r * 1.5, y0, z - r * 1.5, x + r * 1.5, y0 + 0.16, z + r * 1.5, folha, 0.012)
    linhas, voltas = [], 3.2
    passos = 20
    for q in range(passos + 1):
        t = q / passos
        a = math.tau * voltas * t
        linhas.append([(x + math.cos(a) * r * 0.34 + math.cos(math.tau * k / 8) * r, y0 + 0.16 + (y1 - y0 - 0.42) * t, z + math.sin(a) * r * 0.34 + math.sin(math.tau * k / 8) * r) for k in range(8)])
    p.aneis(linhas, cor, liso=True)
    p.torno([(r * 0.9, y1 - 0.27), (r * 1.6, y1 - 0.1), (r * 1.7, y1)], folha, 8, (x, 0, z))


@cid('lz_retabulo', 5.00, 1.50, 6.26, 'altar-mor dourado com colunas torcidas e a santa no nicho; encoste o fundo', luz=(0, 3.0, 1.0), brilho=('TorchGlow', 10.0, 2.2), frente=1.2, solido=[(-2.45, 0, -0.75, 2.45, 6.2, 0.0), (-1.3, 0, 0.0, 1.3, 1.05, 0.75)])
def retabulo(p, rng, i):
    p.bloco(-2.45, 0, -0.75, 2.45, 1.1, -0.05, cal, 0.02)
    p.bloco(-2.5, 1.1, -0.75, 2.5, 1.22, 0.0, ouro, 0.02)
    p.bloco(-2.3, 1.2, -0.735, 2.3, 4.5, -0.6, 'PlasterCream')
    for s in (-1, 1):
        for u in (2.1, 1.28): torcida(p, s * u, 1.22, 4.3, -0.3, 0.14)
        p.bloco(s * 1.69 - 0.22, 1.7, -0.6, s * 1.69 + 0.22, 3.6, -0.55, 'TimberRed', 0.01)
        p.bloco(s * 1.69 - 0.24, 1.5, -0.6, s * 1.69 + 0.24, 1.62, -0.2, ouro, 0.01)
        imagem(p, s * 1.69, 1.62, -0.38, 1.15, 'ClothBrown' if s < 0 else 'ClothGreen', 'PlasterCream', pele='Skin')
        p.torno([(0.06, 0), (0.1, 0.05), (0.03, 0.1), (0.03, 0.4), (0.07, 0.44)], velho, 8, (s * 0.95, 1.05, 0.35))
        p.torno([(0.025, 0.44), (0.025, 0.66)], 'EyeWhite', 6, (s * 0.95, 1.05, 0.35))
        p.torno([(0.02, 0.66), (0.03, 0.7), (0.004, 0.78)], 'TorchGlow', 6, (s * 0.95, 1.05, 0.35), em='g')
        for q in range(3):
            x = s * (0.42 + q * 0.82)
            p.bloco(x - 0.3, 0.2, -0.06, x + 0.3, 0.92, -0.02, 'PlasterSky', 0.0)
            p.bloco(x - 0.36, 0.14, -0.055, x + 0.36, 0.2, -0.01, ouro)
            p.bloco(x - 0.36, 0.92, -0.055, x + 0.36, 0.98, -0.01, ouro)
    p.bloco(-2.48, 4.3, -0.75, 2.48, 4.46, -0.02, velho, 0.015)
    p.bloco(-2.4, 4.46, -0.75, 2.4, 4.62, -0.08, ouro, 0.015)
    arco = lambda r, n=14: [(math.cos(math.pi * q / n) * r, 4.62 + math.sin(math.pi * q / n) * r * 0.82) for q in range(n + 1)]
    p.prisma(arco(2.0), 'z', -0.74, -0.4, ouro)
    p.prisma(arco(1.62), 'z', -0.42, -0.34, 'TimberRed')
    for q in range(11):
        a = math.pi * (q + 0.5) / 11
        p.barra((math.cos(a) * 0.5, 4.7 + math.sin(a) * 0.4, -0.3), (math.cos(a) * 1.5, 4.7 + math.sin(a) * 1.18, -0.3), 0.09, 0.04, ouro)
    p.torno([(0.42, -0.36), (0.42, -0.24), (0.3, -0.2)], cal, 14, (0, 4.95, 0), 'z')
    nicho = [(-0.85, 1.3), (-0.85, 3.4)] + [(-0.85 * math.cos(math.pi * q / 10), 3.4 + 0.8 * math.sin(math.pi * q / 10)) for q in range(1, 10)] + [(0.85, 3.4), (0.85, 1.3)]
    p.prisma(nicho, 'z', -0.61, -0.57, 'ClothNavy')
    for a, c in zip(nicho, nicho[1:]): p.barra((a[0], a[1], -0.5), (c[0], c[1], -0.5), 0.12, 0.16, ouro)
    for y0, m in ((1.22, 0.72), (1.42, 0.56), (1.62, 0.42)): p.bloco(-m, y0, -0.58, m, y0 + 0.2, -0.58 + 0.2 + m * 0.62, cal if m > 0.5 else ouro, 0.012)
    imagem(p, 0, 1.82, -0.36, 1.75, 'ClothRed', 'PlasterWhite')
    for q in range(7): p.bola((math.cos(math.radians(q * 51)) * 0.62, 2.9 + math.sin(math.radians(q * 51)) * 0.75, -0.53), 0.035, 'TorchGlow', em='g')
    p.bloco(-1.25, 0, 0.0, 1.25, 0.94, 0.72, cal, 0.02)
    p.bloco(-1.32, 0.94, -0.02, 1.32, 1.05, 0.75, 'Marble', 0.015)
    p.bloco(-0.9, 0.3, 0.72, 0.9, 1.056, 0.735, 'EyeWhite')
    p.bloco(-0.9, 0.3, 0.735, 0.9, 0.38, 0.742, ouro)
    p.bloco(-0.05, 0.46, 0.735, 0.05, 0.82, 0.745, ouro)
    p.bloco(-0.15, 0.64, 0.735, 0.15, 0.72, 0.745, ouro)


@cid('lz_altar_lateral', 1.90, 0.90, 3.40, 'altar pequeno de lado, azul ou vermelho; encoste o fundo', variantes=2, frente=0.6, luz=(0, 1.9, 0.6), brilho=('TorchGlow', 5.0, 1.0))
def altarLateral(p, rng, i):
    fundo = ('PlasterSky', 'PlasterPink')[i]
    p.bloco(-0.9, 0, -0.45, 0.9, 0.95, 0.4, cal, 0.02)
    p.bloco(-0.95, 0.95, -0.45, 0.95, 1.05, 0.45, 'Marble', 0.015)
    p.bloco(-0.7, 0.2, 0.4, 0.7, 0.8, 0.42, fundo)
    p.bloco(-0.85, 1.04, -0.44, 0.85, 2.71, -0.33, fundo)
    for s in (-1, 1): torcida(p, s * 0.74, 1.05, 2.7, -0.22, 0.075)
    p.bloco(-0.95, 2.7, -0.45, 0.95, 2.84, -0.08, ouro, 0.012)
    p.prisma([(-0.8, 2.84), (0.8, 2.84), (0.5, 3.12), (0.16, 3.2), (0, 3.4), (-0.16, 3.2), (-0.5, 3.12)], 'z', -0.44, -0.24, ouro)
    p.bloco(-0.34, 1.04, -0.36, 0.34, 1.24, 0.0, ouro, 0.01)
    imagem(p, 0, 1.24, -0.16, 1.2, ('ClothNavy', 'ClothBrown')[i], ('PlasterCream', 'PlasterWhite')[i])
    for x in (-0.6, -0.42, 0.42, 0.6):
        p.torno([(0.03, 0), (0.03, 0.2 + abs(x) * 0.2)], 'EyeWhite', 6, (x, 1.05, 0.2))
        p.torno([(0.014, 0), (0.02, 0.03), (0.003, 0.08)], 'TorchGlow', 5, (x, 1.25 + abs(x) * 0.2, 0.2), em='g')


@cid('lz_santinho', 0.25, 0.29, 0.64, 'imagem de madeira pintada de 60 cm', onde='tampo', solido=None, variantes=4)
def santinho(p, rng, i): imagem(p, 0, 0, 0, 0.62, ('ClothBlue', 'ClothRed', 'WoodLight', 'ClothGreen')[i], ('PlasterWhite', 'PlasterCream', 'WoodLight', 'PlasterPeach')[i], pele='WoodLight' if i == 2 else 'Skin', aura=i != 2)


@cid('lz_santo_grande', 0.76, 0.70, 2.13, 'imagem de 1,5 m no pedestal; a 2 ainda é madeira crua', variantes=3)
def santoGrande(p, rng, i):
    p.bloco(-0.38, 0, -0.33, 0.38, 0.12, 0.33, 'WoodDark' if i == 2 else 'CastleStoneLight', 0.015)
    p.bloco(-0.3, 0.12, -0.26, 0.3, 0.5, 0.26, 'PlankLight' if i == 2 else cal, 0.015)
    p.bloco(-0.35, 0.5, -0.3, 0.35, 0.58, 0.3, 'WoodDark' if i == 2 else ouro, 0.012)
    imagem(p, 0, 0.58, 0, 1.5, ('ClothBlue', 'ClothOrange', 'WoodLight')[i], ('PlasterCream', 'PlasterWhite', 'WoodLight')[i], pele='WoodLight' if i == 2 else 'Skin')


@cid('lz_santo_oco', 1.84, 0.90, 1.10, 'santo do pau oco: imagem aberta ao meio, cheia de moedas e pepitas', luz=(0.2, 0.7, 0.3), brilho=('Gold', 4.0, 1.2))
def santoOco(p, rng, i):
    for x in (-0.6, 0.6): p.bloco(x - 0.07, 0, -0.4, x + 0.07, 0.42, 0.4, 'WoodDark', 0.01)
    p.bloco(-0.92, 0.42, -0.45, 0.92, 0.5, 0.45, 'PlankDark', 0.012)
    casca = lambda x, r, z, y=0.5: [(x, y + r * 0.95 - math.sin(math.pi * q / 8) * r * 0.95, z + math.cos(math.pi * q / 8) * r) for q in range(9)]
    miolo = lambda x, r, z, y=0.5: [(x, y + r * 0.95 - math.sin(math.pi * q / 8) * r * 0.62, z + math.cos(math.pi * q / 8) * r * 0.74) for q in range(8, -1, -1)]
    perfil = ((-0.86, 0.2), (-0.5, 0.21), (0.0, 0.165), (0.3, 0.17), (0.44, 0.09))
    p.aneis([casca(x, r, 0.2) + miolo(x, r, 0.2) for x, r in perfil], lambda a, s: 'ClothBlue' if s < 8 else 'WoodLight')
    p.torno([(0.05, 0), (0.09, 0.06), (0.095, 0.15), (0.04, 0.22)], 'Skin', 10, (0.45, 0.62, 0.2), 'x')
    p.aneis([[(x, 0.5 + math.sin(math.pi * q / 8) * r, -0.22 + math.cos(math.pi * q / 8) * r) for q in range(9)] for x, r in ((-0.86, 0.19), (-0.5, 0.2), (0.0, 0.16), (0.3, 0.16), (0.44, 0.08))], 'ClothBlue')
    for q in range(26):
        x = rng.uniform(-0.75, 0.25)
        p.torno([(0.032, 0), (0.032, 0.012)], (ouro, 'Coin')[q % 2], 8, (x, 0.585 + rng.uniform(0, 0.05), 0.2 + rng.uniform(-0.09, 0.09)))
    for q in range(9): p.bola((rng.uniform(-0.7, 0.2), 0.62, 0.2 + rng.uniform(-0.08, 0.08)), rng.uniform(0.03, 0.05), ouro, 0)
    for q in range(12): p.torno([(0.032, 0), (0.032, 0.012)], ouro, 8, (rng.uniform(0.55, 0.85), 0.5 + 0.012 * (q % 4), rng.uniform(-0.3, 0.38)))
    p.torno([(0.06, 0), (0.07, 0.04), (0.02, 0.06), (0.02, 0.42), (0.06, 0.46)], velho, 8, (0.74, 0.5, -0.02))
    p.torno([(0.025, 0.46), (0.02, 0.6)], 'EyeWhite', 6, (0.74, 0.5, -0.02))


@cid('lz_bancada_santeiro', 2.20, 0.86, 1.59, 'bancada de santeiro com imagem em obra, goivas e potes de tinta', frente=0.8, luz=(-0.85, 1.35, 0.1), brilho=('TorchGlow', 5.0, 1.3))
def bancadaSanteiro(p, rng, i):
    for x in (-0.98, 0.98):
        for z in (-0.32, 0.32): p.bloco(x - 0.06, 0, z - 0.06, x + 0.06, 0.82, z + 0.06, 'WoodDark', 0.01)
    p.bloco(-1.1, 0.82, -0.43, 1.1, 0.91, 0.43, 'WoodLight', 0.015)
    p.bloco(-1.0, 0.24, -0.34, 1.0, 0.3, 0.34, 'PlankDark')
    p.bloco(-0.5, 0.3, -0.25, -0.1, 0.56, 0.2, 'PlankLight', 0.01)
    for q in range(3): p.cano([(0.15 + q * 0.2, 0.36 + (q % 2) * 0.1, -0.28), (0.18 + q * 0.2, 0.36 + (q % 2) * 0.1, 0.28)], 0.075, 'WoodLight', 7)
    p.bloco(-1.05, 0.91, -0.43, 1.05, 1.5, -0.4, 'PlankDark')
    for q in range(9): p.cano([(-0.3 + q * 0.13, 1.42, -0.38), (-0.3 + q * 0.13, 1.28, -0.375)], 0.013, ('ClothRed', 'WoodDark')[q % 2], 5); p.cano([(-0.3 + q * 0.13, 1.28, -0.38), (-0.3 + q * 0.13, 1.14, -0.38)], 0.007, 'MetalLight', 4)
    imagem(p, 0.05, 0.91, 0.04, 0.7, 'WoodLight', 'WoodLight', False, 'WoodLight', False)
    for q in range(6): p.torno([(0.05, 0), (0.055, 0.1), (0.05, 0.11)], ('ClothBlue', 'ClothRed', 'ClothYellow', 'PaintGreen', 'EyeWhite', ouro)[q], 8, (0.5 + (q % 3) * 0.16, 0.91, 0.1 + (q // 3) * 0.18))
    for q in range(12): p.caixa((rng.uniform(-0.5, 0.4), 0.918, rng.uniform(0.15, 0.38)), (0.07, 0.012, 0.03), 'PlankLight', rot=(rng.uniform(0, 180), 0, 0))
    p.torno([(0.09, 0), (0.09, 0.03), (0.02, 0.05), (0.02, 0.26)], velho, 8, (-0.85, 0.91, 0.05))
    p.torno([(0.05, 0.26), (0.08, 0.34), (0.06, 0.46), (0.04, 0.5)], 'TorchGlow', 8, (-0.85, 0.91, 0.05), em='g')


@cid('lz_cruzeiro', 3.00, 3.00, 6.39, 'cruzeiro de pedra em três degraus', fora=True, solido=[(-1.5, 0, -1.5, 1.5, 0.22, 1.5), (-1.15, 0, -1.15, 1.15, 0.44, 1.15), (-0.8, 0, -0.8, 0.8, 0.66, 0.8), (-0.45, 0, -0.45, 0.45, 1.9, 0.45), (-0.2, 1.9, -0.2, 0.2, 6.3, 0.2)])
def cruzeiro(p, rng, i):
    for r, y0 in ((1.5, 0), (1.15, 0.22), (0.8, 0.44)):
        p.bloco(-r, y0, -r, r, y0 + 0.15, r, 'CastleStone', 0.0)
        p.bloco(-r, y0 + 0.15, -r, r, y0 + 0.22, r, 'CastleStoneLight', 0.015)
    p.bloco(-0.5, 0.66, -0.5, 0.5, 0.86, 0.5, 'CastleStoneLight', 0.02)
    p.bloco(-0.4, 0.86, -0.4, 0.4, 1.7, 0.4, 'CastleStone', 0.02)
    p.bloco(-0.48, 1.7, -0.48, 0.48, 1.9, 0.48, 'CastleStoneLight', 0.03)
    p.bloco(-0.17, 1.9, -0.17, 0.17, 6.2, 0.17, 'CastleStoneLight', 0.04)
    p.bloco(-1.0, 4.75, -0.15, 1.0, 5.07, 0.15, 'CastleStoneLight', 0.04)
    for x, y in ((-1.05, 4.91), (1.05, 4.91), (0, 6.22)): p.bola((x, y, 0), 0.17, 'CastleStone', 1)
    p.barra((-0.6, 4.3, 0.18), (0.6, 4.98, 0.18), 0.03, 0.03, 'WoodDark')
    for s in (-1, 1):
        pano = [[(s * (0.1 + 0.8 * t), 4.7 - 0.9 * math.sin(math.pi * t * 0.5) * (1 - t) - 0.05 - k * 0.22, 0.2 + 0.03 * math.sin(t * 9)) for k in range(3)] for t in (0, 0.25, 0.5, 0.75, 1.0)]
        p.folha(pano, 'EyeWhite', 0.012)
    p.bloco(-0.3, 1.1, 0.4, 0.3, 1.5, 0.42, 'CastleStoneDark')
    p.texto('1742', (0, 1.3, 0.425), 0.2, 'EyeWhite')


@cid('lz_forno', 2.90, 2.56, 2.90, 'forno de pão de tijolo em cúpula, com brasa; boca em +z', frente=1.0, luz=(0, 1.2, 1.35), brilho=('Fire', 7.0, 2.2))
def forno(p, rng, i):
    p.bloco(-1.4, 0, -1.2, 1.4, 0.85, 1.15, 'Brick', 0.02)
    p.bloco(-1.45, 0.85, -1.25, 1.45, 0.97, 1.28, 'CastleStoneLight', 0.015)
    p.bloco(-0.45, 0.12, 1.15, 0.45, 0.68, 1.16, 'Black')
    for q in range(4): p.cano([(-0.3 + q * 0.2, 0.2 + (q % 2) * 0.12, 0.8), (-0.3 + q * 0.2, 0.2 + (q % 2) * 0.12, 1.24)], 0.07, 'WoodDark', 6)
    p.torno([(1.25, 0.97), (1.22, 1.3), (1.02, 1.72), (0.66, 2.02), (0.2, 2.14)], 'PlasterCream', 18, (0, 0, -0.1), tampas=(False, True))
    p.torno([(1.28, 0.97), (1.27, 1.08)], 'Brick', 18, (0, 0, -0.1), tampas=(False, True))
    fora_ = [(-0.62, 0.97), (-0.62, 1.35)] + [(-0.62 * math.cos(math.pi * q / 8), 1.35 + 0.42 * math.sin(math.pi * q / 8)) for q in range(1, 8)] + [(0.62, 1.35), (0.62, 0.97)]
    p.prisma(fora_, 'z', 0.7, 1.19, 'Brick')
    boca = [(x * 0.72, 0.97 + (y - 0.97) * 0.8) for x, y in fora_]
    p.prisma(boca, 'z', 1.17, 1.2, 'Black')
    for q in range(8): p.bola((-0.32 + q * 0.09, 1.02, 1.2), 0.05, ('Fire', 'Ember')[q % 2], 0, em='g')
    p.bloco(-0.28, 1.95, -0.55, 0.28, 2.9, 0.0, 'Brick', 0.015)
    p.cano([(1.3, 0.97, 1.2), (0.95, 2.6, 1.05)], 0.02, 'WoodLight', 5)
    p.caixa((0.93, 2.68, 1.045), (0.26, 0.36, 0.03), 'PlankLight', rot=(0, 3, 12))


@cid('lz_paes', 1.80, 0.52, 1.95, 'estante de pães, broas e roscas', frente=0.7, variantes=2)
def paes(p, rng, i):
    for x in (-0.87, 0.87): p.bloco(x - 0.03, 0, -0.26, x + 0.03, 1.95, 0.26, 'WoodDark', 0.008)
    p.bloco(-0.85, 0.05, -0.26, 0.85, 1.92, -0.23, 'PlankLight')
    for k, y in enumerate((0.25, 0.68, 1.11, 1.54)):
        p.barra((0, y, -0.24), (0, y + 0.0, 0.25), 1.7, 0.035, 'WoodLight')
        p.bloco(-0.85, y + 0.01, 0.235, 0.85, y + 0.07, 0.26, 'WoodDark')
        n = 7 + (k + i) % 3
        for q in range(n):
            x = -0.76 + 1.52 * q / (n - 1)
            if (k + i) % 3 == 0: p.cano([(x, y + 0.06, -0.18), (x + 0.02, y + 0.08, 0.0), (x, y + 0.06, 0.18)], [0.03, 0.062, 0.03], 'PlasterOchre', 7)
            elif (k + i) % 3 == 1: p.torno([(0.05, 0), (0.09, 0.04), (0.07, 0.1), (0.01, 0.125)], 'WoodLight', 9, (x, y + 0.018, rng.uniform(-0.05, 0.08)))
            else: p.cano([(x + math.cos(math.tau * t / 8) * 0.065, y + 0.055, math.sin(math.tau * t / 8) * 0.1) for t in range(8)], 0.033, 'DesertSandDark', 6, fechado=True)


@cid('lz_renda', 0.84, 0.72, 1.05, 'almofada de renda de bilro no cavalete', frente=0.5)
def renda(p, rng, i):
    for x in (-0.3, 0.3):
        p.barra((x, 0, -0.34), (x, 0.62, 0.22), 0.05, 0.05, 'WoodDark')
        p.barra((x, 0, 0.34), (x, 0.62, -0.22), 0.05, 0.05, 'WoodDark')
    p.barra((-0.34, 0.34, 0), (0.34, 0.34, 0), 0.04, 0.04, 'WoodDark')
    p.torno([(0.14, -0.42), (0.22, -0.38), (0.235, 0), (0.22, 0.38), (0.14, 0.42)], 'ClothRed', 14, (0, 0.78, 0), 'x')
    p.folha([[(x, 0.78 + math.sin(math.radians(a)) * 0.245, math.cos(math.radians(a)) * 0.245) for x in (-0.13, 0, 0.13)] for a in range(110, -31, -20)], 'EyeWhite', 0.008)
    for q in range(10):
        x = -0.27 + q * 0.06
        p.cano([(x * 0.6, 0.7, 0.24), (x, 0.54 - (q % 3) * 0.03, 0.31)], 0.004, 'EyeWhite', 3)
        p.torno([(0.008, 0), (0.016, 0.03), (0.008, 0.08), (0.014, 0.1)], 'WoodLight', 6, (x, 0.44 - (q % 3) * 0.03, 0.31))


@cid('lz_pia_batismal', 0.94, 0.96, 1.16, 'pia batismal de pedra-sabão com tampa de madeira meio aberta')
def piaBatismal(p, rng, i):
    p.torno([(0.4, 0), (0.42, 0.08), (0.3, 0.12), (0.16, 0.26), (0.15, 0.55), (0.24, 0.66), (0.46, 0.8), (0.48, 0.95), (0.42, 0.96), (0.38, 0.86), (0.1, 0.8)], 'CastleStoneLight', 14, tampas=(True, True))
    p.torno([(0.385, 0.88), (0.02, 0.885)], 'WaterShallow', 14)
    p.prisma([(math.cos(math.pi * q / 8) * 0.45, math.sin(math.pi * q / 8) * 0.45) for q in range(9)], 'y', 0.965, 1.02, 'WoodDark')
    p.torno([(0.03, 1.02), (0.05, 1.08), (0.01, 1.16)], ouro, 8, (0, 0, 0.14))


@cid('lz_confessionario', 2.20, 1.02, 2.70, 'confessionário de madeira com cortina roxa', frente=0.6)
def confessionario(p, rng, i):
    p.bloco(-1.1, 0, -0.52, 1.1, 0.14, 0.5, 'WoodDark', 0.012)
    p.bloco(-1.05, 0.14, -0.52, 1.05, 2.25, -0.46, 'WoodDark')
    for x in (-1.05, -0.4, 0.34, 0.99): p.bloco(x, 0.14, -0.46, x + 0.07, 2.25, 0.42, 'WoodDark', 0.008)
    p.bloco(-1.1, 2.25, -0.52, 1.1, 2.4, 0.5, 'WoodDark', 0.015)
    p.prisma([(-0.7, 2.4), (0.7, 2.4), (0.3, 2.58), (0, 2.7), (-0.3, 2.58)], 'z', 0.3, 0.42, 'WoodLight')
    for s in (-1, 1):
        p.bloco(min(s * 0.4, s * 1.0), 0.14, 0.32, max(s * 0.4, s * 1.0), 0.95, 0.38, 'WoodLight', 0.01)
        p.bloco(s * 0.7 - 0.2, 0.3, 0.38, s * 0.7 + 0.2, 0.8, 0.395, 'WoodDark')
        for q in range(5): p.bloco(s * 0.7 - 0.22 + q * 0.1, 1.3, 0.34, s * 0.7 - 0.19 + q * 0.1, 1.95, 0.36, velho)
    p.folha([[(-0.32 + 0.66 * t, y, 0.36 + 0.035 * math.sin(t * 19)) for t in [q / 12 for q in range(13)]] for y in (2.2, 1.4, 0.75)], 'LichPurple', 0.012)
    p.bloco(-0.33, 0.14, -0.46, 0.34, 0.56, 0.1, 'WoodLight', 0.01)


@refaz('lz_lampiao', 0.40, 0.88, 1.02, 'lampião de parede em braço de ferro; base a 2,3 m', onde='parede', solido=None, luz=(0, 0.42, 0.66), brilho=('TorchGlow', 10.0, 2.0), fora=True)
def lampiao(p, rng, i):
    p.prisma([(-0.05, 0.12), (0, 0.06), (0.05, 0.12), (0.05, 0.96), (0, 1.02), (-0.05, 0.96)], 'z', 0, 0.024, 'MetalDark')
    for y in (0.16, 0.92): p.torno([(0.016, 0.02), (0.012, 0.034)], 'SteelGrayDark', 8, (0, y, 0), 'z', em='d')
    p.cano([(0, 0.84, 0.015), (0, 0.98, 0.12), (0, 1.0, 0.36), (0, 0.98, 0.6), (0, 0.93, 0.67), (0, 0.87, 0.66)], 0.018, 'MetalDark', 8, 0.08)
    p.cano([(0, 0.28, 0.02), (0, 0.38, 0.2), (0, 0.6, 0.34), (0, 0.8, 0.38), (0, 0.985, 0.42)], 0.013, 'MetalDark', 6, 0.08)
    rolo = lambda cy, cz, r, g0, sinal: [(0, cy + math.sin(math.radians(g0 + sinal * a)) * r * (1 - a / 560), cz + math.cos(math.radians(g0 + sinal * a)) * r * (1 - a / 560)) for a in range(0, 450, 50)]
    p.cano(rolo(0.853, 0.16, 0.125, 90, 1), 0.009, 'MetalDark', 5)
    p.cano(rolo(0.35, 0.09, 0.07, 160, 1), 0.008, 'MetalDark', 5)
    lanterna(p, 0, 0.16, 0.66)


def lanterna(p, x, y, z, s=1.0):
    with p.frame(x, y, z, 0, 0, 0, s):
        q4 = lambda r, h: [(a * r, h, c * r) for a, c in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        p.torno([(0.012, -0.05), (0.03, -0.035), (0.03, -0.015), (0.05, 0.0)], 'MetalDark', 8)
        p.aneis([q4(0.06, -0.004), q4(0.085, 0.01), q4(0.095, 0.03), q4(0.095, 0.045), q4(0.08, 0.05)], 'MetalDark')
        p.aneis([q4(0.078, 0.048), q4(0.133, 0.42)], 'TorchGlow', em='g')
        for a, c in zip(q4(0.088, 0.04), q4(0.146, 0.43)): p.barra(a, c, 0.018, 0.018, 'MetalDark')
        for g in (0, 90, 180, 270):
            with p.frame(0, 0, 0, g):
                p.barra((0, 0.045, 0.0835), (0, 0.42, 0.1385), 0.008, 0.006, 'MetalDark', em='d')
                p.barra((-0.115, 0.28, 0.1185), (0.115, 0.28, 0.1185), 0.006, 0.008, 'MetalDark', em='d')
        p.aneis([q4(0.14, 0.41), q4(0.178, 0.42), q4(0.18, 0.44), q4(0.125, 0.5), q4(0.075, 0.585), q4(0.05, 0.6), q4(0.05, 0.635), q4(0.072, 0.645), q4(0.04, 0.68)], 'MetalDark')
        p.torno([(0.02, 0.675), (0.026, 0.695), (0.008, 0.715)], 'MetalDark', 8)


@refaz('lz_poste', 0.60, 0.52, 3.80, 'poste de lampião em pedestal de pedra', fora=True, solido=[(-0.18, 0, -0.18, 0.18, 3.0, 0.18)], luz=(0, 3.3, 0), brilho=('TorchGlow', 13.0, 2.6))
def posteLampiao(p, rng, i):
    q4 = lambda r, h: [(a, h, c) for a, c in redondo(r * 2, r * 2, 0.02, 2)]
    p.aneis([q4(0.25, 0), q4(0.25, 0.08), q4(0.225, 0.11), q4(0.205, 0.14), q4(0.195, 0.3), q4(0.22, 0.32), q4(0.225, 0.36), q4(0.2, 0.385)], 'CastleStoneLight')
    p.torno([(0.14, 0.38), (0.15, 0.4), (0.15, 0.43), (0.11, 0.47), (0.075, 0.56), (0.07, 0.86), (0.09, 0.9), (0.09, 0.94), (0.062, 0.98), (0.052, 1.02)], 'MetalDark', 14)
    raia = lambda r, y: [(math.cos(math.tau * q / 16) * r * (1 if q % 2 else 0.86), y, math.sin(math.tau * q / 16) * r * (1 if q % 2 else 0.86)) for q in range(16)]
    p.aneis([raia(0.054, 1.01), raia(0.042, 2.56)], 'MetalDark', (False, False))
    p.torno([(0.044, 2.54), (0.07, 2.57), (0.082, 2.62), (0.06, 2.66), (0.042, 2.7), (0.036, 2.8), (0.06, 2.84), (0.066, 2.87), (0.03, 2.9)], 'MetalDark', 12)
    p.cano([(-0.27, 2.62, 0), (0.27, 2.62, 0)], 0.014, 'MetalDark', 8)
    for s in (-1, 1):
        p.bola((s * 0.275, 2.62, 0), 0.025, 'MetalDark', 0)
        p.cano([(s * 0.06, 2.42, 0), (s * 0.15, 2.46, 0), (s * 0.2, 2.62, 0)], 0.009, 'MetalDark', 5, 0.05, em='d')
    for x, y, z in quatro(0, 0.43, 0, 0.09, 0.09, 'y'): paraf(p, x, y, z, 0.016, 'SteelGrayDark', 'y')
    lanterna(p, 0, 2.95, 0, 1.14)


@cid('lz_orgao', 2.60, 1.00, 3.30, 'órgão de tubos do coro; organista em +z', frente=0.9)
def orgao(p, rng, i):
    p.bloco(-1.28, 0, -0.55, 1.28, 1.15, 0.1, 'WoodDark', 0.02)
    p.bloco(-1.3, 1.15, -0.58, 1.3, 1.25, 0.14, velho, 0.012)
    p.bloco(-0.7, 0.72, 0.1, 0.7, 0.8, 0.42, 'WoodLight', 0.01)
    for q in range(14): p.bloco(-0.62 + q * 0.09, 0.8, 0.14, -0.62 + q * 0.09 + 0.08, 0.82, 0.4, 'EyeWhite')
    for q in range(13): p.bloco(-0.55 + q * 0.09, 0.82, 0.14, -0.55 + q * 0.09 + 0.035, 0.838, 0.28, 'Black')
    for s in (-1, 1): p.bloco(s * 0.62 - 0.05, 0, 0.1, s * 0.62 + 0.05, 0.72, 0.4, 'WoodDark')
    for q in range(17):
        u = (q - 8) / 8
        h = 1.35 + 0.55 * abs(u) if abs(u) > 0.35 else 1.95 - abs(u)
        x = u * 1.16
        p.torno([(0.02, 1.25), (0.055, 1.42), (0.055, 1.25 + h - 0.15), (0.05, 1.25 + h - 0.15)], 'MetalLight' if q % 2 else 'SteelGrayLight', 7, (x, 0, -0.2))
        p.bloco(x - 0.028, 1.46, -0.15, x + 0.028, 1.54, -0.142, 'Black')
    for x in (-1.24, -0.42, 0.42, 1.24): p.bloco(x - 0.05, 1.25, -0.5, x + 0.05, 2.75, -0.08, 'WoodDark', 0.01)
    p.bloco(-1.28, 1.25, -0.55, 1.28, 3.0, -0.48, 'WoodDark')
    p.prisma([(-1.3, 2.9), (1.3, 2.9), (0.7, 3.06), (0, 3.3), (-0.7, 3.06)], 'z', -0.52, -0.08, velho)


@cid('lz_oratorio', 0.82, 0.35, 1.05, 'oratório de parede com portinhas abertas; base a 1,2 m', onde='parede', solido=None, variantes=2, luz=(0, 0.4, 0.4), brilho=('TorchGlow', 3.0, 0.7))
def oratorio(p, rng, i):
    cor = ('PaintGreen', 'ClothBlue')[i]
    p.bloco(-0.26, 0, 0, 0.26, 0.06, 0.3, cor, 0.01)
    p.bloco(-0.24, 0.06, 0, 0.24, 0.78, 0.02, 'PlasterPink' if i else 'PlasterSky')
    for x in (-0.26, 0.22): p.bloco(x, 0.06, 0, x + 0.04, 0.8, 0.24, cor)
    p.prisma([(-0.3, 0.78), (0.3, 0.78), (0.26, 0.86), (0.1, 0.92), (0, 1.05), (-0.1, 0.92), (-0.26, 0.86)], 'z', 0, 0.27, cor)
    for s in (-1, 1): p.barra((s * 0.25, 0.42, 0.24), (s * 0.4, 0.42, 0.34), 0.02, 0.68, cor)
    imagem(p, 0, 0.06, 0.12, 0.56, 'ClothBlue' if not i else 'ClothRed', 'PlasterWhite')
    p.torno([(0.02, 0.06), (0.018, 0.16)], 'EyeWhite', 6, (0.17, 0, 0.22))
    p.torno([(0.012, 0.16), (0.016, 0.18), (0.002, 0.23)], 'TorchGlow', 5, (0.17, 0, 0.22), em='g')


@cid('lz_vasos', 1.30, 0.59, 1.23, 'vasos de barro com samambaia e gerânio', fora=True, variantes=3)
def vasos(p, rng, i):
    flores = ('ClothRed', 'ClothPink', 'ClothYellow')
    for q, (x, z, r, h) in enumerate(((-0.4, -0.05, 0.22, 0.42), (0.12, 0.08, 0.16, 0.3), (0.44, -0.08, 0.18, 0.5))):
        p.torno([(r * 0.62, 0), (r * 0.95, h * 0.8), (r * 1.08, h * 0.84), (r * 1.08, h), (r * 0.9, h), (r * 0.85, h * 0.9)], ('Clay', 'RoofTile', 'TimberRed')[q], 10, (x, 0, z))
        planta(p, x, h * 0.88, z, r * 1.25, 0.5 + 0.15 * q, 8, seed=i * 7 + q, larg=0.08)
        for k in range(7 if q != i else 3):
            a = math.tau * k / 7
            p.bola((x + math.cos(a) * r * 0.8, h + 0.32 + rng.uniform(0, 0.22), z + math.sin(a) * r * 0.8), 0.045, flores[(q + i) % 3], 0)


@cid('lz_andor', 1.32, 2.60, 2.25, 'andor de procissão com flores e a imagem')
def andor(p, rng, i):
    for x in (-0.52, 0.52): p.barra((x, 0.86, -1.3), (x, 0.86, 1.3), 0.08, 0.08, 'WoodDark', 0.01)
    for x in (-0.45, 0.45):
        for z in (-0.5, 0.5): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 0.84, z + 0.05, 'WoodDark', 0.008)
    p.bloco(-0.62, 0.9, -0.7, 0.62, 1.0, 0.7, 'ClothRed', 0.015)
    p.bloco(-0.66, 0.72, -0.74, 0.66, 0.92, 0.74, ouro, 0.012)
    for q in range(26):
        a = math.tau * q / 26
        p.bola((math.cos(a) * 0.52, 1.06, math.sin(a) * 0.58), 0.09, ('ClothPink', 'EyeWhite', 'ClothYellow')[q % 3], 0)
    p.bloco(-0.24, 1.0, -0.24, 0.24, 1.16, 0.24, 'EyeWhite', 0.01)
    imagem(p, 0, 1.16, 0, 1.05, 'ClothBlue', 'PlasterWhite')


@cid('lz_sino', 1.50, 1.20, 1.73, 'sino de bronze na trave, pendurado', onde='teto', solido=None)
def sino(p, rng, i):
    p.bloco(-0.75, -0.3, -0.16, 0.75, 0, 0.16, 'WoodDark', 0.02)
    for x in (-0.18, 0.18): p.bloco(x - 0.03, -0.5, -0.05, x + 0.03, -0.2, 0.05, 'MetalDark')
    p.torno([(0.56, -1.6), (0.6, -1.56), (0.5, -1.36), (0.36, -1.0), (0.31, -0.7), (0.24, -0.54), (0.08, -0.48)], 'Brass', 18)
    p.torno([(0.55, -1.6), (0.44, -1.36), (0.3, -1.0), (0.1, -0.6)], 'WoodDark', 18, tampas=(False, True))
    p.torno([(0.515, -1.4), (0.52, -1.36)], velho, 18)
    p.cano([(0, -0.7, 0), (0.05, -1.6, 0)], 0.025, 'MetalDark', 5)
    p.bola((0.055, -1.64, 0), 0.09, 'MetalDark', 1)


@cid('lz_instrumentos', 2.00, 0.67, 1.60, 'instrumentos da banda: bumbo, tuba e cornetas na parede', frente=0.5)
def instrumentos(p, rng, i):
    p.torno([(0.4, -0.18), (0.42, -0.17), (0.42, 0.17), (0.4, 0.18)], 'ClothRed', 18, (-0.55, 0.45, 0.08), 'z')
    for z in (-0.12, 0.16): p.torno([(0.415, z - 0.021), (0.436, z - 0.02), (0.436, z + 0.02), (0.415, z + 0.021)], ouro, 18, (-0.55, 0.45, 0.08), 'z', tampas=(False, False))
    p.torno([(0.4, 0.0), (0.39, 0.016)], 'EyeWhite', 18, (-0.55, 0.45, 0.262), 'z', tampas=(False, True))
    p.bloco(-0.85, 0, -0.1, -0.25, 0.06, 0.26, 'WoodDark')
    p.cano([(0.5, 0.5, 0), (0.5, 0.18, 0), (0.78, 0.12, 0), (0.82, 0.6, 0), (0.62, 0.72, 0)], [0.1, 0.09, 0.07, 0.05, 0.03], 'Brass', 10, 0.12)
    p.torno([(0.1, 0.48), (0.13, 0.7), (0.24, 0.92), (0.33, 1.0), (0.3, 1.0), (0.1, 0.8)], 'Brass', 16, (0.5, 0, 0), tampas=(False, True))
    p.bloco(0.24, 0, -0.18, 0.92, 0.05, 0.18, 'WoodDark')
    p.bloco(-0.98, 1.12, -0.33, 0.98, 1.2, -0.27, 'WoodDark')
    for x in (-0.6, 0.0, 0.75):
        p.cano([(x - 0.26, 1.36, -0.24), (x + 0.12, 1.36, -0.24)], 0.016, 'Brass', 6)
        p.torno([(0.02, 0.12), (0.045, 0.2), (0.1, 0.27)], 'Brass', 10, (x, 1.36, -0.24), 'x')
        p.cano([(x - 0.1, 1.36, -0.24), (x - 0.1, 1.26, -0.24), (x + 0.06, 1.26, -0.24), (x + 0.06, 1.36, -0.24)], 0.013, 'Brass', 5, 0.03)
        p.bloco(x - 0.2, 1.2, -0.3, x - 0.17, 1.38, -0.22, 'WoodDark')
    p.bloco(-0.98, 0, -0.33, -0.92, 1.6, -0.27, 'WoodDark')
    p.bloco(0.92, 0, -0.33, 0.98, 1.6, -0.27, 'WoodDark')
    p.bloco(-0.98, 1.54, -0.33, 0.98, 1.6, -0.27, 'WoodDark')


grupos = {'lz_igreja': ['lz_retabulo', 'lz_altar_lateral', 'lz_pia_batismal', 'lz_confessionario', 'lz_orgao', 'lz_andor', 'lz_sino', 'lz_cruzeiro'], 'lz_vila': ['lz_santinho', 'lz_santo_grande', 'lz_santo_oco', 'lz_bancada_santeiro', 'lz_forno', 'lz_paes', 'lz_renda', 'lz_instrumentos', 'lz_oratorio', 'lz_vasos', 'lz_lampiao', 'lz_poste']}

if __name__ == '__main__': trabalha(__file__, grupos)
