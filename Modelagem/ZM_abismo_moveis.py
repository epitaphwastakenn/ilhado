from ZM_abismo_pecas import *

mv = P.mv
P.alivia.__defaults__ = (0.018,)


def frente(p, pts, cor, em='k'):
    giro = sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(pts, pts[1:] + pts[:1]))
    f = p.face(pts if giro > 0 else pts[::-1], cor, em)
    f.normal_update()
    if f.normal.dot(p.m.to_3x3() @ Vector((0, 0, 1))) < 0: f.normal_flip()
    return f


def pedra_solta(p, rng, c, r, cor, achata=0.8):
    n = 6
    fase = rng.random() * math.tau
    linhas = []
    for q, h in ((0.55, -0.62), (0.98, -0.18), (0.88, 0.36), (0.42, 0.72)): linhas.append([(c[0] + math.cos(fase + math.tau * i / n) * r * q * rng.uniform(0.82, 1.14), c[1] + r * achata * h * rng.uniform(0.86, 1.12), c[2] + math.sin(fase + math.tau * i / n) * r * q * rng.uniform(0.82, 1.14)) for i in range(n)])
    p.aneis(linhas, cor)


def monte_pedras(p, rng, lx, lz, y, alto, n, cores, r=(0.1, 0.2), cristal=0.0, luz='LumeCyan'):
    m = 9
    anel = lambda q, h: [(math.cos(math.tau * (i + 0.5) / m) * lx * q * min(1.0, 1.0), y + h, math.sin(math.tau * (i + 0.5) / m) * lz * q) for i in range(m)]
    quadro = lambda q, h: [(max(-1, min(1, math.cos(math.tau * (i + 0.5) / m) * 1.35)) * lx * q, y + h, max(-1, min(1, math.sin(math.tau * (i + 0.5) / m) * 1.35)) * lz * q) for i in range(m)]
    p.aneis([quadro(1.0, -0.06), quadro(0.99, alto * 0.12), quadro(0.66, alto * 0.62), anel(0.3, alto * 0.86)], cores[-1], (False, True))
    for i in range(n):
        a, q = math.tau * (i * 0.618 + rng.uniform(-0.05, 0.05)), math.sqrt((i + 0.5) / n) * 0.86
        u, w = max(-1, min(1, math.cos(a) * 1.25)) * lx * q, max(-1, min(1, math.sin(a) * 1.25)) * lz * q
        t = rng.uniform(*r)
        u, w = max(-lx + t * 0.9, min(lx - t * 0.9, u)), max(-lz + t * 0.9, min(lz - t * 0.9, w))
        h = alto * max(0.12, 0.9 - 0.75 * q)
        pedra_solta(p, rng, (u, y + h + t * 0.12, w), t, cores[i % len(cores)])
        if rng.random() < cristal: p.torno([(t * 0.16, 0), (t * 0.24, t * 0.7), (0.003, t * 1.25)], luz, 5, (u + t * 0.3, y + h + t * 0.4, w), em='g', tampas=(False, False), liso=False)


@peca
def maquina_lanche(p, rng, cor='HullRed', caida=False, acesa=False):
    w, d, h = 0.92, 0.8, 1.85
    f = d / 2
    escuro = mv.tom(cor)
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.035, 0), (0.035, 0.02), (0.018, 0.024), (0.018, 0.07)], 'MetalDark', 7, (sx * 0.36, 0, sz * 0.3), liso=False)
    p.bloco(-w / 2, 0.06, -f, w / 2, h, f - 0.26, cor, 0.02)
    p.bloco(-w / 2, 0.06, f - 0.265, -w / 2 + 0.05, h, f - 0.02, cor, 0.012)
    p.bloco(w / 2 - 0.27, 0.06, f - 0.265, w / 2, h, f - 0.02, cor, 0.016)
    p.bloco(-w / 2 + 0.048, 0.06, f - 0.265, w / 2 - 0.268, 0.42, f - 0.02, cor, 0.012)
    p.bloco(-w / 2 + 0.048, h - 0.24, f - 0.265, w / 2 - 0.268, h, f - 0.02, cor, 0.012)
    p.bloco(-w / 2 + 0.05, 0.42, f - 0.262, w / 2 - 0.27, h - 0.24, f - 0.254, 'LabWhite' if acesa else 'CharLens')
    x0, x1 = -w / 2 + 0.05, w / 2 - 0.27
    produtos = (('HullRed', 'lata'), ('ClothBlue', 'lata'), ('ClothYellow', 'saco'), ('JumpOrange', 'saco'), ('ClothGreen', 'barra'), ('PlasterPeach', 'barra'), ('LabTeal', 'garrafa'), ('ScorpionDark', 'garrafa'))
    for i in range(4):
        y = 0.445 + i * 0.29
        p.bloco(x0, y - 0.012, f - 0.255, x1, y + 0.004, f - 0.075, 'MetalPlate')
        p.bloco(x0, y - 0.022, f - 0.077, x1, y + 0.012, f - 0.064, 'MetalLight')
        for j in range(4):
            x = x0 + 0.075 + j * (x1 - x0 - 0.15) / 3
            p.bloco(x - 0.026, y - 0.015, f - 0.065, x + 0.026, y + 0.007, f - 0.0605, 'Paper')
            c, tipo = produtos[(i * 2 + (j > 1) + rng.randrange(2) * 4) % 8]
            resto = rng.choice((0, 1, 2, 2))
            p.aneis([[(x + math.cos(k * 1.57) * 0.05 + a * 0.004, y + 0.058 + math.sin(k * 1.57) * 0.05 + c, f - 0.235 + k * 0.02) for a, c in ((-1, 0), (1, 0), (0, 0.006))] for k in range(8)], 'MetalLight')
            for k in range(resto):
                z = f - 0.115 - k * 0.075
                if tipo == 'lata': p.torno([(0.03, 0), (0.034, 0.012), (0.034, 0.1), (0.028, 0.115)], c, 8, (x, y + 0.005, z), liso=True)
                elif tipo == 'garrafa': p.torno([(0.032, 0), (0.032, 0.11), (0.013, 0.155), (0.013, 0.175)], c, 8, (x, y + 0.005, z))
                elif tipo == 'saco': p.aneis([[(x + u * a, y + 0.006 + hh, z + v * b) for u, v in ((-1, -0.4), (0, -1), (1, -0.4), (1, 0.4), (0, 1), (-1, 0.4))] for a, b, hh in ((0.045, 0.004, 0), (0.05, 0.024, 0.045), (0.049, 0.022, 0.1), (0.045, 0.003, 0.15))], c)
                else: p.bloco(x - 0.026, y + 0.006, z - 0.012, x + 0.026, y + 0.13, z + 0.012, c, 0.006)
    p.bloco(x0, 0.42, f - 0.062, x0 + 0.022, h - 0.24, f - 0.03, 'MetalDark')
    p.bloco(x1 - 0.022, 0.42, f - 0.062, x1, h - 0.24, f - 0.03, 'MetalDark')
    p.bloco(x0 + 0.02, h - 0.265, f - 0.062, x1 - 0.02, h - 0.24, f - 0.03, 'MetalDark')
    p.bloco(x0 + 0.02, 0.42, f - 0.062, x1 - 0.02, 0.442, f - 0.03, 'MetalDark')
    p.bloco(x0 + 0.02, 0.44, f - 0.05, x1 - 0.02, h - 0.262, f - 0.044, 'Glass', em='v')
    p.bloco(-w / 2 + 0.03, h - 0.215, f - 0.024, w / 2 - 0.03, h - 0.03, f + 0.004, 'EyeWhite', 0.008, em='g' if acesa else 'k')
    p.texto('LANCHES', (0, h - 0.122, f + 0.0095), 0.11, 'HullRed' if cor != 'HullRed' else 'ClothNavy', largura=0.74)
    p.bloco(x0 + 0.06, 0.13, f - 0.024, x1 - 0.06, 0.35, f - 0.004, 'MetalDark', 0.008)
    with p.frame(0, 0.33, f - 0.002, 0, -9): p.bloco(x0 + 0.09, -0.17, -0.006, x1 - 0.09, 0, 0.008, 'CharLens', 0.004)
    p.bloco(x0 + 0.16, 0.175, f + 0.022, x1 - 0.16, 0.192, f + 0.034, 'MetalLight', 0.004)
    cx = (x1 + w / 2) / 2
    p.bloco(x1 + 0.03, 0.62, f - 0.024, w / 2 - 0.03, 1.56, f - 0.008, escuro, 0.006)
    p.bloco(cx - 0.075, 1.4, f - 0.012, cx + 0.075, 1.5, f + 0.002, 'Black', 0.004)
    p.texto('2,50', (cx, 1.45, f + 0.0075), 0.05, 'ToxicGlow' if acesa else 'OliveDark', em='g' if acesa else 'k')
    for i in range(12): p.bloco(cx - 0.065 + (i % 3) * 0.05, 1.31 - (i // 3) * 0.046, f - 0.012, cx - 0.031 + (i % 3) * 0.05, 1.342 - (i // 3) * 0.046, f + 0.0, 'EyeWhite')
    p.bloco(cx - 0.05, 1.03, f - 0.012, cx + 0.05, 1.1, f + 0.004, 'MetalLight', 0.004)
    p.bloco(cx - 0.004, 1.042, f + 0.002, cx + 0.004, 1.088, f + 0.0095, 'Black')
    p.bloco(cx - 0.06, 0.88, f - 0.012, cx + 0.06, 0.96, f + 0.006, 'MetalDark', 0.004)
    p.bloco(cx - 0.045, 0.912, f + 0.003, cx + 0.045, 0.926, f + 0.0115, 'Black')
    p.bloco(cx - 0.045, 0.68, f - 0.012, cx + 0.045, 0.78, f + 0.004, 'MetalLight', 0.005)
    p.bloco(cx - 0.032, 0.692, f + 0.002, cx + 0.032, 0.755, f + 0.0095, 'Black')
    p.torno([(0.018, 0), (0.018, 0.012), (0.012, 0.016)], 'MetalLight', 8, (cx + 0.055, 1.2 - 0.62, f - 0.022), 'z', liso=False)
    for y in (0.5, 0.56): p.bloco(-w / 2 - 0.008, y + 0.6, -0.2, -w / 2 + 0.004, y + 0.62, 0.05, 'MetalDark')
    p.bloco(-w / 2 + 0.1, h - 0.004, -f + 0.1, w / 2 - 0.1, h + 0.02, f - 0.34, 'MetalDark', 0.008)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    if acesa: p.luz(-0.1, 1.05, f + 0.35, 'EyeWhite', 3.2, 0.9)
    p.soltos = True
    if caida: p.tomba(0, 90, 0)


@peca
def bebedouro(p, rng, vazio=True):
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.02, 0), (0.016, 0.035)], 'Rubber', 6, (sx * 0.12, 0, sz * 0.11), liso=False)
    p.bloco(-0.16, 0.03, -0.16, 0.16, 0.6, 0.14, 'EyeWhite', 0.018)
    p.bloco(-0.16, 0.598, -0.16, 0.16, 0.94, 0.03, 'EyeWhite', 0.012)
    p.bloco(-0.16, 0.88, 0.02, 0.16, 0.965, 0.15, 'EyeWhite', 0.016)
    for s in (-1, 1): p.bloco(s * 0.146 - 0.014, 0.59, 0.02, s * 0.146 + 0.014, 0.89, 0.135, 'EyeWhite', 0.008)
    p.bloco(-0.134, 0.6, 0.026, 0.134, 0.885, 0.034, 'PlasterSky')
    p.bloco(-0.125, 0.592, 0.03, 0.125, 0.618, 0.165, 'SteelGrayDark', 0.007)
    for i in range(5): p.bloco(-0.105 + i * 0.045, 0.616, 0.045, -0.075 + i * 0.045, 0.6235, 0.15, 'MetalLight')
    for s, c in ((-1, 'ClothBlue'), (1, 'HullRed')):
        x = s * 0.062
        p.cano([(x, 0.825, 0.03), (x, 0.825, 0.085), (x, 0.775, 0.094)], 0.012, 'MetalLight', 6, 0.015)
        p.torno([(0.018, 0.028), (0.018, 0.05)], 'MetalLight', 8, (x, 0.825, 0), 'z', liso=False)
        p.bloco(x - 0.021, 0.838, 0.062, x + 0.021, 0.853, 0.108, c, 0.005)
        p.disco((x, 0.925, 0.156), 0.017, c, 9)
    p.bloco(-0.118, 0.1, 0.136, 0.118, 0.54, 0.148, 'LabWhite', 0.005)
    p.bloco(0.078, 0.36, 0.146, 0.094, 0.46, 0.162, 'SteelGrayLight', 0.004)
    for i in range(4): p.bloco(-0.085, 0.14 + i * 0.024, 0.146, 0.04, 0.151 + i * 0.024, 0.154, 'SteelGrayLight')
    for i in range(3): p.torno([(0.03, 0), (0.034, 0.062)], 'EyeWhite', 9, (0.196, 0.66 + i * 0.024, -0.05), tampas=(False, True))
    p.cano([(0.196, 0.6, -0.05), (0.196, 0.88, -0.05)], 0.041, 'Glass', 9, tampas=(True, False), em='v')
    p.bloco(0.155, 0.62, -0.08, 0.2, 0.65, -0.02, 'SteelGrayLight', 0.004)
    p.torno([(0.1, 0.96), (0.112, 0.972), (0.112, 0.99), (0.075, 1.0)], 'EyeWhite', 12, (0, 0, -0.02), liso=False)
    linhas = [(0.045, 0.985), (0.05, 1.03), (0.115, 1.065), (0.138, 1.1), (0.138, 1.15), (0.128, 1.165), (0.128, 1.185), (0.138, 1.2), (0.138, 1.255), (0.128, 1.27), (0.128, 1.29), (0.138, 1.305), (0.138, 1.355), (0.115, 1.385), (0.03, 1.392)]
    p.torno(linhas, 'PlasterSky', 14, (0, 0, -0.02))
    p.torno([(0.139, 1.205), (0.1425, 1.21), (0.1425, 1.248), (0.139, 1.252)], 'ClothBlue', 14, (0, 0, -0.02), tampas=(False, False))
    p.solido(-0.16, 0, -0.16, 0.16, 1.38, 0.15)
    p.soltos = True


@peca
def quadro_mapa(p, rng, w=2.6, h=1.2):
    b = min(0.075, w * 0.035)
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.045, 'MetalPlateDark', 0.01)
    for x0, y0, x1, y1 in ((-w / 2, -h / 2, w / 2, -h / 2 + b), (-w / 2, h / 2 - b, w / 2, h / 2), (-w / 2, -h / 2 + b, -w / 2 + b, h / 2 - b), (w / 2 - b, -h / 2 + b, w / 2, h / 2 - b)): p.bloco(x0, y0, 0.04, x1, y1, 0.078, 'SteelGrayDark', 0.012)
    for sx in (-1, 1):
        for sy in (-1, 1): p.torno([(0.016, 0), (0.016, 0.004), (0.01, 0.007)], 'MetalLight', 6, (sx * (w / 2 - b / 2), sy * (h / 2 - b / 2), 0.078), 'z', (False, True), liso=False)
    W, H, faixa = w - 2 * b, h - 2 * b, 0.085 * h
    p.bloco(-W / 2, -H / 2, 0.044, W / 2, H / 2, 0.049, 'CharLens')
    z = 0.054
    X, Y = lambda f: W / 2 - f * W, lambda f: -H / 2 + faixa + (H - faixa) * f

    def moldura(x0, x1, y0, y1, cor, titulo_):
        a, c, e, g = X(x0), X(x1), Y(y0), Y(y1)
        t = 0.012
        for q in ((c, e, a, e + t), (c, g - t, a, g), (c, e + t, c + t, g - t), (a - t, e + t, a, g - t)): p.bloco(q[0], q[1], z - 0.003, q[2], q[3], z + 0.003, cor, em='g')
        alto = min(0.045 * h, 0.042)
        p.texto(titulo_, ((a + c) / 2, g - t - alto * 1.05, z), alto, cor, 'g', largura=(a - c) - 0.05)
        return a - 0.03, c + 0.03, e + 0.03, g - t - alto * 2.1
    a, c, e, g = moldura(0.335, 0.665, 0.04, 0.96, 'CoreBlue', 'NÚCLEO')
    r = min((a - c) / 2, (g - e) / 2) * 0.96
    cx, cy = (a + c) / 2, (e + g) / 2
    for q0, q1, cor, em_ in ((0.94, 1.0, 'CoreBlue', 'g'), (0.6, 0.64, 'LabTeal', 'k'), (0.0, 0.3, 'LumeCyan', 'g')):
        if q0 == 0: p.disco((cx, cy, z + 0.004), r * q1, cor, 14, em_)
        else: p.torno([(r * q1, z - 0.001), (r * q1, z + 0.003), (r * q0, z + 0.003), (r * q0, z - 0.001)], cor, 20, (cx, cy, 0), 'z', (False, False), em_, liso=False)
    for i in range(4):
        t = math.tau * i / 4 + math.pi / 4
        p.barra((cx + math.cos(t) * r * 0.36, cy + math.sin(t) * r * 0.36, z), (cx + math.cos(t) * r * 0.92, cy + math.sin(t) * r * 0.92, z), 0.008, 0.006, 'LabTeal')
    p.disco((cx + r * 0.42, cy + r * 0.5, z + 0.0045), r * 0.07, 'NadirRed', 8, 'g')
    for (x0, x1, y0, y1), cor, nome, tipo in (((0.02, 0.32, 0.52, 0.96), 'Hazard', 'BOMBAS', 'barras'), ((0.02, 0.32, 0.04, 0.48), 'JumpOrange', 'PRESSÃO', 'linha'), ((0.68, 0.98, 0.52, 0.96), 'LabTeal', 'NÍVEL', 'niveis'), ((0.68, 0.98, 0.04, 0.48), 'JumpOrange', 'ALARME', 'luzes')):
        a, c, e, g = moldura(x0, x1, y0, y1, cor, nome)
        L, A = a - c, g - e
        if tipo == 'barras':
            for i in range(5):
                f = (0.9, 0.55, 0.72, 0.3, 0.82)[i]
                p.bloco(a - L * (i + 0.85) / 5, e, z - 0.002, a - L * (i + 0.15) / 5, e + A * f, z + 0.003, 'NadirRed' if f > 0.85 else cor, em='g')
        elif tipo == 'linha':
            pts = [(a - L * i / 8, e + A * (0.3, 0.42, 0.36, 0.6, 0.5, 0.85, 0.44, 0.52, 0.4)[i]) for i in range(9)]
            for q0, q1 in zip(pts, pts[1:]): p.barra((q0[0], q0[1], z), (q1[0], q1[1], z), 0.014, 0.006, 'LumeWhite', em='g')
            p.bloco(c, e - 0.004, z - 0.002, a, e + 0.004, z + 0.002, cor)
        elif tipo == 'niveis':
            for i in range(3):
                y0_ = e + A * (2 - i) / 3 + A * 0.05
                p.bloco(c, y0_, z - 0.003, a, y0_ + A * 0.2, z + 0.001, 'MechaGray')
                p.bloco(a - L * (0.85, 0.5, 0.2)[i], y0_ + A * 0.03, z, a, y0_ + A * 0.17, z + 0.0055, ('LumeCyan', 'LumeCyan', 'NadirRed')[i], em='g')
        else:
            for i in range(6):
                x, y = a - L * ((i % 3) + 0.5) / 3, e + A * (0.74 if i < 3 else 0.26)
                p.torno([(min(L, A) * 0.13, 0), (min(L, A) * 0.13, 0.008), (min(L, A) * 0.08, 0.013)], ('NadirRed', 'Hazard', 'ToxicGlow')[i % 3], 9, (x, y, z - 0.002), 'z', (False, True), 'g' if i % 4 != 1 else 'k', liso=False)
    n = max(8, int(W / 0.11))
    for i in range(n):
        x = -W / 2 + W * (i + 0.5) / n
        p.bloco(x - 0.026, -H / 2 + faixa * 0.2, 0.046, x + 0.026, -H / 2 + faixa * 0.72, 0.061, ('Red', 'Hazard', 'ToxicGlow', 'EyeWhite')[(i * 5) % 4], 0.004, em='g' if i % 4 else 'k')
    p.soltos = True


vagonete_velha = catalogo['vagonete'].desenha


@peca
def vagonete(p, rng, cor='MechaYellow', carga=None, bitola=0.6, tombado=False):
    vagonete_velha(p, rng, cor, None, bitola, False)
    base = 0.38
    for sz in (-1, 1):
        p.cano([(0, 0.3, sz * 0.8), (0, 0.3, sz * 0.9), (0, 0.23, sz * 0.93), (0, 0.2, sz * 0.86)], 0.018, 'MetalLight', 5)
        for sx in (-1, 1): p.torno([(0.018, 0), (0.012, 0.009)], 'MetalLight', 5, (sx * 0.24, 0.34, sz * 0.753 if sz > 0 else -0.762), 'z', (False, True), liso=False)
        p.cano([(-0.2, base + 0.44, sz * 0.735), (-0.2, base + 0.47, sz * 0.8), (0.2, base + 0.47, sz * 0.8), (0.2, base + 0.44, sz * 0.735)], 0.014, 'MetalLight', 5)
    for sx in (-1, 1):
        for z in (-0.21, 0.21):
            p.barra((sx * 0.35, base - 0.03, z), (sx * 0.4, base + 0.17, z), 0.05, 0.04, 'MetalDark')
        p.torno([(0.05, -0.02), (0.05, 0.02)] if sx > 0 else [(0.05, -0.02), (0.05, 0.02)], 'MetalDark', 8, (sx * 0.38, base + 0.06, 0), 'x', liso=False)
        for z in (-0.42, 0.0, 0.42):
            for y in (0.27, 0.54): p.torno([(0.016, 0), (0.01, 0.01)] if sx > 0 else [(0.01, -0.01), (0.016, 0)], 'MetalLight', 5, (sx * (0.472 + 0.05 * (y - 0.22) / 0.38 + 0.0), base + y, z), 'x', (sx < 0, sx > 0), liso=False)
    cores = {'terra': ('Mud', 'Dirt', 'BarkDark'), 'cristal': ('SlateRock', 'SlateDark', 'Basalt')}.get(carga, ('BasaltLight', 'SlateRock', 'Basalt', 'BasaltDark'))
    cheia = carga is not None
    monte_pedras(p, rng, 0.4 if cheia else 0.29, 0.62 if cheia else 0.5, base + (0.44 if cheia else 0.1), 0.28 if cheia else 0.13, 13 if cheia else 9, cores, (0.09, 0.15) if cheia else (0.055, 0.11), 0.5 if carga == 'cristal' else 0.22)
    p.soltos = True
    if tombado: p.tomba(0, 0, 96)


@peca
def banco_espera(p, rng, n=4, cor='JumpOrange', w=0.56):
    total = n * w
    p.bloco(-total / 2, 0.325, -0.075, total / 2, 0.385, 0.005, 'MetalDark', 0.012)
    for s in (-1, 1):
        x = s * (total / 2 - 0.35)
        p.barra((x, 0.03, 0.2), (x, 0.34, -0.02), 0.05, 0.035, 'MetalDark', 0.008)
        p.barra((x, 0.03, -0.24), (x, 0.34, -0.05), 0.05, 0.035, 'MetalDark', 0.008)
        p.bloco(x - 0.032, 0.012, -0.3, x + 0.032, 0.045, 0.28, 'MetalDark', 0.01)
        for z in (-0.27, 0.25): p.torno([(0.032, 0), (0.026, 0.015)], 'Rubber', 7, (x, 0, z), liso=False)
    for i in range(n):
        x = (i - (n - 1) / 2) * w
        linhas = []
        for z, y in ((0.285, 0.415), (0.255, 0.445), (-0.11, 0.435), (-0.21, 0.5), (-0.3, 0.88)): linhas.append([(x + u * (w / 2 - 0.028), y + 0.03 * abs(u) ** 2 * (1 if z > -0.2 else 0.2), z + (0.03 * abs(u) ** 2 if z < -0.2 else 0)) for u in (-1, 0, 1)])
        p.folha(linhas, cor, 0.022, avesso=mv.tom(cor))
        p.bloco(x - 0.1, 0.38, -0.085, x + 0.1, 0.42, 0.055, 'MetalDark')
        p.barra((x, 0.39, -0.1), (x, 0.43, -0.285), 0.06, 0.02, 'MetalDark')
        p.barra((x, 0.42, -0.275), (x, 0.66, -0.31), 0.06, 0.018, 'MetalDark')
    for i in range(n + 1):
        x = (i - n / 2) * w
        if i in (0, n) or i % 2 == 0:
            p.cano([(x, 0.37, -0.05), (x, 0.52, -0.2), (x, 0.625, -0.17), (x, 0.635, 0.16)], 0.016, 'MetalLight', 5, 0.03)
            p.bloco(x - 0.026, 0.632, -0.12, x + 0.026, 0.66, 0.19, 'Black', 0.009)
    p.casco([(s * total / 2, y, z) for s in (-1, 1) for y, z in ((0, 0.26), (0, -0.28), (0.45, 0.26), (0.88, -0.3), (0.5, -0.12))])
    p.soltos = True


@peca
def lixeira(p, rng, cor='SteelGrayDark', caida=False, r=0.19, h=0.5):
    p.pilha.append(p.pilha[-1] @ Matrix.Diagonal((r / 0.21, h / 0.6, r / 0.21, 1)))
    p.torno([(0.17, 0), (0.18, 0.012), (0.18, 0.04), (0.175, 0.05), (0.21, 0.56), (0.225, 0.565), (0.225, 0.6), (0.2, 0.6), (0.17, 0.12)], cor, 14, liso=False)
    p.torno([(0.228, 0.57), (0.236, 0.585), (0.232, 0.612), (0.205, 0.616), (0.198, 0.5)], 'EyeWhite', 14, tampas=(False, False), liso=False)
    for a in (0.6, 2.5, 4.4): p.aneis([[(math.cos(a + u) * 0.232, 0.585 + v * 0.02, math.sin(a + u) * 0.232) for u, v in ((-0.12, 1), (0.12, 1), (0.06, -4), (-0.06, -4))], [(math.cos(a + u) * 0.24, 0.585 + v * 0.02, math.sin(a + u) * 0.24) for u, v in ((-0.1, 1), (0.1, 1), (0.05, -3.4), (-0.05, -3.4))]], 'EyeWhite')
    for i in range(6):
        a = i * 2.4
        pedra_solta(p, rng, (math.cos(a) * 0.09, 0.55 + 0.02 * (i % 3), math.sin(a) * 0.09), 0.065, ('Paper', 'EyeWhite', 'KhakiLight')[i % 3])
    p.torno([(0.03, 0), (0.036, 0.1)], 'HullRed', 8, (0.04, 0.56, -0.05), tampas=(True, True))
    p.casco([(math.cos(math.tau * i / 8) * 0.22, y, math.sin(math.tau * i / 8) * 0.22) for i in range(8) for y in (0, 0.6)])
    p.pilha.pop()
    if caida: p.tomba(0, 90, 0)
    p.soltos = True


@peca
def coifa(p, rng, w=2.0, d=0.95, alto=0.9):
    h = alto
    q = lambda a, b, y, o=0.0: [(-a, y, -b + o), (a, y, -b + o), (a, y, b + o), (-a, y, b + o)]
    a, b = w / 2, d / 2
    p.aneis([q(a - 0.03, b - 0.03, 0.03), q(a - 0.03, b - 0.03, 0.0), q(a, b, 0.0), q(a, b, 0.14), q(a - 0.015, b - 0.015, 0.155), q(0.36, 0.21, h * 0.58, -0.2), q(0.36, 0.21, h, -0.2)], lambda i, s: 'MetalLight' if i in (1, 2) else 'SteelGrayLight', (True, True))
    for i in range(3):
        x = -a + w * (i + 0.5) / 3
        p.bloco(x - w / 6 + 0.04, 0.005, -b + 0.07, x + w / 6 - 0.04, 0.026, b - 0.07, 'SteelGrayDark')
        for j in range(5): p.bloco(x - w / 6 + 0.06, -0.004, -b + 0.12 + j * (d - 0.24) / 4 - 0.018, x + w / 6 - 0.06, 0.007, -b + 0.12 + j * (d - 0.24) / 4 + 0.018, 'MetalLight')
    p.cano([(-a - 0.0, 0.07, b + 0.018), (a, 0.07, b + 0.018)], 0.012, 'MetalLight', 6)
    for i in range(4): p.bloco(a - 0.42 + i * 0.075, 0.045, b - 0.003, a - 0.375 + i * 0.075, 0.095, b + 0.008, ('HullRed', 'Black', 'Black', 'EyeWhite')[i], 0.003)
    p.bloco(-0.37, h * 0.58, -0.42, 0.37, h * 0.58 + 0.035, 0.02, 'MetalLight')
    p.soltos = True



@peca
def foco_cirurgico(p, rng, alto=0.95, aceso=True):
    p.torno([(0.1, 0.0), (0.1, -0.02), (0.075, -0.045), (0.036, -0.055), (0.036, -alto + 0.42), (0.055, -alto + 0.41), (0.055, -alto + 0.33), (0.03, -alto + 0.32)], 'EyeWhite', 12, liso=False)
    p.cano([(0, -alto + 0.37, 0), (0.28, -alto + 0.37, 0), (0.28, -alto + 0.16, 0)], 0.024, 'MetalLight', 8, 0.08)
    with p.frame(0.28, -alto, 0, 0, 10):
        p.torno([(0.045, 0.17), (0.07, 0.15), (0.075, 0.1), (0.2, 0.075), (0.3, 0.02), (0.315, 0.0), (0.315, -0.022), (0.3, -0.03), (0.29, -0.012), (0.27, -0.002)], lambda i, s: 'SteelGrayLight' if i in (0, 5, 6, 7) else 'EyeWhite', 18, tampas=(True, True))
        for i in range(7):
            a, q = math.tau * i / 6, 0.0 if i == 6 else 0.175
            c = (math.cos(a) * q, 0, math.sin(a) * q)
            p.torno([(0.068, -0.001), (0.068, -0.012), (0.056, -0.014)], 'MetalLight', 10, c, tampas=(False, False), liso=False)
            p.torno([(0.057, -0.004), (0.05, -0.011)], 'Flash' if aceso else 'EyeWhite', 10, c, em='g' if aceso else 'k', tampas=(False, True), liso=False)
        for g in (-1, 1): p.cano([(g * 0.29, 0.015, -0.08), (g * 0.37, 0.0, -0.06), (g * 0.37, 0.0, 0.06), (g * 0.29, 0.015, 0.08)], 0.012, 'MetalLight', 5, 0.03)
        p.torno([(0.02, -0.012), (0.024, -0.05), (0.02, -0.12), (0.012, -0.126)], 'SteelGrayDark', 8, (0.0, 0, 0.0))
    if aceso: p.luz(0.28, -alto - 0.25, 0, 'Flash', 6, 1.9, 0.12, 2)
    p.soltos = True


@peca
def relogio(p, rng, r=0.19, cor='EyeWhite', aro='ClothBlack'):
    p.torno([(r * 0.96, 0), (r, 0.012), (r, 0.042), (r * 0.965, 0.054), (r * 0.9, 0.05), (r * 0.895, 0.02)], aro, 18, eixo='z', liso=False)
    p.disco((0, 0, 0.028), r * 0.9, cor, 18)
    for i in range(12):
        a = math.radians(30 * i)
        q0, q1, g = r * (0.62 if i % 3 == 0 else 0.73), r * 0.82, r * (0.042 if i % 3 == 0 else 0.022)
        c_, s_ = math.cos(a), math.sin(a)
        frente(p, [(c_ * q0 + s_ * g, s_ * q0 - c_ * g, 0.0335), (c_ * q1 + s_ * g, s_ * q1 - c_ * g, 0.0335), (c_ * q1 - s_ * g, s_ * q1 + c_ * g, 0.0335), (c_ * q0 - s_ * g, s_ * q0 + c_ * g, 0.0335)], 'Black')
    for grau, comp, larg, z in ((90 - 96, 0.48, 0.095, 0.0385), (90 - 72, 0.72, 0.062, 0.0445)):
        a = math.radians(180 - grau)
        p.barra((-math.cos(a) * r * 0.14, -math.sin(a) * r * 0.14, z), (math.cos(a) * r * comp, math.sin(a) * r * comp, z), 0.004, larg * r, 'Black')
    p.torno([(r * 0.06, 0.03), (r * 0.06, 0.05), (r * 0.03, 0.054)], 'HullRed', 8, eixo='z', liso=False)


for nome_ in ('relogio', 'maquina_lanche', 'bebedouro', 'quadro_mapa', 'vagonete', 'banco_espera', 'lixeira', 'coifa', 'foco_cirurgico'): setattr(P, nome_, catalogo[nome_])
nobres.update({'maquina_lanche', 'quadro_mapa', 'corte_caverna', 'sinoptico', 'faixa_festa', 'esteira', 'britador'})
P.inteiras.update({'relogio', 'maquina_lanche', 'bebedouro', 'quadro_mapa', 'vagonete', 'banco_espera', 'lixeira', 'coifa', 'foco_cirurgico'})
