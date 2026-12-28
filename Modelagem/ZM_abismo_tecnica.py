from ZM_abismo_moveis import *

cores_lume = {'azul': 'LumeCyan', 'fundo': 'LumeBlue', 'vermelho': 'NadirRed', 'vazio': None}


def para_frente(p, pts, cor, em='k', normal=(0, 0, 1)):
    f = p.face(pts, cor, em)
    f.normal_update()
    if f.normal.dot(p.m.to_3x3() @ Vector(normal)) < 0: f.normal_flip()
    return f


def arco_plano(p, cx, cy, z, r0, r1, a0, a1, cor, n=10, em='k'):
    for i in range(n):
        t0, t1 = math.radians(a0 + (a1 - a0) * i / n), math.radians(a0 + (a1 - a0) * (i + 1) / n)
        pts = [(cx + math.cos(t0) * r1, cy + math.sin(t0) * r1, z), (cx + math.cos(t1) * r1, cy + math.sin(t1) * r1, z)]
        pts += [(cx + math.cos(t1) * r0, cy + math.sin(t1) * r0, z), (cx + math.cos(t0) * r0, cy + math.sin(t0) * r0, z)] if r0 > 0 else [(cx, cy, z)]
        para_frente(p, pts, cor, em)


@peca
def mostrador_elevador(p, rng, r=1.7):
    n = 18
    pol = [(math.cos(math.pi * i / n) * r * 1.12, math.sin(math.pi * i / n) * r * 1.12) for i in range(n + 1)] + [(-r * 1.12, -r * 0.24), (r * 1.12, -r * 0.24)]
    p.prisma(pol, 'z', 0.0, 0.07, 'PlankDark')
    arco_plano(p, 0, 0, 0.0765, r * 1.0, r * 1.08, 0, 180, 'AgedGold', n)
    arco_plano(p, 0, 0, 0.0765, 0.0, r * 0.98, 0, 180, 'CastleStoneLight', n)
    for i in range(13):
        a = math.pi * i / 12
        c, s = math.cos(a), math.sin(a)
        q0, q1, g = r * (0.76 if i % 3 == 0 else 0.84), r * 0.94, 0.022 if i % 3 == 0 else 0.011
        para_frente(p, [(c * q0 - s * g, s * q0 + c * g, 0.083), (c * q0 + s * g, s * q0 - c * g, 0.083), (c * q1 + s * g, s * q1 - c * g, 0.083), (c * q1 - s * g, s * q1 + c * g, 0.083)], 'CharLeatherDark')
    a = math.radians(4)
    p.barra((-math.cos(a) * r * 0.12, -math.sin(a) * r * 0.12, 0.105), (math.cos(a) * r * 0.86, math.sin(a) * r * 0.86, 0.105), 0.02, 0.07, 'HullRed')
    p.torno([(0.13, 0.07), (0.13, 0.125), (0.05, 0.15)], 'AgedGold', 12, (0, 0, 0), 'z')
    p.texto('NADIR', (r * 0.66, -r * 0.12, 0.0765), r * 0.13, 'AgedGold')
    p.texto('INSTITUTO', (-r * 0.6, -r * 0.12, 0.0765), r * 0.13, 'AgedGold')
    p.texto('ELEVADOR 1', (0, r * 0.5, 0.083), r * 0.11, 'CharLeatherDark')
    p.texto('SUBIDA 38 MIN', (0, r * 0.32, 0.083), r * 0.075, 'CharLeatherDark')


@peca
def emblema_chao(p, rng, r=1.9, cor='AgedGoldDark'):
    with p.frame(0, 0.0, 0, 0, -90):
        for r0, r1, z, tinta in ((r * 0.93, r, 0.0075, cor), (0.0, r * 0.93, 0.0075, 'CastleRoof'), (r * 0.8, r * 0.83, 0.014, cor)): arco_plano(p, 0, 0, z, r0, r1, 0, 360, tinta, 28)
        emblema_lume(p, 0, -r * 0.1, 0.0145, r * 0.52, 'AgedGold')
    p.soltos = True


@peca
def painel_subidas(p, rng, w=3.3, h=1.9):
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.12, 'MetalDark', 0.02)
    p.bloco(-w / 2 + 0.06, h / 2 - 0.36, 0.1, w / 2 - 0.06, h / 2 - 0.06, 0.1265, 'ClothNavy')
    p.texto('SUBIDAS   14/08', (0, h / 2 - 0.21, 0.133), 0.15, 'EyeWhite')
    linhas = (('05:15', 'SUBIU', 0), ('06:45', 'SUBIU', 0), ('09:15', 'SUSPENSA', 1), ('10:45', 'SUSPENSA', 1), ('12:15', 'SUSPENSA', 1), ('13:45', 'SUSPENSA', 1))
    alto = (h - 0.5) / len(linhas)
    for i, (hora, estado, ruim) in enumerate(linhas):
        y = h / 2 - 0.42 - (i + 0.5) * alto
        for x0, x1 in ((-w / 2 + 0.08, -w / 2 + 1.55), (-w / 2 + 1.62, w / 2 - 0.95), (w / 2 - 0.88, w / 2 - 0.08)): p.bloco(x0, y - alto * 0.42, 0.11, x1, y + alto * 0.42, 0.1265, 'Black')
        p.texto(hora, (w / 2 - 0.48, y, 0.133), alto * 0.5, 'Hazard')
        p.texto('INSTITUTO', (0.335, y, 0.133), alto * 0.46, 'EyeWhite', largura=w - 2.57 - 0.08)
        p.texto(estado, (-w / 2 + 0.81, y, 0.133), alto * 0.46, 'LightBladeRed' if ruim else 'EyeWhite', 'g' if ruim else 'k', largura=1.32)


def par_sapatos(p, cor, giro=6):
    for s in (-1, 1):
        with p.frame(s * 0.075, 0, 0, s * giro):
            p.prisma([(-0.12, 0.018), (0.13, 0.018), (0.135, 0.05), (0.1, 0.075), (0.0, 0.1), (-0.12, 0.105)], 'x', -0.042, 0.042, cor, encolhe=0.012)
            p.bloco(-0.046, 0, -0.125, 0.046, 0.02, 0.142, 'ClothBlack')


@peca
def lugar_na_fila(p, rng, tipo='caneca', n=1, risco=True):
    if risco:
        with p.frame(-0.36, 0.0085, 0.02, 0, -90): p.texto(str(n), (0, 0, 0), 0.17, 'EyeWhite')
        for z in (-0.26, 0.26): p.face([(-0.5, 0.0075, z - 0.012), (-0.5, 0.0075, z + 0.012), (0.26, 0.0075, z + 0.012), (0.26, 0.0075, z - 0.012)], 'EyeWhite')
    cor = rng.choice(('ClothRed', 'ClothBlue', 'PaintGreen', 'PlasterOchre', 'ClothNavy', 'PlasterMint', 'CastleBanner'))
    if tipo == 'caneca': P.mv.caneca(p, 0, 0, 0, 40, cor)
    elif tipo == 'sapatos': par_sapatos(p, rng.choice(('CharLeatherDark', 'ClothBlack', 'Leather')))
    elif tipo == 'capacete': P.mv.capacete(p, 0, 0, 0, 20, rng.choice(('MechaYellow', 'ClothWhite', 'LabTeal')))
    elif tipo == 'livros':
        for i in range(3): P.mv.livro(p, 0.01 * i, i * 0.036, 0, 12 * i - 8, ('ClothRed', 'ClothNavy', 'PaintGreen')[i])
    elif tipo == 'marmita':
        for i in range(3): p.torno([(0.075, i * 0.062), (0.08, i * 0.062 + 0.008), (0.08, i * 0.062 + 0.054), (0.074, i * 0.062 + 0.06)], 'MetalLight', 10)
        p.cano([(-0.085, 0.1, 0), (-0.08, 0.26, 0), (0.08, 0.26, 0), (0.085, 0.1, 0)], 0.006, 'MetalDark', 4)
    elif tipo == 'garrafa': p.torno([(0.05, 0), (0.055, 0.02), (0.055, 0.2), (0.035, 0.24), (0.035, 0.26), (0.045, 0.262), (0.045, 0.31), (0.03, 0.325)], lambda i, s: 'MetalLight' if i > 3 else cor, 10)
    elif tipo == 'mochila':
        p.bloco(-0.17, 0, -0.1, 0.17, 0.4, 0.09, cor, 0.045)
        p.bloco(-0.13, 0.04, 0.08, 0.13, 0.22, 0.14, tom(cor), 0.025)
        for s in (-1, 1): p.cano([(s * 0.1, 0.36, -0.09), (s * 0.12, 0.25, -0.16), (s * 0.11, 0.06, -0.1)], 0.016, 'ClothBlack', 4)
    elif tipo == 'radio':
        p.bloco(-0.15, 0, -0.045, 0.15, 0.18, 0.045, cor, 0.015)
        p.torno([(0.05, 0.045), (0.05, 0.052)], 'Black', 12, (-0.075, 0.08, 0), 'z')
        p.bloco(0.01, 0.1, 0.04, 0.13, 0.15, 0.0515, 'KhakiLight')
        p.cano([(0.12, 0.175, -0.02), (0.2, 0.42, -0.02)], 0.004, 'MetalLight', 4)
    elif tipo == 'boneco':
        p.bola((0, 0.1, 0), (0.07, 0.085, 0.055), 'BarkLight', 1)
        p.bola((0, 0.215, 0.005), (0.06, 0.055, 0.055), 'BarkLight', 1)
        for s in (-1, 1):
            p.bola((s * 0.045, 0.262, 0), 0.022, 'BarkLight', 0)
            p.cano([(s * 0.05, 0.14, 0.02), (s * 0.095, 0.09, 0.06)], [0.026, 0.022], 'BarkLight', 6)
            p.cano([(s * 0.035, 0.035, 0.02), (s * 0.055, 0.028, 0.11)], [0.034, 0.03], 'BarkLight', 6)
            p.bola((s * 0.022, 0.228, 0.053), 0.008, 'Black', 0)
        p.bola((0, 0.205, 0.056), (0.02, 0.015, 0.014), 'EyeWhite', 0)
    elif tipo == 'retrato':
        with p.frame(0, 0.0, 0, 0, -14):
            p.bloco(-0.09, 0.004, -0.008, 0.09, 0.24, 0.006, 'WoodDark', 0.005)
            p.bloco(-0.07, 0.024, 0.004, 0.07, 0.22, 0.0125, 'PlasterSky')
            for x, hh, c in ((-0.028, 0.12, 'ClothRed'), (0.026, 0.1, 'ClothYellow')):
                p.bloco(x - 0.018, 0.026, 0.01, x + 0.018, 0.026 + hh * 0.7, 0.019, c)
                p.disco((x, 0.026 + hh * 0.9, 0.0195), 0.016, 'Skin', 8)
        p.barra((0, 0.14, -0.045), (0, 0.004, -0.09), 0.03, 0.006, 'WoodDark')
    elif tipo == 'travesseiro':
        p.almofada((0, 0.06, 0), 0.52, 0.13, 0.34, 'EyeWhite', (12, 0, 0))
        p.almofada((0.02, 0.15, 0.01), 0.42, 0.08, 0.3, cor, (-9, 0, 0))
    elif tipo == 'tenis': par_sapatos(p, 'EyeWhite', -10)
    elif tipo == 'chapeu':
        p.torno([(0.2, 0.0), (0.21, 0.012), (0.1, 0.022), (0.1, 0.09), (0.085, 0.12), (0.03, 0.125)], 'KhakiDark', 12)
        p.torno([(0.1025, 0.026), (0.1025, 0.05)], 'CharLeatherDark', 12, tampas=(False, False))
    p.soltos = True


@peca
def malote(p, rng):
    p.torno([(0.2, 0.0), (0.29, 0.1), (0.3, 0.26), (0.24, 0.46), (0.12, 0.6), (0.06, 0.65), (0.1, 0.74), (0.13, 0.79)], 'KhakiDark', 9)
    p.torno([(0.075, 0.625), (0.09, 0.645), (0.09, 0.665), (0.075, 0.685)], 'Rope', 8, tampas=(False, False))
    with p.frame(0, 0.3, 0.284, 0, -8):
        p.bloco(-0.15, -0.075, 0.0, 0.15, 0.075, 0.012, 'Paper')
        p.texto('MALOTE', (0, 0.022, 0.0175), 0.05, 'ClothNavy', largura=0.26)
        p.texto('PRA CIMA, C-2', (0, -0.036, 0.0175), 0.026, 'Black', largura=0.26)
    for x, z, a, c in ((0.36, 0.2, 24, 'Paper'), (0.3, 0.38, -36, 'KhakiLight'), (-0.32, 0.3, 70, 'EyeWhite')):
        with p.frame(x, 0, z, a): p.bloco(-0.11, 0.002, -0.07, 0.11, 0.008, 0.07, c)
    p.soltos = True


@peca
def prateleira_quatro(p, rng):
    p.bloco(-0.56, -0.03, 0.0, 0.56, 0.0, 0.27, 'PlankDark')
    for s in (-1, 1): p.barra((s * 0.42, -0.03, 0.22), (s * 0.42, -0.24, 0.012), 0.03, 0.02, 'MetalDark')
    p.bloco(-0.05, -0.115, 0.255, 0.05, -0.005, 0.275, 'EyeWhite')
    p.texto('4', (0, -0.06, 0.2765), 0.08, 'Black')
    p.torno([(0.05, 0.0), (0.055, 0.02), (0.055, 0.2), (0.038, 0.235), (0.038, 0.25), (0.047, 0.252), (0.047, 0.31), (0.03, 0.325)], lambda i, s: 'MetalLight' if i > 3 else 'ClothBlue', 10, (-0.26, 0, 0.14))
    p.bloco(-0.31, 0.085, 0.188, -0.21, 0.125, 0.198, 'EyeWhite')
    p.texto('CONTROLE P2', (-0.26, 0.105, 0.1995), 0.015, 'Black', largura=0.092)
    P.mv.capacete(p, 0.22, 0.0, 0.14, 14, 'MechaYellow')
    p.bloco(0.08, -0.1, 0.258, 0.36, -0.02, 0.272, 'EyeWhite')
    p.texto('N-0613', (0.22, -0.045, 0.2735), 0.032, 'Black', largura=0.22)
    p.texto('DE QUEM?', (0.22, -0.08, 0.2735), 0.02, 'HullRed', largura=0.22)


@peca
def luneta(p, rng, cor='LabTeal'):
    p.torno([(0.24, 0), (0.24, 0.03), (0.09, 0.07), (0.065, 0.1), (0.055, 1.1), (0.085, 1.14), (0.085, 1.2)], 'SteelGrayDark', 12)
    with p.frame(0, 1.32, 0, rng.uniform(-14, 14), 6):
        p.aneis([[(sx * a, sy * b + c, z) for sx, sy in ((-1, -0.7), (-0.7, -1), (0.7, -1), (1, -0.7), (1, 0.7), (0.7, 1), (-0.7, 1), (-1, 0.7))] for z, a, b, c in ((-0.26, 0.1, 0.08, 0.02), (-0.18, 0.18, 0.14, 0.0), (0.16, 0.2, 0.15, 0.0), (0.27, 0.17, 0.11, 0.0))], cor)
        for s in (-1, 1):
            p.torno([(0.06, 0.24), (0.066, 0.36), (0.056, 0.36), (0.05, 0.3)], 'MetalDark', 12, (s * 0.085, 0, 0), 'z')
            p.disco((s * 0.085, 0, 0.315), 0.05, 'LumeCyan', 12)
            p.torno([(0.024, -0.33), (0.03, -0.25)], 'Rubber', 8, (s * 0.04, 0.03, 0), 'z')
        p.bloco(-0.05, -0.2, -0.2, 0.05, -0.1, -0.1, 'MetalLight', 0.01)
        for s in (-1, 1): p.barra((s * 0.19, -0.02, 0.0), (s * 0.3, -0.02, 0.0), 0.03, 0.03, 'Rubber')
    p.bloco(-0.09, 0.62, 0.05, 0.09, 0.8, 0.075, 'EyeWhite')
    p.texto('1 FICHA', (0, 0.71, 0.0815), 0.032, 'ClothNavy')
    p.casco([(math.cos(math.tau * i / 6) * 0.2, y, math.sin(math.tau * i / 6) * 0.2) for i in range(6) for y in (0, 1.4)])


@peca
def poltronas(p, rng, n=5, cor='CastleBanner', w=0.62):
    for i in range(n + 1):
        x = (i - n / 2) * w
        p.bloco(x - 0.03, 0, -0.3, x + 0.03, 0.56, 0.22, 'CharLeatherDark', 0.012)
        p.bloco(x - 0.045, 0.56, -0.26, x + 0.045, 0.61, 0.24, 'PlankDark', 0.012)
    for i in range(n):
        x = (i - (n - 1) / 2) * w
        baixo = rng.random() < 0.45
        with p.frame(x, 0.42, -0.2, 0, 0 if baixo else -74): p.bloco(-w / 2 + 0.05, -0.05, 0.0, w / 2 - 0.05, 0.05, 0.44, cor, 0.04)
        with p.frame(x, 0.36, -0.26, 0, -12):
            p.bloco(-w / 2 + 0.045, 0, -0.05, w / 2 - 0.045, 0.66, 0.05, cor, 0.045)
            p.bloco(-w / 2 + 0.06, 0.02, -0.065, w / 2 - 0.06, 0.6, -0.045, 'PlankDark')
    p.solido(-n * w / 2, 0, -0.32, n * w / 2, 0.55, 0.22)
    p.solido(-n * w / 2, 0.5, -0.42, n * w / 2, 1.0, -0.22)


@peca
def projetor(p, rng, aceso=True):
    p.bloco(-0.3, 0, -0.26, 0.3, 0.05, 0.26, 'MetalDark', 0.012)
    p.bloco(-0.05, 0.05, -0.05, 0.05, 1.0, 0.05, 'MetalPlateDark')
    p.bloco(-0.32, 1.0, -0.28, 0.32, 1.04, 0.28, 'PlankDark', 0.008)
    p.bloco(-0.17, 1.05, -0.2, 0.17, 1.17, 0.18, 'SteelGrayLight', 0.015)
    p.torno([(0.19, 1.17), (0.19, 1.24), (0.06, 1.24), (0.06, 1.19)], 'ClothBlack', 20, (0, 0, -0.02), liso=False)
    for i in range(20):
        a = math.tau * i / 20
        if i in (3, 4): continue
        with p.frame(math.sin(a) * 0.155, 1.235, -0.02 + math.cos(a) * 0.155, math.degrees(a)): p.bloco(-0.006, 0, -0.026, 0.006, 0.016, 0.026, 'EyeWhite')
    p.torno([(0.045, 0.17), (0.045, 0.27), (0.052, 0.28), (0.052, 0.31)], 'MetalDark', 12, (0, 1.11, 0), 'z')
    p.disco((0, 1.11, 0.3165), 0.042, 'Flash' if aceso else 'CharLens', 12, 'g' if aceso else 'k')
    p.cano([(0.12, 1.06, -0.2), (0.2, 0.8, -0.3), (0.1, 0.03, -0.24), (0.3, 0.012, -0.6)], 0.01, 'ClothBlack', 5)
    p.solido(-0.32, 0, -0.28, 0.32, 1.26, 0.28)


@peca
def tela_projecao(p, rng, w=3.4, h=2.1, acesa=True):
    em = 'g' if acesa else 'k'
    p.bloco(-w / 2 - 0.06, -h / 2 - 0.06, 0, w / 2 + 0.06, h / 2 + 0.06, 0.04, 'Black', 0.01)
    p.bloco(-w / 2, -h / 2, 0.035, w / 2, h / 2, 0.0465, 'CastleRoofDark')
    z = 0.053
    para_frente(p, [(-w * 0.47, -h * 0.45, z), (w * 0.47, -h * 0.45, z), (w * 0.47, h * 0.45, z), (-w * 0.47, h * 0.45, z)], 'VeilDeep', em)
    z = 0.0595
    para_frente(p, [(-w * 0.47, -h * 0.45, z), (w * 0.47, -h * 0.45, z), (w * 0.47, -h * 0.28, z), (w * 0.2, -h * 0.22, z), (-w * 0.12, -h * 0.29, z), (-w * 0.47, -h * 0.2, z)], 'CavernRockDark', em)
    para_frente(p, [(-w * 0.09, -h * 0.2, z), (w * 0.08, -h * 0.2, z), (w * 0.075, h * 0.06, z), (w * 0.03, h * 0.22, z), (-w * 0.035, h * 0.21, z), (-w * 0.08, h * 0.04, z)], 'VeilBlue', em)
    z = 0.066
    para_frente(p, [(-w * 0.04, -h * 0.19, z), (w * 0.035, -h * 0.19, z), (w * 0.03, h * 0.02, z), (0, h * 0.13, z), (-w * 0.035, h * 0.0, z)], 'LumeCyan', em)
    for x, s in ((-w * 0.34, 1.0), (w * 0.33, 1.25)):
        para_frente(p, [(x - 0.14 * s, -h * 0.24, z), (x + 0.14 * s, -h * 0.24, z), (x + 0.14 * s, 0.0, z), (x - 0.14 * s, 0.0, z)], 'CavernRock', em)
        para_frente(p, [(x - 0.17 * s, 0.0, z), (x + 0.17 * s, 0.0, z), (x, 0.26 * s, z)], 'CastleRoof', em)
    p.texto('BEM-VINDO A NADIR', (0, h * 0.35, z), h * 0.075, 'EyeWhite', em)
    if acesa: p.luz(0, 0, 1.2, 'VeilBlue', 7, 1.6, 0.35, 5)


@peca
def gravador_rolo(p, rng, ligado=True, cor='SteelGrayLight', altura=1.7):
    p.bloco(-0.3, 0, -0.26, 0.3, 0.08, 0.22, 'MetalDark')
    p.bloco(-0.3, 0.08, -0.28, 0.3, altura, 0.24, 'SteelGrayDark', 0.012)
    p.bloco(-0.27, altura * 0.52, 0.235, 0.27, altura - 0.05, 0.262, cor, 0.008)
    y = altura * 0.8
    for s, q in ((-1, 0.115), (1, 0.085)):
        p.torno([(0.12, 0.262), (0.12, 0.27)], 'MetalLight', 16, (s * 0.135, y, 0), 'z')
        p.torno([(q, 0.27), (q, 0.292)], 'BarkDark', 16, (s * 0.135, y, 0), 'z')
        for k in range(3):
            a = math.tau * k / 3 + s
            p.barra((s * 0.135, y, 0.296), (s * 0.135 + math.cos(a) * 0.118, y + math.sin(a) * 0.118, 0.296), 0.008, 0.024, 'MetalLight')
        p.torno([(0.022, 0.29), (0.022, 0.312)], 'MetalDark', 8, (s * 0.135, y, 0), 'z')
    p.bloco(-0.08, y - 0.24, 0.26, 0.08, y - 0.17, 0.3, 'MetalDark', 0.008)
    for s in (-1, 1):
        p.bloco(s * 0.17 - 0.06, y - 0.36, 0.258, s * 0.17 + 0.06, y - 0.27, 0.2685, 'Fire' if ligado else 'KhakiLight', em='g' if ligado else 'k')
        p.barra((s * 0.17, y - 0.352, 0.2745), (s * 0.17 + rng.uniform(-0.04, 0.04), y - 0.285, 0.2745), 0.004, 0.004, 'Black')
    for i in range(6): p.bloco(-0.22 + i * 0.08, altura * 0.42, 0.236, -0.17 + i * 0.08, altura * 0.47, 0.262, ('HullRed', 'EyeWhite', 'EyeWhite', 'MetalDark', 'EyeWhite', 'MetalDark')[i], 0.005)
    p.bloco(-0.26, 0.16, 0.235, 0.26, altura * 0.38, 0.252, 'MechaGray', 0.008)
    p.solido(-0.3, 0, -0.28, 0.3, altura, 0.26)
    p.ponto('topo', 0, altura, 0)


@peca
def estante_fitas(p, rng, w=2.0, h=2.2, d=0.34, niveis=5, falta=0.12, cor='SteelGrayDark'):
    p.bloco(-w / 2, 0, -d / 2, w / 2, h, -d / 2 + 0.02, 'MetalDark')
    for s in (-1, 0, 1): p.bloco(s * (w / 2 - 0.015) - 0.015, 0, -d / 2 + 0.02, s * (w / 2 - 0.015) + 0.015, h, d / 2, cor)
    p.bloco(-w / 2, h, -d / 2, w / 2, h + 0.03, d / 2, cor)
    alto = min(0.29, (h - 0.1) / niveis - 0.05)
    for i in range(niveis):
        y = 0.08 + i * (h - 0.1) / niveis
        for a, b in ((-w / 2 + 0.03, -0.015), (0.015, w / 2 - 0.03)): p.bloco(a, y, -d / 2 + 0.02, b, y + 0.02, d / 2, cor)
        for a, b in ((-w / 2 + 0.05, -0.03), (0.03, w / 2 - 0.05)):
            x = a
            while x < b - 0.05:
                larg = min(b - x, rng.randint(3, 8) * 0.034)
                if rng.random() > falta:
                    c = rng.choice(('CastleRoof', 'CastleBanner', 'PlasterOchre', 'LabTeal', 'ClothBlack', 'KhakiDark'))
                    p.bloco(x, y + 0.02, -d / 2 + 0.05, x + larg - 0.008, y + 0.02 + alto, d / 2 - 0.05, c)
                    p.bloco(x + 0.004, y + 0.06, d / 2 - 0.055, x + larg - 0.012, y + 0.12, d / 2 - 0.0425, 'EyeWhite')
                x += larg
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


@peca
def sinoptico(p, rng, w=5.2, h=2.3, ligado=True):
    b = 0.075
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.07, 'MetalPlateDark', 0.012)
    for x0, y0, x1, y1 in ((-w / 2, -h / 2, w / 2, -h / 2 + b), (-w / 2, h / 2 - b, w / 2, h / 2), (-w / 2, -h / 2 + b, -w / 2 + b, h / 2 - b), (w / 2 - b, -h / 2 + b, w / 2, h / 2 - b)): p.bloco(x0, y0, 0.05, x1, y1, 0.125, 'SteelGrayDark', 0.016)
    for i in range(max(3, round(w / 0.8))):
        x = -w / 2 + b / 2 + (w - b) * i / (max(3, round(w / 0.8)) - 1)
        for s in (-1, 1): p.torno([(0.016, 0), (0.01, 0.008)], 'MetalLight', 6, (x, s * (h / 2 - b / 2), 0.125), 'z', (False, True), liso=False)
    W, H, z, em = w - 2 * b, h - 2 * b, 0.0785, 'g' if ligado else 'k'
    p.bloco(-W / 2, -H / 2, 0.06, W / 2, H / 2, 0.0735, 'CharLens')
    X, Y = lambda f: W / 2 - f * W, lambda f: -H / 2 + f * H
    tinta = lambda c: c if ligado else 'SteelGrayDark'

    def fio(pts, cor, g=0.016, e=em, n=0):
        for a, c in zip(pts, pts[1:]): p.barra((X(a[0]), Y(a[1]), z + n * 0.005), (X(c[0]), Y(c[1]), z + n * 0.005), g, 0.005, cor, em=e)

    def cheio(pts, cor, n=0, e='k'): frente(p, [(X(x), Y(y), z + 0.001 + n * 0.005) for x, y in pts], cor, e)
    p.bloco(X(0.66) - 0.012, Y(0.05), 0.07, X(0.66) + 0.012, Y(0.95), 0.086, 'SteelGrayDark')
    ab = [(0.05, 0.16), (0.04, 0.3), (0.09, 0.46), (0.2, 0.58), (0.33, 0.62), (0.47, 0.6), (0.57, 0.52), (0.62, 0.38), (0.62, 0.16)]
    cheio(ab, 'DeepBlue')
    fio([(0.03, 0.84), (0.63, 0.84)], tinta('OliveLight'), 0.02)
    fio(ab, tinta('LumeTeal'), 0.02, n=1)
    fio([(0.05, 0.16), (0.62, 0.16)], tinta('LumeCyan'), 0.03, n=2)
    cheio([(0.285, 0.165), (0.345, 0.165), (0.332, 0.45), (0.315, 0.52), (0.298, 0.45)], tinta('LumeBlue'), 2, em)
    cheio([(0.305, 0.165), (0.325, 0.165), (0.32, 0.38), (0.315, 0.44), (0.31, 0.38)], tinta('LumeWhite'), 3, em)
    for x, y in ((0.09, 0.2), (0.125, 0.23), (0.16, 0.21)): cheio([(x - 0.012, y), (x + 0.012, y), (x + 0.012, y + 0.07), (x, y + 0.12), (x - 0.012, y + 0.07)], tinta('BlossomYellow'), 2, em)
    fio([(0.21, 0.66), (0.21, 0.9)], tinta('NadirRed'), 0.034, n=2)
    cheio([(0.196, 0.66), (0.224, 0.66), (0.21, 0.605)], tinta('NadirRed'), 2, em)
    fio([(0.53, 0.29), (0.53, 0.84)], tinta('EyeWhite'), 0.018, n=1)
    p.bloco(X(0.53) - 0.05, Y(0.5) - 0.06, z, X(0.53) + 0.05, Y(0.5) + 0.06, z + 0.014, tinta('Hazard'), em=em)
    cheio([(0.48, 0.19), (0.58, 0.19), (0.58, 0.28), (0.48, 0.28)], tinta('NadirRed'), 2, em)
    t = H * 0.052
    for texto, x, y, cor in (('SUPERFÍCIE', 0.1, 0.92, 'EyeWhite'), ('POÇO 2', 0.29, 0.92, 'NadirRed'), ('412 M', 0.29, 0.75, 'NadirRed'), ('ELEVADOR 1', 0.53, 0.92, 'EyeWhite'), ('NADIR', 0.53, 0.105, 'EyeWhite'), ('LAGO', 0.315, 0.105, 'LumeCyan'), ('CANDEIA', 0.125, 0.105, 'BlossomYellow'), ('O VÉU', 0.4, 0.4, 'LumeCyan')): p.texto(texto, (X(x), Y(y), z + 0.0155), t, tinta(cor) if ligado else 'SteelGrayLight', em)
    nomes = ('BOMBA 1', 'BOMBA 2', 'BOMBA 3', 'AR', 'LUME', 'PORTAS')
    for i, nome in enumerate(nomes):
        y = Y(0.875 - i * 0.125)
        p.texto(nome, (X(0.735), y, z + 0.002), t * 0.82, 'EyeWhite', largura=W * 0.095)
        p.bloco(X(0.965), y - H * 0.034, 0.07, X(0.795), y + H * 0.034, 0.08, 'MechaGray')
        f = (0.95, 0.4, 0.62, 0.2, 0.88, 0.05)[i]
        p.bloco(X(0.8) - (X(0.8) - X(0.96)) * f, y - H * 0.022, 0.078, X(0.8), y + H * 0.022, 0.0855, tinta('NadirRed' if i % 3 != 1 else 'LumeCyan'), em=em)
    n = 14
    for i in range(n):
        x = X(0.685 + 0.28 * i / (n - 1))
        p.torno([(H * 0.018, 0), (H * 0.018, 0.01), (H * 0.011, 0.015)], tinta(('NadirRed', 'NadirRed', 'Hazard', 'ToxicGlow')[(i * 7) % 4]), 7, (x, Y(0.09), 0.072), 'z', (False, True), em if i % 4 != 3 else 'k', liso=False)
    p.soltos = True


def roupa_pendurada(p, cor, rng):
    n = 7
    linhas = []
    for h, lx, lz in ((0.02, 0.05, 0.045), (-0.09, 0.19, 0.07), (-0.36, 0.165, 0.08), (-0.6, 0.18, 0.1), (-0.92, 0.2, 0.12)): linhas.append([(math.cos(math.tau * s / n) * lx, h, math.sin(math.tau * s / n) * lz * (1.0 + (0.22 * (-1) ** s if h < -0.5 else 0))) for s in range(n)])
    p.aneis(linhas, cor, liso=True)
    for s in (-1, 1): p.cano([(s * 0.15, -0.09, 0), (s * 0.215, -0.32, 0.01), (s * 0.2, -0.58, 0.03)], [0.05, 0.048, 0.05], cor, 5)
    p.barra((0, -0.1, 0.074), (0, -0.6, 0.106), 0.012, 0.012, tom(cor))


@peca
def cesto_roupa(p, rng, cai=3.0, cor='ClothNavy', capacete='MechaYellow', vazio=False):
    p.cano([(0, 0, 0), (0, -cai + 0.36, 0)], 0.01, 'MetalDark', 3)
    y, n = -cai + 0.34, 6
    p.cano([(math.cos(math.tau * i / n) * 0.2, y - 0.06, math.sin(math.tau * i / n) * 0.2) for i in range(n)], 0.01, 'MetalLight', 3, fechado=True)
    for i in range(3):
        a = math.tau * i / 3 + 0.4
        p.cano([(0, y + 0.03, 0), (math.cos(a) * 0.2, y - 0.06, math.sin(a) * 0.2), (math.cos(a) * 0.25, y - 0.12, math.sin(a) * 0.25), (math.cos(a) * 0.28, y - 0.08, math.sin(a) * 0.28)], 0.009, 'MetalLight', 3)
    if vazio: return
    with p.frame(0, y - 0.1, 0, rng.uniform(0, 360)): roupa_pendurada(p, cor, rng)
    for s in (-1, 1):
        a = 0.4 + (0 if s > 0 else math.pi)
        x, z = math.cos(a) * 0.25, math.sin(a) * 0.25
        with p.frame(x, y - 0.42, z, rng.uniform(0, 360), rng.uniform(20, 50)):
            p.bloco(-0.05, 0.05, -0.1, 0.05, 0.28, 0.0, 'Rubber')
            p.bloco(-0.05, 0.0, -0.1, 0.05, 0.09, 0.15, 'Rubber')
    p.torno([(0.15, y - 0.06), (0.13, y - 0.02), (0.09, y + 0.07), (0.02, y + 0.1)], capacete, 9)
    p.soltos = True


@peca
def cadeira_leve(p, rng, cor='ClothNavy', bracos=True, caida=False, giro=None):
    for i in range(5):
        a = math.tau * i / 5
        p.barra((0, 0.09, 0), (math.cos(a) * 0.28, 0.05, math.sin(a) * 0.28), 0.045, 0.03, 'ClothBlack')
        p.bloco(math.cos(a) * 0.27 - 0.025, 0, math.sin(a) * 0.27 - 0.025, math.cos(a) * 0.27 + 0.025, 0.05, math.sin(a) * 0.27 + 0.025, 'Black')
    p.torno([(0.03, 0.08), (0.03, 0.44)], 'MetalDark', 6)
    with p.frame(0, 0, 0, rng.uniform(-20, 20) if giro is None else giro):
        p.bloco(-0.23, 0.43, -0.22, 0.23, 0.51, 0.24, cor, 0.03)
        p.barra((0, 0.46, -0.2), (0, 0.72, -0.29), 0.06, 0.02, 'MetalDark')
        with p.frame(0, 0.6, -0.25, 0, -10): p.bloco(-0.21, 0, -0.03, 0.21, 0.42, 0.035, cor, 0.03)
        for s in (-1, 1) if bracos else (): p.cano([(s * 0.22, 0.47, -0.08), (s * 0.29, 0.5, -0.08), (s * 0.29, 0.68, -0.05), (s * 0.29, 0.68, 0.14)], 0.016, 'ClothBlack', 4)
    if caida: p.tomba(0, 84, 0)
    else: p.solido(-0.24, 0, -0.26, 0.24, 0.52, 0.24)
    p.soltos = True


@peca
def quadro_lampadas(p, rng, colunas=10, linhas=4, faltam=(17,), acesas=3):
    w, h = colunas * 0.24 + 0.16, linhas * 0.42 + 0.3
    p.bloco(-w / 2, 0.4, 0, w / 2, 0.4 + h, 0.06, 'PaintGreen', 0.012)
    p.bloco(-w / 2 + 0.05, 0.4 + h - 0.2, 0.055, w / 2 - 0.05, 0.4 + h - 0.05, 0.068, 'EyeWhite')
    p.texto('DESCEU? LEVE A FICHA', (0, 0.4 + h - 0.125, 0.0745), 0.07, 'ClothNavy')
    quais = set(rng.sample(range(colunas * linhas), acesas))
    for i in range(colunas * linhas):
        x, y = w / 2 - 0.2 - (i % colunas) * 0.24, 0.4 + h - 0.42 - (i // colunas) * 0.42
        p.cano([(x, y + 0.12, 0.055), (x, y + 0.12, 0.12), (x, y + 0.14, 0.13)], 0.005, 'MetalLight', 4)
        p.torno([(0.024, 0.06), (0.024, 0.067)], 'Brass' if i not in faltam else 'HullRed', 8, (x, y - 0.17, 0), 'z')
        if i in faltam: continue
        p.torno([(0.035, y - 0.12), (0.033, y - 0.01), (0.03, y + 0.06), (0.02, y + 0.1)], lambda q, s: 'KhakiLight' if q == 1 else 'Brass' if q > 1 else 'SteelGrayDark', 6, (x, 0, 0.12))
        if i in quais: p.torno([(0.04, y + 0.0), (0.038, y + 0.05)], 'Flash', 6, (x, 0, 0.12), em='g')
    p.soltos = True


@peca
def cilindro_lume(p, rng, estado='azul', h=1.5, r=0.2, deitado=False):
    cor = cores_lume[estado]
    p.torno([(r * 0.9, 0), (r * 1.12, 0.02), (r * 1.12, 0.16), (r, 0.18)], 'SteelGrayDark', 12)
    p.torno([(r, h - 0.2), (r * 1.12, h - 0.18), (r * 1.12, h - 0.08), (r * 0.6, h - 0.02), (r * 0.3, h)], 'SteelGrayDark', 12)
    p.torno([(r * 1.15, 0.06), (r * 1.15, 0.1)], 'Hazard', 12, tampas=(False, False))
    if cor:
        p.torno([(r * 0.72, 0.17), (r * 0.78, 0.4), (r * 0.7, h * 0.55), (r * 0.76, h - 0.19)], cor, 9, em='g')
        if estado == 'vermelho':
            for i in range(3): lasca(p, rng, (math.cos(i * 2.1) * r * 0.4, 0.17, math.sin(i * 2.1) * r * 0.4), (math.cos(i * 2.1) * 0.2, 1, math.sin(i * 2.1) * 0.2), r * 0.3, h * rng.uniform(0.35, 0.55), brasa=0)
    p.torno([(r * 0.97, 0.18), (r * 0.97, h - 0.2)], 'Glass', 12, em='v', tampas=(False, False))
    for i in range(4):
        a = math.tau * i / 4 + 0.4
        p.cano([(math.cos(a) * r * 1.04, 0.14, math.sin(a) * r * 1.04), (math.cos(a) * r * 1.04, h - 0.14, math.sin(a) * r * 1.04)], 0.014, 'SteelGrayLight', 5)
    p.cano([(-r * 0.5, h - 0.03, 0), (-r * 0.5, h + 0.09, 0), (r * 0.5, h + 0.09, 0), (r * 0.5, h - 0.03, 0)], 0.016, 'MetalDark', 5)
    if deitado: p.tomba(0, 90, 0)
    else: p.casco([(math.cos(math.tau * i / 8) * r * 1.1, y, math.sin(math.tau * i / 8) * r * 1.1) for i in range(8) for y in (0, h)])
    p.soltos = True


@peca
def berco_cilindros(p, rng, n=5, niveis=2, estados='aafva', comp=1.5, r=0.2):
    passo, alto = 0.52, 0.62
    w = n * passo
    mapa = {'a': 'LumeCyan', 'f': 'LumeBlue', 'v': 'NadirRed'}
    for z in (-comp * 0.3, comp * 0.3):
        for s in (-1, 1): p.bloco(s * (w / 2 + 0.04) - 0.04, 0, z - 0.04, s * (w / 2 + 0.04) + 0.04, 0.12 + niveis * alto, z + 0.04, 'MetalPlateDark', 0.008)
        for q in range(niveis): p.bloco(-w / 2, 0.12 + q * alto, z - 0.03, w / 2, 0.18 + q * alto, z + 0.03, 'MetalPlateDark')
    for i in range(n * niveis):
        e = estados[i % len(estados)]
        if e == '-': continue
        x, y = (i % n - (n - 1) / 2) * passo, 0.18 + (i // n) * alto + r * 0.96
        c = (x, y, 0)
        for s in (-1, 1): p.torno([(r * 1.1, s * comp * 0.5 - 0.09), (r * 1.1, s * comp * 0.5 + 0.09)], 'SteelGrayDark', 10, c, 'z')
        if e in mapa: p.torno([(r * 0.78, -comp * 0.42), (r * 0.78, comp * 0.42)], mapa[e], 8, c, 'z', em='g')
        p.torno([(r * 0.97, -comp * 0.415), (r * 0.97, comp * 0.415)], 'Glass', 10, c, 'z', em='v', tampas=(False, False))
        for k in range(3):
            a = math.tau * k / 3 + 0.5
            p.cano([(x + math.cos(a) * r * 1.04, y + math.sin(a) * r * 1.04, -comp * 0.44), (x + math.cos(a) * r * 1.04, y + math.sin(a) * r * 1.04, comp * 0.44)], 0.013, 'SteelGrayLight', 4)
    p.solido(-w / 2 - 0.08, 0, -comp * 0.55, w / 2 + 0.08, 0.12 + niveis * alto, comp * 0.55)
    p.soltos = True


@peca
def pilha_cilindros(p, rng, base=5, comp=1.5, r=0.2, estados='aafaaav'):
    mapa = {'a': 'LumeCyan', 'f': 'LumeBlue', 'v': 'NadirRed'}
    passo, n = r * 2.02, 0
    for z in (-comp * 0.32, comp * 0.32): p.bloco(-base * passo / 2 - 0.1, 0, z - 0.06, base * passo / 2 + 0.1, 0.09, z + 0.06, 'PlankDark')
    for s in (-1, 1): p.bloco(s * (base * passo / 2 + 0.06) - 0.05, 0.08, -comp * 0.4, s * (base * passo / 2 + 0.06) + 0.05, 0.3, comp * 0.4, 'PlankDark')
    for linha in range(base):
        for i in range(base - linha):
            x, y = (i - (base - linha - 1) / 2) * passo, 0.085 + r * 0.97 + linha * passo * 0.866
            cor = mapa[estados[n % len(estados)]]
            n += 1
            for s in (-1, 1): p.torno([(r * 1.12, s * comp * 0.5 - 0.08), (r * 1.12, s * comp * 0.5 + 0.08)], 'SteelGrayDark', 6, (x, y, 0), 'z')
            p.torno([(r * 0.86, -comp * 0.57), (r * 0.86, comp * 0.57)], cor, 6, (x, y, 0), 'z', em='g')
    p.casco([(s * (base * passo / 2 + 0.1), 0, z) for s in (-1, 1) for z in (-comp * 0.55, comp * 0.55)] + [(s * 0.25, base * passo * 0.866 + 0.2, z) for s in (-1, 1) for z in (-comp * 0.55, comp * 0.55)])
    p.soltos = True


@trecho
def tubo_lume(p, rng, pontos=((0, 0, 0), (0, 0, 4)), raio=0.22, estado='azul', cada=2.6, piso=None, teto=None, furo=None, luva=0.0, apoio_fim=True):
    cor = cores_lume[estado]
    pts = [Vector(q) for q in pontos]
    if luva > 0:
        u = (pts[1] - pts[0]).normalized()
        c = pts[0] + u * luva
        p.cano([c - u * 0.2, c + u * 0.2], raio * 1.62, 'MetalDark', 10)
        for q in (-0.2, 0.2): p.cano([c + u * (q - 0.03), c + u * (q + 0.03)], raio * 1.8, 'SteelGrayDark', 10)
    if furo is not None:
        for a, b in zip(pts, pts[1:]):
            if abs(a.x - b.x) < 1e-3 and abs(a.z - b.z) < 1e-3 and min(a.y, b.y) < furo < max(a.y, b.y): p.torno([(raio * 1.7, furo - 0.02), (raio * 1.7, furo + 0.035), (raio * 1.3, furo + 0.06)], 'MetalDark', 10, (a.x, 0, a.z), liso=False)
    if cor: p.cano(pts, raio * 0.66, cor, 7, raio * 1.2, em='g')
    p.cano(pts, raio * 0.96, 'Glass', 10, raio * 1.5, (False, False), 'v')
    for i, (a, b) in enumerate(zip(pts, pts[1:])):
        d = b - a
        n = max(1, round(d.length / cada))
        u = d.normalized()
        ini = 0.0 if i == 0 else raio * 1.6 / d.length
        fim = 1.0 if i == len(pts) - 2 else 1 - raio * 1.6 / d.length
        for q in range(n + 1):
            c = a + d * (ini + (fim - ini) * q / n)
            p.cano([c - u * 0.09, c + u * 0.09], raio * 1.18, 'SteelGrayDark', 10)
            p.cano([c - u * 0.035, c + u * 0.035], raio * 1.34, 'AgedGoldDark' if q % 2 else 'MetalPlateDark', 10)
            if abs(u.y) < 0.5 and 0 < q < n + (i == len(pts) - 2 and apoio_fim):
                if teto is not None: p.cano([c, (c.x, teto, c.z)], 0.018, 'MetalDark', 4)
                if piso is not None and c.y - piso > raio: p.bloco(c.x - 0.09, piso, c.z - 0.09, c.x + 0.09, c.y - raio * 0.9, c.z + 0.09, 'MetalPlateDark')
    p.soltos = True


@peca
def bomba_lume(p, rng, h=5.2, estado='azul', parada=False):
    cor, eixo_x = cores_lume[estado], -0.35
    p.bloco(-1.7, 0, -1.25, 1.7, 0.42, 1.25, 'ConcreteDark', 0.05)
    p.bloco(-1.5, 0.42, -1.05, 1.5, 0.6, 1.05, 'CastleRoofDark', 0.03)
    p.torno([(0.86, 0.6), (0.86, 0.82), (0.72, 0.9), (0.72, 1.05)], 'CastleRoof', 18, (eixo_x, 0, 0), liso=False)
    for i in range(8):
        a = math.tau * i / 8
        p.torno([(0.05, 0.82), (0.05, 0.9)], 'MetalLight', 6, (eixo_x + math.cos(a) * 0.79, 0, math.sin(a) * 0.79), liso=False)
    if cor:
        p.torno([(0.42, 1.0), (0.46, 1.6), (0.36, 2.2), (0.44, 2.9), (0.4, h - 1.5)], cor, 10, (eixo_x, 0, 0), em='g')
        if estado == 'vermelho':
            for i in range(4): lasca(p, rng, (eixo_x + math.cos(i * 1.7) * 0.25, 1.0, math.sin(i * 1.7) * 0.25), (math.cos(i * 1.7) * 0.25, 1, math.sin(i * 1.7) * 0.25), 0.16, rng.uniform(1.4, 2.4), brasa=1)
    p.torno([(0.58, 1.02), (0.58, h - 1.46)], 'Glass', 18, (eixo_x, 0, 0), em='v', tampas=(False, False))
    for y in (1.9, 2.8): p.torno([(0.6, y - 0.05), (0.64, y - 0.05), (0.64, y + 0.05), (0.6, y + 0.05)], 'AgedGoldDark', 18, (eixo_x, 0, 0), liso=False)
    for i in range(6):
        a = math.tau * (i + 0.5) / 6
        p.cano([(eixo_x + math.cos(a) * 0.66, 1.0, math.sin(a) * 0.66), (eixo_x + math.cos(a) * 0.66, h - 1.44, math.sin(a) * 0.66)], 0.04, 'SteelGrayDark', 6)
    p.torno([(0.74, h - 1.5), (0.74, h - 1.3), (0.6, h - 1.1), (0.34, h - 1.0), (0.34, h - 0.6)], 'CastleRoof', 18, (eixo_x, 0, 0), liso=False)
    p.cano([(eixo_x, h - 0.62, 0), (eixo_x, h, 0)], 0.09, 'MetalLight', 8)
    giro_, r, c = math.radians(12 if parada else 40), 1.05, (0.95, 1.75)
    for z in (-0.82, 0.82):
        p.laco([[(c[0] + math.cos(math.tau * i / 22) * q, c[1] + math.sin(math.tau * i / 22) * q, z + dz) for i in range(22)] for q, dz in ((r * 0.86, -0.07), (r, -0.07), (r, 0.07), (r * 0.86, 0.07))], 'HullRed')
        for k in range(5):
            a = math.tau * k / 5 + giro_
            p.barra((c[0] + math.cos(a) * 0.1, c[1] + math.sin(a) * 0.1, z), (c[0] + math.cos(a) * r * 0.88, c[1] + math.sin(a) * r * 0.88, z), 0.09, 0.07, 'HullRed')
        p.torno([(0.17, z - 0.11), (0.17, z + 0.11)], 'MetalDark', 10, (c[0], c[1], 0), 'z')
    p.cano([(0.95, 1.75, -0.98), (0.95, 1.75, 0.98)], 0.075, 'MetalLight', 8)
    for z in (-0.5, 0.5): p.prisma([(0.6, 0.6), (1.3, 0.6), (1.08, 1.86), (0.82, 1.86)], 'z', z - 0.09, z + 0.09, 'CastleRoofDark')
    p.barra((0.95 + math.cos(giro_) * 0.5, 1.75 + math.sin(giro_) * 0.5, 0.0), (0.3, h - 0.72, 0.0), 0.1, 0.07, 'MetalLight')
    p.barra((-0.42, h - 0.1, 0), (0.42, h - 0.72, 0), 0.14, 0.12, 'CastleRoofDark')
    p.bloco(-1.5, 0.6, 0.62, -1.15, 1.5, 1.0, 'SteelGrayLight', 0.015)
    for i in range(2): P.medidor(p, -1.41 + i * 0.17, 1.33, 1.0, 0.065, 220 if i == 0 else 40)
    for i in range(3): p.bloco(-1.44 + i * 0.09, 1.1, 0.998, -1.39 + i * 0.09, 1.15, 1.016, ('NadirRed', 'Hazard', 'ToxicDark')[i], em='g' if i == 0 else 'k')
    p.solido(-1.7, 0, -1.25, 1.7, 0.6, 1.25)
    p.casco([(eixo_x + math.cos(math.tau * i / 8) * 0.86, y, math.sin(math.tau * i / 8) * 0.86) for i in range(8) for y in (0.6, h)])
    p.solido(0.2, 0.6, -0.95, 1.95, 2.75, 0.95)
    p.soltos = True


@peca
def vela_eterna(p, rng, h=0.114):
    p.torno([(0.5, 0), (0.5, 0.08), (0.36, 0.14), (0.3, 0.2), (0.27, 0.84), (0.34, 0.9), (0.34, 0.95)], lambda i, s: 'CharLeatherDark' if i < 2 else 'PlankDark' if i < 4 else 'AgedGold', 16, liso=False)
    p.torno([(0.31, 0.95), (0.31, 0.9575)], 'Velvet', 16)
    p.torno([(0.12, 0.957), (0.15, 0.975), (0.05, 0.985), (0.05, 1.03), (0.075, 1.04), (0.075, 1.05)], 'AgedGold', 12)
    p.torno([(0.05, 1.05), (0.05, 1.05 + h * 0.92), (0.044, 1.05 + h)], 'MushroomCream', 10)
    for i in range(4): p.cano([(math.cos(i * 1.7) * 0.05, 1.05 + h * 0.97, math.sin(i * 1.7) * 0.05), (math.cos(i * 1.7) * 0.054, 1.055 + 0.02 * (i % 3), math.sin(i * 1.7) * 0.054)], [0.007, 0.011], 'MushroomCream', 4)
    y = 1.05 + h
    p.cano([(0, y - 0.004, 0), (0.002, y + 0.02, 0)], 0.004, 'Black', 4)
    p.aneis([[(math.cos(math.tau * k / 8) * q, y + a, math.sin(math.tau * k / 8) * q) for k in range(8)] for q, a in ((0.006, 0.012), (0.02, 0.036), (0.013, 0.07), (0.001, 0.115))], 'TorchGlow', em='g', liso=True)
    p.torno([(0.25, 0.96), (0.25, 1.42), (0.21, 1.54), (0.1, 1.61), (0.012, 1.63)], 'Glass', 16, em='v', tampas=(False, False))
    p.bola((0, 1.65, 0), 0.026, 'AgedGold', 0)
    p.bloco(0.13, 0.957, -0.006, 0.155, 1.3, 0.006, 'WoodLight')
    for i in range(12): p.face([(0.13 if i % 3 else 0.122, 0.99 + i * 0.024, 0.0125), (0.142, 0.99 + i * 0.024, 0.0125), (0.142, 0.994 + i * 0.024, 0.0125), (0.13 if i % 3 else 0.122, 0.994 + i * 0.024, 0.0125)], 'Black')
    p.barra((0.142, y, 0.01), (0.06, y, 0.004), 0.004, 0.004, 'HullRed')
    p.bloco(-0.09, 0.6, 0.2, 0.09, 0.75, 0.285, 'PlankDark')
    placa_de(p, ('ACESA EM', '09/06/1987'), (0, 0.675, 0.285), 0.034, 'Brass', 'Black', 0.5, 0.01, parafuso='AgedGoldDark')
    p.luz(0, 1.75, 0, 'TorchGlow', 7.5, 2.4, 0.18, 1.6)
    p.casco([(math.cos(math.tau * i / 8) * r, yy, math.sin(math.tau * i / 8) * r) for i in range(8) for r, yy in ((0.5, 0), (0.3, 1.6))])
    p.soltos = True


def fita_papel(p, pts, larg, cor='Paper', traco=True):
    pts = [Vector(q) for q in pts]
    lado, fino = Vector((larg / 2, 0, 0)), Vector((0.004, 0, 0))
    p.folha([[q - lado, q + lado] for q in pts], cor, 0.003, avesso='WinterShade')
    if not traco: return
    for a, b in zip(pts, pts[1:]):
        d = (b - a).normalized()
        n = Vector((0, d.z, -d.y)).normalized()
        if n.y < 0 and n.z < 0: n = -n
        para_frente(p, [tuple(a + fino + n * 0.0065), tuple(a - fino + n * 0.0065), tuple(b - fino + n * 0.0065), tuple(b + fino + n * 0.0065)], 'HullRed', normal=n)


@peca
def registrador(p, rng, cor='PlasterMint', papel=True):
    p.bloco(-0.36, 0, -0.3, 0.36, 0.08, 0.26, 'MetalDark')
    p.bloco(-0.38, 0.08, -0.32, 0.38, 0.92, 0.28, cor, 0.02)
    p.prisma([(-0.32, 0.92), (0.28, 0.92), (0.2, 1.3), (-0.32, 1.42)], 'x', -0.38, 0.38, cor, encolhe=0.012)
    with p.frame(0, 1.1, 0.247, 0, -11.9):
        p.bloco(-0.3, -0.13, -0.01, 0.3, 0.15, 0.012, 'ClothBlack', 0.006)
        p.torno([(0.04, -0.24), (0.04, 0.24)], 'EyeWhite', 10, (0, -0.08, 0.02), 'x')
        p.bloco(-0.22, -0.08, 0.01, 0.22, 0.12, 0.0265, 'Paper')
        for i in range(5): p.face([(-0.22, -0.05 + i * 0.036, 0.033), (0.22, -0.05 + i * 0.036, 0.033), (0.22, -0.048 + i * 0.036, 0.033), (-0.22, -0.048 + i * 0.036, 0.033)], 'PlasterSky')
        p.face([(-0.004, -0.08, 0.0395), (0.004, -0.08, 0.0395), (0.004, 0.12, 0.0395), (-0.004, 0.12, 0.0395)], 'HullRed')
        p.barra((0.24, 0.13, 0.05), (0.0, 0.03, 0.044), 0.006, 0.008, 'MetalLight')
    for i in range(3): p.torno([(0.032, 0.28), (0.026, 0.31)], ('HullRed', 'Black', 'Black')[i], 8, (-0.2 + i * 0.13, 0.78, 0), 'z')
    p.bloco(0.18, 0.74, 0.276, 0.3, 0.82, 0.29, 'ToxicGlow', em='g')
    if papel: fita_papel(p, [(0, 1.0, 0.31), (0, 0.9, 0.37), (0, 0.6, 0.41), (0, 0.3, 0.45), (0, 0.06, 0.52), (0, 0.02, 0.66), (0, 0.07, 0.86), (0, 0.02, 1.05), (0, 0.05, 1.22)], 0.42)
    p.solido(-0.38, 0, -0.32, 0.38, 1.36, 0.28)
    p.soltos = True


@peca
def monte_papel(p, rng, r=1.0, h=0.55, voltas=26, larg=0.42):
    camadas = max(5, round(h / 0.07))
    for i in range(camadas):
        t = i / (camadas - 1)
        q, n = r * (0.92 - 0.72 * t ** 1.2), 10
        y0, y1 = h * 0.86 * i / camadas, h * 0.86 * (i + 1) / camadas + 0.004
        fase, dx, dz = rng.random(), rng.uniform(-0.05, 0.05) * r, rng.uniform(-0.05, 0.05) * r
        anel = lambda f, y: [(dx + math.cos(math.tau * (s + fase) / n) * q * f * (1 + 0.13 * math.sin(s * 2.3 + i)), y + 0.012 * math.sin(s * 3.1 + i), dz + math.sin(math.tau * (s + fase) / n) * q * f * (1 + 0.13 * math.cos(s * 1.7 + i))) for s in range(n)]
        p.aneis([anel(1.0, y0), anel(1.03, (y0 + y1) / 2), anel(0.97, y1)], ('Paper', 'KhakiLight', 'EyeWhite')[i % 3], (i == 0, True))
    for i in range(voltas):
        a, q = i * 2.399 + rng.uniform(-0.2, 0.2), r * 0.98 * math.sqrt((i + 0.5) / voltas)
        base = h * 0.86 * (1 - max(0.0, (q / r - 0.2) / 0.76) ** (1 / 1.2)) if q > r * 0.2 else h * 0.86
        s, m = rng.uniform(0.1, 0.17), rng.randint(3, 5)
        with p.frame(math.cos(a) * q, max(0.004, base), math.sin(a) * q, rng.uniform(0, 360), rng.uniform(-6, 6), 0):
            sobe = 0.02 + 0.03 * rng.random()
            linhas = [(0, 0.012 + (sobe if k % 2 else 0.0), (k / m - 0.5) * s * m) for k in range(m + 1)]
            fita_papel(p, linhas, larg * rng.uniform(0.6, 0.95))
    p.soltos = True


@peca
def mural_velas(p, rng, w=4.2, h=2.0, passo=(0.2, 0.25), falta=0.03):
    nx, ny = int(w / passo[0]), int(h / passo[1])
    p.bloco(-w / 2 - 0.05, -h / 2 - 0.05, 0, w / 2 + 0.05, h / 2 + 0.05, 0.025, 'PlankDark', 0.006)
    for i in range(nx):
        for j in range(ny):
            if rng.random() < falta: continue
            x, y = (i - (nx - 1) / 2) * passo[0] + rng.uniform(-0.006, 0.006), (j - (ny - 1) / 2) * passo[1] + rng.uniform(-0.006, 0.006)
            q = lambda x0, x1, y0, y1, z, c: p.face([(x + x0, y + y0, z), (x + x1, y + y0, z), (x + x1, y + y1, z), (x + x0, y + y1, z)], c)
            q(-0.075, 0.075, -0.1, 0.1, 0.0315, 'EyeWhite')
            q(-0.06, 0.06, -0.055, 0.085, 0.038, 'CharLeatherDark')
            q(-0.012, 0.012, -0.045, 0.012, 0.0445, 'MushroomCream')
            p.face([(x - 0.01, y + 0.03, 0.0445), (x, y + 0.016, 0.0445), (x + 0.01, y + 0.03, 0.0445), (x, y + 0.062, 0.0445)], 'TorchGlow')
    p.soltos = True


@peca
def mesa_luz(p, rng, w=1.7, d=0.95, h=0.92, aceso=True, alumia=True):
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.05) - 0.03, 0, sz * (d / 2 - 0.05) - 0.03, sx * (w / 2 - 0.05) + 0.03, h - 0.12, sz * (d / 2 - 0.05) + 0.03, 'MetalPlateDark')
    p.bloco(-w / 2, h - 0.14, -d / 2, w / 2, h - 0.01, d / 2, 'LabWhite', 0.012)
    p.bloco(-w / 2 + 0.06, h - 0.02, -d / 2 + 0.06, w / 2 - 0.06, h, d / 2 - 0.06, 'EyeWhite', em='g' if aceso else 'k')
    for i in range(5):
        x, z, g = -w / 2 + 0.24 + i * (w - 0.48) / 4, rng.uniform(-0.18, 0.18), rng.uniform(-16, 16)
        with p.frame(x, h + 0.0015 + i * 0.0012, z, g):
            p.bloco(-0.11, 0, -0.15, 0.11, 0.007, 0.15, ('CharLens', 'KhakiLight', 'CharLens', 'Paper', 'CharLens')[i])
            with p.frame(0, 0.0135, 0, 0, -90): clausulas(p, 0, 0, 0, 0.07, 'EyeWhite' if i % 2 == 0 else 'Black', 2.6, quais=(i % 3,))
    p.torno([(0.05, h), (0.055, h + 0.05), (0.05, h + 0.06)], 'MetalDark', 10, (w / 2 - 0.2, 0, d / 2 - 0.2))
    if aceso and alumia: p.luz(0, h + 0.35, 0, 'EyeWhite', 6.5, 1.6, 0.05)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.ponto('tampo', w * 0.38, h + 0.002, -d * 0.3)
    p.soltos = True


@peca
def decalque(p, rng, w=1.0, h=1.3, quais=(0,), cor='CavernRockDark', papel_='CastleStoneLight', moldura='WoodDark', texto=''):
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.03, moldura, 0.006)
    p.bloco(-w / 2 + 0.05, -h / 2 + 0.05, 0.025, w / 2 - 0.05, h / 2 - 0.05, 0.0365, papel_)
    for i in range(4):
        x, y, a, b = (i % 2 - 0.5) * 0.44 * w, (i // 2 - 0.3) * 0.46 * h, w * rng.uniform(0.1, 0.17), h * rng.uniform(0.08, 0.14)
        p.face([(x + math.cos(math.tau * k / 7) * a * rng.uniform(0.8, 1.1), y + math.sin(math.tau * k / 7) * b * rng.uniform(0.8, 1.1), 0.043) for k in range(7)], 'CastleStone')
    n = len(quais)
    clausulas(p, 0, h * 0.06, 0.0495, min(w * 0.3, h * 0.36 / n * (1.0 if n == 1 else 0.9)), cor, 2.5, quais=quais, vertical=True)
    if texto: p.texto(texto, (0, -h / 2 + 0.13, 0.0495), 0.055, 'HullRed', largura=w - 0.2)


@peca
def raiox_elmo(p, rng, w=1.15, h=0.85):
    p.bloco(-w / 2, -h / 2, 0, w / 2, h / 2, 0.07, 'MetalPlate', 0.012)
    p.bloco(-w / 2 + 0.05, -h / 2 + 0.05, 0.062, w / 2 - 0.05, h / 2 - 0.05, 0.0765, 'PlasterSky', em='g')
    perfil = [(-0.11, -0.22), (0.11, -0.22), (0.13, -0.05), (0.125, 0.1), (0.08, 0.2), (0.0, 0.22), (-0.08, 0.2), (-0.125, 0.1), (-0.13, -0.05)]
    for lado in (-1, 1):
        x = lado * w * 0.23
        p.bloco(x - 0.2, -0.32, 0.076, x + 0.2, 0.32, 0.0835, 'CharLens')
        for a, b in zip(perfil, perfil[1:] + perfil[:1]): para_frente(p, [(x + a[0], a[1], 0.09), (x + b[0], b[1], 0.09), (x + b[0] * 0.88, b[1] * 0.88, 0.09), (x + a[0] * 0.88, a[1] * 0.88, 0.09)], 'EyeWhite')
        for s in (-1, 1): para_frente(p, [(x + s * 0.015, 0.05, 0.09), (x + s * 0.095, 0.05, 0.09), (x + s * 0.095, 0.075, 0.09), (x + s * 0.015, 0.075, 0.09)], 'SteelGrayLight')


@peca
def estante_reliquias(p, rng, w=2.6, d=0.7, h=2.7, niveis=4, cheia=0.62, cor='ClothNavy', viga_='PlasterOchre'):
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.03) - 0.03, 0, sz * (d / 2 - 0.03) - 0.03, sx * (w / 2 - 0.03) + 0.03, h, sz * (d / 2 - 0.03) + 0.03, cor)
        p.barra((sx * (w / 2 - 0.03), 0.2, -d / 2 + 0.06), (sx * (w / 2 - 0.03), h * 0.6, d / 2 - 0.06), 0.02, 0.03, cor)
    passo = (h - 0.2) / niveis
    livre = passo - 0.12
    for i in range(niveis):
        y = 0.14 + i * passo
        for s in (-1, 1): p.bloco(-w / 2 + 0.06, y - 0.07, s * (d / 2 - 0.03) - 0.018, w / 2 - 0.06, y, s * (d / 2 - 0.03) + 0.018, viga_)
        p.bloco(-w / 2 + 0.06, y - 0.012, -d / 2 + 0.05, w / 2 - 0.06, y + 0.008, d / 2 - 0.05, 'PlankLight')
        y += 0.008
        x = -w / 2 + 0.1
        while x < w / 2 - 0.3:
            larg = rng.uniform(0.24, 0.5)
            if x + larg > w / 2 - 0.08: break
            c = x + larg / 2
            x += larg + 0.03
            if rng.random() > cheia: continue
            t = rng.randrange(7)
            if t == 0:
                p.torno([(0.1, y), (0.13, y + 0.04), (0.125, y + 0.2), (0.07, y + 0.3), (0.02, y + 0.32)], rng.choice(('HollowSteel', 'HollowSteelDark', 'AgedGoldDark')), 8, (c, 0, 0.05), liso=False)
                p.bloco(c - 0.09, y + 0.15, 0.13, c + 0.09, y + 0.18, 0.176, 'Black')
            elif t == 1: p.torno([(0.05, y), (0.12, y + 0.1), (0.13, y + 0.2), (0.06, y + 0.3), (0.08, y + 0.36), (0.065, y + 0.36)], rng.choice(('Clay', 'CastleRoof', 'VerdigrisDark')), 9, (c, 0, 0))
            elif t == 2:
                for k in range(3): p.torno([(0.05, -d * 0.4), (0.05, d * 0.4)], ('CastleBanner', 'CastleRoof', 'PaintGreen')[k], 7, (c + (k - 1) * 0.105, y + 0.052, 0), 'z')
            elif t == 3 and livre > 0.42:
                with p.frame(c, y, 0.05, rng.uniform(-20, 20), -10): escudo_em(p, 0, 0.23, 0, 0.33)
            elif t == 4:
                p.torno([(0.05, y), (0.05, y + 0.012), (0.014, y + 0.03), (0.014, y + 0.1), (0.055, y + 0.15), (0.06, y + 0.22), (0.05, y + 0.22)], 'AgedGold', 8, (c - 0.07, 0, 0.1))
                p.torno([(0.04, y), (0.04, y + 0.012), (0.012, y + 0.03), (0.012, y + 0.08), (0.045, y + 0.12), (0.05, y + 0.18), (0.042, y + 0.18)], 'AgedGold', 8, (c + 0.08, 0, 0.02))
            else:
                a = min(livre * 0.8, rng.uniform(0.2, 0.34))
                p.bloco(c - larg * 0.46, y, -d * 0.38, c + larg * 0.46, y + a, d * 0.38, rng.choice(('KhakiLight', 'PlankLight', 'KhakiDark')), 0.01)
                p.bloco(c - 0.07, y + a * 0.35, d * 0.378, c + 0.07, y + a * 0.7, d * 0.38 + 0.008, 'EyeWhite')
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.soltos = True


@peca
def estatua_coberta(p, rng, h=2.1, cor='EyeWhite', corda=True, larga=1.0):
    n = 14
    linhas = []
    for t, r in ((0.0, 0.52), (0.04, 0.46), (0.25, 0.37), (0.5, 0.34), (0.66, 0.35), (0.76, 0.31), (0.83, 0.17), (0.9, 0.15), (0.97, 0.12), (1.0, 0.03)):
        dobra_ = 0.16 * (1 - t) ** 1.2
        linhas.append([(math.cos(math.tau * i / n) * r * larga * (1 + dobra_ * math.sin(i * math.tau * 3 / n * 1.7 + 1) + 0.05 * math.sin(i * 2.3 + t * 9)), t * h, math.sin(math.tau * i / n) * r * (1 + dobra_ * math.cos(i * 2.9)) * 0.92) for i in range(n)])
    p.aneis(linhas, cor, (False, True), liso=True)
    if corda:
        for y, r in ((h * 0.32, 0.4), (h * 0.62, 0.385)): p.cano([(math.cos(math.tau * i / 12) * r * larga, y + 0.02 * math.sin(i * 2), math.sin(math.tau * i / 12) * r * 0.96) for i in range(12)], 0.014, 'Rope', 4, fechado=True)
        with p.frame(0.0, h * 0.5, 0.36, 0, -6): p.bloco(-0.06, -0.08, 0, 0.06, 0.08, 0.008, 'KhakiLight')
    p.casco([(math.cos(math.tau * i / 8) * 0.38 * larga, y, math.sin(math.tau * i / 8) * 0.36) for i in range(8) for y in (0, h * 0.9)])
    p.soltos = True


@peca
def lembrancas(p, rng, w=1.8, h=1.9):
    p.bloco(-w / 2, 0, -0.25, w / 2, 0.75, 0.25, 'ClothNavy', 0.012)
    p.bloco(-w / 2 - 0.02, 0.75, -0.27, w / 2 + 0.02, 0.79, 0.27, 'PlankLight', 0.008)
    p.bloco(-w / 2, 0.79, -0.25, w / 2, h, -0.2, 'ClothNavy')
    p.bloco(-w / 2, h, -0.25, w / 2, h + 0.3, -0.12, 'AgedGold', 0.012)
    p.texto('LEMBRANÇAS', (0, h + 0.15, -0.1135), 0.16, 'CharLeatherDark')
    for j, y in enumerate((0.79, 1.18, 1.54)):
        if j: p.bloco(-w / 2 + 0.02, y - 0.025, -0.2, w / 2 - 0.02, y, 0.0, 'PlankLight')
        for i in range(6):
            x, z = -w / 2 + 0.2 + i * (w - 0.4) / 5, -0.08 if j else 0.02
            if rng.random() < 0.22: continue
            if j == 0:
                p.torno([(0.06, y), (0.06, y + 0.02)], 'CharLeatherDark', 8, (x, 0, z))
                p.torno([(0.035, y + 0.02), (0.04, y + 0.08), (0.028, y + 0.15), (0.004, y + 0.19)], 'VeilBlue', 7, (x, 0, z), em='g')
            elif j == 1: P.mv.caneca(p, x, y, z, rng.uniform(0, 90), 'EyeWhite')
            else:
                with p.frame(x, y, z, 0, -12):
                    p.bloco(-0.075, 0, -0.004, 0.075, 0.11, 0.004, 'EyeWhite')
                    p.bloco(-0.066, 0.01, 0.002, 0.066, 0.1, 0.0105, ('LumeBlueDeep', 'VeilDeep', 'CastleRoof')[i % 3])
                    p.face([(-0.014, 0.015, 0.017), (0.014, 0.015, 0.017), (0, 0.08, 0.017)], 'LumeCyan')
    for i in range(4): p.bloco(-w / 2 + 0.05 + i * (w - 0.1) / 4 + 0.02, 0.1, 0.244, -w / 2 + 0.05 + (i + 1) * (w - 0.1) / 4 - 0.02, 0.68, 0.262, 'CastleRoofDark', 0.01)
    p.bloco(-w / 2 - 0.01, 0, -0.26, w / 2 + 0.01, 0.075, 0.268, 'Black')
    placa_de(p, 'ESTIVE EM NADIR', (0, 0.42, 0.262), 0.075, 'EyeWhite', 'ClothNavy', parafuso='Brass')
    p.bloco(-w / 2 - 0.03, 0.72, -0.26, w / 2 + 0.03, 0.748, 0.278, 'AgedGoldDark', 0.008)
    p.solido(-w / 2, 0, -0.27, w / 2, 0.8, 0.27)
    p.solido(-w / 2, 0.8, -0.27, w / 2, h + 0.3, -0.1)
    p.soltos = True


@peca
def dias_sem_subir(p, rng, dias='044'):
    p.bloco(-0.95, -0.6, 0, 0.95, 0.6, 0.04, 'PaintGreen', 0.012)
    p.bloco(-0.89, -0.54, 0.034, 0.89, 0.54, 0.0465, 'EyeWhite')
    p.texto('ESTAMOS HÁ', (0, 0.38, 0.053), 0.13, 'PaintGreen')
    for i, c in enumerate(dias):
        x = 0.3 - i * 0.3
        p.bloco(x - 0.13, -0.17, 0.045, x + 0.13, 0.22, 0.065, 'Black', 0.008)
        p.texto(c, (x, 0.025, 0.0715), 0.27, 'EyeWhite')
    p.texto('DIAS SEM', (0, -0.29, 0.053), 0.1, 'PaintGreen')
    with p.frame(0, -0.44, 0.05, 0, 0, 2.2):
        p.bloco(-0.46, -0.075, 0, 0.46, 0.075, 0.008, 'KhakiLight')
        p.texto('SUBIR', (0, 0, 0.0145), 0.1, 'HullRed')


@peca
def corte_caverna(p, rng, w=2.8, h=2.2):
    b = 0.1 if w > 3.4 else 0.075
    p.bloco(-w / 2 + 0.01, -h / 2 + 0.01, 0, w / 2 - 0.01, h / 2 - 0.01, 0.03, 'WoodDark')
    for x0, y0, x1, y1 in ((-w / 2, -h / 2, w / 2, -h / 2 + b), (-w / 2, h / 2 - b, w / 2, h / 2), (-w / 2, -h / 2 + b - 0.01, -w / 2 + b, h / 2 - b + 0.01), (w / 2 - b, -h / 2 + b - 0.01, w / 2, h / 2 - b + 0.01)): p.bloco(x0, y0, 0.0, x1, y1, 0.078, 'PlankDark', 0.02)
    for x0, y0, x1, y1 in ((-w / 2 + b - 0.004, -h / 2 + b - 0.004, w / 2 - b + 0.004, -h / 2 + b + 0.014), (-w / 2 + b - 0.004, h / 2 - b - 0.014, w / 2 - b + 0.004, h / 2 - b + 0.004), (-w / 2 + b - 0.004, -h / 2 + b, -w / 2 + b + 0.014, h / 2 - b), (w / 2 - b - 0.014, -h / 2 + b, w / 2 - b + 0.004, h / 2 - b)): p.bloco(x0, y0, 0.03, x1, y1, 0.062, 'AgedGold')
    W, H, passo, z0 = w - 2 * b, h - 2 * b, 0.0041, 0.034
    postos = []

    def nivel(x0, y0, x1, y1):
        m = 1 + max([-1] + [n for a, c, d, e, n in postos if a < x1 - 0.004 and d > x0 + 0.004 and c < y1 - 0.004 and e > y0 + 0.004])
        postos.append((x0, y0, x1, y1, m))
        return z0 + passo * m

    def pinta(pts, cor, em='k'):
        us, vs = [q[0] for q in pts], [q[1] for q in pts]
        z = nivel(min(us), min(vs), max(us), max(vs))
        return frente(p, [(u, v, z) for u, v in pts], cor, em)

    def escreve(texto, u, v, t, cor, largura=None):
        l = largura_texto(texto, t)
        if largura and l > largura: t, l = t * largura / l, largura
        p.texto(texto, (u, v, nivel(u - l / 2, v - t * 0.6, u + l / 2, v + t * 0.6)), t, cor)
        return l
    margem = 0.03 * W
    q = lambda pts, cor, n, em='k': pinta([(W / 2 - x * W, -H / 2 + y * H) for x, y in pts], cor, em)
    q([(0, 0), (1, 0), (1, 1), (0, 1)], 'PlasterCream', 0)
    mx, my = margem / W, margem / H
    cx0, cx1, cy0, cy1 = mx, 1 - mx, 0.125, 0.86
    X, Y = lambda x: cx0 + (cx1 - cx0) * x, lambda y: cy0 + (cy1 - cy0) * y
    d = lambda pts, cor, n, em='k': q([(X(min(1, max(0, x))), Y(min(1, max(0, y)))) for x, y in pts], cor, n, em)
    q([(cx0 - 0.006, cy0 - 0.008), (cx1 + 0.006, cy0 - 0.008), (cx1 + 0.006, cy1 + 0.008), (cx0 - 0.006, cy1 + 0.008)], 'ClothNavy', 1)
    chao = 0.8
    d([(0, chao), (1, chao), (1, 1), (0, 1)], 'PlasterPeach', 2)
    d([(0, chao), (1, chao), (1, 0.9), (0, 0.9)], 'PlasterOchre', 3)
    for i in range(7):
        a0, a1 = math.pi * (i + 0.24) / 7, math.pi * (i + 0.76) / 7
        c, r = (0.52, chao), 0.62
        d([c, (c[0] + math.cos(a1) * r, chao + math.sin(a1) * r), (c[0] + math.cos(a0) * r, chao + math.sin(a0) * r)] if i not in (0, 6) else [c, (c[0] + math.cos(a1) * r * 0.75, chao + math.sin(a1) * r * 0.3), (c[0] + math.cos(a0) * r * 0.75, chao + math.sin(a0) * r * 0.3)], 'PlasterCream', 4)
    d([(0.52 + math.cos(math.pi * i / 10) * 0.075, chao + math.sin(math.pi * i / 10) * 0.075 * W * (cx1 - cx0) / (H * (cy1 - cy0))) for i in range(11)], 'JumpOrange', 5)
    d([(0, chao), (0.36, chao), (0.3, 0.86), (0.24, 0.93), (0.19, 0.9), (0.13, 0.965), (0.06, 0.89), (0, 0.92)], 'JungleGrassDark', 6)
    d([(0.13, 0.965), (0.165, 0.927), (0.14, 0.915), (0.118, 0.925), (0.1, 0.935)], 'EyeWhite', 7)
    d([(0.68, chao), (0.72, 0.835), (0.86, 0.85), (1, 0.835), (1, chao)], 'JungleGrass', 6)
    d([(0.36, chao), (0.68, chao), (0.68, chao + 0.014), (0.36, chao + 0.014)], 'WaterDeep', 6)
    d([(0, 0.8), (1, 0.8), (1, 0.0), (0, 0.0)], 'CharLeatherDark', 2)
    onda = lambda y, f, a: [(i / 12, y + math.sin(i * 1.3 + f) * a) for i in range(13)]
    for y, f, cor, n in ((0.8, 0, 'BarkLight', 3), (0.745, 1.0, 'WoodDark', 4), (0.68, 2.2, 'BarkDark', 5), (0.6, 0.4, 'CharLeatherDark', 6)):
        topo_ = onda(y, f, 0.0 if y == 0.8 else 0.012)
        d(topo_ + [(1, y - 0.09), (0, y - 0.09)], cor, n)
    for x, y, r in ((0.06, 0.7, 0.016), (0.42, 0.71, 0.013), (0.63, 0.66, 0.017), (0.95, 0.72, 0.014), (0.47, 0.63, 0.012), (0.9, 0.61, 0.012), (0.12, 0.61, 0.014)): d([(x + math.cos(math.tau * i / 6 + x * 9) * r, y + math.sin(math.tau * i / 6 + x * 9) * r * 1.3) for i in range(6)], 'CavernRockLight', 7)
    abobada = [(0.03, 0.06), (0.97, 0.06), (0.985, 0.2), (0.95, 0.33), (0.86, 0.43), (0.72, 0.51), (0.55, 0.545), (0.4, 0.54), (0.24, 0.5), (0.11, 0.4), (0.03, 0.27), (0.015, 0.16)]
    d([(0.5 + (x - 0.5) * 1.015, 0.3 + (y - 0.3) * 1.045) for x, y in abobada], 'CavernRock', 8)
    d(abobada, 'DeepBlue', 9)
    for i, (u, l) in enumerate(((0.2, 0.05), (0.31, 0.07), (0.6, 0.06), (0.67, 0.045), (0.76, 0.06), (0.14, 0.04))):
        y = 0.505 - 1.15 * (u - 0.47) ** 2 + 0.03
        d([(u - 0.016, y + 0.012), (u + 0.016, y + 0.012), (u + 0.002, y - l)], 'CavernRock', 10)
    for r, cor, n in ((0.2, 'CastleRoofDark', 10), (0.13, 'CastleRoof', 11)): d([(0.47 + math.cos(math.tau * i / 14) * r, 0.3 + math.sin(math.tau * i / 14) * r * 1.02) for i in range(14)], cor, n)
    d([(0.47 - 0.055, 0.12), (0.47 + 0.055, 0.12), (0.47 + 0.04, 0.44), (0.47, 0.52), (0.47 - 0.04, 0.44)], 'LumeBlueDeep', 13)
    d([(0.47 - 0.034, 0.12), (0.47 + 0.034, 0.12), (0.47 + 0.024, 0.4), (0.47, 0.475), (0.47 - 0.024, 0.4)], 'LumeBlue', 14)
    d([(0.47 - 0.013, 0.12), (0.47 + 0.013, 0.12), (0.47 + 0.009, 0.36), (0.47, 0.43), (0.47 - 0.009, 0.36)], 'LumeWhite', 15)
    d([(0.22, 0.06), (0.75, 0.06), (0.73, 0.125), (0.25, 0.125)], 'AquaDeep', 14)
    for i in range(4): d([(0.47 - 0.1 + i * 0.02, 0.116 - i * 0.014), (0.47 + 0.1 - i * 0.02, 0.116 - i * 0.014), (0.47 + 0.094 - i * 0.02, 0.109 - i * 0.014), (0.47 - 0.094 + i * 0.02, 0.109 - i * 0.014)], 'LumeCyan', 16)
    d([(0.02, 0.06), (0.29, 0.06), (0.27, 0.13), (0.235, 0.16), (0.21, 0.205), (0.1, 0.215), (0.05, 0.19), (0.016, 0.17)], 'CavernMossDark', 16)
    casa_ = lambda x, y, l, a, t, cor: (d([(x - l, y), (x + l, y), (x + l, y + a), (x - l, y + a)], 'CastleStoneLight', 17), d([(x - l * 1.3, y + a), (x + l * 1.3, y + a), (x, y + a + t)], cor, 18), d([(x - l * 0.35, y + a * 0.35), (x + l * 0.35, y + a * 0.35), (x + l * 0.35, y + a * 0.75), (x - l * 0.35, y + a * 0.75)], 'BlossomYellow', 18))
    for x, y, l, a, t, cor in ((0.075, 0.195, 0.014, 0.045, 0.035, 'CastleBanner'), (0.115, 0.205, 0.018, 0.055, 0.042, 'CastleRoof'), (0.152, 0.205, 0.0115, 0.105, 0.055, 'CastleBanner'), (0.188, 0.2, 0.016, 0.04, 0.035, 'CastleBanner'), (0.222, 0.165, 0.013, 0.036, 0.03, 'CastleRoof')): casa_(x, y, l, a, t, cor)
    d([(0.66, 0.06), (0.985, 0.06), (0.985, 0.2), (0.95, 0.225), (0.76, 0.215), (0.72, 0.17), (0.69, 0.13)], 'CavernRockDark', 16)
    d([(0.765, 0.213), (0.925, 0.213), (0.925, 0.27), (0.765, 0.27)], 'EyeWhite', 17)
    d([(0.76, 0.268), (0.93, 0.268), (0.93, 0.281), (0.76, 0.281)], 'HullRed', 18)
    for i in range(5): d([(0.777 + i * 0.03, 0.232), (0.795 + i * 0.03, 0.232), (0.795 + i * 0.03, 0.254), (0.777 + i * 0.03, 0.254)], 'ClothNavy' if i != 2 else 'BlossomYellow', 18)
    d([(0.845, 0.281), (0.861, 0.281), (0.861, 0.83), (0.845, 0.83)], 'Black', 15)
    for i in range(9): d([(0.842, 0.31 + i * 0.058), (0.864, 0.31 + i * 0.058), (0.864, 0.316 + i * 0.058), (0.842, 0.316 + i * 0.058)], 'AgedGold', 16)
    d([(0.838, 0.44), (0.868, 0.44), (0.868, 0.5), (0.838, 0.5)], 'JumpOrange', 17)
    d([(0.843, 0.462), (0.863, 0.462), (0.863, 0.488), (0.843, 0.488)], 'BlossomYellow', 18)
    d([(0.79, 0.838), (0.916, 0.838), (0.916, 0.885), (0.79, 0.885)], 'EyeWhite', 8)
    d([(0.785, 0.884), (0.921, 0.884), (0.853, 0.93)], 'HullRed', 9)
    for i in range(3): d([(0.805 + i * 0.037, 0.85), (0.823 + i * 0.037, 0.85), (0.823 + i * 0.037, 0.872), (0.805 + i * 0.037, 0.872)], 'ClothNavy', 9)
    d([(0.302, 0.46), (0.314, 0.46), (0.314, 0.83), (0.302, 0.83)], 'HullRed', 15)
    d([(0.298, 0.46), (0.318, 0.46), (0.308, 0.428)], 'MetalLight', 16)
    for s in (-1, 1): d([(0.308 + s * 0.032, 0.815), (0.308 + s * 0.026, 0.815), (0.308 + s * 0.002, 0.935), (0.308 + s * 0.008, 0.935)], 'MetalDark', 14)
    d([(0.288, 0.862), (0.328, 0.862), (0.328, 0.868), (0.288, 0.868)], 'MetalDark', 15)
    alto = min(0.036 * h, 0.105) if w > 3.4 else 0.034 * h

    def etiqueta(texto, x, y, cor='PlasterCream', letra='ClothNavy', f=1.0):
        t = alto * f
        l, a = largura_texto(texto, t) / 2 + t * 0.5, t * 0.95
        px, py = W / 2 - X(x) * W, -H / 2 + Y(y) * H
        px = max(-W / 2 + margem + l + 0.012, min(W / 2 - margem - l - 0.012, px))
        g = t * 0.13
        for e, c in ((0, letra), (g, cor)): pinta([(px - l + e, py - a + e), (px + l - e, py - a + e), (px + l - e, py + a - e), (px - l + e, py + a - e)], c)
        escreve(texto, px, py, t, letra)
    etiqueta('POÇO 2', 0.4, 0.755)
    etiqueta('412 M', 0.395, 0.6, 'HullRed', 'EyeWhite', 1.15)
    etiqueta('ELEVADOR 1', 0.72, 0.62)
    etiqueta('INSTITUTO', 0.7, 0.905)
    etiqueta('CANDEIA', 0.13, 0.42)
    etiqueta('O VÉU', 0.585, 0.385)
    etiqueta('NADIR', 0.845, 0.135, 'ClothNavy', 'PlasterCream', 1.15)
    etiqueta('LAGO', 0.47, 0.035 + 0.02, 'AquaDeep', 'EyeWhite', 0.9)
    for i in range(5):
        y = 0.8 - i * 0.18
        d([(0.0, y - 0.003), (0.022, y - 0.003), (0.022, y + 0.003), (0.0, y + 0.003)], 'PlasterCream', 12)
        if i == 1: escreve('100 M', W / 2 - X(0.065) * W, -H / 2 + Y(y) * H, alto * 0.8, 'PlasterCream')
    ht = H * 0.075
    lt = escreve('ESTAÇÃO NADIR', 0, -H / 2 + 0.935 * H, ht, 'HullRed', W * 0.8)
    for s in (-1, 1):
        a, c = s * (lt / 2 + 0.03 * W), s * (W / 2 - margem)
        if abs(c) - abs(a) > 0.08:
            for y in (0.922, 0.946): pinta([(a, -H / 2 + y * H - 0.006), (c, -H / 2 + y * H - 0.006), (c, -H / 2 + y * H + 0.006), (a, -H / 2 + y * H + 0.006)], 'ClothNavy')
    q([(cx0 - 0.006, 0.028), (cx1 + 0.006, 0.028), (cx1 + 0.006, 0.1), (cx0 - 0.006, 0.1)], 'HullRed', 1)
    escreve('INSTITUTO MERIDIANO  ·  CORTE DO TERRENO', 0, -H / 2 + 0.064 * H, H * 0.036, 'PlasterCream', W * 0.88)
    p.soltos = True


@peca
def relogio_ponto(p, rng):
    p.bloco(-0.2, 0.0, 0, 0.2, 0.5, 0.2, 'SteelGrayDark', 0.02)
    p.torno([(0.14, 0.2), (0.14, 0.212)], 'EyeWhite', 14, (0, 0.33, 0), 'z')
    for grau, c, g in ((-187.5, 0.075, 0.012), (0.0, 0.11, 0.008)): p.barra((0, 0.33, 0.2215), (-math.cos(math.radians(grau)) * c, 0.33 + math.sin(math.radians(grau)) * c, 0.2215), 0.004, g, 'Black')
    p.bloco(-0.08, 0.1, 0.195, 0.08, 0.13, 0.22, 'Black')
    for lado, cheio in ((-1, 0.9), (1, 0.12)):
        x0 = lado * 0.52
        p.bloco(x0 - 0.24, -0.35, 0, x0 + 0.24, 0.6, 0.05, 'PlankDark', 0.008)
        for i in range(2):
            for j in range(6):
                x, y = x0 - 0.11 + i * 0.22, 0.45 - j * 0.145
                p.bloco(x - 0.09, y - 0.05, 0.045, x + 0.09, y, 0.075, 'WoodLight')
                if rng.random() < cheio: p.bloco(x - 0.075, y - 0.03, 0.052, x + 0.075, y + 0.065, 0.062, ('Paper', 'KhakiLight')[(i + j) % 2])
        p.texto('SUBIU' if lado > 0 else 'EM NADIR', (x0, 0.545, 0.0565), 0.05, 'EyeWhite')
    p.soltos = True


@peca
def mesa_dupla(p, rng, w=3.0, d=1.25, h=0.8):
    m = 0.02
    p.prisma([(-w / 2, -d / 2 + 0.06), (-w / 2 + 0.1, -d / 2), (m, -d / 2), (m + 0.05, -0.2), (m - 0.05, 0.15), (m + 0.03, d / 2), (-w / 2 + 0.06, d / 2), (-w / 2, d / 2 - 0.1)], 'y', h - 0.16, h, 'CastleStoneLight')
    for z in (-d * 0.3, d * 0.3): p.prisma([(-w / 2 + 0.22, z - 0.12), (-w / 2 + 0.62, z - 0.12), (-w / 2 + 0.62, z + 0.12), (-w / 2 + 0.22, z + 0.12)], 'y', 0, h - 0.16, 'CastleStone')
    p.bloco(-w / 2 + 0.3, 0.1, -d * 0.2, -w / 2 + 0.54, h - 0.2, d * 0.2, 'CastleStoneDark')
    p.prisma([(m + 0.012, -d / 2), (w / 2, -d / 2), (w / 2, d / 2), (m + 0.042, d / 2), (m - 0.038, 0.15), (m + 0.062, -0.2)], 'y', h - 0.05, h - 0.004, 'SteelGrayLight')
    p.bloco(m + 0.12, h - 0.13, -d / 2 + 0.05, w / 2 - 0.05, h - 0.05, d / 2 - 0.05, 'SteelGrayDark')
    for z in (-1, 1): p.bloco(w / 2 - 0.12, 0, z * (d / 2 - 0.1) - 0.03, w / 2 - 0.06, h - 0.05, z * (d / 2 - 0.1) + 0.03, 'SteelGrayDark')
    p.bloco(m + 0.2, 0, -0.03, m + 0.26, h - 0.05, 0.03, 'SteelGrayDark')
    with p.frame(-w * 0.27, h + 0.0065, 0, 90, -90): clausulas(p, 0, 0, 0, 0.115, 'CavernRockDark', 2.6)
    for i in range(3): p.bloco(w * 0.16 + i * 0.012, h - 0.004 + i * 0.006, -0.16 - i * 0.01, w * 0.16 + 0.22 + i * 0.012, h + 0.002 + i * 0.006, 0.15 - i * 0.01, 'Paper')
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.ponto('papel', w * 0.38, h, 0.0)
    p.soltos = True


@peca
def escora(p, rng, w=2.8, h=2.6, cor='PlankDark', torta=0.0, trava=True):
    for s in (-1, 1): p.barra((s * w / 2, -0.1, 0), (s * (w / 2 - 0.12), h, 0.0), 0.2, 0.2, cor, 0.02)
    with p.frame(0, h + 0.08, 0, 0, 0, torta): p.bloco(-w / 2 - 0.2, -0.11, -0.12, w / 2 + 0.2, 0.11, 0.12, 'PlankLight' if rng.random() < 0.3 else cor, 0.02)
    if trava:
        for s in (-1, 1): p.barra((s * (w / 2 - 0.08), h - 0.55, 0), (s * (w / 2 - 0.6), h, 0), 0.1, 0.1, cor)
    for s in (-1, 1): p.casco([(s * w / 2 + dx, y, dz) for dx in (-0.12, 0.12) for dz in (-0.12, 0.12) for y in (0, h)])
    p.soltos = True


@peca
def guincho_mina(p, rng, cor='CastleRoof'):
    p.bloco(-1.1, 0, -0.8, 1.1, 0.16, 0.8, 'ConcreteDark', 0.02)
    for s in (-1, 1): p.prisma([(-0.6, 0.16), (0.6, 0.16), (0.24, 1.15), (-0.24, 1.15)], 'x', s * 0.62 - 0.05, s * 0.62 + 0.05, cor)
    p.torno([(0.5, -0.56), (0.5, -0.52), (0.33, -0.52), (0.33, 0.52), (0.5, 0.52), (0.5, 0.56)], cor, 16, (0, 0.95, 0), 'x', liso=False)
    p.torno([(0.43, -0.5), (0.43, 0.34)], 'MetalDark', 16, (0, 0.95, 0), 'x')
    for i in range(9): p.torno([(0.436, -0.47 + i * 0.09), (0.446, -0.44 + i * 0.09), (0.436, -0.41 + i * 0.09)], 'MetalLight', 16, (0, 0.95, 0), 'x', tampas=(False, False))
    p.torno([(0.28, 0.7), (0.28, 1.2)], 'SteelGrayLight', 12, (0, 0.55, 0), 'x')
    p.cano([(-0.1, 1.38, 0.1), (-0.1, 1.44, 0.6), (-0.1, 0.9, 2.2)], 0.022, 'MetalDark', 5)
    p.barra((-0.95, 0.16, 0.3), (-0.95, 1.1, 0.12), 0.04, 0.03, 'HullRed')
    p.bola((-0.95, 1.13, 0.11), 0.05, 'Black', 0)
    p.solido(-1.1, 0, -0.8, 1.1, 1.4, 0.8)


@peca
def andaime(p, rng, w=2.4, d=1.0, niveis=2, h=2.0, cor='SteelGrayLight', tabua='PlankLight'):
    for x in (-w / 2, w / 2):
        for z in (-d / 2, d / 2): p.cano([(x, 0, z), (x, h * niveis + 0.9, z)], 0.024, cor, 6)
    for i in range(niveis):
        y = (i + 1) * h
        for z in (-d / 2, d / 2):
            p.cano([(-w / 2, y - 0.05, z), (w / 2, y - 0.05, z)], 0.02, cor, 5)
            p.cano([(-w / 2, y + 0.9, z), (w / 2, y + 0.9, z)], 0.018, cor, 5)
            a, b = (-w / 2, w / 2) if (i + (z > 0)) % 2 else (w / 2, -w / 2)
            p.cano([(a, y - h + 0.1, z), (b, y - 0.1, z)], 0.016, cor, 5)
        for x in (-w / 2, w / 2):
            for q in (0.35, 0.7, 1.05, 1.4, 1.75): p.cano([(x, y - h + q, -d / 2), (x, y - h + q, d / 2)], 0.014, cor, 5)
        for k in range(3): p.bloco(-w / 2 - 0.12, y - 0.03, -d / 2 + 0.03 + k * (d - 0.06) / 3, w / 2 + 0.12, y + 0.015, -d / 2 + 0.01 + (k + 1) * (d - 0.06) / 3, tabua if (k + i) % 3 else 'PlankDark')
        p.solido(-w / 2, y - 0.05, -d / 2, w / 2, y + 0.015, d / 2)
    for x in (-w / 2, w / 2): p.solido(x - 0.04, 0, -d / 2, x + 0.04, h * niveis, d / 2)
    p.soltos = True


@peca
def tanque_lume(p, rng, h=6.4, r=1.5, estado='azul', nivel=0.7):
    cor, y0, y1 = cores_lume[estado], 1.6, h - 1.1
    for i in range(4):
        a = math.tau * i / 4 + math.pi / 4
        p.barra((math.cos(a) * r * 0.86, -0.3, math.sin(a) * r * 0.86), (math.cos(a) * r * 0.86, 1.3, math.sin(a) * r * 0.86), 0.24, 0.24, 'SteelGrayDark', 0.02)
    p.torno([(0.4, 0.75), (r * 0.98, 1.3), (r, h - 0.8), (r * 0.8, h - 0.25), (0.34, h), (0.34, h + 0.2)], 'SteelGrayLight', 20)
    for y in (1.4, h * 0.42, h * 0.62, h - 0.85): p.torno([(r * 1.0, y - 0.07), (r * 1.05, y - 0.05), (r * 1.05, y + 0.05), (r, y + 0.07)], 'CastleRoof', 20, liso=False)
    p.bloco(-0.17, y0, r * 0.95, 0.17, y1, r * 1.065, 'MetalDark', 0.01)
    if cor: p.bloco(-0.1, y0 + 0.08, r * 1.05, 0.1, y0 + 0.08 + (y1 - y0 - 0.16) * nivel, r * 1.075, cor, em='g')
    g = math.radians(42)
    fora, lado = Vector((math.sin(g), 0, math.cos(g))), Vector((math.cos(g), 0, -math.sin(g)))
    eixo_ = fora * (r + 0.2)
    topo_ = h - 0.8
    for s in (-1, 1):
        c = eixo_ + lado * s * 0.23
        fim = fora * r * 0.86 + lado * s * 0.23
        p.cano([(c.x, -0.05, c.z), (c.x, topo_ + 0.6, c.z), (fim.x, h - 0.4, fim.z)], 0.024, 'SteelGrayDark', 6, 0.12)
        p.torno([(0.05, -0.05), (0.05, 0.02)], 'MetalDark', 6, (c.x, 0, c.z), liso=False)
        for y in (1.4, h * 0.42, h * 0.62, topo_ - 0.05):
            p.cano([(c.x, y, c.z), tuple(c - fora * 0.24 + Vector((0, y, 0)))], 0.018, 'SteelGrayDark', 4)
    for i in range(int((topo_ - 0.3) / 0.3)):
        y = 0.3 + i * 0.3
        a, b = eixo_ - lado * 0.23, eixo_ + lado * 0.23
        p.cano([(a.x, y, a.z), (b.x, y, b.z)], 0.016, 'Hazard', 4)
    p.cano([(0, 0.8, 0), (0, 0.3, 0), (0, 0.3, r * 1.25), (0, -0.35, r * 1.25)], 0.12, 'MetalPlateDark', 8, 0.2)
    p.torno([(0.22, -0.05), (0.22, 0.05), (0.16, 0.07)], 'MetalDark', 10, (0, 0, r * 1.25), liso=False)
    p.casco([(math.cos(math.tau * i / 10) * r, y, math.sin(math.tau * i / 10) * r) for i in range(10) for y in (0, h)])
    p.soltos = True


catalogo['cadeira_giratoria'] = cadeira_leve
nobres.add('vagonete')
inteiras.update({'malote', 'prateleira_quatro', 'cadeira_leve', 'mostrador_elevador', 'painel_subidas', 'lugar_na_fila', 'tela_projecao', 'sinoptico', 'cesto_roupa', 'quadro_lampadas', 'cilindro_lume', 'vela_eterna', 'registrador', 'monte_papel', 'mural_velas', 'mesa_luz', 'decalque', 'raiox_elmo', 'lembrancas', 'dias_sem_subir', 'corte_caverna', 'relogio_ponto', 'mesa_dupla', 'tubo_lume', 'projetor'})
Kit.entram |= {'tubo_lume', 'escora', 'monte_papel', 'amarras', 'trilho_teto', 'para_choque', 'placa_giratoria'}
