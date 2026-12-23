from ZONAS_comum import *


def cerca_pau(k, pontos, falha=0.2, seed=1, cor='PlankDark'):
    rng = random.Random(seed)
    for (ax, az), (bx, bz) in zip(pontos, pontos[1:]):
        d = math.hypot(bx - ax, bz - az)
        n = max(1, round(d / 2.0))
        yaw = math.degrees(math.atan2(bx - ax, bz - az)) - 90
        for i in range(n + 1):
            x, z = ax + (bx - ax) * i / n, az + (bz - az) * i / n
            with k.stand(x, z, yaw, 0.3, 0, rng.uniform(-5, 5)): k.box((0, 0.75, 0), (0.13, 1.5, 0.13), cor, bevel=0.02)
            if i == n or rng.random() < falha: continue
            mx, mz = ax + (bx - ax) * (i + 0.5) / n, az + (bz - az) * (i + 0.5) / n
            with k.stand(mx, mz, yaw, 0.0):
                for h in (0.45, 0.95): k.box((0, h, 0.08), (d / n + 0.06, 0.14, 0.04), rng.choice((cor, 'WoodLight', 'PlankLight')), (0, 0, rng.uniform(-4, 4)), 0.008)
                k.solid(k.m, [(sx * d / n / 2, yy, sz * 0.08) for sx in (-1, 1) for yy in (0, 1.05) for sz in (-1, 1)])


def vela(k, g, x, y, z, h=0.16, seed=1):
    k.tube((x, y, z), (x, y + h, z), 0.035, 0.03, 7, 'EyeWhite')
    acende(k, g, lambda q: q.blob((x, y + h + 0.045, z), (0.018, 0.045, 0.018), 'Fire', 0))


def hospital():
    p = comeca('ilha')
    k, v, g, m = Kit('malha;hospital'), Kit('vidro;hospital'), Kit('brilho;hospital'), Kit('malha;marco')
    barraca(k, -11.5, 1.0, 8, 7.0, 13.0, 3.4, 'LabWhite', 'HullRed', rasgos={(2, 3), (2, 4), (5, 8)}, piso='FloorTile')
    barraca(k, 0.5, -11.0, 0, 7.4, 10.0, 3.5, 'ClothOlive', 'ClothKhaki', rasgos={(1, 7), (4, 2)}, piso='FloorTile')
    barraca(k, 12.0, -1.0, -8, 6.6, 11.5, 3.3, 'LabWhite', 'HullRed', rasgos={(3, 9), (4, 9)}, piso='FloorTile')
    with k.frame(-11.5, 0.05, 1.0, 8):
        for i in range(5):
            z = 4.4 - i * 2.2
            cama(k, -2.2, z, 90, 0, 'PlasterSky' if i % 2 else 'PlasterMint', True)
            if i != 3: cama(k, 2.2, z, -90, 0, 'PlasterMint' if i % 2 else 'PlasterSky', True)
            soro(k, -1.1, z - 0.75)
            if i % 2 == 0: soro(k, 1.1, z + 0.8)
        cama(k, 1.5, -2.6, 24, 0, 'PlasterSky', True, True)
        skeleton(k, -2.2, 0.1, 90, 'deitado', 'PlasterMint', 0.62, 4)
        skeleton(k, 0.3, -3.4, 20, 'deitado', 'HazmatSuit', 0.0, 6)
        for z in (3.4, 0.0, -3.6): luz(k, g, 0, 3.05, z, 'Flash', 7, 1.5, 0.75 if z == 0 else 0.25, 6)
        caixa(k, 0.0, -5.4, 0, 0.0)
        sala(k, 0, 0, 5.5, 11.5, 0, 5, 'Pharmacy')
        papeis(k, 0.4, 2.6, 1.4, 9, 0.0, 4)
    with k.frame(0.5, 0.05, -11.0, 0):
        table(k, 0, 0, -0.5, 90, 2.1, 0.8, color='MetalLight')
        skeleton(k, 0.0, -0.3, 180, 'deitado', 'LabWhite', 0.86, 11)
        k.tube((0, 3.3, -0.4), (0, 2.6, -0.4), 0.04, None, 6, 'MetalPlate')
        k.tube((0, 2.62, -0.4), (0, 2.5, -0.4), 0.26, 0.42, 14, 'LabWhite')
        acende(k, g, lambda q: q.tube((0, 2.495, -0.4), (0, 2.49, -0.4), 0.36, None, 14, 'Flash'))
        spot_at(k, 'luz', (0, 2.2, -0.4), 0, (8, 2.4, 2), 'Flash')
        shelf(k, -2.7, 0, -1.4, 90, 2.2, 1.9, 'LabWhite', seed=6)
        shelf(k, 2.7, 0, -1.6, -90, 2.2, 1.9, 'LabWhite', seed=8)
        table(k, 2.2, 0, 1.8, 90, 1.6, 0.6, color='MetalLight', loot=0.1)
        pia(k, -2.4, 2.0, 90, 0, 1.6, 'LabWhite', 'MetalLight')
        caixa(k, 0.8, -4.2, 0, 0.0)
        sala(k, 0, -0.5, 5.6, 8.6, 0, 5, 'Pharmacy')
        for i in range(3): barrel(k, -1.6 - 0.65 * i, -4.1, i * 40, 'Hazard', y=0.0)
    with k.frame(12.0, 0.05, -1.0, -8):
        for i in range(3): shelf(k, -2.5, 0, 3.6 - i * 2.6, 90, 2.2, 1.9, 'MetalPlate', seed=20 + i)
        for i in range(2): shelf(k, 2.5, 0, 0.9 - i * 2.7, -90, 2.2, 1.9, 'MetalPlate', seed=30 + i)
        table(k, 1.6, 0, 3.8, 90, 1.8, 0.7, loot=0.2)
        monitor(k, g, 1.6, 0.86, 4.3, 250, True)
        chair(k, 0.5, 0, 3.8, 90)
        for i in range(4): caixote(k, -0.6 + (i % 2) * 0.95, -4.6 + (i // 2) * 0.05, 4 * i, 0.0 if i < 2 else 0.84, 0.82, 'PlankLight')
        luz(k, g, 0, 2.95, 2.0, 'Flash', 7, 1.4, 0.3)
        luz(k, g, 0, 2.95, -2.6, 'Flash', 7, 1.4, 0.7, 7)
        caixa(k, 0.5, -3.3, 0, 0.0)
        sala(k, 0, 0, 5.2, 10, 0, 5, 'Pharmacy')
    m.tube((0, -0.2, 4.6), (0, 7.6, 4.6), 0.08, 0.05, 8, 'MetalLight', solid=True)
    m.blob((0, 7.65, 4.6), 0.12, 'Gold', 1)
    m.rings([[(0.04 + i * 0.52, 7.3 + 0.16 * math.sin(i * 1.4), 4.6 + 0.16 * math.sin(i * 1.1 + 1) + s * 0.012) for i in range(5)] + [(0.04 + i * 0.52, 5.9 + 0.16 * math.sin(i * 1.4), 4.6 + 0.16 * math.sin(i * 1.1 + 1) + s * 0.012) for i in range(4, -1, -1)] for s in (-1, 1)], 'EyeWhite')
    for s in (-1, 1):
        m.box((1.05, 6.62, 4.72 + s * 0.05), (0.72, 0.22, 0.02), 'HullRed')
        m.box((1.05, 6.62, 4.72 + s * 0.05), (0.22, 0.72, 0.021), 'HullRed')
    for i in range(8):
        a = math.tau * i / 8
        k.rock(math.cos(a) * 1.1, 0.05, 4.6 + math.sin(a) * 1.1, 0.26, 'PaleRock', i, False)
    ambulancia(k, 6.6, 9.2, 118, 5)
    ambulancia(k, -6.2, 12.6, 200, 9)
    carcaca(k, 13.8, 12.6, 40, 'carro', 'ClothRed', seed=14, falta=((1, 1),))
    container_sala(k, v, -15.0, -13.4, 78, 'MetalPlate', 0.0, 6.0, 'frente', dentro='MetalLight', chao='MetalPlateDark')
    with k.frame(-15.0, 0.16, -13.4, 78):
        for i in range(3): corpo_saco(k, -0.7, 1.7 - i * 1.0 - 0.8, 90, 0.0 if i != 1 else 0.0)
        caixa(k, 0.55, -2.3, 0, 0.0)
        sala(k, 0, 0, 2.0, 5, 0, 2)
        luz(k, g, 0, 2.36, -0.6, 'ToxicLight', 5, 1.6, 0.5, 5)
    for i in range(6): corpo_saco(k, -7.4 + i, -20.4, 2 * i, 0.0)
    for i in range(5): cross(k, 4.4 + i * 1.5, -20.6 + 0.3 * math.sin(i * 2), 180, (-1) ** i * 4, 'WoodDark' if i % 2 else 'MetalPlateDark')
    sandbags(k, (-4.4, 19.2), (-8.6, 18.4), 3)
    sandbags(k, (4.6, 19.4), (8.6, 18.2), 3)
    generator(k, 6.4, -8.0, 70)
    cable(k, [(6.0, 0.5, -8.4), (5.2, 0.05, -9.4), (4.2, 0.05, -9.8)], 0.03)
    mast(k, g, -4.6, 7.0, 150, 6.2)
    spot('luz', -4.4, 5.8, 7.4, 72, (15, 2.4, 2.0), 'Flash')
    mast(k, g, 17.4, 6.4, 230, 6.0, 12, False)
    for i in range(3):
        with k.stand(17.0, -11.6 + i * 1.5, 264, 0.0, r=0.6):
            c = 'PlasterSky' if i != 1 else 'PlasterMint'
            k.box((0, 1.04, 0), (1.1, 2.2, 1.1), c, bevel=0.05, solid=True)
            k.box((0, 1.05, 0.56), (0.82, 1.8, 0.03), 'EyeWhite', bevel=0.02)
            k.box((0, 2.2, 0), (1.18, 0.12, 1.18), 'EyeWhite', bevel=0.04)
            k.box((0.3, 1.05, 0.59), (0.05, 0.14, 0.03), 'MetalDark')
    for x, z, a, c, s in ((3.2, 9.4, 30, 'ClothOlive', 1), (-3.8, 2.6, 220, 'PlasterMint', 2), (5.8, 1.2, 110, 'LabWhite', 3), (-0.4, 13.8, 10, 'HazmatSuit', 4)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    for x, z, i in ((-2.6, -4.4, 1), (3.6, 4.2, 2), (8.0, 14.2, 3), (-12.4, 10.4, 4)): lona_chao(k, x, z, i * 50, 2.4, 1.7, None, ('PlasterSky', 'ClothOlive')[i % 2])
    for i, (x, z) in enumerate(((-19, 6), (19, 13), (-18, -5), (12, -14), (-9, -17), (19, -4))): capim(k, x, z, 6, i)
    cama(k, 3.0, 12.4, 60, 0.0, 'PlasterSky', True)
    cama(k, -3.6, 9.6, 200, 0.0, 'PlasterMint', True, True)
    for x, z in ((0, 9), (-5, -3), (6.6, -3), (0, -4), (14, 8), (-11, 11)): toca(k, x, z)
    for x, z, w, d, yaw, c in ((-11.5, 1, 7, 13, 8, 'LabWhite'), (0.5, -11, 7.4, 10, 0, 'ClothOlive'), (12, -1, 6.6, 11.5, -8, 'LabWhite')): spot('marca', x, 0, z, yaw, (w, 0, d), c)
    assa(k, v, g, m)
    fecha('ilha_d_hospital', 'Hospital de Campanha', 0)
    return [('geral', (20, 15, 26), (-1, 1, -2), 24), ('frente', (1.5, 2.0, 21), (0, 2.0, 0), 20), ('dentro', (-10.9, 1.8, 6.6), (-11.7, 1.2, -4), 16, (-11.4, 2.6, 3), (-11.6, 2.6, -2)), ('cirurgia', (0.5, 1.8, -6.6), (0.4, 1.2, -14), 16, (0.5, 2.2, -11))]


def fazenda():
    p = comeca('ilha')
    k, v, g, m = Kit('malha;sitio'), Kit('vidro;sitio'), Kit('brilho;sitio'), Kit('malha;marco')
    x0, x1, z0, z1, h1, h2 = -14.0, -2.6, -11.6, -2.0, 2.9, 2.7
    piso = 0.36
    f, d = 'PlasterCream', 'PlasterPeach'
    laje(k, x0 - 0.2, x1 + 0.2, z0 - 0.2, z1 + 0.2, piso, 0.5, 'PlankDark', lado='Brick')
    casa(k, v, x0, x1, z0, z1, h1, piso, frente=[(3.2, 1.7, 0.9, 2.1, 'janela'), (7.0, 1.2, 0, 2.15, 'porta'), (9.6, 1.6, 0.9, 2.1, 'tabua')], tras=[(2.6, 1.5, 1.0, 2.1, 'janela'), (8.4, 1.5, 1.0, 2.1, 'tabua')], esq=[(3.0, 1.4, 0.9, 2.1, 'janela'), (7.4, 1.4, 0.9, 2.1, 'tabua')], dir_=[(3.0, 1.2, 0, 2.15, 'porta'), (7.0, 1.4, 0.9, 2.1, 'janela')], fora=f, dentro=d, barra=('WoodLight', 0.9, 'Brick'))
    y2 = piso + h1 + 0.22
    furo = (-6.3, -2.75, -11.45, -7.95)
    laje(k, x0 - 0.12, x1 + 0.12, z0 - 0.12, z1 + 0.12, y2, 0.22, 'PlankLight', [furo], teto='PlasterWhite', lado='WoodDark')
    escada_u(k, -4.52, -7.95, 180, piso, y2, 1.1, 'WoodDark', 'WoodLight', 'WoodLight')
    parede(k, (-7.6, z0), (-7.6, z1), h1, 0.14, [(6.4, 1.2, 0, 2.15, 'vao'), (2.0, 1.1, 0, 2.15, 'vao')], piso, d, 'PlasterMint', pontas=(-0.11, -0.11))
    parede(k, (x0, -6.8), (-7.6, -6.8), h1, 0.14, [(4.9, 1.1, 0, 2.15, 'porta')], piso, 'PlasterMint', 'PlasterSky', pontas=(-0.11, -0.07))
    ruina = lambda t: 9 if t < 0.45 else 2.7 - 2.4 * step(0.45, 0.72, t)
    ruinb = lambda t: 2.7 if t > 0.55 else 0.5 + 2.2 * step(0.1, 0.55, t)
    casa(k, v, x0, x1, z0, z1, h2, y2, frente=[(3.2, 1.5, 0.9, 2.0, 'janela'), (7.0, 1.4, 0.9, 2.0, 'janela')], tras=[(2.4, 1.4, 0.9, 2.0, 'janela'), (8.4, 1.4, 0.9, 2.0, 'janela')], esq=[(7.6, 1.6, 0.9, 2.0, 'janela')], dir_=[(7.2, 1.3, 0.9, 2.0, 'janela')], fora=f, dentro='PlasterSky', ruinas={'frente': lambda t: ruina(t), 'dir': ruinb})
    parede(k, (-8.4, z0), (-8.4, z1), h2, 0.14, [(6.6, 1.15, 0, 2.1, 'porta'), (2.2, 1.15, 0, 2.1, 'vao')], y2, 'PlasterSky', 'PlasterPink', pontas=(-0.11, -0.11), ruina=lambda t: 9 if t < 0.72 else 1.6)
    parede(k, (x0, -6.6), (-8.4, -6.6), h2, 0.14, [(3.7, 1.1, 0, 2.1, 'vao')], y2, 'PlasterPink', 'PlasterPink', pontas=(-0.11, -0.07))
    grade(k, (-4.5, -7.95), (-2.8, -7.95), y2, 0.95, 'WoodLight')
    grade(k, (-6.3, -11.4), (-6.3, -7.95), y2, 0.95, 'WoodLight')
    telhado(k, x0, x1, z0, z1, y2 + h2, 2.6, p['telha'], 0.6, 'x', None, falhas=((1, 6, 13, 0.35, 1), (-1, 9, 11, 0.4, 0.72)))
    k.hull([(x0 + q * 0.1, yy, zz) for q in (-1, 1) for yy, zz in ((y2 + h2, z0 - 0.1), (y2 + h2, z1 + 0.1), (y2 + h2 + 2.55, (z0 + z1) / 2))], f, solid=True)
    rubble(k, -4.6, -0.6, 2.0, 14, ('Brick', 'PlasterCream', 'WoodDark', p['telha']), 5, big=0.5)
    laje(k, -8.4, -5.4, -1.8, 0.2, 0.3, 0.42, 'PlankLight', lado='WoodDark')
    laje(k, -8.0, -5.8, 0.2, 0.62, 0.16, 0.26, 'PlankLight', lado='WoodDark')
    for x in (-8.2, -5.6): k.box((x, 1.6, 0.05), (0.14, 2.7, 0.14), 'WoodLight', solid=True)
    with k.frame(-6.9, 3.0, -0.8, 0, 10): k.box((0, 0, 0), (3.4, 0.1, 2.3), p['telha'], bevel=0.01)
    pia(k, -11.6, -11.15, 0, piso, 2.6, 'PlasterMint', 'Marble')
    fogao(k, -9.7, -11.15, 0, piso)
    geladeira(k, -13.5, -9.4, 90, piso)
    table(k, -10.9, piso, -8.7, 0, 1.7, 0.95, color='WoodLight', loot=0.2)
    for x, z, a, q in ((-12.1, -8.7, 90, False), (-9.7, -8.5, 250, False), (-10.9, -7.7, 180, True)): chair(k, x, piso, z, a, 'WoodDark', q)
    sala(k, -10.8, -9.1, 5.6, 4.2, piso, 5, 'Kitchen')
    caixa(k, -8.4, -7.6, 210, piso)
    sofa(k, -11.4, -2.75, 180, piso, 'ClothGreen', 2.2)
    sofa(k, -13.4, -4.6, 90, piso, 'ClothGreen', 1.1)
    with k.frame(-10.9, piso, -4.8): k.box((0, 0.012, 0), (3.0, 0.02, 2.0), 'Velvet')
    table(k, -10.9, piso, -4.7, 0, 1.2, 0.6, 0.45, 'WoodDark', loot=0.0)
    armario(k, -10.4, -6.45, 0, piso, 1.5, 1.0, 0.45)
    with k.frame(-10.4, piso + 1.0, -6.45): monitor(k, g, 0, 0, 0, 0, False, 'WoodDark')
    sala(k, -10.8, -4.4, 5.4, 4.0, piso, 4, 'Living')
    shelf(k, -7.2, piso, -7.5, 90, 1.7, 1.9, 'WoodLight', seed=3)
    skeleton(k, -11.4, -3.05, 200, 'sentado', 'ClothRed', piso + 0.42, 7)
    cama(k, -12.9, -10.3, 0, y2, 'ClothRed')
    cama(k, -10.2, -10.3, 0, y2, 'ClothBlue')
    armario(k, -13.55, -7.7, 90, y2, 1.4, 2.0, 0.55, aberto=True)
    caixa(k, -9.4, -7.4, 200, y2)
    sala(k, -11.2, -9.0, 4.8, 4.0, y2, 4, 'Bedroom')
    cama(k, -12.8, -3.2, 180, y2, 'ClothGreen')
    armario(k, -12.9, -6.2, 0, y2, 1.3, 1.9, 0.5)
    table(k, -9.2, y2, -2.6, 0, 1.0, 0.5, color='WoodLight', loot=0.0)
    sala(k, -11.2, -4.3, 4.6, 3.6, y2, 3, 'Bedroom')
    sala(k, -5.4, -5.6, 4.6, 3.6, y2, 3)
    luz(k, g, -10.8, piso + 2.5, -8.8, 'Flash', 7, 1.3, 0.72, 6, 'bulbo')
    luz(k, g, -10.8, y2 + 2.1, -8.8, 'ToxicLight', 6, 1.2, 0.3, 2, 'bulbo')
    bx0, bx1, bz0, bz1 = 5.6, 16.4, -16.5, -3.5
    laje(k, bx0 - 0.15, bx1 + 0.15, bz0 - 0.15, bz1 + 0.15, 0.1, 0.35, 'Dirt', lado='StoneBlockDark')
    casa(k, v, bx0, bx1, bz0, bz1, 4.4, 0.1, 0.18, frente=[(5.4, 3.4, 0, 3.4, 'vao')], tras=[(5.4, 1.4, 2.6, 3.7, 'vao')], esq=[(6.5, 1.3, 0, 2.2, 'porta')], dir_=[(3.0, 1.2, 1.2, 2.2, 'vao'), (9.6, 1.2, 1.2, 2.2, 'vao')], fora='TimberRed', dentro='PlankDark', moldura='EyeWhite')
    for u in range(12):
        x = bx0 + 0.45 + u * 0.9
        if abs(x - 11.0) > 1.9: k.box((x, 2.3, bz1 + 0.1), (0.06, 4.3, 0.04), 'TimberRedDark')
    telhado(k, bx0, bx1, bz0, bz1, 4.5, 3.4, 'RoofTileDark', 0.6, 'z', 'TimberRed', falhas=((1, 7, 9, 0.2, 0.75),))
    laje(k, bx0 + 0.1, bx1 - 0.1, bz0 + 0.1, -10.6, 3.1, 0.2, 'PlankLight', [(bx1 - 1.7, bx1 - 0.1, -14.9, -10.6)], teto='PlankDark')
    for x in (7.4, 11.0, 14.4): k.box((x, 1.5, -10.75), (0.22, 2.8, 0.22), 'WoodDark', solid=True)
    escada_ate(k, bx1 - 0.92, -14.9, 180, 0.1, 3.1, 1.2, 'PlankDark', 'WoodDark', (False, True))
    grade(k, (bx0 + 0.2, -10.7), (bx1 - 1.75, -10.7), 3.1, 0.95, 'WoodLight')
    grade(k, (bx1 - 1.75, -14.8), (bx1 - 1.75, -10.7), 3.1, 0.95, 'WoodLight')

    def fardo(x, y, z, a):
        with k.frame(x, y, z, a):
            k.box((0, 0.3, 0), (1.2, 0.6, 0.7), 'Hay', bevel=0.06, solid=True)
            for q in (-0.32, 0.32): k.box((q, 0.3, 0), (0.03, 0.62, 0.72), 'Rope')
    for x, y, z, a in ((7.0, 0.1, -15.4, 4), (7.1, 0.7, -15.3, -5), (8.4, 0.1, -15.6, 90), (7.0, 0.1, -13.9, 88), (13.0, 3.1, -15.6, 4), (11.6, 3.1, -15.5, -8), (12.2, 3.7, -15.6, 3), (7.2, 3.1, -12.4, 86)): fardo(x, y, z, a)
    carcaca(k, 9.4, -7.0, 10, 'picape', 'PlasterMint', seed=22, y=0.1, falta=((0, 1), (1, -1)))
    caixa(k, 8.4, -15.2, 0, 3.1)
    caixa(k, 13.6, -11.9, -90, 0.1)
    sala(k, 11.0, -13.5, 8, 4.6, 0.1, 4, 'Farm')
    sala(k, 9.6, -13.4, 6.4, 4.4, 3.1, 4, 'Farm')
    table(k, 15.7, 0.1, -6.4, 90, 2.4, 0.7, color='PlankDark', loot=0.4)
    shelf(k, 15.9, 0.1, -9.0, -90, 1.8, 1.9, 'PlankDark', seed=17)
    luz(k, g, 11.0, 2.6, -13.0, 'Flash', 8, 1.3, 0.74, 7, 'bulbo')
    n = 18
    aro = lambda y, r, cx=17.6, cz=5.4: [(cx + math.cos(math.tau * i / n) * r, y, cz + math.sin(math.tau * i / n) * r) for i in range(n)]
    m.rings([aro(-0.2, 2.3), aro(8.6, 2.3), aro(9.7, 1.5), aro(10.2, 0.1)], lambda i, s: 'MetalPlate' if i else ('MetalPlate' if (s // 3) % 2 else 'MetalLight'), smooth=True)
    for y in (1.6, 3.4, 5.2, 7.0, 8.6): m.rings([aro(y - 0.07, 2.28), aro(y - 0.07, 2.37), aro(y + 0.07, 2.37), aro(y + 0.07, 2.28)], 'MetalPlateDark', (False, False), True)
    m.solid(Matrix(), aro(0, 2.25)[::2] + aro(8.6, 2.25)[::2])
    m.box((17.6, 1.2, 3.02), (1.0, 1.6, 0.2), 'Rust', bevel=0.03)
    cx, cz = 0.6, -17.8
    for sx in (-1, 1):
        for sz in (-1, 1): m.tube((cx + sx * 1.1, -0.2, cz + sz * 1.1), (cx + sx * 0.2, 9.0, cz + sz * 0.2), 0.07, 0.05, 5, 'MetalPlateDark', solid=True)
    for q in range(4):
        w0, w1 = 1.1 - 0.9 * q / 4, 1.1 - 0.9 * (q + 1) / 4
        for a, b in (((-1, -1), (1, -1)), ((1, -1), (1, 1)), ((1, 1), (-1, 1)), ((-1, 1), (-1, -1))): m.tube((cx + a[0] * w0, 9.0 * q / 4, cz + a[1] * w0), (cx + b[0] * w1, 9.0 * (q + 1) / 4, cz + b[1] * w1), 0.03, None, 4, 'MetalPlateDark', smooth=False)
    with m.frame(cx, 9.1, cz, 25):
        m.tube((0, 0, -0.3), (0, 0, 0.55), 0.13, None, 8, 'MetalDark')
        for i in range(10):
            if i in (3, 7): continue
            with m.frame(0, 0, 0.5, 0, 0, i * 36): m.box((0, 1.05, 0), (0.42, 1.5, 0.03), 'MetalLight', (18, 0, 0), 0.01)
        m.box((0, 0.1, -1.5), (0.03, 0.7, 1.3), 'HullRed', bevel=0.01)
        m.box((0, 0.05, -0.7), (0.05, 0.08, 1.0), 'MetalDark')
    furo = (2.2, 3.5, 3.4, 8.4)
    cova(0.6, 6.4, 4.4, 13.2, -3.0, folga=3.4)
    capa('porao', 0.6, 6.4, 3.4, 13.2, [furo], margem=7.0)
    fundo, teto = -3.0, -0.35
    laje(k, 0.4, 6.6, 3.2, 13.4, fundo, 0.3, 'StoneBlockDark')
    laje(k, 0.4, 6.6, 8.4, 13.4, 0.02, 0.36, 'PlankDark', teto='WoodDark')
    laje(k, 0.4, 2.2, 3.2, 8.4, 0.02, 0.36, 'PlankDark')
    laje(k, 3.5, 6.6, 3.2, 8.4, 0.02, 0.36, 'PlankDark')
    parede(k, (0.6, 13.2), (6.4, 13.2), teto - fundo, 0.3, (), fundo, 'StoneBlock', 'StoneBlock', pontas=(0.15, 0.15))
    parede(k, (6.4, 13.2), (6.4, 8.4), teto - fundo, 0.3, (), fundo, 'StoneBlock', 'StoneBlock')
    parede(k, (0.6, 8.4), (0.6, 13.2), teto - fundo, 0.3, (), fundo, 'StoneBlock', 'StoneBlock')
    parede(k, (6.4, 8.4), (0.6, 8.4), teto - fundo, 0.3, [(3.55, 1.2, 0, 2.15, 'vao')], fundo, 'StoneBlock', 'StoneBlock', pontas=(0.15, 0.15))
    for x, a, b in ((2.05, 8.25, 3.4), (3.65, 3.4, 8.25)): parede(k, (x, a if x > 3 else b), (x, b if x > 3 else a), 0.1 - fundo, 0.3, (), fundo, 'StoneBlock', 'StoneBlock')
    parede(k, (3.8, 3.3), (1.9, 3.3), 0.1 - fundo, 0.3, (), fundo, 'StoneBlock', 'StoneBlock')
    escada_ate(k, 2.85, 3.44, 180, fundo, 0.07, 1.26, 'StoneBlock', 'StoneBlockDark', (False, False), cheia=True)
    for x in (2.0, 3.7):
        with k.frame(x, 0.05, 5.9): k.box((0, 0.16, 0), (0.24, 0.34, 5.2), 'StoneBlock', bevel=0.03, solid=True)
    for s, ang in ((-1, 62), (1, -118)):
        with k.frame(2.85 + s * 0.98, 0.34, 6.0, 0, 0, 58 * s): k.box((0, 0.62, 0), (0.08, 1.25, 3.4), 'PlankDark', bevel=0.01)
    for i in range(2): shelf(k, 1.1 + i * 0.0, fundo, 9.8 + i * 2.1, 90, 1.9, 1.95, 'PlankDark', seed=40 + i)
    shelf(k, 5.9, fundo, 11.8, -90, 1.9, 1.95, 'PlankDark', seed=43)
    cama(k, 5.7, 9.6, 180, fundo, 'ClothRed')
    barrel(k, 2.6, 12.6, 0, 'PlankDark', y=fundo)
    barrel(k, 3.3, 12.7, 60, 'PlankDark', y=fundo)
    caixa(k, 4.4, 12.6, 180, fundo)
    sala(k, 3.5, 10.8, 4.6, 4.0, fundo, 5, 'Kitchen')
    luz(k, g, 3.4, -0.9, 10.8, 'Fire', 7, 1.6, 0.35, 5, 'bulbo')
    skeleton(k, 2.6, 10.6, 60, 'deitado', 'ClothBrown', fundo, 21)
    spot('sombra', 3.5, -1.4, 9.4, 0, (7, 3.4, 9))
    for i in range(5):
        for j in range(7):
            x, z = -19.2 + j * 1.35, 6.0 + i * 1.7
            if math.hypot(x, z) > 22.6 or (i, j) in ((1, 3), (2, 3), (3, 2)): continue
            for q in range(3):
                a = q * 2.1 + i + j
                k.path([(x, -0.05, z), (x + 0.06 * math.cos(a), 0.7, z + 0.06 * math.sin(a)), (x + 0.4 * math.cos(a), 1.2 + 0.2 * (q % 2), z + 0.4 * math.sin(a))], [0.022, 0.018, 0.006], 4, ('HayDark', 'DryBush')[q % 2], smooth=False)
    with k.stand(-14.6, 10.4, 40, 0.2, 0, 7):
        k.box((0, 1.1, 0), (0.1, 2.3, 0.1), 'WoodDark')
        k.box((0, 1.55, 0), (1.7, 0.09, 0.09), 'WoodDark')
        k.box((0, 1.3, 0.02), (0.5, 0.7, 0.26), 'ClothRed', bevel=0.08)
        for s in (-1, 1): k.box((s * 0.52, 1.55, 0.0), (0.62, 0.2, 0.2), 'ClothRed', bevel=0.06)
        k.blob((0, 2.05, 0), (0.2, 0.23, 0.2), 'Canvas', 1, 0.05, 2, True)
        k.tube((0, 2.2, 0), (0, 2.24, 0), 0.4, None, 12, 'HayDark')
        k.tube((0, 2.22, 0), (0, 2.45, 0), 0.2, 0.13, 10, 'HayDark')
    with k.frame(8.6, 0, 1.6):
        k.rings([[(math.cos(math.tau * i / 14) * r, y, math.sin(math.tau * i / 14) * r) for i in range(14)] for y, r in ((-0.2, 1.05), (0.85, 1.05), (0.85, 0.78), (0.3, 0.78))], 'StoneBlock', (False, False))
        acende(k, g, lambda q: q.tube((0, 0.3, 0), (0, 0.32, 0), 0.8, None, 14, 'ToxicGlow'))
        for s in (-1, 1): k.box((s * 0.95, 1.3, 0), (0.12, 2.0, 0.12), 'WoodDark')
        k.tube((-1.0, 2.0, 0), (1.0, 2.0, 0), 0.08, None, 8, 'WoodLight')
        k.solid(k.m, [(math.cos(math.tau * i / 8) * 1.05, y, math.sin(math.tau * i / 8) * 1.05) for i in range(8) for y in (0, 0.85)])
        spot_at(k, 'luz', (0, 1.0, 0), 0, (6, 1.6, 0.8), 'ToxicGlow')
    cerca_pau(k, [(-20, 4.4), (-9.4, 4.4), (-9.4, 15.6), (-14, 17)], 0.25, 3)
    cerca_pau(k, [(6.0, 17.6), (12.6, 15.0), (14.6, 9.0)], 0.3, 6)
    dead_tree(k, 18.4, -2.6, 7, 5, 30, 'AshBark', 31)
    dead_tree(k, -18.6, -6.4, 7.6, 8, 210, 'BarkGray', 32)
    dead_tree(k, 9.0, 11.2, 6.2, 9, 80, 'AshBark', 33)
    for i in range(8): capim(k, (-17, 12, 3, -2, 16, -8, 7, -19)[i], (-13, 2, 0.8, 3, -18, 18, 6, 0)[i], 6, i)
    skeleton(k, 1.2, -2.2, 140, 'deitado', 'ClothBrown', seed=16)
    for x, z in ((0, 0), (10, -1), (-16, 1), (3, -13), (12, 9), (-6, 9)): toca(k, x, z)
    toca(k, 10.0, -9.2, 0.1)
    toca(k, -5.4, -4.6, y2)
    spot('marca', -8.3, 0, -6.8, 0, (11.4, 0, 9.6), 'RoofTileDark')
    spot('marca', 11, 0, -10, 0, (10.8, 0, 13), 'TimberRed')
    spot('marca', 17.6, 0, 5.4, 0, (4.6, 1, 4.6), 'MetalPlate')
    assa(k, v, g, m)
    fecha('ilha_d_fazenda', 'Sítio Abandonado', 1)
    return [('geral', (18, 15, 26), (-1, 1.5, -3), 24), ('frente', (1.0, 2.0, 22), (-3, 2.6, -4), 20), ('cozinha', (-8.0, 2.0, -7.2), (-12.6, 1.2, -10.8), 15, (-10.8, 2.6, -9)), ('porao', (2.9, -1.4, 8.8), (4.2, -2.2, 13), 15, (3.4, -1.0, 11)), ('celeiro', (11, 2, -4.4), (11, 1.8, -16), 16, (11, 3, -8), (11, 2.4, -13)), ('quarto', (-8.8, 5.2, -7.0), (-13, 4.4, -10.6), 15, (-11, 5.4, -9))]


def classe(k, v, g, x0, x1, z0, z1, y, seed=1, frente_x=None, linhas=3, colunas=4):
    rng = random.Random(seed)
    lousa(k, x0 + 0.09, (z0 + z1) / 2, 90, y, min(3.2, z1 - z0 - 1.6))
    table(k, x0 + 1.5, y, (z0 + z1) / 2 + 0.9, 90, 1.5, 0.7, color='WoodDark', loot=0.0)
    for i in range(colunas):
        for j in range(linhas):
            if rng.random() < 0.2: continue
            carteira(k, x0 + 3.1 + i * 1.25 + rng.uniform(-0.1, 0.1), z0 + 1.0 + j * (z1 - z0 - 2.0) / max(1, linhas - 1) + rng.uniform(-0.1, 0.1), 270 + rng.uniform(-16, 16), y, rng.random() < 0.18)
    papeis(k, (x0 + x1) / 2, (z0 + z1) / 2, 2.0, 10, y, seed)
    sala(k, (x0 + x1) / 2, (z0 + z1) / 2, x1 - x0 - 0.6, z1 - z0 - 0.6, y, 4, 'Office')


def escola():
    p = comeca('ilha')
    k, v, g, m = Kit('malha;escola'), Kit('vidro;escola'), Kit('brilho;escola'), Kit('malha;marco')
    x0, x1, z0, z1, h = -15.0, 13.0, -16.0, -9.4, 2.95
    y1, y2 = 0.3, 0.3 + h + 0.22
    laje(k, x0 - 0.2, x1 + 0.2, z0 - 0.2, -7.2, y1, 0.5, 'FloorTile', lado='ConcreteDark')
    larg = 7.0
    portas = [(i * larg + 5.9, 1.2, 0, 2.15, 'porta') for i in range(4)] + [(i * larg + 2.2, 2.4, 0.95, 2.15, 'janela') for i in range(4)]
    fundos = [(i * larg + c, 2.2, 0.95, 2.2, 'janela' if i != 1 and (i + c) % 3 else 'tabua') for i in range(4) for c in (1.9, 5.1)]
    casa(k, v, x0, x1, z0, z1, h, y1, frente=portas, tras=fundos, fora='PlasterSky', dentro='PlasterWhite', barra=('PlasterMint', 1.1, 'ClothNavy'))
    laje(k, x0 - 0.12, x1 + 0.12, z0 - 0.12, -7.2, y2, 0.22, 'FloorTile', teto='PlasterWhite', lado='EyeWhite')
    ruina = lambda t: 9 if t < 0.66 else 2.9 - 2.5 * step(0.66, 0.82, t)
    casa(k, v, x0, x1, z0, z1, h, y2, frente=portas[:3] + [portas[4], portas[5], portas[6]], tras=fundos, fora='PlasterSky', dentro='PlasterWhite', barra=('PlasterMint', 1.1, 'PlasterSky'), ruinas={'frente': ruina, 'tras': lambda t: 9 if t > 0.24 else 0.9 + 1.8 * step(0.1, 0.24, t), 'dir': lambda t: 0.9 + 0.3 * math.sin(t * 9)})
    for i in range(1, 4):
        x = x0 + i * larg
        for y in (y1, y2):
            if i == 2 and y == y1: furo = [(3.0, 1.2, 0, 2.15, 'vao')]
            else: furo = ()
            parede(k, (x, z0), (x, z1), h, 0.16, furo, y, 'PlasterWhite', 'PlasterWhite', barra=('PlasterMint', 1.1, 'PlasterMint'), pontas=(-0.11, -0.11), ruina=(lambda t: 2.0 - 1.1 * t) if i == 3 and y == y2 else None)
    laje(k, x0 - 0.5, 6.2, z0 - 0.5, -6.9, y2 + h + 0.2, 0.2, 'ConcreteDark', teto='PlasterWhite', lado='EyeWhite')
    parapeito(k, x0 - 0.4, 6.1, z0 - 0.4, -7.0, y2 + h + 0.2, 0.45, 'PlasterSky', 0.18, vaos=('dir',))
    for i in range(6):
        x = x0 + 0.2 + i * 5.55
        for y, top in ((y1, y2 - 0.22), (y2, y2 + h)):
            if y == y2 and x > 6: continue
            k.box((x, (y + top) / 2, -7.4), (0.24, top - y, 0.24), 'EyeWhite', solid=True)
    grade(k, (x0 + 0.1, -7.35), (9.2, -7.35), y2, 1.0, 'ClothNavy')
    escada_ate(k, 11.9, -7.2, 180, y1 - 0.3, y2, 1.6, 'ConcreteDark', 'Concrete', (True, True))
    grade(k, (10.8, -7.35), (11.1, -7.35), y2, 1.0, 'ClothNavy')
    grade(k, (12.75, -7.35), (13.1, -7.35), y2, 1.0, 'ClothNavy')
    grade(k, (13.05, -9.2), (13.05, -7.35), y2, 1.0, 'ClothNavy')
    classe(k, v, g, x0, x0 + 7, z0, z1, y1, 3)
    classe(k, v, g, x0 + 7, x0 + 14, z0, z1, y1, 5)
    classe(k, v, g, x0, x0 + 7, z0, z1, y2, 8)
    classe(k, v, g, x0 + 14, x0 + 21, z0, z1, y2, 11)
    for i in range(3): shelf(k, x0 + 14 + 1.4 + i * 2.1, y1, -15.55, 0, 1.9, 2.1, 'WoodLight', seed=60 + i)
    shelf(k, x0 + 14 + 1.9, y1, -13.0, 0, 1.9, 1.5, 'WoodLight', seed=66)
    shelf(k, x0 + 14 + 3.9, y1, -13.0, 0, 1.9, 1.5, 'WoodLight', seed=67)
    table(k, x0 + 14 + 3.0, y1, -11.2, 0, 2.2, 1.0, color='WoodLight', loot=0.4)
    sala(k, x0 + 17.5, -12.7, 6.0, 5.8, y1, 4, 'Office')
    table(k, x0 + 21 + 1.6, y1, -14.4, 0, 1.8, 0.8, color='WoodDark', loot=0.4)
    chair(k, x0 + 22.6, y1, -15.2, 0, 'ClothRed')
    armario(k, x0 + 27.6, -13.0, -90, y1, 1.6, 2.0, 0.55, 'MetalPlate', 'MetalPlateDark')
    armario(k, x0 + 27.6, -11.2, -90, y1, 1.2, 2.0, 0.55, 'MetalPlate', 'MetalPlateDark')
    sofa(k, x0 + 24.6, -10.1, 180, y1, 'ClothRed', 1.9)
    caixa(k, x0 + 25.4, -15.2, 0, y1)
    sala(k, x0 + 24.5, -12.7, 6.0, 5.8, y1, 4, 'Office')
    with k.frame(0, y2, 0):
        cama(k, x0 + 8.6, -14.8, 0, 0, 'ClothOlive')
        cama(k, x0 + 10.4, -14.8, 0, 0, 'ClothRed')
        cama(k, x0 + 12.6, -14.6, 0, 0, 'ClothBlue')
        for i in range(9): k.rock(x0 + 10.4 + math.cos(i * 0.7) * 0.5, 0.05, -11.8 + math.sin(i * 0.7) * 0.5, 0.14, 'StoneBlock', i, False)
        for i in range(4): k.tube((x0 + 10.4 + math.cos(i * 1.6) * 0.34, 0.05, -11.8 + math.sin(i * 1.6) * 0.34), (x0 + 10.4, 0.3, -11.8), 0.045, 0.035, 5, 'Soot')
        skeleton(k, x0 + 9.0, -11.4, 90, 'sentado', 'ClothOlive', 0.0, 14)
        skeleton(k, x0 + 12.4, -12.0, 250, 'deitado', 'ClothRed', 0.0, 15)
        caixa(k, x0 + 7.9, -12.7, 90, 0)
        sala(k, x0 + 10.5, -12.7, 5.8, 5.6, 0, 5, 'Camp')
        caixa(k, x0 + 18.4, -15.0, 0, 0)
    rubble(k, 9.6, -12.6, 2.6, 18, ('Concrete', 'ConcreteDark', 'PlasterSky', 'Brick'), 8, y2, 0.55, True, True)
    rubble(k, 14.6, -14.0, 2.0, 12, ('Concrete', 'ConcreteDark', 'PlasterSky'), 9, None, 0.6, True, True)
    letreiro(m, 'ESCOLA RURAL', -6.0, y2 + h + 0.3, -6.92, 0, 0.36, 'ClothNavy')
    m.tube((-17.4, -0.2, -3.0), (-17.4, 8.4, -3.0), 0.07, 0.045, 8, 'MetalLight', solid=True)
    m.blob((-17.4, 8.45, -3.0), 0.1, 'Gold', 1)
    luz(k, g, x0 + 3.5, y1 + h - 0.05, -12.7, 'Flash', 8, 1.4, 0.75, 7)
    luz(k, g, x0 + 17.5, y1 + h - 0.05, -12.7, 'Flash', 8, 1.5, 0.25)
    luz(k, g, x0 + 10.5, y2 + h - 0.05, -12.7, 'Fire', 7, 1.6, 0.4, 4)
    luz(k, g, x0 + 24.5, y1 + h - 0.05, -12.7, 'Flash', 8, 1.3, 0.72, 6)
    v2 = Kit('vidro;onibus')
    onibus(k, v2, 14.4, 6.0, 24, 'PlasterOchre', 'ClothNavy', seed=7, roll=0)
    with k.stand(-12.6, 7.4, 20, 0.0):
        for s in (-1, 1):
            for q in (-1, 1): k.tube((s * 1.9, 0, q * 0.95), (s * 1.9, 2.4, 0), 0.05, None, 6, 'HullRed')
            k.solid(k.m, [(s * 1.9 + a * 0.06, yy, b * w) for a in (-1, 1) for yy, w in ((0, 0.95), (2.4, 0.05)) for b in (-1, 1)])
        k.tube((-1.95, 2.4, 0), (1.95, 2.4, 0), 0.05, None, 6, 'HullRed')
        for u, a in ((-1.05, 14), (0.0, -8), (1.05, 0)):
            r = math.radians(a)
            low = (2.4 - math.cos(r) * 1.85, math.sin(r) * 1.85)
            for q in (-0.2, 0.2): k.tube((u + q, 2.38, 0), (u + q, low[0], low[1]), 0.012, None, 4, 'MetalDark')
            k.box((u, low[0], low[1]), (0.48, 0.05, 0.24), 'WoodLight', (0, -a, 0), 0.01)
    with k.stand(-7.4, 11.6, 210, 0.0):
        k.box((0, 1.72, -1.5), (0.86, 0.08, 0.8), 'BlossomYellow', bevel=0.02, solid=True)
        for s in (-1, 1):
            for zz in (-1.86, -1.14): k.tube((s * 0.4, 0, zz), (s * 0.4, 2.5, zz), 0.035, None, 6, 'HullRed')
        for i in range(6): k.tube((-0.4, 0.28 + i * 0.27, -1.9), (0.4, 0.28 + i * 0.27, -1.9), 0.02, None, 5, 'HullRed')
        pts = [(1.72, -1.12), (1.2, -0.4), (0.62, 0.5), (0.3, 1.3), (0.26, 1.75)]
        k.rings([[(-0.36, yy, zz), (-0.36, yy + 0.2, zz), (-0.31, yy + 0.2, zz), (-0.31, yy + 0.05, zz), (0.31, yy + 0.05, zz), (0.31, yy + 0.2, zz), (0.36, yy + 0.2, zz), (0.36, yy, zz)] for yy, zz in pts], 'PlasterSky')
        k.tube((0, 0, 1.4), (0, 0.32, 1.4), 0.03, None, 5, 'HullRed')
        k.solid(k.m, [(s * 0.36, yy, zz) for s in (-1, 1) for yy, zz in ((0, -1.9), (1.75, -1.9), (1.75, -1.1), (0.3, 1.7), (0, 1.7))])
    with k.stand(-3.0, 6.6, 0, 0.0):
        k.tube((0, 0, 0), (0, 0.5, 0), 0.08, None, 8, 'MetalDark')
        k.tube((0, 0.46, 0), (0, 0.54, 0), 1.25, None, 16, 'HullRed')
        for i in range(6): k.path([(math.cos(i * math.pi / 3) * 0.3, 0.54, math.sin(i * math.pi / 3) * 0.3), (math.cos(i * math.pi / 3) * 0.75, 1.1, math.sin(i * math.pi / 3) * 0.75), (math.cos(i * math.pi / 3) * 1.15, 0.54, math.sin(i * math.pi / 3) * 1.15)], 0.025, 5, 'BlossomYellow')
        k.solid(k.m, [(math.cos(i * math.pi / 4) * 1.25, y, math.sin(i * math.pi / 4) * 1.25) for i in range(8) for y in (0, 0.55)])
    for s, z in ((-1, 14.6), (1, 1.6)):
        with k.stand(6.0, z, 0 if s > 0 else 180, 0.0):
            for q in (-1, 1): k.tube((q * 1.6, 0, 0), (q * 1.6, 2.0, 0), 0.05, None, 6, 'EyeWhite', solid=True)
            k.tube((-1.65, 2.0, 0), (1.65, 2.0, 0), 0.05, None, 6, 'EyeWhite')
            for i in range(7): k.tube((-1.5 + i * 0.5, 2.0, 0), (-1.5 + i * 0.5, 0.05, -0.7), 0.012, None, 3, 'MetalLight', (False, False))
            for i in range(4): k.tube((-1.6, 1.7 - i * 0.45, -0.1 - i * 0.16), (1.6, 1.7 - i * 0.45, -0.1 - i * 0.16), 0.012, None, 3, 'MetalLight', (False, False))
    k.blob((4.6, 0.16, 8.8), 0.16, 'HullRed', 1, 0, 1, True)
    for i in range(6): suitcase(k, (-1, 2, 9, -9, 3, 11)[i], (2, -3, 9, 1, 18, -2)[i], i * 60, ('ClothRed', 'ClothBlue', 'ClothPink', 'ClothGreen', 'ClothYellow', 'ClothNavy')[i], True, i % 3 == 1, scale=0.7)
    for x, z, a, c, s in ((1.0, 11.0, 30, 'ClothBlue', 1), (9.6, -1.6, 200, 'ClothRed', 2), (-10.2, 1.4, 120, 'HazmatSuit', 5)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    fence(k, (-21.4, 3), (-17.0, 14.5), 0.2, 3)
    fence(k, (-15.0, 16.6), (-6.0, 21.4), 0.25, 5)
    fence(k, (6.0, 21.4), (15.4, 16.2), 0.3, 7)
    fence(k, (17.6, 13.8), (21.6, 2.0), 0.25, 9)
    dead_tree(k, -18.2, -9.0, 7.4, 6, 20, 'AshBark', 61)
    dead_tree(k, 18.6, -6.4, 7.8, 7, 200, 'BarkGray', 62)
    dead_tree(k, -14.4, 12.6, 6.0, 9, 120, 'AshBark', 63)
    for i in range(9): capim(k, (-19, 16, 3, -5, 18, -9, 8, -13, 1)[i], (6, 13, -5, 16, -2, -4, 17, 2, 14)[i], 6, i)
    for x, z in ((0, 4), (-9, -2), (8, 10), (-14, 3), (3, 16), (16, -2)): toca(k, x, z)
    toca(k, -12.0, -11.0, y1)
    toca(k, 0.5, -11.0, y2)
    spot('marca', -1, 0, -12, 0, (28, 0, 9), 'PlasterSky')
    spot('marca', 14.4, 0, 6, 24, (2.6, 0, 8.8), 'PlasterOchre')
    assa(k, v, g, m, v2)
    fecha('ilha_d_escola', 'Escola Rural', 1)
    return [('geral', (20, 15, 25), (-1, 1.5, -4), 24), ('frente', (-2, 2.0, 21), (-1, 2.6, -8), 18), ('classe', (-8.6, 2.0, -9.9), (-14.6, 1.3, -14), 15, (-11.5, 2.8, -12.7)), ('abrigo', (-1.6, 5.2, -9.9), (-7, 4.2, -14.6), 15, (-4.5, 5.6, -12.5)), ('corredor', (9.0, 5.2, -8.3), (-10, 4.6, -8.6), 20)]


def capela():
    p = comeca('ilha')
    k, v, g, m = Kit('malha;capela'), Kit('vidro;capela'), Kit('brilho;capela'), Kit('malha;marco')
    x0, x1, z0, z1, h, y = -4.6, 4.6, -16.0, -1.5, 5.0, 0.3
    desce = (1.6, 4.35, -14.6, -9.1)
    teto, fundo = -0.35, -3.5
    cova(-5.4, 5.4, -14.6, -3.4, fundo)
    capa('cripta', -5.4, 5.4, -15.8, -3.4, [desce], margem=(7.4, 7.4, 6.6, 7.4))
    laje(k, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, y, 0.62, 'StoneBlock', [desce], lado='StoneBlockDark')
    laje(k, x0 + 1.2, 1.55, z0 + 0.12, z0 + 3.6, y + 0.18, 0.2, 'Marble')
    j = [(3.0 + i * 3.4, 1.1, 1.6, 3.9, 'janela') for i in range(4)]
    casa(k, v, x0, x1, z0, z1, h, y, 0.32, frente=[(4.6, 2.2, 0, 3.2, 'vao')], tras=[(4.6, 1.6, 2.4, 4.4, 'janela')], esq=j, dir_=j, fora='PlasterWhite', dentro='PlasterCream', barra=('WoodDark', 1.0, 'StoneBlock'), moldura='WoodDark', ruinas={'dir': lambda t: 9 if t < 0.5 or t > 0.86 else 2.4 + 0.6 * math.sin(t * 40)})
    telhado(k, x0, x1, z0, z1, y + h, 3.2, p['telha'], 0.5, 'z', 'PlasterWhite', t=0.14, falhas=((1, 5, 9, 0.3, 1), (-1, 11, 13, 0.2, 0.7)))
    for i in range(4):
        z = z0 + 2.9 + i * 3.4
        for s in (-1, 1): k.box((s * (x1 + 0.3), 2.0, z - 1.7), (0.44, 4.0, 0.5), 'StoneBlock', bevel=0.05, solid=True)
    tx0, tx1, tz0, tz1, th = -1.9, 1.9, -1.5, 2.3, 8.6
    laje(m, tx0 - 0.25, tx1 + 0.25, tz0, tz1 + 0.25, y, 0.62, 'StoneBlock', lado='StoneBlockDark')
    casa(m, None, tx0, tx1, tz0 + 0.2, tz1, th, y, 0.34, frente=[(1.9, 1.7, 0, 2.7, 'vao'), (1.9, 1.3, 6.2, 8.0, 'vao')], tras=[(1.9, 2.2, 0, 3.2, 'vao'), (1.9, 1.3, 6.2, 8.0, 'vao')], esq=[(1.8, 1.3, 6.2, 8.0, 'vao')], dir_=[(1.8, 1.3, 6.2, 8.0, 'vao')], fora='PlasterWhite', dentro='PlasterCream', barra=('StoneBlock', 1.0, 'StoneBlock'))
    laje(m, tx0 + 0.1, tx1 - 0.1, tz0 + 0.3, tz1 - 0.1, y + 5.6, 0.2, 'PlankDark')
    m.rings([[(sx * r, yy, 0.5 + sz * r) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for yy, r in ((y + th, 2.35), (y + th + 0.2, 2.35), (y + th + 3.6, 0.08))], p['telha'])
    m.box((0, y + th + 4.0, 0.5), (0.12, 1.5, 0.12), 'WoodDark', (0, 0, 8))
    m.box((-0.05, y + th + 4.25, 0.5), (0.8, 0.12, 0.12), 'WoodDark', (0, 0, 8))
    bell = [(0.0, 0.05), (0.02, 0.2), (0.16, 0.3), (0.5, 0.36), (0.72, 0.5), (0.78, 0.54)]
    m.rings([[(math.cos(math.tau * i / 14) * r, y + 8.1 - d, 0.5 + math.sin(math.tau * i / 14) * r) for i in range(14)] for d, r in bell] + [[(math.cos(math.tau * i / 14) * r, y + 8.1 - d, 0.5 + math.sin(math.tau * i / 14) * r) for i in range(14)] for d, r in ((0.78, 0.46), (0.5, 0.3), (0.2, 0.1))], 'Brass', (True, True), True)
    m.tube((-1.75, y + 8.15, 0.5), (1.75, y + 8.15, 0.5), 0.09, None, 8, 'WoodDark')
    for i in range(6):
        z = -4.0 - i * 1.35
        for s in (-1, 1):
            if (i, s) in ((2, 1), (5, 1), (4, 1), (3, 1)): continue
            with k.frame(s * 2.35, y, z, (0, 6, -4, 0, 8, 0)[i]):
                k.box((0, 0.44, 0), (2.7, 0.07, 0.42), 'WoodLight', bevel=0.012)
                k.box((0, 0.78, -0.24), (2.7, 0.62, 0.06), 'WoodLight', (0, -8, 0), 0.012)
                for q in (-1.25, 1.25): k.box((q, 0.42, -0.04), (0.08, 0.84, 0.5), 'WoodDark', bevel=0.012)
                k.solid(k.m, [(sx * 1.35, hh, zz) for sx in (-1, 1) for hh, zz in ((0, 0.22), (0, -0.3), (0.48, 0.22), (1.05, -0.3))])
    yy = y + 0.18
    k.box((-1.2, yy + 0.5, z0 + 1.7), (2.2, 1.0, 0.9), 'Marble', bevel=0.03, solid=True)
    k.box((-1.2, yy + 1.02, z0 + 1.7), (2.5, 0.07, 1.1), 'ClothWhite', bevel=0.01)
    k.box((-1.2, yy + 1.06, z0 + 1.7), (0.7, 0.02, 1.12), 'Velvet')
    for i, u in enumerate((-2.2, -1.9, -0.5, -0.2)): vela(k, g, u, yy + 1.06, z0 + 1.6 + 0.12 * (i % 2), 0.14 + 0.05 * (i % 3), i)
    skull(k, -1.2, yy + 1.07, z0 + 1.75, 0)
    k.box((0.0, 3.0, z0 + 0.22), (0.16, 2.6, 0.1), 'WoodDark')
    k.box((0.0, 3.5, z0 + 0.24), (1.4, 0.16, 0.1), 'WoodDark')
    sala(k, 0, -6.6, 8, 8, y, 5, 'Church')
    caixa(k, -4.0, z0 + 4.6, 60, y)
    for i, (x, z) in enumerate(((-3.9, -3.0), (-3.5, -3.1), (3.8, -4.6), (0.9, -12.6), (-0.4, -11.9), (0.3, -11.6))): vela(k, g, x, y if z > -12.3 else y, z, 0.12 + 0.04 * (i % 4), i)
    spot('luz', -1.2, yy + 1.9, z0 + 2.4, 40, (8, 2.0, 4), 'Fire')
    grade(k, (desce[0], desce[3] + 0.0), (desce[0], desce[2] + 0.1), y, 0.95, 'WoodDark')
    laje(k, -5.6, 5.6, -15.9, -3.2, fundo, 0.3, 'StoneBlockDark')
    laje(k, -5.6, 5.6, -14.9, -3.2, 0.02, 0.36, 'StoneBlockDark', [desce])
    escada_ate(k, 2.95, desce[3], 0, fundo, y, 2.4, 'StoneBlock', 'StoneBlockDark', (False, False), cheia=True)
    H = teto - fundo
    parede(k, (-5.4, -3.4), (5.4, -3.4), H, 0.3, (), fundo, 'StoneBlock', 'StoneBlock', pontas=(0.15, 0.15))
    parede(k, (5.4, -15.75), (-5.4, -15.75), 0.0 - fundo, 0.3, (), fundo, 'StoneBlock', 'StoneBlock', pontas=(0.15, 0.15))
    parede(k, (5.4, -3.4), (5.4, -15.75), 0.0 - fundo, 0.3, (), fundo, 'StoneBlock', 'StoneBlock', pontas=(-0.15, -0.15))
    parede(k, (-5.4, -15.75), (-5.4, -3.4), 0.0 - fundo, 0.3, (), fundo, 'StoneBlock', 'StoneBlock', pontas=(-0.15, -0.15))
    parede(k, (4.32, desce[2]), (4.32, desce[3]), 0.0 - fundo, 0.12, (), fundo, 'StoneBlock', 'StoneBlock')
    for x in (-2.0, 2.0):
        for z in (-8.6, -5.6):
            k.tube((x, fundo, z), (x, teto + 0.02, z), 0.26, None, 10, 'StoneBlock', solid=True)
            for q in (fundo + 0.1, teto - 0.1): k.box((x, q, z), (0.74, 0.24, 0.74), 'StoneBlockDark', bevel=0.04)
    for i in range(3):
        for s in (-1, 1):
            z = -5.0 - i * 2.3
            if s > 0 and i > 1: continue
            k.box((s * 4.55, fundo + 0.42, z), (1.3, 0.84, 2.0), 'StoneBlock', bevel=0.04, solid=True)
            if i != 1: k.box((s * 4.55, fundo + 0.9, z), (1.44, 0.14, 2.12), 'Marble', bevel=0.03)
            else:
                k.box((s * 4.1, fundo + 0.55, z + 0.2), (1.3, 0.13, 2.0), 'Marble', (0, 0, s * 42), 0.03)
                skeleton(k, s * 4.55, z - 0.1, 0, 'deitado', None, fundo + 0.84, 30 + i)
    for i in range(12):
        a = math.tau * i / 12
        vela(k, g, math.cos(a) * 1.5, fundo, -7.1 + math.sin(a) * 1.5, 0.1 + 0.06 * (i % 3), i)
    puddle(k, g, 0, -7.1, 1.0, 14, 0.04, y=fundo)
    for i in range(7):
        a = i * 0.93
        with k.frame(-2.6 + math.cos(a) * 0.5, fundo - 0.05, -12.9 + math.sin(a) * 0.7, i * 50, (i * 37) % 40 - 20, (i * 53) % 40 - 20):
            acende(k, g, lambda q: (q.tube((0, 0, 0), (0, 0.6 + 0.25 * (i % 3), 0), 0.13, 0.1, 6, 'ToxicLight', smooth=False), q.tube((0, 0.6 + 0.25 * (i % 3), 0), (0, 0.9 + 0.25 * (i % 3), 0), 0.1, 0.01, 6, 'ToxicGlow', smooth=False)))
    spot('luz', 0, fundo + 1.6, -7.1, 35, (9, 2.4, 3), 'Fire')
    spot('luz', -2.6, fundo + 1.4, -12.6, 20, (8, 2.0, 0.8), 'ToxicGlow')
    skeleton(k, -0.8, -5.2, 160, 'sentado', 'ClothBrown', fundo, 41)
    skeleton(k, 0.9, -5.1, 200, 'sentado', 'ClothBlack', fundo, 42)
    skeleton(k, -2.3, -7.4, 90, 'sentado', 'ClothBrown', fundo, 43)
    caixa(k, -4.5, -13.6, 60, fundo)
    caixa(k, -0.4, -14.9, 0, fundo)
    sala(k, -1.0, -9.0, 8, 9, fundo, 6, 'Church')
    spot('sombra', 0, -1.6, -9.6, 0, (12, 4.2, 13.4))
    toca(k, -1.4, -10.4, fundo)
    toca(k, 3.2, -6.8, fundo)
    rng = random.Random(4)
    for r in range(4):
        for c in range(4):
            x, z = -17.6 + c * 2.7 + rng.uniform(-0.2, 0.2), 9.0 - r * 3.6 + rng.uniform(-0.2, 0.2)
            if (r, c) in ((1, 2), (3, 0)):
                with k.stand(x, z + 0.6, 0, 0.0):
                    k.blob((0.9, 0.0, 0.2), (0.7, 0.3, 1.0), 'Mud', 1, 0.1, r + c)
                    k.box((0, 0.03, 0.2), (0.9, 0.05, 1.9), 'Black')
                continue
            kind = rng.random()
            if kind < 0.45: cross(k, x, z, 0, rng.uniform(-8, 8), 'WoodDark' if kind < 0.25 else 'StoneBlock')
            else:
                with k.stand(x, z, rng.uniform(-6, 6), 0.1, rng.uniform(-7, 7), rng.uniform(-6, 6)):
                    k.hull([(sx * 0.36, yy, sz * 0.08) for sx in (-1, 1) for yy in (0, 0.85) for sz in (-1, 1)] + [(sx * 0.2, 1.08, sz * 0.08) for sx in (-1, 1) for sz in (-1, 1)], 'StoneBlock' if kind < 0.8 else 'StoneBlockDark', solid=True)
                    k.box((0, 0.62, 0.085), (0.44, 0.05, 0.012), 'StoneBlockDark')
                    k.box((0, 0.5, 0.085), (0.34, 0.04, 0.012), 'StoneBlockDark')
                with k.stand(x, z, 0, 0.0): k.blob((0, 0, 1.0), (0.45, 0.14, 0.9), 'Mud', 1, 0.09, r * 4 + c)
    with k.frame(12.6, 0, -7.6, -14):
        laje(k, -2.6, 2.6, -3.0, 3.0, 0.2, 0.4, 'StoneBlock', lado='StoneBlockDark')
        casa(k, v, -2.3, 2.3, -2.7, 2.7, 2.8, 0.2, 0.3, frente=[(2.3, 1.3, 0, 2.2, 'vao')], fora='StoneBlock', dentro='StoneBlockDark')
        telhado(k, -2.3, 2.3, -2.7, 2.7, 3.0, 1.3, 'StoneBlockDark', 0.3, 'z', 'StoneBlock', forro='StoneBlockDark')
        for s in (-1, 1):
            k.box((s * 1.5, 0.62, -0.6), (1.0, 0.84, 2.4), 'Marble', bevel=0.04, solid=True)
            k.box((s * 1.95, 2.0, 3.0), (0.4, 3.6, 0.4), 'StoneBlock', bevel=0.04, solid=True)
        skeleton(k, -1.5, -0.8, 0, 'deitado', None, 1.04, 50)
        caixa(k, 0.0, -2.1, 0, 0.2)
        sala(k, 0, 0, 3.6, 4.6, 0.2, 2, 'Church')
        luz(k, g, 0, 2.3, 0.4, 'ToxicLight', 5, 1.4, 0.5, 4, 'bulbo')
    for i, (x, z, a) in enumerate(((3.4, 6.6, 0), (6.2, 8.0, 40), (0.4, 9.4, -60))):
        with k.stand(x, z, a, 0.0):
            for s in range(3):
                q = math.tau * s / 3
                k.tube((math.cos(q) * 0.7, -0.1, math.sin(q) * 0.7), (0, 2.0, 0), 0.04, None, 5, 'WoodDark')
            k.tube((0, 1.75, 0), (0, 1.3, 0), 0.012, None, 4, 'Rope')
            skull(k, 0, 1.08, 0, 30 * i)
    puddle(k, g, 12.0, 4.6, 1.8, 77)
    spot('luz', 12.0, 1.0, 4.6, 16, (7, 1.4, 0.7), 'ToxicLight')
    for pts in ([(-20, -2), (-20.4, 5), (-18.6, 11.8)], [(-18.6, 11.8), (-8.0, 14.0)], [(-6.8, 13.4), (-6.8, -1.6)]):
        for a, b in zip(pts, pts[1:]):
            d = math.hypot(b[0] - a[0], b[1] - a[1])
            count = max(1, round(d / 2.2))
            for i in range(count):
                u0, u1 = [(a[0] + (b[0] - a[0]) * q / count, a[1] + (b[1] - a[1]) * q / count) for q in (i, i + 1)]
                if rng.random() < 0.25 or abs(u0[1] - 5.0) < 1.6 and u0[0] > -7: continue
                grade(k, u0, u1, 0.0, 1.15, 'MetalDark')
    carcaca(k, 14.6, 11.6, 30, 'picape', 'ClothBlack', seed=33, falta=((0, 1),))
    dead_tree(k, -13.0, -12.6, 8.2, 7, 40, 'AshBark', 71)
    dead_tree(k, 18.8, 0.6, 7.2, 9, 260, 'BarkGray', 72)
    dead_tree(k, 8.6, -18.4, 6.8, 6, 100, 'AshBark', 73)
    dead_tree(k, -11.4, 17.0, 6.2, 8, 300, 'BarkGray', 74)
    for i in range(9): capim(k, (-14, -9, 7, 16, -20, 5, 9, -5, 17)[i], (2, 11, 1, -14, -8, 15, -3, 18, 7)[i], 6, i)
    for x, z in ((0, 8), (-12, 4), (9, 0), (-9, -8), (14, 8), (-15, -3)): toca(k, x, z)
    toca(k, 0, -8, y)
    spot('marca', 0, 0, -8, 0, (9.6, 0, 15), 'RoofTileDark')
    spot('marca', 12.6, 0, -7.6, -14, (5, 0, 6), 'StoneBlock')
    spot('marca', -13.4, 0, 4, 0, (11, 0, 15), 'Mud')
    assa(k, v, g, m)
    fecha('ilha_d_capela', 'Capela do Brejo', 2)
    return [('geral', (20, 15, 25), (-1, 1.5, -3), 24), ('frente', (4.5, 2.0, 20), (0, 4.0, -2), 20), ('nave', (-0.4, 2.0, -2.4), (-0.6, 1.8, -16), 16, (-0.4, 3.4, -8), (-1.2, 2.4, -13)), ('cripta', (3.4, -2.0, -4.0), (-3, -2.8, -12), 15, (0, -1.6, -7), (-2.6, -2, -12.4)), ('escada', (0.6, 2.2, -9.4), (3.2, -1.5, -14), 16, (3, 1, -11))]


def motor():
    p = comeca('ilha')
    k, v, g, m = Kit('malha;posto'), Kit('vidro;posto'), Kit('brilho;posto'), Kit('malha;marco')
    from DEADZONE_ilha import wing, engine
    x0, x1, z0, z1, y, h = -17.0, -6.0, -13.0, -5.0, 0.18, 3.1
    laje(k, -17.6, -5.2, -13.4, -2.4, y, 0.4, 'FloorTile', lado='ConcreteDark')
    casa(k, v, x0, x1, z0, z1, h, y, frente=[(2.6, 3.4, 0.5, 2.5, 'janela'), (6.0, 1.5, 0, 2.4, 'vao'), (8.9, 2.6, 0.5, 2.5, 'janela')], dir_=[(4.0, 2.4, 0.5, 2.5, 'janela')], tras=[(2.0, 1.2, 0, 2.15, 'porta')], fora='EyeWhite', dentro='PlasterCream', barra=('HullRed', 0.5, 'FloorTile'), moldura='MetalPlateDark')
    laje(k, x0 - 0.4, x1 + 0.4, z0 - 0.4, z1 + 0.9, y + h + 0.2, 0.2, 'ConcreteDark', teto='PlasterWhite', lado='HullRed')
    parapeito(k, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.8, y + h + 0.2, 0.5, 'EyeWhite', 0.18, vaos=('esq',))
    escada_ate(k, x0 - 0.4, -11.6, 90, 0, y + h + 0.2, 1.1, 'MetalPlate', 'MetalPlateDark')
    letreiro(m, 'POSTO MARÉ MORTA', -11.5, y + h + 0.94, z1 + 0.97, 0, 0.55, 'HullRed', 'EyeWhite')
    parede(k, (-9.6, z0), (-9.6, z1), h, 0.14, [(2.4, 1.1, 0, 2.15, 'porta')], y, 'PlasterCream', 'PlasterCream', pontas=(-0.11, -0.11))
    for i, x in enumerate((-15.4, -13.3, -11.6)):
        shelf(k, x, y, -9.2, 90, 3.0, 1.6, 'MetalPlate', seed=80 + i, full=True)
    for i in range(3): geladeira(k, -16.0 + i * 0.75, -12.5, 0, y, 'EyeWhite')
    pia(k, -10.6, -6.6, -90, y, 2.0, 'HullRed', 'Marble', False)
    k.box((-10.6, y + 1.08, -6.3), (0.36, 0.3, 0.4), 'MetalPlateDark', bevel=0.04)
    caixa(k, -7.0, -12.2, -30, y)
    shelf(k, -6.5, y, -6.35, -90, 1.9, 2.2, 'MetalPlate', seed=90)
    vaso(k, -9.1, -5.5, 180, y)
    sala(k, -13.4, -9.0, 6.6, 7.0, y, 6, 'Market')
    sala(k, -7.8, -9.4, 2.8, 6.0, y, 3, 'Garage')
    caixa(k, -15.8, -11.0, 90, y + h + 0.2)
    cama(k, -13.2, -11.4, 90, y + h + 0.2, 'LifeVest')
    sala(k, -12, -9, 8, 5, y + h + 0.2, 2, 'Camp')
    luz(k, g, -13.4, y + h - 0.05, -7.4, 'Flash', 9, 1.6, 0.72, 7)
    luz(k, g, -7.8, y + h - 0.05, -9.6, 'Flash', 6, 1.4, 0.3)
    papeis(k, -13.8, -6.4, 1.4, 10, y, 6)
    cx, cz = -8.0, 4.6
    laje(k, cx - 5.4, cx + 5.4, cz - 2.8, cz + 2.8, 0.14, 0.3, 'Concrete', lado='Hazard')
    for i, x in enumerate((cx - 3.6, cx + 3.6)):
        k.box((x, 2.4 if i == 0 else 1.6, cz), (0.42, 4.6 if i == 0 else 3.0, 0.42), 'EyeWhite', (0, 0, 0 if i == 0 else 9), 0.03, solid=True)
    with k.frame(cx + 0.3, 4.05, cz, 0, 4, -15):
        k.box((0, 0, 0), (13.4, 0.55, 7.0), 'EyeWhite', bevel=0.05, solid=True)
        k.box((0, 0, 0), (13.5, 0.22, 7.1), 'HullRed', bevel=0.02)
        for i in range(3): k.box((-4 + i * 4, -0.3, 0), (1.6, 0.06, 0.6), 'Glass')
    for x in (cx - 1.7, cx + 1.4):
        with k.frame(x, 0.14, cz, 0, 0, 0 if x < cx else -7):
            k.box((0, 0.85, 0), (0.62, 1.7, 0.46), 'HullRed', bevel=0.05, solid=True)
            for s in (-1, 1):
                k.box((0, 1.3, s * 0.235), (0.44, 0.34, 0.02), 'Black', bevel=0.01)
                k.path([(0.32, 1.1, s * 0.1), (0.52, 0.9, s * 0.16), (0.5, 0.3, s * 0.16), (0.36, 0.8, s * 0.2)], 0.025, 5, 'Rubber')
    with m.stand(3.8, 14.4, -16, 0.2, 0, 6):
        for s in (-0.55, 0.55): m.box((s, 3.2, 0), (0.18, 6.4, 0.18), 'MetalPlate', bevel=0.02, solid=True)
        m.box((0, 5.4, 0), (2.4, 2.8, 0.34), 'EyeWhite', bevel=0.05)
        m.box((0, 6.95, 0), (2.4, 0.6, 0.36), 'HullRed', bevel=0.05)
        for s in (1, -1):
            for i, c in enumerate(('5.79', '4.35', '5.12')):
                m.box((0, 6.1 - i * 0.62, s * 0.18), (1.9, 0.46, 0.03), 'Black', bevel=0.01)
    lx, lz = 9.0, 0.5
    covas.append((lx, lz, 4.4, 4.6, -1.5, 0, 5.0))
    k2 = Kit('malha;lodo')
    n = 26
    anel = lambda r, up: [(lx + math.cos(math.tau * i / n) * r * (1 + 0.1 * math.sin(i * 1.7)), up, lz + math.sin(math.tau * i / n) * r * (1 + 0.1 * math.cos(i * 2.3))) for i in range(n)]
    k2.rise(k2.rings([anel(7.4, -0.42), anel(6.6, -0.38)], 'ToxicDark', (False, False)))
    acende(k2, g, lambda q: q.face(anel(6.6, -0.38)[::-1], 'ToxicLight'))
    acende(k2, g, lambda q: q.face(anel(4.0, -0.365)[::-1], 'ToxicGlow'))
    for i in range(9):
        a, d = i * 2.3, 1.2 + 0.62 * i
        acende(k2, g, lambda q: q.blob((lx + math.cos(a) * d, -0.37, lz + math.sin(a) * d), (0.2 + 0.04 * i, 0.1, 0.2 + 0.04 * i), 'ToxicGlow', 0, 0.05, i))
    spot('luz', lx, 1.2, lz, 18, (15, 3.0, 0.8), 'ToxicGlow')
    with m.frame(lx - 1.6, 1.2, lz - 0.4, 40, -14, 10):
        engine(m, True)
        m.box((0, 1.5, 1.4), (0.5, 1.1, 1.8), 'Airliner', bevel=0.05)
    m.solid(Matrix.Translation((lx - 0.9, 0, lz + 0.1)), [(sx * 1.6, yy, sz * 1.5) for sx in (-1, 1) for yy in (-1.6, 0.8) for sz in (-1, 1)])
    ilha = [(math.cos(math.tau * i / 10) * 3.5, math.sin(math.tau * i / 10) * 3.0) for i in range(10)]
    k.rings([[(lx + a * 1.2, -1.8, lz + b * 1.2) for a, b in ilha], [(lx + a, -0.12, lz + b) for a, b in ilha]], 'Cinder')
    k.solid(Matrix(), [(lx + a * q, yy, lz + b * q) for a, b in ilha for q, yy in ((1.2, -1.8), (1.0, -0.12))])
    prancha = [(9.4, 11.0, 0.05), (9.2, 8.4, 0.12), (9.6, 5.4, 0.12), (10.6, 2.6, -0.08)]
    for (ax, az, ay), (bx, bz, by) in zip(prancha, prancha[1:]):
        d = math.hypot(bx - ax, bz - az)
        with k.frame((ax + bx) / 2, (ay + by) / 2, (az + bz) / 2, math.degrees(math.atan2(bx - ax, bz - az)), -math.degrees(math.atan2(by - ay, d))):
            k.box((0, -0.05, 0), (1.5, 0.1, d + 0.25), 'Airliner', bevel=0.015, solid=True)
            for q in (-0.5, 0.5): k.box((q, -0.14, 0), (0.1, 0.1, d), 'MetalPlateDark')
            for s in (-1, 1): k.tube((s * 0.6, -1.7, d * 0.4), (s * 0.6, -0.1, d * 0.4), 0.07, None, 6, 'MetalDark')
    caixa(k, 11.4, -0.6, -60, -0.12)
    toca(k, 10.8, 1.2, -0.12)
    with k.frame(16.6, 1.7, -9.0, 118, 6, -10): wing(k, 9.0, 4.2, 1.7, 3.4, light='Red', seed=12)
    k.solid(Matrix(), [(16.6 + sx * 1.6, yy, -9.0 + sz * 1.6) for sx in (-1, 1) for yy in (0, 2.2) for sz in (-1, 1)])
    cisterna(k, 3.6, -14.4, 72, 'EyeWhite', 'HullRed', 3)
    cisterna(k, -16.4, 9.6, 156, 'EyeWhite', 'HullRed', 8)
    carcaca(k, -4.6, 7.6, 84, 'carro', 'ClothYellow', True, seed=17)
    carcaca(k, -11.6, 1.8, 262, 'picape', 'ClothRed', True, batida=0.5, seed=19, falta=((0, 1),))
    carcaca(k, 1.4, 3.4, 35, 'carro', 'ClothGray', True, tomba=180, seed=21)
    rubble(k, -2.4, 4.8, 2.0, 12, ('EyeWhite', 'MetalPlateDark', 'Soot'), 14, None, 0.45)
    rubble(k, 14.8, 8.0, 2.2, 14, ('Airliner', 'MetalPlateDark', 'Soot', 'AirlinerTeal'), 15, None, 0.5)
    for i, (x, z) in enumerate(((-3.6, -6.6), (-3.0, -7.3), (-4.0, -7.6), (15.6, 2.6), (3.0, -4.6), (-18.6, 2.0))): barrel(k, x, z, i * 47, ('HullRed', 'Rust', 'Hazard')[i % 3], i in (2, 4))
    tires(k, -18.6, -5.4, 4, 2)
    tires(k, -17.9, -4.4, 2, 3)
    for x, z, a, c, s in ((-9.0, 9.6, 30, 'LifeVest', 1), (4.6, 9.8, 140, 'HazmatSuit', 2), (-0.4, -9.0, 230, 'ClothRed', 4)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    skeleton(k, -11.6, -6.6, 90, 'sentado', 'HullRed', y, 9)
    for i, (x, z, hh, a) in enumerate(((17.6, 9.6, 7, 40), (19.4, 1.4, 6.4, 90), (11.8, -13.4, 7.4, 180), (18.8, -13.2, 5.6, 120), (-19.0, -16.0, 7.2, 250), (-1.8, -18.4, 6.6, 200))): dead_tree(k, x, z, hh, 9 + i, a, 'Soot' if i < 4 else 'AshBark', 90 + i, snapped=i % 3 == 1)
    for i in range(7): capim(k, (-19, -3, 6, 15, -13, -20, 2)[i], (14, 12, -9, 13, -17, -2, 18)[i], 6, i, 'Soot' if i % 2 else None)
    for x, z in ((0, 0), (-14, 6), (5, -8), (13, 11), (-4, -11), (-10, 12)): toca(k, x, z)
    toca(k, -13, -7.4, y)
    spot('marca', -11.5, 0, -9, 0, (11, 0, 8), 'HullRed')
    spot('marca', -8, 0, 4.6, 0, (11, 0, 6), 'EyeWhite')
    spot('marca', lx, 0, lz, 0, (13, 1, 13), 'ToxicLight')
    assa(k, v, g, m, k2)
    fecha('ilha_d_motor', 'Posto Maré Morta', 1)
    return [('geral', (22, 15, 25), (-1, 1, -2), 24), ('frente', (-1.0, 2.0, 21), (-1, 2.4, -4), 18), ('loja', (-10.6, 2.0, -8.2), (-16, 1.2, -11), 15, (-13, 2.8, -7), (-13.4, 2.6, -10.6)), ('lago', (9.6, 2.4, 13.6), (9, 0.4, 0), 20), ('teto', (-17.5, 5.4, -8.6), (-8, 3.6, -9.6), 18)]


def pesquisa():
    p = comeca('ilha')
    k, v, g, m = Kit('malha;escavacao'), Kit('vidro;escavacao'), Kit('brilho;escavacao'), Kit('malha;marco')
    F = -4.4
    covas.append((1.0, -1.0, 4.6, 4.2, F, 0, 7.6))
    cova(-5.0, 7.0, -18.6, -9.6, F, folga=3.0)
    capa('camara', -5.0, 7.0, -18.6, -9.6, [], margem=(7.0, 7.0, 5.0, 0.35), morro=1.5)
    covas[-1] = (1.0, -13.4, 9.0, 8.2, F - 0.1, 0, 0.6)
    H = 3.7
    laje(k, -5.2, 7.2, -18.8, -8.9, F, 0.3, 'Basalt')
    laje(k, -5.2, 7.2, -18.8, -9.25, F + H + 0.5, 0.5, 'BasaltDark', teto='BasaltDark')
    parede(k, (-12.4, -9.45), (14.4, -9.45), H + 0.9, 0.42, [(13.4, 3.2, 0, 2.9, 'vao')], F, 'PlankDark', 'Basalt')
    for i in range(14):
        x = -11.6 + i * 1.94
        if abs(x - 1.0) < 1.9: continue
        k.box((x, F + 2.3, -9.12), (0.24, 4.6, 0.24), 'WoodDark', bevel=0.02)
    for s in (-1, 1): k.box((1.0 + s * 1.75, F + 1.5, -9.1), (0.3, 3.0, 0.34), 'WoodLight', bevel=0.03)
    k.box((1.0, F + 3.05, -9.1), (4.1, 0.34, 0.4), 'WoodLight', bevel=0.03)
    k.box((1.0, F + 3.5, -8.95), (2.2, 0.5, 0.05), 'Hazard', bevel=0.01)
    letreiro(k, 'NÚCLEO B', 1.0, F + 3.38, -8.92, 0, 0.26, 'Black')
    for a, b in (((7.0, -9.6), (7.0, -18.6)), ((7.0, -18.6), (-5.0, -18.6)), ((-5.0, -18.6), (-5.0, -9.6))): parede(k, a, b, H, 0.4, (), F, 'BasaltDark', 'Basalt', pontas=(0.0, 0.0))
    rng = random.Random(12)
    for i in range(26):
        side = i % 3
        x, z = (-4.7, -10.4 - rng.random() * 7.8) if side == 0 else (6.7, -10.4 - rng.random() * 7.8) if side == 1 else (-4.4 + rng.random() * 10.8, -18.3)
        k.rock(x, F + rng.uniform(0.1, 3.3), z, rng.uniform(0.5, 1.0), rng.choice(('Basalt', 'BasaltDark', 'BasaltLight')), 200 + i, False)
    for x in (-2.2, 4.2):
        for z in (-11.4, -14.4, -17.2):
            k.box((x, F + H / 2, z), (0.26, H, 0.26), 'WoodDark', bevel=0.02, solid=True)
        k.box((x, F + H - 0.14, -14.3), (0.3, 0.28, 8.2), 'WoodLight', bevel=0.02)
    with k.frame(1.0, F, -15.6):
        k.rings([[(math.cos(math.tau * i / 12) * r, yy, math.sin(math.tau * i / 12) * r) for i in range(12)] for yy, r in ((0, 1.7), (0.35, 1.7), (0.45, 1.5), (0.45, 1.2), (0.2, 1.1))], 'LeadGray', (False, True))
        acende(k, g, lambda q: [q.tube((math.cos(i * 1.05) * 0.6 * (i > 0), 0.2, math.sin(i * 1.05) * 0.6 * (i > 0)), (math.cos(i * 1.05) * (0.7 + 0.2 * (i % 2)) * (i > 0), 1.3 + 0.9 * ((i * 7) % 4) / 3 + (1.0 if i == 0 else 0), math.sin(i * 1.05) * (0.7 + 0.2 * (i % 2)) * (i > 0)), 0.3, 0.02, 6, 'ToxicGlow' if i % 2 else 'ToxicLight', smooth=False) for i in range(7)])
        k.solid(k.m, [(math.cos(math.tau * i / 8) * 1.7, yy, math.sin(math.tau * i / 8) * 1.7) for i in range(8) for yy in (0, 1.6)])
        for i in range(4):
            a = math.pi / 4 + i * math.pi / 2
            k.box((math.cos(a) * 2.0, 0.9, math.sin(a) * 2.0), (0.2, 1.8, 0.2), 'Hazard', bevel=0.02)
            k.tube((math.cos(a) * 2.0, 1.75, math.sin(a) * 2.0), (math.cos(a) * 0.7, 2.3, math.sin(a) * 0.7), 0.05, None, 6, 'MetalDark')
    spot('luz', 1.0, F + 2.4, -14.4, 22, (13, 4.0, 1.0), 'ToxicGlow')
    luz(k, g, -2.2, F + H - 0.35, -10.8, 'Flash', 6, 1.4, 0.74, 7)
    console(k, g, -4.0, F, -12.4, 90, 2.4, 14, 'LabWhite', True, 0.7)
    table(k, 5.9, F, -12.6, 90, 2.0, 0.8, color='LabWhite', loot=0.3)
    shelf(k, 5.9, F, -15.6, -90, 1.8, 1.9, 'LabWhite', seed=71)
    caixa(k, -3.4, -17.6, 30, F, 'nucleo')
    caixa(k, 5.6, -17.4, -30, F)
    sala(k, 1.0, -12.4, 9.6, 5.0, F, 6)
    spot_at(k, 'covil', (1.0, F, -11.6))
    spot('sombra', 1.0, F + 1.8, -14.2, 0, (12.4, 4.6, 9.4))
    skeleton(k, -1.6, -13.0, 40, 'deitado', 'HazmatSuit', F, 5)
    skeleton(k, 3.6, -11.0, 200, 'sentado', 'LabWhite', F, 6)
    for i, (x, z, a, w, d) in enumerate(((-3.8, 2.4, 20, 2.2, 1.6), (5.6, -4.4, -30, 1.8, 1.2), (-2.6, -5.8, 60, 2.0, 1.4))):
        k.frame(x, F - 0.03, z, a)
        for s in range(5):
            q = s * 1.26
            with k.frame(math.cos(q) * w * 0.3, 0, math.sin(q) * d * 0.4, s * 70, (s * 31) % 30 - 15, (s * 43) % 30 - 15): acende(k, g, lambda e: (e.tube((0, -0.1, 0), (0, 0.5 + 0.3 * (s % 3), 0), 0.17, 0.13, 6, 'ToxicLight', smooth=False), e.tube((0, 0.5 + 0.3 * (s % 3), 0), (0, 0.85 + 0.35 * (s % 3), 0), 0.13, 0.01, 6, 'ToxicGlow', smooth=False)))
        k.stack.pop()
    spot('luz', 0, F + 2.0, -1.0, 18, (13, 2.6, 0.8), 'ToxicLight')
    tabuas = [(1.0, 12.6, 0.06), (1.0, 8.0, -1.0), (1.0, 3.6, F + 0.08)]
    for (ax, az, ay), (bx, bz, by) in zip(tabuas, tabuas[1:]):
        d = az - bz
        L = math.hypot(d, ay - by)
        with k.frame(ax, (ay + by) / 2, (az + bz) / 2, 180, math.degrees(math.atan2(ay - by, d))):
            k.box((0, -0.06, 0), (2.6, 0.12, L + 0.1), 'PlankLight', bevel=0.01, solid=True)
            for i in range(int(L / 0.7)): k.box((0, 0.015, -L / 2 + 0.4 + i * 0.7), (2.4, 0.05, 0.09), 'WoodDark')
            for s in (-1, 1): k.box((s * 1.2, -0.14, 0), (0.14, 0.2, L), 'WoodDark')
    for s in (-1, 1):
        for i, (z, yy) in enumerate(((11.6, 0), (8.6, -0.8), (6.0, -2.4))): k.tube((1.0 + s * 1.4, yy - 1.4, z), (1.0 + s * 1.4, yy + 1.0, z), 0.05, None, 6, 'WoodDark')
        k.path([(1.0 + s * 1.4, 1.0, 11.6), (1.0 + s * 1.4, 0.2, 8.6), (1.0 + s * 1.4, -1.4, 6.0)], 0.03, 5, 'Rope')
    container_sala(k, v, -15.4, -1.0, 8, 'LabWhite', 0.0, 7.0, 'dir', [(1, 2.2, 1.4, 1.0, 1.95), (1, -2.2, 1.4, 1.0, 1.95)])
    container_sala(k, v, -14.6, 7.6, -6, 'HazmatSuit', 0.0, 6.0, 'dir', [(1, 1.9, 1.2, 1.0, 1.95), (-1, -1.4, 1.2, 1.0, 1.95)])
    container_sala(k, v, 15.6, 2.2, -10, 'LabWhite', 0.0, 7.0, 'esq', [(-1, 2.2, 1.4, 1.0, 1.95), (-1, -2.2, 1.4, 1.0, 1.95)])
    with k.frame(-15.4, 0.16, -1.0, 8):
        console(k, g, -0.75, 0, -1.8, 90, 2.6, 21, 'LabTeal', True, 0.8)
        table(k, -0.85, 0, 1.6, 90, 2.4, 0.7, color='LabWhite', loot=0.4)
        for i in range(4): k.tube((-0.9, 0.86, 1.0 + i * 0.3), (-0.9, 1.1, 1.0 + i * 0.3), 0.05, None, 7, ('ToxicDark', 'Glass', 'LabTeal', 'ClothRed')[i])
        chair(k, 0.2, 0, -1.6, 90)
        caixa(k, 0.5, 2.8, 180, 0)
        sala(k, 0, 0, 2.0, 6, 0, 4)
        luz(k, g, 0, 2.38, 0, 'Flash', 7, 1.6, 0.3)
    with k.frame(-14.6, 0.16, 7.6, -6):
        locker_row(k, -0.62, 0, -2.66, 0, 2, 'LabTeal', True, 7)
        cama(k, -0.65, 1.9, 0, 0, 'HazmatSuit')
        caixa(k, 0.6, -2.4, 0, 0)
        sala(k, 0, 0, 2.0, 5, 0, 3)
        luz(k, g, 0, 2.38, 0.4, 'Flash', 6, 1.4, 0.7, 6)
    with k.frame(15.6, 0.16, 2.2, -10):
        shelf(k, 0.9, 0, 2.0, -90, 2.2, 1.9, 'LabWhite', seed=74)
        table(k, 0.8, 0, -1.6, 90, 2.4, 0.8, color='LabWhite', loot=-0.5)
        monitor(k, g, 0.85, 0.86, -1.0, -90, True)
        skeleton(k, -0.2, -2.6, 20, 'deitado', 'LabWhite', 0, 33)
        sala(k, 0, 0, 2.0, 6, 0, 4)
        luz(k, g, 0, 2.38, 0, 'Flash', 7, 1.6, 0.75, 7)
    gx, gz = 17.0, -8.6
    with m.stand(gx, gz, -72, 0.1):
        m.box((0, 0.5, 0), (3.0, 1.0, 4.4), 'MechaYellow', bevel=0.12, solid=True)
        for s in (-1, 1):
            m.box((s * 1.5, 0.45, 0), (0.7, 0.9, 4.8), 'Rubber', bevel=0.24, solid=True)
            for i in range(9): m.box((s * 1.5, 0.9, -2.0 + i * 0.5), (0.74, 0.06, 0.14), 'MetalDark')
        m.box((-0.7, 1.9, 0.8), (1.3, 1.8, 1.5), 'MechaYellow', bevel=0.1, solid=True)
        m.box((-0.7, 2.1, 1.56), (1.1, 1.1, 0.04), 'CharLens', bevel=0.02)
        m.box((-1.36, 2.1, 0.9), (0.04, 1.0, 1.0), 'CharLens', bevel=0.02)
        m.box((0.6, 1.5, -1.2), (1.6, 1.1, 1.8), 'MetalPlateDark', bevel=0.08, solid=True)
        for s in (-0.42, 0.42):
            m.tube((0.7 + s, 1.4, 0.8), (0.7 + s * 0.4, 10.4, 7.6), 0.09, 0.07, 5, 'MechaYellow')
            m.tube((0.7 + s, 2.1, 0.4), (0.7 + s * 0.4, 10.8, 7.2), 0.07, 0.06, 5, 'MechaYellow')
        for i in range(12):
            t0, t1 = i / 12, (i + 1) / 12
            for s in (-0.42, 0.42):
                a, b = Vector((0.7 + s, 1.4, 0.8)).lerp(Vector((0.7 + s * 0.4, 10.4, 7.6)), t0), Vector((0.7 + s, 2.1, 0.4)).lerp(Vector((0.7 + s * 0.4, 10.8, 7.2)), t1)
                m.tube(a, b, 0.035, None, 4, 'MechaYellow', smooth=False)
        m.tube((0.7, 10.5, 7.5), (0.7, 3.0, 7.5), 0.025, None, 5, 'MetalDark')
        m.path([(0.7, 3.0, 7.5), (0.7, 2.7, 7.5), (0.9, 2.45, 7.5), (0.7, 2.25, 7.5), (0.55, 2.4, 7.5)], 0.07, 6, 'MetalLight')
    mast(k, g, -6.4, 9.2, 140, 6.2)
    spot('luz', -6.0, 5.8, 8.8, 70, (15, 2.4, 2.0), 'Flash')
    mast(k, g, 8.6, 9.8, 215, 6.2, 8, False)
    generator(k, -9.4, 3.4, 60)
    cable(k, [(-9.0, 0.4, 4.0), (-7.6, 0.05, 6.6), (-6.4, 0.3, 9.0)], 0.03)
    for i in range(9):
        a = math.radians(-70 + i * 36 + (14 if i > 4 else 0))
        x, z = 1.0 + math.sin(a) * 13.2, -0.4 + math.cos(a) * 12.2
        if z < -7.2 or abs(x - 1.0) < 2.4 and z > 0: continue
        with k.stand(x, z, math.degrees(a), 0.05): k.box((0, 0.5, 0), (1.9, 0.12, 0.05), 'Hazard', bevel=0.01), [k.box((s * 0.8, 0.45, 0), (0.08, 0.9, 0.3), 'MetalDark', bevel=0.01) for s in (-1, 1)]
    paletes(k, 6.0, 14.6, 12, 0.0, 3)
    caixote(k, 6.0, 14.6, 20, 0.45, 0.9)
    caixote(k, 7.6, 13.6, 40, 0.0, 1.0)
    empilhadeira(k, 9.8, 15.4, 220)
    carcaca(k, -3.4, 17.0, 118, 'jipe', 'HazmatSuit', seed=51)
    for i, (x, z) in enumerate(((13.0, 9.0), (13.7, 8.4), (13.2, 7.8), (-9.0, -7.4), (-9.8, -6.8))): barrel(k, x, z, i * 47, 'Hazard', i == 2)
    for x, z, a, c, s in ((-5.6, 13.4, 30, 'HazmatSuit', 1), (4.0, 17.8, 140, 'ClothOlive', 2)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    for i in range(7): capim(k, (-19, 18, 12, -11, 19, -18, 2)[i], (12, 13, -14, -14, -6, -10, 20)[i], 6, i)
    for x, z in ((-7, 12), (11, 12), (-10, -3), (12, -13), (4, 15)): toca(k, x, z)
    toca(k, 0, -2, F)
    toca(k, 3, -4, F)
    toca(k, 1, -12.6, F)
    spot('marca', 1, 0, -1, 0, (19, 1, 19), 'BasaltDark')
    for x, z, yaw, c in ((-15.4, -1, 8, 'LabWhite'), (-14.6, 7.6, -6, 'HazmatSuit'), (15.6, 2.2, -10, 'LabWhite')): spot('marca', x, 0, z, yaw, (2.6, 0, 6.6), c)
    assa(k, v, g, m)
    fecha('ilha_d_pesquisa', 'Escavação Proibida', 3)
    return [('geral', (20, 17, 27), (0, -1, -1), 22), ('frente', (1.0, 2.0, 21), (1, -0.4, -6), 18), ('fundo', (1.0, -2.4, 4.0), (1, -2.4, -12), 16, (1, -1.6, -5), (1, -1.6, -13)), ('nucleo', (3.6, -2.6, -10.6), (-0.6, -3.0, -17), 15, (1, -1.6, -13.4)), ('lab', (-14.6, 1.9, 1.8), (-15.8, 1.2, -3.4), 15, (-15.4, 2.2, 0))]


def torre():
    p = comeca('ilha')
    k, v, g, m = Kit('malha;radio'), Kit('vidro;radio'), Kit('brilho;radio'), Kit('malha;marco')
    x0, x1, z0, z1, y, h = -14.0, -3.0, -8.0, 1.0, 0.25, 3.0
    F = -3.6
    cova(-13.8, 1.8, -17.0, -5.0, F, folga=3.0)
    capa('bunker', -13.8, 1.8, -17.0, -5.0, [(-12.45, -6.55, -7.8, -6.4)], margem=(7.0, 7.0, 5.6, 7.0))
    buraco_escada = (-12.45, -6.55, -7.8, -6.4)
    laje(k, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, y, 0.55, 'FloorTile', [buraco_escada], lado='ConcreteDark')
    casa(k, v, x0, x1, z0, z1, h, y, 0.26, frente=[(5.15, 1.3, 0, 2.2, 'porta'), (8.8, 1.8, 0.95, 2.1, 'tabua')], esq=[(6.4, 1.6, 0.95, 2.1, 'janela')], dir_=[(4.6, 1.8, 0.95, 2.1, 'janela')], fora='Concrete', dentro='PlasterMint', barra=('LabTeal', 1.0, 'ConcreteDark'), moldura='MetalPlateDark', ruinas={'dir': lambda t: 9 if t < 0.55 else 1.6 + 0.5 * math.sin(t * 25)})
    laje(k, x0 - 0.35, x1 + 0.35, z0 - 0.35, z1 + 0.35, y + h + 0.24, 0.24, 'ConcreteDark', [(-5.6, -2.5, -8.4, -3.0)], teto='PlasterWhite')
    parapeito(k, x0 - 0.2, x1 + 0.2, z0 - 0.2, z1 + 0.2, y + h + 0.24, 0.5, 'Concrete', 0.2, vaos=('dir', 'esq'))
    escada_ate(k, x0 - 0.35, -3.2, 90, 0, y + h + 0.24, 1.15, 'MetalPlate', 'MetalPlateDark')
    parede(k, (-8.0, -6.2), (-8.0, z1), h, 0.14, [(3.6, 1.15, 0, 2.15, 'porta')], y, 'PlasterMint', 'PlasterMint', barra=('LabTeal', 1.0, 'LabTeal'), pontas=(0, -0.12))
    grade(k, (-12.4, -6.35), (-6.5, -6.35), y, 0.95, 'Hazard')
    grade(k, (-6.5, -7.8), (-6.5, -6.35), y, 0.95, 'Hazard')
    escada_ate(k, -12.45, -7.1, -90, F, y, 1.3, 'ConcreteDark', 'Concrete', (False, False), cheia=True)
    console(k, g, -11.6, y, 0.35, 180, 3.0, 31, 'LabTeal', True, 0.6)
    chair(k, -11.6, y, -0.9, 10)
    shelf(k, -13.6, y, -3.4, 90, 2.2, 2.0, seed=33)
    table(k, -9.4, y, -4.4, 90, 1.6, 0.7, color='WoodLight', loot=0.0)
    sala(k, -11.0, -2.6, 5.0, 6.0, y, 4, 'Office')
    table(k, -5.4, y, 0.2, 0, 2.2, 0.8, color='WoodLight', loot=0.4)
    chair(k, -5.4, y, -0.9, 0)
    armario(k, -7.6, -4.8, 90, y, 1.4, 2.0, 0.5, 'MetalPlate', 'MetalPlateDark')
    caixa(k, -7.2, 0.2, 90, y)
    sala(k, -5.6, -2.0, 4.0, 5.0, y, 3, 'Office')
    luz(k, g, -11.0, y + h - 0.04, -2.6, 'Flash', 8, 1.5, 0.3)
    luz(k, g, -6.4, y + h - 0.04, -1.4, 'Flash', 7, 1.4, 0.74, 7)
    caixa(k, -12.4, 0.0, 180, y + h + 0.24)
    for i, (x, z) in enumerate(((-10.6, -5.2), (-8.6, -1.4))):
        with k.frame(x, y + h + 0.24, z, 200 + i * 40):
            k.tube((0, 0, 0), (0, 1.1, 0), 0.06, None, 7, 'MetalPlateDark', solid=True)
            with k.frame(0, 1.2, 0.1, 0, -36):
                r = 0.95
                k.rings([[(math.cos(math.tau * s / 16) * q, math.sin(math.tau * s / 16) * q, zz) for s in range(16)] for q, zz in ((0.05, 0.0), (r * 0.6, 0.12), (r, 0.36), (r, 0.42), (r * 0.6, 0.18), (0.05, 0.05))], 'EyeWhite', (True, True), True)
                k.tube((0, 0, 0.05), (0, 0, 0.7), 0.025, None, 5, 'MetalDark')
                k.blob((0, 0, 0.72), 0.07, 'HullRed', 0)
    T = F + 2.9
    laje(k, -14.0, 2.0, -17.2, -4.8, F, 0.3, 'Concrete')
    laje(k, -14.0, 2.0, -17.2, -4.8, -0.02, 0.66, 'ConcreteDark', [(-12.45, -6.55, -7.95, -6.25)], teto='Concrete')
    M = T - F
    faixa = ('PaintGreen', 1.1, 'PaintGreen')
    for a, b, hh in (((-13.8, -5.0), (1.8, -5.0), M), ((1.8, -5.0), (1.8, -17.0), M), ((1.8, -17.0), (-13.8, -17.0), M), ((-13.8, -17.0), (-13.8, -5.0), -0.05 - F)): parede(k, a, b, hh, 0.3, (), F, 'Concrete', 'Concrete', barra=faixa)
    for z, a, b in ((-6.1, -13.7, -6.55), (-8.1, -13.7, -6.55)): parede(k, (b, z), (a, z), -0.05 - F, 0.24, (), F, 'Concrete', 'Concrete')
    parede(k, (1.7, -9.0), (-13.7, -9.0), M, 0.2, [(3.0, 1.2, 0, 2.2, 'vao'), (8.0, 1.2, 0, 2.2, 'vao')], F, 'Concrete', 'Concrete', barra=faixa)
    for x in (-3.2, -8.8): parede(k, (x, -9.1), (x, -16.9), M, 0.2, [(5.4, 1.15, 0, 2.2, 'vao')], F, 'Concrete', 'Concrete', barra=faixa)
    for i in range(3):
        cama(k, 1.0, -10.4 - i * 2.4, 0, F, 'ClothOlive') if i < 2 else None
    cama(k, -2.5, -16.0, 0, F, 'ClothOlive')
    locker_row(k, 0.6, F, -16.6, 0, 3, 'ClothOlive', True, 44)
    caixa(k, -1.2, -16.2, 0, F)
    sala(k, -0.7, -13.0, 4.4, 7.0, F, 4, 'Military')
    console(k, g, -6.0, F, -16.4, 0, 4.4, 45, 'LabTeal', True, 0.85)
    for x in (-7.0, -5.0): chair(k, x, F, -15.2, 180)
    skeleton(k, -6.0, -14.4, 200, 'deitado', 'ClothOlive', F, 46)
    table(k, -8.2, F, -11.6, 90, 1.8, 0.7, color='MetalPlate', loot=0.2)
    k.box((-8.67, F + 1.6, -12.4), (0.04, 1.2, 1.8), 'Paper')
    for i in range(5): k.box((-8.645, F + 1.3 + 0.12 * i, -12.9 + 0.23 * i), (0.012, 0.07, 0.07), 'HullRed')
    sala(k, -6.0, -13.0, 5.0, 7.0, F, 5, 'Military')
    for i in range(3): shelf(k, -13.3, F, -10.4 - i * 2.3, 90, 2.0, 2.0, 'MetalPlate', seed=48 + i)
    for i in range(3): caixote(k, -9.6, -11.9 + i * 1.05, i * 9, F, 0.85, 'ClothOlive')
    caixa(k, -11.4, -16.3, 0, F)
    sala(k, -11.2, -13.0, 4.0, 7.0, F, 5, 'Military')
    with k.frame(0.4, F, -7.0, -90):
        k.box((0, 0.55, 0), (1.9, 1.0, 0.95), 'MechaGray', bevel=0.06, solid=True)
        for i in range(6): k.box((-0.6 + i * 0.16, 0.6, 0.48), (0.07, 0.5, 0.02), 'Black')
        k.tube((0.7, 1.0, 0), (0.7, 2.6, 0), 0.08, None, 8, 'Rust')
    luz(k, g, -4.0, T - 0.04, -7.0, 'Red', 8, 2.0, 0.6, 3)
    luz(k, g, -0.7, T - 0.04, -13.0, 'Flash', 8, 1.6, 0.76, 8)
    luz(k, g, -6.0, T - 0.04, -13.0, 'Flash', 9, 1.8, 0.2)
    luz(k, g, -11.4, T - 0.04, -13.0, 'Flash', 8, 1.5, 0.4, 4)
    spot('sombra', -6.0, F + 1.4, -11.0, 0, (15.8, 3.6, 12.2))
    toca(k, -3.0, -7.0, F)
    toca(k, -6.0, -11.0, F)
    bx, bz = 6.0, 5.0
    m.box((bx, 0.35, bz), (3.4, 0.9, 3.4), 'ConcreteDark', bevel=0.08, solid=True)

    def treli(a, b, w0, w1, bays, up=Vector((0, 1, 0)), quebra=0.0):
        a, b = Vector(a), Vector(b)
        d = (b - a).normalized()
        s = d.cross(up if abs(d.dot(up)) < 0.9 else Vector((1, 0, 0))).normalized()
        t = d.cross(s)
        ring = lambda q, w: [a.lerp(b, q) + (s * i + t * j) * w for i, j in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        for i in range(bays):
            q0, q1 = i / bays, (i + 1) / bays
            r0, r1 = ring(q0, w0 + (w1 - w0) * q0), ring(q1, w0 + (w1 - w0) * q1)
            c = 'HullRed' if i % 4 < 2 else 'Airliner'
            for j in range(4):
                m.tube(r0[j], r1[j], 0.065, None, 5, c, smooth=False)
                m.tube(r0[j], r1[(j + 1) % 4], 0.032, None, 4, c, smooth=False)
                m.tube(r1[j], r1[(j + 1) % 4], 0.032, None, 4, c, smooth=False)
    treli((bx, 0.6, bz), (bx, 11.4, bz), 0.95, 0.72, 9)
    treli((bx - 0.2, 11.2, bz - 0.2), (bx - 3.2, 9.0, bz - 4.0), 0.72, 0.6, 4)
    treli((2.6, 0.42, -1.4), (-11.6, 4.15, -9.4), 0.52, 0.36, 11)
    m.solid(Matrix(), [(bx + sx * 0.95, yy, bz + sz * 0.95) for sx in (-1, 1) for yy in (0, 11) for sz in (-1, 1)])
    acende(m, g, lambda q: q.blob((bx, 11.7, bz), 0.2, 'Red', 1))
    spot('luz', bx, 11.6, bz, 30, (10, 2.4, 1.2), 'Red')
    for a in (30, 150, 270):
        ex, ez = bx + math.sin(math.radians(a)) * 11.0, bz + math.cos(math.radians(a)) * 11.0
        if math.hypot(ex, ez) > 21: ex, ez = bx + math.sin(math.radians(a)) * 9.0, bz + math.cos(math.radians(a)) * 9.0
        m.tube((bx, 8.6, bz), (ex, 0.3, ez), 0.025, None, 4, 'MetalDark', smooth=False)
        m.box((ex, 0.2, ez), (0.7, 0.6, 0.7), 'ConcreteDark', bevel=0.04, solid=True)
    with k.frame(13.2, 0, -7.0, -20):
        laje(k, -2.6, 2.6, -2.2, 2.2, 0.16, 0.4, 'Concrete', lado='ConcreteDark')
        casa(k, v, -2.4, 2.4, -2.0, 2.0, 2.6, 0.16, 0.2, frente=[(2.4, 1.4, 0, 2.15, 'vao')], esq=[(2.0, 1.4, 1.1, 2.0, 'grade')], fora='Concrete', dentro='ConcreteDark')
        laje(k, -2.7, 2.7, -2.3, 2.5, 2.96, 0.2, 'ConcreteDark')
        k.box((-1.0, 0.75, -1.0), (1.8, 1.1, 1.0), 'MechaYellow', bevel=0.06, solid=True)
        k.tube((-1.5, 1.3, -1.0), (-1.5, 3.4, -1.0), 0.08, None, 8, 'Rust')
        for i in range(3): barrel(k, 1.0 + 0.62 * (i % 2), -1.4 + 0.6 * (i // 2), i * 40, 'HullRed', y=0.16)
        caixa(k, 1.6, 0.9, -90, 0.16)
        sala(k, 0, 0.4, 4.2, 2.6, 0.16, 3, 'Garage')
        luz(k, g, 0, 2.7, 0.4, 'Flash', 6, 1.4, 0.6, 5)
    fence(k, (-19.6, 6.0), (-10.0, 14.6), 0.2, 11)
    fence(k, (-8.2, 15.4), (-3.4, 16.6), 0.1, 12)
    fence(k, (3.4, 16.6), (12.0, 14.8), 0.25, 13)
    fence(k, (13.6, 13.6), (19.6, 5.0), 0.3, 14)
    with k.stand(-2.4, 9.4, 200, 0.0, r=0.8): pass
    carcaca(k, -8.4, 8.4, 64, 'caminhao', 'ClothOlive', seed=61, falta=((1, 1),))
    carcaca(k, 12.8, 6.8, 150, 'jipe', 'ClothOlive', seed=62)
    sandbags(k, (-1.6, 12.4), (-5.0, 11.4), 4)
    sandbags(k, (1.8, 12.4), (4.8, 11.6), 4)
    for i, (x, z) in enumerate(((16.8, -3.0), (17.4, -2.4), (16.4, -2.2), (-16.6, 3.6))): barrel(k, x, z, i * 47, ('ClothOlive', 'Rust')[i % 2], i == 2)
    for x, z, a, c, s in ((0.4, 8.0, 30, 'ClothOlive', 1), (8.8, 0.6, 140, 'ClothOlive', 2), (-16.4, -9.0, 100, 'HazmatSuit', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s, helmet='ClothOlive' if s < 3 else None)
    dead_tree(k, 17.8, -13.0, 7.4, 7, 100, 'AshBark', 111)
    dead_tree(k, -19.6, -2.6, 7.0, 8, 280, 'BarkGray', 112)
    dead_tree(k, 7.6, -17.0, 7.8, 5, 60, 'AshBark', 113)
    for i in range(8): capim(k, (-18, 18, 10, -13, 19, -6, 6, 1)[i], (11, 9, -13, 5, 1, 19, 12, 3)[i], 6, i)
    for x, z in ((0, 5), (-12, 11), (10, 11), (9, -5), (5, -11), (-17, -4)): toca(k, x, z)
    spot('marca', -8.5, 0, -3.5, 0, (11, 0, 9), 'Concrete')
    spot('marca', 13.2, 0, -7, -20, (4.8, 0, 4), 'Concrete')
    spot('marca', bx, 0, bz, 0, (3, 0, 3), 'HullRed')
    assa(k, v, g, m)
    fecha('ilha_d_torre', 'Estação de Rádio', 2)
    return [('geral', (21, 15, 24), (-1, 2, -2), 24), ('frente', (2.0, 2.0, 21), (-2, 3.4, -3), 20), ('controle', (-8.6, 2.0, -5.6), (-12, 1.4, 0.4), 15, (-11, 2.9, -2.6)), ('bunker', (-3.8, -2.0, -9.6), (-7.6, -2.6, -16.6), 15, (-6, -1.2, -13)), ('corredor', (-7.6, -2.0, -6.4), (1.4, -2.4, -8.0), 16, (-3, -1.0, -7)), ('escada', (-8.0, 1.7, -5.4), (-12.6, -1.6, -7.2), 16, (-10, 2.4, -4))]
