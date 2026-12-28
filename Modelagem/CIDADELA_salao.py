from CIDADELA_planta import *

passeio = 35.9
vaos_nave = [frente_z - 1.0 - 4.1 * (i + 0.5) + 0.35 for i in range(5)]


def arcos_nave(lado):
    b = bloco('salao')
    x = lado * nave_x
    a, c = ((x, cruzeiro_z), (x, frente_z)) if lado < 0 else ((x, frente_z), (x, cruzeiro_z))
    L = frente_z - cruzeiro_z
    em = lambda z: z - cruzeiro_z if lado < 0 else frente_z - z
    furos = []
    for z in vaos_nave:
        furos.append(dict(c=em(z), w=3.0, lo=nobre, hi=nobre + 5.5, tipo='ogiva', larg=0.24))
        furos.append(dict(c=em(z), w=2.7, lo=n1, hi=n1 + 5.0, tipo='ogiva', larg=0.2))
        furos.append(dict(c=em(z), w=1.5, lo=27.4, hi=32.6, tipo='vitral'))
    muro(b, a, c, alto - 0.4, nave_topo - alto + 0.4, 0.9, furos, fora=[(27, 'nave'), (None, 'paredao')], dentro='nave', seed=101 + lado)
    for i in range(6):
        z = frente_z - 1.0 - 4.1 * i + 0.35
        if z > frente_z - 0.7: z = frente_z - 0.85
        with b.frame(x - lado * 0.45, 0, z, -90 * lado):
            b.k.tube((0, nobre + 0.3, 0.02), (0, 27.2, 0.02), 0.3, 0.27, 8, 'CastleStoneLight', (False, False))
            b.d.tube((0, nobre, 0.02), (0, nobre + 0.42, 0.02), 0.46, 0.36, 8, 'CastleStone', (False, True))
            for y in (n1 - 0.4, 22.4): b.d.tube((0, y, 0.02), (0, y + 0.3, 0.02), 0.4, None, 8, 'CastleStone')
            b.d.tube((0, 26.6, 0.02), (0, 27.3, 0.02), 0.3, 0.52, 8, 'CastleStoneLight', (True, True))
    for y, h, s in ((n1 - 0.42, 0.3, 0.14), (22.3, 0.34, 0.18), (26.9, 0.22, 0.12)):
        with b.frame(x - lado * 0.45, y, (frente_z + cruzeiro_z) / 2, -90 * lado): b.d.tijolo(-L / 2, 0, 0, L / 2, h, s, 'CastleStone', sem='ted')
    for z in vaos_nave:
        with b.frame(x, n1, z, -90 * lado):
            if z != vaos_nave[0]: balaustrada(b, [(-1.35, 0.1), (1.35, 0.1)], 0)
            else: balaustrada(b, [(-1.35, 0.1), (-0.55, 0.1)] if lado > 0 else [(0.55, 0.1), (1.35, 0.1)], 0)
            b.d.pol([(-0.9, 7.2, 0.462), (0.9, 7.2, 0.462), (0.9, 9.2, 0.462), (0, 10.4, 0.462), (-0.9, 9.2, 0.462)], 'CastleStone')
            aro_faixa(b.d, [(-0.9, 7.2), (-0.9, 9.2), (0, 10.4), (0.9, 9.2), (0.9, 7.2)], 0.45, 0.16, 0.08, 'CastleStoneLight')
    for i in range(1, 5):
        z = frente_z - 1.0 - 4.1 * i + 0.35
        with b.frame(x - lado * 0.45, 0, z, -90 * lado):
            estandarte(b, 0, 26.0, 0.3, 0, 1.25, 7.6, 'CastleBanner' if i % 2 else 'CastleRoof', seed=i + (3 if lado > 0 else 0), rasgado=0.12, camada='m')
            tocha(b, 0, nobre + 2.7, 0.33, 0, 9, seed=i)


def abobadas():
    b = bloco('salao')
    for i, z in enumerate(vaos_nave):
        if i == 4: continue
        abobada(b, -nave_x + 0.45, nave_x - 0.45, z - 2.05, z + 2.05, 27.2, 7.4, 'FloorTile', 'CastleStone', 4, 'AgedGold', bordas=False)
    for i in range(6):
        z = frente_z - 1.0 - 4.1 * i + 0.35
        if i > 4: continue
        z = min(z, frente_z - 0.7)
        nervura(b, [(px, 27.2 + py - 0.02, z) for px, py in curva_arco('ogiva', (nave_x - 0.45) * 2, 7.4, 6)], 0.46, 0.34, 'CastleStone')
    rng = random.Random(9)
    z = vaos_nave[4]
    for sx, sz in ((-1, 1), (1, 1)):
        nervura(b, [((nave_x - 0.45) * sx * (1 - t), 27.2 + 7.4 * h, z + 2.05 * sz * (1 - t)) for t, h in ((0, 0), (0.12, 0.33), (0.25, 0.56), (0.36, 0.7 if sx < 0 else 0.68))], 0.24, 0.24, 'CastleStone')
    telhado(b, -nave_x - 0.45, nave_x + 0.45, cruzeiro_z - 0.4, frente_z + 0.55, nave_topo, 10.0, 'z', oitoes=None, falhas=[(1, 5.6, 5.2, 4.0, 9.4)], seed=4, abas=(True, False), beiral=0.12)
    vigamento(b, -nave_x, nave_x, cruzeiro_z, frente_z - 0.5, nave_topo + 0.1, 'z', 3.6, 0.35, 0.3, mestre=False)


def fachada():
    b = bloco('salao_frente')
    z = frente_z
    furos = [dict(c=nave_x + 1.0, w=4.8, lo=nobre, hi=nobre + 7.0, tipo='portal', larg=0.6, chave='AgedGold'), dict(c=nave_x + 1.0, w=6.4, lo=28.2, hi=34.6, tipo='rosacea')]
    muro(b, (-nave_x - 1.0, z), (nave_x + 1.0, z), alto - 0.4, nave_topo - alto + 0.4, 1.2, furos, fora=[(16, 'castelo'), (None, 'paredao')], dentro='nave', seed=111)
    oitao(b, 0, z, 0, nave_x * 2 + 2.0, nave_topo, 11.4, 1.2, 'paredao', 'liso', [(0, 1.5, 2.6, 6.2, 'janela')], 7)
    for s in (1, -1):
        p = [(s * (nave_x + 1.6), nave_topo - 0.5, z - 0.8), (s * (nave_x + 1.6), nave_topo - 0.5, z + 0.8), (0, nave_topo + 11.7, z + 0.8), (0, nave_topo + 11.7, z - 0.8)]
        b.k.quad(*(p if s > 0 else p[::-1]), 'CastleStoneLight')
        q = [(s * (nave_x + 1.6), nave_topo - 0.95, z + 0.8), (0, nave_topo + 11.2, z + 0.8), (0, nave_topo + 11.7, z + 0.8), (s * (nave_x + 1.6), nave_topo - 0.5, z + 0.8)]
        b.k.quad(*(q if s > 0 else q[::-1]), 'CastleStoneLight')
        for i in range(1, 6):
            t = i / 6
            remate_folha(b, s * (nave_x + 1.6) * (1 - t), nave_topo - 0.5 + 12.2 * t, z, 0.55)
    remate(b, 0, nave_topo + 11.7, z, 2.4, 'AgedGold')
    for y in (n1 + 1.4, 24.2):
        with b.frame(0, 0, z + 0.6): b.d.tijolo(-nave_x + 0.9, y, 0, nave_x - 0.9, y + 0.34, 0.24, 'CastleStoneLight', sem='ted')
    for i in range(5):
        x = (i - 2) * 2.3
        with b.frame(x, 18.0, z + 0.58):
            f = dict(tipo='ogiva', w=1.3, lo=0.0, hi=4.6, flecha=1.1, c=0)
            b.d.pol([(u, v, 0.02) for u, v in reversed(caminho_vao(f, 4))], 'CastleStoneDark')
            aro_faixa(b.d, caminho_vao(f, 4), 0.0, 0.2, 0.26, 'CastleStoneLight')
            b.d.tijolo(-0.55, 0, 0, 0.55, 0.3, 0.55, 'CastleStoneLight', sem='bt')
            estatua(b, 0, 0.3, 0.24, 0, 1.55, ('espada', 'lanca', 'lume', 'lanca', 'espada')[i], 'CastleStoneLight' if i != 2 else 'AgedGold', base=False, camada='d', quebrada=i == 3)
    estandarte(b, -4.6, 17.2, z + 0.62, 0, 1.5, 6.4, 'CastleBanner', seed=3)
    estandarte(b, 4.6, 17.2, z + 0.62, 0, 1.5, 6.4, 'CastleBanner', seed=5, rasgado=0.15)
    degraus(b, 0, z + 0.55, 0, 5.6, alto, nobre, 0.5)
    for s in (-1, 1): braseiro(b, s * 4.9, alto, z + 2.2, 1.15, 13)
    folhas_portao(b, 0, nobre, z - 0.75, 180, 4.7, 6.9, 84, tipo='reto', cor='WoodDark', ferro='AgedGoldDark')
    b.k.pol([(u, v, z - 0.5) for u, v in ((-2.4, nobre + 6.9), (2.4, nobre + 6.9), (2.4, nobre + 7.1), (-2.4, nobre + 7.1))], 'WoodDark')
    for s in (-1, 1):
        cx, cz, r, t = s * 9.9, z + 2.2, 2.75, 0.6
        q = lambda a: a
        fs = [dict(furo(0, 0, 1.35, nobre, nobre + 2.5, 'porta'), ang=180), dict(furo(0, 0, 1.3, n1, n1 + 2.4, 'arco'), ang=180), dict(furo(0, 0, 1.3, passeio, passeio + 2.4, 'arco'), ang=180)]
        for y in (13.4, 20.0, 26.0, 32.0): fs.append(dict(furo(0, 0, 0.5, y, y + 2.0, 'janela'), ang=0 if (y in (13.4, 26.0)) else s * 90))
        torre(b, cx, cz, r, alto - 0.4, 40.0, t, 8, 0, fs, fora=[(16, 'castelo'), (None, 'paredao')], dentro='sala', topo='cone', frisos=(15.4, 24.4, 35.6), h_telhado=10.5, seed=70 + s, pe=dict(alto=1.6, sai=0.45, fundo=0.4))
        voltas = escada_torre(b, cx, cz, r - t, [nobre, n1, passeio], sentido=s, porta=180)
        piso_redondo(b, cx, cz, r - 0.3, nobre, 0.5, 'CastleStoneDark', 16)
        luz(b, cx, nobre + 3, cz - 0.8, 'TorchGlow', 7, 1.4, 0.12)
        luz(b, cx, n1 + 3, cz - 0.8, 'TorchGlow', 7, 1.4, 0.12)
    laje(b, -nave_x, nave_x, 2.7, z - 0.5, n1, 0.4, 'CastleStoneDark', teto='CastleStone', piso='lajota')
    balaustrada(b, [(-nave_x + 0.4, 2.8), (nave_x - 0.4, 2.8)], n1)
    for x in (-4.6, 0, 4.6): b.k.tijolo(x - 0.2, n1 - 1.0, 2.75, x + 0.2, n1 - 0.4, z - 0.5, 'CastleStoneLight', sem='c')
    for s in (-1, 1): coluna(b, s * 4.7, 3.0, nobre, n1 - 0.4, 0.3)


def remate_folha(b, x, y, z, s=0.5):
    k = b.d
    k.tube((x, y - 0.1, z), (x, y + s, z), s * 0.16, s * 0.08, 5, 'CastleStoneLight', (False, False))
    k.blob((x, y + s * 1.05, z), s * 0.36, 'CastleStoneLight', 0)


def naves_laterais():
    x0 = lado_x
    for lado in (-1, 1):
        b = bloco('salao_o' if lado < 0 else 'salao_l')
        a, c = ((-x0, fundo_z), (-x0, frente_z)) if lado < 0 else ((x0, frente_z), (x0, fundo_z))
        em = lambda z: z - fundo_z if lado < 0 else frente_z - z
        furos = [dict(c=em(1.2), w=1.3, lo=nobre + 1.4, hi=nobre + 4.9, tipo='janela'), dict(c=em(-2.6), w=1.6, lo=nobre, hi=nobre + 2.7, tipo='porta', timpano=True), dict(c=em(-7.4), w=1.3, lo=nobre + 1.4, hi=nobre + 4.9, tipo='janela'), dict(c=em(-11.6), w=1.3, lo=nobre + 1.4, hi=nobre + 4.9, tipo='janela')]
        furos += [dict(c=em(1.2), w=1.2, lo=n1 + 1.2, hi=n1 + 4.4, tipo='janela'), dict(c=em(-3.6), w=1.2, lo=n1 + 1.2, hi=n1 + 4.4, tipo='janela'), dict(c=em(-9.0), w=1.5, lo=n1, hi=n1 + 2.6, tipo='arco')]
        for z in (-18.4, -22.3, -26.2): furos.append(dict(c=em(z), w=2.0, lo=nobre + 2.6, hi=nobre + 11.0, tipo='vitral'))
        muro(b, a, c, alto - 0.4, 22.0 - alto + 0.4, 0.9, furos, fora=[(15, 'castelo'), (None, 'paredao')], dentro='nobre', seed=121 + lado)
        xf = lado * (nave_x + 1.0)
        a, c = ((lado * x0, frente_z), (xf, frente_z)) if lado < 0 else ((xf, frente_z), (lado * x0, frente_z))
        porta = 3.1 if lado < 0 else 1.5
        muro(b, a, c, alto - 0.4, 22.0 - alto + 0.4, 0.9, [(porta, 1.35, nobre, nobre + 2.5, 'vao'), (porta, 1.3, n1, n1 + 2.4, 'vao')], fora=[(15, 'castelo'), (None, 'paredao')], dentro='nobre', seed=131 + lado)
        a, c = ((lado * nave_x, fundo_z), (lado * x0, fundo_z)) if lado < 0 else ((lado * x0, fundo_z), (lado * nave_x, fundo_z))
        muro(b, a, c, alto - 0.4, 24.0 - alto + 0.4, 0.9, [dict(c=2.8, w=2.0, lo=nobre + 3.6, hi=nobre + 11.0, tipo='vitral')], fora='paredao', dentro='nobre', seed=141 + lado)
        q0, q1 = sorted((lado * (nave_x - 0.4), lado * (x0 - 0.4)))
        laje(b, q0, q1, cruzeiro_z + 0.2, frente_z - 0.4, n1, 0.4, 'CastleStoneDark', teto='CastleStone', piso='lajota', seed=3 + lado)
        with b.frame(0, n1, cruzeiro_z + 0.2, 180): balaustrada(b, [(lado * -(x0 - 0.5), 0.0), (lado * -(nave_x + 0.4), 0.0)], 0)
        for i, z in enumerate(vaos_nave):
            abobada(b, q0 + (0.85 if lado > 0 else 0.0), q1 - (0.85 if lado < 0 else 0.0), z - 2.05, z + 2.05, nobre + 3.6, 1.95, 'CastleStone', 'CastleStoneLight', 3, None, bordas=False)
            if any(abs(z + 2.05 - zc) < w / 2 + 0.4 for zc, w in ((1.2, 1.3), (-2.6, 1.6), (-7.4, 1.3), (-11.6, 1.3))): continue
            nervura(b, [(lado * (nave_x + 0.45 + 2.4) + px, nobre + 3.6 + py, z + 2.05) for px, py in curva_arco('ogiva', 4.7, 1.95, 4)], 0.36, 0.26, 'CastleStoneLight')
            with b.frame(lado * (x0 - 0.45), 0, z + 2.05, -90 * lado): pilastra(b, 0, 0, 0, nobre, nobre + 3.7, 0.5, 0.2, camada='d')
        for z in vaos_nave[::2]: luz(b, lado * (nave_x + 2.8), nobre + 3.4, z, 'TorchGlow', 8.5, 1.5, 0.1)
        for z in vaos_nave[1::2]: lanterna(b, lado * (nave_x + 2.8), nobre + 3.6, z, 0, 'teto', alcance=8.5, haste=1.6)
        p = [(lado * (x0 + 0.8), 21.8, cruzeiro_z - 15.8), (lado * (x0 + 0.8), 21.8, frente_z), (lado * (nave_x + 0.44), 26.2, frente_z), (lado * (nave_x + 0.44), 26.2, cruzeiro_z - 15.8)]
        agua(b, *(p if lado < 0 else [p[1], p[0], p[3], p[2]]), 'ardosia', 0.2, seed=8 + lado)
        for z, s in ((frente_z, 1), (fundo_z, -1)):
            f = [(lado * (nave_x + 0.4), 22.0, z + s * 0.45), (lado * (x0 + 0.45), 22.0, z + s * 0.45), (lado * (nave_x + 0.4), 26.0, z + s * 0.45)]
            b.k.tri(*(f if lado * s > 0 else f[::-1]), 'CastleStone')
            f = [(px, py, z - s * 0.45) for px, py, _ in f]
            b.k.tri(*(f if lado * s < 0 else f[::-1]), 'CastleStoneLight')
        fita(b, [(lado * x0, fundo_z), (lado * x0, frente_z)] if lado < 0 else [(lado * x0, frente_z), (lado * x0, fundo_z)], n1 - 0.4, 0.3, 0.16, 'CastleStoneLight', False, 'd', desl=0.45)
        degraus(b, lado * (x0 + 0.42), -2.6, 90 * lado, 2.0, alto, nobre)
        for z in (3.6, -5.6): contraforte(b, lado * (x0 + 0.45), z, 90 * lado, alto - 0.3, 20.6, 1.1, 1.3, 3, 'castelo', seed=int(z * 10))
        for z in (3.6, -5.6, -13.6): arcobotante(b, (lado * (x0 + 0.6), 21.4, z), (lado * (nave_x + 0.5), 30.4, z), 0.55, 0.6, 0.4)
        for i, zz in enumerate((3.4, -4.9, -9.5)):
            with b.frame(lado * (x0 - 0.5), nobre, zz, -90 * lado): armadura(b, 0, 0, 0.3, 0, 1.05, ('alabarda', 'espada', 'lanca')[i], 'CastleBanner', aceso=False, seed=i)


def cruzeiro():
    b = bloco('cupula')
    zc, r = trono_z, 7.4
    for lado in (-1, 1):
        x = lado * nave_x
        a, c = ((x, fundo_z), (x, cruzeiro_z)) if lado < 0 else ((x, cruzeiro_z), (x, fundo_z))
        muro(b, a, c, alto - 0.4, nave_topo - alto + 0.4, 0.9, [dict(c=7.7, w=10.2, lo=nobre, hi=nobre + 14.6, tipo='ogiva', flecha=7.2, larg=0.5), dict(c=7.7, w=2.6, lo=27.6, hi=34.4, tipo='vitral')], fora=[(26, 'nave'), (None, 'paredao')], dentro='nave', seed=151 + lado)
        for z in (cruzeiro_z + 0.2, fundo_z + 0.7): coluna(b, x - lado * 0.5, z, nobre, 27.2, 0.62, feixe=True, solido=True)
    furos = [dict(c=nave_x + (i - 1) * 3.9, w=1.9, lo=nobre + (6.6 if i != 1 else 7.6), hi=33.4 if i == 1 else 30.6, tipo='vitral' if i != 2 else 'quebrada', falta=0.6) for i in range(3)]
    furos.append(dict(c=nave_x + 5.4, w=1.3, lo=nobre, hi=nobre + 2.4, tipo='arco'))
    muro(b, (nave_x, fundo_z), (-nave_x, fundo_z), alto - 0.4, nave_topo - alto + 0.4, 0.9, furos, fora=[(15, 'castelo'), (None, 'paredao')], dentro='nave', seed=161, pontas=(0.45, 0.45))
    muro(b, (-nave_x, cruzeiro_z), (nave_x, cruzeiro_z), nobre + 13.0, nave_topo - nobre - 13.0, 0.9, [dict(c=nave_x, w=12.6, lo=nobre + 13.0, hi=34.4, tipo='ogiva', flecha=8.0, larg=0.5)], fora='nave', dentro='nave', seed=171)
    oct_ = poligono(0, zc, r / math.cos(math.pi / 8), 8)
    for sx in (-1, 1):
        for sz in (-1, 1):
            canto = (sx * nave_x, zc + sz * 7.7)
            p, q = (sx * nave_x, zc + sz * 3.1), (sx * 3.1, zc + sz * 7.7)
            f = [(p[0], nave_topo - 0.2, p[1]), (canto[0], nave_topo - 5.4, canto[1]), (q[0], nave_topo - 0.2, q[1])]
            b.k.tri(*(f if sx * sz > 0 else f[::-1]), 'CastleStone')
            g = [(p[0], nave_topo, p[1]), (q[0], nave_topo, q[1]), (canto[0], nave_topo, canto[1])]
            b.k.tri(*(g if sx * sz > 0 else g[::-1]), 'CastleStoneDark')
            b.casco([(u, y, w) for u, w in (p, q, canto) for y in (nave_topo - 0.4, nave_topo)])
    fj = [dict(furo(*ponto_em(0, zc, a, r - 0.35), 1.5, 37.2, 40.6, 'vitral')) for a in range(135, 360, 45)]
    paredes(b, poligono(0, zc, (r - 0.1) / math.cos(math.pi / 8), 8), nave_topo - 0.2, 5.2, 0.8, fj, fora='paredao', dentro='nave', seed=181, ruinas={7: [(0, 5.2), (0.4, 3.6), (1, 1.6)], 0: [(0, 1.0), (0.2, 0.1), (0.8, 0.1), (1, 1.4)], 1: [(0, 2.4), (0.6, 4.6), (1, 5.2)]})
    fita(b, poligono(0, zc, (r + 0.3) / math.cos(math.pi / 8), 8), nave_topo - 0.1, 0.4, 0.22, 'CastleStoneLight')
    perfil = [(r + 0.5, 41.0), (r * 0.94, 44.2), (r * 0.76, 47.4), (r * 0.48, 50.0), (r * 0.18, 51.6)]
    inteiro = {0: 0, 1: 0, 2: 1, 3: 4, 4: 4, 5: 4, 6: 4, 7: 2}
    rng = random.Random(12)
    for i in range(8):
        a0, a1 = (i - 0.5) * 45, (i + 0.5) * 45
        for j, ((ra, ya), (rc, yc)) in enumerate(zip(perfil, perfil[1:])):
            if j >= inteiro[i]: break
            u0, u1 = a0, a1
            if j == inteiro[i] - 1 and inteiro[i] < 4: u0, u1 = (a0 + 24, a1) if i < 4 else (a0, a1 - 20)
            p = [(*ponto_em(0, zc, a, q), y) for a, q, y in ((u0, ra, ya), (u1, ra, ya), (u1, rc, yc), (u0, rc, yc))]
            agua(b, *[(x, y, z) for x, z, y in p], 'ardosia', 0.42, 'nave', seed=i * 9 + j, fiada=0.8)
        a = math.radians(a0)
        if i in (3, 4, 5, 6, 7): nervura(b, [(math.sin(a) * (q - 0.45), y - 0.1, zc + math.cos(a) * (q - 0.45)) for q, y in perfil[:5 if i != 3 else 4]], 0.4, 0.3, 'CastleStone', 'k')
    b.k.tube((-0.5, 51.3, zc - 0.6), (-0.5, 53.6, zc - 0.6), 1.2, 0.9, 8, 'CastleStoneLight')
    cone(b, -0.5, 53.5, zc - 0.6, 1.1, 3.4, 8, 'ardosia', 0.3)
    cristal_grande(b, (1.4, 7.8, -28.0), (6.2, 66.0, -13.2), 2.3, n=8, seed=5)
    for i, (p, q, g) in enumerate((((4.4, 8.8, -27.6), (9.4, 30.0, -23.0), 1.1), ((-3.0, 8.8, -28.4), (-7.0, 27.0, -26.4), 1.0), ((4.0, 8.8, -26.0), (6.8, 19.0, -21.0), 0.7), ((-4.4, 9.0, -28.6), (-9.0, 18.6, -28.0), 0.62), ((5.8, 9.0, -28.4), (11.0, 19.0, -27.4), 0.66), ((3.6, 47.0, -17.0), (9.6, 55.0, -11.0), 0.62), ((2.6, 46.0, -18.0), (-1.8, 57.0, -12.0), 0.66))): cristal_grande(b, p, q, g, n=6, seed=20 + i)
    luz(b, 0.5, 15.5, -23.4, 'LumeCyan', 24, 4.2, 0.04, 0.5)
    luz(b, 3.6, 30, -20.0, 'LumeBlue', 26, 3.6, 0.04, 0.5)
    luz(b, 5.6, 56, -14.5, 'LumeCyan', 30, 3.6, 0.03, 0.4)
    som(b, 1.0, 13, -26, 'CrystalHum', 26, 0.5)


sopro = (-3.2, nobre, -18.4)


def passeios():
    b = bloco('salao_frente')
    for lado in (-1, 1):
        q0, q1 = sorted((lado * (nave_x + 0.35), lado * (nave_x + 2.0)))
        laje(b, q0, q1, cruzeiro_z - 0.6, 3.0, passeio, 0.35, 'CastleStoneDark', piso='lajota', seed=60 + lado)
        w0, w1 = sorted((lado * (nave_x + 0.35), lado * (nave_x + 3.9)))
        laje(b, w0, w1, 3.0, frente_z - 0.2, passeio, 0.35, 'CastleStoneDark', piso='lajota', seed=62 + lado)
        linha = [(lado * (nave_x + 2.0), cruzeiro_z - 0.6), (lado * (nave_x + 2.0), 3.0), (lado * (nave_x + 3.9), 3.0), (lado * (nave_x + 3.9), frente_z - 0.3)]
        if lado > 0: linha = linha[::-1]
        ameias(b, linha, passeio, -0.2, 0.36, 0.95, 0.65, 1.0, 0.8, fechado=False, seed=9 + lado, falhas=0.08, friso=False)
        parede_ = [(lado * (nave_x + 0.45), cruzeiro_z), (lado * (nave_x + 0.45), 3.0)]
        matacaes(b, parede_ if lado < 0 else parede_[::-1], passeio - 0.32, 1.45, 1.5, 2.0, 0.4, fechado=False)
        lanterna(b, lado * (nave_x + 1.7), passeio + 2.6, -4.0, 90 * lado, 'poste', alcance=10)
        with b.frame(lado * (nave_x + 2.1), passeio - 0.2, 4.4, 90 * lado): b.k.pol([(-1.2, 0, 0), (1.2, 0, 0), (1.2, -2.4, -1.7), (-1.2, -2.4, -1.7)][::-1], 'CastleStoneLight')
        posto(b, lado * (nave_x + 1.0), passeio, -9.0, 0, 'arqueiro_oco', 9)
    c = bloco('cupula')
    for de, ate, r0, r1, sobe in ((94, 294, 5.5, 6.95, 0), (346, 406, 5.5, 6.95, 0), (286, 354, 6.35, 7.3, 0.02), (28, 112, 6.45, 7.3, 0.02)):
        m = max(1, round((ate - de) / 20))
        for i in range(m): setor(c, 0, trono_z, r0, r1, de + (ate - de) * i / m, de + (ate - de) * (i + 1) / m, nave_topo + sobe, 0.45, 'CastleStoneDark', teto='CastleStone', lados='d' + ('a' if i == 0 else '') + ('b' if i == m - 1 else ''))
    corrente(c, *sopro, 2.1, 28.6)
    c.g.pol([(sopro[0] + math.sin(math.tau * i / 12) * 1.5, nobre + 0.03, sopro[2] + math.cos(math.tau * i / 12) * 1.5) for i in range(12)], 'LumeCyan')
    for i in range(7): cristais(c, sopro[0] + math.sin(i * 0.9 + 2.4) * 2.35, nobre, sopro[2] + math.cos(i * 0.9 + 2.4) * 2.35, 0.32, 0.5 + (i % 3) * 0.45, 5, seed=230 + i) if i not in (2, 3) else None
    caixa(c, -4.2, nave_topo, trono_z - 4.5, 40, 'nobre')
    som(b, 0, passeio + 2, -4.0, 'RoofWind', 22, 0.4)
    papel(c, -5.6, nave_topo + 0.02, trono_z + 2.6, 100, 'abismo_cupula')


def trono_sala():
    b, c = bloco('trono'), bloco('cupula')
    laje(c, -lado_x + 0.4, lado_x - 0.4, fundo_z + 0.4, cruzeiro_z + 0.2, nobre, 0.6, 'CastleStoneLight', piso='nobre', seed=21, sem_teto=True)
    s = bloco('salao')
    laje(s, -lado_x + 0.4, lado_x - 0.4, cruzeiro_z + 0.2, frente_z + 0.6, nobre, 0.6, 'CastleStoneLight', piso='nobre', seed=22, sem_teto=True)
    for i in range(4):
        f = (3 - i) * 0.5
        y0, y1 = nobre + i * 0.2, nobre + (i + 1) * 0.2
        b.k.tijolo(-4.6 - f, y0, fundo_z + 0.5, 4.6 + f, y1, trono_z + 1.0 + f, 'CastleStone' if i % 2 else 'CastleStoneLight', sem='bt')
        b.solido(-4.6 - f, y0, fundo_z + 0.5, 4.6 + f, y1, trono_z + 1.0 + f)
    trono(b, 0, nobre + 0.8, trono_z - 2.5, 0, 2.9, degraus=0, cristal=None)
    tapete(s, -1.5, 1.5, cruzeiro_z - 1.0, frente_z - 1.4, nobre, eixo='z')
    tapete(b, -1.5, 1.5, trono_z + 2.6, cruzeiro_z - 1.0, nobre, eixo='z')
    for lado in (-1, 1):
        braseiro(b, lado * 3.7, nobre + 0.8, trono_z + 0.3, 1.2, 12)
        estatua(b, lado * 10.2, nobre, trono_z - 5.6, 0, 2.5, 'espada' if lado < 0 else 'lanca', h_base=1.6)
    runas(c, 'NADA ACABA', 0, nobre + 5.2, fundo_z + 0.47, 0, 0.9, brilha='LumeCyan', traco=0.11)
    for i in range(3): lustre(s, 0, 21.5 - (i == 1) * 0.8, 2.6 - i * 6.2, 1.9, 14, 11.5 + (i == 1) * 0.8, 17, 3.0, dois=True)
    for z in (2.0, -4.6, -11.2): luz(s, 0, nobre + 6.2, z, 'TorchGlow', 17, 4.4, 0.05)
    rng = random.Random(31)
    for i in range(16):
        a, d = rng.uniform(0, math.tau), rng.uniform(1.8, 6.4)
        x, z = 1.0 + math.sin(a) * d, -26.6 + math.cos(a) * d * 0.62
        if abs(x) < 2.6 and z > trono_z - 3.4 or z < fundo_z + 0.8 or abs(x) > 7: continue
        cristais(b, x, nobre, z, rng.uniform(0.4, 0.9), rng.uniform(0.8, 2.6), 5, seed=200 + i)
    for x, z, r, seed in ((6.8, -17.4, 1.5, 1), (-2.4, -12.6, 1.7, 2), (3.8, -12.0, 1.2, 3), (9.6, -26.0, 1.4, 4)): entulho(b, x, nobre, z, r, 13, 0.75, seed, ('CastleStoneLight', 'CastleStone', 'FloorTile', 'StoneDust'))
    viga_caida(b, (-6.2, nobre + 0.2, -9.6), (-1.6, nobre + 0.35, -13.8), 0.36)
    viga_caida(b, (5.6, nobre + 0.1, -14.6), (3.6, nobre + 3.4, -17.2), 0.34)
    refletor(b, 7.0, nobre, -21.6, -120, 2.1, alcance=14)
    refletor(b, -5.8, nobre, -27.0, 60, 2.0, alcance=11)
    mesa_campo(b, 9.8, nobre, -19.4, -90, itens=('amostras', 'papeis', 'radio'))
    quadro_notas(b, 11.9, nobre, -22.6, -90, 2.2, 1.3)
    caixa_mer(b, 10.9, nobre, -17.0, 30)
    caixa_mer(b, 11.4, nobre, -16.2, -10, h=0.42)
    fita_zebrada(b, (2.0, nobre, -16.4), (6.2, nobre, -15.6))
    fita_zebrada(b, (-3.8, nobre, -20.4), (-6.2, nobre, -24.2))
    cabo(b, [(7.0, nobre + 0.03, -21.6), (8.6, nobre + 0.03, -17.8), (12.2, nobre + 0.03, -14.0), (12.3, nobre + 0.03, -4.6), (12.6, nobre + 0.03, -2.6)], 0.035)
    cabo(b, [(-5.8, nobre + 0.03, -27.0), (-9.4, nobre + 0.03, -24.6), (-12.2, nobre + 0.03, -14.8), (12.2, nobre + 0.03, -14.6)], 0.035, seed=3)
    mer(b, 'esqueleto', 8.6, nobre, -21.0, 200, 3, pose='encostado', roupa='jaleco')
    papel(b, 9.8, nobre + 0.79, -19.1, -90, 'abismo_trono')
    papel(b, 1.6, nobre + 0.82, trono_z - 0.4, 20, 'abismo_rei')
    caixa(b, 12.0, nobre, -25.2, -90, 'nobre')
    caixa(b, -11.8, nobre, -16.4, 90, 'castelo')
    for x, z, tag in ((-10.4, -20.2, 'General'), (10.6, -20.4, 'Office'), (-4.2, -19.0, 'Church')): saque(b, x, nobre, z, 0, tag, 0.6)
    posto(b, 0, nobre, -17.2, 0, 'capitao_oco', 20)
    for x, z, yaw in ((-6.3, -17.4, 40), (3.6, -18.6, -20)): posto(b, x, nobre, z, yaw, 'armadura_oca', 16)
    m = bloco('salao_o'), bloco('salao_l')
    for q, lado in zip(m, (-1, 1)):
        x = lado * (nave_x + 2.9)
        mesa_longa(q, x, nobre, -9.8, 90, 6.0, 1.1, seed=8 + lado, toalha='CastleBanner' if lado > 0 else None)
        for sz in (-1, 1): banco(q, x + sz * 0.95, nobre, -9.8, 90, 5.4, tomba=sz * lado > 0)
        pipas(q, x + lado * 1.5, nobre, -13.4, -90 * lado, 2, 1.2, 2)
        saque(q, x - 0.2, nobre + 0.82, -8.4, 90, 'Kitchen', 0.3, 1)
        saque(q, x + 0.2, nobre + 0.82, -11.2, 90, 'Bar', 0.3, 1)
        posto(q, lado * (nave_x + 2.8), nobre, -4.6, 180, 'armadura_oca', 14)
        posto(q, lado * (nave_x + 1.2), n1, -8.6, -90 * lado, 'arqueiro_oco', 10)
        if lado < 0: caixa(q, lado * (lado_x - 1.1), n1, 2.6, -90 * lado, 'castelo')
        else: bau(q, lado * (lado_x - 1.1), n1, 2.6, -90 * lado, 1.1, 40)
        banco(q, lado * 11.6, n1, -2.0, 90, 2.4)
        escudos_parede(q, lado * (lado_x - 0.46), n1 + 3.1, -6.3, -90 * lado, 2, 1.5)
        estandarte(q, lado * (lado_x - 0.46), n1 + 5.4, -1.2, -90 * lado, 1.2, 3.6, 'CastleRoof', seed=4)
        luz(q, lado * (nave_x + 2.8), n1 + 3.6, -1.6, 'TorchGlow', 9, 1.6, 0.1)
        luz(q, lado * (nave_x + 2.8), n1 + 3.6, -11.0, 'TorchGlow', 9, 1.6, 0.1)
    posto(s, -4.6, n1, 4.2, 180, 'arqueiro_oco', 8)
    posto(s, 0, nobre, 0.5, 0, 'lanceiro_oco', 16)
    for sx in (-1, 1): posto(s, sx * 4.4, nobre, -6.4, 0, 'armadura_oca', 14)
    saque(s, 5.6, nobre, -2.0, 0, 'General', 0.6)
    area('salao', 0, nobre, (frente_z + cruzeiro_z) / 2, lado_x * 2, 25, frente_z - cruzeiro_z)
    area('trono', 0, nobre, trono_z, lado_x * 2, 25, 15)
    area('salao_o', -(nave_x + 2.8), nobre, (frente_z + fundo_z) / 2, 5.6, 12, frente_z - fundo_z)
    area('salao_l', nave_x + 2.8, nobre, (frente_z + fundo_z) / 2, 5.6, 12, frente_z - fundo_z)


def salao():
    arcos_nave(-1)
    arcos_nave(1)
    abobadas()
    fachada()
    naves_laterais()
    cruzeiro()
    passeios()
    trono_sala()


vistas = {
    's_porta': ((0, nobre + 1.7, 4.6), (0, nobre + 5.4, -22), 17), 's_trono': ((-3.5, nobre + 1.7, -13.4), (1.0, nobre + 5.0, -26), 18), 's_olha_fora': ((0, nobre + 2.9, trono_z + 0.4), (0, nobre + 3.2, 6), 20),
    's_cupula': ((-5.4, nobre + 1.7, -16.4), (2.6, 40, -21.5), 16), 's_tribuna': ((-8.6, n1 + 1.7, -7.6), (5, nobre + 6, -22), 16), 's_lado': ((-10.6, nobre + 1.7, 3.2), (-9.6, nobre + 1.8, -20), 18), 's_fachada': ((-9, alto + 1.7, 24), (0, 27, 4), 15), 's_fachada2': ((17, 1.7, 47), (0, 24, 0), 18),
    's_transepto': ((11.4, nobre + 1.7, -12.0), (-3, nobre + 7.0, -23.5), 16), 's_arautos': ((0, n1 + 1.7, 4.6), (0.6, 19, -24), 17), 's_lateral': ((52, 26, 24), (6, 24, -12), 26), 's_passeio': ((8.6, passeio + 1.7, 1.6), (6.4, passeio + 2.2, -16), 18), 's_beirada': ((-5.2, nave_topo + 1.7, trono_z + 2.4), (5.0, nave_topo - 1.0, trono_z - 3), 15)}
