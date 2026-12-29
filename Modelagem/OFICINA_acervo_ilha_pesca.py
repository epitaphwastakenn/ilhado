from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma import coqueiroDe
from OFICINA_acervo_cidade_rua import casco
import OFICINA_acervo_forma as fm
from OFICINA_acervo_mecanica import Casco, amarracao, balde, barrote, chanfro, cordel, curvado, eixo_de, gomo, lenho, manopla, motor_popa, palha, parafuso, peixinho, rede_de_balanco, remo, rolo, texto_curvo, torneado, viga_curva, vigia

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


@cid('pesca_bilro', 0.72, 0.62, 1.07, 'almofada de renda de bilro no cavalete; rendeira em +z', frente=0.7, variantes=2, centra='')
def bilro(p, rng, i):
    for s in (-1, 1):
        for z in (-1, 1): barrote(p, (s * 0.31, 0, z * 0.27), (s * 0.27, 0.66, -z * 0.11), 0.034, 0.05, ('WoodDark', 'PlankDark')[z > 0], 0.008)
        parafuso(p, (s * 0.31, 0.45, 0.0), 'x', 0.014, 0.012, 'Brass', 'd', s)
    for z, y in ((0.0, 0.42), ): p.cano([(-0.28, y, z), (0.28, y, z)], 0.017, 'WoodLight', 9)
    cor = ('BlossomPink', 'PlasterSky')[i]
    perfil = [(0.02, -0.35), (0.09, -0.345), (0.15, -0.325), (0.19, -0.27), (0.205, -0.15), (0.207, 0.0), (0.205, 0.15), (0.19, 0.27), (0.15, 0.325), (0.09, 0.345), (0.02, 0.35)]
    torneado(p, perfil, ('ClothPink', 'ClothBlue')[i], (0, 0.82, 0), 'x', 22, liso=True)
    for s in (-1, 1): torneado(p, [(0.02, s * 0.35 - 0.012), (0.035, s * 0.35 - 0.006), (0.035, s * 0.35 + 0.004), (0.015, s * 0.35 + 0.01)], 'BlossomYellow', (0, 0.82, 0), 'x', 12)
    sup = lambda x, g, r=0.209: Vector((x, 0.82 + math.cos(math.radians(g)) * r, math.sin(math.radians(g)) * r))
    p.folha([[sup(-0.12 + 0.24 * k / 4, g, 0.2115) for k in range(5)] for g in range(-60, 61, 12)][::-1], 'PlasterOchre', 0.003)
    for g in range(-58, 21, 13):
        for k in range(5):
            x = -0.096 + 0.048 * k
            o = sup(x, g, 0.216)
            for q in range(4):
                a, b_ = math.tau * q / 4, math.tau * (q + 1) / 4
                p.cano([sup(x + math.cos(a) * 0.02, g + math.sin(a) * 5.2, 0.2155), sup(x + math.cos(b_) * 0.02, g + math.sin(b_) * 5.2, 0.2155)], 0.0028, 'EyeWhite', 3, em='d', tampas=(False, False))
    for q in range(11):
        x = -0.1 + q * 0.02
        o = sup(x, 24 + 3 * (q % 2), 0.215)
        p.cano([o, sup(x, 24 + 3 * (q % 2), 0.235)], 0.0018, 'SteelGrayLight', 4, em='d')
        p.bola(tuple(sup(x, 24 + 3 * (q % 2), 0.238)), 0.0065, ('HullRed', 'BlossomYellow', 'BossReserved07')[q % 3], 0, em='d')
    for q in range(10):
        x = -0.135 + q * 0.03
        g, y1 = 24, 0.66 - 0.035 * (q % 3)
        a, m = sup(-0.09 + q * 0.02, g, 0.214), sup(x, 62, 0.216)
        b_ = Vector((x * 1.05, y1, 0.228))
        p.cano([a, m, b_], 0.0022, 'EyeWhite', 4, em='d')
        torneado(p, [(0.004, 0.0), (0.0095, -0.006), (0.0055, -0.016), (0.0055, -0.055), (0.009, -0.065), (0.0145, -0.08), (0.013, -0.098), (0.004, -0.108)][::-1], ('WoodLight', 'LogEnd', 'WoodDark')[q % 3], tuple(b_), 'y', 9, liso=True)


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


@cid('pesca_mesa_limpeza', 2.00, 0.84, 1.20, 'mesa de limpar peixe com tábua, facas e balde', frente=0.7, tampos=((0.92, 0.2, 0.95, -0.3, 0.3),), centra='')
def mesaLimpeza(p, rng, i):
    for x in (-0.92, 0.92):
        for z in (-0.34, 0.34):
            p.cano([(x, 0.02, z), (x, 0.88, z)], 0.026, 'SteelGrayLight', 10)
            torneado(p, [(0.036, 0), (0.036, 0.02), (0.02, 0.04)], 'DrillIron', (x, 0, z), 'y', 10)
    chanfro(p, -1.0, 0.88, -0.4, 1.0, 0.92, 0.4, 'SteelGrayLight', 0.009)
    for z0, z1, y1 in ((-0.41, -0.385, 1.2), (0.385, 0.4, 0.935)): chanfro(p, -1.0, 0.9, z0, 1.0, y1, z1, 'SteelGrayLight')
    chanfro(p, -0.94, 0.22, -0.36, 0.94, 0.245, 0.36, 'MetalPlate')
    for x in (-0.92, 0.92): p.cano([(x, 0.24, -0.34), (x, 0.24, 0.34)], 0.018, 'SteelGrayLight', 8)
    chanfro(p, -0.88, 0.92, -0.25, -0.08, 0.955, 0.27, 'PlankLight', 0.01)
    chanfro(p, -0.16, 0.954, -0.05, -0.12, 0.962, 0.07, 'WoodDark', em='d')
    peixinho(p, (-0.5, 0.995, 0.12), 0.62, 'SteelGrayLight', 'EyeWhite', 84, (0, 82), 'k')
    peixinho(p, (-0.52, 0.99, -0.12), 0.54, 'Denim', 'EyeWhite', 97, (0, 82), 'k')
    for x, z, g in ((0.03, 0.12, 8), (0.11, 0.1, -4)):
        with p.frame(x, 0.922, z, g):
            p.aneis([[(-0.014 - a, 0.002, zz), (0.012, 0.002, zz), (0.012, 0.007, zz), (-0.014 - a, 0.004, zz)] for zz, a in ((0.0, 0.0), (-0.12, 0.008), (-0.19, 0.002), (-0.225, -0.018))], 'SteelGrayLight')
            chanfro(p, -0.013, 0.0, 0.0, 0.013, 0.02, 0.11, ('WoodDark', 'HullRed')[g < 0])
    p.cano([(0.5, 1.12, -0.38), (0.5, 1.12, -0.3), (0.5, 1.18, -0.24), (0.5, 1.18, -0.12), (0.5, 1.1, -0.08)], 0.014, 'SteelGrayLight', 9, 0.05)
    torneado(p, [(0.026, -0.39), (0.026, -0.36)], 'SteelGrayDark', (0.5, 1.12, 0), 'z', 12)
    manopla(p, (0.5, 1.175, -0.33), 0.032, 'y', 'BossReserved07', 0.006, 4)
    p.cano([(0.5, 1.12, -0.33), (0.5, 1.175, -0.33)], 0.008, 'SteelGrayLight', 7)
    for x, c, cheio in ((-0.6, 'BossReserved07', 'GlacierIce'), (-0.08, 'JumpOrange', None), (0.48, 'BossReserved07', 'AquaShallow')): balde(p, x, 0.245, 0.0, 0.17, 0.3, c, agua=cheio)
    for q in range(3): peixinho(p, (-0.6 + 0.05 * (q - 1), 0.5, 0.02 * q), 0.26, 'SteelGrayLight', giro=q * 50, tomba=(-38, 60))


@cid('pesca_gelo', 1.64, 1.00, 1.31, 'blocos de gelo empilhados na serragem com pinça', variantes=2, centra='')
def gelo(p, rng, i):
    for x in (-0.6, 0, 0.6): chanfro(p, x - 0.06, 0, -0.48, x + 0.06, 0.06, 0.48, 'WoodDark', 0.01)
    for q in range(6): chanfro(p, -0.82, 0.055, -0.5 + q * 0.167 + 0.004, 0.82, 0.095, -0.5 + (q + 1) * 0.167 - 0.004, ('PlankDark', 'WoodDark')[q % 2])
    def bloco_(x, y, z, g, w, h, d, cor):
        with p.frame(x, y, z, g):
            j = lambda: rng.uniform(-0.012, 0.012)
            cantos = [(-1, -1), (-0.3, -1.03), (0.4, -0.98), (1, -1), (1.03, 0.1), (1, 1), (0.35, 1.02), (-0.4, 0.98), (-1, 1), (-0.98, -0.2)]
            desvio = [(j(), j()) for _ in cantos]
            p.aneis([[(a * (w / 2 - e) + desvio[k][0], yy, b_ * (d / 2 - e) + desvio[k][1]) for k, (a, b_) in enumerate(cantos)] for yy, e in ((0, 0.018), (0.02, 0.0), (h * 0.55, 0.008), (h - 0.022, 0.002), (h, 0.024))], cor)
            for q in range(5):
                a = Vector((rng.uniform(-0.25, 0.25) * w, h + 0.001, rng.uniform(-0.35, 0.35) * d))
                g_ = rng.uniform(0, math.tau)
                barrote(p, a, a + Vector((math.cos(g_), 0, math.sin(g_))) * rng.uniform(0.05, 0.1), 0.007, 0.004, 'EyeWhite', em='d')
    for y, lista in ((0.095, (-0.54, 0.0, 0.54)), (0.485, (-0.29, 0.27))):
        for q, x in enumerate(lista): bloco_(x, y, 0.02 * (q - 1), rng.uniform(-3, 3), 0.51, 0.385, 0.8, ('GlacierIce', 'Ice', 'Frost')[(q + i + (y > 0.2)) % 3])
    bloco_(-0.05, 0.875, 0.0, 6, 0.5, 0.36, 0.76, ('Ice', 'GlacierIce')[i])
    palha(p, lambda: ((rng.uniform(-0.72, 0.72), 0.098, rng.choice((-1, 1)) * rng.uniform(0.425, 0.44)), (0, 1, 0)), 40, rng, 0.055, ('PlankLight', 'DesertSandDark', 'LogLight'))
    with p.frame(0.36, 0.875, 0.1, 25):
        for s in (-1, 1):
            p.cano(curvado([(s * 0.02, 0.02 + 0.012 * (s > 0), -0.2), (-s * 0.0, 0.02 + 0.012 * (s > 0), -0.04), (s * 0.14, 0.02 + 0.012 * (s > 0), 0.08), (s * 0.13, 0.02 + 0.012 * (s > 0), 0.2), (s * 0.05, 0.02 + 0.012 * (s > 0), 0.25)], 3), [0.011] * 11 + [0.008, 0.003], 'SteelGrayDark', 7)
            p.cano([(s * 0.02, 0.026, -0.16), (s * 0.03, 0.026, -0.27)], 0.016, 'HullRed', 8)
        p.cano([(0, 0.004, -0.04), (0, 0.045, -0.04)], 0.014, 'SteelGrayLight', 9)


@cid('pesca_caixa_isopor', 1.00, 0.71, 0.56, 'caixa de isopor aberta com peixe no gelo', variantes=2, centra='')
def isopor(p, rng, i):
    cor = ('EyeWhite', 'BorealFur')[i]
    fora = lambda y, e: [(x, y, z) for x, z in redondo(0.98 - e * 2, 0.68 - e * 2, 0.05 if e < 0.05 else 0.03, 3)]
    p.aneis([fora(0, 0.03), fora(0.012, 0.018), fora(0.42, 0.0), fora(0.43, 0.012), fora(0.47, 0.012), fora(0.475, 0.0), fora(0.5, 0.0), fora(0.5, 0.055), fora(0.1, 0.07)], cor, (True, True))
    p.aneis([fora(0.16, 0.0115), fora(0.163, 0.008), fora(0.237, 0.004), fora(0.24, 0.0075)], 'BossReserved07', (False, False))
    p.texto('PESCADO FRESCO', (0, 0.2, 0.3365), 0.05, 'EyeWhite', em='d', largura=0.7)
    for s in (-1, 1): p.cano([(s * 0.48, 0.38, -0.1), (s * 0.496, 0.33, -0.07), (s * 0.496, 0.33, 0.07), (s * 0.48, 0.38, 0.1)], 0.01, 'Rope', 6, 0.02)
    p.aneis([[(x, 0.36 + (0.03 * math.sin(x * 9 + z * 7) if k else -0.05), z) for x, z in redondo(0.85, 0.55, 0.03, 3)] for k in (0, 1)], 'GlacierIce')
    for q in range(40): p.caixa((rng.uniform(-0.38, 0.38), 0.385 + rng.uniform(-0.01, 0.025), rng.uniform(-0.24, 0.24)), (0.05, 0.035, 0.045), ('GlacierIce', 'Ice', 'EyeWhite')[q % 3], rot=(rng.uniform(0, 90), rng.uniform(-40, 40), rng.uniform(-40, 40)), em='k')
    for q in range(6): peixinho(p, (rng.uniform(-0.03, 0.03), 0.435 + (q % 2) * 0.028, -0.21 + q * 0.084), 0.68 + 0.04 * (q % 3), (('SteelGrayLight', 'CrabShell', 'Denim'), ('Denim', 'SteelGrayLight', 'BlossomYellowDark'))[i][q % 3], ('EyeWhite', 'SkinDark', 'EyeWhite')[q % 3], 90 if q % 2 else -90, (rng.uniform(-3, 3), 76), 'k')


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


@cid('pesca_boias_parede', 1.24, 0.24, 1.00, 'boias coloridas em corda na parede; base a 1,2 m', onde='parede', solido=None, variantes=2)
def boiasParede(p, rng, i):
    chanfro(p, -0.62, 1.12, 0, 0.62, 1.2, 0.035, 'WoodDark', 0.01)
    for x in (-0.57, 0.57): parafuso(p, (x, 1.16, 0.035), 'z', 0.011, 0.01, 'Rust')
    for q in range(5):
        x, y = -0.48 + q * 0.24, 0.44 + 0.28 * ((q * 3 + i) % 4) / 3
        cor, fx = (('HullRed', 'EyeWhite'), ('BlossomYellow', 'BossReserved07'), ('EyeWhite', 'HullRed'), ('JumpOrange', 'EyeWhite'), ('BossReserved07', 'BlossomYellow'))[(q + i) % 5]
        p.cano([(x, 1.16, 0.03), (x, 1.15, 0.1), (x, 1.175, 0.115)], 0.009, 'SteelGrayDark', 7, 0.02)
        cordel(p, [(x, 1.165, 0.1), (x + 0.012, (y + 1.36) / 2, 0.115), (x, y + 0.2, 0.12)], 0.0085, suave=3)
        p.cano([(x + math.sin(math.tau * k / 10) * 0.02, 1.15 + math.cos(math.tau * k / 10) * 0.024, 0.1) for k in range(10)], 0.007, 'Rope', 5, fechado=True)
        if q % 2: perfil = [(0.012, -0.24), (0.018, -0.235), (0.02, -0.19), (0.07, -0.165), (0.098, -0.11), (0.1, -0.06), (0.1, 0.0), (0.1, 0.06), (0.09, 0.115), (0.055, 0.155), (0.022, 0.17), (0.018, 0.215), (0.01, 0.22)]
        else: perfil = [(0.012, -0.22), (0.018, -0.215), (0.02, -0.17), (0.045, -0.15), (0.088, -0.09), (0.098, -0.03), (0.1, 0.02), (0.096, 0.07), (0.075, 0.12), (0.045, 0.15), (0.022, 0.16), (0.018, 0.205), (0.01, 0.21)]
        torneado(p, perfil, lambda a, k, cor=cor, fx=fx: 'WoodLight' if a in (0, 1, 10, 11) else fx if a in (5, 6) else cor, (x, y, 0.12), 'y', 16, liso=True)
        texto_curvo(p, str(12 + q * 7), y + 0.0, 0.05, 0.1005, cor, centro=(x, 0.12))


@cid('pesca_remos', 0.69, 0.21, 2.17, 'dois remos cruzados na parede', onde='parede', solido=None, variantes=3)
def remos(p, rng, i):
    cores = (('BossReserved07', 'BlossomYellow'), ('HullRed', 'EyeWhite'), ('PineMid', 'BlossomYellow'))[i]
    chanfro(p, -0.13, 1.0, 0, 0.13, 1.14, 0.028, 'WoodDark')
    chanfro(p, -0.1, 0.62, 0, 0.1, 0.72, 0.028, 'WoodDark')
    for s in (-1, 1):
        z = 0.068 + 0.026 * s
        remo(p, (-s * 0.27, 2.17, z), (s * 0.255, 0.02, z), 'LogLight', cores[0 if s > 0 else 1], r=0.019, larg=0.085, giro=0)
        for y, x in ((1.07, 0.09), (0.67, 0.075)): p.cano([(s * x, y - 0.03, 0.02), (s * x, y - 0.035, 0.125), (s * x, y + 0.005, 0.135)], 0.009, 'SteelGrayDark', 7, 0.02)
        a, c = Vector((-s * 0.27, 2.17, z)), Vector((s * 0.255, 0.02, z))
        d = (c - a).normalized()
        o = a + d * 2.0
        u = Vector((-d.y, d.x, 0)) * 0.081
        p.aneis([[o + d * k - u - Vector((0, 0, 0.011)), o + d * k + u - Vector((0, 0, 0.011)), o + d * k + u + Vector((0, 0, 0.011)), o + d * k - u + Vector((0, 0, 0.011))] for k in (0.0, 0.05)], cores[1 if s > 0 else 0], em='d')


@cid('pesca_motor', 0.72, 0.90, 1.44, 'motor de popa no cavalete de conserto', variantes=2, centra='xyz')
def motorPopa(p, rng, i):
    cor = ('BossReserved07', 'HullRed')[i]
    for x in (-0.29, 0.29):
        for s in (-1, 1): barrote(p, (x, 0, s * 0.415), (x * 0.94, 0.93, s * 0.03), 0.055, 0.075, 'PlankDark')
        chanfro(p, x - 0.035, 0.3, -0.3, x + 0.035, 0.37, 0.3, 'WoodLight')
        for s in (-1, 1): parafuso(p, (x + (0.035 if x > 0 else -0.035), 0.335, s * 0.27), 'x', 0.012, 0.012, 'MetalDark', 'd', 1 if x > 0 else -1)
    chanfro(p, -0.36, 0.78, -0.035, 0.36, 0.98, 0.03, 'WoodLight', 0.012)
    chanfro(p, -0.3, 0.32, -0.26, 0.3, 0.35, 0.02, 'PlankLight')
    with p.frame(0, 0.945, 0.033): motor_popa(p, cor, nome='MARÉ 15')
    gomo(p, [(0.0, 0.35, -0.13, 0.3, 0.2, 0.04), (0.0, 0.37, -0.13, 0.32, 0.22, 0.05), (0.0, 0.5, -0.13, 0.32, 0.22, 0.05), (0.0, 0.53, -0.13, 0.26, 0.16, 0.05)], 'HullRed' if i == 0 else 'JumpOrange')
    torneado(p, [(0.03, 0.525), (0.03, 0.555), (0.025, 0.56)], 'DrillIron', (0.08, 0, -0.13), 'y', 10)
    p.cano([(-0.06, 0.53, -0.13), (-0.1, 0.62, -0.2), (-0.2, 0.7, -0.12), (-0.13, 0.9, -0.08), (-0.06, 1.0, -0.0)], 0.009, 'Rubber', 6, 0.05)


@cid('pesca_carretel', 1.80, 1.16, 1.34, 'carretel grande de rede com boias', centra='')
def carretel(p, rng, i):
    cy = 0.76
    for s in (-1, 1):
        for d in (-1, 1): barrote(p, (s * 0.8, 0.06, d * 0.5), (s * 0.8, cy + 0.02, d * 0.04), 0.075, 0.1, 'WoodDark', 0.01)
        chanfro(p, s * 0.8 - 0.045, 0.0, -0.58, s * 0.8 + 0.045, 0.08, 0.58, 'PlankDark', 0.01)
        chanfro(p, s * 0.8 - 0.03, 0.3, -0.33, s * 0.8 + 0.03, 0.37, 0.33, 'PlankDark')
        torneado(p, [(0.045, -0.055), (0.09, -0.05), (0.09, 0.05), (0.045, 0.055)], 'DrillIron', (s * 0.8, cy, 0), 'x', 14)
        x = s * 0.63
        n = 7
        for q in range(n):
            y0, y1 = -0.56 + 1.12 * q / n + 0.003, -0.56 + 1.12 * (q + 1) / n - 0.003
            m = 5
            lado = [(math.sqrt(max(0, 0.56 ** 2 - y ** 2)), y) for y in [y0 + (y1 - y0) * k / m for k in range(m + 1)]]
            pol = [(z, cy + y) for z, y in lado] + [(-z, cy + y) for z, y in lado[::-1]]
            p.prisma(pol, 'x', x - 0.018, x + 0.018, ('WoodLight', 'PlankLight')[q % 2])
        for z in (-0.25, 0.25): chanfro(p, min(x, x + s * 0.045), cy - 0.47, z - 0.045, max(x, x + s * 0.045), cy + 0.455, z + 0.045, 'WoodDark')
        torneado(p, [(0.56, x - 0.014), (0.572, x - 0.012), (0.572, x + 0.012), (0.56, x + 0.014)], 'SteelGrayDark', (0, cy, 0), 'x', 30, (False, False))
        torneado(p, [(0.1, 0), (0.1, 0.012)] if s > 0 else [(0.1, -0.012), (0.1, 0)], 'SteelGrayDark', (x + s * 0.045, cy, 0), 'x', 14)
    eixo_de(p, (0, cy, 0), 'x', 0.035, -0.88, 0.88)
    p.cano([(0.875, cy, 0), (0.875, cy + 0.26, 0)], 0.018, 'SteelGrayDark', 8)
    perfil, n = [], 20
    for q in range(n + 1): perfil.append((0.4 + 0.025 * math.sin(q * 1.3) + (0.018 if q % 2 else -0.01), -0.605 + 1.21 * q / n))
    p.aneis([[(h, cy + math.cos(math.tau * k / 24) * r * (1 + 0.018 * math.sin(k * 2.3 + h * 12)), math.sin(math.tau * k / 24) * r * (1 + 0.018 * math.sin(k * 2.3 + h * 12))) for k in range(24)] for r, h in perfil], lambda a, k: 'VerdigrisDark' if a % 2 else 'Verdigris', liso=False)
    for f in range(11):
        pts = []
        for q in range(9):
            t = q / 8
            a = f * 0.571 * 2 + t * 2.4
            pts.append((-0.58 + 1.16 * (t if f % 2 else 1 - t), cy + math.cos(a) * 0.437, math.sin(a) * 0.437))
        p.cano(pts, 0.007, 'CavernMoss', 4, em='d')
    linha = [(-0.55 + 1.1 * q / 60, cy + math.cos(q * 0.42) * 0.445, math.sin(q * 0.42) * 0.445) for q in range(61)]
    p.cano(linha, 0.01, 'Rope', 5)
    for q in range(3, 60, 5):
        a, c = Vector(linha[q]), Vector(linha[q + 1])
        d = (c - a).normalized()
        o = Vector((a.x, cy + (a.y - cy) * 1.07, a.z * 1.07))
        p.cano([o - d * 0.062, o - d * 0.03, o + d * 0.03, o + d * 0.062], [0.022, 0.05, 0.05, 0.022], ('JumpOrange', 'EyeWhite')[(q // 5) % 3 == 0], 10)


@cid('pesca_rede_dormir', 3.00, 1.04, 1.72, 'rede de dormir armada em dois mourões; comprida em x', solido=[(-1.5, 0, -0.1, -1.34, 1.7, 0.1), (1.34, 0, -0.1, 1.5, 1.7, 0.1)], centra='', variantes=3)
def redeDormir(p, rng, i):
    cores = (('ClothYellow', 'ClothRed'), ('ClothBlue', 'ClothWhite'), ('ClothPink', 'ClothOrange'))[i]
    for s in (-1, 1):
        chanfro(p, s * 1.42 - 0.055, 0.04, -0.055, s * 1.42 + 0.055, 1.66, 0.055, 'WoodDark', 0.012)
        p.aneis([[(s * 1.42 + a * w, y, b_ * w) for a, b_ in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, w in ((1.655, 0.055), (1.67, 0.068), (1.69, 0.068), (1.72, 0.02))], 'PlankDark')
        chanfro(p, s * 1.42 - 0.065, 0, -0.5, s * 1.42 + 0.065, 0.08, 0.5, 'PlankDark', 0.012)
        for d in (-1, 1): barrote(p, (s * 1.42, 0.07, d * 0.42), (s * 1.42, 0.56, d * 0.03), 0.055, 0.07, 'PlankDark')
        p.cano([(s * 1.37, 1.55, 0), (s * 1.3, 1.55, 0)], 0.013, 'SteelGrayDark', 8)
        torneado(p, [(0.03, 0), (0.03, 0.008)] if s < 0 else [(0.03, -0.008), (0.03, 0)], 'SteelGrayDark', (s * 1.365, 1.55, 0), 'x', 10)
    rede_de_balanco(p, 1.0, 0.5, 0.58, 0.46, cores, (0, 1, 0, 0, 1, 0, 0, 1, 0), franja='ClothWhite', argola=((-1.29, 1.545), (1.29, 1.545)))


@cid('pesca_carteira', 1.20, 1.00, 0.80, 'carteira escolar dupla com banco; aluno olha para -z', variantes=2, centra='')
def carteira(p, rng, i):
    for x in (-0.5, 0.5):
        p.aneis([[(x + s * 0.02, y, z) for z, y in ((-0.47, 0.0), (0.47, 0.0), (0.47, 0.03), (0.4, 0.055), (-0.4, 0.055), (-0.47, 0.03))] for s in (-1, 1)], 'DrillIron')
        for z0, z1, y1 in ((-0.34, -0.38, 0.66), (-0.16, -0.08, 0.66), (0.24, 0.27, 0.42)): p.cano([(x, 0.05, z0), (x, y1 * 0.35, z0 * 0.7 + z1 * 0.3 + 0.012), (x, y1 * 0.7, z0 * 0.3 + z1 * 0.7 - 0.012), (x, y1, z1)], 0.014, 'DrillIron', 8)
        for c, r in (((-0.23, 0.4), 0.085), ((-0.23, 0.215), 0.06)): p.cano([(x, c[1] + math.sin(math.tau * q / 14) * r, c[0] + math.cos(math.tau * q / 14) * r) for q in range(14)], 0.009, 'DrillIron', 6, fechado=True)
        p.cano([(x, 0.13, -0.17), (x, 0.13, 0.24)], 0.011, 'DrillIron', 7)
        for z in (-0.4, 0.42): parafuso(p, (x, 0.045, z), 'y', 0.012, 0.012, 'Rust')
        chanfro(p, x - 0.018, 0.645, -0.44, x + 0.018, 0.665, -0.02, 'DrillIron')
    with p.frame(0, 0.7, -0.235, 0, -5):
        for q in range(3): chanfro(p, -0.6, -0.018, -0.25 + q * 0.17 + 0.0015, 0.6, 0.018, -0.25 + (q + 1) * 0.17 - 0.0015 - (0.01 if q == 2 else 0), ('PlankLight', 'WoodLight', 'PlankLight')[q], 0.007)
        for x in (-0.5, 0.12):
            chanfro(p, x, 0.0165, -0.22, x + 0.38, 0.0205, -0.195, 'WoodDark', em='d')
            torneado(p, [(0.026, 0.016), (0.026, 0.023), (0.02, 0.024), (0.018, 0.019)], 'BrassDark', (x + 0.43, 0, -0.205), 'y', 14)
        for x, c, g in ((-0.28, ('HullRed', 'BossReserved07')[i], 8), (0.3, ('BlossomYellowDark', 'PineMid')[i], -10)):
            with p.frame(x, 0.019, 0.02, g):
                chanfro(p, -0.11, 0, -0.15, 0.11, 0.02, 0.15, c)
                chanfro(p, -0.1, 0.005, -0.142, 0.118, 0.0145, 0.142, 'EyeWhite')
                chanfro(p, -0.07, 0.019, -0.1, 0.07, 0.0255, -0.03, 'EyeWhite', em='d')
        p.cano([(0.02, 0.023, -0.12), (0.1, 0.023, 0.05)], 0.0045, 'BlossomYellow', 6)
    for y, z0 in ((0.52, -0.44),):
        chanfro(p, -0.52, y, z0, 0.52, y + 0.018, -0.07, 'PlankDark')
        chanfro(p, -0.52, y, z0, 0.52, 0.655, z0 + 0.018, 'PlankDark')
        for x in (-0.52, -0.009, 0.502): chanfro(p, x, y, z0, x + 0.018, 0.655, -0.08, 'PlankDark')
    for q in range(3): chanfro(p, -0.58, 0.425, 0.14 + q * 0.105, 0.58, 0.455, 0.14 + (q + 1) * 0.105 - 0.012, ('WoodLight', 'PlankLight')[q % 2], 0.008)
    for x in (-0.5, 0.5):
        chanfro(p, x - 0.018, 0.405, 0.14, x + 0.018, 0.427, 0.44, 'DrillIron')
        p.cano([(x, 0.415, 0.42), (x, 0.46, 0.462), (x, 0.79, 0.485)], 0.013, 'DrillIron', 8, 0.04)
    for y in (0.6, 0.71): chanfro(p, -0.58, y, 0.455, 0.58, y + 0.08, 0.478, 'WoodLight', 0.007)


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


@cid('pesca_barco_votivo', 1.17, 3.05, 3.01, 'veleiro votivo pendurado no teto da capela; comprido em z', onde='teto', solido=None, centra='')
def barcoVotivo(p, rng, i):
    c = Casco(2.75, 0.92, 0.5, popa=0.72, bico=0.24, lanca=0.3, pe=0.22, alca=0.1, base=0.06)
    with p.frame(0, -3.0, 0):
        c.monta(p, lambda j: ('HullRed', 'HullRed', 'HullRed', 'EyeWhite', 'BossReserved07', 'BossReserved07', 'EyeWhite')[j], 0.36, 16, 7, 0.009, 0.035, 'WoodLight', 'WoodDark')
        c.espelho(p, 'BossReserved07', 0.03, 0.02, topo='WoodDark')
        c.roda_proa(p, 'WoodDark', 0.045, 0.06, sobe=0.05)
        c.verdugo(p, 'WoodDark', 0.04, 0.03, sobe=0.01)
        c.tabuado(p, 0.37, 7, ('PlankLight', 'WoodLight'), 0.02, 0.93, 0.01, 0.035, 9, 0.008)
        chanfro(p, -0.16, 0.37, -0.85, 0.16, 0.52, -0.42, 'EyeWhite')
        chanfro(p, -0.19, 0.515, -0.9, 0.19, 0.54, -0.37, 'BossReserved07')
        for s in (-1, 1):
            for z in (-0.75, -0.52): torneado(p, [(0.03, 0), (0.03, 0.008)] if s > 0 else [(0.03, -0.008), (0.03, 0)], 'CharLens', (s * 0.16, 0.455, z), 'x', 12)
        p.cano([(0, 0.34, 0.12), (0, 2.1, 0.02)], [0.036, 0.018], 'LogLight', 10)
        torneado(p, [(0.02, 0), (0.028, 0.02), (0.012, 0.045), (0.003, 0.06)], 'AgedGold', (0, 2.08, 0.02), 'y', 10, liso=True)
        p.cano([(0, 0.66, 0.08), (0, 0.72, -1.2)], [0.022, 0.016], 'LogLight', 8)
        p.cano([(0, 0.6, 1.1), (0, 0.86, 1.52)], [0.024, 0.014], 'LogLight', 8)
        for lado, a, b_, topo, bar in ((0, Vector((0, 0.74, 0.06)), Vector((0, 0.78, -1.16)), Vector((0, 1.98, 0.02)), 0.16), (1, Vector((0, 0.8, 0.26)), Vector((0, 0.9, 1.44)), Vector((0, 1.86, 0.08)), 0.13)):
            linhas = []
            for q in range(8):
                t = q / 7
                l, r_ = (a.lerp(topo, t), b_.lerp(topo, t))
                linhas.append([l.lerp(r_, k / 5) + Vector((math.sin(math.pi * k / 5) * bar * (1 - t) ** 0.7, 0, 0)) for k in range(6)])
            for q in range(7): p.folha(linhas[q:q + 2], 'ClothWhite' if q != 1 else ('ClothBlue', 'ClothRed')[lado], 0.007)
            if not lado: p.cano([l[-1] for l in linhas], 0.007, 'Rope', 5)
        for a, b_ in (((0, 2.05, 0.02), (0, 0.86, 1.5)), ((0, 2.05, 0.02), (0, 0.72, -1.18)), ((0, 1.9, 0.03), (0.42, 0.52, -0.05)), ((0, 1.9, 0.03), (-0.42, 0.52, -0.05))): p.cano([a, b_], 0.005, 'Rope', 4, em='d')
        for s in (-1, 1): p.bola((s * 0.42, 0.52, -0.05), 0.022, 'Brass', 1)
        for z in (-0.95, 0.75):
            for s in (-1, 1):
                x, t = c.meia(c.t_de(z)) - 0.02, c.borda(c.t_de(z))
                p.cano([(s * x, t + 0.05 + math.sin(math.tau * k / 10) * 0.025, z + math.cos(math.tau * k / 10) * 0.025) for k in range(10)], 0.006, 'Brass', 6, fechado=True)
                cordel(p, [(s * x, t + 0.07, z), (s * 0.12, 2.9, 1.05 if z > 0 else -1.05)], 0.0085, passo=0.07, suave=1)
        for z in (-1.05, 1.05):
            p.cano([(-0.16, 2.9, z), (0.16, 2.9, z)], 0.014, 'WoodDark', 8)
            p.cano([(0, 2.9, z), (0, 2.99, z)], 0.009, 'SteelGrayDark', 7)
            torneado(p, [(0.04, 2.985), (0.04, 3.0)], 'SteelGrayDark', (0, 0, z), 'y', 12)
        for q in range(9):
            t = (q + 0.5) / 9
            a, d = Vector((0, 2.02, 0.05)), Vector((0, 0.9, 1.46))
            o = a.lerp(d, t) - Vector((0, 0.0, 0))
            p.aneis([[o + Vector((s * 0.003, 0.0, 0)) + v for v in (Vector((0, 0.045, -0.038)), Vector((0, -0.035, 0.032)), Vector((0, -0.1, -0.05)))] for s in (-1, 1)], ('BlossomYellow', 'HullRed', 'BlossomPink', 'LabTeal')[q % 4], em='d')
        for s in (-1, 1): c.texto(p, 'NAVEGANTES', s, 0.1, 0.37, 0.075, 'EyeWhite', 0.7, 0.014)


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


@cid('pesca_casco_obra', 4.08, 9.57, 3.69, 'casco de barco em construção no berço; proa em +z', solido=[(-1.5, 0, -4.6, 1.5, 2.3, 2.6), (-0.8, 0, 2.6, 0.8, 2.8, 4.4)], centra='', fora=True, inteiro=True)
def cascoObra(p, rng, i):
    c = Casco(9.3, 3.5, 2.1, popa=0.74, bico=0.7, lanca=0.85, pe=0.75, alca=0.2, poapa=0.18, cheio=0.62, afina=1.8)
    base, n, m = 0.62, 11, 20
    ts = [1 - (1 - q / m) ** 1.15 for q in range(m + 1)]
    with p.frame(0, base, 0):
        viga_curva(p, [(0, c.quilha(t) - 0.09, c.z(t, c.quilha(t))) for t in [q * 0.985 / 14 for q in range(15)]], 0.15, 0.2, 'WoodDark', lado=(1, 0, 0))
        viga_curva(p, [(0, y, c.z(1, y) - 0.02) for y in [c.quilha(1) - 0.12 + (c.borda(1) + 0.24 - c.quilha(1)) * q / 7 for q in range(8)]], 0.13, 0.2, 'WoodDark', lado=(1, 0, 0))
        viga_curva(p, [(0, y, c.z(0, y) - 0.07) for y in (-0.19, 0.6, 1.4, 2.3)], 0.14, 0.13, 'WoodDark', lado=(1, 0, 0))
        for q in range(15):
            t = 0.045 + q * 0.0645
            pts = []
            for s in (-1, 1):
                lado = []
                for f in range(8):
                    x, y = c.lado(t, f / 7)
                    lado.append((s * max(0.0, x - 0.035), y + (0.045 if f == 0 else 0.02 * (1 - f / 7)), c.z(t, y)))
                pts = lado[::-1] if s < 0 else pts + lado[1:]
            viga_curva(p, pts, 0.075, [0.075 + 0.05 * (1 - abs(2 * k / (len(pts) - 1) - 1)) for k in range(len(pts))], 'LogLight' if q % 3 else 'PlankLight', lado=(0, 0, 1))
        ate = {-1: (1, 1, 1, 0.9, 0.74, 0.56, 0.3, 0, 0, 0, 1), 1: (1, 1, 1, 1, 0.94, 0.86, 0.7, 0.62, 0.42, 0.2, 1)}
        tons = ('WoodLight', 'PlankLight', 'PlankDark', 'WoodLight', 'PlankLight', 'PlankLight', 'WoodLight', 'PlankDark', 'PlankLight', 'WoodLight', 'BossReserved07')
        for s in (-1, 1):
            for j in range(n):
                fim = ate[s][j]
                if not fim: continue
                linhas = []
                for t in [min(0.992, a * fim) for a in ts]:
                    v0, v1 = 0.03 + 0.97 * j / n, 0.03 + 0.97 * (j + 1) / n - 0.006
                    linhas.append([c.ponto(t, v0, s, 0.002), c.ponto(t, v0, s, 0.05), c.ponto(t, v1, s, 0.042), c.ponto(t, v1, s, 0.002)])
                p.aneis(linhas, tons[j])
                for q in range(15):
                    t = 0.045 + q * 0.0645
                    if t < fim - 0.02 and j % 2 == 0: p.bola(tuple(c.ponto(t, 0.03 + 0.97 * (j + 0.5) / n, s, 0.046)), 0.014, 'MetalDark', 0, em='d')
        for s in (-1, 1): viga_curva(p, [(s * (c.fundo(t, 1.72) - 0.1), 1.72, c.z(t, 1.72)) for t in [0.02 + q * 0.09 for q in range(10)]], 0.05, 0.13, 'WoodDark')
        for z in (-3.45, -1.9, -0.35, 1.15):
            y = 1.81
            w = min(c.dentro(z - 0.08, y, 0.13), c.dentro(z + 0.08, y, 0.13))
            chanfro(p, -w, y - 0.03, z - 0.08, w, y + 0.09, z + 0.08, 'PlankLight', 0.012)
            for s in (-1, 1): p.prisma([(s * (w - 0.02), y - 0.02), (s * (w - 0.34), y - 0.02), (s * (c.dentro(z, y - 0.42, 0.13)), y - 0.42)], 'z', z - 0.03, z + 0.03, 'WoodDark')
        c.tabuado(p, 0.22, 5, ('PlankLight', 'WoodLight', 'PlankDark'), 0.05, 0.72, 0.035, 0.12, 7, 0.025, 0.72)
        for z in (-3.3, -1.0, 1.2): chanfro(p, -c.dentro(z, 0.19, 0.12) * 0.8, 0.1, z - 0.05, c.dentro(z, 0.19, 0.12) * 0.8, 0.215, z + 0.05, 'WoodDark')
        caixaFerramenta = c.z(0.3, 0)
        chanfro(p, -0.25, 0.256, caixaFerramenta - 0.14, 0.25, 0.4, caixaFerramenta + 0.14, 'HullRed', 0.01)
        p.cano([(-0.2, 0.38, caixaFerramenta), (-0.2, 0.5, caixaFerramenta), (0.2, 0.5, caixaFerramenta), (0.2, 0.38, caixaFerramenta)], 0.014, 'WoodLight', 7, 0.03)
        lado0 = [c.ponto(0, q / 8, 1, 0.0) for q in range(9)]
        largo = lambda y: max(0.05, c.fundo(0, y)) + 0.03
        for q in range(6):
            y0, y1 = 0.12 + q * 0.33, 0.12 + (q + 1) * 0.33 - 0.012
            p.aneis([[(-largo(y0), y0, c.z(0, y0) + d), (largo(y0), y0, c.z(0, y0) + d), (largo(y1), y1, c.z(0, y1) + d), (-largo(y1), y1, c.z(0, y1) + d)] for d in (-0.02, 0.035)], ('PlankLight', 'WoodLight', 'PlankDark')[q % 3])
        t0 = ate[-1][5]
        for k, (t, v) in enumerate(((t0 - 0.05, 5.1), (t0 - 0.2, 5.1))):
            o = c.ponto(t, 0.03 + 0.97 * v / n, -1, 0.05)
            d = Vector((-1, 0, 0))
            p.cano([o - d * 0.14, o + d * 0.16], 0.014, 'SteelGrayLight', 7)
            for f in (-0.13, 0.03): barrote(p, o + d * f - Vector((0, 0.13, 0)), o + d * f + Vector((0, 0.05, 0)), 0.045, 0.03, 'HullRed')
            p.cano([o + d * 0.15 - Vector((0, 0.05, 0)), o + d * 0.15 + Vector((0, 0.05, 0))], 0.009, 'SteelGrayLight', 6)
    for z in (-3.7, -1.2, 1.4):
        k = base - 0.19 + c.quilha(c.t_de(z))
        chanfro(p, -1.55, 0, z - 0.15, 1.55, 0.17, z + 0.15, 'WoodDark', 0.015)
        chanfro(p, -0.42, 0.165, z - 0.13, 0.42, k - 0.06, z + 0.13, 'PlankDark', 0.012)
        p.prisma([(-0.3, k - 0.065), (0.3, k - 0.065), (0.3, k - 0.02), (-0.3, k + 0.005)], 'z', z - 0.1, z + 0.1, 'PlankLight')
        for s in (-1, 1):
            o = c.ponto(c.t_de(z), 0.62, s, 0.055) + Vector((0, base, 0))
            pe = Vector((s * 1.93, 0.05, z))
            d = (o - pe).normalized()
            chanfro(p, pe.x - 0.11, 0, z - 0.16, pe.x + 0.11, 0.05, z + 0.16, 'PlankDark')
            lenho(p, pe - d * 0.01, o - d * 0.06, 0.07, 'LogLight', 0.06, 10, seed=int(z * 7 + s) + 40, nos=1, escura='WoodLight')
            nx = c.ponto(c.t_de(z), 0.62, s, 0.06) - c.ponto(c.t_de(z), 0.62, s, 0.0)
            nn = nx.normalized()
            tt = Vector((-nn.y, nn.x, 0))
            q = o - nn * 0.012
            p.aneis([[q + tt * a + Vector((0, 0, b)) + nn * h for a, b in ((-0.11, -0.12), (0.11, -0.12), (0.11, 0.12), (-0.11, 0.12))] for h in (0.0, 0.055)], 'WoodDark')
    for q in range(46):
        x, z = rng.choice((-1, 1)) * rng.uniform(0.7, 1.75), rng.uniform(-3.9, 2.2)
        a = rng.uniform(0, math.tau)
        r = rng.uniform(0.02, 0.035)
        p.folha([[(x + math.cos(a + g) * r * 1.4 + w * math.sin(a), 0.012 + r + math.sin(g - 1.2) * r, z + math.sin(a + g) * r * 1.4 + w * math.cos(a)) for w in (-0.02, 0.02)] for g in (0, 1.1, 2.2, 3.2)], ('PlankLight', 'LogLight')[q % 2], 0.004, em='d')
    with p.frame(1.25, 0, -0.1, 25):
        p.cano([(0, 0.02, -0.2), (0, 0.02, 0.2)], 0.016, 'WoodLight', 7)
        torneado(p, [(0.045, -0.08), (0.05, -0.07), (0.05, 0.07), (0.045, 0.08)], 'PlankDark', (0, 0.05, 0.2), 'x', 12)


@cid('pesca_casco_virado', 2.37, 6.28, 1.72, 'barco virado nos cavaletes, meio pintado; comprido em z', solido=[(-1.05, 0, -2.9, 1.05, 1.5, 2.2), (-0.55, 0, 2.2, 0.55, 1.2, 3.0)], centra='', fora=True, variantes=2)
def cascoVirado(p, rng, i):
    cor, fundo = (('BlossomYellow', 'HullRed'), ('LabTeal', 'JumpOrange'))[i]
    c = Casco(6.0, 2.2, 0.92, popa=0.78, bico=0.3, lanca=0.35, pe=0.3, alca=0.05)
    with p.frame(0, 1.636, 0, 0, 0, 180):
        c.monta(p, lambda j: ('PlankLight', 'PlankLight', fundo, fundo, cor, cor, cor, 'EyeWhite')[j], 0.2, 18, 8, 0.02, 0.045, 'WoodLight', 'WoodDark')
        c.espelho(p, cor, 0.06, 0.0, topo=None)
        c.roda_proa(p, 'WoodLight', 0.08, 0.12, sobe=0.0)
        c.verdugo(p, 'WoodDark', 0.07, 0.05, sobe=-0.025)
        c.cavernas(p, [0.15 + q * 0.1 for q in range(8)], 0.2, 'WoodDark', 0.04, 0.045)
        for z in (-1.6, -0.1, 1.2): c.banco(p, z, 0.55, 0.26, 'PlankLight', 0.04, 'WoodDark', 0.045)
        for s in (-1, 1):
            for t in [0.08 + q * 0.09 for q in range(10)]:
                for v in (0.22, 0.34): p.bola(tuple(c.ponto(t, v, s, 0.012)), 0.013, 'Bone', 0, em='d')
    for z in (-1.9, 1.35):
        y = 1.636 - c.borda(c.t_de(z)) - 0.02
        chanfro(p, -1.17, y - 0.14, z - 0.075, 1.17, y, z + 0.075, 'WoodDark', 0.015)
        for s in (-1, 1):
            for d in (-1, 1): barrote(p, (s * 1.0, 0.016, z + d * 0.33), (s * 0.9, y - 0.08, z + d * 0.035), 0.075, 0.075, 'PlankDark', 0.01)
            chanfro(p, s * 0.97 - 0.03, y * 0.4, z - 0.24, s * 0.97 + 0.03, y * 0.4 + 0.07, z + 0.24, 'WoodLight')
            for d in (-1, 1): parafuso(p, (s * 1.0, y * 0.4 + 0.035, z + d * 0.17), 'x', 0.012, 0.012, 'MetalDark', 'd', s)
    balde(p, -1.0, 0, 0.1, 0.13, 0.2, 'MetalPlate', agua=fundo)
    p.cano([(-1.02, 0.1, 0.08), (-0.96, 0.34, 0.2)], 0.012, 'WoodLight', 6)


@cid('pesca_canoa', 0.95, 5.08, 0.81, 'canoa de um pau só, pintada; água em y 0,2', solido=[(-0.42, 0, -2.2, 0.42, 0.42, 2.0)], centra='', fora=True, variantes=4, inteiro=True)
def canoa(p, rng, i):
    cor, faixa, fundo = (('BossReserved07', 'BlossomYellow', 'WoodDark'), ('HullRed', 'EyeWhite', 'WoodDark'), ('PineMid', 'BlossomYellow', 'WoodDark'), ('LabTeal', 'BlossomPink', 'WoodDark'))[i]
    c = Casco(4.98, 0.9, 0.46, popa=0.94, bico=0.24, lanca=0.3, pe=0.2, alca=0.16, duplo=True, cheio=0.55, base=0.05)
    c.monta(p, lambda j: (fundo, fundo, cor, cor, faixa)[j], 0.135, 22, 5, 0.0, 0.05, 'WoodLight', 'WoodDark', 'PlankDark')
    c.verdugo(p, 'WoodDark', 0.055, 0.03, sobe=0.008, t0=0.0, t1=1.0, n=20)
    c.roda_proa(p, fundo, 0.045, 0.06, sobe=0.03)
    for s in (0, 1):
        t0, t1 = (0.025, 0.11) if s == 0 else (0.975, 0.89)
        linha = []
        for q in range(5):
            t = t0 + (t1 - t0) * q / 4
            y = c.borda(t) - 0.02
            w = max(0.012, c.meia(t) - 0.012)
            linha.append([(-w, y, c.z(t, y)), (w, y, c.z(t, y)), (w, y + 0.035, c.z(t, y)), (0, y + 0.05, c.z(t, y)), (-w, y + 0.035, c.z(t, y))])
        p.aneis(linha, faixa)
    for s in (-1, 1):
        for q in range(9):
            t = 0.17 + q * 0.083
            a, d, e = c.ponto(t - 0.024, 0.47, s, 0.004), c.ponto(t + 0.024, 0.47, s, 0.004), c.ponto(t, 0.66, s, 0.004)
            n = Vector((s * 0.008, 0, 0))
            p.aneis([[a, d, e], [w + n for w in (a, d, e)]], faixa, em='d')
        o = c.ponto(0.91, 0.62, s, 0.006)
        torneado(p, [(0.045, -0.01), (0.045, 0.012)], 'EyeWhite', o, 'x', 12, em='d')
        torneado(p, [(0.022, -0.016), (0.022, 0.018)], 'EyeBlack', o, 'x', 10, em='d')
    for z in (-1.4, 0.4): c.banco(p, z, 0.34, 0.2, 'PlankLight', 0.035, 'WoodDark', 0.05)
    remo(p, (0.12, 0.395, -1.62), (0.06, 0.395, 0.62), 'LogLight', faixa, r=0.019, larg=0.085)
    if i % 2: rolo(p, 0, 0.137, 1.15, 0.12, 3, 2, 0.013, sobra=False)
    else:
        torneado(p, [(0.11, 0), (0.15, 0.06), (0.16, 0.13), (0.12, 0.17), (0.125, 0.19), (0.1, 0.19), (0.09, 0.16)], 'Hay', (0, 0.135, -0.55), 'y', 14, (True, True), liso=True)
        for q in range(3): torneado(p, [(0.152 + 0.004 * q, 0), (0.156 + 0.004 * q, 0.012)], 'HayDark', (0, 0.19 + q * 0.03, -0.55), 'y', 14, (False, False), 'd')


amarracao('pesca_canoa', (0, 0.62, 2.36), (0, 0.6, -2.36))


@cid('pesca_jangada', 4.67, 5.41, 6.21, 'jangada de vela no raso ou na areia; proa em +z', solido=[(-0.85, 0, -2.6, 0.85, 0.42, 2.6)], pegada=(-1.0, 0, -2.8, 1.0, 1.0, 2.8), centra='', fora=True, variantes=2, inteiro=True)
def jangada(p, rng, i):
    vela, borda_ = (('Canvas', 'ClothRed'), ('ClothOrange', 'ClothWhite'))[i]
    for q in range(6):
        x = -0.75 + q * 0.3
        a = abs(x)
        pts = curvado([(x, 0.17, -2.68 + a * 0.25), (x, 0.155, -1.2), (x, 0.155, 1.0), (x * 0.96, 0.2, 2.0 - a * 0.3), (x * 0.86, 0.36, 2.66 - a * 0.42)], 3)
        n = len(pts)
        p.cano(pts, [0.125 if k == 0 else 0.15 if k < n * 0.66 else 0.15 - 0.075 * (k / (n - 1) - 0.66) / 0.34 for k in range(n)], ('LogLight', 'DeadWood')[q % 2], 12)
        for z, r in ((pts[0], 0.09), ): torneado(p, [(r, -0.012), (r, 0.004)], 'LogEnd', tuple(z), 'z', 12)
        p.cano([pts[-3], pts[-2]], [0.122, 0.104], ('BossReserved07', 'JumpOrange')[i], 12, tampas=(False, False))
    for z in (-1.75, -0.55, 0.62, 1.4):
        chanfro(p, -0.87, 0.285, z - 0.065, 0.87, 0.385, z + 0.065, 'PlankDark', 0.014)
        for q in range(6):
            x = -0.75 + q * 0.3
            p.cano([(x, 0.37, z), (x, 0.405, z)], 0.022, 'LogEnd', 8)
        for x in (-0.6, 0.0, 0.6): cordel(p, [(x - 0.03, 0.27, z - 0.085), (x - 0.03, 0.395, z - 0.07), (x + 0.03, 0.395, z + 0.07), (x + 0.03, 0.27, z + 0.085)], 0.012, em='d', suave=2)
    for z, l, h in ((-2.0, 0.2, 0.42), (0.72, 0.24, 0.32)):
        for s in (-1, 1):
            for d in (-1, 1): p.cano([(s * 0.52, 0.3, z + d * l * 0.55), (s * 0.47, 0.385 + h, z + d * l * 0.3)], 0.032, 'LogLight', 9)
        chanfro(p, -0.62, 0.36 + h, z - l / 2, 0.62, 0.415 + h, z + l / 2, 'PlankLight', 0.012)
        for s in (-1, 1): chanfro(p, s * 0.503 - 0.022, 0.45, z - l * 0.5, s * 0.503 + 0.022, 0.5, z + l * 0.5, 'WoodDark')
        chanfro(p, -0.49, 0.455, z - 0.02, 0.49, 0.495, z + 0.02, 'WoodDark')
    mastro = curvado([(0, 0.3, 0.72), (0, 2.2, 0.68), (0, 4.4, 0.4), (0, 6.19, -0.28)], 4)
    p.cano(mastro, [0.085 - 0.055 * k / (len(mastro) - 1) for k in range(len(mastro))], 'LogLight', 10)
    chanfro(p, -0.15, 0.28, 0.57, 0.15, 0.4, 0.87, 'WoodDark', 0.015)
    def noMastro(y):
        for a, c in zip(mastro, mastro[1:]):
            if a.y <= y <= c.y: return a.lerp(c, (y - a.y) / (c.y - a.y))
        return mastro[-1]
    ponta = Vector((2.28, 1.35, -2.36))
    verga = [noMastro(1.0) + Vector((0.05, 0, 0.0)), noMastro(1.0).lerp(ponta, 0.5) + Vector((0.05, -0.03, -0.05)), ponta]
    p.cano(curvado(verga, 4), [0.055, 0.052, 0.048, 0.044, 0.04, 0.036, 0.032, 0.028, 0.026], 'LogLight', 9)
    cordel(p, [(0.0, 0.97, 0.79), (-0.09, 1.0, 0.7), (0.0, 1.03, 0.6), (0.1, 1.0, 0.68), (0.0, 0.98, 0.79)], 0.015, suave=3)
    linhas, m, n = [], 12, 8
    for q in range(m + 1):
        t = q / m
        a = noMastro(1.12 + 4.95 * t) + Vector((0.055 * (1 - t) + 0.02, 0, -0.03))
        f = (1 - t) ** 0.82
        linha = []
        for k in range(n + 1):
            s = k / n
            b = Vector((2.22 * f, 0.36 * f * (1 - t * 0.3), -2.98 * f)) * s
            barriga = 0.52 * math.sin(math.pi * s ** 0.85) * f * (0.5 + 0.5 * math.sin(math.pi * min(1, t + 0.25)))
            linha.append(a + b + Vector((0.8, 0, 0.6)) * barriga)
        linhas.append(linha)
    em = p.k
    for a in range(m): p.folha(linhas[a:a + 2], borda_ if a in (0, 5, 6) else vela, 0.014)
    for a in range(1, m): p.cano([q + Vector((0, 0, 0)) for q in linhas[a]], 0.011, vela, 4, em='d', tampas=(False, False))
    p.cano([l[-1] for l in linhas], 0.017, 'Rope', 6)
    p.cano([l[0] for l in linhas], 0.016, 'Rope', 6)
    for q in range(1, 12):
        o = linhas[q][0]
        c_ = noMastro(o.y)
        r = 0.075 - 0.045 * (o.y - 0.3) / 5.9
        p.cano([(c_.x + math.cos(math.tau * k / 8) * (r + 0.03) + 0.015, c_.y, c_.z + math.sin(math.tau * k / 8) * (r + 0.03)) for k in range(8)], 0.009, 'Rope', 5, em='d', fechado=True)
    for k in range(1, 9):
        s = linhas[0][k]
        d = min(1.0, k / 8)
        v = verga[0].lerp(ponta, d * 0.985)
        p.cano([s, v + Vector((0, 0.03, 0))], 0.009, 'Rope', 5, em='d')
    cordel(p, [ponta - Vector((0.08, 0, -0.08)), ponta.lerp(Vector((0.3, 0.8, -2.0)), 0.5) - Vector((0, 0.18, 0)), (0.4, 0.8, -2.02), (0.4, 0.74, -2.13)], 0.014)
    remo(p, (0.3, 1.02, -1.85), (0.42, 0.06, -2.62), 'LogLight', borda_ if borda_ != 'ClothRed' else 'HullRed', r=0.026, larg=0.11, giro=80)
    torneado(p, [(0.14, 0), (0.2, 0.08), (0.21, 0.2), (0.14, 0.27), (0.15, 0.31), (0.12, 0.31), (0.11, 0.26)], 'Hay', (-0.42, 0.385, -0.62), 'y', 16, liso=True)
    for q in range(5): torneado(p, [(0.195 + 0.006 * (q % 2), 0), (0.205 + 0.006 * (q % 2), 0.014)], 'HayDark', (-0.42, 0.45 + q * 0.035, -0.62), 'y', 16, (False, False), 'd')
    rolo(p, 0.4, 0.375, 1.38, 0.17, 3, 2, 0.018, sobra=False)


amarracao('pesca_jangada', (0, 0.42, 0.95))


@cid('pesca_coqueiro', 8.80, 7.52, 8.10, 'coqueiro torto de praia', solido=[(-0.24, 0, -0.24, 0.24, 2.6, 0.24)], pegada=(-0.35, 0, -0.35, 0.35, 1.0, 0.35), centra='', fora=True, variantes=4)
def coqueiroPraia(p, rng, i): fm.coqueiroDe(p, (6.7, 5.6, 6.2, 4.6)[i], (1.5, 0.8, 1.8, 0.5)[i], (20, 150, 250, 90)[i], 80 + i, 12, 2.8, 9, 6, i % 2, tons=('DeadWood', 'BarkDark', 'BarkGray'), r=0.18)


@cid('pesca_trave', 3.84, 1.12, 2.01, 'gol de várzea com rede; campo em +z', solido=[(-1.9, 0, 0.4, -1.76, 2.3, 0.54), (1.76, 0, 0.4, 1.9, 2.3, 0.54), (-1.9, 2.18, 0.4, 1.9, 2.3, 0.54)], centra='', fora=True)
def trave(p, rng, i):
    for s in (-1, 1): p.cano([(s * 1.83, 0, 0.47), (s * 1.83, 2.24, 0.47)], 0.055, 'LogLight', 7)
    p.cano([(-1.92, 2.24, 0.47), (1.92, 2.24, 0.47)], 0.055, 'LogLight', 7)
    fundo = lambda u, v: (-1.83 + 3.66 * u, 2.22 * (1 - v), 0.45 - 1.0 * math.sin(min(1, v * 1.3) * math.pi / 2))
    malha_rede(p, fundo, 12, 6, branco, 0.009, 'd')


@cid('pesca_lanterna', 0.24, 1.07, 3.30, 'mourão com lanterna de barco, para passarela', solido=[(-0.09, 0, -0.09, 0.09, 3.0, 0.09)], pegada=(-0.12, 0, -0.12, 0.12, 3.0, 0.12), centra='', fora=True, luz=(0, 2.6, 0.42), brilho=('TorchGlow', 11.0, 2.4))
def lanternaPoste(p, rng, i):
    lenho(p, (0, -0.6, 0), (0, 3.24, 0), 0.1, 'WoodDark', 0.082, 9, seed=5, nos=0, trechos=5, torto=0.02, escura='PlankDark')
    torneado(p, [(0.092, 3.17), (0.1, 3.18), (0.1, 3.23), (0.06, 3.27), (0.01, 3.295)], 'SteelGrayDark', (0, 0, 0), 'y', 12)
    for y in (0.95, 2.5, 3.02): p.cano([(math.cos(math.tau * q / 12) * 0.096, y, math.sin(math.tau * q / 12) * 0.096) for q in range(12)], 0.011, 'Rust' if y > 1 else 'Rope', 5, fechado=True)
    p.cano(curvado([(0, 2.5, 0.09), (0, 2.6, 0.2), (0, 2.86, 0.27), (0, 3.02, 0.1)], 3), 0.013, 'SteelGrayDark', 7)
    p.cano([(0, 3.02, 0.08), (0, 3.02, 0.42), (0, 2.985, 0.47), (0, 2.95, 0.42)], 0.015, 'SteelGrayDark', 8, 0.03)
    p.cano([(math.cos(math.tau * q / 10) * 0.026, 2.925 + math.sin(math.tau * q / 10) * 0.026, 0.42) for q in range(10)], 0.006, 'BrassDark', 6, fechado=True)
    torneado(p, [(0.012, 2.905), (0.028, 2.9), (0.03, 2.87), (0.05, 2.855), (0.055, 2.83), (0.115, 2.775), (0.12, 2.76), (0.105, 2.755)], 'HullRed', (0, 0, 0.42), 'y', 16, liso=True)
    torneado(p, [(0.075, 2.485), (0.088, 2.53), (0.09, 2.62), (0.082, 2.7), (0.065, 2.757)], 'TorchGlow', (0, 0, 0.42), 'y', 14, em='g', liso=True)
    torneado(p, [(0.03, 2.4), (0.095, 2.405), (0.1, 2.42), (0.1, 2.465), (0.085, 2.488)], 'BrassDark', (0, 0, 0.42), 'y', 16, liso=True)
    for q in range(4):
        a = math.tau * (q + 0.5) / 4
        p.cano([(math.cos(a) * 0.092, 2.47, 0.42 + math.sin(a) * 0.092), (math.cos(a) * 0.105, 2.62, 0.42 + math.sin(a) * 0.105), (math.cos(a) * 0.095, 2.765, 0.42 + math.sin(a) * 0.095)], 0.006, 'BrassDark', 6)
    p.cano([(math.cos(math.tau * q / 14) * 0.106, 2.62, 0.42 + math.sin(math.tau * q / 14) * 0.106) for q in range(14)], 0.005, 'BrassDark', 5, em='d', fechado=True)


@cid('pesca_covo', 0.91, 1.55, 0.92, 'covo de taquara para peixe', fora=True, variantes=2, centra='xyz')
def covo(p, rng, i):
    cy, zs = 0.46, (-0.75, -0.375, 0, 0.375, 0.75)
    raio = lambda z: 0.44 - 0.07 * (abs(z) / 0.75) ** 2
    for z in zs:
        r = raio(z) - 0.012
        p.cano([(math.cos(math.tau * k / 20) * r, cy + math.sin(math.tau * k / 20) * r, z) for k in range(20)], 0.014, 'WoodDark', 6, fechado=True)
    n = 26
    for k in range(n):
        a = math.tau * k / n
        p.cano([(math.cos(a) * raio(z), cy + math.sin(a) * raio(z), z) for z in (-0.77, -0.375, 0, 0.375, 0.77)], 0.0085, ('Hay', 'KhakiLight', 'HayDark')[k % 3], 4)
        if k % 2 == 0: p.cano([(math.cos(a) * raio(0.75) * 0.97, cy + math.sin(a) * raio(0.75) * 0.97, 0.75), (math.cos(a) * 0.22, cy + math.sin(a) * 0.22, 0.45), (math.cos(a) * 0.1, cy + math.sin(a) * 0.1, 0.2)], 0.007, 'HayDark', 4)
    for r, z in ((0.225, 0.45), (0.105, 0.21)): p.cano([(math.cos(math.tau * k / 14) * r, cy + math.sin(math.tau * k / 14) * r, z) for k in range(14)], 0.008, 'WoodDark', 5, fechado=True)
    for q in range(9):
        u = -0.35 + q * 0.0875
        w = math.sqrt(max(0, 0.365 ** 2 - u * u))
        p.cano([(u, cy - w, -0.755), (u, cy + w, -0.755)], 0.007, 'Hay', 4)
        p.cano([(-w, cy + u, -0.765), (w, cy + u, -0.765)], 0.007, 'KhakiLight', 4)
    for z in (-0.56, 0.19):
        p.cano([(math.cos(math.tau * k / (n * 2)) * (raio(z) + (0.004 if k % 4 < 2 else -0.004)), cy + math.sin(math.tau * k / (n * 2)) * (raio(z) + (0.004 if k % 4 < 2 else -0.004)), z) for k in range(n * 2)], 0.006, 'Rope', 4, em='d', fechado=True)
    cordel(p, [(-0.12, cy + 0.44, -0.3), (-0.08, cy + 0.455, -0.12), (0.08, cy + 0.455, 0.12), (0.12, cy + 0.44, 0.3)], 0.014)


@cid('pesca_muamba', 1.90, 1.10, 1.56, 'caixas de contrabando: rádios, garrafas e pacotes com selo raspado', variantes=2)
def muamba(p, rng, i):
    def engradado(x, y, z, w, h, d, g=0, aberto=False):
        with p.frame(x, y, z, g):
            p.bloco(-w / 2 + 0.02, 0.02, -d / 2 + 0.02, w / 2 - 0.02, h - (0.12 if aberto else 0.02), d / 2 - 0.02, 'WoodDark')
            n = 4
            for s in (-1, 1):
                for q in range(n):
                    y0, y1 = 0.004 + (h - 0.008) * q / n + 0.004, 0.004 + (h - 0.008) * (q + 1) / n - 0.004
                    chanfro(p, -w / 2 + 0.01, y0, s * (d / 2 - 0.012) - 0.01, w / 2 - 0.01, y1, s * (d / 2 - 0.012) + 0.01, ('PlankLight', 'WoodLight')[(q + (s > 0)) % 2])
                    chanfro(p, s * (w / 2 - 0.012) - 0.01, y0, -d / 2 + 0.022, s * (w / 2 - 0.012) + 0.01, y1, d / 2 - 0.022, ('WoodLight', 'PlankLight')[(q + (s > 0)) % 2])
                for x_ in (-w / 2 + 0.045, w / 2 - 0.045): chanfro(p, x_ - 0.035, 0.0, s * d / 2 - 0.004 if s > 0 else -d / 2 - 0.014, x_ + 0.035, h, s * d / 2 + 0.014 if s > 0 else -d / 2 + 0.004, 'PlankDark')
            if not aberto:
                for q in range(4): chanfro(p, -w / 2, h - 0.018, -d / 2 + d * q / 4 + 0.004, w / 2, h + 0.004, -d / 2 + d * (q + 1) / 4 - 0.004, ('WoodLight', 'PlankLight')[q % 2])
    def papelao(x, y, z, w, h, d, g=0):
        with p.frame(x, y, z, g):
            chanfro(p, -w / 2, 0, -d / 2, w / 2, h, d / 2, 'CharCanvas', 0.012)
            p.aneis([[(-0.035, a, b_), (0.035, a, b_), (0.035, a + e, b_ + k), (-0.035, a + e, b_ + k)] for a, b_, e, k in ((h * 0.62, d / 2 + 0.001, 0.0, 0.004), (h + 0.001, d / 2 + 0.001, 0.004, 0.004), (h + 0.001, -d / 2 - 0.001, 0.004, -0.004), (h * 0.62, -d / 2 - 0.001, 0.0, -0.004))], 'KhakiLight')
            p.bloco(-w / 2 + 0.06, h * 0.2, d / 2 - 0.001, -w / 2 + 0.24, h * 0.46, d / 2 + 0.003, 'EyeWhite', em='d')
            barrote(p, (-w / 2 + 0.07, h * 0.24, d / 2 + 0.004), (-w / 2 + 0.22, h * 0.42, d / 2 + 0.004), 0.03, 0.003, 'CharCanvas', em='d')
            for q in range(2): p.prisma([(w / 2 - 0.16 + q * 0.06, h * 0.2), (w / 2 - 0.13 + q * 0.06, h * 0.2), (w / 2 - 0.13 + q * 0.06, h * 0.33), (w / 2 - 0.115 + q * 0.06, h * 0.33), (w / 2 - 0.145 + q * 0.06, h * 0.44), (w / 2 - 0.175 + q * 0.06, h * 0.33), (w / 2 - 0.16 + q * 0.06, h * 0.33)], 'z', d / 2 - 0.001, d / 2 + 0.003, 'WoodDark', em='d')
    engradado(-0.47, 0, -0.18, 0.9, 0.6, 0.68)
    papelao(0.47, 0, -0.16, 0.88, 0.54, 0.72, 2)
    papelao(-0.44, 0.605, -0.2, 0.74, 0.48, 0.56, -3)
    engradado(0.48, 0.545, -0.2, 0.7, 0.42, 0.56, 0, True)
    for a in range(3):
        for b_ in range(2):
            x, z = 0.29 + a * 0.19, -0.3 + b_ * 0.2
            torneado(p, [(0.044, 0.85), (0.046, 0.86), (0.046, 1.0), (0.035, 1.04), (0.016, 1.07), (0.015, 1.12), (0.019, 1.122), (0.019, 1.14), (0.01, 1.142)], ('PineMid', 'BruteDark', 'PineDark')[(a + b_) % 3], (x, 0, z), 'y', 12, liso=True)
            torneado(p, [(0.047, 0.9), (0.0475, 0.902), (0.0475, 0.975), (0.047, 0.977)], 'Bone', (x, 0, z), 'y', 12, (False, False), 'd')
    palha(p, lambda: (rng.uniform(0.2, 0.74), 0.86, rng.uniform(-0.42, 0.0)), 40, rng, 0.13)
    with p.frame(-0.46, 1.087, -0.2, 8):
        chanfro(p, -0.25, 0, -0.1, 0.25, 0.3, 0.1, 'DrillIron', 0.016)
        chanfro(p, -0.24, 0.012, 0.095, 0.24, 0.288, 0.108, 'SteelGrayDark')
        for s in (-1, 1):
            torneado(p, [(0.085, 0), (0.09, 0.006), (0.085, 0.014), (0.07, 0.008), (0.03, 0.004), (0.025, 0.012), (0.004, 0.014)], 'DrillIron', (s * 0.145, 0.12, 0.107), 'z', 16, liso=True)
            torneado(p, [(0.018, 0), (0.018, 0.014)], 'SteelGrayLight', (s * 0.06, 0.245, 0.107), 'z', 12)
        chanfro(p, -0.045, 0.06, 0.105, 0.045, 0.14, 0.115, 'CharLens')
        chanfro(p, -0.2, 0.225, 0.106, -0.09, 0.265, 0.113, 'EyeWhite')
        p.cano([(-0.2, 0.29, 0), (-0.2, 0.34, 0), (0.2, 0.34, 0), (0.2, 0.29, 0)], 0.01, 'SteelGrayLight', 7, 0.03)
        p.cano([(0.22, 0.29, -0.06), (0.4, 0.42, -0.09)], 0.004, 'SteelGrayLight', 5)
    for q in range(6):
        with p.frame(-0.72 + q * 0.26, 0.0, 0.37 + 0.02 * (q % 2), rng.uniform(-14, 14)):
            cor = ('CharCanvas', 'DiverCanvas')[q % 2]
            gomo(p, [(0, 0, 0, 0.22, 0.17, 0.02), (0, 0.02, 0, 0.24, 0.19, 0.035), (0, 0.1, 0, 0.24, 0.19, 0.035), (0, 0.125, 0, 0.2, 0.15, 0.025)], cor)
            p.cano([(-0.123, 0.06, 0), (-0.1, 0.126, 0), (0.1, 0.126, 0), (0.123, 0.06, 0)], 0.005, 'Rope', 4, em='d')
            p.cano([(0, 0.06, -0.098), (0, 0.126, -0.075), (0, 0.126, 0.075), (0, 0.06, 0.098)], 0.005, 'Rope', 4, em='d')


@cid('pesca_telescopio', 0.46, 0.93, 1.46, 'luneta de vigia de cardume no pedestal; observador em -z', frente=0.0)
def luneta(p, rng, i):
    torneado(p, [(0.225, 0), (0.23, 0.01), (0.23, 0.03), (0.2, 0.045), (0.1, 0.06), (0.075, 0.1), (0.06, 0.2), (0.052, 0.7), (0.05, 1.02), (0.065, 1.04), (0.065, 1.07), (0.045, 1.09), (0.045, 1.16)], 'PineMid', (0, 0, 0), 'y', 18, liso=True)
    for q in range(6): parafuso(p, (math.cos(q * math.tau / 6) * 0.165, 0.052, math.sin(q * math.tau / 6) * 0.165), 'y', 0.016, 0.016, 'Rust', 'k')
    for q in range(3):
        with p.frame(0, 0.05, 0, q * 120): p.prisma([(0.05, 0), (0.15, 0), (0.05, 0.2)], 'z', -0.008, 0.008, 'PineMid')
    torneado(p, [(0.055, 1.13), (0.075, 1.15), (0.075, 1.19), (0.03, 1.2)], 'DrillIron', (0, 0, 0), 'y', 14)
    for s in (-1, 1): p.aneis([[(s * 0.092 + x, y, z) for x, z in ((-0.009, -w), (0.009, -w), (0.009, w), (-0.009, w))] for y, w in ((1.17, 0.045), (1.3, 0.03), (1.39, 0.042))], 'PineMid')
    chanfro(p, -0.1, 1.165, -0.045, 0.1, 1.19, 0.045, 'PineMid')
    p.cano([(-0.125, 1.36, 0), (0.125, 1.36, 0)], 0.014, 'DrillIron', 9)
    for s in (-1, 1): torneado(p, [(0.03, 0), (0.03, 0.018)] if s > 0 else [(0.03, -0.018), (0.03, 0)], 'DrillIron', (s * 0.105, 1.36, 0), 'x', 10)
    torneado(p, [(0.02, -0.42), (0.042, -0.42), (0.046, -0.4), (0.034, -0.37), (0.034, -0.32), (0.05, -0.31), (0.054, -0.08), (0.066, -0.07), (0.066, 0.02), (0.06, 0.03), (0.068, 0.3), (0.09, 0.34), (0.09, 0.47), (0.082, 0.48), (0.078, 0.45)], lambda a, k: 'Leather' if a == 5 else 'Brass', (0, 1.36, 0), 'z', 18, (True, False), liso=True)
    torneado(p, [(0.079, 0.45), (0.05, 0.458), (0.004, 0.46)], 'CharLens', (0, 1.36, 0), 'z', 18, (False, True), liso=True)
    torneado(p, [(0.022, -0.4215), (0.02, -0.419)], 'CharLens', (0, 1.36, 0), 'z', 12)
    p.cano([(0.0, 1.3, -0.28), (0.06, 1.22, -0.36), (0.1, 1.2, -0.37)], 0.01, 'DrillIron', 7)
    p.cano([(0.09, 1.2, -0.37), (0.17, 1.2, -0.37)], 0.017, 'Rubber', 9)
    chanfro(p, -0.07, 0.8, 0.05, 0.07, 0.9, 0.062, 'EyeWhite')
    p.texto('CARDUME', (0, 0.85, 0.0635), 0.016, 'BossReserved07', em='d')


@cid('pesca_corda', 0.87, 0.82, 0.25, 'rolo de cabo grosso', solido=None, fora=True, variantes=2)
def corda_rolo(p, rng, i):
    for q in range(3): p.cano([(math.cos(math.tau * k / 14) * (0.36 - 0.02 * q), 0.05 + q * 0.08, math.sin(math.tau * k / 14) * (0.36 - 0.02 * q)) for k in range(14)], 0.045, ('Rope', 'KhakiLight')[i], 5, fechado=True)
    p.cano([(0.36, 0.05, 0), (0.42, 0.045, 0.2), (0.3, 0.045, 0.4)], 0.04, ('Rope', 'KhakiLight')[i], 5)


@cid('pesca_garrafao', 0.40, 0.27, 0.36, 'garrafão com navio dentro', onde='tampo', centra='')
def garrafao(p, rng, i):
    for x in (-0.12, 0.08):
        p.aneis([[(x + s * 0.012, y, z) for y, z in ((0, -0.1), (0, 0.1), (0.05, 0.1), (0.085, 0.075), (0.052, 0.0), (0.085, -0.075), (0.05, -0.1))] for s in (-1, 1)], 'WoodDark')
    chanfro(p, -0.13, 0.008, -0.02, 0.09, 0.034, 0.02, 'WoodDark')
    torneado(p, [(0.03, -0.196), (0.1, -0.2), (0.125, -0.18), (0.133, -0.15), (0.133, 0.02), (0.12, 0.065), (0.07, 0.11), (0.042, 0.13), (0.036, 0.15), (0.036, 0.175), (0.044, 0.178), (0.044, 0.19), (0.036, 0.192)], 'Glass', (0, 0.185, 0), 'x', 20, em='v', liso=True)
    torneado(p, [(0.03, 0.165), (0.034, 0.205)], 'LogEnd', (0, 0.185, 0), 'x', 12)
    p.cano([(0.155 + 0.006 * math.sin(q), 0.185 + math.sin(math.tau * q / 12) * 0.041, math.cos(math.tau * q / 12) * 0.041) for q in range(12)], 0.005, 'Rope', 5, fechado=True)
    p.aneis([[(-0.175, 0.105, -z), (0.04, 0.105, -z), (0.04, 0.105, z), (-0.175, 0.105, z)] if k == 0 else [(-0.18, 0.128 + 0.004 * math.sin(k), -0.1), (0.045, 0.128, -0.1), (0.045, 0.128, 0.1), (-0.18, 0.128, 0.1)] for k, z in enumerate((0.085, 0.1))], 'WaterDeep')
    c = Casco(0.2, 0.05, 0.034, popa=0.75, bico=0.014, lanca=0.012, pe=0.006, alca=0.01)
    with p.frame(-0.065, 0.121, 0, 90):
        c.monta(p, lambda j: ('EyeWhite', 'WoodDark', 'HullRed')[j], 0.026, 9, 3, 0.0, 0.006, 'WoodLight', 'PlankLight')
        for z, h in ((-0.055, 0.095), (0.0, 0.115), (0.05, 0.095)):
            p.cano([(0, 0.02, z), (0, 0.025 + h, z)], 0.0022, 'WoodLight', 5)
            for y0, y1, w0, w1 in ((0.045, 0.045 + h * 0.34, 0.036, 0.031), (0.05 + h * 0.36, 0.05 + h * 0.62, 0.029, 0.023)): p.folha([[(x * w, y, z + 0.004 + 0.009 * (1 - abs(x)) * math.sin(math.pi * k)) for x in (-1, 0, 1)] for y, w, k in ((y0, w0, 0.15), ((y0 + y1) / 2, (w0 + w1) / 2, 0.5), (y1, w1, 0.85))], 'EyeWhite', 0.0015)
        p.cano([(0, 0.045, 0.085), (0, 0.062, 0.125)], 0.0018, 'WoodLight', 5)
        for a, b_ in (((0, 0.118, 0.05), (0, 0.06, 0.122)), ((0, 0.118, -0.055), (0, 0.05, -0.1))): p.cano([a, b_], 0.0008, 'DrillIron', 3, em='d')


grupos = {
    'pesca_a': ['pesca_bilro', 'pesca_renda', 'pesca_mesa_limpeza', 'pesca_gelo', 'pesca_caixa_isopor', 'pesca_boias_parede', 'pesca_remos', 'pesca_motor', 'pesca_carretel', 'pesca_rede_dormir'],
    'pesca_b': ['pesca_carteira', 'pesca_teatro', 'pesca_barco_votivo', 'pesca_santa', 'pesca_covo', 'pesca_muamba', 'pesca_telescopio', 'pesca_corda', 'pesca_garrafao', 'pesca_rede_teto'],
    'pesca_c': ['pesca_varal_peixe', 'pesca_canoa', 'pesca_casco_virado', 'pesca_trave', 'pesca_lanterna'],
    'pesca_d': ['pesca_casco_obra', 'pesca_jangada', 'pesca_coqueiro']}


if __name__ == '__main__': trabalha(__file__, grupos)
