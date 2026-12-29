from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_ferragem import refaz, paraf, dobradica, chapaR, conteinerCaixa
import OFICINA_acervo_forma as fm


@refaz('poste_luz', 0.52, 3.22, 5.52, 'poste de rua aceso de ferro, braço em voluta para +z', solido=[(-0.13, 0, -0.13, 0.13, 5.4, 0.13)], pegada=(-0.25, 0, -0.25, 0.25, 5.4, 0.25), fora=True, luz=(0, 5.2, 1.35), variantes=2)
def posteLuz(p, rng, i):
    cor, escura = (('TrinitMid', 'TrinitDark'), ('SteelGrayDark', 'MetalDark'))[i]
    p.torno([(0.23, 0), (0.23, 0.05), (0.2, 0.075), (0.16, 0.1), (0.14, 0.48), (0.165, 0.52), (0.165, 0.58), (0.12, 0.63), (0.095, 0.7), (0.1, 0.74), (0.085, 0.78)], cor, 18)
    raia = lambda r, y: [(math.cos(math.tau * q / 20) * r * (1 if q % 2 else 0.88), y, math.sin(math.tau * q / 20) * r * (1 if q % 2 else 0.88)) for q in range(20)]
    p.aneis([raia(0.084, 0.77), raia(0.072, 2.6)], cor, (False, False))
    p.torno([(0.074, 2.58), (0.092, 2.61), (0.092, 2.66), (0.07, 2.7), (0.055, 5.28), (0.075, 5.31), (0.078, 5.35), (0.05, 5.4), (0.03, 5.42), (0.035, 5.455), (0.006, 5.52)], cor, 14)
    p.cano([(0, 4.86, 0.03), (0, 5.24, 0.2), (0, 5.42, 0.6), (0, 5.45, 1.0), (0, 5.42, 1.35)], 0.028, cor, 10, 0.12)
    voluta = [(0, 4.98 + math.sin(math.radians(a)) * r, 0.34 + math.cos(math.radians(a)) * r) for a, r in ((200, 0.3), (240, 0.24), (290, 0.19), (340, 0.17), (30, 0.155), (80, 0.13), (130, 0.1), (190, 0.07), (260, 0.045))]
    p.cano([(0, 5.36, 0.5), (0, 5.2, 0.52), *voluta[3:]], 0.011, cor, 6)
    p.cano([(0, 4.5, 0.04), (0, 4.66, 0.2), (0, 4.94, 0.34), (0, 5.2, 0.44), (0, 5.4, 0.55)], 0.013, cor, 6)
    for y in (4.5, 4.86): p.torno([(0.068, y - 0.04), (0.074, y - 0.02), (0.074, y + 0.03), (0.066, y + 0.05)], escura, 14)
    p.torno([(0.03, 5.46), (0.05, 5.44), (0.075, 5.42), (0.09, 5.37), (0.14, 5.345), (0.24, 5.275), (0.262, 5.25), (0.262, 5.235), (0.245, 5.24), (0.13, 5.31)], cor, 20, (0, 0, 1.35))
    p.torno([(0.175, 5.285), (0.178, 5.24), (0.16, 5.19), (0.11, 5.145), (0.05, 5.125), (0.008, 5.12)], 'HotSpark', 16, (0, 0, 1.35), em='g')
    chapaR(p, 0, 0.3, 0.135, 0.1, 0.026, 0.24, 0.02, escura, 0.005, 2, 'd', 'z')
    paraf(p, 0, 0.38, 0.161, 0.01, 'Brass')
    for q in range(6): p.torno([(0.016, 0.045), (0.016, 0.075), (0.008, 0.09)], escura, 6, (math.cos(math.tau * (q + 0.5) / 6) * 0.2, 0, math.sin(math.tau * (q + 0.5) / 6) * 0.2), em='d', liso=False)
    p.torno([(0.0725, 3.2), (0.0725, 3.24)], 'MetalLight', 14, em='d')


def caixaFoco(p, x, y, z, cores, aceso, r=0.095, cor='MechaYellow'):
    n = len(cores)
    alto = n * 0.27 + 0.06
    with p.frame(x, y, z):
        p.bloco(-0.15, 0, -0.1, 0.15, alto, 0.1, 'ClothBlack', 0.02)
        p.bloco(-0.2, -0.04, -0.03, 0.2, alto + 0.04, -0.005, cor, 0.008)
        for q, c in enumerate(cores):
            yy = alto - 0.165 - q * 0.27
            p.torno([(r, 0.098), (r * 0.98, 0.112), (r * 0.6, 0.124)], c if q == aceso else {'LightBladeRed': 'CharMouth', 'HotSpark': 'Ichor', 'LightBladeGreen': 'PineDark'}[c], 12, (0, yy, 0), 'z', em='g' if q == aceso else 'd')
            aba = [[(math.cos(math.radians(a)) * r * 1.16, yy + math.sin(math.radians(a)) * r * 1.16, z0 + (0 if z0 < 0.15 else (abs(a - 90) / 110) * -0.07)) for a in range(-20, 201, 20)] for z0 in (0.095, 0.25)]
            p.folha(aba, 'ClothBlack', 0.008, em='d')


@cid('semaforo', 5.60, 0.83, 4.99, 'semáforo com braço para +x; foco virado para +z', solido=[(-0.12, 0, -0.12, 0.12, 4.6, 0.12)], pegada=(-0.25, 0, -0.25, 0.25, 4.9, 0.35), fora=True, variantes=2)
def semaforo(p, rng, i):
    p.torno([(0.17, 0), (0.17, 0.04), (0.11, 0.09), (0.085, 0.14)], 'SteelGrayDark', 12)
    p.cano([(0, 0.1, 0), (0, 4.5, 0), (0.7, 4.85, 0), (2.62, 4.95, 0)], [0.075, 0.07, 0.05, 0.04], 'SteelGrayDark', 10, 0.4)
    trio = ('LightBladeRed', 'HotSpark', 'LightBladeGreen')
    p.cano([(2.6, 4.96, 0), (2.6, 4.72, 0)], 0.025, 'SteelGrayDark', 8, em='d')
    caixaFoco(p, 2.6, 3.92, 0, trio, (0, 2)[i])
    caixaFoco(p, 0, 2.5, 0.17, trio, (0, 2)[i])
    for y in (2.65, 3.2): p.bloco(-0.05, y, 0.03, 0.05, y + 0.05, 0.1, 'SteelGrayDark', em='d')
    p.bloco(-0.09, 1.05, 0.055, 0.09, 1.38, 0.13, 'MechaYellow', 0.012, em='d')
    p.torno([(0.035, 0.128), (0.03, 0.145)], claro, 12, (0, 1.15, 0), 'z', em='d')
    p.texto('PARE', (0, 1.3, 0.1355), 0.045, 'ClothBlack', em='d')


@cid('orelhao', 1.07, 1.03, 2.18, 'telefone público de concha; entra por +z', solido=[(-0.08, 0, -0.3, 0.08, 2.0, -0.1), (-0.5, 1.2, -0.5, 0.5, 2.15, -0.25)], frente=0.7, fora=True, variantes=2)
def orelhao(p, rng, i):
    cor, dentro = (('JumpOrange', 'PlasterOchre'), ('ClothBlue', 'PlasterSky'))[i]
    p.torno([(0.15, 0), (0.15, 0.03), (0.07, 0.07)], 'MetalDark', 12, (0, 0, -0.2))
    p.cano([(0, 0, -0.2), (0, 1.6, -0.2)], 0.05, 'SteelGrayLight', 10)
    n, m = 9, 14
    linhas = []
    for q in range(n + 1):
        t = q / n
        fi = math.radians(-32 + 122 * t)
        y = 1.5 + math.sin(fi) * 0.66
        r = math.cos(fi) * 0.53 + 0.004
        abre = 124 if t < 0.62 else 124 + 56 * ((t - 0.62) / 0.38) ** 0.7
        linhas.append([(math.sin(math.radians(a)) * r, y, -math.cos(math.radians(a)) * r * 1.02 + 0.03) for a in [(-abre + 2 * abre * s / m) for s in range(m + 1)]])
    p.folha(linhas, cor, 0.03, avesso=dentro)
    frente = [l[0] for l in linhas] + [l[-1] for l in reversed(linhas[:-1])]
    p.cano([(x, y, z) for x, y, z in frente], 0.018, dentro, 6)
    p.bloco(-0.15, 1.12, -0.33, 0.15, 1.66, -0.14, 'SteelGrayDark', 0.02)
    p.bloco(-0.13, 1.32, -0.145, 0.13, 1.63, -0.125, 'ClothNavy', 0.008, em='d')
    for a in range(3):
        for c in range(4): p.bloco(0.02 + a * 0.032, 1.36 + c * 0.034, -0.127, 0.044 + a * 0.032, 1.384 + c * 0.034, -0.117, claro, em='d')
    p.bloco(-0.03, 1.55, -0.127, 0.1, 1.6, -0.119, 'ToxicDark', em='d')
    for y in (1.38, 1.58): p.torno([(0.032, -0.125), (0.034, -0.09), (0.028, -0.075)], 'ClothBlack', 10, (-0.08, y, 0), 'z', em='d')
    p.bloco(-0.1, 1.38, -0.083, -0.06, 1.58, -0.05, 'ClothBlack', 0.01, em='d')
    p.cano([(-0.08, 1.36, -0.08), (-0.1, 1.05, -0.02), (0.02, 0.98, -0.05), (0.03, 1.13, -0.15)], 0.008, inox, 6, 0.08, em='d')
    p.bloco(-0.17, 1.09, -0.2, 0.17, 1.115, 0.0, 'SteelGrayDark', 0.006)


@cid('banco_cidade', 1.64, 0.63, 0.89, 'banco de praça de ripa e ferro', frente=0.5, fora=True, variantes=2)
def bancoCidade(p, rng, i):
    ferro_, ripa = (('TrinitMid', 'WoodLight'), ('ClothBlack', 'PlasterWhite'))[i]
    for x in (-0.72, 0.72):
        p.cano([(x, 0.02, 0.27), (x, 0.4, 0.22), (x, 0.42, -0.14), (x, 0.88, -0.3)], 0.024, ferro_, 8, 0.07)
        p.cano([(x, 0.4, -0.08), (x, 0.02, -0.28)], 0.024, ferro_, 8)
        p.cano([(x, 0.4, 0.2), (x, 0.63, 0.24), (x, 0.64, -0.2)], 0.018, ferro_, 8, 0.08)
        for z in (0.27, -0.28): p.torno([(0.04, 0), (0.035, 0.03)], ferro_, 8, (x, 0, z))
    for q in range(4): p.bloco(-0.82, 0.43, -0.12 + q * 0.093, 0.82, 0.462, -0.04 + q * 0.093, ripa, 0.007)
    for q in range(3):
        y = 0.56 + q * 0.115
        p.barra((-0.82, y, -0.178 - q * 0.039), (0.82, y, -0.178 - q * 0.039), 0.028, 0.085, ripa, 0.007, giro=0)


@fino('lixeira_rua', 0.44, 0.46, 1.15, 'lixeira de calçada em poste, com tampa em arco', fora=True, variantes=3)
def lixeiraRua(p, rng, i):
    cor, esc = (('JumpOrange', 'BruteDark'), ('PineMid', 'PineDark'), ('BossReserved07', 'BossReserved02'))[i]
    m = 'SteelGrayDark'
    p.torno([(0.085, 0), (0.085, 0.012), (0.05, 0.022), (0.036, 0.05), (0.03, 0.06)], m, 18, (0, 0, -0.185))
    for k in range(4): p.torno([(0.01, 0.012), (0.01, 0.02), (0.005, 0.023)], 'SteelGrayLight', 6, (math.cos(k * math.tau / 4 + 0.78) * 0.067, 0, -0.185 + math.sin(k * math.tau / 4 + 0.78) * 0.067), em='d')
    p.cano([(0, 0.03, -0.185), (0, 1.11, -0.185)], 0.027, m, 14)
    p.torno([(0.032, 1.1), (0.036, 1.112), (0.03, 1.13), (0.012, 1.145), (0.002, 1.148)], m, 14, (0, 0, -0.185))
    f = lambda y, w, d, r=0.07: [(u, y, 0.02 + v) for u, v in cantosFina(w, d, r, 4)]
    p.aneis([f(0.4, 0.27, 0.21), f(0.408, 0.3, 0.24), f(0.43, 0.315, 0.25), f(0.5, 0.33, 0.265), f(0.51, 0.342, 0.277), f(0.53, 0.344, 0.279), f(0.54, 0.336, 0.271), f(0.8, 0.372, 0.302), f(0.81, 0.384, 0.314), f(0.83, 0.386, 0.316), f(0.84, 0.378, 0.308), f(0.875, 0.384, 0.312), f(0.88, 0.41, 0.34), f(0.9, 0.412, 0.342), f(0.905, 0.38, 0.31), f(0.895, 0.36, 0.29), f(0.6, 0.31, 0.245)], lambda q, k: 'DeepBlack' if q > 14 else esc if q in (4, 5, 8, 9, 11, 12, 13) else cor)
    for s in (-1, 1): varreFina(p, [(s * 0.185, 0.87, 0.02), (s * 0.187, 0.98, 0.02)], 0.17, 0.014, esc, (0, 0, 1))
    n = 12
    p.folha([[(math.cos(math.pi * k / n) * 0.196, 0.975 + math.sin(math.pi * k / n) * 0.1, 0.02 + z) for k in range(n + 1)] for z in (-0.165, 0.165)][::-1], cor, 0.014)
    for z in (-0.165, 0.165): p.cano([(math.cos(math.pi * k / n) * 0.19, 0.97 + math.sin(math.pi * k / n) * 0.1, 0.02 + z) for k in range(n + 1)], 0.009, esc, 7)
    p.folha([[(math.cos(math.pi * k / n) * 0.19 * e, 0.972 + math.sin(math.pi * k / n) * 0.095 * e, -0.138) for k in range(n + 1)] for e in (1.0, 0.05)], cor, 0.01)
    for y in (0.56, 0.8):
        p.torno([(0.031, y - 0.016), (0.034, y - 0.012), (0.034, y + 0.012), (0.031, y + 0.016)], 'SteelGrayLight', 14, (0, 0, -0.185))
        p.bloco(-0.03, y - 0.014, -0.165, 0.03, y + 0.014, -0.1, 'SteelGrayLight', 0.005)
    p.bloco(-0.085, 0.6, 0.155, 0.085, 0.76, 0.1735 + 0.005, 'EyeWhite', 0.008)
    p.texto('LIXO', (0, 0.715, 0.1795), 0.045, cor, largura=0.13, em='d')
    for k in range(3):
        a = math.radians(90 + 120 * k)
        c, s_ = math.cos(a), math.sin(a)
        p.face([(c * 0.03 + s_ * 0.02, 0.65 + s_ * 0.03 - c * 0.02, 0.1795), (c * 0.036, 0.65 + s_ * 0.036, 0.1795), (c * 0.03 - s_ * 0.02, 0.65 + s_ * 0.03 + c * 0.02, 0.1795), (c * 0.012 - s_ * 0.01, 0.65 + s_ * 0.012 + c * 0.01, 0.1795)], cor, 'd')
    p.bola((0.05, 0.885, 0.05), (0.09, 0.05, 0.07), 'Bone', 1, treme=0.14)
    p.torno([(0.027, 0.86), (0.03, 0.865), (0.03, 0.955), (0.026, 0.96)], 'CrabShell', 12, (-0.09, 0, 0.04))


@cid('hidrante', 0.42, 0.39, 0.76, 'hidrante de calçada', fora=True, variantes=2)
def hidrante(p, rng, i):
    cor, tampa = (('ClothRed', 'EyeWhite'), ('MechaYellow', 'ClothRed'))[i]
    p.torno([(0.17, 0), (0.17, 0.035), (0.115, 0.045), (0.105, 0.09), (0.105, 0.52), (0.14, 0.53), (0.14, 0.565), (0.115, 0.575), (0.105, 0.64), (0.06, 0.7), (0.03, 0.715)], lambda q, s: tampa if q > 6 else cor, 14)
    p.torno([(0.03, 0.71), (0.03, 0.755)], cor, 5)
    for a in range(6): p.torno([(0.014, 0.03), (0.012, 0.055)], 'MetalDark', 6, (math.cos(a * math.pi / 3) * 0.145, 0, math.sin(a * math.pi / 3) * 0.145), em='d')
    for s, r, y in ((-1, 0.05, 0.42), (1, 0.05, 0.42)):
        p.torno([(r, s * 0.09), (r, s * 0.15), (r + 0.016, s * 0.152), (r + 0.016, s * 0.185), (0.022, s * 0.187), (0.02, s * 0.21)], lambda q, w: tampa if q > 1 else cor, 10, (0, y, 0), 'x')
    p.torno([(0.066, 0.09), (0.066, 0.145), (0.085, 0.147), (0.085, 0.185), (0.025, 0.187), (0.022, 0.215)], lambda q, w: tampa if q > 1 else cor, 12, (0, 0.36, 0), 'z')
    p.cano([(0.06, 0.4, 0.18), (0.1, 0.52, 0.15), (0.09, 0.56, 0.1)], 0.006, 'MetalLight', 5, em='d')


def coqueiro(p, x, y, z, h, seed, inclina=0.6, folhas=14):
    rng = random.Random(seed)
    a = rng.uniform(0, math.tau)
    curva = lambda t: (x + math.cos(a) * inclina * t * t, y + h * t, z + math.sin(a) * inclina * t * t)
    n = 11
    pts, raios = [], []
    for q in range(n + 1):
        t = q / n
        r = 0.17 - 0.07 * t + (0.07 if q == 0 else 0)
        pts.append(curva(t))
        raios.append(r)
        if q < n:
            pts.append(curva(t + 0.72 / n))
            raios.append(r * 0.86)
    p.aneis([[(c[0] + math.cos(math.tau * s / 9) * r, c[1], c[2] + math.sin(math.tau * s / 9) * r) for s in range(9)] for c, r in zip(pts, raios)], lambda q, s: 'DeadWood' if q % 2 == 0 else 'BarkLight')
    tx, ty, tz = curva(1.0)
    for q in range(6):
        b = math.tau * q / 6 + 0.4
        p.bola((tx + math.cos(b) * 0.17, ty - 0.12 - 0.05 * (q % 2), tz + math.sin(b) * 0.17), (0.11, 0.13, 0.11), ('PalmLeaf', 'BarkLight', 'GrassDark')[q % 3], 1)
    for q in range(folhas):
        b = math.tau * q / folhas + rng.uniform(-0.15, 0.15)
        sobe, comp = (0.85, 0.35, 0.6)[q % 3] + rng.uniform(-0.1, 0.1), rng.uniform(1.75, 2.2)
        c, s = math.cos(b), math.sin(b)
        linhas = []
        m = 16
        for k in range(m + 1):
            t = k / m
            u, v = comp * (t - 0.12 * t * t), sobe * t * 1.5 - 1.75 * t * t
            l = (0.04 + 0.27 * math.sin(math.pi * min(1, t * 0.92 + 0.06)) ** 0.7) * (1.0 if k % 2 else 0.42) if k < m else 0.02
            cai = 0.45 * l
            linhas.append([(tx + c * u - s * l * e, ty + v - abs(e) * cai - (0.05 if k % 2 else 0) * abs(e), tz + s * u + c * l * e) for e in (-1, 0, 1)])
        p.folha(linhas, ('PalmLeaf', 'JungleGrass', 'PalmLeaf', 'GrassDark')[q % 4], 0.012, liso=False)


@cid('canteiro_coqueiro', 4.76, 4.99, 6.82, 'canteiro de alvenaria com coqueiro de 5 m e flores', solido=[(-0.8, 0, -0.8, 0.8, 0.5, 0.8), (-0.2, 0.4, -0.2, 0.2, 3.4, 0.2)], pegada=(-0.85, 0, -0.85, 0.85, 4.6, 0.85), centra='', fora=True, variantes=3)
def canteiroCoqueiro(p, rng, i):
    fm.livre(p)
    volta_ = lambda f: [(u * f, v * f) for u, v in redondo(1.6, 1.6, 0.34, 5)]
    anel = lambda f, y: [(u, y, v) for u, v in volta_(f)]
    p.aneis([anel(1.0, 0), anel(1.0, 0.09), anel(0.965, 0.11), anel(0.965, 0.345), anel(1.0, 0.362), anel(1.035, 0.38), anel(1.035, 0.44), anel(1.015, 0.46), anel(0.86, 0.46), anel(0.84, 0.44), anel(0.835, 0.32)], lambda q, s: ('ConcreteDark', 'ConcreteDark', 'PlasterWhite', 'PlasterWhite')[q] if q < 4 else 'Concrete', (True, False), True)
    fm.canteiro_de(p, volta_(0.845), ('tropical', 'praca', 'resort')[i], None, y=0.36, semente=3 + i, cheio=1.3, livre=((0, 0, 0.3),))
    fm.coqueiroDe(p, 4.7 + i * 0.3, 0.45, 60 + i * 110, 90 + i, 12, 2.15, 8, 6, 0, y=0.4, r=0.15, aneis_=9)


coresConteiner = ('BossReserved05', 'CopperWorn', 'Verdigris', 'DrillPaint')


@refaz('conteiner_fechado', 2.46, 6.15, 2.59, 'contêiner de 6 m; comprido em z, portas em +z', fora=True, variantes=4, centra='')
def conteinerFechado(p, rng, i):
    with p.frame(0, 0, 0, -90): conteinerCaixa(p, ('BossReserved07', 'HullRed', 'TrinitMid', 'JumpOrange')[i], ('MARÉ SUL', 'ROTA 9', 'ATLÂNTIDA', 'CARGA LESTE')[i], numero=i + 11)


@cid('conteiner_aberto', 4.57, 6.53, 2.60, 'contêiner em que se entra; portas abertas em +z', centra='', fora=True, variantes=4, solido=[(-1.22, 0, -3.0, -1.1, 2.59, 3.0), (1.1, 0, -3.0, 1.22, 2.59, 3.0), (-1.22, 0, -3.0, 1.22, 2.59, -2.88), (-1.22, 2.47, -3.0, 1.22, 2.59, 3.0), (-1.2, 0, -3.0, 1.2, 0.165, 3.0), (-2.28, 0.17, 3.0, -1.2, 2.45, 3.24), (1.2, 0.17, 3.0, 2.28, 2.45, 3.24)])
def conteinerAberto(p, rng, i):
    ZM_patio.container.desenha(p, rng, cor=coresConteiner[i], portas=(172, 172), texto='')
    cor = coresConteiner[i]
    for s in (-1, 1):
        with p.frame(s * 1.15, 0.17, 3.03, s * 172):
            meio = -s * 0.565
            for q in range(6): p.bloco(meio - 0.5, 0.18 + q * 0.38, -0.082, meio + 0.5, 0.3 + q * 0.38, -0.048, cor, 0.012, em='d')
            for u in (-0.53, 0.53): p.bloco(meio + u - 0.03, 0.05, -0.078, meio + u + 0.03, 2.24, -0.046, 'MetalDark', em='d')


@cid('amarrador', 0.67, 0.68, 0.65, 'cabeço de amarração do cais, com cabo', fora=True)
def amarrador(p, rng, i):
    p.torno([(0.34, 0), (0.34, 0.05), (0.21, 0.09), (0.17, 0.16), (0.16, 0.42), (0.2, 0.47), (0.27, 0.5), (0.27, 0.57), (0.22, 0.62), (0.05, 0.65)], lambda q, s: 'MechaYellow' if q > 5 else 'MetalDark', 14)
    for a in range(6): p.torno([(0.025, 0.045), (0.022, 0.075)], 'Rust', 6, (math.cos(a * math.pi / 3) * 0.28, 0, math.sin(a * math.pi / 3) * 0.28), em='d')
    for q in range(3): p.cano([(math.cos(math.tau * s / 14) * (0.2 + 0.01 * q), 0.2 + q * 0.055, math.sin(math.tau * s / 14) * (0.2 + 0.01 * q)) for s in range(14)], 0.028, 'Rope', 6, fechado=True)


grupos = {'rua_a': ['poste_luz', 'semaforo', 'orelhao', 'banco_cidade', 'lixeira_rua', 'hidrante', 'amarrador'], 'rua_b': ['canteiro_coqueiro', 'conteiner_fechado', 'conteiner_aberto']}


@refaz('caixa_correio', 0.50, 0.49, 1.15, 'caixa de correio de calçada com boca, porta e pés', fora=True, variantes=2)
def caixaCorreio(p, rng, i):
    with p.frame(0, 0, 0, 0, 0, 0, 0.86):
        cor, escura = (('MechaYellow', 'BossReserved02'), ('BossReserved07', 'BossReserved02'))[i]
        for s in (-1, 1):
            for z in (-0.16, 0.16):
                p.bloco(s * 0.2 - 0.03, 0.0, z - 0.03, s * 0.2 + 0.03, 0.2, z + 0.03, 'SteelGrayDark', 0.006)
                p.bloco(s * 0.2 - 0.05, 0, z - 0.05, s * 0.2 + 0.05, 0.015, z + 0.05, 'SteelGrayDark')
        n = 12
        arco = lambda x, e: [(x, 0.19 + e, 0.24 - e), (x, 1.05, 0.24 - e)] + [(x, 1.05 + math.sin(math.pi * q / n) * (0.27 - e), math.cos(math.pi * q / n) * (0.24 - e)) for q in range(1, n)] + [(x, 1.05, -0.24 + e), (x, 0.19 + e, -0.24 + e)]
        p.aneis([arco(-0.29, 0.02), arco(-0.27, 0), arco(0.27, 0), arco(0.29, 0.02)], cor)
        for s in (-1, 1): p.aneis([arco(s * 0.262, -0.008), arco(s * 0.282, -0.008)], 'DrillPaint')
        p.bloco(-0.215, 1.0, 0.232, 0.215, 1.1, 0.246, 'DeepBlack')
        p.prisma([(0.236, 1.1), (0.31, 1.06), (0.316, 1.07), (0.246, 1.122), (0.236, 1.122)], 'x', -0.225, 0.225, escura)
        for s in (-1, 1): p.prisma([(0.236, 1.0), (0.25, 1.0), (0.312, 1.062), (0.24, 1.11)], 'x', s * 0.22 - 0.006, s * 0.22 + 0.006, escura)
        p.bloco(-0.225, 0.975, 0.236, 0.225, 1.0, 0.262, escura, 0.0)
        chapaR(p, 0, 0.84, 0.236, 0.42, 0.012, 0.16, 0.02, escura, 0.003, 2, eixo='z', liso=False)
        p.texto('CARTAS', (0, 0.84, 0.25), 0.075, 'EyeWhite', largura=0.31)
        chapaR(p, 0, 0.48, 0.236, 0.42, 0.016, 0.48, 0.02, cor, 0.005, 2, eixo='z')
        chapaR(p, 0, 0.6, 0.25, 0.22, 0.006, 0.12, 0.01, 'EyeWhite', 0.001, 1, 'd', 'z', False)
        for q in range(3): p.bloco(-0.085, 0.575 + q * 0.025, 0.2555, 0.085 - q * 0.02, 0.583 + q * 0.025, 0.2585, 'StoneDust', em='d')
        p.torno([(0.018, 0), (0.018, 0.008), (0.012, 0.01)], 'Brass', 12, (-0.17, 0.48, 0.25), 'z')
        for y in (0.32, 0.64): dobradica(p, 0.212, y, 0.244, 'SteelGrayDark', 0.07, 0.01)


@cid('ponto_onibus', 3.40, 1.61, 2.52, 'abrigo de ônibus com banco e cartaz', solido=[(-1.6, 0, -0.65, 1.6, 2.3, -0.55), (-1.6, 0, -0.55, -1.5, 2.3, 0.4), (-1.0, 0, -0.5, 0.9, 0.48, -0.1)], centra='', fora=True, frente=0.8, variantes=2)
def pontoOnibus(p, rng, i):
    cor = ('ClothBlue', 'JumpOrange')[i]
    for x in (-1.55, 1.55):
        for z in (-0.6, 0.55 if x > 0 else 0.4): p.cano([(x, 0, z), (x, 2.32, z)], 0.035, 'SteelGrayDark', 8)
    p.bloco(-1.53, 0.35, -0.612, 1.53, 1.1, -0.588, cor)
    p.bloco(-1.53, 1.14, -0.604, 1.53, 2.0, -0.596, 'Glass', em='v')
    for y in (0.33, 1.1, 2.0): p.bloco(-1.55, y, -0.62, 1.55, y + 0.045, -0.58, 'SteelGrayDark')
    p.bloco(-1.575, 0.35, -0.58, -1.525, 1.95, 0.38, 'SteelGrayDark', 0.008)
    for s in (-1, 1): p.bloco(min(-1.55 + s * 0.022, -1.55 + s * 0.034), 0.45, -0.5, max(-1.55 + s * 0.022, -1.55 + s * 0.034), 1.85, 0.3, 'PlasterSky')
    with p.frame(-1.514, 0, -0.1, 90):
        p.torno([(0.17, 0), (0.17, 0.008)], 'MechaYellow', 20, (0, 1.4, 0), 'z', em='d')
        p.prisma([(-0.4, 0.45), (0.4, 0.45), (0.4, 0.8), (0.1, 0.95), (-0.15, 0.82), (-0.4, 0.92)], 'z', 0, 0.007, 'AirlinerTeal', em='d')
        p.texto('VERÃO NA ORLA', (0, 1.72, 0.0045), 0.1, 'ClothRed', em='d', largura=0.7)
    laj = [(-0.72, 2.28), (-0.72, 2.34), (0.0, 2.46), (0.78, 2.36), (0.78, 2.3), (0.0, 2.38)]
    p.prisma(laj, 'x', -1.7, 1.7, cor)
    p.bloco(-1.6, 2.24, 0.52, 1.6, 2.3, 0.58, 'SteelGrayDark')
    p.bloco(-0.45, 2.32, 0.76, 0.45, 2.52, 0.8, claro, 0.006, em='d')
    p.texto('ÔNIBUS', (0, 2.42, 0.8035), 0.12, cor, em='d')
    for x in (-0.85, 0.75): p.bloco(x - 0.03, 0, -0.42, x + 0.03, 0.42, -0.14, 'SteelGrayDark', 0.008)
    for q in range(4): p.bloco(-1.0, 0.42, -0.49 + q * 0.1, 0.9, 0.46, -0.41 + q * 0.1, 'WoodLight', 0.008)
    p.bloco(1.5, 1.2, 0.5, 1.6, 1.75, 0.6, claro, 0.006, em='d')


@cid('banca_jornal', 2.80, 2.05, 2.84, 'banca de jornal com revistas; balcão em +z', solido=[(-1.3, 0, -0.9, 1.3, 2.5, 0.3), (-1.3, 0, 0.3, 1.3, 0.95, 0.75)], centra='', fora=True, frente=0.8, variantes=2)
def bancaJornal(p, rng, i):
    cor, esc = (('TrinitMid', 'PineDark'), ('ClothRed', 'TimberRedDark'))[i]
    p.bloco(-1.3, 0, -0.9, 1.3, 0.12, 0.75, 'Concrete', 0.012)
    p.bloco(-1.27, 0.12, -0.87, 1.27, 2.5, -0.8, cor, 0.01)
    for s in (-1, 1): p.bloco(min(s * 1.2, s * 1.27), 0.12, -0.8, max(s * 1.2, s * 1.27), 2.5, 0.3, cor, 0.01)
    p.bloco(-1.2, 0.12, -0.8, 1.2, 0.9, 0.3, 'WoodDark')
    p.bloco(-1.2, 0.9, -0.78, 1.2, 2.45, -0.4, 'ClothBlack')
    p.prisma([(0.28, 0.12), (0.72, 0.12), (0.72, 0.62), (0.28, 0.95)], 'x', -1.27, 1.27, esc)
    p.prisma([(-0.95, 2.48), (0.98, 2.48), (0.98, 2.56), (0.2, 2.76), (-0.95, 2.62)], 'x', -1.4, 1.4, cor, encolhe=0.015)
    p.bloco(-1.0, 2.5, 0.96, 1.0, 2.84, 1.02, claro, 0.01)
    p.texto('BANCA DO ZECA' if not i else 'BANCA CENTRAL', (0, 2.67, 1.0235), 0.18, 'ClothRed' if not i else 'ClothNavy', em='d', largura=1.8)
    cores = ('ClothRed', 'PlasterSky', 'MechaYellow', 'BlossomPink', 'AirlinerTeal', 'JumpOrange', claro, 'PlasterMint')
    def capa(x, y, z, c, w=0.2, h=0.27):
        p.bloco(x - w / 2, y, z, x + w / 2, y + h, z + 0.012, c, em='d')
        p.bloco(x - w * 0.4, y + h * 0.76, z + 0.01, x + w * 0.4, y + h * 0.92, z + 0.0165, claro if c != claro else 'ClothRed', em='d')
        p.torno([(w * 0.24, z + 0.01), (w * 0.24, z + 0.017)], 'PlasterPeach' if c != 'PlasterPeach' else 'WoodDark', 10, (x, y + h * 0.4, 0), 'z', em='d')
    for a in range(10):
        for c in range(3): capa(-1.05 + a * 0.234, 1.1 + c * 0.42, -0.398, cores[(a * 3 + c * 5) % 8])
    for c in range(3): p.bloco(-1.19, 1.07 + c * 0.42, -0.4, 1.19, 1.09 + c * 0.42, -0.36, inox, em='d')
    with p.frame(0, 0.625, 0.722, 0, -53.2):
        for a in range(8):
            for c in range(2): capa(-1.05 + a * 0.3, 0.03 if c == 0 else 0.29, 0.0, cores[(a * 5 + c * 3) % 8], 0.24, 0.23)
    for s in (-1, 1):
        p.bloco(min(s * 1.27, s * 1.29), 0.9, -0.6, max(s * 1.27, s * 1.29), 2.1, 0.15, claro, em='d')


@cid('coreto', 6.01, 7.04, 5.85, 'coreto de praça de 6 m; sobe-se por +z', solido=[(-2.05, 0, -2.05, 2.05, 0.6, 2.05), (-2.85, 0, -1.15, 2.85, 0.6, 1.15), (-1.15, 0, -2.85, 1.15, 0.6, 2.85), (-0.85, 0, 2.8, 0.85, 0.4, 3.15), (-0.85, 0, 3.1, 0.85, 0.2, 3.5)], centra='', fora=True, luz=(0, 3.3, 0))
def coreto(p, rng, i):
    n = 8
    oct_ = lambda r, y, g=0.5: [(math.cos(math.tau * (q + g) / n) * r, y, math.sin(math.tau * (q + g) / n) * r) for q in range(n)]
    p.aneis([oct_(3.0, 0), oct_(3.0, 0.5), oct_(3.1, 0.52), oct_(3.1, 0.6)], lambda q, s: 'PlasterWhite' if q == 0 else 'Concrete')
    p.aneis([oct_(2.9, 0.58), oct_(2.9, 0.612)], 'FloorTile', (False, True))
    p.aneis([oct_(3.012, 0.0), oct_(3.012, 0.14)], 'TrinitMid', em='d')
    for x0, z0, h in ((2.8, 3.17, 0.4), (3.1, 3.52, 0.2)): p.bloco(-0.85, 0, x0, 0.85, h, z0, 'Concrete', 0.012)
    pts = oct_(2.72, 0.61)
    for q, (x, y, z) in enumerate(pts):
        p.torno([(0.11, 0.6), (0.11, 0.72), (0.06, 0.76), (0.055, 2.0), (0.05, 3.2), (0.09, 3.3), (0.1, 3.4)], claro, 10, (x, 0, z))
        x1, _, z1 = pts[(q + 1) % n]
        frente_ = z > 2 and z1 > 2
        if not frente_:
            for yy, e in ((1.45, 0.05), (0.8, 0.035)): p.barra((x, yy, z), (x1, yy, z1), e, 0.05, 'TrinitMid', 0.006)
            for t in range(1, 12):
                u = t / 12
                p.cano([(x + (x1 - x) * u, 0.8, z + (z1 - z) * u), (x + (x1 - x) * u, 1.45, z + (z1 - z) * u)], 0.011, 'TrinitMid', 5, em='d')
        for s, (a, c) in enumerate((((x, z), (x1, z1)), ((x1, z1), (x, z)))):
            arc = [(a[0] + (c[0] - a[0]) * 0.5 * (1 - math.cos(math.pi / 2 * t / 5)), 2.95 + 0.38 * math.sin(math.pi / 2 * t / 5), a[1] + (c[1] - a[1]) * 0.5 * (1 - math.cos(math.pi / 2 * t / 5))) for t in range(6)]
            p.cano(arc, 0.018, claro, 5, em='d')
        p.barra((x, 3.38, z), (x1, 3.38, z1), 0.1, 0.12, claro, 0.01)
    fora_, dentro = [oct_(3.25, 3.4), oct_(3.25, 3.48), oct_(2.0, 4.15), oct_(0.7, 4.6), oct_(0.45, 4.95)], [oct_(0.4, 4.88), oct_(0.68, 4.52), oct_(1.98, 4.05), oct_(3.1, 3.4)]
    p.aneis(fora_ + dentro, lambda q, s: ('RoofTile' if s % 2 else 'RoofTileDark') if q in (1, 2, 3) else claro, (False, False))
    p.aneis([oct_(3.1, 3.4), oct_(3.25, 3.4)], claro, (False, False))
    p.aneis([oct_(0.46, 4.86), oct_(0.52, 4.95), oct_(0.3, 5.25), oct_(0.05, 5.4)], 'TrinitMid')
    p.torno([(0.03, 5.38), (0.07, 5.5), (0.02, 5.6), (0.004, 5.85)], 'Brass', 10)
    p.cano([(0, 4.9, 0), (0, 3.55, 0)], 0.012, 'MetalDark', 5, em='d')
    p.torno([(0.05, 3.56), (0.17, 3.46), (0.19, 3.33), (0.12, 3.2), (0.03, 3.17)], 'HotSpark', 14, em='g')


@cid('bueiro', 0.86, 0.86, 0.03, 'tampa de ferro no asfalto', solido=None, fora=True)
def bueiro(p, rng, i):
    p.torno([(0.43, 0), (0.43, 0.012), (0.37, 0.014)], 'MetalDark', 22)
    p.torno([(0.36, 0.008), (0.36, 0.02)], 'MetalPlateDark', 22)
    for q in range(-3, 4):
        l = math.sqrt(0.33 ** 2 - (q * 0.085) ** 2)
        for t in range(-3, 4):
            if abs(t * 0.095) < l - 0.03: p.bloco(t * 0.095 - 0.028, 0.018, q * 0.085 - 0.022, t * 0.095 + 0.028, 0.027, q * 0.085 + 0.022, 'MetalDark', em='d')


@cid('boca_lobo', 1.00, 0.50, 0.02, 'grelha de rua encostada na calçada', solido=None, fora=True)
def bocaLobo(p, rng, i):
    for x0, z0, x1, z1 in ((-0.5, -0.25, 0.5, -0.19), (-0.5, 0.19, 0.5, 0.25), (-0.5, -0.19, -0.44, 0.19), (0.44, -0.19, 0.5, 0.19)): p.bloco(x0, 0, z0, x1, 0.02, z1, 'MetalDark')
    p.bloco(-0.44, 0, -0.19, 0.44, 0.004, 0.19, 'Black')
    for q in range(13): p.bloco(-0.41 + q * 0.0675, 0.002, -0.19, -0.385 + q * 0.0675, 0.016, 0.19, 'MetalPlateDark')


def trelica(p, a, c, l, r=0.05, cor='MechaYellow', vaos=8, fina='BrassDark', afina=1.0, em='k'):
    a, c = Vector(a), Vector(c)
    d = (c - a).normalized()
    u = d.cross(Vector((0, 1, 0)) if abs(d.y) < 0.95 else Vector((0, 0, 1))).normalized()
    v = d.cross(u)
    canto = lambda t, s, e: a.lerp(c, t) + (u * s + v * e) * (l / 2 * (1 + (afina - 1) * t))
    q4 = ((-1, -1), (1, -1), (1, 1), (-1, 1))
    for s, e in q4: p.cano([canto(0, s, e), canto(1, s, e)], r, cor, 6, em=em)
    for t in range(vaos):
        for k in range(4):
            (s0, e0), (s1, e1) = q4[k], q4[(k + 1) % 4]
            if t % 2: s0, e0, s1, e1 = s1, e1, s0, e0
            p.cano([canto(t / vaos, s0, e0), canto((t + 1) / vaos, s1, e1)], r * 0.5, cor, 4, em='d')


@cid('guindaste_cais', 6.81, 28.47, 21.20, 'guindaste de pórtico, 23 m de alto; lança para +z; carro passa por baixo', solido=[(sx * 3.0 - 0.45, 0, sz * 3.0 - 0.45, sx * 3.0 + 0.45, 5.2, sz * 3.0 + 0.45) for sx in (-1, 1) for sz in (-1, 1)] + [(-3.4, 5.2, -3.4, 3.4, 6.0, 3.4), (-1.7, 6.0, -3.6, 1.7, 9.8, 1.7)], pegada=(-3.6, 0, -3.6, 3.6, 5.2, 3.6), centra='', fora=True, luz=(0, 7.6, 2.4))
def guindasteCais(p, rng, i):
    am, esc = 'MechaYellow', 'BrassDark'
    for sx in (-1, 1):
        p.bloco(sx * 3.0 - 0.22, 0.0, -4.3, sx * 3.0 + 0.22, 0.06, 4.3, 'MetalDark')
        for sz in (-1, 1):
            x, z = sx * 3.0, sz * 3.0
            p.bloco(x - 0.35, 0.32, z - 0.75, x + 0.35, 0.95, z + 0.75, 'MetalPlateDark', 0.03)
            for t in (-0.42, 0.42): p.torno([(0.26, -0.16), (0.3, -0.14), (0.3, 0.14), (0.26, 0.16)], 'MetalDark', 16, (x, 0.36, z + t), 'x')
            p.barra((x, 0.9, z), (x * 0.86, 5.3, z * 0.86), 0.62, 0.62, am, 0.04)
        p.barra((sx * 2.9, 1.6, -2.8), (sx * 2.9, 1.6, 2.8), 0.3, 0.35, am, 0.03)
        p.barra((sx * 2.88, 1.7, -2.7), (sx * 2.7, 5.1, 0), 0.16, 0.16, esc, 0.02)
        p.barra((sx * 2.88, 1.7, 2.7), (sx * 2.7, 5.1, 0), 0.16, 0.16, esc, 0.02)
    p.bloco(-3.2, 5.2, -3.2, 3.2, 5.9, 3.2, am, 0.06)
    for s in (-1, 1):
        for q in range(12): p.prisma([(-3.0 + q * 0.5, 5.3), (-2.78 + q * 0.5, 5.3), (-2.58 + q * 0.5, 5.8), (-2.8 + q * 0.5, 5.8)], 'z', *sorted((s * 3.195, s * 3.212)), 'ClothBlack', em='d')
    for a, c in (((-3.1, -3.1), (3.1, -3.1)), ((3.1, -3.1), (3.1, 3.1)), ((3.1, 3.1), (-3.1, 3.1)), ((-3.1, 3.1), (-3.1, -3.1))):
        for y in (6.45, 6.95): p.barra((a[0], y, a[1]), (c[0], y, c[1]), 0.05, 0.05, am, em='d')
        for t in range(5): p.cano([(a[0] + (c[0] - a[0]) * t / 5, 5.85, a[1] + (c[1] - a[1]) * t / 5), (a[0] + (c[0] - a[0]) * t / 5, 6.95, a[1] + (c[1] - a[1]) * t / 5)], 0.03, am, 5, em='d')
    p.torno([(1.5, 5.88), (1.5, 6.05), (1.3, 6.1), (1.3, 6.35), (1.6, 6.4), (1.6, 6.55)], 'MetalDark', 24)
    p.bloco(-1.5, 6.5, -3.4, 1.5, 6.8, 1.5, 'MetalPlateDark', 0.03)
    p.bloco(-1.4, 6.8, -3.3, 1.4, 9.0, -0.3, am, 0.06)
    for s in (-1, 1):
        for q in range(6): p.bloco(min(s * 1.39, s * 1.42), 7.3 + q * 0.2, -2.9, max(s * 1.39, s * 1.42), 7.42 + q * 0.2, -1.5, esc, em='d')
        with p.frame(s * 1.405, 8.0, -0.9, s * 90): p.texto('03', (0, 0, 0.004), 0.7, 'ClothBlack', em='d')
    p.bloco(-1.3, 7.0, -3.75, 1.3, 8.4, -3.28, 'ConcreteDark', 0.04)
    p.bloco(-1.5, 6.8, -0.25, -0.1, 8.7, 1.6, claro, 0.05)
    p.bloco(-1.56, 8.68, -0.3, -0.04, 8.8, 1.72, 'ClothRed', 0.03)
    p.bloco(-1.38, 7.45, 1.595, -0.22, 8.5, 1.63, 'CharLens')
    p.bloco(-1.53, 7.45, 0.1, -1.495, 8.5, 1.4, 'CharLens')
    p.bloco(-0.105, 7.45, 0.1, -0.07, 8.5, 1.4, 'CharLens')
    for x in (-1.0, -0.6): p.bloco(x - 0.02, 7.45, 1.62, x + 0.02, 8.5, 1.65, claro, em='d')
    p.torno([(0.13, 1.62), (0.13, 1.68)], 'Flash', 12, (0.35, 7.2, 0), 'z', em='g')
    base, ponta = (0.75, 7.0, 1.3), (0.75, 20.5, 13.5)
    trelica(p, base, ponta, 1.05, 0.075, am, 14, esc, 0.5)
    trelica(p, (0, 8.9, -1.9), (0.3, 14.0, -1.6), 0.9, 0.07, am, 5, esc, 0.45)
    p.bloco(0.0, 13.85, -1.85, 0.6, 14.25, -1.35, 'MetalDark', 0.03)
    p.torno([(0.35, 0.68), (0.38, 0.7), (0.32, 0.75), (0.38, 0.8), (0.35, 0.82)], 'MetalDark', 18, (0, 20.7, 13.7), 'x')
    p.bloco(0.5, 20.3, 13.35, 0.62, 21.0, 13.95, am, 0.02)
    p.bloco(0.88, 20.3, 13.35, 1.0, 21.0, 13.95, am, 0.02)
    p.torno([(0.09, 21.0), (0.1, 21.1), (0.03, 21.2)], 'LightBladeRed', 10, (0.56, 0, 13.6), em='g')
    for x in (0.15, 0.45): p.cano([(x, 14.1, -1.6), (x + 0.45, 20.7, 13.4)], 0.025, 'MetalDark', 5)
    p.cano([(0.3, 14.1, -1.8), (0.3, 8.6, -3.2)], 0.03, 'MetalDark', 5)
    for z in (13.98, 14.06): p.cano([(0.75, 20.7, z), (0.75, 9.0, z)], 0.02, 'MetalDark', 5)
    p.bloco(0.5, 8.1, 13.82, 1.0, 9.05, 14.22, am, 0.05)
    for q in range(3): p.prisma([(0.52, 8.2 + q * 0.3), (0.98, 8.35 + q * 0.3), (0.98, 8.47 + q * 0.3), (0.52, 8.32 + q * 0.3)], 'z', 14.215, 14.235, 'ClothBlack', em='d')
    p.cano([(0.75, 8.15, 14.02), (0.75, 7.75, 14.02), (0.55, 7.5, 14.02), (0.6, 7.2, 14.02), (0.82, 7.12, 14.02), (1.0, 7.3, 14.02), (0.98, 7.5, 14.02)], [0.07, 0.08, 0.09, 0.1, 0.09, 0.07, 0.03], 'MetalDark', 8)
    for y in range(18): p.cano([(-3.02, 0.9 + y * 0.28, -3.44), (-2.68, 0.9 + y * 0.28, -3.44)], 0.018, claro, 5, em='d')
    for x in (-3.05, -2.65): p.cano([(x, 0.5, -3.44), (x, 6.9, -3.44)], 0.025, claro, 6, em='d')
    for y in (1.2, 3.2, 5.4): p.cano([(-2.85, y, -3.44), (-2.85, y, -3.0)], 0.03, claro, 5, em='d')


@cid('defensa_pneu', 1.68, 0.25, 1.11, 'pneus pendurados na beira do cais; topo 0,6 acima da base', onde='parede', solido=None, fora=True)
def defensaPneu(p, rng, i):
    for x, y in ((-0.42, 0.42), (0.42, 0.36)):
        p.laco([[(x + math.cos(math.tau * s / 20) * r, y + math.sin(math.tau * s / 20) * r, z) for s in range(20)] for r, z in ((0.24, 0.04), (0.38, 0.03), (0.42, 0.09), (0.42, 0.19), (0.38, 0.25), (0.24, 0.24), (0.27, 0.14))], 'Rubber', liso=True)
        p.torno([(0.3, 0.235), (0.33, 0.247)], 'ClothGray', 20, (x, y, 0), 'z', tampas=(False, False), em='d')
        for s in (-1, 1): p.cano([(x + s * 0.1, y + 0.3, 0.15), (x + s * 0.12, y + 0.42, 0.13), (x + s * 0.05, y + 0.62, 0.02)], 0.018, 'Rust', 6, em='d')


@cid('boia_mar', 1.58, 1.58, 2.20, 'boia de sinal com luz; y 0,45 = linha da água', fora=True, luz=(0, 2.1, 0), variantes=2)
def boiaMar(p, rng, i):
    cor = ('ClothRed', 'VerdigrisDark')[i]
    p.torno([(0.25, 0), (0.6, 0.15), (0.75, 0.35), (0.78, 0.55), (0.74, 0.72), (0.6, 0.8), (0.15, 0.84)], lambda q, s: 'Rust' if q < 2 else cor, 20)
    p.torno([(0.7, 0.49), (0.785, 0.5), (0.8, 0.56), (0.785, 0.62), (0.68, 0.63)], 'Rubber', 20, tampas=(False, False))
    for q in range(4):
        a = math.tau * q / 4 + 0.4
        p.cano([(math.cos(a) * 0.5, 0.8, math.sin(a) * 0.5), (math.cos(a) * 0.14, 1.85, math.sin(a) * 0.14)], 0.028, cor, 6)
        b = a + math.pi / 2
        p.cano([(math.cos(a) * 0.32, 1.3, math.sin(a) * 0.32), (math.cos(b) * 0.32, 1.3, math.sin(b) * 0.32)], 0.018, cor, 5, em='d')
    p.torno([(0.18, 1.83), (0.18, 1.9)], 'MetalDark', 12)
    p.torno([(0.1, 1.9), (0.11, 2.05), (0.07, 2.15)], 'LightBladeRed' if i == 0 else 'LightBladeGreen', 12, em='g')
    p.torno([(0.12, 2.14), (0.03, 2.2)], 'MetalDark', 12)
    p.torno([(0.1, 1.42), (0.13, 1.35), (0.15, 1.2), (0.12, 1.24)], 'Brass', 12, em='d')
    p.cano([(0, 1.4, 0), (0, 1.85, 0)], 0.01, 'MetalDark', 4, em='d')


@cid('boia_salva', 0.84, 0.19, 0.84, 'boia salva-vidas no suporte com corda; base a 1 m', onde='parede', solido=None, fora=True, variantes=2)
def boiaSalva(p, rng, i):
    cor = ('ClothRed', 'JumpOrange')[i]
    p.bloco(-0.42, -0.42, 0, 0.42, 0.42, 0.025, 'PlasterWhite', 0.008)
    n = 24
    pts = lambda s: (math.cos(math.tau * s / n) * 0.27, math.sin(math.tau * s / n) * 0.27, 0.09)
    anel = [[(math.cos(math.tau * s / n) * (0.27 + math.cos(t) * 0.085), math.sin(math.tau * s / n) * (0.27 + math.cos(t) * 0.085), 0.095 + math.sin(t) * 0.07) for s in range(n)] for t in [math.tau * q / 8 for q in range(8)]]
    p.laco(anel, claro, liso=True)
    for q in range(4):
        a0 = math.tau * (q / 4) + math.pi / 4 - 0.22
        lin = [[(math.cos(a0 + 0.147 * s) * (0.27 + math.cos(t) * 0.09), math.sin(a0 + 0.147 * s) * (0.27 + math.cos(t) * 0.09), 0.095 + math.sin(t) * 0.075) for t in [math.tau * k / 8 for k in range(8)]] for s in range(4)]
        p.aneis(lin, cor, liso=True)
    p.cano([(math.cos(math.tau * s / 32) * (0.375 + 0.03 * math.cos(math.tau * s / 8)), math.sin(math.tau * s / 32) * (0.375 + 0.03 * math.cos(math.tau * s / 8)), 0.1) for s in range(32)], 0.009, 'Rope', 4, fechado=True, em='d')
    p.bloco(-0.05, 0.3, 0.02, 0.05, 0.37, 0.19, 'MetalDark', 0.008, em='d')


@cid('rede_pilha', 1.64, 1.02, 0.49, 'rede de pesca amontoada com boias', fora=True, variantes=2)
def redePilha(p, rng, i):
    cor, esc = (('VerdigrisDark', 'Verdigris'), ('DesertVarnish', 'CopperWorn'))[i]
    montes = ((0, 0.0, 0, 0.7, 0.3, 0.5), (0.2, 0.12, 0.06, 0.42, 0.34, 0.33), (-0.32, 0.08, -0.08, 0.32, 0.27, 0.3))
    for n_, (x, y, z, a, h, d) in enumerate(montes):
        alto = lambda t, r: (x + math.cos(t) * a * r, y + h * math.sqrt(max(0.0, 1 - r * r)) * (1 + 0.1 * math.sin(t * 5 + n_)) + 0.004, z + math.sin(t) * d * r)
        m, k = 20, 5
        aneis_ = [[alto(math.tau * s / m, r) for s in range(m)] for r in (1.0, 0.93, 0.78, 0.55, 0.28, 0.04)]
        p.aneis(aneis_, cor, liso=False)
        for g in (-1, 1):
            for s in range(m):
                p.cano([tuple(Vector(alto(math.tau * (s + g * q * 0.5) / m, r)) + Vector((0, 0.006, 0))) for q, r in enumerate((1.0, 0.93, 0.78, 0.55, 0.28))], 0.0075, esc, 3, em='d', liso=False)
    for q in range(9):
        a = math.tau * q / 9
        x, z = math.cos(a) * 0.6, math.sin(a) * 0.44
        with p.frame(x, 0.14 + 0.05 * (q % 2), z, math.degrees(-a) + 70, 10): p.torno([(0.03, -0.06), (0.055, -0.03), (0.055, 0.03), (0.03, 0.06)], 'JumpOrange' if q % 3 else claro, 8, eixo='z', em='d')
    p.cano([(-0.6, 0.02, 0.4), (-0.85, 0.02, 0.45), (-0.95, 0.02, 0.2), (-0.75, 0.02, 0.05)], 0.016, 'Rope', 5, 0.1, em='d')


@cid('armadilha_lagosta', 1.06, 1.06, 0.74, 'gaiolas de lagosta empilhadas com boia', fora=True, variantes=2)
def armadilhaLagosta(p, rng, i):
    def gaiola(x, y, z, g):
        with p.frame(x, y, z, g):
            for u in range(5): p.bloco(-0.42, 0.0, -0.22 + u * 0.1, 0.42, 0.018, -0.18 + u * 0.1, 'PlankDark')
            for u in (-0.4, 0, 0.4):
                p.cano([(u, math.sin(math.pi * q / 8) * 0.34 + 0.015, math.cos(math.pi * q / 8) * 0.23) for q in range(9)], 0.013, 'WoodLight', 5)
            for q in range(1, 8): p.bloco(-0.42, math.sin(math.pi * q / 8) * 0.34 + 0.01, math.cos(math.pi * q / 8) * 0.23 - 0.018, 0.42, math.sin(math.pi * q / 8) * 0.34 + 0.028, math.cos(math.pi * q / 8) * 0.23 + 0.018, 'PlankLight' if q % 2 else 'WoodLight')
            for s in (-1, 1):
                for q in range(4):
                    zz = -0.14 + q * 0.093
                    p.cano([(s * 0.4, 0.02, zz), (s * 0.4, 0.33 * math.sqrt(max(0, 1 - (zz / 0.23) ** 2)), zz)], 0.007, 'VerdigrisDark', 4)
                p.torno([(0.09, s * 0.4 - 0.008), (0.09, s * 0.4 + 0.008)], 'ClothBlack', 12, (0, 0.17, 0), 'x')
    gaiola(0, 0, -0.27, 0)
    gaiola(0.03, 0, 0.27, 3)
    gaiola(0, 0.355, 0.0, -4)
    with p.frame(0.55, 0.0, 0.1, 0, 0, 14): p.torno([(0.03, 0.0), (0.09, 0.05), (0.09, 0.26), (0.03, 0.31), (0.012, 0.32), (0.012, 0.45)], lambda q, s: ('ClothRed', 'MechaYellow')[i] if q != 1 else claro, 12)
    p.cano([(0.5, 0.05, 0.2), (0.62, 0.02, 0.42), (0.4, 0.02, 0.55), (0.2, 0.02, 0.5)], 0.012, 'Rope', 5, 0.08, em='d')


def casco(p, L, W, H, cor, fundo, faixa, conves, popa=0.82, bico=0.5, n=12, esp=0.08, dentro='WoodLight', cordao='WoodDark'):
    linhas = []
    for q in range(n + 1):
        t = q / n
        z = -L / 2 + L * t
        f = popa + (1 - popa) * math.sin(min(1, t / 0.42) * math.pi / 2) if t < 0.42 else math.cos(((t - 0.42) / 0.58) ** 1.7 * math.pi / 2)
        w = max(0.035, W / 2 * f)
        y1 = H + bico * max(0, (t - 0.45) / 0.55) ** 2 + 0.12 * max(0, 0.25 - t)
        k = 0.0 if t < 0.72 else (H + bico) * 0.62 * ((t - 0.72) / 0.28) ** 2.2
        meio = k + (y1 - k) * 0.42
        e = min(esp, w * 0.45)
        c = min(max(conves, k + 0.12), y1 - 0.02)
        perfil = [(0, k), (w * 0.45, k + (meio - k) * 0.25), (w * 0.93, meio), (w * 1.01, y1 - (y1 - meio) * 0.3), (w, y1)]
        a0, a1 = next(((a, d) for a, d in zip(perfil, perfil[1:]) if d[1] >= c), perfil[-2:])
        chao = max(0.008, min(w - e * 1.15, a0[0] + (a1[0] - a0[0]) * (c - a0[1]) / max(1e-6, a1[1] - a0[1]) - e))
        linhas.append([(-w, y1, z), (-w * 1.01, y1 - (y1 - meio) * 0.3, z), (-w * 0.93, meio, z), (-w * 0.45, k + (meio - k) * 0.25, z), (0, k, z), (w * 0.45, k + (meio - k) * 0.25, z), (w * 0.93, meio, z), (w * 1.01, y1 - (y1 - meio) * 0.3, z), (w, y1, z), (w - e, y1, z), (chao, c, z), (-chao, c, z), (-(w - e), y1, z)])
    a = linhas[0]
    p.aneis([[(x * 0.985, y + (0.012 if s in (0, 8) else 0.004), z + d) for s, (x, y, z) in enumerate(a[:9])] for d in (-0.03, 0.05)], cor)
    p.barra((a[0][0], a[0][1] + 0.03, a[0][2] + 0.01), (a[8][0], a[8][1] + 0.03, a[8][2] + 0.01), 0.1, 0.05, cordao, 0.008)
    cores = [faixa, cor, fundo, fundo, fundo, fundo, cor, faixa, cordao, dentro, dentro, dentro, cordao]
    p.aneis(linhas, lambda q, s: cores[s])
    for s in (0, 8):
        p.cano([(l[s][0], l[s][1] + 0.01, l[s][2]) for l in linhas], 0.035 * min(1, W / 2), cordao, 6)
    return linhas


@cid('barco_pesca', 3.40, 9.08, 6.30, 'traineira de 9 m; proa em +z; ponha a água em y 0,75; conves em 1,0', solido=[(-1.45, 0, -4.4, 1.45, 1.0, 2.2), (-0.9, 0.3, 2.2, 0.9, 1.0, 3.6), (-1.55, 0.9, -4.4, -1.35, 1.55, 2.0), (1.35, 0.9, -4.4, 1.55, 1.55, 2.0), (-1.4, 0.9, -4.5, 1.4, 1.6, -4.3), (-0.95, 1.0, 0.1, 0.95, 3.1, 2.1)], centra='', fora=True, variantes=3)
def barcoPesca(p, rng, i):
    cor, faixa = (('BossReserved05', claro), ('VerdigrisDark', 'PlasterOchre'), ('HullRed', claro))[i]
    casco(p, 9.0, 3.1, 1.5, cor, 'RotFlesh', faixa, 1.0, bico=0.75, n=16)
    for q in range(9): p.bloco(-1.35, 0.998, -4.2 + q * 0.7 - 0.006, 1.35, 1.008, -4.2 + q * 0.7 + 0.006, 'WoodDark', em='d')
    p.bloco(-0.95, 0.98, 0.1, 0.95, 2.95, 2.1, claro, 0.04)
    p.bloco(-1.08, 2.93, -0.35, 1.08, 3.05, 2.35, cor, 0.03)
    p.bloco(-0.96, 1.02, 0.09, 0.96, 1.25, 2.115, cor)
    for x0, x1 in ((-0.85, -0.33), (-0.27, 0.27), (0.33, 0.85)):
        p.bloco(x0, 2.05, 2.09, x1, 2.72, 2.118, 'WoodDark')
        p.bloco(x0 + 0.05, 2.1, 2.11, x1 - 0.05, 2.67, 2.128, 'CharLens')
    for s in (-1, 1):
        p.bloco(min(s * 0.94, s * 0.968), 2.05, 0.9, max(s * 0.94, s * 0.968), 2.72, 1.8, 'WoodDark')
        p.bloco(min(s * 0.96, s * 0.978), 2.1, 0.95, max(s * 0.96, s * 0.978), 2.67, 1.75, 'CharLens')
        p.cano([(s * 0.97, 3.05, 0.3), (s * 0.97, 3.35, 0.3), (s * 0.97, 3.35, 1.9), (s * 0.97, 3.05, 1.9)], 0.018, inox, 6, 0.05, em='d')
    p.bloco(-0.35, 1.05, 0.075, 0.35, 2.75, 0.102, 'WoodLight', 0.008)
    p.bloco(-0.25, 1.95, 0.066, 0.25, 2.6, 0.077, 'CharLens')
    p.torno([(0.03, 0.03), (0.03, 0.076)], 'Brass', 8, (0.27, 1.85, 0), 'z', em='d')
    p.cano([(0, 3.0, 0.4), (0, 6.2, 0.2)], [0.06, 0.035], 'WoodLight', 10)
    p.cano([(0, 3.35, 0.3), (0, 4.7, -3.2)], [0.045, 0.03], 'WoodLight', 8)
    for a, c in (((0, 6.05, 0.2), (0, 2.25, 4.25)), ((0, 6.05, 0.2), (0, 4.65, -3.15)), ((0, 5.6, 0.2), (1.45, 1.6, -0.6)), ((0, 5.6, 0.2), (-1.45, 1.6, -0.6)), ((0, 4.65, -3.15), (0, 2.6, -3.15))): p.cano([a, c], 0.012, 'MetalDark', 4, em='d')
    p.torno([(0.07, 6.18), (0.07, 6.3)], 'HotSpark', 10, (0, 0, 0.2), em='g')
    for s, c in ((-1, 'LightBladeRed'), (1, 'LightBladeGreen')): p.bloco(s * 0.98 - 0.05, 3.08, 2.05, s * 0.98 + 0.05, 3.2, 2.2, c, em='g')
    p.torno([(0.12, -0.5), (0.3, -0.48), (0.3, -0.42), (0.14, -0.4), (0.14, 0.4), (0.3, 0.42), (0.3, 0.48), (0.12, 0.5)], 'MetalPlateDark', 14, (0, 1.42, -0.9), 'x')
    p.torno([(0.2, -0.38), (0.2, 0.38)], 'Verdigris', 14, (0, 1.42, -0.9), 'x')
    for s in (-1, 1): p.bloco(s * 0.55 - 0.04, 1.0, -1.1, s * 0.55 + 0.04, 1.6, -0.7, cor, 0.01)
    p.bola((-0.6, 1.1, -3.0), (0.55, 0.32, 0.7), 'VerdigrisDark', 2, treme=0.13, liso=False)
    for q in range(6): p.bola((-0.6 + math.cos(q) * 0.45, 1.33, -3.0 + math.sin(q) * 0.55), 0.07, 'JumpOrange', 1, em='d')
    for x, z, c in ((0.65, -2.4, 'ClothBlue'), (0.65, -3.1, 'ClothRed'), (0.68, -2.75, claro)):
        y = 1.0 if c != claro else 1.32
        p.bloco(x - 0.35, y, z - 0.25, x + 0.35, y + 0.3, z + 0.25, c, 0.015)
    for s in (-1, 1):
        for z in (-2.6, -0.8, 1.2):
            p.torno([(0.1, -0.07), (0.2, -0.08), (0.23, 0), (0.2, 0.08), (0.1, 0.07)], 'Rubber', 14, (s * 1.62, 1.12, z), 'x', tampas=(True, True))
            p.cano([(s * 1.62, 1.3, z), (s * 1.5, 1.62, z)], 0.012, 'Rope', 4, em='d')
    with p.frame(0, 1.28, -4.5, 180): p.texto(('ESTRELA', 'BOA MARÉ', 'ANDORINHA')[i], (0, 0, 0.012), 0.24, claro, em='d', largura=1.9)


@cid('bote', 1.45, 3.68, 0.78, 'bote a remo de 3,6 m; ponha a água em y 0,25', solido=[(-0.7, 0, -1.7, 0.7, 0.3, 1.4)], centra='', fora=True, variantes=3)
def bote(p, rng, i):
    cor, faixa = ((claro, 'ClothRed'), ('AirlinerTeal', claro), ('DrillPaint', 'BossReserved05'))[i]
    casco(p, 3.6, 1.4, 0.52, cor, cor, faixa, 0.14, bico=0.22, n=12, esp=0.05)
    for z in (-1.2, -0.2, 0.75): p.bloco(-0.62 if z < 0.5 else -0.5, 0.36, z - 0.13, 0.62 if z < 0.5 else 0.5, 0.4, z + 0.13, 'WoodLight', 0.008)
    for s in (-1, 1):
        p.cano([(s * 0.42, 0.45, -1.35), (s * 0.35, 0.5, 0.6)], 0.022, 'LogLight', 8, em='d')
        p.prisma([(s * 0.35 - 0.05, 0.55), (s * 0.35 + 0.05, 0.55), (s * 0.33 + 0.075, 1.15), (s * 0.33 - 0.075, 1.15)], 'y', 0.49, 0.51, faixa, em='d')
        p.bloco(s * 0.68 - 0.03, 0.5, -0.05, s * 0.68 + 0.03, 0.6, 0.05, 'MetalDark', 0.008, em='d')
    p.torno([(0.1, 0.15), (0.12, 0.4), (0.105, 0.4), (0.09, 0.17)], 'ClothBlue', 12, (0.25, 0, -0.7), em='d')
    p.cano([(0, 0.62, 1.75), (0.1, 0.45, 1.2), (-0.1, 0.42, 1.0), (0.05, 0.42, 0.85)], 0.014, 'Rope', 5, 0.08, em='d')


@cid('carrinho_carga', 0.56, 0.64, 1.30, 'carrinho de duas rodas com caixas', variantes=2)
def carrinhoCarga(p, rng, i):
    cor = ('ClothRed', 'ClothBlue')[i]
    for s in (-1, 1):
        p.torno([(0.07, s * 0.24 - 0.03), (0.13, s * 0.24 - 0.035), (0.13, s * 0.24 + 0.035), (0.07, s * 0.24 + 0.03)], 'Rubber', 16, (0, 0.1302, -0.12), 'x')
        p.torno([(0.06, s * 0.24 - 0.036), (0.06, s * 0.24 + 0.036)], inox, 12, (0, 0.1302, -0.12), 'x')
        p.cano([(s * 0.17, 0.05, -0.02), (s * 0.17, 1.15, -0.1), (s * 0.17, 1.28, -0.24)], 0.016, cor, 8, 0.08)
        p.torno([(0.021, -0.3), (0.021, -0.19)], 'ClothBlack', 8, (s * 0.17, 1.275, 0), 'z')
    p.cano([(-0.24, 0.13, -0.12), (0.24, 0.13, -0.12)], 0.014, inox, 8)
    for y in (0.35, 0.65, 0.95): p.cano([(-0.17, y, -0.045 - y * 0.05), (0.17, y, -0.045 - y * 0.05)], 0.012, cor, 6)
    p.bloco(-0.22, 0.0, -0.02, 0.22, 0.02, 0.32, 'MetalPlateDark')
    for y, w, h, d, c, g in ((0.02, 0.5, 0.36, 0.34, 'KhakiDark', 0), (0.38, 0.44, 0.3, 0.3, 'PlankLight', 3), (0.68, 0.34, 0.2, 0.26, 'KhakiDark', -5)):
        with p.frame(0, y, 0.16, g):
            p.bloco(-w / 2, 0, -d / 2, w / 2, h, d / 2, c, 0.007)
            if c == 'KhakiDark': p.bloco(-0.03, 0.002, -d / 2 - 0.0045, 0.03, h + 0.0045, d / 2 + 0.0045, 'KhakiLight')
            else:
                for t in range(4): p.bloco(-w / 2 - 0.006, 0.02 + t * 0.075, -d / 2 - 0.006, w / 2 + 0.006, 0.065 + t * 0.075, d / 2 + 0.006, 'LogLight')


@cid('corrente_cais', 2.20, 0.20, 0.82, 'dois postes com corrente, 2 m; enfileire em x', solido=[(-1.08, 0, -0.08, -0.92, 0.8, 0.08), (0.92, 0, -0.08, 1.08, 0.8, 0.08), (-0.95, 0.3, -0.02, 0.95, 0.75, 0.02)], centra='', fora=True)
def correnteCais(p, rng, i):
    for x in (-1, 1): p.torno([(0.1, 0), (0.1, 0.03), (0.06, 0.06), (0.055, 0.68), (0.08, 0.71), (0.08, 0.77), (0.03, 0.82)], lambda q, s: 'MechaYellow' if q == 3 else 'MetalDark', 12, (x, 0, 0))
    n = 18
    pt = lambda t: Vector((-0.95 + 1.9 * t, 0.7 - 0.3 * (1 - (2 * t - 1) ** 2), 0))
    for q in range(n):
        a, c = pt(q / n), pt((q + 1) / n)
        d = (c - a).normalized()
        a, c = a - d * 0.012, c + d * 0.012
        lado = Vector((0, 0, 1)) if q % 2 else Vector((-d.y, d.x, 0))
        m = 0.024
        p.cano([a + lado * m, c + lado * m, c - lado * m, a - lado * m], 0.0095, 'MetalLight', 4, 0.014, fechado=False, em='k')
        p.cano([a - lado * m, a + lado * m], 0.0095, 'MetalLight', 4)


@cid('cavalo_barraca', 0.60, 0.51, 0.93, 'cavalete de calçada com menu', fora=True, variantes=2)
def cavaletePropaganda(p, rng, i):
    for s in (0, 180):
        with p.frame(0, 0, 0, s):
            with p.frame(0, 0, 0.24, 0, -14):
                p.bloco(-0.3, 0.0, -0.015, 0.3, 0.95, 0.015, 'WoodDark', 0.006)
                p.bloco(-0.25, 0.14, 0.012, 0.25, 0.9, 0.021, 'PineDark')
                p.texto(('PRATO DO DIA', 'SUCO GELADO')[i], (0, 0.79, 0.0245), 0.065, 'PlasterCream', em='d', largura=0.44)
                p.texto(('PEIXE FRITO', 'CAJU  MANGA')[i], (0, 0.6, 0.0245), 0.055, 'PlasterOchre', em='d', largura=0.42)
                p.texto(('COM PIRÃO', 'COCO  LIMÃO')[i], (0, 0.49, 0.0245), 0.05, claro, em='d', largura=0.4)
                p.texto('4,50', (0, 0.3, 0.0245), 0.11, 'MechaYellow', em='d')


grupos['rua_c'] = ['caixa_correio', 'ponto_onibus', 'banca_jornal', 'coreto', 'cavalo_barraca', 'corrente_cais', 'bueiro', 'boca_lobo']
grupos['porto_a'] = ['boia_mar', 'rede_pilha', 'armadilha_lagosta', 'carrinho_carga', 'defensa_pneu', 'boia_salva', 'bote', 'barco_pesca']
grupos['porto_b'] = ['guindaste_cais']


if __name__ == '__main__': trabalha(__file__, grupos)
