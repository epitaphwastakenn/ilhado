from ZM_molde import *


@peca
def casco_transporte(p, rng, l=4.2, r=0.95, cor='EyeWhite', faixa='HullRed', aberto=False):
    y = r + 0.32
    perfil = [(r * 0.62, -l / 2), (r * 1.12, -l / 2), (r * 1.12, -l / 2 + 0.55), (r, -l / 2 + 0.62), (r, l / 2 - 0.62), (r * 1.12, l / 2 - 0.55), (r * 1.12, l / 2), (r * 0.62, l / 2)]
    p.torno(perfil, lambda i, s: faixa if i in (1, 5) else 'MetalPlateDark' if i in (0, 6) else cor, 20, (0, y, 0), 'x')
    for x in (-l * 0.2, 0, l * 0.2): p.torno([(r, x - 0.06), (r + 0.07, x - 0.04), (r + 0.07, x + 0.04), (r, x + 0.06)], 'MetalPlateDark', 20, (0, y, 0), 'x', (False, False))
    for x in (-l * 0.32, l * 0.32):
        p.prisma([(-r * 0.95, 0), (r * 0.95, 0), (r * 0.8, y - r * 0.55), (-r * 0.8, y - r * 0.55)], 'x', x - 0.16, x + 0.16, 'MechaYellow')
        for s in (-1, 1): p.torno([(0.13, -0.12), (0.13, 0.12)], 'MetalDark', 10, (x, y + 0.1, s * (r + 0.1)), 'z')
    for i in range(8):
        a = math.tau * i / 8
        for s in (-1, 1): p.torno([(0.05, 0.0), (0.05, 0.05)] if s > 0 else [(0.05, -0.05), (0.05, 0.0)], 'MetalLight', 6, (s * l / 2, y + math.sin(a) * r * 0.85, math.cos(a) * r * 0.85), 'x')
    p.bloco(-0.32, y - 0.16, r - 0.02, 0.32, y + 0.3, r + 0.03, 'Hazard', 0.006)
    p.trevo((0, y + 0.07, r + 0.037), 0.15, 'Black')
    p.casco([(x, y + math.sin(math.tau * i / 10) * r * 1.1, math.cos(math.tau * i / 10) * r * 1.1) for x in (-l / 2, l / 2) for i in range(10)])
    p.solido(-l * 0.4, 0, -r * 0.9, l * 0.4, y, r * 0.9)


@peca
def torno_mecanico(p, rng, l=2.8, cor='PaintGreen'):
    p.bloco(-l / 2, 0, -0.32, -l / 2 + 0.7, 0.62, 0.32, cor, 0.02)
    p.bloco(l / 2 - 0.6, 0, -0.3, l / 2, 0.62, 0.3, cor, 0.02)
    p.bloco(-l / 2 + 0.1, 0.62, -0.26, l / 2, 0.8, 0.26, 'MetalPlateDark', 0.012)
    for z in (-0.17, 0.17): p.bloco(-l / 2 + 0.7, 0.8, z - 0.035, l / 2 - 0.05, 0.85, z + 0.035, 'MetalLight')
    p.bloco(-l / 2, 0.8, -0.32, -l / 2 + 0.75, 1.32, 0.32, cor, 0.03)
    p.torno([(0.2, 0.0), (0.2, 0.12), (0.15, 0.14)], 'MetalLight', 14, (-l / 2 + 0.75, 1.06, 0), 'x', (False, True))
    p.cano([(-l / 2 + 0.88, 1.06, 0), (l / 2 - 0.55, 1.06, 0)], 0.06, 'Rust', 10)
    p.bloco(l / 2 - 0.55, 0.85, -0.14, l / 2 - 0.12, 1.2, 0.14, cor, 0.02)
    p.torno([(0.13, 0.0), (0.13, 0.03)], 'MetalDark', 12, (l / 2 - 0.12, 1.06, 0), 'x')
    p.bloco(-0.1, 0.85, -0.3, 0.32, 0.98, 0.36, 'MetalPlate', 0.012)
    p.bloco(0.02, 0.98, 0.02, 0.2, 1.12, 0.2, 'MetalDark', 0.012)
    p.torno([(0.1, 0.0), (0.1, 0.03)], 'MetalLight', 12, (0.1, 0.78, 0.33), 'z')
    for i in range(3): p.torno([(0.035, 0.0), (0.03, 0.04)], ('HullRed', 'MechaYellow', 'ClothBlack')[i], 8, (-l / 2 + 0.15 + i * 0.14, 1.12, 0.32), 'z', (False, True))
    p.bloco(-l / 2 + 0.2, 0.2, 0.31, -l / 2 + 0.5, 0.5, 0.335, 'SteelGrayDark', 0.004)
    p.solido(-l / 2, 0, -0.32, l / 2, 1.1, 0.34)


@peca
def rotor_cavalete(p, rng, l=5.0, cor='MetalPlate'):
    y = 1.35
    p.torno([(0.14, -l / 2), (0.14, -l * 0.36), (0.24, -l * 0.34), (0.24, l * 0.3), (0.14, l * 0.32), (0.14, l / 2)], 'MetalLight', 14, (0, y, 0), 'x')
    rodas = [(-1.45, 0.62), (-1.1, 0.7), (-0.75, 0.8), (-0.35, 0.92), (0.1, 1.04), (0.6, 1.16)]
    for i, (x, r) in enumerate(rodas):
        p.torno([(0.2, x - 0.09), (r * 0.66, x - 0.05), (r * 0.66, x + 0.05), (0.2, x + 0.09)], 'MetalPlateDark', 18, (0, y, 0), 'x', (False, False))
        n = 20
        for q in range(n):
            if i == 4 and q in (3, 4, 5) or rng.random() < 0.04: continue
            a = math.tau * q / n + i * 0.13
            c, s = math.cos(a), math.sin(a)
            b = [(x - 0.05, y + s * r * 0.64 - c * 0.02, c * r * 0.64 + s * 0.02), (x + 0.05, y + s * r * 0.64 + c * 0.05, c * r * 0.64 - s * 0.05), (x + 0.07, y + s * r + c * 0.09, c * r - s * 0.09), (x - 0.04, y + s * r - c * 0.01, c * r + s * 0.01)]
            p.face(b, cor)
            p.face(b[::-1], cor)
    for x in (-l * 0.42, l * 0.42):
        for s in (-1, 1): p.barra((x, 0, s * 0.62), (x, y - 0.12, s * 0.1), 0.12, 0.12, 'MechaYellow', 0.01)
        p.barra((x, 0.35, -0.5), (x, 0.35, 0.5), 0.08, 0.08, 'MechaYellow')
        p.bloco(x - 0.1, y - 0.24, -0.24, x + 0.1, y - 0.1, 0.24, 'WoodDark', 0.01)
    p.casco([(x, y + math.sin(math.tau * i / 10) * r, math.cos(math.tau * i / 10) * r) for x, r in ((-1.5, 0.6), (0.7, 1.1)) for i in range(10)])
    for x in (-l * 0.42, l * 0.42): p.solido(x - 0.1, 0, -0.65, x + 0.1, y, 0.65)
    p.solido(-l / 2, y - 0.2, -0.2, l / 2, y + 0.2, 0.2)


@peca
def armario_tecnico(p, rng, n=2, cor='PlasterMint', w=0.8, d=0.55, h=1.95, aberto=(), luzes=True):
    x0 = -n * w / 2
    p.bloco(x0 + 0.02, 0, -d / 2 + 0.02, -x0 - 0.02, 0.09, d / 2 - 0.05, 'MetalDark')
    for i in range(n):
        x = x0 + (i + 0.5) * w
        if i in aberto:
            e = 0.02
            for a, b, c, dd, f, g_ in ((-w / 2, 0.09, -d / 2, -w / 2 + e, h, d / 2), (w / 2 - e, 0.09, -d / 2, w / 2, h, d / 2), (-w / 2 + e, 0.09, -d / 2, w / 2 - e, h, -d / 2 + e), (-w / 2 + e, h - e, -d / 2 + e, w / 2 - e, h, d / 2), (-w / 2 + e, 0.09, -d / 2 + e, w / 2 - e, 0.11, d / 2)): p.bloco(x + a, b, c, x + dd, f, g_, 'SteelGrayDark')
            for q in range(4):
                p.bloco(x - w / 2 + 0.05, 0.35 + q * 0.4, -d / 2 + e, x + w / 2 - 0.05, 0.6 + q * 0.4, -d / 2 + 0.12, ('ClothBlack', 'KhakiDark')[q % 2])
                p.cano([(x - 0.25 + q * 0.12, 0.34 + q * 0.4, -d / 2 + 0.12), (x - 0.2 + q * 0.1, 0.2 + q * 0.3, 0.05), (x + 0.1, 0.12, 0.12 + q * 0.03)], 0.012, ('HullRed', 'ClothNavy', 'ClothBlack', 'PaintGreen')[q], 5)
            with p.frame(x + w / 2 - 0.012, 0.1, d / 2 + 0.012, 180 + 118): p.bloco(0, 0, -0.01, w - 0.03, h - 0.12, 0.01, cor)
            continue
        p.bloco(x - w / 2 + 0.004, 0.09, -d / 2, x + w / 2 - 0.004, h, d / 2 - 0.02, cor)
        p.bloco(x - w / 2 + 0.03, 0.13, d / 2 - 0.022, x + w / 2 - 0.03, h - 0.04, d / 2, cor)
        for q in range(3): p.bloco(x - 0.2, 0.3 + q * 0.07, d / 2 - 0.004, x + 0.2, 0.32 + q * 0.07, d / 2 + 0.01, 'MetalDark')
        p.bloco(x + w / 2 - 0.1, 0.95, d / 2 - 0.004, x + w / 2 - 0.07, 1.12, d / 2 + 0.03, 'MetalLight')
        p.bloco(x - 0.22, 1.5, d / 2 - 0.004, x + 0.22, 1.72, d / 2 + 0.008, 'MetalDark')
        for q in range(4):
            aceso = luzes and rng.random() < 0.3
            p.bloco(x - 0.17 + q * 0.1, 1.58, d / 2 + 0.004, x - 0.13 + q * 0.1, 1.62, d / 2 + 0.018, rng.choice(('HotSpark', 'LightBladeRed', 'ToxicGlow')) if aceso else 'KhakiDark', em='g' if aceso else 'k')
    p.solido(x0, 0, -d / 2, -x0, h, d / 2)


@peca
def armario_simples(p, rng, n=6, cor='LabTeal', w=0.43, d=0.48, h=1.9):
    x0 = -n * w / 2
    p.bloco(x0 + 0.01, 0, -d / 2 + 0.01, -x0 - 0.01, 0.07, d / 2 - 0.04, 'MetalDark')
    p.bloco(x0, 0.07, -d / 2, -x0, h, d / 2 - 0.02, cor)
    for i in range(n):
        x = x0 + (i + 0.5) * w
        p.bloco(x - w / 2 + 0.012, 0.09, d / 2 - 0.022, x + w / 2 - 0.012, h - 0.02, d / 2, cor)
        for y in (0.32, 1.52): p.bloco(x - 0.09, y, d / 2 - 0.004, x + 0.09, y + 0.07, d / 2 + 0.007, 'MetalDark')
        p.bloco(x + w / 2 - 0.08, 0.95, d / 2 - 0.004, x + w / 2 - 0.05, 1.07, d / 2 + 0.025, 'MetalLight')
    p.solido(x0, 0, -d / 2, -x0, h, d / 2)


@peca
def estante_simples(p, rng, w=1.8, d=0.5, h=2.0, cor='SteelGrayDark', cheia=0.5, caida=False):
    for x in (-w / 2 + 0.025, w / 2 - 0.025):
        for z in (-d / 2 + 0.025, d / 2 - 0.025): p.bloco(x - 0.022, 0, z - 0.022, x + 0.022, h, z + 0.022, cor)
    for i in range(4):
        y = 0.14 + i * (h - 0.2) / 3
        p.bloco(-w / 2, y, -d / 2, w / 2, y + 0.03, d / 2, 'MetalPlate')
        x = -w / 2 + 0.08
        while x < w / 2 - 0.3 and i < 3:
            c = rng.uniform(0.24, 0.46)
            if x + c > w / 2 - 0.05: break
            if rng.random() < cheia: p.caixa((x + c / 2, y + 0.03 + c * 0.32, rng.uniform(-0.04, 0.04)), (c - 0.03, c * 0.64, d - 0.14), rng.choice(('KhakiDark', 'ClothKhaki', 'KhakiLight', 'WoodLight', 'ClothOlive')), 0, (rng.uniform(-7, 7), 0, 0))
            x += c + 0.03
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    if caida: p.tomba(0, 90, 0)


@peca
def divisoria_baixa(p, rng, w=1.6, h=1.45, cor='ClothOlive', recados=0):
    p.bloco(-w / 2, 0.08, -0.03, w / 2, h, 0.03, cor)
    p.bloco(-w / 2 - 0.02, h, -0.04, w / 2 + 0.02, h + 0.04, 0.04, 'SteelGrayLight')
    for s in (-1, 1):
        p.bloco(s * w / 2 - 0.022, 0, -0.038, s * w / 2 + 0.022, h, 0.038, 'SteelGrayLight')
        p.bloco(s * w / 2 - 0.03, 0, -0.2, s * w / 2 + 0.03, 0.04, 0.2, 'SteelGrayLight')
    for i in range(recados):
        x, y = -w / 2 + 0.18 + (i % 6) * (w - 0.36) / 5, h - 0.2 - (i // 6) * 0.17
        with p.frame(x, y, 0.0365, 0, 0, rng.uniform(-9, 9)): p.face([(-0.05, -0.05, 0), (0.05, -0.05, 0), (0.05, 0.05, 0), (-0.05, 0.05, 0)], rng.choice(('BlossomYellow', 'BlossomPink', 'PlasterSky')))
    p.solido(-w / 2, 0, -0.04, w / 2, h, 0.04)


@peca
def fogao_industrial(p, rng, w=1.6):
    p.bloco(-w / 2, 0.1, -0.4, w / 2, 0.86, 0.38, 'SteelGrayLight', 0.012)
    for x in (-w / 2 + 0.06, w / 2 - 0.06):
        for z in (-0.34, 0.32): p.bloco(x - 0.03, 0, z - 0.03, x + 0.03, 0.1, z + 0.03, 'MetalDark')
    for i in range(2): p.bloco(-w / 2 + 0.06 + i * w / 2, 0.2, 0.376, -w / 2 + w / 2 - 0.02 + i * w / 2, 0.66, 0.4, 'MetalPlateDark', 0.008)
    for i in range(6):
        x, z = -w / 2 + w / 6 + (i % 3) * w / 3, (-0.18, 0.16)[i // 3]
        p.torno([(0.13, 0.86), (0.13, 0.885), (0.09, 0.885)], 'MetalDark', 10, (x, 0, z), 'y', (False, True))
        p.torno([(0.022, 0.0), (0.018, 0.03)], 'ClothBlack', 7, (-w / 2 + 0.15 + i * (w - 0.3) / 5, 0.76, 0.38), 'z', (False, True))
    p.bloco(-w / 2, 0.86, -0.4, w / 2, 1.2, -0.36, 'SteelGrayLight')
    p.torno([(0.16, 0.89), (0.17, 1.2), (0.18, 1.2), (0.18, 1.21), (0.15, 1.21), (0.14, 1.0)], 'MetalPlate', 14, (-w / 6 * 0, 0, -0.18), 'y', (True, True))
    p.solido(-w / 2, 0, -0.4, w / 2, 0.9, 0.4)


@peca
def geladeira_industrial(p, rng, aberta=False, cor='SteelGrayLight'):
    w, h, d = 1.3, 1.95, 0.75
    p.bloco(-w / 2 + 0.03, 0, -d / 2 + 0.03, w / 2 - 0.03, 0.12, d / 2 - 0.08, 'MetalDark')
    if aberta:
        for a, b, c, dd, f, g_ in ((-w / 2, 0.12, -d / 2, -w / 2 + 0.05, h, d / 2), (w / 2 - 0.05, 0.12, -d / 2, w / 2, h, d / 2), (-w / 2 + 0.05, 0.12, -d / 2, w / 2 - 0.05, h, -d / 2 + 0.05), (-w / 2 + 0.05, h - 0.05, -d / 2 + 0.05, w / 2 - 0.05, h, d / 2), (-w / 2 + 0.05, 0.12, -d / 2 + 0.05, w / 2 - 0.05, 0.17, d / 2)): p.bloco(a, b, c, dd, f, g_, cor)
        for q in range(3): p.bloco(-w / 2 + 0.05, 0.55 + q * 0.42, -d / 2 + 0.06, w / 2 - 0.05, 0.57 + q * 0.42, d / 2 - 0.08, 'MetalLight')
        for s, giro in ((-1, -108), (1, -62)):
            with p.frame(s * w / 2, 0.12, d / 2 + 0.01, giro): p.bloco(0, 0, -0.03, w / 2 - 0.01, h - 0.12, 0.03, cor)
    else:
        p.bloco(-w / 2, 0.12, -d / 2, w / 2, h, d / 2 - 0.05, cor)
        for s in (-1, 1):
            p.bloco(min(s * 0.008, s * (w / 2 - 0.01)), 0.14, d / 2 - 0.052, max(s * 0.008, s * (w / 2 - 0.01)), h - 0.02, d / 2, cor, 0.012)
            p.bloco(s * 0.09 - 0.018, 0.8, d / 2 - 0.004, s * 0.09 + 0.018, 1.3, d / 2 + 0.05, 'MetalPlateDark', 0.008)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def filtro_ar(p, rng, w=2.2, h=2.3, d=0.9, rasgado=False):
    p.bloco(-w / 2, 0.12, -d / 2, w / 2, h, d / 2 - 0.1, 'SteelGrayDark')
    p.bloco(-w / 2 + 0.05, 0, -d / 2 + 0.05, w / 2 - 0.05, 0.12, d / 2 - 0.15, 'MetalDark')
    nx, ny = 3, 3
    for i in range(nx):
        for j in range(ny):
            x0, x1 = -w / 2 + 0.05 + i * (w - 0.1) / nx, -w / 2 + 0.05 + (i + 1) * (w - 0.1) / nx
            y0, y1 = 0.18 + j * (h - 0.24) / ny, 0.18 + (j + 1) * (h - 0.24) / ny
            if rasgado and (i, j) in ((1, 1), (2, 0)):
                p.bloco(x0 + 0.04, y0 + 0.04, d / 2 - 0.104, x1 - 0.04, y1 - 0.04, d / 2 - 0.09, 'Soot')
                continue
            p.bloco(x0 + 0.02, y0 + 0.02, d / 2 - 0.104, x1 - 0.02, y1 - 0.02, d / 2 - 0.05, 'MetalPlateDark')
            for q in range(5): p.bloco(x0 + 0.06 + q * (x1 - x0 - 0.12) / 5 + 0.01, y0 + 0.06, d / 2 - 0.054, x0 + 0.06 + (q + 1) * (x1 - x0 - 0.12) / 5 - 0.01, y1 - 0.06, d / 2 - 0.012, 'KhakiDark')
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def festa(p, rng, idade=''):
    p.bloco(-0.9, 0.72, -0.4, 0.9, 0.76, 0.4, 'EyeWhite', 0.008)
    linhas = [[(-0.92 + 1.84 * i / 8, 0.52 + (0.05 if (i + (s > 0)) % 2 else 0.0), s * 0.42) for i in range(9)] for s in (-1, 1)]
    for s, linha in zip((-1, 1), linhas):
        topo = [(q[0], 0.765, q[2]) for q in linha]
        for a, b, c, d in zip(linha, linha[1:], topo[1:], topo):
            p.face([a, b, c, d], 'BlossomPink')
            p.face([d, c, b, a], 'BlossomPink')
    for x in (-0.8, 0.8):
        for z in (-0.32, 0.32): p.bloco(x - 0.025, 0, z - 0.025, x + 0.025, 0.72, z + 0.025, 'MetalPlateDark')
    p.torno([(0.2, 0.77), (0.2, 0.89), (0.19, 0.9)], 'CharFur', 18, (0, 0, 0))
    p.torno([(0.13, 0.9), (0.13, 0.99), (0.12, 1.0)], 'BlossomPink', 16, (0, 0, 0))
    for i in range(6):
        a = math.tau * i / 6
        p.torno([(0.008, 1.0), (0.008, 1.08)], 'EyeWhite', 5, (math.cos(a) * 0.08, 0, math.sin(a) * 0.08))
    for i, (x, z) in enumerate(((-0.62, 0.2), (-0.55, -0.2), (0.5, 0.22), (0.62, -0.16), (-0.28, 0.26))):
        p.torno([(0.08, 0.768), (0.085, 0.776)], 'EyeWhite', 12, (x, 0, z))
        if i % 2 == 0: p.torno([(0.05, 0.776), (0.002, 0.93)], ('BlossomYellow', 'LabTeal', 'HullRed')[i // 2], 10, (x, 0.0, z))
    for i, (x, z, r, cor) in enumerate(((-1.05, 0.5, 0.13, 'HullRed'), (1.0, -0.55, 0.12, 'BlossomYellow'), (0.9, 0.62, 0.14, 'LabTeal'))): p.bola((x, r * 0.7, z), (r, r * 0.72, r), cor, 1)
    p.solido(-0.9, 0, -0.4, 0.9, 0.78, 0.4)
    p.soltos = True


@peca
def capacetes(p, rng, n=5, m=4, passo=0.42):
    p.soltos = True
    for i in range(n):
        for j in range(m):
            if (i, j) == (n - 1, m - 1): continue
            x, z = (i - (n - 1) / 2) * passo + rng.uniform(-0.015, 0.015), (j - (m - 1) / 2) * passo + rng.uniform(-0.015, 0.015)
            cor = ('MechaYellow', 'EyeWhite', 'MechaYellow', 'ClothBlue', 'HullRed')[(i * 2 + j * 3) % 5]
            p.torno([(0.155, 0.0), (0.125, 0.03), (0.115, 0.09), (0.05, 0.15)], cor, 9, (x, 0, z), 'y', (False, True))
            p.bloco(x - 0.09, 0.004, z + 0.11, x + 0.09, 0.018, z + 0.21, cor)
    for i, (x, z) in enumerate(((-n * passo / 2 - 0.1, m * passo / 2 + 0.1), (0.0, m * passo / 2 + 0.2), (n * passo / 2 + 0.1, m * passo / 2 + 0.08))):
        p.torno([(0.03, 0.0), (0.03, 0.07 + 0.03 * i), (0.012, 0.08 + 0.03 * i)], 'CharFur', 8, (x, 0, z))


@peca
def pilha_roupa(p, rng, r=1.6, h=1.0, n=30):
    p.soltos = True
    cores = ('HazmatSuit', 'LabWhite', 'ClothOlive', 'HazmatSuit', 'JumpOrange', 'ClothGray')
    for i in range(n):
        t = i / n
        a, q = i * 2.4, r * math.sqrt(1 - t) * (1.0 if i < n * 0.4 else 0.72)
        e = rng.uniform(0.32, 0.5)
        p.bola((math.cos(a) * q * 0.82, h * t * 0.86 + 0.08, math.sin(a) * q * 0.82), (e * rng.uniform(1.0, 1.4), e * rng.uniform(0.34, 0.5), e * rng.uniform(0.8, 1.1)), cores[(i * 5 + i // 3) % 6], 1 if i % 4 == 0 else 0)
    p.casco([(math.cos(math.tau * i / 10) * r * q, y, math.sin(math.tau * i / 10) * r * q) for i in range(10) for y, q in ((0, 0.95), (h * 0.95, 0.3))])


@peca
def papel_continuo(p, rng, l=5.0, voltas=7):
    p.soltos = True
    for lado, y0 in ((0, 0.006),):
        pts = [(0.0, 0.0)]
        a = 0.0
        for i in range(voltas * 3):
            a += rng.uniform(-0.7, 0.7)
            pts.append((pts[-1][0] + math.cos(a) * l / (voltas * 3) * 1.4, pts[-1][1] + math.sin(a) * l / (voltas * 3) * 1.4))
        for i, (q, w) in enumerate(zip(pts, pts[1:])):
            dx, dz = w[0] - q[0], w[1] - q[1]
            c = math.hypot(dx, dz)
            nx, nz = -dz / c * 0.19, dx / c * 0.19
            y1, y2 = 0.014 + 0.05 * abs(math.sin(i * 1.3)), 0.014 + 0.05 * abs(math.sin((i + 1) * 1.3))
            cima = [(q[0] - nx, y1, q[1] - nz), (q[0] + nx, y1, q[1] + nz), (w[0] + nx, y2, w[1] + nz), (w[0] - nx, y2, w[1] - nz)]
            p.face(cima, 'Paper' if i % 2 else 'EyeWhite')
            p.face(cima[::-1], 'Paper')


@peca
def tambor_queima(p, rng):
    p.torno([(0.29, 0.0), (0.29, 0.28), (0.3, 0.3), (0.29, 0.32), (0.29, 0.6), (0.3, 0.62), (0.29, 0.64), (0.29, 0.86), (0.265, 0.86), (0.26, 0.6)], lambda i, s: 'Soot' if i > 6 or (i + s) % 5 == 0 else 'Rust', 14, (0, 0, 0), 'y', (True, True))
    for i in range(7):
        a = i * 0.9
        p.bola((math.cos(a) * 0.12, 0.62 + 0.03 * (i % 3), math.sin(a) * 0.12), (0.12, 0.05, 0.1), ('Soot', 'ClothGray', 'Cinder')[i % 3], 0)
    for i in range(4):
        with p.frame(math.cos(i * 1.7) * 0.1, 0.72 + i * 0.03, math.sin(i * 1.7) * 0.1, i * 50, 20 - i * 14, 12): p.bloco(-0.1, 0, -0.14, 0.1, 0.004, 0.14, ('Paper', 'KhakiDark')[i % 2])
    for i in range(5):
        a = math.tau * i / 5
        p.torno([(0.035, -0.004), (0.035, 0.004)], 'Soot', 7, (math.cos(a) * 0.29, 0.14, math.sin(a) * 0.29), 'x')
    p.soltos = True
    p.solido(-0.29, 0, -0.29, 0.29, 0.86, 0.29)


@peca
def quadro_crachas(p, rng, colunas=8, linhas=5, falta=((5, 2),)):
    w, h = colunas * 0.13 + 0.16, linhas * 0.2 + 0.34
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.03, 'WoodDark', 0.006)
    p.bloco(-w / 2 + 0.03, -h / 2 + 0.03, 0.028, w / 2 - 0.03, h / 2 - 0.03, 0.037, 'PaintGreen')
    p.texto('NA USINA', (0, h / 2 - 0.11, 0.044), 0.07, 'EyeWhite')
    for i in range(colunas):
        for j in range(linhas):
            x, y = -w / 2 + 0.145 + i * 0.13, h / 2 - 0.27 - j * 0.2
            p.bloco(x - 0.006, y + 0.05, 0.035, x + 0.006, y + 0.062, 0.06, 'MetalLight')
            if (i, j) in falta: continue
            with p.frame(x, y, 0.05, 0, 0, rng.uniform(-5, 5)):
                p.bloco(-0.042, -0.065, -0.004, 0.042, 0.05, 0.004, 'EyeWhite')
                p.bloco(-0.03, -0.02, 0.003, 0.03, 0.04, 0.0105, ('SkinDark', 'Skin', 'ClothGray')[(i + j) % 3])


@peca
def fila(p, rng, tipo='malas', n=6, passo=0.7):
    p.soltos = True
    for i in range(n):
        z = (i - (n - 1) / 2) * passo
        x = rng.uniform(-0.05, 0.05)
        if tipo == 'malas':
            w, h = rng.uniform(0.5, 0.66), rng.uniform(0.36, 0.48)
            cor = ('ClothRed', 'Leather', 'ClothNavy', 'ClothGreen', 'ClothBrown', 'ClothGray')[i % 6]
            with p.frame(x, 0, z, rng.uniform(-9, 9)):
                p.bloco(-w / 2, 0.02, -0.1, w / 2, h, 0.1, cor, 0.02)
                for s in (-1, 1): p.bloco(s * w * 0.28 - 0.02, 0.018, -0.106, s * w * 0.28 + 0.02, h + 0.004, 0.106, 'CharLeatherDark')
                p.cano([(-0.07, h, 0), (-0.06, h + 0.05, 0), (0.06, h + 0.05, 0), (0.07, h, 0)], 0.012, 'CharLeatherDark', 5)
                for s in (-1, 1): p.bloco(s * w * 0.42 - 0.02, 0, -0.09, s * w * 0.42 + 0.02, 0.022, 0.09, 'MetalDark')
        else:
            for s in (-1, 1):
                with p.frame(x + s * 0.07, 0, z, rng.uniform(-4, 4)):
                    p.prisma([(-0.13, 0.0), (0.14, 0.0), (0.15, 0.05), (0.06, 0.09), (-0.02, 0.12), (-0.03, 0.27), (-0.13, 0.27)], 'x', -0.045, 0.045, ('ClothBlack', 'CharLeatherDark')[i % 2])


@peca
def cama_chao(p, rng, cor='ClothOlive', desfeita=True):
    p.soltos = True
    p.bloco(-0.42, 0.0, -0.95, 0.42, 0.13, 0.95, 'ClothGray', 0.03)
    giro = rng.uniform(-7, 7) if desfeita else 0
    with p.frame(0.02, 0.125, 0.3, giro): p.bloco(-0.45, 0.0, -0.55, 0.45, 0.055, 0.6, cor, 0.02)
    with p.frame(0.05, 0.16, -0.22, giro + 9): p.bloco(-0.4, 0.0, -0.12, 0.38, 0.07, 0.14, cor, 0.03)
    with p.frame(0.0, 0.12, -0.72, rng.uniform(-12, 12)): p.bloco(-0.25, 0.0, -0.15, 0.25, 0.1, 0.15, 'ClothKhaki', 0.035)


@peca
def tela(p, rng, w=2.0, h=2.3, cor='MetalPlateDark', porta=False):
    for x in (-w / 2 + 0.02, w / 2 - 0.02): p.bloco(x - 0.02, 0, -0.02, x + 0.02, h, 0.02, cor)
    for y in (0.06, h / 2, h - 0.03): p.bloco(-w / 2 + 0.04, y - 0.018, -0.015, w / 2 - 0.04, y + 0.018, 0.015, cor)
    n = round(w / 0.16)
    for i in range(1, n): p.bloco(-w / 2 + i * w / n - 0.005, 0.06, -0.005, -w / 2 + i * w / n + 0.005, h - 0.04, 0.005, 'MetalLight')
    p.solido(-w / 2, 0, -0.03, w / 2, h, 0.03)


@peca
def cortina(p, rng, w=2.4, h=2.4, cor='Glass', rasgada=True, teto=None):
    if teto:
        for s in (-0.42, 0.42): p.barra((s * w, h, 0), (s * w, teto, 0), 0.02, 0.02, 'MetalLight')
    p.cano([(-w / 2, h, 0), (w / 2, h, 0)], 0.02, 'MetalLight', 6)
    n = round(w / 0.24)
    for i in range(n):
        if rasgada and rng.random() < 0.25: continue
        x = -w / 2 + (i + 0.5) * w / n
        c = h - (0.06 if rng.random() < 0.7 else rng.uniform(0.6, 1.4))
        g = rng.uniform(-0.03, 0.03)
        a = [(x - w / n * 0.54, h, 0), (x + w / n * 0.54, h, 0), (x + w / n * 0.5, h - c, g), (x - w / n * 0.5, h - c, g)]
        p.face(a[::-1], cor)
        p.face(a, cor)


@peca
def grafico_dose(p, rng, w=2.2, h=1.3, n=14):
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.02, 'EyeWhite', 0.004)
    p.texto('DOSE DA EQUIPE', (0, h / 2 - 0.12, 0.027), 0.09, 'Black')
    for j in range(5): p.bloco(-w / 2 + 0.1, -h / 2 + 0.14 + j * 0.19, 0.018, w / 2 - 0.08, -h / 2 + 0.146 + j * 0.19, 0.0265, 'SteelGrayLight')
    for i in range(n):
        t = i / (n - 1)
        alto = 0.05 + 0.62 * t ** 2.2 + rng.uniform(0, 0.05)
        x = w / 2 - 0.17 - i * (w - 0.34) / (n - 1)
        if i == n - 1: alto = h - 0.16
        p.bloco(x - 0.045, -h / 2 + 0.14, 0.018, x + 0.045, -h / 2 + 0.14 + alto, 0.034, 'LabTeal' if t < 0.5 else 'JumpOrange' if t < 0.8 else 'HullRed')


@peca
def risquinhos(p, rng, dias=37, cor='EyeWhite'):
    for i in range(dias):
        g, k = divmod(i, 5)
        linha, col = divmod(g, 6)
        x, y = 0.75 - col * 0.27 - (k * 0.04 if k < 4 else 0.06), 0.3 - linha * 0.26
        if k < 4: p.barra((x, y - 0.08, 0.005), (x + rng.uniform(-0.008, 0.008), y + 0.08, 0.005), 0.01, 0.006, cor)
        else: p.barra((x - 0.09, y - 0.07, 0.0115), (x + 0.09, y + 0.07, 0.0115), 0.01, 0.006, cor)


@peca
def tambor(p, rng, cor='MechaYellow', deitado=False):
    p.torno([(0.28, 0.0), (0.29, 0.02), (0.28, 0.04), (0.28, 0.28), (0.293, 0.3), (0.28, 0.32), (0.28, 0.56), (0.293, 0.58), (0.28, 0.6), (0.28, 0.84), (0.29, 0.86), (0.28, 0.88), (0.25, 0.86)], lambda i, s: 'Rust' if i in (0, 1, 10, 11, 12) else cor, 12, (0, 0, 0))
    if deitado: p.tomba(0, 90, 0)
    p.solido(-0.28, 0, -0.28, 0.28, 0.88, 0.28) if not deitado else p.solido(-0.28, 0, 0.0, 0.28, 0.56, 0.88)


Kit.entram = getattr(Kit, 'entram', set()) | {'cortina', 'pilha_roupa', 'papel_continuo'}
if __name__ == '__main__':
    from ZM_vitrine import cenario
    lista = [(casco_transporte, {}), (torno_mecanico, {}), (rotor_cavalete, {}), (armario_tecnico, dict(n=3, aberto=(1,))), (estante_simples, {}), (divisoria_baixa, dict(recados=9)), (fogao_industrial, {}), (geladeira_industrial, dict(aberta=True)), (geladeira_industrial, {}), (filtro_ar, dict(rasgado=True)), (festa, {}), (capacetes, {}), (pilha_roupa, {}), (papel_continuo, {}), (tambor_queima, {}),
             (quadro_crachas, {}), (fila, {}), (fila, dict(tipo='botas', passo=0.36)), (cama_chao, {}), (tela, {}), (cortina, {}), (grafico_dose, {}), (risquinhos, {}), (tambor, {}), (tambor, dict(deitado=True))]
    pedidos = args()
    for i, (f, var) in enumerate(lista):
        if pedidos and f.__name__ not in pedidos: continue
        molde = molda(f.__name__, f.desenha, 1, var)
        cenario(molde, 'historia_%02d_%s' % (i, f.__name__), vistas=((28, 16),))
        print(f.__name__, sum(len(ids) - 2 for v_, fs in molde.camadas.values() for ids, c, l in fs), 'tri', *confere(molde)[:3])
