from ZONAS_kit import *
from ZM_molde import peca
from ZM_moveis import tom
from ZM_props import *
from ZM_tecnica import medidor


def pinheiro(k, x, z, h, seed=1):
    rng = random.Random(seed)
    with k.stand(x, z, rng.random() * 360, 0.15, rng.uniform(-4, 4)):
        k.tube((0, 0, 0), (0, h, 0), 0.05 * h * 0.62, 0.02, 7, 'AshBark', smooth=False)
        for i in range(int(h * 2.2)):
            y = h * 0.2 + i * h * 0.78 / (h * 2.2)
            a = i * 2.4 + rng.random() * 0.6
            L = (1 - y / h) * h * 0.24 * rng.uniform(0.6, 1.1) + 0.2
            k.path([(0, y, 0), (math.cos(a) * L * 0.6, y - L * 0.1, math.sin(a) * L * 0.6), (math.cos(a) * L, y - L * 0.34, math.sin(a) * L)], [0.035, 0.024, 0.006], 4, 'AshBark', smooth=False)
        k.solid(k.m, [(math.cos(math.tau * s / 6) * 0.2, y, math.sin(math.tau * s / 6) * 0.2) for s in range(6) for y in (0, 3.0)])


@peca
def tronco_caido(p, rng, cor='AshBark', miolo='DeadWood'):
    n = 9
    linhas = []
    for i in range(9):
        t = i / 8
        r = 0.27 - 0.1 * t
        cx, cy, cz = -2.7 + t * 5.3, r * 0.82 + 0.03 * math.sin(t * 5), 0.16 * math.sin(t * 3.1)
        linhas.append([(cx, max(0.0, cy + math.sin(math.tau * s / n) * r * (1 + 0.09 * math.sin(s * 2.3 + i * 0.7))), cz + math.cos(math.tau * s / n) * r * (1 + 0.09 * math.sin(s * 1.7 + i))) for s in range(n)])
    p.aneis(linhas, cor, liso=True)
    for ponta, lado in ((linhas[0], -1), (linhas[-1], 1)):
        c = sum((Vector(q) for q in ponta), Vector()) / n
        anel_ = [tuple(c + (Vector(q) - c) * 0.84 + Vector((lado * e, 0, 0))) for e in (-0.02, 0.012) for q in ponta]
        p.aneis([anel_[:n], anel_[n:]], miolo)
    for x, a, comp in ((-0.6, 0.9, 0.75), (0.9, -1.1, 0.95), (1.9, 1.4, 0.7)):
        z = 0.16 * math.sin((x + 2.7) / 5.3 * 3.1)
        p.cano([(x, 0.22, z), (x + comp * 0.35, 0.3 + comp * 0.45, z + a * 0.4), (x + comp * 0.75, 0.3 + comp * 0.7, z + a * 0.85)], [0.085, 0.055, 0.014], cor, 6)
    for i in range(6):
        a = i * math.tau / 6 + 0.3
        s, c = math.sin(a), math.cos(a)
        p.cano([(-2.62, 0.22 + s * 0.08, c * 0.08), (-2.9, max(0.05, 0.22 + s * 0.36), c * 0.38), (-3.02, max(0.03, 0.22 + s * 0.62), c * 0.66)], [0.12, 0.065, 0.014], cor, 6)
    p.casco([(x, y, z) for x in (-2.7, 2.5) for y in (0, 0.42) for z in (-0.22, 0.26)])


@peca
def barraca(p, rng, cor='ClothOlive', cama='ClothNavy'):
    topo, meia, comp = 1.5, 1.3, 1.65
    linhas = []
    for i in range(6):
        z = -comp + i * comp * 2 / 5
        cai = 0.07 * math.sin(math.pi * i / 5)
        linhas.append([(x * (1 + (0.04 if i % 2 else 0)), h - cai * (1 - abs(x) / meia) - 0.05 * math.sin(math.pi * abs(x) / meia), z) for x, h in ((-meia - 0.16, 0.012), (-meia, 0.03), (-meia * 0.5, topo * 0.52), (-0.02, topo), (0.02, topo), (meia * 0.5, topo * 0.52), (meia, 0.03), (meia + 0.16, 0.012))])
    p.folha(linhas, cor, 0.012, avesso=tom(cor))
    for s in (-1, 1):
        z = s * (comp - 0.12)
        p.cano([(0, 0, z), (0, topo - 0.02, z)], 0.028, 'WoodDark', 7)
        for q in (-1, 1): p.cano([(q * (meia + 0.12), 0.02, z), (q * (meia + 0.5), 0.0, z + s * 0.2)], 0.008, 'Rope', 4)
        for q in (-1, 1): p.cano([(q * (meia + 0.47), 0.0, z + s * 0.18), (q * (meia + 0.56), 0.13, z + s * 0.24)], 0.018, 'WoodLight', 5)
    p.cano([(0, topo - 0.05, -comp + 0.1), (0, topo - 0.1, 0), (0, topo - 0.05, comp - 0.1)], 0.01, 'Rope', 4)
    p.bloco(-0.55, 0, -0.95, -0.02, 0.07, 0.95, cama, 0.03)
    p.almofada((-0.28, 0.11, -0.72), 0.44, 0.12, 0.3, 'EyeWhite')
    p.caixa((0.42, 0.16, -0.7), (0.42, 0.32, 0.3), 'KhakiDark', 0.02)
    p.cano([(0.62, 0.0, 0.1), (0.62, 0.17, 0.1), (0.62, 0.2, 0.1)], [0.07, 0.07, 0.05], 'MetalPlateDark', 8)
    p.torno([(0.05, 0.2), (0.056, 0.27), (0.05, 0.33)], 'WinterShade', 8, (0.62, 0, 0.1))
    p.torno([(0.06, 0.33), (0.03, 0.38)], 'MetalPlateDark', 8, (0.62, 0, 0.1))
    for i in range(8):
        a = math.tau * i / 8
        p.bola((-0.2 + math.cos(a) * 0.42, 0.05, comp + 0.75 + math.sin(a) * 0.42), rng.uniform(0.1, 0.14), ('StoneBlock', 'StoneBlockDark')[i % 2], 0, liso=False, treme=0.15, seed=i, chao=-0.05)
    for a in (0.3, 1.4, 2.5): p.barra((-0.2 - math.cos(a) * 0.3, 0.03, comp + 0.75 - math.sin(a) * 0.3), (-0.2 + math.cos(a) * 0.24, 0.1, comp + 0.75 + math.sin(a) * 0.24), 0.06, 0.06, 'Soot')
    p.soltos = True
    for s in (-1, 1): p.casco([(s * q, y, z) for q, y in ((meia, 0), (meia - 0.12, 0), (0.6, 0.78), (0.48, 0.78)) for z in (-comp, comp)])


@peca
def cruzes(p, rng, capacete_='OliveDark', terra='Mud'):
    for i, (x, inclina) in enumerate(((-0.55, 4), (0.6, -5))):
        lente_ = [(1.0, 0.0), (0.88, 0.55), (0.55, 0.95), (0.2, 1.0)]
        p.aneis([[(x + math.cos(math.tau * s / 12) * 0.42 * f * (1 + 0.08 * math.sin(s * 2 + i)), 0.17 * a, 0.62 + math.sin(math.tau * s / 12) * 0.92 * f) for s in range(12)] for f, a in lente_], terra, liso=True)
        for k in range(5): p.bola((x + rng.uniform(-0.42, 0.42), 0.03, 0.62 + rng.choice((-0.9, 0.9)) * rng.uniform(0.9, 1.0)), rng.uniform(0.05, 0.08), 'StoneBlockDark', 0, liso=False, treme=0.2, seed=k + i * 9, chao=-0.03)
        with p.frame(x, 0, -0.42, 0, inclina * 0.5, inclina):
            p.bloco(-0.05, 0.0, -0.032, 0.05, 1.3, 0.032, 'WoodDark', 0.012)
            p.bloco(-0.34, 0.86, 0.0, 0.34, 0.96, 0.056, 'WoodLight', 0.012)
            p.cano([(-0.075, 0.83, 0.03), (0.075, 0.99, 0.062)], 0.014, 'Rope', 4)
            p.cano([(0.075, 0.83, 0.03), (-0.075, 0.99, 0.064)], 0.014, 'Rope', 4)
            if i == 0: p.torno([(0.14, 1.2), (0.145, 1.24), (0.125, 1.33), (0.075, 1.385), (0.02, 1.4)], capacete_, 10)
            else: p.cano([(math.sin(math.tau * q / 10) * 0.085, 0.8 + math.cos(math.tau * q / 10) * 0.11, 0.075) for q in range(10)], 0.008, 'MetalLight', 4, fechado=True)
    for v in p.k.bm.verts: v.co.y = max(v.co.y, 0.0)
    p.soltos = True


@peca
def estacao_medida(p, rng, cor='LabWhite', faixa='JumpOrange', acesa=True):
    for k in range(3):
        a = math.tau * k / 3 + 0.5
        p.cano([(math.cos(a) * 0.55, 0.0, math.sin(a) * 0.55), (math.cos(a) * 0.05, 1.12, math.sin(a) * 0.05)], 0.02, 'MetalLight', 6)
        p.bloco(math.cos(a) * 0.55 - 0.06, 0, math.sin(a) * 0.55 - 0.06, math.cos(a) * 0.55 + 0.06, 0.014, math.sin(a) * 0.55 + 0.06, 'MetalDark')
        b = math.tau * (k + 1) / 3 + 0.5
        p.cano([(math.cos(a) * 0.36, 0.42, math.sin(a) * 0.36), (math.cos(b) * 0.36, 0.42, math.sin(b) * 0.36)], 0.009, 'MetalLight', 4)
    p.bloco(-0.19, 1.05, -0.12, 0.19, 1.48, 0.12, cor, 0.02)
    p.bloco(-0.192, 1.36, -0.122, 0.192, 1.42, 0.122, faixa)
    p.bloco(-0.13, 1.1, 0.115, 0.13, 1.33, 0.128, 'MetalPlateDark')
    with p.frame(0.05, 1.24, 0.128): medidor(p, 0, 0, 0, 0.055, 130)
    if acesa: p.bloco(-0.095, 1.26, 0.125, -0.045, 1.29, 0.137, 'LightBladeRed', em='g')
    p.cano([(0, 1.46, 0), (0, 2.35, 0)], 0.018, 'MetalLight', 6)
    p.cano([(-0.34, 2.1, 0), (0.34, 2.1, 0)], 0.011, 'MetalLight', 5)
    for k in range(3):
        a = math.tau * k / 3
        p.cano([(-0.34, 2.13, 0), (-0.34 + math.cos(a) * 0.13, 2.14, math.sin(a) * 0.13)], 0.006, 'MetalDark', 4)
        p.torno([(0.012, 2.12), (0.04, 2.145), (0.036, 2.17)], faixa, 7, (-0.34 + math.cos(a) * 0.15, 0, math.sin(a) * 0.15))
    p.cano([(-0.34, 2.09, 0), (-0.34, 2.15, 0)], 0.013, 'MetalDark', 6)
    p.barra((0.34, 2.14, -0.15), (0.34, 2.14, 0.17), 0.012, 0.025, 'MetalDark')
    p.prisma([(-0.24, 2.06), (-0.12, 2.1), (-0.12, 2.18), (-0.24, 2.23)], 'x', 0.334, 0.346, faixa)
    p.cano([(0.34, 2.09, 0), (0.34, 2.15, 0)], 0.012, 'MetalDark', 6)
    p.cano([(0.12, 1.07, -0.05), (0.25, 0.5, -0.2), (0.36, 0.014, -0.45), (0.8, 0.012, -0.6)], 0.012, 'ClothBlack', 4)
    p.solido(-0.2, 0, -0.2, 0.2, 1.48, 0.2)


@peca
def poste_rua(p, rng, aceso=False, h=5.2, cor='MetalPlateDark', torto=0.0):
    with p.frame(0, 0, 0, 0, 0, torto):
        p.bloco(-0.2, -0.3, -0.2, 0.2, 0.09, 0.2, 'Concrete', 0.012)
        p.torno([(0.13, 0.08), (0.13, 0.11), (0.1, 0.12), (0.09, 0.9), (0.055, h)], cor, 8)
        for sx in (-1, 1):
            for sz in (-1, 1): p.torno([(0.016, 0.085), (0.014, 0.12)], 'MetalLight', 6, (sx * 0.14, 0, sz * 0.14))
        p.bloco(-0.045, 0.45, 0.07, 0.045, 0.72, 0.1, 'SteelGrayLight', 0.006)
        p.cano([(0, h - 0.12, 0), (0, h + 0.2, 0.3), (0, h + 0.26, 1.05)], [0.052, 0.045, 0.036], cor, 7, 0.12)
        p.cano([(0, h - 0.7, 0.04), (0, h - 0.05, 0.42)], 0.014, cor, 5)
        p.aneis([[(sx * a, h + 0.26 + y, z) for sx, y in ((-1, b0), (1, b0), (1, b1 * 0.6), (0.5, b1), (-0.5, b1), (-1, b1 * 0.6))] for z, a, b0, b1 in ((0.95, 0.05, -0.05, 0.05), (1.12, 0.13, -0.06, 0.08), (1.5, 0.12, -0.05, 0.07), (1.62, 0.07, -0.04, 0.03))], 'SteelGrayDark')
        p.bloco(-0.085, h + 0.18, 1.13, 0.085, h + 0.215, 1.5, 'Flash' if aceso else 'WinterShade', em='g' if aceso else 'k')
        if aceso: p.luz(0, h - 0.05, 1.3, 'Flash', 14, 2.6, 0.74, 2.0)
        p.casco([(sx * 0.1, y, sz * 0.1) for sx in (-1, 1) for y in (0, 3) for sz in (-1, 1)])


@peca
def ourico(p, rng, cor='Rust', cor2='MetalPlateDark'):
    for i, (x, z, giro) in enumerate(((-0.85, 0.15, 12), (0.95, -0.2, 74))):
        with p.frame(x, 0, z, giro):
            for q in range(3):
                a = math.tau * q / 3 + 0.3
                b, c = Vector((math.cos(a) * 0.62, -0.04, math.sin(a) * 0.62)), Vector((-math.cos(a) * 0.62, 1.18, -math.sin(a) * 0.62))
                t = Vector((-math.sin(a), 0, math.cos(a))) * 0.075
                for s_ in (-1, 1): p.barra(b + t * s_, c + t * s_, 0.035, 0.17, cor if (q + i) % 2 else cor2)
                p.barra(b, c, 0.14, 0.03, cor if (q + i) % 2 else cor2)
            p.casco([(sx * 0.5, y, sz * 0.5) for sx in (-1, 1) for sz in (-1, 1) for y in (0, 1.0)])


@peca
def trincheira(p, rng, terra='Gravel', topo='SnowShadow', saco='ClothKhaki', saco2='KhakiDark'):
    n = 9
    linhas = []
    for i in range(n):
        t = i / (n - 1)
        x, q = -3.3 + 6.6 * t, math.sin(math.pi * t) ** 0.5
        c = 0.5 * math.sin(t * 5 + 1) * 0.3
        linhas.append([(x, -0.2, c + 1.35 * q + 0.05), (x, 0.34 * q + 0.02, c + 0.72 * q + 0.04), (x, 0.56 * q + 0.02, c + 0.16), (x, 0.5 * q + 0.02, c - 0.22 * q), (x, -0.2, c - 0.42 * q - 0.05)])
    for i in range(n - 1):
        for j in range(4): p.face([linhas[i][j], linhas[i + 1][j], linhas[i + 1][j + 1], linhas[i][j + 1]], topo if j in (0, 1) else terra)
    for i in range(7):
        for f in range(2):
            if f and i in (0, 3, 6): continue
            t = (i + 0.5 + f * 0.5) / 7
            z = 0.5 * math.sin(t * 5 + 1) * 0.3
            with p.frame(-2.7 + 5.4 * t, 0.56 * math.sin(math.pi * t) ** 0.5 + 0.09 + f * 0.17, z + 0.02, rng.uniform(-9, 9)): p.bloco(-0.36, -0.1, -0.2, 0.36, 0.1, 0.2, saco if (i + f) % 3 else saco2, 0.055)
    for i in range(5): p.bloco(-2.2 + i * 0.95, -0.1, -0.62, -2.08 + i * 0.95, 0.72 + 0.1 * (i % 2), -0.5, 'WoodDark')
    for y in (0.16, 0.42): p.bloco(-2.4, y, -0.52, 1.95, y + 0.17, -0.47, 'WoodLight' if y < 0.3 else 'WoodDark')
    volta = []
    for i in range(67):
        a = math.tau * i / 6
        volta.append((-2.9 + 5.8 * i / 66, 0.33 + math.cos(a) * 0.31, 2.0 + math.sin(a) * 0.31))
    p.cano(volta, 0.011, 'MetalLight', 3, liso=False)
    for x in (-2.7, -0.9, 0.9, 2.7): p.barra((x, -0.15, 2.0), (x + 0.04, 0.95, 2.02), 0.06, 0.06, 'WoodDark')
    p.casco([(x, y, z) for x in (-2.7, 2.7) for y, z in ((0, 1.1), (0, -0.45), (0.6, 0.2), (0.6, -0.1))])


@peca
def cratera(p, rng, terra='Gravel', fundo='Soot', topo='SnowShadow'):
    n = 18
    r = lambda s, q: q * (1 + 0.09 * math.sin(s * 1.9 + 0.5) + 0.06 * math.sin(s * 3.3))
    anel = lambda q, y: [(math.cos(math.tau * s / n) * r(s, q), y * (1 + 0.25 * math.sin(s * 2.4)) if y > 0.1 else y, math.sin(math.tau * s / n) * r(s, q)) for s in range(n)]
    p.aneis([anel(3.3, -0.25), anel(2.75, 0.24), anel(2.2, 0.5), anel(1.75, 0.3), anel(1.2, 0.05), anel(0.02, 0.03)], lambda i, s: topo if i == 0 and s % 3 else terra if i < 2 else 'SlateDark' if i == 2 else fundo, liso=False)
    for i in range(9):
        a = rng.random() * math.tau
        q = rng.uniform(2.2, 3.4)
        p.bola((math.cos(a) * q, 0.1, math.sin(a) * q), rng.uniform(0.12, 0.3), terra if i % 2 else 'SlateDark', 0, liso=False, treme=0.2, seed=i)
    for i in range(3): p.barra((math.cos(i * 2.2) * 1.5, 0.05, math.sin(i * 2.2) * 1.5), (math.cos(i * 2.2) * 2.3, 0.95, math.sin(i * 2.2 + 0.2) * 2.2), 0.09, 0.05, 'Rust')
    p.soltos = True


@peca
def vigia(p, rng, madeira='WoodDark', tabua='WoodLight', telha='RoofSlate', placa_=''):
    h, a, b = 4.6, 1.35, 1.0
    pe = lambda sx, sz, y: Vector((sx * (a + (b - a) * y / h), y, sz * (a + (b - a) * y / h)))
    for sx in (-1, 1):
        for sz in (-1, 1):
            p.barra(pe(sx, sz, -0.4), pe(sx, sz, h), 0.17, 0.17, madeira)
            p.barra((sx * b, h, sz * b), (sx * b, h + 2.2, sz * b), 0.12, 0.12, madeira)
            p.casco([tuple(pe(sx, sz, y) + Vector((u * 0.1, 0, w * 0.1))) for y in (0, 3.0) for u in (-1, 1) for w in (-1, 1)])
    lados = (((-1, -1), (1, -1)), ((1, -1), (1, 1)), ((1, 1), (-1, 1)), ((-1, 1), (-1, -1)))
    for i, (q, w) in enumerate(lados):
        for y0, y1 in ((0.5, 2.3), (2.4, 4.2)):
            p.barra(pe(*q, y0), pe(*w, y1), 0.09, 0.06, madeira)
            p.barra(pe(*w, y0), pe(*q, y1), 0.09, 0.06, madeira)
        for j, y in enumerate((h + 0.2, h + 0.52, h + 0.84)):
            if (i, j) in ((1, 1), (2, 2)): continue
            u, v = Vector((q[0] * 1.09, y + i * 0.012, q[1] * 1.09)), Vector((w[0] * 1.09, y + i * 0.012, w[1] * 1.09))
            p.barra(u, v, 0.035, 0.24, tabua if (i + j) % 3 else madeira)
    for i in range(7): p.bloco(-1.2, h, -1.2 + i * 0.345, 1.2, h + 0.07, -1.2 + i * 0.345 + 0.32, tabua if i % 3 else madeira)
    y = h + 2.2
    topo = (0, y + 0.85, 0)
    canto = [(-1.55, y, -1.55), (1.55, y, -1.55), (1.55, y, 1.55), (-1.55, y, 1.55)]
    for i in range(4):
        q, w = canto[i], canto[(i + 1) % 4]
        if i == 1:
            meio = tuple((Vector(w) + Vector(topo)) / 2)
            p.face([topo, meio, w, q][::-1], telha)
            p.face([topo, meio, w, q], madeira)
            continue
        p.face([q, topo, w], telha)
        p.face([w, topo, q], madeira)
    for s in (-0.22, 0.22): p.barra((s, -0.2, a + 0.55), (s, h + 0.6, b + 0.16), 0.06, 0.06, madeira)
    for i in range(13): p.barra((-0.22, 0.2 + i * 0.35, a + 0.5 - i * 0.028), (0.22, 0.2 + i * 0.35, a + 0.5 - i * 0.028), 0.04, 0.04, tabua)
    p.torno([(0.24, 0.0), (0.27, 0.1), (0.24, 0.36), (0.1, 0.42)], 'MetalPlateDark', 12, (0.55, h + 1.32, -1.36), 'z')
    p.cano([(0.55, h + 0.9, -1.12), (0.55, h + 1.16, -1.12)], 0.05, 'MetalDark', 7)
    p.casco([(sx * 1.2, y_, sz * 1.2) for sx in (-1, 1) for sz in (-1, 1) for y_ in (h, h + 1.0)])
    p.soltos = True


itens = {}


def item(nome, alcance, peso, reto=False, vira=0, temas=('ilha', 'tundra', 'deserto')):
    def liga(f):
        itens[nome] = (f, alcance, peso, reto, vira, temas)
        return f
    return liga


def arvore(k, tema, i):
    if tema == 'tundra': pinheiro(k, 0, 0, (6.5, 8.2, 5.4)[i], 7 + i)
    elif tema == 'ilha': dead_tree(k, 0, 0, (6.8, 8.0, 5.6)[i], (5, 7, 11)[i], 0, ('AshBark', 'BarkGray', 'AshBark')[i], 21 + i, 7, True, i == 2)
    else: dead_tree(k, 0, 0, (4.4, 5.4, 3.8)[i], (16, 22, 9)[i], 0, ('Soot', 'AshBark', 'Soot')[i], 31 + i, 5, True, i == 2)
    spot('tronco', 0, 0, 0, 0, (0.55, 0, 0))


@item('arvore_a', 1.1, 9, True)
def _(k, g, v, t): arvore(k, t, 0)


@item('arvore_b', 1.2, 8, True)
def _(k, g, v, t): arvore(k, t, 1)


@item('arvore_c', 1.0, 6, True)
def _(k, g, v, t): arvore(k, t, 2)


@item('tronco', 2.8, 3)
def _(k, g, v, t): tronco_caido(0, -0.03, 0, 0, cor='AshBark' if t != 'deserto' else 'Soot')


@item('pedras_a', 1.5, 6)
def _(k, g, v, t):
    p = tema[t]
    for i, (x, z, r) in enumerate(((0, 0, 0.9), (1.0, 0.5, 0.45), (-0.8, 0.7, 0.35), (0.3, -1.0, 0.3))): k.rock(x, r * 0.15, z, r, (p['pedra'], p['pedra2'])[i % 2], 11 + i, i < 2)


@item('pedras_b', 2.3, 4)
def _(k, g, v, t):
    p = tema[t]
    for i, (x, z, r) in enumerate(((-0.6, 0, 1.4), (1.3, 0.5, 0.8), (0.4, 1.6, 0.4), (-1.7, 1.0, 0.45), (1.0, -1.2, 0.5))): k.rock(x, r * 0.2, z, r, (p['pedra'], p['pedra2'], p['pedra'])[i % 3], 41 + i, i < 2)


@item('mato', 1.0, 9)
def _(k, g, v, t):
    for i, (x, z) in enumerate(((0, 0), (0.6, 0.4), (-0.5, 0.5), (0.2, -0.7), (-0.7, -0.3))): capim(k, x, z, 6, i)


@item('poca', 1.9, 2.6)
def _(k, g, v, t):
    poca_acida(0, 0, 0, 0, 5, r=1.35, terreno=True)
    poca_acida(1.75, 0, 0.95, 0, 7, r=0.42, terreno=True, bolhas=2)


@item('cristais', 1.3, 2.2)
def _(k, g, v, t):
    cristal(0, -0.03, 0, 0, 5, cor='ToxicLight', h=1.15, base=tema[t]['pedra'])
    cristal(0.85, -0.03, 0.5, 0, 8, cor='ToxicLight', h=0.5, n=5, base=tema[t]['pedra2'], brilha=False)


@item('ossada', 1.0, 2.6)
def _(k, g, v, t): esqueleto(0, 0, 0, 0, {'ilha': 2, 'tundra': 5, 'deserto': 3}[t], roupa={'ilha': 'operario', 'tundra': 'soldado', 'deserto': 'jaleco'}[t])


@item('ossada_b', 1.0, 2.2)
def _(k, g, v, t): esqueleto(0, 0, 0, 0, 4, pose='bracos', roupa={'ilha': 'mergulhador', 'tundra': 'operario', 'deserto': 'guarda'}[t], capacete={'ilha': 'mergulho', 'tundra': '', 'deserto': 'quepe'}[t], camisa=None if t != 'tundra' else 'HazmatSuit')


@item('barris', 1.4, 2.6)
def _(k, g, v, t):
    barril(0, -0.02, 0, 0, 1)
    barril(0.68, -0.02, 0.15, 60, 2, cor='Rust', simbolo='fogo', amassado=0.6)
    barril(0.2, -0.01, 0.95, 70, 3, deitado=True, amassado=0.5)


@item('caixotes', 1.5, 1.8)
def _(k, g, v, t):
    caixote(0, -0.02, 0, 10, 1, s=0.95, texto={'ilha': 'MARULHO', 'tundra': 'AURORA', 'deserto': 'MERIDIANO'}[t])
    caixote(1.15, -0.02, 0.3, 40, 2, s=0.75, cor='OliveLight', canto='OliveDark')
    caixote(-0.95, -0.02, 0.85, -20, 3, s=0.7, aberto=True)


@item('abrigo', 2.7, 1.2)
def _(k, g, v, t): barraca(0, -0.02, 0, 0, 1, cor={'ilha': 'LifeVest', 'tundra': 'ClothOlive', 'deserto': 'ClothKhaki'}[t])


@item('cova', 1.6, 1.6)
def _(k, g, v, t): cruzes(0, 0, 0, 0, 1, terra={'ilha': 'Mud', 'tundra': 'Gravel', 'deserto': 'Mud'}[t])


@item('ourico', 1.9, 2.4, True)
def _(k, g, v, t): ourico(0, -0.02, 0)


@item('trincheira', 3.2, 0, True)
def _(k, g, v, t): trincheira(0, -0.02, 0, terra=tema[t]['terra'], topo={'ilha': 'Mud', 'tundra': 'SnowShadow', 'deserto': 'Sandstone'}[t])


@item('cratera', 3.1, 1.4)
def _(k, g, v, t): cratera(0, -0.03, 0, terra=tema[t]['terra'], topo={'ilha': 'Mud', 'tundra': 'SnowShadow', 'deserto': 'Sandstone'}[t])


@item('vigia', 1.9, 0, True)
def _(k, g, v, t): vigia(0, 0, 0, telha=tema[t]['telha'])


@item('sucata', 2.4, 2.0, temas=('ilha',))
def _(k, g, v, t):
    vagonete(0, -0.02, 0, 25, 1, cor='Rust', tombado=True)
    for i, (x, z, a) in enumerate(((1.5, -0.4, 70), (1.62, 0.1, 82), (-1.5, 0.9, 20))): tubulacao([(x - math.sin(math.radians(a)) * 0.9, 0.11, z - math.cos(math.radians(a)) * 0.9), (x + math.sin(math.radians(a)) * 0.9, 0.11, z + math.cos(math.radians(a)) * 0.9)], i, raio=0.1, cor=('MetalPlate', 'Rust', 'PaintGreen')[i])
    barril(-1.4, -0.02, -0.9, 10, 7, cor='ClothBlue', simbolo='gota', amassado=0.8)


@item('neve', 2.4, 5.0, temas=('tundra',))
def _(k, g, v, t):
    neve_monte(0, -0.03, 0, 0, 3, r=1.9, h=0.5, cor='SnowShadow')
    neve_monte(1.4, -0.03, 0.8, 40, 4, r=1.0, h=0.32, cor='SnowShadow')


@item('medida', 0.9, 2.2, True, temas=('deserto',))
def _(k, g, v, t): estacao_medida(0, -0.02, 0)


@item('gas', 1.1, 2.0, temas=('deserto',))
def _(k, g, v, t):
    cilindro_gas(0, -0.02, 0, 0, 1, carrinho=True)
    cilindro_gas(0.75, -0.01, 0.2, 60, 2, deitado=True, suporte=False, cores='JumpOrange')
    cone(-0.7, -0.01, 0.4, 0, 1)


@item('estrada_carro_a', 2.5, -4)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'carro', {'ilha': 'ClothBlue', 'tundra': 'ClothRed', 'deserto': 'EyeWhite'}[t], seed=61, falta=((0, 1),))


@item('estrada_carro_b', 2.5, -3)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'carro', 'ClothYellow', t == 'deserto', batida=0.5, seed=62)


@item('estrada_picape', 2.7, -3)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'picape', {'ilha': 'PlasterMint', 'tundra': 'ClothNavy', 'deserto': 'Sandstone'}[t], seed=63, falta=((1, -1),))


@item('estrada_tombado', 2.6, -2)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'carro', 'ClothRed', True, tomba=180, seed=64)


@item('estrada_caminhao', 3.7, -2)
def _(k, g, v, t): carcaca(k, 0, 0, 0, 'caminhao', 'ClothOlive', t == 'deserto', seed=65, falta=((1, 1),))


@item('estrada_poste', 0.7, -7, True, 1)
def _(k, g, v, t): poste_rua(0, -0.02, 0, torto=4)


@item('estrada_poste_aceso', 0.7, -4, True, 1)
def _(k, g, v, t): poste_rua(0, -0.02, 0, aceso=True)


@item('estrada_placa', 0.9, -7, True, 1)
def _(k, g, v, t): placa(0, -0.02, 0, 0, texto='PERIGO\nVOLTE', simbolo='trevo', cor='Hazard', letra='Black', montagem='poste', h=0.16)


@item('estrada_malas', 1.1, -4)
def _(k, g, v, t):
    mala(0, -0.01, 0, 20, 1, estado='aberta', cor='ClothRed')
    mala(0.95, -0.01, 0.4, 70, 2, estado='em_pe', cor='KhakiDark')
    mala(-0.6, -0.01, 0.85, 120, 3, cor='PaintGreen')


@item('estrada_barreira', 1.9, -5, False, 1)
def _(k, g, v, t):
    barreira_concreto(-0.3, -0.02, 0, 8, 1)
    if t != 'tundra': sacos_areia([(1.25, -0.02, 0.3), (2.3, -0.02, 0.75)], 2, fileiras=3)
    else: cone(1.5, -0.01, 0.4, 15)


def borda(k, qual):
    quebra = {'a': 0.0, 'b': 0.35, 'c': 0.15}[qual]
    fence(k, (-4.0, 0.0), (4.0, 0.0), quebra, {'a': 2, 'b': 9, 'c': 4}[qual])
    if qual == 'c': placa(0.4, -0.02, 0.5, 0, texto='ZONA MORTA', simbolo='trevo', cor='Hazard', letra='Black', montagem='poste', h=0.14)


def faz(tema_, qual):
    comeca(tema_)
    leve[0] = 0.75
    k, g, v, c = Kit('malha;peca'), Kit('brilho;peca'), Kit('vidro;peca'), Kit('cristal;peca')
    usar(k, g, v, c)
    nome = qual[2:]
    if qual.startswith('b_'):
        borda(k, nome[-1])
        spot('entulho', 0, 0, 0, 0, (4.0, 1, 0), nome)
    else:
        f, alcance, peso, reto, vira, _ = itens[nome]
        f(k, g, v, tema_)
        spot('entulho', 0, 0, 0, 0 if reto else 1, (alcance, peso, vira), nome)
    assa(k, g, v, c)
    solids_to_objects()
    export('DEADZONE/' + tema_ + '_' + qual)
    return [('foto', (4, 3, 6), (0, 0.8, 0), 30)]


if __name__ == '__main__':
    so = [a for a in args() if a in itens]
    for t in [a for a in args() if a in tema] or ('tundra', 'deserto'):
        for nome, dados in itens.items():
            if t in dados[5] and (not so or nome in so): faz(t, 'l_' + nome)
        for q in 'abc' if not so else '': faz(t, 'b_cerca_' + q)
