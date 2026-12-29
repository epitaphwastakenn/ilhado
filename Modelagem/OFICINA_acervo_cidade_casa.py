from OFICINA_acervo_cidade_kit import *

tecidos = ((('Verdigris', 'VerdigrisDark'), ('RoofTile', 'RoofTileDark'), ('KhakiLight', 'KhakiDark')))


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
        p.bloco(-0.07, 0, -0.04, 0.07, 0.005, 0.09, 'RoofTile')


def televisor(p, x, y, z, w=0.62, h=0.46, d=0.42, cor='WoodDark', ligada=True, mesa=True):
    with p.frame(x, y, z):
        laje(p, 0, 0.03, 0, w, h, d * 0.62, 0.03, cor, 0.012, 2)
        with p.frame(0, 0.03, -d * 0.28): p.aneis([[(u, h * 0.5 + v, 0.0) for u, v in redondo(w * 0.86, h * 0.84, 0.04)], [(u, h * 0.5 + v, -d * 0.24) for u, v in redondo(w * 0.5, h * 0.52, 0.04)]], 'ClothBlack')
        f = d * 0.31
        tela = w * 0.7
        cxTela = w * 0.12
        p.aneis([[(cxTela + u, 0.03 + h * 0.52 + v, f + t) for u, v in redondo(a, c, 0.05, 3)] for a, c, t in ((tela, h * 0.86, -0.01), (tela, h * 0.86, 0.018), (tela * 0.95, h * 0.8, 0.018), (tela * 0.93, h * 0.78, 0.004))], 'ClothBlack')
        p.aneis([[(cxTela + u, 0.03 + h * 0.52 + v, f + t) for u, v in redondo(tela * a, h * 0.8 * a, 0.05, 3)] for a, t in ((0.96, 0.002), (0.9, 0.012), (0.6, 0.022))], 'CharLens' if not ligada else 'BossReserved01', em='g' if ligada else 'k', liso=True)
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
    p.torno([(0.05, 0.5), (0.06, 0.53), (0.035, 0.62), (0.02, 0.66), (0.03, 0.69)], ('PlasterSky', 'RoofTile')[i], 12, (-0.55, 0, 0))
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
def camaCasalCidade(p, rng, i): camaDe(p, 1.5, 2.0, (('PlasterSky', 'BossReserved05'), ('PlasterPeach', 'RoofTile'), ('PlasterMint', 'PaintGreen'))[i], 2, (('WoodLight', 'LogLight'), ('WoodDark', 'WoodLight'), ('WoodLight', 'LogLight'))[i])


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
    cor = ('RoofTile', 'AirlinerTeal', 'PlasterOchre', 'PlasterCream')[i]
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
    cor = (claro, 'PlasterCream', 'RoofTile')[i]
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
grupos = {'casa_a': primeiras[:8], 'casa_b': primeiras[8:]}

if __name__ == '__main__': trabalha(__file__, grupos)
