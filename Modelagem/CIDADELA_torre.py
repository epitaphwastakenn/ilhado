from CIDADELA_planta import *
from CIDADELA_saber import corrimao_madeira

cx, cz, meia = menagem
gx, gz, gr = cx + meia + 0.4, cz + meia + 0.4, 3.0
niveis = [nobre, n1, n2, n3, n4, n5, n6]
topo_escada = 57.0


def cascos():
    b = bloco('menagem')
    t = 1.5
    e = meia - t / 2
    c = ret(cx - e, cx + e, cz - e, cz + e)
    f = []
    f += [furo(cx - 1.0, cz + e, 1.5, n1, n1 + 2.7, 'arco'), furo(cx + e, cz - 1.6, 2.4, nobre, nobre + 3.6, 'portal', larg=0.4)]
    for y, tipo, w, alt in ((n1, 'janela', 1.0, 3.2), (n2, 'janela', 1.1, 3.6), (n3, 'grade', 0.9, 2.2), (n4, 'janela', 1.4, 4.4)):
        lo = y + (1.3 if tipo != 'grade' else 2.4)
        pares = [(cx - e, cz - 3.4), (cx - e, cz + 3.4), (cx - 3.4, cz - e), (cx + 3.4, cz - e), (cx + e, cz - 4.4), (cx + e, cz + 0.6), (cx - 4.6, cz + e), (cx + 1.0, cz + e)]
        for px, pz in pares:
            if y == n1 and pz > cz + 4 and px > cx - 3: continue
            f.append(furo(px, pz, w, lo, lo + alt, tipo))
    for px, pz, w in ((cx - 1.2, cz + e, 4.2), (cx - e, cz, 3.4), (cx, cz - e, 3.4), (cx + e, cz - 1.2, 3.4)): f.append(furo(px, pz, w, n5 + (0.0 if pz > cz + 1 else 1.0), n5 + 5.0, 'vazia', coluna=False, larg=0.3))
    corte = 2.15
    c = [(cx - e, cz + e), (gx - corte - 0.4, cz + e), (gx - corte, gz - corte), (cx + e, gz - corte - 0.4), (cx + e, cz - e), (cx - e, cz - e)]
    paredes(b, c, alto - 0.4, n6 - alto + 0.4, t, f, pula=(1, 2), fora=[(n1, 'forte'), (None, 'paredao')], dentro=[(n1, 'escuro'), (n3, 'sala'), (n4, 'escuro'), (None, 'nobre')], cunhal=1.3, seed=401, tampa=False)
    casca = ret(cx - meia, cx + meia, cz - meia, cz + meia)
    talude(b, casca, alto - 0.2, alto + 2.6, 0.9, abre=[(cx + meia, cz - 1.6, 3.6)], seed=5)
    for y in (n1 - 0.5, n3 - 0.5, n5 - 0.5): fita(b, casca, y, 0.4, 0.24, 'CastleStoneLight', True, 'd')
    for sx in (-1, 1):
        for sz in (-1, 1):
            if (sx, sz) != (1, 1):
                for d in ((sx, 0), (0, sz)): contraforte(b, cx + sx * (meia - 1.2 if d[0] == 0 else meia), cz + sz * (meia - 1.2 if d[1] == 0 else meia), 90 * d[0] if d[0] else (0 if d[1] > 0 else 180), alto - 0.3, n3 - 1.0, 1.7, 1.2, 3, 'castelo', seed=sx * 3 + sz)
                guarita(b, cx + sx * (meia + 0.2), n6 - 1.6, cz + sz * (meia + 0.2), 1.9, 7.4, 8, pe=4.6, janelas=(0, 90, 180, 270), seed=sx * 7 + sz, bandeira='CastleBanner', portas=())
    borda = [(cx + meia, gz - 2.75), (cx + meia, cz - meia), (cx - meia, cz - meia), (cx - meia, cz + meia), (gx - 2.75, cz + meia)]
    matacaes(b, borda, n6, 0.75, 1.3, 1.1, 0.42, fechado=False)
    laje(b, cx - meia - 0.75, cx + meia + 0.75, cz - meia - 0.75, cz + meia + 0.75, n6 + 0.24, 0.5, 'CastleStoneDark', [(gx - 2.0, cx + meia + 0.75, gz - 1.5, cz + meia + 0.75), (gx - 1.5, cx + meia + 0.75, gz - 2.0, gz - 1.5), (gx - 0.8, cx + meia + 0.75, gz - 2.6, gz - 2.0)], teto='CastleStone', piso='laje')
    ameias(b, borda, n6 + 0.24, 0.5, 0.5, merlao=1.5, vao=0.9, fechado=False)
    n, ri = 12, gr - 0.7
    dentro = 225.0
    giro = alinha([dentro], n)
    portas = [dict(furo(0, 0, 1.2, y, y + 2.4, 'arco'), ang=dentro) for y in niveis[:-1]] + [dict(furo(0, 0, 1.2, n6 + 0.24, n6 + 2.7, 'arco'), ang=dentro)]
    janelas = [dict(furo(0, 0, 0.6, y + 2.4, y + 4.6, 'janela'), ang=a) for i, y in enumerate(niveis[:-1]) for a in ((15.0, 75.0) if i % 2 else (45.0,))]
    janelas += [dict(furo(0, 0, 1.0, 51.4, 54.4, 'janela'), ang=a) for a in (15, 75, 135, 195, 255, 315)]
    torre(b, gx, gz, gr, alto - 0.4, topo_escada, 0.7, n, giro, portas + janelas, fora=[(n1, 'forte'), (None, 'paredao')], dentro='sala', topo='cone', h_telhado=13.5, bandeira='CastleBanner', frisos=(n1 - 0.5, n3 - 0.5, n5 - 0.5, n6 - 0.2, 50.6), pe=dict(alto=2.8, sai=0.8, fundo=0.3), seed=411)
    caracol_torre(b)
    for i, y in enumerate(niveis[:-1]):
        laje(b, cx - meia + t - 0.05, cx + meia - t + 0.05, cz - meia + t - 0.05, cz + meia - t + 0.05, y, 0.45 if i else 0.6, 'CastleStoneDark' if i in (0, 3) else 'PlankDark', teto='WoodDark' if i not in (4,) else 'CastleStone', piso=('laje', 'tabua', 'tabua', 'laje', 'nobre', 'tabua')[i], seed=i + 3)
        if i: vigamento(b, cx - meia + t, cx + meia - t, cz - meia + t, cz + meia - t, y - 0.45, 'x' if i % 2 else 'z', 2.0, 0.32, 0.28)
        with b.frame(gx, y, gz, dentro): b.k.tijolo(-0.75, -0.3, gr - 0.72, 0.75, 0.004, gr + 0.9, 'CastleStoneDark', sem='tf'), b.solido(-0.75, -0.3, gr - 0.72, 0.75, 0.0, gr + 0.9)
        if i:
            for s in (-1, 1):
                with b.frame(gx, y, gz, dentro): b.k.tijolo(s * 1.5 - 0.7, -0.3, gr - 0.3, s * 1.5 + 0.7, 5.8, gr + 0.02, 'CastleStone', sem='tbc')


def caracol_torre(b):
    ri = gr - 0.7
    n = 24
    voltas = escada_torre(b, gx, gz, ri, niveis[:-1] + [n6 + 0.24], sentido=1, porta=225.0)
    piso_redondo(b, gx, gz, ri + 0.1, nobre, 0.6, 'CastleStoneDark', 12)
    for i, y in enumerate(niveis): luz(b, gx - 0.9, y + 3.1, gz + 0.9, 'TorchGlow', 6.5, 1.3, 0.12)
    return voltas


def recheio():
    w = meia - 1.5
    b = bloco('men_guarda')
    rastrilho(b, cx + meia - 0.5, nobre, cz - 1.6, 90, 2.5, 3.6, 2.7)
    for z in (-4.6, 3.2): suporte_armas(b, cx - w + 0.05, nobre, cz + z, 90, 2.6, seed=int(z) + 9)
    mesa_longa(b, cx - 1.0, nobre, cz - 1.0, 90, 3.6, 1.1, seed=5)
    for s in (-1, 1): banco(b, cx - 1.0 + s * 0.95, nobre, cz - 1.0, 90, 3.0)
    braseiro(b, cx + 3.2, nobre, cz - 4.6, 1.0, 11)
    braseiro(b, cx - 4.6, nobre, cz - 4.8, 1.0, 11)
    escudos_parede(b, cx - 0.4, nobre + 3.6, cz - w + 0.02, 0, 3, 1.6)
    armadura(b, cx + w - 0.8, nobre, cz + 1.2, 270, 1.1, 'alabarda', aceso=False)
    pipas(b, cx - 3.0, nobre, cz + w - 0.9, 180, 2, 1.2, 2)
    lustre(b, cx - 0.4, nobre + 3.5, cz + 0.4, 1.3, 8, 0.9, 13, 2.0)
    tapecaria(b, cx - w + 0.02, nobre + 5.0, cz - 0.8, 90, 2.4, 3.2, 'castelo', 'CastleBanner')
    lancas_no_barril(b, cx + w - 0.7, nobre, cz + 4.6, 3), lancas_no_barril(b, cx + 0.9, nobre, cz - w + 0.7, 8)
    for i in range(3): caneco(b, cx - 1.2 + i * 0.4, nobre + 0.82, cz - 2.2 + i * 0.7, 'AgedGold', 1.1)
    posto(b, cx + 3.4, nobre, cz + 0.6, 90, 'armadura_oca', 14)
    posto(b, cx + 3.4, nobre, cz - 3.4, 90, 'lanceiro_oco', 14)
    posto(b, cx - 3.4, nobre, cz + 2.0, 90, 'armadura_oca', 14)
    saque(b, cx - 0.9, nobre + 0.82, cz - 1.6, 0, 'Armory', 0.3, 1)
    area('men_guarda', cx, nobre, cz, w * 2, 5.7, w * 2)
    b = bloco('men_armas')
    for x, larg in ((-1.0, 2.6), (1.6, 2.4)): suporte_armas(b, cx + x, n1, cz - w + 0.05, 0, larg, seed=int(x) + 20, cheio=1.0)
    for z in (-1.7, 0.0, 1.7): armadura(b, cx - w + 0.7, n1, cz + z, 90, 1.05, ('espada', 'escudo', 'machado')[int(z) % 3], ('CastleBanner', 'CastleRoof')[int(z * 5) % 2], aceso=False, seed=int(z * 7))
    boneco_treino(b, cx + 3.8, n1, cz - 3.8, 300)
    suporte_armas(b, cx + w - 0.05, n1, cz - 1.9, 270, 2.6, seed=31, cheio=1.0)
    for s, g in ((-0.28, 180), (0.28, 0)): suporte_armas(b, cx - 1.4, n1, cz + 3.6 + s, g, 2.8, seed=33 + g, cheio=1.0)
    escudos_parede(b, cx, n1 + 3.6, cz - w + 0.02, 0, 3, 1.5)
    for x, z, k in ((4.9, 1.2, 2), (-1.4, -5.2, 5), (1.9, 5.3, 6)): lancas_no_barril(b, cx + x, n1, cz + z, k)
    bigorna(b, cx + 3.9, n1, cz + 3.4, 40)
    tapete(b, cx - 1.6, cx + 2.8, cz - 1.0, cz + 1.8, n1, 'CastleBannerDark', eixo='x')
    for s, cor in ((-1.6, 'CastleBanner'), (1.6, 'CastleRoof')): estandarte(b, cx - w + 0.02, n1 + 5.3, cz + s, 90, 1.0, 2.6, cor, seed=int(s * 9), camada='m')
    alvo(b, cx + 1.6, n1, cz + w - 0.6, 180)
    escudos_parede(b, cx + w - 0.02, n1 + 3.2, cz + 2.4, 270, 2, 1.4)
    mesa_longa(b, cx + 0.6, n1, cz + 0.4, 0, 3.4, 1.1, posta=False, seed=6)
    lamina(b, cx + 0.2, n1 + 0.86, cz + 0.3, 40, 90, 20, 1.0)
    lamina(b, cx + 1.2, n1 + 0.86, cz + 0.5, 110, 90, 10, 0.95)
    lustre(b, cx, n1 + 3.6, cz, 1.4, 10, 1.0, 14, 2.4)
    caixa(b, cx - 4.4, n1, cz + 4.6, 150, 'castelo')
    saque(b, cx + 1.4, n1 + 0.82, cz + 0.2, 0, 'Armory', 0.3, 1)
    saque(b, cx - 2.4, n1, cz - 2.6, 0, 'Military', 0.5)
    posto(b, cx + 0.8, n1, cz + 2.8, 0, 'armadura_oca', 14)
    posto(b, cx - 2.8, n1, cz - 0.8, 0, 'lanceiro_oco', 14)
    area('men_armas', cx, n1, cz, w * 2, 5.7, w * 2)
    b = bloco('men_quartos')
    for i, (x, z, g) in enumerate(((-4.6, -4.4, 0), (-2.8, -4.4, 0), (-1.0, -4.4, 0), (0.8, -4.4, 0), (-5.0, 1.4, 90), (-5.0, 3.4, 90))): beliche_quartel(b, cx + x, n2, cz + z, g, ('CastleBannerDark', 'ClothNavy')[i % 2], i)
    for i in range(3): bau(b, cx + 2.5 + i * 1.2, n2, cz - 5.4, 0, 0.9, 60 if i == 1 else 0)
    with b.frame(cx + w, n2, cz - 1.9, 270): lareira(b, 0, 0, 0, 0, 2.2, 5.6, 0.7)
    mesa_longa(b, cx + 0.8, n2, cz + 1.4, 90, 2.6, 1.0, seed=9)
    for s in (-1, 1): banqueta(b, cx + 0.8 + s * 0.9, n2, cz + 1.4 + s * 0.4)
    tapete(b, cx - 1.2, cx + 2.8, cz - 0.8, cz + 3.4, n2, 'CastleRoof')
    lustre(b, cx, n2 + 3.8, cz, 1.2, 8, 0.8, 13, 2.0)
    saque(b, cx - 3.8, n2, cz - 2.6, 0, 'Bedroom', 0.5)
    saque(b, cx + 3.6, n2, cz - 1.2, 0, 'Clothing', 0.5)
    posto(b, cx + 2.6, n2, cz - 1.8, 180, 'armadura_oca', 12)
    area('men_quartos', cx, n2, cz, w * 2, 5.7, w * 2)
    b = bloco('men_tesouro')
    grade_cela(b, (cx - 0.4, cz - w), (cx - 0.4, cz + w), n3, 5.7, porta=4.0, aberta=70)
    for i, (x, z, g, a) in enumerate(((-4.8, -4.6, 0, 80), (-3.2, -4.8, 0, 0), (-5.2, -1.4, 90, 60), (-5.2, 0.6, 90, 0), (-2.4, 4.6, 180, 70))): bau(b, cx + x, n3, cz + z, g, 1.15, a, True)
    monte_ouro(b, cx - 3.0, n3, cz - 0.6, 1.5, 3)
    monte_ouro(b, cx - 4.6, n3, cz + 3.6, 1.0, 5)
    for x, z in ((-1.4, -4.6), (-1.6, 3.6)): caixote(b, cx + x, n3, cz + z, 14, 0.75, aberto=True, coisa='AgedGold')
    trono(b, cx - 4.4, n3, cz + 1.9, 90, 0.7, degraus=0, cristal=None, pano='ClothNavy')
    caixa(b, cx - 5.0, n3, cz - 3.0, 90, 'nobre')
    caixa(b, cx - 3.6, n3, cz + 4.6, 180, 'nobre')
    caixa_mer(b, cx + 3.4, n3, cz - 3.8, 30)
    caixa_mer(b, cx + 4.2, n3, cz - 3.2, 80)
    refletor(b, cx + 2.6, n3, cz - 1.4, 280, 2.0, alcance=11)
    papel(b, cx + 3.3, n3 + 0.52, cz - 3.8, 30, 'abismo_catalogo')
    luz(b, cx + 1.8, n3 + 3.6, cz + 2.6, 'TorchGlow', 10, 1.8, 0.12)
    luz(b, cx - 3.4, n3 + 3.4, cz, 'AgedGold', 8, 1.6, 0.1)
    posto(b, cx + 1.6, n3, cz + 1.0, 90, 'capitao_oco', 12)
    posto(b, cx + 1.4, n3, cz - 3.0, 90, 'armadura_oca', 12)
    area('men_tesouro', cx, n3, cz, w * 2, 5.7, w * 2)
    b = bloco('men_conselho')
    mesa_mapa(b, cx - 0.4, n4, cz - 0.6, 2.1)
    for i in range(8):
        a = i * 45 + 10
        px, pz = ponto_em(cx - 0.4, cz - 0.6, a, 3.0)
        cadeira(b, px, n4, pz, a + 180, almofada=('CastleBanner', 'CastleRoof')[i % 2], alta=True, bracos=i == 0, tomba=i == 5)
    lustre(b, cx - 0.4, n4 + 3.6, cz - 0.6, 1.9, 14, 1.0, 16, 2.8)
    for x, g, z in ((cx + w - 0.02, 270, -1.9), (cx + w - 0.02, 270, 3.0)): estandarte(b, x, n4 + 5.2, cz + z, g, 1.2, 4.0, ('CastleBanner', 'CastleRoof')[int(abs(z)) % 2], seed=int(z * 3), camada='m')
    tapecaria(b, cx, n4 + 5.2, cz - w + 0.02, 0, 3.6, 4.0, 'descida', 'CastleRoofDark')
    tapecaria(b, cx - w + 0.02, n4 + 5.0, cz, 90, 2.8, 3.6, 'castelo', 'CastleBannerDark')
    estantes(b, cx + w - 0.02, cz - 1.6, 270, 1.9, n4, 2.8, seed=51)
    papel(b, cx - 0.9, n4 + 0.95, cz + 0.6, 30, 'abismo_conselho')
    caixa(b, cx - 5.0, n4, cz + 4.8, 140, 'castelo')
    saque(b, cx + 3.6, n4, cz + 3.0, 0, 'Office', 0.5)
    posto(b, cx - 0.4, n4, cz - 4.6, 0, 'capitao_oco', 14)
    posto(b, cx + 3.4, n4, cz + 0.4, 270, 'armadura_oca', 12)
    area('men_conselho', cx, n4, cz, w * 2, 5.7, w * 2)
    b = bloco('men_mirante')
    trono(b, cx - 1.2, n5, cz - 1.6, 0, 1.0, degraus=2, cristal=None, larg=2.4)
    telescopio(b, cx + 2.4, n5, cz + 3.4, 136, 16, 1.4)
    tapete(b, cx - 2.6, cx + 0.2, cz + 0.8, cz + 5.0, n5, 'CastleBanner')
    armila(b, cx - 4.4, n5, cz + 3.6, 0.8)
    mesa_campo(b, cx + 3.6, n5, cz - 3.6, 300, 1.8, itens=('radio', 'papeis', 'cafe'))
    cama_palha(b, cx + 3.8, n5, cz - 0.2, 90, 'ClothOlive')
    quadro_notas(b, cx - 4.4, n5, cz - 4.0, 45, 1.8, 1.2, seed=7)
    cadeira(b, cx + 0.9, n5, cz + 4.2, 0, almofada='CastleBanner')
    mer(b, 'esqueleto', cx + 0.9, n5, cz + 4.2, 0, 11, pose='sentado', roupa='jaleco', assento=0.5)
    refletor(b, cx + 4.6, n5, cz + 1.8, 250, 1.9, alcance=11, duplo=False)
    caixa(b, cx - 4.8, n5, cz - 0.8, 90, 'nobre')
    caixote(b, cx + 4.6, n5, cz - 4.8, 315, 0.8, coisa='ClothNavy', aberto=True)
    papel(b, cx + 3.5, n5 + 0.78, cz - 3.5, 300, 'abismo_ultimo')
    luz(b, cx - 0.6, n5 + 3.8, cz + 0.4, 'TorchGlow', 13, 2.2, 0.1)
    saque(b, cx + 1.4, n5, cz - 4.6, 0, 'General', 0.5)
    posto(b, cx + 0.6, n5, cz + 1.8, 0, 'arqueiro_oco', 12)
    area('men_mirante', cx, n5, cz, w * 2, 5.7, w * 2, aberta=True)
    farol()


def lancas_no_barril(b, x, y, z, seed=1):
    rng = random.Random(seed)
    barril(b, x, y, z, seed * 31, 0.95, aberto=True, liquido='Soot')
    for i in range(5): haste(b, x + rng.uniform(-0.16, 0.16), y + 0.12, z + rng.uniform(-0.16, 0.16), rng.random() * 360, rng.uniform(3, 11), 0, ('lanca', 'alabarda', 'lanca')[i % 3], rng.uniform(2.0, 2.5))


def monte_ouro(b, x, y, z, r, seed=1):
    rng = random.Random(seed)
    b.m.blob((x, y, z), (r, r * 0.42, r * 0.85), 'AgedGold', 1, 0.1, seed, squash=0.0)
    for i in range(16):
        a, d = rng.random() * math.tau, r * rng.uniform(0.2, 1.05)
        h = max(0.02, 0.4 * r * (1 - (d / r) ** 2))
        cor = rng.choice(('Coin', 'AgedGold', 'AgedGoldDark', 'GeodePink', 'LumeCyan'))
        if cor in ('GeodePink', 'LumeCyan'): cristal_ponta(b.mg, x + math.cos(a) * d, y + h, z + math.sin(a) * d, 0.04, 0.12, cor, i)
        else: b.m.tube((x + math.cos(a) * d, y + h, z + math.sin(a) * d), (x + math.cos(a) * d + 0.02, y + h + 0.03, z + math.sin(a) * d), 0.075, None, 6, cor)
    caneco(b, x + r * 0.3, y + r * 0.36, z, 'AgedGold', 1.6, True, 60)
    lamina(b, x - r * 0.2, y + r * 0.2, z + 0.1, 20, 14, 12, 0.95)


def mesa_mapa(b, x, y, z, r=2.0):
    with b.frame(x, y, z):
        n = 16
        anel = lambda q, h: [(math.cos(math.tau * i / n) * q, h, math.sin(math.tau * i / n) * q) for i in range(n)]
        for a, c, cor in ((anel(r, 0.8), anel(r, 0.92), 'WoodDark'),):
            for i in range(n): b.m.quad(a[(i + 1) % n], a[i], c[i], c[(i + 1) % n], cor)
        b.m.pol(list(reversed(anel(r, 0.92))), 'WoodLight')
        b.m.pol(list(reversed(anel(r * 0.88, 0.928))), 'CavernRock')
        for i in range(6): b.m.tube((math.cos(math.tau * i / 6) * r * 0.7, 0, math.sin(math.tau * i / 6) * r * 0.7), (math.cos(math.tau * i / 6) * r * 0.6, 0.82, math.sin(math.tau * i / 6) * r * 0.6), 0.09, None, 6, 'WoodDark')
        b.mg.pol([(math.cos(-math.tau * i / 10) * r * 0.26, 0.936, math.sin(-math.tau * i / 10) * r * 0.26) for i in range(10)], 'LumeTeal')
        cristal_ponta(b.mg, 0, 0.93, 0, 0.09, 0.46, 'LumeCyan', 3)
        for a, d, h, cor in ((0, 0.7, 0.34, 'CastleStoneLight'), (55, 0.68, 0.16, 'GeodePurple'), (100, 0.7, 0.22, 'CastleStone'), (145, 0.68, 0.1, 'NadirCrust'), (185, 0.7, 0.16, 'HollowSteelDark'), (225, 0.42, 0.09, 'CastleStoneDark'), (270, 0.62, 0.08, 'FungusCap'), (318, 0.6, 0.14, 'RoofTileDark')):
            u, v = math.sin(math.radians(a)) * d * r, math.cos(math.radians(a)) * d * r
            b.m.tube((u, 0.93, v), (u, 0.93 + h, v), r * 0.13, r * 0.09, 7, 'CavernRockLight')
            if a in (0, 100, 318, 225):
                for q in (-1, 1): b.m.tube((u + q * 0.07, 0.93 + h, v), (u + q * 0.07, 0.93 + h + 0.16, v), 0.035, 0.03, 5, cor)
            else: b.m.blob((u, 0.95 + h, v), 0.08, cor, 0)
        for i in range(4): b.m.tube((math.cos(i * 1.9) * r * 0.5, 0.93, math.sin(i * 1.9) * r * 0.5), (math.cos(i * 1.9) * r * 0.5, 1.05, math.sin(i * 1.9) * r * 0.5), 0.022, 0.012, 5, 'CastleBanner')
        b.casco([p for h in (0, 0.92) for p in anel(r, h)])


def farol():
    b = bloco('farol')
    y = n6 + 0.24
    for i in range(3):
        q = 3.4 - i * 0.5
        b.k.tijolo(cx - q, y + i * 0.25, cz - q, cx + q, y + (i + 1) * 0.25, cz + q, 'CastleStone' if i % 2 else 'CastleStoneLight', sem='b')
        b.solido(cx - q, y + i * 0.25, cz - q, cx + q, y + (i + 1) * 0.25, cz + q)
    base = y + 0.75
    for sx in (-1, 1):
        for sz in (-1, 1): coluna(b, cx + sx * 1.9, cz + sz * 1.9, base, base + 5.4, 0.3)
    for i in range(4):
        with b.frame(cx, base + 5.4, cz, i * 90): muro(b, (-2.3, 1.95), (2.3, 1.95), 0 - 1.7, 2.5, 0.5, [(2.3, 3.2, -1.7, 0.2, 'ogiva')], fora='castelo', dentro='castelo', seed=430 + i, base=True, pontas=(0.0, 0.0))
    piramide(b, cx - 2.2, cx + 2.2, cz - 2.2, cz + 2.2, base + 6.2, 7.6, seed=9, bandeira=None)
    b.d.tube((cx, base, cz), (cx, base + 0.9, cz), 0.9, 0.6, 8, 'AgedGold')
    cristal_grande(b, (cx, base + 0.6, cz), (cx + 0.3, base + 5.6, cz + 0.2), 0.8, ('LumeBlue', 'LumeCyan', 'LumeCyan', 'LumeWhite'), 'LumeWhite', 7, 3, vivo=1.0)
    for i in range(4): cristal_grande(b, (cx + math.cos(i * 1.6) * 0.5, base + 0.6, cz + math.sin(i * 1.6) * 0.5), (cx + math.cos(i * 1.6) * 1.2, base + 2.4 + i * 0.4, cz + math.sin(i * 1.6) * 1.2), 0.28, ('LumeBlue', 'LumeCyan', 'LumeCyan', 'LumeWhite'), 'LumeWhite', 5, 30 + i, vivo=1.0, solido=False)
    luz(b, cx, base + 4.4, cz, 'LumeCyan', 34, 3.2, 0.03, 0.4)
    som(b, cx, base + 2, cz, 'CrystalHum', 20, 0.4)
    som(b, cx - 4, y + 1.6, cz + 4, 'TowerWind', 18, 0.45)
    for sx, sz in ((-1, -1), (-1, 1), (1, -1)): braseiro(b, cx + sx * 6.4, y, cz + sz * 6.4, 1.0, 11)
    caixa(b, cx - 6.6, y, cz - 0.6, 90, 'nobre')
    posto(b, cx, y, cz + 5.6, 0, 'capitao_oco', 12)
    for sx in (-1, 1): posto(b, cx + sx * 5.4, y, cz - 5.4 if sx < 0 else cz - 3.0, 180 if sx < 0 else 90, 'arqueiro_oco', 12)
    caixa_mer(b, cx + 4.3, y, cz + 0.6, 80), papel(b, cx + 4.3, y + 0.52, cz + 0.6, 60, 'abismo_farol')
    banqueta(b, cx + 4.4, y, cz + 1.7), caneco(b, cx + 4.25, y + 0.51, cz + 0.25, 'HollowSteel')


def ponte_menagem():
    b = bloco('menagem')
    za, zc = aposentos[2] - 0.35, cz + meia + 0.1
    x = -22.0
    L = za - zc
    for s in (-1, 1): muro(b, (x + s * 1.35, zc) if s < 0 else (x + 1.35, za), (x + s * 1.35, za) if s < 0 else (x + 1.35, zc), n1 - 2.4, 6.2, 0.4, [(L / 2, L - 1.0, n1 - 2.4, n1 - 0.6, 'arco')] + ([(L * 0.3, 1.0, n1 + 1.0, n1 + 2.8, 'vazia'), (L * 0.7, 1.0, n1 + 1.0, n1 + 2.8, 'vazia')] if s < 0 else [(za + 32.1, 1.4, n1, n1 + 2.5, 'arco')]), fora='castelo', dentro='sala', seed=440 + s, base=True)
    laje(b, x - 1.4, x + 1.4, zc - 1.5, za + 0.8, n1, 0.4, 'CastleStoneDark', piso='lajota')
    telhado(b, x - 1.6, x + 1.6, zc, za, n1 + 3.8, 1.9, 'z', beiral=0.25, seed=3, ponta=False)
    luz(b, x, n1 + 3.2, (za + zc) / 2, 'TorchGlow', 8, 1.5, 0.1)
    for i in range(3): b.k.tijolo(cx + meia + 0.9 - i * 0.35 + 0.2, alto + i * 0.2, cz - 3.4, cx + meia + 1.4 - i * 0.35 + 0.2, alto + (i + 1) * 0.2, cz + 0.2, 'CastleStoneLight', sem='b')
    b.casco([(cx + meia - 0.2 + dx, y, cz - 1.6 + s * 1.7) for s in (-1, 1) for y, dx in ((alto, 2.0), (nobre, 0.6), (alto, 0), (nobre, 0))])
    for s in (-1, 1): tocha(b, cx + meia + 0.02, nobre + 2.6, cz - 1.6 + s * 2.2, 90, 10)


def torre_():
    cascos()
    recheio()
    ponte_menagem()


vistas = {
    'm_guarda': ((cx + 4.6, nobre + 1.7, cz + 4.4), (cx - 3, nobre + 1.6, cz - 3), 16), 'm_armas': ((cx + 4.8, n1 + 1.7, cz + 4.6), (cx - 3, n1 + 1.6, cz - 3), 16), 'm_quartos': ((cx + 4.8, n2 + 1.7, cz + 4.4), (cx - 3, n2 + 1.4, cz - 3), 16),
    'm_tesouro': ((cx + 4.6, n3 + 1.7, cz + 4.4), (cx - 4, n3 + 1.0, cz - 2), 17), 'm_conselho': ((cx + 4.8, n4 + 1.7, cz + 4.6), (cx - 2, n4 + 1.6, cz - 2), 16), 'm_mirante': ((cx + 4.9, n5 + 1.7, cz + 5.2), (cx - 3, n5 + 1.0, cz - 2.6), 16),
    'm_farol': ((cx - 5.8, n6 + 2.0, cz + 6.2), (cx + 1, n6 + 4.6, cz - 1), 17), 'm_vista': ((cx, n5 + 1.7, cz + 2.6), (cx + 1, n5 + 0.4, cz + 20), 18), 'm_fora': ((22, alto + 1.7, -52), (cx, 30, cz), 16), 'm_longe': ((60, 30, 40), (cx, 32, cz), 28)}
