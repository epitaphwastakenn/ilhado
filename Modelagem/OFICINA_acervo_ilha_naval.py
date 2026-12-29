from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_ferragem import refaz, ordena, paraf, parafs, quatro, etiqueta, oval, manometro, argolaCano, chapaR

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
    cor = {'PaintGreen': 'TrinitMid', 'PlasterOchre': 'DrillPaint'}.get(cor, cor)
    p.torno([(r * 0.2, z0 + 0.14), (r * 0.34, z0 + 0.22), (r * 0.62, z0 + 0.5), (r * 0.86, z0 + 0.85), (r * 0.97, z0 + 1.12), (r, z0 + 1.3), (r, z1 - 0.92)], cor, 22, (x, y, 0), 'z')
    p.torno([(r, z1 - 0.93), (r * 1.012, z1 - 0.92), (r * 1.012, z1 - 0.88), (r, z1 - 0.87)], acoClaro, 22, (x, y, 0), 'z', (False, False))
    p.torno([(r * 0.998, z1 - 0.9), (r * 0.998, z1 - 0.44), (r * 0.94, z1 - 0.26), (r * 0.8, z1 - 0.13), (r * 0.56, z1 - 0.045), (r * 0.26, z1 - 0.012)], ogiva, 22, (x, y, 0), 'z')
    p.torno([(r * 0.26, z1 - 0.02), (r * 0.26, z1 - 0.004), (r * 0.12, z1)], 'Brass', 14, (x, y, 0), 'z')
    for t in (0.42, 0.62): p.torno([(r * 0.999, z0 + L * t), (r * 1.01, z0 + L * t + 0.006), (r * 1.01, z0 + L * t + 0.05), (r * 0.999, z0 + L * t + 0.056)], 'Hazard' if t < 0.5 else acoClaro, 22, (x, y, 0), 'z', (False, False), em='d')
    for a in range(4):
        with p.frame(x, y, 0, 0, 0, a * 90 + 45):
            p.aneis([[(e * k, r * h, z0 + 0.24 + (z - 0.24) * k + d) for e, z in ((-0.013, 0.3), (0, 0.24), (0.013, 0.3), (0.013, 0.62), (0, 0.72), (-0.013, 0.62))] for h, k, d in ((0.3, 1, 0), (1.04, 0.66, 0.06))], acoEscuro)
    argolaCano(p, (x, y, z0 + 0.36), r * 0.92, 0.012, acoEscuro, 'z', 20, 6)
    for k, (z, s) in enumerate(((0.12, 1), (0.05, -1))):
        p.torno([(r * 0.19, z0 + z - 0.028), (r * 0.21, z0 + z - 0.015), (r * 0.21, z0 + z + 0.035)], 'Brass', 14, (x, y, 0), 'z')
        for a in range(4):
            with p.frame(x, y, z0 + z, 0, 0, a * 90 + k * 45):
                pa = lambda h, w, inc: [(u * w * math.cos(inc) - e * math.sin(inc) * s, r * h, u * w * math.sin(inc) * s + e * math.cos(inc)) for u, e in ((-1, 0), (0, 0.005), (1, 0), (0, -0.005))]
                p.aneis([pa(0.17, 0.022, 0.9), pa(0.45, 0.05, 0.7), pa(0.68, 0.052, 0.55), pa(0.82, 0.02, 0.5)], 'Brass')
    p.torno([(r * 0.14, z0 + 0.03), (r * 0.02, z0)], 'Brass', 12, (x, y, 0), 'z')
    p.bloco(x - 0.05, y + r - 0.006, z0 + L * 0.5 - 0.07, x + 0.05, y + r + 0.012, z0 + L * 0.5 + 0.07, acoClaro, 0.006, em='d')


@refaz('nav_torpedos', 1.55, 5.20, 1.66, 'estante com quatro torpedos em berços com cintas; compridos em z', fora=False)
def navTorpedos(p, rng, i):
    for z in (-1.7, 0.0, 1.7):
        for x in (-0.71, 0.71):
            p.bloco(x - 0.05, 0.02, z - 0.012, x + 0.05, 1.6, z + 0.012, 'Hazard')
            for t in (-1, 1): p.bloco(x + t * 0.044 - 0.006, 0.02, z - 0.055, x + t * 0.044 + 0.006, 1.6, z + 0.055, 'Hazard')
            p.bloco(x - 0.065, 0, z - 0.11, x + 0.065, 0.022, z + 0.11, acoEscuro, 0.006)
            for t in (-0.085, 0.085): paraf(p, x, 0.022, z + t, 0.014, acoClaro, 'y')
        for y in (0.1, 0.84):
            p.bloco(-0.68, y, z - 0.045, 0.68, y + 0.08, z + 0.045, acoEscuro, 0.007)
            for x in (-0.35, 0.35):
                berco = [(-0.29, y + 0.07), (0.29, y + 0.07), (0.29, y + 0.24)] + [(math.cos(math.radians(a)) * 0.268, y + 0.405 + math.sin(math.radians(a)) * 0.268) for a in range(-34, -147, -14)] + [(-0.29, y + 0.24)]
                p.prisma([(x + u, v) for u, v in berco], 'z', z - 0.035, z + 0.035, 'PlankDark')
                p.cano([(x + math.cos(math.radians(a)) * 0.272, y + 0.405 + math.sin(math.radians(a)) * 0.272, z) for a in range(-36, 217, 14)], 0.012, 'SteelGrayLight', 6, em='d')
                p.bloco(x + 0.26, y + 0.36, z - 0.03, x + 0.3, y + 0.46, z + 0.03, acoEscuro, em='d')
        p.bloco(-0.76, 1.58, z - 0.055, 0.76, 1.66, z + 0.055, 'Hazard', 0.01)
    for x in (-0.71, 0.71):
        for a, c in ((-1.7, 0.0), (0.0, 1.7)): p.barra((x, 0.12, a), (x, 1.55, c), 0.022, 0.03, acoEscuro)
    for x, y, cor in ((-0.35, 0.505, 'PaintGreen'), (0.35, 0.505, 'PaintGreen'), (-0.35, 1.245, 'PaintGreen'), (0.35, 1.245, 'PlasterOchre')): torpedo(p, x, y, -2.6, 2.6, 0.26, cor, 'HullRed' if cor == 'PaintGreen' else 'JumpOrange')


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


@refaz('nav_periscopio', 1.00, 0.92, 2.60, 'periscópio de ataque com ocular, punhos, mostradores e anel de içar; vai do piso ao teto de 2,6 m', solido=[(-0.18, 0, -0.18, 0.18, 2.6, 0.18)], centra='')
def navPeriscopio(p, rng, i):
    p.torno([(0.46, 0), (0.46, 0.03), (0.42, 0.045), (0.34, 0.05), (0.33, 0.08), (0.2, 0.09)], acoEscuro, 28)
    for q in range(10): p.torno([(0.022, 0.035), (0.022, 0.065), (0.012, 0.07)], acoClaro, 6, (math.cos(math.tau * q / 10) * 0.38, 0, math.sin(math.tau * q / 10) * 0.38), em='d', liso=False)
    p.torno([(0.2, 0.08), (0.2, 0.17), (0.17, 0.2), (0.13, 0.21), (0.13, 1.12)], acoClaro, 22)
    for y in (0.5, 0.82): p.torno([(0.13, y), (0.14, y + 0.008), (0.14, y + 0.03), (0.13, y + 0.038)], 'Brass', 22, tampas=(False, False))
    p.torno([(0.13, 1.1), (0.2, 1.13), (0.225, 1.17), (0.225, 1.7), (0.21, 1.75), (0.15, 1.79), (0.12, 1.8)], aco, 24)
    for y in (1.2, 1.68): p.torno([(0.2255, y - 0.015), (0.234, y - 0.01), (0.234, y + 0.01), (0.2255, y + 0.015)], acoEscuro, 24, tampas=(False, False), em='d')
    p.torno([(0.12, 1.78), (0.12, 2.32)], acoClaro, 22)
    p.torno([(0.13, 2.26), (0.24, 2.3), (0.3, 2.34), (0.3, 2.5), (0.34, 2.52), (0.34, 2.6)], 'Hazard', 26)
    for s in (-1, 1): p.cano([(s * 0.2, 1.72, -0.06), (s * 0.2, 2.34, -0.06)], 0.018, acoClaro, 10)
    chapaR(p, 0, 1.53, 0.17, 0.3, 0.1, 0.26, 0.05, acoEscuro, 0.015, 3, eixo='z')
    for x in (-0.052, 0.052):
        p.torno([(0.034, 0.26), (0.034, 0.31), (0.04, 0.315), (0.046, 0.35), (0.048, 0.375), (0.034, 0.375), (0.028, 0.35)], 'Rubber', 16, (x, 1.55, 0), 'z')
        p.torno([(0.03, 0.345), (0.01, 0.352)], 'VisorShine', 14, (x, 1.55, 0), 'z')
    p.cano([(-0.12, 1.61, 0.25), (-0.1, 1.64, 0.35), (0, 1.645, 0.385), (0.1, 1.64, 0.35), (0.12, 1.61, 0.25)], 0.017, 'Rubber', 10)
    for s in (-1, 1):
        p.torno([(0.05, s * 0.2), (0.05, s * 0.245), (0.035, s * 0.255), (0.03, s * 0.3)], acoEscuro, 14, (0, 1.3, 0), 'x')
        p.cano([(s * 0.29, 1.3, 0), (s * 0.34, 1.295, 0.015), (s * 0.48, 1.29, 0.03)], [0.03, 0.034, 0.031], 'Rubber', 12)
        for q in range(4): p.torno([(0.0345, s * (0.355 + q * 0.03)), (0.0385, s * (0.361 + q * 0.03)), (0.0345, s * (0.367 + q * 0.03))], 'Rubber', 12, (0, 1.293, 0.022), 'x', (False, False), em='d')
        p.torno([(0.02, s * 0.475), (0.036, s * 0.482), (0.03, s * 0.5)], acoClaro, 12, (0, 1.29, 0.03), 'x')
        with p.frame(0, 0, 0, s * 52): manometro(p, 0, 1.52, 0.222, 0.05, s * 40, 'EyeWhite', 'Brass')
    chapaR(p, 0, 1.3, 0.2, 0.2, 0.035, 0.1, 0.012, 'Brass', 0.004, 2, eixo='z', liso=False)
    p.texto('N. 7', (0, 1.3, 0.2375), 0.045, 'RootDark', em='d', largura=0.14)
    argolaCano(p, (0, 1.17, 0), 0.245, 0.012, 'Brass', 'y', 24, 6)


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


@refaz('nav_motor', 1.22, 3.76, 1.70, 'motor diesel de submarino em linha com escape, bicos, correias, volante e painel; comprido em z', fora=False)
def navMotor(p, rng, i):
    cor, escura = 'TrinitMid', 'TrinitDark'
    for s in (-1, 1): p.bloco(s * 0.5 - 0.08, 0, -1.86, s * 0.5 + 0.08, 0.16, 1.7, acoEscuro, 0.012)
    for z in (-1.7, -0.6, 0.5, 1.5): p.bloco(-0.44, 0.02, z - 0.07, 0.44, 0.14, z + 0.07, acoEscuro)
    p.prisma([(-0.52, 0.15), (0.52, 0.15), (0.52, 0.24), (0.44, 0.27), (0.44, 0.3), (-0.44, 0.3), (-0.44, 0.27), (-0.52, 0.24)], 'z', -1.72, 1.52, cor, encolhe=0.012)
    p.prisma([(-0.44, 0.29), (0.44, 0.29), (0.46, 0.5), (0.4, 0.84), (0.36, 1.06), (-0.36, 1.06), (-0.4, 0.84), (-0.46, 0.5)], 'z', -1.68, 1.48, cor, encolhe=0.015)
    for q in range(8):
        z = -1.48 + q * 0.4
        chapaR(p, 0, 1.05, z, 0.66, 0.24, 0.35, 0.05, cor, 0.015, 2)
        chapaR(p, 0, 1.285, z, 0.5, 0.12, 0.29, 0.06, escura, 0.02, 2)
        for s in (-1, 1):
            p.torno([(0.02, 1.39), (0.02, 1.415), (0.012, 1.425)], acoClaro, 8, (s * 0.15, 0, z), em='d')
            paraf(p, s * 0.29, 1.29, z - 0.13, 0.018, acoClaro, 'y')
            paraf(p, s * 0.29, 1.29, z + 0.13, 0.018, acoClaro, 'y')
        p.torno([(0.035, 1.4), (0.035, 1.44), (0.022, 1.46), (0.022, 1.5)], 'Brass', 10, (0, 0, z))
        p.cano([(0, 1.48, z), (-0.06, 1.55, z), (-0.2, 1.53, z), (-0.36, 1.2, z + 0.03), (-0.44, 0.98, z + 0.05)], 0.01, 'CopperWorn', 6, 0.04)
        p.cano([(0.3, 1.18, z), (0.44, 1.2, z), (0.5, 1.32, z), (0.5, 1.44, z)], [0.055, 0.055, 0.052, 0.05], 'CopperWorn', 12, 0.08)
        p.torno([(0.08, 0.325), (0.08, 0.35)], acoEscuro, 12, (0, 1.18, z), 'x')
        for s in (-1, 1):
            with p.frame(s * 0.45, 0.6, z, 90 * s, 0): 
                chapaR(p, 0, 0, -0.02, 0.3, 0.035, 0.36, 0.05, escura, 0.008, 2, eixo='z')
                p.torno([(0.05, 0.01), (0.05, 0.022), (0.022, 0.026), (0.022, 0.045)], acoClaro, 8, (0, 0, 0), 'z')
                p.barra((-0.045, 0, 0.04), (0.045, 0, 0.04), 0.016, 0.014, acoClaro, em='d')
                parafs(p, quatro(0, 0, 0.015, 0.12, 0.15), 0.013, acoClaro)
    p.torno([(0.05, -1.74), (0.11, -1.7), (0.12, -1.6), (0.12, 1.44), (0.11, 1.5), (0.06, 1.52)], 'Rust', 18, (0.5, 1.56, 0), 'z')
    for z in (-1.08, -0.28, 0.52, 1.2): p.torno([(0.12, z - 0.03), (0.134, z - 0.024), (0.134, z + 0.024), (0.12, z + 0.03)], acoEscuro, 18, (0.5, 1.56, 0), 'z', (False, False))
    p.torno([(0.045, -1.6), (0.045, 1.42)], 'Brass', 12, (-0.46, 0.96, 0), 'z')
    for q in range(8): p.bloco(-0.53, 0.88, -1.48 + q * 0.4 - 0.01, -0.4, 1.02, -1.48 + q * 0.4 + 0.1, acoClaro, 0.012)
    p.cano([(-0.36, 0.45, -1.66), (-0.36, 0.45, -1.8), (-0.36, 0.9, -1.8), (-0.36, 1.12, -1.66)], 0.04, 'CopperWorn', 12, 0.1)
    p.torno([(0.4, 1.48), (0.44, 1.5), (0.44, 1.56), (0.52, 1.57), (0.53, 1.6), (0.53, 1.72), (0.52, 1.75), (0.44, 1.75), (0.42, 1.7), (0.16, 1.68), (0.14, 1.78), (0.09, 1.8), (0.09, 1.86)], acoClaro, 30, (0, 0.72, 0), 'z')
    for q in range(6):
        a = math.tau * q / 6
        p.torno([(0.055, 1.685), (0.055, 1.692)], acoEscuro, 12, (math.cos(a) * 0.29, 0.72 + math.sin(a) * 0.29, 0), 'z', em='d')
    p.bloco(-0.36, 1.04, -1.87, 0.36, 1.68, -1.79, escura, 0.012)
    for s in (-1, 1): p.bloco(s * 0.28 - 0.025, 0.28, -1.82, s * 0.28 + 0.025, 1.1, -1.78, acoEscuro)
    p.bloco(-0.3, 1.0, -1.8, 0.3, 1.1, -1.6, acoEscuro)
    with p.frame(0, 0, -1.87, 180):
        for k in range(3): manometro(p, -0.22 + k * 0.22, 1.5, 0.0, 0.082, -50 + k * 55, 'EyeWhite', 'Brass')
        for k in range(5): p.torno([(0.018, 0), (0.018, 0.012), (0.01, 0.02)], ('LightBladeGreen', 'HotSpark', 'LightBladeRed', 'EyeWhite', 'EyeWhite')[k], 10, (-0.2 + k * 0.1, 1.31, 0), 'z', em='g' if k < 3 else 'd')
        chapaR(p, 0, 1.17, -0.002, 0.44, 0.01, 0.1, 0.01, 'Brass', 0.002, 1, eixo='z', liso=False)
        p.texto('MOTOR 1', (0, 1.17, 0.0105), 0.055, 'RootDark', em='d', largura=0.3)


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


@refaz('nav_obuses', 2.11, 0.64, 2.01, 'prateleira de obuses em pé com trava e placa; encostar', frente=0.6, variantes=2)
def navObuses(p, rng, i):
    for x in (-1.0, 1.0):
        for z in (-0.27, 0.27):
            p.bloco(x - 0.035, 0.015, z - 0.035, x + 0.035, 1.96, z + 0.035, 'Hazard', 0.007)
            p.bloco(x - 0.055, 0, z - 0.05, x + 0.055, 0.018, z + 0.05, acoEscuro)
        for y in (0.5, 1.5): p.bloco(x - 0.015, y, -0.25, x + 0.015, y + 0.05, 0.25, 'Hazard')
    p.barra((-0.98, 0.15, -0.29), (0.98, 1.9, -0.29), 0.035, 0.008, acoEscuro)
    p.barra((0.98, 0.15, -0.3), (-0.98, 1.9, -0.3), 0.035, 0.008, acoEscuro)
    ponta, faixa = (('TrinitMid', 'Hazard'), ('LeadGray', 'HullRed'))[i]
    for y in (0.1, 1.05):
        p.bloco(-0.99, y, -0.3, 0.99, y + 0.02, 0.3, acoEscuro)
        for z in (-0.3, 0.3): p.bloco(-0.99, y - 0.02, z - 0.008, 0.99, y + 0.06, z + 0.008, acoEscuro)
        p.bloco(-0.99, y + 0.33, 0.278, 0.99, y + 0.375, 0.302, acoClaro)
        for q in range(7): p.bloco(-0.96 + q * 0.32 - 0.008, y + 0.32, 0.272, -0.96 + q * 0.32 + 0.008, y + 0.385, 0.312, acoEscuro, em='d')
        p.torno([(0.014, 0.0), (0.014, 0.05), (0.03, 0.052), (0.03, 0.07)], 'Red', 10, (0.985, y + 0.352, 0.29), 'x', em='d')
        for q in range(6):
            for z in (-0.13, 0.135):
                if z < 0 and q % 2 or rng.random() < 0.1: continue
                x = -0.8 + q * 0.32
                c = (x, y + 0.02, z)
                p.torno([(0.104, 0), (0.104, 0.02), (0.095, 0.028), (0.096, 0.32), (0.082, 0.39)], 'Brass', 9, c)
                p.torno([(0.0835, 0.385), (0.0815, 0.5), (0.066, 0.62), (0.034, 0.74)], ponta, 9, c, tampas=(False, True))
                p.torno([(0.086, 0.445), (0.0855, 0.475)], faixa, 9, c, tampas=(False, False), em='d')
                p.torno([(0.034, 0.735), (0.03, 0.77), (0.008, 0.805)], 'Brass', 7, c, tampas=(False, True))
    p.bloco(-1.0, 1.9, 0.25, 1.0, 1.96, 0.28, 'Hazard')
    p.bloco(-1.0, 1.9, -0.28, 1.0, 1.96, -0.25, 'Hazard')
    chapaR(p, 0, 1.93, 0.278, 0.66, 0.012, 0.15, 0.015, 'EyeWhite', 0.003, 2, eixo='z', liso=False)
    p.texto('EXPLOSIVO', (0, 1.93, 0.293), 0.075, 'Red', em='d', largura=0.48)


@refaz('nav_mina', 1.20, 1.13, 1.46, 'mina naval de chifres no berço de madeira', fora=True)
def navMina(p, rng, i):
    for s in (-1, 1):
        p.bloco(-0.6, 0, s * 0.43 - 0.065, 0.6, 0.14, s * 0.43 + 0.065, 'WoodDark', 0.012)
        for x in (-0.42, 0.42): p.prisma([(x - 0.1, 0.13), (x + 0.1, 0.13), (x + 0.1 if x > 0 else x - 0.02, 0.42), (x + 0.02 if x > 0 else x - 0.1, 0.42)], 'z', s * 0.43 - 0.05, s * 0.43 + 0.05, 'WoodLight')
        p.bloco(s * 0.42 - 0.07, 0.14, -0.56, s * 0.42 + 0.07, 0.25, 0.56, 'WoodDark', 0.012)
        for x in (-0.42, 0.42): paraf(p, x, 0.09, s * 0.495, 0.018, acoClaro, 'z', s)
    for s in (-1, 1): p.prisma([(-0.39, 0.12), (0.39, 0.12), (0.39, 0.42), (0.22, 0.31), (0, 0.27), (-0.22, 0.31), (-0.39, 0.42)], 'x', s * 0.24 - 0.04, s * 0.24 + 0.04, 'WoodLight')
    c = Vector((0, 0.78, 0))
    R = 0.53
    p.torno([(max(0.004, R * math.sin(math.pi * q / 16)), -R * math.cos(math.pi * q / 16)) for q in range(17)], acoEscuro, 28, tuple(c))
    p.torno([(R - 0.006, -0.05), (R + 0.03, -0.045), (R + 0.036, -0.03), (R + 0.036, 0.03), (R + 0.03, 0.045), (R - 0.006, 0.05)], 'Rust', 28, tuple(c), tampas=(False, False))
    for q in range(16):
        a = math.tau * q / 16
        for s in (-1, 1): p.torno([(0.016, s * 0.043), (0.014, s * 0.062)], aco, 6, (math.cos(a) * (R + 0.017), c.y, math.sin(a) * (R + 0.017)), em='d', liso=False)
    for y in (-0.32, 0.32): p.torno([(math.sqrt(R * R - y * y) - 0.004, y - 0.012), (math.sqrt(R * R - y * y) + 0.007, y), (math.sqrt(R * R - y * y) - 0.004, y + 0.012)], aco, 28, tuple(c), tampas=(False, False), em='d')
    dirs = [Vector((0, 1, 0))] + [Vector((math.cos(math.tau * q / 5) * 0.78, 0.63, math.sin(math.tau * q / 5) * 0.78)).normalized() for q in range(5)] + [Vector((math.cos(math.tau * (q + 0.5) / 5) * 0.9, -0.42, math.sin(math.tau * (q + 0.5) / 5) * 0.9)).normalized() for q in range(5)]
    for q, d in enumerate(dirs):
        if not q:
            p.torno([(0.13, R - 0.03), (0.13, R + 0.02), (0.1, R + 0.03), (0.1, R + 0.06), (0.04, R + 0.075)], 'Brass', 16, tuple(c))
            argolaCano(p, (0, c.y + R + 0.095, 0), 0.035, 0.011, aco, 'z', 12, 6)
            continue
        p.cano([c + d * (R - 0.02), c + d * (R + 0.015), c + d * (R + 0.02)], [0.085, 0.08, 0.05], aco, 14)
        p.cano([c + d * (R + 0.01), c + d * (R + 0.04), c + d * (R + 0.1), c + d * (R + 0.125), c + d * (R + 0.135)] if q < 6 else [c + d * (R + 0.01), c + d * (R + 0.03), c + d * (R + 0.06), c + d * (R + 0.075), c + d * (R + 0.08)], [0.042, 0.036, 0.034, 0.026, 0.01], 'Brass', 12)


@refaz('nav_antiaereo', 2.35, 4.17, 2.18, 'canhão antiaéreo duplo com escudo, volantes, mira, assento e pentes; canos em +z', fora=True, solido=[(-1.05, 0, -1.05, 1.05, 0.3, 1.05), (-0.75, 0.3, -0.9, 0.75, 1.7, 0.7)], pegada=(-1.2, 0, -1.2, 1.2, 2.2, 2.1), centra='')
def navAntiaereo(p, rng, i):
    p.torno([(1.18, 0), (1.18, 0.12), (1.14, 0.16), (1.02, 0.2), (1.02, 0.28), (0.98, 0.3)], 'ConcreteDark', 32)
    p.torno([(0.86, 0.295), (0.86, 0.33), (0.72, 0.34), (0.7, 0.4), (0.42, 0.43), (0.36, 0.5), (0.34, 0.72), (0.4, 0.75), (0.4, 0.8)], aco, 28)
    for q in range(16): p.torno([(0.024, 0.325), (0.024, 0.355), (0.012, 0.36), (0.012, 0.385)], acoClaro, 6, (math.cos(math.tau * q / 16) * 0.79, 0, math.sin(math.tau * q / 16) * 0.79), em='d', liso=False)
    p.bloco(-0.56, 0.78, -0.5, 0.56, 0.86, 0.42, aco, 0.015)
    for s in (-1, 1):
        p.prisma([(-0.46, 0.8), (0.4, 0.8), (0.36, 0.98), (0.17, 1.4), (0.08, 1.46), (-0.08, 1.46), (-0.17, 1.4), (-0.4, 0.98)], 'x', s * 0.46 - 0.035, s * 0.46 + 0.035, aco, encolhe=0.01)
        p.prisma([(-0.24, 0.92), (0.2, 0.92), (0.09, 1.16), (-0.09, 1.16)], 'x', s * 0.497 - 0.004, s * 0.497 + 0.004, acoEscuro, em='d')
        p.torno([(0.13, s * 0.4), (0.13, s * 0.52), (0.1, s * 0.54), (0.06, s * 0.545)], acoEscuro, 18, (0, 1.28, 0), 'x')
        for q in range(6): paraf(p, s * 0.54, 1.28 + math.cos(math.tau * q / 6) * 0.08, math.sin(math.tau * q / 6) * 0.08, 0.012, acoClaro, 'x', s)
        p.torno([(0.022, s * 0.52), (0.022, s * 0.72)], acoClaro, 8, (0, 1.0, -0.22), 'x')
        argolaCano(p, (s * 0.7, 1.0, -0.22), 0.14, 0.014, acoEscuro, 'x', 18, 6)
        for a in (0, 60, 120): p.cano([(s * 0.7, 1.0 + math.cos(math.radians(a)) * 0.14, -0.22 + math.sin(math.radians(a)) * 0.14), (s * 0.7, 1.0 - math.cos(math.radians(a)) * 0.14, -0.22 - math.sin(math.radians(a)) * 0.14)], 0.009, acoEscuro, 6)
        p.cano([(s * 0.7, 1.12, -0.22), (s * 0.78, 1.12, -0.22)], 0.016, 'Rubber', 8)
    p.torno([(0.09, -0.44), (0.09, 0.44)], acoEscuro, 14, (0, 1.28, 0), 'x')
    with p.frame(0, 1.28, 0, 0, -22):
        p.bloco(-0.32, -0.17, -0.4, 0.32, -0.12, 0.42, aco, 0.01)
        for s in (-1, 1):
            x = s * 0.2
            p.bloco(x - 0.1, -0.13, -0.72, x + 0.1, 0.1, 0.52, acoEscuro, 0.018)
            p.prisma([(-0.5, 0.09), (0.36, 0.09), (0.28, 0.145), (-0.42, 0.145)], 'x', x - 0.08, x + 0.08, acoEscuro)
            p.torno([(0.06, -0.72), (0.07, -0.74), (0.07, -0.79), (0.04, -0.8)], 'Rubber', 12, (x, -0.01, 0), 'z')
            p.torno([(0.08, 0.5), (0.085, 0.53), (0.085, 0.6), (0.072, 0.62), (0.072, 0.98), (0.06, 1.0)], aco, 16, (x, -0.01, 0), 'z')
            for q in range(8): p.torno([(0.0725, 0.64 + q * 0.042), (0.083, 0.65 + q * 0.042), (0.083, 0.664 + q * 0.042), (0.0725, 0.674 + q * 0.042)], aco, 14, (x, -0.01, 0), 'z', (False, False), em='d')
            p.torno([(0.044, 0.98), (0.034, 2.0)], acoEscuro, 14, (x, -0.01, 0), 'z')
            p.torno([(0.036, 1.98), (0.05, 2.0), (0.052, 2.06), (0.08, 2.2), (0.08, 2.21), (0.05, 2.09), (0.022, 2.06)], acoEscuro, 16, (x, -0.01, 0), 'z')
            for q in range(4): p.bloco(x - 0.05, 0.12 + 0.0 * q, -0.34 + q * 0.085, x + 0.05, 0.4 - q * 0.018, -0.268 + q * 0.085, 'OliveDark', 0.006)
            for q in range(4): p.torno([(0.02, 0.0), (0.02, 0.05), (0.006, 0.085)], 'Brass', 8, (x, 0.392 - q * 0.018, -0.304 + q * 0.085), em='d')
            p.bloco(ordena(s * 0.29, s * 0.34)[0], 0.0, -0.2, ordena(s * 0.29, s * 0.34)[1], 0.03, -0.1, acoClaro, 0.0, em='d')
        p.cano([(0.0, 0.0, 0.3), (0.0, 0.36, 0.3)], 0.013, acoClaro, 8)
        p.bloco(-0.12, -0.04, 0.27, 0.12, 0.01, 0.33, aco)
        for r in (0.05, 0.11): argolaCano(p, (0, 0.47, 0.3), r, 0.006, acoClaro, 'z', 18, 5)
        for a in (0, 90): p.cano([(math.cos(math.radians(a)) * 0.11, 0.47 + math.sin(math.radians(a)) * 0.11, 0.3), (-math.cos(math.radians(a)) * 0.11, 0.47 - math.sin(math.radians(a)) * 0.11, 0.3)], 0.004, acoClaro, 5)
    for s in (-1, 1):
        chapa = [(0.4, 0.8), (1.02, 0.8), (1.04, 1.62), (0.9, 1.98), (0.66, 2.04), (0.4, 1.96)]
        p.aneis([[(s * x * e + (s * 0.7 * (1 - e)), y * e + 1.4 * (1 - e), 0.52 - (x - 0.4) * 0.24 + d) for x, y in chapa] for e, d in ((0.985, -0.018), (1, -0.008), (1, 0.008), (0.985, 0.018))], aco)
        for x, y in ((0.5, 0.9), (0.92, 0.9), (0.94, 1.55), (0.82, 1.88), (0.5, 1.86)): paraf(p, s * x, y, 0.538 - (x - 0.4) * 0.24, 0.018, acoClaro)
        p.barra((s * 0.5, 0.84, 0.36), (s * 0.8, 1.5, 0.42), 0.03, 0.03, acoEscuro)
    p.bloco(-0.42, 0.8, 0.49, 0.42, 1.0, 0.525, aco)
    p.cano([(0, 0.82, -0.45), (0, 0.74, -0.8), (0, 0.9, -0.94)], 0.034, aco, 10, 0.08)
    coxim(p, 0, 0.9, -0.94, 0.42, 0.075, 0.36, 'Leather', None, 0.09, 0.2)
    p.cano([(0, 0.9, -1.0), (0, 0.96, -1.16), (0, 1.12, -1.17)], 0.02, aco, 8, 0.05)
    with p.frame(0, 1.06, -1.16, 0, 82): coxim(p, 0, 0, -0.1, 0.4, 0.06, 0.24, 'Leather', None, 0.08, 0.2)
    for s in (-1, 1):
        p.cano([(s * 0.14, 0.82, -0.44), (s * 0.24, 0.5, -0.62), (s * 0.24, 0.48, -0.78)], 0.016, aco, 8, 0.06)
        p.bloco(s * 0.24 - 0.07, 0.47, -0.86, s * 0.24 + 0.07, 0.495, -0.66, acoEscuro, 0.006)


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


@refaz('nav_holofote_teto', 1.12, 0.98, 1.90, 'holofote de vigia em pedestal com garfo, aletas, vidro e volante; aponta para +z', fora=True, luz=(0, 1.35, 0.7), brilho=('Flash', 16.0, 3.0))
def navHolofoteTeto(p, rng, i):
    p.torno([(0.42, 0), (0.42, 0.04), (0.38, 0.06), (0.24, 0.08), (0.15, 0.13), (0.12, 0.2), (0.12, 0.62), (0.17, 0.66), (0.19, 0.7), (0.19, 0.76)], acoEscuro, 24)
    for q in range(8): p.torno([(0.024, 0.04), (0.024, 0.07), (0.012, 0.085)], acoClaro, 6, (math.cos(math.tau * q / 8) * 0.34, 0, math.sin(math.tau * q / 8) * 0.34), em='d', liso=False)
    for g in range(4):
        with p.frame(0, 0, 0, g * 90 + 45): p.prisma([(0.1, 0.07), (0.3, 0.07), (0.1, 0.36)], 'x', -0.012, 0.012, acoEscuro)
    p.cano([(-0.52, 1.42, 0), (-0.52, 0.8, 0), (0.52, 0.8, 0), (0.52, 1.42, 0)], 0.04, acoEscuro, 12, 0.16)
    for s in (-1, 1):
        p.torno([(0.075, s * 0.44), (0.075, s * 0.55), (0.05, s * 0.558)], acoEscuro, 16, (0, 1.4, 0), 'x')
    c = (0, 1.4, 0)
    p.torno([(0.1, -0.44), (0.24, -0.42), (0.36, -0.34), (0.44, -0.2), (0.46, -0.05), (0.46, 0.36)], aco, 28, c, 'z', (True, False))
    p.torno([(0.455, 0.34), (0.49, 0.35), (0.49, 0.44), (0.47, 0.455), (0.435, 0.455), (0.43, 0.41)], acoEscuro, 28, c, 'z', (False, False))
    p.torno([(0.436, 0.405), (0.3, 0.425), (0.12, 0.435)], 'Flash', 28, c, 'z', em='g')
    for x in (-0.24, -0.08, 0.08, 0.24): p.bloco(x - 0.008, 1.4 - math.sqrt(0.44 ** 2 - x * x), 0.44, x + 0.008, 1.4 + math.sqrt(0.44 ** 2 - x * x), 0.458, acoEscuro)
    for q in range(7): p.bloco(-0.2, 1.4 + 0.436, -0.02 + q * 0.045, 0.2, 1.4 + 0.5 - 0.004 * abs(q - 3), -0.012 + q * 0.045, acoEscuro, em='d')
    p.cano([(-0.14, 1.36, -0.42), (-0.14, 1.36, -0.5), (0.14, 1.36, -0.5), (0.14, 1.36, -0.42)], 0.014, 'Rubber', 8, 0.03)
    argolaCano(p, (0.16, 0.7, 0.24), 0.07, 0.01, 'HullRed', 'z', 14, 6)
    p.cano([(0.13, 0.7, 0.05), (0.16, 0.7, 0.24)], 0.012, acoClaro, 8)
    p.barra((0.09, 0.7, 0.24), (0.23, 0.7, 0.24), 0.01, 0.01, 'HullRed')
    p.cano([(0.0, 1.2, -0.38), (0.03, 0.95, -0.34), (0.04, 0.72, -0.17)], 0.014, 'Rubber', 8, 0.08)


@refaz('nav_calha', 1.30, 0.28, 0.17, 'calha de luz de teto com dois tubos, refletor e grade de arame', onde='teto', solido=None, luz=(0, -1.0, 0))
def navCalha(p, rng, i):
    for x in (-0.42, 0.42): p.bloco(x - 0.05, -0.02, -0.075, x + 0.05, 0, 0.075, acoClaro, 0.006)
    p.prisma([(-0.062, -0.078), (-0.062, -0.032), (-0.046, -0.016), (0.046, -0.016), (0.062, -0.032), (0.062, -0.078)], 'x', -0.612, 0.612, aco)
    for s in (-1, 1): p.prisma([(s * 0.052, -0.07), (s * 0.134, -0.104), (s * 0.138, -0.098), (s * 0.058, -0.052)], 'x', -0.61, 0.61, lambda a, q: 'EyeWhite' if q == 0 else acoEscuro)
    for s in (-1, 1):
        p.prisma([(-0.05, -0.012), (0.05, -0.012), (0.139, -0.09), (0.139, -0.112), (-0.139, -0.112), (-0.139, -0.09)], 'x', s * 0.606, s * 0.638, acoEscuro, encolhe=0.004)
        for z in (-0.055, 0.055): p.torno([(0.022, s * 0.612), (0.022, s * 0.585), (0.018, s * 0.58)], 'EyeWhite', 8, (0, -0.098, z), 'x')
        paraf(p, s * 0.638, -0.055, 0, 0.012, acoClaro, 'x', s)
    for z in (-0.055, 0.055): p.torno([(0.0165, -0.585), (0.0165, 0.585)], 'LabWhite', 8, (0, -0.098, z), 'x', em='g')
    for x in (-0.45, -0.15, 0.15, 0.45): p.cano([(x, -0.1, -0.134), (x, -0.15, -0.118), (x, -0.164, -0.07), (x, -0.164, 0.07), (x, -0.15, 0.118), (x, -0.1, 0.134)], 0.005, acoClaro, 4, em='d')
    for z in (-0.085, 0.0, 0.085): p.cano([(-0.625, -0.108, z), (-0.6, -0.162, z), (0.6, -0.162, z), (0.625, -0.108, z)], 0.005, acoClaro, 4, em='d')


@refaz('nav_luz_vermelha', 0.22, 0.18, 0.29, 'tartaruga vermelha de combate com aro e grade; base a 2 m', onde='parede', solido=None, luz=(0, 0.14, 0.4), brilho=('NadirRed', 6.0, 1.7))
def navLuzVermelha(p, rng, i):
    y = 0.145
    forma = lambda w, h, z: [(a, y + c, z) for a, c, _ in oval(w, h, 0, 16)]
    p.aneis([forma(0.21, 0.28, 0), forma(0.216, 0.286, 0.006), forma(0.216, 0.286, 0.026), forma(0.19, 0.258, 0.034), forma(0.176, 0.244, 0.056), forma(0.166, 0.234, 0.064), forma(0.146, 0.214, 0.062)], acoEscuro, liso=True)
    p.aneis([forma(0.15, 0.218, 0.055), forma(0.146, 0.212, 0.1), forma(0.12, 0.18, 0.138), forma(0.06, 0.1, 0.158)], 'NadirRed', liso=True, em='g')
    p.cano(forma(0.172, 0.24, 0.105), 0.005, acoClaro, 5, fechado=True)
    for x in (-0.04, 0.04): p.cano([(x, y - 0.112, 0.06), (x, y - 0.11, 0.115), (x, y - 0.07, 0.168), (x, y + 0.07, 0.168), (x, y + 0.11, 0.115), (x, y + 0.112, 0.06)], 0.006, acoClaro, 5)
    for v in (-0.045, 0.045): p.cano([(-0.082, y + v, 0.06), (-0.08, y + v, 0.115), (-0.045, y + v, 0.172), (0.045, y + v, 0.172), (0.08, y + v, 0.115), (0.082, y + v, 0.06)], 0.006, acoClaro, 5)
    parafs(p, quatro(0, y, 0.028, 0.082, 0.112), 0.009, acoClaro)


@refaz('nav_luz_parede', 0.35, 0.26, 0.24, 'refletor de parede com forquilha, aletas e vidro; base a 2,3 m', onde='parede', solido=None, luz=(0, 0.0, 0.6), brilho=('PlasterCream', 9.0, 1.9), fora=True)
def navLuzParede(p, rng, i):
    chapaR(p, 0, 0.17, 0, 0.13, 0.014, 0.16, 0.015, acoEscuro, 0.004, 2, eixo='z')
    parafs(p, quatro(0, 0.17, 0.014, 0.05, 0.062), 0.009, 'MetalLight')
    p.bloco(-0.03, 0.14, 0.01, 0.03, 0.2, 0.04, aco, 0.006)
    p.cano([(-0.163, 0.14, 0.108), (-0.163, 0.17, 0.034), (0.163, 0.17, 0.034), (0.163, 0.14, 0.108)], 0.009, acoClaro, 6, 0.02)
    with p.frame(0, 0.14, 0.112, 0, 22):
        q4 = lambda w, h, z: [(a, c, z) for a, c in redondo(w, h, 0.02, 2)]
        p.aneis([q4(0.2, 0.13, -0.062), q4(0.225, 0.15, -0.05), q4(0.3, 0.205, 0.035), q4(0.31, 0.215, 0.045), q4(0.31, 0.215, 0.066), q4(0.285, 0.19, 0.07), q4(0.272, 0.178, 0.05)], acoEscuro, (True, False), liso=False)
        p.aneis([q4(0.275, 0.181, 0.048), q4(0.268, 0.174, 0.057)], 'Flash', em='g')
        for q in range(5): p.bloco(-0.082 + q * 0.041 - 0.004, -0.06, -0.09, -0.082 + q * 0.041 + 0.004, 0.06, -0.04, aco, em='d')
        p.prisma([(0.05, 0.106), (0.112, 0.092), (0.112, 0.098), (0.05, 0.113)], 'x', -0.155, 0.155, acoEscuro)
        for s in (-1, 1):
            p.torno([(0.02, s * 0.14), (0.02, s * 0.172)], acoClaro, 8, (0, 0, 0), 'x', em='d')
            for y in (-0.045, 0.045): p.cano([(-0.15 * s, y, 0.066), (-0.12 * s, y, 0.078), (0, y, 0.08)], 0.0035, 'MetalLight', 4, em='d')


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


@refaz('nav_beliche', 2.04, 0.81, 2.06, 'beliche militar de três andares com colchão, manta, travesseiro, escada e guarda; comprido em x, encoste o lado -z', frente=0.6, variantes=2)
def navBeliche(p, rng, i):
    manta, dobra_ = (('ClothNavy', 'ClothGray'), ('OliveDark', 'ClothKhaki'))[i]
    for x in (-0.985, 0.985):
        for z in (-0.37, 0.37):
            p.cano([(x, 0.02, z), (x, 2.03, z)], 0.023, acoEscuro, 10)
            p.torno([(0.024, 2.02), (0.027, 2.03), (0.02, 2.06)], 'Rubber', 10, (x, 0, z))
            p.torno([(0.034, 0), (0.034, 0.02), (0.026, 0.045)], 'Rubber', 10, (x, 0, z))
        for y in (0.62, 1.3, 1.96): p.cano([(x, y, -0.37), (x, y, 0.37)], 0.014, acoEscuro, 8)
    for k, y in enumerate((0.3, 0.98, 1.66)):
        for z in (-0.37, 0.37): p.bloco(-0.97, y, z - 0.014, 0.97, y + 0.055, z + 0.014, acoEscuro, 0.006)
        for x in (-0.975, 0.975): p.bloco(x - 0.014, y, -0.36, x + 0.014, y + 0.055, 0.36, acoEscuro)
        for q in range(9): p.bloco(-0.88 + q * 0.22 - 0.02, y + 0.018, -0.36, -0.88 + q * 0.22 + 0.02, y + 0.026, 0.36, acoClaro, em='d')
        chapaR(p, 0, y + 0.026, 0, 1.9, 0.12, 0.7, 0.06, 'EyeWhite', 0.03, 2)
        n = 9
        linhas = []
        for q in range(n + 1):
            x = -0.42 + 1.36 * q / n
            onda_ = lambda z: 0.004 * math.sin(x * 9 + z * 11 + k * 2)
            linhas.append([(x, y + 0.05, 0.366), (x, y + 0.12, 0.368), (x, y + 0.148 + onda_(0.3), 0.33), (x, y + 0.152 + onda_(0.1), 0.12), (x, y + 0.152 + onda_(-0.1), -0.12), (x, y + 0.148 + onda_(-0.3), -0.33), (x, y + 0.12, -0.362), (x, y + 0.06, -0.36)])
        p.folha(linhas, manta, 0.012)
        p.folha([[(x, a[1] + 0.006 * (1 if 1 < c < 6 else 0), a[2] + 0.005 * (1 if c < 2 else -1 if c > 5 else 0)) for c, a in enumerate(linhas[0])] for x in (-0.45, -0.36, -0.27)], 'EyeWhite', 0.01)
        p.almofada((-0.7, y + 0.185, 0.0), 0.32, 0.11, 0.54, 'EyeWhite', (rng.uniform(-3, 3), 0, 4), nx=4, nz=4)
        with p.frame(0.72, y + 0.156, 0.0, rng.uniform(-2, 2)):
            for d in range(2): chapaR(p, 0, d * 0.028, 0, 0.34 - d * 0.01, 0.03, 0.5 - d * 0.02, 0.03, dobra_, 0.009, 2)
        if k: p.cano([(-0.62, y + 0.03, 0.375), (-0.62, y + 0.3, 0.38), (0.1, y + 0.3, 0.38), (0.1, y + 0.03, 0.375)], 0.011, acoClaro, 8, 0.05)
        etiqueta(p, -0.8, y + 0.028, 0.384, 0.09, 0.032)
    for x in (0.46, 0.8): p.cano([(x, 0.0, 0.39), (x, 1.76, 0.39), (x, 1.79, 0.37)], 0.012, acoClaro, 8)
    for q in range(6): p.cano([(0.46, 0.22 + q * 0.27, 0.39), (0.8, 0.22 + q * 0.27, 0.39)], 0.011, acoClaro, 8)


@refaz('nav_alvo', 0.80, 0.57, 1.99, 'alvo de tiro em silhueta, furado, no cavalete com lastro; frente em +z', fora=True, variantes=3)
def navAlvo(p, rng, i):
    for s in (-1, 1):
        p.barra((s * 0.36, 0.0, 0.24), (s * 0.36, 1.98, 0.0), 0.05, 0.065, 'WoodDark', 0.007)
        p.barra((s * 0.36, 0.0, -0.27), (s * 0.36, 1.2, 0.04), 0.045, 0.05, 'WoodDark', 0.006)
        p.barra((s * 0.36, 0.2, 0.2), (s * 0.36, 0.2, -0.22), 0.03, 0.06, 'PlankDark')
        paraf(p, s * 0.386, 1.12, 0.09, 0.016, acoClaro, 'x', s)
    for y, z in ((0.36, 0.196), (1.9, 0.01)): p.bloco(-0.36, y - 0.035, z - 0.035, 0.36, y + 0.035, z - 0.012, 'PlankDark')
    coxim(p, 0, 0.2, -0.02, 0.6, 0.12, 0.24, 'Canvas', None, 0.06, 0.4)
    p.bloco(-0.36, 0.17, -0.06, 0.36, 0.205, 0.0, 'PlankDark')
    with p.frame(0, 1.34, 0.085, 0, -6.9):
        chapaR(p, 0, 0, 0, 0.7, 0.022, 1.18, 0.012, 'LogEnd', 0.003, 1, eixo='z', liso=False)
        p.bloco(-0.32, -0.56, 0.021, 0.32, 0.56, 0.0255, 'Paper')
        meio = [(0.27, -0.52), (0.275, -0.1), (0.265, 0.1), (0.22, 0.19), (0.12, 0.235), (0.07, 0.26), (0.07, 0.3), (0.105, 0.34), (0.118, 0.41), (0.1, 0.475), (0.055, 0.515)]
        p.prisma(meio + [(-x, y) for x, y in meio[::-1]], 'z', 0.025, 0.0295, 'Rubber')
        for r in (0.21, 0.15, 0.09): p.torno([(r - 0.007, 0.0292), (r - 0.007, 0.0325), (r, 0.0325), (r, 0.0292)], 'EyeWhite', 26, (0, -0.06, 0), 'z', (False, False))
        p.torno([(0.035, 0.029), (0.035, 0.0325)], 'Red', 16, (0, -0.06, 0), 'z', (False, True))
        for q, t in enumerate(('8', '9')): p.texto(t, (0, -0.06 + 0.18 - q * 0.06, 0.0325), 0.032, 'EyeWhite', em='d')
        for q in range(5 + i * 4):
            a, d = rng.uniform(0, math.tau), abs(rng.gauss(0, 0.14)) + 0.015
            u, v = math.cos(a) * d, -0.06 + math.sin(a) * d
            p.torno([(0.0135, 0.032), (0.012, 0.0345)], 'LogEnd', 7, (u, v, 0), 'z', (False, True), em='d', liso=False)
            p.torno([(0.0075, 0.034), (0.006, 0.036)], 'CharLens', 7, (u, v, 0), 'z', (False, True), em='d', liso=False)
        parafs(p, [(x, y, 0.022) for x in (-0.335, 0.335) for y in (-0.5, 0.5)], 0.01, acoClaro)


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
