from ZM_molde import *

sombra = {'LabTeal': 'AirlinerTeal', 'ClothOlive': 'OliveDark', 'MetalPlate': 'MetalPlateDark', 'MetalPlateDark': 'MetalDark', 'LabWhite': 'MetalLight', 'PlasterMint': 'PaintGreen', 'ClothKhaki': 'KhakiDark', 'Sandstone': 'SandstoneDark', 'WoodLight': 'WoodDark', 'WoodDark': 'RootDark', 'MechaYellow': 'BrassDark', 'JumpOrange': 'Rust', 'ClothNavy': 'ClothBlack', 'HullRed': 'CharMouth', 'ClothWhite': 'WinterShade', 'PlasterCream': 'KhakiLight', 'PlasterSky': 'MetalPlate', 'ClothBlue': 'ClothNavy', 'ClothGreen': 'PaintGreen', 'PlasterWhite': 'FloorTile', 'MetalDark': 'ClothBlack', 'KhakiDark': 'Ichor', 'KhakiLight': 'ClothKhaki', 'SteelGrayDark': 'MechaGray', 'SteelGrayLight': 'SteelGrayDark', 'Airliner': 'SteelGrayLight'}


def tom(cor): return sombra.get(cor, cor)


def persiana(p, x0, x1, y, z, n, passo, cor, alto=0.02, sai=0.011):
    for i in range(n):
        yy = y - i * passo
        p.prisma([(z - 0.002, yy + alto), (z + sai, yy), (z - 0.002, yy)], 'x', x0, x1, cor)
        p.face([(x0, yy - alto * 0.55, z + 0.0065), (x1, yy - alto * 0.55, z + 0.0065), (x1, yy - 0.0005, z + 0.0065), (x0, yy - 0.0005, z + 0.0065)], 'Black')


def roda(p, c, r, w, eixo='x', cor='Rubber', calota='MetalLight', lados=10):
    i = 'xyz'.index(eixo)
    centro = lambda t: tuple(c[q] + (t if q == i else 0) for q in range(3))
    p.torno([(r * 0.62, -w / 2), (r * 0.94, -w / 2), (r, -w * 0.28), (r, w * 0.28), (r * 0.94, w / 2), (r * 0.62, w / 2)], cor, lados, centro(0), eixo)
    p.torno([(r * 0.5, -w * 0.62), (r * 0.5, w * 0.62)], calota, 6, centro(0), eixo)


def rodizio(p, x, z, alto=0.12, giro=0.0, r=0.045):
    with p.frame(x, 0, z, giro):
        p.torno([(r, -0.013), (r, 0.013)], 'Rubber', 8, (0, r, -0.02), 'x')
        p.torno([(r * 0.5, -0.0185), (r * 0.5, 0.0185)], 'MetalLight', 5, (0, r, -0.02), 'x')
        for s in (-1, 1): p.bloco(s * 0.0245 - 0.0035, r - 0.012, -0.034, s * 0.0245 + 0.0035, alto - 0.01, 0.016, 'MetalLight')
        p.bloco(-0.03, alto - 0.014, -0.036, 0.03, alto, 0.03, 'MetalLight')


def papel(p, x, y, z, giro=0, n=1, cor='Paper', w=0.21, d=0.29, linhas=True):
    with p.frame(x, y, z, giro):
        alto = 0.005 + n * 0.004
        p.bloco(-w / 2, 0, -d / 2, w / 2, alto, d / 2, cor, topo=cor, base='WinterShade')
        if linhas:
            for i in range(4): p.face([(-w * 0.36, alto + 0.0062, d * (-0.3 + i * 0.16)), (-w * 0.36, alto + 0.0062, d * (-0.27 + i * 0.16)), (w * (0.36 - 0.18 * (i % 2)), alto + 0.0062, d * (-0.27 + i * 0.16)), (w * (0.36 - 0.18 * (i % 2)), alto + 0.0062, d * (-0.3 + i * 0.16))], 'MetalPlateDark')


def prancheta(p, x, y, z, giro=0):
    with p.frame(x, y, z, giro):
        p.bloco(-0.12, 0, -0.165, 0.12, 0.008, 0.165, 'WoodDark')
        p.bloco(-0.105, 0.008, -0.135, 0.105, 0.0142, 0.15, 'Paper')
        p.bloco(-0.05, 0.003, -0.16, 0.05, 0.024, -0.125, 'MetalLight', 0.005)
        for i in range(4): p.face([(-0.08, 0.0205, -0.08 + i * 0.05), (-0.08, 0.0205, -0.068 + i * 0.05), (0.08 - 0.05 * (i % 2), 0.0205, -0.068 + i * 0.05), (0.08 - 0.05 * (i % 2), 0.0205, -0.08 + i * 0.05)], 'MetalPlateDark')


def pasta(p, x, y, z, giro=0, cor='ClothKhaki', n=3):
    with p.frame(x, y, z, giro):
        for i in range(n):
            with p.frame(0.012 * ((i * 7) % 3 - 1), i * 0.017, 0.01 * ((i * 5) % 3 - 1), ((i * 11) % 7 - 3) * 1.6):
                p.bloco(-0.12, 0, -0.16, 0.12, 0.016, 0.16, (cor, 'KhakiLight', 'ClothKhaki')[i % 3])
                p.bloco(-0.105, 0.0035, 0.155, 0.105, 0.012, 0.166, 'Paper')


def caneca(p, x, y, z, giro=0, cor='ClothWhite'):
    with p.frame(x, y, z, giro):
        p.torno([(0.036, 0), (0.04, 0.012), (0.04, 0.092), (0.032, 0.092), (0.032, 0.07)], cor, 10)
        p.disco_chao((0, 0.0755, 0), 0.0318, 'RootDark', 10)
        p.cano([(0.038, 0.076, 0), (0.064, 0.07, 0), (0.064, 0.034, 0), (0.038, 0.026, 0)], 0.007, cor, 4)


def telefone(p, x, y, z, giro=0, cor='ClothBlack', fora=False):
    with p.frame(x, y, z, giro):
        p.prisma([(-0.09, 0), (0.09, 0), (0.09, 0.03), (-0.03, 0.085), (-0.09, 0.085)], 'x', -0.085, 0.085, cor, encolhe=0.008)
        with p.frame(0, 0.0575, 0.03, 0, 24.6):
            p.disco_chao((0, 0.0075, 0.004), 0.05, 'MetalLight', 10)
            p.disco_chao((0, 0.0145, 0.004), 0.022, cor, 8)
        with p.frame(0.17 if fora else 0, 0.002 if fora else 0.082, 0.03 if fora else -0.055, 70 if fora else 0):
            p.bloco(-0.075, 0.022, -0.016, 0.075, 0.046, 0.016, cor, 0.006)
            for s in (-1, 1): p.bloco(s * 0.082 - 0.024, 0.0, -0.024, s * 0.082 + 0.024, 0.036, 0.024, cor, 0.007)
        if fora: p.cano([(0.17, 0.018, 0.1), (0.14, 0.012, 0.14), (0.09, 0.012, 0.13), (0.06, 0.02, 0.085)], 0.007, cor, 4)


def luminaria(p, x, y, z, giro=0, cor='PaintGreen', acesa=False):
    with p.frame(x, y, z, giro):
        p.torno([(0.075, 0), (0.075, 0.012), (0.03, 0.026)], cor, 10)
        p.cano([(0, 0.02, 0), (0, 0.2, -0.05), (0, 0.38, 0.06)], 0.008, 'Brass', 5)
        with p.frame(0, 0.4, 0.09, 0, 28):
            p.torno([(0.025, 0.05), (0.035, 0.03), (0.085, -0.035), (0.078, -0.035), (0.03, 0.022)], cor, 10)
            p.torno([(0.012, 0.02), (0.026, -0.006), (0.014, -0.026)], 'Flash' if acesa else 'EyeWhite', 6, em='g' if acesa else 'k')
        if acesa: p.luz(0, 0.3, 0.12, 'Flash', 3.5, 1.1, 0.05)


def livro(p, x, y, z, giro=0, cor='ClothRed', w=0.15, h=0.035, d=0.22):
    with p.frame(x, y, z, giro):
        p.bloco(-w / 2, 0, -d / 2, w / 2, h + 0.001, d / 2, cor)
        for s in (-1, 1): p.bloco(-w / 2 + 0.012, 0.0075, s * d / 2 - 0.004, w / 2 + 0.004, h - 0.0075, s * d / 2 + 0.004, 'Paper')


def casaco(p, cor='LabWhite', comprido=0.95, seed=0, w=0.38, d=0.13, cracha=True, sujo=None):
    rng = random.Random(seed)
    n = 10
    linhas = []
    for h, lx, lz in ((0.02, 0.13, 0.35), (-0.03, 0.34, 0.55), (-0.1, 0.92, 0.8), (-0.4, 0.84, 0.86), (-0.62, 0.9, 1.0), (-1.0, 1.08, 1.25)):
        giro = rng.uniform(-0.03, 0.03)
        linhas.append([(math.cos(math.tau * (s + 0.5) / n) * w / 2 * lx, h * comprido, math.sin(math.tau * (s + 0.5) / n + giro) * d / 2 * lz * (1.0 + (0.2 * (-1) ** s if h < -0.5 else 0))) for s in range(n)])
    p.aneis(linhas, cor, liso=True)
    for s in (-1, 1):
        p.cano([(s * w * 0.3, -0.07 * comprido, 0), (s * w * 0.44, -0.12 * comprido, 0.002), (s * w * 0.53, -0.32 * comprido, 0.01), (s * w * 0.52, -0.62 * comprido, 0.03)], [0.04, 0.05, 0.046, 0.05], cor, 6)
        p.barra((s * 0.028, 0.012 * comprido, d * 0.2), (s * 0.05, -0.3 * comprido, d * 0.475), 0.036, 0.012, tom(cor))
    for (y0, z0), (y1, z1) in (((-0.29, 0.44), (-0.41, 0.45)), ((-0.4, 0.44), (-0.62, 0.62)), ((-0.61, 0.605), (-0.99, 0.765))): p.barra((0, y0 * comprido, d * z0), (0, y1 * comprido, d * z1), 0.012, 0.014, tom(cor))
    p.bloco(0.045, -0.4 * comprido, d * 0.36, 0.12, -0.3 * comprido, d * 0.46, tom(cor))
    if cracha: p.bloco(-0.115, -0.36 * comprido, d * 0.36, -0.065, -0.27 * comprido, d * 0.475, 'LabTeal')


def bota(p, x, z, giro=0, cor='Rubber', y=0.0, cai=False):
    with p.frame(x, y + (0.05 if cai else 0), z, giro, 0, 90 if cai else 0):
        p.torno([(0.048, 0.05), (0.05, 0.16), (0.056, 0.27), (0.044, 0.27), (0.04, 0.2)], cor, 8, (0, 0, -0.05))
        p.prisma([(-0.1, 0.02), (0.13, 0.02), (0.135, 0.05), (0.1, 0.075), (0.0, 0.105), (-0.1, 0.105)], 'x', -0.045, 0.045, cor, encolhe=0.012)
        p.bloco(-0.049, 0, -0.105, 0.049, 0.02, 0.14, 'ClothBlack')


def capacete(p, x, y, z, giro=0, cor='MechaYellow'):
    with p.frame(x, y, z, giro):
        p.torno([(0.128, 0.0), (0.13, 0.03), (0.118, 0.08), (0.075, 0.125), (0.02, 0.138)], cor, 10)
        p.prisma([(math.cos(math.radians(t)) * 0.148, math.sin(math.radians(t)) * (0.2 if 0 < t < 180 else 0.148)) for t in range(0, 360, 30)], 'y', 0.0, 0.014, cor)
        p.bloco(-0.018, 0.06, -0.11, 0.018, 0.147, 0.11, cor, 0.012)


@peca
def armario_metal(p, rng, n=1, portas=None, cor='LabTeal', h=1.9, conteudo=True, numero=1, w=0.43, d=0.48):
    total, t, frente = n * w, 0.016, d / 2
    portas = portas or ''.join(rng.choice('fffea') for _ in range(n))
    p.bloco(-total / 2 + 0.012, 0, -d / 2 + 0.012, total / 2 - 0.012, 0.08, d / 2 - 0.035, 'MetalDark')
    p.bloco(-total / 2, 0.08, -d / 2, total / 2, h - 0.02, -d / 2 + 0.012, tom(cor))
    p.bloco(-total / 2, 0.08, -d / 2 + 0.012, total / 2, 0.1, d / 2, cor)
    p.bloco(-total / 2 - 0.006, h - 0.02, -d / 2 - 0.004, total / 2 + 0.006, h + 0.012, d / 2 + 0.03, cor, 0.008)
    for i in range(n + 1):
        x = -total / 2 + i * w
        x0, x1 = (x, x + t) if i == 0 else (x - t, x) if i == n else (x - t / 2, x + t / 2)
        p.bloco(x0, 0.1, -d / 2 + 0.012, x1, h - 0.02, d / 2, cor)
    p.solido(-total / 2, 0, -d / 2, total / 2, h, d / 2 + 0.02)
    for i in range(n):
        x0, estado = -total / 2 + i * w, portas[i % len(portas)]
        meio = x0 + w / 2
        if estado != 'f':
            p.bloco(x0 + t / 2, h - 0.34, -d / 2 + 0.012, x0 + w - t / 2, h - 0.328, d / 2 - 0.03, cor)
            p.cano([(x0 + t / 2, h - 0.4, 0), (x0 + w - t / 2, h - 0.4, 0)], 0.009, 'MetalLight', 6)
            if conteudo:
                tipo = rng.random()
                if tipo < 0.75:
                    p.cano([(meio, h - 0.392, 0), (meio + 0.022, h - 0.37, 0), (meio, h - 0.352, 0), (meio - 0.02, h - 0.37, 0)], 0.004, 'MetalLight', 4)
                    with p.frame(meio, h - 0.44, 0, 90 + rng.uniform(-8, 8)):
                        p.cano([(0, 0.05, 0), (0, 0.02, 0)], 0.005, 'MetalLight', 4)
                        casaco(p, rng.choice(('LabWhite', 'ClothNavy', 'ClothOlive', 'JumpOrange')), rng.uniform(0.7, 0.95), rng.randrange(99), 0.33)
                if tipo < 0.5:
                    bota(p, meio - 0.075, 0.04, 6, rng.choice(('Rubber', 'CharLeatherDark')), 0.1)
                    bota(p, meio + 0.065, 0.03, -9, 'Rubber', 0.1)
                elif tipo > 0.75: p.bloco(meio - 0.13, 0.1, -0.13, meio + 0.1, 0.36, 0.15, 'WoodLight', 0.006)
                if rng.random() < 0.5: capacete(p, meio, h - 0.328, -0.01, rng.uniform(-30, 30), rng.choice(('MechaYellow', 'ClothWhite', 'HullRed')))
                else:
                    for q in range(3): p.bloco(meio - 0.12 + q * 0.004, h - 0.328 + q * 0.045, -0.13, meio + 0.09 - q * 0.006, h - 0.283 + q * 0.045, 0.1, ('ClothBlue', 'ClothWhite', 'ClothGray')[(q + i) % 3], 0.012)
            p.ponto('prateleira', meio + 0.08, h - 0.327, 0.17)
        antes = portas[(i - 1) % len(portas)] if i else 'f'
        abre = 0 if estado == 'f' else rng.uniform(13, 27) if estado == 'e' else rng.uniform(84, 89) if antes == 'e' else rng.uniform(86, 103)
        for y in (0.28, h - 0.24): p.cano([(x0 + 0.004, y - 0.045, frente + 0.013), (x0 + 0.004, y + 0.045, frente + 0.013)], 0.0165, 'MetalLight', 6)
        with p.frame(x0 + 0.004, 0, frente + 0.023, -abre):
            pw, e = w - 0.008, 0.02
            p.bloco(0, 0.105, -e, pw, h - 0.026, 0, cor, 0.005)
            persiana(p, pw * 0.24, pw * 0.76, h - 0.17, 0, 4, 0.036, tom(cor))
            persiana(p, pw * 0.24, pw * 0.76, 0.34, 0, 3, 0.036, tom(cor))
            p.bloco(pw * 0.36, h - 0.4, -0.004, pw * 0.64, h - 0.33, 0.007, 'Paper')
            p.texto(str(numero + i).zfill(2), (pw * 0.5, h - 0.365, 0.013), 0.042, 'Black')
            p.bloco(pw - 0.092, 0.98, -0.004, pw - 0.032, 1.16, 0.007, 'MetalDark')
            p.bloco(pw - 0.074, 1.03, 0.004, pw - 0.05, 1.13, 0.024, 'MetalLight', 0.005)
            if estado != 'f':
                p.bloco(pw * 0.44, 0.16, -e - 0.012, pw * 0.56, h - 0.08, -e + 0.002, tom(cor))
                if estado == 'a' and rng.random() < 0.6: p.bloco(pw * 0.16, 1.38, -e - 0.0085, pw * 0.42, 1.6, -e + 0.002, rng.choice(('EyeWhite', 'PlasterPeach', 'PlasterSky')))


def lencol(p, w, z0, z1, y, cor, rng, dobra='EyeWhite', cai=0.2, torto=0.0, amassa=0.012):
    xs = [(-w / 2 - 0.046, -cai), (-w / 2 - 0.05, -0.05), (-w / 2 + 0.012, 0.014), (-w * 0.17, 0.02), (w * 0.17, 0.02), (w / 2 - 0.012, 0.014), (w / 2 + 0.05, -0.05), (w / 2 + 0.046, -cai)]
    nz = 5
    linhas = []
    for j in range(nz + 1):
        t = j / nz
        linha = []
        for i, (x, h) in enumerate(xs):
            q = i / (len(xs) - 1) - 0.5
            z = z0 + torto * q + (z1 - z0 - torto * q) * t
            solto = amassa * (0.5 + noise.noise(Vector((x * 5 + rng.random() * 0.2, z * 4, cai * 9)))) if 1 < i < 6 else 0
            linha.append((x + (0.008 * math.sin(j * 1.9 + i) if i in (0, 7) else 0), y + h + max(0, solto) + (0.025 * math.sin(j * 1.3 + i) if i in (0, 7) else 0), z))
        linhas.append(linha)
    p.folha(linhas, cor, 0.012)
    if dobra:
        faixa = [[(x * 1.012 if abs(x) > w * 0.4 else x, h + 0.016, z - 0.02 if k == 0 else z + 0.13 + torto * 0.1) for x, h, z in linhas[0]] for k in (0, 1)]
        p.folha(faixa, dobra, 0.012)


def grade_cama(p, w, z, y0, y1, cor, raio=0.02, barras=4):
    p.cano([(-w / 2, y0, z), (-w / 2, y1, z), (w / 2, y1, z), (w / 2, y0, z)], raio, cor, 6, 0.07)
    p.cano([(-w / 2, y0 + (y1 - y0) * 0.35, z), (w / 2, y0 + (y1 - y0) * 0.35, z)], raio * 0.7, cor, 6)
    for i in range(barras): p.cano([(-w / 2 + (i + 1) * w / (barras + 1), y0 + (y1 - y0) * 0.35, z), (-w / 2 + (i + 1) * w / (barras + 1), y1 - 0.002, z)], raio * 0.5, cor, 4)


def leito(p, rng, y, w, cor, manta, arrumada, colchao=True, listra='ClothBlue'):
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.012) - 0.014, y - 0.045, -0.975, s * (w / 2 - 0.012) + 0.014, y + 0.02, 0.975, cor)
    for i in range(6): p.bloco(-w / 2 + 0.026, y - 0.012, -0.85 + i * 0.34 - 0.035, w / 2 - 0.026, y, -0.85 + i * 0.34 + 0.035, tom(cor))
    if not colchao: return
    p.bloco(-w / 2 + 0.035, y - 0.003, -0.955, w / 2 - 0.035, y + 0.13, 0.955, 'ClothWhite', 0.035)
    for s in (-1, 0, 1): p.bloco(s * 0.2 - 0.022, y + 0.12, -0.915, s * 0.2 + 0.022, y + 0.1365, 0.915, listra)
    topo = y + 0.13
    p.almofada((rng.uniform(-0.03, 0.03), topo + 0.072, -0.75), 0.6, 0.15, 0.36, 'EyeWhite', (rng.uniform(-9, 9) if not arrumada else 0, 0, 0))
    if manta:
        if arrumada: lencol(p, w - 0.07, -0.46, 0.94, topo + 0.006, manta, rng, cai=0.1)
        else: lencol(p, w - 0.07, rng.uniform(-0.1, 0.15), 0.94, topo + 0.006, manta, rng, None, 0.1, rng.uniform(-0.5, 0.5), 0.05)


@peca
def beliche(p, rng, andares=2, cor='MetalPlateDark', manta='ClothOlive', arrumada=None, colchao=True, escada=1):
    w = 0.92
    alturas = [0.4, 1.28][:andares]
    topo = alturas[-1] + 0.46
    for z in (-1.0, 1.0):
        p.cano([(-w / 2, 0.012, z), (-w / 2, topo, z), (w / 2, topo, z), (w / 2, 0.012, z)], 0.024, cor, 6, 0.08)
        for s in (-1, 1): p.torno([(0.032, 0), (0.03, 0.045)], 'Rubber', 6, (s * w / 2, 0, z))
        for y in alturas:
            for q in (0.06, 0.25): p.cano([(-w / 2, y + q, z), (w / 2, y + q, z)], 0.014, cor, 5)
            for i in range(2): p.cano([(-w / 2 + (i + 1) * w / 3, y + 0.06, z), (-w / 2 + (i + 1) * w / 3, y + 0.25, z)], 0.009, cor, 4)
    for i, y in enumerate(alturas):
        for s in (-1, 1):
            for z in (-0.985, 0.985): p.bloco(s * (w / 2 - 0.012) - 0.02, y - 0.055, z - 0.03, s * (w / 2 - 0.012) + 0.02, y + 0.03, z + 0.03, tom(cor))
        feita = arrumada if arrumada is not None else rng.random() < 0.6
        tem = colchao if isinstance(colchao, bool) else colchao[i]
        leito(p, rng, y, w - 0.03, cor, manta if tem else None, feita, tem)
        p.solido(-w / 2, 0 if i == 0 else y - 0.05, -1.0, w / 2, y + 0.13, 1.0)
        p.ponto('travesseiro%d' % i, 0.26, y + 0.137, -0.42)
    if andares > 1:
        y = alturas[1]
        g = escada * (w / 2 + 0.036)
        p.cano([(g, y - 0.03, -0.72), (g, y + 0.33, -0.72), (g, y + 0.33, 0.3), (g, y - 0.03, 0.3)], 0.013, cor, 6, 0.06)
        for z in (-0.72, 0.3): p.bloco(min(g, g - escada * 0.08), y - 0.04, z - 0.02, max(g, g - escada * 0.08), y - 0.015, z + 0.02, tom(cor))
        x = escada * (w / 2 + 0.055)
        for z in (0.42, 0.78): p.cano([(x + escada * 0.13, 0.012, z), (x, y + 0.02, z), (x, y + 0.36, z), (x - escada * 0.05, y + 0.4, z), (x - escada * 0.09, y + 0.36, z)], 0.015, cor, 5)
        for i in range(4):
            t = 0.24 + i * 0.27
            q = x + escada * 0.13 * (1 - (t - 0.012) / (y + 0.008))
            p.barra((q, t, 0.42), (q, t, 0.78), 0.034, 0.016, tom(cor))


@peca
def cama_ferro(p, rng, cor='MetalLight', manta='ClothKhaki', arrumada=None, colchao=True): beliche.desenha(p, rng, 1, cor, manta, arrumada, colchao)


@peca
def cama_hospital(p, rng, cor='PlasterMint', manta='PlasterSky', reclina=28, grades='ll', prontuario=True, arrumada=True, colchao=True):
    w, y = 0.9, 0.56
    for z in (-0.78, 0.78):
        for s in (-1, 1): rodizio(p, s * 0.36, z, 0.13, rng.uniform(-50, 50), 0.05)
        p.barra((-0.42, 0.155, z), (0.42, 0.155, z), 0.06, 0.05, 'MetalPlateDark', 0.008)
        p.barra((0, 0.18, z), (0, y - 0.06, z * 0.55), 0.07, 0.05, 'MetalPlate')
    p.barra((0, 0.155, -0.75), (0, 0.155, 0.75), 0.08, 0.05, 'MetalPlateDark')
    for s in (-1, 1): p.bloco(s * 0.415 - 0.02, y - 0.07, -0.97, s * 0.415 + 0.02, y - 0.01, 0.97, 'MetalPlate', 0.006)
    for z in (-0.6, 0.0, 0.6): p.bloco(-0.395, y - 0.055, z - 0.03, 0.395, y - 0.012, z + 0.03, 'MetalPlateDark')
    for z, alto in ((-1.0, 0.5), (1.0, 0.36)):
        p.prisma([(-0.43, y - 0.1), (0.43, y - 0.1), (0.43, y + alto - 0.07), (0.34, y + alto), (-0.34, y + alto), (-0.43, y + alto - 0.07)], 'z', z - 0.022, z + 0.022, cor, encolhe=0.012)
        for s in (-1, 1): p.bloco(s * 0.415 - 0.016, y - 0.065, min(z * 0.985, z * 0.96), s * 0.415 + 0.016, y - 0.015, max(z * 0.985, z * 0.96), 'MetalPlateDark')
        for f in (-1, 1): p.prisma([(-0.16, y + alto - 0.12), (0.16, y + alto - 0.12), (0.16, y + alto - 0.07), (-0.16, y + alto - 0.07)], 'z', z + f * 0.02, z + f * 0.029, tom(cor))
    d0 = -0.18
    a = math.radians(reclina)
    comp = 0.74
    alvo_z, alvo_y = d0 - math.cos(a) * comp, y + math.sin(a) * comp
    p.bloco(-0.4, y - 0.012, d0, 0.4, y + 0.004, 0.95, 'MetalLight')
    p.barra((0, y - 0.004, d0 + 0.004), (0, alvo_y - 0.004, alvo_z), 0.79, 0.016, 'MetalLight')
    if reclina > 8: p.barra((0, y - 0.03, -0.55), (0, y - 0.01 + math.sin(a) * comp * 0.62, d0 - math.cos(a) * comp * 0.62), 0.05, 0.03, 'MetalDark')
    if colchao:
        g = 0.12
        n = Vector((0, math.cos(a), math.sin(a)))
        perfil = [(alvo_z, alvo_y + 0.004), (d0, y + 0.004), (0.94, y + 0.004), (0.955, y + 0.03), (0.955, y + g - 0.02), (0.93, y + g + 0.004), (d0 + g * math.tan(a / 2), y + g + 0.004), (alvo_z + n.z * g, alvo_y + n.y * g + 0.004)]
        p.aneis([[(x * f, yy, zz) for zz, yy in perfil] for x, f in ((-0.4, 1), (0.4, 1))], 'EyeWhite')
        topo = y + g + 0.004
        c = Vector((0, alvo_y + 0.004, alvo_z)) + n * (g + 0.066) + Vector((0, -math.sin(a), math.cos(a))) * 0.24
        p.almofada((rng.uniform(-0.03, 0.03), c.y, c.z), 0.58, 0.14, 0.36, 'EyeWhite', (0, reclina, 0))
        if manta: lencol(p, 0.8, 0.02 if arrumada else 0.3, 0.94, topo + 0.006, manta, rng, 'EyeWhite' if arrumada else None, 0.1, 0 if arrumada else 0.4, 0.012 if arrumada else 0.04)
    for s, estado in zip((-1, 1), grades):
        if estado == '-': continue
        base, alto = (y - 0.005, 0.32) if estado == 'l' else (y - 0.3, 0.28)
        x = s * 0.462
        p.cano([(x, base, -0.42), (x, base + alto, -0.36), (x, base + alto, 0.3), (x, base, 0.36)], 0.013, 'MetalLight', 5, 0.06)
        p.cano([(x, base + alto * 0.5, -0.385), (x, base + alto * 0.5, 0.325)], 0.009, 'MetalLight', 5)
        for z in (-0.2, 0.0, 0.18): p.cano([(x, base + 0.0, z), (x, base + alto, z)], 0.008, 'MetalLight', 4)
        p.bloco(min(x - s * 0.031, x + s * 0.016), base - 0.03, -0.45, max(x - s * 0.031, x + s * 0.016), base + 0.007, 0.39, 'MetalPlateDark')
        if estado == 'b':
            for z in (-0.3, 0.24): p.bloco(min(x - s * 0.045, x - s * 0.012), base + 0.2, z - 0.02, max(x - s * 0.045, x - s * 0.012), y - 0.02, z + 0.02, 'MetalPlateDark')
    if prontuario:
        with p.frame(0, y + 0.06, 1.027, 0, 90): prancheta(p, 0, 0, 0)
    p.solido(-0.46, 0, -1.02, 0.46, y + 0.13, 1.02)
    p.ponto('travesseiro', 0.2, y + 0.14, 0.0)


@peca
def maca(p, rng, tipo='rodas', cor='JumpOrange', reclina=0, manta=None):
    if tipo == 'campanha':
        for s in (-1, 1):
            p.cano([(s * 0.26, 0.14, -1.1), (s * 0.26, 0.14, 1.1)], 0.019, 'WoodLight', 6)
            for z in (-1, 1): p.cano([(s * 0.26, 0.14, z * 0.96), (s * 0.26, 0.14, z * 1.13)], 0.025, 'Rubber', 6)
            for z in (-0.6, 0.6): p.cano([(s * 0.26, 0.135, z - 0.09), (s * 0.27, 0.012, z - 0.05), (s * 0.27, 0.012, z + 0.05), (s * 0.26, 0.135, z + 0.09)], 0.011, 'MetalDark', 5)
        for z in (-0.6, 0.6): p.barra((-0.26, 0.112, z), (0.26, 0.112, z), 0.025, 0.018, 'MetalDark')
        linhas = [[(x, 0.168 - 0.045 * (1 - (x / 0.28) ** 2) if abs(x) < 0.27 else 0.13, z) for x in (-0.287, -0.26, -0.12, 0, 0.12, 0.26, 0.287)] for z in (-0.92, -0.45, 0, 0.45, 0.92)]
        p.folha(linhas, cor, 0.01)
        for z in (-0.4, 0.35): p.folha([[(x, h + 0.013, z + q) for x, h in ((-0.292, 0.12), (-0.262, 0.168), (-0.12, 0.142), (0, 0.123), (0.12, 0.142), (0.262, 0.168), (0.292, 0.12))] for q in (-0.025, 0.025)], 'ClothBlack', 0.008)
        p.solido(-0.29, 0, -1.1, 0.29, 0.15, 1.1)
        return
    y = 0.74
    for s in (-1, 1):
        for z in (-0.72, 0.72): rodizio(p, s * 0.25, z, 0.15, rng.uniform(-60, 60), 0.06)
        p.cano([(s * 0.25, 0.165, -0.86), (s * 0.25, 0.165, 0.86)], 0.017, 'MetalPlateDark', 6)
        p.cano([(s * 0.225, 0.165, -0.7), (s * 0.225, y - 0.035, 0.6)], 0.014, 'MetalPlate', 6)
        p.cano([(s * 0.195, 0.165, 0.7), (s * 0.195, y - 0.035, -0.6)], 0.014, 'MetalPlate', 6)
        p.cano([(s * 0.29, y - 0.03, -1.0), (s * 0.29, y - 0.03, 1.0)], 0.018, 'MetalLight', 6)
        p.cano([(s * 0.315, y - 0.03, -0.38), (s * 0.325, y + 0.18, -0.32), (s * 0.325, y + 0.18, 0.3), (s * 0.315, y - 0.03, 0.36)], 0.011, 'MetalLight', 6, 0.06)
        p.cano([(s * 0.32, y + 0.075, -0.35), (s * 0.32, y + 0.075, 0.33)], 0.008, 'MetalLight', 4)
    for z in (-0.86, 0.0, 0.86): p.cano([(-0.25, 0.165, z), (0.25, 0.165, z)], 0.013, 'MetalPlateDark', 6)
    for z in (-1.0, 1.0): p.cano([(-0.29, y - 0.03, z), (-0.24, y - 0.03, z * 1.07), (0.24, y - 0.03, z * 1.07), (0.29, y - 0.03, z)], 0.018, 'MetalLight', 6)
    p.cano([(-0.225, 0.452, -0.05), (0.225, 0.452, -0.05)], 0.012, 'MetalPlateDark', 6)
    a = math.radians(reclina)
    d0, comp, g = -0.25, 0.7, 0.085
    p.bloco(-0.27, y - 0.022, d0, 0.27, y, 0.97, 'MetalPlateDark')
    p.barra((0, y - 0.011, d0), (0, y - 0.011 + math.sin(a) * comp, d0 - math.cos(a) * comp), 0.55, 0.022, 'MetalPlateDark')
    p.bloco(-0.28, y, d0 + 0.008 + g * math.tan(a / 2), 0.28, y + g, 0.98, cor, 0.022)
    with p.frame(0, y, d0 - 0.004, 0, reclina): p.bloco(-0.28, 0, -comp, 0.28, g, -0.004 - g * math.tan(a / 2), cor, 0.022)
    if reclina: p.barra((0, y - 0.03, -0.6), (0, y - 0.02 + math.sin(a) * comp * 0.6, d0 - math.cos(a) * comp * 0.6), 0.04, 0.02, 'MetalLight')
    topo = y + g
    if manta: lencol(p, 0.56, -0.05, 0.96, topo + 0.004, manta, rng, None, 0.07, rng.uniform(-0.3, 0.3), 0.03)
    for z in ((-0.1, 0.55) if not manta else ()):
        p.folha([[(x, h, z + q) for x, h in ((-0.294, y - 0.02), (-0.294, topo - 0.014), (-0.262, topo + 0.012), (0.262, topo + 0.012), (0.294, topo - 0.014), (0.294, y - 0.02))] for q in (-0.024, 0.024)], 'ClothBlack', 0.007, False)
        p.bloco(0.03, topo + 0.01, z - 0.03, 0.09, topo + 0.024, z + 0.03, 'MetalLight', 0.004)
    p.almofada((0, y + math.sin(a) * 0.52 + math.cos(a) * (g + 0.045), d0 - math.cos(a) * 0.52 + math.sin(a) * (g + 0.045)), 0.44, 0.1, 0.27, 'EyeWhite', (0, reclina, 0))
    p.solido(-0.32, 0, -1.05, 0.32, topo, 1.05)
    p.ponto('leito', 0, topo + 0.002, 0.2)


@peca
def cadeira(p, rng, cor='ClothOlive', tipo='concha', caida=False, tubo='MetalDark'):
    y = 0.45
    for s in (-1, 1):
        p.cano([(s * 0.2, 0.008, 0.22), (s * 0.185, y - 0.02, 0.17), (s * 0.185, y - 0.02, -0.17), (s * 0.18, 0.84, -0.245)], 0.0135, tubo, 5, 0.03)
        p.cano([(s * 0.185, y - 0.03, -0.1), (s * 0.2, 0.008, -0.25)], 0.0135, tubo, 5)
        for z in (0.222, -0.252): p.torno([(0.02, 0), (0.018, 0.03)], 'Rubber', 5, (s * 0.2, 0, z))
        p.cano([(s * 0.194, 0.2, 0.198), (s * 0.194, 0.2, -0.186)], 0.009, tubo, 4)
    p.cano([(-0.185, y - 0.03, 0.12), (0.185, y - 0.03, 0.12)], 0.01, tubo, 5)
    if tipo == 'concha':
        perfil = [(0.235, y - 0.022), (0.2, y + 0.006), (0.0, y - 0.004), (-0.16, y + 0.006)]
        p.folha([[(x, h + abs(x) ** 2 * 0.35, z) for x in (-0.215, 0, 0.215)] for z, h in perfil], cor, 0.016)
        p.folha([[(x * f, h, z + abs(x) ** 2 * 0.8) for x in (-0.205, -0.1, 0.1, 0.205)] for z, h, f in ((-0.208, 0.6, 0.97), (-0.242, 0.78, 1), (-0.254, 0.875, 0.88))], cor, 0.016)
        for s in (-1, 1): p.torno([(0.013, 0), (0.009, 0.007)], 'MetalLight', 6, (s * 0.165, 0.76, -0.22), 'z')
    else:
        p.bloco(-0.21, y - 0.012, -0.19, 0.21, y + 0.035, 0.23, cor, 0.014)
        for h in (0.62, 0.77): p.barra((-0.2, h, -0.19 - (h - 0.6) * 0.16), (0.2, h, -0.19 - (h - 0.6) * 0.16), 0.022, 0.1, cor, 0.008)
    p.solido(-0.21, 0, -0.22, 0.21, y, 0.22)
    if not caida: p.solido(-0.2, y, -0.25, 0.2, 0.86, -0.17)
    else: p.tomba(0, 0, 90 if rng.random() < 0.5 else -90)


@peca
def cadeira_giratoria(p, rng, cor='ClothNavy', bracos=True, caida=False, giro=None):
    for i in range(5):
        a = math.tau * i / 5
        dx, dz = math.sin(a), math.cos(a)
        p.barra((dx * 0.02, 0.1, dz * 0.02), (dx * 0.27, 0.078, dz * 0.27), 0.046, 0.03, 'ClothBlack')
        with p.frame(dx * 0.265, 0, dz * 0.265, math.degrees(a) + 40 * ((i * 3) % 5 - 2)):
            for s in (-1, 1): p.torno([(0.03, s * 0.018 - 0.01), (0.03, s * 0.018 + 0.01)], 'Rubber', 7, (0, 0.03, 0), 'x')
            p.bloco(-0.012, 0.03, -0.016, 0.012, 0.075, 0.016, 'MetalDark')
    p.torno([(0.042, 0.07), (0.04, 0.13), (0.026, 0.14), (0.026, 0.28), (0.018, 0.285), (0.018, 0.4)], 'MetalDark', 8)
    with p.frame(0, 0, 0, rng.uniform(-25, 25) if giro is None else giro):
        p.bloco(-0.11, 0.395, -0.12, 0.11, 0.42, 0.12, 'ClothBlack')
        p.caixa((0, 0.455, 0.01), (0.47, 0.075, 0.46), cor, 0.028)
        p.cano([(0, 0.41, -0.08), (0, 0.405, -0.25), (0, 0.55, -0.285), (0, 0.72, -0.27)], 0.017, 'ClothBlack', 5)
        linhas = [[(x * f, h, z + abs(x) ** 2 * 0.9) for x in (-0.21, -0.1, 0.1, 0.21)] for z, h, f in ((-0.262, 0.56, 0.9), (-0.258, 0.68, 1), (-0.262, 0.82, 1), (-0.276, 0.95, 0.86))]
        p.folha(linhas, cor, 0.05)
        if bracos:
            for s in (-1, 1):
                p.cano([(s * 0.1, 0.41, -0.02), (s * 0.27, 0.41, -0.02), (s * 0.27, 0.64, -0.02)], 0.014, 'ClothBlack', 5)
                p.caixa((s * 0.27, 0.65, 0.01), (0.055, 0.03, 0.26), 'ClothBlack', 0.01)
        p.solido(-0.23, 0, -0.24, 0.23, 0.48, 0.24)
        if not caida: p.solido(-0.2, 0.48, -0.29, 0.2, 0.95, -0.2)
    if caida: p.tomba(0, 0, 90)


def gaveta(p, x0, x1, y0, y1, z, cor, aberta=0.0, chave=False):
    p.bloco(x0, y0, z - 0.004, x1, y1, z + 0.016 + aberta, cor, 0.004) if aberta < 0.01 else None
    if aberta >= 0.01:
        p.bloco(x0, y0, z + aberta, x1, y1, z + aberta + 0.018, cor, 0.004)
        for x in (x0 + 0.012, x1 - 0.024): p.bloco(x, y0 + 0.012, z - 0.01, x + 0.012, y1 - 0.04, z + aberta + 0.002, tom(cor))
        p.bloco(x0 + 0.024, y0 + 0.012, z - 0.01, x1 - 0.024, y0 + 0.022, z + aberta + 0.002, tom(cor))
    f, m = z + 0.016 + aberta + (0.002 if aberta >= 0.01 else 0), (x0 + x1) / 2
    p.bloco(m - 0.06, (y0 + y1) / 2 + 0.018, f - 0.002, m + 0.06, (y0 + y1) / 2 + 0.03, f + 0.022, 'MetalLight', 0.004)
    p.bloco(m - 0.035, (y0 + y1) / 2 - 0.045, f - 0.002, m + 0.035, (y0 + y1) / 2 - 0.015, f + 0.007, 'Paper')
    if chave: p.torno([(0.009, 0), (0.007, 0.01)], 'Brass', 6, (x1 - 0.03, y1 - 0.025, f - 0.002), 'z')


@peca
def mesa_escritorio(p, rng, w=1.5, d=0.75, cor='SteelGrayLight', tampo='WoodLight', itens=('papel', 'telefone', 'caneca', 'pasta'), lado=1, aberta=None, loot=False):
    h = 0.75
    p.caixa((0, h - 0.018, 0), (w, 0.036, d), tampo, 0.01)
    p.bloco(-w / 2 + 0.03, h - 0.075, -d / 2 + 0.05, w / 2 - 0.03, h - 0.036, d / 2 - 0.05, cor)
    x0, x1 = sorted((lado * (w / 2 - 0.04), lado * (w / 2 - 0.46)))
    p.bloco(x0, 0.06, -d / 2 + 0.05, x1, h - 0.075, d / 2 - 0.05, cor, 0.006)
    p.bloco(x0 + 0.02, 0, -d / 2 + 0.07, x1 - 0.02, 0.06, d / 2 - 0.08, 'MetalDark')
    abre = rng.randrange(5) if aberta is None else aberta
    for i, (y0, y1) in enumerate(((0.5, 0.66), (0.32, 0.485), (0.08, 0.305))): gaveta(p, x0 + 0.015, x1 - 0.015, y0, y1, d / 2 - 0.05, tom(cor), rng.uniform(0.12, 0.24) if i == abre else 0, i == 0)
    x = -lado * (w / 2 - 0.06)
    p.bloco(x - 0.018, 0.05, -d / 2 + 0.07, x + 0.018, h - 0.075, d / 2 - 0.08, cor, 0.005)
    p.bloco(x - 0.026, 0, -d / 2 + 0.05, x + 0.026, 0.05, d / 2 - 0.06, 'MetalDark', 0.008)
    a, b = sorted((x + lado * 0.018, lado * (w / 2 - 0.46)))
    p.bloco(a, 0.28, -d / 2 + 0.09, b, h - 0.075, -d / 2 + 0.105, cor)
    livre = [(-w * 0.36, -0.14), (-w * 0.13, -0.2), (w * 0.13, -0.2), (w * 0.36, -0.14), (-w * 0.33, 0.17), (w * 0.33, 0.17)]
    livre = [q for q in livre if not (loot and abs(q[0]) < w * 0.2)]
    if 'computador' in itens or 'livre' in itens: livre = [q for q in livre if abs(q[0]) > w * 0.3]
    rng.shuffle(livre)
    for item in itens:
        if item in ('computador', 'livre') or not livre: continue
        x, z = livre.pop()
        giro = rng.uniform(-18, 18)
        if item == 'papel': papel(p, x, h, z, giro, rng.randrange(1, 9))
        elif item == 'telefone': telefone(p, x, h, z, giro, rng.choice(('ClothBlack', 'HullRed', 'KhakiLight')))
        elif item == 'caneca': caneca(p, x, h, z, giro * 4, rng.choice(('ClothWhite', 'LabTeal', 'HullRed')))
        elif item == 'pasta': pasta(p, x, h, z, giro, 'ClothKhaki', rng.randrange(1, 5))
        elif item == 'luminaria': luminaria(p, x, h, z, giro)
        elif item == 'luminaria_acesa': luminaria(p, x, h, z, giro, acesa=True)
        elif item == 'prancheta': prancheta(p, x, h, z, giro)
        elif item == 'livro':
            for q in range(3): livro(p, x + 0.006 * q, h + q * 0.036, z, giro + q * 9, ('ClothRed', 'ClothNavy', 'PaintGreen')[q])
    p.solido(-w / 2, h - 0.08, -d / 2, w / 2, h, d / 2)
    p.solido(x0, 0, -d / 2 + 0.05, x1, h - 0.08, d / 2 - 0.05)
    p.ponto('tampo', 0, h + 0.002, 0.08)
    p.ponto('computador', 0, h, -0.1)
    if loot: p.marcas.append(('mesa', Vector((0, h + 0.001, 0.05)), 0, (0.5, 0, 0.5), ''))


def erlenmeyer(p, x, y, z, liquido='LabTeal', s=1.0):
    p.torno([(0.05 * s, y), (0.052 * s, y + 0.012 * s), (0.036 * s, y + 0.055 * s)], liquido, 10, (x, 0, z))
    p.torno([(0.036 * s, y + 0.055 * s), (0.016 * s, y + 0.105 * s), (0.016 * s, y + 0.15 * s), (0.02 * s, y + 0.156 * s)], 'Glass', 10, (x, 0, z), em='v')


def becker(p, x, y, z, liquido='ClothOrange', s=1.0):
    p.torno([(0.04 * s, y), (0.04 * s, y + 0.05 * s)], liquido, 10, (x, 0, z))
    p.torno([(0.041 * s, y + 0.05 * s), (0.041 * s, y + 0.11 * s), (0.045 * s, y + 0.115 * s)], 'Glass', 10, (x, 0, z), em='v')


def tubos(p, x, y, z, giro=0):
    with p.frame(x, y, z, giro):
        p.bloco(-0.12, 0, -0.03, 0.12, 0.012, 0.03, 'WoodLight')
        p.bloco(-0.12, 0.06, -0.03, 0.12, 0.07, 0.03, 'WoodLight')
        for s in (-1, 1): p.bloco(s * 0.114 - 0.006, 0.012, -0.03, s * 0.114 + 0.006, 0.06, 0.03, 'WoodLight')
        for i in range(5): p.torno([(0.012, 0.014), (0.012, 0.075), (0.012, 0.11)], ('LabTeal', 'Blood', 'ToxicLight', 'ClothYellow', 'Glass')[i], 6, (-0.085 + i * 0.042, 0, 0))


def microscopio(p, x, y, z, giro=0):
    with p.frame(x, y, z, giro):
        p.prisma([(-0.07, -0.09), (0.07, -0.09), (0.07, 0.03), (0.045, 0.1), (-0.045, 0.1), (-0.07, 0.03)], 'y', 0, 0.03, 'ClothBlack', encolhe=0.007)
        p.cano([(0, 0.02, -0.06), (0, 0.14, -0.085), (0, 0.24, -0.06), (0, 0.29, -0.01)], [0.024, 0.02, 0.02, 0.024], 'LabWhite', 6)
        p.bloco(-0.055, 0.12, -0.06, 0.055, 0.132, 0.055, 'ClothBlack')
        with p.frame(0, 0.245, 0.0, 0, -14):
            p.torno([(0.012, -0.095), (0.016, -0.06), (0.024, -0.05), (0.024, 0.06), (0.017, 0.065), (0.017, 0.12), (0.021, 0.125), (0.021, 0.145)], 'LabWhite', 8)
        for s in (-1, 1): p.torno([(0.018, s * 0.03 - 0.012), (0.018, s * 0.03 + 0.012)], 'MetalLight', 8, (0, 0.11, -0.082), 'x')


@peca
def mesa_lab(p, rng, w=1.8, d=0.75, cor='LabWhite', portas='LabTeal', pia=True, estante=False, vidros=True, microscopios=1, loot=False):
    h, t = 0.9, 0.045
    p.bloco(-w / 2 + 0.03, 0.1, -d / 2 + 0.03, w / 2 - 0.03, h - t, d / 2 - 0.06, cor, 0.006)
    p.bloco(-w / 2 + 0.05, 0, -d / 2 + 0.05, w / 2 - 0.05, 0.1, d / 2 - 0.12, 'MetalDark')
    p.caixa((0, h - t / 2, 0), (w, t, d), 'ClothBlack', 0.01)
    n = max(2, round(w / 0.6))
    f, passo = d / 2 - 0.06, (w - 0.1) / n
    vaga = rng.randrange(n)
    for i in range(n):
        x0, x1 = -w / 2 + 0.05 + i * passo + 0.01, -w / 2 + 0.05 + (i + 1) * passo - 0.01
        if i % 2 == 0:
            for y0, y1 in ((0.67, 0.83), (0.42, 0.65), (0.13, 0.4)): gaveta(p, x0, x1, y0, y1, f, portas)
        else:
            p.bloco(x0, 0.13, f - 0.002, x1, 0.83, f + 0.018, portas, 0.005)
            p.bloco(x0 + 0.05, 0.19, f + 0.016, x1 - 0.05, 0.77, f + 0.0235, tom(portas))
            p.cano([(x1 - 0.026, 0.42, f + 0.012), (x1 - 0.026, 0.42, f + 0.045), (x1 - 0.026, 0.58, f + 0.045), (x1 - 0.026, 0.58, f + 0.012)], 0.007, 'MetalLight', 5)
    ocupado = []
    if pia:
        x = w / 2 - 0.36
        for a, b, c, e in ((-0.2, -0.17, -0.17, 0.17), (0.17, 0.2, -0.17, 0.17), (-0.2, 0.2, -0.2, -0.17), (-0.2, 0.2, 0.17, 0.2)): p.bloco(x + a, h - 0.004, c + 0.02, x + b, h + 0.014, e + 0.02, 'MetalLight')
        p.bloco(x - 0.17, h - 0.004, -0.15, x + 0.17, h + 0.0065, 0.19, 'MetalPlateDark')
        p.disco_chao((x, h + 0.013, 0.02), 0.028, 'Black', 8)
        p.torno([(0.026, h), (0.026, h + 0.02), (0.014, h + 0.03)], 'MetalLight', 8, (x, 0, -0.24))
        p.cano([(x, h + 0.02, -0.24), (x, h + 0.33, -0.24), (x, h + 0.36, -0.15), (x, h + 0.33, -0.06), (x, h + 0.26, -0.05)], 0.012, 'MetalLight', 6)
        for s in (-1, 1):
            p.torno([(0.012, h), (0.012, h + 0.045)], 'MetalLight', 6, (x + s * 0.08, 0, -0.24))
            p.barra((x + s * 0.06, h + 0.05, -0.24), (x + s * 0.13, h + 0.05, -0.22), 0.016, 0.012, 'ClothBlue' if s < 0 else 'HullRed')
        ocupado.append(x)
    livres = [x for x in (-w / 2 + 0.22 + i * 0.36 for i in range(int((w - 0.3) / 0.36) + 1)) if all(abs(x - q) > 0.42 for q in ocupado) and not (loot and abs(x + 0.2) < 0.3)]
    rng.shuffle(livres)
    for _ in range(microscopios):
        if livres: microscopio(p, livres.pop(), h, 0.05, 180 + rng.uniform(-30, 30))
    if vidros:
        for x in livres:
            tipo = rng.randrange(4)
            z = rng.uniform(-0.12, 0.1)
            if tipo == 0: tubos(p, x, h, z, rng.uniform(-15, 15))
            elif tipo == 1:
                erlenmeyer(p, x - 0.07, h, z, rng.choice(('LabTeal', 'ToxicLight', 'ClothYellow')), 1.1)
                becker(p, x + 0.06, h, z + 0.05, rng.choice(('ClothOrange', 'Stained', 'Blood')))
            elif tipo == 2: papel(p, x, h, z, rng.uniform(-20, 20), 3)
            else: erlenmeyer(p, x, h, z, rng.choice(('Stained', 'ToxicLight')), 1.4)
    if estante:
        for s in (-1, 1): p.bloco(s * (w / 2 - 0.05) - 0.014, h, -d / 2 + 0.03, s * (w / 2 - 0.05) + 0.014, h + 0.78, -d / 2 + 0.07, 'MetalLight')
        for y in (h + 0.4, h + 0.74):
            p.bloco(-w / 2 + 0.03, y, -d / 2 + 0.02, w / 2 - 0.03, y + 0.022, -d / 2 + 0.24, cor, 0.004)
            p.cano([(-w / 2 + 0.05, y + 0.06, -d / 2 + 0.23), (w / 2 - 0.05, y + 0.06, -d / 2 + 0.23)], 0.005, 'MetalLight', 4)
            for s in (-1, 0, 1): p.cano([(s * (w / 2 - 0.05), y + 0.02, -d / 2 + 0.23), (s * (w / 2 - 0.05), y + 0.06, -d / 2 + 0.23)], 0.005, 'MetalLight', 4)
            x = -w / 2 + 0.12
            while x < w / 2 - 0.1:
                if rng.random() < 0.7:
                    r, a = rng.uniform(0.028, 0.045), rng.uniform(0.1, 0.18)
                    cor2 = rng.choice(('BrassDark', 'LabTeal', 'EyeWhite', 'ToxicDark', 'BrassDark', 'Stained'))
                    p.torno([(r, y + 0.022), (r, y + 0.022 + a * 0.7), (r * 0.45, y + 0.022 + a * 0.9)], cor2, 6, (x, 0, -d / 2 + 0.12), tampas=(False, True))
                    p.bloco(x - r * 0.75, y + 0.022 + a * 0.18, -d / 2 + 0.12 + r * 0.7, x + r * 0.75, y + 0.022 + a * 0.55, -d / 2 + 0.12 + r * 0.9 + 0.003, 'Paper')
                    p.torno([(r * 0.55, y + 0.02 + a * 0.9), (r * 0.55, y + 0.045 + a * 0.9)], 'ClothBlack', 5, (x, 0, -d / 2 + 0.12), tampas=(False, True))
                x += rng.uniform(0.1, 0.17)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.ponto('tampo', -0.2, h + 0.002, 0.2)
    if loot: p.marcas.append(('mesa', Vector((-0.2, h + 0.001, 0.05)), 0, (0.5, 0, 0.5), ''))


@peca
def computador_antigo(p, rng, ligado=False, cor='KhakiLight', tela='ToxicGlow', gabinete=True, teclado=True, quebrado=False):
    y = 0.0
    escura = tom(cor)
    if gabinete:
        p.caixa((0, 0.065, -0.02), (0.44, 0.1, 0.4), cor, 0.01)
        for s in (-1, 1): p.bloco(s * 0.16 - 0.03, 0, -0.18, s * 0.16 + 0.03, 0.016, 0.14, 'ClothBlack')
        f = 0.18
        for i in range(2):
            p.bloco(0.02 + i * 0.1, 0.055, f - 0.002, 0.11 + i * 0.1, 0.098, f + 0.0075, escura)
            p.bloco(0.03 + i * 0.1, 0.072, f + 0.006, 0.1 + i * 0.1, 0.079, f + 0.0135, 'Black')
        for i in range(5): p.bloco(-0.2 + i * 0.026, 0.04, f - 0.002, -0.186 + i * 0.026, 0.098, f + 0.007, 'ClothBlack')
        p.bloco(-0.048, 0.08, f - 0.002, -0.032, 0.09, f + 0.007, 'ToxicGlow' if ligado else 'PaintGreen', em='g' if ligado else 'k')
        y = 0.115
    p.torno([(0.11, y), (0.1, y + 0.018), (0.05, y + 0.024), (0.05, y + 0.045)], escura, 10, (0, 0, -0.03))
    with p.frame(0, y + 0.045, 0, 0, -4):
        frente = [(-0.2, 0.0), (0.2, 0.0), (0.2, 0.33), (-0.2, 0.33)]
        chanfra = lambda e, c: [(-e[0] + c, e[1]), (e[2] - c, e[1]), (e[2], e[1] + c), (e[2], e[3] - c), (e[2] - c, e[3]), (-e[0] + c, e[3]), (-e[0], e[3] - c), (-e[0], e[1] + c)]
        linhas = [[(u, v, z) for u, v in chanfra(e, c)] for e, c, z in (((0.115, 0.045, 0.115, 0.235), 0.02, -0.235), ((0.135, 0.03, 0.135, 0.265), 0.022, -0.16), ((0.19, 0.0, 0.19, 0.33), 0.018, -0.04), ((0.2, 0.0, 0.2, 0.34), 0.014, 0.0), ((0.2, 0.0, 0.2, 0.34), 0.014, 0.135), ((0.19, 0.01, 0.19, 0.33), 0.012, 0.15), ((0.158, 0.062, 0.158, 0.306), 0.022, 0.152), ((0.15, 0.07, 0.15, 0.298), 0.022, 0.13))]
        p.aneis(linhas, lambda i, s: escura if i in (0, 6) else cor)
        ligada = ligado and not quebrado
        em = 'g' if ligada else 'k'
        grade = [[(-0.148 + 0.296 * i / 4, 0.072 + 0.224 * j / 3, 0.1315 + 0.015 * (1 - ((i - 2) / 2) ** 2 * 0.6) * (1 - ((j - 1.5) / 1.5) ** 2 * 0.6)) for j in range(4)] for i in range(5)]
        p.folha(grade, 'TrinitDark' if not quebrado else 'Black', 0.004)
        if ligada:
            for i in range(6): p.bloco(0.12 - (0.09, 0.2, 0.15, 0.22, 0.06, 0.17)[i], 0.264 - i * 0.03, 0.138, 0.12, 0.272 - i * 0.03, 0.1535, tela, em='g')
            p.luz(0, 0.18, 0.45, tela, 2.2, 0.5, 0.25, 3.0)
        elif quebrado:
            for a, b in (((-0.02, 0.2), (0.1, 0.27)), ((-0.02, 0.2), (-0.11, 0.26)), ((-0.02, 0.2), (0.03, 0.09)), ((-0.02, 0.2), (-0.09, 0.12))): p.barra((a[0], a[1], 0.1465), (b[0], b[1], 0.14), 0.005, 0.006, 'Glass')
        else: p.face([(0.05, 0.19, 0.153), (0.09, 0.19, 0.153), (0.12, 0.28, 0.146), (0.08, 0.28, 0.146)], 'TrinitMid')
        for i in range(3): p.torno([(0.011, 0), (0.009, 0.012)], 'ClothBlack', 6, (-0.15 + i * 0.03, 0.035, 0.1495), 'z')
        for i in range(4): p.bloco(-0.08, 0.3315, -0.02 + i * 0.03, 0.08, 0.3465, -0.008 + i * 0.03, 'ClothBlack')
    if teclado:
        with p.frame(0.0, 0, 0.3, rng.uniform(-6, 6), 0):
            p.prisma([(-0.08, 0), (0.08, 0), (0.08, 0.014), (-0.08, 0.034)], 'x', -0.22, 0.22, cor, encolhe=0.004)
            with p.frame(0, 0.024, 0, 0, 7.1):
                for j in range(4):
                    for a, b in ((-0.205, 0.115), (0.13, 0.205)):
                        n = 9 if a < 0 else 3
                        if j == 3 and a < 0:
                            p.bloco(-0.1, -0.002, 0.036, 0.06, 0.0095, 0.058, escura)
                            continue
                        for i in range(n): p.bloco(a + i * (b - a) / n + 0.002, -0.002, -0.062 + j * 0.033, a + (i + 1) * (b - a) / n - 0.004, 0.0095, -0.062 + j * 0.033 + 0.026, escura if (i + j) % 7 else 'LabTeal') if n == 3 else None
                        if n == 9:
                            p.bloco(a, -0.002, -0.062 + j * 0.033, b, 0.0095, -0.062 + j * 0.033 + 0.026, escura)
                            for i in range(1, n):
                                q, r = a + i * (b - a) / n, -0.062 + j * 0.033
                                p.face([(q - 0.0025, 0.0125, r), (q - 0.0025, 0.0125, r + 0.026), (q + 0.0025, 0.0125, r + 0.026), (q + 0.0025, 0.0125, r)], cor)
    p.solido(-0.22, 0, -0.24, 0.22, 0.46, 0.18)
