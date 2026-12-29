from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma_lazer import pele, rebites, ripa, travesseiro, tubo as tuboFino
from ZONAS_carros import carcaca
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_ferragem import refaz, ordena, paraf, parafs, quatro, venezianas, dobradica, puxador, etiqueta, oval, manometro, argolaCano, chapaR, lencolDobras, panoPregas, tamborAco


def camaDe(p, w, z0, z1, y, alto, lencol, coberta_, listra, ate, travesseiros, caida=0.3):
    f = lambda t, e, r=0.07: [(u, t, (z0 + z1) / 2 + v) for u, v in cantosFina(w - e, z1 - z0 - e, r, 4)]
    p.aneis([f(y, 0.04), f(y + 0.015, 0.0), f(y + alto - 0.03, 0.0), f(y + alto - 0.008, 0.02), f(y + alto, 0.07)], lencol, liso=True)
    for t in (y + 0.03, y + alto - 0.035): p.cano([(u, t, v) for u, t, v in f(t, -0.006)], 0.006, 'WinterShade', 5, em='d', fechado=True)
    topo, meia = y + alto, w / 2 + 0.012
    n = 14
    zs = [ate - (ate - z1 - 0.018) * k / n for k in range(n + 1)]
    linhas = []
    for k, z in enumerate(zs):
        g = 0.014 * math.sin(k * 1.9)
        fim = topo - caida + 0.012 * math.sin(k * 2.7)
        a = [(-meia - 0.022 - g, fim), (-meia - 0.012, topo - 0.09), (-meia + 0.004, topo - 0.012), (-meia + 0.05, topo + 0.022), (-meia * 0.5, topo + 0.032 + 0.006 * math.sin(k)), (0, topo + 0.036), (meia * 0.5, topo + 0.032 + 0.006 * math.cos(k)), (meia - 0.05, topo + 0.022), (meia - 0.004, topo - 0.012), (meia + 0.012, topo - 0.09), (meia + 0.022 + g, fim)]
        dentro = [(u * 0.985 if abs(u) > meia * 0.9 else u, v - 0.014 if abs(u) < meia * 0.97 else v) for u, v in reversed(a)]
        linhas.append([(u, v, z) for u, v in a + dentro])
    p.aneis(linhas, lambda q, k: listra(q), liso=True)
    p.folha([[((-meia + 2 * meia * q / 12) * (1 + 0.032 * r / 2), v, z1 + 0.02 + e + 0.008 * math.sin(q * 1.9) * (r == 2)) for q in range(13)] for r, (v, e) in enumerate(((topo + 0.022, 0.0), (topo - 0.02, 0.012), (topo - caida, 0.024)))], listra(n - 1), 0.012)
    p.folha([[(u, v + 0.034, ate + z) for u, v in ((-meia - 0.05, topo - caida * 0.7), (-meia - 0.032, topo - 0.1), (-meia - 0.012, topo - 0.02), (-meia + 0.05, topo + 0.012), (0, topo + 0.022), (meia - 0.05, topo + 0.012), (meia + 0.012, topo - 0.02), (meia + 0.032, topo - 0.1), (meia + 0.05, topo - caida * 0.7))] for z in (-0.02, 0.09, 0.2)], lencol, 0.012)
    for x, larg in travesseiros:
        p.almofada((x, topo + 0.09, ate - 0.2), larg, 0.17, 0.42, lencol, (3 if x > 0 else -4, 12, 0), nx=6, nz=5)


def velaDaFoto(t, x, y, s):
    t.pol([(x - 0.02, y + 0.06), (x - 0.02, y + 0.5 * s), (x - 0.22 * s, y + 0.06)], 'EyeWhite', False)
    t.pol([(x + 0.02, y + 0.06), (x + 0.26 * s, y + 0.06), (x + 0.02, y + 0.55 * s)], 'EyeWhite', False)
    t.pol([(x - 0.28 * s, y + 0.04), (x + 0.3 * s, y + 0.04), (x + 0.2 * s, y - 0.08), (x - 0.2 * s, y - 0.08)], 'CrabShell')


@cid('motor_navio', 6.45, 2.52, 4.08, 'motor diesel de seis cilindros; comprido em x, comando em +z')
def motorNavio(p, rng, i):
    p.bloco(-3.2, 0, -1.2, 3.2, 0.45, 1.2, 'SteelGrayDark', 0.03)
    p.bloco(-3.0, 0.45, -0.95, 3.0, 1.5, 0.95, 'PaintGreen', 0.05)
    p.prisma([(-0.95, 1.5), (0.95, 1.5), (0.62, 2.35), (-0.62, 2.35)][::-1], 'x', -2.9, 2.9, 'PaintGreen')
    for q in range(6):
        x = -2.45 + q * 0.98
        p.torno([(0.4, 2.3), (0.42, 2.36), (0.42, 3.05), (0.36, 3.12)], 'PaintGreen', 12, (x, 0, 0))
        p.torno([(0.33, 3.1), (0.33, 3.3), (0.2, 3.4), (0.2, 3.52)], 'SteelGrayLight', 10, (x, 0, 0))
        for a in range(4): p.bloco(x + math.cos(a * math.tau / 4) * 0.36 - 0.03, 3.1, math.sin(a * math.tau / 4) * 0.36 - 0.03, x + math.cos(a * math.tau / 4) * 0.36 + 0.03, 3.2, math.sin(a * math.tau / 4) * 0.36 + 0.03, 'MetalDark')
        p.cano([(x, 2.75, -0.4), (x, 2.75, -0.75), (x, 3.4, -0.95)], 0.13, 'Rust', 8, 0.0)
        p.cano([(x, 3.45, 0), (x, 3.62, 0), (x, 3.62, 0.62)], 0.035, 'CopperWorn', 8, 0.05)
        p.cano([(x + 0.24, 1.6, 0.98), (x + 0.24, 2.9, 0.5)], 0.028, 'Brass', 6)
        for s in (-1, 1):
            p.bloco(x - 0.36, 0.62, s * 0.94 - 0.03, x + 0.36, 1.36, s * 0.94 + 0.05 * (s > 0) + 0.03, 'SteelGrayDark', 0.02)
    p.torno([(0.3, -2.95), (0.32, -2.9), (0.32, 2.9), (0.3, 2.95)], 'Rust', 16, (0, 3.55, -1.0), 'x')
    p.cano([(2.7, 3.55, -1.0), (2.7, 4.08, -1.0)], 0.24, 'Rust', 14)
    p.cano([(-2.9, 3.62, 0.62), (2.9, 3.62, 0.62)], 0.05, 'CopperWorn', 8)
    p.torno([(0.92, 3.0), (1.02, 3.04), (1.02, 3.2), (0.92, 3.24)], 'SteelGrayDark', 24, (0, 1.05, 0), 'x')
    p.torno([(0.2, 2.9), (0.2, 3.25)], 'SteelGrayLight', 14, (0, 1.05, 0), 'x')
    p.bloco(-0.75, 1.55, 0.72, 0.75, 2.25, 0.98, 'SteelGrayDark', 0.02)
    for q in range(5): p.torno([(0.1, 0.0), (0.1, 0.03), (0.085, 0.035)], 'EyeWhite', 14, (-0.56 + q * 0.28, 2.05, 0.97), 'z')
    for q in range(3): p.torno([(0.13, 0.05), (0.15, 0.07), (0.13, 0.09)], 'HullRed', 14, (-0.4 + q * 0.4, 1.75, 0.98), 'z')


@refaz('caldeira', 2.04, 3.58, 2.54, 'caldeira deitada com fornalhas, manômetros, válvulas e tubulação; boca em +z')
def caldeira(p, rng, i):
    cor = 'Rust'
    for z in (-1.1, 1.0):
        p.prisma([(-0.85, 0), (0.85, 0), (0.85, 0.12), (0.74, 0.16), (0.74, 0.72)] + [(math.cos(math.radians(a)) * 0.93, 1.28 + math.sin(math.radians(a)) * 0.93) for a in range(-38, -143, -13)] + [(-0.74, 0.72), (-0.74, 0.16), (-0.85, 0.12)], 'z', z - 0.09, z + 0.09, 'SteelGrayDark')
    p.torno([(0.3, -1.78), (0.62, -1.74), (0.82, -1.66), (0.91, -1.54), (0.92, -1.45), (0.92, 1.5), (0.95, 1.51), (0.95, 1.58), (0.9, 1.6), (0.86, 1.6)], cor, 28, (0, 1.28, 0), 'z')
    for z in (-1.4, -0.45, 0.5):
        p.torno([(0.92, z - 0.06), (0.935, z - 0.055), (0.935, z + 0.055), (0.92, z + 0.06)], 'RedRockDark', 28, (0, 1.28, 0), 'z', (False, False))
        for q in range(20):
            a = math.tau * q / 20
            p.bloco(math.cos(a) * 0.94 - 0.012, 1.28 + math.sin(a) * 0.94 - 0.012, z - 0.012, math.cos(a) * 0.94 + 0.012, 1.28 + math.sin(a) * 0.94 + 0.012, z + 0.012, 'SteelGrayDark', em='d')
    for x in (-0.38, 0.38):
        c = (x, 0.98, 0)
        p.torno([(0.3, 1.58), (0.3, 1.63), (0.27, 1.65), (0.25, 1.65), (0.25, 1.68), (0.22, 1.72), (0.08, 1.735)], 'MetalDark', 22, c, 'z')
        for y in (0.88, 1.08): p.bloco(x - 0.32, y - 0.022, 1.64, x - 0.02, y + 0.022, 1.725, 'SteelGrayDark', 0.0)
        p.torno([(0.022, 0.84), (0.022, 1.12)], 'SteelGrayDark', 8, (x - 0.31, 0, 1.675))
        p.cano([(x + 0.12, 0.98, 1.7), (x + 0.12, 0.98, 1.78), (x + 0.26, 0.98, 1.78)], 0.014, 'SteelGrayLight', 8, 0.02)
        for q in range(3): p.bloco(x - 0.1, 0.76 + q * 0.03, 1.66, x + 0.1, 0.772 + q * 0.03, 1.705, 'HotSpark', em='g')
    for x in (-0.36, 0.0, 0.36): manometro(p, x, 1.62, 1.6, 0.11 if x else 0.13, -70 + x * 200, 'EyeWhite', 'Brass')
    p.cano([(0.62, 1.36, 1.6), (0.62, 1.36, 1.67), (0.62, 1.72, 1.67), (0.62, 1.72, 1.55)], 0.014, 'Brass', 8, 0.02)
    p.torno([(0.36, 2.14), (0.36, 2.2), (0.24, 2.22), (0.22, 2.5), (0.26, 2.505), (0.26, 2.54)], 'SteelGrayDark', 20, (0, 0, -0.8))
    p.torno([(0.17, 2.14), (0.2, 2.2), (0.2, 2.24), (0.15, 2.3), (0.05, 2.34)], cor, 18, (0, 0, 0.1))
    p.cano([(0, 2.3, 0.1), (0, 2.48, 0.1)], 0.02, 'Brass', 8)
    argolaCano(p, (0, 2.48, 0.1), 0.09, 0.011, 'HullRed', 'y', 14, 6)
    p.barra((-0.09, 2.48, 0.1), (0.09, 2.48, 0.1), 0.012, 0.012, 'HullRed')
    p.cano([(0.4, 2.05, 0.75), (0.4, 2.38, 0.75), (0.97, 2.38, 0.75), (0.97, 0.0, 0.75)], 0.055, 'CopperWorn', 14, 0.14)
    for y in (0.5, 1.9): p.torno([(0.085, y - 0.02), (0.085, y + 0.02)], 'SteelGrayDark', 14, (0.97, 0, 0.75))
    p.torno([(0.07, 1.26), (0.085, 1.29), (0.085, 1.41), (0.07, 1.44)], 'SteelGrayDark', 14, (0.97, 0, 0.75))
    p.cano([(0.97, 1.35, 0.8), (0.97, 1.35, 0.92)], 0.016, 'Brass', 8)
    argolaCano(p, (0.97, 1.35, 0.92), 0.1, 0.012, 'HullRed', 'z', 16, 6)
    for a in (0, 90): p.barra((0.97 - 0.1 * math.cos(math.radians(a)), 1.35 - 0.1 * math.sin(math.radians(a)), 0.92), (0.97 + 0.1 * math.cos(math.radians(a)), 1.35 + 0.1 * math.sin(math.radians(a)), 0.92), 0.012, 0.012, 'HullRed')


@refaz('telegrafo', 0.43, 0.42, 1.23, 'telégrafo de máquinas em latão com mostrador e alavanca; operador em +z')
def telegrafo(p, rng, i):
    p.torno([(0.2, 0), (0.21, 0.012), (0.21, 0.035), (0.17, 0.055), (0.11, 0.09), (0.085, 0.15), (0.075, 0.3), (0.085, 0.32), (0.085, 0.345), (0.072, 0.36), (0.068, 0.64), (0.09, 0.68), (0.11, 0.73), (0.1, 0.77), (0.06, 0.8)], 'Brass', 24)
    for q in range(4): paraf(p, math.cos(math.tau * (q + 0.5) / 4) * 0.17, 0.052, math.sin(math.tau * (q + 0.5) / 4) * 0.17, 0.014, 'BrassDark', 'y')
    c = (0, 0.95, 0)
    p.torno([(0.17, -0.105), (0.205, -0.095), (0.215, -0.07), (0.215, 0.07), (0.205, 0.095), (0.182, 0.105), (0.178, 0.092)], 'Brass', 28, c, 'z')
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            p.torno([(0.18, 0.09), (0.178, 0.1085)], 'EyeWhite', 28, c, 'z', (False, True))
            for q in range(8):
                a = math.tau * (q + 0.5) / 8
                with p.frame(math.sin(a) * 0.115, 0.95 + math.cos(a) * 0.115, 0.108, 0, 0, -math.degrees(a)): p.bloco(-0.0018, -0.062, 0, 0.0018, 0.062, 0.004, 'Rubber', em='d')
            for q, t in enumerate(('PARAR', 'LENTO', 'MEIA', 'TODA', 'PRONTO', 'TODA', 'MEIA', 'LENTO')):
                a = math.tau * q / 8
                p.texto(t, (-math.sin(a) * 0.12, 0.95 + math.cos(a) * 0.13, 0.112), 0.019, 'HullRed' if q == 0 else 'Rubber', em='d', largura=0.062)
            p.torno([(0.032, 0.104), (0.032, 0.125), (0.02, 0.134)], 'Brass', 14, c, 'z')
            p.prisma([(-0.014, 0.95), (0.014, 0.95), (0.004, 1.085), (-0.004, 1.085)], 'z', 0.116, 0.121, 'Red', em='d')
    p.cano([(0.0, 0.95, 0.13), (0.03, 1.02, 0.15), (0.08, 1.14, 0.15), (0.095, 1.18, 0.15)], [0.013, 0.012, 0.01, 0.01], 'Brass', 8)
    p.torno([(0.012, 0.0), (0.02, 0.012), (0.022, 0.035), (0.012, 0.055)], 'WoodDark', 12, (0.095, 1.17, 0.15))
    for s in (-1, 1): p.cano([(s * 0.19, 1.04, 0), (s * 0.15, 1.17, 0), (0, 1.2, 0)], 0.01, 'Brass', 8, 0.05)
    p.torno([(0.012, 1.19), (0.02, 1.2), (0.012, 1.225)], 'Brass', 10)


@cid('mesa_cartas', 2.10, 1.16, 0.97, 'mesa de cartas náuticas com gavetas largas e mapa aberto', tampos=((0.94, -1.0, 1.0, -0.5, 0.5),))
def mesaCartas(p, rng, i):
    p.bloco(-0.98, 0, -0.5, 0.98, 0.08, 0.5, 'WoodDark', 0.01)
    p.bloco(-1.0, 0.08, -0.52, 1.0, 0.88, 0.52, 'PlankDark', 0.015)
    p.bloco(-1.05, 0.88, -0.575, 1.05, 0.93, 0.575, 'WoodDark', 0.015)
    for q in range(5): folhaPorta(p, -0.96, 0.1 + q * 0.152, 0.96, 0.25 + q * 0.152, 0.52, 'WoodLight', puxa=(0, 0.175 + q * 0.152, 0.16, False, 'Brass'))
    p.folha([[(x, 0.937 + (0.03 if abs(x) > 0.8 else 0), z) for x in (-0.86, -0.8, 0, 0.8, 0.86)] for z in (-0.46, 0, 0.46)], 'PlasterCream', 0.004)
    terra = [(-0.62, -0.32), (-0.2, -0.38), (0.12, -0.2), (0.05, 0.05), (-0.25, 0.16), (-0.55, 0.02)]
    p.prisma([(x, z) for x, z in terra], 'y', 0.944, 0.947, 'MeadowGrass')
    p.prisma([(0.35, 0.12), (0.6, 0.08), (0.68, 0.3), (0.42, 0.34)], 'y', 0.944, 0.947, 'MeadowGrass')
    for q in range(6): p.bloco(-0.75, 0.9445, -0.4 + q * 0.16, 0.75, 0.946, -0.396 + q * 0.16, 'PlasterSky')
    p.cano([(-0.1, 0.95, 0.28), (0.3, 0.95, -0.12), (0.62, 0.95, -0.3)], 0.005, 'HullRed', 5)
    p.bloco(0.2, 0.948, 0.36, 0.78, 0.957, 0.41, 'Brass')


@refaz('console_ponte', 2.50, 0.81, 1.36, 'console da ponte com radar, telégrafo, medidores e microfone; operador em +z')
def consolePonte(p, rng, i):
    cor, escura = 'VerdigrisDark', 'TrinitDark'
    p.bloco(-1.2, 0, -0.34, 1.2, 0.1, 0.12, 'MetalDark')
    p.prisma([(-0.37, 0.09), (0.16, 0.09), (0.16, 0.7), (0.36, 0.8), (0.36, 0.87), (-0.08, 1.02), (-0.14, 1.3), (-0.17, 1.33), (-0.37, 1.33)], 'x', -1.23, 1.23, cor, encolhe=0.012)
    for s in (-1, 1): p.prisma([(-0.385, 0.06), (0.17, 0.06), (0.17, 0.69), (0.375, 0.79), (0.375, 0.885), (-0.07, 1.035), (-0.13, 1.315), (-0.165, 1.345), (-0.385, 1.345)], 'x', s * 1.22, s * 1.25, escura)
    for x in (-0.82, 0.0, 0.82):
        chapaR(p, x, 0.4, 0.157, 0.72, 0.014, 0.52, 0.03, escura if x else cor, 0.004, 2, eixo='z', liso=False)
        if x:
            venezianas(p, x - 0.2, x + 0.2, 0.22, 0.4, 0.171, 5, cor, 'DeepBlack')
            parafs(p, quatro(x, 0.4, 0.171, 0.32, 0.22), 0.01, inox)
        else: puxador(p, x + 0.26, 0.42, 0.171, 0.12, 'Brass', True)
    p.cano([(-1.16, 0.84, 0.35), (-1.16, 0.86, 0.4), (1.16, 0.86, 0.4), (1.16, 0.84, 0.35)], 0.016, 'Brass', 8, 0.03)
    for x in (-0.58, 0, 0.58): p.cano([(x, 0.84, 0.34), (x, 0.86, 0.4)], 0.012, 'Brass', 6)
    incl = math.degrees(math.atan2(0.15, 0.44))
    with p.frame(0, 0.945, 0.14, 0, incl):
        p.torno([(0.2, -0.01), (0.215, 0.012), (0.205, 0.04), (0.175, 0.05), (0.165, 0.03)], 'SteelGrayDark', 24, (-0.86, 0, 0))
        p.torno([(0.168, 0.026), (0.16, 0.032)], 'LumeTeal', 24, (-0.86, 0, 0), em='g')
        for r in (0.055, 0.11): p.torno([(r, 0.03), (r, 0.0345), (r + 0.004, 0.0345), (r + 0.004, 0.03)], 'DeepBlack', 20, (-0.86, 0, 0), tampas=(False, False), em='d')
        p.barra((-0.86, 0.035, 0), (-0.76, 0.035, -0.11), 0.007, 0.003, 'LichGlow', em='g')
        for a in range(8): p.torno([(0.011, 0.04), (0.009, 0.06)], ('EyeWhite', 'Hazard')[a % 2], 6, (-0.86 + math.cos(math.tau * a / 8) * 0.192, 0, math.sin(math.tau * a / 8) * 0.192), em='d')
        for x in (0.34, 0.62):
            p.torno([(0.085, -0.01), (0.09, 0.0), (0.085, 0.02)], 'Brass', 18, (x, 0, 0.02))
            for s in (-1, 1): p.torno([(0.1, s * 0.035), (0.105, s * 0.04), (0.1, s * 0.05)], 'Brass', 18, (x, 0.04, 0.02), 'x')
            p.torno([(0.096, -0.034), (0.096, 0.034)], 'EyeWhite', 18, (x, 0.04, 0.02), 'x')
            p.cano([(x, 0.05, 0.02), (x, 0.2, 0.07 if x < 0.5 else -0.02), (x, 0.23, 0.08 if x < 0.5 else -0.023)], [0.012, 0.01, 0.01], 'Brass', 8)
            p.torno([(0.018, 0), (0.025, 0.012), (0.022, 0.035), (0.01, 0.045)], ('Red', 'Rubber')[x > 0.5], 10, (x, 0.22, 0.078 if x < 0.5 else -0.022))
        for q in range(12):
            x, z = -0.55 + (q % 6) * 0.115, -0.12 + (q // 6) * 0.075
            p.torno([(0.018, -0.004), (0.018, 0.006), (0.012, 0.01)], 'SteelGrayDark', 8, (x, 0, z), em='d')
            if q < 6: p.torno([(0.012, 0.008), (0.006, 0.018)], ('LightBladeRed', 'HotSpark', 'LightBladeGreen')[q % 3], 8, (x, 0, z), em='g')
            else: p.cano([(x, 0.006, z), (x, 0.035, z + 0.014 * (1 if q % 2 else -1))], 0.005, inox, 5, em='d')
        p.bloco(-0.56, -0.004, 0.06, 0.08, 0.004, 0.17, escura)
        for q in range(8): p.bloco(-0.53 + q * 0.077, 0.002, 0.08, -0.475 + q * 0.077, 0.016, 0.145, ('EyeWhite', 'EyeWhite', 'Hazard', 'EyeWhite', 'Red', 'EyeWhite', 'EyeWhite', 'TrinitLight')[q], 0.0, em='d')
        p.bloco(0.82, -0.004, -0.16, 1.14, 0.012, 0.17, 'WoodDark')
        p.bloco(0.84, 0.01, -0.14, 1.12, 0.017, 0.15, 'Paper')
    with p.frame(0, 1.165, -0.108, 0, -12):
        for q in range(6): manometro(p, -0.52 + q * 0.21, 0, 0, 0.068, -80 + q * 34, 'EyeWhite', 'Brass')
        for x in (0.82, 1.03): p.torno([(0.075, -0.005), (0.075, 0.012), (0.065, 0.02)], 'SteelGrayDark', 14, (x, 0, 0), 'z')
        for x in (0.82, 1.03):
            for r in range(3): p.bloco(x - 0.05, -0.035 + r * 0.028, 0.018, x + 0.05, -0.022 + r * 0.028, 0.0235, 'DeepBlack', em='d')
        p.bloco(-1.12, -0.07, -0.004, -0.72, 0.075, 0.012, escura, 0.006)
        p.bloco(-1.08, -0.02, 0.008, -0.86, 0.045, 0.0165, 'LumeTeal', em='g')
        for x in (-0.82, -0.765): botao(p, x, 0.01, 0.01, 0.018, 'Rubber')
    p.torno([(0.035, 1.33), (0.035, 1.345), (0.01, 1.352)], 'SteelGrayDark', 12, (-0.3, 0, -0.28))


@cid('piano', 1.54, 0.71, 1.30, 'piano de parede; pianista em +z')
def piano(p, rng, i):
    p.bloco(-0.74, 0.1, -0.35, 0.74, 1.26, 0.02, 'WoodDark', 0.015)
    p.bloco(-0.76, 1.26, -0.36, 0.76, 1.3, 0.05, 'WoodDark', 0.012)
    p.bloco(-0.74, 0.62, 0.02, 0.74, 0.7, 0.34, 'WoodDark', 0.012)
    for s in (-0.72, 0.72):
        p.bloco(s - 0.035, 0.62, 0.0, s + 0.035, 0.84, 0.35, 'WoodDark', 0.012)
        p.bloco(s - 0.035, 0.0, 0.24, s + 0.035, 0.64, 0.33, 'WoodDark', 0.012)
        p.bloco(s - 0.05, 0.0, -0.35, s + 0.05, 0.1, 0.35, 'WoodDark', 0.012)
    p.bloco(-0.68, 0.7, 0.12, 0.68, 0.735, 0.32, 'EyeWhite')
    for q in range(33): p.bloco(-0.672 + q * 0.041, 0.7355, 0.125, -0.67 + q * 0.041, 0.7365, 0.32, 'SteelGrayDark')
    for q in range(33):
        if q % 7 not in (2, 6): p.bloco(-0.643 + q * 0.041, 0.735, 0.12, -0.618 + q * 0.041, 0.748, 0.24, 'ClothBlack')
    p.bloco(-0.55, 0.85, 0.02, 0.55, 1.2, 0.032, 'WoodLight', 0.01)
    for s in (-0.18, 0.1): p.folha([[(s + x, 0.86 + y, 0.05 + 0.02 * (y < 0.1)) for x in (0, 0.2)] for y in (0, 0.27)], 'PlasterWhite', 0.004)
    for s in (-0.08, 0.08): p.bloco(s - 0.025, 0.05, 0.0, s + 0.025, 0.075, 0.12, 'Brass', 0.006)


@cid('microfone', 0.34, 0.34, 1.52, 'microfone de pé antigo, palco')
def microfone(p, rng, i):
    p.torno([(0.17, 0), (0.17, 0.02), (0.03, 0.05), (0.013, 0.09), (0.013, 1.32)], 'SteelGrayLight', 14)
    p.bloco(-0.045, 1.32, -0.035, 0.045, 1.52, 0.035, 'SteelGrayLight', 0.02)
    for q in range(4): p.bloco(-0.048, 1.35 + q * 0.04, -0.038, 0.048, 1.362 + q * 0.04, 0.038, 'MetalDark')


@cid('bateria', 1.62, 0.86, 1.23, 'bateria de baile; baterista em -z')
def bateria(p, rng, i):
    p.torno([(0.28, -0.17), (0.3, -0.17), (0.3, 0.17), (0.28, 0.17)], 'Velvet', 20, (0, 0.3, 0.32), 'z')
    p.torno([(0.285, 0.155), (0.28, 0.165)], 'PlasterCream', 20, (0, 0.3, 0.32), 'z')
    for x, z, y, r, h in ((-0.42, 0.0, 0.48, 0.19, 0.16), (0.46, -0.05, 0.32, 0.23, 0.36), (-0.19, 0.3, 0.66, 0.15, 0.17), (0.18, 0.3, 0.66, 0.15, 0.17)):
        p.torno([(r, y), (r + 0.012, y + 0.01), (r + 0.012, y + h - 0.01), (r, y + h)], 'Velvet', 18, (x, 0, z))
        p.torno([(r, y + h), (r - 0.01, y + h + 0.004)], 'PlasterCream', 18, (x, 0, z))
        if y > 0.4 and z < 0.2: p.cano([(x, 0, z), (x, y, z)], 0.014, inox, 6)
        if z < 0.2:
            for a in range(3): p.cano([(x + math.cos(a * 2.1) * 0.2, 0.01, z + math.sin(a * 2.1) * 0.2), (x + math.cos(a * 2.1) * (0.02 if y > 0.4 else 0.2), 0.34, z + math.sin(a * 2.1) * (0.02 if y > 0.4 else 0.2))], 0.011, inox, 6)
    for x, z, y in ((-0.62, 0.34, 1.12), (0.6, 0.36, 1.2)):
        p.cano([(x, 0, z), (x, y, z)], 0.012, inox, 6)
        p.torno([(0.012, y + 0.025), (0.06, y + 0.02), (0.2, y)], 'Brass', 18, (x, 0, z))
        for a in range(3): p.cano([(x + math.cos(a * 2.1) * 0.18, 0.01, z + math.sin(a * 2.1) * 0.18), (x, 0.3, z)], 0.01, inox, 6)


@cid('lustre_salao', 1.78, 1.78, 1.48, 'lustre de cristal do salão de baile', onde='teto', solido=None, luz=(0, -1.2, 0))
def lustreSalao(p, rng, i):
    p.torno([(0.0, 0), (0.16, -0.02), (0.16, -0.05), (0.03, -0.09)][::-1], 'Brass', 16)
    p.cano([(0, -0.05, 0), (0, -0.6, 0)], 0.018, 'Brass', 8)
    p.torno([(0.05, -0.78), (0.14, -0.7), (0.05, -0.58)], 'Brass', 16)
    for r, y, n in ((0.86, -0.98, 8), (0.5, -0.76, 6)):
        p.torno([(r - 0.02, y - 0.02), (r + 0.02, y - 0.02), (r + 0.02, y + 0.02), (r - 0.02, y + 0.02), (r - 0.02, y - 0.02)], 'Brass', 16, tampas=(False, False))
        for q in range(n):
            a = math.tau * q / n
            x, z = math.cos(a) * r, math.sin(a) * r
            p.torno([(0.022, y + 0.02), (0.022, y + 0.12)], 'EyeWhite', 8, (x, 0, z))
            p.torno([(0.01, y + 0.12), (0.032, y + 0.165), (0.002, y + 0.23)], 'LureGlow', 8, (x, 0, z), em='g')
            p.torno([(0.002, y - 0.2), (0.025, y - 0.13), (0.004, y - 0.03)], 'GlacierBlue', 6, (x, 0, z), em='c', liso=False)
    for q in range(6):
        a = math.tau * q / 6
        p.cano([(math.cos(a) * 0.05, -0.62, math.sin(a) * 0.05), (math.cos(a) * 0.5, -0.78, math.sin(a) * 0.5), (math.cos(a) * 0.86, -0.98, math.sin(a) * 0.86)], 0.012, 'Brass', 6)
    p.torno([(0.002, -1.48), (0.1, -1.3), (0.2, -1.1), (0.24, -0.96)], 'GlacierBlue', 12, em='c', liso=False)
    p.torno([(0.002, -1.2), (0.09, -1.1), (0.002, -1.0)], 'LureGlow', 10, em='g')
    p.cano([(0, -0.76, 0), (0, -1.02, 0)], 0.012, 'Brass', 6)


@cid('espreguicadeira', 0.68, 1.78, 0.95, 'espreguiçadeira de convés de madeira com lona e almofada; pés em +z', variantes=3)
def espreguicadeira(p, rng, i):
    cor, risca = (('ClothBlue', 'EyeWhite'), ('JumpOrange', 'PlasterCream'), ('PlasterMint', 'EyeWhite'))[i]
    for s in (-1, 1):
        x = s * 0.3
        ripa(p, (x, 0.02, -0.66), (x, 0.37, 0.06), 0.035, 0.05, 'WoodLight', 0.009)
        ripa(p, (x, 0.36, -0.1), (x, 0.37, 0.88), 0.035, 0.055, 'WoodLight', 0.009)
        ripa(p, (x * 0.9, 0.02, 0.8), (x * 0.9, 0.36, 0.34), 0.035, 0.05, 'WoodLight', 0.009)
        ripa(p, (x * 0.9, 0.3, 0.02), (x * 0.9, 0.9, -0.86), 0.035, 0.05, 'WoodLight', 0.009)
        ripa(p, (x, 0.34, 0.14), (x, 0.57, 0.17), 0.03, 0.04, 'WoodLight', 0.007)
        braco = [(x, 0.59 + 0.012 * math.sin(math.pi * k / 6), 0.25 - 0.72 * k / 6) for k in range(7)]
        p.aneis([[(q[0] - w, q[1] - 0.014, q[2]), (q[0] + w, q[1] - 0.014, q[2]), (q[0] + w, q[1] + 0.01, q[2]), (q[0] + w * 0.6, q[1] + 0.016, q[2]), (q[0] - w * 0.6, q[1] + 0.016, q[2]), (q[0] - w, q[1] + 0.01, q[2])] for q, w in zip(braco, (0.022, 0.044, 0.045, 0.038, 0.032, 0.028, 0.02))], 'WoodLight', liso=True)
        rebites(p, [(x + s * 0.018, 0.345, 0.05), (x + s * 0.018, 0.36, 0.36)], 'x', 0.016, 'Brass', s)
    for z, y in ((0.84, 0.37), (0.66, 0.135), (-0.5, 0.1)): tuboFino(p, [(-0.29, y, z), (0.29, y, z)], 0.016, 'WoodLight', 7)
    tuboFino(p, [(-0.29, 0.885, -0.84), (0.29, 0.885, -0.84)], 0.018, 'WoodLight', 7)
    perfil = [(-0.86, 0.905), (-0.83, 0.905), (-0.6, 0.735), (-0.35, 0.555), (-0.12, 0.415), (0.02, 0.385), (0.14, 0.392), (0.4, 0.382), (0.62, 0.39), (0.82, 0.405), (0.865, 0.395), (0.865, 0.36)]
    pele(p, [[(x, y - 0.012 * (1 - abs(x) / 0.255), z) for x in (-0.255, -0.17, -0.085, 0.0, 0.085, 0.17, 0.255)] for z, y in perfil], lambda a, j: risca if j in (1, 4) else cor, 0.012)
    with p.frame(0, 0.835, -0.665, 0, 36): travesseiro(p, (0, 0.03, 0), 0.44, 0.13, 0.22, risca, n=5, vies=cor)


@refaz('boia_navio', 0.76, 0.16, 0.76, 'boia salva-vidas com cabo, cintas e ganchos; base a 1,2 m', onde='parede', solido=None)
def boiaNavio(p, rng, i):
    n, c = 32, 0.075
    sec = lambda g, r=0.0: [((0.285 + (0.075 + r) * math.cos(t)) * math.cos(g), (0.285 + (0.075 + r) * math.cos(t)) * math.sin(g), c + (0.055 + r) * math.sin(t)) for t in [math.tau * w / 12 for w in range(12)]]
    [p.aneis([sec(math.tau * (q * 4 + k) / n) for k in range(5)], 'EyeWhite' if q % 2 else 'JumpOrange', (False, False), True) for q in range(8)]
    for q in range(4):
        g = math.tau * (q + 0.5) / 4
        p.aneis([sec(g - 0.07, -0.002), sec(g - 0.06, 0.004), sec(g + 0.06, 0.004), sec(g + 0.07, -0.002)], 'Rope', (False, False), True)
        a, b = g, g + math.tau / 4
        p.cano([(math.cos(a + (b - a) * t) * (0.364 + 0.012 * math.sin(math.pi * t)), math.sin(a + (b - a) * t) * (0.364 + 0.012 * math.sin(math.pi * t)), c + 0.02 + 0.012 * math.sin(math.pi * t)) for t in (0, 0.2, 0.4, 0.6, 0.8, 1)], 0.0085, 'Rope', 6)
    for s in (-1, 1):
        p.bloco(s * 0.1 - 0.02, -0.25, 0, s * 0.1 + 0.02, -0.12, 0.01, 'SteelGrayLight')
        p.cano([(s * 0.1, -0.19, 0.006), (s * 0.1, -0.2, 0.09), (s * 0.1, -0.193, 0.142), (s * 0.1, -0.17, 0.15)], 0.009, 'SteelGrayLight', 8, 0.02)
    p.bloco(-0.03, 0.2, 0, 0.03, 0.29, 0.024, 'SteelGrayLight', 0.0)


@refaz('arca_coletes', 1.74, 0.77, 0.77, 'arca de coletes salva-vidas com dobradiças, trincos e alças; convés', tampos=((0.77, -0.8, 0.8, -0.32, 0.32),))
def arcaColetes(p, rng, i):
    for x in (-0.68, 0.68): p.bloco(x - 0.05, 0, -0.32, x + 0.05, 0.07, 0.32, 'SteelGrayDark', 0.008)
    chapaR(p, 0, 0.06, 0, 1.64, 0.6, 0.66, 0.05, 'JumpOrange', 0.012, 3)
    chapaR(p, 0, 0.645, 0, 1.72, 0.05, 0.74, 0.06, 'EyeWhite', 0.012, 3)
    chapaR(p, 0, 0.69, 0, 1.64, 0.08, 0.68, 0.08, 'EyeWhite', 0.035, 3)
    for x in (-0.62, 0.62):
        p.bloco(x - 0.03, 0.08, 0.325, x + 0.03, 0.62, 0.338, 'HullRed', 0.0)
    for x in (-0.4, 0.4):
        p.bloco(x - 0.028, 0.56, 0.325, x + 0.028, 0.63, 0.345, 'SteelGrayLight', 0.006)
        p.bloco(x - 0.02, 0.58, 0.342, x + 0.02, 0.7, 0.378, 'SteelGrayDark', 0.006)
        p.torno([(0.022, x - 0.06), (0.022, x + 0.06)], 'SteelGrayDark', 10, (0, 0.65, -0.37), 'x')
    for s in (-1, 1):
        with p.frame(s * 0.82, 0.42, 0, 90 * s): p.cano([(-0.11, 0.03, -0.005), (-0.1, -0.02, 0.03), (0, -0.05, 0.036), (0.1, -0.02, 0.03), (0.11, 0.03, -0.005)], 0.012, 'Rope', 8)
    p.texto('COLETES', (0, 0.36, 0.3325), 0.16, 'EyeWhite', largura=0.95)


@fino('malas', 1.04, 0.72, 0.95, 'pilha de malas de viagem com chapéu', variantes=2)
def malas(p, rng, i):
    from OFICINA_acervo_cidade_comercio import malaDe
    y = 0
    for w, h, d, cor, esc, g, cinta, selos in ((1.0, 0.3, 0.6, 'Leather', 'BarkDark', 3, 'WoodDark', 0), (0.86, 0.26, 0.5, ('CastleBanner', 'VerdigrisDark')[i], 'BarkDark', -7, None, 0), (0.68, 0.22, 0.42, ('BossReserved05', 'ClothKhaki')[i], 'WoodDark', 9, 'BarkDark', 0)):
        with p.frame(0, y, 0, g): malaDe(p, w, h, d, cor, esc, 'Brass', cinta, selos)
        y += h + (0.004 if cinta else 0.0)
    n = 24
    f = lambda r, h, o=0.0: [(0.07 + math.cos(math.tau * k / n) * r, y + h + o * math.cos(2 * math.tau * k / n), math.sin(math.tau * k / n) * r * 0.9) for k in range(n)]
    p.aneis([f(0.16, 0.0), f(0.168, 0.01, 0.006), f(0.165, 0.016, 0.006), f(0.098, 0.016), f(0.092, 0.03), f(0.09, 0.055), f(0.082, 0.1), f(0.066, 0.118), f(0.03, 0.108), f(0.003, 0.104)], lambda q, k: 'CrabShell' if q in (4,) else 'DuneLight', liso=True)


@fino('mesa_baile', 0.92, 0.92, 1.07, 'mesa redonda com toalha até o chão e abajur baixo no meio', luz=(0, 1.0, 0), variantes=2, tampos=((0.77, -0.35, 0.35, -0.35, 0.35),))
def mesaBaile(p, rng, i):
    from OFICINA_acervo_cidade_comercio import toalhaDe
    toalhaDe(p, 0.38, 0.05, 0.77, ('ClothWhite', 'CharFur')[i], ('AgedGold', 'CastleBanner')[i], 9, 72, 0.066)
    p.torno([(0.24, 0), (0.24, 0.02), (0.06, 0.05), (0.045, 0.1), (0.045, 0.7), (0.1, 0.735)], 'WoodDark', 16)
    p.torno([(0.048, 0.768), (0.05, 0.776), (0.038, 0.784), (0.014, 0.792), (0.011, 0.82), (0.019, 0.84), (0.011, 0.86), (0.009, 0.94)], 'Brass', 14)
    n = 24
    s = lambda r, y: [(math.cos(math.tau * k / n) * r * (1 + 0.025 * (-1) ** k), y, math.sin(math.tau * k / n) * r * (1 + 0.025 * (-1) ** k)) for k in range(n)]
    p.aneis([s(0.094, 0.905), s(0.095, 0.912), s(0.078, 0.965), s(0.05, 1.04), s(0.049, 1.047), s(0.045, 1.046), s(0.088, 0.907)], lambda q, k: 'AgedGold' if q in (0, 3) else ('CastleBanner', 'FilterBand')[i], (False, False))
    p.torno([(0.09, 0.909), (0.002, 0.9095)], 'HotSpark', n, tampas=(False, False), em='g')
    p.torno([(0.046, 1.04), (0.002, 1.0405)], 'HotSpark', n, tampas=(False, False), em='g')
    p.torno([(0.008, 0.94), (0.004, 1.045), (0.009, 1.055), (0.003, 1.066)], 'Brass', 8)


@fino('cadeira_baile', 0.44, 0.48, 0.92, 'cadeira dourada de salão, encosto em -z', variantes=2, familia='assento')
def cadeiraBaile(p, rng, i):
    m, esc, pano, vies = 'AgedGold', 'AgedGoldDark', ('Velvet', 'ClothNavy')[i], ('CastleBannerDark', 'BossReserved02')[i]
    bambu = lambda pts, r: p.cano(pts, r, m, 8)
    def aneis(x, z0, z1, y0, y1, ns, r=0.0175):
        for t in ns: p.torno([(r * 0.7, -0.008), (r, -0.004), (r, 0.004), (r * 0.7, 0.008)], esc, 10, (x, y0 + (y1 - y0) * t, z0 + (z1 - z0) * t))
    for s in (-1, 1):
        bambu([(s * 0.2, 0, 0.21), (s * 0.19, 0.43, 0.18)], [0.011, 0.0155])
        aneis(s * 0.196, 0.205, 0.182, 0.0, 0.43, (0.1, 0.4, 0.7))
        bambu(suaveFina([(s * 0.195, 0, -0.232), (s * 0.186, 0.25, -0.195), (s * 0.182, 0.44, -0.178), (s * 0.176, 0.7, -0.2), (s * 0.17, 0.9, -0.236)], 2), 0.0145)
        aneis(s * 0.185, -0.186, -0.178, 0.3, 0.44, (0.0,))
        aneis(s * 0.178, -0.19, -0.2, 0.58, 0.7, (0.0, 1.0))
        p.torno([(0.0145, 0.895), (0.018, 0.903), (0.013, 0.914), (0.003, 0.92)], esc, 10, (s * 0.17, 0, -0.236))
        for y in (0.13, 0.25): bambu([(s * 0.196, y, 0.198), (s * 0.19, y, -0.206)], 0.008)
    for y in (0.13, 0.25): bambu([(-0.196, y, 0.2), (0.196, y, 0.2)], 0.008)
    bambu([(-0.19, 0.2, -0.205), (0.19, 0.2, -0.205)], 0.008)
    for y, z, r in ((0.6, -0.19, 0.0095), (0.72, -0.203, 0.0095), (0.875, -0.229, 0.013)): bambu([(-0.176, y, z), (0, y, z - 0.012), (0.176, y, z)], r)
    for k in range(5):
        x = -0.11 + k * 0.055
        bambu([(x, 0.72, -0.213), (x, 0.875, -0.239)], 0.0065)
        p.torno([(0.006, -0.01), (0.012, 0), (0.006, 0.01)], esc, 8, (x, 0.797, -0.226))
    for x in (-0.06, 0.0, 0.06): bambu([(x, 0.6, -0.2), (x, 0.72, -0.213)], 0.0065)
    p.aneis([[(u, y, v) for u, v in cantosFina(w, w * 0.96, 0.03, 2)] for y, w in ((0.415, 0.4), (0.42, 0.412), (0.438, 0.412), (0.443, 0.4))], m)
    almofadao(p, [(u, v) for u, v in cantosFina(0.395, 0.375, 0.05, 3)], 0.443, 0.045, pano, vies, gordo=0.5)


@refaz('beliche_bordo', 1.97, 0.85, 1.79, 'beliche de tripulação com guarda, escada, colchão e gavetão; comprido em x, encoste o lado -z', variantes=3)
def belicheBordo(p, rng, i):
    cor, escura, manta = 'Verdigris', 'VerdigrisDark', ('ClothNavy', 'ClothRed', 'ClothGreen')[i]
    for x in (-0.955, 0.955):
        for z in (-0.385, 0.385):
            p.bloco(x - 0.025, 0.0, z - 0.025, x + 0.025, 1.77, z + 0.025, cor, 0.007)
            p.bloco(x - 0.03, 1.76, z - 0.03, x + 0.03, 1.79, z + 0.03, escura, 0.006)
        for y in (0.42, 1.28, 1.6): p.bloco(x - 0.014, y, -0.37, x + 0.014, y + 0.07, 0.37, cor)
    for y in (0.36, 1.2):
        for z in (-0.39, 0.39): p.bloco(-0.94, y, z - 0.016, 0.94, y + 0.11, z + 0.016, cor, 0.006)
        p.bloco(-0.94, y + 0.05, -0.38, 0.94, y + 0.07, 0.38, escura)
        chapaR(p, 0, y + 0.068, 0, 1.86, 0.13, 0.73, 0.05, 'EyeWhite', 0.03, 2)
        n = 8
        linhas = []
        for q in range(n + 1):
            x = -0.935 + 1.36 * q / n
            o = lambda z: 0.004 * math.sin(x * 9 + z * 11 + y)
            linhas.append([(x, y + 0.115, 0.374), (x, y + 0.17, 0.376), (x, y + 0.205 + o(0.3), 0.33), (x, y + 0.208 + o(0.1), 0.1), (x, y + 0.208 + o(-0.1), -0.12), (x, y + 0.205 + o(-0.3), -0.33), (x, y + 0.17, -0.372), (x, y + 0.115, -0.37)])
        p.folha(linhas, manta, 0.012)
        p.folha([[(x, b + (0.006 if 1 < c < 6 else 0), d + (0.005 if c < 2 else -0.005 if c > 5 else 0)) for c, (_, b, d) in enumerate(linhas[-1])] for x in (0.3, 0.38, 0.44)], 'EyeWhite', 0.01)
        p.almofada((0.7, y + 0.235, 0.0), 0.32, 0.1, 0.54, 'EyeWhite', (rng.uniform(-3, 3), 0, -4), nx=4, nz=4)
    p.cano([(-0.9, 1.29, 0.395), (-0.9, 1.52, 0.395), (0.2, 1.52, 0.395), (0.2, 1.29, 0.395)], 0.012, inox, 8, 0.05)
    for x in (0.45, 0.78): p.cano([(x, 0, 0.415), (x, 1.36, 0.415), (x, 1.38, 0.39)], 0.012, inox, 8)
    for q in range(4): p.cano([(0.45, 0.26 + q * 0.28, 0.415), (0.78, 0.26 + q * 0.28, 0.415)], 0.011, inox, 8)
    p.bloco(-0.92, 0.0, -0.36, 0.92, 0.435, 0.33, 'WoodDark')
    for s in (-1, 1):
        chapaR(p, s * 0.46, 0.18, 0.328, 0.89, 0.02, 0.29, 0.015, 'WoodLight', 0.006, 1, eixo='z', liso=False)
        puxador(p, s * 0.46, 0.2, 0.348, 0.14, 'Brass', sai=0.02)


@refaz('armario_tripulante', 0.89, 0.52, 1.90, 'armário de aço de bordo, portas de canto redondo e alavanca', variantes=3)
def armarioTripulante(p, rng, i):
    cor, porta, fundo = (('VerdigrisDark', 'Verdigris', 'TrinitDark'), ('BossReserved05', 'RoofBlue', 'DeepBlack'), ('LeadGray', 'SteelGrayLight', 'DeepBlack'))[i]
    p.bloco(-0.41, 0, -0.22, 0.41, 0.09, 0.2, 'SteelGrayDark')
    p.bloco(-0.445, 0.08, -0.25, 0.445, 1.865, 0.215, cor, 0.012)
    p.cano([(-0.42, 1.86, 0.19), (-0.42, 1.888, 0.19), (0.42, 1.888, 0.19), (0.42, 1.86, 0.19)], 0.011, inox, 6, 0.02)
    p.cano([(-0.42, 1.86, -0.22), (-0.42, 1.888, -0.22), (0.42, 1.888, -0.22), (0.42, 1.86, -0.22)], 0.011, inox, 6, 0.02)
    for s in (-1, 1):
        x = s * 0.216
        chapaR(p, x, 0.97, 0.212, 0.415, 0.006, 1.73, 0.05, fundo, 0.002, 3, eixo='z', liso=False)
        chapaR(p, x, 0.97, 0.2155, 0.4, 0.0225, 1.71, 0.05, porta, 0.007, 3, eixo='z')
        z = 0.238
        venezianas(p, x - 0.11, x + 0.11, 1.52, 1.7, z, 5, porta, fundo)
        chapaR(p, x, 0.52, z - 0.003, 0.3, 0.008, 0.62, 0.035, cor, 0.004, 2, eixo='z', liso=False)
        for y in (0.28, 0.97, 1.66):
            dobradica(p, x + s * 0.2, y, z - 0.004, inox, 0.09, 0.009)
        h = x - s * 0.145
        p.torno([(0.027, -0.002), (0.027, 0.008), (0.013, 0.012), (0.013, 0.024)], inox, 12, (h, 1.06, z), 'z', em='d')
        p.barra((h, 1.075, z + 0.02), (h, 0.95, z + 0.024), 0.02, 0.01, inox, em='k')
        etiqueta(p, x, 1.4, z, 0.12, 0.05, 'Brass' if i == 0 else 'EyeWhite', False)
        p.texto(('A', 'B')[s > 0] + str(i + 1), (x, 1.4, z + 0.0075), 0.026, 'Rubber', em='d')
    if i == 1: p.bloco(0.2, 0.7, 0.244, 0.34, 0.88, 0.2475, 'Paper', em='d')


@fino('mala_aberta', 0.84, 0.92, 0.72, 'mala aberta com roupa dobrada saindo; tampa em -z', variantes=3)
def malaAberta(p, rng, i):
    from OFICINA_acervo_cidade_comercio import malaAbertaDe
    malaAbertaDe(p, 0.83, 0.17, 0.56, ('Leather', 'CastleBanner', 'DeepBlue')[i], ('BarkDark', 'BarkDark', 'WoodDark')[i], ('Bone', 'WormSkin', 'MummyCloth')[i], (('CrabRed', 'Bone', 'IceDark', 'EyeWhite'), ('BossReserved05', 'DeepSkin', 'EyeWhite', 'BlossomYellow'), ('BlossomYellow', 'EyeWhite', 'CrabShell', 'LabTeal'))[i])


@fino('retratos', 0.86, 0.03, 0.52, 'fotos e cartões presos na parede', onde='parede', solido=None, variantes=3)
def retratos(p, rng, i):
    for q in range(5):
        deitado = (q + i) % 2
        w, h = (0.17, 0.125) if deitado else (0.125, 0.165)
        x, y = -0.335 + 0.165 * q, 0.02 + 0.25 * ((q + i) % 2) + 0.045 * ((q * 2 + i) % 3)
        with p.frame(x, y + h / 2, 0, 0, 0, (q * 37 + i * 11) % 13 - 6):
            malhaFina(p, lambda u, v: (-w / 2 + w * u, h / 2 - h * v, 0.006 + 0.007 * (abs(2 * v - 1) ** 3) * (1 - 0.6 * (v < 0.5)) + 0.002 * abs(2 * u - 1) ** 2), 4, 4, 'CharLace', 0.0035)
            t = Pintura(p, -w / 2 + 0.01, -h / 2 + 0.022, w / 2 - 0.01, h / 2 - 0.01, 0.0135, 0.0012, 'd')
            cena = (q * 2 + i) % 5
            t.faixas(0, 1, (('GlacierIce', 'Ice', 'IceDark'), ('DuneShadow', 'DuneLight', 'Bone'), ('DuneLight', 'BruteLight', 'WormSkin'), ('JungleGrass', 'GlacierIce', 'IceDark'), ('OldBone', 'Bone', 'Bone'))[cena])
            if cena == 0: t.faixas(0, 0.35, ('WaterDeep', 'BossReserved07')); velaDaFoto(t, 0.5, 0.34, 1.0)
            elif cena == 2: t.bola(0.5, 0.4, 0.14, 'BlossomYellow', 16); t.ret(0, 0, 1, 0.4, 'BossReserved02'); t.ret(0.4, 0.2, 0.6, 0.24, 'BlossomYellow')
            else:
                gente = ((0.5, 1.0, 0),) if cena == 1 else ((0.33, 0.95, 1), (0.66, 1.05, 0)) if cena == 3 else ((0.25, 0.9, 0), (0.5, 0.75, 2), (0.76, 1.0, 1))
                for u, s, c in gente:
                    t.pol([(u - 0.17 * s, 0), (u + 0.17 * s, 0), (u + 0.14 * s, 0.32 * s), (u + 0.05 * s, 0.4 * s), (u - 0.05 * s, 0.4 * s), (u - 0.14 * s, 0.32 * s)], ('DeepBlue', 'CrabRed', 'PineLight')[c])
                    t.bola(u, 0.58 * s, 0.115 * s, ('BarkDark', 'WoodDark', 'DeepBlack')[c], 14)
                    t.bola(u, 0.545 * s, 0.09 * s, ('Skin', 'Skin', 'SkinDark')[c], 14)
            p.torno([(0.007, 0.01), (0.008, 0.016), (0.005, 0.02)], ('CrabShell', 'BlossomYellow', 'BossReserved07')[q % 3], 8, (0, h / 2 - 0.008, 0), 'z')
            p.torno([(0.002, 0.0), (0.002, 0.012)], cromado, 5, (0, h / 2 - 0.008, 0), 'z', em='d')


@cid('cartaz_navio', 0.72, 0.03, 1.00, 'cartaz de viagem: farol, praia ou baile', onde='parede', solido=None, variantes=3)
def cartazNavio(p, rng, i):
    p.bloco(-0.36, 0, 0, 0.36, 1.0, 0.012, 'EyeWhite')
    p.bloco(-0.33, 0.2, 0.012, 0.33, 0.97, 0.016, ('PlasterSky', 'PlasterPeach', 'ClothNavy')[i])
    p.torno([(0.13, 0.016), (0.128, 0.02)], ('PlasterCream', 'JumpOrange', 'LureGlow')[i], 14, (0.12, 0.74, 0), 'z')
    p.bloco(-0.33, 0.2, 0.016, 0.33, 0.4, 0.021, ('AirlinerTeal', 'Sandstone', 'Velvet')[i])
    p.prisma([(-0.2, 0.36), (-0.02, 0.36), (-0.06, 0.8), (-0.16, 0.8)], 'z', 0.02, 0.025, ('HullRed', 'PaintGreen', 'EyeWhite')[i])
    p.texto(('RUMO AO SUL', 'PRAIA GRANDE', 'BAILE A BORDO')[i], (0, 0.1, 0.0135), 0.085, 'ClothNavy', largura=0.62)


@fino('cortina_vigia', 1.10, 0.11, 1.00, 'cortininha no varão para vigia', onde='parede', solido=None, variantes=3)
def cortinaVigia(p, rng, i):
    cor, faixa = (('CastleBanner', 'AgedGold'), ('CharFur', 'BossReserved05'), ('BossReserved05', 'EyeWhite'))[i]
    p.cano([(-0.52, 0.95, 0.062), (0.52, 0.95, 0.062)], 0.0095, 'Brass', 9)
    for s in (-1, 1):
        ponta = [(0.01, 0.515), (0.017, 0.522), (0.02, 0.534), (0.012, 0.545), (0.002, 0.548)]
        p.torno(ponta if s > 0 else [(r, -x) for r, x in reversed(ponta)], 'Brass', 12, (0, 0.95, 0.062), 'x')
        p.torno([(0.022, 0), (0.022, 0.006), (0.008, 0.01), (0.008, 0.055)], 'Brass', 10, (s * 0.495, 0.95, 0), 'z')
        m, linhas = 20, []
        for y, x0, x1, g in ((0.012, 0.23, 0.485, 0.024), (0.05, 0.23, 0.485, 0.024), (0.075, 0.23, 0.485, 0.024), (0.3, 0.29, 0.48, 0.022), (0.42, 0.35, 0.475, 0.016), (0.55, 0.3, 0.48, 0.02), (0.9, 0.22, 0.485, 0.02), (0.935, 0.22, 0.485, 0.012), (0.975, 0.22, 0.485, 0.012)):
            a = [(s * (x1 + (x0 - x1) * k / m), 0.062 + g * math.sin(k * math.tau / 4) + g * 0.3 * math.sin(k * 0.8)) for k in range(m + 1)]
            linhas.append([(x, y, z + 0.003) for x, z in a] + [(x, y, z - 0.003) for x, z in reversed(a)])
        p.aneis(linhas, lambda q, k: faixa if q == 1 else cor, liso=True)
        p.aneis([[(s * (0.412 + math.cos(t) * a), y, 0.062 + math.sin(t) * a * 0.42) for t in (math.tau * k / 14 for k in range(14))] for y, a in ((0.4, 0.068), (0.404, 0.074), (0.436, 0.074), (0.44, 0.068))], faixa)


@fino('roupas_gancho', 1.12, 0.22, 0.95, 'cabide de parede com casaco, camisa e quepe; base a 0,9 m', onde='parede', solido=None, variantes=2)
def roupasGancho(p, rng, i):
    from OFICINA_acervo_cidade_comercio import roupaDe
    p.aneis([[(u, 0.9 + v, z) for u, v in cantosFina(1.08 - e, 0.11 - e, 0.02, 2)] for z, e in ((0, 0), (0.016, 0), (0.024, 0.014), (0.024, 0.03))], 'WoodDark')
    for x in (-0.35, -0.02, 0.3, 0.46):
        p.torno([(0.018, 0.022), (0.016, 0.028), (0.007, 0.03)], 'Brass', 12, (x, 0.9, 0), 'z')
        p.cano(suaveFina([(x, 0.9, 0.028), (x, 0.905, 0.075), (x, 0.93, 0.095), (x, 0.95, 0.092)], 2), 0.0065, 'Brass', 8)
        p.torno([(0.004, 0.945), (0.011, 0.952), (0.008, 0.963), (0.002, 0.966)], 'Brass', 10, (x, 0, 0.092))
    for x, tipo, cor, cor2, h, w in (((-0.35, 'casaco', 'DeepBlue', 'AgedGold', 0.8, 0.32), (-0.02, 'camisa', 'EyeWhite', 'WinterShade', 0.62, 0.29), (0.34, 'casaco', 'FilterBand', 'BruteDark', 0.78, 0.28)) if not i else ((-0.35, 'camisa', 'EyeWhite', 'WinterShade', 0.64, 0.3), (-0.02, 'casaco', 'CastleBanner', 'AgedGold', 0.74, 0.31), (0.34, 'camisa', 'ClothKhaki', 'Bone', 0.62, 0.27))):
        with p.frame(x, 0.852, 0.088): roupaDe(p, tipo, cor, cor2, h, w, 1)
    n = 22
    c = ('DeepBlue', 'EyeWhite')[i]
    f = lambda r, y, dz=0.0, q=0.86: [(0.46 + math.cos(math.tau * k / n) * r * 0.62, y, 0.105 + dz + math.sin(math.tau * k / n) * r * q) for k in range(n)]
    p.aneis([f(0.09, 0.9), f(0.092, 0.93), f(0.118, 0.955, 0.0), f(0.12, 0.965), f(0.09, 0.978), f(0.03, 0.98)], lambda q, k: 'DeepBlack' if q == 0 else c, liso=True)
    p.folha([[(0.46 + math.cos(a) * r * 0.62, y, 0.105 + math.sin(a) * r * 0.86) for a in (math.radians(g) for g in range(20, 161, 20))] for r, y in ((0.088, 0.908), (0.112, 0.895), (0.125, 0.878))], 'DeepBlack', 0.004)
    p.torno([(0.014, 0.0), (0.009, 0.006)], 'AgedGold', 8, (0.46, 0.925, 0.183), 'z', em='d')


@fino('mesa_bordo', 1.90, 1.46, 0.76, 'mesa de rancho com bancos presos no piso', variantes=2, tampos=((0.76, -0.9, 0.9, -0.32, 0.32),))
def mesaBordo(p, rng, i):
    tampo, assento, vies, m = ('DeepPale', 'CharFur')[i], ('CrabShell', 'JumpOrange')[i], ('CastleBannerDark', 'BruteDark')[i], 'SteelGrayDark'
    f = lambda y, w, d, r: [(u, y, v) for u, v in cantosFina(w, d, r, 4)]
    p.aneis([f(0.7, 1.84, 0.66, 0.07), f(0.708, 1.9, 0.72, 0.09), f(0.75, 1.9, 0.72, 0.09), f(0.758, 1.888, 0.708, 0.085), f(0.7565, 1.872, 0.692, 0.08)], lambda q, k: 'SteelGrayLight' if q < 3 else tampo)
    for x in (-0.6, 0.6):
        p.torno([(0.115, 0), (0.115, 0.014), (0.05, 0.022), (0.042, 0.05), (0.042, 0.64), (0.06, 0.665), (0.13, 0.7), (0.13, 0.706)], m, 18, (x, 0, 0))
        for k in range(6): p.torno([(0.012, 0.012), (0.012, 0.022), (0.006, 0.026)], 'SteelGrayLight', 6, (x + math.cos(k * math.tau / 6) * 0.092, 0, math.sin(k * math.tau / 6) * 0.092), em='d')
        varreFina(p, suaveFina([(x, 0.39, -0.57), (x, 0.3, -0.5), (x, 0.24, -0.3), (x, 0.225, 0.0), (x, 0.24, 0.3), (x, 0.3, 0.5), (x, 0.39, 0.57)], 3), 0.05, 0.05, m, r=0.012)
        p.torno([(0.055, -0.045), (0.055, 0.045)], m, 14, (x, 0.23, 0), em='k')
        for s in (-1, 1): p.bloco(x - 0.07, 0.392, s * 0.57 - 0.11, x + 0.07, 0.408, s * 0.57 + 0.11, m, 0.007)
    for s in (-1, 1):
        g = lambda y, w, d, r: [(u, y, s * 0.57 + v) for u, v in cantosFina(w, d, r, 4)]
        p.aneis([g(0.405, 1.8, 0.27, 0.05), g(0.41, 1.84, 0.3, 0.06), g(0.43, 1.84, 0.3, 0.06), g(0.433, 1.82, 0.28, 0.055)], 'SteelGrayLight')
        for k in range(3): almofadao(p, [(-0.605 + k * 0.605 + u, s * 0.57 + v) for u, v in cantosFina(0.598, 0.31, 0.05, 3)], 0.43, 0.042, assento, vies, gordo=0.25)


@fino('cadeira_bordo', 0.42, 0.46, 0.87, 'cadeira de alumínio de navio, encosto em -z', variantes=3, familia='assento')
def cadeiraBordo(p, rng, i):
    cor, vies, m = ('JumpOrange', 'AirlinerTeal', 'CrabShell')[i], ('BruteDark', 'VerdigrisDark', 'CharTongue')[i], 'SteelGrayLight'
    for s in (-1, 1):
        p.cano([(s * 0.196, 0.006, 0.212), (s * 0.176, 0.41, 0.165)], [0.0125, 0.0155], m, 10)
        p.cano(suaveFina([(s * 0.192, 0.006, -0.226), (s * 0.182, 0.22, -0.186), (s * 0.178, 0.42, -0.166), (s * 0.175, 0.62, -0.182), (s * 0.166, 0.79, -0.206), (s * 0.12, 0.848, -0.218), (0, 0.858, -0.226)], 3), 0.0135, m, 9)
        p.cano([(s * 0.186, 0.2, 0.19), (s * 0.184, 0.2, -0.19)], 0.0085, m, 7)
        for z in (0.212, -0.226): p.torno([(0.018, 0), (0.0175, 0.014), (0.014, 0.02)], 'Rubber', 10, (s * (0.196 if z > 0 else 0.192), 0, z))
        for y, z in ((0.4, 0.166), (0.4, -0.168)): p.torno([(0.018, -0.008), (0.018, 0.008)], 'SteelGrayDark', 10, (s * 0.177, y, z), em='d')
    p.cano([(-0.186, 0.28, 0.181), (0.186, 0.28, 0.181)], 0.0085, m, 7)
    for x in (-0.085, 0.0, 0.085):
        varreFina(p, suaveFina([(x, 0.43, -0.178), (x, 0.6, -0.192), (x, 0.76, -0.214), (x, 0.846, -0.223)], 2), 0.03, 0.008, m)
    p.aneis([[(u, y, v) for u, v in cantosFina(w, d, 0.04, 3)] for y, w, d in ((0.405, 0.35, 0.33), (0.412, 0.395, 0.375), (0.424, 0.4, 0.38), (0.43, 0.39, 0.37))], m)
    almofadao(p, [(u, v) for u, v in cantosFina(0.385, 0.365, 0.05, 3)], 0.43, 0.04, cor, vies, gordo=0.4)


@refaz('prateleira_bordo', 1.20, 0.43, 1.92, 'estante de aço com latas, caixas e galões, com borda de contenção', variantes=3)
def prateleiraBordo(p, rng, i):
    for x in (-0.57, 0.57):
        for z in (-0.185, 0.185):
            p.bloco(x - 0.018, 0.0, z - 0.018, x + 0.018, 1.92, z + 0.018, 'SteelGrayDark')
            p.bloco(x - 0.028, 0, z - 0.028, x + 0.028, 0.015, z + 0.028, 'Rubber', em='d')
        p.barra((x, 0.2, -0.18), (x, 0.95, 0.18), 0.012, 0.022, 'SteelGrayDark')
        p.barra((x, 1.05, 0.18), (x, 1.8, -0.18), 0.012, 0.022, 'SteelGrayDark')
    niveis = (0.12, 0.62, 1.12, 1.62)
    for y in niveis:
        p.bloco(-0.58, y, -0.2, 0.58, y + 0.028, 0.2, 'SteelGrayLight')
        for z in (-0.2, 0.2): p.bloco(-0.58, y - 0.012, z - 0.004, 0.58, y + 0.045, z + 0.004, 'SteelGrayLight')
        p.cano([(-0.57, y + 0.12, 0.2), (0.57, y + 0.12, 0.2)], 0.007, inox, 6)
    cores = ('LogLight', 'HullRed', 'TrinitMid', 'EyeWhite', 'BossReserved05', 'JumpOrange')
    for y in niveis[:3]:
        y += 0.0275
        x = -0.51
        while x < 0.36:
            t, cor = rng.random(), rng.choice(cores)
            if t < 0.42:
                r, h = rng.uniform(0.07, 0.085), rng.uniform(0.16, 0.24)
                p.torno([(r * 0.95, 0), (r, 0.008), (r, h * 0.94), (r * 0.94, h * 0.95), (r * 0.94, h), (r * 0.86, h), (r * 0.84, h - 0.012)], 'SteelGrayLight', 14, (x + r, y, 0.0))
                p.torno([(r * 1.01, h * 0.2), (r * 1.015, h * 0.22), (r * 1.015, h * 0.78), (r * 1.01, h * 0.8)], cor, 14, (x + r, y, 0.0), tampas=(False, False))
                x += r * 2 + 0.02
            elif t < 0.8:
                w, h = rng.uniform(0.2, 0.3), rng.uniform(0.18, 0.3)
                p.bloco(x, y, -0.14, x + w, y + h, 0.14, 'LogLight' if cor == 'EyeWhite' else cor, 0.006)
                p.bloco(x + w / 2 - 0.025, y + 0.007, -0.1485, x + w / 2 + 0.025, y + h + 0.005, 0.1485, 'PlankLight' if cor == 'LogLight' else 'Bone', em='d')
                etiqueta(p, x + w * 0.27, y + h * 0.6, 0.141, w * 0.3, 0.05, 'Paper', True, 'Paper')
                x += w + 0.02
            else:
                chapaR(p, x + 0.085, y, 0, 0.17, 0.24, 0.24, 0.03, cor, 0.02, 2)
                p.cano([(x + 0.085, y + 0.235, -0.07), (x + 0.085, y + 0.285, -0.05), (x + 0.085, y + 0.285, 0.03), (x + 0.085, y + 0.235, 0.05)], 0.011, cor, 8, 0.02)
                p.torno([(0.022, 0.235), (0.022, 0.262)], 'Rubber', 10, (x + 0.085, y, 0.085))
                x += 0.19


@refaz('leito_bordo', 2.07, 0.95, 1.91, 'leito de enfermaria com cortina em trilho; cabeceira em -x, encoste o lado -z', variantes=2)
def leitoBordo(p, rng, i):
    metal = 'WinterShade'
    for x, h in ((-0.99, 0.98), (0.99, 0.8)):
        p.cano([(x, 0.03, -0.4), (x, h, -0.4), (x, h, 0.4), (x, 0.03, 0.4)], 0.018, metal, 10, 0.08)
        p.bloco(x - 0.012, 0.44, -0.385, x + 0.012, h - 0.05, 0.385, 'EyeWhite', 0.006)
        for z in (-0.4, 0.4): p.torno([(0.028, 0), (0.028, 0.02), (0.02, 0.045)], 'Rubber', 10, (x, 0, z))
    for z in (-0.4, 0.4): p.bloco(-0.98, 0.4, z - 0.014, 0.98, 0.47, z + 0.014, metal, 0.006)
    p.bloco(-0.97, 0.42, -0.39, 0.97, 0.44, 0.39, 'SteelGrayLight')
    chapaR(p, 0, 0.438, 0, 1.92, 0.14, 0.78, 0.06, 'EyeWhite', 0.03, 2)
    cor = ('DeepPale', 'BossReserved03')[i]
    lencolDobras(p, -0.3, 0.95, -0.385, 0.4, 0.592, cor, 3 + i, 0.008, 0.012, 0.12, 12, 8)
    p.folha([[(x, 0.624, z) for z in (-0.38, 0, 0.395)] + [(x, 0.5, 0.415)] for x in (-0.38, -0.24)][::-1], 'EyeWhite', 0.012)
    p.almofada((-0.74, 0.625, 0.0), 0.34, 0.12, 0.58, 'EyeWhite', (2, 0, 4), nx=5, nz=5)
    for x in (-1.02, 1.02): p.cano([(x, 1.9, -0.44), (x, 1.9, 0.46)], 0.011, inox, 8)
    p.cano([(-1.02, 1.9, 0.46), (1.02, 1.9, 0.46)], 0.011, inox, 8)
    for x in (-1.02, 1.02):
        p.cano([(x, 0.42, -0.44), (x, 1.9, -0.44)], 0.012, inox, 8)
        p.bloco(x - 0.045 if x > 0 else x - 0.012, 0.44, -0.452, x + 0.012 if x > 0 else x + 0.045, 0.48, -0.395, 'SteelGrayDark')
    panoPregas(p, ((0.42, 0.46), (0.99, 0.46)), 0.38, 1.87, cor, 0.035, 9, 0.007, 36, 2)
    for q in range(9): argolaCano(p, (0.43 + q * 0.068, 1.89, 0.46), 0.018, 0.003, 'SteelGrayDark', 'x', 8, 4, 'd')


@fino('cama_camarote', 1.58, 2.12, 1.05, 'cama de camarote com gavetas, cabeceira em -z', variantes=2)
def camaCamarote(p, rng, i):
    m, f = ('WoodDark', 'RoofShingle')[i], ('RoofShingle', 'PlankLight')[i]
    p.bloco(-0.7, 0, -0.98, 0.7, 0.07, 0.98, 'RootDark')
    p.bloco(-0.74, 0.06, -1.0, 0.74, 0.4, 1.02, m, 0.01)
    for s in (-1, 1): p.bloco(s * 0.745 - 0.018, 0.38, -1.0, s * 0.745 + 0.018, 0.47, 1.03, m, 0.01)
    p.bloco(-0.74, 0.38, 1.0, 0.74, 0.47, 1.036, m, 0.01)
    laminaFina(p, [(-0.775, 0), (0.775, 0), (0.775, 0.86), (0.72, 0.95), (0.45, 1.02), (0, 1.045), (-0.45, 1.02), (-0.72, 0.95), (-0.775, 0.86)], 0.055, m, lambda u, v, t: (u, v, -1.05 + t), 0.012)
    for s in (-1, 1): frisa(p, s * 0.37 - 0.32, 0.6, s * 0.37 + 0.32, 0.9, ((0, -0.997), (0, -0.986), (0.012, -0.984), (0.022, -0.992)), f)
    for s in (-1, 1):
        for z in (-0.5, 0.0, 0.5):
            with p.frame(s * 0.74, 0, z, 90 * s):
                p.bloco(-0.235, 0.1, -0.004, 0.235, 0.34, 0.012, f, 0.006)
                frisa(p, -0.21, 0.125, 0.21, 0.315, ((0, 0.011), (0.002, 0.016), (0.008, 0.016), (0.01, 0.011)), m, em='d')
                p.aneis([[(u, 0.22 + v, z_) for u, v in cantosFina(a, b, 0.012, 2)] for z_, a, b in ((0.01, 0.1, 0.045), (0.017, 0.096, 0.041), (0.017, 0.078, 0.026), (0.011, 0.074, 0.022))], 'Brass')
    c = (('DeepBlue', 'AgedGold'), ('CastleBanner', 'AgedGold'))[i]
    camaDe(p, 1.42, -0.98, 1.0, 0.4, 0.19, 'EyeWhite', c[0], lambda q: c[1] if q in (1, 12) else c[0], -0.38, ((-0.35, 0.62), (0.35, 0.62)), 0.13)


@refaz('tambores_tres', 1.25, 1.21, 0.88, 'três tambores soltos')
def tamboresTres(p, rng, i):
    for x, z, cor, g, s in ((-0.33, -0.31, 'BossReserved07', 20, None), (0.33, -0.29, 'HullRed', -35, 'fogo'), (0.02, 0.31, 'TrinitMid', 10, 'gota')): tamborAco(p, x, 0, z, g, cor, s)


@refaz('radar_ponte', 0.73, 0.67, 1.26, 'mesa de radar com capuz e tela redonda; operador em +z')
def radarPonte(p, rng, i):
    cor, escura = 'VerdigrisDark', 'TrinitDark'
    p.bloco(-0.3, 0, -0.29, 0.3, 0.08, 0.2, 'MetalDark')
    q4 = lambda w, d, y, z=0.0: [(a, y, z + c) for a, c in redondo(w, d, 0.05, 2)]
    p.aneis([q4(0.62, 0.58, 0.07, -0.03), q4(0.62, 0.58, 0.72, -0.03), q4(0.66, 0.62, 0.8, -0.02), q4(0.66, 0.62, 0.88, -0.02)], cor, liso=False)
    chapaR(p, 0, 0.42, 0.252, 0.46, 0.014, 0.5, 0.03, escura, 0.004, 2, eixo='z', liso=False)
    venezianas(p, -0.16, 0.16, 0.24, 0.42, 0.266, 5, cor, 'DeepBlack')
    puxador(p, 0, 0.56, 0.266, 0.16, 'Brass')
    parafs(p, quatro(0, 0.42, 0.266, 0.2, 0.22), 0.01, inox)
    with p.frame(0, 0.97, 0.0, 0, 28):
        p.torno([(0.27, -0.16), (0.32, -0.05), (0.325, 0.02), (0.3, 0.05), (0.27, 0.055), (0.245, 0.02)], 'SteelGrayDark', 26)
        p.torno([(0.25, 0.018), (0.24, 0.026)], 'LumeTeal', 26, em='g')
        for r in (0.08, 0.16): p.torno([(r, 0.024), (r, 0.03), (r + 0.005, 0.03), (r + 0.005, 0.024)], 'DeepBlack', 24, tampas=(False, False), em='d')
        for a in (0, 90): p.barra((-math.cos(math.radians(a)) * 0.235, 0.0275, -math.sin(math.radians(a)) * 0.235), (math.cos(math.radians(a)) * 0.235, 0.0275, math.sin(math.radians(a)) * 0.235), 0.004, 0.003, 'DeepBlack', em='d')
        p.barra((0, 0.031, 0), (0.15, 0.031, -0.17), 0.009, 0.003, 'LichGlow', em='g')
        for x, z in ((0.09, -0.1), (-0.12, -0.05), (-0.05, 0.13)): p.torno([(0.012, 0.026), (0.008, 0.0325)], 'LichGlow', 6, (x, 0, z), em='g')
        aba = lambda y, r: [(math.cos(math.radians(a)) * r, y, -math.sin(math.radians(a)) * r) for a in range(-10, 191, 20)]
        p.folha([aba(0.04, 0.3), aba(0.1, 0.302), aba(0.165, 0.29)], 'Rubber', 0.01)
        for a in range(7):
            g = math.radians(30 + a * 20)
            p.torno([(0.016, 0.046), (0.015, 0.07), (0.01, 0.075)], ('Rubber', 'EyeWhite', 'Rubber', 'Red', 'Rubber', 'EyeWhite', 'Rubber')[a], 8, (math.cos(g) * 0.288, 0, math.sin(g) * 0.288), em='d')
    for s in (-1, 1): p.cano([(s * 0.32, 0.76, 0.12), (s * 0.35, 0.79, 0.12), (s * 0.35, 0.79, -0.16), (s * 0.32, 0.76, -0.16)], 0.012, 'Brass', 6, 0.03)
    p.cano([(-0.2, 0.3, -0.31), (-0.2, 0.3, -0.35), (-0.2, 0.0, -0.35)], 0.018, 'Rubber', 8, 0.03)


@refaz('corrimao_navio', 1.98, 0.11, 0.09, 'corrimão de corredor em consoles de latão; base a 0,9 m', onde='parede', solido=None)
def corrimaoNavio(p, rng, i):
    p.cano([(-0.98, 0.065, 0.08), (0.98, 0.065, 0.08)], 0.022, 'WoodLight', 12)
    for s in (-1, 1): p.torno([(0.024, s * 0.955), (0.026, s * 0.96), (0.026, s * 0.982), (0.016, s * 0.99)], 'Brass', 12, (0, 0.065, 0.08), 'x')
    for x in (-0.76, 0.0, 0.76):
        p.torno([(0.032, 0), (0.032, 0.006), (0.02, 0.012)], 'Brass', 14, (x, 0.034, 0), 'z')
        p.cano([(x, 0.034, 0.008), (x, 0.03, 0.05), (x, 0.044, 0.08)], 0.009, 'Brass', 8, 0.02)
        p.torno([(0.0235, x - 0.022), (0.026, x - 0.018), (0.026, x + 0.018), (0.0235, x + 0.022)], 'Brass', 12, (0, 0.065, 0.08), 'x', (False, False))


@cid('planta_navio', 1.70, 0.06, 0.85, 'planta do navio na parede; base a 1,3 m', onde='parede', solido=None)
def plantaNavio(p, rng, i):
    p.bloco(-0.85, 0, 0, 0.85, 0.85, 0.02, 'WoodDark')
    p.bloco(-0.8, 0.05, 0.02, 0.8, 0.8, 0.036, 'EyeWhite')
    for y, cor in ((0.62, 'DeepBlue'), (0.42, 'VerdigrisDark'), (0.22, 'HullRed')):
        p.prisma([(-0.72, y), (-0.5, y - 0.065), (0.6, y - 0.065), (0.7, y - 0.02), (0.7, y + 0.02), (0.6, y + 0.065), (-0.5, y + 0.065)][::-1], 'z', 0.036, 0.044, cor)
        for x in (-0.35, -0.05, 0.25, 0.5): p.bloco(x, y - 0.04, 0.044, x + 0.16, y + 0.04, 0.052, 'PlasterCream')
    p.texto('PLANTA DE BORDO', (0, 0.735, 0.0375), 0.05, 'ClothNavy')


@cid('carro_lona', 2.09, 4.39, 1.60, 'carro coberto de lona e amarrado', variantes=2)
def carroLona(p, rng, i):
    perfil = [(0.42, -2.15), (0.9, -2.0), (1.0, -1.35), (1.52, -0.85), (1.56, 0.35), (1.05, 1.0), (0.95, 1.95), (0.45, 2.15)]
    linhas = [[(-0.98 - 0.03 * (q % 2), 0.12, z * 1.02), (-0.92, y * 0.72, z), (-0.66, y, z), (0, y + 0.03, z), (0.66, y, z), (0.92, y * 0.72, z), (0.98 + 0.03 * (q % 2), 0.12, z * 1.02)] for q, (y, z) in enumerate(perfil)]
    p.folha(linhas, ('Canvas', 'KhakiDark')[i], 0.03)
    p.bloco(-0.85, 0.02, -2.0, 0.85, 0.4, 2.0, 'DeepBlack')
    for x in (-0.82, 0.62):
        for z in (-1.35, 1.35): p.torno([(0.3, x), (0.3, x + 0.2)], 'Rubber', 10, (0, 0.3, z), 'x')
    for z in (-0.95, 0.75): p.cano([(-1.03, 0.05, z), (-0.95, 1.05, z), (-0.6, 1.6, z), (0.6, 1.6, z), (0.95, 1.05, z), (1.03, 0.05, z)], 0.02, 'Hazard', 4)


@refaz('calha_navio', 1.20, 0.24, 0.14, 'luminária estanque de navio com difusor e presilhas', onde='teto', solido=None, luz=(0, -0.4, 0))
def calhaNavio(p, rng, i):
    for x in (-0.4, 0.4): p.bloco(x - 0.035, -0.014, -0.115, x + 0.035, 0, 0.115, 'SteelGrayDark')
    p.prisma([(-0.085, -0.01), (0.085, -0.01), (0.112, -0.03), (0.112, -0.06), (-0.112, -0.06), (-0.112, -0.03)], 'x', -0.57, 0.57, 'SteelGrayLight', encolhe=0.008)
    p.bloco(-0.575, -0.071, -0.118, 0.575, -0.058, 0.118, 'SteelGrayDark')
    arco = lambda x, e: [(x, -0.07 - 0.066 * e * math.sin(math.pi * q / 7) ** 0.75, math.cos(math.pi * q / 7) * 0.104 * (0.9 + 0.1 * e)) for q in range(8)]
    p.aneis([arco(-0.562, 0.35), arco(-0.54, 0.9), arco(-0.5, 1), arco(0.5, 1), arco(0.54, 0.9), arco(0.562, 0.35)], 'LabWhite', liso=True, em='g')
    for x in (-0.46, 0.0, 0.46):
        for s in (-1, 1):
            p.bloco(x - 0.014, -0.082, *ordena(s * 0.108, s * 0.12)[:1], x + 0.014, -0.034, ordena(s * 0.108, s * 0.12)[1], 'MetalLight', em='d')
        p.cano([(x, -0.075, -0.112), *[(x, y - 0.002, z * 1.03) for _, y, z in arco(x, 1)[6:0:-1]], (x, -0.075, 0.112)], 0.004, 'MetalLight', 4, em='d')
    p.torno([(0.016, 0.565), (0.016, 0.58), (0.022, 0.582), (0.022, 0.594), (0.012, 0.6)], 'Brass', 8, (0, -0.036, 0), 'x', em='d')
    p.torno([(0.018, -0.565), (0.018, -0.59), (0.01, -0.6)], 'SteelGrayDark', 8, (0, -0.036, 0), 'x', em='d')


@refaz('caixa_carga', 0.93, 0.89, 0.90, 'caixote de carga de tábuas com cantoneiras e marca pintada; não é caixa de saque', tampos=((0.9, -0.4, 0.4, -0.4, 0.4),), variantes=3)
def caixaCarga(p, rng, i):
    claro_, medio, escuro_ = (('PlankLight', 'LogLight', 'WoodDark'), ('WoodLight', 'PlankLight', 'PlankDark'), ('LogLight', 'PlankLight', 'WoodDark'))[i]
    p.bloco(-0.395, 0.1, -0.395, 0.395, 0.85, 0.395, 'RootDark')
    for x in (-1, 1):
        for z in (-1, 1): p.bloco(ordena(x * 0.39, x * 0.433)[0], 0.086, ordena(z * 0.39, z * 0.433)[0], ordena(x * 0.39, x * 0.433)[1], 0.868, ordena(z * 0.39, z * 0.433)[1], escuro_)
    for x in (-0.33, 0, 0.33): p.bloco(x - 0.05, 0, -0.43, x + 0.05, 0.085, 0.43, escuro_, 0.007)
    for g in range(4):
        with p.frame(0, 0, 0, g * 90):
            for q in range(5):
                y = 0.092 + q * 0.156
                p.bloco(-0.405, y, 0.385, 0.405, y + 0.148, 0.412, (claro_, medio)[(q * 2) % 3 == 0], 0.0)
            for x in (-0.355, 0.355): p.bloco(x - 0.05, 0.088, 0.41, x + 0.05, 0.87, 0.436, escuro_, 0.007)
            for y in (0.09, 0.775): p.bloco(-0.304, y, 0.41, 0.304, y + 0.095, 0.434, escuro_, 0.007)
            if g % 2: p.barra((-0.29, 0.2, 0.42), (0.29, 0.76, 0.42), 0.085, 0.018, escuro_)
            else:
                p.texto(('PORTO|COQUEIRO', 'FRAGIL', 'CARGA')[i].split('|')[0], (0, 0.5, 0.4145), 0.085, 'Rubber', em='d', largura=0.46)
                p.texto(('COQUEIRO', 'LADO P/ CIMA', 'N. 0%d' % (17 + g))[i], (0, 0.375, 0.4145), 0.05, 'Rubber', em='d', largura=0.46)
            parafs(p, [(s * 0.355, y, 0.436) for s in (-1, 1) for y in (0.14, 0.82)], 0.009, 'SteelGrayDark')
    for q in range(5): p.bloco(-0.43, 0.86, -0.43 + q * 0.173, 0.43, 0.884, -0.262 + q * 0.173, (claro_, medio)[q % 2])
    for x in (-0.36, 0.36): p.bloco(x - 0.04, 0.88, -0.41, x + 0.04, 0.9, 0.41, escuro_, 0.006)
    for x in (-1, 1):
        for z in (-1, 1):
            for y in (0.09, 0.8): p.bloco(ordena(x * 0.442, x * 0.35)[0], y, ordena(z * 0.442, z * 0.35)[0], ordena(x * 0.442, x * 0.35)[1], y + 0.065, ordena(z * 0.442, z * 0.35)[1], 'SteelGrayDark')


@refaz('lampada_bordo', 0.23, 0.21, 0.24, 'tartaruga de convés com vidro, aro e grade; base a 2,3 m', onde='parede', solido=None, luz=(0, 0.13, 0.4))
def lampadaBordo(p, rng, i):
    y, aco_ = 0.12, 'SteelGrayDark'
    forma = lambda w, h, z: [(a, y + c, z) for a, c, _ in oval(w, h, 0, 14)]
    p.aneis([forma(0.222, 0.236, 0), forma(0.228, 0.24, 0.006), forma(0.228, 0.24, 0.028), forma(0.206, 0.218, 0.036), forma(0.19, 0.202, 0.06), forma(0.18, 0.192, 0.068), forma(0.158, 0.17, 0.066)], aco_, liso=True)
    p.aneis([forma(0.162, 0.174, 0.058), forma(0.16, 0.172, 0.1), forma(0.14, 0.15, 0.142), forma(0.09, 0.1, 0.168), forma(0.03, 0.034, 0.176)], 'LureGlow', liso=True, em='g')
    p.cano(forma(0.186, 0.198, 0.112), 0.0055, aco_, 5, fechado=True)
    for x in (-0.045, 0.045): p.cano([(x, y - 0.092, 0.064), (x, y - 0.09, 0.115), (x, y - 0.062, 0.172), (x, y, 0.2), (x, y + 0.062, 0.172), (x, y + 0.09, 0.115), (x, y + 0.092, 0.064)], 0.0065, aco_, 5)
    p.cano([(-0.088, y, 0.064), (-0.086, y, 0.12), (-0.05, y, 0.188), (0.05, y, 0.188), (0.086, y, 0.12), (0.088, y, 0.064)], 0.0065, aco_, 5)
    parafs(p, quatro(0, y, 0.03, 0.088, 0.09), 0.01, 'MetalLight')


@fino('lampada_porao', 0.34, 0.34, 0.60, 'refletor pendurado de porão, com grade', onde='teto', solido=None, luz=(0, -0.7, 0), variantes=2)
def lampadaPorao(p, rng, i):
    cor = ('SteelGrayDark', 'PaintGreen')[i]
    p.torno([(0.05, 0), (0.05, -0.012), (0.03, -0.02)], 'SteelGrayDark', 14)
    p.cano([(math.cos(a) * 0.018, -0.032 + math.sin(a) * 0.018, 0) for a in (math.tau * k / 10 for k in range(10))], 0.0055, 'SteelGrayLight', 6, fechado=True)
    for k in range(6):
        c = [(math.cos(a) * 0.014, -0.07 - k * 0.036 + math.sin(a) * 0.025, 0) for a in (math.tau * q / 8 for q in range(8))]
        p.cano([(z, y, x) if k % 2 == 0 else (x, y, z) for x, y, z in c], 0.0045, 'SteelGrayLight', 5, fechado=True)
    p.cano([(math.cos(a) * 0.018, -0.285 + math.sin(a) * 0.018, 0) for a in (math.tau * k / 10 for k in range(10))], 0.0055, 'SteelGrayLight', 6, fechado=True)
    p.cano(suaveFina([(0.02, -0.01, 0.02), (0.045, -0.1, 0.03), (0.03, -0.22, 0.03), (0.02, -0.31, 0.015)], 3), 0.005, 'ClothBlack', 6)
    p.torno([(0.016, -0.295), (0.035, -0.305), (0.05, -0.32), (0.05, -0.36), (0.058, -0.366), (0.058, -0.378), (0.07, -0.395), (0.12, -0.44), (0.155, -0.495), (0.168, -0.53), (0.17, -0.545), (0.164, -0.548), (0.15, -0.505), (0.11, -0.45), (0.05, -0.41)], lambda q, k: cor if q < 10 else 'EyeWhite', 24)
    for k in range(8): p.barra((math.cos(k * math.tau / 8) * 0.05, -0.322, math.sin(k * math.tau / 8) * 0.05), (math.cos(k * math.tau / 8) * 0.05, -0.36, math.sin(k * math.tau / 8) * 0.05), 0.006, 0.014, cor, em='d')
    p.torno([(0.03, -0.41), (0.055, -0.45), (0.066, -0.49), (0.055, -0.53), (0.02, -0.55), (0.002, -0.552)], 'LureGlow', 14, em='g')
    for k in range(4):
        a = math.pi * k / 4
        p.cano([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((-0.166, -0.54), (-0.12, -0.575), (0, -0.592 - 0.001 * k), (0.12, -0.575), (0.166, -0.54))], 0.004, 'SteelGrayLight', 5)
    p.cano([(math.cos(math.tau * k / 20) * 0.115, -0.577, math.sin(math.tau * k / 20) * 0.115) for k in range(20)], 0.004, 'SteelGrayLight', 5, fechado=True)


@refaz('luz_vermelha', 0.20, 0.17, 0.20, 'luz de emergência vermelha com aro e grade; base a 2,2 m', onde='parede', solido=None, luz=(0, 0.1, 0.4))
def luzVermelha(p, rng, i):
    c = (0, 0.1, 0)
    chapaR(p, 0, 0.1, 0, 0.2, 0.034, 0.2, 0.03, 'SteelGrayDark', 0.007, 3, eixo='z')
    p.torno([(0.09, 0.03), (0.09, 0.044), (0.083, 0.052), (0.07, 0.05)], 'LeadGray', 16, c, 'z')
    p.torno([(0.068, 0.045), (0.069, 0.082), (0.058, 0.118), (0.034, 0.138), (0.008, 0.143)], 'NadirRed', 14, c, 'z', em='g')
    argolaCano(p, (0, 0.1, 0.09), 0.079, 0.005, 'MetalLight', 'z', 14, 5)
    for a in (0, 60, 120):
        u, v = math.cos(math.radians(a)), math.sin(math.radians(a))
        p.cano([(u * r, 0.1 + v * r, z) for r, z in ((-0.081, 0.046), (-0.079, 0.095), (-0.06, 0.136), (-0.02, 0.158), (0.02, 0.158), (0.06, 0.136), (0.079, 0.095), (0.081, 0.046))], 0.005, 'MetalLight', 5)
    parafs(p, quatro(0, 0.1, 0.034, 0.081, 0.081), 0.009, 'MetalLight')


def carroAmarrado(b, i=0, modelo='carro'):
    cor = ('PlasterMint', 'TimberRed', 'PlasterSky', 'PlasterCream')[i % 4]
    antes = len(b.m.bm.faces)
    carcaca(b.m, 0, 0, 0, modelo, cor, False, y=0.06, solido=False, seed=5 + i)
    faces_ = list(b.m.bm.faces)[antes:]
    for f in faces_: f.normal_update()
    bmesh.ops.remove_doubles(b.m.bm, verts=list({v for f in faces_ for v in f.verts}), dist=0.0005)
    faces_ = [f for f in list(b.m.bm.faces)[antes:] if f.is_valid]
    bmesh.ops.dissolve_limit(b.m.bm, angle_limit=math.radians(17), use_dissolve_boundaries=False, verts=list({v for f in faces_ for v in f.verts}), edges=list({a for f in faces_ for a in f.edges}), delimit={'MATERIAL'})
    for f in list(b.m.bm.faces)[antes:]:
        f.normal_update()
        if b.m.slots[f.material_index] == 'ClothBlack' and abs(f.normal.y) > 0.9 and f.calc_area() > 0.02: b.m.bm.faces.remove(f)
    k = b.m
    k.quad((-0.78, 0.262, -2.1), (-0.78, 0.262, 2.1), (0.78, 0.262, 2.1), (0.78, 0.262, -2.1), 'Black')
    k.tijolo(-1.1, 0, -2.3, 1.1, 0.05, 2.3, 'PlankDark')
    for z in (-1.75, 1.75):
        for s in (-1, 1):
            k.tijolo(s * 0.95 - 0.12, 0.05, z - 0.12, s * 0.95 + 0.12, 0.09, z + 0.12, 'SteelGrayDark')
            k.tube((s * 1.0, 0.08, z), (s * 0.62, 0.42, z * 0.86), 0.02, None, 5, 'Hazard')


peca('carro_amarrado', 2.2, 4.6, 1.75, familia='cidade', variantes=4)(carroAmarrado)
descricoes['carro_amarrado'] = 'carro antigo preso com cintas no porão; frente em +z'

if __name__ == '__main__':
    trabalha(__file__, {
        'navio_grande': ['motor_navio', 'caldeira', 'console_ponte', 'mesa_cartas', 'telegrafo'],
        'navio_baile': ['piano', 'microfone', 'bateria', 'lustre_salao', 'mesa_baile', 'espreguicadeira', 'boia_navio', 'arca_coletes', 'malas', 'carro_amarrado', 'cadeira_baile', 'calha_navio', 'caixa_carga', 'lampada_bordo', 'lampada_porao'],
        'navio_bordo': ['beliche_bordo', 'armario_tripulante', 'mala_aberta', 'retratos', 'cartaz_navio', 'cortina_vigia', 'roupas_gancho', 'mesa_bordo', 'cadeira_bordo', 'prateleira_bordo', 'leito_bordo', 'cama_camarote', 'tambores_tres', 'radar_ponte', 'corrimao_navio', 'planta_navio', 'carro_lona']})
