from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_cidade_rua import casco
import OFICINA_acervo_forma as fm

branco, corda, cortica = 'EyeWhite', 'Rope', 'JumpOrange'
cores_barco = (('ClothBlue', 'ClothYellow'), ('ClothRed', branco), ('PaintGreen', 'ClothYellow'), ('LabTeal', 'ClothPink'))


def malha_rede(p, ponto, nu, nv, cor='VerdigrisDark', r=0.007, em='k'):
    for i in range(nu + 1): p.cano([ponto(i / nu, j / nv) for j in range(nv + 1)], r, cor, 3, em=em, tampas=(False, False))
    for j in range(nv + 1): p.cano([ponto(i / nu, j / nv) for i in range(nu + 1)], r, cor, 3, em=em, tampas=(False, False))


def rede_cheia(p, ponto, nu, nv, cor='VerdigrisDark', em='k'):
    for i in range(nu):
        for j in range(nv):
            a, b, c, d = ponto(i / nu, j / nv), ponto((i + 1) / nu, j / nv), ponto((i + 1) / nu, (j + 1) / nv), ponto(i / nu, (j + 1) / nv)
            for k in range(3):
                t = (k + 0.5) / 3
                u = lambda q, w, s: tuple(q[n] + (w[n] - q[n]) * s for n in range(3))
                p.barra(u(a, b, t), u(d, c, t), 0.012, 0.012, cor, em=em)
                p.barra(u(a, d, t), u(b, c, t), 0.012, 0.012, cor, em=em)


def peixe(p, x, y, z, comp, cor='SteelGrayLight', barriga=branco, giro=0, em='k'):
    with p.frame(x, y, z, giro, -90): fm.peixeDe(p, 0, 0, 0, comp, dorso=cor, meio=cor, barriga=barriga, deitado=False, lados=8, em=em)


@cid('pesca_bilro', 0.66, 0.58, 1.05, 'almofada de renda de bilro no cavalete; rendeira em +z', frente=0.7, variantes=2)
def bilro(p, rng, i):
    for s in (-1, 1):
        for z in (-0.22, 0.22): p.barra((s * 0.3, 0, z * 1.2), (s * 0.24, 0.62, -z * 0.4), 0.045, 0.045, 'WoodDark')
        p.bloco(s * 0.27 - 0.025, 0.55, -0.24, s * 0.27 + 0.025, 0.61, 0.24, 'WoodDark')
    p.torno([(0.16, -0.32), (0.21, -0.29), (0.21, 0.29), (0.16, 0.32)], ('ClothPink', 'PlasterSky')[i], 14, (0, 0.8, 0), 'x')
    p.torno([(0.213, -0.15), (0.213, 0.15)], branco, 14, (0, 0.8, 0), 'x', volta=0.4, inicio=-0.05, tampas=(False, False))
    for q in range(7):
        x = -0.13 + q * 0.043
        a = 0.6 + (q % 3) * 0.12
        p.cano([(x, 0.8 + math.cos(a) * 0.214, math.sin(a) * 0.214), (x, 0.68 - (q % 2) * 0.05, 0.235)], 0.004, branco, 3)
        p.torno([(0.008, 0), (0.017, 0.02), (0.009, 0.07), (0.013, 0.1)], 'WoodLight', 6, (x, 0.57 - (q % 2) * 0.05, 0.24))
    for q in range(9): p.torno([(0.005, 0), (0.012, 0.015), (0.005, 0.03)], ('ClothYellow', 'ClothRed')[q % 2], 5, (-0.14 + q * 0.035, 1.0, 0.02 * (q % 3)))


@cid('pesca_renda', 1.50, 0.04, 1.30, 'quadro de renda esticada na parede; base a 0,9 m', onde='parede', solido=None, variantes=3)
def renda(p, rng, i):
    fundo = ('ClothNavy', 'TimberRed', 'LabTeal')[i]
    p.bloco(-0.7, 0.01, 0.002, 0.7, 1.23, 0.017, fundo)
    for x0, y0, x1, y1 in ((-0.75, -0.03, 0.75, 0.03), (-0.75, 1.21, 0.75, 1.27), (-0.75, 0, -0.69, 1.24), (0.69, 0, 0.75, 1.24)): p.bloco(x0, y0, 0, x1, y1, 0.04, 'WoodLight')
    for r, n in ((0.5, 16), (0.34, 12), (0.17, 8)):
        pts = [(math.cos(math.tau * q / n) * r, 0.62 + math.sin(math.tau * q / n) * r, 0.022) for q in range(n)]
        p.cano(pts, 0.012, branco, 4, fechado=True)
        for q in range(n):
            a = math.tau * (q + 0.5) / n
            p.barra((math.cos(a) * (r - 0.14), 0.62 + math.sin(a) * (r - 0.14), 0.022), (math.cos(a) * r, 0.62 + math.sin(a) * r, 0.022), 0.01, 0.01, branco)
            if r == 0.5: p.torno([(0.05, 0), (0.05, 0.006)], branco, 8, (math.cos(a) * 0.545, 0.62 + math.sin(a) * 0.545, 0.016), 'z')
    for x in (-0.58, 0.58):
        for y in (0.13, 1.11): p.torno([(0.07, 0), (0.07, 0.007)], branco, 10, (x, y, 0.016), 'z')


@cid('pesca_mesa_limpeza', 2.00, 0.81, 1.20, 'mesa de limpar peixe com tábua, facas e balde', frente=0.7, tampos=((0.92, 0.2, 0.95, -0.3, 0.3),))
def mesaLimpeza(p, rng, i):
    for x in (-0.9, 0.9):
        for z in (-0.33, 0.33): p.bloco(x - 0.045, 0, z - 0.045, x + 0.045, 0.86, z + 0.045, 'SteelGrayDark')
    p.bloco(-1.0, 0.86, -0.4, 1.0, 0.92, 0.4, 'SteelGrayLight', 0.015)
    p.bloco(-1.0, 0.92, -0.41, 1.0, 1.2, -0.38, 'LabWhite')
    p.bloco(-0.95, 0.22, -0.34, 0.95, 0.26, 0.34, 'SteelGrayLight')
    p.bloco(-0.85, 0.92, -0.24, -0.05, 0.96, 0.26, 'WoodLight', 0.01)
    with p.frame(-0.45, 0.99, 0.1, 6, 0, 90): peixe(p, 0, 0, 0, 0.62)
    with p.frame(-0.45, 0.985, -0.11, -5, 0, 90): peixe(p, 0, 0, 0, 0.52, 'RoofBlue')
    p.bloco(0.0, 0.925, -0.1, 0.02, 0.935, 0.16, 'MetalLight')
    p.bloco(-0.005, 0.925, 0.16, 0.025, 0.945, 0.28, 'WoodDark')
    for x, c in ((-0.6, 'ClothBlue'), (-0.1, 'LifeVest'), (0.5, 'ClothBlue')): p.torno([(0.15, 0.261), (0.19, 0.55), (0.2, 0.55), (0.18, 0.5)], c, 12, (x, 0, 0))


@cid('pesca_gelo', 1.64, 1.00, 1.31, 'blocos de gelo empilhados na serragem com pinça', variantes=2)
def gelo(p, rng, i):
    p.bloco(-0.82, 0, -0.5, 0.82, 0.1, 0.5, 'WoodDark', 0.01)
    for y, lista in ((0.1, (-0.54, 0.0, 0.54)), (0.5, (-0.3, 0.26)), (0.9, (-0.05,))):
        for q, x in enumerate(lista):
            with p.frame(x, y, 0.02 * (q - 1), rng.uniform(-3, 3)): p.bloco(-0.25, 0.0, -0.42, 0.25, 0.385, 0.42, ('GlacierIce', 'Ice', 'Frost')[(q + i) % 3], 0.03)


@cid('pesca_caixa_isopor', 1.00, 0.71, 0.54, 'caixa de isopor aberta com peixe no gelo', variantes=2)
def isopor(p, rng, i):
    cor = ('LabWhite', 'PlasterSky')[i]
    for q in ((-0.5, 0, -0.35, 0.5, 0.06, 0.35), (-0.5, 0, -0.35, -0.44, 0.5, 0.35), (0.44, 0, -0.35, 0.5, 0.5, 0.35), (-0.44, 0, -0.35, 0.44, 0.5, -0.29), (-0.44, 0, 0.29, 0.44, 0.5, 0.35)): p.bloco(*q, cor)
    p.bloco(-0.44, 0.06, -0.29, 0.44, 0.4, 0.29, 'Ice')
    for q in range(5):
        with p.frame(0.03 * (q % 2), 0.43 + (q % 2) * 0.035, -0.2 + q * 0.1, rng.uniform(-9, 9), 0, 90 if q % 2 else -90): peixe(p, 0, 0, 0, 0.66, ('SteelGrayLight', 'ClothRed', 'RoofBlue')[(q + i) % 3])
    p.bloco(-0.48, 0.0, 0.352, 0.48, 0.05, 0.356, 'ClothBlue')


@cid('pesca_varal_peixe', 3.36, 1.44, 1.95, 'secadouro de peixe em jirau; comprido em x', solido=[(-1.6, 0, -0.62, 1.6, 1.8, 0.62)], centra='', fora=True, variantes=2)
def varalPeixe(p, rng, i):
    fm.livre(p)
    for x in (-1.55, 0, 1.55):
        for s in (-1, 1): p.cano([(x + s * 0.03, 0.02, s * 0.675), (x + s * 0.035, 0.95, s * 0.3), (x + s * 0.03, 1.93, -s * 0.1)], [0.05, 0.043, 0.034], ('LogLight', 'BarkLight')[s > 0], 9)
        p.cano([(x, 0.95, -0.44), (x, 0.955, 0.44)], 0.026, 'LogLight', 8)
        for q in range(4): p.cano([(x - 0.075, 1.62 + 0.02 * q, 0.05), (x, 1.63 + 0.02 * q, 0.075), (x + 0.075, 1.65 + 0.02 * q, 0.05), (x + 0.075, 1.65 + 0.02 * q, -0.05), (x, 1.63 + 0.02 * q, -0.075), (x - 0.075, 1.62 + 0.02 * q, -0.05)], 0.009, 'Rope', 5, fechado=True, em='d')
        for s in (-1, 1):
            for q in range(3): p.cano([(x + s * 0.035 + math.cos(math.tau * k / 8) * 0.055, 0.93 + 0.018 * q, s * 0.31 + math.sin(math.tau * k / 8) * 0.06) for k in range(8)], 0.008, 'Rope', 5, fechado=True, em='d')
    varas = ((1.74, 0.0, 11), (1.0, -0.36, 10), (1.0, 0.36, 10))
    for q, (y, z, n) in enumerate(varas): p.cano([(-1.67, y - 0.008, z), (-0.8, y + 0.006, z), (0.1, y - 0.004, z), (0.9, y + 0.006, z), (1.67, y - 0.006, z)], [0.022, 0.03, 0.031, 0.03, 0.021], 'DeadWood', 8)
    tons = (('KhakiLight', 'DuneLight'), ('PlasterPeach', 'PlasterCream'), ('WinterShade', 'EyeWhite'), ('DuneShadow', 'DuneLight'))
    for v, (y, z, n) in enumerate(varas):
        for q in range(n):
            if (q * 7 + i * 3 + v) % 9 == 4: continue
            x, (cor, barriga), c = -1.36 + 2.72 * q / (n - 1) + rng.uniform(-0.03, 0.03), tons[(q + i + v) % 4], rng.uniform(0.44, 0.54)
            if min(abs(x - u) for u in (-1.55, 0, 1.55)) < 0.1: x += 0.12
            p.cano([(x, y + 0.034, z), (x, y, z + 0.036), (x, y - 0.075, z + 0.004), (x, y, z - 0.036)], 0.0045, 'Rope', 4, fechado=True, em='d')
            with p.frame(x, y - 0.065 - c * 0.5, z, rng.uniform(-28, 28), -90, rng.uniform(-4, 4)): fm.peixeDe(p, 0, 0, 0, c, dorso=cor, meio=cor, barriga=barriga, barbatana='LogLight' if cor != 'WinterShade' else 'SteelGrayLight', deitado=False, lados=8, alto=0.3)


@cid('pesca_rede_teto', 2.92, 1.52, 0.83, 'rede e boias penduradas do teto', onde='teto', solido=None)
def redeTeto(p, rng, i):
    alto = lambda u, v: -0.1 - 0.62 * (1 - (2 * u - 1) ** 2) * (0.75 + 0.25 * math.sin(v * 5)) - 0.05 * math.sin(u * 9 + v * 4)
    ponto = lambda u, v: (-1.45 + 2.9 * u, alto(u, v), -0.75 + 1.5 * v)
    malha_rede(p, ponto, 10, 6, 'Verdigris', 0.01)
    for x in (-1.45, 1.45):
        for z in (-0.7, 0.7): p.cano([(x, 0, z), (x, -0.13, z)], 0.012, 'MetalDark', 4)
    for q in range(7):
        u, v = 0.12 + q * 0.125, 0.1 + 0.8 * ((q * 5) % 7) / 6
        x, y, z = ponto(u, v)
        p.bola((x, y - 0.07, z), 0.09, (cortica, branco, 'ClothRed')[q % 3], 1)


@cid('pesca_boias_parede', 1.24, 0.22, 1.00, 'boias coloridas em corda na parede; base a 1,2 m', onde='parede', solido=None, variantes=2)
def boiasParede(p, rng, i):
    p.bloco(-0.62, 1.12, 0, 0.62, 1.2, 0.05, 'WoodDark')
    for q in range(5):
        x, y = -0.5 + q * 0.25, 0.42 + 0.3 * ((q * 3 + i) % 4) / 3
        cor = ('ClothRed', 'ClothYellow', branco, cortica, 'ClothBlue')[(q + i) % 5]
        p.cano([(x, 1.14, 0.08), (x, y + 0.2, 0.12)], 0.01, corda, 4)
        p.torno([(0.02, -0.22), (0.09, -0.14), (0.1, 0.1), (0.05, 0.2), (0.015, 0.21)], lambda a, s, cor=cor: branco if a == 2 else cor, 8, (x, y, 0.12))


@cid('pesca_remos', 0.69, 0.21, 2.17, 'dois remos cruzados na parede', onde='parede', solido=None, variantes=3)
def remos(p, rng, i):
    for s in (-1, 1):
        a, c = (s * 0.32, 0.05, 0.05 + 0.03 * s + 0.03), (-s * 0.3, 2.2, 0.05 + 0.03 * s + 0.03)
        p.cano([a, c], 0.022, 'LogLight', 6)
        d = [a[q] + (c[q] - a[q]) * 0.26 for q in range(3)]
        p.barra(a, d, 0.15, 0.025, cores_barco[i][0 if s > 0 else 1])
    p.bloco(-0.1, 1.05, 0, 0.1, 1.15, 0.04, 'WoodDark')


@cid('pesca_motor', 0.72, 0.90, 1.44, 'motor de popa no cavalete de conserto', variantes=2)
def motorPopa(p, rng, i):
    cor = ('ClothBlue', 'HullRed')[i]
    for x in (-0.3, 0.3): p.barra((x, 0, -0.42), (x, 0.92, 0.0), 0.05, 0.06, 'WoodDark'); p.barra((x, 0, 0.42), (x, 0.92, 0.0), 0.05, 0.06, 'WoodDark')
    p.bloco(-0.36, 0.86, -0.05, 0.36, 1.04, 0.05, 'WoodLight', 0.01)
    p.bloco(-0.14, 0.86, 0.05, 0.14, 1.08, 0.12, 'MetalDark', 0.01)
    p.bloco(-0.15, 1.05, 0.06, 0.15, 1.42, 0.44, cor, 0.05)
    p.bloco(-0.158, 1.2, 0.1, 0.158, 1.26, 0.4, branco)
    p.bloco(-0.05, 0.3, 0.16, 0.05, 1.06, 0.32, 'SteelGrayDark', 0.02)
    p.bloco(-0.08, 0.52, 0.08, 0.08, 0.55, 0.42, 'SteelGrayDark')
    p.torno([(0.03, 0.1), (0.06, 0.16), (0.06, 0.36), (0.02, 0.42)], 'SteelGrayDark', 8, (0, 0.3, 0), 'z')
    for q in range(3):
        with p.frame(0, 0.3, 0.4, 0, 0, q * 120): p.bloco(-0.04, 0.05, -0.01, 0.04, 0.17, 0.01, 'Brass')
    p.cano([(0.0, 1.2, 0.08), (0.04, 1.25, -0.3)], 0.022, 'Rubber', 6)


@cid('pesca_carretel', 1.80, 1.16, 1.34, 'carretel grande de rede com boias')
def carretel(p, rng, i):
    for s in (-1, 1):
        p.barra((s * 0.82, 0, -0.52), (s * 0.82, 0.78, 0), 0.08, 0.09, 'WoodDark')
        p.barra((s * 0.82, 0, 0.52), (s * 0.82, 0.78, 0), 0.08, 0.09, 'WoodDark')
        p.bloco(s * 0.82 - 0.04, 0.0, -0.58, s * 0.82 + 0.04, 0.09, 0.58, 'WoodDark')
        p.torno([(0.56, s * 0.66 - 0.035), (0.56, s * 0.66 + 0.035)], 'WoodLight', 16, (0, 0.76, 0), 'x')
    p.torno([(0.05, -0.9), (0.05, 0.9)], 'MetalDark', 8, (0, 0.76, 0), 'x')
    p.torno([(0.34, -0.62), (0.45, -0.5), (0.41, -0.3), (0.47, -0.1), (0.42, 0.12), (0.46, 0.34), (0.42, 0.5), (0.36, 0.62)], lambda a, s: ('Verdigris', 'VerdigrisDark')[(a + s) % 2], 14, (0, 0.76, 0), 'x', liso=False)
    for q in range(9):
        a, x = q * 1.9, -0.52 + q * 0.13
        p.bola((x, 0.76 + math.cos(a) * 0.45, math.sin(a) * 0.45), 0.07, (cortica, branco)[q % 2], 1)


@cid('pesca_rede_dormir', 3.00, 1.04, 1.72, 'rede de dormir armada em dois mourões; comprida em x', solido=[(-1.5, 0, -0.1, -1.34, 1.7, 0.1), (1.34, 0, -0.1, 1.5, 1.7, 0.1)], centra='', variantes=3)
def redeDormir(p, rng, i):
    a, c = (('ClothYellow', 'ClothRed'), ('ClothBlue', branco), ('ClothPink', 'LabTeal'))[i]
    for s in (-1, 1):
        p.bloco(s * 1.42 - 0.06, 0, -0.06, s * 1.42 + 0.06, 1.72, 0.06, 'WoodDark', 0.012)
        p.bloco(s * 1.42 - 0.08, 0, -0.42, s * 1.42 + 0.08, 0.08, 0.42, 'WoodDark')
        p.barra((s * 1.42, 0.06, -0.38), (s * 1.42, 0.5, -0.03), 0.06, 0.06, 'WoodDark')
        p.barra((s * 1.42, 0.06, 0.38), (s * 1.42, 0.5, 0.03), 0.06, 0.06, 'WoodDark')
        for z in (-0.3, -0.1, 0.1, 0.3): p.cano([(s * 1.36, 1.55, 0), (s * 1.0, 1.08, z)], 0.009, corda, 3)
    n = 8
    for q in range(6):
        v0, v1 = -1 + q / 3, -1 + (q + 1) / 3
        linhas = []
        for k in range(n + 1):
            u = -1 + 2 * k / n
            larg, y = 0.34 + 0.16 * (1 - u * u), 0.5 + 0.58 * u * u
            linhas.append([(u, y + 0.34 * abs(v) ** 2 * (1 - 0.6 * u * u), v * larg) for v in (v0, v1)])
        p.folha(linhas, a if q % 2 else c, 0.012)
    for s in (-1, 1):
        for q in range(9):
            u = -0.88 + q * 0.22
            larg, y = 0.34 + 0.16 * (1 - u * u), 0.5 + 0.58 * u * u + 0.34 * (1 - 0.6 * u * u)
            p.prisma([(u - 0.08, y - 0.02), (u, y - 0.2), (u + 0.08, y - 0.02)], 'z', s * (larg + 0.012) - 0.005, s * (larg + 0.012) + 0.005, branco)


@cid('pesca_carteira', 1.20, 1.00, 0.78, 'carteira escolar dupla com banco; aluno olha para -z', variantes=2)
def carteira(p, rng, i):
    for x in (-0.5, 0.5):
        p.bloco(x - 0.03, 0, -0.48, x + 0.03, 0.05, 0.48, 'MetalDark')
        p.bloco(x - 0.025, 0.05, -0.32, x + 0.025, 0.7, -0.24, 'MetalDark')
        p.bloco(x - 0.025, 0.05, 0.3, x + 0.025, 0.42, 0.37, 'MetalDark')
    p.bloco(-0.6, 0.7, -0.5, 0.6, 0.75, 0.02, 'WoodLight', 0.012)
    p.bloco(-0.55, 0.52, -0.44, 0.55, 0.55, -0.06, 'PlankLight')
    p.bloco(-0.58, 0.42, 0.18, 0.58, 0.46, 0.5, 'WoodLight', 0.01)
    for x, c in ((-0.28, ('ClothRed', 'ClothBlue')[i]), (0.3, ('ClothYellow', 'PaintGreen')[i])):
        with p.frame(x, 0.752, -0.26, rng.uniform(-15, 15)):
            p.bloco(-0.12, 0, -0.16, 0.12, 0.022, 0.16, c)
            p.bloco(-0.09, 0.022, 0.02, 0.09, 0.025, 0.09, branco)
    p.cano([(0.02, 0.76, -0.36), (0.1, 0.76, -0.2)], 0.007, 'ClothYellow', 4)


@cid('pesca_teatro', 1.90, 0.68, 2.20, 'teatrinho de bonecos do contador de histórias; plateia em +z', frente=1.2)
def teatro(p, rng, i):
    p.bloco(-0.9, 0, -0.32, 0.9, 1.0, 0.3, 'TimberRed', 0.015)
    for q in range(5): p.bloco(-0.82 + q * 0.34, 0.12, 0.3, -0.56 + q * 0.34, 0.88, 0.318, ('ClothYellow', 'LabTeal')[q % 2])
    p.bloco(-0.95, 1.0, -0.34, 0.95, 1.06, 0.34, 'WoodLight')
    for s in (-1, 1): p.bloco(s * 0.86 - 0.07, 1.06, -0.3, s * 0.86 + 0.07, 1.95, 0.26, 'TimberRed')
    p.bloco(-0.79, 1.06, -0.28, 0.79, 1.93, -0.25, 'ClothNavy')
    for q in range(7): p.torno([(0.025, 0), (0.025, 0.006)], 'ClothYellow', 5, (-0.66 + q * 0.21, 1.35 + 0.42 * ((q * 3) % 5) / 4, -0.249), 'z')
    p.prisma([(-0.95, 1.93), (0.95, 1.93), (0.6, 2.13), (0, 2.2), (-0.6, 2.13)], 'z', 0.18, 0.28, 'ClothYellow')
    p.texto('TEATRO DO TIÃO', (0, 2.03, 0.286), 0.11, 'TimberRed', largura=1.3)
    for s in (-1, 1):
        for q in range(3):
            x = s * (0.74 - q * 0.1)
            p.prisma([(x - 0.06, 1.93), (x + 0.06, 1.93), (x + 0.05 + s * 0.05, 1.45), (x + 0.04 + s * 0.09, 1.08), (x - 0.05 + s * 0.09, 1.08), (x - 0.06 + s * 0.05, 1.45)], 'z', 0.1 + q * 0.012, 0.13 + q * 0.012, ('ClothRed', 'Velvet', 'ClothRed')[q])
    for x, c, chapeu in ((-0.24, 'PaintGreen', 'ClothBlack'), (0.26, 'ClothPink', 'Hay')):
        p.torno([(0.13, 1.06), (0.1, 1.22), (0.05, 1.34)], c, 8, (x, 0, 0.02))
        p.bola((x, 1.43, 0.02), 0.1, 'PlasterPeach', 1)
        p.torno([(0.15, 1.5), (0.15, 1.515), (0.08, 1.52), (0.07, 1.6)], chapeu, 8, (x, 0, 0.02))
        for s in (-1, 1): p.bola((x + s * 0.035, 1.45, 0.112), 0.014, 'EyeBlack', 0)


@cid('pesca_barco_votivo', 1.17, 3.05, 3.01, 'veleiro votivo pendurado no teto da capela; comprido em z', onde='teto', solido=None)
def barcoVotivo(p, rng, i):
    with p.frame(0, -3.0, 0):
        casco(p, 3.0, 0.95, 0.55, 'ClothBlue', 'TimberRed', branco, 0.3, bico=0.24, n=10, esp=0.04)
        p.cano([(0, 0.3, 0.1), (0, 2.1, 0.0)], [0.045, 0.025], 'WoodLight', 7)
        p.cano([(0, 0.62, 0.05), (0, 0.66, -1.25)], 0.025, 'WoodLight', 6)
        for lado, z0, z1, y0, y1 in ((0, 0.0, -1.2, 0.72, 2.0), (1, 0.14, 1.5, 0.75, 1.85)):
            linhas = []
            for q in range(5):
                t = q / 4
                y, larg = y0 + (y1 - y0) * t, (1 - t) ** 0.9
                linhas.append([(0.14 * math.sin(k / 3 * math.pi) * larg, y, z0 + (z1 - z0) * larg * k / 3) for k in range(4)])
            p.folha(linhas, branco if lado == 0 else 'PlasterCream', 0.01)
        for z in (-0.85, 0.85):
            for s in (-1, 1): p.cano([(s * 0.36, 0.6, z), (s * 0.1, 3.0, z * 0.6)], 0.01, corda, 4)
        for q in range(8): p.prisma([(0.0, 2.05 - q * 0.17), (0.0, 1.93 - q * 0.17), (0.12, 1.99 - q * 0.17)], 'z', 0.05 + q * 0.17, 0.056 + q * 0.17, ('ClothYellow', 'ClothRed', 'ClothPink', 'LabTeal')[q % 4])
        for s in (-1, 1):
            with p.frame(s * 0.46, 0.42, 0.62, s * 74): p.texto('NAVEGANTES', (0, 0, 0.012), 0.12, branco, largura=0.8)


@cid('pesca_santa', 1.50, 0.78, 2.95, 'nicho da padroeira com barquinho, conchas e velas', luz=(0, 1.45, 0.55), brilho=('TorchGlow', 5.0, 1.2))
def santa(p, rng, i):
    fm.livre(p)
    fm.chanfrado(p, -0.7, 0, -0.39, 0.7, 0.12, 0.39, 'CastleStoneLight', 0.02)
    p.bloco(-0.62, 0.11, -0.36, 0.62, 0.95, 0.33, 'PlasterWhite', 0.015)
    fm.chanfrado(p, -0.68, 0.93, -0.39, 0.68, 1.03, 0.38, 'CastleStoneLight', 0.022)
    for c in range(6):
        for l in range(4):
            x, y = -0.5 + c * 0.2, 0.2 + l * 0.185
            fm.chanfrado(p, x - 0.096, y - 0.088, 0.325, x + 0.096, y + 0.088, 0.34, ('EyeWhite', 'PlasterSky')[(c + l) % 2], 0.005)
            for q in range(4):
                a = math.tau * q / 4 + (math.pi / 4 if (c + l) % 2 else 0)
                u, v = math.cos(a), math.sin(a)
                fm.lamina(p, [[(x, y, 0.3412)], [(x + u * 0.032 - v * 0.017, y + v * 0.032 + u * 0.017, 0.3415), (x + u * 0.032 + v * 0.017, y + v * 0.032 - u * 0.017, 0.3415)], [(x + u * 0.07, y + v * 0.07, 0.3412)]], 'SlimeDark', em='d')
    n = 14
    arco = lambda r, z, base=1.03: [(r, base, z)] + [(math.cos(math.pi * q / n) * r, 2.18 + math.sin(math.pi * q / n) * r, z) for q in range(n + 1)] + [(-r, base, z)]
    p.aneis([arco(0.5, 0.0) + arco(0.62, 0.0)[::-1], arco(0.48, 0.05) + arco(0.64, 0.05)[::-1], arco(0.5, 0.08) + arco(0.62, 0.08)[::-1]], 'PlasterWhite', (True, True), False)
    p.aneis([arco(0.47, -0.36) + arco(0.61, -0.36)[::-1], arco(0.5, 0.02) + arco(0.61, 0.02)[::-1]], lambda a, k: 'PlasterSky' if k < n + 2 else 'PlasterWhite', (True, True), False)
    p.aneis([arco(0.49, -0.36), arco(0.49, -0.33)], 'PlasterSky')
    p.aneis([arco(0.6, -0.385), arco(0.615, -0.37), arco(0.615, -0.35)], 'PlasterWhite')
    for q in range(9):
        a = math.pi * (q + 0.5) / 9
        p.aneis([[(math.cos(b) * 0.3 * 0 + math.cos(a) * r, 2.16 + math.sin(a) * r, -0.33 + d) for b, r, d in ((0, 0.06, 0.0), (0, 0.42, 0.0), (0, 0.44, 0.03), (0, 0.06, 0.02))], [(math.cos(a + 0.09) * r, 2.16 + math.sin(a + 0.09) * r, -0.33 + d) for r, d in ((0.06, 0.0), (0.42, 0.0), (0.44, 0.012), (0.06, 0.012))]], 'PlasterCream')
    for q, (x, y) in enumerate(((-0.4, 1.95), (0.38, 2.02), (-0.36, 1.6), (0.4, 1.66), (-0.27, 1.82), (0.29, 1.82), (0.36, 1.36), (-0.4, 1.32))):
        for k in range(5): fm.lamina(p, [[(x + math.cos(math.tau * k / 5 + 1.57 - 0.6) * 0.013, y + math.sin(math.tau * k / 5 + 1.57 - 0.6) * 0.013, -0.328), (x + math.cos(math.tau * k / 5 + 1.57 + 0.6) * 0.013, y + math.sin(math.tau * k / 5 + 1.57 + 0.6) * 0.013, -0.328)], [(x + math.cos(math.tau * k / 5 + 1.57) * 0.036, y + math.sin(math.tau * k / 5 + 1.57) * 0.036, -0.328)]], 'Gold')
        p.torno([(0.013, 0), (0.008, 0.006)], 'Gold', 5, (x, y, -0.33), 'z')
    p.torno([(0.23, 1.03), (0.235, 1.05), (0.22, 1.09), (0.2, 1.12)], 'CastleStoneLight', 24, (0, 0, -0.08))
    for q in range(12):
        a = math.tau * q / 12
        fm.folhaViva(p, (math.sin(a) * 0.13, 1.105, -0.08 + math.cos(a) * 0.13), math.degrees(a), 0.1, 0.07, ('AquaShallow', 'WaterShallow', 'White')[q % 3], sobe=0.75, cai=0.45, n=3)
    with p.frame(0, 1.1, -0.08, 0, 0, 0, 1.18):
        fm.figura(p, 'EyeWhite', 'SlimeDark', 'PlasterSky', 'Skin', 'BarkDark', 'Gold', 'Gold', pose='bandeja')
        fm.coroa(p, 0, 0.952, 0.008, 0.052, 0.07, 'Gold', 'Red', 8)
        fm.aureola(p, 0, 0.915, -0.07, 0.15, 'Gold', 'AgedGold', 18)
        casco_ = lambda z, w, y0, y1: [(math.sin(a) * w, y1 - (y1 - y0) * max(0, math.cos(a)), z) for a in (math.pi / 2 * (k / 3 - 1) for k in range(7))] + [(w * 0.75, y1 - 0.006, z), (w * 0.55, y1 - 0.02, z), (-w * 0.55, y1 - 0.02, z), (-w * 0.75, y1 - 0.006, z)]
        with p.frame(0, 0.612, 0.172, 90, 0, 0, 1.0):
            p.aneis([casco_(*q) for q in ((-0.085, 0.012, 0.018, 0.046), (-0.06, 0.026, 0.004, 0.04), (0.0, 0.032, 0.0, 0.036), (0.05, 0.024, 0.006, 0.042), (0.09, 0.004, 0.024, 0.056))], lambda a, k: 'HullRed' if k in (2, 3) else 'EyeWhite' if k < 6 else 'WoodLight', (True, True), True)
            p.cano([(0, 0.015, 0.0), (0, 0.16, 0.0)], [0.0035, 0.002], 'WoodDark', 6)
            fm.lamina(p, [[(0, 0.15, 0.002), (0, 0.15, 0.004)], [(0.012, 0.1, 0.004), (0.01, 0.1, 0.042)], [(0.004, 0.05, 0.004), (0.004, 0.05, 0.066)]], 'EyeWhite')
            fm.lamina(p, [[(0, 0.14, -0.002)], [(0.008, 0.09, -0.004), (0.008, 0.09, -0.032)], [(0.002, 0.052, -0.004), (0.002, 0.052, -0.056)]], 'BlossomYellow')
    for x, h, z in ((-0.52, 0.2, 0.26), (-0.42, 0.13, 0.3), (0.44, 0.22, 0.28), (0.54, 0.12, 0.3), (-0.33, 0.09, 0.29)): fm.vela(p, x, 1.03, z, h, 0.026)
    for s in (-1, 1):
        fm.balde(p, s * 0.6 if s > 0 else -0.6, 1.03, 0.12, 0.055, 0.13, 'EyeWhite', 'SlimeDark')
        fm.buque(p, s * 0.6, 1.08, 0.12, 0.26, 'rosa' if s > 0 else 'margarida', 1 if s > 0 else 0, 6, 0.08, 3 + s, 0.85)
    for q in range(15):
        a = math.pi * (q + 0.5) / 15
        x, y = math.cos(a) * 0.57, 2.18 + math.sin(a) * 0.57
        with p.frame(x, y, 0.078, 0, 0, math.degrees(a) - 90):
            tom = ('PlasterPeach', 'PlasterPink', 'CharFur')[q % 3]
            for k in range(5): fm.lamina(p, [[(0, -0.03, 0.0)], [(math.sin((k - 2.4) * 0.42) * 0.05, -0.03 + math.cos((k - 2.4) * 0.42) * 0.05, 0.014), (math.sin((k - 1.6) * 0.42) * 0.05, -0.03 + math.cos((k - 1.6) * 0.42) * 0.05, 0.014)], [(math.sin((k - 2) * 0.42) * 0.062, -0.03 + math.cos((k - 2) * 0.42) * 0.062, 0.006)]], tom, em='d')
    p.barra((0, 2.8, 0.03), (0, 2.95, 0.03), 0.03, 0.03, 'AgedGold')
    p.bloco(-0.045, 2.875, 0.016, 0.045, 2.902, 0.044, 'AgedGold')
    for q in range(5):
        a = math.tau * q / 5 + 1.57
        p.cano([(-0.18, 1.045, 0.3), (-0.18 + math.cos(a) * 0.03, 1.048, 0.3 + math.sin(a) * 0.03), (-0.18 + math.cos(a) * 0.062, 1.038, 0.3 + math.sin(a) * 0.062)], [0.017, 0.014, 0.004], 'BruteLight', 6)
    p.torno([(0.035, 0), (0.028, 0.02), (0.03, 0.03), (0.018, 0.05), (0.02, 0.058), (0.004, 0.09)], 'PlasterPeach', 9, (0.2, 1.06, 0.3), 'x')


@cid('pesca_casco_obra', 4.08, 9.57, 3.69, 'casco de barco em construção no berço; proa em +z', solido=[(-1.5, 0, -4.6, 1.5, 2.3, 2.6), (-0.8, 0, 2.6, 0.8, 2.8, 4.4)], centra='', fora=True)
def cascoObra(p, rng, i):
    L, W, H = 9.2, 3.5, 2.1
    base = 0.62

    def meia(t): return W / 2 * ((0.72 + 0.28 * math.sin(min(1, t / 0.42) * math.pi / 2)) if t < 0.42 else math.cos(((t - 0.42) / 0.58) ** 1.7 * math.pi / 2))

    def corte(t, s, n=7):
        w, sobe = max(0.05, meia(t)), 0.0 if t < 0.72 else 1.5 * ((t - 0.72) / 0.28) ** 2
        alto = H + 0.8 * max(0, (t - 0.45) / 0.55) ** 2
        return [(s * w * math.sin(min(1, q / (n - 1) * 1.15) * math.pi / 2) ** 0.75, base + sobe + (alto - sobe) * (q / (n - 1)) ** 1.55, -L / 2 + L * t) for q in range(n)]
    p.barra((0, base - 0.08, -L / 2 - 0.1), (0, base - 0.08, L * 0.24), 0.2, 0.24, 'WoodDark')
    p.cano([(0, base - 0.06, L * 0.22), (0, base + 0.55, L * 0.42), (0, base + 1.9, L * 0.485), (0, base + H + 0.95, L * 0.51)], [0.13, 0.12, 0.1, 0.09], 'WoodDark', 6)
    for q in range(12):
        t = 0.02 + q * 0.083
        for s in (-1, 1): p.cano(corte(t, s), 0.055, 'LogLight', 5)
    for fila, (v0, v1) in enumerate(((0.05, 0.2), (0.2, 0.35), (0.35, 0.5), (0.86, 1.0))):
        for s in (-1, 1):
            fim = 1.0 if fila in (0, 3) else (0.8 if s > 0 else 0.55) - fila * 0.09
            n = 10
            linhas = []
            for q in range(n + 1):
                t = max(0.0, min(0.985, fim * q / n))
                c = [Vector(v) for v in corte(t, s, 21)]
                a, d = c[round(v0 * 20)], c[round(v1 * 20)]
                fora = Vector((s * 0.07, -0.02, 0))
                linhas.append([a + fora, d + fora] if s > 0 else [d + fora, a + fora])
            p.folha(linhas, ('PlankLight', 'WoodLight', 'PlankDark', 'ClothBlue')[fila], 0.045, liso=False)
    for z in (-3.6, -0.6, 2.0):
        p.bloco(-1.5, 0, z - 0.14, 1.5, 0.26, z + 0.14, 'WoodDark')
        p.bloco(-0.22, 0.26, z - 0.12, 0.22, base - 0.2, z + 0.12, 'WoodDark')
        for s in (-1, 1): p.barra((s * 1.85, 0.02, z), (s * 1.42, 1.62, z), 0.13, 0.13, 'LogLight')
    for z in (-3.4, -1.4, 0.8): p.bloco(-meia(z / L + 0.5) + 0.05, base + 1.35, z - 0.12, meia(z / L + 0.5) - 0.05, base + 1.42, z + 0.12, 'WoodLight')
    for s in (-1, 1):
        for q, z in enumerate((-2.5, -1.6, 0.2)): p.bola((s * 1.86, 0.03, z), (0.16, 0.05, 0.22), 'WoodLight', 1, treme=0.2, em='d')


@cid('pesca_casco_virado', 2.37, 6.28, 1.72, 'barco virado nos cavaletes, meio pintado; comprido em z', solido=[(-1.05, 0, -2.9, 1.05, 1.5, 2.2), (-0.55, 0, 2.2, 0.55, 1.2, 3.0)], centra='', fora=True, variantes=2)
def cascoVirado(p, rng, i):
    cor, fundo = (('ClothYellow', 'ClothRed'), ('LabTeal', 'ClothOrange'))[i]
    with p.frame(0, 1.62, 0, 0, 0, 180): casco(p, 6.2, 2.3, 0.95, cor, fundo, branco, 0.5, bico=0.0, n=14, esp=0.06)
    for z in (-1.9, 1.4):
        p.bloco(-1.15, 0.5, z - 0.07, 1.15, 0.64, z + 0.07, 'WoodDark')
        for s in (-1, 1):
            p.barra((s * 0.95, 0, z - 0.32), (s * 0.9, 0.56, z), 0.08, 0.08, 'WoodDark')
            p.barra((s * 0.95, 0, z + 0.32), (s * 0.9, 0.56, z), 0.08, 0.08, 'WoodDark')
    p.bloco(-0.035, 1.58, -2.7, 0.035, 1.72, 1.9, 'WoodLight')


@cid('pesca_canoa', 0.95, 5.08, 0.81, 'canoa de um pau só, pintada; água em y 0,2', solido=[(-0.42, 0, -2.2, 0.42, 0.42, 2.0)], centra='', fora=True, variantes=4)
def canoa(p, rng, i):
    cor, faixa = cores_barco[i]
    casco(p, 5.0, 0.92, 0.5, cor, faixa, faixa, 0.12, popa=0.35, bico=0.28, n=12, esp=0.05)
    for z in (-1.4, 0.4): p.bloco(-0.4, 0.36, z - 0.11, 0.4, 0.4, z + 0.11, 'WoodLight')
    p.barra((0.12, 0.44, -1.7), (0.05, 0.5, 0.5), 0.04, 0.04, 'LogLight', em='d')
    p.barra((0.05, 0.5, 0.5), (0.03, 0.52, 1.05), 0.14, 0.025, faixa, em='d')


@cid('pesca_jangada', 4.67, 5.41, 6.21, 'jangada de vela no raso ou na areia; proa em +z', solido=[(-0.85, 0, -2.6, 0.85, 0.42, 2.6)], pegada=(-1.0, 0, -2.8, 1.0, 1.0, 2.8), centra='', fora=True, variantes=2)
def jangada(p, rng, i):
    vela = ('PlasterCream', 'ClothOrange')[i]
    for q in range(6):
        x = -0.75 + q * 0.3
        p.cano([(x, 0.16, -2.7 + abs(x) * 0.3), (x, 0.16, 2.0 - abs(x) * 0.4), (x * 0.9, 0.36, 2.75 - abs(x) * 0.5)], [0.15, 0.15, 0.1], 'LogLight', 7)
    for z in (-1.7, 0.1, 1.3): p.bloco(-0.85, 0.29, z - 0.06, 0.85, 0.4, z + 0.06, 'WoodDark')
    p.bloco(-0.55, 0.4, -1.95, 0.55, 0.78, -1.75, 'WoodLight', 0.01)
    p.bloco(-0.5, 0.4, 0.5, 0.5, 0.66, 0.76, 'WoodDark', 0.01)
    p.cano([(0, 0.3, 0.7), (0.0, 3.4, 0.5), (0.0, 6.2, -0.3)], [0.075, 0.06, 0.03], 'LogLight', 7)
    p.cano([(0.04, 0.95, 0.6), (2.3, 1.25, -2.4)], 0.045, 'LogLight', 6)
    linhas = []
    for q in range(8):
        t = q / 7
        y, z0 = 1.05 + 5.0 * t, 0.62 - 0.9 * t ** 2
        larg = (1 - t) ** 0.8
        linhas.append([(2.2 * larg * k / 4 + 0.05, y + 0.25 * larg * k / 4, z0 - 2.9 * larg * k / 4 + 0.42 * math.sin(k / 4 * math.pi) * larg) for k in range(5)])
    for a, c, cor in ((0, 2, vela), (2, 3, ('ClothRed', branco)[i]), (3, 7, vela)): p.folha(linhas[a:c + 1], cor, 0.014)
    p.torno([(0.14, 0.4), (0.18, 0.62), (0.1, 0.66)], 'Hay', 9, (0.42, 0, -0.7), em='d')


@cid('pesca_coqueiro', 8.80, 7.52, 8.10, 'coqueiro torto de praia', solido=[(-0.24, 0, -0.24, 0.24, 2.6, 0.24)], pegada=(-0.35, 0, -0.35, 0.35, 1.0, 0.35), centra='', fora=True, variantes=4)
def coqueiroPraia(p, rng, i): fm.coqueiroDe(p, (6.7, 5.6, 6.2, 4.6)[i], (1.5, 0.8, 1.8, 0.5)[i], (20, 150, 250, 90)[i], 80 + i, 12, 2.8, 9, 6, i % 2, tons=('DeadWood', 'BarkDark', 'BarkGray'), r=0.18)


@cid('pesca_trave', 3.84, 1.12, 2.01, 'gol de várzea com rede; campo em +z', solido=[(-1.9, 0, 0.4, -1.76, 2.3, 0.54), (1.76, 0, 0.4, 1.9, 2.3, 0.54), (-1.9, 2.18, 0.4, 1.9, 2.3, 0.54)], centra='', fora=True)
def trave(p, rng, i):
    for s in (-1, 1): p.cano([(s * 1.83, 0, 0.47), (s * 1.83, 2.24, 0.47)], 0.055, 'LogLight', 7)
    p.cano([(-1.92, 2.24, 0.47), (1.92, 2.24, 0.47)], 0.055, 'LogLight', 7)
    fundo = lambda u, v: (-1.83 + 3.66 * u, 2.22 * (1 - v), 0.45 - 1.0 * math.sin(min(1, v * 1.3) * math.pi / 2))
    malha_rede(p, fundo, 12, 6, branco, 0.009, 'd')


@cid('pesca_lanterna', 0.23, 1.07, 3.30, 'mourão com lanterna de barco, para passarela', solido=[(-0.09, 0, -0.09, 0.09, 3.0, 0.09)], pegada=(-0.12, 0, -0.12, 0.12, 3.0, 0.12), centra='', fora=True, luz=(0, 2.6, 0.42), brilho=('TorchGlow', 11.0, 2.4))
def lanternaPoste(p, rng, i):
    p.cano([(0, -0.6, 0), (0, 3.22, 0)], [0.1, 0.075], 'WoodDark', 7)
    p.torno([(0.1, 3.2), (0.03, 3.3)], 'WoodLight', 7)
    p.barra((0, 2.98, 0), (0, 2.98, 0.5), 0.06, 0.07, 'WoodDark')
    p.barra((0, 2.62, 0.02), (0, 2.94, 0.34), 0.05, 0.05, 'WoodDark')
    p.cano([(0, 2.95, 0.42), (0, 2.82, 0.42)], 0.01, 'MetalDark', 4)
    p.torno([(0.03, 2.83), (0.12, 2.76), (0.12, 2.73)], 'ClothRed', 8, (0, 0, 0.42))
    p.torno([(0.085, 2.5), (0.1, 2.62), (0.085, 2.73)], 'TorchGlow', 8, (0, 0, 0.42), em='g')
    p.torno([(0.11, 2.45), (0.11, 2.5)], 'MetalDark', 8, (0, 0, 0.42))


@cid('pesca_covo', 0.91, 1.53, 0.91, 'covo de taquara para peixe', fora=True, variantes=2)
def covo(p, rng, i):
    for q in range(5):
        z = -0.75 + q * 0.375
        r = 0.44 - 0.05 * abs(q - 2)
        p.cano([(math.cos(math.tau * k / 12) * r, 0.47 + math.sin(math.tau * k / 12) * r, z) for k in range(12)], 0.02, 'WoodDark', 4, fechado=True)
    for k in range(16):
        a = math.tau * k / 16
        p.cano([(math.cos(a) * (0.44 - 0.05 * abs(q - 2)), 0.47 + math.sin(a) * (0.44 - 0.05 * abs(q - 2)), -0.75 + q * 0.375) for q in range(5)], 0.014, ('Hay', 'KhakiLight')[k % 2], 3)
    for k in range(8):
        a = math.tau * k / 8
        p.cano([(math.cos(a) * 0.34, 0.47 + math.sin(a) * 0.34, 0.75), (math.cos(a) * 0.1, 0.47 + math.sin(a) * 0.1, 0.15)], 0.012, 'Hay', 3)


@cid('pesca_muamba', 1.87, 1.08, 1.56, 'caixas de contrabando: rádios, garrafas e pacotes com selo raspado', variantes=2)
def muamba(p, rng, i):
    for x0, y0, z0, w, h, d, c in ((-0.93, 0, -0.55, 0.9, 0.62, 0.7, 'PlankLight'), (0.02, 0, -0.55, 0.9, 0.55, 0.75, 'KhakiDark'), (-0.8, 0.62, -0.5, 0.75, 0.5, 0.6, 'KhakiDark'), (0.12, 0.55, -0.52, 0.7, 0.45, 0.6, 'PlankLight')):
        p.bloco(x0, y0, z0, x0 + w, y0 + h, z0 + d, c, 0.01)
        if c == 'PlankLight':
            for t in range(3): p.bloco(x0 - 0.012, y0 + 0.04 + t * h / 3, z0 - 0.012, x0 + w + 0.012, y0 + 0.12 + t * h / 3, z0 + d + 0.012, 'WoodLight')
        else: p.bloco(x0 + w * 0.44, y0 + 0.012, z0 - 0.02, x0 + w * 0.56, y0 + h + 0.02, z0 + d + 0.02, 'KhakiLight')
    p.bloco(-0.7, 1.12, -0.42, -0.2, 1.45, -0.18, 'ClothBlack', 0.015)
    p.bloco(-0.68, 1.16, -0.181, -0.44, 1.4, -0.172, 'SteelGrayDark')
    p.cano([(-0.24, 1.44, -0.3), (-0.1, 1.55, -0.34)], 0.006, 'MetalLight', 4)
    for q in range(4): p.torno([(0.045, 0), (0.048, 0.16), (0.018, 0.22), (0.018, 0.29)], ('PaintGreen', 'Brass')[q % 2], 7, (0.24 + q * 0.13, 1.0, -0.25))
    for q in range(5):
        with p.frame(-0.55 + q * 0.27, 0.0 + 0.13 * (q % 2 == 1) * 0, 0.4, rng.uniform(-15, 15)): p.bloco(-0.12, 0, -0.09, 0.12, 0.13, 0.09, ('ClothOlive', 'Canvas')[q % 2], 0.012)


@cid('pesca_telescopio', 0.46, 0.93, 1.46, 'luneta de vigia de cardume no pedestal; observador em -z', frente=0.0)
def luneta(p, rng, i):
    p.torno([(0.24, 0), (0.24, 0.04), (0.07, 0.1), (0.055, 1.15), (0.09, 1.2)], 'PaintGreen', 10)
    p.torno([(0.05, -0.42), (0.065, -0.38), (0.065, 0.0), (0.085, 0.02), (0.085, 0.45), (0.1, 0.46), (0.1, 0.5)], lambda a, s: 'Brass' if a != 3 else 'WoodDark', 12, (0, 1.36, 0), 'z')
    p.torno([(0.085, 0.501), (0.08, 0.504)], 'CharLens', 12, (0, 1.36, 0), 'z')
    for s in (-1, 1): p.bloco(s * 0.1 - 0.015, 1.18, -0.05, s * 0.1 + 0.015, 1.42, 0.05, 'PaintGreen')


@cid('pesca_corda', 0.87, 0.82, 0.25, 'rolo de cabo grosso', solido=None, fora=True, variantes=2)
def corda_rolo(p, rng, i):
    for q in range(3): p.cano([(math.cos(math.tau * k / 14) * (0.36 - 0.02 * q), 0.05 + q * 0.08, math.sin(math.tau * k / 14) * (0.36 - 0.02 * q)) for k in range(14)], 0.045, ('Rope', 'KhakiLight')[i], 5, fechado=True)
    p.cano([(0.36, 0.05, 0), (0.42, 0.045, 0.2), (0.3, 0.045, 0.4)], 0.04, ('Rope', 'KhakiLight')[i], 5)


@cid('pesca_garrafao', 0.40, 0.27, 0.34, 'garrafão com navio dentro', onde='tampo')
def garrafao(p, rng, i):
    p.bloco(-0.2, 0, -0.08, 0.2, 0.05, 0.08, 'WoodDark')
    p.bloco(-0.13, 0.12, -0.03, 0.13, 0.17, 0.03, 'WoodDark')
    for x in (-0.06, 0.05): p.prisma([(x - 0.05, 0.18), (x + 0.05, 0.18), (x + 0.03, 0.29), (x - 0.03, 0.29)], 'z', -0.004, 0.004, branco)
    p.torno([(0.1, -0.2), (0.14, -0.16), (0.14, 0.08), (0.05, 0.16), (0.04, 0.2)], 'Glass', 12, (0, 0.2, 0), 'x', em='v')


grupos = {
    'pesca_a': ['pesca_bilro', 'pesca_renda', 'pesca_mesa_limpeza', 'pesca_gelo', 'pesca_caixa_isopor', 'pesca_boias_parede', 'pesca_remos', 'pesca_motor', 'pesca_carretel', 'pesca_rede_dormir'],
    'pesca_b': ['pesca_carteira', 'pesca_teatro', 'pesca_barco_votivo', 'pesca_santa', 'pesca_covo', 'pesca_muamba', 'pesca_telescopio', 'pesca_corda', 'pesca_garrafao', 'pesca_rede_teto'],
    'pesca_c': ['pesca_varal_peixe', 'pesca_canoa', 'pesca_casco_virado', 'pesca_trave', 'pesca_lanterna'],
    'pesca_d': ['pesca_casco_obra', 'pesca_jangada', 'pesca_coqueiro']}


if __name__ == '__main__': trabalha(__file__, grupos)
