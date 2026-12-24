from ZM_ilha_mar import *
from ZM_ilha_planta import *
from ZM_ilha_revisao import revisao


def portal(o, sala_, eixo, onde, sobra=0.5, viga_=0.55, cor='Concrete', barra='LabTeal', altura=1.25, friso='AirlinerTeal', esp=0.36):
    a, b, c, d, e, f = o.salas[sala_]['caixa']
    faixas = [(0.12, 'MetalDark'), (altura, barra), (altura + 0.07, friso), (99.0, cor)]
    lo, hi = onde - esp / 2, onde + esp / 2
    if eixo == 'x':
        for z0, z1 in ((e, e + sobra), (f - sobra, f)): o.bloco(lo, hi, z0, z1, c, d, cor, sala_, None, faixas)
        o.bloco(lo, hi, e + sobra, f - sobra, d - viga_, d, cor, sala_, colide=False)
    else:
        for x0, x1 in ((a, a + sobra), (b - sobra, b)): o.bloco(x0, x1, lo, hi, c, d, cor, sala_, None, faixas)
        o.bloco(a + sobra, b - sobra, lo, hi, d - viga_, d, cor, sala_, colide=False)


def paredes(o):
    for x in (-23.2, -8.0, 4.2): portal(o, 'corr_n', 'x', x, 0.24)
    for x in (-18.4, -10.9, 5.0, 11.0): portal(o, 'corr_1', 'x', x, 0.24)
    for z in (-8.2, 4.4, 14.6): portal(o, 'corr_o', 'z', z, 0.24)
    for z in (-8.0, 5.4): portal(o, 'corr_l', 'z', z, 0.24, friso='Hazard')
    for x in (-8.6, 5.3, 13.6): portal(o, 'corr_s', 'x', x, 0.24, friso='Hazard')
    for x in (-16.2, -3.9, 9.0): portal(o, 'corr1_s', 'x', x, 0.24, 0.45, friso='Hazard')
    for x in (-16.8, -7.4, 7.6): portal(o, 'corr1_n', 'x', x, 0.24, 0.45, friso='Hazard')
    for x in (-7.5, 7.5): tabique(o, 'controle', 'z', x, 12.3, 15.0)
    tabique(o, 'refeitorio', 'x', 27.0, -16.9, -12.4, 1.2, 0.18, 'PlasterCream', 'PlasterOchre', 1.0, 'WoodDark')
    for x, z in ((-11.0, 28.2), (-8.0, 24.0)): o.bloco(x - 0.24, x + 0.24, z - 0.24, z + 0.24, t0, 3.7, 'PlasterCream', 'refeitorio', None, [(0.12, 'MetalDark'), (1.1, 'PlasterOchre'), (1.17, 'WoodDark'), (99, 'PlasterCream')])
    for x in (-25.6, -21.6): o.bloco(x - 0.22, x + 0.22, 9.0, 9.44, t0, 3.7, 'PlasterMint', 'enfermaria', None, [(0.12, 'MetalDark'), (1.5, 'LabWhite'), (1.57, 'LabTeal'), (99, 'PlasterMint')])
    tabique(o, 'oficina', 'x', 13.5, 32.2, 37.6, 2.7, 0.2, 'SteelGrayLight', 'Concrete', 1.4, 'MetalPlateDark')
    tabique(o, 'oficina', 'z', 24.4, 4.3, 6.3, 2.7, 0.2, 'SteelGrayLight', 'Concrete', 1.4, 'MetalPlateDark')
    tabique(o, 'forca', 'x', 0.8, 29.6, 33.4, 2.6, 0.2, 'SteelGrayLight', 'Concrete', 1.4, 'MetalPlateDark')
    tabique(o, 'compressores', 'z', -10.1, 11.9, 15.0, None, 0.18, 'Concrete', 'TimberRed', 1.25, 'EyeWhite')
    tabique(o, 'ventilacao', 'x', 1.9, -12.4, -8.0, None, 0.2, 'Concrete', 'LabTeal', 1.25, 'Hazard')
    tabique(o, 'ventilacao', 'x', -2.4, -20.0, -15.9, None, 0.2, 'Concrete', 'LabTeal', 1.25, 'Hazard')
    tabique(o, 'laboratorio', 'z', 8.2, -22.0, -18.4, None, 0.16, 'PlasterMint', 'LabWhite', 1.5, 'LabTeal')
    tabique(o, 'noite', 'z', -10.2, 17.4, 20.5, None, 0.16, 'PlasterPeach', 'WoodLight', 1.0, 'WoodDark')


extras.append(paredes)


def pilha(k, x, y, z, yaw=0, w=1.2, d=1.0, h=1.5, seed=1, cores=('PlankLight', 'WoodLight', 'PlankDark'), fita='ClothRed'):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for q in (-1, 0, 1): k.box((0, 0.05, q * (d / 2 - 0.06)), (w, 0.1, 0.1), 'PlankDark')
        k.box((0, 0.12, 0), (w, 0.04, d), 'PlankLight')
        niveis = max(1, round(h / 0.42))
        for n in range(niveis):
            col = 2 if n < niveis - 1 or rng.random() < 0.6 else 1
            for i in range(col):
                for j in range(2):
                    if n == niveis - 1 and rng.random() < 0.25: continue
                    b, c = w / 2 - 0.035, d / 2 - 0.035
                    k.box(((i - (col - 1) / 2) * w / 2, 0.14 + 0.2 + n * 0.402, (j - 0.5) * d / 2), (b, 0.398, c), rng.choice(cores), (rng.uniform(-3, 3) if n == niveis - 1 else 0, 0, 0))
        if fita: k.box((0, 0.14 + (niveis - 1) * 0.2, 0), (w + 0.012, (niveis - 1) * 0.4 - 0.06, 0.05), fita)
        solido_caixa(k, -w / 2, w / 2, 0, 0.14 + niveis * 0.4, -d / 2, d / 2)


def cavalete(k, x, y, z, yaw=0, comp=5.0, seed=1, niveis=4, h=3.0):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        n = max(2, round(comp / 2.2) + 1)
        for i in range(n):
            u = -comp / 2 + 0.3 + i * (comp - 0.6) / (n - 1)
            k.box((u, h / 2, 0), (0.14, h, 0.16), 'AirlinerTeal')
            k.box((u, 0.06, 0), (0.16, 0.12, 1.3), 'AirlinerTeal')
            for q in range(niveis):
                for s in (-1, 1): k.box((u, 0.34 + q * (h - 0.6) / (niveis - 1), s * 0.34), (0.09, 0.1, 0.56), 'Hazard')
        for q in range(niveis):
            yy = 0.39 + q * (h - 0.6) / (niveis - 1)
            for s in (-1, 1):
                for i in range(3):
                    if rng.random() < 0.28: continue
                    r = rng.choice((0.05, 0.065, 0.08))
                    f = rng.uniform(-0.25, 0.25)
                    k.tube((-comp / 2 + f, yy + r, s * (0.17 + i * 0.165)), (comp / 2 + f, yy + r, s * (0.17 + i * 0.165)), r, None, 6, rng.choice(('SteelGrayDark', 'Rust', 'MetalPlate', 'SteelGrayDark')))
        solido_caixa(k, -comp / 2 - 0.2, comp / 2 + 0.2, 0, h, -0.64, 0.64)


def colchao(k, x, y, z, yaw=0, cor='ClothOlive', seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        k.box((0, 0.08, 0), (0.86, 0.16, 1.92), 'PlasterCream', bevel=0.03)
        k.box((0, 0.185, -0.74), (0.6, 0.09, 0.32), 'EyeWhite', (rng.uniform(-14, 14), 0, 0), 0.03)
        k.box((0.03, 0.172, 0.3), (0.92, 0.05, 1.2), cor, (rng.uniform(-5, 5), 0, 0), 0.02)


def cabine(k, g, x0, x1, z0, z1, y, h=2.6, cor='Hazard', porta='o', vao=1.1):
    k.box(((x0 + x1) / 2, y + h + 0.05, (z0 + z1) / 2), (x1 - x0 + 0.3, 0.1, z1 - z0 + 0.3), 'MetalPlateDark', bevel=0.02, solid=True)
    for x in (x0 + 0.05, x1 - 0.05):
        for z in (z0 + 0.05, z1 - 0.05): k.box((x, y + h / 2 - 0.01, z), (0.1, h + 0.02, 0.1), 'MetalPlateDark')
    lados = {'s': (x0, x1, z0 + 0.05, 'x'), 'n': (x0, x1, z1 - 0.05, 'x'), 'o': (z0, z1, x0 + 0.05, 'z'), 'l': (z0, z1, x1 - 0.05, 'z')}
    for nome, (a, b, c, eixo) in lados.items():
        a, b = a + 0.07, b - 0.07
        if nome == porta: a += vao
        if b - a < 0.2: continue
        m = lambda u, hh, t: (u, hh, c) if eixo == 'x' else (c, hh, u)
        t = lambda u, hh, e: (u, hh, e) if eixo == 'x' else (e, hh, u)
        k.box(m((a + b) / 2, y + 0.5, 0), t(b - a, 1.0, 0.07), cor)
        k.box(m((a + b) / 2, y + 1.015, 0), t(b - a - 0.05, 0.07, 0.124), 'MetalPlateDark')
        k.solid(k.m, [m(u, hh, 0) if q == 0 else ((u, hh, c + q) if eixo == 'x' else (c + q, hh, u)) for u in (a, b) for hh in (y, y + 1.05) for q in (-0.04, 0.04)])
        n = max(1, round((b - a) / 1.3))
        for i in range(1, n): k.box(m(a + (b - a) * i / n, y + 1.8, 0), t(0.05, 1.5, 0.05), 'MetalPlateDark')
        if nome == porta: k.box(m(a - 0.03, y + h / 2 - 0.01, 0), t(0.07, h + 0.02, 0.13), 'MetalPlateDark')


def coluna_duto(k, x, y, z, teto, w=1.3, d=1.0, grelha='z', cor='SteelGrayLight'):
    h = teto - y
    k.box((x, y + 0.08, z), (w + 0.16, 0.16, d + 0.16), 'ConcreteDark')
    k.box((x, y + 0.16 + (h - 0.16) / 2, z), (w, h - 0.16, d), cor)
    for q in np.arange(0.9, h - 0.2, 1.05): k.box((x, y + q, z), (w + 0.07, 0.07, d + 0.07), 'MetalPlateDark')
    for s in (-1, 1):
        for i in range(5):
            if grelha == 'z': k.box((x, y + 1.18 + i * 0.13, z + s * (d / 2 + 0.012)), (w * 0.62, 0.07, 0.03), 'MetalDark')
            else: k.box((x + s * (w / 2 + 0.012), y + 1.18 + i * 0.13, z), (0.03, 0.07, d * 0.62), 'MetalDark')
    solido_caixa(k, x - w / 2 - 0.04, x + w / 2 + 0.04, y, teto, z - d / 2 - 0.04, z + d / 2 + 0.04)


def baterias(k, x, y, z, yaw=0, w=2.4, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * (w / 2 - 0.03), 0.6, sz * 0.27), (0.06, 1.2, 0.06), 'MetalPlateDark')
        for h in (0.12, 0.7):
            k.box((0, h, 0), (w - 0.06, 0.05, 0.5), 'MetalPlateDark')
            n = round(w / 0.3)
            for i in range(n):
                if rng.random() < 0.1: continue
                u = -w / 2 + 0.1 + (i + 0.5) * (w - 0.2) / n
                k.box((u, h + 0.025 + 0.15, 0), (0.24, 0.3, 0.4), 'ClothBlack')
                k.box((u, h + 0.025 + 0.31, 0), (0.256, 0.026, 0.416), 'SteelGrayDark')
                for s in (-1, 1): k.box((u + s * 0.06, h + 0.36, 0.1), (0.04, 0.05, 0.04), 'HullRed' if s > 0 else 'MetalLight')
        solido_caixa(k, -w / 2, w / 2, 0, 1.2, -0.3, 0.3)


def peneira(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * 1.2, 0.6, sz * 0.7), (0.12, 1.2, 0.12), 'MetalPlateDark')
        for sz in (-1, 1): k.box((0, 1.16, sz * 0.7), (2.6, 0.12, 0.1), 'MetalPlateDark')
        with k.frame(0, 1.46, 0, 0, 0, -9):
            for sz in (-1, 1): k.box((0, 0.12, sz * 0.7), (2.7, 0.44, 0.07), 'Hazard')
            k.box((-1.32, 0.12, 0), (0.07, 0.44, 1.37), 'Hazard')
            k.box((0.03, 0.0, 0), (2.5, 0.05, 1.36), 'MetalPlate')
            for i in range(6): k.box((-1.05 + i * 0.42, 0.04, 0), (0.05, 0.05, 1.3), 'MetalPlateDark')
            k.box((-0.4, 0.07, 0.05), (1.3, 0.07, 1.0), 'Mud', (4, 0, 0), 0.03)
            k.tube((-0.25, 0.52, -0.5), (-0.25, 0.52, 0.5), 0.17, None, 12, 'ClothBlue')
            k.box((-0.25, 0.4, 0), (0.5, 0.16, 1.58), 'MetalPlateDark')
        for i in range(5): k.blob((1.5 + 0.12 * (i % 3), 0.05, -0.4 + i * 0.2), 0.2 - 0.02 * i, 'Mud', 1)
        solido_caixa(k, -1.4, 1.4, 0, 1.9, -0.78, 0.78)


def esteira(k, x, y, z, yaw=0, comp=7.0, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for s in (-1, 1): k.box((0, 0.78, s * 0.42), (comp, 0.14, 0.06), 'Hazard')
        n = round(comp / 0.42)
        for i in range(n): k.tube((-comp / 2 + (i + 0.5) * comp / n, 0.8, -0.39), (-comp / 2 + (i + 0.5) * comp / n, 0.8, 0.39), 0.045, None, 6, 'MetalLight', (False, False), False)
        for i in range(max(2, round(comp / 2.2)) + 1):
            u = -comp / 2 + 0.2 + i * (comp - 0.4) / max(2, round(comp / 2.2))
            for s in (-1, 1): k.box((u, 0.36, s * 0.42), (0.08, 0.72, 0.08), 'MetalPlateDark')
            k.box((u, 0.2, 0), (0.06, 0.06, 0.78), 'MetalPlateDark')
        u = -comp / 2 + 0.7
        while u < comp / 2 - 0.5:
            if rng.random() < 0.7:
                k.box((u, 0.845 + 0.11, 0), (1.1, 0.22, 0.5), rng.choice(('PlankLight', 'WoodLight', 'PlankDark')), (4, 0, 0))
                k.box((u, 0.845 + 0.132, 0), (0.05, 0.244, 0.6), 'WoodDark', (4, 0, 0))
            u += 1.45
        solido_caixa(k, -comp / 2, comp / 2, 0, 1.0, -0.46, 0.46)


def filtros(k, x, y, z, yaw=0, n=4, h=2.4, fora=2):
    with k.frame(x, y, z, yaw):
        w = n * 0.95
        for i in range(n + 1): k.box((-w / 2 + i * 0.95, h / 2, 0), (0.09, h, 0.16), 'MetalPlateDark')
        for q in (0.05, h / 2, h - 0.05): k.box((0, q, 0), (w, 0.09, 0.14), 'MetalPlateDark')
        for i in range(n):
            for j in range(2):
                if i * 2 + j == fora: continue
                c = (-w / 2 + (i + 0.5) * 0.95, h * (0.25 + 0.5 * j), 0)
                k.box(c, (0.84, h / 2 - 0.12, 0.05), 'PlasterCream' if (i + j) % 3 else 'Mud')
                for q in range(4): k.box((c[0] - 0.3 + q * 0.2, c[1], 0), (0.03, h / 2 - 0.14, 0.09), 'ClothKhaki')
        solido_caixa(k, -w / 2, w / 2, 0, h, -0.08, 0.08)


def coletor(k, x, y, z, teto, n=4, yaw=0):
    with k.frame(x, 0, z, yaw):
        k.box((0, y + 0.08, 0), (n * 0.62 + 0.3, 0.16, 0.8), 'ConcreteDark')
        for i in range(n):
            u = -(n - 1) * 0.31 + i * 0.62
            cor = ('AirlinerTeal', 'HullRed', 'Rust', 'AirlinerTeal')[i % 4]
            k.tube((u, y + 0.16, 0), (u, teto, 0), 0.13, None, 10, cor, (False, False))
            for h in (0.5, 1.75, teto - y - 0.4): k.tube((u, y + h, 0), (u, y + h + 0.07, 0), 0.18, None, 10, 'MetalPlateDark')
            valvula(k, (u, y + 1.05 + 0.16 * (i % 2), 0.12), 0.19, 'z', ('HullRed', 'Hazard', 'PaintGreen', 'HullRed')[i % 4])
        k.box((0, y + 1.45, 0), (n * 0.62, 0.08, 0.08), 'MetalPlateDark')
        k.solid(k.m, [(sx * (n * 0.31 + 0.12), h, sz * 0.4) for sx in (-1, 1) for h in (y, teto) for sz in (-1, 1)])


def chapa_caida(k, x, y, z, yaw=0, w=1.1, comp=3.4, cor='LabTeal', seed=1, tomba=62):
    with k.frame(x, y, z, yaw):
        with k.frame(0, 0.02, 0, 0, 0, 0):
            a = math.radians(tomba)
            n = 6
            for i in range(n):
                u0, u1 = -w / 2 + i * w / n, -w / 2 + (i + 1) * w / n
                q0, q1 = 0.03 * (i % 2), 0.03 * ((i + 1) % 2)
                p = lambda u, t, q: (u, t * math.sin(a) + q * math.cos(a) + 0.01, t * math.cos(a) - q * math.sin(a))
                for l in (1, -1): k.face([p(u0, 0, q0), p(u1, 0, q1), p(u1, comp, q1), p(u0, comp, q0)][::l], cor)


def quadro_barcos(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        k.box((0, 0, 0.045), (3.24, 1.44, 0.07), 'ClothBlack')
        for s in (-1, 1): k.box((s * 1.62, 0, 0.052), (0.08, 1.56, 0.1), 'Brass')
        for s in (-1, 1): k.box((0, s * 0.74, 0.052), (3.16, 0.08, 0.1), 'Brass')
        for i in range(1, 5): k.box((0, 0.62 - i * 0.27, 0.083), (3.1, 0.012, 0.012), 'SteelGrayDark')
    a = math.radians(yaw)
    def linha(texto, u, v, h, cor, larg): letras_parede(k, texto, x + math.cos(a) * -u, y + v, z + math.sin(a) * u, yaw, h, cor, larg, 0.092)
    linha('BARCO PARA O CONTINENTE', 0, 0.5, 0.17, 'Hazard', 2.9)
    for i, h in enumerate(('06:00', '12:00', '18:00', '03:12')):
        linha(h, -1.15, 0.22 - i * 0.27, 0.15, 'EyeWhite', 0.7)
        linha('CANCELADO' if i < 3 else '- - -', 0.45, 0.22 - i * 0.27, 0.15, 'HullRed' if i < 3 else 'EyeWhite', 1.9)


def saguao_(o, de):
    s = Sala(o, de, 'saguao')
    y, k = s.y, s.k
    quadro_barcos(k, -5.0, y + 2.35, 22.7, 90)
    for i, (x, z, r, cor, e) in enumerate(((1.9, 29.0, 20, 'ClothNavy', 'deitada'), (1.6, 28.2, 95, 'ClothBrown', 'deitada'), (2.7, 28.3, 60, 'ClothOlive', 'deitada'))): mala(x, y, z, r, i + 30, cor=cor, estado=e)
    for x, z in ((-2.0, 30.6), (-2.0, 29.2), (-2.0, 27.8)):
        torno_y(k, [(0.16, y), (0.16, y + 0.03), (0.03, y + 0.06), (0.025, y + 0.92), (0.045, y + 0.95)], 'Brass', 8, x, z)
        k.solid(k.m, [(x + a * 0.12, h, z + b * 0.12) for a in (-1, 1) for b in (-1, 1) for h in (y, y + 0.95)])
    for a, b in ((30.6, 29.2), (29.2, 27.8)): k.path([(-2.0, y + 0.86, a), (-2.0, y + 0.66, (a + b) / 2), (-2.0, y + 0.86, b)], 0.022, 5, 'ClothRed')
    for x, z in ((3.4, 22.0), (-3.7, 24.6)): balde(s.m, x, y, z, 'ClothBlue')


def treino_(o, de):
    s = Sala(o, de, 'treinamento')
    y, k = s.y, s.k
    escafandro(k, 16.4, y, 23.3, 90, 'ClothOlive')
    pilha(k, 21.4, y, 30.9, 0, 1.0, 0.9, 1.3, 27, ('PlasterCream', 'PlankLight'), 'ClothNavy')
    for i, (x, z, r, c) in enumerate(((20.45, 29.7, 90, 'ClothNavy'), (20.45, 28.6, 90, 'ClothOlive'), (19.4, 30.5, 6, 'ClothBrown'))): colchao(k, x + 0.5 * (r == 90), y, z, r, c, i + 41)
    balde(k, 19.0, y, 22.0, 'HullRed')
    s = Sala(o, de, 'eclusa')
    k = s.k
    k.box((-2.56, y + 1.42, 15.9), (0.28, 0.04, 2.1), 'WoodDark')
    for z in (15.05, 16.75): k.box((-2.6, y + 1.34, z), (0.2, 0.12, 0.05), 'MetalPlateDark')
    for i, z in enumerate((15.05, 15.45, 15.85, 16.65)): capacete_chao(k, -2.54, y + 1.44, z, 90, ('Hazard', 'Hazard', 'EyeWhite', 'JumpOrange')[i])
    capacete_chao(k, -1.9, y, 13.0, 200, 'Hazard')


def refeicao(o, de):
    s = Sala(o, de, 'refeitorio')
    y, k, m = s.y, s.k, s.m
    for i, (x, z) in enumerate(((-9.9, 22.0), (-12.3, 25.6), (-6.4, 27.4), (-10.2, 30.8))): balde(m, x, y, z, ('MetalPlate', 'ClothBlue', 'HullRed', 'MetalPlate')[i])
    riscos(m, -8.9, y + 2.0, 20.4, 0, 12, 'ClothBlack', 3)
    mesa_refeitorio(k, -15.2, y, 25.4, 90, 2.2, coisas=1, seed=12)
    pilha(m, -16.2, y, 28.1, 0, 1.0, 1.0, 1.2, 5, ('PlasterCream', 'PlankLight'), 'ClothGreen')
    pilha(m, -16.2, y, 29.3, 0, 1.0, 1.0, 0.85, 6, ('PlasterCream', 'PlankLight'), 'ClothGreen')
    s = Sala(o, de, 'cozinha')
    for x, z in ((-20.0, 22.4), (-18.8, 23.2)): balde(s.m, x, s.y, z)


def cartaz(k, x, y, z, yaw=0, tipo=0, w=0.62, h=0.86, torto=0.0):
    fundo_, frente = (('WaterDeep', 'PlasterSky'), ('Hazard', 'ClothBlack'), ('TimberRed', 'EyeWhite'), ('LabTeal', 'PlasterCream'), ('PlasterCream', 'ClothNavy'))[tipo % 5]
    with k.frame(x, y, z, yaw, 0, torto):
        k.box((0, 0, 0.006), (w, h, 0.012), 'Paper')
        chapa = lambda pts, cor, e: k.face([(-u * w, v * h, e) for u, v in pts][::-1], cor)
        roda = lambda cu, cv, r, n=14, a0=0.0: [(cu + math.cos(a0 + math.tau * i / n) * r, cv + math.sin(a0 + math.tau * i / n) * r * w / h) for i in range(n)]
        chapa([(-0.44, -0.3), (0.44, -0.3), (0.44, 0.46), (-0.44, 0.46)], fundo_, 0.0185)
        for q in range(2): chapa([(-0.4 + 0.1 * q, -0.375 - 0.07 * q), (0.4 - 0.1 * q, -0.375 - 0.07 * q), (0.4 - 0.1 * q, -0.345 - 0.07 * q), (-0.4 + 0.1 * q, -0.345 - 0.07 * q)], 'ClothBlack', 0.0185)
        t = tipo % 5
        if t == 0:
            for q in range(3): chapa([(-0.36 + i * 0.09, -0.16 + q * 0.12 + 0.02 * math.sin(i * 1.6 + q)) for i in range(9)] + [(0.36 - i * 0.09, -0.12 + q * 0.12 + 0.02 * math.sin((8 - i) * 1.6 + q)) for i in range(9)], frente, 0.025)
            chapa(roda(0.12, 0.31, 0.12), 'EyeWhite', 0.025)
        elif t == 1:
            chapa([(-0.3, -0.04), (0.3, -0.04)] + [(math.cos(a) * 0.26, -0.02 + math.sin(a) * 0.24) for a in [math.pi * i / 10 for i in range(11)]], frente, 0.025)
            chapa([(-0.36, -0.1), (0.36, -0.1), (0.36, -0.05), (-0.36, -0.05)], frente, 0.025)
        elif t == 2:
            chapa(roda(0, 0.09, 0.33, 18), frente, 0.025)
            chapa(roda(0, 0.09, 0.25, 18), fundo_, 0.0315)
            chapa([(-0.25, 0.25), (-0.19, 0.29), (0.25, -0.07), (0.19, -0.11)], frente, 0.038)
        elif t == 3:
            chapa([(-0.3, -0.02), (-0.2, -0.16), (0.2, -0.16), (0.3, -0.02)], frente, 0.025)
            chapa([(-0.02, 0.0), (0.02, 0.0), (0.02, 0.34), (-0.02, 0.34)], frente, 0.025)
            chapa([(0.05, 0.03), (0.25, 0.03), (0.18, 0.2), (0.05, 0.31)], frente, 0.025)
        else:
            chapa(roda(0, 0.22, 0.13), frente, 0.025)
            chapa([(-0.2, -0.24), (0.2, -0.24), (0.2, 0.02), (0.12, 0.08), (-0.12, 0.08), (-0.2, 0.02)], frente, 0.025)


def cartazes(o, de):
    for nome, lista in (('corr_n', (('n', -13.6, 0), ('s', 6.4, 1), ('n', 17.2, 2), ('s', 12.4, 3))), ('corr_1', (('s', -17.2, 3), ('n', -11.6, 4), ('s', -1.6, 0), ('s', 12.4, 2), ('n', 16.9, 1))), ('corr_o', (('o', 8.4, 4), ('l', -3.2, 2), ('l', 12.0, 0))), ('corr_l', (('l', -7.0, 1), ('o', 6.6, 3), ('o', -5.6, 4))),
                        ('corr_s', (('s', -7.0, 1), ('n', -12.4, 0), ('s', 12.0, 4), ('n', 10.6, 2))), ('corr1_s', (('n', -8.4, 0), ('n', 6.8, 2), ('s', 1.4, 4), ('n', 13.2, 1))), ('corr1_n', (('n', -9.5, 2), ('s', -2.0, 4), ('n', 8.8, 0), ('s', -18.4, 1))),
                        ('refeitorio', (('l', 30.2, 3), ('o', 23.9, 4))), ('treinamento', (('o', 25.0, 1), ('o', 26.0, 2), ('s', 17.3, 0))), ('vestiario', (('n', -13.0, 0),)), ('oficina', (('o', 6.4, 1), ('o', 15.0, 2))), ('doca', (('s', 24.8, 2), ('o', 8.3, 4))), ('camera', (('n', 5.2, 3),)), ('mergulho', (('n', 8.4, 0), ('o', -16.9, 2)))):
        s = Sala(o, de, nome)
        for i, (lado, u, tipo) in enumerate(lista):
            x, z, yaw = s.canto(lado, u)
            cartaz(s.m, x, s.y + 1.72, z, yaw, tipo, torto=(0, -3, 0, 2)[i % 4])


def corredores_(o, de):
    s = Sala(o, de, 'corr_n')
    y, m = s.y, s.m
    for i, (x, z, r) in enumerate(((2.4, 19.72, 0), (3.3, 19.7, 0))): cadeira(x, y, z, 180 + 6 * i, i + 50, cor='LabTeal')
    pilha(m, -24.7, y, 18.3, 90, 1.0, 0.9, 1.3, 9)
    balde(m, -8.7, y, 19.7, 'ClothBlue')
    s = Sala(o, de, 'corr_o')
    m = s.m
    maca(-14.71, y, -6.6, 0, 14, manta='PlasterMint')
    pilha(m, -14.85, y, 10.0, 90, 1.0, 0.8, 1.3, 11, ('PlasterCream', 'PlankLight'), 'PaintGreen')
    s = Sala(o, de, 'corr_l')
    m = s.m
    pilha(m, 14.74, y, -10.6, 90, 1.0, 0.8, 1.7, 12)
    cavalete_parede(m, 16.88, y, 7.4, 270, 2.6)
    s = Sala(o, de, 'corr_s')
    m = s.m
    pilha(m, -5.6, y, -14.51, 0, 1.2, 0.74, 0.9, 15)
    s.par(cilindro_gas, 'n', 19.2, 41, n=3)
    s = Sala(o, de, 'corr_1')
    m = s.m
    colchao(m, -24.6, s.y, 18.0, 90, 'ClothNavy', 3)
    colchao(m, 20.9, s.y, 18.0, 90, 'ClothBrown', 4)
    colchao(m, -2.8, s.y, 18.04, 90, 'ClothOlive', 5)
    pilha(m, 0.4, s.y, 18.02, 0, 1.0, 0.76, 0.9, 61, ('PlasterCream', 'PlankLight'), 'ClothNavy')
    pilha(m, 21.4, s.y, 19.7, 0, 1.0, 0.74, 1.3, 62, ('PlasterCream', 'PlankLight'), 'ClothRed')
    balde(m, -13.9, s.y, 19.75, 'ClothBlue')
    mala(-15.3, s.y, 17.95, 94, 71, cor='ClothBrown')
    balde(m, 4.3, s.y, 17.95, 'HullRed')
    s = Sala(o, de, 'corr1_s')
    y, m = s.y, s.m
    pilha(m, -18.9, y, -9.5, 0, 1.2, 0.8, 1.3, 16, fita='ClothNavy')
    s = Sala(o, de, 'corr1_n')
    m = s.m
    pilha(m, -9.4, y, 11.15, 0, 1.2, 0.8, 1.3, 19)
    s.par(barril, 's', -4.4, 43, cor='ClothBlue', simbolo='')


def cavalete_parede(k, x, y, z, yaw=0, comp=2.6):
    with k.frame(x, y, z, yaw):
        for s in (-1, 1):
            k.box((s * (comp / 2 - 0.2), 1.1, 0.05), (0.1, 2.2, 0.1), 'MetalPlateDark')
            for h in (0.5, 1.1, 1.7): k.box((s * (comp / 2 - 0.2), h, 0.2), (0.08, 0.08, 0.36), 'Hazard')
        for h, r, c in ((0.5, 0.07, 'SteelGrayDark'), (1.1, 0.055, 'Rust'), (1.7, 0.045, 'MetalPlate')):
            for i in range(2): k.tube((-comp / 2, h + 0.04 + r, 0.14 + i * 0.17), (comp / 2, h + 0.04 + r, 0.14 + i * 0.17), r, None, 6, c)
        solido_caixa(k, -comp / 2, comp / 2, 0, 2.2, 0, 0.42)


def saude_(o, de):
    s = Sala(o, de, 'enfermaria')
    y, m, g = s.y, s.m, s.mg
    balcao(m, -25.2, -22.0, 9.5, 10.15, y, 1.02, 'PlasterMint', 'Marble', frente='z+')
    computador_antigo(-24.4, y + 1.02, 9.8, 0, 61)
    for i in range(3): m.box((-23.4 + 0.07 * i, y + 1.035 + 0.022 * i, 9.85), (0.3, 0.02, 0.22), ('Paper', 'PlasterSky', 'Paper')[i], (8 * i, 0, 0))
    cadeira(-23.6, y, 8.7, 20, 31, cor='LabWhite')
    raio_x(m, g, -28.4, y + 1.85, 5.4, 0)
    cortina(m, -21.4, 7.3, 90, 1.6, y, 2.0, 'PlasterSky', 7)
    balde(m, -18.7, y, 9.2)
    capacete_chao(m, -27.2, y, 13.2, 40)
    k = s.m
    for x, z, yaw, cor, q in ((-28.9, 9.4, 90, 'PlasterSky', 11), (-19.6, 8.7, 0, 'PlasterMint', 13)): cortina(k, x, z, yaw, 1.8, y, 2.0, cor, q)
    for i, (x, z, r, c) in enumerate(((-27.7, 10.3, 90, 'PlasterMint'), (-19.9, 9.9, 92, 'PlasterSky'), (-22.9, 14.0, 24, 'PlasterMint'))): colchao(k, x, y, z, r, c, i + 51)
    s = Sala(o, de, 'cirurgia')
    balde(s.m, -35.2, y, 12.2)
    cortina(s.m, -31.6, 10.2, 0, 1.8, y, 2.0, 'PlasterMint', 9)
    s = Sala(o, de, 'ambulancia')
    m = s.m
    for i, (x, z, r, cor) in enumerate(((-36.5, -1.8, 90, 'PlasterMint'), (-36.5, -0.4, 90, 'PlasterSky'))): colchao(m, x, y, z, r, cor, i + 11)
    for z, cor in ((-1.1, 'PlasterSky'), (0.35, 'PlasterMint')): cortina(s.m, -36.4, z, 0, 1.9, y, 2.0, cor, round(z * 7) + 20)
    pilha(m, -31.0, y, 3.9, 90, 1.1, 0.9, 1.7, 21, ('EyeWhite', 'PlasterCream', 'LabWhite'), 'HullRed')
    pilha(m, -33.6, y, 7.4, 0, 1.2, 0.9, 1.3, 22, ('EyeWhite', 'PlasterCream', 'LabWhite'), 'HullRed')
    sacos_areia([(-36.0, y, 5.35), (-34.0, y, 5.35)], 9, fileiras=3)
    s = Sala(o, de, 'necroterio')
    m = s.m
    for i, x in enumerate((-36.9, -35.8)): saco_corpo(m, x, y, -4.8, 4 * i - 2)
    saco_corpo(m, -31.4, y, -8.6, 3)
    s = Sala(o, de, 'almoxarifado')
    pilha(s.m, -24.4, y, -13.4, 0, 1.2, 0.9, 1.7, 23)
    pilha(s.m, -20.6, y, -7.0, 0, 1.2, 0.9, 1.3, 24)
    s = Sala(o, de, 'lavanderia')
    pilha(s.m, -18.0, y, -5.3, 0, 1.0, 0.9, 1.3, 25, ('EyeWhite', 'PlasterSky', 'PlasterMint'), None)
    balde(s.m, -25.0, y, -1.8)


def saco_corpo(k, x, y, z, yaw=0, cor='ClothBlack'):
    with k.frame(x, y, z, yaw):
        perfil = ((-0.98, 0.1, 0.07), (-0.86, 0.2, 0.2), (-0.62, 0.17, 0.17), (-0.4, 0.28, 0.24), (0.1, 0.25, 0.2), (0.55, 0.2, 0.17), (0.82, 0.17, 0.24), (0.98, 0.08, 0.1))
        k.rings([[(math.cos(math.pi * i / 6) * w, 0.004 + math.sin(math.pi * i / 6) * h, zz) for i in range(7)] for zz, w, h in perfil], cor, (True, True), True)
        k.path([(0, 0.02 + h, zz) for zz, w, h in perfil[1:-1]], 0.012, 4, 'MetalLight')
        k.box((0.12, 0.24, -0.45), (0.12, 0.012, 0.08), 'Paper', (10, 0, 20))


def galpoes_(o, de):
    s = Sala(o, de, 'sonda')
    y, k, g, m = s.y, s.k, s.g, s.m
    cabine(k, g, 3.0, 6.5, 7.9, 11.95, y, 2.5, 'Hazard', 'o', 1.2)
    gaiola(m, [(9.6, -11.95), (9.6, -9.1)], y, 2.4)
    gaiola(m, [(9.6, -7.75), (13.95, -7.75)], y, 2.4)
    pilha(m, 13.2, y, -8.65, 90, 1.2, 1.0, 1.7, 31)
    pilha(m, 10.6, y, -11.2, 0, 1.3, 1.0, 1.3, 32)
    cavalete(m, 11.6, y, -3.7, 0, 3.4, 5, 3, 1.9)
    carretel(m, -12.4, y, -3.2, 0, 0.8, 1.1, 'Rubber')
    pilha(m, 12.9, y, 4.2, 90, 1.3, 1.0, 1.7, 33)
    pilha(m, 12.9, y, 5.7, 90, 1.3, 1.0, 1.3, 34)
    pilha(m, -12.7, y, 8.0, 90, 1.2, 0.9, 1.3, 35)
    laje_caida(m, -5.4, y, -10.2, 200, 2.6, 1.7, 1.2, 7)
    chapa_caida(m, 4.2, y, -11.1, 180, 1.2, 3.0, 'LabTeal', 5, 74)
    cano(m, [(10.2, y + 0.16, 8.4), (8.2, y + 0.16, 8.1), (8.0, y + 0.16, 6.0), (7.3, y + 0.16, 4.6)], 0.12, 'Rubber', cada=9, lados=8)
    capacete_chao(m, -3.4, y, 7.9, 60, 'EyeWhite')
    s = Sala(o, de, 'lama')
    k, m = s.k, s.m
    peneira(m, -8.8, y, -29.9, 0)
    cano(k, [(-16.2, y + 1.9, -22.7), (-16.2, 4.9, -22.7), (-16.2, 4.9, -24.7), (-8.6, 4.9, -24.7), (-8.6, y + 2.0, -24.7)], 0.14, 'HullRed', lados=8)
    cano(k, [(-9.0, y + 1.9, -22.7), (-9.0, 5.5, -22.7), (-9.0, 5.5, -29.0), (-9.0, y + 2.1, -29.6)], 0.12, 'AirlinerTeal', lados=8)
    pegadas(m, [(-12.6, -24.6), (-12.7, -21.5), (-12.9, -18.0), (-13.0, -15.6)], y, 'Mud')
    pilha(m, -20.7, y, -20.8, 90, 1.2, 1.0, 1.7, 36)
    balde(m, -12.4, y, -29.0, 'MetalPlate', 'Mud')
    s = Sala(o, de, 'hastes')
    k, m = s.k, s.m
    cavalete(m, 9.0, y, -27.4, 90, 5.4, 6)
    cavalete(m, 16.0, y, -23.0, 90, 3.4, 7)
    gaiola(m, [(-1.2, -31.95), (-1.2, -29.6), (-2.6, -29.6)], y, 2.4)
    s.par(cilindro_gas, 's', -2.4, 51, n=5)
    pilha(m, 20.8, y, -23.6, 90, 1.3, 1.1, 2.1, 38)
    laje_caida(m, 12.6, y, -17.6, 20, 2.4, 1.6, 1.1, 9)
    feixe_pendurado(k, 4.95, 3.6, -24.4)
    s = Sala(o, de, 'oficina')
    k, m = s.k, s.m
    jangada(m, 21.0, y, 7.4, 82)
    pilha(m, 35.4, y, 14.25, 0, 1.2, 1.0, 1.7, 40)
    for i in range(3): wheel_pilha(m, 32.9, y + i * 0.24, 14.5)
    pilha(m, 30.2, y, 15.4, 90, 1.2, 1.0, 1.3, 41)
    s = Sala(o, de, 'forca')
    k, m = s.k, s.m
    gaiola(m, [(33.6, -5.6), (33.6, -1.0)], y, 2.4)
    baterias(k, 31.4, y, 0.35, 180, 3.0, 3)
    baterias(k, 31.4, y, 1.25, 0, 3.0, 4)
    tanque_pe(k, 19.1, y, 1.2, 0.9, 3.4)
    tanque_pe(k, 21.4, y, 1.2, 0.9, 3.4)
    cano(k, [(19.1, y + 3.4, 1.2), (19.1, 5.0, 1.2), (24.1, 5.0, 1.2), (24.1, 5.0, -6.0)], 0.09, 'Hazard', lados=8)
    cano(k, [(21.4, y + 3.4, 1.2), (21.4, 4.99, 1.2)], 0.09, 'Hazard', lados=8)


def tanque_pe(k, x, y, z, r=0.9, h=3.2, cor='EyeWhite', faixa='HullRed'):
    k.rings([roda_de(q, y + v, 14, x, z) for q, v in ((r + 0.08, 0.0), (r + 0.08, 0.12), (r, 0.12), (r, h * 0.42), (r, h * 0.56), (r, h - 0.3), (r * 0.7, h - 0.08), (r * 0.2, h))], lambda i, s: 'ConcreteDark' if i < 2 else faixa if i == 3 else cor, (False, True), True)
    k.box((x, y + 0.8, z - r - 0.03), (0.44, 0.44, 0.1), 'MetalPlateDark', bevel=0.02)
    k.solid(k.m, [p for v in (y, y + h) for p in roda_de(r + 0.04, v, 8, x, z)])


def feixe_pendurado(k, x, y, z):
    pts = [(-3.0, -1.55), (3.2, 0.55)]
    for i in range(7):
        a, b = giro(i, 7, 0.17) if i else (0, 0)
        k.tube((x + a, y + pts[0][1] + b, z + pts[0][0]), (x + a, y + pts[1][1] + b, z + pts[1][0]), 0.066, None, 6, ('SteelGrayDark', 'Rust', 'SteelGrayDark')[i % 3])
    for t in (0.42, 0.66):
        p = Vector((x, y + pts[0][1] + (pts[1][1] - pts[0][1]) * t, z + pts[0][0] + (pts[1][0] - pts[0][0]) * t))
        k.path([p + Vector((0, -0.25, 0)), p + Vector((0.2, 0, 0)), Vector((x, y + 0.72, z)), p + Vector((-0.2, 0, 0)), p + Vector((0, -0.25, 0))], 0.02, 5, 'MetalDark')


def alto_(o, de):
    s = Sala(o, de, 'convivio')
    y, m = s.y, s.m
    for i, (x, z, r, c) in enumerate(((-24.4, 25.8, 90, 'ClothOlive'), (-22.4, 25.4, 84, 'ClothNavy'), (-18.2, 25.8, 10, 'ClothBrown'), (-17.0, 27.4, 4, 'ClothRed'))): colchao(m, x, y, z, r, c, i + 21)
    balde(m, -19.4, y, 23.0, 'ClothBlue')
    s = Sala(o, de, 'controle')
    y, m = s.y, s.m
    mesa_escritorio(-10.2, y, 13.0, 0, 71, itens=('papel', 'telefone', 'caneca'), cor='PlasterMint')
    cadeira(-10.0, y, 14.0, 170, 41, cor='LabTeal')
    mesa_escritorio(10.2, y, 13.0, 0, 72, itens=('papel', 'pasta', 'livro'), cor='PlasterMint')
    colchao(m, -11.3, y, 16.8, 90, 'ClothOlive', 31)


def baixo_(o, de):
    s = Sala(o, de, 'doca')
    y, k, m = s.y, s.k, s.m
    esteira(m, 17.0, y, 2.0, 90, 8.4, 3)
    for i, (x, z, h) in enumerate(((24.4, -2.9, 2.1), (24.4, 4.0, 2.1), (26.6, -7.6, 1.7), (20.2, 6.6, 1.7), (20.3, 8.0, 2.1))): pilha(m, x, y, z, 90, 1.25, 1.1, h, 60 + i, fita='ClothNavy')
    for i, (z, cor) in enumerate(((2.2, 'ClothRed'), (3.0, 'ClothNavy'), (3.8, 'ClothBrown'))): mala(31.3, y, z, 90 + (i % 2) * 4, i + 60, cor=cor)
    gaiola(m, [(16.02, -4.6), (18.9, -4.6)], y, 2.6)
    s = Sala(o, de, 'ventilacao')
    k, m = s.k, s.m
    coluna_duto(k, -16.4, y, 3.6, s.teto, 1.4, 1.1)
    coluna_duto(k, -11.0, y, -6.6, s.teto, 1.4, 1.1, 'x')
    filtros(m, -17.6, y, 6.4, 0, 4, 2.4, 3)
    grade_chao(k, m, -10.2, y, 4.4)
    pilha(m, -18.8, y, -4.0, 0, 1.2, 0.9, 1.3, 70)
    s = Sala(o, de, 'compressores')
    m = s.m
    for i, (x, z) in enumerate(((-8.6, 13.0), (-8.6, 14.4))): tanque_pe(s.k, x, y, z, 0.5, 2.3, ('HullRed', 'ClothBlue')[i], 'EyeWhite')
    pilha(m, -18.3, y, 12.6, 0, 1.2, 0.9, 1.3, 71)
    s = Sala(o, de, 'eletrica')
    m = s.m
    baterias(s.k, -2.6, y, 13.3, 0, 3.0, 9)
    s = Sala(o, de, 'arquivo')
    estante_tombada(s.m, -11.8, y, -15.0)
    s = Sala(o, de, 'laboratorio')
    y, m = s.y, s.m
    pilha(m, 9.9, y, -12.7, 0, 1.2, 0.9, 1.3, 74, fita='ClothNavy')
    balde(m, 5.0, y, -19.4)
    mesa_inox(m, 8.75, y, -20.3, 0, 0.7, 1.9)
    s = Sala(o, de, 'mapas')
    pilha(s.m, 19.2, y, -20.9, 0, 1.0, 0.9, 1.3, 75, fita='ClothNavy')


def grade_chao(k, m, x, y, z, w=1.6, d=1.2):
    k.face([(x - w / 2, y + 0.01, z - d / 2), (x - w / 2, y + 0.01, z + d / 2), (x + w / 2, y + 0.01, z + d / 2), (x + w / 2, y + 0.01, z - d / 2)], 'Black')
    for s in (-1, 1):
        k.box((x + s * w / 2, y + 0.02, z), (0.1, 0.04, d + 0.1), 'Hazard')
        k.box((x, y + 0.02, z + s * d / 2), (w - 0.1, 0.04, 0.1), 'Hazard')
    for i in range(9): k.box((x - w / 2 + 0.05 + (i + 0.5) * (w - 0.1) / 9, y + 0.024, z), (0.03, 0.026, d - 0.1), 'MetalPlate')
    tiras(m, x, y + 0.036, z, 0, w - 0.3, 10, 4, 0.85)


def estante_tombada(k, x, y, z):
    with k.frame(x, y + 0.03, z, 90, 0, 0):
        with k.frame(0, 0.42, 0, 0, 90):
            for sx in (-1, 1):
                for sz in (-1, 1): k.box((sx * 1.1, 0, sz * 0.4), (0.06, 2.6, 0.06), 'MetalPlateDark')
            for q in range(5): k.box((0, -1.2 + q * 0.6, 0), (2.14, 0.04, 0.84), 'MetalPlate')
    for dx, dz, g_, cor in ((-0.6, 1.62, 12, 'PlankLight'), (0.5, 1.7, 64, 'WoodLight')): k.box((x + dx, y + 0.09, z + dz), (0.66, 0.18, 0.42), cor, (g_, 0, 0))
    solido_caixa(k, x - 1.35, x + 1.35, y, y + 0.88, z - 1.15, z + 1.15)


def fundo_(o, de):
    s = Sala(o, de, 'bombas')
    y, k, m = s.y, s.k, s.m
    laje_caida(m, -26.4, y, 9.4, 210, 3.0, 2.2, 1.9, 11)
    laje_caida(m, -35.6, y, 0.6, 80, 2.6, 2.0, 1.6, 12)
    coletor(k, -25.6, y, -12.2, s.teto, 4)
    coletor(k, -25.6, y, 5.6, s.teto, 3, 90)
    barril(-27.8, y, -13.2, 20, 71, cor='Rust', simbolo='', deitado=True)
    barril(-25.4, y, -3.6, 70, 72, cor='ClothBlue', simbolo='', deitado=True)
    s = Sala(o, de, 'valvulas')
    coletor(s.k, -9.3, s.y, -18.0, s.teto, 4)
    balde(s.m, -3.0, s.y, -15.4, 'HullRed')
    s = Sala(o, de, 'mergulho')
    y = s.y
    camara_descompressao(s.k, s.g, 0.55, y, -15.95, 0, 0.95, 3.0)
    corneta(s.m, 8.2, y, -21.7, 330)
    capacete_chao(s.m, 2.4, y, -20.9, 10, 'EyeWhite')
    s = Sala(o, de, 'noite')
    y, m = s.y, s.m
    torno_y(m, [(0.3, y), (0.3, y + 0.04), (0.05, y + 0.08), (0.05, y + 0.7), (0.62, y + 0.72), (0.62, y + 0.76)], 'WoodDark', 14, -4.0, 18.6)
    m.solid(m.m, [p for h in (y, y + 0.76) for p in roda_de(0.62, h, 8, -4.0, 18.6)])
    for i, a in enumerate((20, 140, 265)):
        q = math.radians(a)
        cadeira(-4.0 + math.sin(q) * 0.95, y, 18.6 + math.cos(q) * 0.95, a + 180, i + 60, tipo='ripa', cor='WoodLight', caida=i == 1)
    rng = random.Random(6)
    for i in range(9): m.box((-4.0 + (i % 3 - 1) * 0.24 + rng.uniform(-0.04, 0.04), y + 0.763, 18.6 + (i // 3 - 1) * 0.24 + rng.uniform(-0.04, 0.04)), (0.06, 0.006, 0.09), rng.choice(('EyeWhite', 'Paper', 'HullRed')), (rng.uniform(0, 180), 0, 0))
    copo(m, -3.7, y + 0.76, 18.9, 'Hazard')
    riscos(m, -3.4, y + 2.1, 20.5, 180, 12, 'ClothBlack', 9)
    s = Sala(o, de, 'camera')
    pilha(s.m, 13.1, s.y, 12.6, 90, 1.1, 0.9, 1.3, 90)
    s = Sala(o, de, 'escada_f')
    pilha(s.m, 17.2, s3, 18.6, 90, 1.0, 0.8, 0.9, 91)
    c = de('poco')
    k, g = c.k, c.g
    for i in range(12):
        a = math.tau * i / 12
        p = lambda r, w: (math.sin(a) * r + math.cos(a) * w, s2 + 0.012, math.cos(a) * r - math.sin(a) * w)
        g.face([p(1.15, -0.045), p(1.75, -0.07), p(1.75, 0.07), p(1.15, 0.045)], 'GhostBlue')
    spot('luz', 0, s2 + 0.45, 0, 4, (8, 1.8, 0.8), 'GhostBlue')


clareia = {'BasaltDark': 'ConcreteDark', 'Mud': 'Dirt', 'Rust': 'Clay'}


def mancha(k, x, y, z, r, cor='BasaltDark', seed=1, alto=0.012):
    a, b, c = seed * 1.7, seed * 2.9, seed * 0.8
    n = 32
    raio = lambda t: r * (1 + 0.2 * math.sin(2 * t + a) + 0.12 * math.sin(3 * t + b) + 0.05 * math.sin(5 * t + c) + 0.03 * math.sin(9 * t + a * c))
    for q, h, tom_ in ((1.0, alto, clareia.get(cor, cor)), (0.74, alto + 0.007, cor)): k.face([(x + math.sin(math.tau * i / n) * raio(math.tau * i / n) * q, y + h, z + math.cos(math.tau * i / n) * raio(math.tau * i / n) * q) for i in range(n)], tom_)
    for i in range(3):
        t, d, g_ = seed * 2.1 + i * 1.33, r * (1.32 + 0.16 * math.sin(i * 2.7 + seed)), r * (0.05 + 0.03 * math.sin(i * 1.9))
        k.face([(x + math.sin(t) * d + math.sin(math.tau * q / 8) * g_, y + alto, z + math.cos(t) * d + math.cos(math.tau * q / 8) * g_) for q in range(8)], clareia.get(cor, cor))


def chao_(o, de):
    vagas = Vagas()

    def papeis_(nome, x, z, r, n, seed=1, cores=('Paper', 'Paper', 'EyeWhite', 'PlasterCream')):
        rng = random.Random(seed)
        s = Sala(o, de, nome)
        postos = []
        for _ in range(n * 6):
            if len(postos) >= n: break
            a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
            u, v = x + math.cos(a) * d, z + math.sin(a) * d
            if min(u - s.x0, s.x1 - u, v - s.z0, s.z1 - v) < 0.22 or any(math.hypot(u - p, v - q) < 0.42 for p, q in postos) or not vagas.livre(u, s.y + 0.06, v, 0.2): continue
            postos.append((u, v))
            g_ = math.radians(rng.uniform(0, 360))
            c_, s_ = math.cos(g_), math.sin(g_)
            s.k.face([(u + a_ * c_ - b_ * s_, s.y + 0.0225 + (0.018 if i == 2 else 0), v + a_ * s_ + b_ * c_) for i, (a_, b_) in enumerate(((-0.105, -0.148), (-0.105, 0.148), (0.105, 0.148), (0.105, -0.148)))], rng.choice(cores))
    for i, (nome, x, z, r, n) in enumerate((('administracao', 8.6, 22.8, 1.9, 13), ('seguranca', 8.4, 27.6, 1.6, 7), ('saguao', -2.6, 24.4, 2.2, 11), ('treinamento', 19.6, 24.0, 2.2, 10), ('radio', 19.4, 25.0, 2.3, 14), ('gerencia', 8.6, 24.6, 2.0, 11), ('controle', -2.0, 15.4, 2.4, 12), ('controle', 10.4, 14.8, 1.6, 7), ('corr_1', -6.4, 18.9, 2.0, 7), ('corr_n', 7.6, 18.9, 2.2, 8),
                                            ('arquivo', -11.8, -20.2, 2.4, 16), ('laboratorio', 4.4, -14.4, 2.2, 9), ('mapas', 17.6, -18.8, 1.9, 9), ('enfermaria', -20.6, 12.6, 1.8, 6), ('camera', 8.6, 11.8, 1.5, 9), ('noite', -5.4, 17.0, 1.3, 5), ('convivio', -19.0, 29.0, 1.6, 5))): papeis_(nome, x, z, r, n, i + 3)
    for nome, lista in (('lama', ((-8.4, -28.0, 1.2, 'Mud'), (-10.4, -24.7, 0.9, 'Mud'), (-13.0, -27.4, 0.8, 'Mud'))), ('oficina', ((25.3, 8.2, 0.8, 'BasaltDark'), (31.0, 8.7, 1.4, 'BasaltDark'), (27.6, 14.6, 0.7, 'BasaltDark'))), ('forca', ((24.0, -6.0, 0.9, 'BasaltDark'), (29.0, -7.6, 1.1, 'BasaltDark'), (20.2, 2.9, 0.6, 'BasaltDark'))),
                        ('hastes', ((16.4, -19.0, 0.9, 'BasaltDark'), (6.0, -18.4, 0.7, 'Rust'))), ('sonda', ((11.0, 8.4, 1.1, 'BasaltDark'), (-9.0, 4.0, 0.9, 'BasaltDark'), (2.0, 10.4, 0.8, 'Mud'))), ('doca', ((21.4, 1.4, 0.9, 'BasaltDark'), (26.6, 6.6, 0.8, 'BasaltDark'))),
                        ('ventilacao', ((-12.4, 1.4, 0.7, 'BasaltDark'),)), ('compressores', ((-14.4, 14.9, 1.0, 'BasaltDark'),)), ('cirurgia', ((-34.6, 11.2, 0.6, 'Rust'),)), ('ambulancia', ((-33.4, 0.4, 1.2, 'BasaltDark'), (-35.0, 3.4, 0.7, 'Rust'))), ('enfermaria', ((-24.4, 13.4, 0.5, 'Rust'),))):
        s = Sala(o, de, nome)
        for i, (x, z, r, cor) in enumerate(lista): mancha(s.m, x, s.y, z, r, cor, i + len(nome))
    k, y = de('hastes').k, t0
    for x in (10.3, 13.8): linha_guia(k, [(x, -31.8), (x, -19.4)], y, 'Hazard', 0.12)
    k = de('oficina').k
    linha_guia(k, [(28.0, 5.4), (28.0, 11.9), (35.2, 11.9), (35.2, 5.4)], y, 'Hazard', 0.12)
    linha_guia(k, [(18.9, 5.6), (18.9, 9.4), (23.2, 9.4)], y, 'EyeWhite', 0.1)
    k = de('forca').k
    linha_guia(k, [(18.6, -2.6), (33.0, -2.6)], y, 'Hazard', 0.12)
    k = de('doca').k
    linha_guia(k, [(19.2, -8.5), (19.2, -5.2)], s1, 'Hazard', 0.12)
    linha_guia(k, [(22.8, -8.5), (22.8, -3.4)], s1, 'Hazard', 0.12)
    for nome, x, z, r in (('corr1_n', 3.6, 10.6, 0.8), ('corr1_n', -14.8, 10.0, 0.7), ('ventilacao', -17.4, 7.6, 0.8), ('compressores', -12.4, 13.6, 0.7), ('corr1_s', -6.6, -10.5, 0.7), ('escada_f', 16.0, 20.6, 0.8)): poca(setor_da_poca[nome], x, z, r, s3 if nome == 'escada_f' else s1, round(abs(x)))


setor_da_poca = {'corr1_n': 'cabos', 'compressores': 'cabos', 'ventilacao': 'ventilacao', 'corr1_s': 'amostras', 'escada_f': 'fundo'}


def tudo(o, de):
    for f in (saguao_, treino_, refeicao, corredores_, cartazes, saude_, galpoes_, alto_, baixo_, fundo_, revisao): f(o, de)
    maresia(o, de)
    chao_(o, de)
