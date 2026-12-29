from OFICINA_mer_base import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_ferragem import refaz, ordena, paraf, puxador, etiqueta, chapaR, onda
import OFICINA_acervo_forma as fm


@refaz('mesa_escritorio', 1.50, 0.75, 0.75, 'mesa de aço de escritório com gaveteiro; quem senta fica em +z', tampos=[(0.75, -0.7, 0.7, -0.32, 0.32)], frente=0.8, variantes=4, familia='meridiano')
def mesaEscritorio(p, rng, i):
    cor, escuro_, tampo = (('SteelGrayLight', 'SteelGrayDark', 'WoodLight'), ('DeepSkin', 'DeepSkinDark', 'EyeWhite'), ('OliveLight', 'OliveDark', 'WoodDark'), ('KhakiLight', 'KhakiDark', 'WoodLight'))[i]
    s = -1 if i % 2 else 1
    chapaR(p, 0, 0.717, 0, 1.5, 0.033, 0.75, 0.03, tampo, 0.007, 3)
    p.bloco(-0.735, 0.692, -0.36, 0.735, 0.719, 0.36, 'MetalLight')
    a, c = ordena(s * 0.27, s * 0.715)
    m = (a + c) / 2
    p.bloco(a, 0.06, -0.335, c, 0.694, 0.325, cor, 0.008)
    p.bloco(a + 0.025, 0, -0.3, c - 0.025, 0.064, 0.29, 'SteelGrayDark')
    for y0, y1 in ((0.075, 0.345), (0.353, 0.512), (0.52, 0.68)):
        chapaR(p, m, (y0 + y1) / 2, 0.323, c - a - 0.03, 0.02, y1 - y0, 0.012, cor, 0.005, 1, eixo='z', liso=False)
        puxador(p, m, y1 - 0.075, 0.343, 0.13, 'MetalLight', r=0.006, sai=0.022)
        etiqueta(p, m, y1 - 0.034, 0.343, 0.085, 0.034)
    p.torno([(0.011, 0), (0.011, 0.006)], 'Brass', 8, (c - 0.05, 0.655, 0.342), 'z', em='d')
    for x in (a, c):
        t = 1 if x == c else -1
        p.bloco(*ordena(x - t * 0.002, x + t * 0.006)[:1], 0.13, -0.27, ordena(x - t * 0.002, x + t * 0.006)[1], 0.62, 0.26, cor, 0.006)
    x = -s * 0.7
    for z in (-0.29, 0.27):
        p.bloco(x - 0.018, 0.035, z - 0.022, x + 0.018, 0.694, z + 0.022, escuro_, 0.006)
        p.torno([(0.026, 0), (0.026, 0.012), (0.01, 0.018), (0.01, 0.05)], 'Rubber', 10, (x, 0, z), em='d')
    p.bloco(x - 0.018, 0.045, -0.3, x + 0.018, 0.085, 0.28, escuro_, 0.006)
    p.bloco(x - 0.006, 0.09, -0.28, x + 0.006, 0.69, 0.26, cor)
    x0, x1 = ordena(-s * 0.69, s * 0.275)
    p.bloco(x0, 0.26, -0.33, x1, 0.694, -0.314, cor)
    for y in (0.34, 0.44, 0.54): p.bloco(x0 + 0.06, y, -0.337, x1 - 0.06, y + 0.045, -0.328, escuro_, em='d')
    x0, x1 = ordena(-s * 0.66, s * 0.255)
    p.bloco(x0, 0.63, -0.1, x1, 0.694, 0.3, escuro_)
    chapaR(p, (x0 + x1) / 2, 0.66, 0.298, x1 - x0, 0.018, 0.062, 0.01, cor, 0.004, 1, eixo='z', liso=False)
    p.bloco((x0 + x1) / 2 - 0.09, 0.633, 0.314, (x0 + x1) / 2 + 0.09, 0.641, 0.328, 'MetalLight', em='d')


@mer('cadeira_escritorio', 0.65, 0.61, 0.96, centra='y', variantes=3)
def cadeiraEscritorio(p, rng, i): velha(p, rng, ZM_moveis.cadeira_giratoria, cor=('ClothNavy', 'JumpOrange', 'OliveDark')[i], giro=(0, 14, -20)[i])


@fino('cadeira_simples', 0.45, 0.52, 0.88, variantes=4, familia='meridiano')
def cadeiraSimples(p, rng, i):
    cor, tubo = ('JumpOrange', 'LabTeal', 'Bone', 'DeepBlue')[i], 'SteelGrayLight'
    perfil = suaveFina([(0, y, z) for z, y in ((0.225, 0.418), (0.205, 0.438), (0.12, 0.442), (-0.02, 0.432), (-0.12, 0.434), (-0.172, 0.462), (-0.196, 0.53), (-0.212, 0.65), (-0.23, 0.78), (-0.242, 0.862))], 2)
    n = len(perfil) - 1
    def larg(t): return 0.214 * (1 - 0.12 * math.exp(-((t - 0.53) / 0.09) ** 2)) * (1 - 0.2 * max(0, (t - 0.86) / 0.14) ** 2.2) * (1 - 0.1 * max(0, (0.09 - t) / 0.09) ** 2)
    def casco(u, v):
        q, x = perfil[round(u * n)], 2 * v - 1
        senta, sobe = max(0.0, 1 - u / 0.5), max(0.0, min(1.0, (u - 0.5) / 0.15))
        return (x * larg(u), q.y + 0.02 * abs(x) ** 3 * (1 - sobe) * (0.35 + 0.65 * min(1, u / 0.25)), q.z + 0.038 * abs(x) ** 2.4 * sobe)
    malhaFina(p, casco, n, 10, cor, 0.011)
    for s in (-1, 1):
        p.cano([(s * 0.21, 0.012, 0.225), (s * 0.178, 0.405, 0.142), (s * 0.178, 0.41, -0.115), (s * 0.21, 0.012, -0.245)], 0.0115, tubo, 9, 0.05)
        for z in (0.226, -0.246): p.torno([(0.016, 0), (0.0165, 0.008), (0.0145, 0.036)], 'Rubber', 10, (s * 0.2095, 0, z))
        for z in (0.09, -0.07):
            p.bloco(s * 0.178 - 0.016, 0.408, z - 0.02, s * 0.178 + 0.016, 0.431, z + 0.02, 'SteelGrayDark', 0.006, em='d')
            prego(p, s * 0.155, 0.4455 - (0.005 if z < 0 else 0), z, 0.008, cromado, 'y', 0.004)
    for z in (0.12, -0.1): p.cano([(-0.178, 0.402, z), (0.178, 0.402, z)], 0.009, tubo, 8)
    p.cano([(-0.196, 0.18, -0.193), (0.196, 0.18, -0.193)], 0.008, tubo, 8)


@refaz('arquivo_aco', 0.48, 0.69, 1.32, 'arquivo de aço de quatro gavetas', tampos=[(1.32, -0.2, 0.2, -0.27, 0.25)], frente=0.7, variantes=4, familia='meridiano')
def arquivoAco(p, rng, i):
    cor, lado = (('KhakiLight', 'KhakiDark'), ('SteelGrayLight', 'SteelGrayDark'), ('OliveLight', 'OliveDark'), ('WinterShade', 'SteelGrayLight'))[i]
    p.bloco(-0.215, 0, -0.29, 0.215, 0.05, 0.25, 'SteelGrayDark')
    p.bloco(-0.23, 0.045, -0.31, 0.23, 1.302, 0.285, cor, 0.008)
    p.bloco(-0.222, 1.296, -0.302, 0.222, 1.32, 0.29, cor, 0.008)
    p.bloco(-0.212, 0.06, 0.28, 0.212, 1.285, 0.288, 'SteelGrayDark')
    for s in (-1, 1): p.bloco(*ordena(s * 0.226, s * 0.235)[:1], 0.12, -0.25, ordena(s * 0.226, s * 0.235)[1], 1.24, 0.22, cor, 0.006)
    for q in range(4):
        y = 0.066 + q * 0.305
        sai = 0.035 if i == 1 and q == 2 else 0.0
        if sai: p.bloco(-0.2, y + 0.02, 0.28, 0.2, y + 0.2, 0.325, 'SteelGrayDark')
        chapaR(p, 0, y + 0.149, 0.286 + sai, 0.42, 0.022, 0.296, 0.012, cor, 0.006, 2, eixo='z')
        z = 0.308 + sai
        p.bloco(-0.17, y + 0.03, z - 0.002, 0.17, y + 0.034, z + 0.002, lado, em='d')
        p.bloco(-0.17, y + 0.262, z - 0.002, 0.17, y + 0.266, z + 0.002, lado, em='d')
        p.prisma([(z - 0.003, y + 0.118), (z + 0.026, y + 0.112), (z + 0.03, y + 0.096), (z + 0.022, y + 0.094), (z + 0.018, y + 0.104), (z - 0.003, y + 0.106)], 'x', -0.062, 0.062, 'MetalLight')
        etiqueta(p, 0, y + 0.19, z, 0.11, 0.05)
        p.bloco(0.085, y + 0.098, z - 0.002, 0.107, y + 0.118, z + 0.01, 'SteelGrayDark', em='d')
    p.torno([(0.012, 0), (0.012, 0.008), (0.009, 0.011)], 'Brass', 10, (0.17, 1.255, 0.286), 'z', em='d')
    if i in (0, 2): p.bloco(-0.2375, 0.8, -0.1, -0.234, 0.98, 0.06, 'Paper', em='d')


def caixaArquivo(p, x, y, z, cor, w=0.09, h=0.29, d=0.26):
    p.bloco(x - w / 2, y, z - d / 2, x + w / 2, y + h, z + d / 2, cor)
    p.bloco(x - w / 2 + 0.014, y + h * 0.52, z + d / 2 - 0.004, x + w / 2 - 0.014, y + h * 0.82, z + d / 2 + 0.006, 'PlasterWhite')
    p.torno([(0.014, 0), (0.014, 0.007)], 'SteelGrayDark', 8, (x, y + h * 0.24, z + d / 2), 'z')


@mer('estante_aco', 1.20, 0.40, 2.00, frente=0.7, variantes=2)
def estanteAco(p, rng, i):
    w, d, h = 1.2, 0.4, 2.0
    for sx in (-1, 1):
        for sz in (-1, 1): p.bloco(sx * (w / 2 - 0.0225) - 0.0225, 0, sz * (d / 2 - 0.0225) - 0.0225, sx * (w / 2 - 0.0225) + 0.0225, h, sz * (d / 2 - 0.0225) + 0.0225, 'SteelGrayDark')
    for sx in (-1, 1): p.bloco(sx * (w / 2 - 0.012) - 0.006, 0.12, -d / 2 + 0.04, sx * (w / 2 - 0.012) + 0.006, h - 0.02, d / 2 - 0.04, 'SteelGrayLight')
    p.bloco(-w / 2 + 0.04, 0.12, -d / 2 + 0.006, w / 2 - 0.04, h - 0.02, -d / 2 + 0.018, 'SteelGrayDark')
    ys = [0.12 + q * 0.445 for q in range(5)]
    for q, y in enumerate(ys):
        p.bloco(-w / 2 + 0.016, y - 0.04, -d / 2 + 0.016, w / 2 - 0.016, y, d / 2 - 0.005, 'SteelGrayLight', 0.006)
        if q == 4: continue
        x = -w / 2 + 0.1
        tipo = (q + i) % 3
        if tipo == 0:
            for k in range(9):
                if (k + i) % 7 == 5: continue
                caixaArquivo(p, x + 0.02 + k * 0.105, y, -0.01, ('LabTeal', 'LabTeal', 'JumpOrange', 'ClothNavy')[(k * 3 + q) % 4])
        elif tipo == 1:
            for k in range(2): caixa_papelao(p, -0.29 + k * 0.52, y, -0.01, 0.44, 0.25 + 0.04 * k, 0.3, (3, -4)[k])
        else:
            for k in range(5): caixaArquivo(p, x + 0.02 + k * 0.105, y, -0.01, ('HullRed', 'KhakiLight', 'KhakiLight')[(k + i) % 3])
            pasta(p, 0.26, y, 0.0, 86, n=5)


@mer('quadro_avisos', 1.60, 0.04, 1.00, onde='parede', solido=None, variantes=2)
def quadroAvisos(p, rng, i):
    w, h = 1.6, 1.0
    p.bloco(-w / 2 + 0.03, -h / 2 + 0.03, 0, w / 2 - 0.03, h / 2 - 0.03, 0.016, 'KhakiDark')
    moldura(p, w, h, 0.045, 0.0, 0.03, 'WoodDark')
    p.bloco(-0.25, 0.335, 0.012, 0.25, 0.43, 0.026, 'ClothNavy')
    p.texto('AVISOS', (0, 0.3825, 0.0325), 0.055, 'EyeWhite', largura=0.42)
    lugares = [(-0.56, 0.1, 0.24, 0.32), (-0.2, 0.12, 0.21, 0.28), (0.16, 0.1, 0.24, 0.3), (0.55, 0.13, 0.27, 0.2), (-0.55, -0.27, 0.27, 0.2), (-0.17, -0.27, 0.21, 0.27), (0.2, -0.26, 0.2, 0.26), (0.55, -0.2, 0.23, 0.32)]
    for q, (x, y, a, c) in enumerate(lugares):
        if (q + i * 3) % 8 == 6: continue
        with p.frame(x, y, 0.0165, 0, 90):
            with p.frame(0, 0, 0, rng.uniform(-5, 5)):
                if q in (3, 4):
                    p.bloco(-a / 2, 0, -c / 2, a / 2, 0.005, c / 2, 'EyeWhite')
                    p.bloco(-a * 0.43, 0.004, -c * 0.4, a * 0.43, 0.0115, c * 0.3, ('PlasterSky', 'KhakiLight')[q % 2])
                    p.bloco(-a * 0.39, 0.0085, c * 0.02, a * 0.39, 0.0185, c * 0.26, ('PaintGreen', 'CavernRock')[q % 2])
                else: pagina(p, a, c, 5, ('Paper', 'PlasterWhite', 'HotSpark', 'PlasterSky')[(q + i) % 4], seed=q + 1, esp=0.007, curva=0.02)
                p.torno([(0.011, 0.0), (0.009, 0.022)], ('HullRed', 'MechaYellow', 'ClothBlue')[q % 3], 8, (0, 0, -c * 0.45))


@refaz('quadro_negro', 2.42, 0.13, 1.25, 'lousa com moldura, calha, giz, apagador e anotações', onde='parede', solido=None, familia='meridiano')
def quadroNegro(p, rng, i):
    p.bloco(-1.17, 0.07, 0.006, 1.17, 1.22, 0.025, 'TrinitDark')
    for y0, y1 in ((0.04, 0.1), (1.19, 1.25)): p.bloco(-1.21, y0, 0, 1.21, y1, 0.042, 'WoodDark', 0.009)
    for s in (-1, 1): p.bloco(ordena(s * 1.15, s * 1.21)[0], 0.095, 0, ordena(s * 1.15, s * 1.21)[1], 1.195, 0.04, 'WoodDark', 0.009)
    for x in (-1.18, 1.18):
        for y in (0.07, 1.22): paraf(p, x, y, 0.042, 0.009, 'Brass')
    p.prisma([(0.035, 0.04), (0.12, 0.02), (0.13, 0.024), (0.13, 0.042), (0.122, 0.042), (0.115, 0.034), (0.035, 0.054)], 'x', -0.72, 0.72, 'WoodLight')
    for x in (-0.6, 0, 0.6): p.prisma([(0.0, 0.0), (0.02, 0.0), (0.1, 0.022), (0.0, 0.045)], 'x', x - 0.012, x + 0.012, 'WoodDark')
    for x, c, g in ((-0.42, 'EyeWhite', 4), (-0.32, 'EyeWhite', -8), (-0.2, 'MechaYellow', 3), (0.34, 'ClothPink', 6)):
        with p.frame(x, 0.0535, 0.085, g, 12): p.torno([(0.0065, -0.035), (0.0065, 0.035)], c, 8, (0, 0, 0), 'x')
    with p.frame(0.1, 0.046, 0.085, 4, 12):
        p.bloco(-0.07, 0, -0.024, 0.07, 0.018, 0.024, 'ClothGray')
        p.bloco(-0.07, 0.018, -0.024, 0.07, 0.04, 0.024, 'WoodLight', 0.007)
    giz = lambda pts, cor='EyeWhite', r=0.0045: p.cano([(x, y, 0.0275 if cor == 'EyeWhite' else 0.0325) for x, y in pts], r, cor, 4, achata=0.5, em='d')
    p.texto('ESCALA DA NOITE', (-0.52, 1.07, 0.0275), 0.075, 'EyeWhite', em='d', largura=0.95)
    giz([(-0.98, 1.0), (-0.5, 1.004), (-0.06, 1.0)], 'MechaYellow')
    for q, (a, h) in enumerate((('FAROL', '18 H'), ('CAIS', '20 H'), ('RONDA', '23 H'), ('RÁDIO', '02 H'))):
        p.texto(a, (-0.3, 0.88 - q * 0.15, 0.0275), 0.055, 'EyeWhite', em='d', largura=0.32)
        p.texto(h, (-0.84, 0.88 - q * 0.15, 0.0275), 0.055, 'MechaYellow' if q == 3 else 'EyeWhite', em='d', largura=0.26)
    giz([(0.2, 0.42), (0.2, 1.06)])
    giz([(0.3, 0.55), (0.42, 0.72), (0.4, 0.88), (0.56, 1.0), (0.78, 0.96), (0.95, 0.82), (0.9, 0.64), (0.72, 0.5), (0.5, 0.46), (0.3, 0.55)])
    giz([(0.36, 0.6), (0.55, 0.7), (0.7, 0.66), (0.88, 0.76)], 'MechaYellow', 0.007)
    for a, c in (((0.72, 0.8), (0.78, 0.86)), ((0.78, 0.8), (0.72, 0.86))): giz([a, c], 'ClothPink', 0.006)


@mer('quadro_branco', 1.80, 0.09, 1.13, onde='parede', solido=None)
def quadroBranco(p, rng, i):
    w, h, z = 1.8, 1.1, 0.0265
    p.bloco(-w / 2 + 0.02, -h / 2 + 0.02, 0, w / 2 - 0.02, h / 2 - 0.02, 0.02, 'EyeWhite')
    moldura(p, w, h, 0.035, 0.0, 0.034, 'SteelGrayLight')
    p.bloco(-0.5, -h / 2 - 0.03, 0, 0.5, -h / 2 + 0.004, 0.09, 'SteelGrayLight', 0.006)
    for q, c in enumerate(('HullRed', 'ClothBlue', 'Black')): p.torno([(0.009, -0.06), (0.009, 0.06)], c, 6, (-0.3 + q * 0.16, -h / 2 + 0.012, 0.06), 'x')
    p.bloco(0.24, -h / 2 + 0.002, 0.035, 0.38, -h / 2 + 0.04, 0.08, 'ClothNavy', 0.008)
    risco(p, [(-0.72, 0.36), (-0.72, -0.34), (0.12, -0.34)], 0.012, z, 'ClothNavy')
    risco(p, [(-0.72, 0.28), (-0.56, 0.2), (-0.42, 0.22), (-0.26, 0.02), (-0.12, -0.02), (0.08, -0.24)], 0.016, z, 'HullRed')
    for q in range(5): p.bloco(-0.62 + q * 0.14, -0.34, 0.01, -0.56 + q * 0.14, -0.2 + 0.05 * ((q * 3) % 4) - 0.12, z + 0.006, 'PlasterSky')
    for q in range(5):
        y = 0.32 - q * 0.12
        p.bloco(0.28, y - 0.018, 0.01, 0.316, y + 0.018, z + 0.004, 'LabTeal' if q < 3 else 'WinterShade')
        p.bloco(0.36, y - 0.007, 0.01, 0.76 - 0.1 * (q % 2), y + 0.007, z, 'WinterShade')
    espelha(p)


@mer('mapa_parede', 1.80, 0.06, 1.30, onde='parede', solido=None)
def mapaParede(p, rng, i):
    w, h = 1.8, 1.3
    p.bloco(-w / 2 + 0.03, -h / 2 + 0.03, 0, w / 2 - 0.03, h / 2 - 0.03, 0.014, 'PlasterCream')
    moldura(p, w, h, 0.05, 0.0, 0.036, 'WoodDark')
    camadas = ((0.44, 'KhakiLight'), (0.24, 'Sandstone'), (0.0, 'CavernRockLight'), (-0.26, 'CavernRock'))
    onda = lambda y, k, x: y + 0.03 * math.sin(x * 4 + k * 2) + 0.018 * math.sin(x * 9 + k)
    xs = [-0.78 + q * 0.13 for q in range(13)]
    for k, (y, c) in enumerate(camadas):
        fundo, f = -0.57 + k * 0.007, 1 - k * 0.009
        pol = [(x * f, onda(y, k, x)) for x in xs] + [(xs[-1] * f, fundo), (xs[0] * f, fundo)]
        p.prisma(pol, 'z', 0.008 + k * 0.006, 0.02 + k * 0.006, c)
    def salao(pts, cor, z): p.prisma(pts, 'z', 0.034, z, cor)
    salao([(-0.05, 0.5), (0.02, 0.5), (0.04, 0.1), (0.3, 0.02), (0.44, -0.12), (0.3, -0.24), (-0.1, -0.26), (-0.34, -0.14), (-0.26, 0.0), (-0.06, 0.1)], 'CavernRockDark', 0.046)
    salao([(-0.58, -0.32), (-0.3, -0.28), (-0.16, -0.38), (-0.3, -0.48), (-0.6, -0.48)], 'CavernRockDark', 0.046)
    p.prisma([(-0.2, -0.2), (0.24, -0.19), (0.2, -0.235), (-0.12, -0.245)], 'z', 0.036, 0.053, 'LumeTeal')
    risco(p, [(-0.015, 0.56), (-0.015, -0.12)], 0.012, 0.06, 'JumpOrange')
    risco(p, [(-0.2, -0.25), (-0.36, -0.38)], 0.012, 0.06, 'JumpOrange')
    for x, y in ((-0.015, -0.12), (0.28, -0.05), (-0.44, -0.38), (-0.015, 0.45)): p.torno([(0.022, 0.03), (0.018, 0.06)], 'HullRed', 8, (x, y, 0), 'z')
    for q in range(4): p.bloco(0.56, 0.5 - q * 0.05, 0.03, 0.74 - 0.05 * (q % 2), 0.512 - q * 0.05, 0.043, 'CastleStoneDark')
    for q in range(4): p.bloco(-0.77, 0.3 - q * 0.22, 0.03, -0.72, 0.31 - q * 0.22, 0.045, 'PlasterWhite')
    espelha(p)


@mer('relogio_ponto', 1.52, 0.23, 0.95, onde='parede', frente=0.6)
def relogioPonto(p, rng, i):
    p.bloco(-0.2, 0.0, 0, 0.2, 0.5, 0.2, 'SteelGrayDark', 0.02)
    p.torno([(0.14, 0.19), (0.14, 0.212)], 'EyeWhite', 16, (0, 0.33, 0), 'z')
    p.torno([(0.155, 0.19), (0.155, 0.207)], 'ClothBlack', 16, (0, 0.33, 0), 'z')
    for grau, c, g in ((150, 0.075, 0.012), (60, 0.11, 0.009)): p.barra((0, 0.33, 0.219), (math.cos(math.radians(grau)) * c, 0.33 + math.sin(math.radians(grau)) * c, 0.219), 0.006, g, 'Black')
    p.bloco(-0.08, 0.1, 0.195, 0.08, 0.13, 0.215, 'Black')
    for lado, cheio in ((-1, 8), (1, 2)):
        x0 = lado * 0.52
        p.bloco(x0 - 0.24, -0.35, 0, x0 + 0.24, 0.6, 0.05, 'PlankDark', 0.008)
        p.bloco(x0 - 0.17, 0.49, 0.04, x0 + 0.17, 0.57, 0.058, 'ClothNavy')
        p.texto('SUBIU' if lado > 0 else 'EM NADIR', (x0, 0.53, 0.0645), 0.045, 'EyeWhite', largura=0.3)
        for q in range(10):
            x, y = x0 - 0.11 + (q % 2) * 0.22, 0.36 - (q // 2) * 0.155
            p.bloco(x - 0.09, y - 0.05, 0.045, x + 0.09, y, 0.078, 'WoodLight')
            if (q * 7) % 10 < cheio: p.bloco(x - 0.075, y - 0.03, 0.052, x + 0.075, y + 0.062, 0.062, ('Paper', 'KhakiLight')[(q // 2) % 2])


@mer('relogio_parede', 0.38, 0.06, 0.38, onde='parede', solido=None)
def relogioParede(p, rng, i): velha(p, rng, ZM_deserto_pecas.relogio)


@mer('balcao_recepcao', 2.50, 0.82, 1.12, solido=[(-1.25, 0, -0.4, 1.25, 0.76, 0.44), (-1.25, 0, 0.04, 1.25, 1.12, 0.44)], tampos=[(1.12, -1.1, 1.1, 0.1, 0.38)], frente=0.9)
def balcaoRecepcao(p, rng, i):
    velha(p, rng, ZM_tundra_pecas.balcao_recepcao, w=2.4, texto='.')
    p.bloco(-0.86, 0.45, 0.35, 0.86, 0.71, 0.394, 'WoodDark', 0.008)
    p.texto('MERIDIANO', (0, 0.58, 0.401), 0.16, 'Brass')


@mer('sofa', 1.89, 0.87, 0.78, frente=0.6, variantes=2)
def sofa(p, rng, i):
    cor = ('Leather', 'LabTeal')[i]
    p.bloco(-0.88, 0.1, -0.38, 0.88, 0.26, 0.36, tom(cor), 0.02)
    for sx in (-1, 1):
        for z in (-0.3, 0.28): p.torno([(0.022, 0), (0.032, 0.11)], 'WoodLight', 8, (sx * 0.78, 0, z))
        p.caixa((sx * 0.86, 0.36, 0.0), (0.17, 0.46, 0.8), cor, 0.045)
    with p.frame(0, 0.24, -0.3, 0, -8): p.caixa((0, 0.26, 0), (1.6, 0.54, 0.2), cor, 0.05)
    for q in (-1, 0, 1):
        p.caixa((q * 0.52, 0.345, 0.09), (0.51, 0.17, 0.62), cor, 0.045)
        with p.frame(q * 0.52, 0.42, -0.2, 0, -10): p.caixa((0, 0.17, 0.02), (0.5, 0.36, 0.14), cor, 0.045)


@mer('bebedouro', 0.40, 0.33, 1.40, frente=0.5)
def bebedouro(p, rng, i): velha(p, rng, ZM_deserto_pecas.bebedouro, vazio=False)


@mer('maquina_cafe', 0.26, 0.32, 0.42, onde='tampo')
def maquinaCafe(p, rng, i):
    p.bloco(-0.13, 0, -0.16, 0.13, 0.05, 0.16, 'ClothBlack', 0.012)
    p.bloco(-0.13, 0.04, -0.16, 0.13, 0.42, -0.04, 'HullRed', 0.014)
    p.bloco(-0.13, 0.28, -0.06, 0.13, 0.42, 0.13, 'HullRed', 0.018)
    p.torno([(0.05, 0.245), (0.07, 0.285)], 'ClothBlack', 10, (0, 0, 0.05))
    p.torno([(0.068, 0.05), (0.075, 0.056)], 'MetalDark', 12, (0, 0, 0.05))
    p.torno([(0.055, 0.056), (0.072, 0.085), (0.07, 0.125)], 'RootDark', 12, (0, 0, 0.05))
    p.torno([(0.0705, 0.125), (0.048, 0.19), (0.054, 0.215)], 'Glass', 12, (0, 0, 0.05), em='v', tampas=(False, False))
    p.torno([(0.052, 0.2), (0.057, 0.222), (0.03, 0.232)], 'ClothBlack', 12, (0, 0, 0.05))
    p.cano([(0.055, 0.205, 0.05), (0.12, 0.2, 0.05), (0.118, 0.1, 0.05), (0.07, 0.09, 0.05)], 0.009, 'ClothBlack', 5)
    p.bloco(-0.06, 0.34, 0.125, 0.0, 0.375, 0.137, 'EyeWhite')
    p.bloco(0.04, 0.345, 0.125, 0.065, 0.37, 0.137, 'Ember', em='g')


@mer('ventilador_teto', 1.34, 1.34, 0.42, onde='teto', solido=None)
def ventiladorTeto(p, rng, i):
    p.torno([(0.06, 0.0), (0.075, -0.04), (0.03, -0.07)], 'EyeWhite', 12)
    p.cano([(0, -0.05, 0), (0, -0.3, 0)], 0.014, 'MetalLight', 8)
    p.torno([(0.05, -0.27), (0.115, -0.3), (0.125, -0.36), (0.09, -0.41), (0.03, -0.42)], 'EyeWhite', 14)
    p.torno([(0.128, -0.325), (0.128, -0.34)], 'Brass', 14)
    for q in range(4):
        with p.frame(0, -0.345, 0, 20 + q * 90):
            p.bloco(-0.018, -0.006, 0.09, 0.018, 0.006, 0.26, 'MetalLight')
            with p.frame(0, 0, 0, 0, 0, 9): p.prisma([(-0.05, 0.21), (0.05, 0.21), (0.072, 0.4), (0.075, 0.64), (0.05, 0.69), (-0.05, 0.69), (-0.075, 0.64), (-0.072, 0.4)], 'y', 0.004, 0.018, 'WoodLight')


@mer('lixeira', 0.42, 0.43, 0.55)
def lixeira(p, rng, i): velha(p, rng, ZM_deserto_pecas.lixeira)


@mer('planta_vaso', 0.88, 0.89, 1.32, variantes=4, pegada=(-0.44, 0, -0.445, 0.44, 1.32, 0.445))
def plantaVaso(p, rng, i):
    fm.livre(p)
    vaso_ = (('Clay', 'RoofTile'), ('EyeWhite', 'WinterShade'), ('LabTeal', 'LabTeal'), ('ConcreteDark', 'Concrete'))[i]
    t = fm.vasoBarro(p, 0, 0, 0, 0.21, 0.36, *vaso_, lados=20)
    if i == 0:
        with p.frame(0, t, 0, 20, 0, 0, 0.76): fm.costelas(p, 0, 0, 0, 12, 0.88, rng)
    elif i == 1:
        for q in range(15):
            a, k = q * 2.4, 0.024 * math.sqrt(q)
            fm.folhaViva(p, (math.cos(a) * k * 1.6, t - 0.02, math.sin(a) * k * 1.6), 90 - math.degrees(a), 0.15, 0.085, ('JungleGrassDark', 'JungleGrass')[q % 2], ('Cactus', 'JungleGrassDark')[q % 2], sobe=6.6 - 0.24 * q, cai=0.5, n=5, cabo=0.75, vinco=0.5, torce=0.7)
    elif i == 2:
        for q in range(11):
            g, c = q * 137.5, Vector((0, t, 0))
            d, _ = fm.rumo(g)
            m = c + d * 0.12 + Vector((0, 0.62 - 0.035 * q, 0))
            p.cano([c - Vector((0, 0.03, 0)), c + d * 0.03 + Vector((0, 0.3, 0)), m], [0.012, 0.01, 0.006], 'CropGreen', 5, tampas=(False, False))
            fm.fronde(p, m, g, 0.355, 0.15, ('PalmLeaf', 'JungleLeafLight', 'LeafMid')[q % 3], 0.85, 1.3, 8)
    else:
        p.cano([(0, t - 0.03, 0), (0.02, t + 0.25, 0.01), (-0.015, t + 0.5, 0)], [0.022, 0.018, 0.014], 'BarkGray', 8)
        p.cano([(0.015, t + 0.2, 0.01), (0.09, t + 0.36, 0.05)], [0.013, 0.01], 'BarkGray', 6)
        for x, y, z, n, c in ((-0.015, t + 0.5, 0, 20, 0.305), (0.09, t + 0.36, 0.05, 12, 0.25)):
            for q in range(n): fm.folhaViva(p, (x, y - 0.03 + 0.003 * q, z), q * 137.5, c * (1 - 0.012 * q), 0.05, ('JungleGrass', 'LeafMid')[q % 2], ('BossReserved04' if q % 3 == 0 else 'LeafLight'), sobe=0.7 + 0.09 * q, cai=1.1, n=4, cabo=0.6, vinco=0.6)


@refaz('cofre_pequeno', 0.60, 0.64, 0.72, 'cofre com segredo, volante e dobradiças', frente=0.6, tampos=[(0.72, -0.25, 0.25, -0.24, 0.2)], familia='meridiano')
def cofrePequeno(p, rng, i):
    for s in (-1, 1):
        for z in (-0.2, 0.2): p.torno([(0.045, 0), (0.05, 0.01), (0.05, 0.045), (0.035, 0.06)], 'Rubber', 14, (s * 0.21, 0, z))
    chapaR(p, 0, 0.055, -0.03, 0.6, 0.665, 0.54, 0.035, 'MechaGray', 0.014, 3)
    chapaR(p, 0, 0.388, 0.235, 0.53, 0.012, 0.59, 0.03, 'DeepBlack', 0.002, 2, eixo='z', liso=False)
    chapaR(p, 0, 0.388, 0.24, 0.5, 0.035, 0.56, 0.028, 'SteelGrayDark', 0.01, 3, eixo='z')
    chapaR(p, 0, 0.388, 0.273, 0.42, 0.008, 0.48, 0.02, 'MechaGray', 0.004, 2, eixo='z', liso=False)
    chapaR(p, 0, 0.388, 0.278, 0.4, 0.0045, 0.46, 0.018, 'Brass', 0.001, 2, 'd', 'z', False)
    chapaR(p, 0, 0.388, 0.28, 0.385, 0.007, 0.445, 0.016, 'MechaGray', 0.001, 2, eixo='z', liso=False)
    c = (0.06, 0.47, 0.286)
    p.torno([(0.066, 0), (0.066, 0.006), (0.056, 0.01), (0.054, 0.024), (0.034, 0.028), (0.03, 0.046), (0.024, 0.05)], 'Brass', 24, c, 'z')
    for q in range(20):
        a = math.tau * q / 20
        p.barra((c[0] + math.cos(a) * 0.05, c[1] + math.sin(a) * 0.05, c[2] + 0.0245), (c[0] + math.cos(a) * (0.042 if q % 5 else 0.038), c[1] + math.sin(a) * (0.042 if q % 5 else 0.038), c[2] + 0.0265), 0.0025, 0.002, 'Rubber', em='d')
    v = (-0.08, 0.3, 0.286)
    p.torno([(0.04, 0), (0.04, 0.006), (0.018, 0.01), (0.018, 0.04), (0.024, 0.044), (0.02, 0.054)], 'SteelGrayLight', 16, v, 'z')
    for q in range(3):
        a = math.tau * q / 3 + 0.5
        p.cano([(v[0], v[1], v[2] + 0.034), (v[0] + math.cos(a) * 0.078, v[1] + math.sin(a) * 0.078, v[2] + 0.034)], [0.009, 0.007], 'SteelGrayLight', 8)
        p.bola((v[0] + math.cos(a) * 0.08, v[1] + math.sin(a) * 0.08, v[2] + 0.034), 0.013, 'Rubber', 1)
    for y in (0.2, 0.58):
        p.torno([(0.017, y - 0.05), (0.017, y - 0.018)], 'SteelGrayDark', 10, (0.258, 0, 0.262))
        p.torno([(0.017, y - 0.016), (0.017, y + 0.05), (0.01, y + 0.058)], 'SteelGrayDark', 10, (0.258, 0, 0.262))
    chapaR(p, -0.08, 0.545, 0.285, 0.13, 0.005, 0.04, 0.006, 'Brass', 0.001, 1, 'd', 'z', False)


def armarioLab(p, w, d=0.74, h=0.9, cor='LabWhite', portas='LabTeal', topo='ClothBlack'):
    p.bloco(-w / 2 + 0.05, 0, -d / 2 + 0.05, w / 2 - 0.05, 0.1, d / 2 - 0.1, 'MetalDark')
    p.bloco(-w / 2 + 0.02, 0.1, -d / 2 + 0.02, w / 2 - 0.02, h - 0.05, d / 2 - 0.05, cor)
    n = max(2, round(w / 0.52))
    passo, f = (w - 0.08) / n, d / 2 - 0.05
    for i in range(n):
        x0, x1 = -w / 2 + 0.04 + i * passo + 0.008, -w / 2 + 0.04 + (i + 1) * passo - 0.008
        if i % 2 == 0:
            for y0, y1 in ((0.67, 0.83), (0.42, 0.65), (0.13, 0.4)):
                p.bloco(x0, y0, f - 0.004, x1, y1, f + 0.018, portas, 0.006)
                p.bloco((x0 + x1) / 2 - 0.07, (y0 + y1) / 2 - 0.009, f + 0.01, (x0 + x1) / 2 + 0.07, (y0 + y1) / 2 + 0.009, f + 0.038, 'MetalLight')
        else:
            p.bloco(x0, 0.13, f - 0.004, x1, 0.83, f + 0.018, portas, 0.006)
            p.bloco(x1 - 0.045, 0.5, f + 0.01, x1 - 0.028, 0.66, f + 0.038, 'MetalLight')
    p.caixa((0, h - 0.025, 0), (w, 0.05, d), topo, 0.012)
    p.bloco(-w / 2, h - 0.01, -d / 2, w / 2, h + 0.07, -d / 2 + 0.022, topo)


@mer('bancada_lab', 2.00, 0.74, 0.97, tampos=[(0.9, -0.93, 0.93, -0.32, 0.32)], frente=0.8)
def bancadaLab(p, rng, i): armarioLab(p, 2.0)


@mer('bancada_pia', 2.00, 0.74, 1.26, tampos=[(0.9, -0.93, 0.12, -0.32, 0.32)], frente=0.8)
def bancadaPia(p, rng, i):
    armarioLab(p, 2.0)
    x, h = 0.55, 0.9
    p.laco([[(x + u * q, y, 0.03 + v * q) for u, v in ((-0.24, -0.2), (0.24, -0.2), (0.24, 0.2), (-0.24, 0.2))] for q, y in ((1.06, h - 0.004), (1.06, h + 0.014), (0.94, h + 0.014), (0.92, h + 0.004))], 'MetalLight')
    p.bloco(x - 0.222, h - 0.004, -0.156, x + 0.222, h + 0.007, 0.215, 'MetalPlateDark')
    p.torno([(0.032, h), (0.026, h + 0.013)], 'Black', 10, (x, 0, 0.03))
    p.torno([(0.03, h - 0.004), (0.03, h + 0.02), (0.016, h + 0.03)], 'MetalLight', 10, (x, 0, -0.25))
    p.cano([(x, h + 0.02, -0.25), (x, h + 0.33, -0.25), (x, h + 0.35, -0.12), (x, h + 0.24, -0.1)], 0.014, 'MetalLight', 8, 0.05)
    for s, c in ((-1, 'ClothBlue'), (1, 'HullRed')):
        p.torno([(0.014, h - 0.004), (0.014, h + 0.05)], 'MetalLight', 8, (x + s * 0.1, 0, -0.25))
        p.torno([(0.026, h + 0.048), (0.022, h + 0.07)], c, 8, (x + s * 0.1, 0, -0.25))
    for q in range(3): frasco(p, 0.93 - q * 0.0, h, -0.26 + q * 0.1, 0.034, 0.16, ('BrassDark', 'LabTeal', 'EyeWhite')[q])


@mer('microscopio', 0.17, 0.29, 0.43, onde='tampo')
def microscopioMesa(p, rng, i):
    p.prisma([(-0.075, -0.12), (0.075, -0.12), (0.085, -0.04), (0.075, 0.09), (0.04, 0.12), (-0.04, 0.12), (-0.075, 0.09), (-0.085, -0.04)], 'y', 0, 0.04, 'LabWhite', encolhe=0.008)
    p.torno([(0.028, 0.036), (0.024, 0.052)], 'Flash', 12, (0, 0, 0.03), em='g')
    p.cano([(0, 0.03, -0.09), (0, 0.17, -0.105), (0, 0.28, -0.075), (0, 0.32, 0.0), (0, 0.32, 0.045)], [0.03, 0.026, 0.026, 0.03, 0.032], 'LabWhite', 8)
    p.bloco(-0.075, 0.135, -0.075, 0.075, 0.152, 0.085, 'ClothBlack', 0.006)
    p.bloco(-0.035, 0.151, 0.005, 0.035, 0.157, 0.05, 'Glass')
    for s in (-1, 1): p.torno([(0.028, s * 0.034 - 0.012), (0.028, s * 0.034 + 0.012)], 'ClothBlack', 10, (0, 0.1, -0.095), 'x')
    p.torno([(0.032, 0.29), (0.036, 0.265), (0.026, 0.25)], 'MetalDark', 10, (0, 0, 0.03))
    p.torno([(0.013, 0.255), (0.013, 0.2), (0.008, 0.185)], 'Brass', 8, (0, 0, 0.03))
    for s in (-1, 1):
        with p.frame(s * 0.018, 0.255, 0.03, s * 40, 30): p.torno([(0.011, 0.0), (0.011, -0.045)], 'MetalLight', 8)
    p.bloco(-0.045, 0.31, 0.0, 0.045, 0.365, 0.075, 'LabWhite', 0.012)
    for s in (-1, 1):
        with p.frame(s * 0.028, 0.345, 0.06, 0, 52): p.torno([(0.016, 0.0), (0.016, 0.075), (0.021, 0.078), (0.021, 0.105)], 'ClothBlack', 10)


@mer('centrifuga', 0.38, 0.41, 0.32, onde='tampo')
def centrifuga(p, rng, i):
    p.bloco(-0.19, 0.015, -0.19, 0.19, 0.19, 0.19, 'LabWhite', 0.03)
    for sx in (-1, 1):
        for z in (-0.13, 0.13): p.torno([(0.022, 0), (0.022, 0.02)], 'Rubber', 8, (sx * 0.13, 0, z))
    p.torno([(0.165, 0.185), (0.165, 0.21), (0.15, 0.255), (0.09, 0.285), (0.03, 0.29)], 'LabTeal', 16, (0, 0, -0.02))
    p.torno([(0.03, 0.285), (0.034, 0.315), (0.02, 0.32)], 'ClothBlack', 10, (0, 0, -0.02))
    p.bloco(-0.15, 0.05, 0.18, 0.15, 0.14, 0.197, 'ClothBlack')
    for s in (-1, 1): p.torno([(0.028, 0.19), (0.024, 0.215)], 'MetalLight', 10, (s * 0.09, 0.095, 0), 'z')
    p.bloco(-0.03, 0.075, 0.19, 0.03, 0.115, 0.205, 'ToxicGlow', em='g')


@mer('osciloscopio', 0.34, 0.39, 0.31, onde='tampo')
def osciloscopio(p, rng, i):
    p.bloco(-0.17, 0.02, -0.19, 0.17, 0.27, 0.17, 'PlasterMint', 0.014)
    for sx in (-1, 1): p.bloco(sx * 0.13 - 0.02, 0, -0.15, sx * 0.13 + 0.02, 0.025, 0.14, 'Rubber')
    p.bloco(-0.16, 0.03, 0.165, 0.16, 0.26, 0.182, 'SteelGrayLight', 0.006)
    p.torno([(0.082, 0.175), (0.082, 0.2), (0.07, 0.2), (0.068, 0.186)], 'ClothBlack', 18, (-0.065, 0.155, 0), 'z')
    p.disco((-0.065, 0.155, 0.19), 0.07, 'TrinitDark', 18)
    onda = [(-0.065 + u * 0.0115, 0.155 + math.sin(u * 0.9) * 0.032) for u in range(-5, 6)]
    risco(p, onda, 0.007, 0.197, 'ToxicGlow', 'g')
    for q in range(6): p.torno([(0.013, 0.178), (0.011, 0.2)], ('ClothBlack', 'ClothBlack', 'HullRed')[q % 3], 8, (0.062 + (q % 2) * 0.052, 0.22 - (q // 2) * 0.05, 0), 'z')
    for q in range(2): p.torno([(0.012, 0.178), (0.012, 0.2)], 'Brass', 8, (0.062 + q * 0.052, 0.06, 0), 'z')
    p.cano([(-0.14, 0.26, -0.02), (-0.14, 0.292, -0.02), (0.14, 0.292, -0.02), (0.14, 0.26, -0.02)], 0.009, 'ClothBlack', 6)


@mer('armario_vidro', 0.90, 0.42, 1.90, frente=0.7)
def armarioVidro(p, rng, i):
    w, d, h = 0.9, 0.38, 1.9
    p.bloco(-w / 2 + 0.03, 0, -d / 2 + 0.03, w / 2 - 0.03, 0.07, d / 2 - 0.05, 'MetalDark')
    p.bloco(-w / 2, 0.06, -d / 2, w / 2, 0.62, d / 2, 'LabWhite', 0.008)
    for s in (-1, 1):
        p.bloco(min(s * 0.008, s * (w / 2 - 0.02)), 0.1, d / 2 - 0.004, max(s * 0.008, s * (w / 2 - 0.02)), 0.59, d / 2 + 0.014, 'LabTeal', 0.006)
        p.bloco(s * 0.045 - 0.009, 0.32, d / 2 + 0.008, s * 0.045 + 0.009, 0.44, d / 2 + 0.034, 'MetalLight')
        p.bloco(min(s * w / 2, s * (w / 2 - 0.035)), 0.62, -d / 2, max(s * w / 2, s * (w / 2 - 0.035)), h - 0.05, d / 2, 'LabWhite')
    p.bloco(-w / 2 + 0.035, 0.62, -d / 2, w / 2 - 0.035, h - 0.05, -d / 2 + 0.02, 'WinterShade')
    p.bloco(-w / 2, h - 0.05, -d / 2, w / 2, h, d / 2 + 0.01, 'LabWhite', 0.01)
    for q, y in enumerate((0.62, 1.02, 1.42)):
        if q: p.bloco(-w / 2 + 0.03, y - 0.02, -d / 2 + 0.015, w / 2 - 0.03, y, d / 2 - 0.05, 'MetalLight')
        x = -w / 2 + 0.1
        while x < w / 2 - 0.08:
            r, a = rng.uniform(0.032, 0.05), rng.uniform(0.15, 0.26)
            if rng.random() < 0.85: frasco(p, x, y, rng.uniform(-0.06, 0.02), r, a, rng.choice(('BrassDark', 'LabTeal', 'EyeWhite', 'Stained', 'BrassDark', 'ToxicDark')))
            x += r * 2 + 0.035
    for s in (-1, 1):
        a, b = sorted((s * 0.006, s * (w / 2 - 0.008)))
        for x0, x1, y0, y1 in ((a, a + 0.035, 0.635, h - 0.06), (b - 0.035, b, 0.635, h - 0.06), (a + 0.035, b - 0.035, 0.635, 0.67), (a + 0.035, b - 0.035, h - 0.095, h - 0.06)): p.bloco(x0, y0, d / 2 - 0.004, x1, y1, d / 2 + 0.018, 'LabWhite')
        p.bloco(a + 0.033, 0.668, d / 2 + 0.002, b - 0.033, h - 0.093, d / 2 + 0.008, 'Glass', em='v')
        p.bloco(s * 0.024 - 0.008, 1.1, d / 2 + 0.012, s * 0.024 + 0.008, 1.24, d / 2 + 0.036, 'MetalLight')


@mer('capela_exaustao', 1.50, 0.83, 2.35, frente=0.8)
def capelaExaustao(p, rng, i):
    w, d = 1.5, 0.82
    armarioLab(p, w, d, 0.9)
    y0, y1 = 0.9, 2.05
    for s in (-1, 1): p.bloco(min(s * w / 2, s * (w / 2 - 0.09)), y0, -d / 2 + 0.022, max(s * w / 2, s * (w / 2 - 0.09)), y1 - 0.28, d / 2 - 0.04, 'LabWhite', 0.01)
    p.bloco(-w / 2 + 0.08, y0, -d / 2 + 0.03, w / 2 - 0.08, y1 - 0.01, -d / 2 + 0.05, 'WinterShade')
    p.bloco(-w / 2, y1 - 0.3, -d / 2 + 0.015, w / 2, y1, d / 2 - 0.03, 'LabWhite', 0.014)
    p.prisma([(-0.36, y1 - 0.01), (0.3, y1 - 0.01), (0.12, 2.2), (-0.24, 2.2)], 'x', -0.5, 0.5, 'SteelGrayLight')
    p.torno([(0.13, 2.18), (0.13, 2.35)], 'SteelGrayLight', 14, (0, 0, -0.06))
    p.torno([(0.15, 2.24), (0.15, 2.27)], 'SteelGrayDark', 14, (0, 0, -0.06))
    for x0, x1, a, b in ((-0.66, 0.66, 1.3, 1.34), (-0.66, -0.625, 1.34, 1.76), (0.625, 0.66, 1.34, 1.76)): p.bloco(x0, a, d / 2 - 0.1, x1, b, d / 2 - 0.065, 'LabTeal')
    p.bloco(-0.628, 1.338, d / 2 - 0.086, 0.628, 1.76, d / 2 - 0.08, 'Glass', em='v')
    p.bloco(-0.2, 1.31, d / 2 - 0.07, 0.2, 1.33, d / 2 - 0.035, 'MetalLight')
    p.bloco(-0.62, y1 - 0.22, d / 2 - 0.035, -0.2, y1 - 0.08, d / 2 - 0.018, 'ClothBlack')
    medidor(p, -0.52, y1 - 0.15, d / 2 - 0.016, 0.05, 120)
    for q in range(3): p.torno([(0.016, 0), (0.013, 0.022)], ('ToxicDark', 'MechaYellow', 'HullRed')[q], 8, (-0.4 + q * 0.07, y1 - 0.15, d / 2 - 0.02), 'z')
    p.bloco(0.05, y1 - 0.2, d / 2 - 0.035, 0.6, y1 - 0.1, d / 2 - 0.02, 'MechaYellow')
    p.torno([(0.09, y0), (0.09, y0 + 0.02), (0.02, y0 + 0.024)], 'MetalDark', 10, (0.3, 0, -0.05))
    p.cano([(0.3, y0, -0.05), (0.3, y0 + 0.42, -0.05)], 0.009, 'MetalLight', 6)
    erlenmeyer(p, -0.3, y0, -0.02, 'LumeTeal', 1.6)
    becker(p, -0.08, y0, 0.05, 'ClothOrange', 1.3)
    frasco(p, 0.52, y0, -0.12, 0.05, 0.22)


@fino('maca', 2.18, 0.72, 0.98, 'maca de ambulância com pernas em X, rodízios, colchonete, cintos e grades baixadas', frente=0.6, familia='meridiano', variantes=3)
def maca(p, rng, i):
    aco, claro = 'SteelGrayDark', 'SteelGrayLight'
    pano, cinto = (('PlasterMint', 'ClothBlack'), ('AirlinerTeal', 'ClothRed'), ('PlasterSky', 'ClothNavy'))[i]
    for z in (-0.27, 0.27):
        p.cano([(-0.98, 0.7, z), (0.98, 0.7, z)], 0.017, claro, 8)
        p.cano([(-0.8, 0.16, z * 0.92), (0.8, 0.16, z * 0.92)], 0.015, claro, 8)
        for s in (-1, 1): p.cano([(s * 0.68, 0.17, z * (0.92 if s > 0 else 0.82)), (-s * 0.6, 0.69, z * (0.92 if s > 0 else 0.82))], 0.015, claro, 8)
        p.torno([(0.024, -0.03), (0.024, 0.03)], aco, 14, (0.03, 0.435, z * 0.87), 'z')
    for x in (-0.68, 0.68):
        p.cano([(x, 0.16, -0.25), (x, 0.16, 0.25)], 0.014, claro, 8)
        p.cano([(-x * 0.882, 0.69, -0.27), (-x * 0.882, 0.69, 0.27)], 0.014, claro, 8)
    for s in (-1, 1): p.cano([(s * 0.98, 0.7, -0.27), (s * 1.05, 0.71, -0.24), (s * 1.074, 0.715, -0.16), (s * 1.074, 0.715, 0.16), (s * 1.05, 0.71, 0.24), (s * 0.98, 0.7, 0.27)], 0.016, claro, 8)
    for s in (-1, 1): p.cano([(s * 1.074, 0.715, -0.12), (s * 1.074, 0.715, 0.12)], 0.022, 'ClothBlack', 12)
    for x in (-0.76, 0.76):
        for z in (-0.248, 0.248):
            p.torno([(0.018, 0.17), (0.018, 0.115), (0.026, 0.11), (0.026, 0.1)], aco, 12, (x, 0, z))
            for q in (-0.021, 0.021): p.bloco(x - 0.018, 0.045, z + q - 0.003, x + 0.024, 0.105, z + q + 0.003, aco)
            p.torno([(0.02, -0.016), (0.052, -0.014), (0.057, -0.008), (0.057, 0.008), (0.052, 0.014), (0.02, 0.016)], 'Rubber', 12, (x + 0.004, 0.057, z), 'z')
            p.torno([(0.024, -0.0175), (0.024, 0.0175)], claro, 8, (x + 0.004, 0.057, z), 'z')
    p.bloco(-0.96, 0.712, -0.265, 0.96, 0.73, 0.265, aco, 0.005)
    for x in (-0.9, 0.24): almofadao(p, [(x + (1.08 if x < 0 else 0.68) / 2 + u, v) for u, v in cantosFina(1.1 if x < 0 else 0.68, 0.53, 0.06, 3)], 0.73, 0.085, pano, claro, gordo=0.35)
    almofadao(p, [(0.72 + u, v) for u, v in cantosFina(0.3, 0.42, 0.09, 3)], 0.808, 0.09, 'EyeWhite', claro, gordo=0.5)
    for x in (-0.55, 0.0):
        faixa = suaveFina([(x, 0.7, -0.292), (x, 0.79, -0.284), (x, 0.822, -0.24), (x, 0.828, 0.0), (x, 0.822, 0.24), (x, 0.79, 0.284), (x, 0.7, 0.292)], 2)
        varreFina(p, faixa, 0.055, 0.006, cinto, (1, 0, 0))
        p.bloco(x - 0.036, 0.826, -0.045, x + 0.036, 0.84, 0.03, claro, 0.004)
        p.bloco(x - 0.018, 0.839, -0.022, x + 0.018, 0.845, 0.008, 'ClothRed', 0.002, em='d')
    for s in (-1, 1):
        g = lambda x, y: (x, y, s * 0.312)
        p.cano([g(-0.42, 0.62), g(-0.38, 0.57), g(0.38, 0.57), g(0.42, 0.62), g(0.42, 0.7), g(0.38, 0.745), g(-0.38, 0.745), g(-0.42, 0.7), g(-0.42, 0.62)], 0.011, claro, 6)
        for x in (-0.2, 0.0, 0.2): p.cano([g(x, 0.57), g(x, 0.745)], 0.008, claro, 8)
        for x in (-0.3, 0.3): p.bloco(x - 0.025, 0.685, min(s * 0.262, s * 0.322), x + 0.025, 0.715, max(s * 0.262, s * 0.322), aco, 0.004)
    p.bloco(-0.5, 0.176, -0.2, 0.18, 0.19, 0.2, aco, 0.003)
    for z in (-0.16, 0.16): p.cano([(-0.66, 0.183, z), (0.66, 0.183, z)], 0.009, claro, 8)
    if i != 1: almofadao(p, [(-0.2 + u, v) for u, v in cantosFina(0.42, 0.3, 0.05, 4)], 0.19, 0.09, 'EyeWhite', pano, gordo=0.4)
    else: p.torno([(0.02, -0.26), (0.062, -0.23), (0.066, -0.2), (0.066, 0.16), (0.05, 0.2), (0.02, 0.215), (0.02, 0.25)], 'PaintGreen', 18, (-0.12, 0.256, 0), 'x')


@mer('tanque_amostra', 0.87, 0.89, 2.15, frente=0.5, luz=(0, 1.0, 0.0))
def tanqueAmostra(p, rng, i):
    p.torno([(0.44, 0), (0.44, 0.06), (0.4, 0.09), (0.4, 0.38), (0.43, 0.42), (0.43, 0.5)], lambda q, s: 'MetalDark' if q == 0 else 'LabTeal' if q == 3 else 'SteelGrayLight', 18)
    p.torno([(0.36, 0.5), (0.36, 0.53)], 'LumeCyan', 18, em='g')
    p.torno([(0.375, 0.5), (0.375, 1.75)], 'Glass', 18, em='v', tampas=(False, False))
    p.torno([(0.43, 1.75), (0.43, 1.83), (0.4, 1.87), (0.36, 1.98), (0.2, 2.03)], lambda q, s: 'LabTeal' if q == 0 else 'SteelGrayLight', 18)
    for q in range(4):
        a = math.tau * (q + 0.5) / 4
        p.cano([(math.cos(a) * 0.4, 0.48, math.sin(a) * 0.4), (math.cos(a) * 0.4, 1.77, math.sin(a) * 0.4)], 0.016, 'MetalLight', 6)
    cristal_lume(p, 0, 0.55, 0, 2.6)
    p.cano([(0.12, 2.0, 0), (0.12, 2.12, 0), (-0.14, 2.12, 0), (-0.14, 2.0, 0)], 0.03, 'MetalDark', 8, 0.05)
    p.bloco(-0.13, 0.14, 0.36, 0.13, 0.34, 0.43, 'MetalPlateDark', 0.012)
    p.bloco(-0.095, 0.24, 0.42, 0.03, 0.31, 0.437, 'CoreBlue', em='g')
    for q in range(2): p.torno([(0.016, 0.42), (0.013, 0.448)], ('HullRed', 'MechaYellow')[q], 8, (0.08, 0.28 - q * 0.07, 0), 'z')


@mer('geladeira_lab', 0.70, 0.70, 1.90, frente=0.7)
def geladeiraLab(p, rng, i):
    p.bloco(-0.31, 0, -0.28, 0.31, 0.08, 0.24, 'MetalDark')
    p.bloco(-0.35, 0.07, -0.33, 0.35, 1.9, 0.27, 'LabWhite', 0.018)
    p.bloco(-0.335, 0.1, 0.26, 0.335, 0.62, 0.325, 'LabWhite', 0.014)
    p.bloco(-0.335, 0.64, 0.26, 0.335, 1.72, 0.325, 'LabWhite', 0.014)
    p.bloco(-0.25, 0.74, 0.31, 0.25, 1.62, 0.3315, 'VisorGlass', 0.007)
    for q in range(3):
        y = 0.8 + q * 0.27
        p.bloco(-0.23, y - 0.014, 0.32, 0.23, y, 0.339, 'WinterShade')
        for k in range(5):
            if (k + q) % 4 == 3: continue
            p.bloco(-0.2 + k * 0.085, y, 0.32, -0.145 + k * 0.085, y + 0.1 + 0.03 * ((k * q) % 2), 0.338, ('LumeCyan', 'Blood', 'ClothYellow', 'LumeCyan')[(k + q) % 4])
    for a, b in ((1.0, 1.36), (0.3, 0.5)): p.cano([(0.29, a, 0.32), (0.29, a, 0.35), (0.29, b, 0.35), (0.29, b, 0.32)], 0.011, 'MetalLight', 6)
    p.bloco(-0.3, 1.76, 0.262, 0.3, 1.86, 0.28, 'LabTeal')
    p.bloco(0.12, 1.785, 0.272, 0.24, 1.835, 0.288, 'LightBladeRed', em='g')


@mer('cilindros_gas', 0.87, 0.30, 1.42)
def cilindrosGas(p, rng, i): velha(p, rng, ZM_sala.cilindro_gas, n=3)


@mer('carrinho_lab', 0.89, 0.55, 0.98, tampos=[(0.86, -0.38, 0.38, -0.2, 0.2)])
def carrinhoLab(p, rng, i):
    for sx in (-1, 1):
        for sz in (-1, 1):
            p.cano([(sx * 0.4, 0.1, sz * 0.22), (sx * 0.4, 0.86, sz * 0.22)], 0.015, 'MetalLight', 8)
            rodizio(p, sx * 0.4, sz * 0.22, 0.11, 30 * sx * sz)
        p.cano([(sx * 0.4, 0.84, 0.22), (sx * 0.4, 0.97, 0.2), (sx * 0.4, 0.97, -0.2), (sx * 0.4, 0.84, -0.22)], 0.015, 'MetalLight', 8, 0.05)
    for y in (0.24, 0.55, 0.84):
        p.bloco(-0.415, y, -0.235, 0.415, y + 0.02, 0.235, 'LabWhite')
        for s in (-1, 1): p.bloco(-0.415, y, s * 0.235 - 0.008, 0.415, y + 0.05, s * 0.235 + 0.008, 'LabTeal' if y < 0.8 else 'MetalLight')
    for q in range(3): frasco(p, -0.28 + q * 0.12, 0.57, 0.0, 0.045, 0.2, ('BrassDark', 'LabTeal', 'EyeWhite')[q])
    p.bloco(0.12, 0.57, -0.13, 0.36, 0.7, 0.13, 'PlasterMint', 0.01)
    p.bloco(-0.3, 0.26, -0.15, 0.08, 0.44, 0.15, 'MechaYellow', 0.012)
    p.bloco(-0.32, 0.43, -0.165, 0.1, 0.47, 0.165, 'ClothBlack', 0.008)


@mer('registrador', 0.76, 0.64, 1.42, frente=0.7)
def registrador(p, rng, i):
    p.bloco(-0.34, 0, -0.28, 0.34, 0.08, 0.24, 'MetalDark')
    p.bloco(-0.38, 0.07, -0.32, 0.38, 0.86, 0.28, 'PlasterMint', 0.018)
    for q in range(2):
        p.bloco(-0.33, 0.13 + q * 0.24, 0.27, 0.33, 0.35 + q * 0.24, 0.295, 'PaintGreen', 0.007)
        p.bloco(-0.09, 0.235 + q * 0.24, 0.285, 0.09, 0.25 + q * 0.24, 0.315, 'MetalLight')
    for q in range(3): p.torno([(0.026, 0.27), (0.022, 0.305)], ('HullRed', 'ClothBlack', 'ClothBlack')[q], 10, (-0.28 + q * 0.09, 0.74, 0), 'z')
    p.bloco(0.12, 0.7, 0.27, 0.3, 0.78, 0.292, 'ToxicGlow', em='g')
    p.prisma([(-0.32, 0.85), (0.28, 0.85), (0.28, 0.9), (-0.1, 1.42), (-0.32, 1.42)], 'x', -0.38, 0.38, 'PlasterMint', encolhe=0.012)
    a = math.degrees(math.atan2(0.38, 0.52))
    with p.frame(0, 1.16, 0.09, 0, -a):
        p.bloco(-0.33, -0.28, -0.012, 0.33, 0.28, 0.014, 'ClothBlack', 0.006)
        for y in (-0.23, 0.23): p.torno([(0.034, -0.29), (0.034, 0.29)], 'EyeWhite', 12, (0, y, 0.03), 'x')
        for y in (-0.23, 0.23):
            for s in (-1, 1): p.torno([(0.042, 0), (0.042, 0.018)], 'MetalLight', 10, (s * 0.3 - 0.009, y, 0.03), 'x')
        p.bloco(-0.26, -0.23, 0.01, 0.26, 0.23, 0.036, 'Paper')
        for q in range(3):
            pts = [(-0.17 + q * 0.17 + 0.05 * math.sin(k * 1.3 + q * 2) * (1.4 if q == 1 and 3 < k < 7 else 0.5), -0.19 + k * 0.032) for k in range(12)]
            risco(p, pts[::-1], 0.007, 0.042, ('HullRed', 'ClothNavy', 'PaintGreen')[q])
            fim = pts[-1]
            p.barra((fim[0], fim[1], 0.05), (fim[0] + 0.06, 0.2, 0.062), 0.009, 0.009, 'MetalLight')
        p.bloco(-0.28, 0.185, 0.05, 0.28, 0.205, 0.072, 'SteelGrayDark')


@mer('rack_servidor', 0.62, 0.92, 2.02, frente=0.7, variantes=2)
def rackServidor(p, rng, i): velha(p, rng, ZM_tecnica.servidor, cor='MechaGray' if i else 'ClothBlack')


@mer('console_controle', 2.40, 0.82, 1.33, frente=0.9)
def consoleControle(p, rng, i): velha(p, rng, ZM_tecnica.painel_controle, w=2.4, ligado=True, modulos=('tela', 'medidores', 'luzes', 'registro'), tela='CoreBlue')


@mer('monitor_parede', 0.54, 0.55, 0.59, onde='parede', solido=None)
def monitorParede(p, rng, i):
    p.bloco(-0.09, 0.32, 0, 0.09, 0.56, 0.02, 'MetalDark')
    p.cano([(0, 0.44, 0.01), (0, 0.44, 0.1), (0, 0.4, 0.2)], 0.022, 'MetalDark', 8)
    with p.frame(0, 0.22, 0.3, 0, 12):
        p.aneis([[(sx * a, sy * b, z) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for z, a, b in ((-0.22, 0.15, 0.12), (0.0, 0.265, 0.2), (0.18, 0.27, 0.205))], 'KhakiLight')
        for x0, y0, x1, y1 in ((-0.27, -0.205, 0.27, -0.13), (-0.27, 0.165, 0.27, 0.205), (-0.27, -0.13, -0.225, 0.165), (0.225, -0.13, 0.27, 0.165)): p.bloco(x0, y0, 0.17, x1, y1, 0.205, 'KhakiLight')
        p.bloco(-0.226, -0.131, 0.17, 0.226, 0.166, 0.188, 'TrinitDark')
        for q in range(4): p.bloco(-0.19, 0.11 - q * 0.05, 0.18, (0.12, 0.02, 0.16, -0.04)[q], 0.126 - q * 0.05, 0.195, 'ToxicGlow', em='g')
        for q in range(3): p.torno([(0.013, 0.2), (0.011, 0.218)], 'ClothBlack', 8, (0.1 + q * 0.045, -0.17, 0), 'z')
        p.bloco(-0.21, -0.18, 0.2, -0.19, -0.16, 0.212, 'LightBladeRed', em='g')


familias = dict(
    escritorio=['mesa_escritorio', 'cadeira_escritorio', 'cadeira_simples', 'arquivo_aco', 'estante_aco', 'balcao_recepcao', 'sofa', 'bebedouro', 'maquina_cafe', 'lixeira', 'planta_vaso', 'cofre_pequeno', 'ventilador_teto', 'quadro_avisos', 'quadro_negro', 'quadro_branco', 'mapa_parede', 'relogio_ponto', 'relogio_parede'],
    laboratorio=['bancada_lab', 'bancada_pia', 'capela_exaustao', 'armario_vidro', 'tanque_amostra', 'maca', 'carrinho_lab', 'console_controle', 'registrador', 'rack_servidor', 'geladeira_lab', 'cilindros_gas', 'microscopio', 'centrifuga', 'osciloscopio', 'monitor_parede'])

if __name__ == '__main__': oficina(__file__, familias)
