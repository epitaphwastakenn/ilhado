from CIDADELA_planta import *
from CIDADELA_saber import corrimao_madeira, ponte_alta

x0, x1, z0, z1 = aposentos
meio_x, meio_z = -27.0, -15.6


def cascos():
    b = bloco('aposentos')
    t = 0.8
    fachada = [dict(c=x, w=1.5, lo=nobre + 1.2, hi=nobre + 4.8, tipo='janela') for x in (4.4, 10.5, 16.6)]
    fachada += [dict(c=5.2, w=2.0, lo=n1, hi=n1 + 3.4, tipo='ogiva'), dict(c=12.6, w=1.5, lo=n1 + 1.0, hi=n1 + 4.8, tipo='janela'), dict(c=17.2, w=1.5, lo=n1 + 1.0, hi=n1 + 4.8, tipo='janela')]
    muro(b, (x0, z1), (x1, z1), alto - 0.4, 22 - alto + 0.4, t, fachada, fora=[(14.6, 'castelo'), (None, 'paredao')], dentro=[(n1, 'sala'), (None, 'reboco')], seed=301, pontas=(0.4, 0.4))
    leste = [dict(c=9.6, w=1.6, lo=nobre, hi=nobre + 2.7, tipo='porta', folha=True), dict(c=3.0, w=1.5, lo=n1, hi=n1 + 2.6, tipo='arco'), dict(c=17.6, w=1.4, lo=nobre + 2.6, hi=nobre + 5.0, tipo='janela_arco'), dict(c=16.6, w=1.3, lo=n1 + 1.2, hi=n1 + 4.8, tipo='janela'), dict(c=20.2, w=1.3, lo=n1 + 1.2, hi=n1 + 4.8, tipo='janela')]
    muro(b, (x1, z1), (x1, z0), alto - 0.4, 22 - alto + 0.4, t, leste, fora=[(14.6, 'castelo'), (None, 'paredao')], dentro=[(n1, 'sala'), (None, 'reboco')], seed=302, pontas=(0.4, 0.4))
    sul = [dict(c=5.0, w=1.5, lo=n1, hi=n1 + 2.6, tipo='arco'), dict(c=13.0, w=1.4, lo=n1 + 1.2, hi=n1 + 4.8, tipo='janela'), dict(c=17.6, w=1.4, lo=n1 + 1.2, hi=n1 + 4.8, tipo='janela'), dict(c=11.4, w=1.4, lo=nobre, hi=nobre + 2.6, tipo='porta', folha=True), dict(c=18.0, w=1.3, lo=nobre + 3.0, hi=nobre + 5.0, tipo='janela_arco'), dict(c=5.4, w=1.2, lo=nobre + 3.0, hi=nobre + 5.0, tipo='grade')]
    muro(b, (x1, z0), (x0, z0), alto - 0.4, 22 - alto + 0.4, t, sul, fora=[(14.6, 'castelo'), (None, 'paredao')], dentro=[(n1, 'sala'), (None, 'reboco')], seed=303, pontas=(0.4, 0.4))
    oeste = [dict(c=z, w=1.3, lo=nobre + 1.2, hi=nobre + 4.6, tipo='janela') for z in (14.2, 20.2)] + [dict(c=z, w=1.4, lo=n1 + 1.1, hi=n1 + 4.8, tipo='janela') for z in (4.2, 13.6, 18.2)]
    muro(b, (x0, z0), (x0, z1), alto - 0.4, 22 - alto + 0.4, t, oeste, fora=[(14.6, 'castelo'), (None, 'paredao')], dentro=[(n1, 'sala'), (None, 'reboco')], seed=304, pontas=(0.4, 0.4))
    c = ret(x0, x1, z0, z1)
    for i in range(4): cunhais(b, c[i - 1], c[i], c[(i + 1) % 4], alto - 0.3, 21.7, t, 1.1)
    for y in (n1 - 0.5, 21.6): fita(b, c, y, 0.34, 0.2, 'CastleStoneLight', True, 'd', desl=0.4)
    telhado(b, x0 - 0.4, x1 + 0.4, z0 - 0.4, z1 + 0.4, 22.0, 11.0, 'z', oitoes='paredao', dentro='reboco', furos_oitao=[(1, 0, 1.6, 1.4, 4.8, 'janela'), (-1, 0, 1.5, 1.4, 4.4, 'janela')], caibros=4.4, seed=22, t=0.7)
    for z in (-11.0, -21.0): lucarna(b, x0 + 1.4, 23.1, z, -90, 1.4, 1.9, 2.4, seed=int(-z))
    for z in (-14.0, -23.4): chamine(b, x0 + 4.6 if z > -20 else x0 + 2.0, 24.0 + (3.0 if z > -20 else 0), z, 7.0 if z > -20 else 6.0, 1.5, 1.0, seed=int(-z), yaw=90)
    guarita(b, x0 - 0.3, n1 + 0.6, z1 + 0.3, 2.0, 8.4, 8, pe=4.2, e='castelo', bandeira='CastleBanner', janelas=(0, 270, 315, 225), seed=9)
    laje(b, x0 + 0.3, x1 - 0.3, z0 + 0.3, z1 - 0.3, nobre, 0.6, 'CastleStoneDark', [(-20.4, -18.0, -27.4, -19.6)], piso='lajota', seed=7)
    laje(b, x0 + 0.35, x1 - 0.35, z0 + 0.35, z1 - 0.35, n1, 0.36, 'PlankDark', [(-24.6, -17.6, -14.9, -12.7)], teto='WoodDark', lado='WoodDark', piso='tabua', seed=8)
    vigamento(b, x0 + 0.4, x1 - 0.4, z0 + 0.4, z1 - 0.4, n1 - 0.36, 'z', 1.9, 0.3, 0.24)
    laje(b, x0 + 0.35, x1 - 0.35, z0 + 0.35, z1 - 0.35, 22.0, 0.3, 'PlankDark', [(-25.4, -18.4, -17.0, -15.0)], teto='WoodLight', lado='WoodDark', piso='tabua', seed=9)
    escada_ate(b, -25.4, -16.0, 270, n1, 22.0, 1.8, cor='WoodLight', lado='WoodDark', guarda=('madeira', None), piso=0.225, cheia=False)
    corrimao_madeira(b, (-25.4, -14.95), (-18.4, -14.95), 22.0)
    corrimao_madeira(b, (-18.35, -14.95), (-18.35, -17.0), 22.0)
    vigamento(b, x0 + 0.4, x1 - 0.4, z0 + 0.4, z1 - 0.4, 21.7, 'x', 2.2, 0.28, 0.24)
    muro(b, (x0 + 0.4, meio_z), (x1 - 0.4, meio_z), nobre, n1 - nobre - 0.36, 0.5, [(6.4, 2.6, nobre, nobre + 3.6, 'arco'), (14.6, 1.5, nobre, nobre + 2.6, 'porta')], fora='sala', dentro='sala', seed=311, tampa=False)
    muro(b, (-25.6, z0 + 0.4), (-25.6, meio_z - 0.25), nobre, n1 - nobre - 0.36, 0.45, [(7.4, 1.5, nobre, nobre + 2.6, 'porta')], fora='sala', dentro='sala', seed=312, tampa=False)
    muro(b, (x0 + 0.4, meio_z - 2.0), (meio_x, meio_z - 2.0), n1, 5.84, 0.45, [(8.6, 1.4, n1, n1 + 2.5, 'porta', )], fora='nobre', dentro='nobre', seed=313, tampa=False)
    muro(b, (meio_x, z0 + 0.4), (meio_x, z1 - 0.4), n1, 5.84, 0.45, [(4.8, 1.4, n1, n1 + 2.5, 'porta'), (15.6, 1.7, n1, n1 + 2.7, 'arco')], fora='nobre', dentro='nobre', seed=314, tampa=False)
    muro(b, (meio_x, meio_z - 1.6), (x1 - 0.4, meio_z - 1.6), n1, 5.84, 0.45, [(1.3, 1.4, n1, n1 + 2.5, 'porta')], fora='nobre', dentro='nobre', seed=315, tampa=False)
    escada(b, -24.4, -13.8, 90, nobre, n1, 1.9, 'WoodLight', 'WoodDark', ('madeira', None), 0.235, False)
    corrimao_madeira(b, (-24.6, -12.7), (-17.8, -12.7), n1)
    corrimao_madeira(b, (-24.6, -14.9), (-24.6, -12.7), n1)


def terreo():
    b = bloco('cozinha')
    with b.frame(x0 + 0.42, nobre, -21.4, 90): lareira(b, 0, 0, 0, 0, 3.6, 5.8, 1.1, brasao=False)
    caldeirao(b, x0 + 1.0, nobre + 0.35, -21.4, 1.05, tripe=False, cheio='FungusCapDark', corrente=1.6)
    cozinha_forno(b, -33.6, nobre, z0 + 0.42, 0, 2.6)
    mesa_longa(b, -31.0, nobre, -21.2, 90, 4.2, 1.25, posta=False, seed=2)
    rng = random.Random(5)
    for i in range(6): prato(b, -31.0 + rng.uniform(-0.4, 0.4), nobre + 0.81, -22.9 + i * 0.66, 'WoodLight', True, i)
    lamina(b, -30.8, nobre + 0.84, -20.2, 0, 90, 20, 0.36, 0.04, punho='WoodDark', cruz=0.02)
    jarro(b, -31.3, nobre + 0.81, -22.2)
    carnes(b, -31.0, n1 - 0.75, -21.2, 90, 3.0, 8, 3)
    prateleira(b, -28.0, nobre + 1.7, meio_z - 0.26, 180, 2.2, 3, seed=2)
    papel(b, -33.3, nobre + 1.6, meio_z - 0.275, 180, 'abismo_cozinha', 1)
    banco(b, -29.8, nobre, -21.6, 90, 3.6, tomba=True), banco(b, -32.2, nobre, -21.6, 90, 3.6)
    for i, (x, z) in enumerate(((-31.2, -20.9), (-30.8, -21.3), (-31.0, -20.5))): b.m.blob((x, nobre + 0.88, z), (0.2, 0.08, 0.11), ('HayDark', 'WoodLight')[i % 2], 1)
    saco(b, -33.0, nobre, -18.6, 15, 1.3), b.m.tijolo(-32.72, nobre + 0.34, -18.72, -32.6, nobre + 0.54, -18.5, 'ClothNavy')
    prateleira(b, -30.8, nobre + 1.7, z0 + 0.42, 0, 2.2, 3, seed=5)
    for i, (x, z, g, a) in enumerate(((-26.6, -20.4, 0, False), (-26.5, -21.2, 30, True), (-26.6, -18.0, 0, False))): barril(b, x, nobre, z, g, 1.0, aberto=a, liquido='AquaDeep')
    for x, z, d in ((-36.6, -17.0, False), (-36.2, -17.8, True), (-35.6, -16.8, False)): saco(b, x, nobre, z, x * 40, 1.1, deitado=d)
    caixote(b, -28.0, nobre, -26.6, 8, 0.8, aberto=True, coisa='FungusCap')
    banqueta(b, -29.6, nobre, -20.0)
    lustre(b, -31.0, nobre + 4.0, -24.2, 0.8, 6, 0.6, 10, 1.7)
    saque(b, -30.9, nobre + 0.82, -21.6, 0, 'Kitchen', 0.3, 1)
    saque(b, -34.6, nobre, -19.0, 0, 'Kitchen', 0.6)
    saque(b, -28.6, nobre, -17.0, 0, 'Kitchen', 0.5)
    posto(b, -29.2, nobre, -18.4, 180, 'armadura_oca', 12)
    area('cozinha', -31.8, nobre, -21.8, 12.4, 6, 12.4)
    c = bloco('despensa')
    pipas(c, -22.6, nobre, z0 + 1.6, 0, 3, 1.5, 2)
    for i, (x, z) in enumerate(((-24.8, -18.0), (-24.8, -19.0), (-24.7, -21.0))): caixote(c, x, nobre, z, i * 9, 0.85, coisa='HayDark', aberto=i == 1)
    prateleira(c, -21.2, nobre + 1.2, meio_z - 0.26, 180, 2.0, 3, seed=9)
    for i in range(3): saco(c, -21.2 - i * 0.6, nobre, -25.0 + (i % 2) * 0.4, i * 50)
    tocha(c, -24.7, nobre + 2.6, meio_z - 0.27, 180, 8)
    saque(c, -22.4, nobre, -19.6, 0, 'Market', 0.5)
    caixa(c, -24.4, nobre, -24.0, 60, 'castelo')
    corrimao_madeira(c, (-20.55, -27.4), (-20.55, -20.2), nobre)
    area('despensa', -21.2, nobre, -21.8, 8.4, 6, 12.4)
    d = bloco('criados')
    mesa_longa(d, -33.0, nobre, -10.6, 0, 5.4, 1.15, seed=12)
    for s in (-1, 1): banco(d, -33.0, nobre, -10.6 + s * 1.0, 0, 4.8, tomba=s < 0)
    with d.frame(x0 + 0.42, nobre, -10.8, 90): lareira(d, 0, 0, 0, 0, 2.6, 5.4, 0.9)
    lustre(d, -31.6, nobre + 4.2, -10.6, 1.2, 9, 0.3, 13, 2.2)
    armadura(d, -26.4, nobre, z1 - 1.0, 180, 1.05, 'espada', aceso=False)
    armadura(d, -19.0, nobre, z1 - 1.0, 180, 1.05, 'machado', 'ClothNavy', aceso=False, seed=4)
    tapete(d, -30.4, -19.0, -9.6, -7.2, nobre, 'CastleRoof', eixo='x')
    tapecaria(d, -27.2, nobre + 5.0, meio_z + 0.27, 0, 2.6, 2.8, 'castelo', 'CastleBannerDark')
    tocha(d, x1 - 0.42, nobre + 2.8, -8.2, 270, 9)
    saque(d, -32.0, nobre + 0.82, -10.5, 0, 'Kitchen', 0.3, 1)
    saque(d, -22.0, nobre, -7.4, 0, 'Living', 0.6)
    posto(d, -23.6, nobre, -9.0, 90, 'lanceiro_oco', 14)
    posto(d, -29.4, nobre, -8.4, 180, 'armadura_oca', 14)
    area('criados', -27.5, nobre, -10.8, 21, 6, 9.6)


def andar_real():
    b = bloco('quarto')
    cama(b, -36.0, n1, -12.0, 90, 2.3, 'CastleBanner', True, True)
    tapete(b, -34.4, -29.0, -14.0, -10.0, n1, 'CastleRoof', eixo='x')
    with b.frame(-32.4, n1, meio_z - 1.75, 0): lareira(b, 0, 0, 0, 0, 2.6, 5.6, 0.8)
    espelho(b, -28.6, n1, -16.0, -30)
    bau(b, -34.0, n1, -8.0, 90, 1.2, 60, True)
    estante_livros(b, -29.2, n1, z1 - 0.42, 180, 1.6, 2.6, seed=31)
    cadeira(b, -30.6, n1, -15.4, 200, almofada='CastleBanner', alta=True, bracos=True)
    cadeira(b, -34.4, n1, -15.6, 160, almofada='CastleBanner', alta=True, bracos=True, tomba=True)
    quadro(b, x0 + 0.42, n1 + 3.0, -8.4, 90, 1.5, 1.9, 'retrato', 3)
    tapecaria(b, meio_x - 0.24, n1 + 4.8, -9.0, 270, 2.6, 3.0, 'veu', 'CastleRoofDark')
    castical(b, -28.0, n1, -12.6, 5, alto=True, alcance=8)
    lustre(b, -32.2, n1 + 4.0, -11.4, 1.3, 9, 0.7, 13, 2.2)
    cortina(b, -34.0, n1 + 3.7, z1 - 0.45, 180, 0.9, 3.6)
    cortina(b, -31.6, n1 + 3.7, z1 - 0.45, 180, 0.9, 3.6)
    escudos_parede(b, -32.4, n1 + 4.4, meio_z - 1.75, 0, 1)
    caixa(b, -35.4, n1, -15.8, 30, 'nobre')
    papel(b, -30.2, n1 + 0.03, -11.4, 40, 'abismo_quarto')
    saque(b, -33.0, n1, -12.0, 0, 'Bedroom', 0.6)
    saque(b, -29.4, n1, -8.6, 0, 'Clothing', 0.6)
    posto(b, -30.6, n1, -12.6, 90, 'armadura_oca', 10)
    area('quarto', -32.4, n1, -11.8, 10.6, 6, 11)
    c = bloco('banho')
    piscina_real(c, -32.4, n1, -22.6)
    pavimento(c, x0 + 0.4, meio_x - 0.25, z0 + 0.4, meio_z - 2.3, n1 + 0.012, 'xadrez', seed=4)
    for a, e in (((x0 + 0.41, z0 + 0.4), (x0 + 0.41, meio_z - 2.24)), ((meio_x - 0.24, z0 + 0.41), (x0 + 0.4, z0 + 0.41))):
        L = math.dist(a, e)
        with c.frame(a[0], n1, a[1], vento(a, e) + 180, 0, 0):
            c.d.tijolo(-L, 0, 0, 0, 1.25, 0.03, 'CastleRoof', sem='tb')
            c.d.tijolo(-L, 1.25, 0, 0, 1.37, 0.06, 'AgedGold', sem='tb')
            for i in range(int(L / 1.1)): c.d.pol([(-0.55 - i * 1.1 + u, 0.65 + v, 0.036) for u, v in ((-0.22, 0), (0, -0.3), (0.22, 0), (0, 0.3))], 'PlasterSky')
    for x, z, g in ((x0 + 0.85, -26.2, 90), (-29.4, z0 + 0.85, 0), (x0 + 0.85, -19.4, 90)):
        banco(c, x, n1, z, g, 2.0, cor='CastleStoneLight')
        with c.frame(x, n1 + 0.47, z, g):
            for i in range(3): c.m.box((-0.6 + i * 0.55, 0.07 + 0.05 * (i % 2), 0), (0.42, 0.14, 0.28), ('ClothWhite', 'CastleBanner', 'ClothWhite')[i], bevel=0.03)
    for i, (x, z, lume_) in enumerate(((-36.9, -23.4, 7), (-28.0, -26.8, 7), (-29.6, -18.7, 0), (-35.0, -26.9, 0))): velas(c, x, n1, z, 7, 0.32, i, alcance=lume_)
    espelho(c, -31.8, n1, z0 + 0.62, 0, 1.0, 2.1)
    prateleira(c, -31.6, n1 + 1.3, meio_z - 2.24, 180, 2.4, 3, 'pocoes', 4)
    for x in (-34.0, -31.9): cortina(c, x - 0.75, n1 + 4.9, z0 + 0.44, 0, 0.7, 4.6, 'ClothNavy'), cortina(c, x + 0.75, n1 + 4.9, z0 + 0.44, 0, 0.7, 4.6, 'ClothNavy')
    for x, z in ((-36.8, -21.2), (-28.1, -18.6)):
        jarro(c, x, n1, z, 'CastleRoof', 2.4), jarro(c, x + 0.6, n1, z + 0.3, 'RoofTileDark', 1.7)
    for x, z in ((-36.8, -27.0), (-27.9, -25.4)):
        c.m.tube((x, n1, z), (x, n1 + 0.55, z), 0.3, 0.4, 8, 'RoofTileDark', (False, False))
        cogumelos(c, x, n1 + 0.45, z, 0.24, 5, 0.75, int(-x), camada='m')
    armario_real(c, -27.35, n1, -21.6, 270)
    lustre(c, -32.4, n1 + 4.3, -22.6, 0.9, 7, 0.4, 11, 1.7)
    papel(c, -29.4, n1 + 0.75, z0 + 0.85, 10, 'abismo_banho')
    som(c, -32.4, n1 + 1, -22.6, 'PoolEcho', 11, 0.35)
    saque(c, -30.0, n1, -19.4, 0, 'Bathroom', 0.5)
    saque(c, -35.6, n1, -19.0, 0, 'Clothing', 0.5)
    area('banho', -32.4, n1, -22.8, 10.6, 6, 10)
    d = bloco('gabinete')
    escrivaninha(d, -22.0, n1, -24.2, 0, 2.2, 5)
    cadeira(d, -22.0, n1, -25.4, 0, almofada='CastleBanner', alta=True, bracos=True)
    estantes(d, -26.55, -19.8, 90, 3.4, n1, 3.2, seed=41), estantes(d, -26.55, -25.4, 90, 1.7, n1, 3.2, seed=43)
    estantes(d, -21.0, meio_z - 1.85, 180, 3.8, n1, 3.2, seed=42)
    globo(d, -18.6, n1, -19.2, 0.62, 5)
    armila(d, -19.0, n1, -24.6, 0.55)
    tapete(d, -24.6, -19.4, -23.4, -20.0, n1, 'CastleBanner', eixo='x')
    quadro(d, x1 - 0.42, n1 + 2.8, -21.0, 270, 1.6, 2.0, 'veu', 4)
    lustre(d, -22.0, n1 + 4.2, -22.0, 1.1, 8, 0.5, 12, 2.0)
    refletor(d, -18.4, n1, -26.6, 300, 1.9, alcance=9, duplo=False)
    caixa_mer(d, -19.4, n1, -26.8, 12)
    papel(d, -22.3, n1 + 0.82, -24.1, 180, 'abismo_acordo')
    lapide(d, ['NINGUEM CHEGA', 'NINGUEM SAI', 'NADA ACABA', 'ATE A PEDRA E NAO ALEM'], -22.0, n1 + 0.4, -24.2 + 0.3, 0, 0.046, 1.3, 'AgedGold', 'Soot', 'AgedGoldDark')
    caixa(d, -18.4, n1, -22.8, 270, 'castelo')
    saque(d, -21.4, n1 + 0.82, -24.3, 0, 'Office', 0.3, 1)
    posto(d, -20.4, n1, -20.6, 0, 'capitao_oco', 10)
    area('gabinete', -22.1, n1, -22.6, 9.6, 6, 10)
    e = bloco('antecamara')
    for x in (-25.6, -22.8, -20.0): armadura(e, x, n1, z1 - 1.0, 180, 1.05, ('alabarda', 'lanca', 'espada')[int(-x) % 3], ('CastleBanner', 'ClothNavy')[int(-x) % 2], aceso=False, seed=int(-x))
    tapete(e, -26.4, -17.8, -10.4, -8.0, n1, 'CastleBanner', eixo='x')
    estandarte(e, x1 - 0.42, n1 + 5.2, -12.6, 270, 1.1, 3.2, 'CastleRoof')
    estandarte(e, meio_x + 0.24, n1 + 5.2, -9.8, 90, 1.1, 3.6, 'CastleBanner')
    tocha(e, meio_x + 0.24, n1 + 2.8, -8.0, 90, 9)
    tocha(e, x1 - 0.42, n1 + 2.8, -11.4, 270, 9)
    banco(e, -26.0, n1, -11.2, 90, 1.8)
    posto(e, -19.4, n1, -9.2, 90, 'lanceiro_oco', 12)
    posto(e, -24.8, n1, -9.2, 270, 'arqueiro_oco', 10)
    saque(e, -22.6, n1, -11.6, 0, 'Living', 0.5)
    area('antecamara', -22.1, n1, -11.4, 9.6, 6, 10.6)
    f = bloco('sotao')
    for i in range(6): caixote(f, -34.4 + (i % 3) * 1.1, 22.0 + (0.8 if i > 4 else 0), -24.6 + (i // 3) * 1.1, i * 23, 0.85 - 0.04 * i, aberto=i == 2, coisa='ClothNavy')
    bau(f, -31.6, 22.0, -10.4, 40, 1.1), bau(f, -29.9, 22.0, -9.6, 200, 1.0, 60)
    for x, z, g in ((-34.6, -17.0, 0), (-21.2, -20.0, 90), (-31.0, -26.0, 10)): teia(f, x, 24.2, z, g, 1.6)
    for i in range(4): quadro(f, -20.6 + i * 0.14, 22.75, -24.8 + i * 0.1, 200 + i * 5, 1.2 - i * 0.1, 1.5 - i * 0.12, ('retrato', 'veu')[i % 2], i, 0)
    armadura(f, -23.0, 22.0, -25.6, 70, 1.05, 'espada', 'ClothNavy', aceso=False, pedestal=False, tomba=True, seed=4)
    trono(f, -32.4, 22.0, -14.6, 160, 0.8, degraus=0, cristal=None, pano='CastleBannerDark')
    roda(f, -27.4, 22.62, -8.4, 0.62), roda(f, -26.9, 22.06, -9.6, 0.62)
    cama_palha(f, -22.6, 22.0, -11.2, 100, 'CastleBannerDark')
    escrivaninha(f, -24.4, 22.0, -21.4, 160, 1.5, 23), cadeira(f, -24.0, 22.0, -20.0, 210, tomba=True)
    barril(f, -29.4, 22.0, -26.0), barril(f, -28.6, 22.0, -26.4, 30, deitado=True)
    feno(f, -35.0, 22.0, -20.4, 0.8, 20)
    folhas_soltas(f, -25.0, 22.0, -19.0, 1.6, 14, 3)
    velas(f, -24.8, 22.82, -21.5, 4, 0.16, 6, alcance=9), velas(f, -23.4, 22.0, -12.2, 5, 0.2, 9, alcance=7)
    lanterna(f, -30.4, 25.6, -17.0, 0, 'teto', haste=1.2, alcance=11)
    caixa(f, -33.6, 22.0, -12.0, 120, 'castelo')
    papel(f, -24.2, 22.82, -21.3, 160, 'abismo_sotao')
    saque(f, -30.0, 22.0, -15.0, 0, 'General', 0.6), saque(f, -23.0, 22.0, -8.6, 0, 'Bedroom', 0.6)
    area('sotao', -27.5, 22.0, -17, 21, 9, 22)


def piscina_real(b, x, y, z, r=2.1):
    with b.frame(x, y, z):
        n = 8
        anel = lambda q, h: [(math.sin(math.tau * (i + 0.5) / n) * q, h, math.cos(math.tau * (i + 0.5) / n) * q) for i in range(n)]
        for q0, h0, h1, cor in ((r + 0.9, 0, 0.22, 'CastleStone'), (r + 0.45, 0.22, 0.44, 'CastleStoneLight'), (r, 0.44, 0.95, 'CastleStoneLight')):
            a, c = anel(q0, h0), anel(q0, h1)
            for i in range(n): b.m.quad(a[i], a[(i + 1) % n], c[(i + 1) % n], c[i], cor)
            b.m.pol(anel(q0, h1), cor) if h1 < 0.9 else None
            b.casco([p for h in (h0, h1) for p in anel(q0, h)])
        a, c, d = anel(r, 0.95), anel(r - 0.3, 0.95), anel(r - 0.34, 0.6)
        for i in range(n):
            j = (i + 1) % n
            b.m.quad(a[i], a[j], c[j], c[i], 'AgedGold')
            b.m.quad(c[i], c[j], d[j], d[i], 'CastleStone')
        b.mg.pol(anel(r - 0.31, 0.78), 'LumeTeal')
        rng = random.Random(3)
        for i in range(9): b.mg.blob((rng.uniform(-1, 1) * r * 0.55, 0.8, rng.uniform(-1, 1) * r * 0.55), rng.uniform(0.05, 0.11), 'LumeWhite', 0)
        for i in range(4):
            t = math.radians(45 + i * 90)
            coluna(b, math.sin(t) * (r + 0.72), math.cos(t) * (r + 0.72), 0.44, 3.7, 0.17, camada='m', n=8)
        o = [(math.sin(math.radians(45 + i * 90)) * (r + 0.72), math.cos(math.radians(45 + i * 90)) * (r + 0.72)) for i in range(4)]
        for i in range(4):
            p, q = o[i], o[(i + 1) % 4]
            b.m.tube((p[0], 3.78, p[1]), (q[0], 3.78, q[1]), 0.12, None, 4, 'AgedGold', (False, False), False, twist=math.pi / 4)
            m = ((p[0] + q[0]) / 2, (p[1] + q[1]) / 2)
            for u, w in ((p, m), (m, q)):
                f = [(u[0], 3.7, u[1]), ((u[0] + w[0]) / 2, 3.25, (u[1] + w[1]) / 2), (w[0], 3.7, w[1])]
                b.m.tri(*f, 'ClothNavy'), b.m.tri(*f[::-1], 'CastleRoofDark')
        luz(b, 0, 1.9, 0, 'LumeTeal', 10, 2.0, 0.03, 0.6)


def armario_real(b, x, y, z, yaw=0, w=2.0, h=2.7, d=0.7):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tijolo(-w / 2, 0.12, 0, w / 2, h, d, 'WoodDark', sem='t')
        k.tijolo(-w / 2 - 0.08, h, 0, w / 2 + 0.08, h + 0.16, d + 0.08, 'AgedGoldDark', sem='t')
        k.tijolo(-w / 2 - 0.05, 0, 0, w / 2 + 0.05, 0.14, d + 0.05, 'RoofShingleDark', sem='tb')
        for s in (-1, 1):
            k.tijolo(s * w * 0.24 - w * 0.2, 0.3, d, s * w * 0.24 + w * 0.2, h - 0.25, d + 0.03, 'WoodLight', sem='t')
            k.blob((s * 0.09, h * 0.5, d + 0.05), 0.04, 'AgedGold', 0)
        emblema_lume(k, 0, h - 0.02, d + 0.1, 0.2, 'AgedGold')
        b.solido(-w / 2, 0, 0, w / 2, h, d)


def banheira(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        n = 14
        anel = lambda q, h: [(math.cos(math.tau * i / n) * 1.5 * q, h, math.sin(math.tau * i / n) * 0.95 * q) for i in range(n)]
        for (q0, h0), (q1, h1), cor in (((0.86, 0), (1.0, 0.72), 'CastleStoneLight'), ((1.0, 0.72), (0.9, 0.74), 'AgedGold'), ((0.9, 0.74), (0.84, 0.4), 'CastleStone')):
            a, c = anel(q0, h0), anel(q1, h1)
            for i in range(n): b.m.quad(a[(i + 1) % n], a[i], c[i], c[(i + 1) % n], cor)
        b.mg.pol([p for p in reversed(anel(0.88, 0.56))], 'LumeTeal')
        for s in (-1, 1): b.m.blob((s * 1.5, 0.74, 0), 0.12, 'AgedGold', 0)
        for i in range(5): b.mg.blob((math.cos(i * 2.2) * 0.8, 0.6, math.sin(i * 2.2) * 0.45), 0.06, 'LumeWhite', 0)
        b.casco([(p[0], yy, p[2]) for p in anel(1.0, 0) for yy in (0, 0.72)])
        luz(b, 0, 1.3, 0, 'LumeTeal', 8, 1.6, 0.03, 0.6)


def fora():
    b = bloco('aposentos')
    ponte_alta(b, -lado_x - 0.35, x1 + 0.3, -9.0, n1, seed=9)
    b.casco([(x1 + 0.4 + dx, y, -15.6 + s * 1.1) for s in (-1, 1) for y, dx in ((alto, 1.3), (nobre, 0), (alto, 0))])
    for i in range(3): b.k.tijolo(x1 + 0.3, alto + i * 0.2, -16.7, x1 + 1.45 - i * 0.35, alto + (i + 1) * 0.2, -14.5, 'CastleStoneLight', sem='be')
    for i in range(3): b.k.tijolo(-29.5 - (2 - i) * 0.3, alto + i * 0.2, z0 - 1.45 + i * 0.35, -27.3 + (2 - i) * 0.3, alto + (i + 1) * 0.2, z0 - 0.3, 'CastleStoneLight', sem='bf')
    b.casco([(-28.4 + s * 1.2, y, z0 - 0.35 + dz) for s in (-1, 1) for y, dz in ((alto, -1.3), (nobre, 0), (alto, 0))])
    sacada(b, x0 + 5.2, n1, z1 + 0.38, 0, 5.6, 2.2)
    estandarte(b, x0 + 9.0, 20.8, z1 + 0.42, 0, 1.2, 4.6, 'CastleBanner', seed=2)
    hera(b, x0 + 14.8, 21.4, z1 + 0.42, 0, 2.8, 6.8, 12)
    hera(b, x0 - 0.42, 21.0, -12.0, -90, 2.6, 8.0, 13)
    lanterna(b, x1 + 0.42, alto + 3.3, -13.6, 90, alcance=9)


def aposentos_():
    cascos()
    terreo()
    andar_real()
    fora()


vistas = {
    'q_cozinha': ((-26.6, nobre + 1.7, -17.0), (-34.5, nobre + 1.4, -23.6), 17), 'q_criados': ((-20.4, nobre + 1.7, -8.6), (-34, nobre + 1.6, -11.2), 16), 'q_quarto': ((-28.0, n1 + 1.7, -7.4), (-34.6, n1 + 1.4, -13.4), 16),
    'q_banho': ((-28.0, n1 + 1.7, -20.0), (-34.6, n1 + 1.5, -24.6), 16), 'q_gabinete': ((-19.8, n1 + 1.7, -26.8), (-25.6, n1 + 1.3, -19.0), 16), 'q_ante': ((-18.0, n1 + 1.7, -12.0), (-25, n1 + 2.0, -9.4), 16), 'q_sotao': ((-19.6, 23.7, -8.0), (-31, 23.2, -22), 17),
    'q_fora': ((-46, alto + 1.7, 12), (-28, 20, -10), 17), 'q_ante2': ((-26.4, n1 + 1.7, -7.2), (-19, n1 + 2.4, -15.6), 16), 'q_despensa': ((-25.0, nobre + 1.7, -16.6), (-20.8, nobre + 0.9, -25), 18)}
