from OFICINA_acervo_cidade_kit import *
import OFICINA_acervo_forma as fm
from OFICINA_acervo_mecanica import balde, barrote, bica, cabine, cana, chanfro, cordel, coroa_de_corte, correia, corrente, curvado, eixo_de, engrenagem, faixaPlana, flor, lenho, mancal, manopla, monte, motor_eletrico, palha, parafuso, pilhaToras, pneu, polia, ponto_eixo, rede_de_balanco, saca, texto_curvo, tijolinhos, torneado, tremonha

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


@cid('ic_laminas', 2.22, 0.13, 0.89, 'lâminas de serra de fita e discos pendurados; base a 0,9 m', onde='parede', solido=None)
def icLaminas(p, rng, i):
    chanfro(p, -1.1, 1.38, 0, 1.1, 1.48, 0.03, 'PlankDark')
    for x in (-1.02, 0.0, 1.02): parafuso(p, (x, 1.43, 0.03), 'z', 0.012, 0.01, 'SteelGrayLight')
    for x, r in ((-0.74, 0.34), (-0.12, 0.27)):
        for q in range(3):
            rr, c = r - q * 0.028, 1.385 - r + q * 0.012
            m = 26
            p.laco([[(x + math.cos(a) * (rr + dr), c + math.sin(a) * (rr + dr), 0.034 + q * 0.016 + dz) for dr, dz in ((0, 0), (0.004, 0), (0.004, 0.03), (0, 0.03))] for a in [math.tau * k / m for k in range(m)]], ('SteelGrayLight', 'MetalPlate')[q % 2])
            for k in range(m): p.aneis([[ponto_eixo((x, c, 0.062 + q * 0.016), 'z', math.tau * (k + f) / m, rr + h) + Vector((0, 0, g)) for f, g in ((0.0, 0), (0.45, 0.016), (0.6, 0))] for h in (0.0, 0.004)], 'EyeWhite', em='d')
        for a in (200, 340): cordel(p, [ponto_eixo((x, 1.4 - r, 0.03 + dz), 'z', math.radians(a), r + dr) for dr, dz in ((-0.075, 0.0), (-0.075, 0.075), (0.016, 0.075), (0.016, 0.0))], 0.007, em='d', suave=2)
        p.cano([(x, 1.415, 0.02), (x, 1.405, 0.1), (x, 1.43, 0.118)], 0.011, 'MetalDark', 7, 0.015)
        p.cano([(x, 1.362, 0.03), (x, 1.362, 0.085)], 0.013, 'MetalDark', 7)
    for x, r in ((0.44, 0.27), (0.91, 0.17)):
        y = 1.36 - r
        coroa_de_corte(p, (x, y, 0.034), r, round(r * 100), 0.008, 'SteelGrayLight', 'z', gancho=0.5)
        torneado(p, [(r * 0.36, 0.04), (r * 0.36, 0.044)], ('HullRed', 'BossReserved07')[x > 0.6], (x, y, 0), 'z', 20, (False, True))
        torneado(p, [(0.024, 0.02), (0.024, 0.05)], 'MetalDark', (x, y, 0), 'z', 12)
        for q in range(4): torneado(p, [(0.009, 0.036), (0.009, 0.0415)], 'DrillIron', tuple(ponto_eixo((x, y, 0), 'z', math.tau * q / 4 + 0.4, r * 0.7)), 'z', 8, (False, True), 'd')
        p.texto(str(round(r * 200)), (x, y + r * 0.2, 0.0455), 0.034, 'EyeWhite', em='d')
        p.cano([(x, y, 0.045), (x, 1.4, 0.034)], 0.005, 'SteelGrayDark', 5)
    p.cano([(0.68, 1.4, 0.02), (0.68, 1.39, 0.07), (0.68, 1.41, 0.08)], 0.01, 'MetalDark', 6)
    p.cano(curvado([(0.68, 1.39, 0.06), (0.66, 1.2, 0.04), (0.69, 1.02, 0.05)], 3), 0.012, 'WoodLight', 7)
    p.cano([(0.69, 1.03, 0.05), (0.69, 0.86, 0.05)], [0.018, 0.009], 'SteelGrayLight', 7)


@cid('ic_moenda', 2.52, 1.54, 2.34, 'moenda de cana de três rolos com engrenagem; cana entra por +z', fora=False, frente=0.8, centra='')
def icMoenda(p, rng, i):
    for z in (-0.52, 0.52): chanfro(p, -1.05, 0, z - 0.12, 1.05, 0.2, z + 0.12, 'WoodDark', 0.02)
    for x in (-0.85, 0.85): chanfro(p, x - 0.13, 0.16, -0.66, x + 0.13, 0.3, 0.66, 'PlankDark', 0.02)
    for x in (-0.85, 0.85):
        for z in (-0.44, 0.44):
            chanfro(p, x - 0.11, 0.28, z - 0.11, x + 0.11, 1.94, z + 0.11, 'PlankDark', 0.018)
            for y in (0.36, 1.84): parafuso(p, (x + (0.11 if x > 0 else -0.11), y, z), 'x', 0.026, 0.024, 'Rust', 'k', 1 if x > 0 else -1)
        chanfro(p, x - 0.14, 1.92, -0.66, x + 0.14, 2.1, 0.66, 'WoodDark', 0.022)
        chanfro(p, x - 0.07, 0.62, -0.335, x + 0.07, 1.72, 0.335, 'DrillIron', 0.014)
        for z in (-0.17, 0.17):
            p.cano([(x, 1.7, z), (x, 2.24, z)], 0.026, 'SteelGrayDark', 9)
            for k in range(6): torneado(p, [(0.026, 0), (0.031, 0.008), (0.026, 0.016)], 'SteelGrayDark', (x, 2.13 + k * 0.016, z), 'y', 9, (False, False), 'd')
            torneado(p, [(0.06, 2.1), (0.06, 2.12)], 'Rust', (x, 0, z), 'y', 12)
            p.cano([(x - 0.13, 2.25, z), (x + 0.13, 2.25, z)], 0.017, 'SteelGrayDark', 8)
            for s in (-1, 1): p.bola((x + s * 0.13, 2.25, z), 0.03, 'HullRed', 0)
    rolos = ((0.92, 0.235), (0.92, -0.235), (1.32, 0.0))
    for q, (y, z) in enumerate(rolos):
        eixo_de(p, (0, y, z), 'x', 0.055, -0.98, 1.16, 'SteelGrayLight')
        perfil = [(0.09, -0.8), (0.15, -0.785)]
        for k in range(11): perfil += [(0.207, -0.755 + k * 0.1373), (0.213, -0.735 + k * 0.1373), (0.213, -0.66 + k * 0.1373), (0.198, -0.64 + k * 0.1373)]
        perfil.append((0.09, 0.76))
        torneado(p, perfil[:-1] + [(0.09, 0.765)], lambda a, k: 'SteelGrayDark' if a < 2 or a % 4 == 0 else 'MetalPlate', (0, y, z), 'x', 16)
        engrenagem(p, (1.09 + 0.006 * (q - 1), y, z), 0.255, 18, 0.09, ('Rust', 'DrillIron', 'HullRed')[q], 'x', giro=(0.0, 0.17, 0.09)[q], raios=5)
        for x in (-0.95, 0.95): torneado(p, [(0.085, -0.03), (0.085, 0.03)], 'BrassDark', (x if x < 0 else 0.955, y, z), 'x', 14)
    for z, y in ((-0.44, 0.552), (0.44, 0.456)): chanfro(p, -0.78, y - 0.07, z - 0.04, 0.78, y, z + 0.04, 'WoodDark')
    bica(p, (0, 0.56, -0.5), (0, 0.42, 0.74), 1.4, 1.1, 0.1, 'CopperWorn', 0.01)
    p.aneis([[(-0.54, 0.428, 0.56), (0.54, 0.428, 0.56), (0.54, 0.45, 0.56), (-0.54, 0.45, 0.56)], [(-0.52, 0.416, 0.73), (0.52, 0.416, 0.73), (0.52, 0.434, 0.73), (-0.52, 0.434, 0.73)]], 'MossGreen')
    balde(p, 0, 0, 0.51, 0.2, 0.32, 'CopperWorn', 'AgedGoldDark', agua='MossGreen')
    for q in range(9): cana(p, (-0.52 + q * 0.13, 1.13 + 0.02 * (q % 2), 0.02), (-0.46 + q * 0.115, 1.17 + 0.03 * (q % 2), 0.76), 0.026, q)
    p.aneis([[(x, 0.98, 0.52), (x, 1.02, 0.52), (x, 1.12, 0.74), (x, 1.08, 0.74)] for x in (-0.7, 0.7)], 'PlankLight')
    for x in (-0.6, 0.6): barrote(p, (x, 1.08, 0.7), (x * 1.2, 0.9, 0.5), 0.05, 0.04, 'WoodDark')
    for q in range(16): p.cano([(rng.uniform(-0.6, 0.6), 1.08 + rng.uniform(-0.03, 0.03), -0.3), (rng.uniform(-0.6, 0.6), 0.98, -0.52), (rng.uniform(-0.6, 0.6), 0.7, -0.6)], 0.01, ('KhakiLight', 'OasisGrass')[q % 2], 4, em='d') if q % 2 else None
    p.cano([(1.14, 1.32, 0), (1.25, 1.32, 0)], 0.04, 'SteelGrayLight', 10)


@cid('ic_tacho', 1.76, 1.71, 1.24, 'tacho de cobre em fornalha de tijolo; boca do fogo em +z', frente=0.6, variantes=2, centra='')
def icTacho(p, rng, i):
    p.aneis([[(sx * w, y, sz * w) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w in ((0, 0.725), (0.74, 0.725))], 'StoneDust')
    for q in range(4):
        with p.frame(0, 0, 0, q * 90):
            if q: tijolinhos(p, -0.725, 0.725, 0.0, 0.74, 0.72, rng, em='k' if q == 3 else 'd', w=0.24, h=0.082)
            else:
                for x0, x1 in ((-0.725, -0.33), (0.33, 0.725)): tijolinhos(p, x0, x1, 0.0, 0.74, 0.72, rng, em='k', w=0.24, h=0.082)
                tijolinhos(p, -0.33, 0.33, 0.656, 0.74, 0.72, rng, em='k', w=0.24, h=0.084)
    arco = [(math.cos(math.radians(a)) * 0.3, 0.34 + math.sin(math.radians(a)) * 0.22) for a in range(0, 181, 20)]
    for a in range(9):
        g0, g1 = math.radians(2 + a * 19.6), math.radians(2 + a * 19.6 + 18)
        p.prisma([(math.cos(g) * rr, 0.34 + math.sin(g) * (rr - 0.08)) for g, rr in ((g0, 0.27), (g1, 0.27), (g1, 0.38), (g0, 0.38))], 'z', 0.68, 0.755, ('Clay', 'RedRockDark', 'Brick')[a % 3], encolhe=0.006)
    for s in (-1, 1): tijolinhos(p, s * 0.325 - 0.055, s * 0.325 + 0.055, 0.0, 0.34, 0.735, rng, em='k', w=0.3, h=0.085)
    p.prisma([(-0.27, 0.0), (0.27, 0.0), (0.27, 0.34)] + [(math.cos(math.radians(a)) * 0.27, 0.34 + math.sin(math.radians(a)) * 0.19) for a in range(20, 161, 20)] + [(-0.27, 0.34)], 'z', 0.6, 0.728, 'Soot')
    for x0, x1, z0, z1 in ((-0.79, 0.79, 0.62, 0.8), (-0.79, 0.79, -0.8, -0.62), (-0.79, -0.62, -0.62, 0.62), (0.62, 0.79, -0.62, 0.62)): chanfro(p, x0, 0.74, z0, x1, 0.83, z1, 'CastleStoneLight' if x1 - x0 > 1 else 'StoneBlock', 0.014)
    for q in range(4): lenho(p, (-0.18 + q * 0.12, 0.05 + 0.05 * (q % 2), 0.66), (-0.14 + q * 0.1, 0.055 + 0.035 * (q % 2), 0.835 if q % 2 else 0.82), 0.045, ('BarkDark', 'BarkLight')[q % 2], 0.042, 8, seed=q + 3, nos=0, trechos=1)
    if i == 0:
        p.aneis([[(math.cos(math.tau * k / 9) * r * 0.2, 0.02 + h, 0.745 + math.sin(math.tau * k / 9) * r * 0.05) for k in range(9)] for r, h in ((1.0, 0.0), (0.85, 0.06), (0.4, 0.1), (0.05, 0.12))], 'Ember', em='g')
        for q in range(5):
            x, h = -0.15 + q * 0.075, 0.16 + 0.07 * ((q * 2) % 3)
            p.aneis([[(x + math.cos(math.tau * k / 6) * r + sai, 0.07 + h * t, 0.752 + math.sin(math.tau * k / 6) * r * 0.35) for k in range(6)] for t, r, sai in ((0, 0.018, 0), (0.3, 0.032, 0.004), (0.65, 0.02, -0.006), (1.0, 0.002, 0.006))], ('Fire', 'HotSpark')[q % 2], em='g', liso=True)
    torneado(p, [(0.6, 0.79), (0.655, 0.9), (0.69, 1.04), (0.705, 1.09), (0.73, 1.1), (0.745, 1.115), (0.74, 1.135), (0.705, 1.13), (0.675, 1.06), (0.64, 0.98)], 'CopperWorn', (0, 0, 0), 'y', 30, (True, False), liso=True)
    torneado(p, [(0.664, 1.03), (0.4, 1.034), (0.01, 1.045)], ('DrillPaintDark', 'ScorpionDark')[i], (0, 0, 0), 'y', 30, (False, True), liso=True)
    for q in range(12):
        a, r = rng.uniform(0, math.tau), rng.uniform(0.1, 0.58)
        p.bola((math.cos(a) * r, 1.036, math.sin(a) * r), (0.035, 0.014, 0.035), ('BlossomYellowDark', 'CopperWorn')[i], 0, em='d')
    for s in (-1, 1):
        p.cano([(s * 0.69, 1.02, -0.13), (s * 0.79, 1.05, -0.13), (s * 0.86, 1.1, -0.08), (s * 0.86, 1.1, 0.08), (s * 0.79, 1.05, 0.13), (s * 0.69, 1.02, 0.13)], 0.018, 'AgedGoldDark', 8, 0.03)
        for z in (-0.13, 0.13):
            chanfro(p, min(s * 0.665, s * 0.71), 0.985, z - 0.035, max(s * 0.665, s * 0.71), 1.055, z + 0.035, 'AgedGoldDark')
    p.cano([(0.12, 1.02, 0.06), (0.4, 1.165, 0.65)], 0.018, 'WoodLight', 9)
    with p.frame(0.08, 1.0, -0.01, 30): chanfro(p, -0.09, 0, -0.06, 0.09, 0.055, 0.1, 'WoodLight')


@cid('ic_alambique', 2.95, 1.75, 2.88, 'alambique de cobre com serpentina; base de tijolo', frente=0.6, centra='')
def icAlambique(p, rng, i):
    cx, dx = -0.72, 0.84
    torneado(p, [(0.66, 0), (0.66, 0.72)], 'StoneDust', (cx, 0, 0), 'y', 24)
    for f in range(9):
        n = 18
        for q in range(n):
            a0, a1 = math.tau * (q + 0.5 * (f % 2) + 0.03) / n, math.tau * (q + 0.5 * (f % 2) + 0.97) / n
            meio = math.degrees((a0 + a1) / 2) % 360
            if f < 5 and 62 < meio < 118: continue
            sai = 0.688 + rng.uniform(0, 0.008)
            p.aneis([[(cx + math.cos(a) * r, y, math.sin(a) * r) for a, r in ((a0, 0.65), (a1, 0.65), (a1, sai), (a0, sai))] for y in (f * 0.08 + 0.004, (f + 1) * 0.08 - 0.004)], ('Clay', 'RedRockDark', 'Brick')[rng.randrange(3)], em='k' if meio < 200 else 'd')
    torneado(p, [(0.66, 0.72), (0.73, 0.725), (0.735, 0.79), (0.66, 0.8)], 'StoneBlock', (cx, 0, 0), 'y', 24)
    p.prisma([(cx - 0.22, 0.0), (cx + 0.22, 0.0), (cx + 0.22, 0.28), (cx + 0.12, 0.38), (cx - 0.12, 0.38), (cx - 0.22, 0.28)], 'z', 0.4, 0.668, 'Soot')
    p.aneis([[(cx + x, y, z) for x, y in ((-0.26, 0.0), (-0.26, 0.31), (-0.14, 0.42), (0.14, 0.42), (0.26, 0.31), (0.26, 0.0), (0.21, 0.0), (0.21, 0.27), (0.11, 0.37), (-0.11, 0.37), (-0.21, 0.27), (-0.21, 0.0))] for z in (0.6, 0.71)], 'DrillIron')
    with p.frame(cx + 0.24, 0, 0.7, -62):
        p.prisma([(-0.42, 0.03), (0, 0.03), (0, 0.27), (-0.1, 0.37), (-0.32, 0.37), (-0.42, 0.27)], 'z', 0, 0.025, 'DrillIron')
        for y in (0.1, 0.25): p.cano([(0, y - 0.03, 0.012), (0, y + 0.03, 0.012)], 0.016, 'Rust', 8)
        p.cano([(-0.36, 0.2, 0.02), (-0.36, 0.2, 0.06), (-0.28, 0.2, 0.06)], 0.01, 'SteelGrayLight', 7)
    for q in range(3): p.aneis([[(cx - 0.1 + q * 0.09 + math.cos(math.tau * k / 6) * r, 0.04 + (0.16 + 0.05 * (q % 2)) * t, 0.672 + math.sin(math.tau * k / 6) * r * 0.3) for k in range(6)] for t, r in ((0, 0.02), (0.35, 0.034), (0.7, 0.018), (1.0, 0.002))], ('Fire', 'HotSpark')[q % 2], em='g', liso=True)
    torneado(p, [(0.55, 0.78), (0.62, 0.9), (0.64, 1.08), (0.62, 1.26), (0.53, 1.44), (0.38, 1.57), (0.26, 1.64), (0.215, 1.7), (0.215, 1.82), (0.26, 1.88), (0.36, 1.96), (0.4, 2.1), (0.38, 2.24), (0.28, 2.38), (0.17, 2.46), (0.1, 2.52), (0.095, 2.6)], 'CopperWorn', (cx, 0, 0), 'y', 28, liso=True)
    for y, r in ((1.14, 0.638), (1.7, 0.215), (1.82, 0.215), (2.1, 0.399)):
        torneado(p, [(r, y - 0.028), (r + 0.016, y - 0.02), (r + 0.016, y + 0.02), (r, y + 0.028)], 'AgedGoldDark', (cx, 0, 0), 'y', 28, (False, False))
        m = 20 if r > 0.5 else 10
        for q in range(m): p.bola((cx + math.cos(math.tau * q / m) * (r + 0.016), y, math.sin(math.tau * q / m) * (r + 0.016)), 0.012, 'CopperWorn', 0, em='d')
    torneado(p, [(0.045, 0), (0.05, 0.01), (0.05, 0.04), (0.02, 0.05)], 'Brass', (cx, 1.32, 0.585), 'z', 14)
    torneado(p, [(0.052, 0.0), (0.06, 0.006), (0.06, 0.02), (0.05, 0.026)], 'BrassDark', (cx + 0.24, 1.2, 0.575), 'z', 16)
    torneado(p, [(0.05, 0.02), (0.049, 0.027)], 'EyeWhite', (cx + 0.24, 1.2, 0.575), 'z', 16, (False, True))
    barrote(p, (cx + 0.24, 1.2, 0.604), (cx + 0.265, 1.225, 0.604), 0.006, 0.004, 'HullRed', em='d')
    cano_ = curvado([(cx, 2.5, 0), (cx, 2.68, 0), (cx + 0.14, 2.79, 0), (cx + 0.5, 2.68, 0), (dx - 0.18, 2.14, 0), (dx - 0.02, 1.9, 0), (dx, 1.6, 0), (dx, 1.36, 0)], 4)
    p.cano(cano_, [0.095 - 0.05 * min(1, k / (len(cano_) * 0.8)) for k in range(len(cano_))], 'CopperWorn', 12)
    torneado(p, [(0.056, 1.9), (0.075, 1.905), (0.075, 1.935), (0.056, 1.94)], 'AgedGoldDark', (dx - 0.012, 0, 0), 'y', 14)
    n = 24
    for q in range(n):
        a0, a1 = math.tau * (q + 0.03) / n, math.tau * (q + 0.97) / n
        p.aneis([[(dx + math.cos(a) * r, y, math.sin(a) * r) for a, r in ((a0, r1 - 0.045), (a1, r1 - 0.045), (a1, r1), (a0, r1))] for y, r1 in ((0.1, 0.57), (0.5, 0.605), (0.9, 0.62), (1.3, 0.605), (1.56, 0.58))], ('PlankDark', 'WoodDark', 'DesertVarnish')[(q * 5) % 3])
    torneado(p, [(0.54, 0.1), (0.54, 0.16)], 'WoodDark', (dx, 0, 0), 'y', n)
    for y, r in ((0.26, 0.588), (0.66, 0.614), (1.06, 0.62), (1.42, 0.598)): torneado(p, [(r - 0.004, y - 0.028), (r + 0.01, y - 0.026), (r + 0.01, y + 0.026), (r - 0.004, y + 0.028)], 'SteelGrayDark', (dx, 0, 0), 'y', n, (False, False))
    torneado(p, [(0.555, 1.42), (0.55, 1.425)], 'AquaShallow', (dx, 0, 0), 'y', n, (False, True))
    p.cano([(dx + math.cos(math.tau * q / 20) * 0.42, 1.428, math.sin(math.tau * q / 20) * 0.42) for q in range(20)], 0.03, 'CopperWorn', 8, fechado=True)
    p.cano([(dx, 1.4, 0), (dx + 0.2, 1.42, 0.1), (dx + 0.42 * 0.8, 1.425, 0.42 * 0.6)], 0.035, 'CopperWorn', 9, 0.05)
    for x, z in ((-0.36, -0.3), (0.36, -0.3), (-0.36, 0.3), (0.36, 0.3)): chanfro(p, dx + x - 0.09, 0, z - 0.09, dx + x + 0.09, 0.105, z + 0.09, 'StoneBlock', 0.014)
    p.cano([(dx, 0.36, 0.56), (dx, 0.36, 0.69), (dx, 0.32, 0.728), (dx, 0.27, 0.73)], 0.022, 'AgedGoldDark', 9, 0.03)
    torneado(p, [(0.05, 0.59), (0.05, 0.62)], 'AgedGoldDark', (dx, 0.36, 0), 'z', 12)
    p.cano([(dx, 0.38, 0.68), (dx, 0.43, 0.68)], 0.012, 'AgedGoldDark', 7)
    p.cano([(dx - 0.05, 0.43, 0.68), (dx + 0.05, 0.43, 0.68)], 0.01, 'AgedGoldDark', 7)
    p.cano([(dx, 0.275, 0.73), (dx, 0.06, 0.73)], 0.006, 'Glass', 6, em='v')
    balde(p, dx, 0, 0.685, 0.15, 0.2, 'CopperWorn', 'AgedGoldDark', agua='GlacierIce')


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


@cid('ic_lenha', 1.28, 0.63, 0.75, 'lenha rachada empilhada entre estacas', fora=True, variantes=2)
def icLenha(p, rng, i):
    r = 0.074
    for s in (-1, 1): chanfro(p, -0.63, 0.0, s * 0.18 - 0.03, 0.63, 0.05, s * 0.18 + 0.03, 'WoodDark')
    y0 = 0.05
    for f in range(5):
        n = 8 - f % 2
        for q in range(n):
            x, y = (q - (n - 1) / 2) * 0.147, y0 + r + f * 0.128
            rr, z = r * rng.uniform(0.92, 1.02), rng.uniform(-0.025, 0.025)
            g, m = rng.uniform(0, 360), (f * 3 + q * 5 + i) % 4
            if f == 4 and q in (0, 3 + i): continue
            casca, miolo = ('BarkLight', 'BarkDark', 'TreantBark')[(q + f * 2) % 3], ('LogEnd', 'PlankLight', 'DuneShadow')[(q + f) % 3]
            if m == 0: lenho(p, (x, y, z - 0.28), (x, y, z + 0.28), rr, casca, rr * 0.96, 9, seed=f * 9 + q, nos=0, trechos=1)
            else:
                with p.frame(x, y, z, 0, 0, g):
                    arco = [(math.cos(math.radians(a)) * rr * 1.12, math.sin(math.radians(a)) * rr * 1.12 - rr * 0.35) for a in range(0, 181, 30)] if m < 3 else [(math.cos(math.radians(a)) * rr * 1.35 - rr * 0.4, math.sin(math.radians(a)) * rr * 1.35 - rr * 0.4) for a in range(0, 91, 18)] + [(-rr * 0.4, -rr * 0.4)]
                    k0 = len(arco)
                    p.aneis([[(a, b_, zz) for a, b_ in arco] for zz in (-0.28, 0.28)], lambda q_, k, k0=k0, lim=(6 if m < 3 else 5): casca if k < lim else miolo, (False, False))
                    for s in (-1, 1): p.aneis([[(a * 0.99, b_ * 0.99, s * 0.278) for a, b_ in arco], [(a * 0.96, b_ * 0.96, s * 0.283) for a, b_ in arco]][::s], ('LogEnd', 'DuneShadow')[q % 2])


@cid('ic_formas', 1.80, 0.80, 0.95, 'mesa de rapadura com formas e blocos prontos', frente=0.6, tampos=[(0.82, -0.85, -0.2, -0.35, 0.35)], centra='')
def icFormas(p, rng, i):
    for q in range(5): chanfro(p, -0.9 + rng.uniform(0, 0.012), 0.765, -0.4 + q * 0.16 + 0.002, 0.9 - rng.uniform(0, 0.012), 0.82, -0.4 + (q + 1) * 0.16 - 0.002, ('PlankLight', 'WoodLight', 'LogLight')[q % 3], 0.008)
    for x in (-0.78, 0.78):
        for z in (-0.3, 0.3): chanfro(p, x - 0.042, 0, z - 0.042, x + 0.042, 0.77, z + 0.042, 'WoodDark', 0.01)
        chanfro(p, x - 0.03, 0.66, -0.3, x + 0.03, 0.765, 0.3, 'WoodDark')
        chanfro(p, x - 0.025, 0.2, -0.3, x + 0.025, 0.27, 0.3, 'WoodDark')
    chanfro(p, -0.78, 0.21, -0.03, 0.78, 0.26, 0.03, 'PlankDark')
    for s in (-1, 1): chanfro(p, -0.75, 0.68, s * 0.3 - 0.02, 0.75, 0.76, s * 0.3 + 0.02, 'WoodDark')
    for b_ in range(2):
        z0 = -0.33 + b_ * 0.35
        for z in (z0, z0 + 0.27): chanfro(p, -0.06, 0.82, z, 0.78, 0.9, z + 0.028, 'PlankDark')
        for a in range(6): chanfro(p, -0.03 + a * 0.152, 0.82, z0 + 0.02, -0.005 + a * 0.152, 0.895, z0 + 0.275, 'PlankDark')
        for s in (-1, 1): p.cano([(0.36 + s * 0.42, 0.86, z0 + 0.1), (0.36 + s * 0.455, 0.86, z0 + 0.1), (0.36 + s * 0.455, 0.86, z0 + 0.2), (0.36 + s * 0.42, 0.86, z0 + 0.2)], 0.009, 'Rope', 5)
        for a in range(5):
            cor = ('DrillPaintDark', 'ScorpionDark', 'CopperWorn')[(a + b_) % 3] if not i else ('DrillPaintDark', 'CopperWorn', 'ScorpionDark')[(a + b_) % 3]
            x = -0.005 + a * 0.152
            p.aneis([[(x + e, y, z0 + 0.028 + e), (x + 0.127 - e, y, z0 + 0.028 + e), (x + 0.127 - e, y, z0 + 0.268 - e), (x + e, y, z0 + 0.268 - e)] for y, e in ((0.822, 0.001), (0.882, 0.001), (0.888, 0.012))], cor)
    for q, (x, y, z, g) in enumerate(((-0.7, 0.82, -0.2, 4), (-0.54, 0.82, -0.2, -3), (-0.38, 0.82, -0.19, 2), (-0.625, 0.884, -0.2, 3), (-0.47, 0.884, -0.21, -4), (-0.62, 0.82, 0.18, 30))):
        with p.frame(x, y, z, g): p.aneis([[(sx * (0.064 - e), yy, sz * (0.115 - e)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for yy, e in ((0, 0.0), (0.052, 0.006), (0.064, 0.016))], ('DrillPaintDark', 'ScorpionDark', 'CopperWorn')[q % 3])
    with p.frame(-0.3, 0.822, 0.2, 60):
        p.aneis([[(-0.03, 0, -0.1), (0.03, 0, -0.1), (0.026, 0.006, -0.1), (-0.026, 0.006, -0.1)], [(-0.026, 0, 0.05), (0.026, 0, 0.05), (0.022, 0.006, 0.05), (-0.022, 0.006, 0.05)]], 'SteelGrayLight')
        p.cano([(0, 0.012, 0.04), (0, 0.016, 0.16)], 0.012, 'WoodDark', 7)
    with p.frame(-0.36, 0.285, 0): torneado(p, [(0.15, 0), (0.17, 0.02), (0.2, 0.2), (0.21, 0.205), (0.21, 0.22), (0.185, 0.22), (0.15, 0.03), (0.01, 0.025)], 'CopperWorn', (0, -0.024, 0), 'y', 18, (True, False), liso=True)


@cid('ic_carro_boi', 2.16, 4.27, 1.76, 'carro de boi carregado de cana; canga para +z', fora=True, solido=[(-0.95, 0, -1.9, 0.95, 1.3, 0.7), (-0.1, 0.5, 0.7, 0.1, 0.8, 2.1)], pegada=(-1.1, 0, -2.1, 1.1, 1.6, 2.2), frente=0.0, centra='')
def icCarroBoi(p, rng, i):
    for q in range(6): chanfro(p, -0.78 + q * 0.26 + 0.004, 0.9, -1.95, -0.78 + (q + 1) * 0.26 - 0.004, 0.95, 0.8, ('PlankDark', 'WoodDark', 'DesertVarnish')[q % 3], 0.008)
    for x in (-0.6, 0.6): chanfro(p, x - 0.05, 0.79, -1.9, x + 0.05, 0.905, 0.85, 'WoodDark', 0.014)
    for z in (-1.75, -0.6, 0.6): chanfro(p, -0.84, 0.82, z - 0.06, 0.84, 0.9, z + 0.06, 'WoodDark', 0.012)
    p.cano([(-1.06, 0.72, -0.6), (1.06, 0.72, -0.6)], 0.065, 'WoodDark', 12)
    for s in (-1, 1):
        chanfro(p, s * 0.6 - 0.07, 0.66, -0.76, s * 0.6 + 0.07, 0.83, -0.44, 'PlankDark', 0.014)
        c, R = (s * 0.94, 0.72, -0.6), 0.7
        for q, (z0, z1) in enumerate(((-0.7, -0.25), (-0.245, 0.245), (0.25, 0.7))):
            m = 6
            lado = [z0 + (z1 - z0) * k / m for k in range(m + 1)]
            alto = [math.sqrt(max(0.0004, R * R - z * z)) for z in lado]
            p.prisma([(c[2] + z, c[1] + h) for z, h in zip(lado, alto)] + [(c[2] + z, c[1] - h) for z, h in list(zip(lado, alto))[::-1]], 'x', c[0] - 0.035, c[0] + 0.035, ('PlankDark', 'DesertVarnish', 'PlankDark')[q])
        torneado(p, [(0.69, -0.042), (0.72, -0.042), (0.72, 0.042), (0.69, 0.042), (0.69, -0.042)], 'Rust', c, 'x', 30, (False, False))
        for q in range(12): parafuso(p, tuple(ponto_eixo((c[0] + s * 0.036, c[1], c[2]), 'x', math.tau * q / 12, 0.655)), 'x', 0.014, 0.01, 'Rust', 'd', s)
        chanfro(p, c[0] + s * 0.034 - 0.012, c[1] - 0.045, c[2] - 0.62, c[0] + s * 0.034 + 0.012, c[1] + 0.045, c[2] + 0.62, 'WoodDark')
        torneado(p, [(0.13, -0.06), (0.15, -0.04), (0.15, 0.05), (0.09, 0.1)] if s > 0 else [(0.09, -0.1), (0.15, -0.05), (0.15, 0.04), (0.13, 0.06)], 'WoodDark', c, 'x', 14)
        p.cano([(s * 1.05, 0.62, -0.6), (s * 1.05, 0.82, -0.6)], 0.012, 'Rust', 7)
        for q in range(4):
            z = -1.72 + q * 0.76
            lenho(p, (s * 0.76, 0.86, z), (s * (0.86 + 0.02 * (q % 2)), 1.75, z - 0.03), 0.032, 'LogLight', 0.026, 8, seed=q + s * 5 + 10, nos=0, trechos=3)
        for y in (1.25, 1.55): p.cano([(s * (0.76 + (y - 0.86) * 0.11 + 0.035), y, -1.78 + 0.76 * q / 1.0) for q in range(4)], 0.014, 'Rope', 5)
    barrote(p, (0, 0.85, 0.4), (0, 0.63, 2.02), 0.1, 0.11, 'WoodDark', 0.018)
    canga = curvado([(-0.88, 0.7, 2.05), (-0.68, 0.76, 2.05), (-0.42, 0.66, 2.05), (0, 0.76, 2.05), (0.42, 0.66, 2.05), (0.68, 0.76, 2.05), (0.88, 0.7, 2.05)], 3)
    p.cano(canga, [0.035 + 0.03 * math.sin(math.pi * k / (len(canga) - 1)) ** 0.5 for k in range(len(canga))], 'WoodLight', 10)
    for x in (-0.58, -0.28, 0.28, 0.58): p.cano([(x, 0.78, 2.05), (x * 0.98, 0.36, 2.05)], [0.018, 0.013], 'WoodDark', 8)
    for x in (-0.43, 0.43): cordel(p, [(x - 0.145, 0.39, 2.05), (x, 0.28, 2.05), (x + 0.145, 0.39, 2.05)], 0.01, suave=3)
    cordel(p, [(-0.07, 0.62, 1.98), (-0.05, 0.8, 1.99), (0.05, 0.8, 2.11), (0.07, 0.6, 2.1), (0, 0.55, 2.04), (-0.07, 0.62, 1.98)], 0.018, suave=3)
    barrote(p, (0.06, 0.62, 1.7), (0.22, 0.0, 1.78), 0.055, 0.055, 'BarkDark')
    for q in range(22):
        y, x = 1.0 + (q // 8) * 0.115, -0.63 + (q % 8) * 0.18 + 0.05 * ((q // 8) % 2)
        z0, z1 = -2.02 + rng.uniform(0, 0.2), 0.85 + rng.uniform(-0.25, 0.1)
        cana(p, (x, y, z0), (x + rng.uniform(-0.03, 0.03), y + rng.uniform(0, 0.02), z1), 0.048, q)


@cid('ic_carteira', 0.60, 0.91, 0.79, 'carteira escolar com cadeira; aluno olha para +z', familia='assento', variantes=3, frente=0.0, centra='')
def icCarteira(p, rng, i):
    for s in (-1, 1):
        p.cano([(s * 0.265, 0.665, 0.4), (s * 0.265, 0.02, 0.42), (s * 0.265, 0.02, -0.38), (s * 0.2, 0.42, -0.36), (s * 0.19, 0.77, -0.425)], 0.0155, 'PineMid', 8, 0.05)
        p.cano([(s * 0.265, 0.36, 0.41), (s * 0.24, 0.41, 0.1), (s * 0.2, 0.41, -0.35)], 0.012, 'PineMid', 7, 0.05)
        for z in (0.35, -0.32): torneado(p, [(0.022, 0), (0.022, 0.02), (0.017, 0.028)], 'Rubber', (s * 0.265, 0, z), 'y', 10)
    p.cano([(-0.265, 0.36, 0.41), (0.265, 0.36, 0.41)], 0.012, 'PineMid', 7)
    with p.frame(0, 0.685, 0.215, 0, 6):
        chanfro(p, -0.3, 0, -0.215, 0.3, 0.024, 0.215, 'PlankLight', 0.009)
        chanfro(p, -0.24, 0.022, 0.165, 0.2, 0.027, 0.185, 'WoodDark')
        chanfro(p, -0.294, -0.018, -0.2, -0.275, 0.002, 0.2, 'PineMid')
        chanfro(p, 0.275, -0.018, -0.2, 0.294, 0.002, 0.2, 'PineMid')
        if i:
            with p.frame(0.06, 0.0245, -0.03, 10):
                chanfro(p, -0.1, 0, -0.135, 0.1, 0.012, 0.135, ('HullRed', 'BossReserved07')[i - 1])
                chanfro(p, -0.09, 0.006, -0.124, 0.092, 0.017, 0.124, 'EyeWhite')
                for q in range(6): p.bloco(-0.08, 0.0165, -0.09 + q * 0.03, 0.08, 0.0185, -0.087 + q * 0.03, 'BossReserved01', em='d')
            p.cano([(-0.15, 0.029, 0.08), (-0.1, 0.029, -0.08)], 0.004, 'BlossomYellow', 6)
    p.aneis([[(x, y, z) for x, y in ((-0.265, 0.56), (0.265, 0.56), (0.265, 0.655), (0.255, 0.655), (0.255, 0.57), (-0.255, 0.57), (-0.255, 0.655), (-0.265, 0.655))] for z in (0.06, 0.38)], 'PineMid')
    if i == 2:
        for q, cor in enumerate(('BossReserved07', 'BlossomYellowDark')): chanfro(p, -0.15 + q * 0.01, 0.571 + q * 0.022, 0.08, 0.06 + q * 0.01, 0.592 + q * 0.022, 0.34, cor)
    curva = lambda x, k: -k * (x / 0.21) ** 2
    p.aneis([[(x, 0.424 - curva(x, 0.012) * 0.7 + dy, z) for x, dy in [(-0.21 + 0.07 * k, 0.018) for k in range(7)] + [(0.21 - 0.07 * k, 0.0) for k in range(7)]] for z in (-0.4, -0.36, -0.1, -0.03)], 'PlankLight')
    p.aneis([[(x, y, -0.395 + (0.62 - y) * 0.19 + curva(x, 0.02) * -1 * 0.6 + dz) for x, dz in [(-0.21 + 0.07 * k, 0.014) for k in range(7)] + [(0.21 - 0.07 * k, 0.0) for k in range(7)]] for y in (0.61, 0.63, 0.77, 0.79)], 'PlankLight')
    for s in (-1, 1):
        for y in (0.66, 0.74): torneado(p, [(0.007, 0), (0.007, 0.004)], 'SteelGrayLight', (s * 0.18, y, -0.373 + (0.62 - y) * 0.19 + 0.01), 'z', 8, (False, True), 'd')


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


@cid('ic_rede', 2.90, 0.83, 1.50, 'rede de varanda em dois mourões', solido=[(-1.4, 0, -0.08, -1.25, 1.45, 0.08), (1.25, 0, -0.08, 1.4, 1.45, 0.08)], pegada=(-1.45, 0, -0.45, 1.45, 1.4, 0.45), variantes=3, frente=0.0, centra='')
def icRede(p, rng, i):
    cores = (('ClothBlue', 'ClothWhite'), ('ClothRed', 'Canvas'), ('ClothGreen', 'ClothYellow'))[i]
    for s in (-1, 1):
        lenho(p, (s * 1.36, 0.06, 0), (s * 1.36, 1.49, 0), 0.068, 'BarkLight', 0.06, 10, seed=i * 5 + s + 40, nos=1, trechos=4, torto=0.01)
        chanfro(p, s * 1.36 - 0.05, 0, -0.4, s * 1.36 + 0.05, 0.08, 0.4, 'WoodDark', 0.01)
        for d in (-1, 1): barrote(p, (s * 1.36, 0.07, d * 0.34), (s * 1.36, 0.42, d * 0.03), 0.045, 0.06, 'WoodDark')
        p.cano([(s * 1.31, 1.3, 0), (s * 1.27, 1.3, 0)], 0.012, 'SteelGrayDark', 7)
    rede_de_balanco(p, 0.95, 0.42, 0.55, 0.4, cores, (0, 0, 1, 0, 1, 0, 0), argola=((-1.255, 1.29), (1.255, 1.29)))


@cid('ic_oratorio', 0.90, 0.40, 1.62, 'oratório de madeira com santa inventada', frente=0.5, luz=(0, 1.1, 0.3), centra='')
def icOratorio(p, rng, i):
    chanfro(p, -0.41, 0.06, -0.18, 0.41, 0.8, 0.14, 'PlankDark', 0.012)
    chanfro(p, -0.435, 0, -0.19, 0.435, 0.07, 0.165, 'WoodDark', 0.015)
    chanfro(p, -0.45, 0.8, -0.2, 0.45, 0.85, 0.2, 'WoodDark', 0.015)
    for s in (-1, 1):
        x0, x1 = (0.008, 0.375) if s > 0 else (-0.375, -0.008)
        chanfro(p, x0, 0.1, 0.13, x1, 0.77, 0.16, 'BorealFurDark')
        p.aneis([[(a, y, z) for a, y in ((x0 + m, 0.1 + m), (x1 - m, 0.1 + m), (x1 - m, 0.77 - m), (x0 + m, 0.77 - m))] for m, z in ((0.05, 0.155), (0.055, 0.168), (0.075, 0.17), (0.085, 0.165))], 'PlasterCream')
        flor(p, ((x0 + x1) / 2, 0.44, 0.168), 0.075, 'HullRed', 'BlossomYellow')
        for y in (0.25, 0.62): p.cano([(s * 0.38, y - 0.03, 0.158), (s * 0.38, y + 0.03, 0.158)], 0.009, 'BrassDark', 7)
        torneado(p, [(0.007, 0), (0.007, 0.012), (0.016, 0.018), (0.014, 0.032), (0.004, 0.036)], 'Brass', (s * 0.035, 0.46, 0.158), 'z', 10)
    fundo = [(-0.32, 0.85), (0.32, 0.85), (0.32, 1.3)] + [(math.cos(math.radians(a)) * 0.32, 1.3 + math.sin(math.radians(a)) * 0.22) for a in range(15, 166, 15)] + [(-0.32, 1.3)]
    p.prisma(fundo, 'z', -0.18, -0.145, 'BossReserved02')
    for q in range(9):
        a = math.radians(20 + q * 17.5)
        torneado(p, [(0.012, 0), (0.004, 0.004)], 'Gold', (math.cos(a) * 0.24, 1.26 + math.sin(a) * 0.18, -0.145), 'z', 5, (False, True), 'd')
    arcoF, arcoD = [(math.cos(math.radians(a)) * 0.35, 1.3 + math.sin(math.radians(a)) * 0.25) for a in range(0, 181, 15)], [(math.cos(math.radians(a)) * 0.315, 1.3 + math.sin(math.radians(a)) * 0.215) for a in range(0, 181, 15)]
    borda = lambda z0, z1: p.aneis([[(f[0], f[1], z0), (f[0], f[1], z1), (d[0], d[1], z1), (d[0], d[1], z0)] for f, d in zip([(0.35, 0.85)] + arcoF + [(-0.35, 0.85)], [(0.315, 0.85)] + arcoD + [(-0.315, 0.85)])], 'PlankDark')
    borda(-0.19, 0.07)
    p.aneis([[(math.cos(math.radians(a)) * r, 1.3 + math.sin(math.radians(a)) * (r - 0.1), z) for r, z in ((0.35, 0.06), (0.39, 0.065), (0.39, 0.095), (0.36, 0.1), (0.33, 0.085))] for a in range(0, 181, 12)], 'AgedGold')
    for s in (-1, 1):
        torneado(p, [(0.032, 0.85), (0.036, 0.87), (0.024, 0.89), (0.022, 1.2), (0.03, 1.23), (0.038, 1.27), (0.038, 1.3)], 'AgedGold', (s * 0.36, 0, 0.075), 'y', 12, liso=True)
    torneado(p, [(0.02, 1.52), (0.035, 1.54), (0.03, 1.57), (0.008, 1.585)], 'AgedGold', (0, 0, 0.075), 'y', 12, liso=True)
    chanfro(p, -0.008, 1.56, 0.067, 0.008, 1.62, 0.083, 'AgedGold')
    chanfro(p, -0.025, 1.588, 0.068, 0.025, 1.602, 0.082, 'AgedGold')
    torneado(p, [(0.11, 0.85), (0.115, 0.86), (0.11, 0.9), (0.09, 0.915), (0.09, 0.93)], 'PlasterCream', (0, 0, -0.03), 'y', 16)
    pregas = lambda y, r, z=1.0, k=0.05: [(math.cos(math.tau * q / 20) * r * (1 + (k if q % 2 else -k)), y, -0.03 + math.sin(math.tau * q / 20) * r * 0.8 * (1 + (k if q % 2 else -k)) * z) for q in range(20)]
    p.aneis([pregas(0.93, 0.085), pregas(1.0, 0.078), pregas(1.1, 0.062, k=0.03), pregas(1.17, 0.056, k=0.01), pregas(1.205, 0.045, k=0.0), pregas(1.215, 0.022, k=0.0)], 'EyeWhite', liso=False)
    manto = []
    for y, r, abre in ((0.935, 0.1, 62), (1.0, 0.093, 58), (1.1, 0.08, 52), (1.18, 0.07, 48), (1.23, 0.052, 50), (1.27, 0.047, 56), (1.3, 0.03, 70)):
        manto.append([(math.cos(math.radians(90 + abre * 0.55 + (360 - abre * 1.1) * q / 14)) * r * (1 + 0.04 * (q % 2)), y, -0.03 + math.sin(math.radians(90 + abre * 0.55 + (360 - abre * 1.1) * q / 14)) * r * 0.85) for q in range(15)])
    p.folha(manto, 'BossReserved07', 0.008)
    p.bola((0, 1.248, -0.024), (0.033, 0.042, 0.035), 'Skin', 1)
    for s in (-1, 1):
        p.cano([(s * 0.05, 1.17, -0.02), (s * 0.058, 1.1, 0.02), (s * 0.012, 1.13, 0.05)], [0.02, 0.018, 0.013], 'EyeWhite', 8)
        p.bola((s * 0.008, 1.14, 0.055), (0.01, 0.018, 0.012), 'Skin', 0)
    p.cano([(math.cos(math.tau * q / 16) * 0.055, 1.315 + math.sin(math.tau * q / 16) * 0.012, -0.03 + math.sin(math.tau * q / 16) * 0.045) for q in range(16)], 0.005, 'Gold', 5, fechado=True)
    p.cano([(0, 1.3, -0.055), (0, 1.32, -0.075)], 0.004, 'Gold', 5)
    for s in (-1, 1):
        x, h = s * 0.25, 0.1 if s > 0 else 0.065
        torneado(p, [(0.036, 0.85), (0.04, 0.856), (0.012, 0.866), (0.01, 0.89), (0.022, 0.9), (0.022, 0.908)], 'Brass', (x, 0, 0.1), 'y', 12)
        torneado(p, [(0.013, 0.9), (0.014, 0.9 + h * 0.8), (0.012, 0.9 + h), (0.004, 0.9 + h * 0.97)], 'MushroomCream', (x, 0, 0.1), 'y', 10, liso=True)
        torneado(p, [(0.003, 0.9 + h * 0.97), (0.0085, 0.915 + h), (0.0055, 0.93 + h), (0.001, 0.948 + h)], 'Flash', (x, 0, 0.1), 'y', 8, em='g', liso=True)
    for s in (-1, 1):
        torneado(p, [(0.02, 0.85), (0.028, 0.88), (0.017, 0.91), (0.022, 0.918)], 'EyeWhite', (s * 0.155, 0, 0.085), 'y', 12, liso=True)
        for q in range(5):
            a = q * 1.26 + s
            o = Vector((s * 0.155 + math.cos(a) * 0.024, 0.965 + 0.012 * (q % 2), 0.085 + math.sin(a) * 0.024))
            p.cano([(s * 0.155, 0.91, 0.085), o], 0.003, 'JungleGrassDark', 4, em='d')
            flor(p, tuple(o), 0.018, ('BlossomPink', 'EyeWhite')[q % 2], 'BlossomYellow', deitada=True)


@cid('ic_ordenha', 1.67, 2.50, 1.59, 'baia de ordenha com canzil e ordenhadeira; vaca entra por -z', solido=[(-0.85, 0, -1.2, -0.75, 1.3, 1.25), (0.75, 0, -1.2, 0.85, 1.3, 1.25), (-0.75, 0, 0.75, 0.75, 0.6, 1.25)], pegada=(-0.85, 0, -1.3, 0.85, 1.6, 1.3), frente=0.0, centra='')
def icOrdenha(p, rng, i):
    for s in (-1, 1):
        for q, y in enumerate((0.45, 0.83)): p.cano([(s * 0.79, y, -1.2), (s * 0.79, y, 1.2)], 0.024, 'SteelGrayLight', 9)
        p.cano([(s * 0.79, 0.02, -1.2), (s * 0.79, 1.22, -1.2), (s * 0.79, 1.22, 1.2), (s * 0.79, 0.02, 1.2)], 0.033, 'SteelGrayLight', 10, 0.14)
        p.cano([(s * 0.79, 0.02, 0.0), (s * 0.79, 1.22, 0.0)], 0.03, 'SteelGrayLight', 10)
        for z in (-1.2, 0, 1.2):
            chanfro(p, s * 0.79 - 0.045, 0, z - 0.06, s * 0.79 + 0.045, 0.02, z + 0.06, 'SteelGrayDark')
            for y in (0.45, 0.83): torneado(p, [(0.04, -0.03), (0.04, 0.03)], 'SteelGrayDark', (s * 0.79, y, z), 'y', 10)
    p.cano([(-0.79, 1.22, 0.72), (-0.79, 1.55, 0.72), (0.79, 1.55, 0.72), (0.79, 1.22, 0.72)], 0.033, 'PaintGreen', 10, 0.1)
    p.cano([(-0.76, 0.62, 0.72), (0.76, 0.62, 0.72)], 0.028, 'PaintGreen', 10)
    p.cano([(-0.14, 0.62, 0.72), (-0.14, 1.55, 0.72)], 0.028, 'PaintGreen', 10)
    p.cano([(0.14, 0.62, 0.72), (0.2, 1.5, 0.72)], 0.028, 'PaintGreen', 10)
    torneado(p, [(0.04, -0.04), (0.04, 0.04)], 'SteelGrayDark', (0.14, 0.62, 0.72), 'z', 10)
    chanfro(p, 0.12, 1.5, 0.675, 0.28, 1.545, 0.765, 'HullRed')
    p.cano([(0.2, 1.54, 0.72), (0.2, 1.585, 0.72)], 0.012, 'HullRed', 7)
    for x in (-0.5, 0.5): p.cano([(x, 0.62, 0.72), (x, 1.55, 0.72)], 0.02, 'PaintGreen', 8)
    p.aneis([[(x, y, z) for z, y in ((0.8, 0.0), (1.25, 0.0), (1.25, 0.58), (1.24, 0.6), (1.19, 0.6), (1.18, 0.58), (1.12, 0.3), (1.05, 0.24), (0.96, 0.24), (0.9, 0.3), (0.87, 0.42), (0.86, 0.44), (0.81, 0.44), (0.8, 0.42))] for x in (-0.72, 0.72)], 'Concrete')
    for x in (-0.7, 0.7): p.prisma([(0.86, 0.1), (1.2, 0.1), (1.2, 0.52), (0.86, 0.4)], 'x', x - 0.03, x + 0.03, 'ConcreteDark')
    p.aneis([[(x, 0.28, 0.93), (x, 0.36 + h, 0.95), (x, 0.38 + h, 1.02), (x, 0.36 + h, 1.1), (x, 0.28, 1.11)] for x, h in ((-0.67, 0.0), (-0.4, 0.05), (-0.1, 0.02), (0.2, 0.06), (0.45, 0.02), (0.67, 0.0))], 'Hay')
    palha(p, lambda: (rng.uniform(-0.6, 0.5), 0.4, rng.uniform(0.95, 1.08)), 26, rng, 0.12)
    with p.frame(0.42, 0, -0.42):
        torneado(p, [(0.14, 0), (0.155, 0.01), (0.155, 0.16), (0.16, 0.17), (0.155, 0.18), (0.15, 0.27), (0.11, 0.33), (0.09, 0.345), (0.09, 0.365)], 'SteelGrayLight', (0, 0, 0), 'y', 20, liso=True)
        torneado(p, [(0.1, 0.36), (0.105, 0.37), (0.1, 0.385), (0.03, 0.39)], 'SteelGrayDark', (0, 0, 0), 'y', 20)
        p.cano([(-0.1, 0.34, 0), (-0.11, 0.44, 0), (0.11, 0.44, 0), (0.1, 0.34, 0)], 0.009, 'SteelGrayDark', 7, 0.03)
        torneado(p, [(0.035, 0.385), (0.04, 0.42), (0.02, 0.45)], 'BossReserved07', (0.03, 0, 0.04), 'y', 10)
        p.cano(curvado([(0.03, 0.44, 0.04), (0.02, 0.62, 0.1), (-0.14, 0.7, 0.12), (-0.24, 0.52, 0.1)], 4), 0.012, 'Rubber', 7)
        torneado(p, [(0.03, 0.42), (0.052, 0.44), (0.052, 0.48), (0.02, 0.52)], 'Glass', (-0.24, 0, 0.1), 'y', 12, em='v', liso=True)
        torneado(p, [(0.05, 0.43), (0.056, 0.44), (0.056, 0.452), (0.05, 0.46)], 'SteelGrayLight', (-0.24, 0, 0.1), 'y', 12)
        p.cano([(-0.24, 0.43, 0.1), (-0.17, 0.4, 0.08), (-0.08, 0.35, 0.05)], 0.01, 'SteelGrayDark', 6)
        for q in range(4):
            a = math.tau * (q + 0.5) / 4
            o = Vector((-0.24 + math.cos(a) * 0.075, 0.5, 0.1 + math.sin(a) * 0.075))
            p.cano([(-0.24 + math.cos(a) * 0.045, 0.45, 0.1 + math.sin(a) * 0.045), (o.x, 0.42, o.z), (o.x + math.cos(a) * 0.012, 0.47, o.z + math.sin(a) * 0.012)], 0.007, 'Rubber', 5, 0.02, em='d')
            p.cano([o - Vector((0, 0.03, 0)), o + Vector((math.cos(a) * 0.01, 0.1, math.sin(a) * 0.01))], [0.012, 0.016], 'SteelGrayLight', 9)
            p.cano([o + Vector((math.cos(a) * 0.01, 0.095, math.sin(a) * 0.01)), o + Vector((math.cos(a) * 0.012, 0.125, math.sin(a) * 0.012))], 0.018, 'Rubber', 9)
        p.cano(curvado([(-0.03, 0.385, -0.03), (-0.02, 0.6, -0.1), (0.2, 0.95, 0.0), (0.34, 1.2, 0.05)], 4), 0.013, 'Rubber', 7)
    p.cano([(0.79, 1.3, -1.1), (0.79, 1.3, 0.55)], 0.022, 'SteelGrayLight', 9)
    for z in (-0.95, 0.4): chanfro(p, 0.765, 1.21, z - 0.02, 0.815, 1.31, z + 0.02, 'SteelGrayDark')
    p.cano([(0.79, 1.3, -0.37), (0.75, 1.27, -0.37)], 0.018, 'BossReserved07', 8)


@cid('ic_latao', 0.37, 0.34, 0.65, 'latão de leite', variantes=2)
def icLatao(p, rng, i):
    cor, esc = (('SteelGrayLight', 'MetalPlate'), ('MetalPlate', 'MetalLight'))[i]
    perfil = [(0.148, 0.0), (0.158, 0.004), (0.158, 0.03), (0.15, 0.04), (0.155, 0.05), (0.157, 0.2), (0.163, 0.205), (0.163, 0.22), (0.157, 0.225), (0.157, 0.37), (0.15, 0.41), (0.128, 0.46), (0.104, 0.495), (0.096, 0.52), (0.096, 0.548), (0.112, 0.555), (0.112, 0.57)]
    torneado(p, perfil, lambda a, k: esc if a in (1, 2, 6, 7) else cor, (0, 0, 0), 'y', 20, (True, True), liso=True)
    torneado(p, [(0.118, 0.565), (0.122, 0.572), (0.122, 0.592), (0.11, 0.6), (0.07, 0.606), (0.055, 0.612), (0.05, 0.63), (0.035, 0.632)], esc, (0, 0, 0), 'y', 20, liso=True)
    p.cano([(-0.045, 0.61, 0), (-0.045, 0.64, 0), (0.045, 0.64, 0), (0.045, 0.61, 0)], 0.008, 'SteelGrayDark', 7, 0.015)
    for s in (-1, 1):
        p.cano([(s * 0.108, 0.49, 0), (s * 0.15, 0.525, 0), (s * 0.175, 0.49, 0), (s * 0.17, 0.42, 0), (s * 0.146, 0.4, 0)], 0.0095, 'SteelGrayDark', 7, 0.02)
        for y in (0.49, 0.405): chanfro(p, min(s * 0.095, s * 0.155) if y > 0.45 else min(s * 0.14, s * 0.158), y - 0.018, -0.025, max(s * 0.1, s * 0.118) if y > 0.45 else max(s * 0.14, s * 0.158), y + 0.018, 0.025, 'SteelGrayDark')
    p.cano([(-0.1, 0.56, 0.06), (-0.11, 0.53, 0.05), (-0.1, 0.5, 0.045)], 0.005, 'SteelGrayDark', 5, em='d')
    torneado(p, [(0.1585, 0.1), (0.1595, 0.103), (0.1595, 0.157), (0.1585, 0.16)], ('HullRed', 'BossReserved07')[i], (0, 0, 0), 'y', 20, (False, False), liso=True)
    texto_curvo(p, 'SÍTIO', 0.13, 0.036, 0.158, 'EyeWhite')


@cid('ic_tanque_leite', 2.20, 1.29, 1.75, 'tanque resfriador de leite em inox com agitador e painel', frente=0.6, centra='')
def icTanqueLeite(p, rng, i):
    c = (-0.09, 0.86, -0.05)
    torneado(p, [(0.02, -1.0), (0.26, -0.985), (0.45, -0.94), (0.555, -0.86), (0.585, -0.78), (0.585, 0.78), (0.555, 0.86), (0.45, 0.94), (0.26, 0.985), (0.02, 1.0)], 'SteelGrayLight', c, 'x', 28, liso=True)
    for x in (-0.78, -0.26, 0.26, 0.78): torneado(p, [(0.584, x - 0.02), (0.594, x - 0.014), (0.594, x + 0.014), (0.584, x + 0.02)], 'MetalPlate', c, 'x', 28, (False, False))
    for x in (-0.72, 0.5):
        p.prisma([(-0.42, 0.3), (0.32, 0.3), (0.5, 0.62), (0.36, 0.44), (0.12, 0.31), (-0.05, 0.285), (-0.22, 0.31), (-0.46, 0.44), (-0.6, 0.62)], 'x', x - 0.035, x + 0.035, 'SteelGrayDark')
        for z in (-0.38, 0.28):
            p.cano([(x, 0.03, z), (x, 0.36, z)], 0.032, 'SteelGrayLight', 10)
            torneado(p, [(0.065, 0), (0.065, 0.015), (0.03, 0.035)], 'DrillIron', (x, 0, z), 'y', 12)
        p.cano([(x, 0.16, -0.38), (x, 0.16, 0.28)], 0.018, 'SteelGrayLight', 8)
    torneado(p, [(0.24, 1.38), (0.24, 1.47), (0.265, 1.475), (0.265, 1.495), (0.2, 1.52), (0.03, 1.545)], 'SteelGrayLight', (-0.6, 0, -0.05), 'y', 20, liso=True)
    chanfro(p, -0.63, 1.46, -0.35, -0.57, 1.5, -0.28, 'DrillIron')
    p.cano([(-0.6, 1.525, 0.02), (-0.6, 1.575, 0.02), (-0.6, 1.575, 0.12), (-0.6, 1.505, 0.14)], 0.011, 'DrillIron', 7, 0.02)
    torneado(p, [(0.13, 1.4), (0.13, 1.45), (0.09, 1.46), (0.09, 1.5)], 'SteelGrayDark', (0.12, 0, -0.05), 'y', 16)
    torneado(p, [(0.095, 1.5), (0.105, 1.52), (0.105, 1.66), (0.08, 1.7), (0.02, 1.72)], 'BossReserved07', (0.12, 0, -0.05), 'y', 16, liso=True)
    for q in range(10): p.caixa((0.12 + math.cos(q * 0.628) * 0.108, 1.59, -0.05 + math.sin(q * 0.628) * 0.108), (0.014, 0.12, 0.006), 'BossReserved07', rot=(-math.degrees(q * 0.628), 0, 0), em='d')
    p.cano([(0.2, 1.52, -0.05), (0.42, 1.54, 0.1), (0.62, 1.4, 0.42), (0.72, 1.24, 0.53)], 0.013, 'Rubber', 6, 0.08)
    p.cano([(0.48, 1.38, -0.05), (0.48, 1.62, -0.05), (0.48, 1.68, -0.12), (0.48, 1.62, -0.22), (0.48, 1.56, -0.22)], 0.03, 'SteelGrayLight', 10, 0.05)
    chanfro(p, 0.52, 0.76, 0.5, 0.92, 1.26, 0.6, 'EyeWhite', 0.014)
    chanfro(p, 0.6, 1.02, 0.595, 0.84, 1.18, 0.612, 'DrillIron')
    p.texto('4°C', (0.72, 1.1, 0.6145), 0.078, 'LightBladeGreen', em='g')
    for q in range(3): botao(p, 0.62 + q * 0.1, 0.92, 0.6, 0.022, ('Red', 'DrillIron', 'PineLight')[q], None)
    p.texto('LEITE', (0.72, 0.83, 0.602), 0.05, 'BossReserved07', em='d')
    for x in (0.6, 0.84): p.cano([(x, 1.0, 0.36), (x, 1.0, 0.505)], 0.018, 'SteelGrayDark', 8)
    p.cano([(-0.12, 0.3, 0.05), (-0.12, 0.2, 0.12), (-0.12, 0.2, 0.42)], 0.042, 'SteelGrayLight', 12, 0.06)
    torneado(p, [(0.055, 0.42), (0.065, 0.425), (0.065, 0.445), (0.055, 0.45), (0.055, 0.5), (0.07, 0.505), (0.07, 0.53), (0.035, 0.53)], 'SteelGrayLight', (-0.12, 0.2, 0), 'z', 14)
    p.cano([(-0.12, 0.24, 0.475), (-0.12, 0.31, 0.475), (-0.02, 0.34, 0.475)], 0.012, 'HullRed', 7, 0.02)
    with p.frame(-0.35, 0.92, 0.532, 0, -6): p.texto('RESFRIADOR 1000 L', (0, 0, 0.012), 0.075, 'BossReserved07', largura=0.9, em='d')
    chanfro(p, 0.93, 0.32, -0.3, 1.08, 0.62, 0.2, 'SteelGrayDark')
    for q in range(6): p.bloco(1.078, 0.36 + q * 0.04, -0.26, 1.09, 0.375 + q * 0.04, 0.16, 'DrillIron', em='d')
    p.cano([(0.9, 0.47, -0.05), (0.8, 0.5, -0.05)], 0.03, 'SteelGrayLight', 8)
    chanfro(p, 0.94, 0, -0.26, 1.06, 0.33, 0.16, 'SteelGrayDark')


@cid('ic_prensa_queijo', 1.44, 0.72, 1.86, 'prensa de queijo com duas colunas de formas', frente=0.6, centra='')
def icPrensaQueijo(p, rng, i):
    chanfro(p, -0.72, 0.64, -0.36, 0.72, 0.69, 0.36, 'EyeWhite', 0.012)
    p.aneis([[(sx * (0.7 - e), y, sz * (0.34 - e)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, e in ((0.688, 0.0), (0.712, 0.004), (0.712, 0.024), (0.694, 0.03))], 'EyeWhite', (False, True))
    for x in (-0.64, 0.64):
        for z in (-0.28, 0.28):
            p.cano([(x, 0.02, z), (x, 0.645, z)], 0.026, 'SteelGrayLight', 10)
            torneado(p, [(0.036, 0), (0.036, 0.02), (0.02, 0.04)], 'DrillIron', (x, 0, z), 'y', 10)
        p.cano([(x, 0.18, -0.28), (x, 0.18, 0.28)], 0.017, 'SteelGrayLight', 8)
        chanfro(p, x - 0.045, 0.7, -0.05, x + 0.045, 1.52, 0.05, 'WoodDark', 0.012)
        chanfro(p, x - 0.07, 0.69, -0.09, x + 0.07, 0.74, 0.09, 'SteelGrayDark')
        for z in (-0.07, 0.07): parafuso(p, (x, 0.74, z), 'y', 0.011, 0.012, 'SteelGrayLight')
    p.cano([(-0.64, 0.18, 0), (0.64, 0.18, 0)], 0.017, 'SteelGrayLight', 8)
    chanfro(p, -0.72, 1.48, -0.075, 0.72, 1.64, 0.075, 'WoodDark', 0.016)
    for x in (-0.3, 0.3):
        for q in range(3):
            y = 0.71 + q * 0.158
            torneado(p, [(0.15, 0), (0.158, 0.006), (0.166, 0.12), (0.176, 0.124), (0.176, 0.142), (0.166, 0.146), (0.15, 0.146)], ('EyeWhite', 'PlasterCream')[q % 2], (x, y, 0), 'y', 22)
            for k in range(11):
                for h in (0.035, 0.08):
                    a = math.tau * (k + 0.5 * (h > 0.05)) / 11
                    if math.sin(a) > -0.3: p.caixa((x + math.cos(a) * 0.1625, y + h, math.sin(a) * 0.1625), (0.013, 0.013, 0.008), 'WolfGray', rot=(90 - math.degrees(a), 0, 0), em='d')
        torneado(p, [(0.152, 1.18), (0.156, 1.186), (0.156, 1.215), (0.15, 1.222), (0.06, 1.225), (0.05, 1.26), (0.03, 1.265)], 'PlankLight', (x, 0, 0), 'y', 20)
        p.cano([(x, 1.25, 0), (x, 1.8, 0)], 0.024, 'SteelGrayLight', 10)
        for k in range(14): torneado(p, [(0.024, 0), (0.03, 0.008), (0.024, 0.016)], 'SteelGrayDark', (x, 1.28 + k * 0.034 if k < 6 else 1.65 + (k - 6) * 0.017, 0), 'y', 10, (False, False), 'd')
        torneado(p, [(0.055, 1.635), (0.055, 1.66), (0.04, 1.67)], 'BrassDark', (x, 0, 0), 'y', 12)
        manopla(p, (x, 1.81, 0), 0.17, 'y', 'HullRed', 0.013, 4, cubo=0.035)
    balde(p, 0, 0, 0.1, 0.16, 0.28, 'SteelGrayLight', agua='CharLace')
    bica(p, (0, 0.64, 0.2), (0, 0.58, 0.12), 0.08, 0.06, 0.03)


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


@cid('ic_cocho', 2.40, 0.80, 0.62, 'cocho de ração do curral', fora=True, variantes=2, centra='')
def icCocho(p, rng, i):
    for x0, x1 in ((-1.16, 1.16),):
        for s in (-1, 1):
            for q in range(2):
                y0, y1 = 0.2 + q * 0.21, 0.2 + (q + 1) * 0.21 - 0.008
                z = lambda y: 0.203 + (y - 0.18) * 0.36
                p.aneis([[(x, y0, s * z(y0)), (x, y1, s * z(y1)), (x, y1 + 0.004, s * (z(y1) + 0.04)), (x, y0 - 0.008, s * (z(y0) + 0.04))] for x in (x0, x1)], ('PlankDark', 'WoodDark', 'DesertVarnish')[(q + (s > 0)) % 3])
            chanfro(p, -1.18, 0.6, s * 0.36 - 0.025, 1.18, 0.62, s * 0.36 + 0.035, 'WoodLight')
        for q in range(3): chanfro(p, x0, 0.17, -0.225 + q * 0.15, x1, 0.21, -0.225 + (q + 1) * 0.15 - 0.006, ('PlankDark', 'WoodDark')[q % 2])
    for x in (-1.15, 1.15): p.prisma([(-0.255, 0.175), (0.255, 0.175), (0.4, 0.6), (-0.4, 0.6)], 'x', x - 0.028, x + 0.028, 'PlankDark')
    for x in (-0.82, 0.82):
        chanfro(p, x - 0.05, 0, -0.38, x + 0.05, 0.09, 0.38, 'WoodDark', 0.012)
        chanfro(p, x - 0.045, 0.08, -0.3, x + 0.045, 0.172, 0.3, 'WoodDark')
        for s in (-1, 1):
            barrote(p, (x, 0.07, s * 0.34), (x, 0.58, s * 0.385), 0.07, 0.045, 'WoodDark')
            for y in (0.26, 0.5): parafuso(p, (x, y, s * (0.375 + (y - 0.26) * 0.09)), 'z', 0.013, 0.012, 'Rust', 'd', s)
    if i: p.aneis([[(sx * w, y, sz * d) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for w, d, y in ((1.12, 0.31, 0.47), (1.12, 0.318, 0.485))], 'AquaShallow')
    else:
        linhas = []
        for q in range(13):
            x = -1.12 + 2.24 * q / 12
            h = 0.09 + 0.05 * math.sin(q * 1.9) + rng.uniform(-0.015, 0.015)
            linhas.append([(x, 0.4, -0.28), (x, 0.42, -0.295), (x, 0.42 + h * 0.8, -0.15), (x, 0.42 + h, 0.0), (x, 0.42 + h * 0.75, 0.15), (x, 0.42, 0.295), (x, 0.4, 0.28)])
        p.aneis(linhas, 'Hay')
        palha(p, lambda: (rng.uniform(-1.05, 1.05), 0.47 + rng.uniform(-0.01, 0.03), rng.uniform(-0.2, 0.2)), 60, rng)


@cid('ic_fardo', 1.14, 0.56, 0.50, 'fardo de feno retangular', fora=True, variantes=2, tampos=[(0.48, -0.5, 0.5, -0.24, 0.24)])
def icFardo(p, rng, i):
    linhas, tons = [], (('Hay', 'HayDark', 'CharCanvas'), ('HayDark', 'DrillPaintDark', 'Hay'))[i]
    contorno = [(-0.215, 0.0), (-0.243, 0.04), (-0.25, 0.23), (-0.243, 0.43), (-0.21, 0.47), (0.0, 0.477), (0.21, 0.47), (0.243, 0.43), (0.25, 0.23), (0.243, 0.04), (0.215, 0.0)]
    def fatia(x, e):
        j = lambda: rng.uniform(-0.004, 0.004)
        linhas.append([(x, y - (e if y > 0.4 else 0) + (j() if y else 0), z - math.copysign(e, z) + (j() if y else 0)) for z, y in contorno])
    n, L = 11, 1.08
    for q in range(n):
        x0, x1 = -L / 2 + L * q / n, -L / 2 + L * (q + 1) / n
        aperta = 0.012 if q in (2, 8) else 0.0
        fatia(x0 + 0.006, 0.013 + aperta)
        fatia(x0 + 0.018, aperta + rng.uniform(0, 0.005))
        fatia(x1 - 0.018, aperta + rng.uniform(0, 0.005))
        fatia(x1 - 0.006, 0.013 + aperta)
    p.aneis(linhas, lambda a, k: tons[1] if a % 4 == 3 else tons[0])
    for q in (2, 8):
        x = -L / 2 + L * (q + 0.5) / n
        p.cano([(x, y, z) for y, z in ((0.007, -0.2), (0.04, -0.239), (0.43, -0.239), (0.468, -0.2), (0.468, 0.2), (0.43, 0.239), (0.04, 0.239), (0.007, 0.2))], 0.009, ('HullRed', 'BossReserved07')[i], 5, fechado=True)
    def onde():
        k = rng.randrange(3)
        if k == 0: return (rng.uniform(-0.46, 0.46), 0.474, rng.uniform(-0.19, 0.19)), (0, 1, 0)
        s = 1 if k == 1 else -1
        return (rng.uniform(-0.46, 0.46), rng.uniform(0.08, 0.4), s * 0.246), (0, 0, s)
    palha(p, onde, 44, rng, 0.085, (tons[1], tons[2], tons[0]))
    for s in (-1, 1): palha(p, lambda: ((s * 0.536, rng.uniform(0.06, 0.42), rng.uniform(-0.2, 0.2)), (s, 0, 0)), 12, rng, 0.07, (tons[1], tons[2]))


@cid('ic_rolo_feno', 1.49, 1.34, 1.52, 'rolo grande de feno', fora=True, variantes=2)
def icRoloFeno(p, rng, i):
    tons = (('Hay', 'HayDark', 'CharCanvas'), ('HayDark', 'DrillPaintDark', 'Hay'))[i]
    cy, n = 0.735, 30
    ruga = [1 + rng.uniform(-0.007, 0.007) for _ in range(n)]
    anel = lambda z, r: [(math.cos(math.tau * k / n) * r * ruga[k], max(0.0, cy + math.sin(math.tau * k / n) * r * ruga[(k * 7) % n]), z) for k in range(n)]
    face = [(0.03, 0.655), (0.13, 0.66), (0.14, 0.645), (0.155, 0.658), (0.27, 0.655), (0.28, 0.64), (0.295, 0.653), (0.41, 0.65), (0.42, 0.635), (0.435, 0.647), (0.56, 0.643), (0.57, 0.628), (0.585, 0.64), (0.68, 0.63), (0.725, 0.6)]
    corpo = [(0.735, 0.55), (0.735, 0.21), (0.728, 0.2), (0.735, 0.19), (0.735, -0.19), (0.728, -0.2), (0.735, -0.21), (0.735, -0.55)]
    perfil = [(-z, r) for r, z in face] + [(-z, r) for r, z in corpo] + [(z, r) for r, z in face[::-1]]
    escuras = {q for q, (z, r) in enumerate(perfil[:-1]) if abs(perfil[q + 1][1] - r) < 0.02 and 0.05 < r < 0.7 or abs(abs(z) - 0.2) < 0.012 and abs(perfil[q + 1][0] - z) < 0.02}
    p.aneis([anel(z, r) for z, r in perfil], lambda a, k: tons[1] if a in escuras else tons[0])
    for q in range(6): p.cano([(math.cos(math.tau * k / n) * 0.738 * ruga[k], cy + math.sin(math.tau * k / n) * 0.734 * ruga[(k * 7) % n], -0.5 + q * 0.2 + 0.012 * math.sin(k)) for k in range(n)], 0.0055, 'EyeWhite', 4, em='d', fechado=True)
    def onde():
        a = rng.uniform(-0.6, math.pi + 0.6)
        return (math.cos(a) * 0.732, cy + math.sin(a) * 0.732, rng.uniform(-0.55, 0.55)), (math.cos(a), math.sin(a), 0)
    palha(p, onde, 36, rng, 0.1, (tons[1], tons[2]))
    for s in (-1, 1):
        def lado():
            a, r = rng.uniform(0, math.tau), rng.uniform(0.1, 0.65)
            return (math.cos(a) * r, cy + math.sin(a) * r, s * 0.647), (0, 0, s)
        palha(p, lado, 26, rng, 0.1, (tons[1], tons[2]))


@cid('ic_arreios', 1.62, 0.32, 1.01, 'arreios, sela e chapéu em ganchos; base a 0,9 m', onde='parede', solido=None)
def icArreios(p, rng, i):
    chanfro(p, -0.8, 0.95, 0, 0.8, 1.07, 0.032, 'WoodDark', 0.01)
    for x in (-0.76, 0.76): parafuso(p, (x, 1.01, 0.032), 'z', 0.012, 0.01, 'Rust')
    for x in (-0.62, -0.32, 0.62): torneado(p, [(0.032, 0), (0.032, 0.01), (0.013, 0.016), (0.013, 0.1), (0.024, 0.11), (0.024, 0.13), (0.01, 0.137)], 'WoodLight', (x, 1.0, 0.03), 'z', 12)
    def tira(pts, w=0.022, e=0.006, cor='Leather'): p.aneis([[q + a for a in base] for q, base in faixaPlana(curvado(pts, 4), w, e)], cor)
    tira([(-0.62, 1.012, 0.1), (-0.66, 0.9, 0.055), (-0.69, 0.66, 0.035), (-0.66, 0.45, 0.035), (-0.6, 0.38, 0.035), (-0.55, 0.45, 0.035), (-0.54, 0.66, 0.035), (-0.58, 0.9, 0.055), (-0.615, 1.012, 0.1)])
    tira([(-0.685, 0.68, 0.045), (-0.61, 0.7, 0.05), (-0.545, 0.68, 0.045)])
    tira([(-0.665, 0.48, 0.045), (-0.605, 0.5, 0.05), (-0.548, 0.48, 0.045)])
    for x, y in ((-0.67, 0.47), (-0.545, 0.47)): p.cano([(x + math.cos(math.tau * q / 12) * 0.026, y + math.sin(math.tau * q / 12) * 0.026, 0.05) for q in range(12)], 0.005, 'SteelGrayLight', 6, fechado=True)
    p.cano([(-0.67, 0.45, 0.05), (-0.605, 0.43, 0.055), (-0.545, 0.45, 0.05)], 0.008, 'SteelGrayLight', 7)
    for x, y in ((-0.69, 0.78), (-0.55, 0.78)): chanfro(p, x - 0.016, y - 0.02, 0.04, x + 0.016, y + 0.02, 0.056, 'Brass', em='d')
    voltas = []
    for q in range(3 * 16 + 1): voltas.append((-0.32 + math.cos(math.tau * q / 16 + 1.6) * (0.105 + 0.006 * (q // 16)), 0.72 + math.sin(math.tau * q / 16 + 1.6) * (0.3 - 0.01 * (q // 16)), 0.048 + 0.02 * (q / 16)))
    cordel(p, voltas, 0.012, suave=1)
    cordel(p, [(-0.44, 0.75, 0.04), (-0.44, 0.76, 0.125), (-0.2, 0.74, 0.125), (-0.2, 0.75, 0.04)], 0.013, suave=3)
    p.cano([(0.12, 0.98, 0.02), (0.12, 0.97, 0.12), (0.12, 0.8, 0.12)], 0.016, 'SteelGrayDark', 8, 0.03)
    barrote(p, (0.12, 0.72, 0.02), (0.12, 0.8, 0.14), 0.03, 0.03, 'WoodLight')
    chanfro(p, -0.1, 0.77, 0.1, 0.34, 0.81, 0.16, 'WoodLight')
    sela = []
    for q in range(13):
        t = -1 + 2 * q / 12
        x = 0.12 + t * 0.235
        cume = 0.845 + 0.07 * abs(t) ** 3 + 0.05 * max(0, -t - 0.55) * 2.0
        larg = 0.105 - 0.03 * abs(t) + 0.02 * (t > 0.2)
        sela.append([(x, cume - 0.14, 0.135 - larg * 0.95), (x, cume - 0.05, 0.135 - larg * 0.72), (x, cume, 0.135 - larg * 0.3), (x, cume + 0.008, 0.135), (x, cume, 0.135 + larg * 0.3), (x, cume - 0.05, 0.135 + larg * 0.72), (x, cume - 0.14, 0.135 + larg * 0.95)])
    p.folha(sela, 'Leather', 0.018)
    p.cano([sela[0][3], (-0.125, 0.99, 0.135), (-0.13, 1.02, 0.135)], [0.028, 0.02, 0.03], 'WoodDark', 10)
    p.folha([[(0.12 + x, y, 0.225 + 0.02 * math.sin((0.8 - y) * 8)) for x in (-w, -w * 0.4, w * 0.4, w)] for y, w in ((0.8, 0.12), (0.66, 0.13), (0.52, 0.11), (0.45, 0.06))], 'DesertVarnish', 0.012)
    p.cano([(0.12 - 0.1, 0.77, 0.238), (0.12 - 0.11, 0.66, 0.254), (0.12 - 0.09, 0.53, 0.252), (0.12, 0.475, 0.24), (0.12 + 0.09, 0.53, 0.252), (0.12 + 0.11, 0.66, 0.254), (0.12 + 0.1, 0.77, 0.238)], 0.003, 'Rope', 4, em='d')
    tira([(0.12, 0.78, 0.245), (0.12, 0.6, 0.262), (0.12, 0.36, 0.245)], 0.03, 0.007, 'WoodDark')
    p.cano([(0.075, 0.24, 0.245), (0.07, 0.3, 0.245), (0.12, 0.37, 0.245), (0.17, 0.3, 0.245), (0.165, 0.24, 0.245)], 0.009, 'SteelGrayLight', 7, 0.03)
    chanfro(p, 0.07, 0.225, 0.215, 0.17, 0.243, 0.275, 'WoodLight')
    with p.frame(0.62, 0.86, 0.035):
        aba = lambda r, z: [(math.cos(math.tau * q / 24) * r * 1.12, math.sin(math.tau * q / 24) * r, z + 0.028 * abs(math.cos(math.tau * q / 24)) ** 2 * (r / 0.18)) for q in range(24)]
        p.aneis([aba(0.1, 0.022), aba(0.165, 0.004), aba(0.17, 0.008), aba(0.165, 0.014), aba(0.095, 0.03), aba(0.088, 0.09), aba(0.078, 0.135), aba(0.05, 0.142), aba(0.012, 0.128)], 'Hay', (True, True), True)
        p.aneis([aba(0.0965, 0.032), aba(0.094, 0.06)], 'HullRed', (False, False), True)


@cid('ic_cafe_monte', 2.41, 1.97, 0.62, 'monte de café secando no terreiro', fora=True, variantes=3, solido=[(-0.7, 0, -0.6, 0.7, 0.4, 0.6)], pegada=(-1.2, 0, -1.0, 1.2, 0.6, 1.0), centra='xyz')
def icCafeMonte(p, rng, i):
    cores = (('DesertVarnish', 'BarkDark'), ('RotFlesh', 'TimberRed'), ('RedRockDark', 'Rust'))[i]
    graos = (('BarkLight', 'BarkDark', 'DesertVarnish'), ('Berry', 'MushroomRed', 'BlossomYellowDark'), ('TimberRed', 'BarkLight', 'RedRockDark'))[i]
    monte(p, 2.34, 1.9, (0.6, 0.5, 0.55)[i], cores, graos, rng, 26, 9, 105, grao=(0.046, 0.032, 0.04), forma=1.15, bolinha=True)


@cid('ic_rodo', 0.88, 0.37, 1.75, 'rodo de café encostado; costas em -z', solido=None, fora=True)
def icRodo(p, rng, i):
    p.cano(curvado([(0, 0.07, 0.15), (0.01, 0.8, 0.01), (0, 1.74, -0.165)], 3), [0.019, 0.017, 0.0165, 0.016, 0.0165, 0.017, 0.018], 'LogLight', 9)
    p.cano([(0, 1.6, -0.138), (0, 1.73, -0.163)], 0.021, 'WoodDark', 9)
    p.aneis([[(x, y, z) for y, z in ((0.0 + e, 0.128), (0.005 + e, 0.166), (0.165 - e, 0.158), (0.165 - e, 0.118))] for x, e in ((-0.44, 0.03), (-0.36, 0.0), (0.36, 0.0), (0.44, 0.03))], 'PlankLight')
    p.bloco(-0.36, 0.0, 0.118, 0.36, 0.028, 0.128, 'Rubber')
    chanfro(p, -0.055, 0.03, 0.155, 0.055, 0.135, 0.185, 'PlankDark')
    for s in (-1, 1):
        p.cano([(s * 0.25, 0.135, 0.15), (0, 0.5, 0.085)], 0.011, 'WoodLight', 7)
        parafuso(p, (s * 0.035, 0.08, 0.185), 'z', 0.009, 0.008)
        parafuso(p, (s * 0.25, 0.12, 0.158), 'z', 0.009, 0.01)
    p.cano([(-0.02, 0.485, 0.072), (0.02, 0.485, 0.072), (0.022, 0.5, 0.1), (-0.022, 0.5, 0.1)], 0.007, 'SteelGrayDark', 5, fechado=True)


@cid('ic_peneiras', 1.25, 0.09, 0.97, 'três peneiras de palha na parede; base a 1 m', onde='parede', solido=None)
def icPeneiras(p, rng, i):
    for x, y, r in ((-0.31, 0.62, 0.305), (0.315, 0.655, 0.305), (0.05, 0.215, 0.2)):
        torneado(p, [(r - 0.022, 0.0), (r, 0.004), (r, 0.075), (r - 0.022, 0.08), (r - 0.022, 0.0)], 'PlankLight', (x, y, 0), 'z', 28, (False, False))
        torneado(p, [(r + 0.0, 0.058), (r + 0.006, 0.062), (r + 0.006, 0.078), (r - 0.026, 0.084)], 'WoodLight', (x, y, 0), 'z', 28, (False, False))
        torneado(p, [(r - 0.02, 0.012), (r - 0.021, 0.02)], ('Hay', 'HayDark', 'CharCanvas')[int(x * 10) % 3], (x, y, 0), 'z', 28)
        n = 9
        for q in range(-n + 1, n):
            u = q * (r - 0.02) / n
            w = math.sqrt(max(0.0, (r - 0.022) ** 2 - u * u))
            if w < 0.03: continue
            z0 = 0.024 if q % 2 else 0.028
            p.bloco(x + u - 0.006, y - w, 0.018, x + u + 0.006, y + w, z0, 'HayDark', em='d')
            p.bloco(x - w, y + u - 0.006, 0.018, x + w, y + u + 0.006, 0.054 - z0, 'KhakiLight', em='d')
        for a in range(8): p.cano([ponto_eixo((x, y, 0.03), 'z', math.tau * a / 8 - 0.03, r + 0.003), ponto_eixo((x, y, 0.086), 'z', math.tau * a / 8, r + 0.003), ponto_eixo((x, y, 0.086), 'z', math.tau * a / 8, r - 0.024)], 0.005, 'Rope', 4, em='d')
        p.cano([(x, y + r - 0.01, 0.01), (x, y + r + 0.005, 0.05), (x, y + r + 0.022, 0.05)], 0.008, 'MetalDark', 6)


@cid('ic_sacas_cafe', 1.94, 1.11, 1.30, 'pilha de sacas de café com carimbo', variantes=2, tampos=[])
def icSacasCafe(p, rng, i):
    n = (5, 3)[i]
    for y in range(n):
        for q in range(2):
            for f in range(2):
                x, z = -0.47 + q * 0.94 + rng.uniform(-0.01, 0.01) + (0.03 if y % 2 else -0.05) * (1 if f else -1) * 0.5, -0.265 + f * 0.53 + rng.uniform(-0.015, 0.015)
                saca(p, (x, 0.124 + y * 0.243 - (0.024 if y == 0 else 0), z), 0.87, 0.285, 0.52, ('Canvas', 'KhakiLight', 'CharCanvas')[(y * 2 + q + f + i) % 3], rng.uniform(-3, 3), seed=y * 7 + q * 3 + f, texto='CAFÉ' if f and (y + q) % 2 == 0 else None)


@cid('ic_beneficiadora', 3.06, 1.66, 3.20, 'máquina antiga de beneficiar café: moega, descascador, ventoinha e peneira, tocada por correias; o café sai na bica da frente', frente=0.8, solido=[(-1.5, 0, -0.62, 1.5, 2.15, 0.62)], pegada=(-1.7, 0, -0.8, 1.7, 2.2, 0.8), centra='')
def icBeneficiadora(p, rng, i):
    verde, esc, ferro = 'PineMid', 'PineDark', 'MetalDark'
    for x in (-1.4, -0.02, 1.4):
        for z in (-0.5, 0.5):
            chanfro(p, x - 0.065, 0.03, z - 0.065, x + 0.065, 2.06, z + 0.065, 'WoodDark', 0.012)
            chanfro(p, x - 0.1, 0, z - 0.1, x + 0.1, 0.045, z + 0.1, ferro)
            for a in (-1, 1): parafuso(p, (x + a * 0.082, 0.045, z + 0.082 * (1 if z > 0 else -1)), 'y', 0.012, 0.012, 'Rust')
    for y, h in ((0.32, 0.12), (1.96, 0.12)):
        for z in (-0.5, 0.5):
            chanfro(p, -1.47, y, z - 0.05, 1.47, y + h, z + 0.05, 'PlankDark', 0.012)
            for x in (-1.4, -0.02, 1.4): parafuso(p, (x, y + h / 2, z + (0.065 if z > 0 else -0.065)), 'z', 0.018, 0.016, 'SteelGrayDark', 'k', 1 if z > 0 else -1)
        for x in (-1.4, -0.02, 1.4): chanfro(p, x - 0.05, y + 0.005, -0.45, x + 0.05, y + h - 0.005, 0.45, 'PlankDark', 0.012)
    for x0, x1 in ((-1.34, -0.09), ): p.aneis([[(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)] for y, z0, z1 in ((0.98, -0.4, 0.4), (1.96, -0.4, 0.4))], verde)
    for s in (-1, 1):
        for q in range(4):
            y = 1.03 + q * 0.23
            chanfro(p, -1.32, y, s * 0.4 - 0.02 if s < 0 else 0.385, -0.11, y + 0.205, s * 0.4 + 0.015 if s < 0 else 0.415, (verde, 'PineLight')[q % 2] if s < 0 else (verde, 'PineMid')[q % 2])
        for x in (-1.33, -0.1): chanfro(p, x - 0.025, 0.98, (0.385 if s > 0 else -0.425), x + 0.025, 1.96, (0.425 if s > 0 else -0.385), 'WoodDark')
    chanfro(p, -1.17, 1.9, 0.545, -0.23, 2.14, 0.575, 'WoodDark')
    p.texto('AURORA', (-0.7, 2.06, 0.579), 0.105, 'Brass', em='d', largura=0.62)
    p.texto('MÁQUINAS DE CAFÉ  1931', (-0.7, 1.945, 0.579), 0.045, 'PlasterCream', em='d', largura=0.66)
    tremonha(p, (-0.7, 2.06, 0), (1.42, 1.1), (0.36, 0.34), 0.78, 0.03, ('PlankDark', 'WoodLight'), 'WoodDark', grao='RotFlesh')
    chanfro(p, -0.93, 1.94, -0.22, -0.47, 2.09, 0.22, esc)
    chanfro(p, -0.9, 2.05, 0.2, -0.5, 2.075, 0.36, 'SteelGrayLight')
    p.cano([(-0.78, 2.062, 0.35), (-0.78, 2.062, 0.42), (-0.62, 2.062, 0.42), (-0.62, 2.062, 0.35)], 0.01, ferro, 6, 0.02)
    p.aneis([[(-1.2, y, -0.36 * f), (-0.22, y, -0.36 * f), (-0.22, y, 0.36 * f), (-1.2, y, 0.36 * f)] if k == 0 else [(-0.98, y, 0.02), (-0.44, y, 0.02), (-0.44, y, 0.36), (-0.98, y, 0.36)] for k, (y, f) in enumerate(((0.99, 1.0), (0.79, 1.0)))], esc)
    bica(p, (-0.71, 0.81, 0.24), (-0.71, 0.6, 0.74), 0.5, 0.32, 0.09)
    for q in range(26):
        t = rng.uniform(0.1, 1.0)
        p.bola((-0.71 + rng.uniform(-0.11, 0.11), 0.832 - 0.21 * t + 0.006, 0.24 + 0.5 * t), (0.014, 0.01, 0.017), ('DesertVarnish', 'BarkLight')[q % 2], 0, em='d')
    cx, cy, rv = 0.72, 1.25, 0.47
    espiral = []
    for q in range(25):
        a = math.tau * q / 24
        espiral.append((cx + math.cos(a) * rv * (0.92 + 0.012 * q * 0.4), cy + math.sin(a) * rv * (0.92 + 0.012 * q * 0.4)))
    for z0, z1, f in ((-0.33, 0.33, 1.0),): p.prisma(espiral[:-1], 'z', z0, z1, verde)
    for z in (-0.33, 0.33):
        for r0 in (1.03,): torneado(p, [(rv * 0.9, -0.018), (rv * 1.02, -0.018), (rv * 1.02, 0.018), (rv * 0.9, 0.018), (rv * 0.9, -0.018)], esc, (cx, cy, z), 'z', 24, (False, False))
        for q in range(12): parafuso(p, tuple(ponto_eixo((cx, cy, z + (0.018 if z > 0 else -0.018)), 'z', math.tau * q / 12, rv * 0.96)), 'z', 0.011, 0.01, 'SteelGrayLight', 'd', 1 if z > 0 else -1)
    torneado(p, [(0.2, 0.0), (0.26, 0.05), (0.27, 0.05), (0.27, 0.0), (0.27, -0.0)], esc, (cx, cy, 0.33), 'z', 20, (False, False))
    torneado(p, [(0.21, 0.0), (0.21, 0.006)], 'DrillIron', (cx, cy, 0.33), 'z', 20, (False, True))
    for q in range(6):
        u = [ponto_eixo((cx, cy, 0.34), 'z', math.tau * q / 6 + d, r) for d, r in ((0, 0.05), (0.18, 0.19), (0.5, 0.185), (0.45, 0.05))]
        p.aneis([[w + Vector((0, 0, h * k)) for w, k in zip(u, (1, 1.6, 0.4, 0.6))] for h in (0.0, 0.016)], 'BrassDark', em='d')
    chanfro(p, cx + 0.12, cy + 0.28, -0.24, cx + 0.62, cy + 0.72, 0.24, verde, 0.014)
    chanfro(p, cx + 0.08, cy + 0.7, -0.28, cx + 0.66, cy + 0.735, 0.28, esc)
    torneado(p, [(0.17, 1.98), (0.17, 2.02), (0.15, 2.03), (0.15, 2.92), (0.17, 2.93), (0.17, 2.96)], 'MetalPlate', (cx + 0.37, 0, -0.02), 'y', 16)
    for y in (2.3, 2.62): torneado(p, [(0.153, y), (0.163, y + 0.01), (0.163, y + 0.03), (0.153, y + 0.04)], 'SteelGrayDark', (cx + 0.37, 0, -0.02), 'y', 16, (False, False))
    for q in range(3): p.cano([(cx + 0.37 + math.cos(q * 2.1) * 0.14, 2.94, -0.02 + math.sin(q * 2.1) * 0.14), (cx + 0.37 + math.cos(q * 2.1) * 0.14, 3.05, -0.02 + math.sin(q * 2.1) * 0.14)], 0.01, ferro, 5)
    torneado(p, [(0.24, 3.03), (0.245, 3.045), (0.13, 3.13), (0.02, 3.19)], 'MetalPlate', (cx + 0.37, 0, -0.02), 'y', 16)
    for s in (-1, 1): p.cano([(cx + 0.37 + s * 0.15, 2.64, -0.02), (cx + 0.37 + s * 0.28, 2.05, -0.02 + (0.48 if s > 0 else -0.48))], 0.01, ferro, 5)
    chanfro(p, 0.12, 0.62, -0.36, 1.32, 0.78, 0.36, 'PlankLight', 0.012)
    chanfro(p, 0.15, 0.775, -0.33, 1.29, 0.79, 0.33, 'SteelGrayDark')
    for q in range(11):
        for k in range(6): p.bloco(0.2 + q * 0.1, 0.788, -0.29 + k * 0.1, 0.25 + q * 0.1, 0.794, -0.24 + k * 0.1, 'DrillIron', em='d')
    for x in (0.2, 1.24):
        for z in (-0.38, 0.38): barrote(p, (x, 0.44, z * 1.08), (x, 0.7, z), 0.05, 0.014, 'PlankLight')
    bica(p, (0.72, 0.62, 0.3), (0.72, 0.47, 0.74), 0.62, 0.3, 0.08)
    chanfro(p, 0.42, 0.72, 0.34, 1.02, 0.86, 0.375, verde)
    for q in range(20):
        t = rng.uniform(0.0, 1.0)
        p.bola((0.72 + rng.uniform(-0.1, 0.1), 0.632 - 0.15 * t, 0.3 + 0.44 * t), (0.014, 0.01, 0.017), ('MossGreen', 'TundraMoss')[q % 2], 0, em='d')
    zc = 0.74
    eixos = ((-1.1, 1.3, 0.27, 0.09), (-0.02, 1.5, 0.33, 0.12), (cx, cy, 0.15, 0.09))
    for x, y, r, sai in eixos:
        eixo_de(p, (x, y, 0), 'z', 0.028, 0.3 if x != -0.02 else -0.72, 0.82, 'SteelGrayLight')
        polia(p, (x, y, zc), r, 0.085, 'HullRed', 'z', 5, 0.028, giro=x)
    polia(p, (-0.02, 1.5, zc - 0.1), 0.19, 0.08, 'HullRed', 'z', 5, 0.028)
    correia(p, (-1.1, 1.3, zc), 0.27, (-0.02, 1.5, zc), 0.33, 0.07, 'Leather', 'z', 0.009)
    correia(p, (-0.02, 1.5, zc - 0.1), 0.19, (cx, cy, zc - 0.1), 0.12, 0.065, 'Leather', 'z', 0.009)
    polia(p, (cx, cy, zc - 0.1), 0.12, 0.08, 'HullRed', 'z', 4, 0.028)
    mancal(p, (-0.02, 1.5, -0.5), 'z', 0.042, ferro, 0.0, 0.13)
    mancal(p, (-0.02, 1.5, 0.5), 'z', 0.042, ferro, 0.0, 0.13)
    torneado(p, [(0.075, 0), (0.075, 0.03), (0.045, 0.045)], ferro, (-1.1, 1.3, 0.41), 'z', 12)
    torneado(p, [(0.09, 0), (0.09, 0.02), (0.045, 0.05)], ferro, (cx, cy, 0.34), 'z', 12)
    polia(p, (-0.02, 1.5, -0.65), 0.3, 0.1, 'HullRed', 'z', 5, 0.028)
    with p.frame(0.72, 0.44, -0.3):
        chanfro(p, -0.24, 0, -0.18, 0.24, 0.035, 0.16, ferro)
        torneado(p, [(0.1, -0.2), (0.13, -0.17), (0.13, 0.13), (0.1, 0.16)], 'BossReserved05', (0, 0.16, 0), 'z', 16)
        for q in range(8): p.caixa((math.cos(q * 0.785) * 0.132, 0.16 + math.sin(q * 0.785) * 0.132, -0.02), (0.014, 0.02, 0.24), 'BossReserved05', rot=(0, 0, math.degrees(q * 0.785)), em='d')
        for x in (-0.1, 0.1): chanfro(p, x - 0.03, 0.02, -0.14, x + 0.03, 0.09, 0.1, 'BossReserved05')
        eixo_de(p, (0, 0.16, 0), 'z', 0.018, -0.39, -0.15)
        polia(p, (0, 0.16, -0.35), 0.075, 0.09, 'HullRed', 'z', 0, 0.02, cubo=0.066)
    correia(p, (-0.02, 1.5, -0.65), 0.3, (0.72, 0.6, -0.65), 0.075, 0.075, 'Leather', 'z', 0.009, n=12)
    for x in (0.44, 1.0): chanfro(p, x - 0.03, 0.38, -0.52, x + 0.03, 0.445, 0.46, 'PlankDark')
    chanfro(p, 1.42, 1.1, 0.1, 1.5, 1.5, 0.4, 'SteelGrayDark')
    for q, cor in enumerate(('PineLight', 'Red')): torneado(p, [(0.032, 0), (0.032, 0.02), (0.02, 0.028)], cor, (1.5, 1.4 - q * 0.13, 0.25), 'x', 12)
    p.cano([(1.46, 1.1, 0.25), (1.46, 0.7, 0.25), (1.46, 0.5, -0.3), (0.96, 0.5, -0.3), (0.82, 0.56, -0.3)], 0.012, 'Rubber', 6, 0.05)


@cid('ic_balanca_saca', 0.81, 0.91, 1.39, 'balança de plataforma com braço de latão e pesos', frente=0.5)
def icBalancaSaca(p, rng, i):
    cor = 'HullRed'
    chanfro(p, -0.38, 0.05, -0.24, 0.38, 0.14, 0.46, cor, 0.018)
    for x in (-0.29, 0.29):
        for z in (-0.17, 0.37):
            torneado(p, [(0.045, -0.02), (0.05, -0.012), (0.05, 0.012), (0.045, 0.02)], 'DrillIron', (x, 0.05, z), 'x', 12)
            chanfro(p, x - 0.035, 0.045, z - 0.03, x + 0.035, 0.085, z + 0.03, 'MetalDark')
    chanfro(p, -0.36, 0.145, -0.2, 0.36, 0.168, 0.44, 'MetalPlateDark')
    for a in range(5):
        for c in range(4): p.caixa((-0.27 + a * 0.135, 0.17, -0.1 + c * 0.145), (0.06, 0.005, 0.014), 'MetalPlate', rot=(45 if (a + c) % 2 else -45, 0, 0), em='d')
    for s in (-1, 1): p.aneis([[(s * 0.11 + x * f, y, -0.34 + z * f) for x, z in ((-0.04, -0.05), (0.04, -0.05), (0.04, 0.05), (-0.04, 0.05))] for y, f in ((0.08, 1.3), (0.3, 1.0), (1.02, 0.8))], cor)
    chanfro(p, -0.17, 0.05, -0.42, 0.17, 0.14, -0.22, cor, 0.014)
    for y in (0.36, 0.72): chanfro(p, -0.11, y, -0.36, 0.11, y + 0.05, -0.32, cor)
    chanfro(p, -0.2, 1.0, -0.4, 0.2, 1.06, -0.28, cor, 0.014)
    for s in (-1, 1): p.aneis([[(s * 0.155 + x, y, -0.34 + z) for x, z in ((-0.018, -0.03 * f), (0.018, -0.03 * f), (0.018, 0.03 * f), (-0.018, 0.03 * f))] for y, f in ((1.05, 1.3), (1.2, 0.8))], cor)
    p.cano([(-0.18, 1.17, -0.34), (0.18, 1.17, -0.34)], 0.014, 'SteelGrayLight', 8)
    chanfro(p, -0.37, 1.15, -0.355, 0.34, 1.19, -0.325, 'Brass')
    for q in range(17): p.bloco(-0.13 + q * 0.026, 1.172, -0.327, -0.127 + q * 0.026, 1.172 + (0.018 if q % 4 == 0 else 0.011), -0.323, 'DrillIron', em='d')
    chanfro(p, 0.09, 1.135, -0.37, 0.15, 1.205, -0.31, 'BrassDark')
    p.cano([(0.12, 1.2, -0.34), (0.12, 1.225, -0.34)], 0.01, 'BrassDark', 8)
    torneado(p, [(0.02, 0), (0.032, 0.015), (0.032, 0.05), (0.02, 0.06)], 'BrassDark', (0.31, 1.17, -0.34), 'x', 12)
    p.cano([(-0.35, 1.15, -0.34), (-0.35, 0.86, -0.34)], 0.007, 'SteelGrayDark', 6)
    p.cano([(-0.35, 1.2, -0.34), (-0.37, 1.18, -0.34), (-0.35, 1.13, -0.34), (-0.33, 1.16, -0.34)], 0.006, 'SteelGrayDark', 5)
    torneado(p, [(0.06, 0.0), (0.066, 0.008), (0.012, 0.014)], 'SteelGrayDark', (-0.35, 0.855, -0.34), 'y', 14)
    for q, r in enumerate((0.058, 0.05, 0.042)): torneado(p, [(r * 0.92, 0), (r, 0.006), (r, 0.026), (r * 0.92, 0.032)], 'DrillIron', (-0.35, 0.868 + q * 0.033, -0.34), 'y', 14)
    for x, y, z, r in ((0.0, 0.77, -0.34, 0.044), (0.28, 0.168, -0.1, 0.05), (0.17, 0.168, -0.13, 0.036)):
        torneado(p, [(r, 0), (r, r * 1.2), (r * 0.35, r * 1.5), (r * 0.35, r * 1.8), (r * 0.6, r * 2.0), (r * 0.6, r * 2.3), (0.004, r * 2.5)], 'Brass', (x, y, z), 'y', 12)
    p.cano([(0, 1.05, -0.34), (0, 1.27, -0.36)], 0.014, cor, 8)
    torneado(p, [(0.105, -0.025), (0.115, -0.015), (0.115, 0.015), (0.105, 0.025), (0.098, 0.018)], 'BrassDark', (0, 1.275, -0.36), 'z', 20)
    torneado(p, [(0.098, 0.015), (0.097, 0.02)], 'EyeWhite', (0, 1.275, -0.36), 'z', 20, (False, True))
    for q in range(12): barrote(p, ponto_eixo((0, 1.275, -0.338), 'z', math.tau * q / 12, 0.075), ponto_eixo((0, 1.275, -0.338), 'z', math.tau * q / 12, 0.09), 0.006, 0.003, 'DrillIron', em='d')
    barrote(p, (0, 1.275, -0.336), (0.04, 1.33, -0.336), 0.009, 0.004, 'HullRed', em='d')


@cid('ic_serra_fita', 3.40, 2.56, 5.17, 'serra de fita de tora com volantes de 1,5 m; tora passa em z pelo lado +x', solido=[(-1.6, 0, -0.7, 0.35, 5.0, 0.7), (0.35, 2.7, -0.4, 1.4, 5.0, 0.4)], pegada=(-1.7, 0, -1.4, 1.7, 5.0, 1.4), fora=True, frente=0.0, centra='')
def icSerraFita(p, rng, i):
    cor, esc, cx, yb, ya, rv = 'PineMid', 'PineDark', 0.32, 1.06, 4.16, 0.76
    chanfro(p, -1.68, 0, -1.2, 1.1, 0.16, 1.2, 'ConcreteDark', 0.03)
    chanfro(p, -1.6, 0.15, -0.62, 1.0, 0.24, 0.62, 'DrillIron', 0.012)
    for x in (-1.5, -0.5, 0.45, 0.9):
        for z in (-0.54, 0.54): parafuso(p, (x, 0.24, z), 'y', 0.032, 0.035, 'Rust', 'k')
    coluna = curvado([Vector((x, y, 0)) for x, y in ((-0.98, 0.2), (-1.1, 1.0), (-1.16, 2.2), (-1.08, 3.4), (-0.72, 4.0), (-0.1, 4.18), (cx + 0.05, 4.18))], 3)
    n = len(coluna)
    larg = [1.05 - 0.42 * min(1, k / (n * 0.35)) for k in range(n)]
    larg = [w if k < n * 0.7 else w - 0.17 * (k / (n - 1) - 0.7) / 0.3 for k, w in enumerate(larg)]
    linhas = []
    for k, q in enumerate(coluna):
        d = (coluna[min(k + 1, n - 1)] - coluna[max(k - 1, 0)]).normalized()
        u = Vector((d.y, -d.x, 0))
        w, e = larg[k] / 2, 0.24 - 0.06 * k / (n - 1)
        linhas.append([tuple(q + u * a * w + Vector((0, 0, b_ * e))) for a, b_ in ((-1, -0.7), (-0.88, -1), (0.88, -1), (1, -0.7), (1, 0.7), (0.88, 1), (-0.88, 1), (-1, 0.7))])
    p.aneis(linhas, cor)
    for s in (-1, 1):
        rec = []
        for k in range(2, n - 6):
            q = coluna[k]
            d = (coluna[k + 1] - coluna[k - 1]).normalized()
            u = Vector((d.y, -d.x, 0))
            w, e = larg[k] / 2 * 0.62, 0.24 - 0.06 * k / (n - 1)
            rec.append([tuple(q + u * a * w + Vector((0, 0, s * (e + h)))) for a, h in ((-1, -0.02), (1, -0.02), (1, 0.014), (-1, 0.014))])
        p.aneis(rec, esc)
    with p.frame(-1.14, 2.55, 0.258): p.texto('GIGANTE', (0, 0, 0.004), 0.15, 'Brass', em='d', largura=0.5)
    for y in (yb, ya):
        c = (cx, y, 0)
        torneado(p, [(rv - 0.1, -0.082), (rv, -0.082), (rv + 0.004, 0), (rv, 0.082), (rv - 0.1, 0.082), (rv - 0.1, -0.082)], 'MetalPlate', c, 'z', 36, (False, False))
        torneado(p, [(0.1, -0.2), (0.15, -0.17), (0.15, 0.17), (0.1, 0.2)], 'MetalDark', c, 'z', 16)
        for q in range(6):
            a = q * math.tau / 6 + 0.3
            u, v = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
            p.aneis([[Vector(c) + u * r + v * s * w + Vector((0, 0, b_ * h)) for s, b_ in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for r, w, h in ((0.12, 0.055, 0.1), (rv * 0.6, 0.035, 0.05), (rv - 0.07, 0.05, 0.07))], 'MetalPlateDark')
        for q in range(8): parafuso(p, tuple(ponto_eixo((cx, y, 0.17), 'z', math.tau * q / 8, 0.12)), 'z', 0.014, 0.012)
        eixo_de(p, c, 'z', 0.06, -0.62 if y == yb else -0.34, 0.26, 'SteelGrayLight')
    for s in (-1, 1): mancal(p, (cx, yb, s * 0.38), 'z', 0.075, 'DrillIron', 0.0, 0.1)
    for s in (-1, 1): p.aneis([[(cx + a * w, yy, s * 0.38 + b_ * 0.09) for a, b_ in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for w, yy in ((0.34, 0.23), (0.2, yb - 0.1))], cor)
    for s in (-1, 1): chanfro(p, cx - 0.12, ya - 0.13, s * 0.25 - 0.05, cx + 0.12, ya + 0.13, s * 0.25 + 0.05, esc, 0.02)
    chanfro(p, cx - 0.5, ya - 0.2, 0.16, cx - 0.1, ya - 0.05, 0.3, cor, 0.014)
    chanfro(p, cx - 0.5, ya - 0.2, -0.3, cx - 0.1, ya - 0.05, -0.16, cor, 0.014)
    lam = rv + 0.006
    caminho = [(cx + math.cos(a) * lam, ya + math.sin(a) * lam) for a in [math.pi * q / 18 for q in range(19)]] + [(cx + math.cos(a) * lam, yb + math.sin(a) * lam) for a in [math.pi + math.pi * q / 18 for q in range(19)]]
    p.laco([[(x , y, -0.075), (x, y, 0.09), ((x - cx) * 1.006 + cx, y + (0.004 if y > ya else -0.004 if y < yb else 0), 0.09), ((x - cx) * 1.006 + cx, y + (0.004 if y > ya else -0.004 if y < yb else 0), -0.075)] for x, y in caminho], 'SteelGrayLight')
    for q in range(38):
        y = yb + (ya - yb) * (q + 0.1) / 38
        p.aneis([[(cx + lam + h, y, 0.088), (cx + lam + h, y + 0.045, 0.125), (cx + lam + h, y + 0.07, 0.088)] for h in (0.0, 0.005)], 'EyeWhite', em='d')
    fora_ = [math.radians(a) for a in range(-8, 189, 14)]
    for r0, r1, z0, z1 in ((0.86, 0.885, -0.2, 0.2), (0.62, 0.885, 0.18, 0.205), (0.62, 0.885, -0.205, -0.18)):
        p.aneis([[(cx + math.cos(a) * r, ya + math.sin(a) * r, z) for r, z in ((r0, z0), (r1, z0), (r1, z1), (r0, z1))] for a in fora_], 'DrillPaint')
    for s in (-1, 1): barrote(p, (cx + s * 0.3, ya + 0.7, 0.19), (cx + s * 0.1, ya + 0.13, 0.24), 0.05, 0.03, 'DrillPaint')
    for y, h in ((2.0, 0.14), (3.1, 0.14)):
        chanfro(p, cx + rv - 0.1, y - h / 2, -0.16, cx + rv + 0.12, y + h / 2, 0.02, 'HullRed', 0.014)
        for s in (-1, 1): torneado(p, [(0.045, -0.05), (0.045, 0.05)], 'SteelGrayLight', (cx + lam + s * 0.05, y, 0.0), 'y', 12)
        barrote(p, (-0.85, y, -0.13), (cx + rv - 0.05, y, -0.1), 0.09, 0.09, 'DrillIron')
    p.cano([(cx + rv + 0.04, 3.1, -0.1), (cx + rv + 0.04, 3.9, -0.1)], 0.025, 'SteelGrayLight', 8)
    chanfro(p, cx + rv + 0.0, 2.02, -0.16, cx + rv + 0.09, 3.12, -0.12, 'HullRed')
    c = motor_eletrico(p, -1.12, 0.24, -0.86, 0.24, 0.42, 'BossReserved05')
    chanfro(p, -1.5, 0.15, -1.16, -0.75, 0.25, -0.6, 'DrillIron')
    eixo_de(p, tuple(c), 'z', 0.03, -0.27, 0.24)
    zp = -0.55
    polia(p, (c.x, c.y, zp), 0.11, 0.12, 'HullRed', 'z', 0, 0.02, cubo=0.1)
    polia(p, (cx, yb, zp), 0.42, 0.12, 'HullRed', 'z', 5, 0.06)
    correia(p, (c.x, c.y, zp), 0.11, (cx, yb, zp), 0.42, 0.1, 'Leather', 'z', 0.011, n=14)
    manopla(p, (cx - 0.3, ya - 0.44, 0.34), 0.2, 'z', 'HullRed', 0.017, 5)
    p.cano([(cx - 0.3, ya - 0.44, 0.1), (cx - 0.3, ya - 0.44, 0.34)], 0.022, 'SteelGrayLight', 8)
    p.cano([(cx - 0.3, ya - 0.5, 0.2), (cx - 0.3, ya - 0.06, 0.2)], 0.026, 'SteelGrayLight', 10)
    chanfro(p, -1.62, 1.3, 0.24, -1.22, 1.95, 0.4, 'SteelGrayDark', 0.014)
    chanfro(p, -1.58, 1.34, 0.395, -1.26, 1.91, 0.412, 'MetalPlate')
    for q, k in enumerate(('Red', 'PineLight', 'BlossomYellow')): torneado(p, [(0.038, 0), (0.038, 0.02), (0.026, 0.032)], k, (-1.5 + q * 0.08 * 0 + (0.16 if q == 1 else 0.08 if q == 2 else 0), (1.76, 1.76, 1.6)[q], 0.412), 'z', 12)
    p.cano([(-1.42, 1.3, 0.32), (-1.42, 0.5, 0.36), (-1.42, 0.26, 0.2), (-1.3, 0.25, -0.5), (-1.12, 0.3, -0.62)], 0.02, 'Rubber', 7, 0.08)
    chanfro(p, 0.55, 0.23, -0.34, 1.05, 0.36, 0.42, 'PlankDark')
    with p.frame(0.75, 0.355, 0.05): monte(p, 0.5, 0.6, 0.16, ('PlankLight', 'DesertSandDark'), ('LogLight', 'PlankLight'), rng, 14, 5, 16, grao=(0.05, 0.01, 0.025))


@cid('ic_trilho_serra', 1.28, 3.00, 0.24, 'trilho do carrinho de tora, 3 m em z', fora=True, solido=[(-0.65, 0, -1.5, 0.65, 0.12, 1.5)], centra='')
def icTrilhoSerra(p, rng, i):
    for q in range(4):
        z, g = -1.2 + q * 0.8, rng.uniform(-1.5, 1.5)
        with p.frame(0, 0, z, g): chanfro(p, -0.63, 0, -0.1, 0.63, 0.12, 0.1, ('WoodDark', 'PlankDark', 'DesertVarnish', 'WoodDark')[q], 0.014)
        for x in (-0.45, 0.45):
            chanfro(p, x - 0.1, 0.115, z - 0.075, x + 0.1, 0.135, z + 0.075, 'Rust')
            for s in (-1, 1):
                p.prisma([(x + s * 0.04, 0.134), (x + s * 0.085, 0.134), (x + s * 0.085, 0.15), (x + s * 0.05, 0.158), (x + s * 0.03, 0.152)], 'z', z - 0.03, z + 0.03, 'DrillIron')
                parafuso(p, (x + s * 0.068, 0.15, z), 'y', 0.012, 0.014, 'Rust')
    for x in (-0.45, 0.45):
        perfil = [(-0.055, 0.13), (0.055, 0.13), (0.055, 0.139), (0.012, 0.15), (0.01, 0.195), (0.03, 0.205), (0.034, 0.23), (0.026, 0.24), (-0.026, 0.24), (-0.034, 0.23), (-0.03, 0.205), (-0.01, 0.195), (-0.012, 0.15), (-0.055, 0.139)]
        p.aneis([[(x + a, y, z) for a, y in perfil] for z in (-1.5, 1.5)], lambda q, k: 'SteelGrayLight' if 5 <= k <= 9 else 'Rust')


@cid('ic_carrinho_tora', 1.42, 4.51, 1.38, 'carrinho da serra com tora presa; anda em z no trilho', fora=True, centra='')
def icCarrinhoTora(p, rng, i):
    for x in (-0.52, 0.52):
        p.aneis([[(x + a, y, z) for a, y in ((-0.055, 0.26), (0.055, 0.26), (0.055, 0.28), (0.015, 0.29), (0.015, 0.39), (0.055, 0.4), (0.055, 0.42), (-0.055, 0.42), (-0.055, 0.4), (-0.015, 0.39), (-0.015, 0.29), (-0.055, 0.28))] for z in (-2.12, 2.12)], 'HullRed')
    for z in (-1.95, -0.65, 0.65, 1.95):
        chanfro(p, -0.69, 0.42, z - 0.07, 0.69, 0.5, z + 0.07, 'MetalPlateDark')
        chanfro(p, -0.69, 0.49, z - 0.085, -0.5, 0.56, z + 0.085, 'DrillIron')
        p.prisma([(-0.67, 0.55), (-0.5, 0.55), (-0.575, 1.3), (-0.67, 1.3)], 'z', z - 0.06, z + 0.06, 'HullRed', encolhe=0.012)
        p.cano([(-0.62, 1.28, z), (-0.62, 1.37, z)], 0.028, 'SteelGrayLight', 9)
        p.prisma([(-0.65, 1.32), (-0.3, 1.33), (-0.16, 1.22), (-0.13, 1.23), (-0.27, 1.37), (-0.65, 1.37)], 'z', z - 0.03, z + 0.03, 'DrillIron')
        for x in (-0.52, 0.52):
            for a in (-0.035, 0.035): parafuso(p, (x + a, 0.5, z), 'y', 0.013, 0.012, 'SteelGrayLight')
        chanfro(p, 0.42, 0.5, z - 0.05, 0.56, 0.6, z + 0.05, 'DrillIron')
        p.prisma([(0.3, 0.49), (0.46, 0.49), (0.46, 0.68), (0.4, 0.68)], 'z', z - 0.035, z + 0.035, 'HullRed')
    for z in (-1.5, 1.5):
        eixo_de(p, (0, 0.2, z), 'x', 0.035, -0.62, 0.62)
        for x in (-0.45, 0.45):
            s = 1 if x > 0 else -1
            torneado(p, [(0.05, -0.05), (0.13, -0.045), (0.13, -0.03), (0.165, -0.03), (0.165, 0.03), (0.2, 0.034), (0.2, 0.05), (0.05, 0.05)] if s < 0 else [(0.05, -0.05), (0.2, -0.05), (0.2, -0.034), (0.165, -0.03), (0.165, 0.03), (0.13, 0.03), (0.13, 0.045), (0.05, 0.05)], 'MetalPlateDark', (x, 0.2, z), 'x', 20)
        for x in (-0.6, 0.6): chanfro(p, x - 0.04, 0.12, z - 0.09, x + 0.04, 0.29, z + 0.09, 'DrillIron')
    lenho(p, (0.0, 0.93, -2.24), (0.02, 0.92, 2.24), 0.41, 'BarkDark', 0.375, 16, seed=7, nos=4, trechos=8, torto=0.02)
    for z in (0.0,):
        eixo_de(p, (-0.57, 0.62, 0), 'z', 0.024, -2.05, 2.12)
        manopla(p, (-0.57, 0.62, 2.14), 0.13, 'z', 'DrillPaint', 0.014, 4)
    for z in (-1.95, -0.65, 0.65, 1.95): engrenagem(p, (-0.57, 0.62, z + 0.1), 0.06, 10, 0.04, 'SteelGrayDark', 'z', raios=0, cubo=0.045)
    p.cano([(0.52, 0.34, -2.12), (0.52, 0.34, -2.21), (0.0, 0.34, -2.21), (-0.52, 0.34, -2.21), (-0.52, 0.34, -2.12)], 0.022, 'SteelGrayDark', 8, 0.05)


@cid('ic_pilha_toras', 3.35, 5.24, 2.12, 'pilha de toras de 5 m com escoras; comprida em z', fora=True, variantes=3)
def icPilhaToras(p, rng, i):
    pilhaToras(p, rng, 3, 4, 5.0, 0.38, (('BarkDark', 'BarkLight'), ('BarkLight', 'TreantBark'), ('BarkGray', 'BarkDark'))[i])
    for s in (-1, 1):
        for z in (-1.7, 1.7):
            lenho(p, (s * 1.6, 0, z), (s * 1.6, 1.4, z), 0.06, 'LogLight', 0.052, 9, seed=int(z * 10 + s) + 50, nos=0, trechos=2)
            p.cano([(s * 1.6 + math.cos(math.tau * q / 10) * 0.066, 1.2, z + math.sin(math.tau * q / 10) * 0.066) for q in range(10)], 0.012, 'SteelGrayDark', 5, fechado=True, em='d')
    for z in (-1.7, 1.7): p.cano(curvado([(-1.6, 1.2, z), (-1.05, 1.62, z), (-0.62, 2.0, z), (0.0, 2.04, z), (0.62, 2.0, z), (1.05, 1.62, z), (1.6, 1.2, z)], 2), 0.012, 'SteelGrayDark', 5, em='d')


@cid('ic_toras_baixas', 2.18, 4.53, 1.38, 'pilha baixa de toras; dá para subir em cima', fora=True, variantes=2)
def icTorasBaixas(p, rng, i):
    pilhaToras(p, rng, 2, 3, 4.3, 0.36, (('BarkDark', 'BarkLight'), ('TreantBark', 'BarkLight'))[i])
    for s in (-1, 1):
        for z in (-1.4, 1.4): p.prisma([(s * 1.06, 0), (s * 0.86, 0), (s * 1.04, 0.17)][::s], 'z', z - 0.09, z + 0.09, 'PlankDark')


@cid('ic_tabuas_pilha', 1.43, 3.40, 1.14, 'pilha de tábuas serradas com calços', fora=True, variantes=3, tampos=[])
def icTabuasPilha(p, rng, i):
    y, n = 0.0, (6, 4, 5)[i]
    for q in range(n):
        for z in (-1.2, 0, 1.2): chanfro(p, -0.7, y, z - 0.045, 0.7, y + 0.07, z + 0.045, ('WoodDark', 'PlankDark')[q % 2])
        y += 0.07
        for k in range(5):
            if q == n - 1 and k == (i * 2) % 5: continue
            d, cor, topo = rng.uniform(-0.09, 0.09), ('PlankLight', 'LogLight', 'WoodLight', 'DuneShadow')[(q * 3 + k + i) % 4], 'LogEnd'
            x = -0.71 + k * 0.287
            chanfro(p, x, y, -1.59 + d, x + 0.268, y + 0.115, 1.59 + d, cor, 0.008)
            for s in (-1, 1):
                p.bloco(x + 0.012, y + 0.012, s * 1.59 + d - 0.0065, x + 0.256, y + 0.103, s * 1.59 + d + 0.0065, topo, em='d')
                for a in (0.09, 0.17): p.bloco(x + a, y + 0.02, s * 1.59 + d - 0.009, x + a + 0.012, y + 0.095, s * 1.59 + d + 0.009, 'LogLight', em='d')
        y += 0.12
    for z in (-0.62, 0.62): p.laco([[(x, yy, z - 0.02), (x, yy, z + 0.02), (x + a * 0.006, yy + b_ * 0.006, z + 0.02), (x + a * 0.006, yy + b_ * 0.006, z - 0.02)] for x, yy, a, b_ in ((-0.713, 0.06, -1, -1), (0.713, 0.06, 1, -1), (0.713, y - 0.0, 1, 1), (-0.713, y - 0.0, -1, 1))], 'SteelGrayDark', em='d')


@cid('ic_esteira', 1.08, 3.00, 1.06, 'módulo de correia transportadora de 3 m em z', fora=True, variantes=2)
def icEsteira(p, rng, i):
    for s in (-1, 1):
        x = s * 0.49
        p.prisma([(x - 0.012, 0.76), (x + 0.012, 0.76), (x + 0.012, 0.96), (x - 0.012, 0.96)], 'z', -1.5, 1.5, 'DrillPaint')
        for y in (0.76, 0.945): chanfro(p, min(x, x - s * 0.05), y, -1.5, max(x, x - s * 0.05), y + 0.018, 1.5, 'DrillPaint')
        for z in (-1.1, 1.1):
            chanfro(p, x - 0.035, 0.02, z - 0.035, x + 0.035, 0.77, z + 0.035, 'SteelGrayDark')
            chanfro(p, x - 0.05 - (0.0 if s > 0 else 0.0), 0, z - 0.08, x + 0.05, 0.025, z + 0.08, 'MetalDark')
            for d in (-0.057, 0.057): parafuso(p, (x, 0.025, z + d), 'y', 0.011, 0.012, 'SteelGrayLight')
            barrote(p, (x, 0.52, z), (x, 0.76, z - math.copysign(0.28, z)), 0.04, 0.02, 'SteelGrayDark')
        chanfro(p, x - 0.02, 0.2, -1.08, x + 0.02, 0.25, 1.08, 'SteelGrayDark')
        for q in range(7):
            z = -1.29 + q * 0.43
            torneado(p, [(0.03, 0), (0.03, 0.01), (0.016, 0.022)] if s > 0 else [(0.016, -0.022), (0.03, -0.01), (0.03, 0)], 'DrillIron', (x + s * 0.012, 0.86, z), 'x', 10, em='d')
    for z in (-1.1, 1.1): chanfro(p, -0.46, 0.38, z - 0.025, 0.46, 0.43, z + 0.025, 'SteelGrayDark')
    for q in range(8):
        z = -1.4 + q * 0.4
        torneado(p, [(0.018, -0.475), (0.018, -0.45), (0.058, -0.448), (0.058, 0.448), (0.018, 0.45), (0.018, 0.475)], 'SteelGrayLight', (0, 0.852, z), 'x', 12)
    for y0, y1 in ((0.909, 0.922),): p.bloco(-0.43, y0, -1.495, 0.43, y1, 1.495, 'DrillIron')
    p.bloco(-0.43, 0.783, -1.495, 0.43, 0.793, 1.495, 'Rubber')
    for q in range(11): p.caixa((0, 0.924, -1.36 + q * 0.272), (0.84, 0.006, 0.02), 'WolfDark', em='d')
    if i:
        for x0, x1, z0, z1, g, c in ((-0.36, -0.12, -1.1, 1.2, 1, 'PlankLight'), (-0.02, 0.26, -0.8, 1.35, -2, 'LogLight'), (-0.3, 0.0, -0.9, 0.9, 4, 'WoodLight')):
            y = 0.925 if c != 'WoodLight' else 0.985
            with p.frame((x0 + x1) / 2, y, (z0 + z1) / 2, g):
                chanfro(p, (x0 - x1) / 2, 0, (z0 - z1) / 2, (x1 - x0) / 2, 0.058, (z1 - z0) / 2, c)
                for s in (-1, 1): p.bloco((x0 - x1) / 2 - 0.004, 0.012, s * (z1 - z0) / 2 * 0.5 - 0.3, (x0 - x1) / 2 + 0.004, 0.046, s * (z1 - z0) / 2 * 0.5 + 0.3, 'BarkLight', em='d')
    else:
        with p.frame(0, 0.908, 0): monte(p, 0.7, 2.5, 0.14, ('PlankLight', 'DesertSandDark'), ('LogLight', 'LogLight', 'BarkLight'), rng, 18, 6, 60, grao=(0.06, 0.012, 0.03), forma=0.9)


@cid('ic_serra_circular', 1.70, 1.40, 1.22, 'serra circular de bancada', frente=0.7, centra='')
def icSerraCircular(p, rng, i):
    y = 0.82
    for x0, x1 in ((-0.85, -0.018), (0.018, 0.85)): chanfro(p, x0, y, -0.7, x1, y + 0.05, 0.7, 'SteelGrayLight', 0.008)
    for z0, z1 in ((-0.7, -0.36), (0.36, 0.7)): p.bloco(-0.03, y + 0.004, z0 + 0.004, 0.03, y + 0.046, z1 - 0.004, 'SteelGrayLight')
    for x in (-0.55, 0.3): p.bloco(x - 0.012, y + 0.049, -0.66, x + 0.012, y + 0.0565, 0.66, 'SteelGrayDark', em='d')
    p.aneis([[(sx * w, yy, sz * d) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for w, d, yy in ((0.62, 0.5, 0.12), (0.52, 0.42, y + 0.01))], 'PaintGreen')
    for s in (-1, 1):
        for d in (-1, 1): torneado(p, [(0.07, 0), (0.07, 0.03), (0.03, 0.045), (0.03, 0.13)], 'DrillIron', (s * 0.56, 0, d * 0.44), 'y', 12)
    p.aneis([[(sx * w, yy, zz) for sx, yy in ((-1, 0.24), (1, 0.24), (1, 0.62), (-1, 0.62))] for w, zz in ((0.3, 0.458), (0.29, 0.5), (0.27, 0.508))], 'MossGreen')
    for x in (-0.25, 0.25):
        for yy in (0.29, 0.57): parafuso(p, (x, yy, 0.504), 'z', 0.011, 0.01, 'SteelGrayLight')
    p.texto('SERRA 12', (0, 0.43, 0.511), 0.07, 'EyeWhite', em='d')
    cx, cy, r = 0.0, 0.86, 0.3
    coroa_de_corte(p, (cx, cy, 0.0), r, 36, 0.008, 'SteelGrayLight')
    for s in (-1, 1): torneado(p, [(0.05, 0), (0.045, 0.006)] if s > 0 else [(0.045, -0.006), (0.05, 0)], 'SteelGrayDark', (s * 0.004, cy + 0.02, 0.0), 'x', 14)
    arco = [(math.cos(math.radians(a)) * 0.35, cy + 0.02 + math.sin(math.radians(a)) * 0.33) for a in range(18, 163, 12)]
    corpo = arco + [(-0.37, cy + 0.06), (-0.3, cy + 0.05), (-0.27, cy + 0.17), (0.0, cy + 0.2), (0.27, cy + 0.17)]
    for x in (-0.036, 0.016): p.prisma([(z, yy) for z, yy in corpo], 'x', x, x + 0.02, 'DrillPaint')
    p.aneis([[(-0.036, yy, z), (0.036, yy, z), (0.036, yy + 0.014, z), (-0.036, yy + 0.014, z)] for z, yy in arco], 'DrillPaint')
    p.cano([(0, cy + 0.05, -0.42), (0, cy + 0.3, -0.44), (0, cy + 0.33, -0.4), (0, cy + 0.33, -0.1)], 0.016, 'SteelGrayDark', 8, 0.05)
    p.prisma([(-0.42, y + 0.05), (-0.31, y + 0.05), (-0.33, y + 0.26), (-0.37, y + 0.28)], 'x', -0.004, 0.004, 'SteelGrayDark')
    chanfro(p, 0.38, y + 0.052, -0.62, 0.43, y + 0.14, 0.6, 'DrillIron')
    chanfro(p, 0.35, y + 0.05, 0.56, 0.6, y + 0.1, 0.72 - 0.02, 'DrillIron')
    p.cano([(0.5, y + 0.09, 0.63), (0.5, y + 0.19, 0.68)], 0.012, 'SteelGrayLight', 7)
    p.bola((0.5, y + 0.2, 0.685), 0.026, 'HullRed', 0)
    chanfro(p, -0.46, y + 0.051, -0.05, -0.12, y + 0.095, 0.64, 'PlankLight')
    chanfro(p, -0.78, y + 0.051, -0.5, -0.62, y + 0.075, 0.3, 'WoodLight')
    chanfro(p, -0.78, y + 0.075, -0.42, -0.6, y + 0.1, 0.35, 'PlankLight')
    c = (0.36, 0.42, -0.0)
    manopla(p, (-0.44, 0.58, 0.56), 0.11, 'z', 'DrillIron', 0.012, 4)
    p.cano([(-0.44, 0.58, 0.44), (-0.44, 0.58, 0.56)], 0.016, 'SteelGrayLight', 8)
    p.cano([(-0.36, 0.52, 0.565), (-0.36, 0.52, 0.625)], 0.013, 'HullRed', 8)
    chanfro(p, 0.36, 0.6, 0.42, 0.5, 0.78, 0.5, 'SteelGrayDark')
    for yy, cor in ((0.73, 'PineLight'), (0.65, 'Red')): torneado(p, [(0.026, 0), (0.026, 0.016), (0.018, 0.022)], cor, (0.43, yy, 0.5), 'z', 12)
    monte(p, 0.8, 0.36, 0.12, ('PlankLight', 'DesertSandDark'), ('LogLight', 'PlankLight'), rng, 14, 5, 20, grao=(0.04, 0.008, 0.02))
    for q in range(12): p.caixa((rng.uniform(-0.3, 0.3), y + 0.053, rng.uniform(-0.6, -0.35)), (0.04, 0.006, 0.02), ('PlankLight', 'LogLight')[q % 2], rot=(rng.uniform(0, 180), 0, 0), em='d')


@cid('ic_serragem', 2.16, 1.84, 0.60, 'monte de serragem com pá', fora=True, variantes=2, solido=[(-0.6, 0, -0.5, 0.6, 0.35, 0.5)], pegada=(-1.1, 0, -0.9, 1.1, 0.55, 0.9), centra='xyz')
def icSerragem(p, rng, i):
    monte(p, 2.1, 1.78, (0.58, 0.45)[i], (('PlankLight', 'DesertSandDark'), ('DesertSandDark', 'PlankLight'))[i], ('LogLight', 'PlankLight', 'WoodLight', 'DuneShadow'), rng, 24, 8, 70, grao=(0.07, 0.008, 0.03), forma=1.15)


@cid('ic_guincho', 2.21, 8.26, 4.98, 'guincho de toras: mastro com lança para +z e tora pendurada', fora=True, solido=[(-0.9, 0, -1.4, 0.9, 0.5, 0.9), (-0.25, 0.5, -0.25, 0.25, 4.6, 0.25), (-0.5, 0.5, -1.3, 0.5, 1.4, -0.5)], pegada=(-1.0, 0, -1.5, 1.0, 4.6, 1.0), frente=0.0, centra='')
def icGuincho(p, rng, i):
    cor, esc = 'DrillPaint', 'DrillIron'
    chanfro(p, -0.95, 0, -1.45, 0.95, 0.42, 0.95, 'ConcreteDark', 0.04)
    chanfro(p, -0.42, 0.41, -0.42, 0.42, 0.47, 0.42, esc)
    for x in (-0.34, 0.34):
        for z in (-0.34, 0.34): parafuso(p, (x, 0.47, z), 'y', 0.034, 0.05, 'Rust', 'k')
    torneado(p, [(0.24, 0.46), (0.24, 0.56), (0.19, 0.6), (0.17, 2.4), (0.15, 4.62), (0.19, 4.64), (0.19, 4.74), (0.09, 4.8), (0.05, 4.9)], cor, (0, 0, 0), 'y', 18)
    for q in range(4):
        with p.frame(0, 0.47, 0, 45 + q * 90): p.prisma([(0.15, 0), (0.4, 0), (0.18, 0.55), (0.15, 0.55)], 'z', -0.014, 0.014, cor)
    for s in (-1, 1):
        p.cano([(s * 0.78, 0.45, -1.2 + 0.3), (s * 0.1, 3.3, -0.06)], 0.05, cor, 10)
        chanfro(p, s * 0.78 - 0.1, 0.41, -1.0, s * 0.78 + 0.1, 0.45, -0.8, esc)
    pe, pt = Vector((0, 1.75, 0.16)), Vector((0, 4.82, 3.68))
    d = (pt - pe).normalized()
    n = d.cross(Vector((1, 0, 0))).normalized()
    if n.y < 0: n = -n
    L = (pt - pe).length
    base = [(-0.13, -0.12), (0.13, -0.12), (0.13, 0.12), (-0.13, 0.12)]
    f = lambda t: 0.55 + 0.45 * math.sin(math.pi * min(1, t * 0.9 + 0.1))
    q_ = lambda t, a, b_: pe + d * L * t + Vector((a * f(t), 0, 0)) + n * b_ * f(t)
    for a, b_ in base: p.cano([q_(t, a, b_) for t in (0, 0.25, 0.5, 0.75, 1.0)], 0.028, cor, 8)
    m = 11
    for k in range(m):
        t0, t1 = k / m, (k + 1) / m
        for (a0, b0), (a1, b1) in zip(base, base[1:] + base[:1]):
            u, v = ((a0, b0), (a1, b1)) if k % 2 else ((a1, b1), (a0, b0))
            p.cano([q_(t0, *u), q_(t1, *v)], 0.013, cor, 6, em='k', tampas=(False, False))
            p.cano([q_(t0, a0, b0), q_(t0, a1, b1)], 0.013, cor, 6, em='d', tampas=(False, False))
    for s in (-1, 1): chanfro(p, s * 0.13 - 0.02, 1.62, 0.1, s * 0.13 + 0.02, 1.86, 0.26, esc)
    chanfro(p, -0.2, 1.6, -0.2, 0.2, 1.72, 0.2, cor, 0.015)
    p.cano([(-0.19, 1.75, 0.17), (0.19, 1.75, 0.17)], 0.03, 'SteelGrayLight', 10)
    def roldana(o, r, esp=0.05):
        torneado(p, [(r * 0.3, -esp * 0.5), (r, -esp * 0.5), (r * 0.8, 0), (r, esp * 0.5), (r * 0.3, esp * 0.5)], 'HullRed', tuple(o), 'x', 18)
        for s in (-1, 1): p.aneis([[o + Vector((s * (esp * 0.5 + h), math.sin(a) * r * 0.62, math.cos(a) * r * 0.62)) for a in [math.tau * k / 10 for k in range(10)]] for h in (0.004, 0.016)], esc)
        p.cano([o - Vector((esp * 0.5 + 0.03, 0, 0)), o + Vector((esp * 0.5 + 0.03, 0, 0))], r * 0.16, 'SteelGrayLight', 8)
    ponta, cume = pt + d * 0.02, Vector((0, 4.86, 0.0))
    roldana(ponta, 0.15)
    roldana(cume, 0.12)
    for s in (-1, 1): p.cano([cume + Vector((s * 0.05, 0.02, 0)), q_(0.97, s * 0.13, 0.12)], 0.013, 'SteelGrayDark', 6)
    tb = Vector((0, 1.02, -0.86))
    for s in (-1, 1): p.prisma([(-1.2, 0.42), (-0.52, 0.42), (-0.72, 1.2), (-1.0, 1.2)], 'x', s * 0.42 - 0.03, s * 0.42 + 0.03, cor, encolhe=0.008)
    torneado(p, [(0.05, -0.56), (0.05, -0.36), (0.33, -0.355), (0.33, -0.32), (0.2, -0.315), (0.2, 0.315), (0.33, 0.32), (0.33, 0.355), (0.05, 0.36), (0.05, 0.56)], 'HullRed', tuple(tb), 'x', 24)
    for q in range(12): torneado(p, [(0.22, -0.312 + q * 0.052), (0.238, -0.286 + q * 0.052), (0.22, -0.26 + q * 0.052)], ('SteelGrayDark', 'MetalPlate')[q % 2], tuple(tb), 'x', 20, (False, False), em='d')
    engrenagem(p, (0.52, tb.y, tb.z), 0.3, 28, 0.05, esc, 'x', raios=5)
    engrenagem(p, (0.52, tb.y - 0.335, tb.z - 0.13), 0.075, 9, 0.05, 'SteelGrayDark', 'x', raios=0, cubo=0.06)
    p.cano([(0.36, tb.y - 0.335, tb.z - 0.13), (0.66, tb.y - 0.335, tb.z - 0.13), (0.68, tb.y - 0.2, tb.z - 0.38), (0.84, tb.y - 0.2, tb.z - 0.38)], 0.02, 'SteelGrayLight', 8, 0.02)
    p.cano([(0.75, tb.y - 0.2, tb.z - 0.38), (0.87, tb.y - 0.2, tb.z - 0.38)], 0.028, 'WoodLight', 9)
    sai = tb + Vector((0, 0.18, 0.15))
    p.cano([sai, cume + Vector((0, 0.03, -0.11))], 0.013, 'SteelGrayDark', 6)
    p.cano([cume + Vector((0, 0.115, 0.02)), ponta + Vector((0, 0.145, -0.03))], 0.013, 'SteelGrayDark', 6)
    z = ponta.z + 0.12
    p.cano([(0, ponta.y + 0.03, z), (0, 3.62, z)], 0.013, 'SteelGrayDark', 6)
    torneado(p, [(0.05, 3.42), (0.11, 3.46), (0.13, 3.54), (0.08, 3.62), (0.02, 3.66)], 'HullRed', (0, 0, z), 'y', 14, liso=True)
    p.cano(curvado([(0, 3.43, z), (0, 3.34, z), (0, 3.25, z + 0.07), (0, 3.17, z), (0, 3.22, z - 0.09), (0, 3.28, z - 0.08)], 3), [0.03] * 10 + [0.024, 0.02, 0.016, 0.014, 0.012, 0.01], esc, 9)
    p.cano([(math.cos(math.tau * k / 12) * 0.05, 3.15 + math.sin(math.tau * k / 12) * 0.05, z) for k in range(12)], 0.013, 'SteelGrayLight', 7, fechado=True)
    for s in (-1, 1):
        corrente(p, [(s * 0.03, 3.12, z), (s * 0.66, 2.78, z)], 0.075, 0.012, 'SteelGrayDark', 'k', 1)
        p.cano([(s * 0.68, 2.5 + math.sin(math.tau * k / 14) * 0.285, z + math.cos(math.tau * k / 14) * 0.285) for k in range(14)], 0.016, 'SteelGrayDark', 6, fechado=True)
    lenho(p, (-1.08, 2.5, z), (1.08, 2.51, z), 0.27, 'BarkDark', 0.25, 14, seed=3, nos=3, trechos=5, torto=0.01)


@cid('ic_caminhao_toras', 2.70, 8.40, 3.36, 'caminhão carregado de toras; cabine para +z', fora=True, solido=[(-1.2, 0, 1.9, 1.2, 2.5, 4.1), (-1.25, 0, -4.1, 1.25, 3.0, 1.75)], frente=0.0, centra='')
def icCaminhaoToras(p, rng, i):
    azul, barraP = 'BossReserved07', 'PlasterCream'
    for s in (-1, 1):
        p.aneis([[(s * 0.42 + a, y, z) for a, y in ((-0.05, 0.7), (0.05, 0.7), (0.05, 0.91), (-0.05, 0.91))] for z in (-4.05, 3.75)], 'DrillIron')
        for z in (-3.05, -1.95):
            for x in (0.86, 1.1): pneu(p, s * x, 0.5, z, 0.485, 0.22, s if x > 1 else -s, 'EyeWhite', x < 1)
        pneu(p, s * 1.04, 0.5, 2.92, 0.485, 0.26, s)
        for z, w in ((-2.5, 1.15), ):
            p.aneis([[(s * 0.62, y, zz), (s * 1.23, y, zz), (s * 1.23, y + 0.025, zz), (s * 0.62, y + 0.025, zz)] for zz, y in ((-3.72, 0.62), (-3.6, 0.98), (-3.3, 1.04), (-1.7, 1.04), (-1.4, 0.98), (-1.28, 0.62))], 'DrillSteelDark')
        chanfro(p, s * 0.98 - 0.22, 0.45, 0.1, s * 0.98 + 0.22, 0.86, 1.2, ('SteelGrayDark', 'MetalPlate')[s > 0], 0.03)
        for z in (0.35, 0.95): chanfro(p, s * 0.98 - 0.23, 0.44, z - 0.03, s * 0.98 + 0.23, 0.87, z + 0.03, 'DrillIron')
        p.bloco(s * 0.98 - 0.24, 0.12, -3.85, s * 0.98 + 0.24, 0.98, -3.82, 'Rubber')
        chanfro(p, s * 0.9 - 0.12, 0.78, -4.13, s * 0.9 + 0.12, 0.9, -4.04, 'Red')
    chanfro(p, -1.1, 0.8, -4.09, 1.1, 0.97, -4.03, 'DrillIron')
    for z in (-3.05, -1.95, 2.92): eixo_de(p, (0, 0.5, z), 'x', 0.07, -0.95, 0.95, 'DrillIron')
    for z in (-3.05, -1.95): p.bola((0, 0.5, z), 0.2, 'DrillIron', 1)
    p.cano([(0, 0.55, 2.0), (0, 0.5, -1.8)], 0.05, 'SteelGrayDark', 10)
    corpo = lambda w, off=0.0: [(1.95, 0.72 - off), (2.36, 0.72 - off), (2.42, 1.0), (2.6, 1.16), (2.92, 1.22), (3.24, 1.16), (3.42, 1.0), (3.48, 0.72 - off), (4.02 + off, 0.76), (4.06 + off, 1.4), (3.92 + off, 1.56), (3.42, 1.66 + off), (3.12, 2.5), (3.0, 2.58 + off), (2.05, 2.58 + off), (1.95 - off, 2.5)]
    p.aneis([[(x, y, z) for z, y in ([(a + (0.03 if b_ > 2 else 0) * (abs(x) > 1.13), b_ - (0.03 if b_ > 2 else 0) * (abs(x) > 1.13)) for a, b_ in corpo(0)])] for x in (-1.16, -1.1, 1.1, 1.16)], azul)
    for s in (-1, 1):
        for a, b_ in (((1.97, 1.02), (2.4, 1.14)), ((3.46, 1.02), (4.05, 1.14))): p.bloco(s * 1.165 - 0.004, a[1], a[0], s * 1.165 + 0.004, b_[1], b_[0], barraP, em='d')
        arcoP = [(2.92 + math.cos(math.radians(a)) * 0.6, 0.62 + math.sin(math.radians(a)) * 0.62) for a in range(8, 173, 15)]
        p.aneis([[(s * 1.1, y, z), (s * 1.24, y - 0.01, z), (s * 1.24, y + 0.025, z), (s * 1.1, y + 0.03, z)] for z, y in arcoP], azul)
        jan = [(2.14, 1.7), (3.28, 1.7), (3.03, 2.42), (2.14, 2.42)]
        cen = (sum(z for z, _ in jan) / 4, sum(y for _, y in jan) / 4)
        p.aneis([[(s * x, cen[1] + (y - cen[1]) * f, cen[0] + (z - cen[0]) * f) for z, y in jan] for x, f in ((1.15, 1.06), (1.18, 1.06), (1.18, 1.0), (1.166, 0.97))], 'DrillIron', (True, False))
        p.aneis([[(s * x, cen[1] + (y - cen[1]) * 0.99, cen[0] + (z - cen[0]) * 0.99) for z, y in jan] for x in (1.156, 1.17)], 'VisorGlass')
        for z in (2.08, 3.36): p.cano([(s * 1.162, 0.98 if z < 3 else 1.1, z), (s * 1.162, 1.62, z)], 0.006, 'DrillIron', 4, em='d')
        p.cano([(s * 1.16, 1.42, 2.2), (s * 1.195, 1.42, 2.2), (s * 1.195, 1.42, 2.36), (s * 1.16, 1.42, 2.36)], 0.012, 'SteelGrayLight', 7, 0.01)
        p.cano([(s * 1.14, 1.72, 3.36), (s * 1.27, 1.78, 3.42), (s * 1.27, 2.06, 3.42), (s * 1.14, 2.12, 3.24)], 0.013, 'DrillIron', 7, 0.04)
        chanfro(p, s * 1.27 - 0.075, 1.72, 3.4, s * 1.27 + 0.075, 2.1, 3.45, 'DrillIron', 0.012)
        p.bloco(s * 1.27 - 0.06, 1.74, 3.396, s * 1.27 + 0.06, 2.08, 3.4, 'VisorShine')
        torneado(p, [(0.15, 0), (0.17, 0.01), (0.17, 0.035), (0.145, 0.045), (0.14, 0.025)], 'SteelGrayLight', (s * 0.83, 1.2, 4.04), 'z', 18)
        torneado(p, [(0.142, 0.02), (0.1, 0.045), (0.005, 0.055)], 'EyeWhite', (s * 0.83, 1.2, 4.04), 'z', 18, (False, True), liso=True)
        torneado(p, [(0.055, 0), (0.055, 0.03), (0.03, 0.04)], 'JumpOrange', (s * 1.05, 1.42, 4.02), 'z', 12)
        chanfro(p, s * 1.05 - 0.13, 0.3, 2.02, s * 1.05 + 0.13, 0.34, 2.34, 'SteelGrayDark')
        for z in (2.05, 2.31): p.cano([(s * 1.0, 0.33, z), (s * 0.96, 0.74, z)], 0.014, 'SteelGrayDark', 7)
    g = math.degrees(math.atan2(0.3, 0.84))
    with p.frame(0, 2.08, 3.275, 0, -g):
        chanfro(p, -1.03, -0.4, -0.02, 1.03, 0.4, 0.022, 'DrillIron', 0.012)
        chanfro(p, -0.99, -0.36, 0.0, 0.99, 0.36, 0.03, 'VisorGlass', 0.01)
        for x in (-0.55, 0.35): p.cano([(x, -0.37, 0.04), (x + 0.32, 0.02, 0.04)], 0.008, 'DrillIron', 6)
        for x in (-0.5, 0.1): p.prisma([(x, -0.33), (x + 0.12, -0.33), (x + 0.34, 0.33), (x + 0.22, 0.33)], 'z', 0.029, 0.035, 'VisorShine', em='d')
    chanfro(p, -0.62, 0.92, 4.02, 0.62, 1.42, 4.08, 'DrillIron', 0.012)
    for q in range(6): chanfro(p, -0.58, 0.955 + q * 0.075, 4.05, 0.58, 0.985 + q * 0.075, 4.105, 'SteelGrayLight')
    chanfro(p, -1.22, 0.52, 4.0, 1.22, 0.76, 4.19, 'SteelGrayLight', 0.03)
    chanfro(p, -0.26, 0.56, 4.185, 0.26, 0.7, 4.198, 'EyeWhite')
    p.texto('ILH 1987', (0, 0.63, 4.2), 0.085, 'DrillIron', em='d')
    for s in (-1, 1): torneado(p, [(0.03, 2.58), (0.05, 2.6), (0.05, 2.66), (0.03, 2.69)], 'BlossomYellowDark', (s * 0.8, 0, 2.9), 'y', 10, liso=True)
    p.cano([(0.95, 0.8, 1.86), (0.95, 2.72, 1.86), (0.95, 2.8, 1.78)], 0.045, 'SteelGrayLight', 12, 0.05)
    torneado(p, [(0.075, 1.1), (0.075, 1.9)], 'MetalPlate', (0.95, 0, 1.86), 'y', 14)
    for q in range(6): chanfro(p, -1.2 + q * 0.4 + 0.004, 0.96, -4.1, -1.2 + (q + 1) * 0.4 - 0.004, 1.03, 1.72, ('PlankDark', 'WoodDark')[q % 2], 0.008)
    for z in (-3.7, -2.5, -1.3, -0.1, 1.1): chanfro(p, -1.16, 0.9, z - 0.05, 1.16, 0.965, z + 0.05, 'DrillIron')
    for z in (-3.6, -1.2, 1.2):
        for s in (-1, 1):
            chanfro(p, s * 1.2 - 0.045, 0.9, z - 0.055, s * 1.2 + 0.045, 2.62, z + 0.055, 'HullRed', 0.014)
            chanfro(p, s * 1.2 - 0.06, 0.88, z - 0.09, s * 1.2 + 0.06, 1.1, z + 0.09, 'DrillIron')
    chanfro(p, -1.2, 1.02, 1.62, 1.2, 1.1, 1.72, 'HullRed')
    for x in (-1.0, -0.5, 0, 0.5, 1.0): chanfro(p, x - 0.04, 1.02, 1.64, x + 0.04, 2.66, 1.7, 'HullRed')
    for y in (1.9, 2.62): chanfro(p, -1.2, y, 1.63, 1.2, y + 0.07, 1.71, 'HullRed')
    for q, n in enumerate((3, 3, 2, 1)):
        for k in range(n):
            r, x = (0.36, 0.36, 0.33, 0.3)[q], (k - (n - 1) / 2) * (0.76 if q else 0.77)
            lenho(p, (x, 1.4 + q * 0.535 - (0.0, 0.02, 0.0, 0.05)[q], -4.0 + rng.uniform(-0.12, 0.12)), (x, 1.4 + q * 0.535 - (0.0, 0.02, 0.0, 0.05)[q], 1.5 + rng.uniform(-0.12, 0.08)), r, ('BarkDark', 'BarkLight')[(q + k) % 2], r * 0.94, 12, seed=q * 5 + k, nos=2, trechos=4, torto=0.01)
    for z in (-2.6, 0.2):
        corrente(p, [(-1.18, 1.0, z), (-1.16, 2.28, z), (-0.75, 2.68, z), (-0.28, 3.2, z), (0, 3.3, z), (0.28, 3.2, z), (0.75, 2.68, z), (1.16, 2.28, z), (1.18, 1.0, z)], 0.17, 0.018, 'BlossomYellowDark', 'k', 2)


@cid('ic_vagoneta', 1.44, 3.30, 1.93, 'vagoneta da estufa com tábuas entrelaçadas', fora=True, centra='')
def icVagoneta(p, rng, i):
    for x in (-0.55, 0.55):
        p.aneis([[(x + a, y, z) for a, y in ((-0.05, 0.2), (0.05, 0.2), (0.05, 0.22), (0.014, 0.225), (0.014, 0.31), (0.05, 0.315), (0.05, 0.335), (-0.05, 0.335), (-0.05, 0.315), (-0.014, 0.31), (-0.014, 0.225), (-0.05, 0.22))] for z in (-1.62, 1.62)], 'Rust')
    for z in (-1.55, -0.5, 0.5, 1.55): chanfro(p, -0.54, 0.215, z - 0.04, 0.54, 0.3, z + 0.04, 'MetalPlateDark')
    for z in (-1.1, 1.1):
        eixo_de(p, (0, 0.165, z), 'x', 0.028, -0.66, 0.66)
        for x in (-0.45, 0.45):
            s = 1 if x > 0 else -1
            torneado(p, [(0.04, -0.04), (0.105, -0.04), (0.105, -0.028), (0.135, -0.026), (0.135, 0.022), (0.164, 0.026), (0.164, 0.04), (0.04, 0.045)] if s < 0 else [(0.04, -0.045), (0.164, -0.04), (0.164, -0.026), (0.135, -0.022), (0.135, 0.026), (0.105, 0.028), (0.105, 0.04), (0.04, 0.04)], 'MetalPlateDark', (x, 0.165, z), 'x', 18)
        for x in (-0.6, 0.6): chanfro(p, x - 0.035, 0.1, z - 0.07, x + 0.035, 0.24, z + 0.07, 'DrillIron')
    p.cano([(0, 0.26, 1.58), (0, 0.26, 1.645)], 0.03, 'DrillIron', 8)
    y = 0.335
    for q in range(8):
        for z in (-1.3, 0, 1.3): chanfro(p, -0.71, y, z - 0.035, 0.71, y + 0.068, z + 0.035, ('WoodDark', 'PlankDark')[q % 2])
        for k in range(4):
            d, x = rng.uniform(-0.03, 0.03), -0.71 + k * 0.375
            chanfro(p, x, y + 0.068, -1.6 + d, x + 0.295, y + 0.19, 1.6 + d, ('PlankLight', 'LogLight', 'WoodLight', 'DuneShadow')[(q * 3 + k) % 4], 0.008)
            for s in (-1, 1): p.bloco(x + 0.012, y + 0.08, s * 1.6 + d - 0.0065, x + 0.283, y + 0.178, s * 1.6 + d + 0.0065, 'LogEnd', em='d')
        y += 0.198


@cid('ic_alidade', 1.30, 1.30, 1.24, 'mesa de localizar incêndio: mapa redondo da ilha com mira giratória', tampos=[], frente=0.5, centra='')
def icAlidade(p, rng, i):
    p.aneis([[(sx * w, y, sz * w) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w in ((0, 0.4), (0.06, 0.4), (0.08, 0.36))], 'WoodDark')
    for sx in (-1, 1):
        for sz in (-1, 1): chanfro(p, sx * 0.31 - 0.035, 0.07, sz * 0.31 - 0.035, sx * 0.31 + 0.035, 0.84, sz * 0.31 + 0.035, 'WoodDark')
    for q in range(4):
        with p.frame(0, 0, 0, q * 90):
            chanfro(p, -0.28, 0.08, 0.295, 0.28, 0.83, 0.312, 'PlankDark')
            for x in (-0.14, 0.14): chanfro(p, x - 0.12, 0.14, 0.305, x + 0.12, 0.74, 0.326, ('WoodLight', 'PlankLight')[x > 0])
    p.cano([(0.05, 0.45, 0.325), (0.05, 0.45, 0.35)], 0.012, 'Brass', 8)
    chanfro(p, -0.4, 0.82, -0.4, 0.4, 0.86, 0.4, 'WoodDark', 0.012)
    torneado(p, [(0.6, 0.855), (0.635, 0.865), (0.645, 0.885), (0.645, 0.925), (0.63, 0.945), (0.6, 0.95)], 'PlankDark', (0, 0, 0), 'y', 40, liso=True)
    torneado(p, [(0.585, 0.94), (0.584, 0.955)], 'WaterShallow', (0, 0, 0), 'y', 40, (False, True))
    torneado(p, [(0.45, 0.955), (0.45, 0.9575)], 'AquaShallow', (0, 0, 0), 'y', 40, (False, True))
    costa = lambda k, f: (0.36 * f * (1 + 0.2 * math.sin(k * 1.9) + 0.1 * math.cos(k * 3.1)), 0.34 * f * (1 + 0.16 * math.cos(k * 2.3)))
    for f, y0, y1, cor in ((1.05, 0.957, 0.9605, 'DesertSand'), (0.95, 0.96, 0.966, 'MeadowGrass'), (0.6, 0.965, 0.972, 'GrassMid')): p.aneis([[(math.cos(math.tau * k / 30) * costa(k * 0.6, f)[0], y, math.sin(math.tau * k / 30) * costa(k * 0.6, f)[1]) for k in range(30)] for y in (y0, y1)], cor)
    for x, z, r, h in ((-0.08, 0.05, 0.11, 0.05), (0.1, -0.07, 0.08, 0.035), (-0.02, -0.12, 0.06, 0.028)): torneado(p, [(r, 0.971), (r * 0.6, 0.971 + h * 0.5), (r * 0.25, 0.971 + h * 0.9), (0.006, 0.971 + h)], lambda a, k: ('GrassDark', 'TundraMoss', 'Gravel')[a], (x, 0, z), 'y', 9)
    for x, z in ((0.2, 0.1), (-0.2, -0.1), (0.05, 0.2)):
        chanfro(p, x - 0.012, 0.968, z - 0.012, x + 0.012, 0.985, z + 0.012, 'EyeWhite', em='d')
        p.prisma([(x - 0.016, 0.984), (x + 0.016, 0.984), (x, 0.996)], 'z', z - 0.014, z + 0.014, 'HullRed', em='d')
    for (x0, z0), (x1, z1) in (((0.2, 0.1), (0.05, 0.2)), ((0.05, 0.2), (-0.2, -0.1))): barrote(p, (x0, 0.973, z0), (x1, 0.973, z1), 0.006, 0.004, 'Sand', em='d')
    p.cano([(0.17, 0.97, -0.05), (0.17, 1.03, -0.05)], 0.003, 'SteelGrayLight', 5)
    p.bola((0.17, 1.035, -0.05), 0.012, 'HullRed', 0)
    torneado(p, [(0.59, 0.95), (0.62, 0.955), (0.62, 0.975), (0.59, 0.98), (0.575, 0.975), (0.575, 0.955)], 'Brass', (0, 0, 0), 'y', 40, (False, False))
    for q in range(36):
        a = math.tau * q / 36
        barrote(p, (math.cos(a) * 0.585, 0.98, math.sin(a) * 0.585), (math.cos(a) * (0.605 if q % 3 else 0.614), 0.98, math.sin(a) * (0.605 if q % 3 else 0.614)), 0.006, 0.005, 'DrillIron', em='d')
    with p.frame(0, 0, 0, 14):
        chanfro(p, -0.6, 0.99, -0.02, 0.6, 1.004, 0.02, 'Brass')
        for s in (-1, 1):
            chanfro(p, s * 0.585 - 0.02, 0.965, -0.035, s * 0.585 + 0.02, 1.012, 0.035, 'BrassDark')
            for d in (-0.022, 0.022): p.cano([(s * 0.585, 1.0, d), (s * 0.585, 1.23, d)], 0.006, 'BrassDark', 7)
            p.cano([(s * 0.585, 1.23, -0.022), (s * 0.585, 1.23, 0.022)], 0.0065, 'BrassDark', 7)
            p.cano([(s * 0.585, 1.01, 0), (s * 0.585, 1.23, 0)], 0.002, 'DrillIron', 4)
        torneado(p, [(0.035, 0.985), (0.035, 1.012), (0.015, 1.022)], 'BrassDark', (0, 0, 0), 'y', 14)


@cid('ic_luneta', 0.90, 1.57, 1.67, 'luneta de latão em tripé; aponta para +z', frente=0.0, solido=[(-0.3, 0, -0.3, 0.3, 1.5, 0.3)], pegada=(-0.45, 0, -0.6, 0.45, 1.7, 0.6), centra='')
def icLuneta(p, rng, i):
    for a in (90, 210, 330):
        d = Vector((math.cos(math.radians(a)), 0, math.sin(math.radians(a))))
        l = Vector((-d.z, 0, d.x))
        for s in (-1, 1): p.cano([d * 0.06 + Vector((0, 1.2, 0)) + l * s * 0.03, d * 0.29 + Vector((0, 0.55, 0)) + l * s * 0.022], 0.013, 'WoodLight', 7)
        p.cano([d * 0.26 + Vector((0, 0.64, 0)), d * 0.47 + Vector((0, 0.05, 0))], 0.016, 'WoodDark', 8)
        p.cano([d * 0.467 + Vector((0, 0.055, 0)), d * 0.49], [0.018, 0.005], 'BrassDark', 8)
        p.cano([d * 0.285 + Vector((0, 0.57, 0)), d * 0.27 + Vector((0, 0.61, 0))], 0.036, 'BrassDark', 9)
        p.cano([d * 0.21 + Vector((0, 0.76, 0)), Vector((0, 0.72, 0))], 0.008, 'BrassDark', 6)
    torneado(p, [(0.03, 0.69), (0.035, 0.72), (0.03, 0.75)], 'BrassDark', (0, 0, 0), 'y', 12)
    torneado(p, [(0.075, 1.16), (0.085, 1.18), (0.085, 1.23), (0.05, 1.25), (0.035, 1.3), (0.045, 1.33)], 'BrassDark', (0, 0, 0), 'y', 16, liso=True)
    for s in (-1, 1): p.aneis([[(s * 0.075 + x, y, z) for x, z in ((-0.008, -w), (0.008, -w), (0.008, w), (-0.008, w))] for y, w in ((1.32, 0.03), (1.42, 0.022), (1.48, 0.03))], 'BrassDark')
    chanfro(p, -0.083, 1.31, -0.032, 0.083, 1.335, 0.032, 'BrassDark')
    p.cano([(-0.11, 1.46, 0), (0.11, 1.46, 0)], 0.012, 'BrassDark', 9)
    torneado(p, [(0.03, 0.0), (0.03, 0.025), (0.012, 0.035)], 'Brass', (0.09, 1.46, 0), 'x', 12)
    with p.frame(0, 1.46, 0, 0, -8, 0):
        torneado(p, [(0.02, -0.7), (0.04, -0.7), (0.044, -0.68), (0.03, -0.655), (0.03, -0.6), (0.036, -0.595), (0.036, -0.45), (0.046, -0.445), (0.046, -0.42), (0.043, -0.415), (0.043, -0.2), (0.054, -0.195), (0.054, -0.16), (0.05, -0.155), (0.05, 0.2)], lambda a, k: 'Leather' if a in (6, 9) else 'Brass', (0, 0, 0), 'z', 18, (True, False), liso=True)
        torneado(p, [(0.05, 0.19), (0.064, 0.2), (0.064, 0.23), (0.06, 0.24), (0.064, 0.55), (0.084, 0.6), (0.084, 0.74), (0.08, 0.755), (0.072, 0.755), (0.07, 0.72)], 'Brass', (0, 0, 0), 'z', 18, (False, False), liso=True)
        torneado(p, [(0.0705, 0.72), (0.05, 0.728), (0.004, 0.73)], 'CharLens', (0, 0, 0), 'z', 18, (False, True), liso=True)
        torneado(p, [(0.021, -0.701), (0.02, -0.699)], 'CharLens', (0, 0, 0), 'z', 12)
        for z in (-0.03, 0.04): torneado(p, [(0.05, z - 0.012), (0.057, z - 0.01), (0.057, z + 0.01), (0.05, z + 0.012)], 'BrassDark', (0, 0, 0), 'z', 18, (False, False))
        p.cano([(0, 0.055, -0.25), (0, 0.085, -0.25)], 0.006, 'BrassDark', 6)
        p.cano([(0, 0.055, 0.0), (0, 0.085, 0.0)], 0.006, 'BrassDark', 6)
        p.cano([(0, 0.088, -0.32), (0, 0.088, 0.06)], [0.011, 0.015], 'BrassDark', 9)
        p.cano([(0.05, -0.02, -0.3), (0.075, -0.02, -0.3)], 0.014, 'BrassDark', 9)


@cid('ic_radio_base', 1.10, 0.60, 1.14, 'mesa com rádio de guarda-florestal aceso', frente=0.6, luz=(0.1, 1.05, 0.4), brilho=('TorchGlow', 3.0, 0.6), tampos=[(0.76, 0.2, 0.52, -0.2, 0.25)], centra='')
def icRadioBase(p, rng, i):
    for q in range(4): chanfro(p, -0.55, 0.722, -0.3 + q * 0.15 + 0.0015, 0.55, 0.76, -0.3 + (q + 1) * 0.15 - 0.0015, ('PlankLight', 'WoodLight')[q % 2], 0.007)
    for x in (-0.48, 0.48):
        for z in (-0.23, 0.23): chanfro(p, x - 0.028, 0, z - 0.028, x + 0.028, 0.723, z + 0.028, 'WoodDark')
        chanfro(p, x - 0.018, 0.14, -0.21, x + 0.018, 0.19, 0.21, 'WoodDark')
    for z in (-0.24, 0.23): chanfro(p, -0.46, 0.62, z - 0.014, 0.46, 0.723, z + 0.014, 'PlankDark')
    chanfro(p, -0.18, 0.63, 0.235, 0.18, 0.712, 0.256, 'WoodLight')
    torneado(p, [(0.008, 0), (0.008, 0.01), (0.017, 0.016), (0.012, 0.03)], 'Brass', (0, 0.67, 0.256), 'z', 10)
    chanfro(p, -0.48, 0.16 - 0.02, -0.02, 0.48, 0.18, 0.02, 'WoodDark')
    for s in (-1, 1): chanfro(p, -0.18 + s * 0.25 - 0.03, 0.758, -0.2, -0.18 + s * 0.25 + 0.03, 0.775, 0.06, 'Rubber')
    chanfro(p, -0.49, 0.772, -0.24, 0.13, 1.12, 0.08, 'PineDark', 0.016)
    chanfro(p, -0.47, 0.79, 0.07, 0.11, 1.1, 0.095, 'DrillSteel', 0.01)
    for s in (-1, 1): p.cano([(-0.18 + s * 0.27, 0.84, 0.09), (-0.18 + s * 0.27, 0.84, 0.128), (-0.18 + s * 0.27, 1.05, 0.128), (-0.18 + s * 0.27, 1.05, 0.09)], 0.008, 'SteelGrayLight', 7, 0.012)
    chanfro(p, -0.4, 0.985, 0.085, -0.13, 1.07, 0.105, 'DrillIron')
    p.bloco(-0.385, 0.998, 0.104, -0.145, 1.057, 0.107, 'HotSpark', em='g')
    for q in range(9): p.bloco(-0.375 + q * 0.027, 1.03, 0.1065, -0.372 + q * 0.027, 1.05 if q % 3 else 1.055, 0.109, 'DrillIron', em='d')
    p.bloco(-0.262, 0.999, 0.1065, -0.258, 1.056, 0.11, 'HullRed', em='d')
    torneado(p, [(0.07, 0), (0.075, 0.004), (0.075, 0.012), (0.066, 0.014)], 'DrillIron', (0.0, 0.985, 0.095), 'z', 18)
    for q in range(-3, 4):
        w = math.sqrt(max(0, 0.062 ** 2 - (q * 0.017) ** 2))
        p.bloco(-w, 0.985 + q * 0.017 - 0.004, 0.107, w, 0.985 + q * 0.017 + 0.004, 0.113, 'SteelGrayDark', em='d')
    for q, (x, r) in enumerate(((-0.38, 0.03), (-0.27, 0.021), (-0.19, 0.021), (-0.11, 0.021))):
        torneado(p, [(r, 0), (r, 0.018), (r * 0.8, 0.024)], 'DrillIron', (x, 0.88, 0.095), 'z', 14)
        for k in range(8): p.caixa(tuple(ponto_eixo((x, 0.88, 0.106), 'z', math.tau * k / 8, r)), (0.004, 0.006, 0.016), 'DrillIron', rot=(0, 0, math.degrees(math.tau * k / 8)), em='d')
        barrote(p, (x, 0.88, 0.12), tuple(ponto_eixo((x, 0.88, 0.12), 'z', 1.2 + q * 0.7, r * 0.75)), 0.004, 0.003, 'EyeWhite', em='d')
    for q, cor in enumerate(('Red', 'LightBladeGreen')): torneado(p, [(0.008, 0), (0.008, 0.006), (0.003, 0.01)], cor, (-0.06 + q * 0.03, 0.9, 0.095), 'z', 8, (False, True), em='g')
    p.texto('GUARDA FLORESTAL', (-0.27, 0.815, 0.0965), 0.02, 'EyeWhite', em='d')
    p.cano([(0.05, 1.11, -0.17), (0.05, 1.14, -0.17)], 0.012, 'SteelGrayDark', 8)
    torneado(p, [(0.052, 0.76), (0.055, 0.766), (0.052, 0.782), (0.02, 0.79), (0.009, 0.8), (0.009, 0.93)], 'DrillIron', (0.0, 0, 0.215), 'y', 16)
    p.cano([(0, 0.925, 0.215), (0, 0.95, 0.205)], 0.009, 'DrillIron', 8)
    with p.frame(0, 0.965, 0.2, 180, 25):
        torneado(p, [(0.02, -0.03), (0.03, -0.022), (0.03, 0.01), (0.027, 0.014)], 'DrillIron', (0, 0, 0), 'z', 14, liso=True)
        torneado(p, [(0.028, 0.012), (0.026, 0.028), (0.012, 0.038)], 'SteelGrayLight', (0, 0, 0), 'z', 14, (False, True), liso=True)
    p.cano(curvado([(-0.045, 0.767, 0.205), (-0.12, 0.768, 0.23), (-0.16, 0.768, 0.17), (-0.2, 0.79, 0.1)], 3), 0.005, 'Rubber', 5, em='d')
    with p.frame(0.36, 0.76, 0.03, -12):
        chanfro(p, -0.11, 0, -0.15, 0.11, 0.012, 0.15, 'Leather')
        for s in (-1, 1): p.aneis([[(s * 0.004, 0.012, z), (s * 0.05, 0.022, z), (s * 0.1, 0.014, z), (s * 0.1, 0.011, z), (s * 0.004, 0.009, z)] for z in (-0.14, 0.14)], 'Bone')
        for s in (-1, 1):
            for q in range(6): barrote(p, (s * 0.02, 0.0225, -0.1 + q * 0.035), (s * 0.085, 0.0195, -0.1 + q * 0.035), 0.003, 0.003, 'ClothGray', em='d')
        p.cano([(0.02, 0.026, 0.1), (0.09, 0.024, 0.02)], 0.004, 'BlossomYellowDark', 6)


@cid('ic_biruta', 3.52, 0.60, 5.02, 'biruta de vento em mastro', fora=True, solido=[(-0.08, 0, -0.08, 0.08, 5.0, 0.08)], pegada=(-0.3, 0, -0.3, 0.3, 5.0, 0.3), frente=0.0, centra='')
def icBiruta(p, rng, i):
    chanfro(p, -0.25, 0, -0.25, 0.25, 0.14, 0.25, 'Concrete', 0.02)
    chanfro(p, -0.14, 0.135, -0.14, 0.14, 0.155, 0.14, 'SteelGrayDark')
    for sx in (-1, 1):
        for sz in (-1, 1): parafuso(p, (sx * 0.1, 0.155, sz * 0.1), 'y', 0.015, 0.02, 'Rust', 'k')
    for q in range(4):
        with p.frame(0, 0.15, 0, q * 90): p.prisma([(0.05, 0), (0.13, 0), (0.05, 0.2)], 'z', -0.006, 0.006, 'SteelGrayDark')
    torneado(p, [(0.06, 0.15), (0.058, 2.6), (0.066, 2.61), (0.066, 2.7), (0.044, 2.72), (0.038, 4.9), (0.05, 4.91), (0.05, 4.96), (0.02, 4.99), (0.004, 5.02)], 'SteelGrayLight', (0, 0, 0), 'y', 14, liso=True)
    for y0, y1 in ((0.9, 1.5), (2.1, 2.55), (3.3, 3.9)): torneado(p, [(0.055, y0), (0.066, y0 + 0.004), (0.066, y1 - 0.004), (0.055, y1)] if y1 < 2.6 else [(0.04, y0), (0.0475, y0 + 0.004), (0.046, y1 - 0.004), (0.04, y1)], 'JumpOrange', (0, 0, 0), 'y', 14, (False, False))
    torneado(p, [(0.055, 4.55), (0.062, 4.57), (0.062, 4.63), (0.055, 4.65)], 'SteelGrayDark', (0, 0, 0), 'y', 14)
    torneado(p, [(0.055, 4.83), (0.062, 4.85), (0.062, 4.89), (0.055, 4.9)], 'SteelGrayDark', (0, 0, 0), 'y', 14)
    c = Vector((0.2, 4.62, 0))
    for a in (0, 120, 240): p.cano([(0.05, 4.6 if a else 4.86, 0), ponto_eixo(c, 'x', math.radians(a), 0.255)], 0.009, 'SteelGrayDark', 6)
    aro = lambda x, r, cai, f=1.0: [ponto_eixo(Vector((x, 4.62 - cai, 0)), 'x', math.tau * k / 16, r * (1 + 0.05 * math.sin(k * 1.6 + x * 5) * f)) for k in range(16)]
    p.cano(aro(0.2, 0.258, 0, 0), 0.012, 'SteelGrayDark', 7, fechado=True)
    n, L, linhas = 15, 1.54, []
    for q in range(n + 1):
        t = q / n
        linhas.append(aro(0.2 + L * t, 0.255 - 0.15 * t, 0.34 * t ** 1.8 + 0.02 * math.sin(t * 9), t))
    dentro = [[q + (Vector((q.x, l[0].y * 0 + sum(w.y for w in l) / 16, 0)) - q).normalized() * 0.008 for q in l] for l in linhas]
    p.aneis(linhas + dentro[::-1], lambda a, k: ('JumpOrange', 'EyeWhite')[((a if a < n else 2 * n - a) // 3) % 2] if a != n else 'EyeWhite', (False, False), True)
    for q in (3, 6, 9, 12): p.cano([v * 1.0 for v in linhas[q]], 0.005, 'EyeWhite', 4, em='d', fechado=True)


@cid('ic_caixa_agua_alta', 2.62, 2.62, 6.62, 'caixa-d’água de fazenda em torre de madeira', fora=True, solido=[(-1.1, 0, -1.1, -0.85, 4.3, -0.85), (0.85, 0, -1.1, 1.1, 4.3, -0.85), (-1.1, 0, 0.85, -0.85, 4.3, 1.1), (0.85, 0, 0.85, 1.1, 4.3, 1.1), (-1.2, 4.2, -1.2, 1.2, 6.4, 1.2)], frente=0.0, centra='')
def icCaixaAguaAlta(p, rng, i):
    w = lambda y: 1.08 - y * 0.055
    for sx in (-1, 1):
        for sz in (-1, 1):
            barrote(p, (sx * w(0.1), 0.1, sz * w(0.1)), (sx * w(4.15), 4.15, sz * w(4.15)), 0.17, 0.17, 'WoodDark', 0.016)
            chanfro(p, sx * w(0) - 0.17, 0, sz * w(0) - 0.17, sx * w(0) + 0.17, 0.16, sz * w(0) + 0.17, 'ConcreteDark', 0.02)
    for q in range(4):
        with p.frame(0, 0, 0, q * 90):
            for y in (0.42, 2.0, 3.6):
                chanfro(p, -w(y) - 0.12, y - 0.07, w(y) + 0.05, w(y) + 0.12, y + 0.07, w(y) + 0.12, 'PlankDark', 0.012)
                for s in (-1, 1): parafuso(p, (s * w(y), y, w(y) + 0.12), 'z', 0.022, 0.018, 'Rust')
            for a, b_ in ((0.5, 1.92), (2.08, 3.52)):
                for s in (-1, 1): barrote(p, (-s * w(a) * 0.95, a, w(a) + (0.07 if s > 0 else 0.03)), (s * w(b_) * 0.95, b_, w(b_) + (0.07 if s > 0 else 0.03)), 0.09, 0.035, 'PlankDark')
    for z in (-0.86, 0.86): chanfro(p, -1.2, 4.08, z - 0.09, 1.2, 4.22, z + 0.09, 'WoodDark', 0.015)
    for q in range(6): chanfro(p, -1.0 + q * 0.4 - 0.05, 4.21, -1.2, -1.0 + q * 0.4 + 0.05, 4.31, 1.2, 'WoodDark')
    for q in range(10): chanfro(p, -1.28, 4.305, -1.28 + q * 0.256 + 0.005, 1.28, 4.35, -1.28 + (q + 1) * 0.256 - 0.005, ('PlankDark', 'WoodLight', 'PlankDark')[q % 3], 0.007)
    n = 32
    for q in range(n):
        a0, a1 = math.tau * (q + 0.03) / n, math.tau * (q + 0.97) / n
        p.aneis([[(math.cos(a) * r, y, math.sin(a) * r) for a, r in ((a0, 1.1), (a1, 1.1), (a1, 1.15), (a0, 1.15))] for y in (4.35, 6.03 + 0.012 * (q % 3))], ('PlankLight', 'WoodLight', 'LogLight')[(q * 7) % 3], (False, True))
    torneado(p, [(1.105, 4.34), (1.105, 6.0)], 'WoodDark', (0, 0, 0), 'y', n, (False, True))
    for y in (4.5, 4.85, 5.25, 5.65, 5.95):
        torneado(p, [(1.15, y - 0.028), (1.163, y - 0.024), (1.163, y + 0.024), (1.15, y + 0.028)], 'SteelGrayDark', (0, 0, 0), 'y', n, (False, False))
        chanfro(p, 1.14, y - 0.045, -0.05, 1.19, y + 0.045, 0.05, 'Rust')
    torneado(p, [(1.05, 6.02), (1.3, 6.0), (1.31, 6.03), (0.7, 6.32), (0.12, 6.52), (0.1, 6.55)], 'MetalPlate', (0, 0, 0), 'y', 20)
    for q in range(20):
        a = math.tau * (q + 0.5) / 20
        p.cano([(math.cos(a) * 1.29, 6.045, math.sin(a) * 1.29), (math.cos(a) * 0.7, 6.327, math.sin(a) * 0.7), (math.cos(a) * 0.12, 6.525, math.sin(a) * 0.12)], 0.013, 'SteelGrayLight', 4, em='d')
    torneado(p, [(0.13, 6.5), (0.13, 6.55), (0.05, 6.6), (0.015, 6.62)], 'SteelGrayDark', (0, 0, 0), 'y', 14)
    p.cano([(0.45, 4.38, 0.45), (0.45, 0.25, 0.45), (0.45, 0.22, 0.9)], 0.05, 'SteelGrayLight', 12, 0.12)
    for y in (1.3, 2.7, 4.0): torneado(p, [(0.066, y - 0.03), (0.066, y + 0.03)], 'SteelGrayDark', (0.45, 0, 0.45), 'y', 12)
    torneado(p, [(0.075, 0.86), (0.075, 0.92)], 'SteelGrayDark', (0.45, 0.22, 0), 'z', 12)
    p.cano([(0.45, 0.22, 0.89), (0.45, 0.22, 0.8), (0.45, 0.36, 0.8)], 0.02, 'SteelGrayDark', 8)
    manopla(p, (0.45, 0.37, 0.8), 0.07, 'y', 'HullRed', 0.009, 4)
    for s in (-1, 1): p.cano([(s * 0.2, 0.0, 1.27), (s * 0.2, 4.34, 1.27), (s * 0.2, 5.98, 1.21)], 0.02, 'SteelGrayDark', 8)
    for q in range(19): p.cano([(-0.2, 0.3 + q * 0.3, 1.27 if q < 14 else 1.27 - (0.3 + q * 0.3 - 4.34) * 0.037), (0.2, 0.3 + q * 0.3, 1.27 if q < 14 else 1.27 - (0.3 + q * 0.3 - 4.34) * 0.037)], 0.014, 'SteelGrayDark', 7)
    for y in (2.0, 3.6):
        for s in (-1, 1): p.cano([(s * 0.2, y, w(y) + 0.1), (s * 0.2, y, 1.27)], 0.014, 'SteelGrayDark', 6)


@cid('ic_barril_tonel', 1.70, 2.40, 1.88, 'tonel grande de cachaça deitado; torneira em +z', frente=0.6, variantes=2, centra='')
def icTonel(p, rng, i):
    cy, n = 1.02, 30
    zs = (-1.12, -0.8, -0.4, 0.0, 0.4, 0.8, 1.12)
    raio = lambda z: 0.7 + 0.135 * (1 - (z / 1.12) ** 2)
    for q in range(n):
        a0, a1 = math.tau * (q + 0.006) / n, math.tau * (q + 0.994) / n
        p.aneis([[(math.cos(a) * r, cy + math.sin(a) * r, z) for a, r in ((a0, raio(z) - 0.05), (a1, raio(z) - 0.05), (a1, raio(z)), (a0, raio(z)))] for z in zs], ('PlankDark', 'WoodDark', 'DesertVarnish', 'PlankDark')[(q * 7) % 4])
    torneado(p, [(0.64, -1.05), (0.76, 0.0), (0.64, 1.05)], 'RootDark', (0, cy, 0), 'z', 20)
    for s in (-1, 1):
        r, z = 0.655, s * 1.06
        for q in range(7):
            x0, x1 = -r + 2 * r * q / 7 + 0.002, -r + 2 * r * (q + 1) / 7 - 0.002
            lado = [x0 + (x1 - x0) * k / 4 for k in range(5)]
            alto = [math.sqrt(max(0.0002, r * r - x * x)) for x in lado]
            p.prisma([(x, cy + h) for x, h in zip(lado, alto)] + [(x, cy - h) for x, h in list(zip(lado, alto))[::-1]], 'z', z - 0.02, z + 0.02, ('PlankDark', 'WoodDark', 'DesertVarnish')[(q * 2) % 3])
        chanfro(p, -0.6, cy - 0.07, min(z, z + s * 0.035), 0.6, cy + 0.07, max(z, z + s * 0.035), 'WoodDark', 0.01) if s < 0 else None
    for z in (-1.02, -0.74, -0.36, 0.36, 0.74, 1.02):
        torneado(p, [(raio(z + d) + e, z + d) for d, e in ((-0.035, 0.0), (-0.033, 0.01), (0.033, 0.01), (0.035, 0.0))], 'SteelGrayDark', (0, cy, 0), 'z', n, (False, False))
    for z in (-0.72, 0.72):
        berco = [(math.cos(math.radians(a)) * (raio(z) + 0.004), cy + math.sin(math.radians(a)) * (raio(z) + 0.004)) for a in range(212, 329, 12)]
        p.prisma([(0.78, 0.0), (0.78, 0.5)] + [(x, y) for x, y in berco[::-1]] + [(-0.78, 0.5), (-0.78, 0.0)], 'z', z - 0.09, z + 0.09, 'WoodDark')
    for x in (-0.6, 0.6): chanfro(p, x - 0.07, 0.04, -0.64, x + 0.07, 0.18, 0.64, 'PlankDark', 0.014)
    torneado(p, [(0.05, 1.07), (0.05, 1.1), (0.028, 1.11), (0.024, 1.17), (0.03, 1.175), (0.03, 1.19)], 'Brass', (0, 0.56, 0), 'z', 14)
    p.cano([(0, 0.56, 1.165), (0, 0.545, 1.185), (0, 0.47, 1.187)], [0.024, 0.022, 0.018], 'Brass', 9, 0.02)
    p.cano([(0, 0.57, 1.15), (0, 0.63, 1.15)], 0.011, 'Brass', 7)
    p.cano([(-0.05, 0.63, 1.15), (0.05, 0.63, 1.15)], 0.011, 'Brass', 7)
    chanfro(p, -0.46, cy + 0.02, 1.075, 0.46, cy + 0.3, 1.1, 'PlankLight', 0.01)
    p.texto(('ENGENHO', 'RESERVA')[i], (0, cy + 0.2, 1.1035), 0.115, 'RootDark', em='d', largura=0.76)
    p.texto(('SAFRA 1938', 'DO CORONEL')[i], (0, cy + 0.085, 1.1035), 0.06, 'RootDark', em='d', largura=0.7)
    torneado(p, [(0.05, raio(0) - 0.02), (0.045, raio(0) + 0.025)], 'LogEnd', (0, cy, 0), 'y', 12)


@cid('ic_ferramentas_roca', 1.70, 0.20, 1.57, 'enxadas, foice, ancinho e facão na parede; base a 0,4 m', onde='parede', solido=None)
def icFerramentasRoca(p, rng, i):
    chanfro(p, -0.85, 1.2, 0, 0.85, 1.31, 0.03, 'WoodDark', 0.01)
    for x in (-0.78, 0.0, 0.78): parafuso(p, (x, 1.255, 0.03), 'z', 0.012, 0.01, 'Rust')
    def gancho(x, y=1.245):
        for s in (-1, 1): p.cano([(x + s * 0.03, y, 0.025), (x + s * 0.03, y - 0.01, 0.1), (x + s * 0.03, y + 0.02, 0.118)], 0.007, 'SteelGrayDark', 6, 0.02)
    def cabo(x, y0, y1, z=0.082, torto=0.012): p.cano(curvado([(x, y0, z), (x + torto, (y0 + y1) / 2, z), (x, y1, z)], 4), [0.0155, 0.016, 0.0165, 0.016, 0.0155, 0.016, 0.0165, 0.018, 0.017], 'LogLight', 9)
    x = -0.68
    gancho(x)
    cabo(x, 0.08, 1.5)
    torneado(p, [(0.024, 0.06), (0.026, 0.07), (0.026, 0.13), (0.02, 0.14)], 'SteelGrayDark', (x, 0, 0.082), 'y', 10)
    p.aneis([[(x - w, y, z), (x + w, y, z), (x + w, y - e, z + 0.004), (x - w, y - e, z + 0.004)] for w, y, z, e in ((0.028, 0.115, 0.09, 0.02), (0.06, 0.105, 0.12, 0.012), (0.1, 0.07, 0.165, 0.009), (0.105, 0.03, 0.19, 0.004))], 'MetalPlate')
    x = -0.34
    gancho(x)
    cabo(x, 0.05, 1.33)
    p.cano([(x, 1.28, 0.082), (x, 1.37, 0.082)], 0.022, 'SteelGrayDark', 9)
    lamina = [(math.cos(math.radians(a)) * r, math.sin(math.radians(a)) * r * 0.75) for a, r in ((172, 0.14), (150, 0.15), (120, 0.16), (90, 0.165), (60, 0.17), (30, 0.175), (5, 0.185))]
    p.aneis([[(x + 0.14 + u * f, 1.38 + v * f, 0.082 + d) for f, d in ((1.0, -0.004), (1.0, 0.004), (0.98 - 0.26 * (1 - k / 6) ** 0.6 - 0.02, 0.0))] for k, (u, v) in enumerate(lamina)], 'SteelGrayLight')
    x = 0.0
    gancho(x)
    cabo(x, 0.1, 1.5)
    torneado(p, [(0.022, 0.08), (0.024, 0.16)], 'SteelGrayDark', (x, 0, 0.082), 'y', 9)
    chanfro(p, -0.17, 0.055, 0.07, 0.17, 0.085, 0.094, 'SteelGrayDark')
    for t in range(9): p.cano([(-0.156 + t * 0.039, 0.07, 0.09), (-0.156 + t * 0.039, 0.062, 0.15), (-0.156 + t * 0.039, 0.02, 0.182)], [0.007, 0.006, 0.003], 'MetalPlate', 5, 0.03)
    x = 0.34
    gancho(x)
    cabo(x, 0.36, 1.5)
    torneado(p, [(0.022, 0.32), (0.024, 0.44)], 'SteelGrayDark', (x, 0, 0.082), 'y', 9)
    p.folha([[(x + u * w, y, 0.088 + 0.02 * (1 - u * u) - sai) for u in (-1, -0.5, 0, 0.5, 1)] for y, w, sai in ((0.36, 0.05, 0.0), (0.33, 0.1, 0.004), (0.2, 0.105, 0.012), (0.1, 0.085, 0.008), (0.03, 0.035, 0.0))], 'MetalPlate', 0.006)
    x = 0.66
    p.cano([(x, 1.25, 0.025), (x, 1.24, 0.09), (x, 1.265, 0.1)], 0.007, 'SteelGrayDark', 6)
    p.cano([(x, 1.24, 0.07), (x + 0.03, 1.2, 0.07), (x, 1.17, 0.07), (x - 0.03, 1.2, 0.07)], 0.004, 'Rope', 5, fechado=True)
    p.aneis([[(x + a, y, 0.07 + b_) for a, b_ in ((-0.018, -0.012), (0.018, -0.012), (0.018, 0.012), (-0.018, 0.012))] for y in (1.18, 1.1, 1.03)], 'WoodDark')
    for y in (1.15, 1.07): torneado(p, [(0.005, 0.0), (0.005, 0.003)], 'Brass', (x, y, 0.082), 'z', 8, (False, True), 'd')
    p.aneis([[(x - 0.016 - a, y, 0.066), (x + 0.018 + b_, y, 0.07), (x - 0.016 - a, y, 0.074)] for y, a, b_ in ((1.035, 0.0, 0.0), (0.8, 0.012, 0.004), (0.6, 0.026, 0.008), (0.5, 0.026, 0.0), (0.44, -0.004, -0.02))], 'SteelGrayLight')
    p.cano([(0.79, 1.25, 0.025), (0.79, 1.24, 0.08), (0.79, 1.26, 0.09)], 0.007, 'SteelGrayDark', 6)
    rolo2 = [(0.78 + math.cos(math.tau * q / 14) * (0.055 + 0.006 * (q // 14)), 1.17 + math.sin(math.tau * q / 14) * (0.072 + 0.006 * (q // 14)), 0.045 + 0.012 * (q // 14)) for q in range(42)]
    cordel(p, rolo2, 0.008, suave=1)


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
