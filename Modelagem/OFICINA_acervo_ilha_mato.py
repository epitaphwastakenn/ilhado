from OFICINA_acervo_cidade_kit import *

chamas.update({'lareira_suspensa': (0, 0.62, 0), 'fogueira_panela': (0, 0.06, 0)})


def tora(p, a, c, r, casca='BarkLight', miolo='LogEnd', lados=7, em='k', r1=None):
    a, c = Vector(a), Vector(c)
    p.camada(em).tube(a, c, r, r1 or r, lados, casca, (False, False), False)
    d = (c - a).normalized()
    for q, s, raio_ in ((a, -1, r), (c, 1, r1 or r)): p.camada(em).tube(q - d * s * 0.004, q + d * s * 0.012, raio_ * 0.99, raio_ * 0.9, lados, miolo, (True, True), False)


def peixe(p, x, y, z, comp=0.34, cor='MetalLight', barriga='EyeWhite', yaw=0):
    with p.frame(x, y, z, yaw):
        w = comp * 0.12
        linhas = [[(math.cos(math.tau * q / 5) * w * e * 0.55, -comp * t, math.sin(math.tau * q / 5) * w * 1.5 * e) for q in range(5)] for t, e in ((0, 0.25), (0.22, 1.0), (0.55, 0.85), (0.84, 0.22))]
        p.d.rings(linhas, lambda i, q: barriga if q in (1, 2) else cor, (True, False))
        p.d.face([(0, -comp * 0.82, 0), (0, -comp, -w * 1.6), (0, -comp * 0.93, 0), (0, -comp, w * 1.6)], cor, both=True)


def pneu(p, x, y, z, r=0.36, w=0.24, eixo='y', cor='Rubber'):
    p.torno([(r * 0.56, 0.0), (r * 0.94, 0.0), (r, w * 0.2), (r, w * 0.8), (r * 0.94, w), (r * 0.56, w), (r * 0.52, w * 0.5), (r * 0.56, 0.0)], cor, 12, (x, y, z), eixo, (False, False))


@cid('mato_couro', 1.63, 0.60, 1.90, 'couro esticado secando em armação de paus', fora=True, variantes=2)
def matoCouro(p, rng, i):
    for s in (-1, 1):
        tora(p, (s * 0.68, 0, 0.1), (s * 0.62, 1.86, -0.1), 0.045, 'BarkDark')
        tora(p, (s * 0.64, 0, -0.42), (s * 0.63, 1.4, -0.06), 0.035, 'BarkDark')
    for y in (0.24, 1.66): tora(p, (-0.8, y, 0.09 - y * 0.1), (0.8, y, 0.09 - y * 0.1), 0.04, 'BarkLight')
    forma = [(0.0, 1.55), (0.16, 1.42), (0.46, 1.5), (0.38, 1.16), (0.32, 0.86), (0.44, 0.44), (0.18, 0.56), (0.0, 0.36)]
    volta = forma + [(-x, y) for x, y in forma[-2:0:-1]]
    p.k.face([(x, y, 0.11 - y * 0.1) for x, y in volta][::-1], ('ClothBrown', 'Leather')[i])
    p.k.face([(x, y, 0.095 - y * 0.1) for x, y in volta], 'CharLeatherDark')
    for x, y in volta[2::3] + [volta[0]]: p.d.path([(x, y, 0.1 - y * 0.1), (x * 1.42, y + (0.13 if y > 1 else -0.12), 0.1 - y * 0.1)], 0.008, 3, 'Rope', (False, False), False)
    if i:
        for x, y in ((0.12, 1.1), (-0.14, 0.95), (0.05, 0.75), (-0.2, 1.25), (0.22, 0.9)): p.d.box((x, y, 0.113 - y * 0.1), (0.07, 0.06, 0.004), 'CharLeatherDark', (0, 0, 40))


@cid('mato_trofeu', 0.84, 0.59, 0.93, 'cabeça de caça na parede: javali, veado ou peixe grande; base a 1,5 m', onde='parede', solido=None, variantes=3)
def matoTrofeu(p, rng, i):
    p.prisma([(-0.24, 0.12), (0.0, 0.0), (0.24, 0.12), (0.26, 0.5), (0.0, 0.6), (-0.26, 0.5)], 'z', 0, 0.045, 'WoodDark')
    if i == 2:
        linhas = [[(-0.42 + 0.84 * t, 0.31 + math.sin(a) * h, 0.1 + math.cos(a) * h * 0.4) for a in [math.tau * q / 7 for q in range(7)]] for t, h in ((0, 0.05), (0.14, 0.13), (0.4, 0.19), (0.7, 0.12), (0.86, 0.04))]
        p.aneis(linhas, lambda a, q: 'AirlinerTeal' if q in (1, 2, 3) else 'EyeWhite')
        p.k.face([(0.3, 0.31, 0.1), (0.42, 0.5, 0.1), (0.38, 0.31, 0.1), (0.42, 0.12, 0.1)], 'LabTeal', both=True)
        p.k.face([(-0.12, 0.47, 0.1), (0.0, 0.62, 0.1), (0.16, 0.44, 0.1)], 'LabTeal', both=True)
        p.k.blob((-0.33, 0.35, 0.16), 0.022, 'EyeBlack', 0)
        return
    pelo, claro_ = (('CharFurDark', 'ClothBrown'), ('Leather', 'ClothKhaki'))[i]
    linhas = [[(math.cos(math.tau * q / 8) * w, y + math.sin(math.tau * q / 8) * h, z) for q in range(8)] for z, y, w, h in ((0.04, 0.3, 0.17, 0.21), (0.2, 0.36, 0.17, 0.19), (0.34, 0.36, 0.14, 0.14), (0.47, 0.31, 0.08, 0.08), (0.57, 0.29, 0.075, 0.07))]
    p.aneis(linhas, lambda a, q: claro_ if q in (5, 6) else pelo)
    p.k.box((0, 0.3, 0.575), (0.1, 0.07, 0.02), 'CharLeatherDark')
    for s in (-1, 1):
        p.k.blob((s * 0.12, 0.42, 0.34), 0.024, 'EyeBlack', 0)
        p.k.face([(s * 0.12, 0.48, 0.22), (s * 0.28, 0.6, 0.18), (s * 0.2, 0.42, 0.22)], pelo, both=True)
        if i: p.cano([(s * 0.08, 0.5, 0.24), (s * 0.2, 0.68, 0.18), (s * 0.34, 0.76, 0.2), (s * 0.4, 0.92, 0.24)], [0.022, 0.02, 0.016, 0.006], 'Bone', 5)
        if i: p.cano([(s * 0.2, 0.68, 0.18), (s * 0.18, 0.82, 0.26)], [0.016, 0.005], 'Bone', 4)
        else: p.cano([(s * 0.06, 0.24, 0.5), (s * 0.12, 0.27, 0.55), (s * 0.12, 0.35, 0.56)], [0.018, 0.014, 0.004], 'Bone', 5)


@cid('mato_cavalete', 0.80, 0.76, 1.81, 'cavalete de pintor com quadro; pintor em +z', frente=0.6, variantes=4)
def matoCavalete(p, rng, i):
    for a, c in (((-0.36, 0, 0.28), (-0.06, 1.8, -0.06)), ((0.36, 0, 0.28), (0.06, 1.8, -0.06)), ((0, 0, -0.44), (0, 1.7, -0.08))): p.barra(a, c, 0.045, 0.03, 'WoodLight')
    p.bloco(-0.4, 0.68, 0.13, 0.4, 0.73, 0.27, 'WoodLight')
    with p.frame(0, 0.73, 0.17, 0, -8):
        p.bloco(-0.36, 0, 0, 0.36, 0.92, 0.03, 'Canvas')
        z = 0.038
        faixa = lambda pts, cor, e=0: p.k.face([(x, y, z + e * 0.008) for x, y in pts], cor)
        faixa([(-0.35, 0.01), (0.35, 0.01), (0.35, 0.91), (-0.35, 0.91)], ('PlasterSky', 'BlossomYellow', 'ClothNavy', 'PlasterPeach')[i])
        if i == 0:
            faixa([(-0.35, 0.01), (0.35, 0.01), (0.35, 0.4), (-0.35, 0.34)], 'AirlinerTeal', 1)
            faixa([(-0.35, 0.01), (0.2, 0.01), (-0.35, 0.22)], 'Sand', 2)
            faixa([(0.02, 0.38), (0.26, 0.38), (0.12, 0.72)], 'EyeWhite', 2)
        elif i == 1:
            for x, y, r, cor in ((-0.1, 0.55, 0.2, 'ClothRed'), (0.14, 0.34, 0.16, 'ClothNavy'), (0.12, 0.72, 0.1, 'EyeWhite')): faixa([(x + math.cos(a) * r, y + math.sin(a) * r) for a in [math.tau * q / 12 for q in range(12)]], cor, 1 + (r < 0.15))
        elif i == 2:
            faixa([(-0.35, 0.01), (0.35, 0.01), (0.35, 0.2), (0.05, 0.5), (-0.35, 0.16)], 'JungleGrassDark', 1)
            faixa([(0.08 + math.cos(a) * 0.1, 0.7 + math.sin(a) * 0.1) for a in [math.tau * q / 10 for q in range(10)]], 'BlossomYellow', 1)
        else:
            faixa([(-0.16, 0.01), (0.2, 0.01), (0.16, 0.4), (-0.1, 0.4)], 'ClothRed', 1)
            faixa([(0.02 + math.cos(a) * 0.13, 0.54 + math.sin(a) * 0.17) for a in [math.tau * q / 10 for q in range(10)]], 'SkinDark', 2)
            faixa([(-0.13, 0.6), (0.17, 0.6), (0.14, 0.78), (-0.1, 0.78)], 'CharFurDark', 3)
    for q, cor in enumerate(('ClothRed', 'BlossomYellow', 'ClothBlue', 'PaintGreen')): p.d.tube((-0.27 + q * 0.14, 0.73, 0.235), (-0.27 + q * 0.14, 0.8, 0.235), 0.022, None, 6, cor)


@cid('mato_telas', 1.39, 0.51, 1.20, 'telas encostadas, latas de tinta e pincéis; costas em -z', variantes=2)
def matoTelas(p, rng, i):
    cores = (('PlasterSky', 'ClothOrange', 'PaintGreen', 'EyeWhite'), ('PlasterPink', 'ClothNavy', 'BlossomYellow', 'TimberRed'))[i]
    for q, (x, w, h) in enumerate(((-0.32, 0.8, 1.2), (0.3, 0.72, 0.95), (-0.12, 0.66, 0.72))):
        z = -0.24 + q * 0.1
        with p.frame(x, 0, z + 0.1, 0, -7):
            p.bloco(-w / 2, 0, 0, w / 2, h, 0.028, 'Canvas')
            p.k.face([(-w / 2 + 0.03, 0.03, 0.037), (w / 2 - 0.03, 0.03, 0.037), (w / 2 - 0.03, h - 0.03, 0.037), (-w / 2 + 0.03, h - 0.03, 0.037)], cores[q])
            p.k.face([(-w / 2 + 0.03, 0.03, 0.046), (w / 2 - 0.03, 0.03, 0.046), (w * 0.1, h * 0.6, 0.046), (-w / 2 + 0.03, h * 0.35, 0.046)], cores[(q + 1) % 4])
    for q, cor in enumerate(('ClothRed', 'ClothBlue', 'BlossomYellow')):
        x, z = 0.42 + (q % 2) * 0.17, 0.14 - (q // 2) * 0.17
        p.k.tube((x, 0, z), (x, 0.15, z), 0.075, None, 9, 'MetalLight')
        p.d.tube((x, 0.15, z), (x, 0.154, z), 0.066, None, 9, cor)
        if q < 2: p.d.tube((x, 0.1, z), (x + 0.06, 0.32, z), 0.01, 0.014, 5, 'WoodLight')


@cid('mato_escultura', 1.07, 0.84, 2.32, 'escultura de quintal: argolas, figura ou totem de mosaico', fora=True, variantes=3)
def matoEscultura(p, rng, i):
    p.bloco(-0.42, 0, -0.42, 0.42, 0.42, 0.42, 'Concrete', 0.03)
    if i == 0:
        for r, y, giro_, cor in ((0.5, 0.96, 20, 'TimberRed'), (0.34, 1.54, 100, 'BlossomYellow'), (0.22, 1.98, 50, 'ClothBlue')):
            with p.frame(0, y, 0, giro_): p.cano([(math.cos(math.tau * q / 14) * r, math.sin(math.tau * q / 14) * r, 0) for q in range(14)], 0.065, cor, 6, fechado=True)
    elif i == 1:
        p.aneis([[(math.cos(math.tau * q / 9) * w + d, y, math.sin(math.tau * q / 9) * w * 0.7) for q in range(9)] for y, w, d in ((0.42, 0.3, 0), (0.8, 0.24, 0.05), (1.15, 0.15, 0.1), (1.5, 0.27, 0.03), (1.72, 0.12, -0.02), (1.8, 0.1, -0.02))], 'Marble', liso=True)
        p.k.blob((-0.04, 1.95, 0), (0.17, 0.22, 0.17), 'Marble', 1, 0, 1, True)
        p.cano([(0.18, 1.5, 0), (0.44, 1.75, 0.1), (0.3, 2.12, 0.05), (0.02, 2.24, 0)], [0.08, 0.07, 0.06, 0.05], 'Marble', 7, 0.1)
    else:
        cores = ('LabTeal', 'BlossomYellow', 'ClothRed', 'EyeWhite', 'ClothNavy', 'ClothOrange')
        p.k.rings([[(math.cos(math.tau * q / 10 + r * 0.31) * (0.33 - 0.03 * (r % 2) - 0.014 * r), 0.42 + r * 0.2, math.sin(math.tau * q / 10 + r * 0.31) * (0.33 - 0.03 * (r % 2) - 0.014 * r)) for q in range(10)] for r in range(9)], lambda a, q: cores[(a * 3 + q) % 6])
        p.k.blob((0, 2.12, 0), 0.2, lambda d: 'BlossomYellow' if d.y > 0 else 'ClothOrange', 1)


@cid('mato_galinheiro', 2.63, 1.93, 2.01, 'galinheiro de tela com ninhos e rampa; porta em +z', fora=True, frente=0.6)
def matoGalinheiro(p, rng, i):
    for x in (-1.25, -0.1, 1.25):
        for z in (-0.8, 0.8): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 1.7 + (0.18 if z < 0 else 0), z + 0.05, 'WoodDark')
    p.bloco(-1.25, 0.5, -0.8, -0.1, 0.56, 0.8, 'PlankDark')
    for x0, x1, z0, z1 in ((-1.27, -1.23, -0.8, 0.8), (-1.25, -0.1, -0.83, -0.78), (-0.12, -0.08, -0.8, 0.8)): p.bloco(x0, 0.46, z0, x1, 1.7, z1, 'TimberRed')
    for q in range(3):
        p.bloco(-1.2 + q * 0.37, 0.56, 0.3, -1.17 + q * 0.37, 1.0, 0.8, 'PlankLight')
        p.k.blob((-1.0 + q * 0.37, 0.6, 0.55), (0.16, 0.08, 0.2), 'Hay', 0, 0.2, q)
        if q != 1: p.k.blob((-1.0 + q * 0.37, 0.69, 0.56), (0.045, 0.055, 0.045), 'EyeWhite', 0)
    p.bloco(-1.25, 0.56, 0.78, -0.1, 0.78, 0.82, 'TimberRed')
    for z in (-0.8, 0.8):
        for q in range(9 if z < 0 else 6): p.d.tube((-0.1 + q * 0.17, 0.03, z), (min(1.25, 0.24 + q * 0.17), 1.7, z), 0.006, None, 3, 'SteelGrayLight', (False, False))
        for q in range(9 if z < 0 else 6): p.d.tube((min(1.25, 0.24 + q * 0.17), 0.03, z), (-0.1 + q * 0.17, 1.7, z), 0.006, None, 3, 'SteelGrayLight', (False, False))
    for q in range(9):
        for s in (0, 1): p.d.tube((1.25, 0.03, -0.8 + (q + s) * 0.17), (1.25, 1.7, -0.8 + (q + 1 - s) * 0.17), 0.006, None, 3, 'SteelGrayLight', (False, False))
    for y in (0.05, 1.66):
        p.barra((-0.1, y, 0.8), (1.25, y, 0.8), 0.06, 0.06, 'WoodDark')
        p.barra((1.25, y, -0.8), (1.25, y, 0.8), 0.06, 0.06, 'WoodDark')
        p.barra((-0.1, y, -0.8), (1.25, y, -0.8), 0.06, 0.06, 'WoodDark')
    p.barra((0.2, 0.9, -0.7), (0.2, 0.9, 0.7), 0.05, 0.05, 'BarkLight')
    p.barra((0.7, 0.03, 0.1), (-0.12, 0.55, 0.1), 0.26, 0.03, 'PlankLight')
    n = 8
    for q in range(n): p.barra((-1.32 + 2.64 * (q + 0.5) / n, 1.72, 0.96), (-1.32 + 2.64 * (q + 0.5) / n, 1.98, -0.96), 2.64 / n - 0.012, 0.035, ('MetalLight', 'Rust', 'SteelGrayLight')[(q * 2 + q // 3) % 3])
    for q in range(5): p.d.blob((0.2 + q * 0.2, 0.012, -0.4 + (q * 7 % 5) * 0.2), (0.12, 0.02, 0.1), 'HayDark', 0, 0.2, q)


@cid('mato_bananeira', 2.48, 2.62, 3.03, 'touceira de bananeira', solido=[(-0.25, 0, -0.25, 0.25, 1.8, 0.25)], pegada=(-0.45, 0, -0.45, 0.45, 2.0, 0.45), fora=True, variantes=2, centra='')
def matoBananeira(p, rng, i):
    for t in range(3):
        a, d, h = t * 2.2 + i, (0.0, 0.32, 0.36)[t], (2.1, 1.5, 1.2)[t]
        x, z = math.cos(a) * d, math.sin(a) * d
        p.k.tube((x, 0, z), (x * 1.3, h, z * 1.3), 0.12, 0.07, 7, 'CropGreen' if t else 'LeafLight', (True, False))
        for q in range(6 if not t else 4):
            g = q * math.tau / (6 if not t else 4) + t + rng.uniform(-0.25, 0.25)
            comp, sobe = rng.uniform(1.0, 1.35) * (1 if not t else 0.7), rng.uniform(0.6, 1.1) * (1 if not t else 0.7)
            linhas = []
            for s, larg in ((0, 0.04), (0.25, 0.2), (0.6, 0.24), (0.85, 0.16), (1, 0.02)):
                u, v = comp * s, sobe * math.sin(s * 2.2) - 0.35 * s * s
                linhas.append([(x * 1.3 + math.cos(g) * u - math.sin(g) * larg * k, h + v - abs(k) * larg * 0.35, z * 1.3 + math.sin(g) * u + math.cos(g) * larg * k) for k in (-1, 0, 1)])
            p.folha(linhas, ('JungleLeafLight', 'PalmLeaf', 'CropGreen')[q % 3], 0.008, False)
    if i == 0:
        p.cano([(0, 2.1, 0), (0.3, 2.35, 0.1), (0.46, 1.9, 0.16)], 0.035, 'CropGreen', 5)
        for q in range(3): p.torno([(0.05, 1.86 - q * 0.17), (0.15, 1.8 - q * 0.17), (0.12, 1.7 - q * 0.17)], 'BlossomYellow' if q < 2 else 'CropGreen', 7, (0.46, 0, 0.16), liso=False)
        p.k.blob((0.46, 1.32, 0.16), (0.07, 0.13, 0.07), 'Velvet', 0)


@cid('mato_rede', 2.87, 0.86, 1.72, 'rede de dormir armada em dois mourões; comprida em x', solido=[(-1.45, 0, -0.1, -1.25, 1.6, 0.1), (1.25, 0, -0.1, 1.45, 1.6, 0.1), (-0.8, 0.3, -0.35, 0.8, 0.62, 0.35)], fora=True, variantes=3)
def matoRede(p, rng, i):
    a, c = (('ClothRed', 'EyeWhite'), ('LabTeal', 'BlossomYellow'), ('ClothOrange', 'ClothNavy'))[i]
    for s in (-1, 1):
        tora(p, (s * 1.36, 0, 0), (s * 1.34, 1.7, 0), 0.075, 'BarkDark')
        for q in range(5): p.d.path([(s * 1.33, 1.5, 0), (s * 0.95, 0.98, -0.3 + q * 0.15)], 0.007, 3, 'Rope', (False, False), False)
    n = 12
    linhas = [[(-0.95 + 1.9 * t / n, 0.45 + 0.52 * abs(2 * t / n - 1) ** 1.8 + 0.24 * abs(k) ** 1.6 * (1 - 0.6 * abs(2 * t / n - 1)), k * 0.4) for k in (-1, -0.6, 0, 0.6, 1)] for t in range(n + 1)]
    for t in range(n): p.folha(linhas[t:t + 2], a if t % 3 else c, 0.02, True)
    for s in (-1, 1):
        for t in range(1, n, 1): p.d.face([(linhas[t][0 if s < 0 else 4][0] - 0.05, linhas[t][0][1], s * 0.41), (linhas[t][0][0] + 0.05, linhas[t][0][1], s * 0.41), (linhas[t][0][0], linhas[t][0][1] - 0.18, s * 0.43)], c, both=True)


@cid('lareira_suspensa', 1.18, 1.18, 3.08, 'lareira redonda de aço pendurada, dos anos 70', solido=[(-0.45, 0, -0.45, 0.45, 1.5, 0.45)], frente=0.5)
def lareiraSuspensa(p, rng, i):
    p.torno([(0.58, 0.0), (0.6, 0.05), (0.52, 0.09)], 'CastleStoneDark', 16)
    p.torno([(0.2, 0.09), (0.12, 0.3), (0.34, 0.46), (0.5, 0.56), (0.52, 0.62), (0.46, 0.62), (0.3, 0.54)], 'MetalDark', 14, tampas=(True, True))
    for q in range(3): p.barra((math.cos(q * 2.1) * 0.46, 0.6, math.sin(q * 2.1) * 0.46), (math.cos(q * 2.1) * 0.46, 1.1, math.sin(q * 2.1) * 0.46), 0.03, 0.03, 'MetalDark')
    p.torno([(0.5, 1.08), (0.52, 1.14), (0.3, 1.5), (0.13, 1.75), (0.12, 3.08)], 'TimberRed', 14, tampas=(True, False))
    for q in range(4): tora(p, (math.cos(q * 0.8) * 0.26, 0.58 + q * 0.025, math.sin(q * 0.8) * 0.26), (-math.cos(q * 0.8) * 0.26, 0.6 + q * 0.025, -math.sin(q * 0.8) * 0.26), 0.04, 'BarkDark', lados=5)


@cid('mato_vitrola', 1.84, 0.52, 0.98, 'móvel baixo com vitrola, discos e vaso', tampos=[(0.66, 0.15, 0.9, -0.22, 0.22)], frente=0.5)
def matoVitrola(p, rng, i):
    p.bloco(-0.92, 0.2, -0.24, 0.92, 0.66, 0.22, 'WoodDark', 0.01)
    for x0, cor in ((-0.88, 'WoodLight'), (-0.28, 'BlossomYellow'), (0.32, 'WoodLight')): folhaPorta(p, x0, 0.23, x0 + 0.56, 0.63, 0.22, cor, puxa=(x0 + 0.28, 0.56, 0.16, False))
    for x in (-0.8, 0.8):
        for z in (-0.16, 0.14): pezinho(p, x, z, 0.21, 0.025, 0.014, 'WoodLight', 0.03, 6)
    p.bloco(-0.85, 0.66, -0.2, -0.3, 0.78, 0.18, 'ClothRed', 0.01)
    p.torno([(0.15, 0.78), (0.15, 0.795)], 'Black', 16, (-0.62, 0, 0))
    p.torno([(0.05, 0.795), (0.05, 0.8)], 'ClothOrange', 10, (-0.62, 0, 0))
    p.cano([(-0.38, 0.8, -0.12), (-0.38, 0.84, -0.12), (-0.42, 0.83, 0.05), (-0.55, 0.81, 0.08)], 0.008, 'SteelGrayLight', 4)
    for q in range(9): p.bloco(-0.22 + q * 0.03, 0.66, -0.17, -0.198 + q * 0.03, 0.97, 0.14, ('ClothRed', 'EyeWhite', 'LabTeal', 'Black', 'BlossomYellow')[q % 5])


@cid('mato_pilao', 0.92, 0.52, 1.50, 'pilão de madeira com mão de pilão e gamela', fora=True)
def matoPilao(p, rng, i):
    p.torno([(0.22, 0), (0.23, 0.08), (0.13, 0.26), (0.13, 0.34), (0.25, 0.6), (0.26, 0.78), (0.2, 0.78), (0.1, 0.5)], 'BarkLight', 11, (-0.2, 0, 0))
    p.torno([(0.05, 0.5), (0.05, 0.78), (0.025, 0.85), (0.025, 1.2), (0.05, 1.26), (0.05, 1.5)], 'WoodLight', 7, (-0.2, 0, 0))
    p.torno([(0.13, 0), (0.2, 0.07), (0.18, 0.07), (0.1, 0.03)], 'PlankLight', 11, (0.26, 0, 0.05))
    p.k.blob((0.26, 0.05, 0.05), (0.13, 0.05, 0.13), 'BlossomYellow', 0, 0.12, 3)


@cid('mato_mapa_trilha', 2.40, 0.88, 2.46, 'painel de trilhas do parque com telhadinho e bichos; leitor em +z', fora=True, frente=0.6, solido=[(-1.05, 0, -0.12, 1.05, 2.2, 0.12)])
def matoMapaTrilha(p, rng, i):
    for x in (-0.98, 0.98): p.bloco(x - 0.07, 0, -0.07, x + 0.07, 2.12, 0.07, 'WoodDark', 0.01)
    p.bloco(-0.91, 0.82, -0.035, 0.91, 2.02, 0.03, 'PaintGreen')
    p.bloco(-0.85, 0.88, 0.03, 0.25, 1.78, 0.045, 'PlasterCream')
    ilha = [(-0.3 + math.cos(a) * 0.42 * (1 + 0.16 * math.sin(a * 3 + 1)), 1.32 + math.sin(a) * 0.33 * (1 + 0.14 * math.cos(a * 2))) for a in [math.tau * q / 18 for q in range(18)]]
    p.k.face([(-0.82, 0.91, 0.053), (0.22, 0.91, 0.053), (0.22, 1.75, 0.053), (-0.82, 1.75, 0.053)], 'PlasterSky')
    p.k.face([(x, y, 0.061) for x, y in ilha], 'MeadowGrass')
    p.k.face([(x * 0.45 - 0.2, 0.66 + y * 0.52, 0.069) for x, y in ilha], 'JungleGrassDark')
    for a, cor in ((((-0.6, 1.2), (-0.4, 1.32), (-0.24, 1.24), (-0.02, 1.4)), 'ClothRed'), (((-0.4, 1.32), (-0.34, 1.52), (-0.12, 1.55)), 'BlossomYellow')):
        for (x0, y0), (x1, y1) in zip(a, a[1:]): p.d.box(((x0 + x1) / 2, (y0 + y1) / 2, 0.074), (math.hypot(x1 - x0, y1 - y0), 0.022, 0.004), cor, (0, 0, math.degrees(math.atan2(y1 - y0, x1 - x0))))
    for q in range(3):
        y = 1.6 - q * 0.3
        p.bloco(0.34, y - 0.12, 0.03, 0.84, y + 0.12, 0.042, 'PlasterCream')
        p.k.blob((0.46, y, 0.046), (0.07, 0.05, 0.012), ('ClothRed', 'LabTeal', 'Leather')[q], 0)
        for l in range(3): p.d.box((0.68, y + 0.05 - l * 0.05, 0.045), (0.24, 0.014, 0.003), 'WoodDark')
    p.texto('TRILHAS', (0, 1.9, 0.032), 0.11, 'EyeWhite')
    p.barra((-1.18, 2.3, 0), (1.18, 2.3, 0), 0.05, 0.05, 'WoodDark')
    for s in (-1, 1): p.aneis([[(x, 2.46, 0), (x, 2.42, 0), (x, 2.1, s * 0.42), (x, 2.14, s * 0.44)] for x in (-1.2, 1.2)], 'RoofShingle')


@cid('mato_caiaque', 1.00, 3.48, 1.37, 'dois caiaques no suporte; compridos em z', fora=True)
def matoCaiaque(p, rng, i):
    for z in (-0.9, 0.9):
        for s in (-1, 1): p.bloco(s * 0.45 - 0.035, 0, z - 0.035, s * 0.45 + 0.035, 1.05, z + 0.035, 'WoodDark')
        for y in (0.3, 0.95): p.barra((-0.5, y, z), (0.5, y, z), 0.06, 0.06, 'WoodDark')
    for y, cor, fita in ((0.36, 'ClothOrange', 'EyeWhite'), (1.0, 'BlossomYellow', 'ClothNavy')):
        linhas = [[(math.cos(math.tau * q / 8 + 0.39) * 0.32 * e, y + 0.17 + math.sin(math.tau * q / 8 + 0.39) * 0.17 * e + s, z) for q in range(8)] for z, e, s in ((-1.74, 0.06, 0.12), (-1.2, 0.6, 0.03), (-0.4, 1, 0), (0.4, 1, 0), (1.2, 0.6, 0.03), (1.74, 0.06, 0.12))]
        p.aneis(linhas, lambda a, q, cor=cor, fita=fita: fita if q in (7, 3) else cor, liso=True)
        p.torno([(0.23, y + 0.33), (0.25, y + 0.37), (0.19, y + 0.37), (0.19, y + 0.32)], 'Black', 10, (0, 0, -0.1))


@cid('mato_fumeiro', 1.65, 1.38, 2.94, 'fumeiro de tábua aberto com peixe na fumaça e brasa; boca em +z', fora=True, luz=(0, 0.5, 0.2), brilho=('Fire', 5.0, 1.4), frente=0.7, solido=[(-0.75, 0, -0.6, 0.75, 2.3, 0.6)])
def matoFumeiro(p, rng, i):
    for x in (-0.68, 0.68):
        for z in (-0.52, 0.52): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 2.1, z + 0.05, 'WoodDark')
    for q in range(5):
        p.bloco(-0.66 + q * 0.264, 0.06, -0.56, -0.41 + q * 0.264, 2.08, -0.52, ('PlankDark', 'DeadWood', 'WoodDark')[q % 3])
        if q < 4:
            for s in (-1, 1): p.bloco(s * 0.7 - 0.02, 0.06, -0.5 + q * 0.25, s * 0.7 + 0.02, 2.08, -0.26 + q * 0.25, ('DeadWood', 'PlankDark')[(q + s) % 2])
    p.bloco(-0.66, 0, -0.5, 0.66, 0.34, 0.42, 'Brick')
    for q in range(12): p.g.blob((-0.45 + (q % 6) * 0.18, 0.36, -0.2 + (q // 6) * 0.3), (0.08, 0.04, 0.08), 'Ember' if q % 3 else 'Fire', 0, 0.2, q)
    for y, z in ((1.25, 0.15), (1.95, 0.1), (1.95, -0.25)):
        p.barra((-0.68, y, z), (0.68, y, z), 0.03, 0.03, 'BarkDark')
        for q in range(6): peixe(p, -0.52 + q * 0.21, y - 0.02, z, 0.34 + 0.05 * (q % 2), ('CopperWorn', 'ClothBrown', 'Leather')[q % 3], 'BlossomYellowDark', 90 * (q % 2))
    for s in (-1, 1):
        for q in range(4): p.barra((-0.62 + q * 0.413, 2.62, 0), (-0.62 + q * 0.413, 2.06, s * 0.68), 0.41, 0.03, ('MetalLight', 'Rust')[(q + (s > 0)) % 2])
    p.k.tube((0.3, 2.35, -0.2), (0.3, 2.85, -0.2), 0.09, None, 8, 'Rust')
    p.torno([(0.17, 2.84), (0.02, 2.94)], 'MetalDark', 8, (0.3, 0, -0.2))


@cid('mato_guindastinho', 1.20, 6.00, 4.05, 'guindastinho de pesca com guincho, gancho e rede cheia; lança para +z', fora=True, solido=[(-0.6, 0, -1.3, 0.6, 1.2, 0.5), (-0.14, 1.2, -0.3, 0.14, 3.4, 0.1)], pegada=(-0.7, 0, -1.4, 0.7, 3.4, 0.6), centra='')
def matoGuindastinho(p, rng, i):
    p.bloco(-0.6, 0, -0.6, 0.6, 0.16, 0.5, 'MetalPlateDark', 0.02)
    p.torno([(0.22, 0.16), (0.2, 0.3), (0.13, 0.36), (0.13, 3.3), (0.17, 3.34), (0.17, 3.44)], 'MechaYellow', 10, (0, 0, -0.1))
    p.barra((0, 3.2, -0.1), (0, 3.95, 2.5), 0.15, 0.18, 'MechaYellow')
    p.barra((0, 1.7, 0.0), (0, 3.5, 1.2), 0.1, 0.1, 'MechaYellow')
    for t in range(6): p.d.box((0, 3.27 + 0.72 * t / 6 + 0.06, 0.15 + 2.4 * t / 6), (0.155, 0.1, 0.18), 'Black' if t % 2 else 'MechaYellow', (0, -16, 0))
    p.torno([(0.13, -0.04), (0.13, 0.04)], 'MetalDark', 10, (0, 3.92, 2.48), 'x')
    p.torno([(0.2, -0.3), (0.2, -0.26), (0.13, -0.25), (0.13, 0.25), (0.2, 0.26), (0.2, 0.3)], 'MetalDark', 10, (0, 0.62, -0.95), 'x')
    for s in (-1, 1): p.bloco(s * 0.36 - 0.03, 0, -1.2, s * 0.36 + 0.03, 0.75, -0.7, 'MetalPlateDark')
    p.cano([(0.39, 0.62, -0.95), (0.5, 0.62, -0.95), (0.5, 0.9, -0.95), (0.6, 0.9, -0.95)], 0.02, 'SteelGrayLight', 5)
    p.d.path([(0, 0.76, -0.9), (0, 3.95, 2.36), (0, 3.92, 2.6), (0, 2.2, 2.6)], 0.014, 4, 'Black', (False, False), False)
    p.k.box((0, 2.12, 2.6), (0.13, 0.2, 0.1), 'MechaYellow')
    p.cano([(0, 2.03, 2.6), (0, 1.92, 2.6), (0.06, 1.86, 2.6), (0.02, 1.8, 2.6), (-0.06, 1.86, 2.6)], 0.02, 'MetalDark', 5)
    p.k.blob((0, 1.32, 2.6), (0.32, 0.38, 0.32), lambda d: ('SteelGrayLight', 'MetalLight', 'EyeWhite')[int(d.x * 9 + d.y * 7 + 20) % 3], 1, 0.16, 4)
    for q in range(9): peixe(p, math.cos(q * 2.4) * 0.27, 1.62 - (q % 4) * 0.12, 2.6 + math.sin(q * 2.4) * 0.27, 0.34, ('MetalLight', 'AirlinerTeal', 'SteelGrayLight')[q % 3], 'EyeWhite', q * 50)
    for q in range(7): p.d.path([(0, 1.84, 2.6)] + [(math.cos(q * 0.9) * r, y, 2.6 + math.sin(q * 0.9) * r) for y, r in ((1.65, 0.3), (1.35, 0.4), (1.05, 0.27), (0.92, 0.0))], 0.01, 3, 'Rope', (False, False), False)


@cid('mato_varas', 1.33, 0.35, 2.37, 'cavalete com varas de pesca, puçá e balde', fora=True, frente=0.4)
def matoVaras(p, rng, i):
    for s in (-1, 1): p.barra((s * 0.6, 0, 0.14), (s * 0.6, 0.95, -0.02), 0.05, 0.05, 'WoodDark')
    for s in (-1, 1): p.barra((s * 0.6, 0, -0.16), (s * 0.6, 0.95, 0.0), 0.05, 0.05, 'WoodDark')
    for y in (0.4, 0.9): p.barra((-0.62, y, 0.0), (0.62, y, 0.0), 0.05, 0.06, 'WoodLight')
    for q in range(5):
        x = -0.44 + q * 0.2
        p.cano([(x, 0.06, 0.1), (x, 1.0, 0.045), (x + 0.03, 2.3 + 0.03 * (q % 3), -0.1)], [0.016, 0.012, 0.004], ('ClothRed', 'BarkLight', 'ClothNavy', 'BarkLight', 'LabTeal')[q], 5)
        p.d.tube((x - 0.03, 0.62, 0.1), (x + 0.03, 0.62, 0.1), 0.04, None, 7, 'MetalDark')
    p.cano([(0.52, 0.1, 0.1), (0.52, 1.4, 0.0)], 0.014, 'WoodLight', 5)
    p.cano([(0.52 + math.cos(math.tau * q / 10) * 0.17, 1.56 + math.sin(math.tau * q / 10) * 0.17, 0.0) for q in range(10)], 0.011, 'SteelGrayLight', 4, fechado=True)


@cid('mato_jirau', 2.99, 1.23, 1.77, 'jirau de secar peixe com duas fileiras; comprido em x', fora=True, variantes=2)
def matoJirau(p, rng, i):
    for x in (-1.4, 1.4):
        for s in (-1, 1): tora(p, (x, 0, s * 0.58), (x, 1.72, s * 0.04), 0.04, 'BarkDark', lados=6)
    for y, z in ((1.6, 0.0), (1.05, 0.26), (1.05, -0.26)):
        tora(p, (-1.48, y, z), (1.48, y, z), 0.032, 'BarkLight', lados=6)
        n = 11
        for q in range(n):
            if rng.random() > 0.14: peixe(p, -1.24 + 2.48 * q / (n - 1), y - 0.03, z, rng.uniform(0.3, 0.42), (('SteelGrayLight', 'CopperWorn'), ('MetalLight', 'LabTeal'))[i][q % 2], 'EyeWhite', rng.uniform(-20, 20))


@cid('mato_catre', 0.84, 2.00, 0.57, 'cama de campanha com saco de dormir; cabeceira em -z', variantes=4)
def matoCatre(p, rng, i):
    cor = ('ClothOlive', 'ClothRed', 'ClothNavy', 'ClothOrange')[i]
    for z in (-0.7, 0, 0.7):
        for s in (-1, 1): p.barra((s * 0.36, 0, z), (-s * 0.36, 0.32, z), 0.03, 0.03, 'WoodLight')
    p.bloco(-0.42, 0.32, -1.0, 0.42, 0.37, 1.0, 'Canvas', 0.012)
    coxim(p, 0, 0.37, 0.12, 0.68, 0.15, 1.62, cor, r=0.16)
    coxim(p, 0, 0.37, -0.78, 0.56, 0.13, 0.34, 'EyeWhite', r=0.08)
    p.aneis([[(x, y, z) for x, y, z in ((-0.35, 0.44, -0.36), (0.35, 0.44, -0.36), (0.35, 0.55, -0.3), (-0.35, 0.55, -0.3))], [(-0.35, 0.44, -0.08), (0.35, 0.44, -0.08), (0.35, 0.555, -0.1), (-0.35, 0.555, -0.1)]], 'ClothGray')


@cid('mato_chuva', 2.43, 2.43, 2.36, 'lona de colher chuva em quatro varas, com tambor cheio', fora=True, solido=[(-0.32, 0, -0.32, 0.32, 0.9, 0.32)], pegada=(-1.2, 0, -1.2, 1.2, 2.2, 1.2), variantes=2)
def matoChuva(p, rng, i):
    cor = ('Tarp', 'ClothOrange')[i]
    for a in (-1, 1):
        for s in (-1, 1): tora(p, (a * 1.18, 0, s * 1.18), (a * 1.1, 2.3 if a > 0 else 2.1, s * 1.1), 0.035, 'BarkDark', lados=5)
    n = 6
    alto = lambda u, v: 2.24 + u * 0.1 - 0.55 * (1 - max(abs(u), abs(v)) ** 1.5) * (1 - 0.3 * abs(u * v))
    p.folha([[(-1.12 + 2.24 * a / n, alto(2 * a / n - 1, 2 * c / n - 1), -1.12 + 2.24 * c / n) for c in range(n + 1)] for a in range(n + 1)], cor, 0.02, True)
    p.torno([(0.28, 0), (0.29, 0.03), (0.28, 0.3), (0.295, 0.32), (0.28, 0.34), (0.28, 0.6), (0.295, 0.62), (0.28, 0.64), (0.29, 0.88), (0.25, 0.88), (0.25, 0.8)], 'ClothBlue', 14, tampas=(True, False))
    p.k.tube((0, 0.79, 0), (0, 0.8, 0), 0.25, None, 14, 'WaterShallow')


@cid('mato_recados', 1.88, 0.16, 2.05, 'mural de recados: fotos, bilhetes e a contagem dos dias; leitor em +z', fora=True, frente=0.5, variantes=2)
def matoRecados(p, rng, i):
    for x in (-0.85, 0.85): tora(p, (x, 0, 0), (x, 2.02, 0), 0.06, 'BarkDark', lados=6)
    for q in range(5): p.bloco(-0.92 + rng.uniform(-0.03, 0.03), 0.7 + q * 0.24, 0.05, 0.92 + rng.uniform(-0.03, 0.03), 0.925 + q * 0.24, 0.08, ('PlankLight', 'PlankDark', 'DeadWood')[(q + i) % 3])
    for q in range(12):
        x, y = -0.72 + (q % 5) * 0.34 + rng.uniform(-0.04, 0.04), 1.72 - (q // 5) * 0.3 + rng.uniform(-0.03, 0.03)
        w, h = rng.choice(((0.12, 0.16), (0.2, 0.14), (0.15, 0.2)))
        with p.frame(x, y, 0.084, 0, 0, rng.uniform(-9, 9)):
            p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.004, 'EyeWhite' if q % 3 else 'PlasterCream')
            if q % 2: p.k.face([(-w * 0.4, -h * 0.25, 0.006), (w * 0.4, -h * 0.25, 0.006), (w * 0.4, h * 0.42, 0.006), (-w * 0.4, h * 0.42, 0.006)], ('PlasterSky', 'ClothBrown', 'MeadowGrass', 'SkinDark')[q % 4])
            else:
                for l in range(3): p.d.box((0, h * (0.25 - l * 0.22), 0.006), (w * 0.7, 0.01, 0.002), 'WoodDark')
            p.d.blob((0, h * 0.42, 0.01), 0.012, 'ClothRed', 0)
    for g in range(5):
        for q in range(4): p.d.box((-0.7 + g * 0.3 + q * 0.045, 0.84, 0.084), (0.014, 0.13, 0.006), 'EyeWhite')
        p.d.box((-0.632 + g * 0.3, 0.84, 0.088), (0.22, 0.014, 0.006), 'EyeWhite', (0, 0, 24))


@cid('fogueira_panela', 1.49, 1.57, 1.71, 'fogueira de pedra com tripé e panela', fora=True, solido=[(-0.4, 0, -0.4, 0.4, 0.2, 0.4)])
def fogueiraPanela(p, rng, i):
    p.torno([(0.6, 0.0), (0.54, 0.035), (0.2, 0.05)], 'Soot', 12, liso=False)
    for q in range(11):
        a, r = math.tau * q / 11, rng.uniform(0.11, 0.15)
        p.k.blob((math.cos(a) * 0.6, 0.085, math.sin(a) * 0.6), (r, r * 0.7, r * 0.85), ('RockMid', 'StoneBlock', 'RockLight')[q % 3], 0, 0.12, q)
    for q in range(5): p.k.tube((math.cos(q * 1.26) * 0.42, 0.06, math.sin(q * 1.26) * 0.42), (0, 0.3, 0), 0.05, 0.03, 6, 'BarkDark')
    for q in range(10): p.g.blob((math.cos(q * 2.4) * 0.08 * math.sqrt(q), 0.07, math.sin(q * 2.4) * 0.08 * math.sqrt(q)), 0.055, 'Ember' if q % 3 else 'Fire', 0, 0.2, q)
    for q in range(3): p.k.tube((math.cos(q * 2.094 + 0.5) * 0.76, 0, math.sin(q * 2.094 + 0.5) * 0.76), (-math.cos(q * 2.094 + 0.5) * 0.05, 1.7, -math.sin(q * 2.094 + 0.5) * 0.05), 0.03, 0.022, 6, 'BarkLight')
    p.d.path([(0, 1.6, 0), (0, 1.05, 0)], 0.01, 4, 'MetalDark', (False, False), False)
    p.torno([(0.1, 0.62), (0.2, 0.68), (0.23, 0.82), (0.2, 0.92), (0.22, 0.94), (0.18, 0.94), (0.17, 0.86)], 'MetalDark', 11, tampas=(True, True))
    p.cano([(-0.21, 0.92, 0), (-0.13, 1.06, 0), (0.13, 1.06, 0), (0.21, 0.92, 0)], 0.01, 'MetalDark', 4, 0.05)


@cid('mato_cavalinho', 0.65, 1.60, 2.52, 'cavalinho de carrossel no mastro dourado; olha para +z', fora=True, variantes=3, solido=[(-0.25, 0, -0.6, 0.25, 1.6, 0.6)])
def matoCavalinho(p, rng, i):
    pelo, sela, crina = (('EyeWhite', 'ClothRed', 'BlossomYellow'), ('PlasterPink', 'LabTeal', 'EyeWhite'), ('PlasterSky', 'ClothOrange', 'ClothNavy'))[i]
    p.torno([(0.34, 0), (0.34, 0.06), (0.1, 0.12), (0.035, 0.16), (0.035, 2.4), (0.07, 2.44), (0.02, 2.52)], 'AgedGold', 10)
    y = 0.98
    p.aneis([[(math.cos(math.tau * q / 8) * w, y + s + math.sin(math.tau * q / 8) * h, z) for q in range(8)] for z, s, w, h in ((-0.52, 0.06, 0.08, 0.1), (-0.42, 0.04, 0.17, 0.19), (0.0, 0, 0.17, 0.18), (0.32, 0.05, 0.17, 0.2), (0.44, 0.1, 0.1, 0.13))], pelo, liso=True)
    p.aneis([[(math.cos(math.tau * q / 7) * w, a + math.sin(math.tau * q / 7) * w * 0.8, z + math.sin(math.tau * q / 7) * w * 0.7) for q in range(7)] for a, z, w in ((y + 0.12, 0.36, 0.14), (y + 0.4, 0.5, 0.1), (y + 0.56, 0.58, 0.09))], pelo, liso=True)
    p.aneis([[(math.cos(math.tau * q / 7) * w, a + math.sin(math.tau * q / 7) * w * 1.1, z) for q in range(7)] for a, z, w in ((y + 0.58, 0.48, 0.07), (y + 0.56, 0.62, 0.1), (y + 0.46, 0.76, 0.055), (y + 0.43, 0.8, 0.05))], pelo)
    p.aneis([[(math.cos(math.tau * q / 8) * 0.182, y + 0.01 + math.sin(math.tau * q / 8) * 0.192, z) for q in range(8)] for z in (-0.16, 0.16)], sela)
    for q in range(6): p.k.blob((0, y + 0.66 - q * 0.09, 0.5 - q * 0.055), (0.035, 0.08, 0.07), crina, 0, 0.1, q)
    p.cano([(0, y + 0.1, -0.5), (0, y + 0.1, -0.68), (0, y - 0.25, -0.76)], [0.05, 0.07, 0.015], crina, 5)
    for s in (-1, 1):
        p.cano([(s * 0.1, y - 0.1, 0.32), (s * 0.11, y - 0.24, 0.55), (s * 0.11, y - 0.46, 0.44)], [0.07, 0.045, 0.04], pelo, 6)
        p.cano([(s * 0.1, y - 0.06, -0.4), (s * 0.11, y - 0.35, -0.34), (s * 0.11, y - 0.56, -0.56)], [0.09, 0.05, 0.04], pelo, 6)
        p.k.blob((s * 0.085, y + 0.6, 0.66), 0.018, 'EyeBlack', 0)
        p.k.tube((s * 0.045, y + 0.66, 0.54), (s * 0.055, y + 0.77, 0.54), 0.028, 0.004, 4, pelo)


@cid('mato_canhao_circo', 1.30, 2.59, 1.88, 'canhão de homem-bala com estrelas; boca para +z', fora=True, variantes=2)
def matoCanhaoCirco(p, rng, i):
    a, c = (('ClothRed', 'BlossomYellow'), ('ClothBlue', 'EyeWhite'))[i]
    with p.frame(0, 0.82, -0.3, 0, -28):
        p.torno([(0.12, -0.95), (0.4, -0.88), (0.44, -0.6), (0.36, 0.0), (0.33, 1.2), (0.42, 1.3), (0.42, 1.48), (0.3, 1.48), (0.27, 0.9)], a, 14, eixo='z')
        for z, r in ((-0.55, 0.455), (0.2, 0.37), (0.8, 0.355)): p.torno([(r, z), (r, z + 0.1)], c, 14, eixo='z', tampas=(False, False))
    for s in (-1, 1):
        p.torno([(0.42, -0.05), (0.52, -0.05), (0.52, 0.05), (0.42, 0.05), (0.42, -0.05)], c, 14, (s * 0.58, 0.52, -0.3), 'x', (False, False))
        for q in range(4): p.barra((s * 0.58, 0.52 + math.sin(q * 0.785) * 0.46, -0.3 + math.cos(q * 0.785) * 0.46), (s * 0.58, 0.52 - math.sin(q * 0.785) * 0.46, -0.3 - math.cos(q * 0.785) * 0.46), 0.05, 0.06, 'EyeWhite')
        p.barra((s * 0.44, 0.75, -0.1), (s * 0.44, 0.1, -1.35), 0.09, 0.14, 'WoodDark')
    p.k.tube((-0.65, 0.52, -0.3), (0.65, 0.52, -0.3), 0.06, None, 8, 'AgedGold')


@cid('mato_picadeiro', 1.88, 1.38, 1.14, 'tralha de circo: pedestal, bola listrada, claves e argola', fora=True, variantes=2)
def matoPicadeiro(p, rng, i):
    p.torno([(0.42, 0), (0.44, 0.06), (0.33, 0.1), (0.29, 0.48), (0.36, 0.52), (0.36, 0.58)], lambda a, q: ('ClothRed', 'EyeWhite')[q % 2] if a == 2 else 'AgedGold', 12, (-0.38, 0, -0.1), liso=False)
    x, z = (0.45, 0.02) if i else (-0.38, -0.1)
    y = 0.3 if i else 0.88
    p.k.rings([[(x + math.cos(math.tau * q / 12) * 0.3 * math.sin(math.pi * r / 6), y - math.cos(math.pi * r / 6) * 0.3, z + math.sin(math.tau * q / 12) * 0.3 * math.sin(math.pi * r / 6)) for q in range(12)] for r in range(1, 6)], lambda a, q: ('ClothBlue', 'BlossomYellow', 'EyeWhite')[(q // 2) % 3])
    for q in range(3):
        with p.frame(0.35 + q * 0.13, 0.055, 0.42 - q * 0.05, 40 + q * 25): p.torno([(0.015, 0), (0.018, 0.2), (0.055, 0.36), (0.03, 0.46)], ('ClothRed', 'EyeWhite', 'LabTeal')[q], 7, eixo='z')
    p.cano([(0.5 + math.cos(math.tau * q / 14) * 0.3, 0.02, -0.28 + math.sin(math.tau * q / 14) * 0.3) for q in range(14)], 0.018, 'ClothOrange', 4, fechado=True)


@cid('mato_pneus', 1.54, 1.49, 1.41, 'pilhas de pneu', fora=True, variantes=3)
def matoPneus(p, rng, i):
    for q, (x, z, n) in enumerate((((-0.38, -0.34, 5), (0.4, -0.3, 3), (0.0, 0.38, 2)), ((-0.4, 0, 3), (0.4, 0.1, 4)), ((0, -0.3, 6), (-0.36, 0.36, 2), (0.42, 0.36, 1)))[i]):
        for y in range(n): pneu(p, x + rng.uniform(-0.05, 0.05), y * 0.235, z + rng.uniform(-0.05, 0.05), rng.uniform(0.33, 0.37), 0.23, cor='Rubber' if (y + q) % 3 else 'Black')


@cid('mato_trator', 2.00, 3.03, 2.56, 'trator velho sem uma roda, enferrujado; frente em +z', fora=True, solido=[(-0.5, 0.3, -0.9, 0.5, 1.4, 1.5), (-1.0, 0, -1.3, 1.0, 1.4, 0.0)], centra='')
def matoTrator(p, rng, i):
    vermelho = lambda a, q: 'HullRed' if (a + q) % 4 else 'Rust'
    p.aneis([[(x, y, z) for x, y in ((-0.36, 0.72), (0.36, 0.72), (0.38, 1.2), (0.26, 1.36), (-0.26, 1.36), (-0.38, 1.2))] for z in (0.0, 0.7, 1.4)], vermelho)
    p.bloco(-0.3, 0.75, 1.4, 0.3, 1.28, 1.46, 'MetalDark')
    for q in range(5): p.bloco(-0.27, 0.8 + q * 0.09, 1.46, 0.27, 0.84 + q * 0.09, 1.475, 'Rust')
    p.bloco(-0.24, 0.5, -0.9, 0.24, 0.95, 1.3, 'Rust')
    for s in (-1, 1):
        with p.frame(s * 0.78, 0.76, -0.62):
            p.torno([(0.42, -0.18), (0.7, -0.18), (0.76, -0.1), (0.76, 0.1), (0.7, 0.18), (0.42, 0.18), (0.4, 0)], 'Rubber', 16, eixo='x', tampas=(False, False))
            p.torno([(0.42, -0.06), (0.2, -0.11), (0.1, -0.11), (0.1, 0.11), (0.2, 0.11), (0.42, 0.06)], 'BlossomYellowDark', 12, eixo='x')
            for q in range(16): p.d.box((0, math.sin(q * 0.3927) * 0.77, math.cos(q * 0.3927) * 0.77), (0.34, 0.06, 0.07), 'Rubber', (0, -math.degrees(q * 0.3927), 0))
        p.aneis([[(s * 0.56, 0.76 + math.sin(a) * r, -0.62 + math.cos(a) * r), (s * 1.0, 0.76 + math.sin(a) * r, -0.62 + math.cos(a) * r), (s * 1.0, 0.76 + math.sin(a) * (r + 0.03), -0.62 + math.cos(a) * (r + 0.03)), (s * 0.56, 0.76 + math.sin(a) * (r + 0.03), -0.62 + math.cos(a) * (r + 0.03))] for r, a in [(0.86, math.radians(30 + q * 24)) for q in range(6)]], 'HullRed')
        p.k.box((s * 0.42, 1.08, 1.49), (0.14, 0.14, 0.05), 'EyeWhite')
    p.torno([(0.2, -0.09), (0.36, -0.09), (0.36, 0.09), (0.2, 0.09)], 'Rubber', 12, (0.55, 0.36, 1.15), 'x')
    p.barra((-0.6, 0.42, 1.15), (0.5, 0.42, 1.15), 0.09, 0.09, 'Rust')
    coxim(p, 0, 1.0, -0.62, 0.46, 0.1, 0.42, 'Black', r=0.08)
    p.bloco(-0.22, 1.05, -0.88, 0.22, 1.42, -0.8, 'Black', 0.02)
    p.barra((0, 1.2, 0.0), (0, 1.55, -0.26), 0.04, 0.04, 'MetalDark')
    with p.frame(0, 1.56, -0.26, 0, 32): p.cano([(math.cos(math.tau * q / 12) * 0.2, 0, math.sin(math.tau * q / 12) * 0.2) for q in range(12)], 0.016, 'Black', 5, fechado=True)
    p.cano([(0.18, 1.34, 1.0), (0.18, 2.2, 1.0), (0.18, 2.36, 0.9)], 0.045, 'Rust', 7, 0.05)
    for a in (-0.5, 0.5):
        for z in (-1.1, 0.0): p.barra((a, 1.0, z), (a, 2.5, z), 0.045, 0.045, 'HullRed')
    p.bloco(-0.68, 2.5, -1.25, 0.68, 2.56, 0.2, 'Rust', 0.01)


@cid('mato_roupas', 1.27, 0.95, 0.48, 'monte de roupa rasgada, sapatos e uma mochila', fora=True, solido=None, variantes=3)
def matoRoupas(p, rng, i):
    cores = ('ClothRed', 'Denim', 'ClothYellow', 'ClothGray', 'ClothOlive', 'EyeWhite', 'ClothPink')
    for q in range(8):
        a, d = q * 2.4, 0.12 * math.sqrt(q)
        x, z, w, giro_ = math.cos(a) * d, math.sin(a) * d, rng.uniform(0.2, 0.3), rng.uniform(0, 3)
        n = 7
        anel = [(x + math.cos(giro_ + math.tau * k / n) * w * rng.uniform(0.7, 1.2), 0.015 + 0.02 * q, z + math.sin(giro_ + math.tau * k / n) * w * rng.uniform(0.6, 1.0)) for k in range(n)]
        p.k.rings([anel, [((u - x) * 0.6 + x, v + rng.uniform(0.05, 0.1), (t - z) * 0.6 + z) for u, v, t in anel]], cores[(q + i * 3) % 7], (False, True))
    for s, (x, z) in enumerate(((0.45, 0.25), (0.52, 0.02), (-0.5, 0.3))): p.k.box((x, 0.05, z), (0.1, 0.1, 0.26), ('CharLeatherDark', 'CharLeatherDark', 'ClothRed')[s], (30 * s, 0, 0), 0.02)
    with p.frame(-0.42, 0.0, -0.22, 30, 0, 14):
        coxim(p, 0, 0, 0, 0.34, 0.42, 0.22, ('ClothOrange', 'ClothNavy', 'ClothGreen')[i], r=0.07)
        p.bloco(-0.12, 0.06, 0.1, 0.12, 0.2, 0.15, 'Leather')


@cid('mato_ovos', 1.28, 1.28, 0.71, 'ninhada de ovos de casca grossa em cama de palha', fora=True, variantes=2, solido=[(-0.4, 0, -0.4, 0.4, 0.5, 0.4)])
def matoOvos(p, rng, i):
    p.torno([(0.66, 0.0), (0.6, 0.16), (0.42, 0.2), (0.3, 0.1)], 'HayDark', 12, liso=False)
    for q in range(16):
        a = q * 0.393
        p.d.tube((math.cos(a) * 0.55, 0.16, math.sin(a) * 0.5), (math.cos(a + 0.5) * 0.6, 0.12 + 0.1 * (q % 3), math.sin(a + 0.5) * 0.54), 0.016, 0.01, 4, 'Hay' if q % 2 else 'DryBush')
    casca, pinta = (('Bone', 'FleaDark'), ('FleaLight', 'CharLeatherDark'))[i]
    for q in range(5):
        a, d = q * 1.257, 0.24 if q else 0
        h = rng.uniform(0.22, 0.3)
        p.k.blob((math.cos(a) * d, 0.12 + h, math.sin(a) * d), (h * 0.7, h, h * 0.7), lambda v: pinta if (v.x * 5.3 + v.y * 7.1 + v.z * 3.7) % 1.7 < 0.42 else casca, 1, 0.03, q + 1)


grupos = {
    'mato_casa': ['mato_couro', 'mato_trofeu', 'mato_cavalete', 'mato_telas', 'mato_escultura', 'mato_galinheiro', 'mato_bananeira', 'mato_rede', 'lareira_suspensa', 'mato_vitrola', 'mato_pilao', 'mato_mapa_trilha', 'mato_caiaque'],
    'mato_agua': ['mato_fumeiro', 'mato_guindastinho', 'mato_varas', 'mato_jirau', 'mato_catre', 'mato_chuva', 'mato_recados', 'fogueira_panela'],
    'mato_bicho': ['mato_cavalinho', 'mato_canhao_circo', 'mato_picadeiro', 'mato_pneus', 'mato_trator', 'mato_roupas', 'mato_ovos']}

if __name__ == '__main__': trabalha(__file__, grupos)
