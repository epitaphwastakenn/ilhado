from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma import cabeca, florDe, florRosa, folhaViva, vasoPlanta
from OFICINA_acervo_ferragem import refaz, paraf, quatro
import OFICINA_acervo_forma as fm

ouro, velho, cal = 'Gold', 'AgedGold', 'PlasterWhite'


def imagem(p, x, y, z, h, manto='ClothBlue', veste='PlasterWhite', aura=True, pele='Skin', detalhe=True, pose='bandeja', barba=False):
    fm.livre(p)
    cru, dourado, claro_ = pele != 'Skin', ouro if pele == 'Skin' else None, h < 1.25
    troca_ = {'ClothBlue': 'SlimeDark', 'ClothNavy': 'BossReserved02', 'ClothRed': 'HullRed', 'ClothOrange': 'BruteDark', 'ClothGreen': 'JungleGrassDark', 'ClothBrown': 'BarkDark'}
    cor, veste = troca_.get(manto, manto), {'PlasterWhite': 'EyeWhite', 'PlasterCream': 'CharFur', 'PlasterPeach': 'KhakiDark'}.get(veste, veste)
    with p.frame(x, y, z, 0, 0, 0, h):
        base = 'WoodDark' if cru else velho
        p.torno([(0.185, 0), (0.19, 0.008), (0.19, 0.022), (0.172, 0.032), (0.168, 0.052), (0.18, 0.06), (0.182, 0.07), (0.17, 0.076)], lambda a, q: base if a in (0, 1, 2, 5, 6) else 'WoodDark' if not cru else 'WoodLight', 20 if not claro_ else 16)
        with p.frame(0, 0.072, 0, 0, 0, 0, 0.95):
            fm.figura(p, veste, cor, forro={'SlimeDark': 'PlasterSky', 'HullRed': 'PlasterPeach', 'BossReserved02': 'Gold', 'BarkDark': 'PlasterCream'}.get(cor), pele_=pele, cabelo='BarkDark', barra=dourado, cinto=(ouro if not cru else 'WoodDark'), pose=pose, cru=cru, n=36 if not claro_ else 24, barba=barba)
            if pose == 'bandeja':
                p.torno([(0.012, 0.618), (0.02, 0.622), (0.056, 0.63), (0.072, 0.638), (0.069, 0.642), (0.052, 0.635), (0.01, 0.631)], ouro if not cru else 'WoodDark', 18, (0, 0, 0.165))
                for s in (-1, 1):
                    p.torno([(0.004, 0), (0.0155, 0.007), (0.0165, 0.015), (0.0085, 0.0235)], 'EyeWhite' if not cru else 'WoodLight', 10, (s * 0.024, 0.632, 0.168))
                    p.torno([(0.0085, 0.022), (0.006, 0.0255)], 'BarkDark', 8, (s * 0.024, 0.632, 0.168), tampas=(False, True))
            if pose == 'bandeja' and not cru:
                p.cano([(-0.082, 0.6, 0.085), (-0.088, 0.72, 0.1), (-0.105, 0.84, 0.095)], [0.005, 0.0045, 0.003], 'CropGreen', 5)
                for s in (-1, 1):
                    for q in range(6): fm.folhaViva(p, (-0.084 - 0.004 * q, 0.66 + 0.033 * q, 0.092), 90 * s, 0.062 - 0.005 * q, 0.017, ('LeafMid', 'JungleGrass')[q % 2], sobe=1.3, cai=0.6, n=2)
        if aura: fm.aureola(p, 0, 0.912, -0.045, 0.118 if not claro_ else 0.105, ouro, velho, 16 if not claro_ else 12)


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
def santinho(p, rng, i): imagem(p, 0, 0, 0, 0.6, ('ClothBlue', 'ClothRed', 'WoodLight', 'ClothBrown')[i], ('PlasterWhite', 'PlasterCream', 'WoodLight', 'KhakiDark')[i], pele='WoodLight' if i == 2 else 'Skin', aura=i != 2, pose=('oracao', 'bandeja', 'oracao', 'segura')[i], barba=i == 3)


@cid('lz_santo_grande', 0.76, 0.70, 2.13, 'imagem de 1,5 m no pedestal; a 2 ainda é madeira crua', variantes=3)
def santoGrande(p, rng, i):
    fm.livre(p)
    pedra, miolo, friso_ = (('CastleStoneLight', cal, ouro), ('CastleStoneLight', 'PlasterCream', velho), ('WoodDark', 'PlankLight', 'WoodDark'))[i]
    fm.chanfrado(p, -0.38, 0, -0.33, 0.38, 0.09, 0.33, pedra, 0.014)
    fm.chanfrado(p, -0.345, 0.088, -0.3, 0.345, 0.135, 0.3, pedra, 0.02)
    fm.chanfrado(p, -0.29, 0.13, -0.25, 0.29, 0.5, 0.25, miolo, 0.012)
    for s in (-1, 1):
        for t in (-1, 1): p.torno([(0.024, 0.13), (0.03, 0.15), (0.022, 0.17), (0.022, 0.46), (0.03, 0.48), (0.024, 0.5)], friso_, 12, (s * 0.285, 0, t * 0.245))
    fm.chanfrado(p, -0.17, 0.2, 0.245, 0.17, 0.42, 0.26, friso_, 0.008)
    fm.chanfrado(p, -0.15, 0.22, 0.252, 0.15, 0.4, 0.266, miolo, 0.006)
    if i < 2:
        p.torno([(0.05, 0.264), (0.045, 0.272), (0.02, 0.276)], ouro, 16, (0, 0.31, 0), 'z')
        for q in range(8): fm.lamina(p, [[(math.cos(a) * 0.045, 0.31 + math.sin(a) * 0.045, 0.268) for a in (math.tau * q / 8 - 0.2, math.tau * q / 8 + 0.2)], [(math.cos(math.tau * q / 8) * 0.078, 0.31 + math.sin(math.tau * q / 8) * 0.078, 0.268)]], ouro)
    fm.chanfrado(p, -0.33, 0.495, -0.285, 0.33, 0.535, 0.285, friso_, 0.016)
    fm.chanfrado(p, -0.36, 0.53, -0.31, 0.36, 0.58, 0.31, pedra if i < 2 else 'PlankLight', 0.014)
    imagem(p, 0, 0.58, 0, 1.46, ('ClothBlue', 'ClothOrange', 'WoodLight')[i], ('PlasterCream', 'PlasterWhite', 'WoodLight')[i], pele='WoodLight' if i == 2 else 'Skin', aura=i != 2, pose=('bandeja', 'segura', 'oracao')[i], barba=i == 1)


@cid('lz_santo_oco', 1.84, 0.90, 1.10, 'santo do pau oco: imagem aberta ao meio, cheia de moedas e pepitas', luz=(0.2, 0.7, 0.3), brilho=('Gold', 4.0, 1.2))
def santoOco(p, rng, i):
    fm.livre(p)
    for x in (-0.66, 0.66):
        for s in (-1, 1): p.barra((x, 0.02, s * 0.36), (x, 0.43, s * 0.2), 0.07, 0.075, 'WoodDark', 0.01)
        p.barra((x, 0.09, -0.3), (x, 0.09, 0.3), 0.05, 0.06, 'WoodDark', 0.008)
        p.barra((x, 0.4, -0.38), (x, 0.4, 0.38), 0.07, 0.06, 'WoodDark', 0.01)
    p.barra((-0.66, 0.1, 0), (0.66, 0.1, 0), 0.05, 0.07, 'WoodDark', 0.008)
    for q in range(5): fm.chanfrado(p, -0.92, 0.43, -0.45 + q * 0.18, 0.92, 0.5, -0.45 + q * 0.18 + 0.174, ('PlankDark', 'WoodLight', 'PlankDark')[q % 3], 0.008)
    perfil = ((-0.86, 0.155), (-0.83, 0.175), (-0.6, 0.165), (-0.3, 0.145), (0.0, 0.125), (0.15, 0.13), (0.28, 0.135), (0.35, 0.1), (0.38, 0.055))
    n = 14

    def metade(z0, vira):
        linhas = []
        for x, r in perfil:
            f = lambda k: 1 + 0.06 * math.cos(k * math.pi * 0.5) * (1 if x < -0.1 else 0.2)
            fora_ = [(x, 0.5 + r - math.sin(math.pi * k / n) * r * f(k) * 0.98, z0 + math.cos(math.pi * k / n) * r * f(k)) for k in range(n + 1)]
            ri = max(0.012, r - 0.035)
            linhas.append(fora_ + [(x, 0.5 + r - math.sin(math.pi * k / n) * ri, z0 + math.cos(math.pi * k / n) * ri) for k in range(n, -1, -1)])
        p.aneis(linhas, lambda a, k: 'WoodLight' if k > n else ouro if a == 0 else (('SlimeDark', 'PlasterCream') if vira else ('PlasterCream', 'SlimeDark'))[k > n // 2 if vira else k < n // 2], (True, True), True)
    metade(0.2, False)
    metade(-0.2, True)
    for z0 in (0.2, -0.2):
        for x, r in ((-0.7, 0.17), (-0.05, 0.127)): p.torno([(0.012, -0.03), (0.012, 0.03)], 'BrassDark', 8, (x, 0.5 + r, z0 - math.copysign(r - 0.015, z0)), 'x')
    with p.frame(0.46, 0.6, 0.2, 90, -80):
        fm.rosto(p, 0.075, 'Skin', lados=14, cabelo=True)
        fm.casca(p, ((-0.11, 0.075, 0.08, -0.01, 72, 0.03), (-0.04, 0.083, 0.085, -0.005, 62, 0.03), (0.04, 0.083, 0.086, 0, 52, 0.0), (0.075, 0.066, 0.072, 0, 30, 0.0), (0.09, 0.02, 0.022, 0, 6, 0.0)), 14, 0.014, 'BarkDark')
        p.cano([(0, -0.12, 0), (0, -0.06, 0)], [0.05, 0.043], 'Skin', 10)
    for q in range(60):
        x = rng.uniform(-0.78, 0.2)
        t, r = q / 60, 0.115 * (1 - 0.25 * max(0, x))
        v = rng.uniform(-1, 1)
        with p.frame(x, 0.56 + 0.085 * t * (1 - v * v) + 0.03 * v * v, 0.2 + v * r * 0.85, rng.uniform(0, 360), rng.uniform(-28, 28), rng.uniform(-28, 28)): p.torno([(0.027, 0), (0.029, 0.002), (0.029, 0.007), (0.026, 0.009)], (ouro, 'Coin', velho)[q % 3], 10)
    fm.pele(p, [((x, 0.555, 0.2), r, r * 0.6, r * 0.55) for x, r in ((-0.8, 0.05), (-0.7, 0.1), (-0.3, 0.1), (0.05, 0.08), (0.2, 0.04))], velho, 10)
    for q in range(8): p.bola((rng.uniform(-0.7, 0.1), 0.635, 0.2 + rng.uniform(-0.05, 0.05)), rng.uniform(0.02, 0.034), (ouro, 'Coin')[q % 2], 0, treme=0.25, seed=q, liso=False)
    for x, z, m in ((0.62, 0.3, 7), (0.7, 0.26, 4), (0.66, 0.36, 3), (0.5, -0.02, 5)):
        for q in range(m): p.torno([(0.027, 0), (0.029, 0.002), (0.029, 0.007), (0.026, 0.009)], (ouro, 'Coin')[q % 2], 12, (x + 0.004 * math.sin(q * 2.1), 0.5 + q * 0.0092, z + 0.004 * math.cos(q * 1.7)))
    for q in range(9): p.torno([(0.027, 0), (0.029, 0.002), (0.029, 0.007), (0.026, 0.009)], (ouro, 'Coin')[q % 2], 12, (0.52 + 0.034 * q % 0.36, 0.5, 0.1 + 0.29 * ((q * 0.618) % 1)))
    p.torno([(0.075, 0.5), (0.078, 0.51), (0.05, 0.525), (0.022, 0.54), (0.018, 0.6), (0.03, 0.615), (0.018, 0.63), (0.015, 0.8), (0.03, 0.815), (0.018, 0.83), (0.02, 0.86), (0.055, 0.875), (0.057, 0.885), (0.03, 0.88)], velho, 16, (0.76, 0, -0.25))
    fm.vela(p, 0.76, 0.875, -0.25, 0.14, 0.021)
    with p.frame(0.42, 0.5, -0.33, 70):
        p.cano([(0, 0.014, -0.1), (0, 0.016, -0.04), (0, 0.014, 0.0)], [0.013, 0.016, 0.011], 'WoodDark', 8)
        p.aneis([[(u, y, z) for u, z in ((-0.007, 0.0), (0.007, 0.0), (0.011, 0.1), (0.011, 0.12), (-0.011, 0.12), (-0.011, 0.1))] for y in (0.011, 0.016)], 'SteelGrayLight')
    for q in range(8): fm.folhaViva(p, (rng.uniform(0.2, 0.62), 0.5005, rng.uniform(-0.42, -0.18)), rng.uniform(0, 360), 0.045, 0.014, 'WoodLight', sobe=0.9, cai=0.9, n=2, em='d')


@cid('lz_bancada_santeiro', 2.20, 0.86, 1.59, 'bancada de santeiro com imagem em obra, goivas e potes de tinta', frente=0.8, luz=(-0.85, 1.35, 0.1), brilho=('TorchGlow', 5.0, 1.3))
def bancadaSanteiro(p, rng, i):
    fm.livre(p)
    for x in (-0.98, 0.98):
        for z in (-0.32, 0.32): fm.chanfrado(p, x - 0.05, 0, z - 0.05, x + 0.05, 0.83, z + 0.05, 'WoodDark', 0.01)
        p.bloco(x - 0.03, 0.7, -0.3, x + 0.03, 0.8, 0.3, 'WoodDark')
        p.bloco(x - 0.03, 0.19, -0.3, x + 0.03, 0.27, 0.3, 'WoodDark')
    for z in (-0.32, 0.32): p.bloco(-0.96, 0.7, z - 0.025, 0.96, 0.8, z + 0.025, 'WoodDark')
    for q in range(4): fm.chanfrado(p, -1.1, 0.82, -0.43 + q * 0.215, 1.1, 0.91, -0.43 + q * 0.215 + 0.211, ('WoodLight', 'PlankLight')[q % 2], 0.01)
    for q in range(4): p.bloco(-1.0, 0.255, -0.33 + q * 0.168, 1.0, 0.295, -0.33 + q * 0.168 + 0.155, 'PlankDark')
    fm.chanfrado(p, -0.6, 0.295, -0.25, -0.1, 0.56, 0.2, 'PlankLight', 0.012)
    p.cano([(-0.42, 0.45, 0.195), (-0.42, 0.45, 0.225), (-0.28, 0.45, 0.225), (-0.28, 0.45, 0.195)], 0.009, 'SteelGrayDark', 7)
    for x, y in ((0.12, 0.37), (0.28, 0.37), (0.44, 0.37), (0.2, 0.505), (0.36, 0.505)):
        p.cano([(x, y, -0.28), (x + 0.004, y, 0.0), (x, y, 0.28)], [0.074, 0.077, 0.073], 'BarkLight', 12)
        for s in (-1, 1): p.torno([(0.066, s * 0.278), (0.062, s * 0.286)], 'LogEnd', 12, (x, y, 0), 'z')
    for q in range(3): p.bloco(-1.05, 0.9 + q * 0.2, -0.43, 1.05, 0.9 + q * 0.2 + 0.195, -0.405, ('PlankDark', 'WoodLight')[q % 2])
    for s in (-1, 1): p.bloco(s * 1.05 - 0.03, 0.9, -0.435, s * 1.05 + 0.03, 1.59, -0.385, 'WoodDark')
    p.bloco(-0.4, 1.28, -0.41, 0.95, 1.31, -0.35, 'WoodDark')
    for q in range(9):
        x = -0.3 + q * 0.14
        p.torno([(0.008, 1.27), (0.013, 1.3), (0.017, 1.36), (0.014, 1.42), (0.009, 1.44)], ('HullRed', 'WoodDark', 'BlossomYellowDark')[q % 3], 10, (x, 0, -0.355))
        p.cano([(x, 1.28, -0.355), (x, 1.17, -0.355), (x, 1.135, -0.345 + 0.008 * (q % 2))], [0.006, 0.006, 0.0095 if q % 2 else 0.004], 'SteelGrayLight', 7)
    fm.chanfrado(p, -0.14, 0.908, -0.14, 0.24, 0.935, 0.22, 'PlankDark', 0.008)
    imagem(p, 0.05, 0.935, 0.04, 0.64, 'WoodLight', 'WoodLight', False, 'WoodLight', False, pose='oracao')
    for q, c in enumerate(('SlimeDark', 'HullRed', 'BlossomYellow', 'LeafDark', 'EyeWhite', ouro)):
        x, z = 0.5 + (q % 3) * 0.17, 0.08 + (q // 3) * 0.18
        p.torno([(0.05, 0.909), (0.054, 0.916), (0.05, 0.925), (0.052, 1.0), (0.057, 1.006), (0.057, 1.014), (0.048, 1.014), (0.047, 0.998)], 'Clay' if q % 2 else 'SteelGrayLight', 16, (x, 0, z), tampas=(True, False))
        p.torno([(0.0475, 0.998), (0.01, 1.0)], c, 16, (x, 0, z), tampas=(False, True))
        if q % 2 == 0:
            p.cano([(x - 0.01, 0.995, z), (x + 0.04, 1.09, z - 0.02), (x + 0.065, 1.15, z - 0.03)], [0.006, 0.005, 0.004], 'WoodLight', 7)
    for q in range(16): fm.folhaViva(p, (rng.uniform(-0.55, 0.38), 0.9105, rng.uniform(0.1, 0.36)), rng.uniform(0, 360), rng.uniform(0.05, 0.09), 0.022, ('PlankLight', 'LogEnd')[q % 2], sobe=0.9, cai=0.8, n=3, em='d')
    with p.frame(-0.45, 0.91, 0.2, 60):
        p.cano([(0, 0.022, -0.09), (0, 0.022, 0.04)], [0.013, 0.011], 'WoodDark', 8)
        p.torno([(0.045, -0.055), (0.05, -0.04), (0.05, 0.04), (0.045, 0.055)], 'PlankDark', 14, (0, 0.05, 0.08), 'x')
    p.torno([(0.085, 0.909), (0.09, 0.916), (0.085, 0.935), (0.06, 0.945), (0.075, 0.965), (0.075, 1.02), (0.04, 1.05), (0.03, 1.08), (0.05, 1.09), (0.052, 1.11)], velho, 18, (-0.85, 0, 0.05))
    p.torno([(0.046, 1.1), (0.066, 1.18), (0.058, 1.28), (0.036, 1.36), (0.034, 1.4)], 'VisorShine', 16, (-0.85, 0, 0.05), tampas=(False, False), em='v')
    p.torno([(0.012, 1.1), (0.024, 1.15), (0.016, 1.21), (0.001, 1.28)], 'TorchGlow', 10, (-0.85, 0, 0.05), em='g')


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


@cid('lz_forno', 2.90, 2.56, 3.39, 'forno de pão de tijolo em cúpula, com brasa; boca em +z', frente=1.0, luz=(0, 1.2, 1.35), brilho=('Fire', 7.0, 2.2))
def forno(p, rng, i):
    p.bloco(-1.4, 0, -1.2, 1.4, 0.85, 1.15, 'Brick', 0.02)
    p.bloco(-1.45, 0.85, -1.25, 1.45, 0.97, 1.24, 'CastleStoneLight', 0.015)
    p.bloco(-0.45, 0.12, 1.15, 0.45, 0.68, 1.16, 'Black')
    for q in range(4): p.cano([(-0.3 + q * 0.2, 0.2 + (q % 2) * 0.12, 0.8), (-0.3 + q * 0.2, 0.2 + (q % 2) * 0.12, 1.24)], 0.07, 'WoodDark', 6)
    p.torno([(1.25, 0.97), (1.22, 1.3), (1.02, 1.72), (0.66, 2.02), (0.2, 2.14)], 'PlasterCream', 18, (0, 0, -0.1), tampas=(False, True))
    p.torno([(1.28, 0.97), (1.27, 1.08)], 'Brick', 18, (0, 0, -0.1), tampas=(False, True))
    fora_ = [(-0.62, 0.97), (-0.62, 1.35)] + [(-0.62 * math.cos(math.pi * q / 8), 1.35 + 0.42 * math.sin(math.pi * q / 8)) for q in range(1, 8)] + [(0.62, 1.35), (0.62, 0.97)]
    p.prisma(fora_, 'z', 0.7, 1.19, 'Brick')
    boca = [(x * 0.72, 0.97 + (y - 0.97) * 0.8) for x, y in fora_]
    p.prisma(boca, 'z', 1.17, 1.2, 'Black')
    for q in range(8): p.bola((-0.32 + q * 0.09, 1.02, 1.2), 0.05, ('Fire', 'Ember')[q % 2], 0, em='g')
    p.bloco(-0.28, 1.95, -0.55, 0.28, 3.39, 0.0, 'Brick', 0.015)
    p.bloco(-0.33, 3.2, -0.6, 0.33, 3.28, 0.05, 'CastleStoneLight', 0.012)
    p.cano([(1.3, 0.97, 1.2), (0.95, 2.6, 1.05)], 0.02, 'WoodLight', 5)
    p.caixa((0.93, 2.68, 1.045), (0.26, 0.36, 0.03), 'PlankLight', rot=(0, 3, 12))


@cid('lz_paes', 1.80, 0.52, 1.95, 'estante de pães, broas e roscas', frente=0.7, variantes=2)
def paes(p, rng, i):
    fm.livre(p)
    for x in (-0.865, 0.865):
        for z in (-0.225, 0.225): fm.chanfrado(p, x - 0.03, 0, z - 0.03, x + 0.03, 1.92, z + 0.03, 'WoodDark', 0.008)
        for y in (0.12, 1.88): p.bloco(x - 0.02, y - 0.03, -0.2, x + 0.02, y + 0.03, 0.2, 'WoodDark')
        p.barra((x, 0.15, -0.2), (x, 1.05, 0.2), 0.02, 0.04, 'WoodLight')
    fm.chanfrado(p, -0.9, 1.9, -0.26, 0.9, 1.95, 0.26, 'WoodLight', 0.012)
    for q in range(6): p.bloco(-0.85, 0.12 + q * 0.3, -0.25, 0.85, 0.12 + q * 0.3 + 0.285, -0.236, ('PlankLight', 'WoodLight')[q % 2])
    for k, y in enumerate((0.25, 0.68, 1.11, 1.54)):
        for q in range(6): p.bloco(-0.85, y - 0.018, -0.225 + q * 0.077, 0.85, y, -0.225 + q * 0.077 + 0.06, ('PlankLight', 'WoodLight')[(q + k) % 2])
        for x in (-0.6, 0.0, 0.6): p.bloco(x - 0.02, y - 0.045, -0.23, x + 0.02, y - 0.016, 0.23, 'WoodDark')
        p.bloco(-0.85, y - 0.03, 0.235, 0.85, y + 0.045, 0.252, 'WoodDark', 0.005)
        tipo = (k + i) % 4
        if tipo == 0:
            for q in range(6): fm.paoDe(p, -0.7 + q * 0.28, y, 0.0, 0.36, 0.17, 0.13, 90 + rng.uniform(-5, 5), ('DesertSandDark', 'LogLight')[q % 2], 4)
        elif tipo == 1:
            for q in range(7):
                x, z, r = -0.72 + q * 0.24, 0.03 * (-1) ** q, rng.uniform(0.098, 0.112)
                p.torno([(r * 0.8, y), (r, y + 0.03), (r * 0.96, y + 0.07), (r * 0.7, y + 0.115), (r * 0.25, y + 0.13)], ('BarkLight', 'LogLight')[q % 2], 14, (x, 0, z))
                for a in (0.5, 2.07): p.cano([(x + math.cos(a) * r * u, y + 0.131 - 0.05 * u * u * 1.1, z + math.sin(a) * r * u) for u in (-0.72, -0.35, 0, 0.35, 0.72)], [0.002, 0.009, 0.011, 0.009, 0.002], 'DuneLight', 6, achata=0.5)
        elif tipo == 2:
            for q in range(6):
                x = -0.7 + q * 0.28
                n = 18
                for f in (0, 1): p.cano([(x + math.cos(math.tau * t / n) * (0.088 + 0.017 * math.cos(t * math.pi / 3 + f * math.pi)), y + 0.042 + 0.017 * math.sin(t * math.pi / 3 + f * math.pi), math.sin(math.tau * t / n) * (0.125 + 0.017 * math.cos(t * math.pi / 3 + f * math.pi))) for t in range(n)], 0.027, ('DesertSandDark', 'ScorpionAmber')[f], 7, fechado=True)
        else:
            for q in range(3):
                x = -0.56 + q * 0.56
                fm.cesta(p, x, y, 0, 0.19, 0.12, filas=4, lados=16, fundo=0.4)
                for u in range(9):
                    a, d = u * 2.4, 0.045 * math.sqrt(u)
                    fm.paoDe(p, x + math.cos(a) * d, y + 0.085 + (0.045 if u < 3 else 0.0), math.sin(a) * d, 0.115, 0.068, 0.058, u * 50, ('DesertSandDark', 'LogLight', 'DuneShadow')[u % 3], 1, fino=False)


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
    fm.livre(p)
    fm.chanfrado(p, -1.1, 0, -0.52, 1.1, 0.14, 0.5, 'WoodDark', 0.012)
    for q in range(8): p.bloco(-1.04 + q * 0.26, 0.13, -0.5, -1.04 + q * 0.26 + 0.25, 2.26, -0.455, ('PlankDark', 'WoodLight')[q % 2])
    for x in (-1.05, -0.385, 0.315, 0.98):
        fm.chanfrado(p, x, 0.13, -0.486, x + 0.07, 2.255, 0.4, 'WoodDark', 0.008)
        p.torno([(0.034, 0.16), (0.048, 0.2), (0.034, 0.25), (0.032, 1.95), (0.048, 2.0), (0.034, 2.05), (0.05, 2.12), (0.05, 2.24)], 'WoodLight', 14, (x + 0.035, 0, 0.42))
    fm.chanfrado(p, -1.08, 2.24, -0.51, 1.08, 2.32, 0.47, 'WoodDark', 0.012)
    fm.chanfrado(p, -1.1, 2.31, -0.52, 1.1, 2.4, 0.5, 'WoodLight', 0.02)
    frontao = [(-0.82, 2.39), (0.82, 2.39), (0.78, 2.45), (0.5, 2.47), (0.33, 2.56), (0.14, 2.6), (-0.14, 2.6), (-0.33, 2.56), (-0.5, 2.47), (-0.78, 2.45)]
    p.prisma(frontao, 'z', 0.34, 0.43, 'WoodDark', encolhe=0.012)
    p.barra((0, 2.42, 0.43), (0, 2.7, 0.43), 0.035, 0.03, ouro)
    p.barra((-0.075, 2.615, 0.43), (0.075, 2.615, 0.43), 0.035, 0.03, ouro)
    for s in (-1, 1):
        a, b = sorted((s * 0.385, s * 0.985))
        a, b = a + (0.0 if s > 0 else -0.0), b
        fm.chanfrado(p, a, 0.13, 0.31, b, 0.95, 0.37, 'WoodLight', 0.008)
        fm.chanfrado(p, a + 0.08, 0.25, 0.362, b - 0.08, 0.83, 0.385, 'WoodDark', 0.012)
        for q in range(4):
            t = math.tau * q / 4
            fm.lamina(p, [[((a + b) / 2, 0.54, 0.392)], [((a + b) / 2 + math.cos(t + u) * 0.055, 0.54 + math.sin(t + u) * 0.055, 0.398) for u in (-0.35, 0.35)], [((a + b) / 2 + math.cos(t) * 0.12, 0.54 + math.sin(t) * 0.12, 0.39)]], velho)
        fm.chanfrado(p, a - 0.0, 0.93, 0.27, b, 0.985, 0.42, 'WoodDark', 0.01)
        fm.chanfrado(p, a, 2.0, 0.31, b, 2.08, 0.37, 'WoodDark', 0.008)
        for x in (a, b - 0.05): p.bloco(x, 0.98, 0.315, x + 0.05, 2.01, 0.365, 'WoodDark')
        for q in range(25):
            u = -3.0 + 0.25 * q
            for v in (-1, 1):
                x0, y0, x1, y1 = (a + b) / 2 + 0.25 * u, 1.0, (a + b) / 2 + 0.25 * u + v * 0.52, 2.0
                xa, xb = a + 0.05, b - 0.05
                pts = []
                for x, y in ((x0, y0), (x1, y1)):
                    if x < xa: y, x = y0 + (xa - x0) / (x1 - x0) * (y1 - y0), xa
                    if x > xb: y, x = y0 + (xb - x0) / (x1 - x0) * (y1 - y0), xb
                    pts.append((x, y))
                if math.dist(*pts) > 0.05: p.barra((*pts[0], 0.34 + 0.006 * v), (*pts[1], 0.34 + 0.006 * v), 0.016, 0.012, velho)
        fm.chanfrado(p, a + 0.03, 0.135, -0.45, b - 0.03, 0.5, -0.05, 'PlankDark', 0.012)
    p.cano([(-0.33, 2.17, 0.37), (0.33, 2.17, 0.37)], 0.013, velho, 10)
    for q in range(9): p.torno([(0.02, -0.004), (0.023, 0), (0.02, 0.004)], velho, 10, (-0.28 + 0.07 * q, 2.17, 0.37), 'x', tampas=(False, False), em='d')
    onda = lambda t, v: 0.37 + (0.028 + 0.012 * v) * math.sin(t * 28 + v * 1.2)
    p.folha([[(-0.31 + 0.62 * t, 2.165 - 1.5 * v, onda(t, v)) for t in (q / 24 for q in range(25))] for v in (0, 0.25, 0.5, 0.75, 1.0)], 'LichPurple', 0.012, avesso='FleaDark')
    p.cano([(-0.31 + 0.62 * t, 0.672, onda(t, 1.0) - 0.006) for t in (q / 24 for q in range(25))], 0.011, ouro, 5)
    fm.chanfrado(p, -0.31, 0.13, -0.455, 0.31, 0.56, 0.1, 'WoodLight', 0.012)
    fm.chanfrado(p, -0.29, 0.555, -0.44, 0.29, 0.62, 0.09, 'LichPurple', 0.02)


@refaz('lz_lampiao', 0.36, 0.84, 0.96, 'lampião de parede em braço de ferro; base a 2,3 m', onde='parede', solido=None, luz=(0, 0.42, 0.66), brilho=('TorchGlow', 10.0, 2.0), fora=True)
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


@refaz('lz_poste', 0.60, 0.50, 3.77, 'poste de lampião em pedestal de pedra', fora=True, solido=[(-0.18, 0, -0.18, 0.18, 3.0, 0.18)], luz=(0, 3.3, 0), brilho=('TorchGlow', 13.0, 2.6))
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


@cid('lz_vasos', 1.30, 0.59, 1.23, 'vasos de barro com samambaia e gerânio', fora=True, variantes=3, pegada=(-0.65, 0, -0.295, 0.65, 1.23, 0.295))
def vasos(p, rng, i):
    fm.livre(p)
    with p.frame(0, 0, 0, 0, 0, 0, 0.84): tresVasos(p, i)


def tresVasos(p, i):
    for q, (x, z, r, h) in enumerate(((-0.4, -0.05, 0.2, 0.42), (0.1, 0.09, 0.15, 0.26), (0.42, -0.07, 0.17, 0.34))):
        qual, tons = (('espada', 'geranio', 'samambaia'), ('costela', 'margarida', 'geranio'), ('palmeirinha', 'rosa', 'lavanda'))[i][q], (('Clay', 'RoofTile'), ('RoofTile', 'Clay'), ('LabTeal', 'EyeWhite'))[(q + i) % 3]
        fm.vasoPlanta(p, x, 0, z, r, h, qual, *tons, semente=i * 7 + q, s={'espada': 1.15, 'geranio': 1.15, 'samambaia': 0.44, 'costela': 0.5, 'margarida': 1.2, 'palmeirinha': 0.42, 'rosa': 0.95, 'lavanda': 1.15}[qual], tom=q + i)
        for k in range(3 * (q == 0)): p.torno([(r * (0.86 + 0.045 * k), h * (0.55 + 0.1 * k)), (r * (0.885 + 0.045 * k), h * (0.57 + 0.1 * k)), (r * (0.87 + 0.045 * k), h * (0.59 + 0.1 * k))], 'PlasterWhite', 18, (x, 0, z), tampas=(False, False), em='d')


@cid('lz_andor', 1.32, 2.60, 2.25, 'andor de procissão com flores e a imagem')
def andor(p, rng, i):
    for x in (-0.52, 0.52): p.barra((x, 0.86, -1.3), (x, 0.86, 1.3), 0.08, 0.08, 'WoodDark', 0.01)
    for x in (-0.45, 0.45):
        for z in (-0.5, 0.5): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 0.84, z + 0.05, 'WoodDark', 0.008)
    p.bloco(-0.62, 0.9, -0.7, 0.62, 1.0, 0.7, 'ClothRed', 0.015)
    p.bloco(-0.66, 0.72, -0.74, 0.66, 0.92, 0.74, ouro, 0.012)
    p.aneis([[(math.cos(math.tau * k / 24) * (0.5 + 0.07 * math.cos(math.tau * s / 6)), 1.03 + 0.05 * math.sin(math.tau * s / 6), math.sin(math.tau * k / 24) * (0.56 + 0.07 * math.cos(math.tau * s / 6))) for s in range(6)] for k in range(25)], 'LeafDark')
    for q in range(34):
        a, fora = math.tau * q / 34, (-0.5, 0.35, 1.1)[q % 3]
        d = Vector((math.cos(a) * fora, 1.0, math.sin(a) * fora)).normalized()
        with cabeca(p, (math.cos(a) * (0.5 + 0.06 * fora), 1.085, math.sin(a) * (0.56 + 0.06 * fora)), d): florRosa(p, 1.25, (('BlossomPink', 'BlossomPinkDark'), ('White', 'EyeWhite'), ('BlossomYellow', 'BlossomYellowDark'))[q % 3], 'k')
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
