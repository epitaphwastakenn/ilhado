from ZONAS_comum import *


def boneco(k, x, y, z, yaw=0, pose='pe', cloth='ClothRed', legs='ClothNavy', burnt=False, scale=1.0, lie=False):
    pele = 'Soot' if burnt else 'PlasterPeach'
    roupa, calca = ('Soot', 'Black') if burnt else (cloth, legs)
    with k.frame(x, y + (0.18 if lie else 0), z, yaw, 90 if lie else 0, 0, scale):
        sentado = pose == 'sentado'
        q = 0.42 if sentado else 0.86
        for s in (-1, 1):
            if sentado:
                k.path([(s * 0.1, q, 0), (s * 0.12, q + 0.02, 0.42), (s * 0.12, 0.05, 0.46)], [0.085, 0.075, 0.05], 7, calca)
                k.box((s * 0.12, 0.05, 0.54), (0.09, 0.07, 0.22), 'Black', bevel=0.02)
            else:
                k.path([(s * 0.1, q, 0), (s * 0.11, 0.45, 0.02), (s * 0.11, 0.06, 0)], [0.09, 0.07, 0.05], 7, calca)
                k.box((s * 0.11, 0.04, 0.06), (0.09, 0.08, 0.24), 'Black', bevel=0.02)
            k.path([(s * 0.21, q + 0.5, 0), (s * 0.27, q + 0.24, 0.04), (s * 0.24, q + 0.02 + (0.12 if sentado else 0), 0.12 + (0.2 if sentado else 0))], [0.06, 0.048, 0.036], 6, roupa)
            k.blob((s * 0.24, q + 0.0 + (0.12 if sentado else 0), 0.13 + (0.2 if sentado else 0)), 0.05, pele, 0)
        k.rings([[(math.cos(math.tau * i / 10) * w, q + h, math.sin(math.tau * i / 10) * d) for i in range(10)] for h, w, d in ((-0.06, 0.15, 0.11), (0.1, 0.16, 0.11), (0.3, 0.17, 0.12), (0.5, 0.21, 0.12), (0.58, 0.1, 0.08))], roupa, smooth=True)
        k.tube((0, q + 0.55, 0), (0, q + 0.7, 0), 0.05, None, 8, pele)
        k.blob((0, q + 0.8, 0.01), (0.1, 0.14, 0.12), pele, 1, 0, 1, True)


def casinha(k, v, g, x, z, yaw, w, d, cor, dentro, telha, dois=False, estrago=0.0, seed=1, movel='sala'):
    y, h = 0.25, 2.8
    with k.frame(x, 0, z, yaw):
        x0, x1, z0, z1 = -w / 2, w / 2, -d / 2, d / 2
        laje(k, x0 - 0.2, x1 + 0.2, z0 - 0.2, z1 + 0.2, y, 0.45, 'PlankLight', lado='ConcreteDark')
        rn = (lambda t: 9 if t < 1 - estrago else 0.7 + 0.5 * math.sin(t * 31)) if estrago else None
        casa(k, v, x0, x1, z0, z1, h, y, 0.22, frente=[(w * 0.24, 1.5, 0.9, 2.1, 'janela'), (w * 0.56, 1.2, 0, 2.15, 'porta'), (w * 0.84, 1.2, 0.9, 2.1, 'janela')], tras=[(w * 0.3, 1.5, 1.0, 2.1, 'janela'), (w * 0.72, 1.1, 0, 2.15, 'vao')], esq=[(d * 0.5, 1.4, 0.9, 2.1, 'janela')], dir_=[(d * 0.5, 1.4, 0.9, 2.1, 'janela')], fora=cor, dentro=dentro, barra=(dentro, 0.4, 'EyeWhite'), moldura='EyeWhite', ruinas={'dir': rn} if rn else {})
        topo = y + h
        if dois:
            y2 = y + h + 0.22
            furo = (x1 - 1.45, x1 - 0.15, z0 + 1.2, z0 + 5.6)
            laje(k, x0 - 0.11, x1 + 0.11, z0 - 0.11, z1 + 0.11, y2, 0.22, 'PlankLight', [furo], teto='PlasterWhite', lado='EyeWhite')
            escada_ate(k, x1 - 0.8, z0 + 5.6, 0, y, y2, 1.2, 'WoodLight', 'EyeWhite', (True, False))
            grade(k, (furo[0], furo[2]), (furo[0], furo[3]), y2, 0.95, 'EyeWhite')
            grade(k, (furo[0], furo[2]), (furo[1], furo[2]), y2, 0.95, 'EyeWhite')
            casa(k, v, x0, x1, z0, z1, 2.6, y2, 0.22, frente=[(w * 0.24, 1.4, 0.9, 2.0, 'janela'), (w * 0.76, 1.4, 0.9, 2.0, 'janela')], tras=[(w * 0.7, 1.4, 0.9, 2.0, 'janela')], esq=[(d * 0.27, 1.4, 0.9, 2.0, 'janela')], fora=cor, dentro='PlasterPink', barra=('PlasterPink', 0.4, cor), moldura='EyeWhite', ruinas={'dir': lambda t: 9 if t < 0.5 else 1.0 + 0.6 * math.sin(t * 27)})
            parede(k, (x0, 0.2), (furo[0] - 0.05, 0.2), 2.6, 0.14, [(w * 0.5, 1.1, 0, 2.1, 'vao')], y2, 'PlasterPink', 'PlasterSky', pontas=(-0.11, 0))
            cama(k, x0 + 1.4, z1 - 1.3, 180, y2, 'ClothRed')
            armario(k, x1 - 0.9, z1 - 0.5, 180, y2, 1.3, 2.0, 0.5)
            cama(k, x0 + 1.0, z0 + 1.3, 0, y2, 'ClothBlue')
            boneco(k, x0 + 1.4, y2 + 0.42, z1 - 0.6, 180, 'pe', 'PlasterSky', 'PlasterSky', lie=True, scale=0.9)
            boneco(k, x0 + 2.4, y2, z0 + 1.4, 60, 'pe', 'BlossomYellow', 'ClothRed', scale=0.62)
            caixa(k, x1 - 2.0, z1 - 0.8, 200, y2)
            sala(k, 0, z1 / 2, w - 1, d / 2 - 0.6, y2, 3, 'Bedroom')
            sala(k, -0.6, z0 / 2, w - 2, d / 2 - 0.6, y2, 3, 'Bedroom')
            luz(k, g, -0.4, y2 + 2.2, 1.8, 'Flash', 6, 1.3, 0.5, 4, 'bulbo')
            topo = y2 + 2.6
        telhado(k, x0, x1, z0, z1, topo, 1.9, telha, 0.5, 'x', cor, falhas=((1, 2, 5, 0.3, 1),) if estrago else (), seed=seed, forro='PlankLight')
        if movel == 'sala':
            sofa(k, x0 + 1.5, z1 - 0.7, 180, y, ('ClothGreen', 'ClothRed', 'ClothBlue')[seed % 3], 2.0)
            boneco(k, x0 + 1.1, y, z1 - 0.72, 180, 'sentado', 'ClothBrown', 'ClothGray')
            boneco(k, x0 + 1.9, y, z1 - 0.72, 180, 'sentado', 'BlossomPink', 'ClothWhite')
            with k.frame(x0 + 1.5, y, 0.4, 0):
                k.box((0, 0.3, 0), (1.0, 0.5, 0.45), 'WoodDark', bevel=0.02, solid=True)
                monitor(k, g, 0, 0.55, 0, 0, True, 'WoodDark', 'PlasterSky')
        else:
            table(k, x0 + 1.8, y, z1 - 1.8, 0, 1.6, 0.95, color='WoodLight', loot=0.0)
            for q, (cx, cz, a) in enumerate(((0.75, 1.8, 90), (2.85, 1.8, 270))):
                chair(k, x0 + cx, y, z1 - cz, a, 'ClothRed')
                boneco(k, x0 + cx, y + 0.04, z1 - cz, a, 'sentado', ('ClothNavy', 'ClothYellow')[q], 'ClothBrown', scale=1.0 if q == 0 else 0.8)
        pia(k, x0 + 1.4, z0 + 0.45, 0, y, 2.0, 'PlasterMint', 'Marble')
        fogao(k, x0 + 2.9, z0 + 0.45, 0, y)
        geladeira(k, x0 + 0.5, z0 + 1.6, 90, y, 'PlasterMint')
        sala(k, -0.6, 0, w - 1.8, d - 0.8, y, 5, 'Living' if movel == 'sala' else 'Kitchen')
        luz(k, g, -0.6, y + 2.3, 0.2, 'Flash', 6, 1.3, (0.3, 0.72)[seed % 2], 5, 'bulbo')
        caixa(k, x1 - 0.7, 0.4 if not dois else z1 - 0.7, 250, y)


def vila():
    p = comeca('deserto')
    k, v, g, m = Kit('malha;vila'), Kit('vidro;vila'), Kit('brilho;vila'), Kit('malha;marco')
    casinha(k, v, g, -12.6, 2.6, 90, 8.0, 7.0, 'PlasterMint', 'PlasterCream', 'RoofTile', seed=2, movel='sala')
    casinha(k, v, g, 12.4, 3.4, -90, 8.0, 7.0, 'PlasterPeach', 'PlasterSky', 'RoofBlue', estrago=0.3, seed=3, movel='mesa')
    casinha(k, v, g, 0.4, -12.6, 0, 9.0, 8.4, 'PlasterCream', 'PlasterMint', 'RoofGreen', dois=True, seed=5, movel='mesa')
    with k.frame(-13.4, 0, -12.0, 30):
        laje(k, -2.8, 2.8, -2.4, 2.4, 0.2, 0.4, 'FloorTile')
        casa(k, v, -2.6, 2.6, -2.2, 2.2, 2.8, 0.2, 0.2, frente=[(1.6, 2.0, 0.7, 2.3, 'janela'), (4.0, 1.2, 0, 2.2, 'vao')], fora='EyeWhite', dentro='PlasterSky', barra=('HullRed', 0.7, 'HullRed'))
        laje(k, -2.9, 2.9, -2.5, 3.2, 3.22, 0.2, 'HullRed', teto='PlasterWhite')
        letreiro(k, 'MERCADO', 0, 3.3, 3.1, 0, 0.5, 'HullRed', 'EyeWhite')
        shelf(k, -2.2, 0.2, -0.4, 90, 2.4, 1.9, 'MetalPlate', seed=6)
        shelf(k, 0.4, 0.2, -1.8, 0, 2.4, 1.9, 'MetalPlate', seed=7)
        boneco(k, 1.9, 0.2, -1.2, -20, 'pe', 'ClothWhite', 'ClothBrown')
        caixa(k, 2.0, 0.2, -90, 0.2)
        sala(k, 0, 0, 4, 3.4, 0.2, 5, 'Market')
        luz(k, g, 0, 2.95, 0, 'Flash', 6, 1.4, 0.72, 6)
    with m.stand(14.4, -13.0, 0, 0.0):
        for sx in (-1, 1):
            for sz in (-1, 1): m.tube((sx * 1.7, -0.3, sz * 1.7), (sx * 1.2, 7.4, sz * 1.2), 0.12, None, 6, 'MetalPlateDark', solid=True)
        for q in range(3):
            y0, y1 = q * 2.4, q * 2.4 + 2.4
            w0, w1 = 1.7 - 0.5 * y0 / 7.4, 1.7 - 0.5 * y1 / 7.4
            for s in (-1, 1):
                m.tube((-w0, y0, s * w0), (w1, y1, s * w1), 0.05, None, 5, 'MetalPlateDark')
                m.tube((s * w0, y0, w0), (s * w1, y1, -w1), 0.05, None, 5, 'MetalPlateDark')
        n = 18
        aro = lambda yy, r: [(math.cos(math.tau * i / n) * r, yy, math.sin(math.tau * i / n) * r) for i in range(n)]
        m.rings([aro(7.0, 0.3), aro(7.6, 1.9), aro(8.0, 2.2), aro(10.6, 2.2), aro(11.8, 0.6), aro(12.0, 0.05)], lambda i, s: 'EyeWhite' if i != 2 else ('HullRed' if (s // 3) % 2 else 'EyeWhite'), smooth=True)
        m.tube((0, -0.2, 0), (0, 7.1, 0), 0.16, None, 8, 'MetalPlate')
        m.solid(m.m, [(sx * 2.1, yy, sz * 2.1) for sx in (-1, 1) for yy in (7.2, 11) for sz in (-1, 1)])
    carcaca(k, -5.4, 9.6, 8, 'carro', 'PlasterSky', seed=151)
    carcaca(k, 5.0, 8.0, 184, 'picape', 'PlasterOchre', True, seed=152, falta=((0, 1),))
    carcaca(k, 3.6, -3.2, 96, 'carro', 'BlossomPink', True, tomba=180, seed=153)
    for i, (x, z, a, c, l, b, s, d) in enumerate(((-3.4, 4.6, 150, 'ClothRed', 'ClothNavy', False, 1, False), (-2.6, 4.9, 170, 'BlossomYellow', 'ClothWhite', False, 0.62, False), (3.0, 3.4, 220, 'ClothGreen', 'ClothBrown', True, 1, False), (0.6, 11.4, 180, 'ClothOlive', 'ClothOlive', False, 1, False), (-7.6, -5.0, 40, 'ClothNavy', 'ClothGray', True, 1, True), (7.4, -6.2, 300, 'ClothWhite', 'ClothBlue', True, 1, False), (-1.6, 14.8, 200, 'ClothYellow', 'ClothGray', True, 1, True), (7.8, 12.8, 230, 'ClothPink', 'ClothRed', False, 0.62, False))): boneco(k, x, 0.0, z, a, 'pe', c, l, b, s, d)
    for i in range(12):
        a = -1.5 + i * 0.27
        for s in (-1, 1):
            z = 7.0 - i * 1.0
            if s > 0 and 2 < i < 6: continue
            k.box((s * 8.2, 0.42, 11.0 - i * 0.0 - i * 0.9), (0.06, 0.84, 0.14), 'EyeWhite', bevel=0.01) if i < 6 else None
        if i == 5:
            for s in (-1, 1): k.box((s * 8.2, 0.6, 8.75), (0.04, 0.08, 5.0), 'EyeWhite')
    for x, z in ((-7.6, 13.0), (7.0, 16.0)): poste(k, g, x, z, 180 if x > 0 else 0, aceso=x < 0, lean=0 if x < 0 else 9)
    for i in range(3):
        with k.stand((-4.6, 5.6, 9.8)[i], (0.6, 0.8, -8.0)[i], (30, 200, 90)[i], 0.0):
            k.tube((0, 0, 0), (0, 0.95, 0), 0.05, None, 6, 'WoodDark')
            k.box((0, 1.1, 0), (0.24, 0.26, 0.46), ('HullRed', 'ClothBlue', 'EyeWhite')[i], bevel=0.05)
    with k.stand(0.6, 17.6, 0, 0.0):
        for s in (-1, 1): k.box((s * 2.1, 1.5, 0), (0.16, 3.0, 0.16), 'WoodDark', solid=True)
        k.box((0, 2.5, 0), (4.8, 1.2, 0.1), 'EyeWhite', bevel=0.02)
        letreiro(k, 'VILA MODELO', 0, 2.3, 0.06, 0, 0.42, 'ClothNavy')
    for i, (x, z, hh) in enumerate(((-17.4, 11.6, 4.8), (17.6, 12.0, 5.2), (-19.0, -5.2, 4.6), (7.6, -18.0, 5.0), (19.0, -4.6, 4.6))): dead_tree(k, x, z, hh, 24, math.degrees(math.atan2(x, z)), 'Soot', 160 + i, 5)
    for i in range(8): capim(k, (-9, 9, 3, -5, 18, -18, 6, -8)[i], (15, 17, -19, -18, 6, 6, -6, -8)[i], 5, i)
    rubble(k, 17.4, 5.0, 2.0, 14, ('PlasterPeach', 'WoodDark', 'RoofBlue'), 31, None, 0.55)
    for x, z in ((0, 4), (-7, -7), (8, -3), (-6, 13), (6, 14), (17, -8)): toca(k, x, z)
    toca(k, 0.4, -12.6, 0.25)
    for x, z, yaw, w, d, c in ((-12.6, 2.6, 90, 8, 7, 'RoofTile'), (12.4, 3.4, -90, 8, 7, 'RoofBlue'), (0.4, -12.6, 0, 9, 8.4, 'RoofGreen'), (-13.4, -12, 30, 5.4, 4.6, 'HullRed')): spot('marca', x, 0, z, yaw, (w, 0, d), c)
    assa(k, v, g, m)
    fecha('deserto_d_vila', 'Vila Modelo', 1)
    return [('geral', (22, 16, 27), (0, 1.5, -3), 23), ('frente', (-1.5, 2.0, 21.6), (0, 2.8, -4), 18), ('sala', (-13.6, 2.0, -0.4), (-13.6, 1.2, 5.6), 15, (-12.6, 2.6, 2.4)), ('cozinha', (2.6, 2.0, -9.6), (-3.0, 1.2, -13.4), 15, (0, 2.6, -12.4)), ('quarto', (2.8, 5.0, -12.0), (-3.4, 4.0, -9.4), 15, (0, 5.4, -10.8))]


def radar():
    p = comeca('deserto')
    k, v, g, m = Kit('malha;radar'), Kit('vidro;radar'), Kit('brilho;radar'), Kit('malha;marco')
    x0, x1, z0, z1, y, h = -7.0, 7.0, -13.0, -2.0, 0.25, 3.4
    laje(k, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, y, 0.5, 'Concrete')
    casa(m, v, x0, x1, z0, z1, h, y, 0.36, frente=[(3.0, 2.0, 1.0, 2.3, 'janela'), (6.8, 1.6, 0, 2.4, 'porta'), (11.0, 2.0, 1.0, 2.3, 'grade')], esq=[(5.4, 1.4, 0, 2.3, 'porta')], dir_=[(5.4, 2.0, 1.0, 2.3, 'janela')], fora='AdobeLight', dentro='PlasterCream', barra=('JumpOrange', 1.0, 'SandstoneDark'), moldura='MetalPlateDark')
    Y2 = y + h + 0.3
    laje(m, x0 - 0.4, x1 + 0.4, z0 - 0.4, z1 + 0.4, Y2, 0.3, 'ConcreteDark', teto='PlasterWhite')
    escada_ate(m, x1 + 0.4, -4.6, -90, 0, Y2, 1.3, 'MetalPlate', 'MetalPlateDark')
    grade(m, (x0 - 0.2, z1 + 0.25), (x1 + 0.2, z1 + 0.25), Y2)
    grade(m, (x0 - 0.2, z0 - 0.25), (x1 + 0.2, z0 - 0.25), Y2)
    grade(m, (x0 - 0.25, z0 - 0.2), (x0 - 0.25, z1 + 0.2), Y2)
    grade(m, (x1 + 0.25, -3.8), (x1 + 0.25, z1 + 0.2), Y2)
    grade(m, (x1 + 0.25, z0 - 0.2), (x1 + 0.25, -5.4), Y2)
    parede(k, (0.8, z0), (0.8, z1), h, 0.18, [(3.0, 1.2, 0, 2.2, 'vao'), (8.6, 1.2, 0, 2.2, 'porta')], y, 'PlasterCream', 'PlasterCream', barra=('JumpOrange', 1.0, 'JumpOrange'), pontas=(-0.18, -0.18))
    console(k, g, -3.4, y, z0 + 0.72, 0, 5.4, 5, 'LabTeal', True, 0.8)
    for x in (-4.6, -2.2): chair(k, x, y, -10.9, 180)
    with k.frame(-4.8, y, -6.6):
        k.tube((0, 0, 0), (0, 0.9, 0), 0.9, 0.75, 16, 'LabTeal', solid=True)
        acende(k, g, lambda q: q.rise([q.face([(math.cos(math.tau * i / 16) * 0.66, 0.91, math.sin(math.tau * i / 16) * 0.66) for i in range(16)], 'ToxicDark')]))
        acende(k, g, lambda q: [q.box((math.cos(i * 2.0) * 0.4, 0.915, math.sin(i * 2.0) * 0.4), (0.06, 0.02, 0.06), 'ToxicGlow') for i in range(4)])
    skeleton(k, -2.0, -8.0, 60, 'deitado', 'LabWhite', y, 7)
    locker_row(k, -6.4, y, -3.4, 90, 4, 'LabTeal', True, 8)
    caixa(k, -6.0, -11.0, 50, y)
    sala(k, -3.1, -7.6, 7, 9.6, y, 6, 'Office')
    for i in range(3):
        k.box((2.0 + i * 1.5, y + 1.1, -12.3), (1.3, 2.2, 0.8), 'MechaGray', bevel=0.02, solid=True)
        acende(k, g, lambda q: [q.box((1.7 + i * 1.5 + 0.2 * j, y + 1.8 - 0.25 * (j % 2), -11.88), (0.07, 0.07, 0.03), ('ToxicGlow', 'Red', 'Hazard')[(i + j) % 3]) for j in range(4)])
    shelf(k, 6.5, y, -9.4, -90, 2.2, 2.2, seed=9)
    cama(k, 5.9, -3.4, 180, y, 'ClothKhaki')
    cama(k, 3.4, -3.4, 180, y, 'ClothOlive')
    table(k, 1.6, y, -6.6, 90, 1.6, 0.7, color='WoodLight', loot=0.0)
    caixa(k, 6.1, -6.6, -90, y)
    sala(k, 3.9, -7.6, 5.4, 9.6, y, 5, 'Military')
    luz(k, g, -3.2, y + h - 0.03, -7.6, 'Flash', 9, 1.7, 0.3)
    luz(k, g, 3.9, y + h - 0.03, -7.4, 'Flash', 8, 1.4, 0.75, 7)
    cx, cz = -1.0, -7.6
    m.tube((cx, Y2, cz), (cx, Y2 + 1.4, cz), 1.9, 1.5, 16, 'Concrete', solid=True)
    m.tube((cx, Y2 + 1.4, cz), (cx, Y2 + 2.2, cz), 1.2, None, 16, 'MetalPlateDark')
    m.box((cx, Y2 + 3.0, cz), (2.4, 1.6, 2.0), 'EyeWhite', bevel=0.14, solid=True)
    with m.frame(cx, Y2 + 4.6, cz, 36, -38, 9):
        n, R_ = 24, 6.0
        perfil = [(0.05, -0.2), (1.6, 0.05), (3.2, 0.7), (4.8, 1.75), (R_, 2.9)]
        frente = [[(math.cos(math.tau * i / n) * r, math.sin(math.tau * i / n) * r, zz) for i in range(n)] for r, zz in perfil]
        fundo = [[(math.cos(math.tau * i / n) * r, math.sin(math.tau * i / n) * r, zz - 0.14) for i in range(n)] for r, zz in perfil]
        falta = {(3, 5), (3, 6), (3, 7), (2, 6), (3, 17)}
        for a, s in ((frente, 1), (fundo, -1)):
            for i in range(4):
                for q in range(n):
                    if (i, q) in falta: continue
                    pts = [a[i][q], a[i][(q + 1) % n], a[i + 1][(q + 1) % n], a[i + 1][q]]
                    m.face(pts[::-1] if s > 0 else pts, 'EyeWhite' if s > 0 else 'MetalPlate', True)
        for q in range(n): m.face([fundo[4][q], fundo[4][(q + 1) % n], frente[4][(q + 1) % n], frente[4][q]], 'HullRed') if (3, q) not in falta else None
        for q in range(0, n, 3): m.path([(fundo[i][q][0], fundo[i][q][1], fundo[i][q][2] - 0.06) for i in range(5)], 0.06, 5, 'MetalPlateDark')
        for q in (2, 10, 18): m.tube(frente[3][q], (0, 0, 4.4), 0.06, None, 5, 'MetalPlateDark')
        m.tube((0, 0, 4.2), (0, 0, 4.9), 0.3, 0.2, 10, 'HullRed')
        m.tube((0, 0, -1.4), (0, 0, 0.0), 0.7, 1.1, 14, 'MetalPlateDark')
    acende(m, g, lambda q: q.blob((cx - 0.8, Y2 + 3.95, cz - 0.6), 0.16, 'Red', 1))
    caixa(k, 5.4, -11.6, -40, Y2)
    sala(k, 4.6, -7.4, 4.0, 9.0, Y2, 3)
    toca(k, 4.6, -4.4, Y2)
    with k.frame(13.4, 0, -9.0, -24):
        laje(k, -2.4, 2.4, -2.0, 2.0, 0.16, 0.35, 'Concrete')
        casa(k, v, -2.2, 2.2, -1.8, 1.8, 2.5, 0.16, 0.18, frente=[(2.2, 1.4, 0, 2.1, 'vao')], fora='Sandstone', dentro='AdobeDark')
        laje(k, -2.5, 2.5, -2.1, 2.2, 2.86, 0.2, 'SandstoneDark')
        k.box((0.4, 0.7, -0.8), (2.4, 1.1, 1.1), 'MechaYellow', bevel=0.06, solid=True)
        k.tube((1.2, 1.2, -0.8), (1.2, 3.3, -0.8), 0.09, None, 8, 'Rust')
        for i in range(2): barrel(k, -1.6, -1.2 + 0.64 * i, i * 40, 'HullRed', y=0.16)
        caixa(k, 1.5, 1.0, -90, 0.16)
        sala(k, 0, 0.6, 3.8, 1.8, 0.16, 2, 'Garage')
    for i, (x, z, r, a) in enumerate(((-13.4, 5.0, 2.2, 30), (12.8, 5.6, 2.2, -40))):
        with m.stand(x, z, a, 0.0):
            m.box((0, 0.25, 0), (2.4, 0.6, 2.4), 'ConcreteDark', bevel=0.04, solid=True)
            m.tube((0, 0.5, 0), (0, 2.0, 0), 0.28, 0.2, 10, 'MetalPlateDark', solid=True)
            with m.frame(0, 2.2, 0.2, 0, -42):
                rs = [(0.05, 0.0), (r * 0.5, 0.18), (r, 0.72)]
                m.rings([[(math.cos(math.tau * q / 18) * a_, math.sin(math.tau * q / 18) * a_, zz) for q in range(18)] for a_, zz in rs + [(r, 0.8), (r * 0.5, 0.26), (0.05, 0.08)]], lambda i, s: 'MetalPlate' if i < 2 else 'EyeWhite', (True, True), True)
                m.tube((0, 0, -0.1), (0, 0, 1.5), 0.05, None, 6, 'MetalPlateDark')
                m.box((0, -0.1, -0.12), (0.5, 0.5, 0.4), 'MetalPlateDark', bevel=0.04)
                m.blob((0, 0, 1.5), 0.16, 'HullRed', 0)
    carcaca(k, -4.6, 7.8, 30, 'caminhao', 'Sandstone', seed=161)
    carcaca(k, 6.4, 10.4, 200, 'jipe', 'ClothKhaki', seed=162, falta=((1, 1),))
    carcaca(k, 4.6, 3.4, 96, 'carro', 'LabWhite', True, seed=163)
    fence(k, (-20.0, 6.0), (-10.0, 14.6), 0.2, 31)
    fence(k, (-8.4, 15.4), (-3.4, 16.6), 0.1, 32)
    fence(k, (3.4, 16.6), (12.0, 14.8), 0.25, 33)
    fence(k, (13.6, 13.6), (20.0, 5.0), 0.3, 34)
    sign(k, -4.4, 18.0, 4, 'placa')
    sign(k, 4.4, 18.0, -4, 'placa')
    poste(k, g, -9.6, 9.0, 120, aceso=True)
    for x, z, a, c, s in ((0.6, 6.0, 30, 'HazmatSuit', 1), (-9.0, 1.0, 140, 'LabWhite', 2), (9.6, 0.4, 220, 'ClothOlive', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    for i, (x, z) in enumerate(((-11.0, -8.0), (-11.7, -7.4), (-10.9, -7.1), (16.4, -4.0))): barrel(k, x, z, i * 47, ('Hazard', 'Rust')[i % 2], i == 1)
    for i in range(9): k.rock((-17, 18, -15, 9, -4, 19, -19, 2, 15)[i], 0.05, (-4, -2, -14, -18, -18, -14, 1, 12, 9)[i], (0.8, 0.6, 1.1, 0.9, 0.7, 1.0, 0.5, 0.4, 0.5)[i], ('RedRock', 'RedRockDark', 'Sandstone')[i % 3], 170 + i)
    for i, (x, z, hh) in enumerate(((-17.4, 11.6, 4.8), (17.6, 0.8, 4.6), (-14.6, -10.0, 5.0))): dead_tree(k, x, z, hh, 26, math.degrees(math.atan2(x, z)), 'Soot', 175 + i, 5)
    for x, z in ((0, 8), (-9, 4), (9, 3), (-12, -4), (11, -14), (0, -17)): toca(k, x, z)
    toca(k, -4, -5, y)
    spot('marca', 0, 0, -7.5, 0, (14, 0, 11), 'Sandstone')
    spot('marca', cx, 0, cz, 0, (9, 1, 9), 'EyeWhite')
    assa(k, v, g, m)
    fecha('deserto_d_radar', 'Estação de Radar', 1)
    return [('geral', (22, 16, 26), (0, 3.5, -4), 23), ('frente', (1, 2.0, 21), (0, 4.4, -5), 18), ('comando', (0.0, 2.2, -2.8), (-4.4, 1.2, -11.6), 15, (-3, 3, -7)), ('teto', (6.6, 5.8, -3.0), (-1, 6.4, -8), 17), ('quarto', (1.4, 2.2, -11.0), (5.4, 1.2, -3.6), 15, (3.9, 3, -7.4))]


def alojamento():
    p = comeca('deserto')
    k, v, g, m = Kit('malha;alojamento'), Kit('vidro;alojamento'), Kit('brilho;alojamento'), Kit('malha;marco')
    x0, x1, z0, z1, y, h = -13.0, 11.0, -14.0, -5.0, 0.3, 2.9
    y2 = y + h + 0.24
    laje(k, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, y, 0.55, 'FloorTile', lado='ConcreteDark')
    quartos = [(1.9 + i * 3.6, 1.4, 0.95, 2.1, 'janela' if i % 3 else 'tabua') for i in range(6)]
    portal = [(18.4, 1.8, 0, 2.4, 'vao')]
    casa(m, v, x0, x1, z0, z1, h, y, 0.28, frente=[(2.6 + i * 3.4, 2.2, 0.9, 2.3, 'janela') for i in range(4)] + portal + [(22.0, 1.6, 0.9, 2.3, 'janela')], tras=quartos[1:], dir_=[(4.5, 1.4, 0, 2.3, 'porta')], fora='AdobeLight', dentro='PlasterCream', barra=('JumpOrange', 1.0, 'SandstoneDark'), moldura='MetalPlateDark')
    furo = (4.6, 9.4, z0 + 0.16, z0 + 1.7)
    laje(m, x0 - 0.14, x1 + 0.14, z0 - 0.14, z1 + 0.14, y2, 0.24, 'PlankDark', [furo], teto='PlasterWhite', lado='SandstoneDark')
    casa(m, v, x0, x1, z0, z1, h, y2, 0.28, frente=[(2.2 + i * 3.6, 1.4, 0.95, 2.1, 'janela') for i in range(6)], tras=quartos, dir_=[(4.5, 1.4, 0.95, 2.1, 'janela')], esq=[(4.85, 1.2, 0, 2.2, 'vao')], fora='AdobeLight', dentro='PlasterCream', barra=('ClothNavy', 1.0, 'AdobeLight'), moldura='MetalPlateDark', ruinas={'frente': lambda t: 9 if t > 0.26 else 0.8 + 0.6 * math.sin(t * 60)})
    laje(m, -7.0, x1 + 0.5, z0 - 0.5, z1 + 0.5, y2 + h + 0.24, 0.24, 'SandstoneDark', teto='PlasterWhite')
    laje(m, x0 - 0.5, -7.0, z0 - 0.5, -9.8, y2 + h + 0.24, 0.24, 'SandstoneDark', teto='PlasterWhite')
    for i in range(4):
        with m.frame(-4.0 + i * 3.6, y2 + h + 0.24, -9.5, 0):
            m.box((0, 0.5, 0), (2.6, 0.08, 1.6), 'ClothNavy', (0, -24, 0), 0.01)
            for s in (-1, 1): m.box((s * 1.0, 0.3, -0.5), (0.06, 0.66, 0.06), 'MetalLight'), m.box((s * 1.0, 0.1, 0.5), (0.06, 0.3, 0.06), 'MetalLight')
    grade(k, (furo[0], furo[3]), (furo[1], furo[3]), y2, 1.0, 'MetalDark')
    grade(k, (furo[0], furo[2]), (furo[0], furo[3]), y2, 1.0, 'MetalDark')
    escada_ate(k, furo[1], (furo[2] + furo[3]) / 2, 90, y, y2, 1.3, 'ConcreteDark', 'Concrete', (False, True))
    parede(k, (2.6, z0), (2.6, z1), h, 0.16, [(4.5, 1.4, 0, 2.3, 'vao')], y, 'PlasterCream', 'PlasterCream', barra=('JumpOrange', 1.0, 'JumpOrange'), pontas=(-0.14, -0.14))
    for i in range(3):
        x = -11.0 + i * 4.2
        table(k, x, y, -7.4, 90, 2.6, 1.0, color='LabWhite', loot=0.5 if i % 2 else -0.5)
        for s in (-1, 1): k.box((x + s * 0.95, y + 0.24, -7.4), (0.4, 0.48, 2.4), 'JumpOrange', bevel=0.02, solid=True)
    skeleton(k, -11.95, -7.0, 90, 'sentado', 'LabWhite', y + 0.36, 5)
    pia(k, -9.0, z0 + 0.5, 0, y, 4.0, 'MetalPlate', 'MetalLight')
    fogao(k, -6.4, z0 + 0.5, 0, y)
    fogao(k, -5.7, z0 + 0.5, 0, y)
    geladeira(k, -4.6, z0 + 0.5, 0, y, 'LabWhite')
    geladeira(k, -3.8, z0 + 0.5, 0, y, 'LabWhite')
    bloco(k, (-10.4, y, -11.4), (-3.4, y + 1.0, -10.8), 'JumpOrange', topo='MetalLight')
    caixa(k, 1.6, -13.0, -50, y)
    sala(k, -5.4, -7.6, 14, 4.4, y, 4, 'Kitchen')
    sala(k, -5.4, -12.6, 14, 2.2, y, 4, 'Kitchen')
    k.box((8.6, y + 0.55, -8.2), (0.8, 1.1, 2.6), 'WoodDark', bevel=0.03, solid=True)
    sofa(k, 4.4, -5.8, 180, y, 'ClothNavy', 2.0)
    sala(k, 6.8, -8.6, 7.4, 6, y, 4, 'Office')
    luz(k, g, -8.6, y + h - 0.03, -8.4, 'Flash', 9, 1.6, 0.72, 6)
    luz(k, g, -1.6, y + h - 0.03, -8.4, 'Flash', 9, 1.6, 0.25)
    luz(k, g, 6.6, y + h - 0.03, -8.0, 'Flash', 8, 1.4, 0.4, 4)
    parede(k, (x0, -10.0), (4.4, -10.0), h, 0.14, [(1.9 + i * 3.5, 1.05, 0, 2.15, 'porta' if i % 2 else 'vao') for i in range(5)], y2, 'PlasterCream', 'PlasterMint', barra=('ClothNavy', 1.0, 'ClothNavy'), pontas=(-0.14, 0))
    parede(k, (x0, -7.9), (4.4, -7.9), h, 0.14, [(1.9 + i * 3.5, 1.05, 0, 2.15, 'vao' if i % 2 else 'porta') for i in range(5)], y2, 'PlasterSky', 'PlasterCream', barra=('ClothNavy', 1.0, 'ClothNavy'), pontas=(-0.14, 0))
    for i in range(1, 6):
        x = x0 + i * 3.5 - 0.1
        parede(k, (x, z0), (x, -10.0), h, 0.12, (), y2, 'PlasterMint', 'PlasterMint', pontas=(-0.14, -0.07))
        parede(k, (x, -7.9), (x, z1), h, 0.12, (), y2, 'PlasterSky', 'PlasterSky', pontas=(-0.07, -0.14), ruina=(lambda t: 1.7) if i == 1 else None)
    cor = ('ClothBlue', 'ClothRed', 'ClothGreen', 'ClothYellow', 'JumpOrange')
    for i in range(5):
        a = x0 + i * 3.5
        cama(k, a + 0.75, z0 + 1.3, 0, y2, cor[i])
        armario(k, a + 2.6, z0 + 0.45, 0, y2, 1.2, 2.0, 0.5, aberto=i == 2)
        sala(k, a + 1.7, -12.0, 2.8, 3.2, y2, 2, 'Bedroom')
        if i:
            cama(k, a + 0.75, z1 - 1.3, 180, y2, cor[(i + 2) % 5])
            table(k, a + 2.6, y2, z1 - 0.55, 0, 1.1, 0.6, color='WoodLight', loot=0.0)
            sala(k, a + 1.7, -6.4, 2.8, 2.6, y2, 2, 'Bedroom')
    skeleton(k, x0 + 7.75, z0 + 1.4, 180, 'deitado', 'LabWhite', y2 + 0.5, 21)
    skeleton(k, 0.6, -8.9, 90, 'deitado', 'LabWhite', y2, 22)
    caixa(k, -3.1, -11.9, -90, y2)
    caixa(k, 10.0, -6.0, 220, y2)
    sala(k, 7.8, -8.4, 5.6, 5.4, y2, 3, 'Living')
    sofa(k, 7.6, -5.8, 180, y2, 'ClothGreen', 2.0)
    luz(k, g, -8.0, y2 + h - 0.03, -8.95, 'Flash', 7, 1.4, 0.74, 7)
    luz(k, g, 0.0, y2 + h - 0.03, -8.95, 'Red', 7, 1.7, 0.4, 3)
    luz(k, g, 7.6, y2 + h - 0.03, -8.4, 'Flash', 8, 1.4, 0.3)
    escada_ate(m, x0 - 0.14, -9.15, 90, 0, y2, 1.2, 'MetalPlate', 'MetalPlateDark')
    laje(m, 4.4 - 0.6, 7.2, z1 + 0.3, z1 + 2.6, 0.16, 0.35, 'Concrete')
    laje(m, 3.8, 7.2, z1 + 0.14, z1 + 2.6, y + 2.7, 0.18, 'JumpOrange')
    for s in (4.0, 7.0): m.box((s, 1.5, z1 + 2.4), (0.14, 2.7, 0.14), 'MetalPlateDark', solid=True)
    letreiro(m, 'BLOCO C', -4.0, y2 - 0.1, z1 + 0.16, 0, 0.5, 'ClothNavy')
    with k.stand(-13.6, 7.6, 0, 0.0):
        bloco(k, (-4.6, -0.2, -3.0), (4.6, 0.05, 3.0), 'Asphalt')
        for a, b in (((-4.4, -2.8), (4.4, -2.8)), ((4.4, -2.8), (4.4, 2.8)), ((4.4, 2.8), (-4.4, 2.8)), ((-4.4, 2.8), (-4.4, -2.8)), ((0, -2.8), (0, 2.8))): k.box(((a[0] + b[0]) / 2, 0.055, (a[1] + b[1]) / 2), (abs(b[0] - a[0]) + 0.08, 0.012, abs(b[1] - a[1]) + 0.08), 'EyeWhite')
        for s in (-1, 1):
            with k.frame(s * 4.9, 0, 0, -90 * s):
                k.tube((0, -0.1, 0), (0, 3.2, 0), 0.08, None, 7, 'MetalPlateDark', solid=True)
                k.tube((0, 3.1, 0), (0, 3.2, 0.8), 0.05, None, 6, 'MetalPlateDark')
                k.box((0, 3.4, 0.84), (1.6, 1.05, 0.06), 'EyeWhite', bevel=0.01)
                k.box((0, 3.2, 0.88), (0.5, 0.4, 0.02), 'HullRed')
                k.path([(math.cos(q * math.pi / 6) * 0.24, 2.98, 1.16 + math.sin(q * math.pi / 6) * 0.24) for q in range(13)], 0.02, 5, 'JumpOrange')
        k.blob((1.4, 0.17, 1.0), 0.14, 'JumpOrange', 1, 0, 1, True)
    v2 = Kit('vidro;onibus')
    onibus(k, v2, 11.8, 8.6, 176, 'EyeWhite', 'JumpOrange', seed=17)
    carcaca(k, 4.6, 7.4, 92, 'carro', 'LabWhite', seed=171)
    carcaca(k, -2.4, 11.6, 24, 'jipe', 'JumpOrange', seed=172, falta=((0, 1),))
    for i in range(3):
        x, z = 0.6 + i * 2.4 - 3.0, 2.2
        with k.stand(x, z, 0, 0.0):
            k.box((0, 0.74, 0), (1.7, 0.06, 0.8), 'WoodLight', bevel=0.01)
            for s in (-1, 1):
                k.box((0, 0.42, s * 0.75), (1.7, 0.05, 0.3), 'WoodLight', bevel=0.01)
                k.box((s * 0.6, 0.36, 0), (0.08, 0.74, 0.12), 'WoodDark')
                k.box((s * 0.6, 0.36, 0), (0.08, 0.08, 1.7), 'WoodDark')
                for q in (-1, 1): k.box((s * 0.6, 0.2, q * 0.72), (0.08, 0.42, 0.08), 'WoodDark')
            k.solid(k.m, [(sx * 0.85, yy, sz * 0.9) for sx in (-1, 1) for yy in (0, 0.5) for sz in (-1, 1)])
    for x, z, a, c, s in ((1.6, 5.2, 30, 'LabWhite', 1), (-6.0, 6.0, 140, 'JumpOrange', 2), (6.8, 13.6, 220, 'HazmatSuit', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    for i in range(6): suitcase(k, (5.0, 7.6, 3.6, 8.4, 0.4, -8.8)[i], (-0.8, 1.6, 0.4, 4.4, 14.6, 13.6)[i], i * 60, ('ClothRed', 'ClothBlue', 'Leather', 'ClothGreen', 'ClothGray', 'ClothNavy')[i], i % 2 == 0, i == 3)
    poste(k, g, -7.4, 2.4, 40, aceso=True)
    poste(k, g, 7.6, 14.6, 250, lean=10)
    for i, (x, z, hh) in enumerate(((-18.6, -3.0, 4.8), (17.6, -2.0, 5.2), (-8.6, 18.0, 4.6), (16.8, -13.0, 5.0))): dead_tree(k, x, z, hh, 26, math.degrees(math.atan2(x, z)), 'Soot', 185 + i, 5)
    rubble(k, -11.0, -3.0, 2.0, 14, ('AdobeLight', 'Concrete', 'SandstoneDark'), 41, None, 0.55)
    for i in range(7): capim(k, (-18, 18, 3, -3, 14, -16, 9)[i], (12, 14, 18, -17, -16, -12, 18)[i], 5, i)
    for x, z in ((0, 8), (-9, 1), (8, 3), (-16, 2), (14, 1), (3, -17)): toca(k, x, z)
    toca(k, 0, -9.4, y)
    toca(k, -3, -8.95, y2)
    spot('marca', -1, 0, -9.5, 0, (24, 0, 9), 'AdobeDark')
    spot('marca', 11.8, 0, 8.6, 176, (2.6, 0, 8.8), 'JumpOrange')
    assa(k, v, g, m, v2)
    fecha('deserto_d_alojamento', 'Alojamento dos Cientistas', 0)
    return [('geral', (22, 16, 26), (0, 1.5, -4), 23), ('frente', (1, 2.0, 21), (-1, 3.4, -5), 18), ('refeitorio', (1.8, 2.3, -5.8), (-10, 1.2, -9), 15, (-8, 2.9, -8), (-2, 2.9, -8)), ('corredor', (4.2, 5.2, -8.95), (-12, 4.6, -8.95), 16, (-3, 6, -8.95), (-9, 6, -8.95)), ('quarto', (-2.4, 5.2, -10.4), (-5.6, 4.2, -13.4), 14, (-4.4, 6, -12))]


def mina():
    p = comeca('deserto')
    k, v, g, m = Kit('malha;mina'), Kit('vidro;mina'), Kit('brilho;mina'), Kit('malha;marco')
    F, H = -4.6, 3.1
    T = F + H
    salas = [(-2.2, 2.2, -4.0, 6.0), (-12.0, 12.0, -8.4, -4.0), (-12.0, -5.0, -16.4, -8.4), (4.0, 12.0, -16.6, -8.4)]
    covas.append((0.0, -10.2, 15.2, 9.6, F - 0.12, 0, 0.6))
    covas.append((0.0, 3.0, 5.4, 12.2, F - 0.12, 0, 0.6))
    topo_z = 13.6
    comp = math.ceil((0.1 - F) / 0.19) * 0.27
    rampa = (-1.7, 1.7, topo_z - 7.4, topo_z)
    capa('mina', -12.2, 12.2, -16.6, -4.0, [], margem=(6.2, 6.2, 4.6, 6.2), morro=1.1)
    capa('descida', -1.7, 1.7, 0.6, 13.6, [rampa], margem=(6.2, 6.2, 1.2, 4.0))
    laje(k, -12.4, 12.4, -16.8, 6.4, F, 0.3, 'RedRockDark')
    laje(k, -12.4, 12.4, -16.8, 6.4, T + 0.7, 0.7, 'RedRockDark', teto='RedRockDark')
    rocha = lambda a, b, furos=(): parede(k, a, b, H, 0.4, furos, F, 'RedRock', 'RedRock', pontas=(0, 0))
    rocha((-2.2, -4.0), (-2.2, 6.2))
    rocha((2.2, 6.2), (2.2, -4.0))
    rocha((-12.2, -4.0), (-2.2, -4.0))
    rocha((2.2, -4.0), (12.2, -4.0))
    rocha((12.2, -4.0), (12.2, -16.6))
    rocha((-12.2, -16.6), (-12.2, -4.0))
    rocha((12.2, -16.6), (4.0, -16.6))
    rocha((-5.0, -16.6), (-12.2, -16.6))
    rocha((-5.0, -8.4), (-5.0, -16.6))
    rocha((4.0, -16.6), (4.0, -8.4))
    rocha((4.0, -8.4), (-5.0, -8.4))
    rocha((12.2, -8.4), (4.0, -8.4), [(4.1, 3.2, 0, 2.7, 'vao')])
    rocha((-5.0, -8.4), (-12.2, -8.4), [(3.6, 3.2, 0, 2.7, 'vao')])
    rng = random.Random(5)
    for i in range(46):
        a, b = rng.choice((((-2.0, -3.6), (-2.0, 5.8)), ((2.0, -3.6), (2.0, 5.8)), ((-11.8, -4.2), (-2.6, -4.2)), ((2.6, -4.2), (11.8, -4.2)), ((-3.6, -8.2), (2.6, -8.2)), ((-11.9, -16.2), (-11.9, -8.8)), ((-5.3, -16.2), (-5.3, -10.6)), ((-11.6, -16.3), (-5.4, -16.3)), ((4.3, -16.2), (4.3, -10.8)), ((11.9, -16.2), (11.9, -8.8)), ((4.4, -16.3), (11.6, -16.3))))
        t = rng.random()
        k.rock(a[0] + (b[0] - a[0]) * t, F + rng.choice((rng.uniform(0.0, 0.5), rng.uniform(1.4, 2.9))), a[1] + (b[1] - a[1]) * t, rng.uniform(0.3, 0.62), rng.choice(('RedRock', 'RedRockDark', 'Sandstone')), 300 + i, False)
    escada(k, 0, topo_z - comp, 0, F, 0.1, 3.1, 'SandstoneDark', 'RedRockDark', (False, False), cheia=True)
    for s in (-1, 1): parede(k, (s * 1.7, 6.0 if s < 0 else topo_z), (s * 1.7, topo_z if s < 0 else 6.0), 0.12 - F, 0.3, (), F, 'RedRock', 'RedRock')
    zz0 = topo_z - comp
    portais = [(0, z, 0) for z in (5.4, 2.4, -0.6, -3.4)]
    for x, z, a in portais + [(-4.4, -6.2, 90), (-8.0, -6.2, 90), (4.4, -6.2, 90), (8.4, -6.2, 90)]:
        with k.frame(x, F, z, a):
            w = 1.9 if a == 0 else 2.0
            for s in (-1, 1): k.box((s * w, H / 2, 0), (0.28, H, 0.28), 'WoodDark', bevel=0.03, solid=True)
            k.box((0, H - 0.16, 0), (w * 2 + 0.5, 0.32, 0.32), 'WoodLight', bevel=0.03)
            for s in (-1, 1): k.box((s * (w - 0.36), H - 0.55, 0), (0.14, 0.9, 0.14), 'WoodDark', (0, 0, s * 42), 0.02)
    for s in (-0.42, 0.42): k.box((s, F + 0.09, -0.4), (0.07, 0.1, 13.0), 'Rust')
    for i in range(16): k.box((0, F + 0.04, 5.8 - i * 0.78), (1.3, 0.08, 0.2), 'WoodDark')

    def vagonete(x, y, z, a, carga=True, tomba=0):
        with k.frame(x, y, z, a, 0, tomba):
            k.box((0, 0.42, 0), (0.9, 0.12, 1.4), 'MetalDark', bevel=0.02)
            fora = [(sx * wx, yy, sz * wz) for yy, wx, wz in ((0.48, 0.4, 0.6), (1.1, 0.6, 0.85)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
            dentro_ = [(sx * wx, yy, sz * wz) for yy, wx, wz in ((1.1, 0.54, 0.79), (0.62, 0.38, 0.56)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
            k.rings([fora[0:4], fora[4:8], dentro_[0:4], dentro_[4:8]], 'Rust')
            for sx in (-1, 1):
                for sz in (-0.45, 0.45): k.tube((sx * 0.38, 0.25, sz), (sx * 0.46, 0.25, sz), 0.2, None, 10, 'MetalPlateDark')
            if carga:
                acende(k, g, lambda q: [q.blob((-0.2 + 0.2 * i, 1.0 + 0.06 * (i % 2), -0.4 + 0.27 * i), 0.24, 'ToxicLight' if i % 2 else 'ToxicGlow', 0, 0.2, i) for i in range(4)])
            k.solid(k.m, [(sx * 0.6, yy, sz * 0.85) for sx in (-1, 1) for yy in (0, 1.1) for sz in (-1, 1)])
    vagonete(0, F + 0.1, 0.6, 0)
    vagonete(9.6, F, -5.4, 70, False, 0)
    vagonete(-10.4, F, -9.6, 20, True)
    vagonete(6.6, 0.0, 13.0, 40, True)

    def cristais(x, z, y, s, seed):
        for i in range(6):
            a = i * 1.1 + seed
            with k.frame(x + math.cos(a) * 0.5 * s, y - 0.06, z + math.sin(a) * 0.45 * s, i * 60, (i * 37 + seed * 9) % 40 - 20, (i * 53) % 40 - 20): acende(k, g, lambda q: (q.tube((0, 0, 0), (0, (0.6 + 0.4 * (i % 3)) * s, 0), 0.17 * s, 0.13 * s, 6, 'ToxicLight', smooth=False), q.tube((0, (0.6 + 0.4 * (i % 3)) * s, 0), (0, (0.95 + 0.5 * (i % 3)) * s, 0), 0.13 * s, 0.01, 6, 'ToxicGlow', smooth=False)))
    cristais(-10.6, -15.2, F, 1.3, 1)
    cristais(-6.4, -15.4, F, 0.9, 2)
    cristais(10.6, -15.0, F, 1.0, 3)
    cristais(-11.0, -5.2, F, 0.8, 4)
    spot('luz', -9.0, F + 1.8, -13.6, 20, (11, 3.0, 0.8), 'ToxicGlow')
    luz(k, g, 0, T - 0.36, 1.0, 'Fire', 8, 1.8, 0.35, 5, 'bulbo')
    luz(k, g, -6.2, T - 0.5, -6.2, 'Fire', 8, 1.6, 0.72, 6, 'bulbo')
    luz(k, g, 6.4, T - 0.5, -6.2, 'Fire', 8, 1.6, 0.35, 5, 'bulbo')
    luz(k, g, 8.0, T - 0.5, -12.4, 'Flash', 9, 1.7, 0.4, 4, 'bulbo')
    table(k, 5.2, F, -13.4, 90, 2.2, 0.8, color='PlankDark', loot=0.4)
    shelf(k, 11.3, F, -11.6, -90, 2.0, 2.0, 'PlankDark', seed=13)
    cama(k, 5.6, -15.6, 90, F, 'ClothBrown')
    for i in range(3): caixote(k, 9.2 + (i % 2) * 1.0, -15.6 + (i // 2) * 1.05, i * 6, F, 0.9, 'HullRed' if i == 1 else 'PlankLight')
    k.box((9.2, F + 0.5, -15.14), (0.5, 0.26, 0.02), 'EyeWhite')
    caixa(k, 7.6, -15.8, 0, F)
    caixa(k, -8.4, -15.6, 20, F)
    caixa(k, 11.2, -7.4, -120, F)
    sala(k, 8.0, -12.4, 7.0, 7.0, F, 5, 'Tools')
    sala(k, -8.6, -12.4, 6.0, 7.0, F, 4)
    sala(k, 0, -6.2, 20, 3.4, F, 4, 'Tools')
    skeleton(k, -1.2, -6.8, 120, 'deitado', 'ClothBrown', F, 31, helmet='BlossomYellow')
    skeleton(k, -9.6, -11.2, 20, 'deitado', 'HazmatSuit', F, 32)
    skeleton(k, 6.2, -10.8, 220, 'sentado', 'ClothBlue', F, 33, helmet='BlossomYellow')
    spot('sombra', 0, F + 1.6, -10.4, 0, (25, 3.8, 13.2))
    spot('sombra', 0, F + 1.6, 3.2, 0, (4.6, 3.8, 14))
    for x, z in ((-7, -6), (7, -12), (0, 3.6), (-8, -10)): toca(k, x, z, F)
    for s in (-1, 1): m.box((s * 2.05, 1.7, topo_z + 0.1), (0.4, 3.6, 0.4), 'WoodDark', bevel=0.04, solid=True)
    m.box((0, 3.3, topo_z + 0.1), (5.2, 0.5, 0.5), 'WoodLight', bevel=0.04)
    letreiro(m, 'MINA 3', 0, 3.75, topo_z + 0.2, 0, 0.44, 'HullRed', 'PlankLight')
    for s in (-1, 1):
        with k.frame(s * 1.98, 0.05, 9.9): k.box((0, 0.36, 0), (0.24, 0.74, 7.4), 'Sandstone', bevel=0.04, solid=True)
    k.box((0, 0.4, rampa[2] - 0.2), (4.2, 0.8, 0.3), 'Sandstone', bevel=0.04, solid=True)
    tx, tz = -11.6, 7.4
    for sx in (-1, 1):
        for sz in (-1, 1): m.tube((tx + sx * 2.2, -0.4, tz + sz * 2.2), (tx + sx * 0.9, 11.0, tz + sz * 0.9), 0.16, None, 6, 'WoodDark', solid=True)
    for q in range(4):
        w0, w1 = 2.2 - 1.3 * q / 4, 2.2 - 1.3 * (q + 1) / 4
        ya, yb = 11.0 * q / 4, 11.0 * (q + 1) / 4
        for s in (-1, 1):
            m.tube((tx - w0, ya, tz + s * w0), (tx + w1, yb, tz + s * w1), 0.07, None, 5, 'WoodLight', smooth=False)
            m.tube((tx + s * w0, ya, tz - w0), (tx + s * w1, yb, tz + w1), 0.07, None, 5, 'WoodLight', smooth=False)
        m.box((tx, yb, tz), (w1 * 2 + 0.3, 0.14, w1 * 2 + 0.3), 'PlankDark') if q == 3 else None
    with m.frame(tx, 12.2, tz, 90):
        m.rings([[(math.cos(math.tau * i / 18) * r, math.sin(math.tau * i / 18) * r, zz) for i in range(18)] for r, zz in ((1.2, -0.1), (1.2, 0.1), (1.05, 0.1), (1.05, -0.1), (1.2, -0.1))], 'Rust', (False, False), True)
        for i in range(6): m.tube((0, 0, 0), (math.cos(i * math.pi / 3) * 1.08, math.sin(i * math.pi / 3) * 1.08, 0), 0.045, None, 5, 'Rust')
        m.tube((0, 0, -0.5), (0, 0, 0.5), 0.12, None, 8, 'MetalDark')
        for s in (-1, 1): m.box((0, -0.5, s * 0.45), (0.2, 1.3, 0.2), 'WoodDark')
    m.tube((tx, 11.4, tz + 0.0), (tx, 1.6, tz), 0.03, None, 5, 'MetalDark')
    m.box((tx, 1.0, tz), (1.3, 1.3, 1.3), 'Rust', bevel=0.06, solid=True)
    with k.frame(12.6, 0, 4.4, -70):
        laje(k, -3.2, 3.2, -2.4, 2.4, 0.2, 0.42, 'PlankDark', lado='SandstoneDark')
        casa(k, v, -3.0, 3.0, -2.2, 2.2, 2.7, 0.2, 0.2, frente=[(1.6, 1.4, 0.9, 2.0, 'janela'), (4.4, 1.2, 0, 2.15, 'porta')], esq=[(2.2, 1.2, 0.9, 2.0, 'tabua')], fora='PlankLight', dentro='WoodLight', barra=('PlankDark', 0.9, 'PlankDark'))
        telhado(k, -3.0, 3.0, -2.2, 2.2, 2.9, 1.2, 'Rust', 0.5, 'x', 'PlankLight', forro='PlankDark')
        locker_row(k, -1.4, 0.2, -1.9, 0, 4, 'Rust', True, 14)
        table(k, 1.8, 0.2, -1.6, 0, 1.6, 0.7, color='WoodDark', loot=0.3)
        caixa(k, -2.4, 1.2, 130, 0.2)
        sala(k, 0, 0, 5.2, 3.6, 0.2, 4, 'Tools')
        luz(k, g, 0, 2.3, 0, 'Fire', 6, 1.4, 0.4, 5, 'bulbo')
    for i, (x, z, r, c) in enumerate(((16.6, -7.0, 2.2, 'RedRock'), (18.4, -4.4, 1.5, 'RedRockDark'), (-17.0, -5.0, 1.9, 'RedRock'), (-18.4, 1.0, 1.4, 'Sandstone'), (-5.6, 15.2, 0.8, 'RedRock'), (3.8, 18.0, 0.5, 'RedRockDark'), (13.8, -18.0, 1.2, 'RedRock'), (-14.0, -17.4, 1.4, 'RedRockDark'))): k.rock(x, 0.0, z, r, c, 350 + i)
    carcaca(k, 8.4, 10.6, 24, 'caminhao', 'MechaYellow', seed=181, lona=False, falta=((1, 1),))
    carcaca(k, -6.4, 11.6, 200, 'picape', 'Sandstone', seed=182)
    for x, z, a, c, s in ((3.4, 15.8, 30, 'HazmatSuit', 1), (-9.6, 13.6, 140, 'ClothBrown', 2)): skeleton(k, x, z, a, 'deitado', c, seed=s)
    for i, (x, z) in enumerate(((5.0, 8.4), (5.7, 8.9), (14.6, 9.6), (-7.6, 3.4))): barrel(k, x, cima(x, z) * 0 + z, i * 47, ('Rust', 'Hazard')[i % 2], False)
    poste(k, g, -4.4, 17.0, 90, aceso=True)
    for i, (x, z, hh) in enumerate(((17.8, 12.0, 4.8), (-17.6, 12.4, 5.0))): dead_tree(k, x, z, hh, 26, math.degrees(math.atan2(x, z)), 'Soot', 195 + i, 5)
    for x, z in ((0, 18), (-9, 15), (12, 13), (15, -1), (-15, 2)): toca(k, x, z)
    spot('marca', 0, 0, 10, 0, (5, 0, 7), 'RedRockDark')
    spot('marca', tx, 0, tz, 0, (4, 0, 4), 'WoodDark')
    spot('marca', 12.6, 0, 4.4, -70, (6, 0, 4.6), 'Rust')
    assa(k, v, g, m)
    fecha('deserto_d_mina', 'Mina 3', 2)
    return [('geral', (22, 16, 28), (0, 1.0, 2), 23), ('frente', (1.5, 2.0, 22), (0, 1.6, 8), 18), ('descida', (0, 1.8, 14.2), (0, -3.4, 2), 17, (0, -1.8, 4)), ('galeria', (-9.6, -3.0, -6.2), (8, -3.4, -6.4), 16, (-6.2, -2.4, -6.2), (6.4, -2.4, -6.2)), ('sala', (5.2, -2.9, -9.4), (10, -3.6, -15.6), 15, (8, -2.2, -12.4)), ('cristais', (-6.2, -2.9, -9.6), (-10, -3.8, -15.4), 15, (-9, -2.6, -13))]


def cargueiro(k, v, x, z, yaw=0, cor='LabWhite', y=0.0, aberto=False, dois=False, luzes=None, comp=6.0):
    container_sala(k, v, x, z, yaw, cor, y, comp, 'dois' if dois else 'frente' if aberto else 'nenhuma', (), 'MetalPlateDark')
    if not aberto and not dois:
        with k.frame(x, y, z, yaw):
            k.solid(k.m, [(sx * 1.28, yy, sz * comp / 2) for sx in (-1, 1) for yy in (0, 2.72) for sz in (-1, 1)])


def conteineres():
    p = comeca('deserto')
    k, v, g, m = Kit('malha;carga'), Kit('vidro;carga'), Kit('brilho;carga'), Kit('malha;marco')
    A = 2.72
    blocos = [(-14.0, 6.8, 0, 'JumpOrange', 'a'), (-9.5, 8.6, 90, 'LabTeal', 'f'), (-4.6, 7.4, 0, 'HullRed', 'f'), (-14.0, -0.8, 0, 'ClothBlue', 'f'), (-8.75, 1.6, 90, 'Hazard', 'd'), (-3.4, 0.4, 0, 'LabWhite', 'a'),
              (-13.2, -7.8, 90, 'HullRed', 'a'), (-6.2, -5.4, 90, 'LabTeal', 'd'), (-10.0, -12.4, 0, 'JumpOrange', 'f'), (-4.0, -11.4, 0, 'ClothBlue', 'a'),
              (4.8, 6.6, 0, 'LabTeal', 'f'), (4.8, -0.4, 0, 'JumpOrange', 'f'), (10.4, 3.4, 90, 'HullRed', 'a'), (3.6, -8.6, 90, 'Hazard', 'f'), (10.0, -4.0, 90, 'LabWhite', 'd'), (3.0, -14.6, 90, 'HullRed', 'a')]
    for x, z, a, c, e in blocos: cargueiro(k, v, x, z, a, c, 0.0, e == 'a', e == 'd')
    altos = [(-14.0, 6.8, 0, 'Hazard', 'f'), (-14.0, -0.8, 0, 'LabWhite', 'a'), (4.8, 6.6, 0, 'HullRed', 'f'), (-10.0, -12.4, 0, 'LabTeal', 'd'), (3.6, -8.6, 90, 'JumpOrange', 'a')]
    for x, z, a, c, e in altos: cargueiro(k, v, x, z, a, c, A, e == 'a', e == 'd')

    def passarela(a, b, w=1.3, y=A + 0.02, lados=(True, True)):
        d = math.hypot(b[0] - a[0], b[1] - a[1])
        with k.frame((a[0] + b[0]) / 2, y, (a[1] + b[1]) / 2, math.degrees(math.atan2(b[0] - a[0], b[1] - a[1]))):
            bloco(k, (-w / 2, -0.08, -d / 2), (w / 2, 0.02, d / 2), 'MetalPlate')
            for s, on in zip((-1, 1), lados):
                if on: grade(k, (s * (w / 2 - 0.04), -d / 2), (s * (w / 2 - 0.04), d / 2), 0.02, 1.0)
    escada_ate(k, -4.6, 10.4, 180, 0, A, 1.2, 'MetalPlate', 'MetalPlateDark')
    passarela((-4.6, 4.5), (-3.6, 3.3), 1.6, lados=(False, False))
    passarela((-4.4, 0.8), (-5.6, 1.4), 1.6, lados=(False, False))
    passarela((-11.2, 2.3), (-15.2, 3.0), 1.5, lados=(False, False))
    passarela((-3.4, -2.5), (-4.4, -4.3), 1.6, lados=(False, False))
    passarela((-9.1, -5.8), (-10.6, -7.0), 1.6, lados=(False, False))
    passarela((-10.4, -9.0), (-10.2, -9.5), 1.6, lados=(False, False))
    passarela((-2.3, 0.6), (3.6, 0.2), 1.3)
    passarela((6.0, -2.0), (7.1, -3.6), 1.6, lados=(False, False))
    passarela((7.4, -5.0), (7.26, -9.4), 1.5, lados=(True, False))
    passarela((7.3, -9.9), (5.0, -13.6), 1.4)
    escada_ate(k, 13.0, -3.4 - 0.6, -90, 0, A, 1.2, 'MetalPlate', 'MetalPlateDark')
    caixa(k, -14.0, 4.6, 0, 0.16)
    caixa(k, -14.0, -3.0, 0, A + 0.16)
    caixa(k, -15.6, -7.8, 90, 0.16)
    caixa(k, 1.2, -8.6, 90, A + 0.16)
    caixa(k, 0.8, -14.6, 90, 0.16)
    for x, z, a, y in ((-14.0, 6.8, 0, 0.16), (-3.4, 0.4, 0, 0.16), (-13.2, -7.8, 90, 0.16), (-4.0, -11.4, 0, 0.16), (10.4, 3.4, 90, 0.16), (3.0, -14.6, 90, 0.16), (-14.0, -0.8, 0, A + 0.16), (3.6, -8.6, 90, A + 0.16)): sala(k, x, z, 2.0, 5.0, y, 3, ('', 'Tools', 'Military', 'Garage')[int(abs(x * 3 + z)) % 4], a)
    for i, (x, z, a, y, c) in enumerate(((-3.4, 1.4, 0, 0.16, 'Flash'), (-13.6, -7.8, 90, 0.16, 'Flash'), (-14.0, -1.2, 0, A + 0.16, 'Flash'), (10.4, 3.4, 90, 0.16, 'Red'), (3.4, -14.6, 90, 0.16, 'ToxicLight'), (3.6, -8.6, 90, A + 0.16, 'Flash'))):
        with k.frame(x, y, z, a): luz(k, g, 0, 2.36, 0, c, 6, 1.4, (0.3, 0.72)[i % 2], 5)
    for x, z, a in ((-3.9, -1.4, 8), (-3.0, -1.6, -6), (-4.2, -12.8, 4), (9.0, 3.2, 12), (11.6, 3.8, 80)): caixote(k, x, z, a, 0.16, 0.85, ('PlankLight', 'ClothOlive')[int(abs(x)) % 2])
    shelf(k, -13.0, 0.16, -8.6, 0, 2.2, 1.9, seed=8)
    gx = 9.4
    for s in (-1, 1):
        for q in (-1, 1): m.tube((gx + s * 6.4 + q * 1.2, -0.3, 12.6), (gx + s * 6.4 + q * 0.4, 9.4, 12.6), 0.2, None, 6, 'JumpOrange', solid=True)
        m.tube((gx + s * 6.4 - 0.9, 3.0, 12.6), (gx + s * 6.4 + 0.9, 3.0, 12.6), 0.12, None, 6, 'JumpOrange')
        for q in (-1, 1): m.box((gx + s * 6.4 + q * 1.2, 0.25, 12.6), (0.9, 0.6, 1.2), 'MetalDark', bevel=0.06, solid=True)
    truss(m, (gx - 8.4, 10.4, 12.2), (gx + 8.4, 10.4, 12.2), 1.0, 'JumpOrange', 12, 0.08)
    truss(m, (gx - 8.4, 10.4, 13.0), (gx + 8.4, 10.4, 13.0), 1.0, 'JumpOrange', 12, 0.08)
    for i in range(7): m.box((gx - 8.4 + i * 2.8, 9.9, 12.6), (0.14, 0.14, 1.0), 'JumpOrange')
    for s in (-1, 1): m.box((gx + s * 6.4, 9.5, 12.6), (1.6, 0.6, 1.3), 'JumpOrange', bevel=0.05)
    for q in (-1.0, 5.0): m.box((gx + q, 9.42, 12.6), (0.8, 0.5, 1.2), 'MetalDark', bevel=0.03)
    m.box((gx - 1.0, 9.0, 12.6), (1.8, 0.9, 1.5), 'MetalPlateDark', bevel=0.06)
    m.box((gx + 5.0, 8.4, 12.6), (1.6, 1.7, 1.5), 'EyeWhite', bevel=0.08)
    m.box((gx + 5.0, 8.4, 13.37), (1.3, 0.9, 0.04), 'CharLens', bevel=0.02)
    for q in (-0.5, 0.5): m.tube((gx - 1.0 + q, 8.6, 12.6), (gx - 1.0 + q, 5.9, 12.6), 0.03, None, 4, 'MetalDark')
    m.box((gx - 1.0, 5.8, 12.6), (5.6, 0.2, 0.5), 'Hazard', bevel=0.03)
    m.box((gx - 1.0, 4.4, 12.6), (6.0, 2.6, 2.5), 'ClothBlue', bevel=0.04, solid=True)
    for i in range(11):
        for s in (-1, 1): m.box((gx - 3.7 + i * 0.54, 4.4, 12.6 + s * 1.26), (0.2, 2.3, 0.05), 'ClothBlue')
    for q in (-2.6, 2.6): m.tube((gx - 1.0 + q, 5.75, 12.6), (gx - 1.0 + q * 0.98, 5.65, 12.6), 0.06, None, 5, 'MetalDark')
    empilhadeira(k, 0.4, 4.6, 200)
    empilhadeira(k, -8.0, -1.6, 60)
    carcaca(k, 13.6, 7.6, 14, 'caminhao', 'JumpOrange', lona=False, seed=191)
    carcaca(k, -8.8, 13.2, 70, 'picape', 'LabWhite', seed=192, falta=((0, 1),))
    paletes(k, 0.8, 9.8, 12, 0, 4)
    paletes(k, -9.0, 4.8, 40, 0, 2)
    for i in range(3): caixote(k, 0.8 if i < 2 else 2.0, 9.8 if i < 2 else 10.6, 12 + i * 9, (0.6, 1.45, 0.0)[i], 0.85, 'PlankLight')
    for i, (x, z) in enumerate(((0.2, -3.4), (0.9, -3.9), (0.1, -4.2), (-7.4, -9.4), (14.8, -8.0), (15.5, -7.4), (-17.4, 8.6))): barrel(k, x, z, i * 47, ('Hazard', 'Rust', 'ClothBlue')[i % 3], i == 2)
    puddle(k, g, 0.6, -5.6, 1.3, 61)
    spot('luz', 0.6, 1.0, -5.6, 16, (8, 1.8, 0.8), 'ToxicLight')
    poste(k, g, -0.4, 13.6, 180, aceso=True)
    poste(k, g, 14.0, -11.4, 300, lean=9)
    fence(k, (-20.4, 5.0), (-13.4, 15.4), 0.2, 41)
    fence(k, (-20.2, -6.0), (-13.2, -17.0), 0.3, 42)
    fence(k, (8.0, -19.6), (17.0, -12.6), 0.25, 43)
    for x, z, a, c, s in ((1.4, 1.8, 30, 'JumpOrange', 1), (7.8, 0.4, 140, 'HazmatSuit', 2), (-7.4, 11.0, 220, 'ClothBlue', 3), (0.0, -11.8, 40, 'JumpOrange', 4)): skeleton(k, x, z, a, 'deitado', c, seed=s, helmet='BlossomYellow' if s != 2 else None)
    for x, z in ((0, 14), (1, 3), (-7, -2.6), (8, -9), (-17.4, 0), (0, -10.4)): toca(k, x, z)
    toca(k, -8.6, 1.6, A)
    for x, z, a, c, e in blocos: spot('marca', x, 0, z, a, (2.5, 0, 6), c)
    assa(k, v, g, m)
    fecha('deserto_d_conteineres', 'Pátio de Carga', 1)
    return [('geral', (22, 18, 26), (0, 1, 0), 23), ('frente', (-1, 2.0, 21.6), (0, 3.0, 2), 18), ('corredor', (0.8, 1.9, 7.6), (0.4, 1.4, -8), 16), ('alto', (-4.6, 4.5, 4.8), (-13, 3.4, -4), 18), ('dentro', (-3.4, 1.9, 3.0), (-3.6, 1.0, -2.6), 15, (-3.4, 2.4, 1))]


def casamata():
    p = comeca('deserto')
    k, v, g, m = Kit('malha;casamata'), Kit('vidro;casamata'), Kit('brilho;casamata'), Kit('malha;marco')
    y, h = 0.2, 3.0
    x0, x1, z0, z1 = -9.0, 9.0, -9.0, 0.0
    laje(k, x0 - 0.2, x1 + 0.2, z0 - 0.2, z1 + 0.2, y, 0.5, 'Concrete', [(1.2, 7.2, -8.4, -7.0)])
    casa(m, v, x0, x1, z0, z1, h, y, 0.7, frente=[(4.4, 4.6, 1.25, 1.85, 'vao'), (13.6, 4.6, 1.25, 1.85, 'vao')], esq=[(3.6, 1.5, 0, 2.3, 'vao')], dir_=[(4.4, 2.6, 1.25, 1.85, 'vao')], fora='Concrete', dentro='ConcreteDark', barra=('SandstoneDark', 0.9, 'Concrete'))
    laje(m, x0 - 0.8, x1 + 0.8, z0 - 0.8, z1 + 1.4, y + h + 0.8, 0.8, 'ConcreteDark', teto='Concrete', lado='Concrete')
    m.hull([(sx * 9.8, yy, zz) for sx in (-1, 1) for yy, zz in ((y + h, 1.4), (y + h + 0.8, 1.4), (y + h - 0.0, 2.4), (y + h + 0.25, 2.4))], 'Concrete', solid=True)
    escada_ate(m, 4.0, z0 - 0.8, 0, 0, y + h + 0.8, 1.4, 'Concrete', 'ConcreteDark', (True, True), cheia=True)
    sandbags(k, (-9.2, 0.8), (-3.0, 0.8), 4, y=y + h + 0.8)
    sandbags(k, (3.0, 0.8), (9.2, 0.8), 4, y=y + h + 0.8)
    with k.frame(0, y + h + 0.8, -0.6):
        for a in (0, 120, 240): k.tube((0, 1.2, 0), (math.sin(math.radians(a)) * 0.5, 0, math.cos(math.radians(a)) * 0.5), 0.035, None, 5, 'MetalDark')
        k.tube((-0.14, 1.36, -0.3), (-0.14, 1.3, 0.4), 0.08, 0.11, 9, 'ClothOlive')
        k.tube((0.14, 1.36, -0.3), (0.14, 1.3, 0.4), 0.08, 0.11, 9, 'ClothOlive')
        k.box((0, 1.33, 0), (0.4, 0.1, 0.3), 'MetalDark', bevel=0.02)
    caixa(k, -7.6, -6.4, 60, y + h + 0.8)
    sala(k, 0, -4, 16, 7, y + h + 0.8, 3, 'Military')
    toca(k, -3, -4, y + h + 0.8)
    parede(k, (-2.0, z0), (-2.0, z1), h, 0.3, [(4.6, 1.4, 0, 2.3, 'vao')], y, 'ConcreteDark', 'ConcreteDark', barra=('SandstoneDark', 0.9, 'SandstoneDark'), pontas=(-0.35, -0.35))
    for x in (-6.4, 3.6):
        k.box((x, y + 0.45, -0.95), (3.4, 0.9, 0.7), 'Concrete', bevel=0.03, solid=True)
        monitor(k, g, x - 0.9, y + 0.9, -0.95, 180, True)
        k.box((x + 0.5, y + 0.95, -0.95), (0.7, 0.1, 0.4), 'MetalPlateDark', bevel=0.02)
        chair(k, x, y, -2.0, 0)
    locker_row(k, -8.35, y, -7.12, 90, 3, 'ClothKhaki', True, 11)
    table(k, -4.6, y, -7.6, 0, 2.4, 0.9, color='ClothOlive', loot=0.6)
    k.box((-4.6, y + 0.875, -7.6), (1.5, 0.012, 0.7), 'Paper')
    caixa(k, -7.6, -2.0 - 0.8, 60, y)
    sala(k, -5.6, -4.6, 6, 7, y, 5, 'Military')
    shelf(k, -0.4, y, -8.3, 0, 2.0, 2.1, 'ClothOlive', seed=12)
    skeleton(k, 2.0, -3.6, 200, 'deitado', 'ClothKhaki', y, 13, helmet='ClothOlive')
    sala(k, 3.4, -4.0, 9, 6, y, 5, 'Military')
    luz(k, g, -5.6, y + h - 0.03, -4.6, 'Flash', 8, 1.6, 0.72, 6)
    luz(k, g, 3.4, y + h - 0.03, -4.0, 'Red', 9, 2.0, 0.3, 3)
    F, H = -4.0, 2.9
    T = F + H
    cova(-9.0, 9.0, -17.0, -6.6, F, folga=3.0)
    capa('casamata', -9.0, 9.0, -17.0, -6.6, [(1.2, 7.2, -8.4, -7.0)], margem=(6.6, 6.6, 4.6, 6.0))
    laje(k, -9.2, 9.2, -17.2, -6.4, F, 0.3, 'Concrete')
    laje(k, -9.2, 9.2, -17.2, -6.4, -0.04, 1.06, 'ConcreteDark', [(1.2, 7.2, -8.4, -7.0)], teto='ConcreteDark')
    fx = ('SandstoneDark', 1.0, 'SandstoneDark')
    par = lambda a, b, f=(), t=0.24, alt=H: parede(k, a, b, alt, t, f, F, 'Concrete', 'Concrete', barra=fx, pontas=(0, 0))
    par((-9.0, -6.6), (9.0, -6.6), (), 0.3)
    par((9.0, -6.6), (9.0, -17.0), (), 0.3)
    par((9.0, -17.0), (-9.0, -17.0), (), 0.3)
    par((-9.0, -17.0), (-9.0, -6.6), (), 0.3)
    escada_ate(k, 1.2, -7.7, -90, F, y, 1.35, 'ConcreteDark', 'Concrete', (False, False), cheia=True)
    grade(k, (7.25, -8.4), (7.25, -7.0), y, 1.0, 'Hazard')
    grade(k, (1.3, -6.95), (7.2, -6.95), y, 1.0, 'Hazard')
    par((8.88, -8.55), (1.0, -8.55), [(0.95, 1.3, 0, 2.2, 'vao')])
    par((-8.88, -9.6), (2.4, -9.6), [(3.0, 1.3, 0, 2.2, 'vao'), (9.2, 1.3, 0, 2.2, 'vao')])
    par((-2.6, -16.88), (-2.6, -9.7), [(5.6, 1.3, 0, 2.2, 'vao')])
    par((3.2, -16.88), (3.2, -8.65), [(5.6, 1.3, 0, 2.2, 'vao')])
    console(k, g, 0.3, F, -16.4, 0, 4.6, 23, 'ClothOlive', True, 0.85)
    table(k, 0.3, F, -12.8, 0, 2.6, 1.3, color='MetalPlate', loot=0.6)
    for i, (cx, cz, a) in enumerate(((-0.6, -11.6, 180), (1.2, -11.6, 190), (0.3, -15.2, 180))): chair(k, cx, F, cz, a, 'ClothOlive')
    skeleton(k, 0.3, -14.9, 180, 'sentado', 'ClothOlive', F + 0.46, 24)
    caixa(k, -1.9, -10.6, 130, F)
    sala(k, 0.3, -13.2, 5.0, 6.6, F, 6, 'Military')
    for i in range(2): cama(k, -8.0, -11.4 - i * 2.8, 90, F, 'ClothKhaki'), cama(k, -4.0, -12.6 - i * 2.6, 270, F, 'ClothOlive')
    locker_row(k, -6.0, F, -16.5, 0, 5, 'ClothKhaki', True, 25)
    caixa(k, -3.4, -10.6, 200, F)
    sala(k, -5.8, -13.2, 5.6, 6.6, F, 4, 'Armory')
    for i in range(3): shelf(k, 8.5, F, -10.9 - i * 2.35, -90, 2.2, 2.0, 'ClothOlive', seed=26 + i)
    for i in range(4): caixote(k, 4.2 + (i % 2) * 1.0, -16.2 + (i // 2) * 1.0, i * 5, F, 0.88, 'ClothOlive')
    caixa(k, 7.0, -16.2, -20, F)
    sala(k, 6.0, -12.8, 5.0, 7.4, F, 6, 'Armory')
    sala(k, -3.4, -8.1, 10, 2.2, F, 2, 'Military')
    luz(k, g, -2.0, T - 0.03, -8.1, 'Red', 8, 2.0, 0.4, 3)
    luz(k, g, 0.3, T - 0.03, -13.0, 'Flash', 9, 1.7, 0.25)
    luz(k, g, -5.8, T - 0.03, -13.0, 'Flash', 8, 1.4, 0.75, 7)
    luz(k, g, 6.0, T - 0.03, -13.0, 'Flash', 8, 1.5, 0.5, 4)
    spot('sombra', 0, F + 1.4, -11.8, 0, (18.4, 3.6, 10.8))
    spot('sombra', 0, y + 1.5, -4.5, 0, (17.2, 3.4, 8.2))
    toca(k, 0.4, -10.8, F)
    toca(k, 6.4, -10.8, F)
    toca(k, 0, -4.6, y)
    for i in range(3):
        with k.stand((-14.6, 13.6, 14.6)[i], (3.6, 4.4, -6.0)[i], (30, 200, 80)[i], 0.1):
            for a, b, c in (((-0.9, 0.0, -0.6), (0.9, 1.3, 0.6), 0), ((-0.9, 1.3, -0.6), (0.9, 0.0, 0.6), 1), ((0, 0.0, 0.9), (0, 1.4, -0.9), 2)): k.tube(a, b, 0.11, None, 4, 'Rust', smooth=False)
            k.solid(k.m, [(sx * 0.6, yy, sz * 0.6) for sx in (-1, 1) for yy in (0, 1.1) for sz in (-1, 1)])
    m.tube((-7.6, y + h + 0.7, -7.6), (-7.6, y + h + 8.4, -7.6), 0.09, 0.05, 8, 'MetalPlateDark', solid=True)
    for i in range(4): m.tube((-7.6 - 0.8 + 0.12 * i, y + h + 5.0 + i * 0.8, -7.6), (-7.6 + 0.8 - 0.12 * i, y + h + 5.0 + i * 0.8, -7.6), 0.025, None, 4, 'MetalPlateDark')
    acende(m, g, lambda q: q.blob((-7.6, y + h + 8.5, -7.6), 0.13, 'Red', 1))
    carcaca(k, -8.4, 9.6, 60, 'jipe', 'ClothKhaki', seed=201, falta=((0, 1),))
    carcaca(k, 8.8, 9.0, 250, 'caminhao', 'ClothKhaki', True, seed=202)
    carcaca(k, 1.4, 13.6, 170, 'carro', 'LabWhite', True, seed=203, tomba=180)
    for a, b in (((-6.4, 5.4), (-2.4, 6.4)), ((2.4, 6.4), (6.4, 5.4)), ((-15.4, -3.0), (-14.6, 0.6)), ((14.6, 0.6), (15.4, -3.0))): sandbags(k, a, b, 4)
    for i in range(9):
        a = math.radians(-60 + i * 15)
        x, z = math.sin(a) * 19.6, math.cos(a) * 19.6
        if abs(x) < 3: continue
        boneco(k, x, 0.0, z, math.degrees(a) + 180, 'pe', ('ClothRed', 'ClothNavy', 'ClothWhite', 'ClothYellow')[i % 4], 'ClothGray', i % 2 == 0, 1.0, i % 4 == 3)
    for x, z, a, c, s in ((-3.6, 3.4, 30, 'ClothKhaki', 1), (4.0, 10.4, 140, 'ClothKhaki', 2), (-11.6, -8.4, 220, 'HazmatSuit', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s, helmet='ClothOlive' if s < 3 else None)
    for i, (x, z, r) in enumerate(((-17.4, -9.0, 1.4), (17.6, -10.6, 1.7), (-16.4, 9.6, 0.9), (17.4, 9.0, 1.0), (12.6, -18.0, 1.2), (-12.4, -18.4, 1.0))): k.rock(x, 0.0, z, r, ('RedRock', 'Sandstone', 'RedRockDark')[i % 3], 400 + i)
    for i, (x, z, hh) in enumerate(((-18.4, 3.0, 4.6), (18.6, 3.6, 4.8))): dead_tree(k, x, z, hh, 26, math.degrees(math.atan2(x, z)), 'Soot', 205 + i, 5)
    for x, z in ((0, 9), (-11, 5), (11, 4), (-13, -7), (13, -12)): toca(k, x, z)
    spot('marca', 0, 0, -4.5, 0, (19, 0, 10.6), 'Concrete')
    assa(k, v, g, m)
    fecha('deserto_d_casamata', 'Casamata de Observação', 2)
    return [('geral', (22, 15, 25), (0, 1.5, -3), 23), ('frente', (1, 2.0, 21), (0, 2.4, -2), 18), ('sala', (8.0, 2.1, -4.0), (-1, 1.2, -1.6), 15, (3.4, 2.8, -4)), ('comando', (2.6, -2.2, -10.2), (-1.4, -3.0, -16), 15, (0.3, -1.4, -13)), ('corredor', (-8.0, -2.2, -8.1), (4, -2.8, -8.0), 16, (-2, -1.4, -8.1)), ('arsenal', (4.0, -2.2, -9.4), (7.4, -3.0, -16), 15, (6, -1.4, -13))]


def hangar():
    p = comeca('deserto')
    k, v, g, m = Kit('malha;hangar'), Kit('vidro;hangar'), Kit('brilho;hangar'), Kit('malha;marco')
    L0, L1, W, y = -17.0, 5.0, 11.0, 0.2
    laje(k, -W - 0.4, W + 0.4, L0 - 0.4, L1 + 1.0, y, 0.45, 'Concrete')
    n = 17
    arco = lambda zz, r: [(math.cos(math.pi * i / (n - 1)) * (W + r), y + math.sin(math.pi * i / (n - 1)) ** 0.82 * (9.0 + r), zz) for i in range(n)]
    seg = 10
    falhas = {(7, 10), (7, 11), (6, 11), (6, 10), (2, 4), (3, 4), (8, 5)}
    for s in range(seg):
        a, b = L0 + (L1 - L0) * s / seg, L0 + (L1 - L0) * (s + 1) / seg
        fo, fi = (arco(a, 0.0), arco(b, 0.0)), (arco(a, -0.16), arco(b, -0.16))
        for i in range(n - 1):
            if (s, i) in falhas: continue
            m.face([fo[0][i], fo[0][i + 1], fo[1][i + 1], fo[1][i]], 'Sandstone' if (i // 2 + s) % 5 else 'Rust', False)
            m.face([fi[0][i], fi[1][i], fi[1][i + 1], fi[0][i + 1]], 'MetalPlate', False)
    for s in range(seg + 1):
        zz = L0 + (L1 - L0) * s / seg
        m.path(arco(zz, -0.22), 0.13, 6, 'MetalPlateDark', smooth=False)
    for i in range(n - 1):
        a, b = arco(L0, 0.05), arco(L1, 0.05)
        q0, q1 = arco(L0, -0.4), arco(L1, -0.4)
        if i > 4 and i < 11: continue
        m.solid(Matrix(), [a[i], a[i + 1], b[i], b[i + 1], q0[i], q0[i + 1], q1[i], q1[i + 1]])
    for i in range(1, n - 1, 3): m.tube(arco(L0, -0.3)[i], arco(L1, -0.3)[i], 0.07, None, 5, 'MetalPlateDark')
    fundo = arco(L0 - 0.02, -0.05)
    for z, rev in ((L0 - 0.12, False), (L0 + 0.12, True)):
        pts = [(q[0], q[1], z) for q in fundo]
        m.face(pts if rev else pts[::-1], 'Sandstone' if not rev else 'MetalPlate')
    m.solid(Matrix(), [(sx * W * 0.96, yy, zz) for sx in (-1, 1) for yy in (0, 5) for zz in (L0 - 0.15, L0 + 0.15)] + [(sx * 5, 9, zz) for sx in (-1, 1) for zz in (L0 - 0.15, L0 + 0.15)])
    for s in (-1, 1):
        with m.frame(s * (W - 1.7), y, L1 + 0.45, 0, -s * 0):
            m.box((s * 0.2, 2.9, 0), (4.4, 5.8, 0.24), 'JumpOrange', bevel=0.03, solid=True)
            for i in range(4): m.box((s * 0.2, 0.9 + i * 1.4, 0.15), (4.2, 0.12, 0.08), 'Rust')
    frente = arco(L1, 0.0)
    m.path([(q[0], q[1], L1) for q in arco(L1, 0.05)], 0.22, 6, 'JumpOrange', smooth=False)
    letreiro(m, 'PROJETO 9', 0, 7.0, L1 + 0.34, 0, 0.8, 'EyeWhite', 'MetalPlateDark')
    k.box((0, 7.4, L1 + 0.1), (10.4, 0.2, 0.2), 'MetalPlateDark')
    from DEADZONE_ilha import wing, engine
    with k.frame(0.0, y + 2.5, -6.6, 180, 0, 0):
        ny = 18
        secoes = [(-8.6, 1.5, 0.2), (-7.6, 1.75, 0.05), (-3.0, 1.85, 0), (3.6, 1.85, 0), (6.2, 1.6, -0.05), (7.6, 1.0, -0.25), (8.3, 0.35, -0.4)]
        anel = lambda zz, r, d: [(math.cos(math.tau * i / ny) * r, math.sin(math.tau * i / ny) * r + d, zz) for i in range(ny)]
        for j in range(len(secoes) - 1):
            (za, ra, da), (zb, rb, db) = secoes[j], secoes[j + 1]
            pa, pb, qa, qb = anel(za, ra, da), anel(zb, rb, db), anel(za, ra - 0.1, da), anel(zb, rb - 0.1, db)
            for i in range(ny):
                if j == 1 and (i <= 2 or i >= 16): continue
                c = 'EyeWhite' if 0 < i < 9 else 'MetalLight'
                if j == 4 and i in (2, 3, 5, 6): c = 'CharLens'
                k.face([pa[i], pa[(i + 1) % ny], pb[(i + 1) % ny], pb[i]], c, True)
                k.face([qa[i], qb[i], qb[(i + 1) % ny], qa[(i + 1) % ny]], 'MetalPlateDark', True)
        for zz, r, d, s in ((-8.6, 1.5, 0.2, -1),):
            k.face([(p_[0], p_[1], p_[2]) for p_ in anel(zz, r, d)][::-1], 'MetalPlate')
            k.face([(p_[0], p_[1], p_[2] + 0.02) for p_ in anel(zz, r - 0.1, d)], 'MetalPlateDark')
        pp, qq = [anel(z_, r_, d_) for z_, r_, d_ in secoes[1:3]], [anel(z_, r_ - 0.1, d_) for z_, r_, d_ in secoes[1:3]]
        for i0 in (16, 3):
            for j in range(1):
                pts = [pp[j][i0], pp[j + 1][i0], qq[j + 1][i0], qq[j][i0]]
                k.face(pts, 'MetalPlateDark', False, True)
        for j in (0, 1):
            for i in (16, 17, 0, 1, 2): k.face([pp[j][i], pp[j][(i + 1) % ny], qq[j][(i + 1) % ny], qq[j][i]], 'MetalPlateDark', False, True)
        k.box((0, -0.95, -2.4), (2.9, 0.1, 11.0), 'MetalPlate', solid=True)
        for s in (-1, 1):
            with k.frame(s * 1.5, -0.7, 0.4, 0 if s > 0 else 180, 0, 0):
                if s > 0: wing(k, 7.4, 4.2, 1.8, 2.6 * 1, 0.34, False, 'EyeWhite', seed=3)
            k.solid(k.m, [(s * q, yy, zz) for q, zs in ((1.7, (-1.4, 2.8)), (8.6, (1.6, 3.4))) for yy in (-1.0, -0.4) for zz in zs]) if s > 0 else None
        with k.frame(-1.6, -0.7, 1.0, 180): wing(k, 2.4, 4.0, 3.2, 0.6, 0.34, True, 'EyeWhite', seed=9)
        for sx, zz in ((0, 6.0), (-1.2, -1.6), (1.2, -1.6)):
            k.tube((sx, -1.5, zz), (sx, -2.1, zz), 0.1, None, 8, 'MetalLight')
            with k.frame(sx, -2.12, zz, 90): wheel(k, 0.38, 0.28)
        fin = [[(s * 0.12 * w, 1.4 + t * 3.0, zz) for s, w, zz in ((0, 1, -5.6 - t * 1.4), (1, 1, -6.4 - t * 1.2), (1, 0.7, -7.8 - t * 0.7), (0, 1, -8.5 - t * 0.6), (-1, 0.7, -7.8 - t * 0.7), (-1, 1, -6.4 - t * 1.2))] for t in (0, 0.5, 1.0)]
        k.rings(fin, 'JumpOrange', (True, True))
        k.solid(k.m, [(math.cos(i * math.pi / 4) * 1.85, math.sin(i * math.pi / 4) * 1.85, zz) for i in range(5, 8) for zz in (-8.6, 6.4)] + [(sx * 1.6, -1.0, zz) for sx in (-1, 1) for zz in (-8.6, 6.4)])
        k.solid(k.m, [(sx * 1.6 + q, yy, zz) for sx in (-1,) for q in (0, -0.2) for yy in (-0.9, 1.0) for zz in (-8.6, 6.4)])
        k.solid(k.m, [(1.6 + q, yy, zz) for q in (0, 0.2) for yy in (-0.9, 1.0) for zz in (-2.9, 6.4)])
        k.solid(k.m, [(sx * 1.2, yy, zz) for sx in (-1, 1) for yy in (-1, 1.4) for zz in (3.8, 7.8)])
        k.solid(k.m, [(sx * 1.3, yy, zz) for sx in (-1, 1) for yy in (1.45, 1.8) for zz in (-8.0, 5.0)])
        piso = -0.9
        spot_at(k, 'sala', (0, piso, -2.6), 0, (2.0, 5, 8.0), 'Military')
        spot_at(k, 'caixa', (0, piso + 0.01, -7.0), 0, tag='nucleo')
        spot_at(k, 'luz', (0, 0.9, -4.0), 40, (8, 2.2, 3), 'ToxicGlow')
        acende(k, g, lambda q: q.box((0, 1.6, -4.0), (0.5, 0.05, 1.0), 'ToxicLight'))
        for i in range(2): crate(k, 0.75, 0.6 - i * 1.4, 4 * i, (0.7, 0.7, 0.8), 'HazmatSuit', piso, stripe='Black')
    P = y + 2.5 - 0.9
    escada_ate(k, -1.44, -2.2, 90, y, P, 1.6, 'MetalPlate', 'JumpOrange', (True, True))
    with k.frame(7.4, y + 1.2, 1.6, 30): engine(k)
    k.box((7.4, y + 0.1, 2.4), (1.6, 0.24, 2.2), 'MetalDark', (30, 0, 0), 0.03)
    MZ = y + 3.0
    laje(k, 5.6, 10.0, L0 + 0.2, -5.6, MZ, 0.2, 'PlankDark', teto='MetalDark')
    for x, z in ((5.8, -5.8), (5.8, -11.2), (5.8, -16.4), (9.6, -5.8), (9.6, -11.2)): k.box((x, (y + MZ) / 2 - 0.05, z), (0.2, MZ - y - 0.1, 0.2), 'MetalDark', solid=True)
    escada_ate(k, 8.8, -5.6, 180, y, MZ, 1.3, 'MetalPlate', 'MetalPlateDark')
    grade(k, (5.68, L0 + 0.3), (5.68, -5.7), MZ)
    grade(k, (5.7, -5.68), (8.1, -5.68), MZ)
    parede(k, (5.6, -11.0), (9.9, -11.0), 2.6, 0.12, [(1.6, 1.2, 0, 2.1, 'vao')], MZ, 'PlasterCream', 'PlasterCream', v=v)
    parede(k, (5.6, -5.7 - 0.0), (9.9, -5.7), 2.8, 0.14, [(1.0, 1.3, 0, 2.2, 'vao')], y, 'PlasterCream', 'PlasterMint', v=v)
    parede(k, (5.6, L0 + 0.2), (5.6, -5.7), 2.8, 0.14, [(4.0, 1.6, 0.9, 2.0, 'janela'), (8.4, 1.6, 0.9, 2.0, 'janela')], y, 'PlasterCream', 'PlasterMint', v=v)
    console(k, g, 8.0, y, L0 + 0.75, 0, 3.2, 41, 'LabTeal', True, 0.85)
    table(k, 6.6, y, -9.0, 90, 2.2, 0.8, color='LabWhite', loot=0.4)
    for i in range(3): k.tube((6.6, y + 0.86, -9.6 + i * 0.24), (6.6, y + 1.12, -9.6 + i * 0.24), 0.05, None, 7, ('ToxicDark', 'Glass', 'ClothRed')[i])
    caixa(k, 9.0, -13.6, -90, y)
    sala(k, 7.7, -11.0, 3.6, 9.6, y, 5)
    cama(k, 7.0, -15.8, 90, MZ, 'JumpOrange')
    table(k, 9.2, MZ, -12.6, 90, 1.8, 0.7, color='WoodDark', loot=0.2)
    caixa(k, 8.6, -16.2, 0, MZ)
    shelf(k, 9.3, MZ, -8.6, -90, 2.2, 1.8, seed=43)
    sala(k, 7.7, -13.8, 3.6, 5.0, MZ, 4, 'Office')
    sala(k, 7.2, -8.2, 3.0, 4.6, MZ, 3, 'Office')
    spot_at(k, 'covil', (-6.4, y, 0.4))
    luz(k, g, 7.7, y + 2.75, -11.0, 'Flash', 7, 1.5, 0.3)
    luz(k, g, -5.0, y + 7.6, -3.0, 'Flash', 15, 2.0, 0.74, 7)
    luz(k, g, 0.0, y + 8.4, -13.0, 'Red', 14, 2.2, 0.3, 2)
    caixa(k, -9.2, -14.6, 60, y)
    shelf(k, -9.4, y, -10.6, 90, 2.4, 2.0, seed=44)
    table(k, -9.2, y, -6.4, 90, 2.8, 0.8, color='PlankDark', loot=0.4)
    for i in range(3): barrel(k, -8.8 + 0.66 * (i % 2), -2.4 + 0.6 * (i // 2), i * 40, 'HullRed', y=y)
    empilhadeira(k, -7.6, 3.0, 150)
    paletes(k, -4.6, -15.4, 6, y, 3)
    caixote(k, -4.6, -15.4, 14, y + 0.45, 0.95)
    sala(k, -7.0, -7.6, 5.0, 14, y, 6, 'Garage')
    skeleton(k, -4.4, -2.0, 20, 'deitado', 'HazmatSuit', y, 45)
    skeleton(k, 3.8, 1.0, 200, 'deitado', 'LabWhite', y, 46)
    spot('sombra', 0, y + 3.0, -7.0, 0, (21, 8, 19))
    toca(k, -5.4, -12.6, y)
    toca(k, 3.6, -14.6, y)
    toca(k, 7.6, -9.0, MZ)
    for i in range(5):
        for s in (-1, 1): k.box((s * 3.6, 0.03, 8.0 + i * 3.2), (0.22, 0.05, 1.7), 'EyeWhite') if math.hypot(3.6, 8 + i * 3.2) < 22 else None
    carcaca(k, -8.8, 11.4, 24, 'caminhao', 'JumpOrange', seed=211)
    carcaca(k, 9.6, 10.2, 200, 'jipe', 'LabWhite', seed=212, falta=((0, 1),))
    cisterna(k, 14.6, 1.4, 172, 'LabWhite', 'JumpOrange', 213)
    mast(k, g, -5.6, 7.6, 160, 6.2)
    spot('luz', -5.4, 5.8, 8.0, 70, (15, 2.4, 2.0), 'Flash')
    sandbags(k, (4.4, 14.6), (8.4, 13.6), 4)
    sandbags(k, (-4.4, 14.8), (-7.6, 15.6), 4)
    puddle(k, g, 1.8, 8.6, 1.4, 71)
    for x, z, a, c, s in ((-1.8, 11.6, 30, 'ClothOlive', 1), (5.0, 7.4, 140, 'HazmatSuit', 2), (-13.0, 4.0, 220, 'ClothOlive', 3)): skeleton(k, x, z, a, 'deitado', c, seed=s, helmet='ClothOlive' if s != 2 else None)
    for i, (x, z, r) in enumerate(((-16.4, -8.0, 1.5), (15.8, -12.0, 1.6), (-15.0, 11.0, 0.9), (17.0, 9.6, 1.0))): k.rock(x, 0.0, z, r, ('RedRock', 'Sandstone', 'RedRockDark')[i % 3], 420 + i)
    for x, z in ((0, 12), (-13, 8), (13, 7), (-15, -4), (15, -6)): toca(k, x, z)
    spot('marca', 0, 0, -6, 0, (22, 0, 22), 'Sandstone')
    assa(k, v, g, m)
    fecha('deserto_d_hangar', 'Hangar do Projeto 9', 3)
    return [('geral', (24, 18, 28), (0, 2.5, -3), 23), ('frente', (3, 2.0, 21.6), (0, 4.4, -2), 18), ('dentro', (4.6, 2.4, 3.4), (-3, 2.6, -12), 14, (-5, 7, -3), (0, 7, -13)), ('aviao', (-6.6, 2.6, -1.6), (0, 2.4, -8), 15, (-5, 7, -3)), ('porao', (0.0, 3.0, -7.4), (0.2, 2.4, 0), 14, (0, 3.4, -5)), ('mezanino', (9.4, 4.9, -6.4), (6.4, 4.0, -12), 15, (7.6, 6, -8))]
