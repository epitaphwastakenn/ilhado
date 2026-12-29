from OFICINA_acervo_cidade_kit import *

tecidos = ((('Verdigris', 'VerdigrisDark'), ('CopperWorn', 'DesertVarnish'), ('KhakiLight', 'KhakiDark')))


@cid('sofa_sala', 1.95, 0.93, 0.87, 'sofá de três lugares, pés palito', frente=0.6, variantes=3)
def sofaSala(p, rng, i):
    cor, fundo = tecidos[i]
    p.bloco(-0.92, 0.17, -0.36, 0.92, 0.29, 0.36, fundo, 0.02)
    p.bloco(-0.9, 0.145, -0.33, 0.9, 0.175, 0.33, 'WoodDark', 0.006)
    for x in (-0.8, 0.8):
        for z in (-0.26, 0.26): pezinho(p, x, z, 0.16, 0.024, 0.014, 'WoodLight', 0.03, ponta='Brass')
    pezinho(p, 0, 0.26, 0.16, 0.024, 0.014, 'WoodLight', 0, ponta='Brass')
    with p.frame(0, 0.27, -0.33, 0, -9): laje(p, 0, 0.03, 0, 1.84, 0.56, 0.16, 0.07, cor, 0.03, 3, eixo='y')
    for s in (-1, 1):
        laje(p, s * 0.9, 0.2, 0.03, 0.15, 0.38, 0.8, 0.06, cor, 0.035, 3)
        p.bloco(s * 0.9 - 0.045, 0.565, -0.26, s * 0.9 + 0.045, 0.595, 0.4, 'WoodLight', 0.01)
    for q in (-1, 0, 1):
        coxim(p, q * 0.546, 0.285, 0.06, 0.538, 0.15, 0.68, cor, fundo, 0.05, 0.3)
        with p.frame(q * 0.546, 0.44, -0.17, 0, 78): coxim(p, 0, -0.065, -0.19, 0.525, 0.13, 0.4, cor, fundo, 0.05, 0.4)
    with p.frame(0.66, 0.46, 0.0, 12, 66): coxim(p, 0, 0, -0.18, 0.36, 0.11, 0.36, ('PlasterOchre', 'PlasterCream', 'TimberRed')[i], claro, 0.03, 0.9)


@cid('poltrona_sala', 0.73, 0.94, 0.94, 'poltrona de braço de madeira', frente=0.6, variantes=3)
def poltronaSala(p, rng, i):
    cor, fundo = tecidos[(i + 1) % 3]
    for s in (-1, 1):
        x = s * 0.33
        p.cano([(x, 0, 0.36), (x, 0.56, 0.3)], [0.016, 0.026], 'WoodLight', 8)
        p.cano([(x, 0, -0.42), (x, 0.3, -0.3), (x, 0.62, -0.36)], [0.016, 0.027, 0.02], 'WoodLight', 8)
        p.barra((x, 0.27, 0.34), (x, 0.22, -0.32), 0.035, 0.05, 'WoodLight', 0.008)
        p.prisma([(-0.4, 0.565), (-0.36, 0.595), (0.1, 0.605), (0.4, 0.585), (0.41, 0.56), (0.1, 0.572), (-0.36, 0.562)], 'x', x - 0.034, x + 0.034, 'WoodLight')
    for z, y in ((0.32, 0.25), (-0.28, 0.215)): p.bloco(-0.33, y - 0.025, z - 0.018, 0.33, y + 0.025, z + 0.018, 'WoodLight', 0.007)
    with p.frame(0, 0.25, 0.02, 0, -4): coxim(p, 0, 0, 0.0, 0.6, 0.14, 0.62, cor, fundo, 0.06, 0.4)
    with p.frame(0, 0.37, -0.24, 0, 72):
        for q in range(4): p.bloco(-0.31, -0.095, -0.12 - q * 0.13, 0.31, -0.075, -0.07 - q * 0.13, 'WoodLight', 0.006)
        for s in (-1, 1): p.bloco(s * 0.31 - 0.018, -0.105, -0.6, s * 0.31 + 0.018, -0.07, 0.05, 'WoodLight', 0.007)
        coxim(p, 0, -0.07, -0.28, 0.58, 0.13, 0.6, cor, fundo, 0.06, 0.4)


@cid('mesa_centro', 1.10, 0.56, 0.47, 'mesa de centro de vidro com revistas', tampos=[(0.42, -0.45, 0.1, -0.22, 0.22)], variantes=2)
def mesaCentro(p, rng, i):
    for x in (-0.42, 0.42):
        for z in (-0.2, 0.2): pezinho(p, x, z, 0.37, 0.022, 0.013, 'WoodDark', 0.05, ponta='Brass')
    if i:
        laje(p, 0, 0.365, 0, 1.1, 0.055, 0.56, 0.12, 'WoodLight', 0.012, 4, topo='LogLight')
        p.bloco(-0.42, 0.33, -0.2, 0.42, 0.37, 0.2, 'WoodDark', 0.01)
    else:
        armacao(p, -0.46, 0.46, 0.33, 0.37, -0.235, 0.235, 0.02, 'WoodDark')
        for z in (-0.235, 0.215): p.bloco(-0.46, 0.33, z, 0.46, 0.37, z + 0.02, 'WoodDark', 0.006)
        laje(p, 0, 0.372, 0, 1.1, 0.02, 0.56, 0.1, 'Glass', 0.006, 4, em='v')
        laje(p, 0, 0.15, 0, 0.86, 0.025, 0.4, 0.05, 'WoodDark', 0.007, 3)
    y = 0.42 if i else 0.392
    for q, (c, g) in enumerate((('ClothRed', 6), ('AirlinerTeal', -9), ('PlasterOchre', 14))):
        with p.frame(0.3, y + q * 0.012, 0.03, g):
            p.bloco(-0.105, 0, -0.14, 0.105, 0.0118, 0.14, c)
    with p.frame(0.3, y + 0.0355, 0.03, 14):
        p.bloco(-0.08, 0, -0.12, 0.08, 0.005, -0.07, claro)
        p.bloco(-0.07, 0, -0.04, 0.07, 0.005, 0.09, 'CopperWorn')


def televisor(p, x, y, z, w=0.62, h=0.46, d=0.42, cor='WoodDark', ligada=True, mesa=True):
    with p.frame(x, y, z):
        laje(p, 0, 0.03, 0, w, h, d * 0.62, 0.03, cor, 0.012, 2)
        with p.frame(0, 0.03, -d * 0.28): p.aneis([[(u, h * 0.5 + v, 0.0) for u, v in redondo(w * 0.86, h * 0.84, 0.04)], [(u, h * 0.5 + v, -d * 0.24) for u, v in redondo(w * 0.5, h * 0.52, 0.04)]], 'ClothBlack')
        f = d * 0.31
        tela = w * 0.7
        cxTela = w * 0.12
        p.aneis([[(cxTela + u, 0.03 + h * 0.52 + v, f + t) for u, v in redondo(a, c, 0.05, 3)] for a, c, t in ((tela, h * 0.86, -0.01), (tela, h * 0.86, 0.018), (tela * 0.95, h * 0.8, 0.018), (tela * 0.93, h * 0.78, 0.004))], 'ClothBlack')
        p.aneis([[(cxTela + u, 0.03 + h * 0.52 + v, f + t) for u, v in redondo(tela * a, h * 0.8 * a, 0.05, 3)] for a, t in ((0.96, 0.002), (0.9, 0.01))], 'CharLens', liso=True)
        if ligada:
            barras = ('PlasterCream', 'MechaYellow', 'LumeTeal', 'LightBladeGreen', 'BlossomPink', 'HullRed', 'BossReserved02')
            passo = tela * 0.8 / 7
            for q, c in enumerate(barras):
                x1 = cxTela + tela * 0.4 - q * passo
                corte = h * 0.03 if q in (0, 6) else 0
                p.bloco(x1 - passo, 0.03 + h * 0.36, f, x1, 0.03 + h * 0.83 - corte, f + 0.0165, c, em='g')
                p.bloco(x1 - passo, 0.03 + h * 0.2 + corte, f, x1, 0.03 + h * 0.35, f + 0.0165, barras[(q * 3 + 2) % 7], em='g')
        xp = -w * 0.385
        p.bloco(xp - w * 0.085, 0.06, f - 0.005, xp + w * 0.085, 0.0 + h, f + 0.012, 'SteelGrayDark', 0.006)
        for q in range(2): botao(p, xp, h * 0.84 - q * 0.1, f + 0.011, 0.028, 'MetalLight', 'ClothBlack')
        for q in range(6): p.bloco(xp - w * 0.06, 0.09 + q * 0.024, f + 0.011, xp + w * 0.06, 0.1 + q * 0.024, f + 0.0155, 'ClothBlack')
        for s in (-1, 1):
            for t in (-1, 1): p.bloco(s * w * 0.38 - 0.02, 0, t * d * 0.2 - 0.02, s * w * 0.38 + 0.02, 0.035, t * d * 0.2 + 0.02, 'ClothBlack')
        if mesa:
            p.torno([(0.035, h + 0.028), (0.028, h + 0.05), (0.01, h + 0.055)], 'ClothBlack', 10, (0.05, 0, -0.04))
            for s in (-1, 1): p.cano([(0.05, h + 0.05, -0.04), (0.05 + s * 0.2, h + 0.36, -0.08)], [0.005, 0.003], inox, 5)


@cid('rack_tv', 1.50, 0.48, 1.33, 'rack com TV de tubo ligada, vídeo e fitas', frente=0.7, variantes=2, luz=(0, 0.75, 0.5))
def rackTv(p, rng, i):
    w = 0.75
    for x in (-0.64, 0.64):
        for z in (-0.17, 0.17): pezinho(p, x, z, 0.15, 0.022, 0.014, 'ClothBlack', 0.02)
    armacao(p, -w, w, 0.14, 0.5, -0.22, 0.22, 0.024, 'WoodLight')
    p.bloco(-w + 0.02, 0.15, -0.22, w - 0.02, 0.49, -0.205, 'WoodDark')
    for x in (-0.25, 0.27): p.bloco(x - 0.01, 0.16, -0.21, x + 0.01, 0.48, 0.205, 'WoodLight')
    folhaPorta(p, 0.28, 0.165, w - 0.024, 0.476, 0.195, 'WoodDark', puxa=(0.34, 0.32, 0.12, True, 'Brass'))
    p.bloco(-w + 0.024, 0.31, -0.2, -0.26, 0.328, 0.2, 'WoodLight')
    p.bloco(-0.2, 0.165, -0.15, 0.22, 0.255, 0.15, 'ClothBlack', 0.007)
    p.bloco(-0.1, 0.2, 0.149, 0.12, 0.235, 0.153, 'SteelGrayDark')
    p.bloco(-0.18, 0.2, 0.149, -0.13, 0.22, 0.153, 'LightBladeGreen', em='g')
    x = -0.72
    for q in range(13):
        g = rng.uniform(0.026, 0.032)
        if x + g > -0.29: break
        p.bloco(x, 0.165, -0.1, x + g - 0.002, 0.165 + rng.uniform(0.11, 0.12), 0.09, rng.choice(('ClothBlack', 'ClothNavy', 'ClothBlack', 'TimberRed')))
        p.bloco(x + 0.004, 0.185, 0.088, x + g - 0.006, 0.25, 0.0925, rng.choice((claro, 'PlasterOchre', 'PlasterSky')))
        x += g
    for q in range(3): p.bloco(-0.7 + q * 0.012, 0.329 + q * 0.03, -0.12, -0.4 + q * 0.01, 0.357 + q * 0.03, 0.1, ('ClothRed', 'AirlinerTeal', 'KhakiLight')[q])
    televisor(p, 0.0, 0.5, 0.0, cor=('WoodDark', 'ClothBlack')[i])
    p.torno([(0.05, 0.5), (0.06, 0.53), (0.035, 0.62), (0.02, 0.66), (0.03, 0.69)], ('PlasterSky', 'CopperWorn')[i], 12, (-0.55, 0, 0))
    planta(p, -0.55, 0.67, 0, 0.13, 0.16, 7, seed=4, larg=0.05)


def cabeceira(p, w, z, h, cor, friso):
    laje(p, 0, 0.12, z, w, h - 0.12, 0.05, 0.02, cor, 0.012)
    n = max(2, round(w / 0.42))
    for q in range(n):
        x0 = -w / 2 + 0.05 + q * (w - 0.1) / n
        p.bloco(x0 + 0.012, 0.52, z + 0.022, x0 + (w - 0.1) / n - 0.012, h - 0.05, z + 0.036, friso, 0.01)


def camaDe(p, w, l, cores, travesseiros, madeira=('WoodLight', 'LogLight')):
    colcha, barra = cores
    cabeceira(p, w + 0.06, -l / 2 - 0.02, 0.98, *madeira)
    for s in (-1, 1):
        p.bloco(s * (w / 2) - 0.02, 0.18, -l / 2, s * (w / 2) + 0.02, 0.34, l / 2, madeira[0], 0.008)
        for z in (-l / 2 + 0.12, l / 2 - 0.1): pezinho(p, s * (w / 2 - 0.07), z, 0.2, 0.03, 0.02, 'WoodDark', 0.02)
    p.bloco(-w / 2, 0.18, l / 2 - 0.02, w / 2, 0.34, l / 2 + 0.02, madeira[0], 0.008)
    p.bloco(-w / 2 + 0.02, 0.2, -l / 2 + 0.01, w / 2 - 0.02, 0.33, l / 2 - 0.02, 'WoodDark')
    coxim(p, 0, 0.32, 0.0, w - 0.05, 0.2, l - 0.06, 'PlasterWhite', 'WinterShade', 0.07, 0.0)
    n = 10
    borda = lambda x: 0.545 - (0.0 if abs(x) < 0.86 else (abs(x) - 0.86) / 0.14)
    linhas = []
    for q in range(n + 1):
        z = -l / 2 + 0.52 + (l - 0.5) * q / n
        solta = 0.004 * math.sin(q * 2.3)
        meio = w / 2
        linhas.append([(-meio - 0.035 - solta, 0.27 + solta, z), (-meio - 0.02, 0.45, z), (-meio + 0.03, 0.532, z), (-meio * 0.4, 0.546, z), (meio * 0.4, 0.546, z), (meio - 0.03, 0.532, z), (meio + 0.02, 0.45, z), (meio + 0.035 + solta, 0.27 - solta, z)])
    p.folha([l_[::-1] for l_ in linhas][::-1], colcha, 0.016)
    p.folha([[(x, y - t, l / 2 + 0.018 + t * 0.08) for x in (-w / 2 - 0.02, 0, w / 2 + 0.02)] for t, y in ((0.0, 0.546), (0.14, 0.546), (0.3, 0.546))][::-1], colcha, 0.014)
    p.folha([[(x * (w / 2 + 0.028), y, z) for x, y in ((-1.0, 0.44), (-0.95, 0.54), (0, 0.557), (0.95, 0.54), (1.0, 0.44))][::-1] for z in (-l / 2 + 0.5, -l / 2 + 0.63, -l / 2 + 0.76)][::-1], barra, 0.012)
    for q in range(travesseiros):
        x = 0 if travesseiros == 1 else (q - 0.5) * w * 0.47
        with p.frame(x, 0.54, -l / 2 + 0.25, 0, -16): p.almofada((0, 0.06, 0), min(0.66, w * 0.8 if travesseiros == 1 else w * 0.45), 0.17, 0.42, claro, nx=6, nz=6)


@cid('cama_casal_cidade', 1.58, 2.11, 0.99, 'cabeceira em -z', frente=0.0, variantes=3)
def camaCasalCidade(p, rng, i): camaDe(p, 1.5, 2.0, (('PlasterSky', 'BossReserved05'), ('PlasterPeach', 'CopperWorn'), ('PlasterMint', 'PaintGreen'))[i], 2, (('WoodLight', 'LogLight'), ('WoodDark', 'WoodLight'), ('WoodLight', 'LogLight'))[i])


@cid('cama_solteiro_cidade', 1.00, 2.06, 0.99, 'cabeceira em -z', variantes=3)
def camaSolteiroCidade(p, rng, i): camaDe(p, 0.92, 1.95, (('ClothRed', claro), ('BossReserved05', 'PlasterOchre'), ('PlasterPink', claro))[i], 1, (('WoodLight', 'LogLight'), ('WoodDark', 'WoodLight'), ('PlasterWhite', claro))[i])


@cid('guarda_roupa', 1.70, 0.61, 2.34, 'três portas, uma com espelho, malas em cima', frente=0.7, variantes=2)
def guardaRoupa(p, rng, i):
    cor, claroDe = (('WoodDark', 'WoodLight'), ('PlasterWhite', 'PlasterCream'))[i]
    p.bloco(-0.8, 0, -0.27, 0.8, 0.09, 0.24, 'ClothBlack' if not i else 'WoodDark')
    p.bloco(-0.82, 0.085, -0.29, 0.82, 2.06, 0.25, cor, 0.01)
    p.bloco(-0.85, 2.05, -0.3, 0.85, 2.1, 0.3, claroDe, 0.012)
    for q in range(3):
        x0 = -0.81 + q * 0.54
        y0 = 0.1 if q == 1 else 0.52
        folhaPorta(p, x0, y0, x0 + 0.54, 2.04, 0.248, claroDe, almofada=None if q == 1 else cor, puxa=(x0 + (0.07 if q else 0.47), 1.1, 0.16, True, 'Brass'))
        if q != 1:
            for t in range(2):
                folhaPorta(p, x0, 0.1 + t * 0.21, x0 + 0.54, 0.31 + t * 0.21, 0.248, claroDe, puxa=(x0 + 0.27, 0.205 + t * 0.21, 0.14, False, 'Brass'))
    p.bloco(-0.19, 0.3, 0.266, 0.19, 1.9, 0.275, 'Brass', 0.0)
    p.bloco(-0.175, 0.315, 0.272, 0.175, 1.885, 0.2785, 'WinterShade')
    for s, x, y, l in ((1, -0.08, 1.35, 0.3), (1, 0.0, 1.32, 0.18)): p.prisma([(x - 0.012, y), (x + 0.012, y), (x + l * 0.4 + 0.012, y + l), (x + l * 0.4 - 0.012, y + l)], 'z', 0.278, 0.284, claro)
    with p.frame(-0.35, 2.1, -0.02, 4):
        laje(p, 0, 0, 0, 0.62, 0.19, 0.4, 0.04, ('ClothNavy', 'TimberRed')[i], 0.015)
        for s in (-1, 1): p.bloco(s * 0.2 - 0.02, -0.0, 0.18, s * 0.2 + 0.02, 0.1945, 0.206, 'Leather')
        alca(p, 0, 0.1, 0.198, 0.13, 'Leather', False, 0.011)
    p.bloco(0.2, 2.1, -0.2, 0.62, 2.33, 0.16, 'KhakiDark', 0.006)
    p.bloco(0.38, 2.12, 0.158, 0.44, 2.333, 0.163, 'KhakiLight')


@cid('comoda_espelho', 1.14, 0.52, 1.70, 'cômoda com espelho redondo', tampos=[(0.82, -0.5, 0.5, -0.18, 0.2)], frente=0.7, variantes=2)
def comodaEspelho(p, rng, i):
    cor, f = (('WoodDark', 'WoodLight'), ('PlasterWhite', 'PlasterMint'))[i]
    for x in (-0.46, 0.46):
        for z in (-0.17, 0.17): pezinho(p, x, z, 0.14, 0.024, 0.015, 'WoodLight', 0.02)
    p.bloco(-0.54, 0.13, -0.24, 0.54, 0.79, 0.21, cor, 0.01)
    p.bloco(-0.57, 0.785, -0.25, 0.57, 0.82, 0.25, f, 0.01)
    for q in range(3):
        y = 0.145 + q * 0.213
        for s in ((-1, 1) if q == 2 else (0,)):
            a, c = (-0.525, 0.525) if s == 0 else sorted((0.002 * s, 0.525 * s))
            folhaPorta(p, a, y, c, y + 0.208, 0.208, f)
            for x in ((-0.27, 0.27) if s == 0 else ((a + c) / 2,)): p.torno([(0.01, 0), (0.01, 0.015), (0.02, 0.025), (0.014, 0.034)], 'Brass', 10, (x, y + 0.104, 0.227), 'z')
    for s in (-1, 1): p.barra((s * 0.3, 0.8, -0.2), (s * 0.3, 1.3, -0.2), 0.03, 0.025, cor, 0.006)
    p.torno([(0.36, -0.215), (0.375, -0.2), (0.375, -0.185), (0.345, -0.172)], cor, 28, (0, 1.32, 0), 'z')
    p.torno([(0.345, -0.178), (0.342, -0.169)], 'WinterShade', 28, (0, 1.32, 0), 'z')
    for x, l in ((-0.09, 0.3), (0.0, 0.18)): p.prisma([(x - 0.01, 1.22), (x + 0.012, 1.22), (x + l * 0.5 + 0.012, 1.22 + l), (x + l * 0.5 - 0.01, 1.22 + l)], 'z', -0.17, -0.164, claro)
    p.torno([(0.03, 0.82), (0.035, 0.86), (0.012, 0.9), (0.012, 0.93), (0.02, 0.94)], 'PlasterPink', 10, (-0.42, 0, 0.02))
    p.torno([(0.022, 0.82), (0.022, 0.9), (0.012, 0.91), (0.012, 0.93)], 'AirlinerTeal', 10, (-0.33, 0, -0.06))
    p.bloco(0.3, 0.82, -0.08, 0.48, 0.89, 0.05, 'TimberRed', 0.008)
    p.bloco(0.37, 0.84, 0.048, 0.41, 0.875, 0.055, 'Brass')


@cid('cadeira_jantar', 0.44, 0.49, 0.87, 'cadeira de fórmica e tubo cromado', variantes=4)
def cadeiraJantar(p, rng, i):
    cor = ('CopperWorn', 'AirlinerTeal', 'PlasterOchre', 'PlasterCream')[i]
    for s in (-1, 1):
        p.cano([(s * 0.2, 0.005, 0.21), (s * 0.18, 0.42, 0.17), (s * 0.18, 0.42, -0.16), (s * 0.17, 0.86, -0.23)], 0.012, inox, 8, 0.05)
        p.cano([(s * 0.18, 0.41, -0.1), (s * 0.2, 0.005, -0.24)], 0.012, inox, 8)
        for z in (0.21, -0.24): p.torno([(0.018, 0), (0.016, 0.025)], 'Rubber', 8, (s * 0.2, 0, z))
    p.cano([(-0.18, 0.41, 0.1), (0.18, 0.41, 0.1)], 0.01, inox, 6)
    coxim(p, 0, 0.425, 0.01, 0.42, 0.05, 0.42, cor, claro, 0.07, 0.4)
    with p.frame(0, 0.6, -0.19, 0, 81): coxim(p, 0, -0.03, -0.13, 0.4, 0.045, 0.23, cor, claro, 0.06, 0.3)


@cid('mesa_jantar', 1.40, 0.84, 0.77, 'mesa de fórmica para quatro; use com cadeira_jantar', tampos=[(0.76, -0.62, 0.62, -0.36, 0.36)], variantes=3)
def mesaJantar(p, rng, i):
    cor = ('PlasterCream', 'PlasterSky', 'PlasterMint')[i]
    laje(p, 0, 0.72, 0, 1.4, 0.04, 0.84, 0.09, inox, 0.004, 4, topo=inox)
    laje(p, 0, 0.73, 0, 1.37, 0.036, 0.81, 0.08, cor, 0.003, 4)
    for x in (-0.58, 0.58):
        for z in (-0.31, 0.31):
            pezinho(p, x, z, 0.72, 0.022, 0.016, inox, 0.03)
            p.torno([(0.025, 0), (0.022, 0.035)], 'Rubber', 8, (x + math.copysign(0.03, x), 0, z + math.copysign(0.03, z)))
    for z in (-0.31, 0.31): p.bloco(-0.58, 0.64, z - 0.012, 0.58, 0.722, z + 0.012, 'ClothGray', 0.0)
    for x in (-0.58, 0.58): p.bloco(x - 0.012, 0.645, -0.3, x + 0.012, 0.7215, 0.3, 'ClothGray', 0.0)


@cid('fogao_gas', 0.59, 0.68, 1.33, 'quatro bocas, forno com vidro', tampos=[(0.9, -0.25, 0.25, -0.22, 0.22)], frente=0.8, variantes=3)
def fogaoGas(p, rng, i):
    cor = (claro, 'PlasterCream', 'CopperWorn')[i]
    for x in (-0.24, 0.24):
        for z in (-0.24, 0.22): p.torno([(0.018, 0), (0.022, 0.09)], 'ClothBlack', 8, (x, 0, z))
    p.bloco(-0.29, 0.08, -0.3, 0.29, 0.86, 0.27, cor, 0.012)
    p.bloco(-0.295, 0.855, -0.305, 0.295, 0.885, 0.3, inox, 0.008)
    for x in (-0.14, 0.14):
        for z in (-0.13, 0.13):
            p.torno([(0.085, 0.884), (0.08, 0.89)], 'SteelGrayDark', 16, (x, 0, z))
            p.torno([(0.045, 0.888), (0.045, 0.902), (0.03, 0.907)], 'ClothBlack', 14, (x, 0, z))
            for g in (0, 90):
                with p.frame(x, 0.905, z, g + 45): p.bloco(-0.105, 0, -0.005, 0.105, 0.012, 0.005, 'ClothBlack')
    p.bloco(-0.285, 0.74, 0.262, 0.285, 0.85, 0.29, 'SteelGrayDark', 0.008)
    for q in range(5): botao(p, -0.21 + q * 0.105, 0.795, 0.288, 0.022, claro if i == 2 else 'ClothBlack', 'HullRed')
    p.bloco(-0.275, 0.24, 0.262, 0.275, 0.73, 0.292, cor, 0.01)
    p.bloco(-0.2, 0.33, 0.288, 0.2, 0.62, 0.2965, 'ClothBlack', 0.0)
    p.bloco(-0.185, 0.345, 0.29, 0.185, 0.605, 0.2985, 'CharLens')
    alca(p, 0, 0.68, 0.29, 0.44, inox, False, 0.011, 0.04)
    p.bloco(-0.275, 0.1, 0.262, 0.275, 0.23, 0.286, cor, 0.008)
    with p.frame(0, 0.885, -0.285, 0, -6): p.bloco(-0.29, 0, -0.01, 0.29, 0.44, 0.008, inox, 0.007)


def cuba(p, x, z, w, d, y, cor=inox, fundo=0.16):
    linhas = [[(x + u, y + t, z + v) for u, v in redondo(w - e, d - e, r, 3)] for e, r, t in ((-0.03, 0.05, 0.0), (-0.03, 0.05, 0.005), (0.0, 0.045, 0.007), (0.02, 0.04, -fundo + 0.03), (0.08, 0.03, -fundo))]
    fora = [[(x + u, y + t, z + v) for u, v in redondo(w + 0.02, d + 0.02, 0.05, 3)] for t in (-fundo - 0.015, -0.002)]
    p.aneis(fora + linhas, cor, liso=True)
    p.torno([(0.025, y - fundo - 0.001), (0.022, y - fundo + 0.004)], 'ClothBlack', 10, (x, 0, z))


def torneiraAlta(p, x, y, z, cor=inox):
    p.torno([(0.028, y), (0.024, y + 0.02), (0.014, y + 0.03)], cor, 10, (x, 0, z))
    p.cano([(x, y + 0.02, z), (x, y + 0.26, z), (x, y + 0.26, z + 0.17), (x, y + 0.2, z + 0.17)], 0.011, cor, 8, 0.05)
    for s in (-1, 1): p.cano([(x, y + 0.045, z), (x + s * 0.06, y + 0.06, z)], [0.008, 0.012], cor, 6)


def tampoFurado(p, x0, x1, z0, z1, y0, y1, furo, cor):
    a, c, e, f = furo
    p.bloco(x0, y0, z0, x1, y1, e, cor)
    p.bloco(x0, y0, f, x1, y1, z1, cor)
    p.bloco(x0, y0, e, a, y1, f, cor)
    p.bloco(c, y0, e, x1, y1, f, cor)


coresCozinha = (('PlasterMint', 'PlasterWhite'), ('PlasterOchre', 'PlasterCream'), (claro, 'WinterShade'))


def moduloBaixo(p, w, i, gavetas=False, d=0.54):
    cor, dentro = coresCozinha[i]
    p.bloco(-w / 2 + 0.02, 0, -d / 2, w / 2 - 0.02, 0.1, d / 2 - 0.06, 'ClothBlack')
    p.bloco(-w / 2, 0.095, -d / 2, w / 2, 0.85, d / 2 - 0.02, dentro, 0.005)
    n = max(1, round(w / 0.45))
    for q in range(n):
        x0 = -w / 2 + q * w / n
        folhaPorta(p, x0, 0.68, x0 + w / n, 0.85, d / 2 - 0.022, cor, puxa=(x0 + w / n / 2, 0.765, 0.12, False, 'Brass'))
        if gavetas and q == 0:
            for t in range(2): folhaPorta(p, x0, 0.11 + t * 0.285, x0 + w / n, 0.395 + t * 0.285, d / 2 - 0.022, cor, puxa=(x0 + w / n / 2, 0.255 + t * 0.285, 0.12, False, 'Brass'))
        else: folhaPorta(p, x0, 0.11, x0 + w / n, 0.68, d / 2 - 0.022, cor, almofada=dentro, puxa=(x0 + (0.05 if q % 2 else w / n - 0.05), 0.6, 0.12, True, 'Brass'))


@cid('armario_cozinha_baixo', 0.90, 0.59, 0.99, 'módulo de 0,9 m com tampo; enfileire em x', tampos=[(0.9, -0.42, 0.42, -0.26, 0.26)], frente=0.7, variantes=3)
def armarioCozinhaBaixo(p, rng, i):
    moduloBaixo(p, 0.9, i, True)
    p.bloco(-0.45, 0.85, -0.28, 0.45, 0.9, 0.3, 'Marble', 0.008)
    p.bloco(-0.45, 0.895, -0.28, 0.45, 0.99, -0.26, 'Marble', 0.006)


@cid('armario_cozinha_alto', 0.90, 0.36, 0.66, 'aéreo de 0,9 m; base a 1,5 m do piso', onde='parede', variantes=3)
def armarioCozinhaAlto(p, rng, i):
    cor, dentro = coresCozinha[i]
    p.bloco(-0.45, 0, 0, 0.45, 0.66, 0.3, dentro, 0.006)
    for s in (0, 1): folhaPorta(p, -0.45 + s * 0.45, 0.004, s * 0.45, 0.656, 0.298, cor, almofada=dentro, puxa=(-0.05 + s * 0.1, 0.12, 0.12, True, 'Brass'))


@cid('pia_cozinha', 1.20, 0.59, 1.17, 'módulo de 1,2 m com cuba, louça e torneira', tampos=[(0.9, -0.58, -0.1, -0.24, 0.24)], frente=0.7, variantes=3)
def piaCozinha(p, rng, i):
    moduloBaixo(p, 1.2, i)
    tampoFurado(p, -0.6, 0.6, -0.28, 0.3, 0.85, 0.9, (0.02, 0.46, -0.17, 0.19), 'Marble')
    p.bloco(-0.6, 0.895, -0.28, 0.6, 0.99, -0.26, 'Marble', 0.006)
    cuba(p, 0.24, 0.01, 0.44, 0.36, 0.9)
    torneiraAlta(p, 0.24, 0.9, -0.215)
    for q in range(4):
        with p.frame(-0.33 + q * 0.035, 0.905, 0, 0, 0, 80): p.torno([(0.05, 0), (0.09, 0.012), (0.086, 0.015), (0.045, 0.006)], (claro, 'PlasterSky')[q % 2], 14, (0.0885, 0, 0))
    for x in (-0.42, -0.14): p.bloco(x - 0.006, 0.9, -0.12, x + 0.006, 0.96, 0.12, inox)
    for z in (-0.11, 0.11): p.bloco(-0.42, 0.92, z - 0.004, -0.14, 0.93, z + 0.004, inox)
    p.torno([(0.025, 0.9), (0.028, 0.92), (0.026, 1.02), (0.01, 1.04), (0.01, 1.07)], 'PaintGreen', 10, (0.53, 0, -0.18))


@cid('pia_cozinha_l', 2.10, 1.90, 1.17, 'canto pronto em L, pia e armários; costas em -z e no lado +x', solido=[(-1.05, 0, -0.95, 1.05, 0.92, -0.37), (0.47, 0, -0.95, 1.05, 0.92, 0.95)], centra='', frente=0.0, variantes=3)
def piaCozinhaL(p, rng, i):
    with p.frame(-0.45, 0, -0.67): piaCozinha(p, rng, i)
    with p.frame(0.77, 0, 0.29, -90): 
        moduloBaixo(p, 1.32, i, True)
        p.bloco(-0.66, 0.85, -0.28, 0.66, 0.9, 0.3, 'Marble', 0.008)
        p.bloco(-0.66, 0.895, -0.28, 0.66, 0.99, -0.26, 'Marble', 0.006)
    p.bloco(0.15, 0.095, -0.95, 1.05, 0.85, -0.37, coresCozinha[i][1])
    p.bloco(0.15, 0.85, -0.95, 1.05, 0.9, -0.37, 'Marble')
    p.bloco(0.15, 0.895, -0.95, 1.03, 0.99, -0.93, 'Marble', 0.006)
    p.bloco(1.03, 0.895, -0.95, 1.05, 0.99, -0.37, 'Marble', 0.006)
    with p.frame(0.72, 0.9, -0.62, -45):
        p.bloco(-0.13, 0, -0.09, 0.13, 0.17, 0.09, inox, 0.02)
        for x in (-0.055, 0.055): p.bloco(x - 0.035, 0.166, -0.07, x + 0.035, 0.1725, 0.07, 'ClothBlack')


primeiras = ['sofa_sala', 'poltrona_sala', 'mesa_centro', 'rack_tv', 'cama_casal_cidade', 'cama_solteiro_cidade', 'guarda_roupa', 'comoda_espelho', 'mesa_jantar', 'cadeira_jantar', 'fogao_gas', 'armario_cozinha_baixo', 'armario_cozinha_alto', 'pia_cozinha', 'pia_cozinha_l']


@cid('geladeira_cidade', 0.66, 0.70, 1.72, 'geladeira arredondada com ímãs', frente=0.7, variantes=4)
def geladeiraCidade(p, rng, i):
    cor = ('PlasterMint', 'CopperWorn', claro, 'PlasterOchre')[i]
    p.bloco(-0.28, 0, -0.27, 0.28, 0.08, 0.22, 'ClothBlack')
    laje(p, 0, 0.07, -0.03, 0.66, 1.55, 0.56, 0.05, cor, 0.045, 3)
    for y0, y1 in ((0.11, 1.08), (1.1, 1.58)):
        p.bloco(-0.3, y0 + 0.01, 0.245, 0.3, y1 - 0.01, 0.262, 'ClothBlack')
        laje(p, 0, (y0 + y1) / 2, 0.258, 0.65, 0.07, y1 - y0, 0.05, cor, 0.022, 3, eixo='z')
    for y, l in ((0.9, 0.24), (1.24, 0.18)): alca(p, -0.26, y, 0.325, l, inox, True, 0.013, 0.045)
    p.bloco(0.08, 1.45, 0.326, 0.25, 1.485, 0.334, inox)
    for x, y, c, g in ((0.08, 0.82, claro, 5), (0.2, 0.9, 'PlasterOchre', -7)):
        with p.frame(x, y, 0.327, 0, 0, g):
            p.bloco(-0.055, -0.08, 0, 0.055, 0.07, 0.0065, c)
            p.torno([(0.014, 0.006), (0.012, 0.014)], 'ClothRed', 8, (0, 0.055, 0), 'z')
    p.bloco(-0.2, 1.619, -0.2, 0.06, 1.72, 0.05, 'PlasterCream', 0.012)
    p.bloco(-0.17, 1.63, 0.049, 0.03, 1.7, 0.0565, 'WoodDark')


@cid('microondas', 0.50, 0.41, 0.30, 'forno de micro-ondas de botão', onde='tampo')
def microondas(p, rng, i):
    for x in (-0.2, 0.2):
        for z in (-0.13, 0.13): p.torno([(0.015, 0), (0.015, 0.02)], 'Rubber', 8, (x, 0, z))
    p.bloco(-0.25, 0.015, -0.18, 0.25, 0.3, 0.17, 'SteelGrayDark', 0.01)
    p.bloco(-0.12, 0.03, 0.168, 0.245, 0.29, 0.19, 'ClothBlack', 0.008)
    p.bloco(-0.07, 0.065, 0.188, 0.2, 0.255, 0.1945, 'CharLens')
    alca(p, -0.095, 0.16, 0.19, 0.18, inox, True, 0.008, 0.025)
    p.bloco(-0.245, 0.03, 0.168, -0.125, 0.29, 0.186, inox, 0.006)
    p.bloco(-0.23, 0.23, 0.185, -0.14, 0.27, 0.191, 'ClothBlack')
    p.texto('12:30', (-0.185, 0.25, 0.1925), 0.024, 'LightBladeGreen', em='g')
    for y in (0.18, 0.1): botao(p, -0.185, y, 0.185, 0.026, 'ClothBlack')


@cid('maquina_lavar', 0.62, 0.61, 1.12, 'lavadora de abrir por cima', tampos=[(1.0, -0.26, 0.26, -0.1, 0.24)], frente=0.6, variantes=2)
def maquinaLavar(p, rng, i):
    cor = (claro, 'PlasterCream')[i]
    p.bloco(-0.28, 0, -0.27, 0.28, 0.07, 0.25, 'ClothBlack')
    laje(p, 0, 0.06, 0, 0.62, 0.9, 0.6, 0.035, cor, 0.012, 3)
    p.bloco(-0.3, 0.955, -0.29, 0.3, 0.99, 0.3, 'WinterShade', 0.012)
    laje(p, 0, 0.985, 0.07, 0.5, 0.022, 0.4, 0.05, cor, 0.008, 3)
    p.bloco(-0.09, 0.98, 0.255, 0.09, 1.0, 0.29, 'SteelGrayDark', 0.006)
    p.prisma([(-0.29, 0.97), (-0.14, 0.97), (-0.19, 1.12), (-0.29, 1.12)], 'x', -0.3, 0.3, cor, encolhe=0.01)
    with p.frame(0, 1.045, -0.163, 0, -18.4):
        p.bloco(-0.27, -0.055, -0.003, 0.27, 0.055, 0.006, ('AirlinerTeal', 'WoodDark')[i])
        for x in (-0.2, 0.02): botao(p, x, 0, 0.005, 0.032, inox, 'ClothBlack')
        for q in range(3): p.bloco(0.1 + q * 0.05, -0.02, 0.004, 0.135 + q * 0.05, 0.02, 0.016, claro if q else 'ClothRed', 0.0)
    p.bloco(-0.26, 0.72, 0.298, -0.1, 0.76, 0.306, inox)
    p.bloco(-0.27, 0.16, 0.298, 0.27, 0.165, 0.3055, 'WinterShade')


@cid('tanque_roupa', 0.62, 0.59, 1.18, 'tanque de lavar com esfregador e sabão', frente=0.7)
def tanqueRoupa(p, rng, i):
    p.prisma([(-0.2, 0), (0.2, 0), (0.16, 0.5), (-0.16, 0.5)], 'z', -0.2, 0.16, 'PlasterWhite', encolhe=0.012)
    linhas = [[(u, y, v) for u, v in redondo(w, d, r, 3)] for w, d, r, y in ((0.46, 0.4, 0.05, 0.44), (0.6, 0.54, 0.06, 0.54), (0.62, 0.56, 0.06, 0.86), (0.6, 0.54, 0.05, 0.88), (0.54, 0.48, 0.05, 0.875), (0.48, 0.42, 0.05, 0.6))]
    p.aneis(linhas, lambda q, s: 'WinterShade' if q == 4 else claro, liso=True)
    with p.frame(0, 0.74, 0.1, 0, 38):
        p.bloco(-0.235, -0.01, -0.16, 0.235, 0.015, 0.16, claro)
        for q in range(7): p.bloco(-0.21, 0.013, -0.14 + q * 0.044, 0.21, 0.026, -0.12 + q * 0.044, 'WinterShade')
    p.cano([(0, 1.12, -0.3), (0, 1.12, -0.16), (0, 1.04, -0.16)], 0.013, 'Brass', 8, 0.03)
    p.torno([(0.03, 1.13), (0.03, 1.145), (0.012, 1.155)], 'Brass', 8, (0, 0, -0.2))
    p.bloco(0.12, 0.885, 0.22, 0.24, 0.925, 0.28, 'PlasterSky', 0.01)
    p.bloco(-0.035, 0.83, -0.302, 0.035, 1.18, -0.272, claro, 0.006)


louca = ('PlasterPink', 'PlasterMint', claro)


@cid('vaso_banheiro', 0.44, 0.68, 0.80, 'vaso com caixa, colorido', frente=0.6, variantes=3)
def vasoBanheiro(p, rng, i):
    cor = louca[i]
    oval = lambda w, d, y, z=0.06: [(math.cos(math.tau * s / 18) * w, y, z + math.sin(math.tau * s / 18) * d) for s in range(18)]
    p.aneis([oval(0.12, 0.2, 0), oval(0.115, 0.19, 0.05), oval(0.1, 0.16, 0.17), oval(0.17, 0.23, 0.34), oval(0.185, 0.245, 0.4), oval(0.18, 0.24, 0.415), oval(0.12, 0.17, 0.41), oval(0.08, 0.11, 0.28)], cor, liso=True)
    p.aneis([oval(0.19, 0.25, 0.414), oval(0.192, 0.252, 0.425), oval(0.185, 0.245, 0.436), oval(0.115, 0.165, 0.434), oval(0.112, 0.162, 0.414)], claro if i < 2 else 'WoodDark', (False, False), liso=True)
    p.bloco(-0.13, 0.2, -0.28, 0.13, 0.4, -0.1, cor, 0.02)
    laje(p, 0, 0.4, -0.26, 0.42, 0.36, 0.19, 0.04, cor, 0.015, 3)
    laje(p, 0, 0.755, -0.26, 0.44, 0.035, 0.21, 0.04, cor, 0.012, 3)
    with p.frame(0, 0.43, -0.132, 0, -91): laje(p, 0, 0, 0.17, 0.34, 0.018, 0.34, 0.16, claro if i < 2 else 'WoodDark', 0.006, 5)
    p.torno([(0.018, 0.788), (0.016, 0.8)], inox, 10, (0, 0, -0.26))


@cid('pia_coluna', 0.56, 0.46, 0.95, 'lavatório de coluna; espelho separado', frente=0.6, variantes=3)
def piaColuna(p, rng, i):
    cor = louca[i]
    p.torno([(0.13, 0), (0.12, 0.05), (0.08, 0.16), (0.075, 0.55), (0.12, 0.7)], cor, 14, (0, 0, -0.08))
    linhas = [[(u, y, z + v) for u, v in redondo(w, d, r, 4)] for w, d, r, y, z in ((0.3, 0.24, 0.1, 0.66, -0.04), (0.5, 0.4, 0.12, 0.76, 0), (0.56, 0.46, 0.12, 0.8, 0), (0.56, 0.46, 0.12, 0.835, 0), (0.54, 0.44, 0.115, 0.845, 0), (0.42, 0.28, 0.12, 0.84, 0.04), (0.28, 0.16, 0.07, 0.73, 0.04))]
    p.aneis(linhas, cor, liso=True)
    p.bloco(-0.28, 0.84, -0.23, 0.28, 0.89, -0.2, cor, 0.01)
    p.torno([(0.018, 0.724), (0.018, 0.734)], inox, 10, (0, 0, 0.04))
    p.cano([(0, 0.84, -0.16), (0, 0.94, -0.16), (0, 0.93, -0.03)], 0.013, inox, 8, 0.05)
    for s in (-1, 1):
        p.torno([(0.02, 0.842), (0.014, 0.87), (0.026, 0.88), (0.022, 0.9)], inox, 8, (s * 0.11, 0, -0.16))
    laje(p, 0.2, 0.846, -0.13, 0.09, 0.02, 0.06, 0.015, 'PlasterCream' if i != 2 else 'PlasterPink', 0.006, 2)


@cid('box_banho', 1.00, 1.00, 2.00, 'box de vidro com chuveiro; canto em -x -z, entra por +z', solido=[(-0.5, 0, -0.5, 0.5, 0.1, 0.5), (0.45, 0, -0.5, 0.5, 2.0, 0.5)], centra='', frente=0.6, variantes=2)
def boxBanho(p, rng, i):
    azulejo = ('PlasterMint', 'PlasterSky')[i]
    p.bloco(-0.5, 0, -0.5, 0.5, 0.07, 0.5, claro, 0.01)
    p.bloco(-0.44, 0.068, -0.44, 0.44, 0.074, 0.44, azulejo)
    for a in range(5): p.bloco(-0.44 + a * 0.18 + 0.075, 0.072, -0.44, -0.44 + a * 0.18 + 0.081, 0.079, 0.44, claro)
    p.torno([(0.05, 0.073), (0.045, 0.082)], inox, 12, (0, 0, 0))
    p.bloco(-0.5, 0.07, -0.5, 0.5, 2.0, -0.47, azulejo)
    p.bloco(-0.5, 0.07, -0.47, -0.47, 2.0, 0.5, azulejo)
    for q in range(1, 9):
        y = 0.07 + q * 0.214
        p.bloco(-0.47, y - 0.004, -0.472, 0.5, y + 0.004, -0.465, claro)
        p.bloco(-0.472, y - 0.004, -0.465, -0.465, y + 0.004, 0.5, claro)
    for q in range(1, 5):
        p.bloco(-0.5 + q * 0.2 - 0.004, 0.08, -0.472, -0.5 + q * 0.2 + 0.004, 1.99, -0.4645, claro)
        p.bloco(-0.472, 0.08, -0.5 + q * 0.2 - 0.004, -0.4645, 1.99, -0.5 + q * 0.2 + 0.004, claro)
    for x, z in ((0.485, 0.485), (0.485, -0.45), (-0.45, 0.485), (0.02, 0.485)): p.bloco(x - 0.015, 0.07, z - 0.015, x + 0.015, 2.0, z + 0.015, inox)
    for y in (0.07, 1.97):
        p.bloco(0.47, y, -0.435, 0.5, y + 0.03, 0.47, inox)
        if y > 1: p.bloco(-0.435, y, 0.47, 0.47, y + 0.03, 0.5, inox)
    p.bloco(0.481, 0.1, -0.435, 0.489, 1.97, 0.47, 'Glass', em='v')
    p.bloco(0.035, 0.1, 0.481, 0.47, 1.97, 0.489, 'Glass', em='v')
    p.cano([(-0.1, 1.9, -0.47), (-0.1, 1.98, -0.3), (-0.1, 1.94, -0.2)], 0.014, inox, 8, 0.04)
    p.torno([(0.09, 1.82), (0.095, 1.84), (0.09, 1.9), (0.05, 1.95)], claro, 14, (-0.1, 0, -0.2))
    p.torno([(0.03, -0.47), (0.03, -0.44), (0.02, -0.42)], inox, 10, (-0.1, 1.1, 0), 'z')
    p.bloco(-0.4, 1.2, -0.47, -0.26, 1.215, -0.38, inox)
    p.torno([(0.025, 1.215), (0.025, 1.34), (0.012, 1.35), (0.012, 1.37)], 'AirlinerTeal', 8, (-0.33, 0, -0.42))


@cid('espelho_banheiro', 0.60, 0.15, 0.72, 'armarinho com espelho e luz; base a 1,3 m', onde='parede', solido=None, luz=(0, 0.75, 0.35))
def espelhoBanheiro(p, rng, i):
    p.bloco(-0.3, 0, 0, 0.3, 0.62, 0.12, claro, 0.01)
    for s in (0, 1):
        p.bloco(-0.295 + s * 0.297, 0.01, 0.118, -0.002 + s * 0.297, 0.61, 0.13, inox)
        p.bloco(-0.28 + s * 0.297, 0.025, 0.128, -0.017 + s * 0.297, 0.595, 0.136, 'WinterShade')
    for x, l in ((-0.2, 0.22), (-0.13, 0.13), (0.1, 0.22)): p.prisma([(x - 0.008, 0.2), (x + 0.01, 0.2), (x + l * 0.5 + 0.01, 0.2 + l), (x + l * 0.5 - 0.008, 0.2 + l)], 'z', 0.135, 0.141, claro)
    p.bloco(-0.24, 0.65, 0, 0.24, 0.72, 0.05, inox, 0.008)
    p.torno([(0.022, -0.2), (0.022, 0.2)], 'Flash', 10, (0, 0.685, 0.07), 'x', em='g')


@cid('criado_mudo_cidade', 0.48, 0.43, 0.90, 'criado-mudo com abajur e despertador', luz=(0, 0.85, 0), frente=0.4, variantes=3)
def criadoMudoCidade(p, rng, i):
    cor, f = (('WoodLight', 'WoodDark'), ('WoodDark', 'WoodLight'), ('PlasterWhite', 'PlasterPink'))[i]
    for x in (-0.17, 0.17):
        for z in (-0.13, 0.13): pezinho(p, x, z, 0.16, 0.02, 0.012, 'WoodDark', 0.02)
    p.bloco(-0.22, 0.15, -0.18, 0.22, 0.5, 0.17, cor, 0.01)
    p.bloco(-0.24, 0.495, -0.2, 0.24, 0.525, 0.2, cor, 0.01)
    folhaPorta(p, -0.215, 0.33, 0.215, 0.49, 0.168, f, puxa=(0, 0.41, 0.09, False, 'Brass'))
    folhaPorta(p, -0.215, 0.16, 0.215, 0.33, 0.168, f, puxa=(0, 0.245, 0.09, False, 'Brass'))
    abajurEm(p, 0.05, 0.525, -0.04, i)
    p.torno([(0.045, 0.0), (0.045, 0.035)], 'ClothRed', 14, (-0.14, 0.575, 0.03), 'z')
    p.torno([(0.038, 0.034), (0.037, 0.04)], claro, 14, (-0.14, 0.575, 0.03), 'z')
    p.bloco(-0.142, 0.575, 0.069, -0.138, 0.602, 0.074, 'ClothBlack')
    p.bloco(-0.14, 0.573, 0.069, -0.118, 0.577, 0.074, 'ClothBlack')
    for s in (-1, 1): p.cano([(-0.14 + s * 0.025, 0.54, 0.045), (-0.14 + s * 0.035, 0.525, 0.045)], 0.006, inox, 5)


def abajurEm(p, x, y, z, i):
    corpo, cupula = (('PlasterMint', 'PlasterCream'), ('CopperWorn', 'PlasterOchre'), ('Brass', 'PlasterPink'))[i]
    p.torno([(0.06, 0), (0.06, 0.012), (0.03, 0.03), (0.055, 0.09), (0.05, 0.14), (0.018, 0.18), (0.012, 0.24)], corpo, 14, (x, y, z))
    p.torno([(0.04, 0.215), (0.05, 0.25), (0.02, 0.29)], 'HotSpark', 10, (x, y, z), em='g')
    p.torno([(0.13, 0.2), (0.075, 0.37), (0.07, 0.37), (0.124, 0.2)], cupula, 18, (x, y, z), tampas=(False, False))
    p.torno([(0.134, 0.198), (0.132, 0.212)], corpo, 18, (x, y, z), tampas=(False, False))


@cid('abajur', 0.27, 0.27, 0.37, 'abajur aceso', onde='tampo', solido=None, luz=(0, 0.28, 0), variantes=3)
def abajur(p, rng, i): abajurEm(p, 0, 0, 0, i)


@cid('abajur_pe', 0.45, 0.45, 1.61, 'luminária de pé ao lado do sofá', luz=(0, 1.45, 0), variantes=2)
def abajurPe(p, rng, i):
    p.torno([(0.15, 0), (0.15, 0.02), (0.03, 0.045)], 'WoodDark', 16)
    p.cano([(0, 0.03, 0), (0, 1.4, 0)], 0.013, 'Brass', 8)
    p.torno([(0.05, 1.36), (0.06, 1.43), (0.03, 1.48)], 'HotSpark', 10, em='g')
    p.torno([(0.22, 1.32), (0.14, 1.6), (0.132, 1.6), (0.212, 1.32)], ('PlasterCream', 'CopperWorn')[i], 20, tampas=(False, False))
    for r, y in ((0.224, 1.315), (0.145, 1.59)): p.torno([(r, y), (r - 0.003, y + 0.015)], 'Brass', 20, tampas=(False, False))
    p.cano([(0, 1.48, 0), (0, 1.6, 0)], 0.006, 'Brass', 6)
    for a in range(3): p.cano([(0, 1.585, 0), (math.cos(a * 2.094) * 0.137, 1.585, math.sin(a * 2.094) * 0.137)], 0.004, 'Brass', 4)


@cid('luminaria_globo', 0.50, 0.50, 0.66, 'globo de vidro pendurado, aceso', onde='teto', solido=None, luz=(0, -0.6, 0), variantes=2)
def luminariaGlobo(p, rng, i):
    p.torno([(0.06, 0), (0.06, -0.02), (0.02, -0.04)], 'Brass', 12)
    p.cano([(0, 0, 0), (0, -0.38, 0)], 0.007, 'ClothBlack' if i else 'Brass', 6)
    p.torno([(0.05, -0.36), (0.06, -0.42)], 'Brass', 12)
    if i: p.torno([(0.05, -0.38), (0.24, -0.52), (0.25, -0.54), (0.235, -0.53), (0.045, -0.4)], 'CopperWorn', 20)
    p.torno([(0.05, -0.41), (0.115, -0.46), (0.135, -0.53), (0.115, -0.6), (0.06, -0.65), (0.01, -0.66)], 'HotSpark', 18, em='g')


def ventila(p, y, z, r, cor):
    p.torno([(0.06, z - 0.15), (0.075, z - 0.12), (0.075, z - 0.02), (0.05, z)], cor, 14, (0, y, 0), 'z')
    for q in range(4):
        a = math.tau * q / 4 + 0.3
        pts = []
        for t in (0.2, 0.55, 0.92):
            l = 0.34 * t + 0.12
            pts.append([(math.cos(a + e * l) * r * t, y + math.sin(a + e * l) * r * t, z + 0.045 - e * 0.02) for e in (-1, 0, 1)])
        p.folha(pts, 'PlasterSky', 0.005)
    p.torno([(0.04, z), (0.04, z + 0.06), (0.02, z + 0.075)], cor, 12, (0, y, 0), 'z')
    n = 22
    for zz, f in ((z - 0.01, 1), (z + 0.085, 1), (z + 0.1, 0.55), (z - 0.03, 0.6)): p.cano([(math.cos(math.tau * s / n) * r * f, y + math.sin(math.tau * s / n) * r * f, zz) for s in range(n)], 0.006, inox, 4, fechado=True)
    for q in range(12):
        a = math.tau * q / 12
        c, s = math.cos(a), math.sin(a)
        p.cano([(c * 0.05, y + s * 0.05, z - 0.04), (c * r, y + s * r, z - 0.01), (c * r, y + s * r, z + 0.085), (c * 0.03, y + s * 0.03, z + 0.108)], 0.0035, inox, 4)
    p.torno([(0.045, z + 0.1), (0.04, z + 0.115)], cor, 12, (0, y, 0), 'z')


@cid('ventilador_pe', 0.43, 0.40, 1.37, 'ventilador de coluna', variantes=2)
def ventiladorPe(p, rng, i):
    cor = ('PlasterMint', 'PlasterCream')[i]
    p.torno([(0.2, 0), (0.2, 0.02), (0.05, 0.06)], cor, 18)
    p.cano([(0, 0.05, 0), (0, 0.7, 0)], 0.022, inox, 10)
    p.cano([(0, 0.68, 0), (0, 1.12, 0)], 0.014, inox, 8)
    p.torno([(0.03, 0.66), (0.03, 0.72)], 'ClothBlack', 10)
    ventila(p, 1.15, 0.06, 0.21, cor)


@cid('ventilador_mesa', 0.29, 0.27, 0.37, 'ventilador de mesa', onde='tampo', variantes=2)
def ventiladorMesa(p, rng, i):
    cor = ('ClothNavy', 'CopperWorn')[i]
    p.torno([(0.1, 0), (0.1, 0.02), (0.04, 0.05), (0.025, 0.16)], cor, 16)
    for q in range(3): p.torno([(0.01, 0.05), (0.01, 0.062)], claro, 8, (-0.03 + q * 0.03, 0.03, 0.03), 'z')
    ventila(p, 0.22, 0.05, 0.14, cor)


@cid('cortina_cidade', 2.40, 0.13, 1.98, 'par de cortinas para janela de 1,6 m; y 0 = barra', onde='parede', solido=None, variantes=4)
def cortinaCidade(p, rng, i):
    cor, barra = (('PlasterOchre', 'CopperWorn'), ('PlasterMint', 'PaintGreen'), ('PlasterPeach', 'PlasterCream'), ('PlasterSky', 'ClothNavy'))[i]
    p.cano([(-1.15, 1.95, 0.08), (1.15, 1.95, 0.08)], 0.014, 'Brass', 8)
    for s in (-1, 1):
        p.bola((s * 1.17, 1.95, 0.08), 0.03, 'Brass', 1)
        p.cano([(s * 1.05, 1.95, 0.0), (s * 1.05, 1.95, 0.08)], 0.01, 'Brass', 6)
        n = 12
        def onda(x0, x1): return [(s * (x1 - (x1 - x0) * q / n), 0.08 + 0.026 * (1 if q % 2 else -1)) for q in range(n + 1)]
        lin = [(1.95, 0.56, 1.1), (1.9, 0.56, 1.1), (1.3, 0.66, 1.1), (0.8, 0.84, 1.1), (0.5, 0.74, 1.12), (0.12, 0.7, 1.13)]
        fil = [[(x, y, z) for x, z in onda(a, c)] for y, a, c in lin]
        ult = [[(x, y, z) for x, z in onda(a, c)] for y, a, c in ((0.12, 0.7, 1.13), (0.0, 0.69, 1.135))]
        if s < 0: fil, ult = [l[::-1] for l in fil], [l[::-1] for l in ult]
        p.folha(fil, cor, 0.012, liso=False)
        p.folha(ult, barra, 0.012, liso=False)
        p.bloco(s * 0.97 - 0.15, 0.77, 0.03, s * 0.97 + 0.15, 0.83, 0.122, barra, 0.012)


@cid('persiana', 1.70, 0.09, 1.50, 'persiana de lâminas para janela de 1,6 m', onde='parede', solido=None, variantes=3)
def persianaLaminas(p, rng, i):
    cor = (claro, 'PlasterCream', 'PlasterMint')[i]
    p.bloco(-0.85, 1.5, 0, 0.85, 1.56, 0.07, cor, 0.008)
    for q in range(21):
        with p.frame(0, 1.46 - q * 0.066, 0.036, 0, 32): p.bloco(-0.84, -0.002, -0.028, 0.84, 0.003, 0.028, cor)
    p.bloco(-0.84, 0.06, 0.015, 0.84, 0.085, 0.057, cor, 0.006)
    for x in (-0.6, 0.6): p.bloco(x - 0.01, 0.08, 0.064, x + 0.01, 1.5, 0.067, 'WinterShade')
    p.cano([(0.75, 1.5, 0.078), (0.75, 0.55, 0.078)], 0.004, claro, 4)
    p.torno([(0.012, 0.0), (0.006, 0.05)], 'WoodLight', 6, (0.75, 0.51, 0.078))


def cena(p, w, h, z, i):
    if i == 0:
        p.bloco(-w / 2, h * 0.55, z, w / 2, h, z + 0.0045, 'PlasterOchre')
        p.bloco(-w / 2, 0, z, w / 2, h * 0.55, z + 0.004, 'AirlinerTeal')
        p.torno([(h * 0.16, z), (h * 0.16, z + 0.009)], 'JumpOrange', 18, (-w * 0.18, h * 0.62, 0), 'z')
        for q in range(4): p.bloco(-w * 0.32 + q * 0.03, h * (0.48 - q * 0.1), z, w * 0.02 - q * 0.02, h * (0.5 - q * 0.1), z + 0.0095, 'PlasterOchre')
        p.prisma([(w * 0.1, h * 0.42), (w * 0.34, h * 0.42), (w * 0.4, h * 0.52), (w * 0.05, h * 0.52)], 'z', z, z + 0.012, 'TimberRed')
        p.prisma([(w * 0.2, h * 0.54), (w * 0.36, h * 0.54), (w * 0.2, h * 0.85)], 'z', z, z + 0.012, claro)
    elif i == 1:
        p.bloco(-w / 2, 0, z, w / 2, h, z + 0.004, 'PlasterCream')
        for x, y, r, c in ((-0.2, 0.6, 0.24, 'CopperWorn'), (0.16, 0.38, 0.2, 'PlasterOchre'), (0.2, 0.74, 0.12, 'AirlinerTeal')): p.torno([(r * h, z), (r * h, z + 0.008 + r * 0.02)], c, 20, (x * w, y * h, 0), 'z')
        p.bloco(-w * 0.35, h * 0.18, z, w * 0.1, h * 0.21, z + 0.0095, 'WoodDark')
    else:
        p.bloco(-w / 2, 0, z, w / 2, h, z + 0.004, 'PlasterSky')
        p.prisma([(-w * 0.12, h * 0.1), (w * 0.12, h * 0.1), (w * 0.16, h * 0.42), (-w * 0.16, h * 0.42)], 'z', z, z + 0.012, 'CopperWorn')
        for x, y, c in ((-0.18, 0.62, 'ClothRed'), (0.02, 0.76, 'PlasterOchre'), (0.2, 0.6, 'BlossomPink')):
            p.barra((x * w * 0.3, h * 0.42, z + 0.004), (x * w, y * h, z + 0.004), 0.01, 0.006, 'PaintGreen')
            for a in range(5): p.torno([(h * 0.045, z + 0.004), (h * 0.045, z + 0.011)], c, 8, (x * w + math.cos(a * 1.257) * h * 0.055, y * h + math.sin(a * 1.257) * h * 0.055, 0), 'z')
            p.torno([(h * 0.035, z + 0.004), (h * 0.035, z + 0.016)], claro, 8, (x * w, y * h, 0), 'z')


@cid('quadro_cidade', 0.98, 0.04, 0.80, 'quadro: barco ao pôr do sol, círculos ou flores', onde='parede', solido=None, variantes=3)
def quadroCidade(p, rng, i):
    w, h = (0.9, 0.6) if i < 2 else (0.56, 0.72)
    cor = ('WoodDark', 'WoodLight', 'Brass')[i]
    for x0, y0, x1, y1 in ((-w / 2 - 0.04, -0.04, w / 2 + 0.04, 0.0), (-w / 2 - 0.04, h, w / 2 + 0.04, h + 0.04), (-w / 2 - 0.04, 0, -w / 2, h), (w / 2, 0, w / 2 + 0.04, h)): p.bloco(x0, y0, 0, x1, y1, 0.035, cor, 0.007)
    p.bloco(-w / 2, 0, 0, w / 2, h, 0.012, claro)
    cena(p, w - 0.001, h, 0.012, i)


@cid('tapete_cidade', 2.54, 1.60, 0.04, 'tapete de sala com listras e franja', solido=None, variantes=3)
def tapeteCidade(p, rng, i):
    a, c, e = (('CopperWorn', 'PlasterOchre', 'PlasterCream'), ('AirlinerTeal', 'PlasterMint', 'PlasterCream'), ('ClothNavy', 'PlasterSky', claro))[i]
    p.bloco(-1.2, 0, -0.8, 1.2, 0.014, 0.8, a)
    for x0, z0, x1, z1, cor, y in ((-1.08, -0.68, 1.08, 0.68, e, 0.019), (-1.02, -0.62, 1.02, 0.62, a, 0.024), (-0.7, -0.4, 0.7, 0.4, c, 0.029), (-0.62, -0.32, 0.62, 0.32, a, 0.034)): p.bloco(x0, y - 0.0095, z0, x1, y, z1, cor)
    for x in (-0.36, 0, 0.36): p.prisma([(x - 0.15, 0), (x, -0.22), (x + 0.15, 0), (x, 0.22)], 'y', 0.02, 0.0385, e)
    for s in (-1, 1):
        for q in range(24): p.bloco(min(s * 1.2, s * 1.27), 0, -0.785 + q * 0.066, max(s * 1.2, s * 1.27), 0.008, -0.755 + q * 0.066, e)


def roupa(p, x, y, z, tipo, cor):
    if tipo == 0: p.prisma([(x - 0.2, y - 0.6), (x + 0.2, y - 0.6), (x + 0.2, y - 0.2), (x + 0.32, y - 0.27), (x + 0.36, y - 0.14), (x + 0.2, y), (x + 0.08, y), (x, y - 0.06), (x - 0.08, y), (x - 0.2, y), (x - 0.36, y - 0.14), (x - 0.32, y - 0.27), (x - 0.2, y - 0.2)], 'z', z - 0.012, z + 0.012, cor)
    elif tipo == 1: p.prisma([(x - 0.17, y), (x - 0.19, y - 0.85), (x - 0.03, y - 0.85), (x, y - 0.3), (x + 0.03, y - 0.85), (x + 0.19, y - 0.85), (x + 0.17, y)], 'z', z - 0.012, z + 0.012, cor)
    else:
        n = 8
        p.folha([[(x + 0.55 - q * 1.1 / n, yy, z + 0.03 * math.sin(q * 1.6 + yy * 2)) for q in range(n + 1)] for yy in (y - 0.95, y - 0.5, y + 0.005)][::-1], cor, 0.012)
    for u in ((-0.13, 0.13) if tipo < 2 else (-0.45, 0, 0.45)): p.bloco(x + u - 0.008, y - 0.05, z - 0.022, x + u + 0.008, y + 0.035, z + 0.022, 'WoodLight')


@cid('varal_roupa', 3.86, 0.70, 2.10, 'dois postes com roupa no fio', solido=[(-1.95, 0, -0.06, -1.83, 2.1, 0.06), (1.83, 0, -0.06, 1.95, 2.1, 0.06)], centra='', fora=True, variantes=2)
def varalRoupa(p, rng, i):
    for s in (-1, 1):
        p.cano([(s * 1.89, 0, 0), (s * 1.89, 2.1, 0)], 0.04, 'WoodDark', 8)
        p.bloco(s * 1.89 - 0.03, 1.92, -0.35, s * 1.89 + 0.03, 1.98, 0.35, 'WoodDark', 0.007)
    fio = lambda x: 1.95 - 0.1 * (1 - (x / 1.89) ** 2)
    for z in (-0.28, 0.28): p.cano([(x, fio(x), z) for x in (-1.89, -1.2, -0.5, 0.5, 1.2, 1.89)], 0.006, claro, 4)
    cores = (('ClothRed', claro, 'PlasterSky', 'Denim', 'PlasterOchre'), ('PlasterMint', 'PlasterPink', claro, 'ClothNavy', 'JumpOrange'))[i]
    for q, (x, z, t) in enumerate(((-1.35, 0.28, 0), (-0.35, 0.28, 2), (0.75, 0.28, 1), (1.3, 0.28, 0), (-1.2, -0.28, 1), (0.6, -0.28, 2))): roupa(p, x, fio(x) - 0.02, z, t, cores[q % 5])


@cid('varal_parede', 1.94, 0.63, 1.03, 'varal de janela com roupa, para fachada', onde='parede', solido=None, fora=True, variantes=2)
def varalParede(p, rng, i):
    for s in (-1, 1):
        p.bloco(s * 0.95 - 0.02, 0.9, 0, s * 0.95 + 0.02, 1.1, 0.02, 'MetalDark')
        p.cano([(s * 0.95, 1.05, 0.0), (s * 0.95, 1.05, 0.62)], 0.012, 'MetalLight', 6)
        p.cano([(s * 0.95, 0.92, 0.0), (s * 0.95, 1.04, 0.45)], 0.009, 'MetalLight', 6)
    for z in (0.3, 0.58): p.cano([(-0.95, 1.05, z), (0.95, 1.05, z)], 0.005, claro, 4)
    cores = (('PlasterSky', 'ClothRed', claro), ('PlasterOchre', 'PlasterMint', 'Denim'))[i]
    for x, z, t, c in ((-0.55, 0.58, 0, 0), (0.35, 0.58, 2, 2), (-0.3, 0.3, 1, 1), (0.6, 0.3, 0, 1)): roupa(p, x, 1.03, z, t, cores[c])


@cid('botijao', 0.40, 0.37, 0.52, 'botijão de gás com mangueira', variantes=2)
def botijao(p, rng, i):
    cor = ('SteelGrayLight', 'ClothBlue')[i]
    p.torno([(0.15, 0), (0.16, 0.0), (0.16, 0.05), (0.14, 0.05)], cor, 16)
    p.torno([(0.1, 0.03), (0.17, 0.07), (0.18, 0.13), (0.18, 0.31), (0.15, 0.38), (0.07, 0.42), (0.03, 0.425)], cor, 18)
    p.torno([(0.183, 0.215), (0.183, 0.225)], 'MetalLight', 18, tampas=(False, False))
    for a in (0.5, 2.6, 4.7): p.cano([(math.cos(a) * 0.12, 0.37, math.sin(a) * 0.12), (math.cos(a) * 0.12, 0.5, math.sin(a) * 0.12)], 0.012, cor, 6)
    p.cano([(math.cos(math.tau * s / 16) * 0.12, 0.5, math.sin(math.tau * s / 16) * 0.12) for s in range(16)], 0.012, cor, 6, fechado=True)
    p.torno([(0.025, 0.42), (0.02, 0.47), (0.03, 0.475), (0.03, 0.49)], 'Brass', 10)
    p.cano([(0.02, 0.46, 0), (0.12, 0.45, 0.03), (0.21, 0.3, 0.05), (0.2, 0.02, 0.09)], 0.01, 'JumpOrange', 6, 0.08)


@cid('filtro_barro', 0.34, 0.30, 0.52, 'filtro de barro com torneira', onde='tampo')
def filtroBarro(p, rng, i):
    p.torno([(0.1, 0), (0.115, 0.015), (0.12, 0.05), (0.13, 0.1), (0.13, 0.2), (0.12, 0.235), (0.125, 0.245), (0.125, 0.26), (0.128, 0.3), (0.13, 0.4), (0.12, 0.435), (0.13, 0.44), (0.13, 0.455), (0.05, 0.48), (0.02, 0.485), (0.03, 0.505), (0.015, 0.52)], lambda q, s: 'DesertVarnish' if q in (6, 11) else 'CopperWorn', 18)
    p.torno([(0.012, 0.115), (0.012, 0.165)], claro, 8, (0, 0.07, 0), 'z')
    p.cano([(0, 0.07, 0.155), (0, 0.045, 0.158)], 0.009, claro, 6)
    p.bloco(-0.02, 0.083, 0.148, 0.02, 0.092, 0.16, 'ClothBlue')
    p.cano([(0, 0.07, 0.15), (0, 0.088, 0.153)], 0.005, claro, 6)
    p.torno([(0.024, 0), (0.03, 0.09), (0.026, 0.09), (0.02, 0.01)], 'Glass', 10, (0.18, 0, 0.06))


@cid('violao', 0.37, 0.36, 1.14, 'violão no suporte', variantes=2)
def violao(p, rng, i):
    cor = ('LogLight', 'TimberRed')[i]
    for s in (-1, 1): p.cano([(0, 0.42, -0.13), (s * 0.17, 0.02, 0.1)], 0.01, 'ClothBlack', 6)
    p.cano([(0, 0.62, -0.12), (0, 0.42, -0.13), (0, 0.01, -0.22)], 0.01, 'ClothBlack', 6)
    for s in (-1, 1): p.cano([(s * 0.1, 0.18, 0.0), (s * 0.1, 0.17, 0.1), (s * 0.1, 0.2, 0.12)], 0.009, 'ClothBlack', 6)
    with p.frame(0, 0.18, 0.045, 0, -10):
        meio = [(0.03, 0.0), (0.12, 0.02), (0.18, 0.09), (0.185, 0.16), (0.14, 0.235), (0.115, 0.28), (0.13, 0.34), (0.135, 0.38), (0.1, 0.44), (0.03, 0.46)]
        contorno = meio + [(-x, y) for x, y in reversed(meio)]
        anel = lambda f, z: [(x * f, 0.23 + (y - 0.23) * f, z) for x, y in contorno]
        p.aneis([anel(0.97, -0.045), anel(1, -0.04), anel(1, 0.035), anel(0.97, 0.04)], lambda q, s: ('WoodDark', 'WoodDark', 'PlasterCream')[q], tampas=(True, False))
        p.aneis([anel(0.97, 0.0385), anel(0.965, 0.0405)], cor, tampas=(False, True))
        p.torno([(0.052, 0.04), (0.052, 0.0445)], 'WoodDark', 18, (0, 0.29, 0), 'z')
        p.torno([(0.042, 0.044), (0.041, 0.0485)], 'ClothBlack', 18, (0, 0.29, 0), 'z')
        p.bloco(-0.07, 0.1, 0.039, 0.07, 0.122, 0.052, 'WoodDark', 0.0)
        p.bloco(-0.025, 0.36, 0.02, 0.025, 0.84, 0.052, 'WoodDark', 0.006)
        for q in range(8): p.bloco(-0.025, 0.47 + q * 0.045, 0.051, 0.025, 0.473 + q * 0.045, 0.0555, 'MetalLight')
        p.prisma([(-0.025, 0.83), (0.025, 0.83), (0.038, 0.97), (-0.038, 0.97)], 'z', 0.015, 0.045, cor)
        for s in (-1, 1):
            for q in range(3): p.bloco(min(s * 0.028, s * 0.058), 0.86 + q * 0.04, 0.024, max(s * 0.028, s * 0.058), 0.875 + q * 0.04, 0.036, claro)
        for q in range(6): p.bloco(-0.0165 + q * 0.0062, 0.11, 0.0575, -0.015 + q * 0.0062, 0.85, 0.0588, 'WinterShade')


@cid('brinquedos', 0.84, 0.61, 0.29, 'caminhão, bola, blocos e urso no chão', solido=None, variantes=2)
def brinquedos(p, rng, i):
    with p.frame(-0.25, 0, 0.05, 25):
        for x in (-0.06, 0.06):
            for z in (-0.11, 0.1): p.torno([(0.035, x - 0.015), (0.035, x + 0.015)], 'ClothBlack', 12, (0, 0.035, z), 'x')
        p.bloco(-0.055, 0.035, -0.17, 0.055, 0.055, 0.16, 'SteelGrayDark')
        p.bloco(-0.07, 0.05, 0.06, 0.07, 0.15, 0.17, 'ClothRed', 0.012)
        p.bloco(-0.055, 0.1, 0.165, 0.055, 0.14, 0.175, 'PlasterSky')
        for x0, z0, x1, z1 in ((-0.075, -0.18, 0.075, 0.04),): p.bloco(x0, 0.055, z0, x1, 0.12, z1, 'MechaYellow', 0.01)
        p.bola((0.02, 0.12, -0.06), (0.05, 0.03, 0.08), 'Soil', 1)
    n = 10
    c = Vector((0.05, 0.11, -0.2))
    antes = len(p.k.bm.faces)
    p.bola(c, 0.11, 'PlasterCream', 2)
    p.k.bm.faces.ensure_lookup_table()
    for f in list(p.k.bm.faces)[antes:]:
        q = f.calc_center_median() - c
        f.material_index = p.k.slot((('ClothRed', claro, 'ClothBlue'), ('PlasterOchre', 'AirlinerTeal', claro))[i][int((math.atan2(q.z, q.x) + math.pi) / math.tau * 6) % 3])
    for x, z, y, cor, g in ((0.27, 0.12, 0, 'ClothBlue', 10), (0.36, 0.14, 0, 'MechaYellow', -8), (0.315, 0.13, 0.08, 'ClothRed', 30), (0.2, 0.24, 0, 'PaintGreen', 40)):
        with p.frame(x, y, z, g): p.bloco(-0.04, 0, -0.04, 0.04, 0.08, 0.04, cor, 0.007)
    pelo = ('LogLight', 'BarkLight')[i]
    with p.frame(0.33, 0, -0.18, 20):
        p.bola((0, 0.09, 0), (0.075, 0.09, 0.065), pelo, 1)
        p.bola((0, 0.095, 0.03), (0.05, 0.06, 0.045), 'PlasterCream', 1)
        p.bola((0, 0.215, 0.005), (0.065, 0.06, 0.058), pelo, 1)
        p.bola((0, 0.2, 0.055), (0.027, 0.022, 0.02), 'PlasterCream', 1)
        p.bola((0, 0.207, 0.074), 0.009, 'ClothBlack', 0)
        for s in (-1, 1):
            p.bola((s * 0.05, 0.265, 0), (0.024, 0.024, 0.014), pelo, 1)
            p.bola((s * 0.025, 0.23, 0.055), 0.008, 'ClothBlack', 0)
            p.bola((s * 0.05, 0.03, 0.08), (0.03, 0.03, 0.055), pelo, 1)
            p.bola((s * 0.085, 0.11, 0.035), (0.026, 0.05, 0.03), pelo, 1)
        p.bloco(-0.03, 0.15, 0.04, 0.03, 0.17, 0.066, 'ClothRed', 0.006)


@cid('estante_sala', 1.62, 0.42, 1.91, 'estante com livros, rádio, vaso e enciclopédia', frente=0.6, variantes=2)
def estanteSala(p, rng, i):
    cor = ('WoodLight', 'WoodDark')[i]
    for x in (-0.79, -0.27, 0.25, 0.77): p.bloco(x, 0, -0.17, x + 0.024, 1.9, 0.17, cor, 0.0)
    p.bloco(-0.79, 0.0, -0.18, 0.79, 1.9, -0.165, 'WoodDark')
    p.bloco(-0.81, 1.88, -0.185, 0.81, 1.91, 0.185, cor, 0.008)
    p.bloco(-0.78, 0.03, -0.16, 0.78, 0.055, 0.16, cor)
    for y in (0.5, 0.95, 1.4): p.bloco(-0.78, y, -0.16, 0.78, y + 0.024, 0.165, cor)
    for q in range(3):
        x0 = -0.79 + q * 0.52
        folhaPorta(p, x0 + 0.01, 0.055, x0 + 0.53, 0.5, 0.168, 'WoodDark' if not i else 'WoodLight', puxa=(x0 + 0.27, 0.42, 0.1, False, 'Brass'))
    def livrosEm(x0, x1, y, alto, cheio=1.0):
        x = x0
        while x < x0 + (x1 - x0) * cheio - 0.05:
            g, h = rng.uniform(0.028, 0.055), alto * rng.uniform(0.72, 1)
            c = rng.choice(('TimberRed', 'ClothNavy', 'PaintGreen', 'PlasterOchre', 'WoodDark', 'AirlinerTeal', 'PlasterCream'))
            p.bloco(x, y, -0.12, x + g - 0.002, y + h, 0.08 + rng.uniform(0, 0.03), c)
            x += g
    livrosEm(-0.76, -0.28, 0.974, 0.3)
    livrosEm(0.28, 0.76, 1.424, 0.3, 0.7)
    livrosEm(-0.24, 0.24, 1.424, 0.28, 0.6)
    for q in range(10): p.bloco(0.28 + q * 0.046, 0.524, -0.1, 0.324 + q * 0.046, 0.82, 0.1, 'TimberRed')
    for q in range(10): p.bloco(0.283 + q * 0.046, 0.72, 0.098, 0.321 + q * 0.046, 0.75, 0.1045, 'Brass')
    p.bloco(-0.2, 0.974, -0.08, 0.2, 1.2, 0.09, 'WoodDark' if not i else 'WoodLight', 0.012)
    p.bloco(-0.18, 1.0, 0.088, 0.05, 1.18, 0.096, 'KhakiLight')
    for q in range(5): p.bloco(-0.17, 1.018 + q * 0.032, 0.095, 0.04, 1.026 + q * 0.032, 0.1005, 'KhakiDark')
    p.bloco(0.065, 1.13, 0.088, 0.185, 1.17, 0.097, 'HotSpark', em='g')
    for x in (0.09, 0.155): botao(p, x, 1.05, 0.088, 0.025, claro, 'ClothRed')
    p.torno([(0.05, 0.524), (0.08, 0.6), (0.07, 0.68), (0.03, 0.74), (0.04, 0.77)], 'AirlinerTeal', 14, (-0.02, 0, 0))
    p.torno([(0.06, 1.424), (0.075, 1.52)], 'CopperWorn', 12, (-0.52, 0, 0))
    planta(p, -0.52, 1.5, 0, 0.18, 0.24, 9, seed=3, larg=0.07)
    p.bloco(-0.7, 0.524, -0.1, -0.35, 0.58, 0.12, 'ClothBlack', 0.007)
    p.bloco(-0.68, 0.58, -0.08, -0.37, 0.61, 0.1, 'PlasterOchre')


segundas = ['geladeira_cidade', 'microondas', 'maquina_lavar', 'tanque_roupa', 'vaso_banheiro', 'pia_coluna', 'box_banho', 'espelho_banheiro', 'botijao', 'filtro_barro']
terceiras = ['criado_mudo_cidade', 'abajur', 'abajur_pe', 'luminaria_globo', 'ventilador_pe', 'ventilador_mesa', 'violao', 'brinquedos', 'quadro_cidade', 'estante_sala']
quartas = ['cortina_cidade', 'persiana', 'tapete_cidade', 'varal_roupa', 'varal_parede']
grupos = {'casa_a': primeiras[:8], 'casa_b': primeiras[8:], 'casa_c': segundas, 'casa_d': terceiras, 'casa_e': quartas}

if __name__ == '__main__': trabalha(__file__, grupos)
