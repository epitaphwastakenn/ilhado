from ABISMO_afundado_torres import *


def porta_da_mare():
    b = bloco('portamare')
    z, r = 45.4, 3.4
    fs = [dict(furo(0, 0, 1.3, 0, 2.4, 'porta', folha=True), ang=180), dict(furo(0, 0, 1.2, 6.0, 8.3, 'arco'), ang=-90), dict(furo(0, 0, 1.2, 6.0, 8.3, 'arco'), ang=90)]
    fs += [dict(furo(0, 0, 0.24, 2.0, 3.4, 'seteira'), ang=a) for a in (0, 60)] + [dict(furo(0, 0, 0.8, 7.0, 8.8, 'janela'), ang=0), dict(furo(0, 0, 0.8, 7.0, 8.8, 'janela'), ang=180)]
    torre(b, 6.4, z, r, 0, 11.4, 0.75, 12, furos=fs, fora=[(3.0, 'forte'), (None, 'castelo')], topo='ameias', pe=dict(alto=1.7, sai=0.7, fundo=0.6), frisos=(5.6,), seed=901, musgo=2.4, chao_topo=False)
    escada_torre(b, 6.4, z, r - 0.76, [0, 6.0, 11.62], 200, 1, 1.25, 12)
    piso_redondo(b, 6.4, z, r + 0.5, 11.62, 0.4, 'CastleStoneDark', 12, r0=r - 0.72, teto='CastleStone')
    with b.frame(-6.6, 0, z, 262, 6.5):
        fs = [dict(furo(0, 0, 1.4, 0.1, 2.5, 'porta'), ang=-90), dict(furo(0, 0, 0.24, 2.0, 3.4, 'seteira'), ang=60), dict(furo(0, 0, 0.8, 5.6, 7.2, 'vazia'), ang=90), dict(furo(0, 0, 0.8, 5.6, 7.2, 'vazia'), ang=0)]
        torre(b, 0, 0, r, -1.2, 10.4, 0.75, 12, furos=fs, fora=[(3.0, 'forte'), (None, 'castelo')], topo='nada', pe=dict(alto=2.0, sai=0.7, fundo=0.6, abre=[(*ponto_em(0, 0, -90, r), 2.2)]), seed=902, musgo=2.4, ruina=[(0, 10.6), (0.2, 9.0), (0.4, 6.8), (0.55, 8.4), (0.75, 11.4), (1, 10.6)])
        escada_torre(b, 0, 0, r - 0.76, [-0.22, 5.0], 112, 1, 1.25, 12)
        caixa(b, 0.8, 5.0, -1.4, 0, 'castelo')
    muro(b, (-3.4, z), (3.2, z), 0, 9.4, 1.5, [dict(c=3.3, w=4.8, lo=0, hi=5.4, tipo='portao', larg=0.42)], fora='forte', dentro='castelo', seed=903, ruina=[(0, 7.0), (0.3, 8.2), (0.6, 9.6), (1, 9.6)], musgo=2.0)
    with b.frame(0.0, 3.1, z, 0, 0, 9): rastrilho(b, 0, 0, 0, 0, 4.2, 2.9, 0.0)
    for s in (-1, 1): tocha(b, 3.35 * s - 0.1, 2.7, z + 0.8, 0, 10.5, seed=s + 30)
    escudo(b, 0.0, 7.2, z + 0.78, 0, 1.2, inclina=0)
    estandarte(b, 2.7, 8.6, z + 0.76, 0, 0.9, 3.8, rasgado=0.4, seed=33)
    entulho(b, -3.6, 0, z + 3.6, 1.8, 13, 0.9, 904)
    posto(b, -2.0, 0.05, z + 4.4, 0, 'lanceiro_oco', 18)
    posto(b, 2.2, 0.05, z + 4.4, 0, 'armadura_oca', 18)
    posto(b, 6.4 + 1.2, 11.62, z + 2.6, 0, 'arqueiro_oco', 7)
    luz(b, 0, 3.6, z - 1.6, 'TorchGlow', 8, 1.3, 0.1)


def calcada():
    b = bloco('calcada')
    for i in range(4): pavimento(b, -4.4, 4.4, 47.6 + i * 4.0, 47.6 + (i + 1) * 4.0, 0.035, 'rua', seed=910 + i)
    for i in range(6): pavimento(b, -3.4, 3.4, 19.4 + i * 4.2, 19.4 + (i + 1) * 4.2, 0.035, 'lajota', seed=916 + i)
    for s in (-1, 1):
        for k, z in enumerate((51.4, 57.0, 62.6)):
            b.k.tijolo(s * 5.6 - 0.32, -0.6, z - 0.32, s * 5.6 + 0.32, 1.15, z + 0.32, 'CastleStone', sem='b', topo='CastleStoneLight')
            b.solido(s * 5.6 - 0.32, -0.6, z - 0.32, s * 5.6 + 0.32, 1.15, z + 0.32)
            if (k + s) % 3: b.g.blob((s * 5.6, 1.5, z), (0.2, 0.3, 0.2), 'LumeCyan', 0), b.d.tube((s * 5.6, 1.15, z), (s * 5.6, 1.26, z), 0.24, 0.16, 6, 'VerdigrisDark'), luz(b, s * 5.6, 1.7, z, 'LumeCyan', 8.5, 1.6, 0.03, 0.5)
            else: entulho(b, s * 5.6, 1.1, z, 0.3, 3, 0.25, k, monte_=False, solido=False)
            if k: peitoril(b, (s * 5.6, z - 5.2), (s * 5.6, z - 0.4), 0.0, 0.85, falhas=0.45, seed=920 + k + s)
    barco_vivo(b, 11.4, 55.4, 14, 'a', 1.2)
    barco(b, -11.2, agua_y - 0.34, 58.4, -30, 12, 5, 1.0, remos=False)


def patio():
    b = bloco('patio')
    fonte(b, 0, 0.0, 31.0, 3.0, 'CastleStone', 'LumeTeal', 1)
    for x, z, r in ((-6.4, 26.4, 1.5), (5.6, 36.6, 1.8), (8.6, 24.2, 1.2), (-8.4, 38.0, 1.4), (-22, 13.0, 1.6)): poca(b, x, 0.0, z, r, 'AquaDeep', False, round(x + z), 'CavernMossDark')
    arvore_morta(b, -7.6, 34.2, 6.4, 1)
    arvore_morta(b, 9.8, 38.4, 5.2, 2)
    for x, z, yaw in ((-3.8, 24.6, 30), (4.2, 25.0, -40), (-4.6, 38.2, 200)): banco_pedra(b, x, 0, z, yaw)
    for x, z in ((-5.0, 21.4), (5.0, 21.4), (-5.0, 40.0), (5.0, 40.0)): lanterna(b, x, 2.62, z, 90 if x < 0 else -90, 'poste', 'LumeCyan' if z < 30 else 'TorchGlow', 10.5, 2.0)
    estatua(b, 10.6, 0, 31.0, -90, 1.9, 'espada', h_base=1.1, quebrada=True)
    estatua(b, -10.6, 0, 27.4, 90, 1.9, 'lanca', h_base=1.1)
    caixa_mer(b, 8.6, 0, 41.2, 20)
    caixa_mer(b, 9.7, 0, 40.8, -8, 0.9, 0.5, 0.55, 'LabWhite')
    fita_zebrada(b, (-3.6, 0, 20.4), (3.6, 0, 20.4))
    for x, z, r, s in ((-11, 41, 1.8, 1), (12, 28, 1.6, 2), (-9.4, 22.0, 1.4, 3), (14.4, 41, 1.7, 4), (-28, 14, 1.8, 5), (28, 15.6, 1.9, 6)): musgo(b, x, 0, z, r, 930 + s, tufos=8)
    for x, z, s in ((-11.4, 33.6, 1), (12.4, 35.4, 2), (-29.0, 20.4, 3), (29.8, 28.0, 4)): cristais(b, x, 0, z, 0.7, 1.5, 6, cores=('LumeBlue', 'VeilBlue'), nucleo='LumeCyan', seed=940 + s, alcance=7)
    cogumelos(b, -13.4, 0, 39.4, 0.9, 7, 0.55, 945, alcance=5)
    saque(b, -7.2, 0, 24.6, 0, 'Outdoor')
    saque(b, 9.6, 0, 27.2, 0, 'Outdoor')
    posto(b, 0.0, 0.05, 24.0, 0, 'capitao_oco', 24)
    posto(b, 6.8, 0.05, 33.0, 0, 'armadura_oca', 20)


def arvore_morta(b, x, z, h=6.0, seed=1, cor='GhostWood', escura='GhostWoodDark'):
    rng = random.Random(seed * 17)
    k = b.k
    with b.frame(x, 0, z, seed * 70):
        tronco = [(0, -0.2, 0), (0.15, h * 0.22, 0.1), (-0.1, h * 0.45, 0.25), (0.25, h * 0.66, 0.1)]
        k.path(tronco, (0.42, 0.33, 0.27, 0.2), 7, cor)
        for i in range(5):
            a = math.tau * i / 5 + rng.uniform(-0.3, 0.3)
            b.d.path([(0, 0.25, 0), (math.cos(a) * 0.6, 0.05, math.sin(a) * 0.6), (math.cos(a) * 1.3, -0.12, math.sin(a) * 1.3)], (0.2, 0.14, 0.04), 5, escura)
        for i in range(8):
            t = 0.42 + 0.58 * i / 7
            a = i * 2.4 + rng.uniform(-0.4, 0.4)
            y = h * 0.66 * t
            L = h * rng.uniform(0.3, 0.52) * (1.2 - 0.4 * t)
            p0 = (0.1, y, 0.12)
            p1 = (math.cos(a) * L * 0.5, y + L * 0.42, math.sin(a) * L * 0.5)
            p2 = (math.cos(a + 0.25) * L, y + L * 0.62, math.sin(a + 0.25) * L)
            k.path([p0, p1, p2], (0.13, 0.08, 0.02), 5, cor if i % 2 else escura)
            for q in range(2):
                f = 0.55 + 0.4 * q
                c = Vector(p1).lerp(Vector(p2), f)
                comp = rng.uniform(0.5, 1.3)
                b.g.tube(c, c - Vector((0, comp, 0)), 0.012, None, 3, 'LumeTeal', (False, False), False)
                b.g.blob((c.x, c.y - comp, c.z), 0.055, 'LumeCyan', 0)
        b.casco([(sx * 0.3, yy, sz * 0.3) for sx in (-1, 1) for yy in (0, h * 0.6) for sz in (-1, 1)])
    luz(b, x, h * 0.62, z, 'LumeCyan', 7, 1.1, 0.03, 0.4)


def claustro():
    b = bloco('claustro')
    with b.frame(0, 0, -2.4): monta_claustro(b)


def monta_claustro(b):
    x0, x1, z0, z1, h = -28.4, -13.0, 18.6, 34.0, 3.7
    dx, dz = 3.1, 3.1
    ix0, ix1, iz0, iz1 = x0 + dx, x1 - dx, z0 + dz, z1 - dz
    paredes(b, ret(x0, x1, z0, z1), 0, h + 1.4, 0.6, [furo(x1, 26.3, 2.2, 0, 3.0, 'ogiva'), furo(x0, 22.0, 1.2, 1.1, 2.8, 'vazia'), furo(x0, 30.4, 1.2, 1.1, 2.8, 'vazia'), furo(-20.7, z0, 1.5, 0, 2.6, 'porta')], fora='castelo', dentro='sala', cunhal=0.7, seed=951, musgo=1.8, ruinas={2: [(0, 5.1), (0.5, 5.1), (0.75, 2.6), (1, 1.2)], 3: [(0, 1.2), (0.2, 3.0), (0.4, 5.1), (1, 5.1)]})
    laje(b, x0, x1, z0, z1, 0.06, 0.4, 'CastleStoneDark', furos=[(ix0, ix1, iz0, iz1)], piso='lajota', seed=952)
    lados_ = (((ix0, iz1), (ix1, iz1)), ((ix1, iz1), (ix1, iz0)), ((ix1, iz0), (ix0, iz0)), ((ix0, iz0), (ix0, iz1)))
    for k, (a, c) in enumerate(lados_):
        if k == 2: arcada(b, a, c, 0.06, h - 0.1, 5, 1.35, 2.7, 0.42, e='sala', seed=953 + k, ruina=[(0, 3.6), (0.45, 3.6), (0.6, 1.0), (1, 0.6)], capitel=False)
        else: arcada(b, a, c, 0.06, h - 0.1, 5, 1.35, 2.7, 0.42, e='sala', seed=953 + k, capitel=False)
    fora, dentro = [(x0, h + 1.2, z1), (x1, h + 1.2, z1), (x1, h + 1.2, z0), (x0, h + 1.2, z0)], [(ix0 + 0.35, h, iz1 - 0.35), (ix1 - 0.35, h, iz1 - 0.35), (ix1 - 0.35, h, iz0 + 0.35), (ix0 + 0.35, h, iz0 + 0.35)]
    for k in (0, 1, 3):
        a, c, d, e = dentro[k], dentro[(k + 1) % 4], fora[(k + 1) % 4], fora[k]
        agua(b, c, a, e, d, 'ardosia_escura', 0.14, seed=956 + k)
    b.g.pol([(ix0 + 2.6 + math.sin(math.tau * i / 10) * 1.6, 0.05, (iz0 + iz1) / 2 + math.cos(math.tau * i / 10) * 1.6) for i in range(10)], 'LumeTeal')
    cristal_grande(b, ((ix0 + ix1) / 2, -0.5, (iz0 + iz1) / 2), ((ix0 + ix1) / 2 + 0.9, 6.2, (iz0 + iz1) / 2 - 0.5), 0.75, seed=957)
    cristais(b, (ix0 + ix1) / 2 + 1.2, 0, (iz0 + iz1) / 2 + 0.9, 1.1, 2.6, 9, cores=('LumeBlue', 'VeilBlue', 'LumeViolet'), nucleo='LumeCyan', seed=958, alcance=13)
    for x, z, r in ((ix0 + 1.6, iz1 - 1.5, 1.3), (ix1 - 1.4, iz0 + 1.6, 1.4), (ix1 - 1.3, iz1 - 1.4, 1.0)): musgo(b, x, 0.0, z, r, round(x * 5 + z), tufos=9)
    for x, z, yaw in ((x0 + 0.9, 28.0, 90), (-18.0, z1 - 0.9, 180)): banco_pedra(b, x, 0.06, z, yaw)
    tocha(b, x0 + 0.32, 2.2, 25.8, 90, 9, seed=36)
    tocha(b, -17.0, 2.2, z1 - 0.32, 180, 9, seed=37)
    sarcofago(b, x0 + 1.4, 0.06, 20.4, 0, seed=959)
    caixa(b, -15.0, 0.06, 32.6, 180, 'castelo')
    saque(b, -26.6, 0.06, 32.4, 0, 'Church')
    saque(b, -15.0, 0.06, 20.2, 0, 'Farm')
    posto(b, -14.4, 0.06, 24.0, 90, 'armadura_oca', 12)
    hera(b, x1 + 0.33, 4.6, 22.0, 90, 2.6, 3.4, 960)
    hera(b, -24.0, 4.6, z1 + 0.33, 0, 3.0, 3.6, 961)


def cozinha_velha():
    b = bloco('cozinhavelha')
    x0, x1, z0, z1, h, t = 13.4, 27.8, 19.0, 31.4, 4.6, 0.55
    X0, X1, Z0, Z1 = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2
    fs = [furo(X0, 25.2, 1.7, 0.05, 2.8, 'ogiva'), furo(X0, 21.2, 1.2, 1.1, 2.9, 'janela'), furo(X0, 29.2, 1.2, 1.1, 2.9, 'janela'), furo(X1, 22.6, 1.3, 1.1, 2.9, 'quebrada'), furo(X1, 28.0, 1.4, 0.05, 2.5, 'porta', folha=True), furo(20.4, Z1, 1.3, 1.1, 2.9, 'janela'), furo(17.0, Z0, 1.3, 1.1, 2.9, 'vazia')]
    paredes(b, ret(X0, X1, Z0, Z1), 0, h, t, fs, fora='castelo', dentro='sala', cunhal=0.75, seed=971, musgo=1.8)
    laje(b, x0, x1, z0, z1, 0.05, 0.35, 'CastleStoneDark', piso='laje', seed=972)
    muro(b, (22.6, z0 + t), (22.6, z1 - t), 0.05, h, 0.35, [(4.2, 1.4, 0.05, 2.5, 'arco')], fora='sala', dentro='sala', seed=973, tampa=False)
    telhado(b, x0, x1, z0, z1, h, 5.2, 'z', 'telha', 0.5, 'castelo', t, falhas=[(1, 2.6, 4.2, 1.4, 5.2)], seed=974, ponta=False)
    tesouras(b, x0, x1, z0, z1, h, 5.2, 'z', 2.8)
    chamine(b, 17.2, 0.0, z1 - 0.1, 12.4, 2.0, 1.1, seed=31, vasos=2)
    i = bloco('cozinhavelha1')
    lareira(i, 17.2, 0.05, z1 - t, 180, 2.8, 4.0, 1.0, brasao=False)
    caldeirao(i, 17.2, 0.35, z1 - t - 0.6, 1.0, tripe=False, cheio='FungusCap', fogo=False)
    cozinha_forno(i, 20.9, 0.05, z0 + t, 0, 2.2)
    mesa_longa(i, 18.0, 0.05, 25.0, 0, 3.6, 1.2, False, 81)
    for q in range(3): prato(i, 17.0 + 0.8 * q, 0.86, 25.1, 'WoodLight', True, 82 + q)
    jarro(i, 19.3, 0.86, 24.8)
    carnes(i, 18.2, 2.7, 25.2, 0, 2.2, 6, 83)
    prateleira(i, x0 + t, 1.3, 23.0, 90, 1.7, 2, seed=84)
    barril(i, 14.6, 0.05, 20.2)
    barril(i, 15.4, 0.05, 20.0, aberto=True)
    saco(i, 14.6, 0.05, 27.4)
    lanterna(i, 18.0, 2.5, 25.0, tipo='teto', haste=4.92, alcance=10)
    saque(i, 18.6, 0.86, 25.0, 0, 'Kitchen', 0.5, 1)
    saque(i, 15.6, 0.05, 21.8, 0, 'Kitchen')
    caixa(i, 14.6, 0.05, 30.0, 135, 'castelo')
    pipas(i, 25.4, 0.05, 20.4, 0, 3, 1.35, 2)
    for q in range(3): caixote(i, 23.7 + 0.9 * q, 0.05, 30.2, 8 * q, 0.8, aberto=q == 0, coisa='FungusCap')
    for q in range(3): saco(i, 26.8, 0.05, 24.4 + 0.6 * q, 40 * q, 1.0, deitado=q == 1)
    saque(i, 25.0, 0.05, 26.6, 0, 'Market')
    velas(i, 24.6, 0.88, 30.2, 5, 0.16, 85, alcance=6)
    area('cozinhavelha1', 20.6, 0.05, 25.2, 14, 5, 12)


def muralha_da_mare():
    b = bloco('muralhaleste')
    pa, pc = (9.4, 45.2), (28.0, 37.6)
    lanco_muro(b, pa, pc, 6.0, 2.0, 4, seed=981, falhas=0.25)
    torre(b, 29.6, 36.0, 3.8, 0, 9.0, 0.8, 12, giro=22, furos=[dict(furo(0, 0, 1.3, 0, 2.4, 'porta'), ang=232), dict(furo(0, 0, 0.24, 2, 3.4, 'seteira'), ang=22)], fora='forte', topo='nada', pe=dict(alto=2.0, sai=0.8, fundo=1), seed=982, musgo=2.2, ruina=[(0, 6.4), (0.2, 3.4), (0.4, 1.6), (0.6, 4.0), (0.8, 8.8), (1, 6.4)])
    entulho(b, 26.6, 0, 33.4, 2.2, 15, 1.0, 983)
    pa, pc = (30.8, 32.4), (35.4, 13.0)
    lanco_muro(b, pa, pc, 5.4, 1.8, 4, seed=984, ruina=[(0, 5.4), (0.3, 4.6), (0.45, 1.6), (0.6, 0.8), (0.8, 3.0), (1, 1.2)], fundacao=0)
    pa, pc = (35.4, 13.0), (37.4, 1.0)
    muro(b, pa, pc, -7.0, 9.4, 1.8, [], fora=molhado, dentro=molhado, seed=985, ruina=[(0, 8.2), (0.3, 6.4), (0.6, 4.8), (1, 3.0)])
    b = bloco('muralhaoeste')
    pa, pc = (-28.0, 37.6), (-9.6, 45.0)
    lanco_muro(b, pa, pc, 6.0, 2.0, 4, seed=986, ruina=[(0, 2.0), (0.2, 4.2), (0.4, 6.0), (0.6, 5.0), (0.75, 2.4), (1, 6.0)], fundacao=0)
    with b.frame(-29.8, 0, 35.8, 305, 9):
        torre(b, 0, 0, 3.8, -1.6, 9.6, 0.8, 12, furos=[dict(furo(0, 0, 1.4, -0.45, 2.1, 'porta'), ang=150), dict(furo(0, 0, 0.8, 5.4, 7.2, 'vazia'), ang=60), dict(furo(0, 0, 0.8, 5.4, 7.2, 'vazia'), ang=-60)], fora='forte', topo='cone', pe=dict(alto=2.2, sai=0.8, fundo=0.6, abre=[(*ponto_em(0, 0, 150, 3.8), 2.3)]), seed=987, musgo=2.2, h_telhado=8.0)
        escada_torre(b, 0, 0, 2.96, [-0.2, 4.6], 182, 1, 1.3, 12)
        caixa(b, 0.6, 4.6, 1.8, 190, 'castelo')
        saque(b, -0.8, 4.6, 1.2, 0, 'Hunting')
        luz(b, 0, 7.4, 0, 'TorchGlow', 7, 1.4, 0.12)
    pa, pc = (-34.6, 12.6), (-31.0, 32.2)
    lanco_muro(b, pa, pc, 5.4, 1.8, 4, seed=988, falhas=0.2)
    pa, pc = (-37.0, 0.6), (-34.6, 12.6)
    muro(b, pa, pc, -7.0, 9.4, 1.8, [], fora=molhado, dentro=molhado, seed=989, ruina=[(0, 3.6), (0.4, 5.4), (0.7, 8.4), (1, 12.4)])
    entulho(b, -14.6, 0, 41.4, 1.8, 13, 0.9, 990)
