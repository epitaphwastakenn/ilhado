from ABISMO_castelos_moveis import *

sala_x, sala_t, norte, sul = 8.8, 1.2, -2.6, -36.0
vaos = 6
passo_vao = (norte - sul - sala_t) / vaos
pilares = [norte - sala_t / 2 - passo_vao * i for i in range(1, vaos)]
meios = [norte - sala_t / 2 - passo_vao * (i + 0.5) for i in range(vaos)]


def peitoril(b, a, c, y, h=0.95, cor='CastleStone', topo='CastleStoneLight', passo=0.5, solido=True, falhas=0.0, seed=1):
    rng = random.Random(seed)
    L = math.dist(a, c)
    with b.frame(a[0], y, a[1], vento(a, c)):
        n = max(1, round(L / passo))
        m = max(1, round(L / 2.4))
        for i in range(m):
            u0, u1 = L * i / m, L * (i + 1) / m
            if rng.random() < falhas: continue
            b.k.tijolo(u0, h - 0.16, -0.15, u1, h, 0.15, topo, sem='ed')
            if solido: b.solido(u0, 0, -0.12, u1, h, 0.12)
            for q in range(max(1, round(n / m))):
                u = u0 + (u1 - u0) * (q + 0.5) / max(1, round(n / m))
                b.d.tijolo(u - 0.07, 0.1, -0.07, u + 0.07, h - 0.16, 0.07, cor, sem='bc')
        b.k.tijolo(0, 0, -0.13, L, 0.12, 0.13, cor, sem='bed')
        for i in range(m + 1): b.k.tijolo(L * i / m - 0.13, 0, -0.17, L * i / m + 0.13, h + 0.1, 0.17, cor, sem='b', topo=topo)


def salao():
    b = bloco('salao')
    X, h = sala_x, 19.0
    fs = [furo(0, norte, 6.4, salao_piso, 5.0, 'portal', larg=0.6, flecha=5.0), furo(0, sul, 8.4, mezanino, 8.7, 'portal', larg=0.55, flecha=5.4)]
    for s in (-1, 1): fs.append(furo(s * 6.95, norte, 1.4, mezanino, mezanino + 2.5, 'porta'))
    for i, z in enumerate(meios):
        for s in (-1, 1):
            if i == 1 or (i == 3 and s < 0): fs.append(furo(s * X, z, 1.5, mezanino, mezanino + 2.6, 'porta'))
            else: fs.append(furo(s * X, z, 1.8, 2.2, 7.6, 'vitral' if (i + (s > 0)) % 3 else 'vazia', coluna=True))
    fs += [furo(-X, meios[4], 1.7, -7.8, -4.6, 'vazia', coluna=False), furo(X, meios[4], 1.6, -7.4, -4.8, 'vazia', coluna=False), furo(X, meios[2], 1.2, -7.0, -5.0, 'grade')]
    paredes(b, ret(-X, X, sul, norte), -10.0, h, sala_t, fs, fora=molhado, dentro=molhado_dentro, cunhal=1.1, seed=401, tampa=False)
    casca = ret(-X - 0.6, X + 0.6, sul - 0.6, norte + 0.6)
    fita(b, casca, 8.5, 0.5, 0.3, 'CastleStoneLight', True, 'k')
    fita(b, [(X + 0.6, norte + 0.6), (X + 0.6, sul - 0.6), (-X - 0.6, sul - 0.6), (-X - 0.6, norte + 0.6)], -0.2, 0.34, 0.16, 'CastleStoneLight', False, 'd')
    for z in pilares + [sul + 0.4]:
        for s in (-1, 1): contraforte(b, s * (X + 0.6), z, 90 * s, -9.0, 7.6, 1.1, 1.7, 3, estilo('castelo', relevo=0.05), seed=round(-z))
    laje(b, -X + 0.6, X - 0.6, sul + 0.6, norte - 0.6, salao_piso, 1.0, 'CastleStoneDark', piso='xadrez', seed=402)
    laje(b, -3.3, 3.3, norte - 0.7, norte + 4.0, salao_piso, 1.0, 'CastleStoneDark', piso='laje', seed=403)
    for s in (-1, 1):
        a, c = (s * 5.3, sul + 0.6), (s * 5.3, norte - 0.6)
        arcada(b, a, c, salao_piso, mezanino - 0.35 - salao_piso, vaos, passo_vao - 1.15, 7.9, 0.85, e=estilo('sala'), tampa=False, seed=404 + s)
        x0, x1 = sorted((s * 4.85, s * (X - 0.6)))
        buraco = [(x0 - 1, x1 + 1, pilares[3] + 0.3, pilares[2] - 0.2)] if s < 0 else [(4.0, 7.0, pilares[1] + 0.6, pilares[0] - 1.4)]
        laje(b, x0, x1, sul + 0.6, norte - 0.6, mezanino, 0.35, 'CastleStoneDark', furos=buraco, piso='lajota', seed=406 + s)
        trechos = [(sul + 4.4, pilares[3] + 0.3), (pilares[2] - 0.2, norte - 0.7)] if s < 0 else [(sul + 4.4, pilares[1] + 0.6), (pilares[0] - 1.4, norte - 0.7)]
        for z0, z1 in trechos: peitoril(b, (s * 4.98, z0), (s * 4.98, z1), mezanino, falhas=0.12, seed=round(z0 * 3 + s))
        for z in pilares:
            coluna(b, s * 5.3, z, mezanino, 6.0, 0.42, 'CastleStone', feixe=True)
            if s > 0:
                muro(b, (-5.7, z), (5.7, z), 5.6, 4.6, 0.75, [(5.7, 9.7, 5.6, 9.5, 'ogiva')], fora='sala', dentro='sala', seed=round(z * 7), pedras=False, topo='CastleStoneLight')
                for q in (-1, 1): b.k.tijolo(*sorted((q * 5.6, q * (X - 0.6)))[:1], 5.7, z - 0.16, sorted((q * 5.6, q * (X - 0.6)))[1], 6.1, z + 0.16, 'WoodDark')
    viga_caida(b, (-6.4, mezanino + 0.16, pilares[3] - 0.6), (-6.7, mezanino + 0.2, pilares[2] + 0.9), 0.42)
    laje(b, -4.85, 4.85, sul + 0.6, sul + 4.4, mezanino, 0.35, 'CastleStoneDark', piso='lajota', seed=409)
    peitoril(b, (-4.9, sul + 4.3), (4.9, sul + 4.3), mezanino, falhas=0.25, seed=410)
    for x in (-3.4, 3.4): coluna(b, x, sul + 4.1, salao_piso, mezanino - 0.35, 0.44, 'CastleStone', n=8)
    b.k.tijolo(-4.9, mezanino - 0.85, sul + 3.88, 4.9, mezanino - 0.35, sul + 4.32, 'CastleStoneLight', sem='c')
    telhado(b, -X - 0.6, X + 0.6, sul - 0.6, norte + 0.6, 9.0, 8.6, 'z', 'ardosia', 0.5, 'castelo', 1.0, furos_oitao=[(1, 0, 1.8, 1.2, 4.6, 'vitral'), (-1, 0, 1.8, 1.6, 4.4, 'vazia')], falhas=[(1, -5.4, 5.6, 2.4, 9.8), (1, 9.6, 3.4, 5.4, 10.6), (-1, 3.4, 6.4, 3.6, 10.8), (-1, -11.2, 3.2, 1.2, 6.0)], seed=411)
    tesouras(b, -X - 0.4, X + 0.4, sul, norte, 9.0, 8.6, 'z', passo_vao)
    for x in (-1.4, 1.4): b.k.tijolo(x - 0.14, mezanino, sul - 0.18, x + 0.14, 5.4 if x < 0 else 3.1, sul + 0.18, 'CastleStoneLight', sem='b')
    b.k.tijolo(-4.2, 3.0, sul - 0.14, -1.2, 3.24, sul + 0.14, 'CastleStoneLight', sem='e')
    for u in range(5): b.d.box((3.2 - 0.5 * u, mezanino + 0.12, sul + 1.2 + 0.5 * (u % 3)), (0.5, 0.22, 0.34), 'CastleStoneLight', (u * 40, 6, 9), 0.03)
    for s in (-1, 1):
        torreao(b, s * (X + 0.7), norte + 0.5, 1.75, -10.0, 13.0, 7.2, ((0, 3.4), (s * 72, 6.6), (0, 9.6)), 412 + s, bandeira='CastleBanner')
        torreao(b, s * (X + 0.7), sul - 0.5, 1.5, 3.2, 11.6, 6.0, ((180, 8.0), (s * 108, 8.0)), 414 + s, pe=2.6)
    for z in (meios[1], meios[4]): lucarna(b, X - 1.4, 10.7, z, 90, 1.5, 1.8, 2.4, seed=round(-z), inclina=8.6 / (X + 0.6))
    lucarna(b, -X + 1.4, 10.7, meios[3], -90, 1.5, 1.8, 2.4, seed=417, inclina=8.6 / (X + 0.6))
    return b


def banquete():
    i = bloco('banquete')
    y = salao_piso
    for s in (-1, 1):
        for q, z in enumerate((-10.4, -17.4, -24.2)):
            if s > 0 and q == 1:
                with i.frame(1.9, y + 0.42, z, 86, 0, 24): mesa_longa(i, 0, 0, 0, 0, 5.4, 1.3, False, 33, toalha='CastleBannerDark')
                continue
            mesa_longa(i, s * 2.2, y, z, 90, 6.0, 1.35, True, 40 + q + s, toalha='CastleBanner')
            for d in (-1, 1): banco(i, s * 2.2 + d * 1.1, y, z + 0.3 * d, 90, 5.0, tomba=(q == 2 and d > 0))
    for q in range(3): laje(i, -5.0 + 0.5 * q, 5.0 - 0.5 * q, sul + 0.6, sul + 6.6 - 0.55 * q, y + 0.2 * (q + 1), 0.2, 'CastleStoneLight' if q % 2 else 'CastleStone', piso='nobre' if q == 2 else None, seed=420 + q)
    trono(i, 0, y + 0.6, sul + 2.6, 0, 1.15, degraus=1, larg=2.6)
    lapide(i, ['A MESA ESPERA'], 0, -4.0, sul + 0.62, 0, 0.42, cor='CastleStone', moldura_='CastleStoneLight', brilha='LumeCyan')
    for s in (-1, 1): cadeira(i, s * 2.4, y + 0.6, sul + 2.5, 0, almofada='CastleBanner', alta=True, bracos=True)
    mesa_longa(i, 0, y + 0.6, sul + 4.9, 0, 6.4, 1.2, True, 51, toalha='CastleRoof')
    caixa(i, -3.6, y + 0.6, sul + 1.4, 20, 'nobre')
    caixa(i, 6.8, y, meios[3], -90, 'castelo')
    bau(i, 3.6, y + 0.6, sul + 1.5, -25, 1.1, 66, True)
    for s in (-1, 1): castical(i, s * 4.2, y + 0.6, sul + 4.6, 5, 1.15, alto=True)
    lustre(i, 0, 1.3, pilares[0], 1.5, 12, 7.15, 14, 2.4)
    lustre(i, 0, 0.9, pilares[3], 1.5, 12, 7.55, 14, 2.4)
    with i.frame(-0.4, y + 0.36, pilares[2] + 0.4, 20, 13, 9):
        lustre(i, 0, 0, 0, 1.5, 12, 0.4, 9, 1.8)
    corrente_ferro(i, (0.2, y + 1.6, pilares[2]), (1.9, y + 0.1, pilares[2] - 2.6), 0.3, camada='m', folga=0.3)
    for k, (x, z, r, h) in enumerate(((-7.0, meios[0], 1.0, 2.4), (7.2, meios[1], 0.8, 1.8), (-7.2, meios[3], 1.1, 2.8), (7.0, meios[5], 1.0, 2.2), (-3.9, meios[5] + 3.6, 0.6, 1.2), (3.9, meios[0] - 1.2, 0.7, 1.4), (-6.9, meios[5] + 0.6, 0.8, 1.7))): cristais(i, x, y, z, r, h, 7, cores=('LumeBlue', 'LumeTeal', 'VeilBlue'), nucleo='LumeCyan', seed=430 + k)
    for x, z, a, f in ((0, meios[1], 15, 2.8), (0, meios[3], 15, 2.8), (0, sul + 4.6, 11, 2.0), (0, norte + 2.4, 11, 2.0)): luz(i, x, y + 2.6, z, 'LumeTeal', a, f, 0.03, 0.4)
    armadura(i, -6.6, y, meios[2], 200, 1.0, tomba=True, pedestal=False, seed=6)
    armadura(i, 6.6, y, norte - 1.8, 160, 1.0, 'lanca', seed=7)
    entulho(i, 6.4, y, meios[2] + 0.6, 1.5, 12, 0.8, 441)
    entulho(i, -6.6, y, (pilares[2] + pilares[3]) / 2, 1.8, 14, 0.9, 442)
    for x, z, t in ((-3.6, -21.0, 20), (3.4, -12.6, -35), (0.8, -28.4, 60)):
        with i.frame(x, agua_y - 0.12, z, t, 74, 10): barril(i, 0, -0.4, 0, s=0.9)
    for x, z, t in ((1.2, -6.6, 30), (-1.7, -14.8, 100)):
        with i.frame(x, agua_y + 0.02, z, t, 4, -3): i.m.tijolo(-0.9, -0.05, -0.16, 0.9, 0.0, 0.16, 'PlankDark')
    nenufares(i, -6.6, meios[1], 1.4, 6, 445)
    nenufares(i, 6.4, meios[4], 1.5, 7, 446)
    saque(i, -2.2, y + 0.81, -10.4, 0, 'Kitchen', 0.5, 1)
    saque(i, 2.2, y + 0.81, -24.0, 0, 'Bar', 0.5, 1)
    saque(i, 0.0, y + 1.42, sul + 4.9, 0, 'Living', 0.5, 1)
    area('banquete', 0, y, (norte + sul) / 2, 17, 8, 33, 0, True)
    i = bloco('mezanino')
    y = mezanino
    for s in (-1, 1):
        for z in pilares:
            if s < 0 and z == pilares[3]: continue
            with i.frame(s * 4.86, y - 0.3, z, -90 * s): estandarte(i, 0, 0, 0, 0, 1.1, 5.0, rasgado=0.3, seed=round(-z + s), vara=True)
    for k, (s, z) in enumerate(((-1, meios[0]), (1, meios[2]), (1, meios[4]), (-1, meios[5]))): tocha(i, s * 8.18, y + 2.0 if k else y + 2.0, z + (1.8 if k % 2 else -1.8), -90 * s, 9.5, seed=k)
    estante_livros(i, 7.72, y, meios[5] + 1.9, -90, 1.6, 2.4, seed=52, cheio=0.6)
    banco(i, -7.4, y, meios[0] - 1.8, 90, 2.0)
    armadura(i, 7.5, y, meios[3] + 0.2, -90, 1.0, 'alabarda', 'ClothNavy', seed=8)
    caixa(i, -7.4, y, meios[4] - 1.4, 90, 'castelo')
    corrente_velas(i, ((-4.0, sul + 1.4), (4.0, sul + 1.4)), y, 6, 53)
    saque(i, 6.6, y, meios[4], 0, 'Living')
    saque(i, -6.6, y, meios[2] + 1.4, 0, 'Clothing')
    posto(i, -6.6, y, meios[1] + 0.6, 0, 'armadura_oca', 14)
    posto(i, 6.6, y, meios[3], 0, 'lanceiro_oco', 14)
    for x, z in ((-7.9, pilares[0]), (7.9, pilares[2])): hera(i, x, 7.0, z, 90 if x < 0 else -90, 1.8, 4.2, round(-z))
    area('mezanino', 0, y, (norte + sul) / 2, 17, 9, 33, 0, True)


def escadaria():
    b = bloco('escadaria')
    escada(b, 0, 1.3, 0, salao_piso, 0.0, 12.6, 'CastleStoneLight', 'CastleStone', cheia=True, base=-10.4)
    for s in (-1, 1):
        a, c = ((-8.2, norte + 0.5), (-8.2, 15.6)) if s < 0 else ((8.2, 15.6), (8.2, norte + 0.5))
        muro(b, a, c, -10.4, 10.4, 3.7, (), fora=molhado, dentro=molhado, seed=450 + s, topo='CastleStoneDark')
        pavimento(b, *sorted((s * 6.4, s * 10.0)), norte + 0.6, 15.5, 0.0, 'lajota', seed=452 + s)
        escada(b, s * 7.2, -0.9, 180, 0.0, mezanino, 2.0, 'CastleStoneLight')
        peitoril(b, (s * 6.5, 0.4), (s * 6.5, 12.6), 0.0, falhas=0.1, seed=454 + s)
        for z2, z3 in (((-1.6, 11.4),) if s < 0 else ((-0.2, 1.1), (3.7, 11.4))): peitoril(b, (s * 9.9, z2), (s * 9.9, z3), 0.0, falhas=0.2, seed=456 + s)
        estatua(b, s * 8.2, 0, 14.0, 0, 2.3, 'lume', h_base=1.6)
        lanterna(b, s * 8.2, 2.62, 6.4, -90 * s, 'poste', 'LumeCyan', 11, 2.0)
        braseiro(b, s * 5.6, 0, 16.2, 1.2, 12)
    laje(b, -15.0, 15.0, 14.2, 19.4, 0.03, 1.2, 'CastleStoneDark', piso='lajota', seed=458)
    for x, z, r, n in ((-4.6, 5.4, 1.4, 6), (4.9, 4.4, 1.3, 6), (3.4, 7.4, 0.8, 3)): nenufares(b, x, z, r, n, round(x * 3 + z))
    barco_vivo(b, 3.6, 3.4, 150, 'a')
    luz(b, 0, -5.6, 4.0, 'LumeTeal', 11, 1.8, 0.03, 0.4)
    posto(b, -7.6, 0, 9.0, 0, 'armadura_oca', 14)


def terraco_do_veu():
    b = bloco('varanda')
    x, z0, z1, y = 8.0, -45.0, sul - 0.6, mezanino
    pts = [(-x, z1), (x, z1), (x, z0 + 3.0), (4.6, z0), (-4.6, z0), (-x, z0 + 3.0)]
    talude(b, pts, -10.5, y - 0.35, 0.9, dict(estilo('lodo'), fiada=1.0, pedra=(1.4, 3.0)), seed=461)
    laje_pol(b, pts, y, 0.4, 'CastleStoneDark', sem_teto=True)
    b.casco([(px, yy, pz) for px, pz in pts for yy in (-10.5, y)])
    pavimento(b, -x + 0.4, x - 0.4, z0 + 0.4, z1, y, 'nobre', dentro=lambda u, w: dentro_de(pts, u, w), seed=462)
    fita(b, pts, y - 0.36, 0.38, 0.22, 'CastleStoneLight', True, 'k')
    peitoril(b, (-x + 0.2, z1 - 0.2), (-x + 0.2, z0 + 3.1), y, seed=463)
    peitoril(b, (-x + 0.2, z0 + 3.1), (-4.6, z0 + 0.2), y, seed=464)
    peitoril(b, (-4.6, z0 + 0.2), (-2.2, z0 + 0.2), y, seed=465)
    peitoril(b, (2.2, z0 + 0.2), (4.6, z0 + 0.2), y, falhas=0.3, seed=466)
    peitoril(b, (4.6, z0 + 0.2), (x - 0.2, z0 + 3.1), y, falhas=0.7, seed=467)
    escada(b, 0, z0 - 6.0, 0, -3.4, y, 4.2, 'CastleStoneLight', 'CastleStone', ('muro', 'muro'), cheia=True, base=-10.5)
    for s in (-1, 1): banco_pedra(b, s * 4.4, y, z0 + 3.4, 180 + s * 28)
    telescopio(b, -2.8, y, z0 + 1.6, 180, 20, 1.15)
    refletor(b, 6.4, y, z1 - 1.4, 200, 2.2, True, 'Frost', 12, 1.8, False)
    cabo(b, [(6.2, y + 0.03, z1 - 1.3), (4.0, y + 0.03, z1 - 0.3), (3.8, y + 0.03, sul + 2.0), (-4.6, y + 0.03, sul + 3.0), (-7.2, y + 0.03, sul + 3.4), (-7.6, y + 0.03, meios[3])], seed=71)
    corrente_velas(b, ((-6.0, z0 + 3.6), (6.0, z0 + 3.6)), y, 7, 468)
    musgo(b, -5.8, y, z1 - 1.6, 1.1, 469)
    barco_vivo(b, -3.6, z0 - 4.4, 200, 'a', 1.2)
    barco_vivo(b, 4.2, z0 - 3.0, 165, 'c', 1.3, 4.8)
    luz(b, -9.4, -4.0, z1 - 1.0, 'LumeTeal', 14, 2.0, 0.03, 0.4)
    luz(b, 9.4, -4.0, z1 - 1.0, 'LumeTeal', 14, 2.0, 0.03, 0.4)
    caixa(b, -6.6, y, z1 - 1.0, 60, 'castelo')
    saque(b, 1.8, y, z0 + 3.6, 0, 'Outdoor')
    posto(b, 0.0, y, z0 + 2.2, 180, 'armadura_oca', 12)
    b.marca('vista', '', 0, y + 1.7, z0 + 2.4, 180, 0, 0, 0)


def banco_pedra(b, x, y, z, yaw=0, w=1.9):
    with b.frame(x, y, z, yaw):
        b.k.tijolo(-w / 2, 0.38, -0.24, w / 2, 0.5, 0.24, 'CastleStoneLight')
        for s in (-1, 1): b.k.tijolo(s * (w / 2 - 0.3) - 0.13, 0, -0.18, s * (w / 2 - 0.3) + 0.13, 0.38, 0.18, 'CastleStone', sem='bc')
        b.solido(-w / 2, 0, -0.24, w / 2, 0.5, 0.24)
