from OFICINA_mer_base import *
import ZM_moveis, ZM_sala, ZM_tecnica, ZM_deserto_pecas
from OFICINA_acervo_forma_casa import *


def civ(nome, w, d, h, **op): return mer(nome, w, d, h, familia='meridiano', **op)


def volta(r, n, giro=0.0): return [(math.cos(math.tau * (i + giro) / n) * r, math.sin(math.tau * (i + giro) / n) * r) for i in range(n)]


def engrenagem(p, x, y, z, r, larg, dentes, cor, giro=0.0, raios=4):
    pol = []
    for i in range(dentes):
        for q, rr in ((0.0, 0.88), (0.22, 1.0), (0.48, 1.0), (0.7, 0.88)):
            a = math.tau * (i + q + giro) / dentes
            pol.append((math.cos(a) * r * rr, math.sin(a) * r * rr))
    for i in range(len(pol)):
        a, c = pol[i], pol[(i + 1) % len(pol)]
        f = 0.74 * r
        ga, gc = math.atan2(a[1], a[0]), math.atan2(c[1], c[0])
        p.prisma([(x + a[0], y + a[1]), (x + c[0], y + c[1]), (x + math.cos(gc) * f, y + math.sin(gc) * f), (x + math.cos(ga) * f, y + math.sin(ga) * f)], 'z', z - larg / 2, z + larg / 2, cor)
    for i in range(raios):
        a = math.pi * i / raios + 0.3
        p.barra((x - math.cos(a) * r * 0.76, y - math.sin(a) * r * 0.76, z + 0.0004 * i), (x + math.cos(a) * r * 0.76, y + math.sin(a) * r * 0.76, z + 0.0004 * i), larg * (0.7 - 0.02 * i), r * 0.09, cor)
    p.torno([(r * 0.17, -larg * 0.8), (r * 0.17, larg * 0.8)], cor, 10, (x, y, z), 'z')


@civ('civ_leito_hospital', 0.94, 2.11, 1.16, frente=0.0, variantes=4)
def leitoHospital(p, rng, i):
    manta, recl, solta = ('PlasterMint', 'PlasterSky')[i % 2], (28, 0, 40, 14)[i], i in (1, 2)
    for z in (-0.8, 0.8):
        for s in (-1, 1):
            p.torno([(0.06, -0.018), (0.06, 0.018)], 'Rubber', 9, (s * 0.38, 0.06, z), 'x')
            p.cano([(s * 0.38, 0.08, z), (s * 0.38, 0.5, z)], 0.018, 'MetalLight', 6)
        p.barra((-0.38, 0.2, z), (0.38, 0.2, z), 0.04, 0.04, 'MetalPlate')
    p.bloco(-0.43, 0.48, -0.99, 0.43, 0.55, 0.99, 'MetalPlate', 0.012)
    for z, alto in ((-1.02, 1.06), (1.02, 0.86)):
        p.prisma([(-0.45, 0.42), (0.45, 0.42), (0.45, alto - 0.08), (0.36, alto), (-0.36, alto), (-0.45, alto - 0.08)], 'z', z - 0.022, z + 0.022, 'EyeWhite', encolhe=0.01)
        p.bloco(-0.3, alto - 0.3, z - 0.027, 0.3, alto - 0.1, z + 0.027, manta)
    a = math.radians(recl)
    p.bloco(-0.41, 0.55, -0.16, 0.41, 0.68, 0.98, 'EyeWhite', 0.03)
    with p.frame(0, 0.55, -0.18, 0, recl): p.bloco(-0.41, 0, -0.78, 0.41, 0.13, 0.03, 'EyeWhite', 0.03)
    with p.frame(0, 0.55, -0.18, 0, recl): p.almofada((0.02, 0.18, -0.53), 0.56, 0.13, 0.36, 'PlasterWhite', (4 if solta else 0, 0, 0))
    z0 = 0.34 if solta else 0.0
    n = 6
    linhas = [[(x, y + math.sin(k * 1.9 + x * 5) * (0.012 if solta else 0.003), z0 + (0.955 - z0) * k / n) for k in range(n + 1)] for x, y in ((0.425, 0.56), (0.424, 0.7), (0.2, 0.712), (-0.2, 0.712), (-0.424, 0.7), (-0.425, 0.56 if not solta else 0.4))]
    p.folha(linhas, manta, 0.008)
    if not solta: p.bloco(-0.41, 0.708, -0.01, 0.41, 0.728, 0.15, 'EyeWhite', 0.006)
    for s in ((-1, 1) if i != 1 else (1,)):
        p.cano([(s * 0.455, 0.52, -0.42), (s * 0.455, 0.88, -0.36), (s * 0.455, 0.88, 0.3), (s * 0.455, 0.52, 0.36)], 0.012, 'MetalLight', 5, 0.06)
        p.cano([(s * 0.455, 0.72, -0.39), (s * 0.455, 0.72, 0.33)], 0.008, 'MetalLight', 5)
    p.bloco(-0.1, 0.56, 1.05, 0.1, 0.82, 1.058, 'WoodLight')
    p.bloco(-0.085, 0.575, 1.056, 0.085, 0.79, 1.062, 'Paper')


@civ('civ_estante', 1.24, 0.42, 2.04, variantes=3, frente=0.5)
def estanteCiv(p, rng, i):
    for x in (-0.6, 0.6):
        for z in (-0.19, 0.19): p.bloco(x - 0.018, 0, z - 0.018, x + 0.018, 2.04, z + 0.018, 'SteelGrayDark')
    for y in (0.1, 0.56, 1.02, 1.48, 1.96): p.bloco(-0.6, y, -0.2, 0.6, y + 0.03, 0.2, 'SteelGrayLight')
    tons = (('KhakiDark', 'KhakiLight', 'WoodLight'), ('LabTeal', 'TimberRed', 'KhakiLight'), ('ClothNavy', 'KhakiLight', 'SteelGrayLight'))[i]
    for y in (0.13, 0.59, 1.05, 1.51):
        x = -0.57
        while x < 0.42:
            if rng.random() < 0.42:
                w, h = rng.uniform(0.24, 0.34), rng.uniform(0.2, 0.32)
                w = min(w, 0.57 - x)
                p.bloco(x, y, -0.17, x + w, y + h, 0.15, 'KhakiDark')
                p.bloco(x + 0.05, y + h * 0.4, 0.15, x + w - 0.05, y + h * 0.75, 0.154, 'Paper')
            else:
                w = rng.uniform(0.14, 0.3)
                w, h, cor = min(w, 0.57 - x), rng.uniform(0.27, 0.32), rng.choice(tons)
                p.bloco(x, y, -0.15, x + w, y + h, 0.12, cor)
                for q in range(int(w / 0.075)): p.bloco(x + 0.012 + q * 0.075, y + h * 0.5, 0.12, x + 0.05 + q * 0.075, y + h * 0.82, 0.1235, 'Paper')
            x += w + rng.choice((0.01, 0.015, 0.12))


@civ('civ_cortina_leito', 0.17, 2.18, 2.19, solido=None, variantes=2)
def cortinaLeito(p, rng, i):
    for z in (-1.02, 1.02):
        p.cano([(0, 0.02, z), (0, 2.17, z)], 0.018, 'MetalLight', 8)
        p.torno([(0.07, 0), (0.07, 0.015), (0.03, 0.03)], 'MetalLight', 10, (0, 0, z))
    p.cano([(0, 2.17, -1.02), (0, 2.17, 1.02)], 0.016, 'MetalLight', 8)
    a, c, n = (-0.98, 0.98, 26) if i == 0 else (-0.98, -0.1, 16)
    linhas = [[(math.sin(k * 1.9) * f * (0.055 if i == 0 else 0.08), y, a + (c - a) * k / n) for k in range(n + 1)] for y, f in ((2.155, 0.6), (0.42, 1.0))]
    p.folha(linhas, 'PlasterMint' if i == 0 else 'PlasterSky', 0.008)


@civ('civ_biombo', 1.83, 0.58, 1.74, variantes=2)
def biomboCiv(p, rng, i):
    pts = [(-0.9, -0.15), (-0.32, 0.15), (0.32, -0.15), (0.9, 0.15)]
    for x, z in pts:
        p.cano([(x, 0.05, z), (x, 1.76, z)], 0.015, 'MetalLight', 7)
        p.barra((x, 0.04, z - 0.14), (x, 0.04, z + 0.14), 0.03, 0.03, 'MetalLight')
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        for y in (0.32, 1.72): p.cano([(x0, y, z0), (x1, y, z1)], 0.01, 'MetalLight', 6)
        n = 8
        p.folha([[(x0 + (x1 - x0) * k / n, y, z0 + (z1 - z0) * k / n + math.sin(k * 2.2) * 0.02 * (0 < k < n)) for k in range(n + 1)] for y in (1.7, 0.34)], ('PlasterMint', 'EyeWhite')[i], 0.006)


@fino('civ_cartaz', 0.62, 0.03, 0.88, 'cartaz de aviso: lave as mãos, silêncio, primeiros socorros, vacina', onde='parede', solido=None, variantes=4, familia='meridiano')
def cartaz(p, rng, i):
    cor, fundo, titulo, rodape = (('BossReserved07', 'GlacierIce', 'LAVE AS MÃOS', 'ANTES E DEPOIS'), ('CrabShell', 'CharFur', 'SILÊNCIO', 'HOSPITAL'), ('PineMid', 'DeepPale', 'SOCORRO', 'LIGUE 192'), ('BruteDark', 'DuneLight', 'VACINE-SE', 'POSTO CENTRAL'))[i]
    p.bloco(-0.31, 0, 0, 0.31, 0.88, 0.006, 'CharLace')
    for y in (0.0, 0.862): p.bloco(-0.31, y, 0.0, 0.31, y + 0.018, 0.016, 'SteelGrayLight', 0.0)
    t = Pintura(p, -0.29, 0.03, 0.29, 0.85, 0.0125)
    k = t.w / t.h
    t.ret(0, 0.0, 1, 1, cor)
    t.ret(0.02, 0.135, 0.98, 0.83, fundo)
    if i == 0:
        t.pol([(0.3, 0.83), (0.42, 0.83), (0.42, 0.75), (0.62, 0.75), (0.7, 0.71), (0.7, 0.655), (0.6, 0.655), (0.6, 0.69), (0.3, 0.69)], 'SteelGrayLight')
        t.pol([(0.61, 0.65), (0.69, 0.65), (0.7, 0.44), (0.6, 0.44)], 'WaterShallow')
        for s, c in ((1, 'SkinDark'), (-1, 'Skin')):
            t.pol([(0.5 + s * a, b) for a, b in ((0.48, 0.2), (0.48, 0.32), (0.2, 0.44), (0.04, 0.49), (-0.14, 0.52), (-0.17, 0.49), (-0.05, 0.455), (-0.2, 0.44), (-0.21, 0.405), (-0.06, 0.405), (-0.19, 0.375), (-0.18, 0.34), (-0.04, 0.36), (-0.12, 0.315), (-0.09, 0.29), (0.05, 0.31), (0.2, 0.25))], c)
        for u, v, q in ((0.3, 0.58, 0.03), (0.38, 0.62, 0.02), (0.24, 0.52, 0.018), (0.78, 0.55, 0.026), (0.84, 0.48, 0.016), (0.46, 0.55, 0.022)): t.bola(u, v, q, 'EyeWhite', 14)
    elif i == 1:
        t.bola(0.5, 0.5, 0.36, 'CrabShell', 32)
        t.bola(0.5, 0.5, 0.31, 'EyeWhite', 32)
        t.pol([(0.36, 0.3), (0.5, 0.29), (0.55, 0.33), (0.7, 0.345), (0.71, 0.42), (0.74, 0.43), (0.73, 0.46), (0.75, 0.48), (0.8, 0.52), (0.74, 0.58), (0.74, 0.64), (0.64, 0.71), (0.46, 0.72), (0.34, 0.65), (0.31, 0.52), (0.36, 0.42)], 'Skin')
        t.pol([(0.74, 0.64), (0.64, 0.73), (0.44, 0.745), (0.31, 0.67), (0.27, 0.52), (0.34, 0.42), (0.42, 0.5), (0.46, 0.6), (0.62, 0.63)], 'WoodDark')
        t.bola(0.66, 0.565, 0.018, 'DeepBlack', 10)
        t.pol([(0.7, 0.5), (0.74, 0.5), (0.745, 0.3), (0.86, 0.24), (0.8, 0.17), (0.6, 0.2), (0.64, 0.3), (0.69, 0.32)], 'SkinDark')
    elif i == 2:
        t.pol([(0.18, 0.24), (0.82, 0.24), (0.82, 0.62), (0.18, 0.62)], 'EyeWhite')
        t.traco([(0.38, 0.62), (0.38, 0.7), (0.62, 0.7), (0.62, 0.62)], 0.03, 'LeadGray')
        t.ret(0.18, 0.24, 0.82, 0.27, 'WinterShade')
        t.pol([(0.44, 0.31), (0.56, 0.31), (0.56, 0.39), (0.68, 0.39), (0.68, 0.475), (0.56, 0.475), (0.56, 0.555), (0.44, 0.555), (0.44, 0.475), (0.32, 0.475), (0.32, 0.39), (0.44, 0.39)], 'CrabShell')
        for s in (-1, 1): t.ret(0.5 + s * 0.22 - 0.035, 0.59, 0.5 + s * 0.22 + 0.035, 0.64, 'LeadGray', False)
    else:
        with_ = lambda a, b: (0.52 + a * 0.76 - b * 0.65 * 0.7, 0.48 + a * 0.65 * k + b * 0.76 * k)
        t.pol([with_(a, b) for a, b in ((-0.22, -0.07), (0.2, -0.07), (0.2, 0.07), (-0.22, 0.07))], 'EyeWhite')
        t.pol([with_(a, b) for a, b in ((-0.2, -0.055), (0.05, -0.055), (0.05, 0.055), (-0.2, 0.055))], 'LabTeal')
        t.pol([with_(a, b) for a, b in ((-0.22, -0.02), (-0.28, -0.012), (-0.46, -0.003), (-0.46, 0.003), (-0.28, 0.012), (-0.22, 0.02))], 'LeadGray', False)
        t.pol([with_(a, b) for a, b in ((0.2, -0.1), (0.225, -0.1), (0.225, 0.1), (0.2, 0.1))], 'LeadGray', False)
        t.pol([with_(a, b) for a, b in ((0.225, -0.018), (0.36, -0.018), (0.36, 0.018), (0.225, 0.018))], 'WinterShade', False)
        t.pol([with_(a, b) for a, b in ((0.36, -0.06), (0.385, -0.06), (0.385, 0.06), (0.36, 0.06))], 'LeadGray')
        for q in range(4): t.pol([with_(a, b) for a, b in ((-0.15 + q * 0.07, 0.02), (-0.142 + q * 0.07, 0.02), (-0.142 + q * 0.07, 0.07), (-0.15 + q * 0.07, 0.07))], 'DeepBlack', False)
        t.sobe()
        t.pol([(0.13, 0.24), (0.105, 0.205), (0.13, 0.175), (0.155, 0.205)], 'WaterShallow')
    z = 0.0145
    p.texto(titulo, (0, 0.03 + 0.915 * 0.82, z), 0.075, 'EyeWhite', largura=0.5, em='d')
    p.texto(rodape, (0, 0.03 + 0.068 * 0.82, z), 0.046, 'EyeWhite', largura=0.46, em='d')


@civ('civ_berco_hospital', 0.48, 0.83, 1.05, solido='caixa', variantes=2)
def bercoHospital(p, rng, i):
    for s in (-1, 1):
        for z in (-0.36, 0.36):
            p.torno([(0.05, -0.012), (0.05, 0.012)], 'Rubber', 8, (s * 0.22, 0.05, z), 'x')
            p.cano([(s * 0.22, 0.1, z), (s * 0.22, 0.72, z)], 0.013, 'MetalLight', 6)
        p.cano([(s * 0.22, 0.72, -0.36), (s * 0.22, 0.72, 0.36)], 0.013, 'MetalLight', 6)
    p.bloco(-0.22, 0.3, -0.36, 0.22, 0.32, 0.36, 'EyeWhite')
    for z in (-0.36, 0.36): p.cano([(-0.22, 0.72, z), (0.22, 0.72, z)], 0.013, 'MetalLight', 6)
    p.bloco(-0.24, 0.733, -0.41, 0.24, 0.76, 0.41, 'EyeWhite', 0.008)
    for a in ((-0.24, 0.76, -0.41, -0.225, 1.02, 0.41), (0.225, 0.76, -0.41, 0.24, 1.02, 0.41), (-0.225, 0.76, -0.41, 0.225, 1.02, -0.395), (-0.225, 0.76, 0.395, 0.225, 1.02, 0.41)): p.bloco(*a, 'Glass', em='v')
    p.bloco(-0.215, 0.76, -0.385, 0.215, 0.83, 0.385, 'EyeWhite', 0.02)
    p.almofada((0, 0.86, 0.06), 0.34, 0.08, 0.5, ('BlossomPink', 'PlasterSky')[i], (6, 0, 0))
    p.bloco(-0.08, 0.93, 0.411, 0.08, 1.05, 0.417, 'Paper')


@civ('civ_monitor_sinais', 0.46, 0.47, 1.48, solido=None, variantes=2)
def monitorSinais(p, rng, i):
    for k in range(4):
        a = math.tau * (k + 0.5) / 4
        p.barra((0, 0.08, 0), (math.cos(a) * 0.3, 0.06, math.sin(a) * 0.3), 0.04, 0.03, 'SteelGrayLight')
        p.torno([(0.02, -0.012), (0.03, 0), (0.02, 0.012)], 'Rubber', 8, (math.cos(a) * 0.29, 0.03, math.sin(a) * 0.29), 'x')
    p.cano([(0, 0.06, 0), (0, 1.16, 0)], 0.02, 'MetalLight', 8)
    p.bloco(-0.17, 0.72, -0.1, 0.17, 0.75, 0.2, 'EyeWhite', 0.01)
    p.bloco(-0.2, 1.14, -0.1, 0.2, 1.48, 0.12, 'EyeWhite', 0.025)
    p.bloco(-0.17, 1.2, 0.11, 0.1, 1.45, 0.128, 'ClothBlack')
    pts = [(-0.16, 1.36), (-0.1, 1.36), (-0.085, 1.42), (-0.07, 1.3), (-0.055, 1.36), (0.0, 1.36), (0.015, 1.42), (0.03, 1.3), (0.045, 1.36), (0.09, 1.36)] if i == 0 else [(-0.16, 1.34), (0.09, 1.34)]
    p.cano([(x, y, 0.131) for x, y in pts], 0.004, 'ToxicGlow' if i == 0 else 'LightBladeRed', 4, em='g')
    for k in range(3): p.torno([(0.012, 0), (0.012, 0.012)], ('ClothRed', 'PlasterOchre', 'LabTeal')[k], 8, (0.145, 1.24 + k * 0.08, 0.119), 'z')


@civ('civ_mala_viagem', 0.70, 0.64, 0.59, solido=None, variantes=2)
def malaViagem(p, rng, i): velha(p, rng, ZM_sala.mala, cor=('ClothBrown', 'AirlinerTeal')[i], estado=('deitada', 'aberta')[i])


@civ('civ_papeis_chao', 1.64, 1.77, 0.01, solido=None, variantes=2)
def papeisChao(p, rng, i): velha(p, rng, ZM_deserto_pecas.papeis, r=0.75, n=12)


@civ('civ_maquina_lanche', 0.93, 0.84, 1.87, frente=0.7)
def maquinaLanche(p, rng, i): velha(p, rng, ZM_deserto_pecas.maquina_lanche, cor='LabTeal')


@fino('mesa_reuniao_civ', 3.40, 1.30, 0.75, tampos=[(0.75, -1.5, 1.5, -0.5, 0.5)], familia='meridiano')
def mesaReuniao(p, rng, i):
    borda = lambda f: [(sx * (x - (f if x > 1.4 else 0)), sz * (z - f)) for sx, sz, lista in ((1, 1, ((1.7, 0.36), (1.66, 0.45), (1.58, 0.51), (1.2, 0.575), (0.7, 0.63), (0.0, 0.65))), (-1, 1, ((0.7, 0.63), (1.2, 0.575), (1.58, 0.51), (1.66, 0.45), (1.7, 0.36))), (-1, -1, ((1.7, 0.36), (1.66, 0.45), (1.58, 0.51), (1.2, 0.575), (0.7, 0.63), (0.0, 0.65))), (1, -1, ((0.7, 0.63), (1.2, 0.575), (1.58, 0.51), (1.66, 0.45), (1.7, 0.36)))) for x, z in lista]
    f = lambda y, e: [(u, y, v) for u, v in borda(e)]
    p.aneis([f(0.69, 0.03), f(0.698, 0.008), f(0.712, 0.0), f(0.738, 0.0), f(0.747, 0.006), f(0.75, 0.016), f(0.75, 0.075), f(0.75, 0.085)], lambda q, k: 'WoodDark' if q != 6 else 'Brass', (True, False))
    p.face([(u, 0.75, -v) for u, v in borda(0.085)], 'RoofShingle')
    for s in (-1, 1):
        g = lambda y, w, d, r=0.06: [(s * 1.02 + u, y, v) for u, v in cantosFina(w, d, r, 3)]
        p.aneis([g(0, 0.5, 0.86), g(0.05, 0.5, 0.86), g(0.07, 0.44, 0.8), g(0.09, 0.36, 0.7), g(0.6, 0.36, 0.7), g(0.64, 0.42, 0.78), g(0.69, 0.44, 0.8)], lambda q, k: 'RootDark' if q < 2 else 'WoodDark')
        for sx in (-1, 1): p.bloco(s * 1.02 + sx * 0.18 - 0.006, 0.15, -0.26, s * 1.02 + sx * 0.18 + 0.006, 0.54, 0.26, 'RoofShingle', 0.006)
        for sz in (-1, 1): p.bloco(s * 1.02 - 0.11, 0.15, sz * 0.35 - 0.006, s * 1.02 + 0.11, 0.54, sz * 0.35 + 0.006, 'RoofShingle', 0.006)
    varreFina(p, [(-0.86, 0.3, 0), (0.86, 0.3, 0)], 0.07, 0.16, 'WoodDark', (0, 0, 1), 0.015)
    p.torno([(0.03, 0.748), (0.03, 0.7535), (0.022, 0.754)], 'Brass', 12, (0, 0, 0), em='d')


@civ('civ_catre_cela', 2.00, 0.86, 0.63, variantes=2)
def catreCela(p, rng, i):
    p.bloco(-1.0, 0.36, -0.43, 1.0, 0.44, 0.43, 'ConcreteDark', 0.012)
    for x in (-0.8, 0.8): p.bloco(x - 0.09, 0, -0.42, x + 0.09, 0.37, 0.34, 'Concrete', 0.01)
    p.bloco(-0.96, 0.44, -0.39, 0.96, 0.55, 0.38, ('PlasterSky', 'KhakiLight')[i], 0.035)
    p.almofada((-0.72, 0.58, 0), 0.34, 0.1, 0.56, 'EyeWhite', (6, 0, 0))
    if i == 0: p.bloco(0.35, 0.55, -0.34, 0.85, 0.62, 0.3, 'ClothGray', 0.025)


@civ('civ_mostrador_torre', 2.67, 0.18, 2.67, onde='parede', solido=None)
def mostradorTorre(p, rng, i):
    p.torno([(1.34, 0), (1.34, 0.1), (1.24, 0.17), (1.14, 0.12), (1.14, 0.06)], 'PlasterWhite', 28, (0, 1.35, 0), 'z')
    p.torno([(1.15, 0.05), (1.15, 0.075)], 'EyeWhite', 28, (0, 1.35, 0), 'z', em='g')
    for k in range(12):
        a = math.tau * k / 12
        grande = True
        r0, r1 = (0.8, 1.04) if grande else (0.99, 1.04)
        p.barra((math.sin(a) * r0, 1.35 + math.cos(a) * r0, 0.08), (math.sin(a) * r1, 1.35 + math.cos(a) * r1, 0.08), 0.075 if grande and k % 3 == 0 else 0.05 if grande else 0.016, 0.014, 'ClothBlack', giro=0)
    for a, comp, larg, z in ((math.radians(-80.5), 0.6, 0.1, 0.105), (math.radians(-246), 0.93, 0.07, 0.13)):
        d = Vector((math.sin(a), math.cos(a)))
        n = Vector((d.y, -d.x))
        pts = [d * -0.2 + n * larg * 0.5, d * -0.2 - n * larg * 0.5, d * comp * 0.7 - n * larg * 0.6, d * comp, d * comp * 0.7 + n * larg * 0.6]
        p.prisma([(q.x, 1.35 + q.y) for q in pts], 'z', z, z + 0.016, 'ClothBlack')
    p.torno([(0.08, 0.07), (0.08, 0.16), (0.03, 0.18)], 'Brass', 14, (0, 1.35, 0), 'z')


@civ('civ_maquina_relogio', 1.82, 1.00, 2.03, frente=0.5)
def maquinaRelogio(p, rng, i):
    for x in (-0.86, 0.86):
        for z in (-0.45, 0.45): p.bloco(x - 0.05, 0, z - 0.05, x + 0.05, 1.5, z + 0.05, 'PaintGreen', 0.01)
        for y in (0.1, 1.45): p.bloco(x - 0.04, y - 0.05, -0.4, x + 0.04, y + 0.05, 0.4, 'PaintGreen', 0.01)
    for z in (-0.45, 0.45):
        for y in (0.1, 0.62, 1.45): p.bloco(-0.82, y - 0.045, z - 0.035, 0.82, y + 0.045, z + 0.035, 'PaintGreen', 0.01)
    for x, y, r, z, n, cor in ((-0.42, 1.0, 0.4, 0.28, 20, 'Brass'), (0.1, 1.12, 0.22, 0.2, 12, 'BrassDark'), (0.48, 0.98, 0.28, 0.28, 14, 'Brass'), (-0.1, 0.5, 0.26, 0.12, 13, 'Brass')):
        engrenagem(p, x, y, z, r, 0.045, n, cor, 0.3)
        p.cano([(x, y, -0.44), (x, y, 0.44)], 0.02, 'SteelGrayLight', 8)
    for x, y in ((-0.42, 1.0), (0.48, 0.98)):
        p.torno([(0.15, -0.32), (0.15, -0.3), (0.11, -0.3), (0.11, 0.04), (0.15, 0.04), (0.15, 0.06)], 'WoodDark', 14, (x, y, 0), 'z')
        for k in range(6): p.torno([(0.12, -0.26 + k * 0.045), (0.123, -0.245 + k * 0.045), (0.12, -0.23 + k * 0.045)], 'Rope', 12, (x, y, 0), 'z', tampas=(False, False))
        p.cano([(x + 0.12, y, -0.1), (x + 0.12, 0.42, -0.1)], 0.009, 'Rope', 5)
        p.torno([(0.02, 0.0), (0.09, 0.02), (0.09, 0.3), (0.02, 0.34)], 'MetalDark', 12, (x + 0.12, 0.1, -0.1))
    p.cano([(0.1, 1.12, 0.2), (0.1, 1.98, 0.2)], 0.02, 'SteelGrayLight', 8)
    engrenagem(p, 0.1, 1.72, 0.2, 0.16, 0.04, 9, 'BrassDark')
    p.bloco(-0.28, 1.95, 0.1, 0.48, 2.03, 0.3, 'PaintGreen', 0.02)
    p.cano([(0.1, 0.92, 0.42), (0.1, 0.2, 0.42)], 0.012, 'SteelGrayLight', 6)
    p.torno([(0.02, -0.025), (0.13, -0.012), (0.13, 0.012), (0.02, 0.025)], 'Brass', 18, (0.1, 0.24, 0.42), 'z')


@civ('civ_guiche', 2.00, 0.71, 2.30, frente=0.6, tampos=[(1.08, -0.9, 0.9, 0.06, 0.32)])
def guiche(p, rng, i):
    p.bloco(-1.0, 0, -0.2, 1.0, 0.1, 0.2, 'WoodDark')
    p.bloco(-1.0, 0.1, -0.24, 1.0, 1.03, 0.24, 'WoodLight', 0.01)
    for x in (-0.66, 0, 0.66): p.bloco(x - 0.27, 0.2, 0.235, x + 0.27, 0.93, 0.26, 'WoodDark', 0.012)
    p.bloco(-1.0, 1.03, -0.35, 1.0, 1.08, 0.36, 'Marble', 0.01)
    for x in (-0.97, 0.97): p.bloco(x - 0.03, 1.08, -0.04, x + 0.03, 2.3, 0.04, 'WoodDark')
    for x in (-0.36, 0.36): p.bloco(x - 0.025, 1.08, -0.035, x + 0.025, 2.06, 0.035, 'WoodDark')
    p.bloco(-0.94, 2.06, -0.05, 0.94, 2.3, 0.05, 'WoodDark', 0.01)
    p.bloco(-0.335, 1.5, -0.02, 0.335, 1.55, 0.02, 'Brass')
    for a, c, y in ((-0.94, -0.385, 1.08), (-0.335, 0.335, 1.55), (0.385, 0.94, 1.08)): p.bloco(a, y, -0.006, c, 2.06, 0.006, 'Glass', em='v')
    for x in (-0.22, -0.11, 0, 0.11, 0.22): p.cano([(x, 1.55, 0.014), (x, 2.06, 0.014)], 0.007, 'Brass', 6)


@civ('civ_brasao_porto', 1.48, 0.19, 1.70, onde='parede', solido=None)
def brasaoPorto(p, rng, i):
    borda = [(-0.72, 1.6), (0.72, 1.6), (0.72, 0.8), (0.6, 0.45), (0.34, 0.16), (0, 0.0), (-0.34, 0.16), (-0.6, 0.45), (-0.72, 0.8)]
    p.prisma(borda, 'z', 0, 0.09, 'AgedGold', encolhe=0.02)
    p.prisma([(x * 0.89, 0.84 + (y - 0.84) * 0.89) for x, y in borda], 'z', 0.08, 0.112, 'PlasterSky')
    p.prisma([(-0.62, 0.62), (-0.45, 0.68), (-0.3, 0.62), (-0.15, 0.68), (0, 0.62), (0.15, 0.68), (0.3, 0.62), (0.45, 0.68), (0.62, 0.62), (0.53, 0.46), (0.3, 0.22), (0, 0.08), (-0.3, 0.22), (-0.53, 0.46)], 'z', 0.11, 0.13, 'ClothNavy')
    p.prisma([(-0.32, 0.66), (0.3, 0.66), (0.16, 0.76), (-0.18, 0.77)], 'z', 0.128, 0.146, 'PlasterOchre')
    p.cano([(-0.06, 0.74, 0.14), (-0.02, 1.0, 0.14), (0.07, 1.24, 0.14)], [0.045, 0.032, 0.026], 'WoodLight', 7)
    for a, r in ((10, 0.34), (50, 0.28), (95, 0.22), (135, 0.3), (172, 0.36), (205, 0.24), (-25, 0.24)):
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a))
        p.cano([(0.07, 1.24, 0.14), (0.07 + c * r * 0.55, 1.26 + s * r * 0.75, 0.15), (0.07 + c * r, 1.18 + s * r * 0.55, 0.14)], [0.018, 0.034, 0.006], 'PaintGreen', 5, achata=0.6)
    for x in (0.02, 0.12): p.torno([(0.01, 0.13), (0.045, 0.15), (0.045, 0.17), (0.01, 0.19)], 'WoodDark', 8, (x, 1.17, 0), 'z')
    p.prisma([(-0.74, 1.58), (0.74, 1.58), (0.74, 1.7), (0.45, 1.7), (0.45, 1.64), (0.15, 1.64), (0.15, 1.7), (-0.15, 1.7), (-0.15, 1.64), (-0.45, 1.64), (-0.45, 1.7), (-0.74, 1.7)], 'z', 0, 0.12, 'AgedGold')


@civ('civ_luz_policia', 0.26, 0.40, 0.38, onde='parede', solido=None, luz=(0, 0.2, 0.6))
def luzPolicia(p, rng, i):
    p.bloco(-0.09, 0.08, 0, 0.09, 0.34, 0.03, 'MetalDark', 0.008)
    p.cano([(0, 0.12, 0.02), (0, 0.06, 0.12), (0, 0.06, 0.25), (0, 0.12, 0.27)], 0.016, 'MetalDark', 7, 0.04)
    p.torno([(0.08, 0.1), (0.1, 0.13), (0.1, 0.15)], 'MetalDark', 14, (0, 0, 0.27))
    p.torno([(0.085, 0.15), (0.13, 0.23), (0.12, 0.31), (0.06, 0.37)], 'Electric', 14, (0, 0, 0.27), em='g')
    p.torno([(0.07, 0.365), (0.05, 0.4), (0.01, 0.42)], 'MetalDark', 12, (0, 0, 0.27))


@civ('civ_balcao', 2.64, 0.84, 1.13, frente=0.6, tampos=[(0.78, -1.1, 1.1, -0.36, 0.0)], variantes=3)
def balcaoCiv(p, rng, i):
    corpo_, faixa, tampo = (('EyeWhite', 'LabTeal', 'Marble'), ('PlasterWhite', 'ClothNavy', 'WoodDark'), ('WoodLight', 'WoodDark', 'Marble'))[i]
    p.bloco(-1.28, 0, 0.0, 1.28, 0.1, 0.32, 'SteelGrayDark')
    p.bloco(-1.3, 0.1, 0.02, 1.3, 1.08, 0.36, corpo_, 0.012)
    p.bloco(-1.303, 0.16, 0.355, 1.303, 0.3, 0.375, faixa)
    p.bloco(-1.303, 0.86, 0.355, 1.303, 0.94, 0.375, faixa)
    for k in range(5): p.bloco(-1.06 + k * 0.53 - 0.2, 0.36, 0.355, -1.06 + k * 0.53 + 0.2, 0.8, 0.37, corpo_ if i < 2 else faixa, 0.007)
    p.bloco(-1.32, 1.08, 0.0, 1.32, 1.13, 0.42, tampo, 0.012)
    p.bloco(-1.28, 0.73, -0.42, 1.28, 0.78, 0.04, 'WoodLight', 0.008)
    for x in (-1.26, -0.4, 1.26): p.bloco(x - 0.02, 0, -0.4, x + 0.02, 0.73, 0.02, corpo_)
    p.bloco(0.5, 0.78, -0.3, 0.86, 1.06, -0.04, 'KhakiLight', 0.02)
    p.bloco(0.53, 0.82, -0.31, 0.83, 1.03, -0.295, 'ClothBlack')


@civ('civ_mapa_ilha', 1.80, 0.08, 1.30, onde='parede', solido=None)
def mapaIlha(p, rng, i):
    p.bloco(-0.9, 0, 0, 0.9, 1.3, 0.025, 'WoodDark', 0.006)
    p.bloco(-0.85, 0.05, 0.024, 0.85, 1.25, 0.031, 'PlasterSky')
    costa = [(math.cos(math.tau * k / 22) * (0.56 + 0.1 * math.sin(k * 1.7) + 0.05 * math.cos(k * 3.1)), 0.64 + math.sin(math.tau * k / 22) * (0.4 + 0.06 * math.sin(k * 2.3))) for k in range(22)]
    for f, z, cor in ((1.05, 0.036, 'PlasterCream'), (0.97, 0.05, 'PlasterMint')): p.prisma([(x * f, 0.64 + (y - 0.64) * f) for x, y in costa], 'z', z - 0.02, z, cor)
    p.prisma([(-0.24, 0.72), (-0.06, 0.62), (0.08, 0.74), (0.02, 0.92), (-0.14, 0.95)], 'z', 0.036, 0.058, 'PaintGreen')
    for a, c in (((-0.4, 0.5), (-0.05, 0.5)), ((-0.05, 0.5), (0.3, 0.42)), ((0.3, 0.42), (0.36, 0.78)), ((-0.05, 0.5), (0.02, 0.34))): p.barra((*a, 0.056), (*c, 0.056), 0.016, 0.02, 'ClothRed')
    for x, y in ((0.02, 0.34), (-0.4, 0.5), (0.36, 0.78)): p.torno([(0.024, 0.037), (0.024, 0.076)], 'ClothRed', 10, (x, y, 0), 'z')
    p.bloco(0.42, 1.08, 0.03, 0.82, 1.2, 0.036, 'Paper')


@civ('civ_jardineira', 2.4, 0.62, 0.95, variantes=2)
def jardineira(p, rng, i):
    p.bloco(-1.2, 0, -0.21, 1.2, 0.42, 0.21, ('PlasterMint', 'EyeWhite')[i], 0.02)
    p.bloco(-1.14, 0.4, -0.15, 1.14, 0.43, 0.15, 'Soil')
    for q in range(13):
        x, z, a, h = -1.05 + q * 0.175, rng.uniform(-0.06, 0.06), rng.uniform(0, 6.28), rng.uniform(0.28, 0.48)
        for k in range(3):
            t = a + k * 2.1
            dx, dz = math.cos(t), math.sin(t)
            p.folha([[(x + dx * r - dz * w * e, 0.42 + h * y, z + dz * r * 0.8 + dx * w * e) for e in (-1, 1)] for r, y, w in ((0.0, 0.0, 0.03), (0.09, 0.75, 0.05), (0.2, 0.95, 0.008))], ('JungleGrass', 'LeafMid', 'JungleGrassDark')[(q + k) % 3], 0.005)
        if q % 2 == 0: p.torno([(0.012, 0), (0.05, 0.03), (0.02, 0.06)], ('BlossomPink', 'BlossomYellow', 'ClothRed')[q // 2 % 3], 6, (x, 0.42 + h * 0.98, z))


@civ('civ_luminaria', 1.30, 0.28, 0.14, onde='teto', solido=None, luz=(0, -0.45, 0))
def luminariaCiv(p, rng, i):
    p.prisma([(-0.07, 0), (0.07, 0), (0.14, -0.08), (0.13, -0.1), (-0.13, -0.1), (-0.14, -0.08)], 'x', -0.65, 0.65, 'EyeWhite')
    for z in (-0.06, 0.06): p.bloco(-0.6, -0.128, z - 0.018, 0.6, -0.098, z + 0.018, 'LabWhite', em='g')
    for x in (-0.63, 0.63): p.bloco(x - 0.015, -0.135, -0.1, x + 0.015, -0.098, 0.1, 'SteelGrayLight')


@civ('civ_ambulancia', 2.26, 4.92, 2.40, solido=[(-1.0, 0, -2.4, 1.0, 2.2, 1.35), (-1.0, 0, 1.35, 1.0, 1.25, 2.4)])
def ambulancia(p, rng, i):
    perfil = [(-2.38, 0.42), (-2.38, 2.05), (-2.28, 2.2), (0.95, 2.2), (1.15, 2.08), (1.72, 1.3), (2.3, 1.14), (2.4, 0.95), (2.4, 0.42)]
    p.prisma(perfil, 'x', -0.98, 0.98, 'EyeWhite', encolhe=0.05)
    p.bloco(-0.9, 0.3, -2.25, 0.9, 0.44, 2.25, 'MetalDark')
    for z in (-1.5, 1.55):
        for s in (-1, 1):
            p.torno([(0.44, s * 0.955), (0.44, s * 0.992)], 'ClothBlack', 18, (0, 0.42, z), 'x')
            p.torno([(0.26, s * 1.03 - 0.12), (0.36, s * 1.03 - 0.1), (0.36, s * 1.03 + 0.03), (0.26, s * 1.03 + 0.05)], 'Rubber', 18, (0, 0.36, z), 'x')
            p.torno([(0.2, s * 1.03), (0.2, s * 1.03 + s * 0.06), (0.08, s * 1.03 + s * 0.08)], 'MetalLight', 12, (0, 0.36, z), 'x')
    p.barra((0, 2.03, 1.21), (0, 1.38, 1.7), 1.72, 0.03, 'ClothBlack', 0.008)
    for s in (-1, 1):
        x = lambda e: sorted((s * 0.97, s * (0.98 + e)))
        a, c = x(0.012)
        p.prisma([(0.35, 1.32), (0.35, 2.0), (0.92, 2.0), (1.42, 1.32)], 'x', a, c, 'ClothBlack')
        p.bloco(a, 1.42, -1.5, c, 1.95, -0.6, 'ClothBlack')
        a, c = x(0.009)
        p.bloco(a, 0.98, -2.34, c, 1.16, 2.25, 'ClothRed')
        for b, h in ((0.07, 0.21), (0.21, 0.07)):
            a, c = x(0.014 + b * 0.02)
            p.bloco(a, 1.68 - h, -0.12 - b, c, 1.68 + h, -0.12 + b, 'PaintGreen')
        p.bloco(s * 0.72 - 0.14, 0.82, 2.39, s * 0.72 + 0.14, 1.0, 2.42, 'Flash')
        p.bloco(s * 0.86 - 0.07, 0.9, -2.41, s * 0.86 + 0.07, 1.3, -2.37, 'ClothRed')
        p.bloco(min(s * 0.04, s * 0.8), 1.35, -2.395, max(s * 0.04, s * 0.8), 1.95, -2.37, 'ClothBlack')
        p.bloco(min(s * 0.98, s * 1.1), 1.32, 1.2, max(s * 0.98, s * 1.1), 1.52, 1.27, 'MetalDark')
        p.bloco(s * 0.32 - 0.26, 2.24, 0.62, s * 0.32 + 0.26, 2.38, 0.86, ('LightBladeRed', 'Electric')[s > 0], em='g')
    p.bloco(-0.7, 2.19, 0.58, 0.7, 2.25, 0.9, 'ClothBlack')
    p.bloco(-0.42, 0.62, 2.39, 0.42, 0.8, 2.415, 'MetalDark')
    p.bloco(-0.98, 0.42, 2.36, 0.98, 0.58, 2.46, 'SteelGrayDark', 0.02)
    p.bloco(-0.98, 0.42, -2.46, 0.98, 0.56, -2.34, 'SteelGrayDark', 0.02)

def placaSala(texto, cor='PaintGreen', letra='EyeWhite', h=0.28):
    w = 0.3 + len(texto) * 0.125
    nome = 'civ_placa_%s_%s' % ('_'.join(texto.lower().split()), cor.lower())
    if nome in acervo: return nome

    @civ(nome, w, 0.05, h, onde='parede', solido=None, centra='')
    def faz(p, rng, i):
        p.bloco(-w / 2, 0, 0, w / 2, h, 0.03, letra)
        p.bloco(-w / 2 + 0.018, 0.018, 0.029, w / 2 - 0.018, h - 0.018, 0.036, cor)
        p.texto(texto, (0, h / 2, 0.041), h * 0.5, letra, largura=w * 0.84)
    return nome


def leve(nome, taxa=1.0): return nome


novos = [n for n, q in acervo.items() if 'civ' in n.split('_')]

if __name__ == '__main__':
    if 'ajusta' in args():
        troca = lambda a, c: open(__file__, 'r+', encoding='utf8', newline='\n').write(open(__file__, encoding='utf8').read().replace(a, c))
        troca('@' + 'civ(', '@' + 'mer(')
        ajusta(__file__, novos)
        troca('@' + 'mer(', '@' + 'civ(')
    relata(novos)
    mostra(novos[:14], 'acervo/civ_1', 5)
    mostra(novos[14:], 'acervo/civ_2', 5)
