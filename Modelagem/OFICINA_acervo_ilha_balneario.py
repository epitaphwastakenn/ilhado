from OFICINA_acervo_cidade_kit import *

rosa, menta, celeste, creme, pessego, turquesa = 'PlasterPink', 'PlasterMint', 'PlasterSky', 'PlasterCream', 'PlasterPeach', 'LabTeal'


def giro(r, n, y, g=0.5, c=(0, 0), ex=1.0): return [(c[0] + math.cos(math.tau * (q + g) / n) * r * ex, y, c[1] + math.sin(math.tau * (q + g) / n) * r) for q in range(n)]


def palha(p, x, z, y0, r0, y1, camadas=3, n=14, rng=None):
    linhas, cores = [giro(0.04, n, y1 - 0.55, 0.5, (x, z)), giro(r0 - 0.06, n, y0 - 0.13, 0.5, (x, z))], ['HayDark']
    for k in range(camadas):
        t0, t1 = k / camadas, (k + 1) / camadas
        ra, rb, ya, yb = r0 * (1 - t0) + 0.12, max(0.05, r0 * (1 - t1)), y0 + (y1 - y0) * t0 - 0.12, y0 + (y1 - y0) * t1
        linhas += [[(q[0], q[1] - (0.09 if i % 2 else 0.0), q[2]) for i, q in enumerate(giro(ra, n, ya, 0.5, (x, z)))], giro(rb, n, yb, 0.5, (x, z))]
        cores += ['HayDark', ('Hay', 'DryBush', 'Hay')[k % 3]]
    p.aneis(linhas, lambda q, s: cores[q])


def coqueiro_(p, x, z, h, tomba, rng, comp=2.3, n=11, cocos=True, y=0.0):
    a = rng.uniform(0, math.tau)
    em = lambda t: (x + math.cos(a) * tomba * t ** 1.8, y + h * t, z + math.sin(a) * tomba * t ** 1.8)
    pts = [em(t) for t in (0, 0.06, 0.25, 0.5, 0.75, 1.0)]
    p.cano(pts, [0.27, 0.19, 0.155, 0.14, 0.125, 0.13], 'BarkLight', 9, tampas=(False, True))
    for t in (0.18, 0.34, 0.5, 0.66, 0.82):
        c = em(t)
        p.torno([(0.165 - t * 0.02, -0.03), (0.175 - t * 0.02, 0.03)], 'BarkDark', 8, c)
    cx, cy, cz = pts[-1]
    if cocos:
        for q in range(5):
            b = math.tau * q / 5
            p.bola((cx + math.cos(b) * 0.2, cy - 0.12, cz + math.sin(b) * 0.2), 0.13, ('LeafLight', 'WoodLight')[q % 2], 1)
    for q in range(n):
        b = math.tau * q / n + rng.uniform(-0.15, 0.15)
        c, s, L, alto = math.cos(b), math.sin(b), comp * rng.uniform(0.85, 1.1), rng.uniform(0.35, 0.85) if q % 2 else rng.uniform(0.0, 0.35)
        meio = [(L * t, cy + L * (alto * math.sin(math.pi * min(1, t * 0.8)) * 0.75 - 0.62 * t * t)) for t in (0, 0.25, 0.5, 0.75, 1.0)]
        larg = (0.05, 0.3, 0.38, 0.27, 0.02)
        for lado in (-1, 1):
            linhas = [[(cx + c * u, v, cz + s * u), (cx + c * u - s * w * lado, v - w * 0.55, cz + s * u + c * w * lado)] for (u, v), w in zip(meio, larg)]
            p.folha(linhas, ('PalmLeaf', 'LeafMid', 'JungleGrass')[q % 3], 0.012)


@cid('bl_coqueiro', 6.03, 6.34, 7.30, 'coqueiro alto e torto com cocos', fora=True, variantes=4, pegada=(-0.35, 0, -0.35, 0.35, 7.4, 0.35), solido=[(-0.2, 0, -0.2, 0.2, 4.4, 0.2)], centra='')
def coqueiro(p, rng, i): coqueiro_(p, 0, 0, (5.4, 6.3, 4.8, 5.9)[i], (0.7, 0.5, 0.9, 0.3)[i], rng)


@cid('bl_ombrelone', 2.81, 2.88, 2.85, 'guarda-sol de palha', fora=True, variantes=2, pegada=(-0.2, 0, -0.2, 0.2, 2.8, 0.2), solido=[(-0.08, 0, -0.08, 0.08, 2.3, 0.08)])
def ombrelone(p, rng, i):
    p.torno([(0.3, 0), (0.3, 0.08), (0.1, 0.12)], 'Concrete', 12)
    p.cano([(0, 0.05, 0), (0, 2.5, 0)], 0.055, 'WoodLight', 8)
    palha(p, 0, 0, 2.05, 1.32, 2.85, 2 + i, 14)
    for q in range(7):
        a = math.tau * q / 7
        p.cano([(math.cos(a) * 0.05, 1.75, math.sin(a) * 0.05), (math.cos(a) * 0.8, 2.22, math.sin(a) * 0.8)], 0.02, 'WoodDark', 5)


@cid('bl_mesa_praia', 0.82, 0.84, 1.04, 'mesa redonda com coco e revista', fora=True, tampos=[(0.62, -0.3, 0.3, -0.3, 0.3)], variantes=2)
def mesaPraia(p, rng, i):
    p.torno([(0.28, 0), (0.24, 0.04), (0.05, 0.08), (0.05, 0.56), (0.4, 0.58), (0.42, 0.6), (0.4, 0.62)], ('White', rosa)[i], 14)
    p.torno([(0.05, 0.62), (0.12, 0.7), (0.11, 0.82), (0.08, 0.84)], 'LeafLight', 10, (0.12, 0, 0.1))
    p.cano([(0.12, 0.8, 0.1), (0.17, 1.03, 0.12)], 0.009, 'ClothRed', 5)
    p.caixa((-0.16, 0.628, -0.08), (0.2, 0.012, 0.27), ('ClothPink', 'ClothYellow')[i], rot=(24, 0, 0))


@cid('bl_globo', 1.00, 0.99, 1.60, 'globo de espelhos girando luz', onde='teto', solido=None, luz=(0, -1.2, 0), brilho=('LumeViolet', 14.0, 2.4))
def globo(p, rng, i):
    p.cano([(0, 0, 0), (0, -0.6, 0)], 0.014, 'MetalLight', 5)
    n, m, r = 18, 10, 0.5
    for j in range(m):
        a0, a1 = -math.pi / 2 + math.pi * j / m, -math.pi / 2 + math.pi * (j + 1) / m
        for q in range(n):
            b0, b1 = math.tau * q / n, math.tau * (q + 1) / n
            e = lambda a, b: (math.cos(a) * math.cos(b) * r, -1.1 + math.sin(a) * r, math.cos(a) * math.sin(b) * r)
            sorte = rng.random()
            p.face([e(a0, b1), e(a0, b0), e(a1, b0), e(a1, b1)] if 0 < j < m - 1 else [e(a0, b1), e(a0, b0), e(a1, b0)] if j == m - 1 else [e(a0, b0), e(a1, b0), e(a1, b1)], ('LabWhite', 'SteelGrayLight', 'SteelGrayDark', 'Frost')[int(sorte * 4)], 'g' if sorte > 0.86 else 'k')


@cid('bl_dj', 3.18, 0.89, 1.72, 'cabine de som da boate, com discos, caixas e neon; DJ em -z', luz=(0, 0.6, 0.9), brilho=('Neon', 6.0, 1.6))
def dj(p, rng, i):
    p.bloco(-1.0, 0, 0.3, 1.0, 0.93, 0.42, 'ClothNavy', 0.02)
    for s in (-1, 1): p.bloco(min(s * 0.9, s * 1.02), 0, -0.45, max(s * 0.9, s * 1.02), 0.93, 0.29, 'ClothNavy', 0.01)
    p.bloco(-1.05, 0.93, -0.45, 1.05, 1.02, 0.43, 'Black', 0.012)
    for q in range(5): p.bloco(-0.92 + q * 0.38, 0.2, 0.42, -0.62 + q * 0.38, 0.8, 0.44, ('Neon', 'LumeCyan', 'LumeViolet', 'HotSpark', 'LumeCyan')[q], em='g')
    for x in (-0.6, 0.6):
        p.bloco(x - 0.24, 1.02, -0.3, x + 0.24, 1.09, 0.14, 'SteelGrayDark', 0.01)
        p.torno([(0.17, 0), (0.17, 0.018)], 'Black', 16, (x - 0.02, 1.09, -0.08))
        p.torno([(0.05, 0.018), (0.05, 0.022)], 'ClothRed', 10, (x - 0.02, 1.09, -0.08))
        p.cano([(x + 0.18, 1.12, 0.06), (x + 0.1, 1.13, -0.06)], 0.01, 'MetalLight', 5)
    p.bloco(-0.28, 1.02, -0.3, 0.28, 1.12, 0.14, 'MetalDark', 0.012)
    for q in range(4): p.bloco(-0.2 + q * 0.12, 1.12, -0.2, -0.16 + q * 0.12, 1.135, 0.04, 'EyeWhite')
    for s in (-1, 1):
        p.bloco(s * 1.33 - 0.26, 0, -0.3, s * 1.33 + 0.26, 1.72, 0.3, 'Black', 0.02)
        for y, r in ((0.42, 0.2), (0.92, 0.2), (1.38, 0.11)):
            p.torno([(r, 0), (r, 0.03), (r * 0.8, 0.012), (r * 0.3, 0.02)], 'SteelGrayDark', 14, (s * 1.33, y, 0.3), 'z')
            p.torno([(r * 0.3, 0.02), (0.01, 0.045)], 'MetalLight', 10, (s * 1.33, y, 0.3), 'z')


@cid('bl_sofa_curvo', 3.04, 1.44, 0.92, 'sofá em meia-lua de boate', variantes=2, solido=[(-1.5, 0, -0.75, 1.5, 0.9, 0.05), (-1.5, 0, 0.05, -0.9, 0.9, 0.7), (0.9, 0, 0.05, 1.5, 0.9, 0.7)])
def sofaCurvo(p, rng, i):
    cor, vies = (('ClothPink', 'Neon'), ('ClothNavy', 'LumeCyan'))[i]
    arco = lambda r, y, g=0.0: [(math.cos(math.radians(a)) * r, y, -math.sin(math.radians(a)) * (r - 0.05) * 0.96 + 0.72 + g) for a in range(0, 181, 15)]
    faixa = lambda r0, r1, y0, y1, c, em='k': p.aneis([[a, b, d, e] for a, b, d, e in zip(arco(r0, y0), arco(r1, y0), arco(r1, y1), arco(r0, y1))], c, em=em)
    faixa(0.88, 1.5, 0.08, 0.44, cor)
    faixa(1.24, 1.52, 0.44, 0.92, cor)
    faixa(0.92, 1.46, 0.0, 0.08, 'Black')
    faixa(0.868, 0.885, 0.2, 0.25, vies, 'g')


@cid('bl_mesa_boate', 0.75, 0.76, 0.90, 'mesinha redonda acesa com taças', tampos=[(0.7, -0.25, 0.25, -0.25, 0.25)], luz=(0, 0.78, 0), brilho=('Neon', 3.0, 0.7))
def mesaBoate(p, rng, i):
    p.torno([(0.24, 0), (0.24, 0.03), (0.045, 0.06), (0.045, 0.64)], 'MetalLight', 14)
    p.torno([(0.38, 0.64), (0.38, 0.67)], 'Black', 18)
    p.torno([(0.33, 0.671), (0.33, 0.7), (0.32, 0.702)], 'ClothPink', 18, em='g')
    for x, z in ((0.14, 0.1), (-0.12, -0.08)):
        p.torno([(0.03, 0.7), (0.006, 0.71), (0.006, 0.8), (0.05, 0.9)], 'Frost', 8, (x, 0, z))
        p.torno([(0.04, 0.86), (0.042, 0.88)], ('LightBladeRed', 'LumeCyan')[x > 0], 8, (x, 0, z), em='g')


@cid('bl_flipper', 0.72, 1.46, 1.82, 'máquina de fliperama acesa', variantes=3, frente=0.7, luz=(0, 1.5, 0.3), brilho=('LumeViolet', 3.5, 0.8))
def flipper(p, rng, i):
    a, b, c = (('ClothRed', 'LightBladeRed', 'ClothYellow'), ('ClothNavy', 'LumeCyan', 'ClothPink'), ('PaintGreen', 'LightBladeGreen', 'ClothOrange'))[i]
    for x in (-0.3, 0.3):
        for z in (-0.6, 0.6): p.bloco(x - 0.035, 0, z - 0.035, x + 0.035, 0.7, z + 0.035, 'MetalLight')
    p.aneis([[(-0.36, 0.68, 0.72), (0.36, 0.68, 0.72), (0.36, 0.92, 0.72), (-0.36, 0.92, 0.72)], [(-0.36, 0.68, -0.72), (0.36, 0.68, -0.72), (0.36, 1.1, -0.72), (-0.36, 1.1, -0.72)]], a)
    p.face([(-0.31, 0.935, 0.66), (0.31, 0.935, 0.66), (0.31, 1.085, -0.5), (-0.31, 1.085, -0.5)], b, 'g')
    for q in range(5): p.torno([(0.05, 0), (0.04, 0.04)], c, 8, (rng.uniform(-0.2, 0.2), 0.98 + 0.02 * q, 0.35 - q * 0.18))
    p.bloco(-0.36, 1.1, -0.74, 0.36, 1.82, -0.52, a, 0.015)
    p.bloco(-0.31, 1.16, -0.52, 0.31, 1.76, -0.51, b, em='g')
    p.texto(('SOL', 'LUA', 'MAR')[i], (0, 1.5, -0.5), 0.2, 'EyeWhite')


@cid('bl_caca_niquel', 0.67, 0.63, 1.72, 'caça-níquel com alavanca', variantes=2, frente=0.7, luz=(0, 1.3, 0.5), brilho=('Gold', 3.0, 0.8))
def cacaNiquel(p, rng, i):
    cor = ('ClothRed', 'ClothNavy')[i]
    p.bloco(-0.3, 0, -0.3, 0.3, 0.95, 0.28, cor, 0.02)
    p.bloco(-0.3, 0.95, -0.3, 0.3, 1.5, 0.16, cor, 0.02)
    p.torno([(0.292, -0.285), (0.292, 0.145)], 'Gold', 16, (0, 1.42, 0), 'z')
    p.bloco(-0.24, 1.02, 0.16, 0.24, 1.3, 0.175, 'EyeWhite', em='g')
    for q in range(3):
        p.bloco(-0.22 + q * 0.155, 1.05, 0.175, -0.09 + q * 0.155, 1.27, 0.18, 'EyeWhite')
        p.torno([(0.045, 0), (0.045, 0.006)], ('ClothRed', 'ClothYellow', 'PaintGreen')[(q + i) % 3], 8, (-0.155 + q * 0.155, 1.16, 0.18), 'z')
    p.bloco(-0.26, 0.86, 0.28, 0.26, 0.93, 0.33, 'Gold', 0.01)
    p.cano([(0.3, 1.0, 0), (0.345, 1.02, 0), (0.345, 1.35, 0.06)], 0.014, 'MetalLight', 6)
    p.bola((0.33, 1.38, 0.06), 0.035, 'ClothRed', 1)


@cid('bl_roleta', 2.40, 1.20, 1.00, 'mesa de roleta com fichas', frente=0.5)
def roleta(p, rng, i):
    for x in (-0.95, 0.95): p.bloco(x - 0.1, 0, -0.4, x + 0.1, 0.78, 0.4, 'WoodDark', 0.015)
    p.bloco(-1.2, 0.76, -0.6, 1.2, 0.86, 0.6, 'WoodDark', 0.03)
    p.bloco(-0.35, 0.86, -0.52, 1.12, 0.868, 0.52, 'PaintGreen')
    for q in range(8):
        for k in range(3): p.bloco(-0.25 + q * 0.16, 0.868, -0.36 + k * 0.2, -0.12 + q * 0.16, 0.873, -0.2 + k * 0.2, ('ClothRed', 'Black')[(q + k) % 2])
    p.torno([(0.4, 0.86), (0.42, 0.94), (0.36, 0.94), (0.32, 0.89)], 'WoodLight', 20, (-0.75, 0, 0))
    for q in range(18):
        a, b = math.tau * q / 18, math.tau * (q + 1) / 18
        p.face([(-0.75 + math.cos(a) * 0.1, 0.9, math.sin(a) * 0.1), (-0.75 + math.cos(b) * 0.1, 0.9, math.sin(b) * 0.1), (-0.75 + math.cos(b) * 0.33, 0.9, math.sin(b) * 0.33), (-0.75 + math.cos(a) * 0.33, 0.9, math.sin(a) * 0.33)][::-1], ('ClothRed', 'Black')[q % 2])
    p.torno([(0.1, 0.89), (0.05, 0.94), (0.02, 1.0)], 'Gold', 10, (-0.75, 0, 0))
    for q in range(6): p.torno([(0.035, 0), (0.035, 0.02 + 0.015 * (q % 4))], ('ClothRed', 'ClothBlue', 'EyeWhite')[q % 3], 10, (rng.uniform(0.0, 1.0), 0.873, rng.uniform(-0.4, 0.4)))


@cid('bl_lancha', 2.46, 7.90, 2.02, 'lancha de passeio; proa em +z; ponha a água em y 0,55', fora=True, variantes=3, centra='', solido=[(-1.15, 0, -3.5, 1.15, 0.85, 1.6), (-0.7, 0, 1.6, 0.7, 1.2, 3.2)])
def lancha(p, rng, i):
    cor = ('ClothRed', turquesa, 'ClothOrange')[i]
    sec = lambda z, w, y0, y1: [(-w * 0.55, y0, z), (w * 0.55, y0, z), (w, y0 + (y1 - y0) * 0.55, z), (w * 1.04, y1, z), (-w * 1.04, y1, z), (-w, y0 + (y1 - y0) * 0.55, z)]
    p.aneis([sec(-3.55, 1.05, 0.12, 1.0), sec(-1.5, 1.18, 0.0, 1.05), sec(0.6, 1.16, 0.0, 1.15), sec(2.2, 0.84, 0.12, 1.28), sec(3.1, 0.42, 0.4, 1.38), sec(3.62, 0.06, 0.85, 1.42)], lambda q, s: cor if s in (1, 5) else 'White')
    p.bloco(-1.0, 0.98, -3.4, 1.0, 1.09, -2.7, 'White', 0.02)
    p.bloco(-0.86, 1.02, -2.6, 0.86, 1.08, 0.5, 'WoodLight')
    for x in (-0.45, 0.45):
        p.bloco(x - 0.3, 1.08, -0.5, x + 0.3, 1.4, 0.05, 'EyeWhite', 0.02)
        p.bloco(x - 0.3, 1.4, -0.56, x + 0.3, 1.85, -0.42, cor, 0.02)
    p.bloco(-0.9, 1.08, -2.5, 0.9, 1.42, -1.95, 'EyeWhite', 0.02)
    p.bloco(-0.9, 1.42, -2.6, 0.9, 1.8, -2.45, cor, 0.02)
    p.bloco(-0.9, 1.08, 0.55, 0.9, 1.5, 1.1, 'White', 0.03)
    p.face([(-0.92, 1.48, 1.12), (0.92, 1.48, 1.12), (0.74, 1.98, 0.72), (-0.74, 1.98, 0.72)], 'Glass', 'v')
    p.face([(-0.74, 1.98, 0.72), (0.74, 1.98, 0.72), (0.92, 1.48, 1.12), (-0.92, 1.48, 1.12)], 'Glass', 'v')
    p.cano([(-0.93, 1.48, 1.12), (-0.75, 2.0, 0.71), (0.75, 2.0, 0.71), (0.93, 1.48, 1.12)], 0.022, 'MetalLight', 6)
    p.torno([(0.17, 0), (0.19, 0.015), (0.17, 0.03)], 'Black', 12, (0.45, 1.5, 0.48), 'z')
    for s in (-1, 1): p.cano([(s * 0.95, 1.2, 1.4), (s * 0.7, 1.75, 1.9), (s * 0.12, 1.85, 3.3)], 0.018, 'MetalLight', 5)
    p.bloco(-0.22, 0.4, -3.9, 0.22, 1.5, -3.5, 'SteelGrayDark', 0.04)
    p.bloco(-0.24, 1.3, -3.95, 0.24, 1.66, -3.45, 'White', 0.05)


@cid('bl_pedalinho', 1.60, 2.86, 1.97, 'pedalinho em forma de cisne; água em y 0,3', fora=True, variantes=2, solido=[(-0.8, 0, -1.2, 0.8, 0.7, 0.9)])
def pedalinho(p, rng, i):
    cor = ('White', rosa)[i]
    sec = lambda z, w, y0, y1: [(-w * 0.7, y0, z), (w * 0.7, y0, z), (w, (y0 + y1) / 2, z), (w * 0.8, y1, z), (-w * 0.8, y1, z), (-w, (y0 + y1) / 2, z)]
    p.aneis([sec(-1.25, 0.3, 0.3, 0.95), sec(-0.8, 0.72, 0.02, 0.72), sec(0.3, 0.8, 0.0, 0.62), sec(0.95, 0.5, 0.05, 0.66), sec(1.2, 0.2, 0.2, 0.62)], cor)
    p.cano([(0, 0.5, 0.95), (0, 0.95, 1.18), (0, 1.45, 1.0), (0, 1.78, 0.98), (0, 1.86, 1.12)], [0.2, 0.13, 0.11, 0.12, 0.13], cor, 8, 0.1)
    p.cano([(0, 1.84, 1.2), (0, 1.76, 1.42)], [0.07, 0.02], 'ClothOrange', 6)
    for s in (-1, 1):
        p.bola((s * 0.105, 1.88, 1.14), 0.025, 'Black', 0)
        p.bloco(s * 0.36 - 0.24, 0.6, -0.55, s * 0.36 + 0.24, 0.72, -0.1, turquesa, 0.02)
        p.bloco(s * 0.36 - 0.24, 0.7, -0.66, s * 0.36 + 0.24, 1.15, -0.55, turquesa, 0.02)


@cid('bl_quiosque', 4.26, 4.26, 4.10, 'quiosque redondo de praia com teto de palha; atende em volta', fora=True, variantes=2, luz=(0, 2.4, 0), brilho=('TorchGlow', 9.0, 2.0), pegada=(-1.75, 0, -1.75, 1.75, 4.0, 1.75), solido=[(-1.55, 0, -1.1, 1.55, 1.05, 1.1), (-1.1, 0, -1.55, 1.1, 1.05, 1.55)])
def quiosque(p, rng, i):
    cor, faixa = ((turquesa, 'White'), ('ClothPink', creme))[i]
    n = 14
    p.aneis([giro(1.6, n, 0), giro(1.6, n, 0.95)], cor, (False, False))
    for q in range(n):
        a, b = giro(1.615, n, 0.12)[q], giro(1.615, n, 0.12)[(q + 1) % n]
        if q % 2: p.face([b, a, (a[0], 0.85, a[2]), (b[0], 0.85, b[2])], faixa)
    p.torno([(1.3, 0.95), (1.78, 0.95), (1.8, 0.99), (1.78, 1.04), (1.3, 1.04)], 'WoodLight', 18, tampas=(False, False))
    p.torno([(0.75, 0.0), (0.75, 1.0), (0.1, 1.02)], 'WoodDark', 10)
    for q in range(6):
        a = math.tau * (q + 0.5) / 6
        p.cano([(math.cos(a) * 1.45, 0.9, math.sin(a) * 1.45), (math.cos(a) * 1.45, 2.65, math.sin(a) * 1.45)], 0.055, 'WoodDark', 7)
    for q in range(7):
        a = math.tau * q / 7
        p.torno([(0.05, 1.02), (0.055, 1.2), (0.02, 1.28), (0.02, 1.36)], ('PaintGreen', 'ClothOrange', 'ClothRed')[q % 3], 7, (math.cos(a) * 0.55, 0, math.sin(a) * 0.55))
        p.torno([(0.05, 1.04), (0.12, 1.12), (0.11, 1.24), (0.07, 1.27)], 'LeafLight', 8, (math.cos(a + 0.4) * 1.55, 0, math.sin(a + 0.4) * 1.55)) if q % 2 else None
    palha(p, 0, 0, 2.5, 2.05, 4.1, 3, 16)
    p.torno([(0.05, 2.32), (0.12, 2.3), (0.14, 2.42), (0.05, 2.5)], 'TorchGlow', 10, em='g')


@cid('bl_salva_vidas', 2.50, 3.44, 4.07, 'posto de salva-vidas alto, com escada de frente', fora=True, solido=[(-1.1, 0, -1.1, 1.1, 1.9, 1.1), (-1.1, 1.9, -1.1, 1.1, 4.2, -0.9)], pegada=(-1.2, 0, -1.2, 1.2, 4.3, 1.7))
def salvaVidas(p, rng, i):
    for x in (-0.95, 0.95):
        for z in (-0.95, 0.95): p.barra((x * 1.12, 0, z * 1.12), (x, 1.9, z), 0.12, 0.12, 'WoodLight')
    p.bloco(-1.1, 1.85, -1.1, 1.1, 1.97, 1.1, 'PlankLight', 0.015)
    p.bloco(-1.05, 1.97, -1.05, 1.05, 3.5, -0.97, 'ClothYellow')
    for s in (-1, 1): p.bloco(s * 1.05 - 0.04, 1.97, -1.0, s * 1.05 + 0.04, 3.5, 0.2, 'ClothRed')
    p.aneis([[(-1.25, 3.5, -1.25), (1.25, 3.5, -1.25), (1.25, 3.62, -1.25), (-1.25, 3.62, -1.25)], [(-1.25, 3.95, 1.0), (1.25, 3.95, 1.0), (1.25, 4.07, 1.0), (-1.25, 4.07, 1.0)]], 'ClothRed')
    for x in (-1.0, 1.0): p.barra((x, 1.97, 0.85), (x, 3.95, 0.85), 0.08, 0.08, 'White')
    p.barra((-1.0, 2.75, 1.0), (1.0, 2.75, 1.0), 0.06, 0.06, 'White')
    for x in (-0.4, 0.4): p.barra((x, 0, 1.68), (x, 1.95, 1.08), 0.06, 0.08, 'White')
    for q in range(6): p.barra((-0.4, 0.3 + q * 0.29, 1.6 - q * 0.09), (0.4, 0.3 + q * 0.29, 1.6 - q * 0.09), 0.05, 0.05, 'White')
    p.torno([(0.3, 0), (0.34, 0.05), (0.3, 0.1)], 'EyeWhite', 12, (0, 2.7, -0.96), 'z')


@cid('bl_flamingo', 0.90, 0.51, 1.65, 'flamingo de concreto', fora=True, variantes=2)
def flamingo(p, rng, i):
    p.torno([(0.26, 0), (0.26, 0.08), (0.1, 0.12)], 'White', 12)
    p.cano([(-0.04, 0.08, 0), (0, 0.8, 0)], 0.022, 'ClothPink', 6)
    if i: p.cano([(0.05, 0.55, 0.02), (0.18, 0.62, 0.02), (0.05, 0.85, 0)], 0.02, 'ClothPink', 6)
    else: p.cano([(0.06, 0.08, 0.04), (0.04, 0.8, 0.02)], 0.022, 'ClothPink', 6)
    p.aneis([[(x, y + math.sin(math.tau * k / 8) * r, math.cos(math.tau * k / 8) * r * 0.85) for k in range(8)] for x, y, r in ((-0.42, 0.98, 0.03), (-0.25, 0.95, 0.14), (0.05, 0.95, 0.2), (0.24, 1.02, 0.12))], rosa)
    p.cano([(0.2, 1.04, 0), (0.38, 1.15, 0), (0.22, 1.42, 0), (0.3, 1.62, 0), (0.42, 1.56, 0)], [0.08, 0.05, 0.045, 0.055, 0.05], rosa, 7, 0.1)
    p.cano([(0.42, 1.56, 0), (0.47, 1.42, 0)], [0.035, 0.01], 'Black', 6)


@cid('bl_moinho', 1.48, 1.36, 2.57, 'moinho do minigolfe com túnel embaixo', fora=True, solido=[(-0.75, 0, -0.55, -0.28, 2.2, 0.55), (0.28, 0, -0.55, 0.75, 2.2, 0.55)])
def moinhoGolfe(p, rng, i):
    oct_ = lambda r, y: giro(r, 8, y)
    for s in (-1, 1): p.bloco(min(s * 0.24, s * 0.66), 0, -0.55, max(s * 0.24, s * 0.66), 0.5, 0.55, 'White', 0.02)
    p.aneis([oct_(0.72, 0.5), oct_(0.5, 1.75)], lambda q, s: ('White', celeste)[s % 2], (True, True))
    p.aneis([oct_(0.6, 1.75), oct_(0.5, 1.95), oct_(0.05, 2.35)], 'ClothRed')
    p.torno([(0.09, 0), (0.05, 0.12)], 'WoodDark', 8, (0, 1.72, 0.56), 'z')
    for q in range(4):
        a = math.pi / 4 + math.pi / 2 * q
        u = (math.cos(a), math.sin(a))
        p.barra((0, 1.72, 0.64), (u[0] * 1.1 * 0.76, 1.72 + u[1] * 0.98, 0.64), 0.04, 0.04, 'WoodDark')
        w = (-u[1] * 0.22, u[0] * 0.22)
        p.folha([[(u[0] * r * 0.76, 1.72 + u[1] * r * 0.9, 0.67), (u[0] * r * 0.76 + w[0], 1.72 + u[1] * r * 0.9 + w[1], 0.67)] for r in (0.3, 0.7, 1.08)], 'ClothYellow', 0.014)
    p.bloco(-0.12, 0.72, 0.5, 0.12, 1.1, 0.655, 'ClothBlue')


@cid('bl_baleia', 2.30, 1.18, 1.33, 'baleia do minigolfe, a bola entra pela boca', fora=True, solido=[(-1.0, 0, -0.55, 0.9, 1.0, -0.2), (-1.0, 0, 0.2, 0.9, 1.0, 0.55)])
def baleia(p, rng, i):
    sec = lambda x, r, y: [(x, y + math.sin(math.pi * k / 8) * r, -math.cos(math.pi * k / 8) * r * 0.62) for k in range(9)]
    p.aneis([sec(-1.05, 0.12, 0.35), sec(-0.8, 0.45, 0.0), sec(-0.2, 0.92, 0.0), sec(0.5, 0.95, 0.0), sec(0.95, 0.72, 0.0)], turquesa)
    p.aneis([sec(0.951, 0.42, 0.0), sec(0.97, 0.42, 0.0)], 'Black')
    for s in (-1, 1):
        p.bola((0.7, 0.66, s * 0.44), 0.075, 'EyeWhite', 1)
        p.bola((0.76, 0.67, s * 0.48), 0.035, 'Black', 0)
        p.aneis([[(-0.95, 0.42, 0), (-1.02, 0.5, 0), (-1.0, 0.36, 0)], [(-1.12, 0.78, s * 0.5), (-1.15, 0.84, s * 0.52), (-1.1, 0.74, s * 0.5)]], turquesa)
    p.torno([(0.05, 0.9), (0.03, 1.05), (0.16, 1.28), (0.02, 1.33)], 'WaterShallow', 8, (0.1, 0, 0))


@cid('bl_castelinho', 2.40, 1.00, 2.10, 'castelinho do minigolfe', fora=True, solido=[(-1.15, 0, -0.5, -0.3, 1.6, 0.5), (0.3, 0, -0.5, 1.15, 1.6, 0.5)])
def castelinho(p, rng, i):
    for s in (-1, 1):
        p.torno([(0.42, 0), (0.4, 1.45), (0.48, 1.5), (0.48, 1.62)], pessego, 10, (s * 0.72, 0, 0))
        p.torno([(0.5, 1.62), (0.02, 2.1)], 'ClothNavy', 10, (s * 0.72, 0, 0))
        p.bloco(s * 0.72 - 0.08, 0.8, 0.36, s * 0.72 + 0.08, 1.15, 0.43, 'ClothNavy')
    p.bloco(-0.4, 0.5, -0.3, 0.4, 1.2, 0.3, rosa)
    for x in (-0.3, 0.0, 0.3): p.bloco(x - 0.09, 1.2, -0.3, x + 0.09, 1.36, 0.3, rosa)


@cid('bl_cadeira_juiz', 0.91, 1.07, 2.51, 'cadeira alta do juiz de tênis', fora=True)
def cadeiraJuiz(p, rng, i):
    for s in (-1, 1):
        p.barra((s * 0.42, 0, 0.5), (s * 0.28, 1.6, 0.1), 0.05, 0.05, 'White')
        p.barra((s * 0.42, 0, -0.5), (s * 0.28, 1.6, -0.25), 0.05, 0.05, 'White')
        p.barra((s * 0.28, 1.95, 0.15), (s * 0.28, 1.95, -0.25), 0.05, 0.05, 'White')
    for q in range(5): p.barra((-0.4 + q * 0.025, 0.25 + q * 0.27, 0.44 - q * 0.065), (0.4 - q * 0.025, 0.25 + q * 0.27, 0.44 - q * 0.065), 0.05, 0.04, 'White')
    p.bloco(-0.32, 1.6, -0.3, 0.32, 1.67, 0.2, 'PaintGreen', 0.012)
    p.bloco(-0.32, 1.67, -0.34, 0.32, 2.5, -0.28, 'PaintGreen', 0.012)


@cid('bl_pranchas', 2.16, 0.48, 2.31, 'cavalete com pranchas de surfe', fora=True)
def pranchas(p, rng, i):
    for y in (0.5, 1.4): p.barra((-1.08, y, -0.15), (1.08, y, -0.15), 0.07, 0.07, 'WoodDark')
    for x in (-1.0, 1.0): p.barra((x, 0, 0.2), (x, 1.5, -0.2), 0.08, 0.08, 'WoodDark')
    for q in range(4):
        x, cor, h = -0.72 + q * 0.48, ('ClothYellow', 'ClothPink', turquesa, 'ClothOrange')[q], (2.2, 2.05, 2.3, 2.1)[q]
        forma = [(0.05, 0), (0.17, 0.12), (0.21, 0.45), (0.2, 0.75), (0.1, 0.95), (0.01, 1.0)]
        pol = [(x + w, h * t) for w, t in forma] + [(x - w, h * t) for w, t in forma[::-1]]
        with p.frame(0, 0.01, 0.14, 0, -7): p.prisma(pol, 'z', 0, 0.05, cor)
        with p.frame(0, 0.01, 0.145, 0, -7): p.bloco(x - 0.02, 0.2, 0.049, x + 0.02, h * 0.88, 0.056, 'EyeWhite')


@cid('bl_ducha', 1.02, 1.04, 2.53, 'ducha de praia', fora=True, solido=[(-0.1, 0, -0.45, 0.1, 2.5, -0.3)])
def ducha(p, rng, i):
    p.torno([(0.52, 0), (0.52, 0.06), (0.46, 0.05)], 'Concrete', 14)
    p.bloco(-0.13, 0.04, -0.46, 0.13, 2.3, -0.32, turquesa, 0.02)
    p.cano([(0, 2.2, -0.38), (0, 2.5, -0.36), (0, 2.5, 0.05), (0, 2.38, 0.08)], 0.028, 'MetalLight', 7, 0.1)
    p.torno([(0.02, 2.4), (0.12, 2.33), (0.12, 2.31)], 'MetalLight', 12, (0, 0, 0.08))
    p.torno([(0.05, 0), (0.05, 0.04)], 'ClothRed', 10, (0, 1.15, -0.32), 'z')


@cid('bl_cama_redonda', 2.41, 2.46, 1.49, 'cama redonda com cabeceira de concha', variantes=3, frente=0.4)
def camaRedonda(p, rng, i):
    manta, casca = (('ClothPink', rosa), (turquesa, menta), ('ClothOrange', pessego))[i]
    p.torno([(1.05, 0), (1.05, 0.22)], 'White', 24, (0, 0, 0.12))
    p.torno([(1.12, 0.22), (1.14, 0.3), (1.12, 0.5), (1.0, 0.55)], 'EyeWhite', 24, (0, 0, 0.12))
    pts = [(math.cos(math.radians(a)) * 1.13, 0.0, math.sin(math.radians(a)) * 1.13 + 0.12) for a in range(-12, 193, 12)]
    p.aneis([[(x * k, y, (z - 0.12) * k + 0.12) for x, _, z in pts] + [(pts[-1][0] * k, y, 0.12 - 0.2 * k), (pts[0][0] * k, y, 0.12 - 0.2 * k)] for k, y in ((1.012, 0.3), (1.012, 0.5), (0.9, 0.57))], manta)
    for q in range(9):
        a, b = math.radians(180 * q / 9), math.radians(180 * (q + 1) / 9)
        p.aneis([[(math.cos(t) * r * 1.15, 0.3 + math.sin(t) * r * 1.12, z) for t, r in ((a, 0.12), (a, 1.0), ((a + b) / 2, 1.06), (b, 1.0), (b, 0.12))] for z in (-1.2, -1.08)], (casca, 'White')[q % 2])
    for x in (-0.42, 0.42): coxim(p, x, 0.54, -0.55, 0.6, 0.16, 0.36, 'EyeWhite')


@cid('bl_jacuzzi', 2.35, 2.38, 0.74, 'banheira redonda de hidromassagem', fora=True, solido=[(-1.15, 0, -0.75, -0.85, 0.7, 0.75), (0.85, 0, -0.75, 1.15, 0.7, 0.75), (-0.75, 0, -1.15, 0.75, 0.7, -0.85), (-0.75, 0, 0.85, 0.75, 0.7, 1.15), (-0.9, 0, -0.9, 0.9, 0.35, 0.9)], depois=lambda b, i: agua_jacuzzi(b))
def jacuzzi(p, rng, i):
    p.torno([(1.15, 0), (1.18, 0.6), (1.18, 0.72), (0.95, 0.74), (0.88, 0.4), (0.1, 0.36)], 'White', 22)
    for q in range(22):
        a, b = giro(1.172, 22, 0.1)[q], giro(1.172, 22, 0.1)[(q + 1) % 22]
        if q % 2: p.face([b, a, (a[0] * 1.012, 0.5, a[2] * 1.012), (b[0] * 1.012, 0.5, b[2] * 1.012)], turquesa)


def agua_jacuzzi(b):
    from ABISMO_base import tanque, queda
    b.a.pol([(math.cos(-math.tau * q / 18) * 0.9, 0.62, math.sin(-math.tau * q / 18) * 0.9) for q in range(18)], 'WaterShallow')
    tanque(b, 0, 0.62, 0, 0.9, 0.9, 0.25)
    queda(b, 0.3, 0.63, 0.2, 0, 0.3, 0.0, 0.1, 'espuma')


@cid('bl_trampolim', 0.73, 2.97, 1.27, 'trampolim baixo; pula para +z', fora=True, solido=[(-0.3, 0, -1.4, 0.3, 0.72, 0.3)])
def trampolim(p, rng, i):
    p.bloco(-0.32, 0, -1.4, 0.32, 0.34, -0.9, 'White', 0.02)
    p.bloco(-0.32, 0, -0.9, 0.32, 0.62, 0.1, 'White', 0.02)
    p.barra((0, 0.66, -1.0), (0, 0.72, 1.48), 0.46, 0.05, turquesa)
    for s in (-1, 1): p.cano([(s * 0.34, 0, -1.2), (s * 0.34, 1.25, -1.0), (s * 0.34, 1.25, 0.0), (s * 0.34, 0.6, 0.05)], 0.022, 'MetalLight', 6, 0.12)


@cid('bl_guarita', 2.50, 2.56, 3.20, 'guarita redonda do portão', fora=True, luz=(0, 2.4, 1.6), brilho=('TorchGlow', 9.0, 1.8))
def guarita(p, rng, i):
    n = 14
    p.aneis([giro(1.05, n, 0), giro(1.05, n, 1.0)], rosa)
    p.aneis([giro(1.07, n, 0.8), giro(1.07, n, 0.92)], turquesa, (False, False))
    p.aneis([giro(0.98, n, 1.0), giro(0.98, n, 2.35)], 'Glass', (False, False), em='v')
    for q in range(0, n, 2):
        a = giro(1.0, n, 0)[q]
        p.bloco(a[0] - 0.05, 1.0, a[2] - 0.05, a[0] + 0.05, 2.35, a[2] + 0.05, 'White')
    p.aneis([giro(1.25, n, 2.35), giro(1.28, n, 2.5), giro(1.0, n, 2.62), giro(0.3, n, 2.95), giro(0.05, n, 3.2)], lambda q, s: turquesa if q == 0 else 'White')
    p.bloco(-0.4, 1.0, -0.3, 0.4, 1.1, 0.4, 'WoodLight')


@cid('bl_carrinho_golfe', 1.32, 2.33, 1.93, 'carrinho elétrico do resort', fora=True, variantes=2)
def carrinhoGolfe(p, rng, i):
    cor = (rosa, menta)[i]
    p.bloco(-0.6, 0.3, -1.15, 0.6, 0.55, 1.15, cor, 0.04)
    p.bloco(-0.6, 0.55, 0.7, 0.6, 0.95, 1.18, cor, 0.05)
    p.bloco(-0.58, 0.55, -0.55, 0.58, 0.85, 0.05, 'White', 0.03)
    p.bloco(-0.58, 0.85, -0.66, 0.58, 1.3, -0.52, 'White', 0.03)
    p.bloco(-0.55, 0.55, -1.15, 0.55, 0.85, -0.7, turquesa, 0.03)
    for x in (-0.55, 0.55):
        p.barra((x, 0.9, 1.0), (x, 1.85, 0.7), 0.035, 0.035, 'White')
        p.barra((x, 0.8, -1.05), (x, 1.85, -0.85), 0.035, 0.035, 'White')
        for z in (-0.75, 0.75): p.torno([(0.22, -0.08), (0.22, 0.08)], 'Black', 12, (x * 1.05, 0.22, z), 'x')
    p.bloco(-0.66, 1.85, -1.1, 0.66, 1.93, 0.95, 'White', 0.03)
    p.torno([(0.15, 0), (0.17, 0.015), (0.15, 0.03)], 'Black', 12, (-0.28, 1.12, 0.62), 'z')


grupos = {'bl_praia': ['bl_coqueiro', 'bl_ombrelone', 'bl_mesa_praia', 'bl_quiosque', 'bl_salva_vidas', 'bl_pranchas', 'bl_ducha', 'bl_flamingo', 'bl_lancha', 'bl_pedalinho'], 'bl_lazer': ['bl_moinho', 'bl_baleia', 'bl_castelinho', 'bl_cadeira_juiz', 'bl_jacuzzi', 'bl_trampolim', 'bl_guarita', 'bl_carrinho_golfe'], 'bl_boate': ['bl_globo', 'bl_dj', 'bl_sofa_curvo', 'bl_mesa_boate', 'bl_flipper', 'bl_caca_niquel', 'bl_roleta', 'bl_cama_redonda']}

if __name__ == '__main__': trabalha(__file__, grupos)
