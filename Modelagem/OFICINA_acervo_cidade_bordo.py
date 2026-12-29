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

if __name__ == '__main__': trabalha(__file__, grupos)
