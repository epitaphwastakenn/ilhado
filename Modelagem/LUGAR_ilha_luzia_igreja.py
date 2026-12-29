from LUGAR_ilha_luzia_kit import *

L, P = largo - praca, igreja - praca
tn, tz0, tz1, tf = 4.9, -23.6, -16.9, 8.5
andares = (P, P + 4.4, P + 8.9, P + 13.1)
amarelo = 'PlasterOchre'
frontao = [(4.9, 0.0), (4.9, 1.0), (4.1, 0.95), (3.1, 1.0), (2.7, 1.5), (2.4, 2.35), (1.85, 2.7), (1.3, 3.2), (0.7, 3.75), (0.0, 3.95)]


def planta(o):
    c = o.corpo('igreja', mxIgreja, 0, 0, praca, fora=[(L - 0.02, 'lz_arrimo'), (None, 'lz_cal')], te=0.7, moderno=True, cor_soco='CastleStone')
    pe = dict(ceu=True, piso='lz_pe', fundo=6.0)
    s = {}
    s['largo'] = c.sala('largo', -13, 13, -14, 1.2, L, **pe)
    s['adro'] = c.sala('adro', -9.2, 9.2, -16.2, -14, P, ceu=True, piso='lz_pe', fundo=2.0)
    s['lat_o'] = c.sala('lat_o', -13, -9.2, -24.3, -14, L, **pe)
    s['lat_l'] = c.sala('lat_l', 9.2, 13, -24.3, -14, L, **pe)
    s['cemiterio'] = c.sala('cemiterio', -13, -4.9, -39.7, -24.3, L, ceu=True, piso='lz_tijoleira', fundo=6.0)
    s['vala'] = c.sala('vala', -4.9, -3.7, -39.7, -33.1, L, ceu=True, piso='lz_tijoleira', fundo=6.0)
    s['jardim'] = c.sala('jardim', 4.9, 13, -32.4, -24.3, L, **pe)
    claro = dict(piso='lz_nave', parede='in_azulejo', teto='White')
    s['nartex'] = c.sala('nartex', -4.2, 4.2, -23.4, -16.9, P, 3.9, **claro)
    s['coro'] = c.sala('coro', -4.2, 4.2, -23.4, -16.9, P + 4.4, 4.0, piso='lz_taboao', parede='lz_cal', teto='PlasterSky')
    s['nave'] = c.sala('nave', -4.2, 4.2, -32.4, -23.4, P, 8.4, **claro)
    s['capela'] = c.sala('capela_mor', -3, 3, -39, -33.1, P, 7.6, **dict(claro, piso='lz_ladrilho', teto='PlasterSky'))
    s['sacristia'] = c.sala('sacristia', 3.7, 12.3, -39, -33.1, P, 3.6, piso='lz_taboao', parede='in_azul', teto='WoodLight')
    s['cripta'] = c.sala('cripta', -3, 12.3, -39, -33.1, P - 3.9, 3.2, piso='cripta', parede='lz_arrimo', teto='CastleStone', cobre=0.4, fundo=1.6)
    s['tunel'] = c.sala('tunel', -12.3, -3.7, -37, -34.6, P - 3.9, 2.65, piso='cripta', parede='lz_arrimo', teto='CastleStoneDark', cobre=0.3, fundo=1.6)
    s['mirante'] = c.sala('mirante', -4.2, 4.2, -24.3, -16.9, andares[2], ceu=True, piso='lz_tijoleira', laje=0.5)
    for lado, x0, x1 in (('o', -tf, -tn), ('l', tn, tf)):
        for i, y in enumerate(andares):
            if i == 0 and lado == 'l': s['batisterio'] = c.sala('batisterio', x0, x1, tz0, tz1, P, 3.9, piso='lz_ladrilho', parede='in_azul', teto='White')
            else: s['t%s%d' % (lado, i)] = c.sala('t%s%d' % (lado, i), x0, x1, tz0, tz1, y, (3.9, 4.0, 3.7, 3.3)[i], piso='lz_taboao' if i < 3 else 'lz_tijoleira', parede='lz_cal', teto='White')
    return c, s


def vaos(c, s, ponte):
    c.escada('fora', 'largo', 0, 8.0, 's', 8.0, material='pedra', guarda='pedra', piso=0.34)
    c.escada('largo', 'adro', 0, -13.1, 's', 17.0, material='pedra', guarda=None)
    for i in range(4):
        y0, y1, e = L - 0.4, P - 0.19 * i, 1.35 + 0.34 * i
        for a, b in ((4.9, 4.9 + e), (-4.9 - e, -4.9)): c.solido(a, b, -28.4 - 0.2 * i, -26.0 + 0.2 * i, y0, y1, 'CastleStoneLight')
        c.solido(5.7 - 0.2 * i, 8.3 + 0.2 * i, -32.4, -32.4 + e, y0, y1, 'CastleStoneLight')
    muro = dict(h=0.95, t=0.36, cor='PlasterWhite')
    c.parapeito(s['largo'], **muro, abre=[('l', -6.0, 2.6), ('n', ponte, 2.4)])
    for n in ('lat_o', 'lat_l', 'jardim', 'cemiterio', 'vala'): c.parapeito(s[n], **muro)
    porta = dict(cor=amarelo, cor_dentro=amarelo)
    c.porta('nartex', 'fora', 'n', 0, 2.4, 3.4, folha='PaintGreen', ornado=True, larg=0.4, cor='CastleStoneLight', cor_dentro=amarelo)
    for lado in 'ol': c.porta('nave', 'fora', lado, -27.2, 1.5, 2.8, folha='PaintGreen', **porta)
    c.abre('nartex', 'batisterio', 'l', -20.2, 2.0, 3.0, 'arco', **porta)
    c.porta('to0', 'nartex', 'l', -22.72, 1.2, 2.6, folha='PaintGreen', **porta)
    for lado, l in (('o', 'l'), ('l', 'o')):
        c.porta('t%s1' % lado, 'coro', l, -22.72, 1.2, 2.6, folha='PaintGreen', **porta)
        c.porta('t%s2' % lado, 'mirante', l, -22.72, 1.2, 2.6, folha='PaintGreen', **porta)
        for i in range(0 if lado == 'o' else 1, 3): c.escada('t%s%d' % (lado, i), 't%s%d' % (lado, i + 1), -7.68 if lado == 'o' else 7.68, -22.05, 'n', 1.55, 'U', 'madeira', 'd' if lado == 'o' else 'e', 'madeira')
        x = -6.7 if lado == 'o' else 6.7
        fora = 'o' if lado == 'o' else 'l'
        for i in range(3):
            q = 'batisterio' if lado == 'l' and i == 0 else 't%s%d' % (lado, i)
            c.janela(q, 'n', x, 1.0, *((1.9, 1.3) if q == 'batisterio' else (1.2, 2.6) if i < 2 else (1.0, 2.6)), 'janela_arco', flecha=0.4, **porta)
            c.janela(q, fora, -20.2, 0.9, 1.7, 1.7, 'janela_arco', flecha=0.4, **porta)
        sino = dict(tipo='vazia', coluna=False, flecha=0.85, **porta)
        c.janela('t%s3' % lado, 'n', x, 1.7, 2.2, 0.95, **sino)
        c.janela('t%s3' % lado, 's', x, 1.7, 2.2, 0.95, **sino)
        for l_ in 'ol': c.janela('t%s3' % lado, l_, -20.2, 1.9, 2.2, 0.95, **sino)
    for x in (-2.7, 0, 2.7): c.janela('coro', 'n', x, 1.2, 2.3, 0.7, 'janela_arco', flecha=0.45, **porta)
    c.abre('nave', 'capela_mor', 's', 0, 4.6, 6.6, 'arco', cor=amarelo, cor_dentro=amarelo, larg=0.4)
    for l in 'ol':
        for z in (-25.2, -29.8): c.janela('nave', l, z, 1.3, 2.4, 3.3, 'janela_arco', flecha=0.5, **porta)
    c.janela('capela_mor', 'o', -36, 1.3, 2.4, 4.0, 'janela_arco', flecha=0.5, **porta)
    c.porta('capela_mor', 'sacristia', 'l', -34.6, 1.4, 2.6, folha='PaintGreen', **porta)
    c.porta('sacristia', 'fora', 'n', 7.0, 1.5, 2.6, folha='PaintGreen', **porta)
    for x in (5.2,): c.janela('sacristia', 's', x, 1.1, 1.7, 1.0, 'janela_arco', flecha=0.2, **porta)
    c.janela('sacristia', 'l', -36.0, 1.2, 1.7, 1.0, 'janela_arco', flecha=0.2, **porta)
    c.escada('cripta', 'sacristia', 4.9, -38.15, 'l', 1.65, material='pedra', guarda='ferro')
    c.abre('cripta', 'tunel', 'o', -35.8, 1.8, 2.45, 'vao')
    c.porta('tunel', 'fora', 'o', -35.8, 1.4, 2.45, folha='WoodDark', cor='CastleStone', cor_dentro='CastleStone')


def casca(o, c):
    y = andares[2]
    c.friso(-tf, tf, tz0, tz1, P + 4.15, 0.3, 0.14, amarelo)
    c.friso(-tf, tf, tz0, tz1, y - 0.02, 0.45, 0.2, amarelo)
    for x0, x1 in ((-tf, -tn), (tn, tf)):
        c.friso(x0, x1, tz0, tz1, andares[3] - 0.12, 0.3, 0.14, amarelo)
        c.friso(x0, x1, tz0, tz1, andares[3] + 3.8, 0.4, 0.24, 'White')
    c.friso(-4.2, 4.2, -32.4, -24.4, y - 0.02, 0.4, 0.16, amarelo)
    c.friso(-3, 3, -39, -33.2, P + 8.05, 0.35, 0.14, amarelo)
    c.friso(3.8, 12.3, -39, -33.1, P + 4.05, 0.3, 0.12, amarelo)
    c.soco(-tf, tf, tz0, tz1, L - 0.4, P + 0.62, 0.1)
    c.soco(-4.2, 4.2, -32.4, tz0, L - 0.4, P + 0.62, 0.1)
    c.soco(-3, 12.3, -39, -33.1, L - 0.4, P + 0.5, 0.1)
    pilastras(c, 'n', -16.2, (-8.85, -4.72, 4.72, 8.85), P + 0.62, y - 0.46, 0.62, 0.12, amarelo)
    for z in (-16.55, -23.95):
        for lado, b_ in (('l', 9.2), ('o', -9.2)): pilastras(c, lado, b_, (z,), P + 0.62, y - 0.46, 0.62, 0.12, amarelo)
    for a, b_ in ((-9.2, -4.2), (4.2, 9.2)):
        pilastras(c, 'n', -16.2, (a + 0.35, b_ - 0.35), y, andares[3] + 3.4, 0.6, 0.1, amarelo)
        pilastras(c, 's', -24.3, (a + 0.35, b_ - 0.35), y, andares[3] + 3.4, 0.6, 0.1, amarelo)
        for z in (-16.55, -23.95):
            pilastras(c, 'l', b_, (z,), y, andares[3] + 3.4, 0.6, 0.1, amarelo)
            pilastras(c, 'o', a, (z,), y, andares[3] + 3.4, 0.6, 0.1, amarelo)
    c.telhado(-4.2, 4.2, -32.4, -25.0, y, 3.0, 'z', 'telha_barro', 0.45)
    c.telhado(-3, 3, -39, -33.45, P + 8.1, 2.4, 'z', 'telha_barro', 0.45, abas=(True, False))
    c.telhado(4.3, 12.3, -39, -33.1, P + 4.1, 2.1, 'x', 'telha_barro', 0.45)
    depois(c, desenha_frontao)
    for x in (-6.7, 6.7): depois(c, lambda b, x=x: cupula(b, x, andares[3] + 3.8, -20.25))
    depois(c, portada)
    depois(c, luzes_da_festa)


def desenha_frontao(b):
    y, z0, z1 = andares[2], -16.9, -16.2
    for s in (-1, 1):
        for (x0, h0), (x1, h1) in zip(frontao[1:], frontao[2:]):
            a, c = sorted(((s * x0, h0), (s * x1, h1)))
            f = lambda z: [(a[0], y - 0.02, z), (c[0], y - 0.02, z), (c[0], y + c[1], z), (a[0], y + a[1], z)]
            b.k.quad(*f(z1), 'PlasterWhite')
            b.k.quad(*f(z0)[::-1], 'PlasterWhite')
            b.casco([p for z in (z0, z1) for p in f(z)])
            for k0, k1, t0, t1, cor in ((z0 - 0.07, z1 + 0.12, 0.0, 0.16, amarelo), (z0 - 0.14, z1 + 0.2, 0.16, 0.25, 'White')):
                q = [(p[0], y + p[1] + t, z) for z in (k0, k1) for t in (t0, t1) for p in (a, c)]
                b.k.quad(q[2], q[6], q[7], q[3], cor)
                b.k.quad(q[4], q[5], q[7], q[6], cor)
                b.k.quad(q[1], q[0], q[2], q[3], cor)
                b.k.quad(q[0], q[1], q[5], q[4], cor)
        b.k.tijolo(min(s * 4.9, s * 4.9 - s * 0.02), y, z0, max(s * 4.9, s * 4.9 - s * 0.02), y + 1.05, z1, 'PlasterWhite')
        with b.frame(s * 2.95, y + 0.82, z1 + 0.02): b.d.tube((0, 0, 0), (0, 0, 0.16), 0.34, sides=12, color=amarelo)
        with b.frame(s * 2.02, y + 2.2, z1 + 0.02): b.d.tube((0, 0, 0), (0, 0, 0.14), 0.26, sides=12, color=amarelo)
        vaso_pedra(b, s * 4.55, y + 1.2, -16.55, 0.8)
    nicho = [(-0.52, 0.75), (-0.52, 1.85)] + [(-0.52 * math.cos(math.pi * i / 8), 1.85 + 0.52 * math.sin(math.pi * i / 8)) for i in range(1, 8)] + [(0.52, 1.85), (0.52, 0.75)]
    b.d.pol([(p, y + q, z1 + 0.012) for p, q in nicho[::-1]], 'ClothBlue')
    for p, q in zip(nicho, nicho[1:] + nicho[:1]): b.d.tube((p[0], y + p[1], z1 + 0.05), (q[0], y + q[1], z1 + 0.05), 0.07, sides=6, color=amarelo)
    b.d.tijolo(-0.5, y + 0.6, z1, 0.5, y + 0.76, z1 + 0.5, 'CastleStoneLight')
    desenha(b, 'lz_santinho', 0, y + 0.76, z1 + 0.26, 0, 1)
    b.marca('luz', 'TorchGlow', 0, y + 1.6, z1 + 1.8, 0, 14, 1.8, 1.5)
    topo = y + frontao[-1][1] + 0.2
    b.k.tijolo(-0.3, topo, -16.85, 0.3, topo + 0.4, -16.25, amarelo, sem='b')
    b.k.tijolo(-0.075, topo + 0.4, -16.62, 0.075, topo + 2.2, -16.48, 'CastleStoneLight', sem='b')
    b.k.tijolo(-0.5, topo + 1.45, -16.615, 0.5, topo + 1.6, -16.485, 'CastleStoneLight')


def luzes_da_festa(b):
    y, z = andares[2], -16.02
    curva = [(s * x, y + h + 0.12, z) for s, lista in ((-1, frontao[1:]), (1, frontao[1:-1][::-1])) for x, h in lista]
    gambiarra_festa(b, curva, 0.42, fio=None)
    for x0, x1 in ((-9.45, -4.0), (4.0, 9.45)):
        for h in (y + 0.02, andares[3] + 3.86): gambiarra_festa(b, [(x0, h, -16.0 if h < y + 1 else -15.95), (x1, h, -16.0 if h < y + 1 else -15.95)], 0.55, fio=None)
        for x in (x0 + 0.25, x1 - 0.25): gambiarra_festa(b, [(x, y + 0.6, -16.04), (x, andares[3] + 3.4, -16.04)], 0.6, fio=None)
        lado = x0 if x0 < 0 else x1
        for h in (y + 0.02, andares[3] + 3.86): gambiarra_festa(b, [(lado, h, -16.2), (lado, h, -24.2)], 0.7, fio=None)


def vaso_pedra(b, x, y, z, s=1.0):
    p = [(0.2, 0.0), (0.24, 0.1), (0.1, 0.22), (0.12, 0.3), (0.28, 0.55), (0.26, 0.68), (0.12, 0.8), (0.14, 0.88), (0.02, 1.12)]
    for (r0, h0), (r1, h1) in zip(p, p[1:]): b.d.tube((x, y + h0 * s, z), (x, y + h1 * s, z), r0 * s, r1 * s, 8, 'White', (h0 == 0, False))


def cupula(b, x, y, z):
    anel = lambda r, h: [(x + math.cos(math.tau * (i + 0.5) / 8) * r, y + h, z + math.sin(math.tau * (i + 0.5) / 8) * r) for i in range(8)]
    b.k.tijolo(x - 2.7, y - 0.02, z - 4.05, x + 2.7, y + 0.16, z + 4.05, 'White')
    b.solido(x - 2.5, y - 0.02, z - 3.9, x + 2.5, y + 0.16, z + 3.9)
    for sx in (-1, 1):
        for sz in (-1, 1): vaso_pedra(b, x + sx * 2.2, y + 0.16, z + sz * 3.4, 1.25)
    perfil = [(2.45, 0.14), (2.45, 0.5), (2.6, 0.6), (2.6, 0.72), (2.42, 1.2), (2.05, 1.9), (1.45, 2.5), (0.85, 2.85), (0.62, 3.1), (0.62, 3.75), (0.78, 3.85), (0.7, 4.0), (0.35, 4.45), (0.06, 5.0)]
    cores = ['PlasterWhite', amarelo, amarelo, 'PlasterWhite', 'PlasterWhite', 'PlasterWhite', 'PlasterWhite', amarelo, 'PlasterWhite', amarelo, amarelo, 'PlasterWhite', 'PlasterWhite']
    for ((r0, h0), (r1, h1)), cor in zip(zip(perfil, perfil[1:]), cores):
        p, q = anel(r0, h0), anel(r1, h1)
        for i in range(8): b.k.quad(p[(i + 1) % 8], p[i], q[i], q[(i + 1) % 8], cor)
    for i in range(8):
        pts = [anel(r + 0.02, h)[i] for r, h in perfil[3:9]]
        for p, q in zip(pts, pts[1:]): b.d.tube(p, q, 0.075, sides=5, color=amarelo, caps=(False, False))
    for a in range(0, 360, 90):
        with b.frame(x, y + 1.35, z, a + 0.0):
            b.d.tube((0, 0, 2.05), (0, 0, 2.3), 0.4, sides=12, color=amarelo)
            b.d.tube((0, 0, 2.28), (0, 0, 2.33), 0.3, sides=12, color='ClothNavy')
    b.casco([p for r, h in (perfil[0], perfil[4], perfil[7]) for p in anel(r, h)])
    b.casco([p for r, h in (perfil[7], perfil[-1]) for p in anel(r, h)])
    b.k.tube((x, y + 4.9, z), (x, y + 6.4, z), 0.045, sides=6, color='Brass')
    b.k.tube((x - 0.42, y + 5.95, z), (x + 0.42, y + 5.95, z), 0.04, sides=6, color='Brass')
    b.k.tube((x, y + 5.0, z), (x, y + 5.3, z), 0.17, 0.17, 8, 'Brass')


def portada(b):
    z = -16.2
    for x in (-4.72, 4.72):
        b.k.tijolo(x - 0.31, P + 0.6, z - 0.02, x + 0.31, P + 3.6, z + 0.12, amarelo)
        b.k.tijolo(x - 0.4, P, z - 0.02, x + 0.4, P + 0.62, z + 0.2, 'CastleStone')
    for s in (-1, 1):
        b.d.tijolo(s * 1.95 - 0.22, P, z, s * 1.95 + 0.22, P + 3.7, z + 0.26, 'CastleStoneLight', sem='tb')
        b.d.tijolo(s * 1.95 - 0.3, P, z, s * 1.95 + 0.3, P + 0.45, z + 0.36, 'CastleStone', sem='tb')
        b.d.tijolo(s * 1.95 - 0.3, P + 3.4, z, s * 1.95 + 0.3, P + 3.7, z + 0.36, 'CastleStone', sem='tc')
        b.d.tube((s * 2.15, P + 4.28, z + 0.1), (s * 0.75, P + 5.0, z + 0.1), 0.13, sides=6, color='CastleStoneLight')
        b.d.tube((s * 2.05, P + 4.4, z), (s * 2.05, P + 4.4, z + 0.3), 0.26, sides=10, color='CastleStoneLight')
    b.d.tijolo(-2.35, P + 3.7, z, 2.35, P + 3.95, z + 0.4, 'CastleStoneLight', sem='t')
    b.d.tube((0, P + 4.55, z), (0, P + 4.55, z + 0.2), 0.42, sides=12, color='CastleStoneLight')
    b.d.tube((0, P + 4.55, z + 0.19), (0, P + 4.55, z + 0.24), 0.3, sides=12, color='ClothBlue')
    for x in (-1.95, 1.95): desenha(b, 'lz_lampiao', x, P + 2.1, z + 0.26, 0)
    for x in (-3.4, 3.4): b.marca('luz', 'TorchGlow', x, P + 3.0, z + 1.4, 0, 11, 2.0, 1.5)


def teto_nave(b):
    y, alto, z0, z1 = P + 6.0, 2.3, -32.4, -23.4
    berco(b, -4.2, 4.2, z0, z1, y, alto, 'z', 'PlasterSky', amarelo, 10, 2.25)
    curva = [(-4.2 * math.cos(math.pi * i / 10), y + alto * math.sin(math.pi * i / 10)) for i in range(11)]
    for (a, h), (c, g) in zip(curva, curva[1:]): b.k.quad((a, h, z1 + 0.01), (c, g, z1 + 0.01), (c, P + 8.39, z1 + 0.01), (a, P + 8.39, z1 + 0.01), 'PlasterCream')
    rng = random.Random(4)
    for i in range(26):
        t = math.pi * rng.uniform(0.16, 0.84)
        x, h, z = -4.2 * math.cos(t), y + alto * math.sin(t) - 0.06, rng.uniform(z0 + 0.6, z1 - 0.6)
        r = rng.uniform(0.09, 0.17)
        for g in (0, 45): b.d.quad(*[(x + math.cos(math.radians(g + q)) * r * k, h, z + math.sin(math.radians(g + q)) * r * k) for q, k in ((0, 1.2), (90, 0.4), (180, 1.2), (270, 0.4))], 'Gold')
    for x in (-4.2, 4.2):
        s = 1 if x < 0 else -1
        b.d.tijolo(min(x, x + s * 0.24), y - 0.3, z0, max(x, x + s * 0.24), y - 0.05, z1, amarelo)
        b.d.tijolo(min(x, x + s * 0.32), y - 0.05, z0, max(x, x + s * 0.32), y + 0.05, z1, 'White')


def moveis(o, c, s):
    q = s['nave']
    for z in (-25.0, -26.1, -28.4, -29.5, -30.6):
        for x in (-2.45, 2.45): q.poe('banco_capela', x, z, 180)
    q.poe('tapete_corredor', 0, -25.4)
    q.poe('tapete_corredor', 0, -29.6)
    q.poe('lz_santo_grande', -3.6, -31.8, 45, semente=0)
    q.poe('lz_santo_grande', 3.6, -31.8, -45, semente=1)
    for z in (-26.0, -30.4): q.teto('lustre_nobre', 0, z, cor='TorchGlow', alcance=14, forca=2.8)
    for l in 'ol':
        for z in (-25.2, -29.8): q.encosta('lz_lampiao', l, z, y=2.05, alcance=5, forca=0.5)
    q.saque(0, -31.2, 'General')
    q.posto(0.4, -27.4, 0, 'guarda')
    n = s['nartex']
    n.encosta('lz_confessionario', 'o', -18.6)
    n.poe('mesa_pequena', 2.9, -22.6, 0)
    o.sobre(o.itens[-1], 'livro_aberto', 0, 0)
    n.poe('tapete_corredor', 0, -19.6)
    n.encosta('banco', 'l', -18.1)
    n.poe('lz_santo_grande', -3.7, -21.2, 90, semente=1)
    n.teto('lanterna_teto', 0, -20.2, alcance=9, forca=2.2)
    n.encosta('civ_cartaz', 'o', -20.4, y=1.7, semente=1)
    b = s['batisterio']
    b.poe('lz_pia_batismal', 6.7, -19.0)
    b.encosta('lz_altar_lateral', 's', 6.7, semente=0)
    b.poe('tapete_redondo', 6.7, -19.0)
    b.encosta('banqueta', 'l', -17.8)
    b.teto('lanterna_teto', 6.7, -20.4, alcance=7, forca=1.8)
    b.saque(5.6, -18.0, 'General')
    k = s['coro']
    k.poe('lz_orgao', 0, -18.0, 180)
    k.poe('banqueta', 0, -19.2)
    for x in (-3.0, -1.9): k.poe('cadeira', x, -21.2, 180)
    k.poe('leitoril', 2.4, -20.6, 180)
    k.encosta('arca', 'l', -18.4)
    k.teto('lanterna_teto', 0, -20.6, alcance=9, forca=2.2)
    k.saque(-3.0, -18.6, 'Office')
    c.guardas.append(('madeira', [[(-4.17, P + 4.4, -23.33), (4.17, P + 4.4, -23.33)]]))
    for x in (-2.35, 2.35): c.solido(x - 0.16, x + 0.16, -23.36, -23.04, P, P + 3.9, 'WoodDark')
    for lado in 'ol':
        for i in range(0 if lado == 'o' else 1, 4):
            t = s['t%s%d' % (lado, i)]
            x = -6.7 if lado == 'o' else 6.7
            if i < 3: t.teto('lanterna_teto', x, -23.0, alcance=8, forca=1.8)
            else:
                t.teto('lz_sino', x, -20.3, 90)
                t.luz(x, 1.6, -22.9, 'TorchGlow', 9, 1.6)
    s['to2'].saque(-6.0, -23.0, 'General')
    m = s['mirante']
    m.poe('caixote', 2.0, -23.7, 12)
    m.posto(-1.2, -19.4, 0, 'guarda')
    m.saque(1.6, -19.0, 'General')
    a = s['capela']
    a.encosta('lz_retabulo', 's', 0)
    a.poe('castical_alto', -2.3, -35.0, alcance=4, forca=0.6)
    a.poe('tapete_grande', 0, -35.4, 90)
    a.teto('lanterna_teto', 0, -34.6, alcance=10, forca=2.2)
    r = s['sacristia']
    r.encosta('comoda', 'o', -37.9)
    o.sobre(o.itens[-1], 'lz_santinho', -0.25, 0, semente=0)
    r.encosta('armario', 'n', 4.6)
    r.poe('lz_andor', 6.9, -36.1, 90)
    r.poe('com_tapete', 6.7, -36.0, 0, semente=3)
    r.teto('lanterna_teto', 6.0, -36.0, alcance=9, forca=2.2)
    r.encosta('lz_oratorio', 'l', -34.4, y=1.4)
    r.caixa_saque('roupas', 'o', -36.3)
    r.saque(9.2, -34.6, 'Clothing')
    g = s['cripta']
    for x, z in ((0.9, -34.2), (0.9, -37.9), (5.2, -34.2)): c.solido(x - 0.25, x + 0.25, z - 0.25, z + 0.25, P - 3.9, P - 0.7, 'CastleStone')
    g.poe('lz_santo_oco', 3.0, -36.0, 0)
    g.encosta('sarcofago', 'n', -0.95)
    g.encosta('nicho_ossos', 'n', 3.0, y=0.6)
    g.encosta('nicho_ossos', 's', -1.4, y=0.6)
    g.encosta('lz_santo_grande', 's', -0.15, semente=2)
    g.encosta('lz_santo_grande', 's', 1.75, semente=0)
    g.encosta('lz_santo_grande', 's', 2.6, semente=2)
    g.encosta('caixote_aberto', 'n', 6.4)
    g.encosta('caixote', 'n', 7.3)
    g.encosta('barril', 'n', 8.4)
    g.caixa_saque('nobre', 'o', -38.0)
    g.poe('velas_grupo', 1.6, -34.6)
    for x, z in ((-1.4, -36.0), (3.0, -35.2), (7.6, -36.0)): g.luz(x, 2.5, z, 'TorchGlow', 7.5, 1.7)
    g.encosta('tocha_parede', 'n', 5.9, y=1.7)
    g.encosta('tocha_parede', 'l', -34.6, y=1.7)
    g.encosta('tocha_parede', 'n', 1.75, y=1.7)
    g.posto(6.6, -35.6, 0, 'guarda')
    g.saque(4.4, -35.0, 'General')
    u = s['tunel']
    for x in (-6.4, -10.0): u.encosta('tocha_parede', 'n', x, y=1.15)
    u.encosta('barril', 's', -5.5)
    u.encosta('caixote', 's', -7.4)
    u.saque(-10.9, -36.4, 'General')
    w = s['cemiterio']
    for i, (x, z) in enumerate(((-11.4, -27.6), (-9.2, -27.6), (-11.4, -31.4), (-9.2, -31.4), (-7.0, -31.4), (-11.4, -35.4), (-9.2, -35.4), (-7.0, -35.4))): w.poe(('tumulo_a', 'tumulo_b', 'tumulo_c')[i % 3], x, z, 0)
    w.poe('estatua_rainha', -6.2, -37.9, 0)
    w.posto(-8.2, -29.4, 0, 'bicho')
    w.saque(-10.3, -33.4, 'Outdoor')
    j = s['jardim']
    j.poe('banco_jardim', 11.9, -28.4, -90)
    j.poe('lz_vasos', 12.1, -30.8, -90, semente=1)
    j.poe('lz_vasos', 9.8, -31.7, 0, semente=2)
    j.saque(9.6, -29.4, 'Outdoor')
    g = s['largo']
    g.poe('lz_cruzeiro', 0, -6.4)
    g.poe('chafariz', -8.2, -5.4)
    g.poe('banco_jardim', -10.9, -5.4, 90)
    g.poe('banco_jardim', 12.1, -10.4, -90)
    for x, z in ((-11.8, -0.2), (11.8, -0.2), (-11.8, -12.6), (11.8, -12.6), (-5.0, 0.2), (5.0, 0.2)): g.poe('lz_poste', x, z)
    g.poe('com_banca_flores', 9.6, -9.4, -90)
    s['lat_l'].poe('lz_vasos', 12.1, -19.6, -90, semente=0)
    s['lat_o'].poe('lz_vasos', -12.1, -19.6, 90, semente=2)
    g.saque(8.0, -2.4, 'Outdoor')
    g.posto(3.6, -4.0, 0, 'guarda')
    g.posto(-5.0, -10.2, 0, 'guarda')
    for x in (-11.2, 11.2): o.poe('lz_poste', mxIgreja + x, -22.6, y=largo)


def igreja_(o, ponte):
    c, s = planta(o)
    vaos(c, s, ponte - mxIgreja)
    casca(o, c)
    depois(c, teto_nave)
    moveis(o, c, s)
    for x in (-11.2, 11.2): palmeira(o, mxIgreja + x, largo, -17.6, 10.5, 3 + int(x), 2.7)
    return c, s
