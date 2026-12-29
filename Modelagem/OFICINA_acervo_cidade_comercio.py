from OFICINA_mer_base import *
import OFICINA_mer_base as base
import OFICINA_acervo_cidade_jukebox
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_ferragem import refaz, antenaEspinha
from OFICINA_acervo_cidade_kit import Enxuta, sem_avesso
import OFICINA_acervo_forma as fm


def caranguejo(p, x, y, z, giro=0, s=1.0, cor='CrabRed', escuro='CrabShell'):
    with p.frame(x, y, z, giro, 0, 0, s):
        fm.pele(p, [((0, 0.0, u * 0.055), w * 0.085, h * 0.032, h * 0.024) for u, w, h in ((-1.0, 0.35, 0.4), (-0.75, 0.75, 0.8), (-0.2, 1.0, 1.0), (0.35, 1.02, 0.95), (0.8, 0.75, 0.7), (1.0, 0.5, 0.4))], lambda a, k: 'PlasterPeach' if 7 <= k <= 10 else cor if k % 3 else escuro, 12)
        for t in (-1, 1):
            for q in range(4):
                g = math.radians(20 - 26 * q)
                a, c = Vector((t * math.cos(g), 0, math.sin(g))), Vector((t * 0.075, -0.004, 0.03 - 0.026 * q))
                p.cano([c, c + a * 0.05 + Vector((0, 0.03, 0)), c + a * 0.09 + Vector((0, -0.004, 0)), c + a * 0.105 + Vector((0, -0.036, 0))], [0.011, 0.01, 0.007, 0.002], escuro if q % 2 else cor, 5)
            p.cano([(t * 0.065, 0, 0.04), (t * 0.115, 0.012, 0.075), (t * 0.095, 0.014, 0.105)], [0.012, 0.012, 0.014], cor, 6)
            fm.pele(p, [((t * 0.092, 0.014, 0.1), 0.012, 0.012), ((t * 0.078, 0.014, 0.125), 0.023, 0.017), ((t * 0.055, 0.014, 0.148), 0.013, 0.01), ((t * 0.03, 0.014, 0.156), 0.002, 0.002)], cor, 8)
            p.cano([(t * 0.09, 0.014, 0.13), (t * 0.068, 0.014, 0.16), (t * 0.035, 0.014, 0.166)], [0.009, 0.007, 0.002], escuro, 6)
            p.cano([(t * 0.022, 0.01, 0.05), (t * 0.024, 0.032, 0.056)], 0.004, cor, 5)
            p.bola((t * 0.024, 0.036, 0.057), 0.0075, 'EyeBlack', 0)


def camarao(p, s=1.0):
    pts = [(0.055, 0.0), (0.035, 0.018), (0.005, 0.02), (-0.022, 0.006), (-0.034, -0.018), (-0.026, -0.04)]
    p.cano([(x * s, 0, z * s) for x, z in pts], [0.006 * s, 0.015 * s, 0.0165 * s, 0.014 * s, 0.01 * s, 0.006 * s], lambda a, k: ('BruteLight', 'PlasterPeach')[a % 2], 7)
    for g in (150, 190, 230): fm.folhaViva(p, (-0.026 * s, 0, -0.038 * s), g, 0.026 * s, 0.013 * s, 'JumpOrange', sobe=0.2, cai=0.2, n=2)
    for t in (-1, 1): p.cano([(0.052 * s, 0.004, 0.0), (0.075 * s, 0.02 * s, 0.018 * s * t), (0.06 * s, 0.028 * s, 0.05 * s * t)], [0.002, 0.0015, 0.0008], 'JumpOrange', 3)


def precinho(p, x, y, z, texto, incl=0.0, w=0.17, cor='PlasterWhite'):
    with p.frame(x, y, z, 0, incl):
        fm.chanfrado(p, -w / 2, -0.045, 0, w / 2, 0.045, 0.012, cor, 0.004)
        p.texto(texto, (0, 0.0, 0.0135), 0.055, 'HullRed', largura=w * 0.8)


def caixaFeira(p, x, y, z, w, d, h, incl=0.0, cor=('PlankLight', 'WoodLight')):
    with p.frame(x, y, z, 0, incl):
        for s in (-1, 1):
            for q in range(2): p.bloco(-w / 2, 0.012 + q * h * 0.52, s * (d / 2 - 0.008) - 0.008, w / 2, 0.012 + q * h * 0.52 + h * 0.42, s * (d / 2 - 0.008) + 0.008, cor[q % 2])
            for q in range(2): p.bloco(s * (w / 2 - 0.028) - 0.007, 0.014 + q * h * 0.52, -d / 2 + 0.016, s * (w / 2 - 0.028) + 0.007, 0.01 + q * h * 0.52 + h * 0.42, d / 2 - 0.016, cor[1 - q % 2])
            for t in (-1, 1): p.bloco(s * (w / 2 - 0.05) - 0.012, 0.002, t * (d / 2 - 0.03) - 0.013, s * (w / 2 - 0.05) + 0.012, h * 1.02, t * (d / 2 - 0.03) + 0.013, 'WoodDark')
        p.bloco(-w / 2 + 0.032, 0.0, -d / 2 + 0.018, w / 2 - 0.032, 0.013, d / 2 - 0.018, cor[1])


def mer(nome, *medidas, onde='chao', **op):
    guarda = base.mer(nome, *medidas, onde=onde, **op)

    def recebe(faz):
        def limpa(p, rng, i):
            p.__class__ = Enxuta
            faz(p, rng, i)
            if onde == 'chao': sem_avesso(p)
            elif onde == 'tampo': semFundo(p)
        guarda(limpa)
        return faz
    return recebe


def pes(p, w, d, h, cor, g=0.05, recuo=0.03):
    for sx in (-1, 1):
        for sz in (-1, 1):
            x, z = sx * (w / 2 - recuo - g / 2), sz * (d / 2 - recuo - g / 2)
            p.bloco(x - g / 2, 0, z - g / 2, x + g / 2, h, z + g / 2, cor)


def garrafa(p, x, y, z, cor, s=1.0, rotulo='PlasterCream'):
    p.torno([(0.036 * s, y), (0.036 * s, y + 0.15 * s), (0.013 * s, y + 0.2 * s), (0.013 * s, y + 0.27 * s)], cor, 5, (x, 0, z), tampas=(False, True))
    if rotulo: p.bloco(x - 0.026 * s, y + 0.05 * s, z + 0.02 * s, x + 0.026 * s, y + 0.115 * s, z + 0.037 * s, rotulo)


def lata_(p, x, y, z, cor, r=0.04, h=0.11):
    p.torno([(r, y), (r, y + h)], cor, 6, (x, 0, z), tampas=(False, True))


def semBaixo(p, novas, em='k'): bmesh.ops.delete(p.camada(em).bm, geom=[f for f in novas if (f.normal_update() or f.normal.y) < -0.25], context='FACES')


def monte(p, rng, x0, x1, z0, z1, y, sobe, r, cores, passo=2.15, treme=0.12):
    nx, nz = max(1, int((x1 - x0) / (r * passo))), max(1, int((z1 - z0) / (r * passo)))
    for i in range(nx):
        for j in range(nz):
            v = (j + 0.5) / nz
            semBaixo(p, p.bola((x0 + (x1 - x0) * (i + 0.5) / nx + rng.uniform(-treme, treme) * r, y + sobe * (1 - v) + r * 0.7 + rng.uniform(0, 0.5) * r, z0 + (z1 - z0) * v), r, rng.choice(cores)))


def peixe(p, x, y, z, comp, cor, barriga, giro=0): fm.peixeDe(p, x, y + 0.07 * comp, z, comp, giro + 90, dorso=cor, meio=cor, barriga=barriga, lados=8)


def pernaTorneada(p, x, z, y0, y1, r, cor, incl, n=10): torneadaFina(p, x, z, y0, y1, r, cor, incl, n)


def molduraDe(p, w, h, tipo, z=0.0):
    if tipo == 0: frisa(p, -w / 2, 0, w / 2, h, ((0.0, 0), (0.0, 0.026), (0.007, 0.036), (0.018, 0.041), (0.028, 0.033), (0.036, 0.036), (0.043, 0.022), (0.05, 0.012)), ('WoodDark', 'WoodDark', 'RoofShingle', 'WoodDark', 'RootDark', 'Brass', 'WoodDark'))
    elif tipo == 1: frisa(p, -w / 2, 0, w / 2, h, ((0.0, 0), (0.0, 0.03), (0.006, 0.036), (0.034, 0.03), (0.038, 0.034), (0.044, 0.034), (0.05, 0.012)), ('BirchBark', 'BirchBark', 'BirchBark', 'WinterShade', 'BirchBark', 'WinterShade'))
    elif tipo == 2:
        frisa(p, -w / 2, 0, w / 2, h, ((0.0, 0), (0.0, 0.02), (0.01, 0.036), (0.02, 0.044), (0.032, 0.038), (0.038, 0.026), (0.045, 0.028), (0.05, 0.012)), ('AgedGoldDark', 'AgedGoldDark', 'AgedGold', 'Brass', 'AgedGoldDark', 'AgedGold', 'AgedGoldDark'))
        for sx in (-1, 1):
            for y, sy in ((0, 1), (h, -1)):
                for k, (a, b, r) in enumerate(((0.024, 0.024, 0.017), (0.058, 0.021, 0.012), (0.021, 0.058, 0.012), (0.085, 0.02, 0.008), (0.02, 0.085, 0.008))): p.torno([(r, 0.034), (r * 0.8, 0.043), (r * 0.3, 0.047)], 'Brass' if k else 'AgedGold', 8, (sx * (w / 2 - a), y + sy * b, 0), 'z', em='d')
    else: frisa(p, -w / 2, 0, w / 2, h, ((0.0, 0), (0.0, 0.034), (0.003, 0.038), (0.022, 0.038), (0.025, 0.034), (0.025, 0.012)), ('LogLight', 'WoodLight', 'LogLight', 'WoodLight', 'WoodLight'))


def velaDe(t, x, y, s, casco, vela, vela2):
    t.traco([(x + 0.004 * s, y + 0.02 * s), (x + 0.004 * s, y + 0.44 * s)], 0.006, 'WoodDark', False)
    t.pol([(x + 0.012 * s, y + 0.06 * s), (x + 0.15 * s, y + 0.065 * s), (x + 0.1 * s, y + 0.2 * s), (x + 0.012 * s, y + 0.42 * s)], vela, False)
    t.pol([(x - 0.006 * s, y + 0.07 * s), (x - 0.006 * s, y + 0.38 * s), (x - 0.06 * s, y + 0.2 * s), (x - 0.11 * s, y + 0.06 * s)], vela2, False)
    t.pol([(x - 0.13 * s, y + 0.045 * s), (x + 0.17 * s, y + 0.055 * s), (x + 0.13 * s, y - 0.01 * s), (x + 0.08 * s, y - 0.03 * s), (x - 0.08 * s, y - 0.03 * s)], casco)
    t.traco([(x - 0.125 * s, y + 0.035 * s), (x + 0.16 * s, y + 0.045 * s)], 0.008 * s, 'EyeWhite')


def palmeiraDe(t, x, y, alto, incl, cor, tronco):
    pts = [(x + incl * (q / 6) ** 1.7, y + alto * q / 6) for q in range(7)]
    t.traco(pts, 0.02, tronco)
    u, v = pts[-1]
    for a, l in ((0.1, 0.16), (0.75, 0.15), (1.4, 0.12), (2.1, 0.14), (2.8, 0.16), (3.5, 0.13), (-0.55, 0.13)):
        c, s = math.cos(a), math.sin(a)
        folha_ = [(u + c * l * q / 4, v + (s * l * q / 4 - 0.16 * (q / 4) ** 2 * l * 6) * 1.35) for q in range(5)]
        larg = (0.01, 0.034, 0.038, 0.026, 0.002)
        t.pol([(a_, b_ + g) for (a_, b_), g in zip(folha_, larg)] + [(a_, b_ - g * 0.7) for (a_, b_), g in reversed(list(zip(folha_, larg)))], cor[int(a * 3) % 2], False)
    t.sobe()
    for q in (-1, 1): t.bola(u + q * 0.012, v - 0.018, 0.012, 'WoodDark', 8, sobe=False)
    t.sobe()


def cenaDe(t, i):
    if i == 0:
        t.faixas(0.4, 1.0, ('BlossomYellow', 'FilterBand', 'BruteLight', 'JumpOrange', 'WormSkin', 'HostSkinDark', 'AlienShellLight'))
        t.bola(0.62, 0.42, 0.13, 'Hay', 24)
        t.bola(0.62, 0.42, 0.095, 'Flash', 24)
        for u, v, l in ((0.18, 0.76, 0.2), (0.4, 0.84, 0.26), (0.8, 0.7, 0.18), (0.72, 0.9, 0.2)): t.pol([(u - l / 2, v), (u - l * 0.2, v + 0.022), (u + l * 0.15, v + 0.028), (u + l / 2, v + 0.006), (u + l * 0.1, v - 0.012)], 'PlasterPeach', False)
        t.sobe()
        t.faixas(0.0, 0.4, ('DeepBlack', 'DeepBlue', 'BossReserved05', 'VeilBlue', 'WormSkin'))
        for q in range(8):
            v = 0.37 - q * 0.044
            l = 0.05 + q * 0.012 + 0.03 * (q % 3)
            t.pol([(0.62 - l, v), (0.62 + l * 0.8, v + 0.004), (0.62 + l * 0.6, v - 0.014), (0.62 - l * 0.7, v - 0.012)], 'Hay' if q % 2 else 'Flash', False)
        t.sobe()
        velaDe(t, 0.83, 0.36, 0.45, 'DeepBlack', 'AlienPale', 'HostSkin')
        velaDe(t, 0.28, 0.24, 1.05, 'HullRed', 'EyeWhite', 'PlasterCream')
        for u, v in ((0.46, 0.72), (0.52, 0.77), (0.43, 0.79)): t.traco([(u - 0.022, v + 0.012), (u - 0.008, v + 0.016), (u, v), (u + 0.009, v + 0.017), (u + 0.024, v + 0.012)], 0.004, 'DeepBlack', False)
    elif i == 1:
        t.faixas(0.45, 1.0, ('Frost', 'LightBlade', 'VeilBlue') if False else ('Frost', 'IceDark', 'BossReserved07'))
        for u, v, s in ((0.2, 0.86, 1.0), (0.72, 0.9, 0.8)):
            for a, b, r in ((-0.05, 0, 0.035), (0, 0.02, 0.05), (0.055, 0, 0.038), (0.09, -0.01, 0.022)): t.bola(u + a * s, v + b * s, r * s, 'EyeWhite', 14, 0.7, sobe=False)
            t.sobe()
        t.onda(0, [(q / 14, 0.42 + 0.34 * math.sin(math.pi * min(1, max(0, q / 14 * 0.95 + 0.05))) ** 1.3 + 0.02 * math.sin(q * 2.3)) for q in range(15)], 'PineMid')
        t.onda(0, [(q / 14, 0.34 + 0.3 * math.sin(math.pi * min(1, q / 14 * 0.9 + 0.12)) ** 1.5 + 0.015 * math.sin(q * 1.7)) for q in range(15)], 'JungleGrass')
        cores = ('CrabRed', 'BlossomYellow', 'LabTeal', 'EyeWhite', 'BruteLight', 'GeodePink', 'IceDark', 'PlasterCream')
        n = 0
        for v0, u0, u1, s in ((0.6, 0.36, 0.72, 0.075), (0.5, 0.2, 0.84, 0.085), (0.38, 0.1, 0.92, 0.095), (0.25, 0.04, 0.98, 0.105)):
            u, k = u0, 0
            while u < u1 - s * 0.7:
                w, h = s * (0.8 + 0.25 * ((k * 3 + n) % 4) / 3), s * (1.25 + 0.5 * ((k * 5 + n) % 3) / 2)
                cor, v = cores[(k * 3 + n * 5) % 8], v0 + 0.012 * ((k * 7) % 3)
                t.ret(u, v - 0.06, u + w, v + h, cor, False)
                t.pol([(u - 0.008, v + h), (u + w + 0.008, v + h), (u + w * 0.78, v + h + s * 0.5), (u + w * 0.22, v + h + s * 0.5)], ('CrabShell', 'BruteDark')[k % 2], False)
                t.sobe()
                for q in range(2): t.ret(u + w * (0.16 + 0.42 * q), v + h * 0.52, u + w * (0.38 + 0.42 * q), v + h * 0.8, 'DeepBlue', False)
                t.ret(u + w * 0.36, v - 0.05, u + w * 0.64, v + h * 0.36, 'WoodDark' if k % 2 else 'DeepBlue', False)
                t.n -= 1
                u += w + 0.004
                k += 1
            t.sobe(2)
            n += 1
        t.ret(0.47, 0.66, 0.53, 0.86, 'EyeWhite', False)
        t.pol([(0.462, 0.86), (0.538, 0.86), (0.5, 0.965)], 'CrabShell')
        t.ret(0.49, 0.77, 0.51, 0.825, 'DeepBlue')
        t.ret(0, 0.12, 1, 0.2, 'Bone')
        t.faixas(0.0, 0.14, ('DeepBlue', 'BossReserved07', 'WaterDeep'))
        for u, c in ((0.18, 'HullRed'), (0.55, 'LabTeal'), (0.8, 'BlossomYellow')): t.pol([(u - 0.07, 0.105), (u + 0.08, 0.11), (u + 0.055, 0.05), (u - 0.045, 0.05)], c, False)
        t.sobe()
        for u in (0.18, 0.55, 0.8): t.traco([(u, 0.1), (u + 0.005, 0.26)], 0.005, 'WoodDark', False)
    elif i == 2:
        t.faixas(0.3, 1.0, ('BossReserved05', 'CavernRock', 'DeepBlue', 'CavernRockDark', 'CharLens'))
        t.pol([(0.7, 0.8), (0.0, 0.98), (0.0, 0.72)], 'DuneLight')
        t.pol([(0.7, 0.8), (0.0, 0.91), (0.0, 0.79)], 'Flash')
        for u, v, r in ((0.12, 0.62, 0.09), (0.25, 0.58, 0.11), (0.4, 0.63, 0.08), (0.88, 0.95, 0.11), (0.98, 0.88, 0.1), (0.5, 0.98, 0.07)): t.bola(u, v, r, 'CavernRock' if v < 0.8 else 'DeepBlack', 16, 0.45, sobe=False)
        t.sobe()
        t.pol([(0.48, 0.2), (0.54, 0.34), (0.6, 0.4), (0.84, 0.42), (0.92, 0.36), (1, 0.34), (1, 0), (0.44, 0)], 'BasaltDark')
        t.pol([(0.54, 0.34), (0.6, 0.4), (0.84, 0.42), (0.92, 0.36), (0.8, 0.35), (0.72, 0.37), (0.62, 0.33)], 'MossRock')
        for q in range(5):
            a, b = q / 5, (q + 1) / 5
            l = lambda f: 0.052 - 0.018 * f
            t.pol([(0.71 - l(a), 0.4 + 0.34 * a), (0.71 + l(a), 0.4 + 0.34 * a), (0.71 + l(b), 0.4 + 0.34 * b), (0.71 - l(b), 0.4 + 0.34 * b)], 'EyeWhite' if q % 2 else 'HullRed', False)
        t.sobe()
        t.ret(0.665, 0.735, 0.755, 0.752, 'DeepBlack')
        t.ret(0.686, 0.752, 0.734, 0.835, 'Flash')
        t.pol([(0.675, 0.835), (0.745, 0.835), (0.71, 0.9)], 'HullRed')
        t.ret(0.79, 0.39, 0.88, 0.47, 'Bone', False)
        t.pol([(0.78, 0.47), (0.89, 0.47), (0.865, 0.53), (0.805, 0.53)], 'CrabShell')
        t.ret(0.82, 0.41, 0.845, 0.45, 'LureGlow')
        for q, (v, c) in enumerate(((0.3, 'DeepBlue'), (0.22, 'CavernRock'), (0.12, 'DeepSkinDark'))):
            pts = [(k / 22, v + (0.055 - q * 0.008) * abs(math.sin(k * 0.62 + q * 1.3)) ** 1.6) for k in range(23)]
            t.onda(0, pts, c)
            for k in range(1, 22):
                if pts[k][1] > pts[k - 1][1] and pts[k][1] >= pts[k + 1][1]: t.pol([(pts[k][0] - 0.055, pts[k][1] - 0.022), (pts[k][0], pts[k][1] + 0.012), (pts[k][0] + 0.05, pts[k][1] - 0.028), (pts[k][0], pts[k][1] - 0.012)], 'Frost', False)
            t.sobe()
    elif i == 3:
        t.ret(0, 0, 1, 1, 'Bone')
        t.ret(0.06, 0.08, 0.44, 0.62, 'LabTeal')
        t.ret(0.36, 0.3, 0.7, 0.92, 'CrabRed')
        t.ret(0.36, 0.3, 0.44, 0.62, 'DeepBlue')
        t.bola(0.72, 0.36, 0.18, 'BlossomYellow', 30)
        t.pol([(0.72 + 0.18 * math.cos(a), 0.36 + 0.18 * math.sin(a) * t.w / t.h) for a in (math.pi * (0.62 + 0.5 * q / 8) for q in range(9))] + [(0.66, 0.36)], 'BruteDark')
        for q in range(4): t.pol([(0.2 + (0.13 - q * 0.032) * math.cos(a), 0.62 + (0.13 - q * 0.032) * math.sin(a) * t.w / t.h) for a in (math.pi * k / 14 for k in range(15))], ('DeepBlack', 'BlossomYellow', 'EyeWhite', 'CrabRed')[q])
        for q in range(5): t.ret(0.78, 0.7 + q * 0.045, 0.94, 0.722 + q * 0.045, 'DeepBlack', False)
        t.sobe()
        t.traco([(0.06, 0.02), (0.96, 0.62)], 0.007, 'DeepBlack')
        t.traco([(0.5, 0.05), (0.5, 0.96)], 0.005, 'DeepBlack')
        t.bola(0.5, 0.2, 0.03, 'DeepBlack', 16)
        t.bola(0.9, 0.12, 0.045, 'CrabRed', 18)
    elif i == 4:
        t.ret(0, 0, 1, 1, 'CharLace')
        t.ret(0.1, 0.1, 0.9, 0.9, 'CharFur')
        for u, incl, s, cor, claro in ((0.36, -0.12, 1.0, 'PineMid', 'JungleGrass'), (0.62, 0.1, 0.8, 'PineDark', 'PineLight')):
            base_, topo = (u + 0.05, 0.13), (u + incl * 0.4, 0.44)
            t.traco([base_, (u + 0.02, 0.28), topo], 0.009, 'KelpLight')
            c, sn = math.cos(incl * 3), math.sin(incl * 3)
            gira = lambda a, b: (topo[0] + (a * c - b * sn) * s, topo[1] + (a * sn + b * c) * s * 1.45)
            t.pol([gira(a, b) for a, b in ((0, 0), (0.07, -0.05), (0.14, -0.02), (0.17, 0.05), (0.075, 0.055), (0.175, 0.085), (0.165, 0.15), (0.07, 0.12), (0.145, 0.185), (0.11, 0.23), (0.05, 0.18), (0.06, 0.262), (0, 0.3), (-0.055, 0.262), (-0.05, 0.18), (-0.11, 0.23), (-0.145, 0.185), (-0.07, 0.12), (-0.165, 0.15), (-0.175, 0.085), (-0.075, 0.055), (-0.17, 0.05), (-0.14, -0.02), (-0.07, -0.05))], cor)
            t.traco([gira(0, 0), gira(0, 0.15), gira(0, 0.29)], 0.006, claro, False)
            for a in (-1, 1):
                for q in range(4): t.traco([gira(0, 0.03 + q * 0.055), gira(a * (0.13 - q * 0.022), 0.03 + q * 0.062)], 0.0035, claro, False)
            t.sobe()
        t.traco([(0.76, 0.13), (0.78, 0.4), (0.76, 0.62)], 0.009, 'JungleGrass')
        t.pol([(0.75, 0.6), (0.87, 0.67), (0.77, 0.655)], 'CrabShell')
        for q, c in enumerate(('BruteLight', 'BlossomYellow', 'BruteLight', 'VeilBlue')): t.pol([(0.76, 0.63), (0.775 + 0.025 * q, 0.8 - 0.025 * q), (0.79 + 0.012 * q, 0.65)], c, False)
        t.sobe()
        t.traco([(0.42, 0.055), (0.58, 0.055)], 0.004, 'StoneDust')
    elif i == 5:
        t.faixas(0.36, 1.0, ('CavernRock', 'BossReserved05', 'BossReserved05', 'CavernRock'))
        t.pol([(0.72, 0.36), (1, 0.36), (1, 1), (0.8, 1), (0.77, 0.7)], 'CastleBanner')
        for u in (0.82, 0.9, 0.97): t.traco([(u, 0.36), (u + 0.015, 0.7), (u + 0.005, 1.0)], 0.012, 'CastleBannerDark', False)
        t.sobe()
        t.ret(0, 0, 1, 0.38, 'WoodDark')
        t.pol([(0.14, 0.38), (0.72, 0.38), (0.8, 0.2), (0.74, 0.03), (0.6, 0.1), (0.4, 0.04), (0.22, 0.12), (0.08, 0.06)], 'Bone')
        t.pol([(0.22, 0.12), (0.4, 0.04), (0.38, 0.2)], 'OldBone', False)
        t.pol([(0.6, 0.1), (0.74, 0.03), (0.68, 0.22)], 'OldBone')
        t.pol([(0.175, 0.3), (0.265, 0.3), (0.275, 0.62), (0.245, 0.7), (0.24, 0.86), (0.2, 0.86), (0.195, 0.7), (0.165, 0.62)], 'PineDark')
        t.traco([(0.185, 0.34), (0.187, 0.62)], 0.012, 'PineLight')
        t.ret(0.172, 0.4, 0.268, 0.55, 'CharFur')
        for u, v, r, c, l in ((0.42, 0.42, 0.075, 'HullRed', 'CrabRed'), (0.55, 0.44, 0.08, 'BruteLight', 'DuneLight'), (0.67, 0.41, 0.07, 'JungleGrass', 'BirchLeaf'), (0.49, 0.53, 0.065, 'BlossomYellow', 'Flash'), (0.61, 0.53, 0.06, 'CrabShell', 'CrabRed')):
            t.bola(u, v, r, c, 20)
            t.bola(u - r * 0.3, v + r * 0.5, r * 0.34, l, 12, 0.7)
        t.pol([(0.31, 0.4), (0.79, 0.4), (0.74, 0.25), (0.65, 0.17), (0.45, 0.17), (0.36, 0.25)], 'IceDark')
        t.pol([(0.31, 0.4), (0.79, 0.4), (0.785, 0.375), (0.315, 0.375)], 'EyeWhite')
        for q in range(7): t.pol([(0.38 + q * 0.056, 0.32), (0.4 + q * 0.056, 0.355), (0.42 + q * 0.056, 0.32), (0.4 + q * 0.056, 0.285)], 'BossReserved02', False)
        t.sobe()
        for k in range(9): t.bola(0.86 + (k % 3 - 1) * 0.034, 0.24 - (k // 3) * 0.05, 0.026, ('LichPurple', 'AlienSkinDark')[k % 2], 12, sobe=False)
    elif i == 6:
        t.faixas(0.46, 1.0, ('Frost', 'GlacierIce', 'Ice', 'IceDark'))
        t.pol([(0.55, 0.46), (0.68, 0.57), (0.8, 0.62), (0.9, 0.56), (1, 0.6), (1, 0.46)], 'DeepSkin')
        t.faixas(0.26, 0.47, ('LumeTeal', 'WaterShallow', 'WaterDeep', 'BossReserved07'))
        t.onda(0, [(q / 16, 0.3 - 0.09 * (q / 16) + 0.02 * math.sin(q * 0.9)) for q in range(17)], 'EyeWhite')
        t.onda(0, [(q / 16, 0.275 - 0.09 * (q / 16) + 0.02 * math.sin(q * 0.9)) for q in range(17)], 'Sand')
        t.onda(0, [(q / 16, 0.1 + 0.03 * math.sin(q * 0.5 + 1)) for q in range(17)], 'SandWet')
        velaDe(t, 0.74, 0.42, 0.42, 'WoodDark', 'EyeWhite', 'BruteLight')
        palmeiraDe(t, 0.12, 0.16, 0.6, 0.12, ('JungleGrass', 'JungleLeafLight'), 'WoodDark')
        palmeiraDe(t, 0.6, 0.12, 0.52, -0.09, ('PineMid', 'JungleGrass'), 'WoodDark')
        t.pol([(0.15 + 0.415 * q / 8, 0.42 - 0.17 * math.sin(math.pi * q / 8)) for q in range(9)] + [(0.15 + 0.415 * q / 8, 0.425 - 0.11 * math.sin(math.pi * q / 8)) for q in range(8, -1, -1)], 'CrabRed')
        t.traco([(0.15 + 0.415 * q / 8, 0.422 - 0.14 * math.sin(math.pi * q / 8)) for q in range(9)], 0.008, 'BlossomYellow')
    else:
        t.ret(0, 0, 1, 1, 'CharFur')
        t.ret(0.035, 0.05, 0.965, 0.95, 'MummyCloth')
        t.ret(0.045, 0.065, 0.955, 0.935, 'CharFur')
        dorso = [(0.17, 0.52), (0.22, 0.6), (0.32, 0.7), (0.46, 0.745), (0.6, 0.7), (0.72, 0.6), (0.79, 0.555)]
        ventre = [(0.79, 0.485), (0.7, 0.42), (0.56, 0.33), (0.42, 0.3), (0.3, 0.35), (0.2, 0.44)]
        t.pol([(0.32, 0.69), (0.36, 0.8), (0.44, 0.84), (0.5, 0.82), (0.55, 0.8), (0.62, 0.77), (0.66, 0.66), (0.46, 0.7)], 'BruteDark')
        for q in range(7): t.traco([(0.36 + q * 0.043, 0.72), (0.38 + q * 0.043, 0.815 - 0.004 * q * q * 0.4)], 0.004, 'CrabShell', False)
        t.pol([(0.77, 0.53), (0.87, 0.68), (0.91, 0.66), (0.885, 0.52), (0.91, 0.38), (0.87, 0.36)], 'BruteDark')
        t.pol([(0.5, 0.34), (0.58, 0.22), (0.63, 0.24), (0.63, 0.38)], 'BruteDark', False)
        t.pol([(0.36, 0.33), (0.4, 0.2), (0.46, 0.22), (0.46, 0.33)], 'BruteDark')
        t.pol(dorso + ventre, 'LabTeal')
        t.pol([(0.2, 0.44), (0.3, 0.45), (0.5, 0.46), (0.79, 0.5), (0.79, 0.485), (0.7, 0.42), (0.56, 0.33), (0.42, 0.3), (0.3, 0.35)], 'VisorShine')
        for q in range(5): t.pol([(0.4 + q * 0.075, 0.715 - 0.018 * q), (0.43 + q * 0.075, 0.71 - 0.02 * q), (0.445 + q * 0.07, 0.5), (0.42 + q * 0.07, 0.43)], 'VerdigrisDark', False)
        t.sobe()
        t.traco([(0.33, 0.68), (0.36, 0.56), (0.35, 0.44), (0.31, 0.37)], 0.008, 'VerdigrisDark')
        t.pol([(0.38, 0.52), (0.47, 0.5), (0.5, 0.43), (0.43, 0.41), (0.37, 0.46)], 'BruteLight')
        t.bola(0.255, 0.565, 0.022, 'BlossomYellow', 14)
        t.bola(0.255, 0.565, 0.012, 'DeepBlack', 12)
        t.traco([(0.175, 0.5), (0.22, 0.475), (0.25, 0.48)], 0.006, 'DeepBlack')
        t.traco([(0.36, 0.13), (0.64, 0.13)], 0.012, 'StoneDust', False)
        t.traco([(0.42, 0.095), (0.58, 0.095)], 0.006, 'StoneDust', False)


def desenhoTapete(i, nx, nz):
    a, b, c, d, e = (('ClothRed', 'Bone', 'ClothNavy', 'AgedGold', 'CastleBannerDark'), ('LabTeal', 'Bone', 'JumpOrange', 'DeepBlue', 'BlossomYellow'), ('OldBone', 'ClothBrown', 'WoodDark', 'CrabRed', 'Bone'))[i]
    def cor(x, z):
        u, v = min(x, nx - 1 - x), min(z, nz - 1 - z)
        m, n = abs(x - (nx - 1) / 2), abs(z - (nz - 1) / 2)
        q = min(u, v)
        if i == 0:
            if q == 0: return c
            if q == 1: return d
            if q < 5: return b if (x + z) % 6 == 3 and q == 3 else d if (x + z) % 6 == 0 and q == 3 else c
            if q == 5: return d
            r = m * 0.62 + n
            if r < 2: return d
            if r < 4: return a
            if r < 5.4: return b
            if r < 8.5: return c if (int(m) + int(n)) % 4 else d
            if r < 9.6: return d
            if u + v < 15: return e if (u + v) % 4 else d
            return a if not (int(m) % 6 == 3 and int(n) % 5 == 2) else d
        if i == 1:
            if q == 0: return d
            if u < 3: return c if (z // 2) % 2 == u % 2 else b
            k, l = (x - 1) % 14 - 6.5, z - (nz - 1) / 2
            r = abs(k) + abs(l) * 0.62
            if v in (1, 2): return b if (x // 2 + v) % 2 else c
            if v == 3: return d
            return b if r < 1.6 else c if r < 3 else d if r < 4.2 else e if r < 5.4 else b if r < 6.2 else a
        f = z % 10
        if u == 0: return c
        if f in (0, 9): return b
        if f in (1, 8): return a
        if f in (2, 7): return d if int(m) % 4 < 2 else a
        return b if (abs((x - 4) % 12 - 5.5) + abs(f - 4.5) * 1.5) < 3 else d if (abs((x - 4) % 12 - 5.5) + abs(f - 4.5) * 1.5) < 4.6 else a
    return cor


def florDe(p, c, r, cor, miolo, incl=(0, 0), n=7, em='d'):
    with p.frame(*c, 0, incl[0], incl[1]):
        for k in range(n):
            a = math.tau * k / n
            u, v = math.cos(a), math.sin(a)
            p.folha([[(u * t * r - v * l * r, h * r, v * t * r + u * l * r) for l in (w, 0, -w)] for t, w, h in ((0.12, 0.08, 0.0), (0.55, 0.27, 0.2), (0.88, 0.2, 0.16), (1.0, 0.05, 0.06))], cor, r * 0.05, em=em)
        p.torno([(r * 0.24, 0), (r * 0.26, r * 0.1), (r * 0.14, r * 0.2), (0.001, r * 0.23)], miolo, 8, em=em)


def ramalhete(p, x, y, z, altos, cores, espalha=0.06, r=0.034, folhas=4):
    for k, (alto, cor) in enumerate(zip(altos, cores)):
        a = math.tau * k / len(altos) + 0.4
        e = espalha * (0.35 if k == 0 else 1.0)
        c, s = math.cos(a), math.sin(a)
        pts = suaveFina([(x + c * 0.008, y - 0.08, z + s * 0.008), (x + c * e * 0.35, y + alto * 0.5, z + s * e * 0.35), (x + c * e, y + alto, z + s * e)], 2)
        p.cano(pts, 0.003, 'JungleGrass', 5, em='d')
        florDe(p, (x + c * e, y + alto, z + s * e), r * (1.0 if k % 2 else 0.86), cor, 'BlossomYellow' if cor != 'BlossomYellow' else 'BruteDark', (s * 28, -c * 28))
    for k in range(folhas):
        a = math.tau * k / folhas + 1.0
        c, s, l = math.cos(a), math.sin(a), espalha * 1.15
        p.folha([[(x + c * l * t - s * w, y + h, z + s * l * t + c * w) for w in (-g, 0, g)] for t, h, g in ((0.1, -0.02, 0.004), (0.55, altos[0] * 0.42, 0.014), (0.95, altos[0] * 0.42, 0.011), (1.15, altos[0] * 0.28, 0.002))], ('JungleGrass', 'LeafMid')[k % 2], 0.002, em='d')


def toalhaDe(p, r0, y0, y1, cor, barra, ondas=11, n=66, larga=0.045, piso=None):
    f = lambda k, r, g: (r + g * (math.cos(ondas * math.tau * k / n) + 0.35 * math.cos(ondas * 2 * math.tau * k / n + 0.6)))
    volta = lambda r, y, g: [(math.cos(math.tau * k / n) * f(k, r, g), y, math.sin(math.tau * k / n) * f(k, r, g)) for k in range(n)]
    fim = r0 + larga * 0.55
    h = y1 - y0
    linhas = [volta(0.002, y1, 0), volta(r0 - 0.02, y1, 0), volta(r0 - 0.006, y1 - 0.004, 0), volta(r0, y1 - 0.02, larga * 0.05), volta(r0 + larga * 0.2, y1 - h * 0.4, larga * 0.25), volta(r0 + larga * 0.4, y0 + 0.05, larga * 0.42), volta(fim, y0, larga * 0.5), volta(fim - 0.007, y0 + 0.001, larga * 0.5), volta(r0 + larga * 0.4 - 0.008, y0 + 0.05, larga * 0.42), volta(r0 + larga * 0.2 - 0.008, y1 - h * 0.4, larga * 0.25), volta(r0 - 0.012, y1 - 0.03, 0), volta(0.002, y1 - 0.03, 0)]
    p.aneis(linhas, lambda q, k: barra if q == 5 else cor, (False, False), liso=True)


def loucaOval(p, linhas, cor, n=22, em='k', tampas=(True, True)): return p.aneis([[(math.cos(math.tau * k / n) * a, y, z + math.sin(math.tau * k / n) * b * (1.0 if math.sin(math.tau * k / n) > 0 else f)) for k in range(n)] for y, a, b, z, f in linhas], cor, tampas, liso=True, em=em)


def livroDe(p, x, y, z, w, h, d, cor, faixa=None, tomba=0.0, n=0):
    with p.frame(x, y, z, 0, 0, tomba):
        p.aneis([[(0, t, -d / 2), (0, t, d / 2 - 0.006), (w * 0.2, t, d / 2), (w * 0.8, t, d / 2), (w, t, d / 2 - 0.006), (w, t, -d / 2)] for t in (0, h)], cor)
        p.face([(0.003, h + 0.002, d / 2 - 0.012), (w - 0.003, h + 0.002, d / 2 - 0.012), (w - 0.003, h + 0.002, -d / 2 + 0.002), (0.003, h + 0.002, -d / 2 + 0.002)], 'Bone', 'd')
        if faixa:
            for a in ((0.12, 0.8) if n % 2 else (0.68,)):
                y0, y1 = h * a, h * a + (0.008 if n % 2 else h * 0.14)
                p.face([(w * 0.2, y0, d / 2 + 0.0015), (w * 0.8, y0, d / 2 + 0.0015), (w * 0.8, y1, d / 2 + 0.0015), (w * 0.2, y1, d / 2 + 0.0015)], faixa, 'd')


def filaLivros(p, rng, x0, x1, y, z, alto, d=0.19):
    cores, x, n = ('CastleBanner', 'BossReserved02', 'PineDark', 'BruteDark', 'WoodDark', 'LabTeal', 'Bone', 'DeepBlue', 'CrabShell', 'AlienSkinDark', 'BirchLeafGold', 'KelpLight'), x0, 0
    while x < x1 - 0.03:
        w, h = rng.uniform(0.022, 0.048), alto * rng.uniform(0.68, 0.94)
        if x + w > x1: break
        livroDe(p, x, y, z + rng.uniform(-0.012, 0.012), w, h, d * rng.uniform(0.82, 1.0), cores[int(rng.random() * 12)], ('AgedGold', 'Bone', 'AgedGoldDark')[int(rng.random() * 3)] if rng.random() < 0.75 else None, 0, n)
        x += w + 0.0015
        n += 1
    return x


def pilhaLivros(p, rng, x, y, z, n, w=0.16, l=0.21):
    cores = ('CrabShell', 'DeepBlue', 'PineDark', 'BirchLeafGold', 'AlienSkinDark', 'BossReserved05')
    for k in range(n):
        h, f, c = rng.uniform(0.022, 0.036), 1 - k * 0.05, cores[int(rng.random() * 6)]
        with p.frame(x, y, z, rng.uniform(-14, 14)):
            a, b = l / 2 * f, w / 2 * f
            p.bloco(-a, 0, -b, a, 0.0045, b - 0.004, c)
            p.bloco(-a, h - 0.0045, -b, a, h - 0.0002, b - 0.004, c)
            p.bloco(-a + 0.006, 0.0045, -b + 0.005, a - 0.006, h - 0.0045, b - 0.01, 'Bone')
            p.aneis([[(u, 0, b - 0.012), (u, 0, b - 0.004), (u, h * 0.3, b), (u, h * 0.7, b), (u, h, b - 0.004), (u, h, b - 0.012)] for u in (-a, a)], c)
        y += h
    return y


def roupaDe(p, tipo, cor, cor2='Bone', alto=0.66, larg=0.4, seed=0, cabide='LogLight'):
    n = 16
    perfis = {'camisa': ((-0.035, 0.05, 0.034), (-0.055, 0.17, 0.045), (-0.09, 0.98, 0.046), (-0.2, 0.86, 0.056), (-0.36, 0.84, 0.058), (-0.99, 0.9, 0.06)), 'casaco': ((-0.03, 0.09, 0.05), (-0.05, 0.3, 0.055), (-0.09, 1.0, 0.055), (-0.2, 0.9, 0.07), (-0.5, 0.86, 0.072), (-0.99, 1.02, 0.078)), 'vestido': ((-0.05, 0.36, 0.03), (-0.09, 0.62, 0.042), (-0.2, 0.7, 0.056), (-0.4, 0.5, 0.046), (-0.46, 0.52, 0.048), (-0.99, 1.02, 0.07))}[tipo]
    linhas = []
    for q, (v, w, d) in enumerate(perfis):
        y = v if v > -0.12 else v * alto / 1.0
        f = 0.016 * (q / 5) ** 2
        linhas.append([(math.cos(math.tau * k / n) * larg / 2 * w, y + 0.012 * (q == 5) * math.sin(k * 1.9 + seed), math.sin(math.tau * k / n) * d + f * math.cos(math.tau * k * 4 / n + seed) * (1 if math.sin(math.tau * k / n) > 0 else -1) * abs(math.sin(math.tau * k / n))) for k in range(n)])
    barra = [[(x * 0.985, y - 0.012, z * 0.985) for x, y, z in linhas[-1]], [(x * 0.94, y + 0.004, z * 0.8) for x, y, z in linhas[-1]]]
    p.aneis(linhas + barra, lambda q, k: cor2 if (tipo == 'vestido' and q == 3) or q == 5 and tipo != 'casaco' else cor, liso=True)
    if tipo != 'vestido':
        comp = 0.2 if tipo == 'camisa' else alto * 0.68
        for s in (-1, 1):
            a = larg / 2
            p.cano(suaveFina([(s * a * 0.76, -0.085, 0), (s * a * 1.0, -0.115, 0.004), (s * (a * 1.1 + 0.01), -0.09 - comp * 0.6, 0.012), (s * (a * 1.08 + 0.006), -0.09 - comp, 0.016)], 2), [0.035, 0.046, 0.046, 0.042, 0.04, 0.037, 0.034], cor, 8)
            if tipo == 'casaco': p.torno([(0.035, -0.012), (0.037, -0.006), (0.037, 0.02), (0.034, 0.026)], cor2, 10, (s * (a * 1.08 + 0.006), -0.08 - comp, 0.016), em='d')
        for s in (-1, 1): p.folha([[(s * 0.008, -0.12, 0.062), (s * 0.03, -0.085, 0.063)], [(s * 0.028, -0.05, 0.05), (s * 0.066, -0.062, 0.05)], [(s * 0.03, -0.028, 0.02), (s * 0.058, -0.04, 0.012)]][::s], cor2, 0.004)
        for k in range(4): p.torno([(0.0075, 0.0), (0.005, 0.005)], 'Brass' if tipo == 'casaco' else 'EyeWhite', 7, (0.0, -0.16 - k * (alto - 0.24) / 4, 0.058 + 0.004 * (k > 0) + (0.012 if tipo == 'casaco' else 0)), 'z', em='d')
    p.cano(suaveFina([(-larg * 0.36, -0.088, 0), (-larg * 0.2, -0.045, 0), (0, -0.018, 0), (larg * 0.2, -0.045, 0), (larg * 0.36, -0.088, 0)], 2), 0.0095, cabide, 7)
    p.cano(suaveFina([(0, -0.025, 0), (0, 0.012, 0), (0.016, 0.03, 0), (0.024, 0.048, 0), (0.012, 0.066, 0), (-0.008, 0.066, 0), (-0.02, 0.052, 0)], 2), 0.0032, cromado, 6)


def bemDe(p, tipo, x, y, z, n):
    with p.frame(x, y, z, (n * 37) % 23 - 11):
        c = ('CrabShell', 'LabTeal', 'BlossomYellow', 'BossReserved05', 'BruteLight', 'PineLight')[n % 6]
        if tipo == 'lata':
            p.torno([(0.04, 0), (0.042, 0.004), (0.04, 0.008), (0.04, 0.09), (0.042, 0.094), (0.04, 0.098), (0.036, 0.095)], lambda q, k: cromado if q in (0, 1, 4, 5) else c, 14)
            p.torno([(0.0404, 0.03), (0.0412, 0.032), (0.0412, 0.066), (0.0404, 0.068)], 'Bone', 14, em='d')
        elif tipo == 'pote':
            p.torno([(0.036, 0), (0.042, 0.006), (0.042, 0.065), (0.03, 0.08), (0.03, 0.086)], c, 14)
            p.torno([(0.034, 0.084), (0.035, 0.088), (0.035, 0.102), (0.03, 0.106)], 'Brass', 14)
            p.bloco(-0.022, 0.02, 0.036, 0.022, 0.052, 0.0445, 'Bone', em='d')
        elif tipo == 'bolo':
            p.torno([(0.045, 0), (0.042, 0.006), (0.012, 0.014), (0.012, 0.04), (0.085, 0.048), (0.088, 0.054), (0.08, 0.054)], 'EyeWhite', 14)
            r = ('WoodDark', 'AlienPale', 'CharFur')[n % 3]
            p.torno([(0.068, 0.054), (0.07, 0.058), (0.07, 0.075), (0.067, 0.078), (0.07, 0.081), (0.07, 0.1), (0.062, 0.108)], lambda q, k: 'EyeWhite' if q in (2, 3) else r, 14)
            for k in range(7): p.torno([(0.012, 0.104), (0.013, 0.112), (0.004, 0.122)], 'EyeWhite' if n % 3 else 'CrabRed', 7, (math.cos(k * math.tau / 7) * 0.05, 0, math.sin(k * math.tau / 7) * 0.05), em='d')
        elif tipo == 'pao':
            p.bloco(-0.09, 0, -0.06, 0.09, 0.012, 0.06, 'LogLight', 0.004)
            for q, (dx, dz) in enumerate(((-0.045, 0.02), (0.04, 0.025), (0.0, -0.03))):
                with p.frame(dx, 0.01, dz, q * 50 - 40):
                    p.aneis([[(u, 0.022 * a + math.sin(t) * 0.024 * a, math.cos(t) * 0.03 * a) for t in (math.tau * k / 9 for k in range(9))] for u, a in ((-0.05, 0.25), (-0.042, 0.7), (-0.02, 1.0), (0.02, 1.0), (0.042, 0.7), (0.05, 0.25))], ('PlasterOchre', 'BruteDark')[q % 2], liso=True)
                    for k in (-1, 0, 1): p.barra((k * 0.02 - 0.006, 0.0455, -0.014), (k * 0.02 + 0.006, 0.0455, 0.014), 0.005, 0.003, 'DuneLight', em='d')
        elif tipo == 'farol':
            for q in range(4): p.torno([(0.024 - q * 0.0025, 0.012 + q * 0.022), (0.0215 - q * 0.0025, 0.034 + q * 0.022)], 'CrabShell' if q % 2 else 'EyeWhite', 12)
            p.torno([(0.04, 0), (0.036, 0.008), (0.026, 0.014)], 'RockDark', 10)
            p.torno([(0.02, 0.1), (0.02, 0.104), (0.011, 0.105), (0.011, 0.12), (0.018, 0.122), (0.003, 0.14)], lambda q, k: 'BlossomYellow' if q in (2,) else 'DeepBlack', 12)
        elif tipo == 'barco':
            p.aneis([[(u, 0.004, -0.001), (u, 0.03, -w), (u, 0.03, w), (u, 0.004, 0.001)] for u, w in ((-0.05, 0.012), (-0.03, 0.018), (0.02, 0.018), (0.06, 0.002))], c)
            p.cano([(0, 0.02, 0), (0, 0.13, 0)], 0.0022, 'WoodDark', 5)
            p.face([(0.004, 0.038, 0), (0.045, 0.038, 0), (0.004, 0.125, 0)], 'EyeWhite'); p.face([(0.004, 0.125, -0.001), (0.045, 0.038, -0.001), (0.004, 0.038, -0.001)], 'EyeWhite')
            p.face([(-0.035, 0.038, 0), (-0.004, 0.038, 0), (-0.004, 0.11, 0)], 'Bone'); p.face([(-0.004, 0.11, -0.001), (-0.004, 0.038, -0.001), (-0.035, 0.038, -0.001)], 'Bone')
        elif tipo == 'perfume':
            p.aneis([[(u, h, v) for u, v in cantosFina(w, d, 0.008, 1)] for h, w, d in ((0, 0.05, 0.03), (0.004, 0.056, 0.034), (0.05, 0.05, 0.03), (0.06, 0.02, 0.018))], ('AlienPale', 'IceDark', 'FilterBand', 'DeepSkin')[n % 4])
            p.torno([(0.009, 0.058), (0.009, 0.066), (0.013, 0.07), (0.013, 0.086), (0.006, 0.092)], 'Brass', 10)
        else:
            p.bloco(-0.05, 0, -0.035, 0.05, 0.05, 0.035, c, 0.006)
            p.bloco(-0.008, 0, -0.0365, 0.008, 0.0515, 0.0365, 'Bone', em='d')
            for s in (-1, 1): p.cano([(0, 0.052, 0), (s * 0.02, 0.064, 0), (s * 0.024, 0.055, 0.008), (0, 0.052, 0)], 0.0035, 'Bone', 5, em='d')


def garrafaDe(p, x, y, z, n, s=1.0):
    c, r, t = (('PineDark', 'Bone', 'CrabShell'), ('BarkDark', 'BlossomYellow', 'Brass'), ('IceDark', 'EyeWhite', 'BossReserved02'), ('BruteDark', 'CharFur', 'DeepBlack'), ('PineLight', 'CrabRed', 'EyeWhite'))[n % 5]
    p.torno([(0.032 * s, y), (0.036 * s, y + 0.006 * s), (0.036 * s, y + 0.14 * s), (0.028 * s, y + 0.17 * s), (0.013 * s, y + 0.2 * s), (0.012 * s, y + 0.25 * s), (0.0155 * s, y + 0.253 * s), (0.0155 * s, y + 0.275 * s), (0.01 * s, y + 0.28 * s)], lambda q, k: t if q > 4 else c, 10, (x, 0, z))
    p.torno([(0.0362 * s, y + 0.045 * s), (0.0372 * s, y + 0.047 * s), (0.0372 * s, y + 0.115 * s), (0.0362 * s, y + 0.117 * s)], r, 14, (x, 0, z), em='d')


def azulejo(p, x, y, z0, z, w, h, qual, fundo, desenho, meio):
    oito = lambda a, b, e=1.0: [(x + math.cos(math.tau * k / 8) * (b * 1.4142 if k % 2 else a) * w, y + math.sin(math.tau * k / 8) * (b * 1.4142 if k % 2 else a) * h) for k in range(8)]
    b = [oito(1.0, 1.0), oito(1.0, 1.0), oito(0.955, 0.955)]
    p.aneis([[(u, v, q) for u, v in c] for c, q in zip(b, (z0, z - 0.005, z))], fundo, (False, False))
    camadas = (((0.955, 0.955, None), (0.88, 0.44, fundo), (0.6, 0.3, desenho), (0.32, 0.32, fundo), (0.2, 0.14, desenho), (0.0, 0.0, meio)) if qual else ((0.955, 0.955, None), (0.955, 0.7, desenho), (0.5, 0.78, fundo), (0.2, 0.3, desenho), (0.17, 0.12, fundo), (0.0, 0.0, meio)))
    for (a, b_, _), (c, d, cor) in zip(camadas, camadas[1:]):
        q, r = oito(a, b_), oito(c, d)
        if c == 0: p.face([(u, v, z) for u, v in q], cor)
        else:
            for k in range(8): p.face([(*q[k], z), (*q[(k + 1) % 8], z), (*r[(k + 1) % 8], z), (*r[k], z)], cor)


def malaDe(p, w, h, d, cor, esc, metal='Brass', cinta=None, selos=0, rng=None):
    f = lambda y, e, r: [(u, y, v) for u, v in cantosFina(w - e, d - e, r, 3)]
    p.aneis([f(0, 0.03, 0.03), f(0.012, 0.004, 0.04), f(0.02, 0, 0.045), f(h * 0.6 - 0.006, 0, 0.045), f(h * 0.6, 0.008, 0.042), f(h * 0.6 + 0.006, 0, 0.045), f(h - 0.02, 0, 0.045), f(h - 0.012, 0.004, 0.04), f(h, 0.03, 0.03)], lambda q, k: metal if q in (3, 4) else cor)
    for sx in (-1, 1):
        for sz in (-1, 1):
            for y in (0, h):
                s = 1 if y else -1
                p.aneis([[(sx * (w / 2 - 0.045) + u * e, y + dy * -s, sz * (d / 2 - 0.045) + v * e) for u, v in cantosFina(0.096, 0.096, 0.045, 2)] for dy, e in ((0.045, 1.0), (0.012, 1.02), (-0.003, 0.72))][::s], esc)
    for x in ((-w * 0.27, w * 0.27) if cinta else ()):
        p.aneis([[(x + a, y, z) for y, z in ((-0.0, -d / 2 - 0.004), (h + 0.004, -d / 2 - 0.004), (h + 0.004, d / 2 + 0.004), (-0.0, d / 2 + 0.004))] for a in (-0.018, 0.018)], cinta)
        frisa(p, x - 0.025, h * 0.36, x + 0.025, h * 0.36 + 0.045, ((0, d / 2 + 0.002), (0, d / 2 + 0.011), (0.008, d / 2 + 0.011), (0.008, d / 2 + 0.004)), metal, em='d')
    for x in (-w * 0.38, w * 0.38) if cinta else (-w * 0.3, w * 0.3):
        p.bloco(x - 0.02, h * 0.6 - 0.035, d / 2 - 0.002, x + 0.02, h * 0.6 + 0.025, d / 2 + 0.007, metal, 0.0, em='d')
        p.torno([(0.008, d / 2 + 0.006), (0.006, d / 2 + 0.011)], metal, 8, (x, h * 0.6 - 0.012, 0), 'z', em='d')
    p.cano(suaveFina([(-0.07, h * 0.46, d / 2 - 0.002), (-0.066, h * 0.46, d / 2 + 0.028), (0, h * 0.44, d / 2 + 0.038), (0.066, h * 0.46, d / 2 + 0.028), (0.07, h * 0.46, d / 2 - 0.002)], 2), 0.0095, esc, 8)
    for s in (-1, 1): p.torno([(0.016, d / 2 - 0.002), (0.014, d / 2 + 0.006)], metal, 10, (s * 0.07, h * 0.46, 0), 'z', em='d')
    for k in range(selos):
        with p.frame((-0.2 + 0.23 * k) * w, h + 0.0045, (0.12 - 0.25 * (k % 2)) * d, (k * 47) % 60 - 25):
            if k % 2: p.torno([(0.05, 0), (0.049, 0.001)], ('CrabShell', 'BlossomYellow')[k % 2], 16, em='d')
            else: p.bloco(-0.065, 0, -0.045, 0.065, 0.001, 0.045, 'Bone', em='d')
            p.bloco(-0.04, 0.0005, -0.012, 0.04, 0.0022, 0.012, ('BossReserved05', 'EyeWhite')[k % 2], em='d')


def dobradaDe(p, x, y, z, w, h, d, cor, giro=0, faixa=None):
    with p.frame(x, y, z, giro):
        n = 3
        for k in range(n):
            a, b = h * k / n, h * (k + 1) / n - 0.002
            e = 0.004 * k
            p.aneis([[(u, t, v) for t, v in ((a, -d / 2 + e), (a, d / 2 - 0.012 - e), ((a * 0.75 + b * 0.25), d / 2 - e), ((a * 0.25 + b * 0.75), d / 2 - e), (b, d / 2 - 0.012 - e), (b, -d / 2 + e))] for u in (-w / 2 + e, w / 2 - e)], faixa if faixa and k == 1 else cor)


def malaAbertaDe(p, w, h, d, cor, esc, forro, roupas, metal='Brass'):
    f = lambda y, e, r: [(u, y, v + 0.0) for u, v in cantosFina(w - e, d - e, r, 3)]
    p.aneis([f(0, 0.03, 0.03), f(0.012, 0.004, 0.04), f(0.02, 0, 0.045), f(h - 0.006, 0, 0.045), f(h, 0.004, 0.043), f(h, 0.022, 0.036), f(h - 0.006, 0.026, 0.035), f(0.03, 0.03, 0.035)], lambda q, k: metal if q in (3, 4, 5) else cor if q < 3 else forro)
    for sx in (-1, 1):
        for sz in (-1, 1): p.aneis([[(sx * (w / 2 - 0.045) + u * e, y, sz * (d / 2 - 0.045) + v * e) for u, v in cantosFina(0.096, 0.096, 0.045, 2)] for y, e in ((-0.002, 0.72), (0.012, 1.02), (0.027, 1.0))], esc)
    p.cano(suaveFina([(-0.07, h * 0.5, d / 2 - 0.002), (-0.066, h * 0.48, d / 2 + 0.024), (0, h * 0.45, d / 2 + 0.032), (0.066, h * 0.48, d / 2 + 0.024), (0.07, h * 0.5, d / 2 - 0.002)], 2), 0.0095, esc, 8)
    with p.frame(0, h - 0.004, -d / 2 - 0.004, 0, -100):
        g = lambda y, e, r: [(u, y, v + d / 2) for u, v in cantosFina(w - e, d - e, r, 3)]
        t = h * 0.62
        p.aneis([g(t, 0.03, 0.03), g(t - 0.012, 0.004, 0.04), g(t - 0.02, 0, 0.045), g(0.006, 0, 0.045), g(0.0, 0.004, 0.043), g(0.0, 0.022, 0.036), g(0.006, 0.026, 0.035), g(t - 0.02, 0.03, 0.035)], lambda q, k: metal if q in (3, 4, 5) else cor if q < 3 else forro)
        for sx in (-1, 1): p.aneis([[(sx * (w / 2 - 0.045) + u * e, t - y, d - 0.045 + v * e) for u, v in cantosFina(0.096, 0.096, 0.045, 2)] for y, e in ((-0.002, 0.72), (0.012, 1.02), (0.018, 1.01))], esc)
        malhaFina(p, lambda u, v: (-w * 0.42 + w * 0.84 * u, 0.012 + 0.018 * math.sin(math.pi * v) + 0.002 * math.sin(u * 40), d * (0.12 + 0.4 * v)), 14, 4, esc if forro == 'Bone' else 'Bone', 0.006)
    for s in (-1, 1):
        p.torno([(0.012, -0.03), (0.012, 0.03)], metal, 10, (s * w * 0.32, h - 0.002, -d / 2 - 0.006), 'x')
        p.cano([(s * (w / 2 - 0.02), h * 0.9, -d * 0.12), (s * (w / 2 - 0.02), h + d * 0.36, -d / 2 - 0.02)], 0.004, metal, 5, em='d')
    a, b, c, e = roupas
    dobradaDe(p, -w * 0.235, 0.03, d * 0.0, w * 0.42, h * 0.85, d * 0.8, a, 2, b)
    dobradaDe(p, w * 0.225, 0.03, -d * 0.17, w * 0.4, h * 0.95, d * 0.48, c, -3)
    dobradaDe(p, -w * 0.22, 0.03 + h * 0.85, d * 0.02, w * 0.36, h * 0.35, d * 0.6, e, -5)
    q = suaveFina([(w * 0.2, 0.05, d * 0.2), (w * 0.215, h * 0.9, d * 0.27), (w * 0.22, h + 0.022, d * 0.42), (w * 0.225, h + 0.016, d * 0.5 + 0.008), (w * 0.23, h * 0.5, d * 0.5 + 0.032), (w * 0.235, 0.025, d * 0.5 + 0.045), (w * 0.24, 0.012, d * 0.5 + 0.12)], 2)
    malhaFina(p, lambda u, v: tuple(q[round(u * (len(q) - 1))] + Vector(((v - 0.5) * 0.17 * (1 + 0.12 * math.sin(u * 9)), 0.008 * math.sin(v * 11 + u * 3), 0))), len(q) - 1, 6, b, 0.01)


def produtoDe(p, tipo, x, y, z, n):
    c, d = (('CrabShell', 'EyeWhite'), ('BlossomYellow', 'CrabShell'), ('BossReserved07', 'EyeWhite'), ('PineMid', 'BlossomYellow'), ('BruteLight', 'Bone'), ('LabTeal', 'EyeWhite'))[n % 6]
    if tipo == 'lata':
        p.torno([(0.038, y), (0.0385, y + 0.006), (0.0365, y + 0.009), (0.0365, y + 0.096), (0.0385, y + 0.105)], lambda q, k: c if q == 2 else cromado, 9, (x, 0, z))
        p.bloco(x - 0.018, y + 0.036, z + 0.03, x + 0.018, y + 0.072, z + 0.0385, d, em='d')
    elif tipo == 'caixa':
        h = 0.2 + 0.03 * (n % 3)
        p.bloco(x - 0.055, y, z - 0.03, x + 0.055, y + h, z + 0.03, c)
        p.face([(x - 0.05, y + h * 0.62, z + 0.0325), (x + 0.05, y + h * 0.62, z + 0.0325), (x + 0.05, y + h * 0.88, z + 0.0325), (x - 0.05, y + h * 0.88, z + 0.0325)], d, 'd')
        p.face([(x + math.cos(a) * 0.03, y + h * 0.32 + math.sin(a) * 0.03, z + 0.0325) for a in (math.tau * k / 10 for k in range(10))], d, 'd')
    elif tipo == 'saco':
        p.aneis([[(x + u, y + h, z + v) for u, v in cantosFina(w, e, min(w, e) * 0.4, 2)] for h, w, e in ((0, 0.12, 0.07), (0.02, 0.135, 0.085), (0.12, 0.13, 0.08), (0.165, 0.115, 0.035), (0.18, 0.12, 0.012), (0.2, 0.122, 0.01))], 'CharLace' if n % 2 else 'MummyCloth', liso=True)
        p.bloco(x - 0.035, y + 0.05, z + 0.03, x + 0.035, y + 0.11, z + 0.0455, c, em='d')
    else: p.torno([(0.034, y), (0.036, y + 0.14), (0.013, y + 0.195), (0.0125, y + 0.25), (0.0155, y + 0.252), (0.0145, y + 0.278)], lambda q, k: d if q > 2 else c, 8, (x, 0, z)); p.torno([(0.0365, y + 0.05), (0.0372, y + 0.11)], d, 8, (x, 0, z), tampas=(False, False), em='d')


@mer('com_piano', 1.54, 1.04, 1.25, solido=[(-0.75, 0, -0.5, 0.75, 1.27, 0.12), (-0.36, 0, 0.16, 0.36, 0.5, 0.52)], frente=0.5)
def piano(p, rng, i):
    m, e = 'WoodDark', 'RootDark'
    p.bloco(-0.74, 0.06, -0.3, 0.74, 1.2, 0.02, m, 0.012)
    p.bloco(-0.77, 1.2, -0.31, 0.77, 1.25, 0.06, e, 0.015)
    p.bloco(-0.74, 0, -0.3, 0.74, 0.08, 0.06, e, 0.01)
    p.bloco(-0.74, 0.62, 0.0, 0.74, 0.7, 0.32, m, 0.012)
    for s in (-1, 1):
        p.bloco(s * 0.705 - 0.035, 0.7, 0.0, s * 0.705 + 0.035, 0.86, 0.32, m, 0.012)
        p.torno([(0.05, 0.0), (0.035, 0.08), (0.05, 0.3), (0.032, 0.55), (0.055, 0.62)], e, 8, (s * 0.68, 0, 0.26))
        p.bloco(s * 0.4 - 0.22, 0.76, 0.018, s * 0.4 + 0.22, 1.14, 0.036, e, 0.008)
        p.cano([(s * 0.42, 0.95, 0.03), (s * 0.42, 0.95, 0.1), (s * 0.42, 1.0, 0.1)], 0.012, 'Brass')
        p.torno([(0.02, 1.0), (0.02, 1.1)], 'PlasterCream', 6, (s * 0.42, 0, 0.1))
    p.bloco(-0.665, 0.7, 0.12, 0.665, 0.73, 0.3, 'PlasterWhite')
    for k in range(1, 40): p.bloco(-0.665 + k * 1.33 / 40 - 0.0015, 0.7295, 0.12, -0.665 + k * 1.33 / 40 + 0.0015, 0.7315, 0.301, 'SteelGrayDark')
    for k in range(39):
        if k % 7 in (2, 6): continue
        x = 0.665 - (k + 1) * 1.33 / 40
        p.bloco(x - 0.01, 0.728, 0.12, x + 0.01, 0.748, 0.225, 'ClothBlack')
    p.bloco(-0.3, 0.8, 0.04, 0.3, 0.82, 0.13, e)
    with p.frame(0, 0.82, 0.075, 0, -14):
        for s in (-1, 1):
            p.bloco(s * 0.115 - 0.11, 0, 0, s * 0.115 + 0.11, 0.3, 0.008, 'Paper')
            for q in range(5): p.bloco(s * 0.115 - 0.085, 0.05 + q * 0.048, 0.008, s * 0.115 + 0.085, 0.056 + q * 0.048, 0.0105, 'StoneDust')
    for k in range(2): p.bloco(-0.07 + k * 0.1, 0.05, 0.06, -0.03 + k * 0.1, 0.065, 0.16, 'Brass')
    for sx in (-1, 1):
        for sz in (0.42, 0.7): p.bloco(sx * 0.3 - 0.022, 0, sz - 0.022, sx * 0.3 + 0.022, 0.42, sz + 0.022, e)
    p.bloco(-0.35, 0.4, 0.39, 0.35, 0.45, 0.73, m, 0.01)
    p.almofada((0, 0.475, 0.56), 0.66, 0.08, 0.31, 'ClothRed')


@mer('com_sinuca', 2.60, 1.49, 0.94, tampos=[(0.84, -1.1, 1.1, -0.55, 0.55)])
def sinuca(p, rng, i):
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.1, 0), (0.1, 0.06), (0.06, 0.12), (0.085, 0.4), (0.06, 0.52), (0.1, 0.58)], 'WoodDark', 10, (sx * 1.02, 0, sz * 0.5))
    p.bloco(-1.2, 0.56, -0.64, 1.2, 0.78, 0.64, 'WoodDark', 0.02)
    p.bloco(-1.16, 0.78, -0.6, 1.16, 0.84, 0.6, 'PaintGreen')
    for s in (-1, 1):
        p.bloco(-1.3, 0.76, s * 0.67 - 0.075, 1.3, 0.9, s * 0.67 + 0.075, 'TimberRedDark', 0.02)
        p.bloco(s * 1.225 - 0.075, 0.761, -0.6, s * 1.225 + 0.075, 0.899, 0.6, 'TimberRedDark', 0.02)
        p.bloco(-1.05, 0.84, s * 0.57 - 0.03, 1.05, 0.885, s * 0.57 + 0.03, 'ClothGreen')
        p.bloco(s * 1.125 - 0.03, 0.84, -0.48, s * 1.125 + 0.03, 0.885, 0.48, 'ClothGreen')
        for x in (-1.12, 0, 1.12): p.torno([(0.062, 0.86), (0.062, 0.903)], 'ClothBlack', 10, (x, 0, s * 0.58))
        for k in (-0.75, -0.4, 0.4, 0.75): p.torno([(0.012, 0.9), (0.012, 0.903)], 'PlasterCream', 6, (k, 0, s * 0.69))
    cores = ('ClothRed', 'ClothYellow', 'ClothBlue', 'ClothOrange', 'ClothBlack', 'ClothPink', 'ClothGreen', 'TimberRedDark')
    n = 0
    for f in range(4):
        for g in range(f + 1):
            if (f, g) in ((3, 0), (2, 2)): continue
            p.bola((0.45 + f * 0.052, 0.868, (g - f / 2) * 0.06), 0.028, cores[n % 8], 1)
            n += 1
    for x, z, c in ((-0.6, 0.12, 'EyeWhite'), (0.1, -0.35, 'ClothBlue'), (-0.2, 0.32, 'ClothYellow')): p.bola((x, 0.868, z), 0.028, c, 1)
    p.cano([(-0.75, 0.885, 0.2), (-1.0, 0.915, 0.42), (-1.28, 0.915, 0.66)], (0.007, 0.01, 0.016), 'WoodLight', 6)
    p.bloco(0.7, 0.9, 0.65, 0.74, 0.93, 0.69, 'ClothBlue')


def cavalete_banca(p, w, d, frente, tras, cor):
    for sx in (-1, 1):
        x = sx * (w / 2 - 0.07)
        p.bloco(x - 0.04, 0, d / 2 - 0.12, x + 0.04, frente, d / 2 - 0.04, 'WoodDark')
        p.bloco(x - 0.04, 0, -d / 2 + 0.04, x + 0.04, tras, -d / 2 + 0.12, 'WoodDark')
        p.barra((x, frente - 0.05, d / 2 - 0.08), (x, tras - 0.05, -d / 2 + 0.08), 0.07, 0.08, 'WoodDark')
    p.prisma([(d / 2 - 0.02, frente - 0.04), (d / 2 - 0.02, frente), (-d / 2 + 0.02, tras), (-d / 2 + 0.02, tras - 0.04)], 'x', -w / 2, w / 2, 'PlankLight')
    p.bloco(-w / 2, 0.1, d / 2 - 0.035, w / 2, frente - 0.02, d / 2, cor)
    for k in range(1, round(w / 0.3)): p.bloco(-w / 2 + k * w / round(w / 0.3) - 0.006, 0.1, d / 2, -w / 2 + k * w / round(w / 0.3) + 0.006, frente - 0.02, d / 2 + 0.004, 'WoodDark')


@mer('com_banca_fruta', 2.40, 1.15, 1.26, frente=0.8, variantes=2)
def bancaFruta(p, rng, i):
    fm.livre(p)
    w, d = 2.4, 1.15
    cavalete_banca(p, w, d, 0.62, 0.98, ('PaintGreen', 'TimberRed')[i])
    incl = math.degrees(math.atan2(0.36, d - 0.04))
    lotes = (('laranja', 0.052, ('BruteLight', 'JumpOrange')), ('maca', 0.048, ('Red', 'Berry')), ('limao', 0.042, ('LeafLight', 'CropGreen')), ('manga', 0.056, ('BlossomYellow', 'BruteLight')), ('tomate', 0.047, ('MushroomRed', 'Red')), ('goiaba', 0.046, ('MeadowGrass', 'BirchLeaf')), ('batata', 0.045, ('KhakiLight', 'LogLight')), ('cebola', 0.043, ('BlossomPinkDark', 'Velvet')))
    ordem = ((0, 2, 1, 3, 'banana', 4, 'abacaxi', 5), (4, 6, 2, 7, 1, 'melancia', 0, 'banana'))[i]
    for c in range(4):
        for l in range(2):
            x, z, q = -w / 2 + 0.3 + c * 0.6, -0.28 if l else 0.28, ordem[c + l * 4]
            y = 0.622 + (d / 2 - 0.02 - z) * 0.36 / (d - 0.04)
            caixaFeira(p, x, y, z, 0.56, 0.5, 0.15, incl)
            with p.frame(x, y, z, 0, incl):
                p.bloco(-0.25, 0.012, -0.22, 0.25, 0.085, 0.22, 'BarkDark' if isinstance(q, str) else lotes[q][2][1])
                if q == 'banana':
                    for k in range(7): fm.penca(p, -0.19 + 0.127 * (k % 4) + 0.06 * (k // 4), 0.135 + 0.045 * (k // 4), -0.16 + 0.1 * (k // 4), 5, 0.19, rng.uniform(-14, 14), -4, ('LeafLight', 'CropGreen') if k % 4 == 3 else ('BlossomYellow', 'BlossomYellowDark'), lados=5)
                    continue
                if q == 'abacaxi':
                    for k in range(4): fm.abacaxi(p, -0.17 + k * 0.113, 0.08, 0.09 if k % 2 else -0.08, 0.055)
                    continue
                if q == 'melancia':
                    for k in range(2): fm.melancia(p, -0.13 + 0.27 * k, 0.17, -0.06, 0.115, 90 + 12 * k)
                    fm.melancia(p, 0.06, 0.09, 0.15, 0.12, 0, fatia=True)
                    continue
                nome, r, cores = lotes[q]
                nx, nz = int(0.48 / (r * 1.98)), int(0.44 / (r * 1.98))
                for a in range(nx):
                    for b_ in range(nz): fm.fruta(p, -0.24 + 0.48 * (a + 0.5) / nx + rng.uniform(-0.006, 0.006), 0.085 + r * 0.8, -0.22 + 0.44 * (b_ + 0.5) / nz, nome, r, rng.uniform(0, 360), cor=cores[(a * 2 + b_) % 2], tomba=rng.uniform(-25, 25), lados=6, seed=a * 5 + b_)
                for a in range(nx - 1):
                    for b_ in range(max(1, nz - 2)): fm.fruta(p, -0.24 + 0.48 * (a + 1) / nx + rng.uniform(-0.01, 0.01), 0.085 + r * 2.25, -0.2 + 0.44 * (b_ + 0.5) / nz, nome, r, rng.uniform(0, 360), cor=cores[(a + b_) % 2], tomba=rng.uniform(-30, 30), lados=7, seed=a + b_)
        precinho(p, -w / 2 + 0.3 + c * 0.6, 0.53, d / 2 + 0.004, ('2,50', '1,80', '3,00', '0,90')[c])


@mer('com_banca_peixe', 2.44, 1.12, 1.02, frente=0.8)
def bancaPeixe(p, rng, i):
    fm.livre(p)
    w, d = 2.4, 1.1
    fm.chanfrado(p, -w / 2 + 0.01, 0.1, -d / 2 + 0.02, w / 2 - 0.01, 0.72, d / 2 - 0.07, 'LabWhite', 0.02)
    p.bloco(-w / 2 + 0.05, 0, -d / 2 + 0.05, w / 2 - 0.05, 0.11, d / 2 - 0.12, 'SteelGrayDark')
    p.bloco(-w / 2 - 0.002, 0.43, d / 2 - 0.09, w / 2 + 0.002, 0.5, d / 2 - 0.062, 'ClothBlue', 0.006)
    p.bloco(-w / 2 - 0.002, 0.4, d / 2 - 0.09, w / 2 + 0.002, 0.418, d / 2 - 0.064, 'LabTeal', 0.006)
    cuba = lambda e, f: [((s * (w / 2 - e)), y + f, z) for s, z, y in ((-1, d / 2 - e, 0.77), (1, d / 2 - e, 0.77), (1, -d / 2 + e, 0.95), (-1, -d / 2 + e, 0.95))]
    p.aneis([[(x, 0.7, z) for x, _, z in cuba(0.0, 0)], cuba(0.0, 0.0), cuba(0.012, 0.015), cuba(0.04, 0.015), cuba(0.055, 0.0), cuba(0.06, -0.05)], 'SteelGrayLight', (True, True), False)
    p.cano([(-w / 2 + 0.15, 0.62, d / 2 - 0.05), (-w / 2 + 0.15, 0.62, d / 2 - 0.01), (w / 2 - 0.15, 0.62, d / 2 - 0.01), (w / 2 - 0.15, 0.62, d / 2 - 0.05)], 0.013, 'SteelGrayLight', 8, 0.03)
    sobe = math.degrees(math.atan2(0.18, d - 0.1))
    y = lambda z: 0.785 + (d / 2 - 0.05 - z) * 0.18 / (d - 0.1)
    n = 15
    fm.manta(p, [[(-w / 2 + 0.058 + (w - 0.116) * k / n, y(z) + (0.012 + 0.02 * ruido(k * 1.7, j * 2.3) if 0 < k < n and 0 < j < 7 else -0.028), z) for k in range(n + 1)] for j, z in enumerate((-0.49 + 0.98 * j / 7) for j in range(8))], lambda a, k: ('Frost', 'SnowMid', 'GlacierIce')[(a * 2 + k) % 3], liso=False)
    for k in range(34):
        z = rng.uniform(-0.45, 0.45)
        with p.frame(rng.uniform(-1.1, 1.1), y(z) + 0.022, z, rng.uniform(0, 90), rng.uniform(0, 60), rng.uniform(0, 60)): p.bloco(-0.022, -0.018, -0.02, 0.022, 0.018, 0.02, ('White', 'Ice', 'Frost')[k % 3])
    for k in range(5):
        x = -1.0 + k * 0.17
        fm.peixeDe(p, x, y(0.2) + 0.045, 0.2, 0.42, 180 + rng.uniform(-6, 6), dorso='SteelGrayDark', meio='SteelGrayLight', inclina=-sobe)
        fm.peixeDe(p, x + 0.03, y(-0.25) + 0.045, -0.25, 0.38, 180 + rng.uniform(-6, 6), dorso='Red', meio='CharTongue', barriga='PlasterPink', barbatana='HullRed', inclina=-sobe, alto=0.3)
    fm.peixeDe(p, 0.36, y(0.18) + 0.075, 0.18, 0.95, 84, dorso='RoofSlate', meio='MetalLight', barbatana='RoofSlateDark')
    for k in range(9):
        with p.frame(-0.02 + (k % 5) * 0.105 + 0.05 * (k // 5), y(-0.25) + 0.03, -0.32 + (k // 5) * 0.14, 20 + 12 * (k % 3), -sobe): camarao(p)
    caranguejo(p, 0.98, y(0.22) + 0.045, 0.22, 200)
    caranguejo(p, 0.94, y(-0.2) + 0.045, -0.24, 160)
    for k in range(5): fm.fruta(p, 0.66 + 0.07 * (k % 3), y(-0.36) + 0.04, -0.38 + 0.08 * (k // 3), 'limao', 0.03, k * 50, tomba=70)
    for x, t in ((-0.78, 'TAINHA'), (0.0, 'ROBALO'), (0.78, 'CAMARÃO')): precinho(p, x, 0.62, d / 2 + 0.004, t, 0, 0.42)


@mer('com_banca_tempero', 2.20, 1.07, 1.60, frente=0.8, solido=[(-1.12, 0, -0.55, 1.12, 0.8, 0.55)])
def bancaTempero(p, rng, i):
    fm.livre(p)
    w, d = 2.2, 1.05
    cavalete_banca(p, w, d, 0.6, 0.74, 'ClothYellow')
    cores = (('Red', 'MushroomRed'), ('BruteLight', 'JumpOrange'), ('BlossomYellow', 'BlossomYellowDark'), ('BarkLight', 'BarkDark'), ('LeafDark', 'LeafMid'), ('BarkDark', 'RootDark'), ('ScorpionAmber', 'BlossomYellowDark'), ('HullRed', 'Red'))
    for c in range(4):
        for l in range(2):
            x, z, y, (cor, escuro) = -0.81 + c * 0.54, 0.24 - l * 0.46, 0.615 + l * 0.061, cores[(c + l * 4) % 8]
            pano_, n = ('Canvas', 'Rope', 'KhakiLight')[(c + l) % 3], 16
            anel = lambda r, h, o=0.0: [(x + math.cos(math.tau * k / n) * r * (1 + o * math.sin(k * 2.7 + c)), y + h, z + math.sin(math.tau * k / n) * r * (1 + o * math.sin(k * 2.7 + c))) for k in range(n)]
            p.aneis([anel(0.15, -0.03, 0.05), anel(0.205, 0.0, 0.08), anel(0.222, 0.06, 0.06), anel(0.204, 0.135, 0.07), anel(0.222, 0.15, 0.07), anel(0.243, 0.175, 0.04), anel(0.24, 0.215, 0.05), anel(0.215, 0.225, 0.02), anel(0.2, 0.2, 0.02)], pano_, (False, False), True)
            p.aneis([anel(0.202, 0.19), anel(0.17, 0.225, 0.05), anel(0.1, 0.275, 0.07), anel(0.045, 0.315, 0.05), anel(0.012, 0.33)], lambda a, k: escuro if (a * 5 + k * 3) % 7 == 0 else cor, (False, True), True)
            with p.frame(x + 0.05, y + 0.29, z + 0.05, 35 + 40 * c, -28):
                p.cano([(0, 0.0, 0.0), (0, 0.0, 0.13)], [0.011, 0.014], 'WoodLight', 8)
                fm.pele(p, [((0, 0, -0.11), 0.022, 0.006, 0.012), ((0, 0, -0.07), 0.034, 0.008, 0.024), ((0, 0, -0.02), 0.026, 0.008, 0.02), ((0, 0, 0.005), 0.012, 0.01, 0.01)], 'WoodLight', 10)
    for sx in (-1, 1):
        fm.chanfrado(p, sx * 1.05 - 0.03, 0.66, -0.5, sx * 1.05 + 0.03, 1.6, -0.44, 'WoodDark', 0.008)
        p.barra((sx * 1.03, 1.36, -0.47), (sx * 0.86, 1.55, -0.47), 0.04, 0.03, 'WoodDark')
    fm.chanfrado(p, -1.09, 1.53, -0.505, 1.09, 1.59, -0.435, 'WoodLight', 0.01)
    for k in range(9):
        x = -0.88 + k * 0.22
        p.torno([(0.036, -0.005), (0.039, 0), (0.036, 0.005)], 'Rope', 12, (x, 1.56, -0.47), 'x', tampas=(False, False))
        if k % 3 == 1:
            p.cano([(x, 1.525, -0.47), (x, 1.13, -0.47)], [0.01, 0.006], 'KhakiLight', 6)
            for q in range(7): fm.alho(p, x + (0.026 if q % 2 else -0.026), 1.46 - q * 0.05, -0.455 + 0.016 * (q % 3), 0.03, giro=q * 40)
        elif k % 3 == 2:
            p.cano([(x, 1.525, -0.47), (x, 1.46, -0.47)], 0.006, 'Rope', 5)
            fm.maco(p, x, 1.44, -0.47, 0.32, 0.085, ('folha', 'espiga')[(k // 3) % 2], (('LeafMid', 'JungleGrass'), ('FleaLight', 'FleaDark'), ('LeafDark', 'BushGreen'))[k // 3], k)
        else:
            p.cano([(x, 1.525, -0.47), (x, 1.2, -0.47)], 0.005, 'Rope', 5)
            for q in range(13): fm.pimenta(p, x, 1.49 - q * 0.023, -0.47, 0.095, q * 137.5, ('Red', 'HullRed', 'MushroomRed')[q % 3], cai=48)


@mer('com_balcao_acougue', 2.43, 0.87, 1.32, frente=0.8, tampos=[(1.0, -1.1, 1.1, -0.42, -0.1)])
def balcaoAcougue(p, rng, i):
    fm.livre(p)
    w = 2.4
    p.bloco(-w / 2 + 0.04, 0, -0.38, w / 2 - 0.04, 0.1, 0.36, 'SteelGrayDark')
    fm.chanfrado(p, -w / 2, 0.08, -0.42, w / 2, 0.55, 0.42, 'LabWhite', 0.025)
    p.bloco(-w / 2 - 0.004, 0.34, 0.39, w / 2 + 0.004, 0.43, 0.43, 'HullRed', 0.008)
    p.bloco(-w / 2 - 0.004, 0.315, 0.395, w / 2 + 0.004, 0.33, 0.428, 'SteelGrayLight')
    p.bloco(-w / 2 - 0.004, 0.52, 0.36, w / 2 + 0.004, 0.565, 0.434, 'SteelGrayLight', 0.01)
    for q in range(9): p.bloco(-0.4 + q * 0.05, 0.16, 0.418, -0.375 + q * 0.05, 0.27, 0.426, 'SteelGrayDark')
    fm.chanfrado(p, -w / 2, 0.55, -0.42, w / 2, 1.0, -0.1, 'SteelGrayLight', 0.018)
    p.prisma([(0.38, 0.55), (0.38, 0.585), (-0.1, 0.7), (-0.1, 0.55)], 'x', -w / 2 + 0.03, w / 2 - 0.03, 'White')
    for q in range(14): p.barra((-1.12 + q * 0.172, 0.592, 0.37), (-1.12 + q * 0.172, 0.704, -0.095), 0.008, 0.005, 'WinterShade')
    vidro = [(0.4, 0.56), (0.385, 0.75), (0.34, 0.95), (0.27, 1.12), (0.16, 1.24), (0.05, 1.29)]
    for a, c in zip(vidro, vidro[1:]): p.prisma([(a[0], a[1]), (c[0], c[1]), (c[0] - 0.008, c[1] - 0.004), (a[0] - 0.008, a[1] - 0.004)], 'x', -w / 2 + 0.02, w / 2 - 0.02, 'Glass', em='v')
    for sx in (-1, 0, 1): p.cano([(sx * (w / 2 - 0.018), y, z) for z, y in vidro], 0.014, 'MetalLight', 8)
    p.cano([(-w / 2, 1.292, 0.04), (w / 2, 1.292, 0.04)], 0.02, 'MetalLight', 10)
    for sx in (-1, 1):
        p.cano([(sx * (w / 2 - 0.018), 1.29, 0.04), (sx * (w / 2 - 0.018), 1.24, -0.1), (sx * (w / 2 - 0.018), 0.99, -0.14)], 0.014, 'MetalLight', 8, 0.06)
        p.prisma([(0.38, 0.6), (0.33, 0.95), (0.16, 1.22), (0.04, 1.27), (-0.1, 1.2), (-0.12, 1.0), (-0.1, 0.72)], 'x', sx * (w / 2 - 0.022), sx * (w / 2 - 0.016), 'Glass', em='v')
    y = lambda z: 0.592 + (0.37 - z) * 0.112 / 0.465
    incl = -math.degrees(math.atan2(0.112, 0.465))
    for k in range(6):
        x = -0.98 + k * 0.39
        with p.frame(x, y(0.13), 0.13, 0, -incl):
            fm.chanfrado(p, -0.18, 0.0, -0.2, 0.18, 0.014, 0.2, 'SteelGrayLight', 0.005)
            if k in (0, 3):
                for q in range(6): fm.bife(p, -0.07 + 0.14 * (q % 2), 0.014 + 0.012 * (q // 2) % 0.03, -0.12 + 0.11 * (q // 2), 0.085, 10 + 20 * (q % 3), ('Meat', 'RotFlesh', 'Berry')[(k + q) % 3] if k else ('Meat', 'RotFlesh')[q % 2])
            elif k in (1, 5):
                for q in range(4): fm.linguica(p, (-0.16, 0.042 + 0.028 * (q % 2), -0.13 + q * 0.085), (0.16, 0.042 + 0.028 * (q % 2), -0.12 + q * 0.085), 3, 0.028, (('RotFlesh', 'Meat') if k == 1 else ('BossReserved04', 'CharMouth')))
            elif k == 2:
                for q in range(5):
                    c = [(-0.13, 0.03, -0.15 + q * 0.07), (-0.04, 0.075, -0.14 + q * 0.07), (0.06, 0.075, -0.14 + q * 0.07), (0.14, 0.03, -0.15 + q * 0.07)]
                    p.cano(c, [0.022, 0.032, 0.032, 0.024], ('Meat', 'RotFlesh')[q % 2], 8)
                    p.cano([(-0.165, 0.022, -0.153 + q * 0.07), (-0.12, 0.04, -0.148 + q * 0.07)], [0.012, 0.01], 'Bone', 7)
            else:
                fm.pele(p, fm.seccoes([((-0.13, 0.06, 0), 0.05, 0.05, 0.045), ((-0.05, 0.085, 0), 0.115, 0.085, 0.07), ((0.06, 0.08, 0), 0.11, 0.08, 0.065), ((0.13, 0.055, 0), 0.05, 0.05, 0.04)], 2), lambda a, b_: 'PlasterPeach' if b_ in (2, 3, 4, 5) else 'Meat', 14)
                for q in range(4): p.cano([(-0.075 + q * 0.05, 0.072 + math.sin(t) * 0.09, math.cos(t) * 0.121) for t in (math.tau * v / 14 for v in range(14))], 0.004, 'Rope', 4, fechado=True)
        with p.frame(x, y(0.355) + 0.02, 0.355, 0, -20): p.bloco(-0.05, -0.02, 0, 0.05, 0.03, 0.006, 'PlasterWhite')


@fino('com_arara', 1.58, 0.52, 1.64, 'arara de loja com roupa pendurada', frente=0.6, variantes=3, familia='meridiano')
def arara(p, rng, i):
    m = ('SteelGrayLight', 'Brass', 'SteelGrayDark')[i]
    for s in (-1, 1):
        p.cano(suaveFina([(s * 0.72, 0.045, -0.24), (s * 0.72, 0.06, -0.1), (s * 0.72, 0.075, 0.0), (s * 0.72, 0.06, 0.1), (s * 0.72, 0.045, 0.24)], 2), 0.015, m, 9)
        for z in (-0.24, 0.24):
            p.torno([(0.02, -0.01), (0.024, -0.005), (0.024, 0.005), (0.02, 0.01)], 'Rubber', 12, (s * 0.72, 0.024, z), 'x')
            p.torno([(0.012, 0.03), (0.017, 0.04), (0.017, 0.058), (0.01, 0.066)], m, 10, (s * 0.72, 0, z))
        p.cano([(s * 0.72, 0.07, 0), (s * 0.72, 1.57, 0)], 0.0155, m, 10)
        p.torno([(0.021, 0.85), (0.021, 0.89)], m, 12, (s * 0.72, 0, 0))
        p.torno([(0.012, 0.735), (0.022, 0.742), (0.022, 0.758), (0.012, 0.765)] if s > 0 else [(0.012, -0.765), (0.022, -0.758), (0.022, -0.742), (0.012, -0.735)], 'Brass', 12, (0, 1.57, 0), 'x')
    p.cano([(-0.75, 1.57, 0), (0.75, 1.57, 0)], 0.0145, m, 10)
    p.cano([(-0.72, 0.14, 0), (0.72, 0.14, 0)], 0.012, m, 8)
    pecas = ((('vestido', 'CrabRed', 'EyeWhite'), ('camisa', 'IceDark', 'EyeWhite'), ('camisa', 'BlossomYellow', 'EyeWhite'), ('vestido', 'WormSkin', 'CrabShell'), ('casaco', 'BossReserved05', 'DeepBlue')), (('casaco', 'DeepBlue', 'CharLens'), ('camisa', 'ClothKhaki', 'Bone'), ('casaco', 'ClothBrown', 'BarkDark'), ('camisa', 'ClothOlive', 'Bone'), ('casaco', 'ClothGray', 'LeadGray')), (('camisa', 'DeepSkin', 'EyeWhite'), ('vestido', 'BruteLight', 'BruteDark'), ('camisa', 'AlienPale', 'EyeWhite'), ('vestido', 'LabTeal', 'EyeWhite'), ('vestido', 'BlossomYellow', 'CrabRed')))[i]
    for k in range(9):
        tipo, cor, cor2 = pecas[(k * 3 + k // 5) % 5]
        with p.frame(-0.56 + k * 0.14, 1.522, 0, 90 + rng.uniform(-8, 8)): roupaDe(p, tipo, cor, cor2, {'vestido': 0.96, 'camisa': 0.66, 'casaco': 0.86}[tipo], 0.38, k)


@mer('com_manequim', 0.55, 0.38, 1.78, variantes=3)
def manequim(p, rng, i):
    fm.livre(p)
    pele, n = 'Skin', 28
    p.torno([(0.165, 0), (0.17, 0.006), (0.168, 0.018), (0.05, 0.026), (0.018, 0.032)], 'SteelGrayLight', 24)
    p.cano([(0, 0.02, -0.03), (0, 0.6, -0.03), (0, 0.8, 0)], 0.011, 'SteelGrayLight', 10)
    for s in (-1, 1):
        fm.pele(p, fm.seccoes([((s * 0.062, 0.9, 0), 0.075, 0.085), ((s * 0.066, 0.72, 0.004), 0.062, 0.07), ((s * 0.066, 0.5, 0.012), 0.045, 0.05), ((s * 0.066, 0.36, 0.004), 0.042, 0.05), ((s * 0.066, 0.14, 0.0), 0.024, 0.028), ((s * 0.066, 0.085, 0.006), 0.026, 0.032)], 2), pele, 12)
        sapato = (('HullRed', 'BarkDark', 'EyeWhite')[i], 0.0 if i == 1 else 0.035)
        fm.pele(p, fm.seccoes([((s * 0.068, 0.062 + sapato[1], -0.035), 0.022, 0.026, 0.03), ((s * 0.07, 0.066 + sapato[1] * 0.7, 0.02), 0.027, 0.03, 0.03), ((s * 0.074, 0.045, 0.085), 0.032, 0.022, 0.018), ((s * 0.075, 0.034, 0.125), 0.018, 0.012, 0.01)], 2), sapato[0], 12)
        if sapato[1]: p.cano([(s * 0.068, 0.08, -0.043), (s * 0.068, 0.024, -0.05)], [0.013, 0.007], sapato[0], 7)
        else: fm.chanfrado(p, s * 0.07 - 0.032, 0.02, -0.06, s * 0.07 + 0.034, 0.038, 0.13, 'BarkLight', 0.008)
        ombro, cot, pulso = Vector((s * 0.158, 1.415, 0)), Vector((s * 0.225, 1.17, -0.012)), (Vector((s * 0.15, 0.99, 0.09)) if s > 0 or i == 1 else Vector((s * 0.13, 1.03, 0.1)))
        fm.pele(p, fm.seccoes([(ombro, 0.042, 0.044), (ombro.lerp(cot, 0.5), 0.034, 0.036), (cot, 0.028, 0.03), (cot.lerp(pulso, 0.35), 0.029, 0.03), (pulso, 0.018, 0.021)], 2), pele, 12)
        for c, r in ((cot, 0.029), (pulso, 0.019)): p.cano([c - (pulso - cot).normalized() * 0.003, c + (pulso - cot).normalized() * 0.003], r * 1.06, 'BarkGray', 12)
        d = (pulso - cot).normalized()
        fm.mao(p, pulso, pulso + d * 0.06 + Vector((-s * 0.028, -0.05, 0.02)), (-s, 0.0, -0.2), 0.024, pele, lado=s)
    oval = lambda y, a, b, z=0.0, f=0.0, v=9: [(math.sin(math.tau * k / n) * a * (1 + f * math.cos(math.tau * k * 7 / n)), y, z + math.cos(math.tau * k / n) * b * (1 + f * math.cos(math.tau * k * 7 / n))) for k in range(n)]
    tronco_ = ((0.83, 0.142, 0.1, 0), (0.93, 0.158, 0.112, -0.004), (1.02, 0.145, 0.1, 0), (1.12, 0.112, 0.08, 0.004), (1.2, 0.118, 0.085, 0.006), (1.29, 0.14, 0.107, 0.012), (1.36, 0.15, 0.1, 0.008), (1.42, 0.162, 0.072, 0), (1.455, 0.125, 0.056, 0), (1.48, 0.055, 0.045, 0), (1.55, 0.043, 0.045, 0.004))
    p.aneis([oval(*q) for q in tronco_], pele, liso=True)
    fm.pele(p, fm.seccoes([((0, 1.545, 0.008), 0.035, 0.045), ((0, 1.575, 0.018), 0.058, 0.072), ((0, 1.64, 0.012), 0.073, 0.09), ((0, 1.7, 0.004), 0.07, 0.085), ((0, 1.745, 0.0), 0.04, 0.05), ((0, 1.755, 0), 0.012, 0.015)], 2), pele, 16)
    p.aneis([[(s_ * w, y, z) for s_ in (-1, 1)] + [(0, y, z + f)] for y, w, z, f in ((1.66, 0.008, 0.085, 0.012), (1.625, 0.012, 0.09, 0.022), (1.615, 0.008, 0.09, 0.008))], pele, liso=True)
    fita, chap = ('EyeWhite', 'HullRed', 'LabTeal')[i], ('Hay', 'Hay', 'DuneLight')[i]
    if i != 1:
        cor, detalhe = (('ClothRed', 'EyeWhite'), None, ('ClothYellow', 'EyeWhite'))[i]
        esc = lambda q, e, f=0.0: oval(q[0], q[1] + e, q[2] + e, q[3], f)
        saia = ((0.56, 0.255, 0.18, 0.09), (0.57, 0.26, 0.183, 0.09), (0.7, 0.222, 0.158, 0.075), (0.85, 0.185, 0.135, 0.05), (0.98, 0.162, 0.116, 0.02))
        p.aneis([oval(y, a - 0.012, b, 0, f) for y, a, b, f in saia[:1]] + [oval(y, a, b, 0, f) for y, a, b, f in saia] + [esc(q, 0.008) for q in tronco_[3:7]] + [oval(1.4, 0.158, 0.09, 0.004)], lambda a, k: detalhe if a == 1 else cor, (True, True), True)
        for s in (-1, 1): p.folha([[(s * (0.085 + w), 1.385 + h, z) for w in (-0.02, 0.02)] for h, z in ((0.0, 0.092), (0.06, 0.07), (0.085, 0.01), (0.05, -0.065), (0.0, -0.085))], cor, 0.006)
        p.cano([(math.sin(math.tau * k / 20) * 0.124, 1.125, 0.004 + math.cos(math.tau * k / 20) * 0.092) for k in range(20)], 0.013, detalhe, 7, fechado=True)
        for s in (-1, 1): fm.lamina(p, [[(0, 1.125, 0.105)], [(s * 0.035, 1.15, 0.118), (s * 0.04, 1.12, 0.118)], [(s * 0.065, 1.155, 0.11), (s * 0.068, 1.105, 0.11)]], detalhe)
        if i == 0:
            for q in range(26):
                a, y = q * 2.39996, 0.6 + 0.44 * (q + 0.5) / 26
                w = 0.262 - (y - 0.57) * 0.235
                with fm.cabeca(p, (math.sin(a) * w * 1.03, y, math.cos(a) * w * 0.735), (math.sin(a), 0.25, math.cos(a) * 1.3)): p.torno([(0.0135, -0.012), (0.0125, 0.004)], 'EyeWhite', 9, tampas=(False, True))
        else:
            for k in range(9): fm.cabecaFlor(p, (math.sin(k * 0.7) * 0.228, 0.655, math.cos(k * 0.7) * 0.166), (math.sin(k * 0.7), 0.2, math.cos(k * 0.7)), 'margarida', ('White', 'BruteLight'), 0.62, 'k')
    else:
        camisa, bermuda = 'PlasterSky', 'KhakiDark'
        esc = lambda q, e: oval(q[0], q[1] + e, q[2] + e, q[3])
        p.aneis([oval(0.86, 0.172, 0.128), oval(0.87, 0.176, 0.131, 0, 0.02), oval(0.98, 0.166, 0.122)] + [oval(1.12, 0.142, 0.108, 0.004)] + [esc(q, 0.014) for q in tronco_[4:8]] + [oval(1.463, 0.12, 0.06), oval(1.487, 0.065, 0.055)], camisa, liso=True)
        for s in (-1, 1):
            fm.pele(p, fm.seccoes([((s * 0.066, 0.97, 0), 0.085, 0.108), ((s * 0.072, 0.8, 0), 0.086, 0.098), ((s * 0.078, 0.62, 0.004), 0.08, 0.088), ((s * 0.078, 0.56, 0.006), 0.079, 0.087)], 2), bermuda, 14)
            fm.pele(p, fm.seccoes([((s * 0.13, 1.43, 0), 0.056, 0.058), ((s * 0.182, 1.35, -0.002), 0.056, 0.058), ((s * 0.208, 1.24, -0.007), 0.054, 0.056)], 2), camisa, 12)
            fm.lamina(p, [[(s * 0.008, 1.475, 0.062), (s * 0.05, 1.492, 0.045)], [(s * 0.025, 1.425, 0.098), (s * 0.068, 1.45, 0.082)], [(s * 0.02, 1.402, 0.108)]], 'EyeWhite')
        for q in range(5): p.torno([(0.0085, 0), (0.006, 0.005)], 'EyeWhite', 9, (0, 0.95 + 0.095 * q, (0.123, 0.114, 0.107, 0.117, 0.122)[q]), 'z')
        for q in range(14):
            a, y = q * 2.39996, 0.92 + 0.46 * (q + 0.5) / 14
            w = 0.168 - 0.03 * math.sin((y - 0.9) * 5.6)
            with fm.cabeca(p, (math.sin(a) * w, y, math.cos(a) * w * 0.74), (math.sin(a), 0.05, math.cos(a) * 1.3)):
                for k in range(3): fm.folhaViva(p, (0, 0.001, 0), k * 45 + 60 * q, 0.04, 0.015, ('LeafMid', 'BruteLight')[q % 2], sobe=0.1, cai=0.1, n=2)
        p.cano([(math.sin(math.tau * k / 18) * 0.052, 1.478 - 0.035 * math.cos(math.tau * k / 18), 0.012 + math.cos(math.tau * k / 18) * 0.062) for k in range(18)], 0.007, 'BruteLight', 6, fechado=True)
    p.aneis([[(math.sin(math.tau * k / 28) * r, 1.716 + h + 0.012 * math.cos(math.tau * k * 2 / 28) * (r > 0.12), math.cos(math.tau * k / 28) * r * 1.05) for k in range(28)] for r, h in ((0.08, -0.004), (0.165, -0.012), (0.172, -0.006), (0.168, 0.0), (0.09, 0.005), (0.083, 0.02), (0.078, 0.05), (0.06, 0.062), (0.01, 0.064))], lambda a, k: fita if a == 4 or a == 5 else chap, liso=True)


def bens(p, rng, x0, x1, y, z, fundo, tipo):
    x = x0 + 0.05
    cores = ('HullRed', 'ClothYellow', 'ClothBlue', 'PaintGreen', 'ClothOrange', 'LabTeal')
    while x < x1 - 0.05:
        cor = cores[int((x - x0) * 2.6 + tipo) % 6]
        if rng.random() < 0.1:
            x += 0.12
            continue
        if tipo % 4 == 0:
            lata_(p, x, y, z + fundo / 2 - 0.06, cor)
            if rng.random() < 0.6: lata_(p, x, y + 0.112, z + fundo / 2 - 0.07, cor)
            x += 0.095
        elif tipo % 4 == 1:
            h = 0.2 + 0.05 * (int(x * 9) % 2)
            p.bloco(x - 0.045, y, z - 0.08, x + 0.065, y + h, z + fundo / 2 - 0.03, cor)
            if int(x * 8) % 2: p.bloco(x - 0.03, y + h * 0.45, z + fundo / 2 - 0.031, x + 0.05, y + h * 0.8, z + fundo / 2 - 0.02, 'PlasterCream')
            x += 0.125
        elif tipo % 4 == 2:
            garrafa(p, x, y, z + fundo / 2 - 0.07, ('LeafDark', 'BarkDark', 'WaterShallow', 'ClothOrange')[int(x * 4) % 4], 1.0)
            x += 0.09
        else:
            p.bloco(x - 0.03, y, z - 0.09, x + 0.11, y + 0.13, z + 0.15, ('PlasterCream', 'PlasterWhite', 'ClothKhaki')[int(x * 5) % 3], 0.02)
            x += 0.175


@fino('com_gondola', 1.80, 0.44, 1.93, frente=0.7, variantes=2, familia='meridiano')
def gondola(p, rng, i):
    w, d, m, e, fundo = 1.8, 0.44, ('WoodLight', 'BirchBark')[i], ('WoodDark', 'LabTeal')[i], ('DeepSkin', 'CharFur')[i]
    p.bloco(-w / 2 + 0.03, 0.02, -d / 2 + 0.004, w / 2 - 0.03, 1.85, -d / 2 + 0.022, fundo)
    for s in (-1, 0, 1): p.bloco(s * (w / 2 - 0.02) - 0.018, 0, -d / 2, s * (w / 2 - 0.02) + 0.018, 1.86, d / 2 - 0.012, m, 0.006)
    p.bloco(-w / 2 + 0.03, 0.004, -d / 2 + 0.035, w / 2 - 0.03, 0.088, d / 2 - 0.045, e)
    p.prisma([(-d / 2, 1.85), (d / 2 - 0.02, 1.85), (d / 2 - 0.005, 1.875), (d / 2, 1.885), (d / 2, 1.93), (-d / 2, 1.93)], 'x', -w / 2, w / 2, e)
    tipos = ('garrafa', 'caixa', 'lata', 'saco')
    for l in range(4):
        y = 0.115 + l * 0.43
        for s in (-1, 1):
            x0, x1 = (0.02, w / 2 - 0.04) if s > 0 else (-w / 2 + 0.04, -0.02)
            p.bloco(x0, y - 0.026, -d / 2 + 0.02, x1, y, d / 2 - 0.022, m)
            p.bloco(x0, y - 0.034, d / 2 - 0.022, x1, y + 0.012, d / 2 - 0.01, 'Bone')
            for k in range(3): p.bloco(x0 + 0.1 + k * 0.27, y - 0.026, d / 2 - 0.011, x0 + 0.17 + k * 0.27, y + 0.004, d / 2 - 0.0065, ('CrabShell', 'BlossomYellow')[(k + l) % 2], em='d')
            tipo = tipos[(l * 2 + (s > 0) + i + l // 2) % 4]
            passo = {'garrafa': 0.088, 'caixa': 0.125, 'lata': 0.09, 'saco': 0.152}[tipo]
            n = int((x1 - x0 - 0.02) / passo)
            sobra = (x1 - x0 - n * passo) / 2
            for k in range(n):
                if (k * 7 + l * 3 + s) % 11 == 4: continue
                x, g = x0 + sobra + (k + 0.5) * passo, k // 3 + l
                produtoDe(p, tipo, x, y, 0.1 - 0.012 * (k % 2), g)
                if tipo == 'lata' and k % 5 != 1: produtoDe(p, tipo, x, y + 0.104, 0.1 - 0.012 * (k % 2), g)
                if tipo == 'caixa' and k % 3 == 1: produtoDe(p, tipo, x, y, -0.04, g + 1)


@fino('com_vitrine', 1.82, 0.59, 1.04, frente=0.8, tampos=[(1.04, -0.85, 0.85, -0.27, 0.27)], variantes=3, familia='meridiano')
def vitrineBalcao(p, rng, i):
    m, e, w, d = ('WoodLight', 'RoofShingle', 'WoodDark')[i], ('WoodDark', 'RootDark', 'RoofShingle')[i], 1.8, 0.58
    p.bloco(-w / 2 + 0.03, 0, -d / 2 + 0.02, w / 2 - 0.03, 0.075, d / 2 - 0.04, 'RootDark')
    p.bloco(-w / 2, 0.082, -d / 2 + 0.005, w / 2, 0.4, d / 2 - 0.012, m)
    p.bloco(-w / 2 - 0.008, 0.395, -d / 2, w / 2 + 0.008, 0.425, d / 2 + 0.002, e, 0.008)
    p.bloco(-w / 2 - 0.004, 0.07, -d / 2, w / 2 + 0.004, 0.105, d / 2, e, 0.008)
    for k in range(4):
        x0, x1 = -0.87 + k * 0.4375, -0.87 + k * 0.4375 + 0.4275
        frisa(p, x0, 0.125, x1, 0.38, ((0, d / 2 - 0.013), (0.002, d / 2 - 0.002), (0.014, d / 2), (0.026, d / 2 - 0.008), (0.05, d / 2 - 0.003)), (e, e, m, m))
        p.bloco(x0 + 0.05, 0.175, d / 2 - 0.013, x1 - 0.05, 0.33, d / 2 - 0.003, m)
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.012) - 0.012, 0.425, sz * (d / 2 - 0.012) - 0.012, sx * (w / 2 - 0.012) + 0.012, 1.005, sz * (d / 2 - 0.012) + 0.012, 'Brass', 0.0)
        p.face([(sx * (w / 2 - 0.007), y, z) for y, z in ((0.43, sx * (d / 2 - 0.024)), (0.43, -sx * (d / 2 - 0.024)), (0.99, -sx * (d / 2 - 0.024)), (0.99, sx * (d / 2 - 0.024)))], 'Glass', em='v')
        p.bloco(sx * (w / 2 - 0.012) - 0.01, 0.985, -d / 2 + 0.02, sx * (w / 2 - 0.012) + 0.01, 1.005, d / 2 - 0.02, 'Brass')
    p.bloco(-0.008, 0.425, d / 2 - 0.018, 0.008, 1.005, d / 2 - 0.003, 'Brass')
    p.bloco(-w / 2 + 0.024, 0.985, d / 2 - 0.022, w / 2 - 0.024, 1.005, d / 2 - 0.002, 'Brass')
    for s in (-1, 1): p.face([(min(s * 0.01, s * 0.875), 0.43, d / 2 - 0.008), (max(s * 0.01, s * 0.875), 0.43, d / 2 - 0.008), (max(s * 0.01, s * 0.875), 0.987, d / 2 - 0.008), (min(s * 0.01, s * 0.875), 0.987, d / 2 - 0.008)], 'Glass', em='v')
    for s in (-1, 1):
        p.bloco(min(s * -0.02, s * 0.88), 0.425, -d / 2 + 0.008 + (0.014 if s > 0 else 0), max(s * -0.02, s * 0.88), 1.003, -d / 2 + 0.02 + (0.014 if s > 0 else 0), m)
        p.torno([(0.022, -d / 2 - 0.0), (0.022, -d / 2 + 0.01)], 'Brass', 14, (s * 0.78, 0.7, 0), 'z', em='d')
    f = lambda y, a, b: [(u, y, v) for u, v in cantosFina(w + a, d + b, 0.03, 2)]
    p.aneis([f(1.0, -0.01, -0.01), f(1.008, 0.016, 0.01), f(1.03, 0.016, 0.01), f(1.04, 0.0, -0.006)], e)
    p.bloco(-w / 2 + 0.03, 0.706, -d / 2 + 0.04, w / 2 - 0.03, 0.714, d / 2 - 0.09, 'Glass', em='v')
    for x in (-0.86, 0.0, 0.86): p.bloco(x - 0.006, 0.69, -d / 2 + 0.036, x + 0.006, 0.706, d / 2 - 0.09, 'Brass')
    tipos = (('lata', 'pote', 'caixa', 'pote', 'lata'), ('bolo', 'pao', 'bolo', 'bolo', 'pao'), ('farol', 'barco', 'perfume', 'caixa', 'farol'))[i]
    n = 8 if i != 1 else 7
    for l, y in enumerate((0.4255, 0.7145)):
        for k in range(n):
            x = -0.77 + k * 1.54 / (n - 1)
            bemDe(p, tipos[(k + l * 2) % 5], x, y, 0.08 + 0.03 * (k % 2), k + l * 3)
            if i != 1 and (k + l) % 2: bemDe(p, tipos[(k * 2 + l) % 5], x + 0.05, y, -0.12, k * 2 + l)
            if k % 2 == 0:
                with p.frame(x, y, 0.185, 0, -20): p.bloco(-0.028, 0, 0, 0.028, 0.03, 0.003, 'Bone', em='d'); p.bloco(-0.018, 0.012, 0.003, 0.018, 0.018, 0.0042, 'CrabShell', em='d')


@fino('com_registradora', 0.46, 0.44, 0.50, 'caixa registradora antiga; teclas, gaveta e quem atende em +z', onde='tampo', variantes=2, familia='meridiano')
def registradora(p, rng, i):
    m, claro_, alca_ = (('BrassDark', 'Brass', 'WoodDark'), ('CastleBanner', 'AgedGold', 'WoodDark'))[i]
    f = lambda y, w, d, r=0.02: [(u, y, v) for u, v in cantosFina(w, d, r, 2)]
    p.aneis([f(0, 0.44, 0.39), f(0.014, 0.456, 0.406), f(0.024, 0.456, 0.406), f(0.032, 0.44, 0.39), f(0.115, 0.44, 0.39), f(0.122, 0.45, 0.4), f(0.13, 0.45, 0.4), f(0.136, 0.43, 0.38)], lambda q, k: claro_ if q in (1, 5, 6) else alca_ if q == 0 else m)
    p.bloco(-0.19, 0.04, 0.19, 0.19, 0.11, 0.204, m, 0.006)
    frisa(p, -0.18, 0.045, 0.18, 0.105, ((0, 0.203), (0.002, 0.2075), (0.007, 0.2075), (0.009, 0.203)), claro_, em='d')
    p.torno([(0.012, 0.203), (0.012, 0.21), (0.007, 0.212)], claro_, 12, (0, 0.085, 0), 'z')
    p.cano([(-0.035, 0.066, 0.2), (-0.035, 0.066, 0.216), (0.035, 0.066, 0.216), (0.035, 0.066, 0.2)], 0.0045, claro_, 7, 0.01)
    perfil = [(0.18, 0.134), (0.187, 0.165), (0.17, 0.19), (0.075, 0.262), (0.02, 0.3), (-0.02, 0.345), (-0.075, 0.375), (-0.15, 0.375), (-0.182, 0.34), (-0.188, 0.134)]
    laminaFina(p, perfil, 0.4, m, lambda u, v, t: (-0.2 + t, v, u), 0.008)
    for s in (-1, 1):
        laminaFina(p, [(u * 0.72, 0.15 + (v - 0.15) * 0.74) for u, v in perfil], 0.007, claro_, lambda u, v, t, s=s: (s * (0.197 + t), v, u), 0.003)
        t = suaveFina([(0.09, 0.17), (0.02, 0.2), (-0.06, 0.24), (-0.1, 0.3), (-0.06, 0.32), (-0.03, 0.29), (-0.05, 0.265)], 2)
        p.cano([(s * 0.206, y, z) for z, y in ((q.x, q.y) for q in [Vector((a, b, 0)) for a, b, *_ in t])], 0.0035, m, 5, em='d')
    for l in range(4):
        z, y = 0.147 - l * 0.03, 0.207 + l * 0.0228
        for c in range(7):
            x = -0.147 + c * 0.0425
            cor = 'CrabRed' if c == 6 else 'EyeWhite' if (c + l) % 6 else 'DeepBlack'
            p.cano([(x, y - 0.012, z - 0.006), (x, y + 0.014, z + 0.005)], 0.003, claro_, 5, em='d')
            p.torno([(0.0125, 0), (0.0138, 0.003), (0.0125, 0.0065), (0.009, 0.0065)], lambda q, k, cor=cor: claro_ if q < 2 else cor, 10, (x, y + 0.012, z + 0.004))
    p.bloco(0.158, 0.19, -0.02, 0.19, 0.24, 0.12, m, 0.006)
    p.aneis([[(u, y, -0.095 + v) for u, v in cantosFina(w, d, 0.02, 2)] for y, w, d in ((0.368, 0.36, 0.13), (0.38, 0.375, 0.142), (0.39, 0.36, 0.13), (0.468, 0.36, 0.13), (0.476, 0.38, 0.146), (0.486, 0.38, 0.146), (0.494, 0.33, 0.11))], lambda q, k: claro_ if q in (1, 4, 5) else m)
    for s in (1, -1):
        with p.frame(0, 0, -0.095, 0 if s > 0 else 180):
            frisa(p, -0.145, 0.395, 0.145, 0.463, ((0, 0.063), (0.0, 0.069), (0.006, 0.071), (0.01, 0.066)), claro_)
            p.bloco(-0.137, 0.401, 0.06, 0.137, 0.457, 0.0665, 'Bone')
            p.texto('12,50', (0.02, 0.429, 0.0685), 0.04, 'DeepBlack', em='d')
            p.texto('$', (-0.1, 0.429, 0.0685), 0.034, 'CrabShell', em='d')
    p.torno([(0.022, 0.2), (0.024, 0.206), (0.012, 0.21), (0.012, 0.222)], claro_, 14, (0, 0.27, 0.01), 'x')
    p.cano(suaveFina([(0.215, 0.27, 0.01), (0.219, 0.3, 0.05), (0.219, 0.31, 0.09)], 2), 0.006, claro_, 8)
    p.torno([(0.008, 0.08), (0.012, 0.09), (0.013, 0.12), (0.008, 0.132)], alca_, 10, (0.215, 0.31, 0), 'z')


def tv(p, x, y, z, w=0.6, h=0.46, d=0.42, cor='WoodDark', tela='TrinitDark', acesa=False, giro=0):
    cor = {'HullRed': 'CrabShell', 'PlasterCream': 'CharFur'}.get(cor, cor)
    det = getattr(p, 'd', None) and 'd' or 'k'
    with p.frame(x, y, z, giro):
        for sx in (-1, 1):
            for sz in (-1, 1): p.cano([(sx * w * 0.42, 0, sz * d * 0.3), (sx * w * 0.36, 0.05, sz * d * 0.26)], [0.008, 0.013], 'WoodDark', 8)
        c, k_ = lambda ww, hh, r: [(u, 0.045 + (h - 0.045) / 2 + v) for u, v in cantosFina(ww, hh, r, 3)], h - 0.045
        p.aneis([[(u, v, t) for u, v in c(ww, hh, r)] for t, ww, hh, r in ((-d / 2, w * 0.5, k_ * 0.55, 0.03), (-d / 2 + 0.06, w * 0.6, k_ * 0.68, 0.03), (-d / 2 + 0.07, w * 0.95, k_ * 0.95, 0.03), (-d / 2 + 0.09, w, k_, 0.035), (d / 2 - 0.02, w, k_, 0.035), (d / 2 - 0.006, w - 0.02, k_ - 0.02, 0.03), (d / 2 - 0.006, w - 0.04, k_ - 0.04, 0.025), (d / 2 - 0.014, w - 0.044, k_ - 0.044, 0.025))], lambda q, k: 'SteelGrayDark' if q < 2 else 'Brass' if q == 5 else cor if q < 6 else 'CharFur')
        tw, th = w * 0.64, k_ - 0.1
        cxx, cy = -w / 2 + 0.035 + tw / 2, 0.045 + k_ / 2
        g = lambda ww, hh, r, t: [(cxx + u, cy + v, t) for u, v in cantosFina(ww, hh, r, 4)]
        p.aneis([g(tw + 0.03, th + 0.03, 0.06, d / 2 - 0.016), g(tw + 0.026, th + 0.026, 0.06, d / 2), g(tw + 0.008, th + 0.008, 0.055, d / 2 + 0.002), g(tw, th, 0.05, d / 2 - 0.005)], 'DeepBlack', (True, False))
        p.aneis([g(tw, th, 0.05, d / 2 - 0.005), g(tw * 0.8, th * 0.8, 0.05, d / 2 + 0.004), g(tw * 0.45, th * 0.45, 0.04, d / 2 + 0.008)], 'CoreBlue' if acesa else tela, (False, True), liso=True, em='g' if acesa else 'k')
        if not acesa: p.face([(cxx - tw * 0.3, cy + th * 0.12, d / 2 + 0.0085), (cxx - tw * 0.22, cy + th * 0.12, d / 2 + 0.0085), (cxx - tw * 0.02, cy + th * 0.34, d / 2 + 0.0075), (cxx - tw * 0.18, cy + th * 0.34, d / 2 + 0.0065)], 'VisorGlass', em=det)
        xp = w / 2 - 0.075
        for q, r in enumerate((0.03, 0.03)):
            yk = cy + th * 0.34 - q * 0.082
            p.torno([(r, d / 2 - 0.016), (r, d / 2 - 0.004), (r * 0.62, d / 2 - 0.002), (r * 0.55, d / 2 + 0.018), (r * 0.4, d / 2 + 0.02)], lambda a, k: cromado if a < 2 else 'DeepBlack', 16, (xp, yk, 0), 'z')
            p.bloco(xp - 0.002, yk, d / 2 + 0.018, xp + 0.002, yk + r * 0.42, d / 2 + 0.0215, 'EyeWhite', em=det)
        for q in range(6): p.bloco(xp - 0.04, cy - th * 0.14 - q * 0.018, d / 2 - 0.015, xp + 0.04, cy - th * 0.14 - q * 0.018 + 0.008, d / 2 - 0.008, 'WoodDark' if cor != 'WoodDark' else 'SteelGrayDark', em=det)
        for q in range(5): p.bloco(-w * 0.2, cy - 0.08 + q * 0.035, -d / 2 - 0.002, w * 0.2, cy - 0.068 + q * 0.035, -d / 2 + 0.004, 'DeepBlack', em=det)


def radio(p, x, y, z, cor='WoodLight', s=1.0, giro=0):
    cor = {'PlasterMint': 'DeepSkin', 'HullRed': 'CrabShell'}.get(cor, cor)
    madeira = cor in ('WoodLight', 'WoodDark', 'BarkDark')
    aro, tela = 'Brass' if madeira else 'WinterShade', 'MummyCloth' if madeira else 'Bone'
    d = getattr(p, 'd', None) and 'd' or 'k'
    with p.frame(x, y, z, giro, 0, 0, s):
        for sx in (-1, 1): p.bloco(sx * 0.13 - 0.03, 0, -0.06, sx * 0.13 + 0.03, 0.014, 0.06, 'Rubber', 0.006)
        cx = lambda w, h, r: [(u, 0.115 + v) for u, v in cantosFina(w, h, r, 4)]
        p.aneis([[(u, v, t) for u, v in cx(w, h, r)] for t, w, h, r in ((-0.085, 0.35, 0.18, 0.035), (-0.075, 0.374, 0.204, 0.045), (0.068, 0.374, 0.204, 0.045), (0.08, 0.364, 0.194, 0.04), (0.08, 0.34, 0.17, 0.03), (0.074, 0.336, 0.166, 0.03))], lambda q, k: aro if q == 3 else cor, liso=False)
        p.aneis([[(-0.072 + u, 0.115 + v, t) for u, v in cantosFina(w, h, 0.02, 3)] for t, w, h in ((0.072, 0.18, 0.15), (0.078, 0.176, 0.146))], tela)
        for k in range(7): p.bloco(-0.148 + k * 0.0235, 0.05, 0.077, -0.141 + k * 0.0235, 0.18, 0.083, cor if madeira else aro)
        c = (0.095, 0.142)
        p.torno([(0.05, 0.073), (0.05, 0.082), (0.045, 0.085), (0.042, 0.08)], lambda q, k: aro if q < 2 else 'CharFur', 20, (*c, 0), 'z')
        for k in range(9):
            a = math.radians(-120 + k * 30)
            u, v = math.sin(a), math.cos(a)
            p.barra((c[0] + u * 0.03, c[1] + v * 0.03, 0.0805), (c[0] + u * 0.038, c[1] + v * 0.038, 0.0805), 0.003, 0.0015, 'DeepBlack', em=d)
        p.barra((c[0], c[1], 0.0815), (c[0] + 0.022, c[1] + 0.026, 0.0815), 0.003, 0.002, 'CrabRed', em=d)
        for k in (-1, 1): p.torno([(0.017, 0.073), (0.018, 0.08), (0.0155, 0.096), (0.012, 0.099)], lambda q, w: aro if q < 1 else ('WoodDark' if madeira else 'Bone'), 14, (0.095 + k * 0.026, 0.062, 0), 'z')
        p.cano(suaveFina([(-0.12, 0.212, 0), (-0.11, 0.236, 0), (0, 0.247, 0), (0.11, 0.236, 0), (0.12, 0.212, 0)], 3), 0.0065, 'WoodDark' if madeira else aro, 8)
        p.cano([(0.15, 0.2, -0.07), (0.15, 0.222, -0.07), (-0.1, 0.262, -0.07)], [0.004, 0.0035, 0.002], cromado, 6)


@fino('com_tv', 0.60, 0.45, 0.80, onde='tampo', variantes=3, familia='meridiano')
def televisao(p, rng, i):
    tv(p, 0, 0, 0, cor=('WoodDark', 'CrabShell', 'DeepSkin')[i])
    p.torno([(0.05, 0.455), (0.05, 0.468), (0.035, 0.482), (0.012, 0.49)], 'DeepBlack', 14, (0, 0, -0.05))
    for s, a in ((-1, 0.2), (1, 0.15)):
        p.cano([(s * 0.008, 0.484, -0.05), (s * a, 0.79, -0.06)], [0.0045, 0.002], cromado, 6)
        p.torno([(0.0045, 0.785), (0.006, 0.79), (0.002, 0.797)], cromado, 6, (s * a, 0, -0.06), em='d')


@fino('com_radio', 0.38, 0.19, 0.27, onde='tampo', variantes=3, familia='meridiano')
def radinho(p, rng, i): radio(p, 0, 0, 0, ('WoodLight', 'CrabShell', 'DeepSkin')[i])


@mer('com_estante_tv', 1.90, 0.53, 2.08, frente=0.7, variantes=2)
def estanteTv(p, rng, i):
    w, d = 1.9, 0.52
    for s in (-1, 0, 1): p.bloco(s * (w / 2 - 0.02) - 0.02, 0, -d / 2, s * (w / 2 - 0.02) + 0.02, 2.08, d / 2, 'WoodLight', 0.008)
    p.bloco(-w / 2 + 0.006, 0.02, -d / 2 + 0.006, w / 2 - 0.006, 2.03, -d / 2 + 0.02, 'PlasterCream')
    for y in (0.1, 0.72, 1.34, 2.04): p.bloco(-w / 2 + 0.01, y - 0.035, -d / 2 + 0.02, w / 2 - 0.01, y, d / 2 - 0.01, 'WoodLight')
    for l, y in enumerate((0.1, 0.72, 1.34)):
        for c in (-1, 1):
            x = c * 0.47
            if (l * 2 + (c > 0) + i) % 5 != 3: tv(p, x, y, 0.02, 0.64 if l == 0 else 0.56, 0.5 if l == 0 else 0.44, 0.4, ('WoodDark', 'PlasterCream', 'HullRed', 'BarkDark')[(l + (c > 0) * 2 + i) % 4], giro=rng.uniform(-5, 5))
            else:
                for q in range(2): radio(p, x - 0.21 + q * 0.42, y, 0.06, ('PlasterMint', 'WoodDark')[q], giro=rng.uniform(-8, 8))


@mer('com_bancada_radio', 1.86, 0.74, 1.60, frente=0.7, tampos=[(0.86, 0.3, 0.9, -0.1, 0.36)])
def bancadaRadio(p, rng, i):
    w, d = 1.86, 0.74
    pes(p, w, d, 0.8, 'WoodDark', 0.08)
    p.bloco(-w / 2, 0.8, -d / 2, w / 2, 0.86, d / 2, 'PlankLight', 0.01)
    p.bloco(-w / 2 + 0.05, 0.22, -d / 2 + 0.05, w / 2 - 0.05, 0.25, d / 2 - 0.1, 'PlankLight')
    p.bloco(-w / 2, 0.86, -d / 2, w / 2, 1.6, -d / 2 + 0.03, 'WoodLight')
    with p.frame(-0.45, 0.86, -0.02, 14):
        p.bloco(-0.3, 0, -0.16, 0.3, 0.04, 0.16, 'MetalLight')
        p.bloco(-0.3, 0.04, 0.12, 0.3, 0.44, 0.15, 'WoodDark')
        p.aneis([[(math.cos(a) * r, 0.24 + math.sin(a) * r * 0.75, z) for a in (math.tau * k / 10 for k in range(10))] for z, r in ((0.12, 0.2), (0.04, 0.17), (-0.08, 0.05), (-0.17, 0.04))], 'SteelGrayDark', liso=True)
        for k in range(5): p.torno([(0.018, 0.04), (0.018, 0.11), (0.006, 0.13)], ('Brass', 'WaterShallow')[k % 2], 8, (-0.24 + k * 0.1, 0, -0.1))
        p.cano([(-0.1, 0.26, -0.16), (0.1, 0.3, -0.24), (0.24, 0.035, -0.12)], 0.008, 'HullRed', 5, 0.08)
    for k in range(6):
        x = -0.75 + k * 0.17
        p.torno([(0.008, 1.5), (0.008, 1.52)], 'MetalDark', 6, (x, 0, -d / 2 + 0.035))
        p.bloco(x - 0.012, 1.36, -d / 2 + 0.03, x + 0.012, 1.5, -d / 2 + 0.05, ('HullRed', 'ClothYellow', 'ClothBlue')[k % 3])
        p.bloco(x - 0.005, 1.2, -d / 2 + 0.034, x + 0.005, 1.36, -d / 2 + 0.044, 'MetalLight')
    p.bloco(0.3, 1.2, -d / 2 + 0.03, w / 2 - 0.02, 1.23, -d / 2 + 0.2, 'WoodDark')
    for k in range(5): p.bloco(0.32 + k * 0.115, 1.23, -d / 2 + 0.04, 0.42 + k * 0.115, 1.33 + 0.03 * (k % 2), -d / 2 + 0.17, ('PlasterMint', 'ClothOrange', 'PlasterCream')[k % 3])
    p.torno([(0.05, 0.86), (0.05, 0.875), (0.012, 0.88), (0.02, 1.0)], 'MetalDark', 8, (0.18, 0, 0.12))
    p.barra((0.18, 0.99, 0.1), (0.2, 1.06, 0.2), 0.02, 0.02, 'HullRed')
    radio(p, -0.5, 0.25, 0, 'BarkDark')
    tv(p, 0.35, 0.25, 0, 0.56, 0.42, 0.4, 'PlasterCream')


@fino('com_espreguicadeira', 0.68, 1.88, 0.94, variantes=4, familia='meridiano', fora=True)
def espreguicadeira(p, rng, i):
    a, b, m = (('BossReserved07', 'CharLace', 'WoodLight'), ('BlossomYellow', 'CharLace', 'BirchBark'), ('CrabShell', 'CharLace', 'WoodLight'), ('LabTeal', 'Bone', 'RoofShingle'))[i]
    for s in (-1, 1):
        x = s * 0.31
        varreFina(p, [(x, 0.3, 0.935), (x, 0.3, 0.0), (x, 0.3, -0.62)], 0.035, 0.055, m)
        for z, k in ((0.78, 0.03), (-0.5, -0.04)):
            varreFina(p, [(x * 0.995, 0.012, z + k), (x * 0.965, 0.29, z)], 0.032, 0.05, m, escala=lambda t: 0.8 + 0.25 * t)
            p.torno([(0.011, 0), (0.008, 0.006)] if s > 0 else [(0.008, -0.006), (0.011, 0)], 'Brass', 10, (s * 0.3275, 0.3, z), 'x', em='d')
        x = s * 0.268
        varreFina(p, [(x, 0.325, -0.36), (x, 0.62, -0.66), (x, 0.915, -0.925)], 0.028, 0.045, m)
        varreFina(p, [(s * 0.288, 0.315, -0.59), (s * 0.288, 0.575, -0.622)], 0.012, 0.03, m)
        p.torno([(0.012, -0.03), (0.012, 0.03)], 'Brass', 10, (s * 0.285, 0.335, -0.36), 'x', em='d')
        varreFina(p, suaveFina([(s * 0.325, 0.32, 0.12), (s * 0.325, 0.43, 0.13), (s * 0.325, 0.485, 0.02), (s * 0.325, 0.49, -0.25), (s * 0.325, 0.47, -0.44), (s * 0.325, 0.32, -0.46)], 2), 0.026, 0.03, m)
    for y, z in ((0.3, 0.92), (0.3, -0.61), (0.15, 0.795), (0.15, -0.52)): p.cano([(-0.305, y, z), (0.305, y, z)], 0.0135, m, 8)
    p.cano([(-0.265, 0.9, -0.912), (0.265, 0.9, -0.912)], 0.0135, m, 8)
    for k in range(6): varreFina(p, [(-0.3, 0.322, 0.84 - k * 0.22), (0.3, 0.322, 0.84 - k * 0.22)], 0.055, 0.014, m, (0, 0, 1))
    for k in range(5):
        t = 0.12 + k * 0.19
        varreFina(p, [(-0.262, 0.335 + 0.59 * t, -0.36 - 0.565 * t), (0.262, 0.335 + 0.59 * t, -0.36 - 0.565 * t)], 0.05, 0.012, m, (0, 0.72, -0.69))
    def colchao(pts, larg, gomos, cores):
        n = len(pts)
        for g in range(gomos):
            u0, u1 = g / gomos, (g + 1) / gomos
            ponto = lambda t: Vector(pts[0]).lerp(Vector(pts[1]), t)
            d = (Vector(pts[1]) - Vector(pts[0])).normalized()
            nor = Vector((1, 0, 0)).cross(d) * -1
            if nor.y < 0: nor = -nor
            linhas = []
            for q, (t, h) in enumerate(((0.0, 0.034), (0.1, 0.058), (0.3, 0.07), (0.7, 0.07), (0.9, 0.058), (1.0, 0.034))):
                c = ponto(u0 + (u1 - u0) * t)
                linhas.append([tuple(c + Vector((sx * larg / 2 * f, 0, 0)) + nor * (h * v)) for sx, f, v in ((-1, 0.97, 0.0), (1, 0.97, 0.0), (1, 1.0, 0.35), (1, 0.985, 0.75), (1, 0.9, 1.0), (0, 0.0, 1.06), (-1, 0.9, 1.0), (-1, 0.985, 0.75), (-1, 1.0, 0.35))])
            p.aneis(linhas, cores[g % 2], liso=True)
    colchao(((0, 0.33, 0.93), (0, 0.33, -0.33)), 0.55, 10, (a, b))
    colchao(((0, 0.35, -0.345), (0, 0.915, -0.888)), 0.5, 6, (a, b))
    with p.frame(0, 0.845, -0.735, 0, 46): p.almofada((0, 0.05, 0), 0.4, 0.1, 0.2, b, nx=5, nz=4)


def gomos(p, y, r, h, n, cores, abas=0.14):
    for k in range(n):
        a, b = math.tau * k / n, math.tau * (k + 1) / n
        q = lambda t, f, v: (math.cos(t) * r * f, y + v, math.sin(t) * r * f)
        meio = (a + b) / 2
        c = cores[k % len(cores)]
        for lado in (0, 1):
            e = -0.02 * lado
            f0, f1, f2 = (q(a, 0.02, h + e), q(a, 0.55, h * 0.58 + e), q(a, 1.0, e)), (q(b, 0.02, h + e), q(b, 0.55, h * 0.58 + e), q(b, 1.0, e)), None
            for u, v in ((0, 1), (1, 2)):
                pts = [f0[u], f0[v], f1[v], f1[u]]
                p.face(pts[::-1] if lado == 0 else pts, c)
            s = [q(a, 1.0, e), q(a, 1.0, -abas * 0.6), q(meio, 0.985, -abas), q(b, 1.0, -abas * 0.6), q(b, 1.0, e)]
            p.face(s[::-1] if lado == 0 else s, c)


@fino('com_guarda_sol', 2.60, 2.60, 2.55, solido=[(-0.24, 0, -0.24, 0.24, 0.3, 0.24), (-0.05, 0.3, -0.05, 0.05, 2.3, 0.05)], centra='', variantes=4, familia='meridiano', fora=True)
def guardaSol(p, rng, i):
    a, b = (('CrabShell', 'CharLace'), ('BossReserved07', 'CharLace'), ('BlossomYellow', 'CharLace'), ('LabTeal', 'CharFur'))[i]
    p.torno([(0.235, 0), (0.24, 0.015), (0.24, 0.06), (0.22, 0.08), (0.09, 0.1), (0.05, 0.13), (0.045, 0.29), (0.04, 0.3)], lambda q, k: 'Concrete' if q < 4 else 'SteelGrayDark', 24)
    p.cano([(0.035, 0.24, 0), (0.085, 0.24, 0)], 0.007, 'SteelGrayLight', 8, em='d')
    p.torno([(0.02, 0.08), (0.02, 0.095)], 'SteelGrayLight', 12, (0, 0.24, 0), 'x', em='d')
    p.torno([(0.027, 0.1), (0.027, 1.18), (0.033, 1.185), (0.033, 1.23), (0.024, 1.235), (0.024, 2.46)], lambda q, k: 'Brass' if 0 < q < 4 else 'WoodLight', 14)
    n, m, R = 8, 4, 1.28
    perfil = ((0.045, 2.465), (0.32, 2.42), (0.66, 2.33), (0.98, 2.215), (R, 2.075))
    def ponto(r, y, k, s, dentro=0.0):
        a0, a1 = math.tau * k / n, math.tau * (k + 1) / n
        t = s / m
        cor_ = math.cos(math.pi / n) / math.cos((t - 0.5) * math.tau / n)
        ang = a0 + (a1 - a0) * t
        cai = -0.055 * math.sin(math.pi * t) * (r / R) ** 1.5
        return (math.cos(ang) * r * cor_, y + cai - dentro, math.sin(ang) * r * cor_)
    for k in range(n):
        cor = (a, b)[k % 2]
        p.folha([[ponto(r, y, k, s) for s in range(m + 1)] for r, y in perfil], cor, 0.007)
        aba = lambda s, h: (lambda q: (q[0] * 1.003, q[1] - h * (0.65 + 0.35 * math.sin(math.pi * s / m)), q[2] * 1.003))(ponto(R, 2.075, k, s))
        p.folha([[aba(s, h) for s in range(m + 1)] for h in (-0.002, 0.07, 0.155)], cor, 0.006)
        p.folha([[tuple(c * (1.004 if q != 1 else 1) for q, c in enumerate(aba(s, h))) for s in range(m + 1)] for h in (0.13, 0.156)], (b, a)[k % 2], 0.008, em='d')
        ang = math.tau * k / n
        c, s_ = math.cos(ang), math.sin(ang)
        vara = [(c * r, y - 0.018, s_ * r) for r, y in perfil]
        p.cano(vara, 0.0075, 'WoodLight', 6)
        p.cano([(c * 0.035, 1.92, s_ * 0.035), (c * 0.62, 2.324, s_ * 0.62)], 0.0065, 'WoodLight', 6)
        p.torno([(0.012, -0.014), (0.015, 0), (0.012, 0.014)], 'Brass', 8, (c * 0.62, 2.322, s_ * 0.62), em='d')
    p.torno([(0.028, 1.86), (0.045, 1.87), (0.045, 1.94), (0.028, 1.95)], 'Brass', 14)
    p.torno([(0.05, 2.43), (0.055, 2.47), (0.04, 2.485), (0.016, 2.492), (0.024, 2.515), (0.018, 2.538), (0.003, 2.55)], 'Brass', 14)


@fino('com_mesa_bar', 0.72, 0.72, 0.74, tampos=[(0.74, -0.34, 0.34, -0.34, 0.34)], variantes=4, familia='meridiano')
def mesaBar(p, rng, i):
    cor, ferro = ('ClothYellow', 'HullRed', 'PaintGreen', 'WoodLight')[i], 'SteelGrayDark' if i == 3 else 'SteelGrayLight'
    for s in (-1, 1):
        varreFina(p, [(s * 0.3, 0.012, 0.28), (s * 0.3, 0.36, 0.005), (s * 0.3, 0.7, -0.265)], 0.012, 0.03, ferro)
        varreFina(p, [(s * 0.284, 0.012, -0.28), (s * 0.284, 0.36, -0.005), (s * 0.284, 0.7, 0.265)], 0.012, 0.03, ferro)
        p.cano([(s * 0.27, 0.358, 0), (s * 0.312, 0.358, 0)], 0.009, 'Brass', 8)
        varreFina(p, [(s * 0.29, 0.695, -0.33), (s * 0.29, 0.695, 0.33)], 0.03, 0.02, ferro)
        for z, x in ((0.28, 0.3), (-0.28, 0.284)): p.bloco(s * x - 0.012, 0, z - 0.022, s * x + 0.012, 0.018, z + 0.022, 'Rubber', 0.006)
    for y, z, x in ((0.13, 0.187, 0.3), (0.13, -0.187, 0.284)): p.cano([(-x, y, z), (x, y, z)], 0.009, ferro, 8)
    if i < 2:
        linhas = [[(u, y, v) for u, v in cantosFina(0.72 - e, 0.72 - e, 0.05, 3)] for y, e in ((0.702, 0.02), (0.7, 0.0), (0.706, -0.0), (0.732, 0.0), (0.74, 0.012), (0.74, 0.034), (0.735, 0.042))]
        p.aneis(linhas, lambda q, k: ferro if q in (3, 4) else cor, liso=False)
        aro = [(math.cos(math.tau * k / 28), math.sin(math.tau * k / 28)) for k in range(28)]
        for r0, r1, c in ((0.195, 0.215, 'EyeWhite'), (0.18, 0.195, cor)):
            for k in range(28): p.face([(aro[k][0] * r0, 0.7393, -aro[k][1] * r0), (aro[k][0] * r1, 0.7393, -aro[k][1] * r1), (aro[(k + 1) % 28][0] * r1, 0.7393, -aro[(k + 1) % 28][1] * r1), (aro[(k + 1) % 28][0] * r0, 0.7393, -aro[(k + 1) % 28][1] * r0)], c, 'd')
        p.face([(u * 0.18, 0.7393, -v * 0.18) for u, v in aro], 'EyeWhite', 'd')
        with p.frame(0, 0.741, 0, 0, -90):
            p.texto('GELADA', (0, 0.012, 0), 0.062, cor, largura=0.29, em='d')
            p.texto('DO CAIS', (0, -0.062, 0), 0.028, 'DeepBlue', largura=0.2, em='d')
            for s in (-1, 1): p.face([(s * 0.05 - 0.05, 0.075, 0), (s * 0.05 + 0.05, 0.075, 0), (s * 0.05 + 0.03, 0.085, 0), (s * 0.05 - 0.03, 0.085, 0)], 'DeepBlue', 'd')
    else:
        for k in range(8):
            z = -0.3115 + k * 0.089
            varreFina(p, [(-0.36, 0.7275, z), (0.36, 0.7275, z)], 0.081, 0.025, cor if (k + i) % 5 else 'LogLight' if i == 3 else cor, (0, 0, 1), 0.006)
            for s in (-1, 1): prego(p, s * 0.29, 0.7395, z, 0.006, cromado, 'y', 0.002)


@fino('com_cadeira_bar', 0.44, 0.48, 0.84, familia='assento', variantes=4)
def cadeiraBar(p, rng, i):
    cor = ('ClothYellow', 'HullRed', 'PaintGreen', 'WoodLight')[i]
    ferro = 'SteelGrayDark' if i == 3 else 'SteelGrayLight'
    for s in (-1, 1):
        varreFina(p, suaveFina([(s * 0.2, 0.011, 0.215), (s * 0.2, 0.22, 0.1), (s * 0.2, 0.44, -0.035), (s * 0.2, 0.62, -0.15), (s * 0.2, 0.83, -0.225)], 2), 0.012, 0.028, ferro)
        varreFina(p, [(s * 0.184, 0.011, -0.215), (s * 0.184, 0.2, -0.05), (s * 0.184, 0.438, 0.165)], 0.012, 0.028, ferro)
        varreFina(p, [(s * 0.17, 0.438, 0.185), (s * 0.17, 0.444, 0.05), (s * 0.17, 0.44, -0.165)], 0.01, 0.024, ferro)
        p.cano([(s * 0.162, 0.268, 0.01), (s * 0.209, 0.268, 0.01)], 0.007, 'Brass', 8)
        p.cano([(s * 0.162, 0.44, -0.035), (s * 0.211, 0.44, -0.035)], 0.007, 'Brass', 8)
        for z in (0.215, -0.215): p.bloco(s * (0.2 if z > 0 else 0.184) - 0.011, 0, z - 0.02, s * (0.2 if z > 0 else 0.184) + 0.011, 0.016, z + 0.018, 'Rubber', 0.006)
    p.cano([(-0.2, 0.12, 0.158), (0.2, 0.12, 0.158)], 0.0075, ferro, 8)
    p.cano([(-0.184, 0.12, -0.118), (0.184, 0.12, -0.118)], 0.0075, ferro, 8)
    p.cano([(-0.184, 0.42, 0.149), (0.184, 0.42, 0.149)], 0.0075, ferro, 8)
    for k in range(5):
        z = 0.176 - k * 0.083
        y = 0.459 - 0.006 * math.sin(math.pi * k / 4) - (0.006 if k == 0 else 0)
        varreFina(p, [(x, y - 0.006 * (1 - (x / 0.2) ** 2), z) for x in (-0.205, -0.1, 0.0, 0.1, 0.205)], 0.072, 0.017, cor, (0, 0.12 if k == 0 else 0, -1), 0.005)
        for s in (-1, 1): prego(p, s * 0.17, y + 0.0065, z, 0.0055, cromado, 'y', 0.003)
    for y, z, h in ((0.655, -0.168, 0.075), (0.765, -0.206, 0.085)):
        varreFina(p, [(x, y, z - 0.028 * (1 - (x / 0.2) ** 2) + 0.014) for x in (-0.205, -0.14, -0.07, 0.0, 0.07, 0.14, 0.205)], h, 0.015, cor, (0, 1, -0.32), 0.005)
        for s in (-1, 1): prego(p, s * 0.2, y, z + 0.021, 0.006, cromado, 'z', 0.004)


@mer('com_garrafeira', 2.00, 0.41, 2.20, frente=0.6, variantes=2)
def garrafeira(p, rng, i):
    p.bloco(-1.0, 0, -0.19, 1.0, 0.92, 0.17, 'WoodDark', 0.01)
    for k in range(4):
        p.bloco(-0.97 + k * 0.49, 0.08, 0.17, -0.5 + k * 0.49, 0.84, 0.186, 'WoodLight', 0.008)
        p.torno([(0.014, 0.186), (0.014, 0.205)], 'Brass', 6, (-0.55 + k * 0.49, 0.48, 0), 'z')
    p.bloco(-1.0, 0.92, -0.19, 1.0, 0.96, 0.19, 'Marble')
    p.bloco(-0.994, 0.96, -0.184, 0.994, 2.14, -0.165, 'WoodLight')
    p.bloco(-0.9, 1.0, -0.166, 0.9, 2.06, -0.16, 'PlasterSky')
    for s in (-1, 1): p.bloco(s * 0.98 - 0.02, 0.96, -0.19, s * 0.98 + 0.02, 2.14, 0.12, 'WoodDark')
    p.bloco(-1.0, 2.14, -0.2, 1.0, 2.2, 0.15, 'WoodDark')
    cores = ('LeafDark', 'BarkDark', 'ClothOrange', 'WaterShallow', 'HullRed', 'BrassDark', 'PlasterCream')
    for l, y in enumerate((0.96, 1.36, 1.74)):
        if l: p.bloco(-0.96, y - 0.025, -0.16, 0.96, y, 0.1, 'WoodDark')
        x = -0.88
        while x < 0.9:
            if rng.random() > 0.14: garrafa(p, x, y, -0.02 + rng.uniform(-0.03, 0.04), cores[int(rng.random() * 7)], rng.uniform(0.92, 1.2), rng.choice(('PlasterCream', 'PlasterWhite', 'ClothYellow', None)))
            x += 0.12


@mer('com_carrinho_mala', 1.14, 0.64, 1.79, variantes=2)
def carrinhoMala(p, rng, i):
    p.bloco(-0.55, 0.16, -0.3, 0.55, 0.21, 0.3, 'ClothRed', 0.012)
    p.bloco(-0.57, 0.15, -0.32, 0.57, 0.19, 0.32, 'Brass', 0.01)
    for sx in (-1, 1):
        for sz in (-1, 1): p.torno([(0.07, -0.02), (0.07, 0.02)], 'Rubber', 12, (sx * 0.45, 0.07, sz * 0.24), 'x')
        for sz in (-1, 1): p.bloco(sx * 0.45 - 0.035, 0.05, sz * 0.24 - 0.022, sx * 0.45 - 0.02, 0.17, sz * 0.24 + 0.022, 'SteelGrayDark')
        p.cano([(sx * 0.53, 0.19, -0.28), (sx * 0.53, 1.3, -0.28), (sx * 0.4, 1.68, -0.12), (0, 1.8, 0), (-sx * 0.4, 1.68, 0.12), (-sx * 0.53, 1.3, 0.28), (-sx * 0.53, 0.19, 0.28)], 0.018, 'Brass', 8, 0.2)
    for x, y, z, w, h, d, cor in ((-0.18, 0.21, 0, 0.62, 0.26, 0.42, 'ClothBrown'), (-0.22, 0.47, 0.02, 0.5, 0.2, 0.36, 'ClothBlue'), (0.33, 0.21, 0, 0.22, 0.52, 0.4, 'BarkDark')):
        p.bloco(x - w / 2, y, z - d / 2, x + w / 2, y + h, z + d / 2, cor, 0.025)
        for s in (-1, 1): p.bloco(x + s * w * 0.28 - 0.02, y - 0.001, z - d / 2 - 0.004, x + s * w * 0.28 + 0.02, y + h + 0.004, z + d / 2 + 0.004, 'Leather')


@mer('com_sineta', 0.12, 0.12, 0.09, onde='tampo')
def sineta(p, rng, i):
    p.torno([(0.058, 0), (0.058, 0.014), (0.05, 0.016)], 'WoodDark', 12)
    p.torno([(0.05, 0.022), (0.046, 0.045), (0.026, 0.066), (0.004, 0.072)], 'Brass', 12)
    p.torno([(0.006, 0.07), (0.009, 0.082), (0.004, 0.09)], 'Brass', 6)


@mer('com_tecidos', 1.60, 0.48, 2.01, frente=0.7, variantes=2)
def tecidos(p, rng, i):
    w, d = 1.6, 0.48
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.02) - 0.02, 0, -d / 2, s * (w / 2 - 0.02) + 0.02, 2.0, d / 2 - 0.04, 'WoodDark')
    p.bloco(-w / 2 + 0.006, 0.006, -d / 2 + 0.006, w / 2 - 0.006, 1.99, -d / 2 + 0.02, 'WoodLight')
    cores = ('ClothRed', 'PlasterSky', 'ClothYellow', 'PlasterMint', 'ClothPink', 'ClothNavy', 'ClothOrange', 'PlasterCream', 'LabTeal', 'ClothGreen')
    for l in range(5):
        y = 0.08 + l * 0.38
        p.bloco(-w / 2 + 0.04, y - 0.035, -d / 2 + 0.02, w / 2 - 0.04, y, d / 2 - 0.05, 'WoodDark')
        n = 9
        for k in range(n):
            if rng.random() < 0.08: continue
            x, cor = -0.7 + k * 0.175, cores[(k * 3 + l * 4 + i) % 10]
            p.torno([(0.078, -0.17), (0.078, 0.22)], cor, 7, (x, y + 0.08, 0), 'z', tampas=(False, True))
            p.torno([(0.024, 0.2), (0.024, 0.235)], 'PlasterCream', 5, (x, y + 0.08, 0), 'z', tampas=(False, True))
            if k % 2 and l < 4 and rng.random() < 0.8: p.torno([(0.068, -0.18), (0.068, 0.17)], cores[(k + l * 5) % 10], 7, (x - 0.087, y + 0.205, 0), 'z', tampas=(False, True))
    p.bloco(-w / 2, 1.96, -d / 2, w / 2, 2.01, d / 2 - 0.03, 'WoodDark')


@mer('com_costura', 1.00, 0.54, 1.07, frente=0.7)
def costura(p, rng, i):
    for s in (-1, 1):
        for z in (-0.2, 0.2): p.barra((s * 0.42, 0, z), (s * 0.36, 0.7, z * 0.5), 0.03, 0.03, 'MetalDark')
        p.barra((s * 0.39, 0.35, -0.15), (s * 0.39, 0.35, 0.15), 0.025, 0.025, 'MetalDark')
    p.torno([(0.17, -0.012), (0.17, 0.012)], 'MetalDark', 14, (0.3, 0.38, 0), 'x')
    p.bloco(-0.22, 0.1, -0.12, 0.2, 0.125, 0.14, 'MetalDark')
    for s in (-1, 1): p.barra((s * 0.411, 0.112, -0.19), (s * 0.411, 0.112, 0.19), 0.022, 0.022, 'MetalDark')
    p.cano([(-0.411, 0.112, 0.01), (0.411, 0.112, 0.01)], 0.011, 'MetalDark', 6)
    p.cano([(0.39, 0.38, 0), (0.27, 0.38, 0)], 0.014, 'MetalLight', 6)
    p.cano([(0.19, 0.12, 0.1), (0.275, 0.42, 0.1)], 0.008, 'MetalLight', 5)
    p.bloco(-0.5, 0.7, -0.26, 0.5, 0.75, 0.26, 'WoodLight', 0.01)
    p.bloco(-0.24, 0.75, -0.09, 0.26, 0.785, 0.09, 'ClothBlack', 0.01)
    p.bloco(0.13, 0.785, -0.055, 0.25, 0.97, 0.055, 'ClothBlack', 0.015)
    p.bloco(-0.22, 0.94, -0.05, 0.25, 1.03, 0.05, 'ClothBlack', 0.02)
    p.bloco(-0.22, 0.83, -0.04, -0.13, 0.95, 0.04, 'ClothBlack', 0.012)
    p.torno([(0.065, 0.25), (0.065, 0.275)], 'MetalLight', 12, (0, 0.96, 0), 'x')
    p.torno([(0.02, 1.03), (0.02, 1.06)], 'ClothRed', 8, (0.1, 0, 0))
    p.folha([[(x, y, z) for x in (-0.46, -0.3, -0.12)] for y, z in ((0.754, -0.2), (0.8, 0.02), (0.76, 0.2), (0.7, 0.275), (0.5, 0.28))], 'PlasterSky')


@mer('com_boia', 0.77, 0.14, 0.77, onde='parede', solido=None)
def boia(p, rng, i):
    c = 0.4
    for k in range(4):
        for cor, a0, n in (('EyeWhite', 0, 4), ('HullRed', 58, 2)):
            graus = [k * 90 + a0 + q * (58 / 4 if n == 4 else 32 / 2) for q in range(n + 1)]
            p.aneis([[(math.cos(math.radians(g)) * (0.31 + math.cos(t) * 0.075), c + math.sin(math.radians(g)) * (0.31 + math.cos(t) * 0.075), 0.072 + math.sin(t) * 0.07) for t in (math.tau * w / 8 for w in range(8))] for g in graus], cor, liso=True)


@mer('com_peixe_parede', 1.24, 0.21, 0.58, onde='parede', solido=None)
def peixeParede(p, rng, i):
    fm.livre(p)
    placa = lambda f, z: [(x * f, 0.29 + (y - 0.29) * f, z) for x, y in ((-0.5, 0.05), (0.5, 0.05), (0.53, 0.11), (0.58, 0.14), (0.58, 0.44), (0.53, 0.47), (0.5, 0.53), (-0.5, 0.53), (-0.53, 0.47), (-0.58, 0.44), (-0.58, 0.14), (-0.53, 0.11))]
    p.aneis([placa(1, 0), placa(1, 0.018), placa(0.975, 0.03), placa(0.93, 0.032), placa(0.915, 0.042)], lambda a, k: 'BarkDark' if a in (1, 2) else 'WoodDark', (True, True), False)
    fm.chanfrado(p, -0.1, 0.075, 0.036, 0.1, 0.12, 0.05, 'AgedGold', 0.004)
    p.texto('1962', (0, 0.0975, 0.0512), 0.026, 'BarkDark')
    for x in (-0.12, 0.14): p.cano([(x, 0.3, 0.035), (x, 0.3, 0.1)], 0.014, 'BrassDark', 8)
    y = lambda x: 0.33 - 0.12 * (x - 0.05) ** 2 + 0.03 * x
    corpo = fm.seccoes([((-0.4, y(-0.4), 0.125), 0.012, 0.018), ((-0.3, y(-0.3), 0.125), 0.025, 0.036), ((-0.12, y(-0.12), 0.125), 0.047, 0.078), ((0.08, y(0.08), 0.125), 0.06, 0.1, 0.098), ((0.24, y(0.24), 0.125), 0.055, 0.09, 0.08), ((0.35, y(0.35), 0.125), 0.036, 0.05, 0.05), ((0.42, y(0.42), 0.125), 0.018, 0.021), ((0.52, y(0.52), 0.125), 0.008, 0.009), ((0.615, y(0.615), 0.125), 0.002, 0.002)], 2)
    fm.pele(p, corpo, lambda a, k: 'BossReserved02' if 2 <= k <= 5 else 'EyeWhite' if 9 <= k <= 14 else 'BossReserved07' if a % 3 else 'PlasterSky', 16)
    vela_ = [(-0.24, 0.02), (-0.16, 0.05), (-0.06, 0.085), (0.04, 0.12), (0.13, 0.16), (0.2, 0.18), (0.25, 0.1)]
    fm.lamina(p, [[(x, y(x) + (0.045 if x < -0.15 else 0.07 if x < 0.0 else 0.088), 0.125), (x - 0.02, y(x) + 0.07 + h, 0.125)] for x, h in vela_], 'SlimeDark')
    for x, h in vela_: p.cano([(x, y(x) + 0.05, 0.125), (x - 0.02, y(x) + 0.072 + h, 0.125)], [0.0035, 0.0015], 'BossReserved02', 5, em='d')
    for s in (-1, 1):
        o = Vector((-0.39, y(-0.4), 0.125))
        fm.lamina(p, [[o + Vector((0.03, 0, 0)), o + Vector((0, s * 0.012, 0))], [o + Vector((-0.045, s * 0.06, 0)), o + Vector((-0.05, s * 0.1, 0))], [o + Vector((-0.09, s * 0.14, 0)), o + Vector((-0.115, s * 0.165, 0))], [o + Vector((-0.17, s * 0.215, 0.0))]], 'BossReserved02')
    fm.lamina(p, [[(0.24, y(0.24) - 0.05, 0.178), (0.2, y(0.2) - 0.06, 0.178)], [(0.14, y(0.14) - 0.11, 0.2), (0.12, y(0.12) - 0.1, 0.198)], [(0.04, y(0.04) - 0.145, 0.205)]], 'BossReserved02')
    fm.lamina(p, [[(-0.1, y(-0.1) - 0.07, 0.125), (-0.16, y(-0.16) - 0.055, 0.125)], [(-0.19, y(-0.19) - 0.13, 0.125)]], 'SlimeDark')
    with p.frame(0.345, y(0.345) + 0.014, 0.16):
        p.torno([(0.015, -0.01), (0.015, 0.003), (0.011, 0.006)], 'Gold', 14, eixo='z')
        p.torno([(0.0085, 0.004), (0.006, 0.0085)], 'EyeBlack', 10, eixo='z')
    p.cano([(0.285, y(0.29) + 0.055, 0.15), (0.265, y(0.27), 0.178), (0.285, y(0.29) - 0.052, 0.152)], [0.003, 0.004, 0.002], 'BossReserved02', 5)
    p.cano([(0.5, y(0.5) - 0.006, 0.13), (0.42, y(0.42) - 0.012, 0.142), (0.37, y(0.37) - 0.02, 0.154)], [0.0015, 0.003, 0.002], 'BossReserved02', 5)


@mer('com_ar', 0.64, 0.43, 0.44, onde='parede', solido=None)
def arCondicionado(p, rng, i):
    p.bloco(-0.32, 0.03, 0, 0.32, 0.42, 0.4, 'KhakiLight', 0.015)
    p.bloco(-0.28, 0.07, 0.4, 0.28, 0.38, 0.406, 'SteelGrayDark')
    for k in range(8): p.bloco(-0.28, 0.085 + k * 0.037, 0.405, 0.28, 0.1 + k * 0.037, 0.425, 'KhakiLight')
    for s in (-1, 1): p.barra((s * 0.25, 0.03, 0.36), (s * 0.25, 0.0, 0.0), 0.03, 0.03, 'MetalDark')


@refaz('com_antena', 1.00, 1.40, 3.04, 'antena de TV alta com estais', centra='', solido=[(-0.05, 0, -0.05, 0.05, 3.0, 0.05)], familia='meridiano', variantes=2)
def antenaTv(p, rng, i):
    p.torno([(0.1, 0), (0.1, 0.014), (0.034, 0.02), (0.034, 0.16), (0.022, 0.17), (0.022, 1.7), (0.027, 1.705), (0.027, 1.78), (0.018, 1.785), (0.017, 3.0), (0.008, 3.04)], 'SteelGrayLight', 8)
    antenaEspinha(p, 2.84, -0.7, 0.7, 8, 0.5, 0.2, 'SteelGrayLight')
    antenaEspinha(p, 2.42, -0.36, 0.42, 5, 0.26, 0.14, 'SteelGrayLight')
    for y in (2.84, 2.42): p.bloco(-0.03, y - 0.04, -0.034, 0.03, y + 0.03, 0.034, 'SteelGrayDark')
    p.torno([(0.032, 2.0), (0.045, 2.01), (0.045, 2.025), (0.03, 2.035)], 'SteelGrayDark', 8)
    for k in range(3):
        a = math.tau * k / 3 + 0.5
        u, v = math.cos(a), math.sin(a)
        p.cano([(u * 0.04, 2.015, v * 0.04), (u * 0.44, 0.05, v * 0.44)], 0.0055, 'MetalDark', 5)
        p.torno([(0.035, 0), (0.035, 0.01), (0.014, 0.018), (0.012, 0.06)], 'SteelGrayDark', 8, (u * 0.44, 0, v * 0.44))
    if i:
        with p.frame(0, 1.35, 0.03, 0, -30):
            p.torno([(0.04, 0.02), (0.18, 0.05), (0.3, 0.12), (0.305, 0.13), (0.18, 0.066), (0.04, 0.036)], 'EyeWhite', 18, (0, 0, 0), 'z')
            for g in (0, 120, 240): p.cano([(math.cos(math.radians(g)) * 0.28, math.sin(math.radians(g)) * 0.28, 0.115), (0, 0, 0.34)], 0.006, 'SteelGrayDark', 5, em='d')
            p.torno([(0.035, 0.31), (0.035, 0.38), (0.02, 0.39)], 'SteelGrayDark', 10, (0, 0, 0), 'z')
        p.bloco(-0.035, 1.3, -0.035, 0.035, 1.42, 0.07, 'SteelGrayDark', 0.006)
    p.cano([(0.01, 2.82, -0.5), (0.026, 2.7, -0.1), (0.026, 1.9, 0.015), (0.03, 0.2, 0.02), (0.12, 0.012, 0.06)], 0.006, 'Rubber', 5, em='d')


@fino('com_caixa_dagua', 1.68, 1.68, 1.76, variantes=2, familia='meridiano', fora=True)
def caixaDagua(p, rng, i):
    cor, esc = (('BossReserved07', 'BossReserved05'), ('CastleStoneLight', 'CastleStone'))[i]
    for x in (-0.5, 0.5):
        p.bloco(x - 0.1, 0, -0.75, x + 0.1, 0.3, 0.75, 'Concrete', 0.02)
        for z in (-0.6, 0.0, 0.6): p.bloco(x * 1.0 - 0.1035, 0.02, z - 0.004, x + 0.1035, 0.28, z + 0.004, 'ConcreteDark', em='d')
    for z in (-0.55, -0.18, 0.18, 0.55): p.bloco(-0.74, 0.3, z - 0.07, 0.74, 0.355, z + 0.07, 'WoodDark', 0.01)
    p.torno([(0.6, 0.35), (0.66, 0.362), (0.672, 0.39), (0.7, 0.66), (0.722, 0.675), (0.722, 0.7), (0.708, 0.715), (0.735, 0.97), (0.757, 0.985), (0.757, 1.01), (0.743, 1.025), (0.77, 1.28), (0.785, 1.3), (0.785, 1.42), (0.81, 1.43), (0.81, 1.47), (0.79, 1.475)], lambda q, k: esc if q in (4, 5, 8, 9) else cor, 32)
    n = 32
    onda = lambda r, y, g: [(math.cos(math.tau * k / n) * r, y + (g if k % 4 < 2 else 0), math.sin(math.tau * k / n) * r) for k in range(n)]
    p.aneis([onda(0.83, 1.44, 0), onda(0.84, 1.45, 0), onda(0.84, 1.505, 0), onda(0.81, 1.525, 0), onda(0.74, 1.54, 0.012), onda(0.46, 1.62, 0.018), onda(0.33, 1.65, 0.0), onda(0.31, 1.66, 0), onda(0.31, 1.72, 0), onda(0.29, 1.735, 0), onda(0.1, 1.75, 0), onda(0.02, 1.752, 0)], lambda q, k: esc if q in (0, 1, 2) else cor)
    for k in range(4):
        a = math.tau * (k + 0.5) / 4
        with p.frame(math.cos(a) * 0.835, 1.43, math.sin(a) * 0.835, 90 - math.degrees(a)): p.bloco(-0.03, -0.045, -0.02, 0.03, 0.045, 0.012, 'SteelGrayLight', 0.006, em='d')
    cano_ = 'BirchBark'
    for z, y, r in ((0.0, 0.44, 0.022), (0.32, 1.33, 0.018)):
        x = 0.66 if y < 1 else 0.7
        p.torno([(0.045, x - 0.02), (0.045, x + 0.02), (0.034, x + 0.028), (0.034, x + 0.05)], 'SteelGrayDark', 14, (0, y, z), 'x')
        p.cano([(x, y, z), (0.805, y, z), (0.805, 0.0, z)], r, cano_, 12, 0.05)
        p.torno([(r + 0.007, 0.36), (r + 0.007, 0.4)], cano_, 12, (0.805, 0, z), em='d')
    p.torno([(0.014, 0.0), (0.014, 0.03), (0.032, 0.034), (0.032, 0.042), (0.012, 0.046)], 'CrabShell', 12, (0.755, 0.462, 0.0))


@fino('com_freezer', 1.44, 0.75, 0.93, tampos=[(0.93, -0.65, 0.65, -0.3, 0.3)], frente=0.7, variantes=2, familia='meridiano')
def freezer(p, rng, i):
    cor, esc = (('CrabShell', 'CastleBannerDark'), ('BossReserved07', 'BossReserved02'))[i]
    f = lambda y, w, d, r, z=0.0: [(u, y, z + v) for u, v in cantosFina(w, d, r, 4)]
    p.aneis([f(0.05, 1.3, 0.58, 0.03), f(0.1, 1.32, 0.6, 0.03)], 'SteelGrayDark')
    for sx in (-1, 1):
        for sz in (-1, 1):
            p.torno([(0.028, -0.012), (0.032, -0.006), (0.032, 0.006), (0.028, 0.012)], 'Rubber', 12, (sx * 0.58, 0.032, sz * 0.22), 'x')
            p.bloco(sx * 0.58 - 0.02, 0.03, sz * 0.22 - 0.02, sx * 0.58 + 0.02, 0.07, sz * 0.22 + 0.02, 'SteelGrayDark')
    p.aneis([f(0.09, 1.38, 0.66, 0.05), f(0.1, 1.41, 0.69, 0.06), f(0.8, 1.41, 0.69, 0.06), f(0.815, 1.4, 0.68, 0.055)], 'EyeWhite')
    p.aneis([f(y, 1.414 + e, 0.694 + e, 0.061) for y, e in ((0.34, 0), (0.342, 0.004), (0.598, 0.004), (0.6, 0))], cor)
    for y in (0.315, 0.612): p.aneis([f(y + h, 1.414 + e, 0.694 + e, 0.061) for h, e in ((0, 0), (0.002, 0.003), (0.01, 0.003), (0.012, 0))], cor)
    p.aneis([f(0.812, 1.39, 0.67, 0.05), f(0.828, 1.39, 0.67, 0.05)], 'Rubber')
    for s in (-1, 1):
        g = lambda y, w, d, r: [(s * 0.359 + u, y, v) for u, v in cantosFina(w, d, r, 4)]
        p.aneis([g(0.826, 0.7, 0.71, 0.05), g(0.836, 0.714, 0.724, 0.055), g(0.9, 0.714, 0.724, 0.055), g(0.92, 0.7, 0.71, 0.05), g(0.927, 0.64, 0.65, 0.04), g(0.924, 0.62, 0.63, 0.04)], 'EyeWhite')
        varreFina(p, [(s * 0.359 - 0.09, 0.875, 0.358), (s * 0.359 - 0.08, 0.878, 0.374), (s * 0.359 + 0.08, 0.878, 0.374), (s * 0.359 + 0.09, 0.875, 0.358)], 0.03, 0.009, cromado, (0, 1, 0))
        for x in (-0.2, 0.2): p.bloco(s * 0.359 + x - 0.03, 0.8, -0.372, s * 0.359 + x + 0.03, 0.9, -0.352, cromado, 0.006, em='d')
    t = ('GELADA', 'SORVETE')[i]
    p.texto(t, (0, 0.47, 0.3505), 0.155, 'EyeWhite', largura=1.0)
    for s in (-1, 1):
        if i == 0:
            p.bloco(s * 0.61 - 0.017, 0.4, 0.347, s * 0.61 + 0.017, 0.49, 0.3505, 'BlossomYellow', 0.0, em='d')
            p.bloco(s * 0.61 - 0.007, 0.49, 0.347, s * 0.61 + 0.007, 0.54, 0.3505, 'BlossomYellow', em='d')
        else:
            p.face([(s * 0.61 - 0.035, 0.478, 0.3505), (s * 0.61, 0.38, 0.3505), (s * 0.61 + 0.035, 0.478, 0.3505)], 'FilterBand', 'd')
            p.torno([(0.04, 0.347), (0.038, 0.351)], 'GeodePink', 16, (s * 0.61, 0.51, 0), 'z', em='d')
    for k in range(9): p.bloco(0.38, 0.135 + k * 0.017, 0.342, 0.64, 0.143 + k * 0.017, 0.3485, 'SteelGrayDark', em='d')
    p.torno([(0.02, 0.344), (0.02, 0.353), (0.012, 0.356)], 'DeepBlack', 12, (0.31, 0.2, 0), 'z', em='d')
    p.torno([(0.008, 0.344), (0.006, 0.351)], 'LightBladeRed', 8, (0.26, 0.2, 0), 'z', em='g')


@fino('com_engradado', 0.46, 0.34, 0.34, variantes=4, familia='meridiano')
def engradado(p, rng, i):
    cor, vidro, tampa = (('CrabShell', 'BarkDark', 'BlossomYellow'), ('BlossomYellow', 'PineDark', 'CrabShell'), ('BossReserved07', 'BarkDark', 'EyeWhite'), ('PlankLight', 'PineDark', 'Bone'))[i]
    if i < 3:
        f = lambda y, e: [(u, y, v) for u, v in cantosFina(0.46 - e, 0.34 - e, 0.025, 2)]
        p.aneis([f(0, 0.02), f(0.008, 0.006), f(0.05, 0.006), f(0.055, 0.016), f(0.055, 0.03), f(0.02, 0.03)], cor)
        p.aneis([f(0.21, 0.03), f(0.21, 0.01), f(0.216, 0.0), f(0.25, 0.0), f(0.256, 0.01), f(0.256, 0.03), f(0.21, 0.03)], cor, (False, False))
        for x in (-0.2, -0.1, 0.0, 0.1, 0.2):
            for s in (-1, 1): p.bloco(x - 0.013, 0.045, s * 0.158 - 0.007, x + 0.013, 0.215, s * 0.158 + 0.007, cor)
        for z in (-0.13, 0.0, 0.13):
            for s in (-1, 1): p.bloco(s * 0.218 - 0.007, 0.045, z - 0.013, s * 0.218 + 0.007, 0.215, z + 0.013, cor)
        for s in (-1, 1):
            p.bloco(-0.115, 0.1, s * 0.158 - 0.008, 0.115, 0.185, s * 0.158 + 0.008, cor)
            with p.frame(0, 0, 0, 0 if s > 0 else 180): p.texto(('CAIS', 'PRAIA', 'MARÉ')[i], (0, 0.142, 0.1675), 0.05, 'EyeWhite', largura=0.19, em='d')
    else:
        p.bloco(-0.22, 0.005, -0.16, 0.22, 0.02, 0.16, 'PlankDark')
        for sx in (-1, 1):
            for sz in (-1, 1): p.bloco(sx * 0.2 - 0.012, 0, sz * 0.142 - 0.012, sx * 0.2 + 0.012, 0.25, sz * 0.142 + 0.012, 'PlankDark')
        for y in (0.02, 0.1, 0.18):
            for s in (-1, 1):
                p.bloco(-0.228, y, s * 0.16 - 0.007, 0.228, y + 0.062, s * 0.16 + 0.007, cor, 0.0)
                p.bloco(s * 0.22 - 0.007, y, -0.152, s * 0.22 + 0.007, y + 0.062, 0.152, cor)
                for x in (-0.2, 0.2): prego(p, x, y + 0.031, s * 0.166, 0.005, ferragemFina, 'z', 0.004 * s, 6)
    for x in (-0.11, 0.0, 0.11): p.bloco(x - 0.003, 0.03, -0.15, x + 0.003, 0.17, 0.15, cor)
    for z in (-0.05, 0.05): p.bloco(-0.21, 0.03, z - 0.003, 0.21, 0.169, z + 0.003, cor)
    for c in range(4):
        for l in range(3):
            if (c * 3 + l * 5 + i) % 7 == 2: continue
            p.torno([(0.031, 0.022), (0.033, 0.03), (0.033, 0.175), (0.025, 0.21), (0.0125, 0.25), (0.012, 0.3), (0.0155, 0.302), (0.0155, 0.316), (0.012, 0.32)], lambda q, k: tampa if q > 5 else vidro, 10, (-0.165 + c * 0.11, 0, -0.1 + l * 0.1))


@mer('com_balanca', 0.32, 0.32, 0.60, onde='tampo')
def balanca(p, rng, i):
    p.bloco(-0.15, 0, -0.14, 0.15, 0.08, 0.14, 'HullRed', 0.015)
    p.bloco(-0.13, 0.08, -0.12, 0.13, 0.5, -0.02, 'HullRed', 0.02)
    p.torno([(0.125, -0.02), (0.125, 0.0)], 'EyeWhite', 16, (0, 0.36, 0), 'z')
    p.barra((0, 0.36, 0.004), (0.05, 0.44, 0.004), 0.008, 0.006, 'HullRed')
    for k in range(12): p.bloco(math.cos(k * math.tau / 12) * 0.105 - 0.005, 0.36 + math.sin(k * math.tau / 12) * 0.105 - 0.005, 0, math.cos(k * math.tau / 12) * 0.105 + 0.005, 0.36 + math.sin(k * math.tau / 12) * 0.105 + 0.005, 0.003, 'ClothBlack')
    p.torno([(0.02, 0.5), (0.02, 0.56), (0.15, 0.57), (0.16, 0.6), (0.145, 0.6), (0.14, 0.58)], 'MetalLight', 14, (0, 0, -0.02))


@fino('com_relogio', 1.12, 0.44, 1.92, onde='teto', solido=None, luz=(0, -1.35, 0.5), familia='meridiano')
def relogioPublico(p, rng, i):
    m = 'PineDark'
    for s in (-1, 1):
        p.torno([(0.06, 0), (0.06, -0.015), (0.03, -0.03)], m, 14, (s * 0.3, 0, 0))
        p.cano([(s * 0.3, 0, 0), (s * 0.3, -0.62, 0), (s * 0.24, -0.86, 0)], 0.017, m, 10, 0.08)
        t = suaveFina([(s * 0.3, -0.42, 0), (s * 0.2, -0.46, 0), (s * 0.12, -0.56, 0), (s * 0.15, -0.66, 0), (s * 0.21, -0.63, 0), (s * 0.19, -0.575, 0)], 3)
        p.cano(t, 0.009, m, 7)
    p.cano([(-0.3, -0.4, 0), (0.3, -0.4, 0)], 0.013, m, 8)
    p.torno([(0.012, -0.355), (0.028, -0.375), (0.032, -0.4), (0.028, -0.425), (0.012, -0.445)], 'AgedGold', 14)
    p.torno([(0.47, -0.165), (0.472, -0.185), (0.52, -0.19), (0.54, -0.175), (0.535, -0.15), (0.55, -0.13), (0.55, 0.13), (0.535, 0.15), (0.54, 0.175), (0.52, 0.19), (0.472, 0.185), (0.47, 0.165)], lambda q, k: 'AgedGold' if q in (0, 1, 2, 8, 9, 10) else m, 40, (0, -1.35, 0), 'z')
    p.torno([(0.012, -0.77), (0.03, -0.785), (0.045, -0.81), (0.09, -0.825)], 'AgedGold', 16)
    p.torno([(0.08, -1.885), (0.05, -1.9), (0.012, -1.92)][::-1], 'AgedGold', 14)
    romanos = ('XII', 'I', 'II', 'III', 'IIII', 'V', 'VI', 'VII', 'VIII', 'IX', 'X', 'XI')
    for s in (0, 180):
        with p.frame(0, -1.35, 0, s):
            p.torno([(0.473, 0.166), (0.473, 0.172), (0.002, 0.1725)], 'CharFur', 40, eixo='z')
            for r0, r1 in ((0.445, 0.451), (0.405, 0.409)): p.torno([(r0, 0.1735), (r1, 0.1735)], 'DeepBlack', 40, eixo='z', tampas=(False, False), em='d')
            for k in range(60):
                a = math.tau * k / 60
                with p.frame(-math.sin(a) * 0.427, math.cos(a) * 0.427, 0.1745, 0, 0, math.degrees(a)):
                    e = 0.0055 if k % 5 == 0 else 0.002
                    p.face([(-e, -0.018, 0), (e, -0.018, 0), (e, 0.018, 0), (-e, 0.018, 0)], 'DeepBlack', 'd')
            for k, t in enumerate(romanos):
                a = math.tau * k / 12
                with p.frame(-math.sin(a) * 0.345, math.cos(a) * 0.345, 0.1755, 0, 0, math.degrees(a)): p.texto(t, (0, 0, 0), 0.078, 'DeepBlack', em='d')
            for a, l, e, z in ((math.radians(-58), 0.23, 0.02, 0.182), (math.radians(62), 0.37, 0.014, 0.187)):
                with p.frame(0, 0, z, 0, 0, math.degrees(a)): p.prisma([(-e * 0.6, -0.07), (e * 0.6, -0.07), (e * 0.5, 0.0), (e, l * 0.7), (0, l), (-e, l * 0.7), (-e * 0.5, 0.0)], 'z', 0, 0.004, 'DeepBlack')
            p.torno([(0.024, 0.172), (0.024, 0.194), (0.012, 0.199)], 'AgedGold', 16, eixo='z')


@fino('com_pendente', 0.43, 0.43, 0.91, onde='teto', solido=None, luz=(0, -0.95, 0), variantes=4, familia='meridiano')
def pendente(p, rng, i):
    metal = ('Brass', 'SteelGrayDark', 'WoodDark', 'Brass')[i]
    p.torno([(0.062, 0), (0.062, -0.012), (0.05, -0.024), (0.02, -0.032), (0.012, -0.05)], metal, 16)
    p.cano([(0, -0.04, 0), (0, -0.62, 0)], 0.0055, 'ClothBlack', 6)
    p.torno([(0.01, -0.585), (0.022, -0.6), (0.03, -0.615), (0.03, -0.655), (0.036, -0.662), (0.036, -0.69), (0.02, -0.7)], metal, 14)
    if i < 2:
        cor = ('ClothOrange', 'PaintGreen')[i]
        fora = [(0.03, -0.655), (0.055, -0.662), (0.085, -0.69), (0.13, -0.735), (0.185, -0.8), (0.206, -0.842), (0.213, -0.862)] if i == 0 else [(0.03, -0.655), (0.06, -0.66), (0.066, -0.7), (0.072, -0.735), (0.11, -0.752), (0.17, -0.79), (0.205, -0.842), (0.213, -0.862)]
        dentro = [(0.209, -0.87), (0.2, -0.862), (0.172, -0.81), (0.1, -0.752), (0.03, -0.705)]
        n = len(fora)
        p.torno(fora + dentro, lambda q, k: cor if q < n - 2 else 'EyeWhite', 24)
        for q in range(6 if i else 3):
            a = math.tau * q / (6 if i else 3)
            if i: p.barra((math.cos(a) * 0.066, -0.668, math.sin(a) * 0.066), (math.cos(a) * 0.074, -0.73, math.sin(a) * 0.074), 0.006, 0.012, cor, em='d')
            else: p.torno([(0.006, 0.0), (0.004, 0.006)], 'Brass', 6, (math.cos(a) * 0.045, -0.661, math.sin(a) * 0.045), em='d')
    elif i == 2:
        n, m = 11, 18
        fora = [(0.035 + 0.178 * math.sin(math.pi * 0.52 * q / n) ** 0.85 + (0.003 if q % 2 else 0), -0.655 - 0.2 * (q / n) ** 1.25) for q in range(n + 1)]
        dentro = [(0.2, -0.853), (0.185, -0.79), (0.12, -0.7), (0.03, -0.668)]
        p.torno(fora + dentro, lambda q, k: 'HayDark' if q > n - 1 else ('Hay', 'Rope')[(q + k // 1) % 2] if q not in (3, 7) else 'ClothBrown', m, liso=False)
        p.cano([(math.cos(math.tau * k / 20) * 0.209, -0.857, math.sin(math.tau * k / 20) * 0.209) for k in range(20)], 0.0065, 'ClothBrown', 6, fechado=True)
    else:
        m = 24
        linhas = [[(math.cos(math.tau * k / m) * r * (1 + f * math.cos(k * math.pi)), y, math.sin(math.tau * k / m) * r * (1 + f * math.cos(k * math.pi))) for k in range(m)] for r, y, f in ((0.034, -0.668, 0), (0.06, -0.675, 0.01), (0.1, -0.7, 0.03), (0.13, -0.75, 0.035), (0.15, -0.8, 0.035), (0.185, -0.845, 0.04), (0.2, -0.86, 0.045), (0.193, -0.862, 0.045), (0.14, -0.8, 0.03), (0.05, -0.69, 0))]
        p.aneis(linhas, lambda q, k: ('PlasterOchre', 'PlasterCream', 'PlasterCream', 'Flash', 'Flash', 'PlasterCream', 'PlasterPeach', 'Flash', 'Flash')[min(q, 8)], em='g')
    p.torno([(0.012, -0.69), (0.016, -0.72), (0.038, -0.752), (0.045, -0.785), (0.034, -0.815), (0.002, -0.828)], 'TorchGlow' if i != 1 else 'Flash', 12, em='g')


@fino('com_globo', 0.40, 0.40, 0.34, onde='teto', solido=None, luz=(0, -0.45, 0), variantes=4, familia='meridiano')
def globo(p, rng, i):
    volta = lambda n, r, y, f=0.0: [(math.cos(math.tau * k / n) * r * (1 + f * math.cos(k * math.pi)), y, math.sin(math.tau * k / n) * r * (1 + f * math.cos(k * math.pi))) for k in range(n)]
    if i == 0:
        p.torno([(0.13, 0), (0.13, -0.012), (0.12, -0.02), (0.088, -0.03), (0.082, -0.045), (0.05, -0.052), (0.05, -0.064), (0.088, -0.07), (0.093, -0.078), (0.093, -0.1), (0.086, -0.104)], 'Brass', 20)
        p.torno([(0.08, -0.098), (0.084, -0.112), (0.115, -0.119), (0.15, -0.136), (0.178, -0.163), (0.193, -0.196), (0.195, -0.23), (0.182, -0.266), (0.155, -0.298), (0.112, -0.324), (0.06, -0.337), (0.002, -0.34)], lambda q, k: ('PlasterOchre', 'PlasterOchre', 'PlasterCream', 'PlasterCream', 'Flash')[min(q, 4)], 24, em='g')
        for q in range(3):
            a = math.tau * q / 3
            p.cano([(math.cos(a) * 0.09, -0.089, math.sin(a) * 0.09), (math.cos(a) * 0.112, -0.089, math.sin(a) * 0.112)], [0.004, 0.009], 'BrassDark', 8, em='d')
    elif i == 1:
        p.torno([(0.11, 0), (0.12, -0.015), (0.18, -0.028), (0.196, -0.042), (0.199, -0.06), (0.192, -0.072), (0.18, -0.07)], 'Brass', 24)
        n = 28
        p.aneis([volta(n, r, y, f) for r, y, f in ((0.184, -0.062, 0), (0.186, -0.085, 0.012), (0.176, -0.13, 0.022), (0.145, -0.18, 0.028), (0.1, -0.215, 0.03), (0.05, -0.235, 0.02), (0.022, -0.238, 0))], lambda q, k: ('PlasterOchre', 'PlasterCream', 'Flash', 'Flash', 'Flash', 'PlasterCream')[min(q, 5)] if k % 2 else ('PlasterPeach', 'PlasterOchre', 'PlasterCream', 'PlasterCream', 'PlasterCream', 'PlasterCream')[min(q, 5)], em='g')
        p.torno([(0.03, -0.228), (0.034, -0.24), (0.024, -0.25), (0.012, -0.256), (0.018, -0.268), (0.02, -0.28), (0.012, -0.295), (0.003, -0.305)], 'Brass', 12)
    elif i == 2:
        cor = 'Brass'
        p.torno([(0.138, 0), (0.143, -0.01), (0.143, -0.03), (0.132, -0.04), (0.112, -0.05), (0.112, -0.078), (0.12, -0.082), (0.12, -0.098), (0.1, -0.1)], cor, 20)
        p.torno([(0.098, -0.095), (0.1, -0.12), (0.102, -0.22), (0.094, -0.262), (0.066, -0.292), (0.03, -0.302), (0.002, -0.304)], lambda q, k: ('PlasterOchre', 'PlasterCream', 'Flash', 'Flash', 'PlasterCream', 'PlasterCream')[min(q, 5)], 16, em='g')
        for q in range(6):
            a = math.tau * q / 6
            p.cano([(math.cos(a) * r, y, math.sin(a) * r) for r, y in ((0.115, -0.09), (0.116, -0.225), (0.104, -0.28), (0.07, -0.315), (0.012, -0.326))], 0.0045, 'BrassDark', 5)
            if q % 2: p.torno([(0.008, 0), (0.005, 0.006)], 'Brass', 6, (math.cos(a) * 0.137, -0.037, math.sin(a) * 0.137), 'y', em='d')
        for y in (-0.15, -0.21): p.cano([(math.cos(math.tau * k / 18) * 0.117, y, math.sin(math.tau * k / 18) * 0.117) for k in range(18)], 0.0045, 'BrassDark', 5, fechado=True)
        p.torno([(0.018, -0.318), (0.02, -0.326), (0.014, -0.334)], 'BrassDark', 10)
    else:
        p.torno([(0.07, 0), (0.07, -0.014), (0.05, -0.024), (0.034, -0.034), (0.034, -0.06)], 'Brass', 16)
        fora = [(0.034, -0.05), (0.06, -0.055), (0.1, -0.078), (0.16, -0.12), (0.193, -0.15), (0.199, -0.162)]
        p.torno(fora + [(0.197, -0.17), (0.187, -0.162), (0.15, -0.128), (0.09, -0.09), (0.034, -0.075)], lambda q, k: 'LabTeal' if q < 4 else 'EyeWhite', 24)
        p.torno([(0.045, -0.078), (0.05, -0.112), (0.044, -0.12)], 'Brass', 14)
        p.torno([(0.042, -0.112), (0.078, -0.138), (0.105, -0.18), (0.11, -0.218), (0.096, -0.262), (0.058, -0.294), (0.002, -0.304)], lambda q, k: ('PlasterOchre', 'PlasterCream', 'PlasterCream', 'Flash', 'Flash', 'PlasterCream')[min(q, 5)], 18, em='g')


@fino('com_lustre', 1.50, 1.70, 1.14, onde='teto', solido=None, luz=(0, -1.1, 0), familia='meridiano')
def lustre(p, rng, i):
    p.torno([(0.1, 0), (0.1, -0.012), (0.085, -0.026), (0.04, -0.045), (0.02, -0.06)], 'Brass', 20)
    for k in range(9):
        c = [(math.cos(a) * 0.017, -0.085 - k * 0.05 + math.sin(a) * 0.033, 0) for a in (math.tau * q / 10 for q in range(10))]
        p.cano([(z, y, x) if k % 2 else (x, y, z) for x, y, z in c], 0.005, 'BrassDark', 5, fechado=True)
    with p.frame(0, -0.1, 0):
        p.torno([(0.012, -0.4), (0.03, -0.42), (0.02, -0.45), (0.022, -0.5), (0.055, -0.54), (0.075, -0.6), (0.05, -0.655), (0.03, -0.68), (0.09, -0.71), (0.115, -0.75), (0.115, -0.79), (0.08, -0.83), (0.035, -0.86), (0.045, -0.885), (0.03, -0.915), (0.004, -0.94)], lambda q, k: 'BrassDark' if q in (6, 7, 11) else 'Brass', 20)
        for k in range(12):
            a, alto = math.tau * k / 12, k % 2
            c, s = math.cos(a), math.sin(a)
            r, y = (0.73, -0.94) if alto else (0.46, -0.73)
            h = 0.1 if alto else 0.16
            p.cano(suaveFina([(c * 0.1, -0.77, s * 0.1), (c * r * 0.4, -0.77 - h, s * r * 0.4), (c * r * 0.8, y - 0.09, s * r * 0.8), (c * r, y + 0.0, s * r)], 3), 0.0095, 'Brass', 8)
            p.torno([(0.012, y - 0.02), (0.045, y - 0.002), (0.05, y + 0.012), (0.03, y + 0.014), (0.026, y + 0.03)], 'Brass', 14, (c * r, 0, s * r))
            p.torno([(0.036, y + 0.026), (0.07, y + 0.045), (0.105, y + 0.09), (0.113, y + 0.13), (0.098, y + 0.178), (0.06, y + 0.21), (0.002, y + 0.222)], lambda q, k: ('PlasterCream', 'Flash', 'Flash', 'PlasterCream', 'PlasterCream', 'PlasterOchre')[min(q, 5)], 16, (c * r, 0, s * r), em='g')


@fino('com_banheira', 1.70, 0.78, 0.95, frente=0.6, variantes=2, familia='meridiano')
def banheira(p, rng, i):
    n, fora = 28, ('EyeWhite', 'VerdigrisDark')[i]
    def oval(y, a, b, sobe=0.0):
        saida = []
        for k in range(n):
            t = math.tau * k / n
            c, s = math.cos(t), math.sin(t)
            saida.append((math.copysign(abs(c) ** 0.78, c) * a, y + sobe * max(0, -c) ** 2.0, math.copysign(abs(s) ** 0.88, s) * b * 0.93))
        return saida
    p.aneis([oval(0.12, 0.42, 0.16), oval(0.14, 0.56, 0.24), oval(0.22, 0.68, 0.3), oval(0.38, 0.75, 0.34, 0.03), oval(0.55, 0.8, 0.36, 0.1), oval(0.585, 0.835, 0.385, 0.12), oval(0.605, 0.845, 0.395, 0.13), oval(0.62, 0.83, 0.38, 0.13), oval(0.61, 0.79, 0.345, 0.12), oval(0.5, 0.75, 0.315, 0.07), oval(0.3, 0.68, 0.28), oval(0.2, 0.55, 0.2)], lambda q, k: fora if q < 4 else 'EyeWhite', liso=True)
    p.aneis([oval(0.47, 0.742, 0.31), oval(0.4705, 0.02, 0.02)], 'WaterShallow', (False, False))
    for k in range(26):
        a, r = rng.uniform(0, math.tau), rng.uniform(0.0, 1) ** 0.6
        p.bola((0.25 + math.cos(a) * r * 0.33, 0.475, math.sin(a) * r * 0.2), (rng.uniform(0.03, 0.065), rng.uniform(0.02, 0.045), rng.uniform(0.03, 0.06)), ('EyeWhite', 'Frost')[k % 3 == 0], 0, em='d')
    for sx in (-1, 1):
        for sz in (-1, 1):
            q = [(sx * 0.46, 0.2, sz * 0.2), (sx * 0.53, 0.15, sz * 0.27), (sx * 0.54, 0.08, sz * 0.285), (sx * 0.52, 0.035, sz * 0.27), (sx * 0.55, 0.018, sz * 0.29)]
            p.cano(suaveFina(q, 2), [0.05, 0.045, 0.036, 0.028, 0.02, 0.018, 0.018, 0.022, 0.024], 'Brass', 10)
            for t in (-0.022, 0, 0.022): p.cano([(sx * 0.545 + t, 0.022, sz * 0.305), (sx * 0.55 + t * 1.3, 0.01, sz * 0.315)], [0.011, 0.007], 'Brass', 7, em='d')
    x = 0.6
    for s in (-1, 1):
        p.cano([(x + s * 0.07, 0.004, -0.36), (x + s * 0.07, 0.7, -0.36)], 0.011, 'Brass', 9)
        p.torno([(0.028, 0), (0.028, 0.006), (0.014, 0.014)], 'Brass', 14, (x + s * 0.07, 0, -0.36))
        p.torno([(0.016, 0.7), (0.018, 0.71), (0.014, 0.735)], 'Brass', 12, (x + s * 0.07, 0, -0.36))
        for a in (0.3, 0.3 + math.pi / 2): p.cano([(x + s * 0.07 - math.cos(a) * 0.03, 0.74, -0.36 - math.sin(a) * 0.03), (x + s * 0.07 + math.cos(a) * 0.03, 0.74, -0.36 + math.sin(a) * 0.03)], 0.006, ('EyeWhite'), 7)
    p.cano([(x - 0.075, 0.71, -0.36), (x + 0.075, 0.71, -0.36)], 0.014, 'Brass', 10)
    p.cano(suaveFina([(x, 0.71, -0.36), (x, 0.745, -0.36), (x, 0.755, -0.31), (x, 0.725, -0.27), (x, 0.7, -0.265)], 3), 0.0125, 'Brass', 10)
    p.cano([(x, 0.71, -0.36), (x, 0.86, -0.36)], 0.009, 'Brass', 8)
    for s in (-1, 1): p.cano([(x, 0.86, -0.36), (x + s * 0.045, 0.885, -0.36)], 0.006, 'Brass', 7)
    p.cano([(x - 0.075, 0.91, -0.35), (x + 0.045, 0.9, -0.35)], [0.01, 0.0115], 'EyeWhite', 10)
    p.torno([(0.011, 0), (0.02, 0.02), (0.034, 0.04), (0.03, 0.046)], 'Brass', 14, (x + 0.05, 0.9, -0.36), 'z')
    p.cano(suaveFina([(x - 0.08, 0.91, -0.35), (x - 0.115, 0.85, -0.355), (x - 0.1, 0.72, -0.4), (x - 0.03, 0.68, -0.395), (x - 0.0, 0.7, -0.378)], 3), 0.005, 'Brass', 6)
    malhaFina(p, lambda u, v: (-0.36 + 0.3 * u, (0.655 + 0.02 - 0.004 * u) - 0.33 * abs(v - 0.28) ** 1.1 - (0.0 if v > 0.28 else 0.05 * (0.28 - v)), 0.335 + 0.05 * math.sin(min(1, max(-1, (v - 0.28) * 7)) * 1.4) - 0.02 * max(0, v - 0.5)), 6, 12, ('CrabRed', 'Bone')[i], 0.012)


@fino('com_tapete', 2.60, 1.80, 0.04, solido=None, variantes=4, familia='meridiano')
def tapete(p, rng, i):
    if i == 3:
        n, cores = 32, ('CastleBanner', 'Bone', 'BossReserved05', 'Bone', 'CrabRed', 'MummyCloth', 'BossReserved05', 'CastleBanner')
        linhas, faixa = [[(math.cos(math.tau * k / n) * 1.3, 0, math.sin(math.tau * k / n) * 0.9) for k in range(n)]], 8
        for q in range(faixa):
            for f, y in ((0.0, 0.014), (0.5, 0.026), (0.98, 0.014)):
                t = 1 - (q + f) / (faixa + 0.6)
                linhas.append([(math.cos(math.tau * k / n) * (0.42 + 0.88 * t), y, math.sin(math.tau * k / n) * 0.9 * t) for k in range(n)])
        p.aneis(linhas, lambda q, k: cores[0] if q == 0 else (cores[((q - 1) // 3) % 8] if (k + q // 3) % 8 else 'Bone'), liso=True)
        return
    w, d = 2.48, 1.8
    bordaTapete(p, w, d, ('ClothNavy', 'DeepBlue', 'WoodDark')[i])
    tecidoFina(p, w, d, 0.021, 44, 30, desenhoTapete(i, 44, 30))
    franjas(p, w, d, 'Bone', 0.058, 44, i)


@fino('cortina_praia', 2.62, 0.15, 2.44, onde='parede', solido=None, variantes=4, familia='meridiano')
def cortinaPraia(p, rng, i):
    cor, faixa = (('VisorShine', 'Bone'), ('ClothYellow', 'Bone'), ('CastleBanner', 'AgedGold'), ('BossReserved05', 'Bone'))[i]
    p.cano([(-1.25, 2.39, 0.085), (1.25, 2.39, 0.085)], 0.014, 'Brass', 10)
    for s in (-1, 1):
        ponta = [(0.014, 1.245), (0.024, 1.252), (0.014, 1.26), (0.03, 1.275), (0.03, 1.29), (0.012, 1.306), (0.003, 1.31)]
        p.torno(ponta if s > 0 else [(r, -x) for r, x in reversed(ponta)], 'Brass', 14, (0, 2.39, 0.085), 'x')
        p.torno([(0.03, 0), (0.03, 0.008), (0.012, 0.014), (0.01, 0.07)], 'Brass', 12, (s * 1.215, 2.39, 0), 'z')
        m = 30
        linhas = []
        for y, x0, x1, g in ((0.015, 0.8, 1.22, 0.032), (0.09, 0.8, 1.22, 0.032), (0.12, 0.8, 1.22, 0.032), (0.5, 0.86, 1.215, 0.032), (0.85, 0.97, 1.205, 0.028), (0.98, 1.02, 1.2, 0.022), (1.02, 1.02, 1.2, 0.022), (1.16, 0.96, 1.205, 0.027), (1.6, 0.82, 1.215, 0.033), (2.1, 0.74, 1.22, 0.032), (2.34, 0.73, 1.22, 0.024), (2.425, 0.73, 1.22, 0.014)):
            a = [(s * (x1 + (x0 - x1) * k / m), 0.085 + g * math.sin(k * math.tau / 5) + g * 0.3 * math.sin(k * 0.8)) for k in range(m + 1)]
            linhas.append([(x, y, z + 0.004) for x, z in a] + [(x, y, z - 0.004) for x, z in reversed(a)])
        p.aneis(linhas, lambda q, k: faixa if q in (1, 10) else cor, liso=True)
        for y0, y1 in ((0.975, 1.03),): p.aneis([[(s * (1.11 + math.cos(t) * a), y, 0.085 + math.sin(t) * a * 0.42) for t in (math.tau * k / 16 for k in range(16))] for y, a in ((y0, 0.1), (y0 + 0.005, 0.107), (y1 - 0.005, 0.107), (y1, 0.1))], faixa)
        p.cano(suaveFina([(s * 1.19, 1.0, 0.1), (s * 1.225, 1.015, 0.06), (s * 1.23, 1.04, 0.012)], 2), 0.005, faixa, 6)
        p.torno([(0.014, 0), (0.007, 0.006), (0.007, 0.02), (0.012, 0.024)], 'Brass', 10, (s * 1.23, 1.04, 0), 'z', em='d')
        p.torno([(0.006, 0.96), (0.012, 0.94), (0.016, 0.86), (0.013, 0.855)], faixa, 8, (s * 1.04, 0, 0.132), em='d')


@fino('com_quadro', 1.00, 0.05, 0.72, onde='parede', solido=None, variantes=8, familia='meridiano')
def quadroPraia(p, rng, i):
    tipo = (0, 1, 2, 3, 3, 2, 1, 0)[i]
    e = 0.025 if tipo == 3 else 0.05
    molduraDe(p, 1.0, 0.72, tipo)
    cenaDe(Pintura(p, -0.5 + e, e, 0.5 - e, 0.72 - e, 0.012), i)


@fino('com_mala_aberta', 0.72, 0.75, 0.62, 'mala aberta com roupa dobrada; tampa em -z', variantes=2, familia='meridiano')
def malaAberta(p, rng, i): malaAbertaDe(p, 0.71, 0.16, 0.46, ('ClothBrown', 'BossReserved05')[i], ('BarkDark', 'WoodDark')[i], ('Bone', 'WormSkin')[i], (('IceDark', 'Bone', 'CrabRed', 'BlossomYellow'), ('EyeWhite', 'CrabShell', 'LabTeal', 'BruteLight'))[i])


@fino('com_mesa_restaurante', 1.08, 1.08, 1.00, tampos=[(0.77, -0.38, 0.38, -0.38, 0.38)], variantes=3, familia='meridiano')
def mesaRestaurante(p, rng, i):
    pano, barra = (('ClothWhite', 'CastleBanner'), ('CharFur', 'LabTeal'), ('ClothWhite', 'BossReserved05'))[i]
    p.torno([(0.27, 0), (0.27, 0.018), (0.22, 0.035), (0.1, 0.055), (0.05, 0.085), (0.042, 0.14), (0.055, 0.3), (0.042, 0.45), (0.04, 0.68), (0.1, 0.71), (0.1, 0.738)], 'SteelGrayDark', 20)
    toalhaDe(p, 0.465, 0.42, 0.77, pano, barra, 10, 80, 0.062)
    with p.frame(0, 0.7745, 0, 45):
        for k in range(4):
            with p.frame(0, 0, 0, k * 90): p.face([(-0.33, 0, 0.33), (0.33, 0, 0.33), (0.315, 0, 0.315), (-0.315, 0, 0.315)], barra, 'd')
    p.torno([(0.032, 0.772), (0.036, 0.778), (0.045, 0.81), (0.04, 0.84), (0.02, 0.862), (0.018, 0.878), (0.027, 0.89), (0.024, 0.89), (0.014, 0.876)], ('BossReserved07', 'EyeWhite', 'CrabShell')[i], 16)
    ramalhete(p, 0, 0.885, 0, (0.085, 0.06, 0.07, 0.055, 0.065), (('CrabRed', 'EyeWhite', 'CrabRed', 'EyeWhite', 'BlossomPink'), ('BlossomYellow', 'EyeWhite', 'BlossomYellow', 'BruteLight', 'EyeWhite'), ('VeilBlue', 'EyeWhite', 'AlienShellLight', 'EyeWhite', 'VeilBlue'))[i])


@fino('com_estante_livros', 1.22, 0.32, 1.95, frente=0.6, variantes=3, familia='meridiano')
def estanteDeLivros(p, rng, i):
    m, f, e = (('WoodLight', 'WoodDark', 'LogLight'), ('RoofShingle', 'RootDark', 'WoodDark'), ('BirchBark', 'DeepSkin', 'BirchBark'))[i]
    for s in (-1, 1):
        p.bloco(s * 0.575 - 0.02, 0.0, -0.15, s * 0.575 + 0.02, 1.87, 0.14, m, 0.006)
        for x in (s * 0.575 - 0.011, s * 0.575 + 0.011): p.bloco(x - 0.004, 0.14, 0.137, x + 0.004, 1.8, 0.1455, e)
    p.bloco(-0.557, 0.07, -0.143, 0.557, 1.865, -0.13, f)
    p.bloco(-0.6, 0, -0.15, 0.6, 0.075, 0.152, m, 0.008)
    p.prisma([(0.146, 0.074), (0.15, 0.074), (0.15, 0.086), (0.142, 0.098), (0.138, 0.098)], 'x', -0.597, 0.597, e)
    p.prisma([(-0.15, 1.86), (0.142, 1.86), (0.148, 1.885), (0.156, 1.892), (0.158, 1.91), (0.16, 1.925), (0.16, 1.95), (-0.15, 1.95)], 'x', -0.608, 0.608, m)
    ys = [0.098, 0.45, 0.79, 1.12, 1.45]
    for q, y in enumerate(ys): p.bloco(-0.557, y - 0.024, -0.134, 0.557, y, 0.136, m if q else m, 0.0055)
    for q, y in enumerate(ys):
        alto = (ys[q + 1] if q < 4 else 1.86) - 0.024 - y
        modo, z = (q * 2 + i) % 5, -0.015
        if modo == 0: filaLivros(p, rng, -0.55, 0.545, y, z, alto)
        elif modo == 1:
            x = filaLivros(p, rng, -0.55, 0.1, y, z, alto)
            livroDe(p, x + 0.026, y + 0.0, z, 0.03, alto * 0.8, 0.165, 'CrabShell', 'AgedGold', 11, 1)
            topo = pilhaLivros(p, rng, 0.39, y, 0.0, 4)
            p.torno([(0.024, topo), (0.03, topo + 0.012), (0.036, topo + 0.04), (0.02, topo + 0.06), (0.022, topo + 0.072)], 'LabTeal', 12, (0.39, 0, 0))
        elif modo == 2:
            filaLivros(p, rng, 0.0, 0.545, y, z, alto)
            pilhaLivros(p, rng, -0.18, y, 0.01, 3)
            c = (-0.42, y + 0.145, 0.0)
            p.torno([(0.06, y), (0.062, y + 0.01), (0.02, y + 0.022), (0.012, y + 0.045)], 'WoodDark', 16, (c[0], 0, 0))
            p.cano([(c[0] + math.sin(a) * 0.095, c[1] - math.cos(a) * 0.095, 0) for a in (math.radians(g) for g in range(0, 181, 20))], 0.005, 'Brass', 6)
            p.torno([(0.085 * math.sin(math.pi * k / 10) + 0.0004, c[1] - 0.085 * math.cos(math.pi * k / 10)) for k in range(11)], lambda a, k: 'JungleGrass' if (a * 5 + k * 3) % 7 < 2 or (k in (3, 4, 9) and 2 < a < 7) else 'BossReserved07', 16, (c[0], 0, 0))
        elif modo == 3:
            x = filaLivros(p, rng, -0.55, -0.12, y, z, alto)
            filaLivros(p, rng, 0.2, 0.545, y, z, alto)
            p.torno([(0.03, y), (0.034, y + 0.008), (0.055, y + 0.05), (0.06, y + 0.09), (0.04, y + 0.13), (0.02, y + 0.15), (0.028, y + 0.17), (0.022, y + 0.17), (0.014, y + 0.15)], lambda a, k: 'EyeWhite' if a not in (3,) else 'BossReserved02', 18, (0.04, 0, 0.0))
        else:
            filaLivros(p, rng, -0.55, -0.02, y, z, alto)
            with p.frame(0.14, y + 0.004, -0.03, 0, -12):
                frisa(p, -0.085, 0, 0.085, 0.21, ((0, 0), (0, 0.012), (0.006, 0.016), (0.014, 0.012), (0.016, 0.006)), 'AgedGold')
                p.bloco(-0.08, 0.004, 0, 0.08, 0.206, 0.004, 'WoodDark')
                t = Pintura(p, -0.07, 0.015, 0.07, 0.195, 0.0065, 0.0008, 'd')
                t.faixas(0, 1, ('PineLight', 'IceDark', 'GlacierIce'))
                t.pol([(0.25, 0.0), (0.75, 0.0), (0.7, 0.35), (0.55, 0.42), (0.45, 0.42), (0.3, 0.35)], 'CrabRed')
                t.bola(0.5, 0.55, 0.15, 'Skin', 14)
                t.pol([(0.34, 0.55), (0.35, 0.68), (0.5, 0.74), (0.65, 0.68), (0.66, 0.55), (0.6, 0.63), (0.4, 0.63)], 'WoodDark')
            topo = pilhaLivros(p, rng, 0.4, y, 0.0, 5)


@fino('com_frade', 0.40, 0.40, 0.91, 'frade de ferro com argola e correntes, base de pedra', variantes=2, fora=True)
def frade(p, rng, i):
    m, claro_ = 'DrillIron', 'SteelGrayDark'
    p.aneis([[(u, y, v) for u, v in cantosFina(w, w, r)] for y, w, r in ((0, 0.38, 0.03), (0.05, 0.38, 0.03), (0.07, 0.35, 0.03))], 'CastleStone')
    oct_ = lambda r, y: [(math.cos(math.tau * (k + 0.5) / 8) * r, y, math.sin(math.tau * (k + 0.5) / 8) * r) for k in range(8)]
    p.aneis([oct_(0.15, 0.065), oct_(0.15, 0.12), oct_(0.14, 0.135), oct_(0.12, 0.165)], m)
    p.torno([(0.112, 0.16), (0.118, 0.172), (0.118, 0.185), (0.098, 0.2), (0.088, 0.225), (0.088, 0.235)], m, 20)
    n = 24
    f = lambda y, r: [(math.cos(math.tau * k / n) * r * (1 if k % 3 else 0.88), y, math.sin(math.tau * k / n) * r * (1 if k % 3 else 0.88)) for k in range(n)]
    p.aneis([f(0.23, 0.086), f(0.42, 0.079), f(0.6, 0.071)], m)
    p.torno([(0.074, 0.595), (0.086, 0.606), (0.086, 0.62), (0.07, 0.632), (0.07, 0.69), (0.086, 0.7), (0.1, 0.716), (0.1, 0.73), (0.082, 0.742)], lambda q, k: 'AgedGoldDark' if q in (1, 6) else m, 20)
    if i == 0:
        p.torno([(0.06, 0.738), (0.05, 0.752), (0.078, 0.775), (0.092, 0.81), (0.085, 0.848), (0.055, 0.874), (0.024, 0.884), (0.02, 0.895), (0.012, 0.906), (0.002, 0.91)], m, 20)
    else:
        p.torno([(0.07, 0.738), (0.075, 0.76), (0.062, 0.8), (0.068, 0.83), (0.05, 0.862), (0.022, 0.885), (0.018, 0.9), (0.002, 0.91)], m, 20)
        for k in range(8):
            a = math.tau * k / 8
            p.folha([[(math.cos(a + w) * r, y, math.sin(a + w) * r) for w in (-0.3 * e, 0, 0.3 * e)] for r, y, e in ((0.078, 0.75, 1.0), (0.084, 0.785, 1.1), (0.094, 0.815, 0.7), (0.104, 0.826, 0.15))], claro_, 0.005, em='d')
    for s in (-1, 1):
        p.torno([(0.022, 0.062), (0.022, 0.074), (0.012, 0.08), (0.012, 0.1)] if s > 0 else [(0.012, -0.1), (0.012, -0.08), (0.022, -0.074), (0.022, -0.062)], claro_, 12, (0, 0.66, 0), 'x')
        p.cano([(s * (0.104 + math.cos(a) * 0.004 * s), 0.632 + math.sin(a) * 0.036, math.cos(a) * 0.036) for a in (math.tau * k / 16 for k in range(16))], 0.0065, claro_, 7, fechado=True)
    elos = [Vector((-math.cos(math.pi * k / 60) * 0.118, 0.592 - 0.17 * math.sin(math.pi * k / 60), math.sin(math.pi * k / 60) * 0.128)) for k in range(61)]
    linha, resto = [elos[0]], 0.0
    for a, b in zip(elos, elos[1:]):
        resto += (b - a).length
        if resto >= 0.036: linha.append(b); resto = 0.0
    for k, (a, b) in enumerate(zip(linha, linha[1:] + [elos[-1]])):
        eixo, meio = (b - a).normalized(), (a + b) / 2
        fora = Vector((meio.x, 0, meio.z)).normalized()
        lado = eixo.cross(fora).normalized() if k % 2 else fora
        p.cano([meio + eixo * math.sin(t) * 0.025 + lado * math.cos(t) * 0.0115 for t in (math.tau * q / 8 for q in range(8))], 0.0046, claro_, 5, fechado=True, em='d')


@fino('com_cadeira_barbeiro', 0.74, 1.10, 1.22, familia='assento', variantes=2)
def cadeiraBarbeiro(p, rng, i):
    couro, vies = (('CrabShell', 'CastleBannerDark'), ('VerdigrisDark', 'DeepBlack'))[i]
    p.torno([(0.31, 0), (0.315, 0.012), (0.3, 0.03), (0.2, 0.05), (0.1, 0.075), (0.085, 0.1), (0.085, 0.22), (0.1, 0.23), (0.1, 0.25), (0.055, 0.255), (0.055, 0.37), (0.12, 0.385), (0.12, 0.4)], lambda q, k: 'EyeWhite' if q in (1, 2, 3, 4, 5) else cromado, 28)
    p.aneis([[(u, y, v) for u, v in cantosFina(w, d, 0.05, 3)] for y, w, d in ((0.395, 0.5, 0.48), (0.402, 0.54, 0.52), (0.448, 0.54, 0.52), (0.455, 0.52, 0.5))], 'EyeWhite')
    almofadao(p, [(u, v + 0.005) for u, v in cantosFina(0.52, 0.5, 0.08, 4)], 0.45, 0.13, couro, vies, gordo=0.3, fio=0.008)
    with p.frame(0, 0.5, -0.235, 0, -13):
        p.aneis([[(u, 0.31 + v, z) for u, v in cantosFina(w, h, 0.09, 4)] for z, w, h in ((-0.065, 0.4, 0.48), (-0.055, 0.48, 0.56), (-0.035, 0.5, 0.58), (-0.025, 0.5, 0.58))], 'EyeWhite', liso=True)
        p.aneis([[(u, 0.31 + v, z) for u, v in cantosFina(w, h, 0.09, 4)] for z, w, h in ((-0.026, 0.46, 0.54), (0.0, 0.48, 0.56), (0.035, 0.47, 0.55), (0.055, 0.42, 0.5), (0.06, 0.28, 0.36))], couro, liso=True)
        for k in range(3):
            for q in range(3): prego(p, -0.12 + q * 0.12, 0.16 + k * 0.14, 0.056, 0.01, vies, 'z', 0.007, 8)
        for s in (-1, 1): p.cano([(s * 0.06, 0.5, -0.045), (s * 0.06, 0.66, -0.045)], 0.009, cromado, 8)
        p.aneis([[(u, 0.665 + v, z) for u, v in cantosFina(w, h, 0.045, 3)] for z, w, h in ((-0.06, 0.2, 0.09), (-0.05, 0.27, 0.13), (0.0, 0.28, 0.14), (0.03, 0.24, 0.1))], couro, liso=True)
    for s in (-1, 1):
        varreFina(p, suaveFina([(s * 0.29, 0.42, 0.18), (s * 0.315, 0.52, 0.2), (s * 0.32, 0.66, 0.19), (s * 0.32, 0.69, 0.1), (s * 0.32, 0.69, -0.15), (s * 0.3, 0.68, -0.27)], 3), 0.045, 0.03, 'EyeWhite', r=0.01)
        p.aneis([[(s * 0.32 + u, y, -0.01 + v) for u, v in cantosFina(w, d, 0.03, 3)] for y, w, d in ((0.7, 0.07, 0.34), (0.712, 0.082, 0.36), (0.735, 0.08, 0.355), (0.748, 0.055, 0.32))], couro, liso=True)
        varreFina(p, suaveFina([(s * 0.19, 0.42, 0.23), (s * 0.19, 0.36, 0.32), (s * 0.18, 0.2, 0.42), (s * 0.18, 0.13, 0.5)], 3), 0.022, 0.028, cromado)
    p.aneis([[(u, 0.125 + (v + 0.0) * 0.32 + dy, 0.525 + v) for u, v in cantosFina(w, d, 0.04, 3)] for dy, w, d in ((-0.012, 0.42, 0.17), (0.0, 0.44, 0.19), (0.012, 0.43, 0.18))], cromado)
    for k in range(5): p.barra((-0.17, 0.142 + (-0.06 + k * 0.03) * 0.32, 0.465 + k * 0.03), (0.17, 0.142 + (-0.06 + k * 0.03) * 0.32, 0.465 + k * 0.03), 0.008, 0.006, 'Rubber', em='d')
    p.cano(suaveFina([(0.08, 0.2, 0), (0.2, 0.21, 0.02), (0.3, 0.28, 0.04), (0.345, 0.38, 0.05)], 2), 0.0095, cromado, 8)
    p.torno([(0.012, 0.37), (0.018, 0.38), (0.018, 0.42), (0.008, 0.432)], 'DeepBlack', 10, (0.345, 0, 0.05))


@fino('com_penteadeira', 1.28, 0.42, 2.00, frente=0.7, tampos=[(0.86, -0.6, 0.6, -0.15, 0.15)], variantes=2, familia='meridiano')
def penteadeira(p, rng, i):
    m, g, e = (('BirchBark', 'DeepSkin', 'Brass'), ('RoofShingle', 'WoodDark', 'Brass'))[i]
    for sx in (-1, 1):
        for sz in (-1, 1):
            q = suaveFina([(sx * 0.57, 0.52, sz * 0.15), (sx * 0.6, 0.4, sz * 0.165), (sx * 0.575, 0.2, sz * 0.155), (sx * 0.555, 0.06, sz * 0.14), (sx * 0.575, 0.0, sz * 0.165)], 3)
            p.cano(q, [0.034, 0.036, 0.036, 0.034, 0.03, 0.027, 0.024, 0.021, 0.018, 0.016, 0.0155, 0.017, 0.02], m, 10)
    p.bloco(-0.61, 0.5, -0.2, 0.61, 0.83, 0.185, m, 0.008)
    f = lambda y, a: [(u, y, v) for u, v in cantosFina(1.26 + a, 0.395 + a, 0.04, 3)]
    p.aneis([f(0.825, -0.02), f(0.835, 0.02), f(0.848, 0.02), f(0.86, -0.004)], m)
    for x0, x1, y0, y1 in ((-0.59, -0.21, 0.525, 0.665), (-0.59, -0.21, 0.675, 0.815), (0.21, 0.59, 0.525, 0.665), (0.21, 0.59, 0.675, 0.815), (-0.195, 0.195, 0.675, 0.815)):
        p.bloco(x0, y0, 0.18, x1, y1, 0.197, g, 0.006)
        frisa(p, x0 + 0.02, y0 + 0.02, x1 - 0.02, y1 - 0.02, ((0, 0.196), (0.002, 0.2025), (0.007, 0.2025), (0.009, 0.196)), m, em='d')
        p.torno([(0.012, 0.196), (0.007, 0.2), (0.008, 0.209), (0.014, 0.215), (0.011, 0.222), (0.002, 0.224)], e, 12, ((x0 + x1) / 2, (y0 + y1) / 2, 0), 'z')
    for s in (-1, 1): torneadaFina(p, s * 0.43, -0.16, 0.855, 1.55, 0.022, m, (0, 0), 12)
    for s in (-1, 1): p.torno([(0.02, 1.545), (0.026, 1.56), (0.02, 1.58), (0.003, 1.6)], e, 12, (s * 0.43, 0, -0.16)); p.cano([(s * 0.43, 1.42, -0.16), (s * 0.385, 1.42, -0.16)], 0.008, e, 8)
    n = 40
    forma = lambda e_: [(math.cos(t) * (0.4 - e_), 1.43 + (math.sin(t) * (0.5 - e_)) + (0.045 * math.exp(-((t - math.pi / 2) * 3.2) ** 2) if e_ < 0.03 else 0)) for t in (math.tau * k / n for k in range(n))]
    p.aneis([[(u, v, z) for u, v in forma(e_)] for e_, z in ((0.01, -0.19), (0.0, -0.18), (0.0, -0.155), (0.012, -0.142), (0.03, -0.146), (0.04, -0.158))], lambda q, k: e if q == 3 else m, (True, False))
    v = forma(0.038)
    p.face([(x, y, -0.158) for x, y in v], 'GlacierIce')
    for x, l in ((-0.16, 0.09), (0.0, 0.03)): p.face([(x - 0.1, 1.2, -0.156), (x - 0.1 + l, 1.2, -0.156), (x + 0.12 + l, 1.68, -0.156), (x + 0.12, 1.68, -0.156)], 'Frost', 'd')
    for k, (x, z) in enumerate(((-0.52, -0.08), (-0.46, -0.02), (-0.4, -0.1), (-0.52, 0.03))): bemDe(p, 'perfume', x, 0.8605, z, k)
    with p.frame(0.42, 0.86, -0.06, -8):
        p.bloco(-0.09, 0, -0.06, 0.09, 0.05, 0.06, 'CastleBanner', 0.006)
        p.prisma([(-0.092, 0.048), (0.092, 0.048), (0.092, 0.062), (0.07, 0.078), (-0.07, 0.078), (-0.092, 0.062)], 'z', -0.062, 0.062, 'CrabShell')
        p.bloco(-0.012, 0.038, 0.06, 0.012, 0.06, 0.066, 'Brass', em='d')
    with p.frame(0.15, 0.86, 0.06, 24):
        p.cano([(-0.1, 0.012, 0), (-0.02, 0.012, 0)], [0.007, 0.01], e, 8)
        p.aneis([[(u, y, v_) for u, v_ in ((0.035 + math.cos(t) * a, math.sin(t) * a * 0.62) for t in (math.tau * k / 14 for k in range(14)))] for y, a in ((0.008, 0.055), (0.013, 0.06), (0.02, 0.055))], e)
        p.aneis([[(u, y, v_) for u, v_ in ((0.035 + math.cos(t) * a, math.sin(t) * a * 0.62) for t in (math.tau * k / 14 for k in range(14)))] for y, a in ((0.0, 0.044), (0.009, 0.05))], 'BarkDark')


@mer('com_sapatos', 1.60, 0.38, 1.88, frente=0.7)
def sapatos(p, rng, i):
    w, d = 1.6, 0.38
    for s in (-1, 1): p.bloco(s * (w / 2 - 0.02) - 0.02, 0, -d / 2, s * (w / 2 - 0.02) + 0.02, 1.88, d / 2, 'WoodLight')
    p.bloco(-w / 2 + 0.006, 0.01, -d / 2 + 0.006, w / 2 - 0.006, 1.86, -d / 2 + 0.02, 'PlasterCream')
    for l in range(5):
        y = 0.1 + l * 0.37
        p.prisma([(d / 2 - 0.02, y - 0.06), (d / 2 - 0.02, y - 0.03), (-d / 2 + 0.02, y + 0.05), (-d / 2 + 0.02, y + 0.02)], 'x', -w / 2 + 0.04, w / 2 - 0.04, 'WoodLight')
        for k in range(6):
            x, cor = -0.64 + k * 0.255, ('ClothBrown', 'ClothBlack', 'HullRed', 'ClothNavy', 'PlasterCream')[(k * 2 + l) % 5]
            if (k + l * 2) % 7 == 3: continue
            for s in (-1, 1):
                p.bloco(x + s * 0.05 - 0.038, y - 0.006, -0.1, x + s * 0.05 + 0.038, y + 0.045, 0.13, cor)
                p.bloco(x + s * 0.05 - 0.034, y + 0.04, -0.1, x + s * 0.05 + 0.034, y + 0.1, 0.0, cor)


@fino('com_cadeira', 0.44, 0.48, 0.90, familia='assento', variantes=4)
def cadeiraBistro(p, rng, i):
    if i == 0:
        m = 'WoodDark'
        p.torno([(0.002, 0.43), (0.19, 0.428), (0.206, 0.436), (0.21, 0.448), (0.202, 0.46), (0.172, 0.462), (0.166, 0.456), (0.11, 0.453), (0.055, 0.451), (0.002, 0.45)], lambda q, k: m if q < 6 else ('DesertSand', 'KhakiLight')[(q + k) % 2], 24, (0, 0, 0.01))
        arco = [(-0.178, 0, -0.232), (-0.172, 0.22, -0.2), (-0.168, 0.45, -0.17), (-0.168, 0.66, -0.186), (-0.135, 0.81, -0.208), (-0.06, 0.876, -0.22), (0.06, 0.876, -0.22), (0.135, 0.81, -0.208), (0.168, 0.66, -0.186), (0.168, 0.45, -0.17), (0.172, 0.22, -0.2), (0.178, 0, -0.232)]
        p.cano(suaveFina(arco, 2), 0.0135, m, 8)
        p.cano(suaveFina([(-0.1, 0.452, -0.164), (-0.102, 0.6, -0.178), (-0.07, 0.735, -0.197), (0, 0.78, -0.204), (0.07, 0.735, -0.197), (0.102, 0.6, -0.178), (0.1, 0.452, -0.164)], 2), 0.0095, m, 7)
        for s in (-1, 1):
            p.cano([(s * 0.192, 0, 0.215), (s * 0.172, 0.2, 0.182), (s * 0.15, 0.4, 0.145), (s * 0.145, 0.435, 0.135)], [0.0125, 0.0145, 0.0165, 0.0165], m, 9)
            p.cano([(s * 0.166, 0.36, -0.166), (s * 0.166, 0.42, -0.135), (s * 0.166, 0.434, -0.08)], 0.008, m, 6)
        p.cano([(math.cos(math.tau * k / 20) * 0.163, 0.26, 0.0 + math.sin(math.tau * k / 20) * 0.178) for k in range(20)], 0.0085, m, 6, fechado=True)
    elif i == 1:
        tinta = 'BirchBark'
        for s in (-1, 1):
            p.cano([(s * 0.185, 0, -0.215), (s * 0.18, 0.2, -0.19), (s * 0.176, 0.44, -0.176), (s * 0.176, 0.68, -0.19), (s * 0.178, 0.845, -0.216)], [0.014, 0.018, 0.019, 0.0175, 0.0155], tinta, 10)
            p.torno([(0.009, 0.838), (0.017, 0.853), (0.02, 0.868), (0.014, 0.884), (0.003, 0.892)], tinta, 10, (s * 0.178, 0, -0.217))
            torneadaFina(p, s * 0.185, 0.185, 0, 0.462, 0.021, tinta, (0, 0), 10, perfil=((0, 0.6), (0.06, 0.8), (0.1, 0.62), (0.3, 0.95), (0.42, 0.95), (0.45, 1.12), (0.5, 0.8), (0.55, 1.12), (0.6, 0.95), (0.96, 0.95), (1.0, 0.7)))
            for y in (0.15, 0.27): p.cano([(s * 0.184, y, 0.185), (s * 0.182, y, 0.0), (s * 0.182, y, -0.19)], [0.0085, 0.0115, 0.0085], tinta, 7)
        for y in (0.13, 0.25): p.cano([(-0.185, y, 0.185), (0, y, 0.185), (0.185, y, 0.185)], [0.009, 0.013, 0.009], tinta, 7)
        p.cano([(-0.182, 0.2, -0.19), (0.182, 0.2, -0.19)], 0.0095, tinta, 7)
        quadra = lambda f, y: [(sx * 0.202 * f, y, 0.005 + sz * 0.197 * f) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        aneis = [quadra(0.9, 0.424), quadra(1.0, 0.434), quadra(1.0, 0.452)] + [quadra(0.96 - 0.12 * q, 0.468 - 0.0022 * q + (0.0015 if q % 2 else 0)) for q in range(8)]
        p.aneis(aneis, lambda q, k: ('Hay', 'HayDark')[(q + k) % 2] if q > 1 else 'HayDark')
        for q, (y, h) in enumerate(((0.555, 0.05), (0.66, 0.055), (0.775, 0.075))):
            z = -0.18 - 0.03 * max(0, y - 0.55) / 0.25
            topo = lambda u, h=h: h * (1 + 0.28 * math.sin(math.pi * u))
            malhaFina(p, lambda u, v, y=y, z=z: (0.172 - 0.344 * u, y - h / 2 + topo(u) * v, z - 0.03 * math.sin(math.pi * u) - 0.02 * v * h / 0.075 + 0.005), 8, 2, 'LabTeal' if q == 2 else tinta, 0.012)
    elif i == 2:
        m, pano, vies = 'WoodLight', 'ClothOlive', 'ClothKhaki'
        for s in (-1, 1):
            p.cano([(s * 0.2, 0, 0.215), (s * 0.165, 0.415, 0.15)], [0.0105, 0.0205], m, 10)
            varreFina(p, suaveFina([(s * 0.2, 0, -0.232), (s * 0.182, 0.22, -0.196), (s * 0.172, 0.42, -0.158), (s * 0.168, 0.62, -0.178), (s * 0.165, 0.83, -0.222)], 3), 0.022, 0.036, m, escala=lambda t: 0.62 + 0.6 * math.sin(math.pi * min(1, t * 1.05)) ** 0.7)
            varreFina(p, [(s * 0.166, 0.405, 0.15), (s * 0.17, 0.405, -0.155)], 0.02, 0.045, m)
        for z in (0.148, -0.158): varreFina(p, [(-0.166, 0.405, z), (0.166, 0.405, z)], 0.02, 0.045, m, (0, 0, 1))
        contorno = [(u, v + 0.012) for u, v in cantosFina(0.42, 0.395, 0.06, 3)]
        almofadao(p, contorno, 0.424, 0.05, pano, vies, gordo=0.4)
        malhaFina(p, lambda u, v: (0.2 - 0.4 * u, 0.62 + 0.245 * v - 0.03 * (2 * u - 1) ** 4 * (1 if v > 0.5 else -0.7) * (2 * v - 1) ** 2, -0.168 - 0.05 * v - 0.03 * (1 - (2 * u - 1) ** 2)), 10, 5, m, 0.013)
        malhaFina(p, lambda u, v: (0.172 - 0.344 * u, 0.645 + 0.195 * v, -0.16 - 0.04 * v - 0.03 * (1 - (2 * u - 1) ** 2) + 0.022 * (math.sin(math.pi * u) * math.sin(math.pi * v)) ** 0.35), 10, 6, pano, 0.026)
        for s in (-1, 1): prego(p, s * 0.185, 0.74, -0.171, 0.007, 'Brass')
    else:
        m, c = 'RoofShingle', 'WoodDark'
        sela = [(0.17, -0.165), (0.205, -0.06), (0.212, 0.07), (0.195, 0.17), (0.11, 0.206), (0, 0.212), (-0.11, 0.206), (-0.195, 0.17), (-0.212, 0.07), (-0.205, -0.06), (-0.17, -0.165), (-0.08, -0.188), (0.08, -0.188)]
        p.aneis([[(x * f, y + d_ * (1 if z > 0.1 else 0.3), z * f) for x, z in sela] for f, y, d_ in ((0.86, 0.418, 0), (0.97, 0.428, 0), (1.0, 0.442, 0), (0.985, 0.456, 0), (0.93, 0.461, 0), (0.6, 0.452, 0.002), (0.25, 0.448, 0.004))], m, liso=True)
        for sx in (-1, 1):
            for sz in (-1, 1): torneadaFina(p, sx * 0.13, sz * 0.12, 0, 0.43, 0.0195, c, (sx * 0.062, sz * 0.1), 10)
        for sx in (-1, 1): p.cano([(sx * 0.17, 0.17, 0.18), (sx * 0.168, 0.17, 0.0), (sx * 0.17, 0.17, -0.18)], [0.0085, 0.0135, 0.0085], c, 8)
        p.cano([(-0.168, 0.17, 0), (0, 0.17, 0), (0.168, 0.17, 0)], [0.0085, 0.0135, 0.0085], c, 8)
        p.cano(suaveFina([(-0.168, 0.45, -0.13), (-0.186, 0.6, -0.165), (-0.17, 0.755, -0.2), (-0.1, 0.862, -0.222), (0, 0.886, -0.227), (0.1, 0.862, -0.222), (0.17, 0.755, -0.2), (0.186, 0.6, -0.165), (0.168, 0.45, -0.13)], 3), 0.0125, c, 8)
        for q in range(7):
            u = (q - 3) / 3
            alto = 0.876 - 0.115 * abs(u * 0.82) ** 2.6
            p.cano([(u * 0.115, 0.45, -0.15 + 0.012 * u * u), (u * 0.13, 0.62, -0.178), (u * 0.145, alto - 0.012 * abs(u), -0.223 + 0.012 * u * u)], [0.006, 0.0085, 0.0055], m, 6)


@fino('com_espelho', 0.66, 0.04, 0.86, onde='parede', solido=None, variantes=4, familia='meridiano')
def espelhoParede(p, rng, i):
    n = 36
    def forma(e, i=i):
        if i == 0: return [(math.cos(math.tau * k / n) * (0.33 - e), 0.43 + math.sin(math.tau * k / n) * (0.43 - e)) for k in range(n)]
        if i == 1: return [(0.33 - e, e), (0.33 - e, 0.56)] + [(math.cos(math.pi * k / 16) * (0.33 - e), 0.56 + math.sin(math.pi * k / 16) * (0.3 - e)) for k in range(1, 16)] + [(-0.33 + e, 0.56), (-0.33 + e, e)]
        return [(u, 0.43 + v) for u, v in cantosFina(0.66 - 2 * e, 0.86 - 2 * e, max(0.003, (0.004 if i == 2 else 0.09) - e * 0.6), 1 if i == 2 else 4)]
    cores = (('BirchBark', 'WinterShade'), ('Brass', 'BrassDark'), ('WoodDark', 'Brass'), ('SteelGrayLight', 'SteelGrayDark'))[i]
    p.aneis([[(u, v, z) for u, v in forma(e)] for e, z in ((0, 0), (0, 0.022), (0.008, 0.034), (0.022, 0.039), (0.034, 0.031), (0.04, 0.033), (0.048, 0.016))], lambda q, k: cores[1] if q == 4 else cores[0], (True, False))
    v = forma(0.046)
    b = forma(0.06)
    p.face([(x, y, 0.0185) for x, y in b], 'GlacierIce')
    for k in range(len(b)):
        a, c = b[k], b[(k + 1) % len(b)]
        d, e = v[k], v[(k + 1) % len(v)]
        if math.dist(a, c) > 1e-4: p.face([(*d, 0.0172), (*e, 0.0172), (*c, 0.0185), (*a, 0.0185)], 'Ice' if (a[0] + c[0]) < 0 else 'Frost')
    for x, l in ((-0.1, 0.05), (0.0, 0.018)):
        q = cortaFina([(x - 0.12, 0.2), (x - 0.12 + l, 0.2), (x + 0.16 + l, 0.68), (x + 0.16, 0.68)], -0.24, 0.1, 0.24, 0.76)
        p.face([(u, v, 0.0203) for u, v in q], 'Frost', 'd')
    if i == 0:
        for k in range(12):
            a = math.tau * k / 12
            p.torno([(0.012, 0.034), (0.008, 0.0395), (0.002, 0.04)], 'BirchBark', 8, (math.cos(a) * 0.308, 0.43 + math.sin(a) * 0.408, 0), 'z', em='d')


@fino('com_mural', 4.20, 0.06, 2.20, 'painel de azulejo pintado: barcos, sol e gaivotas', onde='parede', solido=None, familia='meridiano')
def mural(p, rng, i):
    frisa(p, -2.1, 0, 2.1, 2.2, ((0, 0), (0, 0.04), (0.012, 0.052), (0.03, 0.054), (0.05, 0.04), (0.06, 0.018)), ('CavernRock', 'BossReserved05', 'BossReserved05', 'EyeWhite', 'BossReserved05'))
    t = Pintura(p, -2.04, 0.06, 2.04, 2.14, 0.018, 0.0018)
    t.faixas(0.36, 1.0, ('DuneLight', 'PlasterPeach', 'WormSkin', 'GlacierIce', 'IceDark', 'BossReserved07'))
    for q in range(16):
        a, b = math.tau * q / 16, math.tau * (q + 0.5) / 16
        k = t.w / t.h
        t.pol([(0.7 + math.cos(a) * 0.1, 0.62 + math.sin(a) * 0.1 * k), (0.7 + math.cos(b) * 0.1, 0.62 + math.sin(b) * 0.1 * k), (0.7 + math.cos(b) * 0.5, 0.62 + math.sin(b) * 0.5 * k), (0.7 + math.cos(a) * 0.5, 0.62 + math.sin(a) * 0.5 * k)], 'DuneLight', False)
    t.sobe()
    for r, c in ((0.115, 'BruteLight'), (0.095, 'BlossomYellow'), (0.065, 'Flash')): t.bola(0.7, 0.62, r, c, 32)
    t.onda(0.3, [(q / 24, 0.42 + 0.13 * max(0, math.sin(q * 0.42 + 0.5)) * (1 if q < 11 else 0.5 if q > 18 else 0.1)) for q in range(25)], 'PineLight')
    t.onda(0.3, [(q / 24, 0.4 + 0.08 * max(0, math.sin(q * 0.5 + 1.6)) * (1 if q < 9 else 0.8 if q > 19 else 0.0)) for q in range(25)], 'PineMid')
    for q, (v, c, f) in enumerate(((0.4, 'BossReserved07', 'WaterShallow'), (0.31, 'WaterDeep', 'Frost'), (0.21, 'BossReserved02', 'WaterShallow'), (0.1, 'DeepBlue', 'Frost'))):
        pts = [(k / 48, v + 0.022 * math.sin(k * 0.95 + q * 1.7)) for k in range(49)]
        t.onda(0, pts, c)
        for k in range(1, 48, 2): t.pol([(pts[k][0] - 0.022, pts[k][1] - 0.028), (pts[k][0], pts[k][1] - 0.012), (pts[k][0] + 0.026, pts[k][1] - 0.03), (pts[k][0], pts[k][1] - 0.022)], f, False)
        t.sobe()
        if q == 0: velaDe(t, 0.5, 0.42, 0.5, 'DeepBlue', 'EyeWhite', 'WormSkin')
        if q == 1: velaDe(t, 0.24, 0.32, 1.25, 'CrabShell', 'EyeWhite', 'PlasterCream')
        if q == 2: velaDe(t, 0.88, 0.22, 0.95, 'WoodDark', 'BruteLight', 'BlossomYellow')
    for u, v, s in ((0.42, 0.82, 1.0), (0.5, 0.9, 0.7), (0.08, 0.78, 0.8), (0.93, 0.85, 1.1)): t.pol([(u - 0.045 * s, v + 0.045 * s), (u - 0.015 * s, v + 0.05 * s), (u, v + 0.012 * s), (u + 0.016 * s, v + 0.055 * s), (u + 0.05 * s, v + 0.045 * s), (u + 0.018 * s, v + 0.032 * s), (u, v - 0.016 * s), (u - 0.018 * s, v + 0.03 * s)], 'EyeWhite', False)
    t.sobe()
    for k in range(1, 14): t.ret(k / 14 - 0.0006, 0, k / 14 + 0.0006, 1, 'WinterShade', False)
    t.sobe()
    for k in range(1, 7): t.ret(0, k / 7 - 0.0012, 1, k / 7 + 0.0012, 'WinterShade', False)


@fino('com_criado', 0.44, 0.43, 0.98, luz=(0, 0.92, 0.05), variantes=3, familia='meridiano')
def criadoLeve(p, rng, i):
    m, frente, metal = (('WoodLight', 'LogLight', 'Brass'), ('BirchBark', 'DeepSkin', 'Brass'), ('RoofShingle', 'WoodDark', 'BrassDark'))[i]
    for sx in (-1, 1):
        for sz in (-1, 1): p.cano([(sx * 0.195, 0, sz * 0.18), (sx * 0.165, 0.22, sz * 0.15)], [0.0115, 0.02], m, 10)
    p.bloco(-0.205, 0.2, -0.19, 0.205, 0.225, 0.19, m, 0.007)
    p.bloco(-0.205, 0.225, -0.19, -0.183, 0.565, 0.19, m, 0.006)
    p.bloco(0.183, 0.225, -0.19, 0.205, 0.565, 0.19, m, 0.006)
    p.bloco(-0.184, 0.224, -0.188, 0.184, 0.565, -0.172, m)
    p.bloco(-0.184, 0.385, -0.173, 0.184, 0.4, 0.18, m)
    p.bloco(-0.179, 0.405, 0.165, 0.179, 0.558, 0.19, frente, 0.007)
    p.bloco(-0.179, 0.401, -0.16, 0.179, 0.42, 0.166, m)
    varreFina(p, [(-0.045, 0.485, 0.189), (-0.038, 0.485, 0.208), (0.038, 0.485, 0.208), (0.045, 0.485, 0.189)], 0.011, 0.007, metal, (0, 1, 0), em='d')
    p.aneis([[(u, y, v) for u, v in cantosFina(0.44 - e, 0.41 - e, 0.03, 2)] for y, e in ((0.56, 0.02), (0.568, 0.0), (0.578, 0.0), (0.585, 0.012))], m)
    for q, (c, w, h, g) in enumerate((('BossReserved05', 0.15, 0.03, 6), ('CrabShell', 0.13, 0.026, -9))):
        with p.frame(0.03, 0.225 + (0.031 if q else 0), 0.03, g + 90):
            p.bloco(-w * 0.66, 0, -w * 0.5, w * 0.66, 0.006, w * 0.5, c)
            p.bloco(-w * 0.66, h - 0.006, -w * 0.5, w * 0.66, h, w * 0.5, c)
            p.bloco(-w * 0.62, 0.0055, -w * 0.5, w * 0.62, h - 0.0055, w * 0.46, 'Bone')
            p.bloco(-w * 0.66, 0, -w * 0.5 - 0.004, w * 0.66, h, -w * 0.5 + 0.004, c)
    x, z = -0.07, -0.03
    p.torno([(0.058, 0.585), (0.06, 0.592), (0.05, 0.602), (0.022, 0.61), (0.03, 0.635), (0.046, 0.665), (0.044, 0.695), (0.022, 0.725), (0.012, 0.735), (0.012, 0.8)], ('CrabShell', 'EyeWhite', 'Brass')[i], 16, (x, 0, z))
    n, pano = 24, ('CharFur', 'AlienPale', 'MummyCloth')[i]
    sr = lambda r, y: [(x + math.cos(math.tau * k / n) * r * (1 + 0.018 * (-1) ** k), y, z + math.sin(math.tau * k / n) * r * (1 + 0.018 * (-1) ** k)) for k in range(n)]
    p.aneis([sr(0.138, 0.775), sr(0.14, 0.785), sr(0.088, 0.965), sr(0.086, 0.975), sr(0.082, 0.975), sr(0.132, 0.778)], lambda q, k: 'CrabShell' if q in (0, 2) and i == 0 else 'Brass' if q in (0, 2) else pano, (False, False))
    p.torno([(0.1365, 0.7762), (0.002, 0.7768)], 'PlasterCream', n, (x, 0, z), tampas=(False, False), em='g')
    p.torno([(0.083, 0.968), (0.002, 0.9685)], 'PlasterCream', n, (x, 0, z), tampas=(False, False), em='g')
    p.torno([(0.012, 0.8), (0.006, 0.968), (0.009, 0.975), (0.003, 0.98)], 'Brass', 8, (x, 0, z))
    with p.frame(0.12, 0.585, 0.06, 14):
        p.bloco(-0.052, 0, -0.075, 0.052, 0.004, 0.075, ('LabTeal', 'CrabRed', 'BossReserved02')[i])
        p.bloco(-0.05, 0.003, -0.073, 0.048, 0.02, 0.073, 'Bone')
        p.bloco(-0.052, 0.019, -0.075, 0.052, 0.023, 0.075, ('LabTeal', 'CrabRed', 'BossReserved02')[i])
        p.bloco(-0.055, 0, -0.075, -0.049, 0.023, 0.075, ('LabTeal', 'CrabRed', 'BossReserved02')[i])
        p.bloco(-0.025, 0.0225, -0.05, 0.03, 0.0242, -0.03, 'BlossomYellow', em='d')


@fino('com_vaso', 0.42, 0.67, 0.80, variantes=3, familia='meridiano')
def vasoLeve(p, rng, i):
    cor, assento = ('DeepSkin', 'AlienPale', 'EyeWhite')[i], ('EyeWhite', 'EyeWhite', 'LogLight')[i]
    loucaOval(p, ((0.0, 0.118, 0.2, 0.0, 1.0), (0.025, 0.12, 0.2, 0.0, 1.0), (0.05, 0.102, 0.18, 0.0, 1.0), (0.16, 0.092, 0.165, 0.015, 1.1), (0.25, 0.12, 0.2, 0.05, 1.0), (0.33, 0.168, 0.235, 0.085, 0.9), (0.375, 0.183, 0.25, 0.095, 0.88), (0.392, 0.183, 0.25, 0.095, 0.88), (0.396, 0.172, 0.238, 0.095, 0.88), (0.394, 0.135, 0.19, 0.1, 0.9), (0.33, 0.115, 0.16, 0.1, 0.9), (0.24, 0.05, 0.07, 0.08, 1.0)), lambda q, k: cor if q < 10 else 'EyeWhite')
    loucaOval(p, ((0.262, 0.07, 0.1, 0.085, 1.0), (0.263, 0.002, 0.002, 0.085, 1.0)), 'WaterShallow', tampas=(False, False))
    loucaOval(p, ((0.396, 0.182, 0.25, 0.095, 0.86), (0.403, 0.188, 0.256, 0.095, 0.86), (0.412, 0.184, 0.252, 0.095, 0.86), (0.414, 0.15, 0.215, 0.098, 0.86), (0.404, 0.126, 0.182, 0.1, 0.9), (0.396, 0.126, 0.182, 0.1, 0.9)), assento, tampas=(False, False))
    p.bloco(-0.11, 0.3, -0.32, 0.11, 0.394, -0.09, cor, 0.02)
    p.aneis([[(u, y, -0.225 + v) for u, v in cantosFina(w, d, 0.045, 3)] for y, w, d in ((0.385, 0.34, 0.15), (0.4, 0.355, 0.165), (0.6, 0.38, 0.185), (0.745, 0.385, 0.19))], cor, liso=True)
    p.aneis([[(u, y, -0.225 + v) for u, v in cantosFina(w, d, 0.05, 3)] for y, w, d in ((0.745, 0.4, 0.205), (0.752, 0.412, 0.215), (0.772, 0.412, 0.215), (0.784, 0.38, 0.18))], cor, liso=True)
    p.torno([(0.026, 0.782), (0.026, 0.791), (0.02, 0.795), (0.017, 0.79), (0.001, 0.79)], cromado, 14, (0, 0, -0.225))
    tampa = [(0.1, 0.0), (0.165, 0.05), (0.183, 0.13), (0.18, 0.21), (0.155, 0.29), (0.105, 0.35), (0.04, 0.378), (-0.04, 0.378), (-0.105, 0.35), (-0.155, 0.29), (-0.18, 0.21), (-0.183, 0.13), (-0.165, 0.05), (-0.1, 0.0)]
    with p.frame(0, 0.412, -0.117): laminaFina(p, [(u, v * 0.88) for u, v in tampa], 0.02, assento, lambda u, v, t: (u, v, t), 0.006, liso=True)
    for s in (-1, 1):
        p.cano([(s * 0.075 - 0.02, 0.413, -0.108), (s * 0.075 + 0.02, 0.413, -0.108)], 0.011, cromado, 8, em='d')
        p.torno([(0.011, 0.02), (0.011, 0.034), (0.004, 0.038)], cromado, 8, (s * 0.105, 0, -0.04), em='d')
    p.cano([(0.14, 0.4, -0.27), (0.17, 0.3, -0.27), (0.17, 0.16, -0.285), (0.17, 0.14, -0.33)], 0.007, cromado, 7, 0.03, em='d')


@fino('com_pia', 0.56, 0.46, 0.97, variantes=3, familia='meridiano')
def piaLeve(p, rng, i):
    cor = ('DeepSkin', 'AlienPale', 'EyeWhite')[i]
    p.aneis([[(u, y, z + v) for u, v in cantosFina(w, d, min(w, d) * 0.42, 4)] for y, w, d, z in ((0, 0.24, 0.21, -0.07), (0.02, 0.24, 0.21, -0.07), (0.045, 0.2, 0.18, -0.075), (0.16, 0.15, 0.145, -0.08), (0.45, 0.14, 0.135, -0.08), (0.62, 0.17, 0.155, -0.08), (0.7, 0.22, 0.2, -0.07))], cor, liso=True)
    f = lambda y, w, d, r, z=0.0: [(u, y, z + v) for u, v in cantosFina(w, d, r, 5)]
    p.aneis([f(0.68, 0.24, 0.22, 0.1, -0.05), f(0.715, 0.38, 0.32, 0.13, -0.02), f(0.77, 0.51, 0.42, 0.14), f(0.8, 0.548, 0.45, 0.13), f(0.83, 0.555, 0.455, 0.13), f(0.842, 0.54, 0.44, 0.125), f(0.838, 0.46, 0.31, 0.13, 0.04), f(0.82, 0.43, 0.285, 0.13, 0.04), f(0.76, 0.34, 0.22, 0.1, 0.03), f(0.735, 0.1, 0.08, 0.035, 0.02)], cor, liso=True)
    p.torno([(0.02, 0.735), (0.022, 0.739), (0.014, 0.739), (0.012, 0.736)], cromado, 12, (0, 0, 0.02), em='d')
    p.bloco(-0.255, 0.835, -0.226, 0.255, 0.862, -0.196, cor, 0.01)
    p.torno([(0.026, 0.838), (0.026, 0.848), (0.017, 0.855), (0.015, 0.9), (0.012, 0.925)], cromado, 14, (0, 0, -0.155))
    p.cano(suaveFina([(0, 0.92, -0.155), (0, 0.955, -0.14), (0, 0.957, -0.09), (0, 0.925, -0.055), (0, 0.905, -0.052)], 3), 0.0105, cromado, 9)
    for s in (-1, 1):
        p.torno([(0.021, 0.838), (0.021, 0.846), (0.011, 0.853), (0.01, 0.885), (0.015, 0.89), (0.012, 0.9)], cromado, 12, (s * 0.11, 0, -0.155))
        for a in (0.4, 0.4 + math.pi / 2): p.cano([(s * 0.11 - math.cos(a) * 0.03, 0.886, -0.155 - math.sin(a) * 0.03), (s * 0.11 + math.cos(a) * 0.03, 0.886, -0.155 + math.sin(a) * 0.03)], 0.0055, cromado, 7)
        p.torno([(0.008, 0.9), (0.006, 0.903)], ('CrabRed', 'VeilBlue')[s > 0], 8, (s * 0.11, 0, -0.155), em='d')
    with p.frame(0.2, 0.841, -0.115, 20): p.aneis([[(u, y, v) for u, v in cantosFina(w, d, 0.018, 3)] for y, w, d in ((0, 0.07, 0.045), (0.006, 0.078, 0.05), (0.016, 0.074, 0.047), (0.021, 0.055, 0.032))], ('BruteLight', 'EyeWhite', 'AlienPale')[i], liso=True, em='d')


@fino('com_box', 1.00, 1.00, 2.04, solido=[(-0.5, 0, -0.5, 0.5, 0.1, 0.5), (0.46, 0.1, -0.5, 0.5, 2.0, 0.5)], centra='', variantes=3, familia='meridiano')
def boxLeve(p, rng, i):
    f = lambda y, a, r: [(u, y, v) for u, v in cantosFina(a, a, r, 3)]
    p.aneis([f(0, 0.96, 0.04), f(0.012, 0.98, 0.05), f(0.08, 0.98, 0.05), f(0.092, 0.965, 0.045), f(0.09, 0.88, 0.06), f(0.055, 0.86, 0.06), f(0.052, 0.8, 0.05)], 'EyeWhite')
    p.aneis([f(0.0535, 0.12, 0.05), f(0.057, 0.115, 0.05), f(0.057, 0.09, 0.04)], cromado)
    for k in range(-2, 3): p.bloco(k * 0.016 - 0.004, 0.057, -0.03, k * 0.016 + 0.004, 0.0585, 0.03, 'DeepBlack', em='d')
    for k in range(7):
        for q in range(7):
            if abs(k - 3) + abs(q - 3) > 1: p.bloco(-0.315 + k * 0.105 - 0.03, 0.051, -0.315 + q * 0.105 - 0.03, -0.315 + k * 0.105 + 0.03, 0.0545, -0.315 + q * 0.105 + 0.03, 'WinterShade', em='d')
    for x, z in ((0.47, -0.47), (0.47, 0.47)): p.bloco(x - 0.016, 0.085, z - 0.016, x + 0.016, 1.995, z + 0.016, 'SteelGrayLight', 0.006)
    for y in (0.092, 1.965): p.bloco(0.456, y, -0.456, 0.484, y + 0.028, 0.456, 'SteelGrayLight', 0.006)
    p.bloco(0.467, 0.118, -0.455, 0.473, 1.967, 0.455, 'Glass', em='v')
    p.bloco(0.46, 0.95, -0.456, 0.48, 0.975, 0.456, 'SteelGrayLight', 0.006)
    p.cano([(-0.49, 1.97, 0.47), (0.47, 1.97, 0.47)], 0.0115, cromado, 10)
    p.torno([(0.026, -0.498), (0.026, -0.488), (0.014, -0.482)], cromado, 14, (0, 1.97, 0.47), 'x')
    pano, faixa = (('IceDark', 'EyeWhite'), ('BlossomYellow', 'EyeWhite'), ('EyeWhite', 'LabTeal'))[i]
    m = 34
    onda = lambda k, g: 0.47 + g * math.sin(k * math.tau / 4.25) + g * 0.35 * math.sin(k * 0.9)
    larg = 0.52
    dobra = lambda t, g, e: [(-0.47 + larg * k / m, onda(k, g) + e) for k in range(m + 1)]
    linhas = []
    for y, g in ((0.12, 0.026), (0.2, 0.026), (0.23, 0.026), (0.26, 0.026), (0.29, 0.026), (1.2, 0.023), (1.86, 0.022), (1.94, 0.018)):
        a = dobra(0, g, 0.003)
        linhas.append([(x, y, z) for x, z in a] + [(x, y, z - 0.006) for x, z in reversed(a)])
    p.aneis(linhas, lambda q, k: faixa if q in (1, 3) else pano, liso=True)
    for k in range(9):
        x = -0.455 + k * larg / 8.6
        p.cano([(x, 1.955 + math.sin(t) * 0.026, 0.47 + math.cos(t) * 0.017) for t in (math.tau * q / 9 for q in range(9))], 0.003, 'Brass', 5, fechado=True, em='d')
    p.torno([(0.032, -0.498), (0.032, -0.49), (0.018, -0.482)], cromado, 16, (-0.15, 1.1, 0), 'z')
    p.cano([(-0.15, 1.1, -0.49), (-0.15, 1.1, -0.465), (-0.15, 1.98, -0.465), (-0.15, 2.02, -0.41), (-0.15, 2.015, -0.25), (-0.15, 1.985, -0.23)], 0.0105, cromado, 10, 0.03)
    p.torno([(0.014, 2.0), (0.018, 1.985), (0.03, 1.965), (0.088, 1.95), (0.092, 1.94), (0.084, 1.936)], cromado, 20, (-0.15, 0, -0.225))
    for s in (-1, 1):
        p.torno([(0.024, -0.498), (0.024, -0.488), (0.012, -0.48), (0.012, -0.455), (0.02, -0.45), (0.018, -0.436)], cromado, 14, (-0.15 + s * 0.11, 1.0, 0), 'z')
        p.torno([(0.008, -0.436), (0.006, -0.433)], ('CrabRed', 'VeilBlue')[s > 0], 8, (-0.15 + s * 0.11, 1.0, 0), 'z', em='d')
    p.cano([(-0.26, 1.0, -0.485), (-0.04, 1.0, -0.485)], 0.008, cromado, 8)
    p.bloco(0.12, 1.16, -0.498, 0.4, 1.172, -0.39, cromado, 0.0)
    for z in (-0.39,): p.cano([(0.12, 1.172, -0.49), (0.12, 1.195, z), (0.4, 1.195, z), (0.4, 1.172, -0.49)], 0.004, cromado, 6, em='d')
    garrafaDe(p, 0.19, 1.172, -0.44, 2, 0.62)
    p.bloco(0.26, 1.172, -0.465, 0.35, 1.195, -0.41, ('AlienPale', 'EyeWhite', 'DeepSkin')[i], 0.01)


@fino('com_porta_elevador', 1.74, 0.10, 2.70, onde='parede', familia='meridiano')
def portaElevador(p, rng, i):
    p.bloco(-0.76, 0.01, 0, 0.76, 2.32, 0.02, 'LeadGray')
    for s in (-1, 1):
        x0, x1 = (0.004, 0.755) if s > 0 else (-0.755, -0.004)
        p.bloco(x0, 0.018, 0.02, x1, 2.25, 0.044, 'SteelGrayLight', 0.0)
        for y0, y1 in ((0.09, 0.72), (0.8, 1.42), (1.5, 2.17)):
            frisa(p, x0 + 0.06, y0, x1 - 0.06, y1, ((0, 0.0435), (0.0, 0.052), (0.014, 0.054), (0.02, 0.0445)), 'Brass')
        cx, cy = x0 + 0.3755, 1.835
        for k in range(9):
            a = math.pi * (k + 0.5) / 9
            c, q = math.cos(a), math.sin(a)
            p.prisma([(cx + c * 0.05 - q * 0.007, 1.56 + q * 0.05 + c * 0.007), (cx + c * 0.05 + q * 0.007, 1.56 + q * 0.05 - c * 0.007), (cx + c * 0.25 + q * 0.016, 1.56 + q * 0.42 - c * 0.016), (cx + c * 0.25 - q * 0.016, 1.56 + q * 0.42 + c * 0.016)], 'z', 0.043, 0.05, 'Brass')
        p.prisma([(cx + 0.055 * math.cos(math.pi * k / 10), 1.555 + 0.055 * math.sin(math.pi * k / 10)) for k in range(11)], 'z', 0.043, 0.054, 'BrassDark')
        for y in (0.405, 1.11):
            for e, c, z in ((0.2, 'Brass', 0.05), (0.15, 'SteelGrayDark', 0.055), (0.07, 'Brass', 0.06)): p.prisma([(cx - e, y), (cx, y - e * 1.1), (cx + e, y), (cx, y + e * 1.1)], 'z', z - 0.012, z, c)
        frisa(p, min(s * 0.77, s * 0.868), 0, max(s * 0.77, s * 0.868), 2.36, ((0, 0.0), (0.0, 0.074), (0.012, 0.084), (0.024, 0.074), (0.034, 0.08)), ('Brass', 'BrassDark', 'Brass', 'Brass'))
        p.bloco(min(s * 0.804, s * 0.834), 0.034, 0.05, max(s * 0.804, s * 0.834), 2.326, 0.08, 'Brass')
    p.bloco(-0.755, 0, 0.008, 0.755, 0.018, 0.09, 'BrassDark', 0.0)
    perfil = [(0, 0), (0.0, 0.082), (0.02, 0.088), (0.04, 0.078), (0.09, 0.078), (0.105, 0.092), (0.13, 0.095), (0.13, 0.0)]
    p.aneis([[(x, 2.3 + v, z) for v, z in perfil] for x in (-0.87, 0.87)], 'Brass')
    meia = [(math.cos(math.pi * k / 20) * 0.26, 2.43 + math.sin(math.pi * k / 20) * 0.26) for k in range(21)]
    laminaFina(p, meia, 0.06, 'Brass', lambda u, v, t: (u, v, t), 0.01)
    laminaFina(p, [(u * 0.84, 2.445 + (v - 2.43) * 0.82) for u, v in meia], 0.006, 'Bone', lambda u, v, t: (u, v, 0.0585 + t), 0.002)
    for k in range(6):
        a = math.pi * (0.1 + 0.8 * k / 5)
        p.texto('T12345'[k], (math.cos(a) * 0.175, 2.445 + math.sin(a) * 0.17, 0.0655), 0.042, 'DeepBlack', em='d')
    p.barra((0, 2.45, 0.067), (0.085, 2.56, 0.067), 0.011, 0.004, 'CrabShell')
    p.torno([(0.018, 0.063), (0.018, 0.071), (0.008, 0.074)], 'BrassDark', 14, (0, 2.45, 0), 'z')
    p.bloco(-0.33, 1.2, 0.055, 0.33, 1.5, 0.07, 'Bone', 0.006)
    frisa(p, -0.33, 1.2, 0.33, 1.5, ((0.008, 0.069), (0.008, 0.074), (0.02, 0.074), (0.02, 0.069)), 'CrabShell')
    p.texto('PARADO', (0, 1.38, 0.0745), 0.1, 'CrabShell', largura=0.52, em='d')
    p.texto('USE A ESCADA', (0, 1.265, 0.0745), 0.042, 'DeepBlack', largura=0.5, em='d')
    p.cano([(-0.28, 1.5, 0.062), (0, 1.68, 0.052), (0.28, 1.5, 0.062)], 0.0035, 'Rope', 5, em='d')
    p.torno([(0.014, 0.043), (0.014, 0.058), (0.008, 0.064)], 'Brass', 10, (0, 1.68, 0), 'z')


@mer('com_banca_flores', 2.16, 1.09, 1.19, frente=0.8, solido=[(-1.08, 0, -0.52, 1.08, 0.75, 0.52)])
def bancaFlores(p, rng, i):
    fm.livre(p)
    especies_ = (('rosa', 0), ('girassol', 0), ('tulipa', 2), ('margarida', 0), ('lavanda', 0), ('tulipa', 1), ('rosa', 1), ('margarida', 1), ('tulipa', 0), ('rosa', 2))
    for k, (z, y) in enumerate(((0.33, 0.2), (-0.02, 0.4), (-0.36, 0.6))):
        for q in range(3): fm.chanfrado(p, -1.08, y - 0.035, z - 0.165 + q * 0.112, 1.08, y, z - 0.165 + q * 0.112 + 0.106, ('WoodLight', 'PlankLight')[(q + k) % 2], 0.006)
        p.bloco(-1.06, y - 0.12, z + 0.13, 1.06, y - 0.03, z + 0.155, 'PlankDark')
        for sx in (-1, 0, 1):
            p.bloco(sx * 1.0 - 0.03, 0, z + 0.07, sx * 1.0 + 0.03, y - 0.03, z + 0.128, 'WoodDark', 0.006)
            p.bloco(sx * 1.0 - 0.03, 0, z - 0.14, sx * 1.0 + 0.03, y - 0.03, z - 0.085, 'WoodDark', 0.006)
        for q in range(5):
            x, (e, c) = -0.86 + q * 0.43, especies_[(q * 3 + k * 4) % 10]
            fm.balde(p, x, y, z, 0.115, 0.22, ('SteelGrayLight', 'SlimeDark', 'LabTeal', 'EyeWhite')[(q + k * 2) % 4], ('MetalLight', 'EyeWhite', 'EyeWhite', 'LabTeal')[(q + k * 2) % 4])
            fm.buque(p, x, y + 0.12, z, 0.4, e, c, (6, 5, 7, 7, 13)[('rosa', 'girassol', 'tulipa', 'margarida', 'lavanda').index(e)], 0.13, q + k * 5, (1.15, 1.1, 1.0, 0.95, 1.0)[('rosa', 'girassol', 'tulipa', 'margarida', 'lavanda').index(e)])
    for sx in (-1, 1): p.barra((sx * 1.0, 0.03, 0.42), (sx * 1.0, 0.03, -0.46), 0.04, 0.05, 'WoodDark')


@fino('com_balcao', 2.00, 0.68, 1.10, frente=0.8, tampos=[(1.1, -0.95, 0.95, -0.3, 0.3)], variantes=3, familia='meridiano')
def balcaoBar(p, rng, i):
    fundo, desenho, meio, m = (('EyeWhite', 'BossReserved07', 'BossReserved05', 'WoodDark'), ('DeepPale', 'LabTeal', 'BlossomYellow', 'RoofShingle'), ('CharFur', 'CrabShell', 'PineMid', 'WoodDark'))[i]
    p.bloco(-0.975, 0.0, -0.05, 0.975, 0.1, 0.2, 'LeadGray')
    p.bloco(-0.975, 0.1, -0.05, 0.975, 1.04, 0.225, m)
    for l in range(4):
        for c in range(9):
            x, y = -0.9 + c * 0.2, 0.12 + l * 0.215
            azulejo(p, x + 0.1, y + 0.1075, 0.22, 0.243, 0.0985, 0.106, (l + c) % 2, fundo, desenho, meio)
    p.bloco(-0.91, 0.978, 0.22, 0.91, 1.04, 0.248, m, 0.008)
    p.bloco(-0.91, 0.085, 0.22, 0.91, 0.122, 0.248, 'LeadGray', 0.008)
    for s in (-1, 1):
        p.bloco(s * 0.945 - 0.05, 0, 0.18, s * 0.945 + 0.05, 1.04, 0.268, m, 0.01)
        frisa(p, s * 0.95 - 0.035, 0.16, s * 0.95 + 0.035, 0.96, ((0, 0.264), (0.0, 0.272), (0.008, 0.274), (0.014, 0.266)), m)
        p.bloco(s * 0.975 - 0.02, 0, -0.27, s * 0.975 + 0.02, 1.04, 0.19, m)
        for y0, y1 in ((0.14, 0.5), (0.58, 0.96)): p.bloco(s * 0.993 - 0.006, y0, -0.21, s * 0.993 + 0.006, y1, 0.15, m, 0.006)
    p.bloco(-0.018, 0.1, -0.262, 0.018, 1.04, -0.045, 'LogLight')
    for y in (0.1, 0.56, 1.0): p.bloco(-0.962, y, -0.265, 0.962, y + 0.035, -0.045, 'LogLight')
    p.bloco(-0.962, 0.0, -0.235, 0.962, 0.1, -0.045, 'LeadGray')
    for k in range(6): garrafaDe(p, -0.86 + k * 0.105, 0.595, -0.15 + 0.03 * (k % 2), k + i)
    for k in range(4):
        for q in range(2): p.torno([(0.026, 0.595), (0.03, 0.6), (0.036, 0.69), (0.033, 0.69), (0.027, 0.605)], 'GlacierIce', 12, (0.12 + k * 0.095, 0, -0.2 + q * 0.09))
    with p.frame(0.74, 0.595, -0.155, 6):
        for k in range(3): p.bloco(-0.13, k * 0.035, -0.08, 0.13, k * 0.035 + 0.031, 0.08, ('EyeWhite', 'CrabRed', 'EyeWhite')[k], 0.01)
    for x, c in ((-0.7, 'CrabShell'), (-0.28, 'BossReserved07')):
        p.aneis([[(x + u, y, -0.155 + v) for u, v in cantosFina(w, 0.18, 0.02, 2)] for y, w in ((0.135, 0.33), (0.14, 0.34), (0.33, 0.36), (0.345, 0.37), (0.36, 0.37), (0.36, 0.345), (0.2, 0.32))], c)
        for k in range(6): p.torno([(0.024, 0.2), (0.024, 0.33), (0.011, 0.375), (0.011, 0.42), (0.013, 0.425), (0.013, 0.435)], lambda q, w: 'CrabRed' if q > 3 else ('BarkDark', 'PineDark')[k % 2], 9, (x - 0.12 + (k % 3) * 0.12, 0, -0.19 + (k // 3) * 0.07))
    p.torno([(0.075, 0.135), (0.09, 0.145), (0.105, 0.4), (0.112, 0.41), (0.106, 0.415), (0.098, 0.41), (0.085, 0.2)], 'SteelGrayLight', 18, (0.32, 0, -0.15))
    p.aneis([[(0.72 + u, y, -0.155 + v) for u, v in cantosFina(w, w * 0.55, 0.03, 2)] for y, w in ((0.135, 0.3), (0.15, 0.33), (0.3, 0.34), (0.38, 0.22), (0.41, 0.1), (0.42, 0.12))], 'MummyCloth', liso=True)
    f = lambda y, a, r: [(u, y, 0.005 + v) for u, v in cantosFina(1.99 + a, 0.65 + a, r, 2)]
    p.aneis([f(1.04, -0.04, 0.02), f(1.05, 0.0, 0.03), f(1.062, 0.01, 0.03), f(1.085, 0.01, 0.03), f(1.1, -0.018, 0.025)], ('RoofShingle', 'WoodDark', 'RoofShingle')[i])
    p.cano([(-0.99, 0.2, 0.31), (0.99, 0.2, 0.31)], 0.019, 'Brass', 12)
    for x in (-0.95, -0.32, 0.32, 0.95):
        p.cano([(x, 0.23, 0.24), (x, 0.23, 0.285), (x, 0.2, 0.31)], 0.011, 'Brass', 8, 0.02)
        p.torno([(0.024, -0.012), (0.027, 0), (0.024, 0.012)], 'BrassDark', 14, (x, 0.2, 0.31), 'x')


@mer('com_ervas', 1.24, 0.42, 1.92, frente=0.6)
def estanteErvas(p, rng, i):
    fm.livre(p)
    for s in (-1, 1): fm.chanfrado(p, s * 0.595 - 0.02, 0, -0.2, s * 0.595 + 0.02, 1.86, 0.19, 'WoodDark', 0.006)
    fm.chanfrado(p, -0.62, 1.86, -0.205, 0.62, 1.92, 0.205, 'WoodDark', 0.012)
    p.bloco(-0.575, 0.02, -0.195, 0.575, 1.86, -0.175, 'WoodLight')
    p.bloco(-0.575, 0.0, 0.13, 0.575, 0.066, 0.15, 'WoodDark')
    tampas_, conteudo = ('AgedGold', 'WoodLight', 'SteelGrayLight'), ('MossGreen', 'BruteDark', 'HullRed', 'BlossomYellowDark', 'BarkDark', 'Cactus', 'FleaDark', 'HayDark')
    for l in range(5):
        y = 0.1 + l * 0.37
        fm.chanfrado(p, -0.576, y - 0.034, -0.18, 0.576, y, 0.175, 'WoodLight', 0.005)
        p.bloco(-0.576, y, 0.158, 0.576, y + 0.022, 0.17, 'WoodDark')
        if l == 4:
            for k in range(5):
                x = -0.44 + k * 0.22
                p.torno([(0.03, 1.835), (0.034, 1.847), (0.03, 1.86)], 'Rope', 8, (x, 0, 0.0), tampas=(True, False))
                p.cano([(x, 1.86, 0), (x, 1.8, 0)], 0.005, 'Rope', 5)
                fm.maco(p, x, 1.78, 0, 0.25, 0.075, ('folha', 'espiga')[k % 2], (('LeafMid', 'JungleGrass'), ('FleaLight', 'FleaDark'), ('Cactus', 'MossGreen'), ('Hay', 'HayDark'), ('JungleGrassDark', 'LeafMid'))[k], k + 1)
            continue
        for k in range(6):
            x, q = -0.47 + k * 0.188, k * 2 + l
            r, h = (0.068, 0.17) if (k + l) % 3 else (0.056, 0.22)
            if (k + l * 2) % 4 == 3:
                fm.vasoBarro(p, x, y, 0.03, 0.07, 0.12, 'Clay', 'RoofTile', 10, False)
                fm.forracao(p, x, y + 0.108, 0.03, 0.13, ('LeafMid', 'LeafLight', 'JungleGrass'), semente=q, em='k', n=7)
                continue
            p.torno([(r * 0.92, y), (r, y + 0.012), (r, y + h * 0.72), (r * 0.98, y + h * 0.74)], conteudo[q % 8], 10, (x, 0, 0.03), tampas=(False, True))
            p.torno([(r * 1.0, y + h * 0.74), (r * 0.96, y + h * 0.82), (r * 0.72, y + h * 0.92), (r * 0.72, y + h)], 'VisorShine', 10, (x, 0, 0.03), tampas=(False, False))
            p.torno([(r * 0.8, y + h * 0.97), (r * 0.84, y + h * 0.99), (r * 0.84, y + h * 1.12), (r * 0.76, y + h * 1.15)], tampas_[q % 3], 10, (x, 0, 0.03))
            p.aneis([[(x + math.sin(math.radians(a)) * (r + e), y + v, 0.03 + math.cos(math.radians(a)) * (r + e)) for a in (-42, -21, 0, 21, 42)] + [(x + math.sin(math.radians(a)) * (r - 0.004), y + v, 0.03 + math.cos(math.radians(a)) * (r - 0.004)) for a in (42, 21, 0, -21, -42)] for v, e in ((h * 0.2, 0.0018), (h * 0.56, 0.0018))], 'CharFur')
            for t in range(2): p.bloco(x - 0.02, y + h * (0.31 + 0.12 * t), 0.03 + r + 0.001, x + (0.02 if t else 0.012), y + h * (0.31 + 0.12 * t) + 0.005, 0.03 + r + 0.003, 'BarkDark')


@mer('com_rouparia', 1.44, 0.48, 1.96, frente=0.7, variantes=2)
def rouparia(p, rng, i):
    for s in (-1, 0, 1): p.bloco(s * 0.68 - 0.02, 0, -0.22, s * 0.68 + 0.02, 1.94, 0.2, 'PlasterWhite')
    p.bloco(-0.7, 0.02, -0.225, 0.7, 1.92, -0.205, 'PlasterCream')
    cores = (('PlasterWhite', 'PlasterSky', 'PlasterWhite', 'PlasterPink'), ('PlasterCream', 'PlasterMint', 'PlasterWhite', 'ClothYellow'))[i]
    for l in range(5):
        y = 0.08 + l * 0.38
        p.bloco(-0.68, y - 0.03, -0.2, 0.68, y, 0.19, 'PlasterWhite')
        for c in range(4):
            x = -0.52 + c * 0.345
            for q in range(1 + (c * 3 + l * 2 + i) % 4): p.bloco(x - 0.14, y + q * 0.07, -0.15, x + 0.14, y + 0.064 + q * 0.07, 0.17 - 0.01 * (q % 2), cores[(c + l + q) % 4])


@fino('com_tapete_grande', 4.40, 3.20, 0.04, solido=None, variantes=2, familia='meridiano')
def tapeteGrande(p, rng, i):
    a, b, c, d, e = (('ClothRed', 'Bone', 'ClothNavy', 'AgedGold', 'CastleBannerDark'), ('LabTeal', 'Bone', 'DeepBlue', 'BruteLight', 'BossReserved05'))[i]
    w, l, nx, nz = 4.26, 3.2, 72, 54
    def cor(x, z):
        u, v = min(x, nx - 1 - x), min(z, nz - 1 - z)
        m, n, q = abs(x - (nx - 1) / 2), abs(z - (nz - 1) / 2), min(u, v)
        if q == 0: return c
        if q == 1: return d
        if q < 7:
            k = (x if v < u else z) % 8
            f = abs(k - 3.5) + abs(q - 4) * 1.2
            return b if f < 1.8 else a if f < 3.0 else c
        if q == 7: return d
        if q == 8: return b
        r = math.hypot(m * 0.72, n)
        ang = math.atan2(n, m * 0.72)
        r2 = r + 1.2 * math.cos(ang * 12)
        if r < 2.5: return d
        if r2 < 5.5: return a
        if r2 < 7: return b
        if r2 < 11.5: return c if (int(m) * 3 + int(n) * 5) % 11 else d
        if r2 < 12.8: return d
        if u + v < 27 - 2 * ((u - v) % 4 == 0): return e if (u * 2 + v * 3) % 13 else d
        return d if (int(m) % 8 == 4 and int(n) % 7 == 3) else a
    bordaTapete(p, w, l, c)
    tecidoFina(p, w, l, 0.021, nx, nz, cor)
    franjas(p, w, l, 'Bone', 0.068, 70, i)


@mer('com_jardineira', 1.10, 0.42, 0.85, variantes=3)
def jardineira(p, rng, i):
    fm.livre(p)
    corpo, friso_ = (('Clay', 'RoofTile'), ('PlasterWhite', 'LabTeal'), ('PlankDark', 'WoodDark'))[i]
    for s in (-1, 1): fm.chanfrado(p, s * 0.38 - 0.06, 0, -0.14, s * 0.38 + 0.06, 0.045, 0.14, friso_, 0.01)
    borda = lambda w, d, y: [(u, y, v) for u, v in fm.redondo(w, d, 0.03, 3)]
    p.aneis([borda(0.98, 0.28, 0.04), borda(1.0, 0.3, 0.055), borda(1.04, 0.335, 0.31), borda(1.09, 0.385, 0.32), borda(1.1, 0.395, 0.335), borda(1.1, 0.395, 0.375), borda(1.08, 0.375, 0.39), borda(1.0, 0.295, 0.39), borda(0.985, 0.28, 0.375), borda(0.98, 0.275, 0.345)], lambda a, k: friso_ if 2 <= a <= 7 else corpo, (True, False), True)
    p.aneis([borda(0.982, 0.278, 0.35), borda(0.8, 0.16, 0.368)], 'Soil', (False, True), True)
    for x in (-0.3, 0.0, 0.3): p.torno([(0.045, 0.0), (0.04, 0.012), (0.018, 0.018)], friso_, 12, (x, 0.18, 0.155), 'z', tampas=(False, True))
    especie = ('geranio', 'margarida', 'lavanda')[i]
    for q in range(4): fm.florDe(p, -0.33 + q * 0.22, 0.355, (0.025, -0.02)[q % 2], especie, (q % 2) if i else (0, 1, 0, 2)[q], (1.0, 0.95, 0.9)[i], 5 + q + i * 9, q * 80, 'k', (2, 3, 6)[i])
    for q in range(5):
        for s in (-1, 1): fm.folhaViva(p, (-0.42 + q * 0.21, 0.36, s * 0.09), 90 - s * 90 + rng.uniform(-30, 30), 0.1, 0.055, ('LeafMid', 'JungleGrass', 'LeafLight')[(q + s) % 3], sobe=0.9, cai=1.25, n=3)


@fino('com_arandela', 0.25, 0.62, 0.34, onde='parede', solido=None, variantes=2, familia='meridiano')
def arandela(p, rng, i):
    cor = ('PaintGreen', 'LabTeal')[i]
    p.torno([(0.062, 0), (0.062, 0.012), (0.05, 0.02), (0.026, 0.028), (0.024, 0.05)], 'SteelGrayDark', 18, (0, 0.24, 0), 'z')
    for k in range(3): prego(p, math.cos(k * 2.094 + 0.5) * 0.045, 0.24 + math.sin(k * 2.094 + 0.5) * 0.045, 0.018, 0.006, 'Brass')
    p.cano(suaveFina([(0, 0.24, 0.03), (0, 0.27, 0.1), (0, 0.42, 0.18), (0, 0.5, 0.3), (0, 0.485, 0.42), (0, 0.41, 0.495), (0, 0.36, 0.5)], 3), 0.011, 'SteelGrayDark', 10)
    p.cano(suaveFina([(0, 0.24, 0.05), (0, 0.34, 0.1), (0, 0.4, 0.17)], 3), 0.006, 'SteelGrayDark', 7)
    p.torno([(0.02, 0.385), (0.028, 0.37), (0.03, 0.34), (0.045, 0.33), (0.08, 0.295), (0.112, 0.25), (0.123, 0.222), (0.124, 0.214), (0.118, 0.218), (0.1, 0.25), (0.06, 0.29), (0.02, 0.31)], lambda q, k: cor if q < 6 else 'EyeWhite', 24, (0, 0, 0.5))
    p.torno([(0.016, 0.31), (0.034, 0.27), (0.04, 0.245), (0.03, 0.215), (0.002, 0.202)], 'TorchGlow', 12, (0, 0, 0.5), em='g')


familias = dict(
    hotel=['com_piano', 'com_carrinho_mala', 'com_sineta', 'com_espreguicadeira', 'com_guarda_sol', 'com_ar', 'com_antena', 'com_caixa_dagua'],
    quarto=['com_pendente', 'com_globo', 'com_lustre', 'com_banheira', 'com_tapete', 'cortina_praia', 'com_quadro', 'com_mala_aberta', 'com_mesa_restaurante', 'com_estante_livros', 'com_cadeira', 'com_mural', 'com_espelho', 'com_ervas', 'com_rouparia', 'com_tapete_grande', 'com_jardineira', 'com_arandela', 'com_criado', 'com_vaso', 'com_pia', 'com_box', 'com_porta_elevador', 'com_banca_flores'],
    mercado=['com_banca_fruta', 'com_banca_peixe', 'com_banca_tempero', 'com_balcao_acougue', 'com_balanca', 'com_relogio', 'com_freezer', 'com_engradado', 'com_gondola', 'com_frade', 'com_cadeira_barbeiro', 'com_penteadeira', 'com_sapatos'],
    loja=['com_arara', 'com_manequim', 'com_tecidos', 'com_costura', 'com_vitrine', 'com_registradora', 'com_tv', 'com_radio', 'com_estante_tv', 'com_bancada_radio'],
    bar=['com_sinuca', 'com_jukebox', 'com_balcao', 'com_garrafeira', 'com_mesa_bar', 'com_cadeira_bar', 'com_boia', 'com_peixe_parede'])

if __name__ == '__main__': oficina(__file__, familias)
