from CIDADELA_planta import *

x0, x1, z0, z1 = biblioteca
tx, tz, tr = mirante
vazio = (22.0, 33.0, -22.6, -11.4)
da_torre = [(tx - math.sqrt(max(0.0, 5.05 ** 2 - max(0.0, z - tz) ** 2)), x1, z - 0.3, z + 0.3) for z in [z0 + 0.25 + 0.6 * i for i in range(8)] if z - tz < 5.0]


def cascos():
    b = bloco('biblioteca')
    t = 0.8
    fachada = [dict(c=10.5, w=1.8, lo=nobre, hi=nobre + 2.8, tipo='porta', timpano=True)]
    for c in (4.0, 17.0): fachada.append(dict(c=c, w=1.6, lo=nobre + 1.2, hi=nobre + 5.2, tipo='janela'))
    fachada += [dict(c=10.5, w=4.4, lo=n1 + 0.7, hi=21.8, tipo='vitral'), dict(c=4.0, w=1.4, lo=n1 + 1.1, hi=n1 + 5.0, tipo='janela'), dict(c=17.0, w=1.4, lo=n1 + 1.1, hi=n1 + 5.0, tipo='janela')]
    muro(b, (x0, z1), (x1, z1), alto - 0.4, 22 - alto + 0.4, t, fachada, fora=[(14.6, 'castelo'), (None, 'paredao')], dentro='sala', seed=201, pontas=(0.4, 0.4))
    leste = []
    for z in (-9.0, -13.4, -17.8, -22.0):
        leste += [dict(c=z1 - z, w=1.3, lo=nobre + 3.4, hi=nobre + 5.6, tipo='janela_arco'), dict(c=z1 - z, w=1.5, lo=n1 + 1.2, hi=n1 + 5.4, tipo='janela')]
    muro(b, (x1, z1), (x1, tz + 3.6), alto - 0.4, 22 - alto + 0.4, t, leste, fora=[(14.6, 'castelo'), (None, 'paredao')], dentro='sala', seed=202, pontas=(0.4, 0.0))
    sul = []
    for x in (30.0, 25.2, 20.4): sul += [dict(c=tx - 4.4 - x, w=1.3, lo=nobre + 3.4, hi=nobre + 5.6, tipo='janela_arco'), dict(c=tx - 4.4 - x, w=1.5, lo=n1 + 1.2, hi=n1 + 5.4, tipo='janela')]
    muro(b, (tx - 4.4, z0), (x0, z0), alto - 0.4, 22 - alto + 0.4, t, sul, fora=[(14.6, 'castelo'), (None, 'paredao')], dentro='sala', seed=203, pontas=(0.0, 0.4))
    oeste = [dict(c=-9.0 - z0, w=1.5, lo=n1, hi=n1 + 2.6, tipo='arco'), dict(c=-9.6 - z0, w=1.6, lo=nobre, hi=nobre + 2.7, tipo='porta', folha=True), dict(c=-20 - z0, w=1.3, lo=n1 + 1.2, hi=n1 + 5.2, tipo='janela'), dict(c=-24.6 - z0, w=1.3, lo=n1 + 1.2, hi=n1 + 5.2, tipo='janela')]
    muro(b, (x0, z0), (x0, z1), alto - 0.4, 22 - alto + 0.4, t, oeste, fora=[(14.6, 'castelo'), (None, 'paredao')], dentro='sala', seed=204, pontas=(0.4, 0.4))
    for p, q, r in (((x0, z0), (x0, z1), (x1, z1)), ((x0, z1), (x1, z1), (x1, z0)), ((x1, z0), (x0, z0), (x0, z1))): cunhais(b, p, q, r, alto - 0.3, 21.7, t, 1.1)
    for y in (n1 - 0.5, 21.6): fita(b, [(tx - 4.6, z0), (x0, z0), (x0, z1), (x1, z1), (x1, tz + 3.8)], y, 0.34, 0.2, 'CastleStoneLight', False, 'd', desl=0.4)
    for z in (-11.2, -15.6, -20.0): contraforte(b, x1 + 0.4, z, 90, alto - 0.3, 20.8, 1.0, 1.2, 3, 'castelo', seed=int(-z))
    for x in (22.9, 27.7): contraforte(b, x, z0 - 0.4, 180, alto - 0.3, 20.8, 1.0, 1.2, 3, 'castelo', seed=int(x))
    zt = -23.2
    telhado(b, x0 - 0.4, x1 + 0.4, zt, z1 + 0.4, 22.0, 11.0, 'z', oitoes='paredao', dentro='sala', furos_oitao=[(1, 0, 4.2, 1.6, 5.8, 'rosacea'), (-1, -1.4, 1.6, 2.0, 5.2, 'janela')], caibros=3.6, seed=21, falhas=(), t=0.7)
    for z in (-10.4, -18.6): lucarna(b, x1 - 1.4, 23.72, z, 90, 1.4, 1.9, 2.4, seed=int(-z), inclina=1.009)
    laje(b, x0 - 0.4, x1 + 0.4, z0 - 0.4, zt + 0.3, 22.0, 0.4, 'CastleStoneDark', [(q[0], x1 + 0.4, q[2], q[3]) for q in da_torre] + [(tx - 5.0, x1 + 0.4, z0 - 0.4, z0 - 0.05)], teto='WoodDark', piso='lajota', seed=12)
    ameias(b, [(tx - 4.9, z0), (x0, z0), (x0, zt - 0.4)], 22.0, 0.15, 0.44, 0.95, 0.75, 1.25, 0.8, fechado=False, seed=14)
    vigamento(b, x0 + 0.4, x1 - 4.0, z0 + 0.4, zt, 21.6, 'x', 2.1, 0.28, 0.24)
    lanterna(b, 19.0, 24.6, -26.0, 90, 'poste', alcance=10)
    posto(b, 22.4, 22.0, -26.2, 180, 'arqueiro_oco', 10)
    saque(b, 26.0, 22.0, -26.8, 0, 'Outdoor', 0.5)
    laje(b, x0 + 0.3, x1 - 0.3, z0 + 0.3, z1 - 0.3, nobre, 0.6, 'CastleStoneDark', da_torre, piso='xadrez', seed=5, sem_teto=True)
    laje(b, x0 + 0.35, x1 - 0.35, z0 + 0.35, z1 - 0.35, n1, 0.36, 'PlankDark', [vazio, (17.4, 19.6, -25.6, -18.6), *da_torre], teto='WoodDark', lado='WoodDark', piso='tabua', seed=6)
    vigamento(b, x0 + 0.4, x1 - 0.4, z0 + 0.4, vazio[2], n1 - 0.36, 'z', 2.1, 0.26, 0.22, furos=[(17.4, 19.6, -25.6, -18.6)])
    vigamento(b, x0 + 0.4, x1 - 0.4, vazio[3], z1 - 0.4, n1 - 0.36, 'z', 2.1, 0.26, 0.22, furos=[(17.4, 19.6, -25.6, -18.6)])
    vigamento(b, x0 + 0.4, vazio[0], vazio[2], vazio[3], n1 - 0.36, 'x', 2.1, 0.26, 0.22, furos=[(17.4, 19.6, -25.6, -18.6)])
    vigamento(b, vazio[1], x1 - 0.4, vazio[2], vazio[3], n1 - 0.36, 'x', 2.1, 0.26, 0.22, furos=[(17.4, 19.6, -25.6, -18.6)])
    a, c, d, e = vazio
    for x in (a - 0.25, (a + c) / 2, c + 0.25):
        for z in (d - 0.25, (d + e) / 2, e + 0.25):
            if x == (a + c) / 2: continue
            coluna(b, x, z, nobre, n1 - 0.36, 0.26, 'WoodDark', 'CastleStoneDark', 8)
    for p, q in (((a, d), (c, d)), ((c, d), (c, e)), ((c, e), (a, e)), ((a, e), (a, d))): corrimao_madeira(b, p, q, n1)
    escada_ate(b, 18.5, -18.6, 0, nobre, n1, 1.7, cor='WoodLight', lado='WoodDark', guarda=(None, 'madeira'), piso=0.27, cheia=False)
    corrimao_madeira(b, (19.65, -25.6), (19.65, -18.6), n1)
    corrimao_madeira(b, (17.4, -25.6), (19.65, -25.6), n1)


def corrimao_madeira(b, a, c, y, h=1.0, passo=1.4):
    L = math.dist(a, c)
    n = max(1, round(L / passo))
    with b.frame(a[0], y, a[1], vento(a, c)):
        for i in range(n + 1): b.d.tijolo(L * i / n - 0.05, 0, -0.05, L * i / n + 0.05, h, 0.05, 'WoodDark', sem='b')
        b.d.tijolo(0, h - 0.06, -0.07, L, h + 0.03, 0.07, 'WoodLight', sem='ed')
        b.d.tijolo(0, 0.42, -0.025, L, 0.5, 0.025, 'WoodDark', sem='ed')
        b.solido(0, 0, -0.05, L, h, 0.05)


def ponte_alta(b, xa, xc, z, y, w=2.6, seed=1, coberta=False):
    e = (xa, xc) if xa < xc else (xc, xa)
    L = e[1] - e[0]
    muro(b, (e[0], z), (e[1], z), y - 2.6, 2.3, w, [(L / 2, L - 0.5, y - 2.6, y - 0.75, 'arco')] if L < 9 else [], fora='castelo', dentro='castelo', seed=seed, base=True, solido=False)
    b.k.quad((e[0], y - 0.3, z - w / 2), (e[1], y - 0.3, z - w / 2), (e[1], y - 0.3, z + w / 2), (e[0], y - 0.3, z + w / 2), 'CastleStoneDark')
    laje(b, e[0], e[1], z - w / 2, z + w / 2, y, 0.32, 'CastleStoneDark', piso='lajota', seed=seed)
    for s in (-1, 1):
        muro(b, (e[0], z + s * (w / 2 - 0.13)) if s > 0 else (e[1], z - w / 2 + 0.13), (e[1], z + s * (w / 2 - 0.13)) if s > 0 else (e[0], z - w / 2 + 0.13), y, 1.05, 0.26, fora='castelo', dentro='castelo', seed=seed + s, topo='CastleStoneLight')


def observatorio():
    b = bloco('observatorio')
    n, ri = 16, tr - 0.85
    portas = [dict(furo(0, 0, 1.45, nobre, nobre + 2.6, 'arco'), ang=315), dict(furo(0, 0, 1.45, n1, n1 + 2.6, 'arco'), ang=315), dict(furo(0, 0, 1.5, n3, n3 + 2.7, 'arco'), ang=202.5), dict(furo(0, 0, 1.4, n2, n2 + 2.5, 'arco'), ang=292.5)]
    janelas = [dict(furo(0, 0, 1.0, y + 1.3, y + 4.0, 'janela'), ang=a) for y, lista in ((n1, (45, 90, 135)), (n2, (22.5, 112.5, 180)), (n3, (0, 67.5, 112.5, 315))) for a in lista]
    janelas += [dict(furo(0, 0, 1.3, n4 + (0.95 if a != 0 else 0.0), n4 + 4.4, 'vazia', coluna=False), ang=a) for a in (0, 45, 90, 135, 180, 225, 270, 315)]
    portas.append(dict(furo(0, 0, 1.6, 0.3, 3.0, 'arco'), ang=0))
    torre(b, tx, tz, tr, -0.4, 40.2, 0.85, n, 0, portas + janelas, fora=[(alto, 'cripta'), (14.6, 'castelo'), (None, 'paredao')], dentro=[(nobre, 'cripta'), (n1, 'sala'), (None, 'reboco')], topo='nada', frisos=(n1 - 0.5, n2 - 0.4, n3 - 0.4, n4 - 0.4), seed=211)
    talude(b, poligono(tx, tz, tr / math.cos(math.pi / n), n), alto - 0.2, alto + 1.8, 0.5, seed=211)
    escada_torre(b, tx, tz, ri, [0.3, nobre, n1, n2, n3, n4], [92, 355, 144, 320, 109], 1, 1.55, 24, cor_piso='PlankDark', teto='WoodDark', piso='tabua')
    piso_redondo(b, tx, tz, ri + 0.1, 0.3, 0.6, 'CastleStoneDark', 16, piso='cripta')
    matacaes(b, poligono(tx, tz, tr / math.cos(math.pi / n), n), 40.2, 0.4, 0.8, 1.0, 0.34)
    r = tr + 0.35
    perfil = [(r, 40.4), (r * 0.93, 43.0), (r * 0.76, 45.4), (r * 0.5, 47.3), (r * 0.2, 48.3)]
    inteiro = {i: 4 for i in range(12)}
    inteiro.update({11: 1, 0: 0, 1: 0, 2: 1, 3: 3})
    for i in range(12):
        for j, ((ra, ya), (rc, yc)) in enumerate(zip(perfil, perfil[1:])):
            if j >= inteiro[i]: break
            p = [(*ponto_em(tx, tz, (i + d) * 30, q), y) for d, q, y in ((-0.5, ra, ya), (0.5, ra, ya), (0.5, rc, yc), (-0.5, rc, yc))]
            agua(b, *[(x, y, z) for x, z, y in p], 'ardosia', 0.3, 'reboco', seed=i * 5 + j, fiada=0.7)
    for i in range(12):
        fim = max(inteiro[i], inteiro[(i - 1) % 12], 2 if i in (0, 1, 2, 3) else 0)
        a = math.radians((i - 0.5) * 30)
        nervura(b, [(tx + math.sin(a) * (q - 0.3), y - 0.05, tz + math.cos(a) * (q - 0.3)) for q, y in perfil[:fim + 1]], 0.24, 0.22, 'AgedGoldDark', 'k') if fim else None
    remate(b, tx, 48.2, tz, 2.0)
    sacada(b, tx + math.sin(math.radians(202.5)) * (tr - 0.05), n3, tz + math.cos(math.radians(202.5)) * (tr - 0.05), 202.5, 3.4, 1.8)
    telescopio(b, tx - 0.4, n4, tz + 0.9, 0, 4, 1.7)
    armila(b, tx + 1.5, n4, tz - 0.9, 0.75)
    escrivaninha(b, tx - 1.4, n4, tz - 1.6, 30, 1.5, seed=9)
    quadro_notas(b, tx - 2.4, n4, tz + 0.2, 90, 1.5, 1.1, seed=3)
    caixa(b, tx + 0.6, n4, tz - 2.2, 0, 'nobre')
    papel(b, tx - 1.4, n4 + 0.82, tz - 1.6, 30, 'abismo_mirante')
    refletor(b, tx + 2.1, n4, tz + 1.4, 220, 1.9, alcance=10, duplo=False)
    posto(b, tx - 0.4, n4, tz - 0.4, 0, 'capitao_oco', 8)
    som(b, tx, n4 + 1.6, tz, 'TowerWind', 10, 0.35)
    cama_palha(b, tx - 1.2, n3, tz + 0.8, 40, 'ClothOlive')
    mesa_campo(b, tx + 1.2, n3, tz - 1.0, 140, 1.5, itens=('radio', 'cafe', 'papeis'))
    caixa_mer(b, tx + 0.2, n3, tz + 2.0, 10)
    papel(b, tx + 1.2, n3 + 0.78, tz - 1.0, 140, 'abismo_vigia')
    luz(b, tx, n3 + 3.0, tz, 'Frost', 8, 1.5, 0.02)
    saque(b, tx - 0.2, n3, tz - 1.6, 0, 'Camp', 0.5)
    globo(b, tx, n2, tz, 0.8, 3)
    estante_livros(b, tx + 1.9, n2, tz + 0.2, 270, 1.5, 2.2, seed=4)
    folhas_soltas(b, tx - 0.8, n2, tz + 1.4, 0.8, 9, 3)
    luz(b, tx, n2 + 3.4, tz, 'TorchGlow', 8.5, 1.6, 0.12)
    saque(b, tx - 1.2, n2, tz - 1.2, 0, 'Office', 0.5)
    posto(b, tx + 0.4, n2, tz + 1.6, 315, 'arqueiro_oco', 7)
    for i in range(3): caixote(b, tx + 0.9 - i * 0.9, n1, tz - 1.2 + (i % 2) * 0.5, i * 17, 0.8, coisa='LumeTeal', aberto=i == 1)
    luz(b, tx, n1 + 3.4, tz, 'TorchGlow', 8.5, 1.5, 0.12)
    luz(b, tx, nobre + 3.4, tz, 'TorchGlow', 8.5, 1.5, 0.12)
    armadura(b, tx + 1.6, nobre, tz + 0.4, 300, 1.05, 'lanca', 'ClothNavy', aceso=False)
    for y, a, tema in ((n4, 157.5, None), (n2, 45, 'veu'), (n2, 225, 'descida'), (n3, 247.5, 'castelo'), (n3, 157.5, None)):
        px, pz = ponto_em(tx, tz, a, ri - 0.02)
        if tema: tapecaria(b, px, y + 4.2, pz, a + 180, 1.7, 2.6, tema, 'CastleRoofDark')
        else: quadro(b, px, y + 2.2, pz, a + 180, 1.2, 0.9, 'veu', torto=6)
    for y in (n1, n2, n3):
        for a in range(0, 180, 45):
            with b.frame(tx, y - 0.3, tz, a + 11): b.d.tijolo(-0.1, -0.24, -3.0, 0.1, 0, 3.0, 'WoodDark', sem='tfc')
    estante_livros(b, *(lambda p: (p[0], n3, p[1]))(ponto_em(tx, tz, 90, ri - 0.45)), 270, 1.4, 2.3, seed=8, cheio=0.6)
    banqueta(b, tx - 0.6, n4, tz - 0.4)
    velas(b, tx - 1.0, n2, tz + 2.3, 6, 0.3, 4)
    area('observatorio', tx, nobre, tz, tr * 2, 31, tr * 2)


def recheio():
    b = bloco('biblioteca')
    estantes(b, x0 + 0.42, -14.9, 90, 5.6, nobre, 3.9, seed=1, escada_a=1)
    estantes(b, 24.6, z0 + 0.42, 0, 9.4, nobre, 3.1, seed=2, escada_a=3)
    estantes(b, x1 - 0.42, -16.0, -90, 15.0, nobre, 3.1, seed=3, escada_a=5, cheio=0.72)
    estantes(b, 21.0, z1 - 0.42, 180, 3.6, nobre, 1.12, seed=4), estantes(b, 33.6, z1 - 0.42, 180, 3.6, nobre, 1.12, seed=5)
    for x, z in ((25.4, -19.4), (29.6, -19.4)): estante_livros(b, x, nobre, z, 90, 4.0, 2.7, 0.8, 0.8, seed=int(x), dupla=True)
    for x, z in ((25.4, -14.0), (30.4, -14.0)): estante_livros(b, x, nobre, z, 90, 3.6, 2.7, 0.8, 0.7, seed=int(x) + 5, dupla=True)
    armila(b, 27.5, nobre, -16.8, 1.5)
    lustre(b, 27.5, 18.2, -17.0, 2.1, 16, 9.0, 18, 3.0, dois=True)
    for x, z in ((27.5, -11.6), (27.5, -20.6)): luz(b, x, nobre + 4.4, z, 'TorchGlow', 13, 2.8, 0.05)
    tapete(b, 26.0, 29.0, -12.6, -7.2, nobre, 'ClothNavy')
    escrivaninha(b, 21.4, nobre, -8.6, 200, 1.8, seed=1)
    cadeira(b, 21.6, nobre, -7.6, 200, almofada='CastleRoof', alta=True)
    leitoril(b, 24.6, nobre, -10.6, 160)
    leitoril(b, 30.6, nobre, -10.4, 200, True)
    mer(b, 'esqueleto', 33.8, nobre, -9.2, 180, 6, pose='mesa', roupa='jaleco', assento=0.47)
    cadeira(b, 33.8, nobre, -9.2, 180, 'WoodLight')
    mesa_campo(b, 33.8, nobre, -9.95, 0, 2.2, 0.85, itens=('livros', 'papeis', 'lampada', 'radio'))
    quadro_notas(b, 36.2, nobre, -7.8, 200, 2.0, 1.3, seed=4)
    refletor(b, 31.6, nobre, -7.8, 150, 2.1, alcance=13)
    refletor(b, 23.6, nobre, -25.6, 40, 2.1, alcance=12)
    for i, (x, z, g) in enumerate(((35.6, -11.6, 10), (36.4, -10.9, -8), (35.9, -12.6, 40))): caixa_mer(b, x, nobre, z, g, h=0.5 - 0.06 * i)
    caixote(b, 20.6, nobre, -25.2, 14, 0.85, aberto=True, coisa='LumeTeal')
    cabo(b, [(27.9, nobre + 0.03, -6.0), (29.4, nobre + 0.03, -7.0), (31.6, nobre + 0.03, -7.8), (33.0, nobre + 0.03, -9.0)], 0.035)
    cabo(b, [(27.6, nobre + 0.03, -6.0), (23.4, nobre + 0.03, -11.2), (22.6, nobre + 0.03, -24.0), (23.6, nobre + 0.03, -25.6)], 0.035, seed=4)
    pilha_livros(b, 27.0, nobre, -20.8, 6, 2, True)
    pilha_livros(b, 28.6, nobre, -12.4, 5, 3)
    folhas_soltas(b, 28.0, nobre, -13.6, 1.4, 14, 5)
    papel(b, 34.0, nobre + 0.785, -9.8, 180, 'abismo_cronica')
    papel(b, 24.6, nobre + 1.2, -10.6, 160, 'abismo_reino')
    caixa(b, 33.8, nobre, -23.4, -60, 'castelo')
    caixa(b, 18.6, n1, -13.0, 90, 'castelo')
    for x, z, y, tag, g in ((21.0, -8.8, nobre + 0.82, 'Office', 1), (29.6, -23.6, nobre, 'Office', 0), (36.0, -20.0, n1, 'Office', 0), (24.0, -25.6, n1, 'General', 0)): saque(b, x, y, z, 0, tag, 0.4, g)
    posto(b, 27.5, nobre, -9.2, 0, 'armadura_oca', 14)
    posto(b, 22.6, nobre, -24.0, 90, 'lanceiro_oco', 14)
    posto(b, 34.6, n1, -14.0, 270, 'arqueiro_oco', 12)
    posto(b, 27.0, n1, -9.2, 180, 'armadura_oca', 12)
    for yaw, x, z, comp, s in ((-90, x1 - 0.42, -11.2, 2.4, 11), (-90, x1 - 0.42, -15.6, 2.4, 12), (-90, x1 - 0.42, -19.9, 2.4, 13), (0, 27.6, z0 + 0.42, 2.9, 14), (0, 22.8, z0 + 0.42, 2.9, 15), (90, x0 + 0.42, -14.6, 6.4, 16), (180, 21.0, z1 - 0.42, 3.4, 17), (180, 34.0, z1 - 0.42, 3.4, 18)): estantes(b, x, z, yaw, comp, n1, 1.06 if s > 16 else 3.0, seed=s, cheio=0.75)
    mesa_longa(b, 35.0, n1, -24.6, 0, 3.0, 1.0, posta=False, seed=3)
    pilha_livros(b, 34.4, n1 + 0.81, -24.6, 4, 8)
    livro_aberto(b, 35.4, n1 + 0.81, -24.5, 160)
    banqueta(b, 35.0, n1, -23.5)
    for x, z in ((19.4, -7.2), (35.8, -7.2)): luz(b, x, n1 + 3.2, z, 'TorchGlow', 9, 1.6, 0.1)
    for x, z in ((20.0, -20.4), (35.4, -20.4), (27.5, -25.4)): luz(b, x, n1 + 3.0, z, 'TorchGlow', 9, 1.6, 0.1)
    for x, z, yaw in ((19.8, z1 - 0.42, 180), (x0 + 0.42, -20.6, 90)): tocha(b, x, nobre + 2.7, z, yaw, 9)
    lanterna(b, 34.8, nobre + 4.6, -16.8, 0, 'teto', haste=0.8, alcance=9)
    lanterna(b, 20.2, nobre + 4.6, -12.0, 0, 'teto', haste=0.8, alcance=9)
    area('biblioteca', 27.5, nobre, -17, 21, 12, 22)


def fora():
    b = bloco('biblioteca')
    ponte_alta(b, lado_x + 0.35, x0 - 0.3, -9.0, n1, seed=7)
    for i in range(3):
        with b.frame(27.5, alto + i * 0.2, z1 + 0.4): b.k.tijolo(-1.8 - (2 - i) * 0.35, 0, 0, 1.8 + (2 - i) * 0.35, 0.2, 1.2 - i * 0.35, 'CastleStoneLight', sem='bt')
    b.casco([(27.5 + s * 1.9, y, z) for s in (-1, 1) for y, z in ((alto, z1 + 1.7), (nobre, z1 + 0.45), (alto, z1 + 0.3))])
    for s in (-1, 1): lanterna(b, 27.5 + s * 1.7, alto + 3.2, z1 + 0.42, 0, alcance=9)
    b.casco([(x0 - 0.4 + dx, y, -9.6 + s * 1.1) for s in (-1, 1) for y, dx in ((alto, -1.3), (nobre, 0), (alto, 0))])
    for i in range(3): b.k.tijolo(x0 - 1.45 + i * 0.35, alto + i * 0.2, -10.7, x0 - 0.3, alto + (i + 1) * 0.2, -8.5, 'CastleStoneLight', sem='bd')
    estandarte(b, 22.6, 20.6, z1 + 0.42, 0, 1.3, 5.4, 'CastleRoof', seed=2)
    estandarte(b, 32.4, 20.6, z1 + 0.42, 0, 1.3, 5.4, 'CastleRoof', seed=6)
    hera(b, 36.6, 21.4, z1 + 0.42, 0, 2.6, 7.5, 5)
    hera(b, x1 + 0.42, 20.8, -8.0, 90, 2.2, 8.0, 6)


def saber():
    cascos()
    observatorio()
    recheio()
    fora()


vistas = {
    'b_entra': ((27.5, nobre + 1.7, -7.0), (27.5, nobre + 3.4, -20), 17), 'b_mesa': ((29.4, nobre + 1.7, -11.2), (35.0, nobre + 1.0, -8.6), 20), 'b_alto': ((20.2, n1 + 1.7, -24.8), (31.0, nobre + 4.4, -12), 17),
    'b_teto': ((32.0, nobre + 1.7, -21.6), (25.0, 25, -13), 16), 'b_obs': ((tx - 2.4, n4 + 1.7, tz - 2.0), (tx + 0.8, n4 + 1.7, tz + 3), 16), 'b_vigia': ((tx + 2.2, n3 + 1.7, tz + 1.8), (tx - 0.6, n3 + 0.9, tz - 1.2), 17), 'b_fora': ((44, alto + 1.7, 12), (28, 22, -12), 17), 'b_atras': ((20, alto + 6, -56), (32, 24, -28), 19), 'b_escada': ((24.0, nobre + 1.7, -25.0), (18.4, nobre + 3.4, -20), 18)}
