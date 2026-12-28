from CIDADELA_planta import *

base_forte = [(3.0, 'forte'), (None, 'castelo')]


def torre_canto(i, topo='cone', h=17.0, seed=1, ruina=None, pe_fundo=5.0, bandeira=None, janelas=True, telha=None, pula_escada=False):
    b = bloco('torre_%d' % i)
    p, r = contorno[i], raios[i]
    antes, depois = contorno[i - 1], contorno[(i + 1) % 8]
    a_antes, a_depois, dentro = rumo(p, antes), rumo(p, depois), rumo(p, (0, 0))
    t, ri = 0.95, r - 0.95
    n = 12
    giro = alinha([a_antes, a_depois, dentro], n)
    q = lambda a: encaixa(a, n, giro)
    fs = [dict(furo(0, 0, 1.4, 0, 2.5, 'porta'), ang=q(dentro))]
    for a in (a_antes, a_depois): fs.append(dict(furo(0, 0, 1.3, muro_h, muro_h + 2.4, 'arco'), ang=q(a)))
    arco_fora = (a_depois - a_antes) % 360
    usados = {round(q(a)) % 360 for a in (a_antes, a_depois, dentro)}
    fora = [q(a_antes + arco_fora * f) for f in (0.22, 0.42, 0.6, 0.8)]
    for m, a in enumerate(dict.fromkeys(round(v % 360, 2) for v in fora)):
        if round(a) % 360 in usados: continue
        fs.append(dict(furo(0, 0, 0.24, 4.4 + (m % 2) * 1.2, 5.8 + (m % 2) * 1.2, 'seteira'), ang=a))
        if janelas and h > 15:
            fs.append(dict(furo(0, 0, 1.05, h - 3.3, h - 1.0, 'janela'), ang=a))
            if m % 2 == 0 and h < 20: fs.append(dict(furo(0, 0, 0.8, 10.3, 12.3, 'janela'), ang=a))
        elif not ruina: fs.append(dict(furo(0, 0, 0.24, muro_h + 1.0, muro_h + 2.3, 'seteira'), ang=a))
    if janelas and h > 15: fs.append(dict(furo(0, 0, 0.95, h - 3.1, h - 1.1, 'janela'), ang=q(dentro)))
    niveis = [0.02, muro_h] + ([13.8] if topo != 'nada' else [])
    if topo == 'ameias': niveis[-1] = h + 0.22
    angs = [a_antes + 14, a_antes + 22]
    voltas = escada_torre(b, p[0], p[1], ri, niveis, angs, 1, 1.55, 24, giro, ultimo=topo != 'ameias', teto='CastleStone') if not pula_escada else []
    if pula_escada: piso_quebrado(b, p, ri, n, giro, ruina, seed)
    pe = dict(alto=2.6, sai=1.0, fundo=pe_fundo)
    torre(b, p[0], p[1], r, -0.4, h, t, n, giro, fs, fora=base_forte, dentro='escuro', topo=topo, pe=pe, frisos=(muro_h - 0.5,) + ((h - 3.9,) if h > 15 else ()), h_telhado=r * 2.15, bandeira=bandeira, ruina=ruina, seed=seed, musgo=1.4, telhado_=telha, furo_topo=voltas[-1]['furo'] if topo == 'ameias' else None)
    piso_redondo(b, p[0], p[1], ri + 0.05, 0.05, 0.5, 'CastleStoneDark', 16)
    return b, voltas, giro


def borda_inteira(perfil, y, m=144):
    ok = [np_interp(i / m, perfil) >= y for i in range(m)]
    if all(ok): return 0.0, 1.0
    melhor, ini = (0, 0), None
    for k in range(2 * m):
        if not ok[k % m]:
            ini = None
            continue
        ini = k if ini is None else ini
        if k + 1 - ini > melhor[1] - melhor[0]: melhor = (ini, min(k + 1, ini + m))
    return melhor[0] / m, melhor[1] / m


def piso_quebrado(b, p, ri, n, giro, ruina, seed):
    f0, f1 = borda_inteira(ruina, muro_h + 0.35)
    a0, a1 = giro + 180 / n + 360 * f0 + 4, giro + 180 / n + 360 * f1 - 4
    rng = random.Random(seed * 7)
    m = max(3, round((a1 - a0) / 11))
    for j in range(m): setor(b, p[0], p[1], ri + 0.1 - rng.uniform(1.6, 2.8), ri + 0.1, a0 + (a1 - a0) * j / m, a0 + (a1 - a0) * (j + 1) / m, muro_h, 0.3, 'CastleStoneDark', teto='CastleStone', lados='abde')
    meio = (a1 + a0) / 2 + 180
    for j in range(7):
        a, d = meio + rng.uniform(-60, 60), rng.uniform(0.6, ri - 1.2)
        w, c, e, tomba = rng.uniform(0.7, 1.5), rng.uniform(0.5, 1.1), rng.uniform(0.22, 0.3), rng.uniform(4, 24)
        x, z = p[0] + math.sin(math.radians(a)) * d, p[1] + math.cos(math.radians(a)) * d
        y = 0.05 + e / 2 + math.sin(math.radians(tomba)) * c / 2
        with b.frame(x, y, z, rng.uniform(0, 360), tomba, 0):
            b.d.tijolo(-w / 2, -e / 2, -c / 2, w / 2, e / 2, c / 2, rng.choice(('CastleStoneDark', 'CastleStone', 'CastleStoneDark')))
            b.casco([(sx * w / 2, sy * e / 2, sz * c / 2) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)])
    for j in range(10):
        a, d = meio + rng.uniform(-70, 70), rng.uniform(0.4, ri - 0.6)
        s = rng.uniform(0.18, 0.4)
        b.d.blob((p[0] + math.sin(math.radians(a)) * d, 0.05 + s * 0.35, p[1] + math.cos(math.radians(a)) * d), (s, s * 0.7, s * 0.9), rng.choice(('CastleStone', 'CavernRock')), 0, 0.2, seed + j)


def cortina(i, h=muro_h, ruina=None, frente=False, contrafortes=2, seed=1, trechos=None, dentro_baixo=0.0, furos=(), curva=0):
    b = bloco('muro_%d' % i)
    p, q = contorno[i], contorno[(i + 1) % 8]
    a, c = entre(p, q, raios[i] - 0.5, raios[(i + 1) % 8] - 0.5)
    partes = trechos or [(0.0, 1.0)]
    for f0, f1 in partes:
        u, w = no_eixo(a, c, f0), no_eixo(a, c, f1)
        L = math.dist(u, w)
        muro(b, u, w, -2.2, h + 2.2, muro_t, furos, fora=base_forte, dentro=[(2.0, 'escuro'), (None, 'castelo')], ruina=[(t, v + 2.2) for t, v in ruina] if ruina else None, musgo=3.6, seed=seed + i, topo='CastleStoneDark', fecha=(f0 > 0, f1 < 1))
        with b.frame(u[0], 0, u[1], vento(u, w)):
            inteiro = lambda x0, x1: not ruina or min(np_interp(x0 / L, ruina), np_interp(x1 / L, ruina)) > h - 0.3
            m = max(1, round(L / 4.4))
            for g in range(m):
                x0, x1 = L * g / m, L * (g + 1) / m
                if not inteiro(x0, x1): continue
                pavimento(b, x0, x1, -muro_t / 2, muro_t / 2 - 0.4, h, 'lajota', seed=seed + g)
                ameias(b, [(x0, 0), (x1, 0)], h, muro_t / 2 + (0.3 if frente else 0.0) - 0.22, 0.44, fechado=False, seed=seed + g, friso=False)
                if frente: matacaes(b, [(x0, muro_t / 2), (x1, muro_t / 2)], h + 0.02, 0.32, 0.8, 0.9, 0.34, fechado=False)
                else: b.d.tijolo(x0, h - 0.02, muro_t / 2, x1, h + 0.2, muro_t / 2 + 0.1, 'CastleStoneLight', sem='edt')
                b.k.tijolo(x0, h, -muro_t / 2 - 0.05, x1, h + 0.32, -muro_t / 2 + 0.25, 'CastleStoneLight', sem='edb')
                b.solido(x0, h, -muro_t / 2 - 0.05, x1, h + 0.32, -muro_t / 2 + 0.25)
            for g in range(contrafortes):
                x = L * (g + 0.5) / contrafortes
                if inteiro(x - 1, x + 1): contraforte(b, x, muro_t / 2, 0, -2.0, h - 1.6, 1.5, 1.35, 2, 'forte', seed=seed + g)
        if dentro_baixo: pass
    return b, a, c


def escada_adarve(i, t, lado=1, w=1.9, seed=1):
    b = bloco('muro_%d' % i)
    p, q = contorno[i], contorno[(i + 1) % 8]
    a, c = entre(p, q, raios[i] - 0.5, raios[(i + 1) % 8] - 0.5)
    x, z = no_eixo(a, c, t, -muro_t / 2 - w / 2 - 0.02)
    yaw = rumo(a, c) if lado > 0 else rumo(c, a)
    guarda = (None, 'muro') if lado > 0 else ('muro', None)
    escada_ate(b, x, z, yaw, 0, muro_h, w, guarda=guarda, lado='CastleStone', cor='CastleStoneLight')
    s = math.sin(math.radians(yaw)), math.cos(math.radians(yaw))
    k = 1.2
    with b.frame(x + s[0] * k, 0, z + s[1] * k, yaw):
        b.k.tijolo(-w / 2 - (0.3 if lado < 0 else 0), 0, -k, w / 2 + (0.3 if lado > 0 else 0), muro_h, k, 'CastleStone', sem='bt', topo='CastleStoneDark')
        b.solido(-w / 2, 0, -k, w / 2, muro_h, k)
        u = (w / 2 + 0.14) * (1 if lado > 0 else -1)
        balaustrada(b, [(u, -k), (u, k)] if lado > 0 else [(u, k), (u, -k)], muro_h, cheia=True)


def entrada():
    import ABISMO_base
    ABISMO_base.soterrado[0] = -5.4
    b = bloco('portaria')
    portaria(b, 0, portao_z, 0, 0, 4.8, 5.6, 9.0, portao_r, 17.5, 0.55, 10.6, grade=3.9, bandeira='CastleBanner', seed=5, pe=dict(alto=2.4, sai=0.8, fundo=7.0, abre=()))
    laje(b, -2.7, 2.7, portao_z - 4.6, portao_z + 4.6, 0.04, 0.5, 'CastleStoneDark', piso='laje')
    lapide(b, ['NINGUEM CHEGA'], 0, 6.75, portao_z + 5.02, 0, 0.46)
    lapide(b, ['NINGUEM SAI'], 0, 6.75, portao_z - 5.02, 180, 0.46)
    c = bloco('ponte')
    for s in (-1, 1):
        muro(c, (s * 3.2, 84.4) if s > 0 else (-3.2, 76.2), (3.2, 76.2) if s > 0 else (-3.2, 84.4), -6.4, 7.5, 0.7, [], fora='fundacao', dentro='fundacao', musgo=4, seed=20 + s)
    muro(c, (3.5, 76.4), (-3.5, 76.4), -6.4, 6.4, 0.7, [], fora='fundacao', dentro='fundacao', seed=23)
    laje(c, -3.1, 3.1, 76.2, 84.6, 0.05, 0.7, 'CastleStoneDark', piso='laje')
    for s in (-1, 1):
        for z in (76.8, 84.0):
            c.k.tijolo(s * 3.2 - 0.5, 0, z - 0.5, s * 3.2 + 0.5, 1.7, z + 0.5, 'CastleStone', sem='b', topo='CastleStoneLight')
            c.solido(s * 3.2 - 0.5, 0, z - 0.5, s * 3.2 + 0.5, 1.7, z + 0.5)
            braseiro(c, s * 3.2, 1.7, z, 0.8, 12, solido=False)
    ponte_levadica(c, 0, 0.04, 68.1, 0, 4.6, 8.4, 0, 6.3)
    c.marca('cova', '', 0, -5.2, 73.6, 0, 17, 2.4, 2.6)
    for s in (-1, 1): c.marca('cova', '', s * 20, -4.6, 73.6, 0, 1.6, 9.5, 1.4)
    rng = random.Random(3)
    for i in range(11):
        x = -16 + i * 3.2 + rng.uniform(-0.8, 0.8)
        if abs(x) < 3.4: continue
        cristais(c, x, -5.2, 73.6 + rng.uniform(-1.6, 1.6), rng.uniform(0.7, 1.4), rng.uniform(1.2, 3.4), 6, seed=40 + i, alcance=9 if i % 3 == 0 else 0)
    for s in (-1, 1):
        estatua(c, s * 7.2, 0, 83.2, 0, 2.1, 'lanca' if s < 0 else 'espada', h_base=1.5)
    ABISMO_base.soterrado[0] = -0.35


def muralha():
    torre_canto(0, 'cone', 17.5, 11, bandeira='CastleBanner')
    torre_canto(1, 'cone', 16.5, 12, bandeira='CastleBanner')
    torre_canto(2, 'ameias', 13.4, 13)
    lascas_ruina[0] = True
    torre_canto(3, 'nada', 13.0, 14, ruina=[(0, 12.6), (0.05, 12.0), (0.11, 9.6), (0.17, 6.0), (0.24, 3.4), (0.31, 5.4), (0.37, 8.4), (0.42, 11.6), (0.5, 12.4), (1, 12.6)], janelas=False, pula_escada=True)
    lascas_ruina[0] = False
    torre_canto(4, 'ameias', 15.2, 15)
    torre_canto(5, 'cone', 21.0, 16, bandeira='CastleBanner')
    torre_canto(6, 'ameias', 13.4, 17)
    torre_canto(7, 'cone', 18.5, 18, bandeira='CastleBanner')
    meio = portao_r + 7.35
    L = 88 - 2 * (raios[0] - 0.5)
    f = (44 - (raios[0] - 0.5) - meio - portao_r + 0.75) / L
    cortina(0, frente=True, contrafortes=1, trechos=[(0.0, f), (1 - f, 1.0)], seed=31)
    for x, cor in ((-34.0, 'CastleBanner'), (-26.6, 'CastleRoof'), (-19.0, 'CastleBanner'), (19.0, 'CastleBanner'), (26.6, 'CastleRoof'), (34.0, 'CastleBanner')): estandarte(bloco('muro_0'), x, muro_h - 1.0, 63 + muro_t / 2 + 0.02, 0, 2.2, 6.2, cor, seed=int(x), camada='k', rasgado=0.12)
    cortina(1, seed=32)
    lascas_ruina[0] = True
    cortina(2, seed=33, contrafortes=4, ruina=[(0, 9.2), (0.36, 9.2), (0.42, 6.8), (0.47, 3.4), (0.55, 1.9), (0.62, 2.6), (0.665, 5.0), (0.685, 5.4), (0.692, 8.4), (0.715, 8.9), (0.735, 9.2), (1, 9.2)])
    lascas_ruina[0] = False
    cortina(3, seed=34, contrafortes=3)
    cortina(4, seed=35, contrafortes=7)
    cortina(5, seed=36, contrafortes=3)
    cortina(6, seed=37, contrafortes=4)
    cortina(7, seed=38)
    entrada()
    rochedos()


def rochedos():
    b = bloco('rochedos')
    rng = random.Random(77)
    for i in range(34):
        a = i * 360 / 34 + rng.uniform(-4, 4)
        if abs((a + 180) % 360 - 180) < 26: continue
        raio = rng.uniform(83.5, 87.5)
        x, z = ponto_em(0, 0, a, raio)
        perto = min(math.hypot(x - p[0], z - p[1]) - r for p, r in zip(contorno, raios))
        s = rng.uniform(1.3, 3.0) * (0.7 if perto < 3 else 1.0)
        pedras(b, x, -0.4, z, 2.6, 3, s, 300 + i, ('CavernRock', 'CavernRockDark', 'CavernRock', 'CavernRockLight'), camada='k')
        if i % 5 == 0: cristais(b, x * 0.985, 0, z * 0.985, 1.2, rng.uniform(1.8, 4.2), 7, seed=400 + i, alcance=9 if i % 10 == 0 else 0)
