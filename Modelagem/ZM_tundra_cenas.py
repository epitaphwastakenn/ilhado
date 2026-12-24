import math, random
from mathutils import Vector, noise
import ZM_molde
from ZM_molde import *
import ZM_props as px
import ZM_tundra_pecas as tz
import ZM_tundra_historias as th
from DEADZONE_base import spot
from ZM_tundra_moveis import usa, cartao_mao, lamp
from ZM_tundra_planta import n2, n1, t0, a1, a2


@peca
def quadro_queimado(p, rng, n=3, h=2.1):
    w, d = 0.8, 0.62
    x0 = -n * w / 2
    p.bloco(x0 + 0.02, 0, -d / 2 + 0.03, -x0 - 0.02, 0.1, d / 2 - 0.06, 'Black')
    for i in range(n):
        x, e = x0 + (i + 0.5) * w, 0.022
        for a, b, c, dd, f, g_ in ((-w / 2, 0.1, -d / 2, -w / 2 + e, h, d / 2), (w / 2 - e, 0.1, -d / 2, w / 2, h, d / 2), (-w / 2 + e, 0.1, -d / 2, w / 2 - e, h, -d / 2 + e), (-w / 2 + e, 0.1, -d / 2 + e, w / 2 - e, 0.12, d / 2), (-w / 2 + e, h - e, -d / 2 + e, w / 2 - e, h, d / 2)): p.bloco(x + a, b, c, x + dd, f, g_, 'Soot' if i % 2 else 'SlateDark')
        for q in range(3):
            xx, alto = x + (q - 1) * 0.2, rng.uniform(0.7, 1.7)
            p.barra((xx, 0.12, -0.12), (xx + rng.uniform(-0.05, 0.05), alto, -0.12), 0.045, 0.014, 'Rust')
            p.torno([(0.05, 0.12), (0.075, 0.16), (0.03, 0.12 + alto * 0.3)], 'Black', 6, (xx, 0, 0.02))
        giro = (-128, -64, -100)[i % 3]
        with p.frame(x - w / 2 + 0.012, 0.12, d / 2 + 0.014, giro):
            p.folha([[(0.0, 0.0, 0.0), (w * 0.5, 0.0, 0.0), (w - 0.04, 0.03, 0.05)], [(0.0, h * 0.45, 0.0), (w * 0.5, h * 0.45, 0.05), (w - 0.06, h * 0.45, 0.12)], [(0.0, h - 0.16, 0.0), (w * 0.5, h - 0.18, 0.02), (w - 0.1, h - 0.24, 0.1)]], 'Soot', 0.014, False)
    p.bloco(x0 - 0.03, h, -d / 2, -x0 + 0.03, h + 0.07, d / 2 + 0.03, 'Black', 0.012)
    p.solido(x0, 0, -d / 2, -x0, h + 0.07, d / 2)


@peca
def armario_tombado(p, rng, n=2, cor='SteelGrayLight', h=2.0):
    w, d = 0.8, 0.6
    x0 = -n * w / 2
    p.bloco(x0, 0.1, -d / 2, -x0, h, d / 2 - 0.03, cor)
    p.bloco(x0 + 0.03, 0.0, -d / 2 + 0.03, -x0 - 0.03, 0.1, d / 2 - 0.06, 'MetalDark')
    for i in range(n):
        x = x0 + (i + 0.5) * w
        p.bloco(x - w / 2 + 0.02, 0.14, d / 2 - 0.032, x + w / 2 - 0.02, h - 0.04, d / 2, cor)
        p.bloco(x - 0.25, 1.5, d / 2 - 0.004, x + 0.25, 1.8, d / 2 + 0.01, 'MetalDark')
        for q in range(3): p.bloco(x - 0.2, 0.32 + q * 0.07, d / 2 - 0.004, x + 0.2, 0.34 + q * 0.07, d / 2 + 0.01, 'MetalDark')
        p.bloco(x + w / 2 - 0.1, 0.85, d / 2 - 0.004, x + w / 2 - 0.07, 1.05, d / 2 + 0.03, 'MetalLight')
    p.solido(x0, 0, -d / 2, -x0, h, d / 2)
    p.tomba(0, -90, 0)


@peca
def quadro_arrancado(p, rng, cor='SteelGrayLight', h=2.1):
    w, d, e = 1.1, 0.62, 0.022
    for a, b, c, dd, f, g_ in ((-w / 2, 0.0, -d / 2, -w / 2 + e, h, d / 2), (w / 2 - e, 0.0, -d / 2, w / 2, h, d / 2), (-w / 2 + e, 0.0, -d / 2, w / 2 - e, h, -d / 2 + e), (-w / 2 + e, 0.0, -d / 2 + e, w / 2 - e, 0.05, d / 2), (-w / 2 + e, h - e, -d / 2 + e, w / 2 - e, h, d / 2)): p.bloco(a, b, c, dd, f, g_, cor)
    for q in range(4):
        y = 0.36 + q * 0.44
        p.bloco(-w / 2 + 0.05, y, -d / 2 + e, w / 2 - 0.05, y + 0.3, -d / 2 + 0.1, ('ClothBlack', 'KhakiDark')[q % 2])
        for k in range(5):
            x = -0.4 + k * 0.2
            aceso = rng.random() < 0.3
            p.bloco(x - 0.05, y + 0.08, -d / 2 + 0.098, x + 0.05, y + 0.22, -d / 2 + 0.15, 'MetalLight' if k % 2 else 'MetalDark')
            if aceso: p.bloco(x - 0.014, y + 0.24, -d / 2 + 0.098, x + 0.014, y + 0.268, -d / 2 + 0.112, 'HotSpark', em='g')
    cores = ('HullRed', 'ClothNavy', 'ClothBlack', 'MechaYellow', 'ClothBlack', 'PaintGreen', 'HullRed')
    for k in range(7):
        x = -0.36 + k * 0.12
        y = rng.uniform(0.9, 1.7)
        z = d / 2 + rng.uniform(0.12, 0.3)
        p.cano([(x, y, -d / 2 + 0.12), (x + 0.02, y + 0.03, d / 2 - 0.05), (x + rng.uniform(-0.06, 0.06), y * 0.5, z), (x + rng.uniform(-0.1, 0.1), 0.03, z + 0.1), (x + rng.uniform(-0.2, 0.2), 0.022, z + rng.uniform(0.3, 0.7))], rng.uniform(0.013, 0.02), cores[k], 5)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def porta_em_conserto(p, rng, cor='SteelGrayLight'):
    p.bloco(-0.62, 0.0, -0.26, 0.42, 0.03, 0.26, cor, 0.006)
    for q in range(3):
        p.torno([(0.066, 0.03), (0.06, 0.05)], 'ClothBlack', 10, (-0.42 + q * 0.2, 0, -0.1), tampas=(False, True))
        p.torno([(0.05, 0.05), (0.048, 0.052)], 'EyeWhite', 10, (-0.42 + q * 0.2, 0, -0.1), tampas=(False, True))
    p.bloco(0.12, 0.03, -0.14, 0.32, 0.1, 0.06, 'ClothBlack', 0.008)
    for q in range(3): p.cano([(0.2, 0.09, -0.04), (0.24 + q * 0.05, 0.15, 0.1), (0.36 + q * 0.08, 0.03, 0.2 + q * 0.02)], 0.009, ('HullRed', 'ClothNavy', 'MechaYellow')[q], 5)
    p.bloco(0.52, 0.0, -0.2, 0.55, 0.02, 0.12, 'HullRed', 0.0)
    p.bloco(0.6, 0.0, -0.16, 0.66, 0.016, 0.1, 'MetalLight', 0.0)
    p.torno([(0.09, 0.0), (0.09, 0.015)], 'MetalDark', 10, (0.76, 0, -0.16))
    p.cano([(0.76, 0.015, -0.16), (0.76, 0.34, -0.2), (0.68, 0.48, -0.08)], 0.011, 'MetalDark', 6)
    p.torno([(0.03, 0.5), (0.085, 0.42)], 'PaintGreen', 10, (0.66, 0, -0.05), tampas=(True, False))
    p.torno([(0.05, 0.415), (0.03, 0.44)], 'Flash', 8, (0.66, 0, -0.05), em='g')


@peca
def escora(p, rng, larg=2.72, h=2.4, cor='MechaYellow'):
    m = larg / 2
    for s in (-1, 1):
        p.bloco(s * m - 0.06 - s * 0.06, 0.0, -0.08, s * m + 0.06 - s * 0.06, h, 0.08, cor)
        p.bloco(s * (m - 0.09) - 0.1, 0.0, -0.13, s * (m - 0.09) + 0.1, 0.03, 0.13, 'MetalPlateDark')
        p.barra((s * (m - 0.1), h - 0.42, 0), (s * (m - 0.5), h - 0.02, 0), 0.08, 0.08, 'MetalPlateDark')
        p.solido(s * (m - 0.06) - 0.06, 0, -0.08, s * (m - 0.06) + 0.06, h, 0.08)
    p.bloco(-m, h, -0.09, m, h + 0.12, 0.09, cor)
    for i in range(5):
        x = -m + 0.3 + i * (larg - 0.6) / 4
        p.bloco(x - 0.05, h + 0.02, 0.088, x + 0.05, h + 0.1, 0.1, 'Black')


@peca
def fenda_acesa(p, rng, h=2.55, larg=0.46, cor='CoreBlue'):
    cor_ = cor
    alturas = [0.0]
    while alturas[-1] < h - 0.12: alturas.append(min(h, alturas[-1] + rng.uniform(0.13, 0.38)))
    n = len(alturas)
    meio, x = [], 0.0
    for y in alturas:
        meio.append((x, y))
        x = max(-0.3, min(0.3, x + rng.uniform(-0.17, 0.17)))
    boca = [larg * (0.16 + 1.0 * math.sin(math.pi * min(1.0, 0.12 + 0.86 * y / h)) ** 1.6) * rng.uniform(0.6, 1.25) / 2 for y in alturas]
    for (a, ya), (b, yb), ra, rb in zip(meio, meio[1:], boca, boca[1:]):
        p.face([(a - ra, ya, 0.01), (a + ra, ya, 0.01), (b + rb, yb, 0.01), (b - rb, yb, 0.01)], cor, em='g')
        p.face([(a - ra * 0.35, ya, 0.0165), (a + ra * 0.35, ya, 0.0165), (b + rb * 0.35, yb, 0.0165), (b - rb * 0.35, yb, 0.0165)], 'EyeWhite', em='g')
    for s in (-1, 1):
        for i, ((a, ya), (b, yb), ra, rb) in enumerate(zip(meio, meio[1:], boca, boca[1:])):
            fora = rng.uniform(0.12, 0.3)
            sai = rng.uniform(0.05, 0.13)
            ya_, yb_ = ya + 0.004, yb - 0.004
            pts = [(a + s * ra, ya_, 0.0), (b + s * rb, yb_, 0.0), (b + s * (rb + fora * 0.8), yb_, 0.0), (a + s * (ra + fora), ya_, 0.0), (a + s * (ra + 0.02), ya_, sai), (b + s * (rb + 0.02), yb_, sai * 0.8)]
            p.camada('k').hull(pts, ('Concrete', 'ConcreteDark', 'SteelGrayDark')[(i + (s > 0)) % 3])
    for i, s in ((n // 4, -1), (n // 2, 1), (n * 3 // 4, -1)):
        (x, y), r_ = meio[i], boca[i]
        pts = [(x + s * r_, y)]
        for q in range(3): pts.append((pts[-1][0] + s * rng.uniform(0.18, 0.34), pts[-1][1] + rng.uniform(-0.1, 0.24)))
        for q, ((a, ya), (b, yb)) in enumerate(zip(pts, pts[1:])):
            e, f = 0.034 - q * 0.011, 0.034 - (q + 1) * 0.011
            for cor, sobe, larga, em in (('Soot', 0.006, 2.4, 'k'), (cor_, 0.0125, 1.0, 'g')):
                quad = [(a, ya - e * larga, sobe), (b, yb - f * larga, sobe), (b, yb + f * larga, sobe), (a, ya + e * larga, sobe)]
                p.face(quad if s > 0 else quad[::-1], cor, em=em)


@peca
def gelo_da_queda(p, rng, w=2.7, h=2.86):
    n = 11
    for i in range(n):
        x = -w / 2 + (i + 0.5) * w / n
        perto = abs(x) < 0.48
        z = 0.1 + 0.1 * math.sin(i * 2.3)
        r = rng.uniform(0.13, 0.2)
        cor = ('GlacierIce', 'Ice', 'GlacierBlue')[i % 3]
        if perto: p.torno([(0.012, h - rng.uniform(1.3, 1.6)), (r * 0.5, h - 0.8), (r * 0.8, h - 0.3), (r * 1.2, h)], cor, 7, (x, 0, z), em='c')
        else: p.torno([(r * 2.0, 0.0), (r * 1.4, 0.22), (r * 0.85, 0.7), (r * 0.7, h * 0.55), (r * 0.9, h * 0.8), (r * 1.4, h)], cor, 8, (x, 0, z), em='c')
    for i, (x, z, r, a) in enumerate(((-0.62, 0.62, 0.34, 0.3), (0.72, 0.5, 0.36, 0.42), (-0.16, 0.95, 0.3, 0.2), (0.2, 0.66, 0.24, 0.24), (-1.0, 0.42, 0.4, 0.5), (1.08, 0.46, 0.36, 0.34))): p.bola((x, a * 0.32, z), (r, a, r * 0.9), ('Ice', 'GlacierIce')[i % 2], 1, em='c', liso=False, treme=0.14, seed=i + 2)
    p.solido(-w / 2, 0, 0, -0.55, h, 0.4)
    p.solido(0.55, 0, 0, w / 2, h, 0.4)


@peca
def lanterna(p, rng):
    p.torno([(0.03, -0.11), (0.03, 0.06), (0.046, 0.1), (0.046, 0.13)], 'MechaYellow', 9, (0, 0.05, 0), 'z')
    p.torno([(0.04, 0.129), (0.036, 0.136)], 'Flash', 9, (0, 0.05, 0), 'z', em='g')


@peca
def varal_de_luz(p, rng, l=7.2, n=7):
    linha = lambda t: (-l / 2 + l * t, -0.16 * abs(math.sin(math.pi * t * 3)), 0.0)
    p.cano([linha(i / 18) for i in range(19)], 0.009, 'ClothBlack', 4)
    for t in (0.0, 1 / 3, 2 / 3, 1.0): p.cano([(linha(t)[0], linha(t)[1], 0), (linha(t)[0], 0.694, 0)], 0.006, 'ClothBlack', 4)
    for i in range(n):
        x, y, z = linha((i + 0.5) / n)
        p.torno([(0.02, y - 0.06), (0.022, y)], 'ClothBlack', 6, (x, 0, 0))
        apagada = i in (2, 5)
        p.torno([(0.008, y - 0.15), (0.036, y - 0.11), (0.02, y - 0.06)], 'ClothGray' if apagada else 'HotSpark', 7, (x, 0, 0), em='k' if apagada else 'g')


@peca
def pano(p, rng, w=1.4, h=2.0, cor='ClothOlive', barra='KhakiDark'):
    n = 8
    onda = [0.05 * math.sin(i * 1.7) for i in range(n + 1)]
    linhas = [[(-w / 2 + w * i / n, y, onda[i] * (1.0 if y < h else 0.2)) for i in range(n + 1)] for y in (0.12, 0.3, h)]
    p.folha(linhas[1:], cor, 0.012, False)
    p.folha([linhas[0], [(x, y, z) for x, y, z in linhas[1]]], barra, 0.012, False)
    p.cano([(-w / 2 - 0.05, h + 0.02, 0), (w / 2 + 0.05, h + 0.02, 0)], 0.016, 'ClothKhaki', 5)


@peca
def mesa_do_radio(p, rng):
    p.bloco(-0.3, 0.0, -0.1, 0.02, 0.2, 0.1, 'WoodDark', 0.015)
    p.bloco(-0.27, 0.05, 0.098, -0.13, 0.17, 0.106, 'KhakiDark')
    p.bloco(-0.1, 0.1, 0.098, 0.0, 0.16, 0.106, 'HotSpark', em='g')
    for x in (-0.09, -0.02): p.torno([(0.014, 0.1), (0.012, 0.118)], 'Brass', 7, (x, 0.065, 0), 'z')
    p.cano([(-0.26, 0.2, -0.06), (-0.42, 0.62, -0.1)], 0.005, 'MetalLight', 4)
    for x, z, cor in ((0.14, 0.16, 'EyeWhite'), (0.24, -0.1, 'HullRed'), (-0.12, 0.24, 'EyeWhite')):
        p.torno([(0.034, 0.0), (0.036, 0.08), (0.03, 0.078), (0.028, 0.05)], cor, 9, (x, 0, z), tampas=(True, True))
    p.torno([(0.04, 0.0), (0.04, 0.05), (0.034, 0.09), (0.008, 0.095)], 'CharFur', 8, (0.32, 0, 0.2))
    p.soltos = True


def mostrador(p, x, y, z, r, valor, rotulo):
    lado = lambda v, q: (x - math.cos(math.radians(210 - 240 * v / 1000)) * r * q, y + math.sin(math.radians(210 - 240 * v / 1000)) * r * q)
    p.torno([(r + 0.05, 0.0), (r + 0.05, 0.07), (r, 0.085)], 'MetalPlateDark', 22, (x, y, z), 'z', (False, False))
    p.disco((x, y, z + 0.062), r + 0.006, 'EyeWhite', 22)
    for i in range(11):
        a, b = lado(i * 100, 0.84), lado(i * 100, 0.96)
        p.barra((*a, z + 0.066), (*b, z + 0.066), 0.012 if i % 5 else 0.024, 0.006, 'HullRed' if i > 8 else 'Black')
    for v in (0, 500, 1000): p.texto(str(v), (*lado(v, 0.64), z + 0.066), r * 0.13, 'Black')
    a, b = lado(valor, -0.18), lado(valor, 0.78)
    p.barra((*a, z + 0.077), (*b, z + 0.077), 0.026, 0.008, 'HullRed')
    p.torno([(0.035, 0.066), (0.03, 0.09)], 'Black', 9, (x, y, z), 'z', (False, True))
    p.texto(rotulo, (x, y + r * 0.26, z + 0.066), r * 0.15, 'Black')
    p.texto('MW', (x, y - r * 0.36, z + 0.066), r * 0.12, 'Black')


@peca
def medidores(p, rng):
    p.bloco(-1.2, 0.95, 0.0, 1.2, 2.1, 0.05, 'PlasterMint', 0.012)
    for x in (-1.1, 1.1):
        for y in (1.05, 2.0): p.torno([(0.022, 0.05), (0.016, 0.062)], 'MetalLight', 6, (x, y, 0), 'z', (False, True))
    mostrador(p, 0.56, 1.52, 0.05, 0.4, 900, 'GERAÇÃO')
    mostrador(p, -0.56, 1.52, 0.05, 0.4, 4, 'CIDADE')
    for x in (-0.56, 0.56):
        p.cano([(x, 0.95, 0.03), (x, 0.4, 0.03)], 0.02, 'MetalPlate', 7)
        p.bloco(x - 0.09, 0.24, 0.0, x + 0.09, 0.42, 0.07, 'MetalPlateDark', 0.008)


@peca
def medidor_velho(p, rng):
    with p.frame(0, 0, 0, 24, -90): mostrador(p, 0, 0, 0, 0.3, 900, 'GERAÇÃO')
    p.soltos = True


@peca
def cafe_e_ferramentas(p, rng):
    p.torno([(0.055, 0.0), (0.055, 0.22), (0.04, 0.25), (0.04, 0.29)], 'ClothBlue', 10, (0, 0, 0))
    for x, z in ((0.17, 0.08), (0.2, -0.09)): p.torno([(0.036, 0.0), (0.034, 0.085)], 'EyeWhite', 9, (x, 0, z))
    p.soltos = True


@peca
def caixa_de_ferramentas(p, rng):
    p.bloco(-0.24, 0.0, -0.11, 0.24, 0.03, 0.11, 'HullRed')
    for a in ((-0.24, 0.03, -0.11, 0.24, 0.17, -0.095), (-0.24, 0.03, 0.095, 0.24, 0.17, 0.11), (-0.24, 0.03, -0.095, -0.225, 0.17, 0.095), (0.225, 0.03, -0.095, 0.24, 0.17, 0.095)): p.bloco(*a, 'HullRed')
    p.cano([(-0.232, 0.17, 0), (-0.232, 0.27, 0), (0.232, 0.27, 0), (0.232, 0.17, 0)], 0.011, 'MetalDark', 5)
    for i in range(4): p.barra((-0.18 + i * 0.1, 0.035, -0.05 + 0.03 * (i % 3)), (-0.12 + i * 0.1, 0.2, 0.0), 0.02, 0.02, ('MetalLight', 'WoodLight', 'ClothBlack', 'MetalPlate')[i])


@peca
def pilha_de_folhas(p, rng):
    for i in range(6): p.caixa((rng.uniform(-0.012, 0.012), 0.008 + i * 0.016, rng.uniform(-0.012, 0.012)), (0.21, 0.0155, 0.29), 'Paper' if i % 2 else 'EyeWhite', 0, (rng.uniform(-9, 9), 0, 0))
    p.barra((0.17, 0.008, -0.1), (0.2, 0.008, 0.05), 0.012, 0.012, 'ClothNavy')
    p.soltos = True


def alvo(tag='k'): return ZM_molde.alvo[tag]


def feixe(pontos, n=5, semente=1, r=0.022, abre=0.06):
    rng = random.Random(semente)
    cores = ('ClothBlack', 'Rubber', 'HullRed', 'ClothNavy', 'ClothBlack', 'KhakiDark')
    for i in range(n):
        pts = []
        for j, q in enumerate(pontos):
            a, b = Vector(pontos[max(0, j - 1)]), Vector(pontos[min(len(pontos) - 1, j + 1)])
            u = Vector((b.z - a.z, 0, a.x - b.x)).normalized()
            pts.append(Vector(q) + u * ((i - (n - 1) / 2) * abre + rng.uniform(-0.006, 0.006)) + Vector((0, 0.003 * i, 0)))
        alvo().path(pts, r * rng.uniform(0.7, 1.1), 5, cores[i % 6])


def canto_de_teto(x, lado, y0, y1, z0, z1, larg, cor):
    k = alvo()
    k.hull([(q[0], q[1], z) for q in ((x + lado * 0.03, y0), (x + lado * 0.03, y1 + 0.03), (x - lado * larg, y1 + 0.03)) for z in (z0, z1)], cor, solid=False)


def dreno():
    y = n2
    usa('dreno', 'cena')
    for z0, z1 in ((-17.76, -15.75), (-13.85, -10.42), (-7.18, -3.86)): canto_de_teto(-12.0, -1, y + 2.12, y + 2.9, z0, z1, 0.72, 'SteelGrayDark')
    for z0, z1 in ((-17.76, -14.15), (-11.85, -6.55)): canto_de_teto(-9.0, 1, y + 2.12, y + 2.9, z0, z1, 0.72, 'SteelGrayDark')
    gelo_da_queda(-10.5, y, -17.78, 0, 1)
    for i, (x, z, giro, r) in enumerate(((-10.6, -15.0, 20, 1.15), (-10.4, -12.2, 95, 1.2), (-10.7, -9.0, 60, 1.25), (-10.4, -6.0, 10, 1.15))): tz.poca(x, y + 0.002, z, giro, 40 + i, r=r, cor=('Ice', 'GlacierIce')[i % 2], borda='GlacierBlue')
    for i, (x, z) in enumerate(((-10.6, -13.4), (-10.3, -10.4), (-10.6, -7.4), (-10.4, -5.6))): tz.pingentes(x, y + 2.89, z, 90 * (i % 2) + 12, 60 + i, l=1.5, n=8, maior=0.62)
    usa('dreno')
    f = encosta(px.esqueleto, -10.6, y, -17.62, 0, 28, pose='encostado', roupa='jaleco')
    cartao_mao(f, y, 0)
    lanterna(-10.98, y, -16.92, 205, 1)
    spot('luz', -10.7, y + 0.75, -16.7, 6, (6.5, 2.6, 0.5), 'Flash')
    spot('luz', -10.5, y + 1.7, -8.6, 14, (8, 1.9, 0.7), 'GhostBlue')


def anel():
    y = n1
    usa('anel', 'cena')
    for i, z in enumerate((-11.3, -14.9, -22.5)): escora(9.6, y, z, 0, i)
    for i, z in enumerate((-12.2, -18.4, -21.6)): escora(-9.6, y, z, 0, 4 + i)
    encosta(fenda_acesa, -4.4, y, -23.7, 180, 3, folga=0.0)
    encosta(fenda_acesa, -8.2, y, -20.0, 270, 5, folga=0.0, larg=0.24)
    k, g = alvo('k'), alvo('g')
    pts = [(-4.4, -23.82), (-4.05, -24.3), (-4.5, -24.8), (-3.8, -25.3), (-4.1, -25.9), (-3.5, -26.3)]
    for i, (a, b) in enumerate(zip(pts, pts[1:])):
        u = Vector((b[1] - a[1], 0, a[0] - b[0])).normalized()
        for cor, l, sobe, em in (('Soot', 0.2 - i * 0.02, 0.006, k), ('CoreBlue', 0.09 - i * 0.013, 0.012, g)):
            quad = [Vector((a[0], y + sobe, a[1])) + u * l, Vector((b[0], y + sobe, b[1])) + u * l, Vector((b[0], y + sobe, b[1])) - u * l, Vector((a[0], y + sobe, a[1])) - u * l]
            f = em.face(quad, cor)
            f.normal_update()
            if f.normal.y < 0: f.normal_flip()
    for x0, x1, pe, topo, sobe in ((-0.6, 1.5, -25.25, -26.42, 2.72), (1.62, 3.9, -25.4, -26.44, 2.3)):
        k.hull([(x, yy, z) for x, puxa in ((x0, 0.0), (x1, 0.14)) for yy, z in ((y - 0.02, pe + puxa), (y - 0.02, pe - 0.24 + puxa), (y + sobe, topo), (y + sobe, topo - 0.05 + 0.0), (y + sobe - 0.12, topo + 0.2))], 'Concrete' if x0 < 0 else 'ConcreteDark', solid=True)
    k.face([(-0.9, y + 2.791, -26.02), (4.1, y + 2.791, -26.02), (3.7, y + 2.791, -25.0), (2.6, y + 2.791, -25.2), (1.6, y + 2.791, -24.75), (0.4, y + 2.791, -25.05), (-0.5, y + 2.791, -24.95)], 'Black')
    for i, (x, z, r) in enumerate(((-0.9, -25.6, 0.34), (0.5, -25.0, 0.26), (1.9, -25.1, 0.32), (3.3, -25.1, 0.24), (4.2, -25.8, 0.4), (4.6, -25.2, 0.2), (-1.3, -26.1, 0.28))): k.rock(x, y + r * 0.25, z, r, ('Concrete', 'ConcreteDark', 'SteelGrayLight')[i % 3], i + 40, r > 0.25, 0.65)
    spot('luz', -4.4, y + 1.3, -24.9, 24, (9, 3.4, 0.8), 'CoreBlue')
    spot('luz', -9.4, y + 1.2, -20.0, 18, (5, 1.8, 0.9), 'CoreBlue')


def passagem():
    y = n2
    usa('passagem')
    for x, s in ((-4.9, 13), (-2.55, 14)): px.maca(x, y, -6.42, 90, s, manta='LabWhite' if s != 14 else None)
    pano(3.55, y, -6.24, 90, 1, w=1.36)
    pano(6.45, y, -6.28, 90, 2, w=1.28, cor='ClothRed', barra='ClothBrown')
    px.beliche(5.0, y, -6.36, 90, 3, manta='ClothNavy')
    th.fila(5.0, y, -5.58, 90, 4, tipo='botas', n=5, passo=0.38)
    f = px.caixote(7.5, y, -6.45, 4, 51, s=0.72)
    mesa_do_radio(7.5, f.ponto('topo')[1], -6.45, 170, 1)
    px.cadeira(7.4, y, -5.62, 175, 53, cor='ClothOlive')
    th.cama_chao(9.15, y, -6.48, 90, 54, cor='ClothRed')
    encosta(tz.cabides, 6.3, y + 1.8, -4.0, 180, 55, w=2.0, n=6, cor='ClothNavy', vazios=(1, 4))
    encosta(px.quadro_avisos, 8.9, y + 1.6, -4.0, 180, 56, titulo='ESCALA DA VIGIA', w=1.3)
    encosta(varal_de_luz, 7.0, y + 2.5, -4.6, 180, 1)
    for x in (4.9, 8.3): spot('luz', x, y + 1.95, -5.4, 8, (6.0, 2.6, 0.6), 'HotSpark')


def quadros():
    y = t0
    usa('quadros')
    encosta(tz.quadro_eletrico, -5.5, y, 1.0, 0, 5, n=3)
    encosta(quadro_queimado, -2.75, y, 1.0, 0, 1, n=3)
    encosta(tz.quadro_eletrico, 1.3, y, 1.0, 0, 6, n=2, ligado=False)
    tz.quadro_eletrico(-4.9, y, 6.62, 0, 7, n=3)
    th.armario_tecnico(-4.9, y, 5.96, 180, 8, n=3, cor='SteelGrayLight', luzes=False)
    armario_tombado(-4.35, y, 8.75, 62, 9, n=2)
    quadro_arrancado(1.15, y, 6.2, 12, 2)
    th.armario_tecnico(2.4, y, 6.3, 12, 11, n=1, cor='SteelGrayLight')
    f = encosta(tz.bancada, 2.7, y, 10.7, 180, 12, w=2.4)
    porta_em_conserto(2.75, y + 0.902, 10.2, 176, 3)
    px.cadeira(2.5, y, 9.35, 10, 13, caida=True)
    caixa_de_ferramentas(1.15, y, 9.95, 24, 14)
    armario_tombado(3.35, y, 7.9, 96, 15, n=1, cor='SteelGrayDark')
    usa('quadros', 'cena')
    feixe([(1.0, y + 0.04, 7.3), (0.6, y + 0.04, 7.9), (0.95, y + 0.04, 8.7), (1.7, y + 0.04, 9.3), (1.95, y + 0.04, 9.95)], 5, 3)
    feixe([(1.15, y + 2.12, 6.2), (0.7, y + 2.6, 6.24), (0.1, y + 2.62, 6.3), (-0.5, y + 3.12, 6.3)], 5, 4)
    k = alvo()
    for i, (x, yy, w, h) in enumerate(((-2.8, 2.75, 2.6, 1.0), (-3.4, 3.1, 1.2, 0.9), (-1.9, 3.0, 1.3, 1.0))):
        m = 11
        k.face([(x + math.cos(math.tau * s / m) * w / 2 * (0.8 + 0.25 * math.sin(s * 2.7 + i)), y + yy + math.sin(math.tau * s / m) * h / 2 * (0.8 + 0.2 * math.sin(s * 1.9)), 1.008 + i * 0.006) for s in range(m)], ('Soot', 'Black', 'Soot')[i])
    m = 14
    k.face([(-2.7 + math.cos(math.tau * s / m) * 1.7 * (0.8 + 0.2 * math.sin(s * 2.1)), y + 0.009, 2.5 - math.sin(math.tau * s / m) * 0.9 * (0.85 + 0.2 * math.sin(s * 1.3))) for s in range(m)], 'Soot')
    spot('luz', 2.4, y + 1.7, 9.3, 5, (6.5, 2.4, 0.5), 'Flash')
    spot('luz', -4.6, y + 1.6, 7.9, 10, (5.5, 1.8, 1.4), 'LabTeal')


def reles():
    y = n1
    usa('reles')
    encosta(tz.armario_rele, -5.4, y, 2.7, 90, 1, n=4, aberto=(0, 1, 2, 3))
    encosta(tz.armario_rele, 6.0, y, 4.35, 270, 2, n=2, ligado=False, aberto=(0, 1))
    tz.armario_rele(-1.75, y, 3.5, 90, 3, n=2, ligado=False, aberto=(0, 1))
    armario_tombado(2.75, y, 3.7, 20, 4, n=2, cor='PlasterMint')
    quadro_arrancado(3.4, y, 6.95, 180, 5, cor='PlasterMint')
    encosta(tz.bancada, -3.9, y, -1.4, 0, 6, w=1.8, morsa=False, painel=False)
    usa('reles', 'cena')
    feixe([(5.62, y + 1.5, 4.8), (5.3, y + 0.7, 4.75), (4.95, y + 0.04, 4.7), (4.2, y + 0.04, 5.2), (3.5, y + 0.04, 5.9)], 5, 7)
    feixe([(-1.7, y + 2.18, 3.5), (-1.1, y + 2.5, 3.0), (-0.6, y + 2.42, 1.7)], 4, 8)
    spot('luz', -4.0, y + 1.7, 2.7, 10, (6.0, 1.5, 1.4), 'HotSpark')


def corredor2():
    y = a2
    usa('corredor2')
    encosta(medidores, 3.4, y, 14.0, 180, 1)
    f = px.caixote(1.55, y, 13.5, 6, 31, s=0.7)
    topo = f.ponto('topo')[1]
    medidor_velho(1.55, topo, 13.5, 0, 1)
    px.cadeira(5.25, y, 13.45, 200, 33, cor='LabTeal')
    cafe_e_ferramentas(5.27, y + 0.452, 13.5, 30, 1)
    caixa_de_ferramentas(2.45, y, 13.62, 172, 2)
    encosta(px.mesa_escritorio, -10.3, y, 14.0, 180, 34, itens=('livre', 'papel'))
    for i, dx in enumerate((-0.35, 0.05)): pilha_de_folhas(-10.3 + dx, y + 0.752, 13.6, 180, 1 + i)
    encosta(px.placa, -10.3, y + 1.65, 14.0, 180, 35, texto='ASSINAR A CIÊNCIA\nDEVOLVER ATÉ SEXTA', cor='EyeWhite', letra='Black', h=0.09)
    spot('luz', 3.4, y + 2.2, 12.8, 8, (5.5, 2.2, 0.6), 'Flash')


def sons():
    return [('PoolEcho', -10.5, n2 + 1.2, -14.0, 9, 0.6), ('AuroraReactor', -4.4, n1 + 1.2, -24.4, 10, 0.6), ('SteelCreak', 9.6, n1 + 1.6, -15.0, 11, 0.5), ('OldVent', 7.4, n2 + 1.6, -5.6, 7, 0.5), ('ServerRoom', -5.0, t0 + 1.2, 6.6, 8, 0.5), ('ServerRoom', -5.0, n1 + 1.2, 2.7, 8, 0.5)]


def tudo():
    for f in (dreno, anel, passagem, quadros, reles, corredor2): f()
