from OFICINA_acervo_cidade_kit import *
from ZONAS_carros import carcaca


@cid('motor_navio', 6.45, 2.52, 4.08, 'motor diesel de seis cilindros; comprido em x, comando em +z')
def motorNavio(p, rng, i):
    p.bloco(-3.2, 0, -1.2, 3.2, 0.45, 1.2, 'SteelGrayDark', 0.03)
    p.bloco(-3.0, 0.45, -0.95, 3.0, 1.5, 0.95, 'PaintGreen', 0.05)
    p.prisma([(-0.95, 1.5), (0.95, 1.5), (0.62, 2.35), (-0.62, 2.35)][::-1], 'x', -2.9, 2.9, 'PaintGreen')
    for q in range(6):
        x = -2.45 + q * 0.98
        p.torno([(0.4, 2.3), (0.42, 2.36), (0.42, 3.05), (0.36, 3.12)], 'PaintGreen', 16, (x, 0, 0))
        p.torno([(0.33, 3.1), (0.33, 3.3), (0.2, 3.4), (0.2, 3.52)], 'SteelGrayLight', 14, (x, 0, 0))
        for a in range(6): p.torno([(0.035, 3.1), (0.035, 3.2)], 'MetalDark', 6, (x + math.cos(a * math.tau / 6) * 0.37, 0, math.sin(a * math.tau / 6) * 0.37))
        p.cano([(x, 2.75, -0.4), (x, 2.75, -0.75), (x, 3.4, -0.95)], 0.13, 'Rust', 10, 0.12)
        p.cano([(x, 3.45, 0), (x, 3.62, 0), (x, 3.62, 0.62)], 0.035, 'CopperWorn', 8, 0.05)
        p.cano([(x + 0.24, 1.6, 0.98), (x + 0.24, 2.9, 0.5)], 0.028, 'Brass', 6)
        for s in (-1, 1):
            p.bloco(x - 0.36, 0.62, s * 0.94 - 0.03, x + 0.36, 1.36, s * 0.94 + 0.05 * (s > 0) + 0.03, 'SteelGrayDark', 0.02)
            for u in (-0.28, 0.28):
                for y in (0.7, 1.28): p.torno([(0.026, 0), (0.026, 0.05)], 'SteelGrayLight', 6, (x + u, y, s * 0.95 + (0.04 if s > 0 else -0.09)), 'z')
    p.torno([(0.3, -2.95), (0.32, -2.9), (0.32, 2.9), (0.3, 2.95)], 'Rust', 16, (0, 3.55, -1.0), 'x')
    p.cano([(2.7, 3.55, -1.0), (2.7, 4.08, -1.0)], 0.24, 'Rust', 14)
    p.cano([(-2.9, 3.62, 0.62), (2.9, 3.62, 0.62)], 0.05, 'CopperWorn', 8)
    p.torno([(0.92, 3.0), (1.02, 3.04), (1.02, 3.2), (0.92, 3.24)], 'SteelGrayDark', 24, (0, 1.05, 0), 'x')
    p.torno([(0.2, 2.9), (0.2, 3.25)], 'SteelGrayLight', 14, (0, 1.05, 0), 'x')
    p.bloco(-0.75, 1.55, 0.72, 0.75, 2.25, 0.98, 'SteelGrayDark', 0.02)
    for q in range(5): p.torno([(0.1, 0.0), (0.1, 0.03), (0.085, 0.035)], 'EyeWhite', 14, (-0.56 + q * 0.28, 2.05, 0.97), 'z')
    for q in range(3): p.torno([(0.13, 0.05), (0.15, 0.07), (0.13, 0.09)], 'HullRed', 14, (-0.4 + q * 0.4, 1.75, 0.98), 'z')


@cid('caldeira', 1.99, 3.46, 2.48, 'caldeira deitada; boca da fornalha em +z')
def caldeira(p, rng, i):
    for z in (-1.1, 1.0): p.bloco(-0.8, 0, z - 0.2, 0.8, 0.55, z + 0.2, 'SteelGrayDark', 0.02)
    p.torno([(0.78, -1.72), (0.9, -1.64), (0.92, -1.55), (0.92, 1.5), (0.9, 1.58), (0.8, 1.62)], 'Rust', 24, (0, 1.28, 0), 'z')
    for z in (-1.0, 0.0, 1.0): p.torno([(0.93, z - 0.04), (0.95, z - 0.04), (0.95, z + 0.04), (0.93, z + 0.04)], 'SteelGrayDark', 24, (0, 1.28, 0), 'z')
    for x in (-0.38, 0.38):
        p.torno([(0.28, 1.6), (0.28, 1.68), (0.24, 1.7)], 'MetalDark', 16, (x, 1.02, 0), 'z')
        p.bloco(x - 0.1, 0.99, 1.7, x + 0.1, 1.05, 1.74, 'SteelGrayLight', 0.01)
    p.torno([(0.13, 1.61), (0.13, 1.65), (0.11, 1.66)], 'EyeWhite', 14, (0, 1.68, 0), 'z')
    p.cano([(0, 2.1, -0.8), (0, 2.48, -0.8)], 0.22, 'SteelGrayDark', 14)
    p.cano([(0.4, 2.0, 0.6), (0.4, 2.35, 0.6), (0.9, 2.35, 0.6), (0.9, 0.05, 0.6)], 0.06, 'CopperWorn', 10, 0.12)
    p.torno([(0.13, 0), (0.15, 0.02), (0.13, 0.04)], 'HullRed', 14, (0.9, 1.35, 0.66), 'z')


@cid('telegrafo', 0.42, 0.40, 1.16, 'telégrafo de máquinas em latão; operador em +z')
def telegrafo(p, rng, i):
    p.torno([(0.2, 0), (0.2, 0.05), (0.13, 0.09), (0.09, 0.2), (0.08, 0.72), (0.12, 0.8)], 'Brass', 16)
    p.torno([(0.19, -0.1), (0.21, -0.08), (0.21, 0.08), (0.19, 0.1)], 'Brass', 24, (0, 0.95, 0), 'z')
    p.torno([(0.185, 0.095), (0.18, 0.112)], 'EyeWhite', 24, (0, 0.95, 0), 'z')
    for q in range(8):
        a = math.tau * q / 8
        with p.frame(math.sin(a) * 0.14, 0.95 + math.cos(a) * 0.14, 0.113, 0, 0, -math.degrees(a)): p.bloco(-0.006, -0.035, 0, 0.006, 0.035, 0.004, 'ClothNavy')
    p.cano([(0, 0.95, 0.115), (0.07, 1.08, 0.13), (0.09, 1.15, 0.13)], 0.012, 'HullRed', 8)


@cid('mesa_cartas', 2.10, 1.16, 0.97, 'mesa de cartas náuticas com gavetas largas e mapa aberto', tampos=((0.94, -1.0, 1.0, -0.5, 0.5),))
def mesaCartas(p, rng, i):
    p.bloco(-0.98, 0, -0.5, 0.98, 0.08, 0.5, 'WoodDark', 0.01)
    p.bloco(-1.0, 0.08, -0.52, 1.0, 0.88, 0.52, 'PlankDark', 0.015)
    p.bloco(-1.05, 0.88, -0.575, 1.05, 0.93, 0.575, 'WoodDark', 0.015)
    for q in range(5): folhaPorta(p, -0.96, 0.1 + q * 0.152, 0.96, 0.25 + q * 0.152, 0.52, 'WoodLight', puxa=(0, 0.175 + q * 0.152, 0.16, False, 'Brass'))
    p.folha([[(x, 0.937 + (0.03 if abs(x) > 0.8 else 0), z) for x in (-0.86, -0.8, 0, 0.8, 0.86)] for z in (-0.46, 0, 0.46)], 'PlasterCream', 0.004)
    terra = [(-0.62, -0.32), (-0.2, -0.38), (0.12, -0.2), (0.05, 0.05), (-0.25, 0.16), (-0.55, 0.02)]
    p.prisma([(x, z) for x, z in terra], 'y', 0.944, 0.947, 'MeadowGrass')
    p.prisma([(0.35, 0.12), (0.6, 0.08), (0.68, 0.3), (0.42, 0.34)], 'y', 0.944, 0.947, 'MeadowGrass')
    for q in range(6): p.bloco(-0.75, 0.9445, -0.4 + q * 0.16, 0.75, 0.946, -0.396 + q * 0.16, 'PlasterSky')
    p.cano([(-0.1, 0.95, 0.28), (0.3, 0.95, -0.12), (0.62, 0.95, -0.3)], 0.005, 'HullRed', 5)
    p.bloco(0.2, 0.948, 0.36, 0.78, 0.957, 0.41, 'Brass')


@cid('console_ponte', 2.48, 0.74, 1.34, 'console da ponte com radar, medidores e microfone; operador em +z')
def consolePonte(p, rng, i):
    p.bloco(-1.22, 0, -0.36, 1.22, 0.78, 0.2, 'VerdigrisDark', 0.02)
    p.prisma([(-0.37, 0.78), (0.37, 0.78), (0.37, 0.86), (-0.1, 1.05), (-0.1, 1.3), (-0.37, 1.3)][::-1], 'x', -1.24, 1.24, 'VerdigrisDark')
    for x in (-0.85, 0.85):
        p.torno([(0.17, -0.1), (0.2, -0.09), (0.2, -0.05), (0.165, -0.03)], 'SteelGrayDark', 20, (x, 1.14, 0), 'z')
        p.torno([(0.165, -0.045), (0.16, -0.035)], 'LumeTeal' if x > 0 else 'DeepBlack', 20, (x, 1.14, 0), 'z', em='g' if x > 0 else 'k')
    for q in range(5): p.torno([(0.07, -0.1), (0.075, -0.09), (0.075, -0.075), (0.06, -0.07)], 'EyeWhite', 14, (-0.42 + q * 0.21, 1.18, 0), 'z')
    with p.frame(0, 0.955, 0.13, 0, 22):
        for q in range(14): p.torno([(0.016, 0), (0.016, 0.03)], ('HullRed', 'Hazard', 'PaintGreen', 'EyeWhite')[q % 4], 8, (-0.95 + (q % 7) * 0.3, 0, -0.07 + (q // 7) * 0.14))
        for q in (-0.35, 0.1, 0.55): p.cano([(q, 0, 0.02), (q, 0.14, 0.05)], 0.012, inox, 6)
    p.cano([(-0.2, 1.3, -0.25), (-0.2, 1.31, -0.2)], 0.01, 'MetalDark', 6)


@cid('piano', 1.54, 0.71, 1.30, 'piano de parede; pianista em +z')
def piano(p, rng, i):
    p.bloco(-0.74, 0.1, -0.35, 0.74, 1.26, 0.02, 'WoodDark', 0.015)
    p.bloco(-0.76, 1.26, -0.36, 0.76, 1.3, 0.05, 'WoodDark', 0.012)
    p.bloco(-0.74, 0.62, 0.02, 0.74, 0.7, 0.34, 'WoodDark', 0.012)
    for s in (-0.72, 0.72):
        p.bloco(s - 0.035, 0.62, 0.0, s + 0.035, 0.84, 0.35, 'WoodDark', 0.012)
        p.bloco(s - 0.035, 0.0, 0.24, s + 0.035, 0.64, 0.33, 'WoodDark', 0.012)
        p.bloco(s - 0.05, 0.0, -0.35, s + 0.05, 0.1, 0.35, 'WoodDark', 0.012)
    p.bloco(-0.68, 0.7, 0.12, 0.68, 0.735, 0.32, 'EyeWhite')
    for q in range(33): p.bloco(-0.672 + q * 0.041, 0.7355, 0.125, -0.67 + q * 0.041, 0.7365, 0.32, 'SteelGrayDark')
    for q in range(33):
        if q % 7 not in (2, 6): p.bloco(-0.643 + q * 0.041, 0.735, 0.12, -0.618 + q * 0.041, 0.748, 0.24, 'ClothBlack')
    p.bloco(-0.55, 0.85, 0.02, 0.55, 1.2, 0.032, 'WoodLight', 0.01)
    for s in (-0.18, 0.1): p.folha([[(s + x, 0.86 + y, 0.05 + 0.02 * (y < 0.1)) for x in (0, 0.2)] for y in (0, 0.27)], 'PlasterWhite', 0.004)
    for s in (-0.08, 0.08): p.bloco(s - 0.025, 0.05, 0.0, s + 0.025, 0.075, 0.12, 'Brass', 0.006)


@cid('microfone', 0.34, 0.34, 1.52, 'microfone de pé antigo, palco')
def microfone(p, rng, i):
    p.torno([(0.17, 0), (0.17, 0.02), (0.03, 0.05), (0.013, 0.09), (0.013, 1.32)], 'SteelGrayLight', 14)
    p.bloco(-0.045, 1.32, -0.035, 0.045, 1.52, 0.035, 'SteelGrayLight', 0.02)
    for q in range(4): p.bloco(-0.048, 1.35 + q * 0.04, -0.038, 0.048, 1.362 + q * 0.04, 0.038, 'MetalDark')


@cid('bateria', 1.62, 0.86, 1.23, 'bateria de baile; baterista em -z')
def bateria(p, rng, i):
    p.torno([(0.28, -0.17), (0.3, -0.17), (0.3, 0.17), (0.28, 0.17)], 'Velvet', 20, (0, 0.3, 0.32), 'z')
    p.torno([(0.285, 0.155), (0.28, 0.165)], 'PlasterCream', 20, (0, 0.3, 0.32), 'z')
    for x, z, y, r, h in ((-0.42, 0.0, 0.48, 0.19, 0.16), (0.46, -0.05, 0.32, 0.23, 0.36), (-0.19, 0.3, 0.66, 0.15, 0.17), (0.18, 0.3, 0.66, 0.15, 0.17)):
        p.torno([(r, y), (r + 0.012, y + 0.01), (r + 0.012, y + h - 0.01), (r, y + h)], 'Velvet', 18, (x, 0, z))
        p.torno([(r, y + h), (r - 0.01, y + h + 0.004)], 'PlasterCream', 18, (x, 0, z))
        if y > 0.4 and z < 0.2: p.cano([(x, 0, z), (x, y, z)], 0.014, inox, 6)
        if z < 0.2:
            for a in range(3): p.cano([(x + math.cos(a * 2.1) * 0.2, 0.01, z + math.sin(a * 2.1) * 0.2), (x + math.cos(a * 2.1) * (0.02 if y > 0.4 else 0.2), 0.34, z + math.sin(a * 2.1) * (0.02 if y > 0.4 else 0.2))], 0.011, inox, 6)
    for x, z, y in ((-0.62, 0.34, 1.12), (0.6, 0.36, 1.2)):
        p.cano([(x, 0, z), (x, y, z)], 0.012, inox, 6)
        p.torno([(0.012, y + 0.025), (0.06, y + 0.02), (0.2, y)], 'Brass', 18, (x, 0, z))
        for a in range(3): p.cano([(x + math.cos(a * 2.1) * 0.18, 0.01, z + math.sin(a * 2.1) * 0.18), (x, 0.3, z)], 0.01, inox, 6)


@cid('lustre_salao', 1.78, 1.78, 1.48, 'lustre de cristal do salão de baile', onde='teto', solido=None, luz=(0, -1.2, 0))
def lustreSalao(p, rng, i):
    p.torno([(0.0, 0), (0.16, -0.02), (0.16, -0.05), (0.03, -0.09)][::-1], 'Brass', 16)
    p.cano([(0, -0.05, 0), (0, -0.6, 0)], 0.018, 'Brass', 8)
    p.torno([(0.05, -0.78), (0.14, -0.7), (0.05, -0.58)], 'Brass', 16)
    for r, y, n in ((0.86, -0.98, 12), (0.5, -0.76, 8)):
        p.torno([(r - 0.02, y - 0.02), (r + 0.02, y - 0.02), (r + 0.02, y + 0.02), (r - 0.02, y + 0.02), (r - 0.02, y - 0.02)], 'Brass', 24, tampas=(False, False))
        for q in range(n):
            a = math.tau * q / n
            x, z = math.cos(a) * r, math.sin(a) * r
            p.torno([(0.022, y + 0.02), (0.022, y + 0.12)], 'EyeWhite', 8, (x, 0, z))
            p.torno([(0.01, y + 0.12), (0.032, y + 0.165), (0.002, y + 0.23)], 'LureGlow', 8, (x, 0, z), em='g')
            p.torno([(0.002, y - 0.2), (0.025, y - 0.13), (0.004, y - 0.03)], 'GlacierBlue', 6, (x, 0, z), em='c', liso=False)
    for q in range(6):
        a = math.tau * q / 6
        p.cano([(math.cos(a) * 0.05, -0.62, math.sin(a) * 0.05), (math.cos(a) * 0.5, -0.78, math.sin(a) * 0.5), (math.cos(a) * 0.86, -0.98, math.sin(a) * 0.86)], 0.012, 'Brass', 6)
    p.torno([(0.002, -1.48), (0.1, -1.3), (0.2, -1.1), (0.24, -0.96)], 'GlacierBlue', 12, em='c', liso=False)
    p.torno([(0.002, -1.2), (0.09, -1.1), (0.002, -1.0)], 'LureGlow', 10, em='g')


@cid('espreguicadeira', 0.66, 1.75, 0.89, 'espreguiçadeira de convés, ripa e lona; pés em +z', variantes=3)
def espreguicadeira(p, rng, i):
    cor = ('ClothBlue', 'JumpOrange', 'PlasterMint')[i]
    for x in (-0.3, 0.3):
        p.cano([(x, 0.02, -0.55), (x, 0.36, 0.0), (x, 0.36, 0.88)], 0.022, 'WoodLight', 6, 0.03)
        p.cano([(x, 0.02, 0.72), (x, 0.36, 0.3)], 0.022, 'WoodLight', 6)
        p.cano([(x, 0.32, 0.02), (x, 0.87, -0.85)], 0.022, 'WoodLight', 6)
        p.bloco(x - 0.03, 0.55, -0.35, x + 0.03, 0.58, 0.18, 'WoodLight', 0.008)
        p.cano([(x, 0.36, 0.12), (x, 0.56, 0.12)], 0.016, 'WoodLight', 6)
    p.folha([[(x, y, z) for x in (-0.28, 0, 0.28)] for z, y in ((-0.83, 0.86), (-0.45, 0.6), (-0.05, 0.35), (0.1, 0.345), (0.45, 0.36), (0.86, 0.375))], cor, 0.02)
    for z in (0.05, 0.86): p.cano([(-0.3, 0.36, z), (0.3, 0.36, z)], 0.018, 'WoodLight', 6)


@cid('boia_navio', 0.73, 0.11, 0.73, 'boia salva-vidas com cabo; base a 1,2 m', onde='parede', solido=None)
def boiaNavio(p, rng, i):
    n = 16
    for q in range(n):
        a, c = math.tau * q / n, math.tau * (q + 1) / n
        cor = 'JumpOrange' if q % 4 < 2 else 'EyeWhite'
        linhas = [[((0.29 + 0.075 * math.cos(t)) * math.cos(g), (0.29 + 0.075 * math.cos(t)) * math.sin(g), 0.075 + 0.06 * math.sin(t)) for t in [math.tau * w / 6 for w in range(6)]] for g in (a, c)]
        p.aneis(linhas, cor, (False, False), True)
    for q in range(4):
        a = math.tau * (q + 0.5) / 4
        p.cano([(math.cos(a - 0.6) * 0.36, math.sin(a - 0.6) * 0.36, 0.08), (math.cos(a) * 0.372, math.sin(a) * 0.372, 0.09), (math.cos(a + 0.6) * 0.36, math.sin(a + 0.6) * 0.36, 0.08)], 0.01, 'Rope', 6)


@cid('arca_coletes', 1.70, 0.72, 0.76, 'arca de coletes salva-vidas; convés', tampos=((0.76, -0.8, 0.8, -0.32, 0.32),))
def arcaColetes(p, rng, i):
    p.bloco(-0.82, 0.05, -0.33, 0.82, 0.66, 0.33, 'JumpOrange', 0.02)
    p.bloco(-0.85, 0.66, -0.36, 0.85, 0.76, 0.36, 'EyeWhite', 0.025)
    for x in (-0.7, 0.7): p.bloco(x - 0.06, 0, -0.3, x + 0.06, 0.06, 0.3, 'SteelGrayDark')
    for x in (-0.45, 0.45): p.bloco(x - 0.04, 0.56, 0.33, x + 0.04, 0.72, 0.352, 'SteelGrayDark', 0.005)
    p.texto('COLETES', (0, 0.36, 0.333), 0.17, 'EyeWhite')


@cid('malas', 1.04, 0.69, 0.92, 'pilha de malas de viagem', variantes=2)
def malas(p, rng, i):
    y = 0
    for w, h, d, cor, g in ((1.0, 0.3, 0.6, 'Leather', 4), (0.86, 0.26, 0.5, 'TimberRed', -8), (0.7, 0.22, 0.42, ('RoofBlue', 'PlasterOchre')[i], 12)):
        with p.frame(0, y, 0, g):
            p.bloco(-w / 2, 0, -d / 2, w / 2, h, d / 2, cor, 0.03)
            for x in (-w * 0.28, w * 0.28): p.bloco(x - 0.025, -0.001, -d / 2 - 0.006, x + 0.025, h + 0.006, d / 2 + 0.006, 'WoodDark', 0.004)
            p.cano([(-0.08, h * 0.55, d / 2), (-0.07, h * 0.55, d / 2 + 0.04), (0.07, h * 0.55, d / 2 + 0.04), (0.08, h * 0.55, d / 2)], 0.012, 'WoodDark', 6)
        y += h + 0.006
    p.torno([(0.17, 0), (0.15, 0.012), (0.09, 0.02), (0.085, 0.1), (0.06, 0.12)], 'PlasterCream', 16, (0.08, y, 0))


@cid('mesa_baile', 0.89, 0.90, 0.77, 'mesa redonda com toalha e abajur baixo', luz=(0, 1.0, 0), variantes=2, tampos=((0.77, -0.35, 0.35, -0.35, 0.35),))
def mesaBaile(p, rng, i):
    n, aneis = 20, []
    for r, y, f in ((0.44, 0.3, 0.03), (0.42, 0.55, 0.02), (0.41, 0.74, 0.0), (0.4, 0.765, 0.0)): aneis.append([((r + f * math.cos(q * 5 * math.tau / n)) * math.cos(math.tau * q / n), y, (r + f * math.cos(q * 5 * math.tau / n)) * math.sin(math.tau * q / n)) for q in range(n)])
    p.aneis(aneis, ('PlasterWhite', 'PlasterCream')[i], liso=True)
    p.torno([(0.22, 0), (0.22, 0.03), (0.05, 0.06), (0.05, 0.4)], 'WoodDark', 12)


@cid('cadeira_baile', 0.44, 0.48, 0.92, 'cadeira leve de salão, encosto em -z', variantes=2, familia='assento')
def cadeiraBaile(p, rng, i):
    cor = ('Velvet', 'ClothNavy')[i]
    for x in (-0.19, 0.19):
        p.barra((x, 0, 0.2), (x, 0.44, 0.17), 0.035, 0.035, 'WoodDark')
        p.barra((x, 0, -0.23), (x, 0.44, -0.18), 0.035, 0.035, 'WoodDark')
        p.barra((x, 0.44, -0.19), (x * 0.92, 0.91, -0.24), 0.035, 0.03, 'WoodDark')
    p.bloco(-0.22, 0.42, -0.21, 0.22, 0.5, 0.21, cor, 0.02)
    p.bloco(-0.17, 0.6, -0.245, 0.17, 0.88, -0.19, cor, 0.015)


@cid('beliche_bordo', 1.98, 0.84, 1.78, 'beliche leve de tripulação; comprido em x, encoste o lado -z', variantes=3)
def belicheBordo(p, rng, i):
    cor, manta = 'PlasterCream', ('ClothNavy', 'TimberRed', 'PaintGreen')[i]
    for x in (-0.96, 0.96):
        for z in (-0.38, 0.38): p.bloco(x - 0.03, 0, z - 0.03, x + 0.03, 1.78, z + 0.03, cor)
    for y in (0.36, 1.2):
        p.bloco(-0.96, y, -0.4, 0.96, y + 0.09, 0.4, cor)
        p.bloco(-0.92, y + 0.085, -0.36, 0.92, y + 0.21, 0.36, 'PlasterWhite', 0.03)
        p.bloco(-0.93, y + 0.1, -0.37, 0.4, y + 0.222, 0.37, manta, 0.03)
        p.bloco(0.5, y + 0.2, -0.26, 0.86, y + 0.3, 0.26, 'EyeWhite', 0.04)
        p.bloco(-0.94, y + 0.22, 0.385, 0.35, y + 0.3, 0.41, cor)
    p.bloco(-0.9, 0.02, -0.36, 0.9, 0.33, 0.34, 'WoodLight', 0.01)
    for x in (-0.45, 0.45): p.bloco(x - 0.08, 0.17, 0.34, x + 0.08, 0.2, 0.36, 'Brass')
    for y in (0.6, 0.86, 1.12): p.bloco(0.5, y, 0.4, 0.86, y + 0.03, 0.425, inox)
    for x in (0.49, 0.85): p.bloco(x, 0.4, 0.395, x + 0.03, 1.6, 0.42, inox)


@cid('calha_navio', 1.20, 0.24, 0.14, 'calha de luz de navio, leve', onde='teto', solido=None, luz=(0, -0.4, 0))
def calhaNavio(p, rng, i):
    p.bloco(-0.6, -0.07, -0.12, 0.6, 0, 0.12, 'SteelGrayLight')
    p.prisma([(-0.1, -0.07), (0.1, -0.07), (0.06, -0.14), (-0.06, -0.14)], 'x', -0.55, 0.55, 'LabWhite', em='g')


@cid('caixa_carga', 0.90, 0.90, 0.90, 'caixote de carga leve; não é caixa de saque', tampos=((0.88, -0.4, 0.4, -0.4, 0.4),))
def caixaCarga(p, rng, i):
    p.bloco(-0.41, 0.03, -0.41, 0.41, 0.85, 0.41, 'PlankLight')
    for x in (-0.4, 0.4):
        for z in (-0.4, 0.4): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 0.9, z + 0.05, 'WoodDark')
    for y in (0.0, 0.8):
        for s in (-0.43, 0.43):
            p.bloco(-0.35, y, s - 0.018, 0.35, y + 0.1, s + 0.018, 'WoodDark')
            p.bloco(s - 0.018, y, -0.35, s + 0.018, y + 0.1, 0.35, 'WoodDark')


@cid('lampada_bordo', 0.23, 0.22, 0.24, 'tartaruga de convés com grade; base a 2,3 m', onde='parede', solido=None, luz=(0, 0.13, 0.4))
def lampadaBordo(p, rng, i):
    p.torno([(0.11, 0), (0.12, 0.05), (0.1, 0.07)], 'SteelGrayDark', 10, (0, 0.13, 0), 'z')
    p.torno([(0.085, 0.06), (0.085, 0.15), (0.04, 0.2)], 'LureGlow', 8, (0, 0.13, 0), 'z', em='g')
    p.bloco(-0.012, 0.03, 0.05, 0.012, 0.23, 0.22, 'SteelGrayDark')


@cid('lampada_porao', 0.33, 0.34, 0.60, 'refletor pendurado de porão', onde='teto', solido=None, luz=(0, -0.7, 0))
def lampadaPorao(p, rng, i):
    p.cano([(0, 0, 0), (0, -0.34, 0)], 0.015, 'MetalDark', 5)
    p.torno([(0.17, -0.58), (0.06, -0.38), (0.05, -0.32)], 'SteelGrayDark', 10)
    p.torno([(0.02, -0.6), (0.07, -0.57), (0.07, -0.5)], 'LureGlow', 8, em='g')


def carroAmarrado(b, i=0, modelo='carro'):
    cor = ('PlasterMint', 'TimberRed', 'PlasterSky', 'PlasterCream')[i % 4]
    antes = len(b.m.bm.faces)
    carcaca(b.m, 0, 0, 0, modelo, cor, False, y=0.06, solido=False, seed=5 + i)
    for f in list(b.m.bm.faces)[antes:]:
        f.normal_update()
        if b.m.slots[f.material_index] == 'ClothBlack' and abs(f.normal.y) > 0.9 and f.calc_area() > 0.02: b.m.bm.faces.remove(f)
    k = b.m
    k.tijolo(-1.1, 0, -2.3, 1.1, 0.05, 2.3, 'PlankDark')
    for z in (-1.75, 1.75):
        for s in (-1, 1):
            k.tijolo(s * 0.95 - 0.12, 0.05, z - 0.12, s * 0.95 + 0.12, 0.09, z + 0.12, 'SteelGrayDark')
            k.tube((s * 1.0, 0.08, z), (s * 0.62, 0.42, z * 0.86), 0.02, None, 5, 'Hazard')


peca('carro_amarrado', 2.2, 4.6, 1.75, familia='cidade', variantes=4)(carroAmarrado)
descricoes['carro_amarrado'] = 'carro antigo preso com cintas no porão; frente em +z'

if __name__ == '__main__':
    trabalha(__file__, {
        'navio_grande': ['motor_navio', 'caldeira', 'console_ponte', 'mesa_cartas', 'telegrafo'],
        'navio_baile': ['piano', 'microfone', 'bateria', 'lustre_salao', 'mesa_baile', 'espreguicadeira', 'boia_navio', 'arca_coletes', 'malas', 'carro_amarrado', 'cadeira_baile', 'beliche_bordo', 'calha_navio', 'caixa_carga', 'lampada_bordo', 'lampada_porao']})
