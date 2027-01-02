import math, random
from mathutils import Vector
from OFICINA_acervo_forma_casa import *
import OFICINA_acervo_forma_lazer as lz
import OFICINA_acervo_cidade_comercio as com

ouro = 'AgedGold'


def giraFina(r, a): return math.cos(a) * r, math.sin(a) * r


@fino('casa_lustre', 3.0, 3.0, 4.0, 'lustre do hall da Villa: tres andares de globos e cristal', onde='teto', solido=None, luz=(0, -3.1, 0), familia='cidade')
def lustre(p, rng, i):
    p.torno([(0.02, -0.16), (0.1, -0.13), (0.24, -0.06), (0.3, -0.02), (0.3, 0)], ouro, 18)
    p.cano([(0, -0.1, 0), (0, -1.75, 0)], 0.028, 'BrassDark', 8)
    for k in range(9): p.torno([(0.03, -0.3 - k * 0.16), (0.055, -0.33 - k * 0.16), (0.03, -0.36 - k * 0.16)], ouro, 8, em='d')
    p.torno([(0.02, -3.98), (0.09, -3.9), (0.12, -3.8), (0.06, -3.7), (0.1, -3.62), (0.2, -3.5), (0.22, -3.38), (0.12, -3.24), (0.07, -3.0), (0.11, -2.86), (0.15, -2.74), (0.09, -2.6), (0.06, -2.4), (0.12, -2.2), (0.14, -2.08), (0.06, -1.95), (0.04, -1.7)], lambda k, q: 'Brass' if k in (3, 9, 13) else ouro, 16)
    for r, y, n, base_ in ((1.38, -3.12, 12, -3.4), (0.95, -2.5, 8, -2.72), (0.52, -2.0, 6, -2.12)):
        p.laco([[(*(lambda q: (q[0], y - 0.12 + b, q[1]))(giraFina(r * 0.8 + a, math.tau * k / 24)),) for a, b in ((-0.02, -0.02), (0.02, -0.02), (0.02, 0.03), (-0.02, 0.03))] for k in range(24)], 'Brass')
        for k in range(n):
            a = math.tau * (k + 0.5 * (n % 4 == 0)) / n
            pt = lambda q, h: (giraFina(q, a)[0], h, giraFina(q, a)[1])
            p.cano(suaveFina([pt(0.08, base_ + 0.1), pt(r * 0.42, base_ - 0.16), pt(r * 0.8, y - 0.1), pt(r, y)], 2), 0.02, ouro, 5)
            x, _, z = pt(r, 0)
            p.torno([(0.012, y - 0.05), (0.075, y), (0.085, y + 0.02), (0.04, y + 0.03), (0.034, y + 0.06)], 'Brass', 10, (x, 0, z))
            p.torno([(0.045, y + 0.055), (0.095, y + 0.1), (0.12, y + 0.17), (0.105, y + 0.25), (0.06, y + 0.3), (0.004, y + 0.315)], 'Flash', 8, (x, 0, z), em='g')
            p.torno([(0.002, y - 0.27), (0.026, y - 0.2), (0.012, y - 0.1), (0.004, y - 0.045)], 'Frost', 5, (x, 0, z), liso=False, em='d')
        for k in range(n * 2):
            a, b = math.tau * k / (n * 2), math.tau * (k + 1) / (n * 2)
            q = [giraFina(r * 0.8, a + (b - a) * t) for t in (0, 0.5, 1)]
            p.cano([(q[0][0], y - 0.13, q[0][1]), (q[1][0], y - 0.27, q[1][1]), (q[2][0], y - 0.13, q[2][1])], 0.011, 'Frost', 4, em='d')


@fino('casa_retrato', 2.2, 0.08, 2.9, 'retrato do Dom em pe, moldura dourada larga; base a 1,2 m', onde='parede', solido=None)
def retrato(p, rng, i):
    w, h, e = 2.2, 2.9, 0.17
    frisa(p, -w / 2, 0, w / 2, h, ((0.0, 0), (0.0, 0.05), (0.03, 0.075), (0.07, 0.06), (0.1, 0.07), (0.13, 0.045), (0.17, 0.02)), (ouro, ouro, 'Brass', 'AgedGoldDark', ouro, 'AgedGoldDark'))
    for sx in (-1, 1):
        for y in (0.1, h - 0.1): p.torno([(0.09, 0.055), (0.075, 0.09), (0.03, 0.105)], 'Brass', 10, (sx * (w / 2 - 0.1), y, 0), 'z')
    t = Pintura(p, -w / 2 + e, e, w / 2 - e, h - e, 0.021)
    t.ret(0, 0, 1, 1, 'RootDark')
    t.pol([(0, 0.3), (0.34, 0.36), (0.34, 1), (0, 1)], 'CastleBannerDark')
    for u in (0.06, 0.16, 0.27): t.traco([(u, 0.31), (u + 0.015, 0.7), (u, 1)], 0.03, 'Velvet', False)
    t.sobe()
    t.bola(0.6, 0.72, 0.34, 'BarkGray', 24)
    t.pol([(0, 0), (1, 0), (1, 0.13), (0, 0.16)], 'WoodDark')
    t.pol([(0.66, 0.0), (0.98, 0.0), (0.98, 0.5), (0.9, 0.6), (0.72, 0.6), (0.66, 0.5)], 'CastleBannerDark')
    t.pol([(0.3, 0), (0.34, 0.42), (0.27, 0.62), (0.36, 0.675), (0.47, 0.69), (0.6, 0.675), (0.72, 0.62), (0.68, 0.4), (0.7, 0)], 'SlateDark')
    t.pol([(0.27, 0.62), (0.36, 0.675), (0.4, 0.45), (0.35, 0.3), (0.29, 0.32)], 'DeepBlack')
    t.pol([(0.72, 0.62), (0.63, 0.67), (0.63, 0.45), (0.67, 0.3), (0.735, 0.34)], 'DeepBlack')
    t.pol([(0.445, 0.695), (0.56, 0.695), (0.52, 0.44), (0.49, 0.44)], 'EyeWhite')
    t.pol([(0.492, 0.68), (0.52, 0.68), (0.527, 0.5), (0.506, 0.45), (0.485, 0.5)], 'HullRed')
    t.pol([(0.41, 0.68), (0.45, 0.7), (0.5, 0.44), (0.45, 0.52)], 'SteelGrayDark')
    t.pol([(0.595, 0.68), (0.555, 0.7), (0.51, 0.44), (0.56, 0.52)], 'SteelGrayDark')
    t.bola(0.425, 0.585, 0.026, 'HullRed', 10)
    t.bola(0.425, 0.588, 0.012, 'BlossomPink', 8)
    t.pol([(0.29, 0.33), (0.36, 0.3), (0.44, 0.335), (0.45, 0.375), (0.38, 0.38), (0.3, 0.37)], 'Skin')
    t.traco([(0.41, 0.37), (0.39, 0.2), (0.38, 0.02)], 0.03, 'WoodLight')
    t.bola(0.413, 0.385, 0.034, ouro, 12)
    t.pol([(0.455, 0.74), (0.465, 0.69), (0.505, 0.67), (0.545, 0.69), (0.55, 0.74)], 'SkinDark')
    t.pol([(0.415, 0.8), (0.425, 0.75), (0.455, 0.715), (0.505, 0.7), (0.55, 0.715), (0.58, 0.75), (0.59, 0.8), (0.585, 0.85), (0.55, 0.885), (0.5, 0.895), (0.45, 0.885), (0.42, 0.85)], 'Skin')
    t.pol([(0.41, 0.8), (0.405, 0.86), (0.44, 0.905), (0.5, 0.92), (0.565, 0.905), (0.598, 0.86), (0.592, 0.8), (0.575, 0.86), (0.54, 0.88), (0.46, 0.88), (0.43, 0.86)], 'SteelGrayLight')
    for u in (0.463, 0.543):
        t.pol([(u - 0.026, 0.822), (u + 0.024, 0.828), (u + 0.026, 0.838), (u - 0.022, 0.836)], 'SteelGrayDark', False)
        t.bola(u, 0.808, 0.011, 'DeepBlack', 8, sobe=False)
    t.sobe()
    t.pol([(0.496, 0.815), (0.512, 0.815), (0.522, 0.77), (0.505, 0.762), (0.488, 0.77)], 'SkinDark')
    t.pol([(0.445, 0.742), (0.475, 0.764), (0.505, 0.758), (0.535, 0.764), (0.565, 0.742), (0.535, 0.745), (0.505, 0.747), (0.475, 0.745)], 'SteelGrayLight')
    p.bloco(-0.42, 0.03, 0.05, 0.42, 0.14, 0.085, 'Brass', 0.012)
    p.texto('DOM BELLACORTE', (0, 0.085, 0.087), 0.055, 'RootDark', largura=0.76)


@fino('casa_cortina', 2.9, 0.26, 3.7, 'cortina de veludo com sanefa para janela alta de ate 1,9 m; y 0 = barra', onde='parede', solido=None, variantes=2)
def cortina(p, rng, i):
    cor, sombra = (('Velvet', 'CastleBannerDark'), ('PaintGreen', 'PineDark'))[i]
    for s in (-1, 1):
        def pano(u, v, s=s):
            aperto = 1 - 0.42 * math.exp(-((v - 0.36) / 0.13) ** 2)
            x = 1.4 - (0.44 * u) * aperto
            return s * x, 0.02 + v * 3.4, 0.09 + 0.045 * math.sin(u * math.pi * 7) * (0.6 + 0.4 * aperto)
        malhaFina(p, pano if s > 0 else lambda u, v: pano(1 - u, v), 16, 5, cor, 0.012)
        p.laco([[(s * (1.27 + 0.16 * math.cos(math.tau * k / 14)), 1.24 + a, 0.09 + (0.075 + b) * math.sin(math.tau * k / 14)) for a, b in ((-0.03, 0), (0.03, 0), (0.03, 0.02), (-0.03, 0.02))] for k in range(14)], ouro)
        p.torno([(0.0, 0.86), (0.05, 0.88), (0.045, 1.02), (0.03, 1.1), (0.045, 1.14), (0.02, 1.2)], ouro, 10, (s * 1.27, 0, 0.19), em='d')
    p.bloco(-1.45, 3.44, 0.0, 1.45, 3.62, 0.2, 'WoodDark', 0.02)
    p.bloco(-1.45, 3.62, 0.0, 1.45, 3.7, 0.24, ouro, 0.02)
    n = 16
    malhaFina(p, lambda u, v: (-1.42 + 2.84 * u, 3.46 - v * (0.24 + 0.16 * abs(math.sin(u * math.pi * 3))), 0.215 + 0.012 * math.sin(u * math.pi * 16)), n, 2, sombra, 0.012)


@fino('casa_ternos', 2.4, 0.66, 2.55, 'guarda-roupa aberto da Familia: ternos, chapeus e sapatos', familia='cidade')
def ternos(p, rng, i):
    w, h, d = 2.4, 2.55, 0.62
    x0, x1 = -w / 2, w / 2
    p.bloco(x0, 0, 0, x1, 0.12, d, 'WoodDark', 0.012)
    p.bloco(x0 - 0.0, h - 0.13, 0, x1, h, d + 0.04, 'WoodDark', 0.03)
    p.bloco(x0, 0.12, 0, x1, h - 0.13, 0.04, 'RootDark')
    for x in (x0, -0.03, x1 - 0.06): p.bloco(x, 0.12, 0.04, x + 0.06, h - 0.13, d, 'WoodDark', 0.01)
    for s in (0, 1):
        a = x0 + 0.06 if not s else 0.03
        c = -0.03 if not s else x1 - 0.06
        p.bloco(a, 1.98, 0.04, c, 2.02, d - 0.04, 'WoodLight')
        p.cano([(a, 1.86, 0.32), (c, 1.86, 0.32)], 0.016, 'Brass', 8)
        for k in range(6):
            x = a + 0.12 + k * (c - a - 0.24) / 5
            cor = ('SlateDark', 'DeepBlack', 'SteelGrayDark', 'CastleBannerDark', 'SlateDark', 'RootDark')[(k + s * 2) % 6]
            with p.frame(x, 0, 0.32, 0, 0, 0):
                p.cano([(0, 1.88, 0), (0, 1.79, 0)], 0.007, 'SteelGrayLight', 5, em='d')
                corpo = [(0.02, 1.79, 0.05), (0.045, 1.74, 0.17), (0.062, 1.6, 0.225), (0.058, 1.3, 0.2), (0.064, 0.98, 0.215), (0.05, 0.96, 0.2)]
                p.aneis([[(math.cos(q) * r, y, math.sin(q) * z) for q in (math.tau * t / 8 for t in range(8))] for r, y, z in corpo][::-1], cor, liso=True)
                p.aneis([[(math.cos(q) * r, y, math.sin(q) * z) for q in (math.tau * t / 6 for t in range(6))] for r, y, z in ((0.04, 0.5, 0.12), (0.045, 0.97, 0.13))], 'SteelGrayDark' if cor == 'DeepBlack' else cor, liso=True)
                p.aneis([[(math.cos(q) * r, y, 0.13 + math.sin(q) * z) for q in (math.tau * t / 5 for t in range(5))] for r, y, z in ((0.03, 1.1, 0.045), (0.069, 1.45, 0.05), (0.05, 1.72, 0.03))], 'EyeWhite' if k % 2 else 'HullRed', liso=True)
        for k in range(3):
            x = a + 0.2 + k * (c - a - 0.4) / 2
            cor, fita = (('SlateDark', 'HullRed'), ('RootDark', 'DeepBlack'), ('SteelGrayDark', 'DeepBlack'))[(k + s) % 3]
            with p.frame(x, 2.02, 0.32):
                p.aneis([[(math.cos(q) * rx, y, math.sin(q) * rz) for q in (math.tau * t / 12 for t in range(12))] for rx, y, rz in ((0.1, 0.005, 0.12), (0.17, 0.018, 0.2), (0.175, 0.028, 0.205), (0.115, 0.022, 0.14), (0.112, 0.06, 0.137), (0.105, 0.14, 0.13), (0.085, 0.17, 0.11), (0.03, 0.15, 0.08))], lambda j, q: fita if j == 3 else cor, liso=True)
        for k in range(4):
            x = a + 0.13 + k * (c - a - 0.26) / 3
            for lado in (-0.048, 0.048):
                p.aneis([[(x + lado + math.cos(q) * r, y, 0.36 + z0 + math.sin(q) * z) for q in (math.tau * t / 8 for t in range(8))] for r, y, z, z0 in ((0.038, 0.12, 0.13, 0), (0.041, 0.14, 0.135, 0), (0.036, 0.18, 0.1, -0.025), (0.03, 0.21, 0.05, -0.07))], ('DeepBlack', 'RootDark', 'EyeWhite', 'DeepBlack')[k], liso=True)


@fino('casa_aurora', 2.3, 0.78, 2.1, 'bancada de escuta da Rede Aurora, desviada pela Familia', luz=(0, 1.5, 0.6), familia='cidade')
def aurora(p, rng, i):
    lar, br, esc = 'JumpOrange', 'EyeWhite', 'SteelGrayDark'
    for x in (-1.1, 1.02):
        for z in (0.06, 0.66): p.bloco(x, 0, z - 0.04, x + 0.08, 0.74, z + 0.04, esc, 0.01)
    p.bloco(-1.15, 0.74, 0, 1.15, 0.8, 0.78, 'WoodLight', 0.015)
    p.bloco(-1.12, 0.08, 0.04, 1.12, 0.11, 0.4, esc)
    for k, (a, c, h, cor) in enumerate(((-1.12, -0.42, 1.24, lar), (-0.4, 0.42, 0.86, br), (0.44, 1.12, 1.24, lar))):
        p.bloco(a, 0.8, 0.02, c, 0.8 + h, 0.42, cor, 0.03)
        p.bloco(a + 0.04, 0.85, 0.415, c - 0.04, 0.8 + h - 0.05, 0.43, br if cor == lar else esc, 0.0)
    for a, c, s in ((-1.12, -0.42, 0), (0.44, 1.12, 1)):
        m = (a + c) / 2
        for y in (1.72, 1.36):
            for x in (m - 0.16, m + 0.16):
                p.torno([(0.13, 0.43), (0.135, 0.445), (0.13, 0.46), (0.045, 0.462), (0.045, 0.475), (0.02, 0.48)], lambda k, q: 'SteelGrayLight' if k > 2 or q % 6 == 0 else 'RootDark', 18, (x, y, 0), 'z') if s == 0 else p.torno([(0.1, 0.43), (0.1, 0.455), (0.085, 0.46)], esc, 16, (x, y, 0), 'z')
                if s: p.torno([(0.082, 0.458), (0.0004, 0.462)], 'Flash', 16, (x, y, 0), 'z', em='g'), p.barra((x, y - 0.03, 0.468), (x + rng.uniform(-0.05, 0.05), y + 0.055, 0.468), 0.008, 0.004, 'HullRed', em='d')
        for k in range(5): p.torno([(0.03, 0.43), (0.028, 0.465), (0.012, 0.468)], 'DeepBlack', 10, (a + 0.12 + k * 0.115, 1.08, 0), 'z')
        for k in range(5): p.torno([(0.013, 0.43), (0.01, 0.445)], ('BossReserved07', 'HotSpark', 'LightBladeGreen')[(k + s) % 3], 8, (a + 0.12 + k * 0.115, 0.97, 0), 'z', em='g')
    p.torno([(0.23, 0.43), (0.235, 0.46), (0.2, 0.47)], esc, 22, (0, 1.36, 0), 'z')
    p.torno([(0.2, 0.468), (0.0004, 0.474)], 'PineDark', 22, (0, 1.36, 0), 'z')
    p.cano([(-0.18 + 0.36 * k / 24, 1.36 + 0.09 * math.sin(k * 0.95) * math.exp(-((k - 12) / 7) ** 2), 0.479) for k in range(25)], 0.006, 'LightBladeGreen', 4, em='g')
    for k in range(6): p.torno([(0.022, 0.43), (0.02, 0.458)], 'HullRed' if k == 5 else 'DeepBlack', 8, (-0.3 + k * 0.12, 0.96, 0), 'z')
    p.bloco(-0.36, 1.68, 0.1, 0.36, 1.9, 0.36, lar, 0.03)
    p.texto('REDE AURORA', (0, 1.79, 0.362), 0.09, br, largura=0.62)
    p.cano(suaveFina([(-0.75, 2.04, 0.2), (-0.6, 2.09, 0.2), (0.4, 2.08, 0.2), (0.7, 2.04, 0.2)], 3), 0.018, 'DeepBlack', 6)
    p.torno([(0.09, 0.8), (0.095, 0.82), (0.02, 0.835), (0.013, 1.02)], esc, 12, (0.24, 0, 0.62))
    p.cano([(0.24, 1.02, 0.62), (0.22, 1.08, 0.64), (0.18, 1.1, 0.68)], 0.012, esc, 6)
    p.torno([(0.02, 0.0), (0.035, 0.03), (0.03, 0.08), (0.01, 0.09)], 'SteelGrayLight', 10, (0.17, 1.08, 0.66), 'y')
    p.bloco(-0.5, 0.8, 0.5, -0.12, 0.812, 0.74, 'Paper')
    for s in (-1, 1): p.torno([(0.03, 0), (0.055, 0.01), (0.055, 0.04), (0.02, 0.055)], 'DeepBlack', 12, (-0.72 + s * 0.09, 0.8, 0.6))
    p.cano(suaveFina([(-0.81, 0.83, 0.6), (-0.78, 0.92, 0.52), (-0.66, 0.92, 0.52), (-0.63, 0.83, 0.6)], 3), 0.012, esc, 6)


@fino('casa_mapa_escuta', 3.0, 0.07, 1.9, 'mapa das antenas com alfinetes e barbante; base a 0,9 m', onde='parede', solido=None)
def mapa(p, rng, i):
    w, h, e = 3.0, 1.9, 0.08
    frisa(p, -w / 2, 0, w / 2, h, ((0.0, 0), (0.0, 0.04), (0.02, 0.05), (0.06, 0.045), (0.08, 0.02)), ('WoodDark', 'WoodDark', 'WoodDark', 'Brass'))
    t = Pintura(p, -w / 2 + e, e, w / 2 - e, h - e, 0.021)
    t.ret(0, 0, 1, 1, 'SteelGrayLight')
    costa = [(0.5 + (0.36 + 0.05 * math.sin(3 * a) + 0.035 * math.sin(7 * a + 1)) * math.cos(a), 0.5 + (0.4 + 0.045 * math.cos(4 * a) + 0.03 * math.sin(6 * a)) * math.sin(a)) for a in (math.tau * k / 40 for k in range(40))]
    t.pol([(0.5 + (u - 0.5) * 1.05, 0.5 + (v - 0.5) * 1.05) for u, v in costa], 'SteelGrayDark')
    t.pol(costa, 'EyeWhite')
    for u, v, r, c in ((0.36, 0.62, 0.12, 'Frost'), (0.62, 0.6, 0.1, 'Frost'), (0.55, 0.34, 0.09, 'Frost')):
        t.bola(u, v, r, c, 18)
        t.bola(u - 0.01, v + 0.02, r * 0.6, 'GlacierIce', 14)
    t.traco([(0.2, 0.42), (0.34, 0.4), (0.47, 0.5), (0.62, 0.45), (0.8, 0.52)], 0.022, 'HullRed')
    t.traco([(0.47, 0.5), (0.5, 0.7), (0.46, 0.84)], 0.018, 'HullRed')
    t.bola(0.74, 0.36, 0.035, 'SteelGrayLight', 14)
    pinos = [(0.3, 0.74), (0.52, 0.8), (0.74, 0.62), (0.66, 0.28), (0.34, 0.3), (0.49, 0.52)]
    q = lambda u, v, z: (-w / 2 + e + u * (w - 2 * e), e + v * (h - 2 * e), z)
    for k, (u, v) in enumerate(pinos):
        t.bola(u, v, 0.028, 'JumpOrange', 14)
        p.cano([q(u, v, 0.018), q(u, v, 0.05)], 0.005, 'SteelGrayLight', 5)
        p.torno([(0.004, 0.045), (0.02, 0.05), (0.022, 0.062), (0.012, 0.07)], 'HullRed' if k < 5 else ouro, 8, q(u, v, 0), 'z')
        if k < 5: p.cano([q(u, v, 0.05), q(*pinos[5], 0.05)], 0.005, 'HullRed', 4)
    for u, v, a, c, cor in ((0.03, 0.06, 0.16, 0.24, 'BlossomYellow'), (0.86, 0.74, 0.12, 0.2, 'BlossomPink'), (0.02, 0.76, 0.14, 0.18, 'BlossomYellow')):
        t.ret(u, v, u + a, v + c, cor)
        for k in range(4): t.traco([(u + 0.015, v + c * (0.8 - k * 0.18)), (u + a * (0.9 - 0.15 * (k % 2)), v + c * (0.8 - k * 0.18))], 0.008, 'SteelGrayDark', False)
        t.sobe()


@fino('casa_tapete', 5.0, 3.6, 0.035, 'tapete grande vinho e dourado', solido=None, variantes=2)
def tapete(p, rng, i): tapeteDe(p, 5.0, 3.6, i)


@fino('casa_passadeira', 2.4, 6.0, 0.035, 'passadeira vinho com borda dourada; comprida em z', solido=None)
def passadeira(p, rng, i): tapeteDe(p, 2.4, 6.0, 0, False)


def tapeteDe(p, w, d, i, meio=True):
    fundo, campo, claro = (('CastleBannerDark', 'Velvet', ouro), ('PineDark', 'PaintGreen', ouro))[i]
    bordaTapete(p, w, d, fundo, 0.02)
    with p.frame(0, 0.02, 0, 0, -90):
        t = Pintura(p, -w / 2, -d / 2, w / 2, d / 2, 0.0)
        u, v = lambda m: m / w, lambda m: m / d
        t.ret(0, 0, 1, 1, fundo)
        t.ret(u(0.12), v(0.12), 1 - u(0.12), 1 - v(0.12), claro)
        t.ret(u(0.16), v(0.16), 1 - u(0.16), 1 - v(0.16), campo)
        t.ret(u(0.42), v(0.42), 1 - u(0.42), 1 - v(0.42), claro)
        t.ret(u(0.45), v(0.45), 1 - u(0.45), 1 - v(0.45), fundo if meio else campo)
        for k in range(round((w - 0.6) / 0.5) + 1):
            x = 0.29 + k * (w - 0.58) / round((w - 0.6) / 0.5)
            for y in (0.29, d - 0.29): t.pol([(u(x - 0.08), v(y)), (u(x), v(y - 0.08)), (u(x + 0.08), v(y)), (u(x), v(y + 0.08))], claro, False)
        for k in range(1, round((d - 0.6) / 0.5)):
            y = 0.29 + k * (d - 0.58) / round((d - 0.6) / 0.5)
            for x in (0.29, w - 0.29): t.pol([(u(x - 0.08), v(y)), (u(x), v(y - 0.08)), (u(x + 0.08), v(y)), (u(x), v(y + 0.08))], claro, False)
        t.sobe()
        if meio:
            for r, c in ((1.0, claro), (0.95, campo), (0.6, claro), (0.55, fundo), (0.22, claro)):
                n = 16
                t.pol([(0.5 + u(math.cos(math.tau * k / n) * r * 1.35 * (1 if k % 2 else 0.86)), 0.5 + v(math.sin(math.tau * k / n) * r * (1 if k % 2 else 0.86))) for k in range(n)], c)
    if not meio: return
    for s in (-1, 1):
        n = 44
        for k in range(n): p.barra((s * w / 2, 0.012, -d / 2 + (k + 0.5) * d / n), (s * (w / 2 + 0.07), 0.006, -d / 2 + (k + 0.5) * d / n), 0.03, 0.006, claro, em='d')


@fino('casa_arandela', 0.46, 0.27, 0.62, 'arandela de latao com dois globos; base a 1,8 m', onde='parede', solido=None, luz=(0, 0.45, 0.3))
def arandela(p, rng, i):
    p.torno([(0.09, 0), (0.095, 0.012), (0.07, 0.028), (0.03, 0.04)], ouro, 10, (0, 0.24, 0), 'z')
    p.torno([(0.004, 0.0), (0.03, 0.03), (0.018, 0.09), (0.03, 0.2), (0.022, 0.32), (0.035, 0.36), (0.004, 0.42)], 'Brass', 7, (0, 0.03, 0.045))
    for s in (-1, 1):
        p.cano(suaveFina([(0, 0.2, 0.045), (s * 0.08, 0.13, 0.1), (s * 0.155, 0.2, 0.16), (s * 0.155, 0.33, 0.16)], 2), 0.012, ouro, 5)
        p.torno([(0.012, 0.32), (0.05, 0.345), (0.056, 0.36), (0.03, 0.37)], 'Brass', 8, (s * 0.155, 0, 0.16))
        p.torno([(0.035, 0.365), (0.066, 0.41), (0.075, 0.47), (0.062, 0.55), (0.03, 0.6), (0.003, 0.61)], 'Flash', 9, (s * 0.155, 0, 0.16), em='g')


@fino('casa_urna', 0.95, 0.95, 2.1, 'urna de pedra em pedestal com galhos de pinheiro; variante 1 sem neve', fora=True, variantes=2)
def urna(p, rng, i):
    p.bloco(-0.36, 0, -0.36, 0.36, 0.14, 0.36, 'CastleStoneLight', 0.02)
    p.bloco(-0.28, 0.14, -0.28, 0.28, 0.82, 0.28, 'CastleStoneLight', 0.015)
    p.bloco(-0.35, 0.82, -0.35, 0.35, 0.93, 0.35, 'CastleStoneLight', 0.025)
    p.torno([(0.17, 0.93), (0.18, 0.97), (0.09, 1.03), (0.08, 1.08), (0.2, 1.18), (0.31, 1.32), (0.34, 1.46), (0.3, 1.54), (0.36, 1.6), (0.38, 1.64), (0.31, 1.64), (0.27, 1.56)], lambda k, q: 'CastleStoneLight' if k != 6 else 'CastleStone', 18)
    p.torno([(0.29, 1.55), (0.02, 1.62)], 'Soil', 14)
    for k in range(9):
        a = math.tau * k / 9 + rng.uniform(-0.2, 0.2)
        r, y = (0.36, 1.9) if k % 3 else (0.12, 2.08)
        x, z = giraFina(r, a)
        p.cano([(x * 0.2, 1.56, z * 0.2), (x * 0.6, 1.78, z * 0.6), (x, y, z)], [0.014, 0.012, 0.006], 'BarkDark', 5)
        for j in range(4):
            f = 0.45 + j * 0.17
            c = Vector((x * f, 1.6 + (y - 1.6) * f + 0.03, z * f))
            p.torno([(0.13 - j * 0.02, -0.02), (0.075, 0.05), (0.004, 0.14)], ('PineMid', 'PineDark', 'PineLight', 'Snow' if k % 2 and not i else 'PineMid')[j], 7, c, liso=False)


@fino('casa_pendente', 1.25, 1.25, 1.1, 'lustre pequeno de latao com cinco globos', onde='teto', solido=None, luz=(0, -0.95, 0))
def pendente(p, rng, i):
    p.torno([(0.02, -0.07), (0.07, -0.05), (0.12, -0.015), (0.12, 0)], ouro, 12)
    p.cano([(0, -0.05, 0), (0, -0.5, 0)], 0.014, 'BrassDark', 6)
    p.torno([(0.004, -1.06), (0.035, -1.02), (0.05, -0.96), (0.025, -0.9), (0.07, -0.82), (0.075, -0.74), (0.03, -0.64), (0.05, -0.56), (0.015, -0.48)], ouro, 10)
    for k in range(5):
        c, z = giraFina(1, math.tau * k / 5)
        p.cano(suaveFina([(c * 0.05, -0.78, z * 0.05), (c * 0.24, -0.98, z * 0.24), (c * 0.46, -0.94, z * 0.46), (c * 0.5, -0.8, z * 0.5)], 2), 0.014, 'Brass', 4)
        p.torno([(0.014, -0.82), (0.055, -0.79), (0.03, -0.77)], 'Brass', 8, (c * 0.5, 0, z * 0.5))
        p.torno([(0.035, -0.775), (0.075, -0.73), (0.092, -0.66), (0.08, -0.59), (0.04, -0.55), (0.003, -0.54)], 'Flash', 8, (c * 0.5, 0, z * 0.5), em='g')


@fino('casa_plafon', 0.5, 0.5, 0.34, 'globo de teto com aro dourado', onde='teto', solido=None, luz=(0, -0.45, 0))
def plafon(p, rng, i):
    p.torno([(0.1, -0.07), (0.17, -0.05), (0.19, -0.02), (0.19, 0)], ouro, 12)
    p.torno([(0.003, -0.34), (0.12, -0.325), (0.21, -0.27), (0.25, -0.19), (0.22, -0.11), (0.12, -0.065)], 'Flash', 12, em='g')


@fino('casa_estante', 2.4, 0.42, 2.9, 'estante de biblioteca cheia, 2,4 m', variantes=3)
def estante(p, rng, i):
    w, h, d = 2.4, 2.9, 0.42
    p.bloco(-w / 2, 0, 0, w / 2, 0.16, d, 'WoodDark', 0.012)
    p.bloco(-w / 2, h - 0.14, 0, w / 2, h, d + 0.05, 'WoodDark', 0.03)
    p.bloco(-w / 2 + 0.03, 0.16, 0.01, w / 2 - 0.03, h - 0.14, 0.04, 'RootDark')
    for x in (-w / 2, -0.03, w / 2 - 0.06): p.bloco(x, 0.16, 0.04, x + 0.06, h - 0.14, d, 'WoodDark', 0.01)
    linhas = [0.16 + (h - 0.3) * k / 6 for k in range(7)]
    k = p.camada('k')
    for s in (0, 1):
        a, c = (-w / 2 + 0.06, -0.03) if not s else (0.03, w / 2 - 0.06)
        for j, (y, yy) in enumerate(zip(linhas, linhas[1:])):
            if j: p.bloco(a, y - 0.03, 0.04, c, y, d - 0.02, 'WoodDark')
            x = a + 0.01
            while x < c - 0.07:
                l = rng.uniform(0.04, 0.085)
                if x + l > c - 0.005: break
                if rng.random() < 0.05:
                    x += 0.07
                    continue
                t, f = (yy - y - 0.05) * rng.uniform(0.66, 0.95), d - rng.uniform(0.07, 0.12)
                cor = rng.choice(('HullRed', 'CastleBannerDark', 'PineDark', 'SlateDark', 'RootDark', 'DeepBlue', 'PineMid', 'AgedGoldDark', 'BarkDark'))
                p.face([(x, y, f), (x + l - 0.004, y, f), (x + l - 0.004, y + t, f), (x, y + t, f)], cor)
                p.face([(x, y + t, f), (x + l - 0.004, y + t, f), (x + l - 0.004, y + t, 0.04), (x, y + t, 0.04)], 'Paper')
                p.face([(x, y, 0.04), (x, y, f), (x, y + t, f), (x, y + t, 0.04)], cor)
                p.face([(x + l - 0.004, y, f), (x + l - 0.004, y, 0.04), (x + l - 0.004, y + t, 0.04), (x + l - 0.004, y + t, f)], cor)
                if rng.random() < 0.5: p.face([(x + 0.002, y + t * 0.76, f + 0.006), (x + l - 0.006, y + t * 0.76, f + 0.006), (x + l - 0.006, y + t * 0.85, f + 0.006), (x + 0.002, y + t * 0.85, f + 0.006)], ouro, 'd')
                x += l


familias = dict(casa=['casa_lustre', 'casa_retrato', 'casa_cortina', 'casa_ternos', 'casa_aurora', 'casa_mapa_escuta', 'casa_tapete', 'casa_passadeira', 'casa_arandela', 'casa_urna', 'casa_pendente', 'casa_plafon', 'casa_estante'])
