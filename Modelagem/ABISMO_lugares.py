from ABISMO_vila import *
from ABISMO_ferro import *
from ABISMO_ninhos import arvore_de, teto_em, goteiras, na_rocha, fio as fio_seda, teia_grande as teia_ancorada

estilos['aparelho'] = estilo('sala', base='ConcreteDark', tons=('CastleStone', 'StoneBlock', 'Concrete', 'CastleStone', 'StoneDust'), raros=('StoneBlock', 'Concrete'), tinta=1.0, relevo=0.0, fiada=0.5, pedra=(0.7, 1.5))
estilos['aparelho_cripta'] = estilo('cripta', base='RockDark', tons=('RockMid', 'StoneBlockDark', 'CavernRockLight', 'RockMid'), raros=('StoneBlockDark',), tinta=1.0, relevo=0.0, fiada=0.55, pedra=(0.8, 1.6))

lugares = {}


def lugar(nome, raio, *vistas):
    def guarda(f):
        lugares[nome] = dict(f=f, raio=raio, vistas=vistas)
        return f
    return guarda


def rochedo(b, x, y, z, rx, ry, rz, seed=1, cores=('CavernRock', 'CavernRockDark', 'SlateDark', 'CavernRockLight'), solido=True, camada='k', n=11, achata=0.0, vira=0):
    rng = random.Random(seed)
    niveis = ((0.92, -0.35), (1.04, 0.0), (1.0, 0.32), (0.9, 0.62), (0.66, 0.86), (0.28, 1.0))
    linhas = []
    for j, (q, v) in enumerate(niveis):
        linha = []
        for i in range(n):
            a = math.tau * i / n + math.radians(vira)
            f = q * (1 + 0.34 * (ruido(math.cos(a) * 1.3 + seed * 3.1, math.sin(a) * 1.3 - seed, j * 0.7)) + rng.uniform(-0.05, 0.05))
            linha.append((x + math.cos(a) * rx * f, y + ry * (v + rng.uniform(-0.03, 0.03) * (j > 1)), z + math.sin(a) * rz * f))
        linhas.append(linha)
    k = getattr(b, camada)
    faces = k.rings(linhas, lambda i, q: cores[(i * 5 + q * 3 + seed) % len(cores)] if (i * 7 + q * 11 + seed) % 5 == 0 else cores[0 if (i + q // 2) % 3 else 1], (True, True))
    if solido:
        b.casco([p for l in linhas[:3] for p in l])
        b.casco([p for l in linhas[2:] for p in l])


def soleira(b, w, z0, z1, y):
    b.k.tijolo(-w / 2, y - 0.4, z0, w / 2, y - 0.004, z1, 'CastleStoneDark', sem='b', topo='CastleStoneLight')
    b.solido(-w / 2, y - 0.4, z0, w / 2, y - 0.004, z1)


def caveiras_vela(b, x, y, z, n=4, seed=1):
    rng = random.Random(seed)
    for i in range(n): vela_solta(b, x + rng.uniform(-0.5, 0.5), y, z + rng.uniform(-0.4, 0.4), rng.uniform(0.1, 0.4), rng.uniform(0.04, 0.08), 'd', 'g')


def bacia(b, x, z, r, seed=1, abre=None, larg=1.5, agua='LumeTeal', t=0.34, h=0.3, nivel=0.08):
    rng = random.Random(seed)
    n = 18
    rr = [r * rng.uniform(0.94, 1.06) for _ in range(n)]
    giro = b.pilha[-1].to_3x3()
    pt = lambda i, q, y: Vector((x + math.sin(math.tau * i / n) * (rr[i % n] + q), y, z + math.cos(math.tau * i / n) * (rr[i % n] + q)))
    fora = lambda a: Vector((math.sin(a), 0, math.cos(a)))

    def face(k, pts, quer, cor):
        f = k.quad(*pts, cor)
        f.normal_update()
        if f.normal.dot(giro @ quer) < 0: f.normal_flip()
    meia = larg / 2 / (r + t / 2)
    vazio = set()
    if abre is not None:
        for i in range(n):
            d = (math.tau * (i + 0.5) / n - math.radians(abre) + math.pi) % math.tau - math.pi
            if abs(d) < meia: vazio.add(i)
    for i in range(n):
        if i in vazio: continue
        a = math.tau * (i + 0.5) / n
        face(b.k, (pt(i, t, -0.06), pt(i + 1, t, -0.06), pt(i + 1, t, h), pt(i, t, h)), fora(a), 'CastleStone' if i % 2 else 'CastleStoneDark')
        face(b.k, (pt(i, t, h), pt(i + 1, t, h), pt(i + 1, 0, h), pt(i, 0, h)), Vector((0, 1, 0)), 'CastleStoneLight')
        face(b.k, (pt(i, 0, h), pt(i + 1, 0, h), pt(i + 1, 0, -0.02), pt(i, 0, -0.02)), -fora(a), 'CastleStoneDark')
        for j, viz in ((i, i - 1), (i + 1, i + 1)):
            if viz % n in vazio:
                tg = Vector((math.cos(math.tau * j / n), 0, -math.sin(math.tau * j / n))) * (1 if j == i else -1)
                face(b.k, (pt(j, 0, -0.02), pt(j, t, -0.06), pt(j, t, h), pt(j, 0, h)), tg, 'CastleStone')
        if i % 3 == 0: b.casco([pt(q, e, y) for q in (i, i + 3) for e in (0, t) for y in (0, h)])
    f = b.a.pol([pt(i, 0.01, nivel) for i in range(n)], agua)
    f.normal_update()
    if f.normal.dot(giro @ Vector((0, 1, 0))) < 0: f.normal_flip()


@lugar('farol_lume', 16, ('noite', (-17, 1.75, 15), (-3, 4, 1), 18), ('noite', (15, 1.75, 20), (0, 9, 0), 19), ('claro', (-18, 9, 20), (0, 8, 0), 24), ('dentro', (1.4, 1.95, 1.2), (-1.4, 1.4, -1.4), 14), ('dia', (2.2, 14.4, 3.0), (-3, 13.4, -3), 15), ('dentro', (6.0, 1.8, 2.6), (8.6, 1.2, -1.6), 14))
def farol_lume(v=0):
    b = bloco('farol')
    y0, r = 0.25, 3.7
    niveis = [y0, 4.6, 8.8, 13.0]
    fs = [dict(furo(0, 0, 1.4, y0, y0 + 2.5, 'porta', folha=True), ang=0, folha_z=-0.53)] + [dict(furo(0, 0, 0.8, y + 0.95, y + 2.3, 'janela', vidro_dentro='DeepBlue'), ang=a) for y, a in ((4.6, 135), (4.6, 270), (8.8, 45), (8.8, 180), (8.8, 315))]
    quebrado = v == 1
    torre(b, 0, 0, r, y0, 9.6 if quebrado else 12.8, 0.8, 12, furos=[f for f in fs if not quebrado or f['lo'] < 8.0], fora='castelo', dentro='aparelho', topo='nada', pe=dict(alto=2.2, sai=0.8, fundo=2.5), frisos=(4.5, 8.7) if not quebrado else (4.5,), seed=205, musgo=2.4, ruina=[(0, 8.4), (0.2, 6.0), (0.42, 4.2), (0.6, 7.2), (0.82, 9.4), (1, 8.4)] if quebrado else None)
    voltas = escada_torre(b, 0, 0, r - 0.82, niveis if not quebrado else [y0, 4.6], 62, 1, 1.5, 24, ultimo=quebrado)
    em = lambda ang, raio: ponto_em(0, 0, ang, raio)
    piso_redondo(b, 0, 0, r - 0.6, y0, 0.4, 'CastleStoneDark', 24)
    soleira(b, 1.4, r - 0.9, r + 1.05, y0)
    escada_ate(b, 0, r + 1.0, 180, -0.2, y0, 2.2)
    if not quebrado:
        matacaes(b, poligono(0, 0, r / math.cos(math.pi / 12), 12), 12.8, 0.6, 0.9, 0.9)
        piso_redondo(b, 0, 0, r - 0.76, 13.0, 0.35, 'CastleStoneDark', 16, voltas[2]['furo'])
        piso_redondo(b, 0, 0, r + 0.7, 13.0, 0.35, 'CastleStoneDark', 16, r0=r - 0.8)
        s1, s2, s3 = voltas[0]['fim'] + 190, voltas[1]['fim'] + 190, voltas[2]['fim'] - 48
        borda = [(math.sin(math.tau * i / 14) * (r + 0.5), math.cos(math.tau * i / 14) * (r + 0.5)) for i in range(15)]
        balaustrada(b, borda, 13.0, passo=0.5)
        n = 6
        p = lambda q, i, y: (math.sin(math.tau * (i + 0.5) / n) * q, y, math.cos(math.tau * (i + 0.5) / n) * q)
        for i in range(n):
            b.k.tube(p(1.5, i, 13.0), p(1.5, i, 16.6), 0.12, 0.1, 6, 'AgedGoldDark')
            b.solido(p(1.5, i, 0)[0] - 0.12, 13.0, p(1.5, i, 0)[2] - 0.12, p(1.5, i, 0)[0] + 0.12, 16.6, p(1.5, i, 0)[2] + 0.12)
        b.k.rings([[p(1.75, i, y) for i in range(n)] for y in (16.5, 16.85)], 'AgedGoldDark', (True, True))
        cone(b, 0, 16.85, 0, 1.7, 3.6, 6, telhas['ardosia'], 0.4, seed=7)
        cristal_grande(b, (0, 13.9, 0), (0.05, 16.4, 0.05), 0.62, ('LumeBlue', 'LumeCyan', 'VeilBlue'), 'LumeWhite', 7, 3, False)
        b.k.rings([[p(q, i, y) for i in range(n)] for q, y in ((0.8, 13.0), (0.65, 13.6), (0.95, 13.9))], 'AgedGold', (False, True))
        b.casco([p(0.8, i, y) for i in range(n) for y in (13.0, 16.4)])
        luz(b, 0, 15.2, 2.1, 'LumeCyan', 30, 3.2, 0.04, 0.5)
        f = bloco('feixe')
        for s in (0, 180):
            with f.frame(0, 15.2, 0, s):
                f.g.tube((0, 0, 0.98), (0, 0, 1.04), 0.3, 0.33, 10, 'LumeCyan', (True, True))
                f.k.rings([[(math.cos(math.tau * i / 10) * q, math.sin(math.tau * i / 10) * q, d) for i in range(10)] for q, d in ((0.24, 0.72), (0.38, 1.06), (0.44, 1.06), (0.4, 0.9))], 'AgedGold', (False, False))
                for a in (90, 270): f.k.tube((math.sin(math.radians(a)) * 0.4, 0, 0.9), (math.sin(math.radians(a)) * 1.1, 0, 0.0), 0.05, None, 5, 'AgedGoldDark')
        f.marca('gira', 'feixe', 0, 15.2, 0, 0, 24.0)
        ponto3d = lambda ang, raio, y: (em(ang, raio)[0], y, em(ang, raio)[1])
        caixa(b, *ponto3d(s3 + 180, 3.3, 13.02), s3 % 360, 'nobre')
        telescopio(b, *ponto3d(s3 + 105, 3.3, 13.0), s3 + 105, 8, 0.9)
        cadeira(b, *ponto3d(s3 + 130, 3.2, 13.0), s3 + 110, tomba=False)
        saque(b, *ponto3d(s3 + 215, 3.2, 13.0), 0, 'Hunting', 0.8)
        quarto(b, *ponto3d(s2 - 12, 1.9, 8.8), s2 + 78, 5, 'ClothNavy')
        escrivaninha(b, *ponto3d(s2 + 48, 2.2, 8.8), s2 + 228, 1.3, 4)
        barril(b, *ponto3d(s1 + 8, 2.4, 4.6))
        barril(b, *ponto3d(s1 + 26, 2.45, 4.6), 40)
        ap = s1 + 40
        for j in (120, 270):
            d = (ap - j + 180) % 360 - 180
            if abs(d) < 33: ap = j + (33 if d >= 0 else -33)
        prateleira(b, *ponto3d(ap, 2.68, 5.6), ap + 180, 1.2, 2, 'potes', 3)
        for y, q in ((4.6, s1), (8.8, s2)): lanterna_dentro(b, *ponto3d(q, 0.7, y + 2.5), alcance=7, forca=1.6, haste=1.05)
        sala(b, *ponto3d(s1, 1.5, 4.6), 2.8, 2.6, 2, 'Tools', s1)
        sala(b, *ponto3d(s2, 1.5, 8.8), 2.8, 2.6, 2, 'Bedroom', s2)
        caixa(b, *ponto3d(s1 - 34, 2.1, 4.62), s1 + 146, 'vila')
    else:
        cristal_grande(b, (-7.4, 0.5, 2.0), (-10.4, 1.5, 4.2), 0.95, ('LumeBlue', 'LumeCyan', 'VeilBlue'), 'LumeWhite', 7, 3, True)
        cristais(b, -7.0, 0, 3.6, 0.9, 1.4, 8, ('LumeBlue', 'LumeCyan', 'VeilBlue'), 'LumeWhite', seed=5, alcance=9.0)
        entulho(b, -6.0, 0, 0.4, 2.0, 22, 0.9, 6)
        entulho(b, -4.0, 0, -5.4, 1.8, 16, 0.8, 7)
        luz(b, -8.0, 2.8, 3.8, 'LumeCyan', 15, 2.6, 0.1, 0.8)
        q = voltas[0]['fim'] + 150
        caixa(b, em(q, 2.0)[0], 4.62, em(q, 2.0)[1], q + 180, 'castelo')
        for i in range(4):
            with b.frame(-6.4 - i * 0.7, 0.12, 5.4 + (i % 2) * 0.5, 40 + i * 35, 0, 86): b.k.tube((0, 0, 0), (0, 3.2, 0), 0.12, 0.1, 6, 'AgedGoldDark')
        with b.frame(-5.2, 0.2, 7.0, 30, 118): cone(b, 0, 0, 0, 1.5, 3.0, 6, telhas['ardosia'], 0.3, seed=7)
        saque(b, 2.0, 0, -6.4, 0, 'Tools', 0.9)
    suporte_armas(b, 0.2, y0, -2.5, 0, 1.4, 6)
    lanterna_dentro(b, 0, y0 + 2.7, 0, alcance=7, forca=1.7, haste=1.05)
    for s in (-1, 1): tocha(b, s * 1.35, 2.5, r - 0.13, 0, 11, seed=s + 3)
    hera(b, -2.9, 6.6, 2.4, -50, 1.8, 3.6, 4)
    c = bloco('casa')
    with c.frame(7.4, 0, 0.2, 90 if v == 0 else 90): casinha_faroleiro(c, v)
    for x, z, h, s in ((-10.4, 8.0, 5.0, 3), (-9.6, -4.4, 6.4, 7), (4.6, 9.4, 3.8, 9)): arvore_cogumelo(b, x, -0.2, z, h, h * 0.42, s, 'FungusCapDark', 'FungusCap', alcance=8 if s == 7 else 0)
    for x, z, r_, s in ((-11.4, 1.0, 1.5, 3), (10.4, 7.8, 1.2, 4), (-6.0, -9.6, 1.7, 5)): pedras(b, x, 0, z, r_, 5, 0.8, s, camada='k')
    poste_lume(b, 3.4, 0, 7.6, 180, 3.1, 11, 1.9)
    barco(b, -5.4, 0.18, 9.2, 70, 3.4, 1.15, 'CastleRoof', roll=0)
    banco_rua(b, -2.8, 0, 9.0, 0, 1.8)
    b.marca('tronco', '', 0, 0, 0, 0, 4)
    b.marca('marca', 'CastleStoneDark', 0, 0, 0, 0, 8, 1, 8)
    b.marca('vista', 'topo', 2.4, 14.7, 2.4, 30) if v == 0 else None


def casinha_faroleiro(b, v=0):
    y0, t = 0.2, 0.45
    cx = (-2.6, 2.6, -2.2, 2.2)
    base_pedra(b, cx, t, y0)
    volume_pedra(b, cx, y0, 2.4, t, [V('f', 0.6, 1.3, 0, 2.15, 'porta', degrau=0.2, luz_=1), V('f', -1.4, 0.9, 0.9, 1.8, flor=True), V('e', 0.0, 0.9, 0.95, 1.85)], seed=211 + v, fora=estilo('castelo', relevo=0.45, pedra=(0.5, 1.1), fiada=0.45))
    cobertura(b, cx, y0 + 2.4, 2.9, 'x', 'ardosia' if v == 0 else 'telha_madeira', 0.45, 0.28, 'reboco', seed=212, tw=0.45)
    chamine_casa(b, 2.98, 0.2, 0.0, 6.4, 1.1, 0.75, yaw=90, seed=5)
    lareira(b, 2.35, y0, 0.2, -90, 1.5, 2.2, 0.5, brasao=False)
    quarto(b, -1.08, y0, -1.1, 90, 31, 'CastleRoof', 1.1)
    mesa_redonda(b, -1.25, y0, 0.8, 0.5, seed=33, bancos=1)
    quadro(b, 0.4, y0 + 1.4, -1.96, 0, 0.9, 0.8, 'veu')
    k = b.m
    for i in range(23):
        with b.frame(1.3 + (i % 8) * 0.09 - 0.3, y0 + 1.0 + (i // 8) * 0.32, -1.965, 0, 0, 24 if i % 5 == 4 else 3): k.quad((-0.012, 0, 0), (0.012, 0, 0), (0.012, 0.24, 0), (-0.012, 0.24, 0), 'WoodDark')
    lanterna_dentro(b, -0.6, y0 + 2.2, -0.2, alcance=6, forca=1.5, haste=3.1)
    sala(b, -0.4, y0, 0, 3.8, 3.4, 3, 'Fishing')


@lugar('aqueduto', 24, ('dia', (16, 1.75, 21), (-4, 7, 0), 18), ('claro', (-26, 15, 26), (0, 5, 0), 22), ('noite', (17.0, 13.6, 0.2), (-10, 12.4, 0), 18), ('dia', (-13, 1.75, 11), (-20, 5, 0), 18))
def aqueduto(v=0):
    b = bloco('aqueduto')
    b.pilha.append(b.pilha[-1] @ at(-2.0, 0, 0, 0))
    h, passo, w = 10.6, 6.4, 2.6
    fila = [(-3, True), (-2, True), (-1, True), (0, False), (1, True), (2, True)] if v == 0 else [(-3, True), (-2, False), (-1, True), (0, True), (1, False), (2, True)]
    e = estilo('castelo', fiada=0.8, pedra=(0.9, 2.0), relevo=0.4, tinta=0.3)
    x_de = lambda i: i * passo + passo / 2
    for i in range(-3, 4):
        x = i * passo - passo * 0.0
        inteiro = (i, True) in fila or (i - 1, True) in fila
        alto = h - 3.6 if inteiro else (4.4 if i % 2 else 2.8)
        cx = (x - 1.0, x + 1.0, -w / 2 - 0.1, w / 2 + 0.1)
        paredes(b, ret(*cx), -1.0, alto + 1.0, 0.5, [], fora=e, dentro='liso', seed=i * 3 + 221, cunhal=0.6, musgo=2.6, solido=False, ruinas={q: [(0, alto + 1.0), (0.5, alto + 0.2), (1, alto + 0.7)] for q in range(4)} if not inteiro else {})
        b.solido(cx[0] - 0.25, -1.0, cx[2] - 0.25, cx[1] + 0.25, alto, cx[3] + 0.25)
        talude(b, ret(cx[0] - 0.25, cx[1] + 0.25, cx[2] - 0.25, cx[3] + 0.25), -1.0, 1.4, 0.5, seed=i + 9)
        if inteiro: fita(b, ret(cx[0] - 0.25, cx[1] + 0.25, cx[2] - 0.25, cx[3] + 0.25), alto - 0.3, 0.35, 0.16, 'CastleStoneLight', True, 'k')
        b.marca('tronco', '', x, 0, 0, 0, 2.0)
        for s, viz in ((-1, i - 1), (1, i)):
            if inteiro and (viz, True) not in fila and not (i == 3 and s > 0):
                a_, c_ = sorted((x, x + s * 1.25))
                paredes(b, [(a_, w / 2 + 0.1), (c_, w / 2 + 0.1), (c_, -w / 2 - 0.1), (a_, -w / 2 - 0.1)], alto, 3.6, 0.5, [], pula=(3 if s > 0 else 1,), fora=e, dentro='liso', seed=i + 77, ruinas={q: [(0, 3.3), (0.4, 2.3), (0.7, 2.8), (1, 1.6)] if q == 0 else [(0, 1.6), (0.5, 2.4), (1, 3.3)] if q == 2 else [(0, 1.6), (0.5, 1.2), (1, 1.6)] for q in range(4)}, solido=False)
                b.k.tijolo(a_, alto, -w / 2, c_, alto + 1.5, w / 2, 'CastleStoneDark', sem='b')
                b.casco([(xx, y, z) for xx in (a_, c_) for y in (alto, alto + 1.8) for z in (-w / 2 - 0.3, w / 2 + 0.3)])
    for i, sim in fila:
        if not sim: continue
        a, c = i * passo, (i + 1) * passo
        for z, yaw in ((w / 2 + 0.1, 0), (-w / 2 - 0.1, 180)):
            p, q = ((a, z), (c, z)) if yaw == 0 else ((c, z), (a, z))
            muro(b, p, q, h - 3.6, 3.6, 0.5, [(passo / 2, passo - 2.5, h - 3.6, h - 0.9, 'arco')], fora=e, dentro='liso', seed=i * 5 + 231, lados='fd', solido=False, tampa=False)
        b.casco([(xx, y, z) for xx in (a, c) for y in (h - 0.75, h) for z in (-w / 2 - 0.35, w / 2 + 0.35)])
        for s in (-1, 1):
            b.k.tijolo(a, h, s * (w / 2 - 0.05) - 0.2, c, h + 0.62, s * (w / 2 - 0.05) + 0.2, 'CastleStone', sem='b', topo='CastleStoneLight')
            b.solido(a, h, s * (w / 2 - 0.05) - 0.2, c, h + 0.62, s * (w / 2 - 0.05) + 0.2)
            fita(b, [(a, s * (w / 2 + 0.35)), (c, s * (w / 2 + 0.35))] if s > 0 else [(c, s * (w / 2 + 0.35)), (a, s * (w / 2 + 0.35))], h - 0.1, 0.2, 0.14, 'CastleStoneLight', False, 'd')
        b.k.quad((a, h, -w / 2), (a, h, w / 2), (c, h, w / 2), (c, h, -w / 2), 'CastleStoneDark')
        b.k.quad((a, h - 0.75, w / 2), (a, h - 0.75, -w / 2), (c, h - 0.75, -w / 2), (c, h - 0.75, w / 2), 'CastleStoneDark')
        if i < 0 or v: b.a.quad((a, h + 0.13, -0.42), (a, h + 0.13, 0.42), (c, h + 0.13, 0.42), (c, h + 0.13, -0.42), 'LumeCyan')
        if i in (-3, 1): hera(b, (a + c) / 2, h - 0.2, w / 2 + 0.38, 0, 2.6, 3.4, i + 6)
        if i in (-1, 2): hera(b, (a + c) / 2 + 1, h - 0.2, -w / 2 - 0.38, 180, 2.2, 3.0, i + 8)
    fim = 0 if v == 0 else -2 * passo
    queda_lume(b, (fim, h + 0.15, 0), (fim + 1.6, 0.1, 0), 0.84, n=8)
    bacia(b, fim + 1.7, 0.1, 1.8, 3, agua='LumeCyan')
    luz(b, fim + 2.0, 1.8, 0.4, 'LumeCyan', 14, 2.4, 0.08, 0.9)
    corrente(b, fim + 2.4, 0.0, 1.5, 1.7, h + 3.2)
    if v == 0:
        entulho(b, 4.0, 0, 0.8, 3.0, 26, 1.2, 7)
    xe = 3 * passo + 2.6 if v == 0 else 3 * passo + 2.6
    torre(b, xe + 0.5, 0, 2.6, 0, h + 3.0, 0.6, 8, furos=[dict(furo(0, 0, 1.4, 0.05, 2.5, 'arco'), ang=0), dict(furo(0, 0, 1.5, h, h + 2.4, 'arco'), ang=-90), dict(furo(0, 0, 0.24, 4.4, 5.8, 'seteira'), ang=0)], topo='ameias' if v else 'cone', pe=dict(alto=1.6, sai=0.5, fundo=2.0), frisos=(h - 0.15,), h_telhado=5.0, seed=241, musgo=2.0)
    piso_redondo(b, xe + 0.5, 0, 2.05, 0.05, 0.3, 'CastleStoneDark', 16)
    escada_torre(b, xe + 0.5, 0, 1.98, [0.05, 5.2, h], sentido=1, porta=[0, 90, -90])
    b.k.tijolo(3 * passo - 0.1, h - 0.75, -w / 2 - 0.35, xe - 1.4, h, w / 2 + 0.35, 'CastleStone', topo='CastleStoneDark')
    b.solido(3 * passo - 0.1, h - 0.75, -w / 2 - 0.35, xe - 1.4, h, w / 2 + 0.35)
    caixa(b, -3 * passo + 1.2 if v == 0 else 0.6, h + 0.02, 0.74, 180, 'castelo')
    caixa(b, xe - 6.4 - (passo if v == 0 else 0), h + 0.02, -0.74, 0, 'nobre') if v == 0 else caixa(b, 2.4 * passo, h + 0.02, 0.74, 180, 'nobre')
    c = bloco('acampa')
    c.pilha[:] = b.pilha
    fx = -1.5 * passo if v == 0 else 0.5 * passo
    c.marca('fogo', '', fx, 0, 2.4)
    cama_palha(c, fx - 2.2, 0, 3.6, 10)
    cama_palha(c, fx + 2.2, 0, 3.8, -8)
    caixote(c, fx + 0.6, 0, 4.6, 20, 0.7, coisa='FungusCap', aberto=True)
    saque(c, fx - 0.6, 0, 4.8, 30, 'Camp', 0.9)
    sensor(b, fim + 4.6, 0, 3.4, 210)
    refletor(b, fim + 6.0, 0, 4.6, 230, 1.9, alcance=10, forca=1.7)
    caixa_mer(b, fim + 5.6, 0, 3.0, 40)
    saque(b, fim + 6.8, 0, 3.4, 0, 'Office', 0.8)
    arvore_cogumelo(b, -12.0, -0.2, 9.0, 6.4, 2.7, 13, alcance=9)
    for x, z, s in ((9.0, -8.0, 3), (-18.0, -7.0, 4), (14.0, 8.6, 5)): pedras(b, x, 0, z, 1.6, 5, 0.9, s, camada='k')
    b.marca('marca', 'CastleStone', 0, 0, 0, 0, 46, 0, 4)


@lugar('necropole', 22, ('dia', (0, 1.75, 19), (0, 5, -6), 17), ('noite', (-10, 1.75, 10), (2, 4.5, -8), 17), ('claro', (22, 16, 24), (0, 3, -4), 22), ('dentro', (0, 1.8, -7.4), (0, 1.6, -15), 15), ('noite', (5.0, 6.0, -4.6), (-9, 5.6, -8), 16))
def necropole(v=0):
    b = bloco('encosta')
    rng = random.Random(8 + v)
    y1, y2 = 4.2, 8.4
    zf, zg = -5.0, -8.6
    e = estilo('caverna', fiada=1.1, pedra=(1.0, 2.4), relevo=0.35, tinta=0.35)
    fs = [furo(0, zf, 2.4, 0.0, 3.2, 'portal')] + [furo(x, zf, 1.3, 0.9, 2.0, 'nicho') for x in (-14.4, -12.0, -9.6, -7.2, -4.8, 4.8, 7.2, 9.6, 12.0, 14.4)]
    fs2 = [furo(x, zg, 1.5, y1 + 0.5, y1 + 2.4, 'nicho') for x in (-13.0, -10.0, -7.0, -4.0, 4.0, 7.0, 10.0, 13.0)] + [furo(0, zg, 1.5, y1, y1 + 2.5, 'ogiva')]
    muro(b, (-17.0, zf), (17.0, zf), -1.0, y1 + 1.0, 1.4, [dict(f, c=f['x'] + 17.0, tipo='arco' if f['tipo'] == 'nicho' else f['tipo'], ornado=f['tipo'] != 'nicho') for f in fs], fora=e, dentro='caverna', seed=251, tampa=False, musgo=2.0)
    muro(b, (-15.4, zg), (15.4, zg), y1 - 0.2, y2 - y1 + 0.2, 1.2, [dict(f, c=f['x'] + 15.4, tipo='arco' if f['tipo'] == 'nicho' else f['tipo'], ornado=f['tipo'] != 'nicho') for f in fs2], fora=e, dentro='caverna', seed=252, tampa=False)
    fita(b, [(-17.0, zf + 0.7), (17.0, zf + 0.7)], y1 - 0.3, 0.32, 0.22, 'CastleStone', False, 'k')
    fita(b, [(-15.4, zg + 0.6), (15.4, zg + 0.6)], y2 - 0.3, 0.32, 0.2, 'CastleStone', False, 'k')
    for x in [f['x'] for f in fs[1:]]:
        b.k.quad((x - 0.8, 0.8, zf - 2.0), (x + 0.8, 0.8, zf - 2.0), (x + 0.8, 2.3, zf - 2.0), (x - 0.8, 2.3, zf - 2.0), 'CavernRockDark')
        b.k.tijolo(x - 0.75, 0.6, zf - 2.0, x + 0.75, 0.9, zf + 0.1, 'CastleStoneDark', sem='tb')
        for s in (-1, 1): b.k.quad(*[(x + s * 0.66, y, z) for y, z in (((0.9, zf), (0.9, zf - 2.0), (2.1, zf - 2.0), (2.1, zf)) if s < 0 else ((0.9, zf - 2.0), (0.9, zf), (2.1, zf), (2.1, zf - 2.0)))], 'CavernRock')
        b.k.quad((x - 0.7, 2.05, zf - 2.0), (x + 0.7, 2.05, zf - 2.0), (x + 0.7, 2.05, zf), (x - 0.7, 2.05, zf), 'CavernRockDark')
        b.solido(x - 0.75, 0.0, zf - 2.0, x + 0.75, 0.9, zf + 0.6)
        nicho_ossos(b, x, 0.885, zf - 0.75, 0, 1.2, 0.7, 0.7, round(x * 3) + 90, rng.random() < 0.75, None)
        if rng.random() < 0.4: vela_solta(b, x + 0.45, 0.91, zf + 0.3, rng.uniform(0.1, 0.24), 0.045, 'd', 'g')
    for i, x in enumerate([f['x'] for f in fs2[:-1]]):
        yy = y1 + 0.5
        b.k.quad((x - 0.9, yy - 0.1, zg - 1.5), (x + 0.9, yy - 0.1, zg - 1.5), (x + 0.9, yy + 2.1, zg - 1.5), (x - 0.9, yy + 2.1, zg - 1.5), 'CavernRockDark')
        for s in (-1, 1): b.k.quad(*[(x + s * 0.76, y, z) for y, z in (((yy, zg), (yy, zg - 1.5), (yy + 2, zg - 1.5), (yy + 2, zg)) if s < 0 else ((yy, zg - 1.5), (yy, zg), (yy + 2, zg), (yy + 2, zg - 1.5)))], 'CavernRock')
        b.k.quad((x - 0.8, yy + 1.95, zg - 1.5), (x + 0.8, yy + 1.95, zg - 1.5), (x + 0.8, yy + 1.95, zg), (x - 0.8, yy + 1.95, zg), 'CavernRockDark')
        b.k.tijolo(x - 0.8, yy - 0.3, zg - 1.5, x + 0.8, yy, zg + 0.62, 'CastleStoneDark', sem='tb')
        b.solido(x - 0.8, y1 - 0.1, zg - 1.5, x + 0.8, yy, zg + 0.6)
        if i == 5: ossos(b, x, yy, zg - 0.6, 0.45, 9, 5, 1)
        elif i in (1, 6): armadura(b, x, yy, zg - 0.7, 0, 0.98, ('espada', 'lanca')[i % 2], ('CastleBannerDark', 'ClothNavy')[i % 2], False, False, i)
        else: ossos(b, x, yy, zg - 0.7, 0.5, 10, i + 3, 1) if i % 2 else caveira(b, x, yy, zg - 0.4, 10, 1.2)
        with b.frame(x, yy - 0.42, zg + 0.63): b.d.tijolo(-0.22, 0, 0, 0.22, 0.16, 0.02, 'AgedGoldDark', sem='t')
    papel(b, 7.0 - 0.9 + 0.35, y1 + 1.25, zg + 0.64, 0, 'abismo_nicho', 1)
    fita_zebrada(b, (5.6, y1, zg + 1.5), (8.4, y1, zg + 1.5))
    refletor(b, 9.0, y1, zg + 1.8, 200, 1.6, alcance=8, forca=1.4, duplo=False)
    for q in (b.k,):
        q.quad((-17.0, y1, zg), (-17.0, y1, zf + 0.7), (17.0, y1, zf + 0.7), (17.0, y1, zg), 'CavernRock')
    pavimento(b, -16.5, 16.5, zg + 0.7, zf + 0.6, y1, 'cripta', seed=5)
    for a, c in ((-17.0, -1.6), (1.6, 17.0)): b.solido(a, y1 - 0.6, zg - 0.4, c, y1, zf + 0.7)
    b.solido(-1.6, y1 - 0.45, zg - 0.4, 1.6, y1, zf + 0.7)
    parapeito(b, [(-16.8, zf + 0.5), (16.8, zf + 0.5)], y1, 0.8, 0.34, vaos=[(-15.2, zf + 0.5, 2.2)], pilares=3.4)
    escada(b, -7.4 - 1.0, zf + 1.95, -90, 0, y1, 1.9, guarda=('muro', None), base=-0.8)
    L = comprimento_escada(0, y1)
    laje(b, -8.4 - L - 2.0, -8.4 - L + 0.05, zf + 0.6, zf + 2.95, y1, 0.5, 'CastleStoneDark')
    muro(b, (-8.4 - L - 2.0, zf + 2.9), (-8.4 - L, zf + 2.9), -0.8, y1 + 1.7, 0.4, [], fora=e, dentro=e, seed=5)
    b.k.tijolo(-8.4 - L - 2.0, -0.8, zf + 0.6, -8.4 - L, y1 - 0.5, zf + 2.8, 'CavernRockDark', sem='cb')
    b.solido(-8.4 - L - 2.0, -0.8, zf + 0.6, -8.4 - L, y1 - 0.5, zf + 2.8)
    for i, (x, y, z, rx, ry, rz) in enumerate(((-19.0, -1.0, -10.5, 5.2, 13.0, 6.6), (19.0, -1.0, -10.0, 5.4, 12.0, 6.8), (-9.5, 7.2, -15.0, 8.0, 7.4, 5.6), (9.0, 7.4, -15.2, 8.6, 8.4, 5.6), (0.0, 7.4, -14.8, 6.4, 8.8, 5.6), (-15.0, 7.4, -11.0, 4.0, 4.0, 2.8), (14.6, 7.4, -11.0, 4.0, 4.6, 2.8), (-10.2, -1.0, -14.8, 5.6, 7.4, 4.4), (10.2, -1.0, -14.8, 5.6, 7.4, 4.4), (0.0, -1.0, -19.6, 7.0, 7.6, 3.2))): rochedo(b, x, y, z, rx, ry, rz, i + 21 + v * 9)
    for x, s in ((-16.6, 3), (15.8, 5), (0, 8)): estalactites(b, x, y2 + 0.2, zg + 0.4, 1.2, 5, 1.4, s, 'CavernRock', None, 'd')
    for x, w in ((-11.0, 3.0), (5.6, 2.4), (13.0, 2.6)): hera(b, x, y1 - 0.1, zf + 0.74, 0, w, 2.4, round(x) + 30)
    c = bloco('jazigo')
    cx = (-3.6, 3.6, -15.4, zf - 0.6)
    laje(c, *cx, 0.04, 0.5, 'CastleStoneDark', piso='cripta', sem_teto=True)
    for a, q in (((cx[0], cx[3]), (cx[0], cx[2])), ((cx[0], cx[2]), (cx[1], cx[2])), ((cx[1], cx[2]), (cx[1], cx[3]))): muro(c, q, a, -0.4, 4.0, 0.5, [], fora='aparelho_cripta', dentro='aparelho_cripta', seed=round(a[0] + a[1]) + 60, tampa=False)
    for zz in (-12.0, -8.8):
        for s in (-1, 1): coluna(c, s * 2.4, zz, 0.04, 2.3, 0.26, 'CastleStone', feixe=True)
    berco(c, -3.4, 3.4, cx[2], cx[3], 1.95, 1.55, 'z', 'CavernRockDark', 'CastleStone', 8, 3.2)
    c.solido(-3.8, 3.52, cx[2], 3.8, 3.7, cx[3])
    sarcofago(c, 0, 0.04, -12.6, 0, brilho='LumeCyan', aberto=True)
    for s in (-1, 1):
        braseiro(c, s * 1.7, 0.04, -14.4, 0.8, 8)
        nicho_ossos(c, s * 3.32, 1.0, -13.4, -90 * s, 1.4, 0.6, 0.5, s + 5)
    luz(c, 0, 2.0, -12.4, 'LumeCyan', 8, 2.0, 0.06, 0.8)
    velas(c, -1.0, 0.04, -11.2, 8, 0.4, 3)
    caixa(c, 2.85, 0.05, -10.4, -90, 'nobre')
    caixa(c, -2.7, 0.05, -7.6, 90, 'castelo')
    sala(c, 0, 0.04, -9.6, 5.0, 6.0, 3, 'Church')
    area_em(c, 0, 0.04, -10.6, 7.2, 3.6, 9.6)
    for s in (-1, 1):
        estatua(b, s * 3.0, 0, zf + 2.3, 0, 1.35, 'lume' if s < 0 else 'espada', h_base=0.9, quebrada=s > 0)
        tocha(b, s * 1.9, 2.4, zf + 0.72, 0, 11, seed=s + 5)
        braseiro(b, s * 9.0, y1, zf - 0.6, 0.8, 9) if s > 0 else None
    for i, (x, z, yaw) in enumerate(((-6.0, 3.0, 4), (-2.6, 4.4, -6), (3.0, 3.4, 3), (6.4, 4.8, -4), (-9.0, 6.2, 8), (9.6, 2.8, -8), (0.4, 8.2, 0), (-4.4, 9.4, 5), (5.2, 9.6, -5))): lapide(b, x, 0, z, yaw, i)
    arvore_cogumelo(b, 13.0, -0.2, 6.0, 7.0, 3.0, 17, 'FungusCapDark', 'FungusCap', 'LumeViolet', 10)
    for x, z in ((-12.0, 8.0), (11.0, -1.0)): poste_lume(b, x, 0, z, 90, 3.0, 10, 1.7)
    posto(b, 0.0, 0.02, -2.6, 0, 'armadura_oca', 16)
    posto(b, -11.0, y1 + 0.02, zf - 0.6, 0, 'lanceiro_oco', 14)
    posto(b, 11.4, y1 + 0.02, zf - 0.9, 0, 'arqueiro_oco', 8)
    saque(b, -14.0, y1, zg + 1.4, 0, 'Church', 0.8)
    b.marca('marca', 'CastleStoneDark', 0, 0, -9, 0, 38, 0, 10)
    b.marca('vista', 'jazigo', 0, 1.7, -7.0, 180)


def lapide(b, x, y, z, yaw=0, tipo=0):
    with b.frame(x, y, z, yaw, 0, (tipo * 7 % 5 - 2) * 2.0):
        t = tipo % 3
        b.d.tijolo(-0.42, -0.1, -0.1, 0.42, 0.95 if t else 0.7, 0.1, 'CastleStone', sem='b')
        if t == 1:
            b.d.pol([(-0.42, 0.95, 0.1), (0.42, 0.95, 0.1), (0.0, 1.3, 0.1)], 'CastleStoneLight')
            b.d.pol([(0.42, 0.95, -0.1), (-0.42, 0.95, -0.1), (0.0, 1.3, -0.1)], 'CastleStone')
        if t == 2: b.d.tijolo(-0.52, 0.95, -0.14, 0.52, 1.1, 0.14, 'CastleStoneLight')
        b.d.tijolo(-0.45, 0, 0.12, 0.45, 0.14, 1.9, 'CastleStoneDark', sem='b')
        emblema_lume(b.d, 0, 0.6, 0.112, 0.2, 'AgedGoldDark')
        b.solido(-0.45, 0, -0.1, 0.45, 0.9, 0.1)
        if tipo % 2: vela_solta(b, 0.2, 0.14, 0.4, 0.16, 0.05, 'd', 'g')


@lugar('circulo', 16, ('dia', (0, 1.75, 16), (0, 2.4, 0), 18), ('noite', (-9, 2.0, 9.5), (2, 1.8, -2), 17), ('claro', (17, 13, 17), (0, 1, 0), 22))
def circulo(v=0):
    b = bloco('roda')
    n, r = (9, 9.6) if v == 0 else (11, 10.2)
    rng = random.Random(3 + v)
    runas = ((0, 0.6), (0.28, 0.2), (0.0, -0.2), (-0.28, 0.2)), ((-0.3, 0.5), (0.3, 0.5), (0.0, -0.4)), ((-0.25, -0.4), (0.25, 0.0), (-0.25, 0.4)), ((-0.3, 0.0), (0.0, 0.5), (0.3, 0.0), (0.0, -0.5))
    caidas = {4} if v == 0 else {2, 7}
    praca_aneis(b, 0, 0, 2.4, 11.4, 0.03, 1.2, 5 + v, 0.5, ('CavernRock', 'CavernRockLight', 'CastleStoneDark', 'SlateRock'))
    for i in range(n):
        a = math.tau * i / n
        x, z = math.sin(a) * r, math.cos(a) * r
        h, w = rng.uniform(4.2, 5.6), rng.uniform(1.3, 1.7)
        apoia = v == 0 and i in (0, 1, 2, 6, 7)
        if apoia: h = 5.04
        caiu = i in caidas
        with b.frame(x, 0.35 if caiu else 0, z, math.degrees(a) + (30 if caiu else 0), 88 if caiu else 0 if apoia else rng.uniform(-5, 5), 0 if caiu or apoia else rng.uniform(-4, 4)):
            q = [[(px * w / 2 * f + rng.uniform(-0.07, 0.07), y, pz * w * 0.3 * f + rng.uniform(-0.05, 0.05)) for px, pz in ((-1, -0.8), (-0.4, -1), (0.6, -1), (1, -0.5), (1, 0.7), (0.3, 1), (-0.7, 1), (-1, 0.4))] for y, f in ((-0.8, 1.08), (0.0, 1.05), (h * 0.5, 0.98), (h * 0.86, 0.94 if apoia else 0.86), (h, 0.9 if apoia else 0.6))]
            b.k.rings(q, lambda j, k: ('CavernRockLight', 'SlateRock', 'CavernRock')[(j * 3 + k) % 3], (True, True))
            b.casco([p for l in q for p in l[::2]])
            if not caiu:
                for s in (1, -1):
                    g = runas[(i + (s > 0)) % 4]
                    for p0, p1 in zip(g, g[1:] + g[:1]):
                        u, t_ = Vector((p0[0], p0[1])), Vector((p1[0], p1[1]))
                        d = (t_ - u).normalized()
                        o = Vector((-d.y, d.x)) * 0.045
                        f = [(u.x - o.x, h * 0.56 + u.y - o.y, s * w * 0.315), (t_.x - o.x, h * 0.56 + t_.y - o.y, s * w * 0.315), (t_.x + o.x, h * 0.56 + t_.y + o.y, s * w * 0.315), (u.x + o.x, h * 0.56 + u.y + o.y, s * w * 0.315)]
                        b.g.pol(f[::s], 'LumeCyan')
        b.marca('tronco', '', x, 0, z, 0, 1.0)
        if i % 3 == 0: musgo(b, x + 0.6, 0, z + 0.5, 1.0, i)
        if not caiu and i % 3 == 1: luz(b, x * 0.88, 2.4, z * 0.88, 'LumeCyan', 7, 1.2, 0.08, 0.5)
    if v == 0:
        for i in (0, 1, 6):
            a, c = math.tau * i / n, math.tau * (i + 1) / n
            p, q = Vector((math.sin(a) * r, 0, math.cos(a) * r)), Vector((math.sin(c) * r, 0, math.cos(c) * r))
            m = (p + q) / 2
            with b.frame(m.x, 5.0, m.z, math.degrees((a + c) / 2)):
                L = (q - p).length + 1.5
                b.k.tijolo(-L / 2, 0, -0.55, L / 2, 0.75, 0.55, 'CavernRockLight')
                b.solido(-L / 2, 0, -0.55, L / 2, 0.75, 0.55)
                musgo(b, 0.4, 0.75, 0, 0.8, i + 9)
    m = 9
    anel = lambda q, y: [(math.sin(math.tau * i / m) * q, y, math.cos(math.tau * i / m) * q) for i in range(m)]
    b.k.rings([anel(2.1, -0.1), anel(2.0, 0.55), anel(1.6, 0.62), anel(1.5, 0.4)], 'CastleStoneDark', (False, False))
    b.g.pol(anel(1.52, 0.46), 'LumeCyan')
    b.casco(anel(2.1, -0.1) + anel(2.0, 0.58))
    luz(b, 0, 1.8, 0, 'LumeCyan', 14, 2.4, 0.06, 0.7)
    for i in range(3 if v == 0 else 5): cristais(b, math.sin(i * 2.2) * 1.9, 0.3, math.cos(i * 2.2) * 1.9, 0.3, 0.9, 4, seed=i + 5, solido=False)
    for x, z, yaw in ((3.6, 2.4, 235), (-3.4, 3.2, 130), (-1.0, -4.2, 10)): sensor(b, x, 0, z, yaw)
    cabo(b, [(3.6, 0.03, 2.4), (5.4, 0.03, 4.0), (11.6, 0.03, 5.6)], camada='d')
    cabo(b, [(-3.4, 0.03, 3.2), (3.0, 0.03, 5.6), (11.6, 0.03, 5.4)], camada='d', seed=4)
    mesa_campo(b, 12.2, 0, 4.4, 80, 1.8, 0.75, 0.76, ('radio', 'papeis', 'amostras'), 3)
    with externo(b): mer(b, 'gerador', 12.8, 0, 7.4, 60, 2, ligado=True, cor='JumpOrange')
    refletor(b, 10.4, 0, 7.2, 230, 2.0, alcance=11, forca=1.8)
    caixa(b, 11.8, 0, 1.6, 200, 'castelo')
    saque(b, 12.6, 0.77, 4.5, 80, 'Office', 0.6, 1)
    saque(b, -2.8, 0, -2.6, 0, 'Church', 0.9)
    if v: arvore_cogumelo(b, -11.6, -0.2, -5.6, 8.0, 3.4, 21, 'FungusCapDark', 'FungusCap', 'LumeViolet', 11)
    for x, z, s in ((-12.4, 7.0, 3), (7.0, -12.0, 4)): pedras(b, x, 0, z, 1.4, 5, 0.7, s, camada='k')
    posto(b, 0.0, 0.02, 5.4, 0, 'armadura_oca', 14) if v else None
    b.marca('marca', 'CavernRockLight', 0, 0, 0, 0, 22, 1, 22)


@lugar('santuario', 11, ('noite', (6.6, 1.75, 10.5), (0, 3.6, -1), 18), ('claro', (-11, 8, 12), (0, 3, 0), 22), ('dia', (0, 1.75, 6.0), (0, 3.4, -2), 16))
def santuario(v=0):
    b = bloco('santuario')
    n = 8
    anel = lambda q, y, g=0.5: [(math.sin(math.tau * (i + g) / n) * q, y, math.cos(math.tau * (i + g) / n) * q) for i in range(n)]
    for i, (q, y) in enumerate(((6.4, 0.2), (5.8, 0.4), (5.2, 0.6))):
        b.k.rings([anel(q, y - 0.4 if i == 0 else y - 0.2), anel(q, y)], 'CastleStone' if i % 2 else 'CastleStoneDark', (False, True))
        b.casco(anel(q, y - 0.4) + anel(q, y))
    praca_aneis(b, 0, 0, 1.4, 5.0, 0.615, 0.9, 4 + v, 0.7)
    fica = range(n) if v == 0 else (0, 1, 2, 5, 7)
    for i in range(n):
        x, _, z = anel(4.5, 0)[i]
        if i in fica: coluna(b, x, z, 0.6, 5.0, 0.32, feixe=False)
        else:
            coluna(b, x, z, 0.6, 1.4 + (i % 3) * 0.7, 0.32, capitel=False)
            with b.frame(x * 1.45, 0.3, z * 1.45, i * 50, 90): b.k.tube((0, 0, 0), (0, 2.2, 0), 0.31, None, 10, 'CastleStoneLight')
    if v == 0:
        b.k.rings([anel(4.95, 5.0), anel(4.95, 5.6), anel(4.2, 5.6), anel(4.2, 5.0)], 'CastleStoneLight', (False, False))
        b.k.rings([anel(4.2, 5.0), anel(4.95, 5.0)], 'CastleStone', (False, False))
        for i in range(n):
            a, c, d, e = anel(4.95, 5.0)[i], anel(4.95, 5.0)[(i + 1) % n], anel(4.2, 5.0)[(i + 1) % n], anel(4.2, 5.0)[i]
            b.casco([(p[0], y, p[2]) for p in (a, c, d, e) for y in (5.0, 5.6)])
            t = anel(5.1, 5.6)
            u = anel(2.4, 7.5)
            agua(b, t[i], t[(i + 1) % n], u[(i + 1) % n], u[i], telhas['ardosia'], 0.14, 'forro', True, i)
        b.k.rings([anel(2.62, 7.3), anel(2.56, 7.7), anel(2.1, 7.7), anel(2.1, 7.2), anel(2.62, 7.2)], 'AgedGold', (False, False))
    else:
        for i in (0, 1):
            a, c = anel(4.95, 5.0)[i], anel(4.95, 5.0)[i + 1]
            d, e = anel(4.2, 5.0)[i + 1], anel(4.2, 5.0)[i]
            p = lambda q, y: (q[0], y, q[2])
            for f, cor in (((p(a, 5.0), p(c, 5.0), p(c, 5.6), p(a, 5.6)), 'CastleStoneLight'), ((p(a, 5.6), p(c, 5.6), p(d, 5.6), p(e, 5.6)), 'CastleStoneLight'), ((p(d, 5.0), p(e, 5.0), p(e, 5.6), p(d, 5.6)), 'CastleStone'), ((p(e, 5.0), p(d, 5.0), p(c, 5.0), p(a, 5.0)), 'CastleStoneDark')): b.k.quad(*f, cor)
            b.casco([p(q, y) for q in (a, c, d, e) for y in (5.0, 5.6)])
        entulho(b, 1.8, 0.6, -2.4, 1.9, 18, 0.8, 5)
        entulho(b, -5.4, 0, 2.6, 1.6, 14, 0.8, 6)
    for i, (x, z, h, r) in enumerate(((0.0, -1.3, 4.0, 0.62), (-1.7, 0.4, 3.0, 0.5), (1.6, 0.3, 2.4, 0.46))):
        aceso = v == 0 or i == 1
        alto = h if v == 0 or i == 1 else h * (0.42 if i == 0 else 0.6)
        vela_gigante(b, x, 0.6, z, alto, r, aceso, i + 3)
        if not aceso and i == 0:
            with b.frame(x + 1.4, 0.95, z - 0.8, 60, 82): b.k.tube((0, 0, 0), (0, 1.9, 0), r, r * 0.95, 10, 'MushroomCream')
    for i in range(3):
        a = math.radians(-40 + i * 40)
        x, z = math.sin(a) * 3.0, math.cos(a) * 3.0
        velas(b, x, 0.6, z, 7, 0.36, i + 8, True, 0)
        jarro(b, x + 0.5, 0.6, z, ('RoofTileDark', 'CastleRoof', 'AgedGold')[i], 1.0, camada='d')
    banco_rua(b, -3.0, 0, 7.8, 10, 1.8)
    for s in (-1, 1): estatua(b, s * 3.4, 0, 7.4, 0 if s < 0 else 0, 1.0, 'lume', h_base=0.7, quebrada=v == 1 and s > 0) if s > 0 or v else None
    caixa(b, -2.6, 0.62, -2.4, 40, 'castelo')
    saque(b, 2.8, 0.6, -2.2, -40, 'Church', 0.8)
    saque(b, 0.6, 0.6, 2.6, 0, 'Church', 0.8)
    capim(b, -7.4, 0, 3.0, 1.2, 14, 3, 0.45)
    for x, z, s in ((-7.6, -4.0, 5), (7.4, -4.8, 7)): arvore_cogumelo(b, x, -0.2, z, 4.6 + s * 0.2, 2.0, s, alcance=7 if s == 5 else 0)
    b.marca('tronco', '', 0, 0, 0, 0, 4)
    b.marca('marca', 'CastleStone', 0, 0, 0, 0, 12, 1, 12)


def vela_gigante(b, x, y, z, h, r, aceso=True, seed=1, alcance=13.0):
    rng = random.Random(seed)
    n = 10
    anel = lambda q, v: [(x + math.cos(math.tau * i / n) * q * rng.uniform(0.96, 1.05), y + v, z + math.sin(math.tau * i / n) * q * rng.uniform(0.96, 1.05)) for i in range(n)]
    b.k.rings([anel(r * 1.9, 0), anel(r * 1.7, 0.12), anel(r * 1.25, 0.2), anel(r, 0.5), anel(r * 0.97, h * 0.6), anel(r * 0.94, h - 0.15), anel(r * 0.8, h)], 'MushroomCream', (False, True), True)
    for i in range(9):
        a, c = rng.random() * math.tau, rng.uniform(0.25, 0.85) * h * 0.5
        px, pz = x + math.cos(a) * r * 1.0, z + math.sin(a) * r * 1.0
        b.d.tube((px, y + h - 0.05, pz), (px + math.cos(a) * 0.03, y + h - c, pz + math.sin(a) * 0.03), 0.05, 0.085, 5, 'PlasterWhite')
    b.casco([p for v in (0, h) for p in anel(r * 1.05, v)])
    b.k.tube((x, y + h, z), (x + 0.03, y + h + 0.22, z), 0.05, 0.03, 5, 'Soot')
    if aceso:
        grande_chama(b, x, y + h + 0.1, z, r * 0.85)
        luz(b, x, y + h + 0.9, z + r + 0.5, 'TorchGlow', alcance, 2.2, 0.18, 1.2)


@lugar('torre_vigia_2', 14, ('dia', (11, 1.75, 15), (0, 7, 0), 18), ('claro', (-16, 12, 14), (0, 6, 0), 22), ('dentro', (1.0, 1.9, 1.6), (-1.2, 2.4, -1.4), 14), ('noite', (-9, 1.75, 11), (0.6, 7, 0), 18))
def torre_rachada():
    b = bloco('torre')
    niveis = [0.12, 4.4, 8.6]
    furos = [dict(furo(0, 0, 1.5, 0.12, 2.65, 'porta', folha=True), ang=0, folha_z=-0.56)] + [dict(furo(0, 0, 0.34, y + 1.0, y + 2.4, 'seteira'), ang=a) for y, a in ((0.12, 225), (4.4, 315), (4.4, 45))]
    torre(b, 0, 0, 4.4, 0.12, 13.6, 0.85, 12, 0.0, furos, fora='castelo', dentro='aparelho', topo='nada', pe=dict(alto=2.0, sai=0.8, fundo=4), frisos=(4.3,), seed=261, musgo=2.2, ruina=[(0, 11.6), (0.16, 13.4), (0.28, 9.4), (0.4, 4.4), (0.52, 2.6), (0.62, 5.0), (0.76, 10.0), (0.9, 13.0), (1, 11.6)])
    piso_redondo(b, 0, 0, 3.82, 0.12, 0.4, 'CastleStoneDark', 24)
    soleira(b, 1.5, 3.4, 5.3, 0.12)
    voltas = escada_torre(b, 0, 0, 3.5, niveis, [115, 260], 1, 1.6, 24, ultimo=False)
    chega = voltas[1]['fim']
    em = lambda ang, raio, y: (ponto_em(0, 0, ang, raio)[0], y, ponto_em(0, 0, ang, raio)[1])
    for i in range(6): setor(b, 0, 0, 0.0 if i < 5 else 1.4, 3.6, chega + i * 14, chega + i * 14 + 14, 8.6, 0.3, 'PlankDark', teto='WoodDark', lados='b' if i == 5 else 'a' if i == 0 else '')
    for q in (chega + 8, chega + 40, chega + 72):
        p0, p1 = em(q, 3.7, 8.16), em(q, 0.0, 8.16)
        b.k.tube(p0, p1, 0.12, None, 4, 'WoodDark', (True, True), twist=math.pi / 4)
    viga_caida(b, (1.4, 0.0, -9.4), (0.4, 3.3, -4.3), 0.26)
    entulho(b, 2.0, 0, -6.2, 3.0, 30, 1.2, 4)
    entulho(b, -0.6, 0.12, -1.2, 1.1, 10, 0.5, 5)
    rampa_entulho(b, 1.6, -10.4, 0, 0, 2.4, 3.2, 5.0, 6)
    cristais(b, *em(75, 2.8, 0.12), 0.6, 1.9, 8, seed=6, alcance=8)
    hera(b, -3.6, 9.4, 2.0, -60, 2.2, 5.0, 4)
    hera(b, 3.4, 8.0, 2.4, 55, 1.8, 4.0, 5)
    for s in (-1, 1): tocha(b, s * 1.45, 2.4, 4.31, 0, 11, acesa=s > 0, seed=s + 2)
    lanterna_dentro(b, -1.6, 3.2, 0.8, alcance=8, forca=1.6)
    cama_palha(b, *em(60, 2.2, 4.42), 150)
    caixa(b, *em(112, 2.5, 4.42), 292, 'castelo')
    caixa(b, *em(chega + 62, 2.6, 8.62), chega + 242, 'castelo')
    saque(b, *em(chega + 34, 2.4, 8.62), 0, 'Hunting', 0.8)
    saque(b, 1.2, 0.12, 1.8, 0, 'Armory', 0.9)
    estandarte(b, 0, 9.6, 4.45, 0, 1.4, 3.8, rasgado=0.35)
    posto(b, 2.4, 0, 7.0, 0, 'armadura_oca', 18)
    posto(b, *em(142, 1.7, 4.42), 170, 'arqueiro_oco', 8)
    for x, z, s in ((-8.0, -4.0, 3), (8.4, 4.4, 4)): pedras(b, x, 0, z, 1.5, 5, 0.8, s, camada='k')
    arvore_cogumelo(b, -7.4, -0.2, 6.0, 5.4, 2.3, 27, alcance=8)
    b.marca('tronco', '', 0, 0, 0, 0, 4)
    b.marca('marca', 'CastleStoneDark', 0, 0, 0, 0, 9, 1, 9)


@lugar('posto_meridiano', 22, ('noite', (14, 1.75, 17), (-1, 3, 0), 18), ('claro', (-22, 13, 20), (0, 2, 0), 22), ('dentro', (1.6, 2.0, 2.0), (-4.4, 1.4, -1.6), 14), ('dentro', (5.4, 2.0, 1.4), (9.6, 1.3, -1.6), 14), ('noite', (-14, 1.75, 6), (-6, 2, -6), 18))
def posto_meridiano(v=0):
    b = bloco('posto')
    y0, h, t = 0.5, 2.9, 0.16
    cx, cq = (-5.6, 3.0, -2.8, 2.8), (3.0, 9.6, -2.8, 2.8)
    laje(b, -5.6, 9.6, -2.8, 2.8, y0, 0.2, 'FloorTile', teto='SteelGrayDark', lado='SteelGrayDark')
    for x in (-5.0, -1.4, 2.4, 6.0, 9.0):
        for z in (-2.4, 2.4): b.k.tijolo(x - 0.16, -0.3, z - 0.16, x + 0.16, y0 - 0.2, z + 0.16, 'ConcreteDark', sem='bc')
    fs = [furo(-1.0, 2.8, 1.2, y0, y0 + 2.2, 'vao'), furo(-3.8, 2.8, 2.2, y0 + 0.95, y0 + 2.0, 'vao'), furo(1.4, 2.8, 1.4, y0 + 0.95, y0 + 2.0, 'vao'), furo(-5.6, 0, 1.8, y0 + 0.95, y0 + 2.0, 'vao'), furo(-2.2, -2.8, 2.4, y0 + 1.1, y0 + 2.0, 'vao')]
    paredes(b, ret(*cx), y0, h, t, fs + [furo(3.0, 1.2, 1.2, y0, y0 + 2.2, 'vao')], fora='chapa_branca', dentro='dentro_mer', pedras=False, tampa=False, seed=5)
    paredes(b, ret(*cq), y0, h, t, [furo(6.4, 2.8, 2.0, y0 + 0.95, y0 + 2.0, 'vao'), furo(9.6, 0.4, 1.1, y0, y0 + 2.2, 'vao')], pula=(3,), fora='chapa_branca', dentro='dentro_mer', pedras=False, tampa=False, seed=6)
    vidraca_mer(b, -3.8, 2.8, 2.2, y0 + 0.95, y0 + 2.0, 0)
    vidraca_mer(b, -5.6, 0, 1.8, y0 + 0.95, y0 + 2.0, -90)
    for x, z, w, yaw in ((1.4, 2.8, 1.4, 0), (-2.2, -2.8, 2.4, 180), (6.4, 2.8, 2.0, 0)):
        with b.frame(x, 0, z, yaw):
            for s in (-1, 1): b.d.tijolo(s * w / 2 - 0.05, y0 + 0.9, -0.12, s * w / 2 + 0.05, y0 + 2.05, 0.14, 'SteelGrayDark')
            for yy in (y0 + 0.95, y0 + 2.0): b.d.tijolo(-w / 2, yy - 0.05, -0.12, w / 2, yy + 0.05, 0.14, 'SteelGrayDark')
            for i in range(4): b.v.pol([(-w / 2 + w * i / 4, y0 + 1.0, 0.0), (-w / 2 + w * (i + 1) / 4, y0 + 1.0, 0.0), (-w / 2 + w * (i + 0.6) / 4, y0 + 1.3 + (i % 2) * 0.25, 0.0)], 'Glass')
    laje(b, -5.9, 9.9, -3.1, 3.1, y0 + h + 0.2, 0.2, 'SteelGrayLight', [(5.0, 7.2, -1.8, 0.4)], teto='PlasterWhite', lado='SteelGrayDark')
    for z, yaw in ((2.89, 0), (-2.89, 180)):
        with b.frame(2.0, y0, z, yaw):
            b.d.quad((-7.5, 2.25, 0), (7.5, 2.25, 0), (7.5, 2.65, 0), (-7.5, 2.65, 0), 'AirlinerTeal')
            escrita(b, 'MERIDIANO  POSTO 7', 2.0 if yaw == 0 else -1.0, 2.45, 0.008, 0, 0.26, 'EyeWhite')
            b.d.quad((-7.5, 2.15, 0), (7.5, 2.15, 0), (7.5, 2.2, 0), (-7.5, 2.2, 0), 'JumpOrange')
    for x, z, yaw in ((-1.0, 2.8, 0), (9.6, 0.4, 90)):
        with b.frame(x, 0, z, yaw):
            for i in range(3):
                b.k.tijolo(-0.8, 0.5 - (i + 1) * 0.166 - 0.05, 0.1 + i * 0.3, 0.8, 0.5 - i * 0.166 - 0.02, 0.4 + i * 0.3, 'MetalPlate')
            b.casco([(s * 0.8, y, z_) for s in (-1, 1) for y, z_ in ((0.48, 0.08), (0.48, 0.3), (0.0, 1.1), (0.0, 0.08))])
            for s in (-1, 1): b.d.tijolo(s * 0.62 - 0.05, y0, -0.12, s * 0.62 + 0.05, y0 + 2.25, 0.14, 'SteelGrayDark')
    b.marca('folha', 'ferro', -1.0, y0 + 0.012, 2.8, 0, 1.14, 2.16)
    f = mer(b, 'mesa_escritorio', -4.6, y0, -1.9, 0, 4, itens=('papel', 'telefone', 'computador'))
    mer(b, 'computador_antigo', *f.ponto('computador'), 0, 5, quebrado=True)
    papel(b, -2.57, y0 + 0.775, -1.95, 188, 'abismo_posto', 0)
    mesa_campo(b, -2.6, y0, -1.95, 0, 1.7, 0.75, 0.76, ('radio', 'cafe'), 5)
    mer(b, 'cadeira_giratoria', -4.4, y0, -0.8, 160, 4, caida=False)
    mer(b, 'cadeira', -2.0, y0, -0.6, 40, 6, caida=True)
    mer(b, 'arquivo_gaveta', 0.6, y0, -2.42, 0, 5, n=2, abertas=(1, None))
    mer(b, 'quadro_avisos', -4.6, y0 + 1.75, -2.71, 0, 6, w=1.3, h=0.85, titulo='COLETA')
    mer(b, 'armario_metal', -5.24, y0, 1.85, 90, 11, n=2, cor='LabTeal')
    mesa_campo(b, -3.8, y0, 2.33, 180, 1.9, 0.75, 0.86, ('amostras', 'papeis', 'lampada'), 13)
    mer(b, 'cadeira', -3.7, y0, 1.45, 10, 12)
    mesa_campo(b, 2.5, y0, -1.2, -90, 1.8, 0.75, 0.86, ('amostras', 'lampada', 'papeis'), 9)
    mer(b, 'cadeira', 1.65, y0, -1.1, 95, 9)
    mer(b, 'estante_amostras', 1.62, y0, -2.53, 0, 4, n=4)
    mer(b, 'extintor', 0.0, y0, 2.71, 180, 4)
    mer(b, 'cabide_parede', 4.25, y0, 2.71, 180, 5, n=4, cor='ClothOlive')
    mer(b, 'mala', 4.2, y0, -0.15, 8, 5, cor='ClothOlive')
    mer(b, 'mesa_cantina', 8.3, y0, 1.9, 0, 4, w=1.2)
    mer(b, 'esqueleto', -0.2, y0, -1.7, 120, 6, pose='encostado', roupa='operario')
    mer(b, 'beliche', 8.7, y0, -1.6, 0, 7, manta='ClothOlive')
    mer(b, 'cama_ferro', 4.2, y0, -1.5, 0, 8, manta='ClothKhaki', arrumada=False)
    mer(b, 'armario_metal', 5.4, y0, -2.5, 0, 8, n=2, cor='LabTeal')
    cristais(b, 6.2, y0, -0.6, 0.9, 3.8, 10, ('LumeBlue', 'LumeCyan', 'VeilBlue'), 'LumeWhite', seed=12, alcance=9)
    cristais(b, 7.2, y0, -1.8, 0.5, 1.6, 6, seed=14)
    entulho(b, 5.6, y0, 0.4, 0.9, 9, 0.4, 3, ('SteelGrayLight', 'PlasterWhite', 'SteelGrayDark'), False)
    luz(b, -2.4, y0 + 2.4, 0.2, 'Flash', 8, 1.5, 0.5, 3.0)
    b.mg.tijolo(-3.1, y0 + h - 0.06, 0.06, -1.7, y0 + h, 0.34, 'Flash', sem='c')
    sala(b, -1.6, y0, 0.2, 6.6, 4.4, 3, 'Office')
    sala(b, 6.4, y0, 1.2, 5.4, 2.4, 3, 'Bedroom')
    caixa(b, 1.9, y0, 2.3, 180, 'militar')
    area_em(b, 2.0, y0, 0, 15.2, 2.9, 5.6)
    c = bloco('patio')
    mastro_antena(c, -9.0, 0, -4.0, 9.0, 2, seed=5)
    with c.frame(-8.0, 0.3, 6.6, 70, 84): trelica(c, -0.2, 0.2, -0.2, 0.2, 0, 7.0, 0.8, 0.03, 0.014, camada='d')
    prato_antena(c, -14.0, 0.5, 8.6, 200, -20, 0.9, camada='k')
    with externo(c):
        mer(c, 'gerador', 12.6, 0, -3.4, 100, 4, cor='JumpOrange')
        mer(c, 'torre_luz', 12.6, 0, 5.6, 220, 3, acesa=False)
        mer(c, 'container', -11.6, 0, -9.4, 60, 3, cor='AirlinerTeal', texto='NADIR')
        for i, (x, z) in enumerate(((5.0, 7.0), (6.0, 7.4), (4.6, 8.0))): mer(c, 'caixote', x, 0, z, i * 37, i + 3, s=0.8, texto='N' if i else 'NADIR')
        mer(c, 'barril', 11.0, 0, -5.2, 0, 3, cor='LabTeal')
        mer(c, 'barril', 10.4, 0, -6.0, 80, 5, cor='MechaYellow', deitado=True)
    rack_cilindros(c, 2.6, -8.2, 8, 8, 2, seed=9, vazios=0.5)
    for i, (x, z) in enumerate(((5.4, -8.0), (6.4, -6.8))):
        with c.frame(x, 0.18, z, i * 60 + 20): c.d.tube((0, 0, -0.75), (0, 0, 0.75), 0.17, None, 10, 'SteelGrayLight')
        cristais(c, x + 0.3, 0, z + 0.6, 0.5, 1.3, 6, seed=i + 30)
    for a, q in (((-16, 11), (-7, 14)), ((-7, 14), (-2.6, 14.6)), ((3.4, 14.6), (12, 13)), ((12, 13), (17, 6)), ((-16, 11), (-18, 0))): cerca_tela(c, a, q, 2.4)
    placa_mer(c, 'POSTO MERIDIANO 7', -1.8 - 1.4, 1.7, 14.9, 0, 2.4, 0.7, sub='COLETA E TRIAGEM DE LUME')
    for s in (-1, 1): c.d.tube((-3.2 + s, 0, 14.86), (-3.2 + s, 2.0, 14.86), 0.04, None, 5, 'MetalLight')
    caixa(c, -12.2, 0.15, -10.0, 60, 'militar')
    saque(c, 4.0, 0, -10.0, 0, 'Tools', 0.9)
    saque(c, 14.0, 0, 1.4, -90, 'Garage', 0.9)
    for x, z, s in ((15.0, -9.0, 3), (-17.0, -5.0, 4)): pedras(c, x, 0, z, 1.8, 6, 1.0, s, camada='k')
    arvore_cogumelo(c, 14.0, -0.2, 11.0, 5.6, 2.3, 31, alcance=8)
    posto(c, 3.0, 0, 9.4, 0, 'escavador', 16)
    posto(c, -8.0, 0, 1.0, 270, 'escavador', 16)
    c.marca('marca', 'LabWhite', 2, 0, 0, 0, 16, 0, 6)


@lugar('mina', 22, ('noite', (9, 1.75, 17), (-1, 4, -4), 18), ('claro', (22, 15, 22), (0, 3, -3), 22), ('dentro', (-2.4, 1.75, -7.4), (-1.8, 1.4, -15), 15), ('noite', (-6, 1.75, 12), (0, 3, -4), 18))
def mina(v=0):
    b = bloco('mina')
    boca_mina(b, -2.0, -6.0, 0, 11.0, 7 + v, 3.6, 3.3)
    for i, (x, z, rx, ry, rz) in enumerate(((-9.6, -11.0, 5.0, 7.4, 6.0), (6.4, -12.0, 5.6, 8.6, 6.4), (-2.0, -20.8, 7.0, 7.8, 3.3))): rochedo(b, x, -0.6, z, rx, ry, rz, i + 41 + v * 5)
    c = bloco('patio')
    with externo(c):
        mer_linha(c, 'trilho', [(-2.0, 0, -14.6), (-2.0, 0, 0.0), (0.6, 0, 5.0), (6.0, 0, 8.4), (13.0, 0, 9.4)], 3, bitola=0.7)
        for x, z, yaw, carga in ((-2.0, -2.4, 0, 'cristal'), (3.0, 6.7, 58, 'minerio'), (9.8, 9.0, 82, None)): mer(c, 'vagonete', x, 0.06, z, yaw, round(x) + 60, carga=carga, bitola=0.7, cor='Rust')
        mer(c, 'vagonete', 5.6, 0, 3.4, 30, 66, tombado=True, cor='Rust', bitola=0.7)
    c.k.tijolo(13.0, 0, 8.6, 13.6, 0.9, 10.2, 'WoodDark', sem='b')
    c.solido(13.0, 0, 8.6, 13.6, 0.9, 10.2)
    torre_poco(c, 9.6, -1.6, 0, 8.4)
    barracao_mina(c, -10.4, 5.4, 60)
    guindaste_madeira(c, 3.6, 0.6, 20)
    for i, (x, z, s) in enumerate(((5.0, 10.8, 3), (6.6, 11.6, 4), (4.2, 12.0, 5))): cristais(c, x, 0, z, 0.6, 1.2, 6, ('GeodePurple', 'LumeViolet') if i == 1 else ('LumeBlue', 'VeilBlue', 'LumeBlueDeep'), 'GeodePink' if i == 1 else 'LumeCyan', seed=s, alcance=7 if i == 0 else 0)
    for i, (x, z) in enumerate(((-6.0, -1.0), (-6.8, -0.2), (-5.8, 0.4))): barril(c, x, 0, z, i * 40, 0.95, camada='d', deitado=i == 2)
    lenha(c, -13.6, 0, -1.2, 80, 2.4, 1.1, 0.5, 4)
    for x, z in ((0.6, -4.4), (-4.8, 8.4), (8.2, 5.4)): poste_lume(c, x, 0, z, 90, 2.9, 10, 1.8)
    caixa(c, 7.0, 0, -4.4, 30, 'mina')
    saque(c, -7.6, 0, 1.2, 0, 'Tools', 0.9)
    posto(c, 1.4, 0, 2.6, 0, 'escavador', 18)
    posto(c, 10.8, 0, 5.8, 0, 'escavador', 18)
    posto(c, -2.4, 0.02, -9.0, 0, 'escavador', 12)
    entulho(c, 12.0, 0, -8.0, 2.4, 22, 0.9, 8, ('CavernRock', 'CavernRockDark', 'SlateDark'))
    b.marca('marca', 'CavernRockDark', -2, 0, -12, 0, 16, 1, 12)


def torre_poco(b, x, z, yaw=0, h=8.0):
    with b.frame(x, 0, z, yaw):
        for s in (-1, 1):
            for d in (-1, 1):
                b.k.tube((s * 1.9, -0.2, d * 1.7), (s * 0.7, h, d * 0.6), 0.16, None, 4, 'WoodDark', (True, True), False, twist=math.pi / 4)
                b.casco([(s * 1.9 + e, y, d * 1.7 + f) for e in (-0.16, 0.16) for f in (-0.16, 0.16) for y in (0, 2.4)])
        for q in (0.3, 0.6):
            w, dd = 1.9 - 1.2 * q, 1.7 - 1.1 * q
            for s in (-1, 1):
                tubo(b, (-w, h * q, s * dd), (w, h * q, s * dd), 0.09, 'WoodLight')
                tubo(b, (s * w, h * q, -dd), (s * w, h * q, dd), 0.09, 'WoodLight')
        for s in (-1, 1): tubo(b, (-1.9 * s, 0.2, 1.7), (1.3 * s, h * 0.5, 1.2), 0.07, 'WoodLight', 'd')
        b.k.tijolo(-1.0, h, -0.9, 1.0, h + 0.2, 0.9, 'WoodDark')
        roda(b, 0, h + 0.75, 0, 0.75, 8, 'WoodDark', 'MetalDark', 'd')
        for s in (-1, 1): b.k.tijolo(s * 0.28 - 0.06, h + 0.2, -0.1, s * 0.28 + 0.06, h + 0.85, 0.1, 'WoodDark')
        n = 8
        anel = lambda q, y: [(math.sin(math.tau * i / n) * q, y, math.cos(math.tau * i / n) * q) for i in range(n)]
        b.k.rings([anel(1.5, -0.1), anel(1.45, 0.75), anel(1.1, 0.75), anel(1.05, -0.05)], 'CastleStoneDark', (False, False))
        b.k.pol(anel(1.08, 0.0), 'Black')
        b.casco(anel(1.5, 0) + anel(1.45, 0.75))
        b.d.tube((0, h + 0.1, 0.72), (0, 1.02, 0.0), 0.03, None, 4, 'Rope', (False, False))
        b.k.tube((0, 1.0, 0), (0, 1.55, 0), 0.42, 0.5, 9, 'PlankDark', (True, False))
        telhado(b, -1.4, 1.4, -1.3, 1.3, h + 1.7, 1.2, 'x', telhas['telha_madeira'], 0.3, ponta=False, seed=6)
        for s in (-1, 1):
            for d in (-1, 1): tubo(b, (s * 0.9, h + 0.15, d * 0.8), (s * 0.9, h + 1.95, d * 0.8), 0.07, 'WoodDark')
    b.marca('tronco', '', x, 0, z, 0, 2.2)


def barracao_mina(b, x, z, yaw=0):
    with b.frame(x, 0, z, yaw):
        cx = (-2.6, 2.6, -2.0, 2.0)
        e = estilo('tabua', tinta=0.55)
        laje(b, *cx, 0.12, 0.3, 'PlankDark', piso='tabua', sem_teto=True)
        paredes(b, ret(*cx), 0.12, 2.5, 0.14, [furo(0.6, 2.0, 1.3, 0.12, 2.25, 'vao'), furo(-1.5, 2.0, 0.9, 1.0, 1.9, 'vao'), furo(-2.6, 0, 0.9, 1.0, 1.9, 'vao')], fora=e, dentro=e, seed=7, tampa=False)
        veste(b, cx, 0.12, 0.14, [V('f', 0.6, 1.3, 0, 2.13, 'porta', degrau=0.12, luz_=-1), V('f', -1.5, 0.9, 0.88, 1.78), V('e', 0, 0.9, 0.88, 1.78)], seed=3)
        cobertura(b, cx, 2.6, 1.7, 'x', 'telha_madeira', 0.45, 0.14, e, seed=8, dentro=e, trancas=False)
        cama_palha(b, -1.7, 0.12, -1.1, 90)
        prateleira(b, 0.8, 1.2, -1.9, 0, 1.8, 2, 'potes', 5)
        mesa_longa(b, 1.6, 0.12, -0.9, 0, 1.4, 0.7, False, 4)
        lanterna_dentro(b, 0, 2.25, 0, alcance=6, forca=1.5, haste=2.12)
        sala(b, 0, 0.12, 0, 4.2, 3.0, 3, 'Tools')
        caixa(b, 2.0, 0.13, 1.1, -90, 'mina')


def guindaste_madeira(b, x, z, yaw=0, h=4.6, carga=True):
    with b.frame(x, 0, z, yaw):
        b.k.tijolo(-0.9, -0.1, -0.9, 0.9, 0.25, 0.9, 'WoodDark', sem='b')
        b.k.tube((0, 0, 0), (0, h, 0), 0.17, 0.13, 7, 'WoodDark')
        b.k.tube((0, h * 0.72, 0), (0, h + 1.3, 3.0), 0.11, 0.09, 6, 'WoodDark')
        b.d.tube((0, h * 0.3, 0), (0, h + 0.3, 1.7), 0.08, None, 5, 'WoodLight', (False, False))
        b.d.tube((0, h, -0.1), (0, h + 1.3, 3.0), 0.025, None, 4, 'Rope', (False, False))
        b.d.tube((0, h + 1.25, 3.0), (0, 1.9, 3.0), 0.025, None, 4, 'Rope', (False, False))
        b.solido(-0.25, 0, -0.25, 0.25, h, 0.25)
        manivela(b, 0, 0.25, -0.55, 0, 0.9)
        if carga:
            for s in (-1, 1): b.d.tube((s * 0.45, 1.35, 3.0), (0, 1.95, 3.0), 0.015, None, 3, 'Rope', (False, False))
            b.k.tijolo(-0.55, 0.6, 2.5, 0.55, 1.35, 3.5, 'PlankDark')
            cristais(b, 0, 1.3, 3.0, 0.35, 0.8, 5, seed=6, solido=False)
    b.marca('tronco', '', x, 0, z, 0, 0.9)


@lugar('moinho', 18, ('dia', (14, 1.75, 14), (2, 5, 0), 18), ('noite', (15, 2.0, -6), (5, 3.6, 0), 18), ('claro', (-18, 14, 18), (0, 4, 0), 22))
def moinho_agua(v=0):
    b = bloco('moinho')
    with b.frame(-2.0, 0, 0): casas['vila_moinho']['f'](b, 0)
    c = bloco('fora')
    y = 5.35
    xr, zr = 3.05, 0.4
    rochedo(c, 6.0, -0.8, -12.0, 6.2, 9.4, 5.0, 51)
    rochedo(c, 0.4, -0.8, -13.6, 4.0, 6.0, 3.6, 53)
    cristal_grande(c, (4.0, 4.6, -8.6), (4.6, 7.6, -7.4), 0.5, ('LumeBlue', 'LumeCyan', 'VeilBlue'), 'LumeWhite', 6, 4, False)
    queda_lume(c, (xr + 0.6, 7.2, -8.2), (xr + 0.1, y + 0.3, -7.0), 0.7, n=5)
    c.k.tijolo(xr - 0.45, y - 0.12, -8.0, xr + 0.45, y, zr - 0.6, 'WoodDark')
    for s in (-1, 1): c.k.tijolo(xr + s * 0.45 - 0.06, y, -8.0, xr + s * 0.45 + 0.06, y + 0.4, zr - 0.6, 'PlankDark')
    c.a.quad((xr - 0.39, y + 0.22, -8.0), (xr - 0.39, y + 0.22, zr - 0.6), (xr + 0.39, y + 0.22, zr - 0.6), (xr + 0.39, y + 0.22, -8.0), 'LumeCyan')
    c.solido(xr - 0.5, y - 0.12, -8.0, xr + 0.5, y + 0.35, zr - 0.6)
    for z in (-7.0, -4.2, -1.4):
        for s in (-1, 1): c.k.tube((xr + s * 0.8, -0.1, z), (xr + s * 0.36, y - 0.1, z), 0.1, None, 5, 'WoodDark', (False, False))
        c.d.tijolo(xr - 0.6, y - 0.3, z - 0.08, xr + 0.6, y - 0.12, z + 0.08, 'WoodDark')
    queda_lume(c, (xr, y + 0.24, zr - 0.6), (xr, 0.3, zr + 2.3), 0.72, n=6)
    canal(c, [(xr, zr + 1.6), (xr + 0.2, zr + 6.0), (xr + 2.3, zr + 9.4)], 1.0, 0.0)
    bacia(c, xr + 3.4, zr + 11.0, 2.2, 5, math.degrees(math.atan2(-1.1, -1.6)), 1.5)
    luz(c, xr + 3.0, 1.6, zr + 9.6, 'LumeCyan', 12, 2.0, 0.06, 0.8)
    luz(c, xr + 1.6, 4.0, -3.0, 'LumeCyan', 10, 1.8, 0.06, 0.8)
    carroca(c, -7.6, 0, 6.6, 120, 'sacos')
    for i, (x, z) in enumerate(((-5.4, 5.0), (-6.2, 4.4), (-5.2, 4.2))): saco(c, x, 0, z, i * 60, 1.0)
    horta(c, -9.4, -2.0, 3.6, 5.0, 0, 5)
    cerca_vara(c, [(-7.2, -4.8), (-7.2, 1.2), (-11.6, 1.2), (-11.6, -4.8), (-7.2, -4.8)], 0.8)
    arvore_cogumelo(c, -9.0, -0.2, 10.0, 6.6, 2.9, 33, alcance=9)
    arvore_cogumelo(c, 11.4, -0.2, 3.0, 5.0, 2.2, 35, 'FungusCapDark', 'FungusCap')
    poste_lume(c, -1.4, 0, 8.0, 180, 3.0, 10, 1.8)
    saque(c, 7.2, 0, -5.0, 0, 'Fishing', 0.9)
    caixa(c, 7.6, 0, -6.6, -30, 'vila')
    banco_rua(c, 0.4, 0, 9.4, 0, 1.8)
    c.marca('marca', 'CastleRoof', -2, 0, 0, 0, 9, 0, 9)


@lugar('eremita', 12, ('noite', (6.5, 1.75, 11), (0, 4.6, 0), 18), ('claro', (-13, 8, 12), (0, 4, 0), 22), ('dentro', (1.4, 1.8, 2.0), (-1.4, 1.3, -1.8), 13), ('dentro', (-1.8, 1.8, -1.6), (1.4, 1.3, 2.0), 13))
def eremita(v=0):
    b = bloco('casa')
    casa_cogumelo(b, v)
    c = bloco('quintal')
    horta(c, 6.2, 3.0, 3.0, 4.0, 10, 4 + v)
    cerca_vara(c, [(4.4, 0.4), (8.4, 0.0), (8.6, 5.8), (4.6, 6.0)], 0.75)
    lenha(c, -5.2, 0, -1.4, 70, 2.0, 1.0, 0.45, 6)
    poco(c, -6.4, 0, 4.4, 0.8, 'telha_madeira')
    for i, (x, z, h, s) in enumerate(((-7.4, -4.6, 4.6, 3), (7.0, -5.0, 6.4, 5), (-3.6, 8.6, 2.6, 7), (3.4, -7.6, 3.4, 9))): arvore_cogumelo(c, x, -0.2, z, h, h * 0.44, s + v, ('FungusCap', 'FungusCapDark')[i % 2], ('FungusCapDark', 'FungusCap')[i % 2], alcance=8 if i == 1 else 0)
    for i in range(6): cogumelos(c, math.sin(i * 1.1) * 7.6, 0, math.cos(i * 1.1) * 7.6, 0.5, 5, 0.4, i + 50)
    varal_roupa(c, (-4.4, 2.4, 6.0), (-7.0, 2.6, 0.6), 5)
    for x, z in ((-4.4, 6.0), (-7.0, 0.6)): c.d.tube((x, 0, z), (x, 2.7, z), 0.05, None, 5, 'WoodDark')
    varal_luzes(c, (0.2, 4.0, 3.9), (4.4, 2.8, 6.0), 0.4, 0.8, seed=5, s=0.9)
    c.d.tube((4.4, 0, 6.0), (4.4, 2.9, 6.0), 0.05, None, 5, 'WoodDark')
    banco_rua(c, 2.6, 0, 4.8, 15, 1.5)
    banqueta(c, -2.6, 0, 5.0)
    saque(c, 5.0, 0, 7.4, 0, 'Outdoor', 0.9)
    c.marca('tronco', '', 0, 0, 0, 0, 4)
    c.marca('marca', 'FungusCap', 0, 0, 0, 0, 9, 1, 9)


def portas_soltas(b, x, z, v=0):
    for i in range(3):
        with b.frame(x - 3.4 + i * 1.7 + (4.6 if v else 0), 0, z + 0.6 * (i % 2), -20 + i * 18):
            for s in (-1, 1): b.d.tijolo(s * 0.5 - 0.06, 0, -0.06, s * 0.5 + 0.06, 2.1, 0.06, ('WoodDark', 'PlankDark', 'RootDark')[i], sem='b')
            b.d.tijolo(-0.6, 2.1, -0.07, 0.6, 2.25, 0.07, ('WoodDark', 'PlankDark', 'RootDark')[i])
            with b.frame(-0.46, 0, 0, -30 - i * 25): b.d.tijolo(0, 0.02, -0.03, 0.9, 2.06, 0.03, ('CastleRoof', 'CastleBannerDark', 'PaintGreen')[i])
            b.solido(-0.56, 0, -0.07, -0.44, 2.2, 0.07)
            b.solido(0.44, 0, -0.07, 0.56, 2.2, 0.07)


def casa_cogumelo(b, v=0):
    n, r, h, t, y0 = 14, 3.5, 3.2, 0.42, 0.18
    eixo = poligono(0, 0, r - t / 2, n)
    fs = [dict(furo(0, 0, 1.35, y0, y0 + 2.75, 'arco'), ang=0)] + [dict(furo(0, 0, 0.9, y0 + 0.95, y0 + 1.9, 'janela_arco', vidro_dentro='DeepBlue', cor='WoodDark'), ang=a) for a in (77, 180, 283)]
    furos = []
    for f in fs:
        px, pz = ponto_em(0, 0, f['ang'], r - t / 2)
        furos.append(dict(f, x=px, z=pz, ornado=False))
    base = estilo('liso', base='FungusStem', tons=('MushroomCream', 'FungusStem', 'OldBone'), raros=('PlasterCream',), tinta=0.4, fiada=1.6, pedra=(0.4, 0.7), relevo=0.0, topo='FungusStem', vao='OldBone', moldura='WoodDark')
    paredes(b, eixo, -0.4, h + 0.6, t, furos, fora=base, dentro='interno_creme', seed=5 + v, tampa=False)
    laje_pol(b, poligono(0, 0, r - 0.1, n), y0, 0.4, 'PlankDark')
    pavimento(b, -3.0, 3.0, -3.0, 3.0, y0, 'tabua', dentro=lambda x, z: math.hypot(x, z) < r - 0.4)
    m = 18
    onda = lambda i, q: 1 + 0.05 * math.sin(i * 2.1 + v)
    anel = lambda q, y: [(math.sin(math.tau * i / m) * q * onda(i, q), y + 0.12 * math.sin(i * 1.7 + v) * (q > 3), math.cos(math.tau * i / m) * q * onda(i, q)) for i in range(m)]
    cor, esc = (('FungusCap', 'FungusCapDark'), ('CastleRoof', 'CastleRoofDark'))[v % 2]
    capa = [anel(5.7, h - 0.25), anel(5.9, h + 0.15), anel(5.4, h + 1.4), anel(4.2, h + 2.6), anel(2.5, h + 3.5), anel(0.9, h + 3.95), anel(0.05, h + 4.0)]
    b.k.rings(capa, lambda i, k: esc if (k * 5 + i * 7 + v) % 6 == 0 else cor, (False, False), True)
    b.casco([p for l in capa[1:4] for p in l[::2]])
    b.casco([p for l in capa[3:] for p in l[::2]])
    baixo = [anel(5.68, h - 0.24), anel(3.4, h + 0.05)]
    for i in range(m):
        q = [baixo[0][i], baixo[0][(i + 1) % m], baixo[1][(i + 1) % m], baixo[1][i]]
        b.k.quad(*q[::-1], 'MushroomCream' if i % 2 else 'OldBone')
    for i in range(m * 2):
        a = math.tau * i / (m * 2)
        p0, p1 = Vector((math.sin(a) * 3.5, h - 0.02, math.cos(a) * 3.5)), Vector((math.sin(a) * 5.4, h - 0.26, math.cos(a) * 5.4))
        lado = Vector((math.cos(a), 0, -math.sin(a))) * 0.07
        b.g.quad(p0 - lado, p1 - lado, p1 + lado, p0 + lado, 'FungusGlow')
        b.g.quad(p0 + lado, p1 + lado, p1 - lado, p0 - lado, 'FungusGlow')
    rng = random.Random(4 + v)
    for i in range(13):
        a, q = rng.random() * math.tau, rng.uniform(0.2, 0.86)
        y = h + 4.0 - 3.0 * q ** 2.2
        b.d.blob((math.sin(a) * q * 5.5, y, math.cos(a) * q * 5.5), (rng.uniform(0.3, 0.6), 0.16, rng.uniform(0.3, 0.6)), 'MushroomCream', 1, smooth=True)
    b.k.pol([(p[0], h + 0.06, p[2]) for p in anel(3.45, 0)][::-1], 'PlankDark')
    b.casco([(p[0], y, p[2]) for p in anel(3.4, 0)[::2] for y in (h + 0.06, h + 0.3)])
    with b.frame(0, 0, r):
        ombreiras_redondas(b)
        b.marca('folha', 'madeira', 0, y0 + 0.012, -t / 2 - 0.12, 0, 1.28, 2.1)
        batentes(b.d, 1.35, y0, y0 + 2.14, -t / 2 - 0.12, 1, 'WoodDark')
        topo_porta(b, dict(w=1.35, lo=y0, hi=y0 + 2.75, tipo='arco'), y0 + 2.13, -t / 2)
        lanterna(b, 1.15, 2.1, -0.24, 0, 'parede', alcance=8, forca=1.8)
        b.k.tijolo(-1.0, 0, -0.1, 1.0, y0, 0.7, 'CastleStoneLight', sem='bt')
        b.solido(-1.0, 0, -0.1, 1.0, y0, 0.7)
    chamine_casa(b, -2.2, -2.2, h + 1.6, h + 5.2, 0.8, 0.7, seed=6)
    lareira(b, -1.95, y0, -1.95, 45, 1.5, 2.6, 0.5, brasao=False, teto=2.9)
    quarto(b, 1.62, y0, -1.14, -60, 61, 'PaintGreen', 1.15)
    escrivaninha(b, 2.18, y0, 1.12, -110, 1.2, 9)
    estante_livros(b, -1.62, y0, 2.16, 143, 1.0, 2.1, seed=15)
    mesa_redonda(b, -0.5, y0, 0.5, 0.5, seed=62, bancos=1)
    pilha_livros(b, 1.45, y0, 2.25, 5, 5, True)
    ervas(b, (-1.6, 1.8), (1.9, 1.4), h - 0.3, 6, 5)
    for x, z in ((-1.6, 1.8), (1.9, 1.4)): b.m.tube((x, h - 0.3, z), (x, h + 0.08, z), 0.012, None, 3, 'Rope', (False, False))
    tapete(b, -0.9, 0.9, -0.9, 1.4, y0 + 0.012, 'GeodePurple', 'AgedGold')
    luz(b, 0.2, 2.3, 0.2, 'TorchGlow', 6.5, 1.6, 0.12)
    k = b.m
    for i in range(47):
        a = math.radians(118 + (i % 16) * 2.4)
        with b.frame(math.sin(a) * (r - t - 0.02), y0 + 1.0 + (i // 16) * 0.36, math.cos(a) * (r - t - 0.02), math.degrees(a) + 180, 0, 26 if i % 5 == 4 else 0): k.quad((-0.013, 0, 0.0), (0.013, 0, 0.0), (0.013, 0.26, 0.0), (-0.013, 0.26, 0.0), 'WoodDark')
    sala(b, 0, y0, 0.2, 4.2, 4.2, 4, 'Living')
    caixa(b, 0.3, y0, -2.5, 0, 'vila')
    saque(b, 2.2, y0 + 0.8, 1.2, -110, 'Office', 0.5, 1)
    area_em(b, 0, y0, 0, 6.4, 3.0, 6.4)


def topo_porta(b, f, y, z, sai=0.07, cor='PlankDark', aro='WoodDark'):
    curva = [(x, max(y, yy)) for x, yy in caminho_vao(f)[1:-1]]
    w = f['w'] / 2 + sai
    pts = [(-w, y)] + [(x * w / (f['w'] / 2), yy + sai * (yy > y + 0.01)) for x, yy in curva] + [(w, y)]
    limpo = [q for i, q in enumerate(pts) if i == 0 or math.dist(q, pts[i - 1]) > 0.01]
    frente, tras = z - 0.045, z - 0.004
    b.d.pol([(x, yy, frente) for x, yy in limpo], cor)
    b.d.pol([(x, yy, tras) for x, yy in limpo][::-1], cor)
    for (x0, y0), (x1, y1) in zip(limpo, limpo[1:] + limpo[:1]): b.d.quad((x0, y0, tras), (x1, y1, tras), (x1, y1, frente), (x0, y0, frente), aro)
    b.d.tijolo(-w, y - 0.06, frente - 0.012, w, y + 0.02, tras, aro)


def ombreiras_redondas(b):
    f = dict(w=1.35, lo=0.18, hi=2.93, tipo='arco')
    aro_faixa(b.d, caminho_vao(f), 0.0, 0.2, 0.1, 'WoodDark')


@lugar('capela', 15, ('noite', (8.5, 1.75, 14), (0, 4, 0), 18), ('claro', (-15, 9, 14), (0, 3.5, -1), 22), ('dentro', (0, 1.95, 3.4), (0, 2.0, -6), 14), ('dentro', (0.4, 2.0, -5.4), (0, 2.2, 4), 14))
def capela_candeias(v=0):
    b = bloco('capela')
    y0, x, z0, z1, t = 0.3, 3.4, -6.4, 4.4, 0.65
    pol = [(-x, z1), (x, z1), (x, z0), (1.8, z0 - 1.9), (-1.8, z0 - 1.9), (-x, z0)]
    vit = dict(cores=('TorchGlow', 'LumeCyan', 'LumeBlue', 'Flash'))
    fs = [furo(0, z1, 1.6, y0, y0 + 2.9, 'portal')] + [furo(s * x, z, 1.0, 1.7, 3.9, 'vitral', **vit) for s in (-1, 1) for z in (1.6, -1.8, -5.0)] + [furo(0, z0 - 1.9, 1.3, 1.6, 3.9, 'vitral', **vit)]
    quebrada = v == 1
    paredes(b, pol, y0, 4.8, t, fs, fora='castelo', dentro='aparelho', cunhal=0.6, musgo=1.6, seed=271 + v, ruinas={1: [(0, 4.8), (0.4, 4.8), (0.62, 2.6), (0.85, 3.4), (1, 4.8)]} if quebrada else {}, tampa=quebrada)
    fita(b, pol, -0.5, 1.1, 0.2, 'CastleStoneDark', desl=t / 2)
    fita(b, pol, 4.95, 0.22, 0.14, 'CastleStoneLight', True, 'k', desl=t / 2) if not quebrada else None
    laje_pol(b, pol, y0, 0.5, 'CastleStoneDark')
    pavimento(b, -x + 0.3, x - 0.3, z0, z1 - 0.3, y0, 'lajota', seed=5)
    for s in (-1, 1):
        for z in (3.2, 0.0, -3.4, -6.2): contraforte(b, s * (x + t / 2), z, s * 90, -0.4, 4.3, 0.7, 0.9, 2, seed=round(z) + 20)
    telhado(b, -x, x, z0, z1, 5.08, 4.6, 'z', telhas['ardosia'], 0.5, 'castelo', 0.6, falhas=[(1, -1.6, 3.0, 1.4, 4.6)] if quebrada else (), seed=6, ponta=False, dentro='aparelho', caibros=0)
    cumeeira(b, -x, x, z0, z1, 9.68, 'z', 0.5, (True, True), 'CastleRoof')
    with interno(b): tesouras(b, -x, x, z0, z1, 5.08, 4.6, 'z', 2.7)
    aps = [(x + 0.5, z0), (2.1, z0 - 2.5), (-2.1, z0 - 2.5), (-x - 0.5, z0)]
    for i in range(3): agua(b, (aps[i][0], 5.1, aps[i][1]), (aps[i + 1][0], 5.1, aps[i + 1][1]), (0, 8.4, z0 - 0.2), (0, 8.4, z0 - 0.2), telhas['ardosia'], 0.13, 'forro', True, 6 + i)
    with b.frame(0, 9.4, z1 - 0.4):
        for s in (-1, 1): b.k.tijolo(s * 0.75 - 0.24, -0.6, -0.4, s * 0.75 + 0.24, 2.4, 0.4, 'CastleStone', sem='b')
        b.k.tijolo(-1.1, 2.4, -0.5, 1.1, 2.7, 0.5, 'CastleStoneLight')
        b.solido(-1.1, -0.6, -0.5, 1.1, 2.7, 0.5)
        telhado(b, -1.1, 1.1, -0.55, 0.55, 2.7, 1.0, 'x', telhas['ardosia'], 0.2, ponta=False, seed=9)
        sino(b, 0, 0.7, 0, 0.42, travessa=1.2)
    folhas_portao(b, 0, y0, z1 - 0.2, 0, 1.6, 2.5, -78)
    for s in (-1, 1): tocha(b, s * 1.35, 2.3, z1 + t / 2 + 0.02, 0, 10, seed=s + 7)
    escada_ate(b, 0, z1 + t / 2 + 0.05, 180, 0, y0, 2.4)
    c = bloco('nave')
    rng = random.Random(15 + v)
    tapete(c, -0.7, 0.7, -5.4, 3.6, y0 + 0.014, 'CastleBannerDark', 'AgedGold', rasgos=2 * v)
    for s in (-1, 1):
        for z in (2.6, 1.2, -0.2, -1.6): banco_capela(c, s * 1.95, y0, z, 0, 2.0, quebrado=v == 1 and s < 0 and z < 0)
    altar_lume(c, 0, y0, -6.6, 0, 2.0, cristal=v == 0)
    luz(c, 0, y0 + 2.4, -5.6, 'TorchGlow', 9, 2.4, 0.16, 1.3)
    luz(c, 0, y0 + 2.8, 1.0, 'TorchGlow', 9, 1.9, 0.14, 1.1)
    for i in range(46):
        a = rng.random()
        px = rng.choice((-1, 1)) * rng.uniform(1.4, 3.0) if a < 0.7 else rng.uniform(-2.6, 2.6)
        pz = rng.uniform(-6.6, -3.0) if a < 0.7 else rng.uniform(-7.6, -7.2)
        if math.hypot(px - 2.4, pz + 5.8) < 0.85 or quebrada and math.hypot(px + 1.9, pz + 3.05) < 1.0: continue
        vela_solta(c, px, y0, pz, rng.uniform(0.08, 0.55), rng.uniform(0.035, 0.075), 'm', 'mg', rng.random() < (0.9 if v == 0 else 0.4))
    for s in (-1, 1): castical(c, s * 1.5, y0, -5.4, 5, 1.0, True)
    if quebrada:
        cristais(c, -1.9, y0, -3.05, 0.5, 2.6, 10, ('LumeBlue', 'LumeCyan', 'VeilBlue'), 'LumeWhite', seed=16, alcance=9, abre=16)
        entulho(b, 2.6, y0, -2.0, 1.5, 16, 0.7, 7)
        rampa_entulho(b, 6.4, -1.8, -90, 0, 2.2, 2.4, 3.0, 8)
        viga_caida(c, (0.9, y0 + 0.1, -3.6), (2.94, y0 + 4.0, -0.3), 0.24)
    caixa(c, 2.4, y0, -5.8, -40, 'castelo')
    sala(c, 0, y0, -1.4, 5.4, 7.4, 3, 'Church')
    area_em(c, 0, y0, -1.6, 6.4, 5.0, 10.6)
    e = bloco('adro')
    for i, (px, pz, yaw) in enumerate(((-7.0, 1.0, 5), (-7.4, -2.6, -4), (-9.4, -0.6, 8), (7.2, 0.4, -6), (8.8, 3.0, 4))): lapide(e, px, 0, pz, yaw, i + v)
    parapeito(e, [(-11, 7.0), (-2.4, 8.6)], 0, 0.8, 0.36, pilares=3.4)
    parapeito(e, [(2.4, 8.6), (11, 7.0)], 0, 0.8, 0.36, pilares=3.4)
    for s in (-1, 1): poste_lume(e, s * 2.9, 0, 9.2, 0 if s > 0 else 180, 3.0, 10, 1.8)
    arvore_cogumelo(e, 9.4, -0.2, -5.0, 6.6, 2.9, 37 + v, 'FungusCapDark', 'FungusCap', 'LumeViolet', 9)
    arvore_cogumelo(e, -9.0, -0.2, -7.0, 4.6, 2.1, 38 + v)
    saque(e, -5.6, 0, -6.6, 0, 'Outdoor', 0.8)
    b.marca('marca', 'CastleRoof', 0, 0, -1.6, 0, 7, 0, 12)
    b.marca('tronco', '', 0, 0, -1, 0, 4)


@lugar('escavadores', 16, ('noite', (10, 1.75, 12), (-1, 2.4, -1), 18), ('claro', (-16, 11, 14), (0, 1.5, 0), 22))
def escavadores(v=0):
    b = bloco('acampamento')
    b.marca('fogo', '', 0, 0, 1.0)
    for i in range(3):
        a = math.radians(40 + i * 115)
        with b.frame(math.sin(a) * 2.0, 0, 1.0 + math.cos(a) * 2.0, math.degrees(a) + 90): b.d.tube((-0.8, 0.22, 0), (0.8, 0.22, 0), 0.22, 0.2, 8, 'BarkDark')
    if v == 0:
        tenda_pano(b, -5.0, -2.6, 50, 'ClothKhaki', 3)
        tenda_pano(b, 4.6, -4.2, -40, 'ClothOlive', 5)
        tenda_pano(b, -4.6, 5.0, 130, 'Tarp', 7)
        buraco_escavado(b, 6.2, 4.2, 5)
        guindaste_madeira(b, 6.2 - 2.4, 4.2 - 1.7, 55, 3.8, False)
        carroca(b, -8.4, 0, 1.6, 20, 'barris')
    elif v == 1:
        peca_da_sonda(b, 4.4, -4.6, 4)
        tenda_pano(b, -4.8, -3.0, 60, 'JumpOrange', 11)
        tenda_pano(b, -5.4, 3.4, 110, 'ClothOlive', 12)
        mesa_campo(b, -1.4, 0, -4.4, 10, 1.9, 0.75, 0.76, ('radio', 'papeis', 'cafe'), 7)
        refletor(b, 0.8, 0, -6.0, 60, 2.1, alcance=13, forca=2.0)
        with externo(b): mer(b, 'gerador', -8.2, 0, 0.2, 90, 5, cor='MechaYellow', ligado=True)
        caixa_mer(b, 1.4, 0, 5.4, 30)
        caixa_mer(b, 2.3, 0, 5.8, 80, 0.7, 0.45, 0.5, 'LabTeal')
        posto(b, 1.0, 0, -3.0, 0, 'escavador', 16)
        posto(b, -3.0, 0, 6.6, 0, 'escavador', 16)
    else:
        tenda_pano(b, 4.8, -2.4, -60, 'CastleBannerDark', 21)
        tenda_pano(b, 4.0, 5.6, -130, 'ClothKhaki', 22)
        rochedo(b, -6.4, -0.5, -4.6, 3.4, 4.6, 3.0, 61)
        toldo_encosto(b, -4.4, -1.8, 60)
        lenha(b, -2.2, 0, -4.4, 30, 1.8, 0.9, 0.45, 8)
        ossada_gigante(b, -6.0, 5.6, 30)
        varal_roupa(b, (3.4, 2.2, -5.2), (-1.4, 2.2, -6.2), 8)
        for x, z in ((3.4, -5.2), (-1.4, -6.2)): b.d.tube((x, 0, z), (x, 2.3, z), 0.05, None, 5, 'WoodDark')
        posto(b, 1.6, 0, -2.2, 0, 'escavador', 16)
        posto(b, -1.6, 0, 6.0, 180, 'escavador', 16)
    for i, (x, z) in enumerate(((2.2, 2.6), (-2.4, 2.8), (2.6, -1.0))): caixote(b, x, 0, z, 20 + i * 47, 0.7, coisa=('FungusCap', 'GeodePurple', 'HollowSteel')[i], aberto=i < 2) if v != 1 or i else None
    for i, (x, z) in enumerate(((7.4, -0.6), (8.0, 0.2))): barril(b, x, 0, z, i * 50, 0.95, camada='d')
    for x, z, s in ((9.6, -7.0, 3), (-10.4, -7.4, 4), (-9.6, 8.4, 5)): pedras(b, x, 0, z, 1.6, 5, 0.9, s + v, camada='k')
    cristais(b, 9.4, 0, 7.4, 0.8, 2.2, 7, seed=9 + v, alcance=8)
    arvore_cogumelo(b, -8.8 if v != 2 else 9.8, -0.2, -6.4 if v != 2 else -5.4, 5.6, 2.4, 41 + v, alcance=0)
    caixa(b, -1.6, 0, -2.2, 30, 'mina')
    saque(b, 3.0, 0, 0.8, 0, 'Camp', 0.9)
    saque(b, -3.2, 0, 0.6, 90, 'Camp', 0.9)
    saque(b, 6.6, 0, -2.0, 0, 'Tools', 0.9)


def tenda_pano(b, x, z, yaw=0, cor='ClothKhaki', seed=1, w=2.6, d=3.2, h=2.1):
    rng = random.Random(seed)
    esc = {'ClothKhaki': 'KhakiDark', 'ClothOlive': 'OliveDark', 'Tarp': 'DeepBlue', 'JumpOrange': 'SandstoneDark', 'CastleBannerDark': 'TimberRedDark'}.get(cor, tom(cor))
    with b.frame(x, 0, z, yaw):
        n = 4
        for s in (-1, 1):
            for i in range(n):
                z0, z1 = -d / 2 + d * i / n, -d / 2 + d * (i + 1) / n
                cai = lambda zz: h - 0.12 * math.sin(math.pi * (zz + d / 2) / d)
                p = [(s * w / 2, 0.02, z0), (s * w / 2, 0.02, z1), (s * 0.02, cai(z1), z1), (s * 0.02, cai(z0), z0)]
                m = [(s * w * 0.27, h * 0.44, z0), (s * w * 0.27, h * 0.44, z1)]
                for q in ((p[0], p[1], m[1], m[0]), (m[0], m[1], p[2], p[3])):
                    b.k.quad(*(q if s < 0 else q[::-1]), cor if i % 2 else esc)
                    avesso = [(px - s * 0.025, max(0.02, py - 0.01), pz) for px, py, pz in q]
                    b.k.quad(*(avesso[::-1] if s < 0 else avesso), esc)
            b.casco([(s * w / 2, 0, zz) for zz in (-d / 2, d / 2)] + [(s * w / 2 - s * 0.06, 0, zz) for zz in (-d / 2, d / 2)] + [(0.0, h, zz) for zz in (-d / 2, d / 2)])
        f = [(-w / 2, 0.02, -d / 2), (0, h, -d / 2), (w / 2, 0.02, -d / 2)]
        b.k.pol(f, esc)
        b.k.pol([(px, py, pz + 0.02) for px, py, pz in f[::-1]], esc)
        b.casco([(px, py, -d / 2 + e) for px, py, _ in f for e in (0, 0.05)])
        for zz in (-d / 2, d / 2): b.d.tube((0, 0, zz), (0, h + 0.1, zz), 0.035, None, 5, 'WoodDark')
        for s in (-1, 1):
            for zz in (-d / 2, d / 2): b.d.tube((0, h, zz), (s * 0.7, 0.03, zz * 1.8), 0.01, None, 3, 'Rope', (False, False))
        with b.frame(-0.5, 0.0, -0.3): b.m.box((0, 0.07, 0), (0.75, 0.14, 1.9), ('ClothBrown', 'ClothNavy', 'PaintGreen')[seed % 3], bevel=0.05)
        b.m.box((-0.5, 0.17, -1.05), (0.5, 0.1, 0.3), 'Canvas', bevel=0.03)
        saco(b, 0.6, 0, -0.9, rng.uniform(0, 90), 0.8)
        if seed % 2: lanterna_dentro(b, 0, h - 0.75, 0.2, alcance=5, forca=1.2, haste=0.22)
        saque(b, 0.5, 0.02, 0.4, 0, 'Camp', 0.7)


def buraco_escavado(b, x, z, seed=1, r=2.2):
    rng = random.Random(seed)
    n = 18
    anel = lambda q, y, j=0.0, h=0.0: [(x + math.sin(math.tau * i / n) * q * rng.uniform(1 - j, 1 + j), y + rng.uniform(-h, h), z + math.cos(math.tau * i / n) * q * rng.uniform(1 - j, 1 + j)) for i in range(n)]
    b.k.rings([anel(r * 1.8, -0.15, 0.1), anel(r * 1.5, 0.22, 0.12, 0.08), anel(r * 1.2, 0.48, 0.09, 0.1), anel(r, 0.34, 0.05, 0.04), anel(r * 0.84, 0.03, 0.03)], lambda i, k: ('Soil', 'Mud', 'Dirt', 'Mud', 'Soil')[min(i, 4)], (False, False))
    b.k.pol(anel(r * 0.85, 0.035), 'Black')
    b.g.pol(anel(r * 0.34, 0.045), 'LumeBlueDeep')
    b.casco([p for p in anel(r * 1.8, -0.15)] + [p for p in anel(r * 1.2, 0.42)])
    entulho(b, x - r * 1.75, 0, z - r * 0.8, r * 0.75, 12, 0.55, seed + 7, cores=('Mud', 'Soil', 'Dirt', 'CavernRock'), po='Soil')
    pedras(b, x + r * 1.3, 0, z - r * 1.2, r * 0.6, 5, 0.32, seed + 11)
    pedras(b, x + r * 0.4, 0, z + r * 1.75, r * 0.5, 4, 0.28, seed + 13)
    with b.frame(x + r * 0.55, 0.0, z + r * 0.25, 120, -34):
        for s in (-1, 1): b.d.tube((s * 0.22, 0.0, 0), (s * 0.22, 2.0, 0), 0.03, None, 4, 'WoodDark')
        for i in range(7): b.d.tube((-0.22, 0.2 + i * 0.27, 0), (0.22, 0.2 + i * 0.27, 0), 0.02, None, 4, 'PlankDark', (False, False))
    cristais(b, x + 0.6, 0.0, z - 0.4, 0.4, 0.9, 5, seed=seed, solido=False, alcance=6)
    for i in range(3): haste_pa(b, x - r * 1.5 + i * 0.4, 0.3, z + r * 1.1, i * 30)


def haste_pa(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw, 14):
        b.d.tube((0, 0, 0), (0, 1.3, 0), 0.025, None, 5, 'WoodLight')
        b.d.tijolo(-0.12, -0.3, -0.015, 0.12, 0.05, 0.015, 'HollowSteel')


def peca_da_sonda(b, x, z, seed=1):
    with b.frame(x, -1.0, z, 30, 12, 6):
        b.k.tube((0, 0, 0), (0, 9.6, 0), 0.85, None, 12, 'SteelGrayDark', (True, False), smooth=False)
        for y in (2.0, 5.2, 8.4):
            b.k.tube((0, y, 0), (0, y + 0.5, 0), 1.08, None, 12, 'JumpOrange', smooth=False)
            for i in range(6): b.d.blob((math.cos(i * math.pi / 3) * 1.1, y + 0.25, math.sin(i * math.pi / 3) * 1.1), 0.09, 'MetalLight', 0)
        b.k.tube((0, 9.55, 0), (0, 8.6, 0), 0.7, 0.68, 12, 'Black', (False, True))
        for i in range(8):
            a = math.tau * i / 8
            b.d.tube((math.cos(a) * 0.8, 9.5, math.sin(a) * 0.8), (math.cos(a) * 1.0, 10.1 + (i % 3) * 0.25, math.sin(a) * 1.0), 0.09, 0.03, 4, 'Rust')
        escrita(b, 'P2', 0, 6.9, 0.87, 0, 0.7, 'EyeWhite')
        b.casco([(math.cos(math.tau * i / 8) * 0.95, y, math.sin(math.tau * i / 8) * 0.95) for i in range(8) for y in (0, 9.6)])
    entulho(b, x + 0.6, 0, z + 0.4, 2.2, 18, 0.8, seed, ('CavernRock', 'CavernRockDark', 'SlateDark'), False)
    fita_zebrada(b, (x - 2.6, 0, z + 2.8), (x + 2.6, 0, z + 2.8))
    b.marca('tronco', '', x, 0, z, 0, 1.4)


def toldo_encosto(b, x, z, yaw=0):
    with b.frame(x, 0, z, yaw):
        q = [(-1.8, 2.5, -1.2), (1.8, 2.5, -1.2), (1.9, 1.7, 1.5), (-1.9, 1.7, 1.5)]
        b.k.quad(*q[::-1], 'Tarp')
        b.k.quad(*q, 'DeepBlue')
        for s in (-1, 1): b.d.tube((s * 1.8, 0, 1.5), (s * 1.85, 1.75, 1.5), 0.045, None, 5, 'WoodDark')
        cama_palha(b, -0.6, 0, 0, 0)
        caixote(b, 1.2, 0, -0.2, 20, 0.6)
        luz(b, 0.2, 1.4, 0.6, 'TorchGlow', 5, 1.1, 0.12)
        b.mg.blob((0.2, 1.5, 0.4), 0.09, 'TorchGlow', 0)


def ossada_gigante(b, x, z, yaw=0, s=1.0):
    with b.frame(x, 0, z, yaw, 0, 0, s):
        for i in range(6):
            zz = -3.0 + i * 1.15
            h = 2.6 - abs(i - 2) * 0.35
            for lado in (-1, 1): b.k.path([(lado * 0.3, h * 0.92, zz), (lado * 1.3, h * 0.86, zz + 0.1), (lado * 1.8, h * 0.45, zz + 0.2), (lado * 1.5, -0.15, zz + 0.25)], (0.13, 0.12, 0.1, 0.06), 6, 'OldBone', smooth=True)
            b.k.blob((0, h * 0.95, zz), (0.28, 0.24, 0.42), 'OldBone', 0)
        b.k.path([(0, (2.6 - abs(i - 2) * 0.35) * 0.95, -3.0 + i * 1.15) for i in range(6)] + [(0, 1.35, 3.8)], 0.11, 6, 'OldBone', smooth=True)
        b.k.blob((0, 1.3, 4.6), (0.9, 0.75, 1.3), 'OldBone', 1, 0.08, 4, True)
        for lado in (-1, 1):
            b.k.blob((lado * 0.45, 1.5, 5.3), (0.2, 0.2, 0.2), 'Black', 0)
            b.k.path([(lado * 0.5, 1.7, 4.4), (lado * 1.3, 2.3, 4.2), (lado * 1.7, 3.2, 4.9)], (0.2, 0.14, 0.03), 6, 'OldBone')
        b.casco([(lx, y, zz) for lx in (-0.8, 0.8) for y in (0.5, 2.0) for zz in (3.5, 5.8)])


@lugar('caravana', 14, ('dia', (9, 1.75, 11), (-1, 1.6, -1), 18), ('claro', (-14, 9, 13), (0, 1, 0), 22))
def caravana(v=0):
    b = bloco('caravana')
    rng = random.Random(6)
    for i, (x, z, yaw, tomba) in enumerate(((-6.4, 3.6, 62, False), (-0.6, 0.6, 58, False), (5.4, -2.6, 66, True))):
        with b.frame(x, 0, z, yaw):
            with b.frame(0, 0.1 if tomba else 0, 0, 0, 0, 26 if tomba else 0): carroca(b, 0, 0, 0, 0, 'vazia', tomba)
            for j in range(7):
                px, pz = (rng.uniform(-0.5, 0.5), rng.uniform(-1.0, 0.8)) if not tomba else (rng.uniform(-2.6, -0.9), rng.uniform(-1.6, 1.4))
                with b.frame(0, 0.0 if tomba else 0.72, 0, 0, 0 if tomba else 7): cristais(b, px, 0.02 if not tomba else 0.0, pz, 0.24, rng.uniform(0.5, 0.95), 4, ('CavernRockLight', 'SlateRock', 'CastleRoof'), 'CavernRockLight', seed=i * 9 + j, solido=False, brilho=0.0)
            ossada_boi(b, 0.0, 3.6, i)
    for i, (x, z, yaw) in enumerate(((-3.6, 4.6, 40), (2.8, 2.4, 130), (7.6, 0.6, 210), (-8.4, 0.4, 300))): armadura(b, x, 0, z, yaw, 1.0, ('espada', 'lanca', 'escudo', 'machado')[i], ('CastleBanner', 'ClothNavy')[i % 2], False, False, i, True)
    with b.frame(1.6, 0, -4.4, 20, 0, 12): mastro(b, 0, 0, 0, 4.4, 0, 'CastleBannerDark', False)
    b.g.blob((-0.4, 1.35, 0.4), (0.12, 0.2, 0.12), 'LumeCyan', 0)
    luz(b, -0.4, 1.9, 0.8, 'LumeCyan', 7, 1.4, 0.2, 0.6)
    bau(b, 7.0, 0, -4.4, 200, 1.1, 40, True)
    caixa(b, -0.4, 0, -3.0, 20, 'nobre')
    caixa(b, -8.4, 0, 5.4, 130, 'castelo')
    saque(b, 4.0, 0, 0.6, 0, 'Armory', 0.9)
    saque(b, -4.6, 0, 1.4, 0, 'General', 0.9)
    sensor(b, 3.4, 0, 5.4, 215)
    fita_zebrada(b, (1.2, 0, 6.0), (5.8, 0, 5.2))
    poste_lume(b, -3.4, 0, -4.8, 40, 2.8, 9, 1.6)
    for x, z, s in ((9.4, 5.4, 3), (-10.4, -4.4, 4)): pedras(b, x, 0, z, 1.5, 5, 0.9, s, camada='k')
    arvore_cogumelo(b, -8.0, -0.2, -6.4, 6.0, 2.6, 51, 'FungusCapDark', 'FungusCap', 'LumeViolet', 9)
    posto(b, 0.4, 0, 4.0, 0, 'armadura_oca', 14)
    posto(b, 6.8, 0, 3.0, 60, 'lanceiro_oco', 14)


def ossada_boi(b, x, z, seed=1):
    rng = random.Random(seed)
    with b.frame(x, 0, z, rng.uniform(-14, 14)):
        for i in range(5):
            for s in (-1, 1): b.d.path([(0.0, 0.62, i * 0.26 - 0.6), (s * 0.34, 0.5, i * 0.26 - 0.58), (s * 0.4, 0.03, i * 0.26 - 0.55)], (0.035, 0.03, 0.02), 4, 'OldBone', smooth=False)
        b.d.tube((0, 0.63, -0.9), (0, 0.66, 0.9), 0.05, None, 5, 'OldBone')
        b.d.tube((0, 0.65, 0.86), (0, 0.46, 1.16), 0.05, None, 5, 'OldBone')
        b.d.blob((0, 0.42, 1.35), (0.16, 0.15, 0.3), 'OldBone', 0)
        for s in (-1, 1): b.d.path([(s * 0.1, 0.52, 1.2), (s * 0.42, 0.62, 1.2), (s * 0.5, 0.9, 1.28)], (0.05, 0.035, 0.008), 5, 'OldBone', smooth=False)


@lugar('covil_morcegos', 20, ('noite', (0, 1.75, 17), (0, 5, -2), 17), ('claro', (-20, 14, 16), (0, 3, 0), 22))
def covil_morcegos(v=0):
    b = bloco('covil')
    for i, (x, z, rx, ry, rz) in enumerate(((-9.4, -2.0, 4.4, 9.6, 5.0), (9.6, -3.0, 4.6, 10.4, 5.2), (0.0, -11.0, 8.0, 8.6, 4.4))): rochedo(b, x, -0.6, z, rx, ry, rz, i + 71)
    for i, (x, y, z, rx, ry, rz) in enumerate(((-5.4, 7.0, -3.4, 4.6, 3.0, 4.6), (0.2, 7.8, -4.4, 5.0, 3.0, 5.4), (5.6, 7.4, -3.6, 4.6, 3.0, 4.8), (0.0, 6.6, -8.6, 6.0, 3.6, 4.0))): rochedo(b, x, y, z, rx, ry, rz, i + 81)
    arvore = arvore_de(b)
    for i, (x, z) in enumerate(((-4.6, -2.4), (-1.6, -3.6), (1.8, -2.4), (4.8, -4.2), (0.4, -6.6))): goteiras(b, arvore, x, z, 1.6, 6, 1.9, i + 5, 'CavernRock', 'LumeBlueDeep', 3.0)
    for i in range(12):
        a = i * 2.4
        x, z = math.sin(a) * 3.6, -3.8 + math.cos(a) * 2.6
        y = teto_em(arvore, x, z)
        if y is not None and y < 9.0: poleiro_morcego(b, x, y - 0.04, z, i)
    ossos(b, -1.6, 0, -3.4, 1.8, 22, 4, 4)
    ossos(b, 3.0, 0, -5.4, 1.4, 14, 6, 2)
    for i, (x, z) in enumerate(((-4.4, -5.8), (5.0, -7.0), (1.0, 3.4))): cogumelos(b, x, 0, z, 0.9, 8, 0.6, i + 60, 'FungusCapDark')
    cristais(b, -5.4, 0, 1.4, 0.8, 2.4, 8, seed=31, alcance=9)
    luz(b, 0, 3.4, -4.0, 'LumeViolet', 12, 1.8, 0.1, 0.5)
    caixa(b, 0.2, 0, -5.6, 0, 'castelo')
    caixa(b, 4.0, 0, -3.2, -60, 'mina')
    mer(b, 'esqueleto', -3.2, 0, -5.4, 40, 8, pose='encostado', roupa='operario')
    saque(b, -2.6, 0, -4.6, 0, 'Camp', 0.8)


def poleiro_morcego(b, x, y, z, seed=1):
    with b.frame(x, y, z, seed * 47):
        b.d.blob((0, -0.35, 0), (0.16, 0.34, 0.14), 'CavernRockDark', 0)
        b.d.tube((0, 0.1, 0), (0, -0.05, 0), 0.03, None, 4, 'CavernRockDark')


@lugar('ninho_cristal', 20, ('noite', (7, 1.75, 15), (0, 3.4, -2), 18), ('claro', (-18, 13, 17), (0, 2.5, 0), 22))
def ninho_cristal(v=0):
    b = bloco('ninho')
    rng = random.Random(9)
    for i in range(11):
        a = math.radians(70 + i * 22)
        r = 9.4 + (i % 3) * 0.9
        x, z = math.sin(a) * r, math.cos(a) * r
        h = 5.6 + 3.4 * math.sin(math.pi * i / 10) + rng.uniform(-0.6, 0.6)
        cristal_grande(b, (x, -0.8, z), (x * 0.62, h, z * 0.62), rng.uniform(0.7, 1.15), (('GeodePurple', 'LumeViolet', 'GeodePurple', 'LumeBlueDeep'), ('LumeBlue', 'LumeViolet', 'LumeBlueDeep', 'GeodePurple'))[i % 2], ('GeodePink', 'LumeCyan')[i % 2], 7, i + 3, True)
        b.marca('tronco', '', x, 0, z, 0, 1.4)
    for i in range(9):
        a, r = rng.random() * math.tau, rng.uniform(3.6, 7.6)
        cristais(b, math.sin(a) * r, 0, math.cos(a) * r, rng.uniform(0.5, 1.0), rng.uniform(1.0, 2.6), 7, ('GeodePurple', 'LumeViolet', 'LumeBlueDeep'), 'GeodePink', seed=i + 40, alcance=7 if i % 4 == 0 else 0)
    n = 11
    anel = lambda q, y: [(math.sin(math.tau * i / n) * q * (1 + 0.1 * math.sin(i * 2.7)), y, math.cos(math.tau * i / n) * q) for i in range(n)]
    b.k.rings([anel(2.9, -0.1), anel(2.5, 0.7), anel(1.9, 0.75), anel(1.6, 0.25)], lambda i, k: ('CavernRockDark', 'GeodePurple', 'SlateDark')[(i + k) % 3], (False, True))
    b.casco(anel(2.9, -0.1) + anel(2.4, 0.7))
    for i in range(5): b.g.blob((math.sin(i * 1.3) * 0.8, 0.55, math.cos(i * 1.3) * 0.8), (0.34, 0.46, 0.34), 'GeodePink' if i % 2 else 'LumeViolet', 1)
    luz(b, 0, 2.0, 0, 'GeodePink', 13, 2.4, 0.08, 0.6)
    luz(b, 0, 3.6, -6.0, 'LumeViolet', 13, 2.0, 0.05, 0.5)
    caixa(b, -4.4, 0, -3.0, 50, 'mina')
    caixa(b, 3.8, 0, 3.4, 220, 'castelo')
    haste_pa(b, -3.0, 0.3, 4.4, 40)
    mer(b, 'esqueleto', 4.4, 0, -2.0, 200, 11, pose='deitado', roupa='operario')
    saque(b, 4.8, 0, -0.8, 0, 'Tools', 0.8)


@lugar('roda_cogumelos', 20, ('noite', (8, 1.75, 15), (0, 4, 0), 18), ('claro', (-18, 13, 17), (0, 3, 0), 22))
def roda_cogumelos(v=0):
    b = bloco('roda')
    for i in range(9):
        a = math.tau * i / 9
        r = 9.0 + (i % 2) * 1.6
        h = 6.0 + (i * 5 % 4) * 1.5
        arvore_cogumelo(b, math.sin(a) * r, -0.2, math.cos(a) * r, h, h * 0.42, i + 60, ('FungusCap', 'FungusCapDark')[i % 2], ('FungusCapDark', 'FungusCap')[i % 2], ('FungusGlow', 'LumeTeal')[i % 2], 10 if i % 3 == 0 else 0)
        b.marca('tronco', '', math.sin(a) * r, 0, math.cos(a) * r, 0, 1.2)
    rng = random.Random(8)
    for i in range(22):
        a, r = rng.random() * math.tau, rng.uniform(2.6, 8.0)
        cogumelos(b, math.sin(a) * r, 0, math.cos(a) * r, 0.6, 5, rng.uniform(0.3, 0.8), i + 70, rng.choice(('FungusCap', 'MushroomCream', 'FungusCapDark')))
    n = 10
    anel = lambda q, y: [(math.sin(math.tau * i / n) * q, y, math.cos(math.tau * i / n) * q) for i in range(n)]
    b.k.rings([anel(2.2, -0.2), anel(2.0, 0.9), anel(1.5, 1.1), anel(1.2, 0.8)], lambda i, k: 'BarkDark' if (i + k) % 3 else 'RootDark', (False, True))
    b.casco(anel(2.2, -0.2) + anel(1.9, 1.05))
    b.g.pol(anel(1.22, 0.86), 'FungusGlow')
    luz(b, 0, 2.2, 0, 'FungusGlow', 14, 2.4, 0.06, 0.4)
    for i in range(6): raiz(b, [(math.sin(i * 1.05) * 1.8, 0.5, math.cos(i * 1.05) * 1.8), (math.sin(i * 1.05) * 3.2, 0.3, math.cos(i * 1.05) * 3.2), (math.sin(i * 1.05 + 0.2) * 5.0, -0.1, math.cos(i * 1.05 + 0.2) * 5.0)], 0.2, solido=False)
    caixa(b, -3.6, 0, -2.4, 50, 'castelo')
    saque(b, 3.0, 0, 2.4, 0, 'Farm', 0.9)
    saque(b, 1.0, 0, -4.0, 0, 'Farm', 0.9)


@lugar('toca_aranhas', 20, ('noite', (3, 1.75, 16), (0, 4.4, -4), 17), ('claro', (-18, 13, 17), (0, 3, 0), 22))
def toca_aranhas(v=0):
    b = bloco('toca')
    for i, (x, z, rx, ry, rz) in enumerate(((-8.6, -4.0, 4.6, 8.0, 5.4), (8.8, -4.6, 4.4, 7.4, 5.2), (0.0, -12.0, 8.4, 9.4, 5.0))): rochedo(b, x, -0.6, z, rx, ry, rz, i + 91, ('CavernRock', 'CavernRockDark', 'SlateDark', 'GeodePurple'))
    for i, (x, y, z, rx, ry, rz) in enumerate(((-4.8, 6.6, -4.6, 4.8, 2.6, 4.4), (0.4, 7.6, -5.4, 5.4, 2.8, 4.6), (5.4, 6.4, -5.0, 4.6, 2.6, 4.4))): rochedo(b, x, y, z, rx, ry, rz, i + 97, ('CavernRock', 'CavernRockDark', 'SlateDark', 'GeodePurple'))
    arvore = arvore_de(b)
    pontos = [na_rocha(arvore, p) for p in ((-6.6, 5.4, -2.0), (6.8, 5.0, -2.4), (-4.4, 6.4, -8.0), (4.8, 6.2, -8.4), (0.0, 7.0, -8.6), (-7.2, 2.4, -0.4), (7.2, 2.0, -0.8))]
    for i, (p, q) in enumerate(((0, 1), (0, 3), (1, 2), (2, 1), (4, 0), (4, 1), (5, 1), (6, 0), (5, 6))):
        a, c = pontos[p], pontos[q]
        b.d.path([a.lerp(c, t) - Vector((0, 0.7 * math.sin(math.pi * t), 0)) for t in (0, 0.25, 0.5, 0.75, 1)], 0.022, 4, 'ClothWhite', smooth=False)
    for cx, cy, cz, yaw, r in ((0, 4.4, -4.6, 0, 3.8), (-4.6, 2.4, -5.0, 60, 2.2), (4.8, 2.6, -5.6, -56, 2.4)): teia_na_rocha(b, arvore, cx, cy, cz, yaw, r)
    rng = random.Random(5)
    for i in range(9):
        x, z = rng.uniform(-4.6, 4.6), rng.uniform(-7.6, -1.6)
        y = rng.uniform(2.6, 4.6)
        teto = teto_em(arvore, x, z)
        if teto is None or teto > y + 5.0: continue
        b.d.tube((x, y + 1.2, z), (x, teto + 0.06, z), 0.02, None, 3, 'ClothWhite', (False, False))
        b.k.blob((x, y + 0.4, z), (0.34, 0.85, 0.34), 'MummyCloth', 1, 0.05, i, True)
        if i % 3 == 0: b.g.blob((x, y + 0.3, z), (0.24, 0.4, 0.3), 'GeodePink', 0)
    for i in range(7): b.k.blob((math.sin(i * 0.9) * 1.8, 0.3, -6.6 + math.cos(i * 0.9) * 1.4), (0.42, 0.55, 0.42), 'MummyCloth' if i % 2 else 'FungusStem', 1, 0.06, i, True)
    cristais(b, -3.4, 0, -7.8, 0.9, 2.2, 8, ('GeodePurple', 'LumeViolet'), 'GeodePink', seed=23, alcance=9)
    luz(b, 0, 2.6, -5.0, 'GeodePink', 11, 1.8, 0.08, 0.5)
    ossos(b, 1.8, 0, -3.0, 1.6, 16, 9, 2)
    caixa(b, 0.4, 0, -4.4, 0, 'castelo')
    caixa(b, -3.4, 0, -1.4, 70, 'mina')
    saque(b, 2.8, 0, -7.0, 0, 'Clothing', 0.8)


def teia_na_rocha(b, arvore, x, y, z, yaw=0, r=3.0):
    c = Vector((x, y, z))
    ancoras = []
    for i in range(9):
        a = math.tau * i / 9
        d = Vector((math.sin(a) * math.cos(math.radians(yaw)), math.cos(a) * 0.86, -math.sin(a) * math.sin(math.radians(yaw)))).normalized()
        p, n, _, dist = arvore.ray_cast(c, d, r * 1.7)
        if p is not None: ancoras.append(p + d * 0.05)
    if len(ancoras) >= 3: teia_ancorada(b, ancoras, c, 7, round(x * 7 + z * 3) + 11, 0.014)


@lugar('fosso_lume', 20, ('noite', (9, 1.9, 14), (0, 0.6, 0), 18), ('claro', (-17, 13, 16), (0, 0, 0), 22))
def fosso_lume(v=0):
    b = bloco('fosso')
    b.marca('cova', '', 0, -4.4, 0, 0, 3.6, 3.4, 3.6)
    n = 16
    rng = random.Random(4)
    anel = lambda q, y, j=0.06: [(math.sin(math.tau * i / n) * q * (1 + j * math.sin(i * 2.3)), y, math.cos(math.tau * i / n) * q * (1 + j * math.cos(i * 1.9))) for i in range(n)]
    b.g.pol(anel(5.6, -2.6), 'LumeCyan')
    b.g.pol([(p[0] * 0.5, -2.58, p[2] * 0.5) for p in anel(5.6, 0)], 'LumeWhite')
    for i in range(18):
        a = math.tau * i / 18
        r = rng.uniform(6.6, 7.6)
        b.k.blob((math.sin(a) * r, -0.3, math.cos(a) * r), (rng.uniform(0.7, 1.3), rng.uniform(0.6, 1.1), rng.uniform(0.7, 1.3)), rng.choice(('CavernRock', 'CavernRockDark', 'SlateDark', 'CavernRockLight')), 0, 0.2, i + 3) if i not in (3, 12) else None
    for i in range(7):
        a = i * 0.9 + 0.3
        cristais(b, math.sin(a) * 5.6, -1.8, math.cos(a) * 5.6, 0.6, rng.uniform(1.6, 3.0), 7, seed=i + 60, solido=False)
    luz(b, 0, 1.0, 0, 'LumeCyan', 18, 3.0, 0.06, 0.6)
    ponte_madeira(b, (-7.6, 0.1, 1.0), (7.6, 0.1, -1.0), 1.7, arco=0.7)
    corrente(b, 0, -2.4, 3.6, 2.2, 14)
    for x, z, h, s in ((-10.4, -6.0, 6.8, 5), (10.0, 7.0, 5.4, 6), (8.6, -9.4, 4.6, 8)): arvore_cogumelo(b, x, -0.2, z, h, h * 0.42, s + 70, 'FungusCapDark', 'FungusCap', 'LumeTeal', 8 if s == 5 else 0)
    caixa(b, 9.8, 0, 1.2, -90, 'castelo')
    caixa(b, -9.4, 0, 3.6, 120, 'mina')
    saque(b, -9.0, 0, -1.6, 0, 'Fishing', 0.9)
    sensor(b, 8.6, 0, 4.0, 240)


apelidos = {('santuario', 1): 'santuario_partido', ('torre_vigia_2', 0): 'torre_rachada', ('escavadores', 1): 'escavadores_poco', ('escavadores', 2): 'escavadores_perdidos'}
variantes = {'farol_lume': 2, 'aqueduto': 2, 'necropole': 1, 'circulo': 2, 'santuario': 2, 'posto_meridiano': 1, 'mina': 2, 'moinho': 1, 'eremita': 2, 'capela': 2, 'escavadores': 3}


def faz_lugar(nome, v=0):
    comeca()
    d = lugares[nome]
    d['f'](v) if nome in variantes or nome in ('caravana', 'covil_morcegos', 'ninho_cristal', 'roda_cogumelos', 'toca_aranhas', 'fosso_lume') else d['f']()
    print('TRI', nome, v, {t: sum(len(f.verts) - 2 for b in blocos.values() for q, k in b.kits.items() if q == t for f in k.bm.faces) for t in ('k', 'd', 'm', 'g', 'mg', 'c')}, sum(b.triangulos() for b in blocos.values()), 'solidos', len(Kit.solids))


if __name__ == '__main__':
    foto_ = 'foto' in args()
    for nome in [a for a in args() if a in lugares] or [q for q in lugares if q != 'ninho_cristal']:
        for v in range(variantes.get(nome, 1)):
            if any(a.startswith('v') and a[1:].isdigit() and int(a[1:]) != v for a in args()): continue
            faz_lugar(nome, v)
            arquivo = apelidos.get((nome, v), nome + ('_%d' % (v + 1) if v else ''))
            if not foto_: anda_por(arquivo, (0.0, 0.0, lugares[nome]['raio'] * 0.96), lugares[nome]['raio'] + 4.0)
            fecha(arquivo, exporta=not foto_)
            if foto_:
                acende_materiais()
                chao_foto(-0.01, 60, 'CavernMossDark')
                folha_fotos('lugares/' + arquivo, lugares[nome]['vistas'])
                junta_fotos('lugares/' + arquivo)
