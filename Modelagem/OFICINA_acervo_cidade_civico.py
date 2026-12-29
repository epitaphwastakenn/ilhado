from OFICINA_mer_base import *
import ZM_moveis, ZM_sala, ZM_tecnica, ZM_deserto_pecas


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


@civ('civ_estante', 1.24, 0.42, 2.04, variantes=3, frente=0.5)
def estanteCiv(p, rng, i):
    for x in (-0.6, 0.6):
        for z in (-0.19, 0.19): p.bloco(x - 0.018, 0, z - 0.018, x + 0.018, 2.04, z + 0.018, 'SteelGrayDark')
    for y in (0.1, 0.56, 1.02, 1.48, 1.96): p.bloco(-0.6, y, -0.2, 0.6, y + 0.03, 0.2, 'SteelGrayLight')
    tons = (('KhakiDark', 'KhakiLight', 'WoodLight'), ('LabTeal', 'TimberRed', 'KhakiLight'), ('ClothNavy', 'KhakiLight', 'SteelGrayLight'))[i]
    for y in (0.13, 0.59, 1.05, 1.51):
        x = -0.57
        while x < 0.42:
            if rng.random() < 0.42:
                w, h = rng.uniform(0.24, 0.34), rng.uniform(0.2, 0.32)
                w = min(w, 0.57 - x)
                p.bloco(x, y, -0.17, x + w, y + h, 0.15, 'KhakiDark')
                p.bloco(x + 0.05, y + h * 0.4, 0.15, x + w - 0.05, y + h * 0.75, 0.154, 'Paper')
            else:
                w = rng.uniform(0.14, 0.3)
                w, h, cor = min(w, 0.57 - x), rng.uniform(0.27, 0.32), rng.choice(tons)
                p.bloco(x, y, -0.15, x + w, y + h, 0.12, cor)
                for q in range(int(w / 0.075)): p.bloco(x + 0.012 + q * 0.075, y + h * 0.5, 0.12, x + 0.05 + q * 0.075, y + h * 0.82, 0.1235, 'Paper')
            x += w + rng.choice((0.01, 0.015, 0.12))


@civ('civ_cortina_leito', 0.17, 2.18, 2.19, solido=None, variantes=2)
def cortinaLeito(p, rng, i):
    for z in (-1.02, 1.02):
        p.cano([(0, 0.02, z), (0, 2.17, z)], 0.018, 'MetalLight', 8)
        p.torno([(0.07, 0), (0.07, 0.015), (0.03, 0.03)], 'MetalLight', 10, (0, 0, z))
    p.cano([(0, 2.17, -1.02), (0, 2.17, 1.02)], 0.016, 'MetalLight', 8)
    a, c, n = (-0.98, 0.98, 26) if i == 0 else (-0.98, -0.1, 16)
    linhas = [[(math.sin(k * 1.9) * f * (0.055 if i == 0 else 0.08), y, a + (c - a) * k / n) for k in range(n + 1)] for y, f in ((2.155, 0.6), (0.42, 1.0))]
    p.folha(linhas, 'PlasterMint' if i == 0 else 'PlasterSky', 0.008)


@civ('civ_suporte_soro', 0.43, 0.47, 1.87, solido=None, variantes=2)
def suporteSoro(p, rng, i):
    for k in range(5):
        a = math.tau * k / 5
        p.barra((0, 0.09, 0), (math.cos(a) * 0.22, 0.065, math.sin(a) * 0.22), 0.03, 0.025, 'MetalLight')
        p.torno([(0.03, -0.01), (0.03, 0.01)], 'Rubber', 7, (math.cos(a) * 0.215, 0.03, math.sin(a) * 0.215), 'x')
    p.cano([(0, 0.06, 0), (0, 1.86, 0)], [0.018, 0.012], 'MetalLight', 8)
    p.cano([(-0.17, 1.86, 0), (-0.14, 1.82, 0), (0, 1.86, 0), (0.14, 1.82, 0), (0.17, 1.86, 0)], 0.007, 'MetalLight', 6)
    for s in ((-1, 1) if i else (1,)):
        p.aneis([[(s * 0.14 + x * w, y, z * w * 0.45) for x, z in volta(1, 7, 0.5)] for y, w in ((1.55, 0.03), (1.58, 0.06), (1.76, 0.062), (1.8, 0.03))], 'PlasterSky' if s > 0 else 'ClothRed', liso=True)
        p.cano([(s * 0.14, 1.55, 0), (s * 0.14, 1.3, 0.03), (s * 0.1, 0.95, 0.1), (s * 0.06, 0.82, 0.05), (s * 0.02, 1.0, 0.025)], 0.004, 'EyeWhite', 5)
    p.bloco(-0.05, 1.08, 0.012, 0.05, 1.28, 0.08, 'EyeWhite', 0.01)
    p.bloco(-0.035, 1.19, 0.08, 0.035, 1.25, 0.084, 'ToxicGlow', em='g')


@civ('civ_mesa_cirurgica', 0.65, 2.08, 0.96, frente=0.0)
def mesaCirurgica(p, rng, i):
    p.bloco(-0.3, 0, -0.45, 0.3, 0.1, 0.45, 'SteelGrayLight', 0.03)
    p.bloco(-0.15, 0.1, -0.2, 0.15, 0.5, 0.2, 'MetalLight', 0.02)
    p.bloco(-0.12, 0.48, -0.16, 0.12, 0.8, 0.16, 'MetalPlate', 0.015)
    p.bloco(-0.27, 0.79, -1.0, 0.27, 0.84, 1.0, 'MetalPlateDark', 0.01)
    for a, c in ((-1.04, -0.72), (-0.7, 0.22), (0.24, 1.04)): p.bloco(-0.28, 0.84, a, 0.28, 0.94, c, 'ClothBlack', 0.03)
    for s in (-1, 1):
        p.bloco(s * 0.31 - 0.012, 0.8, -0.9, s * 0.31 + 0.012, 0.83, 0.9, 'MetalLight', 0.006)
        for z in (-0.6, 0.0, 0.6): p.bloco(min(s * 0.26, s * 0.31), 0.805, z - 0.02, max(s * 0.26, s * 0.31), 0.825, z + 0.02, 'MetalLight')
    p.folha([[(x, y, z) for x, y in ((-0.3, 0.72), (-0.297, 0.955), (0.297, 0.955), (0.3, 0.72))] for z in (-0.2, 0.3, 0.8)], 'LabTeal', 0.008, liso=False)


@civ('civ_foco_cirurgico', 0.77, 0.63, 1.08, onde='teto', solido=None, luz=(0.28, -1.15, 0))
def focoCirurgico(p, rng, i): velha(p, rng, ZM_deserto_pecas.foco_cirurgico, aceso=True)


@civ('civ_raio_x', 1.18, 2.10, 2.30, frente=0.0, solido=[(-0.59, 0, -1.05, 0.26, 0.9, 1.05), (0.33, 0, -0.2, 0.58, 2.3, 0.2)])
def raioX(p, rng, i):
    p.bloco(-0.3, 0, -0.7, 0.3, 0.1, 0.7, 'SteelGrayDark', 0.02)
    p.bloco(-0.22, 0.1, -0.55, 0.22, 0.74, 0.55, 'EyeWhite', 0.03)
    p.bloco(-0.42, 0.74, -1.05, 0.42, 0.84, 1.05, 'EyeWhite', 0.025)
    p.bloco(-0.36, 0.84, -1.0, 0.36, 0.865, 1.0, 'ClothBlack', 0.008)
    p.bloco(0.5, 0, -1.05, 0.74, 0.07, 1.05, 'SteelGrayDark', 0.01)
    p.bloco(0.52, 0.06, -0.17, 0.72, 2.3, 0.17, 'SteelGrayLight', 0.02)
    p.bloco(0.49, 1.5, -0.21, 0.75, 1.92, 0.21, 'EyeWhite', 0.03)
    p.bloco(-0.05, 1.63, -0.07, 0.52, 1.79, 0.07, 'MetalLight', 0.015)
    p.torno([(0.05, -0.36), (0.14, -0.34), (0.17, -0.12), (0.17, 0.12), (0.14, 0.34), (0.05, 0.36)], 'EyeWhite', 14, (-0.02, 1.71, 0), 'z')
    p.prisma([(-0.13, 1.6), (0.09, 1.6), (0.15, 1.38), (-0.19, 1.38)], 'z', -0.13, 0.13, 'SteelGrayDark')
    p.bloco(-0.1, 1.365, -0.08, 0.06, 1.382, 0.08, 'Flash', em='g')
    p.cano([(-0.02, 1.86, -0.2), (0.25, 2.12, -0.18), (0.6, 2.2, -0.1)], 0.025, 'ClothBlack', 8, 0.1)
    p.bloco(-0.75 + 0.32, 0.62, 0.62, -0.42, 0.7, 0.86, 'LabTeal', 0.01)


@civ('civ_remedios', 0.92, 0.42, 1.90, frente=0.7, variantes=3)
def remedios(p, rng, i):
    cor = ('EyeWhite', 'PlasterMint', 'EyeWhite')[i]
    p.bloco(-0.46, 0, -0.2, 0.46, 0.1, 0.17, 'SteelGrayDark')
    for a in ((-0.46, 0.1, -0.21, 0.46, 1.9, -0.18), (-0.46, 0.1, -0.18, -0.425, 1.9, 0.18), (0.425, 0.1, -0.18, 0.46, 1.9, 0.18), (-0.425, 1.86, -0.18, 0.425, 1.9, 0.18), (-0.425, 0.1, -0.18, 0.425, 0.72, 0.18)): p.bloco(*a, cor)
    for s in (-1, 1):
        p.bloco(min(s * 0.01, s * 0.45), 0.12, 0.18, max(s * 0.01, s * 0.45), 0.7, 0.2, cor)
        p.bloco(s * 0.06 - 0.01, 0.38, 0.2, s * 0.06 + 0.01, 0.5, 0.21, 'MetalDark')
    for y in (1.08, 1.45): p.bloco(-0.425, y, -0.17, 0.425, y + 0.02, 0.15, 'MetalLight')
    for y in (0.72, 1.1, 1.47):
        x = -0.38
        while x < 0.34:
            w, h, c = rng.uniform(0.05, 0.14), rng.uniform(0.09, 0.24), rng.choice(('PlasterWhite', 'LabTeal', 'ClothRed', 'PlasterSky', 'BrassDark', 'PlasterOchre', 'EyeWhite'))
            if rng.random() < 0.78:
                p.bloco(x, y, -0.1, x + w, y + h, 0.06, c)
                if w > 0.08: p.bloco(x + 0.012, y + h * 0.35, 0.06, x + w - 0.012, y + h * 0.7, 0.064, 'Paper')
            x += w + rng.uniform(0.012, 0.05)
    if i != 2: p.bloco(-0.425, 0.74, 0.166, -0.01, 1.85, 0.174, 'Glass', em='v')
    p.bloco(0.01, 0.74, 0.166, 0.425, 1.85, 0.174, 'Glass', em='v')
    for x in (-0.012, 0.012): p.bloco(x - 0.012, 0.73, 0.162, x + 0.0119, 1.86, 0.185, cor)


@civ('civ_biombo', 1.83, 0.58, 1.74, variantes=2)
def biomboCiv(p, rng, i):
    pts = [(-0.9, -0.15), (-0.32, 0.15), (0.32, -0.15), (0.9, 0.15)]
    for x, z in pts:
        p.cano([(x, 0.05, z), (x, 1.76, z)], 0.015, 'MetalLight', 7)
        p.barra((x, 0.04, z - 0.14), (x, 0.04, z + 0.14), 0.03, 0.03, 'MetalLight')
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        for y in (0.32, 1.72): p.cano([(x0, y, z0), (x1, y, z1)], 0.01, 'MetalLight', 6)
        n = 8
        p.folha([[(x0 + (x1 - x0) * k / n, y, z0 + (z1 - z0) * k / n + math.sin(k * 2.2) * 0.02 * (0 < k < n)) for k in range(n + 1)] for y in (1.7, 0.34)], ('PlasterMint', 'EyeWhite')[i], 0.006)


@civ('civ_cartaz', 0.62, 0.02, 0.88, onde='parede', solido=None, variantes=4)
def cartaz(p, rng, i):
    fundo, cor = (('PlasterCream', 'ClothRed'), ('PlasterSky', 'ClothNavy'), ('PlasterMint', 'PaintGreen'), ('EyeWhite', 'TimberRed'))[i]
    p.bloco(-0.31, 0, 0, 0.31, 0.88, 0.006, fundo)
    p.bloco(-0.27, 0.72, 0.005, 0.27, 0.83, 0.0135, cor)
    for k in range(4): p.bloco(-0.24, 0.05 + k * 0.045, 0.007, 0.24 - (k * 0.37 % 0.2), 0.07 + k * 0.045, 0.0115, 'SteelGrayDark')
    if i == 0:
        p.torno([(0.09, 0.007), (0.09, 0.012)], 'PlasterPeach', 14, (0, 0.59, 0), 'z')
        p.prisma([(-0.17, 0.27), (0.17, 0.27), (0.12, 0.47), (-0.12, 0.47)], 'z', 0.005, 0.0125, 'PlasterPeach')
        p.prisma([(-0.03, 0.36), (0.0, 0.31), (0.06, 0.38), (0.03, 0.43), (0.0, 0.4), (-0.03, 0.42)], 'z', 0.011, 0.0185, cor)
    elif i == 1:
        for a in (-0.13, 0.13): p.prisma([(a - 0.09, 0.3), (a + 0.09, 0.3), (a + 0.06, 0.62), (a - 0.06, 0.62)], 'z', 0.005, 0.0125, cor)
        p.bloco(-0.07, 0.42, 0.012, 0.07, 0.48, 0.018, 'EyeWhite')
    elif i == 2:
        for a, b in ((0.055, 0.17), (0.17, 0.055)): p.bloco(-a, 0.47 - b, 0.005, a, 0.47 + b, 0.0115 + a * 0.02, cor)
    else:
        for k in range(5): p.bloco(-0.22 + k * 0.09, 0.28, 0.007, -0.16 + k * 0.09, 0.36 + (k * 7 % 5) * 0.06, 0.013, cor)


@civ('civ_negatoscopio', 1.50, 0.12, 0.72, onde='parede', solido=None)
def negatoscopio(p, rng, i):
    p.bloco(-0.75, 0, 0, 0.75, 0.72, 0.09, 'EyeWhite', 0.015)
    for k, x in enumerate((-0.48, 0, 0.48)):
        p.bloco(x - 0.21, 0.09, 0.088, x + 0.21, 0.64, 0.096, 'LabWhite', em='g')
        if k == 1:
            continue
        p.bloco(x - 0.17, 0.14, 0.095, x + 0.17, 0.6, 0.1, 'ClothNavy')
        if k == 0:
            p.bloco(x - 0.012, 0.18, 0.099, x + 0.012, 0.56, 0.1035, 'PlasterSky')
            for q in range(6):
                for s in (-1, 1): p.cano([(x + s * 0.02, 0.5 - q * 0.05, 0.102), (x + s * 0.11, 0.52 - q * 0.05, 0.102), (x + s * 0.13, 0.46 - q * 0.05, 0.102)], 0.006, 'PlasterSky', 4)
        else:
            for s in (-1, 1): p.cano([(x + s * 0.035, 0.18, 0.102), (x + s * 0.045, 0.37, 0.102), (x + s * 0.03, 0.56, 0.102)], 0.013, 'PlasterSky', 5)


@civ('civ_berco_hospital', 0.48, 0.83, 1.05, solido='caixa', variantes=2)
def bercoHospital(p, rng, i):
    for s in (-1, 1):
        for z in (-0.36, 0.36):
            p.torno([(0.05, -0.012), (0.05, 0.012)], 'Rubber', 8, (s * 0.22, 0.05, z), 'x')
            p.cano([(s * 0.22, 0.1, z), (s * 0.22, 0.72, z)], 0.013, 'MetalLight', 6)
        p.cano([(s * 0.22, 0.72, -0.36), (s * 0.22, 0.72, 0.36)], 0.013, 'MetalLight', 6)
    p.bloco(-0.22, 0.3, -0.36, 0.22, 0.32, 0.36, 'EyeWhite')
    for z in (-0.36, 0.36): p.cano([(-0.22, 0.72, z), (0.22, 0.72, z)], 0.013, 'MetalLight', 6)
    p.bloco(-0.24, 0.733, -0.41, 0.24, 0.76, 0.41, 'EyeWhite', 0.008)
    for a in ((-0.24, 0.76, -0.41, -0.225, 1.02, 0.41), (0.225, 0.76, -0.41, 0.24, 1.02, 0.41), (-0.225, 0.76, -0.41, 0.225, 1.02, -0.395), (-0.225, 0.76, 0.395, 0.225, 1.02, 0.41)): p.bloco(*a, 'Glass', em='v')
    p.bloco(-0.215, 0.76, -0.385, 0.215, 0.83, 0.385, 'EyeWhite', 0.02)
    p.almofada((0, 0.86, 0.06), 0.34, 0.08, 0.5, ('BlossomPink', 'PlasterSky')[i], (6, 0, 0))
    p.bloco(-0.08, 0.93, 0.411, 0.08, 1.05, 0.417, 'Paper')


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


@civ('civ_cadeira_rodas', 0.64, 1.05, 0.94, frente=0.0, variantes=2)
def cadeiraRodas(p, rng, i):
    cor = ('ClothNavy', 'TimberRedDark')[i]
    for s in (-1, 1):
        p.laco([[(s * 0.29 + a, 0.3 + math.sin(t) * (0.285 + c), -0.12 + math.cos(t) * (0.285 + c)) for a, c in ((-0.012, -0.012), (0.012, -0.012), (0.012, 0.012), (-0.012, 0.012))] for t in (math.tau * k / 20 for k in range(20))], 'Rubber')
        for k in range(4):
            a = math.pi * k / 4
            p.cano([(s * 0.29, 0.3 + math.sin(a) * 0.28, -0.12 + math.cos(a) * 0.28), (s * 0.29, 0.3 - math.sin(a) * 0.28, -0.12 - math.cos(a) * 0.28)], 0.004, 'MetalLight', 4)
        p.torno([(0.06, s * 0.3 - 0.02), (0.06, s * 0.3 + 0.02)], 'MetalLight', 10, (0, 0.3, -0.12), 'x')
        p.torno([(0.05, s * 0.24 - 0.014), (0.07, s * 0.24), (0.05, s * 0.24 + 0.014)], 'Rubber', 12, (0, 0.07, 0.3), 'x')
        p.cano([(s * 0.24, 0.92, -0.48), (s * 0.24, 0.92, -0.32), (s * 0.24, 0.48, -0.27), (s * 0.24, 0.48, 0.24), (s * 0.24, 0.12, 0.4)], 0.013, 'MetalLight', 7, 0.05)
        p.cano([(s * 0.24, 0.48, 0.2), (s * 0.24, 0.68, 0.18), (s * 0.24, 0.68, -0.28)], 0.012, 'MetalLight', 7, 0.05)
        p.cano([(s * 0.24, 0.48, 0.28), (s * 0.24, 0.1, 0.3)], 0.012, 'MetalLight', 6)
        p.bloco(s * 0.24 - 0.03, 0.685, -0.22, s * 0.24 + 0.03, 0.71, 0.12, 'ClothBlack', 0.008)
        p.bloco(min(s * 0.03, s * 0.21), 0.1, 0.36, max(s * 0.03, s * 0.21), 0.115, 0.52, 'MetalPlateDark')
        p.cano([(s * 0.24, 0.92, -0.53), (s * 0.24, 0.92, -0.4)], 0.02, 'Rubber', 7)
    p.cano([(-0.29, 0.3, -0.12), (0.29, 0.3, -0.12)], 0.012, 'MetalLight', 6)
    p.bloco(-0.23, 0.475, -0.27, 0.23, 0.51, 0.22, cor, 0.012)
    p.barra((0, 0.52, -0.285), (0, 0.9, -0.335), 0.46, 0.025, cor, 0.008)


@civ('civ_mala_viagem', 0.70, 0.64, 0.59, solido=None, variantes=2)
def malaViagem(p, rng, i): velha(p, rng, ZM_sala.mala, cor=('ClothBrown', 'AirlinerTeal')[i], estado=('deitada', 'aberta')[i])


@civ('civ_papeis_chao', 1.64, 1.77, 0.01, solido=None, variantes=2)
def papeisChao(p, rng, i): velha(p, rng, ZM_deserto_pecas.papeis, r=0.75, n=12)


@civ('civ_banco_espera', 2.30, 0.61, 0.90, frente=0.6, variantes=3)
def bancoEspera(p, rng, i): velha(p, rng, ZM_deserto_pecas.banco_espera, cor=('LabTeal', 'AirlinerTeal', 'ClothNavy')[i])


@civ('civ_maquina_lanche', 0.93, 0.84, 1.87, frente=0.7)
def maquinaLanche(p, rng, i): velha(p, rng, ZM_deserto_pecas.maquina_lanche, cor='LabTeal')


@civ('mesa_reuniao_civ', 3.40, 1.30, 0.75, tampos=[(0.75, -1.5, 1.5, -0.5, 0.5)])
def mesaReuniao(p, rng, i): velha(p, rng, ZM_deserto_pecas.mesa_reuniao, cor='WoodDark')


@civ('civ_grade_cela', 1.00, 0.04, 2.76)
def gradeCela(p, rng, i):
    for y in (0.05, 0.95, 1.85, 2.72): p.bloco(-0.5, y - 0.03, -0.02, 0.5, y + 0.03, 0.02, 'MetalDark')
    for k in range(8): p.cano([(-0.4375 + k * 0.125, 0.0, 0), (-0.4375 + k * 0.125, 2.76, 0)], 0.014, 'SteelGrayDark', 6)


@civ('civ_porta_cela', 1.50, 0.12, 2.47)
def portaCela(p, rng, i):
    for x in (-0.72, 0.72): p.bloco(x - 0.03, 0.03, -0.03, x + 0.03, 2.5, 0.03, 'MetalDark')
    for y in (0.06, 1.05, 1.3, 2.47): p.bloco(-0.69, y - 0.03, -0.024, 0.69, y + 0.03, 0.024, 'MetalDark')
    for k in range(10): p.cano([(-0.58 + k * 0.129, 0.06, 0), (-0.58 + k * 0.129, 2.47, 0)], 0.014, 'SteelGrayDark', 6)
    p.bloco(0.5, 0.99, -0.06, 0.745, 1.35, 0.06, 'MetalPlateDark', 0.01)


@civ('civ_catre_cela', 2.00, 0.86, 0.63, variantes=2)
def catreCela(p, rng, i):
    p.bloco(-1.0, 0.36, -0.43, 1.0, 0.44, 0.43, 'ConcreteDark', 0.012)
    for x in (-0.8, 0.8): p.bloco(x - 0.09, 0, -0.42, x + 0.09, 0.37, 0.34, 'Concrete', 0.01)
    p.bloco(-0.96, 0.44, -0.39, 0.96, 0.55, 0.38, ('PlasterSky', 'KhakiLight')[i], 0.035)
    p.almofada((-0.72, 0.58, 0), 0.34, 0.1, 0.56, 'EyeWhite', (6, 0, 0))
    if i == 0: p.bloco(0.35, 0.55, -0.34, 0.85, 0.62, 0.3, 'ClothGray', 0.025)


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


@civ('civ_pulpito', 1.12, 0.74, 1.31, frente=0.0, tampos=[(1.16, -0.4, 0.4, -0.15, 0.2)])
def pulpito(p, rng, i):
    p.bloco(-0.55, 0, -0.36, 0.55, 0.1, 0.36, 'WoodDark', 0.015)
    p.bloco(-0.46, 0.1, -0.24, 0.46, 1.1, 0.3, 'WoodLight', 0.015)
    p.bloco(-0.38, 0.2, 0.295, 0.38, 1.0, 0.325, 'WoodDark', 0.012)
    p.bloco(-0.56, 1.08, -0.32, 0.56, 1.16, 0.36, 'WoodDark', 0.02)
    p.prisma([(-0.3, 1.155), (-0.3, 1.2), (0.28, 1.31), (0.32, 1.31), (0.32, 1.155)], 'x', -0.52, -0.46, 'WoodDark')
    p.prisma([(-0.3, 1.155), (-0.3, 1.2), (0.28, 1.31), (0.32, 1.31), (0.32, 1.155)], 'x', 0.46, 0.52, 'WoodDark')
    p.torno([(0.2, 0.32), (0.2, 0.345), (0.17, 0.35)], 'Brass', 20, (0, 0.62, 0), 'z')
    p.prisma([(-0.02, 0.5), (0.02, 0.5), (0.03, 0.7), (-0.01, 0.7)], 'z', 0.348, 0.362, 'WoodDark')
    for a in (15, 60, 120, 165): p.cano([(0.01, 0.7, 0.358), (0.01 + math.cos(math.radians(a)) * 0.07, 0.7 + math.sin(math.radians(a)) * 0.07, 0.358), (0.01 + math.cos(math.radians(a)) * 0.13, 0.67 + math.sin(math.radians(a)) * 0.05, 0.358)], 0.014, 'PaintGreen', 5)


@civ('civ_guiche', 2.00, 0.71, 2.30, frente=0.6, tampos=[(1.08, -0.9, 0.9, 0.06, 0.32)])
def guiche(p, rng, i):
    p.bloco(-1.0, 0, -0.2, 1.0, 0.1, 0.2, 'WoodDark')
    p.bloco(-1.0, 0.1, -0.24, 1.0, 1.03, 0.24, 'WoodLight', 0.01)
    for x in (-0.66, 0, 0.66): p.bloco(x - 0.27, 0.2, 0.235, x + 0.27, 0.93, 0.26, 'WoodDark', 0.012)
    p.bloco(-1.0, 1.03, -0.35, 1.0, 1.08, 0.36, 'Marble', 0.01)
    for x in (-0.97, 0.97): p.bloco(x - 0.03, 1.08, -0.04, x + 0.03, 2.3, 0.04, 'WoodDark')
    for x in (-0.36, 0.36): p.bloco(x - 0.025, 1.08, -0.035, x + 0.025, 2.06, 0.035, 'WoodDark')
    p.bloco(-0.94, 2.06, -0.05, 0.94, 2.3, 0.05, 'WoodDark', 0.01)
    p.bloco(-0.335, 1.5, -0.02, 0.335, 1.55, 0.02, 'Brass')
    for a, c, y in ((-0.94, -0.385, 1.08), (-0.335, 0.335, 1.55), (0.385, 0.94, 1.08)): p.bloco(a, y, -0.006, c, 2.06, 0.006, 'Glass', em='v')
    for x in (-0.22, -0.11, 0, 0.11, 0.22): p.cano([(x, 1.55, 0.014), (x, 2.06, 0.014)], 0.007, 'Brass', 6)


@civ('civ_bandeira_mastro', 0.51, 0.40, 2.50, solido=None, variantes=2)
def bandeiraMastro(p, rng, i):
    p.torno([(0.2, 0), (0.2, 0.04), (0.08, 0.1), (0.03, 0.14)], 'Brass', 16)
    p.cano([(0, 0.1, 0), (0, 2.38, 0)], 0.018, 'WoodDark', 8)
    p.torno([(0.02, 2.37), (0.045, 2.42), (0.004, 2.5)], 'Brass', 10)
    cores = (('PaintGreen', 'PlasterOchre', 'PaintGreen'), ('ClothNavy', 'EyeWhite', 'ClothNavy'))[i]
    n = 9
    for k, (a, c) in enumerate(((2.3, 1.95), (1.95, 1.6), (1.6, 1.25))):
        linhas = [[(0.015 + 0.036 * q * (1 - 0.12 * (2.3 - y)), y - 0.045 * q, math.sin(q * 1.5) * 0.055 * min(1, q / 3)) for q in range(n)] for y in (a, (a + c) / 2, c)]
        p.folha(linhas, cores[k], 0.006)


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


@civ('civ_balcao', 2.64, 0.84, 1.13, frente=0.6, tampos=[(0.78, -1.1, 1.1, -0.36, 0.0)], variantes=3)
def balcaoCiv(p, rng, i):
    corpo_, faixa, tampo = (('EyeWhite', 'LabTeal', 'Marble'), ('PlasterWhite', 'ClothNavy', 'WoodDark'), ('WoodLight', 'WoodDark', 'Marble'))[i]
    p.bloco(-1.28, 0, 0.0, 1.28, 0.1, 0.32, 'SteelGrayDark')
    p.bloco(-1.3, 0.1, 0.02, 1.3, 1.08, 0.36, corpo_, 0.012)
    p.bloco(-1.303, 0.16, 0.355, 1.303, 0.3, 0.375, faixa)
    p.bloco(-1.303, 0.86, 0.355, 1.303, 0.94, 0.375, faixa)
    for k in range(5): p.bloco(-1.06 + k * 0.53 - 0.2, 0.36, 0.355, -1.06 + k * 0.53 + 0.2, 0.8, 0.37, corpo_ if i < 2 else faixa, 0.007)
    p.bloco(-1.32, 1.08, 0.0, 1.32, 1.13, 0.42, tampo, 0.012)
    p.bloco(-1.28, 0.73, -0.42, 1.28, 0.78, 0.04, 'WoodLight', 0.008)
    for x in (-1.26, -0.4, 1.26): p.bloco(x - 0.02, 0, -0.4, x + 0.02, 0.73, 0.02, corpo_)
    p.bloco(0.5, 0.78, -0.3, 0.86, 1.06, -0.04, 'KhakiLight', 0.02)
    p.bloco(0.53, 0.82, -0.31, 0.83, 1.03, -0.295, 'ClothBlack')


@civ('civ_retrato', 0.78, 0.06, 0.98, onde='parede', solido=None, variantes=3)
def retrato(p, rng, i):
    fundo, terno, pele, cabelo = (('PineDark', 'ClothNavy', 'PlasterPeach', 'ClothGray'), ('TimberRedDark', 'ClothBlack', 'WoodLight', 'ClothBlack'), ('ClothNavy', 'ClothBrown', 'PlasterPeach', 'BarkDark'))[i]
    p.bloco(-0.39, 0, 0, 0.39, 0.98, 0.03, 'AgedGold', 0.01)
    p.bloco(-0.32, 0.07, 0.029, 0.32, 0.91, 0.036, fundo)
    p.prisma([(-0.27, 0.08), (0.27, 0.08), (0.24, 0.32), (0.08, 0.41), (-0.08, 0.41), (-0.24, 0.32)], 'z', 0.034, 0.042, terno)
    p.prisma([(-0.06, 0.41), (0.06, 0.41), (0, 0.18)], 'z', 0.04, 0.0475, 'EyeWhite')
    p.prisma([(-0.018, 0.4), (0.018, 0.4), (0.022, 0.24), (0, 0.2), (-0.022, 0.24)], 'z', 0.045, 0.0525, 'ClothRed')
    p.torno([(0.128, 0.034), (0.128, 0.041)], cabelo, 14, (0, 0.63, 0), 'z')
    p.torno([(0.105, 0.036), (0.105, 0.0475)], pele, 14, (0, 0.585, 0), 'z')
    p.bloco(-0.045, 0.4, 0.036, 0.045, 0.52, 0.0445, pele)
    if i != 1: p.bloco(-0.05, 0.545, 0.046, 0.05, 0.562, 0.0535, cabelo)
    p.bloco(-0.1, 0.02, 0.029, 0.1, 0.05, 0.034, 'BrassDark')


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


@civ('civ_luminaria', 1.30, 0.28, 0.14, onde='teto', solido=None, luz=(0, -0.45, 0))
def luminariaCiv(p, rng, i):
    p.prisma([(-0.07, 0), (0.07, 0), (0.14, -0.08), (0.13, -0.1), (-0.13, -0.1), (-0.14, -0.08)], 'x', -0.65, 0.65, 'EyeWhite')
    for z in (-0.06, 0.06): p.bloco(-0.6, -0.128, z - 0.018, 0.6, -0.098, z + 0.018, 'LabWhite', em='g')
    for x in (-0.63, 0.63): p.bloco(x - 0.015, -0.135, -0.1, x + 0.015, -0.098, 0.1, 'SteelGrayLight')


@civ('civ_caixa_dagua', 1.48, 1.50, 1.60)
def caixaDagua(p, rng, i):
    for x in (-0.45, 0.45): p.bloco(x - 0.12, 0, -0.65, x + 0.12, 0.35, 0.65, 'ConcreteDark')
    p.torno([(0.6, 0.35), (0.66, 0.4), (0.74, 1.2), (0.75, 1.3), (0.75, 1.36), (0.62, 1.46), (0.3, 1.57), (0.05, 1.6)], 'ClothBlue', 18)
    for y in (0.62, 0.9): p.torno([(0.69 + (y - 0.62) * 0.1, y), (0.72 + (y - 0.62) * 0.1, y + 0.03), (0.695 + (y - 0.62) * 0.1, y + 0.06)], 'ClothNavy', 18)
    p.cano([(0.5, 0.5, 0.5), (0.52, 0.5, 0.62), (0.52, 0.03, 0.62)], 0.03, 'PlasterWhite', 6)


@civ('civ_ambulancia', 2.26, 4.92, 2.40, solido=[(-1.0, 0, -2.4, 1.0, 2.2, 1.35), (-1.0, 0, 1.35, 1.0, 1.25, 2.4)])
def ambulancia(p, rng, i):
    perfil = [(-2.38, 0.42), (-2.38, 2.05), (-2.28, 2.2), (0.95, 2.2), (1.15, 2.08), (1.72, 1.3), (2.3, 1.14), (2.4, 0.95), (2.4, 0.42)]
    p.prisma(perfil, 'x', -0.98, 0.98, 'EyeWhite', encolhe=0.05)
    p.bloco(-0.9, 0.3, -2.25, 0.9, 0.44, 2.25, 'MetalDark')
    for z in (-1.5, 1.55):
        for s in (-1, 1):
            p.torno([(0.44, s * 0.955), (0.44, s * 0.992)], 'ClothBlack', 18, (0, 0.42, z), 'x')
            p.torno([(0.26, s * 1.03 - 0.12), (0.36, s * 1.03 - 0.1), (0.36, s * 1.03 + 0.03), (0.26, s * 1.03 + 0.05)], 'Rubber', 18, (0, 0.36, z), 'x')
            p.torno([(0.2, s * 1.03), (0.2, s * 1.03 + s * 0.06), (0.08, s * 1.03 + s * 0.08)], 'MetalLight', 12, (0, 0.36, z), 'x')
    p.barra((0, 2.03, 1.21), (0, 1.38, 1.7), 1.72, 0.03, 'ClothBlack', 0.008)
    for s in (-1, 1):
        x = lambda e: sorted((s * 0.97, s * (0.98 + e)))
        a, c = x(0.012)
        p.prisma([(0.35, 1.32), (0.35, 2.0), (0.92, 2.0), (1.42, 1.32)], 'x', a, c, 'ClothBlack')
        p.bloco(a, 1.42, -1.5, c, 1.95, -0.6, 'ClothBlack')
        a, c = x(0.009)
        p.bloco(a, 0.98, -2.34, c, 1.16, 2.25, 'ClothRed')
        for b, h in ((0.07, 0.21), (0.21, 0.07)):
            a, c = x(0.014 + b * 0.02)
            p.bloco(a, 1.68 - h, -0.12 - b, c, 1.68 + h, -0.12 + b, 'PaintGreen')
        p.bloco(s * 0.72 - 0.14, 0.82, 2.39, s * 0.72 + 0.14, 1.0, 2.42, 'Flash')
        p.bloco(s * 0.86 - 0.07, 0.9, -2.41, s * 0.86 + 0.07, 1.3, -2.37, 'ClothRed')
        p.bloco(min(s * 0.04, s * 0.8), 1.35, -2.395, max(s * 0.04, s * 0.8), 1.95, -2.37, 'ClothBlack')
        p.bloco(min(s * 0.98, s * 1.1), 1.32, 1.2, max(s * 0.98, s * 1.1), 1.52, 1.27, 'MetalDark')
        p.bloco(s * 0.32 - 0.26, 2.24, 0.62, s * 0.32 + 0.26, 2.38, 0.86, ('LightBladeRed', 'Electric')[s > 0], em='g')
    p.bloco(-0.7, 2.19, 0.58, 0.7, 2.25, 0.9, 'ClothBlack')
    p.bloco(-0.42, 0.62, 2.39, 0.42, 0.8, 2.415, 'MetalDark')
    p.bloco(-0.98, 0.42, 2.36, 0.98, 0.58, 2.46, 'SteelGrayDark', 0.02)
    p.bloco(-0.98, 0.42, -2.46, 0.98, 0.56, -2.34, 'SteelGrayDark', 0.02)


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
