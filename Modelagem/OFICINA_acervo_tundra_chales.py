from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_casa import *
import OFICINA_acervo_forma as fm

chamas.update({'lareira_ferro': (0, 0.52, 0.02), 'lareira_canto_pedra': (0, 0.42, 0.1)})
macioFino = macio


def macio(p, x0, y0, z0, x1, y1, z1, cor, r=0.03, ch=None, n=None, seg=1, **op):
    pequeno = min(abs(x1 - x0), abs(y1 - y0), abs(z1 - z0)) < 0.05
    return macioFino(p, x0, y0, z0, x1, y1, z1, cor, r, ch, n or (1 if pequeno else 2), seg, **op)


aurora = ('BorealGreen', 'LumeTeal', 'SlimeLight', 'LumeViolet', 'BorealPink')


def neveCoxim(p, x0, z0, x1, z1, y, h, em='k', r=0.16, seed=1):
    rng = random.Random(seed)
    w, d, cxm, czm = x1 - x0, z1 - z0, (x0 + x1) / 2, (z0 + z1) / 2
    r = min(r, w * 0.45, d * 0.45)
    linhas = []
    for f, t in ((0.0, -0.02), (0.02, 0.35), (0.16, 0.74), (0.42, 0.95), (0.8, 1.0)):
        e = r * f
        linhas.append([(cxm + u * (1 + rng.uniform(-0.015, 0.015)), y + h * t, czm + v * (1 + rng.uniform(-0.015, 0.015))) for u, v in quinas(w - 2 * e, d - 2 * e, max(r - e, 0.01), 2)])
    return p.aneis(linhas, lambda i, q: 'SnowMid' if i == 0 else 'Snow', (True, True), True, em)


def pintaAurora(t, s, n=10):
    rng = random.Random(s * 37 + 5)
    t.faixas(0, 1, ('BossReserved02', 'DeepBlue', 'VeilDeep', 'DeepBlack'))
    for _ in range(9 if n > 6 else 3): t.bola(rng.uniform(0.04, 0.96), rng.uniform(0.62, 0.97), 0.005, 'EyeWhite', 5, sobe=False)
    t.sobe()
    for q in range(3 if n > 6 else 2):
        base, cor = 0.42 + 0.13 * q, aurora[(s + q * 2) % 5]
        onda = [(k / n, base + 0.09 * math.sin(k / n * 8 + s * 1.7 + q) + 0.02 * k / n) for k in range(n + 1)]
        alto = [0.16 + 0.1 * math.sin(k * 1.9 + s + q * 2) for k in range(n + 1)]
        for k in range(n): t.pol([onda[k], onda[k + 1], (onda[k + 1][0] + 0.02, onda[k + 1][1] + alto[k + 1]), (onda[k][0] + 0.02, onda[k][1] + alto[k])], cor, False)
        t.sobe()
    serra = [(k / 8, 0.24 + 0.1 * ((k * (s + 3)) % 4) / 3) for k in range(9)]
    t.onda(0, serra, 'PineDark')
    t.onda(0, [(k / 8, 0.1 + 0.05 * math.sin(k + s)) for k in range(9)], 'WinterShade')
    if s % 2 == 0:
        t.ret(0.62, 0.1, 0.74, 0.2, 'WoodDark')
        t.pol([(0.59, 0.19), (0.77, 0.19), (0.68, 0.29)], 'EyeWhite')
        t.ret(0.66, 0.12, 0.7, 0.17, 'HotSpark')
    else:
        for u, h in ((0.12, 0.3), (0.19, 0.4), (0.84, 0.36), (0.91, 0.27)):
            for k in range(3): t.pol([(u - 0.04 + k * 0.01, 0.1 + h * k * 0.28), (u + 0.04 - k * 0.01, 0.1 + h * k * 0.28), (u, 0.1 + h * (k * 0.28 + 0.44))], 'DeepBlack', False)
        t.sobe()


def moldura(p, x0, y0, x1, y1, z0, z1, larg, cor):
    for a, b, c, d in ((x0 - larg, y0 - larg, x1 + larg, y0), (x0 - larg, y1, x1 + larg, y1 + larg), (x0 - larg, y0, x0, y1), (x1, y0, x1 + larg, y1)): cx(p, a, b, z0, c, d, z1, cor, 0.006)


@fino('tc_camera', 0.78, 0.7, 1.5, 'câmera grande em tripé de madeira; lente para +z', variantes=2)
def tcCamera(p, rng, i):
    for q in range(3):
        a = math.radians(90 + 120 * q)
        u, v = math.cos(a), math.sin(a)
        pe, meio, topo = (u * 0.42, 0.0, v * 0.42), (u * 0.22, 0.58, v * 0.22), (u * 0.045, 1.13, v * 0.045)
        for s in (-1, 1): ripa(p, (meio[0] - v * s * 0.03, 0.52, meio[2] + u * s * 0.03), (topo[0] - v * s * 0.03, topo[1], topo[2] + u * s * 0.03), 0.02, 0.028, 'WoodLight', 0.004)
        ripa(p, (pe[0], 0.03, pe[2]), (u * 0.17, 0.72, v * 0.17), 0.03, 0.03, 'LogLight', 0.005)
        tubo(p, [(u * 0.215, 0.59, v * 0.215), (0, 0.66, 0)], 0.008, 'Brass', 6, em='d')
        tor(p, [(0.004, 0), (0.017, 0.03), (0.02, 0.06)], 'SteelGrayDark', 8, (pe[0], 0, pe[2]))
        macio(p, u * 0.2 - 0.035, 0.52, v * 0.2 - 0.035, u * 0.2 + 0.035, 0.6, v * 0.2 + 0.035, 'Brass', 0.012)
    tor(p, [(0.02, 0.6), (0.022, 0.64), (0.022, 1.12), (0.085, 1.13), (0.09, 1.16), (0.05, 1.18), (0.05, 1.215)], 'BrassDark', 14)
    cor = ('Leather', 'CharStrap')[i]
    macio(p, -0.13, 1.215, -0.1, 0.13, 1.43, 0.02, cor, 0.018)
    for y0, y1 in ((1.213, 1.228), (1.417, 1.432)): macio(p, -0.133, y0, -0.103, 0.133, y1, 0.023, 'Brass', 0.018, 0.003)
    fole = [[(u * k, 1.325 + v * k, 0.015 + 0.018 * q) for u, v in quinas(0.19, 0.17, 0.02, 1)] for q, k in enumerate((1.0, 0.86, 0.96, 0.8, 0.9, 0.75, 0.84, 0.7))]
    p.aneis(fole, 'CharStrap', liso=False)
    macio(p, -0.085, 1.24, 0.135, 0.085, 1.41, 0.16, 'WoodLight', 0.012)
    tor(p, [(0.055, 0.155), (0.06, 0.17), (0.06, 0.24), (0.07, 0.25), (0.07, 0.275), (0.056, 0.275), (0.05, 0.25), (0.004, 0.245)], lambda a, q: 'VisorGlass' if a > 5 else 'Brass' if a in (0, 3, 4) else 'CharStrap', 20, (0, 1.325, 0), 'z')
    ripa(p, (0, 1.216, 0.01), (0, 1.216, 0.17), 0.05, 0.014, 'Brass', 0.003)
    macio(p, -0.05, 1.43, -0.07, 0.05, 1.475, -0.01, 'SteelGrayDark', 0.01)
    for s in (-1, 1): tor(p, [(0.018, 0), (0.02, 0.006), (0.02, 0.02), (0.014, 0.024)], 'Brass', 12, (s * 0.09, 1.432, -0.045), em='d')
    fm.tubo(p, [(-0.132, 1.4, -0.04), (-0.19, 1.25, -0.06), (-0.16, 1.05, -0.05), (-0.06, 1.0, -0.06), (-0.03, 1.13, -0.03)], 0.007, 'HullRed', 6, em='d')


@fino('tc_varal_fotos', 2.3, 0.07, 0.48, 'fotos de aurora secando no barbante; base a 1,3 m', onde='parede', solido=None)
def tcVaral(p, rng, i):
    fio = lambda x: 0.56 - 0.09 * (1 - (x / 1.12) ** 2)
    tubo(p, [(-1.12 + 0.28 * q, fio(-1.12 + 0.28 * q), 0.045) for q in range(9)], 0.005, 'Bone', 6)
    for s in (-1, 1): tor(p, [(0.02, 0), (0.02, 0.012), (0.008, 0.02), (0.008, 0.06), (0.014, 0.064)], 'Brass', 10, (s * 1.12, 0.56, 0), 'z')
    for q in range(6):
        x, w, h = -0.92 + q * 0.37, (0.28, 0.24, 0.3)[q % 3], (0.3, 0.36, 0.24)[q % 3]
        y = fio(x) + 0.01
        with p.frame(x, y, 0.045, 0, 0, (3, -4, 2, -2, 5, -3)[q]):
            cx(p, -w / 2, -h, -0.004, w / 2, 0, 0.004, 'EyeWhite', 0.001)
            pintaAurora(Pintura(p, -w / 2 + 0.014, -h + 0.03, w / 2 - 0.014, -0.014, 0.0085), q, 5)
            for s in (-1, 1): macio(p, s * w * 0.3 - 0.008, -0.035, -0.012, s * w * 0.3 + 0.008, 0.03, 0.018, 'WoodLight', 0.003, em='d')


@fino('tc_quadro_aurora', 1.54, 0.05, 1.04, 'ampliação emoldurada da aurora; base a 1,1 m', onde='parede', solido=None, variantes=4)
def tcQuadro(p, rng, i):
    cx(p, -0.72, 0.05, 0, 0.72, 0.99, 0.02, 'EyeWhite', 0)
    moldura(p, -0.72, 0.05, 0.72, 0.99, 0, 0.045, 0.045, ('WoodDark', 'Bone', 'BarkDark', 'LogLight')[i])
    pintaAurora(Pintura(p, -0.63, 0.14, 0.63, 0.9, 0.026), i * 3 + 1)


@fino('tc_revelacao', 2.0, 0.72, 1.62, 'bancada de revelação: ampliador, bandejas e luz vermelha', luz=(0.75, 1.5, 0.1), brilho=('LightBladeRed', 5, 1.4), frente=0.7)
def tcRevelacao(p, rng, i):
    macio(p, -1.0, 0.84, -0.35, 1.0, 0.89, 0.35, 'WoodLight', 0.012)
    for x in (-0.94, 0.94):
        for z in (-0.29, 0.29): macio(p, x - 0.03, 0, z - 0.03, x + 0.03, 0.845, z + 0.03, 'WoodDark', 0.008)
    macio(p, -0.96, 0.2, -0.31, 0.96, 0.235, 0.31, 'WoodDark', 0.01)
    for z in (-0.3, 0.3): cx(p, -0.92, 0.76, z - 0.012, 0.92, 0.845, z + 0.012, 'WoodDark', 0.004)
    for q, cor in enumerate(('HullRed', 'EyeWhite', 'BossReserved02')):
        x = -0.72 + q * 0.42
        p.aneis([[(x + u * k, y, 0.02 + v * k) for u, v in quinas(0.38, 0.5, 0.03, 2)] for k, y in ((0.86, 0.89), (0.9, 0.9), (1.0, 0.965), (0.97, 0.965), (0.88, 0.905))], cor, (True, True), True)
        p.aneis([[(x + u, y, 0.02 + v) for u, v in quinas(0.35, 0.465, 0.025, 2)] for y in (0.915, 0.935)], ('LumeTeal', 'WaterShallow', 'GlacierIce')[q], (True, True), False)
        with p.frame(x + 0.01, 0.937, 0.03, 12 - q * 14, -90):
            cx(p, -0.11, -0.14, 0, 0.11, 0.14, 0.004, 'EyeWhite', 0)
            pintaAurora(Pintura(p, -0.1, -0.13, 0.1, 0.13, 0.009), q + 2, 5)
        ripa(p, (x + 0.11, 0.955, 0.24), (x + 0.03, 1.0, 0.08), 0.012, 0.012, 'WoodLight', 0.002, 'd')
    macio(p, 0.5, 0.89, -0.29, 0.95, 0.92, 0.2, 'EyeWhite', 0.015)
    macio(p, 0.7, 0.92, -0.29, 0.76, 1.6, -0.24, 'SteelGrayDark', 0.006)
    macio(p, 0.66, 1.3, -0.26, 0.8, 1.38, -0.05, 'SteelGrayDark', 0.012)
    tor(p, [(0.03, 1.08), (0.055, 1.1), (0.055, 1.14), (0.1, 1.2), (0.11, 1.28), (0.11, 1.4), (0.075, 1.5), (0.035, 1.53)], lambda a, q: 'CharStrap' if a < 3 else 'EyeWhite', 18, (0.73, 0, 0.02))
    tubo(p, [(0.73, 1.53, 0.02), (0.72, 1.6, -0.08), (0.73, 1.58, -0.24)], 0.008, 'CharStrap', 6, 0.04)
    tor(p, [(0.03, 0), (0.035, 0.02), (0.012, 0.03)], 'HullRed', 12, (0.8, 1.34, -0.12), 'x')
    macio(p, -0.04 + 0.42, 0.89, -0.31, 0.46, 1.2, -0.24, 'SteelGrayDark', 0.01)
    p.g.box((0.42, 1.13, -0.235), (0.06, 0.09, 0.016), 'LightBladeRed')
    for q in range(5): tor(p, [(0.045, 0.235), (0.048, 0.25), (0.048, 0.4), (0.02, 0.43), (0.02, 0.46), (0.026, 0.462), (0.026, 0.49), (0.005, 0.492)], ('Leather', 'BarkDark', 'EyeWhite', 'Leather', 'SlimeDark')[q], 12, (-0.75 + q * 0.14, 0, -0.05 + 0.08 * (q % 2)))
    macio(p, 0.2, 0.235, -0.22, 0.78, 0.45, 0.2, 'HullRed', 0.012)
    cx(p, 0.32, 0.29, 0.2, 0.66, 0.4, 0.206, 'EyeWhite', 0.001)
    p.texto('FILME', (0.49, 0.345, 0.209), 0.06, 'CharStrap')


@fino('lareira_ferro', 0.86, 0.74, 1.1, 'fogareiro de ferro com fogo à vista e chaleira; cano: `cano_estufa`', frente=0.7, luz=(0, 0.52, 0.02))
def lareiraFerro(p, rng, i):
    ferro, luzente = 'CharStrap', 'SteelGrayDark'
    for x in (-0.29, 0.29):
        for z in (-0.22, 0.2): fm.tubo(p, [(x * 0.92, 0.24, z * 0.9), (x * 1.08, 0.14, z * 1.1), (x * 0.98, 0.05, z * 1.02), (x * 1.12, 0.0, z * 1.18)], [0.04, 0.034, 0.024, 0.03], ferro, 8)
    macio(p, -0.36, 0.2, -0.3, 0.36, 0.27, 0.32, ferro, 0.05, 0.02)
    macio(p, -0.36, 0.27, -0.3, 0.36, 0.86, -0.25, ferro, 0.02, 0.004)
    for s in (-1, 1): macio(p, s * 0.36, 0.27, -0.26, s * 0.31, 0.86, 0.29, ferro, 0.02, 0.004)
    cx(p, -0.312, 0.27, 0.23, 0.312, 0.35, 0.29, ferro, 0.006)
    cx(p, -0.312, 0.76, 0.23, 0.312, 0.86, 0.29, ferro, 0.006)
    macio(p, -0.4, 0.86, -0.34, 0.4, 0.91, 0.36, luzente, 0.06, 0.018)
    for s in (-1, 1): fm.tubo(p, [(s * 0.3, 0.35, 0.292), (s * 0.3, 0.68, 0.292), (s * 0.16, 0.752, 0.292), (0, 0.765, 0.292)], 0.012, 'Brass', 6, em='d')
    for a, b, y, r in ((-0.22, 0.2, 0.33, 0.055), (-0.18, 0.24, 0.41, 0.05)): fm.tubo(p, [(a, y, -0.05), (b, y + 0.02, 0.08)], r, 'BarkDark', 9)
    fm.tubo(p, [(-0.2, 0.34, 0.12), (0.18, 0.36, -0.1)], 0.05, 'BarkLight', 9)
    for q in range(9): p.g.blob((rng.uniform(-0.24, 0.24), 0.285, rng.uniform(-0.18, 0.18)), rng.uniform(0.025, 0.045), ('HotSpark', 'Ember')[q % 2], 0)
    tor(p, [(0.1, 0.9), (0.1, 0.94), (0.085, 0.95), (0.085, 1.0)], ferro, 16, (0, 0, -0.17))
    tor(p, [(0.09, 0.91), (0.115, 0.925), (0.115, 0.97), (0.07, 1.02), (0.04, 1.03), (0.014, 1.035), (0.016, 1.055), (0.006, 1.062)], 'HullRed', 18, (0.2, 0, 0.14))
    fm.tubo(p, [(0.3, 0.95, 0.17), (0.345, 0.97, 0.185), (0.37, 1.015, 0.195)], [0.02, 0.015, 0.011], 'HullRed', 8)
    aro(p, (0.2, 0.985, 0.14), 0.075, 0.007, 'WoodLight', 'z', 10, 6, 'd', 15, 165)


@fino('lareira_canto_pedra', 1.78, 0.9, 1.62, 'lareira baixa de seixo com viga torta e panela; costas em -z', frente=0.7, luz=(0, 0.42, 0.1))
def lareiraCanto(p, rng, i):
    seixos = ('CavernRockLight', 'StoneBlock', 'RockLight', 'SlateRock', 'StoneDust')

    def seixo(x, y, z, a, b, c, k): p.k.blob((x, y, z), (a, b, c), seixos[k % 5], 1, 0.12, k)
    macio(p, -0.85, 0, -0.45, 0.85, 0.2, 0.45, 'CastleStoneDark', 0.08)
    macio(p, -0.8, 0.2, -0.45, 0.8, 1.3, -0.3, 'Soot', 0.02)
    for s in (-1, 1): macio(p, s * 0.8, 0.2, -0.32, s * 0.45, 1.12, 0.2, 'CastleStoneDark', 0.04)
    k = 0
    for s in (-1, 1):
        for y in range(5):
            for w in range(2):
                k += 1
                seixo(s * (0.54 + 0.17 * w), 0.3 + y * 0.18, 0.2, 0.105, 0.1, 0.05, k + y)
            seixo(s * 0.8, 0.3 + y * 0.18, -0.05, 0.05, 0.1, 0.14, k + 2)
    fm.tubo(p, [(-0.86, 1.14, 0.1), (-0.3, 1.2, 0.12), (0.3, 1.17, 0.1), (0.86, 1.22, 0.11)], [0.12, 0.13, 0.12, 0.13], 'BarkDark', 10)
    p.aneis([[(u, y, -0.12 + v) for u, v in quinas(w, d, 0.05, 1)] for y, w, d in ((1.22, 1.62, 0.64), (1.4, 1.34, 0.56), (1.62, 1.1, 0.5))], 'CastleStoneDark', liso=False)
    for q in range(5): fm.tubo(p, [(-0.3 + q * 0.13, 0.27 + 0.05 * (q % 2), -0.16), (-0.24 + q * 0.12, 0.3, 0.12)], 0.045, ('BarkDark', 'BarkLight')[q % 2], 8)
    for q in range(10): p.g.blob((rng.uniform(-0.32, 0.32), 0.225, rng.uniform(-0.15, 0.18)), rng.uniform(0.025, 0.045), ('HotSpark', 'Ember')[q % 2], 0)
    tubo(p, [(0.24, 1.1, 0.02), (0.24, 0.88, 0.02)], 0.01, 'SteelGrayDark', 6)
    tor(p, [(0.05, 0.62), (0.12, 0.64), (0.155, 0.72), (0.14, 0.8), (0.15, 0.815), (0.13, 0.815), (0.12, 0.78), (0.01, 0.775)], lambda a, q: 'RotFlesh' if a > 5 else 'CharStrap', 16, (0.24, 0, 0.02))
    aro(p, (0.24, 0.8, 0.02), 0.135, 0.008, 'SteelGrayDark', 'z', 10, 6, 'k', 0, 180, 0.6)


@fino('tc_radioamador', 2.2, 0.82, 1.54, 'bancada de radioamador ligada: receptores, microfone, chave de código e caderno; operador em +z', luz=(0, 1.15, 0.35), brilho=('TorchGlow', 4.5, 1.1), frente=0.8)
def tcRadioamador(p, rng, i):
    macio(p, -1.1, 0.72, -0.4, 1.1, 0.77, 0.4, 'WoodLight', 0.012)
    for s in (-1, 1):
        macio(p, s * 1.05, 0, -0.36, s * 0.62, 0.72, 0.34, 'SteelGrayDark', 0.01)
        for q in range(3):
            macio(p, s * 1.03, 0.05 + q * 0.225, 0.34, s * 0.64, 0.25 + q * 0.225, 0.362, 'SteelGrayLight', 0.006)
            macio(p, s * 0.835 - 0.06, 0.16 + q * 0.225, 0.362, s * 0.835 + 0.06, 0.18 + q * 0.225, 0.385, 'Brass', 0.004, em='d')

    def caixa(x0, x1, y0, h, d, cor, tipo):
        macio(p, x0, y0 + 0.015, -0.34, x1, y0 + h, -0.34 + d, cor, 0.014)
        z, m, w = -0.34 + d, (x0 + x1) / 2, x1 - x0
        cx(p, x0 + 0.02, y0 + 0.035, z, x1 - 0.02, y0 + h - 0.02, z + 0.006, 'CharStrap' if tipo != 2 else 'Bone', 0.002)
        if tipo == 0:
            p.g.box((m - w * 0.12, y0 + h * 0.66, z + 0.009), (w * 0.56, h * 0.26, 0.008), 'TorchGlow')
            for k in range(9): cx(p, m - w * 0.38 + k * w * 0.065, y0 + h * 0.6, z + 0.013, m - w * 0.38 + k * w * 0.065 + 0.004, y0 + h * (0.72 if k % 2 else 0.78), z + 0.0145, 'CharStrap', 0, 'd')
            tor(p, [(0.045, 0.004), (0.045, 0.02), (0.036, 0.036), (0.008, 0.037)], 'SteelGrayLight', 16, (m + w * 0.33, y0 + h * 0.6, z), 'z')
            for k in range(5): tor(p, [(0.016, 0.004), (0.014, 0.024)], 'Bone', 8, (m - w * 0.36 + k * w * 0.13, y0 + h * 0.26, z), 'z', (False, True), 'd')
        elif tipo == 1:
            for k in range(2):
                p.g.tube((m + (k - 0.5) * w * 0.42, y0 + h * 0.62, z + 0.005), (m + (k - 0.5) * w * 0.42, y0 + h * 0.62, z + 0.012), 0.05, None, 16, 'LumeTeal')
                aro(p, (m + (k - 0.5) * w * 0.42, y0 + h * 0.62, z + 0.012), 0.052, 0.006, 'SteelGrayLight', 'z', 16, 6, 'd')
                ripa(p, (m + (k - 0.5) * w * 0.42, y0 + h * 0.58, z + 0.016), (m + (k - 0.5) * w * 0.42 + 0.02, y0 + h * 0.72, z + 0.016), 0.004, 0.003, 'HullRed', 0, 'd')
            for k in range(4): macio(p, x0 + 0.05 + k * w * 0.21, y0 + 0.05, z + 0.004, x0 + 0.075 + k * w * 0.21, y0 + 0.09, z + 0.02, ('HullRed', 'EyeWhite')[k % 2], 0.003, em='d')
        else:
            for k in range(9): cx(p, x0 + 0.05, y0 + 0.055 + k * (h - 0.1) / 9, z + 0.006, x1 - 0.05, y0 + 0.055 + (k + 0.45) * (h - 0.1) / 9, z + 0.012, 'SteelGrayDark', 0, 'd')
    caixa(-0.62, 0.02, 0.77, 0.3, 0.38, 'SteelGrayDark', 0)
    caixa(0.06, 0.6, 0.77, 0.27, 0.36, 'JumpOrange', 1)
    caixa(-0.58, -0.04, 1.07, 0.24, 0.32, 'JumpOrange', 1)
    caixa(0.1, 0.56, 1.04, 0.28, 0.3, 'SteelGrayLight', 0)
    caixa(-1.02, -0.7, 0.77, 0.42, 0.26, 'WoodDark', 2)
    caixa(-0.5, -0.14, 1.31, 0.2, 0.26, 'EyeWhite', 0)
    tor(p, [(0.075, 0.77), (0.075, 0.79), (0.02, 0.805), (0.014, 0.9)], 'SteelGrayDark', 14, (-0.2, 0, 0.24))
    fm.tubo(p, [(-0.2, 0.89, 0.24), (-0.2, 0.98, 0.23), (-0.2, 1.02, 0.27)], 0.011, 'SteelGrayLight', 8)
    tor(p, [(0.02, 0.265), (0.034, 0.275), (0.036, 0.31), (0.028, 0.325), (0.006, 0.33)], 'SteelGrayLight', 12, (-0.2, 1.03, 0), 'z')
    macio(p, 0.18, 0.77, 0.12, 0.34, 0.785, 0.3, 'WoodDark', 0.008)
    ripa(p, (0.26, 0.815, 0.15), (0.26, 0.82, 0.29), 0.02, 0.008, 'Brass', 0.002)
    tor(p, [(0.012, 0.785), (0.012, 0.815)], 'Brass', 8, (0.26, 0, 0.2))
    tor(p, [(0.02, 0.822), (0.022, 0.83), (0.014, 0.838)], 'CharStrap', 10, (0.26, 0, 0.285))
    with p.frame(0.66, 0.771, 0.2, -12):
        for s in (-1, 1): macio(p, 0.004 * s, 0, -0.13, s * 0.19, 0.016, 0.13, 'EyeWhite', 0.004)
        for s in (-1, 1):
            for k in range(6): cx(p, s * 0.1 - 0.07, 0.0163, -0.1 + k * 0.036, s * 0.1 + 0.07 - 0.02 * (k % 3), 0.0185, -0.094 + k * 0.036, 'BossReserved02', 0, 'd')
    fm.tubo(p, [(0.94, 1.02, -0.1), (0.94, 1.11, -0.06), (0.94, 1.13, 0.03), (0.94, 1.1, 0.12), (0.94, 1.02, 0.15)], 0.011, 'CharStrap', 8)
    for z in (-0.1, 0.15): tor(p, [(0.03, -0.03), (0.05, -0.02), (0.05, 0.015), (0.03, 0.03)], 'Leather', 14, (0.94, 1.0, z), 'z')
    tor(p, [(0.08, 0.77), (0.08, 0.785), (0.013, 0.8), (0.013, 1.12)], 'Brass', 12, (0.94, 0, 0.02))
    for x0, y0, x1, y1 in ((-0.86, 1.2, -0.5, 1.4), (0.3, 1.32, 0.8, 0.79), (0.58, 0.9, 0.98, 0.78)): fm.tubo(p, [(x0, y0 - 0.02, -0.32), ((x0 + x1) / 2, max(y0, y1) + 0.06, -0.35), (x1, y1, -0.33)], 0.008, 'CharStrap', 6, em='d')


@fino('tc_prateleira_radios', 1.7, 0.46, 2.15, 'estante de aço com rádios velhos, válvulas e rolos de fio', variantes=2)
def tcPrateleira(p, rng, i):
    for x in (-0.82, 0.82):
        for z in (-0.2, 0.2): macio(p, x - 0.02, 0, z - 0.02, x + 0.02, 2.08, z + 0.02, 'SteelGrayDark', 0.004)
    for y in (0.14, 0.62, 1.1, 1.58, 2.04): macio(p, -0.84, y, -0.22, 0.84, y + 0.028, 0.22, 'SteelGrayLight', 0.006)
    for s in (-1, 1): ripa(p, (-0.82 * s, 0.2, -0.2), (0.82 * s, 2.0, -0.2), 0.024, 0.006, 'SteelGrayDark', 0)
    cores = ('JumpOrange', 'WoodDark', 'HullRed', 'Bone', 'SteelGrayDark', 'SlimeDark', 'LogLight', 'BossReserved02')
    for a, y in enumerate((0.168, 0.648, 1.128, 1.608)):
        x = -0.79
        while x < 0.62:
            w, h, d, cor = rng.uniform(0.24, 0.44), rng.uniform(0.18, 0.34), rng.uniform(0.24, 0.34), cores[rng.randrange(8)]
            if x + w > 0.8: break
            tipo = rng.randrange(4)
            if tipo == 3:
                r = 0.13
                for zz in (-0.1, 0.1): tor(p, [(r, 0), (r, 0.015)], 'WoodLight', 16, (x + r, y + r, zz - 0.0075), 'z')
                tor(p, [(r * 0.78, -0.095), (r * 0.8, 0.0), (r * 0.78, 0.095)], ('Brass', 'HullRed')[i], 16, (x + r, y + r, 0), 'z', (False, False))
                x += 2 * r + 0.03
                continue
            z = d / 2 - 0.02
            macio(p, x, y, -d / 2 - 0.02, x + w, y + h, z, cor, 0.02)
            cx(p, x + 0.02, y + h * 0.5, z, x + w - 0.02, y + h - 0.03, z + 0.008, 'EyeWhite' if cor != 'Bone' else 'Leather', 0.002)
            ripa(p, (x + w * 0.4, y + h * 0.54, z + 0.01), (x + w * 0.44, y + h * 0.82, z + 0.01), 0.005, 0.004, 'HullRed', 0, 'd')
            for q in range(3): tor(p, [(0.02, 0), (0.017, 0.02)], 'CharStrap', 10, (x + w * (0.25 + 0.25 * q), y + h * 0.26, z), 'z', (False, True), 'd')
            if tipo == 1: p.g.box((x + w * 0.8, y + h * 0.66, z + 0.01), (0.03, 0.02, 0.008), 'BorealGreen')
            x += w + rng.uniform(0.02, 0.06)
    for q in range(5): tor(p, [(0.022, 2.068), (0.024, 2.075), (0.03, 2.1), (0.026, 2.14), (0.006, 2.155)], lambda a, k: 'CharStrap' if a < 1 else 'GlacierIce', 10, (-0.5 + q * 0.09, -0.02, 0.05))


@fino('tc_parabola', 1.7, 1.24, 2.1, 'prato de escuta no telhado, com contrapeso; aponta para +z', fora=True)
def tcParabola(p, rng, i):
    p.fundo = True
    tor(p, [(0.34, 0), (0.34, 0.06), (0.1, 0.09), (0.075, 0.14), (0.07, 0.95), (0.1, 0.98), (0.1, 1.08), (0.05, 1.1)], 'SteelGrayDark', 14)
    for q in range(4):
        a = math.radians(45 + 90 * q)
        ripa(p, (math.cos(a) * 0.3, 0.07, math.sin(a) * 0.3), (math.cos(a) * 0.06, 0.5, math.sin(a) * 0.06), 0.03, 0.03, 'JumpOrange', 0.004)
    with p.frame(0, 1.2, 0.02, 0, -32):
        perfil = [(0.01, 0.0), (0.22, 0.025), (0.44, 0.1), (0.64, 0.21), (0.8, 0.34), (0.82, 0.34), (0.815, 0.31), (0.65, 0.17), (0.45, 0.06), (0.22, -0.015), (0.1, -0.03)]
        tor(p, [(r, z) for r, z in perfil[::-1]], lambda a, q: 'JumpOrange' if a in (4, 5) else 'EyeWhite', 24, (0, 0, 0), 'z', (True, True))
        tor(p, [(0.1, -0.2), (0.11, -0.02)], 'SteelGrayDark', 12, eixo='z')
        for q in range(3):
            a = math.radians(90 + 120 * q)
            tubo(p, [(math.cos(a) * 0.62, math.sin(a) * 0.62, 0.2), (0, 0, 0.62)], 0.012, 'SteelGrayDark', 6)
        tor(p, [(0.03, 0.55), (0.07, 0.57), (0.07, 0.66), (0.04, 0.7)], 'HullRed', 12, eixo='z')
        for s in (-1, 1): ripa(p, (s * 0.09, 0, -0.06), (s * 0.09, -0.16, -0.5), 0.03, 0.05, 'SteelGrayDark', 0.004)
        macio(p, -0.16, -0.28, -0.6, 0.16, -0.06, -0.44, 'SteelGrayLight', 0.03)
    neveCoxim(p, -0.3, -0.3, 0.3, 0.3, 0.05, 0.05)


@fino('tc_mapa_escuta', 1.86, 0.06, 1.26, 'mapa de escuta com alfinetes, barbante e horas anotadas; base a 0,95 m', onde='parede', solido=None)
def tcMapa(p, rng, i):
    cx(p, -0.88, 0.05, 0, 0.88, 1.21, 0.02, 'Leather', 0)
    moldura(p, -0.88, 0.05, 0.88, 1.21, 0, 0.04, 0.04, 'WoodDark')
    t = Pintura(p, -0.8, 0.12, 0.8, 1.14, 0.026)
    t.ret(0, 0, 1, 1, 'Bone')
    terra = [(0.12, 0.2), (0.3, 0.1), (0.52, 0.16), (0.7, 0.08), (0.88, 0.26), (0.9, 0.52), (0.82, 0.78), (0.6, 0.9), (0.42, 0.82), (0.22, 0.88), (0.1, 0.66), (0.16, 0.44)]
    for k, cor in ((1.0, 'GlacierIce'), (0.92, 'EyeWhite'), (0.6, 'WinterShade'), (0.32, 'GlacierIce')): t.pol([(0.5 + (u - 0.5) * k, 0.5 + (v - 0.5) * k) for u, v in terra], cor)
    for u in (0.25, 0.5, 0.75): t.traco([(u, 0), (u, 1)], 0.004, 'SteelGrayLight', False)
    for v in (0.33, 0.66): t.traco([(0, v), (1, v)], 0.004, 'SteelGrayLight', False)
    t.sobe()
    t.traco([(0.2, 0.3), (0.34, 0.42), (0.5, 0.38), (0.66, 0.5), (0.8, 0.44)], 0.014, 'WaterDeep')
    for u, v, r in ((0.32, 0.64, 0.05), (0.62, 0.72, 0.07), (0.7, 0.3, 0.04)):
        for k, cor in ((1, 'HullRed'), (0.86, 'EyeWhite')): t.bola(u, v, r * k, cor, 16)
    onde = [(-0.29, 0.77), (0.19, 0.855), (0.32, 0.43), (-0.42, 0.42), (0.02, 0.56)]
    for a, b in ((0, 4), (1, 4), (2, 4), (3, 4), (0, 1)): tubo(p, [(*onde[a], 0.05), (*onde[b], 0.05)], 0.004, 'HullRed', 5)
    for q, (x, y) in enumerate(onde):
        tubo(p, [(x, y, 0.024), (x, y, 0.052)], 0.003, 'SteelGrayLight', 5, em='d')
        p.bola((x, y, 0.055), 0.014, ('Gold', 'HullRed')[q % 2], 1)
    for q, (x, y, txt) in enumerate(((-0.55, 0.95, '03:12'), (0.55, 0.96, '03:12'), (0.6, 0.3, '03:12'), (-0.6, 0.28, 'DE NOVO'))):
        with p.frame(x, y, 0.027, 0, 0, (4, -6, 5, -3)[q]):
            cx(p, -0.13, -0.05, 0, 0.13, 0.05, 0.004, 'BlossomYellow', 0)
            p.texto(txt, (0, 0, 0.007), 0.05, 'CharStrap', largura=0.2)


def novelo(p, x, y, z, r, cor, seed):
    rng = random.Random(seed)
    p.k.blob((x, y, z), r * 0.93, cor, 1)
    for q in range(3):
        with p.frame(x, y, z, rng.uniform(0, 180), rng.uniform(-80, 80), rng.uniform(0, 90)): aro(p, (0, rng.uniform(-0.3, 0.3) * r, 0), r * 0.9, r * 0.1, cor, 'y', 12, 4, 'd')


@fino('tc_cesto_la', 0.62, 0.56, 0.5, 'cesto de novelos com agulhas espetadas', variantes=2)
def tcCesto(p, rng, i):
    fm.cesta(p, 0, 0, 0, 0.27, 0.26, lados=14, filas=5)
    cores = (('HullRed', 'EyeWhite', 'SlimeDark', 'BlossomYellow', 'BossReserved02'), ('Leather', 'BorealPink', 'EyeWhite', 'PineMid', 'HullRed'))[i]
    for q, (x, y, z, r) in enumerate(((-0.1, 0.25, 0.07, 0.11), (0.1, 0.25, 0.08, 0.1), (0.0, 0.25, -0.11, 0.115), (0.02, 0.35, 0.03, 0.09))): novelo(p, x, y, z, r, cores[q], q + 3)
    novelo(p, 0.24, 0.075, 0.22, 0.075, cores[4], 9)
    for s in (-1, 1):
        tubo(p, [(0.02, 0.36, 0.03), (0.02 + s * 0.09, 0.49, -0.02)], 0.005, 'WoodLight', 6)
        p.bola((0.02 + s * 0.09, 0.492, -0.02), 0.011, 'HullRed', 1)
    fm.tubo(p, [(0.2, 0.03, 0.27), (0.08, 0.008, 0.28), (-0.05, 0.008, 0.25), (-0.16, 0.008, 0.28)], 0.006, cores[4], 5, em='d')


@fino('tc_cadeira_balanco', 0.7, 1.08, 1.16, 'cadeira de balanço com manta de tricô no encosto', frente=0.7, variantes=2)
def tcBalanco(p, rng, i):
    mad = ('WoodDark', 'LogLight')[i]
    for s in (-1, 1):
        varreFina(p, [(s * 0.27, 0.025 + 0.32 * (z / 0.78) ** 2 * 0.4, z) for z in (-0.54, -0.4, -0.2, 0, 0.2, 0.4, 0.5)], 0.045, 0.05, mad, n=2)
        for z, y1 in ((-0.24, 0.42), (0.24, 0.62)): torneadaFina(p, s * 0.27, z, 0.05, y1, 0.024, mad)
        ripa(p, (s * 0.27, 0.42, -0.23), (s * 0.24, 1.1, -0.42), 0.036, 0.036, mad, 0.008)
        varreFina(p, [(s * 0.27, 0.66, -0.28), (s * 0.285, 0.655, 0.0), (s * 0.29, 0.64, 0.22), (s * 0.29, 0.61, 0.3)], 0.06, 0.028, mad, n=2)
        tubo(p, [(s * 0.27, 0.22, -0.24), (s * 0.27, 0.22, 0.24)], 0.012, mad, 7)
    for z in (-0.24, 0.24): tubo(p, [(-0.27, 0.26, z), (0.27, 0.26, z)], 0.012, mad, 7)
    macio(p, -0.29, 0.39, -0.28, 0.29, 0.425, 0.28, mad, 0.04)
    almofadao(p, cantosFina(0.5, 0.5, 0.06, 3), 0.42, 0.07, ('HullRed', 'PineMid')[i], 'EyeWhite')
    for q in range(5): tubo(p, [(-0.18 + q * 0.09, 0.43, -0.25), (-0.17 + q * 0.085, 1.03, -0.405)], 0.011, mad, 7)
    varreFina(p, [(-0.27, 1.06, -0.41), (0, 1.12, -0.44), (0.27, 1.06, -0.41)], 0.04, 0.1, mad, lado=(0, 0, 1), n=2)
    tons = (('HullRed', 'EyeWhite', 'BossReserved02'), ('BlossomYellow', 'PineMid', 'EyeWhite'))[i]
    linhas = [(0.62, -0.51), (0.85, -0.485), (1.05, -0.485), (1.165, -0.45), (1.155, -0.4), (1.02, -0.355), (0.86, -0.305), (0.72, -0.265)]
    pele(p, [[(-0.2 + 0.4 * k / 6, y, z + 0.012 * math.sin(k * 2.1)) for k in range(7)] for y, z in linhas], lambda a, k: tons[a % 3], 0.02)
    for y, z in (linhas[0], linhas[-1]):
        for k in range(9): tubo(p, [(-0.19 + k * 0.047, y + 0.01, z), (-0.19 + k * 0.047, y - 0.07, z)], 0.006, tons[k % 2], 4, em='d')


def bota(p, x, z, yaw, cor, alto=0.32, y=0.0, neve=False):
    fatias = [(0.0, -0.095, 0.19, 0.05), (0.028, -0.098, 0.195, 0.053), (0.03, -0.088, 0.185, 0.046), (0.07, -0.09, 0.18, 0.048), (0.1, -0.088, 0.14, 0.047), (0.135, -0.082, 0.075, 0.046), (0.19, -0.076, 0.055, 0.047), (alto - 0.03, -0.082, 0.062, 0.053), (alto, -0.086, 0.066, 0.058), (alto + 0.012, -0.08, 0.06, 0.05), (alto - 0.03, -0.07, 0.05, 0.043)]
    tons = lambda a, q: 'CharSole' if a < 2 else 'CharFur' if a in (7, 8) else 'DeepBlack' if a > 8 else cor
    with p.frame(x, y, z, yaw):
        p.aneis([[(math.cos(math.tau * q / 12) * w * (0.82 if a < 4 and math.sin(math.tau * q / 12) < -0.4 else 1), h, (z0 + z1) / 2 + math.sin(math.tau * q / 12) * (z1 - z0) / 2) for q in range(12)] for a, (h, z0, z1, w) in enumerate(fatias)], tons, (True, True), True)
        for k in range(3): tubo(p, [(-0.035, 0.12 + k * 0.045, 0.1 - k * 0.022), (0, 0.128 + k * 0.045, 0.114 - k * 0.02), (0.035, 0.12 + k * 0.045, 0.1 - k * 0.022)], 0.005, 'Bone', 4, em='d')


@fino('tc_botas', 0.92, 0.46, 0.39, 'botas na bandeja, com neve derretendo', variantes=4)
def tcBotas(p, rng, i):
    p.aneis([[(u * k, y, v * k) for u, v in quinas(0.9, 0.44, 0.05, 2)] for k, y in ((0.95, 0), (1.0, 0.006), (1.0, 0.03), (0.965, 0.03), (0.95, 0.012))], 'SteelGrayDark', (True, True), True)
    pares = ((('Leather', 0.3), ('HullRed', 0.24)), (('CharStrap', 0.34), ('Leather', 0.28)), (('BossReserved02', 0.33), ('BlossomYellow', 0.24)), (('Leather', 0.36), ('BarkDark', 0.3)))[i]
    for q, (cor, alto) in enumerate(pares):
        for s in (-1, 1): bota(p, -0.22 + 0.44 * q + s * 0.066, -0.05 + 0.02 * s, s * rng.uniform(2, 9), cor, alto, 0.012)
    p.aneis([[(0.02 + math.cos(math.tau * k / 9) * r * 1.4, y, 0.12 + math.sin(math.tau * k / 9) * r * 0.5) for k in range(9)] for r, y in ((0.06, 0.012), (0.05, 0.02))], 'GlacierIce', (True, True), True, 'd')


@fino('tc_cofre_vazio', 1.14, 1.44, 1.12, 'cofre de casa aberto e vazio, com um bilhete; porta aberta para +z', centra='', solido=[(-0.42, 0, -0.62, 0.42, 1.1, 0.1), (-0.52, 0.1, 0.1, -0.38, 1.05, 0.62)])
def tcCofre(p, rng, i):
    cor = 'BossReserved05'
    for x in (-0.33, 0.33):
        for z in (-0.52, 0.0): tor(p, [(0.045, 0), (0.05, 0.02), (0.035, 0.05), (0.04, 0.08)], 'SteelGrayDark', 10, (x, 0, z))
    macio(p, -0.42, 0.08, -0.62, 0.42, 0.18, 0.1, cor, 0.03, 0.01)
    macio(p, -0.42, 1.0, -0.62, 0.42, 1.1, 0.1, cor, 0.03, 0.01)
    macio(p, -0.42, 0.18, -0.62, 0.42, 1.0, -0.52, cor, 0.02, 0)
    for s in (-1, 1): macio(p, s * 0.42, 0.18, -0.53, s * 0.32, 1.0, 0.1, cor, 0.02, 0)
    for s in (-1, 1): cx(p, s * 0.32, 0.18, -0.52, s * 0.312, 1.0, 0.09, 'HullRed', 0)
    cx(p, -0.312, 0.18, -0.52, 0.312, 1.0, -0.512, 'HullRed', 0)
    cx(p, -0.312, 0.18, -0.512, 0.312, 0.19, 0.09, 'HullRed', 0)
    macio(p, -0.312, 0.6, -0.512, 0.312, 0.62, 0.04, 'SteelGrayLight', 0.004)
    moldura(p, -0.312, 0.19, 0.312, 0.992, 0.09, 0.106, 0.02, 'AgedGold')
    with p.frame(-0.42, 0, 0.1, 8):
        macio(p, -0.12, 0.12, 0.0, 0.0, 1.06, 0.6, cor, 0.02, 0.008, eixo='x')
        macio(p, 0.0, 0.2, 0.06, 0.03, 0.98, 0.54, 'SteelGrayLight', 0.02, 0.006, eixo='x')
        for y in (0.32, 0.59, 0.86): tor(p, [(0.03, 0), (0.03, 0.06), (0.024, 0.066)], 'Brass', 12, (0.015, y, 0.54), 'z')
        tor(p, [(0.06, 0), (0.06, -0.02), (0.045, -0.03)], 'AgedGold', 18, (-0.12, 0.78, 0.36), 'x')
        for q in range(4):
            a = math.radians(45 + 90 * q)
            tubo(p, [(-0.17, 0.52, 0.36), (-0.17, 0.52 + math.sin(a) * 0.12, 0.36 + math.cos(a) * 0.12)], 0.01, 'AgedGold', 7)
            p.bola((-0.17, 0.52 + math.sin(a) * 0.12, 0.36 + math.cos(a) * 0.12), 0.018, 'AgedGold', 1)
        tor(p, [(0.04, 0), (0.03, -0.05), (0.02, -0.07)], 'AgedGold', 12, (-0.12, 0.52, 0.36), 'x')
    with p.frame(0.03, 0.622, -0.18, 12, -90):
        cx(p, -0.13, -0.09, 0, 0.13, 0.09, 0.004, 'EyeWhite', 0)
        p.texto('EU PAGO!', (0, 0, 0.007), 0.06, 'HullRed', largura=0.22)
    for q in range(3): tor(p, [(0.016, 0), (0.016, 0.004)], 'Gold', 12, (-0.2 + 0.12 * q, 0.192, -0.1 - 0.13 * (q % 2)))


def racha(p, x, y, z0, z1, r, giro, cor, rng):
    n = rng.choice((2, 2, 3, 4))
    abre = 360 / n
    pol = [(0.0, 0.0)] + [(math.cos(math.radians(giro + abre * k / 3)) * r, math.sin(math.radians(giro + abre * k / 3)) * r) for k in range(4)]
    cu, cv = sum(q[0] for q in pol) / 5, sum(q[1] for q in pol) / 5
    linhas = [[(x + (u - cu), y + (v - cv), z) for u, v in pol] for z in (z0, z1)]
    p.aneis(linhas, lambda a, q: cor if q in (1, 2, 3) else 'LogLight', (False, False))
    for z, s in ((z0, 1), (z1, -1)):
        f = [(x + (u - cu), y + (v - cv), z) for u, v in pol]
        p.face(f[::-1] if s > 0 else f, 'LogEnd')


@fino('tc_lenha', 2.9, 0.62, 1.62, 'parede de lenha rachada com neve em cima', fora=True, variantes=2)
def tcLenha(p, rng, i):
    for s in (-1, 1):
        fm.tubo(p, [(s * 1.38, 0, 0.0), (s * 1.4, 1.5, 0.0)], [0.05, 0.042], 'BarkDark', 8)
    for z in (-0.18, 0.18): fm.tubo(p, [(-1.36, 0.05, z), (1.36, 0.05, z)], 0.05, 'BarkDark', 8)
    for a in range(7):
        y = 0.19 + a * 0.18
        n = 14
        for q in range(n):
            x = -1.27 + 2.54 * (q + 0.5 * (a % 2)) / n
            if x > 1.3 or a == 6 and (q * 7 + i) % 5 == 0: continue
            racha(p, x, y + rng.uniform(-0.01, 0.01), -0.26 + rng.uniform(-0.03, 0.03), 0.26 + rng.uniform(-0.03, 0.03), 0.145, rng.uniform(0, 360), ('BarkDark', 'BarkLight', 'BarkGray')[rng.randrange(3)], rng)
    macio(p, -1.32, 0.1, -0.2, 1.32, 1.38, 0.2, 'BarkDark', 0.02)
    neveCoxim(p, -1.36, -0.27, 1.36, 0.27, 1.37, 0.2, r=0.2, seed=i + 2)


@fino('tc_monte_lenha', 3.0, 2.4, 1.35, 'montanha de lenha jogada, com neve', fora=True)
def tcMonte(p, rng, i):
    for a in range(150):
        t = (a + 0.5) / 150
        g, t = a * 2.39996, t ** 0.62
        x, z = math.cos(g) * t * 1.3, math.sin(g) * t * 0.98
        y = 0.1 + 1.02 * (1 - t ** 1.7) + rng.uniform(0, 0.07)
        with p.frame(x, y, z, rng.uniform(0, 180), rng.uniform(-24, 24)): racha(p, 0, 0, -0.25, 0.25, 0.135, rng.uniform(0, 360), ('BarkDark', 'BarkLight', 'BarkGray')[a % 3], rng)
    p.aneis([[(math.cos(math.tau * k / 14) * r * 1.3, y, math.sin(math.tau * k / 14) * r * 0.98) for k in range(14)] for r, y in ((0.98, 0.0), (0.8, 0.28), (0.55, 0.6), (0.3, 0.84), (0.1, 0.94))], 'BarkDark', (True, True), False)
    for x, z, w, d, y in ((-0.1, 0.0, 0.95, 0.75, 1.1), (0.72, -0.2, 0.6, 0.5, 0.72), (-0.8, 0.25, 0.55, 0.45, 0.62)):
        fase = x * 9
        p.aneis([[(x + math.cos(math.tau * k / 14) * w / 2 * f * (1 + 0.1 * math.sin(k * 1.8 + fase)), y + h, z + math.sin(math.tau * k / 14) * d / 2 * f * (1 + 0.1 * math.cos(k * 2.3 + fase))) for k in range(14)] for f, h in ((0.95, -0.08), (1.0, 0.02), (0.86, 0.1), (0.5, 0.17), (0.12, 0.19))], 'Snow', (True, True), True)


@fino('tc_cepo', 1.0, 0.75, 1.1, 'cepo de rachar com o machado cravado e lascas', fora=True)
def tcCepo(p, rng, i):
    raio = [0.27 * (1 + 0.05 * math.sin(q * 2.2)) for q in range(16)]
    p.aneis([[(math.cos(math.tau * q / 16) * raio[q] * k, y, math.sin(math.tau * q / 16) * raio[q] * k) for q in range(16)] for k, y in ((1.12, 0), (1.02, 0.08), (1.0, 0.44), (0.97, 0.46))], lambda a, q: 'BarkDark' if q % 3 else 'BarkGray', (True, False), True)
    p.aneis([[(math.cos(math.tau * q / 16) * raio[q] * k, 0.46 + 0.0002 * a, math.sin(math.tau * q / 16) * raio[q] * k) for q in range(16)] for a, k in enumerate((0.97, 0.72, 0.68, 0.4, 0.36, 0.05))], lambda a, q: ('LogEnd', 'LogLight')[a % 2], (False, True))
    fm.tubo(p, [(0.02, 0.53, 0.0), (0.13, 0.65, 0), (0.27, 0.86, 0), (0.4, 1.05, 0)], [0.022, 0.018, 0.018, 0.024], 'WoodLight', 8, achata=0.7)
    laminaFina(p, [(-0.1, 0.44), (0.06, 0.45), (0.1, 0.5), (0.1, 0.57), (0.05, 0.62), (0.0, 0.6), (-0.05, 0.56), (-0.12, 0.55)], 0.036, 'SteelGrayLight', lambda u, v, t: (u, v, t - 0.018), 0.008)
    laminaFina(p, [(-0.004, 0.56), (0.06, 0.62), (0.1, 0.57), (0.05, 0.51)], 0.05, 'HullRed', lambda u, v, t: (u, v, t - 0.025), 0.006)
    for q, (x, z, g) in enumerate(((0.38, 0.22, 20), (-0.36, 0.2, 100), (-0.3, -0.24, 60), (0.35, -0.2, 140))):
        with p.frame(x, 0.05, z, g): racha(p, 0, 0, -0.13, 0.13, 0.1, 30 * q, 'BarkLight', rng)


def motosserra(p):
    macio(p, -0.11, 0.03, -0.42, 0.09, 0.2, -0.08, 'JumpOrange', 0.04)
    macio(p, -0.08, 0.02, -0.2, 0.12, 0.16, -0.04, 'EyeWhite', 0.03)
    tor(p, [(0.055, 0), (0.06, 0.01), (0.05, 0.02)], 'CharStrap', 14, (-0.11, 0.11, -0.26), 'x')
    for a in range(5): cx(p, -0.128, 0.075 + a * 0.016, -0.3, -0.126, 0.081 + a * 0.016, -0.22, 'SteelGrayLight', 0, 'd')
    fm.tubo(p, [(0.0, 0.18, -0.38), (0.0, 0.26, -0.44), (0.0, 0.16, -0.48), (0.0, 0.06, -0.42)], 0.017, 'CharStrap', 8)
    fm.tubo(p, [(-0.12, 0.08, -0.13), (-0.13, 0.24, -0.12), (0, 0.29, -0.12), (0.12, 0.24, -0.12), (0.12, 0.1, -0.12)], 0.013, 'CharStrap', 8)
    contorno = [(-0.06, 0.055), (0.4, 0.05), (0.45, 0.07), (0.465, 0.1), (0.45, 0.13), (0.4, 0.15), (-0.06, 0.145)]
    laminaFina(p, contorno, 0.012, 'SteelGrayLight', lambda u, v, t: (0.04 + t, v, u), 0.002)
    p.cano([(0.046, v, u) for u, v in contorno], 0.008, 'SteelGrayDark', 5, fechado=True, liso=False)
    for q in range(14):
        u = -0.02 + q * 0.03
        for v, s in ((0.049, -1), (0.152, 1)):
            for f in ([(0.046, v, u), (0.046, v + s * 0.014, u + 0.008), (0.046, v, u + 0.016)], [(0.046, v, u + 0.016), (0.046, v + s * 0.014, u + 0.008), (0.046, v, u)]): p.face(f, 'SteelGrayDark', 'd')


@fino('tc_motosserra', 0.3, 0.82, 0.27, 'motosserra laranja em cima da bancada; lâmina para +z', onde='tampo', solido=None)
def tcMoto(p, rng, i):
    with p.frame(0, 0, 0, 0, 0, 0, 0.83): motosserra(p)


@fino('tc_treno', 0.62, 1.52, 0.5, 'trenó de madeira de puxar com corda', fora=True, variantes=2)
def tcTreno(p, rng, i):
    p.fundo = True
    cor = ('HullRed', 'SlimeDark')[i]
    for s in (-1, 1):
        varreFina(p, suaveFina([(s * 0.24, 0.02, -0.7), (s * 0.24, 0.02, 0.3), (s * 0.24, 0.06, 0.55), (s * 0.24, 0.24, 0.72), (s * 0.24, 0.42, 0.64), (s * 0.24, 0.4, 0.5)], 3), 0.035, 0.03, cor, n=1)
        for z in (-0.5, 0.0, 0.4): macio(p, s * 0.24 - 0.018, 0.03, z - 0.03, s * 0.24 + 0.018, 0.26, z + 0.03, 'LogLight', 0.005)
        ripa(p, (s * 0.24, 0.27, -0.68), (s * 0.24, 0.27, 0.56), 0.04, 0.03, cor, 0.005)
    for z in (-0.5, 0.0, 0.4): ripa(p, (-0.25, 0.24, z), (0.25, 0.24, z), 0.04, 0.03, 'LogLight', 0.004)
    for q in range(5): macio(p, -0.2 + q * 0.088, 0.282, -0.7, -0.2 + q * 0.088 + 0.07, 0.3, 0.5, 'WoodLight', 0.005)
    tubo(p, [(-0.24, 0.42, 0.62), (0.24, 0.42, 0.62)], 0.014, 'LogLight', 8)
    fm.tubo(p, [(-0.1, 0.42, 0.62), (-0.14, 0.2, 0.72), (0.0, 0.012, 0.74), (0.12, 0.2, 0.72), (0.1, 0.42, 0.62)], 0.009, 'Bone', 6)


@fino('tc_pinheiro', 3.3, 3.2, 6.45, 'pinheiro carregado de neve', fora=True, variantes=3, solido=[(-0.22, 0, -0.22, 0.22, 4.0, 0.22)], centra='', pegada=(-0.5, 0, -0.5, 0.5, 6.45, 0.5))
def tcPinheiro(p, rng, i):
    alto, raio = (6.0, 4.6, 5.3)[i], (1.6, 1.25, 1.3)[i]
    fm.tubo(p, [(0, 0.0, 0), (0.03, alto * 0.3, 0.02), (0, alto * 0.9, 0)], [0.2, 0.14, 0.03], 'BarkDark', 8)
    n = (6, 5, 6)[i]
    for a in range(n):
        t = a / n
        y, r, m = 0.75 + (alto - 0.75) * t, raio * (1 - t * 0.9), 11 - a
        fase = rng.uniform(0, math.tau)
        h = alto / n * 1.25
        ponta = [rng.uniform(0.88, 1.08) for _ in range(m)]

        def linha(k, e, base):
            saida = []
            for q in range(2 * m):
                g = fase + math.tau * q / (2 * m)
                f = r * k * (ponta[q // 2] if q % 2 == 0 else 0.7)
                saida.append((math.cos(g) * f, y + base + (e if q % 2 == 0 else e * 0.35), math.sin(g) * f))
            return saida
        p.aneis([linha(0.25, 0.02, 0.1), linha(1.0, -0.2, 0.05), linha(0.98, -0.17, 0.1), linha(0.55, -0.02, h * 0.42), linha(0.1, 0.0, h)], lambda u, q: ('PineDark', 'PineMid', 'PineMid', 'PineLight')[u], (True, True), False)
        p.aneis([linha(0.9, -0.12, 0.115), linha(0.86, -0.06, 0.2), linha(0.54, 0.05, h * 0.42 + 0.05), linha(0.1, 0.03, h + 0.04)], lambda u, q: 'SnowMid' if u == 0 else 'Snow', (True, True), True)


@fino('tc_banco_trem', 1.16, 0.62, 1.2, 'banco de vagão estofado com braço de ferro', frente=0.6, variantes=2, familia='assento')
def tcBancoTrem(p, rng, i):
    cor = ('HullRed', 'PineMid')[i]
    macio(p, -0.52, 0.34, -0.24, 0.52, 0.42, 0.28, 'WoodDark', 0.02)
    almofadao(p, cantosFina(1.02, 0.52, 0.05, 2), 0.42, 0.1, cor, 'Brass')
    with p.frame(0, 0.5, -0.22, 0, 8):
        macio(p, -0.52, 0, -0.05, 0.52, 0.68, 0.0, 'WoodDark', 0.03, eixo='z')
        for s in (-1, 1): macio(p, s * 0.02, 0.05, 0.0, s * 0.49, 0.62, 0.07, cor, 0.05, 0.03, eixo='z')
        for s in (-1, 1):
            for u in (0.14, 0.36):
                for v in (0.2, 0.46): tor(p, [(0.014, 0.068), (0.01, 0.078)], 'Brass', 8, (s * u, v, 0), 'z', (False, True), 'd')
        tubo(p, [(-0.5, 0.69, -0.02), (0.5, 0.69, -0.02)], 0.018, 'Brass', 8)
    for s in (-1, 1):
        fm.tubo(p, [(s * 0.55, 0.0, 0.26), (s * 0.55, 0.3, 0.2), (s * 0.55, 0.62, 0.26), (s * 0.55, 0.7, 0.1), (s * 0.55, 0.68, -0.22)], 0.018, 'SteelGrayDark', 8)
        fm.tubo(p, [(s * 0.55, 0.0, -0.26), (s * 0.55, 0.35, -0.2), (s * 0.55, 0.7, -0.24)], 0.018, 'SteelGrayDark', 8)
        macio(p, s * 0.55 - 0.03, 0.69, -0.18, s * 0.55 + 0.03, 0.73, 0.2, 'WoodDark', 0.012)
        tubo(p, [(s * 0.55, 0.38, -0.2), (s * 0.55, 0.38, 0.2)], 0.014, 'SteelGrayDark', 7)


@fino('tc_truque', 2.4, 2.3, 1.0, 'truque de vagão com quatro rodas e molas; anda em x', fora=True)
def tcTruque(p, rng, i):
    p.fundo = True
    for x in (-0.72, 0.72):
        tubo(p, [(x, 0.46, -1.0), (x, 0.46, 1.0)], 0.07, 'SteelGrayDark', 10)
        for s in (-1, 1):
            linhas = [(0.1, 0.0), (0.12, 0.05), (0.3, 0.06), (0.36, 0.02), (0.46, 0.02), (0.46, 0.05), (0.41, 0.055), (0.41, 0.15), (0.36, 0.15), (0.3, 0.1), (0.12, 0.11), (0.1, 0.16)]
            tor(p, [(r, s * (0.72 + k)) for r, k in linhas], lambda a, q: 'SteelGrayLight' if a in (4, 5, 6) else 'Rust', 18, (x, 0.46, 0), 'z')
            macio(p, x - 0.13, 0.33, s * 0.92, x + 0.13, 0.6, s * 1.08, 'CharStrap', 0.03)
            tor(p, [(0.07, 0), (0.07, 0.02), (0.05, 0.03)], 'Brass', 12, (x, 0.46, s * 1.08), 'z') if s > 0 else tor(p, [(0.07, 0), (0.07, -0.02), (0.05, -0.03)], 'Brass', 12, (x, 0.46, -1.08), 'z')
    for s in (-1, 1):
        laminaFina(p, [(-1.1, 0.62), (-0.95, 0.56), (-0.5, 0.56), (-0.3, 0.4), (0.3, 0.4), (0.5, 0.56), (0.95, 0.56), (1.1, 0.62), (1.1, 0.72), (-1.1, 0.72)], 0.08, 'SteelGrayDark', lambda u, v, t: (u, v, s * (0.96 + t)), 0.01)
        for k in range(4): varreFina(p, [(-0.42 + k * 0.08, 0.78 + k * 0.03, s * 1.0), (0, 0.74 + k * 0.034, s * 1.0), (0.42 - k * 0.08, 0.78 + k * 0.03, s * 1.0)], 0.028, 0.09, 'Rust', (0, 1, 0), 0.003)
        macio(p, -0.08, 0.7, s * 0.94, 0.08, 0.92, s * 1.06, 'SteelGrayDark', 0.01)
    macio(p, -0.18, 0.6, -0.96, 0.18, 0.8, 0.96, 'SteelGrayDark', 0.03)
    tor(p, [(0.24, 0.8), (0.24, 0.94), (0.2, 0.98)], 'SteelGrayDark', 16)


@fino('tc_horta', 1.7, 0.56, 1.35, 'canteiro alto de estufa com folhagem, tomate e regador', variantes=3)
def tcHorta(p, rng, i):
    for x in (-0.76, 0.76):
        for z in (-0.2, 0.2): macio(p, x - 0.03, 0, z - 0.03, x + 0.03, 0.5, z + 0.03, 'WoodDark', 0.006)
    for y in (0.46, 0.57, 0.68):
        for s in (-1, 1):
            cx(p, -0.82, y, s * 0.25, 0.82, y + 0.1, s * 0.225, ('WoodLight', 'LogLight')[round(y * 100) % 2], 0.004)
            cx(p, s * 0.82, y, -0.224, s * 0.795, y + 0.1, 0.224, 'WoodLight', 0.004)
    cx(p, -0.794, 0.44, -0.224, 0.794, 0.72, 0.224, 'Soil', 0)
    if i:
        for x in (-0.7, 0.7): tubo(p, [(x, 0.7, -0.16), (x, 1.34, -0.16)], 0.012, 'WoodLight', 6)
        for y in (0.95, 1.12, 1.29): tubo(p, [(-0.74, y, -0.16), (0.74, y, -0.16)], 0.008, 'WoodLight', 6)
        for q in range(14): fm.folhaViva(p, (-0.66 + q * 0.1, 0.92 + 0.12 * (q % 4), -0.15), q * 70, 0.13, 0.07, ('LeafMid', 'JungleGrass')[q % 2], sobe=0.4, cai=0.8, n=2)
    for q in range(5):
        x = -0.62 + q * 0.31
        if i == 0 or i == 2 and q % 2:
            tubo(p, [(x, 0.7, 0), (x, 1.34, 0)], 0.008, 'WoodLight', 6)
            fm.tubo(p, [(x + 0.02, 0.7, 0.01), (x - 0.02, 0.95, 0.015), (x + 0.015, 1.25, 0.01)], [0.012, 0.01, 0.006], 'CropGreen', 6)
            for k in range(7): fm.folhaViva(p, (x, 0.82 + k * 0.066, 0.01), k * 140 + q * 30, 0.17 - k * 0.008, 0.085, ('LeafMid', 'JungleGrass', 'LeafDark')[k % 3], sobe=0.5, cai=0.7, n=2)
            for k in range(4):
                g = math.radians(k * 95 + q * 40)
                c = (x + math.cos(g) * 0.055, 0.86 + k * 0.09, 0.02 + math.sin(g) * 0.055)
                p.k.blob(c, 0.034, ('HullRed', 'Red', 'JumpOrange')[(k + q) % 3], 1)
        elif i == 1: fm.repolho(p, x, 0.72, 0.0, 0.13, n=9, semente=q)
        else: fm.folhudo(p, x, 0.71, 0, 0.17, 0.3, 9, ('LeafMid', 'LeafLight', 'JungleGrass'), rng)
    tor(p, [(0.09, 0.14), (0.1, 0.15), (0.085, 0.36), (0.075, 0.36), (0.07, 0.3), (0.01, 0.29)], 'Verdigris', 16, (0.45, -0.14, 0.05))
    fm.tubo(p, [(0.36, 0.05, 0.05), (0.27, 0.12, 0.05), (0.2, 0.24, 0.05)], [0.02, 0.015, 0.012], 'Verdigris', 8)
    tor(p, [(0.012, 0), (0.035, 0.03)], 'Verdigris', 10, (0.2, 0.23, 0.05))
    fm.tubo(p, [(0.52, 0.04, 0.05), (0.6, 0.12, 0.05), (0.56, 0.22, 0.05), (0.5, 0.2, 0.05)], 0.01, 'Verdigris', 7)


@fino('tc_gorro_parede', 1.3, 0.24, 0.98, 'cabideiro com casacões, gorro e cachecol; base a 0,85 m', onde='parede', variantes=3, solido=None)
def tcGorro(p, rng, i):
    macio(p, -0.64, 0.8, 0, 0.64, 0.9, 0.03, 'WoodDark', 0.01, eixo='z')
    for q in range(5): fm.tubo(p, [(-0.52 + q * 0.26, 0.86, 0.03), (-0.52 + q * 0.26, 0.855, 0.09), (-0.52 + q * 0.26, 0.9, 0.11)], 0.012, 'Brass', 7)
    cores = (('PineMid', 'Leather'), ('BossReserved02', 'HullRed'), ('JumpOrange', 'CharStrap'))[i]
    for s, cor in ((-0.36, cores[0]), (0.2, cores[1])):
        linhas = [(0.05, 0.27, 0.2), (0.07, 0.275, 0.2), (0.3, 0.24, 0.19), (0.55, 0.22, 0.18), (0.74, 0.21, 0.17), (0.82, 0.12, 0.13), (0.87, 0.05, 0.1)]
        p.aneis([[(s + math.cos(math.tau * k / 14) * w * (1 + 0.05 * math.sin(k * 3 + a)), y, d / 2 + 0.014 + math.sin(math.tau * k / 14) * d / 2) for k in range(14)] for a, (y, w, d) in enumerate(linhas)], lambda a, k: 'CharFur' if a in (0, 5) else cor, (True, True), True)
        for t in (-1, 1): fm.tubo(p, [(s + t * 0.17, 0.77, 0.1), (s + t * 0.25, 0.55, 0.12), (s + t * 0.26, 0.28, 0.13)], [0.06, 0.055, 0.05], cor, 9)
        for k in range(4): tor(p, [(0.012, 0), (0.009, 0.006)], 'Brass', 8, (s, 0.2 + k * 0.15, 0.2 - 0.004 * k), 'z', (False, True), 'd')
    tor(p, [(0.1, 0), (0.115, 0.01), (0.115, 0.05), (0.1, 0.055), (0.085, 0.12), (0.04, 0.155), (0.005, 0.16)], lambda a, k: 'EyeWhite' if a < 3 else 'HullRed', 16, (0.5, 0.8, 0.13))
    p.k.blob((0.5, 0.97, 0.13), 0.032, 'EyeWhite', 1)


@fino('tc_prateleira_novelos', 1.24, 0.34, 1.82, 'estante baixa de novelos, dedais e meias prontas', variantes=2)
def tcNovelos(p, rng, i):
    for s in (-1, 1): macio(p, s * 0.61, 0, -0.16, s * 0.575, 1.8, 0.16, 'WoodDark', 0.008)
    for y in (0.06, 0.5, 0.94, 1.38, 1.77): macio(p, -0.578, y, -0.155, 0.578, y + 0.03, 0.155, 'WoodDark', 0.006)
    cx(p, -0.578, 0.06, -0.162, 0.578, 1.8, -0.15, 'WoodLight', 0)
    cores = ('HullRed', 'EyeWhite', 'SlimeDark', 'BlossomYellow', 'BossReserved02', 'BorealPink', 'PineMid', 'JumpOrange', 'Leather')
    for a, y in enumerate((0.09, 0.53, 0.97, 1.41)):
        for q in range(5 if a != 2 else 3):
            x = -0.46 + q * 0.225
            p.k.blob((x, y + 0.1, 0.03), (0.1, 0.1, 0.1), cores[(q * 2 + a * 3 + i) % 9], 1)
            aro(p, (x, y + 0.1, 0.03), 0.095, 0.012, cores[(q * 2 + a * 3 + i) % 9], ('x', 'y', 'z')[q % 3], 9, 3, 'd')
            if a % 2 == 0 and q < 4: p.k.blob((x + 0.112, y + 0.28, 0.02), (0.095, 0.095, 0.095), cores[(q * 3 + a + 4 + i) % 9], 1)
    for q in range(3): macio(p, 0.24, 0.97 + q * 0.07, -0.1, 0.54, 1.035 + q * 0.07, 0.12, cores[(q + i * 3) % 9], 0.03)


grupos = {'chales': ['tc_camera', 'tc_varal_fotos', 'tc_quadro_aurora', 'tc_revelacao', 'lareira_ferro', 'lareira_canto_pedra', 'tc_radioamador', 'tc_prateleira_radios', 'tc_parabola', 'tc_mapa_escuta', 'tc_cesto_la', 'tc_cadeira_balanco', 'tc_botas', 'tc_cofre_vazio', 'tc_lenha', 'tc_monte_lenha', 'tc_cepo', 'tc_motosserra', 'tc_treno', 'tc_pinheiro', 'tc_banco_trem', 'tc_truque', 'tc_horta', 'tc_gorro_parede', 'tc_prateleira_novelos']}

if __name__ == '__main__':
    comeca()
    confereFina(grupos['chales'])
