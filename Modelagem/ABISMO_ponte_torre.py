from ABISMO_ponte_vao import *

andar1, andar2, terraco = 6.8, 12.0, 17.0


def torre_meio():
    b = bloco('torremeio')
    X, Z = torre_x - 0.7, torre_z - 0.7
    fs = [furo(0, s * Z, 6.4, 0, 5.5, 'portal', larg=0.5, flecha=3.7) for s in (1, -1)]
    for s in (-1, 1):
        fs += [furo(s * X, 0.0, 1.5, andar2, andar2 + 2.5, 'arco'), furo(s * X, -3.4, 1.0, andar2 + 1.1, andar2 + 3.1, 'janela_arco'), furo(s * X, 3.4, 1.0, andar2 + 1.1, andar2 + 3.1, 'janela_arco')]
        fs += [furo(s * X, z, 1.1, andar1 + 1.0, andar1 + 3.4, 'janela') for z in (-3.6, 0, 3.6) if s < 0 or z != 0]
        fs += [furo(s * X, z, 0.24, 1.4, 2.8, 'seteira') for z in (-3.4, 0.4, 3.6)]
        for sx in (-1, 1): fs.append(furo(sx * 2.7, s * Z, 1.2, andar2 + 0.9, andar2 + 3.7, 'vitral'))
    fs.append(furo(-4.9, Z, 1.3, andar1, andar1 + 2.4, 'porta'))
    paredes(b, ret(-X, X, -Z, Z), 0, terraco, 1.4, fs, fora=[(7.0, 'forte'), (None, 'castelo')], dentro='sala', cunhal=1.1, seed=51, tampa=False)
    for y in (andar1 - 0.35, andar2 - 0.35): fita(b, ret(-torre_x, torre_x, -torre_z, torre_z), y, 0.34, 0.16, 'CastleStoneLight', True, 'd')
    for s, portas in ((-1, [(-4.9, 1.3)]), (1, [(4.85, 1.3), (-3.4, 1.3)])):
        a, c = ((-3.75, -5.6), (-3.75, 5.6)) if s < 0 else ((3.75, 5.6), (3.75, -5.6))
        muro(b, a, c, 0, andar1 - 0.35, 0.7, [((z + 5.6) if s < 0 else (5.6 - z), w, 0.0, 2.4, 'porta') for z, w in portas], fora='castelo', dentro='castelo', seed=60 + s, tampa=False)
    berco(b, -3.4, 3.4, -5.6, 5.6, 2.5, 3.4, 'z', 'CastleStoneDark', 'CastleStoneLight', 8, 2.8)
    laje(b, -6.2, -4.1, -5.6, 5.6, 0.0, 0.5, 'CastleStoneDark', piso='laje', seed=5)
    laje(b, 4.1, 6.2, -5.6, 5.6, 0.0, 0.5, 'CastleStoneDark', furos=[(4.15, 5.85, -0.35, 4.15)], piso='laje', seed=6)
    laje(b, -4.1, 4.1, -torre_z, torre_z, 0.0, 0.5, 'CastleStoneDark', piso='rua', seed=7)
    escada(b, -5.15, -4.2, 0, 0, andar1, 1.9, 'CastleStone', 'CastleStoneDark', espelho=0.23, piso=0.28, cheia=True)
    escada(b, 5.0, 4.15 - 15 * 0.3, 0, galeria, 0, 1.6, 'CastleStone', 'CastleStoneDark', (None, None), espelho=0.221, cheia=False)
    gradil(b, (4.2, -0.35), (6.2, -0.35), 0)
    laje(b, -6.25, 6.25, -5.65, 5.65, andar1, 0.4, 'CastleStoneDark', furos=[(-6.15, -4.15, 1.0, 4.2)], piso='laje', seed=8)
    gradil(b, (-4.15, 4.2), (-4.15, 1.0), andar1)
    gradil(b, (-4.15, 1.0), (-6.2, 1.0), andar1)
    escada(b, 5.3, -4.0, 0, andar1, andar2, 1.7, 'CastleStoneLight', 'CastleStone', ('ferro', None), cheia=False)
    laje(b, -6.25, 6.25, -5.65, 5.65, andar2, 0.4, 'PlankDark', furos=[(4.4, 6.3, 0.2, 3.8)], piso='tabua', teto='WoodDark', seed=9)
    vigamento(b, -6.25, 4.3, -5.65, 5.65, andar2 - 0.4, 'z', 2.1)
    gradil(b, (4.4, 3.8), (4.4, 0.2), andar2, cor='WoodDark')
    gradil(b, (4.4, 0.2), (6.2, 0.2), andar2, cor='WoodDark')
    escada(b, -5.3, 4.0, 180, andar2, terraco, 1.7, 'WoodLight', 'WoodDark', (None, 'madeira'), cheia=False)
    casca = ret(-torre_x, torre_x, -torre_z, torre_z)
    matacaes(b, casca, terraco, 0.75, 1.2, 1.15, 0.44)
    laje(b, -torre_x - 0.75, torre_x + 0.75, -torre_z - 0.75, torre_z + 0.75, terraco + 0.22, 0.42, 'CastleStoneDark', furos=[(-6.25, -4.4, -3.5, 0.1)], piso='laje', seed=10, teto='CastleStone')
    ameias(b, casca, terraco + 0.22, 0.45, 0.5, merlao=1.3, vao=0.85, seed=11)
    y = terraco + 0.22
    gradil(b, (-4.4, -3.5), (-4.4, 0.1), y)
    gradil(b, (-6.2, 0.1), (-4.4, 0.1), y)
    sino(b, 1.2, y, 0)
    for i, (sx, sz) in enumerate(((1, 1), (-1, 1), (-1, -1), (1, -1))): guarita(b, sx * (torre_x + 0.2), y - 0.2, sz * (torre_z + 0.2), 1.45, 3.0, 8, 0, seed=70 + i, pe=3.4, portas=(math.degrees(math.atan2(-sx, -sz)),), bandeira='CastleBanner' if i == 1 else None)
    for s in (-1, 1):
        sacada(b, s * torre_x, andar2, 0, 90 * s, 4.2, 1.7)
        with b.frame(0, 0, s * torre_z, 0 if s > 0 else 180):
            escudo(b, 0, andar2 + 2.4, 0.06, 0, 1.9)
            for q in (-1, 1):
                if s > 0 and q < 0: continue
                estandarte(b, q * 5.1, andar2 - 0.7 if q * s > 0 or s < 0 else andar2 - 1.2, 0, 0, 1.5, 5.6, seed=5 + q)
            for q in (-1, 1): tocha(b, q * 4.3, 3.0, 0.02, 0, 12, seed=q + 3)
    luz(b, 0, 4.6, 0, 'TorchGlow', 12, 1.8, 0.1)
    return b


def sino(b, x, y, z):
    r, h = 2.45, 4.6
    with b.frame(x, y, z):
        for i in range(2): b.k.tijolo(-r - 0.7 + i * 0.3, i * 0.18, -r - 0.7 + i * 0.3, r + 0.7 - i * 0.3, (i + 1) * 0.18, r + 0.7 - i * 0.3, 'CastleStone' if i else 'CastleStoneDark', sem='b')
        b.solido(-r - 0.4, 0, -r - 0.4, r + 0.4, 0.36, r + 0.4)
        paredes(b, ret(-r, r, -r, r), 0.36, h, 0.55, [furo(px, pz, 3.1, 0.36, 4.1, 'ogiva', ornado=True, larg=0.26) for px, pz in ((0, r), (0, -r), (r, 0), (-r, 0))], fora='castelo', dentro='castelo', cunhal=0.6, seed=81)
        fita(b, ret(-r - 0.28, r + 0.28, -r - 0.28, r + 0.28), h + 0.1, 0.36, 0.28, 'CastleStoneLight', True, 'k')
        piramide(b, -r - 0.3, r + 0.3, -r - 0.3, r + 0.3, h + 0.46, 9.5, 'ardosia', 0.4, seed=82, bandeira='CastleBanner')
        b.marca('movel', 'cast_sino', 0, h - 0.4, 0, 0, 4, 15, 300)
        b.casco([(math.cos(math.tau * i / 8) * 0.95, h - 0.9 + v, math.sin(math.tau * i / 8) * 0.95) for i in range(8) for v in (0, -1.6)])
