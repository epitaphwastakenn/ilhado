from OFICINA_acervo_forma_lazer import *
import OFICINA_acervo_forma as fm

rosa, menta, celeste, creme, pessego, turquesa = 'PlasterPink', 'PlasterMint', 'PlasterSky', 'PlasterCream', 'PlasterPeach', 'LabTeal'


def capota(p, sec, linhas, cor, n=14, em='k'): return p.aneis([sec(*l) for l in linhas], cor, liso=True, em=em)


def bulbo(p, x, y, z, r=0.045, cor='HotSpark'):
    p.bola((x, y, z), r, cor, 0, em='g')


def solNeon(p, y, r, z, cores=('BossLight', 'BlossomPink', 'ClothOrange', 'HotSpark', 'Gold')):
    n = 36
    circ = lambda k, zz: [(math.cos(math.tau * q / n) * k, y + math.sin(math.tau * q / n) * k, zz) for q in range(n)]
    p.aneis([circ(r - 0.03, -z), circ(r, -z + 0.03), circ(r, z - 0.03), circ(r - 0.03, z)], 'VeilDeep')
    aro(p, (0, y, 0), r + 0.02, 0.055, 'White', 'z', n, 8)
    faixas_ = ((-0.30, -0.13), (-0.08, 0.10), (0.16, 0.35), (0.41, 0.62), (0.68, 0.93))
    for (a, b), cor in zip(faixas_, cores):
        meia = lambda t: math.sqrt(max(0.0, 0.93 ** 2 - t * t)) * r
        passos = [a + (b - a) * k / 6 for k in range(7)]
        pol = [(meia(t), y + t * r) for t in passos] + [(-meia(t), y + t * r) for t in passos[::-1]]
        pol = [q for i, q in enumerate(pol) if math.dist(q, pol[i - 1]) > 0.004]
        for s in (-1, 1): p.prisma(pol, 'z', s * (z - 0.01), s * (z + 0.045), cor, em='g')


def redeTeia(p, x0, x1, alto, baixo, passo=0.16, linhas=8, cor='ClothBlack', r=0.0045, z=0.0, em='d'):
    n = round((x1 - x0) / passo)
    for q in range(1, n):
        x = x0 + (x1 - x0) * q / n
        p.camada(em).tube((x, baixo(x), z), (x, alto(x), z), r, None, 3, cor, (False, False), False)
    m = max(8, n // 4)
    for k in range(1, linhas):
        t = k / linhas
        for q in range(m):
            a, b = x0 + (x1 - x0) * q / m, x0 + (x1 - x0) * (q + 1) / m
            y = lambda x: baixo(x) + (alto(x) - baixo(x)) * t
            p.camada(em).tube((a, y(a), z), (b, y(b), z), r, None, 3, cor, (False, False), False)


def fita(p, x0, x1, y, h, cor, esp=0.022, n=16):
    linhas = [[(x, y(x) - h, -esp / 2), (x, y(x) - h, esp / 2), (x, y(x) - 0.01, esp / 2), (x, y(x), 0), (x, y(x) - 0.01, -esp / 2)] for x in [x0 + (x1 - x0) * q / n for q in range(n + 1)]]
    p.aneis(linhas, cor)


def bolaListrada(p, x, y, z, r, cores, n=16, m=10):
    linhas = [[(x + math.sin(math.pi * k / m) * r * math.cos(math.tau * q / n), y - math.cos(math.pi * k / m) * r, z + math.sin(math.pi * k / m) * r * math.sin(math.tau * q / n)) for q in range(n)] for k in range(m + 1)]
    linhas[0] = [(x + (u - x) * 0.01, y - r, z + (w - z) * 0.01) for u, v, w in linhas[1]]
    linhas[-1] = [(x + (u - x) * 0.01, y + r, z + (w - z) * 0.01) for u, v, w in linhas[-2]]
    p.aneis(linhas, lambda k, q: cores[(q * len(cores) // n) % len(cores)], liso=True)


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


@cid('bl_coqueiro', 6.34, 6.34, 7.58, 'coqueiro alto e torto com cocos', fora=True, variantes=4, pegada=(-0.35, 0, -0.35, 0.35, 7.4, 0.35), solido=[(-0.2, 0, -0.2, 0.2, 4.4, 0.2)], centra='')
def coqueiro(p, rng, i): fm.coqueiroDe(p, (5.4, 6.2, 4.8, 5.9)[i], (0.8, 0.6, 1.0, 0.4)[i], (30, 200, 130, 300)[i], 21 + i, (12, 13, 11, 13)[i], 2.75, 9, 7, i % 2, tons=('BarkLight', 'BarkDark', 'DeadWood'))


@cid('bl_ombrelone', 2.86, 2.86, 2.92, 'guarda-sol de palha em camadas, com mesinha no mastro', fora=True, variantes=3, pegada=(-0.2, 0, -0.2, 0.2, 2.8, 0.2), solido=[(-0.08, 0, -0.08, 0.08, 2.3, 0.08)], centra='')
def ombrelone(p, rng, i):
    tor(p, [(0.27, 0), (0.27, 0.05), (0.2, 0.1), (0.09, 0.12)], 'Concrete', 14)
    tor(p, [(0.058, 0.08), (0.05, 1.2), (0.046, 2.72)], 'WoodLight', 10)
    for q in range(5): tor(p, [(0.06, 1.5 + q * 0.035), (0.064, 1.517 + q * 0.035), (0.06, 1.534 + q * 0.035)], 'Rope', 10, em='d')
    for q in range(8):
        a = math.tau * (q + 0.5) / 8
        c, s = math.cos(a), math.sin(a)
        ripa(p, (c * 0.04, 2.6, s * 0.04), (c * 1.22, 2.05, s * 1.22), 0.03, 0.03, 'WoodDark', 0.0)
        if q % 2: ripa(p, (c * 0.045, 1.78, s * 0.045), (c * 0.72, 2.245, s * 0.72), 0.026, 0.028, 'WoodLight', 0.0)
    aro(p, (0, 2.27, 0), 0.72, 0.014, 'WoodDark', 'y', 16, 5)
    palhal(p, 0, 0, 2.08, 1.24, 2.84, 3, 22, rng)
    tor(p, [(0.13, 2.76), (0.09, 2.84), (0.05, 2.88), (0.02, 2.92)], 'HayDark', 10)
    aro(p, (0, 2.8, 0), 0.105, 0.012, 'Rope', 'y', 12, 5, 'd')
    if i != 1:
        tor(p, [(0.06, 0.86), (0.28, 0.88), (0.29, 0.9), (0.28, 0.915), (0.06, 0.915)], ('White', None, rosa)[i], 18)
        if i == 0: cocoGelado(p, 0.17, 0.915, 0.08, 0.07, 'ClothPink', 'ClothOrange')
        else: copo(p, -0.16, 0.915, 0.1), copo(p, 0.05, 0.915, 0.19, 'Neon', canudo='ClothBlue')
    else:
        tubo(p, [(0.04, 1.62, 0), (0.14, 1.62, 0), (0.15, 1.67, 0)], 0.01, 'SteelGrayDark', 6, 0.02)
        pele(p, [[(0.13 + 0.02 * math.sin(k), 1.65 - t * 0.55, -0.12 + 0.24 * k / 5 * (1 - 0.2 * t)) for k in range(6)] for t in (0, 0.4, 1)], lambda a, j: ('ClothPink', 'EyeWhite')[j % 2], 0.014)


@cid('bl_mesa_praia', 0.84, 0.84, 1.04, 'mesa redonda com coco, revista e óculos', fora=True, tampos=[(0.62, -0.3, 0.3, -0.3, 0.3)], variantes=3)
def mesaPraia(p, rng, i):
    cor, raioSol, capa = (('White', turquesa, 'ClothPink'), (rosa, 'White', 'ClothYellow'), (menta, 'White', 'ClothOrange'))[i]
    tor(p, [(0.27, 0), (0.28, 0.015), (0.25, 0.035), (0.11, 0.075), (0.055, 0.16), (0.045, 0.32), (0.06, 0.47), (0.13, 0.56), (0.2, 0.578)], cor, 18)
    tor(p, [(0.38, 0.572), (0.415, 0.582), (0.42, 0.602), (0.41, 0.618), (0.385, 0.62)], cor, 26)
    tor(p, [(0.33, 0.6195), (0.33, 0.6225), (0.29, 0.6225), (0.29, 0.6195)], raioSol, 26, tampas=(False, False))
    for q in range(12):
        a, d = math.tau * q / 12, 0.1
        c, s = math.cos(a), math.sin(a)
        p.k.face([(c * 0.14 - s * 0.03, 0.6215, s * 0.14 + c * 0.03), (c * 0.27, 0.6215, s * 0.27), (c * 0.14 + s * 0.03, 0.6215, s * 0.14 - c * 0.03)], raioSol)
    cocoGelado(p, 0.14, 0.62, 0.1, 0.1, 'ClothRed', capa, 14)
    with p.frame(-0.17, 0.624, -0.09, 24):
        n = 6
        for lado in (-1, 1):
            folha_ = [[(lado * 0.105 * k / n, 0.002 + 0.028 * math.sin(math.pi * min(1, k / n * 0.9)) , z) for z in (-0.14, 0.14)] for k in range(n + 1)]
            pele(p, folha_, 'EyeWhite', 0.006)
            for r in range(4): cx(p, lado * 0.028, 0.026, -0.1 + r * 0.045, lado * 0.08, 0.0305, -0.085 + r * 0.045, (capa if r == 0 and lado > 0 else 'ClothGray'), 0, 'd')
    with p.frame(0.02, 0.622, 0.28, -14):
        for s in (-1, 1):
            tor(p, [(0.032, 0), (0.034, 0.004), (0.028, 0.008)], 'ClothBlack', 12, (s * 0.038, 0.034, 0), 'z')
            tubo(p, [(s * 0.072, 0.045, 0), (s * 0.075, 0.045, -0.07), (s * 0.072, 0.003, -0.115)], 0.004, 'ClothBlack', 5, 0.02)
        tubo(p, [(-0.012, 0.045, 0.004), (0, 0.05, 0.004), (0.012, 0.045, 0.004)], 0.004, 'ClothBlack', 5)


@cid('bl_globo', 1.02, 1.02, 1.60, 'globo de espelhos girando luz', onde='teto', solido=None, luz=(0, -1.2, 0), brilho=('LumeViolet', 14.0, 2.4))
def globo(p, rng, i):
    tor(p, [(0.12, 0), (0.12, -0.03), (0.075, -0.05), (0.075, -0.17), (0.05, -0.19)], 'ClothBlack', 16)
    tubo(p, [(0, -0.18, 0), (0, -0.6, 0)], 0.011, 'SteelGrayLight', 7)
    tor(p, [(0.05, -0.55), (0.07, -0.58), (0.07, -0.61), (0.12, -0.625)], 'SteelGrayLight', 16)
    n, m, r, c = 30, 17, 0.5, -1.1
    bolha(p, (0, c, 0), r - 0.012, 'SteelGrayDark', 20, 12)
    for j in range(1, m - 1):
        a0, a1 = -math.pi / 2 + math.pi * j / m + 0.012, -math.pi / 2 + math.pi * (j + 1) / m - 0.012
        k = max(8, round(n * math.cos((a0 + a1) / 2)))
        for q in range(k):
            b0, b1 = math.tau * (q + 0.06 + 0.5 * (j % 2)) / k, math.tau * (q + 0.94 + 0.5 * (j % 2)) / k
            e = lambda a, b: (math.cos(a) * math.cos(b) * r, c + math.sin(a) * r, math.cos(a) * math.sin(b) * r)
            sorte = rng.random()
            cor = 'Neon' if sorte > 0.95 else 'LumeCyan' if sorte > 0.9 else 'LumeViolet' if sorte > 0.86 else ('LabWhite', 'SteelGrayLight', 'WinterShade', 'Frost', 'MetalLight', 'LabWhite')[int(sorte / 0.86 * 6)]
            p.face([e(a0, b1), e(a0, b0), e(a1, b0), e(a1, b1)], cor, 'g' if sorte > 0.8 else 'k')
    for q in range(3):
        a = math.tau * q / 3
        x, z = math.cos(a), math.sin(a)
        tubo(p, [(x * 0.05, -0.02, z * 0.05), (x * 0.38, -0.02, z * 0.38), (x * 0.38, -0.1, z * 0.38)], 0.014, 'ClothBlack', 6, 0.02)
        with p.frame(x * 0.38, -0.14, z * 0.38, -math.degrees(a) - 90, 58): tor(p, [(0.03, -0.09), (0.06, -0.08), (0.066, 0.06), (0.056, 0.05)], 'ClothBlack', 12, (0, 0, 0), 'z', tampas=(True, False)), tor(p, [(0.057, 0.035), (0.05, 0.045)], ('Neon', 'LumeCyan', 'HotSpark')[q], 12, (0, 0, 0), 'z', em='g')


@cid('bl_dj', 3.24, 1.06, 1.80, 'cabine de som da boate, com discos, mesa, caixas e neon; DJ em -z', luz=(0, 0.6, 0.9), brilho=('Neon', 6.0, 1.6))
def dj(p, rng, i):
    n = 12
    frente_ = lambda x, r=0.0: 0.44 - 0.13 * (x / 1.0) ** 2 + r
    linhas = [[(x, 0.0, frente_(x) - 0.03), (x, 0.04, frente_(x)), (x, 0.9, frente_(x)), (x, 0.93, frente_(x) - 0.02), (x, 0.93, frente_(x) - 0.08), (x, 0.0, frente_(x) - 0.08)] for x in [-1.0 + 2.0 * k / n for k in range(n + 1)]]
    p.aneis(linhas, 'ClothNavy')
    for s in (-1, 1): macio(p, s * 0.94, 0, -0.45, s * 1.03, 0.93, 0.32, 'ClothNavy', 0.03, 0.012, 2, eixo='y')
    tampo = [[(x, y, z) for y, z in ((0.92, -0.47), (0.955, -0.49), (1.0, -0.49), (1.02, -0.47), (1.02, frente_(x) + 0.02), (1.0, frente_(x) + 0.05), (0.955, frente_(x) + 0.05), (0.92, frente_(x) + 0.02))] for x in [-1.07 + 2.14 * k / n for k in range(n + 1)]]
    p.aneis(tampo, 'ClothBlack')
    tubo(p, [(-1.06 + 2.12 * k / 16, 0.9, frente_(-1.06 + 2.12 * k / 16) + 0.03) for k in range(17)], 0.016, 'Neon', 6, em='g')
    tubo(p, [(-0.98 + 1.96 * k / 16, 0.05, frente_(-0.98 + 1.96 * k / 16) + 0.02) for k in range(17)], 0.016, 'LumeCyan', 6, em='g')
    for q in range(13):
        x = -0.84 + q * 0.14
        alto = (3, 5, 7, 4, 6, 8, 9, 8, 6, 4, 7, 5, 3)[q]
        with p.frame(x, 0, frente_(x), math.degrees(math.atan(0.26 * x))):
            for k in range(9): cx(p, -0.052, 0.13 + k * 0.08, -0.01, 0.052, 0.185 + k * 0.08, 0.012, (('LumeCyan', 'LumeCyan', 'LumeViolet', 'LumeViolet', 'LumeViolet', 'Neon', 'Neon', 'LightBladeRed', 'LightBladeRed')[k] if k < alto else 'VeilDeep'), 0, 'g' if k < alto else 'k')
    cx(p, -0.95, 0.45, -0.42, 0.95, 0.48, 0.28, 'ClothBlack', 0)
    for g in (-0.6, 0.45):
        cx(p, g - 0.2, 0.48, -0.36, g + 0.2, 0.76, -0.02, 'WoodLight', 0.01)
        for q in range(12): cx(p, g - 0.17 + q * 0.028, 0.5, -0.34, g - 0.152 + q * 0.028, 0.8 + 0.01 * (q % 3), -0.04, ('ClothRed', 'EyeWhite', 'ClothBlue', 'ClothYellow', 'ClothPink', 'ClothBlack')[(q * 5 + (g > 0)) % 6], 0)
    for x in (-0.62, 0.62):
        macio(p, x - 0.25, 1.02, -0.34, x + 0.25, 1.09, 0.14, 'SteelGrayLight', 0.02, 0.01, 2)
        tor(p, [(0.175, 1.088), (0.18, 1.1), (0.175, 1.112)], lambda k, q: ('SteelGrayDark', 'EyeWhite')[q % 2] if k == 0 else 'SteelGrayDark', 36, (x + 0.04, 0, -0.1), liso=False)
        tor(p, [(0.165, 1.112), (0.165, 1.117), (0.13, 1.119), (0.128, 1.117), (0.095, 1.119), (0.093, 1.117), (0.055, 1.119)], 'Black', 30, (x + 0.04, 0, -0.1))
        tor(p, [(0.054, 1.117), (0.052, 1.121)], ('ClothRed', 'ClothYellow')[x > 0], 18, (x + 0.04, 0, -0.1)), tor(p, [(0.006, 1.12), (0.004, 1.132)], 'SteelGrayLight', 6, (x + 0.04, 0, -0.1))
        tor(p, [(0.036, 1.088), (0.032, 1.12), (0.02, 1.135)], 'SteelGrayDark', 14, (x - 0.19, 0, -0.27))
        tubo(p, [(x - 0.19, 1.14, -0.31), (x - 0.19, 1.14, -0.05), (x - 0.12, 1.125, 0.0)], 0.007, 'SteelGrayLight', 6, 0.06)
        cx(p, x - 0.13, 1.118, -0.02, x - 0.1, 1.132, 0.025, 'ClothBlack', 0)
        cx(p, x + 0.2, 1.089, -0.3, x + 0.225, 1.094, -0.05, 'ClothBlack', 0), cx(p, x + 0.198, 1.09, -0.2, x + 0.227, 1.105, -0.17, 'EyeWhite', 0)
        tor(p, [(0.018, 1.088), (0.018, 1.096)], 'LightBladeRed', 10, (x - 0.2, 0, 0.1), em='g')
    macio(p, -0.3, 1.02, -0.34, 0.3, 1.12, 0.14, 'SteelGrayDark', 0.02, 0.01, 2)
    for q in range(5):
        for k in range(3): tor(p, [(0.014, 1.12), (0.012, 1.138), (0.004, 1.14)], ('ClothRed', 'EyeWhite', 'LumeCyan')[k], 9, (-0.22 + q * 0.11, 0, 0.09 - k * 0.06))
        cx(p, -0.224 + q * 0.11, 1.119, -0.29, -0.216 + q * 0.11, 1.123, -0.09, 'Black', 0)
        z = -0.27 + 0.13 * rng.random()
        cx(p, -0.238 + q * 0.11, 1.122, z, -0.202 + q * 0.11, 1.14, z + 0.022, 'EyeWhite', 0)
    tubo(p, [(0.27, 1.02, 0.2), (0.27, 1.34, 0.2), (0.2, 1.44, 0.12), (0.12, 1.4, 0.04)], 0.008, 'ClothBlack', 6, 0.12, 4), tor(p, [(0.012, 0), (0.035, 0.05)], 'ClothRed', 10, (0.12, 1.36, 0.02)), tor(p, [(0.026, 0.0), (0.02, 0.012)], 'Flash', 9, (0.12, 1.352, 0.02), em='g')
    fone = [(-0.02 + math.cos(math.radians(a)) * 0.09, 1.125 + 0.02, 0.27 + math.sin(math.radians(a)) * 0.09) for a in range(-10, 191, 20)]
    tubo(p, [(x, 1.04, z) for x, _, z in fone], 0.011, 'ClothBlack', 7)
    for s in (-1, 1): tor(p, [(0.035, -0.02), (0.042, 0), (0.035, 0.022)], 'ClothPink', 12, (-0.02 + s * 0.09, 1.045, 0.25), 'x')
    for s in (-1, 1):
        x = s * 1.34
        macio(p, x - 0.265, 0, -0.32, x + 0.265, 1.8, 0.3, 'ClothBlack', 0.04, 0.02, 3)
        macio(p, x - 0.235, 0.05, 0.292, x + 0.235, 1.76, 0.312, 'SteelGrayDark', 0.03, 0.006, 3, 1, eixo='z')
        for y, r in ((0.32, 0.205), (0.8, 0.205), (1.22, 0.13)):
            tor(p, [(r, 0.305), (r, 0.33), (r * 0.94, 0.338), (r * 0.88, 0.33), (r * 0.8, 0.318), (r * 0.35, 0.29)], lambda k, q: 'SteelGrayLight' if k < 2 else 'ClothBlack', 24, (x, y, 0), 'z', tampas=(False, True))
            tor(p, [(r * 0.35, 0.29), (r * 0.3, 0.312), (r * 0.15, 0.325), (0.004, 0.328)], 'SteelGrayLight', 14, (x, y, 0), 'z', tampas=(False, True))
            aro(p, (x, y, 0.33), r * 1.03, 0.007, 'Neon' if s > 0 else 'LumeCyan', 'z', 26, 5, 'g')
            rebites(p, [(x + math.cos(a) * r * 0.97, y + math.sin(a) * r * 0.97, 0.334) for a in (0.785, 2.356, 3.927, 5.498)], 'z', 0.009, 'EyeWhite')
        macio(p, x - 0.17, 1.44, 0.31, x + 0.17, 1.68, 0.322, 'ClothBlack', 0.03, 0.004, 3, 1, eixo='z')
        for k in range(5): cx(p, x - 0.15, 1.465 + k * 0.042, 0.32, x + 0.15, 1.48 + k * 0.042, 0.336, 'SteelGrayLight', 0)
        for g in (-1, 1): macio(p, x + g * 0.262, 1.1, -0.1, x + g * 0.272, 1.2, 0.1, 'SteelGrayLight', 0.02, 0.002, 2, 1, eixo='x')


@cid('bl_sofa_curvo', 3.12, 1.52, 0.94, 'sofá em meia-lua de boate, encosto em gomos', variantes=2, solido=[(-1.5, 0, -0.75, 1.5, 0.9, 0.05), (-1.5, 0, 0.05, -0.9, 0.9, 0.7), (0.9, 0, 0.05, 1.5, 0.9, 0.7)])
def sofaCurvo(p, rng, i):
    cor, claro_, vies = (('ClothPink', 'BlossomPink', 'Neon'), ('ClothNavy', 'VeilDeep', 'LumeCyan'))[i]
    gomos_, por = 17, 6
    n = gomos_ * por
    ponto = lambda a, r, y: (math.cos(a) * r, y, -math.sin(a) * (r - 0.05) * 0.96 + 0.72)
    linhas = []
    for k in range(n + 1):
        a = math.pi * k / n
        inchado = abs(math.sin(math.pi * k / por))
        t = 0.045 * (1 - inchado ** 0.5 if k % por else 1)
        perfil = [(1.3, 0.4), (1.235 + t * 0.6, 0.45), (1.2 + t, 0.56), (1.22 + t, 0.72), (1.265 + t, 0.85), (1.33 + t * 0.6, 0.925 - t * 0.5), (1.42, 0.94 - t * 0.6), (1.5, 0.9), (1.525, 0.82), (1.51, 0.5), (1.505, 0.1), (1.4, 0.1)]
        linhas.append([ponto(a, r, y) for r, y in perfil])
    p.aneis(linhas, cor, liso=True)
    partes = 5
    for q in range(partes):
        a0, a1 = math.pi * q / partes + 0.006, math.pi * (q + 1) / partes - 0.006
        m = 8
        grade = []
        for k in range(m + 1):
            t = k / m
            a = a0 + (a1 - a0) * t
            aperta = 0.0 if 0 < k < m else 1.0
            sobe = 0.02 * math.sin(math.pi * t)
            perfil = [(0.895 + aperta * 0.02, 0.27), (0.865 + aperta * 0.03, 0.31), (0.86 + aperta * 0.03, 0.4), (0.885 + aperta * 0.03, 0.45 - aperta * 0.015), (0.95, 0.475 + sobe - aperta * 0.02), (1.12, 0.48 + sobe - aperta * 0.02), (1.28, 0.46), (1.3, 0.3)]
            grade.append([ponto(a, r, y) for r, y in perfil])
        p.aneis(grade, cor, liso=True)
        for u in (a0 + 0.004, a1 - 0.004): tubo(p, [ponto(u, r, y) for r, y in ((0.9, 0.29), (0.885, 0.4), (0.92, 0.445), (1.0, 0.465), (1.2, 0.468))], 0.008, claro_, 5)
    chapa = [[ponto(math.pi * k / 36, r, y) for r, y in ((0.93, 0.07), (0.9, 0.09), (0.9, 0.29), (1.47, 0.29), (1.47, 0.07))] for k in range(37)]
    p.aneis(chapa, 'ClothBlack')
    p.aneis([[ponto(math.pi * k / 24 * 0.98 + 0.03, r, y) for r, y in ((1.0, 0.0), (1.0, 0.075), (1.42, 0.075), (1.42, 0.0))] for k in range(25)], 'SteelGrayDark')
    tubo(p, [ponto(math.pi * k / 36, 0.892, 0.18) for k in range(37)], 0.014, vies, 6, em='g')
    tubo(p, [ponto(math.pi * k / 36, 1.51, 0.12) for k in range(37)], 0.014, 'Gold', 6)
    for s, a in ((-1, math.pi), (1, 0.0)):
        tubo(p, [ponto(a, r, y) for r, y in ((1.3, 0.4), (1.225, 0.5), (1.225, 0.72), (1.3, 0.88), (1.42, 0.92), (1.5, 0.86), (1.49, 0.5))], 0.014, claro_, 6)
    for a, c, g in ((0.5, claro_, 12), (2.35, 'Gold', -20)):
        x, y, z = ponto(a, 1.13, 0.64)
        with p.frame(x, y, z, math.degrees(a) - 90): travesseiro(p, (0, 0, 0), 0.36, 0.13, 0.34, c, (g, 66, 0), 5, vies='EyeWhite')


@cid('bl_mesa_boate', 0.78, 0.78, 0.90, 'mesinha redonda acesa com taças', tampos=[(0.7, -0.25, 0.25, -0.25, 0.25)], luz=(0, 0.78, 0), brilho=('Neon', 3.0, 0.7), variantes=2)
def mesaBoate(p, rng, i):
    viva, outra = (('Neon', 'LumeCyan'), ('LumeCyan', 'Neon'))[i]
    tor(p, [(0.25, 0), (0.255, 0.012), (0.24, 0.028), (0.1, 0.05), (0.05, 0.075), (0.036, 0.13), (0.036, 0.56), (0.07, 0.61), (0.2, 0.638)], 'SteelGrayLight', 20)
    for y in (0.2, 0.36, 0.52): tor(p, [(0.038, y - 0.012), (0.048, y), (0.038, y + 0.012)], 'Gold', 14)
    aro(p, (0, 0.036, 0), 0.2, 0.012, viva, 'y', 26, 6, 'g')
    tor(p, [(0.3, 0.632), (0.37, 0.64), (0.385, 0.652)], 'ClothBlack', 28)
    tor(p, [(0.382, 0.65), (0.39, 0.656), (0.39, 0.672), (0.382, 0.678)], viva, 28, em='g')
    tor(p, [(0.384, 0.677), (0.386, 0.69), (0.375, 0.7), (0.32, 0.7)], 'ClothBlack', 28)
    tor(p, [(0.322, 0.699), (0.318, 0.7015), (0.12, 0.7015), (0.116, 0.699)], 'VeilDeep', 28, tampas=(False, False))
    tor(p, [(0.117, 0.699), (0.114, 0.7025)], viva, 20, em='g')
    taca(p, 0.15, 0.7, 0.1, 'LightBladeRed')
    taca(p, -0.12, 0.7, -0.1, outra)
    for x, y, z in ((0.19, 0.898, 0.1), (-0.08, 0.898, -0.1)): bolha(p, (x, y - 0.01, z), 0.014, 'ClothRed', 8, 5)
    tor(p, [(0.05, 0.7), (0.058, 0.712), (0.055, 0.722), (0.035, 0.708)], 'Frost', 14, (-0.16, 0, 0.14), tampas=(True, True))
    with p.frame(0.16, 0.703, -0.14, 30): cx(p, -0.045, 0, -0.03, 0.045, 0.014, 0.03, 'HullRed', 0.0), cx(p, -0.046, 0.004, 0.029, 0.046, 0.01, 0.032, 'WoodDark', 0)


@cid('bl_flipper', 0.80, 1.52, 1.86, 'máquina de fliperama acesa, com campo, flippers e placar', variantes=3, frente=0.7, luz=(0, 1.5, 0.3), brilho=('LumeViolet', 3.5, 0.8))
def flipper(p, rng, i):
    a, b, c, fundo = (('ClothRed', 'LightBladeRed', 'ClothYellow', 'ClothNavy'), ('ClothNavy', 'LumeCyan', 'ClothPink', 'VeilDeep'), ('TrinitMid', 'LightBladeGreen', 'ClothOrange', 'PineDark'))[i]
    topo = lambda z: 0.94 + (0.68 - z) * 0.118
    for x in (-1, 1):
        for z in (-0.58, 0.62):
            ripa(p, (x * 0.335, 0.05, z), (x * 0.335, 0.72, z), 0.05, 0.05, 'SteelGrayLight', 0.012)
            tor(p, [(0.036, 0), (0.03, 0.02), (0.012, 0.026), (0.012, 0.06)], 'SteelGrayDark', 10, (x * 0.335, 0, z))
            rebites(p, [(x * 0.362, y, z) for y in (0.6, 0.68)], 'x', 0.012, 'SteelGrayDark', x)
    base = [(-0.68, 0.62), (0.68, 0.62), (0.68, 0.93), (-0.68, 1.09)]
    for s in (-1, 1): p.prisma([(-0.68, 0.62), (0.7, 0.62), (0.7, topo(0.7)), (-0.68, topo(-0.68))], 'x', s * 0.305, s * 0.345, a)
    p.prisma([(-0.68, 0.62), (0.7, 0.62), (0.7, topo(0.7) - 0.06), (-0.68, topo(-0.68) - 0.06)], 'x', -0.306, 0.306, a)
    cx(p, -0.345, 0.62, 0.66, 0.345, topo(0.7) + 0.004, 0.72, a, 0.012)
    for s in (-1, 1): tubo(p, [(s * 0.325, topo(0.7) + 0.012, 0.7), (s * 0.325, topo(-0.6) + 0.012, -0.6)], 0.014, 'SteelGrayLight', 7)
    tubo(p, [(-0.33, topo(0.7) + 0.012, 0.705), (0.33, topo(0.7) + 0.012, 0.705)], 0.02, 'SteelGrayLight', 8)
    for s in (-1, 1):
        for q in range(3): p.prisma([(-0.6 + q * 0.42, 0.7), (-0.34 + q * 0.42, 0.7), (-0.2 + q * 0.42, 0.88), (-0.46 + q * 0.42, 0.88)], 'x', s * 0.343, s * 0.35, (b if q == 1 else c) if q % 2 else c)
    em = lambda x, z, h=0.0: (x, topo(z) - 0.052 + h, z)
    p.face([em(0.3, 0.655), em(0.3, -0.52), em(-0.3, -0.52), em(-0.3, 0.655)][::1], fundo)
    inclina = -math.degrees(math.atan(0.118))
    with p.frame(0, topo(0) - 0.052, 0, 0, -inclina):
        def lampada(x, z, r, cor): tor(p, [(r, 0.0), (r * 0.7, 0.003)], cor, 8, (x, 0, z), em='g')
        for x, z in ((-0.11, -0.24), (0.1, -0.27), (-0.005, -0.1)):
            tor(p, [(0.05, 0), (0.05, 0.008), (0.03, 0.01), (0.03, 0.04)], 'EyeWhite', 14, (x, 0, z))
            tor(p, [(0.052, 0.038), (0.054, 0.046), (0.03, 0.054)], b, 14, (x, 0, z), em='g')
            tor(p, [(0.024, 0.052), (0.02, 0.057)], c, 10, (x, 0, z))
        for s in (-1, 1):
            with p.frame(s * 0.115, 0.018, 0.44, -s * 28): p.prisma([(s * 0.02 * k_, v) for k_, v in ((-1, 0.018), (4.2, 0.009), (4.6, 0.0), (4.2, -0.009), (-1, -0.018))], 'y', -0.012, 0.014, c)
            tubo(p, [(s * 0.2, 0.012, 0.16), (s * 0.2, 0.012, 0.36), (s * 0.12, 0.012, 0.42)], 0.008, 'SteelGrayLight', 6, 0.03)
            p.prisma([(s * 0.165, 0.2), (s * 0.165, 0.33), (s * 0.1, 0.36)], 'y', 0.0, 0.03, a)
            tubo(p, [(s * 0.17, 0.034, 0.19), (s * 0.09, 0.034, 0.365)], 0.006, 'EyeWhite', 5)
            for q in range(4): lampada(s * (0.03 + q * 0.03), 0.06 + q * 0.06, 0.012, ('HotSpark', b)[q % 2])
        for q in range(5): cx(p, -0.24 + q * 0.03, 0, -0.42 + q * 0.012, -0.22 + q * 0.03, 0.035, -0.41 + q * 0.012, c, 0)
        tubo(p, [(0.24, 0.01, 0.6), (0.24, 0.02, -0.38), (0.14, 0.02, -0.48), (-0.14, 0.02, -0.48), (-0.24, 0.012, -0.36), (-0.24, 0.01, 0.1)], 0.008, 'SteelGrayLight', 6, 0.1, 4)
        tubo(p, [(-0.2, 0.012, 0.08), (-0.2, 0.05, -0.12), (-0.18, 0.05, -0.34)], 0.022, 'LumeWhite', 6, 0.05)
        bolha(p, (0.268, 0.016, 0.5), 0.014, 'SteelGrayLight', 9, 6)
        for q in range(7): lampada(0, 0.3 - q * 0.05, 0.009, 'Flash')
    p.v.face([em(0.306, 0.66, 0.052), em(0.306, -0.53, 0.052), em(-0.306, -0.53, 0.052), em(-0.306, 0.66, 0.052)], 'Glass')
    tor(p, [(0.022, 0.72), (0.022, 0.728), (0.009, 0.732), (0.009, 0.765), (0.022, 0.77), (0.02, 0.785)], 'SteelGrayLight', 12, (0.26, 0.83, 0), 'z', tampas=(False, True))
    for s in (-1, 1): tor(p, [(0.018, s * 0.344), (0.016, s * 0.362)], b, 10, (0, 0.86, 0.58), 'x', em='g')
    macio(p, -0.13, 0.65, 0.715, 0.13, 0.85, 0.732, 'SteelGrayDark', 0.02, 0.006, 2, 1, eixo='z')
    for x in (-0.05, 0.05): cx(p, x - 0.022, 0.75, 0.73, x + 0.022, 0.81, 0.738, 'LightBladeRed', 0, 'g'), cx(p, x - 0.004, 0.76, 0.737, x + 0.004, 0.8, 0.741, 'Black', 0)
    macio(p, -0.36, topo(-0.6) - 0.02, -0.74, 0.36, 1.16, -0.5, a, 0.03, 0.01, 2)
    macio(p, -0.38, 1.14, -0.75, 0.38, 1.82, -0.53, a, 0.05, 0.016, 3, eixo='z')
    macio(p, -0.345, 1.175, -0.535, 0.345, 1.785, -0.518, 'SteelGrayLight', 0.03, 0.006, 3, 1, eixo='z')
    macio(p, -0.325, 1.195, -0.525, 0.325, 1.765, -0.51, fundo, 0.025, 0.004, 3, 1, eixo='z')
    circ = lambda x, y, r, n=20: [(x + math.cos(math.tau * q / n) * r, y + math.sin(math.tau * q / n) * r) for q in range(n)]
    z = -0.511
    if i == 0:
        p.prisma([(math.cos(math.radians(k * 9)) * (0.21 if k % 2 else 0.155), 1.42 + math.sin(math.radians(k * 9)) * (0.21 if k % 2 else 0.155)) for k in range(21)], 'z', z, z + 0.007, 'ClothOrange', em='g')
        p.prisma(circ(0, 1.42, 0.125)[:11], 'z', z, z + 0.012, 'Gold', em='g')
        for q in range(3): p.prisma([(-0.3, 1.39 - q * 0.03), (0.3, 1.39 - q * 0.03), (0.3, 1.405 - q * 0.03), (-0.3, 1.405 - q * 0.03)], 'z', z, z + 0.016, ('LumeCyan', 'LumeBlue', 'LumeBlueDeep')[q], em='g')
    elif i == 1:
        lua = [(math.cos(math.radians(t)) * 0.125, 1.455 + math.sin(math.radians(t)) * 0.125) for t in range(60, 301, 20)] + [(0.038 + math.cos(math.radians(t)) * 0.104, 1.455 + math.sin(math.radians(t)) * 0.104) for t in range(290, 69, -20)]
        for q in range(12): p.prisma([lua[q], lua[q + 1], lua[23 - q], lua[24 - q]], 'z', z, z + 0.01, 'Flash', em='g')
        for q in range(7): p.prisma([(x_ + math.sin(math.tau * k / 8) * (0.03 if k % 2 == 0 else 0.01), y_ + math.cos(math.tau * k / 8) * (0.03 if k % 2 == 0 else 0.01)) for x_, y_ in ((((-0.24, 1.62), (0.2, 1.65), (0.25, 1.45), (-0.27, 1.42), (0.1, 1.5), (0.15, 1.34), (-0.2, 1.33))[q]),) for k in range(8)], 'z', z, z + 0.008, 'Neon', em='g')
    else:
        for q in range(3):
            onda = [(-0.31 + 0.62 * k / 16, 1.34 + q * 0.065 + 0.03 * math.sin(k * 0.8 + q)) for k in range(17)]
            for k in range(16): p.prisma([onda[k], onda[k + 1], (onda[k + 1][0], onda[k + 1][1] + 0.03), (onda[k][0], onda[k][1] + 0.03)], 'z', z, z + 0.007 + q * 0.002, ('LumeBlue', 'LumeCyan', 'LumeTeal')[q], em='g')
        p.prisma([(-0.02, 1.52), (0.16, 1.52), (0.12, 1.48), (0.0, 1.48)], 'z', z, z + 0.012, 'ClothRed'), p.prisma([(0.05, 1.54), (0.05, 1.68), (0.15, 1.54)], 'z', z, z + 0.012, 'EyeWhite', em='g')
    letreiro(p, ('SOL', 'LUA', 'MAR')[i], (0.0, 1.695, z + 0.018), 0.09, 'EyeWhite', c, 0.012, 'g', 0.4, 0.02) if i != 2 else letreiro(p, 'MAR', (-0.15, 1.65, z + 0.018), 0.1, 'EyeWhite', c, 0.012, 'g', 0.23, 0.02)
    for q in range(3):
        x = -0.2 + q * 0.2
        cx(p, x - 0.085, 1.205, z, x + 0.085, 1.265, z + 0.008, 'Black', 0)
        p.texto(('0470', '1985', '7700')[q], (x, 1.235, z + 0.01), 0.036, 'LightBladeRed', em='g', largura=0.14)
    for q in range(9): bolha(p, (-0.32 + q * 0.08, 1.8, -0.53), 0.012, ('HotSpark', b)[q % 2], 6, 4, 'g')


@cid('bl_caca_niquel', 0.70, 0.68, 1.75, 'caça-níquel de alavanca, com rolos, bandeja e letreiro', variantes=3, frente=0.7, luz=(0, 1.3, 0.5), brilho=('Gold', 3.0, 0.8))
def cacaNiquel(p, rng, i):
    cor, escuro, nome = (('ClothRed', 'HullRed', 'SORTE'), ('ClothNavy', 'VeilDeep', 'BINGO'), ('LichPurple', 'AlienShell', 'FORTUNA'))[i]
    macio(p, -0.3, 0, -0.3, 0.3, 0.09, 0.27, 'ClothBlack', 0.03, 0.012, 2)
    perfil = [(-0.3, 0.08), (0.25, 0.08), (0.25, 0.7), (0.3, 0.76), (0.3, 0.84), (0.16, 0.94), (0.1, 1.38), (0.1, 1.42), (-0.3, 1.42)]
    p.prisma(perfil, 'x', -0.285, 0.285, cor)
    for s in (-1, 1): tubo(p, [(s * 0.29, y, z) for z, y in perfil[1:8]], 0.016, 'Gold', 7)
    macio(p, -0.235, 0.14, 0.245, 0.235, 0.64, 0.262, escuro, 0.03, 0.006, 3, 1, eixo='z')
    for q in range(9):
        a = math.radians(20 * q + 10)
        c, s = math.cos(a), math.sin(a)
        p.prisma([(c * 0.05 - s * 0.008, 0.2 + s * 0.05 + c * 0.008), (c * 0.05 + s * 0.008, 0.2 + s * 0.05 - c * 0.008), (c * 0.2 + s * 0.03, 0.2 + s * 0.38 - c * 0.02), (c * 0.2 - s * 0.03, 0.2 + s * 0.38 + c * 0.02)], 'z', 0.258, 0.268, ('Gold', 'ClothOrange')[q % 2])
    tor(p, [(0.055, 0.255), (0.05, 0.275)], 'Gold', 14, (0, 0.2, 0), 'z')
    macio(p, -0.2, 0.66, 0.22, 0.2, 0.69, 0.35, 'SteelGrayLight', 0.02, 0.006, 2, 1)
    p.aneis([[(x * 0.2 * e, 0.69 + h, 0.285 + z * 0.065 * e) for x, z in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for e, h in ((1, 0.0), (1.04, 0.045), (0.96, 0.045), (0.9, 0.012))], 'SteelGrayLight')
    for q in range(13): tor(p, [(0.018, 0), (0.018, 0.005)], ('Gold', 'Coin')[q % 2], 9, (rng.uniform(-0.15, 0.15), 0.703 + 0.005 * (q % 4), 0.285 + rng.uniform(-0.035, 0.035)))
    with p.frame(0, 0.885, 0.235, 0, -54):
        for q, c in enumerate(('HotSpark', 'LightBladeRed', 'LumeCyan', 'LightBladeGreen')): tor(p, [(0.03, 0), (0.03, 0.012)], 'SteelGrayLight', 12, (-0.18 + q * 0.12, 0, 0), 'z'), tor(p, [(0.023, 0.01), (0.021, 0.024), (0.012, 0.028)], c, 12, (-0.18 + q * 0.12, 0, 0), 'z', em='g')
    with p.frame(0, 1.16, 0.142, 0, -7.8):
        macio(p, -0.255, -0.16, -0.02, 0.255, 0.16, 0.022, 'Gold', 0.03, 0.008, 3, 1, eixo='z')
        macio(p, -0.235, -0.14, 0.0, 0.235, 0.14, 0.026, 'ClothBlack', 0.02, 0.004, 2, 1, eixo='z')
        for q in range(3):
            x = -0.15 + q * 0.15
            arco_ = [(-0.115 + 0.23 * k / 8, 0.026 + 0.03 * math.sin(math.pi * k / 8)) for k in range(9)]
            p.aneis([[(xx, y, z) for y, z in arco_] + [(xx, 0.115, 0.012), (xx, -0.115, 0.012)] for xx in (x - 0.063, x + 0.063)], 'EyeWhite', em='k')
            for k, y in enumerate((-0.077, 0, 0.077)):
                z = 0.026 + 0.03 * math.sin(math.pi * (y + 0.115) / 0.23)
                g = (q * 2 + k * 3 + i) % 4 if k != 1 else (0 if i == 0 else 3 if i == 1 else 1)
                with p.frame(x, y, z, 0, -y * 220):
                    if g == 0: p.texto('7', (0, 0, 0.003), 0.062, 'Red')
                    elif g == 1:
                        for s in (-1, 1): tor(p, [(0.013, 0), (0.011, 0.005)], 'Red', 9, (s * 0.014, -0.01, 0), 'z')
                        ripa(p, (0.014, 0, 0.002), (0.0, 0.026, 0.002), 0.004, 0.003, 'LeafDark', 0), ripa(p, (-0.014, 0, 0.002), (0.0, 0.026, 0.002), 0.004, 0.003, 'LeafDark', 0)
                    elif g == 2: p.prisma([(0, 0.028), (0.026, 0), (0, -0.028), (-0.026, 0)], 'z', 0, 0.005, 'ClothBlue')
                    else: p.prisma([(-0.02, 0.0), (-0.012, 0.024), (0.012, 0.024), (0.02, 0.0), (0.03, -0.018), (-0.03, -0.018)], 'z', 0, 0.005, 'BlossomYellowDark')
        cx(p, -0.24, -0.004, 0.058, 0.24, 0.004, 0.062, 'Red', 0)
    n = 22
    arcoTopo = [(math.cos(math.pi * q / n) * 0.3, 1.41 + math.sin(math.pi * q / n) * 0.32) for q in range(n + 1)]
    p.prisma(arcoTopo, 'z', -0.27, 0.12, 'Gold')
    p.prisma([(x * 0.86, 1.42 + (y - 1.41) * 0.84) for x, y in arcoTopo], 'z', 0.115, 0.135, escuro)
    letreiro(p, nome, (0, 1.505, 0.139), 0.09, 'Gold', 'ClothOrange', 0.0, 'g', 0.4, 0.02)
    p.prisma([(math.sin(math.tau * k / 10) * (0.05 if k % 2 == 0 else 0.022), 1.632 + math.cos(math.tau * k / 10) * (0.05 if k % 2 == 0 else 0.022)) for k in range(10)], 'z', 0.13, 0.146, 'Gold', em='g')
    for q in range(11):
        a = math.pi * (q + 0.5) / 11
        bolha(p, (math.cos(a) * 0.28, 1.41 + math.sin(a) * 0.298, 0.122), 0.0165, ('Flash', 'HotSpark')[q % 2], 7, 4, 'g')
    tor(p, [(0.02, -0.31), (0.035, -0.31)], 'SteelGrayDark', 12, (0, 1.0, -0.02), 'x')
    tor(p, [(0.05, 0.28), (0.05, 0.31), (0.035, 0.322)], 'SteelGrayLight', 14, (0, 1.0, -0.02), 'x')
    tubo(p, [(0.31, 1.0, -0.02), (0.336, 1.0, -0.02), (0.336, 1.36, 0.06)], 0.012, 'SteelGrayLight', 8, 0.03)
    bolha(p, (0.336, 1.39, 0.067), 0.034, 'Red', 14, 9)


@cid('bl_roleta', 2.50, 1.30, 1.06, 'mesa de roleta com fichas, pano marcado e roda', frente=0.5)
def roleta(p, rng, i):
    for x in (-0.86, 0.86):
        for z in (-0.36, 0.36): tor(p, [(0.05, 0), (0.06, 0.03), (0.035, 0.08), (0.05, 0.2), (0.075, 0.36), (0.045, 0.52), (0.04, 0.58), (0.07, 0.63), (0.07, 0.74)], 'WoodDark', 14, (x, 0, z))
        ripa(p, (x, 0.18, -0.36), (x, 0.18, 0.36), 0.05, 0.05, 'WoodDark', 0.01)
    ripa(p, (-0.86, 0.18, 0), (0.86, 0.18, 0), 0.05, 0.05, 'WoodDark', 0.01)
    macio(p, -1.12, 0.66, -0.52, 1.12, 0.8, 0.52, 'WoodDark', 0.2, 0.012, 5)
    for x in (-0.6, 0, 0.6): macio(p, x - 0.22, 0.69, 0.515, x + 0.22, 0.77, 0.53, 'WoodLight', 0.02, 0.006, 2, 1, eixo='z')
    macio(p, -1.2, 0.79, -0.6, 1.2, 0.865, 0.6, 'WoodLight', 0.28, 0.014, 6)
    macio(p, -1.12, 0.86, -0.52, 1.12, 0.871, 0.52, 'PaintGreen', 0.22, 0.003, 6, 1)
    volta = quinas(2.32, 1.12, 0.25, 6)
    tubo(p, [(u, 0.885, v) for u, v in volta], 0.045, 'ClothBrown', 9, fechado=True, achata=0.85)
    y = 0.8735
    x0, z0, lx, lz = -0.22, -0.27, 0.098, 0.13
    vermelho = (1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36)
    p.k.face([(x0 - 0.012, y - 0.0012, z0 - 0.012), (x0 - 0.012, y - 0.0012, z0 + lz * 3 + 0.012), (x0 + lx * 12 + 0.012, y - 0.0012, z0 + lz * 3 + 0.012), (x0 + lx * 12 + 0.012, y - 0.0012, z0 - 0.012)], 'EyeWhite')
    for a in range(12):
        for b in range(3):
            u, v, num = x0 + a * lx, z0 + b * lz, a * 3 + 3 - b
            p.k.face([(u + 0.004, y, v + 0.004), (u + 0.004, y, v + lz - 0.004), (u + lx - 0.004, y, v + lz - 0.004), (u + lx - 0.004, y, v + 0.004)], 'ClothRed' if num in vermelho else 'Black')
            with p.frame(u + lx / 2, y + 0.0015, v + lz / 2, 0, -90): p.texto(str(num), (0, 0, 0), 0.052, 'EyeWhite', largura=0.07)
    for a in range(3):
        u = x0 + a * lx * 4
        cx(p, u + 0.003, 0.871, z0 + lz * 3 + 0.016, u + lx * 4 - 0.003, y, z0 + lz * 3 + 0.02, 'EyeWhite', 0), cx(p, u + 0.003, 0.871, z0 + lz * 3 + 0.1, u + lx * 4 - 0.003, y, z0 + lz * 3 + 0.104, 'EyeWhite', 0), cx(p, u + 0.003, 0.871, z0 + lz * 3 + 0.016, u + 0.007, y, z0 + lz * 3 + 0.104, 'EyeWhite', 0)
        with p.frame(u + lx * 2, y, z0 + lz * 3 + 0.06, 0, -90): p.texto(('1 A 12', '13 A 24', '25 A 36')[a], (0, 0, 0.0005), 0.04, 'Gold', largura=0.3)
    c = (-0.7, 0, 0)
    tor(p, [(0.4, 0.868), (0.42, 0.9), (0.43, 0.955), (0.41, 0.975), (0.385, 0.965), (0.36, 0.92), (0.33, 0.9)], 'WoodDark', 36, c, tampas=(True, False))
    tor(p, [(0.405, 0.968), (0.4, 0.98), (0.392, 0.968)], 'Gold', 36, c, tampas=(False, False))
    m = 37
    for q in range(m):
        a, b = math.tau * q / m, math.tau * (q + 1) / m
        P = lambda t, r, h: (c[0] + math.cos(t) * r, h, math.sin(t) * r)
        p.k.face([P(a, 0.2, 0.9), P(b, 0.2, 0.9), P(b, 0.335, 0.905), P(a, 0.335, 0.905)], 'PaintGreen' if q == 0 else ('ClothRed', 'Black')[q % 2])
        ripa(p, P(a, 0.2, 0.906), P(a, 0.27, 0.908), 0.004, 0.014, 'Gold', 0, 'd')
    aro(p, (c[0], 0.908, 0), 0.2, 0.006, 'Gold', 'y', 30, 5), aro(p, (c[0], 0.909, 0), 0.272, 0.005, 'Gold', 'y', 36, 5)
    tor(p, [(0.2, 0.9), (0.12, 0.93), (0.05, 0.945), (0.03, 0.97), (0.035, 1.0), (0.015, 1.02), (0.02, 1.04), (0.004, 1.055)], lambda k, q: 'WoodLight' if k < 2 else 'Gold', 24, c)
    for q in range(4): tubo(p, [(c[0], 0.985, 0), (c[0] + math.cos(q * math.pi / 2 + 0.4) * 0.09, 0.985, math.sin(q * math.pi / 2 + 0.4) * 0.09)], 0.007, 'Gold', 6), bolha(p, (c[0] + math.cos(q * math.pi / 2 + 0.4) * 0.09, 0.985, math.sin(q * math.pi / 2 + 0.4) * 0.09), 0.013, 'Gold', 8, 5)
    bolha(p, (c[0] + 0.24, 0.916, 0.11), 0.011, 'EyeWhite', 9, 6)
    def ficha(x, z, k, cor, h=0.8735):
        for q in range(k): tor(p, [(0.024, h + q * 0.0085), (0.024, h + q * 0.0085 + 0.0075)], lambda a, s: ('EyeWhite', cor)[(s // 2) % 3 > 0] if a == 0 else cor, 12, (x + 0.002 * (q % 2), 0, z), liso=False)
    for x, z, k, cor in ((0.0, -0.08, 4, 'ClothBlue'), (0.28, 0.08, 2, 'ClothRed'), (0.56, -0.18, 6, 'ClothYellow'), (0.42, 0.18, 3, 'LichPurple'), (0.85, 0.02, 5, 'ClothBlue'), (-0.1, 0.4, 7, 'ClothRed'), (-0.04, 0.42, 9, 'ClothYellow'), (0.02, 0.39, 5, 'ClothBlue')): ficha(x, z, k, cor)
    with p.frame(0.5, 0.878, -0.4, 74): tubo(p, [(0, 0.008, -0.42), (0, 0.008, 0.36)], 0.007, 'WoodLight', 6), cx(p, -0.09, 0, 0.35, 0.09, 0.028, 0.37, 'WoodDark', 0)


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


@cid('bl_pedalinho', 1.66, 2.86, 1.97, 'pedalinho em forma de cisne; água em y 0,3', fora=True, variantes=2, solido=[(-0.8, 0, -1.2, 0.8, 0.7, 0.9)])
def pedalinho(p, rng, i):
    fm.livre(p)
    cor, sombra, faixa, banco_ = (('EyeWhite', 'SnowShadow', 'LabTeal', 'LabTeal'), ('BlossomPink', 'BlossomPinkDark', 'EyeWhite', 'EyeWhite'))[i]
    p.fundo = True
    perfil = ((-1.36, 0.02, 0.66, 0.97), (-1.2, 0.3, 0.3, 0.88), (-0.95, 0.55, 0.12, 0.76), (-0.55, 0.7, 0.03, 0.66), (-0.05, 0.745, 0.0, 0.62), (0.42, 0.7, 0.01, 0.62), (0.78, 0.55, 0.06, 0.66), (1.05, 0.34, 0.17, 0.72), (1.2, 0.15, 0.36, 0.78), (1.27, 0.02, 0.62, 0.8))
    m = 7

    def secao(z, w, y0, y1):
        fora_ = [(math.copysign(abs(math.sin(a)) ** 0.75, math.sin(a)) * w, y1 - (y1 - y0) * math.cos(a) ** 0.85 if math.cos(a) > 0 else y1, z) for a in (math.pi / 2 * (k / m - 1) for k in range(2 * m + 1))]
        raso = 0.86 if w > 0.5 else 0.5
        piso, wi = min(y1 - 0.03, max(0.35, y0 + 0.05)), max(0.008, w - 0.055)
        return fora_ + [(w - 0.012, y1 + 0.018, z), (wi, y1 + 0.012, z), (wi - 0.01, y1 - 0.03, z), (wi * raso, piso, z), (-wi * raso, piso, z), (-wi + 0.01, y1 - 0.03, z), (-wi, y1 + 0.012, z), (-w + 0.012, y1 + 0.018, z)]
    p.aneis([secao(*s) for s in perfil], lambda a, k: sombra if 2 * m + 2 < k < 2 * m + 6 else cor, (True, True), True)
    for s in (-1, 1): p.cano([(s * (w * 0.985 + 0.012), y1 - 0.075, z) for z, w, y0, y1 in perfil], [0.006, 0.016, 0.02, 0.022, 0.022, 0.022, 0.02, 0.016, 0.012, 0.005], faixa, 8)
    borda = lambda z: next(((a[1] + (c[1] - a[1]) * (z - a[0]) / (c[0] - a[0]), a[3] + (c[3] - a[3]) * (z - a[0]) / (c[0] - a[0])) for a, c in zip(perfil, perfil[1:]) if a[0] <= z <= c[0]), (0.1, 0.8))
    for zs, sobe in (((0.42, 0.52, 0.66, 0.82, 1.0, 1.14, 1.2), 0.1), ((-1.31, -1.2, -1.08, -0.92, -0.8, -0.72), 0.13)):
        fim = zs[0] if zs[0] > 0 else zs[-1]
        linhas = []
        for z in zs:
            w, y = borda(z)
            t = min(1, abs(z - fim) / 0.22)
            linhas.append([(math.sin(math.pi / 2 * u) * (w - 0.03), y - 0.02 + sobe * math.cos(math.pi / 2 * u) * (0.35 + 0.65 * t), z) for u in (-1, -0.66, -0.33, 0, 0.33, 0.66, 1)])
        fm.manta(p, linhas, cor)
        w, y = borda(fim)
        topo = linhas[0] if zs[0] > 0 else linhas[-1]
        fm.lamina(p, [topo, [(q[0], 0.34, fim) for q in topo]], cor)
    fm.pele(p, fm.seccoes([((0, 0.62, 0.84), 0.21, 0.2), ((0, 0.84, 1.03), 0.155, 0.15), ((0, 1.1, 1.08), 0.11, 0.11), ((0, 1.36, 0.98), 0.09, 0.09), ((0, 1.6, 0.88), 0.082, 0.082), ((0, 1.79, 0.92), 0.085, 0.085), ((0, 1.855, 1.03), 0.09, 0.085), ((0, 1.835, 1.13), 0.078, 0.072), ((0, 1.8, 1.2), 0.05, 0.045)], 3), cor, 16)
    fm.pele(p, fm.seccoes([((0, 1.82, 1.16), 0.058, 0.05), ((0, 1.785, 1.24), 0.05, 0.034, 0.03), ((0, 1.735, 1.35), 0.046, 0.018), ((0, 1.72, 1.4), 0.02, 0.01)], 2), 'BruteLight', 12)
    fm.pele(p, [((0, 1.865, 1.13), 0.02, 0.012), ((0, 1.872, 1.17), 0.034, 0.026), ((0, 1.85, 1.215), 0.018, 0.012)], 'EyeBlack', 10)
    for s in (-1, 1):
        fm.olho(p, (s * 0.076, 1.858, 1.08), 0.02, s, 'EyeWhite', aro='EyeBlack')
        asa = fm.seccoes([((s * 0.66, 0.72, 0.62), 0.05, 0.12, 0.1), ((s * 0.735, 0.8, 0.35), 0.05, 0.2, 0.2), ((s * 0.755, 0.84, -0.1), 0.042, 0.22, 0.24), ((s * 0.71, 0.88, -0.55), 0.032, 0.18, 0.2), ((s * 0.58, 0.97, -0.95), 0.018, 0.1, 0.1), ((s * 0.47, 1.03, -1.16), 0.006, 0.02, 0.02)], 2)
        fm.pele(p, asa, cor, 12)
        a0, a1 = (92, 268) if s > 0 else (88, -88)
        for t, comp, larg, c in ((0.66, 0.42, 0.13, sombra), (0.5, 0.36, 0.14, cor), (0.34, 0.3, 0.14, sombra), (0.19, 0.26, 0.13, cor), (0.05, 0.22, 0.11, sombra)): fm.plumagem(p, asa, t, t, 1, 5, a0, a1, comp, larg, (c, cor), 0.03, True, True)
        x = s * 0.31
        fm.chanfrado(p, x - 0.22, 0.32, -0.52, x + 0.22, 0.46, -0.1, cor, 0.03)
        fm.chanfrado(p, x - 0.205, 0.455, -0.5, x + 0.205, 0.53, -0.08, banco_, 0.03)
        with p.frame(x, 0.5, -0.53, 0, -12):
            fm.chanfrado(p, -0.205, -0.02, -0.045, 0.205, 0.48, 0.04, banco_, 0.035)
            for q in (-1, 0, 1): p.bloco(q * 0.12 - 0.008, 0.08, 0.034, q * 0.12 + 0.008, 0.42, 0.046, cor)
        p.cano([(x - 0.13, 0.42, 0.24), (x + 0.13, 0.42, 0.24)], 0.014, 'MetalLight', 8)
        for q in (-1, 1):
            c = (x + q * 0.07, 0.42 + q * 0.055, 0.24 + q * 0.05)
            p.barra((x + q * 0.055, 0.42, 0.24), (x + q * 0.055, c[1], c[2]), 0.012, 0.02, 'MetalLight')
            fm.chanfrado(p, c[0] - 0.045, c[1] - 0.013, c[2] - 0.035, c[0] + 0.045, c[1] + 0.013, c[2] + 0.035, 'EyeBlack', 0.006)
    fm.chanfrado(p, -0.05, 0.3, 0.17, 0.05, 0.47, 0.32, sombra, 0.02)
    p.cano([(0, 0.31, -0.12), (0, 0.6, -0.08), (0, 0.72, -0.02)], [0.016, 0.014, 0.014], 'MetalLight', 8)
    p.torno([(0.012, 0.7), (0.03, 0.72), (0.034, 0.75), (0.016, 0.785)], 'EyeBlack', 12, (0, 0, -0.015))
    for q in range(9): fm.pena(p, (0.05 * (q - 4), 0.86, -1.1), (0.085 * (q - 4), 1.2 - 0.018 * (q - 4) ** 2, -1.38 + 0.012 * abs(q - 4)), 0.14, (cor, sombra)[q % 2], lado=(1, 0, 0), curva=0.04)


@cid('bl_quiosque', 4.36, 4.36, 4.24, 'quiosque redondo de praia com teto de palha; atende em volta, entra por trás (-z)', fora=True, variantes=2, luz=(0, 2.4, 0), brilho=('TorchGlow', 9.0, 2.0), pegada=(-1.75, 0, -1.75, 1.75, 4.0, 1.75), solido=[(-1.55, 0, -1.1, 1.55, 1.05, 1.1), (-1.1, 0, -1.55, 1.1, 1.05, 1.55)], centra='')
def quiosque(p, rng, i):
    cor, faixa, nome = ((turquesa, 'White', 'COCO GELADO'), ('ClothPink', 'PlasterCream', 'CAIPIFRUTA'))[i]
    n = 30
    anel = lambda r, y: [(math.sin(math.tau * (q + 0.5) / n) * r, y, math.cos(math.tau * (q + 0.5) / n) * r) for q in range(n)]
    p.aneis([anel(1.68, 0), anel(1.68, 0.09), anel(1.62, 0.11)], 'Concrete')
    for q in range(n):
        a = math.tau * (q + 1) / n
        with p.frame(math.sin(a) * 1.545, 0, math.cos(a) * 1.545, math.degrees(a)): cx(p, -0.158, 0.1, -0.05, 0.158, 0.97, 0.045 + 0.006 * (q % 2), (cor, faixa)[q % 2], 0.012)
    p.aneis([anel(1.612, 0.1), anel(1.612, 0.2)], 'WoodDark', liso=True)
    p.aneis([anel(1.2, 0.965), anel(1.84, 0.965), anel(1.87, 0.99), anel(1.87, 1.02), anel(1.84, 1.045), anel(1.2, 1.045)], lambda a, q: 'WoodLight' if a != 4 else ('PlankLight', 'LogLight')[q % 2], (False, False))
    aro(p, (0, 1.005, 0), 1.885, 0.02, 'Rope', 'y', 40, 6)
    p.aneis([anel(1.44, 1.0), anel(1.44, 0.1), anel(0.02, 0.1)], lambda a, q: 'WoodDark' if a == 0 else ('PlankLight', 'PlankDark')[q % 2], (False, False), avesso=True)
    for q in range(6):
        a = math.tau * (q + 0.5) / 6
        x, z = math.sin(a) * 1.5, math.cos(a) * 1.5
        tubo(p, [(x, 0.95, z), (x * 0.99, 1.8, z * 0.99), (x, 2.75, z)], [0.066, 0.056, 0.06], 'BarkLight', 9)
        for y in (1.25, 1.9, 2.45): tor(p, [(0.062, y), (0.07, y + 0.02), (0.062, y + 0.04)], 'WoodDark', 9, (x * 0.993, 0, z * 0.993), em='d')
        aro(p, (x, 2.52, z), 0.066, 0.014, 'Rope', 'y', 10, 5, 'd')
        b = a + math.tau / 6
        ripa(p, (x, 2.66, z), (math.sin(b) * 1.5, 2.66, math.cos(b) * 1.5), 0.09, 0.11, 'WoodDark', 0.012)
        ripa(p, (x * 1.36, 2.42, z * 1.36), (0, 3.9, 0), 0.05, 0.07, 'WoodDark', 0.008)
        meio = (a + b) / 2
        f = [(math.sin(a + (b - a) * t) * 1.47, 2.55 - 0.16 * math.sin(math.pi * t), math.cos(a + (b - a) * t) * 1.47) for t in [k / 8 for k in range(9)]]
        tubo(p, f, 0.007, 'ClothBlack', 4, em='d')
        for k in range(1, 8): bolha(p, (f[k][0], f[k][1] - 0.045, f[k][2]), 0.034, ('HotSpark', 'Neon', 'LumeCyan', 'LightBladeGreen')[(k + q) % 4], 6, 4, 'g')
    palhal(p, 0, 0, 2.56, 2.0, 4.1, 4, 34, rng)
    tor(p, [(0.2, 3.95), (0.15, 4.08), (0.08, 4.15), (0.03, 4.24)], 'HayDark', 12)
    aro(p, (0, 4.02, 0), 0.18, 0.018, 'Rope', 'y', 14, 6, 'd')
    macio(p, -0.36, 0.1, -0.36, 0.36, 1.12, 0.36, 'PlasterCream', 0.08, 0.02, 3)
    macio(p, -0.36, 1.043, -1.9, 0.36, 1.07, -1.18, 'PlankLight', 0.03, 0.01, 2, 1)
    for x in (-0.24, 0.24): cx(p, x - 0.05, 1.068, -1.24, x + 0.05, 1.078, -1.14, 'BrassDark', 0)
    aro(p, (0, 1.074, -1.76), 0.05, 0.009, 'BrassDark', 'y', 12, 5)
    for s in range(4):
        with p.frame(0, 0, 0, 90 * s):
            cx(p, -0.27, 0.18, 0.35, 0.27, 0.9, 0.38, 'EyeWhite', 0.012)
            tubo(p, [(0.2, 0.72, 0.375), (0.2, 0.72, 0.41), (0.2, 0.56, 0.41), (0.2, 0.56, 0.375)], 0.01, 'SteelGrayLight', 6, 0.02)
    for k, (h, r) in enumerate(((1.12, 0.32), (1.42, 0.24), (1.68, 0.15))):
        tor(p, [(r + 0.05, h), (r + 0.05, h + 0.025)], 'WoodLight', 18)
        if k < 2: tor(p, [(0.05, h), (0.05, h + 0.3)], 'WoodDark', 8)
        m = (10, 7, 4)[k]
        for q in range(m):
            a = math.tau * q / m
            garrafa(p, math.cos(a) * r, h + 0.025, math.sin(a) * r, (0.27, 0.24, 0.26)[k] * (1 + 0.08 * (q % 2)), ('PaintGreen', 'ClothOrange', 'ClothRed', 'GlacierBlue', 'BrassDark', 'LichPurple', 'ClothYellow')[(q + k) % 7], ('PlasterCream', 'EyeWhite', 'ClothYellow')[q % 3], n=7)
    for a, modo in ((0.5, 0), (-0.35, 1), (1.5, 1), (2.45, 0), (-1.3, 2), (-2.3, 0)):
        x, z = math.sin(a) * 1.56, math.cos(a) * 1.56
        if modo == 0: cocoGelado(p, x, 1.045, z, 0.09, 'ClothRed', ('ClothOrange', 'ClothBlue')[a > 1])
        elif modo == 1: copo(p, x, 1.045, z, ('Neon', 'ClothOrange')[a > 0], 0.16, 0.042), copo(p, x * 0.95 + 0.1, 1.045, z * 0.95, 'LumeCyan', 0.14, 0.04, 'ClothYellow')
        else:
            tor(p, [(0.09, 1.045), (0.17, 1.09), (0.18, 1.12), (0.165, 1.12), (0.09, 1.07)], 'WoodLight', 16, (x, 0, z))
            for q, c in enumerate(('ClothOrange', 'ClothYellow', 'ClothRed', 'LeafLight', 'ClothOrange')): bolha(p, (x + math.cos(q * 1.4) * 0.075 * (q > 0), 1.12 + 0.03 * (q == 0), z + math.sin(q * 1.4) * 0.075 * (q > 0)), 0.05, c, 10, 6)
    with p.frame(0, 2.34, 1.56, 0, 0):
        macio(p, -0.78, -0.17, -0.03, 0.78, 0.17, 0.03, 'WoodDark', 0.1, 0.014, 4, eixo='z')
        macio(p, -0.73, -0.125, 0.02, 0.73, 0.125, 0.045, cor, 0.08, 0.008, 4, 1, eixo='z')
        p.texto(nome, (0, 0.0, 0.049), 0.15, 'EyeWhite', largura=1.2)
        for s in (-1, 1): tubo(p, [(s * 0.6, 0.15, 0), (s * 0.6, 0.34, -0.26)], 0.01, 'Rope', 5)


@cid('bl_salva_vidas', 3.02, 3.62, 4.78, 'posto de salva-vidas alto: cabine de tábua, varanda com guarda, escada de frente', fora=True, solido=[(-1.1, 0, -1.1, 1.1, 1.97, 1.1), (-1.06, 1.97, -1.06, 1.06, 3.5, -0.94), (-1.06, 1.97, -1.0, -0.94, 3.55, 0.3), (0.94, 1.97, -1.0, 1.06, 3.55, 0.3), (-1.06, 1.97, 0.3, -0.98, 2.95, 1.06), (0.98, 1.97, 0.3, 1.06, 2.95, 1.06), (-1.06, 1.97, 0.98, -0.44, 2.95, 1.06), (0.44, 1.97, 0.98, 1.06, 2.95, 1.06), (-1.25, 3.7, -1.25, 1.25, 4.0, 1.25)], pegada=(-1.2, 0, -1.2, 1.2, 4.3, 1.75))
def salvaVidas(p, rng, i):
    teto = lambda z: 3.46 + (z + 1.2) * 0.2
    pinta = lambda q: ('ClothYellow', 'MechaYellow')[q % 5 == 2]
    for x in (-1, 1):
        for z in (-1, 1):
            macio(p, x * 1.13 - 0.12, 0, z * 1.13 - 0.12, x * 1.13 + 0.12, 0.12, z * 1.13 + 0.12, 'Concrete', 0.04, 0.02, 2, 1)
            ripa(p, (x * 1.12, 0.06, z * 1.12), (x * 0.97, 1.78, z * 0.97), 0.13, 0.13, 'WoodLight', 0.018)
            rebites(p, [(x * 1.055 + x * 0.066, 0.72 + k * 0.09, z * 1.055) for k in (0, 1)], 'x', 0.018, 'SteelGrayLight', x)
    for x in (-1, 1):
        ripa(p, (x * 1.13, 0.35, -1.02), (x * 1.045, 1.6, 0.97), 0.04, 0.1, 'WoodDark', 0.008)
        ripa(p, (x * 1.09, 0.35, 1.02), (x * 1.005, 1.6, -0.97), 0.04, 0.1, 'WoodDark', 0.008)
    ripa(p, (-1.02, 0.35, -1.13), (0.97, 1.6, -1.045), 0.1, 0.04, 'WoodDark', 0.008)
    ripa(p, (1.02, 0.35, -1.09), (-0.97, 1.6, -1.005), 0.1, 0.04, 'WoodDark', 0.008)
    for x in (-0.97, 0.97): cx(p, x - 0.06, 1.7, -1.12, x + 0.06, 1.87, 1.12, 'WoodDark', 0.014)
    for z in (-1.0, -0.5, 0.0, 0.5, 1.0): cx(p, -1.08, 1.76, z - 0.035, 1.08, 1.885, z + 0.035, 'WoodLight', 0.01)
    for q in range(10): cx(p, -1.12 + rng.uniform(-0.012, 0.012), 1.885, -1.13 + q * 0.226 + 0.005, 1.12 + rng.uniform(-0.012, 0.012), 1.97, -1.13 + (q + 1) * 0.226 - 0.005, ('PlankLight', 'WoodLight', 'PlankLight', 'LogLight')[rng.randrange(4)], 0.012)
    for q in range(10):
        for x in (-0.97, 0.97): rebites(p, [(x + e, 1.97, -1.13 + (q + 0.5) * 0.226) for e in (-0.02, 0.02)], 'y', 0.008, 'SteelGrayDark')
    for x in (-1.0, 1.0):
        for z in (-1.0, 0.28, 1.02): cx(p, x - 0.05, 1.96, z - 0.05, x + 0.05, teto(z) + 0.01, z + 0.05, 'White', 0.012)
        for z0, z1 in ((-1.0, 0.28), (0.28, 1.02)):
            ripa(p, (x, teto(z0) - 0.05, z0), (x, teto(z1) - 0.05, z1), 0.08, 0.1, 'White', 0.01)
    for z in (-1.0, 0.28, 1.02): cx(p, -1.0, teto(z) - 0.115, z - 0.045, 1.0, teto(z) - 0.004, z + 0.045, 'White', 0.01)
    fila = 9
    for q in range(fila):
        y0, y1 = 1.975 + q * 0.155, 1.975 + (q + 1) * 0.155 - 0.006
        for z, corpo in ((-1.0, 'b'),):
            if y0 < teto(-1.0) - 0.12: cx(p, -0.95, y0, -1.036, 0.95, min(y1, teto(-1.0) - 0.11), -0.996, pinta(q), 0.009)
        for s in (-1, 1):
            if 4 <= q <= 6: trechos = ((-0.95, -0.66), (-0.06, 0.23))
            else: trechos = ((-0.95, 0.23),)
            for a, c in trechos:
                t0, t1 = min(y1, teto(a) - 0.1), min(y1, teto(c) - 0.1)
                if t0 - y0 < 0.02 and t1 - y0 < 0.02: continue
                p.prisma([(a, y0), (c, y0), (c, max(t1, y0 + 0.004)), (a, max(t0, y0 + 0.004))], 'x', s * 0.985, s * 1.03, ('ClothRed', 'EyeWhite')[q % 2])
    for s in (-1, 1):
        for a, c, u, v in ((-0.7, -0.02, 2.555, 2.6), (-0.7, -0.02, 3.03, 3.08)): cx(p, s * 0.965, u, a, s * 1.055, v, c, 'White', 0.008)
        for z in (-0.68, -0.04): cx(p, s * 0.968, 2.59, z - 0.025, s * 1.05, 3.04, z + 0.025, 'White', 0.008)
        with p.frame(s * 1.05, 3.08, -0.36, 0, 0, s * -38): cx(p, min(0, s * 0.36), 0, -0.34, max(0, s * 0.36), 0.025, 0.34, turquesa, 0.008), [cx(p, min(0.02 * s, s * 0.34), 0.024, z - 0.02, max(0.02 * s, s * 0.34), 0.04, z + 0.02, 'White', 0, 'd') for z in (-0.26, 0.26)]
        tubo(p, [(s * 1.04, 2.7, -0.62), (s * 1.31, 2.89, -0.62)], 0.012, 'SteelGrayLight', 6, em='d')
    for q in range(11):
        x0 = -1.27 + q * 2.54 / 11
        pol = [(-1.27, teto(-1.27) + 0.002), (1.27, teto(1.27) + 0.002), (1.27, teto(1.27) + 0.06), (-1.27, teto(-1.27) + 0.06)]
        p.prisma(pol, 'x', x0 + 0.004, x0 + 2.54 / 11 - 0.004, ('ClothRed', 'EyeWhite')[q % 2])
    for x in (-1.28, 1.28): ripa(p, (x, teto(-1.29) + 0.03, -1.29), (x, teto(1.29) + 0.03, 1.29), 0.05, 0.13, 'White', 0.01)
    for z in (-1.29, 1.29): cx(p, -1.3, teto(z) - 0.035, z - 0.025, 1.3, teto(z) + 0.095, z + 0.025, 'White', 0.01)
    cx(p, -0.94, 3.62, 1.30, 0.94, 3.95, 1.34, 'ClothRed', 0.012)
    for x in (-0.7, 0.7): cx(p, x - 0.03, 3.68, 1.27, x + 0.03, 3.95, 1.305, 'WoodDark', 0.006)
    for a, b, c, d in ((-0.92, 0.92, 3.915, 3.935), (-0.92, 0.92, 3.635, 3.655)): cx(p, a, c, 1.335, b, d, 1.35, 'White', 0)
    p.texto('SALVA-VIDAS', (0, 3.785, 1.343), 0.17, 'EyeWhite', largura=1.6)
    for s in (-1, 1):
        cx(p, s * 0.44 - 0.04, 1.96, 0.98, s * 0.44 + 0.04, 2.98, 1.06, 'White', 0.012)
        bolha(p, (s * 0.44, 3.0, 1.02), 0.05, 'ClothRed', 10, 6)
        for y in (2.38, 2.9): cx(p, s * 0.44, y - 0.035, 0.995, s * 1.0, y + 0.035, 1.045, 'White', 0.01), cx(p, s * 0.975, y - 0.035, 0.28, s * 1.025, y + 0.035, 1.02, 'White', 0.01)
        ripa(p, (s * 0.47, 2.03, 1.02), (s * 0.97, 2.35, 1.02), 0.05, 0.03, 'White', 0.006)
        ripa(p, (s * 0.47, 2.35, 1.02), (s * 0.97, 2.03, 1.02), 0.05, 0.026, 'White', 0.006)
        ripa(p, (s * 1.0, 2.03, 0.33), (s * 1.0, 2.35, 0.97), 0.03, 0.05, 'White', 0.006)
        ripa(p, (s * 1.0, 2.35, 0.33), (s * 1.0, 2.03, 0.97), 0.026, 0.05, 'White', 0.006)
        ripa(p, (s * 0.36, 0.03, 1.72), (s * 0.36, 1.95, 1.14), 0.05, 0.12, 'White', 0.01)
        cx(p, s * 0.36 - 0.045, 0, 1.63, s * 0.36 + 0.045, 0.06, 1.79, 'SteelGrayDark', 0.01)
        cx(p, s * 0.36 - 0.03, 1.84, 1.1, s * 0.36 + 0.03, 1.985, 1.2, 'SteelGrayLight', 0.006)
        tubo(p, [(s * 0.40, 0.66, 1.53), (s * 0.40, 0.86, 1.62), (s * 0.40, 2.74, 1.1), (s * 0.44, 2.74, 1.04)], 0.022, 'SteelGrayLight', 8, 0.1)
        for y, z in ((1.3, 1.334), (0.72, 1.51)): tubo(p, [(s * 0.375, y, z), (s * 0.40, y + 0.24 if y > 1 else y + 0.22, z + 0.13 if y > 1 else z + 0.12)], 0.014, 'SteelGrayLight', 6)
    for q in range(7):
        t = (q + 0.75) / 7.4
        y, z = 0.03 + 1.92 * t, 1.72 - 0.58 * t
        cx(p, -0.35, y - 0.018, z - 0.075, 0.35, y + 0.018, z + 0.06, 'PlankLight', 0.008)
        rebites(p, [(s * 0.385, y, z) for s in (-1, 1)], 'x', 0.014, 'SteelGrayDark')
    c = (-0.72, 2.62, 1.095)
    for q in range(8):
        molde.cano(p, [(c[0] + math.cos(math.radians(a)) * 0.2, c[1] + math.sin(math.radians(a)) * 0.2, c[2]) for a in [q * 45 + k * 11.25 for k in range(5)]], 0.052, ('ClothRed', 'EyeWhite')[q % 2], 10, 0.0, (True, True))
    aro(p, c, 0.262, 0.009, 'Rope', 'z', 24, 5)
    ripa(p, (-0.72, 2.79, 1.03), (-0.72, 2.92, 1.03), 0.03, 0.05, 'SteelGrayDark', em='d')
    with p.frame(0.74, 2.46, 1.1, 0, 0, 0):
        tor(p, [(0.02, -0.25), (0.08, -0.2), (0.085, 0.0), (0.085, 0.2), (0.02, 0.26)], 'JumpOrange', 12, (0, 0.08, 0), 'x')
        for x in (-0.13, 0.13): tubo(p, [(x, 0.15, 0), (x, 0.21, 0), (x * 0.6, 0.21, 0), (x * 0.6, 0.15, 0)], 0.01, 'ClothBlack', 6, 0.03)
        tubo(p, [(-0.24, 0.08, 0), (-0.3, -0.12, 0.02), (0.0, -0.22, 0.02), (0.3, -0.05, 0.0), (0.12, 0.42, -0.02), (0.0, 0.45, -0.05)], 0.009, 'Rope', 5, 0.12)
    cx(p, -0.9, 2.36, -0.93, 0.9, 2.41, -0.55, 'PlankLight', 0.01)
    for x in (-0.8, 0.0, 0.8):
        cx(p, x - 0.03, 1.97, -0.62, x + 0.03, 2.365, -0.56, 'WoodDark', 0.006)
        cx(p, x - 0.03, 2.28, -0.96, x + 0.03, 2.36, -0.58, 'WoodDark', 0.006)
    travesseiro(p, (-0.45, 2.45, -0.74), 0.8, 0.1, 0.34, turquesa, vies='White')
    for x in (0.38, 0.5): tor(p, [(0.03, 0), (0.026, 0.1), (0.036, 0.12), (0.036, 0.19)], 'ClothBlack', 10, (x, 2.45, -0.78), 'z')
    cx(p, 0.4, 2.44, -0.74, 0.48, 2.465, -0.68, 'ClothBlack', 0)
    tubo(p, [(0.64, 2.98, -0.93), (0.64, 3.04, -0.93), (0.64, 3.04, -0.99)], 0.01, 'SteelGrayDark', 6)
    tor(p, [(0.03, 0), (0.05, 0.12), (0.12, 0.28), (0.14, 0.29)], 'EyeWhite', 14, (0.64, 2.92, -0.94), 'z')
    for s in (-1, 1): p.prisma([(-0.35 + s * 0.115 - 0.09, 2.62), (-0.35 + s * 0.115 + 0.09, 2.62), (-0.35 + s * 0.115 + 0.09, 3.0), (-0.35 + s * 0.1 + 0.02 * s + 0.05, 3.1), (-0.35 + s * 0.1 + 0.02 * s - 0.05, 3.1), (-0.35 + s * 0.115 - 0.09, 3.0)], 'z', -0.985, -0.915, 'LifeVest')
    for y in (2.74, 2.9): cx(p, -0.555, y, -0.99, -0.145, y + 0.03, -0.905, 'ClothBlack', 0)
    tubo(p, [(-1.09, 2.2, -1.04), (-1.09, 4.72, -1.04)], 0.022, 'White', 8)
    bolha(p, (-1.09, 4.74, -1.04), 0.036, 'Gold', 10, 6)
    for y in (2.3, 3.3): cx(p, -1.12, y, -1.07, -1.02, y + 0.05, -1.0, 'SteelGrayDark', 0.006)
    m = 8
    bandeira = [[(-1.075 + 0.62 * k / m, 4.68 - 0.36 * j / 4 - 0.05 * (k / m) ** 2, -1.04 + 0.05 * math.sin(k * 1.15 + j * 0.2) * k / m) for j in range(5)] for k in range(m + 1)]
    pele(p, bandeira, lambda a, j: 'ClothRed' if j < 2 else 'ClothYellow', 0.008)


@cid('bl_flamingo', 0.98, 0.51, 1.65, 'flamingo de concreto', fora=True, variantes=2)
def flamingo(p, rng, i):
    fm.livre(p)
    base, asaC, ponta_ = 'PlasterPink', 'CharTongue', 'BlossomPink'
    p.torno([(0.25, 0), (0.25, 0.03), (0.235, 0.05), (0.21, 0.055), (0.2, 0.09), (0.17, 0.115), (0.08, 0.125)], lambda a, q: 'Concrete' if a < 3 else 'WinterShade', 20)
    corpo = fm.seccoes([((-0.4, 0.9, 0), 0.02, 0.02), ((-0.3, 0.925, 0), 0.075, 0.07, 0.07), ((-0.14, 0.955, 0), 0.135, 0.125, 0.135), ((0.04, 0.975, 0), 0.145, 0.13, 0.15), ((0.17, 1.0, 0), 0.1, 0.105, 0.12), ((0.245, 1.04, 0), 0.056, 0.06, 0.07)], 2)
    fm.pele(p, corpo, base, 14)
    if i: nuca = [((0.21, 1.03, 0), 0.066, 0.07), ((0.32, 1.06, 0), 0.05, 0.052), ((0.385, 1.16, 0), 0.041, 0.042), ((0.35, 1.28, 0), 0.036, 0.037), ((0.275, 1.38, 0), 0.034, 0.035), ((0.25, 1.49, 0), 0.034, 0.035), ((0.3, 1.575, 0), 0.036, 0.037), ((0.37, 1.58, 0), 0.036, 0.036)]
    else: nuca = [((0.21, 1.03, 0), 0.066, 0.07), ((0.31, 1.09, 0), 0.05, 0.052), ((0.33, 1.2, 0), 0.041, 0.042), ((0.265, 1.31, 0), 0.036, 0.037), ((0.215, 1.42, 0), 0.034, 0.035), ((0.225, 1.53, 0), 0.034, 0.035), ((0.29, 1.6, 0), 0.036, 0.037), ((0.355, 1.59, 0), 0.036, 0.036)]
    fm.pele(p, fm.seccoes(nuca, 3), base, 12)
    hx, hy = nuca[-1][0][0], nuca[-1][0][1]
    fm.pele(p, fm.seccoes([((hx - 0.075, hy + 0.012, 0), 0.026, 0.03), ((hx - 0.03, hy + 0.012, 0), 0.046, 0.05), ((hx + 0.025, hy - 0.002, 0), 0.041, 0.045), ((hx + 0.06, hy - 0.022, 0), 0.028, 0.032)], 2), base, 12)
    fm.pele(p, fm.seccoes([((hx + 0.045, hy - 0.012, 0), 0.03, 0.034), ((hx + 0.085, hy - 0.05, 0), 0.026, 0.026), ((hx + 0.1, hy - 0.1, 0), 0.02, 0.021), ((hx + 0.082, hy - 0.15, 0), 0.007, 0.007)], 3), lambda a, q: 'Bone' if a < 4 else 'EyeBlack', 10)
    fm.plumagem(p, corpo, 0.12, 0.42, 4, (5, 8), 20, 160, 0.13, 0.075, (base, 'CharTongue', base), 0.1, True)
    for s in (-1, 1):
        p.torno([(0.0135, 0), (0.0125, s * 0.007), (0.009, s * 0.01)], 'Gold', 12, (hx - 0.006, hy + 0.016, s * 0.041), 'z')
        p.torno([(0.008, s * 0.008), (0.006, s * 0.0135)], 'EyeBlack', 10, (hx - 0.006, hy + 0.016, s * 0.041), 'z')
        asa = fm.seccoes([((0.15, 1.02, s * 0.1), 0.03, 0.045, 0.05), ((0.06, 1.005, s * 0.142), 0.03, 0.085, 0.09), ((-0.1, 0.975, s * 0.14), 0.026, 0.085, 0.085), ((-0.26, 0.945, s * 0.095), 0.018, 0.05, 0.05), ((-0.36, 0.925, s * 0.05), 0.008, 0.02, 0.02)], 2)
        fm.pele(p, asa, asaC, 10)
        a0, a1 = (-85, 85) if s > 0 else (265, 95)
        fm.plumagem(p, asa, 0.62, 0.62, 1, 4, a0, a1, 0.24, 0.06, ('EyeBlack', 'CharTongue'), 0.03, False, True)
        fm.plumagem(p, asa, 0.48, 0.48, 1, 5, a0, a1, 0.18, 0.068, (asaC, ponta_), 0.07, True, True)
        fm.plumagem(p, asa, 0.3, 0.3, 1, 5, a0, a1, 0.14, 0.068, (ponta_, 'PlasterPink'), 0.09, True, True)
        fm.plumagem(p, asa, 0.05, 0.16, 2, 5, a0, a1, 0.11, 0.06, (base, ponta_), 0.1, True, True)
    for q in range(5): fm.pena(p, (-0.3, 0.945, (q - 2) * 0.022), (-0.47 + 0.02 * abs(q - 2), 0.86 - 0.01 * abs(q - 2), (q - 2) * 0.042), 0.055, (asaC, ponta_)[q % 2], lado=(0, 0, 1), curva=0.01)
    perna = 'CharTongue'

    def pata(x, z):
        for g in (55, 90, 125): p.cano([(x, 0.135, z), (x + 0.085 * math.sin(math.radians(g)), 0.128, z + 0.085 * math.cos(math.radians(g)))], [0.012, 0.007], perna, 6)
        fm.lamina(p, [[(x, 0.133, z)], [(x + 0.07 * math.sin(math.radians(g)), 0.127, z + 0.07 * math.cos(math.radians(g))) for g in (55, 90, 125)]], perna)
    for s in (-1, 1):
        z = s * 0.052
        p.cano([(0.0, 0.88, z), (0.01, 0.8, z)], [0.036, 0.019], base, 10)
        if i and s > 0: p.cano([(0.01, 0.82, z), (0.115, 0.62, z), (0.12, 0.6, z), (-0.02, 0.5, z * 0.7), (-0.05, 0.44, z * 0.6)], [0.016, 0.02, 0.02, 0.013, 0.006], perna, 9)
        else:
            p.cano([(0.01, 0.82, z), (-0.02, 0.53, z), (-0.022, 0.5, z), (0.0, 0.13, z)], [0.016, 0.0145, 0.0145, 0.014], perna, 9)
            p.bola((-0.022, 0.515, z), 0.023, perna, 1)
            pata(0.0, z)


@cid('bl_moinho', 1.72, 1.46, 3.00, 'moinho do minigolfe com túnel embaixo', fora=True, solido=[(-0.75, 0, -0.55, -0.28, 2.2, 0.55), (0.28, 0, -0.55, 0.75, 2.2, 0.55)], centra='')
def moinhoGolfe(p, rng, i):
    for s in (-1, 1):
        macio(p, min(s * 0.27, s * 0.76), 0, -0.6, max(s * 0.27, s * 0.76), 0.46, 0.6, 'CastleStoneLight', 0.06, 0.03, 2)
        for z in (-1, 1):
            for k in range(2):
                for q in range(2 + k): cx(p, s * (0.3 + q * (0.2 - k * 0.055)), 0.05 + k * 0.2, z * 0.59, s * (0.3 + q * (0.2 - k * 0.055) + 0.17 - k * 0.045), 0.21 + k * 0.2, z * 0.622, rng.choice(('CastleStone', 'StoneDust', creme)), 0.012)
    macio(p, -0.8, 0.44, -0.64, 0.8, 0.54, 0.64, 'WoodDark', 0.08, 0.02, 2)
    n = 8
    oct_ = lambda r, y: [(math.sin(math.tau * (q + 0.5) / n) * r, y, math.cos(math.tau * (q + 0.5) / n) * r) for q in range(n)]
    filas = 9
    for k in range(filas):
        y0, y1 = 0.54 + k * 0.135, 0.54 + (k + 1) * 0.135
        r = lambda y: 0.66 - (y - 0.54) * 0.155
        p.aneis([oct_(r(y0) + 0.02, y0), oct_(r(y0) + 0.02, y0 + 0.01), oct_(r(y1), y1)], 'White' if k % 3 else celeste)
    for q in range(n):
        a, b = oct_(0.683, 0.54)[q], oct_(0.683 - 0.188, 1.755)[q]
        ripa(p, a, b, 0.055, 0.055, turquesa, 0.01)
    p.aneis([oct_(0.44, 1.7), oct_(0.6, 1.74), oct_(0.62, 1.76), oct_(0.62, 1.8), oct_(0.4, 1.81)], 'WoodLight')
    for q in range(n):
        a, b = oct_(0.59, 1.8)[q], oct_(0.59, 1.8)[(q + 1) % n]
        tor(p, [(0.018, 1.79), (0.015, 1.98)], 'White', 7, (a[0], 0, a[2]))
        bolha(p, (a[0], 2.0, a[2]), 0.024, 'White', 7, 5)
        ripa(p, (a[0], 1.96, a[2]), (b[0], 1.96, b[2]), 0.02, 0.025, 'White', 0)
        ripa(p, (a[0], 1.88, a[2]), (b[0], 1.88, b[2]), 0.014, 0.016, 'White', 0, 'd')
    tor(p, [(0.43, 1.8), (0.43, 2.0)], creme, 16)
    tor(p, [(0.5, 1.98), (0.51, 2.01), (0.46, 2.18), (0.35, 2.34), (0.18, 2.47), (0.02, 2.51)], lambda k, q: ('ClothRed', 'TimberRed')[q % 2], 16)
    tor(p, [(0.03, 2.5), (0.04, 2.55), (0.015, 2.6), (0.012, 2.72)], 'Gold', 10)
    tubo(p, [(0, 2.12, 0.3), (0, 2.12, 0.66)], 0.05, 'WoodDark', 10)
    tor(p, [(0.09, 0.58), (0.1, 0.6), (0.1, 0.66), (0.05, 0.72), (0.01, 0.73)], 'Gold', 14, (0, 2.12, 0), 'z')
    for q in range(4):
        with p.frame(0, 2.12, 0.63, 0, 0, 28 + 90 * q):
            cx(p, -0.022, 0.06, -0.018, 0.022, 0.86 if q in (1, 3) else 0.86, 0.018, 'WoodDark', 0.006)
            for k in range(7): cx(p, 0.02, 0.2 + k * 0.105, -0.01, 0.2, 0.22 + k * 0.105, 0.01, 'WoodLight', 0)
            cx(p, 0.188, 0.19, -0.012, 0.208, 0.86, 0.012, 'WoodLight', 0)
            pele(p, [[(x, y, -0.013 - 0.012 * math.sin((x - 0.02) / 0.18 * math.pi)) for x in (0.02, 0.08, 0.14, 0.2)] for y in (0.3, 0.5, 0.85)], lambda a, j: ('ClothYellow', creme)[(a + q) % 2], 0.008)
    for g, porta_ in ((0, True), (180, False), (90, False), (-90, False)):
        with p.frame(0, 0, 0, g):
            y = 0.62 if porta_ else 1.0
            r = 0.655 * math.cos(math.pi / n)
            inc = math.degrees(math.atan(0.155 * math.cos(math.pi / n)))
            with p.frame(0, y, r - (y - 0.54) * 0.143 + 0.012, 0, -inc):
                w, h = (0.13, 0.36) if porta_ else (0.095, 0.22)
                cx(p, -w - 0.03, -0.03, -0.03, w + 0.03, h + 0.03, 0.02, 'White', 0.008)
                cx(p, -w, 0, 0.0, w, h, 0.03, 'ClothBlue' if porta_ else 'VisorGlass', 0.008)
                if porta_: bolha(p, (w - 0.035, h * 0.45, 0.034), 0.014, 'Gold', 8, 5), [cx(p, -w + 0.03, y0_, 0.028, w - 0.03, y0_ + 0.1, 0.036, 'RoofBlue', 0.006) for y0_ in (0.05, 0.2)]
                else:
                    cx(p, -0.006, 0, 0.028, 0.006, h, 0.036, 'White', 0), cx(p, -w, h / 2 - 0.006, 0.028, w, h / 2 + 0.006, 0.036, 'White', 0)
                    cx(p, -w - 0.03, -0.1, 0.01, w + 0.03, -0.03, 0.09, 'WoodLight', 0.008)
                    for q in range(5): bolha(p, (-w + q * w / 2, -0.015, 0.05), 0.03, ('ClothPink', 'LeafMid', 'ClothYellow')[q % 3], 7, 5)


@cid('bl_baleia', 2.30, 1.40, 1.33, 'baleia do minigolfe, a bola entra pela boca', fora=True, solido=[(-1.0, 0, -0.55, 0.9, 1.0, -0.2), (-1.0, 0, 0.2, 0.9, 1.0, 0.55)])
def baleia(p, rng, i):
    fm.livre(p)
    n, dorso, meio, barriga = 18, 'AirlinerTeal', 'LabTeal', 'CharLace'
    secs = ((-0.86, 0.23, 0.5, 0.2, 0.3), (-0.8, 0.3, 0.58, 0.225, 0.35), (-0.55, 0.415, 0.75, 0.235, 0.38), (-0.2, 0.505, 0.89, 0.24, 0.4), (0.15, 0.545, 0.95, 0.24, 0.41), (0.5, 0.54, 0.93, 0.245, 0.42), (0.78, 0.5, 0.84, 0.25, 0.43), (0.92, 0.455, 0.75, 0.255, 0.44), (0.985, 0.405, 0.66, 0.27, 0.455), (0.99, 0.37, 0.6, 0.3, 0.49))
    anel = lambda x, w, h, wi, hi: [(x, math.sin(math.pi * k / n) ** 0.8 * h, math.cos(math.pi * k / n) * w * (1 + 0.1 * math.sin(math.pi * k / n))) for k in range(n + 1)] + [(x, math.sin(math.pi * k / 10) ** 0.7 * hi, math.cos(math.pi * k / 10) * wi) for k in range(10, -1, -1)]
    tom = lambda a, k: ('CharTongue' if a < 8 else 'CharMouth') if n < k < n + 12 and k != n else barriga if k < 3 or n - 4 < k < n else meio if k < 5 or n - 6 < k < n else dorso
    p.aneis([anel(*s) for s in secs], tom, (True, True), True)
    for s in (-1, 1):
        for q in range(3):
            linha = [(x, 0.05 + 0.062 * q + 0.03 * max(0, x), s * (w * 1.005 + 0.004 * q)) for x, w in ((-0.4, 0.46), (-0.1, 0.518), (0.2, 0.548), (0.5, 0.548), (0.75, 0.512))]
            p.cano(linha, [0.004, 0.009, 0.01, 0.009, 0.004], 'SnowShadow', 5, em='d')
        with p.frame(0.71, 0.585, s * 0.485, 90 - s * 78, -14):
            p.torno([(0.11, -0.05), (0.105, 0.0), (0.085, 0.022)], meio, 18, eixo='z')
            p.torno([(0.082, 0.0), (0.078, 0.03), (0.05, 0.048)], 'EyeWhite', 18, eixo='z')
            p.torno([(0.046, 0.042), (0.04, 0.056), (0.02, 0.062)], 'EyeBlack', 14, (0.012 * -s, 0.004, 0), 'z')
            p.torno([(0.013, 0.058), (0.009, 0.066)], 'White', 8, (0.012 * -s + 0.014, 0.02, 0), 'z')
            p.cano([(-0.095, 0.03, 0.025), (-0.04, 0.085, 0.045), (0.04, 0.085, 0.045), (0.095, 0.03, 0.025)], [0.012, 0.02, 0.02, 0.012], dorso, 8)
        fm.pele(p, fm.seccoes([((0.42, 0.3, s * 0.5), 0.13, 0.04), ((0.36, 0.22, s * 0.555), 0.14, 0.034), ((0.22, 0.12, s * 0.575), 0.12, 0.026), ((0.06, 0.05, s * 0.575), 0.05, 0.014), ((0.02, 0.035, s * 0.575), 0.012, 0.006)], 2), dorso, 12)
        cauda = fm.seccoes([((-1.03, 0.97, 0), 0.07, 0.035), ((-1.06, 1.02, s * 0.14), 0.1, 0.034), ((-1.02, 1.08, s * 0.3), 0.085, 0.024), ((-0.9, 1.11, s * 0.43), 0.025, 0.01)], 3)
        fm.pele(p, cauda, dorso, 12)
        for q in range(4): p.torno([(0.026 - 0.003 * q, -0.012), (0.02 - 0.003 * q, 0.012), (0.009, 0.013)], 'CharFur', 8, (-0.3 + 0.13 * q, 0.79 + 0.025 * q - 0.05 * (q % 2), s * (0.3 - 0.03 * (q % 2))), em='d')
    fm.pele(p, fm.seccoes([((-0.62, 0.44, 0), 0.24, 0.27, 0.12), ((-0.82, 0.5, 0), 0.17, 0.16, 0.12), ((-0.97, 0.66, 0), 0.105, 0.1), ((-1.04, 0.86, 0), 0.07, 0.065), ((-1.045, 0.99, 0), 0.08, 0.04)], 3), dorso, 14)
    lingua = [(0.55, 0.012), (0.8, 0.02), (1.0, 0.022), (1.1, 0.012), (1.145, 0.004)]
    p.aneis([[(x, y, -w), (x, y + 0.006, 0), (x, y, w), (x, 0.0, w), (x, 0.0, -w)] for (x, y), w in zip(lingua, (0.19, 0.2, 0.2, 0.17, 0.07))], 'CharTongue', (True, True), True)
    p.cano([(0.992, 0.05, -0.335), (0.992, 0.27, -0.31), (0.99, 0.44, -0.2), (0.99, 0.535, 0.0), (0.99, 0.44, 0.2), (0.992, 0.27, 0.31), (0.992, 0.05, 0.335)], 0.03, meio, 8, 0.05)
    for q in range(7):
        a = math.pi * (q + 0.5) / 7
        p.torno([(0.03, 0), (0.026, -0.03), (0.012, -0.05)], 'CharTeeth', 8, (0.955, math.sin(a) ** 0.7 * 0.47, math.cos(a) * 0.275))
    p.torno([(0.085, 0.915), (0.07, 0.955), (0.05, 0.965), (0.04, 0.95)], meio, 14, (0.12, 0, 0))
    for q in range(9):
        a, k = math.tau * q / 9, (1.0 if q % 3 else 0.0)
        d = Vector((math.cos(a), 0, math.sin(a))) * k
        c = Vector((0.12, 0.93, 0))
        p.cano([c, c + d * 0.03 + Vector((0, 0.2, 0)), c + d * 0.1 + Vector((0, 0.33 + 0.02 * (q % 2), 0)), c + d * 0.19 + Vector((0, 0.3, 0)), c + d * 0.24 + Vector((0, 0.17 + 0.05 * (q % 2), 0))] if k else [c, c + Vector((0, 0.2, 0)), c + Vector((0.008 * (q - 3), 0.36, 0.008 * (q % 2)))], [0.026, 0.02, 0.026, 0.028, 0.006] if k else [0.03, 0.022, 0.01], ('AquaShallow', 'WaterShallow', 'Ice')[q % 3], 7, 0.05 if k else 0)


@cid('bl_castelinho', 2.44, 1.06, 2.62, 'castelinho do minigolfe: a bola passa por baixo do portão', fora=True, solido=[(-1.15, 0, -0.5, -0.3, 1.6, 0.5), (0.3, 0, -0.5, 1.15, 1.6, 0.5)], centra='')
def castelinho(p, rng, i):
    for s in (-1, 1):
        c = (s * 0.72, 0, 0)
        tor(p, [(0.46, 0), (0.46, 0.1), (0.425, 0.14)], 'CastleStoneLight', 20, c)
        tor(p, [(0.42, 0.13), (0.385, 1.34)], pessego, 20, c)
        for k in range(6):
            for q in range(9):
                if rng.random() < 0.52: continue
                a = math.tau * (q + 0.5 * (k % 2)) / 9
                y = 0.2 + k * 0.19
                r = 0.42 - 0.03 * (y - 0.13)
                with p.frame(s * 0.72 + math.sin(a) * (r - 0.012), y, math.cos(a) * (r - 0.012), math.degrees(a)): cx(p, -0.105, 0, -0.02, 0.105, 0.13, 0.024, rng.choice((creme, rosa, 'PlasterOchre')), 0.012)
        for q in range(12):
            a = math.tau * q / 12
            with p.frame(s * 0.72 + math.sin(a) * 0.4, 1.32, math.cos(a) * 0.4, math.degrees(a)): p.prisma([(-0.03, 0.12), (-0.03, 0.0), (0.03, 0.05), (0.075, 0.12)], 'x', -0.032, 0.032, rosa)
        tor(p, [(0.38, 1.4), (0.475, 1.43), (0.485, 1.45), (0.485, 1.51), (0.42, 1.52), (0.3, 1.5)], rosa, 20, c)
        for q in range(10):
            a = math.tau * q / 10
            with p.frame(s * 0.72 + math.sin(a) * 0.44, 1.5, math.cos(a) * 0.44, math.degrees(a)): cx(p, -0.075, 0, -0.04, 0.075, 0.15, 0.04, pessego, 0.012)
        tor(p, [(0.33, 1.5), (0.33, 1.72)], creme, 18, c)
        n, m = 18, 3
        tor(p, [(0.4, 1.68), (0.43, 1.7), (0.29, 1.98), (0.13, 2.24), (0.02, 2.36)], lambda k, q: ('ClothNavy', 'RoofBlue')[(q // 2 + k) % 2], 18, c, liso=False)
        tubo(p, [(s * 0.72, 2.32, 0), (s * 0.72, 2.61, 0)], 0.011, 'Gold', 7)
        bolha(p, (s * 0.72, 2.36, 0), 0.03, 'Gold', 10, 6)
        pele(p, [[(s * 0.72 + 0.004 - 0.26 * k / 5 * (1 if s > 0 else 1), 2.59 - 0.17 * j - (0.04 - 0.08 * j) * k / 5, 0.025 * math.sin(k * 1.3)) for j in (0, 1)] for k in range(6)], ('ClothPink', 'ClothYellow')[s > 0], 0.007)
        for y, g in ((0.86, 0), (0.86, 180), (1.56, 0), (1.56, 180)):
            r = 0.4 if y < 1 else 0.33
            e = 1.0 if y < 1 else 0.62
            with p.frame(s * 0.72, y, 0, g):
                arco_ = [(0.075 * e * math.cos(math.radians(a)), (0.17 + 0.075 * math.sin(math.radians(a))) * e) for a in range(0, 181, 30)]
                fora_ = [(0.112 * e * math.cos(math.radians(a)), (0.17 + 0.112 * math.sin(math.radians(a))) * e) for a in range(0, 181, 30)]
                p.prisma([(0.112 * e, -0.045 * e)] + fora_ + [(-0.112 * e, -0.045 * e)], 'z', r - 0.05, r + 0.012, 'White')
                p.prisma([(0.075 * e, 0)] + arco_ + [(-0.075 * e, 0)], 'z', r - 0.03, r + 0.02, 'ClothNavy')
                cx(p, -0.005, 0, r + 0.016, 0.005, 0.22 * e, r + 0.026, 'White', 0), cx(p, -0.07 * e, 0.12 * e, r + 0.016, 0.07 * e, 0.13 * e, r + 0.026, 'White', 0)
    arcoP = [(0.31 * math.cos(math.radians(a)), 0.34 + 0.24 * math.sin(math.radians(a))) for a in range(0, 181, 18)]
    for a, b in zip(arcoP, arcoP[1:]): p.prisma([a, b, (b[0], 1.26), (a[0], 1.26)], 'z', -0.27, 0.27, rosa)
    for s in (-1, 1): cx(p, s * 0.31, 0, -0.27, s * 0.42, 1.26, 0.27, rosa, 0)
    for z in (-0.27, 0.27):
        for q in range(9):
            a = math.radians(10 + 20 * q)
            with p.frame(math.cos(a) * 0.36, 0.34 + math.sin(a) * 0.29, z, 0, 0, math.degrees(a) - 90): cx(p, -0.048, -0.05, -0.028, 0.048, 0.05, 0.028, (creme, 'White')[q % 2], 0.01)
    cx(p, -0.42, 1.24, -0.32, 0.42, 1.31, 0.32, creme, 0.016)
    for z in (-0.28, 0.28):
        for x in (-0.28, 0.0, 0.28): cx(p, x - 0.08, 1.3, z - 0.04, x + 0.08, 1.46, z + 0.04, pessego, 0.012)
    for z, g in ((0.27, 0), (-0.27, 180)):
        with p.frame(0, 0.93, 0, g):
            p.prisma([(-0.17, 0.2), (0.17, 0.2), (0.17, 0.0), (0.0, -0.17), (-0.17, 0.0)], 'z', 0.262, 0.295, 'Gold')
            p.prisma([(-0.145, 0.178), (0.145, 0.178), (0.145, 0.008), (0.0, -0.138), (-0.145, 0.008)], 'z', 0.28, 0.303, 'ClothNavy')
            p.texto('3', (0, 0.05, 0.306), 0.19, 'EyeWhite')
    for q in range(5): tubo(p, [(-0.2 + q * 0.1, 0.42, 0.0), (-0.2 + q * 0.1, 0.62, 0.0)], 0.014, 'SteelGrayDark', 6), tor(p, [(0.014, 0.42), (0.002, 0.38)], 'SteelGrayDark', 6, (-0.2 + q * 0.1, 0, 0))
    cx(p, -0.27, 0.47, -0.012, 0.27, 0.495, 0.012, 'SteelGrayDark', 0)


@cid('bl_cadeira_juiz', 0.94, 1.10, 2.51, 'cadeira alta do juiz de tênis, com degraus, apoio de pé e placar', fora=True)
def cadeiraJuiz(p, rng, i):
    for s in (-1, 1):
        ripa(p, (s * 0.43, 0.03, 0.5), (s * 0.29, 1.66, 0.14), 0.045, 0.06, 'White', 0.01)
        ripa(p, (s * 0.43, 0.03, -0.5), (s * 0.29, 1.66, -0.24), 0.045, 0.06, 'White', 0.01)
        for z in (-0.5, 0.5): macio(p, s * 0.43 - 0.036, 0, z - 0.042, s * 0.43 + 0.036, 0.05, z + 0.042, 'Rubber', 0.012, 0.008, 2, 1)
        ripa(p, (s * 0.405, 0.33, 0.44), (s * 0.405, 0.33, -0.455), 0.03, 0.05, 'White', 0.007)
        ripa(p, (s * 0.345, 1.02, 0.29), (s * 0.345, 1.02, -0.345), 0.03, 0.05, 'White', 0.007)
        ripa(p, (s * 0.41, 0.36, -0.45), (s * 0.35, 1.0, 0.28), 0.024, 0.045, 'White', 0.006)
        cx(p, s * 0.27 - 0.022, 1.6, -0.27, s * 0.27 + 0.022, 1.68, 0.24, 'White', 0.008)
        ripa(p, (s * 0.29, 1.62, -0.22), (s * 0.29, 2.44, -0.4), 0.045, 0.055, 'White', 0.01)
        ripa(p, (s * 0.33, 1.6, 0.14), (s * 0.33, 1.93, 0.17), 0.04, 0.045, 'White', 0.008)
        macio(p, s * 0.33 - 0.042, 1.93, -0.32, s * 0.33 + 0.042, 1.965, 0.24, 'WoodLight', 0.03, 0.01, 3)
        for z in (0.13, -0.2): rebite(p, s * 0.315, 1.63, z, 'x', 0.014, 'SteelGrayLight', s)
    for q in range(6):
        t = (q + 0.55) / 6.6
        y, z, w = 0.03 + 1.63 * t, 0.5 - 0.36 * t, 0.43 - 0.14 * t
        if q < 5: cx(p, -w - 0.03, y, z - 0.03, w + 0.03, y + 0.03, z + 0.075, 'PlankLight', 0.008)
    cx(p, -0.33, 1.16, 0.2, 0.33, 1.19, 0.46, 'PlankLight', 0.01)
    for s in (-1, 1): ripa(p, (s * 0.31, 1.15, 0.42), (s * 0.345, 0.92, 0.31), 0.025, 0.035, 'White', 0.006)
    for y, z in ((0.5, -0.43), (1.2, -0.32)): cx(p, -0.36, y, z - 0.018, 0.36, y + 0.05, z + 0.018, 'White', 0.007)
    for q in range(5):
        z = -0.24 + q * 0.102
        cx(p, -0.3, 1.675 + (0.012 if q in (0, 4) else 0.0), z, 0.3, 1.703 + (0.012 if q in (0, 4) else 0.0), z + 0.085, 'PaintGreen', 0.009)
    for q in range(5):
        y = 1.86 + q * 0.13
        z = -0.22 - (y - 1.62) * 0.2195
        with p.frame(0, y, z + 0.035, 0, -12.4):
            pele(p, [[(x, v, 0.012 - 0.03 * (1 - (x / 0.3) ** 2)) for x in (-0.3, -0.15, 0, 0.15, 0.3)] for v in (0.0, 0.1)], 'PaintGreen', 0.02, liso=False)
    macio(p, -0.315, 2.41, -0.475, 0.315, 2.475, -0.41, 'White', 0.03, 0.02, 3, eixo='y')
    with p.frame(0.44, 1.99, 0.05, 0, 0, 0):
        cx(p, -0.09, -0.012, -0.13, 0.03, 0.004, 0.14, 'WoodDark', 0.0)
        cx(p, -0.075, 0.004, -0.11, 0.018, 0.012, 0.11, 'Paper', 0)
        cx(p, -0.05, 0.01, 0.09, -0.005, 0.024, 0.125, 'SteelGrayLight', 0.0)
    with p.frame(0, 2.2, -0.4, 180, 12): cx(p, -0.2, -0.13, 0.0, 0.2, 0.13, 0.02, 'PaintGreen', 0.006), p.texto('JUIZ', (0, 0, 0.022), 0.11, 'EyeWhite', largura=0.3)
    for y in (2.12, 2.24): cx(p, -0.31, y, -0.425, 0.31, y + 0.03, -0.34, 'White', 0.005)
    garrafa(p, -0.3, 1.19, 0.26, 0.2, 'GlacierBlue', 'ClothBlue', 'EyeWhite')


@cid('bl_pranchas', 2.20, 0.62, 2.34, 'cavalete de bambu com pranchas de surfe', fora=True)
def pranchas(p, rng, i):
    for x in (-1.0, 1.0):
        tubo(p, [(x, 0, 0.24), (x, 1.56, -0.2)], [0.045, 0.036], 'BarkLight', 9)
        tubo(p, [(x, 0, -0.27), (x, 1.3, -0.14)], [0.04, 0.034], 'BarkLight', 9)
        tubo(p, [(x, 0.32, 0.17), (x, 0.32, -0.25)], 0.028, 'BarkLight', 8)
        for t in (0.25, 0.5, 0.75): tor(p, [(0.045, -0.012), (0.05, 0), (0.045, 0.012)], 'WoodDark', 9, (x, 1.56 * t, 0.24 - 0.44 * t), em='d')
        for y, z in ((1.24, -0.12), (0.44, 0.09)): aro(p, (x, y, z), 0.048, 0.013, 'Rope', 'y', 10, 5)
    for y, z in ((0.46, -0.04), (1.26, -0.148)):
        tubo(p, [(-1.1, y, z), (1.1, y, z)], 0.036, 'WoodLight', 9)
        for q in range(5): tor(p, [(0.045, -0.02), (0.045, 0.02)], 'ClothNavy', 9, (-0.96 + q * 0.48, y, z), 'x')
    tubo(p, [(-1.02, 0.075, 0.2), (1.02, 0.075, 0.2)], 0.032, 'WoodLight', 8)
    tubo(p, [(-1.02, 0.03, 0.05), (1.02, 0.03, 0.05)], 0.028, 'WoodLight', 8)
    for x in (-1.0, 1.0): aro(p, (x, 0.09, 0.205), 0.045, 0.012, 'Rope', 'x', 10, 5)
    pinturas = (('ClothYellow', 'ClothOrange', 'EyeWhite'), ('ClothPink', 'EyeWhite', 'ClothNavy'), (turquesa, 'EyeWhite', 'ClothYellow'), ('ClothOrange', 'EyeWhite', 'ClothRed'))
    for q, (base, risca, ponta) in enumerate(pinturas):
        x, h, larg = -0.72 + q * 0.48, (2.2, 2.04, 2.28, 2.12)[q], (0.215, 0.225, 0.21, 0.2)[q]
        with p.frame(x, 0.045, 0.135, 0, -7.6):
            n, m = 22, 12
            linhas = []
            for k in range(n + 1):
                t = k / n
                w = larg * (math.sin(math.pi * min(1.0, t * 0.5 + 0.2) ** 1.0) if t < 0.6 else math.sqrt(max(0.0, 1 - ((t - 0.6) / 0.4) ** 2.2)) * math.sin(math.pi * 0.5))
                w = max(0.008, w * (0.62 + 0.38 * min(1, t / 0.12)) if t < 0.12 else w)
                e = 0.03 * (1 - 0.75 * abs(2 * t - 1) ** 3)
                r = 0.05 * max(0, t - 0.7) ** 1.5 * 6
                linhas.append([(math.cos(math.tau * s / m) * w, h * t, 0.012 * r * 10 + math.sin(math.tau * s / m) * e) for s in range(m)])

            def tinta(k, s):
                frente = 0 <= s < m // 2
                meio = s in (2, 3)
                if q == 0: return risca if meio else ponta if k > 17 else base
                if q == 1: return ponta if k in (5, 7) else risca if (k > 14 or k < 3) else base
                if q == 2: return ponta if k > 18 or k in (3, 4) else risca if k in (2, 5, 16, 17) or meio and 5 < k < 16 else base
                return risca if 8 <= k <= 13 and (k % 2 == 0) else ponta if k < 4 else base
            p.aneis(linhas, tinta, liso=True)
            for a, y, inc in ((0, 0.16, 0), (-0.11, 0.3, 10), (0.11, 0.3, -10)):
                with p.frame(a, y, -0.02, 0, 0, inc): p.prisma([(-0.02, -0.07), (-0.02, 0.07), (-0.1, -0.01), (-0.12, -0.06), (-0.09, -0.08)], 'x', -0.005, 0.005, ponta)
            tor(p, [(0.018, 0.0), (0.018, 0.034)], 'ClothBlack', 8, (0, 0.2, 0), 'z', em='d')


@cid('bl_ducha', 1.08, 1.12, 2.62, 'ducha de praia em forma de prancha', fora=True, variantes=2, solido=[(-0.14, 0, -0.45, 0.14, 2.5, -0.28)], centra='')
def ducha(p, rng, i):
    cor, risca = ((turquesa, 'White'), ('ClothPink', 'ClothYellow'))[i]
    tor(p, [(0.54, 0), (0.54, 0.05), (0.5, 0.075), (0.45, 0.075), (0.43, 0.045)], 'Concrete', 28)
    for q in range(7):
        x = -0.36 + q * 0.12
        c = math.sqrt(max(0.02, 0.43 ** 2 - x * x))
        cx(p, x - 0.05, 0.05, -c + 0.02 if abs(x) > 0.18 else -0.27, x + 0.05, 0.082, c - 0.02, ('PlankLight', 'WoodLight')[q % 2], 0.008)
    n, m = 18, 12
    linhas = []
    for k in range(n + 1):
        t = k / n
        w = 0.2 * math.sin(math.pi * (0.16 + 0.74 * t)) ** 0.7 * (1 if t < 0.8 else math.sqrt(max(0.004, 1 - ((t - 0.8) / 0.2) ** 2)))
        linhas.append([(math.cos(math.tau * s / m) * w, 0.05 + 2.38 * t, -0.37 + math.sin(math.tau * s / m) * 0.042) for s in range(m)])
    p.aneis(linhas, lambda k, s: risca if s in (2, 3) or k in (4, 6) else cor, liso=True)
    macio(p, -0.17, 0.045, -0.47, 0.17, 0.2, -0.27, 'Concrete', 0.06, 0.03, 3)
    tubo(p, [(0, 2.02, -0.32), (0, 2.02, -0.26), (0, 2.56, -0.26), (0, 2.56, 0.08), (0, 2.42, 0.08)], 0.021, 'SteelGrayLight', 9, 0.1, 4)
    for y in (2.1, 2.28): cx(p, -0.035, y - 0.018, -0.34, 0.035, y + 0.018, -0.235, 'SteelGrayDark', 0.007)
    tor(p, [(0.025, 2.45), (0.035, 2.41), (0.13, 2.375), (0.135, 2.36), (0.12, 2.352)], 'SteelGrayLight', 20, (0, 0, 0.08))
    for r, k in ((0.045, 6), (0.09, 11)):
        for q in range(k): rebite(p, math.cos(math.tau * q / k) * r, 2.353, 0.08 + math.sin(math.tau * q / k) * r, 'y', 0.007, 'SteelGrayDark', -1)
    tubo(p, [(0, 1.12, -0.3), (0, 2.03, -0.3)], 0.016, 'SteelGrayLight', 8)
    tor(p, [(0.05, -0.33), (0.05, -0.29), (0.035, -0.28)], 'SteelGrayLight', 14, (0, 1.12, 0), 'z')
    tor(p, [(0.018, -0.29), (0.018, -0.235)], 'SteelGrayLight', 8, (0, 1.12, 0), 'z')
    for q in range(4):
        a = math.radians(45 + 90 * q)
        tubo(p, [(0, 1.12, -0.243), (math.cos(a) * 0.055, 1.12 + math.sin(a) * 0.055, -0.243)], 0.01, 'SteelGrayLight', 7)
        bolha(p, (math.cos(a) * 0.06, 1.12 + math.sin(a) * 0.06, -0.243), 0.016, 'ClothRed', 8, 5)
    tubo(p, [(0.02, 0.5, -0.33), (0.02, 0.5, -0.2), (0.02, 0.44, -0.18)], 0.018, 'Brass', 8, 0.03), tor(p, [(0.03, 0.52), (0.026, 0.545)], 'ClothBlue', 10, (0.02, 0, -0.25))
    cx(p, -0.12, 1.36, -0.335, 0.12, 1.375, -0.23, 'SteelGrayLight', 0.0), macio(p, -0.08, 1.375, -0.3, 0.0, 1.41, -0.25, 'PlasterMint', 0.018, 0.01, 2)


@cid('bl_cama_redonda', 2.54, 2.56, 1.62, 'cama redonda de lua de mel com cabeceira de concha', variantes=3, frente=0.4)
def camaRedonda(p, rng, i):
    manta, casca, neon_ = (('ClothPink', rosa, 'Neon'), (turquesa, menta, 'LumeCyan'), ('ClothOrange', pessego, 'HotSpark'))[i]
    n = 40
    c = (0, 0, 0.12)
    tor(p, [(0.94, 0), (0.94, 0.09)], 'ClothBlack', n, c)
    aro(p, (0, 0.07, 0.12), 0.952, 0.016, neon_, 'y', n, 6, 'g')
    tor(p, [(1.06, 0.08), (1.12, 0.1), (1.13, 0.14), (1.13, 0.24), (1.1, 0.27)], 'White', n, c)
    for q in range(n // 2):
        a = math.tau * q / (n // 2)
        rebite(p, math.cos(a) * 1.13, 0.19, 0.12 + math.sin(a) * 1.13, 'y', 0.012, 'Gold')
    tor(p, [(1.06, 0.26), (1.13, 0.29), (1.145, 0.38), (1.12, 0.47), (1.02, 0.52)], 'EyeWhite', n, c)
    m = 30
    grade = []
    raios = ((0.0, 0.575), (0.35, 0.58), (0.7, 0.57), (0.95, 0.55), (1.09, 0.515), (1.165, 0.44), (1.185, 0.34), (1.19, 0.24))
    for r, y in raios:
        linha = []
        for q in range(m + 1):
            a = math.radians(-14 + 208 * q / m)
            onda = 0.018 * math.sin(q * 1.9) * max(0, (r - 0.9) / 0.29) if r > 0.9 else 0.012 * math.sin(q * 0.9) * (r > 0.1)
            linha.append((math.cos(a) * (r + onda * 0.8), y + (onda * 0.4 if r < 1.1 else 0.03 * math.sin(q * 0.7) * (y < 0.3)), 0.12 + math.sin(a) * (r + onda * 0.8)))
        grade.append(linha)
    grade[0] = [(math.cos(math.radians(-14 + 208 * q / m)) * 0.05, 0.575, 0.12 + math.sin(math.radians(-14 + 208 * q / m)) * 0.05) for q in range(m + 1)]
    pele(p, grade, lambda a, q: 'EyeWhite' if a == 6 else manta, 0.02)
    dobra1 = [[(x, 0.587 + 0.018 * math.sin(math.pi * k / 4) + 0.004 * math.sin(x * 9), z) for x in [-1.03 + 2.06 * q / 10 for q in range(11)]] for k, z in enumerate((0.06, 0.02, -0.06, -0.14, -0.18))]
    pele(p, [[(x * (1.0 if abs(x) < 0.9 else 1.0), y - 0.05 * max(0, abs(x) - 0.9) / 0.13, z) for x, y, z in l] for l in dobra1], 'EyeWhite', 0.02)
    gomo = 9
    for q in range(gomo):
        a, b = math.radians(-6 + 192 * q / gomo), math.radians(-6 + 192 * (q + 1) / gomo)
        cor = (casca, 'White')[q % 2]
        linhas = []
        for t, larg in ((0.12, 0.98), (0.35, 0.98), (0.65, 0.97), (0.88, 0.94), (0.98, 0.8), (1.03, 0.45)):
            meio, meia = (a + b) / 2, (b - a) / 2 * larg
            anel = []
            for k in range(7):
                f = -1 + 2 * k / 6
                anel.append((math.cos(meio + meia * f) * t * 1.2, 0.36 + math.sin(meio + meia * f) * t * 1.17, -1.13 + 0.085 * math.cos(f * math.pi / 2) * (0.5 + 0.5 * t) + 0.02 * t))
            linhas.append(anel + [(math.cos(meio + meia) * t * 1.2, 0.36 + math.sin(meio + meia) * t * 1.17, -1.21), (math.cos(meio - meia) * t * 1.2, 0.36 + math.sin(meio - meia) * t * 1.17, -1.21)])
        p.aneis(linhas, cor, liso=True)
    tor(p, [(0.2, -1.2), (0.2, -1.03), (0.15, -0.99), (0.05, -0.97)], 'Gold', 20, (0, 0.4, 0), 'z')
    macio(p, -1.12, 0, -1.215, 1.12, 0.42, -1.1, 'White', 0.1, 0.02, 4, eixo='z')
    macio(p, -1.16, 0, -1.225, 1.16, 0.08, -1.08, 'ClothBlack', 0.02, 0.01, 2)
    tubo(p, [(math.cos(math.radians(-6 + 192 * k / 36)) * 1.2, 0.36 + math.sin(math.radians(-6 + 192 * k / 36)) * 1.17, -1.19) for k in range(37)], 0.032, 'Gold', 7)
    tubo(p, [(math.cos(math.radians(-6 + 192 * k / 36)) * 1.24, 0.36 + math.sin(math.radians(-6 + 192 * k / 36)) * 1.21, -1.18) for k in range(37)], 0.017, neon_, 6, em='g')
    for x, g in ((-0.42, 8), (0.42, -8)): travesseiro(p, (x, 0.66, -0.58), 0.66, 0.24, 0.42, 'EyeWhite', (g, 20, 0), 7, vies=manta)
    cor_ = [(16 * math.sin(t) ** 3 / 17, (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)) / 17) for t in [math.tau * k / 24 for k in range(24)]]
    with p.frame(0, 0.72, -0.34, 0, -58):
        niveis = ((0.4, -0.075), (0.8, -0.055), (1.0, 0.0), (0.8, 0.055), (0.4, 0.075))
        p.aneis([[(x * 0.2 * e, y * 0.2 * e, z) for x, y in cor_] for e, z in niveis], 'ClothRed' if i != 2 else 'ClothPink', liso=True)


@cid('bl_jacuzzi', 2.42, 2.42, 1.02, 'banheira redonda de hidromassagem, com apoio, jatos e balde de gelo', fora=True, solido=[(-1.15, 0, -0.75, -0.85, 0.7, 0.75), (0.85, 0, -0.75, 1.15, 0.7, 0.75), (-0.75, 0, -1.15, 0.75, 0.7, -0.85), (-0.75, 0, 0.85, 0.75, 0.7, 1.15), (-0.9, 0, -0.9, 0.9, 0.35, 0.9)], centra='', depois=lambda b, i: agua_jacuzzi(b))
def jacuzzi(p, rng, i):
    n = 40
    tor(p, [(1.13, 0), (1.13, 0.07), (1.15, 0.075)], 'WoodDark', n)
    for q in range(n):
        a = math.tau * (q + 0.5) / n
        for k in range(3):
            with p.frame(math.sin(a) * 1.135, 0.085 + k * 0.175, math.cos(a) * 1.135, math.degrees(a)): cx(p, -0.083, 0, -0.03, 0.083, 0.165, 0.022, (('White', turquesa)[(q + k) % 2] if k != 1 else (rosa, 'White')[q % 2]), 0.007 if k == 1 else 0.0)
    tor(p, [(0.02, 0.1), (1.1, 0.1), (1.12, 0.6), (1.18, 0.61), (1.205, 0.65), (1.2, 0.695), (1.16, 0.725), (1.0, 0.735), (0.94, 0.715), (0.915, 0.66), (0.89, 0.5), (0.84, 0.43), (0.62, 0.41), (0.56, 0.37), (0.52, 0.16), (0.02, 0.14)], 'White', n)
    for q in range(6):
        a = math.tau * (q + 0.5) / 6
        with p.frame(math.sin(a) * 0.9, 0.55, math.cos(a) * 0.9, math.degrees(a) + 180): tor(p, [(0.045, -0.03), (0.045, 0.012), (0.025, 0.018), (0.02, 0.006)], 'SteelGrayLight', 12, (0, 0, 0), 'z')
    for a in (-0.55, 0.55, 2.6, 3.68):
        with p.frame(math.sin(a) * 1.0, 0.745, math.cos(a) * 1.0, math.degrees(a)): travesseiro(p, (0, 0.02, -0.02), 0.36, 0.1, 0.17, ('ClothPink', turquesa)[a > 2], (0, 14, 0), 5)
    for s in (-1, 1): tubo(p, [(1.17, 0.7, s * 0.2), (1.17, 1.0, s * 0.2), (0.86, 1.0, s * 0.2), (0.8, 0.46, s * 0.2)], 0.02, 'SteelGrayLight', 8, 0.12, 4)
    for s in (-1, 1): tor(p, [(0.045, 0.7), (0.04, 0.735)], 'SteelGrayLight', 12, (1.17, 0, s * 0.2))
    tor(p, [(0.085, 0.725), (0.085, 0.745), (0.07, 0.75)], 'SteelGrayDark', 14, (-1.07, 0, 0))
    for q, c in enumerate(('LumeCyan', 'Neon', 'HotSpark')): tor(p, [(0.016, 0.749), (0.012, 0.758)], c, 8, (-1.07 + math.cos(q * 2.1) * 0.042, 0, math.sin(q * 2.1) * 0.042), em='g')
    x, z = -0.74, -0.76
    tor(p, [(0.075, 0.73), (0.1, 0.9), (0.105, 0.905), (0.098, 0.91), (0.085, 0.84)], 'SteelGrayLight', 16, (x, 0, z), tampas=(True, False))
    for q in range(7): cx(p, x - 0.07 + (q % 3) * 0.055, 0.86 + 0.01 * (q % 2), z - 0.06 + (q // 3) * 0.045, x - 0.03 + (q % 3) * 0.055, 0.9 + 0.01 * (q % 2), z - 0.02 + (q // 3) * 0.045, 'GlacierIce', 0.008)
    with p.frame(x + 0.015, 0.77, z, 0, 0, -14): garrafa(p, 0, 0, 0, 0.26, 'PineLight', 'PlasterCream', 'Gold', 9)
    a = math.radians(152)
    with p.frame(math.sin(a) * 1.075, 0.74, math.cos(a) * 1.075, math.degrees(a)): pele(p, [[(x, y, z) for x in (-0.17, 0, 0.17)] for y, z in ((-0.3, 0.155), (-0.1, 0.15), (-0.02, 0.135), (0.012, 0.06), (0.012, -0.05), (-0.02, -0.105), (-0.09, -0.135))], lambda q, r: ('ClothYellow', 'EyeWhite')[q % 3 == 1], 0.014)


def agua_jacuzzi(b):
    from ABISMO_base import tanque, queda
    b.a.pol([(math.cos(-math.tau * q / 18) * 0.9, 0.62, math.sin(-math.tau * q / 18) * 0.9) for q in range(18)], 'WaterShallow')
    tanque(b, 0, 0.62, 0, 0.9, 0.9, 0.25)
    queda(b, 0.3, 0.63, 0.2, 0, 0.3, 0.0, 0.1, 'espuma')


@cid('bl_trampolim', 0.82, 2.98, 1.40, 'trampolim baixo; pula para +z', fora=True, solido=[(-0.3, 0, -1.4, 0.3, 0.72, 0.3)], centra='')
def trampolim(p, rng, i):
    macio(p, -0.4, 0, -1.42, 0.4, 0.1, 0.32, 'White', 0.08, 0.025, 3)
    for k, z in enumerate((-1.36, -1.14)):
        y = 0.2 + k * 0.2
        cx(p, -0.27, y, z - 0.11, 0.27, y + 0.045, z + 0.12, turquesa, 0.012)
        for q in range(3): cx(p, -0.24, y + 0.044, z - 0.08 + q * 0.065, 0.24, y + 0.05, z - 0.055 + q * 0.065, 'White', 0, 'd')
    for s in (-1, 1):
        ripa(p, (s * 0.29, 0.08, -1.46), (s * 0.29, 0.64, -0.92), 0.045, 0.1, 'White', 0.01)
        p.prisma([(-0.98, 0.08), (-0.86, 0.62), (-0.62, 0.62), (-0.5, 0.08)], 'x', s * 0.24, s * 0.3, 'White')
        p.prisma([(-0.16, 0.08), (-0.04, 0.58), (0.12, 0.58), (0.24, 0.08)], 'x', s * 0.24, s * 0.3, 'White')
        tubo(p, [(s * 0.36, 0.09, -1.34), (s * 0.36, 1.32, -1.1), (s * 0.36, 1.38, -0.2), (s * 0.36, 0.09, 0.1)], 0.023, 'SteelGrayLight', 9, 0.18, 4)
        tubo(p, [(s * 0.36, 0.72, -1.216), (s * 0.36, 0.78, -0.04)], 0.017, 'SteelGrayLight', 8)
        for z in (-1.34, 0.1): tor(p, [(0.055, 0.09), (0.05, 0.115)], 'SteelGrayLight', 12, (s * 0.36, 0, z))
    cx(p, -0.27, 0.56, -0.9, 0.27, 0.645, -0.6, 'SteelGrayDark', 0.012)
    tor(p, [(0.055, -0.33), (0.055, 0.33)], 'Rubber', 14, (0, 0.6, 0.04), 'x')
    for s in (-1, 1): tor(p, [(0.07, s * 0.3), (0.07, s * 0.345), (0.04, s * 0.355)], 'SteelGrayLight', 14, (0, 0.6, 0.04), 'x')
    n = 14
    curva_ = lambda z: 0.655 + 0.03 * ((z + 1.0) / 2.5) + 0.018 * max(0.0, (z - 0.04) / 1.45) ** 2
    linhas = [[(x, curva_(z) + y, z) for x, y in ((-0.225, 0.008), (-0.25, 0.025), (-0.235, 0.05), (0.235, 0.05), (0.25, 0.025), (0.225, 0.008))] for z in [-1.0 + 2.49 * k / n for k in range(n + 1)]]
    p.aneis(linhas, lambda k, s: turquesa if s == 2 else 'White')
    for k in range(17):
        z = -0.6 + k * 0.12
        cx(p, -0.2, curva_(z) + 0.046, z, 0.2, curva_(z) + 0.056, z + 0.035, 'LumeTeal', 0, 'd')
    cx(p, -0.24, curva_(1.4) + 0.004, 1.38, 0.24, curva_(1.4) + 0.058, 1.47, 'ClothRed', 0.008)
    rebites(p, [(x, curva_(-0.75) + 0.05, z) for x in (-0.16, 0.16) for z in (-0.82, -0.68)], 'y', 0.02)


@cid('bl_guarita', 2.78, 2.78, 3.55, 'guarita redonda do portão: balcão de atender em +z, porta atrás', fora=True, luz=(0, 2.4, 1.6), brilho=('TorchGlow', 9.0, 1.8))
def guarita(p, rng, i):
    n = 24
    anel = lambda r, y: [(math.sin(math.tau * q / n) * r, y, math.cos(math.tau * q / n) * r) for q in range(n)]
    p.aneis([anel(1.16, 0), anel(1.16, 0.1), anel(1.1, 0.13)], 'Concrete', liso=False)
    p.aneis([anel(1.03, 0.1), anel(1.03, 0.98)], lambda a, q: rosa if q % 2 else 'White')
    for y, cor in ((0.2, turquesa), (0.8, turquesa)): p.aneis([anel(1.035, y - 0.008), anel(1.052, y), anel(1.052, y + 0.07), anel(1.035, y + 0.078)], cor, liso=False)
    p.aneis([anel(1.02, 0.96), anel(1.13, 0.975), anel(1.15, 1.0), anel(1.13, 1.03), anel(0.95, 1.035), anel(0.93, 1.0)], 'White', (False, False), liso=True)
    p.aneis([anel(0.95, 0.99), anel(0.95, 0.13), anel(0.02, 0.13)], lambda a, q: 'PlasterCream' if a == 0 else ('White', turquesa)[q // 2 % 2], (False, False), avesso=True)
    for q in range(0, n, 3):
        a = math.tau * q / n
        if q in (0,): continue
        with p.frame(math.sin(a) * 0.985, 0, math.cos(a) * 0.985, math.degrees(a)): cx(p, -0.04, 1.02, -0.035, 0.04, 2.34, 0.035, 'White', 0.01)
    for s in (-1, 1):
        a = s * math.tau * 1.5 / n
        with p.frame(math.sin(a) * 0.985, 0, math.cos(a) * 0.985, math.degrees(a)): cx(p, -0.035, 1.02, -0.035, 0.035, 2.34, 0.035, 'White', 0.01)
    for q in range(n):
        if q in (n - 2, n - 1, 0, 1): continue
        a, b = anel(0.985, 0)[q], anel(0.985, 0)[(q + 1) % n]
        p.v.face([(a[0], 1.03, a[2]), (b[0], 1.03, b[2]), (b[0], 2.3, b[2]), (a[0], 2.3, a[2])], 'Glass', both=True)
    macio(p, -0.52, 1.03, 0.72, 0.52, 1.075, 1.33, 'WoodLight', 0.1, 0.015, 4)
    for s in (-1, 1): tubo(p, [(s * 0.36, 1.03, 1.26), (s * 0.36, 0.74, 0.95)], 0.018, 'BrassDark', 6)
    p.aneis([anel(0.92, 2.28), anel(1.04, 2.28), anel(1.3, 2.36), anel(1.34, 2.42), anel(1.34, 2.52), anel(1.29, 2.57), anel(1.06, 2.6), anel(1.04, 2.7), anel(1.0, 2.74), anel(0.66, 2.86), anel(0.64, 2.95), anel(0.6, 2.98), anel(0.22, 3.1), anel(0.05, 3.14)], lambda a, q: 'White' if a in (0, 1, 5, 6) else turquesa if a in (2, 3, 4) else rosa if a in (7, 8, 9) else 'White' if a in (10, 11) else turquesa, liso=True)
    aro(p, (0, 2.47, 0), 1.36, 0.024, 'Neon', 'y', 36, 6, 'g')
    aro(p, (0, 2.67, 0), 1.075, 0.02, 'LumeCyan', 'y', 30, 6, 'g')
    for q in range(12): rebite(p, math.sin(math.tau * q / 12) * 1.335, 2.47, math.cos(math.tau * q / 12) * 1.335, 'y', 0.026, 'MetalLight')
    tor(p, [(0.06, 3.12), (0.05, 3.18), (0.02, 3.2), (0.016, 3.5), (0.004, 3.55)], 'Gold', 12)
    for r, y in ((0.1, 3.24), (0.075, 3.33), (0.05, 3.41)): aro(p, (0, y, 0), r, 0.01, 'Gold', 'y', 16, 6), ripa(p, (-r, y, 0), (r, y, 0), 0.012, 0.01, 'Gold', 0)
    with p.frame(0, 0, 0, 180):
        cx(p, -0.45, 0.11, 0.9, 0.45, 2.3, 1.03, 'White', 0.012)
        cx(p, -0.37, 0.13, 1.02, 0.37, 2.2, 1.065, turquesa, 0.012)
        tor(p, [(0.2, 1.062), (0.2, 1.085), (0.16, 1.09)], 'White', 20, (0, 1.66, 0), 'z', (False, False))
        tor(p, [(0.165, 1.066), (0.16, 1.076)], 'VisorGlass', 20, (0, 1.66, 0), 'z')
        for y in (0.5, 1.9): cx(p, 0.36, y, 1.05, 0.41, y + 0.12, 1.08, 'BrassDark', 0.006)
        tubo(p, [(-0.29, 1.0, 1.06), (-0.29, 1.0, 1.12), (-0.29, 1.22, 1.12), (-0.29, 1.22, 1.06)], 0.014, 'Brass', 8, 0.04)
        cx(p, -0.42, 0.0, 1.0, 0.42, 0.09, 1.36, 'Concrete', 0.015)
    tor(p, [(0.17, 0.62), (0.18, 0.66), (0.16, 0.7)], 'ClothPink', 14, (0.0, 0, -0.15))
    tor(p, [(0.14, 0.12), (0.03, 0.16), (0.025, 0.63)], 'SteelGrayDark', 10, (0.0, 0, -0.15))
    cx(p, 0.16, 1.075, 0.86, 0.36, 1.12, 1.04, 'ClothRed', 0.01)
    tubo(p, [(0.17, 1.15, 0.95), (0.19, 1.175, 0.95), (0.33, 1.175, 0.95), (0.35, 1.15, 0.95)], 0.018, 'ClothRed', 8, 0.02)
    tor(p, [(0.05, 1.12), (0.045, 1.13)], 'EyeWhite', 12, (0.26, 0, 0.89))
    cx(p, -0.36, 1.075, 0.86, -0.1, 1.09, 1.06, 'Paper', 0), ripa(p, (-0.12, 1.1, 1.02), (-0.2, 1.1, 0.9), 0.012, 0.012, 'ClothBlue', 0)
    tor(p, [(0.07, 0), (0.06, 0.035), (0.02, 0.05)], 'Brass', 14, (0.0, 1.075, 1.2))
    with p.frame(0, 2.17, 1.0):
        cx(p, -0.5, -0.1, -0.03, 0.5, 0.11, 0.03, 'ClothNavy', 0.014)
        letreiro(p, 'PORTARIA', (0, 0.005, 0.036), 0.12, 'Neon', em='g', largura=0.82)
    tor(p, [(0.03, 2.3), (0.1, 2.24), (0.16, 2.2), (0.15, 2.19)], 'White', 14, (0, 0, 0)), tor(p, [(0.1, 2.2), (0.06, 2.15), (0.01, 2.13)], 'Flash', 12, em='g')


@cid('bl_carrinho_golfe', 1.42, 2.56, 1.98, 'carrinho elétrico do resort com franja no teto e tacos atrás', fora=True, variantes=2)
def carrinhoGolfe(p, rng, i):
    cor, risca = ((rosa, 'White'), (menta, 'White'))[i]
    for s in (-1, 1):
        for z in (-0.78, 0.8):
            pneuBom(p, s * 0.52, 0.24, z, 0.24, 0.19, s, 'White', n=18, estilo='calota')
        ripa(p, (s * 0.28, 0.24, -0.95), (s * 0.28, 0.24, 1.0), 0.07, 0.09, 'SteelGrayDark', 0.01)
    for z in (-0.78, 0.8): tubo(p, [(-0.5, 0.24, z), (0.5, 0.24, z)], 0.035, 'SteelGrayDark', 8)
    cx(p, -0.56, 0.3, -0.5, 0.56, 0.36, 0.62, 'ClothBlack', 0.012)
    for q in range(7): cx(p, -0.44, 0.355, -0.02 + q * 0.085, 0.44, 0.365, 0.02 + q * 0.085, 'SteelGrayDark', 0, 'd')
    for s in (-1, 1): macio(p, s * 0.54, 0.27, -0.44, s * 0.62, 0.38, 0.5, cor, 0.03, 0.015, 2, eixo='z')

    def frente_(z, w, y0, y1, r=0.12): return [(u, (y0 + y1) / 2 + v, z) for u, v in quinas(w * 2, y1 - y0, r, 3)]
    p.aneis([frente_(0.56, 0.36, 0.34, 0.99, 0.05), frente_(0.6, 0.38, 0.32, 1.0, 0.08), frente_(0.86, 0.38, 0.3, 0.92, 0.12), frente_(1.1, 0.36, 0.28, 0.76, 0.14), frente_(1.18, 0.3, 0.32, 0.64, 0.12)], cor, liso=True)
    for s in (-1, 1):
        arco_ = []
        for k in range(9):
            a = math.radians(-8 + 196 * k / 8)
            arco_.append([(x, 0.24 + math.sin(a) * rr, 0.8 + math.cos(a) * rr) for x, rr in ((s * 0.34, 0.31), (s * 0.6, 0.31), (s * 0.635, 0.3), (s * 0.635, 0.275), (s * 0.34, 0.275))])
        p.aneis(arco_, cor, liso=True)
        arco2 = []
        for k in range(9):
            a = math.radians(-8 + 196 * k / 8)
            arco2.append([(x, 0.24 + math.sin(a) * rr, -0.78 + math.cos(a) * rr) for x, rr in ((s * 0.34, 0.31), (s * 0.6, 0.31), (s * 0.635, 0.3), (s * 0.635, 0.275), (s * 0.34, 0.275))])
        p.aneis(arco2, cor, liso=True)
        tor(p, [(0.075, 1.07), (0.08, 1.165), (0.066, 1.175)], 'SteelGrayLight', 16, (s * 0.24, 0.6, 0), 'z', tampas=(False, False)), tor(p, [(0.068, 1.165), (0.05, 1.185), (0.01, 1.192)], 'Flash', 14, (s * 0.24, 0.6, 0), 'z', em='g')
    macio(p, -0.46, 0.27, 1.14, 0.46, 0.36, 1.23, 'SteelGrayLight', 0.03, 0.02, 3, eixo='y')
    tor(p, [(0.07, 1.165), (0.065, 1.19)], 'White', 18, (0, 0.46, 0), 'z'), p.prisma([(math.sin(math.tau * k / 16) * (0.055 if k % 2 else 0.035), 0.46 + math.cos(math.tau * k / 16) * (0.055 if k % 2 else 0.035)) for k in range(16)], 'z', 1.185, 1.196, 'ClothOrange')
    macio(p, -0.54, 0.34, -1.1, 0.54, 0.68, -0.12, cor, 0.07, 0.03, 3)
    cx(p, -0.545, 0.5, -0.9, 0.545, 0.53, -0.14, risca, 0)
    for x in (-0.27, 0.27):
        travesseiro(p, (x, 0.735, -0.33), 0.52, 0.17, 0.5, 'EyeWhite', n=6, vies=cor)
        with p.frame(x, 1.02, -0.62, 0, 0): travesseiro(p, (0, 0, 0), 0.52, 0.15, 0.46, 'EyeWhite', (0, 82, 0), 6, vies=cor)
    for s in (-1, 1): tubo(p, [(s * 0.54, 0.66, -0.12), (s * 0.55, 0.92, -0.14), (s * 0.55, 0.94, -0.56), (s * 0.5, 0.94, -0.66)], 0.017, 'SteelGrayLight', 8, 0.08)
    tubo(p, [(-0.5, 0.84, -0.68), (0.5, 0.84, -0.68)], 0.02, 'SteelGrayDark', 8), tubo(p, [(-0.5, 1.16, -0.7), (0.5, 1.16, -0.7)], 0.02, 'SteelGrayDark', 8)
    for s in (-1, 1):
        tubo(p, [(s * 0.36, 0.95, 0.62), (s * 0.55, 1.12, 0.6), (s * 0.55, 1.83, 0.4)], 0.02, 'White', 9, 0.1)
        tubo(p, [(s * 0.5, 0.6, -0.72), (s * 0.55, 1.84, -0.84)], 0.02, 'White', 9)
    p.v.face([(-0.52, 1.08, 0.61), (0.52, 1.08, 0.61), (0.52, 1.74, 0.425), (-0.52, 1.74, 0.425)], 'Glass', both=True)
    for y, z in ((1.08, 0.612), (1.75, 0.424)): tubo(p, [(-0.55, y, z), (0.55, y, z)], 0.013, 'White', 7)
    niveis = [(1.2, 1.8, 1.84), (1.28, 1.88, 1.855), (1.3, 1.9, 1.885), (1.24, 1.84, 1.93), (0.9, 1.4, 1.965), (0.3, 0.6, 1.975)]
    p.aneis([[(u, y, -0.2 + v) for u, v in quinas(w, d, min(w, d) * 0.14, 3)] for w, d, y in niveis], lambda k, q: risca if k != 2 else cor, liso=True)
    volta = quinas(1.29, 1.89, 0.18, 3)
    linhas = []
    for a, b in zip(volta, volta[1:] + volta[:1]):
        m = max(1, round(math.dist(a, b) / 0.1))
        linhas += [(a[0] + (b[0] - a[0]) * k / m, a[1] + (b[1] - a[1]) * k / m) for k in range(m)]
    for q, (a, b) in enumerate(zip(linhas, linhas[1:] + linhas[:1])):
        f = [(a[0], 1.87, a[1] - 0.2), (b[0], 1.87, b[1] - 0.2), (b[0], 1.81, b[1] - 0.2), ((a[0] + b[0]) / 2, 1.775, (a[1] + b[1]) / 2 - 0.2), (a[0], 1.81, a[1] - 0.2)]
        p.k.face(f, (cor, 'EyeWhite')[q % 2], both=True)
    with p.frame(0.27, 1.0, 0.36, 0, 24):
        aro(p, (0, 0, 0), 0.165, 0.014, 'ClothBlack', 'z', 22, 7)
        tor(p, [(0.045, -0.02), (0.04, 0.012)], 'ClothBlack', 12, (0, 0, 0), 'z')
        for a in (90, 210, 330): tubo(p, [(0, 0, 0), (math.cos(math.radians(a)) * 0.16, math.sin(math.radians(a)) * 0.16, 0)], 0.01, 'SteelGrayLight', 6)
        tubo(p, [(0, 0, 0), (0, -0.02, 0.28)], 0.02, 'SteelGrayDark', 8)
    cx(p, -0.34, 0.9, 0.52, 0.34, 0.96, 0.6, 'WoodDark', 0.012)
    for x in (0.13, 0.4): ripa(p, (x, 0.44, 0.52), (x, 0.36, 0.47), 0.07, 0.015, 'SteelGrayLight', 0)
    for s, c in ((-1, 'ClothRed'), (1, 'ClothNavy')):
        with p.frame(s * 0.26, 0.42, -1.05, 0, -9):
            tor(p, [(0.1, 0.0), (0.115, 0.03), (0.115, 0.2), (0.105, 0.36), (0.115, 0.6), (0.125, 0.68), (0.115, 0.7), (0.1, 0.66)], c, 14)
            for y in (0.12, 0.62): tor(p, [(0.119, y), (0.121, y + 0.04)], 'EyeWhite', 14)
            macio(p, -0.07, 0.24, -0.15, 0.07, 0.48, -0.09, c, 0.02, 0.012, 2)
            for q in range(5):
                a = q * 1.26
                x, z, h = math.cos(a) * 0.055, math.sin(a) * 0.055, 0.86 + 0.045 * (q % 3)
                tubo(p, [(x, 0.6, z), (x * 1.3, h, z * 1.3)], 0.006, 'SteelGrayLight', 5)
                if q % 2: macio(p, x * 1.3 - 0.05, h - 0.012, z * 1.3 - 0.016, x * 1.3 + 0.022, h + 0.03, z * 1.3 + 0.016, 'SteelGrayDark', 0.012, 0.006, 2, 1)
                else: bolha(p, (x * 1.3 - 0.012, h, z * 1.3), (0.045, 0.028, 0.032), ('ClothYellow', 'EyeWhite', 'ClothPink')[q % 3], 9, 6)
    macio(p, -0.5, 0.4, -1.22, 0.5, 0.46, -0.98, 'SteelGrayDark', 0.03, 0.012, 2)
    tubo(p, [(-0.46, 0.92, -0.98), (0.46, 0.92, -0.98)], 0.014, 'ClothBlack', 7)
    for s in (-1, 1): tubo(p, [(s * 0.46, 0.92, -0.98), (s * 0.5, 0.92, -0.76)], 0.014, 'ClothBlack', 7), macio(p, s * 0.4, 0.54, -1.115, s * 0.5, 0.6, -1.095, 'LightBladeRed', 0.015, 0.004, 2, 1, eixo='z', em='g')


@cid('bl_portico', 15.26, 2.22, 10.24, 'pórtico do balneário: arco com letreiro de caixa, sol de neon e pilones de curva; vão livre de 9 m', fora=True, solido=[(-7.62, 0, -1.1, -4.55, 4.7, 1.1), (4.55, 0, -1.1, 7.62, 4.7, 1.1), (-5.5, 4.7, -0.9, -4.6, 7.6, 0.9), (4.6, 4.7, -0.9, 5.5, 7.6, 0.9), (-4.8, 5.6, -0.4, -3.0, 7.9, 0.4), (3.0, 5.6, -0.4, 4.8, 7.9, 0.4), (-3.0, 6.3, -0.4, 3.0, 8.6, 0.4)])
def portico(p, rng, i):
    yc, r0, r1, meia = -1.4, 8.1, 9.95, 0.36
    for s in (-1, 1):
        lado = lambda a, b: (min(s * a, s * b), max(s * a, s * b))
        x0, x1 = lado(4.58, 7.62)
        macio(p, x0, 0, -1.1, x1, 0.14, 1.1, 'Concrete', 0.42, 0.03, 5)
        x0, x1 = lado(4.64, 7.56)
        macio(p, x0, 0.12, -1.04, x1, 0.5, 1.04, 'White', 0.4, 0.05, 5)
        x0, x1 = lado(4.625, 7.575)
        macio(p, x0, 0.24, -1.055, x1, 0.34, 1.055, turquesa, 0.41, 0.012, 5, 1)
        for u, larg, fundo, h, cor, viva in ((5.12, 0.80, 0.88, 7.72, rosa, 'Neon'), (5.86, 0.78, 0.74, 6.05, 'White', 'LumeCyan'), (6.58, 0.76, 0.60, 4.45, turquesa, 'HotSpark')):
            x0, x1 = lado(u - larg / 2, u + larg / 2)
            macio(p, x0, 0.46, -fundo, x1, h, fundo, cor, 0.24, 0.2, 4, 3, baixo=0.0)
            for k, y in enumerate((0.86, 1.12, 1.38)): macio(p, x0 - 0.028, y, -fundo - 0.028, x1 + 0.028, y + 0.12, fundo + 0.028, ('ClothPink', 'White', turquesa)[k] if cor == 'White' else 'White', 0.26, 0.02, 4, 1, baixo=0.0)
            for k in range(3): macio(p, x0 - 0.02, h - 0.62 - k * 0.15, -fundo - 0.02, x1 + 0.02, h - 0.56 - k * 0.15, fundo + 0.02, 'Gold' if cor != 'White' else 'ClothPink', 0.255, 0.012, 4, 1, baixo=0.0)
            zf = fundo + 0.045
            tubo(p, [(s * u, 1.62, zf), (s * u, h + 0.045, zf), (s * u, h + 0.045, -zf), (s * u, 1.62, -zf)], 0.036, viva, 8, 0.26, 5, 'g')
            for y in (1.62, 3.0, h - 1.15):
                for z in (-1, 1): macio(p, s * u - 0.05, y - 0.03, min(z * (fundo - 0.02), z * (zf + 0.02)), s * u + 0.05, y + 0.03, max(z * (fundo - 0.02), z * (zf + 0.02)), 'MetalLight', 0.02, 0.008, 2, 1, em='d')
        for z in (-1, 1):
            tor(p, [(0.1, 0.48), (0.1, 0.54), (0.05, 0.56)], 'SteelGrayDark', 12, (s * 5.12, 0, z * 0.97), em='d')
            with p.frame(s * 5.12, 0.6, z * 0.965, 0 if z > 0 else 180, 0):
                with p.frame(0, 0, 0, 0, 62): tor(p, [(0.03, -0.09), (0.07, -0.07), (0.085, 0.07), (0.075, 0.075)], 'SteelGrayDark', 12, (0, 0, 0), 'z', em='d'), tor(p, [(0.07, 0.072), (0.05, 0.084)], 'HotSpark', 12, (0, 0, 0), 'z', em='g')
    n = 34
    lim = math.asin(5.0 / r1)

    def corte(a, z, r): return (math.sin(a) * r, yc + math.cos(a) * r, z)
    linhas = []
    for q in range(n + 1):
        a = -lim + 2 * lim * q / n
        c = 0.07
        linhas.append([corte(a, z, r) for z, r in ((-meia + c, r0), (meia - c, r0), (meia, r0 + c), (meia, r1 - c), (meia - c, r1), (-meia + c, r1), (-meia, r1 - c), (-meia, r0 + c))])
    p.aneis(linhas, lambda a, k: (rosa if (a // 2) % 2 else 'White') if k == 0 else turquesa if k in (2, 6) else 'White', liso=False)
    arcoTubo = lambda r, z, raio, cor, em='k', m=8, f=0.965, passos=30: tubo(p, [corte(-lim * f + 2 * lim * f * q / passos, z, r) for q in range(passos + 1)], raio, cor, m, em=em)
    for z in (-1, 1):
        arcoTubo(r1 - 0.1, z * (meia + 0.012), 0.05, 'White')
        arcoTubo(r0 + 0.1, z * (meia + 0.012), 0.05, 'White')
        arcoTubo(r1 - 0.19, z * (meia + 0.05), 0.03, 'Neon', 'g', 6)
        arcoTubo(r0 + 0.19, z * (meia + 0.05), 0.03, 'LumeCyan', 'g', 6)
        for q in range(9):
            a = lim * 0.9 * (q / 4 - 1)
            for r in (r1 - 0.19, r0 + 0.19): rebite(p, *corte(a, z * (meia - 0.004), r), 'z', 0.05, 'MetalLight', z)
        for q in range(26):
            a = lim * 0.93 * (2 * (q + 0.5) / 26 - 1)
            x, y, _ = corte(a, 0, r0 + 0.006)
            bulbo(p, x, y - 0.012, z * 0.2, 0.044)
        with p.frame(0, 0, 0, 0 if z > 0 else 180):
            for txt, r, h, larg, frente, borda in (('BALNEÁRIO', 9.37, 0.4, 4.2, 'Flash', 'ClothPink'), ('SÃO BENTO', 8.69, 0.6, 5.3, 'Gold', 'HullRed')):
                letreiro(p, txt, (0, yc + r, meia + 0.05), h, borda, borda, 0.055, 'k', larg * 1.02, 0.05, 2, r)
                letreiro(p, txt, (0, yc + r, meia + 0.115), h, frente, 'EyeWhite', 0.07, 'g', larg, 0.014, 4, r)
            for s in (-1, 1):
                a = s * lim * 0.735
                base = Vector(corte(a, meia, (r0 + r1) / 2))
                with p.frame(base.x, base.y + 0.04, base.z + 0.05, 0, 0, -math.degrees(a), 1.45):
                    ave = [(0.02, -0.5), (0.02, -0.06), (-0.14, 0.0), (-0.2, 0.1), (-0.06, 0.17), (0.1, 0.12), (0.17, 0.2), (0.1, 0.34), (0.16, 0.45), (0.25, 0.42), (0.27, 0.32)]
                    tubo(p, [(s * q.x, q.y, 0) for q in spline([(*q, 0) for q in ave], 3)], 0.02, 'Neon', 6, em='g')
                    tubo(p, [(s * 0.06, 0.02, 0), (s * 0.12, -0.2, 0), (s * -0.0, -0.27, 0)], 0.016, 'Neon', 6, em='g')
                    tubo(p, [(s * q.x, q.y, 0.004) for q in spline([(-0.14, 0.06, 0), (-0.04, 0.02, 0), (0.06, 0.07, 0)], 3)], 0.014, 'HotSpark', 6, em='g')
                    for u, v in ((0.02, -0.45), (0.1, 0.14), (0.12, 0.38)): cx(p, s * u - 0.02, v - 0.02, -0.06, s * u + 0.02, v + 0.02, -0.004, 'MetalLight', 0, 'd')
    solNeon(p, 8.78, 1.38, 0.14)


@cid('bl_mureta', 7.16, 0.62, 2.02, 'muro baixo do balneário, com faixas de cor e poste de globo nas pontas; encosta um no outro', fora=True, solido=[(-3.55, 0, -0.22, 3.55, 1.25, 0.22)], luz=(3.2, 1.7, 0), brilho=('TorchGlow', 6.0, 1.1))
def mureta(p, rng, i):
    macio(p, -3.3, 0, -0.18, 3.3, 0.2, 0.18, 'Concrete', 0.03, 0.02, 1, 1)
    n = 24
    onda = [(-3.3 + 6.6 * q / n, 0.98 + 0.12 * math.cos(math.tau * q / n * 2)) for q in range(n + 1)]
    p.prisma([(-3.3, 0.18)] + [(3.3, 0.18)] + onda[::-1], 'z', -0.14, 0.14, pessego)
    for k, (cor, a) in enumerate((('ClothPink', 0.3), ('White', 0.42), (turquesa, 0.54))): macio(p, -3.32, a, -0.16, 3.32, a + 0.075, 0.16, cor, 0.02, 0.014, 1, 1)
    tubo(p, [(x, y + 0.03, 0) for x, y in onda], 0.17, 'White', 10, achata=0.42)
    for s in (-1, 1):
        x = s * 3.28
        macio(p, x - 0.27, 0, -0.27, x + 0.27, 0.22, 0.27, 'Concrete', 0.08, 0.03)
        macio(p, x - 0.22, 0.2, -0.22, x + 0.22, 1.36, 0.22, rosa, 0.1, 0.02, 4)
        for y in (0.98, 1.1, 1.22): macio(p, x - 0.235, y, -0.235, x + 0.235, y + 0.05, 0.235, 'White', 0.11, 0.012, 4, 1)
        macio(p, x - 0.3, 1.36, -0.3, x + 0.3, 1.46, 0.3, 'White', 0.13, 0.04, 4)
        tor(p, [(0.12, 1.45), (0.09, 1.5), (0.09, 1.56), (0.13, 1.6)], 'BrassDark', 14, (x, 0, 0))
        bolha(p, (x, 1.76, 0), 0.2, 'Flash', 16, 8, 'g')
        tor(p, [(0.075, 1.94), (0.05, 1.975), (0.02, 1.985), (0.018, 2.02)], 'BrassDark', 12, (x, 0, 0))


@cid('bl_poste_quadra', 1.72, 1.06, 6.30, 'poste de luz de quadra: travessa com dois refletores virados para +z', solido=[(-0.15, 0, -0.15, 0.15, 6.0, 0.15)], pegada=(-0.28, 0, -0.28, 0.28, 6.2, 0.28), fora=True, luz=(0, 5.6, 0.7), brilho=('Flash', 16.0, 3.0), variantes=2)
def posteQuadra(p, rng, i):
    cor, faixa = (('TrinitMid', 'White'), ('White', turquesa))[i]
    macio(p, -0.28, 0, -0.28, 0.28, 0.12, 0.28, 'Concrete', 0.05, 0.03, 2)
    macio(p, -0.19, 0.115, -0.19, 0.19, 0.145, 0.19, 'SteelGrayDark', 0.03, 0.008, 2, 1)
    for x in (-0.14, 0.14):
        for z in (-0.14, 0.14): tor(p, [(0.024, 0.14), (0.024, 0.165), (0.012, 0.167), (0.012, 0.2)], 'SteelGrayLight', 6, (x, 0, z), em='d')
    tor(p, [(0.105, 0.14), (0.1, 0.5), (0.085, 3.0), (0.065, 6.08)], cor, 14)
    for q in range(4):
        with p.frame(0, 0.145, 0, 45 + 90 * q): p.prisma([(0.08, 0.0), (0.17, 0.0), (0.095, 0.22), (0.08, 0.22)], 'z', -0.01, 0.01, cor)
    for y, h in ((1.5, 0.16), (1.72, 0.06)): tor(p, [(0.105, y), (0.105, y + h)], faixa, 14, tampas=(True, True))
    cx(p, -0.065, 0.62, 0.06, 0.065, 0.92, 0.115, 'SteelGrayLight', 0.01)
    rebites(p, [(x, y, 0.115) for x in (-0.05, 0.05) for y in (0.64, 0.9)], 'z', 0.008, 'SteelGrayDark')
    cx(p, -0.12, 4.75, 0.05, 0.12, 5.1, 0.2, cor, 0.02)
    cx(p, -0.125, 5.03, 0.045, 0.125, 5.06, 0.21, 'SteelGrayDark', 0)
    tor(p, [(0.085, 6.06), (0.09, 6.1), (0.05, 6.17), (0.015, 6.19), (0.012, 6.3)], cor, 12)
    cx(p, -0.78, 5.84, -0.045, 0.78, 5.93, 0.045, cor, 0.014)
    for s in (-1, 1):
        cx(p, s * 0.785, 5.835, -0.05, s * 0.8, 5.935, 0.05, 'SteelGrayDark', 0)
        ripa(p, (s * 0.06, 5.45, 0), (s * 0.5, 5.86, 0), 0.035, 0.05, cor, 0.008)
        tor(p, [(0.03, 5.92), (0.03, 5.97), (0.015, 5.99)], 'SteelGrayLight', 8, (s * 0.52, 0, 0), em='d')
        with p.frame(s * 0.52, 5.72, 0.12, 0, 34):
            tubo(p, [(0, 0.13, -0.12), (0, 0.13, 0.0)], 0.022, 'SteelGrayDark', 8)
            tubo(p, [(-0.27, 0.0, 0.03), (-0.27, 0.16, 0.0), (0.27, 0.16, 0.0), (0.27, 0.0, 0.03)], 0.016, 'SteelGrayDark', 8, 0.05)
            for t in (-1, 1): tor(p, [(0.036, 0), (0.036, t * 0.02), (0.02, t * 0.026)], 'SteelGrayLight', 8, (t * 0.262, 0, 0.03), 'x')
            niveis = [(0.3, 0.2, -0.14), (0.4, 0.28, -0.05), (0.5, 0.36, 0.14), (0.52, 0.38, 0.16), (0.52, 0.38, 0.2), (0.46, 0.32, 0.2), (0.42, 0.28, 0.13)]
            p.aneis([[(u, v, z) for u, v in quinas(w, h, 0.05, 2)] for w, h, z in niveis], cor, (True, False))
            p.aneis([[(u, v, z) for u, v in quinas(w, h, 0.05, 2)] for w, h, z in ((0.45, 0.31, 0.128), (0.43, 0.29, 0.165))], 'Flash', em='g')
            for x in (-0.11, 0, 0.11): cx(p, x - 0.006, -0.16, 0.166, x + 0.006, 0.16, 0.18, 'SteelGrayDark', 0, 'd')
            for q in range(5): cx(p, -0.13 + q * 0.06, -0.11, -0.19, -0.115 + q * 0.06, 0.11, -0.12, 'SteelGrayDark', 0, 'd')
            pele(p, [[(x, 0.19, 0.18) for x in (-0.25, 0, 0.25)], [(x, 0.2, 0.32) for x in (-0.27, 0, 0.27)]], cor, 0.01)
        tubo(p, [(s * 0.52, 5.72, -0.06), (s * 0.5, 5.8, -0.1), (s * 0.3, 5.8, -0.07), (s * 0.05, 5.7, -0.075), (0, 5.4, -0.08)], 0.011, 'ClothBlack', 5, 0.08, em='d')


@cid('bl_rede_tenis', 9.24, 0.34, 1.20, 'rede de tênis de quadra: estica em x, postes com catraca e fita central', fora=True, centra='', solido=[(-4.6, 0, -0.05, 4.6, 1.05, 0.05)])
def redeTenis(p, rng, i):
    alto = lambda x: 0.93 + 0.14 * (abs(x) / 4.45) ** 1.6
    baixo = lambda x: 0.035
    for s in (-1, 1):
        x = s * 4.5
        tor(p, [(0.1, 0), (0.1, 0.018), (0.058, 0.024)], 'SteelGrayDark', 14, (x, 0, 0))
        rebites(p, [(x + math.cos(a) * 0.08, 0.018, math.sin(a) * 0.08) for a in (0.8, 2.4, 3.9, 5.5)], 'y', 0.012)
        tor(p, [(0.05, 0.01), (0.05, 1.1), (0.062, 1.105), (0.062, 1.14), (0.045, 1.17), (0.012, 1.18)], 'TrinitMid', 16, (x, 0, 0))
        tor(p, [(0.052, 0.3), (0.052, 0.36)], 'White', 16, (x, 0, 0))
        for y in (0.12, 0.5, 0.88): tubo(p, [(x - s * 0.045, y, 0), (x - s * 0.075, y, 0)], 0.008, 'SteelGrayLight', 6, em='d')
    cx(p, 4.45, 0.72, 0.03, 4.55, 0.9, 0.11, 'SteelGrayDark', 0.012)
    tor(p, [(0.03, 0.10), (0.03, 0.15)], 'SteelGrayLight', 10, (4.5, 0.8, 0), 'z')
    tubo(p, [(4.5, 0.8, 0.14), (4.5, 0.66, 0.145), (4.5, 0.66, 0.17)], 0.01, 'SteelGrayLight', 6, 0.02)
    tubo(p, [(4.5, 0.83, 0.06), (4.5, 1.12, 0.05), (4.47, 1.12, 0.0), (4.4, 1.06, 0)], 0.007, 'SteelGrayLight', 5, 0.04, em='d')
    fita(p, -4.44, 4.44, lambda x: alto(x) + 0.005, 0.075, 'EyeWhite')
    fita(p, -4.44, 4.44, lambda x: 0.05, 0.03, 'EyeWhite', 0.016, 8)
    for s in (-1, 1):
        cx(p, s * 4.41, 0.03, -0.01, s * 4.445, 1.04, 0.01, 'EyeWhite', 0)
        tubo(p, [(s * 4.42, 1.05, 0), (s * 4.5, 1.12, 0)], 0.007, 'SteelGrayLight', 5)
    redeTeia(p, -4.42, 4.42, alto, baixo, 0.15, 8)
    cx(p, -0.026, 0, -0.016, 0.026, 0.94, 0.016, 'EyeWhite', 0.0)
    cx(p, -0.05, 0, -0.05, 0.05, 0.02, 0.05, 'SteelGrayDark', 0.006)
    cx(p, -0.03, 0.1, 0.014, 0.03, 0.15, 0.024, 'SteelGrayLight', 0)


@cid('bl_rede_volei', 9.78, 0.98, 2.62, 'rede de vôlei de praia com postes acolchoados, estais e bola; estica em x', fora=True, centra='', solido=[(-4.12, 0, -0.1, -3.88, 2.55, 0.1), (3.88, 0, -0.1, 4.12, 2.55, 0.1)], variantes=2)
def redeVolei(p, rng, i):
    cor, faixa = (('ClothYellow', 'ClothBlue'), ('ClothPink', turquesa))[i]
    alto = lambda x: 2.43 - 0.05 * (1 - (x / 3.9) ** 2)
    baixo = lambda x: 1.45 - 0.03 * (1 - (x / 3.9) ** 2)
    for s in (-1, 1):
        x = s * 4.0
        tor(p, [(0.17, 0), (0.12, 0.03), (0.07, 0.05)], 'Sand', 12, (x, 0, 0))
        tor(p, [(0.05, 0), (0.05, 2.54), (0.06, 2.55), (0.06, 2.59), (0.02, 2.62)], 'WoodLight', 14, (x, 0, 0))
        for q in range(3): tor(p, [(0.088, 0.3 + q * 0.44), (0.098, 0.33 + q * 0.44), (0.098, 0.7 + q * 0.44), (0.088, 0.735 + q * 0.44)], (cor, 'White', cor)[q], 14, (x, 0, 0))
        for y in (1.44, 2.44):
            tor(p, [(0.058, y - 0.03), (0.058, y + 0.03)], 'SteelGrayDark', 12, (x, 0, 0))
            tubo(p, [(x - s * 0.05, y, 0), (s * 3.9, alto(3.9) - 0.02 if y > 2 else baixo(3.9), 0)], 0.007, 'Rope', 5)
        for z in (-1, 1):
            tubo(p, [(x, 2.5, 0), (s * 4.82, 0.06, z * 0.44)], 0.006, 'Rope', 5)
            ripa(p, (s * 4.84, 0.0, z * 0.45), (s * 4.79, 0.17, z * 0.43), 0.035, 0.03, 'WoodDark', 0.006)
            macio(p, s * 4.58 - 0.02, 0.75, z * 0.315 - 0.02, s * 4.58 + 0.02, 0.85, z * 0.315 + 0.02, 'WoodLight', 0.008, 0.004, 1, 1, em='d')
        cx(p, s * 3.86, 1.42, -0.012, s * 3.9, 2.42, 0.012, faixa, 0)
        tubo(p, [(s * 3.7, 1.42, 0), (s * 3.7, 2.62, 0)], 0.009, 'EyeWhite', 6)
        for y in (2.46, 2.55): tor(p, [(0.0105, y), (0.0105, y + 0.05)], 'ClothRed', 6, (s * 3.7, 0, 0), em='d')
    fita(p, -3.9, 3.9, alto, 0.075, cor)
    fita(p, -3.9, 3.9, lambda x: baixo(x) + 0.05, 0.05, cor, 0.018)
    redeTeia(p, -3.88, 3.88, lambda x: alto(x) - 0.04, baixo, 0.17, 7, 'EyeWhite', 0.005)
    bolaListrada(p, 1.4, 0.11, 0.36, 0.11, ('EyeWhite', cor, 'EyeWhite', faixa))


@cid('bl_balizador', 0.26, 0.26, 0.82, 'balizador de jardim aceso, para beira de caminho', fora=True, variantes=3, solido=[(-0.08, 0, -0.08, 0.08, 0.8, 0.08)], centra='')
def balizador(p, rng, i):
    cor, aba = ((turquesa, 'White'), (rosa, 'White'), ('White', turquesa))[i]
    tor(p, [(0.13, 0), (0.13, 0.03), (0.085, 0.045)], 'Concrete', 12)
    tor(p, [(0.07, 0.04), (0.065, 0.1), (0.065, 0.5), (0.085, 0.52)], cor, 12)
    tor(p, [(0.0685, 0.4), (0.0685, 0.44)], aba, 12, tampas=(True, True), em='d')
    tor(p, [(0.05, 0.51), (0.05, 0.73)], 'HotSpark', 10, em='g')
    for y in (0.565, 0.635): tor(p, [(0.048, y + 0.016), (0.1, y), (0.1, y + 0.01), (0.048, y + 0.03)], aba, 12, tampas=(False, False))
    tor(p, [(0.05, 0.705), (0.115, 0.7), (0.12, 0.715), (0.1, 0.765), (0.055, 0.8), (0.004, 0.82)], cor, 12)


grupos = {'bl_entrada': ['bl_portico', 'bl_mureta', 'bl_guarita', 'bl_balizador', 'bl_poste_quadra', 'bl_rede_tenis', 'bl_rede_volei'], 'bl_praia': ['bl_coqueiro', 'bl_ombrelone', 'bl_mesa_praia', 'bl_quiosque', 'bl_salva_vidas', 'bl_pranchas', 'bl_ducha', 'bl_flamingo', 'bl_lancha', 'bl_pedalinho'], 'bl_lazer': ['bl_moinho', 'bl_baleia', 'bl_castelinho', 'bl_cadeira_juiz', 'bl_jacuzzi', 'bl_trampolim', 'bl_guarita', 'bl_carrinho_golfe'], 'bl_boate': ['bl_globo', 'bl_dj', 'bl_sofa_curvo', 'bl_mesa_boate', 'bl_flipper', 'bl_caca_niquel', 'bl_roleta', 'bl_cama_redonda']}

if __name__ == '__main__': trabalha(__file__, grupos)
