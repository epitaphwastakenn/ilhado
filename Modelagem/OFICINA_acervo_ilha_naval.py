from OFICINA_acervo_cidade_kit import *

aco, acoEscuro, acoClaro = 'LeadGray', 'SteelGrayDark', 'SteelGrayLight'
naval, navalClaro = 'MetalPlateDark', 'MetalPlate'


def mostrador(p, x, y, z, r=0.09, cor='EyeWhite', ang=40):
    p.torno([(r * 1.2, 0), (r * 1.2, 0.03), (r, 0.036)], acoEscuro, 14, (x, y, z), 'z')
    p.disco((x, y, z + 0.041), r * 0.95, cor, 14)
    a = math.radians(ang)
    p.barra((x, y, z + 0.046), (x + math.sin(a) * r * 0.75, y + math.cos(a) * r * 0.75, z + 0.046), 0.012, 0.004, 'HullRed')


def registro(p, x, y, z, r=0.12, cor='HullRed'):
    p.cano([(x, y, z - 0.08), (x, y, z + 0.04)], 0.018, acoClaro, 6)
    p.torno([(r * 0.84, 0.03), (r, 0.04), (r, 0.055), (r * 0.84, 0.065)], cor, 12, (x, y, z), 'z', (False, False))
    for a in range(3):
        t = math.tau * a / 3
        p.barra((x, y, z + 0.047), (x + math.cos(t) * r * 0.9, y + math.sin(t) * r * 0.9, z + 0.047), 0.02, 0.012, cor)


def torpedo(p, x, y, z0, z1, r=0.26, cor='PaintGreen', ogiva='HullRed', helice=False):
    L = z1 - z0
    p.torno([(r * 0.24, z0 + 0.12), (r * 0.55, z0 + 0.4), (r * 0.95, z0 + 0.95), (r, z0 + 1.2), (r, z1 - 0.95)], cor, 16, (x, y, 0), 'z')
    p.torno([(r * 1.02, z1 - 0.97), (r * 1.02, z1 - 0.9)], acoClaro, 16, (x, y, 0), 'z')
    p.torno([(r, z1 - 0.9), (r, z1 - 0.36), (r * 0.82, z1 - 0.12), (r * 0.4, z1)], ogiva, 16, (x, y, 0), 'z')
    p.torno([(r * 1.02, z0 + L * 0.42), (r * 1.02, z0 + L * 0.42 + 0.1)], 'Hazard', 16, (x, y, 0), 'z')
    for a in range(4):
        with p.frame(x, y, 0, 0, 0, a * 90 + 45): p.bloco(-0.012, r * 0.3, z0 + 0.2, 0.012, r * 1.05, z0 + 0.62, acoEscuro)
    if helice:
        for a in range(4):
            with p.frame(x, y, z0 + 0.1, 0, 0, a * 90): p.bloco(-0.05, 0.03, -0.015, 0.05, r * 0.85, 0.015, 'Brass')


@cid('nav_torpedos', 1.50, 5.08, 1.62, 'estante com quatro torpedos deitados; compridos em z', fora=False)
def navTorpedos(p, rng, i):
    for z in (-1.7, 0.0, 1.7):
        for x in (-0.7, 0.7): p.bloco(x - 0.05, 0, z - 0.06, x + 0.05, 1.6, z + 0.06, 'Hazard', 0.01)
        for y in (0.12, 0.86):
            p.bloco(-0.7, y, z - 0.05, 0.7, y + 0.08, z + 0.05, acoEscuro)
            for x in (-0.35, 0.35): p.bloco(x - 0.2, y + 0.08, z - 0.05, x + 0.2, y + 0.13, z + 0.05, 'Rubber')
        p.bloco(-0.72, 1.54, z - 0.05, 0.72, 1.62, z + 0.05, 'Hazard')
    for x, y, cor in ((-0.35, 0.51, 'PaintGreen'), (0.35, 0.51, 'PaintGreen'), (-0.35, 1.25, 'PaintGreen'), (0.35, 1.25, 'PlasterOchre')): torpedo(p, x, y, -2.6, 2.6, 0.26, cor, 'HullRed' if cor == 'PaintGreen' else 'JumpOrange')


@cid('nav_carrinho_torpedo', 0.94, 4.53, 1.12, 'carrinho de carga com um torpedo; comprido em z', fora=False)
def navCarrinhoTorpedo(p, rng, i):
    for x in (-0.3, 0.3): p.bloco(x - 0.05, 0.3, -1.5, x + 0.05, 0.42, 1.5, 'Hazard', 0.01)
    for z in (-1.2, 1.2):
        p.cano([(-0.42, 0.18, z), (0.42, 0.18, z)], 0.03, acoEscuro, 6)
        p.bloco(-0.32, 0.18, z - 0.05, 0.32, 0.32, z + 0.05, acoEscuro)
        for x in (-0.42, 0.42): p.torno([(0.18, -0.05), (0.18, 0.05)], 'Rubber', 12, (x, 0.18, z), 'x')
        p.prisma([(-0.34, 0.42), (0.34, 0.42), (0.34, 0.72), (0.2, 0.6), (-0.2, 0.6), (-0.34, 0.72)], 'z', z - 0.07, z + 0.07, 'Hazard')
    torpedo(p, 0, 0.85, -2.3, 2.35, 0.27)
    p.cano([(-0.26, 0.4, -1.5), (-0.3, 1.05, -2.05), (0.3, 1.05, -2.05), (0.26, 0.4, -1.5)], 0.022, acoClaro, 6, 0.08)


@cid('nav_tubos', 2.56, 0.84, 2.28, 'culatras de quatro tubos de torpedo; encoste o lado -z', frente=0.9)
def navTubos(p, rng, i):
    p.bloco(-1.28, 0, -0.5, 1.28, 2.28, -0.34, navalClaro, 0.02)
    for u in (-1.2, 0.0, 1.2): p.bloco(u - 0.05, 0, -0.34, u + 0.05, 2.28, -0.24, acoEscuro)
    for k, (x, y) in enumerate(((-0.62, 0.62), (0.62, 0.62), (-0.62, 1.66), (0.62, 1.66))):
        p.torno([(0.42, -0.34), (0.42, -0.06), (0.47, -0.05), (0.47, 0.02)], aco, 20, (x, y, 0), 'z')
        p.torno([(0.44, 0.02), (0.44, 0.1), (0.36, 0.17), (0.12, 0.21)], 'Brass' if k != 1 else 'CopperWorn', 20, (x, y, 0), 'z')
        for a in range(8):
            t = math.tau * (a + 0.5) / 8
            p.torno([(0.035, 0.0), (0.035, 0.12)], acoClaro, 6, (x + math.cos(t) * 0.42, y + math.sin(t) * 0.42, 0), 'z')
        registro(p, x, y, 0.27, 0.17)
        p.bloco(x - 0.12, y + 0.28, 0.13, x + 0.12, y + 0.36, 0.2, 'PlasterWhite')
        p.texto(str(k + 1), (x, y + 0.32, 0.206), 0.07, 'HullRed')
    for y in (0.62, 1.66): p.cano([(-0.14, y - 0.3, -0.24), (-0.14, y - 0.3, -0.12), (0.14, y - 0.3, -0.12), (0.14, y - 0.3, -0.24)], 0.025, 'CopperWorn', 6)
    for x in (-0.12, 0.12): p.cano([(x, 0.02, -0.18), (x, 2.26, -0.18)], 0.03, ('HullRed', 'LabTeal')[x > 0], 8)
    for y in (1.0, 1.14, 1.28): mostrador(p, 0, y, -0.16, 0.055, ang=y * 200)


@cid('nav_periscopio', 0.96, 0.88, 2.60, 'periscópio de ataque descido, com punhos; vai do piso ao teto de 2,6 m', solido=[(-0.18, 0, -0.18, 0.18, 2.6, 0.18)], centra='')
def navPeriscopio(p, rng, i):
    p.torno([(0.44, 0), (0.44, 0.04), (0.36, 0.06)], acoEscuro, 20)
    p.torno([(0.3, 0.06), (0.3, 0.1), (0.13, 0.12), (0.13, 1.18)], acoClaro, 16)
    p.torno([(0.2, 1.16), (0.22, 1.2), (0.22, 1.72), (0.18, 1.78)], aco, 16)
    p.torno([(0.12, 1.76), (0.12, 2.34)], acoClaro, 16)
    p.torno([(0.26, 2.34), (0.3, 2.38), (0.3, 2.6)], 'Hazard', 16)
    p.bloco(-0.13, 1.42, 0.18, 0.13, 1.64, 0.3, acoEscuro, 0.02)
    for x in (-0.055, 0.055): p.torno([(0.04, 0.28), (0.045, 0.37), (0.034, 0.37)], 'Rubber', 10, (x, 1.54, 0), 'z')
    for s in (-1, 1):
        p.cano([(s * 0.2, 1.36, 0), (s * 0.32, 1.32, 0)], 0.026, acoEscuro, 8)
        p.cano([(s * 0.31, 1.32, 0), (s * 0.47, 1.3, 0.02)], 0.036, 'Rubber', 8)


@cid('nav_painel_sub', 1.98, 0.39, 2.18, 'painel de válvulas, mostradores e luzes de submarino', onde='parede', frente=0.6, variantes=3)
def navPainelSub(p, rng, i):
    p.bloco(-0.99, 0.0, 0, 0.99, 0.14, 0.3, acoEscuro)
    p.bloco(-0.97, 0.14, 0, 0.97, 0.98, 0.26, ('PaintGreen', navalClaro, 'PlasterMint')[i], 0.015)
    p.prisma([(0.0, 0.98), (0.34, 0.98), (0.34, 1.02), (0.14, 1.3), (0.0, 1.3)], 'x', -0.98, 0.98, aco)
    p.bloco(-0.97, 1.3, 0, 0.97, 2.18, 0.12, ('PaintGreen', navalClaro, 'PlasterMint')[i], 0.015)
    for k in range(5): mostrador(p, -0.76 + k * 0.38, 1.94, 0.12, 0.13 if k % 2 == 0 else 0.1, ang=rng.uniform(-120, 120))
    for k in range(8):
        x = -0.8 + k * 0.228
        p.torno([(0.035, 0.12), (0.035, 0.15), (0.02, 0.165)], ('LightBladeGreen', 'NadirRed', 'LightBladeGreen', 'Hazard')[(k + i) % 4], 8, (x, 1.66, 0), 'z', em='g' if (k + i) % 4 != 3 else 'k')
    for k in range(3): registro(p, -0.62 + k * 0.62, 0.58, 0.32, 0.17, ('HullRed', 'LabTeal', 'Hazard')[(k + i) % 3])
    for k in range(9):
        with p.frame(-0.8 + k * 0.2, 1.12, 0.25, 0, -52): p.bloco(-0.03, -0.03, 0, 0.03, 0.03, 0.06, ('ClothBlack', 'HullRed', 'EyeWhite')[(k * 2 + i) % 3])
    for y in (1.4, 1.5): p.cano([(-0.97, y, 0.17), (0.97, y, 0.17)], 0.03, 'CopperWorn', 8)


@cid('nav_sonar', 1.68, 0.88, 1.50, 'posto de sonar com telas redondas; operador em +z', frente=0.8, luz=(0, 1.15, 0.6), brilho=('LightBladeGreen', 2.6, 0.35), variantes=2)
def navSonar(p, rng, i):
    p.bloco(-0.83, 0, -0.45, 0.83, 0.72, 0.1, naval, 0.02)
    p.prisma([(-0.45, 0.72), (0.42, 0.72), (0.42, 0.8), (0.02, 0.92), (-0.12, 1.5), (-0.45, 1.5)], 'x', -0.84, 0.84, aco)
    with p.frame(0, 1.2, -0.03, 0, -13.5):
        for x in (-0.44, 0.44) if i == 0 else (-0.5, 0.0, 0.5):
            r = 0.26 if i == 0 else 0.2
            p.torno([(r * 1.14, -0.02), (r * 1.14, 0.03), (r, 0.03)], acoEscuro, 20, (x, 0, 0), 'z')
            p.disco((x, 0, 0.037), r, 'DeepBlack', 20)
            for q in (0.35, 0.65, 0.95): p.anel((x, 0, 0.041), r * q - 0.006, r * q, 'LightBladeGreen', 20, 'g')
            a = 0.7 + x * 3
            p.barra((x, 0, 0.044), (x + math.cos(a) * r * 0.94, math.sin(a) * r * 0.94, 0.044), 0.014, 0.003, 'LightBladeGreen', em='g')
            for q in range(3): p.disco((x + math.cos(a + 1 + q) * r * 0.55, math.sin(a + 1 + q) * r * 0.5, 0.047), 0.02, 'LumeWhite', 6, 'g')
    for k in range(10): p.torno([(0.022, 0.0), (0.018, 0.025)], ('ClothBlack', 'HullRed', 'EyeWhite')[k % 3], 8, (-0.68 + k * 0.15, 0.835 if k % 2 else 0.86, 0.29 if k % 2 else 0.2), 'y')
    p.torno([(0.07, 0.80), (0.07, 0.84)], 'Brass', 14, (0, 0, 0.36))
    for s in (-1, 1): p.bloco(s * 0.8 - 0.03, 0, 0.1, s * 0.8 + 0.03, 0.74, 0.4, acoEscuro)


@cid('nav_leme', 1.72, 1.18, 1.68, 'posto de leme e profundidade com dois volantes e bancos; operadores em +z', frente=0.5)
def navLeme(p, rng, i):
    p.bloco(-0.86, 0, -0.6, 0.86, 1.68, -0.36, 'PlasterMint', 0.02)
    for x in (-0.42, 0.42):
        mostrador(p, x, 1.36, -0.36, 0.2, ang=x * 60)
        for k in (-1, 1): mostrador(p, x + k * 0.27, 1.02, -0.36, 0.06, ang=k * 70)
        p.cano([(x, 0.86, -0.36), (x, 0.86, -0.14)], 0.05, acoEscuro, 8)
        p.torno([(0.2, -0.16), (0.24, -0.14), (0.24, -0.1), (0.2, -0.08)], acoClaro, 18, (x, 0.86, 0), 'z', (False, False))
        for a in range(4):
            t = math.tau * a / 4
            p.barra((x, 0.86, -0.12), (x + math.cos(t) * 0.22, 0.86 + math.sin(t) * 0.22, -0.12), 0.03, 0.02, acoClaro)
        p.torno([(0.18, 0), (0.18, 0.03), (0.04, 0.05), (0.04, 0.44)], acoEscuro, 12, (x, 0, 0.38))
        p.torno([(0.19, 0.44), (0.2, 0.47), (0.19, 0.52)], 'Leather', 14, (x, 0, 0.38))


@cid('nav_motor', 1.20, 3.81, 1.72, 'motor diesel comprido de submarino; comprido em z', fora=False)
def navMotor(p, rng, i):
    p.bloco(-0.6, 0, -1.88, 0.6, 0.3, 1.88, acoEscuro, 0.02)
    p.bloco(-0.48, 0.3, -1.7, 0.48, 1.05, 1.5, 'PaintGreen', 0.03)
    for q in range(8):
        z = -1.5 + q * 0.4
        p.bloco(-0.4, 1.05, z - 0.16, 0.4, 1.32, z + 0.16, 'PaintGreen', 0.02)
        p.bloco(-0.3, 1.32, z - 0.12, 0.3, 1.42, z + 0.12, acoClaro, 0.02)
        for s in (-1, 1):
            p.cano([(s * 0.38, 1.2, z), (s * 0.52, 1.3, z), (s * 0.5, 1.56, z)], 0.045, 'CopperWorn', 6)
            p.bloco(s * 0.48 - 0.02, 0.45, z - 0.13, s * 0.48 + 0.02, 0.8, z + 0.13, acoEscuro)
    for s in (-1, 1): p.torno([(0.09, -1.75), (0.1, -1.7), (0.1, 1.5), (0.09, 1.55)], 'Rust', 12, (s * 0.5, 1.62, 0), 'z')
    p.torno([(0.46, 1.52), (0.5, 1.56), (0.5, 1.68), (0.46, 1.72)], acoClaro, 20, (0, 0.72, 0), 'z')
    p.bloco(-0.3, 1.0, -1.88, 0.3, 1.6, -1.72, aco, 0.01)
    for k in range(3):
        with p.frame(0, 0, -1.88, 180): mostrador(p, -0.18 + k * 0.18, 1.42, 0, 0.055, ang=k * 60)


@cid('nav_mesa_guerra', 4.16, 2.46, 1.13, 'mesa de guerra com a ilha em relevo, navios e réguas', frente=0.7)
def navMesaGuerra(p, rng, i):
    p.bloco(-1.9, 0, -1.05, 1.9, 0.12, 1.05, acoEscuro, 0.02)
    p.bloco(-1.8, 0.12, -0.95, 1.8, 0.78, 0.95, naval, 0.02)
    for x in (-1.2, 0.0, 1.2):
        for s in (-1, 1):
            p.bloco(x - 0.5, 0.2, s * 0.95 - 0.02, x + 0.5, 0.7, s * 0.95 + 0.02, navalClaro)
            p.bloco(x - 0.12, 0.56, s * 0.98 - 0.02, x + 0.12, 0.6, s * 0.98 + 0.02, acoClaro)
    p.bloco(-2.08, 0.78, -1.23, 2.08, 0.88, 1.23, 'WoodDark', 0.02)
    p.bloco(-1.94, 0.88, -1.09, 1.94, 0.9, 1.09, 'AquaDeep')
    contorno = lambda k, h, dx=0.0: [(dx + math.cos(math.tau * a / 18) * k * (1.05 + 0.2 * math.sin(a * 2.3 + 1)), h, math.sin(math.tau * a / 18) * k * (0.62 + 0.12 * math.sin(a * 1.7))) for a in range(18)]
    p.aneis([contorno(1.18, 0.9), contorno(1.14, 0.925)], 'Sand')
    p.aneis([contorno(1.0, 0.925), contorno(0.9, 0.96), contorno(0.62, 0.99)], 'CropGreen')
    p.aneis([contorno(0.42, 0.985, 0.22), contorno(0.22, 1.06, 0.24), contorno(0.06, 1.13, 0.25)], 'RockLight')
    for x, z, a in ((-1.62, 0.6, 30), (-1.5, -0.7, 110), (1.6, 0.75, -40), (1.66, -0.6, 200)):
        with p.frame(x, 0.9, z, a):
            p.prisma([(-0.05, -0.16), (0.05, -0.16), (0.05, 0.08), (0.0, 0.18), (-0.05, 0.08)], 'y', 0, 0.04, acoClaro)
            p.bloco(-0.03, 0.04, -0.08, 0.03, 0.09, 0.02, 'HullRed' if x > 0 else 'ClothNavy')
    for x, z, cor in ((-0.6, 0.2, 'HullRed'), (0.6, -0.25, 'HullRed'), (0.1, 0.42, 'ClothNavy'), (-0.35, -0.4, 'Hazard')):
        p.cano([(x, 0.95, z), (x, 1.13, z)], 0.008, acoEscuro, 4)
        p.bloco(x, 1.06, z - 0.004, x + 0.11, 1.13, z + 0.004, cor)
    for z in (-0.5, 0.0, 0.5): p.bloco(-1.94, 0.9, z - 0.004, -1.3, 0.903, z + 0.004, 'PlasterWhite')
    p.barra((0.9, 0.915, 1.0), (1.7, 0.915, 0.92), 0.05, 0.02, 'WoodLight')


@cid('nav_mapa_grande', 5.20, 0.13, 2.60, 'mapa de operações iluminado com a costa e luzes; base a 0,5 m', onde='parede', solido=None, luz=(0, 1.4, 0.9), brilho=('GhostBlue', 5.0, 0.7))
def navMapaGrande(p, rng, i):
    p.bloco(-2.6, 0, 0, 2.6, 2.6, 0.08, acoEscuro, 0.02)
    p.bloco(-2.48, 0.12, 0.08, 2.48, 2.48, 0.1, 'ClothNavy')
    for q in range(1, 8): p.bloco(-2.48 + q * 0.62 - 0.004, 0.12, 0.1, -2.48 + q * 0.62 + 0.004, 2.48, 0.104, 'RoofBlue')
    for q in range(1, 4): p.bloco(-2.48, 0.12 + q * 0.59 - 0.004, 0.1, 2.48, 0.12 + q * 0.59 + 0.004, 0.104, 'RoofBlue')
    forma = lambda cx, cy, rx, ry, k, n=20: [(cx + math.cos(math.tau * a / n) * rx * (1 + 0.16 * math.sin(a * 2.1 + k)), cy + math.sin(math.tau * a / n) * ry * (1 + 0.14 * math.sin(a * 1.7 + k * 2))) for a in range(n)]
    for cx, cy, rx, ry, k in ((-0.35, 1.35, 0.95, 0.62, 1), (1.6, 1.85, 0.42, 0.28, 2), (1.75, 0.72, 0.5, 0.26, 4), (-1.95, 0.6, 0.3, 0.2, 3)): p.prisma(forma(cx, cy, rx, ry, k), 'z', 0.1, 0.116, 'CropGreen' if k == 1 else 'PaintGreen')
    for cx, cy, r in ((-0.9, 1.05, 0.34), (0.35, 1.5, 0.28), (1.7, 1.85, 0.55)): p.anel((cx, cy, 0.121), r - 0.014, r, 'HotSpark', 24, 'g')
    for k in range(12): p.disco((rng.uniform(-2.2, 2.2), rng.uniform(0.35, 2.3), 0.124), 0.03, ('NadirRed', 'LightBladeGreen', 'HotSpark')[k % 3], 8, 'g')
    p.cano([(-2.2, 0.5, 0.122), (-1.2, 0.72, 0.122), (-0.9, 1.05, 0.122)], 0.008, 'HotSpark', 4, em='g')
    p.texto('ZONA DE PATRULHA', (0, 2.32, 0.106), 0.12, 'EyeWhite')


@cid('nav_radar_mesa', 2.48, 1.10, 1.49, 'console de radar com três telas; operador em +z', frente=0.8, luz=(0, 1.2, 0.7), brilho=('LightBladeGreen', 3.0, 0.4))
def navRadarMesa(p, rng, i):
    p.bloco(-1.2, 0, -0.55, 1.2, 0.1, 0.3, acoEscuro)
    p.bloco(-1.22, 0.1, -0.55, 1.22, 0.74, 0.12, navalClaro, 0.02)
    p.prisma([(-0.55, 0.74), (0.55, 0.74), (0.55, 0.8), (0.12, 0.92), (-0.14, 1.46), (-0.55, 1.46)], 'x', -1.24, 1.24, naval)
    with p.frame(0, 1.19, 0.0, 0, -25.7):
        for x in (-0.78, 0.0, 0.78):
            r = 0.27 if x == 0 else 0.22
            p.torno([(r * 1.15, -0.03), (r * 1.15, 0.03), (r, 0.03)], acoEscuro, 20, (x, 0, 0), 'z')
            p.disco((x, 0, 0.037), r, 'DeepBlack', 20)
            for q in (0.5, 0.95): p.anel((x, 0, 0.041), r * q - 0.007, r * q, 'LightBladeGreen', 20, 'g')
            a = 1.1 + x * 2
            p.face([(x, 0, 0.044), (x + math.cos(a) * r * 0.93, math.sin(a) * r * 0.93, 0.044), (x + math.cos(a + 0.35) * r * 0.93, math.sin(a + 0.35) * r * 0.93, 0.044)], 'LightBladeGreen', 'g')
    for k in range(16): p.bloco(-1.08 + k * 0.14, 0.835, 0.3, -1.02 + k * 0.14, 0.87, 0.36, ('EyeWhite', 'HullRed', 'Hazard', 'EyeWhite')[k % 4])
    for s in (-1, 1): p.bloco(s * 1.2 - 0.03, 0, 0.12, s * 1.2 + 0.03, 0.76, 0.5, acoEscuro)


@cid('nav_obuses', 2.08, 0.60, 1.95, 'prateleira de obuses em pé, com trava; encostar', frente=0.6, variantes=2)
def navObuses(p, rng, i):
    for x in (-1.0, 1.0):
        for z in (-0.26, 0.26): p.bloco(x - 0.04, 0, z - 0.04, x + 0.04, 1.94, z + 0.04, 'Hazard')
    for y in (0.1, 1.05):
        p.bloco(-1.0, y, -0.28, 1.0, y + 0.05, 0.28, acoEscuro)
        p.bloco(-1.0, y + 0.34, 0.26, 1.0, y + 0.39, 0.29, acoClaro)
        for q in range(6):
            for z in (-0.12, 0.13):
                if z < 0 and q % 2 or rng.random() < 0.1: continue
                x = -0.8 + q * 0.32
                p.torno([(0.1, y + 0.05), (0.1, y + 0.42)], 'Brass', 6, (x, 0, z), tampas=(False, True))
                p.torno([(0.095, y + 0.42), (0.085, y + 0.58), (0.01, y + 0.78)], ('PaintGreen', 'LeadGray')[i], 6, (x, 0, z), tampas=(False, False))
    p.bloco(-0.3, 1.9, 0.2, 0.3, 1.95, 0.24, 'Hazard')


@cid('nav_mina', 1.20, 1.12, 1.36, 'mina naval de chifres no berço', fora=True)
def navMina(p, rng, i):
    for s in (-1, 1): p.bloco(-0.6, 0, s * 0.42 - 0.07, 0.6, 0.16, s * 0.42 + 0.07, 'WoodDark')
    for s in (-1, 1): p.bloco(s * 0.42 - 0.07, 0.16, -0.55, s * 0.42 + 0.07, 0.28, 0.55, 'WoodDark')
    p.bola((0, 0.72, 0), 0.54, 'SteelGrayDark', 2)
    p.torno([(0.55, 0.69), (0.56, 0.7), (0.56, 0.75), (0.55, 0.76)], 'Rust', 24)
    for q in range(5):
        a = math.tau * q / 5
        d = Vector((math.cos(a) * 0.75, 0.66, math.sin(a) * 0.75)).normalized()
        c = Vector((0, 0.72, 0))
        p.cano([c + d * 0.5, c + d * 0.7], [0.055, 0.04], 'Brass', 8)
    p.torno([(0.1, 1.22), (0.1, 1.32), (0.05, 1.36)], 'Brass', 10)


@cid('nav_antiaereo', 2.33, 3.99, 2.18, 'canhão antiaéreo duplo na base giratória; canos em +z', fora=True, solido=[(-1.05, 0, -1.05, 1.05, 0.3, 1.05), (-0.75, 0.3, -0.9, 0.75, 1.7, 0.7)], centra='')
def navAntiaereo(p, rng, i):
    p.torno([(1.18, 0), (1.18, 0.12), (1.02, 0.2), (1.02, 0.3)], 'ConcreteDark', 20)
    p.torno([(0.8, 0.3), (0.8, 0.38), (0.3, 0.42), (0.3, 0.8)], aco, 16)
    for s in (-1, 1):
        p.prisma([(-0.5, 0.42), (0.45, 0.42), (0.25, 1.38), (-0.25, 1.38)], 'x', s * 0.46 - 0.05, s * 0.46 + 0.05, aco)
        p.torno([(0.14, -0.08), (0.14, 0.08)], acoEscuro, 12, (s * 0.46, 1.24, 0), 'x')
        with p.frame(s * 0.2, 1.24, 0, 0, -24):
            p.bloco(-0.11, -0.14, -0.75, 0.11, 0.14, 0.55, acoEscuro, 0.015)
            p.cano([(0, 0, 0.55), (0, 0, 0.95)], 0.07, aco, 10)
            p.cano([(0, 0, 0.95), (0, 0, 1.95)], 0.04, acoEscuro, 8)
            p.cano([(0, 0, 1.95), (0, 0, 2.15)], [0.05, 0.075], acoEscuro, 8)
            p.bloco(-0.07, 0.14, -0.35, 0.07, 0.42, -0.05, 'OliveDark', 0.01)
    p.prisma([(-1.0, 0.75), (-0.62, 0.75), (-0.62, 1.7), (-0.86, 1.95), (-1.0, 1.95)], 'z', 0.42, 0.47, aco)
    p.prisma([(1.0, 0.75), (0.62, 0.75), (0.62, 1.7), (0.86, 1.95), (1.0, 1.95)], 'z', 0.42, 0.47, aco)
    p.bloco(-0.62, 0.75, 0.42, 0.62, 0.98, 0.47, aco)
    p.bloco(-0.22, 0.86, -1.02, 0.22, 0.93, -0.64, 'Leather', 0.01)
    p.bloco(-0.22, 0.93, -1.06, 0.22, 1.3, -1.0, 'Leather', 0.01)
    p.cano([(0, 0.6, -0.3), (0, 0.6, -0.84), (0, 0.88, -0.84)], 0.05, aco, 8)


@cid('nav_lancha', 4.03, 12.96, 5.56, 'lancha de patrulha cinza; proa em +z; ponha a água em y 0,9', fora=True, solido=[(-1.8, 0, -6.3, 1.8, 1.9, 2.8), (-1.2, 0.4, 2.8, 1.2, 2.2, 5.2), (-1.15, 1.9, -1.8, 1.15, 4.0, 1.6)], centra='')
def navLancha(p, rng, i):
    zs = (-6.4, -4.0, 0.0, 2.6, 4.4, 5.7, 6.45)
    boca = (1.75, 1.95, 2.0, 1.8, 1.25, 0.55, 0.05)
    topo = (1.62, 1.62, 1.66, 1.82, 2.0, 2.16, 2.28)
    fundo = (0.1, 0.02, -0.06, 0.06, 0.32, 0.85, 1.5)
    secao = lambda z, w, t, f: [(-w, t, z), (-w * 0.94, (t + f) * 0.5, z), (-w * 0.72, f + 0.32, z), (0, f, z), (w * 0.72, f + 0.32, z), (w * 0.94, (t + f) * 0.5, z), (w, t, z)]
    p.aneis([secao(*q) for q in zip(zs, boca, topo, fundo)], lambda q, s: 'HullRed' if s in (2, 3) else 'LeadGray' if s != 6 else 'SteelGrayDark')
    for s in (-1, 1):
        pts = [(s * (w - 0.03), t, z) for z, w, t in zip(zs, boca, topo)]
        p.cano(pts, 0.05, 'Rubber', 6)
        p.cano([(x * 0.94, y + 0.62, z) for x, y, z in pts[:-1]], 0.02, acoClaro, 5)
        for x, y, z in pts[:-1]: p.cano([(x * 0.94, y, z), (x * 0.94, y + 0.62, z)], 0.02, acoClaro, 5)
        with p.frame(s * 1.99, 1.12, 0.7, s * 90): p.texto('P-21', (0, 0, 0), 0.55, 'EyeWhite')
    p.bloco(-1.2, 1.6, -1.9, 1.2, 2.5, 1.7, 'LeadGray', 0.05)
    p.prisma([(-1.7, 2.5), (1.35, 2.5), (0.85, 3.55), (-1.7, 3.55)], 'x', -1.1, 1.1, 'LeadGray')
    p.bloco(-1.2, 3.55, -1.85, 1.2, 3.66, 1.05, 'SteelGrayDark', 0.02)
    with p.frame(0, 3.03, 1.12, 0, -25.5):
        for x in (-0.72, 0.0, 0.72): p.bloco(x - 0.3, -0.36, 0.0, x + 0.3, 0.36, 0.03, 'ClothBlack')
    for s in (-1, 1):
        for z in (-1.1, -0.2): p.bloco(min(s * 1.09, s * 1.12), 2.75, z - 0.32, max(s * 1.09, s * 1.12), 3.35, z + 0.32, 'ClothBlack')
    p.cano([(0, 3.66, -1.0), (0, 5.55, -1.2)], [0.07, 0.03], acoClaro, 8)
    p.bloco(-0.7, 4.5, -1.14, 0.7, 4.62, -1.0, 'EyeWhite', 0.01)
    p.torno([(0.42, 1.8), (0.42, 2.16), (0.12, 2.2), (0.12, 2.5)], aco, 12, (0, 0, 3.4))
    for s in (-1, 1): p.cano([(s * 0.1, 2.55, 3.1), (s * 0.1, 2.72, 4.5)], 0.035, acoEscuro, 8)
    p.bloco(-0.22, 2.4, 2.9, 0.22, 2.66, 3.3, acoEscuro, 0.02)
    for s in (-1, 1): p.bloco(s * 0.7 - 0.4, 1.6, -5.6, s * 0.7 + 0.4, 2.1, -4.2, 'OliveDark', 0.02)
    p.torno([(0.36, -0.06), (0.36, 0.06)], 'JumpOrange', 14, (1.25, 2.1, -1.0), 'x')


@cid('nav_holofote_teto', 1.06, 0.90, 1.89, 'holofote de vigia em pedestal; aponta para +z', fora=True, luz=(0, 1.35, 0.7), brilho=('Flash', 16.0, 3.0))
def navHolofoteTeto(p, rng, i):
    p.torno([(0.4, 0), (0.4, 0.06), (0.12, 0.12), (0.12, 0.8)], acoEscuro, 14)
    for s in (-1, 1): p.bloco(s * 0.5 - 0.03, 0.8, -0.08, s * 0.5 + 0.03, 1.4, 0.08, acoEscuro)
    p.bloco(-0.53, 0.76, -0.1, 0.53, 0.84, 0.1, acoEscuro)
    p.torno([(0.18, -0.42), (0.36, -0.3), (0.46, 0.0), (0.46, 0.42)], aco, 18, (0, 1.4, 0), 'z', (True, False))
    p.torno([(0.46, 0.42), (0.49, 0.42), (0.49, 0.48), (0.43, 0.48)], acoEscuro, 18, (0, 1.4, 0), 'z', (False, False))
    p.disco((0, 1.4, 0.43), 0.45, 'Flash', 18, 'g')


@cid('nav_calha', 1.28, 0.28, 0.17, 'calha de luz de teto com grade, leve', onde='teto', solido=None, luz=(0, -1.0, 0))
def navCalha(p, rng, i):
    p.bloco(-0.64, -0.08, -0.14, 0.64, 0, 0.14, acoEscuro)
    p.bloco(-0.58, -0.13, -0.09, 0.58, -0.08, 0.09, 'LabWhite', em='g')
    for x in (-0.4, 0.0, 0.4): p.bloco(x - 0.012, -0.17, -0.12, x + 0.012, -0.09, 0.12, acoEscuro)


@cid('nav_luz_vermelha', 0.22, 0.19, 0.29, 'tartaruga vermelha de combate; base a 2 m', onde='parede', solido=None, luz=(0, 0.14, 0.4), brilho=('NadirRed', 6.0, 1.7))
def navLuzVermelha(p, rng, i):
    p.bloco(-0.11, 0, 0, 0.11, 0.29, 0.05, acoEscuro, 0.01)
    p.torno([(0.085, 0.05), (0.08, 0.12), (0.04, 0.16)], 'NadirRed', 12, (0, 0.145, 0), 'z', em='g')
    for u in (-0.05, 0.05): p.cano([(u, 0.03, 0.05), (u, 0.05, 0.18), (u, 0.24, 0.18), (u, 0.26, 0.05)], 0.01, acoEscuro, 4)


@cid('nav_luz_parede', 0.34, 0.25, 0.26, 'refletor de parede de concreto; base a 2,3 m', onde='parede', solido=None, luz=(0, 0.0, 0.6), brilho=('PlasterCream', 9.0, 1.9), fora=True)
def navLuzParede(p, rng, i):
    p.bloco(-0.1, 0.06, 0, 0.1, 0.3, 0.05, acoEscuro)
    with p.frame(0, 0.17, 0.13, 0, 28):
        p.bloco(-0.17, -0.12, -0.07, 0.17, 0.12, 0.07, acoEscuro, 0.02)
        p.bloco(-0.14, -0.09, 0.07, 0.14, 0.09, 0.08, 'Flash', em='g')


@cid('nav_porta_blindada', 1.59, 1.34, 2.56, 'porta blindada aberta com volante; batente à direita; encoste ao lado do vão', onde='parede', fora=False, solido=[(-0.75, 0, 0, -0.35, 2.55, 1.3)], centra='')
def navPortaBlindada(p, rng, i):
    p.bloco(-0.74, 0, 0, -0.4, 2.56, 0.16, acoEscuro, 0.01)
    with p.frame(-0.52, 0, 0.14, -8):
        p.bloco(-0.12, 0.05, 0.0, 0.12, 2.5, 1.12, 'Hazard', 0.03)
        p.bloco(0.12, 0.18, 0.12, 0.17, 2.36, 1.0, naval, 0.02)
        for y in (0.45, 1.25, 2.05):
            p.cano([(0.2, y, 0.2), (0.2, y, 1.17)], 0.035, acoClaro, 8)
            p.bloco(-0.14, y - 0.09, -0.06, 0.14, y + 0.09, 0.06, acoEscuro)
        with p.frame(0.17, 1.62, 0.6, 90): registro(p, 0, 0, 0.08, 0.24)


@cid('nav_cofre_armas', 2.40, 0.64, 2.14, 'armário forte com fuzis, lança-granadas e coletes à vista', frente=0.8)
def navCofreArmas(p, rng, i):
    p.bloco(-1.18, 0, -0.34, 1.18, 0.12, 0.3, acoEscuro)
    p.bloco(-1.18, 0.12, -0.34, 1.18, 2.14, -0.28, naval)
    for x in (-1.16, 0.0, 1.16): p.bloco(x - 0.04, 0.12, -0.28, x + 0.04, 2.14, 0.28, naval, 0.01)
    for y in (2.08,): p.bloco(-1.18, y, -0.28, 1.18, 2.14, 0.3, naval)
    p.bloco(-1.12, 1.35, -0.28, -0.04, 1.4, 0.2, acoEscuro)
    p.bloco(-1.12, 0.5, -0.02, -0.04, 0.56, 0.08, 'WoodDark')
    for q in range(6):
        x = -1.0 + q * 0.17
        p.bloco(x - 0.02, 0.14, -0.06, x + 0.02, 0.5, 0.06, 'OliveDark')
        p.bloco(x - 0.025, 0.5, -0.05, x + 0.025, 0.85, 0.05, 'ClothBlack')
        p.cano([(x, 0.85, 0), (x, 1.25, 0)], 0.016, 'MetalDark', 6)
    for q in range(3):
        p.bloco(-0.95 + q * 0.32, 1.4, -0.2, -0.72 + q * 0.32, 1.62, 0.12, 'OliveDark', 0.01)
        p.bloco(-0.95 + q * 0.32, 1.62, -0.2, -0.72 + q * 0.32, 1.66, 0.12, 'Hazard')
    for q in range(2):
        x = 0.32 + q * 0.52
        p.bloco(x - 0.2, 1.1, -0.16, x + 0.2, 1.7, 0.12, 'OliveDark', 0.05)
        for k in range(3): p.bloco(x - 0.17 + k * 0.12, 1.16, 0.12, x - 0.07 + k * 0.12, 1.34, 0.18, 'OliveLight', 0.01)
        p.torno([(0.17, 1.78), (0.18, 1.82), (0.13, 1.95), (0.05, 2.0)], 'OliveDark', 12, (x, 0, 0))
        p.bloco(x - 0.2, 1.72, -0.2, x + 0.2, 1.77, 0.2, acoEscuro)
    p.bloco(0.1, 0.12, -0.25, 1.1, 0.5, 0.22, 'OliveDark', 0.02)
    p.bloco(0.2, 0.5, -0.2, 0.95, 0.8, 0.16, 'PaintGreen', 0.02)
    p.texto('MUNIÇÃO', (0.6, 0.32, 0.225), 0.11, 'Hazard')


@cid('nav_quadro_turno', 1.80, 0.07, 1.20, 'quadro de turno com chaves e nomes; base a 1 m', onde='parede', solido=None)
def navQuadroTurno(p, rng, i):
    p.bloco(-0.9, 0, 0, 0.9, 1.2, 0.03, 'WoodDark', 0.01)
    p.bloco(-0.85, 0.05, 0.03, 0.85, 1.15, 0.035, 'PlasterCream')
    p.texto('ESCALA DE SERVIÇO', (0, 1.05, 0.04), 0.09, 'ClothNavy')
    for y in range(5):
        for x in range(5):
            p.bloco(-0.8 + x * 0.33, 0.1 + y * 0.17, 0.035, -0.55 + x * 0.33, 0.21 + y * 0.17, 0.045, ('PlasterWhite', 'PlasterSky', 'Hazard')[(x * 2 + y) % 3])
            if (x + y) % 3 == 0: p.torno([(0.012, 0.035), (0.012, 0.065)], 'Brass', 5, (-0.52 + x * 0.33, 0.16 + y * 0.17, 0), 'z')


@cid('nav_beliche', 1.99, 0.77, 2.04, 'beliche militar de três andares, manta dobrada; comprido em x, encoste o lado -z', frente=0.6, variantes=2)
def navBeliche(p, rng, i):
    for x in (-0.97, 0.97):
        for z in (-0.36, 0.36): p.bloco(x - 0.025, 0, z - 0.025, x + 0.025, 2.04, z + 0.025, acoEscuro)
    for k, y in enumerate((0.3, 0.98, 1.66)):
        p.bloco(-0.96, y, -0.37, 0.96, y + 0.05, 0.37, acoEscuro)
        p.bloco(-0.93, y + 0.05, -0.34, 0.93, y + 0.16, 0.34, 'PlasterWhite', 0.02)
        p.bloco(-0.45, y + 0.13, -0.35, 0.94, y + 0.18, 0.355, ('ClothNavy', 'OliveDark')[i], 0.015)
        p.bloco(-0.88, y + 0.16, -0.24, -0.55, y + 0.25, 0.24, 'EyeWhite', 0.03)


@cid('nav_alvo', 0.80, 0.52, 1.99, 'alvo de tiro em silhueta com cavalete; frente em +z', fora=True)
def navAlvo(p, rng, i):
    for s in (-1, 1):
        p.barra((s * 0.32, 0.02, 0.22), (s * 0.32, 1.9, 0.0), 0.06, 0.06, 'WoodDark')
        p.barra((s * 0.32, 0.02, -0.24), (s * 0.32, 1.2, 0.02), 0.05, 0.05, 'WoodDark')
    p.bloco(-0.4, 0.75, 0.05, 0.4, 2.0, 0.09, 'PlasterCream')
    p.prisma([(-0.26, 0.8), (0.26, 0.8), (0.28, 1.3), (0.2, 1.48), (0.09, 1.54), (0.12, 1.68), (0.0, 1.82), (-0.12, 1.68), (-0.09, 1.54), (-0.2, 1.48), (-0.28, 1.3)], 'z', 0.09, 0.1, 'ClothBlack')
    for r in (0.2, 0.12): p.anel((0, 1.18, 0.104), r - 0.02, r, 'EyeWhite', 14)
    p.disco((0, 1.18, 0.104), 0.04, 'HullRed', 8)


@cid('nav_caixa_agua', 5.52, 5.60, 13.55, 'caixa de água elevada, listrada, com quatro pernas', fora=True, solido=[(-2.2, 8.2, -2.2, 2.2, 12.2, 2.2), (-0.45, 0, -0.45, 0.45, 8.4, 0.45)] + [(s * 2.1 - 0.25, 0, t * 2.1 - 0.25, s * 2.1 + 0.25, 8.4, t * 2.1 + 0.25) for s in (-1, 1) for t in (-1, 1)])
def navCaixaAgua(p, rng, i):
    for s in (-1, 1):
        for t in (-1, 1):
            p.bloco(s * 2.2 - 0.5, 0, t * 2.2 - 0.5, s * 2.2 + 0.5, 0.35, t * 2.2 + 0.5, 'Concrete')
            p.barra((s * 2.2, 0.3, t * 2.2), (s * 1.75, 8.5, t * 1.75), 0.3, 0.3, acoClaro)
    for y0, y1 in ((0.8, 4.4), (4.4, 8.2)):
        w0, w1 = 2.2 - y0 * 0.054, 2.2 - y1 * 0.054
        for g in range(4):
            with p.frame(0, 0, 0, g * 90):
                p.barra((-w0, y0, w0), (w1, y1, w1), 0.07, 0.07, acoEscuro)
                p.barra((w0, y0, w0), (-w1, y1, w1), 0.07, 0.07, acoEscuro)
                p.barra((-w1, y1, w1), (w1, y1, w1), 0.14, 0.14, acoClaro)
    p.torno([(0.4, 0.0), (0.4, 8.6)], 'LeadGray', 12)
    p.torno([(0.5, 8.1), (2.3, 8.8), (2.3, 9.9)], 'EyeWhite', 20)
    p.torno([(2.31, 9.9), (2.31, 11.0)], 'HullRed', 20)
    p.torno([(2.3, 11.0), (2.3, 12.1), (0.25, 13.1), (0.2, 13.4)], 'EyeWhite', 20)
    p.torno([(2.75, 8.72), (2.8, 8.76), (2.8, 8.84)], acoEscuro, 20)
    for q in range(20):
        a = math.tau * q / 20
        p.cano([(math.cos(a) * 2.74, 8.8, math.sin(a) * 2.74), (math.cos(a) * 2.74, 9.8, math.sin(a) * 2.74)], 0.025, 'Hazard', 4)
    p.torno([(2.7, 9.75), (2.78, 9.78), (2.78, 9.83), (2.7, 9.86)], 'Hazard', 20, tampas=(False, False))
    p.torno([(0.14, 13.35), (0.14, 13.55)], 'NadirRed', 8, em='g')


if __name__ == '__main__':
    trabalha(__file__, {
        'nav_sub': ['nav_torpedos', 'nav_carrinho_torpedo', 'nav_tubos', 'nav_periscopio', 'nav_painel_sub', 'nav_sonar', 'nav_leme', 'nav_motor'],
        'nav_comando': ['nav_mesa_guerra', 'nav_mapa_grande', 'nav_radar_mesa', 'nav_quadro_turno', 'nav_calha', 'nav_luz_vermelha', 'nav_luz_parede', 'nav_beliche'],
        'nav_paiol': ['nav_obuses', 'nav_mina', 'nav_porta_blindada', 'nav_cofre_armas', 'nav_holofote_teto', 'nav_antiaereo'],
        'nav_mar': ['nav_lancha', 'nav_caixa_agua', 'nav_alvo']})
