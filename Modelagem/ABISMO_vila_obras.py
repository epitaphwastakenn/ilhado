from ABISMO_casas import *
import ABISMO_meridiano as MER


@casa('vila_capela', 7.6, 17.5, 35.0)
def vila_capela(b, v=0):
    y0, t, x = 0.3, 0.8, 5.2
    nave = [(-x, 6.0), (x, 6.0), (x, -12.0), (3.0, -16.0), (-3.0, -16.0), (-x, -12.0)]
    vit = dict(cores=('LumeBlue', 'LumeCyan', 'TorchGlow', 'LumeViolet', 'VeilBlue'))
    fs = [furo(0, 6.0, 3.2, y0, 4.3, 'ogiva', ornado=False), furo(0, 6.0, 2.6, 4.9, 7.5, 'ogiva', ornado=False)]
    fs += [furo(s * x, z, 1.7, 2.1, 6.5, 'vitral', **vit) for s in (-1, 1) for z in (3.0, -3.0, -8.6)]
    fs += [furo(0, -16.0, 2.0, 1.9, 5.0, 'vitral', **vit), furo(4.1, -14.0, 1.6, 1.9, 5.0, 'vitral', **vit), furo(-4.1, -14.0, 1.6, 1.9, 5.0, 'vitral', **vit), furo(x, -10.9, 1.25, y0, y0 + 2.35, 'porta', folha=True)]
    paredes(b, nave, y0, 8.0, t, fs, fora='castelo', dentro='nobre', cunhal=0.7, musgo=1.2, seed=5)
    fita(b, desloca(horario(nave), 0.0), -0.7, 0.99, 0.22, 'CastleStoneDark', desl=t / 2)
    fita(b, nave, 8.05, 0.3, 0.16, 'CastleStoneLight', True, 'k', desl=t / 2)
    fita(b, nave, 1.55, 0.18, 0.1, 'CastleStoneLight', True, 'd', desl=t / 2)
    laje_pol(b, nave, y0, 0.5, 'CastleStoneDark')
    pavimento(b, -4.8, 4.8, -11.9, 5.6, y0, 'xadrez', seed=3)
    for s in (-1, 1):
        for z in (6.0 - 0.6, 0.0, -6.0, -11.6): contraforte(b, s * (x + t / 2), z, s * 90, -0.5, 7.4, 0.95, 1.35, 2, seed=round(z) + 9)
        for z in (5.35, 0.0, -6.0, -11.7): coluna(b, s * 4.5, z, y0, 5.2, 0.32, feixe=True)
    for z0, z1 in ((0.0, 6.0), (-6.0, 0.0), (-12.0, -6.0)): abobada(b, -4.8, 4.8, z0 if z0 > -12 else -12, min(z1, 5.6), 5.2, 2.85, 'CastleStone', 'CastleStoneLight')
    arco_ = [(u, 5.2 + v) for u, v in curva_arco('ogiva', 9.6, 2.85, 5)]
    base_ = [(-4.8, -12.0), (-4.05, -13.4), (-3.4, -14.6), (-2.75, -15.6), (-1.4, -15.6), (0.0, -15.6), (1.4, -15.6), (2.75, -15.6), (3.4, -14.6), (4.05, -13.4), (4.8, -12.0)]
    linhas = [[Vector((bx + (ax - bx) * s, 5.2 + (ay - 5.2) * math.sin(s * math.pi / 2), bz + (-12.0 - bz) * s)) for (ax, ay), (bx, bz) in zip(arco_, base_)] for s in (0.0, 0.36, 0.7, 1.0)]
    for p, q in zip(linhas, linhas[1:]):
        for i in range(len(p) - 1): b.k.quad(p[i], p[i + 1], q[i + 1], q[i], 'CastleStone' if i % 2 else 'CastleStoneLight')
    telhado(b, -x, x, -12.0, 6.0, 8.35, 6.4, 'z', telhas['ardosia'], 0.55, 'castelo', 0.7, (), (), 5, False, (False, True), 'liso')
    for s in (-1, 1):
        q = [(s * x, 8.3), (s * 3.2, 8.3), (s * 3.2, 8.35 + 2.0 * 6.4 / x)]
        b.k.tri(*[(u, w, 5.97) for u, w in (q if s < 0 else q[::-1])], 'CastleStone')
        b.casco([(u, w, d) for u, w in q for d in (5.7, 6.0)])
    remate(b, 0, 14.7, -12.45, 1.6)
    cumeeira(b, -x, x, -12.0, 6.0, 14.75, 'z', 0.5, (False, True), 'CastleRoof')
    aps = [(x + 0.75, -12.0), (3.4, -16.75), (-3.4, -16.75), (-x - 0.75, -12.0)]
    for i in range(3): agua(b, (aps[i][0], 8.2, aps[i][1]), (aps[i + 1][0], 8.2, aps[i + 1][1]), (0, 13.0, -12.2), (0, 13.0, -12.2), telhas['ardosia'], 0.15, 'forro', True, 6 + i)
    torre_capela(b, y0)
    for i in range(2):
        b.k.tijolo(-3.4 - i * 0.4, 0.0 - i * 0.0, 12.7, 3.4 + i * 0.4, 0.3 - i * 0.15, 13.6 + i * 0.45, 'CastleStoneLight' if i else 'CastleStone', sem='bt')
        b.solido(-3.4 - i * 0.4, 0.0, 12.7, 3.4 + i * 0.4, 0.3 - i * 0.15, 13.6 + i * 0.45)
    c = bloco(b.nome + '_nave')
    c.pilha[:] = b.pilha
    moveis_capela(c, y0)
    return c


def torre_capela(b, y0):
    t, m, z0, z1 = 0.9, 3.2, 6.0, 12.4
    cz = 9.2
    q = ret(-m, m, z0, z1)
    baixo = [furo(0, z1, 2.6, y0, 4.35, 'portal'), furo(-m, 9.2, 0.8, 1.6, 3.4, 'janela', vidro_dentro='DeepBlue')]
    paredes(b, q, y0, 8.7, t, baixo + [furo(0, z1, 2.9, 5.75, 8.65, 'vao'), furo(m, 10.35, 1.25, 4.9, 7.2, 'ogiva', ornado=False)], pula=(2,), fora='castelo', dentro='sala', cunhal=0.9, musgo=1.2, seed=9)
    cantos_rosa(b, 0, 7.2, z1, 1.45, t)
    alto = [furo(m, 10.35, 1.25, 9.0, 11.3, 'ogiva', ornado=False), furo(m, 10.35, 1.25, 13.0, 15.3, 'ogiva', ornado=False)]
    alto += [furo(0, z1, 0.95, 10.1, 11.6, 'janela', vidro_dentro='DeepBlue'), furo(-m, 9.2, 0.95, 10.1, 11.6, 'janela', vidro_dentro='DeepBlue')]
    alto += [furo(0, z1, 2.0, 14.1, 18.4, 'vazia'), furo(-m, 9.2, 2.0, 14.1, 18.4, 'vazia'), furo(0, z0, 2.0, 15.0, 18.4, 'vazia'), furo(m, 8.1, 1.4, 14.1, 18.4, 'vazia')]
    paredes(b, q, 9.0, 11.0, t, alto, fora='castelo', dentro='sala', cunhal=0.9, seed=10)
    fora_ = ret(-m - t / 2, m + t / 2, z0 - t / 2, z1 + t / 2)
    talude(b, ret(-m - t / 2, m + t / 2, z0 + 1.2, z1 + t / 2), -0.8, 1.5, 0.45, abre=[(0, z1 + t / 2, 3.8)], seed=3)
    for y in (9.0, 13.0): fita(b, fora_, y - 0.16, 0.3, 0.14, 'CastleStoneLight', True, 'k')
    laje(b, -m + t / 2, m - t / 2, z0 + 0.3, z1 - t / 2, y0, 0.45, 'CastleStoneDark', piso='xadrez', sem_teto=True)
    for y in (4.9, 9.0, 13.0): laje(b, -m + 0.2, m - 0.2, z0 + (0.2 if y > 5 else 0.0), z1 - 0.2, y, 0.32, 'PlankDark', teto='WoodDark', piso='tabua')
    laje(b, -4.15, 4.15, cz - 4.15, cz + 4.15, 20.4, 0.4, 'CastleStoneDark', teto='CastleStone', piso='laje')
    matacaes(b, fora_, 20.05, 0.55, 1.0, 0.95)
    borda = [(-4.0, cz + 4.0), (4.0, cz + 4.0), (4.0, cz + 2.55)]
    balaustrada(b, borda, 20.4)
    balaustrada(b, [(4.0, cz - 0.1), (4.0, cz - 4.0), (-4.0, cz - 4.0), (-4.0, cz + 4.0)], 20.4)
    balaustrada(b, [(-0.95, 6.12), (0.95, 6.12)], 4.9, cheia=True)
    folhas_portao(b, 0, y0, z1 - 0.3, 0, 2.6, 3.7, -80)
    torre(b, m + 2.2, cz + 1.15, 2.5, 0.0, 23.0, 0.52, 8, furos=[dict(furo(0, 0, 0.2, y, y + 1.2, 'seteira'), ang=a) for y, a in ((2.0, 90), (6.4, 45), (10.6, 90), (15.2, 90), (18.6, 45))] + [dict(furo(0, 0, 1.3, y, y + 2.33, 'ogiva', ornado=False), ang=-90) for y in (4.9, 9.0, 13.0, 20.4)] + [dict(furo(0, 0, 1.25, y0, y0 + 2.3, 'porta', folha=True), ang=0)], topo='cone', h_telhado=5.0, pe=dict(alto=1.5, sai=0.4, fundo=0.8), frisos=(8.84, 12.84), seed=12)
    escada_torre(b, m + 2.2, cz + 1.15, 1.98, [y0, 4.9, 9.0, 13.0, 20.4], sentido=1, porta=[0, -90, -90, -90, -90])
    piso_redondo(b, m + 2.2, cz + 1.15, 2.0, y0, 0.3, 'CastleStoneDark', 12)
    candeia(b, 0, 20.4, cz, 2.3, 6.0, s=1.62, colunas=6)
    cone(b, 0, 26.4, cz, 2.85, 7.8, 6, telhas['ardosia'], 0.4, seed=4, giro=0)
    sino(b, 0, 16.3, cz, 1.05, travessa=5.6)
    som(b, 0, 16.3, cz, 'CastleBell', 260, 0.8)
    for s in (-1, 1):
        estatua(b, s * 2.75, 0, 13.6, 0, 1.25, 'lume', h_base=0.9)
        tocha(b, s * 1.95, 2.7, z1 + 0.47, 0, 11, seed=s + 4)
        estandarte(b, s * 2.35, 12.4, z1 + 0.47, 0, 1.0, 4.2, 'CastleBanner', seed=s + 3)
    lustre(b, 0, 3.1, 9.2, 0.8, 8, 1.1, 8, 1.8)
    luz(b, 0, 15.4, cz, 'TorchGlow', 9, 1.6)
    with interno(b):
        lanterna(b, -0.8, 11.0, cz, 0, 'teto', alcance=7, forca=1.6, haste=1.4)
        lanterna(b, -0.8, 7.0, cz + 0.6, 0, 'teto', alcance=7, forca=1.6, haste=1.3)
    quarto(b, -2.1, 9.0, 7.4, 0, 21, 'ClothBrown')
    escrivaninha(b, -1.6, 9.0, 11.75, 180, 1.4, 9)
    bau(b, 0.7, 9.0, 6.85, 0, 0.9)
    pilha_livros(b, -2.4, 9.0, 10.2, 5, 4)
    banco_capela(b, -1.2, 4.9, 8.4, 180, 2.0)
    leitoril(b, 0.6, 4.9, 7.2, 180)
    saque(b, -2.0, 4.9, 11.0, 135, 'Church', 0.9)
    caixa(b, 2.6, 20.4, cz + 3.2, -135, 'castelo')
    saque(b, -1.6, 13.0, 7.6, 0, 'Church', 0.8)
    sala(b, -0.4, 9.0, cz, 4.0, 4.4, 2, 'Bedroom')


def cantos_rosa(b, x, y, z, r, t):
    n = 16
    p = lambda i, q: (x + math.sin(math.tau * i / n) * q, y + math.cos(math.tau * i / n) * q)
    m = t / 2
    for s, zz in ((1, z + m), (-1, z - m)):
        for i in range(n):
            a, c = p(i, r), p(i + 1, r)
            quina = lambda u, w: (x + (r if u > x + 0.01 else -r if u < x - 0.01 else 0), y + (r if w > y + 0.01 else -r if w < y - 0.01 else 0))
            e = (x + math.copysign(r, a[0] + c[0] - 2 * x), y + math.copysign(r, a[1] + c[1] - 2 * y))
            f = [(a[0], a[1], zz), (c[0], c[1], zz), (e[0], e[1], zz)]
            b.k.tri(*(f if s > 0 else f[::-1]), 'CastleStone')
        for i in range(n):
            a, c = p(i, r), p(i + 1, r)
            if s > 0: b.k.quad((a[0], a[1], z - m), (c[0], c[1], z - m), (c[0], c[1], z + m), (a[0], a[1], z + m), 'StoneBlock')
        for sx in (-1, 1):
            for sy in (-1, 1): b.casco([(px, py, z + k * m) for px, py in ((x + sx * r, y + sy * r), (x + sx * r, y + sy * r * 0.3), (x + sx * r * 0.3, y + sy * r)) for k in (-1, 1)])
    rosacea(b, x, y, z, 0, r)
    b.solido(x - r, y - r, z - 0.06, x + r, y + r, z + 0.06)


def moveis_capela(b, y0):
    tapete(b, -0.95, 0.95, -10.8, 5.2, y0 + 0.014, 'CastleBanner', 'AgedGold')
    for i in range(2):
        b.k.tijolo(-3.9 + i * 0.35, y0, -15.5, 3.9 - i * 0.35, y0 + 0.18 * (i + 1), -11.1 - i * 0.45, 'CastleStoneLight' if i else 'CastleStone', sem='bt')
        b.solido(-3.9 + i * 0.35, y0, -15.5, 3.9 - i * 0.35, y0 + 0.18 * (i + 1), -11.1 - i * 0.45)
    y1 = y0 + 0.36
    altar_lume(b, 0, y1, -14.0, 0, 2.6)
    for s in (-1, 1):
        castical(b, s * 2.2, y1, -13.4, 7, 1.0, True, True, 0.0)
        velas(b, s * 1.9, y1, -14.6, 9, 0.45, 3 + s)
        for z in (3.2, 1.6, 0.0, -1.6, -3.2, -4.8, -6.4, -8.0): banco_capela(b, s * 2.75, y0, z, 0, 3.0, quebrado=s > 0 and z == -8.0)
        estatua(b, s * 4.2, y0, 4.2, -s * 90, 1.0, 'lume', h_base=0.8)
    for z in (3.0, -3.0, -9.0): lustre(b, 0, 4.6, z, 1.15, 10, 3.2, 12, 2.3)
    luz(b, 0, y1 + 2.2, -13.2, 'LumeCyan', 10, 2.0, 0.05, 0.7)
    for i, (px, pz) in enumerate(((-4.2, -4.5), (4.2, -1.5), (-4.2, 1.5))): velas(b, px, y0, pz, 11, 0.4, 20 + i, True, 5.0 if i == 0 else 0)
    mesa_campo(b, 3.7, y0, -7.2, -90, 1.6, 0.7, 0.76, ('papeis', 'lampada'), 5)
    refletor(b, 4.1, y0, -8.8, -125, 1.7, True, alcance=9, forca=1.4)
    caixa_mer(b, 3.6, y0, -5.9, 20)
    sala(b, 0, y0, -3.0, 8.4, 12.0, 5, 'Church')
    saque(b, -3.4, y0, -10.4, 90, 'Church', 0.9)
    saque(b, 1.7, y1 + 0.0, -12.6, 0, 'Church', 0.8)


@casa('casa_mestre', 8.2, 6.0, 15.4)
def casa_mestre(b, v=0):
    y0, y1, y2, t = 0.3, 4.1, 7.4, 0.7
    cx = (-5.6, 5.6, -4.3, 4.3)
    laje(b, *cx, y0, 0.6, 'CastleStoneDark', piso='nobre', sem_teto=True)
    jan = dict(vidro_dentro='DeepBlue')
    fs = [furo(0, 4.3, 1.7, y0, y0 + 2.9, 'portal', folha=False)] + [furo(s * 3.4, 4.3, 1.5, 1.3, 3.3, 'janela', **jan) for s in (-1, 1)] + [furo(q, 4.3, 1.3, 5.0, 6.8, 'janela', **jan) for q in (-3.7, 0.0, 3.7)]
    fs += [furo(-5.6, 0.0, 1.4, 1.3, 3.3, 'janela', **jan), furo(-5.6, 0.0, 1.4, 4.9, 7.0, 'vitral'), furo(5.6, -1.0, 1.2, 1.3, 3.1, 'janela', **jan), furo(5.6, -1.6, 1.2, 5.0, 6.8, 'janela', **jan), furo(-2.6, -4.3, 1.2, 5.0, 6.8, 'janela', **jan), furo(2.8, -4.3, 1.2, y0, y0 + 2.3, 'porta', folha=True)]
    fs += [furo(5.6, 2.7, 1.2, y0, y0 + 2.3, 'ogiva', ornado=False), furo(5.6, 2.7, 1.2, y1, y1 + 2.3, 'ogiva', ornado=False)]
    paredes(b, ret(*cx), y0, y2 - y0, t, fs, fora='castelo', dentro=[(1.5, 'lambri'), (None, 'interno_creme')], cunhal=0.8, musgo=0.7, seed=121)
    fora_ = ret(-5.95, 5.95, -4.65, 4.65)
    fita(b, fora_, -0.6, 0.89, 0.2, 'CastleStoneDark', solido=False)
    for y in (y1 - 0.15, y2 - 0.25): fita(b, fora_, y, 0.26, 0.14, 'CastleStoneLight', True, 'k')
    vao = (-5.2, -3.8, -3.9, 0.3)
    assoalho(b, (-5.35, 5.35, -4.05, 4.05), y1, [vao], 0.3, vigas='x', passo=1.2, seed=5)
    piramide(b, -5.95, 5.95, -4.65, 4.65, y2, 5.4, telhas['ardosia'], 0.5, 3.6, 7)
    for q in (-2.6, 2.6): trapeira(b, q, y2 + 1.1, 4.15, 0, 4.9 / 5.4, 1.35, 1.4, e='ardosia', fora='castelo', cor='CastleStoneLight', seed=5)
    laje(b, -5.3, 5.3, -4.0, 4.0, y2 + 0.06, 0.2, 'PlankDark', teto='PlankDark')
    chamine(b, -4.4, y2 + 1.2, -2.6, 5.2, 1.3, 0.9, estilo('castelo', fiada=0.5), 0, 2)
    b.marca('fumaca', '', -4.4, y2 + 7.0, -2.6, 0, 0.6, 5)
    torre(b, 7.2, 2.7, 2.35, 0.0, 13.4, 0.55, 8, furos=[dict(furo(0, 0, 0.9, y, y + 1.5, 'janela', **jan), ang=a) for y, a in ((1.6, 45), (5.3, 90), (8.6, 45), (8.6, 135), (11.0, 90), (11.0, 0), (11.0, 180), (11.0, -90))] + [dict(furo(0, 0, 1.25, y, y + 2.33, 'ogiva', ornado=False), ang=-90) for y in (y0, y1)], topo='cone', h_telhado=5.6, pe=dict(alto=1.4, sai=0.4, fundo=0.8), frisos=(3.95, 7.2, 10.2), bandeira='CastleBanner', seed=14)
    piso_redondo(b, 7.2, 2.7, 1.82, y0, 0.4, 'CastleStoneDark', 12)
    escada_torre(b, 7.2, 2.7, 1.82, [y0, y1, 10.4], sentido=1, porta=[-90, -90, 90])
    for i in range(2):
        b.k.tijolo(-1.7 - i * 0.35, 0.0, 4.6, 1.7 + i * 0.35, 0.3 - i * 0.15, 5.5 + i * 0.4, 'CastleStoneLight' if i else 'CastleStone', sem='bt')
        b.solido(-1.7 - i * 0.35, 0.0, 4.6, 1.7 + i * 0.35, 0.3 - i * 0.15, 5.5 + i * 0.4)
    folhas_portao(b, 0, y0, 4.2, 0, 1.7, 2.45, -82)
    for s in (-1, 1):
        lanterna(b, s * 1.45, 2.5, 4.65, 0, 'parede', alcance=9, forca=1.9)
        estandarte(b, s * 1.85, 6.9, 4.67, 0, 0.85, 3.0, 'CastleBanner', seed=s + 2)
    mesa_longa(b, 0.9, y0, -0.2, 0, 5.2, 1.3, True, 21, toalha='CastleBanner')
    for q in (-1.2, 0.2, 1.6, 3.0):
        for s in (-1, 1): cadeira(b, q, y0, -0.2 + s * 1.05, 0 if s < 0 else 180, almofada='CastleBanner')
    cadeira(b, 4.1, y0, -0.2, -90, almofada='CastleBanner', alta=True, bracos=True)
    lareira(b, 0.2, y0, -3.95, 0, 2.6, 3.4, 0.7)
    armadura(b, -4.9, y0, 3.5, 135)
    armadura(b, 4.7, y0, -3.5, -45, arma='lanca', capa='ClothNavy')
    estante_livros(b, -1.9, y0, -3.75, 0, 1.4, 2.7, seed=9)
    lustre(b, 0.9, y0 + 2.1, -0.2, 1.1, 10, 0.5, 11, 2.2)
    escada(b, -4.5, 1.2, 180, y0, y1, 1.35, 'WoodLight', 'WoodDark', ('madeira', None), 0.27, True)
    guarda_dentro(b, [(vao[1], vao[2]), (vao[1], vao[3])], y1)
    guarda_dentro(b, [(vao[1], vao[3]), (vao[0] - 0.1, vao[3])], y1)
    cama(b, 3.9, y1, -2.6, 0, 1.9, 'CastleBanner', True, True)
    tapete(b, 1.2, 3.4, -0.6, 2.6, y1 + 0.012, 'CastleRoof', 'AgedGold')
    escrivaninha(b, -1.2, y1, 2.0, 180, 1.9, 23)
    cadeira(b, -1.2, y1, 1.1, 0, almofada='CastleBanner', alta=True, bracos=True)
    estante_livros(b, -0.6, y1, -3.8, 0, 2.0, 2.6, seed=10, escada_=True)
    armila(b, -4.3, y1, 2.9, 0.6)
    quadro(b, 1.4, y1 + 1.9, -3.93, 0, 1.0, 1.3, 'retrato')
    bau(b, 5.0, y1, 0.9, -90, 1.1)
    lustre(b, 0.6, y1 + 2.2, 0.4, 0.9, 8, 0.5, 10, 2.0)
    telescopio(b, 6.9, 10.4, 3.2, 70, 20, 0.9)
    pilha_livros(b, 6.4, 10.4, 1.8, 5, 7, True)
    luz(b, 7.2, 12.2, 2.7, 'TorchGlow', 6, 1.4)
    sala(b, 0.8, y0, 0.4, 8.4, 6.0, 4, 'Living')
    sala(b, 1.0, y1, 0.6, 7.6, 6.0, 4, 'Office')
    saque(b, 4.6, y0, 3.3, -135, 'Office', 0.9)
    caixa(b, 2.0, y1, -3.7, 0, 'vila')
    saque(b, 7.9, 10.4, 2.0, -60, 'Office', 0.8)


@casa('vila_estalagem', 8.4, 6.6, 14.0)
def vila_estalagem(b, v=0):
    y0, y1, t = 0.15, 4.05, 0.55
    cx = (-7.2, 7.2, -5.0, 5.0)
    base_pedra(b, cx, t)
    venez = 'CastleBannerDark'
    volume_pedra(b, cx, y0, y1 - y0 - 0.3, t, [V('f', 0.0, 2.1, 0, 2.5, 'porta', degrau=0.15, luz_=0, pedra_=True)] + [V('f', q, 1.3, 1.0, 2.5, venez=venez if abs(q) > 4 else None, flor=abs(q) > 4) for q in (-5.3, -2.9, 2.9, 5.3)] + [V('e', -2.6, 1.0, 1.0, 2.3), V('e', 2.8, 1.0, 1.0, 2.3), V('d', -2.8, 0.9, 1.1, 2.2), V('t', 5.0, 1.2, 0, 2.3, 'porta', degrau=0.15, luz_=1), V('t', -3.4, 0.9, 1.4, 2.4)], seed=131)
    cy = cresce(cx, 0.6, 0.15, 0.2, 0.2)
    vazio, sobe = (-3.3, 3.3, 0.1, 3.5), (-6.9, -5.55, -2.9, 1.3)
    with interno(b): laje(b, *cresce(cy, 0.13, 0.13, 0.13, 0.13), y1, 0.28, 'PlankDark', [vazio, sobe], 'WoodDark', 'WoodDark', piso='tabua', seed=8)
    for z in (0.0, 3.6): b.m.tijolo(-7.0, y1 - 0.58, z - 0.14, 7.0, y1 - 0.28, z + 0.14, 'WoodDark')
    for q in (-3.4, 3.4): b.m.tijolo(q - 0.12, y1 - 0.5, 0.0, q + 0.12, y1 - 0.28, 3.6, 'WoodDark')
    for q in (-3.4, 3.4):
        for z in (0.0, 3.6):
            b.m.tijolo(q - 0.15, y0, z - 0.15, q + 0.15, y1 + 2.5, z + 0.15, 'WoodDark', sem='bc')
            b.solido(q - 0.15, y0, z - 0.15, q + 0.15, y1 + 2.5, z + 0.15)
            for s in (-1, 1): b.m.tube((q + s * 0.1, y1 - 1.25, z), (q + s * 0.75, y1 - 0.55, z), 0.08, None, 4, 'WoodDark', (False, False), twist=math.pi / 4)
    vigamento(b, -7.0, 7.0, -4.8, -0.2, y1 - 0.28, 'z', 1.4, 0.2, 0.17, 'RoofShingleDark', 'm')
    cachorros(b, cresce(cx, 0.27), 'f', y1 - 0.28, 0.42, 0.9)
    maos(b, cx, 'f', y1 - 0.28, 0.55, (0.3, 5.6, 8.8, 14.1), t=0.27)
    cima = [V('f', q, 1.0, 0.95, 2.15, venez=venez, flor=abs(q) > 5) for q in (-5.9, -3.6, 3.6, 5.9)] + [V('f', 0.0, 1.5, 0.0, 2.2, 'porta', luz_=1), V('e', -3.2, 0.95, 0.95, 2.1), V('e', 2.2, 0.95, 0.95, 2.1), V('d', -3.2, 0.95, 0.95, 2.1), V('d', 2.2, 0.95, 0.95, 2.1), V('t', -3.8, 0.95, 0.95, 2.1), V('t', 0.0, 0.95, 0.95, 2.1), V('t', 4.4, 0.95, 0.95, 2.1)]
    volume_enxaimel(b, cy, y1, 2.7, 0.26, cima, 'reboco_creme', seed=33, baixo='xo^o', cima='/|\\|', passo=1.5)
    galeria(b, cresce(cy, 0.13), 'f', y1, 4.6, 10.2, 1.5, h=2.4)
    for q in (-2.6, 2.6):
        b.k.tijolo(q - 0.11, 0, 6.75, q + 0.11, y1 - 0.16, 6.97, 'WoodDark', sem='bc')
        b.solido(q - 0.11, 0, 6.75, q + 0.11, y1 - 0.16, 6.97)
    cobertura(b, cy, y1 + 2.7, 5.9, 'x', 'telha', 0.6, reboco='reboco_creme', seed=33, janela_oitao=(0.9, 1.1, 2.3), caibros=2.9)
    for q in (-4.4, 0.0, 4.4): trapeira(b, q, y1 + 3.85, 4.75, 0, 5.3 / 5.9, 1.45, 1.5, 0.85, e='telha', seed=11)
    chamine_casa(b, 7.55, 1.8, 0.0, 14.2, 1.7, 1.0, yaw=90, seed=5)
    chamine_casa(b, 5.4, -4.3, y1, 13.0, 1.1, 0.8, seed=6, teto=y1 + 3.6)
    placa_loja(b, 3.6, 3.35, 5.3, 0, 'caneca', 1.6, braco=1.5)
    lareira(b, 6.9, y0, 1.8, -90, 2.4, 3.4, 0.75)
    gato(b, 5.2, y0 + 0.02, 1.4, 130, 'MushroomCream', 'EyeWhite', False, 'm')
    b.m.tijolo(-2.6, y0, -2.35, 3.0, y0 + 1.05, -1.75, 'WoodDark', sem='b', topo='PlankLight')
    b.m.tijolo(-2.7, y0 + 1.05, -2.45, 3.1, y0 + 1.12, -1.65, 'WoodLight')
    for i in range(6): b.m.tijolo(-2.5 + i * 0.92, y0 + 0.15, -1.75, -1.75 + i * 0.92, y0 + 0.9, -1.72, 'PlankDark', sem='t')
    b.solido(-2.7, y0, -2.45, 3.1, y0 + 1.12, -1.65)
    pipas(b, -1.4, y0, -4.2, 0, 3, 1.3, 2, 4)
    prateleira(b, 1.7, y0 + 1.0, -4.7, 0, 2.6, 3, 'pocoes', 31)
    for i, q in enumerate((-1.9, -0.6, 0.9, 2.2)): caneco(b, q, y0 + 1.12, -2.0, ('HollowSteel', 'WoodDark')[i % 2], 1.1)
    for i, q in enumerate((-1.8, -0.7, 0.4, 1.5, 2.6)): banqueta(b, q, y0, -1.25, 0.7, seed=i)
    with interno(b):
        muro(b, (3.4, -4.75), (3.4, -0.6), y0, y1 - y0 - 0.3, 0.2, [(1.55, 1.2, y0, y0 + 2.2, 'vao')], fora='interno_creme', dentro='interno_creme', seed=3)
        muro(b, (3.4, -0.6), (6.95, -0.6), y0, y1 - y0 - 0.3, 0.2, [(1.9, 1.4, y0 + 1.1, y0 + 2.1, 'vao')], fora='interno_creme', dentro='interno_creme', seed=4)
    cozinha_forno(b, 5.4, y0, -4.0, 0, 2.2)
    mesa_longa(b, 5.5, y0, -1.8, 0, 2.0, 0.8, False, 32)
    cesto(b, 5.0, y0 + 0.8, -1.8, 'cogumelo', 0.9, 8)
    carnes(b, 5.4, y0 + 2.7, -2.4, 0, 2.2, 5, 3)
    for q in (4.35, 6.45): amarra(b, (q, y0 + 2.7, -2.4), (0, 1, 0))
    mesa_redonda(b, -1.6, y0, 1.2, 0.72, seed=41, bancos=4)
    mesa_redonda(b, 1.6, y0, 2.6, 0.72, seed=42, bancos=4)
    mesa_redonda(b, 4.4, y0, 1.6, 0.66, seed=43, bancos=3)
    jogo_cartas(b, 1.6, y0 + 0.77, 2.6)
    mesa_longa(b, -1.8, y0, 3.7, 0, 3.4, 0.95, True, 33)
    for z in (2.95, 4.45): banco(b, -1.8, y0, z, 0, 3.2)
    b.m.tijolo(4.5, y0, 3.0, 6.9, y0 + 0.32, 4.7, 'PlankDark', sem='b', topo='WoodLight')
    b.solido(4.5, y0, 3.0, 6.9, y0 + 0.32, 4.7)
    banqueta(b, 5.7, y0 + 0.32, 3.8, 0.55)
    alaude(b, 5.75, y0 + 0.88, 3.8, 20, -8, 14)
    lustre(b, 0.0, y0 + 3.5, 1.8, 1.45, 12, 3.6, 15, 2.6, dois=True)
    lanterna_dentro(b, 0.2, y0 + 2.35, -3.2, alcance=8, forca=1.8)
    escada_casa(b, -6.25, 2.55, 180, y0, y1, 1.3, ('madeira', None))
    guarda_dentro(b, [(vazio[0], vazio[2]), (vazio[1], vazio[2]), (vazio[1], vazio[3]), (vazio[0], vazio[3]), (vazio[0], vazio[2])], y1)
    guarda_dentro(b, [(sobe[1], sobe[2] + 0.2), (sobe[1], sobe[3]), (sobe[0], sobe[3])], y1)
    with interno(b):
        muro(b, (-5.3, -1.35), (7.2, -1.35), y1, 2.7, 0.18, [(1.1, 1.1, y1, y1 + 2.15, 'vao'), (5.2, 1.1, y1, y1 + 2.15, 'vao'), (9.6, 1.1, y1, y1 + 2.15, 'vao')], fora='interno_creme', dentro='interno', seed=6)
        for q in (-5.3, -1.9, 2.1): muro(b, (q, -5.0), (q, -1.35), y1, 2.7, 0.18, [], fora='interno', dentro='interno', seed=7)
    for q in (-4.2, -0.1, 4.3): b.marca('folha', 'madeira', q, y1 + 0.012, -1.35, 0, 1.04, 2.1)
    for i, (x, w) in enumerate(((-3.6, 1.2), (0.2, 1.2), (5.6, 1.5))):
        quarto(b, x, y1, -4.0, 0, 50 + i, ('ClothNavy', 'CastleBannerDark', 'PaintGreen')[i], w)
        lanterna_dentro(b, x + (0.3 if i < 2 else -1.2), y1 + 1.55, -2.7, alcance=6, forca=1.4)
    bau(b, -2.5, y1, -2.0, -90, 0.8)
    escrivaninha(b, 3.3, y1, -4.6, 0, 1.3, 11)
    mesa_redonda(b, 5.3, y1, 1.6, 0.6, seed=44, bancos=3)
    mesa_redonda(b, -4.6, y1, 3.1, 0.6, seed=45, bancos=2)
    lanterna_dentro(b, 5.2, y1 + 1.9, 2.6, alcance=7, forca=1.5, haste=1.2)
    for s in (-1, 1): lanterna(b, s * 1.75, 2.55, 5.28, 0, 'parede', alcance=9, forca=1.9)
    banco_rua(b, -5.3, 0, 5.75, 0, 2.0)
    for i, (x, z) in enumerate(((5.2, 5.8), (6.0, 5.9))): barril(b, x, 0, z, 20 * i, 1.0, camada='d')
    sala(b, 0, y0, 1.4, 11.6, 6.4, 6, 'Bar')
    sala(b, 5.2, y0, -2.6, 3.2, 3.6, 3, 'Kitchen')
    for x in (-3.6, 0.1, 4.6): sala(b, x, y1, -3.1, 3.0, 3.0, 2, 'Bedroom')
    caixa(b, 6.4, y1, -2.2, -90, 'vila')
    saque(b, 2.2, y0, -4.0, 0, 'Kitchen', 0.9)


@casa('vila_ferraria', 5.8, 5.0, 9.6)
def vila_ferraria(b, v=0):
    y0, t = 0.08, 0.5
    cx = (-5.0, 5.0, -3.9, 3.9)
    calcada(b, ret(-5.2, 5.2, -4.1, 5.2), y0, 'CastleStoneDark', ('CavernRock', 'SlateDark', 'StoneBlockDark', 'CastleStone', 'Soot'), chance=0.6, solido=True)
    fs = [furo(1.2, 3.9, 7.4, y0, 3.31, 'vao'), furo(-5.0, 0.4, 1.0, 1.3, 2.3, 'vao'), furo(-3.9, 3.9, 1.2, y0 + 1.0, 2.3, 'vao'), furo(5.0, 0.8, 1.1, 1.2, 2.3, 'vazia')]
    paredes(b, ret(*cx), y0, 3.2, t, fs, fora=estilo('escuro', relevo=0.55), dentro='sala', cunhal=0.65, musgo=0.7, seed=141, tampa=False)
    veste(b, cx, y0, t, [V('e', 0.4, 1.0, 1.22, 2.22, vidro='Fire'), V('f', -3.9, 1.2, 1.0, 2.22, vidro='Fire')], seed=6)
    b.k.tijolo(-2.6, 2.95, 3.72, 5.05, 3.3, 4.08, 'WoodDark')
    for q in (-2.45, 1.1, 4.85):
        b.k.tijolo(q - 0.15, y0, 3.75, q + 0.15, 2.95, 4.05, 'WoodDark', sem='bc')
        b.solido(q - 0.15, y0, 3.75, q + 0.15, 2.95, 4.05)
        b.d.tijolo(q - 0.23, y0, 3.67, q + 0.23, 0.45, 4.13, 'CastleStoneDark', sem='b')
        for s in (-1, 1):
            if -2.4 < q + s * 0.7 < 4.9: b.d.tube((q + s * 0.1, 2.2, 3.9), (q + s * 0.8, 2.95, 3.9), 0.08, None, 4, 'WoodDark', (False, False), twist=math.pi / 4)
    cobertura(b, cx, 3.28, 4.4, 'x', 'ardosia_escura', 0.7, 0.3, 'reboco_ocre', seed=44, janela_oitao=(0.9, 0.8, 1.8), dentro='interno', tw=0.5, caibros=2.6)
    chamine(b, -1.2, 4.3, -2.7, 6.2, 1.7, 1.2, estilo('escuro', fiada=0.5), 0, 0)
    b.d.tube((-1.2, 10.4, -2.7), (-1.2, 11.1, -2.7), 0.4, 0.55, 8, 'MetalDark', (False, True))
    b.marca('fumaca', '', -1.2, 11.3, -2.5, 0, 0.9, 6)
    placa_loja(b, -2.9, 2.75, 4.18, 0, 'bigorna', 1.3, braco=1.2)
    forja(b, -1.2, y0, -2.9, 0, 2.4, True, 5.6)
    fole(b, -3.2, y0, -2.6, 90)
    bigorna(b, 0.1, y0, -0.7, 20)
    lamina(b, -0.1, y0 + 0.86, -0.72, 70, 90, 0, 0.9)
    tina(b, 1.6, y0, -1.7, 0.5, 0.62, 'DeepBlue')
    rebolo(b, 2.9, y0, 0.6, 30)
    suporte_armas(b, 3.6, y0, -3.2, 0, 2.2, 5)
    escudos_parede(b, 2.9, y0 + 2.3, -3.62, 0, 3, 1.2)
    armadura(b, -4.1, y0, 1.6, 90, capa='CastleBannerDark')
    mesa_longa(b, -3.9, y0, -0.6, 90, 2.0, 0.85, False, 35)
    lenha(b, 4.4, y0, 2.2, 90, 1.6, 0.9, 0.42, 7, 'm')
    barril(b, -2.1, y0, 2.9)
    for i in range(3): lamina(b, -2.1 + 0.1 * i, y0 + 1.35, 2.9 + 0.06 * i, 30 * i, 172, 8 * i, 0.9)
    entulho(b, -3.9, y0, -3.3, 0.7, 12, 0.24, 5, ('Soot', 'BasaltDark', 'Black'), False, True, 'Soot', 'm')
    lanterna_dentro(b, 2.0, y0 + 2.2, 1.4, alcance=9, forca=1.8)
    luz(b, -1.2, y0 + 1.7, -2.0, 'Fire', 9, 2.6, 0.35, 2.4)
    sala(b, 0.4, y0, 0.6, 7.6, 5.4, 5, 'Tools')
    saque(b, 4.2, y0, -1.2, -90, 'Tools', 0.9)
    saque(b, -3.9, y0 + 0.8, -0.6, 90, 'Armory', 0.8, 1)
    lenha(b, -5.75, 0, -1.6, 90, 3.0, 1.2, 0.5, 9)
    roda(b, 5.55, 0.62, 1.8, 0.6, camada='d')


@casa('vila_loja', 6.4, 8.4, 12.4)
def vila_loja(b, v=0):
    y0, y1, t = 0.15, 3.8, 0.5
    cx = (-5.2, 5.2, -4.2, 4.2)
    base_pedra(b, cx, t)
    volume_pedra(b, cx, y0, y1 - y0 - 0.28, t, [V('f', 0.0, 1.8, 0, 2.45, 'porta', degrau=0.15), V('f', -3.2, 2.3, 0.95, 2.4, 'balcao', coisas='pedra'), V('f', 3.2, 2.3, 0.95, 2.4, 'balcao', coisas='jarro'), V('e', 0.6, 1.4, 1.0, 2.3, vidro='TorchGlow'), V('d', 0.8, 1.0, 1.0, 2.2), V('t', -3.4, 1.2, 0, 2.3, 'porta', degrau=0.15, luz_=1)], seed=151)
    cy = cresce(cx, 0.5, 0.12, 0.16, 0.16)
    vao = (3.6, 4.9, -3.6, 0.3)
    assoalho(b, cresce(cy, 0.13, 0.13, 0.13, 0.13), y1, [vao], 0.28, vigas='x', seed=12)
    cachorros(b, cresce(cx, 0.25), 'f', y1 - 0.28, 0.38, 0.85)
    cima = [V('f', -3.4, 1.0, 0.95, 2.1, venez='CastleRoof', flor=True), V('f', 3.4, 1.0, 0.95, 2.1, venez='CastleRoof', flor=True), V('f', 0.0, 2.1, 0.0, 2.2, 'vao'), V('e', 1.0, 0.9, 0.95, 2.05), V('d', 1.6, 0.9, 0.95, 2.05), V('t', 0.6, 0.9, 0.95, 2.05)]
    volume_enxaimel(b, cy, y1, 2.6, 0.26, cima, 'reboco_ocre', seed=36, baixo='ox', cima='\\|/')
    oriel(b, cresce(cy, 0.13), 'f', 0.0, y1, 2.3, 1.0, 2.4, 'reboco_ocre', telha='telha', seed=15, pe=0.85, cume=1.5)
    cobertura(b, cy, y1 + 2.6, 5.6, 'z', 'telha', 0.6, reboco='reboco_ocre', seed=37, janela_oitao=(1.0, 1.2, 2.4), caibros=2.1)
    for s in (-1, 1):
        with b.frame(0, 0, 0): trapeira(b, s * 4.5, y1 + 3.6, -0.6, s * 90, 5.36 / 5.6, 1.25, 1.35, e='telha', fora='reboco_ocre', seed=17 + s)
    chamine_casa(b, -4.5, -2.6, y1, 12.4, 1.0, 0.8, seed=15, teto=y1 + 3.3)
    placa_loja(b, 1.55, 3.3, 4.5, 0, 'bolsa', 1.5, braco=1.35)
    paraquedas_toldo(b, -5.4, 5.4, 3.35, 4.72, 2.55, 8.0)
    varal_luzes(b, (-5.3, 3.0, 8.0), (5.3, 3.0, 8.0), 0.35, 0.9, seed=3)
    for s in (-1, 1): lanterna(b, s * 1.55, 2.5, 4.45, 0, 'parede', alcance=9, forca=1.9)
    for i, (x, z, f) in enumerate(((-4.6, 6.6, 'FungusCap'), (-3.8, 7.0, None), (-4.7, 7.4, 'GeodePurple'))): caixote(b, x, 0, z, i * 17, 0.75, coisa=f or 'FungusCap', aberto=bool(f))
    barril(b, 4.4, 0, 6.7, camada='d')
    barril(b, 4.8, 0, 7.4, 30, 0.9, camada='d')
    cesto(b, 3.6, 0, 6.9, 'la', 1.3, 3, 'd')
    vaso(b, 1.6, 0, 5.2, 1.0, 'RoofTileDark', seed=3)
    vaso(b, -1.6, 0, 5.2, 1.0, 'CastleRoof', seed=4)
    b.m.tijolo(-2.6, y0, -1.35, 2.2, y0 + 1.0, -0.7, 'WoodDark', sem='b', topo='PlankLight')
    b.m.tijolo(-2.7, y0 + 1.0, -1.45, 2.3, y0 + 1.07, -0.6, 'WoodLight')
    for i in range(5): b.m.tijolo(-2.5 + i * 0.94, y0 + 0.14, -0.7, -1.72 + i * 0.94, y0 + 0.86, -0.66, 'CastleBannerDark' if i % 2 else 'CastleRoof', sem='t')
    b.solido(-2.7, y0, -1.45, 2.3, y0 + 1.07, -0.6)
    b.marca('vendedor', '', -0.2, y0 + 0.02, -2.15, 0)
    gato(b, 1.75, y0 + 1.07, -1.02, 30, 'JumpOrange', 'MushroomCream', False, 'm')
    balanca(b, 1.3, y0 + 1.07, -1.0, 10)
    livro_aberto(b, -0.9, y0 + 1.07, -0.95, 0, 0.9)
    vela_solta(b, -1.7, y0 + 1.07, -1.05, 0.2, 0.05)
    for i in range(12): b.m.tube((0.35 + (i % 4) * 0.07, y0 + 1.07 + (i // 4) * 0.012, -0.98 + (i % 3) * 0.05), (0.35 + (i % 4) * 0.07, y0 + 1.082 + (i // 4) * 0.012, -0.98 + (i % 3) * 0.05), 0.032, None, 6, 'Coin')
    for x, q in ((-1.5, 'pocoes'), (1.0, 'livros')): prateleira(b, x + 0.2, y0 + 0.55, -3.93, 0, 2.2, 4, q, 61 + round(x))
    prateleira(b, -4.93, y0 + 0.55, -3.2, 90, 1.1, 4, 'potes', 57)
    suporte_armas(b, -4.55, y0, 2.35, 90, 2.0, 8)
    armadura(b, 4.3, y0, 3.2, -135, arma='alabarda', capa='CastleBanner')
    globo(b, -3.3, y0, 3.65, 0.36)
    bau(b, 2.0, y0, 3.5, 180, 1.0, 62, True)
    caixa_mer(b, 4.4, y0, 1.6, -80, 0.95, 0.55, 0.6, 'JumpOrange')
    caixa_mer(b, 4.45, y0 + 0.55, 1.6, -95, 0.8, 0.42, 0.5, 'LabTeal')
    tina(b, -2.2, y0, 3.2, 0.42, 0.5, 'Coin')
    tapecaria(b, -4.9, y0 + 3.0, -1.6, 90, 1.7, 2.2, 'castelo')
    escudos_parede(b, -4.92, y0 + 2.75, 3.0, 90, 2, 1.1)
    pendurados(b, (-3.9, 1.0), (3.3, 1.0), y1 - 0.42, 9, 3)
    pendurados(b, (-3.9, 2.8), (3.3, 2.8), y1 - 0.42, 9, 6)
    barco(b, -0.6, y1 - 1.02, -2.9, 90, 2.8, 0.8, 'CastleRoof', remos=False, camada='m', solido=False)
    luz(b, 0.0, y0 + 2.3, 1.6, 'TorchGlow', 9, 2.0, 0.08)
    luz(b, -0.4, y0 + 2.3, -2.4, 'TorchGlow', 7, 1.7, 0.08)
    escada_casa(b, 4.25, 1.45, 180, y0, y1, 1.2, ('madeira', None))
    guarda_dentro(b, [(vao[0], vao[2]), (vao[0], vao[3])], y1)
    guarda_dentro(b, [(vao[0], vao[3]), (vao[1] + 0.2, vao[3])], y1)
    quarto(b, -4.0, y1, 2.6, 90, 71, 'GeodePurple', 1.5)
    tapete(b, -2.2, 2.4, 0.0, 3.2, y1 + 0.012, 'CastleBanner', 'AgedGold')
    for i, (x, z) in enumerate(((-4.2, -1.0), (-3.4, -1.2), (-4.1, -0.1), (1.8, -3.4), (2.6, -3.3))): caixote(b, x, y1, z, i * 23, 0.75)
    caixa_mer(b, 0.4, y1, -3.5, 0)
    mesa_redonda(b, 1.4, y1, 1.8, 0.6, seed=72, bancos=2)
    lanterna_dentro(b, 0.0, y1 + 1.95, 0.8, alcance=8.5, forca=1.8, haste=1.8)
    luz(b, 0, y1 + 1.9, 5.2, 'TorchGlow', 5, 1.2)
    sala(b, 0.2, y0, 2.0, 7.4, 3.0, 4, 'Market')
    sala(b, -0.6, y1, 0.0, 7.0, 6.0, 3, 'General')
    saque(b, -1.4, y1, -3.4, 0, 'General', 0.9)


@casa('vila_moinho', 7.0, 5.0, 14.0)
def vila_moinho(b, v=0):
    y0, y1, y2, t = 0.15, 3.9, 7.0, 0.6
    cx = (-3.8, 3.8, -3.8, 3.8)
    base_pedra(b, cx, t)
    volume_pedra(b, cx, y0, y1 - y0 - 0.28, t, [V('f', -1.4, 1.4, 0, 2.4, 'porta', degrau=0.15, luz_=1), V('f', 1.8, 0.9, 1.1, 2.2, flor=True), V('e', 0.0, 0.9, 1.1, 2.2), V('t', 1.2, 0.8, 1.3, 2.3)], seed=161, fora=estilo('escuro', relevo=0.5), musgo=1.6)
    vao1, vao2 = (-3.5, -2.2, -2.37, 1.6), (-2.12, -0.86, -1.6, 1.56)
    assoalho(b, cresce(cx, 0.32, 0.32, 0.32, 0.32), y1, [vao1], 0.28, vigas='x', seed=14)
    c1 = cresce(cx, 0.08, 0.08, 0.08, 0.08)
    volume_enxaimel(b, c1, y1, 2.85, 0.28, [V('f', 1.4, 1.0, 0.95, 2.1, venez='PaintGreen', flor=True), V('f', -1.6, 1.0, 0.95, 2.1, venez='PaintGreen'), V('e', 1.4, 0.9, 0.95, 2.05), V('d', -1.8, 0.9, 0.95, 2.05), V('t', 0.0, 0.9, 0.95, 2.05)], 'reboco', seed=41, baixo='xo', cima='/\\|')
    c2 = cresce(c1, 0.35, 0.1, 0.1, 0.1)
    assoalho(b, cresce(c2, 0.13, 0.13, 0.13, 0.13), y2, [vao2], 0.26, vigas='x', seed=15)
    cachorros(b, cresce(c1, 0.14), 'f', y2 - 0.26, 0.24)
    volume_enxaimel(b, c2, y2, 2.2, 0.26, [V('f', 0.0, 1.2, 0.0, 1.95, 'porta'), V('e', 0.0, 0.8, 0.8, 1.75), V('d', 0.0, 0.8, 0.8, 1.75), V('t', 0.0, 0.8, 0.8, 1.75)], 'reboco', seed=42, baixo='^', cima='|/')
    cobertura(b, c2, y2 + 2.2, 4.6, 'z', 'ardosia', 0.6, reboco='reboco', seed=43, janela_oitao=(0.8, 1.0, 1.9), caibros=2.0)
    with b.frame(0, y2 + 2.0, 4.4):
        b.k.tijolo(-0.12, 0, -0.4, 0.12, 0.24, 1.5, 'WoodDark')
        b.d.tube((0, 0.02, 1.3), (0, -1.8, 1.3), 0.02, None, 4, 'Rope', (False, False))
        saco(b, 0, -2.3, 1.3, 0, 0.9)
    b.k.tijolo(-0.9, y2 - 0.12, 4.35, 0.9, y2, 5.35, 'PlankDark')
    b.solido(-0.9, y2 - 0.12, 4.35, 0.9, y2, 5.35)
    placa_loja(b, -3.2, 2.9, 4.1, 0, 'pao')
    r = bloco(b.nome + '_roda')
    r.pilha[:] = b.pilha
    roda_dagua(r, 5.05, 2.45, 0.4, 0, 2.45, 1.05, eixo=0.0)
    b.marca('gira', b.nome + '_roda', 5.05, 2.45, 0.4, 90, 16.0, 1)
    b.k.tube((0.6, 2.45, 0.4), (4.6, 2.45, 0.4), 0.17, None, 8, 'WoodLight')
    muro(b, (6.0, 2.6), (6.0, -1.8), -0.6, 1.9, 0.4, [], fora='escuro', dentro='escuro', seed=8)
    b.k.tijolo(5.78, 1.3, 0.15, 6.22, 2.66, 0.65, 'WoodDark', sem='b')
    b.k.tijolo(5.7, 2.3, 0.0, 6.3, 2.66, 0.8, 'WoodDark')
    b.casco([(x, y, z) for x in (4.4, 5.7) for y, z in ((0.0, -1.4), (0.0, 2.2), (4.9, -0.6), (4.9, 1.4), (2.4, -2.05), (2.4, 2.85))])
    engrenagem(b, 1.0, 2.45, 0.4, 0, 1.15, 0.2, 20)
    engrenagem(b, -0.05, 1.35, 0.4, 0, 0.5, 0.35, 10, 'y')
    b.m.tube((-0.05, y0, 0.4), (-0.05, y1 + 0.5, 0.4), 0.12, None, 8, 'WoodDark')
    b.casco([(1.0 + sx * 0.2, 2.45 + math.sin(a) * 1.1, 0.4 + math.cos(a) * 1.1) for sx in (-1, 1) for a in [q * math.pi / 3 for q in range(6)]])
    for i, (x, z, s) in enumerate(((2.9, -2.9, 1.1), (2.1, -3.1, 1.0), (2.9, -2.1, 1.0), (3.0, 2.9, 1.05), (2.2, 3.1, 1.0), (2.6, -2.6, 0.95))): saco(b, x, y0 + (0.62 if i == 5 else 0), z, i * 50, s)
    escada_casa(b, -2.85, 2.75, 180, y0, y1, 1.2, ('madeira', None))
    guarda_dentro(b, [(vao1[1], vao1[2]), (vao1[1], vao1[3])], y1)
    guarda_dentro(b, [(vao1[1], vao1[3]), (vao1[0] - 0.1, vao1[3])], y1)
    moenda(b, 0.6, y1, 0.4)
    engrenagem(b, -0.05 + 0.65, y1 + 2.35, 0.4, 0, 0.7, 0.14, 14, 'y')
    b.m.tube((0.6, y1 + 0.9, 0.4), (0.6, y2 - 0.25, 0.4), 0.08, None, 8, 'WoodDark')
    for i, (x, z) in enumerate(((2.9, -2.8), (2.2, -3.0), (3.0, 2.6))): saco(b, x, y1, z, i * 70, 1.0)
    escada_casa(b, -1.49, -2.75, 0, y1, y2, 1.2, ('madeira', 'madeira'))
    guarda_dentro(b, [(vao2[1], vao2[3]), (vao2[1], vao2[2])], y2)
    guarda_dentro(b, [(vao2[1], vao2[2]), (vao2[0], vao2[2])], y2)
    guarda_dentro(b, [(vao2[0], vao2[2]), (vao2[0], vao2[3])], y2)
    quarto(b, 2.6, y2, -2.4, -90, 81, 'PaintGreen', 1.3)
    bau(b, 0.4, y2, -3.4, 0, 0.9)
    for i, (x, z) in enumerate(((3.1, 2.9), (2.3, 3.2))): saco(b, x, y2, z, i * 40, 0.95)
    lanterna_dentro(b, -1.6, y1 - 1.2, 1.8, alcance=8, forca=1.8)
    lanterna_dentro(b, 1.8, y2 - 1.1, 2.4, alcance=8, forca=1.7)
    lanterna_dentro(b, 0.8, y2 + 1.7, 0.6, alcance=8, forca=1.6, haste=1.2)
    sala(b, 0.8, y0, 0.8, 5.0, 5.8, 3, 'Farm')
    sala(b, 0.8, y1, 0.0, 5.0, 6.0, 3, 'Farm')
    sala(b, 0.8, y2, 0.0, 4.6, 5.8, 2, 'Bedroom')
    caixa(b, 3.0, y1, 0.8, -90, 'vila')


casa('vila_trailer', 6.0, 6.0, 9.0)(MER.vila_trailer)


@casa('vila_placa', 1.6, 0.6, 3.4)
def vila_placa(b, v=0):
    for s in (-1, 1):
        b.k.tijolo(s * 1.35 - 0.1, -0.2, -0.1, s * 1.35 + 0.1, 2.75, 0.1, 'WoodDark', sem='b')
        b.d.tijolo(s * 1.35 - 0.2, 0, -0.2, s * 1.35 + 0.2, 0.28, 0.2, 'CastleStoneDark', sem='b')
        b.solido(s * 1.35 - 0.12, 0, -0.12, s * 1.35 + 0.12, 2.7, 0.12)
        b.d.tube((s * 1.3, 1.1, 0), (s * 0.9, 1.5, 0), 0.05, None, 4, 'WoodDark', (False, False), twist=math.pi / 4)
    b.k.tijolo(-1.3, 1.45, -0.07, 1.3, 2.45, 0.07, 'PlankDark')
    for i in range(3): b.d.tijolo(-1.32, 1.47 + i * 0.33, -0.085, 1.32, 1.77 + i * 0.33, 0.085, ('WoodLight', 'PlankLight', 'WoodLight')[i])
    for s in (-1, 1): agua(b, *([(-1.75, 2.62, 0.42), (1.75, 2.62, 0.42), (1.75, 3.0, 0.0), (-1.75, 3.0, 0.0)] if s > 0 else [(1.75, 2.62, -0.42), (-1.75, 2.62, -0.42), (-1.75, 3.0, 0.0), (1.75, 3.0, 0.0)]), telhas['telha_madeira'], 0.08, 'forro', True, 5 + s)
    for yaw in (0, 180):
        with b.frame(0, 0, 0, yaw):
            MER.escrita(b, 'VILA CANDEIA', 0.18, 2.06, 0.092, 0, 0.3, 'CastleBannerDark', largura=1.95)
            MER.escrita(b, 'não apague a sua luz', 0.18, 1.66, 0.092, 0, 0.16, 'WoodDark', largura=1.9)
            emblema_lume(b.d, -1.06, 1.95, 0.095, 0.26, 'AgedGold')
    lanterna(b, 1.35, 2.3, 0.12, 0, 'parede', alcance=7, forca=1.6)


vistas_casa.update({
    'vila_trailer': [('claro', (8, 4.5, 12), (0, 1.6, 0), 24), ('claro', (-10, 5.5, -9), (0, 1.8, 0), 24), ('noite', (4.5, 1.7, 10.5), (-0.6, 1.6, 0), 20), ('dentro', (2.2, 2.2, 0.8), (-2.6, 1.5, -0.5), 14)],
    'vila_estalagem': padrao('vila_estalagem') + [('dentro', (0.2, 1.8, 4.6), (0.6, 2.2, -3), 13), ('dentro', (-6.0, 5.8, 4.2), (2.0, 3.6, -0.6), 13), ('dentro', (2.0, 5.6, -0.6), (-3.0, 4.8, 3.0), 14)],
    'vila_ferraria': padrao('vila_ferraria') + [('noite', (4.5, 1.7, 8.5), (-0.6, 1.8, -1), 18), ('dentro', (3.6, 1.8, 3.2), (-1.6, 1.3, -2.4), 15)],
    'vila_loja': padrao('vila_loja') + [('noite', (4.5, 1.7, 12.5), (-0.6, 3.0, 2), 18), ('dentro', (0.6, 1.8, 3.6), (-0.6, 1.4, -3), 14), ('dentro', (3.0, 5.4, 3.0), (-2, 4.6, -1), 15)],
    'vila_moinho': padrao('vila_moinho') + [('dia', (13, 2.5, 6), (3.0, 3.5, 0), 20), ('dentro', (-2.4, 1.8, 3.2), (1.6, 1.8, -1), 15), ('dentro', (2.8, 5.6, 3.2), (-0.4, 4.6, -1.4), 15)],
    'vila_capela': [('claro', (17, 9, 34), (0, 14, 6), 24), ('claro', (-24, 12, -30), (0, 11, 0), 24), ('dia', (6, 1.7, 30), (0, 13, 8), 18), ('dentro', (0.6, 2.0, 5.2), (0, 3.6, -14), 15), ('dentro', (-1.6, 2.4, -13.6), (0.4, 3.4, 6), 15), ('dia', (-2.9, 22.1, 12.6), (2.0, 21.8, 6.4), 15), ('dentro', (-2.3, 14.8, 11.6), (0.8, 16.0, 8.0), 14), ('noite', (-26, 1.7, 30), (0, 15, 4), 22)],
    'casa_mestre': padrao('casa_mestre') + [('dentro', (-4.4, 2.1, 3.2), (1.8, 1.5, -1.8), 15), ('dentro', (4.8, 5.8, 3.2), (-1.4, 4.9, -2.0), 15)]})


if __name__ == '__main__': executa()
