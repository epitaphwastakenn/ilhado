from CIDADELA_planta import *
from CIDADELA_saber import corrimao_madeira, ponte_alta

px, pfrente = 46.0, 14.0
tumba = (20.0, 45.0, -21.0, 13.0)
cela = (-45.0, -28.0, -19.6, 13.0)
adega = (-45.0, -17.6, -34.0, -20.0)
eixo_seg, seg_z = -5.4, -12.0
sx_, sz_, sr = -5.4, -32.9, 2.7
chao = 0.3
claustro = (0.0, 31.0, -56.0, -36.0)
sopro = (15.5, -46.0)


def colar(b, x, z, r, meia, y, t, cor, n=16):
    borda = lambda a: tuple(v * meia / max(abs(math.sin(a)), abs(math.cos(a))) for v in (math.sin(a), math.cos(a)))
    for i in range(n):
        a0, a1 = math.tau * (i - 0.5) / n, math.tau * (i + 0.5) / n
        cantos = sorted({a0, a1} | {q for q in [math.pi / 4 + k * math.pi / 2 for k in range(-2, 6)] if a0 < q < a1})
        for p, q in zip(cantos, cantos[1:]):
            d, e = borda(p), borda(q)
            f = [(x + math.sin(p) * r, y, z + math.cos(p) * r), (x + d[0], y, z + d[1]), (x + e[0], y, z + e[1]), (x + math.sin(q) * r, y, z + math.cos(q) * r)]
            b.k.quad(*f, cor)
            b.casco([(v[0], yy, v[2]) for v in f for yy in (y - t, y)])


def paredoes():
    c = [(-px + 0.5, pfrente - 0.5), (px - 0.5, pfrente - 0.5), (px - 0.5, -52.2), (39.2, -57.9), (-39.2, -57.9), (-px + 0.5, -52.2)]
    grades_o = [furo(-px + 0.5, z, 1.3, 5.2, 6.7, 'grade') for z in (9.6, 3.2, -8.6, -15.0)] + [furo(-px + 0.5, -2.4, 1.6, chao, 2.9, 'porta', folha='ferro')]
    grades_l = [furo(px - 0.5, z, 1.3, 5.4, 7.2, 'grade') for z in (8.0, 0.0, -8.0, -16.0)]
    frente = [furo(36.0, pfrente - 0.5, 2.0, chao, 3.4, 'arco')] + [furo(x, pfrente - 0.5, 1.3, 5.4, 7.2, 'grade') for x in (25.0, 30.6, 41.4)]
    lados = (('podio_f', 0, frente), ('podio_l', 1, grades_l), ('podio_t', 2, []), ('podio_t', 3, []), ('podio_t', 4, []), ('podio_o', 5, grades_o))
    for nome, i, fs in lados:
        b = bloco(nome)
        dentro = 'cripta' if i < 2 else 'escuro'
        paredes(b, c, -0.6, alto + 0.6, 1.0, fs, pula=[j for j in range(6) if j != i], fora='forte', dentro=dentro, seed=500 + i, musgo=3.4, tampa=False)
        p, q = c[i], c[(i + 1) % 6]
        d = (Vector(q) - Vector(p)).normalized()
        n = Vector((-d.y, d.x)) * 0.5
        L = math.dist(p, q)
        abre = [(36.0, pfrente, 3.0)] if i == 0 else [(-px, -2.4, 3.0)] if i == 5 else []
        a, e = Vector(p) + n - d * 0.5, Vector(q) + n + d * 0.5
        if i == 0: partes = [(tuple(a), (-5.9, pfrente)), ((5.9, pfrente), tuple(e))]
        else: partes = [(tuple(a), tuple(e))]
        for u, w in partes: talude(b, [u, w], 0, 3.0, 1.15, fechado=False, abre=abre, seed=50 + i)
        m = max(1, round(L / 7.6))
        for j in range(m):
            t = (j + 0.5) / m
            u = Vector(p) + d * L * t + n
            if i == 0 and abs(u.x) < 8 or any(math.dist(u, (x, z)) < 2.4 for x, z, _ in abre) or i in (1, 5) and -29 < u.y < -10: continue
            contraforte(b, u.x, u.y, math.degrees(math.atan2(n.x, n.y)), 0, alto - 0.8, 1.3, 1.5, 2, 'forte', seed=j + i * 10)
        fita(b, [tuple(a), tuple(e)], alto - 0.42, 0.42, 0.22, 'CastleStoneLight', False, 'k')


def tampa():
    b = bloco('terraco')
    furos = [(tx_ - 5.35, tx_ + 5.35, tz_ - 5.35, tz_ + 5.35), (-20.4, -18.0, -27.4, -19.6), (sx_ - 2.4, sx_ + 2.4, sz_ - 2.4, sz_ + 2.4)]
    laje(b, -px, px, -52.2, pfrente, alto, 0.5, 'CastleStoneDark', furos, teto='CavernRock')
    laje_pol(b, [(-px, -52.2), (px, -52.2), (39.6, -58.75), (-39.6, -58.75)], alto, 0.5, 'CastleStoneDark', sem_lado=True)
    colar(b, tx_, tz_, 5.2, 5.35, alto, 0.5, 'CastleStoneDark')
    colar(b, sx_, sz_, 2.35, 2.4, alto, 0.5, 'CastleStoneDark', 8)
    predios = [(-13.6, 13.6, -30.6, 6.6), (16.6, 38.4, -28.4, -5.6), (-38.4, -16.6, -28.4, -5.6), (-30.4, -13.8, -51.8, -35.2), (33, 44, -34.5, -23.5), (0, 31, -56, -36), *furos]
    for x0, x1, z0, z1, s in ((-px + 1, px - 1, -4.4, pfrente - 1, 1), (-px + 1, px - 1, -52, -4.4, 2)): pavimento(b, x0, x1, z0, z1, alto, 'patio', [q for q in predios], seed=s)
    vaos = {'f': [(-5.6, 5.6)], 'o': [(-28.4, -25.6), (-37.4, -34.6)], 'l': [(-28.4, -25.6), (-37.4, -34.6)]}

    def beira(p, q, livre, eixo):
        d = (Vector(q) - Vector(p)).normalized()
        L = math.dist(p, q)
        cortes = []
        for lo, hi in livre:
            u = sorted(((lo - p[eixo]) / d[eixo], (hi - p[eixo]) / d[eixo]))
            cortes.append(u)
        antes, trechos = 0.0, []
        for lo, hi in sorted(cortes):
            if lo > antes + 0.4: trechos.append((antes, lo))
            antes = hi
        if L > antes + 0.4: trechos.append((antes, L))
        for lo, hi in trechos: ameias(b, [tuple(Vector(p) + d * lo), tuple(Vector(p) + d * hi)], alto, -0.3, 0.5, 0.95, 0.75, 1.3, 0.9, fechado=False, seed=round(lo * 3), falhas=0.06, friso=False)
    beira((-px, pfrente), (px, pfrente), vaos['f'], 0)
    beira((px, pfrente), (px, -52.2), vaos['l'], 1)
    beira((-px, -52.2), (-px, pfrente), vaos['o'], 1)


tx_, tz_ = mirante[0], mirante[1]


def escadaria():
    b = bloco('escadaria')
    meio = alto / 2
    L1 = escada(b, 0, 36.4, 180, 0, meio, escadaria_w, guarda=('muro', 'muro'), piso=0.34, espelho=0.18, alto=1.0)
    z1 = 36.4 - L1
    patamar = 3.4
    z2 = z1 - patamar
    b.k.tijolo(-escadaria_w / 2 - 0.3, 0, z2, escadaria_w / 2 + 0.3, meio, z1, 'CastleStone', sem='btf', topo='CastleStoneDark')
    pavimento(b, -escadaria_w / 2, escadaria_w / 2, z2, z1, meio, 'nobre', seed=3)
    b.solido(-escadaria_w / 2 - 0.3, 0, z2, escadaria_w / 2 + 0.3, meio, z1)
    for s in (-1, 1): balaustrada(b, [(s * (escadaria_w / 2 + 0.14), z1 if s > 0 else z2), (s * (escadaria_w / 2 + 0.14), z2 if s > 0 else z1)], meio, cheia=True)
    L2 = escada(b, 0, z2, 180, meio, alto, escadaria_w, guarda=('muro', 'muro'), piso=0.34, espelho=0.18, alto=1.0, base=0.0)
    z3 = z2 - L2
    b.k.tijolo(-escadaria_w / 2 - 0.3, 0, pfrente - 0.2, escadaria_w / 2 + 0.3, alto, z3, 'CastleStone', sem='btf', topo='CastleStoneDark')
    pavimento(b, -escadaria_w / 2, escadaria_w / 2, pfrente, z3, alto, 'nobre', seed=4)
    b.solido(-escadaria_w / 2 - 0.3, 0, pfrente - 0.2, escadaria_w / 2 + 0.3, alto, z3)
    rng = random.Random(2)
    for s in (-1, 1):
        x = s * (escadaria_w / 2 + 0.285)
        e = dict(estilo('forte'), relevo=0.5)
        f = [(x, 0, 36.4), (x, 0, z1), (x, meio + 1.0, z1), (x, 1.2, 36.4)]
        reveste(b, f if s > 0 else [f[1], f[0], f[3], f[2]], e, rng, 3)
        f = [(x, 0, z1), (x, 0, z2), (x, meio + 0.9, z2), (x, meio + 0.9, z1)]
        reveste(b, f if s > 0 else [f[1], f[0], f[3], f[2]], e, rng, 4)
        f = [(x, 0, z2), (x, 0, z3), (x, alto + 1.0, z3), (x, meio + 1.2, z2)]
        reveste(b, f if s > 0 else [f[1], f[0], f[3], f[2]], e, rng, 5)
        estatua(b, s * 8.4, 0, 37.4, 0, 2.9, 'espada' if s < 0 else 'lume', h_base=1.9)
        lanterna(b, s * (escadaria_w / 2 - 0.5), meio + 2.6, (z1 + z2) / 2, -90 * s, 'poste', alcance=12)
        lanterna(b, s * (escadaria_w / 2 - 0.5), alto + 2.6, z3 - 0.6, -90 * s, 'poste', alcance=12)
    tapete(b, -1.6, 1.6, z2 + 0.4, z1 - 0.3, meio + 0.012, 'CastleBanner', rasgos=1)
    for s in (-1, 1): posto(b, s * 3.4, meio, (z1 + z2) / 2, 0, 'lanceiro_oco', 16)


def cripta():
    b = bloco('cripta')
    x0, x1, z0, z1 = tumba
    muro(b, (x0, z0), (x0, z1), -0.4, 8.9, 0.6, [(seg_z - z0, 1.8, chao, chao + 2.6, 'arco')], fora='caverna', dentro='cripta', seed=601, tampa=False)
    muro(b, (x1, z0), (x0, z0), -0.4, 8.9, 0.6, [(x1 - tx_, 1.8, chao, chao + 2.8, 'arco')], fora='caverna', dentro='cripta', seed=602, tampa=False, lados='d')
    laje(b, x0, x1, z0, z1, chao, 0.7, 'CavernRock', piso='cripta', seed=61, sem_teto=True)
    for s in (-1, 1): muro(b, *(((tx_ - 1.1, z0 - 3.4), (tx_ - 1.1, z0 + 0.1)) if s < 0 else ((tx_ + 1.1, z0 + 0.1), (tx_ + 1.1, z0 - 3.4))), -0.4, 4.0, 0.4, fora='caverna', dentro='cripta', seed=605 + s, lados='d')
    laje(b, tx_ - 1.2, tx_ + 1.2, z0 - 3.4, z0 + 0.2, chao, 0.6, 'CavernRock', piso='cripta')
    b.k.quad((tx_ - 1.1, 3.6, z0 - 3.4), (tx_ + 1.1, 3.6, z0 - 3.4), (tx_ + 1.1, 3.6, z0 + 0.1), (tx_ - 1.1, 3.6, z0 + 0.1), 'CavernRock')
    nx, nz = 4, 5
    dx, dz = (x1 - x0) / nx, (z1 - z0) / nz
    for i in range(nx):
        for j in range(nz): abobada(b, x0 + dx * i, x0 + dx * (i + 1), z0 + dz * j, z0 + dz * (j + 1), 4.4, 3.6, 'CavernRock', 'CastleStoneDark', 3, 'AgedGoldDark' if (i + j) % 2 else None, bordas=False)
    for i in range(nx + 1):
        for j in range(nz + 1):
            x, z = x0 + dx * i, z0 + dz * j
            if 0 < i < nx and 0 < j < nz: coluna(b, x, z, chao, 4.5, 0.42, 'CastleStoneDark', 'StoneBlockDark', 8, feixe=(i + j) % 2 == 0)
            if i < nx and 0 < j < nz: nervura(b, [(x + dx / 2 + u, 4.4 + v - 0.02, z) for u, v in curva_arco('ogiva', dx, 3.6, 4)], 0.4, 0.26, 'CastleStoneDark')
            if j < nz and 0 < i < nx: nervura(b, [(x, 4.4 + v - 0.02, z + dz / 2 + u) for u, v in curva_arco('ogiva', dz, 3.6, 4)], 0.4, 0.26, 'CastleStoneDark')
    m = bloco('cripta_tumbas')
    for i, (x, z, a, br) in enumerate(((x0 + dx * 1.5, z0 + dz * 0.6, False, None), (x0 + dx * 1.5, z0 + dz * 1.55, False, None), (x0 + dx * 1.5, z0 + dz * 3.5, False, None), (x0 + dx * 2.5, z0 + dz * 0.6, False, None), (x0 + dx * 2.5, z0 + dz * 2.5, False, None), (x0 + dx * 2.5, z0 + dz * 3.5, True, 'LumeTeal'))): sarcofago(m, x, chao, z, (0, 90, 0, 0, 90, 0)[i], aberto=a, brilho=br, seed=i)
    tx, tz = x0 + dx * 0.62, seg_z
    for i in range(2): m.k.tijolo(tx - 1.7 + i * 0.4, chao, tz - 3.0 + i * 0.4, tx + 1.9 - i * 0.4, chao + 0.22 * (i + 1), tz + 3.0 - i * 0.4, 'CastleStoneLight' if i else 'CastleStone', sem='b')
    m.solido(tx - 1.7, chao, tz - 3.0, tx + 1.9, chao + 0.22, tz + 3.0)
    m.solido(tx - 1.3, chao, tz - 2.6, tx + 1.5, chao + 0.44, tz + 2.6)
    with m.frame(tx + 0.1, chao + 0.44, tz, 0, 0, 0, 1.35): sarcofago(m, 0, 0, 0, 0, aberto=True, brilho='LumeBlue', tampa_='CastleStoneLight')
    estatua(m, x0 + 1.2, chao, tz - 4.6, 90, 1.9, 'lume', h_base=0.9)
    estatua(m, x0 + 1.2, chao, tz + 4.6, 90, 1.9, 'espada', h_base=0.9)
    for j in range(5):
        z = z0 + dz * (j + 0.5)
        if j == 2: continue
        for y, corpo in ((chao + 0.5, True), (chao + 1.75, False), (chao + 3.0, True)):
            if j % 2 and y > 3: continue
            with m.frame(x1 - 0.01, y, z, 270):
                m.k.tijolo(-1.5, -0.12, 0, 1.5, 0, 0.7, 'CastleStoneDark', sem='tb')
                m.d.tijolo(-1.62, -0.12, 0, -1.4, 1.2, 0.72, 'CastleStoneDark', sem='tb')
                m.d.tijolo(1.4, -0.12, 0, 1.62, 1.2, 0.72, 'CastleStoneDark', sem='tb')
            nicho_ossos(m, x1 - 0.68, y, z, 270, 2.6, 0.9, 0.62, int(z * 7 + y * 3), corpo, brilho=corpo and j == 1)
        m.solido(x1 - 0.75, chao, z - 1.6, x1, chao + 4.2, z + 1.6)
    ossos(m, x0 + dx * 3.3, chao, z0 + dz * 2.6, 1.4, 12, 3, 5)
    ossos(m, x0 + dx * 1.0, chao, z0 + dz * 4.6, 1.0, 8, 4, 3)
    pequeno = lambda x, z, s: cristais(m, x, chao, z, 0.9, 1.7, 6, seed=s, alcance=8)
    pequeno(x0 + 0.9, z0 + dz * 0.4, 61), pequeno(x0 + 0.8, z0 + dz * 4.5, 62), pequeno(x0 + dx * 2.0, z0 + 0.8, 63)
    poca(m, x0 + dx * 2.0, chao, z0 + dz * 2.1, 2.0, 'LumeTeal', seed=4)
    luz(m, x0 + dx * 2.0, chao + 1.0, z0 + dz * 2.1, 'LumeTeal', 10, 1.8, 0.03, 0.5)
    cogumelos(m, x0 + dx * 2.6, chao, z0 + dz * 1.9, 0.8, 7, 0.5, 5)
    for x, z, g in ((x0 + dx * 3 - 0.5, z0 + dz * 4, 270), (x0 + dx * 2 + 0.5, z0 + dz * 4, 90), (x0 + dx * 1 + 0.5, z0 + dz * 1, 90), (x0 + dx * 3 - 0.5, z0 + dz * 1, 270), (x0 + dx * 2 - 0.5, z0 + dz * 3, 270)): tocha(b, x, chao + 2.5, z, g, 9)
    for x, z in ((tx + 2.4, tz - 2.4), (tx + 2.4, tz + 2.4)): castical(m, x, chao, z, 5, alto=True, alcance=7)
    velas(m, x0 + dx * 2.5, chao + 1.05, z0 + dz * 3.5 + 0.7, 5, 0.3, 3)
    refletor(m, x0 + dx * 2.2, chao, z0 + dz * 3.9, 200, 1.9, alcance=10, duplo=False)
    caixa_mer(m, x0 + dx * 2.6, chao, z0 + dz * 4.1, 20)
    fita_zebrada(m, (x0 + dx * 2.1, chao, z0 + dz * 3.0), (x0 + dx * 3.0, chao, z0 + dz * 3.0))
    papel(m, x0 + dx * 2.6, chao + 0.52, z0 + dz * 4.1, 20, 'abismo_cripta')
    lapide(m, ['O REI SUBIU'], x0 + 0.31, chao + 3.1, tz, 90, 0.34)
    caixa(m, x0 + dx * 3.4, chao, z0 + dz * 0.4, 0, 'castelo')
    caixa(m, tx - 1.0, chao, tz + 5.9, 90, 'nobre')
    saque(m, x0 + dx * 2.2, chao, z0 + dz * 4.6, 0, 'Church', 0.6)
    saque(m, x0 + dx * 3.2, chao, z0 + dz * 2.2, 0, 'General', 0.6)
    posto(m, tx + 3.2, chao, tz, 90, 'capitao_oco', 16)
    posto(m, x0 + dx * 2.6, chao, z0 + dz * 1.4, 0, 'armadura_oca', 14)
    posto(m, x0 + dx * 3.2, chao, z0 + dz * 3.9, 0, 'armadura_oca', 14)
    som(m, x0 + dx * 2.0, chao + 1, z0 + dz * 2.1, 'CrystalHum', 16, 0.35)
    area('cripta', (x0 + x1) / 2, chao, (z0 + z1) / 2, x1 - x0, 8, z1 - z0)
    area('cripta_tumbas', (x0 + x1) / 2, chao, (z0 + z1) / 2, x1 - x0, 8, z1 - z0)


def tunel(b, a, c, w=2.2, y=chao, h=2.9, seed=1, aberto=(False, False), furos_e=(), furos_d=(), cruza=(0.0, 0.0)):
    L = math.dist(a, c)
    with b.frame(a[0], 0, a[1], vento(a, c)):
        muro(b, (0, w / 2 + 0.2), (L, w / 2 + 0.2), y - 0.4, h + 0.7, 0.4, furos_e, fora='caverna', dentro='cripta', seed=seed, lados='d', solido=True)
        muro(b, (L, -w / 2 - 0.2), (0, -w / 2 - 0.2), y - 0.4, h + 0.7, 0.4, furos_d, fora='caverna', dentro='cripta', seed=seed + 1, lados='d', solido=True)
        laje(b, 0, L, -w / 2, w / 2, y, 0.6, 'CavernRock', piso='cripta', seed=seed, sem_teto=True)
        berco(b, cruza[0], L - cruza[1], -w / 2, w / 2, y + h - 0.7, 0.75, 'x', 'CavernRock', 'CastleStoneDark', 6, 3.2)
        b.solido(0, y + h + 0.05, -w / 2 - 0.4, L, y + h + 0.3, w / 2 + 0.4)


def passagem():
    b = bloco('passagem')
    x0 = tumba[0]
    tunel(b, (x0 - 0.2, seg_z), (eixo_seg + 1.1, seg_z), seed=701, cruza=(0.0, 2.2))
    tunel(b, (eixo_seg, seg_z - 1.1), (eixo_seg, sz_ + sr - 0.3), seed=711, cruza=(2.2, 0.0))
    muro(b, (eixo_seg - 1.3, seg_z - 1.1), (eixo_seg - 1.3, seg_z + 1.3), chao - 0.4, 3.6, 0.4, [(1.1, 1.9, chao, chao + 2.7, 'arco')], fora='cripta', dentro='cripta', seed=721, lados='fd')
    escada_rei(b)
    muro(b, (eixo_seg - 1.1, seg_z + 1.3), (eixo_seg + 1.2, seg_z + 1.3), chao - 0.4, 3.6, 0.4, fora='caverna', dentro='cripta', seed=722, lados='d')
    laje(b, eixo_seg - 1.1, eixo_seg + 1.1, seg_z - 1.1, seg_z + 1.1, chao, 0.6, 'CavernRock', piso='cripta', sem_teto=True)
    b.k.quad((eixo_seg - 1.2, chao + 3.0, seg_z - 1.2), (eixo_seg + 1.2, chao + 3.0, seg_z - 1.2), (eixo_seg + 1.2, chao + 3.0, seg_z + 1.2), (eixo_seg - 1.2, chao + 3.0, seg_z + 1.2), 'CavernRock')
    b.k.quad((eixo_seg - 1.2, chao + 3.0, seg_z + 1.2), (eixo_seg + 1.2, chao + 3.0, seg_z + 1.2), (eixo_seg + 1.2, chao + 3.0, seg_z - 1.2), (eixo_seg - 1.2, chao + 3.0, seg_z - 1.2), 'CastleStoneDark')
    n, ri = 10, sr - 0.55
    portas = [dict(furo(0, 0, 1.2, chao, chao + 2.4, 'arco'), ang=0), dict(furo(0, 0, 1.2, nobre, nobre + 2.4, 'arco'), ang=0), dict(furo(0, 0, 1.2, n1, n1 + 2.4, 'arco'), ang=288)]
    portas += [dict(furo(0, 0, 0.4, y, y + 1.4, 'seteira'), ang=a) for y, a in ((12.0, 144), (15.0, 216), (18.2, 72))]
    torre(b, sx_, sz_, sr, -0.4, 21.5, 0.55, n, 0, portas, fora=[(alto, 'cripta'), (None, 'castelo')], dentro='cripta', topo='cone', h_telhado=7.0, frisos=(n1 - 0.5,), seed=731)
    escada_torre(b, sx_, sz_, ri, [chao, nobre, n1], sentido=1, porta=[0, 0, 288])
    piso_redondo(b, sx_, sz_, ri + 0.05, chao, 0.6, 'CavernRock', 10)
    laje(b, sx_ - 0.7, sx_ + 0.7, sz_ + sr - 0.6, fundo_z - 0.3, nobre, 0.4, 'CastleStoneDark')
    for s in (-1, 1): muro(b, *(((sx_ - 0.75, sz_ + sr - 0.5), (sx_ - 0.75, fundo_z - 0.4)) if s < 0 else ((sx_ + 0.75, fundo_z - 0.4), (sx_ + 0.75, sz_ + sr - 0.5))), nobre - 0.6, 3.4, 0.3, fora='castelo', dentro='cripta', seed=735 + s)
    b.k.quad((sx_ - 0.9, nobre + 2.8, fundo_z - 0.4), (sx_ - 0.9, nobre + 2.8, sz_ + sr - 0.6), (sx_ + 0.9, nobre + 2.8, sz_ + sr - 0.6), (sx_ + 0.9, nobre + 2.8, fundo_z - 0.4), 'CastleStoneLight')
    b.k.quad((sx_ + 0.6, nobre + 2.45, fundo_z - 0.4), (sx_ + 0.6, nobre + 2.45, sz_ + sr - 0.6), (sx_ - 0.6, nobre + 2.45, sz_ + sr - 0.6), (sx_ - 0.6, nobre + 2.45, fundo_z - 0.4), 'CavernRock')
    xa, xc, z = -20.7, sx_ - sr + 0.4, sz_ + 0.8
    L = xc - xa
    for s in (-1, 1): muro(b, (xa, z + 1.25) if s > 0 else (xc, z - 1.25), (xc, z + 1.25) if s > 0 else (xa, z - 1.25), n1 - 2.6, 6.2, 0.4, [(L * 0.27, 4.6, n1 - 2.6, n1 - 0.6, 'arco'), (L * 0.73, 4.6, n1 - 2.6, n1 - 0.6, 'arco'), (L * 0.27, 0.3, n1 + 1.0, n1 + 2.3, 'seteira'), (L * 0.73, 0.3, n1 + 1.0, n1 + 2.3, 'seteira')], fora='castelo', dentro='cripta', seed=741 + s, base=True)
    laje(b, xa - 0.4, xc + 0.3, z - 1.1, z + 1.1, n1, 0.4, 'CastleStoneDark', piso='cripta')
    telhado(b, xa, xc, z - 1.5, z + 1.5, n1 + 3.6, 1.7, 'x', beiral=0.25, seed=8, ponta=False)
    for x in (xa + L * 0.5,): coluna(b, x, z, alto, n1 - 2.6, 0.7, 'CastleStone', quadrada=True)
    cristais(b, eixo_seg + 1.0, chao, -25.4, 1.0, 2.0, 6, yaw=0, seed=71, alcance=8)
    cristais(b, eixo_seg + 1.05, chao + 1.6, -22.0, 0.6, 1.0, 5, roll=70, seed=72)
    cristais(b, 5.0, chao, seg_z - 0.9, 0.7, 1.2, 5, seed=73, alcance=7)
    for x, z, g in ((15.0, seg_z - 1.1, 0), (8.0, seg_z + 1.1, 180), (1.5, seg_z - 1.1, 0), (eixo_seg - 1.1, -16.4, 90), (eixo_seg - 1.1, -22.6, 90), (eixo_seg + 1.1, -28.6, 270)): tocha(b, x, chao + 1.75, z, g, 7)
    for x, y, zz in ((sx_, 5.4, sz_ + 1.2), (sx_, nobre + 2.8, sz_), (sx_, n1 + 2.7, sz_), (-14, n1 + 2.7, z)): luz(b, x, y, zz, 'TorchGlow', 7, 1.2, 0.16, 2.0)
    velas(b, 11.6, chao, seg_z + 0.8, 5, 0.2, 7), velas(b, -4.6, chao, -17.0, 4, 0.2, 8)
    papel(b, 9.0, chao + 0.02, seg_z - 0.5, 60, 'abismo_passagem')
    ossos(b, eixo_seg - 0.5, chao, -20.0, 0.6, 8, 5, 1)
    area('passagem', 3, chao, -20, 36, 20, 28, aberta=True)


def escada_rei(b):
    x, w = eixo_seg - 1.5, 2.0
    L = 6.4
    for s in (-1, 1): muro(b, (x - L, seg_z + 1.15) if s > 0 else (x, seg_z - 1.15), (x, seg_z + 1.15) if s > 0 else (x - L, seg_z - 1.15), chao - 0.4, 6.8, 0.3, fora='caverna', dentro='cripta', seed=760 + s, lados='d')
    escada(b, x - 0.5, seg_z, 270, chao, chao + 3.1, w, 'CastleStone', 'CastleStoneDark', (None, None), 0.33, True, 0.22, base=-0.3)
    muro(b, (x - L, seg_z - 1.2), (x - L, seg_z + 1.2), chao - 0.4, 6.8, 0.3, fora='cripta', dentro='cripta', seed=763)
    b.k.quad((x - L, chao + 5.9, seg_z - 1.2), (x + 0.2, chao + 3.0, seg_z - 1.2), (x + 0.2, chao + 3.0, seg_z + 1.2), (x - L, chao + 5.9, seg_z + 1.2), 'CavernRock')
    b.casco([(xx, yy, seg_z + s * 1.2) for s in (-1, 1) for xx, yy in ((x - L, chao + 5.9), (x + 0.2, chao + 3.0), (x - L, chao + 6.3), (x + 0.2, chao + 3.4))])
    rng = random.Random(11)
    degrau = lambda d: chao + min(3.1, math.ceil(max(0.0, d) / 0.33) * 3.1 / 15)
    for i in range(26):
        t = rng.random()
        s = rng.uniform(0.35, 0.95)
        camada = rng.randint(0, round(t * 4))
        d = 2.9 + t * 2.6
        with b.frame(x - 0.5 - d, degrau(d) + s * 0.3 + camada * 0.42, seg_z + rng.uniform(-0.85, 0.85), rng.random() * 360, rng.uniform(-14, 14), rng.uniform(-14, 14)): b.d.tijolo(-s * 0.7, -s * 0.35, -s * 0.5, s * 0.7, s * 0.35, s * 0.5, rng.choice(('CastleStone', 'CavernRockLight', 'CastleStoneDark', 'CavernRock')))
    b.casco([(xx, yy, seg_z + s * 1.1) for s in (-1, 1) for xx, yy in ((x - 3.0, chao + 1.4), (x - 3.9, chao + 3.6), (x - 5.0, chao + 5.2), (x - 6.2, chao + 5.4), (x - 6.2, chao + 2.4))])
    for j in range(10):
        za, zc = seg_z - 0.99 + 1.98 * j / 10, seg_z - 0.99 + 1.98 * (j + 1) / 10
        ya = chao + 2.08 - 0.07 * math.sin(math.pi * (j + 0.5) / 10)
        b.d.tijolo(x - 2.21, ya - 0.035, za, x - 2.19, ya + 0.035, zc, 'Hazard' if j % 2 == 0 else 'MetalDark')
    for s in (-1, 1): b.d.tijolo(x - 2.24, chao + 2.03, seg_z + s * 0.99 - 0.02, x - 2.16, chao + 2.13, seg_z + s * 0.99 + 0.02, 'MetalDark')
    lapide(b, ['ATE A PEDRA', 'E NAO ALEM'], eixo_seg - 0.2, chao + 1.55, seg_z + 1.09, 180, 0.17)
    caixa_mer(b, x + 1.2, chao, seg_z + 0.8, 180, 0.7, 0.4)
    papel(b, x + 1.2, chao + 0.44, seg_z + 0.8, 180, 'abismo_escada')
    luz(b, x - 1.0, chao + 2.5, seg_z, 'Frost', 7, 1.4, 0.05)
    refletor(b, eixo_seg + 0.8, chao, seg_z + 0.8, 250, 1.5, alcance=7, duplo=False)


def masmorra():
    b = bloco('masmorra')
    x0, x1, z0, z1 = cela
    muro(b, (x1, z1), (x1, z0), -0.4, 8.9, 0.5, fora='caverna', dentro='cripta', seed=801, lados='d', tampa=False)
    muro(b, (x0, z0), (x1, z0), -0.4, 8.9, 0.6, [(13.2, 1.8, chao, chao + 2.7, 'arco')], fora='cripta', dentro='cripta', seed=802, tampa=False)
    laje(b, x0, x1, z0, z1, chao, 0.7, 'CavernRock', piso='cripta', seed=81, sem_teto=True)
    berco(b, x0, x1, z0 + 0.3, z1, 5.0, 3.2, 'z', 'CavernRock', 'CastleStoneDark', 8, 5.4)
    corredor = -36.0
    zs = [z1, 6.4, 0.2, -5.0, -12.2, z0 + 0.3]
    for i, (za, zc) in enumerate(zip(zs, zs[1:])):
        if i > 0: muro(b, (x0, za), (corredor, za), chao - 0.1, 4.2, 0.4, fora='cripta', dentro='cripta', seed=810 + i)
        if i == 2: continue
        grade_cela(b, (corredor, za - 0.2), (corredor, zc + 0.2), chao, 3.0, porta=abs(za - zc) / 2, aberta=(75, 60, 0, 85, 80)[i])
        b.k.tijolo(corredor - 0.2, chao + 3.0, zc, corredor + 0.2, chao + 4.1, za, 'CastleStoneDark')
        m = (za + zc) / 2
        cama_palha(b, x0 + 1.2, chao, m + 0.8, 0, ('ClothBrown', 'ClothOlive')[i % 2], i)
        cama_palha(b, x0 + 3.4, chao, m + 0.9, 90, ('JumpOrange', 'ClothNavy')[i % 2], i + 9), caixa_mer(b, x0 + 4.6, chao, m - 1.2, 20 + i * 30, 0.7, 0.4)
        correntes_parede(b, x0 + 0.02, chao + 2.0, m - 1.0, 90, 2)
        if i == 0: mer(b, 'esqueleto', x0 + 1.0, chao, m - 1.0, 90, 20 + i, pose='encostado', roupa='jaleco')
        if i == 3: ossos(b, x0 + 1.4, chao, m - 1.0, 0.8, 7, 7)
        if i == 1: ossos(b, x0 + 4, chao, m, 1.0, 9, 5)
    for z in (3.2, -8.6): barril(b, x1 - 0.8, chao, z, 0), barril(b, x1 - 1.4, chao, z - 0.6, 30, aberto=True, liquido='AquaDeep')
    mesa_longa(b, x1 - 2.6, chao, -1.0, 90, 2.6, 1.0, seed=33)
    banqueta(b, x1 - 3.8, chao, -0.6), banqueta(b, x1 - 3.7, chao, -1.8)
    suporte_armas(b, x1 - 0.26, chao, 6.0, 270, 2.0, 7)
    for z, g, x in ((9.4, 270, x1 - 0.26), (1.6, 270, x1 - 0.26), (-6.4, 270, x1 - 0.26), (-15.0, 270, x1 - 0.26)): tocha(b, x, chao + 2.6, z, g, 10)
    luz(b, -41.0, chao + 2.6, -2.4, 'TorchGlow', 8, 1.3, 0.12)
    caixa(b, x0 + 2.6, chao, 7.0, 0, 'castelo')
    papel(b, x1 - 2.5, chao + 0.82, -0.6, 90, 'abismo_celas')
    saque(b, x0 + 3.4, chao, -9.6, 0, 'General', 0.5), saque(b, x1 - 2.6, chao + 0.82, -1.6, 0, 'Tools', 0.3, 1)
    posto(b, x1 - 4.6, chao, -4.6, 270, 'armadura_oca', 14), posto(b, x1 - 4.8, chao, 7.4, 180, 'lanceiro_oco', 14)
    area('masmorra', (x0 + x1) / 2, chao, (z0 + z1) / 2, x1 - x0, 8, z1 - z0)
    c = bloco('adega')
    x0, x1, z0, z1 = adega
    muro(c, (x0 + 0.0, z0), (x1, z0), -0.4, 8.9, 0.6, fora='cripta', dentro='caverna', seed=821, lados='f', tampa=False)
    muro(c, (x1 + 0.3, z1 + 0.4), (x1 + 0.3, z0), -0.4, 10.0, 0.6, fora='caverna', dentro='cripta', seed=822, lados='d', tampa=False)
    muro(c, (-28.0, z1), (-20.7, z1), -0.4, 8.9, 0.6, fora='caverna', dentro='cripta', seed=823, lados='d', tampa=False)
    muro(c, (-20.55, -31.2), (-20.55, z1 + 0.4), -0.4, 10.0, 0.4, fora='cripta', dentro='cripta', seed=824, tampa=False)
    laje(c, x0, x1, z0, z1 + 0.4, chao, 0.7, 'CavernRock', piso='cripta', seed=82, sem_teto=True)
    dx = 8.1
    for i in range(3): abobada(c, x0 + dx * i, x0 + dx * (i + 1), z0, (z0 + z1) / 2, 4.4, 3.6, 'CavernRock', 'CastleStoneDark', 3, None, bordas=False), abobada(c, x0 + dx * i, x0 + dx * (i + 1), (z0 + z1) / 2, z1, 4.4, 3.6, 'CavernRock', 'CastleStoneDark', 3, None, bordas=False)
    for i in (1, 2): coluna(c, x0 + dx * i, (z0 + z1) / 2, chao, 4.5, 0.55, 'CastleStoneDark', 'StoneBlockDark', 8)
    escada(c, -18.95, -31.7, 0, chao, nobre, 2.75, 'CastleStone', 'CastleStoneDark', (None, None), 0.27, True, 0.211, base=-0.3)
    muro(c, (-17.0, -19.45), (-20.8, -19.45), -0.4, 9.3, 0.3, fora='caverna', dentro='caverna', seed=825, lados='', tampa=False)
    pipas(c, -41.0, chao, z0 + 1.6, 0, 3, 2.0, 2), pipas(c, -34.4, chao, z0 + 1.4, 0, 3, 1.6, 2), pipas(c, -41.4, chao, z1 - 1.4, 180, 3, 1.7, 2)
    for i in range(5): barril(c, -27.4 + (i % 3) * 0.75, chao, -21.0 - (i // 3) * 0.75, i * 30, 1.0, aberto=i == 2)
    for i in range(3): caixote(c, -30.6 - i * 1.0, chao, -32.8 + (i % 2) * 0.4, i * 12, 0.85, aberto=i == 1, coisa='FungusCap')
    mesa_longa(c, -31.6, chao, -25.6, 0, 2.8, 1.0, seed=36), banco(c, -31.6, chao, -24.6, 0, 2.4)
    for x, z, g in ((-36.9, (z0 + z1) / 2 + 0.6, 0), (-24.0, z1 - 0.32, 180), (-24.0, z0 + 0.32, 0)): tocha(c, x, chao + 2.6, z, g, 10)
    luz(c, -19.2, 6.4, -27.0, 'TorchGlow', 8, 1.4, 0.12)
    castical(c, -31.0, chao + 0.8, -25.7, 3, 1.0, alcance=9), caneco(c, -32.2, chao + 0.8, -25.4), caneco(c, -32.5, chao + 0.8, -25.9, 'HollowSteel', 1.0, False, 80), jarro(c, -31.8, chao + 0.8, -25.8)
    lanterna(c, -40.8, chao + 3.7, -30.4, 0, 'teto', haste=0.5, alcance=10)
    cogumelos(c, -44.0, chao, -27.0, 0.7, 6, 0.4, 9, alcance=5)
    caixa(c, -43.8, chao, -29.6, 90, 'castelo')
    saque(c, -31.4, chao + 0.82, -25.6, 0, 'Bar', 0.3, 1), saque(c, -37.6, chao, -22.4, 0, 'Bar', 0.6)
    posto(c, -27.0, chao, -27.4, 0, 'armadura_oca', 14)
    area('adega', (x0 + x1) / 2, chao, (z0 + z1) / 2, x1 - x0, 8, z1 - z0)


def laterais():
    for s in (-1, 1):
        b = bloco('podio_o' if s < 0 else 'podio_l')
        x = s * (px + 1.75)
        L = escada(b, x, -12.0, 180, 0, alto, 2.6, guarda=('muro' if s > 0 else None, 'muro' if s < 0 else None))
        z = -12.0 - L
        b.k.tijolo(x - 1.6, 0, z - 2.7, x + 1.6, alto, z, 'CastleStone', sem='bf', topo='CastleStoneDark')
        b.solido(x - 1.6, 0, z - 2.7, x + 1.6, alto, z)
        balaustrada(b, [(x + s * 1.45, z), (x + s * 1.45, z - 2.6), (s * (px + 0.1), z - 2.6)], alto, cheia=True)
        i = 5 if s < 0 else 3
        zb = -36.0
        p, q = contorno[i], contorno[(i + 1) % 8]
        t = (zb - p[1]) / (q[1] - p[1])
        xm = abs(p[0] + (q[0] - p[0]) * t) - 1.1
        c = bloco('ponte_o' if s < 0 else 'ponte_l')
        w, y = 2.8, alto
        e = (px - 0.1, xm)
        comp = e[1] - e[0]
        a0, a1 = sorted((s * e[0], s * e[1]))
        n = 3
        fs = [(comp * (j + 0.5) / n, comp / n - 1.5, -0.6, 7.6, 'arco') for j in range(n)]
        for lado in (-1, 1): muro(c, (a0, zb + lado * w / 2) if lado > 0 else (a1, zb - w / 2), (a1, zb + lado * w / 2) if lado > 0 else (a0, zb - w / 2), -0.6, alto + 0.64, 0.5, fs, fora='castelo', dentro='escuro', seed=880 + s + lado * 3, solido=False)
        for j in range(n + 1):
            u = a0 + comp * j / n
            c.solido(u - 0.75, 0, zb - w / 2, u + 0.75, alto - 0.5, zb + w / 2)
        for j in range(n):
            cm = a0 + comp * (j + 0.5) / n
            m = comp / n - 1.5
            curva = [(u, 7.6 - m / 2 + v) for u, v in curva_arco('arco', m, m / 2, 5)]
            for (u0, v0), (u1, v1) in zip(curva, curva[1:]): c.k.quad((cm + u0, v0, zb - w / 2), (cm + u0, v0, zb + w / 2), (cm + u1, v1, zb + w / 2), (cm + u1, v1, zb - w / 2), 'CastleStoneDark')
            for u in (-m / 2, m / 2):
                f = [(cm + u, -0.6, zb - w / 2), (cm + u, -0.6, zb + w / 2), (cm + u, 7.6 - m / 2, zb + w / 2), (cm + u, 7.6 - m / 2, zb - w / 2)]
                c.k.quad(*(f if u < 0 else f[::-1]), 'CastleStoneDark')
        laje(c, a0, a1, zb - w / 2, zb + w / 2, y, 0.5, 'CastleStoneDark', piso='lajota', seed=9)
        for lado in (-1, 1): ameias(c, [(a0, zb + w / 2), (a1, zb + w / 2)] if lado > 0 else [(a1, zb - w / 2), (a0, zb - w / 2)], y, 0.0, 0.4, 0.95, 0.6, 1.1, 0.8, fechado=False, seed=4, friso=False)
        lanterna(c, (a0 + a1) / 2, alto + 2.6, zb + 0.9, 180, 'poste', alcance=11)
        posto(c, (a0 + a1) / 2, alto, zb, 90 * s, 'arqueiro_oco', 18)
        lanterna(b, s * (px - 1.0), alto + 2.6, -24.8, 90 * s, 'poste', alcance=11)


def claustro_():
    b = bloco('claustro')
    x0, x1, z0, z1 = claustro
    w = 3.2
    fora_ = [furo(x0, -46.0, 2.2, nobre - 0.55, nobre + 2.6, 'arco'), furo(15.5, z1, 2.4, nobre - 0.55, nobre + 2.8, 'arco'), furo(x1, -46.0, 2.2, nobre - 0.55, nobre + 2.6, 'arco')]
    fora_ += [furo(x, z1, 1.2, alto + 1.5, alto + 3.7, 'vazia') for x in (4.0, 9.0, 22.0, 27.0)] + [furo(x, z, 1.2, alto + 1.5, alto + 3.7, 'vazia') for x in (x0, x1) for z in (-40.5, -51.5)]
    paredes(b, ret(x0, x1, z0, z1), alto - 0.3, 5.0, 0.6, fora_, fora='castelo', dentro='sala', cunhal=0.7, seed=901, ruinas={0: None})
    i0, i1, j0, j1 = x0 + w, x1 - w, z0 + w, z1 - w
    for a, c, n in (((i1, j1), (i0, j1), 7), ((i0, j1), (i0, j0), 4), ((i0, j0), (i1, j0), 7), ((i1, j0), (i1, j1), 4)):
        L = math.dist(a, c)
        passo = L / n
        fs = [dict(c=passo * (i + 0.5), w=passo - 0.62, lo=alto - 0.3 if i == n // 2 else alto + 0.75, hi=alto + 3.3, tipo='ogiva', ornado=False) for i in range(n)]
        muro(b, a, c, alto - 0.3, 4.1, 0.42, fs, fora='sala', dentro='castelo', seed=905 + n, pontas=(-0.21, -0.21), topo='CastleStoneLight')
    o, d = desloca(ret(x0, x1, z0, z1), 0.55), desloca(ret(i0, i1, j0, j1), -0.45)
    rng = random.Random(7)
    for i in range(4):
        a, c, e, f = o[i], o[(i + 1) % 4], d[(i + 1) % 4], d[i]
        p = [(e[0], alto + 3.6, e[1]), (f[0], alto + 3.6, f[1]), (a[0], alto + 5.6, a[1]), (c[0], alto + 5.6, c[1])]
        agua(b, *p, 'ardosia', 0.16, seed=31 + i)
    fita(b, ret(x0, x1, z0, z1), alto + 4.7, 0.9, 0.0, 'CastleStone', True, 'k', desl=0.3)
    for x, z, g in ((x0 + 0.32, -41.5, 90), (x1 - 0.32, -50.5, 270), (8.0, z0 + 0.32, 0), (23.0, z0 + 0.32, 0), (20.0, z1 - 0.32, 180)): tocha(b, x, alto + 2.4, z, g, 9)
    g = bloco('claustro_jardim')
    cx, cz = sopro
    for i in range(18):
        a, r = rng.random() * math.tau, rng.uniform(3.4, 9.5)
        x, z = cx + math.sin(a) * r, cz + math.cos(a) * r * 0.52
        if not (i0 + 0.8 < x < i1 - 0.8 and j0 + 0.8 < z < j1 - 0.8): continue
        if i % 3 == 0: cristais(g, x, alto, z, rng.uniform(0.6, 1.2), rng.uniform(1.2, 3.4), 6, seed=90 + i)
        elif i % 3 == 1: cogumelos(g, x, alto, z, 0.7, 5, rng.uniform(0.4, 0.9), 90 + i)
        else: musgo(g, x, alto, z, rng.uniform(1.0, 1.9), 90 + i, tufos=8)
    n = 20
    for i in range(n):
        a = math.tau * i / n
        r0, r1 = 2.5 + rng.uniform(-0.3, 0.3), 3.3 + rng.uniform(-0.2, 0.3)
        with g.frame(cx + math.sin(a) * r1, alto + 0.08, cz + math.cos(a) * r1 * 0.9, math.degrees(a), rng.uniform(-16, 4), rng.uniform(-10, 10)): g.d.box((0, 0, 0), (rng.uniform(0.7, 1.2), 0.24, rng.uniform(0.5, 0.9)), rng.choice(('CastleStone', 'CastleStoneDark', 'StoneBlock')), bevel=0.04)
    g.g.pol([(cx + math.sin(math.tau * i / 14) * 2.7 * (1 + 0.12 * math.sin(i * 2.3)), alto + 0.03, cz + math.cos(math.tau * i / 14) * 2.45 * (1 + 0.1 * math.cos(i * 1.7))) for i in range(14)], 'LumeCyan')
    g.g.pol([(cx + math.sin(math.tau * i / 10) * 1.5, alto + 0.045, cz + math.cos(math.tau * i / 10) * 1.4) for i in range(10)], 'LumeWhite')
    corrente(g, cx, alto, cz, 3.0, 46.0)
    luz(g, cx, alto + 1.6, cz, 'LumeCyan', 18, 3.2, 0.05, 0.6)
    for sx in (-1, 1):
        banco(g, cx + sx * 9.4, alto, cz, 90, 2.4, cor='CastleStone')
        estatua(g, cx + sx * 10.6, alto, cz - 4.6, -90 * sx, 1.7, 'lume', h_base=0.9)
    posto(g, x0 + 1.6, alto, -53.6, 0, 'armadura_oca', 16), posto(g, x1 - 1.6, alto, -38.4, 180, 'lanceiro_oco', 16), posto(g, 15.5, alto, z1 + 2.0, 0, 'armadura_oca', 14)
    caixa(g, x1 - 1.2, alto, z0 + 1.2, 315, 'castelo')
    papel(g, x0 + 1.2, alto + 0.02, z0 + 1.6, 45, 'abismo_claustro')
    saque(g, 6.0, alto, z0 + 1.6, 0, 'Church', 0.5), saque(g, 24.0, alto, z1 - 1.6, 0, 'Outdoor', 0.5)


def acampamento():
    b = bloco('acampamento')
    mer(b, 'gerador', 40.4, alto, 0.6, 200, 2, ligado=True)
    som(b, 40.4, alto + 0.8, 0.6, 'GeneratorQuietLoop', 16, 0.5)
    tenda(b, 33.0, alto, 4.6, 190, 3.4, 4.6)
    tenda(b, 39.0, alto, 6.4, 215, 3.0, 4.0, cor='ClothOlive')
    mer(b, 'torre_luz', 27.4, alto, 8.6, 200, 1, giro=-20)
    mesa_campo(b, 29.2, alto, 2.6, 200, 2.0, itens=('radio', 'cafe', 'papeis', 'amostras'))
    for i, (x, z, g) in enumerate(((36.4, 1.6, 10), (37.4, 1.8, 40), (36.9, 2.4, -15), (30.8, 7.6, 70), (42.4, 3.6, 5))): caixa_mer(b, x, alto, z, g, h=0.5)
    mer(b, 'caixote', 42.0, alto, 9.6, 14, 3, texto='NADIR'), mer(b, 'caixote', 43.2, alto, 8.8, -20, 4)
    mer(b, 'barril', 41.6, alto, -1.4, 0, 2), mer(b, 'barril', 42.3, alto, -1.0, 30, 3)
    for x, z, g, s in ((34.6, 8.2, 40, 2), (28.4, 5.4, 150, 5)): mer(b, 'cadeira', x, alto, z, g, s)
    mer(b, 'esqueleto', 33.2, alto + 0.06, 4.2, 100, 14, pose='deitado', roupa='jaleco')
    quadro_notas(b, 25.8, alto, 4.8, 120, 2.0, 1.3, seed=9)
    fita_zebrada(b, (24.6, alto, 10.8), (36.0, alto, 11.4))
    cabo(b, [(40.4, alto + 0.03, 0.2), (36.0, alto + 0.03, -1.6), (30.0, alto + 0.03, -3.0), (27.9, alto + 0.03, -5.0), (27.9, nobre + 0.03, -6.0)], 0.04)
    cabo(b, [(40.0, alto + 0.03, 1.2), (33.4, alto + 0.03, 9.6), (27.4, alto + 0.03, 8.6)], 0.035, seed=6)
    cabo(b, [(39.6, alto + 0.03, 0.2), (28.0, alto + 0.03, -1.2), (16.0, alto + 0.03, -2.0), (13.4, alto + 0.03, -2.6)], 0.035, seed=7)
    papel(b, 28.9, alto + 0.78, 2.5, 200, 'abismo_acampamento')
    caixa(b, 34.4, alto, 11.0, 180, 'militar')
    saque(b, 32.4, alto, 1.6, 0, 'Camp', 0.6), saque(b, 38.6, alto, 9.6, 0, 'Camp', 0.6)
    posto(b, 22.0, alto, 9.6, 0, 'armadura_oca', 16), posto(b, 30.0, alto, 11.6, 0, 'arqueiro_oco', 14)
    c = bloco('baterias')
    for x, g in ((-24.0, 6), (-32.0, -4), (-40.0, -12)): balista(c, x, alto, 10.4, g, 1.25)
    for x in (-28.0, -36.0): feixe_flechas(c, x, alto, 11.6), barril(c, x + 0.9, alto, 11.8, 0, 0.9, aberto=True, liquido='Soot')
    braseiro(c, -28.0, alto, 7.6, 1.1, 12), braseiro(c, -40.4, alto, 4.6, 1.1, 12)
    carroca(c, -22.4, alto, 2.6, 60, 'barris')
    suporte_armas(c, -21.0, alto, aposentos[3] + 0.45, 0, 2.6, 8)
    hera(c, -44.9, alto + 0.9, 2, 90, 3, 1.0, 5)
    for x, g in ((-26.0, 0), (-34.0, 0), (-41.6, 300)): posto(c, x, alto, 11.4, g, 'arqueiro_oco', 16)
    posto(c, -30.0, alto, 3.0, 0, 'capitao_oco', 22)
    caixa(c, -43.6, alto, -1.6, 90, 'castelo')
    saque(c, -25.0, alto, 5.6, 0, 'Armory', 0.5)
    papel(c, -31.4, alto + 0.02, 7.0, 0, 'abismo_muralha')


def feixe_flechas(b, x, y, z, n=7, comp=2.0):
    for i in range(n):
        a = i * 2.4
        b.m.tube((x + math.cos(a) * 0.13, y, z + math.sin(a) * 0.13), (x + math.cos(a) * 0.24, y + comp, z + math.sin(a) * 0.24), 0.022, None, 4, 'WoodLight', (False, False))
        b.m.tube((x + math.cos(a) * 0.24, y + comp, z + math.sin(a) * 0.24), (x + math.cos(a) * 0.26, y + comp + 0.22, z + math.sin(a) * 0.26), 0.045, 0.004, 4, 'HollowSteel', (True, False))
    b.m.tube((x, y + 0.7, z), (x, y + 0.8, z), 0.22, None, 7, 'Rope')


def alto_():
    paredoes()
    tampa()
    escadaria()
    cripta()
    passagem()
    masmorra()
    laterais()
    claustro_()
    acampamento()


vistas = {
    'a_escadaria': ((-5, 1.7, 52), (0, 14, 14), 17), 'a_cripta': ((43, chao + 1.7, 11.6), (24, chao + 2.4, -12), 17), 'a_tumba': ((29.5, chao + 1.7, -9.0), (21, chao + 1.6, -12.4), 17), 'a_ossario': ((33, chao + 1.7, -2), (45, chao + 2.0, -10), 18),
    'a_passagem': ((16, chao + 1.6, -12), (-4, chao + 1.4, -12), 18), 'a_escada_rei': ((-4.6, chao + 1.6, -12.7), (-9, chao + 2.0, -11.7), 16), 'a_passagem2': ((-5.4, chao + 1.6, -13.4), (-5.4, chao + 1.4, -30), 18), 'a_masmorra': ((-29.6, chao + 1.7, 11.4), (-38, chao + 1.6, -8), 17), 'a_adega': ((-25.0, chao + 1.7, -21.6), (-42, chao + 2.0, -30), 17),
    'a_claustro': ((3.0, alto + 1.7, -37.4), (18, alto + 1.4, -48), 17), 'a_claustro2': ((26.0, alto + 1.7, -51.6), (12, alto + 6, -43), 16), 'a_mer': ((44, alto + 1.7, 12.4), (31, alto + 1.4, 1), 18), 'a_bateria': ((-44, alto + 1.7, 0), (-28, alto + 1.4, 11), 18),
    'a_lateral': ((-56, 1.7, -4), (-47, 6, -28), 17), 'a_ponte': ((-55, 1.7, -48), (-55, 8, -30), 17)}
