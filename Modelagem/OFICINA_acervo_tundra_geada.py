from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_mecanica import Casco, viga_curva, polia, correia, manopla, motor_eletrico
import OFICINA_acervo_forma as F

secos = ('Hay', 'DesertSandDark', 'KhakiLight', 'HayDark', 'DuneShadow')
tintas = ('TimberRed', 'BossReserved05', 'BlossomYellowDark', 'EyeWhite', 'TrinitDark')


def bacalhau(p, x, y, z, comp, cor, giro):
    c, s = math.cos(giro), math.sin(giro)
    linhas = []
    for h, l, e in ((0.05, 0.075, 0.012), (-0.03, 0.022, 0.018), (-comp * 0.62, 0.085, 0.04), (-comp, 0.05, 0.03)): linhas.append([(x + u * c - w * s, y + h, z + u * s + w * c) for u, w in ((l, 0), (0, e), (-l, 0), (0, -e))])
    p.aneis(linhas, cor, (True, True), True)


@fino('gd_secador', 4.68, 4.06, 5.30, 'secador grande de peixe em A, cheio de bacalhau; módulo de 4 m em z, passa-se por dentro', fora=True, centra='', variantes=2, solido=[(s * 2.2 - 0.12 if s > 0 else -2.32, 0, z - 0.1, s * 2.2 + 0.12 if s > 0 else -2.08, 0.9, z + 0.1) for s in (-1, 1) for z in (-1.85, 1.85)] + [(s * 1.8 - 0.14, 0.9, z - 0.1, s * 1.8 + 0.14, 1.9, z + 0.1) for s in (-1, 1) for z in (-1.85, 1.85)])
def secador(p, rng, i):
    lado = lambda y: 2.2 * (1 - y / 4.75)
    for z in (-1.85, 1.85):
        for s in (-1, 1):
            dz = s * 0.075
            p.cano([(s * lado(0.04), 0.04, z + dz), (s * lado(2.4), 2.4, z + dz), (-s * 0.18, 5.15, z + dz)], [0.095, 0.085, 0.06], 'DeadWood', 8)
        p.barra((-lado(2.2) - 0.12, 2.2, z), (lado(2.2) + 0.12, 2.2, z), 0.07, 0.11, 'WoodDark', 0.01)
        F.corda(p, (-0.09, 4.62, z - 0.12), (0.09, 4.7, z + 0.13), 0.03, 'Rope', 0, 4)
    for s in (-1, 1): p.barra((s * (lado(0.7) + 0.07), 0.7, -1.85), (s * (lado(3.2) + 0.07), 3.2, 1.85), 0.05, 0.08, 'DeadWood', 0.008)
    varas = [(s * (lado(y) - 0.06), y) for s in (-1, 1) for y in (2.38, 3.1, 3.82)] + [(0, 4.85)]
    for x, y in varas:
        p.cano([(x, y, -2.02), (x, y - 0.02, 0), (x, y, 2.02)], [0.035, 0.032, 0.035], 'BarkLight', 6)
        z = -1.7 + rng.uniform(0, 0.1)
        while z < 1.72:
            if rng.random() > (0.04 if i == 0 else 0.3): bacalhau(p, x + rng.uniform(-0.012, 0.012), y, z, rng.uniform(0.42, 0.6), rng.choice(secos), rng.uniform(-0.5, 0.5))
            z += rng.uniform(0.16, 0.22)


def cabecaDragao(p, y, z):
    pts = suaveFina([(0, y - 1.0, z - 0.62), (0, y - 0.3, z - 0.12), (0, y + 0.45, z + 0.06), (0, y + 1.05, z - 0.02), (0, y + 1.42, z + 0.16)], 4)
    F.pele(p, [(q, 0.1 + 0.05 * (1 - k / 16), 0.15 - 0.03 * k / 16) for k, q in enumerate(pts)], 'WoodLight', 12)
    F.pele(p, [((0, y + 1.38, z + 0.02), 0.1, 0.13, 0.12), ((0, y + 1.46, z + 0.2), 0.15, 0.15, 0.14), ((0, y + 1.44, z + 0.42), 0.12, 0.1, 0.05), ((0, y + 1.43, z + 0.66), 0.095, 0.085, 0.03), ((0, y + 1.45, z + 0.8), 0.06, 0.06, 0.02)], 'WoodLight', 12)
    F.pele(p, [((0, y + 1.3, z + 0.16), 0.1, 0.07, 0.07), ((0, y + 1.23, z + 0.42), 0.085, 0.035, 0.05), ((0, y + 1.22, z + 0.66), 0.05, 0.025, 0.035)], 'PlankDark', 10)
    F.lamina(p, [[(-0.045, y + 1.3, z + 0.3), (0.045, y + 1.3, z + 0.3)], [(-0.03, y + 1.3, z + 0.62), (0.03, y + 1.3, z + 0.62)], [(-0.008, y + 1.25, z + 0.76), (0.008, y + 1.25, z + 0.76)]], 'TimberRed')
    for s in (-1, 1):
        p.bola((s * 0.125, y + 1.52, z + 0.3), 0.034, 'AgedGold', 1)
        p.bola((s * 0.148, y + 1.52, z + 0.315), 0.017, 'Soot', 1)
        p.cano([(s * 0.1, y + 1.55, z + 0.1), (s * 0.15, y + 1.72, z - 0.05), (s * 0.12, y + 1.84, z - 0.22)], [0.04, 0.03, 0.006], 'AgedGold', 7)
        for q in range(5): p.cano([(s * 0.075, y + 1.385, z + 0.38 + q * 0.08), (s * 0.073, y + 1.325, z + 0.39 + q * 0.08)], [0.014, 0.002], 'EyeWhite', 5)
    for q in range(9):
        a, b = pts[4 + q], pts[5 + q]
        t = (Vector(b) - Vector(a)).normalized()
        n = Vector((0, t.z, -t.y))
        c = Vector(a) + n * 0.12
        p.aneis([[c + Vector((u, 0, 0)) + t * v for u, v in ((-0.02, -0.055), (0.02, -0.055), (0.02, 0.055), (-0.02, 0.055))], [c + n * 0.13 + Vector((u, 0, 0)) - t * 0.05 for u in (-0.004, 0.004, 0.004, -0.004)]], 'AgedGold')


@fino('gd_barco_viking', 5.00, 16.60, 5.05, 'navio de dragão em restauro no berço, tábuas novas e velhas; proa em +z', centra='', solido=[(-1.5, 0.3, -4.6, 1.5, 2.2, 4.6), (-0.95, 0.4, -6.9, 0.95, 2.6, -4.6), (-0.95, 0.4, 4.6, 0.95, 2.6, 6.9), (-0.3, 1.2, 6.9, 0.3, 4.4, 8.0), (-0.3, 1.2, -8.0, 0.3, 3.9, -6.9), (-1.9, 0, 3.3, 1.9, 0.6, 3.7), (-1.9, 0, -3.7, 1.9, 0.6, -3.3), (-1.9, 0, -0.2, 1.9, 0.6, 0.2)])
def barcoViking(p, rng, i):
    c = Casco(14.6, 3.3, 1.45, popa=0.9, bico=1.25, lanca=0.75, pe=0.6, duplo=True, alca=1.25, corte=0.6)
    with p.frame(0, 0.46, 0):
        tons = ('PlankDark', 'WoodDark', 'PlankDark', 'LogLight', 'PlankDark', 'WoodDark', 'LogLight', 'PlankDark', 'TimberRed')
        c.monta(p, lambda j: tons[j], 0.34, 24, 9, 0.022, 0.05, 'WoodLight', 'WoodDark')
        c.roda_proa(p, 'WoodDark', 0.13, 0.2, sobe=0.1)
        c.verdugo(p, 'WoodLight', 0.07, 0.07, 1.0, 0.03, 0.97, 24)
        c.cavernas(p, [0.12 + 0.76 * q / 12 for q in range(13)], 0.34, 'WoodLight', 0.06)
        c.tabuado(p, 0.5, 7, ('PlankLight', 'WoodLight', 'LogLight'), 0.14, 0.62, m=8)
        for z in (-4.4, -2.9, 2.6, 4.2): c.banco(p, z, 1.02, 0.26, 'LogLight')
        p.bloco(-0.32, 0.4, -0.75, 0.32, 0.72, 0.75, 'WoodDark', 0.03)
        p.cano([(0, 0.5, 0), (0, 3.7, 0)], [0.13, 0.11], 'LogLight', 12)
        p.torno([(0.14, 3.6), (0.15, 3.63), (0.15, 3.73), (0.12, 3.76)], 'MetalDark', 12)
        for s in (-1, 1):
            for q in range(6 if s > 0 else 3):
                t = 0.27 + 0.075 * q
                e = c.ponto(t, 0.9, s, 0.05)
                cor, outra = ((('TimberRed', 'BlossomYellowDark'), ('BossReserved05', 'EyeWhite'), ('EyeWhite', 'TimberRed'))[q % 3])
                giro = 90 * s
                with p.frame(e.x, e.y + 0.05, e.z, giro, 8):
                    p.torno([(0.33, 0.0), (0.345, 0.012), (0.33, 0.03), (0.17, 0.065), (0.09, 0.075)], cor, 18, eixo='z')
                    p.torno([(0.09, 0.07), (0.085, 0.1), (0.05, 0.13), (0.01, 0.14)], 'SteelGrayLight', 12, eixo='z')
                    for k in range(4):
                        a = math.tau * k / 4 + 0.4
                        F.lamina(p, [[(math.cos(a - w) * r, math.sin(a - w) * r, 0.036 + (0.33 - r) * 0.22), (math.cos(a + w) * r, math.sin(a + w) * r, 0.036 + (0.33 - r) * 0.22)] for r, w in ((0.31, 0.3), (0.12, 0.32))], outra)
                    p.torno([(0.3, 0.026), (0.348, 0.018), (0.348, 0.034), (0.3, 0.042)], 'MetalDark', 18, eixo='z')
        e = c.ponto(0.1, 0.95, -1, 0.07)
        p.cano([(e.x - 0.02, e.y + 0.75, e.z), (e.x - 0.06, 0.55, e.z - 0.35)], [0.05, 0.06], 'LogLight', 8)
        laminaFina(p, [(-0.16, -0.75), (0.13, -0.75), (0.17, -0.35), (0.07, 0.25), (-0.07, 0.25), (-0.18, -0.35)], 0.05, 'LogLight', lambda u, v, t: (e.x - 0.1 + t, 0.62 + v * 0.7, e.z - 0.34 + u), 0.012)
        cabecaDragao(p, c.borda(1) + 0.0, c.z(1, c.borda(1)))
        y, z = c.borda(0), c.z(0, c.borda(0))
        rabo = [(0, y - 0.7, z + 0.4), (0, y - 0.1, z + 0.02), (0, y + 0.55, z - 0.12)] + [(0, y + 0.95 + math.sin(a) * r, z + 0.22 + math.cos(a) * r) for a, r in [(math.pi - q * 0.6, 0.36 - q * 0.032) for q in range(9)]]
        F.pele(p, [(q, 0.11 - 0.004 * k, 0.13 - 0.0055 * k) for k, q in enumerate(suaveFina(rabo, 2)[:20])], 'WoodLight', 10)
    for z in (-3.5, 0, 3.5):
        p.bloco(-1.95, 0, z - 0.14, 1.95, 0.24, z + 0.14, 'DeadWood', 0.02)
        p.bloco(-0.22, 0.24, z - 0.12, 0.22, 0.47 + (0.02 if z else 0), z + 0.12, 'WoodDark', 0.012)
        for s in (-1, 1):
            alvo = c.fundo(c.t_de(z, 0.5), 0.5)
            p.barra((s * 1.8, 0.2, z), (s * (alvo - 0.03), 1.0, z), 0.1, 0.12, 'DeadWood', 0.012)
            p.prisma([(s * 1.45, 0.24), (s * 1.9, 0.24), (s * 1.9, 0.4)], 'z', z - 0.08, z + 0.08, 'WoodLight')
    for q in range(5): p.barra((2.0 + q * 0.012, 0.03 + 0.05 * q, -2.6 + 0.1 * (q % 2)), (2.2, 0.03 + 0.05 * q, 2.2 - 0.13 * (q % 3)), 0.2, 0.045, ('LogLight', 'PlankLight')[q % 2], 0.007)


@fino('gd_fogareiro', 0.72, 0.72, 2.98, 'fogareiro de ferro com cano até o teto de 3 m, chaleira e lenha; porta em +z', centra='', frente=0.7, luz=(0, 0.62, 0.6), brilho=('TorchGlow', 7.0, 1.9), variantes=2, solido=[(-0.34, 0, -0.32, 0.34, 0.95, 0.34), (-0.1, 0.95, -0.24, 0.1, 2.9, -0.04)])
def fogareiro(p, rng, i):
    cor = ('Soot', 'VerdigrisDark')[i]
    p.bloco(-0.36, 0, -0.35, 0.36, 0.035, 0.36, 'Brick', 0.008)
    for sx in (-1, 1):
        for sz in (-1, 1): p.cano([(sx * 0.25, 0.035, sz * 0.22), (sx * 0.27, 0.12, sz * 0.24), (sx * 0.22, 0.24, sz * 0.19)], [0.028, 0.022, 0.035], cor, 8)
    anel = lambda y, w, d, r: [(u, y, v) for u, v in cantosFina(w, d, r, 3)]
    p.aneis([anel(0.2, 0.5, 0.42, 0.05), anel(0.23, 0.56, 0.48, 0.06), anel(0.27, 0.54, 0.46, 0.06), anel(0.74, 0.54, 0.46, 0.06), anel(0.78, 0.6, 0.52, 0.07), anel(0.82, 0.6, 0.52, 0.07), anel(0.835, 0.56, 0.48, 0.07)], cor)
    for y in (0.33, 0.68): p.bloco(-0.215, y, 0.225, 0.215, y + 0.03, 0.262, 'MetalDark', 0.008)
    for x in (-0.215, 0.185): p.bloco(x, 0.36, 0.225, x + 0.03, 0.68, 0.262, 'MetalDark', 0.008)
    p.bloco(-0.185, 0.36, 0.215, 0.185, 0.68, 0.244, 'TorchGlow', em='g')
    for x in (-0.1, 0.0, 0.1): p.cano([(x, 0.35, 0.25), (x, 0.69, 0.248)], 0.011, 'MetalDark', 6)
    p.torno([(0.02, 0.26), (0.024, 0.3), (0.012, 0.31)], 'Brass', 10, (0.2, 0.52, 0), 'z')
    p.cano([(0, 0.83, -0.14), (0, 2.98, -0.14)], 0.078, 'MetalDark', 12)
    for y in (0.835, 1.62, 2.4, 2.93): p.torno([(0.08, y), (0.095, y + 0.01), (0.095, y + 0.035), (0.08, y + 0.045)], 'SteelGrayDark', 12, (0, 0, -0.14))
    p.torno([(0.1, 0.836), (0.115, 0.86), (0.11, 0.93), (0.075, 0.975), (0.03, 0.985), (0.03, 1.0), (0.012, 1.012)], ('CopperWorn', 'BossReserved05')[i], 14, (0.13, 0, 0.09))
    p.cano([(0.23, 0.89, 0.09), (0.29, 0.93, 0.09), (0.31, 0.975, 0.09)], [0.022, 0.015, 0.012], ('CopperWorn', 'BossReserved05')[i], 7)
    p.cano([(0.06, 0.95, 0.09), (0.06, 1.07, 0.09), (0.2, 1.07, 0.09), (0.2, 0.95, 0.09)], 0.008, 'MetalDark', 6, 0.05)
    with p.frame(-0.14, 0.836, 0.06): p.torno([(0.1, 0), (0.105, 0.09), (0.112, 0.095), (0.1, 0.1), (0.095, 0.02)], 'MetalDark', 14)


def peixeDeLata(p, x, z, giro):
    c, s = math.cos(giro), math.sin(giro)
    p.aneis([[(x + t * c - u * s, 0.966 + v, z + t * s + u * c) for u, v in ((l, 0), (0, 0.012), (-l, 0), (0, -0.01))] for t, l in ((-0.055, 0.016), (-0.035, 0.004), (0.01, 0.017), (0.05, 0.005))], 'SteelGrayLight', em='d')


def lata(p, x, y, z, cor, r=0.042, h=0.085, tampa=True, lados=10):
    p.torno([(r, y), (r, y + h)], cor, lados, (x, 0, z), tampas=(False, not tampa))
    if tampa: p.torno([(r * 1.04, y + h - 0.006), (r * 1.04, y + h + 0.002), (r * 0.86, y + h + 0.002), (r * 0.84, y + h - 0.004)], 'SteelGrayLight', lados, (x, 0, z), tampas=(False, True))


@fino('gd_esteira_latas', 3.00, 0.92, 1.24, 'esteira da linha de conservas com latas abertas e arenque, 3 m em x; operário em +z', centra='', frente=0.7, solido=[(-1.5, 0, -0.42, 1.5, 1.0, 0.42)])
def esteiraLatas(p, rng, i):
    for x in (-1.3, 0, 1.3):
        for z in (-0.34, 0.34):
            p.bloco(x - 0.03, 0, z - 0.03, x + 0.03, 0.82, z + 0.03, 'BossReserved05', 0.008)
            p.bloco(x - 0.06, 0, z - 0.06, x + 0.06, 0.02, z + 0.06, 'SteelGrayDark')
        p.bloco(x - 0.025, 0.24, -0.34, x + 0.025, 0.29, 0.34, 'BossReserved05', 0.006)
    for z in (-0.37, 0.37): p.bloco(-1.5, 0.8, z - 0.025, 1.5, 0.96, z + 0.025, 'BossReserved05', 0.01)
    for x in (-1.42, 1.42): p.cano([(x, 0.87, -0.345), (x, 0.87, 0.345)], 0.06, 'SteelGrayLight', 12)
    p.bloco(-1.42, 0.915, -0.3, 1.42, 0.932, 0.3, 'Rubber')
    p.bloco(-1.42, 0.808, -0.3, 1.42, 0.82, 0.3, 'Rubber')
    for z in (-0.32, 0.32): p.cano([(-1.48, 1.02, z), (1.48, 1.02, z)], 0.012, 'SteelGrayLight', 6)
    for x in (-1.3, -0.45, 0.45, 1.3):
        for z in (-0.32, 0.32): p.cano([(x, 0.95, z), (x, 1.02, z)], 0.01, 'SteelGrayLight', 6)
    for a in range(16):
        for z in (-0.2, 0.0, 0.2):
            x = -1.32 + a * 0.176 + rng.uniform(-0.015, 0.015)
            if rng.random() < 0.12: continue
            cheia = a < 9
            p.torno([(0.062, 0.932), (0.064, 0.985), (0.056, 0.985), (0.054, 0.945)], 'SteelGrayLight', 9, (x, 0, z), tampas=(False, True))
            if cheia: peixeDeLata(p, x, z, rng.uniform(0, math.pi))
            else: p.torno([(0.066, 0.984), (0.066, 0.992), (0.03, 0.994)], 'Brass', 12, (x, 0, z))
    p.bloco(1.1, 0.0, 0.42, 1.4, 0.34, 0.44, 'MechaYellow', 0.006)


@fino('gd_autoclave', 1.82, 3.00, 2.05, 'panela de pressão deitada das latas, porta com fechos e volante; porta em +z', centra='', frente=0.9, solido=[(-0.75, 0, -1.4, 0.75, 1.75, 1.3)])
def autoclave(p, rng, i):
    c = (0, 0.98, 0)
    p.torno([(0.05, -1.42), (0.35, -1.36), (0.58, -1.2), (0.66, -1.0), (0.66, 1.02), (0.74, 1.03), (0.74, 1.13), (0.6, 1.13)], 'TrinitMid', 28, c, 'z')
    for z in (-0.75, 0.0, 0.72): p.torno([(0.66, z - 0.03), (0.685, z - 0.025), (0.685, z + 0.025), (0.66, z + 0.03)], 'Brass', 28, c, 'z')
    p.torno([(0.73, 1.14), (0.75, 1.16), (0.75, 1.22), (0.62, 1.25), (0.35, 1.33), (0.05, 1.36)], 'SteelGrayDark', 28, c, 'z')
    for q in range(10):
        a = math.tau * (q + 0.5) / 10
        x, y = math.cos(a) * 0.76, 0.98 + math.sin(a) * 0.76
        p.cano([(x, y, 1.0), (x, y, 1.27)], 0.022, 'SteelGrayLight', 7)
        p.torno([(0.045, 1.225), (0.045, 1.265)], 'Brass', 6, (x, y, 0), 'z')
    manopla(p, (0, 0.98, 1.44), 0.24, 'z', 'TimberRed')
    p.cano([(0, 0.98, 1.33), (0, 0.98, 1.45)], 0.035, 'SteelGrayLight', 10)
    for z in (-0.85, 0.75):
        p.prisma([(-0.6, 0), (0.6, 0), (0.6, 0.1), (0.52, 0.55), (0.3, 0.42), (0, 0.34), (-0.3, 0.42), (-0.52, 0.55), (-0.6, 0.1)], 'z', z - 0.09, z + 0.09, 'SteelGrayDark')
    p.cano([(0.0, 1.6, -0.4), (0.0, 1.88, -0.4), (0.45, 1.88, -0.4), (0.8, 1.88, -0.4), (0.8, 0.0, -0.4)], 0.045, 'CopperWorn', 10, 0.12)
    p.torno([(0.05, 1.6), (0.06, 1.7), (0.1, 1.72), (0.1, 1.76), (0.03, 1.79), (0.03, 1.9)], 'Brass', 12, (0, 0, 0.3))
    p.cano([(0, 1.6, 0.05), (0, 1.78, 0.05)], 0.02, 'Brass', 8)
    p.torno([(0.11, 0.03), (0.12, 0.05), (0.12, 0.09), (0.1, 0.095)], 'Brass', 18, (0, 1.88, 0.0), 'z')
    p.torno([(0.1, 0.092), (0.02, 0.0935)], 'EyeWhite', 18, (0, 1.88, 0.0), 'z')
    p.barra((0, 1.88, 0.098), (0.05, 1.94, 0.098), 0.008, 0.004, 'TimberRed')
    manopla(p, (0.8, 1.2, -0.31), 0.09, 'z', 'TimberRed')
    p.cano([(0.8, 1.2, -0.4), (0.8, 1.2, -0.3)], 0.018, 'Brass', 8)


@fino('gd_recravadora', 1.30, 1.18, 1.95, 'máquina de fechar latas com volante, correia e prato giratório; operário em +z', centra='', frente=0.7, solido=[(-0.55, 0, -0.45, 0.55, 1.8, 0.4)])
def recravadora(p, rng, i):
    p.bloco(-0.45, 0, -0.42, 0.45, 0.1, 0.42, 'SteelGrayDark', 0.02)
    p.aneis([[(u, y, v - 0.1) for u, v in cantosFina(w, d, 0.06, 2)] for y, w, d in ((0.1, 0.6, 0.5), (0.2, 0.44, 0.4), (0.8, 0.4, 0.36), (0.9, 0.7, 0.56), (0.96, 0.72, 0.58))], 'TrinitDark')
    p.torno([(0.36, 0.96), (0.36, 1.0), (0.3, 1.01), (0.05, 1.01)], 'SteelGrayLight', 24, (0, 0, 0.05))
    for q in range(8):
        a = math.tau * q / 8
        lata(p, math.cos(a) * 0.27, 1.008, 0.05 + math.sin(a) * 0.27, 'SteelGrayLight', 0.05, 0.09)
    p.aneis([[(u, y, v + z) for u, v in cantosFina(w, d, 0.05, 2)] for y, w, d, z in ((0.95, 0.3, 0.16, -0.3), (1.35, 0.26, 0.16, -0.32), (1.55, 0.3, 0.2, -0.28))], 'TrinitDark')
    p.aneis([[(u, v, z) for u, v in cantosFina(w, h, 0.05, 2)] and [(u, 1.6 + v, z) for u, v in cantosFina(w, h, 0.05, 2)] for w, h, z in ((0.32, 0.3, -0.4), (0.34, 0.34, -0.1), (0.26, 0.26, 0.2))], 'TrinitDark')
    p.torno([(0.03, 1.13), (0.07, 1.15), (0.07, 1.22), (0.035, 1.25), (0.035, 1.5)], 'SteelGrayLight', 14, (0, 0, 0.1))
    p.torno([(0.05, 1.7), (0.05, 1.76), (0.07, 1.78), (0.07, 1.86), (0.02, 1.9)], 'Brass', 12, (0, 0, -0.1))
    p.cano([(-0.5, 1.6, -0.25), (0.62, 1.6, -0.25)], 0.028, 'SteelGrayLight', 10)
    polia(p, (0.56, 1.6, -0.25), 0.33, 0.07, 'TimberRed', 'x', 6)
    polia(p, (-0.42, 1.6, -0.25), 0.16, 0.08, 'SteelGrayDark', 'x', 4)
    p.bloco(-0.52, 0.1, -0.4, -0.3, 0.2, -0.05, 'SteelGrayDark', 0.01)
    motor_eletrico(p, -0.4, 0.34, -0.25, 0.13, 0.24, 'BossReserved05', 'x')
    p.bloco(-0.12, 1.5, 0.195, 0.12, 1.68, 0.21, 'Brass', 0.004)
    p.texto('GEADA 2', (0, 1.59, 0.212), 0.05, 'Soot', em='d', largura=0.2)


@fino('gd_latas', 1.24, 1.04, 1.14, 'estrado com pilha de latas de conserva rotuladas', centra='', variantes=3)
def latasPilha(p, rng, i):
    cor, faixa = (('TimberRed', 'BlossomYellowDark'), ('BossReserved05', 'EyeWhite'), ('BlossomYellowDark', 'TimberRed'))[i]
    for x in (-0.52, 0, 0.52): p.bloco(x - 0.045, 0, -0.5, x + 0.045, 0.1, 0.5, 'WoodDark', 0.008)
    for q in range(6): p.bloco(-0.6, 0.1, -0.5 + q * 0.17, 0.6, 0.125, -0.36 + q * 0.17, 'PlankLight', 0.007)
    r, h = 0.1, 0.2
    for n in range(5):
        nx, nz = 5 - max(0, n - 1), 4 - max(0, n - 1)
        if nx < 1 or nz < 1: break
        for a in range(nx):
            for b in range(nz):
                if n < 1 and 0 < a < nx - 1 and 0 < b < nz - 1: continue
                x, z, y = (a - (nx - 1) / 2) * r * 2.12, (b - (nz - 1) / 2) * r * 2.12, 0.126 + n * (h - 0.002)
                p.torno([(r, y), (r, y + 0.05), (r, y + 0.13), (r, y + h)], lambda e, k: faixa if e == 1 else cor, 8, (x, 0, z), tampas=(False, False))
                p.torno([(r * 1.02, y + h - 0.012), (r * 1.02, y + h)], 'SteelGrayLight', 8, (x, 0, z), tampas=(False, True))


@fino('gd_harpao', 1.10, 3.55, 1.55, 'canhão de arpão de baleeira em pedestal; aponta para +z', fora=True, centra='', solido=[(-0.4, 0, -0.4, 0.4, 1.35, 0.5)])
def harpao(p, rng, i):
    p.torno([(0.46, 0), (0.46, 0.05), (0.36, 0.09), (0.22, 0.3), (0.17, 0.62), (0.2, 0.8), (0.24, 0.83), (0.24, 0.9), (0.1, 0.93)], 'SteelGrayDark', 20)
    for q in range(8): p.torno([(0.03, 0.05), (0.03, 0.08), (0.01, 0.085)], 'Brass', 6, (math.cos(math.tau * q / 8) * 0.41, 0, math.sin(math.tau * q / 8) * 0.41))
    for s in (-1, 1):
        p.prisma([(-0.17, 0.86), (0.17, 0.86), (0.1, 1.28), (0.0, 1.36), (-0.1, 1.28)], 'x', s * 0.2 - 0.03, s * 0.2 + 0.03, 'SteelGrayDark')
        p.torno([(0.07, 0.0), (0.07, 0.04), (0.03, 0.05)], 'Brass', 12, (s * 0.23 if s > 0 else -0.28, 1.24, 0), 'x')
    with p.frame(0, 1.24, 0, 0, -7):
        p.torno([(0.03, -0.62), (0.075, -0.58), (0.12, -0.5), (0.145, -0.3), (0.145, 0.12), (0.115, 0.2), (0.1, 0.72), (0.125, 0.75), (0.125, 0.83), (0.06, 0.83)], 'MechaGray', 20, eixo='z')
        for z in (-0.28, 0.1): p.torno([(0.146, z - 0.02), (0.16, z - 0.015), (0.16, z + 0.015), (0.146, z + 0.02)], 'Brass', 20, eixo='z')
        p.cano([(0, 0, 0.6), (0, 0, 1.45)], 0.032, 'SteelGrayLight', 10)
        p.torno([(0.05, 1.4), (0.055, 1.5), (0.045, 1.56), (0.005, 1.78)], 'Rust', 8, eixo='z')
        for q in range(4):
            a = math.tau * q / 4 + 0.78
            u, v = math.cos(a), math.sin(a)
            p.cano([(u * 0.04, v * 0.04, 1.5), (u * 0.13, v * 0.13, 1.36), (u * 0.17, v * 0.17, 1.24)], [0.018, 0.014, 0.003], 'Rust', 6)
        p.cano([(0, -0.02, -0.58), (0, 0.02, -0.8), (0, -0.12, -0.98)], [0.03, 0.026, 0.03], 'WoodDark', 8, 0.08)
    F.corda(p, (0.0, 1.38, 1.29), (0.36, 0.13, 0.44), 0.014, 'Rope', 0.05, 8)
    for q in range(4): p.cano([(0.36 + math.cos(math.tau * k / 14) * (0.16 - q * 0.01), 0.07 + q * 0.03, 0.3 + math.sin(math.tau * k / 14) * (0.16 - q * 0.01)) for k in range(14)], 0.016, 'Rope', 5, fechado=True)
    p.bloco(0.22, 0.045, 0.13, 0.52, 0.066, 0.47, 'WoodDark', 0.006)


@fino('gd_sauna_forno', 1.00, 0.95, 2.48, 'fornalha de sauna com pedras quentes e grade, cano até o teto de 2,5 m; boca em +z', centra='', frente=0.6, luz=(0, 0.45, 0.65), brilho=('TorchGlow', 6.0, 1.8), solido=[(-0.48, 0, -0.45, 0.48, 1.0, 0.45), (-0.08, 1.0, -0.3, 0.08, 2.4, -0.14)])
def saunaForno(p, rng, i):
    p.bloco(-0.48, 0, -0.45, 0.48, 0.05, 0.46, 'Brick', 0.01)
    p.bloco(-0.34, 0.05, -0.32, 0.34, 0.62, 0.3, 'Soot', 0.03)
    p.bloco(-0.17, 0.2, 0.296, 0.17, 0.46, 0.308, 'TorchGlow', em='g')
    for a in ((-0.21, 0.16, 0.21, 0.2), (-0.21, 0.46, 0.21, 0.5), (-0.21, 0.2, -0.17, 0.46), (0.17, 0.2, 0.21, 0.46)): p.bloco(a[0], a[1], 0.29, a[2], a[3], 0.33, 'MetalDark', 0.008)
    for x in (-0.06, 0.06): p.cano([(x, 0.19, 0.318), (x, 0.47, 0.318)], 0.011, 'MetalDark', 6)
    for sx in (-1, 1):
        for sz in (-1, 1): p.cano([(sx * 0.4, 0.05, sz * 0.38), (sx * 0.4, 0.86, sz * 0.38)], 0.022, 'MetalDark', 7)
    for y in (0.55, 0.7, 0.85): p.cano([(-0.4, y, -0.38), (0.4, y, -0.38), (0.4, y, 0.38), (-0.4, y, 0.38)], 0.014, 'MetalDark', 6, fechado=True)
    p.bloco(-0.38, 0.6, -0.36, 0.38, 0.64, 0.36, 'MetalDark')
    for q in range(34):
        n = q // 15
        x, z = rng.uniform(-0.29, 0.29), rng.uniform(-0.27, 0.27)
        if n == 0: x, z = (((q % 5) - 2) * 0.145, ((q // 5) - 1) * 0.25)
        p.bola((x * (1 - n * 0.2), 0.7 + n * 0.1, z * (1 - n * 0.2)), (0.1, 0.075, 0.09), rng.choice(('SlateDark', 'RockMid', 'TundraRock')), 1, treme=0.12, seed=q)
    p.cano([(0, 0.62, -0.22), (0, 2.48, -0.22)], 0.075, 'MetalDark', 12)
    for y in (1.3, 2.1, 2.43): p.torno([(0.077, y), (0.09, y + 0.01), (0.09, y + 0.035), (0.077, y + 0.045)], 'SteelGrayDark', 12, (0, 0, -0.22))


@fino('gd_sauna_banco', 2.40, 1.25, 0.95, 'banco de sauna em dois degraus com balde, concha e toalha; encoste o lado -z', centra='', frente=0.5, solido=[(-1.2, 0, -0.6, 1.2, 0.9, 0.05), (-1.2, 0, 0.05, 1.2, 0.46, 0.6)], variantes=2)
def saunaBanco(p, rng, i):
    for y, z0, n in ((0.9, -0.6, 5), (0.46, 0.06, 4)):
        for q in range(n): p.bloco(-1.2, y - 0.035, z0 + q * 0.135, 1.2, y, z0 + q * 0.135 + 0.115, ('LogLight', 'PlankLight')[(q + i) % 2], 0.009)
        for x in (-1.1, 0, 1.1):
            p.bloco(x - 0.04, y - 0.12, z0 + 0.01, x + 0.04, y - 0.035, z0 + n * 0.135 - 0.03, 'WoodLight', 0.008)
            for z in (z0 + 0.05, z0 + n * 0.135 - 0.07): p.bloco(x - 0.04, 0, z - 0.04, x + 0.04, y - 0.12, z + 0.04, 'WoodLight', 0.008)
    F.balde(p, 0.75, 0.46, 0.3, 0.13, 0.22, 'LogLight', 'Brass')
    p.cano([(0.72, 0.52, 0.3), (0.95, 0.92, 0.34)], 0.013, 'WoodLight', 7)
    p.torno([(0.02, 0.0), (0.055, 0.03), (0.06, 0.06), (0.05, 0.06)], 'CopperWorn', 10, (0.7, 0.5, 0.3))
    malhaFina(p, lambda u, v: (-0.75 + u * 0.42 + 0.01 * math.sin(v * 9), 0.915 if v < 0.45 else 0.915 - (v - 0.45) * 0.62 if v > 0.5 else 0.912, -0.35 + min(v, 0.5) * 0.92 + 0.02 * math.sin(u * 8)), 5, 9, ('EyeWhite', 'TimberRed')[i], 0.012)


@fino('gd_lente', 1.06, 1.06, 2.10, 'lente de farolete em gomos de vidro com aros de latão e lâmpada acesa', centra='', luz=(0, 1.3, 0.0), brilho=('Flash', 14.0, 2.4), solido=[(-0.45, 0, -0.45, 0.45, 2.0, 0.45)])
def lente(p, rng, i):
    p.torno([(0.45, 0), (0.45, 0.06), (0.3, 0.12), (0.2, 0.3), (0.2, 0.6), (0.42, 0.7), (0.46, 0.72), (0.46, 0.78), (0.1, 0.79)], 'TimberRed', 20)
    p.torno([(0.46, 0.72), (0.485, 0.73), (0.485, 0.77), (0.46, 0.78)], 'Brass', 20)
    p.torno([(0.05, 0.79), (0.05, 1.05), (0.09, 1.07), (0.09, 1.1), (0.03, 1.11)], 'Brass', 12)
    p.torno([(0.05, 1.1), (0.12, 1.2), (0.14, 1.32), (0.1, 1.46), (0.03, 1.54)], 'Flash', 12, em='g')
    perfil = [(0.86, 0.36), (0.98, 0.43), (1.1, 0.47), (1.2, 0.44), (1.22, 0.5), (1.4, 0.5), (1.42, 0.44), (1.52, 0.47), (1.64, 0.43), (1.76, 0.34)]
    p.torno([(r, y) for y, r in perfil], 'Glass', 16, em='v', tampas=(False, False))
    for y, r in ((0.8, 0.4), (1.2, 0.5), (1.42, 0.5), (1.78, 0.34)): p.torno([(r - 0.01, y - 0.015), (r + 0.02, y - 0.012), (r + 0.02, y + 0.012), (r - 0.01, y + 0.015), (r - 0.01, y - 0.015)], 'Brass', 16, tampas=(False, False))
    for q in range(8):
        a = math.tau * q / 8
        p.cano([(math.cos(a) * r, y, math.sin(a) * r) for y, r in ((0.78, 0.41), (0.98, 0.45), (1.2, 0.51), (1.42, 0.51), (1.62, 0.45), (1.8, 0.33))], 0.014, 'Brass', 6)
    p.torno([(0.36, 1.78), (0.36, 1.82), (0.2, 1.92), (0.08, 1.97), (0.08, 2.03), (0.02, 2.08)], 'Brass', 16)


def garrafaEspumante(p, x, y, z, giro=0, tomba=0):
    with p.frame(x, y, z, giro, tomba):
        p.torno([(0.041, 0), (0.044, 0.01), (0.044, 0.16), (0.034, 0.2), (0.017, 0.235)], 'TrinitDark', 8)
        p.torno([(0.018, 0.225), (0.021, 0.3), (0.016, 0.315)], 'AgedGold', 7)
        p.torno([(0.0485, 0.05), (0.0485, 0.12)], 'EyeWhite', 8, tampas=(False, False))


@fino('gd_carga_familia', 1.90, 1.30, 1.22, 'engradados de espumante da Família com selo dourado, um aberto na palha', centra='', solido=[(-0.95, 0, -0.55, 0.95, 0.62, 0.55), (-0.9, 0.62, -0.5, 0.0, 1.2, 0.4)])
def cargaFamilia(p, rng, i):
    def engradado(x, y, z, giro, w=0.86, h=0.58, d=0.62, aberto=False):
        with p.frame(x, y, z, giro):
            for s in (-1, 1):
                for k in range(3):
                    y0 = 0.02 + k * (h - 0.02) / 3
                    p.bloco(-w / 2, y0, s * d / 2 - 0.015, w / 2, y0 + (h - 0.05) / 3, s * d / 2 + 0.015, 'WoodDark', 0.007)
                    p.bloco(s * w / 2 - 0.015, y0, -d / 2 + 0.015, s * w / 2 + 0.015, y0 + (h - 0.05) / 3, d / 2 - 0.015, 'WoodDark', 0.007)
                for t in (-1, 1): p.bloco(s * (w / 2 - 0.05) - 0.04, 0, t * (d / 2 + 0.03) - 0.014, s * (w / 2 - 0.05) + 0.04, h, t * (d / 2 + 0.03) + 0.014, 'RootDark', 0.006)
            p.bloco(-w / 2, 0.0, -d / 2, w / 2, 0.02, d / 2, 'WoodDark')
            p.bloco(-w / 2 + 0.014, 0.02, -d / 2 + 0.014, w / 2 - 0.014, h - (0.16 if aberto else 0.05), d / 2 - 0.014, 'Hay')
            if not aberto:
                for k in range(4): p.bloco(-w / 2 - 0.02, h - 0.005, -d / 2 - 0.02 + k * (d + 0.04) / 4, w / 2 + 0.02, h + 0.02, -d / 2 - 0.03 + (k + 1) * (d + 0.04) / 4, 'WoodDark', 0.006)
            f = d / 2 + 0.0165
            p.torno([(0.13, f), (0.13, f + 0.006), (0.105, f + 0.0065)], 'AgedGold', 20, (0, h * 0.5, 0), 'z')
            p.torno([(0.104, f + 0.007), (0.104, f + 0.009)], 'Velvet', 20, (0, h * 0.5, 0), 'z')
            p.texto('B', (0, h * 0.5, f + 0.0095), 0.12, 'AgedGold', em='d')
            if aberto:
                for a in range(4):
                    for b in range(3): garrafaEspumante(p, -0.3 + a * 0.2, h - 0.2, -0.2 + b * 0.2, rng.uniform(0, 90), rng.uniform(-9, 9))
    engradado(-0.47, 0, 0.0, 0)
    engradado(0.47, 0, 0.05, 4, aberto=True)
    engradado(-0.45, 0.602, -0.04, -7)
    garrafaEspumante(p, 0.62, 0.045, 0.52, 70, 90)


@fino('gd_treno', 0.62, 2.10, 1.05, 'trenó de empurrar com patins de ferro e banco de ripa; frente em +z', fora=True, centra='', variantes=2, solido=[(-0.27, 0, -0.5, 0.27, 0.5, 0.7)])
def treno(p, rng, i):
    cor = ('TimberRed', 'BossReserved05')[i]
    for s in (-1, 1):
        x = s * 0.24
        p.cano([(x, 0.014, -1.05), (x, 0.014, 0.75), (x, 0.07, 0.95), (x, 0.24, 1.03), (x, 0.36, 0.95)], 0.013, 'SteelGrayLight', 8, 0.1)
        p.cano([(x, 0.014, 0.5), (x, 0.42, 0.42)], 0.015, 'WoodLight', 8)
        p.cano([(x, 0.014, -0.45), (x, 0.42, -0.38), (x * 0.95, 1.0, -0.52)], 0.018, 'WoodLight', 8, 0.08)
        p.barra((x, 0.4, -0.4), (x, 0.4, 0.5), 0.035, 0.045, 'WoodLight', 0.007)
        p.barra((x, 0.05, 0.42), (x, 0.38, -0.3), 0.02, 0.025, 'WoodLight', 0.005)
    p.cano([(-0.3, 1.0, -0.52), (0.3, 1.0, -0.52)], 0.022, cor, 10)
    for q in range(6): p.bloco(-0.26, 0.422, -0.34 + q * 0.14, 0.26, 0.442, -0.225 + q * 0.14, cor, 0.006)
    for y, z in ((0.62, -0.43), (0.8, -0.475)): p.barra((-0.235, y, z), (0.235, y, z), 0.07, 0.018, cor, 0.005)
    p.cano([(-0.24, 0.3, 0.98), (0.24, 0.3, 0.98)], 0.012, 'SteelGrayLight', 7)


@fino('gd_casacos', 1.70, 0.46, 2.04, 'cabideiro de entrada: casacos, gorro e cachecol nos ganchos e fila de botas; y 0 = piso', onde='parede', solido=None, centra='', variantes=2)
def casacos(p, rng, i):
    p.bloco(-0.85, 1.62, 0, 0.85, 1.74, 0.03, 'WoodLight', 0.008)
    p.bloco(-0.85, 1.84, 0, 0.85, 1.865, 0.26, 'WoodLight', 0.008)
    for x in (-0.7, 0.7): p.prisma([(0.0, 1.7), (0.0, 1.84), (0.2, 1.84)], 'x', x - 0.015, x + 0.015, 'WoodLight')
    cores = (('TrinitDark', 'TimberRed', 'BossReserved05'), ('BlossomYellowDark', 'BossReserved05', 'TimberRed'))[i]
    for x, cor in zip((-0.56, -0.02, 0.52), cores):
        p.cano([(x, 1.68, 0.03), (x, 1.66, 0.09), (x, 1.71, 0.11)], 0.009, 'Brass', 7)
        F.pele(p, [((x, 1.66, 0.075), 0.05, 0.03), ((x, 1.58, 0.09), 0.13, 0.055), ((x, 1.48, 0.1), 0.2, 0.075), ((x, 1.2, 0.105), 0.185, 0.085), ((x, 0.86, 0.11), 0.215, 0.09), ((x, 0.8, 0.11), 0.2, 0.08)], cor, 14)
        for s in (-1, 1): F.pele(p, [((x + s * 0.15, 1.53, 0.1), 0.045, 0.045), ((x + s * 0.215, 1.3, 0.12), 0.055, 0.055), ((x + s * 0.23, 1.02, 0.13), 0.05, 0.05), ((x + s * 0.225, 0.95, 0.13), 0.045, 0.045)], cor, 9)
        F.pele(p, [((x, 1.62, 0.13), 0.1, 0.03), ((x, 1.57, 0.155), 0.13, 0.035), ((x, 1.52, 0.16), 0.08, 0.03)], 'EyeWhite', 10)
        for q in range(4): p.bola((x + 0.02, 1.4 - q * 0.14, 0.195 + q * 0.002), 0.014, 'Brass', 0)
    p.torno([(0.11, 1.866), (0.115, 1.9), (0.1, 1.97), (0.05, 2.02), (0.01, 2.03)], 'TimberRed', 14, (0.5, 0, 0.14))
    p.torno([(0.118, 1.866), (0.125, 1.885), (0.118, 1.91)], 'EyeWhite', 14, (0.5, 0, 0.14))
    for k, x in enumerate((-0.62, -0.42, -0.06, 0.14, 0.46, 0.64)):
        cor = ('Leather', 'Leather', 'TrinitDark', 'TrinitDark', 'Soot', 'Soot')[k]
        F.pele(p, [((x, 0.045, 0.1), 0.045, 0.045), ((x, 0.05, 0.2), 0.052, 0.05), ((x, 0.042, 0.33), 0.054, 0.042), ((x, 0.035, 0.4), 0.035, 0.03)], cor, 10)
        p.torno([(0.052, 0.05), (0.05, 0.14), (0.06, 0.34), (0.05, 0.34), (0.045, 0.2)], cor, 12, (x, 0, 0.15))
    p.bloco(-0.8, 0, 0.03, 0.8, 0.006, 0.44, 'Rubber')


@fino('gd_arco_baleia', 10.40, 1.80, 6.80, 'arco de entrada feito de mandíbula de baleia, com placa da vila; passa-se por baixo em z', fora=True, centra='', solido=[(s * 4.35 - 0.5, 0, -0.5, s * 4.35 + 0.5, 1.0, 0.5) for s in (-1, 1)] + [(s * 4.2 - 0.25, 1.0, -0.25, s * 4.2 + 0.25, 3.6, 0.25) for s in (-1, 1)])
def arcoBaleia(p, rng, i):
    for s in (-1, 1):
        pts = suaveFina([(s * 4.35, 0.55, 0), (s * 4.55, 1.7, 0), (s * 4.2, 3.4, 0), (s * 3.1, 5.0, 0), (s * 1.6, 6.05, 0), (s * 0.05, 6.55, 0)], 4)
        n = len(pts) - 1
        F.pele(p, [(q, 0.34 - 0.2 * (k / n) + 0.06 * math.sin(k * 0.6), 0.3 - 0.14 * (k / n), 0.3 - 0.14 * (k / n)) for k, q in enumerate(pts)], 'Bone', 14)
        for k in range(3, n - 2, 3): p.bola(Vector(pts[k]) + Vector((0, 0, 0.27 - 0.13 * k / n)), (0.05, 0.09, 0.035), 'OldBone', 1)
        p.aneis([[(s * 4.35 + u, y, v) for u, v in cantosFina(w, w, 0.1, 2)] for y, w in ((0.0, 1.25), (0.35, 1.2), (0.45, 1.05), (0.75, 0.95), (0.85, 0.8))], 'TundraRock')
        for k in range(9):
            a = math.tau * k / 9
            p.bola((s * 4.35 + math.cos(a) * 0.62, 0.17 + 0.05 * (k % 3), math.sin(a) * 0.62), (0.2, 0.17, 0.18), ('RockMid', 'SlateDark', 'TundraRock')[k % 3], 1, treme=0.1, seed=k)
        F.pele(p, [((s * 4.35 - 0.5, 0.82, -0.02), 0.1, 0.05), ((s * 4.35 - 0.3, 0.84, 0.0), 0.38, 0.1), ((s * 4.35 + 0.3, 0.84, 0.0), 0.4, 0.12), ((s * 4.35 + 0.5, 0.82, 0.0), 0.1, 0.05)], 'Snow', 12)
        F.corda(p, (s * 1.35, 6.02, 0), (s * 1.35, 5.18, 0), 0.03, 'Rope', 0, 5)
    p.torno([(0.17, -0.22), (0.2, -0.18), (0.2, 0.18), (0.17, 0.22)], 'MetalDark', 12, (0, 6.52, 0), 'x')
    p.bloco(-1.75, 4.42, -0.05, 1.75, 5.2, 0.05, 'TimberRed', 0.012)
    for z in (-1, 1):
        for a in ((-1.75, 4.42, 1.75, 4.5), (-1.75, 5.12, 1.75, 5.2), (-1.75, 4.5, -1.67, 5.12), (1.67, 4.5, 1.75, 5.12)): p.bloco(a[0], a[1], z * 0.05 - 0.012, a[2], a[3], z * 0.05 + 0.02 * z + 0.001, 'EyeWhite', 0.004)
    p.texto('VILA GEADA', (0, 4.86, 0.058), 0.36, 'EyeWhite', largura=3.0)
    with p.frame(0, 0, 0, 180): p.texto('VOLTE VIVO', (0, 4.86, 0.058), 0.32, 'EyeWhite', largura=3.0)
    F.pele(p, [((-1.72, 5.2, 0), 0.05, 0.03), ((-1.3, 5.22, 0), 0.09, 0.07), ((0, 5.22, 0), 0.1, 0.1), ((1.2, 5.22, 0), 0.09, 0.08), ((1.72, 5.2, 0), 0.05, 0.03)], 'Snow', 10)


@fino('gd_escudos', 1.90, 0.24, 1.70, 'escudo viking com dois machados cruzados na parede; base a 1,3 m', onde='parede', solido=None, centra='', variantes=2)
def escudos(p, rng, i):
    cor, outra = (('TimberRed', 'EyeWhite'), ('BossReserved05', 'BlossomYellowDark'))[i]
    for s in (-1, 1):
        a, b = Vector((-s * 0.62, 0.12, 0.024)), Vector((s * 0.6, 1.5, 0.024 + 0.045 * (s > 0)))
        p.cano([a, b], [0.024, 0.02], 'WoodLight', 9)
        q, g = b, (b - a).normalized()
        n = Vector((g.y, -g.x, 0)) * s
        pol = [(-0.09, 0.0), (0.1, 0.0), (0.16, 0.26), (0.02, 0.24), (-0.2, 0.31), (-0.14, 0.12)]
        laminaFina(p, pol, 0.03, 'SteelGrayLight', lambda u, v, t: tuple(q - g * 0.1 + g * u + n * v + Vector((0, 0, t - 0.015))), 0.009)
    p.torno([(0.3, 0.0), (0.3, 0.085), (0.52, 0.09), (0.545, 0.1), (0.52, 0.125), (0.3, 0.165), (0.13, 0.18)], cor, 28, (0, 0.8, 0), 'z')
    for k in range(4):
        a = math.tau * k / 4 + 0.4
        F.lamina(p, [[(math.cos(a + w) * r, 0.8 + math.sin(a + w) * r, 0.131 + (0.52 - r) * 0.17) for w in (-e, 0, e)] for r, e in ((0.5, 0.36), (0.32, 0.36), (0.16, 0.36))], outra)
    p.torno([(0.5, 0.1), (0.55, 0.09), (0.555, 0.13), (0.5, 0.14)], 'MetalDark', 28, (0, 0.8, 0), 'z')
    p.torno([(0.15, 0.17), (0.14, 0.2), (0.08, 0.235), (0.01, 0.24)], 'SteelGrayLight', 16, (0, 0.8, 0), 'z')


@fino('gd_boneco_neve', 1.70, 1.10, 1.95, 'boneco de neve com quepe de capitão, cachimbo e remo', fora=True, centra='', solido=[(-0.45, 0, -0.45, 0.45, 1.5, 0.45)])
def bonecoNeve(p, rng, i):
    p.torno([(0.42, 0.0), (0.52, 0.1), (0.55, 0.3), (0.48, 0.52), (0.36, 0.66), (0.39, 0.74), (0.41, 0.88), (0.34, 1.04), (0.24, 1.12), (0.26, 1.18), (0.28, 1.32), (0.23, 1.46), (0.12, 1.54), (0.02, 1.56)], 'EyeWhite', 20)
    p.cano([(0, 1.32, 0.25), (0, 1.3, 0.52)], [0.035, 0.004], 'JumpOrange', 8)
    for s in (-1, 1): p.bola((s * 0.1, 1.4, 0.235), (0.027, 0.03, 0.02), 'Soot', 1)
    for y, z in ((0.96, 0.375), (0.82, 0.405), (0.42, 0.52)): p.bola((0, y, z), (0.032, 0.032, 0.022), 'Soot', 1)
    p.cano([(0.05, 1.24, 0.25), (0.1, 1.2, 0.38), (0.11, 1.23, 0.4)], 0.012, 'WoodDark', 7)
    p.torno([(0.02, 1.2), (0.035, 1.215), (0.035, 1.27), (0.022, 1.268), (0.02, 1.24)], 'WoodDark', 10, (0.11, 0, 0.41))
    p.torno([(0.24, 1.46), (0.25, 1.48), (0.25, 1.55), (0.33, 1.6), (0.33, 1.63), (0.1, 1.67), (0.01, 1.67)], lambda e, k: 'BossReserved05' if e > 1 else 'Soot', 18)
    malhaFina(p, lambda u, v: (math.cos(math.radians(30 + 120 * u)) * (0.245 + 0.13 * v), 1.485 - 0.05 * v, math.sin(math.radians(30 + 120 * u)) * (0.245 + 0.13 * v)), 8, 2, 'Soot', 0.012)
    p.torno([(0.04, 0.25), (0.02, 0.262)], 'AgedGold', 8, (0, 1.525, 0), 'z')
    p.torno([(0.27, 1.06), (0.32, 1.09), (0.32, 1.15), (0.26, 1.18)], 'TimberRed', 18)
    F.pele(p, [((0.2, 1.1, 0.24), 0.06, 0.025), ((0.24, 0.92, 0.36), 0.07, 0.025), ((0.25, 0.72, 0.41), 0.07, 0.02)], 'TimberRed', 8)
    p.cano([(-0.34, 0.9, 0.05), (-0.62, 1.02, 0.12), (-0.78, 1.16, 0.14)], [0.026, 0.02, 0.012], 'BarkDark', 7)
    p.cano([(0.34, 0.9, 0.05), (0.62, 0.92, 0.14), (0.74, 1.02, 0.16)], [0.026, 0.02, 0.012], 'BarkDark', 7)
    p.cano([(-0.72, 0.0, 0.17), (-0.72, 1.5, 0.17)], 0.024, 'WoodLight', 8)
    laminaFina(p, [(-0.05, 0), (0.05, 0), (0.085, 0.12), (0.08, 0.42), (-0.08, 0.42), (-0.085, 0.12)], 0.03, 'TimberRed', lambda u, v, t: (-0.72 + u, 1.48 + v, 0.155 + t), 0.008)


@fino('gd_pinheiro', 4.60, 4.60, 8.40, 'pinheiro carregado de neve, três portes', fora=True, centra='', variantes=3, solido=[(-0.25, 0, -0.25, 0.25, 3.0, 0.25)])
def pinheiro(p, rng, i):
    alto, raio, n = ((8.2, 2.1, 8), (6.4, 1.75, 7), (4.6, 1.35, 6))[i]
    p.cano([(0, 0, 0), (0.04, alto * 0.5, 0.02), (0, alto * 0.93, 0)], [0.2, 0.12, 0.03], 'TreantBark', 9)
    for q in range(n):
        t = q / (n - 1)
        y, r, lados = alto * (0.2 + 0.72 * t), raio * (1 - t) ** 0.82 + 0.22, 11 - (q > n // 2) * 2
        giro = rng.uniform(0, 6)
        fora = [(r * (1.0 if k % 2 else 0.62) * rng.uniform(0.88, 1.1), rng.uniform(-0.06, 0.06)) for k in range(lados * 2)]
        ponto = lambda k, f, h, cai: (math.cos(giro + math.pi * k / lados) * fora[k][0] * f, y + h + (fora[k][1] - cai) * f, math.sin(giro + math.pi * k / lados) * fora[k][0] * f)
        alt = alto * 0.2
        cor = ('PineDark', 'PineMid', 'PineMid')[q % 3]
        p.aneis([[ponto(k, 0.12, 0.05, 0) for k in range(lados * 2)], [ponto(k, 1.0, 0.0, 0.34 * r) for k in range(lados * 2)], [ponto(k, 0.55, alt * 0.45, 0.1) for k in range(lados * 2)], [ponto(k, 0.05, alt, 0) for k in range(lados * 2)]], cor)
        p.aneis([[ponto(k, 0.8, 0.045 + alt * 0.13, 0.27 * r) for k in range(lados * 2)], [ponto(k, 0.84, 0.13 + alt * 0.15, 0.25 * r) for k in range(lados * 2)], [ponto(k, 0.5, alt * 0.55 + 0.07, 0.08) for k in range(lados * 2)], [ponto(k, 0.05, alt + 0.06, 0) for k in range(lados * 2)]], 'Snow')


nomes = ['gd_pinheiro', 'gd_secador', 'gd_barco_viking', 'gd_fogareiro', 'gd_esteira_latas', 'gd_autoclave', 'gd_recravadora', 'gd_latas', 'gd_harpao', 'gd_sauna_forno', 'gd_sauna_banco', 'gd_lente', 'gd_carga_familia', 'gd_treno', 'gd_casacos', 'gd_arco_baleia', 'gd_escudos', 'gd_boneco_neve']

if __name__ == '__main__':
    if 'semfoto' in args(): confereFina(nomes)
    else: trabalha(__file__, {'geada': nomes})
