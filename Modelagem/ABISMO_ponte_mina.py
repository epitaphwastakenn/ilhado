from ABISMO_ponte_dentro import *

poco_x, poco_z = 21.0, -17.4


def ferraria_sul():
    b = bloco('ferrariasul')
    x0, x1, z0, z1, f1, beiral, t = -10.0, -rua, -26.4, -17.4, 3.6, 6.3, 0.4
    X0, X1, Z0, Z1 = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2
    fs = [furo(X1, -24.3, 2.6, 0.02, 2.95, 'arco', larg=0.26), furo(X1, -20.6, 2.6, 0.02, 2.95, 'arco', larg=0.26), furo(X0, -22.0, 1.5, 0.95, 2.6, 'vazia', **madeira), furo(X0, -19.2, 1.0, 1.0, 2.5, 'janela_arco', **madeira)]
    paredes(b, ret(X0, X1, Z0, Z1), 0, f1 - 0.2, t, fs, fora='castelo', dentro='sala', cunhal=0.6, seed=321)
    a0, a1 = x0 - 0.35, x1 + 0.35
    fs1 = [furo(a1 - 0.15, z, 1.0, f1 + 0.8, f1 + 2.0, 'janela_arco', **madeira) for z in (-24.4, -19.6)] + [furo(a0 + 0.15, -21.9, 1.6, f1 + 0.75, f1 + 2.0, 'vazia', **madeira), furo(-6.8, z1 - 0.15, 1.2, f1, f1 + 2.1, 'porta', folha=True, **madeira)]
    andar_enxaimel(b, a0, a1, z0, z1, f1 - 0.2, beiral - f1 + 0.2, fs1, estilo('reboco_creme', base='CastleStoneLight', tons=('PlasterCream', 'CastleStoneLight')), seed=322)
    laje(b, x0, x1, z0, z1, 0.03, 0.34, 'CastleStoneDark', piso='laje', seed=121)
    Le = math.ceil((f1 - 0.03) / 0.225 - 1e-6) * 0.28
    laje(b, a0, a1, z0, z1, f1, 0.2, 'PlankDark', furos=[(x0, x0 + t + 1.62, -19.4 - Le + 1.4, -19.4)], piso='tabua', teto='WoodDark', seed=122)
    escada(b, x0 + t + 0.8, -19.4 - Le, 0, 0.03, f1, 1.5, 'WoodLight', 'WoodDark', (None, 'madeira'), 0.28, False, 0.225)
    gradil(b, (x0 + t + 1.62, -19.4 - Le + 1.4), (x0 + t + 1.62, -19.5), f1, 0.95, 'WoodDark')
    vigamento(b, x0 + t + 1.7, x1 - t, z0 + t, z1 - t, f1 - 0.2, 'z', 1.5, 0.22, 0.2)
    telhado(b, a0, a1, z0, z1, beiral, 4.0, 'z', 'telha', 0.45, 'reboco', 0.3, seed=123, dentro='reboco', ponta=False)
    tesouras(b, a0 - 0.1, a1 + 0.1, z0, z1, beiral, 4.0, 'z', 2.3)
    chamine(b, -5.4, 0.0, -26.2, 11.6, 1.3, 0.9, seed=14)
    balanco(b, -1, z0, z1, -x0)
    varanda(b, -6.8, f1, z1, 0, 3.0, 1.3)
    placa_rua(b, x1 + 0.38, 3.75, -22.4, 90, 'bigorna')
    i = bloco('ferrariasul1')
    forja(i, -5.6, 0.03, z0 + t, 0, 2.2, True, 3.5)
    bigorna(i, -5.8, 0.03, -23.4, 200)
    barril(i, -7.6, 0.03, -25.4, aberto=True, liquido='AquaShallow')
    suporte_armas(i, -8.0, 0.03, -25.7, 0, 1.6, 61)
    mesa_longa(i, -5.3, 0.03, -18.6, 0, 2.2, 0.9, False, 62)
    lamina(i, -5.5, 0.86, -18.6, 85, 90, 0, 1.0)
    caixa(i, -9.2, 0.03, -24.6, 90, 'castelo')
    saque(i, -4.8, 0.86, -18.6, 0, 'Tools', 0.5, 1)
    saque(i, -7.0, 0.03, -21.4, 0, 'Garage')
    area('ferrariasul1', -6.9, 0.03, -21.9, 6.3, 3.4, 9)
    i = bloco('ferrariasul2')
    cama_palha(i, -5.4, f1, -24.8, 0, 'CastleBannerDark', 64)
    cama_palha(i, -7.2, f1, -25.0, 8, 'ClothBrown', 65)
    for q in range(3): caixote(i, -4.8 - 0.1 * q, f1, -21.8 + 0.9 * q, 9 * q, 0.75)
    saco(i, -5.0, f1, -18.9)
    saco(i, -4.4, f1, -18.7, 40, deitado=True)
    lanterna(i, -6.4, f1 + 1.9, -22.2, tipo='teto', haste=3.64, alcance=9)
    saque(i, -6.6, f1, -22.8, 0, 'Hunting')
    area('ferrariasul2', -6.9, f1, -21.9, 7, 5, 9)


def ruina_sul():
    b = bloco('ruinasul')
    x0, x1, z0, z1, t = rua, 9.8, -22.2, -16.4, 0.4
    X0, X1, Z0, Z1 = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2
    pts = horario(ret(X0, X1, Z0, Z1))
    paredes(b, pts, 0, 5.6, t, [furo(X0, -18.6, 1.4, 0.03, 2.4, 'porta'), furo(X1, -19.4, 1.2, 1.0, 2.6, 'vazia'), furo(X0, -20.9, 1.0, 1.0, 2.4, 'quebrada')], fora='castelo', dentro='reboco', cunhal=0, seed=331, ruinas={0: [(0, 5.0), (0.3, 3.2), (0.6, 1.0), (1, 0.6)], 1: [(0, 0.6), (0.3, 1.8), (0.55, 3.0), (1, 2.4)], 2: [(0, 2.4), (0.5, 4.6), (1, 5.6)], 3: [(0, 5.6), (0.4, 4.0), (0.7, 3.2), (1, 5.0)]})
    laje(b, x0, x1, z0, z1, 0.03, 0.34, 'WoodDark', furos=[(8.2, 9.9, -17.9, -16.3)], piso='tabua', seed=131)
    balanco(b, 1, z0, z1, x1)
    viga_caida(b, (4.6, 3.6, -21.8), (8.6, 0.2, -17.2), 0.26)
    viga_caida(b, (5.8, 4.2, -22.0), (6.6, 0.15, -17.0), 0.24, queimada=True)
    viga_caida(b, (9.4, 2.6, -20.6), (5.0, 0.2, -19.0), 0.2)
    entulho(b, 6.6, 0.03, -20.0, 1.5, 12, 0.6, 132)
    saque(b, 5.0, 0.03, -21.2, 0, 'Living')
    hera(b, 3.62, 3.2, -20.0, -90, 2.0, 2.2, 133)
    cogumelos(b, 8.9, 0.03, -18.9, 0.4, 5, 0.35, 134, alcance=4)
    b2 = bloco('terracosul')
    balaustrada(b2, [(6.0, -22.6), (6.0, -26.9)], 0.005, passo=0.42)
    balaustrada(b2, [(5.7, -22.5), (3.98, -22.5), (3.98, -26.2)], 0.005, passo=0.42)
    lanterna(b2, 3.9, 2.62, -27.4, 90, 'poste', alcance=9, forca=1.8)
    balaustrada(b2, [(-6.0, -16.0), (-3.7, -16.0)], 0.005, passo=0.42)
    balaustrada(b2, [(3.7, -16.0), (6.0, -16.0)], 0.005, passo=0.42)


def elevador():
    b = bloco('elevador')
    X, Z = 2.9, 1.35
    topo, baixo = 6.2, fundo - 5
    k = b.k
    colunas = [(sx * X, sz * Z) for sx in (-1, 0, 1) for sz in (-1, 1)]
    with b.frame(poco_x, 0, poco_z):
        for px, pz in colunas:
            k.tijolo(px - 0.13, baixo, pz - 0.13, px + 0.13, topo, pz + 0.13, 'DrillIron', sem='b')
            b.solido(px - 0.13, baixo, pz - 0.13, px + 0.13, topo, pz + 0.13)
        n = 13
        passo = (topo - baixo) / n
        for i in range(n + 1):
            y = baixo + i * passo
            for sz in (-1, 1): k.tijolo(-X, y - 0.08, sz * Z - 0.07, X, y + 0.08, sz * Z + 0.07, 'Rust' if i % 3 == 0 else 'DrillIron')
            for sx in (-1, 0, 1): k.tijolo(sx * X - 0.07, y - 0.08, -Z, sx * X + 0.07, y + 0.08, Z, 'DrillIron')
            if i == n: continue
            y1 = y + passo
            if y1 > 0.5 and y < 3.4: continue
            for sz in (-1, 1):
                for a, c in ((-X, 0), (0, X)):
                    if (i + (a < 0)) % 2: a, c = c, a
                    b.d.tube((a, y, sz * Z), (c, y1, sz * Z), 0.045, None, 4, 'DrillIron', (False, False), False)
            for sx in (-1, 1): b.d.tube((sx * X, y, -Z if i % 2 else Z), (sx * X, y1, Z if i % 2 else -Z), 0.045, None, 4, 'DrillIron', (False, False), False)
        for sx in (-0.5, 0.5):
            for q in (-0.62, 0.62): k.tijolo(sx * X + q * 1.75 - 0.04, baixo, -Z + 0.12, sx * X + q * 1.75 + 0.04, topo - 0.4, -Z + 0.2, 'DrillWorn', sem='bc')
        k.tijolo(-X - 0.3, topo, -Z - 0.3, X + 0.3, topo + 0.25, Z + 0.3, 'DrillPaintDark')
        for sx in (-0.5, 0.5):
            with b.frame(sx * X, topo + 1.05, 0.0, 90): roda(b, 0, 0, 0, 0.75, 6, 'DrillIron', 'DrillSteel', 'k')
            for q in (-1, 1): b.d.tube((sx * X + 0.12 * q, topo + 0.25, q * 0.5), (sx * X, topo + 1.05, 0), 0.07, None, 4, 'DrillPaintDark')
        k.box((0, topo + 0.85, -0.2), (1.3, 1.1, 1.2), 'DrillPaint', bevel=0.06)
        k.tube((0.3, topo + 1.4, -0.2), (0.3, topo + 2.0, -0.2), 0.09, None, 6, 'Rust')
        for sx in (-1, 1):
            k.tijolo(sx * (X + 0.35) - 0.2, topo + 0.05, Z + 0.3, sx * (X + 0.35) + 0.2, topo + 0.4, Z + 0.42, 'JumpOrange')
            b.g.tijolo(sx * (X + 0.35) - 0.15, topo + 0.1, Z + 0.42, sx * (X + 0.35) + 0.15, topo + 0.35, Z + 0.44, 'Frost', sem='t')
        luz(b, 0, topo - 0.4, -1.6, 'Frost', 14, 2.4, 0.04, 1.0)
        luz(b, 0, -20, 0, 'NadirRed', 9, 1.0, 0.0, 0.5)
        b.g.blob((0, -20, Z + 0.1), 0.14, 'NadirRed', 0)
        for sx in (-0.5, 0.5):
            b.d.tube((sx * X, topo + 1.7, 0.2), (sx * X, topo, 0.2), 0.03, None, 4, 'MetalDark', (False, False))
    gaiola(b, poco_x + 1.45, -17.2, poco_z, 0, 9, aberta=False, quebrada=True)
    for q in range(3): b.d.path([(poco_x + 1.45 + 0.1 * q, topo, poco_z), (poco_x + 1.4 + 0.25 * q, topo - 5 - q * 2, poco_z + 0.2 * q), (poco_x + 1.2 + 0.4 * q, topo - 8 - q * 3.1, poco_z + 0.3)], 0.022, 4, 'DrillIron', smooth=False)
    b.marca('elevador', 'ponte_gaiola', poco_x - 1.45, 0.05, poco_z, 180, -fundo, 2.1, 9)
    k = b.k
    x0, x1, z0, z1 = poco_x - 3.2, poco_x + 3.2, -29.2, poco_z - 1.45
    for i in range(8):
        a, c = z0 + (z1 - z0) * i / 8, z0 + (z1 - z0) * (i + 1) / 8
        k.tijolo(x0, -0.06, a + 0.01, x1, 0.05, c - 0.01, 'MetalPlateDark' if i % 2 else 'SteelGrayDark')
    for x in (x0 + 0.1, (x0 + x1) / 2, x1 - 0.1):
        k.tijolo(x - 0.09, -0.55, z0, x + 0.09, -0.06, z1, 'Rust')
        k.tube((x, -4.6, z0 + 2.6), (x, -0.5, z1 - 0.8), 0.11, None, 4, 'DrillIron', (False, False), False)
    b.solido(x0, -0.4, z0, x1, 0.05, z1)
    for a, c in (((x0, z0 + 1.2), (x0, z1)), ((x1, z1), (x1, z0 + 1.2))):
        gradil(b, a, c, 0.05, 1.05, 'DrillPaint', 0.9)
    gradil(b, (poco_x + 0.05, z1 + 0.05), (x1, z1 + 0.05), 0.05, 1.05, 'DrillPaint', 0.6)
    fita_zebrada(b, (poco_x + 0.2, 0.05, z1 - 0.5), (x1 - 0.2, 0.05, z1 - 0.5))
    trilhos(b, [(15.0, -36.6), (18.4, -34.0), (19.55, -30.0), (19.55, z0 - 0.05)], y=0.045, dormentes=0.7)
    trilhos(b, [(19.55, z0 - 0.05), (19.55, z1 + 0.2)], y=0.05)


def gaiola(b, x, y, z, yaw=0, tomba=0, aberta=True, quebrada=False, camada='k'):
    with b.frame(x, y, z, yaw, 0, tomba):
        k, d = getattr(b, camada), b.d
        w, h, f = 1.18, 2.45, 1.12
        k.tijolo(-w, -0.14, -f, w, 0.0, f, 'DrillPaintDark', topo='MetalPlateDark')
        k.tijolo(-w, h, -f, w, h + 0.1, f, 'DrillPaint')
        for sx in (-1, 1):
            for sz in (-1, 1): k.tijolo(sx * w - 0.05, 0, sz * f - 0.05, sx * w + 0.05, h, sz * f + 0.05, 'DrillPaint', sem='bc')
            for yy in (0.5, 1.05, 1.6): d.tijolo(sx * w - 0.025, yy, -f, sx * w + 0.025, yy + 0.05, f, 'DrillIron', sem='tf')
            for q in range(5): d.tijolo(sx * w - 0.012, 0, -f + 0.36 * (q + 0.7), sx * w + 0.012, 1.6, -f + 0.36 * (q + 0.7) + 0.03, 'DrillIron', sem='bc')
        d.tube((0, h + 0.1, 0), (0, h + 0.5, 0), 0.1, 0.05, 6, 'DrillIron')
        d.tijolo(-w - 0.01, h - 0.3, f, w + 0.01, h, f + 0.03, 'Hazard')
        b.g.tube((0, h - 0.02, 0), (0, h - 0.12, 0), 0.12, None, 8, 'Frost')
        b.solido(-w, -0.14, -f, w, 0.0, f)
        b.solido(-w, h, -f, w, h + 0.1, f)
        for sx in (-1, 1): b.solido(sx * w - 0.05, 0, -f, sx * w + 0.05, 1.65, f)


def patio_mina():
    b = bloco('patiomina')
    mer(b, 'gerador', 32.6, 0, -33.4, 200, 1, ligado=True)
    refletor(b, 14.6, 0, -33.0, 60, 3.2, True, 'Frost', 17, 2.6)
    refletor(b, 28.8, 0, -36.8, -70, 3.0, True, 'Frost', 16, 2.5)
    cabo(b, [(32.2, 0.03, -33.8), (30.4, 0.03, -36.2), (28.8, 0.03, -36.6)], seed=81)
    cabo(b, [(32.0, 0.03, -33.0), (25.0, 0.03, -31.8), (20.0, 0.03, -32.6), (14.8, 0.03, -33.0)], seed=82)
    cabo(b, [(24.6, 0.03, -31.0), (24.0, 0.03, -26.0), (23.8, 0.4, -19.0)], seed=83)
    vagonete_lume(b, 12.6, 0.05, -37.6, 74, 8)
    vagonete_lume(b, 19.55, 0.05, -31.8, 4, 6, False)
    vagonete_lume(b, 26.4, 0.45, -34.4, 40, 0, False, 78)
    for q in range(4): cilindro_lume(b, 26.0 + q * 0.7, 0.17, -33.0 - 0.3 * (q % 2), 40 + q * 63, True, q != 2)
    for q, (x, z, yaw) in enumerate(((31.4, -36.4, 10), (31.6, -37.4, -5), (34.0, -34.8, 80))): caixa_mer(b, x, 0, z, yaw, 1.1, 0.6, 0.65)
    caixa_mer(b, 31.5, 0.6, -36.9, 25, 0.9, 0.5, 0.55, 'LabWhite')
    caixa(b, 34.4, 0, -36.6, -90, 'militar')
    caixa(b, 23.8, 0, -36.4, 160, 'mina')
    mesa_campo(b, 30.0, 0, -31.8, 175, 1.8, 0.75, itens=('papeis', 'amostras', 'radio'), seed=9)
    quadro_notas(b, 33.4, 0, -31.0, 200, 1.8, 1.2, True, 11)
    for x0, z0, x1, z1 in ((28.0, -30.4, 35.6, -30.8),): fita_zebrada(b, (x0, 0, z0), (x1, 0, z1))
    with b.frame(9.6, 0, -40.2, 90):
        b.m.tijolo(-0.12, 0, -0.12, 0.12, 1.15, 0.12, 'DrillPaint', sem='b')
        with b.frame(0, 1.05, 0, 0, 0, 34):
            for q in range(9): b.m.tijolo(0.1 + q * 0.42, -0.06, -0.05, 0.1 + (q + 1) * 0.42, 0.06, 0.05, 'HullRed' if q % 2 else 'LabWhite')
        b.solido(-0.15, 0, -0.15, 0.15, 1.2, 0.15)
    saque(b, 29.6, 0.77, -31.8, 0, 'Office', 0.4, 1)
    saque(b, 33.0, 0, -35.6, 0, 'Garage')
    saque(b, 17.0, 0, -39.0, 0, 'Tools')
    posto(b, 20.0, 0, -36.8, 180, 'armadura_oca', 16)
    posto(b, 0.0, 0, -37.0, 180, 'armadura_oca', 20)
    posto(b, -3.0, 0, -52.8, 180, 'lanceiro_oco', 20)
    posto(b, 3.0, 0, -52.8, 180, 'lanceiro_oco', 20)
    posto(b, -22.0, ronda, -43.8, 180, 'arqueiro_oco', 10)
    for x, z in ((-5.2, -37.0), (5.2, -37.0), (-5.2, -53.0), (5.2, -53.0)): lanterna(b, x, 2.62, z, 90 if x < 0 else -90, 'poste', alcance=10, forca=2.0)
    c = bloco('estrebaria')
    x0, x1, z0, z1, h, t = -30.0, -14.6, -39.6, -33.6, 3.6, 0.4
    X0, X1, Z0, Z1 = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2
    paredes(c, ret(X0, X1, Z0, Z1), 0, h, t, [furo(-19.4, Z1, 1.4, 0, 2.4, 'porta'), furo(X1, -36.6, 1.1, 1.0, 2.4, 'quebrada')] + [furo(x, Z1, 2.4, 0, 2.7, 'arco', larg=0.22) for x in (-28.0, -24.8)], fora='castelo', dentro='sala', cunhal=0.6, seed=341, musgo=1.6, ruinas={1: [(0, 3.6), (0.5, 3.6), (1, 2.4)], 2: [(0, 2.4), (0.2, 1.2), (0.45, 3.6), (1, 3.6)]})
    telhado(c, x0, x1, z0, z1, h, 3.6, 'x', 'telha_madeira', 0.5, 'castelo', t, falhas=[(1, 3.4, 3.0, 0.9, 3.4), (-1, 4.4, 2.6, 0.4, 2.8)], seed=342, ponta=False)
    tesouras(c, x0, x1, z0 - 0.1, z1 + 0.1, h, 3.6, 'x', 2.6)
    for x in (-26.4, -23.2, -21.4): muro(c, (x, z0 + t), (x, -35.4), 0, 1.3, 0.16, (), fora='tabua', dentro='tabua', seed=round(-x))
    i = bloco('estrebaria1')
    for x, z, yaw in ((-28.4, -38.6, 10), (-27.6, -38.0, 60), (-25.0, -38.8, -20)): feno(i, x, 0, z, 1.0, yaw)
    feno(i, -22.4, 0, -38.4, 0.9, 0, False)
    carroca(i, -17.0, 0, -36.6, 100, 'barris', True)
    roda(i, -15.6, 0.62, -39.0, 0.62)
    for q in range(3): barril(i, -20.4 + 0.75 * q, 0, -39.0)
    lanterna(i, -24.0, 2.2, -36.0, tipo='teto', haste=3.6, alcance=9)
    saque(i, -24.8, 0, -36.6, 0, 'Farm')
    saque(i, -18.8, 0, -35.2, 0, 'Hunting')
    area('estrebaria1', -22.3, 0, -36.6, 15, 3.6, 6, 0, True)
    guindaste(b)


def guindaste(b):
    with b.frame(-21.5, 0, -28.2, 0):
        k = b.k
        for sx in (-1, 1):
            for sz in (-1, 1): k.tube((sx * 1.5, 0, sz * 1.5), (sx * 0.3, 5.2, sz * 0.3), 0.16, None, 4, 'WoodDark', (False, False), False, twist=math.pi / 4)
        for yy, r in ((1.6, 1.13), (3.6, 0.67)):
            for s in (-1, 1):
                k.tijolo(-r, yy - 0.1, s * r - 0.1, r, yy + 0.1, s * r + 0.1, 'WoodDark')
                k.tijolo(s * r - 0.1, yy - 0.1, -r, s * r + 0.1, yy + 0.1, r, 'WoodDark')
        k.tube((0, 5.0, -2.2), (0, 7.4, 8.2), 0.2, 0.13, 4, 'WoodDark', twist=math.pi / 4)
        k.tube((0, 5.2, 0), (0, 7.6, 0), 0.14, None, 4, 'WoodDark')
        b.d.tube((0, 7.5, 0), (0, 7.4, 8.0), 0.03, None, 4, 'Rope', (False, False))
        b.d.tube((0, 7.5, 0), (0, 5.05, -2.1), 0.03, None, 4, 'Rope', (False, False))
        with b.frame(0, 7.25, 8.1, 0): roda(b, 0, 0, 0, 0.34, 5, camada='d')
        with b.frame(-1.75, 1.75, -0.1, 90): roda(b, 0, 0, 0, 1.6, 12, camada='k')
        b.marca('movel', 'cast_carga', 0, 7.0, 8.4, 0, 1, 0.9, 8.6)
        b.casco([(sx * 1.6, 0, sz * 1.6) for sx in (-1, 1) for sz in (-1, 1)] + [(sx * 0.3, 5.2, sz * 0.3) for sx in (-1, 1) for sz in (-1, 1)])


def pecas_da_garganta():
    b = bloco('elevador')
    b.marca('peca', 'ponte_fundo', poco_x, fundo, -8.5, 0, 1)
    b.marca('peca', 'ponte_saida', -1.2, fundo, -11.5, 0, 1)
    b.marca('peca', 'ponte_ossada', -26.0, fundo, 6.0, 20, 1)
    b.marca('peca', 'ponte_rochas', 24.0, fundo, 10.0, 0, 1)
    b.marca('peca', 'ponte_rochas', -22.0, fundo, -10.5, 130, 1)
