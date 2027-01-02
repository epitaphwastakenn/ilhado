from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma_lazer import cx, ripa, tubo, aro, rebites, garrafa, taca, letreiro, macio, tor

vidros = ('PineDark', 'BarkDark', 'LeafDark', 'WoodDark', 'PineDark')
capsulas = ('ClothRed', 'AgedGold', 'TimberRedDark', 'Black', 'AgedGold')
notas = ('PineLight', 'MossGreen', 'FernGreen')


def aduela(p, c, r, comp, lados=16, giro=0.0, cores=('PlankDark', 'WoodLight', 'PlankDark'), cinta='SteelGrayDark', letra=None, cor_letra='LogEnd'):
    x, y, z0 = c
    raio = lambda t: r * (0.86 + 0.14 * (1 - (2 * t - 1) ** 2))
    ts = (0.0, 0.25, 0.75, 1.0)
    for q in range(lados):
        a0, a1 = math.tau * q / lados + giro, math.tau * (q + 1) / lados + giro
        for t0, t1 in zip(ts, ts[1:]): p.face([(x + math.cos(a) * raio(t), y + math.sin(a) * raio(t), z0 + comp * t) for a, t in ((a0, t0), (a1, t0), (a1, t1), (a0, t1))], cores[(q * 5) % len(cores)])
    for t, s in ((0.0, -1), (1.0, 1)):
        fora, dentro, z = r * 0.86, r * 0.79, z0 + comp * t
        fundo = z - s * 0.045
        volta = [(math.cos(math.tau * q / lados + giro), math.sin(math.tau * q / lados + giro)) for q in range(lados)]
        for (a, e), (d, g) in zip(volta, volta[1:] + volta[:1]):
            topo = [(x + a * fora, y + e * fora, z), (x + d * fora, y + g * fora, z), (x + d * dentro, y + g * dentro, z), (x + a * dentro, y + e * dentro, z)]
            poco = [(x + a * dentro, y + e * dentro, z), (x + d * dentro, y + g * dentro, z), (x + d * dentro, y + g * dentro, fundo), (x + a * dentro, y + e * dentro, fundo)]
            for f in (topo, poco): p.face(f if s > 0 else f[::-1], 'WoodDark')
        if s < 0:
            p.face([(x + a * dentro, y + e * dentro, fundo) for a, e in volta][::-1], 'PlankDark')
            continue
        for k in range(4):
            u0, u1 = -dentro + 2 * dentro * k / 4, -dentro + 2 * dentro * (k + 1) / 4
            us = [u0 + (u1 - u0) * i / 3 for i in range(4)]
            h = [math.sqrt(max(0.0, dentro * dentro - u * u)) for u in us]
            pol = [(x + u, y - v) for u, v in zip(us, h)] + [(x + u, y + v) for u, v in list(zip(us, h))[::-1]]
            limpo = [q for i, q in enumerate(pol) if math.dist(q, pol[i - 1]) > 1e-4]
            p.prisma(limpo, 'z', fundo - s * 0.03, fundo + s * (0.004 + 0.005 * (k % 2)), ('PlankDark', 'WoodLight', 'PlankLight', 'PlankDark')[k])
    for t in (0.045, 0.25, 0.75, 0.955): p.torno([(raio(t) - 0.02, z0 + comp * (t - 0.024)), (raio(t) + 0.008, z0 + comp * (t - 0.02)), (raio(t) + 0.008, z0 + comp * (t + 0.02)), (raio(t) - 0.02, z0 + comp * (t + 0.024))], cinta, lados, (x, y, 0), 'z', (False, False), liso=False)
    p.torno([(0.035, r - 0.01), (0.03, r + 0.022)], 'LogEnd', 8, (x, y, z0 + comp / 2), 'y')
    if letra: p.texto(letra, (x, y + 0.02, z0 + comp - 0.034), r * 0.2, cor_letra, em='d', largura=r * 1.2)


def torneira(p, x, y, z, s=1.0):
    p.torno([(0.03 * s, 0), (0.03 * s, 0.02), (0.018 * s, 0.03), (0.018 * s, 0.1)], 'Brass', 9, (x, y, z), 'z')
    p.cano([(x, y, z + 0.085), (x, y - 0.01, z + 0.12), (x, y - 0.07, z + 0.125)], 0.014 * s, 'Brass', 7, 0.02)
    p.cano([(x, y, z + 0.07), (x, y + 0.055, z + 0.07)], 0.008, 'Brass', 6)
    p.cano([(x - 0.04, y + 0.055, z + 0.07), (x + 0.04, y + 0.055, z + 0.07)], 0.009, 'Brass', 6)


def deitada(p, x, y, z, comp=0.3, r=0.041, i=0, em='k'):
    p.torno([(r, z), (r, z + comp * 0.6), (r * 0.44, z + comp * 0.78)], vidros[i % 5], 6, (x, y, 0), 'z', (False, False), em=em)
    p.torno([(r * 0.44, z + comp * 0.78), (r * 0.44, z + comp)], capsulas[i % 5], 6, (x, y, 0), 'z', (False, True), em=em)


def maco(p, x, y, z, w=0.16, h=0.05, d=0.075, cor=None, giro=0.0, em='k'):
    with p.frame(x, y, z, giro):
        p.bloco(-w / 2, 0, -d / 2, w / 2, h, d / 2, cor or 'PineLight', em=em)
        p.bloco(-w * 0.14, -0.001, -d / 2 - 0.0025, w * 0.14, h + 0.0025, d / 2 + 0.0025, 'Paper', em=em)


@fino('tc_prensa', 2.74, 2.48, 3.56, 'prensa de uva: cesto de ripas, fuso de ferro e lagar de pedra; bica em +z', frente=0.6, centra='', solido=[(-1.05, 0, -1.05, 1.05, 1.9, 1.05), (-1.35, 0, -0.22, -1.03, 3.5, 0.22), (1.03, 0, -0.22, 1.35, 3.5, 0.22)])
def tcPrensa(p, rng, i):
    p.torno([(0.98, 0.0), (1.04, 0.04), (1.04, 0.36), (1.0, 0.42), (0.9, 0.42), (0.88, 0.3), (0.02, 0.3)], 'CastleStone', 28, tampas=(True, True), liso=False)
    p.torno([(0.875, 0.302), (0.875, 0.335)], 'Velvet', 28, liso=False)
    with p.frame(0, 0.3, 0.98):
        cx(p, -0.13, -0.06, -0.06, 0.13, 0.0, 0.24, 'CastleStoneLight', 0.012)
        for s in (-1, 1): cx(p, s * 0.13 - 0.035, -0.06, -0.06, s * 0.13 + 0.035, 0.08, 0.24, 'CastleStoneLight', 0.012)
    n = 26
    for q in range(n):
        a = math.tau * (q + 0.5) / n
        with p.frame(math.sin(a) * 0.7, 0, math.cos(a) * 0.7, math.degrees(a)): p.bloco(-0.062, 0.36, -0.016, 0.062, 1.5, 0.018, ('PlankDark', 'WoodLight', 'PlankDark', 'WoodDark')[(q * 3) % 4], 0.008)
    for y in (0.5, 0.93, 1.36): p.torno([(0.712, y - 0.03), (0.733, y - 0.027), (0.733, y + 0.027), (0.712, y + 0.03)], 'SteelGrayDark', 26, liso=False, tampas=(False, False))
    for y in (0.5, 0.93, 1.36): cx(p, -0.05, y - 0.05, 0.72, 0.05, y + 0.05, 0.77, 'Rust', 0.008, em='d')
    p.torno([(0.66, 1.2), (0.67, 1.24), (0.62, 1.3), (0.05, 1.33)], 'Velvet', 20)
    for s in (0, 90):
        with p.frame(0, 1.44 + s / 90 * 0.14, 0, s + 20):
            for z in (-0.36, 0, 0.36): cx(p, -0.52 if z else -0.64, 0, z - 0.1, 0.52 if z else 0.64, 0.135, z + 0.1, 'PlankDark', 0.014)
    p.torno([(0.2, 1.7), (0.2, 1.78), (0.13, 1.82), (0.13, 1.92), (0.08, 1.96)], 'SteelGrayDark', 16, liso=False)
    p.torno([(0.062 + 0.011 * (q % 2), 1.0 + q * 0.035) for q in range(74)], 'SteelGrayLight', 9, liso=False)
    p.torno([(0.05, 2.36), (0.16, 2.38), (0.16, 2.5), (0.05, 2.52)], 'Rust', 12, liso=False)
    for a in range(4):
        with p.frame(0, 2.44, 0, a * 90 + 24): p.cano([(0, 0, 0.1), (0, 0, 0.72)], 0.026, 'SteelGrayDark', 7), p.torno([(0.045, -0.045), (0.055, 0), (0.045, 0.045)], 'WoodLight', 9, (0, 0, 0.73), 'x')
    aro(p, (0, 2.44, 0), 0.5, 0.02, 'SteelGrayDark', n=24, m=7)
    for s in (-1, 1):
        cx(p, s * 1.19 - 0.15, 0, -0.2, s * 1.19 + 0.15, 3.0, 0.2, 'WoodDark', 0.025)
        cx(p, s * 1.19 - 0.17, -0.004, -0.62, s * 1.19 + 0.17, 0.2, 0.62, 'PlankDark', 0.02)
        for z in (-1, 1): ripa(p, (s * 1.19, 0.16, z * 0.55), (s * 1.19, 1.05, z * 0.17), 0.13, 0.13, 'PlankDark', 0.012)
        ripa(p, (s * 1.08, 2.3, 0), (s * 0.55, 2.98, 0), 0.15, 0.15, 'PlankDark', 0.012)
        for y in (2.72, 2.88): p.torno([(0.032, 0), (0.032, 0.02), (0.018, 0.03)], 'Rust', 7, (s * 1.19, y, 0.2), 'z', em='d')
    cx(p, -1.35, 3.0, -0.23, 1.35, 3.42, 0.23, 'WoodDark', 0.03)
    p.torno([(0.17, 2.93), (0.17, 3.0)], 'Rust', 14, liso=False)
    p.torno([(0.13, 3.42), (0.12, 3.5), (0.06, 3.55)], 'Rust', 12)
    cx(p, -0.5, 3.12, 0.23, 0.5, 3.33, 0.25, 'PlankLight', 0.008)
    p.texto('SAFRA DE GELO', (0, 3.225, 0.2535), 0.09, 'TimberRedDark', em='d', largura=0.86)


@fino('tc_garrafeira', 2.02, 0.44, 2.24, 'adega de garrafas deitadas em losangos, com gavetão', frente=0.6, variantes=3)
def tcGarrafeira(p, rng, i):
    for s in (-1, 1): cx(p, s * 0.97 - 0.035, 0, -0.21, s * 0.97 + 0.035, 2.16, 0.2, 'WoodDark', 0.012)
    cx(p, -1.0, 2.14, -0.215, 1.0, 2.24, 0.215, 'WoodDark', 0.016)
    cx(p, -0.94, 0.06, -0.2, 0.94, 0.42, 0.17, 'PlankDark', 0.01)
    cx(p, -0.94, 0.42, -0.21, 0.94, 0.47, 0.2, 'WoodDark', 0.01)
    p.bloco(-0.94, 0.47, -0.21, 0.94, 2.14, -0.19, 'RootDark')
    for k in range(2):
        almofadaPorta(p, -0.9 + k * 0.92, 0.1, -0.02 + k * 0.92, 0.38, 0.168, 0.018, 'WoodLight')
        p.cano([(-0.54 + k * 0.92, 0.24, 0.186), (-0.54 + k * 0.92, 0.24, 0.215), (-0.38 + k * 0.92, 0.24, 0.215), (-0.38 + k * 0.92, 0.24, 0.186)], 0.008, 'Brass', 6, 0.012, em='d')
    lado, x0, y0, nx, ny = 0.418, -0.94, 0.47, 4, 4
    dx, dy = 1.88 / nx, 1.67 / ny
    for a in range(-ny, nx):
        for s in (1, -1):
            u0, v0, u1, v1 = a, 0, a + ny, ny
            if u0 < 0: u0, v0 = 0, -a
            if u1 > nx: u1, v1 = nx, nx - a
            if s < 0: u0, u1 = nx - u0, nx - u1
            if abs(u1 - u0) < 0.01: continue
            ripa(p, (x0 + u0 * dx, y0 + v0 * dy, -0.01 + 0.002 * s), (x0 + u1 * dx, y0 + v1 * dy, -0.01 + 0.002 * s), 0.36, 0.024, 'PlankDark' if s > 0 else 'WoodLight', 0)
    for a in range(nx):
        for q in range(ny):
            for lugar in ((a + 0.5, q + 0.06), (a, q + 0.56)):
                if lugar[0] == 0: continue
                bx, by = x0 + lugar[0] * dx, y0 + lugar[1] * dy
                cheias = rng.randrange(2, 5) if rng.random() < 0.88 else 0
                lugares = ((0, 0.052), (-0.047, 0.108), (0.047, 0.108), (0, 0.164))
                cor = rng.randrange(5)
                for u, v in lugares[:cheias]: deitada(p, bx + u, by + v + 0.012, -0.18, 0.33 + rng.uniform(0, 0.03), 0.04, cor)
    cx(p, -0.3, 2.155, 0.2, 0.3, 2.225, 0.222, 'Brass', 0.006, em='d')
    p.texto(('RESERVA', 'GELO TINTO', 'BELLACORTE')[i], (0, 2.19, 0.2255), 0.042, 'WoodDark', em='d', largura=0.5)


@fino('tc_barris', 3.10, 1.36, 2.06, 'cavalete com cinco barris de carvalho em dois andares; torneiras em +z', frente=0.6, variantes=3)
def tcBarris(p, rng, i):
    r, comp = 0.5, 1.18
    for z in (-0.38, 0.38):
        pol = [(-1.52, 0), (1.52, 0), (1.52, 0.34)]
        for x in (1.02, 0, -1.02): pol += [(x + math.cos(math.radians(a)) * r * 0.99, 0.62 + math.sin(math.radians(a)) * r * 0.99) for a in (-40, -65, -90, -115, -140)]
        pol += [(-1.52, 0.34)]
        p.prisma(pol, 'z', z - 0.07, z + 0.07, 'WoodDark')
    letra = (('XII', 'XIV', 'IX'), ('GELO', '1931', 'GELO'), ('B', 'B', 'B'))[i]
    for q, x in enumerate((-1.02, 0, 1.02)):
        aduela(p, (x, 0.62, -0.6), r, comp, 14, rng.uniform(0, 0.3), letra=letra[q])
        torneira(p, x, 0.34, 0.53)
    for q, x in enumerate((-0.51, 0.51)):
        aduela(p, (x, 1.478, -0.6), r, comp, 14, rng.uniform(0, 0.3), letra=(('VII', 'XI'), ('1928', 'GELO'), ('B', 'B'))[i][q])
        torneira(p, x, 1.198, 0.53)
    for z in (-0.38, 0.38):
        for s in (-1, 1): p.prisma([(s * 1.02 + math.cos(math.radians(a)) * r * 0.985, 0.62 + math.sin(math.radians(a)) * r * 0.985) for a in ((62, 75, 90, 100) if s > 0 else (80, 90, 105, 118))] + [(s * 0.965, 1.22), (s * 1.24, 1.12)][::s], 'z', z - 0.05, z + 0.05, 'WoodDark')


@fino('tc_mesa_barril', 0.98, 0.98, 1.42, 'barril em pé com tampo redondo, garrafa, taças e queijo', tampos=[(1.06, -0.3, 0.3, -0.42, -0.12)], variantes=2)
def tcMesaBarril(p, rng, i):
    with p.frame(0, 0, 0, 0, -90): aduela(p, (0, 0, 0.0), 0.36, 0.98, 16)
    p.torno([(0.46, 0.98), (0.485, 0.99), (0.485, 1.045), (0.47, 1.06)], 'WoodLight', 26, liso=False)
    p.torno([(0.488, 1.005), (0.492, 1.01), (0.492, 1.03), (0.488, 1.035)], 'Brass', 26, liso=False, tampas=(False, False))
    garrafa(p, 0.1, 1.06, 0.12, 0.34, vidros[i], 'Paper', 'ClothRed', 10)
    for x, z, v in ((-0.2, 0.16, 'Velvet'), (0.3, 0.02, 'Velvet'), (-0.05, 0.32, 'Gold')): taca(p, x, 1.06, z, v, 0.2, 10)
    p.torno([(0.13, 1.06), (0.13, 1.075)], 'WoodDark', 16, (0.24, 0, 0.26), liso=False)
    p.prisma([(0.24 + math.cos(a) * r, 0.26 + math.sin(a) * r) for a, r in ((0, 0.0), (0.0, 0.1), (0.5, 0.1), (1.0, 0.1), (1.5, 0.1), (2.0, 0.1))], 'y', 1.075, 1.125, 'BlossomYellow')


@fino('tc_prelo', 1.78, 1.16, 1.72, 'prelo de ferro que imprime rótulo falso; impressor em +z', frente=0.7, variantes=1, centra='')
def tcPrelo(p, rng, i):
    ferro = 'BossReserved05'
    for s in (-1, 1):
        pol = [(-0.42, 0.0), (0.5, 0.0), (0.5, 0.08), (0.34, 0.16), (0.24, 0.62), (0.3, 1.0), (0.16, 1.32), (-0.08, 1.34), (-0.2, 1.0), (-0.16, 0.6), (-0.28, 0.14), (-0.42, 0.08)]
        p.prisma([(z, y) for z, y in pol], 'x', s * 0.42 - 0.035, s * 0.42 + 0.035, ferro)
        p.torno([(0.1, -0.05), (0.1, 0.05)], 'Brass', 14, (s * 0.42, 0.78, 0.04), 'x', liso=False)
    for y, z in ((0.1, -0.3), (0.1, 0.36), (1.24, 0.04)): p.cano([(-0.42, y, z), (0.42, y, z)], 0.03, 'SteelGrayDark', 9)
    p.cano([(-0.78, 0.78, 0.04), (0.62, 0.78, 0.04)], 0.035, 'SteelGrayLight', 10)
    with p.frame(0, 0.98, -0.02, 0, -12):
        cx(p, -0.36, -0.28, -0.05, 0.36, 0.28, 0.03, 'SteelGrayLight', 0.012)
        for a in range(3):
            for q in range(2): cx(p, -0.3 + a * 0.21, -0.22 + q * 0.23, 0.03, -0.12 + a * 0.21, -0.03 + q * 0.23, 0.042, 'Brass', 0.004)
    with p.frame(0, 0.86, 0.34, 0, 40):
        cx(p, -0.36, -0.26, -0.03, 0.36, 0.26, 0.03, 'SteelGrayDark', 0.012)
        t = Pintura(p, -0.3, -0.21, 0.3, 0.21, 0.0325)
        t.ret(0, 0, 1, 1, 'Paper')
        for a in range(3):
            for q in range(2):
                u, v = 0.04 + a * 0.325, 0.06 + q * 0.48
                t.ret(u, v, u + 0.27, v + 0.4, 'PlasterCream')
                t.ret(u, v + 0.26, u + 0.27, v + 0.34, 'TimberRed')
                t.bola(u + 0.135, v + 0.15, 0.045, 'AgedGold', 10)
    x = -0.7
    p.laco([[(x + h, 0.78 + math.sin(math.tau * q / 30) * r, 0.04 + math.cos(math.tau * q / 30) * r) for q in range(30)] for r, h in ((0.46, -0.035), (0.5, -0.03), (0.5, 0.03), (0.46, 0.035), (0.43, 0.02), (0.43, -0.02))], ferro)
    p.torno([(0.09, -0.06), (0.09, 0.06)], ferro, 14, (x, 0.78, 0.04), 'x', liso=False)
    for a in range(6):
        g = math.tau * a / 6
        ripa(p, (x, 0.78 + math.sin(g) * 0.07, 0.04 + math.cos(g) * 0.07), (x, 0.78 + math.sin(g) * 0.445, 0.04 + math.cos(g) * 0.445), 0.03, 0.05, ferro, 0.006)
    p.cano([(x + 0.01, 0.78 + 0.47, 0.04), (x - 0.15, 0.78 + 0.47, 0.04)], 0.02, 'WoodLight', 8)
    p.torno([(0.3, 0), (0.3, 0.02), (0.28, 0.03)], 'SteelGrayLight', 24, (0, 1.4, 0.0), 'y', liso=False)
    p.torno([(0.05, 1.3), (0.05, 1.4)], 'SteelGrayDark', 10)
    p.torno([(0.27, 1.43), (0.27, 1.436)], 'TimberRed', 24, liso=False)
    for y in (1.52, 1.62): p.cano([(-0.3, y - 0.05, 0.1), (0.3, y - 0.05, 0.1)], 0.035, 'Black', 10)
    for s in (-1, 1): cx(p, s * 0.32 - 0.02, 1.36, 0.06, s * 0.32 + 0.02, 1.62, 0.14, 'SteelGrayDark', 0.006)
    for s in (-1, 1): cx(p, s * 0.32 - 0.02, 1.26, 0.02, s * 0.32 + 0.02, 1.4, 0.1, 'SteelGrayDark', 0.006)
    cx(p, 0.46, 0.92, -0.18, 0.86, 0.95, 0.3, 'WoodLight', 0.008)
    ripa(p, (0.44, 0.62, 0.05), (0.78, 0.92, 0.05), 0.05, 0.04, ferro, 0.006)
    for q in range(5): p.bloco(0.52 + 0.004 * (q % 2), 0.95 + q * 0.012, -0.12, 0.8 + 0.004 * (q % 2), 0.962 + q * 0.012, 0.2, ('Paper', 'PlasterCream')[q % 2])


@fino('tc_mesa_rotulos', 2.10, 0.92, 1.30, 'bancada de colar rótulo falso: garrafas nuas de um lado, vestidas do outro', frente=0.7, luz=(0.0, 1.12, 0.1))
def tcMesaRotulos(p, rng, i):
    for k in range(4): cx(p, -1.04, 0.78, -0.44 + k * 0.222, 1.04, 0.84, -0.225 + k * 0.222, ('WoodLight', 'PlankLight', 'WoodLight', 'PlankDark')[k], 0.008)
    for sx in (-1, 1):
        for sz in (-1, 1): cx(p, sx * 0.94 - 0.045, 0, sz * 0.36 - 0.045, sx * 0.94 + 0.045, 0.78, sz * 0.36 + 0.045, 'WoodDark', 0.01)
        cx(p, sx * 0.94 - 0.03, 0.2, -0.33, sx * 0.94 + 0.03, 0.27, 0.33, 'WoodDark', 0.008)
    cx(p, -0.94, 0.2, -0.03, 0.94, 0.26, 0.03, 'WoodDark', 0.008)
    cx(p, -0.9, 0.66, 0.34, 0.9, 0.78, 0.38, 'WoodDark', 0.008)
    for q in range(8): garrafa(p, -0.92 + (q % 4) * 0.105, 0.84, -0.28 + (q // 4) * 0.12, 0.33, vidros[q % 5], None, 'WoodLight', 8)
    for q in range(8): garrafa(p, 0.6 + (q % 4) * 0.105, 0.84, -0.28 + (q // 4) * 0.12, 0.33, vidros[0], 'PlasterCream', 'AgedGold', 8)
    for k, (x, z, g) in enumerate(((-0.3, 0.14, 8), (-0.05, 0.2, -6), (0.2, 0.1, 15))):
        with p.frame(x, 0.84, z, g):
            for q in range(3): p.bloco(-0.08, q * 0.008, -0.1, 0.08, q * 0.008 + 0.008, 0.1, ('PlasterCream', 'Paper', 'PlasterCream')[q])
            p.bloco(-0.06, 0.02, -0.02, 0.06, 0.032, 0.05, ('TimberRed', 'PineDark', 'ClothNavy')[k])
            p.bloco(-0.03, 0.02, -0.075, 0.03, 0.032, -0.045, 'AgedGold')
    p.torno([(0.055, 0.84), (0.06, 0.85), (0.06, 0.95), (0.05, 0.95), (0.048, 0.93), (0.01, 0.93)], 'Marble', 12, (0.44, 0, 0.22))
    p.cano([(0.44, 0.93, 0.22), (0.49, 1.06, 0.18)], 0.008, 'WoodDark', 6)
    p.torno([(0.1, 0.84), (0.1, 0.86), (0.02, 0.88)], 'Brass', 14, (0, 0, -0.3))
    p.cano([(0, 0.87, -0.3), (0, 1.2, -0.3), (0, 1.26, -0.12)], 0.011, 'Brass', 7, 0.06)
    p.torno([(0.02, 1.27), (0.05, 1.25), (0.13, 1.16), (0.124, 1.155), (0.045, 1.24), (0.01, 1.25)], 'PineDark', 16, (0, 0, -0.08))
    p.bola((0, 1.185, -0.08), 0.032, 'TorchGlow', 1, em='g')


@fino('tc_mesa_dinheiro', 2.50, 1.16, 1.16, 'mesa de contar dinheiro: feltro verde, maços, máquina de somar e balança', frente=0.7, luz=(0.0, 1.0, 0.0), centra='xz')
def tcMesaDinheiro(p, rng, i):
    cx(p, -1.25, 0.7, -0.58, 1.25, 0.78, 0.58, 'WoodDark', 0.016)
    p.bloco(-1.14, 0.78, -0.47, 1.14, 0.786, 0.47, 'PineDark')
    for sx in (-1, 1):
        cx(p, sx * 0.86 - 0.26, 0.06, -0.46, sx * 0.86 + 0.26, 0.7, 0.44, 'PlankDark', 0.012)
        cx(p, sx * 0.86 - 0.29, 0, -0.49, sx * 0.86 + 0.29, 0.07, 0.47, 'WoodDark', 0.01)
        for k in range(3):
            almofadaPorta(p, sx * 0.86 - 0.23, 0.1 + k * 0.2, sx * 0.86 + 0.23, 0.28 + k * 0.2, 0.44, 0.016, 'WoodLight')
            prego(p, sx * 0.86, 0.19 + k * 0.2, 0.456, 0.016, 'Brass', sai=0.018, n=8)
    y = 0.786
    for a in range(5):
        for q in range(3):
            alto = rng.randrange(1, 5)
            for h in range(alto): maco(p, -1.02 + a * 0.185, y + h * 0.048, -0.36 + q * 0.1, 0.165, 0.047, 0.085, notas[(a + q) % 3], rng.uniform(-3, 3))
    for a in range(3):
        for h in range(rng.randrange(1, 4)): maco(p, 0.74 + a * 0.18, y + h * 0.048, 0.3, 0.165, 0.047, 0.085, notas[a], rng.uniform(-6, 6))
    for a in range(4): maco(p, -0.22 + a * 0.06, y + a * 0.013, 0.28 + 0.03 * (a % 2), 0.165, 0.012, 0.075, notas[a % 3], a * 23)
    with p.frame(0.28, y, 0.02, 0):
        macio(p, -0.17, 0, -0.19, 0.17, 0.13, 0.2, 'DeepBlack', 0.03)
        p.prisma([(-0.19, 0.12), (0.06, 0.12), (-0.02, 0.24), (-0.17, 0.25)], 'x', -0.15, 0.15, 'DeepBlack', encolhe=0.012)
        for a in range(4):
            for q in range(3): p.torno([(0.016, 0.13), (0.016, 0.146), (0.012, 0.15)], ('Bone', 'Bone', 'ClothRed')[q], 7, (-0.09 + a * 0.06, 0, 0.07 + q * 0.045), em='d')
        p.cano([(-0.12, 0.255, -0.1), (0.12, 0.255, -0.1)], 0.036, 'Paper', 10)
        p.cano([(0.17, 0.1, -0.02), (0.22, 0.1, -0.02), (0.22, 0.2, 0.04)], 0.011, 'SteelGrayLight', 7, 0.02)
    with p.frame(0.86, y, -0.2, 0):
        cx(p, -0.17, 0, -0.08, 0.17, 0.04, 0.08, 'Brass', 0.01)
        p.cano([(0, 0.04, 0), (0, 0.3, 0)], 0.012, 'Brass', 8)
        p.cano([(-0.17, 0.27, 0), (0, 0.31, 0), (0.17, 0.29, 0)], 0.008, 'Brass', 6)
        for s, h in ((-1, 0.27), (1, 0.29)):
            for u in (-0.05, 0.05): p.cano([(s * 0.17, h, 0), (s * 0.17 + u, h - 0.16, 0)], 0.003, 'Brass', 4, em='d')
            p.torno([(0.02, h - 0.18), (0.075, h - 0.162), (0.07, h - 0.158), (0.01, h - 0.172)], 'Brass', 14, (s * 0.17, 0, 0))
        for h in range(4): p.torno([(0.028, 0.116 + h * 0.008), (0.028, 0.123 + h * 0.008)], 'Coin', 10, (-0.17, 0, 0), liso=False)
    for a, (x, z) in enumerate(((0.52, 0.12), (0.58, 0.18), (0.5, 0.2), (0.6, 0.08))): p.torno([(0.026, y), (0.026, y + 0.03 + 0.02 * a)], 'Coin', 10, (x, 0, z), liso=False)


@fino('tc_palete_dinheiro', 1.24, 1.24, 1.22, 'palete de dinheiro em tijolos cintados', variantes=2)
def tcPaleteDinheiro(p, rng, i):
    for z in (-0.5, 0, 0.5): cx(p, -0.6, 0, z - 0.05, 0.6, 0.09, z + 0.05, 'WoodDark', 0.008)
    for a in range(6): cx(p, -0.6 + a * 0.204, 0.09, -0.6, -0.42 + a * 0.204, 0.115, 0.6, ('WoodLight', 'PlankLight')[a % 2], 0.006)
    altos = {}
    for a in range(5):
        for q in range(4):
            n = 8 if i == 0 else 8 - max(0, a + q - 3) - (rng.random() < 0.3)
            altos[a, q] = n
            for h in range(max(1, n)):
                x, z, w, d = -0.55 + a * 0.22, -0.56 + q * 0.28, 0.216, 0.276
                visivel = h == n - 1 or a in (0, 4) or q in (0, 3) or any(altos.get((a + u, q + v), 0) <= h for u, v in ((-1, 0), (0, -1))) or i == 1
                if visivel: p.bloco(x + 0.002, 0.115 + h * 0.13, z, x + w - 0.004, 0.243 + h * 0.13, z + d - 0.006, notas[(a * 2 + q + h) % 3])
    if i == 0:
        for u in (-0.33, 0.33): p.laco([[(u - 0.03, y, z), (u + 0.03, y, z), (u + 0.03, y + ey, z + ez), (u - 0.03, y + ey, z + ez)] for y, z, ey, ez in ((0.118, 0.556, 0.0, 0.016), (1.153, 0.556, 0.014, 0.016), (1.153, -0.56, 0.014, -0.016), (0.118, -0.56, 0.0, -0.016))], 'Paper')


@fino('tc_gavetas', 2.02, 0.62, 2.46, 'parede de gavetas de cofre de aluguel, algumas arrombadas', frente=0.6, variantes=3)
def tcGavetas(p, rng, i):
    cx(p, -1.0, 0, -0.22, 1.0, 0.12, 0.16, 'SteelGrayDark', 0.01)
    p.bloco(-1.0, 0.12, -0.22, 1.0, 2.36, 0.13, 'SteelGrayDark')
    cx(p, -1.01, 2.36, -0.23, 1.01, 2.46, 0.18, 'Brass', 0.014)
    linhas_, x = ((0.14, 0.42), (0.42, 0.7), (0.7, 0.88), (0.88, 1.06), (1.06, 1.24), (1.24, 1.42), (1.42, 1.6), (1.6, 1.78), (1.78, 2.06), (2.06, 2.34)), -0.98
    abertas = ((4, 2), (6, 5), (2, 6)) if i == 1 else ((5, 4),) if i == 2 else ()
    for l, (y0, y1) in enumerate(linhas_):
        n = 4 if y1 - y0 > 0.2 else 7
        w = 1.96 / n
        for a in range(n):
            u0, u1 = x + a * w + 0.008, x + (a + 1) * w - 0.008
            if (l, a) in abertas:
                cx(p, u0, y0 + 0.012, 0.13, u1, y1 - 0.012, 0.38 if l == 4 else 0.24, 'SteelGrayLight', 0.006)
                p.bloco(u0 + 0.012, y1 - 0.0125, 0.14, u1 - 0.012, y1 - 0.009, (0.38 if l == 4 else 0.24) - 0.012, 'Velvet')
                for q in range(5): p.torno([(0.02, y1 - 0.01), (0.02, y1 - 0.002 + 0.006 * (q % 2))], 'Coin', 8, (u0 + 0.05 + rng.random() * (w - 0.12), 0, 0.17 + rng.random() * 0.04), liso=False)
                continue
            almofadaPorta(p, u0, y0 + 0.008, u1, y1 - 0.008, 0.13, 0.03, ('SteelGrayLight', 'WinterShade')[(a * 3 + l) % 5 == 0], 0.01)
            m, h = (u0 + u1) / 2, (y0 + y1) / 2
            p.torno([(0.026, 0.158), (0.024, 0.172)], 'Brass', 7, (m - 0.03 if n == 7 else m, h, 0), 'z', em='d')
            if n == 7: p.bloco(m + 0.035, h - 0.02, 0.156, m + 0.065, h + 0.02, 0.164, 'Brass', em='d')
            else: p.cano([(m - 0.11, h - 0.06, 0.158), (m - 0.11, h - 0.06, 0.19), (m + 0.11, h - 0.06, 0.19), (m + 0.11, h - 0.06, 0.158)], 0.008, 'Brass', 5, em='d')


@fino('tc_ouro', 1.34, 0.82, 1.18, 'carrinho de aço com pirâmide de barras de ouro', frente=0.5, luz=(0, 1.35, 0.1))
def tcOuro(p, rng, i):
    for sx in (-1, 1):
        for sz in (-1, 1):
            p.torno([(0.075, -0.022), (0.08, -0.012), (0.08, 0.012), (0.075, 0.022)], 'DeepBlack', 14, (sx * 0.52, 0.08, sz * 0.28), 'x')
            cx(p, sx * 0.52 - 0.035, 0.08, sz * 0.28 - 0.03, sx * 0.52 + 0.035, 0.66, sz * 0.28 + 0.03, 'SteelGrayDark', 0.008)
    for y in (0.24, 0.62): cx(p, -0.64, y, -0.38, 0.64, y + 0.045, 0.38, 'SteelGrayLight', 0.01)
    p.cano([(-0.6, 0.64, -0.34), (-0.64, 0.98, -0.34), (-0.64, 0.98, 0.34), (-0.6, 0.64, 0.34)], 0.018, 'SteelGrayDark', 8, 0.05)

    conta = [0]

    def barra_(x, y, z, giro=0):
        conta[0] += 1
        with p.frame(x, y, z, giro): p.aneis([[(sx * a, h, sz * d) for sx, sz in ((-1, -1), (-1, 1), (1, 1), (1, -1))] for a, h, d in ((0.115, 0, 0.044), (0.12, 0.008, 0.049), (0.103, 0.07, 0.034), (0.096, 0.076, 0.028))], 'Gold' if conta[0] * 7 % 5 == 0 else 'AgedGold')
    for h, (nx, nz) in enumerate(((4, 6), (3, 5), (3, 4), (2, 3), (1, 2))):
        for a in range(nx):
            for q in range(nz): barra_((a - (nx - 1) / 2) * 0.255, 0.666 + h * 0.078, (q - (nz - 1) / 2) * 0.106)
    for a in range(4):
        for q in range(3): barra_(-0.38 + a * 0.255, 0.286, -0.16 + q * 0.13)
    barra_(0.1, 0.364, 0.1, 24)


@fino('tc_champanhe', 0.86, 0.66, 0.66, 'caixa de champanhe aberta com o selo da Rede Aurora', variantes=2, centra='xz')
def tcChampanhe(p, rng, i):
    w, d, h = 0.8, 0.56, 0.4
    for s in (-1, 1):
        for q in range(3):
            y0, y1 = 0.02 + q * 0.128, 0.142 + q * 0.128
            cx(p, -w / 2, y0, s * d / 2 - 0.014, w / 2, y1, s * d / 2 + 0.014, ('WoodLight', 'PlankLight', 'WoodLight')[q], 0.006)
            cx(p, s * w / 2 - 0.014, y0, -d / 2 + 0.014, s * w / 2 + 0.014, y1, d / 2 - 0.014, ('PlankLight', 'WoodLight', 'PlankLight')[q], 0.006)
        for z in (-1, 1): cx(p, s * (w / 2 - 0.05) - 0.03, 0, z * (d / 2 + 0.022) - 0.01, s * (w / 2 - 0.05) + 0.03, h, z * (d / 2 + 0.022) + 0.01, 'PlankDark', 0.006)
    p.bloco(-w / 2 + 0.01, 0.02, -d / 2 + 0.01, w / 2 - 0.01, 0.27, d / 2 - 0.01, 'Hay')
    for q in range(26): ripa(p, (rng.uniform(-0.36, 0.3), 0.275, rng.uniform(-0.24, 0.24)), (rng.uniform(-0.3, 0.36), 0.29 + rng.uniform(0, 0.03), rng.uniform(-0.24, 0.24)), 0.012, 0.005, ('Hay', 'HayDark')[q % 2], 0, em='d')
    for a in range(4):
        for q in range(2):
            if i and a == 2: continue
            garrafa(p, -0.28 + a * 0.185, 0.24, -0.12 + q * 0.24, 0.38, 'PineDark', 'Paper', 'Gold', 9)
    p.torno([(0.088, 0), (0.088, 0.003)], 'JumpOrange', 18, (0, 0.21, d / 2 + 0.0145), 'z', liso=False, em='d')
    p.torno([(0.074, 0), (0.074, 0.0055)], 'EyeWhite', 18, (0, 0.21, d / 2 + 0.0145), 'z', liso=False, em='d')
    p.texto('REDE', (0, 0.236, d / 2 + 0.0215), 0.03, 'JumpOrange', em='d', largura=0.085)
    p.texto('AURORA', (0, 0.19, d / 2 + 0.0215), 0.026, 'JumpOrange', em='d', largura=0.115)


@fino('tc_violino', 1.00, 0.52, 0.36, 'estojo de violino aberto com uma metralhadora de tambor dentro', onde='tampo', solido=None)
def tcViolino(p, rng, i):
    def contorno(e=0.0):
        q = [(-0.48, 0.0), (-0.44, 0.13), (-0.3, 0.165), (-0.16, 0.12), (-0.04, 0.11), (0.08, 0.1), (0.36, 0.06), (0.46, 0.05), (0.49, 0.0)]
        q = q + [(x, -z) for x, z in q[-2:0:-1]]
        return [(x * (1 - e), z * (1 - e * 2.2)) for x, z in q]
    fora, dentro = contorno(), contorno(0.045)
    p.aneis([[(x, y, z) for x, z in (fora if g else dentro)] for y, g in ((0.004, 1), (0.11, 1), (0.11, 0), (0.03, 0))], 'DeepBlack')
    p.aneis([[(x * 0.995, y, z * 0.995) for x, z in dentro] for y in (0.031, 0.036)], 'Velvet')
    with p.frame(0, 0.11, -0.16, 0, -72):
        p.aneis([[(x, y, z - 0.165) for x, z in (fora if g else dentro)] for y, g in ((0.0, 0), (0.0, 1), (0.06, 1), (0.075, 0))], 'DeepBlack', avesso=False)
        p.aneis([[(x * 0.99, y, z * 0.99 - 0.165) for x, z in dentro] for y in (-0.006, 0.004)], 'Velvet')
    y = 0.07
    cx(p, -0.12, y - 0.028, -0.025, 0.1, y + 0.03, 0.025, 'SteelGrayDark', 0.006)
    p.cano([(0.1, y, 0), (0.38, y, 0)], 0.014, 'SteelGrayDark', 9)
    for q in range(7): p.torno([(0.02, 0), (0.02, 0.008)], 'SteelGrayDark', 9, (0.13 + q * 0.022, y, 0), 'x', liso=False)
    p.torno([(0.054, y - 0.03), (0.058, y - 0.024), (0.058, y + 0.02), (0.052, y + 0.026)], 'SteelGrayDark', 18, (0.0, 0, 0.04))
    p.prisma([(-0.12, -0.022), (-0.4, -0.05), (-0.42, 0.05), (-0.3, 0.03), (-0.12, 0.022)], 'y', y - 0.022, y + 0.02, 'WoodLight', encolhe=0.006)
    for x in (-0.09, 0.16): ripa(p, (x, y - 0.01, 0.02), (x - 0.02, y - 0.012, 0.055 if x > 0 else 0.085), 0.028, 0.03, 'WoodLight', 0.005)


@fino('tc_quadros', 1.90, 0.86, 1.72, 'arte roubada: quadros empilhados de pé e vaso antigo no pedestal', variantes=2, frente=0.4)
def tcQuadros(p, rng, i):
    pinta = (('ClothNavy', 'BlossomYellow', 'ClothBlue', 'PineDark'), ('TimberRed', 'PlasterOchre', 'WoodDark', 'Bone'), ('PineDark', 'PlasterSky', 'MossGreen', 'Snow'))
    for k, (x, w, h, z, t) in enumerate(((-0.2, 1.1, 1.3, -0.24, 11), (-0.42, 0.86, 1.02, -0.06, 14), (-0.1, 0.72, 0.7, 0.12, 17))):
        with p.frame(x, 0.012 + 0.02 * math.sin(math.radians(t)), z, 0, -t):
            frisa(p, -w / 2, 0, w / 2, h, ((0, -0.02), (0, 0.03), (0.035, 0.045), (0.07, 0.028), (0.09, 0.01)), ('AgedGoldDark', 'AgedGold', 'Gold', 'AgedGoldDark'))
            p.face([(-w / 2, 0, -0.02), (-w / 2, h, -0.02), (w / 2, h, -0.02), (w / 2, 0, -0.02)], 'WoodLight')
            t_ = Pintura(p, -w / 2 + 0.09, 0.09, w / 2 - 0.09, h - 0.09, 0.0102)
            c = pinta[(k + i) % 3]
            t_.ret(0, 0, 1, 1, c[0])
            t_.bola(0.68, 0.7, 0.13, c[1], 16)
            t_.onda(0, [(q / 8, 0.36 + 0.1 * math.sin(q * 1.3 + k)) for q in range(9)], c[2])
            t_.onda(0, [(q / 8, 0.2 + 0.07 * math.sin(q * 1.9 + 2 + k)) for q in range(9)], c[3])
    with p.frame(0.7, 0, 0.02):
        cx(p, -0.24, 0, -0.24, 0.24, 0.16, 0.24, 'Marble', 0.016)
        p.torno([(0.1, 0.16), (0.105, 0.19), (0.06, 0.24), (0.07, 0.29), (0.17, 0.5), (0.235, 0.78), (0.225, 0.95), (0.13, 1.09), (0.085, 1.16), (0.08, 1.27), (0.15, 1.36), (0.155, 1.39), (0.13, 1.39), (0.07, 1.3), (0.01, 1.28)], 'DeepBlack', 22)
        for y0, y1, r0, r1, cor in ((0.5, 0.56, 0.172, 0.187, 'AgedGold'), (0.72, 0.88, 0.226, 0.2335, 'TimberRed'), (0.93, 0.965, 0.23, 0.22, 'AgedGold')): p.torno([(r0 + 0.003, y0), (r1 + 0.004, y1)], cor, 22, tampas=(False, False))
        for q in range(11):
            a = math.tau * q / 11
            p.bola((math.sin(a) * 0.232, 0.8, math.cos(a) * 0.232), 0.024, 'AgedGold', 1, em='d')
        for s_ in (-1, 1): p.cano([(s_ * 0.09, 1.2, 0), (s_ * 0.2, 1.25, 0), (s_ * 0.25, 1.12, 0), (s_ * 0.18, 0.99, 0)], 0.017, 'AgedGold', 8, 0.05)


@fino('tc_vagonete', 1.16, 1.86, 1.34, 'vagonete do contrabando com barril, caixas e lona; anda em z, ponha a y 0,13', variantes=2, centra='')
def tcVagonete(p, rng, i):
    for sx in (-1, 1):
        cx(p, sx * 0.4 - 0.05, 0.2, -0.86, sx * 0.4 + 0.05, 0.32, 0.86, 'WoodDark', 0.012)
        for z in (-0.5, 0.5):
            p.torno([(0.19, -0.03), (0.19, 0.02), (0.165, 0.03), (0.06, 0.03)], 'SteelGrayDark', 16, (sx * 0.36, 0.18, z), 'x')
            p.torno([(0.05, 0.0), (0.05, sx * 0.05)], 'Rust', 8, (sx * 0.4, 0.18, z), 'x')
    for z in (-0.5, 0.5): p.cano([(-0.4, 0.18, z), (0.4, 0.18, z)], 0.03, 'SteelGrayDark', 8)
    for q in range(6): cx(p, -0.55, 0.32, -0.9 + q * 0.3, 0.55, 0.37, -0.606 + q * 0.3, ('PlankDark', 'WoodLight')[q % 2], 0.008)
    for sx in (-1, 1):
        for sz in (-1, 1): cx(p, sx * 0.51 - 0.035, 0.37, sz * 0.86 - 0.035, sx * 0.51 + 0.035, 0.78, sz * 0.86 + 0.035, 'WoodDark', 0.008)
        for y in (0.5, 0.66): cx(p, sx * 0.51 - 0.015, y, -0.826, sx * 0.51 + 0.015, y + 0.1, 0.826, 'PlankDark', 0.006)
    with p.frame(0, 0, 0.44, 0, -90): aduela(p, (0, 0, 0.37), 0.33, 0.86, 16)
    for k, (x0, z0, x1, z1, h, y) in enumerate(((-0.46, -0.8, 0.02, -0.12, 0.42, 0.37), (0.05, -0.8, 0.46, -0.12, 0.3, 0.37), (-0.4, -0.72, 0.1, -0.2, 0.3, 0.79))):
        for q in range(3): cx(p, x0, y + q * h / 3 + 0.002, z0, x1, y + (q + 1) * h / 3 - 0.002, z1, ('WoodLight', 'PlankLight', 'WoodLight')[(q + k) % 3], 0.006)
        for x in (x0 + 0.05, x1 - 0.05): cx(p, x - 0.03, y, z0 - 0.012, x + 0.03, y + h, z1 + 0.012, 'PlankDark', 0.005)
    for a in range(3): garrafa(p, 0.14 + a * 0.11, 0.67, -0.62 + 0.16 * (a % 2), 0.32, 'PineDark', 'Paper', 'Gold', 8)
    p.cano([(0, 0.27, 0.86), (0, 0.27, 0.96)], 0.03, 'SteelGrayDark', 8)


grupos = dict(casa=['tc_vagonete', 'tc_prensa', 'tc_garrafeira', 'tc_mesa_barril', 'tc_barris'], falso=['tc_prelo', 'tc_mesa_rotulos', 'tc_champanhe', 'tc_violino'], cofre=['tc_mesa_dinheiro', 'tc_palete_dinheiro', 'tc_gavetas', 'tc_ouro', 'tc_quadros'])
if __name__ == '__main__': confereFina([n for q in grupos.values() for n in q])
