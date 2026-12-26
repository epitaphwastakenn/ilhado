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
    n = len(texto)
    d = (b - a) / (n + 1)
    linha = lambda t: a.lerp(b, t) - Vector((0, cai * 4 * t * (1 - t), 0))
    p.cano([linha(i / 12) for i in range(13)], 0.008, 'Rope', 3)
    yaw = math.degrees(math.atan2(-(b - a).z, (b - a).x)) + 180
    for i, c in enumerate(texto):
        if c == ' ': continue
        q = linha((i + 1) / (n + 1))
        with p.frame(q.x, q.y - 0.16, q.z, yaw + 180, 0, rng.uniform(-5, 5)):
            w = d.length * 0.46
            p.bloco(-w, -0.16, -0.004, w, 0.16, 0.004, ('CastleBanner', 'AgedGold', 'CastleRoof', 'PaintGreen')[i % 4])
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
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * 1.25 - 0.13, 0, sz * 0.95 - 0.13, sx * 1.25 + 0.13, 2.1, sz * 0.95 + 0.13, 'MetalPlateDark', 0.02)
    p.bloco(-1.45, 2.0, -1.15, 1.45, 3.1, 1.15, cor, 0.04)
    p.aneis([[(sx * w, y, sz * w * 0.8) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w in ((3.1, 1.0), (4.2, 1.75), (4.24, 1.68), (3.2, 0.92))], 'SteelGrayLight', (True, True))
    p.aneis([[(sx * w, y, sz * w * 0.8) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w in ((1.35, 0.42), (2.0, 0.8))], 'SteelGrayDark', (True, True))
    for s in (-1, 1):
        p.torno([(0.95, s * 1.62 - 0.1), (1.02, s * 1.62 - 0.08), (1.02, s * 1.62 + 0.08), (0.95, s * 1.62 + 0.1)], 'HullRed', 20, (0, 2.55, 0), 'x', liso=False)
        p.torno([(0.3, s * 1.62 - 0.16), (0.3, s * 1.62 + 0.16)], 'MetalDark', 10, (0, 2.55, 0), 'x')
    p.cano([(-1.8, 2.55, 0), (1.8, 2.55, 0)], 0.09, 'MetalLight', 8)
    p.bloco(-1.46, 2.35, 1.14, 1.46, 2.75, 1.165, 'Hazard')
    p.texto('PERIGO', (0, 2.55, 1.1715), 0.26, 'Black')
    for i in range(5): p.k.rock(rng.uniform(-0.8, 0.8), 4.1, rng.uniform(-0.6, 0.6), rng.uniform(0.25, 0.42), 'CavernRockDark' if i % 2 else 'CavernRock', i + 3, False)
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
    with p.frame(a.x, a.y, a.z, yaw, -inclina):
        for s in (-1, 1): p.bloco(s * (w / 2 + 0.05) - 0.04, -0.16, -0.2, s * (w / 2 + 0.05) + 0.04, 0.06, L_ + 0.2, cor)
        p.bloco(-w / 2, -0.03, -0.1, w / 2, 0.0, L_ + 0.1, 'Rubber')
        p.bloco(-w / 2, -0.2, -0.1, w / 2, -0.17, L_ + 0.1, 'Rubber')
        for z in (0, L_): p.torno([(0.1, -w / 2), (0.1, w / 2)], 'MetalLight', 10, (0, -0.1, z), 'x')
        n = max(2, int(L_ / 1.1))
        for i in range(n): p.torno([(0.05, -w / 2), (0.05, w / 2)], 'MetalLight', 6, (0, -0.09, (i + 0.5) * L_ / n), 'x')
        for i in range(int(L_ * 1.6)):
            z, x, r = rng.uniform(0.1, L_ - 0.1), rng.uniform(-w * 0.3, w * 0.3), rng.uniform(0.09, 0.2)
            c = 'CavernRockDark' if rng.random() < 0.6 else 'CavernRock' if carga == 'rocha' else 'NadirCrust'
            p.bola((x, r * 0.6, z), (r, r * 0.8, r), c, 0, liso=False)
            if rng.random() < 0.3: lasca(p, rng, (x, r * 0.5, z), (rng.uniform(-1, 1), 1, rng.uniform(-1, 1)), 0.05, 0.3, 'LumeBlue' if carga == 'rocha' else 'NadirCrust', 'LumeBlueDeep' if carga == 'rocha' else 'NadirRedDark', 'LumeCyan' if carga == 'rocha' else 'NadirRed', 1)
    if pes:
        n = max(2, int(L_ / 2.6) + 1)
        for i in range(n):
            q = a.lerp(b, (i + 0.3) / n)
            u = Vector((d.z, 0, -d.x)).normalized() * (w / 2 + 0.05)
            if q.y - piso < 0.35: continue
            for s in (-1, 1): p.barra(tuple(q + u * s - Vector((0, 0.1, 0))), (q.x + u.x * s * 1.25, piso, q.z + u.z * s * 1.25), 0.08, 0.08, 'MetalPlateDark')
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
            p.torno([(0.026, 1.33 + 0.1 * k), (0.026, 1.5 + 0.1 * k)], 'MushroomCream', 7, (x, 0, -0.1))
    p.solido(-w / 2 - 0.25, 0, -0.75, w / 2 + 0.25, 0.16, 0.8)
    p.solido(-w / 2 - 0.12, 0.1, -0.6, w / 2 + 0.12, 1.12, 0.52)
    p.luz(0, 1.9, 0.6, 'LumeCyan', 7, 2.0, 0.1, 0.8)
    p.ponto('mesa', 0.95, 1.125, 0.3)
    p.soltos = True


@peca
def leitoril(p, rng, cor='PlankDark'):
    p.bloco(-0.26, 0, -0.2, 0.26, 0.07, 0.2, cor, 0.012)
    p.bloco(-0.05, 0.07, -0.05, 0.05, 1.02, 0.05, cor)
    with p.frame(0, 1.08, 0, 0, 32):
        p.bloco(-0.36, -0.02, -0.27, 0.36, 0.02, 0.27, cor, 0.01)
        p.bloco(-0.36, 0.02, 0.24, 0.36, 0.055, 0.27, cor)
        p.ponto('papel', 0, 0.026, 0.0)
    p.solido(-0.3, 0, -0.24, 0.3, 1.25, 0.24)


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
                for k in range(3): p.bloco(x - 0.05, -0.12 + k * 0.08, 0.0, x + 0.05, -0.07 + k * 0.08, 0.014, ('EyeWhite', 'SteelGrayLight', 'HullRed')[(i + k) % 3])
    p.solido(-w / 2, 0, -0.42, w / 2, 1.2, 0.42)
    p.ponto('tampo', w * 0.4, 0.83, 0.3)
    p.soltos = True


inteiras.update({'mesa_comando', 'lustre_lume', 'cabeca_rei', 'carreta', 'coluna_ensaio', 'portico_armadura', 'cela_vidro', 'bolo', 'faixa_festa', 'varal', 'numeros', 'altar_acordo'})
