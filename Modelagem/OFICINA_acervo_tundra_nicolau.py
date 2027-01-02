import math, random
from mathutils import Vector
from OFICINA_acervo_forma_casa import fino, suaveFina, varreFina, laminaFina, Pintura, cantosFina
from OFICINA_acervo_forma_lazer import tor, cx, ripa, tubo, aro, macio, bolha, spline, arte
import OFICINA_acervo_forma as fm

tinta, creme, neve, sombra = 'HullRed', 'CharFur', 'Snow', 'SnowMid'
listras = {'doces': ('HullRed', 'EyeWhite'), 'brinquedos': ('BossReserved02', 'BlossomYellow'), 'velas': ('TrinitMid', 'CharFur'), 'vinho': ('CastleBanner', 'CharFur')}


def volta(n, r, fase=0.0, rz=None): return [(math.cos(math.tau * (i + fase) / n) * r, math.sin(math.tau * (i + fase) / n) * (rz or r)) for i in range(n)]


def capa(p, contorno, y, h, semente=1, sobra=1.05, em='k', cor=neve):
    rng = random.Random(semente)
    cu, cv = sum(q[0] for q in contorno) / len(contorno), sum(q[1] for q in contorno) / len(contorno)
    treme = [rng.uniform(0.93, 1.06) for _ in contorno]
    linhas = [[(cu + (u - cu) * f * (1 + (t - 1) * g), y + h * e * (1 + (t - 1) * g), cv + (v - cv) * f * (1 + (t - 1) * g)) for (u, v), t in zip(contorno, treme)] for f, e, g in ((1.0, 0.0, 0), (sobra, 0.28, 1), (0.99, 0.66, 1), (0.82, 0.92, 1), (0.42, 1.0, 1))]
    return p.aneis(linhas, cor, liso=True, em=em)


def capaR(p, x0, z0, x1, z1, y, h, semente=1, r=0.1, em='k', sobra=1.04):
    w, d = x1 - x0, z1 - z0
    base = [(u + (x0 + x1) / 2, v + (z0 + z1) / 2) for u, v in cantosFina(w, d, min(r, w * 0.45, d * 0.45), 2)]
    return capa(p, base, y, h, semente, sobra, em)


def pingente(p, x, y, z, h, r=0.03, em='d'): tor(p, [(r, 0.0), (r * 0.72, -h * 0.35), (r * 0.3, -h * 0.75), (0.002, -h)], 'GlacierIce', 5, (x, y, z), em=em)


def chama(p, x, y, z, h=0.07): tor(p, [(h * 0.05, 0), (h * 0.24, h * 0.3), (h * 0.16, h * 0.62), (0.001, h)], 'TorchGlow', 6, (x, y, z), em='g')


def velinha(p, x, y, z, h=0.15, r=0.03, cor='CharFur', acesa=True):
    tor(p, [(r * 1.4, 0), (r * 1.05, r * 0.45), (r, h), (r * 0.5, h - r * 0.2)], cor, 8, (x, y, z))
    if acesa: chama(p, x, y + h - r * 0.1, z, r * 2.6)
    else: tor(p, [(r * 0.14, 0), (r * 0.1, r * 0.9)], 'Soot', 4, (x, y + h - r * 0.3, z))


def cavalo(p, cor='EyeWhite', crina='BlossomYellow', sela=tinta, manta='BossReserved02', casco='AgedGold', cheio=1, galope=0.0):
    n, k = (12, 3) if cheio else (8, 2)
    s = lambda l: fm.seccoes(l, k)
    fm.pele(p, s([((0, 0.05, -0.47), 0.05, 0.06, 0.07), ((0, 0.05, -0.38), 0.135, 0.13, 0.16), ((0, 0.02, -0.2), 0.15, 0.14, 0.17), ((0, 0.0, 0.02), 0.135, 0.13, 0.155), ((0, 0.03, 0.2), 0.14, 0.15, 0.17), ((0, 0.08, 0.32), 0.11, 0.15, 0.16), ((0, 0.1, 0.41), 0.045, 0.07, 0.08)]), cor, n)
    fm.pele(p, s([((0, 0.04, 0.2), 0.1, 0.14, 0.14), ((0, 0.2, 0.33), 0.085, 0.13, 0.13), ((0, 0.37, 0.42), 0.066, 0.1, 0.1), ((0, 0.5, 0.48), 0.06, 0.085, 0.085), ((0, 0.53, 0.56), 0.066, 0.075, 0.085), ((0, 0.47, 0.66), 0.054, 0.056, 0.066), ((0, 0.41, 0.74), 0.046, 0.046, 0.046), ((0, 0.375, 0.79), 0.034, 0.03, 0.034)]), cor, n)
    for l in (-1, 1):
        tor(p, [(0.026, 0), (0.03, 0.03), (0.016, 0.075), (0.002, 0.105)], cor, 6, (l * 0.036, 0.585, 0.52))
        fm.olho(p, (l * 0.06, 0.515, 0.6), 0.017, l, 'BarkDark')
        bolha(p, (l * 0.024, 0.395, 0.79), (0.008, 0.006, 0.006), 'EyeBlack', 6, 3, 'd')
        sobe = 0.05 * l + galope
        for pts, raios in (([(l * 0.085, 0.0, 0.27), (l * 0.1, -0.14, 0.4 + sobe), (l * 0.1, -0.22 + sobe, 0.52 + sobe), (l * 0.1, -0.36 + sobe, 0.47 + sobe), (l * 0.1, -0.45 + sobe, 0.43 + sobe), (l * 0.1, -0.52 + sobe, 0.46 + sobe)], (0.085, 0.056, 0.04, 0.029, 0.034, 0.045)), ([(l * 0.085, 0.0, -0.36), (l * 0.105, -0.18, -0.39 - sobe), (l * 0.1, -0.3, -0.52 - sobe), (l * 0.1, -0.44, -0.53 - sobe), (l * 0.1, -0.53, -0.56 - sobe), (l * 0.1, -0.6, -0.52 - sobe)], (0.115, 0.08, 0.044, 0.03, 0.035, 0.046))):
            p.cano(pts, raios, lambda i, q: casco if i >= 4 else cor, 8 if cheio else 5)
    for i in range(7 if cheio else 5):
        t = i / (6 if cheio else 4)
        a = Vector((0, 0.24, 0.2)).lerp(Vector((0, 0.6, 0.47)), t)
        lado = 1 if i % 2 else -1
        fm.mecha(p, [a + Vector((0, 0, 0.02)), a + Vector((lado * 0.05, 0.015, -0.05)), a + Vector((lado * 0.085, -0.07, -0.06)), a + Vector((lado * 0.09, -0.17, -0.015))], 0.034, crina, 5 if cheio else 4)
    fm.mecha(p, [(0, 0.6, 0.5), (0.01, 0.62, 0.57), (-0.012, 0.555, 0.635)], 0.022, crina, 5)
    for l in (-1, 0, 1): fm.mecha(p, [(0, 0.1, -0.45), (l * 0.03, 0.13, -0.56), (l * 0.06, -0.02, -0.68), (l * 0.05, -0.24, -0.64 - 0.03 * l), (l * 0.09, -0.36, -0.72)], 0.05, crina, 6 if cheio else 4)
    dorso = lambda ang, z, r: (math.sin(math.radians(ang)) * (0.145 + r), 0.01 + math.cos(math.radians(ang)) * (0.14 + r) * (1.0 if abs(ang) < 90 else 1.12), z)
    nu = 8 if cheio else 6
    for a, z0, z1, r, c in ((112, -0.19, 0.17, 0.008, manta), (66, -0.13, 0.12, 0.026, sela)): p.folha([[dorso(-a + 2 * a * i / nu, z0 + (z1 - z0) * j / 2, r) for j in range(3)] for i in range(nu + 1)], c, 0.012, True)
    for z, h in ((-0.13, 0.075), (0.12, 0.05)): p.cano([dorso(ang, z, 0.03 + h * max(0, 1 - abs(ang) / 50)) for ang in (-60, -35, 0, 35, 60)], [0.012, 0.02, 0.026, 0.02, 0.012], casco, 6)
    p.cano([(math.sin(math.tau * i / 10) * 0.118, 0.1 + math.cos(math.tau * i / 10) * 0.155 , 0.29 - 0.05 * math.cos(math.tau * i / 10)) for i in range(10)], 0.013, tinta, 5, fechado=True)
    for i in range(5 if cheio else 0):
        a = math.radians(-70 + 35 * i)
        bolha(p, (math.sin(a) * 0.12, 0.02 - math.cos(a) * 0.09, 0.37 - abs(math.sin(a)) * 0.06), 0.017, casco, 6, 4, 'd')
    for y, z, rx, ry in ((0.445, 0.7, 0.054, 0.058), (0.515, 0.6, 0.07, 0.082)): p.cano([(math.cos(math.tau * i / 8) * rx, y + math.sin(math.tau * i / 8) * ry, z + math.sin(math.tau * i / 8) * ry * 0.5) for i in range(8)], 0.008, tinta, 4, fechado=True, em='d')
    for l in (-1, 1): p.cano([(l * 0.054, 0.44, 0.7), (l * 0.11, 0.33, 0.5), (l * 0.06, 0.2, 0.13)], 0.007, tinta, 4, em='d')


peles = (('EyeWhite', 'BlossomYellow', 'HullRed', 'BossReserved02'), ('Leather', 'CharFur', 'TrinitMid', 'AgedGold'), ('WolfGray', 'EyeWhite', 'BossReserved02', 'HullRed'), ('CharStrap', 'WolfGray', 'HullRed', 'AgedGold'), ('CharFur', 'Leather', 'VerdigrisDark', 'CastleBanner'), ('ScorpionAmber', 'EyeWhite', 'CastleBanner', 'BossReserved05'))


def boneca(p, x, y, z, h=0.32, vestido=tinta, cabelo='BarkDark', giro=0.0, senta=False, avental='EyeWhite', chapeu=None, em='k', olha=0.0, fina=False, mini=False):
    with p.frame(x, y, z, giro, 0, 0, h):
        base = -0.28 if senta else 0.0
        with p.frame(0, base, 0):
            niveis = [(0.2, 0.3), (0.21, 0.32), (0.13, 0.5), (0.085, 0.58), (0.1, 0.66), (0.05, 0.71)] if not senta else [(0.17, 0.28), (0.18, 0.31), (0.12, 0.44), (0.085, 0.57), (0.1, 0.66), (0.05, 0.71)]
            tor(p, niveis, lambda i, q: avental if i == 1 and q % 3 == 0 else vestido, 12 if fina else 6 if mini else 9, em=em)
            for l in (-1, 1):
                perna = [(l * 0.06, 0.34, 0.05), (l * 0.07, 0.33, 0.26), (l * 0.08, 0.33, 0.35), (l * 0.08, 0.36, 0.42)] if senta else [(l * 0.06, 0.32, 0), (l * 0.065, 0.09, 0), (l * 0.065, 0.035, 0.01), (l * 0.065, 0.03, 0.085)]
                p.cano(perna, [0.03, 0.03, 0.042, 0.032], lambda i, q: creme if i == 0 else 'CharStrap', 7 if fina else 4 if mini else 6, em=em)
                p.cano(([(l * 0.085, 0.645, 0), (l * 0.17, 0.43, 0.09)] if mini else [(l * 0.085, 0.645, 0), (l * 0.16, 0.54, 0.03), (l * 0.17, 0.43, 0.09)]), [0.036, 0.024] if mini else [0.036, 0.032, 0.024], vestido, 6 if fina else 4 if mini else 5, em=em)
                if not mini: bolha(p, (l * 0.172, 0.41, 0.1), 0.026, 'Skin', 6 if fina else 5, 4 if fina else 3, em)
            bolha(p, (0, 0.845, 0), (0.135, 0.145, 0.13), 'Skin', 12 if fina else 6 if mini else 9, 8 if fina else 4 if mini else 6, em)
            bolha(p, (0, 0.865, -0.022), (0.15, 0.155, 0.135), cabelo, 12 if fina else 6 if mini else 9, 6 if fina else 3 if mini else 4, em, de=-20)
            for l in (-1, 1):
                if not mini: bolha(p, (l * 0.135, 0.8, -0.01), (0.04, 0.075, 0.045), cabelo, 6 if fina else 5, 4 if fina else 3, em)
                tor(p, [(0.026, 0), (0.018, 0.014)], 'EyeBlack', 5 if mini else 8, (l * 0.05 + olha * 0.01, 0.85, 0.114), 'z', em='d')
                if not mini: tor(p, [(0.024, 0), (0.012, 0.007)], 'MushroomRed', 6, (l * 0.078, 0.805, 0.099), 'z', em='d')
            if not mini: p.cano([(-0.034, 0.792, 0.116), (0, 0.779, 0.124), (0.034, 0.792, 0.116)], 0.007, 'HullRed', 4, em='d')
            if chapeu: tor(p, [(0.155, 0.93), (0.16, 0.965), (0.1, 1.08), (0.012, 1.24)], lambda i, q: 'EyeWhite' if i == 0 else chapeu, 10, em=em)


def piao(p, x, y, z, r=0.06, cores=(tinta, 'BlossomYellow', 'BossReserved02')): tor(p, [(0.004, 0), (r * 0.5, r * 0.6), (r, r * 1.15), (r * 0.85, r * 1.5), (r * 0.18, r * 1.7), (r * 0.14, r * 2.4), (r * 0.2, r * 2.5)], lambda i, q: cores[i % 3], 12, (x, y, z))


def tambor(p, x, y, z, r=0.1, h=0.13):
    tor(p, [(r, 0), (r, h)], lambda i, q: tinta if q % 2 else 'BossReserved02', 12, (x, y, z), liso=False)
    for e in (0.0, h - 0.02): tor(p, [(r * 1.07, e), (r * 1.07, e + 0.02), (r * 0.96, e + 0.024)], 'BlossomYellow', 12, (x, y, z))
    p.disco_chao((x, y + h + 0.006, z), r * 0.96, creme, 12)


def trem(p, x, y, z, s=1.0, giro=0):
    with p.frame(x, y, z, giro, 0, 0, s):
        for k, (cor, q) in enumerate((('HullRed', 0), ('TrinitMid', 1), ('BossReserved02', 2))):
            with p.frame(0, 0, -q * 0.29):
                macio(p, -0.06, 0.04, -0.12, 0.06, 0.07, 0.12, 'CharStrap', 0.02)
                for l in (-1, 1):
                    for w in (-0.075, 0.075): tor(p, [(0.036, 0), (0.036, l * 0.018), (0.012, l * 0.026)], 'BlossomYellow', 10, (l * 0.055, 0.036, w), 'x')
                if k == 0:
                    tor(p, [(0.045, -0.02), (0.05, 0.1), (0.03, 0.115)], cor, 12, (0, 0.115, 0), 'z')
                    macio(p, -0.06, 0.07, -0.12, 0.06, 0.2, -0.02, cor, 0.015)
                    macio(p, -0.07, 0.2, -0.13, 0.07, 0.215, -0.01, 'CharStrap', 0.015)
                    tor(p, [(0.014, 0), (0.014, 0.05), (0.024, 0.07), (0.02, 0.08)], 'CharStrap', 8, (0, 0.155, 0.07))
                else:
                    macio(p, -0.06, 0.07, -0.115, 0.06, 0.13, 0.115, cor, 0.015)
                    for w in (-0.06, 0.0, 0.06): bolha(p, (0, 0.135, w), 0.034, ('MushroomRed', 'BlossomYellow', 'EyeWhite')[int(w * 20) % 3], 8, 5)


def coracao(p, x, y, z, s=0.1, cor='BarkDark', em='k'):
    pts = [(0, -0.62), (0.4, -0.22), (0.56, 0.12), (0.46, 0.4), (0.22, 0.46), (0, 0.26), (-0.22, 0.46), (-0.46, 0.4), (-0.56, 0.12), (-0.4, -0.22)]
    laminaFina(p, [(u * s, v * s) for u, v in pts], s * 0.14, cor, lambda u, v, t: (x + u, y + v, z + t), em=em)
    p.cano([(x + u * s * 0.76, y + v * s * 0.76, z + s * 0.15) for u, v in pts], s * 0.035, 'EyeWhite', 4, em='d', fechado=True)


def bengala(p, x, y, z, h=0.2, giro=0):
    with p.frame(x, y, z, giro): p.cano([(0, h * t, 0) for t in (0, 0.18, 0.36, 0.54, 0.72)] + [(h * 0.04, h * 0.86, 0), (h * 0.16, h * 0.96, 0), (h * 0.28, h * 0.86, 0), (h * 0.3, h * 0.74, 0)], h * 0.05, lambda i, q: ('EyeWhite', 'HullRed')[i % 2], 6)


def maca(p, x, y, z, r=0.045):
    bolha(p, (x, y + r, z), (r, r * 0.95, r), 'MushroomRed', 9, 6)
    tubo(p, [(x, y + r * 1.8, z), (x, y + r * 4.0, z)], 0.006, 'WoodLight', 5)


def caldeirao(p, x, y, z, r=0.27, cor='CopperWorn'):
    tor(p, [(r * 0.55, 0), (r * 0.92, r * 0.22), (r, r * 0.7), (r * 0.94, r * 1.2), (r * 1.06, r * 1.3), (r * 1.0, r * 1.34), (r * 0.88, r * 1.24), (r * 0.9, r * 1.1)], cor, 18, (x, y, z), tampas=(True, False))
    tor(p, [(r * 0.905, r * 1.08), (r * 0.3, r * 1.1)], 'CastleBanner', 18, (x, y, z), tampas=(False, True))
    for i in range(4): tor(p, [(0.035, 0), (0.035, 0.012)], 'BlossomYellow', 8, (x + math.cos(i * 1.7) * r * 0.5, y + r * 1.095, z + math.sin(i * 1.7) * r * 0.5))
    for l in (-1, 1): aro(p, (x + l * r * 1.02, y + r * 1.05, z), 0.05, 0.01, 'CharStrap', 'x', 10, 5)
    tubo(p, [(x + 0.05, y + r * 1.0, z), (x + 0.14, y + r * 1.9, z + 0.05), (x + 0.2, y + r * 2.1, z + 0.06)], 0.011, 'WoodDark', 6)


def canecaDe(p, x, y, z, cor='EyeWhite', s=1.0, giro=0):
    with p.frame(x, y, z, giro, 0, 0, s):
        tor(p, [(0.034, 0), (0.04, 0.02), (0.038, 0.09), (0.033, 0.09), (0.033, 0.072)], cor, 10, tampas=(True, False))
        p.disco_chao((0, 0.074, 0), 0.0335, 'CastleBanner', 10)
        p.cano([(0.036, 0.072, 0), (0.066, 0.066, 0), (0.066, 0.034, 0), (0.038, 0.026, 0)], 0.007, cor, 5)


vendas = ('doces', 'brinquedos', 'velas', 'vinho')
letreiros = {'doces': 'DOCES DA AVO', 'brinquedos': 'BRINQUEDOS', 'velas': 'VELAS DE MEL', 'vinho': 'VINHO QUENTE'}


@fino('nic_barraca', 2.9, 2.3, 3.0, 'barraca da feira de inverno; freguês em +z, vendedor entre o balcão e a prateleira do fundo', familia='cidade', variantes=4, fora=True, luz=(0, 2.05, 0.2), brilho=('TorchGlow', 8.0, 2.6), centra='', solido=[(-1.3, 0, 0.42, 1.3, 0.98, 0.98), (-1.3, 0, -0.98, 1.3, 2.2, -0.62), (-1.3, 0, -0.98, -1.18, 2.2, 0.98)])
def barraca(p, rng, i):
    tipo = vendas[i]
    a, c = listras[tipo]
    for x in (-1.22, 1.22):
        for z in (-0.9, 0.9): cx(p, x - 0.06, 0, z - 0.06, x + 0.06, 2.42, z + 0.06, 'WoodDark', 0.014)
        ripa(p, (x, 2.32, -0.98), (x, 2.32, 0.98), 0.1, 0.12, 'WoodDark', 0.012)
        ripa(p, (x, 2.3, 0), (x, 2.82, 0), 0.09, 0.09, 'WoodDark')
    for y, cor in ((0.98, 'WoodLight'),): macio(p, -1.32, y - 0.06, 0.4, 1.32, y, 1.02, cor, 0.03)
    for q in range(9): cx(p, -1.28 + q * 0.2845, 0.06, 0.84, -1.28 + (q + 1) * 0.2845 - 0.012, 0.92, 0.88, ('PlankDark', 'WoodDark', 'PlankDark')[q % 3], 0.008)
    for q in range(7): cx(p, -1.28, 0.05 + q * 0.31, -0.96, 1.28, 0.35 + q * 0.31, -0.91, ('WoodDark', 'PlankDark')[q % 2], 0.008)
    for q in range(3): cx(p, -1.26, 0.05 + q * 0.31, -0.84, -1.2, 0.35 + q * 0.31, 0.84, ('PlankDark', 'WoodDark')[q % 2], 0.008)
    for y in (1.02, 1.5): cx(p, -1.2, y, -0.93, 1.2, y + 0.04, -0.62, 'WoodLight', 0.008)
    for x in (-0.9, 0.9):
        for y in (1.02, 1.5): ripa(p, (x, y - 0.18, -0.9), (x, y, -0.68), 0.04, 0.04, 'WoodDark', 0.005)
    n = 10
    borda = [(-1.42 + 2.84 * q / n) for q in range(n + 1)]
    for s in (-1, 1):
        for q in range(n):
            x0, x1, cor = borda[q], borda[q + 1], (a, c)[q % 2]
            meio, fim = (x0 + x1) / 2, 2.3
            p.aneis([[(x0, 2.88 - e, 0.0), (x0, 2.36 - e, s * 1.1), (x1, 2.36 - e, s * 1.1), (x1, 2.88 - e, 0.0)] for e in (0.03, 0.0)], cor)
            p.aneis([[(x0, 2.37, z), (x0, 2.2, z), (x0 + (meio - x0) * 0.4, 2.12, z), (meio, 2.09, z), (x1 - (x1 - meio) * 0.4, 2.12, z), (x1, 2.2, z), (x1, 2.37, z)] for z in (s * 1.09, s * 1.115)], cor)
    for s in (-1, 1): p.aneis([[(s * 1.3, 2.36, -0.95), (s * 1.3, 2.36, 0.95), (s * 1.3, 2.84, 0.0)], [(s * 1.34, 2.36, -0.95), (s * 1.34, 2.36, 0.95), (s * 1.34, 2.84, 0.0)]], a)
    m = 8
    linhas = []
    for q in range(m + 1):
        x, t = -1.4 + 2.8 * q / m, rng.uniform(0.8, 1.15)
        g = 0.35 if q in (0, m) else 1.0
        cai = rng.uniform(0.78, 1.06)
        em_ = lambda z, e: (x, 2.88 - abs(z) * 0.473 + e, z)
        linhas.append([em_(-cai, 0.004), em_(-cai * 1.02, 0.07 * t * g), em_(-cai * 0.85, 0.13 * t * g), em_(-0.35, 0.16 * t * g), em_(0.0, 0.15 * t * g), em_(0.35, 0.16 * t * g), em_(cai * 0.85, 0.13 * t * g), em_(cai * 1.02, 0.07 * t * g), em_(cai, 0.004), em_(0.0, 0.004)])
    p.aneis(linhas, neve, liso=True)
    for x in (-1.05, -0.35, 0.3, 0.95): pingente(p, x + rng.uniform(-0.1, 0.1), 2.12, 1.1, rng.uniform(0.09, 0.2), 0.018)
    macio(p, -0.98, 2.36, 1.12, 0.98, 2.74, 1.17, 'WoodDark', 0.05)
    macio(p, -0.93, 2.405, 1.165, 0.93, 2.695, 1.178, a, 0.04)
    for x in (-0.8, 0.8): ripa(p, (x, 2.36, 1.13), (x, 2.5, 0.72), 0.04, 0.04, 'WoodDark')
    p.texto(letreiros[tipo], (0, 2.55, 1.181), 0.19, 'EyeWhite' if tipo != 'doces' else 'BlossomYellow', largura=1.6)
    p.cano([(-1.2, 2.24, 0.93), (-0.6, 2.13, 0.95), (0, 2.22, 0.95), (0.6, 2.13, 0.95), (1.2, 2.24, 0.93)], 0.006, 'CharStrap', 4, em='d')
    for x in (-1.0, -0.6, -0.2, 0.2, 0.6, 1.0): bolha(p, (x, 2.12 + abs(math.cos(x * 2.6)) * 0.07, 0.945), 0.03, 'TorchGlow', 7, 5, 'g')
    tubo(p, [(0, 2.8, 0.2), (0, 2.3, 0.2)], 0.008, 'CharStrap', 5)
    tor(p, [(0.1, 2.3), (0.02, 2.34)], 'CharStrap', 8, (0, 0, 0.2))
    tor(p, [(0.055, 2.08), (0.065, 2.2), (0.05, 2.3)], 'TorchGlow', 8, (0, 0, 0.2), em='g')
    tor(p, [(0.075, 2.05), (0.075, 2.08)], 'CharStrap', 8, (0, 0, 0.2))
    if tipo == 'doces':
        for q in range(7): coracao(p, -0.95 + q * 0.32, 1.92 - 0.03 * (q % 2), 0.9, 0.13 if q % 2 else 0.17, ('BarkDark', 'Leather')[q % 2])
        for q in range(7): tubo(p, [(-0.95 + q * 0.32, 1.95, 0.9), (-0.95 + q * 0.32, 2.47, 0.9)], 0.004, 'HullRed', 4, em='d')
        macio(p, -1.15, 0.98, 0.5, -0.45, 1.01, 0.92, 'SteelGrayLight', 0.02)
        for q in range(8): maca(p, -1.05 + (q % 4) * 0.165, 1.01, 0.6 + (q // 4) * 0.2)
        for x in (0.05, 0.4):
            tor(p, [(0.09, 0.98), (0.1, 1.0), (0.1, 1.18), (0.09, 1.19)], 'EyeWhite' if x > 0.2 else 'BossReserved05', 12, (x, 0, 0.62), tampas=(True, False))
            tor(p, [(0.09, 1.16), (0.02, 1.165)], 'BarkDark', 12, (x, 0, 0.62), tampas=(False, True))
            for q in range(6): bengala(p, x + math.cos(q * 1.05) * 0.055, 1.1, 0.62 + math.sin(q * 1.05) * 0.055, 0.24, q * 60)
        for q in range(3): fm.paoDe(p, 0.92, 0.98 + 0.075 * (q == 2), 0.58 + 0.2 * (q % 2) + 0.1 * (q == 2), 0.4, 0.15, 0.11, 90)
        for y in (1.06, 1.54):
            for q in range(6): tor(p, [(0.075, 0), (0.08, 0.02), (0.08, 0.17), (0.055, 0.2), (0.06, 0.24), (0.01, 0.26)], lambda k, u, q=q: ('MushroomRed', 'BlossomYellow', 'BushGreen', 'BlossomPink')[q % 4] if k in (1,) else 'EyeWhite' if k < 3 else 'WoodLight', 10, (-1.0 + q * 0.4, y, -0.77))
    if tipo == 'brinquedos':
        for q in range(5): boneca(p, -1.0 + q * 0.5, 1.06, -0.77, 0.34, ('HullRed', 'BossReserved02', 'TrinitMid', 'ScorpionAmber', 'CastleBanner')[q], ('BarkDark', 'BlossomYellow', 'CharStrap')[q % 3], mini=True)
        for q in (0, 2):
            with p.frame(-0.85 + q * 0.3, 1.76, -0.77, 75, 0, 0, 0.34): cavalo(p, *peles[q], cheio=0)
            cx(p, -0.85 + q * 0.3 - 0.13, 1.54, -0.83, -0.85 + q * 0.3 + 0.13, 1.565, -0.71, 'WoodDark')
        tambor(p, 0.35, 1.54, -0.77, 0.12, 0.17)
        for q in range(3): piao(p, 0.62 + q * 0.2, 1.54, -0.77, 0.07, ((tinta, 'BlossomYellow', 'EyeWhite'), ('BossReserved02', 'EyeWhite', 'BlossomYellow'))[q % 2])
        trem(p, -0.35, 0.98, 0.66, 1.0, 90)
        tambor(p, 0.35, 0.98, 0.62)
        for q in range(4): piao(p, 0.62 + (q % 2) * 0.17, 0.98, 0.55 + (q // 2) * 0.22, 0.055, ((tinta, 'BlossomYellow', 'EyeWhite'), ('BossReserved02', 'EyeWhite', 'BlossomYellow'))[q % 2])
        boneca(p, 1.05, 0.98, 0.7, 0.36, 'TrinitMid', 'BarkDark', -10, True, chapeu='HullRed')
    if tipo == 'velas':
        for q in range(9): velinha(p, -1.12 + (q % 5) * 0.2, 0.98, 0.56 + (q // 5) * 0.24, rng.uniform(0.1, 0.26), rng.uniform(0.024, 0.04), ('CharFur', 'ScorpionAmber', 'HullRed', 'CharFur')[q % 4], acesa=q % 2 == 0)
        for q in range(3):
            with p.frame(0.25 + q * 0.34, 0.98, 0.66):
                tor(p, [(0.09, 0), (0.09, 0.02)], 'AgedGold', 8)
                tor(p, [(0.055, 0.02), (0.06, 0.15)], 'TorchGlow', 8, em='g')
                for a in range(4): tubo(p, [(math.cos(a * math.pi / 2) * 0.078, 0.02, math.sin(a * math.pi / 2) * 0.078), (math.cos(a * math.pi / 2) * 0.078, 0.2, math.sin(a * math.pi / 2) * 0.078)], 0.007, 'AgedGold', 5)
                tor(p, [(0.1, 0.2), (0.03, 0.28), (0.012, 0.3)], 'AgedGold', 8)
                aro(p, (0, 0.33, 0), 0.032, 0.005, 'AgedGold', 'z', 10, 4)
        for y in (1.06, 1.54):
            for q in range(8): velinha(p, -1.05 + q * 0.3, y, -0.77, 0.12 + 0.03 * ((q * 5) % 6), 0.032 + 0.006 * (q % 3), ('CharFur', 'ScorpionAmber', 'HullRed', 'TrinitMid')[(q + (y > 1.2)) % 4], acesa=q % 3 == 0)
        for q in range(8):
            tubo(p, [(-0.95 + q * 0.27, 2.49, 0.86), (-0.95 + q * 0.27, 2.02, 0.86)], 0.003, 'EyeWhite', 4, em='d')
            tor(p, [(0.004, 0), (0.016, 0.03), (0.018, 0.22), (0.004, 0.24)], ('CharFur', 'ScorpionAmber')[q % 2], 7, (-0.95 + q * 0.27, 1.8, 0.86))
    if tipo == 'vinho':
        tor(p, [(0.2, 0.98), (0.24, 1.0), (0.24, 1.1), (0.2, 1.12)], 'CharStrap', 14, (-0.72, 0, 0.7))
        caldeirao(p, -0.72, 1.12, 0.7, 0.24)
        for q in range(9): canecaDe(p, -0.2 + (q % 5) * 0.15, 0.98, 0.58 + (q // 5) * 0.2, ('EyeWhite', 'HullRed', 'BossReserved05')[q % 3], 1.0, q * 40)
        for y in (1.06, 1.54):
            for q in range(9): tor(p, [(0.045, 0), (0.05, 0.02), (0.05, 0.19), (0.02, 0.25), (0.019, 0.33), (0.022, 0.34)], ('TrinitDark', 'CastleBanner', 'BarkDark')[(q + (y > 1.2)) % 3], 8, (-1.05 + q * 0.26, y, -0.77))
        fm.cesta(p, 0.98, 0.98, 0.7, 0.16, 0.13)
        for q in range(5): bolha(p, (0.98 + math.cos(q * 1.26) * 0.075, 1.12, 0.7 + math.sin(q * 1.26) * 0.075), 0.045, 'JumpOrange', 8, 5)


@fino('nic_carrossel', 9.0, 9.0, 6.6, 'carrossel antigo da praça; a colisão do piso e do miolo vai no lugar', familia='cidade', fora=True, luz=(0, 2.95, 2.4), brilho=('TorchGlow', 15.0, 4.2), centra='', solido=None)
def carrossel(p, rng, i):
    n = 24
    r0, topo = 4.05, 3.35
    tor(p, [(4.42, -0.3), (4.42, 0.13), (4.38, 0.17), (4.0, 0.17)], lambda a, q: ('WoodDark', 'PlankDark')[q % 2], n, tampas=(False, False), liso=False)
    tor(p, [(r0, 0.1), (r0, 0.3), (r0 + 0.05, 0.31), (r0 + 0.05, 0.36), (r0 - 0.05, 0.38), (2.55, 0.38), (1.0, 0.38)], lambda a, q: ('HullRed', 'CharFur')[q % 2] if a == 0 else 'AgedGold' if a < 4 else ('PlankLight', 'WoodLight', 'PlankLight', 'PlankDark')[(q + a) % 4], n, tampas=(False, False), liso=False)
    m = 12
    tor(p, [(1.12, 0.38), (1.12, 0.52), (1.02, 0.56), (1.02, 2.5), (1.12, 2.56), (1.2, 2.74), (1.2, 2.9), (0.6, 3.2)], lambda a, q: 'AgedGold' if a in (0, 1, 3, 5) else ('HullRed', 'BossReserved02', 'TrinitMid')[q % 3] if a == 2 else 'CharFur', m, tampas=(False, False), liso=False)
    for q in range(m):
        g = 360 * (q + 0.5) / m
        with p.frame(0, 0, 0, 90 - g):
            f = 1.02 * math.cos(math.pi / m) + 0.004
            t = Pintura(p, -0.17, 0.85, 0.17, 2.25, f)
            t.bola(0.5, 0.5, 0.5, 'AgedGold', 16, 1.0)
            if q % 2: t.bola(0.5, 0.5, 0.42, 'Frost', 16)
            else:
                t.bola(0.5, 0.5, 0.42, 'BossReserved05', 16)
                t.bola(0.5, 0.42, 0.24, 'EyeWhite', 12)
                t.bola(0.5, 0.56, 0.17, 'EyeWhite', 12)
            for u, v in ((0.5, 0.92), (0.5, 0.08)): t.bola(u, v, 0.16, 'BlossomYellow', 8)
        a = math.tau * q / m
        tubo(p, [(math.cos(a) * 1.05, 0.5, math.sin(a) * 1.05), (math.cos(a) * 1.05, 2.6, math.sin(a) * 1.05)], 0.04, 'AgedGold', 6)
    alto = lambda r: topo + (4.3 - r) / 4.3 * 1.55
    tor(p, [(4.3, topo - 0.02), (4.3, topo + 0.03), (3.0, alto(3.0)), (1.5, alto(1.5) + 0.12), (0.35, alto(0.35) + 0.3)], lambda a, q: ('HullRed', 'CharFur')[q % 2], n, tampas=(False, True), liso=False)
    tor(p, [(0.62, 3.12), (2.2, 3.22), (4.3, topo - 0.02)], lambda a, q: ('CharFur', 'BossReserved05')[q % 2], n, tampas=(True, False), liso=False)
    for q in range(m):
        a = math.tau * (q + 0.5) / m
        ripa(p, (math.cos(a) * 1.0, 3.06, math.sin(a) * 1.0), (math.cos(a) * 4.2, topo - 0.08, math.sin(a) * 4.2), 0.09, 0.12, 'WoodDark')
    for q in range(n):
        a0, a1 = math.tau * (q + 0.5) / n, math.tau * (q + 1.5) / n
        em_ = lambda t, y, r: (math.cos(a0 + (a1 - a0) * t) * r, y, math.sin(a0 + (a1 - a0) * t) * r)
        perfil = [(0, topo + 0.12), (0, topo - 0.3), (0.2, topo - 0.42), (0.5, topo - 0.48), (0.8, topo - 0.42), (1, topo - 0.3), (1, topo + 0.12)]
        p.aneis([[em_(t, y, r) for t, y in perfil] for r in (4.29, 4.35)], ('CharFur', 'HullRed')[q % 2])
        bolha(p, em_(0.5, topo - 0.2, 4.38), 0.06, 'TorchGlow', 7, 5, 'g')
        bolha(p, em_(0.0, topo + 0.08, 4.37), (0.05, 0.05, 0.05), 'AgedGold', 6, 4, 'd')
    aro(p, (0, topo + 0.13, 0), 4.33, 0.055, 'AgedGold', 'y', n, 6)
    borda = [rng.uniform(0.86, 1.06) for _ in range(n)]
    ponto = lambda q, r, e: (math.cos(math.tau * (q + 0.5) / n) * r, alto(r) + (0.1 if r < 2 else 0.0) + e, math.sin(math.tau * (q + 0.5) / n) * r)
    p.aneis([[ponto(q, r * (borda[q] if r > 2 else 1), e) for q in range(n)] for r, e in ((3.55, 0.0), (3.6, 0.1), (3.35, 0.2), (2.2, 0.24), (1.0, 0.3), (0.42, 0.42))], neve, liso=True)
    for s in range(3):
        a = 0.7 + s * 2.1
        capa(p, [(math.cos(a) * 3.98 + u, math.sin(a) * 3.98 + v) for u, v in volta(9, 0.42)], alto(3.98) - 0.05, 0.2, s)
    tor(p, [(0.35, 4.98), (0.4, 5.1), (0.3, 5.2), (0.3, 5.55), (0.42, 5.62), (0.36, 5.72), (0.12, 6.0), (0.05, 6.2)], lambda a, q: 'AgedGold' if a in (0, 1, 3, 4) else ('HullRed', 'CharFur')[q % 2], 12, liso=False)
    bolha(p, (0, 6.3, 0), 0.15, 'Gold', 12, 8)
    capa(p, volta(10, 0.4), 5.66, 0.16, 7)
    for q in range(8):
        a = math.tau * q / 8
        r = 3.35 if q % 2 == 0 else 2.35
        y = 1.42 + 0.14 * math.sin(q * 2.2)
        x, z = math.cos(a) * r, math.sin(a) * r
        tubo(p, [(x, 0.36, z), (x, alto(r) - 0.03, z)], 0.028, 'Brass', 7)
        for h in range(5): aro(p, (x, 1.9 + h * 0.22, z), 0.031, 0.01, 'AgedGold', 'y', 8, 4, 'd')
        with p.frame(x, y, z, -math.degrees(a), 0, 0, 1.5): cavalo(p, *peles[q % 6], cheio=0, galope=0.02 * (q % 3))
        if q % 3 == 0: capaR(p, x - 0.16, z - 0.16, x + 0.16, z + 0.16, y + 0.2, 0.09, q, 0.07)


@fino('nic_cavalo_balanco', 0.62, 1.5, 1.2, 'cavalo de balanço grande', familia='cidade', variantes=3, frente=0.3)
def cavaloBalanco(p, rng, i):
    with p.frame(0, 0.72, 0.02, 0, 0, 0, 0.86): cavalo(p, *peles[(0, 1, 3)[i]], cheio=1)
    for l in (-1, 1):
        pts = [(l * 0.2, 0.045 + 0.2 * (t * t) ** 1.0 * 1.0, t * 0.72) for t in [q / 6 - 1 for q in range(13)]]
        varreFina(p, pts, 0.045, 0.07, 'HullRed')
        for z, y in ((0.42, 0.36), (-0.44, 0.24)): ripa(p, (l * 0.2, 0.1, z), (l * 0.09, y, z), 0.045, 0.045, 'WoodDark')
    for z in (-0.45, 0.45): ripa(p, (-0.2, 0.13, z), (0.2, 0.13, z), 0.06, 0.035, 'WoodLight')


@fino('nic_estante_bonecos', 1.7, 0.46, 2.14, 'prateleira cheia de bonecos, todos olhando para o mesmo lado', familia='cidade', variantes=3)
def estanteBonecos(p, rng, i):
    for x in (-0.82, 0.82): cx(p, x - 0.03, 0, -0.21, x + 0.03, 2.06, 0.2, 'WoodDark', 0.01)
    cx(p, -0.8, 0.02, -0.21, 0.8, 2.04, -0.185, 'PlankDark')
    macio(p, -0.85, 2.03, -0.22, 0.85, 2.09, 0.22, 'WoodDark', 0.02)
    tons = ('HullRed', 'BossReserved02', 'TrinitMid', 'ScorpionAmber', 'CastleBanner', 'BossReserved05', 'CharStrap')
    fios = ('BarkDark', 'BlossomYellow', 'CharStrap', 'WolfGray', 'JumpOrange')
    for k, y in enumerate((0.1, 0.6, 1.08, 1.56)):
        cx(p, -0.79, y - 0.035, -0.19, 0.79, y, 0.2, 'WoodLight', 0.008)
        if k == (i + 1) % 4:
            piao(p, -0.62, y, 0, 0.07)
            tambor(p, -0.36, y, 0, 0.1)
            trem(p, 0.62, y, 0.02, 0.85, 90)
            continue
        for q in range(5):
            senta = rng.random() < 0.4
            boneca(p, -0.62 + q * 0.31, y, 0.0, rng.uniform(0.3, 0.36), rng.choice(tons), rng.choice(fios), 14 - 22 * (-0.62 + q * 0.31), senta, chapeu='HullRed' if rng.random() < 0.25 else None, olha=1, mini=True)


@fino('nic_soldado', 0.72, 0.66, 1.98, 'soldado de madeira em tamanho de gente, com alavanca nas costas', familia='cidade', variantes=2)
def soldado(p, rng, i):
    casaco, calca = (('HullRed', 'EyeWhite'), ('BossReserved02', 'CharFur'))[i]
    macio(p, -0.32, 0, -0.26, 0.32, 0.1, 0.26, 'TrinitDark', 0.04)
    for l in (-1, 1):
        tor(p, [(0.09, 0.1), (0.095, 0.14), (0.085, 0.4), (0.1, 0.46)], 'CharStrap', 12, (l * 0.12, 0, 0))
        bolha(p, (l * 0.12, 0.14, 0.08), (0.075, 0.055, 0.12), 'CharStrap', 10, 5)
        tor(p, [(0.085, 0.45), (0.1, 0.6), (0.105, 0.82)], calca, 12, (l * 0.12, 0, 0))
        tor(p, [(0.02, -0.02), (0.11, 0.0), (0.12, 0.035), (0.02, 0.06)], 'AgedGold', 12, (l * 0.27, 1.32, 0))
        p.cano([(l * 0.27, 1.29, 0), (l * 0.31, 1.08, 0.0), (l * 0.29, 0.86, 0.03)], [0.075, 0.07, 0.055], casaco, 10)
        tor(p, [(0.062, 0), (0.066, 0.05)], 'AgedGold', 10, (l * 0.29, 0.86, 0.03))
        bolha(p, (l * 0.29, 0.81, 0.04), (0.05, 0.06, 0.055), 'Skin', 9, 6)
    tor(p, [(0.25, 0.78), (0.26, 0.82), (0.21, 1.0), (0.2, 1.04), (0.23, 1.2), (0.21, 1.33), (0.09, 1.38)], lambda a, q: 'CharStrap' if a == 2 else casaco, 18)
    macio(p, -0.045, 0.98, 0.19, 0.045, 1.07, 0.225, 'Gold', 0.012)
    for y in (1.12, 1.2, 1.28):
        for l in (-1, 1): bolha(p, (l * 0.07, y, 0.195 + 0.02 * (y < 1.25)), 0.016, 'Gold', 7, 4, 'd')
        ripa(p, (-0.07, y, 0.208 + 0.012 * (y < 1.25)), (0.07, y, 0.208 + 0.012 * (y < 1.25)), 0.012, 0.012, 'Gold', em='d')
    tor(p, [(0.1, 1.36), (0.135, 1.4), (0.145, 1.55), (0.14, 1.66), (0.12, 1.69)], 'Skin', 16)
    macio(p, -0.085, 1.38, 0.1, 0.085, 1.475, 0.165, 'EyeWhite', 0.02)
    for q in range(5): ripa(p, (-0.056 + q * 0.028, 1.435, 0.167), (-0.056 + q * 0.028, 1.47, 0.167), 0.02, 0.006, 'Paper', 0.002, 'd')
    for q in range(7): fm.mecha(p, [((q - 3) * 0.032, 1.4, 0.12 - 0.012 * abs(q - 3)), ((q - 3) * 0.034, 1.32, 0.17 - 0.012 * abs(q - 3)), ((q - 3) * 0.02, 1.22 + 0.02 * abs(q - 3), 0.2)], 0.03, 'EyeWhite', 5)
    for l in (-1, 1):
        fm.mecha(p, [(0, 1.5, 0.155), (l * 0.06, 1.485, 0.165), (l * 0.12, 1.52, 0.13)], 0.022, 'EyeWhite', 5)
        tor(p, [(0.034, 0), (0.03, 0.014)], 'EyeWhite', 10, (l * 0.055, 1.585, 0.133), 'z')
        tor(p, [(0.018, 0), (0.014, 0.01)], 'EyeBlack', 8, (l * 0.055, 1.585, 0.147), 'z')
        p.cano([(l * 0.025, 1.632, 0.143), (l * 0.06, 1.645, 0.139), (l * 0.095, 1.625, 0.118)], 0.01, 'EyeWhite', 5)
        tor(p, [(0.028, 0), (0.002, 0.012)], 'MushroomRed', 8, (l * 0.092, 1.525, 0.112), 'z')
        bolha(p, (l * 0.13, 1.56, -0.02), (0.04, 0.12, 0.1), 'EyeWhite', 8, 6)
    bolha(p, (0, 1.545, 0.15), (0.02, 0.028, 0.03), 'Skin', 8, 5)
    tor(p, [(0.15, 1.67), (0.155, 1.7), (0.14, 1.72), (0.15, 1.9), (0.165, 1.93), (0.12, 1.95)], lambda a, q: 'Gold' if a in (0, 1, 3) else 'CharStrap', 16)
    p.prisma([(0.13, 1.7), (0.23, 1.675), (0.13, 1.68)], 'x', -0.09, 0.09, 'CharStrap')
    tor(p, [(0.035, 0), (0.03, 0.012)], 'Gold', 10, (0, 1.8, 0.147), 'z')
    varreFina(p, [(0, 1.42, -0.13), (0, 1.3, -0.24), (0, 1.0, -0.29)], 0.05, 0.03, 'WoodDark')


@fino('nic_marionetes', 1.8, 0.6, 1.5, 'marionetes penduradas em uma vara; pendure do teto', onde='teto', solido=None, familia='cidade', variantes=2)
def marionetes(p, rng, i):
    ripa(p, (-0.88, -0.22, 0), (0.88, -0.22, 0), 0.05, 0.05, 'WoodDark')
    for x in (-0.7, 0.7):
        tubo(p, [(x, 0, 0), (x, -0.22, 0)], 0.01, 'CharStrap', 5)
        tor(p, [(0.04, -0.012), (0.04, 0)], 'CharStrap', 8, (x, 0, 0))
    for q in range(4):
        x, h, desce = -0.66 + q * 0.44, 0.52, -0.46 - 0.14 * ((q + i) % 2)
        ripa(p, (x - 0.12, desce + 0.02, 0), (x + 0.12, desce + 0.02, 0), 0.025, 0.02, 'WoodLight')
        ripa(p, (x, desce + 0.02, -0.09), (x, desce + 0.02, 0.09), 0.025, 0.02, 'WoodLight')
        tubo(p, [(x, desce + 0.02, 0), (x, -0.22, 0)], 0.006, 'Rope', 4)
        y = desce - 0.16 - h
        boneca(p, x, y, 0, h, ('HullRed', 'TrinitMid', 'BossReserved02', 'CastleBanner')[(q + i) % 4], ('BarkDark', 'BlossomYellow', 'WolfGray')[q % 3], 12, False, chapeu=(None, 'BossReserved02', None, 'HullRed')[(q + i) % 4], olha=1, fina=True)
        for l in (-1, 1): tubo(p, [(x + l * 0.11, desce + 0.02, 0), (x + l * 0.17 * h + l * 0.012, y + 0.43 * h, 0.1 * h)], 0.0035, 'EyeWhite', 4, em='d')
        tubo(p, [(x, desce + 0.02, 0.05), (x, y + 0.98 * h, 0.0)], 0.0035, 'EyeWhite', 4, em='d')


@fino('nic_bancada', 2.1, 0.86, 1.5, 'bancada do fazedor de brinquedos: cabeças por pintar, tintas, morsa e serrinha', familia='cidade', tampos=[(0.88, -0.3, 0.4, 0.05, 0.38)], frente=0.9)
def bancada(p, rng, i):
    macio(p, -1.02, 0.8, -0.4, 1.02, 0.88, 0.4, 'WoodLight', 0.02)
    for x in (-0.9, 0.9):
        for z in (-0.3, 0.3): cx(p, x - 0.05, 0, z - 0.05, x + 0.05, 0.8, z + 0.05, 'WoodDark', 0.01)
        ripa(p, (x, 0.2, -0.3), (x, 0.2, 0.3), 0.05, 0.07, 'WoodDark')
    macio(p, -0.92, 0.2, -0.32, 0.92, 0.24, 0.3, 'PlankDark', 0.02)
    for q in range(3): macio(p, -0.8 + q * 0.45, 0.24, -0.25, -0.42 + q * 0.45, 0.24 + 0.13 + 0.05 * q, 0.15, ('PlankLight', 'WoodLight', 'LogEnd')[q], 0.015)
    cx(p, -1.0, 0.88, -0.4, 1.0, 1.44, -0.37, 'WoodDark', 0.01)
    for q in range(6):
        x = -0.85 + q * 0.2
        p.cano([(x, 1.32, -0.36), (x, 1.12, -0.35)], [0.014, 0.017], 'HullRed' if q % 2 else 'WoodLight', 6)
        tor(p, [(0.012, 0), (0.008, -0.1 - 0.02 * (q % 3)), (0.002, -0.14)], 'SteelGrayLight', 6, (x, 1.12, -0.35))
    for q in range(5):
        x = -0.85 + q * 0.17
        tubo(p, [(x, 0.88, -0.16), (x, 0.98, -0.16)], 0.008, 'WoodDark', 5)
        bolha(p, (x, 1.035, -0.16), (0.055, 0.065, 0.055), 'Skin' if q < 3 else 'LogEnd', 10, 7)
        if q < 3:
            for l in (-1, 1): tor(p, [(0.012, 0), (0.008, 0.006)], 'EyeBlack', 7, (x + l * 0.021, 1.043, -0.11), 'z')
        if q < 2: bolha(p, (x, 1.045, -0.17), (0.061, 0.07, 0.057), ('BarkDark', 'BlossomYellow')[q], 10, 5, de=-10)
    for q in range(5):
        x, z = 0.5 + (q % 3) * 0.13, -0.2 + (q // 3) * 0.14
        tor(p, [(0.042, 0.88), (0.042, 0.95), (0.036, 0.95), (0.036, 0.935)], 'SteelGrayLight', 10, (x, 0, z), tampas=(True, False))
        p.disco_chao((x, 0.937, z), 0.037, ('HullRed', 'BossReserved02', 'BlossomYellow', 'TrinitMid', 'EyeWhite')[q], 10)
    macio(p, 0.72, 0.88, 0.14, 0.94, 0.96, 0.36, 'SteelGrayDark', 0.02)
    for z in (0.18, 0.32): macio(p, 0.74, 0.96, z - 0.03, 0.92, 1.05, z + 0.025, 'SteelGrayDark', 0.01)
    tubo(p, [(0.83, 1.0, 0.33), (0.83, 1.0, 0.42)], 0.012, 'SteelGrayLight', 6)
    tubo(p, [(0.77, 1.0, 0.415), (0.89, 1.0, 0.415)], 0.007, 'SteelGrayLight', 5)
    with p.frame(0.83, 1.09, 0.245, 90, 0, 0, 0.2): cavalo(p, 'LogEnd', 'LogEnd', 'LogEnd', 'LogEnd', 'LogEnd', cheio=0)
    for q in range(9): p.cano([(-0.5 + q * 0.09 + 0.02 * math.cos(t), 0.89 + 0.008 * t / 4, 0.28 + 0.02 * math.sin(t)) for t in (0, 1.5, 3, 4.5)], 0.006, 'PlankLight', 4, em='d')


@fino('nic_urso', 0.74, 0.62, 0.86, 'urso de pelúcia grande sentado', familia='cidade', variantes=2)
def urso(p, rng, i):
    cor, claro = (('Leather', 'ScorpionAmber'), ('CharFur', 'EyeWhite'))[i]
    bolha(p, (0, 0.27, -0.04), (0.22, 0.26, 0.19), cor, 14, 9)
    bolha(p, (0, 0.26, 0.06), (0.15, 0.18, 0.12), claro, 12, 8)
    bolha(p, (0, 0.62, 0), (0.18, 0.165, 0.165), cor, 14, 9)
    bolha(p, (0, 0.575, 0.13), (0.085, 0.07, 0.07), claro, 10, 7)
    bolha(p, (0, 0.61, 0.195), (0.03, 0.022, 0.02), 'EyeBlack', 8, 5)
    p.cano([(-0.035, 0.555, 0.19), (0, 0.57, 0.203), (0.035, 0.555, 0.19)], 0.006, 'EyeBlack', 4)
    for l in (-1, 1):
        bolha(p, (l * 0.075, 0.655, 0.145), 0.02, 'EyeBlack', 8, 5)
        bolha(p, (l * 0.135, 0.755, -0.01), (0.062, 0.06, 0.035), cor, 10, 6)
        bolha(p, (l * 0.135, 0.752, 0.015), (0.038, 0.036, 0.022), claro, 8, 5)
        fm.pele(p, fm.seccoes([((l * 0.17, 0.44, 0.0), 0.06, 0.06), ((l * 0.27, 0.34, 0.07), 0.066, 0.066), ((l * 0.28, 0.23, 0.15), 0.06, 0.06), ((l * 0.27, 0.18, 0.18), 0.03, 0.03)], 2), cor, 10)
        fm.pele(p, fm.seccoes([((l * 0.13, 0.12, 0.02), 0.09, 0.09), ((l * 0.18, 0.1, 0.16), 0.085, 0.085), ((l * 0.2, 0.1, 0.25), 0.08, 0.08), ((l * 0.2, 0.1, 0.28), 0.05, 0.05)], 2), cor, 10)
        bolha(p, (l * 0.2, 0.1, 0.275), (0.05, 0.05, 0.018), claro, 9, 5)
        fm.mecha(p, [(0, 0.46, 0.14), (l * 0.07, 0.5, 0.16), (l * 0.12, 0.45, 0.14)], 0.04, 'HullRed', 6)
    bolha(p, (0, 0.462, 0.155), 0.03, 'HullRed', 8, 5)


@fino('nic_trenzinho', 2.3, 2.3, 0.3, 'trenzinho de madeira em trilho redondo', familia='cidade', solido=None)
def trenzinho(p, rng, i):
    for r in (0.92, 1.03): aro(p, (0, 0.022, 0), r, 0.011, 'SteelGrayLight', 'y', 32, 4)
    for q in range(26):
        a = math.tau * q / 26
        ripa(p, (math.cos(a) * 0.86, 0.008, math.sin(a) * 0.86), (math.cos(a) * 1.09, 0.008, math.sin(a) * 1.09), 0.045, 0.014, 'WoodDark', 0.003)
    for k in range(4):
        a = 0.5 + k * 0.3
        with p.frame(math.cos(a) * 0.975, 0.03, math.sin(a) * 0.975, -math.degrees(a) + 180):
            if k == 3:
                with p.frame(0, 0, 0): trem_(p, 0)
            else: trem_(p, k + 1)
    for q, (x, z, h) in enumerate(((-0.2, 0.1, 0.24), (0.15, -0.25, 0.3), (0.3, 0.3, 0.2))):
        tor(p, [(0.016, 0), (0.016, 0.05)], 'WoodDark', 6, (x, 0, z))
        for e in range(3): tor(p, [(h * 0.36 * (1 - e * 0.25), 0.05 + h * 0.27 * e), (0.01, 0.05 + h * (0.27 * e + 0.42))], ('PineDark', 'PineMid', 'EyeWhite')[e], 9, (x, 0, z))


def trem_(p, k):
    cor = ('HullRed', 'TrinitMid', 'BossReserved02', 'ScorpionAmber')[k]
    macio(p, -0.06, 0.04, -0.12, 0.06, 0.07, 0.12, 'CharStrap', 0.02)
    for l in (-1, 1):
        for w in (-0.075, 0.075): tor(p, [(0.036, 0), (0.036, l * 0.018), (0.012, l * 0.026)], 'BlossomYellow', 9, (l * 0.045, 0.036, w), 'x')
    if k == 0:
        tor(p, [(0.045, -0.02), (0.05, 0.1), (0.03, 0.115)], cor, 12, (0, 0.115, 0), 'z')
        macio(p, -0.06, 0.07, -0.12, 0.06, 0.2, -0.02, cor, 0.015)
        macio(p, -0.07, 0.2, -0.13, 0.07, 0.215, -0.01, 'CharStrap', 0.015)
        tor(p, [(0.014, 0), (0.014, 0.05), (0.024, 0.07), (0.02, 0.08)], 'CharStrap', 8, (0, 0.155, 0.07))
        return
    macio(p, -0.06, 0.07, -0.115, 0.06, 0.13, 0.115, cor, 0.015)
    for q, w in enumerate((-0.06, 0.0, 0.06)): bolha(p, (0, 0.135, w), 0.034, ('MushroomRed', 'BlossomYellow', 'EyeWhite')[(q + k) % 3], 8, 5)


@fino('nic_estufa', 1.3, 1.0, 2.2, 'fogão de azulejo que aquece a casa, com banco quente; o cano sobe até o teto (alto=pé-direito)', familia='cidade', luz=(0, 0.55, 0.75), brilho=('TorchGlow', 7.0, 1.7), frente=0.7, centra='')
def estufa(p, rng, i, alto=3.2):
    azul, branco = 'BossReserved05', 'EyeWhite'
    macio(p, -0.64, 0, -0.48, 0.64, 0.16, 0.48, 'WolfDark', 0.03)
    macio(p, -0.6, 0.16, -0.46, 0.6, 0.95, 0.4, branco, 0.03)
    macio(p, -0.64, 0.95, -0.48, 0.64, 1.05, 0.45, azul, 0.04)
    macio(p, -0.48, 1.05, -0.46, 0.48, 1.95, 0.26, branco, 0.03)
    macio(p, -0.54, 1.95, -0.48, 0.54, 2.06, 0.32, azul, 0.04)
    macio(p, -0.4, 2.06, -0.42, 0.4, 2.2, 0.2, branco, 0.05)
    def azulejos(x0, x1, y0, y1, z, nx, ny):
        w, h, formas = (x1 - x0) / nx, (y1 - y0) / ny, []
        for a in range(nx):
            for b in range(ny):
                u, v = x0 + w * (a + 0.5), y0 + h * (b + 0.5)
                formas.append(([(u - w * 0.47, v - h * 0.47), (u + w * 0.47, v - h * 0.47), (u + w * 0.47, v + h * 0.47), (u - w * 0.47, v + h * 0.47)], 'WinterShade' if (a + b) % 2 else branco))
                formas.append(([(u, v - h * 0.3), (u + w * 0.1, v - h * 0.1), (u + w * 0.3, v), (u + w * 0.1, v + h * 0.1), (u, v + h * 0.3), (u - w * 0.1, v + h * 0.1), (u - w * 0.3, v), (u - w * 0.1, v - h * 0.1)], azul))
        arte(p, formas, z)
    azulejos(-0.42, 0.42, 1.12, 1.9, 0.266, 4, 4)
    for x0, x1 in ((-0.56, -0.26), (0.26, 0.56)): azulejos(x0, x1, 0.22, 0.9, 0.406, 1, 3)
    macio(p, -0.23, 0.26, 0.39, 0.23, 0.8, 0.43, 'CharStrap', 0.03)
    macio(p, -0.17, 0.4, 0.425, 0.17, 0.72, 0.436, 'TorchGlow', 0.05, em='g')
    for q in range(5): ripa(p, (-0.14 + q * 0.07, 0.39, 0.445), (-0.14 + q * 0.07, 0.73, 0.445), 0.016, 0.014, 'CharStrap', 0.003)
    bolha(p, (0.2, 0.33, 0.44), 0.018, 'Brass', 7, 5)
    tor(p, [(0.13, 2.18), (0.13, 2.26), (0.1, 2.28), (0.1, alto - 0.1), (0.15, alto - 0.06), (0.15, alto + 0.02)], lambda a, q: azul if a in (0, 1, 3, 4) else 'CharStrap', 14, (0, 0, -0.1))


@fino('nic_lampiao', 0.8, 0.8, 3.2, 'poste de lanterna de madeira com chapéu de neve', familia='cidade', fora=True, luz=(0, 2.45, 0.42), brilho=('TorchGlow', 12.0, 3.2), centra='', solido=[(-0.1, 0, -0.1, 0.1, 2.9, 0.1)])
def lampiao(p, rng, i):
    macio(p, -0.13, -0.3, -0.13, 0.13, 0.22, 0.13, 'BarkDark', 0.03)
    cx(p, -0.07, 0.2, -0.07, 0.07, 2.88, 0.07, 'WoodDark', 0.016)
    varreFina(p, suaveFina([(0, 2.6, 0.02), (0, 2.8, 0.18), (0, 2.84, 0.36), (0, 2.78, 0.5), (0, 2.7, 0.47)], 3), 0.05, 0.055, 'WoodDark')
    ripa(p, (0, 2.3, 0.05), (0, 2.76, 0.26), 0.045, 0.045, 'WoodDark')
    p.prisma([(-0.17, 2.86), (0.17, 2.86), (0.0, 3.02)], 'z', -0.17, 0.17, 'HullRed')
    capaR(p, -0.17, -0.18, 0.17, 0.18, 2.93, 0.18, 3, 0.08)
    tubo(p, [(0, 2.81, 0.42), (0, 2.66, 0.42)], 0.008, 'CharStrap', 5)
    tor(p, [(0.15, 2.6), (0.14, 2.62), (0.04, 2.7), (0.02, 2.72)], 'CharStrap', 6, (0, 0, 0.42), liso=False)
    tor(p, [(0.085, 2.3), (0.11, 2.6)], 'TorchGlow', 6, (0, 0, 0.42), em='g', liso=False)
    for q in range(6): tubo(p, [(math.cos(math.tau * (q + 0.5) / 6) * 0.09, 2.3, 0.42 + math.sin(math.tau * (q + 0.5) / 6) * 0.09), (math.cos(math.tau * (q + 0.5) / 6) * 0.117, 2.61, 0.42 + math.sin(math.tau * (q + 0.5) / 6) * 0.117)], 0.009, 'CharStrap', 4)
    tor(p, [(0.03, 2.2), (0.11, 2.26), (0.115, 2.3)], 'CharStrap', 6, (0, 0, 0.42), liso=False)
    capa(p, [(u, v + 0.42) for u, v in volta(6, 0.13)], 2.62, 0.09, 5)


def ramada(p, y, r, cai, n, cor, rng, cheia, alto):
    pontas = []
    for q in range(n * 2):
        a = math.tau * q / (n * 2)
        f = rng.uniform(0.92, 1.08) if q % 2 == 0 else 0.66
        pontas.append((math.cos(a), math.sin(a), f, (1.0 if q % 2 == 0 else 0.45)))
    anel = lambda k, dy, puxa=1.0: [(c * r * f * k, y + dy - cai * d * puxa, s * r * f * k) for c, s, f, d in pontas]
    p.aneis([[(c * r * 0.12, y + 0.02, s * r * 0.12) for c, s, *_ in pontas], anel(0.96, -0.07), anel(1.0, 0.0), anel(0.62, alto * 0.42, 0.5), [(c * r * 0.13, y + alto, s * r * 0.13) for c, s, *_ in pontas]], lambda i, q: 'PineDark' if i < 2 else cor, liso=True)
    if cheia: p.aneis([anel(0.86, 0.035, 0.96), anel(0.9, 0.11, 0.92), anel(0.6, alto * 0.42 + 0.1, 0.5), [(c * r * 0.17, y + alto + 0.03, s * r * 0.17) for c, s, *_ in pontas], [(c * r * 0.1, y + alto, s * r * 0.1) for c, s, *_ in pontas]], lambda i, q: sombra if i == 0 else neve, liso=True)


@fino('nic_pinheiro', 4.0, 4.0, 9.0, 'pinheiro alto carregado de neve', familia='cidade', variantes=3, fora=True, centra='', solido=[(-0.22, 0, -0.22, 0.22, 3.0, 0.22)], pegada=(-0.5, 0, -0.5, 0.5, 9, 0.5))
def pinheiro(p, rng, i):
    H, R = ((8.6, 1.9), (7.0, 1.7), (5.4, 1.45))[i]
    p.cano([(0, -0.3, 0), (0.0, H * 0.3, 0), (0, H * 0.97, 0)], [0.21, 0.15, 0.03], 'BarkDark', 8)
    for q in range(5):
        a = math.tau * q / 5 + 0.3
        p.cano([(math.cos(a) * 0.12, 0.2, math.sin(a) * 0.12), (math.cos(a) * 0.36, -0.16, math.sin(a) * 0.36)], [0.1, 0.05], 'BarkDark', 5)
    m = 7 if i < 2 else 6
    for q in range(m):
        t = q / (m - 1)
        y = H * (0.2 + 0.7 * t)
        ramada(p, y, R * (1 - t) ** 0.85 + 0.24, 0.42 * (1 - t * 0.6), 8 if t < 0.5 else 6, ('PineDark', 'PineMid', 'PineDark')[q % 3], rng, True, H * 0.17 * (1 - 0.5 * t))


@fino('nic_arvore_feira', 5.0, 5.0, 9.2, 'pinheiro da praça com enfeites, velas e estrela', familia='cidade', fora=True, centra='', luz=(0, 4.2, 2.6), brilho=('TorchGlow', 18.0, 4.0), solido=[(-1.0, 0, -1.0, 1.0, 1.0, 1.0), (-0.3, 0, -0.3, 0.3, 5, 0.3)], pegada=(-1.1, 0, -1.1, 1.1, 9, 1.1))
def arvoreFeira(p, rng, i):
    tor(p, [(0.95, -0.2), (1.02, 0.0), (1.02, 0.7), (0.92, 0.72), (0.92, 0.62), (0.2, 0.7)], lambda a, q: ('WoodDark', 'PlankDark')[q % 2] if a < 3 else neve, 16, tampas=(False, True), liso=False)
    for y in (0.15, 0.56): aro(p, (0, y, 0), 1.025, 0.025, 'CharStrap', 'y', 16, 5)
    H, R, m = 8.4, 2.25, 8
    p.cano([(0, 0.5, 0), (0, H * 0.5, 0), (0, H * 0.94, 0)], [0.2, 0.14, 0.04], 'BarkDark', 8)
    for q in range(m):
        t = q / (m - 1)
        y, r, n = 1.6 + (H - 2.2) * t, R * (1 - t) ** 0.85 + 0.25, 10 if t < 0.4 else 8 if t < 0.75 else 6
        cai = 0.42 * (1 - t * 0.6)
        ramada(p, y, r, cai, n, ('PineDark', 'PineMid')[q % 2], rng, q % 2 == 0, 1.35 * (1 - 0.45 * t))
        for k in range(n):
            a = math.tau * k / n
            x, z = math.cos(a) * r * 0.93, math.sin(a) * r * 0.93
            if k % 2: bolha(p, (x, y - cai - 0.13, z), 0.1, ('HullRed', 'Gold', 'BossReserved05', 'EyeWhite')[(k // 2 + q) % 4], 9, 6)
            else:
                tor(p, [(0.045, 0), (0.05, 0.03)], 'AgedGold', 7, (x, y - cai + 0.05, z))
                tor(p, [(0.02, 0.03), (0.02, 0.15)], 'EyeWhite', 6, (x, y - cai + 0.05, z))
                chama(p, x, y - cai + 0.2, z, 0.14)
        if q < m - 1: p.cano([(math.cos(math.tau * k / 16 + q) * (r * 0.83), y + 0.16 - cai * 0.6 + 0.1 * math.cos(k * math.pi / 2), math.sin(math.tau * k / 16 + q) * (r * 0.83)) for k in range(16)], 0.028, 'HullRed' if q % 2 else 'Gold', 5, fechado=True)
    laminaFina(p, [(math.sin(math.tau * k / 10) * (0.42 if k % 2 == 0 else 0.18), math.cos(math.tau * k / 10) * (0.42 if k % 2 == 0 else 0.18)) for k in range(10)], 0.09, 'TorchGlow', lambda u, v, t: (u, 8.72 + v, t - 0.045), 0.03, em='g')
    p.cano([(0, H * 0.9, 0), (0, 8.55, 0)], 0.045, 'AgedGold', 6)


@fino('nic_treno', 1.0, 2.3, 1.15, 'trenó de passeio com manta', familia='cidade', fora=True, variantes=2)
def treno(p, rng, i):
    cor = ('HullRed', 'TrinitMid')[i]
    for l in (-1, 1):
        varreFina(p, suaveFina([(l * 0.4, 0.03, -1.0), (l * 0.4, 0.03, 0.4), (l * 0.4, 0.09, 0.8), (l * 0.4, 0.32, 1.06), (l * 0.4, 0.55, 1.0), (l * 0.4, 0.55, 0.84)], 3), 0.05, 0.05, 'WoodDark')
        for z in (-0.75, -0.1, 0.5): ripa(p, (l * 0.4, 0.05, z), (l * 0.33, 0.36, z), 0.05, 0.05, 'WoodDark')
        laminaFina(p, [(-0.85, 0.36), (0.62, 0.36), (0.86, 0.56), (0.9, 0.78), (0.72, 0.7), (0.42, 0.6), (0.0, 0.62), (-0.5, 0.86), (-0.82, 1.12), (-0.96, 1.08)], 0.035, cor, lambda u, v, t, l=l: (l * (0.42 - t), v, u), 0.008)
        p.cano([(l * 0.425, v + 0.012, u) for u, v in ((0.9, 0.78), (0.72, 0.71), (0.42, 0.61), (0.0, 0.63), (-0.5, 0.87), (-0.82, 1.13))], 0.018, 'AgedGold', 6)
    macio(p, -0.4, 0.33, -0.86, 0.4, 0.38, 0.62, 'WoodLight', 0.02)
    macio(p, -0.385, 0.38, 0.6, 0.385, 0.68, 0.64, cor, 0.02)
    macio(p, -0.385, 0.38, -0.9, 0.385, 1.08, -0.86, cor, 0.02)
    macio(p, -0.38, 0.38, -0.82, 0.38, 0.62, -0.28, 'CastleBanner', 0.06)
    macio(p, -0.36, 0.6, -0.66, 0.36, 0.66, -0.24, 'CharFur', 0.05)
    capaR(p, -0.36, 0.0, 0.3, 0.58, 0.37, 0.12, 4, 0.14)


@fino('nic_lenha', 2.2, 0.72, 1.5, 'lenha empilhada com telhadinho e neve', familia='cidade', fora=True, variantes=2)
def lenha(p, rng, i):
    for x in (-1.02, 1.02):
        cx(p, x - 0.045, 0, -0.28, x + 0.045, 1.3, -0.19, 'WoodDark', 0.01)
        cx(p, x - 0.045, 0, 0.19, x + 0.045, 1.18, 0.28, 'WoodDark', 0.01)
    for z in (-0.2, 0.2): ripa(p, (-1.05, 0.06, z), (1.05, 0.06, z), 0.07, 0.07, 'WoodDark')
    y = 0.19
    for f in range(6):
        for q in range(11 - f % 2):
            x, r = -0.9 + q * 0.18 + (f % 2) * 0.09, rng.uniform(0.078, 0.096)
            z0, z1 = -0.27 + rng.uniform(-0.03, 0.03), 0.27 + rng.uniform(-0.03, 0.03)
            casca_ = ('BarkDark', 'BarkLight', 'RootDark')[(q + f) % 3]
            miolo = ('LogEnd', 'PlankLight')[(q * 3 + f) % 2]
            p.aneis([[(x + math.cos(math.tau * k / 7 + q) * r * e, y + math.sin(math.tau * k / 7 + q) * r * e, z) for k in range(7)] for z, e in ((z0, 0.9), (z0 + 0.014, 1.0), (z1 - 0.014, 1.0), (z1, 0.9))], lambda i, k, a=casca_, c=miolo: a if i == 1 else c)
        y += 0.162
    p.aneis([[(x, 1.3 + e, -0.36), (x, 1.16 + e, 0.36), (x, 1.2 + e, 0.36), (x, 1.34 + e, -0.36)] for x, e in ((-1.1, 0), (1.1, 0))], 'PlankDark')
    capaR(p, -1.09, -0.33, 1.09, 0.34, 1.24, 0.24, 5 + i, 0.12)


@fino('nic_boneco_neve', 1.1, 0.95, 1.75, 'boneco de neve com cachecol, cartola e cara de poucos amigos', familia='cidade', fora=True, variantes=2)
def bonecoNeve(p, rng, i):
    bolha(p, (0, 0.38, 0), (0.45, 0.42, 0.44), neve, 14, 9)
    bolha(p, (0, 0.93, 0), (0.32, 0.3, 0.31), neve, 14, 8)
    bolha(p, (0, 1.34, 0), (0.22, 0.21, 0.215), neve, 14, 8)
    p.cano([(0, 1.33, 0.19), (0.01, 1.32, 0.3), (0.0, 1.29, 0.42)], [0.035, 0.024, 0.004], 'JumpOrange', 8)
    for l in (-1, 1):
        bolha(p, (l * 0.075, 1.39, 0.185), 0.024, 'EyeBlack', 8, 5)
        ripa(p, (l * 0.035, 1.425, 0.198), (l * 0.115, 1.455 if i else 1.45, 0.175), 0.014, 0.014, 'BarkDark')
        p.cano([(l * 0.26, 1.0, 0), (l * 0.42, 1.12, 0.03), (l * 0.53, 1.3, 0.04)], [0.02, 0.016, 0.008], 'BarkDark', 6)
        p.cano([(l * 0.43, 1.14, 0.03), (l * 0.53, 1.14, 0.08)], [0.012, 0.005], 'BarkDark', 5)
    for q in range(5): bolha(p, (-0.07 + q * 0.035, 1.26 + 0.012 * abs(q - 2) * (-1 if i else 1), 0.2), 0.012, 'EyeBlack', 6, 4)
    for y in (0.82, 0.95, 1.07): bolha(p, (0, y, 0.3 - abs(y - 0.93) * 0.25), 0.024, 'EyeBlack', 7, 5)
    p.cano([(math.cos(math.tau * k / 12) * 0.19, 1.17, math.sin(math.tau * k / 12) * 0.185) for k in range(12)], 0.045, ('HullRed', 'TrinitMid')[i], 7, fechado=True)
    varreFina(p, [(0.1, 1.17, 0.19), (0.13, 1.02, 0.27), (0.12, 0.8, 0.34)], 0.1, 0.03, ('HullRed', 'TrinitMid')[i])
    tor(p, [(0.24, 1.5), (0.24, 1.525), (0.15, 1.53), (0.16, 1.72), (0.14, 1.74)], lambda a, q: 'CharStrap', 16)
    aro(p, (0, 1.56, 0), 0.155, 0.018, ('HullRed', 'AgedGold')[i], 'y', 16, 5)


@fino('nic_sino', 1.7, 1.3, 1.9, 'sino da igreja no jugo de madeira; pendure do teto', onde='teto', familia='cidade', solido=[(-0.6, -1.75, -0.6, 0.6, -0.4, 0.6)], centra='')
def sino(p, rng, i):
    ripa(p, (-0.84, -0.18, 0), (0.84, -0.18, 0), 0.2, 0.24, 'WoodDark', 0.02)
    for x in (-0.66, 0.66):
        cx(p, x - 0.07, -0.1, -0.1, x + 0.07, 0.0, 0.1, 'CharStrap', 0.01)
        aro(p, (x, -0.18, 0), 0.15, 0.022, 'CharStrap', 'x', 14, 5)
    for l in (-1, 1): p.cano([(l * 0.05, -0.62, 0), (l * 0.16, -0.5, 0), (l * 0.12, -0.3, 0)], 0.035, 'AgedGoldDark', 7)
    tor(p, [(0.1, -0.6), (0.27, -0.64), (0.32, -0.74), (0.34, -1.05), (0.4, -1.3), (0.55, -1.52), (0.58, -1.58), (0.53, -1.58), (0.46, -1.48), (0.3, -1.2), (0.26, -0.8), (0.08, -0.72)], lambda a, q: 'AgedGoldDark' if a in (4, 6) else 'AgedGold' if a < 7 else 'BrassDark', 24)
    for y, r in ((-0.86, 0.332), (-1.16, 0.362)): aro(p, (0, y, 0), r, 0.014, 'AgedGoldDark', 'y', 24, 5)
    p.cano([(0, -0.72, 0), (0.02, -1.3, 0), (0.025, -1.5, 0)], [0.02, 0.024, 0.03], 'CharStrap', 7)
    bolha(p, (0.025, -1.58, 0), 0.075, 'CharStrap', 10, 6)
    tubo(p, [(0.025, -1.64, 0), (0.025, -1.88, 0)], 0.014, 'Rope', 6)


@fino('nic_retabulo', 3.2, 0.9, 3.7, 'altar de madeira entalhada com o velho Nicolau, o saco e a lanterna; costas em -z', familia='cidade', luz=(0, 2.3, 0.9), brilho=('TorchGlow', 8.0, 2.0), frente=1.1, centra='')
def retabulo(p, rng, i):
    macio(p, -1.5, 0, -0.42, 1.5, 0.12, 0.44, 'WoodDark', 0.03)
    macio(p, -1.3, 0.12, -0.42, 1.3, 0.96, 0.34, 'BarkDark', 0.02)
    macio(p, -1.42, 0.96, -0.44, 1.42, 1.06, 0.42, 'WoodLight', 0.03)
    for q in range(4):
        x = -0.96 + q * 0.64
        macio(p, x - 0.25, 0.24, 0.33, x + 0.25, 0.84, 0.365, 'CastleBanner', 0.03)
        for a in range(8): p.cano([(x + math.cos(a * math.pi / 4) * 0.05, 0.54 + math.sin(a * math.pi / 4) * 0.05, 0.37), (x + math.cos(a * math.pi / 4) * 0.17, 0.54 + math.sin(a * math.pi / 4) * 0.2, 0.37)], [0.022, 0.006], 'AgedGold', 5)
        bolha(p, (x, 0.54, 0.37), (0.045, 0.045, 0.02), 'Gold', 8, 5)
    for l in (-1, 1):
        laminaFina(p, [(l * u, v) for u, v in ((0.62, 1.06), (1.34, 1.06), (1.34, 2.3), (1.2, 2.62), (0.98, 2.78), (0.76, 2.62), (0.62, 2.3))], 0.07, 'BossReserved02', lambda u, v, t: (u, v, -0.42 + t), 0.012)
        p.cano([(l * u, v, -0.33) for u, v in ((0.62, 1.1), (0.62, 2.3), (0.76, 2.62), (0.98, 2.78), (1.2, 2.62), (1.34, 2.3), (1.34, 1.1))], 0.035, 'AgedGold', 6)
        for y, s in ((1.5, 0.9), (2.1, 0.75)):
            for a in range(3): fm.mecha(p, [(l * 0.98, y - 0.2 * s, -0.33), (l * (0.98 + (a - 1) * 0.12 * s), y + 0.05, -0.31), (l * (0.98 + (a - 1) * 0.2 * s), y + 0.26 * s, -0.33)], 0.05 * s, ('AgedGold', 'TrinitMid', 'AgedGold')[a], 6)
        tor(p, [(0.09, 1.06), (0.1, 1.1), (0.06, 1.16), (0.055, 2.5), (0.09, 2.56), (0.1, 2.62)], 'AgedGold', 12, (l * 0.56, 0, -0.22))
        for q in range(6): aro(p, (l * 0.56, 1.3 + q * 0.21, -0.22), 0.058, 0.014, 'HullRed', 'y', 12, 5)
        for q in range(2): velinha(p, l * (0.85 + q * 0.3), 1.06, 0.1, 0.26 - 0.08 * q, 0.035)
    laminaFina(p, [(-0.5, 1.06), (0.5, 1.06), (0.5, 2.62), (0.36, 2.92), (0, 3.08), (-0.36, 2.92), (-0.5, 2.62)], 0.05, 'BossReserved05', lambda u, v, t: (u, v, -0.42 + t), 0.01)
    for q in range(9): p.cano([(math.cos(math.radians(20 + q * 17.5)) * 0.3, 2.42 + math.sin(math.radians(20 + q * 17.5)) * 0.3, -0.36), (math.cos(math.radians(20 + q * 17.5)) * 0.46, 2.42 + math.sin(math.radians(20 + q * 17.5)) * 0.5, -0.36)], [0.022, 0.006], 'Gold', 5)
    p.cano([(-0.72, 2.64, -0.24), (-0.5, 2.96, -0.24), (-0.2, 3.18, -0.24), (0, 3.4, -0.24), (0.2, 3.18, -0.24), (0.5, 2.96, -0.24), (0.72, 2.64, -0.24)], 0.075, 'AgedGold', 8)
    bolha(p, (0, 3.52, -0.24), 0.13, 'Gold', 12, 8)
    macio(p, -0.34, 1.06, -0.3, 0.34, 1.2, 0.2, 'WoodDark', 0.03)
    with p.frame(0, 1.2, -0.06, 0, 0, 0, 1.45): fm.figura(p, 'HullRed', 'TrinitDark', forro='AgedGold', cabelo='EyeWhite', barra='Gold', cinto='Gold', veu=False, pose='abertos', barba=True, n=22)
    tor(p, [(0.075, 0), (0.08, 0.04), (0.06, 0.15), (0.002, 0.24)], lambda a, q: 'EyeWhite' if a == 0 else 'HullRed', 12, (0, 2.54, -0.05))
    fm.pele(p, fm.seccoes([((-0.36, 1.22, 0.06), 0.1, 0.1), ((-0.36, 1.34, 0.06), 0.15, 0.13), ((-0.35, 1.5, 0.06), 0.11, 0.1), ((-0.34, 1.58, 0.06), 0.04, 0.04), ((-0.34, 1.66, 0.06), 0.09, 0.08)], 2), 'Leather', 12)
    tor(p, [(0.06, 1.62), (0.065, 1.78)], 'TorchGlow', 8, (0.29, 0, 0.16), em='g')
    for y in (1.6, 1.78): tor(p, [(0.085, y), (0.08, y + 0.025)], 'AgedGold', 8, (0.29, 0, 0.16))
    p.cano([(0.22, 1.8, 0.16), (0.25, 1.93, 0.16), (0.33, 1.93, 0.16), (0.36, 1.8, 0.16)], 0.008, 'AgedGold', 5)


@fino('nic_igrejinha', 0.54, 0.78, 0.86, 'casa de boneca igual à igreja da vila, com luz dentro', onde='tampo', solido=None, familia='cidade', luz=(0, 0.3, 0.5), brilho=('TorchGlow', 3.0, 0.7))
def igrejinha(p, rng, i):
    with p.frame(0, 0, 0, 0, 0, 0, 0.86): maquete(p)


def maquete(p):
    macio(p, -0.3, 0, -0.44, 0.3, 0.03, 0.44, 'EyeWhite', 0.03)
    for x0, z0, x1, z1, h in ((-0.22, -0.34, 0.22, 0.3, 0.16), (-0.13, -0.3, 0.13, 0.12, 0.4), (-0.13, 0.12, 0.13, 0.34, 0.5)): cx(p, x0, 0.02, z0, x1, h, z1, 'BarkDark', 0.006)
    def aba(x0, x1, z0, z1, y0, y1, cor='WoodDark'): p.aneis([[(x0, y0, z), (x1, y0, z), ((x0 + x1) / 2, y1, z)] for z in (z0, z1)], cor)
    aba(-0.27, 0.27, -0.38, 0.33, 0.15, 0.34)
    aba(-0.17, 0.17, -0.34, 0.14, 0.39, 0.62)
    p.aneis([[(x * s, y, 0.23 + z * s) for x, z in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, s in ((0.48, 0.17), (0.62, 0.07), (0.62, 0.075), (0.72, 0.075), (0.71, 0.11), (0.94, 0.006))], 'WoodDark')
    bolha(p, (0, 0.95, 0.23), 0.018, 'Gold', 7, 5)
    for x in (-0.06, 0.06): macio(p, x - 0.03, 0.3, 0.335, x + 0.03, 0.42, 0.345, 'TorchGlow', 0.02, em='g')
    macio(p, -0.05, 0.03, 0.335, 0.05, 0.17, 0.347, 'HullRed', 0.02)
    for s in (-1, 1):
        for z in (-0.2, -0.06): cx(p, s * 0.128, 0.27, z - 0.025, s * 0.136, 0.36, z + 0.025, 'TorchGlow', 0, 'g')


@fino('nic_mural', 1.3, 0.12, 0.95, 'cartaz da feira de inverno', onde='parede', solido=None, familia='cidade', variantes=3)
def mural(p, rng, i):
    macio(p, -0.62, 0, 0, 0.62, 0.92, 0.035, 'WoodDark', 0.02, eixo='z')
    t = Pintura(p, -0.56, 0.06, 0.56, 0.86, 0.042)
    t.ret(0, 0, 1, 1, ('BossReserved02', 'CastleBanner', 'TrinitDark')[i])
    t.pol([(0, 0), (1, 0), (1, 0.26), (0.7, 0.34), (0.35, 0.24), (0, 0.33)], 'EyeWhite')
    for u, v in ((0.12, 0.8), (0.3, 0.9), (0.86, 0.72), (0.66, 0.88), (0.08, 0.55), (0.92, 0.5)): t.bola(u, v, 0.012, 'EyeWhite', 8)
    if i == 0:
        for e in range(3): t.pol([(0.36 + 0.05 * e, 0.3 + 0.17 * e), (0.64 - 0.05 * e, 0.3 + 0.17 * e), (0.5, 0.56 + 0.15 * e)], ('PineDark', 'PineMid', 'PineDark')[e])
        t.bola(0.5, 0.88, 0.03, 'Gold', 10)
    if i == 1:
        t.pol([(0.25, 0.62), (0.75, 0.62), (0.5, 0.86)], 'CharFur')
        for q in range(4): t.ret(0.29 + q * 0.13, 0.3, 0.305 + q * 0.13, 0.62, 'Gold')
        t.pol([(0.22, 0.24), (0.78, 0.24), (0.76, 0.32), (0.24, 0.32)], 'HullRed')
    if i == 2:
        t.bola(0.5, 0.42, 0.13, 'EyeWhite', 16)
        t.bola(0.5, 0.68, 0.085, 'EyeWhite', 16)
        t.pol([(0.42, 0.78), (0.58, 0.78), (0.56, 0.93), (0.44, 0.93)], 'CharStrap')
        t.pol([(0.5, 0.68), (0.6, 0.66), (0.5, 0.65)], 'JumpOrange')
    p.texto(('FEIRA DE INVERNO', 'CARROSSEL: 1 MOEDA', 'NAO ALIMENTE O FRIO')[i], (0, 0.145, 0.046), 0.085, 'CharStrap', largura=1.0)


@fino('nic_escada_mao', 0.6, 0.5, 2.4, 'escada de mão encostada na parede; costas em -z', familia='cidade')
def escadaMao(p, rng, i):
    for l in (-1, 1): ripa(p, (l * 0.24, 0, 0.2), (l * 0.2, 2.38, -0.2), 0.05, 0.06, 'WoodLight')
    for q in range(7):
        t = (q + 0.7) / 7.4
        ripa(p, (-0.24 + 0.04 * t, 2.38 * t, 0.2 - 0.4 * t), (0.24 - 0.04 * t, 2.38 * t, 0.2 - 0.4 * t), 0.04, 0.03, 'WoodDark')


def cabecaEntalhada(p, s=1.0, i=0, cor='BarkDark', risco='AgedGold'):
    with p.frame(0, 0, 0, 0, 0, 0, s):
        fm.pele(p, fm.seccoes([((0, -0.2, -0.35), 0.09, 0.13), ((0, 0.05, 0.0), 0.085, 0.13), ((0, 0.42, 0.25), 0.075, 0.12), ((0, 0.8, 0.3), 0.07, 0.11), ((0, 1.08, 0.42), 0.09, 0.12), ((0, 1.12, 0.62), 0.08, 0.1, 0.09), ((0, 1.02, 0.84), 0.055, 0.06, 0.05), ((0, 0.98, 1.0), 0.05, 0.075, 0.035), ((0, 1.02, 1.08), 0.02, 0.03, 0.02)], 3), cor, 10)
        fm.pele(p, fm.seccoes([((0, 1.0, 0.5), 0.05, 0.03), ((0, 0.86, 0.72), 0.042, 0.026), ((0, 0.82, 0.92), 0.03, 0.022), ((0, 0.86, 1.0), 0.012, 0.012)], 2), cor, 8)
        fm.mecha(p, [(0, 0.93, 0.6), (0, 0.9, 0.86), (0, 0.8, 1.05), (0, 0.9, 1.16), (0, 0.98, 1.1)], 0.04, 'HullRed', 6)
        for l in (-1, 1):
            tor(p, [(0.036, -0.01), (0.034, l * 0.022), (0.012, l * 0.03)], risco, 8, (l * 0.075, 1.13, 0.58), 'x')
            fm.mecha(p, [(l * 0.06, 1.16, 0.42), (l * 0.14, 1.36, 0.3), (l * 0.12, 1.56, 0.36), (l * 0.05, 1.6, 0.48)] if i == 0 else [(l * 0.06, 1.16, 0.42), (l * 0.26, 1.3, 0.34), (l * 0.32, 1.52, 0.4), (l * 0.22, 1.66, 0.44)], 0.055, cor, 6)
            if i: fm.mecha(p, [(l * 0.25, 1.3, 0.34), (l * 0.4, 1.34, 0.42), (l * 0.46, 1.5, 0.46)], 0.04, cor, 5)
        for q in range(6): fm.mecha(p, [(0, 0.12 + q * 0.17, 0.0 + 0.055 * q - 0.02), (0, 0.24 + q * 0.17, -0.1 + 0.055 * q), (0, 0.36 + q * 0.17, -0.14 + 0.06 * q)], 0.045, risco if q % 2 else cor, 5)


@fino('nic_cabeca', 0.8, 1.6, 2.0, 'cabeça entalhada de cumeeira; o pescoço nasce em y 0 e olha para +z', familia='cidade', fora=True, solido=None, variantes=2, centra='')
def cabecaPeca(p, rng, i): cabecaEntalhada(p, 1.0, i)


def ver(nomes):
    from OFICINA_acervo_forma_casa import confereFina
    confereFina(nomes)
