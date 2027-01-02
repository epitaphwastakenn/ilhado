from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_carro import cabine, carroDeLinha, formasCarro, choque, farolRedondo, placaCarro
import OFICINA_acervo_forma as fm
import OFICINA_acervo_mecanica as mec

neveCor = 'Snow'


def ondula(*q): return ruidoTe.noise(Vector(q))


from mathutils import noise as ruidoTe


def neveEm(p, x0, z0, x1, z1, y, esp=0.12, seed=1, n=5, m=5, em='k', curva=None):
    curva = curva or (lambda x, z: 0.0)
    cx_, cz_, w, d = (x0 + x1) / 2, (z0 + z1) / 2, (x1 - x0) / 2, (z1 - z0) / 2
    linhas = []
    for f, h in ((0.97, -0.03), (1.0, 0.18), (0.98, 0.5), (0.9, 0.82), (0.7, 1.0), (0.36, 1.06)):
        anel = []
        for u, v in quinas(2, 2, 0.45, 3):
            q = 1 + 0.05 * ondula(u * 1.7 + seed, v * 1.7, seed * 3.1)
            x, z = cx_ + u * w * f * q, cz_ + v * d * f * q
            anel.append((x, y + curva(x, z) + (h * esp * (1 + 0.35 * ondula(x * 1.3, z * 1.3, seed)) if h > 0 else h), z))
        linhas.append(anel)
    p.aneis(linhas, neveCor, liso=True, em=em)


def tufos(p, secoes, t0, t1, filas, n, a0, a1, comp, larg, cores, levanta=0.3, em='k'): fm.plumagem(p, secoes, t0, t1, filas, n, a0, a1, comp, larg, cores, levanta, False, False, None, em)


@fino('te_urso', 1.32, 1.3, 2.86, 'urso empalhado em pé no pedestal, de cachecol, com a placa HÁ VAGAS no pescoço', fora=True, solido=[(-0.5, 0, -0.5, 0.5, 2.6, 0.55)], familia='tundra')
def urso(p, rng, i):
    pelo, luzPelo, escuro, focinho = 'CharLeatherDark', 'Leather', 'TreantBark', 'KhakiDark'
    macio(p, -0.62, 0, -0.56, 0.62, 0.16, 0.6, 'WoodDark', 0.06, 0.02, 3), macio(p, -0.56, 0.155, -0.5, 0.56, 0.24, 0.54, 'WoodLight', 0.05, 0.02, 3)
    macio(p, -0.24, 0.04, 0.595, 0.24, 0.13, 0.612, 'Brass', 0.02, 0.005, 2, 1, eixo='z'), p.texto('SEU ANÍSIO', (0, 0.085, 0.614), 0.055, 'WoodDark', em='d', largura=0.42)
    corpo = fm.seccoes([((0, 0.78, -0.02), 0.3, 0.27, 0.26), ((0, 0.98, -0.02), 0.41, 0.35, 0.34), ((0, 1.22, 0.0), 0.44, 0.35, 0.42), ((0, 1.5, 0.0), 0.42, 0.33, 0.38), ((0, 1.78, -0.02), 0.42, 0.33, 0.31), ((0, 1.98, 0.0), 0.33, 0.29, 0.25), ((0, 2.14, 0.04), 0.23, 0.23, 0.2), ((0, 2.26, 0.07), 0.16, 0.16, 0.14)], 3)
    fm.pele(p, corpo, lambda a, q: escuro if a < 3 else pelo, 20)
    tufos(p, corpo, 0.86, 0.2, 7, 17, 0, 360, (0.2, 0.27), (0.085, 0.11), lambda f, q: escuro if (f * 5 + q * 3) % 11 == 0 else pelo, 0.2)
    cabeca = fm.seccoes([((0, 2.28, -0.17), 0.1, 0.1, 0.1), ((0, 2.32, -0.09), 0.2, 0.19, 0.2), ((0, 2.34, 0.04), 0.225, 0.21, 0.21), ((0, 2.32, 0.16), 0.185, 0.17, 0.17), ((0, 2.28, 0.27), 0.115, 0.095, 0.11), ((0, 2.27, 0.39), 0.092, 0.075, 0.075), ((0, 2.265, 0.47), 0.07, 0.055, 0.05)], 3)
    fm.pele(p, cabeca, lambda a, q: focinho if a > 11 else pelo, 18)
    tufos(p, cabeca, 0.5, 0.06, 4, 12, 0, 360, 0.13, 0.08, (pelo, pelo), 0.24)
    fm.pele(p, [((0, 2.215, 0.2), 0.08, 0.02, 0.045), ((0, 2.17, 0.3), 0.075, 0.02, 0.04), ((0, 2.15, 0.4), 0.055, 0.018, 0.03), ((0, 2.15, 0.44), 0.03, 0.012, 0.018)], focinho, 12)
    fm.pele(p, [((0, 2.2, 0.24), 0.06, 0.012, 0.02), ((0, 2.185, 0.34), 0.05, 0.012, 0.02), ((0, 2.18, 0.415), 0.03, 0.01, 0.012)], 'CharTongue', 10)
    bolha(p, (0, 2.292, 0.478), (0.046, 0.034, 0.03), 'EyeBlack', 12, 6)
    for s in (-1, 1):
        for z, h in ((0.43, 0.045), (0.39, 0.022), (0.35, 0.02)): p.cano([(s * 0.042, 2.225, z), (s * 0.043, 2.225 - h, z + 0.004)], [0.0095, 0.002], 'Bone', 6)
        p.cano([(s * 0.032, 2.17, 0.42), (s * 0.033, 2.21, 0.424)], [0.009, 0.002], 'Bone', 6)
        bolha(p, (s * 0.098, 2.375, 0.232), 0.026, 'EyeBlack', 12, 6), bolha(p, (s * 0.1, 2.384, 0.252), 0.007, 'White', 6, 4)
        fm.escama(p, (s * 0.1, 2.405, 0.2), (s * 0.4, 0.5, 0.7), (s * 0.3, -0.05, 0.6), 0.085, 0.09, escuro, 0.1)
        with p.frame(s * 0.165, 2.49, -0.02, s * 28, 0, -s * 24):
            fm.pele(p, [((0, 0.0, -0.035), 0.05, 0.05, 0.05), ((0, 0.01, -0.02), 0.085, 0.08, 0.07), ((0, 0.01, 0.01), 0.09, 0.085, 0.075), ((0, 0.01, 0.03), 0.075, 0.07, 0.06)], pelo, 14)
            bolha(p, (0, 0.012, 0.028), (0.055, 0.05, 0.012), luzPelo, 12, 4)
        perna = fm.seccoes([((s * 0.21, 1.06, 0.0), 0.2, 0.24, 0.24), ((s * 0.25, 0.8, 0.04), 0.2, 0.22, 0.22), ((s * 0.26, 0.55, 0.02), 0.155, 0.17, 0.16), ((s * 0.265, 0.36, -0.02), 0.13, 0.15, 0.14), ((s * 0.27, 0.27, 0.0), 0.15, 0.16, 0.18)], 3)
        fm.pele(p, perna, pelo, 16)
        tufos(p, perna, 0.72, 0.12, 4, 10, 0, 360, 0.18, 0.09, (pelo, pelo, escuro), 0.2)
        fm.pele(p, [((s * 0.27, 0.32, -0.13), 0.08, 0.05, 0.075), ((s * 0.27, 0.33, -0.02), 0.145, 0.09, 0.09), ((s * 0.275, 0.32, 0.14), 0.155, 0.08, 0.08), ((s * 0.28, 0.3, 0.27), 0.13, 0.05, 0.06), ((s * 0.28, 0.29, 0.32), 0.07, 0.025, 0.03)], escuro, 14)
        for k in range(5):
            x = s * 0.28 + (k - 2) * 0.052
            p.cano([(x, 0.3, 0.29 - 0.012 * abs(k - 2)), (x * 1.01, 0.315, 0.35 - 0.012 * abs(k - 2)), (x * 1.02, 0.262, 0.41 - 0.012 * abs(k - 2))], [0.017, 0.014, 0.003], 'EyeBlack', 7)
    bracos = {1: [((0.3, 1.86, 0.0), 0.15, 0.16, 0.16), ((0.46, 1.84, 0.07), 0.15, 0.16, 0.16), ((0.56, 1.92, 0.2), 0.125, 0.13, 0.13), ((0.58, 2.12, 0.3), 0.105, 0.11, 0.11), ((0.56, 2.32, 0.34), 0.095, 0.1, 0.1)], -1: [((-0.3, 1.86, 0.0), 0.15, 0.16, 0.16), ((-0.45, 1.74, 0.06), 0.145, 0.16, 0.16), ((-0.5, 1.56, 0.16), 0.125, 0.13, 0.13), ((-0.46, 1.44, 0.34), 0.105, 0.105, 0.105), ((-0.42, 1.44, 0.48), 0.095, 0.095, 0.095)]}
    for s, lista in bracos.items():
        braco = fm.seccoes(lista, 3)
        fm.pele(p, braco, pelo, 14)
        tufos(p, braco, 0.8, 0.12, 4, 9, 0, 360, 0.17, 0.085, (pelo, pelo, escuro), 0.22)
        c = Vector(lista[-1][0])
        d = (c - Vector(lista[-2][0])).normalized()
        frente = Vector((0, 0, 1)) if s > 0 else Vector((0, -1, 0.1)).normalized()
        lado = d.cross(frente).normalized()
        fm.pele(p, [(c - d * 0.03, 0.09, 0.08, 0.08), (c + d * 0.05, 0.125, 0.075, 0.075), (c + d * 0.14, 0.12, 0.06, 0.06), (c + d * 0.19, 0.07, 0.03, 0.03)], escuro, 14)
        bolha(p, tuple(c + d * 0.07 + frente * 0.068), (0.055, 0.05, 0.03) if s > 0 else (0.055, 0.025, 0.05), 'Rubber', 10, 5)
        for k in range(5):
            b = c + d * 0.16 + lado * (k - 2) * 0.042
            p.cano([b, b + d * 0.06 + frente * 0.012, b + d * 0.1 + frente * 0.06], [0.017, 0.014, 0.003], 'EyeBlack', 7)
    volta_ = [(math.cos(a) * 0.285, 2.05 + 0.03 * math.sin(a * 2) - 0.045 * math.sin(a), math.sin(a) * 0.27 + 0.035) for a in (math.tau * k / 18 for k in range(18))]
    p.cano(volta_, 0.062, 'HullRed', 9, fechado=True), p.cano([(x * 1.01, y - 0.075, z * 1.03) for x, y, z in volta_], 0.05, 'CharFur', 8, fechado=True)
    varreFina(p, suaveFina([(-0.2, 2.0, 0.25), (-0.28, 1.86, 0.33), (-0.31, 1.68, 0.39), (-0.32, 1.54, 0.4)], 4), 0.15, 0.03, 'HullRed'), varreFina(p, [(-0.32, 1.54, 0.4), (-0.322, 1.47, 0.4)], 0.152, 0.032, 'CharFur')
    for q in range(6): p.cano([(-0.385 + q * 0.026, 1.475, 0.4), (-0.387 + q * 0.027, 1.41, 0.402)], 0.007, 'HullRed', 4, em='d')
    for s in (-1, 1): fm.corda(p, (s * 0.2, 2.0, 0.24), (0.12 + s * 0.24, 1.36, 0.485), 0.01, 'Rope')
    with p.frame(0.12, 1.24, 0.485, 0, -4):
        laminaFina(p, [(-0.29, -0.13), (0.29, -0.125), (0.3, 0.125), (-0.285, 0.135)], 0.03, 'LogLight', lambda u, v, t: (u, v, t), 0.006)
        p.texto('HÁ VAGAS', (0, 0, 0.032), 0.14, 'HullRed', em='d', largura=0.5)


@fino('te_coruja', 0.7, 0.62, 1.92, 'coruja branca no poleiro', solido=[(-0.24, 0, -0.24, 0.24, 1.8, 0.24)], familia='tundra', fora=True)
def coruja(p, rng, i):
    tor(p, [(0.24, 0), (0.25, 0.02), (0.24, 0.05), (0.1, 0.07), (0.05, 0.1)], 'WoodDark', 16)
    mec.lenho(p, (0, 0.06, 0), (0, 1.2, 0), 0.042, 'BarkGray', 0.036, 10, 3)
    mec.lenho(p, (-0.33, 1.22, 0), (0.33, 1.22, 0), 0.034, 'BarkGray', 0.03, 10, 5)
    for s in (-1, 1): mec.lenho(p, (0, 0.98, 0), (s * 0.2, 1.2, 0), 0.02, 'BarkGray', 0.018, 8, 7)
    for x in (-0.2, 0.22): p.torno([(0.04, x - 0.03), (0.045, x), (0.04, x + 0.03)], 'Leather', 10, (0, 1.22, 0), 'x')
    corpo = fm.seccoes([((0, 1.24, -0.03), 0.07, 0.06, 0.07), ((0, 1.32, -0.02), 0.135, 0.12, 0.13), ((0, 1.44, 0.0), 0.16, 0.135, 0.15), ((0, 1.56, 0.0), 0.145, 0.125, 0.125), ((0, 1.64, 0.01), 0.125, 0.11, 0.11), ((0, 1.72, 0.01), 0.14, 0.125, 0.12), ((0, 1.8, 0.0), 0.115, 0.11, 0.1), ((0, 1.86, -0.01), 0.05, 0.05, 0.05)], 3)
    fm.pele(p, corpo, 'EyeWhite', 18)
    pinta = lambda f, q: ('EyeWhite', 'CharFur', 'EyeWhite', 'WinterShade')[(f * 3 + q * 2) % 4]
    fm.plumagem(p, corpo, 0.62, 0.1, 7, 14, 0, 360, (0.085, 0.1), (0.055, 0.065), pinta, 0.12, True)
    fm.plumagem(p, corpo, 0.94, 0.7, 4, 11, 20, 160, 0.06, 0.045, pinta, 0.1, True)
    for s in (-1, 1):
        for f, (y, comp, cores_) in enumerate(((1.6, 0.17, 'EyeWhite'), (1.54, 0.24, 'WinterShade'), (1.48, 0.29, 'WolfGray'))):
            for k in range(4):
                z = 0.075 - 0.045 * k - 0.012 * f
                fm.pena(p, (s * (0.14 + 0.008 * (2 - f)), y - 0.012 * k, z), (s * (0.125 + 0.01 * (2 - f)), y - comp - 0.02 * k, z - 0.09), 0.06, 'EyeWhite' if (k + f) % 3 else cores_, lado=(0, 0.2, 1), cor2='WinterShade')
        with p.frame(s * 0.056, 1.745, 0.112, s * 16, -4):
            tor(p, [(0.066, -0.02), (0.07, 0.004), (0.055, 0.012), (0.03, 0.004)], 'CharFur', 18, eixo='z')
            tor(p, [(0.031, 0.0), (0.031, 0.014), (0.022, 0.024)], 'Gold', 16, eixo='z'), tor(p, [(0.018, 0.015), (0.016, 0.029), (0.004, 0.033)], 'EyeBlack', 12, eixo='z'), bolha(p, (0.008, 0.009, 0.031), 0.005, 'White', 6, 4)
            fm.escama(p, (0, 0.05, 0.004), (0, 0.4, 1), (s * 0.8, -0.1, 0.1), 0.05, 0.04, 'WolfGray', 0.05)
        for k in (-1, 0, 1): p.cano([(s * 0.06 + k * 0.022, 1.262, 0.02), (s * 0.06 + k * 0.026, 1.262, 0.048), (s * 0.06 + k * 0.027, 1.222, 0.055)], [0.012, 0.011, 0.003], 'EyeBlack', 6)
        fm.pele(p, [((s * 0.06, 1.33, 0.02), 0.045, 0.05, 0.05), ((s * 0.06, 1.265, 0.015), 0.03, 0.035, 0.035)], 'EyeWhite', 10)
    p.cano([(0, 1.735, 0.125), (0, 1.728, 0.158), (0, 1.695, 0.165)], [0.017, 0.013, 0.002], 'EyeBlack', 8, achata=0.8)
    for k in range(5): fm.pena(p, ((k - 2) * 0.022, 1.36, -0.12), ((k - 2) * 0.034, 1.1 + 0.012 * abs(k - 2), -0.2), 0.05, 'EyeWhite', lado=(1, 0, 0), cor2='WinterShade')


@fino('te_moto_neve', 1.16, 3.0, 1.34, 'moto de neve; frente em +z', variantes=2, fora=True, solido=[(-0.42, 0, -1.45, 0.42, 0.85, 1.0)], familia='tundra')
def motoNeve(p, rng, i):
    cor, faixa = (('HullRed', 'CharFur'), ('BossReserved02', 'MechaYellow'))[i]
    contorno = [(math.cos(a), math.sin(a)) for a in (math.radians(-90 + 180 * k / 6) for k in range(7))]
    lagarta = [(-0.02 + 0.17 * u, 0.2 + 0.18 * v) for u, v in contorno] + [(-1.2 - 0.17 * u, 0.2 + 0.18 * v) for u, v in reversed(contorno)][::1]
    fora = [(z, y) for z, y in lagarta]
    p.prisma(fora[::-1], 'x', -0.24, 0.24, 'Rubber')
    for k in range(9):
        z = -1.18 + k * 0.145
        for y in (0.012, 0.388): cx(p, -0.25, y - 0.02, z - 0.02, 0.25, y + 0.02, z + 0.02, 'EyeBlack', 0)
    for s in (-1, 1):
        for z in (-0.05, -0.42, -0.8, -1.17): tor(p, [(0.1, 0), (0.1, s * 0.03), (0.04, s * 0.04)], 'SteelGrayLight', 14, (s * 0.24, 0.2, z), 'x')
        cx(p, s * 0.245, 0.14, -1.2, s * 0.285, 0.2, 0.0, 'SteelGrayDark', 0.008)
    tunel = lambda z, y1, w: [(-w, 0.42, z), (w, 0.42, z), (w, y1 - 0.06, z), (w - 0.07, y1, z), (-w + 0.07, y1, z), (-w, y1 - 0.06, z)]
    p.aneis([tunel(-1.42, 0.52, 0.27), tunel(-1.36, 0.56, 0.29), tunel(0.2, 0.62, 0.3)], 'SteelGrayDark')
    capo = fm.seccoes([((0, 0.6, -0.02), 0.3, 0.2, 0.22), ((0, 0.62, 0.22), 0.4, 0.25, 0.28), ((0, 0.58, 0.52), 0.43, 0.26, 0.28), ((0, 0.52, 0.82), 0.37, 0.2, 0.24), ((0, 0.46, 1.04), 0.24, 0.12, 0.17), ((0, 0.44, 1.13), 0.1, 0.05, 0.08)], 3)
    fm.pele(p, capo, lambda a, q: faixa if q in (3, 4, 13, 12) and a > 1 else 'SteelGrayDark' if 8 < q < 0 else cor, 18, quina=2.5)
    for s in (-1, 1):
        for k in range(4): cx(p, s * 0.1, 0.8 - k * 0.012 - 0.005, 0.44 + k * 0.07, s * 0.24, 0.81 - k * 0.012, 0.47 + k * 0.07, 'EyeBlack', 0, em='d')
        farolRedondo(p, s * 0.15, 0.56, 0.985, 0.06, 1, 'Flash')
        esqui = suaveFina([(s * 0.46, 0.03, -0.02), (s * 0.46, 0.022, 0.4), (s * 0.46, 0.022, 0.95), (s * 0.46, 0.07, 1.22), (s * 0.46, 0.2, 1.4)], 4)
        varreFina(p, esqui, 0.15, 0.03, 'SteelGrayDark'), tubo(p, [(s * 0.46, 0.18, 1.38), (s * 0.46, 0.26, 1.2), (s * 0.46, 0.1, 0.98), (s * 0.46, 0.05, 0.95)], 0.012, 'SteelGrayLight', 6, 0.06)
        for z in (0.45, 0.66): tubo(p, [(s * 0.2, 0.46, z + 0.04), (s * 0.44, 0.2, z)], 0.018, 'SteelGrayLight', 7)
        tubo(p, [(s * 0.3, 0.6, 0.56), (s * 0.45, 0.1, 0.56)], 0.036, 'SteelGrayDark', 10), tubo(p, [(s * 0.46, 0.04, 0.56), (s * 0.45, 0.22, 0.56)], 0.03, 'SteelGrayLight', 8)
        for k in range(5): p.torno([(0.05, 0.0), (0.05, 0.018)], 'MechaYellow', 10, (s * (0.35 + k * 0.02), 0.44 - k * 0.062, 0.56), 'y')
        cx(p, s * 0.28, 0.3, -0.55, s * 0.46, 0.33, 0.2, 'SteelGrayDark', 0.01), [cx(p, s * 0.3, 0.33, -0.5 + k * 0.12, s * 0.45, 0.342, -0.46 + k * 0.12, 'EyeBlack', 0, em='d') for k in range(6)]
        tubo(p, [(s * 0.28, 0.68, 0.2), (s * 0.3, 0.86, 0.14)], 0.012, 'EyeBlack', 6), tubo(p, [(0, 0.86, 0.1), (s * 0.2, 0.94, 0.08), (s * 0.4, 0.92, -0.04)], 0.016, 'SteelGrayLight', 8, 0.06), tubo(p, [(s * 0.28, 0.935, 0.03), (s * 0.41, 0.92, -0.047)], 0.026, 'EyeBlack', 9)
    tubo(p, [(0, 0.7, 0.2), (0, 0.88, 0.1)], 0.03, 'EyeBlack', 9)
    vidro = [[(0.36 * (u / 3) * (1 - 0.22 * v / 4), 0.8 + 0.34 * v / 4 - 0.05 * abs(u / 3) ** 2, 0.46 - 0.16 * v / 4 - 0.12 * (u / 3) ** 2) for u in range(-3, 4)] for v in range(5)]
    p.folha(vidro, 'VisorGlass', 0.012), tubo(p, vidro[-1], 0.01, 'EyeBlack', 5)
    banco = fm.seccoes([((0, 0.68, 0.12), 0.13, 0.1, 0.1), ((0, 0.7, -0.05), 0.17, 0.13, 0.12), ((0, 0.68, -0.5), 0.185, 0.12, 0.12), ((0, 0.7, -0.82), 0.185, 0.14, 0.12), ((0, 0.74, -1.0), 0.17, 0.15, 0.14), ((0, 0.74, -1.08), 0.1, 0.09, 0.1)], 3)
    fm.pele(p, banco, lambda a, q: 'Leather' if a < 9 else 'EyeBlack', 14, quina=3)
    for s in (-1, 1): tubo(p, [(s * 0.2, 0.57, -1.1), (s * 0.2, 0.68, -1.14), (s * 0.2, 0.68, -1.44), (s * 0.2, 0.52, -1.44)], 0.014, 'SteelGrayLight', 7, 0.03)
    for z in (-1.2, -1.32, -1.44): tubo(p, [(-0.2, 0.68, z), (0.2, 0.68, z)], 0.012, 'SteelGrayLight', 6)
    macio(p, -0.17, 0.69, -1.42, 0.17, 0.92, -1.16, 'WoodLight', 0.02, 0.012, 2), [cx(p, -0.175, y, -1.425, 0.175, y + 0.025, -1.155, 'Leather', 0) for y in (0.74, 0.85)]
    macio(p, -0.08, 0.5, -1.45, 0.08, 0.56, -1.41, 'MushroomRed', 0.02, 0.01, 2, eixo='z')
    with p.frame(0, 0.61, 1.0, 0, -22): p.texto('A NINA' if not i else 'POLAR', (0, 0.05, 0.03), 0.06, 'EyeWhite', em='d', largura=0.2)


@fino('te_treno', 0.86, 2.7, 1.2, 'trenó de madeira carregado, puxa em +z', variantes=2, fora=True, solido=[(-0.4, 0, -1.2, 0.4, 0.8, 1.0)], familia='tundra')
def treno(p, rng, i):
    for s in (-1, 1):
        varreFina(p, suaveFina([(s * 0.34, 0.03, -1.3), (s * 0.34, 0.025, 0.0), (s * 0.34, 0.03, 0.85), (s * 0.33, 0.16, 1.2), (s * 0.3, 0.4, 1.32), (s * 0.27, 0.52, 1.2)], 5), 0.045, 0.05, 'LogLight')
        varreFina(p, suaveFina([(s * 0.34, 0.0, -1.3), (s * 0.34, -0.003, 0.0), (s * 0.34, 0.0, 0.85), (s * 0.33, 0.13, 1.215)], 4), 0.05, 0.012, 'SteelGrayDark')
        for z in (-0.95, -0.3, 0.35, 0.85): torneadaFina(p, s * 0.34, z, 0.04, 0.34, 0.024, 'WoodLight', (0, 0), 8)
        ripa(p, (s * 0.34, 0.36, -1.12), (s * 0.29, 0.44, 1.2), 0.045, 0.045, 'LogLight', 0.008)
        varreFina(p, suaveFina([(s * 0.34, 0.05, -1.0), (s * 0.34, 0.5, -1.08), (s * 0.33, 0.95, -1.18), (s * 0.26, 1.14, -1.24), (0, 1.18, -1.26)], 5), 0.035, 0.035, 'LogLight')
        ripa(p, (s * 0.335, 0.72, -1.12), (s * 0.31, 0.44, 0.4), 0.03, 0.03, 'LogLight', 0.006)
        for z in (-0.95, 0.35): p.torno([(0.032, 0.3), (0.036, 0.33), (0.032, 0.37)], 'Rope', 9, (s * 0.34, 0, z))
    for z in (-0.95, -0.3, 0.35, 0.85): ripa(p, (-0.36, 0.33, z), (0.36, 0.33, z), 0.04, 0.035, 'WoodDark', 0.006)
    for q in range(6): laminaFina(p, [(-0.045, -1.15), (0.045, -1.15), (0.045, 1.06), (-0.045, 1.06)], 0.02, ('PlankLight', 'WoodLight', 'LogLight')[q % 3], lambda u, v, t, q=q: (-0.26 + q * 0.104 + u * (1 - 0.08 * (v > 0)), 0.375 + t, v), 0.004)
    ripa(p, (-0.34, 0.66, -1.1), (0.34, 0.66, -1.1), 0.03, 0.03, 'LogLight', 0.006)
    if i == 0:
        mec.saca(p, (-0.02, 0.4, -0.7), 0.56, 0.3, 0.42, 'Canvas', 4, seed=3)
        macio(p, -0.26, 0.4, -0.38, 0.26, 0.76, 0.08, 'WoodLight', 0.02, 0.01, 2), [cx(p, -0.266, y, -0.386, 0.266, y + 0.04, 0.086, 'WoodDark', 0) for y in (0.42, 0.68)]
        for k, (x, y) in enumerate(((-0.13, 0.5), (0.13, 0.5), (0, 0.69))):
            tor(p, [(0.09, 0.16), (0.115, 0.19), (0.115, 0.82), (0.09, 0.85)], ('BorealFur', 'Leather', 'CharFur')[k], 12, (x, y, 0), 'z')
            for z in (0.3, 0.7): tor(p, [(0.119, z), (0.122, z + 0.015), (0.119, z + 0.03)], 'Rope', 12, (x, y, 0), 'z')
        for z in (-0.68, -0.16, 0.5): p.cano([(-0.34, 0.42, z), (-0.28, 0.72, z), (-0.12, 0.83, z), (0.12, 0.83, z), (0.28, 0.72, z), (0.34, 0.42, z)], 0.011, 'Rope', 6, 0.06)
    else:
        for y, xs in ((0.47, (-0.22, -0.07, 0.08, 0.23)), (0.6, (-0.15, 0.0, 0.15)), (0.72, (-0.07, 0.08))):
            for k, x in enumerate(xs): mec.lenho(p, (x, y, -0.86 + 0.03 * k), (x, y, 0.72 - 0.05 * k), 0.07, ('BarkDark', 'BarkGray', 'BarkLight')[k % 3], 0.064, 9, 5 + k)
        for z in (-0.55, 0.4): p.cano([(-0.34, 0.42, z), (-0.3, 0.56, z), (-0.13, 0.8, z), (0.14, 0.8, z), (0.31, 0.56, z), (0.34, 0.42, z)], 0.012, 'Rope', 6, 0.06)
    fm.corda(p, (-0.27, 0.52, 1.2), (0.27, 0.52, 1.2), 0.012, 'Rope', 0.12)


def cabineAlta(p, z, cor, faixa, nome):
    macio(p, -1.12, 0.78, z - 0.95, 1.12, 1.78, z + 0.95, cor, 0.2, 0.05, 4, 2)
    macio(p, -1.128, 1.42, z - 0.958, 1.128, 1.54, z + 0.958, faixa, 0.205, 0.008, 4, 1)
    cabine(p, (z + 0.86, z - 0.9, 1.03, 1.76, 1.76), (z + 0.62, z - 0.86, 0.95, 2.52), cor, cor, (0.4,), 'Glass', True, 0.08, 0.1)
    fr = z + 0.95
    macio(p, -0.62, 0.98, fr - 0.02, 0.62, 1.34, fr + 0.03, 'EyeBlack', 0.1, 0.015, 4, 1, eixo='z')
    for k in range(5): macio(p, -0.6, 1.02 + k * 0.065, fr + 0.02, 0.6, 1.045 + k * 0.065, fr + 0.055, 'SteelGrayLight', 0.01, 0.006, 2, 1, eixo='z')
    letreiro(p, nome, (0, 1.65, fr + 0.004), 0.11, faixa, em='k', largura=1.3, gordo=0.02)
    for s in (-1, 1):
        farolRedondo(p, s * 0.82, 1.14, fr + 0.01, 0.13, 1, 'Flash'), tor(p, [(0.055, 0), (0.055, 0.04), (0.02, 0.055)], 'JumpOrange', 12, (s * 0.94, 1.5, fr - 0.02), 'z')
        cx(p, s * 0.86, 0.5, z - 0.3, s * 1.14, 0.56, z + 0.3, 'SteelGrayDark', 0.012), cx(p, s * 0.9, 0.56, z - 0.26, s * 1.12, 0.572, z + 0.26, 'SteelGrayLight', 0), cx(p, s * 0.9, 0.54, z - 0.2, s * 0.96, 0.84, z - 0.14, 'SteelGrayDark', 0)
        for a in (-0.62, 0.36): tubo(p, [(s * 1.122, y, z + a) for y in (0.84, 1.3, 1.74)], 0.008, 'EyeBlack', 4)
        tubo(p, [(s * 1.12, 1.62, z - 0.52), (s * 1.16, 1.62, z - 0.5), (s * 1.16, 1.62, z - 0.34), (s * 1.12, 1.62, z - 0.32)], 0.015, 'SteelGrayLight', 6)
        tubo(p, [(s * 1.05, 1.76, z + 0.8), (s * 1.3, 1.82, z + 0.96), (s * 1.3, 2.3, z + 0.96), (s * 1.02, 2.4, z + 0.66)], 0.017, 'SteelGrayDark', 7, 0.05), macio(p, s * 1.3 - 0.1, 1.88, z + 0.96, s * 1.3 + 0.1, 2.26, z + 1.0, 'EyeBlack', 0.04, 0.012, 3, eixo='z'), cx(p, s * 1.3 - 0.08, 1.91, z + 0.953, s * 1.3 + 0.08, 2.23, z + 0.961, 'GlacierBlue', 0)
        fm.pele(p, [((s * 0.3, 1.74, z + 0.875), 0.006, 0.006, 0.006), ((s * 0.16, 2.1, z + 0.775), 0.012, 0.008, 0.008)], 'EyeBlack', 6)
    macio(p, -0.85, 1.77, z - 0.6, 0.85, 1.92, z - 0.05, 'Leather', 0.06, 0.04, 3), macio(p, -0.85, 1.85, z - 0.74, 0.85, 2.34, z - 0.58, 'Leather', 0.05, 0.04, 3)
    aro(p, (0.45, 2.0, z + 0.36), 0.23, 0.017, 'EyeBlack', 'z', 20, 7), tubo(p, [(0.45, 2.0, z + 0.36), (0.45, 1.78, z + 0.6)], 0.025, 'EyeBlack', 7), [tubo(p, [(0.45, 2.0, z + 0.36), (0.45 + math.cos(a) * 0.23, 2.0 + math.sin(a) * 0.23, z + 0.36)], 0.011, 'SteelGrayLight', 5) for a in (1.57, 3.66, 5.76)]
    choque(p, fr + 0.14, 1.16, 0.64, 1, 'SteelGrayLight', 0.12, True, 0.3, 8, 0.38, 0.5), placaCarro(p, fr + 0.24, 0.48, 1, 'TB 1964')
    neveEm(p, -0.9, z - 0.84, 0.9, z + 0.6, 2.58, 0.17, 3, curva=lambda x, w: 0.06 * (1 - (x / 0.95) ** 2))


def chassi(p, z0, z1, rodasZ, dupla=()):
    for s in (-1, 1): cx(p, s * 0.36, 0.62, z0, s * 0.5, 0.84, z1, 'EyeBlack', 0.014)
    k = 0
    while z0 + 0.3 + k * 1.2 < z1: cx(p, -0.4, 0.66, z0 + 0.3 + k * 1.2 - 0.06, 0.4, 0.8, z0 + 0.3 + k * 1.2 + 0.06, 'EyeBlack', 0); k += 1
    for z in rodasZ:
        tubo(p, [(-0.9, 0.52, z), (0.9, 0.52, z)], 0.06, 'SteelGrayDark', 9), macio(p, -0.15, 0.36, z - 0.15, 0.15, 0.68, z + 0.15, 'SteelGrayDark', 0.06, 0.05, 3)
        for s in (-1, 1):
            cx(p, s * 0.4, 0.5, z - 0.05, s * 0.48, 0.66, z + 0.05, 'SteelGrayDark', 0)
            for e in ((0.78, 1.06) if z in dupla else (0.98,)): pneuBom(p, s * e, 0.52, z, 0.52, 0.26, s, 'SteelGrayLight', None, 14, 'aro' if e > 0.9 else None)
            if z in dupla: p.aneis([[(x, 0.52 + math.sin(math.radians(a)) * rr, z + math.cos(math.radians(a)) * rr) for x, rr in ((s * 0.62, 0.62), (s * 1.22, 0.62), (s * 1.22, 0.595), (s * 0.62, 0.595))] for a in range(15, 166, 25)], 'EyeBlack'), tubo(p, [(s * 0.55, 0.78, z), (s * 0.7, 1.13, z)], 0.03, 'SteelGrayDark', 6)
            else: p.aneis([[(x, 0.52 + math.sin(math.radians(a)) * rr, z + math.cos(math.radians(a)) * rr) for x, rr in ((s * 0.82, 0.63), (s * 1.16, 0.63), (s * 1.16, 0.59), (s * 0.82, 0.59))] for a in range(5, 176, 17)], 'EyeBlack')


@fino('te_tanqueiro', 2.96, 8.72, 2.92, 'caminhão-tanque de combustível, cabine em +z, neve no teto', fora=True, solido=[(-1.12, 0.3, 1.9, 1.12, 2.6, 4.2), (-1.12, 0.3, -4.3, 1.12, 2.6, 1.7)], familia='tundra')
def tanqueiro(p, rng, i):
    chassi(p, -4.25, 4.0, (3.0, -2.0, -3.2), (-2.0, -3.2))
    cabineAlta(p, 3.0, 'JumpOrange', 'EyeWhite', 'BOREAL')
    elipse = lambda f, z, n=20: [(math.cos(math.tau * q / n) * 1.12 * f, 1.72 + math.sin(math.tau * q / n) * 0.8 * f, z) for q in range(n)]
    p.aneis([elipse(0.55, -4.34), elipse(0.86, -4.28), elipse(0.985, -4.16), elipse(1.0, -4.05), elipse(1.0, 1.4), elipse(0.985, 1.51), elipse(0.86, 1.63), elipse(0.55, 1.69)], lambda a, q: 'EyeWhite' if a in (0, 1, 2, 4, 5, 6) or not 0 else 'EyeWhite', liso=True)
    for z in (-4.0, -2.2, -0.4, 1.3): p.aneis([elipse(1.0, z - 0.05), elipse(1.016, z - 0.045), elipse(1.016, z + 0.045), elipse(1.0, z + 0.05)], 'JumpOrange', (False, False), liso=True)
    for z in (-3.6, -1.6, 0.4): p.prisma([(-0.72, 0.84), (0.72, 0.84), (0.82, 1.3), (0.62, 1.12), (0.3, 0.98), (-0.3, 0.98), (-0.62, 1.12), (-0.82, 1.3)], 'z', z - 0.09, z + 0.09, 'SteelGrayDark')
    for s in (-1, 1):
        with p.frame(s * 1.126, 1.7, -1.3, s * 90):
            macio(p, -0.8, -0.3, -0.03, 0.8, 0.3, 0.02, 'JumpOrange', 0.06, 0.01, 3, 1, eixo='z')
            p.texto('BOREAL', (0, 0.07, 0.024), 0.26, 'EyeWhite', em='d', largura=1.35), p.texto('NÃO FUME PERTO, NEM LONGE', (0, -0.19, 0.024), 0.09, 'EyeWhite', em='d', largura=1.4)
        tubo(p, [(s * 0.52, 2.44, -4.0), (s * 0.52, 2.62, -4.0), (s * 0.52, 2.62, 1.3), (s * 0.52, 2.44, 1.3)], 0.018, 'SteelGrayLight', 6, 0.05)
        for z in (-2.2, -0.4): tubo(p, [(s * 0.52, 2.4, z), (s * 0.52, 2.62, z)], 0.014, 'SteelGrayLight', 5)
        macio(p, s * 0.62, 0.62, -1.2, s * 1.1, 0.92, 0.9, 'SteelGrayDark', 0.04, 0.02, 2), macio(p, s * 1.095, 0.66, -1.1, s * 1.115, 0.88, -0.2, 'JumpOrange', 0.02, 0.005, 2, 1, eixo='x'), macio(p, s * 1.095, 0.66, -0.1, s * 1.115, 0.88, 0.8, 'JumpOrange', 0.02, 0.005, 2, 1, eixo='x')
        cx(p, s * 0.82, 0.26, -3.95, s * 1.2, 0.94, -3.92, 'Rubber', 0), tubo(p, [(s * 0.42, 0.74, -3.93), (s * 1.2, 0.74, -3.93)], 0.025, 'EyeBlack', 6), macio(p, s * 0.95 - 0.12, 0.72, -4.36, s * 0.95 + 0.12, 0.88, -4.28, 'MushroomRed', 0.03, 0.012, 3, eixo='z')
        tubo(p, [(s * 0.17, 0.72, -4.4), (s * 0.17, 2.3, -4.4), (s * 0.17, 2.6, -4.2), (s * 0.17, 2.6, -3.95)], 0.02, 'SteelGrayLight', 7, 0.1)
    for k in range(6): tubo(p, [(-0.17, 0.82 + k * 0.29, -4.4), (0.17, 0.82 + k * 0.29, -4.4)], 0.014, 'SteelGrayLight', 6)
    cx(p, -1.12, 0.6, -4.36, 1.12, 0.78, -4.26, 'EyeWhite', 0.012), placaCarro(p, -4.375, 0.69, -1, 'TB 0070')
    for z in (-3.1, -1.3, 0.5): tor(p, [(0.27, 2.48), (0.27, 2.56), (0.23, 2.58), (0.23, 2.63), (0.1, 2.66)], 'SteelGrayDark', 16, (0, 0, z)), tubo(p, [(-0.14, 2.63, z), (-0.1, 2.71, z), (0.1, 2.71, z), (0.14, 2.63, z)], 0.014, 'JumpOrange', 6, 0.03)
    for z0, z1 in ((-2.75, -1.65), (-0.95, 0.15)): neveEm(p, -0.47, z0, 0.47, z1, 2.5, 0.13, z0, curva=lambda x, w: -0.12 * x * x)
    tubo(p, [(1.0, 0.72, 0.98), (1.13, 0.72, 0.98), (1.13, 0.72, 1.35)], 0.05, 'SteelGrayLight', 10, 0.06), mec.manopla(p, (1.13, 0.72, 1.37), 0.09, 'z', 'HullRed')
    tubo(p, [(-0.8, 0.95, 1.86), (-0.8, 2.7, 1.86), (-0.8, 2.86, 1.8)], 0.055, 'SteelGrayLight', 10, 0.06), tor(p, [(0.08, 1.5), (0.08, 2.3)], 'SteelGrayDark', 12, (-0.8, 0, 1.86)), cx(p, -0.82, 0.8, 1.8, -0.4, 0.98, 1.92, 'EyeBlack', 0.01)


@fino('te_guincho', 2.8, 7.4, 3.5, 'caminhão de guincho com lança e gancho; cabine em +z', fora=True, solido=[(-1.12, 0.3, 1.3, 1.12, 2.6, 3.6), (-1.1, 0.3, -3.0, 1.1, 1.5, 1.2)], familia='tundra')
def guincho(p, rng, i):
    chassi(p, -3.0, 3.3, (2.4, -1.75), (-1.75,))
    cabineAlta(p, 2.4, 'MechaYellow', 'EyeBlack', 'GUINCHO DO LINO')
    macio(p, -1.14, 1.14, -3.0, 1.14, 1.3, 1.25, 'MechaYellow', 0.04, 0.02, 2)
    for q in range(10): cx(p, -1.05 + q * 0.21, 1.298, -2.9, -0.88 + q * 0.21, 1.31, 1.2, 'SteelGrayDark', 0, em='d')
    for s in (-1, 1):
        macio(p, s * 0.72, 1.3, -0.9, s * 1.12, 1.76, 1.1, 'MechaYellow', 0.04, 0.02, 2)
        for z0, z1 in ((-0.84, 0.06), (0.14, 1.04)): macio(p, s * 1.115, 1.35, z0, s * 1.135, 1.71, z1, 'EyeBlack' if s > 0 and z0 > 0 else 'ScorpionAmber', 0.02, 0.005, 2, 1, eixo='x'), tubo(p, [(s * 1.13, 1.6, (z0 + z1) / 2 - 0.08), (s * 1.16, 1.6, (z0 + z1) / 2 - 0.06), (s * 1.16, 1.6, (z0 + z1) / 2 + 0.06), (s * 1.13, 1.6, (z0 + z1) / 2 + 0.08)], 0.011, 'SteelGrayLight', 6)
        ripa(p, (s * 0.5, 1.28, 0.4), (s * 0.16, 2.9, -1.7), 0.12, 0.14, 'EyeBlack', 0.014), ripa(p, (s * 0.5, 1.28, -1.2), (s * 0.16, 2.88, -1.72), 0.1, 0.1, 'EyeBlack', 0.012), ripa(p, (s * 0.16, 2.9, -1.68), (s * 0.12, 3.2, -3.0), 0.1, 0.13, 'MechaYellow', 0.012)
        macio(p, s * 0.95 - 0.12, 0.9, -3.08, s * 0.95 + 0.12, 1.06, -3.0, 'MushroomRed', 0.03, 0.012, 3, eixo='z'), cx(p, s * 0.82, 0.26, -2.5, s * 1.2, 0.94, -2.47, 'Rubber', 0), tubo(p, [(s * 0.42, 0.74, -2.48), (s * 1.2, 0.74, -2.48)], 0.025, 'EyeBlack', 6)
    for t in (0.35, 0.72): ripa(p, (-0.5 + 0.34 * t, 1.28 + 1.62 * t, 0.4 - 2.1 * t), (0.5 - 0.34 * t, 1.28 + 1.62 * t, 0.4 - 2.1 * t), 0.07, 0.07, 'EyeBlack', 0.01)
    tubo(p, [(-0.2, 2.9, -1.7), (0.2, 2.9, -1.7)], 0.05, 'SteelGrayLight', 10)
    mec.polia(p, (0, 3.17, -2.92), 0.15, 0.07, 'SteelGrayDark', 'x', 4), tubo(p, [(-0.16, 3.17, -2.92), (0.16, 3.17, -2.92)], 0.026, 'SteelGrayLight', 8)
    tor(p, [(0.24, -0.34), (0.24, -0.31), (0.13, -0.3), (0.15, 0), (0.13, 0.3), (0.24, 0.31), (0.24, 0.34)], 'SteelGrayDark', 16, (0, 1.62, 0.0), 'x'), tor(p, [(0.17, -0.27), (0.19, 0), (0.17, 0.27)], 'SteelGrayLight', 14, (0, 1.62, 0), 'x')
    for s in (-1, 1): cx(p, s * 0.34, 1.29, -0.22, s * 0.4, 1.8, 0.22, 'EyeBlack', 0.01)
    tubo(p, [(0, 1.78, -0.08), (0, 3.0, -1.6), (0, 3.33, -2.86), (0, 3.24, -3.05), (0, 3.1, -3.075), (0, 2.12, -3.075)], 0.015, 'SteelGrayLight', 6, 0.05)
    tor(p, [(0.03, 2.0), (0.06, 2.04), (0.06, 2.12), (0.03, 2.16)], 'HullRed', 12, (0, 0, -3.075)), tubo(p, [(0, 2.02, -3.075), (0, 1.92, -3.075), (0, 1.84, -3.13), (0, 1.76, -3.09), (0, 1.77, -3.0), (0, 1.85, -2.975)], 0.024, 'SteelGrayDark', 8, 0.04)
    macio(p, -0.5, 2.62, 2.08, 0.5, 2.7, 2.26, 'EyeBlack', 0.03, 0.01, 2)
    for s in (-1, 1): tor(p, [(0.09, 2.7), (0.09, 2.84), (0.06, 2.88)], 'ScorpionAmber', 14, (s * 0.32, 0, 2.17))
    cx(p, -1.12, 0.78, -3.06, 1.12, 0.98, -2.96, 'EyeBlack', 0.012), placaCarro(p, -3.075, 0.88, -1, 'TB 1313')
    neveEm(p, -0.62, 0.35, 0.62, 1.18, 1.3, 0.13, 5)


def pinheiroDe(p, h, r, seed, andares=7, galhos=9, tons=('PineDark', 'PineMid'), neve=True):
    rng = random.Random(seed)
    p.cano([(0, -0.25, 0), (0.02, h * 0.3, 0.01), (0, h * 0.96, 0)], [0.055 * r + 0.1, 0.05 * r + 0.05, 0.02], 'TreantBark', 8)
    for a in range(andares):
        t = a / (andares - 1)
        y, raio = h * (0.17 + 0.71 * t), r * (1 - t) ** 0.85 + 0.16 * r
        alto, giro, n = h * 0.2 * (1 - 0.35 * t), rng.uniform(0, 40), max(6, galhos - (a > 3))
        fr = [rng.uniform(0.86, 1.1) for _ in range(n)]

        def anel(f, e, dentro_, bate=1.0):
            s = []
            for q in range(2 * n):
                ang = math.radians(giro + 180 * q / n)
                pontaG = q % 2 == 0
                k = fr[q // 2] if pontaG else dentro_
                rr = raio * (f * (k * bate + 1 - bate) if bate < 1 else f * k)
                s.append((math.sin(ang) * rr, y + alto * (0.72 * (1 - f) ** 0.85 - 0.12 * f * f * (1 if pontaG else 0.35)) + e, math.cos(ang) * rr))
            return s
        cor = tons[a % len(tons)]
        p.aneis([anel(0.05, 0.02, 1.0), anel(0.55, 0.0, 0.82), anel(1.0, 0.0, 0.62), anel(0.92, -0.1 * alto - 0.03, 0.6), anel(0.4, -0.08 * alto, 0.8), anel(0.05, -0.02, 1.0)], lambda i, q: tons[1] if i in (1,) and q % 2 else cor, (True, True), liso=False)
        if neve: p.aneis([anel(0.86, -0.012, 0.56), anel(0.8, 0.05, 0.52), anel(0.5, 0.075, 0.78), anel(0.06, 0.07, 1.0)], 'Snow', (True, True), liso=True)
    p.torno([(0.13 * r, h * 0.9), (0.07 * r, h * 0.97), (0.004, h * 1.02)], 'Snow' if neve else tons[1], 8)


for q_, (h_, r_) in enumerate(((7.6, 2.05), (6.0, 1.7), (4.2, 1.3))):
    @fino('te_pinheiro_' + 'abc'[q_], r_ * 2.36, r_ * 2.36, h_ * 1.02, 'pinheiro nevado', fora=True, centra='', solido=[(-0.22, 0, -0.22, 0.22, h_ * 0.6, 0.22)], variantes=2, familia='tundra')
    def _(p, rng, i, h_=h_, r_=r_, q_=q_): pinheiroDe(p, h_, r_, q_ * 5 + i + 1, 8 - q_)


def carrinhoDe(p, z, cor='HullRed', em='d'):
    A = lambda u, y, v: (u * (0.25 + 0.05 * (y - 0.5) / 0.45), y, z + (-0.42 + 0.9 * v if y > 0.75 else -0.36 + 0.78 * v))
    aro_ = lambda y: [A(-1, y, 0), A(1, y, 0), A(0.82, y, 1), A(-0.82, y, 1)]
    for y in (0.5, 0.95): tubo(p, aro_(y), 0.011, 'SteelGrayLight', 6, fechado=True)
    for y in (0.65, 0.8): tubo(p, aro_(y), 0.006, 'SteelGrayLight', 4, fechado=True, em=em)
    lados = [(A(-1, 0.5, t), A(-1, 0.95, t)) for t in ()]
    for (a, b), (c, d), n in (((0, 1), (0, 1), 5), ((1, 2), (1, 2), 8), ((2, 3), (2, 3), 4), ((3, 0), (3, 0), 8)):
        b0, b1 = aro_(0.5), aro_(0.95)
        for k in range(1, n): p.cano([Vector(b0[a]).lerp(Vector(b0[b]), k / n), Vector(b1[a]).lerp(Vector(b1[b]), k / n)], 0.005, 'SteelGrayLight', 4, em=em)
    b0 = [Vector(v) for v in aro_(0.5)]
    for k in range(1, 5): p.cano([b0[0].lerp(b0[1], k / 5), b0[3].lerp(b0[2], k / 5)], 0.005, 'SteelGrayLight', 4, em=em)
    for k in range(1, 4): p.cano([b0[0].lerp(b0[3], k / 4), b0[1].lerp(b0[2], k / 4)], 0.005, 'SteelGrayLight', 4, em=em)
    for s in (-1, 1):
        tubo(p, [(s * 0.29, 0.94, z - 0.42), (s * 0.3, 1.02, z - 0.52)], 0.011, 'SteelGrayLight', 6)
        tubo(p, [(s * 0.25, 0.5, z - 0.35), (s * 0.27, 0.17, z - 0.4), (s * 0.22, 0.16, z + 0.42)], 0.013, 'SteelGrayLight', 7, 0.06)
        tubo(p, [(s * 0.2, 0.16, z + 0.3), (s * 0.21, 0.5, z + 0.1)], 0.01, 'SteelGrayLight', 6)
        for w in (-0.36, 0.38): tor(p, [(0.055, -0.014), (0.055, 0.014)], 'Rubber', 12, (s * (0.265 if w < 0 else 0.22), 0.055, z + w), 'x'), tubo(p, [(s * (0.265 if w < 0 else 0.22), 0.06, z + w), (s * (0.265 if w < 0 else 0.22), 0.17, z + w)], 0.011, 'SteelGrayDark', 5)
    tubo(p, [(-0.32, 1.02, z - 0.52), (0.32, 1.02, z - 0.52)], 0.018, cor, 8)


@fino('te_carrinhos', 0.68, 2.1, 1.05, 'fila de carrinhos de mercado encaixados', fora=True, variantes=2, solido='caixa', familia='tundra')
def carrinhos(p, rng, i):
    for k in range(5): carrinhoDe(p, -0.5 + k * 0.23, ('HullRed', 'BossReserved02')[i])
    if not i: neveEm(p, -0.27, -0.7, 0.27, 0.9, 0.955, 0.09, 4)


@fino('te_carrinho', 0.68, 1.04, 1.05, 'carrinho de mercado', fora=True, variantes=2, solido='caixa', familia='tundra')
def carrinho(p, rng, i):
    carrinhoDe(p, 0, ('HullRed', 'BossReserved02')[i])
    for k in range(3): tor(p, [(0.05, 0.512), (0.05, 0.62)], ('HullRed', 'MechaYellow', 'CactusDark')[k], 12, (-0.12 + k * 0.12, 0, -0.1 + 0.09 * k))
    macio(p, -0.14, 0.512, 0.12, 0.08, 0.74, 0.3, 'ScorpionAmber', 0.01, 0.006, 2)


@fino('te_caixa_mercado', 1.24, 2.5, 1.98, 'caixa de supermercado: esteira, registradora e plaquinha; a pessoa fica em +x', frente=0.0, solido=[(-0.6, 0, -1.2, 0.3, 0.95, 1.2)], familia='tundra', variantes=2)
def caixaMercado(p, rng, i):
    cor = 'HullRed'
    macio(p, -0.52, 0.06, -1.2, 0.2, 0.82, 1.2, 'EyeWhite', 0.04, 0.015, 3), cx(p, -0.46, 0, -1.14, 0.14, 0.07, 1.14, 'EyeBlack', 0)
    macio(p, -0.535, 0.44, -1.21, 0.215, 0.56, 1.21, cor, 0.045, 0.006, 3, 1)
    macio(p, -0.56, 0.81, -1.22, 0.24, 0.88, 1.22, 'SteelGrayLight', 0.04, 0.012, 3)
    macio(p, -0.44, 0.878, -0.25, 0.1, 0.895, 1.14, 'EyeBlack', 0.02, 0.005, 2, 1), [cx(p, -0.43, 0.895, z, 0.09, 0.899, z + 0.012, 'SteelGrayDark', 0, em='d') for z in (-0.1, 0.14, 0.38, 0.62, 0.86)]
    p.folha([[(-0.44 + 0.54 * u / 4, 0.895 - 0.12 * math.sin(math.pi * u / 4) * math.sin(math.pi * v / 4), -1.12 + 0.76 * v / 4) for u in range(4, -1, -1)] for v in range(5)], 'SteelGrayLight', 0.012)
    macio(p, 0.02, 0.88, -0.6, 0.42, 1.0, -0.24, 'KhakiLight', 0.03, 0.02, 2)
    with p.frame(0.22, 1.0, -0.42, 90):
        macio(p, -0.17, 0, -0.17, 0.17, 0.2, 0.1, 'KhakiLight', 0.03, 0.02, 2), macio(p, -0.15, 0.2, -0.16, 0.15, 0.34, -0.06, 'EyeBlack', 0.02, 0.01, 2)
        for a in range(4):
            for b in range(3): macio(p, -0.12 + a * 0.065, 0.075 + b * 0.04, 0.098, -0.075 + a * 0.065, 0.105 + b * 0.04, 0.114, ('EyeWhite', 'EyeWhite', 'EyeWhite', cor)[a], 0.008, 0.004, 1, 1, eixo='z')
        p.texto('000', (0, 0.27, -0.055), 0.07, 'LumeCyan', em='d', largura=0.2), macio(p, -0.2, -0.1, -0.18, 0.2, -0.004, 0.12, 'SteelGrayDark', 0.01, 0.005, 1)
    tubo(p, [(-0.44, 0.85, -0.9), (-0.44, 1.95, -0.9)], 0.018, 'SteelGrayLight', 8), macio(p, -0.6, 1.62, -1.02, -0.28, 1.96, -0.78, 'EyeWhite', 0.03, 0.02, 3)
    for g, z in ((0, -0.778), (180, -1.022)):
        with p.frame(-0.44, 1.79, z, g): p.texto(str(i + 1), (0, 0, 0.002), 0.22, cor, em='d')
    for y in (0.95, 1.12, 1.29):
        cx(p, -0.6, y, 0.95, -0.44, y + 0.012, 1.22, 'SteelGrayLight', 0)
        for q in range(4): cx(p, -0.59, y + 0.012, 0.965 + q * 0.062, -0.47, y + 0.075, 1.015 + q * 0.062, (cor, 'MechaYellow', 'BossReserved02', 'CactusDark')[(q + int(y * 10)) % 4], 0)
    for z in (0.95, 1.21): cx(p, -0.45, 0.86, z - 0.006, -0.432, 1.42, z + 0.006, 'SteelGrayLight', 0)


@fino('te_banco_lanche', 1.3, 0.66, 1.18, 'banco estofado de lanchonete', variantes=2, familia='tundra')
def bancoLanche(p, rng, i):
    cor, claro = (('HullRed', 'EyeWhite'), ('LabTeal', 'EyeWhite'))[i]
    macio(p, -0.62, 0, -0.27, 0.62, 0.28, 0.24, 'SteelGrayLight', 0.03, 0.01, 2), [cx(p, -0.625, 0.06 + k * 0.07, -0.27, 0.625, 0.085 + k * 0.07, 0.248, 'SteelGrayDark', 0, em='d') for k in range(3)]
    macio(p, -0.64, 0.27, -0.28, 0.64, 0.46, 0.32, cor, 0.06, 0.05, 3, 3)
    for k in range(6):
        x = -0.53 + k * 0.212
        fm.pele(p, [((x, 0.42, -0.2), 0.107, 0.075, 0.075), ((x, 0.7, -0.225), 0.108, 0.085, 0.085), ((x, 1.0, -0.25), 0.107, 0.075, 0.075), ((x, 1.13, -0.26), 0.09, 0.045, 0.045)], claro if k in (2, 3) else cor, 10, quina=3)
    macio(p, -0.65, 0.02, -0.33, 0.65, 1.12, -0.27, 'SteelGrayLight', 0.03, 0.01, 2)
    tubo(p, [(-0.64, 0.45, -0.27), (-0.64, 1.14, -0.3), (0.64, 1.14, -0.3), (0.64, 0.45, -0.27)], 0.022, 'SteelGrayLight', 8, 0.08)


@fino('te_balcao_lanche', 2.0, 0.72, 1.06, 'módulo do balcão da lanchonete, cromado', frente=0.0, tampos=[(1.06, -0.95, 0.95, -0.3, 0.3)], variantes=2, familia='tundra')
def balcaoLanche(p, rng, i):
    cor = ('HullRed', 'LabTeal')[i]
    cx(p, -1.0, 0.0, -0.28, 1.0, 0.99, 0.2, 'EyeWhite', 0), cx(p, -1.0, 0, 0.2, 1.0, 0.12, 0.24, 'EyeBlack', 0)
    p.prisma([(-1.0, 0.19)] + [(-1.0 + k * 0.05, 0.235 if k % 2 else 0.2) for k in range(41)] + [(1.0, 0.19)], 'y', 0.13, 0.73, 'SteelGrayLight')
    cx(p, -1.0, 0.74, 0.19, 1.0, 0.94, 0.225, cor, 0), [cx(p, -1.0, y, 0.19, 1.0, y + 0.02, 0.24, 'SteelGrayLight', 0) for y in (0.72, 0.94)]
    cx(p, -1.0, 0.985, -0.35, 1.0, 1.05, 0.35, 'SteelGrayLight', 0), cx(p, -1.0, 1.05, -0.33, 1.0, 1.06, 0.33, 'EyeWhite', 0)
    tubo(p, [(-1.0, 0.24, 0.33), (1.0, 0.24, 0.33)], 0.022, 'SteelGrayLight', 8), [tubo(p, [(x, 0.24, 0.33), (x, 0.2, 0.2)], 0.014, 'SteelGrayLight', 6) for x in (-0.6, 0.6)]
    for x in (-0.66, 0.0, 0.66): macio(p, x - 0.31, 0.16, -0.3, x + 0.31, 0.9, -0.272, 'KhakiLight', 0.02, 0.008, 2, 1, eixo='z'), tubo(p, [(x - 0.1, 0.8, -0.3), (x - 0.08, 0.8, -0.33), (x + 0.08, 0.8, -0.33), (x + 0.1, 0.8, -0.3)], 0.008, 'SteelGrayDark', 5)


@fino('te_samovar', 0.62, 0.36, 0.56, 'samovar de cobre com xícaras de chá', onde='mesa', familia='tundra')
def samovar(p, rng, i):
    macio(p, -0.3, 0, -0.17, 0.3, 0.016, 0.17, 'WoodDark', 0.05, 0.005, 4, 1)
    tor(p, [(0.09, 0.016), (0.095, 0.035), (0.05, 0.055), (0.045, 0.085), (0.1, 0.12), (0.125, 0.19), (0.13, 0.27), (0.115, 0.33), (0.12, 0.345), (0.08, 0.37), (0.05, 0.38), (0.05, 0.4), (0.06, 0.41)], 'CopperWorn', 20, (0.08, 0, 0))
    tor(p, [(0.045, 0.41), (0.07, 0.43), (0.072, 0.47), (0.05, 0.505), (0.015, 0.515), (0.018, 0.53), (0.004, 0.545)], 'EyeWhite', 16, (0.08, 0, 0)), tor(p, [(0.0725, 0.445), (0.0735, 0.46)], 'HullRed', 16, (0.08, 0, 0), tampas=(False, False))
    for s in (-1, 1): tubo(p, [(0.08 + s * 0.12, 0.2, 0), (0.08 + s * 0.175, 0.23, 0), (0.08 + s * 0.17, 0.3, 0), (0.08 + s * 0.112, 0.32, 0)], 0.009, 'Brass', 7, 0.03)
    tubo(p, [(0.08, 0.15, 0.11), (0.08, 0.15, 0.165), (0.08, 0.12, 0.175)], 0.011, 'Brass', 8, 0.015), tubo(p, [(0.08, 0.15, 0.15), (0.08, 0.19, 0.15)], 0.007, 'Brass', 6), tubo(p, [(0.055, 0.19, 0.15), (0.105, 0.19, 0.15)], 0.007, 'Brass', 6)
    for x, z in ((-0.17, 0.07), (-0.2, -0.08)):
        tor(p, [(0.06, 0.018), (0.064, 0.026), (0.03, 0.022)], 'EyeWhite', 14, (x, 0, z)), tor(p, [(0.02, 0.024), (0.028, 0.03), (0.036, 0.075), (0.033, 0.075), (0.03, 0.068)], 'EyeWhite', 14, (x, 0, z)), tor(p, [(0.0305, 0.066), (0.001, 0.067)], 'ScorpionAmber', 12, (x, 0, z))
        tubo(p, [(x - 0.032, 0.066, z), (x - 0.052, 0.06, z), (x - 0.05, 0.042, z), (x - 0.03, 0.038, z)], 0.0045, 'EyeWhite', 5, 0.01)


@fino('te_tapete_urso', 1.9, 2.3, 0.2, 'tapete de pele de urso com cabeça', solido=None, familia='tundra', variantes=2)
def tapeteUrso(p, rng, i):
    cor, claro = (('CharLeatherDark', 'Leather'), ('EyeWhite', 'CharFur'))[i]
    metade = [(0.0, 0.98), (0.17, 0.92), (0.26, 0.74), (0.46, 0.78), (0.72, 0.98), (0.88, 0.98), (0.92, 0.82), (0.74, 0.58), (0.5, 0.38), (0.44, 0.1), (0.46, -0.24), (0.58, -0.5), (0.84, -0.72), (0.92, -0.92), (0.78, -1.02), (0.56, -0.86), (0.34, -0.78), (0.12, -0.84), (0.0, -0.98)]
    contorno = metade + [(-u, v) for u, v in metade[-2:0:-1]]
    laminaFina(p, [(u * 1.03, v * 1.02) for u, v in contorno], 0.014, 'HullRed', lambda u, v, t: (u, t, v), 0.004)
    laminaFina(p, contorno, 0.03, cor, lambda u, v, t: (u, 0.012 + t, v), 0.012)
    laminaFina(p, [(u * 0.7, v * 0.78) for u, v in contorno], 0.012, claro, lambda u, v, t: (u, 0.04 + t, v), 0.005)
    cab = fm.seccoes([((0, 0.05, 0.72), 0.13, 0.05, 0.04), ((0, 0.085, 0.86), 0.155, 0.095, 0.075), ((0, 0.085, 0.98), 0.12, 0.08, 0.075), ((0, 0.07, 1.1), 0.07, 0.045, 0.055), ((0, 0.065, 1.18), 0.05, 0.03, 0.045)], 3)
    fm.pele(p, cab, cor, 16), bolha(p, (0, 0.092, 1.185), (0.03, 0.02, 0.02), 'EyeBlack', 10, 5)
    for s in (-1, 1): bolha(p, (s * 0.07, 0.14, 1.0), 0.014, 'EyeBlack', 8, 5), bolha(p, (s * 0.115, 0.165, 0.86), (0.045, 0.045, 0.02), cor, 10, 5)
    for x, z, s in ((0.86, 0.96, 1), (-0.86, 0.96, 1), (0.88, -0.98, -1), (-0.88, -0.98, -1)):
        for k in (-1, 0, 1): p.cano([(x + k * 0.045 - math.copysign(0.03, x), 0.03, z - s * 0.02), (x + k * 0.05 - math.copysign(0.03, x), 0.02, z + s * 0.07)], [0.012, 0.002], 'EyeBlack', 6)


def peixePendurado(p, x, y):
    with p.frame(x, y, 0.12, 0, 90): fm.peixeDe(p, 0, 0, 0, 0.42, 0, 0, 'SteelGrayDark', 'SteelGrayLight', 'EyeWhite', deitado=True)


@fino('te_rede_troca', 2.3, 0.5, 2.24, 'rede de troca: armação com rede e mercadoria pendurada', variantes=2, fora=True, solido=[(-1.12, 0, -0.1, 1.12, 2.1, 0.12)], familia='tundra')
def redeTroca(p, rng, i):
    for s in (-1, 1):
        mec.lenho(p, (s * 1.02, 0, 0), (s * 1.0, 2.1, 0), 0.05, 'BarkGray', 0.042, 10, 4 + s)
        mec.lenho(p, (s * 1.02, 0.04, -0.22), (s * 1.02, 0.04, 0.24), 0.045, 'BarkGray', 0.045, 9, 6 + s), ripa(p, (s * 1.02, 0.05, 0.18), (s * 1.01, 0.5, 0.02), 0.04, 0.04, 'WoodDark', 0.006)
    mec.lenho(p, (-1.14, 2.08, 0), (1.14, 2.08, 0), 0.045, 'BarkGray', 0.04, 10, 9), mec.lenho(p, (-1.0, 0.32, 0), (1.0, 0.32, 0), 0.032, 'BarkGray', 0.03, 8, 2)
    P = lambda u, v: Vector((-0.96 + 1.92 * u, 0.36 + 1.66 * v, 0.035 + 0.03 * math.sin(u * 9 + v * 5)))
    for k in range(-7, 9):
        for giro_ in (1, -1):
            c = [(k / 9 + v * 0.8 if giro_ > 0 else 1 - k / 9 - v * 0.8, v) for v in (q / 16 for q in range(17))]
            c = [q for q in c if 0 <= q[0] <= 1]
            if len(c) > 2: p.cano([P(*q) for q in c[::3] + ([c[-1]] if (len(c) - 1) % 3 else [])], 0.006, 'Rope', 4)

    def pele_(x, y, w, h, cor, claro):
        c = [(0, 0.5), (0.1, 0.42), (0.36, 0.5), (0.5, 0.4), (0.33, 0.24), (0.32, -0.12), (0.5, -0.36), (0.36, -0.46), (0.14, -0.36), (0.06, -0.5)]
        c = c + [(-u, v) for u, v in c[::-1] if u]
        laminaFina(p, [(u * w, v * h) for u, v in c], 0.022, cor, lambda u, v, t: (x + u, y + v, 0.075 + t + 0.02 * math.sin(v * 7)), 0.007), laminaFina(p, [(u * w * 0.6, v * h * 0.7) for u, v in c], 0.01, claro, lambda u, v, t: (x + u, y + v, 0.095 + t + 0.02 * math.sin(v * 7)), 0.004)
        p.cano([(x, y + h * 0.42, 0.1), (x, 2.05, 0.06)], 0.008, 'Rope', 5)
    if i == 0:
        pele_(-0.58, 1.3, 0.6, 1.0, 'BorealFur', 'CharFur'), pele_(0.08, 1.42, 0.5, 0.86, 'WolfGray', 'EyeWhite')
        for k, x in enumerate((0.5, 0.62)):
            with p.frame(x, 1.02 - k * 0.08, 0.13, 20 * k, 0, 6): macio(p, -0.05, 0.05, -0.06, 0.05, 0.34, 0.05, 'Leather', 0.04, 0.012, 3), macio(p, -0.05, -0.01, -0.07, 0.05, 0.09, 0.14, 'CharLeatherDark', 0.04, 0.015, 3), tor(p, [(0.06, 0.32), (0.07, 0.35), (0.06, 0.38)], 'CharFur', 10)
            p.cano([(x, 1.38 - k * 0.08, 0.12), (0.56, 2.05, 0.06)], 0.006, 'Rope', 5)
    else:
        for k, (x, y) in enumerate(((-0.72, 1.4), (-0.52, 1.28), (-0.32, 1.42))): peixePendurado(p, x, y), p.cano([(x, y + 0.2, 0.1), (x, 2.05, 0.06)], 0.006, 'Rope', 5)
        for x, r in ((0.2, 0.11), (0.42, 0.085)): tor(p, [(r * 0.8, 0), (r, 0.03), (r * 0.95, 0.16), (r * 1.05, 0.17)], ('CopperWorn', 'SteelGrayDark')[r < 0.1], 14, (x, 1.2, 0.14)), tubo(p, [(x - r, 1.35, 0.14), (x, 1.35 + r * 1.3, 0.14), (x + r, 1.35, 0.14)], 0.007, 'SteelGrayLight', 6, 0.06), p.cano([(x, 1.33 + r * 1.3, 0.14), (x, 2.05, 0.06)], 0.006, 'Rope', 5)
        pele_(0.76, 1.3, 0.42, 0.8, 'CharLeatherDark', 'Leather')
    with p.frame(0, 2.08, 0.05, 0, 0, 2): laminaFina(p, [(-0.36, -0.1), (0.36, -0.11), (0.37, 0.1), (-0.35, 0.11)], 0.025, 'LogLight', lambda u, v, t: (u, v, t), 0.005), p.texto(('TROCO', 'LEVE E TRAGA')[i], (0, 0, 0.027), 0.12, 'HullRed', em='d', largura=0.62)


@fino('te_raquetes', 0.96, 0.08, 1.0, 'raquetes de neve cruzadas na parede', onde='parede', solido=None, familia='tundra')
def raquetes(p, rng, i):
    for s in (-1, 1):
        with p.frame(0, 0.5, 0.02 + 0.022 * (s > 0), 0, 0, s * 33):
            volta_ = suaveFina([(0, -0.52, 0), (0.05, -0.3, 0), (0.15, 0.0, 0), (0.16, 0.24, 0), (0.09, 0.42, 0), (0, 0.46, 0), (-0.09, 0.42, 0), (-0.16, 0.24, 0), (-0.15, 0.0, 0), (-0.05, -0.3, 0)], 3, True)
            p.cano(volta_, 0.012, 'LogLight', 7, fechado=True)
            for y in (-0.08, 0.24): p.cano([(-0.15, y, 0), (0.15, y, 0)], 0.011, 'LogLight', 6)
            for k in range(6): p.cano([(-0.13 + k * 0.052, -0.08, 0), (-0.14 + ((k * 5) % 6) * 0.055, 0.24, 0)], 0.004, 'Rope', 4)
            for k in range(3): p.cano([(-0.1 + k * 0.1, 0.24, 0), (0.06 - k * 0.06, 0.42, 0)], 0.004, 'Rope', 4), p.cano([(-0.1 + k * 0.1, -0.08, 0), (0.03 - k * 0.03, -0.34, 0)], 0.004, 'Rope', 4)
            macio(p, -0.05, 0.02, -0.01, 0.05, 0.14, 0.012, 'Leather', 0.02, 0.004, 2, 1, eixo='z')
    p.torno([(0.02, 0), (0.02, 0.05), (0.03, 0.055), (0.02, 0.065)], 'Brass', 10, (0, 0.5, 0), 'z')


@fino('te_botas', 1.16, 0.46, 0.42, 'botas de neve no tapete de entrada', solido=None, familia='tundra')
def botas(p, rng, i):
    macio(p, -0.57, 0, -0.22, 0.57, 0.014, 0.22, 'TreantBark', 0.02, 0.004, 2, 1), [cx(p, -0.55, 0.013, -0.2 + k * 0.066, 0.55, 0.019, -0.17 + k * 0.066, 'KhakiDark', 0, em='d') for k in range(6)]
    for k, (cor, s_) in enumerate((('Leather', 1.0), ('HullRed', 0.8), ('CharLeatherDark', 1.05))):
        for s in (-1, 1):
            with p.frame(-0.38 + k * 0.38 + s * 0.075, 0.016, 0.0, s * 6 + k * 3, 0, 0, s_):
                macio(p, -0.055, 0, -0.1, 0.055, 0.032, 0.19, 'EyeBlack', 0.045, 0.006, 4, 1)
                fm.pele(p, [((0, 0.075, -0.1), 0.035, 0.03, 0.045), ((0, 0.085, -0.06), 0.052, 0.05, 0.056), ((0, 0.08, 0.05), 0.052, 0.042, 0.05), ((0, 0.065, 0.14), 0.048, 0.03, 0.035), ((0, 0.058, 0.18), 0.03, 0.018, 0.025)], cor, 12)
                tor(p, [(0.05, 0.08), (0.054, 0.16), (0.058, 0.29), (0.05, 0.3), (0.044, 0.22)], cor, 12, (0, 0, -0.05)), tor(p, [(0.056, 0.27), (0.068, 0.285), (0.07, 0.31), (0.056, 0.325), (0.046, 0.3)], 'CharFur', 12, (0, 0, -0.05), tampas=(False, True))
                for y in (0.13, 0.18, 0.23): p.cano([(-0.03, y, 0.0), (0.03, y + 0.02, 0.0)], 0.004, 'Rope', 4)


@fino('te_letreiro_aurora', 5.4, 1.5, 9.4, 'totem do Posto Aurora: cortina de neon verde, ciano e violeta em onda, com o nome e o preço', fora=True, solido=[(-0.55, 0, -0.45, 0.55, 2.0, 0.45), (-1.0, 0, -0.25, 1.0, 5.6, 0.25)], familia='tundra')
def letreiroAurora(p, rng, i):
    macio(p, -1.3, 0, -0.6, 1.3, 0.3, 0.6, 'CastleStoneDark', 0.1, 0.05, 3), neveEm(p, -1.22, 0.25, -0.2, 0.55, 0.3, 0.1, 2), neveEm(p, 0.3, -0.55, 1.24, 0.5, 0.3, 0.13, 6)
    for s in (-1, 1): p.prisma([(s * 0.52, 0.25), (s * 0.98, 0.25), (s * 0.82, 8.0), (s * 0.66, 8.5)][::s], 'z', -0.16, 0.16, 'LabTeal'), cx(p, s * 0.42, 1.2, -0.07, s * 0.68, 1.34, 0.07, 'SteelGrayLight', 0), macio(p, s * 0.75 - 0.2, 0.25, -0.24, s * 0.75 + 0.2, 0.55, 0.24, 'SteelGrayLight', 0.05, 0.02, 3)
    macio(p, -2.5, 3.6, -0.24, 2.5, 5.0, 0.24, 'BossReserved02', 0.3, 0.05, 5, 2, eixo='z')
    macio(p, -1.3, 2.35, -0.2, 1.3, 3.35, 0.2, 'EyeWhite', 0.1, 0.03, 4, 2, eixo='z')
    for y in (3.6, 3.35): cx(p, -0.7, y - 0.05, -0.12, 0.7, y + 0.05, 0.12, 'SteelGrayDark', 0)
    faixa = lambda t: ('LumeTeal', 'LightBladeGreen', 'LumeCyan', 'LumeCyan', 'LumeBlue', 'LumeViolet', 'BorealPink')[min(6, int(t * 7))]
    n = 38
    for camada_, (zc, base, alto_, fase, passo) in enumerate(((0.24, 5.32, 2.7, 0.0, 1), (-0.3, 5.6, 3.1, 2.1, 1))):
        trilho_ = []
        for k in range(n):
            t = k / (n - 1)
            x = -2.55 + 5.1 * t
            z, y = zc + 0.34 * math.sin(t * 7.4 + fase), base + 0.24 * math.sin(t * 5.2 + fase * 2) + 0.3 * t
            h = alto_ * (0.34 + 0.5 * math.sin(math.pi * t) ** 0.8 + 0.2 * math.sin(t * 17 + fase) * math.sin(math.pi * t)) * (0.94 + 0.1 * (k % 3))
            trilho_.append((x, y, z))
            p.cano([(x, y + 0.02, z), (x + 0.05, y + h * 0.62, z), (x + 0.1, y + h, z)], [0.03, 0.026, 0.008], faixa((t * 0.8 + 0.2 * (camada_ == 1)) % 1), 6, em='g')
        p.cano(trilho_, 0.045, 'SteelGrayDark', 7)
        for k in (3, 11, 19, 26, 34):
            x, y, z = trilho_[k]
            p.cano([(x, y, z), (x * 0.8, 4.9, 0)], 0.03, 'SteelGrayDark', 6)
    for g in (0, 180):
        with p.frame(0, 0, 0, g):
            letreiro(p, 'POSTO', (-0.02, 4.72, 0.262), 0.28, 'EyeWhite', 'SteelGrayDark', 0.02, em='g', largura=1.6, gordo=0.02)
            letreiro(p, 'AURORA', (0, 4.18, 0.275), 0.72, 'LumeCyan', 'LumeBlueDeep', 0.035, em='g', largura=4.3, gordo=0.03)
            for y in (3.72, 4.88): p.cano([(-2.15, y, 0.25), (2.15, y, 0.25)], 0.022, 'BorealPink', 6, em='g')
            p.texto('GASOLINA  9,64', (0, 3.09, 0.202), 0.22, 'HullRed', em='d', largura=2.2), p.texto('DIESEL  8,20', (0, 2.79, 0.202), 0.2, 'BossReserved02', em='d', largura=2.0), p.texto('SOPA  GRÁTIS', (0, 2.52, 0.202), 0.17, 'CactusDark', em='d', largura=1.8)
    neveEm(p, -2.35, -0.2, 2.35, 0.2, 4.99, 0.16, 8), neveEm(p, -1.2, -0.17, -0.9, 0.17, 3.34, 0.08, 9), neveEm(p, 0.92, -0.17, 1.24, 0.17, 3.34, 0.08, 10)


@fino('te_placa_corredor', 1.5, 0.1, 1.35, 'placa de corredor pendurada no teto', onde='teto', solido=None, familia='tundra', variantes=2)
def placaCorredor(p, rng, i):
    for s in (-1, 1): p.cano([(s * 0.6, 0, 0), (s * 0.6, -0.92, 0)], 0.009, 'SteelGrayDark', 5), cx(p, s * 0.6 - 0.05, -0.02, -0.03, s * 0.6 + 0.05, 0, 0.03, 'SteelGrayDark', 0)
    macio(p, -0.75, -1.35, -0.03, 0.75, -0.9, 0.03, ('HullRed', 'CactusDark')[i], 0.04, 0.01, 3, 1, eixo='z')
    for g in (0, 180):
        with p.frame(0, 0, 0, g): p.texto(('LATAS E MEMÓRIAS', 'BISCOITO E VELA')[i], (0, -1.06, 0.032), 0.13, 'EyeWhite', em='d', largura=1.34), p.texto('CORREDOR %d' % (i + 1), (0, -1.24, 0.032), 0.09, 'HotSpark', em='d', largura=1.2)


@fino('te_estante_torta', 2.0, 1.9, 0.51, 'gôndola tombada com latas espalhadas', solido='caixa', familia='tundra')
def estanteTorta(p, rng, i):
    with p.frame(0, 0.253, -0.8, 0, 90):
        for x in (-0.95, 0.95): cx(p, x - 0.03, 0, -0.22, x + 0.03, 1.5, 0.22, 'SteelGrayLight', 0.006)
        cx(p, -0.94, 0.02, -0.02, 0.94, 1.48, 0.02, 'KhakiLight', 0)
        for y in (0.12, 0.52, 0.92, 1.32):
            for s in (-1, 1): cx(p, -0.94, y, s * 0.02, 0.94, y + 0.03, s * 0.24, 'EyeWhite', 0), cx(p, -0.94, y - 0.01, s * 0.24, 0.94, y + 0.045, s * 0.252, 'HullRed', 0)
    for k in range(11):
        x, z, g = rng.uniform(-0.9, 0.9), rng.uniform(0.78, 1.05), rng.uniform(0, 180)
        with p.frame(x, 0.05, z, g): tor(p, [(0.045, -0.06), (0.05, -0.055), (0.05, 0.055), (0.045, 0.06)], ('HullRed', 'MechaYellow', 'CactusDark', 'BossReserved02')[k % 4], 11, eixo='x')


@fino('te_chaleira', 0.3, 0.24, 0.28, 'chaleira esmaltada vermelha', onde='mesa', familia='tundra', solido=None)
def chaleira(p, rng, i):
    tor(p, [(0.085, 0), (0.1, 0.012), (0.105, 0.05), (0.09, 0.11), (0.06, 0.15), (0.055, 0.155), (0.058, 0.162), (0.04, 0.175), (0.012, 0.182), (0.014, 0.195), (0.004, 0.203)], 'HullRed', 18), tor(p, [(0.1062, 0.04), (0.1045, 0.062)], 'EyeWhite', 18, tampas=(False, False))
    p.cano([(0.085, 0.05, 0), (0.125, 0.08, 0), (0.15, 0.13, 0)], [0.028, 0.018, 0.012], 'HullRed', 9)
    tubo(p, [(-0.062, 0.14, 0), (-0.07, 0.24, 0), (0.05, 0.25, 0), (0.06, 0.14, 0)], 0.008, 'EyeBlack', 6, 0.05)


@fino('te_boneco_neve', 1.3, 0.9, 1.86, 'boneco de neve de cachecol, chapéu e braços de galho', fora=True, familia='tundra')
def bonecoNeve(p, rng, i):
    p.aneis([[(math.cos(math.tau * q / 16) * r, y, math.sin(math.tau * q / 16) * r) for q in range(16)] for r, y in ((0.4, 0), (0.46, 0.08), (0.48, 0.25), (0.44, 0.45), (0.32, 0.62), (0.2, 0.66))], 'Snow', liso=True)
    bolha(p, (0, 0.86, 0), (0.33, 0.31, 0.32), 'Snow', 16, 9), bolha(p, (0, 1.33, 0.01), (0.235, 0.225, 0.23), 'Snow', 16, 9)
    p.cano([(0, 1.32, 0.2), (0.005, 1.31, 0.32), (0.01, 1.295, 0.45)], [0.035, 0.025, 0.004], 'AirlinerOrange', 9)
    for s in (-1, 1):
        bolha(p, (s * 0.085, 1.4, 0.208), 0.024, 'EyeBlack', 9, 5)
        mec.lenho(p, (s * 0.26, 0.92, 0), (s * 0.58, 1.14, 0.06), 0.017, 'BarkGray', 0.011, 7, 3)
        for d in ((0.06, 0.1, 0.02), (0.08, 0.02, 0.05)): p.cano([(s * 0.52, 1.1, 0.05), (s * (0.52 + d[0]), 1.1 + d[1], 0.05 + d[2])], [0.009, 0.004], 'BarkGray', 5)
    for k in range(5):
        a = math.radians(-46 + 23 * k)
        bolha(p, (math.sin(a) * 0.13, 1.235 + 0.035 * (1 - math.cos(a)) * 2, 0.196 + 0.012 * math.cos(a)), 0.013, 'EyeBlack', 7, 4)
    for y in (0.74, 0.88, 1.0): bolha(p, (0, y, 0.32 * math.sqrt(max(0, 1 - ((y - 0.86) / 0.31) ** 2)) + 0.004), 0.022, 'EyeBlack', 9, 5)
    p.cano([(math.cos(a) * 0.215, 1.145 + 0.012 * math.sin(a * 3), math.sin(a) * 0.215) for a in (math.tau * q / 16 for q in range(16))], 0.045, 'LabTeal', 8, fechado=True)
    varreFina(p, suaveFina([(0.12, 1.14, 0.2), (0.17, 1.02, 0.3), (0.18, 0.82, 0.335)], 4), 0.1, 0.024, 'LabTeal')
    with p.frame(0.02, 1.5, 0, 0, 0, -8): tor(p, [(0.26, 0), (0.27, 0.012), (0.26, 0.026), (0.165, 0.03), (0.16, 0.2), (0.17, 0.25), (0.15, 0.262)], 'EyeBlack', 18), tor(p, [(0.1655, 0.034), (0.1645, 0.08)], 'HullRed', 18, tampas=(False, False))


@fino('te_carro', 1.9, 4.6, 1.72, 'carro parado com a neve acumulada em cima', fora=True, variantes=6, solido=[(-0.8, 0, -2.15, 0.8, 0.95, 2.15), (-0.66, 0.9, -1.5, 0.66, 1.55, 0.7)], familia='tundra')
def carroNevado(p, rng, i):
    cor = ('HullRed', 'LabTeal', 'KhakiLight', 'BossReserved02', 'CactusDark', 'ScorpionAmber')[i]
    carroDeLinha(p, ('seda', 'perua')[i % 2], cor, seed=i, simples=True)
    z0, z1, w0, y0, y0b = formasCarro[('seda', 'perua')[i % 2]]['base']
    t0, t1, w1, y1 = formasCarro[('seda', 'perua')[i % 2]]['cima']
    p.aneis([[(-w0 * 0.97, y0 + 0.01, z0 - 0.02), (w0 * 0.97, y0 + 0.01, z0 - 0.02), (w0 * 0.97, y0b + 0.01, z1 + 0.02), (-w0 * 0.97, y0b + 0.01, z1 + 0.02)], [(-w1 * 0.97, y1, t0 - 0.02), (w1 * 0.97, y1, t0 - 0.02), (w1 * 0.97, y1, t1 + 0.02), (-w1 * 0.97, y1, t1 + 0.02)]], 'WinterShade')
    teto = max(v.co.y for v in p.k.bm.verts if v.link_faces)
    fundoTeto = (-1.95, 0.5) if i % 2 else (-0.98, 0.42)
    neveEm(p, -0.64, fundoTeto[0], 0.64, fundoTeto[1], teto - 0.05, 0.22, i + 1)
    neveEm(p, -0.68, 1.02, 0.68, 1.98, 0.9, 0.17, i + 4)
    if not i % 2: neveEm(p, -0.68, -2.06, 0.68, -1.5, 0.9, 0.16, i + 7)


grupos = {'te_tudo': [n for n in acervo if n.startswith('te_')]}

if __name__ == '__main__': trabalha(__file__, grupos)
