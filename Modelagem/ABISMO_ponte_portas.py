from ABISMO_ponte_casas import *



def rampa_ronda(b, x, z, yaw, w=1.7, h=ronda, **op): return escada(b, x, z, yaw, 0, h, w, 'CastleStone', 'CastleStoneDark', (None, 'muro'), **op)


def portao_norte():
    b = bloco('portanorte')
    zc, cx, r, vao, alto, topo1, topo2 = 46.0, 7.5, 3.8, 6.0, 5.8, 12.2, 17.0
    with b.frame(0, 0, zc):
        for s in (-1, 1):
            fs = [dict(furo(0, 0, 0.24, y, y + 1.4, 'seteira'), ang=a) for y in (2.0,) for a in (0, s * 60)]
            fs += [dict(furo(0, 0, 1.4, 0, 2.5, 'porta', folha=True), ang=180), dict(furo(0, 0, 1.2, ronda, ronda + 2.3, 'arco'), ang=-s * 90), dict(furo(0, 0, 1.2, ronda, ronda + 2.3, 'arco'), ang=s * 90)]
            fs += [dict(furo(0, 0, 0.85, ronda + 1.0, ronda + 2.9, 'janela'), ang=0), dict(furo(0, 0, 1.2, topo1 + 0.2, topo1 + 2.4, 'arco'), ang=-s * 90), dict(furo(0, 0, 0.85, topo1 + 1.4, topo1 + 3.2, 'janela'), ang=0), dict(furo(0, 0, 0.85, topo1 + 1.4, topo1 + 3.2, 'janela'), ang=s * 90)]
            torre(b, s * cx, 0, r, 0, topo2, 0.8, 12, furos=fs, fora=[(ronda, 'forte'), (None, 'castelo')], topo='cone_ameias', pe=dict(alto=1.8, sai=0.7, fundo=0.5), frisos=(ronda - 0.4, topo1 - 0.2), bandeira='CastleBanner', seed=200 + s, sai=0.45, h_telhado=8.6)
            escada_torre(b, s * cx, 0, r - 0.82, [0, ronda, topo1 + 0.2], 180 + s * 40, s, 1.35, 12)
        larg, m = vao / 2 + 0.6, 4.0
        for s, za, zy in ((1, m - 0.9, 0), (-1, -m + 0.9, 180)):
            with b.frame(0, 0, za, zy): muro(b, (-larg - 1.7, 0), (larg + 1.7, 0), 0, topo1, 1.0, [dict(c=larg + 1.7, w=vao, lo=0, hi=alto, tipo='portal', larg=0.42, flecha=3.6), dict(c=larg + 1.7 - 1.9, w=0.8, lo=ronda + 1.0, hi=ronda + 3.0, tipo='janela', vidro_dentro='DeepBlue'), dict(c=larg + 1.7 + 1.9, w=0.8, lo=ronda + 1.0, hi=ronda + 3.0, tipo='janela', vidro_dentro='DeepBlue')], fora='forte', dentro='sala', seed=205 + s)
        for s in (-1, 1): muro(b, *(((-larg, -m + 1.4), (-larg, m - 1.4)) if s < 0 else ((larg, m - 1.4), (larg, -m + 1.4))), 0, ronda - 0.35, 0.7, (), fora='castelo', dentro='castelo', seed=208 + s, tampa=False)
        berco(b, -larg + 0.3, larg - 0.3, -m + 1.4, m - 1.4, 2.3, 3.6, 'z', 'CastleStoneDark', 'CastleStone', 8, 2.4)
        laje(b, -larg - 1.6, larg + 1.6, -m + 0.5, m - 0.5, ronda, 0.35, 'CastleStoneDark', piso='laje', seed=71)
        laje(b, -larg - 1.2, larg + 1.2, -m + 0.5, m - 0.5, topo1, 0.35, 'CastleStoneDark', piso='laje', seed=72)
        for zz, vira in ((m - 0.4, 1), (0.4 - m, -1)):
            p = [(-larg - 1.4, zz), (larg + 1.4, zz)][::vira]
            matacaes(b, p, topo1, 0.5, 0.95, 1.0, fechado=False)
            ameias(b, p, topo1 + 0.2, 0.22, 0.45, fechado=False, seed=73)
        rastrilho(b, 0, 0, m - 1.75, 0, vao + 0.2, alto + 0.6, 4.3)
        folhas_portao(b, 0, 0, m - 2.6, 180, vao, alto - 0.3, 88)
        for s in (-1, 1):
            estandarte(b, s * 3.85, topo1 - 1.1, m - 0.4, 0, 1.15, 5.4, seed=9 + s)
            tocha(b, s * 3.9, 2.9, m - 0.4, 0, 12, seed=s + 2)
        escudo(b, 0, topo1 - 2.2, m + 0.03, 0, 1.6)
        lapide(b, ['QUEM LEVA A LUZ PASSA'], 0, 6.72, m + 0.08, 0, 0.3, cor='CastleStone', moldura_='CastleStoneLight', brilha='LumeCyan')
        with b.frame(0, 0, -m, 180): escudo(b, 0, topo1 - 2.5, 0.03, 0, 1.3, 'CastleRoof', 'CastleStoneLight')
        luz(b, 0, 4.4, 0, 'TorchGlow', 10, 1.6, 0.1)
        i = bloco('portanorte1')
        with i.frame(0, 0, zc):
            manivela(i, 0, ronda, 0.8, 0, 3.4)
            for s in (-1, 1): corrente_ferro(i, (s * 1.1, ronda + 1.1, 0.8), (s * 1.1, ronda + 1.1, m - 1.4), 0.24, camada='m')
            suporte_armas(i, -2.8, ronda, -1.9, 0, 1.8, 7)
            for q in range(4): barril(i, 2.0 + 0.7 * (q % 2), ronda, -2.4 + 0.65 * (q // 2), s=0.8, aberto=q == 1)
            caixa(i, 0.6, ronda, -2.25, 0, 'castelo')
            saque(i, -1.6, ronda, 1.9, 0, 'Armory')
            luz(i, 0, ronda + 3.4, -0.6, 'TorchGlow', 9, 1.7, 0.1)
            posto(i, -1.8, ronda, -0.6, 0, 'armadura_oca', 8)
        area('portanorte1', 0, ronda, zc, 9, 4.6, 7)


def cantos_norte():
    b = bloco('muronoroeste')
    pa, pc = (-41.6, 40.6), (-11.0, 45.6)
    lanco_muro(b, pa, pc, seteiras=6, seed=211)
    d = (Vector(pc) - Vector(pa)).normalized()
    nd = Vector((d.y, -d.x))
    base = Vector(pa) + d * 25.5 + nd * (muralha / 2 + 0.95)
    yaw = math.degrees(math.atan2(-d.x, -d.y))
    L = escada(b, base.x, base.y, yaw, 0, ronda, 1.8, 'CastleStone', 'CastleStoneDark', ('muro', None))
    fim = base - d * (L + 0.9)
    laje_pol(b, [(fim + q).to_tuple() for q in (d * 0.95 + nd * 0.95, d * 0.95 - nd * 0.95, -d * 0.95 - nd * 0.95, -d * 0.95 + nd * 0.95)], ronda, 7.2, 'CastleStone')
    fs = [dict(furo(0, 0, 1.4, 0, 2.5, 'porta', folha=True), ang=141), dict(furo(0, 0, 1.2, ronda, ronda + 2.3, 'arco'), ang=81), dict(furo(0, 0, 1.2, ronda, ronda + 2.3, 'arco'), ang=171)]
    fs += [dict(furo(0, 0, 0.24, y, y + 1.4, 'seteira'), ang=a) for y, a in ((2, -39), (2, -9), (2, -99), (ronda + 1.2, -99))] + [dict(furo(0, 0, 0.9, ronda + 1.1, ronda + 2.9, 'janela'), ang=a) for a in (-9, -69)]
    torre(b, -42.6, 40.4, 4.2, 0, 12.4, 0.85, 12, giro=-9, furos=fs, fora='forte', topo='cone', pe=dict(alto=2.2, sai=0.9, fundo=1), frisos=(ronda - 0.4,), seed=221, h_telhado=9.5, bandeira='CastleBanner', musgo=2)
    escada_torre(b, -42.6, 40.4, 3.33, [0, ronda], 200, 1, 1.45, 12, giro=-9)
    pa, pc = (-40.7, 28.4), (-42.0, 36.6)
    lanco_muro(b, pa, pc, seteiras=2, seed=212)
    guarita(b, -40.5, ronda - 0.1, 27.6, 1.5, 2.8, 8, -9, seed=75, pe=3.6, portas=(-9,), janelas=(81, 171, -99))
    b = bloco('muronordeste')
    pa, pc = (11.0, 45.6), (41.6, 40.6)
    lanco_muro(b, pa, pc, seteiras=6, seed=213)
    d = (Vector(pc) - Vector(pa)).normalized()
    nd = Vector((d.y, -d.x))
    base = Vector(pa) + d * 8.2 + nd * (muralha / 2 + 0.95)
    yaw = math.degrees(math.atan2(d.x, d.y))
    L = escada(b, base.x, base.y, yaw, 0, ronda, 1.8, 'CastleStone', 'CastleStoneDark', (None, 'muro'))
    fim = base + d * (L + 0.9)
    laje_pol(b, [(fim + q).to_tuple() for q in (d * 0.95 + nd * 0.95, d * 0.95 - nd * 0.95, -d * 0.95 - nd * 0.95, -d * 0.95 + nd * 0.95)], ronda, 7.2, 'CastleStone')
    fs = [dict(furo(0, 0, 1.4, 0, 2.5, 'porta', folha=True), ang=219), dict(furo(0, 0, 1.2, ronda, ronda + 2.3, 'arco'), ang=-81), dict(furo(0, 0, 1.2, ronda, ronda + 2.3, 'arco'), ang=189)]
    fs += [dict(furo(0, 0, 0.24, y, y + 1.4, 'seteira'), ang=a) for y, a in ((2, 39), (2, 9), (2, 99), (ronda + 1.2, 69), (ronda + 1.2, 9))]
    torre(b, 42.6, 40.4, 4.2, 0, 11.6, 0.85, 12, giro=9, furos=fs, fora='forte', topo='ameias', pe=dict(alto=2.2, sai=0.9, fundo=1), frisos=(ronda - 0.4,), seed=222, musgo=2, chao_topo=False)
    escada_torre(b, 42.6, 40.4, 3.33, [0, ronda, 11.82], 160, -1, 1.45, 12, giro=9)
    piso_redondo(b, 42.6, 40.4, 4.7, 11.82, 0.4, 'CastleStoneDark', 12, r0=3.36, teto='CastleStone', giro=9)
    braseiro(b, 43.6, 11.82, 41.6, 1.3, 13)
    pa, pc = (42.0, 36.6), (40.7, 28.4)
    lanco_muro(b, pa, pc, seteiras=2, seed=214)
    guarita(b, 40.5, ronda - 0.1, 27.6, 1.5, 2.8, 8, 9, seed=76, pe=3.6, portas=(9,), janelas=(-81, 189, 99), bandeira='CastleBanner')


def beirada_norte():
    b = bloco('beiranorte')
    for s in (-1, 1):
        p = [(-39.2, 30.2), (-26.0, 29.6), (-10.0, 30.6)] if s < 0 else [(10.0, 30.6), (26.0, 29.6), (39.2, 30.2)]
        ameias(b, p[::-1], 0.0, 0, 0.5, 0.95, 0.75, 1.6, 0.9, fechado=False, seed=80 + s, falhas=0.12)
        for x in (s * 20, s * 34): braseiro(b, x, 0, 31.9, 1.0, 11, aceso=x != 34)
    for s in (-1, 1):
        r = 2.1
        fs = [dict(furo(0, 0, 1.2, 0, 2.3, 'arco'), ang=0), dict(furo(0, 0, 0.7, 5.2, 6.8, 'janela'), ang=s * 108), dict(furo(0, 0, 0.7, 5.2, 6.8, 'janela'), ang=0), dict(furo(0, 0, 0.22, 2.2, 3.5, 'seteira'), ang=s * 108)]
        torre(b, s * 7.9, 29.6, r, 0, 8.6, 0.5, 10, furos=fs, fora='castelo', topo='cone', pe=dict(alto=1.2, sai=0.5, fundo=4), frisos=(4.4,), seed=230 + s, h_telhado=6.4, bandeira='CastleBanner')
    varal(b, (-5.9, 6.0, 29.6), (5.9, 6.0, 29.6), 7, 0.9, s=1.1)


def quartel():
    b = bloco('quartel')
    x0, x1, z0, z1, f1, h1, t = -37.0, -21.0, 32.2, 39.6, 3.6, 6.6, 0.5
    X0, X1, Z0, Z1 = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2
    fs = [furo(-27.4, Z0, 1.5, 0.05, 2.5, 'porta', folha=True, timpano=True), furo(X1, 35.6, 1.4, 0.05, 2.5, 'porta', folha=True)]
    fs += [furo(x, Z0, 1.1, 1.1, 2.7, 'janela') for x in (-35.0, -31.2, -23.6)] + [furo(X0, 35.9, 1.1, 1.1, 2.7, 'janela')]
    paredes(b, ret(X0, X1, Z0, Z1), 0, f1, t, fs, fora='castelo', dentro='reboco', cunhal=0.75, seed=241, musgo=1.2)
    fs2 = [furo(x, z0 - 0.15, 1.0, f1 + 0.9, f1 + 2.2, 'janela_arco', **madeira) for x in (-34.6, -31.4, -26.4, -23.4)] + [furo(x1 + 0.15, 35.9, 1.0, f1 + 0.9, f1 + 2.2, 'janela_arco', **madeira), furo(-29.0, z0 - 0.15, 1.2, f1 + 0.05, f1 + 2.25, 'porta', folha=True, **madeira)]
    andar_enxaimel(b, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, f1, h1 - f1, fs2, 'reboco_creme', seed=242, passo=1.5)
    laje(b, x0, x1, z0, z1, 0.05, 0.3, 'CastleStoneDark', piso='lajota', seed=81)
    Le = math.ceil((f1 + 0.05) / 0.221 - 1e-6) * 0.28
    laje(b, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, f1 + 0.05, 0.25, 'PlankDark', furos=[(-22.2 - Le, -23.8, z1 - t - 1.7, z1)], piso='tabua', teto='WoodDark', seed=82)
    vigamento(b, x0 + t, x1 - t, z0 + t, z1 - t - 1.75, f1 - 0.2, 'z', 1.7, 0.22, 0.2)
    escada(b, -22.2, z1 - t - 0.85, -90, 0.05, f1 + 0.05, 1.6, 'WoodLight', 'WoodDark', ('madeira', None), 0.28, False, 0.221)
    gradil(b, (-23.8, z1 - t - 1.7), (-22.1 - Le, z1 - t - 1.7), f1 + 0.05, 0.95, 'WoodDark')
    muro(b, (-29.4, z0 + t), (-29.4, z1 - t), 0.05, f1 - 0.25, 0.3, [(2.4, 1.3, 0.05, 2.4, 'arco')], fora='reboco', dentro='reboco', seed=243, tampa=False)
    telhado(b, x0 - 0.3, x1 + 0.3, z0 - 0.3, z1 + 0.3, h1, 4.4, 'x', 'ardosia', 0.5, 'reboco_creme', 0.3, seed=83, dentro='reboco')
    tesouras(b, x0, x1, z0 - 0.3, z1 + 0.3, h1, 4.4, 'x', 2.8)
    chamine(b, -36.0, h1 + 4.4 - 1.1 * 0.4 - 0.03, (z0 + z1) / 2, 1.6, 1.0, 0.8, seed=11)
    varanda(b, -29.0, f1 + 0.05, z0 - 0.3, 180, 2.8, 1.3, teto=False)
    i = bloco('quartel1')
    lareira(i, -36.5, 0.05, 37.4, 90, 2.0, 3.35, 0.75)
    mesa_longa(i, -33.0, 0.05, 35.0, 0, 4.4, 1.1, True, 9, toalha='CastleBannerDark')
    banco(i, -33.0, 0.05, 34.1, 0, 3.8)
    banco(i, -33.0, 0.05, 35.9, 0, 3.8)
    prateleira(i, -32.0, 1.2, z1 - t, 180, 2.2, 2, seed=14)
    barril(i, -30.2, 0.05, 38.4)
    lustre(i, -33.0, 2.55, 35.0, 0.8, 8, 0.2, 10, 1.9)
    saque(i, -33.6, 0.86, 35.0, 0, 'Kitchen', 0.5, 1)
    saque(i, -30.4, 0.05, 33.4, 0, 'Bar')
    suporte_armas(i, -26.0, 0.05, 37.0, 180, 2.0, 5)
    suporte_armas(i, -28.6, 0.05, 36.6, 90, 1.8, 8)
    armadura(i, -22.0, 0.05, 33.2, -60, 1.0, 'alabarda', 'ClothNavy', seed=3)
    escudos_parede(i, -25.4, 1.7, z0 + t, 0, 2)
    lanterna(i, -25.4, 2.35, 35.0, tipo='teto', haste=0.96, alcance=9)
    saque(i, -25.0, 0.05, 33.4, 0, 'Armory')
    area('quartel1', -29, 0.05, 35.9, 16, 3.4, 7.4)
    i = bloco('quartel2')
    for q in range(4): beliche_quartel(i, -35.6 + q * 2.0, f1 + 0.05, z1 - 1.3, 180, 'CastleBannerDark' if q % 2 else 'CastleRoof', seed=q)
    for q in range(3): bau(i, -34.6 + q * 2.0, f1 + 0.05, z1 - 2.75, 180, 0.8)
    mesinha(i, -33.2, f1 + 0.05, 33.8, 0.5, 20, 3)
    armadura(i, -30.6, f1 + 0.05, 36.4, 180, 1.0, tomba=True, pedestal=False, seed=5)
    caixa(i, -36.2, f1 + 0.05, 33.6, 90, 'castelo')
    for x in (-33.4, -25.6): lanterna(i, x, f1 + 2.35, 35.2, tipo='teto', haste=3.74, alcance=9)
    saque(i, -31.5, f1 + 0.05, 35.4, 0, 'Bedroom')
    saque(i, -24.2, f1 + 0.05, 34.0, 0, 'Clothing')
    posto(i, -27.0, f1 + 0.05, 35.4, 180, 'armadura_oca', 7)
    area('quartel2', -29, f1 + 0.05, 35.9, 16.6, 5.5, 8.0)


def arsenal():
    b = bloco('arsenal')
    x0, x1, z0, z1, h, t = 18.6, 34.6, 33.0, 39.6, 4.4, 0.5
    X0, X1, Z0, Z1 = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2
    fs = [furo(X0 + 3.0 + i * 3.7, Z0, 2.7, 0, 3.4, 'arco', ornado=True) for i in range(3)] + [furo(31.8, Z0, 1.0, 1.2, 2.7, 'grade'), furo(X1, 36.2, 1.3, 0.05, 2.4, 'porta', folha='ferro')]
    paredes(b, ret(X0, X1, Z0, Z1), 0, h, t, fs, fora='castelo', dentro='sala', cunhal=0.75, seed=251, musgo=1.2)
    laje(b, x0, x1, z0, z1, 0.05, 0.3, 'CastleStoneDark', piso='laje', seed=91)
    muro(b, (29.6, z1 - t), (29.6, z0 + t), 0.05, h, 0.35, [(2.6, 1.3, 0.05, 2.4, 'porta', )], fora='sala', dentro='sala', seed=252, tampa=False)
    telhado(b, x0, x1, z0, z1, h, 4.0, 'x', 'ardosia', 0.55, 'castelo', t, seed=93)
    tesouras(b, x0 + 0.5, x1 - 0.5, z0 + 0.1, z1 - 0.1, h, 4.0, 'x', 3.0)
    chamine(b, 21.4, 4.25, z1 - t - 0.45, 3.4, 1.0, 0.9, seed=12, vasos=2)
    i = bloco('arsenal1')
    forja(i, 21.4, 0.05, z1 - t, 180, 2.3, True, 4.2)
    bigorna(i, 21.6, 0.05, 36.4, 20)
    barril(i, 23.4, 0.05, 38.4, aberto=True, liquido='AquaShallow')
    suporte_armas(i, 26.4, 0.05, z1 - 0.8, 180, 2.4, 15)
    escudos_parede(i, 26.4, 2.4, z1 - t, 180, 3)
    balcao(i, 24.4, 27.6, 35.2, 35.9, 0.05, 0.95)
    lamina(i, 25.2, 1.08, 35.5, 80, 90, 0, 1.0)
    lamina(i, 26.4, 1.08, 35.6, 100, 90, 0, 0.85, guarda='HollowSteel')
    feno(i, 19.9, 0.05, 34.4, 1.0, 20)
    saque(i, 26.9, 1.0, 35.5, 0, 'Tools', 0.5, 1)
    saque(i, 24.0, 0.05, 37.4, 0, 'Tools')
    posto(i, 24.0, 0.05, 34.6, 180, 'armadura_oca', 10)
    caixa(i, 33.4, 0.05, 38.4, 180, 'nobre')
    caixa(i, 30.6, 0.05, 34.4, 0, 'castelo')
    armadura(i, 33.4, 0.05, 34.0, -45, 1.0, 'machado', 'ClothNavy', seed=8)
    suporte_armas(i, 32.0, 0.05, z1 - 0.8, 180, 1.8, 18)
    lanterna(i, 32.0, 3.0, 36.2, tipo='teto', haste=4.72, alcance=8.5)
    lanterna(i, 25.1, 3.0, 36.3, tipo='teto', haste=4.5, alcance=10)
    saque(i, 32.0, 0.05, 36.6, 0, 'Armory')
    area('arsenal1', 26.6, 0.05, 36.3, 16, 4.4, 6.6, 0, True)


def patio_norte():
    b = bloco('pationorte')
    n = 9
    for i in range(n):
        z0, z1 = 30.5 + i * 3.7, 30.5 + (i + 1) * 3.7
        pavimento(b, -4.0, 4.0, z0, min(63.5, z1), 0.035, 'rua', seed=95 + i)
    for x, z, r in ((-14, 38, 3.0), (13, 36.5, 2.6), (-8.6, 34.5, 2.0)): pavimento(b, x - r, x + r, z - r, z + r, 0.03, 'patio', seed=round(x * 3))
    poco(b, -14.4, 0, 37.6, 1.05)
    boneco_treino(b, 10.4, 0, 35.0, 200)
    boneco_treino(b, 12.6, 0, 34.4, 170)
    alvo(b, 15.6, 0, 40.6, 205)
    suporte_armas(b, 9.2, 0, 41.0, 200, 2.0, 21)
    carroca(b, -11.5, 0, 40.8, 62)
    caixote(b, -17.6, 0, 34.0, 15, 0.9)
    caixote(b, -18.4, 0, 35.0, 40, 0.7)
    barril(b, -17.4, 0, 35.2)
    feno(b, 36.8, 0, 35.0, 1.1, 30)
    feno(b, 37.4, 0, 36.2, 1.0, 75)
    feno(b, 37.0, 0.5, 35.4, 0.95, 50)
    carroca(b, 38.0, 0, 32.4, -80, 'feno', True)
    for x, z in ((-5.2, 36.0), (5.2, 36.0), (-5.2, 52.4), (5.2, 52.4)): lanterna(b, x, 2.62, z, 90 if x < 0 else -90, 'poste', alcance=10, forca=2.0)
    mastro(b, 6.6, 0, 40.6, 8.0)
    mastro(b, -6.6, 0, 40.6, 8.0)
    for x, z, r, s in ((-40, 34, 1.4, 1), (39.5, 38.2, 1.2, 2), (-12.0, 43.4, 1.2, 3), (16.5, 42.6, 1.1, 4)): musgo(b, x, 0, z, r, s)
    telescopio(b, -38.4, 0, 31.0, 200)
    banco(b, -39.3, 0, 34.0, 81, 2.0)
    posto(b, 0, 0, 39.0, 0, 'capitao_oco', 26)
    posto(b, -6.0, 0, 37.0, 0, 'armadura_oca', 18)
    posto(b, -3.0, 0, 52.6, 0, 'lanceiro_oco', 20)
    posto(b, 3.0, 0, 52.6, 0, 'lanceiro_oco', 20)
    posto(b, -26.0, ronda, 43.2, 0, 'arqueiro_oco', 10)
    posto(b, 26.0, ronda, 43.2, 0, 'arqueiro_oco', 10)
    saque(b, 12.0, 0, 41.0, 0, 'Outdoor')
    saque(b, -17.0, 0, 33.0, 0, 'Farm')
    b = bloco('sentinelasnorte')
    for s in (-1, 1):
        sentinela(b, s * 11.6, 0, 57.0, 0, 'espada', 1, 1.0, pedestal=2.0)
        braseiro(b, s * 7.9, 0, 59.6, 1.35, 14)


def portao_sul():
    b = bloco('portasul')
    x, z0, z1, alto2, topo = 7.6, -51.2, -41.0, 13.0, 18.6
    t = 1.3
    X, Z0, Z1 = x - t / 2, z0 + t / 2, z1 - t / 2
    fs = [furo(0, z, 6.0, 0, 5.6, 'portal', larg=0.46, flecha=3.6) for z in (Z0, Z1)]
    for s in (-1, 1):
        fs += [furo(s * X, -48.6, 0.24, 1.4, 2.9, 'seteira'), furo(s * X, -43.4, 0.24, 1.4, 2.9, 'seteira'), furo(s * X, -46.1, 1.2, ronda, ronda + 2.3, 'porta'), furo(s * X, -46.1, 1.0, alto2 + 1.0, alto2 + 3.0, 'janela')]
        fs += [furo(s * 3.85, Z0, 0.9, ronda + 1.2, ronda + 3.4, 'janela'), furo(s * 3.4, Z0, 0.9, alto2 + 1.0, alto2 + 3.2, 'vazia'), furo(s * 3.4, Z1, 0.9, alto2 + 1.0, alto2 + 3.2, 'vazia')]
        if s < 0: fs.append(furo(s * 2.7, Z1, 1.0, ronda + 1.2, ronda + 3.4, 'janela'))
    fs += [furo(0, Z0, 1.3, alto2 + 1.0, alto2 + 3.6, 'vazia')]
    paredes(b, ret(-X, X, Z0, Z1), 0, topo, t, fs, fora=[(ronda, 'forte'), (None, 'castelo')], dentro='sala', cunhal=1.1, seed=261, musgo=2.2, tampa=False)
    talude(b, ret(-x, x, z0, z1), -0.6, 1.5, 0.7, seed=262, abre=[(0, z, 7.2) for z in (z0, z1)])
    for y in (ronda - 0.35, alto2 - 0.35): fita(b, ret(-x, x, z0, z1), y, 0.34, 0.16, 'CastleStoneLight', True, 'd')
    for s, portas in ((-1, [(-49.0, 1.3)]), (1, [(-43.2, 1.3)])):
        a, c = ((-3.55, z0 + t), (-3.55, z1 - t)) if s < 0 else ((3.55, z1 - t), (3.55, z0 + t))
        muro(b, a, c, 0, ronda - 0.35, 0.6, [((z - z0 - t) if s < 0 else (z1 - t - z), w, 0.0, 2.4, 'porta') for z, w in portas], fora='castelo', dentro='castelo', seed=264 + s, tampa=False)
    berco(b, -3.25, 3.25, z0 + t, z1 - t, 2.3, 3.4, 'z', 'CastleStoneDark', 'CastleStoneLight', 8, 2.5)
    for s in (-1, 1): laje(b, *sorted((s * 3.8, s * (x - t))), z0 + t, z1 - t, 0.02, 0.4, 'CastleStoneDark', piso='laje', seed=97 + s)
    ie = x - t
    meio, vira, chega = 3.6, -44.24, -48.4
    laje(b, -ie, ie, z0 + t, z1 - t, ronda, 0.4, 'CastleStoneDark', furos=[(-5.1, -3.82, chega, -45.4)], piso='laje', seed=99)
    escada(b, -5.7, chega, 0, 0.02, meio, 1.2, 'CastleStone', 'CastleStoneDark', (None, 'ferro'), 0.26, False, 0.2245)
    laje(b, -ie, -3.82, vira, z1 - t, meio, 0.35, 'CastleStoneDark', piso='laje', seed=94)
    escada(b, -4.47, vira, 180, meio, ronda, 1.2, 'CastleStone', 'CastleStoneDark', (None, 'ferro'), 0.26, False, 0.2255)
    gradil(b, (-5.1, chega), (-5.1, -45.4), ronda)
    gradil(b, (-5.1, -45.4), (-3.82, -45.4), ronda)
    gradil(b, (-3.82, -45.4), (-3.82, chega), ronda)
    tocha(b, -ie + 0.03, meio + 1.9, -43.2, 90, 8)
    laje(b, -ie, ie, z0 + t, z1 - t, alto2, 0.35, 'PlankDark', furos=[(-2.36, 1.0, -44.05, z1 - t + 0.1)], piso='tabua', teto='WoodDark', seed=100)
    escada(b, 5.2, -43.15, -90, ronda, alto2, 1.7, 'WoodLight', 'WoodDark', ('madeira', None), 0.28, False, 0.215)
    gradil(b, (-2.36, -44.05), (1.0, -44.05), alto2, 0.95, 'WoodDark')
    gradil(b, (1.0, -44.05), (1.0, z1 - t), alto2, 0.95, 'WoodDark')
    vigamento(b, -ie, ie, z0 + t, -44.1, alto2 - 0.35, 'z', 2.2)
    casca = ret(-x, x, z0, z1)
    matacaes(b, casca, topo, 0.6, 1.05, 1.1)
    piramide(b, -x - 0.35, x + 0.35, z0 - 0.35, z1 + 0.35, topo + 0.2, 9.6, 'ardosia', 0.45, 4.6, seed=265, bandeira='CastleBanner')
    for sx in (-1, 1): guarita(b, sx * x, alto2 - 1.2, z0, 1.4, 3.6, 8, 0, seed=77 + sx, pe=3.2, janelas=(180, sx * 90, 180 + sx * -45))
    with b.frame(0, 0, z0, 180):
        rastrilho(b, 0, 0, -2.0, 0, 6.2, 6.4, 4.2)
        folhas_portao(b, 0, 0, -2.9, 180, 6.0, 5.3, 88)
        escudo(b, 0, alto2 - 1.7, 0.04, 0, 1.7)
        for s in (-1, 1):
            estandarte(b, s * 5.2, alto2 - 1.0, 0, 0, 1.3, 5.2, seed=12 + s, rasgado=0.25)
            tocha(b, s * 4.1, 3.0, 0.02, 0, 12, seed=s + 6)
    luz(b, 0, 4.2, -46.1, 'TorchGlow', 10, 1.5, 0.1)
    i = bloco('portasul1')
    manivela(i, 0, ronda, -48.6, 0, 3.4)
    caixa(i, -2.2, ronda, -42.95, 180, 'castelo')
    for q in range(3): barril(i, 1.6 + 0.75 * q, ronda, -42.9, s=0.85)
    suporte_armas(i, 0.2, ronda, z0 + t + 0.4, 0, 1.6, 24)
    luz(i, 0, ronda + 3.6, -46.1, 'TorchGlow', 9.5, 1.7, 0.1)
    posto(i, 1.0, ronda, -45.4, 180, 'armadura_oca', 8)
    saque(i, 2.6, ronda, -44.4, 0, 'Armory')
    area('portasul1', 0, ronda, -46.1, 12.6, 5.4, 7.6)
    i = bloco('portasul2')
    cama(i, -5.2, alto2, -43.4, 0, 1.2, 'ClothNavy', rica=True, seed=9)
    mesa_longa(i, -1.0, alto2, -46.4, 0, 2.6, 1.2, False, 11)
    folhas_soltas(i, -1.0, alto2 + 0.81, -46.4, 0.5, 9, 7)
    castical(i, -0.2, alto2 + 0.8, -46.3)
    for u, yw in ((-1.8, 20), (0.1, -15)): cadeira(i, u, alto2, -47.5, yw)
    estante_livros(i, -5.9, alto2, -47.4, 90, 1.7, 2.3, seed=15, cheio=0.6)
    tapecaria(i, 0, alto2 + 3.6, z1 - t, 180, 2.4, 2.6, 'descida', 'CastleRoofDark')
    armadura(i, 5.6, alto2, -49.2, -40, 1.0, 'lanca', seed=12)
    caixa(i, 2.6, alto2, -49.0, 0, 'castelo')
    saque(i, -1.6, alto2 + 0.81, -46.5, 0, 'Office', 0.5, 1)
    saque(i, -3.4, alto2, -43.2, 0, 'Bedroom')
    luz(i, 0, alto2 + 4.0, -46.1, 'TorchGlow', 10, 1.7, 0.1)
    area('portasul2', 0, alto2, -46.1, 12.6, 9, 7.6)


def muros_sul():
    b = bloco('murosudoeste')
    pa, pc = (-7.8, -46.1), (-35.0, -42.4)
    lanco_muro(b, pa, pc, seteiras=5, seed=271, falhas=0.15)
    d = (Vector(pc) - Vector(pa)).normalized()
    nd = Vector((d.y, -d.x))
    base = Vector(pa) + d * 4.6 + nd * (muralha / 2 + 0.95)
    L = escada(b, base.x, base.y, math.degrees(math.atan2(d.x, d.y)), 0, ronda, 1.8, 'CastleStone', 'CastleStoneDark', (None, 'muro'))
    fim = base + d * (L + 0.9)
    laje_pol(b, [(fim + q).to_tuple() for q in (d * 0.95 + nd * 0.95, d * 0.95 - nd * 0.95, -d * 0.95 - nd * 0.95, -d * 0.95 + nd * 0.95)], ronda, 7.2, 'CastleStone')
    perfil = [(0.0, 11.0), (0.25, 9.4), (0.45, 6.4), (0.62, 4.2), (0.8, 7.6), (1.0, 11.0)]
    fs = [dict(furo(0, 0, 1.4, 0, 2.5, 'porta'), ang=38), dict(furo(0, 0, 1.2, ronda, ronda + 2.3, 'arco'), ang=98), dict(furo(0, 0, 0.24, 2, 3.4, 'seteira'), ang=188), dict(furo(0, 0, 0.24, 2, 3.4, 'seteira'), ang=-112)]
    torre(b, -36.8, -42.0, 4.0, 0, 11.4, 0.85, 12, giro=8, furos=fs, fora='forte', topo='nada', pe=dict(alto=2.2, sai=0.9, fundo=1), seed=272, musgo=2.4, ruina=perfil)
    escada_torre(b, -36.8, -42.0, 3.13, [0, ronda], 150, 1, 1.4, 12, giro=8)
    entulho(b, -41.4, 0, -40.0, 2.2, 14, 0.9, 31)
    pa, pc = (-36.3, -38.3), (-35.0, -28.8)
    lanco_muro(b, pa, pc, seteiras=2, seed=273, falhas=0.4)
    b = bloco('murosudeste')
    pa, pc = (18.4, -45.0), (7.8, -46.1)
    lanco_muro(b, pa, pc, seteiras=2, seed=274)
    pa, pc = (29.5, -43.6), (18.4, -45.0)
    lanco_muro(b, pa, pc, seteiras=0, seed=275, ruina=[(0.0, 0.7), (0.3, 0.4), (0.55, 1.8), (0.75, 4.2), (1.0, 7.2)], fundacao=0)
    pa, pc = (38.0, -39.6), (29.5, -43.6)
    lanco_muro(b, pa, pc, seteiras=1, seed=276, ruina=[(0.0, 5.2), (0.3, 6.4), (0.6, 3.4), (1.0, 0.8)], fundacao=0)
    rampa_entulho(b, 24.4, -41.4, 180, 0, 0.9, 4.6, 3.4, 33)
    entulho(b, 27.6, 0, -47.0, 3.0, 20, 1.1, 34)
    entulho(b, 21.6, 0, -41.2, 1.8, 12, 0.7, 35)
    pa, pc = (38.6, -28.8), (38.0, -39.6)
    lanco_muro(b, pa, pc, seteiras=2, seed=277, falhas=0.2)
    b = bloco('beirasul')
    ameias(b, [(-33.6, -30.2), (-22.0, -29.8), (-10.0, -30.6)], 0.0, 0, 0.5, 0.95, 0.75, 1.6, 0.9, fechado=False, seed=88, falhas=0.3)
    ameias(b, [(10.0, -30.6), (15.6, -30.2)], 0.0, 0, 0.5, 0.95, 0.75, 1.6, 0.9, fechado=False, seed=89, falhas=0.2)
    ameias(b, [(26.4, -29.8), (38.4, -30.2)], 0.0, 0, 0.5, 0.95, 0.75, 1.6, 0.9, fechado=False, seed=90, falhas=0.2)
    for i in range(9): pavimento(b, -4.0, 4.0, -30.5 - (i + 1) * 3.7 if i < 8 else -63.5, -30.5 - i * 3.7, 0.035, 'rua', seed=105 + i)
    for s in (-1, 1):
        fs = [dict(furo(0, 0, 1.2, 0, 2.3, 'arco'), ang=180), dict(furo(0, 0, 0.7, 5.2, 6.8, 'janela'), ang=s * 72), dict(furo(0, 0, 0.7, 5.2, 6.8, 'janela'), ang=180)]
        torre(b, s * 7.9, -29.6, 2.1, 0, 8.6 if s < 0 else 6.4, 0.5, 10, furos=fs, fora='castelo', topo='cone' if s < 0 else 'nada', pe=dict(alto=1.2, sai=0.5, fundo=4), frisos=(4.4,) if s < 0 else (), seed=280 + s, h_telhado=6.4, bandeira='CastleBanner' if s < 0 else None, ruina=None if s < 0 else [(0, 6.0), (0.3, 3.0), (0.5, 4.8), (0.8, 6.2), (1, 6.0)])
    b = bloco('sentinelassul')
    for s in (-1, 1):
        sentinela(b, s * 11.6, 0, -57.0, 180, 'espada', 1, 1.0, pedestal=2.0)
        braseiro(b, s * 7.9, 0, -59.6, 1.35, 14)
