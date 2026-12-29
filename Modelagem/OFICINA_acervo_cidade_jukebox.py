from OFICINA_acervo_forma_lazer import *


@cid('com_jukebox', 1.00, 0.66, 1.56, 'jukebox de arco com tubos de bolha acesos, discos e botões', frente=0.7, luz=(0, 0.95, 0.6), variantes=2)
@esmalta
def jukebox(p, rng, i):
    madeira, viva = (('WoodDark', 'Neon'), ('HullRed', 'LumeCyan'))[i]
    n = 18
    arco = lambda r, y=0.99, k=n: [(math.cos(math.pi * q / k) * r, y + math.sin(math.pi * q / k) * r * 1.13) for q in range(k + 1)]
    contorno = lambda r, base=0.08: [(r, base), (r, 0.5)] + arco(r) + [(-r, 0.5), (-r, base)]
    fora_ = contorno(0.47)
    linhas = [[(x * e, 0.09 + (y - 0.09) * (1 - (1 - e) * 0.7), z) for x, y in fora_] for e, z in ((0.94, -0.3), (0.985, -0.28), (1.0, -0.24), (1.0, 0.14), (0.985, 0.18), (0.95, 0.2))]
    p.aneis(linhas, madeira, liso=True)
    macio(p, -0.5, 0, -0.32, 0.5, 0.1, 0.26, 'SteelGrayDark', 0.06, 0.02, 3)
    macio(p, -0.485, 0.09, -0.3, 0.485, 0.13, 0.24, 'Gold', 0.05, 0.012, 3, 1)
    tubo(p, [(x, y, 0.2) for x, y in contorno(0.455, 0.14)], 0.018, 'Gold', 7)
    cores = ('LightBladeGreen', 'LightBladeGreen', 'HotSpark', 'HotSpark', 'ClothOrange', 'LightBladeRed', 'LightBladeRed', 'ClothOrange', 'HotSpark', 'HotSpark')
    tubao = [(0.405, 0.2), (0.405, 0.5), (0.405, 0.76)] + arco(0.405, 0.99, 12) + [(-0.405, 0.76), (-0.405, 0.5), (-0.405, 0.2)]
    m = len(tubao) - 1
    for q in range(m): tubo(p, [(*tubao[q], 0.215), (*tubao[q + 1], 0.215)], 0.034, cores[min(q, m - 1 - q) * len(cores) // (m // 2 + 2)], 9, em='g', tampas=(False, False))
    for q in (0, 2, 5, 9, 12, 15, m):
        if q > m: continue
        x, y = tubao[q]
        bolha(p, (x, y, 0.215), 0.042, 'Gold', 10, 6)
    tubo(p, [(x, y, 0.21) for x, y in contorno(0.352, 0.14)], 0.014, viva, 6, em='g')
    vidro_ = [(0.33, 0.83)] + arco(0.33, 0.98, 12) + [(-0.33, 0.83)]
    p.prisma(vidro_, 'z', 0.19, 0.206, 'VeilDeep')
    for q in range(9):
        a = math.radians(20 + 17.5 * q)
        p.prisma([(math.cos(a - 0.05) * 0.08, 0.95 + math.sin(a - 0.05) * 0.08), (math.cos(a - 0.05) * 0.29, 0.95 + math.sin(a - 0.05) * 0.33), (math.cos(a + 0.05) * 0.29, 0.95 + math.sin(a + 0.05) * 0.33), (math.cos(a + 0.05) * 0.08, 0.95 + math.sin(a + 0.05) * 0.08)][::-1], 'z', 0.203, 0.212, 'TorchGlow', em='g')
    for q in range(11): tor(p, [(0.105, -0.0035), (0.105, 0.0035)], 'Black', 18, (-0.2 + q * 0.04, 0.97, 0.225), 'x'), tor(p, [(0.036, -0.0045), (0.036, 0.0045)], ('ClothRed', 'ClothYellow', 'ClothBlue')[q % 3], 10, (-0.2 + q * 0.04, 0.97, 0.225), 'x')
    tubo(p, [(-0.25, 0.97, 0.225), (0.25, 0.97, 0.225)], 0.01, 'SteelGrayLight', 7)
    for s in (-1, 1): tor(p, [(0.05, s * 0.235), (0.05, s * 0.25), (0.03, s * 0.262)], 'Gold', 12, (0, 0.97, 0.225), 'x')
    tubo(p, [(0.24, 1.17, 0.215), (0.1, 1.2, 0.235), (0.04, 1.09, 0.235)], 0.008, 'SteelGrayLight', 6, 0.05)
    with p.frame(0, 0.74, 0.25, 0, -40):
        macio(p, -0.33, -0.075, -0.05, 0.33, 0.085, 0.02, 'SteelGrayLight', 0.03, 0.01, 3, eixo='z')
        for q in range(8):
            x = -0.305 + q * 0.0775
            for k in range(2): cx(p, x, 0.012 + k * 0.032, 0.018, x + 0.068, 0.038 + k * 0.032, 0.0235, ('PlasterCream', 'EyeWhite')[k], 0), cx(p, x + 0.008, 0.023 + k * 0.032, 0.0232, x + 0.055, 0.028 + k * 0.032, 0.0246, 'ClothRed', 0)
        for q in range(12): macio(p, -0.305 + q * 0.0515, -0.052, 0.018, -0.265 + q * 0.0515, -0.02, 0.034, ('ClothRed', 'EyeWhite')[q % 2], 0.006, 0.004, 1, 1, eixo='z')
    grade = [(0.31, 0.16), (0.31, 0.5), (0.2, 0.6), (-0.2, 0.6), (-0.31, 0.5), (-0.31, 0.16)]
    p.prisma(grade, 'z', 0.19, 0.206, 'BrassDark')
    alto = lambda x: 0.6 if abs(x) < 0.2 else 0.6 - (abs(x) - 0.2) * 0.91
    for q in range(11):
        x = -0.28 + q * 0.056
        tubo(p, [(x, 0.17, 0.212), (x, alto(x) - 0.012, 0.212)], 0.0115, 'SteelGrayLight', 6)
    for a in range(6):
        t = math.radians(60 * a + 30)
        p.prisma([(math.cos(t) * 0.03, 0.37 + math.sin(t) * 0.03), (math.cos(t - 0.3) * 0.09, 0.37 + math.sin(t - 0.3) * 0.1), (math.cos(t) * 0.14, 0.37 + math.sin(t) * 0.16), (math.cos(t + 0.3) * 0.09, 0.37 + math.sin(t + 0.3) * 0.1)], 'z', 0.215, 0.234, 'Gold')
    tor(p, [(0.045, 0.22), (0.045, 0.24), (0.02, 0.25)], 'HullRed', 14, (0, 0.37, 0), 'z')
    macio(p, -0.3, 0.2, -0.312, 0.3, 0.62, -0.296, 'BarkDark', 0.02, 0.006, 2, 1, eixo='z')
    for q in range(6): cx(p, -0.24, 0.27 + q * 0.05, -0.32, 0.24, 0.29 + q * 0.05, -0.31, 'ClothBlack', 0)
    macio(p, -0.12, 0.72, -0.31, 0.12, 0.84, -0.296, 'SteelGrayLight', 0.01, 0.004, 2, 1, eixo='z')
