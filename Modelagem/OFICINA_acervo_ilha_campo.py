from OFICINA_acervo_cidade_kit import *
import OFICINA_acervo_forma as fm

grupos = {}
cobre, cobreEscuro, ferroVelho = 'CopperWorn', 'AgedGoldDark', 'Rust'


def tora(p, a, c, r, casca='BarkLight', miolo='LogEnd', lados=9, em='k', r1=None):
    a, c = Vector(a), Vector(c)
    d = (c - a).normalized()
    p.cano([a, a.lerp(c, 0.5), c], [r, r * 0.97, r1 or r * 0.93], casca, lados, em=em, tampas=(False, False))
    p.cano([a - d * 0.004, a + d * 0.02], r * 0.985, miolo, lados, em=em, tampas=(True, False), liso=False)
    p.cano([c - d * 0.02, c + d * 0.004], (r1 or r * 0.93) * 0.985, miolo, lados, em=em, tampas=(False, True), liso=False)


def ripas(p, x0, x1, y0, y1, z0, z1, n, cor, lado='x', vao=0.12, em='k'):
    for q in range(n):
        if lado == 'x':
            w = (x1 - x0) / n
            p.bloco(x0 + w * q + w * vao / 2, y0, z0, x0 + w * (q + 1) - w * vao / 2, y1, z1, cor if isinstance(cor, str) else cor[q % len(cor)], em=em)
        elif lado == 'y':
            w = (y1 - y0) / n
            p.bloco(x0, y0 + w * q + w * vao / 2, z0, x1, y0 + w * (q + 1) - w * vao / 2, z1, cor if isinstance(cor, str) else cor[q % len(cor)], em=em)
        else:
            w = (z1 - z0) / n
            p.bloco(x0, y0, z0 + w * q + w * vao / 2, x1, y1, z0 + w * (q + 1) - w * vao / 2, cor if isinstance(cor, str) else cor[q % len(cor)], em=em)


def monteDe(p, w, d, h, cor, graos, rng, n=10, quantos=26, y=0.0):
    linhas = []
    for t, s in ((0, 1.0), (0.3, 0.82), (0.62, 0.52), (0.88, 0.22), (1.0, 0.05)):
        linhas.append([(math.cos(math.tau * q / n) * w / 2 * s * (1 + 0.07 * math.sin(q * 2.1 + t * 5)), y + h * t, math.sin(math.tau * q / n) * d / 2 * s * (1 + 0.07 * math.cos(q * 1.7 + t * 4))) for q in range(n)])
    p.aneis(linhas, cor, (False, True), liso=True)
    for q in range(quantos):
        a, t = rng.uniform(0, math.tau), rng.uniform(0.08, 0.95)
        s = 1.0 - t
        p.caixa((math.cos(a) * w / 2 * s * 0.98, y + h * t * 0.98 + 0.01, math.sin(a) * d / 2 * s * 0.98), (0.05, 0.03, 0.035), graos[q % len(graos)], rot=(rng.uniform(0, 180), 20, 10), em='d')


def palmaFolha(p, base, giro, comp, sobe, cai, cor, cor2, n=8, larg=0.6, em='k'):
    g = math.radians(giro)
    d, lado = Vector((math.sin(g), 0, math.cos(g))), Vector((math.cos(g), 0, -math.sin(g)))
    q = lambda t: Vector(base) + d * comp * t * (1 - 0.12 * t * t) + Vector((0, sobe * math.sin(min(1.0, t * 1.25) * math.pi * 0.62) - cai * t ** 2.4, 0))
    p.cano([q(i / 4) for i in range(5)], [0.045, 0.036, 0.028, 0.018, 0.007], 'JungleGrassDark', 4, em=em, tampas=(False, False))
    k = p.camada(em)
    for i in range(n):
        t = 0.1 + 0.86 * i / (n - 1)
        a, c = q(t), q(min(1.0, t + 0.13))
        w = larg * math.sin(math.pi * min(0.97, 0.18 + 0.78 * t)) ** 0.7
        for s in (-1, 1): k.face([a, c, q(min(1.0, t + 0.17)) + lado * s * w + Vector((0, -0.32 * w - 0.16 * t, 0))], cor if (i + (s > 0)) % 3 else cor2, both=True)


@cid('ic_coqueiro', 6.93, 8.35, 10.84, 'coqueiro alto de fazenda, quatro portes', solido=[(-0.2, 0, -0.2, 0.2, 5.0, 0.2)], pegada=(-0.3, 0, -0.3, 0.3, 5.0, 0.3), fora=True, variantes=4, frente=0.0)
def icCoqueiro(p, rng, i): fm.coqueiroDe(p, (7.2, 8.6, 5.9, 9.4)[i], (0.8, 1.6, 0.4, 1.1)[i], (70, 190, 310, 20)[i], 60 + i, 13, 2.9, 9, 8, 1 + i % 2, aneis_=(12, 14, 10, 15)[i])


@cid('ic_bananeira', 2.66, 2.52, 3.14, 'touceira de bananeira com cacho', solido=[(-0.25, 0, -0.25, 0.25, 1.8, 0.25)], pegada=(-0.4, 0, -0.4, 0.4, 2.0, 0.4), fora=True, variantes=3, frente=0.0)
def icBananeira(p, rng, i): fm.bananeiraDe(p, ((0.02, 0.0, 2.2), (-0.26, 0.2, 1.7), (0.16, -0.3, 1.15))[:3 - (i == 2)], 3 + i, 8)


@cid('ic_arvore', 6.48, 6.48, 5.76, 'árvore de quintal: mangueira, ipê amarelo ou jabuticabeira', solido=[(-0.28, 0, -0.28, 0.28, 2.6, 0.28)], pegada=(-0.4, 0, -0.4, 0.4, 2.6, 0.4), fora=True, variantes=3, frente=0.0)
def icArvore(p, rng, i):
    cores = (('BushGreen', 'LeafDark', 'JungleGrassDark'), ('BlossomYellow', 'BlossomYellow', 'BlossomYellowDark'), ('LeafMid', 'BushGreen', 'LeafDark'))[i]
    h, r = (2.5, 3.1, 2.0)[i], (2.75, 2.2, 1.9)[i]
    c = fm.arvoreDe(p, h, r, cores, ('BarkDark', 'BarkGray', 'BarkLight')[i], 11 + i * 3, (13, 11, 10)[i], (0.66, 0.6, 0.72)[i], (0.27, 0.19, 0.18)[i], 5)
    if i == 0:
        copa_ = BVHTree.FromBMesh(p.k.bm)
        for q in range(14):
            a, d = q * 2.4, r * rng.uniform(0.45, 0.8)
            x, z = c.x + math.cos(a) * d, c.z + math.sin(a) * d
            acha = copa_.ray_cast(Vector((x, 1.0, z)), Vector((0, 1, 0)))[0]
            if acha is None: continue
            y = acha.y - rng.uniform(0.2, 0.34)
            p.cano([(x, acha.y + 0.06, z), (x, y + 0.08, z)], 0.008, 'JungleGrass', 4, em='d')
            fm.fruta(p, x, y, z, 'manga', 0.085, em='d', cor=('BlossomYellow', 'BruteLight', 'LeafLight')[q % 3])
    if i == 2:
        for q in range(34):
            a, t = q * 2.4, 0.18 + 0.72 * ((q * 0.618) % 1)
            m = Vector((math.cos(a), 0, math.sin(a))) * 0.185
            p.bola((m.x + 0.06 * math.sin(t * 4 + 17), h * t, m.z + 0.06 * math.cos(t * 3 + 17) - 0.06), 0.034, ('LichPurple', 'EyeBlack')[q % 2], 0, em='d')


@cid('ic_laminas', 2.22, 0.12, 0.89, 'lâminas de serra de fita e discos pendurados; base a 0,9 m', onde='parede', solido=None)
def icLaminas(p, rng, i):
    p.bloco(-1.1, 1.36, 0, 1.1, 1.48, 0.035, 'WoodDark')
    for x, r in ((-0.72, 0.36), (-0.1, 0.3)):
        for q in range(3): p.cano([(x + math.cos(math.tau * k / 14) * (r - q * 0.03), 1.32 - r + math.sin(math.tau * k / 14) * (r - q * 0.03) * 1.02, 0.05 + q * 0.015) for k in range(14)], 0.012, 'SteelGrayLight', 4, fechado=True, em='d')
        p.bloco(x - 0.02, 1.33, 0.03, x + 0.02, 1.37, 0.12, 'MetalDark')
    for x, r in ((0.45, 0.27), (0.92, 0.17)):
        p.torno([(r, 0.02), (r, 0.035)], 'SteelGrayLight', 20, (x, 1.0, 0), 'z', liso=False)
        for k in range(20): p.d.face([(x + math.cos(math.tau * k / 20) * r, 1.0 + math.sin(math.tau * k / 20) * r, 0.03), (x + math.cos(math.tau * (k + 0.2) / 20) * (r + 0.03), 1.0 + math.sin(math.tau * (k + 0.2) / 20) * (r + 0.03), 0.03), (x + math.cos(math.tau * (k + 0.7) / 20) * r, 1.0 + math.sin(math.tau * (k + 0.7) / 20) * r, 0.03)], 'EyeWhite', both=True)
        p.torno([(0.05, 0.035), (0.05, 0.045)], 'HullRed', 10, (x, 1.0, 0), 'z')


@cid('ic_moenda', 2.37, 1.54, 2.30, 'moenda de cana de três rolos com engrenagem; cana entra por +z', fora=False, frente=0.8)
def icMoenda(p, rng, i):
    p.bloco(-1.0, 0, -0.65, 1.0, 0.26, 0.65, 'WoodDark', 0.03)
    for x in (-0.9, 0.9):
        p.bloco(x - 0.14, 0.26, -0.6, x + 0.14, 1.9, -0.34, 'PlankDark', 0.02)
        p.bloco(x - 0.14, 0.26, 0.34, x + 0.14, 1.9, 0.6, 'PlankDark', 0.02)
        p.bloco(x - 0.17, 1.9, -0.68, x + 0.17, 2.12, 0.68, 'WoodDark', 0.025)
        p.bloco(x - 0.1, 0.8, -0.34, x + 0.1, 1.6, 0.34, 'MetalPlateDark', 0.015)
        for z in (-0.5, 0.5): p.torno([(0.035, 2.12), (0.035, 2.24), (0.06, 2.25), (0.05, 2.3)], 'MetalDark', 6, (x, 0, z), em='d')
    for y, z in ((1.0, 0.25), (1.0, -0.25), (1.44, 0.0)):
        p.torno([(0.05, -1.05), (0.05, -0.76), (0.2, -0.75), (0.2, 0.75), (0.05, 0.76), (0.05, 1.05)], 'MetalPlate', 14, (0, y, z), 'x', liso=False)
        for q in range(4): p.torno([(0.208, 0), (0.208, 0.03)], 'MetalDark', 12, (-0.6 + q * 0.4, y, z), 'x', em='d', liso=False)
        p.torno([(0.23, 1.06), (0.23, 1.16)], ferroVelho, 16, (0, y, z), 'x', liso=False)
        for q in range(8): p.caixa((1.11, y + math.cos(q * math.tau / 12) * 0.235, z + math.sin(q * math.tau / 12) * 0.235), (0.1, 0.05, 0.05), 'MetalDark', rot=(0, math.degrees(q * math.tau / 12), 0), em='d')
    p.folha([[(-0.7, 0.62, -0.55), (0.7, 0.62, -0.55)], [(-0.7, 0.5, 0.1), (0.7, 0.5, 0.1)], [(-0.7, 0.42, 0.75), (0.7, 0.42, 0.75)]], cobre, 0.02)
    for q in range(9): p.cano([(-0.55 + q * 0.13, 1.16 + 0.03 * (q % 2), 0.1), (-0.5 + q * 0.12, 1.24, 0.82)], 0.022, ('CropGreen', 'BlossomYellowDark', 'JungleLeafLight')[q % 3], 5, em='d')
    p.torno([(0.05, 1.05), (0.05, 1.3)], 'MetalDark', 8, (0, 1.44, 0), 'x')
    p.bloco(-0.32, 0, 0.62, 0.32, 0.36, 0.86, 'PlankLight', 0.015)


@cid('ic_tacho', 1.73, 1.71, 1.22, 'tacho de cobre em fornalha de tijolo; boca do fogo em +z', frente=0.6, variantes=2)
def icTacho(p, rng, i):
    p.bloco(-0.74, 0, -0.74, 0.74, 0.74, 0.74, 'Brick', 0.03)
    p.bloco(-0.78, 0.74, -0.78, 0.78, 0.84, 0.78, 'StoneBlock', 0.02)
    for y in range(5):
        for x in range(4):
            if 0 < x < 3 and y < 3: continue
            u = -0.7 + x * 0.36 + (y % 2) * 0.06
            p.bloco(u, 0.03 + y * 0.145, 0.735, u + 0.3, 0.15 + y * 0.145, 0.76, ('Clay', 'TimberRed', 'Brick')[(x + y) % 3], em='d')
    p.prisma([(-0.27, 0.02), (0.27, 0.02), (0.27, 0.34), (0.16, 0.48), (-0.16, 0.48), (-0.27, 0.34)], 'z', 0.7, 0.75, 'Soot')
    for q in range(4): p.cano([(-0.18 + q * 0.12, 0.07, 0.62), (-0.14 + q * 0.1, 0.1, 0.92)], 0.04, 'BarkDark', 6, em='d')
    if i == 0: p.caixa((0, 0.15, 0.755), (0.3, 0.14, 0.02), 'Ember', em='g')
    p.torno([(0.64, 0.8), (0.68, 1.06), (0.72, 1.12), (0.66, 1.12), (0.6, 0.98)], cobre, 18, tampas=(True, False))
    p.torno([(0.63, 0.97), (0.62, 1.0)], ('BlossomYellowDark', 'BarkDark')[i], 18, tampas=(False, True))
    for s in (-1, 1): p.cano([(s * 0.7, 1.0, -0.14), (s * 0.84, 1.04, -0.12), (s * 0.84, 1.04, 0.12), (s * 0.7, 1.0, 0.14)], 0.024, cobreEscuro, 6, 0.05)
    p.cano([(0.2, 0.95, 0.1), (0.42, 1.2, 0.68)], 0.02, 'WoodLight', 6, em='d')


@cid('ic_alambique', 2.95, 1.75, 2.88, 'alambique de cobre com serpentina; base de tijolo', frente=0.6)
def icAlambique(p, rng, i):
    p.torno([(0.68, 0), (0.68, 0.7), (0.72, 0.72), (0.72, 0.8)], 'Brick', 14, (-0.75, 0, 0), liso=False)
    p.prisma([(-0.2, 0.05), (0.2, 0.05), (0.2, 0.3), (0, 0.42), (-0.2, 0.3)], 'z', 0.6, 0.69, 'Soot')
    with p.frame(-0.75, 0, 0):
        p.torno([(0.56, 0.78), (0.62, 1.0), (0.6, 1.35), (0.42, 1.62), (0.24, 1.72), (0.22, 1.86), (0.36, 2.0), (0.4, 2.2), (0.28, 2.46), (0.1, 2.6)], cobre, 18)
        for y, r in ((1.18, 0.62), (1.72, 0.25), (2.2, 0.405)): p.torno([(r + 0.005, y), (r + 0.02, y + 0.02), (r + 0.005, y + 0.05)], cobreEscuro, 18)
        for a in range(10): p.bola((math.cos(a * 0.628) * 0.625, 1.2, math.sin(a * 0.628) * 0.625), 0.02, cobreEscuro, em='d')
    p.cano([(-0.75, 2.55, 0), (-0.75, 2.8, 0), (0.0, 2.72, 0), (0.85, 1.95, 0), (0.85, 1.5, 0)], [0.1, 0.085, 0.07, 0.05, 0.05], cobre, 10, 0.18)
    p.torno([(0.6, 0.1), (0.64, 0.14), (0.62, 1.5), (0.66, 1.54), (0.6, 1.54), (0.58, 1.46)], 'PlankDark', 16, (0.85, 0, 0), liso=False, tampas=(True, False))
    for y in (0.35, 0.85, 1.35): p.torno([(0.64, y), (0.645, y + 0.05)], 'MetalDark', 16, (0.85, 0, 0), liso=False)
    p.torno([(0.585, 1.4), (0.58, 1.42)], 'AquaShallow', 16, (0.85, 0, 0), tampas=(False, True))
    p.torno([(0.5, 0), (0.5, 0.1)], 'StoneBlock', 12, (0.85, 0, 0))
    p.cano([(0.85, 0.42, 0.55), (0.85, 0.4, 0.82), (0.85, 0.3, 0.84)], 0.025, cobreEscuro, 7, 0.04)
    p.torno([(0.13, 0), (0.17, 0.08), (0.16, 0.24), (0.14, 0.22)], cobre, 12, (0.85, 0, 0.86), tampas=(True, False))


@cid('ic_cana_feixe', 2.10, 0.96, 0.63, 'feixes de cana cortada', fora=True, variantes=2)
def icCanaFeixe(p, rng, i):
    fm.livre(p)
    n = 0
    for fila, m in enumerate((7, 6, 5, 3)):
        for q in range(m):
            y, z = 0.055 + fila * 0.098, (q - (m - 1) / 2) * 0.118 + rng.uniform(-0.01, 0.01)
            a, g, n = rng.uniform(-0.05, 0.05), rng.uniform(-0.02, 0.02), n + 1
            r, tons = rng.uniform(0.044, 0.053), (('CropGreen', 'LeafLight'), ('BlossomYellowDark', 'HayDark'), ('JungleLeafLight', 'CropGreen'), ('BirchLeaf', 'CropGreen'))[(n + i) % 4]
            pts, raios, k = [], [], 6
            for s in range(k):
                x0, x1 = -0.98 + 1.96 * s / k, -0.98 + 1.96 * (s + 1) / k
                for x, w in ((x0 + 0.012, 0.9), (x1 - 0.012, 0.95), (x1, 1.13)):
                    pts.append((x + a, 0.012 * math.sin(x * 2 + n), g * x))
                    raios.append(r * w)
            with p.frame(0, y, z, 0, rng.uniform(0, 60)): p.cano(pts, raios, lambda c, _, t=tons: 'DryBush' if c % 3 else t[(c // 3) % 2], 6, liso=False)
            pts = [(c[0], c[1] + y, c[2] + z) for c in pts]
            for s in (-1, 1):
                fim = Vector(pts[0] if s < 0 else pts[-1])
                p.torno([(r * 0.86, 0), (r * 0.8, s * 0.008)], 'MeadowGrass' if n % 2 else 'DuneLight', 7, tuple(fim), 'x')
            if n % 3 == 0:
                for v in range(3): fm.folhaViva(p, (pts[-1][0] - 0.02, y + 0.02, z), 90 + rng.uniform(-24, 24), -rng.uniform(0.32, 0.5), 0.035, ('DryBush', 'CropGreen', 'HayDark')[v], sobe=-0.32, cai=0.2, n=3, em='d', cabo=0.7)
    for x in (-0.52, 0.52):
        for d in (-0.018, 0.018): p.cano([(x + d, 0.017, -0.37), (x + d, 0.06, -0.425), (x + d, 0.17, -0.375), (x + d, 0.27, -0.31), (x + d, 0.375, -0.19), (x + d, 0.42, -0.08), (x + d, 0.42, 0.08), (x + d, 0.375, 0.19), (x + d, 0.27, 0.31), (x + d, 0.17, 0.375), (x + d, 0.06, 0.425), (x + d, 0.017, 0.37)], 0.017, 'Rope', 7, fechado=True)
        p.torno([(0.028, -0.03), (0.036, 0), (0.028, 0.03)], 'Rope', 8, (x, 0.435, 0), 'x')
        for s in (-1, 1): p.cano([(x, 0.435, 0), (x + 0.04 * s, 0.455, 0.03), (x + 0.075 * s, 0.425, 0.06)], [0.012, 0.011, 0.008], 'Rope', 6, em='d')


@cid('ic_lenha', 1.28, 0.63, 0.75, 'lenha rachada empilhada, leve', fora=True, variantes=2)
def icLenha(p, rng, i):
    for y in range(5):
        for q in range(4): tora(p, (-0.62 + rng.uniform(0, 0.06), 0.08 + y * 0.15, -0.23 + q * 0.15 + (y % 2) * 0.04), (0.6 + rng.uniform(0, 0.05), 0.08 + y * 0.15, -0.23 + q * 0.15 + (y % 2) * 0.04), 0.075, ('BarkLight', 'BarkDark')[(q + y) % 2], 'LogEnd', 5)


@cid('ic_formas', 1.80, 0.80, 0.94, 'mesa de rapadura com formas e blocos prontos', frente=0.6, tampos=[(0.82, -0.85, -0.2, -0.35, 0.35)])
def icFormas(p, rng, i):
    ripas(p, -0.9, 0.9, 0.76, 0.82, -0.4, 0.4, 5, ('PlankLight', 'WoodLight'), 'z', 0.03)
    for x in (-0.78, 0.78):
        for z in (-0.3, 0.3): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 0.76, z + 0.05, 'WoodDark')
    for x in (-0.78, 0.78): p.bloco(x - 0.03, 0.2, -0.3, x + 0.03, 0.28, 0.3, 'WoodDark')
    for a in range(3):
        for b_ in range(3):
            x, z = 0.0 + a * 0.28, -0.24 + b_ * 0.24
            p.bloco(x - 0.12, 0.82, z - 0.1, x + 0.12, 0.92, z + 0.1, 'WoodDark')
            p.bloco(x - 0.1, 0.9, z - 0.08, x + 0.1, 0.935, z + 0.08, ('BlossomYellowDark', 'Clay', 'BarkLight')[(a + b_) % 3], em='d')


@cid('ic_carro_boi', 2.16, 4.27, 1.76, 'carro de boi carregado de cana; canga para +z', fora=True, solido=[(-0.95, 0, -1.9, 0.95, 1.3, 0.7), (-0.1, 0.5, 0.7, 0.1, 0.8, 2.1)], pegada=(-1.1, 0, -2.1, 1.1, 1.6, 2.2), frente=0.0)
def icCarroBoi(p, rng, i):
    ripas(p, -0.8, 0.8, 0.86, 0.95, -1.9, 0.8, 6, ('PlankDark', 'WoodDark'), 'x', 0.05)
    p.cano([(-1.05, 0.72, -0.6), (1.05, 0.72, -0.6)], 0.075, 'WoodDark', 8)
    for s in (-1, 1):
        p.torno([(0.72, -0.05), (0.72, 0.05)], 'PlankDark', 16, (s * 0.98, 0.72, -0.6), 'x', liso=False)
        p.torno([(0.735, -0.06), (0.735, 0.06), (0.67, 0.065), (0.67, -0.065), (0.735, -0.06)], 'MetalDark', 16, (s * 0.98, 0.72, -0.6), 'x', liso=False, tampas=(False, False))
        p.torno([(0.14, -0.1), (0.14, 0.1)], 'MetalDark', 10, (s * 0.98, 0.72, -0.6), 'x')
        for q in range(4): p.cano([(s * 0.78, 0.9, -1.75 + q * 0.75), (s * 0.95, 1.75, -1.8 + q * 0.78)], 0.035, 'BarkLight', 6)
    p.barra((0, 0.86, 0.6), (0, 0.6, 2.05), 0.11, 0.11, 'WoodDark')
    p.cano([(-0.85, 0.72, 2.05), (-0.4, 0.62, 2.08), (0, 0.72, 2.05), (0.4, 0.62, 2.08), (0.85, 0.72, 2.05)], 0.06, 'WoodLight', 7)
    p.barra((0.12, 0.6, 1.9), (0.3, 0.0, 1.95), 0.07, 0.07, 'BarkDark')
    for q in range(20):
        y, x = 1.0 + (q // 7) * 0.13, -0.6 + (q % 7) * 0.2
        p.cano([(x, y, -2.05 + rng.uniform(0, 0.2)), (x + 0.03, y + 0.05, 0.9 + rng.uniform(-0.2, 0.1))], 0.05, ('CropGreen', 'JungleLeafLight', 'BlossomYellowDark')[q % 3], 5, liso=False)


@cid('ic_carteira', 0.60, 0.89, 0.79, 'carteira escolar com cadeira; aluno olha para +z', familia='assento', variantes=3, frente=0.0)
def icCarteira(p, rng, i):
    p.caixa((0, 0.7, 0.2), (0.6, 0.03, 0.42), 'PlankLight', rot=(0, 6, 0))
    p.bloco(-0.27, 0.54, 0.05, 0.27, 0.57, 0.38, 'WoodDark')
    for s in (-1, 1): p.cano([(s * 0.27, 0.68, 0.36), (s * 0.27, 0.02, 0.4), (s * 0.27, 0.02, -0.4), (s * 0.2, 0.42, -0.4), (s * 0.2, 0.78, -0.46)], 0.016, 'PaintGreen', 6, 0.05)
    p.bloco(-0.21, 0.42, -0.42, 0.21, 0.45, -0.04, 'PlankLight')
    p.bloco(-0.21, 0.6, -0.47, 0.21, 0.79, -0.44, 'PlankLight')
    if i: p.caixa((0.05, 0.728, 0.2), (0.2, 0.02, 0.27), ('ClothRed', 'ClothBlue')[i - 1], rot=(12, 6, 0), em='d')


@cid('ic_lousa', 3.00, 0.14, 1.40, 'quadro-negro de escola com lição; base a 0,9 m', onde='parede', solido=None)
def icLousa(p, rng, i):
    p.bloco(-1.5, 0.05, 0, 1.5, 1.4, 0.035, 'WoodDark')
    p.bloco(-1.42, 0.13, 0.03, 1.42, 1.32, 0.045, 'PineDark')
    p.bloco(-1.45, 0.0, 0.0, 1.45, 0.05, 0.14, 'WoodLight')
    p.texto('A E I O U', (-0.55, 1.05, 0.049), 0.2, claro, em='d')
    p.texto('A ILHA TEM MAR', (-0.5, 0.75, 0.049), 0.12, claro, em='d')
    p.texto('O BOI BEBE ÁGUA', (-0.5, 0.52, 0.049), 0.12, 'BlossomYellow', em='d')
    p.texto('3 + 4 = 7', (0.95, 1.08, 0.049), 0.13, claro, em='d')
    p.texto('8 - 5 = ?', (0.95, 0.84, 0.049), 0.13, claro, em='d')
    p.prisma([(0.7, 0.25), (1.2, 0.25), (1.2, 0.5), (0.95, 0.66), (0.7, 0.5)], 'z', 0.044, 0.048, 'BlossomPink', em='d')
    for q in range(3): p.bloco(-0.3 + q * 0.16, 0.05, 0.05, -0.2 + q * 0.16, 0.065, 0.07, ('EyeWhite', 'BlossomYellow', 'BlossomPink')[q], em='d')


@cid('ic_rede', 2.82, 0.83, 1.45, 'rede de varanda em dois mourões', solido=[(-1.4, 0, -0.08, -1.25, 1.45, 0.08), (1.25, 0, -0.08, 1.4, 1.45, 0.08)], pegada=(-1.45, 0, -0.45, 1.45, 1.4, 0.45), variantes=3, frente=0.0)
def icRede(p, rng, i):
    cores = (('ClothBlue', 'ClothWhite'), ('ClothRed', 'PlasterCream'), ('PaintGreen', 'ClothYellow'))[i]
    for s in (-1, 1):
        p.cano([(s * 1.34, 0, 0), (s * 1.34, 1.45, 0)], [0.07, 0.06], 'BarkLight', 7)
        p.barra((s * 1.34, 0.04, -0.4), (s * 1.34, 0.04, 0.4), 0.09, 0.08, 'WoodDark')
        for z in (-0.3, -0.1, 0.1, 0.3): p.cano([(s * 1.3, 1.3, 0), (s * 0.92, 0.95, z)], 0.008, 'Rope', 4, em='d')
    n = 9
    for q in range(n):
        x0, x1 = -0.95 + 1.9 * q / n, -0.95 + 1.9 * (q + 1) / n
        y = lambda x: 0.42 + 0.55 * (x / 0.95) ** 2
        p.folha([[(x, y(x) + 0.3, -0.42 + 0.08 * abs(x)), (x, y(x), -0.2), (x, y(x) - 0.03, 0.05), (x, y(x), 0.22), (x, y(x) + 0.22, 0.42 - 0.08 * abs(x))] for x in (x0, x1)], cores[q % 2], 0.015, liso=False)


@cid('ic_oratorio', 0.90, 0.40, 1.62, 'oratório de madeira com santa inventada', frente=0.5, luz=(0, 1.1, 0.3))
def icOratorio(p, rng, i):
    p.bloco(-0.42, 0, -0.18, 0.42, 0.8, 0.16, 'PlankDark', 0.02)
    p.bloco(-0.45, 0.8, -0.2, 0.45, 0.85, 0.2, 'WoodDark', 0.015)
    folhaPorta(p, -0.38, 0.08, 0, 0.74, 0.16, 'PlasterSky', 0.02, almofada='PlasterCream')
    folhaPorta(p, 0, 0.08, 0.38, 0.74, 0.16, 'PlasterSky', 0.02, almofada='PlasterCream')
    p.prisma([(-0.32, 0.85), (0.32, 0.85), (0.32, 1.36), (0, 1.58), (-0.32, 1.36)], 'z', -0.17, -0.12, 'WoodDark')
    for s in (-1, 1):
        p.bloco(s * 0.32 - 0.02, 0.85, -0.15, s * 0.32 + 0.02, 1.36, 0.08, 'PlasterSky')
        p.prisma([(s * 0.36, 1.34), (s * 0.36, 1.39), (0, 1.62), (0, 1.57)], 'z', -0.15, 0.1, 'TimberRed')
    p.torno([(0.09, 0.85), (0.11, 0.9), (0.08, 1.1), (0.045, 1.18)], 'ClothBlue', 10)
    p.bola((0, 1.22, 0), 0.05, 'Skin', 1)
    p.torno([(0.09, 1.02), (0.075, 1.2), (0.055, 1.28), (0.01, 1.3)], 'PlasterSky', 10, (0, 0, -0.02))
    for s in (-1, 1):
        p.torno([(0.02, 0.85), (0.018, 0.96)], 'MushroomCream', 6, (s * 0.22, 0, 0.08))
        p.torno([(0.003, 0), (0.01, 0.015), (0.001, 0.045)], 'Flash', 5, (s * 0.22, 0.96, 0.08), em='g')


@cid('ic_ordenha', 1.67, 2.50, 1.59, 'baia de ordenha com canzil e ordenhadeira; vaca entra por -z', solido=[(-0.85, 0, -1.2, -0.75, 1.3, 1.25), (0.75, 0, -1.2, 0.85, 1.3, 1.25), (-0.75, 0, 0.75, 0.75, 0.6, 1.25)], pegada=(-0.85, 0, -1.3, 0.85, 1.6, 1.3), frente=0.0)
def icOrdenha(p, rng, i):
    for s in (-1, 1):
        for y in (0.45, 0.85, 1.22): p.cano([(s * 0.8, y, -1.2), (s * 0.8, y, 1.2)], 0.028, 'SteelGrayLight', 7)
        for z in (-1.2, 0, 1.2): p.cano([(s * 0.8, 0, z), (s * 0.8, 1.26, z)], 0.036, 'SteelGrayLight', 7)
        p.cano([(s * 0.14, 0.6, 0.72), (s * 0.14, 1.55, 0.72)], 0.028, 'PaintGreen', 7)
    p.cano([(-0.8, 1.55, 0.72), (0.8, 1.55, 0.72)], 0.032, 'PaintGreen', 7)
    for s in (-1, 1): p.cano([(s * 0.8, 1.22, 0.72), (s * 0.8, 1.55, 0.72)], 0.03, 'PaintGreen', 7)
    p.prisma([(0.8, 0.0), (1.25, 0.0), (1.25, 0.6), (1.17, 0.6), (1.1, 0.24), (0.9, 0.24), (0.86, 0.45), (0.78, 0.45)], 'x', -0.72, 0.72, 'Concrete')
    p.bloco(-0.66, 0.24, 0.92, 0.66, 0.32, 1.09, 'Hay', em='d')
    p.torno([(0.15, 0), (0.17, 0.05), (0.17, 0.26), (0.1, 0.34), (0.1, 0.38)], inox, 12, (0.35, 0, -0.35))
    for q in range(4): p.cano([(0.35, 0.36, -0.35), (0.2, 0.62, -0.3 + q * 0.08), (0.05, 0.4, -0.32 + q * 0.08)], 0.012, 'Rubber', 5, 0.06, em='d')
    p.cano([(0.35, 0.36, -0.35), (0.55, 1.0, -0.3), (0.78, 1.22, -0.3)], 0.018, 'Rubber', 6, 0.1)


@cid('ic_latao', 0.37, 0.34, 0.65, 'latão de leite', variantes=2)
def icLatao(p, rng, i):
    cor = ('SteelGrayLight', 'MetalLight')[i]
    p.torno([(0.16, 0), (0.17, 0.02), (0.17, 0.4), (0.1, 0.5), (0.1, 0.56), (0.13, 0.57), (0.13, 0.62), (0.04, 0.65)], cor, 12)
    for s in (-1, 1): p.cano([(s * 0.1, 0.52, 0), (s * 0.175, 0.5, 0), (s * 0.17, 0.36, 0)], 0.01, 'MetalDark', 5, em='d')
    p.torno([(0.173, 0.2), (0.173, 0.23)], 'ClothBlue' if i else 'ClothRed', 12, em='d')


@cid('ic_tanque_leite', 2.20, 1.29, 1.75, 'tanque resfriador de leite em inox com agitador e painel', frente=0.6)
def icTanqueLeite(p, rng, i):
    p.torno([(0.02, -1.1), (0.45, -1.06), (0.6, -0.96), (0.6, 0.96), (0.45, 1.06), (0.02, 1.1)], inox, 18, (0, 0.85, 0), 'x')
    for x in (-0.55, 0.55): p.torno([(0.61, x - 0.03), (0.61, x + 0.03)], 'SteelGrayDark', 18, (0, 0.85, 0), 'x')
    for x in (-0.75, 0.75):
        for z in (-0.4, 0.4): p.cano([(x, 0, z), (x, 0.5, z * 0.9)], 0.04, 'SteelGrayDark', 7)
    p.torno([(0.2, 1.42), (0.2, 1.52), (0.12, 1.55)], 'SteelGrayDark', 12, (-0.4, 0, 0))
    p.bloco(0.2, 1.4, -0.14, 0.5, 1.68, 0.14, 'PaintGreen', 0.02)
    p.torno([(0.1, 1.68), (0.09, 1.74)], 'SteelGrayDark', 10, (0.35, 0, 0))
    p.bloco(0.62, 0.72, 0.56, 1.0, 1.12, 0.66, claro, 0.015)
    p.texto('4°C', (0.81, 0.98, 0.665), 0.1, 'LightBladeGreen', em='g')
    for q in range(3): botao(p, 0.7 + q * 0.11, 0.82, 0.66, 0.018, ('Red', 'ClothBlack', 'PaintGreen')[q], None)
    p.cano([(-0.2, 0.28, 0), (-0.2, 0.18, 0.3), (-0.2, 0.18, 0.62)], 0.04, inox, 8, 0.05)
    p.torno([(0.05, 0.6), (0.05, 0.68)], 'Red', 8, (-0.2, 0.18, 0), 'z')


@cid('ic_prensa_queijo', 1.44, 0.72, 1.80, 'prensa de queijo com duas colunas de formas', frente=0.6)
def icPrensaQueijo(p, rng, i):
    p.bloco(-0.72, 0.62, -0.36, 0.72, 0.7, 0.36, 'LabWhite', 0.015)
    for x in (-0.64, 0.64):
        for z in (-0.28, 0.28): p.bloco(x - 0.04, 0, z - 0.04, x + 0.04, 0.62, z + 0.04, 'SteelGrayLight')
        p.bloco(x - 0.045, 0.7, -0.06, x + 0.045, 1.6, 0.06, 'WoodDark')
    p.bloco(-0.72, 1.5, -0.08, 0.72, 1.66, 0.08, 'WoodDark', 0.015)
    for x in (-0.3, 0.3):
        for q in range(3): p.torno([(0.17, 0.7 + q * 0.16), (0.18, 0.72 + q * 0.16), (0.18, 0.85 + q * 0.16)], ('PlasterCream', 'LabWhite')[q % 2], 14, (x, 0, 0))
        p.cano([(x, 1.18, 0), (x, 1.78, 0)], 0.03, 'MetalDark', 8)
        p.torno([(0.15, 1.17), (0.15, 1.21)], 'WoodLight', 12, (x, 0, 0))
        p.cano([(x - 0.22, 1.78, 0), (x + 0.22, 1.78, 0)], 0.018, 'MetalDark', 6)
    p.torno([(0.13, 0), (0.17, 0.26), (0.18, 0.28)], 'SteelGrayLight', 12, (0, 0, 0.1))


@cid('ic_estante_queijo', 1.79, 0.47, 2.10, 'estante de cura cheia de queijos', frente=0.6, variantes=2)
def icEstanteQueijo(p, rng, i):
    fm.livre(p)
    for x in (-0.86, 0.86):
        for z in (-0.2, 0.2): fm.chanfrado(p, x - 0.033, 0, z - 0.033, x + 0.033, 2.1, z + 0.033, 'WoodDark', 0.008)
        p.barra((x, 0.25, -0.18), (x, 1.05, 0.18), 0.02, 0.045, 'WoodLight')
        p.barra((x, 1.15, 0.18), (x, 1.95, -0.18), 0.02, 0.045, 'WoodLight')
    for l, y in enumerate((0.2, 0.66, 1.12, 1.58, 2.02)):
        for s in (-1, 1): p.bloco(-0.86, y - 0.035, s * 0.2 - 0.018, 0.86, y + 0.002, s * 0.2 + 0.018, 'WoodDark')
        for q in range(4): fm.chanfrado(p, -0.84, y, -0.215 + q * 0.112, 0.84, y + 0.03, -0.215 + q * 0.112 + 0.092, ('PlankLight', 'WoodLight')[(q + l) % 2], 0.005)
        if y > 2: continue
        for q in range(4):
            x, c = -0.63 + q * 0.42, (q * 3 + l * 2 + i) % 7
            r, h, yy = rng.uniform(0.155, 0.185), rng.uniform(0.11, 0.15), y + 0.03
            cor, borda = (('BlossomYellow', 'Hay'), ('CharFur', 'EyeWhite'), ('ScorpionAmber', 'Hay'), ('HullRed', 'Hay'), ('DuneLight', 'CharFur'), ('BlossomYellowDark', 'Hay'), ('BarkDark', 'Hay'))[c]
            if c == 4:
                for u in range(3):
                    for v in range(2): p.torno([(0.05, yy + v * 0.055), (0.058, yy + 0.01 + v * 0.055), (0.058, yy + 0.042 + v * 0.055), (0.05, yy + 0.052 + v * 0.055)], ('EyeWhite', 'CharFur')[v], 14, (x - 0.09 + 0.09 * u, 0, 0.05 * (-1) ** u))
                continue
            if c in (2, 5): fm.queijoDe(p, x, yy, 0, r, h, borda, cor, 62, 20 * (-1) ** q)
            else:
                p.torno([(r * 0.9, yy), (r, yy + h * 0.14), (r * 1.015, yy + h * 0.5), (r, yy + h * 0.86), (r * 0.9, yy + h)], cor, 24, (x, 0, 0))
                p.torno([(r * 0.62, yy + h - 0.001), (r * 0.58, yy + h + 0.003)], 'PlasterCream' if cor != 'CharFur' else 'HullRed', 20, (x, 0, 0), tampas=(False, True))
                if c == 1:
                    for v in range(8): p.cano([(x + math.cos(v * 0.785) * r * f, yy + g, math.sin(v * 0.785) * r * f) for f, g in ((0.92, 0.004), (1.03, h * 0.5), (0.92, h - 0.002))], 0.006, 'KhakiLight', 4)


@cid('ic_cocho', 2.40, 0.80, 0.62, 'cocho de ração do curral', fora=True, variantes=2)
def icCocho(p, rng, i):
    p.prisma([(-0.4, 0.62), (-0.24, 0.16), (0.24, 0.16), (0.4, 0.62), (0.33, 0.62), (0.2, 0.24), (-0.2, 0.24), (-0.33, 0.62)], 'x', -1.19, 1.19, 'PlankDark')
    for x in (-1.175, 1.175): p.prisma([(-0.37, 0.59), (-0.23, 0.175), (0.23, 0.175), (0.37, 0.59)], 'x', x - 0.03, x + 0.03, 'WoodDark')
    for x in (-0.85, 0.85): p.bloco(x - 0.06, 0, -0.32, x + 0.06, 0.155, 0.32, 'WoodDark')
    p.prisma([(-0.29, 0.5), (-0.2, 0.25), (0.2, 0.25), (0.29, 0.5)], 'x', -1.13, 1.13, ('Hay', 'AquaShallow')[i])


@cid('ic_fardo', 1.14, 0.54, 0.50, 'fardo de feno retangular', fora=True, variantes=2, tampos=[(0.48, -0.5, 0.5, -0.24, 0.24)])
def icFardo(p, rng, i):
    p.bloco(-0.54, 0, -0.26, 0.54, 0.48, 0.26, ('Hay', 'HayDark')[i], 0.04)
    for x in (-0.28, 0.28): p.bloco(x - 0.012, -0.0, -0.267, x + 0.012, 0.487, 0.267, 'Rope', em='d')
    for q in range(16):
        a = rng.uniform(-0.5, 0.5)
        p.d.face([(a, 0.48, rng.uniform(-0.2, 0.2)), (a + 0.12, 0.5, rng.uniform(-0.2, 0.2)), (a + 0.05, 0.482, 0.05)], ('HayDark', 'Hay')[i], both=True)


@cid('ic_rolo_feno', 1.49, 1.34, 1.52, 'rolo grande de feno', fora=True, variantes=2)
def icRoloFeno(p, rng, i):
    p.torno([(0.7, -0.66), (0.75, -0.6), (0.75, 0.6), (0.7, 0.66)], ('Hay', 'HayDark')[i], 18, (0, 0.74, 0), 'z')
    for z in (-0.4, 0, 0.4): p.torno([(0.756, z - 0.015), (0.756, z + 0.015)], 'Rope', 18, (0, 0.74, 0), 'z', em='d', liso=False)
    for s in (-1, 1):
        for r in (0.55, 0.36, 0.18): p.torno([(r, 0.655), (r - 0.05, 0.668)] if s > 0 else [(r - 0.05, -0.668), (r, -0.655)], ('HayDark', 'Hay')[i], 14, (0, 0.74, 0), 'z', em='d', liso=False, tampas=(False, False))


@cid('ic_arreios', 1.62, 0.25, 1.01, 'arreios, sela e chapéu em ganchos; base a 0,9 m', onde='parede', solido=None)
def icArreios(p, rng, i):
    p.bloco(-0.8, 0.95, 0, 0.8, 1.08, 0.035, 'WoodDark')
    for q in range(5): p.cano([(-0.64 + q * 0.32, 1.0, 0.03), (-0.64 + q * 0.32, 1.0, 0.12), (-0.64 + q * 0.32, 1.06, 0.14)], 0.012, 'MetalDark', 5)
    p.cano([(-0.64, 1.02, 0.12), (-0.74, 0.6, 0.07), (-0.62, 0.3, 0.07), (-0.54, 0.6, 0.07), (-0.63, 1.0, 0.12)], 0.016, 'Leather', 6)
    p.cano([(-0.32, 1.02, 0.12), (-0.42, 0.45, 0.07), (-0.3, 0.12, 0.07), (-0.2, 0.45, 0.07), (-0.31, 1.0, 0.12)], 0.013, 'Rope', 6)
    coxim(p, 0.12, 0.52, 0.14, 0.42, 0.3, 0.22, 'Leather', 'WoodDark', giro=(0, 0, 0))
    p.torno([(0.2, 0), (0.19, 0.02), (0.1, 0.03), (0.09, 0.14), (0.05, 0.16)], 'Hay', 12, (0.62, 0.86, 0.03), 'z')
    p.torno([(0.104, 0.035), (0.102, 0.06)], 'TimberRed', 12, (0.62, 0.86, 0.03), 'z', em='d')


@cid('ic_cafe_monte', 2.41, 1.97, 0.62, 'monte de café secando no terreiro', fora=True, variantes=3, solido=[(-0.7, 0, -0.6, 0.7, 0.4, 0.6)], pegada=(-1.2, 0, -1.0, 1.2, 0.6, 1.0), centra='xyz')
def icCafeMonte(p, rng, i): monteDe(p, 2.4, 2.0, (0.62, 0.5, 0.56)[i], ('BarkDark', 'TimberRed', 'Clay')[i], ('Berry', 'BarkLight', 'TimberRed'), rng, 12, 34)


@cid('ic_rodo', 0.88, 0.37, 1.75, 'rodo de café encostado; costas em -z', solido=None, fora=True)
def icRodo(p, rng, i):
    p.barra((0, 0.05, 0.16), (0, 1.74, -0.17), 0.035, 0.035, 'WoodLight')
    p.bloco(-0.44, 0, 0.14, 0.44, 0.16, 0.18, 'PlankDark')
    p.barra((-0.2, 0.12, 0.15), (0, 0.5, 0.08), 0.025, 0.025, 'WoodLight')
    p.barra((0.2, 0.12, 0.15), (0, 0.5, 0.08), 0.025, 0.025, 'WoodLight')


@cid('ic_peneiras', 1.25, 0.09, 0.97, 'três peneiras de palha na parede; base a 1 m', onde='parede', solido=None)
def icPeneiras(p, rng, i):
    for x, y, r in ((-0.34, 0.62, 0.3), (0.3, 0.68, 0.32), (0.1, 0.24, 0.22)):
        p.torno([(r, 0.0), (r, 0.09), (r - 0.025, 0.09), (r - 0.025, 0.03)], 'WoodLight', 16, (x, y, 0.01), 'z', tampas=(True, False))
        p.torno([(r - 0.03, 0.03), (r - 0.031, 0.036)], 'Hay', 16, (x, y, 0.01), 'z', tampas=(False, True))
        for q in range(-3, 4):
            w = math.sqrt(max(0.0, (r - 0.03) ** 2 - (q * r * 0.25) ** 2))
            p.bloco(x + q * r * 0.25 - 0.006, y - w, 0.045, x + q * r * 0.25 + 0.006, y + w, 0.05, 'HayDark', em='d')


@cid('ic_sacas_cafe', 1.94, 1.11, 1.27, 'pilha de sacas de café com carimbo', variantes=2, tampos=[])
def icSacasCafe(p, rng, i):
    for y in range((5, 3)[i]):
        for q in range(2):
            x = -0.46 + q * 0.92 + rng.uniform(-0.03, 0.03)
            p.almofada((x, 0.14 + y * 0.245, 0), 0.92, 0.3, 1.06, ('Canvas', 'Hay')[(y + q) % 2 == 0 and y > 0], (rng.uniform(-3, 3), 0, 0))
    for q in range(2):
        for y in range((5, 3)[i]):
            if (y + q) % 2: continue
            p.texto('CAFÉ', (-0.46 + q * 0.92, 0.14 + y * 0.245, 0.545), 0.09, 'PineDark', em='d')


@cid('ic_beneficiadora', 3.06, 1.56, 3.20, 'máquina antiga de beneficiar café: moega, ventilador, bicas', frente=0.8, solido=[(-1.55, 0, -0.65, 1.55, 2.1, 0.65)], pegada=(-1.7, 0, -0.8, 1.7, 2.2, 0.8))
def icBeneficiadora(p, rng, i):
    verde = 'PaintGreen'
    for x in (-1.45, 0.0, 1.45):
        for z in (-0.6, 0.6): p.bloco(x - 0.08, 0, z - 0.08, x + 0.08, 2.05, z + 0.08, 'WoodDark', 0.015)
    for y in (0.35, 1.95):
        for z in (-0.6, 0.6): p.bloco(-1.52, y, z - 0.06, 1.52, y + 0.12, z + 0.06, 'WoodDark', 0.012)
    p.bloco(-1.42, 0.75, -0.52, -0.1, 1.95, 0.52, verde, 0.02)
    ripas(p, -1.36, -0.16, 0.82, 1.88, 0.525, 0.55, 5, 'MossGreen', 'y', 0.1, 'd')
    p.aneis([[(-0.2 + sx * w, y, sz * d) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for w, d, y in ((0.2, 0.2, 2.05), (0.75, 0.62, 2.85), (0.8, 0.66, 2.9), (0.72, 0.58, 2.9), (0.17, 0.17, 2.15))], 'PlankDark', (False, False))
    p.torno([(0.55, -0.5), (0.58, -0.46), (0.58, 0.46), (0.55, 0.5)], verde, 18, (0.78, 1.15, 0), 'z')
    p.torno([(0.24, 0.5), (0.26, 0.56), (0.2, 0.56)], 'MetalDark', 14, (0.78, 1.15, 0), 'z', tampas=(False, True))
    for q in range(6): p.caixa((0.78 + math.cos(q * 1.047) * 0.11, 1.15 + math.sin(q * 1.047) * 0.11, 0.566), (0.16, 0.04, 0.012), 'BrassDark', rot=(0, 0, math.degrees(q * 1.047)), em='d')
    for x, r, z in ((-1.1, 0.34, 0.66), (0.78, 0.2, 0.68), (0.0, 0.26, 0.66)): p.torno([(r, 0), (r - 0.02, 0.03), (r, 0.07)], 'HullRed', 16, (x, 1.35 if x else 1.6, z), 'z')
    p.barra((-1.1, 1.69, 0.695), (0.0, 1.86, 0.695), 0.012, 0.07, 'Leather')
    p.barra((-1.1, 1.01, 0.695), (0.0, 1.34, 0.695), 0.012, 0.07, 'Leather')
    p.barra((-0.9, 0.85, 0.5), (-0.9, 0.5, 0.76), 0.4, 0.05, 'SteelGrayLight')
    p.barra((0.78, 0.62, 0.3), (0.78, 0.42, 0.76), 0.36, 0.05, 'SteelGrayLight')
    p.texto('BENEFICIADORA AURORA', (-0.76, 1.35, 0.556), 0.1, 'Brass', em='d', largura=1.1)
    p.torno([(0.14, 1.9), (0.14, 3.0), (0.2, 3.02), (0.2, 3.06), (0.02, 3.2)], 'MetalPlate', 12, (1.2, 0, -0.35))


@cid('ic_balanca_saca', 0.81, 0.91, 1.39, 'balança de plataforma com pesos', frente=0.5)
def icBalancaSaca(p, rng, i):
    p.bloco(-0.38, 0, -0.3, 0.38, 0.16, 0.48, 'HullRed', 0.02, topo='MetalPlateDark')
    p.bloco(-0.07, 0.16, -0.42, 0.07, 1.1, -0.3, 'HullRed', 0.015)
    p.bloco(-0.36, 1.1, -0.4, 0.36, 1.16, -0.32, 'Brass')
    p.torno([(0.05, 0), (0.05, 0.05)], 'BrassDark', 10, (0.14, 1.13, -0.33), 'z')
    p.cano([(-0.36, 1.12, -0.36), (-0.36, 0.86, -0.36)], 0.01, 'MetalDark', 5)
    for q in range(3): p.torno([(0.07 - q * 0.012, 0.84 - q * 0.045), (0.07 - q * 0.012, 0.88 - q * 0.045)], 'MetalDark', 10, (-0.36, 0, -0.36))
    p.torno([(0.13, 0), (0.13, 0.04)], 'MetalDark', 14, (0, 1.26, -0.38), 'z')
    p.disco((0, 1.26, -0.335), 0.11, claro, 14)


@cid('ic_serra_fita', 3.40, 2.56, 5.17, 'serra de fita de tora com volantes de 1,5 m; tora passa em z pelo lado +x', solido=[(-1.6, 0, -0.7, 0.35, 5.0, 0.7), (0.35, 2.7, -0.4, 1.4, 5.0, 0.4)], pegada=(-1.7, 0, -1.4, 1.7, 5.0, 1.4), fora=True, frente=0.0)
def icSerraFita(p, rng, i):
    cor, escura = 'PaintGreen', 'MossGreen'
    p.bloco(-1.7, 0, -1.2, 0.2, 0.22, 1.2, 'ConcreteDark', 0.03)
    p.prisma([(-1.55, 0.2), (-0.35, 0.2), (-0.45, 1.0), (-0.6, 2.4), (-0.4, 3.7), (0.3, 4.3), (0.3, 4.6), (-0.7, 4.75), (-1.3, 4.2), (-1.5, 2.4)], 'z', -0.32, 0.32, cor, encolhe=0.04)
    p.prisma([(-1.35, 0.6), (-0.62, 0.6), (-0.8, 2.2), (-0.72, 3.5), (-1.12, 3.7), (-1.28, 2.4)], 'z', 0.32, 0.36, escura, em='d')
    p.prisma([(-1.35, 0.6), (-0.62, 0.6), (-0.8, 2.2), (-0.72, 3.5), (-1.12, 3.7), (-1.28, 2.4)], 'z', -0.36, -0.32, escura, em='d')
    for y in (1.0, 4.25):
        c = (0.35, y, 0)
        p.torno([(0.75, -0.12), (0.78, -0.1), (0.78, 0.1), (0.75, 0.12), (0.62, 0.12), (0.62, -0.12), (0.75, -0.12)], 'MetalPlate', 22, c, 'z', tampas=(False, False))
        p.torno([(0.13, -0.2), (0.16, -0.16), (0.16, 0.16), (0.13, 0.2)], 'MetalDark', 12, c, 'z')
        for q in range(6):
            a = q * math.tau / 6 + 0.3
            p.barra((0.35 + math.cos(a) * 0.12, y + math.sin(a) * 0.12, 0), (0.35 + math.cos(a) * 0.66, y + math.sin(a) * 0.66, 0), 0.06, 0.1, 'MetalPlate')
    for x, largo in ((1.125, 0.03), (-0.425, 0.03)):
        if x < 0: continue
        p.bloco(x - 0.008, 1.0, -0.09, x + 0.008, 4.25, 0.09, 'SteelGrayLight')
        for q in range(16): p.k.face([(x, 1.1 + q * 0.195, 0.09), (x, 1.2 + q * 0.195, 0.15), (x, 1.28 + q * 0.195, 0.09)], 'EyeWhite', both=True)
    capa = [(0.35 + math.cos(math.radians(a)) * r, 4.25 + math.sin(math.radians(a)) * r) for r, faixa in ((0.92, range(-10, 191, 20)), (0.83, range(190, -11, -20))) for a in faixa]
    p.prisma(capa, 'z', -0.2, 0.2, 'MechaYellow')
    p.bloco(0.98, 2.9, -0.16, 1.3, 3.1, 0.2, 'HullRed', 0.02)
    p.bloco(0.1, 0.22, -0.3, 0.6, 0.3, 0.3, 'MetalDark')
    p.torno([(0.3, -0.45), (0.33, -0.4), (0.33, 0.3), (0.3, 0.35)], 'MetalPlateDark', 14, (-1.2, 0.62, -0.95), 'x')
    p.barra((-0.95, 0.92, -0.95), (0.3, 1.6, -0.24), 0.02, 0.16, 'Leather')
    p.bloco(-1.62, 1.25, 0.34, -1.2, 1.85, 0.5, 'SteelGrayDark', 0.02)
    for q in range(2): p.torno([(0.05, 0), (0.05, 0.04)], ('Red', 'LightBladeGreen')[q], 10, (-1.52 + q * 0.2, 1.65, 0.5), 'z', em='g' if q else 'k')
    p.texto('PERIGO', (-0.62, 4.42, 0.326), 0.16, 'MechaYellow', em='d')


@cid('ic_trilho_serra', 1.28, 3.00, 0.24, 'trilho do carrinho de tora, 3 m em z', fora=True, solido=[(-0.65, 0, -1.5, 0.65, 0.12, 1.5)])
def icTrilhoSerra(p, rng, i):
    for q in range(4): p.bloco(-0.64, 0, -1.3 + q * 0.8, 0.64, 0.12, -1.1 + q * 0.8, 'WoodDark')
    for x in (-0.45, 0.45):
        p.bloco(x - 0.055, 0.12, -1.5, x + 0.055, 0.145, 1.5, ferroVelho)
        p.bloco(x - 0.018, 0.145, -1.5, x + 0.018, 0.2, 1.5, 'MetalDark')
        p.bloco(x - 0.035, 0.2, -1.5, x + 0.035, 0.24, 1.5, 'SteelGrayLight')


@cid('ic_carrinho_tora', 1.42, 4.51, 1.38, 'carrinho da serra com tora presa; anda em z no trilho', fora=True)
def icCarrinhoTora(p, rng, i):
    for x in (-0.55, 0.55): p.bloco(x - 0.07, 0.3, -2.1, x + 0.07, 0.46, 2.1, 'HullRed', 0.015)
    for z in (-1.7, -0.6, 0.6, 1.7):
        p.bloco(-0.7, 0.46, z - 0.08, 0.7, 0.56, z + 0.08, 'MetalPlateDark')
        p.bloco(-0.72, 0.56, z - 0.07, -0.6, 1.35, z + 0.07, 'HullRed')
        p.barra((-0.66, 1.3, z), (-0.3, 1.36, z), 0.06, 0.05, 'MetalDark')
    for z in (-1.6, 1.6):
        for x in (-0.45, 0.45): p.torno([(0.16, -0.05), (0.18, -0.04), (0.18, 0.05)], 'MetalDark', 12, (x, 0.18, z), 'x')
    tora(p, (0.0, 0.98, -2.25), (0.0, 0.98, 2.25), 0.42, 'BarkDark', 'LogEnd', 12)
    p.bloco(0.36, 0.7, -2.24, 0.43, 1.25, 2.24, 'LogLight')


def pilhaToras(p, rng, filas, n, comp, r, casca):
    for q in range(filas):
        for k in range(n - q):
            rr = r * rng.uniform(0.9, 1.0)
            x, y = (k - (n - q - 1) / 2) * r * 2.02, r + q * r * 1.75
            tora(p, (x, y, -comp / 2 + rng.uniform(-0.12, 0.12)), (x, y, comp / 2 + rng.uniform(-0.12, 0.12)), rr, casca[(q + k) % len(casca)], ('LogEnd', 'LogLight')[(q * 3 + k) % 2], 9)


@cid('ic_pilha_toras', 3.35, 5.24, 2.09, 'pilha de toras de 5 m com escoras; comprida em z', fora=True, variantes=3)
def icPilhaToras(p, rng, i):
    pilhaToras(p, rng, 3, 4, 5.0, 0.38, (('BarkDark', 'BarkLight'), ('BarkLight', 'TreantBark'), ('BarkGray', 'BarkDark'))[i])
    for s in (-1, 1):
        for z in (-1.7, 1.7): p.cano([(s * 1.6, 0, z), (s * 1.62, 1.35, z)], 0.055, 'WoodDark', 6)


@cid('ic_toras_baixas', 2.14, 4.53, 1.33, 'pilha baixa de toras; dá para subir em cima', fora=True, variantes=2)
def icTorasBaixas(p, rng, i): pilhaToras(p, rng, 2, 3, 4.3, 0.36, (('BarkDark', 'BarkLight'), ('TreantBark', 'BarkLight'))[i])


@cid('ic_tabuas_pilha', 1.43, 3.40, 1.14, 'pilha de tábuas serradas com calços', fora=True, variantes=3, tampos=[])
def icTabuasPilha(p, rng, i):
    y, n = 0.0, (6, 4, 5)[i]
    for q in range(n):
        for z in (-1.2, 0, 1.2): p.bloco(-0.7, y, z - 0.05, 0.7, y + 0.07, z + 0.05, 'WoodDark')
        y += 0.07
        for k in range(5):
            d = rng.uniform(-0.1, 0.1)
            p.bloco(-0.72 + k * 0.29, y, -1.6 + d, -0.72 + k * 0.29 + 0.27, y + 0.12, 1.6 + d, ('PlankLight', 'LogLight', 'WoodLight')[(q + k + i) % 3])
        y += 0.12


@cid('ic_esteira', 1.08, 3.00, 1.06, 'módulo de correia transportadora de 3 m em z', fora=True, variantes=2)
def icEsteira(p, rng, i):
    for x in (-0.5, 0.5):
        p.bloco(x - 0.04, 0.78, -1.5, x + 0.04, 0.98, 1.5, 'MechaYellow')
        for z in (-1.1, 1.1): p.bloco(x - 0.04, 0, z - 0.05, x + 0.04, 0.8, z + 0.05, 'SteelGrayDark')
        p.barra((x, 0.1, -1.05), (x, 0.75, 1.05), 0.035, 0.035, 'SteelGrayDark', em='d')
    for q in range(8): p.torno([(0.06, -0.46), (0.06, 0.46)], 'SteelGrayLight', 8, (0, 0.82, -1.35 + q * 0.386), 'x', em='d')
    p.bloco(-0.45, 0.885, -1.5, 0.45, 0.91, 1.5, 'Rubber')
    if i:
        p.bloco(-0.3, 0.91, -1.1, 0.0, 0.97, 1.2, 'PlankLight')
        p.bloco(0.06, 0.91, -0.8, 0.32, 0.97, 1.35, 'LogLight')
    else: monteDe(p, 0.7, 2.2, 0.14, 'Hay', ('PlankLight', 'LogLight'), rng, 9, 10, 0.91)


@cid('ic_serra_circular', 1.70, 1.40, 1.22, 'serra circular de bancada', frente=0.7)
def icSerraCircular(p, rng, i):
    p.bloco(-0.85, 0.82, -0.7, 0.85, 0.88, 0.7, 'SteelGrayLight', 0.01)
    p.bloco(-0.6, 0.1, -0.45, 0.6, 0.82, 0.45, 'PaintGreen', 0.02)
    for x in (-0.7, 0.7):
        for z in (-0.55, 0.55): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 0.82, z + 0.05, 'MetalDark')
    p.torno([(0.32, -0.006), (0.32, 0.006)], 'EyeWhite', 24, (0, 0.88, 0), 'x', liso=False)
    p.prisma([(-0.32, 1.02), (0.3, 1.02), (0.3, 1.14), (0.05, 1.22), (-0.32, 1.14)], 'x', 0.02, 0.06, 'MechaYellow')
    p.bloco(0.4, 0.88, -0.68, 0.46, 0.98, 0.68, 'MetalDark')
    p.bloco(-0.7, 0.88, -0.2, -0.35, 0.93, 0.66, 'PlankLight')
    p.torno([(0.05, 0), (0.05, 0.04)], 'Red', 8, (-0.4, 0.62, 0.45), 'z')


@cid('ic_serragem', 2.16, 1.84, 0.60, 'monte de serragem', fora=True, variantes=2, solido=[(-0.6, 0, -0.5, 0.6, 0.35, 0.5)], pegada=(-1.1, 0, -0.9, 1.1, 0.55, 0.9), centra='xyz')
def icSerragem(p, rng, i): monteDe(p, 2.2, 1.8, (0.6, 0.45)[i], ('Hay', 'PlankLight')[i], ('LogLight', 'PlankLight', 'WoodLight'), rng, 11, 24)


@cid('ic_guincho', 2.21, 8.26, 4.98, 'guincho de toras: mastro com lança para +z e tora pendurada', fora=True, solido=[(-0.9, 0, -1.4, 0.9, 0.5, 0.9), (-0.25, 0.5, -0.25, 0.25, 4.6, 0.25), (-0.5, 0.5, -1.3, 0.5, 1.4, -0.5)], pegada=(-1.0, 0, -1.5, 1.0, 4.6, 1.0), frente=0.0)
def icGuincho(p, rng, i):
    p.bloco(-0.95, 0, -1.45, 0.95, 0.5, 0.95, 'ConcreteDark', 0.03)
    p.cano([(0, 0.5, 0), (0, 4.7, 0)], [0.2, 0.15], 'MechaYellow', 10)
    for s in (-1, 1): p.cano([(s * 0.8, 0.5, 0.6), (0, 2.6, 0)], 0.06, 'MechaYellow', 7)
    p.cano([(0, 3.2, 0.1), (0, 4.9, 3.9)], [0.14, 0.09], 'MechaYellow', 8)
    p.cano([(0, 4.7, 0), (0, 4.95, 3.85)], 0.02, 'MetalDark', 5)
    p.torno([(0.36, -0.36), (0.38, -0.32), (0.2, -0.3), (0.2, 0.3), (0.38, 0.32), (0.36, 0.36)], 'HullRed', 14, (0, 0.98, -0.85), 'x')
    p.torno([(0.27, -0.29), (0.27, 0.29)], 'MetalPlate', 14, (0, 0.98, -0.85), 'x', em='d', liso=False)
    p.cano([(0, 1.2, -0.7), (0, 4.6, -0.1)], 0.018, 'MetalDark', 5)
    p.cano([(0, 4.85, 3.88), (0, 3.4, 3.88)], 0.018, 'MetalDark', 5)
    p.torno([(0.05, 3.15), (0.12, 3.25), (0.12, 3.4), (0.05, 3.48)], 'HullRed', 10, (0, 0, 3.88))
    p.cano([(0, 3.2, 3.88), (-0.75, 2.7, 3.88)], 0.02, 'MetalDark', 5)
    p.cano([(0, 3.2, 3.88), (0.75, 2.7, 3.88)], 0.02, 'MetalDark', 5)
    tora(p, (-1.1, 2.5, 3.88), (1.1, 2.5, 3.88), 0.26, 'BarkDark', 'LogEnd', 10)


@cid('ic_caminhao_toras', 2.70, 8.40, 3.31, 'caminhão carregado de toras; cabine para +z', fora=True, solido=[(-1.2, 0, 1.9, 1.2, 2.5, 4.1), (-1.25, 0, -4.1, 1.25, 3.0, 1.75)], frente=0.0, centra='')
def icCaminhaoToras(p, rng, i):
    azul = 'ClothBlue'
    for s in (-1, 1):
        p.bloco(s * 0.42 - 0.07, 0.7, -4.1, s * 0.42 + 0.07, 0.92, 3.6, 'ClothBlack')
        for z in (-3.1, -2.0, 2.9):
            p.torno([(0.4, 0), (0.5, 0.05), (0.5, 0.29), (0.4, 0.34)], 'Rubber', 14, (-1.18 if s < 0 else 0.84, 0.5, z), 'x')
            p.torno([(0.22, 0), (0.26, 0.03)] if s > 0 else [(0.26, 0), (0.22, 0.03)], 'EyeWhite', 10, (1.17 if s > 0 else -1.2, 0.5, z), 'x', em='d')
    p.prisma([(1.95, 0.75), (4.05, 0.75), (4.1, 1.45), (3.35, 1.62), (3.05, 2.5), (1.95, 2.55)], 'x', -1.15, 1.15, azul, encolhe=0.05)
    p.prisma([(1.97, 1.0), (4.07, 1.0), (4.09, 1.14), (1.97, 1.14)], 'x', -1.165, 1.165, 'PlasterCream', em='d')
    p.prisma([(3.36, 1.68), (3.42, 1.68), (3.13, 2.42), (3.07, 2.42)], 'x', -1.0, 1.0, 'VisorGlass')
    for s in (-1, 1):
        p.prisma([(2.2, 1.6), (3.2, 1.6), (2.98, 2.36), (2.2, 2.36)], 'x', s * 1.155 - 0.01, s * 1.155 + 0.01, 'VisorGlass')
        p.torno([(0.14, 0), (0.15, 0.04), (0.12, 0.07)], 'EyeWhite', 12, (s * 0.8, 1.2, 4.05), 'z')
        p.cano([(s * 1.15, 1.8, 3.2), (s * 1.32, 1.85, 3.3)], 0.015, 'MetalDark', 5)
        p.bloco(s * 1.32 - 0.03, 1.65, 3.26, s * 1.32 + 0.03, 2.0, 3.36, 'ClothBlack')
    ripas(p, -0.6, 0.6, 0.86, 1.35, 4.07, 4.12, 5, 'SteelGrayLight', 'y', 0.4)
    p.bloco(-1.2, 0.55, 4.0, 1.2, 0.78, 4.2, 'SteelGrayLight', 0.02)
    p.bloco(-1.2, 0.92, -4.1, 1.2, 1.04, 1.75, 'PlankDark')
    for z in (-3.6, -1.2, 1.2):
        for s in (-1, 1): p.bloco(s * 1.2 - 0.05, 1.04, z - 0.06, s * 1.2 + 0.05, 2.6, z + 0.06, 'HullRed')
    for q, n in enumerate((3, 3, 2, 1)):
        for k in range(n): tora(p, ((k - (n - 1) / 2) * 0.76, 1.42 + q * 0.5, -4.0 + rng.uniform(-0.15, 0.15)), ((k - (n - 1) / 2) * 0.76, 1.42 + q * 0.5, 1.6 + rng.uniform(-0.15, 0.1)), 0.36 if q < 2 else 0.3, ('BarkDark', 'BarkLight')[(q + k) % 2], 'LogEnd', 9)
    for z in (-2.6, 0.2): p.cano([(-1.17, 1.1, z), (-1.0, 2.3, z), (-0.35, 3.28, z), (0.35, 3.28, z), (1.0, 2.3, z), (1.17, 1.1, z)], 0.025, 'MechaYellow', 5, em='d')


@cid('ic_vagoneta', 1.44, 3.30, 1.93, 'vagoneta da estufa com tábuas entrelaçadas', fora=True)
def icVagoneta(p, rng, i):
    for x in (-0.5, 0.5): p.bloco(x - 0.05, 0.22, -1.6, x + 0.05, 0.34, 1.6, ferroVelho)
    for z in (-1.3, 1.3):
        for x in (-0.45, 0.45): p.torno([(0.14, -0.04), (0.16, -0.03), (0.16, 0.04)], 'MetalDark', 12, (x, 0.16, z), 'x')
    y = 0.34
    for q in range(8):
        for z in (-1.3, 0, 1.3): p.bloco(-0.72, y, z - 0.04, 0.72, y + 0.07, z + 0.04, 'WoodDark')
        for k in range(4): p.bloco(-0.72 + k * 0.38, y + 0.07, -1.65, -0.72 + k * 0.38 + 0.3, y + 0.19, 1.65, ('PlankLight', 'LogLight', 'WoodLight')[(q + k) % 3])
        y += 0.2


@cid('ic_alidade', 1.27, 1.28, 1.24, 'mesa de localizar incêndio: mapa redondo da ilha com mira giratória', tampos=[], frente=0.5)
def icAlidade(p, rng, i):
    p.bloco(-0.35, 0, -0.35, 0.35, 0.86, 0.35, 'PlankDark', 0.02)
    for s in (-1, 1): p.bloco(-0.28, 0.12, s * 0.355 - 0.01, 0.28, 0.74, s * 0.355 + 0.01, 'WoodLight', em='d')
    p.torno([(0.62, 0.86), (0.64, 0.88), (0.64, 0.93), (0.61, 0.95)], 'WoodDark', 28)
    p.torno([(0.58, 0.95), (0.578, 0.956)], 'AquaShallow', 28, tampas=(False, True))
    ilha = [(math.cos(math.tau * q / 18) * 0.36 * (1 + 0.2 * math.sin(q * 1.9) + 0.1 * math.cos(q * 3.1)), math.sin(math.tau * q / 18) * 0.34 * (1 + 0.16 * math.cos(q * 2.3))) for q in range(18)]
    p.prisma(ilha, 'y', 0.954, 0.962, 'MeadowGrass')
    for x, z, r in ((-0.08, 0.05, 0.12), (0.12, -0.08, 0.08)): p.torno([(r, 0.962), (r * 0.5, 0.975), (0.01, 0.985)], 'GrassDark', 9, (x, 0, z), liso=False)
    p.torno([(0.6, 0.957), (0.6, 0.985), (0.57, 0.985), (0.57, 0.957)], 'Brass', 28, tampas=(False, False))
    p.barra((-0.58, 1.0, -0.12), (0.58, 1.0, 0.12), 0.05, 0.02, 'Brass')
    for s in (-1, 1): p.bloco(s * 0.56 - 0.015, 0.99, s * 0.115 - 0.03, s * 0.56 + 0.015, 1.24, s * 0.115 + 0.03, 'BrassDark')


@cid('ic_luneta', 0.84, 1.57, 1.67, 'luneta de latão em tripé; aponta para +z', frente=0.0, solido=[(-0.3, 0, -0.3, 0.3, 1.5, 0.3)], pegada=(-0.45, 0, -0.6, 0.45, 1.7, 0.6))
def icLuneta(p, rng, i):
    for a in (90, 210, 330): p.barra((0, 1.25, 0), (math.cos(math.radians(a)) * 0.45, 0, math.sin(math.radians(a)) * 0.45), 0.045, 0.045, 'WoodDark')
    p.torno([(0.09, 1.2), (0.1, 1.28), (0.06, 1.36)], 'BrassDark', 12)
    with p.frame(0, 1.46, 0, 0, -8, 0):
        p.torno([(0.04, -0.62), (0.05, -0.6), (0.05, -0.5), (0.055, -0.48), (0.055, -0.1), (0.075, -0.08), (0.075, 0.55), (0.1, 0.57), (0.1, 0.76), (0.09, 0.78)], 'Brass', 14, (0, 0, 0), 'z')
        for z in (-0.48, -0.08, 0.3): p.torno([(0.082, z), (0.082, z + 0.03)], 'BrassDark', 14, (0, 0, 0), 'z', em='d')


@cid('ic_radio_base', 1.10, 0.60, 1.12, 'mesa com rádio de guarda-florestal aceso', frente=0.6, luz=(0.1, 1.05, 0.4), brilho=('TorchGlow', 3.0, 0.6), tampos=[(0.76, 0.2, 0.52, -0.2, 0.25)])
def icRadioBase(p, rng, i):
    p.bloco(-0.55, 0.72, -0.3, 0.55, 0.76, 0.3, 'PlankLight', 0.012)
    for x in (-0.48, 0.48): p.bloco(x - 0.04, 0, -0.26, x + 0.04, 0.72, 0.26, 'WoodDark')
    p.bloco(-0.48, 0.76, -0.24, 0.12, 1.12, 0.1, 'SteelGrayDark', 0.02)
    p.bloco(-0.42, 0.95, 0.1, -0.12, 1.06, 0.106, 'HotSpark', em='g')
    for q in range(4): botao(p, -0.38 + q * 0.13, 0.86, 0.1, 0.028)
    p.torno([(0.07, 0), (0.07, 0.015)], 'ClothBlack', 12, (0.0, 1.0, 0.1), 'z')
    p.torno([(0.05, 0.76), (0.05, 0.78), (0.012, 0.79), (0.012, 0.96)], 'MetalDark', 10, (-0.1, 0, 0.2))
    p.bola((-0.1, 1.0, 0.2), (0.035, 0.05, 0.035), 'SteelGrayLight')


@cid('ic_biruta', 3.52, 0.55, 5.02, 'biruta de vento em mastro', fora=True, solido=[(-0.08, 0, -0.08, 0.08, 5.0, 0.08)], pegada=(-0.3, 0, -0.3, 0.3, 5.0, 0.3), frente=0.0)
def icBiruta(p, rng, i):
    p.cano([(0, 0, 0), (0, 5.0, 0)], [0.06, 0.035], 'SteelGrayLight', 8)
    p.bloco(-0.25, 0, -0.25, 0.25, 0.15, 0.25, 'Concrete')
    p.torno([(0.28, 0), (0.28, 0.03)], 'MetalDark', 12, (0.05, 4.75, 0), 'x', tampas=(False, False))
    for q in range(5):
        r0, r1 = 0.27 - q * 0.032, 0.27 - (q + 1) * 0.032
        p.torno([(r0, 0.06 + q * 0.34), (r1, 0.06 + (q + 1) * 0.34)], ('AirlinerOrange', 'EyeWhite')[q % 2], 10, (0, 4.75 - q * 0.05, 0), 'x', tampas=(False, q == 4))


@cid('ic_caixa_agua_alta', 2.49, 2.50, 6.58, 'caixa-d’água de fazenda em torre de madeira', fora=True, solido=[(-1.1, 0, -1.1, -0.85, 4.3, -0.85), (0.85, 0, -1.1, 1.1, 4.3, -0.85), (-1.1, 0, 0.85, -0.85, 4.3, 1.1), (0.85, 0, 0.85, 1.1, 4.3, 1.1), (-1.2, 4.2, -1.2, 1.2, 6.4, 1.2)], frente=0.0)
def icCaixaAguaAlta(p, rng, i):
    for sx in (-1, 1):
        for sz in (-1, 1): p.barra((sx * 1.1, 0, sz * 1.1), (sx * 0.85, 4.3, sz * 0.85), 0.2, 0.2, 'WoodDark')
    for y in (1.4, 2.9):
        w = 1.1 - y * 0.058
        for s in (-1, 1):
            p.barra((-w, y, s * w), (w, y, s * w), 0.1, 0.14, 'WoodDark')
            p.barra((s * w, y, -w), (s * w, y, w), 0.1, 0.14, 'WoodDark')
            p.barra((-w, y - 1.3, s * w), (w, y, s * w), 0.06, 0.09, 'PlankDark', em='d')
            p.barra((s * w, y - 1.3, w), (s * w, y, -w), 0.06, 0.09, 'PlankDark', em='d')
    ripas(p, -1.25, 1.25, 4.25, 4.35, -1.25, 1.25, 7, ('PlankDark', 'WoodDark'), 'x', 0.05)
    p.torno([(1.12, 4.35), (1.15, 4.4), (1.12, 6.0), (1.16, 6.02), (1.16, 6.08)], 'PlankLight', 18, liso=False)
    for y in (4.6, 5.2, 5.8): p.torno([(1.16, y), (1.16, y + 0.06)], 'MetalDark', 18, liso=False)
    p.torno([(1.25, 6.08), (0.06, 6.58)], 'MetalPlate', 18, liso=False)
    p.cano([(0.5, 4.3, 0.5), (0.5, 0, 0.5)], 0.05, 'MetalPlateDark', 7)


@cid('ic_barril_tonel', 1.66, 2.40, 1.86, 'tonel grande de cachaça deitado; torneira em +z', frente=0.6, variantes=2)
def icTonel(p, rng, i):
    p.torno([(0.7, -1.1), (0.8, -0.6), (0.84, 0), (0.8, 0.6), (0.7, 1.1)], 'PlankDark', 18, (0, 1.02, 0), 'z', liso=False)
    p.torno([(0.71, 1.09), (0.71, 1.14), (0.64, 1.14), (0.64, 1.1)], 'WoodDark', 18, (0, 1.02, 0), 'z', liso=False, tampas=(False, True))
    for z in (-0.95, -0.45, 0.45, 0.95): p.torno([(0.78 if abs(z) > 0.5 else 0.835, z - 0.05), (0.78 if abs(z) > 0.5 else 0.835, z + 0.05)], 'MetalDark', 18, (0, 1.02, 0), 'z', liso=False)
    for z in (-0.7, 0.7): p.prisma([(-0.76, 0), (0.76, 0), (0.76, 0.6), (0.4, 0.3), (-0.4, 0.3), (-0.76, 0.6)], 'z', z - 0.1, z + 0.1, 'WoodDark')
    p.cano([(0, 0.55, 1.1), (0, 0.55, 1.26), (0, 0.46, 1.27)], 0.025, 'Brass', 7)
    p.texto(('ENGENHO 1938', 'RESERVA')[i], (0, 1.15, 1.105), 0.16, 'PlasterCream', em='d', largura=1.0)


@cid('ic_ferramentas_roca', 1.70, 0.20, 1.57, 'enxadas, foice, ancinho e facão na parede; base a 0,4 m', onde='parede', solido=None)
def icFerramentasRoca(p, rng, i):
    p.bloco(-0.85, 1.2, 0, 0.85, 1.32, 0.04, 'WoodDark')
    for q in range(5):
        x = -0.68 + q * 0.34
        p.cano([(x, 0.02, 0.08), (x, 1.5, 0.08)], 0.018, 'WoodLight', 6)
        p.bloco(x - 0.03, 1.2, 0.04, x + 0.03, 1.24, 0.12, 'MetalDark')
        if q in (0, 3): p.prisma([(x - 0.12, 0.02), (x + 0.12, 0.02), (x + 0.09, 0.2), (x - 0.09, 0.2)], 'z', 0.1, 0.12, 'MetalPlate')
        if q == 1: p.cano([(x, 1.45, 0.09), (x + 0.2, 1.56, 0.09), (x + 0.3, 1.4, 0.09)], [0.02, 0.022, 0.006], 'MetalLight', 5)
        if q == 2:
            p.bloco(x - 0.18, 0.04, 0.07, x + 0.18, 0.08, 0.11, 'MetalPlate')
            for t in range(6): p.bloco(x - 0.17 + t * 0.063, 0.04, 0.11, x - 0.155 + t * 0.063, 0.06, 0.2, 'MetalPlate', em='d')
        if q == 4: p.prisma([(x - 0.03, 0.05), (x + 0.03, 0.02), (x + 0.045, 0.5), (x - 0.03, 0.5)], 'z', 0.1, 0.11, 'MetalLight')


@cid('ic_horta', 2.40, 1.20, 0.50, 'canteiro de horta com couve, tomate e alface', fora=True, variantes=2)
def icHorta(p, rng, i):
    fm.livre(p)
    for s in (-1, 1):
        for q in range(2):
            p.bloco(-1.2, 0.004 + q * 0.092, s * 0.578 - 0.022, 1.2, 0.09 + q * 0.092, s * 0.578 + 0.022, ('PlankDark', 'WoodLight')[q], 0.008)
            p.bloco(s * 1.178 - 0.022, 0.004 + q * 0.092, -0.556, s * 1.178 + 0.022, 0.09 + q * 0.092, 0.556, ('WoodLight', 'PlankDark')[q], 0.008)
        for x in (-1.13, 0, 1.13): p.bloco(x - 0.03, 0, s * 0.545 - 0.018, x + 0.03, 0.21, s * 0.545 + 0.018, 'WoodDark', 0.006)
    n = 13
    fm.manta(p, [[(-1.158 + 2.316 * k / n, 0.115 + 0.05 * abs(math.cos(j * math.pi / 4)) * (0 < j < 8) + 0.01 * ruido(k * 1.3, j) * (0 < j < 8), -0.558 + 1.116 * j / 8) for k in range(n + 1)] for j in range(9)], lambda a, k: 'Soil' if (a * 3 + k) % 7 else 'RootDark')
    ordem = (('alface', 'tomate', 'cenoura'), ('couve', 'pimentao', 'alface'))[i]
    for fila, qual in enumerate(ordem):
        z = -0.278 * 1.0 * (1 - fila) * 1.0
        m = {'alface': 8, 'tomate': 6, 'cenoura': 9, 'couve': 6, 'pimentao': 6}[qual]
        for q in range(m):
            x, y = -1.0 + 2.0 * q / (m - 1), 0.15
            if qual == 'alface': fm.repolho(p, x, y, z, rng.uniform(0.105, 0.125), (('MeadowGrass', 'LeafLight', 'CropGreen'), ('Velvet', 'LeafLight', 'BossReserved04'))[(q // 2) % 2], 11, 0.85, 'k', q)
            elif qual == 'couve':
                p.cano([(x, y - 0.02, z), (x, y + 0.08, z)], [0.018, 0.014], 'MeadowGrass', 6)
                for k in range(8): fm.folhaViva(p, (x, y + 0.02 + 0.008 * k, z), k * 137.5, 0.2 - 0.012 * k, 0.15, ('JungleGrass', 'LeafMid', 'Cactus')[k % 3], sobe=1.1 + 0.16 * k, cai=0.85, n=4, gordo=1.25, cabo=0.1, vinco=0.3)
            elif qual == 'cenoura':
                p.torno([(0.02, y - 0.01), (0.026, y + 0.012), (0.014, y + 0.024)], 'BruteLight', 8, (x, 0, z))
                for k in range(6): fm.fronde(p, (x, y + 0.02, z), k * 60 + 20 * q, 0.13, 0.045, ('LeafLight', 'CropGreen')[k % 2], 1.7, 0.9, 4)
            else:
                p.cano([(x + 0.03, 0.11, z), (x + 0.03, 0.492, z)], 0.009, 'LogLight', 6)
                p.cano([(x, y - 0.02, z), (x + 0.012, y + 0.14, z + 0.006), (x + 0.02, y + 0.29, z)], [0.01, 0.008, 0.005], 'CropGreen', 5)
                for k in range(3): p.torno([(0.013, 0.2 + k * 0.09), (0.016, 0.205 + k * 0.09), (0.013, 0.21 + k * 0.09)], 'Rope', 7, (x + 0.024, 0, z), tampas=(False, False), em='d')
                for k in range(8): fm.folhaViva(p, (x + 0.012, y + 0.05 + 0.03 * k, z), k * 137.5, 0.13 - 0.006 * k, 0.07, ('LeafMid', 'JungleGrass', 'LeafDark')[k % 3], sobe=0.7, cai=1.0, n=3)
                for k in range(4):
                    d, _ = fm.rumo(k * 100 + 40 * q)
                    c = Vector((x + 0.012, y + 0.07 + 0.045 * k, z)) + d * 0.055
                    p.cano([Vector((x + 0.012, y + 0.12 + 0.045 * k, z)), c + Vector((0, 0.03, 0))], 0.004, 'CropGreen', 4)
                    if qual == 'tomate': fm.fruta(p, *c, 'tomate', 0.029, cor=('MushroomRed', 'Red', 'BruteLight', 'LeafLight')[(k + q) % 4])
                    else: p.torno([(0.008, -0.038), (0.021, -0.028), (0.025, 0.008), (0.016, 0.022), (0.006, 0.018)], ('BlossomYellow', 'Red', 'LeafMid')[(k + q) % 3], 7, tuple(c))


grupos['arvores'] = ['ic_coqueiro', 'ic_bananeira', 'ic_arvore', 'ic_caixa_agua_alta', 'ic_biruta']
grupos['engenho'] = ['ic_moenda', 'ic_tacho', 'ic_alambique', 'ic_cana_feixe', 'ic_lenha', 'ic_formas', 'ic_barril_tonel', 'ic_carro_boi']
grupos['casa'] = ['ic_carteira', 'ic_lousa', 'ic_rede', 'ic_oratorio', 'ic_ferramentas_roca', 'ic_arreios', 'ic_peneiras', 'ic_horta']
grupos['leite'] = ['ic_ordenha', 'ic_latao', 'ic_tanque_leite', 'ic_prensa_queijo', 'ic_estante_queijo', 'ic_cocho', 'ic_fardo', 'ic_rolo_feno']
grupos['cafe'] = ['ic_cafe_monte', 'ic_rodo', 'ic_sacas_cafe', 'ic_beneficiadora', 'ic_balanca_saca']
grupos['serra'] = ['ic_serra_fita', 'ic_trilho_serra', 'ic_carrinho_tora', 'ic_pilha_toras', 'ic_toras_baixas', 'ic_guincho', 'ic_caminhao_toras']
grupos['serra_b'] = ['ic_tabuas_pilha', 'ic_esteira', 'ic_serra_circular', 'ic_serragem', 'ic_vagoneta', 'ic_laminas']
grupos['torre'] = ['ic_alidade', 'ic_luneta', 'ic_radio_base']


if __name__ == '__main__': trabalha(__file__, grupos)
