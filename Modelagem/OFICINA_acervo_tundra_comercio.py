from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma_lazer import *
import OFICINA_acervo_forma as fm
from OFICINA_acervo_ferragem import panoPregas

ferro, latao = 'CharStrap', 'AgedGold'


def voluta(p, x, y, z, r, lado=1, cor=ferro, em='d', eixo='z', giro=0.0):
    pts = []
    for q in range(11):
        a, k = math.radians(giro + 40 * q * lado), r * (1 - q / 13)
        u, v = math.cos(a) * k, math.sin(a) * k
        pts.append((x + u, y + v, z) if eixo == 'z' else (x, y + v, z + u))
    p.cano(pts, r * 0.09, cor, 4, em=em)


@fino('tcm_elevador', 2.10, 2.10, 6.56, 'elevador antigo de grade parado entre dois andares; porta em +z', centra='', frente=0.0, luz=(0, 3.1, 0), brilho=('TorchGlow', 5.0, 1.2))
def elevador(p, rng, i):
    m, topo = 0.99, 6.5
    macio(p, -1.03, 0, -1.03, 1.03, 0.14, 1.03, 'WoodDark', 0.04, 0.02, 2, 1)
    for sx in (-1, 1):
        for sz in (-1, 1):
            tor(p, [(0.05, 0.14), (0.05, 0.3), (0.035, 0.34), (0.035, topo - 0.1), (0.05, topo - 0.06), (0.05, topo)], ferro, 8, (sx * m, 0, sz * m))
            tor(p, [(0.02, topo), (0.05, topo + 0.03), (0.01, topo + 0.06)], latao, 8, (sx * m, 0, sz * m))
    for y in (0.18, 1.1, 2.62, 3.62, 4.7, 6.42):
        for sx in (-1, 1): cx(p, sx * m - 0.018, y, -m, sx * m + 0.018, y + 0.05, m, ferro, 0)
        for sz in (-1, 1):
            if sz > 0 and y in (1.1, 4.7): continue
            cx(p, -m, y, sz * m - 0.018, m, y + 0.05, sz * m + 0.018, ferro, 0)
    for lado in range(4):
        with p.frame(0, 0, 0, lado * 90):
            for y0, y1 in ((0.23, 1.1), (1.15, 2.62), (3.67, 4.7), (4.75, 6.42)):
                if lado == 0 and y1 != 6.42 and y0 != 3.67: continue
                if lado == 0 and y0 == 3.67: continue
                for q in range(1, 9): ripa(p, (-m + q * m * 2 / 9, y0, m), (-m + q * m * 2 / 9, y1, m), 0.014, 0.014, ferro, 0)
                if y1 - y0 > 1.2:
                    for s in (-1, 1): voluta(p, s * 0.36, (y0 + y1) / 2, m + 0.012, 0.17, s, latao, giro=90)
            cx(p, -m, 3.475, m - 0.008, m, 3.495, m + 0.008, ferro, 0)
            for q in range(5): voluta(p, -0.76 + q * 0.38, 3.485, m, 0.15, 1 if q % 2 else -1, ferro, giro=180 * q)
    for y0 in (0.23, 3.67):
        for q in range(6):
            x = 0.42 + q * 0.095
            ripa(p, (x, y0, m + 0.03), (x, y0 + 2.3, m + 0.03), 0.018, 0.012, latao, 0)
        for r in range(5):
            for q in range(5):
                x, y = 0.42 + q * 0.095, y0 + 0.12 + r * 0.44
                ripa(p, (x, y, m + 0.045), (x + 0.095, y + 0.3, m + 0.045), 0.012, 0.008, ferro, 0, 'd')
        cx(p, -m, y0 + 2.3, m + 0.0, m, y0 + 2.36, m + 0.06, ferro, 0)
    base = 0.74
    macio(p, -0.84, base, -0.84, 0.84, base + 0.12, 0.84, 'WoodDark', 0.03, 0.02, 2, 1)
    macio(p, -0.84, base + 2.3, -0.84, 0.84, base + 2.44, 0.84, 'WoodDark', 0.03, 0.02, 2, 1)
    cx(p, -0.8, base + 0.121, -0.8, 0.8, base + 0.132, 0.8, 'CastleBanner', 0)
    for g in (90, 180, 270):
        with p.frame(0, base + 0.12, 0, g):
            cx(p, -0.83, 0, 0.78, 0.83, 1.0, 0.82, 'WoodDark', 0)
            for q in range(3): almofadaPorta(p, -0.74 + q * 0.51, 0.14, -0.28 + q * 0.51, 0.86, 0.779, 0.0, 'WoodLight')
            for q in range(3): cx(p, -0.74 + q * 0.51, 0.14, 0.764, -0.28 + q * 0.51, 0.86, 0.781, 'WoodLight', 0.008)
            cx(p, -0.83, 1.0, 0.77, 0.83, 1.05, 0.83, latao, 0)
            for q in range(2): cx(p, -0.83 + q * 1.62, 1.05, 0.79, -0.79 + q * 1.62, 2.18, 0.83, 'WoodDark', 0)
            for q in range(1, 6): ripa(p, (-0.83 + q * 0.277, 1.05, 0.8), (-0.83 + q * 0.277, 2.18, 0.8), 0.012, 0.012, latao, 0, 'd')
    macio(p, -0.7, base + 0.12, -0.74, 0.7, base + 0.5, -0.42, 'CastleBanner', 0.05, 0.05, 2, 2)
    tor(p, [(0.02, base + 2.3), (0.1, base + 2.27), (0.13, base + 2.18), (0.02, base + 2.12)], 'TorchGlow', 12, em='g')
    for x in (-0.05, 0.05): p.cano([(x, base + 2.42, 0), (x, topo - 0.2, 0)], 0.014, 'SteelGrayDark', 5)
    aro(p, (0, topo - 0.22, 0), 0.22, 0.03, 'SteelGrayDark', 'x', 18, 6)
    for q in range(4): ripa(p, (0, topo - 0.22, 0), (0, topo - 0.22 + math.sin(math.tau * q / 4) * 0.21, math.cos(math.tau * q / 4) * 0.21), 0.03, 0.02, 'SteelGrayDark', 0)
    p.cano([(-m, topo - 0.22, 0), (m, topo - 0.22, 0)], 0.025, 'SteelGrayDark', 6)
    for s in (-1, 1): cx(p, s * m - 0.018, topo - 0.26, -0.05, s * m + 0.018, 6.44, 0.05, 'SteelGrayDark', 0)
    macio(p, -0.36, 1.42, 1.05, 0.36, 1.7, 1.07, 'EyeWhite', 0.02, 0.004, 2, 1, 'z')
    letreiro(p, 'PARADO', (0, 1.56, 1.073), 0.12, 'CrabRed', em='d', largura=0.6)
    for s in (-1, 1): p.cano([(s * 0.3, 1.7, 1.055), (s * 0.12, 2.54, 1.04)], 0.006, 'Rope', 4)
    p.cano([(-0.32, 1.45, 1.045), (0.36, 1.45, 1.045), (0.5, 1.45, 1.03)], 0.006, 'Rope', 4)


@fino('tcm_poltronas', 2.36, 0.72, 1.00, 'quatro poltronas de cinema de veludo com braços; frente em +z', centra='', frente=0.0, variantes=3, solido=[(-1.17, 0, -0.32, 1.17, 0.5, 0.2), (-1.17, 0.5, -0.34, 1.17, 0.98, -0.16)], familia='assento')
def poltronasCine(p, rng, i):
    pano = 'CastleBanner'
    for q in range(5):
        x = -1.14 + q * 0.57
        cx(p, x - 0.028, 0, -0.26, x + 0.028, 0.6, 0.2, 'WoodDark', 0)
        macio(p, x - 0.035, 0.6, -0.26, x + 0.035, 0.64, 0.24, 'WoodLight', 0.02, 0.012, 1, 1)
        cx(p, x - 0.045, 0, -0.28, x + 0.045, 0.025, 0.22, ferro, 0)
    for q in range(4):
        x = -0.855 + q * 0.57
        aberta = (q + i * 2) % 5 != 0
        with p.frame(x, 0.0, -0.24, 0, -10):
            macio(p, -0.245, 0.36, -0.05, 0.245, 0.98, 0.05, pano, 0.07, 0.025, 2, 1, 'z')
            cx(p, -0.235, 0.34, -0.065, 0.235, 0.9, -0.045, 'WoodDark', 0)
        if aberta: macio(p, x - 0.245, 0.36, -0.2, x + 0.245, 0.48, 0.27, pano, 0.06, 0.03, 2, 1)
        else: macio(p, x - 0.245, 0.36, -0.17, x + 0.245, 0.82, -0.06, pano, 0.05, 0.03, 2, 1, 'z')


@fino('tcm_fornalha', 1.10, 1.00, 2.50, 'fornalha de sauna com pedras quentes; boca em +z', centra='', frente=0.8, luz=(0, 0.4, 0.6), solido=[(-0.5, 0, -0.46, 0.5, 1.15, 0.42)], brilho=('HotSpark', 5.0, 1.4))
def fornalha(p, rng, i):
    cx(p, -0.54, 0, -0.48, 0.54, 0.07, 0.48, 'SlateRock', 0.01)
    macio(p, -0.4, 0.13, -0.34, 0.4, 0.78, 0.32, 'CharStrap', 0.05, 0.03, 3, 2)
    for sx in (-1, 1):
        for sz in (-1, 1): cx(p, sx * 0.34 - 0.03, 0.07, sz * 0.27 - 0.03, sx * 0.34 + 0.03, 0.16, sz * 0.27 + 0.03, ferro, 0)
    cx(p, -0.2, 0.26, 0.31, 0.2, 0.58, 0.35, 'SteelGrayDark', 0.012)
    for q in range(5): cx(p, -0.14, 0.31 + q * 0.048, 0.349, 0.14, 0.332 + q * 0.048, 0.354, 'HotSpark', 0, 'g')
    ripa(p, (0.23, 0.36, 0.37), (0.23, 0.5, 0.37), 0.02, 0.02, latao, 0)
    for z in (-0.36, 0.34): cx(p, -0.44, 0.78, z - 0.02, 0.44, 1.02, z + 0.02, ferro, 0)
    for x in (-0.42, 0.42): cx(p, x - 0.02, 0.78, -0.36, x + 0.02, 1.02, 0.34, ferro, 0)
    for q in range(22):
        a, b = rng.uniform(-0.33, 0.33), rng.uniform(-0.27, 0.25)
        p.bola((a, 0.95 + 0.12 * (1 - (a / 0.36) ** 2) * rng.uniform(0.3, 1), b), rng.uniform(0.085, 0.12), rng.choice(('SlateRock', 'RockMid', 'BasaltLight')), 1, liso=False, treme=0.15, seed=q + 1)
    tor(p, [(0.1, 0.78), (0.1, 2.36), (0.13, 2.37), (0.13, 2.42), (0.1, 2.43), (0.1, 2.5)], 'CharStrap', 12, (0, 0, -0.42))
    fm.balde(p, 0.46, 0, 0.36, 0.13, 0.26, 'LogLight', ferro)


@fino('tcm_banco_sauna', 2.60, 1.70, 1.02, 'arquibancada de sauna em dois degraus de ripa; frente em +z', centra='', frente=0.5, solido=[(-1.3, 0, -0.85, 1.3, 0.92, -0.05), (-1.3, 0, -0.05, 1.3, 0.46, 0.8)], variantes=2)
def bancoSauna(p, rng, i):
    claro, meio = 'LogLight', 'WoodLight'
    for y, z0, z1 in ((0.46, 0.0, 0.8), (0.92, -0.85, -0.05)):
        for q in range(6):
            z = z0 + (z1 - z0) * q / 6
            cx(p, -1.29, y - 0.045, z + 0.008, 1.29, y, z + (z1 - z0) / 6 - 0.008, claro if q % 2 else meio, 0.006)
        for x in (-1.2, 0, 1.2):
            cx(p, x - 0.04, 0, z1 - 0.1, x + 0.04, y - 0.045, z1 - 0.03, meio, 0), cx(p, x - 0.04, 0, z0 + 0.03, x + 0.04, y - 0.045, z0 + 0.1, meio, 0)
            cx(p, x - 0.035, y - 0.13, z0 + 0.03, x + 0.035, y - 0.045, z1 - 0.03, meio, 0)
        for q in range(4): cx(p, -1.27, 0.08 + q * 0.09 * y / 0.46, z1 - 0.03, 1.27, 0.08 + q * 0.09 * y / 0.46 + 0.05, z1 - 0.012, claro, 0)
    macio(p, -1.1 + i * 1.3, 0.92, -0.72, -0.6 + i * 1.3, 0.98, -0.3, 'EyeWhite', 0.03, 0.02, 2, 1)
    p.folha([[(0.3 - i * 0.7 + 0.5 * a, y, z + 0.008 * math.sin(a * 14)) for a in (0, 0.2, 0.4, 0.6, 0.8, 1)] for y, z in ((0.935, -0.4), (0.935, -0.06), (0.9, -0.028), (0.6, -0.012))], ('CrabShell', 'IceDark')[i], 0.012)
    fm.balde(p, 0.9 - i * 1.7, 0.46, 0.4, 0.12, 0.2, 'LogLight', latao)


def armacaoBarraca(p, toldo_, faixa, texto_):
    w, d = 2.5, 1.5
    for sx in (-1, 1):
        for z, y in ((-0.7, 2.5), (0.62, 2.18)): cx(p, sx * 1.18 - 0.04, 0, z - 0.04, sx * 1.18 + 0.04, y, z + 0.04, 'WoodDark', 0.008)
        ripa(p, (sx * 1.18, 2.47, -0.72), (sx * 1.18, 2.15, 0.66), 0.06, 0.08, 'WoodDark', 0)
        ripa(p, (sx * 1.18, 1.72, 0.6), (sx * 0.86, 2.13, 0.6), 0.05, 0.05, 'WoodDark', 0)
    for z, y in ((-0.7, 2.44), (0.62, 2.12)): cx(p, -1.22, y - 0.05, z - 0.035, 1.22, y + 0.05, z + 0.035, 'WoodDark', 0)
    n = 10
    for q in range(n):
        x0, x1 = -1.28 + 2.56 * q / n, -1.28 + 2.56 * (q + 1) / n
        cor = toldo_ if q % 2 == 0 else 'EyeWhite'
        p.folha([[(x0, y, z), (x1, y, z)] for y, z in ((2.56, -0.78), (2.45, -0.3), (2.34, 0.2), (2.24, 0.74), (2.06, 0.77))], cor, 0.012, liso=False)
    cx(p, -1.2, 0.12, 0.5, 1.2, 0.86, 0.56, faixa, 0)
    for q in range(7): cx(p, -1.2 + q * 0.386, 0.1, 0.545, -1.115 + q * 0.386, 0.88, 0.575, 'WoodDark', 0)
    for y in (0.08, 0.8): cx(p, -1.2, y, 0.55, 1.2, y + 0.08, 0.585, 'WoodDark', 0)
    for sx in (-1, 1): cx(p, sx * 1.17 - 0.03, 0.12, -0.12, sx * 1.17 + 0.03, 0.86, 0.5, faixa, 0)
    cx(p, -1.24, 0.88, -0.16, 1.24, 0.94, 0.62, 'WoodLight', 0.012)
    macio(p, -0.8, 1.72, 0.72, 0.8, 1.97, 0.755, 'WoodDark', 0.02, 0.006, 2, 1, 'z')
    for sx in (-1, 1): cx(p, sx * 0.6 - 0.02, 1.9, 0.66, sx * 0.6 + 0.02, 2.2, 0.72, 'WoodDark', 0)
    letreiro(p, texto_, (0, 1.845, 0.758), 0.15, 'BlossomYellow', em='d', largura=1.4)
    p.cano([(0, 2.36, 0.12), (0, 1.98, 0.12)], 0.007, ferro, 4)
    tor(p, [(0.02, 1.98), (0.1, 1.94), (0.11, 1.92), (0.02, 1.95)], ferro, 10, (0, 0, 0.12)), tor(p, [(0.02, 1.95), (0.045, 1.9), (0.02, 1.85)], 'TorchGlow', 8, (0, 0, 0.12), em='g')


barracaSolido = [(-1.24, 0, -0.16, 1.24, 0.94, 0.62), (-1.23, 0, -0.75, -1.13, 2.4, -0.65), (1.13, 0, -0.75, 1.23, 2.4, -0.65)]
barracaOp = dict(centra='', frente=0.9, tampos=[(0.94, -1.1, 1.1, 0.42, 0.58)], solido=barracaSolido, luz=(0, 1.8, 0.2), brilho=('TorchGlow', 5.0, 1.1))


@fino('tcm_barraca_queijo', 2.60, 1.60, 2.58, 'barraca de queijo e embutido; freguês em +z, vendedor em -z', **barracaOp)
def barracaQueijo(p, rng, i):
    armacaoBarraca(p, 'BlossomYellow', 'PineMid', 'QUEIJOS')
    for q, (x, z, r, c) in enumerate(((-0.95, 0.24, 0.17, 'ScorpionAmber'), (-0.55, 0.26, 0.19, 'CrabRed'), (-0.12, 0.22, 0.16, 'Hay'), (0.28, 0.27, 0.18, 'ScorpionAmber'), (-0.78, -0.02, 0.14, 'CharFur'), (-0.34, -0.03, 0.14, 'Hay'))):
        fm.queijoDe(p, x, 0.94, z, r, 0.1, 'Hay', c, 50 if q % 2 else 8, 160 + q * 30, furos=q % 2 == 1)
        if q in (0, 3): fm.queijoDe(p, x + 0.01, 1.045, z, r * 0.8, 0.09, 'BlossomYellow', 'Hay', 70, 200)
    cx(p, 0.6, 0.94, 0.02, 1.1, 0.965, 0.42, 'LogLight', 0.008)
    for q in range(3): fm.linguica(p, (0.66 + q * 0.16, 0.985, 0.1), (0.68 + q * 0.16, 0.985, 0.38), 1, 0.028)
    for q in range(4): fm.linguica(p, (-0.95 + q * 0.5, 2.3, -0.1), (-0.65 + q * 0.5, 2.3, -0.1), 4, 0.03, cai=0.32)
    for x in (-0.55, 0.55): fm.pernil(p, x, 2.36, -0.42, 0.95)
    p.cano([(-1.18, 2.35, -0.1), (1.18, 2.35, -0.1)], 0.014, ferro, 5), p.cano([(-1.18, 2.41, -0.42), (1.18, 2.41, -0.42)], 0.014, ferro, 5)


def casaco(p, x, y, z, cor, gola, giro=0, comp=0.86):
    with p.frame(x, y, z, giro):
        p.cano([(0, 0.17, 0), (0, 0.1, 0.0), (0, 0.045, 0)], 0.007, ferro, 5)
        linhas = [[(u * w, h, v * d) for u, v in quinas(1, 1, 0.45, 3)] for h, w, d in ((-comp, 0.56, 0.2), (-comp + 0.02, 0.58, 0.22), (-comp * 0.55, 0.48, 0.18), (-0.24, 0.5, 0.19), (-0.06, 0.44, 0.16), (0.02, 0.2, 0.12))]
        p.aneis(linhas, cor, liso=True)
        aro(p, (0, 0.0, 0.0), 0.1, 0.05, gola, 'y', 12, 6, ex=1.2)
        for s in (-1, 1):
            p.cano([(s * 0.2, -0.05, 0), (s * 0.29, -0.24, 0.02), (s * 0.31, -comp * 0.68, 0.05)], [0.075, 0.075, 0.06], cor, 8)
            aro(p, (s * 0.31, -comp * 0.68, 0.05), 0.055, 0.028, gola, 'y', 10, 5)
        aro(p, (0, -comp + 0.01, 0), 0.2, 0.032, gola, 'y', 14, 5, ex=1.4, achata=1.0)
        for q in range(4): tor(p, [(0.017, 0), (0.012, 0.012)], latao, 6, (0.02, -0.16 - q * 0.15, 0.095 + 0.004 * q), 'z', em='d')


@fino('tcm_barraca_casaco', 2.60, 1.60, 2.58, 'barraca de casaco, gorro e luva; freguês em +z, vendedor em -z', **barracaOp)
def barracaCasaco(p, rng, i):
    armacaoBarraca(p, 'CrabRed', 'LabTeal', 'CASACOS')
    p.cano([(-1.18, 2.33, -0.3), (1.18, 2.33, -0.3)], 0.016, ferro, 6)
    for q, (cor, gola) in enumerate((('CrabRed', 'CharFur'), ('PineMid', 'EyeWhite'), ('Leather', 'CharFur'))): casaco(p, -0.76 + q * 0.76, 2.16, -0.3, cor, gola, (-6, 5, -3)[q])
    for q, c in enumerate(('CrabRed', 'BossReserved07', 'BlossomYellow', 'PineMid')):
        x = -0.98 + q * 0.27
        tor(p, [(0.09, 0.94), (0.1, 0.95), (0.1, 1.0), (0.088, 1.01), (0.08, 1.07), (0.04, 1.12), (0.01, 1.13)], lambda k, n, c=c: 'EyeWhite' if k < 3 else c, 12, (x, 0, 0.28)), p.bola((x, 1.145, 0.28), 0.035, 'EyeWhite', 1)
    for q in range(3):
        for k in range(4): macio(p, 0.18 + q * 0.31, 0.94 + k * 0.045, 0.06, 0.44 + q * 0.31, 0.982 + k * 0.045, 0.38, ('IceDark', 'CrabShell', 'CharFur', 'PineMid', 'Leather')[(q * 2 + k) % 5], 0.03, 0.018, 2, 1)


@fino('tcm_barraca_ferramenta', 2.60, 1.60, 2.58, 'barraca de ferramenta, lampião e corda; freguês em +z, vendedor em -z', **barracaOp)
def barracaFerramenta(p, rng, i):
    armacaoBarraca(p, 'PineMid', 'HullRed', 'FERRAGENS')
    cx(p, -1.14, 1.2, -0.72, 1.14, 2.36, -0.68, 'LogLight', 0)
    for q in range(5):
        x = -0.9 + q * 0.45
        with p.frame(x, 1.32, -0.655, 0, 0, (0, 8, -6, 0, 5)[q]):
            macio(p, -0.02, 0, -0.018, 0.02, 0.62, 0.018, 'WoodLight', 0.014, 0.004, 2, 1)
            if q % 3 == 0: cx(p, -0.14, 0.56, -0.02, 0.1, 0.66, 0.02, 'SteelGrayLight', 0.008)
            elif q % 3 == 1: p.prisma([(-0.02, 0.5), (0.02, 0.5), (0.16, 0.42), (0.17, 0.68), (0.02, 0.62), (-0.02, 0.62)], 'z', -0.012, 0.012, 'SteelGrayLight')
            else:
                for s in range(3): cx(p, -0.09 + s * 0.075, 0.6, -0.01, -0.06 + s * 0.075, 0.78, 0.01, 'SteelGrayDark', 0)
                cx(p, -0.09, 0.58, -0.012, 0.09, 0.61, 0.012, 'SteelGrayDark', 0)
    for x in (-0.95, -0.62):
        tor(p, [(0.075, 0.94), (0.08, 0.99), (0.04, 1.01), (0.035, 1.03)], 'HullRed', 12, (x, 0, 0.25)), tor(p, [(0.04, 1.03), (0.055, 1.09), (0.04, 1.16)], 'GlacierIce', 12, (x, 0, 0.25), em='v')
        tor(p, [(0.012, 1.04), (0.02, 1.08), (0.004, 1.13)], 'TorchGlow', 8, (x, 0, 0.25), em='g'), tor(p, [(0.05, 1.16), (0.045, 1.19), (0.02, 1.22)], 'HullRed', 12, (x, 0, 0.25)), aro(p, (x, 1.19, 0.25), 0.07, 0.005, ferro, 'z', 12, 4, de=0, ate=180)
    for k in range(4): aro(p, (-0.18, 0.965 + k * 0.045, 0.22), 0.13 - k * 0.006, 0.024, 'Rope', 'y', 16, 5)
    for q in range(3):
        cx(p, 0.12 + q * 0.33, 0.94, 0.08, 0.41 + q * 0.33, 0.955, 0.44, 'WoodDark', 0)
        for a, b in ((0.12, 0.135), (0.395, 0.41)): cx(p, a + q * 0.33, 0.955, 0.08, b + q * 0.33, 1.03, 0.44, 'WoodDark', 0)
        for a, b in ((0.08, 0.095), (0.425, 0.44)): cx(p, 0.12 + q * 0.33, 0.955, a, 0.41 + q * 0.33, 1.03, b, 'WoodDark', 0)
        for k in range(8): p.cano([(0.16 + q * 0.33 + rng.uniform(0, 0.2), 0.985, 0.12 + rng.uniform(0, 0.12)), (0.16 + q * 0.33 + rng.uniform(0, 0.2), 0.995, 0.28 + rng.uniform(0, 0.12))], 0.009, ('SteelGrayLight', latao, 'SteelGrayDark')[q], 5)


@fino('tcm_esquis', 1.50, 0.42, 2.02, 'cavalete com três pares de esqui, bastões e botas embaixo', centra='', frente=0.5, variantes=2)
def esquis(p, rng, i):
    for s in (-1, 1): cx(p, s * 0.7 - 0.03, 0, -0.18, s * 0.7 + 0.03, 1.3, -0.12, 'WoodDark', 0.008), cx(p, s * 0.7 - 0.03, 0, -0.18, s * 0.7 + 0.03, 0.06, 0.2, 'WoodDark', 0.008)
    for y in (0.42, 1.2): cx(p, -0.7, y, -0.175, 0.7, y + 0.08, -0.125, 'WoodLight', 0.008)
    cx(p, -0.72, 0.06, -0.16, 0.72, 0.1, 0.2, 'WoodLight', 0.008)
    for q, c in enumerate((('CrabRed', 'BlossomYellow', 'BossReserved07'), ('PineMid', 'EyeWhite', 'JumpOrange'))[i]):
        for k in range(2):
            x = -0.5 + q * 0.42 + k * 0.1
            p.folha([[(x - 0.04, y, z), (x + 0.04, y, z)] for y, z in ((0.1, -0.02), (0.7, -0.075), (1.3, -0.1), (1.8, -0.1), (1.93, -0.07), (1.99, -0.02))], c, 0.018)
            cx(p, x - 0.036, 0.8, -0.075, x + 0.036, 1.0, -0.03, 'SteelGrayDark', 0.006)
        x = -0.27 + q * 0.42
        p.cano([(x, 0.1, 0.0), (x, 1.32, -0.1)], 0.01, 'SteelGrayLight', 6), tor(p, [(0.016, 1.3), (0.018, 1.45), (0.01, 1.46)], ferro, 7, (x, 0, -0.105)), aro(p, (x, 0.2, -0.01), 0.045, 0.006, ferro, 'y', 10, 4)
        if q < 3:
            for k in range(2):
                bx = -0.52 + q * 0.42 + k * 0.13
                macio(p, bx - 0.05, 0.1, 0.02, bx + 0.05, 0.19, 0.2, 'Leather', 0.035, 0.03, 2, 2), macio(p, bx - 0.046, 0.14, 0.0, bx + 0.046, 0.33, 0.1, 'Leather', 0.03, 0.02, 2, 2)


@fino('tcm_porta_falsa', 1.72, 1.52, 2.62, 'porta escondida aberta atrás do cartaz do filme; moldura para vão de 1,4 m, folha aberta do lado -x', onde='parede', centra='', solido=[(-0.86, 0, -0.02, -0.72, 2.6, 1.42)])
def portaFalsa(p, rng, i):
    for s in (-1, 1): cx(p, s * 0.79 - 0.07, 0, 0, s * 0.79 + 0.07, 2.62, 0.07, 'WoodDark', 0.01)
    cx(p, -0.72, 2.5, 0, 0.72, 2.62, 0.07, 'WoodDark', 0.01)
    with p.frame(-0.74, 0, 0.05, -87):
        cx(p, 0.0, 0.02, -0.05, 1.36, 2.46, 0.01, 'WoodDark', 0.008)
        with p.frame(0.68, 0, -0.05, 180):
            for a0, b0, a1, b1 in ((-0.56, 0.7, 0.56, 0.78), (-0.56, 2.24, 0.56, 2.32), (-0.56, 0.78, -0.48, 2.24), (0.48, 0.78, 0.56, 2.24)): cx(p, a0, b0, 0, a1, b1, 0.045, latao, 0.01)
            t = Pintura(p, -0.48, 0.78, 0.48, 2.24, 0.008)
            t.faixas(0, 1, ('BossReserved02', 'BossReserved05', 'BossReserved07', 'IceDark'))
            t.pol([(0, 0), (0, 0.42), (0.22, 0.66), (0.36, 0.5), (0.6, 0.82), (0.82, 0.5), (1, 0.62), (1, 0)], 'EyeWhite')
            t.pol([(0, 0), (0, 0.3), (0.25, 0.4), (0.55, 0.24), (1, 0.36), (1, 0)], 'BossReserved02')
            t.bola(0.78, 0.84, 0.08, 'BlossomYellow')
            letreiro(p, 'A NEVE', (0, 1.16, 0.016), 0.16, 'BlossomYellow', em='d', largura=0.8), letreiro(p, 'NÃO CONTA', (0, 0.96, 0.016), 0.12, 'EyeWhite', em='d', largura=0.8)
        for y in (0.4, 1.24, 2.1): tor(p, [(0.018, y - 0.07), (0.018, y + 0.07)], latao, 8, (0.0, 0, 0.0))
        for y in (0.3, 1.2, 2.1): cx(p, 0.05, y, 0.01, 1.31, y + 0.1, 0.035, 'WoodLight', 0)
        cx(p, 1.16, 1.02, 0.01, 1.24, 1.18, 0.06, latao, 0.01)


@fino('tcm_baleiro', 1.70, 0.72, 1.42, 'balcão de bala e pipoca do cinema, vitrine acesa; freguês em +z', centra='', frente=0.9, tampos=[(1.02, -0.8, -0.3, -0.25, 0.25)], solido=[(-0.85, 0, -0.35, 0.85, 1.04, 0.35)], luz=(0, 0.8, 0.45), brilho=('TorchGlow', 4.0, 0.9))
def baleiro(p, rng, i):
    cx(p, -0.84, 0, -0.32, 0.84, 0.42, 0.32, 'WoodDark', 0.012)
    for q in range(4): almofadaPorta(p, -0.78 + q * 0.4, 0.08, -0.42 + q * 0.4, 0.36, 0.321, 0.018, 'WoodLight')
    cx(p, -0.84, 0.42, -0.33, 0.84, 0.47, 0.34, latao, 0.008)
    for x in (-0.825, 0.825): cx(p, x - 0.015, 0.47, -0.32, x + 0.015, 0.98, 0.33, latao, 0)
    cx(p, -0.84, 0.47, -0.33, 0.84, 0.98, -0.31, 'WoodDark', 0)
    p.v.face([(0.81, 0.47, 0.325), (-0.81, 0.47, 0.325), (-0.81, 0.98, 0.325), (0.81, 0.98, 0.325)][::-1], 'Glass')
    p.v.face([(0.81, 0.47, 0.318), (-0.81, 0.47, 0.318), (-0.81, 0.98, 0.318), (0.81, 0.98, 0.318)], 'Glass')
    cx(p, -0.86, 0.98, -0.35, 0.86, 1.03, 0.35, 'WoodDark', 0.012)
    cx(p, -0.8, 0.945, 0.2, 0.8, 0.965, 0.24, 'TorchGlow', 0, 'g')
    cx(p, -0.81, 0.7, -0.3, 0.81, 0.715, 0.1, 'GlacierIce', 0)
    cores = ('CrabRed', 'BlossomYellow', 'BossReserved07', 'PineMid', 'JumpOrange', 'EyeWhite')
    for y, z, n in ((0.47, 0.12, 9), (0.715, -0.12, 9)):
        for q in range(n): cx(p, -0.74 + q * 0.17, y, z - 0.05, -0.62 + q * 0.17, y + 0.1 + 0.03 * (q % 3), z + 0.05, cores[(q * 2 + int(y * 10)) % 6], 0.006)
    for q in range(3):
        tor(p, [(0.075, 1.03), (0.085, 1.05), (0.085, 1.22), (0.06, 1.25), (0.06, 1.27)], 'GlacierIce', 12, (0.1 + q * 0.25, 0, -0.05), em='v'), tor(p, [(0.065, 1.27), (0.065, 1.31), (0.02, 1.33), (0.02, 1.35)], latao, 12, (0.1 + q * 0.25, 0, -0.05))
        for k in range(9): p.bola((0.1 + q * 0.25 + 0.045 * math.cos(k * 2.4), 1.06 + k * 0.014, -0.05 + 0.045 * math.sin(k * 2.4)), 0.026, cores[(q * 2 + k % 2) % 6], 0)


@fino('tcm_penteadeira', 1.70, 0.62, 2.02, 'penteadeira de camarim com lâmpadas em volta do espelho; artista em +z', centra='', frente=0.8, tampos=[(0.78, -0.75, 0.75, 0.0, 0.25)], solido=[(-0.85, 0, -0.3, 0.85, 0.8, 0.3)], luz=(0, 1.4, 0.4), brilho=('TorchGlow', 4.5, 1.1), variantes=2)
def penteadeira(p, rng, i):
    for s in (-1, 1):
        cx(p, s * 0.6 - 0.22, 0.06, -0.27, s * 0.6 + 0.22, 0.74, 0.27, 'CharFur', 0.012)
        for q in range(3): cx(p, s * 0.6 - 0.19, 0.1 + q * 0.21, 0.265, s * 0.6 + 0.19, 0.28 + q * 0.21, 0.285, 'EyeWhite', 0.008), p.bola((s * 0.6, 0.19 + q * 0.21, 0.295), 0.014, latao, 1)
    macio(p, -0.85, 0.74, -0.3, 0.85, 0.78, 0.31, 'WoodLight', 0.03, 0.012, 2, 1)
    cx(p, -0.66, 0.86, -0.29, 0.66, 1.98, -0.24, 'CrabShell', 0.015), cx(p, -0.6, 0.78, -0.28, -0.5, 0.87, -0.25, 'WoodDark', 0), cx(p, 0.5, 0.78, -0.28, 0.6, 0.87, -0.25, 'WoodDark', 0)
    p.k.face([(-0.52, 1.0, -0.238), (0.52, 1.0, -0.238), (0.52, 1.84, -0.238), (-0.52, 1.84, -0.238)], 'GlacierIce')
    p.d.face([(-0.4, 1.05, -0.234), (-0.2, 1.05, -0.234), (0.25, 1.8, -0.234), (0.05, 1.8, -0.234)], 'Frost')
    for q in range(6):
        for x in (-0.59, 0.59): p.bola((x, 0.96 + q * 0.185, -0.215), 0.036, 'TorchGlow', 1, 'g')
    for q in range(5): p.bola((-0.4 + q * 0.2, 1.91, -0.215), 0.036, 'TorchGlow', 1, 'g')
    for q in range(4): tor(p, [(0.03, 0.78), (0.032, 0.86 + 0.02 * (q % 2)), (0.012, 0.88), (0.012, 0.91)], ('CrabRed', 'EyeWhite', 'BossReserved07', 'BlossomYellow')[q], 9, (-0.7 + q * 0.09, 0, 0.0 + 0.05 * (q % 2)))
    tor(p, [(0.09, 0.78), (0.085, 0.82), (0.02, 0.84), (0.02, 0.98)], 'Leather', 12, (0.62, 0, 0.0)), p.bola((0.62, 1.03, 0.0), 0.1, ('BlossomYellow', 'BarkDark')[i], 2, treme=0.12)


@fino('tcm_letreiro_hotel', 9.90, 0.50, 1.50, 'letreiro de telhado HOTEL ALPINO, dos dois lados, com a última letra caída', centra='', frente=0.0, fora=True, solido=[(-4.9, 0, -0.15, 4.9, 1.4, 0.15)], luz=(0, 0.7, 0.9), brilho=('Fire', 16.0, 2.2))
def letreiroHotel(p, rng, i):
    for y in (0.1, 1.24): cx(p, -4.9, y, -0.05, 4.9, y + 0.07, 0.05, ferro, 0)
    for q in range(9): cx(p, -4.85 + q * 1.2, 0, -0.045, -4.78 + q * 1.2, 1.31, 0.045, ferro, 0)
    macio(p, -4.86, 0.13, -0.045, 4.86, 1.28, 0.045, 'BossReserved04', 0.05, 0.01, 2, 1, 'z')
    for q, letra in enumerate('HOTEL ALPINO'):
        if letra == ' ': continue
        apagada = q == 11
        for lado in (0, 180):
            with p.frame(0, 0, 0, lado), p.frame(4.4 - q * 0.8, 0.71, 0, 0, 0, 17 if apagada else 0): letreiro(p, letra, (0, -0.07 if apagada else 0, 0.14), 1.02, 'CrabShell' if apagada else 'HotSpark', 'CrabRed', 0.095, 'k' if apagada else 'g', largura=0.74, gordo=0.02)


@fino('tcm_letreiro_cine', 1.30, 1.62, 6.40, 'letreiro em pé do cinema, aceso dos dois lados; preso à parede em -z', onde='parede', centra='', solido=[(-0.2, 0, 0, 0.2, 6.3, 1.55)], fora=True, luz=(0, 3.2, 1.9), brilho=('TorchGlow', 14.0, 2.0))
def letreiroCine(p, rng, i):
    cont = [(0.3, 0.3), (1.3, 0.3), (1.5, 0.5), (1.5, 5.6), (0.9, 6.35), (0.3, 5.6)]
    p.prisma(cont, 'x', -0.15, 0.15, 'LabTeal')
    for s in (-1, 1):
        with p.frame(0, 0, 0.9, 90 * s):
            for q, letra in enumerate('CINE'): letreiro(p, letra, (0, 5.0 - q * 1.25, 0.2), 1.0, 'TorchGlow', 'CrabRed', 0.05, largura=0.8, gordo=0.02)
            n = 0
            for a, c in zip(cont, cont[1:] + cont[:1]):
                a, c = Vector((-(a[0] - 0.9) * s, a[1], 0)), Vector((-(c[0] - 0.9) * s, c[1], 0))
                m = max(1, round((c - a).length / 0.28))
                for k in range(m):
                    v = a.lerp(c, k / m)
                    v = v + (Vector((0, 3.2, 0)) - v).normalized() * 0.07
                    p.bola((v.x, v.y, 0.165), 0.04, 'HotSpark' if n % 2 else 'EyeWhite', 0, 'g')
                    n += 1
    for y in (0.9, 3.0, 5.1): cx(p, -0.04, y, 0, 0.04, y + 0.12, 0.34, ferro, 0), cx(p, -0.12, y - 0.1, 0, 0.12, y + 0.22, 0.04, ferro, 0)


@fino('tcm_cortina', 1.56, 0.60, 6.60, 'pano de boca de veludo do palco, recolhido com cordão dourado', centra='', frente=0.0, solido=[(-0.72, 0, -0.16, 0.72, 6.5, 0.16)])
def cortinaPalco(p, rng, i):
    n = 30
    linhas = []
    for y, larg, amp in ((6.55, 1.1, 0.07), (5.2, 1.08, 0.1), (3.4, 0.98, 0.12), (2.1, 0.66, 0.11), (1.75, 0.56, 0.09), (1.4, 0.64, 0.11), (0.6, 0.9, 0.13), (0.02, 0.98, 0.14)):
        linhas.append([(-0.72 + larg * 1.31 * q / n, y, amp * math.sin(q * math.tau / 5.2) + 0.03 * math.sin(q * 1.3)) for q in range(n + 1)])
    p.folha(linhas, 'CastleBanner', 0.02)
    p.cano([(-0.75, 1.78, 0.0), (-0.6, 1.74, 0.17), (-0.35, 1.7, 0.18), (-0.04, 1.74, 0.12), (0.05, 1.76, 0.0), (-0.04, 1.74, -0.12), (-0.35, 1.7, -0.18), (-0.6, 1.74, -0.17)], 0.035, latao, 6, fechado=True)
    tor(p, [(0.03, 1.72), (0.05, 1.64), (0.045, 1.58), (0.075, 1.4), (0.07, 1.38)], latao, 10, (-0.35, 0, 0.23))


@fino('tcm_bobinas', 0.92, 0.62, 1.12, 'mesa de enrolar filme com duas bobinas', centra='', frente=0.6, tampos=[(0.78, -0.4, 0.4, 0.05, 0.25)], solido=[(-0.45, 0, -0.3, 0.45, 0.8, 0.3)])
def bobinas(p, rng, i):
    for sx in (-1, 1):
        for sz in (-1, 1): cx(p, sx * 0.4 - 0.025, 0, sz * 0.25 - 0.025, sx * 0.4 + 0.025, 0.74, sz * 0.25 + 0.025, 'SteelGrayDark', 0)
    cx(p, -0.45, 0.74, -0.3, 0.45, 0.78, 0.3, 'WoodLight', 0.01), cx(p, -0.4, 0.2, -0.24, 0.4, 0.23, 0.24, 'SteelGrayDark', 0)
    for s in (-1, 1):
        cx(p, s * 0.24 - 0.02, 0.78, -0.12, s * 0.24 + 0.02, 1.0, -0.08, 'SteelGrayDark', 0)
        for z in (-0.075, -0.01): tor(p, [(0.17, z), (0.17, z + 0.008)], 'SteelGrayLight', 20, (s * 0.24, 0.95, 0), 'z')
        tor(p, [(0.13 if s > 0 else 0.07, -0.067), (0.13 if s > 0 else 0.07, -0.01)], 'CharStrap', 18, (s * 0.24, 0.95, 0), 'z'), tor(p, [(0.03, -0.002), (0.02, 0.012)], 'CrabRed', 10, (s * 0.24, 0.95, 0), 'z')
    p.cano([(0.2, 1.08, -0.04), (0, 0.98, -0.04), (-0.2, 1.01, -0.04)], 0.005, 'CharStrap', 4)
    for q in range(3): tor(p, [(0.15, 0.23 + q * 0.06), (0.15, 0.28 + q * 0.06)], ('SteelGrayLight', latao, 'SteelGrayLight')[q], 18, (-0.15, 0, 0))
