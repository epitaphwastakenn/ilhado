from ZM_abismo_nucleo import *


def aro_y(p, r0, r1, y0, y1, cor, n=18, em='k', c=(0, 0)): p.laco([[(c[0] + math.cos(math.tau * i / n) * r, y, c[1] + math.sin(math.tau * i / n) * r) for i in range(n)] for r, y in ((r0, y0), (r1, y0), (r1, y1), (r0, y1))], cor, em=em)


@peca
def lustre_lume(p, rng, r=2.0, n=18, cai=2.4, h=0.95):
    y = -cai
    p.torno([(0.22, -0.1), (0.22, 0)], 'MetalDark', 10)
    p.cano([(0, -0.05, 0), (0, y + 0.75, 0)], 0.035, 'AgedGoldDark', 6)
    p.torno([(0.05, y + 0.62), (0.16, y + 0.7), (0.16, y + 0.78), (0.05, y + 0.86)], 'AgedGold', 10)
    for q, larg in ((r, 0.13), (r * 0.52, 0.1)):
        aro_y(p, q - larg, q + larg, y, y + 0.09, 'AgedGoldDark', n)
        aro_y(p, q - larg * 0.4, q + larg * 0.4, y + 0.09, y + 0.13, 'AgedGold', n)
    for i in range(6):
        a = math.tau * i / 6
        p.barra((math.cos(a) * 0.1, y + 0.72, math.sin(a) * 0.1), (math.cos(a) * r, y + 0.1, math.sin(a) * r), 0.045, 0.05, 'AgedGold')
        p.barra((math.cos(a) * r * 0.52, y + 0.05, math.sin(a) * r * 0.52), (math.cos(a) * r * 0.52, y + 0.44, math.sin(a) * r * 0.52), 0.035, 0.035, 'AgedGold')
    for q, m, alto in ((r, n, h), (r * 0.52, n // 2, h * 1.45)):
        for i in range(m):
            a = math.tau * (i + 0.5) / m
            x, z, t = math.cos(a) * q, math.sin(a) * q, rng.random()
            if t < 0.07: continue
            cor = 'NadirRed' if t < 0.26 else None if t < 0.42 else 'LumeCyan'
            p.torno([(0.05, y + 0.02), (0.075, y - 0.05), (0.075, y - 0.1)], 'AgedGold', 8, (x, 0, z))
            p.torno([(0.06, y - 0.1), (0.066, y - alto * 0.6), (0.045, y - alto * 0.86), (0.004, y - alto)], cor or 'WinterShade', 6, (x, 0, z), em='g' if cor else 'k', liso=False)
    p.luz(0, y - 0.7, 0, 'LumeCyan', 15, 2.7, 0.22, 1.2)


@peca
def cabeca_rei(p, rng, s=1.0, cor='CastleStone', luz='CastleStoneLight', escura='CastleStoneDark', coroa=True):
    with p.frame(0, 0, 0, 0, 0, 0, s):
        n = 14
        def anel_(y, rx, rf, rt, dz=0.0, q=1.0):
            pts = []
            for k in range(n):
                a = math.tau * k / n
                c, w = math.cos(a), math.sin(a)
                pts.append((math.copysign(abs(w) ** q, w) * rx, y, math.copysign(abs(c) ** q, c) * (rf if c > 0 else rt) + dz))
            return pts
        base_ = anel_(0.0, 0.6, 0.55, 0.62)
        base_ = [(x * rng.uniform(0.9, 1.1), rng.uniform(-0.12, 0.16), z * rng.uniform(0.9, 1.08)) for x, y, z in base_]
        p.aneis([base_, anel_(0.45, 0.58, 0.56, 0.62), anel_(0.62, 0.74, 0.72, 0.72, 0.05, 0.9), anel_(0.95, 0.84, 0.86, 0.84, 0.04, 0.86), anel_(1.4, 0.88, 0.88, 0.92, 0.02, 0.86), anel_(1.75, 0.87, 0.84, 0.94, 0.0, 0.88), anel_(2.1, 0.86, 0.86, 0.92), anel_(2.42, 0.78, 0.76, 0.82), anel_(2.62, 0.5, 0.5, 0.54), anel_(2.7, 0.1, 0.1, 0.1)], cor)
        p.casco([(math.cos(math.tau * i / 8) * 0.86, y, math.sin(math.tau * i / 8) * 0.86) for i in range(8) for y in (0, 2.7)])
        def casca(pts, c): p.k.hull(pts, c)
        casca([(sx * w, y, z) for sx in (-1, 1) for w, y, z in ((0.085, 1.72, 0.78), (0.075, 1.72, 0.98), (0.17, 1.2, 0.84), (0.13, 1.2, 1.17), (0.12, 1.12, 0.86))], luz)
        for lado in (-1, 1):
            casca([(lado * x, y, z) for x, y, z in ((0.1, 1.72, 0.8), (0.1, 1.86, 0.82), (0.12, 1.8, 1.02), (0.12, 1.7, 0.96), (0.66, 1.66, 0.5), (0.66, 1.84, 0.52), (0.62, 1.76, 0.72), (0.4, 1.9, 0.76), (0.4, 1.78, 0.94))], luz)
            casca([(lado * x, y, z) for x, y, z in ((0.17, 1.6, 0.8), (0.55, 1.58, 0.62), (0.36, 1.68, 0.76), (0.36, 1.47, 0.76), (0.36, 1.57, 0.93))], cor)
            p.barra((lado * 0.19, 1.555, 0.93), (lado * 0.52, 1.545, 0.755), 0.028, 0.03, escura)
            casca([(lado * x, y, z) for x, y, z in ((0.2, 1.3, 0.8), (0.62, 1.38, 0.5), (0.42, 1.42, 0.84), (0.5, 1.12, 0.7), (0.28, 1.12, 0.86))], cor)
            casca([(lado * x, y, z) for x, y, z in ((0.84, 1.22, -0.16), (0.84, 1.72, -0.16), (0.98, 1.34, -0.08), (1.0, 1.66, -0.12), (0.84, 1.24, 0.12), (0.84, 1.66, 0.14))], cor)
            casca([(lado * x, y, z) for x, y, z in ((0.02, 1.07, 0.92), (0.02, 1.14, 0.98), (0.46, 0.92, 0.72), (0.4, 1.06, 0.86), (0.36, 0.96, 0.96))], luz)
        p.barra((-0.24, 0.98, 0.935), (0.24, 0.98, 0.935), 0.05, 0.06, escura)
        for i in range(9):
            a = math.radians(-78 + 156 * i / 8)
            x, z = math.sin(a) * 0.72, math.cos(a) * 0.76 + 0.06
            comp = 0.62 + 0.42 * math.cos(a) + rng.uniform(-0.08, 0.08)
            alto = 0.94 if abs(a) < 0.5 else 1.16
            casca([(x + math.cos(a) * dx + math.sin(a) * dz, yy, z - math.sin(a) * dx + math.cos(a) * dz) for dx, dz, yy in ((-0.13, -0.05, alto), (0.13, -0.05, alto), (0, 0.16, alto - 0.06), (-0.11, 0.0, alto - comp * 0.6), (0.11, 0.0, alto - comp * 0.6), (0, 0.2, alto - comp * 0.55), (0.0, 0.1, alto - comp))], luz if i % 2 else cor)
        for i in range(8):
            a = math.radians(105 + 150 * i / 7)
            x, z = math.sin(a) * 0.84, math.cos(a) * 0.88
            casca([(x + math.cos(a) * dx + math.sin(a) * dz, yy, z - math.sin(a) * dx + math.cos(a) * dz) for dx, dz, yy in ((-0.17, -0.05, 2.0), (0.17, -0.05, 2.0), (0, 0.13, 1.96), (-0.15, 0.02, 0.9), (0.15, 0.02, 0.9), (0, 0.17, 0.95), (0.0, 0.05, 0.5 + 0.12 * (i % 3)))], cor if i % 2 else escura)
        if coroa:
            m = 16
            p.laco([[(math.sin(math.tau * i / m) * r, y, math.cos(math.tau * i / m) * r * 1.02) for i in range(m)] for r, y in ((0.84, 2.0), (0.98, 2.0), (1.02, 2.34), (0.88, 2.34))], 'AgedGoldDark')
            for i in range(m // 2):
                a = math.tau * i / (m // 2)
                if i in (3, 6): continue
                with p.frame(math.sin(a) * 0.95, 2.3, math.cos(a) * 0.97, math.degrees(a)): p.prisma([(-0.16, 0), (0.16, 0), (0.07, 0.3), (0, 0.62 if i % 2 == 0 else 0.42), (-0.07, 0.3)], 'z', -0.06, 0.06, 'AgedGoldDark')
                with p.frame(math.sin(a) * 1.0, 2.17, math.cos(a) * 1.02, math.degrees(a)): p.k.hull([(0, 0.12, 0.0), (0, -0.12, 0.0), (0.08, 0, 0.0), (-0.08, 0, 0.0), (0, 0, 0.08)], 'LumeBlue' if i else 'LumeCyan')
    p.soltos = True


@peca
def carreta(p, rng, comp=8.4, w=2.9, cor='CastleRoof', cabo=True):
    for s in (-1, 1): p.bloco(s * 0.55 - 0.1, 0.72, -comp / 2, s * 0.55 + 0.1, 0.98, comp / 2 - 1.0, 'MetalDark')
    p.bloco(-w / 2, 0.98, -comp / 2, w / 2, 1.12, comp / 2 - 1.8, cor, 0.02)
    for i in range(12): p.bloco(-w / 2 + 0.05, 1.115, -comp / 2 + 0.1 + i * (comp - 2.1) / 12, w / 2 - 0.05, 1.15, -comp / 2 + 0.02 + (i + 1) * (comp - 2.1) / 12, 'PlankDark' if i % 3 else 'PlankLight')
    p.prisma([(comp / 2 - 1.9, 0.98), (comp / 2 - 1.9, 1.12), (comp / 2 - 1.2, 1.55), (comp / 2 + 0.1, 1.55), (comp / 2 + 0.1, 1.36), (comp / 2 - 1.0, 1.36)], 'x', -0.7, 0.7, cor)
    for z in (-comp / 2 + 0.75, -comp / 2 + 1.75):
        for s in (-1, 1):
            for q in (0.0, 0.33): p.torno([(0.4, s * (w / 2 - 0.12 - q) - 0.13), (0.45, s * (w / 2 - 0.12 - q) - 0.09), (0.45, s * (w / 2 - 0.12 - q) + 0.09), (0.4, s * (w / 2 - 0.12 - q) + 0.13)], 'Rubber', 14, (0, 0.46, z), 'x')
            p.torno([(0.2, s * (w / 2) - 0.02), (0.2, s * (w / 2) + 0.03)], 'SteelGrayLight', 8, (0, 0.46, z), 'x')
        p.cano([(-w / 2 + 0.1, 0.46, z), (w / 2 - 0.1, 0.46, z)], 0.06, 'MetalDark', 6)
    for s in (-1, 1): p.bloco(s * 0.6 - 0.07, 0.0, comp / 2 - 1.6, s * 0.6 + 0.07, 0.98, comp / 2 - 1.45, 'MetalDark')
    for s in (-1, 1):
        p.bloco(s * (w / 2 - 0.2) - 0.1, 0.8, -comp / 2 - 0.03, s * (w / 2 - 0.2) + 0.1, 0.94, -comp / 2 + 0.01, 'HullRed')
        p.bloco(s * (w / 2) - 0.01, 0.99, -comp / 2 + 0.05, s * (w / 2) + 0.012, 1.09, comp / 2 - 1.85, 'Hazard')
    p.solido(-w / 2, 0.0, -comp / 2, w / 2, 1.15, comp / 2 - 1.8)
    p.solido(-0.7, 0.9, comp / 2 - 1.8, 0.7, 1.55, comp / 2 + 0.1)
    p.ponto('leito', 0, 1.15, -1.0)
    p.soltos = True


@peca
def coluna_ensaio(p, rng, estado='azul', data='02/87', h=3.0, r=0.42, trincada=False):
    p.torno([(r * 1.35, 0), (r * 1.35, 0.3), (r * 1.15, 0.42), (r * 1.15, 0.6)], 'CastleRoofDark', 14, liso=False)
    p.torno([(r * 1.15, h - 0.42), (r * 1.2, h - 0.3), (r * 1.2, h - 0.12), (r * 0.6, h)], 'CastleRoofDark', 14, liso=False)
    for i in range(4):
        a = math.tau * (i + 0.5) / 4
        p.cano([(math.cos(a) * r * 1.08, 0.5, math.sin(a) * r * 1.08), (math.cos(a) * r * 1.08, h - 0.3, math.sin(a) * r * 1.08)], 0.028, 'AgedGoldDark', 5)
    p.torno([(r * 0.5, 0.58), (r * 0.75, 0.64), (r * 0.4, 0.74)], 'CavernRockDark', 9)
    if estado == 'azul': lista, cores = 6, ('LumeCyan', 'LumeBlue', 'LumeWhite')
    elif estado == 'fundo': lista, cores = 6, ('LumeBlue', 'LumeBlueDeep', 'LumeCyan')
    elif estado == 'misto': lista, cores = 7, ('LumeBlueDeep', 'NadirRedDark', 'NadirRed')
    else: lista, cores = 9, ('NadirCrust', 'NadirRedDark', 'NadirRed')
    teto_ = h - 0.55
    for i in range(lista):
        a = math.tau * i / max(1, lista - 1)
        q = 0 if i == 0 else r * 0.36
        t = math.radians(3 if i == 0 else rng.uniform(4, 14))
        comp = (teto_ - 0.7) * (0.96 if i == 0 and estado != 'azul' else 0.7 if i == 0 else rng.uniform(0.25, 0.55))
        aceso = i % 3 == 1 and estado != 'vermelho'
        lasca(p, rng, (math.cos(a) * q, 0.66, math.sin(a) * q), (math.cos(a) * math.sin(t), math.cos(t), math.sin(a) * math.sin(t)), r * (0.3 if i == 0 else 0.17), comp, cores[0] if not aceso else cores[2], cores[1], cores[2], 0 if aceso else 2, em='g' if aceso else 'c')
    if estado == 'vermelho':
        for i in range(5):
            a = math.tau * i / 5
            lasca(p, rng, (math.cos(a) * r * 0.1, h * (0.26 + 0.075 * i), math.sin(a) * r * 0.1), (math.cos(a), rng.uniform(0.2, 0.9), math.sin(a)), 0.075, r + rng.uniform(0.3, 0.6), brasa=2)
    if not trincada: p.torno([(r, 0.6), (r, h - 0.42)], 'Glass', 14, em='v', tampas=(False, False))
    p.bloco(-0.2, 0.1, r * 1.28, 0.2, 0.28, r * 1.37, 'EyeWhite')
    p.texto(data, (0, 0.19, r * 1.37 + 0.0065), 0.1, 'ClothNavy', largura=0.36)
    p.casco([(math.cos(math.tau * i / 8) * r * 1.2, y, math.sin(math.tau * i / 8) * r * 1.2) for i in range(8) for y in (0, h)])
    p.soltos = True


@peca
def portico_armadura(p, rng, aceso=True):
    for s in (-1, 1):
        p.bloco(s * 1.05 - 0.06, 0, -0.6, s * 1.05 + 0.06, 0.1, 0.6, 'MetalPlateDark')
        p.bloco(s * 1.05 - 0.06, 0.1, -0.06, s * 1.05 + 0.06, 2.75, 0.06, 'MetalPlateDark')
        p.barra((s * 1.05, 0.1, -0.5), (s * 1.05, 1.1, -0.02), 0.05, 0.05, 'MetalPlateDark')
        p.barra((s * 1.05, 0.1, 0.5), (s * 1.05, 1.1, 0.02), 0.05, 0.05, 'MetalPlateDark')
    p.bloco(-1.14, 2.75, -0.08, 1.14, 2.9, 0.08, 'MetalPlateDark')
    with p.frame(0, 0.42, 0): armadura_em(p, rng, 'solta', 'HollowSteel', 'AgedGold', aceso, False, 'CastleBanner')
    for s in (-1, 1):
        p.cano([(s * 0.21, 1.98, 0), (s * 0.3, 2.76, 0)], 0.012, 'MetalLight', 4)
        p.cano([(s * 0.34, 1.36, 0.05), (s * 1.0, 1.7, 0)], 0.012, 'MetalLight', 4)
        p.cano([(s * 0.15, 0.55, 0.0), (s * 1.0, 0.3, 0)], 0.012, 'MetalLight', 4)
    for i in range(6):
        a = (i - 2.5) * 0.09
        p.cano([(a, 1.7 - 0.02 * i, 0.17), (a * 2.4, 1.9, 0.5), (0.8 + 0.03 * i, 2.7, 0.12)], 0.007, ('HullRed', 'ClothBlue', 'ClothYellow')[i % 3], 3)
    p.casco([(x, y, z) for x in (-0.4, 0.4) for y in (0.4, 2.3) for z in (-0.25, 0.3)])
    for s in (-1, 1): p.solido(s * 1.05 - 0.07, 0, -0.5, s * 1.05 + 0.07, 2.9, 0.5)
    p.soltos = True


@peca
def cela_vidro(p, rng, w=2.4, d=2.4, h=2.9, quebrada=False, porta_=True):
    p.bloco(-w / 2, 0, -d / 2, w / 2, 0.1, d / 2, 'MetalPlateDark')
    p.bloco(-w / 2, h - 0.2, -d / 2, w / 2, h, d / 2, 'CastleRoofDark', 0.02)
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.05) - 0.05, 0.1, sz * (d / 2 - 0.05) - 0.05, sx * (w / 2 - 0.05) + 0.05, h - 0.2, sz * (d / 2 - 0.05) + 0.05, 'AgedGoldDark')
        p.bloco(sx * (w / 2 - 0.05) - 0.03, 0.1, -d / 2 + 0.1, sx * (w / 2 - 0.05) + 0.03, h - 0.2, d / 2 - 0.1, 'Glass', em='v')
    p.bloco(-w / 2 + 0.1, 0.1, -d / 2 + 0.02, w / 2 - 0.1, h - 0.2, -d / 2 + 0.08, 'Glass', em='v')
    if quebrada:
        for i in range(11):
            x = -w / 2 + 0.14 + (w - 0.28) * i / 10
            a = rng.uniform(0.15, 0.75)
            p.prisma([(x - 0.11, 0.1), (x + 0.11, 0.1), (x + rng.uniform(-0.08, 0.08), a)], 'z', d / 2 - 0.06, d / 2 - 0.04, 'Glass', em='v')
            if i % 2: p.prisma([(x - 0.11, h - 0.2), (x + rng.uniform(-0.08, 0.08), h - 0.2 - a), (x + 0.11, h - 0.2)], 'z', d / 2 - 0.06, d / 2 - 0.04, 'Glass', em='v')
    else: p.bloco(-w / 2 + 0.1, 0.1, d / 2 - 0.08, w / 2 - 0.1, h - 0.2, d / 2 - 0.02, 'Glass', em='v')
    p.bloco(-w * 0.3, h - 0.215, -0.08, w * 0.3, h - 0.2, 0.08, 'LumeWhite', em='g')
    p.solido(-w / 2, 0, -d / 2, w / 2, 0.1, d / 2)
    for sx in (-1, 1): p.solido(sx * (w / 2 - 0.05) - 0.05, 0, -d / 2, sx * (w / 2 - 0.05) + 0.05, h, d / 2)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, -d / 2 + 0.1)
    if not quebrada: p.solido(-w / 2, 0, d / 2 - 0.1, w / 2, h, d / 2)
    p.soltos = True


@peca
def bolo(p, rng, r=0.3):
    p.torno([(r * 1.25, 0), (r * 1.25, 0.012)], 'PlasterSky', 16)
    p.torno([(r, 0.012), (r, 0.12), (r * 0.99, 0.125)], 'EyeWhite', 16, liso=False)
    p.torno([(r * 0.66, 0.125), (r * 0.66, 0.22)], 'EyeWhite', 16, liso=False)
    p.torno([(r * 1.012, 0.05), (r * 1.012, 0.075)], 'CastleRoof', 16, tampas=(False, False))
    for i in range(7):
        a = math.tau * i / 7
        p.torno([(0.008, 0.22), (0.008, 0.29)], ('ClothRed', 'ClothYellow', 'ClothBlue')[i % 3], 5, (math.cos(a) * r * 0.5, 0, math.sin(a) * r * 0.5))
    p.soltos = True


@trecho
def faixa_festa(p, rng, pontos=((0, 0, 0), (4, 0, 0)), texto='FELIZ ANIVERSÁRIO', cai=0.35):
    a, b = Vector(pontos[0]), Vector(pontos[1])
    L = (b - a).length
    linha = lambda t: a.lerp(b, t) - Vector((0, cai * 4 * t * (1 - t), 0))
    p.cano([linha(i / 16) for i in range(17)], 0.011, 'Rope', 4)
    yaw = math.degrees(math.atan2(-(b - a).z, (b - a).x)) + 180
    passo = min(0.4, L / (len(texto) + 1.5))
    cores = ('CastleBanner', 'AgedGold', 'CastleRoof', 'PaintGreen')
    letra = {'AgedGold': 'CharLeatherDark'}
    meio = [((len(texto) - 1) / 2 - i) * passo / L + 0.5 for i in range(len(texto))]

    def bandeira(t, w, h, cor, c, rabo):
        q, r = linha(t), linha(min(1.0, t + 0.01))
        inclina = math.degrees(math.atan2(r.y - q.y, 0.01 * L))
        with p.frame(q.x, q.y, q.z, yaw + 180, 0, inclina * 0.8 + rng.uniform(-3, 3)):
            p.bloco(-w + 0.004, -0.034, -0.016, w - 0.004, 0.018, 0.016, mv.tom(cor), 0.0)
            pol = [(-w, -0.02), (w, -0.02), (w, -h), (0, -h + rabo), (-w, -h)] if rabo > 0 else [(-w, -0.02), (w, -0.02), (0, -h)]
            p.prisma(pol, 'z', -0.006, 0.006, cor)
            if c:
                p.texto(c, (0, -h * 0.47, 0.0115), h * 0.52, letra.get(cor, 'EyeWhite'), largura=w * 1.6)
    k = 0
    for t, c in zip(meio, texto):
        if c == ' ': continue
        bandeira(t, passo * 0.42, 0.42, cores[k % 4], c, 0.07)
        k += 1
    for sinal in (-1, 1):
        t = min(meio) if sinal < 0 else max(meio)
        k = 0
        while True:
            t += sinal * 0.36 / L
            if not 0.02 < t < 0.98: break
            bandeira(t, 0.135, 0.3, cores[(k + 2) % 4], '', 0)
            k += 1
    for q in (a, b):
        p.torno([(0.035, 0), (0.035, 0.012), (0.012, 0.016), (0.012, 0.03)], 'MetalLight', 7, tuple(q - Vector((0, 0.015, 0))), liso=False)
    p.soltos = True


@peca
def varal(p, rng, w=3.0, n=6):
    p.cano([(-w / 2, 0, 0), (0, -0.09, 0), (w / 2, 0, 0)], 0.006, 'Rope', 4)
    for i in range(n):
        x = -w / 2 + (i + 0.7) * w / (n + 0.4)
        l, h = rng.uniform(0.2, 0.3), rng.uniform(0.45, 0.8)
        c = rng.choice(('ClothWhite', 'ClothNavy', 'PlasterSky', 'ClothOlive', 'CastleBanner', 'EyeWhite'))
        p.folha([[(x + u * l * (1 + 0.06 * k), -0.05 - h * k / 3, 0.03 * math.sin(u * 3 + k * 1.7) * k * 0.6) for u in (-1, -0.4, 0.4, 1)] for k in range(4)], c, 0.008)
        for s in (-1, 1): p.bloco(x + s * l * 0.7 - 0.008, -0.09, -0.012, x + s * l * 0.7 + 0.008, 0.0, 0.012, 'WoodLight')
    p.soltos = True


@peca
def britador(p, rng, cor='CastleRoof'):
    escuro = mv.tom(cor)
    for sx in (-1, 1):
        for sz in (-1, 1):
            p.bloco(sx * 1.25 - 0.13, 0.05, sz * 0.95 - 0.13, sx * 1.25 + 0.13, 2.05, sz * 0.95 + 0.13, 'MetalPlateDark', 0.022)
            p.bloco(sx * 1.25 - 0.22, 0, sz * 0.95 - 0.22, sx * 1.25 + 0.22, 0.06, sz * 0.95 + 0.22, 'MetalDark', 0.015)
            for q in (-1, 1): p.torno([(0.03, 0), (0.03, 0.03), (0.02, 0.04)], 'MetalLight', 6, (sx * 1.25 + q * 0.17, 0.06, sz * 0.95 + q * 0.17), liso=False)
        p.barra((sx * 1.25, 0.35, -0.9), (sx * 1.25, 1.85, 0.9), 0.09, 0.07, 'MetalDark')
        p.barra((sx * 1.25, 1.85, -0.9), (sx * 1.25, 0.35, 0.9), 0.07, 0.09, 'MetalDark')
    for sz in (-1, 1): p.barra((-1.2, 1.7, sz * 0.95), (1.2, 1.7, sz * 0.95), 0.12, 0.14, 'MetalPlateDark', 0.012)
    p.bloco(-1.45, 2.0, -1.15, 1.45, 3.02, 1.15, cor, 0.045)
    p.bloco(-1.52, 2.98, -1.22, 1.52, 3.12, 1.22, escuro, 0.03)
    p.bloco(-1.52, 1.98, -1.22, 1.52, 2.1, 1.22, escuro, 0.03)
    for x in (-0.95, 0.95):
        for s in (-1, 1): p.bloco(x - 0.05, 2.08, s * 1.15 - 0.05, x + 0.05, 3.0, s * 1.15 + 0.05, escuro, 0.012)
    def caixa_(y, wx, wz, c=0.16): return [(-wx + c, y, -wz), (wx - c, y, -wz), (wx, y, -wz + c), (wx, y, wz - c), (wx - c, y, wz), (-wx + c, y, wz), (-wx, y, wz - c), (-wx, y, -wz + c)]
    p.aneis([caixa_(3.1, 1.0, 0.82), caixa_(4.12, 1.72, 1.36), caixa_(4.12, 1.8, 1.44), caixa_(4.26, 1.8, 1.44), caixa_(4.26, 1.66, 1.3), caixa_(3.6, 1.24, 0.98)], lambda i, s: 'SteelGrayLight' if i == 0 else 'Hazard' if i in (1, 2, 3) and s % 2 == 0 else 'SteelGrayDark' if i in (1, 2, 3) else 'SteelGrayDark', (True, True))
    for s in (-1, 1):
        for x in (-0.6, 0.0, 0.6): p.barra((x * 0.85, 3.12, s * 0.84), (x * 1.35, 4.12, s * 1.4), 0.07, 0.06, 'SteelGrayDark')
        for z in (-0.4, 0.4): p.barra((s * 1.02, 3.12, z * 0.8), (s * 1.76, 4.12, z * 1.35), 0.06, 0.07, 'SteelGrayDark')
    monte_pedras(p, rng, 1.42, 1.12, 3.72, 0.78, 26, ('CavernRock', 'CavernRockLight', 'SlateRock', 'CavernRockDark'), (0.19, 0.36), 0.35)
    p.aneis([caixa_(1.2, 0.42, 0.32, 0.06), caixa_(1.2, 0.46, 0.36, 0.06), caixa_(1.42, 0.46, 0.36, 0.06), caixa_(2.0, 0.85, 0.68, 0.1)], 'SteelGrayDark', (True, True))
    for s in (-1, 1):
        x = s * 1.66
        p.torno([(0.78, x - 0.08), (1.0, x - 0.1), (1.03, x - 0.07), (1.03, x + 0.07), (1.0, x + 0.1), (0.78, x + 0.08), (0.78, x - 0.08)], 'HullRed', 20, (0, 2.55, 0), 'x', (False, False), liso=False)
        for i in range(6):
            a = math.tau * i / 6 + 0.2
            p.barra((x, 2.55 + math.cos(a) * 0.14, math.sin(a) * 0.14), (x, 2.55 + math.cos(a) * 0.82, math.sin(a) * 0.82), 0.09, 0.13, 'HullRed')
        p.torno([(0.13, x - 0.17), (0.2, x - 0.14), (0.2, x + 0.14), (0.13, x + 0.17)], 'MetalDark', 10, (0, 2.55, 0), 'x', liso=False)
        p.torno([(0.26, s * 1.45 - 0.06), (0.26, s * 1.45 + 0.06)], 'MetalDark', 10, (0, 2.55, 0), 'x', liso=False)
    p.cano([(-1.88, 2.55, 0), (1.88, 2.55, 0)], 0.09, 'MetalLight', 8)
    placa_de(p, 'PERIGO', (0, 2.56, 1.15), 0.27, 'Hazard', 'Black', fundo=0.03, parafuso='MetalDark')
    p.bloco(-0.75, 2.05, -1.95, 0.05, 2.12, -1.15, 'MetalDark', 0.012)
    p.torno([(0.24, -0.72), (0.28, -0.68), (0.28, -0.08), (0.2, -0.04), (0.06, -0.02), (0.06, 0.1)], 'PaintGreen', 12, (0, 2.4, -1.6), 'x', liso=False)
    for i in range(5): p.torno([(0.285, 0), (0.3, 0.01), (0.3, 0.03), (0.285, 0.04)], 'PaintGreen', 12, (-0.6 + i * 0.1, 2.4, -1.6), 'x', (False, False), liso=False)
    p.solido(-1.45, 2.0, -1.15, 1.45, 4.2, 1.15)
    for sx in (-1, 1): p.solido(sx * 1.25 - 0.14, 0, -1.1, sx * 1.25 + 0.14, 2.1, 1.1)
    p.soltos = True


@trecho
def esteira(p, rng, pontos=((0, 0.6, 0), (0, 2.6, 6)), w=0.8, cor='CastleRoof', carga='rocha', pes=True, piso=0.0):
    a, b = Vector(pontos[0]), Vector(pontos[1])
    d = b - a
    comp = math.hypot(d.x, d.z)
    yaw, inclina = math.degrees(math.atan2(d.x, d.z)), math.degrees(math.atan2(d.y, comp))
    L_ = d.length
    escuro = mv.tom(cor)
    m = w / 2
    with p.frame(a.x, a.y, a.z, yaw, -inclina):
        for s in (-1, 1):
            x = s * (m + 0.07)
            p.bloco(x - 0.018, -0.2, -0.16, x + 0.018, 0.0, L_ + 0.16, cor, 0.0)
            for y in (-0.2, 0.0): p.bloco(x - 0.02 if s > 0 else x - 0.05, y - 0.014, -0.166, x + 0.05 if s > 0 else x + 0.02, y + 0.014, L_ + 0.166, escuro)
            p.aneis([[(s * (m + 0.02), 0.0, z), (s * (m + 0.05), 0.0, z), (s * (m + 0.17), 0.17, z), (s * (m + 0.14), 0.185, z)] for z in (0.25, L_ - 0.35)], escuro)
            n = max(2, round(L_ / 1.1))
            for i in range(n): p.bloco(x - 0.028 if s > 0 else x - 0.045, -0.19, L_ * (i + 0.5) / n - 0.03, x + 0.042 if s > 0 else x + 0.028, -0.01, L_ * (i + 0.5) / n + 0.03, escuro)
            for z in (0.0, L_): p.bloco(x - 0.04, -0.17, z - 0.1, x + 0.055 * (1 if s > 0 else 1), -0.03, z + 0.1, 'MetalDark', 0.012)
        calha = lambda z, y: [(-m, y + 0.075, z), (-m * 0.62, y + 0.004, z), (m * 0.62, y + 0.004, z), (m, y + 0.075, z), (m, y + 0.055, z), (m * 0.6, y - 0.018, z), (-m * 0.6, y - 0.018, z), (-m, y + 0.055, z)]
        n = max(3, round(L_ / 0.9))
        linhas = [[(q[0], -0.0 + (q[1]) * 0.25 + 0.006, q[2]) for q in calha(0.0, 0.0)]] + [calha(0.35 + (L_ - 0.7) * i / n, 0.0) for i in range(n + 1)] + [[(q[0], q[1] * 0.25 + 0.006, q[2]) for q in calha(L_, 0.0)]]
        p.aneis(linhas, 'Rubber')
        p.bloco(-m, -0.212, -0.02, m, -0.196, L_ + 0.02, 'Rubber')
        for z in (0, L_):
            p.torno([(0.095, -m), (0.095, m)], 'Rubber', 12, (0, -0.1, z), 'x', liso=False)
            p.torno([(0.032, -m - 0.14), (0.032, m + 0.14)], 'MetalLight', 7, (0, -0.1, z), 'x', liso=False)
        n = max(2, int(L_ / 1.1))
        for i in range(n):
            z = (i + 0.5) * L_ / n
            p.torno([(0.036, -m * 0.6), (0.036, m * 0.6)], 'MetalLight', 7, (0, -0.056, z), 'x', liso=False)
            for s in (-1, 1): p.cano([(s * m * 0.62, -0.05, z), (s * m * 1.02, 0.018, z)], 0.034, 'MetalLight', 7, liso=False)
            p.bloco(-m - 0.05, -0.12, z - 0.025, m + 0.05, -0.09, z + 0.025, 'MetalDark')
        p.bloco(m + 0.12, -0.24, L_ - 0.32, m + 0.4, 0.04, L_ + 0.0, 'PaintGreen', 0.03)
        p.torno([(0.13, 0), (0.14, 0.02), (0.14, 0.34), (0.1, 0.38)], 'PaintGreen', 10, (m + 0.26, -0.1, L_ - 0.68), 'z', liso=False)
        nomes = ('CavernRock', 'CavernRockLight', 'SlateRock', 'CavernRockDark') if carga == 'rocha' else ('NadirCrust', 'CavernRockDark', 'NadirRedDark')
        z = 0.45
        while z < L_ - 0.4:
            t = rng.uniform(0.07, 0.17)
            x = rng.uniform(-1, 1) * max(0.02, m * 0.62 - t * 0.6)
            pedra_solta(p, rng, (x, t * 0.55 + 0.012, z), t, rng.choice(nomes))
            if rng.random() < 0.6: pedra_solta(p, rng, (-x * 0.8, 0.055, z + rng.uniform(-0.12, 0.12)), t * 0.55, rng.choice(nomes))
            if rng.random() < 0.28: lasca(p, rng, (x, t * 0.8, z), (rng.uniform(-0.6, 0.6), 1, rng.uniform(-0.6, 0.6)), 0.045, 0.24, 'LumeBlue' if carga == 'rocha' else 'NadirCrust', 'LumeBlueDeep' if carga == 'rocha' else 'NadirRedDark', 'LumeCyan' if carga == 'rocha' else 'NadirRed')
            z += rng.uniform(0.2, 0.42)
    if pes:
        n = max(2, int(L_ / 2.6) + 1)
        for i in range(n):
            q = a.lerp(b, (i + 0.3) / n)
            u = Vector((d.z, 0, -d.x)).normalized() * (w / 2 + 0.07)
            if q.y - piso < 0.35: continue
            pe = [(q.x + u.x * s * 1.3, piso, q.z + u.z * s * 1.3) for s in (-1, 1)]
            topo = [tuple(q + u * s - Vector((0, 0.12, 0))) for s in (-1, 1)]
            for s in (0, 1):
                p.barra(topo[s], pe[s], 0.08, 0.08, 'MetalPlateDark', 0.01)
                p.bloco(pe[s][0] - 0.11, piso, pe[s][2] - 0.11, pe[s][0] + 0.11, piso + 0.025, pe[s][2] + 0.11, 'MetalDark')
            alto = q.y - 0.12 - piso
            meio = lambda s, t: tuple(Vector(pe[s]).lerp(Vector(topo[s]), t))
            p.barra(meio(0, 0.3), meio(1, 0.3), 0.05, 0.05, 'MetalPlateDark')
            if alto > 0.9:
                p.barra(meio(0, 0.32), meio(1, 0.88), 0.04, 0.04, 'MetalPlateDark')
                p.barra(meio(1, 0.32), meio(0, 0.88), 0.04, 0.04, 'MetalPlateDark')
    n = Vector((d.z, 0, -d.x)).normalized() * (w / 2 + 0.08)
    p.casco([tuple(q + n * s + Vector((0, yy, 0))) for q in (a, b) for s in (-1, 1) for yy in (-0.25, 0.1)])
    p.soltos = True


@peca
def trilho_teto(p, rng, w=10.0, cor='Hazard', gancho=3.0, carro=0.0, sobe=0.1):
    x = carro
    for q in (-0.46, -0.16, 0.16, 0.46): p.bloco(q * w - 0.05, -0.05, -0.05, q * w + 0.05, sobe + 0.03, 0.05, 'MetalDark')
    p.bloco(-w / 2, -0.34, -0.09, w / 2, -0.3, 0.09, cor)
    p.bloco(-w / 2, -0.06, -0.09, w / 2, -0.02, 0.09, cor)
    p.bloco(-w / 2, -0.305, -0.02, w / 2, -0.055, 0.02, cor)
    p.bloco(x - 0.35, -0.62, -0.17, x + 0.35, -0.36, 0.17, 'MetalPlateDark', 0.02)
    for s in (-1, 1): p.torno([(0.09, s * 0.12 - 0.02), (0.09, s * 0.12 + 0.02)], 'MetalDark', 8, (x + s * 0.2, -0.34, 0), 'z')
    p.cano([(x, -0.5, 0), (x, -gancho + 0.2, 0)], 0.018, 'MetalLight', 5)
    p.bloco(x - 0.1, -gancho + 0.1, -0.06, x + 0.1, -gancho + 0.32, 0.06, 'Hazard', 0.01)
    p.cano([(x, -gancho + 0.1, 0), (x + 0.02, -gancho - 0.02, 0), (x + 0.1, -gancho - 0.1, 0), (x, -gancho - 0.17, 0), (x - 0.09, -gancho - 0.08, 0)], 0.022, 'MetalDark', 6)
    p.soltos = True


@peca
def para_choque(p, rng, bitola=0.6):
    for s in (-1, 1):
        x = s * bitola / 2
        p.cano([(x, 0.102, -0.7), (x, 0.102, -0.3), (x, 0.17, -0.06), (x, 0.4, 0.14)], 0.026, 'Rust', 6)
        p.bloco(x - 0.05, 0.0, 0.12, x + 0.05, 0.66, 0.24, 'MetalDark', 0.01)
        p.cano([(x, 0.58, 0.22), (x, 0.05, 0.95)], 0.03, 'MetalDark', 6)
        p.bloco(x - 0.08, 0.0, 0.86, x + 0.08, 0.06, 1.02, 'MetalDark', 0.005)
    p.bloco(-0.56, 0.36, -0.06, 0.56, 0.64, 0.12, 'WoodDark', 0.015)
    for i in range(7):
        x0 = -0.56 + i * 0.16
        p.bloco(x0 + 0.005, 0.38, -0.075, x0 + 0.155, 0.62, -0.06, 'HullRed' if i % 2 == 0 else 'EyeWhite')
    for z in (0.3, 0.9): p.bloco(-0.5, 0.0, z - 0.09, 0.5, 0.095, z + 0.09, 'WoodDark', 0.005)
    p.solido(-0.56, 0, -0.08, 0.56, 0.66, 1.0)
    p.soltos = True


@peca
def placa_giratoria(p, rng, w=1.3):
    h = w / 2
    p.bloco(-h, 0.095, -h, h, 0.128, h, 'MetalPlateDark', 0.012)
    p.torno([(w * 0.34, 0.127), (w * 0.34, 0.134), (w * 0.4, 0.134), (w * 0.4, 0.127)], 'MetalDark', 20, tampas=(False, False))
    p.torno([(0.0, 0.14), (0.07, 0.14), (0.09, 0.127)], 'MetalDark', 10, tampas=(False, False))
    for s in (-1, 1): p.bloco(-h + 0.06, 0.127, s * 0.3 - 0.02, h - 0.06, 0.133, s * 0.3 + 0.02, 'MetalDark')
    p.solido(-h, 0, -h, h, 0.13, h)


@peca
def numeros(p, rng, w=5.0, h=3.0, n=14, inicio=1, evita=()):
    feito = []
    for _ in range(n * 20):
        x, y = rng.uniform(-w / 2, w / 2), rng.uniform(0, h)
        if any(abs(x - a) < 0.7 and abs(y - b) < 0.34 for a, b in feito): continue
        if any(a0 < x < a1 and b0 < y < b1 for a0, a1, b0, b1 in evita): continue
        feito.append((x, y))
        if len(feito) >= n: break
    for i, (x, y) in enumerate(feito): p.texto('C%d' % (inicio + i * 7 % 97), (x, y, 0.0), 0.15, 'EyeWhite' if i % 5 else 'HullRed')
    p.soltos = True


@peca
def altar_acordo(p, rng, w=2.8):
    p.bloco(-w / 2 - 0.25, 0, -0.75, w / 2 + 0.25, 0.16, 0.8, 'CastleStoneDark', 0.02)
    p.bloco(-w / 2, 0.16, -0.5, w / 2, 0.98, 0.42, 'CastleStone', 0.02)
    p.bloco(-w / 2 - 0.12, 0.98, -0.6, w / 2 + 0.12, 1.12, 0.52, 'CastleStoneLight', 0.02)
    for i, q in enumerate((0, 1, 2)):
        x = -(i - 1) * w * 0.31
        p.bloco(x - 0.36, 0.24, 0.41, x + 0.36, 0.92, 0.435, 'CastleStoneLight')
        clausulas(p, x, 0.58, 0.4415, 0.26, 'AgedGold', quais=(q,))
    p.prisma([(-w / 2, 1.12), (w / 2, 1.12), (w / 2, 2.2), (w * 0.3, 2.9), (0, 3.3), (-w * 0.3, 2.9), (-w / 2, 2.2)], 'z', -0.56, -0.36, 'CastleStone')
    p.prisma([(-w * 0.4, 1.22), (w * 0.4, 1.22), (w * 0.4, 2.14), (w * 0.24, 2.7), (0, 3.02), (-w * 0.24, 2.7), (-w * 0.4, 2.14)], 'z', -0.37, -0.345, 'CastleRoofDark')
    lasca(p, rng, (0, 1.36, -0.2), (0, 1, 0.02), 0.17, 1.3, 'LumeBlue', 'LumeBlueDeep', 'LumeCyan', 2)
    for s in (-1, 1): lasca(p, rng, (s * 0.2, 1.3, -0.2), (s * 0.5, 1, 0.1), 0.09, 0.7, 'LumeBlue', 'LumeBlueDeep', 'LumeCyan', 1)
    p.torno([(0.42, 1.12), (0.36, 1.24), (0.2, 1.4)], 'AgedGold', 10, (0, 0, -0.18), liso=False)
    for s in (-1, 1):
        for k in range(2):
            x = s * (0.75 + k * 0.3)
            p.torno([(0.07, 1.12), (0.07, 1.14), (0.02, 1.17), (0.02, 1.3 + 0.1 * k), (0.055, 1.33 + 0.1 * k)], 'AgedGold', 8, (x, 0, -0.1))
            p.torno([(0.026, 1.33 + 0.1 * k), (0.026, 1.49 + 0.1 * k), (0.023, 1.5 + 0.1 * k), (0.014, 1.5 + 0.1 * k)], 'MushroomCream', 7, (x, 0, -0.1))
            pavio(p, x, 1.5 + 0.1 * k, -0.1, 0.75)
    p.solido(-w / 2 - 0.25, 0, -0.75, w / 2 + 0.25, 0.16, 0.8)
    p.solido(-w / 2 - 0.12, 0.1, -0.6, w / 2 + 0.12, 1.12, 0.52)
    p.luz(0, 1.9, 0.6, 'LumeCyan', 7, 2.0, 0.1, 0.8)
    p.ponto('mesa', 0.95, 1.125, 0.3)
    p.soltos = True


@peca
def leitoril(p, rng, cor='PlankDark'):
    escuro = mv.tom(cor)
    for g in (0, 90):
        with p.frame(0, 0, 0, g):
            q = 1.0 if g == 0 else 0.82
            p.prisma([(-0.29 * q, 0), (-0.19 * q, 0), (-0.14 * q, 0.028), (0.14 * q, 0.028), (0.19 * q, 0), (0.29 * q, 0), (0.29 * q, 0.05), (0.21 * q, 0.08), (0.1, 0.12 - 0.004 * (g > 0)), (-0.1, 0.12 - 0.004 * (g > 0)), (-0.21 * q, 0.08), (-0.29 * q, 0.05)], 'z', -0.042, 0.042, escuro)
    p.torno([(0.07, 0.11), (0.08, 0.14), (0.052, 0.18), (0.046, 0.3), (0.064, 0.36), (0.072, 0.42), (0.062, 0.48), (0.042, 0.55), (0.04, 0.82), (0.062, 0.86), (0.062, 0.9), (0.042, 0.94), (0.055, 1.05)], cor, 10, liso=False)
    p.torno([(0.074, 0.408), (0.08, 0.416), (0.08, 0.428), (0.074, 0.436)], 'AgedGoldDark', 10, tampas=(False, False), liso=False)
    for s in (-1, 1): p.prisma([(-0.2, 1.17), (0.2, 0.92), (0.16, 0.9), (0.04, 0.84), (-0.04, 0.84), (-0.2, 1.02)], 'x', s * 0.16 - 0.016, s * 0.16 + 0.016, escuro)
    p.bloco(-0.17, 0.9, -0.03, 0.17, 0.95, 0.03, escuro, 0.01)
    with p.frame(0, 1.08, 0, 0, 32):
        p.bloco(-0.36, -0.022, -0.27, 0.36, 0.018, 0.27, cor, 0.012)
        for s in (-1, 1): p.bloco(s * 0.352 - 0.02, -0.028, -0.278, s * 0.352 + 0.02, 0.034, 0.278, escuro, 0.01)
        p.bloco(-0.38, -0.028, 0.25, 0.38, 0.062, 0.284, escuro, 0.012)
        p.bloco(-0.335, -0.028, -0.284, 0.335, 0.034, -0.25, escuro, 0.01)
        for s in (-1, 1): p.torno([(0.02, 0), (0.02, 0.006), (0.008, 0.016)], 'AgedGold', 8, (s * 0.3, 0.018, 0.284), 'z', (False, True), liso=False)
        p.bloco(-0.3, 0.017, -0.22, 0.3, 0.0215, 0.22, 'CastleBannerDark')
        p.ponto('papel', 0, 0.0265, 0.0)
    p.solido(-0.3, 0, -0.24, 0.3, 1.25, 0.24)
    p.soltos = True


@peca
def cadeira_vazia(p, rng, tipo='escritorio'):
    if tipo == 'pedra':
        p.bloco(-0.34, 0, -0.32, 0.34, 0.44, 0.34, 'CastleStone', 0.02)
        p.prisma([(-0.36, 0.44), (0.36, 0.44), (0.36, 1.3), (0, 1.62), (-0.36, 1.3)], 'z', -0.36, -0.22, 'CastleStoneLight')
        p.prisma([(-0.24, 0.62), (0.24, 0.62), (0.24, 1.2), (0, 1.42), (-0.24, 1.2)], 'z', -0.225, -0.205, 'CastleBannerDark')
        emblema_lume(p, 0, 0.96, -0.1985, 0.18)
        p.solido(-0.36, 0, -0.36, 0.36, 0.5, 0.34)
        p.solido(-0.36, 0.44, -0.36, 0.36, 1.6, -0.2)
    else:
        for s in (-1, 1):
            for z in (-0.2, 0.2): p.cano([(s * 0.21, 0, z * 1.1), (s * 0.19, 0.45, z)], 0.018, 'WoodDark', 5)
        p.bloco(-0.23, 0.44, -0.23, 0.23, 0.48, 0.23, 'WoodDark', 0.008)
        for s in (-1, 1): p.cano([(s * 0.2, 0.47, -0.21), (s * 0.19, 1.02, -0.27)], 0.017, 'WoodDark', 5)
        for y in (0.7, 0.92): p.bloco(-0.2, y, -0.275, 0.2, y + 0.1, -0.245, 'WoodDark', 0.006)
        p.solido(-0.24, 0, -0.28, 0.24, 0.5, 0.24)
    p.ponto('assento', 0, 0.485 if tipo != 'pedra' else 0.442, 0.02)


@peca
def mesa_comando(p, rng, w=3.0, cor='LabTeal', ligado=True):
    escuro = tom(cor)
    p.prisma([(-0.42, 0.0), (0.3, 0.0), (0.34, 0.74), (-0.42, 0.74)], 'x', -w / 2, w / 2, cor)
    p.prisma([(-0.42, 0.74), (0.44, 0.74), (0.46, 0.8), (-0.04, 0.9), (-0.2, 1.24), (-0.42, 1.24)], 'x', -w / 2 - 0.03, w / 2 + 0.03, escuro)
    n = max(2, round(w / 0.75))
    em = 'g' if ligado else 'k'
    for i in range(n):
        x = (i - (n - 1) / 2) * w / n
        p.bloco(x - w / n * 0.42, 0.12, -0.44, x + w / n * 0.42, 1.1, -0.415, escuro)
        for q in range(3): p.bloco(x - w / n * 0.3, 0.2 + q * 0.08, -0.452, x + w / n * 0.3, 0.24 + q * 0.08, -0.435, 'MetalDark')
    with p.frame(0, 1.07, -0.12, 0, -25.2):
        for i in range(n):
            x = (i - (n - 1) / 2) * (w - 0.1) / n
            l = (w - 0.1) / n * 0.44
            t = rng.randrange(3)
            p.bloco(x - l, -0.13, -0.01, x + l, 0.13, 0.012, 'MetalDark')
            if t == 0:
                p.bloco(x - l * 0.86, -0.1, 0.01, x + l * 0.86, 0.1, 0.0205, 'VeilDeep' if ligado else 'CharLens', em=em)
                for k in range(3): p.bloco(x - l * 0.7, 0.05 - k * 0.05, 0.02, x - l * 0.7 + l * rng.uniform(0.5, 1.3), 0.062 - k * 0.05, 0.027, 'LumeCyan' if ligado else 'SteelGrayDark', em=em)
            elif t == 1:
                for k in (-1, 1):
                    p.disco((x + k * l * 0.45, 0.0, 0.0185), 0.085, 'EyeWhite', 10)
                    p.barra((x + k * l * 0.45, 0.0, 0.0245), (x + k * l * 0.45 + 0.04 * k, 0.055, 0.0245), 0.004, 0.012, 'HullRed')
            else:
                for k in range(8): p.bloco(x - l * 0.8 + (k % 4) * l * 0.42, 0.02 - (k // 4) * 0.09, 0.01, x - l * 0.8 + (k % 4) * l * 0.42 + 0.05, 0.07 - (k // 4) * 0.09, 0.022, rng.choice(('NadirRed', 'Hazard', 'LumeCyan', 'MetalDark')), em=em if rng.random() < 0.6 else 'k')
    with p.frame(0, 0.855, 0.2, 0, -78.7):
        for i in range(n * 3):
            x = (i - (n * 3 - 1) / 2) * (w - 0.2) / (n * 3)
            if i % 3 == 1: p.barra((x, 0, 0), (x, 0.04, 0.09), 0.02, 0.02, 'EyeWhite')
            else:
                for k in range(2): p.bloco(x - 0.05, -0.1 + k * 0.11, 0.0, x + 0.05, -0.03 + k * 0.11, 0.014, ('EyeWhite', 'SteelGrayLight', 'HullRed')[(i + k) % 3])
    p.bloco(-w / 2 - 0.02, 0, -0.4, w / 2 + 0.02, 0.09, 0.33, 'Black', 0.01)
    for i in range(n):
        x = (i - (n - 1) / 2) * w / n
        l = w / n * 0.45
        with p.frame(x, 0.09, 0.303, 0, 3.1):
            p.bloco(-l, 0.02, -0.01, l, 0.6, 0.014, escuro if i % 2 else cor, 0.008)
            for s in (-1, 1): p.torno([(0.012, 0), (0.008, 0.006)], 'MetalLight', 6, (s * (l - 0.03), 0.57, 0.014), 'z', (False, True), liso=False)
            if i % 2 == 0: p.bloco(-0.07, 0.5, 0.012, 0.07, 0.525, 0.034, 'MetalLight', 0.006)
            else:
                for q in range(4): p.bloco(-l * 0.6, 0.1 + q * 0.05, 0.012, l * 0.6, 0.122 + q * 0.05, 0.0185, 'MetalDark')
    for s in (-1, 1): p.prisma([(-0.44, 0.0), (0.32, 0.0), (0.36, 0.74), (0.5, 0.78), (0.48, 0.84), (-0.02, 0.94), (-0.18, 1.28), (-0.44, 1.28)], 'x', s * (w / 2 + 0.035) - 0.022, s * (w / 2 + 0.035) + 0.022, escuro, encolhe=0.008)
    p.barra((-w / 2 + 0.02, 0.772, 0.475), (w / 2 - 0.02, 0.772, 0.475), 0.035, 0.035, 'Black', 0.01)
    p.solido(-w / 2, 0, -0.42, w / 2, 1.2, 0.42)
    p.ponto('tampo', w * 0.4, 0.83, 0.3)
    p.soltos = True


inteiras.update({'mesa_comando', 'lustre_lume', 'cabeca_rei', 'carreta', 'coluna_ensaio', 'portico_armadura', 'cela_vidro', 'bolo', 'faixa_festa', 'varal', 'numeros', 'altar_acordo'})
