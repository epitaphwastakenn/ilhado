from OFICINA_acervo_vila_castelo import *
from OFICINA_acervo_vila_oficio import paozinho
from OFICINA_acervo_forma_casa import *
import OFICINA_acervo_forma as fm


def rng_(q, k): return (math.sin(q * 12.9898 + 4.1) * 43758.5453 % 1 * 2 - 1) * k


@peca('prato', 0.27, 0.27, 0.07, onde='tampo', solido=None, variantes=4)
def pratoLouca(b, i):
    with fm.dentro(b, False) as p:
        p.torno([(0.066, 0), (0.07, 0.004), (0.085, 0.007), (0.128, 0.02), (0.134, 0.0235), (0.132, 0.0265), (0.088, 0.013), (0.07, 0.0105)], lambda a, q: 'EyeWhite', 24)
        p.torno([(0.1205, 0.0232), (0.1235, 0.0246)], ('SlimeDark', 'HullRed', 'LabTeal', 'SlimeDark')[i], 24, tampas=(False, False))
        if i == 0:
            fm.pele(p, [((0.05 * u - 0.03, 0.011, 0.035), 0.036 * w, 0.03 * w, 0.003) for u, w in ((-0.9, 0.3), (-0.5, 0.85), (0.1, 1.0), (0.6, 0.8), (0.95, 0.3))], 'EyeWhite', 10)
            for q in range(16): p.bola((-0.03 + rng_(q, 0.034), 0.034 + 0.004 * math.sin(q * 3) - 0.35 * abs(rng_(q, 0.034)), 0.035 + rng_(q + 31, 0.024)), (0.007, 0.004, 0.004), 'White', 0)
            fm.bife(p, 0.035, 0.012, -0.02, 0.05, 40, 'BarkDark', osso=False, esp=0.012)
            fm.pele(p, [((0.04 * u - 0.035, 0.011, -0.045), 0.03 * w, 0.013 * w, 0.003) for u, w in ((-0.95, 0.3), (-0.55, 0.85), (0.1, 1.0), (0.65, 0.8), (0.98, 0.3))], 'BossReserved04', 10)
            for q in range(13):
                a, d = q * 2.39996, 0.026 * math.sqrt((q + 0.3) / 13)
                p.bola((-0.034 + math.cos(a) * d * 1.2, 0.022 - d * d * 9, -0.045 + math.sin(a) * d), (0.0058 + 0.002 * abs(math.cos(a)), 0.0038, 0.0058 + 0.002 * abs(math.sin(a))), ('CharMouth', 'BarkDark')[q % 2], 0)
            p.aneis([[(0.04 + math.cos(math.tau * k / 14) * r * (1 + 0.13 * math.sin(k * 2.1)), y, -0.012 + math.sin(math.tau * k / 14) * r * (1 + 0.13 * math.sin(k * 2.1))) for k in range(14)] for r, y in ((0.034, 0.0245), (0.036, 0.0265), (0.028, 0.029), (0.01, 0.0295))], 'White', (True, True), True)
            p.torno([(0.0135, 0.0285), (0.0115, 0.034), (0.006, 0.0375)], 'Gold', 12, (0.044, 0, -0.012), tampas=(False, True))
            for q in range(3): fm.folhaViva(p, (0.06, 0.013, 0.05), 40 + q * 50, 0.042, 0.03, ('LeafLight', 'LeafMid')[q % 2], sobe=0.5, cai=0.6, n=2)
        elif i == 1:
            fm.peixeDe(p, 0, 0.028, 0.004, 0.2, 62, dorso='LogLight', meio='DesertSandDark', barriga='DuneShadow', barbatana='BarkLight', lados=8)
            for q in range(3): p.torno([(0.019, 0.0), (0.02, 0.003), (0.019, 0.006)], lambda a, k: 'BlossomYellow' if a < 2 else 'DuneLight', 12, (0.045 - 0.026 * q, 0.012 + 0.003 * q, 0.062 - 0.008 * q))
            for q in range(4): fm.folhaViva(p, (-0.05, 0.013, -0.05), 170 + q * 45, 0.045, 0.028, ('LeafLight', 'LeafMid')[q % 2], sobe=0.45, cai=0.5, n=2)
        elif i == 2:
            for y0, y1, cor in ((0.0115, 0.026, 'LogLight'), (0.026, 0.0305, 'CharFur'), (0.0305, 0.043, 'LogLight'), (0.043, 0.049, 'Velvet')):
                f = [(-0.062, 0.0), (0.05, -0.042), (0.06, -0.02), (0.063, 0.0), (0.06, 0.02), (0.05, 0.042)]
                p.aneis([[(u, y, v) for u, v in f] for y in (y0, y1)], cor)
            fm.fruta(p, 0.036, 0.057, 0, 'maca', 0.0085, lados=8)
            for q in range(7): p.bola((-0.02 + rng_(q, 0.06), 0.013, 0.07 + rng_(q + 9, 0.015)), 0.0035, 'LogLight', 0)
        else:
            for q in range(3):
                with p.frame(-0.035 + q * 0.03, 0.02 + q * 0.004, 0.02 * (-1) ** q, 20 + 50 * q): fm.paoDe(p, 0, -0.006, 0, 0.085, 0.042, 0.03, cortes=2)
            for q in range(6): p.bola((0.05 + rng_(q, 0.03), 0.014, -0.05 + rng_(q + 5, 0.03)), 0.004, 'DuneLight', 0)
        for s, tipo in ((1, 'garfo'), (-1, 'faca')):
            with p.frame(0.112 * s if tipo == 'garfo' else -0.108, 0.029, 0, 0, 0, -16 * s):
                p.cano([(0, 0, -0.1), (0, 0.001, -0.05), (0, 0.0, 0.02), (0, 0, 0.032)], [0.0055, 0.005, 0.003, 0.0035], 'SteelGrayLight', 6, achata=0.5)
                if tipo == 'garfo':
                    p.bloco(-0.0095, -0.001, 0.03, 0.0095, 0.0015, 0.05, 'SteelGrayLight')
                    for q in range(4): p.bloco(-0.0095 + q * 0.0055, -0.001, 0.05, -0.0067 + q * 0.0055, 0.0015, 0.082, 'SteelGrayLight')
                else: p.aneis([[(u, y, z) for z, u in ((0.03, -0.004), (0.03, 0.007), (0.07, 0.0085), (0.088, 0.002), (0.09, -0.004))] for y in (-0.0008, 0.0008)], 'SteelGrayLight')


@fino('caneca', 0.16, 0.12, 0.15, onde='tampo', solido=None, familia='vila', variantes=3)
def canecaMesa(p, rng, i):
    if i == 0:
        m, n = ('PlankLight', 'LogLight'), 12
        p.torno([(0.05, 0), (0.054, 0.004), (0.05, 0.075), (0.048, 0.138), (0.044, 0.142), (0.041, 0.138), (0.043, 0.1), (0.002, 0.098)], lambda q, k: 'BruteDark' if q == 6 else m[k % 2], n, (-0.02, 0, 0), liso=False)
        for y in (0.022, 0.112): p.torno([(0.053, y - 0.008), (0.0555, y - 0.006), (0.0545, y + 0.006), (0.0515, y + 0.008)], 'SteelGrayDark', 16, (-0.02, 0, 0))
        varreFina(p, suaveFina([(0.028, 0.116, 0), (0.055, 0.124, 0), (0.074, 0.1, 0), (0.074, 0.06, 0), (0.056, 0.026, 0), (0.03, 0.022, 0)], 2), 0.017, 0.012, 'WoodDark', (0, 0, 1))
        return
    c, d = ((None, None), ('EyeWhite', 'BossReserved07'), ('CrabShell', 'Bone'))[i]
    p.torno([(0.04, 0), (0.044, 0.004), (0.046, 0.02), (0.046, 0.108), (0.0475, 0.114), (0.045, 0.117), (0.042, 0.112), (0.042, 0.09), (0.002, 0.089)], lambda q, k: 'BarkDark' if q == 7 else d if q in (4, 5) else c, 20, (-0.02, 0, 0))
    for y in (0.03, 0.04) if i == 1 else (0.06,): p.torno([(0.0463, y - 0.003 * i), (0.0472, y - 0.002 * i), (0.0472, y + 0.002 * i), (0.0463, y + 0.003 * i)], d, 20, (-0.02, 0, 0), em='d')
    p.cano(suaveFina([(0.0275, 0.096, 0), (0.045, 0.102, 0), (0.062, 0.08, 0), (0.058, 0.046, 0), (0.04, 0.028, 0), (0.0265, 0.03, 0)], 2), 0.0065, c, 8)


@fino('jarro', 0.26, 0.2, 0.34, onde='tampo', solido=None, familia='vila', variantes=3)
def jarro(p, rng, i):
    c, d = (('CharFur', 'BossReserved05'), ('Clay', 'BruteDark'), ('EyeWhite', 'LabTeal'))[i]
    n = 22
    perfil = [(0.056, 0), (0.062, 0.006), (0.058, 0.016), (0.078, 0.05), (0.092, 0.095), (0.094, 0.13), (0.084, 0.175), (0.062, 0.215), (0.05, 0.245), (0.052, 0.275), (0.06, 0.305), (0.066, 0.322), (0.062, 0.324), (0.046, 0.28), (0.042, 0.24), (0.002, 0.2)]
    linhas = []
    for r, y in perfil:
        b = max(0, (y - 0.27) / 0.054)
        linhas.append([(-0.02 + math.cos(a) * r - 0.034 * b * max(0, -math.cos(a)) ** 5, y + 0.013 * b * max(0, -math.cos(a)) ** 5, math.sin(a) * r * (1 - 0.22 * b * max(0, -math.cos(a)) ** 1.5)) for a in (math.tau * k / n for k in range(n))])
    p.aneis(linhas, lambda q, k: d if q == 5 and i != 0 or q == 0 or q == 8 or q == 4 and i == 0 and k % 4 < 2 or q == 5 and i == 0 and k % 4 > 1 else c, liso=True)
    varreFina(p, suaveFina([(0.0405, 0.302, 0), (0.07, 0.315, 0), (0.105, 0.28, 0), (0.108, 0.215, 0), (0.09, 0.155, 0), (0.068, 0.125, 0)], 3), 0.022, 0.013, c, (0, 0, 1), n=2, liso=True)


@fino('garrafas', 0.38, 0.24, 0.33, onde='tampo', solido=None, familia='vila', variantes=3)
def garrafas(p, rng, i):
    for q, (x, z, s) in enumerate(((-0.12, -0.02, 1.08), (0.005, 0.05, 0.92), (0.125, -0.045, 1.0))):
        c, r, t = (('PineDark', 'Bone', 'WoodDark'), ('CharMouth', 'CharFur', 'AgedGold'), ('VerdigrisDark', 'MummyCloth', 'CrabShell'), ('BarkDark', 'BlossomYellow', 'WoodDark'), ('BossReserved05', 'Bone', 'AgedGold'))[(q + i * 2) % 5]
        forma = (q + i) % 3
        corpo = ([(0.036, 0), (0.042, 0.006), (0.042, 0.165), (0.036, 0.195), (0.017, 0.225), (0.0145, 0.27)], [(0.045, 0), (0.05, 0.008), (0.05, 0.12), (0.044, 0.15), (0.018, 0.185), (0.0145, 0.26)], [(0.034, 0), (0.04, 0.008), (0.045, 0.14), (0.04, 0.175), (0.02, 0.2), (0.0145, 0.265)])[forma]
        y1 = corpo[-1][1]
        p.torno([(a * s, b * s) for a, b in corpo + [(0.0185, y1 + 0.002), (0.0185, y1 + 0.013), (0.0125, y1 + 0.015), (0.0125, y1 + 0.03), (0.01, y1 + 0.032)]], lambda a, k, c=c, t=t: t if a > 7 else c, 18, (x, 0, z))
        r0 = corpo[2][0]
        y0 = corpo[2][1] * 0.32
        p.torno([(r0 * 1.004 * s if forma != 2 else 0.0428 * s, y0 * s), (r0 * 1.03 * s, (y0 + 0.004) * s), (r0 * 1.03 * s, corpo[2][1] * 0.85 * s), (r0 * 1.0 * s, corpo[2][1] * 0.88 * s)], r, 18, (x, 0, z), em='d')
        p.bloco(x - 0.018 * s, (y0 + 0.028) * s, z + (r0 * 1.03 - 0.004) * s, x + 0.018 * s, (y0 + 0.05) * s, z + (r0 * 1.03 + 0.0012) * s, t if t != 'WoodDark' else 'CrabShell', em='d')


@peca('pao', 0.42, 0.24, 0.16, onde='tampo', solido=None, variantes=2)
def pao(b, i):
    with fm.dentro(b, False) as p:
        borda = fm.redondo(0.4, 0.23, 0.045, 5)
        p.aneis([[(u * f, y, v * f) for u, v in borda] for f, y in ((0.975, 0), (1.0, 0.004), (1.0, 0.018), (0.975, 0.022))], 'PlankLight', (True, True), True)
        p.torno([(0.013, 0.0222), (0.011, 0.0235)], 'WoodDark', 12, (0.178, 0, 0.0))
        if i == 0:
            fm.paoDe(p, -0.045, 0.022, -0.012, 0.25, 0.145, 0.118, 4, cortes=4)
            for q in range(2):
                with p.frame(0.098 + q * 0.028, 0.022, 0.0 + q * 0.012, 8 + 6 * q, 0, -14 - 26 * q):
                    fatia = [(math.cos(math.radians(a)) * 0.058 * (1.05 if 20 < a < 160 else 1.0), 0.054 + math.sin(math.radians(a)) * 0.05) for a in range(-50, 231, 20)]
                    p.aneis([[(x, y * f + 0.054 * (1 - f), z * f) for z, y in fatia] for x, f in ((0, 0.95), (0.003, 1), (0.013, 1), (0.016, 0.95))], lambda a, k: 'LogLight', (True, True), True)
                    p.aneis([[(x, y * 0.88 + 0.0065, z * 0.88) for z, y in fatia] for x in (-0.0008, 0.0168)], 'DuneLight')
        else:
            fm.paoDe(p, -0.02, 0.022, -0.045, 0.34, 0.068, 0.06, 5, cortes=6)
            fm.paoDe(p, -0.03, 0.022, 0.04, 0.31, 0.066, 0.058, -4, 'LogLight', 5, base='BarkLight')
        with p.frame(0.03, 0.026, 0.098, 96):
            p.cano([(0, 0.004, -0.075), (0, 0.005, -0.02), (0, 0.004, 0.0)], [0.009, 0.0105, 0.008], 'BarkDark', 8, achata=0.7)
            p.aneis([[(u, y, z) for z, u in ((0.0, -0.008), (0.0, 0.009), (0.1, 0.011), (0.125, 0.004), (0.13, -0.006))] for y in (0.003, 0.0045)], 'SteelGrayLight')
        for q in range(9): p.bola((rng_(q, 0.16), 0.0235, 0.05 + rng_(q + 20, 0.045)), 0.0032, ('LogLight', 'DuneLight')[q % 2], 0)


@peca('queijo', 0.36, 0.3, 0.16, onde='tampo', solido=None)
def queijo(b):
    with fm.dentro(b, False) as p:
        p.torno([(0.142, 0), (0.148, 0.004), (0.148, 0.016), (0.143, 0.02)], 'PlankDark', 28, (-0.02, 0, 0))
        with p.frame(-0.02, 0, 0): p.torno([(0.128, 0.0202), (0.131, 0.0208)], 'WoodDark', 28, tampas=(False, False))
        fm.queijoDe(p, -0.03, 0.02, -0.005, 0.112, 0.092, giro=78)
        with p.frame(0.086, 0.02, 0.028, 58): fm.queijoDe(p, 0, 0, -0.05, 0.1, 0.09, falta=318, giro=180)
        with p.frame(0.075, 0.0245, -0.085, 118):
            p.cano([(0, 0.004, -0.06), (0, 0.005, -0.02), (0, 0.004, 0.0)], [0.007, 0.009, 0.006], 'BarkDark', 8, achata=0.7)
            p.aneis([[(u, y, z) for z, u in ((0.0, -0.006), (0.0, 0.007), (0.06, 0.012), (0.085, 0.006), (0.08, -0.002))] for y in (0.0025, 0.004)], 'SteelGrayLight')


@peca('pilha_livros', 0.32, 0.27, 0.3, onde='tampo', solido=None)
def pilhaLivros(b):
    y = 0
    for w, h, d, g, cor in ((0.29, 0.065, 0.21, 4, 'CastleBanner'), (0.26, 0.05, 0.19, -9, 'PineDark'), (0.25, 0.07, 0.18, 7, 'ClothNavy'), (0.2, 0.045, 0.15, -16, 'AgedGoldDark')):
        tomo(b.m, 0, y, 0, w, h, d, g, cor)
        y += h


@peca('livro_aberto', 0.46, 0.34, 0.06, onde='tampo', solido=None)
def livroAbertoMesa(b): livroAberto(b.m, 0, 0, -0.02, 0.45, 0.3)


@peca('folhas_papel', 0.44, 0.38, 0.02, onde='tampo', solido=None)
def folhasPapel(b):
    folhinha(b.m, -0.07, 0, -0.01, 0.21, 0.3, 9, 'MummyCloth', 0)
    folhinha(b.m, 0.09, 0.008, 0.0, 0.21, 0.3, -7, 'Paper', 6, 0.006, 0.004)


@peca('pergaminho', 0.42, 0.34, 0.05, onde='tampo', solido=None)
def pergaminho(b):
    k = b.m
    folhinha(k, 0, 0, 0, 0.3, 0.26, 0, 'MummyCloth', 5, 0.005, 0.002)
    for z in (-0.14, 0.14):
        k.torneia([(0.02, -0.15), (0.02, 0.15)], 'KhakiLight', 8, (0, 0.021, z), 'x')
        for l in (-1, 1): k.torneia([(0.01, 0), (0.017, 0.015), (0.017, 0.04), (0.008, 0.05)] if l > 0 else [(0.008, -0.05), (0.017, -0.04), (0.017, -0.015), (0.01, 0)], 'WoodDark', 7, (l * 0.15, 0.021, z), 'x')
    k.torneia([(0.024, 0.006), (0.026, 0.012), (0.018, 0.016)], 'CastleBanner', 8, (0.08, 0, 0.07))


@peca('tinteiro', 0.2, 0.16, 0.3, onde='tampo', solido=None)
def tinteiro(b):
    k = b.m
    cx(k, 0, 0, 0, 0.18, 0.018, 0.12, 'WoodDark')
    k.torneia([(0.036, 0.018), (0.042, 0.03), (0.036, 0.065), (0.018, 0.075), (0.022, 0.088), (0.016, 0.088)], 'ClothNavy', 9, (-0.03, 0, 0))
    k.path([(-0.03, 0.07, 0), (0.0, 0.17, 0.0), (0.05, 0.285, 0)], [0.003, 0.004, 0.002], 4, 'EyeWhite')
    k.hull([(-0.016, 0.13, 0), (0.0, 0.2, 0.004), (0.0, 0.2, -0.004), (0.02, 0.29, 0), (0.062, 0.3, 0), (0.055, 0.22, 0), (0.018, 0.14, 0)], 'EyeWhite')
    k.torneia([(0.022, 0.018), (0.024, 0.03), (0.02, 0.04)], 'KhakiLight', 8, (0.055, 0, 0.02))


@peca('caveira', 0.22, 0.3, 0.26, onde='tampo', solido=None)
def caveiraMesa(b): caveira(b.m, 0, 0, 0, 1.3)


@fino('potes', 0.46, 0.28, 0.27, onde='tampo', solido=None, familia='vila', variantes=2)
def potes(p, rng, i):
    for q, (x, z, r, h) in enumerate(((-0.14, -0.02, 0.085, 0.262), (0.035, 0.045, 0.07, 0.195), (0.165, -0.035, 0.058, 0.155))):
        c, d = ((('Clay', 'Bone'), ('BossReserved05', 'EyeWhite'), ('CharFur', 'CrabShell')), (('EyeWhite', 'BossReserved07'), ('EyeWhite', 'BossReserved07'), ('EyeWhite', 'BossReserved07')))[i][q]
        p.torno([(r * 0.72, 0), (r * 0.78, 0.005), (r * 0.94, h * 0.18), (r, h * 0.42), (r * 0.985, h * 0.5), (r * 0.9, h * 0.66), (r * 0.7, h * 0.78), (r * 0.68, h * 0.82), (r * 0.76, h * 0.835)], lambda a, k, c=c, d=d: d if a in (3,) or a == 0 else c, 20, (x, 0, z))
        if (q + i) % 2 == 0:
            p.torno([(r * 0.8, h * 0.83), (r * 0.82, h * 0.85), (r * 0.74, h * 0.89), (r * 0.3, h * 0.93), (r * 0.12, h * 0.94), (r * 0.2, h * 0.965), (r * 0.17, h * 0.99), (0.002, h)], lambda a, k, c=c, d=d: d if a > 3 else c, 20, (x, 0, z))
        else:
            n = 20
            p.aneis([[(x + math.cos(math.tau * k / n) * r * f * (1 + g * (-1) ** k), h * y, z + math.sin(math.tau * k / n) * r * f * (1 + g * (-1) ** k)) for k in range(n)] for f, y, g in ((0.98, 0.72, 0.06), (0.76, 0.8, 0.02), (0.8, 0.84, 0.0), (0.72, 0.885, 0.0), (0.3, 0.9, 0.0))], 'MummyCloth')
            p.torno([(r * 0.77, h * 0.785), (r * 0.8, h * 0.8), (r * 0.77, h * 0.815)], 'WoodDark', 16, (x, 0, z), em='d')


@peca('vasilha', 0.34, 0.34, 0.16, onde='tampo', solido=None, variantes=2)
def vasilha(b, i):
    with fm.dentro(b, False) as p:
        if i == 0: p.torno([(0.06, 0), (0.066, 0.006), (0.066, 0.014), (0.1, 0.028), (0.142, 0.068), (0.162, 0.108), (0.166, 0.113), (0.161, 0.118), (0.153, 0.112), (0.13, 0.07), (0.08, 0.036), (0.02, 0.03)], lambda a, k: 'BarkLight' if a in (5, 6) else 'WoodDark' if a > 6 else 'PlankDark', 24)
        else: p.torno([(0.06, 0), (0.066, 0.006), (0.064, 0.014), (0.1, 0.028), (0.142, 0.068), (0.162, 0.108), (0.166, 0.113), (0.161, 0.118), (0.153, 0.112), (0.13, 0.07), (0.08, 0.036), (0.02, 0.03)], lambda a, k: 'SlimeDark' if a == 4 and k % 3 else 'EyeWhite', 24)
        lista = (('maca', 'laranja', 'limao', 'maca', 'goiaba', 'laranja', 'maca', 'limao'), ('manga', 'laranja', 'maca', 'laranja', 'manga', 'limao', 'laranja', 'maca'))[i]
        for q, n in enumerate(lista):
            a, r = q * 2.39996, 0.037 * math.sqrt(q)
            fm.fruta(p, math.cos(a) * r, (0.116 if q < 1 else 0.098 if q < 4 else 0.094) + 0.1 * r * r, math.sin(a) * r, n, {'limao': 0.034}.get(n, 0.04), q * 60, tomba=(q * 37) % 60 - 30, seed=q + 1 + 3 * (q == 0), lados=8)


@peca('martelo_ferreiro', 0.42, 0.18, 0.08, onde='tampo', solido=None)
def marteloFerreiro(b):
    k = b.m
    k.quina(0.09, 0, -0.08, 0.17, 0.075, 0.07, 'MetalLight', ch=0.012)
    k.rings([[(-0.2, 0.024 + math.sin(t) * 0.016, math.cos(t) * 0.02) for t in [math.tau * i / 6 for i in range(6)]], [(0.2, 0.038 + math.sin(t) * 0.016, math.cos(t) * 0.017) for t in [math.tau * i / 6 for i in range(6)]]], 'PlankLight')


@peca('lampiao', 0.24, 0.24, 0.44, onde='tampo', solido=None)
def lampiao(b):
    lanterna(b, 0, 1.12)
    b.m.argola((0, 0.38, 0), 0.05, 0.008, ferro, 10, 'z', 4)


@peca('moedas', 0.28, 0.24, 0.08, onde='tampo', solido=None)
def moedas(b):
    k = b.m
    for x, z, n in ((-0.07, -0.04, 6), (-0.02, 0.05, 4), (0.05, -0.05, 3)):
        for i in range(n): k.torneia([(0.026, i * 0.011), (0.026, i * 0.011 + 0.0095)], ('Gold', 'AgedGold')[i % 2], 8, (x + 0.003 * (i % 2), 0, z), liso=False, tampas=(False, True))
    for x, z in ((0.09, 0.03), (0.05, 0.08), (-0.1, 0.05), (0.11, -0.02), (0.03, 0.01)): k.torneia([(0.026, 0), (0.026, 0.0095)], 'Gold', 8, (x, 0, z), liso=False, tampas=(False, True))


@peca('banco_jardim', 1.9, 0.68, 0.96, frente=0.4)
def bancoJardim(b):
    k = b.m
    for x in (-0.75, 0.75):
        k.quina(x - 0.09, 0, -0.28, x + 0.09, 0.08, 0.3, 'CastleStoneDark')
        k.quina(x - 0.07, 0.08, -0.2, x + 0.07, 0.4, 0.24, 'CastleStone')
        k.viga((x, 0.36, -0.2), (x, 0.95, -0.29), 0.07, 0.07, 'WoodDark')
    for i in range(3): k.quina(-0.95, 0.4, -0.18 + 0.165 * i, 0.95, 0.455, -0.03 + 0.165 * i, medias[i])
    for y in (0.57, 0.77): k.viga((-0.95, y + 0.07, -0.185 - (y - 0.4) * 0.15), (0.95, y + 0.07, -0.185 - (y - 0.4) * 0.15), 0.04, 0.14, 'PlankDark')


@peca('placa_madeira', 1.1, 0.24, 1.9, solido=[(-0.12, 0, -0.1, 0.12, 1.9, 0.1)])
def placaMadeira(b):
    k = b.m
    k.quina(-0.055, 0, -0.055, 0.055, 1.84, 0.055, 'WoodDark')
    k.torneia([(0.09, 1.835), (0.01, 1.9)], 'BarkDark', 4)
    for i in range(4): rocha(k, math.cos(i * 1.6) * 0.07, math.sin(i * 1.6) * 0.06, 0.055, 'CastleStoneDark', i)
    for y, l, cor in ((1.42, 1, 'PlankDark'), (1.12, -1, 'PlankLight')):
        with k.frame(0, y, 0.055, 0, 0, l * 2):
            k.chapa([(-l * 0.32, 0), (l * 0.38, 0), (l * 0.5, 0.1), (l * 0.38, 0.2), (-l * 0.32, 0.2)], 0, 0.035, cor, 'WoodDark', 0.008)
            for x in (-0.03, 0.03): k.cravo(x, 0.1, 0.035, 0.012, 0.006)
            k.chapa([(l * 0.12, 0.085), (l * 0.3, 0.085), (l * 0.3, 0.06), (l * 0.38, 0.1), (l * 0.3, 0.14), (l * 0.3, 0.115), (l * 0.12, 0.115)], 0.034, 0.039, 'BarkDark')


@peca('canteiro', 1.8, 0.7, 0.9, variantes=3)
def canteiro(b, i):
    with fm.dentro(b, False) as p:
        for s in (-1, 1):
            for q in range(3): fm.chanfrado(p, -0.86, 0.012 + q * 0.112, s * 0.315 - 0.022, 0.86, 0.118 + q * 0.112, s * 0.315 + 0.022, ('PlankDark', 'WoodLight', 'PlankDark')[(q + (s > 0)) % 3], 0.007)
            for q in range(3): fm.chanfrado(p, s * 0.862 - 0.02, 0.012 + q * 0.112, -0.293, s * 0.862 + 0.02, 0.118 + q * 0.112, 0.293, ('WoodLight', 'PlankDark', 'PlankDark')[q], 0.007)
            for t in (-1, 1): fm.chanfrado(p, s * 0.862 - 0.036, 0, t * 0.312 - 0.036, s * 0.862 + 0.036, 0.4, t * 0.312 + 0.036, 'WoodDark', 0.012)
            for x in (-0.3, 0.3): p.bloco(x - 0.03, 0.02, s * 0.342 - 0.008, x + 0.03, 0.34, s * 0.342 + 0.006, 'WoodDark')
        n = 9
        fm.manta(p, [[(-0.842 + 1.684 * k / n, 0.27 + (0.035 + 0.012 * ruido(k * 1.7, j)) * (0 < j < 4 and 0 < k < n), z) for k in range(n + 1)] for j, z in enumerate((-0.293, -0.15, 0, 0.15, 0.293))], 'Soil')
        alta, meio, cor = (('lavanda', 'margarida', 0), ('rosa', 'geranio', 1), ('tulipa', 'margarida', 1))[i]
        for q in range(4): fm.florDe(p, -0.6 + q * 0.4, 0.29, -0.06, alta, cor * 0 + q, (1.18, 1.05, 1.1)[i], q + 3 * i, q * 77, 'k')
        for q in range(5): fm.florDe(p, -0.68 + q * 0.34, 0.28, 0.125, meio, q % 3, 0.76, 9 + q, q * 60, 'k', 2)
        for q in range(9): fm.forracao(p, -0.72 + q * 0.18, 0.285, (-0.2, 0.02, 0.21)[q % 3], 0.13, ('LeafMid', 'FernGreen', 'LeafLight'), semente=q, em='k', n=5)


def cercaCorpo(k, w):
    for y in (0.35, 0.75): k.quina(-w / 2, y, -0.03, w / 2, y + 0.11, 0.02, 'PlankDark')
    n = round(w / 0.25)
    for i in range(n):
        x = -w / 2 + w * (i + 0.5) / n
        h = 1.02 + 0.04 * ((i * 7) % 3 - 1)
        k.chapa([(x - 0.065, 0.1), (x + 0.065, 0.1), (x + 0.065, h - 0.07), (x, h), (x - 0.065, h - 0.07)], 0.02, 0.05, medias[i % 2])


@peca('cerca', 2.0, 0.16, 1.16)
def cerca(b):
    k = b.m
    k.quina(-1.0, 0, -0.08, -0.88, 1.12, 0.04, 'WoodDark')
    k.torneia([(0.085, 1.118), (0.01, 1.16)], 'WoodDark', 4, (-0.94, 0, -0.02))
    with k.frame(0.06, 0, 0): cercaCorpo(k, 1.88)


@peca('cerca_poste', 0.16, 0.16, 1.18)
def cercaPoste(b):
    b.m.quina(-0.06, 0, -0.06, 0.06, 1.12, 0.06, 'WoodDark')
    b.m.torneia([(0.085, 1.118), (0.01, 1.16)], 'WoodDark', 4)


@peca('portao_cerca', 1.6, 0.26, 1.3, solido=[(-0.8, 0, -0.08, 0.8, 1.2, 0.08)])
def portaoCerca(b):
    k = b.m
    for x in (-0.72, 0.72):
        k.quina(x - 0.075, 0, -0.09, x + 0.075, 1.24, 0.06, 'WoodDark')
        k.torneia([(0.106, 1.238), (0.01, 1.3)], 'BarkDark', 4, (x, 0, -0.015))
    cercaCorpo(k, 1.24)
    k.viga((-0.58, 0.44, -0.05), (0.58, 0.8, -0.05), 0.09, 0.03, 'PlankDark')
    for y in (0.4, 0.8): k.quina(-0.7, y - 0.025, 0.05, -0.35, y + 0.025, 0.062, ferro, '', None, 0)
    k.argola((0.52, 0.72, 0.062), 0.05, 0.01, ferro, 10, 'z', 4)


@peca('varal', 3.0, 0.5, 2.0, solido=[(-1.5, 0, -0.08, -1.34, 2.0, 0.08), (1.34, 0, -0.08, 1.5, 2.0, 0.08)])
def varal(b):
    k = b.m
    for x in (-1.42, 1.42):
        k.quina(x - 0.045, 0, -0.045, x + 0.045, 2.0, 0.045, 'WoodDark')
        cx(k, x, 1.86, 0, 0.07, 0.07, 0.46, 'WoodDark')
        k.quina(x - 0.06, 0, -0.24, x + 0.06, 0.07, 0.24, 'BarkDark')
    curva = lambda x: 1.9 - 0.1 * (1 - (x / 1.42) ** 2)
    k.path([(-1.42 + 0.284 * i, curva(-1.42 + 0.284 * i), 0) for i in range(11)], 0.009, 5, 'Rope')
    for x, w, h, cor in ((-0.88, 0.62, 0.95, 'ClothWhite'), (0.02, 0.5, 0.62, 'CastleRoof'), (0.8, 0.72, 0.85, 'PlasterCream')):
        topo = curva(x) + 0.012
        cortina(k, x - w / 2, x + w / 2, topo - h, topo, 0.012, 0.022, 2, cor, 0.018, n=10)
        for l in (-0.42, 0.42): cx(k, x + l * w, curva(x + l * w) - 0.05, 0.0, 0.025, 0.09, 0.07, 'PlankLight', ch=0)


def cascoBarco(k, w, d, h, cor='PlankDark', dentro='WoodLight', borda='WoodDark'):
    n = 9
    def secao(t, s, dy):
        q = 1 - abs(t) ** 2.6
        larg = max(0.02, w / 2 * (q ** 0.6 if t > 0 else (0.62 + 0.38 * q ** 0.7))) * s
        fundo = 0.0 + h * 0.55 * max(0, t) ** 3 + h * 0.1 * max(0, -t) ** 2
        topo = h * (0.8 + 0.2 * t * t)
        z = t * d / 2 * (1 if s == 1 else 0.965)
        return [(larg, topo, z), (larg * 0.86, topo * 0.45 + fundo * 0.55, z), (larg * 0.42, fundo + dy, z), (-larg * 0.42, fundo + dy, z), (-larg * 0.86, topo * 0.45 + fundo * 0.55, z), (-larg, topo, z)]
    ts = [-1 + 2 * i / (n - 1) for i in range(n)]
    fora = [secao(t, 1, 0) for t in ts]
    den = [secao(t, 0.9, 0.05) for t in ts]
    for i in range(n - 1):
        for j in range(5):
            k.pol([fora[i][j], fora[i + 1][j], fora[i + 1][j + 1], fora[i][j + 1]], (cor, 'RoofShingle')[j % 2])
            k.pol([den[i][j + 1], den[i + 1][j + 1], den[i + 1][j], den[i][j]], dentro)
        for l, j in ((1, 0), (-1, 5)):
            a, c = Vector(fora[i][j]) + Vector((l * 0.012, 0.0, 0)), Vector(fora[i + 1][j]) + Vector((l * 0.012, 0.0, 0))
            e, f = Vector(den[i][j]) - Vector((l * 0.012, 0, 0)), Vector(den[i + 1][j]) - Vector((l * 0.012, 0, 0))
            up = Vector((0, 0.035, 0))
            k.rings([[a - up, e - up, e + up * 0.4, a + up * 0.4], [c - up, f - up, f + up * 0.4, c + up * 0.4]], borda)
    k.pol(fora[0], cor)
    k.pol(den[0][::-1], dentro)
    k.quina(-w * 0.32, h - 0.035, -d / 2 - 0.012, w * 0.32, h + 0.014, -d / 2 * 0.955, borda)
    return secao


@peca('barco_pequeno', 1.44, 3.7, 0.86)
def barcoPequeno(b):
    k = b.m
    cascoBarco(k, 1.36, 3.5, 0.62)
    k.quina(-0.035, 0.0, -1.7, 0.035, 0.05, 1.0, 'WoodDark')
    k.path([(0, 0.036, 0.95), (0, 0.16, 1.45), (0, 0.45, 1.73), (0, 0.84, 1.78)], [0.035, 0.04, 0.045, 0.045], 4, 'WoodDark')
    for z, w in ((-1.15, 1.02), (-0.2, 1.16), (0.75, 1.04)): k.quina(-w / 2, 0.36, z - 0.13, w / 2, 0.41, z + 0.13, 'PlankLight')
    for l in (-1, 1):
        k.torneia([(0.018, 0.5), (0.018, 0.62)], ferro, 6, (l * 0.62, 0, 0.12))
        k.viga((l * 0.3, 0.44, -1.2), (l * 0.32, 0.45, 0.6), 0.04, 0.04, 'LogLight', 0)
        k.quina(l * 0.32 - 0.07, 0.44, 0.6, l * 0.32 + 0.07, 0.465, 1.05, 'LogLight')


@peca('barco_virado', 1.5, 3.6, 0.8)
def barcoVirado(b):
    k = b.m
    for z in (-0.95, 0.85): k.quina(-0.7, 0, z - 0.08, 0.7, 0.14, z + 0.08, 'BarkDark')
    with k.frame(0, 0.77, 0, 0, 0, 180):
        cascoBarco(k, 1.36, 3.5, 0.62, 'PlankDark', 'WoodDark')
        k.quina(-0.035, -0.025, -1.7, 0.035, 0.03, 1.0, 'WoodDark')
        k.quina(0.1, 0.0, -0.6, 0.27, -0.018, 0.1, 'PlankLight', '', None, 0)


@peca('rede_pesca', 2.2, 0.5, 1.75, solido=[(-1.1, 0, -0.2, 1.1, 1.75, 0.2)])
def redePesca(b):
    k = b.m
    for x in (-1.0, 1.0):
        k.quina(x - 0.045, 0, -0.045, x + 0.045, 1.72, 0.045, 'WoodDark')
        k.quina(x - 0.05, 0, -0.25, x + 0.05, 0.08, 0.25, 'BarkDark')
    k.tube((-1.08, 1.66, 0), (1.08, 1.66, 0), 0.03, sides=8, color='PlankDark')
    p = lambda u, v: (-0.9 + 1.8 * u, 1.64 - (1.3 + 0.12 * math.sin(u * 9)) * v - 0.12 * math.sin(math.pi * u) * v, 0.05 + 0.11 * math.sin(u * 13) * v)
    n, m = 9, 6
    for i in range(n):
        for j in range(m):
            u = (i + (0.5 if j % 2 else 0)) / n
            for w in (u + 0.5 / n, u - 0.5 / n):
                if 0 <= w <= 1: k.viga(p(u, j / m), p(w, (j + 1) / m), 0.014, 0.01, 'Rope', 0)
    k.path([p(i / 12, 1.0) for i in range(13)], 0.014, 4, 'Rope')
    for i in range(5): k.blob(p(0.1 + 0.2 * i, 1.0), 0.05, ('LogEnd', 'CastleBanner')[i % 2], 0)


@peca('cais_poste', 0.44, 0.44, 1.3)
def caisPoste(b):
    k = b.m
    k.torneia([(0.15, 0), (0.15, 1.22), (0.12, 1.27)], lambda i, _: 'WoodDark' if i == 0 else 'PlankDark', 9)
    k.torneia([(0.156, 0.0), (0.158, 0.3), (0.152, 0.34)], 'CavernMossDark', 9, tampas=(False, False))
    for i in range(3): k.argola((0, 0.86 + i * 0.05, 0), 0.165, 0.026, 'Rope', 12, 'y', 5)
    k.path([(0.17, 0.86, 0.02), (0.2, 0.7, 0.04), (0.19, 0.5, 0.03)], 0.02, 5, 'Rope')
    k.torneia([(0.155, 1.1), (0.16, 1.14), (0.155, 1.18)], ferro, 9, tampas=(False, False))


@peca('escora_mina', 2.7, 0.5, 2.75, solido=[(-1.33, 0, -0.14, -1.07, 2.75, 0.14), (1.07, 0, -0.14, 1.33, 2.75, 0.14), (-1.35, 2.4, -0.14, 1.35, 2.75, 0.14)])
def escoraMina(b):
    k = b.m
    for l in (-1, 1):
        k.quina(l * 1.2 - 0.12, 0, -0.12, l * 1.2 + 0.12, 2.45, 0.12, 'WoodDark')
        k.viga((l * 1.14, 1.9, 0), (l * 0.6, 2.47, 0), 0.13, 0.13, 'PlankDark')
        k.quina(l * 1.2 - 0.16, 0, -0.24, l * 1.2 + 0.16, 0.1, 0.24, 'BarkDark')
        for y in (0.6, 2.2): cx(k, l * 1.2, y, 0, 0.262, 0.07, 0.262, ferro, ch=0)
    k.quina(-1.35, 2.44, -0.14, 1.35, 2.72, 0.14, 'BarkDark')
    for x in (-0.95, 0.95):
        cx(k, x, 2.425, 0, 0.09, 0.31, 0.3, ferro, ch=0)


@peca('vagonete', 1.1, 1.6, 1.2)
def vagonete(b):
    k = b.m
    for x in (-0.36, 0.36):
        for z in (-0.42, 0.42):
            k.torneia([(0.2, -0.035), (0.2, 0.0), (0.165, 0.002), (0.165, 0.04), (0.05, 0.045), (0.04, 0.07)] if x > 0 else [(0.04, -0.07), (0.05, -0.045), (0.165, -0.04), (0.165, -0.002), (0.2, 0.0), (0.2, 0.035)], ferro, 14, (x, 0.2, z), 'x')
        k.quina(x * 0.72 - 0.05, 0.26, -0.74, x * 0.72 + 0.05, 0.38, 0.74, 'WoodDark')
    for z in (-0.42, 0.42): k.tube((-0.37, 0.2, z), (0.37, 0.2, z), 0.03, sides=6, color=ferro)
    for z in (-0.72, 0.72): k.quina(-0.4, 0.25, z - 0.05, 0.4, 0.39, z + 0.05, 'BarkDark')
    q = lambda w, d, y: [(-w, y, d), (w, y, d), (w, y, -d), (-w, y, -d)]
    k.rings([q(0.34, 0.5, 0.38), q(0.5, 0.72, 0.98), q(0.45, 0.67, 0.98), q(0.33, 0.5, 0.6)], lambda i, _: 'PlankDark' if i == 0 else 'WoodDark')
    for y, w, d in ((0.38, 0.35, 0.51), (0.9, 0.49, 0.71)): k.rings([q(w, d, y), q(w + 0.022, d + 0.026, y + 0.09), q(w - 0.03, d - 0.03, y + 0.09)], ferro, (False, False))
    for l in (-1, 1):
        for z in (-0.2, 0.2):
            k.viga((l * 0.355, 0.4, z), (l * 0.5, 0.95, z * 1.3), 0.05, 0.02, ferro, 0)
    rng = random.Random(7)
    for i in range(13):
        x, z = -0.3 + 0.2 * (i % 4), -0.48 + 0.3 * (i // 4)
        k.blob((x, 0.93 + rng.random() * 0.07, z), rng.uniform(0.13, 0.17), ('CavernRockLight', 'CavernRock', 'SlateRock')[i % 3], 0, 0.15, i)
    for x, z, g in ((-0.1, 0.1, 30), (0.16, -0.25, 200)): cristal(b, x, z, 0.24, 0.05, 18, g, 'LumeCyan', 0.96)


@peca('trilho_reto', 1.2, 2.0, 0.14, solido=None)
def trilhoReto(b):
    k = b.m
    for i in range(4): k.quina(-0.6 + 0.02 * (i % 2), 0, -0.84 + 0.5 * i, 0.6 - 0.02 * ((i + 1) % 2), 0.06, -0.66 + 0.5 * i, ('WoodDark', 'BarkDark')[i % 2], 'b')
    for x in (-0.36, 0.36):
        k.quina(x - 0.045, 0.058, -1.0, x + 0.045, 0.075, 1.0, ferro, '', None, 0)
        k.quina(x - 0.022, 0.075, -1.0, x + 0.022, 0.135, 1.0, 'MetalLight', 'b', None, 0)
        for i in range(4):
            for l in (-1, 1): cx(k, x + l * 0.058, 0.055, -0.75 + 0.5 * i, 0.03, 0.03, 0.05, 'Rust', ch=0)


@peca('entulho_a', 1.7, 1.4, 0.72)
def entulhoA(b):
    k = b.m
    rng = random.Random(11)
    for i, (x, z, r) in enumerate(((0, 0, 0.5), (0.45, 0.15, 0.32), (-0.45, 0.1, 0.36), (0.1, 0.4, 0.27), (-0.15, -0.4, 0.28), (0.4, -0.3, 0.25))): rocha(k, x, z, r, ('Gravel', 'StoneDust', 'CastleStoneDark')[i % 3], i, 0.62)
    for i, (x, y, z, g, p) in enumerate(((0.05, 0.42, 0.1, 20, 18), (-0.42, 0.3, 0.3, 60, 24), (0.5, 0.26, 0.38, -30, 16), (-0.1, 0.26, 0.52, 10, 30), (0.3, 0.34, -0.2, 80, -12))): k.box((x, y, z), (0.36, 0.17, 0.2), ('CastleStone', 'StoneBlock', 'CastleStoneLight')[i % 3], (g, p, 8), 0.02)
    k.viga((-0.74, 0.08, -0.3), (0.45, 0.62, -0.05), 0.11, 0.11, 'WoodDark')


@peca('entulho_b', 1.2, 1.0, 0.42)
def entulhoB(b):
    k = b.m
    for i, (x, z, r) in enumerate(((0, 0, 0.32), (0.32, 0.12, 0.22), (-0.32, 0.05, 0.23), (0.05, 0.28, 0.18), (-0.1, -0.28, 0.17), (0.42, -0.22, 0.12), (-0.46, 0.3, 0.09), (0.36, 0.38, 0.08))): rocha(k, x, z, r, ('StoneDust', 'CastleStoneDark', 'CastleStone')[i % 3], i + 5, 0.6)
    for i, (x, y, z, g, p) in enumerate(((0.08, 0.27, 0.06, 35, 14), (-0.3, 0.15, 0.27, -20, 22))): k.box((x, y, z), (0.32, 0.16, 0.18), ('CastleStoneLight', 'StoneBlock')[i], (g, p, 6), 0.02)


def pedraSolta(k, r, alto, semente, cores=('CavernRockLight', 'CavernRock')):
    rocha(k, 0, 0, r, lambda d: cores[0] if d.y > 0.45 else cores[1], semente, alto)


@peca('pedra_a', 1.3, 1.2, 0.95)
def pedraA(b):
    pedraSolta(b.m, 0.58, 1.05, 3)
    rocha(b.m, 0.42, 0.28, 0.2, 'CavernRock', 8)


@peca('pedra_b', 0.92, 0.96, 0.45)
def pedraB(b): pedraSolta(b.m, 0.42, 0.7, 5)


@peca('pedra_c', 1.1, 0.9, 0.32, solido=[(-0.4, 0, -0.3, 0.35, 0.3, 0.25)])
def pedraC(b):
    for i, (x, z, r) in enumerate(((-0.18, -0.04, 0.27), (0.24, 0.08, 0.2), (0.0, 0.28, 0.13), (0.42, -0.18, 0.1))): rocha(b.m, x, z, r, ('CavernRockLight', 'CavernRock')[i % 2], i + 20)


def coluna(k, h, quebra, r=0.32):
    k.quina(-0.46, 0, -0.46, 0.46, 0.18, 0.46, 'CastleStone')
    k.torneia([(0.43, 0.18), (0.44, 0.24), (0.36, 0.3), (0.35, 0.34)], 'CastleStoneLight', 12)
    n = 16
    anel = lambda y, f: [(math.cos(math.tau * i / n) * r * f * (1 if i % 2 else 0.86), y(i) if callable(y) else y, math.sin(math.tau * i / n) * r * f * (1 if i % 2 else 0.86)) for i in range(n)]
    alto = lambda i: h + quebra * math.sin(math.tau * i / n + 0.8) + 0.07 * ((i * 5) % 3 - 1)
    k.rings([anel(0.34, 1), anel(alto, 0.95)], 'CastleStoneLight', (True, False), False)
    topo, meio = anel(alto, 0.95), (0.02, h + 0.05, -0.03)
    for i in range(n): k.tri(topo[(i + 1) % n], topo[i], meio, 'StoneDust')


@peca('coluna_quebrada_a', 0.96, 0.96, 2.3)
def colunaQuebradaA(b): coluna(b.m, 1.95, 0.25)


@peca('coluna_quebrada_b', 2.3, 1.1, 0.96)
def colunaQuebradaB(b):
    k = b.m
    with k.frame(-0.67, 0, 0): coluna(k, 0.78, 0.1)
    n = 16
    with k.frame(0.03, 0.315, 0.02, 12):
        aneis = [[(x + (0.05 * ((i * 5) % 3 - 1) if x > 1 else 0), math.cos(math.tau * i / n) * 0.32 * (1 if i % 2 else 0.86), math.sin(math.tau * i / n) * 0.32 * (1 if i % 2 else 0.86)) for i in range(n)] for x in (0.0, 1.02)]
        k.rings(aneis, 'CastleStoneLight', smooth=False)


def menir(k, w, d, h, semente, entorta=0.1, cor=('CastleStoneDark', 'SlateRock', 'CavernRockLight')):
    rng = random.Random(semente)
    n = 7
    fora = [(math.tau * i / n + rng.uniform(-0.12, 0.12), rng.uniform(0.86, 1.0)) for i in range(n)]
    linhas = []
    for t, s in ((0, 0.96), (0.3, 1.0), (0.68, 0.86), (0.93, 0.66), (1.0, 0.34)): linhas.append([(math.cos(a) * q * w / 2 * s + entorta * t * t, h * t - w * 0.13 * (0.5 + 0.5 * math.cos(a + semente)) * t ** 4 * s, math.sin(a) * q * d / 2 * s) for a, q in fora])
    k.rings(linhas, lambda i, q: cor[(i + q * 2) % 3 if (i + q) % 4 == 0 else 0], smooth=False)
    for i in range(3): rocha(k, math.cos(i * 2.2 + semente) * w * 0.4, math.sin(i * 2.2 + semente) * d * 0.4, 0.13, 'CavernMoss' if i == 0 else 'CavernRock', i + semente, 0.7)


@peca('menir_a', 1.14, 0.8, 2.7)
def menirA(b):
    menir(b.m, 1.05, 0.7, 2.68, 1)
    with b.frame(0.03, 1.35, 0.2, 0, -4):
        b.mg.chapa([(-0.03, -0.32), (0.03, -0.32), (0.03, 0.32), (-0.03, 0.32)], 0, 0.12, 'LumeCyan')
        for l in (-1, 1): b.mg.chapa([(l * 0.03, 0.02), (l * 0.17, 0.18), (l * 0.17, 0.26), (l * 0.03, 0.1)], 0, 0.115, 'LumeCyan')


@peca('menir_b', 1.0, 0.76, 1.8)
def menirB(b): menir(b.m, 0.86, 0.6, 1.76, 4, -0.08)


@peca('menir_c', 1.24, 0.92, 3.5)
def menirC(b): menir(b.m, 1.25, 0.8, 3.45, 9, 0.12)


@peca('fogueira', 1.5, 1.5, 0.6, solido=[(-0.4, 0, -0.4, 0.4, 0.2, 0.4)])
def fogueira(b):
    k, rng = b.m, random.Random(4)
    k.torneia([(0.56, 0.0), (0.5, 0.035), (0.2, 0.06)], 'Soot', 14, liso=False)
    for i in range(11):
        a, r = math.tau * i / 11 + rng.uniform(-0.06, 0.06), rng.uniform(0.11, 0.145)
        k.blob((math.cos(a) * 0.6, 0.085, math.sin(a) * 0.6), (r, r * 0.68, r * 0.85), ('CastleStoneDark', 'StoneBlock', 'RockMid')[i % 3], 0, 0.12, i)
    for i in range(6):
        a = math.tau * i / 6 + 0.3
        c, s = math.cos(a), math.sin(a)
        k.tube((c * 0.42, 0.06, s * 0.42), (-c * 0.05 + s * 0.05, 0.5, -s * 0.05 - c * 0.05), 0.062, 0.045, 7, ('BarkDark', 'WoodDark', 'TreantBark')[i % 3])
    for i in range(3):
        a = math.tau * i / 3 + 0.8
        c, s = math.cos(a), math.sin(a)
        k.tube((c * 0.46, 0.1, s * 0.46), (-c * 0.4, 0.13, -s * 0.4), 0.07, 0.06, 7, 'BarkDark')
    for i in range(16):
        a, r = i * 2.4, 0.085 * math.sqrt(i)
        (b.mg if i % 3 else k).blob((math.cos(a) * r, 0.085, math.sin(a) * r), 0.06, ('Soot', 'Ember', 'Fire')[i % 3], 0, 0.2, i)
