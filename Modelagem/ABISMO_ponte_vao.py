from ABISMO_ponte_base import *


vivo = True


def tabuleiro_norte():
    b = bloco('vaonorte')
    vao_pedra(b, 7.0, 25.0, -17.0, -4.6, galeria - 0.5, seed=3)
    for s in (-1, 1):
        a, c = ((-5.8, 6.4), (-5.8, 31)) if s < 0 else ((5.8, 31), (5.8, 6.4))
        us = (11.0, 18.1) if s < 0 else (10.2, 13.0, 17.0, 22.4, 25.2)
        furos = [dict(c=(z - 6.4) if s < 0 else (31 - z), w=1.0, lo=galeria + 0.75, hi=galeria + 2.45, tipo=t) for z, t in zip(us, ('grade', 'vitral', 'vazia') if s < 0 else ('vazia', 'vazia', 'grade', 'vazia', 'vazia'))]
        if s < 0: furos.append(dict(c=7.62 - 6.4, w=1.1, lo=galeria, hi=galeria + 2.15, tipo='vao'))
        muro(b, a, c, galeria - 0.5, -galeria + 0.5, 0.8, furos, fora=pedra_ponte, dentro='sala', seed=11 + s, tampa=False)
        fita(b, [(s * meia, 7) if s < 0 else (s * meia, 31), (s * meia, 31) if s < 0 else (s * meia, 7)], galeria - 0.62, 0.34, 0.22, 'CastleStoneLight', False, 'd')
        fita(b, [(s * meia, 7) if s < 0 else (s * meia, 31), (s * meia, 31) if s < 0 else (s * meia, 7)], -0.42, 0.42, 0.26, 'CastleStoneLight', False, 'k')
    laje(b, -5.4, 5.4, 6.0, 30.5, galeria, 0.5, 'CastleStoneDark', piso='laje', seed=4)
    return b


def pegao():
    b = bloco('pegao')
    porta_leste = furo(torre_x - 0.9, -4.35, 1.3, -13.7, -11.3, 'porta')
    furos = [porta_leste, furo(-1.2, -6.1, 3.0, fundo - 6, -37.3, 'ogiva', ornado=True), furo(0, 6.1, 1.5, galeria, galeria + 2.4, 'porta'), furo(0, -6.1, 1.5, galeria, galeria + 2.4, 'porta')]
    for y in (-9.5, -20.5, -31.0): furos += [furo(-3.0, 6.1, 0.8, y, y + 2.0, 'janela_arco'), furo(3.4, -6.1, 0.8, y - 1.2, y + 0.8, 'janela_arco')]
    paredes(b, ret(-torre_x + 0.9, torre_x - 0.9, -torre_z + 0.9, torre_z - 0.9), fundo - 6, -fundo + 6 - 0.5, 1.8, furos, fora=rocha_grande, dentro=poco_dentro, cunhal=1.5, seed=5, tampa=False)
    for s in (-1, 1):
        pts = [(s * 7.4, 6.5), (s * 12.6, 5.5), (s * 16.6, 0), (s * 12.6, -5.5), (s * 7.4, -6.5)]
        talude(b, pts, fundo - 6, -14.2, 1.3, rocha_grande, seed=20 + s)
        b.k.pol([(p[0], -13.7, p[1]) for p in horario(desloca(horario(pts), 0.25))], 'CastleStoneDark')
        fita(b, pts, -14.2, 0.5, 0.25, 'CastleStoneLight', True, 'k')
        b.casco([(p[0], y, p[1]) for p in pts for y in (fundo - 6, -13.7)])
        pavimento(b, min(p[0] for p in pts) + 0.4, max(p[0] for p in pts) - 0.4, -5, 5, -13.7, 'laje', dentro=lambda x, z, q=pts: dentro_de(q, x, z), seed=6)
    for y in (-14.0, -26.0): fita(b, ret(-torre_x, torre_x, -torre_z, torre_z), y, 0.5, 0.25, 'CastleStoneLight', True, 'd')
    return b


def sentinelas_pegao():
    for s, nome in ((1, 'sentinelaleste'), (-1, 'sentinelaoeste')):
        b = bloco(nome)
        sentinela(b, s * 12.4, -13.7, 0, 90 * s, 'lume', 2 if s > 0 else 4, 1.12, pedestal=1.2, larg=6.0, lampiao_vivo=vivo)


def fosso():
    b = bloco('poco')
    x, z, w = 4.95, 4.35, 1.7
    lances = [((-x, -3.5), 0, -8.1, galeria, 0.209), ((4.1, -z), -90, -13.7, -8.1, 0.2075), ((x, 3.5), 180, -18.5, -13.7, 0.209), ((-4.1, z), 90, -24.1, -18.5, 0.2075), ((-x, -3.5), 0, -28.9, -24.1, 0.209), ((4.1, -z), -90, -34.5, -28.9, 0.2075), ((x, 3.5), 180, -39.3, -34.5, 0.209), ((-1.0, z), 90, fundo - 0.9, -39.3, 0.2075)]
    for (px, pz), yaw, y0, y1, e in lances: escada(b, px, pz, yaw, y0, y1, w, 'CastleStone', 'CastleStoneDark', (None, 'ferro'), espelho=e, cheia=False)
    for q, (sx, sz) in ((-8.1, (-1, -1)), (-13.7, (1, -1)), (-18.5, (1, 1)), (-24.1, (-1, 1)), (-28.9, (-1, -1)), (-34.5, (1, -1)), (-39.3, (1, 1))):
        x0, x1 = sorted((sx * 5.8, sx * 4.1))
        z0, z1 = sorted((sz * 5.2, sz * 3.5))
        laje(b, x0, x1, z0, z1, q, 0.4, 'CastleStone', piso='laje', seed=round(-q))
        for px, pz in ((sx * 5.6, sz * 3.8), (sx * 4.4, sz * 5.0)): b.d.tube((px, q - 0.4, pz), (px + (sx * 0.15 if abs(px) > 5 else 0), q - 1.5, pz + (0 if abs(px) > 5 else sz * 0.15)), 0.24, 0.08, 6, 'CastleStoneDark')
    for x0, x1, z0, z1 in ((-5.8, 5.8, 3.5, 5.2), (4.1, 5.8, -5.2, 3.5), (-5.8, 4.1, -5.2, -3.5)): laje(b, x0, x1, z0, z1, galeria, 0.4, 'CastleStoneDark', piso='laje', seed=9)
    grade = lambda a, c: gradil(b, a, c, galeria)
    grade((-4.1, 3.5), (-1.1, 3.5))
    grade((1.1, 3.5), (4.1, 3.5))
    grade((4.1, 3.5), (4.1, -3.5))
    grade((-4.1, -3.5), (-1.1, -3.5))
    grade((1.1, -3.5), (4.1, -3.5))
    grade((-5.8, -3.5), (-4.1, -3.5))
    corrente(b, 0, fundo, 0, 2.6, 40.4)
    for px, pz, yaw, tipo, alto in ((-2.9, -1.4, 12, 'a', 11.6), (2.9, 1.4, -12, 'b', 23.0)):
        b.marca('movel', 'cast_contrapeso_' + tipo, px, teto_galeria, pz, yaw, 1, 0.5 if tipo == 'a' else 0.3, 11 if tipo == 'a' else 14)
        b.solido(px - 0.85, teto_galeria - alto - 3.1, pz - 0.85, px + 0.85, teto_galeria - alto - 0.3, pz + 0.85)
    for px, y, pz, yaw in ((-5.785, -5.4, 4.3, 90), (5.785, -11.6, -3.1, -90), (-5.785, -22.0, 4.3, 90), (5.785, -32.4, -4.3, -90), (5.785, -37.2, 4.3, -90)): tocha(b, px, y, pz, yaw, 10)
    luz(b, 0, fundo + 2.4, 0, 'LumeCyan', 17, 3.0, 0.03, 0.5)
    return b


def jaulas():
    b = bloco('vaonorte')
    for x, y, z, yaw, p in ((-3.2, -4.75, 13.8, 20, 6.4), (3.4, -4.9, 18.4, -50, 7.1), (-4.6, -3.9, -17.2, 80, 6.8)): b.marca('movel', 'cast_jaula', x, y, z, yaw, 1, 2.6, p)


def vao_sul():
    b = bloco('vaosul')
    vao_pedra(b, -25.0, -6.2, -17.0, -1.6, galeria - 0.5, seed=8, corta=(0.0, 0.5))
    ponta = -15.6
    for s in (-1, 1):
        a, c = ((-5.8, -31), (-5.8, ponta)) if s < 0 else ((5.8, ponta), (5.8, -31))
        us = (-18.2, -21.6, -24.6)
        furos = [dict(c=(z + 31) if s < 0 else (ponta - z), w=1.0, lo=galeria + 0.75, hi=galeria + 2.45, tipo=t, vidro_dentro='DeepBlue') for z, t in zip(us, ('vazia', 'janela_arco', 'vazia')) if s < 0 or z > -23.0]
        muro(b, a, c, galeria - 0.5, -galeria + 0.5, 0.8, furos, fora=pedra_ponte, dentro='sala', seed=31 + s, tampa=False)
        f = [(s * meia, -31), (s * meia, ponta)] if s < 0 else [(s * meia, ponta), (s * meia, -31)]
        fita(b, f, galeria - 0.62, 0.34, 0.22, 'CastleStoneLight', False, 'd')
        fita(b, f, -0.42, 0.42, 0.26, 'CastleStoneLight', False, 'k')
    muro(b, (-5.4, ponta - 0.4), (5.4, ponta - 0.4), galeria - 0.5, -galeria + 0.5, 0.8, [(5.4, 1.4, galeria, galeria + 2.3, 'porta')], fora=pedra_ponte, dentro='sala', seed=35, tampa=False)
    laje(b, -5.4, 5.4, -30.5, ponta - 0.4, galeria, 0.5, 'CastleStoneDark', piso='laje', seed=14)
    return b


def rebaixos():
    b = bloco('encostonorte')
    for s in (-1, 1): b.marca('cova', '', 0, -6.0, s * 25.4, 0, 6.6, 2.7, 2.6)


def encostos():
    for s, nome in ((1, 'encostonorte'), (-1, 'encostosul')):
        b = bloco(nome)
        pts = [(-9.4, s * 24.6), (9.4, s * 24.6), (9.4, s * 31), (-9.4, s * 31)]
        talude(b, pts, fundo + 2, -0.02 - 3.8, 1.6, rocha_grande, seed=40 + s, topo='CastleStoneDark')
        for x in (-7.8, 7.8): contraforte(b, x, s * 24.8, 180 if s > 0 else 0, -30, -4.2, 2.0, 2.4, 3, rocha_grande, seed=44 + s)
        b.casco([(x, y, z) for x, z in pts for y in (fundo + 2, galeria - 0.5)])
        for q in (-1, 1):
            x0, x1 = sorted((q * meia, q * 9.6))
            z0, z1 = sorted((s * 26.8, s * 32.0))
            b.k.tijolo(x0, galeria - 0.6, z0, x1, 0.0, z1, 'CastleStone', sem='b', topo='CastleStoneDark')
            b.solido(x0, galeria - 0.6, z0, x1, 0.0, z1)


def pista():
    b = bloco('pista')
    laje(b, -meia, meia, torre_z, 34.0, 0.0, 0.5, 'CastleStoneDark', furos=[(-5.6, -4.05, 22.7, 27.0)], piso='rua', seed=2)
    laje(b, -meia, meia, -34.0, -15.65, 0.0, 0.5, 'CastleStoneDark', furos=[(4.05, 5.6, -27.0, -22.7)], piso='rua', seed=3)
    with b.frame(0, 0, -torre_z - 0.1, 180): ponte_levadica(b, 0, 0.0, 0, 0, 6.6, 8.6, 0.0, 7.4)
    return b
