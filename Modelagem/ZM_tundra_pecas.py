from ZM_molde import *


def parafusos(p, pts, eixo='z', r=0.014, cor='MetalLight'):
    for c in pts: p.torno([(r, 0.0), (r, 0.008), (r * 0.6, 0.014)], cor, 6, c, eixo, (False, True))


@peca
def mimico(p, rng, w=7.2, h=2.7, ligado=True):
    d = 0.5
    p.bloco(-w / 2, 0, -d / 2, w / 2, 0.12, d / 2 - 0.05, 'MetalDark')
    p.bloco(-w / 2, 0.12, -d / 2, w / 2, h, d / 2 - 0.06, 'PlasterMint')
    p.bloco(-w / 2 - 0.05, h, -d / 2, w / 2 + 0.05, h + 0.09, d / 2 + 0.03, 'LabTeal', 0.012)
    n = round(w / 1.2)
    for i in range(n + 1):
        x = -w / 2 + i * w / n
        x = max(-w / 2 + 0.025, min(w / 2 - 0.025, x))
        if abs(x) < 1.1: continue
        p.bloco(x - 0.025, 0.12, d / 2 - 0.07, x + 0.025, h - 0.002, d / 2 - 0.02, 'LabTeal', 0.006)
    z = d / 2 - 0.06
    passo = 0.14
    raio = 0.98
    cy = 1.5
    p.torno([(1.12, 0.0), (1.12, 0.03), (1.06, 0.05), (1.03, 0.05), (1.03, 0.012)], 'MetalPlateDark', 28, (0, cy, z), 'z', (False, True))
    m = int(raio / passo)
    for i in range(-m, m + 1):
        for j in range(-m, m + 1):
            q = math.hypot(i, j) * passo
            if q > raio - 0.04: continue
            x, y = i * passo, cy + j * passo
            falha = math.hypot(i - 1.2, j + 1) < 2.9
            tinta = 'LightBladeRed' if falha and rng.random() < 0.8 else rng.choice(('ToxicGlow', 'CoreBlue', 'ToxicGlow', 'HotSpark', 'EyeWhite'))
            aceso = ligado and (falha or rng.random() < 0.34)
            apagado = {'LightBladeRed': 'CharMouth', 'ToxicGlow': 'PaintGreen', 'CoreBlue': 'ClothNavy', 'HotSpark': 'KhakiDark', 'EyeWhite': 'KhakiLight'}[tinta]
            p.bloco(x - 0.056, y - 0.056, z + 0.004, x + 0.056, y + 0.056, z + 0.034, tinta if aceso else apagado, em='g' if aceso else 'k')
    for lado in (-1, 1):
        x0, x1 = (-w / 2 + 0.1, -1.3) if lado < 0 else (1.3, w / 2 - 0.1)
        colunas = max(1, round((x1 - x0) / 1.05))
        passo_x = (x1 - x0) / colunas
        for i in range(colunas):
            x = x0 + (i + 0.5) * passo_x
            p.bloco(x - passo_x / 2 + 0.07, 1.72, z - 0.004, x + passo_x / 2 - 0.07, 2.5, z + 0.012, 'KhakiLight', 0.004)
            for a in range(3):
                for b in range(2):
                    c = (x + (a - 1) * passo_x * 0.27, 1.92 + b * 0.37, z + 0.012)
                    p.torno([(0.125, 0.0), (0.125, 0.022), (0.108, 0.03)], 'ClothBlack', 12, c, 'z', (False, True))
                    p.disco((c[0], c[1], c[2] + 0.032), 0.1, 'EyeWhite', 12)
                    giro = math.radians(rng.uniform(20, 160))
                    p.barra((c[0], c[1] - 0.03, c[2] + 0.038), (c[0] + math.cos(giro) * 0.085, c[1] - 0.03 + math.sin(giro) * 0.085, c[2] + 0.038), 0.01, 0.006, 'HullRed' if rng.random() < 0.4 else 'Black')
            p.bloco(x - passo_x / 2 + 0.07, 1.02, z - 0.004, x + passo_x / 2 - 0.07, 1.62, z + 0.012, 'MetalPlateDark', 0.004)
            for a in range(5):
                for b in range(3):
                    xx, yy = x + (a - 2) * passo_x * 0.17, 1.12 + b * 0.2
                    aceso = ligado and rng.random() < 0.3
                    p.bloco(xx - 0.05, yy - 0.04, z + 0.008, xx + 0.05, yy + 0.04, z + 0.03, rng.choice(('HotSpark', 'LightBladeRed', 'ToxicGlow')) if aceso else rng.choice(('KhakiDark', 'CharMouth', 'PaintGreen')), em='g' if aceso else 'k')
            p.bloco(x - passo_x / 2 + 0.09, 0.2, z - 0.004, x + passo_x / 2 - 0.09, 0.9, z + 0.014, 'PlasterMint', 0.006)
            for b in range(4): p.bloco(x - 0.2, 0.62 + b * 0.05, z + 0.008, x + 0.2, 0.638 + b * 0.05, z + 0.022, 'Black')
            p.torno([(0.022, 0.0), (0.022, 0.05)], 'MetalLight', 8, (x + passo_x / 2 - 0.16, 0.5, z + 0.012), 'z', (False, True))
    p.texto('REATOR 4', (0, h - 0.14, z + 0.012), 0.12, 'LabTeal')
    p.solido(-w / 2, 0, -d / 2, w / 2, h + 0.08, d / 2)
    p.bloco(-2.28, 0.925, z - 0.004, -1.34, 0.965, z + 0.4, 'LabTeal', 0.01)
    for x in (-2.16, -1.46): p.barra((x, 0.72, z), (x, 0.925, z + 0.3), 0.03, 0.03, 'MetalPlateDark')
    p.ponto('aviso', -1.8, 0.967, z + 0.21)


@peca
def quadro_eletrico(p, rng, n=3, abertos=(), cor='SteelGrayLight', ligado=True, h=2.1, tensao='6 kV'):
    w, d = 0.8, 0.62
    x0 = -n * w / 2
    p.bloco(x0 + 0.02, 0, -d / 2 + 0.03, -x0 - 0.02, 0.1, d / 2 - 0.06, 'MetalDark')
    p.bloco(x0 - 0.03, h, -d / 2, -x0 + 0.03, h + 0.07, d / 2 + 0.03, 'MetalPlateDark', 0.012)
    for i in range(n):
        x = x0 + (i + 0.5) * w
        if i in abertos:
            e = 0.02
            for a, b, c, dd, f, g_ in ((-w / 2, 0.1, -d / 2, -w / 2 + e, h, d / 2), (w / 2 - e, 0.1, -d / 2, w / 2, h, d / 2), (-w / 2 + e, 0.1, -d / 2, w / 2 - e, h, -d / 2 + e), (-w / 2 + e, 0.1, -d / 2 + e, w / 2 - e, 0.12, d / 2), (-w / 2 + e, h - e, -d / 2 + e, w / 2 - e, h, d / 2)): p.bloco(x + a, b, c, x + dd, f, g_, 'SteelGrayDark')
            for q in range(3):
                xx = x + (q - 1) * 0.2
                p.barra((xx, 0.3, -0.12), (xx, h - 0.15, -0.12), 0.045, 0.012, 'Brass')
                for y in (0.7, 1.35): p.torno([(0.05, -0.05), (0.06, -0.03), (0.045, -0.01), (0.06, 0.01), (0.045, 0.03), (0.05, 0.05)], 'CharMouth', 9, (xx, y, -0.2), 'z')
                p.bloco(xx - 0.05, 0.98, -0.1, xx + 0.05, 1.16, 0.06, 'ClothBlack', 0.01)
            with p.frame(x - w / 2 + 0.012, 0.12, d / 2 + 0.012, -112):
                p.bloco(0, 0, -0.012, w - 0.03, h - 0.16, 0.012, cor, 0.005)
                p.bloco(0.1, 1.2, -0.03, w - 0.13, 1.6, -0.011, 'MetalPlateDark', 0.004)
        else:
            p.bloco(x - w / 2, 0.1, -d / 2, x + w / 2, h, d / 2 - 0.03, cor)
            p.bloco(x - w / 2 + 0.015, 0.13, d / 2 - 0.032, x + w / 2 - 0.015, h - 0.03, d / 2, cor)
            z = d / 2
            p.bloco(x - 0.27, 1.62, z - 0.004, x + 0.27, 1.95, z + 0.01, 'MetalDark')
            for q in range(3):
                p.torno([(0.066, 0.0), (0.06, 0.02)], 'ClothBlack', 8, (x + (q - 1) * 0.165, 1.82, z + 0.008), 'z', (False, True))
                p.disco((x + (q - 1) * 0.165, 1.82, z + 0.035), 0.05, 'EyeWhite', 8)
                a = math.radians(rng.uniform(20, 160))
                p.face([(x + (q - 1) * 0.165 + math.cos(a + g_) * r_, 1.8 + math.sin(a + g_) * r_, z + 0.042) for g_, r_ in ((-1.57, 0.004), (0.0, 0.046), (1.57, 0.004))], 'HullRed')
                aceso = ligado and rng.random() < 0.6
                p.bloco(x + (q - 1) * 0.165 - 0.018, 1.657, z + 0.004, x + (q - 1) * 0.165 + 0.018, 1.693, z + 0.022, ('LightBladeRed', 'HotSpark', 'ToxicGlow')[q] if aceso else ('CharMouth', 'KhakiDark', 'PaintGreen')[q], em='g' if aceso else 'k')
            p.bloco(x - 0.09, 1.1, z - 0.004, x + 0.09, 1.42, z + 0.022, 'ClothBlack')
            sobe = rng.choice((-1, 1))
            p.barra((x, 1.26, z + 0.02), (x, 1.26 + sobe * 0.13, z + 0.1), 0.03, 0.022, 'HullRed')
            for q in range(3): p.bloco(x - 0.22, 0.3 + q * 0.07, z - 0.002, x + 0.22, 0.32 + q * 0.07, z + 0.012, 'MetalDark')
            p.bloco(x + w / 2 - 0.1, 0.8, z - 0.002, x + w / 2 - 0.07, 1.0, z + 0.034, 'MetalLight')
            p.bloco(x - 0.13, 1.5, z - 0.002, x + 0.13, 1.575, z + 0.007, 'Hazard')
            p.texto(tensao, (x, 1.538, z + 0.009), 0.045, 'Black')
    p.solido(x0, 0, -d / 2, -x0, h + 0.07, d / 2)


@peca
def estante_baterias(p, rng, n=6, faltam=(), vaza=False):
    w, d = 0.34, 0.5
    x0 = -n * w / 2
    for x in (x0 - 0.05, 0.0, -x0 + 0.05):
        for z in (-0.24, 0.24): p.bloco(x - 0.022, 0, z - 0.022, x + 0.022, 1.02, z + 0.022, 'PaintGreen', 0.004)
        for y in (0.2, 0.92): p.bloco(x - 0.018, y - 0.03, -0.22, x + 0.018, y + 0.01, 0.22, 'PaintGreen')
    for y in (0.21, 0.93):
        for z in (-0.17, 0.17): p.bloco(x0 - 0.08, y, z - 0.04, -x0 + 0.08, y + 0.035, z + 0.04, 'WoodDark')
        for i in range(n):
            if (i, y > 0.5) in faltam: continue
            x = x0 + (i + 0.5) * w
            b = y + 0.035
            p.bloco(x - 0.14, b, -0.2, x + 0.14, b + 0.34, 0.2, 'ClothBlack')
            p.bloco(x - 0.125, b + 0.05, 0.192, x + 0.125, b + 0.29, 0.207, 'KhakiLight')
            p.bloco(x - 0.112, b + 0.062, 0.19, x + 0.115, b + 0.05 + 0.24 * rng.uniform(0.3, 0.9), 0.215, 'ToxicDark' if vaza and i % 3 == 0 else 'LabTeal')
            p.bloco(x - 0.15, b + 0.34, -0.21, x + 0.15, b + 0.37, 0.21, 'MetalDark')
            for q, cor in ((-0.12, 'HullRed'), (0.12, 'ClothNavy')): p.torno([(0.024, 0.0), (0.02, 0.05)], cor, 6, (x, b + 0.37, q), 'y', (False, True))
            if i < n - 1 and (i + 1, y > 0.5) not in faltam: p.barra((x, b + 0.4, 0.12 if i % 2 else -0.12), (x + w, b + 0.4, 0.12 if i % 2 else -0.12), 0.035, 0.012, 'Brass')
    p.solido(x0 - 0.08, 0, -0.27, -x0 + 0.08, 1.36, 0.27)


@peca
def balcao_recepcao(p, rng, w=4.6, cor='WoodLight', texto='RECEPÇÃO'):
    d = 0.8
    p.bloco(-w / 2 + 0.04, 0, -d / 2 + 0.1, w / 2 - 0.04, 0.09, d / 2 - 0.08, 'MetalDark')
    p.bloco(-w / 2, 0.09, d / 2 - 0.12, w / 2, 1.06, d / 2 - 0.06, cor)
    n = round(w / 0.76)
    for i in range(n):
        x = -w / 2 + (i + 0.5) * w / n
        p.bloco(x - w / n / 2 + 0.03, 0.14, d / 2 - 0.066, x + w / n / 2 - 0.03, 1.0, d / 2 - 0.035, 'WoodDark', 0.01)
        p.bloco(x - w / n / 2 + 0.09, 0.22, d / 2 - 0.04, x + w / n / 2 - 0.09, 0.92, d / 2 - 0.02, cor, 0.006)
    p.bloco(-w / 2 - 0.05, 1.06, d / 2 - 0.36, w / 2 + 0.05, 1.12, d / 2 + 0.04, 'Marble', 0.012)
    p.bloco(-w / 2, 0.72, -d / 2 + 0.02, w / 2, 0.76, d / 2 - 0.12, cor, 0.006)
    for x in (-w / 2, -w / 6, w / 6, w / 2 - 0.04): p.bloco(x, 0.09, -d / 2 + 0.06, x + 0.04, 0.72, d / 2 - 0.12, 'WoodDark')
    for s in (-1, 1): p.bloco(s * w / 2 - (0.05 if s > 0 else 0), 0.76, -d / 2 + 0.06, s * w / 2 + (0.05 if s < 0 else 0), 1.06, d / 2 - 0.12, 'WoodDark')
    p.texto(texto, (0, 0.58, d / 2 - 0.013), 0.2, 'Brass')
    p.solido(-w / 2 - 0.05, 0, d / 2 - 0.36, w / 2 + 0.05, 1.12, d / 2 + 0.04)
    p.solido(-w / 2, 0, -d / 2, w / 2, 0.76, d / 2 - 0.36)
    p.ponto('computador', -w * 0.22, 0.76, -0.14)
    p.ponto('livro', w * 0.18, 1.122, d / 2 - 0.16)
    p.ponto('mesa', w * 0.25, 0.762, -0.16)


@peca
def catraca(p, rng, quebrada=False, cor='SteelGrayLight'):
    p.bloco(-0.13, 0, -0.55, 0.13, 0.05, 0.55, 'MetalDark', 0.01)
    p.bloco(-0.11, 0.05, -0.52, 0.11, 0.92, 0.52, cor, 0.02)
    p.bloco(-0.135, 0.92, -0.56, 0.135, 0.98, 0.56, 'MetalPlateDark', 0.015)
    for z in (-0.3, 0.3): p.bloco(0.1, 0.2, z - 0.14, 0.119, 0.7, z + 0.14, 'SteelGrayDark', 0.005)
    p.bloco(-0.07, 0.98, 0.3, 0.07, 1.02, 0.46, 'ClothBlack', 0.008)
    p.bloco(-0.03, 1.018, 0.35, 0.03, 1.026, 0.41, 'LightBladeRed', em='g')
    with p.frame(0.12, 0.84, 0, 90):
        p.torno([(0.09, 0.0), (0.09, 0.05), (0.05, 0.09)], 'MetalLight', 10, (0, 0, 0), 'z')
        for i in range(3):
            if quebrada and i == 0: continue
            a = math.tau * i / 3 + 0.5236 + (0.4 if quebrada else 0)
            p.cano([(math.cos(a) * 0.03, math.sin(a) * 0.03, 0.06), (math.cos(a) * 0.12, math.sin(a) * 0.12 - 0.02, 0.18), (math.cos(a) * 0.17, math.sin(a) * 0.17 - 0.04, 0.5)], 0.016, 'MetalLight', 7, 0.04)
    p.solido(-0.13, 0, -0.55, 0.13, 1.0, 0.55)


@peca
def mesa_cantina(p, rng, w=2.0, cor='PlasterMint', banco='JumpOrange', posta=2):
    h = 0.76
    p.caixa((0, h - 0.02, 0), (w, 0.04, 0.8), cor, 0.012)
    p.caixa((0, h - 0.055, 0), (w - 0.2, 0.03, 0.62), 'MetalPlateDark')
    for x in (-w * 0.32, w * 0.32):
        p.barra((x, 0.03, 0), (x, h - 0.07, 0), 0.07, 0.07, 'MetalPlateDark', 0.008)
        p.bloco(x - 0.03, 0, -0.66, x + 0.03, 0.045, 0.66, 'MetalPlateDark', 0.008)
        for s in (-1, 1):
            p.barra((x, 0.045, s * 0.62), (x, 0.42, s * 0.62), 0.045, 0.045, 'MetalPlateDark')
            p.barra((x, 0.3, 0.0), (x, 0.3, s * 0.62), 0.035, 0.035, 'MetalPlateDark')
    for s in (-1, 1): p.caixa((0, 0.44, s * 0.62), (w - 0.1, 0.045, 0.3), banco, 0.014)
    livres = [(x, z) for x in (-w * 0.32, 0.0, w * 0.32) for z in (-0.2, 0.2)]
    rng.shuffle(livres)
    for x, z in livres[:posta]:
        p.bloco(x - 0.19, h, z - 0.14, x + 0.19, h + 0.018, z + 0.14, 'SteelGrayLight', 0.006)
        p.torno([(0.055, 0.018), (0.095, 0.036), (0.09, 0.036), (0.05, 0.026)], 'EyeWhite', 12, (x - 0.06, h, z), 'y', (False, True))
        p.torno([(0.032, 0.018), (0.038, 0.1), (0.032, 0.1), (0.03, 0.03)], 'LabTeal', 9, (x + 0.12, h, z - 0.05), 'y', (False, True))
        p.barra((x + 0.07, h + 0.024, z + 0.07), (x + 0.16, h + 0.024, z + 0.09), 0.014, 0.006, 'MetalLight')
    p.solido(-w / 2, 0, -0.4, w / 2, h, 0.4)
    for s in (-1, 1): p.solido(-w / 2 + 0.05, 0, s * 0.62 - 0.15, w / 2 - 0.05, 0.46, s * 0.62 + 0.15)
    p.ponto('tampo', 0, h + 0.002, 0)


@peca
def balcao_cozinha(p, rng, w=4.0, cubas=4):
    d = 0.85
    p.bloco(-w / 2 + 0.05, 0, -d / 2 + 0.08, w / 2 - 0.05, 0.12, d / 2 - 0.1, 'MetalDark')
    p.bloco(-w / 2, 0.12, -d / 2, w / 2, 0.84, d / 2 - 0.02, 'SteelGrayLight', 0.01)
    n = round(w / 0.7)
    for i in range(n):
        x = -w / 2 + (i + 0.5) * w / n
        p.bloco(x - w / n / 2 + 0.025, 0.17, d / 2 - 0.024, x + w / n / 2 - 0.025, 0.78, d / 2, 'WinterShade', 0.006)
        p.bloco(x - 0.1, 0.66, d / 2 - 0.004, x + 0.1, 0.685, d / 2 + 0.02, 'MetalPlateDark', 0.005)
    passo = (w - 0.3) / cubas
    p.bloco(-w / 2 - 0.02, 0.84, d / 2 - 0.2, w / 2 + 0.02, 0.88, d / 2 + 0.02, 'MetalLight', 0.008)
    p.bloco(-w / 2 - 0.02, 0.84, -d / 2 - 0.02, w / 2 + 0.02, 0.88, -d / 2 + 0.14, 'MetalLight', 0.008)
    for i in range(cubas + 1):
        x = -w / 2 + 0.15 + i * passo
        a, b = (-w / 2 - 0.02, x + 0.04) if i == 0 else (x - 0.04, w / 2 + 0.02) if i == cubas else (x - 0.04, x + 0.04)
        p.bloco(a, 0.84, -d / 2 + 0.14, b, 0.88, d / 2 - 0.2, 'MetalLight')
    for i in range(cubas):
        x = -w / 2 + 0.15 + (i + 0.5) * passo
        a = passo / 2 - 0.04
        p.bloco(x - a, 0.843, -d / 2 + 0.14, x + a, 0.848 + 0.012, d / 2 - 0.2, ('Meat', 'DryBush', 'ToxicDark', 'KhakiLight')[i % 4])
        if i % 2 == 0: p.cano([(x + 0.05, 0.86, 0), (x + 0.12, 0.98, 0.06), (x + 0.2, 1.12, 0.12)], 0.01, 'MetalLight', 5)
    for x in (-w / 2 + 0.1, 0, w / 2 - 0.1): p.cano([(x, 0.88, d / 2 - 0.12), (x, 1.32, d / 2 - 0.12), (x, 1.36, d / 2 - 0.42)], 0.016, 'MetalLight', 7, 0.05)
    p.bloco(-w / 2 + 0.1, 1.34, d / 2 - 0.46, w / 2 - 0.1, 1.352, d / 2 - 0.1, 'Glass', em='v')
    for q in (0.0, 0.1, 0.2): p.cano([(-w / 2, 0.8, d / 2 + 0.08 + q), (w / 2, 0.8, d / 2 + 0.08 + q)], 0.012, 'MetalLight', 6)
    for x in (-w / 2 + 0.2, 0, w / 2 - 0.2): p.bloco(x - 0.02, 0.76, d / 2 - 0.01, x + 0.02, 0.79, d / 2 + 0.32, 'MetalPlateDark')
    p.solido(-w / 2, 0, -d / 2, w / 2, 0.88, d / 2 + 0.3)


@peca
def relogio_parede(p, rng, hora=3, minuto=12, r=0.26, cor='LabTeal', quebrado=False):
    p.torno([(r, 0.0), (r, 0.05), (r - 0.02, 0.07), (r - 0.035, 0.07), (r - 0.04, 0.045)], cor, 24, (0, 0, 0), 'z', (True, True))
    p.disco((0, 0, 0.052), r - 0.042, 'EyeWhite', 24)
    for i in range(12):
        a = math.tau * i / 12
        t = 0.05 if i % 3 == 0 else 0.028
        q = r - 0.055
        p.barra((math.sin(a) * (q - t), math.cos(a) * (q - t), 0.058), (math.sin(a) * q, math.cos(a) * q, 0.058), 0.012, 0.006, 'Black')
    for v, comp, larg, cor2 in (((hora % 12 + minuto / 60) / 12, 0.55, 0.02, 'Black'), (minuto / 60, 0.78, 0.013, 'Black'), (0.62, 0.8, 0.005, 'HullRed')):
        a = math.tau * v
        z = 0.063 if comp < 0.6 else 0.068 if comp < 0.79 else 0.073
        p.barra((-math.sin(a) * 0.03, math.cos(a) * -0.03, z), (-math.sin(a) * (r - 0.05) * comp, math.cos(a) * (r - 0.05) * comp, z), larg, 0.004, cor2)
    p.torno([(0.016, 0.055), (0.012, 0.08)], 'HullRed', 8, (0, 0, 0), 'z', (False, True))


@peca
def bandeja(p, rng, l=3.0, w=0.4, cabos=5, haste=0.5, solta=False):
    for s in (-1, 1): p.bloco(-l / 2, 0, s * w / 2 - 0.01, l / 2, 0.07, s * w / 2 + 0.01, 'MetalPlate')
    n = max(2, round(l / 0.35))
    for i in range(n): p.bloco(-l / 2 + (i + 0.5) * l / n - 0.02, 0.0, -w / 2 + 0.01, -l / 2 + (i + 0.5) * l / n + 0.02, 0.016, w / 2 - 0.01, 'MetalPlate')
    cores = ('ClothBlack', 'Rubber', 'HullRed', 'ClothBlack', 'ClothNavy', 'KhakiDark', 'Rubber')
    for i in range(cabos):
        z = (i - (cabos - 1) / 2) * (w - 0.09) / max(1, cabos)
        r = rng.uniform(0.016, 0.028)
        p.cano([(-l / 2, 0.02 + r, z), (-l / 6, 0.022 + r, z + rng.uniform(-0.015, 0.015)), (l / 6, 0.022 + r, z + rng.uniform(-0.015, 0.015)), (l / 2, 0.02 + r, z)], r, cores[i % len(cores)], 6)
    if haste > 0:
        m = max(1, round(l / 1.6))
        for i in range(m):
            x = -l / 2 + (i + 0.5) * l / m
            for s in (-1, 1): p.cano([(x, -0.02, s * (w / 2 + 0.035)), (x, haste, s * (w / 2 + 0.035))], 0.007, 'MetalLight', 5)
            p.bloco(x - 0.02, -0.03, -w / 2 - 0.06, x + 0.02, 0.0, w / 2 + 0.06, 'MetalPlateDark')


@peca
def suporte_cabos(p, rng, l=3.0, niveis=4, h=2.2, d=0.5, cai=False):
    n = max(2, round(l / 1.0) + 1)
    for i in range(n):
        x = -l / 2 + 0.04 + i * (l - 0.08) / (n - 1)
        p.bloco(x - 0.03, 0, -d / 2, x + 0.03, h, -d / 2 + 0.06, 'MetalPlateDark')
        p.bloco(x - 0.06, 0, -d / 2 - 0.0, x + 0.06, 0.02, -d / 2 + 0.16, 'MetalPlateDark')
        for q in range(niveis):
            y = 0.35 + q * (h - 0.6) / max(1, niveis - 1)
            p.bloco(x - 0.018, y - 0.045, -d / 2 + 0.06, x + 0.018, y, d / 2, 'MetalPlateDark')
    cores = ('ClothBlack', 'Rubber', 'ClothBlack', 'HullRed', 'ClothNavy', 'KhakiDark', 'PaintGreen')
    for q in range(niveis):
        y = 0.35 + q * (h - 0.6) / max(1, niveis - 1)
        m = rng.randint(4, 6)
        for i in range(m):
            r = rng.uniform(0.02, 0.036)
            z = -d / 2 + 0.1 + (i + 0.5) * (d - 0.14) / m
            pts = [(-l / 2, y + r, z)]
            for t in range(1, 6):
                u = t / 6
                cede = 0.05 * abs(math.sin(u * math.pi * (n - 1))) * rng.uniform(0.3, 1.0)
                pts.append((-l / 2 + l * u, y + r - cede * 0.4 + 0.004, z))
            pts.append((l / 2, y + r, z))
            p.cano(pts, r, rng.choice(cores), 6)
    p.solido(-l / 2, 0, -d / 2, l / 2, h, d / 2 - 0.05)


@peca
def ventilador(p, rng, r=1.35, cor='MetalPlateDark', giro=12, parado=True):
    d = 0.7
    lado = r + 0.22
    for s in (-1, 1):
        p.bloco(-lado, s * lado - 0.07 + lado, -d / 2, lado, s * lado + 0.07 + lado, d / 2, cor, 0.015)
        p.bloco(s * lado - 0.07, 0.07, -d / 2, s * lado + 0.07, lado * 2 - 0.07, d / 2, cor, 0.015)
    c = (0, lado, 0)
    p.torno([(r, -d / 2 + 0.04), (r + 0.1, -d / 2 + 0.04), (r + 0.1, d / 2 - 0.04), (r, d / 2 - 0.04), (r, -d / 2 + 0.04)], lambda i, s: 'MetalDark' if i == 3 else 'LabTeal', 28, c, 'z', (False, False))
    p.torno([(0.05, -0.2), (0.24, -0.16), (0.26, 0.1), (0.2, 0.2), (0.06, 0.24)], 'HullRed', 14, c, 'z')
    for i in range(5):
        a = math.radians(giro) + math.tau * i / 5
        with p.frame(0, lado, 0, 0, 0, math.degrees(a)):
            linhas = [[(-0.1, 0.2, 0.05), (0.1, 0.2, -0.05)], [(-0.22, r * 0.55, 0.08), (0.16, r * 0.55, -0.06)], [(-0.3, r - 0.08, 0.07), (0.14, r - 0.05, -0.03)]]
            p.folha([[q for q in linha] for linha in linhas], 'SteelGrayLight', 0.022, False)
    for s in (-1, 1):
        p.barra((-r, lado + s * 0.0, -d / 2 + 0.1), (r, lado + s * 0.0, -d / 2 + 0.1), 0.07, 0.05, cor) if s > 0 else p.barra((0, lado - r, -d / 2 + 0.1), (0, lado + r, -d / 2 + 0.1), 0.05, 0.05, cor)
    for i in range(1, 5):
        q = r * i / 4.6
        p.cano([(math.cos(math.tau * s / 20) * q, lado + math.sin(math.tau * s / 20) * q, d / 2 - 0.09) for s in range(20)], 0.009, 'MetalLight', 4, fechado=True, liso=False)
    for i in range(8):
        a = math.tau * i / 8
        p.barra((math.cos(a) * 0.1, lado + math.sin(a) * 0.1, d / 2 - 0.075), (math.cos(a) * (r + 0.03), lado + math.sin(a) * (r + 0.03), d / 2 - 0.075), 0.014, 0.012, 'MetalLight')
    p.solido(-lado, 0, -d / 2, lado, lado * 2 + 0.07, d / 2)


@peca
def trafo(p, rng, cor='LabTeal', ligado=True):
    p.bloco(-1.05, 0, -0.62, 1.05, 0.14, 0.62, 'ConcreteDark', 0.02)
    for z in (-0.4, 0.4): p.bloco(-0.95, 0.14, z - 0.05, 0.95, 0.24, z + 0.05, 'MetalDark')
    p.bloco(-0.78, 0.24, -0.42, 0.78, 1.56, 0.42, cor, 0.03)
    p.bloco(-0.84, 1.56, -0.48, 0.84, 1.66, 0.48, cor, 0.02)
    parafusos(p, [(-0.75 + i * 0.25, 1.66, s * 0.44) for i in range(7) for s in (-1, 1)], 'y')
    for s in (-1, 1):
        for i in range(8):
            z = -0.35 + i * 0.1
            p.bloco(s * 0.78 if s > 0 else -1.02, 0.42, z - 0.014, 1.02 if s > 0 else -0.78, 1.42, z + 0.014, cor)
        for y in (0.42, 1.4): p.cano([(s * 0.98, y, -0.38), (s * 0.98, y, 0.38)], 0.04, 'MetalPlateDark', 8)
    for i in range(3):
        x = (i - 1) * 0.5
        perfil = [(0.1, 1.66), (0.1, 1.74)]
        for q in range(5): perfil += [(0.06, 1.76 + q * 0.09), (0.12, 1.785 + q * 0.09), (0.12, 1.8 + q * 0.09), (0.06, 1.83 + q * 0.09)]
        perfil += [(0.045, 2.24), (0.045, 2.3)]
        p.torno(perfil, 'CharMouth', 12, (x, 0, 0))
        p.torno([(0.07, 2.3), (0.07, 2.38), (0.03, 2.4)], 'Brass', 10, (x, 0, 0))
    p.cano([(-0.62, 1.95, -0.32), (0.62, 1.95, -0.32)], 0.15, cor, 14)
    for x in (-0.4, 0.4): p.bloco(x - 0.03, 1.66, -0.4, x + 0.03, 1.86, -0.24, 'MetalPlateDark')
    p.bloco(-0.3, 0.6, 0.42, 0.3, 1.2, 0.5, 'SteelGrayLight', 0.012)
    for q in range(2):
        p.torno([(0.085, 0.0), (0.085, 0.015), (0.07, 0.025)], 'ClothBlack', 12, (-0.12 + q * 0.24, 1.03, 0.5), 'z', (False, True))
        p.disco((-0.12 + q * 0.24, 1.03, 0.532), 0.062, 'EyeWhite', 12)
        p.barra((-0.12 + q * 0.24, 1.02, 0.537), (-0.12 + q * 0.24 + 0.03, 1.06, 0.537), 0.007, 0.004, 'HullRed')
    for q in range(3): p.torno([(0.022, 0.0), (0.022, 0.016), (0.014, 0.022)], ('ToxicGlow', 'CoreBlue', 'CoreBlue')[q] if ligado else 'PaintGreen', 8, (-0.1 + q * 0.1, 0.82, 0.5), 'z', (False, True), em='g' if ligado else 'k')
    p.bloco(-0.16, 0.65, 0.498, 0.16, 0.74, 0.508, 'Hazard', 0.002)
    p.solido(-1.05, 0, -0.62, 1.05, 1.7, 0.62)
    p.solido(-0.65, 1.6, -0.45, 0.65, 2.4, 0.15)
    for i in range(3): p.ponto('fase%d' % i, (i - 1) * 0.5, 2.38, 0)


@peca
def arco_descon(p, rng, w=1.9, h=2.35, ligado=True):
    for s in (-1, 1):
        p.bloco(s * w / 2 - 0.07, 0, -0.22, s * w / 2 + 0.07, h, 0.22, 'LabWhite', 0.02)
        p.bloco(s * w / 2 - 0.09, 0, -0.25, s * w / 2 + 0.09, 0.12, 0.25, 'LabTeal', 0.01)
        for y in (0.5, 0.95, 1.4, 1.85):
            p.torno([(0.035, 0.0), (0.03, 0.03), (0.014, 0.05)], 'MetalLight', 9, (s * (w / 2 - 0.068), y, 0), 'x', (False, True)) if s < 0 else p.torno([(0.014, -0.05), (0.03, -0.03), (0.035, 0.0)], 'MetalLight', 9, (s * (w / 2 - 0.068), y, 0), 'x', (True, False))
        p.bloco(s * w / 2 - 0.012 - (0.06 if s > 0 else -0.06), 0.2, 0.216, s * w / 2 + 0.012 - (0.06 if s > 0 else -0.06), h - 0.15, 0.232, 'CoreBlue' if ligado else 'ClothNavy', em='g' if ligado else 'k')
    p.bloco(-w / 2 - 0.07, h, -0.24, w / 2 + 0.07, h + 0.2, 0.24, 'LabWhite', 0.02)
    p.bloco(-w / 2 + 0.1, h + 0.04, 0.236, w / 2 - 0.1, h + 0.16, 0.25, 'LabTeal', 0.004)
    p.texto('DESCONTAMINAÇÃO', (0, h + 0.1, 0.253), 0.075, 'EyeWhite', largura=w - 0.3)
    for x in (-0.5, 0, 0.5): p.torno([(0.07, 0.0), (0.05, -0.03), (0.02, -0.04)][::-1], 'MetalLight', 10, (x, h, 0), 'y', (True, False))
    for s in (-1, 1): p.solido(s * w / 2 - 0.08, 0, -0.24, s * w / 2 + 0.08, h, 0.24)


@peca
def extintor(p, rng, caixa=False):
    if caixa:
        p.bloco(-0.32, -0.4, 0, 0.32, 0.4, 0.2, 'HullRed', 0.015)
        p.bloco(-0.26, -0.34, 0.196, 0.26, 0.34, 0.208, 'EyeWhite', 0.004)
        p.bloco(-0.22, -0.3, 0.204, 0.22, 0.12, 0.214, 'SteelGrayDark')
        p.texto('INCÊNDIO', (0, 0.24, 0.211), 0.07, 'HullRed')
        p.bloco(0.2, -0.05, 0.208, 0.235, 0.08, 0.235, 'MetalLight', 0.005)
        return
    p.bloco(-0.03, 0.12, 0, 0.03, 0.22, 0.05, 'MetalDark')
    p.torno([(0.05, -0.32), (0.085, -0.3), (0.085, 0.14), (0.06, 0.2), (0.03, 0.22), (0.03, 0.27)], 'HullRed', 12, (0, 0, 0.13))
    p.bloco(-0.05, -0.12, 0.196, 0.05, 0.06, 0.2175, 'EyeWhite')
    p.barra((0, 0.28, 0.1), (0, 0.33, 0.24), 0.03, 0.016, 'ClothBlack')
    p.barra((0, 0.255, 0.1), (0, 0.255, 0.22), 0.026, 0.014, 'MetalLight')
    p.cano([(0.02, 0.25, 0.13), (0.11, 0.2, 0.15), (0.12, 0.0, 0.15), (0.11, -0.14, 0.15)], 0.012, 'ClothBlack', 6, 0.05)


@peca
def cartaz(p, rng, texto='AURORA', sub='', cor='LabTeal', letra='EyeWhite', w=0.7, h=1.0, desenho='sol', torto=0.0, moldura=True):
    if moldura: p.bloco(-w / 2 - 0.03, -h / 2 - 0.03, 0, w / 2 + 0.03, h / 2 + 0.03, 0.02, 'WoodDark', 0.006)
    z = 0.026 if moldura else 0.008
    p.bloco(-w / 2, -h / 2, 0.01 if moldura else 0.0, w / 2, h / 2, z, cor)
    z += 0.0062
    y = h * 0.12
    if desenho == 'sol':
        p.disco((0, y, z), w * 0.22, 'BlossomYellow', 18)
        for i in range(12):
            a = math.tau * i / 12
            p.face([(math.cos(a + q) * w * r_, y + math.sin(a + q) * w * r_, z) for q, r_ in ((-0.09, 0.26), (0.09, 0.26), (0.0, 0.42))], 'BlossomYellow')
    elif desenho == 'atomo':
        for i in range(3):
            pts = []
            for s in range(24):
                a = math.tau * s / 24
                u, v = math.cos(a) * w * 0.38, math.sin(a) * w * 0.13
                b = math.pi * i / 3
                pts.append((u * math.cos(b) - v * math.sin(b), y + u * math.sin(b) + v * math.cos(b)))
            for s in range(24):
                a, b = pts[s], pts[(s + 1) % 24]
                dx, dy = b[0] - a[0], b[1] - a[1]
                c = math.hypot(dx, dy)
                nx, ny = -dy / c * 0.008, dx / c * 0.008
                p.face([(a[0] - nx, a[1] - ny, z), (b[0] - nx, b[1] - ny, z), (b[0] + nx, b[1] + ny, z), (a[0] + nx, a[1] + ny, z)], letra)
        p.disco((0, y, z + 0.0062), w * 0.07, 'HullRed', 12)
    elif desenho == 'olho':
        p.disco((0, y, z), w * 0.36, letra, 20, achata=0.55)
        p.disco((0, y, z + 0.006), w * 0.17, 'ClothNavy', 16)
        p.disco((0, y, z + 0.012), w * 0.08, 'Black', 12)
    elif desenho == 'torre':
        for x, s in ((-w * 0.17, 0.8), (w * 0.14, 1.0)):
            p.face([(x + w * 0.16 * s, y - h * 0.2, z), (x + w * 0.1 * s, y + h * 0.05 * s, z), (x + w * 0.12 * s, y + h * 0.18 * s, z), (x - w * 0.12 * s, y + h * 0.18 * s, z), (x - w * 0.1 * s, y + h * 0.05 * s, z), (x - w * 0.16 * s, y - h * 0.2, z)][::-1], letra)
    p.texto(texto, (0, -h * 0.27, z), h * 0.1, letra, largura=w - 0.08)
    if sub: p.texto(sub, (0, -h * 0.4, z), h * 0.05, letra, largura=w - 0.08)


@peca
def armario_rele(p, rng, n=3, ligado=True, aberto=()):
    w, d, h = 0.9, 0.5, 2.1
    x0 = -n * w / 2
    p.bloco(x0 + 0.02, 0, -d / 2 + 0.02, -x0 - 0.02, 0.1, d / 2 - 0.06, 'MetalDark')
    for i in range(n):
        x = x0 + (i + 0.5) * w
        p.bloco(x - w / 2, 0.1, -d / 2, x + w / 2, h, d / 2 - 0.08, 'PlasterMint')
        z = d / 2 - 0.08
        for a, b, c, e in ((-w / 2, 0.1, -w / 2 + 0.05, h), (w / 2 - 0.05, 0.1, w / 2, h), (-w / 2 + 0.05, 0.1, w / 2 - 0.05, 0.34), (-w / 2 + 0.05, h - 0.12, w / 2 - 0.05, h)): p.bloco(x + a, b, z - 0.002, x + c, e, z + 0.08, 'LabTeal')
        for q in range(6):
            y = 0.5 + q * 0.26
            p.bloco(x - w / 2 + 0.05, y - 0.1, z - 0.002, x + w / 2 - 0.05, y - 0.085, z + 0.05, 'MetalLight')
            for k in range(5):
                if rng.random() < 0.12: continue
                xx = x + (k - 2) * 0.15
                p.bloco(xx - 0.055, y - 0.085, z - 0.002, xx + 0.055, y + 0.07, z + 0.045, rng.choice(('ClothBlack', 'ClothBlack', 'KhakiLight')))
                aceso = ligado and rng.random() < 0.22
                p.bloco(xx - 0.012, y + 0.03, z + 0.043, xx + 0.012, y + 0.05, z + 0.052, rng.choice(('LightBladeRed', 'ToxicGlow', 'HotSpark')) if aceso else 'MetalLight', em='g' if aceso else 'k')
        if i not in aberto: p.bloco(x - w / 2 + 0.05, 0.34, z + 0.062, x + w / 2 - 0.05, h - 0.12, z + 0.068, 'Glass', em='v')
    p.bloco(x0 - 0.03, h, -d / 2, -x0 + 0.03, h + 0.06, d / 2 + 0.02, 'LabTeal')
    p.solido(x0, 0, -d / 2, -x0, h + 0.06, d / 2)


@peca
def canteiro(p, rng, w=2.4, d=1.0, viva=True, neve=False):
    h = 0.55
    for s in (-1, 1):
        p.bloco(-w / 2, 0, s * d / 2 - 0.05, w / 2, h, s * d / 2 + 0.05, 'Concrete', 0.015)
        p.bloco(s * w / 2 - 0.05, 0, -d / 2 + 0.05, s * w / 2 + 0.05, h, d / 2 - 0.05, 'Concrete', 0.015)
    n, m = 7, 4
    linhas = [[(-w / 2 + 0.04 + (w - 0.08) * j / n, h - 0.07 + 0.05 * noise.noise(Vector((j * 0.7, i * 0.9, w))) , -d / 2 + 0.04 + (d - 0.08) * i / m) for j in range(n + 1)] for i in range(m + 1)]
    for i in range(m):
        for j in range(n): p.face([linhas[i][j], linhas[i + 1][j], linhas[i + 1][j + 1], linhas[i][j + 1]], 'Soil')
    if neve:
        for i in range(max(2, round(w / 1.1))): p.bola((-w / 2 + 0.4 + rng.random() * (w - 0.8), h - 0.07, rng.uniform(-0.2, 0.2) * d), (rng.uniform(0.28, 0.5), 0.09, rng.uniform(0.16, 0.24) * d), 'Snow', 1, chao=-0.02)
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.ponto('terra', 0, h - 0.06, 0)


@peca
def planta_mutante(p, rng, h=2.0, folhas=8, cor='RotFlesh', brilha=True, flor=True):
    caule = [(0, -0.04, 0)]
    for i in range(1, 7): caule.append((0.12 * math.sin(i * 1.3) * i / 6, h * i / 6, 0.12 * math.cos(i * 1.7) * i / 6))
    p.cano(caule, [0.07, 0.062, 0.055, 0.048, 0.04, 0.034, 0.028], 'RotFleshDark', 7)
    for i in range(5):
        a = math.tau * i / 5 + rng.random()
        p.cano([(0, 0.05, 0), (math.cos(a) * 0.14, 0.08, math.sin(a) * 0.14), (math.cos(a) * 0.3, -0.03, math.sin(a) * 0.3)], [0.04, 0.03, 0.01], 'RotFleshDark', 5)
    for i in range(folhas):
        t = 0.2 + 0.72 * i / folhas
        k = t * 6
        a0, a1 = Vector(caule[int(k)]), Vector(caule[min(6, int(k) + 1)])
        base = a0.lerp(a1, k - int(k))
        a = i * 2.4 + rng.uniform(-0.3, 0.3)
        comp = h * rng.uniform(0.24, 0.36) * (1.2 - t * 0.6)
        larg = comp * 0.28
        d = Vector((math.cos(a), 0, math.sin(a)))
        s = Vector((-d.z, 0, d.x))
        linhas = []
        for q, (u, y, l) in enumerate(((0.0, 0.0, 0.12), (0.3, 0.16, 0.8), (0.62, 0.14, 1.0), (0.86, -0.02, 0.6), (1.0, -0.16, 0.06))):
            c = base + d * comp * u + Vector((0, comp * y, 0))
            linhas.append([tuple(c - s * larg * l), tuple(c + Vector((0, -larg * 0.22 * l, 0))), tuple(c + s * larg * l)])
        p.folha(linhas, rng.choice((cor, 'ToxicDark', 'RotFleshDark', cor)), 0.012, True, avesso='RotFleshDark')
    if flor:
        topo = Vector(caule[-1])
        for i in range(6):
            a = math.tau * i / 6
            d = Vector((math.cos(a), 0, math.sin(a)))
            s = Vector((-d.z, 0, d.x))
            linhas = []
            for u, y, l in ((0.02, 0.0, 0.03), (0.13, 0.12, 0.1), (0.22, 0.16, 0.08), (0.28, 0.1, 0.01)):
                c = topo + d * u + Vector((0, y, 0))
                linhas.append([tuple(c - s * l), tuple(c + s * l)])
            p.folha(linhas, 'BlossomPinkDark', 0.012, True, avesso='RotFlesh')
        if brilha: p.bola(tuple(topo + Vector((0, 0.09, 0))), (0.08, 0.1, 0.08), 'ToxicGlow', 1, em='g')
    if brilha:
        for i in range(4):
            k = 1.2 + i * 1.1
            q = Vector(caule[int(k)]).lerp(Vector(caule[int(k) + 1]), k - int(k))
            a = i * 1.9
            p.bola((q.x + math.cos(a) * 0.055, q.y, q.z + math.sin(a) * 0.055), 0.035, 'ToxicGlow', 0, em='g')


@peca
def vagao_plataforma(p, rng, w=2.5, l=7.0):
    p.bloco(-w / 2, 0.92, -l / 2, w / 2, 1.1, l / 2, 'Rust', 0.02)
    n = round(l / 0.5)
    for i in range(n): p.bloco(-w / 2 + 0.06, 1.1, -l / 2 + i * l / n + 0.015, w / 2 - 0.06, 1.14, -l / 2 + (i + 1) * l / n - 0.015, 'PlankDark' if i % 3 else 'WoodDark')
    for s in (-1, 1):
        p.bloco(s * (w / 2 - 0.25) - 0.08, 0.68, -l / 2 + 0.1, s * (w / 2 - 0.25) + 0.08, 0.92, l / 2 - 0.1, 'MetalDark')
        for i in range(5): p.bloco(s * w / 2 - 0.03, 1.1, -l / 2 + 0.35 + i * (l - 0.7) / 4 - 0.04, s * w / 2 + 0.03, 1.62, -l / 2 + 0.35 + i * (l - 0.7) / 4 + 0.04, 'MetalPlateDark')
        p.barra((s * (w / 2 - 0.18), 0.8, -l / 2), (s * (w / 2 - 0.18), 0.8, -l / 2 - 0.01), 0.1, 0.1, 'MetalDark')
    for e in (-1, 1):
        for q in (-0.75, 0.75):
            z = e * (l / 2 - 1.45) + q
            for s in (-1, 1): p.torno([(0.1, -0.07), (0.42, -0.07), (0.42, 0.03), (0.47, 0.03), (0.47, 0.07), (0.1, 0.07)] if s < 0 else [(0.1, -0.07), (0.47, -0.07), (0.47, -0.03), (0.42, -0.03), (0.42, 0.07), (0.1, 0.07)], 'MetalDark', 18, (s * 0.76, 0.42 + 0.0, z), 'x')
            p.cano([(-0.85, 0.42, z), (0.85, 0.42, z)], 0.07, 'MetalPlateDark', 8)
        for s in (-1, 1):
            p.bloco(s * 0.93 - 0.05, 0.42, e * (l / 2 - 1.45) - 0.95, s * 0.93 + 0.05, 0.62, e * (l / 2 - 1.45) + 0.95, 'MetalPlateDark', 0.015)
            for q in (-0.75, 0.75): p.bloco(s * 0.93 - 0.08, 0.3, e * (l / 2 - 1.45) + q - 0.12, s * 0.93 + 0.08, 0.54, e * (l / 2 - 1.45) + q + 0.12, 'MetalDark', 0.02)
        for s in (-0.8, 0.8):
            p.cano([(s, 0.8, e * l / 2), (s, 0.8, e * (l / 2 + 0.3))], 0.06, 'MetalPlateDark', 8)
            p.torno([(0.18, 0.0), (0.2, 0.03), (0.2, 0.06)] if e > 0 else [(0.2, -0.06), (0.2, -0.03), (0.18, 0.0)], 'MetalDark', 14, (s, 0.8, e * (l / 2 + 0.3)), 'z')
    p.solido(-w / 2, 0.3, -l / 2, w / 2, 1.14, l / 2)
    p.ponto('deque', 0, 1.14, 0)


@peca
def pingentes(p, rng, l=2.0, n=9, maior=0.7):
    for i in range(n):
        x = -l / 2 + (i + rng.uniform(0.2, 0.8)) * l / n
        h = maior * rng.uniform(0.25, 1.0)
        r = 0.03 + h * 0.05
        p.torno([(0.003, -h), (r * 0.5, -h * 0.5), (r, 0.0), (r * 1.3, 0.03)], 'Ice' if i % 3 else 'GlacierIce', 6, (x, 0, rng.uniform(-0.03, 0.03)), liso=True)


@peca
def reboco(p, rng, w=1.4, h=1.0, tijolo=True, cor='StoneDust'):
    def borda(q, z):
        m = 13
        return [(math.cos(math.tau * i / m) * w / 2 * q * fase[i], math.sin(math.tau * i / m) * h / 2 * q * fase[i], z) for i in range(m)]
    fase = [rng.uniform(0.7, 1.05) for _ in range(13)]
    p.aneis([borda(1.0, 0.0), borda(0.97, 0.007)], cor, (False, True))
    if not tijolo: return
    p.aneis([borda(0.8, 0.006), borda(0.78, 0.013)], 'Brick', (False, True))
    linhas = int(h * 0.6 / 0.11)
    for j in range(linhas):
        y = -h * 0.3 + (j + 0.5) * 0.11
        meia = w / 2 * 0.6 * math.sqrt(max(0.0, 1 - (y / (h * 0.42)) ** 2))
        x = -meia
        while x < meia - 0.12:
            c = min(rng.uniform(0.18, 0.24), meia - x)
            if c > 0.08: p.bloco(x, y - 0.045, 0.012, x + c - 0.014, y + 0.045, 0.019, rng.choice(('Brick', 'TimberRed', 'RoofTileDark')))
            x += c


@peca
def bancada(p, rng, w=2.2, d=0.8, morsa=True, painel=True):
    h = 0.9
    p.bloco(-w / 2, h - 0.07, -d / 2, w / 2, h, d / 2, 'WoodLight', 0.012)
    for x in (-w / 2 + 0.08, w / 2 - 0.08):
        for z in (-d / 2 + 0.08, d / 2 - 0.08): p.bloco(x - 0.045, 0, z - 0.045, x + 0.045, h - 0.012, z + 0.045, 'WoodDark', 0.006)
    p.bloco(-w / 2 + 0.05, 0.24, -d / 2 + 0.05, w / 2 - 0.05, 0.28, d / 2 - 0.08, 'PlankDark')
    p.bloco(-w / 2 + 0.15, h - 0.2, d / 2 - 0.1, w / 2 - 0.15, h - 0.07, d / 2 - 0.05, 'WoodDark')
    for x in (-w / 4, w / 4): p.bloco(x - 0.09, h - 0.15, d / 2 - 0.055, x + 0.09, h - 0.125, d / 2 - 0.025, 'MetalLight', 0.004)
    p.bloco(-0.35, 0.28, -0.15, 0.05, 0.52, 0.2, 'HullRed', 0.02)
    p.bloco(0.25, 0.28, -0.2, 0.75, 0.6, 0.2, 'KhakiDark', 0.01)
    if morsa:
        x = w / 2 - 0.35
        p.bloco(x - 0.08, h, d / 2 - 0.3, x + 0.08, h + 0.05, d / 2 - 0.08, 'MetalPlateDark', 0.01)
        p.bloco(x - 0.07, h + 0.05, d / 2 - 0.29, x + 0.07, h + 0.19, d / 2 - 0.21, 'MetalPlateDark', 0.012)
        p.bloco(x - 0.07, h + 0.05, d / 2 - 0.15, x + 0.07, h + 0.19, d / 2 - 0.08, 'MetalPlateDark', 0.012)
        p.cano([(x, h + 0.1, d / 2 - 0.08), (x, h + 0.1, d / 2 + 0.06)], 0.018, 'MetalLight', 7)
        p.cano([(x - 0.09, h + 0.1, d / 2 + 0.05), (x + 0.09, h + 0.1, d / 2 + 0.05)], 0.01, 'MetalLight', 6)
    if painel:
        z = -d / 2
        p.bloco(-w / 2 + 0.05, h - 0.03, z, w / 2 - 0.05, h + 0.95, z + 0.03, 'PlankLight', 0.008)
        for i in range(7):
            x = -w / 2 + 0.24 + i * (w - 0.48) / 6
            y = h + 0.8
            tipo = i % 4
            p.torno([(0.008, 0.0), (0.008, 0.05)], 'MetalDark', 6, (x, y, z + 0.03), 'z', (False, True))
            if tipo == 0:
                p.bloco(x - 0.014, y - 0.32, z + 0.034, x + 0.014, y + 0.02, z + 0.056, 'WoodDark', 0.004)
                p.bloco(x - 0.06, y - 0.36, z + 0.03, x + 0.06, y - 0.3, z + 0.066, 'MetalPlateDark', 0.006)
            elif tipo == 1:
                p.bloco(x - 0.012, y - 0.3, z + 0.036, x + 0.012, y + 0.02, z + 0.05, 'MetalLight', 0.003)
                for s in (-1, 1): p.bloco(x + s * 0.024 - 0.011, y - 0.36, z + 0.036, x + s * 0.024 + 0.011, y - 0.29, z + 0.05, 'MetalLight', 0.003)
            elif tipo == 2:
                p.bloco(x - 0.018, y - 0.13, z + 0.032, x + 0.018, y + 0.02, z + 0.064, 'HullRed', 0.008)
                p.bloco(x - 0.007, y - 0.34, z + 0.04, x + 0.007, y - 0.13, z + 0.054, 'MetalLight')
            else:
                p.torno([(0.05, 0.002), (0.07, 0.002), (0.07, 0.02), (0.05, 0.02), (0.05, 0.002)], 'JumpOrange', 12, (x, y - 0.08, z + 0.034), 'z', (False, False))
    p.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    p.ponto('tampo', -w * 0.2, h + 0.002, 0.05)


@peca
def banco_saguao(p, rng, n=4, cor='LabTeal'):
    w = n * 0.58
    p.bloco(-w / 2, 0.3, -0.06, w / 2, 0.36, 0.06, 'MetalPlateDark', 0.008)
    for x in (-w / 2 + 0.25, w / 2 - 0.25):
        p.bloco(x - 0.03, 0.03, -0.04, x + 0.03, 0.3, 0.04, 'MetalPlateDark')
        p.bloco(x - 0.035, 0, -0.26, x + 0.035, 0.03, 0.26, 'MetalPlateDark', 0.008)
    for i in range(n):
        x = -w / 2 + (i + 0.5) * w / n
        perfil = [(0.24, 0.44), (0.22, 0.475), (-0.14, 0.45), (-0.2, 0.5), (-0.3, 0.88), (-0.33, 0.88), (-0.235, 0.47), (-0.16, 0.41), (0.2, 0.43)]
        p.prisma(perfil, 'x', x - 0.25, x + 0.25, cor if (i + n) % 5 else 'JumpOrange')
        p.bloco(x - 0.12, 0.355, -0.1, x + 0.12, 0.44, 0.1, 'MetalDark')
    p.casco([(s * w / 2, y, z) for s in (-1, 1) for y, z in ((0, 0.24), (0, -0.3), (0.47, 0.24), (0.88, -0.33), (0.88, -0.28))])


@peca
def tambor_roupa(p, rng, cor='Hazard', cheio=True):
    p.torno([(0.27, 0.0), (0.29, 0.03), (0.32, 0.78), (0.35, 0.8), (0.35, 0.85), (0.31, 0.85), (0.29, 0.6)], cor, 14, (0, 0, 0), 'y', (True, True))
    p.bloco(-0.12, 0.42, 0.296, 0.12, 0.6, 0.325, 'EyeWhite', 0.004)
    p.trevo((0, 0.51, 0.328), 0.07, 'Black')
    if cheio:
        for i in range(5):
            a = i * 1.3
            p.almofada((math.cos(a) * 0.1, 0.82 + 0.05 * (i % 3), math.sin(a) * 0.1), 0.34, 0.14, 0.3, ('HazmatSuit', 'LabWhite', 'ClothOlive', 'HazmatSuit', 'LabWhite')[i], (math.degrees(a), 0, rng.uniform(-14, 14)))
    p.solido(-0.3, 0, -0.3, 0.3, 0.85, 0.3)


@peca
def cabides(p, rng, w=1.8, n=6, cor='HazmatSuit', vazios=(2,)):
    p.bloco(-w / 2, -0.06, 0, w / 2, 0.06, 0.025, 'WoodDark', 0.006)
    for i in range(n):
        x = -w / 2 + (i + 0.5) * w / n
        p.cano([(x, 0.02, 0.02), (x, 0.02, 0.09), (x, 0.055, 0.105)], 0.009, 'MetalLight', 5)
        p.cano([(x, -0.03, 0.02), (x, -0.05, 0.08), (x, -0.02, 0.095)], 0.009, 'MetalLight', 5)
        if i in vazios: continue
        l = w / n * 0.42
        s = rng.uniform(0.92, 1.05)
        linhas = [[(x - l * 0.25, 0.0, 0.09), (x, 0.035, 0.1), (x + l * 0.25, 0.0, 0.09)], [(x - l * 0.8, -0.1, 0.07), (x, -0.07, 0.15), (x + l * 0.8, -0.1, 0.07)], [(x - l * 0.95, -0.45, 0.06), (x, -0.45, 0.17), (x + l * 0.95, -0.45, 0.06)], [(x - l * 0.75, -0.85 * s, 0.06), (x, -0.85 * s, 0.15), (x + l * 0.75, -0.85 * s, 0.06)], [(x - l * 0.8, -1.35 * s, 0.05), (x, -1.38 * s, 0.13), (x + l * 0.8, -1.35 * s, 0.05)]]
        p.folha([[q for q in linha[::-1]] for linha in linhas], cor, 0.03, True)
        for q in (-1, 1): p.cano([(x + q * l * 0.8, -0.12, 0.085), (x + q * l * 1.05, -0.4, 0.09), (x + q * l * 0.98, -0.72, 0.1)], [0.055, 0.05, 0.04], cor, 7)


@peca
def carretel(p, rng, r=0.7, w=0.7, deitado=False):
    for s in (-1, 1): p.torno([(r, -0.035), (r, 0.035)], 'PlankLight', 18, (0, r, s * (w / 2 - 0.035)), 'z')
    p.torno([(r * 0.78, -w / 2 + 0.07), (r * 0.78, w / 2 - 0.07)], 'Rubber', 18, (0, r, 0), 'z', (False, False))
    for i in range(6): p.torno([(r * 0.79, -0.03), (r * 0.815, 0.0), (r * 0.79, 0.03)], 'ClothBlack', 18, (0, r, -w / 2 + 0.13 + i * (w - 0.26) / 5), 'z', (False, False))
    for s in (-1, 1): p.torno([(0.09, -0.05), (0.09, 0.05)], 'MetalDark', 10, (0, r, s * (w / 2 - 0.02)), 'z')
    if deitado: p.tomba(0, 90, 0)
    if deitado: p.solido(-r, 0, -r, r, w, r)
    else: p.casco([(math.cos(math.tau * i / 10) * r, r + math.sin(math.tau * i / 10) * r, z) for i in range(10) for z in (-w / 2, w / 2)])


@peca
def poca(p, rng, r=1.0, cor='CoreBlue', borda='WaterDeep', brilha=False, achata=0.8):
    m = 16
    fase = [1 + 0.16 * math.sin(2 * math.tau * i / m + rng.random()) + rng.uniform(-0.08, 0.08) for i in range(m)]
    anel = lambda q, y: [(math.cos(math.tau * i / m) * r * q * fase[i], y, math.sin(math.tau * i / m) * r * q * fase[i] * achata) for i in range(m)]
    p.aneis([anel(1.0, -0.004), anel(0.96, 0.008), anel(0.72, 0.012)], borda, (False, False), True)
    p.aneis([anel(0.72, 0.012), anel(0.4, 0.014), anel(0.02, 0.014)], cor, (False, True), True, em='g' if brilha else 'c')


@peca
def entulho(p, rng, r=1.4, n=16, maior=0.6, ferro=3, cores=('Concrete', 'ConcreteDark', 'StoneDust', 'Brick')):
    feitos = []
    for i in range(n):
        t = i / n
        s = maior * (1 - 0.72 * t) * rng.uniform(0.8, 1.15)
        a, q = rng.random() * math.tau, r * math.sqrt(rng.random()) * (0.45 + 0.55 * t)
        x, z = math.cos(a) * q, math.sin(a) * q
        base = sum(max(0.0, (f[2] * 0.5) * (1 - math.hypot(x - f[0], z - f[1]) / (f[2] * 0.8))) for f in feitos if math.hypot(x - f[0], z - f[1]) < f[2] * 0.8)
        dims = (s, s * rng.uniform(0.22, 0.5), s * rng.uniform(0.6, 1.0))
        p.caixa((x, base + dims[1] * 0.42, z), dims, rng.choice(cores), min(dims) * 0.14, (rng.uniform(0, 360), rng.uniform(-22, 22), rng.uniform(-22, 22)))
        feitos.append((x, z, s))
    for i in range(ferro):
        x, z, s = feitos[i]
        a = rng.random() * math.tau
        p.cano([(x, 0.02, z), (x + math.cos(a) * 0.15, maior * 0.7, z + math.sin(a) * 0.15), (x + math.cos(a) * 0.5, maior * 1.1, z + math.sin(a) * 0.4)], 0.014, 'Rust', 5, 0.1)
    pts = []
    for i in range(10):
        a = math.tau * i / 10
        pts += [(math.cos(a) * r * 0.8, 0, math.sin(a) * r * 0.8), (math.cos(a) * r * 0.35, maior * 0.5, math.sin(a) * r * 0.35)]
    p.casco(pts)


@peca
def calha(p, rng, acesa=True, haste=0.1, cor='Flash', alcance=9.0, forca=2.0, pisca=0.0, w=1.4, vel=1.5):
    for s in (-1, 1): p.bloco(s * w * 0.32 - 0.012, -haste, -0.012, s * w * 0.32 + 0.012, 0.0, 0.012, 'MetalDark')
    perfil = [(-0.15, -haste - 0.1), (-0.13, -haste - 0.03), (-0.07, -haste), (0.07, -haste), (0.13, -haste - 0.03), (0.15, -haste - 0.1), (0.13, -haste - 0.095), (0.055, -haste - 0.05), (-0.055, -haste - 0.05), (-0.13, -haste - 0.095)]
    p.prisma(perfil, 'x', -w / 2, w / 2, 'WinterShade')
    for s in (-1, 1): p.torno([(0.022, -w / 2 + 0.05), (0.022, w / 2 - 0.05)], cor if acesa else 'ClothGray', 6, (0, -haste - 0.075, s * 0.045), 'x', em='g' if acesa else 'k')
    for q in (-1, 0, 1): p.bloco(q * w * 0.3 - 0.008, -haste - 0.108, -0.135, q * w * 0.3 + 0.008, -haste - 0.098, 0.135, 'WinterShade')
    if acesa: p.luz(0, -haste - 0.75, 0, cor, alcance, forca, pisca, vel)


@peca
def maquina_fita(p, rng, n=3, ligado=True, cor='LabWhite', base='LabTeal'):
    w, d, h = 0.86, 0.74, 1.9
    x0 = -n * w / 2
    p.bloco(x0 + 0.02, 0, -d / 2 + 0.03, -x0 - 0.02, 0.09, d / 2 - 0.05, 'MetalDark')
    for i in range(n):
        x = x0 + (i + 0.5) * w
        p.bloco(x - w / 2 + 0.006, 0.09, -d / 2, x + w / 2 - 0.006, h, d / 2 - 0.03, cor, 0.015)
        z = d / 2 - 0.03
        p.bloco(x - w / 2 + 0.02, 0.12, z - 0.004, x + w / 2 - 0.02, 0.62, z + 0.02, base, 0.006)
        for q in range(4): p.bloco(x - 0.26, 0.28 + q * 0.06, z + 0.016, x + 0.26, 0.3 + q * 0.06, z + 0.028, 'MetalDark')
        if (i + n) % 3 != 1:
            p.bloco(x - 0.37, 0.72, z - 0.004, x + 0.37, 1.62, z + 0.008, 'MetalDark')
            for s in (-1, 1):
                p.torno([(0.17, 0.0), (0.17, 0.014)], 'SteelGrayLight', 16, (x + s * 0.185, 1.38, z + 0.03), 'z', (True, True))
                p.torno([(0.12, 0.0), (0.12, 0.012)], 'WoodDark', 14, (x + s * 0.185, 1.38, z + 0.043), 'z', (False, True))
                p.torno([(0.045, 0.0), (0.045, 0.022)], 'HullRed' if s < 0 else 'LabTeal', 8, (x + s * 0.185, 1.38, z + 0.043), 'z', (False, True))
                p.torno([(0.02, 0.0), (0.02, 0.05)], 'MetalLight', 7, (x + s * 0.09, 1.05, z + 0.006), 'z', (False, True))
                p.torno([(0.03, 0.0), (0.03, 0.03)], 'MetalDark', 8, (x + s * 0.185, 1.38, z + 0.004), 'z', (False, False))
            p.bloco(x - 0.07, 0.95, z + 0.004, x + 0.07, 1.02, z + 0.06, 'MetalLight', 0.006)
            p.bloco(x - 0.35, 0.76, z + 0.004, x - 0.12, 0.92, z + 0.016, 'WoodDark')
            p.bloco(x + 0.12, 0.76, z + 0.004, x + 0.35, 0.92, z + 0.016, 'WoodDark')
        else:
            p.bloco(x - 0.36, 0.74, z - 0.004, x + 0.36, 1.6, z + 0.012, 'KhakiLight', 0.005)
            for a in range(8):
                for b in range(6):
                    aceso = ligado and rng.random() < 0.34
                    p.bloco(x + (a - 3.5) * 0.08 - 0.02, 1.0 + b * 0.09, z + 0.004, x + (a - 3.5) * 0.08 + 0.02, 1.04 + b * 0.09, z + 0.026, rng.choice(('HotSpark', 'LightBladeRed', 'CoreBlue')) if aceso else 'KhakiDark', em='g' if aceso else 'k')
            for a in range(6): p.bloco(x + (a - 2.5) * 0.1 - 0.025, 0.82, z + 0.004, x + (a - 2.5) * 0.1 + 0.025, 0.9, z + 0.036, ('EyeWhite', 'HullRed')[a % 2])
        p.bloco(x - 0.34, 1.7, z - 0.004, x + 0.34, 1.82, z + 0.014, base, 0.004)
        for q in range(4): p.bloco(x - 0.28 + q * 0.1, 1.74, z + 0.006, x - 0.22 + q * 0.1, 1.78, z + 0.022, ('ToxicGlow', 'HotSpark', 'LightBladeRed', 'CoreBlue')[q] if ligado and q != i % 4 else 'KhakiDark', em='g' if ligado and q != i % 4 else 'k')
    p.solido(x0, 0, -d / 2, -x0, h, d / 2)


Kit.entram = getattr(Kit, 'entram', set()) | {'entulho', 'pingentes', 'planta_mutante', 'poca', 'reboco'}
if __name__ == '__main__':
    import sys
    from ZM_vitrine import cenario
    lista = [(mimico, 1, {}), (quadro_eletrico, 1, dict(abertos=(1,))), (estante_baterias, 1, dict(faltam=((2, True),), vaza=True)), (balcao_recepcao, 1, {}), (catraca, 1, {}), (catraca, 2, dict(quebrada=True)), (mesa_cantina, 1, {}), (balcao_cozinha, 1, {}), (relogio_parede, 1, {}), (bandeja, 1, {}), (suporte_cabos, 1, {}), (ventilador, 1, {}), (trafo, 1, {}), (arco_descon, 1, {}),
             (extintor, 1, {}), (extintor, 1, dict(caixa=True)), (cartaz, 1, dict(texto='AURORA', sub='LUZ PARA TODOS OS DIAS')), (cartaz, 2, dict(texto='ATENÇÃO', desenho='olho', cor='HullRed', sub='VOCÊ É O ÚLTIMO SENSOR')), (cartaz, 3, dict(texto='900 MW', desenho='atomo', cor='ClothNavy')), (armario_rele, 1, {}), (canteiro, 1, {}), (planta_mutante, 1, {}), (planta_mutante, 2, dict(h=1.3, flor=False)),
             (vagao_plataforma, 1, {}), (pingentes, 1, {}), (reboco, 1, {}), (bancada, 1, {}), (banco_saguao, 1, {}), (tambor_roupa, 1, {}), (cabides, 1, {}), (carretel, 1, {}), (carretel, 1, dict(deitado=True)), (poca, 1, {}), (entulho, 1, {})]
    lista += [(calha, 1, {}), (maquina_fita, 1, dict(n=4))]
    pedidos = args()
    for i, (f, s, var) in enumerate(lista):
        if pedidos and f.__name__ not in pedidos: continue
        molde = molda(f.__name__, f.desenha, s, var)
        cenario(molde, 'aurora_%02d_%s' % (i, f.__name__))
        print(f.__name__, sum(len(ids) - 2 for v_, fs in molde.camadas.values() for ids, c, l in fs), 'tri', *confere(molde)[:3])
