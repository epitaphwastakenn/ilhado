from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_ferragem import refaz, ordena, paraf, parafs, quatro, venezianas, puxador, etiqueta, telaFina, farpado, manometro, argolaCano, chapaR, lateralArcos, carroceria, arcoRoda, vidroLado, farol

teal, laranja, creme = 'AirlinerTeal', 'AirlinerOrange', 'PlasterCream'
coresMala = ('Leather', 'ClothNavy', 'TimberRed', 'PaintGreen', 'ClothKhaki', 'AirlinerTeal', 'ClothBlack', 'PlasterOchre')
voos = (('CA 204', 'PORTO COQUEIRO', '07:40', 'PARTIU'), ('CA 118', 'BAÍA DO SOL', '08:15', 'PARTIU'), ('CA 310', 'SERRA AZUL', '09:05', 'CANCELADO'), ('CA 052', 'ILHA DAS GARÇAS', '09:30', 'CANCELADO'), ('CA 777', 'CAPITAL', '10:10', 'EMBARQUE'), ('CA 421', 'ENSEADA VERDE', '10:45', 'CANCELADO'), ('CA 096', 'PONTA NEGRA', '11:20', 'CANCELADO'), ('CA 233', 'CAPITAL', '12:00', 'CANCELADO'))


def malaEm(p, x, y, z, w, h, d, cor, giro=0, deitada=False):
    correia = 'Leather' if cor != 'Leather' else 'RootDark'
    with p.frame(x, y, z, giro):
        chapaR(p, 0, 0, 0, w, h, d, 0.035, cor, 0.014, 2)
        if deitada:
            for t in (0.42, 0.58): p.cano([(a, h * t, c) for a, c in redondo(w + 0.004, d + 0.004, 0.035, 2)], 0.004, 'Brass', 4, fechado=True, em='d')
        else:
            for t in (0.4, 0.6): p.bloco(-w / 2 - 0.003, 0.02, d * (t - 0.5) - 0.004, w / 2 + 0.003, h + 0.003, d * (t - 0.5) + 0.004, 'Brass', em='d')
        for s in (-0.3, 0.3):
            p.bloco(w * s - 0.022, 0.002, -d / 2 - 0.01, w * s + 0.022, h + 0.01, d / 2 + 0.01, correia, 0.006)
            p.bloco(w * s - 0.03, h * 0.6 if deitada else h + 0.002, d / 2 + 0.002 if deitada else -0.03, w * s + 0.03, h * 0.6 + 0.045 if deitada else h + 0.0155, d / 2 + 0.0155 if deitada else 0.03, 'Brass', em='d')
        for a in (-1, 1):
            for c in (-1, 1): p.bloco(ordena(a * (w / 2 + 0.004), a * (w / 2 - 0.05))[0], h - 0.045, ordena(c * (d / 2 + 0.004), c * (d / 2 - 0.05))[0], ordena(a * (w / 2 + 0.004), a * (w / 2 - 0.05))[1], h + 0.004, ordena(c * (d / 2 + 0.004), c * (d / 2 - 0.05))[1], correia, 0.008, em='d')
        if deitada: p.cano([(-0.075, h * 0.5, d / 2 - 0.004), (-0.065, h * 0.5, d / 2 + 0.04), (0.065, h * 0.5, d / 2 + 0.04), (0.075, h * 0.5, d / 2 - 0.004)], 0.011, 'Rubber', 8, 0.02)
        else: p.cano([(-0.075, h - 0.004, 0), (-0.065, h + 0.045, 0), (0.065, h + 0.045, 0), (0.075, h - 0.004, 0)], 0.011, 'Rubber', 8, 0.02)


def rodinha(p, x, z, r=0.06, cor='Rubber', y=None):
    p.torno([(r, -0.02), (r, 0.02)], cor, 10, (x, r if y is None else y, z), 'x')


def pneu(p, x, y, z, r, w, calota='SteelGrayLight', em='k'):
    aro = 0.6
    perfil = [(r * aro, -w * 0.42), (r * 0.66, -w / 2), (r * 0.9, -w / 2), (r * 0.985, -w * 0.4), (r, -w * 0.2), (r, w * 0.2), (r * 0.985, w * 0.4), (r * 0.9, w / 2), (r * 0.66, w / 2), (r * aro, w * 0.42)]
    p.torno(perfil + [(r * aro * 0.96, 0.0), perfil[0]], 'Rubber', 22, (x, y, z), 'x', (False, False), em=em)
    n = 14 if r < 0.4 else 20
    for q in range(n):
        a = math.tau * q / n
        for s in (-1, 1):
            with p.frame(x, y, z, 0, math.degrees(a)): p.bloco(ordena(s * w * 0.06, s * w * 0.41)[0], r * 0.975, -r * 0.055 + s * r * 0.05, ordena(s * w * 0.06, s * w * 0.41)[1], r * 1.004, r * 0.055 + s * r * 0.05, 'Rubber', em='d')
    for s in (-1, 1):
        p.torno([(r * aro * 0.99, 0.0), (r * aro * 0.99, s * w * 0.4), (r * aro * 0.9, s * w * 0.43), (r * aro * 0.8, s * w * 0.22), (r * 0.3, s * w * 0.14), (r * 0.26, s * w * 0.3), (r * 0.12, s * w * 0.34)], calota, 18, (x, y, z), 'x', em=em)
        for q in range(6):
            a = math.tau * q / 6
            paraf(p, x + s * w * 0.165, y + math.cos(a) * r * 0.38, z + math.sin(a) * r * 0.38, r * 0.045, 'SteelGrayDark', 'x', s)


@refaz('aero_checkin', 2.31, 1.22, 2.64, 'balcão de check-in com balança, monitor e placa; passageiro em +z', frente=0.8, variantes=4, tampos=[(1.08, -1.0, 0.0, 0.0, 0.3)], luz=(0, 2.1, 0.5), brilho=('LabWhite', 5.0, 0.9), solido=[(-1.15, 0, -0.35, 0.3, 1.1, 0.4), (0.3, 0, -0.5, 1.15, 0.4, 0.6)])
def checkin(p, rng, i):
    p.bloco(-1.1, 0, -0.27, 0.26, 0.09, 0.31, 'SteelGrayDark')
    for x in (-1.095, 0.245): p.bloco(x - 0.02, 0, -0.36, x + 0.02, 0.98, 0.35, 'EyeWhite', 0.006)
    p.bloco(-1.1, 0.085, 0.02, 0.25, 0.99, 0.35, 'EyeWhite', 0.008)
    n = 15
    for q in range(n):
        x = -1.055 + q * 0.0898
        p.prisma([(x, 0.345), (x + 0.066, 0.345), (x + 0.055, 0.382), (x + 0.011, 0.382)], 'y', 0.13, 0.94, ('WoodLight', 'PlankLight')[q % 2])
    p.bloco(-1.1, 0.94, 0.33, 0.25, 0.975, 0.392, 'SteelGrayLight', 0.006)
    chapaR(p, -0.425, 1.035, 0.2, 1.46, 0.045, 0.46, 0.04, 'Marble', 0.012, 3)
    p.bloco(-1.08, 0.98, 0.04, 0.23, 1.037, 0.35, 'SteelGrayDark')
    p.bloco(-1.09, 0.74, -0.38, 0.24, 0.78, 0.03, 'WoodLight', 0.01)
    with p.frame(-0.62, 0.78, -0.17, 180):
        q4 = lambda w, h, z: [(a, 0.17 + c, z) for a, c in redondo(w, h, 0.025, 2)]
        p.torno([(0.09, 0), (0.09, 0.012), (0.04, 0.03), (0.04, 0.06)], 'Bone', 14)
        p.aneis([q4(0.16, 0.13, -0.15), q4(0.3, 0.23, -0.02), q4(0.33, 0.26, 0.0), q4(0.33, 0.26, 0.1), q4(0.28, 0.21, 0.108), q4(0.265, 0.195, 0.096)], 'Bone', (True, False))
        p.aneis([q4(0.268, 0.198, 0.095), q4(0.2, 0.14, 0.101)], 'DeepBlack')
        for q in range(3): p.bloco(-0.1, 0.22 - q * 0.035, 0.1, -0.1 + (0.16, 0.1, 0.18)[q], 0.228 - q * 0.035, 0.1045, 'LightBladeGreen', em='g')
    p.bloco(0.36, 0.05, -0.52, 1.1, 0.27, 0.6, 'SteelGrayLight', 0.012)
    p.bloco(0.4, 0, -0.48, 1.06, 0.055, 0.56, 'SteelGrayDark')
    p.bloco(0.41, 0.265, -0.5, 1.05, 0.3, 0.58, 'Rubber')
    for q in range(8): p.bloco(0.42, 0.299, -0.45 + q * 0.13, 1.04, 0.3055, -0.435 + q * 0.13, 'MetalDark', em='d')
    for x in (0.375, 1.085): p.bloco(x - 0.025, 0.24, -0.53, x + 0.025, 0.36, 0.61, 'SteelGrayLight', 0.01)
    p.cano([(0.375, 0.34, -0.4), (0.375, 0.62, -0.4), (0.375, 0.62, 0.5), (0.375, 0.34, 0.5)], 0.016, 'SteelGrayLight', 8, 0.06)
    p.torno([(0.05, 1.075), (0.045, 1.09), (0.025, 1.1), (0.022, 1.14)], 'SteelGrayDark', 14, (0.14, 0, 0.24))
    p.torno([(0.17, 0), (0.175, 0.012), (0.175, 0.09), (0.16, 0.1)], 'SteelGrayDark', 24, (0.14, 1.29, 0.2), 'z')
    manometro(p, 0.14, 1.29, 0.302, 0.135, -60, 'EyeWhite', 'SteelGrayLight')
    p.texto('KG', (0.14, 1.23, 0.317), 0.032, 'Rubber', em='d')
    for x, y in ((-1.08, 0.98), (1.06, 0.3)):
        p.cano([(x, y - 0.25, -0.24), (x, 2.2, -0.24)], 0.024, 'SteelGrayLight', 12)
        p.torno([(0.04, 2.13), (0.04, 2.2)], 'SteelGrayDark', 12, (x, 0, -0.24))
    p.bloco(0.99, 0.05, -0.28, 1.1, 0.34, -0.2, 'SteelGrayLight', 0.0)
    cor = teal if i % 2 else 'BossReserved02'
    chapaR(p, -0.01, 2.41, -0.32, 2.28, 0.16, 0.46, 0.05, cor, 0.012, 3, eixo='z')
    p.bloco(-1.13, 2.195, -0.166, 1.11, 2.225, -0.154, laranja)
    p.texto(('COQUEIRO AÉREA', 'BAGAGENS', 'EMBARQUE', 'INFORMAÇÕES')[i], (-0.22, 2.425, -0.157), 0.16, 'EyeWhite', em='g', largura=1.42)
    chapaR(p, 0.84, 2.425, -0.162, 0.36, 0.009, 0.3, 0.05, 'EyeWhite', 0.002, 3, eixo='z', liso=False)
    p.texto(str(i + 1), (0.84, 2.425, -0.15), 0.2, cor, em='d')
    if i != 2: malaEm(p, 0.73, 0.303, 0.05, 0.52, 0.42, 0.2, coresMala[i], 8)


@refaz('aero_esteira', 2.00, 1.18, 0.82, 'esteira de bagagem com roletes e guarda, 2 m em x; enfileire', solido=[(-1.0, 0, -0.58, 1.0, 0.4, 0.58)], pegada=(-1.0, 0, -0.59, 1.0, 0.8, 0.59), centra='', variantes=6)
def esteira(p, rng, i):
    for x in (-0.72, 0.72):
        for z in (-0.44, 0.44):
            p.bloco(x - 0.03, 0.02, z - 0.03, x + 0.03, 0.26, z + 0.03, 'SteelGrayDark', 0.006)
            p.torno([(0.05, 0), (0.05, 0.012), (0.018, 0.022), (0.018, 0.04)], 'Rubber', 12, (x, 0, z))
        p.bloco(x - 0.018, 0.08, -0.42, x + 0.018, 0.115, 0.42, 'SteelGrayDark')
    p.bloco(-1.0, 0.215, -0.47, 1.0, 0.33, 0.47, 'SteelGrayDark')
    n = 9
    for q in range(n):
        x = -0.89 + q * 0.2225
        p.cano([(x, 0.225, -0.45), (x, 0.225, 0.45)], 0.035, 'SteelGrayLight', 8, em='d')
    p.bloco(-1.0, 0.325, -0.46, 1.0, 0.36, 0.46, 'Rubber')
    for q in range(10): p.bloco(-0.955 + q * 0.2, 0.358, -0.45, -0.93 + q * 0.2, 0.3645, 0.45, 'MetalDark', em='d')
    for s in (-1, 1):
        p.prisma([(s * 0.455, 0.2), (s * 0.58, 0.2), (s * 0.588, 0.215), (s * 0.588, 0.4), (s * 0.565, 0.43), (s * 0.49, 0.43), (s * 0.455, 0.365)], 'x', -1.0, 1.0, 'SteelGrayLight')
        p.bloco(-1.0, 0.28, ordena(s * 0.586, s * 0.594)[0], 1.0, 0.33, ordena(s * 0.586, s * 0.594)[1], laranja)
        for x in (-0.98, 0.98): p.bloco(x - 0.018, 0.21, ordena(s * 0.58, s * 0.5905)[0], x + 0.018, 0.4, ordena(s * 0.58, s * 0.5905)[1], 'SteelGrayDark', em='d')
        parafs(p, [(x, y, s * 0.588) for x in (-0.6, 0, 0.6) for y in (0.24, 0.375)], 0.01, 'SteelGrayDark', 'z', s)
    if i % 3 != 2: malaEm(p, rng.uniform(-0.5, -0.2), 0.363, rng.uniform(-0.1, 0.1), 0.62, 0.2, 0.44, coresMala[(i * 3) % 8], rng.uniform(-25, 25), True)
    if i % 2: malaEm(p, rng.uniform(0.35, 0.55), 0.363, rng.uniform(-0.1, 0.1), 0.5, 0.36, 0.2, coresMala[(i * 5 + 2) % 8], rng.uniform(50, 110))


@refaz('aero_esteira_curva', 1.19, 1.19, 0.43, 'canto de esteira com lâminas em leque: entra por -x, sai por -z', centra='')
def esteiraCurva(p, rng, i):
    c, n = (-0.58, -0.58), 12
    pt = lambda g, r, y: (c[0] + math.sin(math.radians(g)) * r, y, c[1] + math.cos(math.radians(g)) * r)
    volta_ = lambda perfil, cor, liso=False: p.aneis([[pt(90 * q / n, r, y) for r, y in perfil] for q in range(n + 1)], cor, liso=liso)
    volta_([(0.1, 0.215), (1.05, 0.215), (1.05, 0.33), (0.1, 0.33)], 'SteelGrayDark')
    volta_([(0.12, 0.325), (1.04, 0.325), (1.04, 0.36), (0.12, 0.36)], 'Rubber')
    volta_([(1.035, 0.365), (1.035, 0.2), (1.16, 0.2), (1.168, 0.215), (1.168, 0.4), (1.145, 0.43), (1.07, 0.43)], 'SteelGrayLight', True)
    volta_([(1.165, 0.28), (1.174, 0.28), (1.174, 0.33), (1.165, 0.33)], laranja)
    p.aneis([[pt(90 * q / n, r, y) for r, y in ((0.004, 0.2), (0.125, 0.2), (0.125, 0.4), (0.11, 0.43), (0.004, 0.43))] for q in range(n + 1)], 'SteelGrayLight', liso=True)
    for q in range(1, 14):
        g = 90 * q / 14
        p.barra(pt(g, 0.13, 0.3615), pt(g, 1.03, 0.3615), 0.014, 0.006, 'MetalDark', em='d')
    for g, r in ((14, 0.98), (76, 0.98), (45, 0.98), (45, 0.24)):
        x, _, z = pt(g, r, 0)
        p.bloco(x - 0.03, 0.02, z - 0.03, x + 0.03, 0.22, z + 0.03, 'SteelGrayDark', 0.006)
        p.torno([(0.05, 0), (0.05, 0.012), (0.018, 0.022), (0.018, 0.04)], 'Rubber', 12, (x, 0, z))


@refaz('aero_carrossel', 5.22, 2.62, 1.08, 'carrossel de bagagem oval com lâminas, painel e malas', centra='', solido=[(-2.6, 0, -0.8, 2.6, 0.45, 0.8), (-1.8, 0, -1.3, 1.8, 0.45, 1.3)])
def carrossel(p, rng, i):
    def volta_(r, y, n=12): return [(s * 1.3 + math.sin(math.radians(a)) * r, y, math.cos(math.radians(a)) * r) for s, g in ((1, 0), (-1, 180)) for a in [g + 180 * q / n for q in range(n + 1)]]
    p.aneis([volta_(1.2, 0), volta_(1.2, 0.1)], 'MetalDark', (False, False))
    p.aneis([volta_(1.2, 0.09), volta_(1.27, 0.09), volta_(1.285, 0.105), volta_(1.285, 0.3), volta_(1.3, 0.305), volta_(1.31, 0.32), volta_(1.31, 0.35), volta_(1.295, 0.37), volta_(1.24, 0.37), volta_(1.235, 0.345)], lambda a, q: 'Rubber' if a in (4, 5, 6, 7) else 'SteelGrayLight', (False, False), True)
    p.aneis([volta_(1.281, 0.17), volta_(1.291, 0.172), volta_(1.291, 0.218), volta_(1.281, 0.22)], laranja, (False, False))
    p.aneis([volta_(1.24, 0.345), volta_(1.2, 0.36), volta_(0.64, 0.51), volta_(0.6, 0.5)], 'Rubber', (False, False))
    p.aneis([volta_(0.63, 0.48), volta_(0.64, 0.53), volta_(0.62, 0.56), volta_(0.55, 0.6), volta_(0.5, 0.61)], teal, (False, True), True)
    m = 56
    comp, L, R = 2 * 2.6 + math.tau * 0.92, 2.6, 0.92
    def lugar(t, r, y):
        d = t * comp
        for reto, x0, sx, z in ((True, -1.3, 1, 1), (False, 1.3, 1, 1), (True, 1.3, -1, -1), (False, -1.3, -1, -1)):
            seg = L if reto else math.pi * R
            if d <= seg:
                if reto: return (x0 + sx * d, y, z * r)
                a = d / R
                return (x0 + sx * math.sin(a) * r, y, z * math.cos(a) * r)
            d -= seg
        return (-1.3, y, r)
    for q in range(m):
        a = lugar((q + 0.02) / m, 1.205, 0.362)
        c = lugar(((q + 0.02 + 0.006) % m) / m, 0.65, 0.511)
        p.barra(a, c, 0.018, 0.009, 'MetalDark', em='d')
    for x in (-0.36, 0.36): p.bloco(x - 0.03, 0.58, -0.03, x + 0.03, 0.72, 0.03, 'SteelGrayDark')
    chapaR(p, 0, 0.88, -0.09, 1.2, 0.18, 0.4, 0.05, 'BossReserved02', 0.014, 3, eixo='z')
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            chapaR(p, 0, 0.9, 0.086, 1.1, 0.008, 0.26, 0.03, 'DeepBlack', 0.002, 2, eixo='z', liso=False)
            p.texto('BAGAGEM 1', (0, 0.94, 0.096), 0.1, 'EyeWhite', em='g', largura=0.86)
            p.texto('CA 777 CAPITAL', (0, 0.825, 0.096), 0.045, 'HotSpark', em='g', largura=0.8)
    for x, z, g, q in ((-1.5, 0.93, 10, 0), (0.4, 0.93, -12, 3), (1.5, -0.93, 170, 5), (-0.6, -0.93, 185, 7), (2.23, 0.2, 80, 2)):
        with p.frame(x, 0.425, z, g, 15): malaEm(p, 0, 0, 0, 0.6, 0.2, 0.42, coresMala[q], 0, True)


@cid('aero_painel_voos', 7.20, 0.37, 2.05, 'painel de voos pendurado, aceso nas duas faces', onde='teto', solido=None, centra='', luz=(0, -1.3, 1.0), brilho=('TorchGlow', 9.0, 1.1))
def painelVoos(p, rng, i):
    for x in (-3.0, 3.0): p.cano([(x, -0.3, 0), (x, 0, 0)], 0.03, 'SteelGrayDark', 6)
    p.bloco(-3.6, -2.05, -0.16, 3.6, -0.3, 0.16, 'SteelGrayDark', 0.03)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            p.bloco(-3.5, -0.62, 0.16, 3.5, -0.36, 0.18, teal)
            p.texto('PARTIDAS', (3.3, -0.49, 0.184), 0.17, 'EyeWhite', em='g', alinha='esquerda')
            p.texto('DEPARTURES', (1.7, -0.49, 0.184), 0.1, 'EyeWhite', alinha='esquerda')
            p.texto('10:07', (-3.3, -0.49, 0.184), 0.18, 'TorchGlow', em='g', alinha='direita')
            for q, (voo, rumo, hora, nota) in enumerate(voos):
                y = -0.75 - q * 0.162
                p.bloco(-3.5, y - 0.07, 0.16, 3.5, y + 0.07, 0.172, 'ClothBlack')
                for txt, x, cor in ((voo, 3.35, 'TorchGlow'), (rumo, 2.2, 'EyeWhite'), (hora, -0.85, 'TorchGlow'), (nota, -1.85, 'LightBladeRed' if nota == 'CANCELADO' else 'LightBladeGreen' if nota == 'EMBARQUE' else 'EyeWhite')): p.texto(txt, (x, y, 0.176), 0.095, cor, em='g', alinha='esquerda')


def folhaCurva(p, x, w, perfil, cor, esp=0.02, concha=0.02, borda=0.0, n=6, em='k', arred=0.3):
    linhas = []
    m = len(perfil)
    for q, (z, y) in enumerate(perfil):
        t = q / (m - 1)
        f = 1 - arred * 0.18 * (abs(2 * t - 1) ** 6)
        a, c = perfil[max(q - 1, 0)], perfil[min(q + 1, m - 1)]
        d = math.hypot(c[0] - a[0], c[1] - a[1])
        nz, ny = -(c[1] - a[1]) / d, (c[0] - a[0]) / d
        if ny < 0 or (abs(ny) < 0.3 and nz < 0): nz, ny = -nz, -ny
        linhas.append([(x + u * w / 2 * f, y + ny * concha * u * u, z + nz * concha * u * u) for u in [-1 + 2 * k / n for k in range(n + 1)]])
    p.folha(linhas, cor, esp, em=em)


@refaz('aero_longarina', 2.53, 0.72, 0.91, 'quatro cadeiras de saguão de concha presas numa barra', frente=0.6, variantes=4, familia='assento')
def longarina(p, rng, i):
    cor = (laranja, teal, 'DrillPaint', 'HullRed')[i]
    chapaR(p, 0, 0.3, -0.02, 2.5, 0.055, 0.09, 0.012, 'SteelGrayDark', 0.006, 2)
    for s in (-1, 1):
        p.bloco(s * 1.253 - 0.006, 0.298, -0.067, s * 1.253 + 0.006, 0.357, 0.027, 'Rubber')
        x = s * 0.95
        p.cano([(x, 0.31, -0.02), (x, 0.09, -0.02)], [0.032, 0.036], 'SteelGrayLight', 12)
        p.cano([(x, 0.035, 0.29), (x, 0.055, 0.2), (x, 0.1, -0.02), (x, 0.055, -0.24), (x, 0.035, -0.33)], [0.02, 0.026, 0.034, 0.026, 0.02], 'SteelGrayLight', 10)
        for z in (0.285, -0.325): p.torno([(0.032, 0), (0.032, 0.012), (0.014, 0.02), (0.014, 0.036)], 'Rubber', 12, (x, 0, z))
    perfil = [(0.315, 0.385), (0.29, 0.42), (0.2, 0.432), (0.05, 0.41), (-0.1, 0.395), (-0.19, 0.42), (-0.24, 0.5), (-0.275, 0.62), (-0.31, 0.75), (-0.335, 0.85), (-0.355, 0.885)]
    for q in range(4):
        x = -0.96 + q * 0.64
        folhaCurva(p, x, 0.55, perfil, cor, 0.018, 0.035)
        p.prisma([(x - 0.1, 0.33), (x + 0.1, 0.33), (x + 0.18, 0.385), (x - 0.18, 0.385)], 'z', -0.06, 0.02, 'SteelGrayDark')
        p.bloco(x - 0.18, 0.375, -0.13, x + 0.18, 0.402, 0.2, 'SteelGrayDark')
        p.cano([(x - 0.2, 0.35, -0.03), (x - 0.18, 0.42, -0.22), (x - 0.17, 0.7, -0.315)], 0.01, 'SteelGrayDark', 6, 0.05, em='d')
        p.cano([(x + 0.2, 0.35, -0.03), (x + 0.18, 0.42, -0.22), (x + 0.17, 0.7, -0.315)], 0.01, 'SteelGrayDark', 6, 0.05, em='d')
    for q in range(5):
        x = max(-1.24, min(1.24, -1.28 + q * 0.64))
        p.cano([(x, 0.33, -0.05), (x, 0.4, -0.16), (x, 0.6, -0.18), (x, 0.62, 0.02), (x, 0.61, 0.18)], 0.013, 'SteelGrayLight', 8, 0.05)
        chapaR(p, x, 0.618, 0.02, 0.05, 0.025, 0.3, 0.02, 'Rubber', 0.008, 2)


def poltronaAviao(p, x, cor, pano, w=0.47, incl=-10):
    chapaR(p, x, 0.27, 0.02, w - 0.03, 0.06, 0.48, 0.04, 'SteelGrayDark', 0.01, 2)
    coxim(p, x, 0.315, 0.03, w, 0.14, 0.52, cor, None, 0.07, 0.25, n=3)
    with p.frame(x, 0.41, -0.22, 0, incl):
        sec = lambda y, a, frente, tras: [(u * (a / 2), y, v) for u, v in ((-1, tras * 0.5), (-1, frente * 0.6), (-0.72, frente), (-0.35, frente * 0.72), (0.35, frente * 0.72), (0.72, frente), (1, frente * 0.6), (1, tras * 0.5), (0.8, tras), (-0.8, tras))]
        p.aneis([sec(-0.03, w - 0.05, 0.05, -0.05), sec(0.02, w - 0.01, 0.085, -0.075), sec(0.2, w, 0.105, -0.085), sec(0.42, w, 0.085, -0.075), sec(0.55, w - 0.01, 0.08, -0.07), sec(0.68, w - 0.03, 0.095, -0.065), sec(0.735, w - 0.07, 0.07, -0.05), sec(0.755, w - 0.14, 0.03, -0.03)], cor, liso=True)
        frente_ = lambda y: 0.105 - 0.02 * abs(y - 0.2) / 0.2
        for y in (0.13, 0.27, 0.4): p.cano([(x_ * w, y, z_) for x_, z_ in ((-0.34, frente_(y) * 0.95), (-0.18, frente_(y) * 0.72), (0.18, frente_(y) * 0.72), (0.34, frente_(y) * 0.95))], 0.0045, 'DeepBlack', 4, em='d')
        p.folha([[(u * (w - 0.1) / 2, y, z + 0.006 * abs(u)) for u in (-1, -0.5, 0.5, 1)] for y, z in ((0.5, 0.098), (0.6, 0.1), (0.69, 0.106), (0.74, 0.088), (0.768, 0.02), (0.75, -0.055), (0.62, -0.078))], pano, 0.007)
        chapaR(p, 0, 0.36, -0.098, w - 0.1, 0.026, 0.26, 0.03, 'SteelGrayLight', 0.006, 2, eixo='z')
        p.bloco(-0.03, 0.47, -0.108, 0.03, 0.485, -0.094, 'SteelGrayDark', em='d')
        p.folha([[(u * (w - 0.12) / 2, y, z) for u in (-1, 0, 1)] for y, z in ((0.25, -0.094), (0.14, -0.108), (0.05, -0.084))], 'SteelGrayDark', 0.008, em='d')


def bracoAviao(p, x, larg=0.05):
    p.prisma([(-0.24, 0.27), (0.18, 0.27), (0.23, 0.33), (0.24, 0.56), (-0.2, 0.6), (-0.25, 0.5)], 'x', x - larg * 0.3, x + larg * 0.3, 'SteelGrayLight', encolhe=0.006)
    p.cano([(x, 0.6, -0.22), (x, 0.61, 0.0), (x, 0.59, 0.24)], [0.025, 0.029, 0.026], 'SteelGrayDark', 10, achata=0.7)
    p.torno([(0.012, x - larg * 0.34), (0.012, x + larg * 0.34)], 'Hazard', 8, (0, 0.54, 0.16), 'x', em='d')


@refaz('aero_poltronas', 1.63, 0.83, 1.18, 'três poltronas de avião com braços, bandejas e encosto de cabeça; frente em +z', centra='', solido=[(-0.8, 0, -0.3, 0.8, 0.46, 0.3), (-0.8, 0.46, -0.36, 0.8, 1.14, -0.14)], variantes=4, familia='assento')
def poltronas(p, rng, i):
    cor, pano = (('ClothNavy', 'AirlinerTeal'), ('AirlinerTeal', 'ClothNavy'))[i % 2]
    for x in (-0.55, 0.55):
        p.prisma([(-0.26, 0), (0.26, 0), (0.26, 0.03), (0.14, 0.05), (0.2, 0.28), (0.13, 0.28), (0.06, 0.08), (-0.1, 0.08), (-0.18, 0.28), (-0.24, 0.28), (-0.17, 0.05), (-0.26, 0.03)], 'x', x - 0.018, x + 0.018, 'SteelGrayLight')
        p.bloco(x - 0.04, 0, -0.29, x + 0.04, 0.014, 0.29, 'SteelGrayDark')
    for z in (-0.18, 0.17): p.cano([(-0.76, 0.27, z), (0.76, 0.27, z)], 0.022, 'SteelGrayLight', 10)
    for q in range(3):
        x = -0.52 + q * 0.52
        poltronaAviao(p, x, cor, 'EyeWhite' if (q + i) % 3 else pano)
        p.cano([(x - 0.23, 0.42, -0.12), (x - 0.12, 0.478, 0.03), (x, 0.483, 0.08), (x + 0.1, 0.478, 0.12)], 0.012, 'ClothGray', 5, achata=0.35, em='d')
        p.bloco(x - 0.03, 0.474, 0.065, x + 0.03, 0.492, 0.1, 'SteelGrayLight', em='d')
    for x in (-0.785, -0.26, 0.26, 0.785): bracoAviao(p, x)
    if i == 2: malaEm(p, 0.5, 0.468, 0.06, 0.36, 0.24, 0.18, 'TimberRed', 10)
    if i == 3: p.folha([[(x + 0.012 * math.sin(y * 20), y + 0.006 * math.sin(x * 30), z) for x in (-0.74, -0.62, -0.5, -0.38, -0.3)] for y, z in ((0.62, -0.14), (0.482, -0.04), (0.486, 0.1), (0.48, 0.24), (0.42, 0.32), (0.26, 0.335))], 'PlasterOchre', 0.012)


@refaz('aero_portico', 1.34, 0.54, 2.38, 'pórtico detector de metais; passa-se por dentro em z', centra='', solido=[(-0.67, 0, -0.25, -0.5, 2.3, 0.25), (0.5, 0, -0.25, 0.67, 2.3, 0.25)])
def portico(p, rng, i):
    for s in (-1, 1):
        x = s * 0.585
        chapaR(p, x, 0, 0, 0.17, 0.05, 0.54, 0.03, 'SteelGrayDark', 0.01, 2)
        chapaR(p, x, 0.045, 0, 0.145, 2.08, 0.48, 0.05, 'EyeWhite', 0.008, 3)
        for z in (-0.12, 0.12): p.bloco(ordena(s * 0.514, s * 0.52)[0], 0.25, z - 0.004, ordena(s * 0.507, s * 0.52)[1], 1.95, z + 0.004, 'WinterShade', em='d')
        p.bloco(ordena(s * 0.507, s * 0.52)[0], 0.3, -0.06, ordena(s * 0.507, s * 0.52)[1], 1.9, 0.06, 'BossReserved00')
        for t in (-1, 1):
            with p.frame(0, 0, 0, 0 if t > 0 else 180):
                chapaR(p, t * x, 1.6, 0.236, 0.05, 0.01, 0.66, 0.02, 'DeepBlack', 0.003, 2, eixo='z', liso=False)
                for q in range(9): p.bloco(t * x - 0.013, 1.315 + q * 0.066, 0.243, t * x + 0.013, 1.355 + q * 0.066, 0.25, 'LightBladeGreen' if q < 6 else 'HotSpark' if q < 8 else 'LightBladeRed', em='g')
    chapaR(p, 0, 2.1, 0, 1.34, 0.28, 0.5, 0.05, 'BossReserved02', 0.014, 3)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            chapaR(p, 0.12, 2.24, 0.246, 0.94, 0.008, 0.18, 0.02, 'DeepBlack', 0.002, 2, eixo='z', liso=False)
            p.texto('SEGURANÇA', (0.12, 2.24, 0.256), 0.09, 'EyeWhite', em='g', largura=0.72)
            p.torno([(0.05, 0.245), (0.05, 0.256), (0.04, 0.26)], 'SteelGrayDark', 14, (-0.48, 2.24, 0), 'z')
            p.torno([(0.038, 0.256), (0.03, 0.268)], 'LightBladeGreen', 14, (-0.48, 2.24, 0), 'z', em='g')
    p.bloco(-0.5, 0, -0.24, 0.5, 0.008, 0.24, 'Rubber')


@refaz('aero_raiox', 1.16, 3.24, 1.52, 'máquina de raio X de bagagem com cortina de tiras e monitor; comprida em z', centra='', solido=[(-0.55, 0, -1.6, 0.55, 0.82, 1.6), (-0.55, 0.8, -0.62, 0.55, 1.5, 0.62)])
def raioX(p, rng, i):
    creme_ = 'Bone'
    for z in (-1.38, 0, 1.38):
        for s in (-1, 1):
            p.torno([(0.055, 0), (0.055, 0.015), (0.02, 0.025), (0.02, 0.1)], 'Rubber', 12, (s * 0.36, 0, z))
    p.bloco(-0.42, 0.09, -1.55, 0.42, 0.64, 1.55, 'SteelGrayDark', 0.012)
    for s in (-1, 1):
        for z in (-1.08, 1.08):
            with p.frame(0, 0, 0, 90 * s):
                chapaR(p, -s * z, 0.36, 0.415, 0.84, 0.014, 0.42, 0.02, 'SteelGrayDark', 0.004, 2, eixo='z', liso=False)
                venezianas(p, -s * z - 0.25, -s * z + 0.25, 0.24, 0.4, 0.429, 4, 'SteelGrayDark')
    for z0, z1 in ((-1.6, -0.55), (0.55, 1.6)): p.bloco(-0.44, 0.655, z0, 0.44, 0.7, z1, 'Rubber')
    for s in (-1, 1):
        p.torno([(0.04, -0.43), (0.04, 0.43)], 'SteelGrayLight', 12, (0, 0.655, s * 1.58), 'x')
        for q in range(4): p.bloco(-0.43, 0.699, s * (0.75 + q * 0.23) - 0.01, 0.43, 0.7055, s * (0.75 + q * 0.23) + 0.01, 'MetalDark', em='d')
        p.prisma([(s * 0.435, 0.6), (s * 0.54, 0.6), (s * 0.548, 0.615), (s * 0.548, 0.77), (s * 0.525, 0.8), (s * 0.46, 0.8), (s * 0.435, 0.75)], 'z', -1.59, 1.59, 'SteelGrayLight')
    tunel = lambda e, z: [(a, 1.1 + c, z) for a, c in redondo(1.12 - e * 2, 0.84 - e * 2, 0.09, 3)]
    p.aneis([tunel(0.02, -0.62), tunel(0, -0.6), tunel(0, 0.6), tunel(0.02, 0.62)], creme_, liso=False)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            chapaR(p, 0, 0.985, 0.612, 0.9, 0.02, 0.62, 0.05, teal, 0.006, 2, eixo='z', liso=False)
            p.bloco(-0.4, 0.7, 0.622, 0.4, 1.245, 0.636, 'DeepBlack')
            for q in range(9):
                x = -0.4 + q * 0.0889
                p.folha([[(x + a, y, 0.642 + 0.012 * (q % 2) + 0.008 * math.sin(y * 7 + q)) for a in (0.002, 0.044, 0.087)] for y in (1.24, 1.0, 0.715)], ('Rubber', 'MetalDark')[q % 2], 0.004)
            p.bloco(-0.43, 1.235, 0.626, 0.43, 1.285, 0.672, teal, 0.006)
            p.texto('RAIO X', (0, 1.405, 0.6235), 0.085, 'BossReserved02', em='d', largura=0.5)
            p.torno([(0.03, 0.615), (0.03, 0.63), (0.02, 0.64)], 'HotSpark', 12, (-0.42, 1.41, 0), 'z', em='g')
    with p.frame(0.555, 1.16, 0, 90):
        chapaR(p, 0, 0, -0.012, 0.72, 0.025, 0.46, 0.04, 'SteelGrayDark', 0.006, 3, eixo='z')
        chapaR(p, 0.02, 0.02, 0.01, 0.58, 0.0075, 0.34, 0.02, 'DeepBlue', 0.001, 2, eixo='z', liso=False)
        p.bloco(-0.15, -0.08, 0.0165, 0.2, 0.12, 0.0205, 'LumeTeal', em='g')
        p.bloco(-0.04, 0.115, 0.0165, 0.08, 0.15, 0.0205, 'LumeTeal', em='g')
        p.bloco(-0.09, -0.02, 0.0195, 0.03, 0.02, 0.0245, 'HotSpark', em='g')
        for q in range(4): p.torno([(0.013, 0.008), (0.012, 0.016)], ('LightBladeGreen', 'EyeWhite', 'EyeWhite', 'Red')[q], 8, (-0.32, -0.12 + q * 0.07, 0), 'z', em='d')
    malaEm(p, 0.02, 0.7, 1.14, 0.56, 0.2, 0.4, coresMala[1], 8, True)
    malaEm(p, -0.05, 0.7, -1.15, 0.3, 0.36, 0.5, coresMala[0], 4)


@refaz('aero_carrinho', 0.57, 1.02, 0.95, 'carrinho de bagagem de passageiro', variantes=4)
def carrinho(p, rng, i):
    metal = 'SteelGrayLight'
    for x, z in ((-0.23, 0.42), (0.23, 0.42), (0, -0.38)):
        p.torno([(0.05, -0.018), (0.06, -0.012), (0.06, 0.012), (0.05, 0.018)], 'Rubber', 14, (x, 0.06, z), 'x')
        for s in (-1, 1): p.bloco(x + s * 0.024 - 0.004, 0.05, z - 0.02, x + s * 0.024 + 0.004, 0.14, z + 0.02, 'SteelGrayDark')
        p.torno([(0.03, 0.125), (0.03, 0.14)], 'SteelGrayDark', 10, (x, 0, z))
        p.cano([(x - 0.03, 0.06, z), (x + 0.03, 0.06, z)], 0.01, metal, 6, em='d')
    p.cano([(-0.27, 0.15, 0.48), (-0.27, 0.15, -0.1), (-0.1, 0.15, -0.42), (0.1, 0.15, -0.42), (0.27, 0.15, -0.1), (0.27, 0.15, 0.48)], 0.016, metal, 8, 0.06, fechado=True)
    for q in range(5):
        z = -0.18 + q * 0.14
        a = 0.262 if z > -0.1 else 0.225
        p.cano([(-a, 0.153, z), (a, 0.153, z)], 0.008, metal, 6)
    p.cano([(-0.262, 0.15, 0.46), (-0.262, 0.24, 0.49), (0.262, 0.24, 0.49), (0.262, 0.15, 0.46)], 0.01, metal, 6, 0.04)
    p.cano([(-0.2, 0.15, -0.24), (-0.24, 0.55, -0.38), (-0.25, 0.92, -0.46), (0.25, 0.92, -0.46), (0.24, 0.55, -0.38), (0.2, 0.15, -0.24)], 0.016, metal, 8, 0.07)
    p.cano([(-0.17, 0.92, -0.46), (0.17, 0.92, -0.46)], 0.023, 'Rubber', 10)
    p.cano([(-0.24, 0.8, -0.435), (-0.235, 0.83, -0.51), (0.235, 0.83, -0.51), (0.24, 0.8, -0.435)], 0.01, 'Red', 6, 0.03)
    with p.frame(0, 0.64, -0.387, 0, -13):
        chapaR(p, 0, 0, -0.008, 0.46, 0.014, 0.2, 0.02, (teal, laranja)[i % 2], 0.004, 2, eixo='z')
        p.texto('COQUEIRO AÉREA', (0, 0, 0.008), 0.045, 'EyeWhite', em='d', largura=0.36)
    p.cano([(-0.228, 0.36, -0.312), (0.228, 0.36, -0.312)], 0.009, metal, 6)
    p.cano([(-0.23, 0.44, -0.335), (-0.22, 0.42, -0.2), (0.22, 0.42, -0.2), (0.23, 0.44, -0.335)], 0.007, metal, 6, 0.03) if i == 3 else None
    if i < 3:
        malaEm(p, 0, 0.162, 0.12, 0.5, 0.24, 0.6, coresMala[i], 0, True)
        if i: malaEm(p, 0.02, 0.408, 0.08, 0.44, 0.2, 0.5, coresMala[i + 3], -8, True)


@cid('aero_malas', 1.58, 0.73, 0.82, 'pilha de malas abandonadas', variantes=4)
def malas(p, rng, i):
    for q, (x, y, z, w, h, d, g, dt) in enumerate(((-0.42, 0, 0.05, 0.62, 0.24, 0.46, 12, True), (-0.38, 0.245, 0.03, 0.56, 0.22, 0.42, -8, True), (0.28, 0, -0.14, 0.62, 0.5, 0.24, 4, False), (0.3, 0, 0.26, 0.5, 0.36, 0.2, -10, False), (-0.36, 0.47, 0.02, 0.4, 0.28, 0.18, 24, False), (0.66, 0, 0.2, 0.2, 0.42, 0.44, 16, False))[:6 - (i % 2)]): malaEm(p, x, y, z, w, h, d, coresMala[(q * 3 + i * 2) % 8], g, dt)


@cid('aero_trator_malas', 1.36, 2.50, 1.60, 'trator de rampa que puxa os carrinhos de mala; frente em +z', fora=True, solido=[(-0.65, 0, -1.25, 0.65, 0.95, 1.25)])
def tratorMalas(p, rng, i):
    p.bloco(-0.62, 0.28, -1.2, 0.62, 0.72, 1.2, 'MechaYellow', 0.05)
    p.bloco(-0.58, 0.72, 0.3, 0.58, 0.98, 1.16, 'MechaYellow', 0.05)
    p.bloco(-0.63, 0.3, -1.25, 0.63, 0.44, -1.2, 'ClothBlack')
    for z in (-0.78, 0.8):
        for s in (-1, 1): pneu(p, s * 0.58, 0.32, z, 0.32, 0.2)
    p.bloco(-0.5, 0.72, -0.72, 0.5, 0.86, -0.22, 'ClothBlack', 0.03)
    p.bloco(-0.5, 0.76, -0.84, 0.5, 1.25, -0.69, 'ClothBlack', 0.03)
    p.cano([(-0.2, 0.9, 0.36), (-0.2, 1.22, 0.1)], 0.02, 'SteelGrayDark', 6)
    with p.frame(-0.2, 1.22, 0.1, 0, -40): p.torno([(0.19, -0.015), (0.19, 0.015)], 'ClothBlack', 14, (0, 0, 0), 'y')
    for s in (-1, 1): p.bloco(s * 0.4 - 0.09, 0.62, 1.2, s * 0.4 + 0.09, 0.78, 1.23, 'Flash')
    p.cano([(0.5, 0.7, -1.1), (0.5, 1.5, -1.1)], 0.02, 'SteelGrayDark', 5)
    p.bola((0.5, 1.54, -1.1), 0.06, 'HotSpark', 1)


@cid('aero_carreta_malas', 1.50, 2.87, 1.45, 'carreta de malas coberta de rampa, comprida em z', fora=True, variantes=3, solido=[(-0.75, 0, -1.3, 0.75, 1.2, 1.3)])
def carretaMalas(p, rng, i):
    p.bloco(-0.72, 0.36, -1.25, 0.72, 0.48, 1.25, 'SteelGrayDark')
    for z in (-0.85, 0.85):
        for s in (-1, 1): pneu(p, s * 0.55, 0.22, z, 0.22, 0.14)
        p.cano([(-0.62, 0.22, z), (0.62, 0.22, z)], 0.04, 'SteelGrayDark', 8)
        for s in (-1, 1): p.torno([(0.02, -0.05), (0.138, -0.045), (0.138, 0.045), (0.02, 0.05)], 'SteelGrayLight', 14, (s * 0.55, 0.22, z), 'x')
        for s in (-1, 1): p.prisma([(-0.09, 0.37), (0.09, 0.37), (0.04, 0.18), (-0.04, 0.18)], 'x', s * 0.36 - 0.03, s * 0.36 + 0.03, 'SteelGrayDark')
    for x in (-0.7, 0.7):
        for z in (-1.22, 1.22): p.bloco(x - 0.025, 0.48, z - 0.025, x + 0.025, 1.42, z + 0.025, 'SteelGrayLight')
    p.bloco(-0.75, 1.4, -1.28, 0.75, 1.45, 1.28, (teal, laranja, teal)[i])
    p.cano([(0, 0.4, 1.25), (0, 0.3, 1.42)], 0.03, 'SteelGrayDark', 5)
    for z in (-1.22, 1.22):
        for y in (0.72, 1.0): p.barra((-0.7, y, z), (0.7, y, z), 0.02, 0.02, 'SteelGrayLight')
    for q in range(4 if i < 2 else 1):
        malaEm(p, (-0.3, 0.32)[q % 2], 0.48, -0.78 + (q // 2) * 0.85 + 0.2 * (q % 2), 0.55, 0.26, 0.66, coresMala[(q * 3 + i) % 8], 6 - q * 4, True)
        if q < 3: malaEm(p, (-0.28, 0.3)[q % 2], 0.745, -0.7 + (q // 2) * 0.85 + 0.15 * (q % 2), 0.5, 0.24, 0.55, coresMala[(q * 5 + i + 3) % 8], -9 + q * 7, True)


@refaz('aero_console', 2.20, 0.98, 1.30, 'mesa de controle da torre com radar, botões, telefone e microfone; operador em -z', centra='', variantes=3, luz=(0, 1.3, -0.4), brilho=('LumeTeal', 3.5, 0.7), solido=[(-1.1, 0, -0.35, 1.1, 1.0, 0.5)])
def consoleTorre(p, rng, i):
    cor, escura = 'DeepSkin', 'DeepSkinDark'
    p.bloco(-1.06, 0, -0.2, 1.06, 0.08, 0.46, 'MetalDark')
    p.prisma([(-0.26, 0.07), (0.48, 0.07), (0.48, 0.95), (0.32, 1.02), (0.28, 1.02), (-0.42, 0.79), (-0.42, 0.72), (-0.26, 0.66)], 'x', -1.08, 1.08, cor, encolhe=0.01)
    for s in (-1, 1): p.prisma([(-0.27, 0.04), (0.49, 0.04), (0.49, 0.965), (0.325, 1.04), (0.275, 1.04), (-0.435, 0.805), (-0.435, 0.71), (-0.27, 0.65)], 'x', s * 1.075, s * 1.1, escura)
    with p.frame(0, 0, 0, 180):
        for x in (-0.72, 0, 0.72):
            chapaR(p, x, 0.37, 0.257, 0.64, 0.014, 0.5, 0.025, cor, 0.004, 2, eixo='z', liso=False)
            if x: venezianas(p, x - 0.2, x + 0.2, 0.2, 0.32, 0.271, 4, cor, 'CharLens')
            else: puxador(p, x, 0.52, 0.271, 0.14, 'SteelGrayLight')
        p.bloco(-1.07, 0.725, 0.415, 1.07, 0.785, 0.437, 'WoodLight', 0.008)
    incl = math.degrees(math.atan2(0.23, 0.7))
    with p.frame(0, 0.905, -0.07, 180, incl):
        chapaR(p, 0, -0.004, 0, 2.1, 0.012, 0.66, 0.03, escura, 0.003, 2, liso=False)
        if i != 2:
            p.torno([(0.27, 0.0), (0.275, 0.025), (0.255, 0.045), (0.225, 0.045), (0.215, 0.022)], 'SteelGrayDark', 26, (0, 0, 0))
            p.torno([(0.22, 0.02), (0.21, 0.026)], 'LumeTeal', 26, em='g')
            for r in (0.07, 0.14): p.torno([(r, 0.024), (r, 0.0295), (r + 0.004, 0.0295), (r + 0.004, 0.024)], 'DeepBlue', 24, tampas=(False, False), em='d')
            for g in (0, 45, 90, 135):
                a = math.radians(g)
                p.barra((-math.cos(a) * 0.205, 0.0275, -math.sin(a) * 0.205), (math.cos(a) * 0.205, 0.0275, math.sin(a) * 0.205), 0.003, 0.003, 'DeepBlue', em='d')
            p.barra((0, 0.031, 0), (0.13, 0.031, -0.155), 0.008, 0.003, 'LumeWhite', em='g')
            for x, z in ((0.1, -0.05), (-0.13, 0.03), (0.03, 0.15)): p.torno([(0.01, 0.026), (0.007, 0.033)], 'LumeWhite', 6, (x, 0, z), em='g')
        else:
            for a in (-1, 1):
                chapaR(p, a * 0.19, 0.0, 0.0, 0.34, 0.045, 0.32, 0.03, 'SteelGrayDark', 0.01, 2)
                chapaR(p, a * 0.19, 0.04, 0.0, 0.28, 0.009, 0.26, 0.03, 'DeepBlack', 0.002, 2, liso=False)
                for q in range(5): p.bloco(a * 0.19 - 0.11, 0.048, -0.09 + q * 0.04, a * 0.19 - 0.11 + (0.18, 0.12, 0.2, 0.09, 0.15)[(q + (a > 0)) % 5], 0.0525, -0.078 + q * 0.04, 'LightBladeGreen', em='g')
        for s in (-1, 1):
            p.bloco(s * 0.68 - 0.27, 0.005, -0.28, s * 0.68 + 0.27, 0.0125, -0.02, cor)
            for q in range(5):
                for t in range(3):
                    c = ('HotSpark', 'LightBladeGreen', 'EyeWhite', 'EyeWhite', 'LightBladeRed')[(q * 2 + t + i) % 5]
                    p.bloco(s * 0.68 - 0.225 + q * 0.095, 0.01, -0.25 + t * 0.075, s * 0.68 - 0.165 + q * 0.095, 0.029, -0.2 + t * 0.075, c, em='g' if c not in ('EyeWhite',) else 'k')
            for q in range(4):
                x = s * 0.68 - 0.2 + q * 0.13
                p.torno([(0.026, 0.004), (0.026, 0.02), (0.021, 0.026)], 'Rubber', 12, (x, 0, 0.06))
                p.bloco(x - 0.002, 0.0255, 0.04, x + 0.002, 0.0285, 0.06, 'EyeWhite', em='d')
        p.bloco(0.42, 0.006, 0.14, 0.72, 0.012, 0.31, 'Paper')
        with p.frame(-0.62, 0.007, 0.21, 0):
            p.prisma([(-0.075, 0), (0.075, 0), (0.075, 0.02), (-0.03, 0.055), (-0.075, 0.055)], 'x', -0.1, 0.1, 'Rubber')
            p.cano([(-0.11, 0.07, -0.035), (-0.08, 0.085, -0.035), (0.08, 0.085, -0.035), (0.11, 0.07, -0.035)], [0.024, 0.016, 0.016, 0.024], 'Rubber', 8)
            p.torno([(0.035, 0.03), (0.035, 0.044)], 'EyeWhite', 12, (0, 0, 0.022), em='d')
    p.torno([(0.035, 1.015), (0.035, 1.035), (0.014, 1.045)], 'SteelGrayDark', 12, (0.86, 0, 0.3))
    p.cano([(0.86, 1.03, 0.3), (0.86, 1.2, 0.27), (0.82, 1.29, 0.12), (0.8, 1.27, 0.02)], 0.008, 'SteelGrayDark', 6, 0.06)
    p.cano([(0.8, 1.28, 0.04), (0.797, 1.255, -0.02), (0.794, 1.235, -0.06)], [0.014, 0.022, 0.019], 'Rubber', 10)
    p.bloco(-1.0, 1.015, 0.32, -0.5, 1.03, 0.45, 'WoodDark', 0.0)
    for q in range(6): p.bloco(-0.98 + q * 0.082, 1.0, 0.325, -0.91 + q * 0.082, 1.16 - 0.02 * (q % 3), 0.352, coresMala[q], em='d')


@refaz('aero_telescopio', 0.44, 0.79, 1.49, 'luneta de moeda do terraço com visor e punhos; olha para +z', fora=True, variantes=2, centra='x')
def telescopio(p, rng, i):
    cor, escura = ((teal, 'DeepBlue'), (laranja, 'JumpOrange'))[i]
    p.torno([(0.21, 0), (0.22, 0.015), (0.21, 0.04), (0.15, 0.06), (0.09, 0.11), (0.07, 0.17), (0.06, 0.9), (0.08, 0.94), (0.1, 0.98), (0.1, 1.02), (0.06, 1.05), (0.055, 1.1)], cor, 20)
    for q in range(4): paraf(p, math.cos(math.tau * (q + 0.5) / 4) * 0.175, 0.052, math.sin(math.tau * (q + 0.5) / 4) * 0.175, 0.016, 'SteelGrayLight', 'y')
    for s in (-1, 1): p.prisma([(-0.07, 1.06), (0.07, 1.06), (0.05, 1.2), (0.04, 1.36), (-0.04, 1.36), (-0.05, 1.2)], 'x', s * 0.165, s * 0.19, 'SteelGrayDark')
    p.bloco(-0.19, 1.05, -0.07, 0.19, 1.085, 0.07, 'SteelGrayDark', 0.008)
    for s in (-1, 1): p.torno([(0.04, s * 0.18), (0.04, s * 0.205), (0.02, s * 0.215)], cor, 14, (0, 1.31, 0), 'x')
    with p.frame(0, 1.31, 0, 0, 6):
        chapaR(p, 0, 0, -0.18, 0.31, 0.34, 0.3, 0.1, 'SteelGrayLight', 0.03, 4, eixo='z')
        p.bloco(-0.012, 0.135, -0.14, 0.012, 0.165, 0.13, escura, 0.006)
        for s in (-1, 1):
            p.torno([(0.068, 0.15), (0.068, 0.2), (0.076, 0.21), (0.082, 0.36), (0.084, 0.385), (0.074, 0.385), (0.07, 0.36)], 'SteelGrayDark', 18, (s * 0.078, 0, 0), 'z')
            p.torno([(0.072, 0.35), (0.05, 0.362), (0.01, 0.366)], 'VisorShine', 16, (s * 0.078, 0, 0), 'z')
            p.torno([(0.034, -0.17), (0.034, -0.24), (0.044, -0.255), (0.044, -0.285), (0.03, -0.285), (0.026, -0.27)], 'Rubber', 14, (s * 0.045, 0.03, 0), 'z')
        p.cano([(-0.1, -0.1, -0.16), (-0.1, -0.13, -0.27), (0.1, -0.13, -0.27), (0.1, -0.1, -0.16)], 0.011, 'SteelGrayDark', 8, 0.04)
    with p.frame(0, 0.86, 0, 180):
        chapaR(p, 0, 0, 0.04, 0.15, 0.075, 0.24, 0.02, 'SteelGrayLight', 0.008, 2, eixo='z')
        p.bloco(-0.018, 0.045, 0.113, 0.018, 0.05, 0.1185, 'CharLens', em='d')
        chapaR(p, 0, -0.03, 0.113, 0.1, 0.005, 0.07, 0.01, 'EyeWhite', 0.001, 1, 'd', 'z', False)
        p.texto('MOEDA', (0, -0.03, 0.1195), 0.022, 'HullRed', em='d', largura=0.075)


@refaz('aero_galley', 2.12, 0.74, 2.04, 'copa de avião com fornos, gavetas de carrinho, cafeteira e pia', frente=0.6, variantes=2)
def galley(p, rng, i):
    creme_, azul = 'Bone', teal
    p.bloco(-1.03, 0, -0.33, 1.03, 0.08, 0.27, 'SteelGrayDark')
    p.bloco(-1.05, 0.07, -0.36, 1.05, 0.91, 0.3, 'SteelGrayLight', 0.008)
    chapaR(p, 0, 0.905, 0.0, 2.12, 0.05, 0.74, 0.03, 'EyeWhite', 0.01, 3)
    p.bloco(-1.05, 0.95, -0.36, 1.05, 1.32, -0.3, 'SteelGrayLight')
    p.bloco(-1.05, 1.3, -0.36, 1.05, 2.04, 0.1, creme_, 0.012)
    for q in range(4):
        x = -0.7725 + q * 0.515
        cor = (azul, 'SteelGrayLight')[(q + i) % 2]
        chapaR(p, x, 0.49, 0.297, 0.495, 0.02, 0.79, 0.02, cor, 0.006, 2, eixo='z')
        chapaR(p, x, 0.42, 0.315, 0.36, 0.007, 0.5, 0.02, cor, 0.003, 2, eixo='z', liso=False)
        puxador(p, x, 0.8, 0.317, 0.22, 'SteelGrayDark')
        p.bloco(x - 0.05, 0.858, 0.31, x + 0.05, 0.876, 0.336, 'Red' if q % 2 else 'SteelGrayDark', 0.0, em='d')
        etiqueta(p, x, 0.7, 0.317, 0.1, 0.04)
        for s in (-1, 1): p.bloco(x + s * 0.17 - 0.02, 0.1, 0.315, x + s * 0.17 + 0.02, 0.13, 0.33, 'SteelGrayDark', em='d')
    for q in range(4):
        x = -0.7725 + q * 0.515
        if q in (1, 2):
            chapaR(p, x, 1.68, 0.097, 0.49, 0.022, 0.68, 0.02, 'SteelGrayLight', 0.006, 2, eixo='z')
            chapaR(p, x, 1.62, 0.117, 0.36, 0.008, 0.36, 0.03, 'CharLens', 0.002, 2, eixo='z', liso=False)
            puxador(p, x, 1.85, 0.119, 0.3, 'SteelGrayDark')
            for k in range(3): p.torno([(0.018, 0), (0.018, 0.012), (0.014, 0.016)], ('Rubber', 'Rubber', 'Red')[k], 10, (x - 0.14 + k * 0.06, 1.95, 0.119), 'z', em='d')
            p.bloco(x + 0.05, 1.932, 0.117, x + 0.18, 1.968, 0.1225, 'LightBladeGreen', em='g')
        else:
            chapaR(p, x, 1.68, 0.097, 0.49, 0.022, 0.68, 0.02, (azul, creme_)[(q + i) % 2], 0.006, 2, eixo='z')
            p.torno([(0.026, 0), (0.026, 0.006), (0.016, 0.008), (0.016, 0.018)], 'SteelGrayLight', 12, (x, 1.42, 0.119), 'z')
            p.bloco(x - 0.045, 1.413, 0.134, x + 0.012, 1.427, 0.142, 'SteelGrayDark', em='d')
    for x in (-0.5, 0.5): p.bloco(x - 0.25, 1.288, -0.15, x + 0.25, 1.302, -0.05, 'Flash', em='g')
    with p.frame(-0.62, 0.953, -0.12):
        chapaR(p, 0, 0, 0, 0.28, 0.035, 0.32, 0.02, 'SteelGrayDark', 0.006, 2)
        p.bloco(-0.13, 0.03, -0.155, 0.13, 0.3, -0.04, 'SteelGrayDark', 0.012)
        chapaR(p, 0, 0.25, 0, 0.28, 0.07, 0.3, 0.02, 'SteelGrayLight', 0.01, 2)
        p.torno([(0.06, 0.036), (0.078, 0.05), (0.08, 0.13), (0.055, 0.19), (0.058, 0.205)], 'Leather', 16, (0, 0, 0.06))
        p.torno([(0.059, 0.2), (0.06, 0.215), (0.03, 0.226)], 'Rubber', 14, (0, 0, 0.06))
        p.cano([(0.055, 0.19, 0.06), (0.125, 0.185, 0.08), (0.125, 0.09, 0.08), (0.075, 0.08, 0.07)], 0.009, 'Rubber', 6, 0.03)
        for k in range(2): p.torno([(0.009, 0), (0.009, 0.008)], ('LightBladeGreen', 'LightBladeRed')[k], 8, (-0.09 + k * 0.05, 0.285, 0.15), 'z', em='g')
    for q in range(3):
        for k in range(2 + (q == 1) * 2): p.torno([(0.028, 0), (0.038, 0.075), (0.041, 0.078), (0.036, 0.078)], 'EyeWhite', 12, (0.0 + q * 0.105, 0.954 + k * 0.022, -0.08), em='d')
    p.torno([(0.17, 0.95), (0.175, 0.962), (0.16, 0.962), (0.14, 0.957), (0.03, 0.956)], 'SteelGrayDark', 20, (0.7, 0, 0.02))
    p.cano([(0.7, 0.95, -0.2), (0.7, 1.16, -0.2), (0.7, 1.19, -0.12), (0.7, 1.14, -0.05)], 0.013, 'SteelGrayLight', 8, 0.04)
    for s in (-1, 1): p.torno([(0.022, 0.952), (0.022, 0.975), (0.03, 0.98), (0.026, 1.0)], ('LightBlade', 'Red')[s > 0], 10, (0.7 + s * 0.08, 0, -0.2), em='d')


@refaz('aero_carrinho_servico', 0.43, 0.93, 1.22, 'carrinho de serviço de bordo com garrafas, copos e gelo', variantes=2)
def carrinhoServico(p, rng, i):
    for x in (-0.15, 0.15):
        for z in (-0.33, 0.33):
            p.torno([(0.04, -0.013), (0.048, -0.008), (0.048, 0.008), (0.04, 0.013)], 'Rubber', 14, (x, 0.048, z), 'x')
            for s in (-1, 1): p.bloco(x + s * 0.019 - 0.003, 0.04, z - 0.014, x + s * 0.019 + 0.003, 0.11, z + 0.014, 'SteelGrayDark')
    p.bloco(-0.205, 0.1, -0.42, 0.205, 0.145, 0.42, 'SteelGrayDark', 0.008)
    chapaR(p, 0, 0.14, 0, 0.39, 0.82, 0.8, 0.015, 'SteelGrayLight', 0.006, 2)
    chapaR(p, 0, 0.955, 0, 0.43, 0.04, 0.88, 0.03, (teal, laranja)[i], 0.01, 3)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            chapaR(p, 0, 0.55, 0.397, 0.36, 0.018, 0.76, 0.015, 'Bone', 0.005, 2, eixo='z')
            p.bloco(-0.15, 0.78, 0.412, 0.15, 0.85, 0.417, (teal, laranja)[i])
            p.texto('COQUEIRO', (0, 0.815, 0.419), 0.034, 'EyeWhite', em='d', largura=0.22)
            puxador(p, 0, 0.68, 0.415, 0.2, 'SteelGrayDark', sai=0.03)
            p.bloco(-0.05, 0.16, 0.41, 0.05, 0.185, 0.45, 'Red' if s > 0 else 'TrinitMid', 0.006)
            p.cano([(-0.17, 0.98, 0.42), (-0.17, 1.03, 0.45), (0.17, 1.03, 0.45), (0.17, 0.98, 0.42)], 0.011, 'SteelGrayDark', 8, 0.02)
    y = 0.994
    p.bloco(-0.19, y, -0.36, 0.19, y + 0.008, -0.02, 'SteelGrayLight')
    for x, z, cor, h in ((-0.12, -0.28, 'LeafDark', 0.22), (-0.03, -0.26, 'ScorpionDark', 0.2), (0.07, -0.28, 'LeafDark', 0.22), (-0.1, -0.15, 'EyeWhite', 0.18)):
        p.torno([(0.032, 0), (0.036, 0.008), (0.036, h * 0.55), (0.028, h * 0.68), (0.013, h * 0.78), (0.013, h * 0.95), (0.015, h * 0.96), (0.013, h)], cor, 12, (x, y + 0.006, z))
        p.torno([(0.0365, h * 0.18), (0.037, h * 0.2), (0.037, h * 0.45), (0.0365, h * 0.47)], 'Paper', 12, (x, y + 0.006, z), tampas=(False, False), em='d')
    p.torno([(0.05, 0), (0.07, 0.02), (0.08, 0.11), (0.085, 0.112), (0.076, 0.112), (0.074, 0.09)], 'SteelGrayLight', 16, (0.08, y + 0.006, -0.13))
    for q in range(5): p.caixa((0.08 + math.cos(q * 1.3) * 0.035, y + 0.1, -0.13 + math.sin(q * 1.3) * 0.035), (0.035, 0.035, 0.035), 'Ice', 0.0, (q * 40, 20, 10 * q), em='d')
    for q in range(3):
        for k in range(3 - q % 2): p.torno([(0.024, 0), (0.032, 0.075), (0.034, 0.078), (0.03, 0.078)], 'EyeWhite', 12, (-0.11 + q * 0.1, y + k * 0.02, 0.1), em='d')
    p.bloco(-0.13, y, 0.2, 0.05, y + 0.05, 0.32, 'EyeWhite', 0.006)
    p.bloco(0.09, y, 0.2, 0.17, y + 0.012, 0.32, 'Paper')


def manche(p, x):
    p.cano([(x, 0, 0), (x, 0.55, -0.06), (x, 0.7, -0.16)], 0.025, 'SteelGrayDark', 6, 0.1)
    p.cano([(x - 0.16, 0.86, -0.18), (x - 0.15, 0.7, -0.17), (x + 0.15, 0.7, -0.17), (x + 0.16, 0.86, -0.18)], 0.018, 'ClothBlack', 6, 0.04)


@cid('aero_painel_cabine', 3.24, 1.00, 1.28, 'painel de comando do avião com manches; pilotos em -z', centra='', luz=(0, 1.2, -0.7), brilho=('TorchGlow', 4.0, 0.9), solido=[(-1.65, 0, -0.05, 1.65, 1.2, 0.5)])
def painelCabine(p, rng, i):
    p.prisma([(0.5, 0), (0.5, 1.2), (0.3, 1.28), (-0.12, 1.24), (-0.06, 0.62), (0.06, 0.58), (0.1, 0)], 'x', -1.62, 1.62, 'SteelGrayDark', encolhe=0.02)
    with p.frame(0, 0.92, -0.09, 180, 5):
        for q in range(12):
            for t in range(2):
                x, y = -1.45 + q * 0.264, -0.14 + t * 0.26
                r = 0.1 if q not in (5, 6) else 0.07
                p.torno([(r, 0), (r, 0.018), (r * 0.88, 0.02)], 'ClothBlack', 12, (x, y, 0), 'z')
                p.disco((x, y, 0.0215), r * 0.84, 'CharLens', 12)
                a = rng.uniform(0, math.tau)
                p.barra((x, y, 0.025), (x + math.cos(a) * r * 0.7, y + math.sin(a) * r * 0.7, 0.025), 0.01, 0.004, 'TorchGlow' if (q + t) % 3 else 'LightBladeGreen', em='g')
    p.bloco(-0.22, 0, -0.5, 0.22, 0.7, 0.1, 'SteelGrayDark', 0.02)
    for q in range(4): p.barra((-0.13 + q * 0.085, 0.7, -0.25), (-0.13 + q * 0.085, 0.86, -0.2 + 0.03 * q), 0.03, 0.02, ('EyeWhite', 'ClothBlack', 'ClothRed', 'EyeWhite')[q])
    for x in (-0.95, 0.95): manche(p, x)


@refaz('aero_poltrona_piloto', 0.68, 0.77, 1.20, 'poltrona de piloto com cintos, trilho e braços; frente em +z', familia='assento')
def poltronaPiloto(p, rng, i):
    for x in (-0.16, 0.16):
        p.bloco(x - 0.03, 0, -0.32, x + 0.03, 0.03, 0.34, 'SteelGrayLight', 0.006)
        p.prisma([(-0.2, 0.025), (0.2, 0.025), (0.12, 0.27), (-0.12, 0.27)], 'x', x - 0.018, x + 0.018, 'SteelGrayDark')
    p.bloco(-0.2, 0.1, -0.06, 0.2, 0.14, 0.06, 'SteelGrayDark', 0.006)
    chapaR(p, 0, 0.255, 0.02, 0.5, 0.06, 0.54, 0.05, 'SteelGrayDark', 0.01, 3)
    coxim(p, 0, 0.3, 0.03, 0.52, 0.15, 0.56, 'Leather', None, 0.08, 0.2)
    for s in (-1, 1): p.cano([(s * 0.12, 0.468, 0.27), (s * 0.125, 0.476, 0.05), (s * 0.13, 0.464, -0.18)], 0.005, 'RootDark', 5, em='d')
    with p.frame(0, 0.42, -0.24, 0, -8):
        sec = lambda y, a, f, t: [(u * (a / 2), y, v) for u, v in ((-1, t * 0.5), (-1, f * 0.7), (-0.75, f), (-0.35, f * 0.65), (0.35, f * 0.65), (0.75, f), (1, f * 0.7), (1, t * 0.5), (0.8, t), (-0.8, t))]
        p.aneis([sec(-0.02, 0.44, 0.06, -0.06), sec(0.03, 0.5, 0.09, -0.08), sec(0.22, 0.52, 0.115, -0.09), sec(0.42, 0.49, 0.095, -0.08), sec(0.54, 0.42, 0.075, -0.065), sec(0.575, 0.34, 0.04, -0.04)], 'Leather', liso=True)
        chapaR(p, 0, 0.29, -0.108, 0.42, 0.04, 0.5, 0.06, 'SteelGrayDark', 0.01, 3, eixo='z')
        for s in (-1, 1):
            p.cano([(s * 0.07, 0.5, -0.02), (s * 0.07, 0.66, -0.01)], 0.009, 'SteelGrayLight', 8)
            p.folha([[(s * 0.11 + a, y, z) for a in (-0.024, 0.024)] for y, z in ((0.572, -0.05), (0.582, 0.02), (0.55, 0.085), (0.42, 0.105), (0.24, 0.112), (0.08, 0.1), (0.045, 0.13))], 'Canvas', 0.006)
            p.bloco(s * 0.11 - 0.03, 0.3, 0.108, s * 0.11 + 0.03, 0.33, 0.122, 'SteelGrayLight', em='d')
        coxim(p, 0, 0.6, 0.0, 0.32, 0.17, 0.13, 'Leather', None, 0.05, 0.15)
        p.torno([(0.035, 0), (0.035, 0.014), (0.02, 0.018)], 'HullRed', 12, (0, 0.07, 0.108), 'z')
    for s in (-1, 1):
        p.cano([(s * 0.27, 0.62, -0.26), (s * 0.31, 0.63, -0.2), (s * 0.31, 0.635, 0.14)], 0.014, 'SteelGrayLight', 8, 0.03)
        chapaR(p, s * 0.305, 0.632, 0.0, 0.065, 0.04, 0.34, 0.03, 'Rubber', 0.012, 3)
        p.torno([(0.035, s * 0.2), (0.035, s * 0.285)], 'SteelGrayDark', 12, (0, 0.62, -0.262), 'x')
    p.cano([(0.23, 0.285, 0.12), (0.3, 0.28, 0.14), (0.3, 0.33, 0.22)], 0.009, 'SteelGrayLight', 6, 0.02, em='d')
    p.bola((0.3, 0.335, 0.225), 0.018, 'Red', 0, em='d')


def motorRadial(p, x=0, y=0, z=0, cor='SteelGrayDark', em='k', raio=0.55):
    with p.frame(x, y, z):
        p.torno([(raio * 0.42, -0.5), (raio * 0.5, -0.45), (raio * 0.5, 0.3), (raio * 0.3, 0.5)], cor, 14, (0, 0, 0), 'z', em=em)
        for q in range(9):
            a = math.tau * q / 9
            c, s = math.cos(a), math.sin(a)
            p.cano([(c * raio * 0.45, s * raio * 0.45, 0), (c * raio * 0.95, s * raio * 0.95, 0)], raio * 0.17, 'SteelGrayLight', 7, em=em)
            for t in (0.6, 0.72, 0.84): p.cano([(c * raio * t, s * raio * t, 0), (c * raio * (t + 0.03), s * raio * (t + 0.03), 0)], raio * 0.215, 'SteelGrayDark', 7, em=em)
            p.cano([(c * raio * 0.9, s * raio * 0.9, -0.1), (c * raio * 0.6, s * raio * 0.6, -0.42)], 0.03, 'CopperWorn', 5, em=em)
        p.torno([(0.07, 0.45), (0.07, 0.72)], 'SteelGrayLight', 8, (0, 0, 0), 'z', em=em)


@cid('aero_motor', 1.43, 1.59, 1.91, 'motor de avião no cavalete com rodas', fora=True)
def motorPeca(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 0.66 - 0.05, 0.12, -0.75, s * 0.66 + 0.05, 0.24, 0.75, 'MechaYellow')
        p.barra((s * 0.66, 0.2, -0.6), (s * 0.3, 1.2, -0.42), 0.08, 0.08, 'MechaYellow')
        p.barra((s * 0.66, 0.2, 0.5), (s * 0.3, 1.2, -0.38), 0.08, 0.08, 'MechaYellow')
        for z in (-0.65, 0.65): p.torno([(0.1, -0.03), (0.1, 0.03)], 'Rubber', 10, (s * 0.66, 0.1, z), 'x')
    for z in (-0.65, 0.65): p.bloco(-0.66, 0.14, z - 0.04, 0.66, 0.22, z + 0.04, 'MechaYellow')
    p.bloco(-0.34, 1.12, -0.5, 0.34, 1.28, -0.36, 'MechaYellow')
    motorRadial(p, 0, 1.25, 0.12, raio=0.68)


def helice(p, x, y, z, r, pas=4, cor='SteelGrayDark', giro=0.3, em='k', bico=laranja):
    with p.frame(x, y, z):
        p.torno([(0.13, -0.1), (0.165, -0.08), (0.17, 0.06), (0.165, 0.1), (0.14, 0.22), (0.095, 0.32), (0.045, 0.39), (0.006, 0.42)], bico, 20, (0, 0, 0), 'z', em=em)
        p.torno([(0.172, -0.045), (0.176, -0.035), (0.176, -0.015), (0.172, -0.005)], 'SteelGrayLight', 20, (0, 0, 0), 'z', (False, False), em='d')
        for q in range(pas):
            a = giro + math.tau * q / pas
            u, v, n = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0)), Vector((0, 0, 1))
            def seg(t, w, inc, e):
                c, s = math.cos(inc), math.sin(inc)
                return [tuple(u * t + v * (a_ * w * c - b_ * e * s) + n * (a_ * w * s + b_ * e * c)) for a_, b_ in ((-1, 0), (-0.6, 0.7), (0.1, 1), (0.7, 0.5), (1, 0), (0.6, -0.3), (0, -0.45), (-0.6, -0.35))]
            p.cano([tuple(u * 0.13), tuple(u * 0.22)], [0.05, 0.036], 'SteelGrayDark', 12, em=em)
            p.aneis([seg(0.19, 0.035, 1.05, 0.03), seg(r * 0.4, 0.075, 0.75, 0.024), seg(r * 0.6, 0.095, 0.55, 0.018), seg(r * 0.8, 0.092, 0.42, 0.013), seg(r * 0.9, 0.08, 0.36, 0.01)], cor, liso=True, em=em)
            p.aneis([seg(r * 0.9, 0.0805, 0.36, 0.0105), seg(r * 0.97, 0.06, 0.32, 0.008), seg(r, 0.025, 0.3, 0.004)], 'Hazard', liso=True, em=em)


@refaz('aero_helices', 2.56, 1.02, 1.31, 'duas hélices penduradas no cavalete da oficina', fora=False)
def helices(p, rng, i):
    for x in (-1.12, 1.12):
        for s in (-1, 1): p.barra((x, 0.0, s * 0.38), (x, 1.06, s * 0.03), 0.075, 0.055, 'WoodLight', 0.007)
        p.barra((x, 0.32, -0.29), (x, 0.32, 0.29), 0.03, 0.08, 'PlankDark')
        for s in (-1, 1): p.bloco(x - 0.045, 0, s * 0.38 - 0.05, x + 0.045, 0.02, s * 0.38 + 0.05, 'SteelGrayDark')
    p.bloco(-1.28, 1.02, -0.05, 1.28, 1.12, 0.05, 'WoodLight', 0.01)
    p.bloco(-1.1, 0.3, -0.29, 1.1, 0.345, -0.22, 'PlankDark', 0.006)
    for x in (-1.12, 1.12): parafs(p, [(x - 0.03, 1.07, 0.05), (x + 0.03, 1.07, 0.05)], 0.014, 'SteelGrayLight')
    for q, x in enumerate((-0.58, 0.58)):
        for s in (-1, 1): p.cano([(x + s * 0.06, 1.03, 0.045), (x + s * 0.06, 1.03, 0.09), (x + s * 0.04, 0.73, 0.1)], 0.012, 'SteelGrayDark', 8, 0.03)
        p.cano([(x, 0.7, 0.02), (x, 0.7, 0.14)], 0.055, 'SteelGrayDark', 14)
        helice(p, x, 0.7, 0.17, 0.6, 3, 'SteelGrayLight', 0.5 + q * 1.0, bico=('SteelGrayDark', 'HullRed')[q])
    p.bloco(-0.12, 0.345, -0.3, 0.12, 0.36, -0.2, 'ClothRed')


@refaz('aero_tanque', 7.36, 3.05, 3.86, 'tanque deitado de querosene com escada, passarela, berços e válvulas; comprido em x', fora=True, variantes=2, solido=[(-3.6, 0.5, -1.35, 3.6, 3.4, 1.35)], centra='')
def tanqueGrande(p, rng, i):
    cor, faixa = 'EyeWhite', (laranja, teal)[i]
    cap = [(0.0, 0.02), (0.45, 0.06), (0.85, 0.16), (1.15, 0.32), (1.33, 0.5), (1.4, 0.72)]
    p.torno([(max(r, 0.01), -3.7 + d) for r, d in cap] + [(max(r, 0.01), 3.7 - d) for r, d in cap[::-1]], cor, 32, (0, 1.95, 0), 'x')
    for x in (-2.95, -1.5, 0.0, 1.5, 2.95): p.torno([(1.4, -0.03), (1.408, -0.02), (1.408, 0.02), (1.4, 0.03)], 'WinterShade', 32, (x, 1.95, 0), 'x', (False, False), em='d')
    for x in (-1.15, 1.15): p.torno([(1.399, -0.13), (1.412, -0.12), (1.412, 0.12), (1.399, 0.13)], faixa, 32, (x, 1.95, 0), 'x', (False, False))
    for x in (-2.2, 2.2):
        arco = [(math.cos(math.radians(a)) * 1.425, 1.95 + math.sin(math.radians(a)) * 1.425) for a in range(-150, -29, 12)]
        p.prisma([(-1.35, 0), (1.35, 0), (1.35, 0.25), (1.24, 0.4), (arco[-1][0], arco[-1][1])] + arco[::-1][1:] + [(-1.24, 0.4), (-1.35, 0.25)], 'x', x - 0.22, x + 0.22, 'Concrete')
        p.cano([(x, 1.95 + math.sin(math.radians(a)) * 1.415, math.cos(math.radians(a)) * 1.415) for a in range(-34, 215, 12)], 0.022, 'SteelGrayDark', 6)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            chapaR(p, 0, 1.95, 1.385, 1.94, 0.04, 0.56, 0.05, cor, 0.008, 3, eixo='z', liso=False)
            p.texto(('QUEROSENE', 'GASOLINA')[i], (0, 1.95, 1.4275), 0.28, 'BossReserved02', largura=1.62)
            with p.frame(2.2 * 1, 1.95, 1.4, 0, 0, 45): chapaR(p, 0, 0, 0.0, 0.42, 0.02, 0.42, 0.03, 'Red', 0.004, 2, eixo='z', liso=False)
            p.torno([(0.03, 0.02), (0.075, 0.021), (0.045, 0.024)], 'EyeWhite', 10, (2.2, 1.92, 1.398), 'z', (True, True), em='d')
            p.prisma([(-0.05 + 2.2, 1.93), (0.05 + 2.2, 1.93), (0.025 + 2.2, 2.0), (2.21, 2.09), (2.17, 2.0)], 'z', 1.419, 1.424, 'EyeWhite', em='d')
    p.torno([(0.32, 3.3), (0.32, 3.46), (0.38, 3.47), (0.38, 3.51), (0.34, 3.55), (0.1, 3.58)], 'SteelGrayDark', 20, (0, 0, 0))
    for q in range(8): paraf(p, math.cos(math.tau * q / 8) * 0.35, 3.51, math.sin(math.tau * q / 8) * 0.35, 0.02, 'SteelGrayLight', 'y')
    p.cano([(-0.8, 3.3, 0), (-0.8, 3.62, 0), (-0.8, 3.72, 0.08), (-0.8, 3.64, 0.16)], 0.04, 'SteelGrayLight', 10, 0.06)
    for z in (-0.42, 0.42):
        p.bloco(-1.9, 3.36, z - 0.03, 1.9, 3.41, z + 0.03, 'SteelGrayDark')
        for x in (-1.7, -0.6, 0.6, 1.7): p.bloco(x - 0.025, 3.18, z - 0.025, x + 0.025, 3.38, z + 0.025, 'SteelGrayDark')
        if z < 0:
            for x in (-1.88, -0.63, 0.63, 1.88): p.cano([(x, 3.4, z - 0.02), (x, 3.84, z - 0.02)], 0.017, 'Hazard', 8)
            for y in (3.62, 3.84): p.cano([(-1.88, y, z - 0.02), (1.88, y, z - 0.02)], 0.017, 'Hazard', 8)
    for q in range(13):
        x = -1.85 + q * 0.3083
        if abs(x) > 0.4 and abs(x + 0.8) > 0.08: p.bloco(x - 0.13, 3.405, -0.44, x + 0.13, 3.425, 0.44, 'SteelGrayLight', em='d')
    for s in (-1, 1): p.cano([(-1.55 + s * 0.21, 0.02, 1.5), (-1.55 + s * 0.21, 2.6, 1.5), (-1.55 + s * 0.21, 3.44, 0.72), (-1.55 + s * 0.21, 3.44, 0.42)], 0.02, 'SteelGrayDark', 8, 0.2)
    for q in range(9): p.cano([(-1.76, 0.3 + q * 0.28, 1.5), (-1.34, 0.3 + q * 0.28, 1.5)], 0.014, 'SteelGrayLight', 6, em='d')
    for q in range(3): p.cano([(-1.76, 2.74 + q * 0.24, 1.37 - q * 0.223), (-1.34, 2.74 + q * 0.24, 1.37 - q * 0.223)], 0.014, 'SteelGrayLight', 6, em='d')
    for y in (1.2, 2.3):
        for s in (-1, 1): p.cano([(-1.55 + s * 0.21, y, 1.5), (-1.55 + s * 0.21, y, 1.1)], 0.014, 'SteelGrayDark', 6)
    p.cano([(2.9, 0.72, 0.3), (2.9, 0.34, 0.5), (2.9, 0.34, 1.52)], 0.07, 'SteelGrayLight', 14, 0.18)
    for z in (0.82, 1.18, 1.5): p.torno([(0.12, -0.022), (0.12, 0.022)], 'SteelGrayDark', 16, (2.9, 0.34, z), 'z')
    p.torno([(0.095, -0.1), (0.11, -0.05), (0.11, 0.05), (0.095, 0.1)], 'HullRed', 16, (2.9, 0.34, 1.0), 'z')
    p.cano([(2.9, 0.42, 1.0), (2.9, 0.64, 1.0)], 0.02, 'SteelGrayLight', 8)
    argolaCano(p, (2.9, 0.64, 1.0), 0.12, 0.014, 'HullRed', 'y', 16)
    for a in (0, 60, 120): p.cano([(2.9 + math.cos(math.radians(a)) * 0.12, 0.64, 1.0 + math.sin(math.radians(a)) * 0.12), (2.9 - math.cos(math.radians(a)) * 0.12, 0.64, 1.0 - math.sin(math.radians(a)) * 0.12)], 0.009, 'HullRed', 6)
    p.bloco(2.8, 0, 1.1, 3.0, 0.28, 1.26, 'Concrete', 0.012)


@refaz('aero_bomba', 0.93, 0.72, 1.75, 'bomba de combustível de pista com relógio, mangueira em carretel e bico', fora=True, frente=0.0)
def bombaPista(p, rng, i):
    p.bloco(-0.45, 0, -0.33, 0.45, 0.11, 0.33, 'Concrete', 0.015)
    chapaR(p, 0, 0.105, 0, 0.8, 1.35, 0.5, 0.06, laranja, 0.01, 3)
    p.bloco(-0.41, 0.105, -0.26, 0.41, 0.18, 0.26, 'SteelGrayDark', 0.01)
    chapaR(p, 0, 1.45, 0, 0.86, 0.3, 0.56, 0.07, 'EyeWhite', 0.016, 3)
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            chapaR(p, 0, 1.6, 0.276, 0.74, 0.008, 0.2, 0.03, 'BossReserved02', 0.002, 2, eixo='z', liso=False)
            p.texto('AVIAÇÃO', (0, 1.595, 0.2865), 0.1, 'EyeWhite', largura=0.56)
    chapaR(p, 0, 1.17, 0.246, 0.68, 0.014, 0.42, 0.04, 'EyeWhite', 0.004, 3, eixo='z', liso=False)
    manometro(p, -0.17, 1.2, 0.26, 0.115, 35, 'EyeWhite', 'SteelGrayDark')
    for q, (t, v) in enumerate((('LITROS', '0342'), ('TOTAL', '1287'))):
        p.bloco(0.02, 1.225 - q * 0.17, 0.258, 0.3, 1.31 - q * 0.17, 0.268, 'DeepBlack')
        p.texto(v, (0.16, 1.267 - q * 0.17, 0.27), 0.055, 'EyeWhite', em='d', largura=0.22)
        p.texto(t, (0.16, 1.335 - q * 0.17, 0.262), 0.024, 'Rubber', em='d')
    p.torno([(0.13, 0.24), (0.13, 0.275), (0.08, 0.28), (0.08, 0.36), (0.1, 0.365), (0.1, 0.38), (0.04, 0.385)], 'SteelGrayDark', 20, (0.06, 0.62, 0), 'z')
    argolaCano(p, (0.06, 0.62, 0.288), 0.262, 0.012, 'SteelGrayDark', 'z', 24, 6)
    for g in range(4):
        a = math.radians(45 + g * 90)
        p.cano([(0.06 + math.cos(a) * 0.08, 0.62 + math.sin(a) * 0.08, 0.285), (0.06 + math.cos(a) * 0.262, 0.62 + math.sin(a) * 0.262, 0.288)], 0.012, 'SteelGrayDark', 6)
    pts = [(0.06 + math.cos(-math.tau * 3.75 * q / 60) * (0.1 + 0.15 * q / 60), 0.62 + math.sin(-math.tau * 3.75 * q / 60) * (0.1 + 0.15 * q / 60), 0.316) for q in range(61)]
    p.cano(pts + [(0.2, 0.9, 0.312), (0.36, 0.98, 0.29), (0.42, 0.95, 0.2)], 0.019, 'Rubber', 8)
    p.bloco(0.39, 0.72, 0.06, 0.45, 1.0, 0.2, 'SteelGrayDark', 0.01)
    p.cano([(0.44, 0.93, 0.2), (0.45, 0.9, 0.15), (0.45, 0.84, 0.12)], [0.02, 0.026, 0.024], 'SteelGrayLight', 10)
    p.cano([(0.45, 0.85, 0.12), (0.45, 0.76, 0.11), (0.45, 0.7, 0.08)], 0.014, 'SteelGrayLight', 8, 0.03)
    with p.frame(0, 0, 0, 180):
        venezianas(p, -0.2, 0.2, 0.34, 0.58, 0.2535, 6, laranja, 'CharLens')
    chapaR(p, -0.3, 0.24, 0.246, 0.13, 0.008, 0.1, 0.012, 'Hazard', 0.002, 1, 'd', 'z', False)


def cabineCaminhao(p, z0, z1, cor, w=1.18, alto=2.45, vidro='CharLens', roda=None, escura='SteelGrayDark'):
    arcos = [(roda[0], roda[1], roda[2] + 0.1)] if roda else []
    pol = lateralArcos(z0, z1 - 0.02, 0.55, arcos, [(z1, 0.62), (z1, 1.38), (z1 - 0.06, 1.5), (z1 - 0.36, alto - 0.12), (z1 - 0.48, alto), (z0 + 0.05, alto), (z0, alto - 0.05)])
    carroceria(p, pol, w, cor, 0.045)
    incl = math.degrees(math.atan2(0.3, alto - 1.62))
    ym, zm, h = (1.5 + alto - 0.12) / 2, z1 - 0.21, math.hypot(0.3, alto - 1.62)
    with p.frame(0, ym, zm, 0, -incl):
        chapaR(p, 0, 0, -0.01, w * 1.82, 0.022, h * 0.92, 0.07, 'Rubber', 0.005, 3, eixo='z', liso=False)
        chapaR(p, 0, 0, 0.004, w * 1.73, 0.013, h * 0.82, 0.06, vidro, 0.003, 3, eixo='z', liso=False)
        for x in (-0.6, 0.12):
            p.cano([(x, -h * 0.43, 0.018), (x + 0.02, -h * 0.4, 0.034), (x + 0.3, -h * 0.16, 0.03)], 0.008, 'SteelGrayDark', 5, em='d')
            p.barra((x + 0.1, -h * 0.36, 0.024), (x + 0.5, -h * 0.02, 0.024), 0.014, 0.018, 'Rubber', em='d')
    for s in (-1, 1):
        zf, zt = z1 - 0.24, z1 - 0.52
        vidroLado(p, s * w, [(z0 + 0.42, 1.52), (zf - 0.05, 1.52), (zt, alto - 0.17), (z0 + 0.42, alto - 0.17)], s, 'Rubber', vidro, 0.045)
        x = lambda e: ordena(s * (w - 0.006), s * (w + e))
        for z in (z0 + 0.32, z1 - 0.17): p.bloco(x(0.0075)[0], 1.12 if roda else 0.7, z, x(0.0075)[1], 1.5 if z > z0 + 0.5 else alto - 0.1, z + 0.014, 'CharLens', em='d')
        p.bloco(x(0.03)[0], 1.34, z0 + 0.38, x(0.03)[1], 1.375, z0 + 0.54, 'SteelGrayLight', 0.006, em='d')
        p.cano([(s * (w - 0.01), 1.3, z0 + 0.2), (s * (w + 0.05), 1.3, z0 + 0.2), (s * (w + 0.05), 1.95, z0 + 0.2), (s * (w - 0.01), 1.95, z0 + 0.2)], 0.014, 'SteelGrayLight', 8, 0.03, em='d')
        farol(p, s * (w - 0.3), 0.98, z1 - 0.004, 0.115)
        p.bloco(s * (w - 0.1) - 0.05, 0.9, z1 - 0.02, s * (w - 0.1) + 0.05, 1.06, z1 + 0.02, 'JumpOrange', 0.006)
        p.cano([(s * (w - 0.02), 1.55, z1 - 0.14), (s * (w + 0.2), 1.6, z1 - 0.04), (s * (w + 0.2), 2.1, z1 - 0.08), (s * (w - 0.02), 2.1, z1 - 0.32)], 0.014, 'SteelGrayDark', 8, 0.04)
        chapaR(p, s * (w + 0.18), 1.85, z1 - 0.09, 0.2, 0.05, 0.36, 0.04, 'Rubber', 0.012, 3, eixo='z')
        p.bloco(s * (w + 0.18) - 0.08, 1.7, z1 - 0.096, s * (w + 0.18) + 0.08, 2.0, z1 - 0.086, 'VisorShine', em='d')
        p.bloco(s * 0.62 - 0.05, alto - 0.004, z1 - 0.7, s * 0.62 + 0.05, alto + 0.045, z1 - 0.62, 'HotSpark', 0.008, em='g')
        if roda: arcoRoda(p, s * (w - 0.004), roda[1], roda[0], roda[2] + 0.085, s, escura, 0.05)
    chapaR(p, 0, 1.02, z1 - 0.012, w * 1.02, 0.026, 0.4, 0.05, 'SteelGrayDark', 0.006, 3, eixo='z', liso=False)
    for q in range(6): p.bloco(-w * 0.48, 0.865 + q * 0.054, z1 + 0.008, w * 0.48, 0.885 + q * 0.054, z1 + 0.026, 'SteelGrayLight', em='d')
    q4 = lambda e, z: [(a, 0.62 + c, z) for a, c in redondo(w * 2 + 0.06 - e * 2, 0.26 - e * 2, 0.05, 2)]
    p.aneis([q4(0, z1 - 0.12), q4(0, z1 + 0.09), q4(0.025, z1 + 0.13)], 'SteelGrayLight')
    p.bloco(-0.26, 0.56, z1 + 0.124, 0.26, 0.68, z1 + 0.138, 'WinterShade', em='d')
    p.texto('ILH-%04d' % (1974 + int(w * 100)), (0, 0.62, z1 + 0.14), 0.07, 'CharLens', em='d', largura=0.42)
    for s in (-1, 1): argolaCano(p, (s * 0.6, 0.62, z1 + 0.15), 0.045, 0.014, 'Red', 'x', 10, 6)


def persianaAco(p, x, z0, z1, y0, y1, s, cor='SteelGrayLight'):
    a = lambda e, f: ordena(s * (x + e), s * (x + f))
    p.bloco(a(-0.02, 0.012)[0], y0, z0, a(-0.02, 0.012)[1], y1, z1, cor)
    n = max(4, round((y1 - y0) / 0.085))
    for q in range(n):
        v = y0 + (y1 - y0) * q / n
        p.prisma([(s * (x + 0.01), v + 0.006), (s * (x + 0.024), v + 0.018), (s * (x + 0.024), v + (y1 - y0) / n - 0.018), (s * (x + 0.01), v + (y1 - y0) / n - 0.006)], 'z', z0 + 0.02, z1 - 0.02, cor)
    for z in (z0, z1): p.bloco(a(-0.01, 0.034)[0], y0 - 0.02, z - 0.025, a(-0.01, 0.034)[1], y1 + 0.02, z + 0.025, 'SteelGrayDark')
    p.bloco(a(-0.01, 0.036)[0], y1 - 0.005, z0, a(-0.01, 0.036)[1], y1 + 0.035, z1, 'SteelGrayDark')
    p.bloco(a(0, 0.04)[0], y0 + 0.01, z0 + 0.03, a(0, 0.04)[1], y0 + 0.045, z1 - 0.03, 'SteelGrayLight', 0.006)


@refaz('aero_bombeiro', 2.92, 7.43, 3.17, 'caminhão de bombeiros de pista com canhão, escada, persianas e mangotes; frente em +z', fora=True, solido=[(-1.2, 0, -3.6, 1.2, 2.6, 3.6)], centra='')
def bombeiro(p, rng, i):
    cor, escura = 'Red', 'HullRed'
    r = 0.56
    for x in (-0.42, 0.42): p.bloco(x - 0.06, 0.62, -3.5, x + 0.06, 0.82, 3.3, 'MetalDark')
    cabineCaminhao(p, 1.72, 3.5, cor, roda=(2.6, r, r))
    corpo = lateralArcos(-3.55, 1.62, 0.55, [(-2.5, r, r + 0.1), (-1.2, r, r + 0.1)], [(1.62, 2.34), (1.57, 2.4), (-3.5, 2.4), (-3.55, 2.34)])
    carroceria(p, corpo, 1.18, cor, 0.04)
    p.bloco(-1.05, 0.9, 1.58, 1.05, 2.2, 1.76, 'Rubber')
    for s in (-1, 1):
        x = lambda e: ordena(s * 1.17, s * (1.18 + e))
        p.bloco(x(0.008)[0], 1.26, -3.5, x(0.008)[1], 1.4, 1.58, 'EyeWhite')
        p.bloco(x(0.008)[0], 1.215, -3.5, x(0.008)[1], 1.235, 1.58, 'Hazard')
        p.bloco(x(0.008)[0], 1.26, 1.76, x(0.008)[1], 1.4, 1.98, 'EyeWhite')
        for z0, z1 in ((-3.32, -1.92), (-1.74, -0.34), (-0.16, 1.4)): persianaAco(p, 1.18, z0, z1, 1.5, 2.2, s)
        for z in (-2.5, -1.2, 2.6): pneu(p, s * 0.98, r, z, r, 0.36, 'WinterShade')
        for z in (-2.5, -1.2): arcoRoda(p, s * 1.176, r, z, r + 0.085, s, 'SteelGrayDark', 0.05)
        with p.frame(0, 0, 0, 90 * s): p.texto('BOMBEIROS', (-0.42 * s, 0.93, 1.1865), 0.24, 'EyeWhite', largura=1.35)
        p.bloco(ordena(s * 0.9, s * 1.2)[0], 0.42, -0.42, ordena(s * 0.9, s * 1.2)[1], 0.48, 1.5, 'SteelGrayDark', 0.008)
        for z in (-0.3, 1.38): p.bloco(ordena(s * 0.94, s * 1.02)[0], 0.44, z - 0.04, ordena(s * 0.94, s * 1.02)[1], 0.75, z + 0.04, 'SteelGrayDark')
        for z in (-3.3, -1.0, 1.3): p.bloco(s * 0.62 - 0.03, 2.385, z - 0.03, s * 0.62 + 0.03, 2.56, z + 0.03, 'SteelGrayDark')
        p.bloco(s * 0.62 - 0.025, 2.54, -3.45, s * 0.62 + 0.025, 2.63, 1.42, 'SteelGrayLight', 0.006)
        p.cano([(s * 1.08, 2.39, -3.3), (s * 1.08, 2.56, -3.3), (s * 1.08, 2.56, 1.3), (s * 1.08, 2.39, 1.3)], 0.02, 'SteelGrayLight', 8, 0.06)
        for z in (-1.8, -0.3): p.cano([(s * 1.08, 2.39, z), (s * 1.08, 2.56, z)], 0.014, 'SteelGrayLight', 6)
        for z in (-3.45, -0.24, 1.5): p.bloco(x(0.03)[0], 2.27, z - 0.05, x(0.03)[1], 2.33, z + 0.05, 'LightBladeRed', 0.0, em='g')
        q4 = lambda e, y: [(s * 0.78 + u * (0.2 - e), y, 2.86 + v * (0.12 - e)) for u, v in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        p.aneis([q4(-0.02, 2.44), q4(-0.02, 2.49)], 'SteelGrayDark')
        p.aneis([q4(0, 2.488), q4(0, 2.6), q4(0.035, 2.645)], 'LightBladeRed', em='g')
    for q in range(15): p.cano([(-0.61, 2.59, -3.3 + q * 0.32), (0.61, 2.59, -3.3 + q * 0.32)], 0.018, 'SteelGrayLight', 8, em='d')
    p.torno([(0.34, 2.38), (0.34, 2.42), (0.26, 2.43), (0.26, 2.5), (0.3, 2.505), (0.3, 2.54), (0.16, 2.56), (0.16, 2.72)], 'SteelGrayDark', 20, (0, 0, 2.2))
    for s in (-1, 1): p.prisma([(2.06, 2.68), (2.34, 2.68), (2.3, 2.98), (2.1, 2.98)], 'x', s * 0.16 - 0.015, s * 0.16 + 0.015, 'SteelGrayDark')
    p.torno([(0.06, -0.2), (0.06, 0.2)], 'SteelGrayLight', 12, (0, 2.9, 2.2), 'x')
    with p.frame(0, 2.9, 2.2, 0, -10):
        p.torno([(0.1, -0.22), (0.125, -0.2), (0.125, 0.12), (0.09, 0.2), (0.07, 0.72), (0.085, 0.78), (0.1, 0.94), (0.1, 0.98), (0.08, 0.98), (0.07, 0.86)], 'HullRed', 18, (0, 0, 0), 'z')
        for z in (0.2, 0.72): p.torno([(0.098 - 0.03 * (z > 0.5), z - 0.02), (0.108 - 0.03 * (z > 0.5), z - 0.01), (0.108 - 0.03 * (z > 0.5), z + 0.015), (0.098 - 0.03 * (z > 0.5), z + 0.025)], 'Brass', 18, (0, 0, 0), 'z', em='d')
        p.cano([(-0.12, 0, -0.18), (-0.2, 0.03, -0.42), (0.2, 0.03, -0.42), (0.12, 0, -0.18)], 0.014, 'SteelGrayLight', 8, 0.05)
    with p.frame(0, 0, -3.55, 180):
        chapaR(p, 0, 1.52, -0.004, 1.5, 0.02, 1.2, 0.04, 'SteelGrayLight', 0.005, 2, eixo='z', liso=False)
        for x in (-0.45, 0.45):
            p.torno([(0.1, 0.0), (0.1, 0.06), (0.075, 0.065), (0.075, 0.12), (0.09, 0.125), (0.09, 0.15), (0.06, 0.15)], 'Brass', 16, (x, 1.2, 0.012), 'z')
            argolaCano(p, (x, 1.5, 0.08), 0.085, 0.012, 'HullRed', 'z', 14, 6)
            p.cano([(x, 1.5, 0.01), (x, 1.5, 0.085)], 0.018, 'SteelGrayLight', 8)
            p.barra((x - 0.085, 1.5, 0.08), (x + 0.085, 1.5, 0.08), 0.014, 0.014, 'HullRed')
        for q in range(3): manometro(p, -0.3 + q * 0.3, 1.88, 0.018, 0.085, -60 + q * 50)
        for s in (-1, 1):
            p.bloco(s * 0.98 - 0.09, 0.9, 0.0, s * 0.98 + 0.09, 1.18, 0.025, 'HullRed', 0.01)
            p.bloco(s * 0.98 - 0.09, 1.2, 0.0, s * 0.98 + 0.09, 1.32, 0.025, 'JumpOrange', 0.01)
            p.cano([(s * 0.86, 1.05, 0.0), (s * 0.86, 1.05, 0.07), (s * 0.86, 2.2, 0.07), (s * 0.86, 2.2, 0.0)], 0.016, 'SteelGrayLight', 8, 0.04)
        p.bloco(-1.15, 0.5, -0.05, 1.15, 0.62, 0.12, 'SteelGrayDark', 0.015)
        for q in range(8): p.prisma([(-1.1 + q * 0.28, 0.51), (-0.98 + q * 0.28, 0.51), (-0.88 + q * 0.28, 0.61), (-1.0 + q * 0.28, 0.61)], 'z', 0.119, 0.1245, 'Hazard', em='d')
    for z in (-2.5, -1.2, 2.6): p.torno([(0.07, -0.85), (0.07, 0.85)], 'MetalDark', 10, (0, r, z), 'x')


@refaz('aero_tanqueiro', 2.80, 6.84, 2.72, 'caminhão-tanque de abastecer avião com passarela, carretel e escada; frente em +z', fora=True, solido=[(-1.2, 0, -3.2, 1.2, 2.6, 3.2)], centra='')
def tanqueiro(p, rng, i):
    r = 0.5
    for x in (-0.42, 0.42): p.bloco(x - 0.055, 0.6, -3.1, x + 0.055, 0.78, 2.9, 'MetalDark')
    cabineCaminhao(p, 1.55, 3.1, teal, 1.12, 2.3, roda=(2.32, r, r))
    n = 28
    elipse = lambda z, e: [(math.cos(math.tau * (q + 0.5) / n) * 1.14 * e, 1.6 + math.sin(math.tau * (q + 0.5) / n) * 0.82 * e, z) for q in range(n)]
    p.aneis([elipse(z, e) for z, e in ((-3.2, 0.25), (-3.18, 0.6), (-3.1, 0.88), (-2.98, 1), (1.24, 1), (1.36, 0.88), (1.42, 0.6), (1.44, 0.25))], 'EyeWhite', liso=True)
    for z in (-2.9, -1.52, -0.14, 1.16): p.aneis([elipse(z - 0.03, 1.0), elipse(z - 0.02, 1.012), elipse(z + 0.02, 1.012), elipse(z + 0.03, 1.0)], 'WinterShade', (False, False), em='d')
    for z in (-2.2, 0.5): p.aneis([elipse(z - 0.08, 1.0), elipse(z - 0.07, 1.01), elipse(z + 0.07, 1.01), elipse(z + 0.08, 1.0)], laranja, (False, False))
    for z in (-2.5, -0.9, 0.8): p.prisma([(-0.8, 0.77), (0.8, 0.77), (0.86, 1.2), (0.7, 1.05), (0.4, 0.88), (0, 0.82), (-0.4, 0.88), (-0.7, 1.05), (-0.86, 1.2)], 'z', z - 0.05, z + 0.05, 'SteelGrayDark')
    for s in (-1, 1):
        for z in (-2.35, -1.25): pneu(p, s * 0.9, r, z, r, 0.36, 'WinterShade')
        pneu(p, s * 0.93, r, 2.32, r, 0.32, 'WinterShade')
        arcos = [(z + math.cos(math.radians(a)) * (r + 0.09), r + math.sin(math.radians(a)) * (r + 0.09)) for z, a0, a1 in ((-1.25, 0, 100), (-2.35, 80, 180)) for a in range(a0, a1 + 1, 20)]
        p.folha([[(x, y, z) for x in (s * 0.68, s * 0.9, s * 1.12)] for z, y in arcos][::s], 'SteelGrayDark', 0.02)
        for z in (-1.8,): p.bloco(ordena(s * 0.45, s * 0.75)[0], 0.98, z - 0.03, ordena(s * 0.45, s * 0.75)[1], 1.03, z + 0.03, 'SteelGrayDark')
        with p.frame(0, 0, 0, 90 * s):
            chapaR(p, 0.82 * s, 1.62, 1.115, 1.32, 0.04, 0.36, 0.04, 'EyeWhite', 0.008, 2, eixo='z', liso=False)
            p.texto('INFLAMÁVEL', (0.82 * s, 1.62, 1.1575), 0.17, 'Red', largura=1.08)
        chapaR(p, s * 0.95, 0.56, -0.02, 0.42, 0.42, 1.1, 0.03, 'SteelGrayLight', 0.01, 2)
        for z in (-0.3, 0.26):
            with p.frame(s * 1.16, 0.77, z, 90 * s):
                chapaR(p, 0, 0, -0.004, 0.48, 0.012, 0.34, 0.02, 'SteelGrayLight', 0.004, 2, eixo='z', liso=False)
                p.torno([(0.025, 0.005), (0.025, 0.016)], 'SteelGrayDark', 10, (0.16, 0, 0), 'z', em='d')
        p.bloco(ordena(s * 0.4, s * 0.8)[0], 0.64, -0.5, ordena(s * 0.4, s * 0.8)[1], 0.7, 0.46, 'SteelGrayDark')
        for z in (-2.95, -0.7, 0.6): p.bloco(ordena(s * 1.1, s * 1.15)[0], 1.36, z - 0.05, ordena(s * 1.1, s * 1.15)[1], 1.42, z + 0.05, 'JumpOrange', em='d')
        for z in (-2.9, -0.95, 1.0): p.cano([(s * 0.34, 2.38, z), (s * 0.34, 2.7, z)], 0.014, 'SteelGrayLight', 8) if s > 0 else None
        p.bloco(s * 0.32 - 0.02, 2.36, -2.95, s * 0.32 + 0.02, 2.45, 1.05, 'SteelGrayDark')
    p.cano([(0.34, 2.7, -2.9), (0.34, 2.7, 1.0)], 0.016, 'SteelGrayLight', 8)
    for q in range(14): p.bloco(-0.32, 2.435, -2.9 + q * 0.285, 0.32, 2.452, -2.66 + q * 0.285, 'SteelGrayDark', em='d')
    for z in (-2.2, -0.95, 0.35):
        p.torno([(0.22, 2.44), (0.22, 2.5), (0.25, 2.505), (0.25, 2.53), (0.2, 2.56), (0.05, 2.575)], 'SteelGrayLight', 18, (0, 0, z))
        p.cano([(-0.08, 2.56, z), (-0.08, 2.6, z), (0.08, 2.6, z), (0.08, 2.56, z)], 0.01, 'SteelGrayDark', 6, 0.02, em='d')
    for s in (-1, 1): p.cano([(-0.55 + s * 0.17, 0.72, -3.24), (-0.55 + s * 0.17, 2.3, -3.24), (-0.55 + s * 0.17, 2.62, -3.1), (-0.55 + s * 0.17, 2.34, -2.9)], 0.017, 'SteelGrayDark', 8, 0.1)
    for q in range(6): p.cano([(-0.72, 0.86 + q * 0.28, -3.24), (-0.38, 0.86 + q * 0.28, -3.24)], 0.012, 'SteelGrayLight', 6, em='d')
    p.bloco(-0.74, 0.7, -3.27, -0.36, 0.785, -3.05, 'SteelGrayDark')
    p.torno([(0.24, -0.16), (0.24, -0.14), (0.1, -0.14), (0.1, 0.14), (0.24, 0.14), (0.24, 0.16)], 'SteelGrayDark', 20, (0.45, 1.02, -3.18), 'x')
    for q in range(4): argolaCano(p, (0.45 - 0.099 + q * 0.066, 1.02, -3.18), 0.15, 0.033, 'Rubber', 'x', 18, 8)
    p.bloco(0.24, 0.74, -3.26, 0.66, 0.79, -3.06, 'SteelGrayDark')
    for s in (-1, 1): p.bloco(0.45 + s * 0.175 - 0.012, 0.76, -3.22, 0.45 + s * 0.175 + 0.012, 1.04, -3.14, 'SteelGrayDark')
    p.bloco(-1.1, 0.5, -3.32, 1.1, 0.64, -3.12, 'SteelGrayLight', 0.015)
    for s in (-1, 1):
        p.bloco(s * 0.48 - 0.04, 0.55, -3.16, s * 0.48 + 0.04, 0.68, -3.0, 'SteelGrayDark')
        p.bloco(s * 0.94 - 0.1, 0.66 - 0.03, -3.3, s * 0.94 + 0.1, 0.76, -3.24, 'Red', 0.008)
    for z in (-2.35, -1.25, 2.32): p.torno([(0.06, -0.8), (0.06, 0.8)], 'MetalDark', 10, (0, r, z), 'x')
    chapaR(p, 0, 0.57, -3.322, 0.46, 0.006, 0.11, 0.01, 'WinterShade', 0.001, 1, 'd', 'z', False)


@refaz('aero_biruta', 0.99, 6.32, 5.48, 'biruta listrada em mastro com luz e aro; vento para +z', fora=True, centra='', solido=[(-0.12, 0, -0.12, 0.12, 5.2, 0.12)], pegada=(-0.5, 0, -0.5, 0.5, 5.3, 0.5))
def biruta(p, rng, i):
    p.torno([(0.5, 0), (0.5, 0.06), (0.44, 0.1), (0.4, 0.2), (0.38, 0.22)], 'Concrete', 22)
    p.torno([(0.17, 0.215), (0.17, 0.24), (0.085, 0.25), (0.08, 0.4), (0.075, 1.4), (0.055, 5.2), (0.07, 5.21), (0.07, 5.26), (0.03, 5.29)], lambda a, q: 'EyeWhite', 14)
    for y0, y1 in ((1.4, 2.2), (3.0, 3.8)): p.torno([(0.0795 - 0.0052 * (y0 - 1.4), y0), (0.0795 - 0.0052 * (y1 - 1.4), y1)], 'Red', 14)
    for g in range(4):
        with p.frame(0, 0, 0, g * 90 + 45): p.prisma([(0.06, 0.235), (0.155, 0.235), (0.06, 0.42)], 'x', -0.008, 0.008, 'EyeWhite')
        paraf(p, math.cos(math.radians(g * 90)) * 0.135, 0.24, math.sin(math.radians(g * 90)) * 0.135, 0.02, 'SteelGrayDark', 'y')
    for y in (4.72, 5.12): p.torno([(0.075, y - 0.03), (0.075, y + 0.03)], 'SteelGrayDark', 14)
    argolaCano(p, (0, 4.94, 0.34), 0.42, 0.016, 'SteelGrayDark', 'z', 22, 6)
    argolaCano(p, (0, 4.94, 0.7), 0.385, 0.01, 'SteelGrayDark', 'z', 20, 5)
    for a in (45, 135, 225, 315): p.cano([(0, 5.12 if a < 180 else 4.72, 0.06), (math.cos(math.radians(a)) * 0.42, 4.94 + math.sin(math.radians(a)) * 0.42, 0.34), (math.cos(math.radians(a)) * 0.385, 4.94 + math.sin(math.radians(a)) * 0.385, 0.7)], 0.011, 'SteelGrayDark', 6)
    n = 20
    def anel(t, e=0.0):
        r = 0.42 - 0.037 * t
        cai = 0.018 * t * t
        return [(math.cos(math.tau * s / n) * (r - e) * (1 + 0.035 * math.sin(s * 2.1 + t * 2.3) * min(1, t)), 4.94 - cai + math.sin(math.tau * s / n) * (r - e) * (1 - 0.02 * t) + 0.02 * math.sin(t * 3.1) * min(1, t), 0.34 + t * 0.47) for s in range(n)]
    for q in range(6):
        cor = 'ClothOrange' if q % 2 == 0 else 'ClothWhite'
        p.aneis([anel(q), anel(q + 0.5), anel(q + 1), anel(q + 1, 0.012), anel(q + 0.5, 0.012), anel(q, 0.012), anel(q)], cor, (False, False), True)
    p.torno([(0.035, 5.28), (0.05, 5.3), (0.05, 5.34)], 'SteelGrayDark', 12)
    p.torno([(0.045, 5.335), (0.05, 5.4), (0.035, 5.46), (0.008, 5.48)], 'LightBladeRed', 12, em='g')


@refaz('aero_placa_taxi', 1.72, 0.33, 0.96, 'placa de pista acesa em pés quebráveis', fora=True, solido=None, variantes=4)
def placaTaxi(p, rng, i):
    amarela = i < 2
    for x in (-0.55, 0.55):
        p.bloco(x - 0.1, 0, -0.16, x + 0.1, 0.035, 0.16, 'Concrete', 0.01)
        p.torno([(0.06, 0.03), (0.06, 0.045), (0.034, 0.05), (0.034, 0.13), (0.022, 0.145), (0.034, 0.16), (0.034, 0.32)], 'SteelGrayDark', 12, (x, 0, 0))
        for z in (-0.12, 0.12): paraf(p, x, 0.035, z, 0.015, 'SteelGrayLight', 'y')
    chapaR(p, 0, 0.635, -0.12, 1.72, 0.24, 0.65, 0.05, 'SteelGrayDark', 0.02, 3, eixo='z')
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            chapaR(p, 0, 0.635, 0.117, 1.6, 0.008, 0.53, 0.03, 'Hazard' if amarela else 'DeepBlack', 0.002, 2, eixo='z', liso=False)
            if not amarela: p.cano([(a, 0.635 + c, 0.126) for a, c in redondo(1.5, 0.43, 0.03, 2)], 0.007, 'Hazard', 4, fechado=True, em='d')
            cor, em = ('Rubber', 'k') if amarela else ('Hazard', 'g')
            t = ('A', 'B', '09-27', 'PÁTIO')[i]
            if amarela:
                p.texto(t, (0.36, 0.635, 0.127), 0.34, cor, largura=0.4)
                p.prisma([(-0.02, 0.6), (-0.3, 0.6), (-0.3, 0.52), (-0.56, 0.635), (-0.3, 0.75), (-0.3, 0.67), (-0.02, 0.67)] if s > 0 else [(-0.56, 0.6), (-0.28, 0.6), (-0.28, 0.52), (-0.02, 0.635), (-0.28, 0.75), (-0.28, 0.67), (-0.56, 0.67)], 'z', 0.123, 0.13, cor)
            else: p.texto(t, (0, 0.635, 0.127), 0.28, cor, em=em, largura=1.25)
    p.cano([(0.55, 0.05, -0.09), (0.62, 0.04, -0.13), (0.8, 0.012, -0.15)], 0.012, 'Rubber', 6, em='d')


@refaz('aero_localizador', 9.36, 1.20, 2.39, 'fileira de antenas de pouso no fim da pista', fora=True, centra='', solido=[(-4.4, 0, -0.1, 4.4, 1.6, 0.1)])
def localizador(p, rng, i):
    for q in range(7):
        x = -4.2 + q * 1.4
        cor = 'JumpOrange' if q % 2 else 'EyeWhite'
        p.bloco(x - 0.2, 0, -0.2, x + 0.2, 0.14, 0.2, 'Concrete', 0.015)
        p.torno([(0.1, 0.13), (0.1, 0.15), (0.05, 0.16), (0.045, 0.2), (0.042, 2.26), (0.02, 2.28)], cor, 12, (x, 0, 0))
        for y in (0.8, 1.5): p.torno([(0.048, y), (0.048, y + 0.18)], 'EyeWhite' if q % 2 else 'JumpOrange', 12, (x, 0, 0))
        for g in range(4): paraf(p, x + math.cos(math.radians(45 + g * 90)) * 0.08, 0.15, math.sin(math.radians(45 + g * 90)) * 0.08, 0.013, 'SteelGrayDark', 'y')
        p.bloco(x - 0.055, 2.16, -0.055, x + 0.055, 2.3, 0.055, 'SteelGrayDark', 0.008)
        p.bloco(x - 0.022, 2.22, -0.6, x + 0.022, 2.264, 0.6, 'SteelGrayLight')
        for t in range(6):
            w = 0.48 - t * 0.045
            z = -0.55 + t * 0.215
            p.cano([(x - w, 2.28, z), (x + w, 2.28, z)], 0.011, 'SteelGrayLight', 6)
            p.bloco(x - 0.03, 2.25, z - 0.015, x + 0.03, 2.3, z + 0.015, 'SteelGrayDark', em='d')
        p.bloco(x - 0.09, 1.0, 0.035, x + 0.09, 1.24, 0.13, 'EyeWhite', 0.012)
        p.cano([(x + 0.02, 1.02, 0.09), (x + 0.05, 0.6, 0.06), (x + 0.05, 0.14, 0.055)], 0.01, 'Rubber', 5, em='d')
        p.torno([(0.032, 2.3), (0.035, 2.35), (0.02, 2.39)], 'LightBladeRed' if q in (0, 3, 6) else 'Rubber', 10, (x, 0, 0), em='g' if q in (0, 3, 6) else 'k')
    for y in (1.32, 1.44): p.bloco(-4.3, y, -0.02, 4.3, y + 0.04, 0.02, 'SteelGrayDark')
    for q in range(6): p.barra((-4.2 + q * 1.4, 0.35, 0), (-2.8 + q * 1.4, 1.32, 0), 0.025, 0.025, 'SteelGrayDark')


@refaz('aero_cerca', 3.12, 0.10, 2.50, 'cerca de aeroporto, módulo de 3 m em x; repetir a cada 3,06', fora=True, centra='', solido=[(-1.53, 0, -0.05, 1.53, 2.3, 0.05)], pegada=(-1.5, 0, -0.05, 1.5, 2.4, 0.05), variantes=4)
def cerca(p, rng, i):
    claro_ = 'SteelGrayLight'
    p.bloco(-1.55, 0, -0.05, -1.45, 0.1, 0.05, 'Concrete', 0.01)
    p.bloco(-1.535, 0.09, -0.035, -1.465, 2.22, 0.035, claro_, 0.008)
    p.bloco(-1.542, 2.21, -0.042, -1.458, 2.24, 0.042, 'SteelGrayDark', 0.006)
    p.bloco(-1.512, 2.23, -0.012, -1.488, 2.5, 0.012, claro_)
    for y in (0.14, 1.14, 2.14): p.cano([(-1.47, y, 0), (1.53, y, 0)], 0.02, claro_, 6)
    telaFina(p, -1.465, 1.53, 0.14, 2.14, 0.0, 0.14, 0.0065)
    p.cano([(-1.44, 0.12, 0), (-1.44, 2.16, 0)], 0.008, 'SteelGrayDark', 5, em='d')
    for y in (0.4, 0.8, 1.45, 1.85): p.bloco(-1.54, y, -0.04, -1.43, y + 0.025, 0.04, 'SteelGrayDark', em='d')
    for y in (2.31, 2.395, 2.48): farpado(p, -1.5, 1.56, y, 0.0, 11)
    if i == 3:
        for s in (-1, 1):
            with p.frame(0.0, 0, 0, 0 if s > 0 else 180):
                chapaR(p, 0, 1.46, 0.014, 0.8, 0.014, 0.44, 0.03, 'Hazard', 0.003, 2, eixo='z', liso=False)
                p.texto('ÁREA DE PISTA', (0, 1.55, 0.031), 0.085, 'Rubber', em='d', largura=0.62)
                p.texto('ACESSO PROIBIDO', (0, 1.38, 0.031), 0.065, 'Rubber', em='d', largura=0.62)
                parafs(p, quatro(0, 1.46, 0.028, 0.37, 0.19), 0.011, 'SteelGrayDark')


@refaz('aero_calcos', 0.86, 0.44, 0.22, 'calços de roda com faixas, alça e corda', fora=True, solido=None)
def calcos(p, rng, i):
    for x in (-0.3, 0.3):
        perfil = [(-0.22, 0), (0.22, 0), (0.22, 0.03), (0.04, 0.178), (-0.04, 0.178), (-0.22, 0.03)]
        p.prisma(perfil, 'x', x - 0.12, x + 0.12, 'Hazard', encolhe=0.01)
        for s in (-1, 1):
            for q in range(3): p.barra((x - 0.121, 0.045 + q * 0.045, s * (0.202 - q * 0.0545) + s * 0.004), (x + 0.121, 0.045 + q * 0.045, s * (0.202 - q * 0.0545) + s * 0.004), 0.012, 0.012, 'Rubber', em='d')
            p.torno([(0.02, s * 0.118), (0.02, s * 0.126)], 'SteelGrayDark', 10, (x, 0.09, 0), 'x', em='d')
        p.cano([(x - 0.05, 0.172, 0), (x - 0.04, 0.205, 0), (x + 0.04, 0.205, 0), (x + 0.05, 0.172, 0)], 0.009, 'SteelGrayDark', 6, 0.012)
    p.cano([(-0.182, 0.09, 0.0), (-0.12, 0.05, 0.08), (-0.05, 0.014, 0.17), (0.02, 0.014, 0.1), (0.07, 0.014, 0.18), (0.14, 0.05, 0.09), (0.182, 0.09, 0.0)], 0.012, 'Rope', 6, 0.03)
    for s in (-1, 1): p.bola((s * 0.178, 0.09, 0.0), 0.022, 'Rope', 0)


@cid('aero_farda_bombeiro', 2.41, 0.52, 2.00, 'cabideiro com casacos e capacetes de bombeiro', frente=0.6)
def fardaBombeiro(p, rng, i):
    p.bloco(-1.2, 0, -0.26, 1.2, 0.08, 0.26, 'SteelGrayDark')
    for x in (-1.18, -0.4, 0.4, 1.18): p.bloco(x - 0.025, 0.08, -0.26, x + 0.025, 2.0, 0.24, 'ClothRed')
    p.bloco(-1.2, 1.7, -0.26, 1.2, 1.75, 0.24, 'ClothRed')
    for q in range(3):
        x = -0.79 + q * 0.79
        p.torno([(0.17, 1.76), (0.2, 1.78), (0.14, 1.8), (0.13, 1.88), (0.07, 1.96)], ('Hazard', 'ClothRed', 'Hazard')[q], 12, (x, 0, 0))
        p.aneis([[(x + sx * w, y, sz * d) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w, d in ((0.62, 0.25, 0.1), (1.2, 0.22, 0.09), (1.5, 0.2, 0.07), (1.6, 0.08, 0.04))], 'ClothKhaki')
        for y in (0.74, 1.12): p.bloco(x - 0.255, y, -0.108, x + 0.255, y + 0.06, 0.108, 'Hazard')
        p.cano([(x, 1.58, 0), (x, 1.66, 0), (x, 1.72, 0)], 0.012, 'SteelGrayLight', 6)
        for s in (-1, 1): p.bloco(x + s * 0.1 - 0.06, 0.08, -0.1, x + s * 0.1 + 0.06, 0.4, 0.14, 'ClothBlack', 0.02)


@refaz('aero_mangueira', 0.67, 0.75, 0.12, 'mangueira de incêndio enrolada com esguicho', variantes=2, solido=None)
def mangueiraRolo(p, rng, i):
    cor = ('Red', 'Canvas')[i]
    pts, voltas_ = [], 4.6
    n = int(voltas_ * 18)
    for q in range(n + 1):
        t = q / n
        a = math.tau * voltas_ * t
        r = 0.085 + 0.245 * t
        pts.append((math.cos(a) * r, 0.052, math.sin(a) * r))
    fim = Vector(pts[-1])
    a = math.tau * voltas_
    tan = Vector((-math.sin(a), 0, math.cos(a)))
    linhas = []
    for q, v in enumerate(pts):
        d = (Vector(pts[min(q + 1, n)]) - Vector(pts[max(q - 1, 0)])).normalized()
        lado = Vector((d.z, 0, -d.x))
        linhas.append([Vector(v) + lado * u + Vector((0, w, 0)) for u, w in ((0.02, -0.05), (0.024, -0.03), (0.024, 0.03), (0.02, 0.05), (-0.02, 0.05), (-0.024, 0.03), (-0.024, -0.03), (-0.02, -0.05))])
    p.aneis(linhas, cor, liso=True)
    b1 = fim + tan * 0.04
    p.cano([fim - tan * 0.01, b1, b1 + tan * 0.03], [0.036, 0.04, 0.04], 'Brass', 14)
    b2 = b1 + tan * 0.03
    p.cano([b2, b2 + tan * 0.05, b2 + tan * 0.16, b2 + tan * 0.18], [0.03, 0.032, 0.02, 0.026], 'SteelGrayLight', 14)
    p.cano([b1 + Vector((0, 0.03, 0)), b1 + Vector((0, 0.06, 0))], 0.01, 'Brass', 8, em='d')
    for g in (30, 150, 270):
        with p.frame(0, 0, 0, g): p.bloco(-0.018, 0.0, 0.1, 0.018, 0.106, 0.105, 'Rubber', em='d')
    p.torno([(0.05, 0.02), (0.05, 0.085), (0.036, 0.09), (0.036, 0.1)], 'Brass', 14, (0.06, 0, 0.0))


@refaz('aero_globo', 0.87, 0.77, 1.40, 'globo terrestre de saguão em arco de latão e base torneada', frente=0.0)
def globo(p, rng, i):
    with p.frame(0, 0, 0, 0, 0, 0, 0.92):
        p.torno([(0.32, 0), (0.33, 0.015), (0.33, 0.045), (0.28, 0.06), (0.24, 0.1), (0.1, 0.14), (0.065, 0.19), (0.05, 0.27), (0.075, 0.31), (0.075, 0.34), (0.05, 0.37), (0.055, 0.47), (0.1, 0.52), (0.1, 0.55), (0.05, 0.575)], 'WoodDark', 24)
        argolaCano(p, (0, 1.05, 0), 0.455, 0.014, 'Brass', 'z', 36, 8)
        p.bloco(-0.03, 0.56, -0.02, 0.03, 0.61, 0.02, 'Brass')
        with p.frame(0, 1.05, 0, 0, 0, 23):
            p.torno([(0.02, -0.46), (0.02, 0.46)], 'Brass', 10)
            for s in (-1, 1): p.torno([(0.032, s * 0.43), (0.032, s * 0.47), (0.014, s * 0.485)], 'Brass', 12)
            n, m, R = 48, 28, 0.41
            ilhas_ = [(rng.uniform(0, math.tau), rng.uniform(-0.9, 1.0), rng.uniform(0.25, 0.6)) for _ in range(9)]
            def terra(a, e):
                v = max(r - math.hypot((((a - a0 + math.pi) % math.tau) - math.pi) * math.cos(e), e - e0) * (1 + 0.25 * math.sin(a * 5 + e * 7)) for a0, e0, r in ilhas_)
                if abs(e) > 1.32: return 'EyeWhite'
                return ('GrassDark' if v > 0.13 else 'GrassMid') if v > 0 else 'BossReserved03'
            linhas = [[(math.cos(math.tau * q / n) * R * math.cos(e), R * math.sin(e), math.sin(math.tau * q / n) * R * math.cos(e)) for q in range(n)] for e in [-math.pi / 2 + 0.02 + (math.pi - 0.04) * k / m for k in range(m + 1)]]
            p.aneis(linhas, lambda a, q: terra(math.tau * (q + 0.5) / n, -math.pi / 2 + math.pi * (a + 0.5) / m), liso=True)
            argolaCano(p, (0, 0, 0), R + 0.002, 0.003, 'Brass', 'y', 36, 4, 'd')


@refaz('aero_maquete', 2.22, 1.22, 1.46, 'maquete do aeroporto na redoma, com pista, hangares, torre e aviões', frente=0.6)
def maquete(p, rng, i):
    p.bloco(-1.0, 0, -0.5, 1.0, 0.09, 0.5, 'RoofShingleDark')
    p.bloco(-1.05, 0.08, -0.55, 1.05, 0.76, 0.55, 'WoodDark', 0.012)
    for g, w, d in ((0, 2.1, 0.55), (180, 2.1, 0.55), (90, 1.1, 1.05), (270, 1.1, 1.05)):
        with p.frame(0, 0, 0, g):
            m = 3 if w > 1.5 else 1
            for q in range(m):
                x, l = (q - (m - 1) / 2) * w / m, w / m - 0.1
                q4 = lambda e, z: [(x - l / 2 + e, 0.16 + e, z), (x + l / 2 - e, 0.16 + e, z), (x + l / 2 - e, 0.68 - e, z), (x - l / 2 + e, 0.68 - e, z)]
                p.aneis([q4(0, d - 0.004), q4(0, d + 0.01), q4(0.03, d + 0.014), q4(0.05, d + 0.004), q4(0.09, d + 0.004)], 'WoodLight')
    chapaR(p, 0, 0.755, 0, 2.22, 0.06, 1.22, 0.03, 'WoodLight', 0.012, 2)
    chapaR(p, 0.0, 0.42, 0.55, 0.4, 0.0125, 0.13, 0.015, 'Brass', 0.003, 2, eixo='z', liso=False)
    p.texto('AEROPORTO COQUEIRO', (0, 0.42, 0.5645), 0.04, 'RootDark', em='d', largura=0.31)
    p.bloco(-1.0, 0.81, -0.5, 1.0, 0.825, 0.5, 'GrassDark')
    p.bloco(-0.96, 0.824, 0.2, 0.96, 0.83, 0.36, 'MetalDark')
    for q in range(12): p.bloco(-0.88 + q * 0.155, 0.829, 0.276, -0.8 + q * 0.155, 0.8325, 0.284, 'EyeWhite', em='d')
    for s in (-1, 1):
        for q in range(5): p.bloco(s * 0.92 - 0.03, 0.829, 0.215 + q * 0.028, s * 0.92 + 0.03, 0.8325, 0.229 + q * 0.028, 'EyeWhite', em='d')
        p.bloco(s * 0.6 - 0.05, 0.824, 0.05, s * 0.6 + 0.05, 0.829, 0.21, 'MetalDark')
    p.bloco(-0.72, 0.82, -0.17, 0.72, 0.8325, 0.07, 'ConcreteDark')
    for q in range(3):
        n = 8
        meio = lambda r, z: [(-0.1 + q * 0.23 + math.cos(math.pi * s / n) * r, 0.825 + math.sin(math.pi * s / n) * r * 0.85, z) for s in range(n + 1)]
        p.aneis([meio(0.1, -0.44), meio(0.1, -0.2)], 'WinterShade', liso=True)
        p.bloco(-0.1 + q * 0.23 - 0.07, 0.825, -0.2025, -0.1 + q * 0.23 + 0.07, 0.885, -0.197, 'BossReserved02')
    p.bloco(-0.86, 0.82, -0.42, -0.34, 0.9, -0.2, 'EyeWhite', 0.006)
    p.bloco(-0.84, 0.852, -0.2015, -0.36, 0.882, -0.196, 'BossReserved03')
    p.bloco(-0.88, 0.9, -0.44, -0.32, 0.91, -0.18, laranja)
    p.torno([(0.035, 0.82), (0.026, 0.85), (0.024, 1.07), (0.05, 1.09), (0.055, 1.095)], 'EyeWhite', 14, (0.68, 0, -0.3))
    p.torno([(0.048, 1.093), (0.055, 1.13)], 'BossReserved03', 10, (0.68, 0, -0.3), liso=False)
    p.torno([(0.062, 1.128), (0.06, 1.142), (0.02, 1.155), (0.004, 1.2)], teal, 14, (0.68, 0, -0.3))
    for x, z, g, e in ((-0.35, -0.05, 20, 1.0), (0.2, -0.04, -15, 1.0), (-0.2, 0.28, 90, 1.2)):
        with p.frame(x, 0.848, z, g, 0, 0, e):
            p.torno([(0.002, -0.09), (0.009, -0.07), (0.013, -0.03), (0.013, 0.04), (0.008, 0.07), (0.002, 0.08)], 'EyeWhite', 10, (0, 0, 0), 'z')
            for s in (-1, 1):
                p.prisma([(s * 0.008, 0.03), (s * 0.09, -0.01), (s * 0.09, -0.025), (s * 0.008, -0.012)], 'y', -0.003, 0.001, 'WinterShade')
                p.prisma([(s * 0.004, -0.065), (s * 0.035, -0.08), (s * 0.035, -0.088), (s * 0.004, -0.085)], 'y', 0.002, 0.005, 'WinterShade')
                p.torno([(0.005, 0.0), (0.006, 0.02)], 'SteelGrayDark', 8, (s * 0.04, -0.006, 0), 'z', em='d')
            p.prisma([(-0.088, 0.004), (-0.055, 0.008), (-0.08, 0.042), (-0.092, 0.042)], 'x', -0.002, 0.002, laranja)
            p.bloco(-0.004, -0.022, -0.01, 0.004, -0.008, 0.01, 'Rubber', em='d')
    for x, z in ((-0.92, 0.1), (0.86, 0.08), (0.9, -0.1), (-0.93, -0.1), (0.8, 0.44), (-0.7, 0.44), (0.1, 0.45), (0.92, -0.4)):
        p.torno([(0.005, 0.82), (0.005, 0.85)], 'BarkDark', 6, (x, 0, z), em='d')
        p.bola((x, 0.868, z), 0.026, 'JungleGrass', 1, em='d')
    for x0, z0, x1, z1 in ((-1.075, -0.575, 1.075, -0.567), (-1.075, 0.567, 1.075, 0.575), (-1.075, -0.567, -1.067, 0.567), (1.067, -0.567, 1.075, 0.567)): p.bloco(x0, 0.81, z0, x1, 1.44, z1, 'Glass', em='v')
    p.bloco(-1.075, 1.438, -0.575, 1.075, 1.446, 0.575, 'Glass', em='v')
    for x in (-1.073, 1.073):
        for z in (-0.573, 0.573): p.bloco(x - 0.009, 0.81, z - 0.009, x + 0.009, 1.45, z + 0.009, 'Brass')
        p.bloco(x - 0.009, 1.442, -0.573, x + 0.009, 1.458, 0.573, 'Brass')
    for z in (-0.573, 0.573): p.bloco(-1.073, 1.442, z - 0.009, 1.073, 1.458, z + 0.009, 'Brass')


@refaz('aero_cinzeiro', 0.33, 0.34, 0.72, 'cinzeiro de pé de saguão, com areia e pontas', solido=None)
def cinzeiro(p, rng, i):
    p.torno([(0.15, 0), (0.155, 0.012), (0.15, 0.028), (0.1, 0.045), (0.05, 0.06), (0.03, 0.09), (0.026, 0.3), (0.04, 0.32), (0.04, 0.34), (0.026, 0.36), (0.024, 0.52), (0.045, 0.56), (0.12, 0.6), (0.155, 0.64), (0.165, 0.69), (0.16, 0.705), (0.145, 0.705), (0.14, 0.675)], 'Brass', 20)
    p.torno([(0.143, 0.665), (0.141, 0.678), (0.06, 0.684), (0.01, 0.68)], 'Sand', 18)
    for a, r, t in ((0.4, 0.07, 25), (2.1, 0.09, -30), (3.6, 0.04, 20), (5.0, 0.085, 35)):
        with p.frame(math.cos(a) * r, 0.676, math.sin(a) * r, math.degrees(a), t):
            p.torno([(0.006, 0), (0.006, 0.02)], 'EyeWhite', 6, em='d')
            p.torno([(0.0062, 0.02), (0.0062, 0.036)], 'BruteLight', 6, em='d')
    for g in (0, 120, 240):
        with p.frame(0, 0, 0, g): p.bloco(-0.014, 0.69, 0.138, 0.014, 0.713, 0.168, 'BrassDark', 0.006)


@refaz('aero_pendente', 1.44, 1.44, 4.25, 'pendente de discos dos anos 60 para sala alta', onde='teto', solido=None, centra='', luz=(0, -4.4, 0), brilho=('TorchGlow', 16.0, 3.0))
def pendente(p, rng, i):
    p.torno([(0.09, 0), (0.09, -0.02), (0.05, -0.05), (0.016, -0.07)], 'Brass', 16)
    p.cano([(0, -0.05, 0), (0, -3.6, 0)], 0.01, 'SteelGrayDark', 6)
    p.torno([(0.012, -3.42), (0.035, -3.46), (0.035, -3.56), (0.02, -3.58)], 'Brass', 12)
    p.torno([(0.022, -3.55), (0.022, -4.0)], 'Brass', 10)
    for y, r, cor in ((-3.62, 0.34, 'EyeWhite'), (-3.8, 0.72, laranja), (-4.0, 0.52, 'EyeWhite')): p.torno([(0.02, y + 0.1), (r * 0.4, y + 0.085), (r * 0.8, y + 0.04), (r, y - 0.02), (r * 1.0, y - 0.03), (r * 0.8, y + 0.022), (r * 0.4, y + 0.066), (0.02, y + 0.078)], cor, 28)
    for g in (0, 120, 240):
        a = math.radians(g)
        p.cano([(math.cos(a) * 0.3, -3.62, math.sin(a) * 0.3), (math.cos(a) * 0.42, -3.75, math.sin(a) * 0.42)], 0.006, 'Brass', 5, em='d')
        p.cano([(math.cos(a) * 0.45, -3.81, math.sin(a) * 0.45), (math.cos(a) * 0.36, -3.95, math.sin(a) * 0.36)], 0.006, 'Brass', 5, em='d')
    p.torno([(0.05, -3.92), (0.06, -3.98), (0.04, -3.99)], 'Brass', 14)
    p.torno([(0.05, -3.975), (0.12, -4.02), (0.155, -4.09), (0.14, -4.17), (0.08, -4.23), (0.01, -4.25)], 'TorchGlow', 18, em='g')


@refaz('aero_aviso', 1.82, 0.12, 0.45, 'placa pendurada de sinalização com seta', onde='teto', solido=None, centra='', variantes=8)
def aviso(p, rng, i):
    texto = ('EMBARQUE', 'DESEMBARQUE', 'ALFÂNDEGA', 'LANCHONETE', 'TERRAÇO', 'PORTÃO 1', 'PORTÃO 2', 'SANITÁRIOS')[i]
    cor = 'BossReserved02' if i not in (3, 4) else teal
    for x in (-0.7, 0.7):
        p.torno([(0.04, 0), (0.04, -0.01), (0.012, -0.02), (0.01, -0.09)], 'SteelGrayLight', 12, (x, 0, 0))
        p.bloco(x - 0.03, -0.1, -0.03, x + 0.03, -0.078, 0.03, 'SteelGrayDark')
    chapaR(p, 0, -0.27, -0.045, 1.82, 0.09, 0.36, 0.05, 'SteelGrayLight', 0.01, 3, eixo='z')
    for s in (-1, 1):
        with p.frame(0, 0, 0, 0 if s > 0 else 180):
            chapaR(p, 0, -0.27, 0.041, 1.77, 0.009, 0.31, 0.04, cor, 0.002, 3, eixo='z', liso=False)
            chapaR(p, 0.71, -0.27, 0.047, 0.23, 0.007, 0.23, 0.03, 'Hazard', 0.001, 2, eixo='z', liso=False)
            y = -0.27
            p.prisma([(0.69, y - 0.08), (0.73, y - 0.08), (0.73, y + 0.0), (0.79, y + 0.0), (0.71, y + 0.085), (0.63, y + 0.0), (0.69, y + 0.0)], 'z', 0.052, 0.0585, 'Rubber')
            p.texto(texto, (-0.13, y, 0.0525), 0.15, 'EyeWhite', em='g', largura=1.3)


grupos = {
    'aero_saguao': ['aero_checkin', 'aero_esteira', 'aero_esteira_curva', 'aero_carrossel', 'aero_longarina', 'aero_portico', 'aero_raiox', 'aero_carrinho', 'aero_malas', 'aero_globo', 'aero_maquete', 'aero_cinzeiro', 'aero_telescopio'],
    'aero_alto': ['aero_painel_voos', 'aero_pendente', 'aero_aviso'],
    'aero_bordo': ['aero_poltronas', 'aero_galley', 'aero_carrinho_servico', 'aero_painel_cabine', 'aero_poltrona_piloto', 'aero_console', 'aero_farda_bombeiro', 'aero_mangueira', 'aero_helices', 'aero_motor'],
    'aero_patio': ['aero_bombeiro', 'aero_tanqueiro', 'aero_tanque', 'aero_bomba', 'aero_biruta', 'aero_trator_malas', 'aero_carreta_malas', 'aero_placa_taxi', 'aero_localizador', 'aero_calcos', 'aero_cerca']}

if __name__ == '__main__': trabalha(__file__, grupos)
