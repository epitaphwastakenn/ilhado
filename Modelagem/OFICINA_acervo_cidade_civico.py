from OFICINA_mer_base import *
import ZM_moveis, ZM_sala, ZM_tecnica, ZM_deserto_pecas
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_ferragem import refaz, ordena, paraf, parafs, dobradica, puxador, etiqueta, rodado, argolaCano, chapaR, lateralArcos, carroceria, arcoRoda, vidroLado, farol, retrovisor, lencolDobras, panoPregas, inox, redondo, coxim
import OFICINA_acervo_forma as fm


def civ(nome, w, d, h, **op): return mer(nome, w, d, h, familia='meridiano', **op)


def volta(r, n, giro=0.0): return [(math.cos(math.tau * (i + giro) / n) * r, math.sin(math.tau * (i + giro) / n) * r) for i in range(n)]


def engrenagem(p, x, y, z, r, larg, dentes, cor, giro=0.0, raios=4):
    pol = []
    for i in range(dentes):
        for q, rr in ((0.0, 0.88), (0.22, 1.0), (0.48, 1.0), (0.7, 0.88)):
            a = math.tau * (i + q + giro) / dentes
            pol.append((math.cos(a) * r * rr, math.sin(a) * r * rr))
    for i in range(len(pol)):
        a, c = pol[i], pol[(i + 1) % len(pol)]
        f = 0.74 * r
        ga, gc = math.atan2(a[1], a[0]), math.atan2(c[1], c[0])
        p.prisma([(x + a[0], y + a[1]), (x + c[0], y + c[1]), (x + math.cos(gc) * f, y + math.sin(gc) * f), (x + math.cos(ga) * f, y + math.sin(ga) * f)], 'z', z - larg / 2, z + larg / 2, cor)
    for i in range(raios):
        a = math.pi * i / raios + 0.3
        p.barra((x - math.cos(a) * r * 0.76, y - math.sin(a) * r * 0.76, z + 0.0004 * i), (x + math.cos(a) * r * 0.76, y + math.sin(a) * r * 0.76, z + 0.0004 * i), larg * (0.7 - 0.02 * i), r * 0.09, cor)
    p.torno([(r * 0.17, -larg * 0.8), (r * 0.17, larg * 0.8)], cor, 10, (x, y, z), 'z')


@civ('civ_leito_hospital', 0.94, 2.11, 1.16, frente=0.0, variantes=4)
def leitoHospital(p, rng, i):
    manta, recl, solta = ('PlasterMint', 'PlasterSky')[i % 2], (28, 0, 40, 14)[i], i in (1, 2)
    for z in (-0.8, 0.8):
        for s in (-1, 1):
            p.torno([(0.06, -0.018), (0.06, 0.018)], 'Rubber', 9, (s * 0.38, 0.06, z), 'x')
            p.cano([(s * 0.38, 0.08, z), (s * 0.38, 0.5, z)], 0.018, 'MetalLight', 6)
        p.barra((-0.38, 0.2, z), (0.38, 0.2, z), 0.04, 0.04, 'MetalPlate')
    p.bloco(-0.43, 0.48, -0.99, 0.43, 0.55, 0.99, 'MetalPlate', 0.012)
    for z, alto in ((-1.02, 1.06), (1.02, 0.86)):
        p.prisma([(-0.45, 0.42), (0.45, 0.42), (0.45, alto - 0.08), (0.36, alto), (-0.36, alto), (-0.45, alto - 0.08)], 'z', z - 0.022, z + 0.022, 'EyeWhite', encolhe=0.01)
        p.bloco(-0.3, alto - 0.3, z - 0.027, 0.3, alto - 0.1, z + 0.027, manta)
    a = math.radians(recl)
    p.bloco(-0.41, 0.55, -0.16, 0.41, 0.68, 0.98, 'EyeWhite', 0.03)
    with p.frame(0, 0.55, -0.18, 0, recl): p.bloco(-0.41, 0, -0.78, 0.41, 0.13, 0.03, 'EyeWhite', 0.03)
    with p.frame(0, 0.55, -0.18, 0, recl): p.almofada((0.02, 0.18, -0.53), 0.56, 0.13, 0.36, 'PlasterWhite', (4 if solta else 0, 0, 0))
    z0 = 0.34 if solta else 0.0
    n = 6
    linhas = [[(x, y + math.sin(k * 1.9 + x * 5) * (0.012 if solta else 0.003), z0 + (0.955 - z0) * k / n) for k in range(n + 1)] for x, y in ((0.425, 0.56), (0.424, 0.7), (0.2, 0.712), (-0.2, 0.712), (-0.424, 0.7), (-0.425, 0.56 if not solta else 0.4))]
    p.folha(linhas, manta, 0.008)
    if not solta: p.bloco(-0.41, 0.708, -0.01, 0.41, 0.728, 0.15, 'EyeWhite', 0.006)
    for s in ((-1, 1) if i != 1 else (1,)):
        p.cano([(s * 0.455, 0.52, -0.42), (s * 0.455, 0.88, -0.36), (s * 0.455, 0.88, 0.3), (s * 0.455, 0.52, 0.36)], 0.012, 'MetalLight', 5, 0.06)
        p.cano([(s * 0.455, 0.72, -0.39), (s * 0.455, 0.72, 0.33)], 0.008, 'MetalLight', 5)
    p.bloco(-0.1, 0.56, 1.05, 0.1, 0.82, 1.058, 'WoodLight')
    p.bloco(-0.085, 0.575, 1.056, 0.085, 0.79, 1.062, 'Paper')


@refaz('civ_estante', 1.25, 0.44, 2.04, 'estante de aço de arquivo morto com caixas e pastas', variantes=4, frente=0.5, familia='meridiano')
def estanteCiv(p, rng, i):
    aco_ = ('SteelGrayDark', 'SteelGrayDark', 'BossReserved05', 'OliveDark')[i]
    for x in (-1, 1):
        for z in (-1, 1):
            a, c = x * 0.62, z * 0.21
            p.bloco(*ordena(a, a - x * 0.042)[:1], 0.012, ordena(c, c - z * 0.005)[0], ordena(a, a - x * 0.042)[1], 2.04, ordena(c, c - z * 0.005)[1], aco_)
            p.bloco(ordena(a, a - x * 0.005)[0], 0.012, ordena(c - z * 0.005, c - z * 0.042)[0], ordena(a, a - x * 0.005)[1], 2.04, ordena(c - z * 0.005, c - z * 0.042)[1], aco_)
            p.bloco(ordena(a + x * 0.003, a - x * 0.05)[0], 0, ordena(c + z * 0.003, c - z * 0.05)[0], ordena(a + x * 0.003, a - x * 0.05)[1], 0.02, ordena(c + z * 0.003, c - z * 0.05)[1], 'Rubber', em='d')
            if z > 0:
                for q in range(9): p.bloco(a - x * 0.021 - 0.005, 0.24 + q * 0.21, c - 0.001, a - x * 0.021 + 0.005, 0.27 + q * 0.21, c + 0.0015, 'CharLens', em='d')
    niveis = (0.1, 0.56, 1.02, 1.48, 1.95)
    for y in niveis:
        p.bloco(-0.614, y + 0.022, -0.204, 0.614, y + 0.03, 0.204, 'SteelGrayLight')
        for z in (-0.2, 0.2): p.bloco(-0.612, y, z - 0.005, 0.612, y + 0.028, z + 0.005, 'SteelGrayLight')
        for x in (-0.598, 0.598): paraf(p, x, y + 0.014, 0.211, 0.008, 'MetalLight')
    for a, c in (((-0.6, 0.12), (0.6, 1.0)), ((0.6, 0.12), (-0.6, 1.0)), ((-0.6, 1.04), (0.6, 1.94)), ((0.6, 1.04), (-0.6, 1.94))): p.barra((*a, -0.2085), (*c, -0.2085), 0.022, 0.003, aco_)
    tons = (('KhakiDark', 'KhakiLight', 'Leather'), ('LabTeal', 'TimberRed', 'KhakiLight'), ('BossReserved02', 'KhakiLight', 'LabTeal'), ('OliveDark', 'KhakiDark', 'RoofBlue'))[i]
    for n, y in enumerate(niveis[:4]):
        y += 0.0295
        x = -0.57 + rng.uniform(0, 0.03)
        while x < 0.4:
            if rng.random() < 0.5:
                w, h, d = min(rng.uniform(0.28, 0.36), 0.572 - x), rng.uniform(0.22, 0.3), 0.33
                cor = rng.choice(('LogLight', 'PlankLight', 'LogLight', 'EyeWhite'))
                with p.frame(x + w / 2, y, -0.02, rng.uniform(-2.5, 2.5)):
                    p.bloco(-w / 2 + 0.006, 0, -d / 2, w / 2 - 0.006, h, d / 2, cor)
                    p.bloco(-w / 2 + 0.001, h * 0.74, -d / 2 - 0.005, w / 2 - 0.001, h + 0.008, d / 2 + 0.005, cor, 0.006)
                    p.bloco(-0.035, h * 0.55, d / 2 - 0.001, 0.035, h * 0.64, d / 2 + 0.0015, 'CharLens', em='d')
                    etiqueta(p, 0, h * 0.28, d / 2, min(0.15, w * 0.6), h * 0.32, 'Paper', True, 'Paper')
                x += w + 0.012
            else:
                n_ = rng.randint(2, 4)
                cor = rng.choice(tons)
                for q in range(n_):
                    if x + 0.075 > 0.575: break
                    h = 0.315
                    p.bloco(x, y, -0.15, x + 0.07, y + h, 0.135, cor)
                    p.bloco(x + 0.01, y + h * 0.48, 0.134, x + 0.06, y + h * 0.86, 0.1375, 'Paper', em='d')
                    p.torno([(0.012, 0), (0.012, 0.003)], 'MetalLight', 8, (x + 0.035, y + h * 0.2, 0.134), 'z', em='d')
                    x += 0.0725
                x += 0.02
            if rng.random() < 0.2: x += rng.uniform(0.06, 0.16)


@refaz('civ_cortina_leito', 0.17, 2.21, 2.20, 'cortina de leito de hospital em trilho com argolas', solido=None, variantes=2, familia='meridiano')
def cortinaLeito(p, rng, i):
    metal = 'WinterShade'
    for z in (-1.02, 1.02):
        p.torno([(0.085, 0), (0.085, 0.014), (0.03, 0.03), (0.022, 0.05), (0.018, 0.06), (0.018, 2.15)], metal, 14, (0, 0, z))
        p.torno([(0.026, 2.13), (0.03, 2.145), (0.03, 2.185), (0.012, 2.2)], 'SteelGrayDark', 12, (0, 0, z))
        for q in range(3): paraf(p, math.cos(math.tau * q / 3) * 0.062, 0.014, z + math.sin(math.tau * q / 3) * 0.062, 0.01, 'SteelGrayDark', 'y')
    p.cano([(0, 2.165, -1.02), (0, 2.165, 1.02)], 0.014, metal, 8)
    a, c, n = (-0.96, 0.96, 13) if i == 0 else (-0.96, -0.24, 11)
    cor = ('DeepPale', 'BossReserved03')[i]
    panoPregas(p, ((0, a), (0, c)), 0.4, 2.1, cor, 0.045 if i == 0 else 0.062, n, 0.007, n * 5, 3 + i)
    for q in range(n + 1):
        z = a + (c - a) * q / n
        argolaCano(p, (0, 2.142, z), 0.023, 0.003, 'SteelGrayDark', 'z', 8, 4, 'd')
        p.barra((0, 2.12, z), (0, 2.085, z), 0.012, 0.012, 'SteelGrayDark', em='d')
    if i: p.torno([(0.07, 1.05), (0.075, 1.07), (0.07, 1.09)], 'EyeWhite', 10, (0, 0, -0.6), em='d')


@refaz('civ_biombo', 1.85, 0.62, 1.77, 'biombo de enfermaria de três folhas com pano pregueado e rodízios', variantes=2, familia='meridiano')
def biomboCiv(p, rng, i):
    pts = [(-0.9, -0.15), (-0.32, 0.15), (0.32, -0.15), (0.9, 0.15)]
    metal = 'WinterShade'
    for k, (x, z) in enumerate(pts):
        p.cano([(x, 0.09, z), (x, 1.74, z)], 0.015, metal, 8)
        p.torno([(0.018, 1.735), (0.022, 1.75), (0.012, 1.77)], 'Rubber', 8, (x, 0, z))
        p.cano([(x, 0.075, z - 0.13), (x, 0.1, z - 0.09), (x, 0.1, z + 0.09), (x, 0.075, z + 0.13)], 0.013, metal, 6, 0.02)
        for s in (-1, 1):
            p.torno([(0.028, -0.011), (0.028, 0.011)], 'Rubber', 12, (x, 0.028, z + s * 0.13), 'x')
            p.bloco(x - 0.017, 0.028, z + s * 0.13 - 0.01, x + 0.017, 0.082, z + s * 0.13 + 0.01, 'SteelGrayDark', em='d')
        if 0 < k < 3:
            for y in (0.4, 1.62): p.torno([(0.022, y), (0.022, y + 0.07)], 'SteelGrayDark', 8, (x, 0, z), em='d')
    for k, ((x0, z0), (x1, z1)) in enumerate(zip(pts, pts[1:])):
        for y in (0.3, 1.7): p.cano([(x0, y, z0), (x1, y, z1)], 0.009, metal, 6)
        f = lambda t: (x0 + (x1 - x0) * t, z0 + (z1 - z0) * t)
        panoPregas(p, (f(0.04), f(0.96)), 0.292, 1.708, ('DeepPale', 'EyeWhite')[i], 0.017, 8, 0.006, 32, k + 1)
        for y in (0.3, 1.7): p.cano([f(0.05)[:1] + (y,) + f(0.05)[1:], f(0.95)[:1] + (y,) + f(0.95)[1:]], 0.0135, ('TrinitLight', 'BossReserved01')[i], 6, em='d')


@fino('civ_cartaz', 0.62, 0.03, 0.88, 'cartaz de aviso: lave as mãos, silêncio, primeiros socorros, vacina', onde='parede', solido=None, variantes=4, familia='meridiano')
def cartaz(p, rng, i):
    cor, fundo, titulo, rodape = (('BossReserved07', 'GlacierIce', 'LAVE AS MÃOS', 'ANTES E DEPOIS'), ('CrabShell', 'CharFur', 'SILÊNCIO', 'HOSPITAL'), ('PineMid', 'DeepPale', 'SOCORRO', 'LIGUE 192'), ('BruteDark', 'DuneLight', 'VACINE-SE', 'POSTO CENTRAL'))[i]
    p.bloco(-0.31, 0, 0, 0.31, 0.88, 0.006, 'CharLace')
    for y in (0.0, 0.862): p.bloco(-0.31, y, 0.0, 0.31, y + 0.018, 0.016, 'SteelGrayLight', 0.0)
    t = Pintura(p, -0.29, 0.03, 0.29, 0.85, 0.0125)
    k = t.w / t.h
    t.ret(0, 0.0, 1, 1, cor)
    t.ret(0.02, 0.135, 0.98, 0.83, fundo)
    if i == 0:
        t.pol([(0.3, 0.83), (0.42, 0.83), (0.42, 0.75), (0.62, 0.75), (0.7, 0.71), (0.7, 0.655), (0.6, 0.655), (0.6, 0.69), (0.3, 0.69)], 'SteelGrayLight')
        t.pol([(0.61, 0.65), (0.69, 0.65), (0.7, 0.44), (0.6, 0.44)], 'WaterShallow')
        for s, c in ((1, 'SkinDark'), (-1, 'Skin')):
            t.pol([(0.5 + s * a, b) for a, b in ((0.48, 0.2), (0.48, 0.32), (0.2, 0.44), (0.04, 0.49), (-0.14, 0.52), (-0.17, 0.49), (-0.05, 0.455), (-0.2, 0.44), (-0.21, 0.405), (-0.06, 0.405), (-0.19, 0.375), (-0.18, 0.34), (-0.04, 0.36), (-0.12, 0.315), (-0.09, 0.29), (0.05, 0.31), (0.2, 0.25))], c)
        for u, v, q in ((0.3, 0.58, 0.03), (0.38, 0.62, 0.02), (0.24, 0.52, 0.018), (0.78, 0.55, 0.026), (0.84, 0.48, 0.016), (0.46, 0.55, 0.022)): t.bola(u, v, q, 'EyeWhite', 14)
    elif i == 1:
        t.bola(0.5, 0.5, 0.36, 'CrabShell', 32)
        t.bola(0.5, 0.5, 0.31, 'EyeWhite', 32)
        t.pol([(0.36, 0.3), (0.5, 0.29), (0.55, 0.33), (0.7, 0.345), (0.71, 0.42), (0.74, 0.43), (0.73, 0.46), (0.75, 0.48), (0.8, 0.52), (0.74, 0.58), (0.74, 0.64), (0.64, 0.71), (0.46, 0.72), (0.34, 0.65), (0.31, 0.52), (0.36, 0.42)], 'Skin')
        t.pol([(0.74, 0.64), (0.64, 0.73), (0.44, 0.745), (0.31, 0.67), (0.27, 0.52), (0.34, 0.42), (0.42, 0.5), (0.46, 0.6), (0.62, 0.63)], 'WoodDark')
        t.bola(0.66, 0.565, 0.018, 'DeepBlack', 10)
        t.pol([(0.7, 0.5), (0.74, 0.5), (0.745, 0.3), (0.86, 0.24), (0.8, 0.17), (0.6, 0.2), (0.64, 0.3), (0.69, 0.32)], 'SkinDark')
    elif i == 2:
        t.pol([(0.18, 0.24), (0.82, 0.24), (0.82, 0.62), (0.18, 0.62)], 'EyeWhite')
        t.traco([(0.38, 0.62), (0.38, 0.7), (0.62, 0.7), (0.62, 0.62)], 0.03, 'LeadGray')
        t.ret(0.18, 0.24, 0.82, 0.27, 'WinterShade')
        t.pol([(0.44, 0.31), (0.56, 0.31), (0.56, 0.39), (0.68, 0.39), (0.68, 0.475), (0.56, 0.475), (0.56, 0.555), (0.44, 0.555), (0.44, 0.475), (0.32, 0.475), (0.32, 0.39), (0.44, 0.39)], 'CrabShell')
        for s in (-1, 1): t.ret(0.5 + s * 0.22 - 0.035, 0.59, 0.5 + s * 0.22 + 0.035, 0.64, 'LeadGray', False)
    else:
        with_ = lambda a, b: (0.52 + a * 0.76 - b * 0.65 * 0.7, 0.48 + a * 0.65 * k + b * 0.76 * k)
        t.pol([with_(a, b) for a, b in ((-0.22, -0.07), (0.2, -0.07), (0.2, 0.07), (-0.22, 0.07))], 'EyeWhite')
        t.pol([with_(a, b) for a, b in ((-0.2, -0.055), (0.05, -0.055), (0.05, 0.055), (-0.2, 0.055))], 'LabTeal')
        t.pol([with_(a, b) for a, b in ((-0.22, -0.02), (-0.28, -0.012), (-0.46, -0.003), (-0.46, 0.003), (-0.28, 0.012), (-0.22, 0.02))], 'LeadGray', False)
        t.pol([with_(a, b) for a, b in ((0.2, -0.1), (0.225, -0.1), (0.225, 0.1), (0.2, 0.1))], 'LeadGray', False)
        t.pol([with_(a, b) for a, b in ((0.225, -0.018), (0.36, -0.018), (0.36, 0.018), (0.225, 0.018))], 'WinterShade', False)
        t.pol([with_(a, b) for a, b in ((0.36, -0.06), (0.385, -0.06), (0.385, 0.06), (0.36, 0.06))], 'LeadGray')
        for q in range(4): t.pol([with_(a, b) for a, b in ((-0.15 + q * 0.07, 0.02), (-0.142 + q * 0.07, 0.02), (-0.142 + q * 0.07, 0.07), (-0.15 + q * 0.07, 0.07))], 'DeepBlack', False)
        t.sobe()
        t.pol([(0.13, 0.24), (0.105, 0.205), (0.13, 0.175), (0.155, 0.205)], 'WaterShallow')
    z = 0.0145
    p.texto(titulo, (0, 0.03 + 0.915 * 0.82, z), 0.075, 'EyeWhite', largura=0.5, em='d')
    p.texto(rodape, (0, 0.03 + 0.068 * 0.82, z), 0.046, 'EyeWhite', largura=0.46, em='d')


@refaz('civ_berco_hospital', 0.52, 0.86, 1.03, 'berço de maternidade em acrílico com manta, prateleira e rodízios', variantes=2, familia='meridiano')
def bercoHospital(p, rng, i):
    m = 'WinterShade'
    for s in (-1, 1):
        for z in (-0.37, 0.37):
            p.torno([(0.036, -0.012), (0.044, -0.007), (0.044, 0.007), (0.036, 0.012)], 'Rubber', 14, (s * 0.22, 0.044, z), 'x')
            p.bloco(s * 0.22 - 0.02, 0.05, z - 0.012, s * 0.22 + 0.02, 0.1, z + 0.012, 'SteelGrayDark', em='d')
            p.cano([(s * 0.22, 0.09, z), (s * 0.22, 0.73, z)], 0.013, m, 10)
        for y in (0.3, 0.73): p.cano([(s * 0.22, y, -0.37), (s * 0.22, y, 0.37)], 0.012, m, 8)
    for z in (-0.37, 0.37):
        for y in (0.3, 0.73): p.cano([(-0.22, y, z), (0.22, y, z)], 0.012, m, 8)
    chapaR(p, 0, 0.3, 0, 0.44, 0.016, 0.74, 0.02, 'EyeWhite', 0.004, 2)
    for k in range(3): chapaR(p, 0.02, 0.316 + k * 0.035, -0.18, 0.3 - k * 0.01, 0.036, 0.26, 0.02, ('DeepPale', 'EyeWhite', 'BossReserved03')[k], 0.01, 2)
    p.bloco(-0.13, 0.316, 0.1, 0.13, 0.43, 0.32, ('BossReserved03', 'ClothPink')[i], 0.02)
    chapaR(p, 0, 0.738, 0, 0.5, 0.03, 0.84, 0.05, 'EyeWhite', 0.008, 3)
    q4 = lambda e, y: [(a, y, c) for a, c in redondo(0.46 + e * 2, 0.8 + e * 2, 0.06, 3)]
    p.aneis([q4(0, 0.766), q4(0.018, 1.01), q4(0.03, 1.018), q4(0.024, 1.024), q4(0.012, 1.012), q4(-0.006, 0.768)], 'Glass', (False, False), em='v')
    chapaR(p, 0, 0.768, 0, 0.42, 0.06, 0.76, 0.05, 'EyeWhite', 0.02, 3)
    pano = ('BlossomPink', 'BossReserved03')[i]
    lencolDobras(p, -0.17, 0.17, -0.1, 0.33, 0.835, pano, 4 + i, 0.012, 0.012, 0.0, 8, 8)
    p.almofada((0, 0.85, -0.24), 0.26, 0.055, 0.18, 'EyeWhite', nx=4, nz=4)
    with p.frame(0, 0.96, 0.4185, 0, -4): chapaR(p, 0, 0, 0, 0.17, 0.006, 0.12, 0.012, 'Paper', 0.001, 2, eixo='z', liso=False), p.bloco(-0.06, 0.02, 0.005, 0.06, 0.035, 0.0095, pano, em='d')


@civ('civ_monitor_sinais', 0.46, 0.47, 1.48, solido=None, variantes=2)
def monitorSinais(p, rng, i):
    for k in range(4):
        a = math.tau * (k + 0.5) / 4
        p.barra((0, 0.08, 0), (math.cos(a) * 0.3, 0.06, math.sin(a) * 0.3), 0.04, 0.03, 'SteelGrayLight')
        p.torno([(0.02, -0.012), (0.03, 0), (0.02, 0.012)], 'Rubber', 8, (math.cos(a) * 0.29, 0.03, math.sin(a) * 0.29), 'x')
    p.cano([(0, 0.06, 0), (0, 1.16, 0)], 0.02, 'MetalLight', 8)
    p.bloco(-0.17, 0.72, -0.1, 0.17, 0.75, 0.2, 'EyeWhite', 0.01)
    p.bloco(-0.2, 1.14, -0.1, 0.2, 1.48, 0.12, 'EyeWhite', 0.025)
    p.bloco(-0.17, 1.2, 0.11, 0.1, 1.45, 0.128, 'ClothBlack')
    pts = [(-0.16, 1.36), (-0.1, 1.36), (-0.085, 1.42), (-0.07, 1.3), (-0.055, 1.36), (0.0, 1.36), (0.015, 1.42), (0.03, 1.3), (0.045, 1.36), (0.09, 1.36)] if i == 0 else [(-0.16, 1.34), (0.09, 1.34)]
    p.cano([(x, y, 0.131) for x, y in pts], 0.004, 'ToxicGlow' if i == 0 else 'LightBladeRed', 4, em='g')
    for k in range(3): p.torno([(0.012, 0), (0.012, 0.012)], ('ClothRed', 'PlasterOchre', 'LabTeal')[k], 8, (0.145, 1.24 + k * 0.08, 0.119), 'z')


@refaz('civ_mala_viagem', 0.70, 0.59, 0.61, 'mala de viagem fechada ou aberta com roupa', solido=None, pegada=(-0.35, 0, -0.29, 0.35, 0.6, 0.29), variantes=2, familia='meridiano')
def malaViagem(p, rng, i):
    cor = ('Leather', 'AirlinerTeal')[i]
    correia = ('RootDark', 'Leather')[i]
    if i == 0:
        chapaR(p, 0, 0, 0, 0.68, 0.23, 0.46, 0.04, cor, 0.016, 3)
        p.cano([(a, 0.12, c) for a, c in redondo(0.684, 0.464, 0.04, 3)], 0.005, 'Brass', 5, fechado=True)
        for s in (-1, 1):
            p.bloco(s * 0.2 - 0.022, 0.002, -0.238, s * 0.2 + 0.022, 0.238, 0.238, correia, 0.006)
            p.bloco(s * 0.2 - 0.028, 0.13, 0.236, s * 0.2 + 0.028, 0.18, 0.246, 'Brass', em='d')
        p.cano([(-0.075, 0.1, 0.226), (-0.06, 0.1, 0.27), (0.06, 0.1, 0.27), (0.075, 0.1, 0.226)], 0.012, correia, 8, 0.02)
        p.bloco(-0.12, 0.228, -0.1, 0.03, 0.2325, 0.02, 'Paper', em='d')
        return
    q4 = lambda w, d, y: [(a, y, c) for a, c in redondo(w, d, 0.04, 3)]
    p.aneis([q4(0.66, 0.42, 0), q4(0.68, 0.44, 0.012), q4(0.68, 0.44, 0.16), q4(0.66, 0.42, 0.16), q4(0.65, 0.41, 0.03)], lambda a, q: cor if a < 3 else 'PlasterPeach', liso=False)
    for q, (x, z, w, d, c) in enumerate(((-0.17, 0.0, 0.28, 0.36, 'EyeWhite'), (0.15, -0.08, 0.3, 0.2, 'ClothRed'), (0.15, 0.12, 0.3, 0.16, 'Denim'))):
        for k in range(2): chapaR(p, x, 0.024 + k * 0.06, z, w - k * 0.02, 0.062, d - k * 0.02, 0.03, c, 0.018, 2)
    with p.frame(0, 0.16, -0.225, 0, -74):
        with p.frame(0, 0, 0.22): p.aneis([q4(0.65, 0.41, 0.03), q4(0.66, 0.42, 0.0), q4(0.68, 0.44, 0.0), q4(0.68, 0.44, 0.08), q4(0.66, 0.42, 0.092)], lambda a, q: 'PlasterPeach' if a < 1 else cor, liso=False)
    for x in (-0.22, 0.22): p.torno([(0.012, x - 0.03), (0.012, x + 0.03)], 'Brass', 8, (0, 0.16, -0.225), 'x')
    p.cano([(-0.075, 0.09, 0.216), (-0.06, 0.09, 0.26), (0.06, 0.09, 0.26), (0.075, 0.09, 0.216)], 0.012, correia, 8, 0.02)


@civ('civ_papeis_chao', 1.64, 1.77, 0.01, solido=None, variantes=2)
def papeisChao(p, rng, i): velha(p, rng, ZM_deserto_pecas.papeis, r=0.75, n=12)


@civ('civ_maquina_lanche', 0.93, 0.84, 1.87, frente=0.7)
def maquinaLanche(p, rng, i): velha(p, rng, ZM_deserto_pecas.maquina_lanche, cor='LabTeal')


@fino('mesa_reuniao_civ', 3.40, 1.30, 0.75, tampos=[(0.75, -1.5, 1.5, -0.5, 0.5)], familia='meridiano')
def mesaReuniao(p, rng, i):
    borda = lambda f: [(sx * (x - (f if x > 1.4 else 0)), sz * (z - f)) for sx, sz, lista in ((1, 1, ((1.7, 0.36), (1.66, 0.45), (1.58, 0.51), (1.2, 0.575), (0.7, 0.63), (0.0, 0.65))), (-1, 1, ((0.7, 0.63), (1.2, 0.575), (1.58, 0.51), (1.66, 0.45), (1.7, 0.36))), (-1, -1, ((1.7, 0.36), (1.66, 0.45), (1.58, 0.51), (1.2, 0.575), (0.7, 0.63), (0.0, 0.65))), (1, -1, ((0.7, 0.63), (1.2, 0.575), (1.58, 0.51), (1.66, 0.45), (1.7, 0.36)))) for x, z in lista]
    f = lambda y, e: [(u, y, v) for u, v in borda(e)]
    p.aneis([f(0.69, 0.03), f(0.698, 0.008), f(0.712, 0.0), f(0.738, 0.0), f(0.747, 0.006), f(0.75, 0.016), f(0.75, 0.075), f(0.75, 0.085)], lambda q, k: 'WoodDark' if q != 6 else 'Brass', (True, False))
    p.face([(u, 0.75, -v) for u, v in borda(0.085)], 'RoofShingle')
    for s in (-1, 1):
        g = lambda y, w, d, r=0.06: [(s * 1.02 + u, y, v) for u, v in cantosFina(w, d, r, 3)]
        p.aneis([g(0, 0.5, 0.86), g(0.05, 0.5, 0.86), g(0.07, 0.44, 0.8), g(0.09, 0.36, 0.7), g(0.6, 0.36, 0.7), g(0.64, 0.42, 0.78), g(0.69, 0.44, 0.8)], lambda q, k: 'RootDark' if q < 2 else 'WoodDark')
        for sx in (-1, 1): p.bloco(s * 1.02 + sx * 0.18 - 0.006, 0.15, -0.26, s * 1.02 + sx * 0.18 + 0.006, 0.54, 0.26, 'RoofShingle', 0.006)
        for sz in (-1, 1): p.bloco(s * 1.02 - 0.11, 0.15, sz * 0.35 - 0.006, s * 1.02 + 0.11, 0.54, sz * 0.35 + 0.006, 'RoofShingle', 0.006)
    varreFina(p, [(-0.86, 0.3, 0), (0.86, 0.3, 0)], 0.07, 0.16, 'WoodDark', (0, 0, 1), 0.015)
    p.torno([(0.03, 0.748), (0.03, 0.7535), (0.022, 0.754)], 'Brass', 12, (0, 0, 0), em='d')


@refaz('civ_catre_cela', 2.00, 0.87, 0.68, 'catre de cela: laje de concreto, colchão listrado, travesseiro e manta', variantes=2, familia='meridiano')
def catreCela(p, rng, i):
    p.bloco(-1.0, 0.35, -0.43, 1.0, 0.44, 0.43, 'ConcreteDark', 0.018)
    for x in (-0.78, 0.78): p.prisma([(-0.42, 0), (0.3, 0), (0.4, 0.36), (-0.42, 0.36)], 'x', x - 0.1, x + 0.1, 'Concrete', encolhe=0.012)
    for q in range(9):
        x = -0.2 + q * 0.035
        if q % 5 == 4: p.barra((x - 0.15, 0.375, 0.4312), (x - 0.02, 0.42, 0.4312), 0.006, 0.003, 'CastleStoneLight', em='d')
        else: p.bloco(x, 0.375, 0.429, x + 0.005, 0.42, 0.4325, 'CastleStoneLight', em='d')
    base, lista = (('BossReserved03', 'EyeWhite'), ('KhakiLight', 'KhakiDark'))[i]
    n = 14
    perfil = lambda x, e: [(x, y, z) for z, y in ((-0.385 + e, 0.455), (-0.4 + e, 0.48), (-0.4 + e, 0.535), (-0.38 + e, 0.558))] + [(x, 0.566 - 0.005 * abs(math.sin(k * 1.4 + x * 5)), -0.38 + e + (0.76 - 2 * e) * k / n) for k in range(1, n)] + [(x, y, z) for z, y in ((0.38 - e, 0.558), (0.4 - e, 0.535), (0.4 - e, 0.48), (0.385 - e, 0.455))]
    p.aneis([perfil(x, e) for x, e in ((-0.965, 0.03), (-0.95, 0.0), (-0.4, 0.0), (0.2, 0.0), (0.95, 0.0), (0.965, 0.03))], lambda a, k: lista if 3 <= k < 3 + n and k % 2 else base, liso=True)
    for y in (0.47, 0.55): p.cano([(x, y, z) for x, z in redondo(1.915, 0.806, 0.03, 2)], 0.007, lista, 5, fechado=True, em='d')
    p.almofada((-0.7, 0.605, 0.0), 0.36, 0.13, 0.6, 'EyeWhite', (5, 0, 4), nx=6, nz=6)
    if i == 0:
        for k in range(3):
            with p.frame(0.63 + 0.006 * k, 0.562 + k * 0.026, 0.0, rng.uniform(-3, 3)): coxim(p, 0, 0, 0, 0.42 - k * 0.012, 0.03, 0.56 - k * 0.02, ('ClothGray', 'ClothGray', 'SteelGrayDark')[k], None, 0.05, 0.2)
    else: lencolDobras(p, 0.0, 0.93, -0.36, 0.4, 0.566, 'ClothGray', 5, 0.016, 0.014, 0.2, 14, 9)


@civ('civ_mostrador_torre', 2.67, 0.18, 2.67, onde='parede', solido=None)
def mostradorTorre(p, rng, i):
    p.torno([(1.34, 0), (1.34, 0.1), (1.24, 0.17), (1.14, 0.12), (1.14, 0.06)], 'PlasterWhite', 28, (0, 1.35, 0), 'z')
    p.torno([(1.15, 0.05), (1.15, 0.075)], 'EyeWhite', 28, (0, 1.35, 0), 'z', em='g')
    for k in range(12):
        a = math.tau * k / 12
        grande = True
        r0, r1 = (0.8, 1.04) if grande else (0.99, 1.04)
        p.barra((math.sin(a) * r0, 1.35 + math.cos(a) * r0, 0.08), (math.sin(a) * r1, 1.35 + math.cos(a) * r1, 0.08), 0.075 if grande and k % 3 == 0 else 0.05 if grande else 0.016, 0.014, 'ClothBlack', giro=0)
    for a, comp, larg, z in ((math.radians(-80.5), 0.6, 0.1, 0.105), (math.radians(-246), 0.93, 0.07, 0.13)):
        d = Vector((math.sin(a), math.cos(a)))
        n = Vector((d.y, -d.x))
        pts = [d * -0.2 + n * larg * 0.5, d * -0.2 - n * larg * 0.5, d * comp * 0.7 - n * larg * 0.6, d * comp, d * comp * 0.7 + n * larg * 0.6]
        p.prisma([(q.x, 1.35 + q.y) for q in pts], 'z', z, z + 0.016, 'ClothBlack')
    p.torno([(0.08, 0.07), (0.08, 0.16), (0.03, 0.18)], 'Brass', 14, (0, 1.35, 0), 'z')


@civ('civ_maquina_relogio', 1.82, 1.00, 2.03, frente=0.5)
def maquinaRelogio(p, rng, i):
    for x in (-0.86, 0.86):
        for z in (-0.45, 0.45): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 1.5, z + 0.05, 'PaintGreen', 0.01)
        for y in (0.1, 1.45): p.bloco(x - 0.04, y - 0.05, -0.4, x + 0.04, y + 0.05, 0.4, 'PaintGreen', 0.01)
    for z in (-0.45, 0.45):
        for y in (0.1, 0.62, 1.45): p.bloco(-0.82, y - 0.045, z - 0.035, 0.82, y + 0.045, z + 0.035, 'PaintGreen', 0.01)
    for z in (-0.45, 0.45):
        for x, y0, y1, y in ((-0.42, 0.62, 1.45, 1.0), (0.1, 0.62, 1.45, 1.12), (0.48, 0.62, 1.45, 0.98), (-0.1, 0.1, 0.62, 0.5)):
            p.bloco(x - 0.028, y0, z - 0.022, x + 0.028, y1, z + 0.022, 'PaintGreen', 0.006)
            p.torno([(0.045, z - 0.032), (0.045, z + 0.032)], 'Brass', 14, (x, y, 0), 'z')
    for x, y, r, z, n, cor in ((-0.42, 1.0, 0.4, 0.28, 20, 'Brass'), (0.1, 1.12, 0.22, 0.2, 12, 'BrassDark'), (0.48, 0.98, 0.28, 0.28, 14, 'Brass'), (-0.1, 0.5, 0.26, 0.12, 13, 'Brass')):
        engrenagem(p, x, y, z, r, 0.045, n, cor, 0.3)
        p.cano([(x, y, -0.44), (x, y, 0.44)], 0.02, 'SteelGrayLight', 8)
    for x, y in ((-0.42, 1.0), (0.48, 0.98)):
        p.torno([(0.15, -0.32), (0.15, -0.3), (0.11, -0.3), (0.11, 0.04), (0.15, 0.04), (0.15, 0.06)], 'WoodDark', 14, (x, y, 0), 'z')
        for k in range(6): p.torno([(0.12, -0.26 + k * 0.045), (0.123, -0.245 + k * 0.045), (0.12, -0.23 + k * 0.045)], 'Rope', 12, (x, y, 0), 'z', tampas=(False, False))
        p.cano([(x + 0.12, y, -0.1), (x + 0.12, 0.42, -0.1)], 0.009, 'Rope', 5)
        p.torno([(0.02, 0.0), (0.09, 0.02), (0.09, 0.3), (0.02, 0.34)], 'MetalDark', 12, (x + 0.12, 0.1, -0.1))
    p.cano([(0.1, 1.12, 0.2), (0.1, 1.98, 0.2)], 0.02, 'SteelGrayLight', 8)
    engrenagem(p, 0.1, 1.72, 0.2, 0.16, 0.04, 9, 'BrassDark')
    p.bloco(-0.28, 1.95, 0.1, 0.48, 2.03, 0.3, 'PaintGreen', 0.02)
    p.cano([(0.1, 0.92, 0.42), (0.1, 0.2, 0.42)], 0.012, 'SteelGrayLight', 6)
    p.torno([(0.02, -0.025), (0.13, -0.012), (0.13, 0.012), (0.02, 0.025)], 'Brass', 18, (0.1, 0.24, 0.42), 'z')


@refaz('civ_guiche', 2.02, 0.74, 2.32, 'guichê de madeira com vidro, grade de latão e placa', frente=0.6, tampos=[(1.08, -0.9, 0.9, 0.06, 0.32)], familia='meridiano')
def guiche(p, rng, i):
    p.bloco(-1.0, 0, -0.23, 1.0, 0.09, 0.22, 'RoofShingleDark')
    p.bloco(-0.985, 0.08, -0.22, 0.985, 1.04, 0.22, 'WoodDark', 0.01)
    for x in (-0.985, -0.33, 0.33, 0.985):
        a, c = x - 0.045 if x > -0.9 else x, x + 0.045 if x < 0.9 else x
        p.bloco(a, 0.09, 0.2, c, 1.03, 0.255, 'WoodLight', 0.008)
    for y in (0.09, 0.93): p.bloco(-0.98, y, 0.2, 0.98, y + 0.1, 0.248, 'WoodLight', 0.007)
    for x in (-0.657, 0, 0.657):
        with p.frame(x, 0.56, 0.218):
            q4 = lambda w, h, z: [(-w, -h, z), (w, -h, z), (w, h, z), (-w, h, z)]
            p.aneis([q4(0.27, 0.36, -0.01), q4(0.27, 0.36, 0.006), q4(0.21, 0.3, 0.026), q4(0.17, 0.26, 0.026)], 'WoodDark')
    chapaR(p, 0, 1.035, 0.0, 2.02, 0.045, 0.74, 0.025, 'Marble', 0.01, 3)
    p.bloco(-0.99, 1.0, 0.2, 0.99, 1.036, 0.29, 'WoodLight', 0.01)
    for x in (-0.95, -0.36, 0.36, 0.95):
        p.bloco(x - 0.045, 1.078, -0.045, x + 0.045, 1.18, 0.045, 'WoodDark', 0.008)
        p.torno([(0.032, 1.175), (0.038, 1.2), (0.026, 1.22), (0.034, 1.3), (0.036, 1.5), (0.028, 1.84), (0.024, 1.88), (0.036, 1.9), (0.036, 1.925), (0.026, 1.94)], 'WoodLight', 12, (x, 0, 0))
        p.bloco(x - 0.045, 1.935, -0.045, x + 0.045, 2.05, 0.045, 'WoodDark', 0.008)
    p.bloco(-0.99, 2.03, -0.06, 0.99, 2.24, 0.06, 'WoodDark', 0.01)
    p.prisma([(-0.06, 2.235), (0.06, 2.235), (0.085, 2.28), (0.1, 2.29), (0.1, 2.32), (-0.1, 2.32), (-0.1, 2.29), (-0.085, 2.28)], 'x', -1.01, 1.01, 'WoodLight')
    chapaR(p, 0, 2.135, 0.055, 0.78, 0.018, 0.15, 0.02, 'Brass', 0.004, 2, eixo='z', liso=False)
    chapaR(p, 0, 2.135, 0.07, 0.74, 0.007, 0.115, 0.015, 'WoodDark', 0.001, 2, eixo='z', liso=False)
    p.texto('GUICHÊ', (0, 2.13, 0.079), 0.062, 'Brass', em='d', largura=0.5)
    for a, c in ((-0.905, -0.405), (0.405, 0.905)):
        p.bloco(a, 1.078, -0.006, c, 2.035, 0.006, 'Glass', em='v')
        for y in (1.09, 2.02): p.bloco(a - 0.01, y - 0.014, -0.014, c + 0.01, y + 0.014, 0.014, 'WoodLight', em='d')
    p.bloco(-0.315, 1.42, -0.014, 0.315, 1.45, 0.014, 'Brass')
    p.bloco(-0.315, 1.448, -0.004, 0.315, 2.035, 0.004, 'Glass', em='v')
    for q in range(7):
        x = -0.27 + q * 0.09
        p.cano([(x, 1.44, 0.016), (x, 2.035, 0.016)], 0.0065, 'Brass', 6)
        p.bola((x, 1.735, 0.016), 0.013, 'Brass', 0, em='d')
    p.bloco(-0.24, 1.079, -0.12, 0.24, 1.092, 0.14, 'Brass', 0.0)
    p.bloco(-0.2, 1.09, -0.09, 0.2, 1.0975, 0.11, 'WoodDark', em='d')


@civ('civ_brasao_porto', 1.48, 0.19, 1.70, onde='parede', solido=None)
def brasaoPorto(p, rng, i):
    borda = [(-0.72, 1.6), (0.72, 1.6), (0.72, 0.8), (0.6, 0.45), (0.34, 0.16), (0, 0.0), (-0.34, 0.16), (-0.6, 0.45), (-0.72, 0.8)]
    p.prisma(borda, 'z', 0, 0.09, 'AgedGold', encolhe=0.02)
    p.prisma([(x * 0.89, 0.84 + (y - 0.84) * 0.89) for x, y in borda], 'z', 0.08, 0.112, 'PlasterSky')
    p.prisma([(-0.62, 0.62), (-0.45, 0.68), (-0.3, 0.62), (-0.15, 0.68), (0, 0.62), (0.15, 0.68), (0.3, 0.62), (0.45, 0.68), (0.62, 0.62), (0.53, 0.46), (0.3, 0.22), (0, 0.08), (-0.3, 0.22), (-0.53, 0.46)], 'z', 0.11, 0.13, 'ClothNavy')
    p.prisma([(-0.32, 0.66), (0.3, 0.66), (0.16, 0.76), (-0.18, 0.77)], 'z', 0.128, 0.146, 'PlasterOchre')
    p.cano([(-0.06, 0.74, 0.14), (-0.02, 1.0, 0.14), (0.07, 1.24, 0.14)], [0.045, 0.032, 0.026], 'WoodLight', 7)
    for a, r in ((10, 0.34), (50, 0.28), (95, 0.22), (135, 0.3), (172, 0.36), (205, 0.24), (-25, 0.24)):
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a))
        p.cano([(0.07, 1.24, 0.14), (0.07 + c * r * 0.55, 1.26 + s * r * 0.75, 0.15), (0.07 + c * r, 1.18 + s * r * 0.55, 0.14)], [0.018, 0.034, 0.006], 'PaintGreen', 5, achata=0.6)
    for x in (0.02, 0.12): p.torno([(0.01, 0.13), (0.045, 0.15), (0.045, 0.17), (0.01, 0.19)], 'WoodDark', 8, (x, 1.17, 0), 'z')
    p.prisma([(-0.74, 1.58), (0.74, 1.58), (0.74, 1.7), (0.45, 1.7), (0.45, 1.64), (0.15, 1.64), (0.15, 1.7), (-0.15, 1.7), (-0.15, 1.64), (-0.45, 1.64), (-0.45, 1.7), (-0.74, 1.7)], 'z', 0, 0.12, 'AgedGold')


@civ('civ_luz_policia', 0.26, 0.40, 0.38, onde='parede', solido=None, luz=(0, 0.2, 0.6))
def luzPolicia(p, rng, i):
    p.bloco(-0.09, 0.08, 0, 0.09, 0.34, 0.03, 'MetalDark', 0.008)
    p.cano([(0, 0.12, 0.02), (0, 0.06, 0.12), (0, 0.06, 0.25), (0, 0.12, 0.27)], 0.016, 'MetalDark', 7, 0.04)
    p.torno([(0.08, 0.1), (0.1, 0.13), (0.1, 0.15)], 'MetalDark', 14, (0, 0, 0.27))
    p.torno([(0.085, 0.15), (0.13, 0.23), (0.12, 0.31), (0.06, 0.37)], 'Electric', 14, (0, 0, 0.27), em='g')
    p.torno([(0.07, 0.365), (0.05, 0.4), (0.01, 0.42)], 'MetalDark', 12, (0, 0, 0.27))


@refaz('civ_balcao', 2.66, 0.87, 1.20, 'balcão de atendimento; público em +z, atendente em -z', frente=0.6, tampos=[(0.78, -1.1, 0.4, -0.36, 0.0)], variantes=3, familia='meridiano')
def balcaoCiv(p, rng, i):
    corpo_, faixa, tampo, ripa = (('EyeWhite', 'LabTeal', 'Marble', 'WinterShade'), ('WoodDark', 'BossReserved02', 'Marble', 'PlankDark'), ('WoodLight', 'WoodDark', 'Marble', 'PlankLight'))[i]
    p.bloco(-1.28, 0, 0.04, 1.28, 0.1, 0.31, 'SteelGrayDark')
    p.bloco(-1.3, 0.095, 0.02, 1.3, 1.09, 0.345, corpo_, 0.01)
    p.bloco(-1.306, 0.13, 0.34, 1.306, 0.19, 0.362, faixa, 0.006)
    p.bloco(-1.306, 0.93, 0.34, 1.306, 0.97, 0.362, faixa, 0.006)
    for k in range(3):
        x = -0.866 + k * 0.866
        chapaR(p, x, 0.56, 0.342, 0.8, 0.014, 0.66, 0.02, corpo_, 0.005, 1, eixo='z', liso=False)
        if k != 1:
            for q in range(9): p.prisma([(x - 0.34 + q * 0.0755, 0.354), (x - 0.29 + q * 0.0755, 0.354), (x - 0.3 + q * 0.0755, 0.374), (x - 0.33 + q * 0.0755, 0.374)], 'y', 0.27, 0.85, ripa)
    chapaR(p, 0, 0.56, 0.354, 0.7, 0.012, 0.3, 0.03, faixa, 0.003, 2, eixo='z', liso=False)
    p.texto('ATENDIMENTO', (0, 0.56, 0.368), 0.085, 'EyeWhite', em='d', largura=0.54)
    chapaR(p, 0, 1.085, 0.205, 2.66, 0.045, 0.45, 0.03, tampo, 0.01, 3)
    for s in (-1, 1): p.bloco(ordena(s * 1.26, s * 1.3)[0], 0, -0.4, ordena(s * 1.26, s * 1.3)[1], 0.74, 0.04, corpo_, 0.006)
    p.bloco(-1.3, 0.735, -0.43, 1.3, 0.78, 0.03, 'WoodLight', 0.01)
    p.bloco(-0.62, 0.08, -0.4, -0.2, 0.74, 0.03, corpo_, 0.006)
    for q in range(3):
        y = 0.1 + q * 0.21
        with p.frame(-0.41, y, -0.4, 180):
            chapaR(p, 0, 0.098, -0.002, 0.39, 0.018, 0.19, 0.01, corpo_, 0.004, 1, eixo='z', liso=False)
            puxador(p, 0, 0.12, 0.016, 0.12, 'SteelGrayLight', sai=0.018)
    with p.frame(0.72, 0.78, -0.17, 172):
        chapaR(p, 0, 0, 0, 0.26, 0.02, 0.24, 0.03, 'Bone', 0.005, 2)
        p.torno([(0.06, 0.015), (0.045, 0.045)], 'Bone', 12)
        q4 = lambda w, h, z: [(a, 0.215 + c, z) for a, c in redondo(w, h, 0.025, 2)]
        p.aneis([q4(0.16, 0.14, -0.19), q4(0.2, 0.18, -0.16), q4(0.33, 0.29, -0.02), q4(0.365, 0.335, 0.0), q4(0.365, 0.335, 0.12), q4(0.345, 0.315, 0.135), q4(0.3, 0.255, 0.137), q4(0.285, 0.24, 0.125)], 'Bone', (True, False))
        p.aneis([q4(0.29, 0.245, 0.122), q4(0.2, 0.16, 0.129)], 'DeepBlack')
        for q in range(4): p.bloco(-0.11, 0.28 - q * 0.032, 0.1285, -0.11 + (0.17, 0.12, 0.19, 0.08)[q], 0.288 - q * 0.032, 0.132, 'LightBladeGreen', em='g')
    with p.frame(0.72, 0.78, -0.37, 180):
        p.prisma([(-0.06, 0), (0.05, 0), (0.05, 0.012), (-0.06, 0.03)], 'x', -0.19, 0.19, 'Bone')
        for r in range(3): p.bloco(-0.17, 0.012 + 0.006 * (2 - r), -0.045 + r * 0.03, 0.17, 0.02 + 0.0065 * (2 - r), -0.022 + r * 0.03, 'WinterShade', em='d')
    p.torno([(0.045, 0), (0.045, 0.012), (0.038, 0.014), (0.034, 0.034), (0.018, 0.048), (0.006, 0.052), (0.005, 0.062)], 'Brass', 14, (1.0, 1.13, 0.22), em='d')


@civ('civ_mapa_ilha', 1.80, 0.08, 1.30, onde='parede', solido=None)
def mapaIlha(p, rng, i):
    p.bloco(-0.9, 0, 0, 0.9, 1.3, 0.025, 'WoodDark', 0.006)
    p.bloco(-0.85, 0.05, 0.024, 0.85, 1.25, 0.031, 'PlasterSky')
    costa = [(math.cos(math.tau * k / 22) * (0.56 + 0.1 * math.sin(k * 1.7) + 0.05 * math.cos(k * 3.1)), 0.64 + math.sin(math.tau * k / 22) * (0.4 + 0.06 * math.sin(k * 2.3))) for k in range(22)]
    for f, z, cor in ((1.05, 0.036, 'PlasterCream'), (0.97, 0.05, 'PlasterMint')): p.prisma([(x * f, 0.64 + (y - 0.64) * f) for x, y in costa], 'z', z - 0.02, z, cor)
    p.prisma([(-0.24, 0.72), (-0.06, 0.62), (0.08, 0.74), (0.02, 0.92), (-0.14, 0.95)], 'z', 0.036, 0.058, 'PaintGreen')
    for a, c in (((-0.4, 0.5), (-0.05, 0.5)), ((-0.05, 0.5), (0.3, 0.42)), ((0.3, 0.42), (0.36, 0.78)), ((-0.05, 0.5), (0.02, 0.34))): p.barra((*a, 0.056), (*c, 0.056), 0.016, 0.02, 'ClothRed')
    for x, y in ((0.02, 0.34), (-0.4, 0.5), (0.36, 0.78)): p.torno([(0.024, 0.037), (0.024, 0.076)], 'ClothRed', 10, (x, y, 0), 'z')
    p.bloco(0.42, 1.08, 0.03, 0.82, 1.2, 0.036, 'Paper')


@civ('civ_jardineira', 2.4, 0.62, 0.95, variantes=2, pegada=(-1.2, 0, -0.31, 1.2, 0.95, 0.31))
def jardineira(p, rng, i):
    fm.livre(p)
    cor, aro = (('PlasterMint', 'EyeWhite'), ('EyeWhite', 'LabTeal'))[i]
    borda = lambda w, d, y: [(u, y, v) for u, v in fm.redondo(w, d, 0.05, 4)]
    p.aneis([borda(2.28, 0.32, 0.0), borda(2.28, 0.32, 0.045), borda(2.36, 0.38, 0.05), borda(2.38, 0.4, 0.065), borda(2.38, 0.4, 0.36), borda(2.4, 0.42, 0.37), borda(2.4, 0.42, 0.415), borda(2.38, 0.4, 0.43), borda(2.3, 0.32, 0.43), borda(2.28, 0.3, 0.415), borda(2.28, 0.3, 0.37)], lambda a, k: 'SteelGrayDark' if a < 2 else aro if a > 3 else cor, (True, False), True)
    p.aneis([borda(2.285, 0.305, 0.375), borda(2.0, 0.16, 0.395)], 'Soil', (False, True), True)
    for q in range(8):
        x, s = -0.97 + q * 0.277, 'k'
        if q % 2 == i:
            for k in range(8):
                a, r = k * 2.4, 0.018 * math.sqrt(k)
                fm.folhaViva(p, (x + math.cos(a) * r * 1.6, 0.37, math.sin(a) * r * 1.6), 90 - math.degrees(a), 0.1, 0.07, ('JungleGrassDark', 'JungleGrass')[k % 2], ('BlossomYellowDark', 'Cactus')[k % 2], sobe=5.6 - 0.36 * k, cai=0.4, n=4, cabo=0.75, vinco=0.5, torce=0.7)
        else: fm.florDe(p, x, 0.38, 0, ('bromelia', 'agapanto')[i], q // 2, (0.95, 0.72)[i], q + i, q * 40, s)
    for q in range(12): fm.forracao(p, -1.05 + q * 0.19, 0.378, (0.08, -0.08)[q % 2], 0.12, ('LeafMid', 'BushGreen', 'LeafLight'), semente=q, em='k', n=5)


@refaz('civ_luminaria', 1.32, 0.28, 0.14, 'luminária de escritório com aletas de alumínio e dois tubos', onde='teto', solido=None, luz=(0, -0.45, 0), familia='meridiano')
def luminariaCiv(p, rng, i):
    p.prisma([(-0.08, 0), (0.08, 0), (0.138, -0.045), (0.138, -0.136), (0.13, -0.136), (0.126, -0.056), (0.06, -0.026), (-0.06, -0.026), (-0.126, -0.056), (-0.13, -0.136), (-0.138, -0.136), (-0.138, -0.045)], 'x', -0.638, 0.638, 'EyeWhite')
    for s in (-1, 1):
        p.prisma([(-0.082, 0), (0.082, 0), (0.14, -0.044), (0.14, -0.138), (-0.14, -0.138), (-0.14, -0.044)], 'x', s * 0.63, s * 0.65, 'EyeWhite', encolhe=0.003)
        for z in (-0.064, 0.064): p.torno([(0.021, s * 0.636), (0.021, s * 0.605), (0.017, s * 0.6)], 'EyeWhite', 8, (0, -0.078, z), 'x')
        parafs(p, [(s * 0.65, -0.05, z) for z in (-0.07, 0.07)], 0.008, 'MetalLight', 'x', s)
    for z in (-0.064, 0.064): p.torno([(0.0155, -0.604), (0.0155, 0.604)], 'LabWhite', 8, (0, -0.078, z), 'x', em='g')
    p.prisma([(-0.012, -0.09), (0.012, -0.09), (0.003, -0.134), (-0.003, -0.134)], 'x', -0.634, 0.634, inox)
    for q in range(9):
        x = -0.56 + q * 0.14
        p.prisma([(-0.128, -0.1), (0.128, -0.1), (0.13, -0.133), (-0.13, -0.133)], 'x', x - 0.0025, x + 0.0025, inox, em='d')


@refaz('civ_ambulancia', 2.47, 5.00, 2.51, 'ambulância; frente em +z', solido=[(-1.0, 0, -2.4, 1.0, 2.2, 1.35), (-1.0, 0, 1.35, 1.0, 1.25, 2.4)], centra='', familia='meridiano')
def ambulancia(p, rng, i):
    br, W = 'EyeWhite', 0.985
    rodas = ((-1.5, 0.38), (1.6, 0.38))
    baixo = lateralArcos(-2.36, 2.3, 0.36, [(z, y, 0.46) for z, y in rodas], [(2.4, 0.5), (2.41, 0.86), (2.34, 1.04), (1.86, 1.2), (1.5, 1.27), (-2.4, 1.27), (-2.4, 0.5)])
    carroceria(p, baixo, W, br, 0.03)
    p.bloco(-0.93, 0.3, -1.05, 0.93, 0.5, 1.15, 'MetalDark')
    p.bloco(-0.7, 0.34, -2.2, 0.7, 0.6, 2.2, 'MetalDark')
    alto = [(-2.4, 1.25), (1.5, 1.25), (0.98, 2.07), (0.8, 2.18), (-2.25, 2.22), (-2.38, 2.12)]
    x0 = lambda y: W - 0.075 * max(0, (y - 1.25)) / 0.95
    p.aneis([[(s * (x0(v) - 0.03 * (not e)), v - e * (v > 1.3), u - e * (1 if u > 0 else -1) * (v > 1.3)) for u, v in alto] for s, e in ((-1, 0.03), (-1, 0), (1, 0), (1, 0.03))], br)
    for s in (-1, 1):
        for z, y in rodas:
            rodado(p, s * 0.86, 0.36, z, 0.36, 0.23, 'WinterShade', lado=s)
            arcoRoda(p, s * (W - 0.004), y, z, 0.44, s, 'WinterShade', 0.03)
        p.torno([(0.05, s * 0.6), (0.05, s * 0.86)], 'MetalDark', 8, (0, 0.36, rodas[0][0]), 'x')
        incl = math.degrees(math.atan2(0.075, 0.95))
        with p.frame(s * W, 1.25, 0, 0, 0, s * incl):
            vidroLado(p, s * 0.001, [(0.42, 0.1), (1.33, 0.1), (0.93, 0.72), (0.42, 0.72)], s)
            vidroLado(p, s * 0.001, [(-1.7, 0.16), (-0.62, 0.16), (-0.62, 0.7), (-1.7, 0.7)], s, vidro='WinterShade')
            for y in (0.34, 0.52): p.bloco(ordena(s * 0.01, s * 0.018)[0], y, -1.66, ordena(s * 0.01, s * 0.018)[1], y + 0.02, -0.66, 'EyeWhite', em='d')
            for b, h in ((0.055, 0.17), (0.17, 0.055)): p.bloco(ordena(-s * 0.004, s * (0.006 + b * 0.02))[0], 0.43 - h, -0.12 - b, ordena(-s * 0.004, s * (0.006 + b * 0.02))[1], 0.43 + h, -0.12 + b, 'Red')
        ladoX = lambda a, c: ordena(s * (W + a), s * (W + c))
        faixa = lambda y0, y1, z0, z1, cor: p.bloco(ladoX(-0.006, 0.006)[0], y0, z0, ladoX(-0.006, 0.006)[1], y1, z1, cor)
        faixa(0.98, 1.12, -2.36, 2.08, 'Red')
        faixa(0.93, 0.955, -2.36, 2.2, 'Red')
        for z in (0.36, 1.36): p.bloco(ladoX(-0.004, 0.0075)[0], 0.45 if z < 1 else 0.88, z, ladoX(-0.004, 0.0075)[1], 1.24, z + 0.012, 'CharLens', em='d')
        p.bloco(ladoX(-0.004, 0.0075)[0], 0.45, -0.62, ladoX(-0.004, 0.0075)[1], 1.24, -0.608, 'CharLens', em='d')
        p.bloco(ladoX(-0.01, 0.018)[0], 1.14, 0.44, ladoX(-0.01, 0.018)[1], 1.175, 0.6, 'SteelGrayDark', 0.006, em='d')
        p.bloco(ladoX(-0.01, 0.018)[0], 1.14, -0.56, ladoX(-0.01, 0.018)[1], 1.175, -0.4, 'SteelGrayDark', 0.006, em='d')
        p.bloco(ladoX(-0.01, 0.012)[0], 1.155, -2.3, ladoX(-0.01, 0.012)[1], 1.17, -0.62, 'SteelGrayLight', em='d')
        p.bloco(ladoX(-0.01, 0.012)[0], 0.7, 2.1, ladoX(-0.01, 0.012)[1], 0.76, 2.24, 'JumpOrange', em='d')
        with p.frame(0, 0, 0, 90 * s): p.texto('AMBULÂNCIA', (0.44 * s, 0.79, W + 0.0035), 0.17, 'Red', largura=1.5, em='d')
        retrovisor(p, s * 0.95, 1.36, 1.32, s, 0.26)
        farol(p, s * 0.7, 0.86, 2.385, 0.105)
        p.bloco(s * 0.88 - 0.05, 0.78, 2.36, s * 0.88 + 0.05, 0.94, 2.412, 'JumpOrange', 0.006)
        p.bloco(s * 0.88 - 0.055, 0.8, -2.415, s * 0.88 + 0.055, 1.16, -2.38, 'Red', 0.008)
        p.bloco(s * 0.88 - 0.055, 0.68, -2.415, s * 0.88 + 0.055, 0.79, -2.38, 'JumpOrange', 0.008)
        a, c = ordena(s * 0.03, s * 0.78)
        chapaR(p, (a + c) / 2, 1.24, -2.412, c - a, 0.02, 1.52, 0.04, br, 0.005, 2, eixo='z', liso=False)
        chapaR(p, (a + c) / 2, 1.68, -2.418, (c - a) * 0.76, 0.014, 0.46, 0.05, 'Rubber', 0.003, 2, eixo='z', liso=False)
        chapaR(p, (a + c) / 2, 1.68, -2.423, (c - a) * 0.68, 0.014, 0.4, 0.04, 'CharLens', 0.003, 2, eixo='z', liso=False)
        for y in (0.75, 1.3, 1.85): dobradica(p, s * 0.79, y, -2.412, 'SteelGrayDark', 0.1, 0.014)
        p.bloco(s * 0.08 - 0.018, 1.1, -2.44, s * 0.08 + 0.018, 1.26, -2.41, 'SteelGrayDark', 0.006, em='d')
    with p.frame(0, 1.655, 1.243, 0, -math.degrees(math.atan2(0.52, 0.82))):
        chapaR(p, 0, 0, -0.012, 1.66, 0.02, 0.84, 0.07, 'Rubber', 0.004, 3, eixo='z', liso=False)
        chapaR(p, 0, 0, 0.0, 1.57, 0.013, 0.75, 0.06, 'CharLens', 0.003, 3, eixo='z', liso=False)
        for x in (-0.55, 0.12):
            p.cano([(x, -0.4, 0.016), (x + 0.02, -0.37, 0.03), (x + 0.36, -0.1, 0.03)], 0.006, 'SteelGrayDark', 5, em='d')
            p.barra((x + 0.18, -0.29, 0.022), (x + 0.52, -0.0, 0.022), 0.012, 0.018, 'Rubber', em='d')
    chapaR(p, 0, 0.86, 2.395, 1.02, 0.02, 0.24, 0.04, 'SteelGrayDark', 0.005, 2, eixo='z', liso=False)
    for q in range(5): p.bloco(-0.48, 0.768 + q * 0.043, 2.41, 0.48, 0.782 + q * 0.043, 2.424, 'SteelGrayLight', em='d')
    for z, s in ((2.4, 1), (-2.4, -1)):
        q4 = lambda e, d: [(-1.0 + e, 0.38 + e, z + s * d), (1.0 - e, 0.38 + e, z + s * d), (1.0 - e, 0.56 - e, z + s * d), (-1.0 + e, 0.56 - e, z + s * d)]
        p.aneis([q4(0, -0.05), q4(0, 0.06), q4(0.02, 0.09)], 'SteelGrayDark')
        p.bloco(-0.24, 0.41, *ordena(z + s * 0.086, z + s * 0.098)[:1], 0.24, 0.52, ordena(z + s * 0.086, z + s * 0.098)[1], 'WinterShade', em='d')
        with p.frame(0, 0.465, z + s * 0.1, 0 if s > 0 else 180): p.texto('ILH-0192', (0, 0, 0), 0.06, 'CharLens', em='d', largura=0.38)
    p.bloco(-0.62, 2.14, 0.38, 0.62, 2.265, 0.68, 'SteelGrayDark', 0.012)
    for s in (-1, 1):
        q4 = lambda e, y: [(s * 0.37 + u * (0.23 - e), y, 0.53 + v * (0.12 - e)) for u, v in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        p.aneis([q4(0, 2.262), q4(0.0, 2.36), q4(0.03, 2.4)], ('LightBladeRed', 'LightBlade')[s > 0], em='g')
    p.torno([(0.07, 2.262), (0.08, 2.3), (0.05, 2.35)], 'SteelGrayLight', 12, (0, 0, 0.53))
    chapaR(p, 0, 2.19, -1.1, 0.7, 0.07, 0.6, 0.06, 'WinterShade', 0.02, 2)
    p.cano([(0.72, 2.18, 0.0), (0.72, 2.5, -0.05)], 0.006, 'SteelGrayDark', 5, em='d')


def placaSala(texto, cor='PaintGreen', letra='EyeWhite', h=0.28):
    w = 0.3 + len(texto) * 0.125
    nome = 'civ_placa_%s_%s' % ('_'.join(texto.lower().split()), cor.lower())
    if nome in acervo: return nome
    fundo = {'PaintGreen': 'TrinitMid', 'ClothNavy': 'BossReserved02', 'ClothRed': 'HullRed', 'ClothBlue': 'BossReserved07', 'ClothBlack': 'CharLens'}.get(cor, cor)

    @refaz(nome, w, 0.05, h, 'placa de sala', onde='parede', solido=None, centra='', familia='meridiano')
    def faz(p, rng, i):
        chapaR(p, 0, h / 2, 0, w, 0.03, h, 0.03, letra, 0.006, 2, eixo='z', liso=False)
        chapaR(p, 0, h / 2, 0.028, w - 0.036, 0.007, h - 0.036, 0.02, fundo, 0.002, 2, eixo='z', liso=False)
        p.texto(texto, (0, h / 2, 0.0365), h * 0.45, letra, largura=w * 0.76)
        for s in (-1, 1): paraf(p, s * (w / 2 - 0.045), h / 2, 0.035, 0.01, 'SteelGrayLight')
    return nome


def leve(nome, taxa=1.0): return nome


novos = [n for n, q in acervo.items() if 'civ' in n.split('_')]

if __name__ == '__main__':
    if 'ajusta' in args():
        troca = lambda a, c: open(__file__, 'r+', encoding='utf8', newline='\n').write(open(__file__, encoding='utf8').read().replace(a, c))
        troca('@' + 'civ(', '@' + 'mer(')
        ajusta(__file__, novos)
        troca('@' + 'mer(', '@' + 'civ(')
    relata(novos)
    mostra(novos[:14], 'acervo/civ_1', 5)
    mostra(novos[14:], 'acervo/civ_2', 5)
