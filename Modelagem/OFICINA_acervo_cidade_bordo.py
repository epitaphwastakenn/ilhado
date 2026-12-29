from OFICINA_acervo_cidade_kit import *


def rebites(p, pts, r=0.012, cor='MetalLight', eixo='z', em='d'):
    for x, y, z in pts: p.torno([(r, -0.002), (r * 0.6, r * 0.8)], cor, 6, (x, y, z), eixo, em=em)


@cid('beliche_navio', 2.01, 0.82, 1.95, 'beliche estreito de aço com cortina; comprido em x, encoste o lado -z', frente=0.6, variantes=2)
def belicheNavio(p, rng, i):
    cor, manta = ('PlasterMint', 'PlasterCream')[i], ('ClothNavy', 'TimberRed')[i]
    for x in (-0.98, 0.98):
        for z in (-0.36, 0.36): p.bloco(x - 0.025, 0, z - 0.025, x + 0.025, 1.95, z + 0.025, cor, 0.006)
        for y in (0.9, 1.9): p.bloco(x - 0.018, y, -0.34, x + 0.018, y + 0.045, 0.34, cor)
    p.bloco(-0.96, 0.02, -0.36, 0.96, 0.33, 0.33, cor, 0.008)
    for q in range(3): folhaPorta(p, -0.95 + q * 0.633, 0.05, -0.317 + q * 0.633, 0.31, 0.328, 'WinterShade', puxa=(-0.633 + q * 0.633, 0.2, 0.12, False))
    for y in (0.34, 1.18):
        p.bloco(-0.975, y, -0.38, 0.975, y + 0.06, 0.38, cor, 0.008)
        p.bloco(-0.96, y + 0.05, 0.345, 0.5, y + 0.2, 0.37, cor, 0.008)
        coxim(p, 0, y + 0.055, -0.01, 1.9, 0.12, 0.68, 'PlasterWhite', None, 0.05, 0.0)
        p.folha([[(x, y + h, z) for x in (-0.95, -0.4, 0.2, 0.42)] for z, h in ((-0.34, 0.13), (-0.3, 0.188), (0, 0.192), (0.3, 0.188), (0.34, 0.12))], manta, 0.012)
        with p.frame(0.72, y + 0.2, 0, 90): p.almofada((0, 0.03, 0), 0.58, 0.13, 0.34, claro, nx=5, nz=5)
        p.cano([(-0.97, y + 0.68, 0.35), (0.97, y + 0.68, 0.35)], 0.009, 'Brass', 6)
        n = 8
        dobras = [(0.93 - q * 0.05, 0.35 + 0.022 * (1 if q % 2 else -1)) for q in range(n + 1)]
        p.folha([[(x, y + h, z) for x, z in dobras] for h in (0.1, 0.68)], manta, 0.012)
    for z in (0.415,):
        for x in (-0.86, -0.54): p.cano([(x, 0.02, z), (x, 1.62, z), (x, 1.62, z - 0.05)], 0.014, inox, 8)
        for q in range(5): p.cano([(-0.86, 0.3 + q * 0.28, z), (-0.54, 0.3 + q * 0.28, z)], 0.012, inox, 8)


@cid('escotilha', 0.66, 0.12, 0.66, 'vigia redonda de latão com vidro; base a 1,2 m', onde='parede', solido=None, fora=True, variantes=2)
def escotilha(p, rng, i):
    cor = ('Brass', 'SteelGrayLight')[i]
    p.torno([(0.33, 0), (0.33, 0.03), (0.31, 0.045), (0.25, 0.045), (0.235, 0.02)], cor, 24, eixo='z')
    p.torno([(0.255, 0.04), (0.255, 0.075), (0.235, 0.085), (0.205, 0.075), (0.2, 0.05)], cor, 24, eixo='z')
    p.torno([(0.206, 0.052), (0.2, 0.0645)], 'PlasterSky', 24, eixo='z')
    for x, l in ((-0.07, 0.17), (0.01, 0.1)): p.prisma([(x - 0.01, -0.09), (x + 0.012, -0.09), (x + l * 0.6 + 0.012, l - 0.09), (x + l * 0.6 - 0.01, l - 0.09)], 'z', 0.063, 0.07, claro, em='d')
    rebites(p, [(math.cos(math.tau * q / 10) * 0.288, math.sin(math.tau * q / 10) * 0.288, 0.045) for q in range(10)], 0.013, 'BrassDark' if not i else 'MetalDark')
    p.bloco(0.24, -0.05, 0.03, 0.31, 0.05, 0.09, cor, 0.01, em='d')
    for a in (150, 210):
        with p.frame(math.cos(math.radians(a)) * 0.265, math.sin(math.radians(a)) * 0.265, 0.07, 0, 0, a):
            p.torno([(0.012, 0), (0.012, 0.05)], 'MetalDark', 6, eixo='z', em='d')
            p.bloco(-0.035, -0.01, 0.03, 0.035, 0.01, 0.048, cor, 0.006, em='d')


def ovalPorta(w, h, r, y0=0.0): return [(u, y0 + h / 2 + v) for u, v in redondo(w, h, r, 4)]


def molduraNavio(p, w, h, r, y0, cor, larg=0.09, z1=0.09):
    a, c = ovalPorta(w + larg * 2, h + larg * 2, r + larg, y0 - larg), ovalPorta(w, h, r, y0)
    p.laco([[(x, y, 0) for x, y in a], [(x, y, z1 * 0.6) for x, y in a], [(x + (cxx - x) * 0.25, y + (cyy - y) * 0.25, z1) for (x, y), (cxx, cyy) in zip(a, c)], [(x, y, z1) for x, y in c], [(x, y, 0) for x, y in c]], cor)


def folhaNavio(p, w, h, r, y0, cor, z=0.09):
    linhas = [[(x, y0 + h / 2 + y * f, z + t) for x, y in [(u * f, v) for u, v in redondo(w + 0.08, h + 0.08, r + 0.04, 4)]] for f, t in ((1, 0), (1, 0.03), (0.96, 0.045))]
    p.aneis(linhas, cor)
    for y in (0.2, 0.5, 0.8): p.bloco(-w * 0.44, y0 + h * y - 0.03, z - 0.022, w * 0.44, y0 + h * y + 0.03, z + 0.01, cor, 0.008)
    for y in (0.2, 0.5, 0.8): p.bloco(-w * 0.44, y0 + h * y - 0.03, z + 0.04, w * 0.44, y0 + h * y + 0.03, z + 0.062, cor, 0.008)
    p.torno([(0.022, z + 0.04), (0.022, z + 0.13)], 'MetalLight', 10, (0, y0 + h * 0.52, 0), 'z')
    c = (0, y0 + h * 0.52, z + 0.125)
    p.cano([(c[0] + math.cos(math.tau * s / 16) * 0.19, c[1] + math.sin(math.tau * s / 16) * 0.19, c[2]) for s in range(16)], 0.016, 'HullRed', 8, fechado=True)
    for q in range(4):
        a = math.tau * (q + 0.5) / 4
        p.cano([(c[0], c[1], c[2]), (c[0] + math.cos(a) * 0.19, c[1] + math.sin(a) * 0.19, c[2])], 0.011, 'HullRed', 6)
    p.torno([(0.035, c[2] - 0.02), (0.035, c[2] + 0.02), (0.02, c[2] + 0.03)], 'MetalLight', 10, (c[0], c[1], 0), 'z')
    for y in (0.14, 0.36, 0.66, 0.88):
        for s in (-1, 1):
            with p.frame(s * (w * 0.5 - 0.02), y0 + h * y, z + 0.04, 0, 0, s * 14): p.bloco(-0.075, -0.014, 0, 0.075, 0.014, 0.034, 'MetalLight', 0.006, em='d')


@cid('porta_estanque', 1.04, 0.25, 2.04, 'porta de navio fechada, só enfeite; y 0 = piso', onde='parede', fora=True, variantes=2)
def portaEstanque(p, rng, i):
    cor = (claro, 'PlasterMint')[i]
    molduraNavio(p, 0.86, 1.86, 0.2, 0.1, 'SteelGrayDark')
    folhaNavio(p, 0.86, 1.86, 0.2, 0.1, cor)
    p.texto('B-04', (0.0, 1.72, 0.1375), 0.08, 'HullRed', em='d')


@cid('porta_estanque_aberta', 1.83, 1.41, 2.48, 'moldura para passagem de 1,3 x 2,3 m, folha aberta do lado -x; use com abre(tipo vao)', onde='parede', centra='', fora=True, variantes=2, solido=[(-1.0, 0, 0.05, -0.72, 2.2, 1.35)])
def portaEstanqueAberta(p, rng, i):


    def arco_(w, h, r): return [(-w / 2, 0.0)] + [(-w / 2 + r - math.cos(math.pi / 2 * q / 4) * r, h - r + math.sin(math.pi / 2 * q / 4) * r) for q in range(5)] + [(w / 2 - r + math.sin(math.pi / 2 * q / 4) * r, h - r + math.cos(math.pi / 2 * q / 4) * r) for q in range(5)] + [(w / 2, 0.0)]
    f, d = arco_(1.6, 2.48, 0.32), arco_(1.32, 2.34, 0.2)
    p.aneis([[(x, y, z) for x, y in lin] for lin, z in ((f, 0), (f, 0.05), ([(u + (w - u) * 0.3, v + (t - v) * 0.3) for (u, v), (w, t) in zip(f, d)], 0.085), (d, 0.085), (d, 0.0), (f, 0))], 'SteelGrayDark', (False, False), fechado=False)
    for s in (-1, 1): p.prisma([(s * 0.655, 0.0), (s * 0.81, 0.0), (s * 0.81, 0.09), (s * 0.655, 0.09)], 'y', 0.0, 0.03, 'SteelGrayDark')
    with p.frame(-0.79, 0, 0.09, -94):
        with p.frame(0.66, 0, -0.08): folhaNavio(p, 1.2, 2.16, 0.24, 0.06, (claro, 'PlasterMint')[i], 0.0)
    for y in (0.5, 1.8): p.cano([(-0.78, y, 0.06), (-0.78, y + 0.16, 0.06)], 0.03, 'MetalLight', 8, em='d')


@cid('timao', 1.18, 0.54, 1.59, 'pedestal com roda do leme; timoneiro em +z', frente=0.7)
def timao(p, rng, i):
    p.bloco(-0.32, 0, -0.26, 0.32, 0.05, 0.26, 'WoodDark', 0.01)
    p.torno([(0.2, 0.05), (0.2, 0.09), (0.13, 0.14), (0.115, 0.8), (0.17, 0.88), (0.17, 1.14), (0.15, 1.18)], lambda q, s: 'Brass' if q in (0, 4) else 'WoodLight' if q == 2 else 'WoodDark', 14, (0, 0, -0.08))
    p.torno([(0.13, 1.17), (0.13, 1.2), (0.12, 1.21)], 'Brass', 14, (0, 0, -0.08))
    p.torno([(0.105, 1.205), (0.1, 1.215)], claro, 14, (0, 0, -0.08))
    p.prisma([(-0.012, -0.07), (0.012, -0.07), (0.0, -0.17)], 'y', 1.212, 1.22, 'HullRed')
    y, z, r = 1.0, 0.16, 0.42
    p.torno([(0.03, 0.05), (0.03, 0.18)], 'Brass', 10, (0, y, 0), 'z')
    p.torno([(0.09, z - 0.03), (0.09, z + 0.03), (0.05, z + 0.045), (0.02, z + 0.055)], 'Brass', 14, (0, y, 0), 'z')
    n = 24
    p.laco([[(math.cos(math.tau * s / n) * q, y + math.sin(math.tau * s / n) * q, z + t) for s in range(n)] for q, t in ((r - 0.035, -0.022), (r + 0.03, -0.022), (r + 0.03, 0.022), (r - 0.035, 0.022))], 'WoodLight')
    p.laco([[(math.cos(math.tau * s / n) * q, y + math.sin(math.tau * s / n) * q, z + t) for s in range(n)] for q, t in ((r - 0.008, 0.015), (r + 0.01, 0.015), (r + 0.01, 0.029), (r - 0.008, 0.029))], 'Brass')
    for q in range(8):
        a = math.tau * q / 8 + 0.2
        c, s = math.cos(a), math.sin(a)
        p.cano([(c * g, y + s * g, z) for g in (0.07, 0.16, 0.26, 0.36, 0.45, 0.49, 0.56, 0.6)], [0.012, 0.02, 0.012, 0.018, 0.014, 0.012, 0.02, 0.012], 'WoodLight' if q else 'Brass', 8)


grupos = {'bordo_a': ['beliche_navio', 'escotilha', 'porta_estanque', 'porta_estanque_aberta', 'timao']}

@cid('radar', 2.10, 0.55, 1.13, 'antena de radar em pedestal, para o teto da ponte', fora=True)
def radar(p, rng, i):
    p.torno([(0.28, 0), (0.28, 0.04), (0.14, 0.08), (0.12, 0.5), (0.18, 0.54), (0.18, 0.72), (0.12, 0.76)], claro, 16)
    for q in range(4):
        a = math.tau * q / 4 + 0.78
        p.torno([(0.02, 0.035), (0.017, 0.06)], 'MetalDark', 6, (math.cos(a) * 0.23, 0, math.sin(a) * 0.23), em='d')
    p.cano([(0, 0.75, 0), (0, 0.86, 0)], 0.05, inox, 10)
    p.prisma([(-0.05, 0.84), (0.08, 0.84), (0.11, 0.9), (0.11, 1.08), (0.03, 1.12), (-0.05, 1.05)], 'x', -1.05, 1.05, claro, encolhe=0.02)
    p.bloco(-1.0, 0.9, 0.1, 1.0, 1.05, 0.119, 'PlasterSky', em='d')
    for s in (-1, 1): p.bloco(min(s * 0.88, s * 0.98), 0.836, -0.052, max(s * 0.88, s * 0.98), 1.13, 0.128, 'ClothRed', em='d')


@cid('sino_bordo', 0.28, 0.36, 0.56, 'sino de latão no suporte; base a 1,7 m', onde='parede', solido=None, fora=True)
def sinoBordo(p, rng, i):
    p.bloco(-0.07, 0.3, 0, 0.07, 0.56, 0.025, 'WoodDark', 0.008)
    p.cano([(0, 0.36, 0.02), (0, 0.5, 0.1), (0, 0.5, 0.24)], 0.014, 'Brass', 8, 0.05)
    p.torno([(0.015, 0.5), (0.03, 0.47), (0.02, 0.45), (0.07, 0.43), (0.085, 0.36), (0.095, 0.27), (0.14, 0.2), (0.135, 0.19), (0.085, 0.26), (0.02, 0.41)], 'Brass', 18, (0, 0, 0.22))
    p.cano([(0, 0.42, 0.22), (0, 0.2, 0.22)], 0.007, 'MetalDark', 5)
    p.bola((0, 0.19, 0.22), 0.025, 'MetalDark', 1)
    p.cano([(0, 0.17, 0.22), (0, 0.02, 0.22)], 0.012, 'Rope', 6)
    p.bola((0, 0.03, 0.22), 0.024, 'Rope', 1)


def registro(p, x, y, z, r=0.09, cor='HullRed', eixo='z'):
    with p.frame(x, y, z):
        p.cano([(math.cos(math.tau * s / 14) * r, math.sin(math.tau * s / 14) * r, 0) for s in range(14)], r * 0.13, cor, 6, fechado=True)
        for q in range(3):
            a = math.tau * q / 3 + 0.3
            p.cano([(0, 0, 0), (math.cos(a) * r, math.sin(a) * r, 0)], r * 0.09, cor, 5)
        p.torno([(r * 0.2, -0.015), (r * 0.2, 0.02)], 'MetalLight', 8, eixo='z')


@cid('painel_valvulas', 1.80, 0.38, 2.20, 'canos, registros e manômetros de casa de máquinas; y 0 = piso', onde='parede', frente=0.6)
def painelValvulas(p, rng, i):
    cores = ('TrinitMid', 'BossReserved05', 'HullRed', 'SteelGrayLight')
    for q in range(4):
        x = 0.75 - q * 0.5
        c = cores[q]
        p.cano([(x, 0, 0.16), (x, 2.2, 0.16)], 0.065, c, 12)
        for y in (0.0, 0.55, 1.45, 2.12): p.torno([(0.1, y), (0.1, y + 0.05)], c, 12, (x, 0, 0.16))
        p.torno([(0.09, 0.9), (0.115, 0.95), (0.115, 1.08), (0.09, 1.13)], 'MetalPlateDark', 12, (x, 0, 0.16))
        p.cano([(x, 1.015, 0.2), (x, 1.015, 0.36)], 0.022, 'MetalLight', 8)
        registro(p, x, 1.015, 0.36, 0.13, ('HullRed', 'MechaYellow')[q % 2])
        with p.frame(x, 1.75, 0.2):
            p.cano([(0, 0, 0), (0, 0, 0.07)], 0.018, 'Brass', 8)
            p.torno([(0.075, 0.06), (0.075, 0.1)], 'Brass', 18, eixo='z')
            p.torno([(0.064, 0.098), (0.063, 0.104)], claro, 18, eixo='z')
            p.barra((0, 0, 0.107), (math.cos(0.6 + q) * 0.05, math.sin(0.6 + q) * 0.05, 0.107), 0.006, 0.004, 'HullRed')
        for y in (0.35, 1.3): p.bloco(x - 0.09, y, 0, x + 0.09, y + 0.05, 0.17, 'MetalDark')
    p.cano([(0.75, 0.3, 0.16), (-0.25, 0.3, 0.16)], 0.045, 'MetalLight', 10)
    p.cano([(0.25, 1.35, 0.16), (-0.75, 1.35, 0.16)], 0.04, 'Brass', 10)


@cid('escada_navio', 1.65, 4.58, 3.98, 'escada larga de conves: sobe 3 m para -z em 4 m; vão de 1,5 m', solido=[(-0.75, 0, 1.75 - q * 0.267 - 0.267, 0.75, (q + 1) * 0.2, 1.75 - q * 0.267) for q in range(15)] + [(s * 0.8 - 0.05, 0, -2.25, s * 0.8 + 0.05, 1.0, 1.75) for s in (-1, 1)] + [(s * 0.8 - 0.05, 1.0, -2.25, s * 0.8 + 0.05, 4.0, 0.2) for s in (-1, 1)], centra='', fora=True)
def escadaNavio(p, rng, i):
    for q in range(15):
        z = 1.75 - q * 0.267
        p.bloco(-0.75, (q + 1) * 0.2 - 0.045, z - 0.3, 0.75, (q + 1) * 0.2, z, 'MetalPlateDark')
        p.bloco(-0.75, (q + 1) * 0.2 - 0.06, z - 0.02, 0.75, (q + 1) * 0.2 + 0.0045, z + 0.012, 'MechaYellow', em='d')
        p.bloco(-0.75, q * 0.2, z - 0.29, 0.75, (q + 1) * 0.2 - 0.045, z - 0.275, 'SteelGrayDark')
    sobe = Vector((0, 3.0, -4.0))
    for s in (-1, 1):
        x = s * 0.79
        p.prisma([(1.8, 0), (1.45, 0), (-2.25, 2.78), (-2.25, 3.05), (-1.95, 3.05), (1.8, 0.24)], 'x', x - 0.035, x + 0.035, claro)
        a, c = Vector((x, 1.05, 1.7)), Vector((x, 4.0, -2.23))
        p.cano([(x, 0.15, 1.7), a, c, (x, 3.0, -2.23)], 0.028, claro, 8, 0.12)
        p.cano([a - Vector((0, 0.45, 0)), c - Vector((0, 0.45, 0))], 0.018, claro, 6, em='d')
        for t in (0.25, 0.5, 0.75): p.cano([a.lerp(c, t) - Vector((0, 0.95, 0)), a.lerp(c, t)], 0.02, claro, 6, em='d')


@cid('bote_turco', 5.48, 2.16, 3.25, 'bote salva-vidas coberto pendurado nos turcos; bordo para +z', solido=[(-2.7, 1.0, -0.6, 2.7, 2.4, 1.0), (-1.95, 0, -0.9, -1.55, 1.0, -0.4), (1.55, 0, -0.9, 1.95, 1.0, -0.4)], centra='', fora=True)
def boteTurco(p, rng, i):
    from OFICINA_acervo_cidade_rua import casco
    with p.frame(0, 1.15, 0.2, 90):
        casco(p, 5.4, 1.7, 0.75, claro, 'JumpOrange', 'JumpOrange', 0.3, popa=0.35, bico=0.2, n=14, cordao='Rope')
        n = 8
        lin = []
        for q in range(n + 1):
            z = -2.45 + 4.7 * q / n
            t = q / n
            w = 0.8 * (0.42 + 0.58 * math.sin(math.pi * min(1, 0.12 + t * 0.8)) ** 0.8) if q < n else 0.12
            h = 0.36 * math.sin(math.pi * (0.12 + 0.76 * t)) ** 0.5
            lin.append([(-w, 0.76, z), (-w * 0.55, 0.8 + h * 0.75, z), (0, 0.8 + h, z), (w * 0.55, 0.8 + h * 0.75, z), (w, 0.76, z), (0, 0.7, z)])
        p.aneis(lin, 'JumpOrange')
        for q in range(1, n): p.cano([(x * 1.01, y + 0.012, z) for x, y, z in lin[q][:5]], 0.012, 'Rope', 4, em='d')
    with p.frame(0.0, 1.71, 1.0): p.texto('SALVA-VIDAS 2', (0, 0, 0.06), 0.16, 'ClothNavy', em='d')
    for x in (-1.75, 1.75):
        p.bloco(x - 0.18, 0, -0.95, x + 0.18, 0.12, -0.35, 'MetalPlateDark', 0.02)
        p.cano([(x, 0.1, -0.65), (x, 2.0, -0.85), (x, 3.1, -0.45), (x, 3.2, 0.2)], [0.1, 0.09, 0.075, 0.05], claro, 10, 0.5)
        p.barra((x, 0.12, -0.45), (x, 1.15, -0.1), 0.09, 0.09, claro, 0.01)
        p.bloco(x - 0.12, 1.08, -0.5, x + 0.12, 1.2, 0.75, claro, 0.02)
        for z in (0.17, 0.25): p.cano([(x, 3.17, z), (x, 2.35, z)], 0.012, 'MetalDark', 5, em='d')
        p.bloco(x - 0.05, 2.9, 0.12, x + 0.05, 3.08, 0.3, 'HullRed', 0.012)
        p.bloco(x - 0.05, 2.2, 0.12, x + 0.05, 2.4, 0.3, 'HullRed', 0.012)
        p.cano([(x, 2.22, 0.2), (x, 1.95, 0.2)], 0.025, 'MetalDark', 6)


@cid('ancora', 1.67, 0.93, 2.01, 'âncora grande encostada, com corrente', fora=True)
def ancora(p, rng, i):
    with p.frame(0, 0.02, 0.1, 0, -13):
        p.cano([(0, 0.12, 0), (0, 1.75, 0)], [0.085, 0.065], 'SlateDark', 10)
        curva = [(math.sin(math.radians(a)) * 0.78, 0.86 - math.cos(math.radians(a)) * 0.78, 0) for a in range(-66, 67, 12)]
        p.cano(curva, [0.04, 0.06, 0.075, 0.085, 0.095, 0.1, 0.1, 0.095, 0.085, 0.075, 0.06, 0.04], 'SlateDark', 10)
        for s in (-1, 1):
            q = Vector((s * 0.7, 0.5, 0))
            p.prisma([(s * 0.52, 0.42), (s * 0.82, 0.36), (s * 0.76, 0.74), (s * 0.7, 0.8)], 'z', -0.11, 0.11, 'SlateDark', encolhe=0.03)
        p.cano([(-0.5, 1.5, 0), (0.5, 1.5, 0)], 0.045, 'SlateDark', 10)
        for s in (-1, 1): p.bola((s * 0.52, 1.5, 0), 0.075, 'SlateDark', 1)
        p.cano([(math.cos(math.tau * s / 14) * 0.14, 1.88 + math.sin(math.tau * s / 14) * 0.14, 0) for s in range(14)], 0.03, 'Rust', 8, fechado=True)
    pts = [Vector(q) for q in ((0.03, 1.62, -0.3), (0.35, 1.0, -0.2), (0.62, 0.4, -0.1), (0.8, 0.06, 0.05), (0.75, 0.06, 0.4), (0.4, 0.06, 0.5), (0.05, 0.06, 0.45))]
    for a, c in zip(pts, pts[1:]):
        m = max(2, round((c - a).length / 0.13))
        for q in range(m):
            u, v = a.lerp(c, q / m), a.lerp(c, (q + 1.15) / m)
            d = (v - u).normalized()
            lado = d.cross(Vector((0, 1, 0)) if abs(d.y) < 0.8 else Vector((0, 0, 1))).normalized()
            if q % 2: lado = d.cross(lado)
            p.barra(u + lado * 0.03, v + lado * 0.03, 0.022, 0.022, 'Rust')
            p.barra(u - lado * 0.03, v - lado * 0.03, 0.022, 0.022, 'Rust')


@cid('guincho_conves', 2.00, 1.14, 1.04, 'guincho de âncora com corrente, na proa', fora=True)
def guinchoConves(p, rng, i):
    p.bloco(-0.95, 0, -0.55, 0.95, 0.1, 0.55, 'MetalPlateDark', 0.02)
    for x in (-0.55, 0.55): p.prisma([(-0.42, 0.1), (0.42, 0.1), (0.2, 0.82), (-0.2, 0.82)], 'x', x - 0.07, x + 0.07, 'TrinitMid', encolhe=0.02)
    p.torno([(0.06, -1.0), (0.06, 1.0)], 'MetalLight', 12, (0, 0.62, 0), 'x')
    p.torno([(0.4, -0.46), (0.42, -0.44), (0.42, -0.38), (0.2, -0.36), (0.2, 0.0), (0.42, 0.02), (0.42, 0.08), (0.4, 0.1)], 'TrinitMid', 20, (0, 0.62, 0), 'x')
    p.torno([(0.36, 0.14), (0.38, 0.16), (0.24, 0.25), (0.38, 0.34), (0.36, 0.36)], 'Rust', 8, (0, 0.62, 0), 'x')
    for s in (-1, 1): p.torno([(0.17, s * 0.64), (0.22, s * 0.68), (0.13, s * 0.78), (0.13, s * 0.86), (0.22, s * 0.96), (0.17, s * 0.98)], 'MechaYellow', 16, (0, 0.62, 0), 'x')
    for q in range(4): p.torno([(0.215, -0.34 + q * 0.085), (0.24, -0.3 + q * 0.085), (0.215, -0.265 + q * 0.085)], 'Rope', 18, (0, 0.62, 0), 'x')
    p.bloco(-0.25, 0.1, -0.52, 0.3, 0.5, -0.24, 'SteelGrayDark', 0.03)
    for q in range(5): p.bloco(-0.2 + q * 0.09, 0.14, -0.53, -0.16 + q * 0.09, 0.46, -0.515, 'MetalDark', em='d')
    p.cano([(0.68, 0.1, 0.35), (0.72, 0.95, 0.42)], 0.018, 'MetalLight', 8)
    p.bola((0.72, 0.98, 0.42), 0.04, 'HullRed', 1)
    for q in range(5):
        a = Vector((0.25, 0.98, 0.1)).lerp(Vector((0.25, 0.14, 0.52)), q / 5)
        c = Vector((0.25, 0.98, 0.1)).lerp(Vector((0.25, 0.14, 0.52)), (q + 1.15) / 5)
        lado = Vector((0.04, 0, 0)) if q % 2 else Vector((0, 0.02, 0.036))
        p.barra(a + lado, c + lado, 0.03, 0.03, 'Rust')
        p.barra(a - lado, c - lado, 0.03, 0.03, 'Rust')


@cid('chamine_navio', 2.24, 4.25, 5.37, 'chaminé inclinada de 5 m com faixa e apito', solido=[(-1.0, 0, -1.4, 1.0, 4.6, 1.2)], centra='', fora=True)
def chamineNavio(p, rng, i):
    n = 24
    oval = lambda y, f=1.0: [(math.cos(math.tau * s / n) * 1.0 * f, y, math.sin(math.tau * s / n) * 1.35 * f - y * 0.14) for s in range(n)]
    p.aneis([oval(0, 1.12), oval(0.12, 1.12), oval(0.2), oval(2.6), oval(3.6), oval(4.7), oval(4.75, 1.06), oval(4.95, 1.06), oval(4.95, 0.95), oval(4.2, 0.93)], lambda q, s: ('SteelGrayDark', 'SteelGrayDark', 'BossReserved05', claro, 'BossReserved05', 'ClothBlack', 'ClothBlack', 'ClothBlack', 'Soot')[min(q, 8)], liso=True)
    for s in (-1, 1):
        with p.frame(s * 1.005, 3.1, -0.43, s * 90):
            p.torno([(0.36, -0.03), (0.36, 0.02)], 'ClothNavy', 20, eixo='z', em='d')
            for q in range(8):
                a = math.tau * q / 8
                p.prisma([(math.cos(a - 0.22) * 0.18, math.sin(a - 0.22) * 0.18), (math.cos(a + 0.22) * 0.18, math.sin(a + 0.22) * 0.18), (math.cos(a) * 0.3, math.sin(a) * 0.3)], 'z', 0.01, 0.034, 'PlasterOchre', em='d')
            p.torno([(0.14, 0.01), (0.13, 0.037)], 'PlasterOchre', 14, eixo='z', em='d')
    for q in range(15): p.cano([(-0.16, 0.4 + q * 0.29, 1.42 - (0.4 + q * 0.29) * 0.14), (0.16, 0.4 + q * 0.29, 1.42 - (0.4 + q * 0.29) * 0.14)], 0.014, claro, 5, em='d')
    for x in (-0.17, 0.17): p.cano([(x, 0.15, 1.42 - 0.02), (x, 4.7, 1.42 - 4.7 * 0.14)], 0.018, claro, 6, em='d')
    for x in (-0.25, 0.25): p.cano([(x, 4.3, -0.75), (x, 5.35, -0.88)], 0.13, 'ClothBlack', 12)
    p.cano([(0.45, 0.1, 1.33), (0.45, 3.9, 0.85)], 0.04, inox, 8, em='d')
    p.torno([(0.05, 3.85), (0.09, 3.9), (0.09, 4.05), (0.05, 4.1), (0.07, 4.12), (0.07, 4.4), (0.02, 4.44)], 'Brass', 12, (0.45, 0, 0.85))


@cid('mastro_navio', 3.20, 1.18, 8.20, 'mastro de sinais com luzes, verga e bandeirolas', solido=[(-0.3, 0, -0.3, 0.3, 7.6, 0.3)], pegada=(-0.5, 0, -0.5, 0.5, 7.6, 0.5), centra='', fora=True)
def mastroNavio(p, rng, i):
    p.torno([(0.4, 0), (0.4, 0.06), (0.2, 0.14)], 'SteelGrayDark', 14)
    p.cano([(0, 0.1, 0), (0, 5.2, 0), (0, 8.0, 0)], [0.15, 0.1, 0.05], claro, 12)
    for s in (-1, 1): p.cano([(s * 0.42, 0.05, -0.3), (s * 0.06, 4.0, -0.05)], 0.045, claro, 8)
    p.cano([(-1.6, 5.4, 0), (1.6, 5.4, 0)], 0.045, claro, 8)
    for s in (-1, 1): p.cano([(s * 1.1, 5.4, 0), (0, 6.3, 0)], 0.012, 'MetalDark', 4, em='d')
    p.torno([(0.55, 3.9), (0.6, 3.92), (0.6, 3.97), (0.3, 4.0)], 'MetalPlateDark', 16)
    p.cano([(math.cos(math.tau * s / 16) * 0.57, 4.45, math.sin(math.tau * s / 16) * 0.57) for s in range(16)], 0.018, claro, 5, fechado=True, em='d')
    for q in range(8): p.cano([(math.cos(math.tau * q / 8) * 0.57, 3.95, math.sin(math.tau * q / 8) * 0.57), (math.cos(math.tau * q / 8) * 0.57, 4.45, math.sin(math.tau * q / 8) * 0.57)], 0.014, claro, 5, em='d')
    for y, c in ((8.02, 'Flash'), (6.7, 'LightBladeRed'), (6.1, 'Flash')):
        z = 0 if y > 8 else 0.16
        p.torno([(0.08, y - 0.02), (0.08, y)], 'MetalDark', 10, (0, 0, z))
        p.torno([(0.065, y), (0.065, y + 0.13)], c, 10, (0, 0, z), em='g')
        p.torno([(0.08, y + 0.13), (0.02, y + 0.18)], 'MetalDark', 10, (0, 0, z))
    cores = ('ClothRed', 'MechaYellow', 'ClothBlue', claro, 'ClothRed', 'ClothBlue')
    for s in (-1, 1):
        p.cano([(s * 1.45, 5.38, 0), (s * 0.45, 0.9, 0.1)], 0.006, claro, 4, em='d')
        for q in range(5):
            t = 0.1 + q * 0.13
            x, y = s * (1.45 - t), 5.38 - t * 4.48
            p.folha([[(x + u, y - v, 0.02 + 0.04 * math.sin(u * 9 + q)) for u in ((0, 0.14, 0.28, 0.42) if s < 0 else (-0.42, -0.28, -0.14, 0))] for v in (0, 0.36)][::-1], cores[(q + (s > 0) * 2) % 6], 0.01, em='d')


@cid('respiradouro', 0.82, 0.74, 1.78, 'cachimbo de ventilação do conves; boca para +z', fora=True, variantes=2)
def respiradouro(p, rng, i):
    cor = (claro, 'PlasterOchre')[i]
    p.torno([(0.34, 0), (0.34, 0.05), (0.24, 0.09)], 'SteelGrayDark', 18)
    n = 18
    linhas = [[(math.cos(math.tau * s / n) * 0.2, y, math.sin(math.tau * s / n) * 0.2) for s in range(n)] for y in (0.05, 1.05)]
    for q in range(1, 7):
        a = math.radians(92 * q / 6)
        r = 0.2 + 0.19 * (q / 6) ** 1.6
        c = Vector((0, 1.05 + math.sin(a) * 0.32, 0.32 - math.cos(a) * 0.32))

        linhas.append([tuple(c + Vector((1, 0, 0)) * math.cos(math.tau * s / n) * r + Vector((0, -math.sin(a), math.cos(a))) * math.sin(math.tau * s / n) * r) for s in range(n)])
    boca, m = linhas[-1], len(linhas)
    cc = Vector((0, 1.05 + 0.32, 0.33))
    linhas.append([tuple(Vector(q) + (Vector(q) - cc) * 0.05 + Vector((0, 0, 0.05))) for q in boca])
    linhas.append([tuple(cc + (Vector(q) - cc) * 0.9 + Vector((0, 0, 0.05))) for q in boca])
    linhas.append([tuple(cc + (Vector(q) - cc) * 0.55 - Vector((0, 0, 0.12))) for q in boca])
    p.aneis(linhas, lambda q, s: 'Soot' if q > m else 'HullRed' if q == m else cor, liso=True)
    p.torno([(0.215, 0.5), (0.225, 0.53), (0.215, 0.56)], cor, 18, em='d')
    for s in (-1, 1): p.cano([(s * 0.21, 0.72, 0), (s * 0.27, 0.72, 0), (s * 0.27, 0.92, 0), (s * 0.21, 0.92, 0)], 0.014, 'Brass', 6, 0.03, em='d')


@cid('telefone_navio', 0.33, 0.12, 0.55, 'telefone de bordo na parede; base a 1,2 m', onde='parede', solido=None)
def telefoneNavio(p, rng, i):
    p.bloco(-0.13, 0, 0, 0.13, 0.36, 0.09, 'SteelGrayDark', 0.015)
    p.torno([(0.06, 0.088), (0.06, 0.1), (0.05, 0.106)], 'Brass', 16, (0, 0.24, 0), 'z')
    for q in range(8): p.torno([(0.008, 0.104), (0.007, 0.111)], 'ClothBlack', 6, (math.cos(q * 0.785) * 0.035, 0.24 + math.sin(q * 0.785) * 0.035, 0), 'z')
    for y in (0.05, 0.3): p.bloco(0.13, y, 0.02, 0.2, y + 0.06, 0.1, 'ClothBlack', 0.012)
    p.bloco(0.16, 0.08, 0.035, 0.195, 0.33, 0.085, 'ClothBlack', 0.01)
    p.cano([(0.175, 0.05, 0.06), (0.18, -0.12, 0.05), (0.05, -0.15, 0.05), (0.03, 0.01, 0.05)], 0.008, 'ClothBlack', 5, 0.06)
    p.bloco(-0.1, 0.05, 0.088, 0.02, 0.13, 0.0965, claro)
    p.torno([(0.025, 0.36), (0.02, 0.4)], 'LightBladeRed', 10, (0, 0, 0.045), em='g')


grupos['bordo_b'] = ['radar', 'sino_bordo', 'painel_valvulas', 'ancora', 'guincho_conves', 'respiradouro', 'telefone_navio']
grupos['bordo_c'] = ['escada_navio', 'bote_turco', 'chamine_navio', 'mastro_navio']


if __name__ == '__main__': trabalha(__file__, grupos)
