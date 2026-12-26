from ABISMO_ponte_torre import *

rua = 3.7


def balanco(b, s, z0, z1, x1, y=-0.28, cor='WoodDark', passo=1.55):
    x0, x1 = s * 6.0, s * x1
    n = max(2, round((z1 - z0) / passo))
    for i in range(n + 1):
        z = z0 + 0.16 + (z1 - z0 - 0.32) * i / n
        a, c = sorted((x0, x1))
        b.k.tijolo(a, y - 0.26, z - 0.11, c, y, z + 0.11, cor, sem='c')
        b.k.tube((s * 6.15, -2.9, z), (x1 - s * 0.25, y - 0.16, z), 0.13, None, 4, cor, (False, False), False, twist=math.pi / 4)
        b.d.tijolo(*sorted((s * 6.2, s * 6.42))[:1], -3.15, z - 0.17, sorted((s * 6.2, s * 6.42))[1], -2.75, z + 0.17, 'CastleStoneLight')
    a, c = sorted((x1 - s * 0.2, x1 + s * 0.02))
    b.k.tijolo(a, y - 0.3, z0, c, y + 0.05, z1, cor)


def estalagem():
    b = bloco('estalagem')
    x0, x1, z0, z1, f1, f2, beiral = -10.2, -rua, 8.2, 15.4, 3.3, 6.4, 8.9
    t = 0.35
    fs = [furo(x1 - t / 2, 11.7, 1.3, 0.06, 2.36, 'porta', folha=True, **madeira), furo(x1 - t / 2, 13.9, 1.4, 1.0, 2.4, 'janela_arco', **madeira), furo(x0 + t / 2, 10.9, 1.2, 0.95, 2.4, 'vazia', coluna=False, **madeira), furo(x0 + t / 2, 14.2, 1.0, 1.0, 2.4, 'janela_arco', **madeira)]
    caixa_casa(b, x0, x1, z0, z1, 0.0, f1 - 0.2, t, fs, 'castelo', cunhal=0.6, seed=101)
    a0, a1 = x0 - 0.45, x1 + 0.4
    fs1 = [furo(a1 - 0.15, 10.4, 1.0, f1 + 0.9, f1 + 2.2, 'janela_arco', **madeira), furo(a1 - 0.15, 13.6, 1.0, f1 + 0.9, f1 + 2.2, 'janela_arco', **madeira), furo(a0 + 0.15, 11.8, 1.2, f1, f1 + 2.3, 'porta', folha=True, **madeira), furo(a0 + 0.15, 14.3, 0.9, f1 + 0.9, f1 + 2.2, 'janela_arco', **madeira), furo(-7.0, z1 - 0.15, 1.0, f1 + 0.9, f1 + 2.2, 'janela_arco', **madeira)]
    andar_enxaimel(b, a0, a1, z0, z1, f1 - 0.2, f2 - f1, fs1, seed=102)
    fs2 = [furo(a1 - 0.15, 13.75, 1.3, f2, f2 + 2.1, 'porta', **madeira), furo(a1 - 0.15, 10.6, 1.0, f2 + 0.8, f2 + 1.95, 'janela_arco', **madeira), furo(a0 + 0.15, 11.8, 1.5, f2 + 0.8, f2 + 1.95, 'vazia', **madeira), furo(-7.0, z1 - 0.15, 1.0, f2 + 0.8, f2 + 1.95, 'janela_arco', **madeira)]
    andar_enxaimel(b, a0, a1, z0, z1, f2 - 0.2, beiral - f2 + 0.2, fs2, seed=103)
    laje(b, x0, x1, z0, z1, 0.06, 0.34, 'WoodDark', piso='tabua', seed=21)
    degrau = lambda y0, y1: math.ceil((y1 - y0) / 0.221 - 1e-6) * 0.28
    L1, L2 = degrau(0.06, f1), degrau(f1, f2)
    zs = z0 + t + 0.8
    laje(b, a0, a1, z0, z1, f1, 0.2, 'PlankDark', furos=[(-4.75 - L1, -5.75, z0, z0 + t + 1.62)], piso='tabua', teto='WoodDark', seed=22)
    laje(b, a0, a1, z0, z1, f2, 0.2, 'PlankDark', furos=[(-4.75 - L2, -5.75, z0, z0 + t + 1.62)], piso='tabua', teto='WoodDark', seed=23)
    vigamento(b, x0 + t, x1 - t, z0 + t + 1.7, z1 - t, f1 - 0.2, 'x', 1.5, 0.2, 0.18)
    vigamento(b, a0 + 0.3, a1 - 0.3, z0 + t + 1.7, z1 - t, f2 - 0.2, 'x', 1.5, 0.2, 0.18)
    escada(b, -4.75, zs, -90, 0.06, f1, 1.5, 'WoodLight', 'WoodDark', (None, 'madeira'), 0.28, False, 0.221)
    escada(b, -4.75, zs, -90, f1, f2, 1.5, 'WoodLight', 'WoodDark', (None, 'madeira'), 0.28, False, 0.221)
    gradil(b, (-5.75, z0 + t + 1.62), (-4.75 - L1 + 0.1, z0 + t + 1.62), f1, 0.95, 'WoodDark')
    gradil(b, (-5.75, z0 + t + 1.62), (-4.75 - L2 + 0.1, z0 + t + 1.62), f2, 0.95, 'WoodDark')
    telhado(b, a0, a1, z0 - 0.1, z1 + 0.1, beiral, 3.7, 'x', 'telha_madeira', 0.45, 'reboco_creme', 0.3, seed=24, ponta=False, dentro='reboco')
    tesouras(b, a0, a1, z0, z1, beiral, 3.7)
    chamine(b, -9.2, beiral + 0.4, 12.3, 4.4, 0.9, 0.8, seed=5)
    lucarna(b, -6.9, beiral + 1.0, z1 - 0.9, 0, 1.2, 1.4, 1.6, 'telha_madeira', 'reboco_creme', seed=3)
    balanco(b, -1, z0, z1, -x0)
    varanda(b, a0, f1, 11.8, -90, 3.2, 1.4, teto=True)
    placa_rua(b, x1 + 0.42, 3.55, 12.7, 90, 'caneca')
    i = bloco('estalagem1')
    lareira(i, x0 + t, 0.06, 12.55, 90, 1.7, 3.0, 0.7, brasao=False)
    balcao(i, -9.1, -5.9, 13.2, 13.8, 0.06)
    prateleira(i, -7.4, 1.2, z1 - t, 180, 3.0, 3, seed=6)
    for u in (-8.8, -7.9): barril(i, u, 0.06, z1 - 0.8, torneira=True)
    barril(i, -4.6, 0.06, z1 - 0.85, aberto=True)
    mesinha(i, -8.6, 0.06, 10.95, seed=2)
    mesinha(i, -6.35, 0.06, 11.9, seed=5)
    caneco(i, -6.4, 1.11, 13.5)
    jarro(i, -8.2, 1.11, 13.45)
    prato(i, -7.4, 1.11, 13.5)
    lanterna(i, -6.4, 2.3, 12.4, tipo='teto', haste=0.65, alcance=8)
    saque(i, -7.0, 1.11, 13.5, 0, 'Bar', 0.5, 1)
    saque(i, -5.0, 0.06, 14.2, 200, 'Kitchen')
    area('estalagem1', (x0 + x1) / 2, 0.06, (z0 + z1) / 2, x1 - x0, 3.1, z1 - z0)
    i = bloco('estalagem2')
    cama(i, -9.6, f1, 14.05, 180, 1.0, 'CastleRoof', seed=2)
    cama(i, -7.2, f1, 14.05, 180, 1.0, 'CastleBannerDark', desfeita=True, seed=3)
    bau(i, -8.4, f1, 15.0 - 0.3, 180)
    mesinha(i, -4.9, f1, 14.2, 0.42, seed=8, bancos=1)
    velas(i, -8.4, f1 + 0.62, 14.7, 3, 0.1, 4)
    luz(i, -7.6, f1 + 2.1, 12.4, 'TorchGlow', 8, 1.5, 0.12)
    caixa(i, -5.0, f1, 11.0, -90, 'castelo')
    saque(i, -9.4, f1, 12.4, 60, 'Bedroom')
    area('estalagem2', (a0 + a1) / 2, f1, (z0 + z1) / 2, a1 - a0, 2.9, z1 - z0)
    i = bloco('estalagem3')
    estante_livros(i, -9.0, f2, z1 - 0.32, 180, 1.5, 2.1, seed=4)
    escrivaninha(i, -9.8, f2, 13.2, 90, 1.5, seed=6)
    cadeira(i, -9.0, f2, 13.2, -90, almofada='CastleBanner')
    tapete(i, -7.6, -5.2, 11.4, 14.4, f2, 'CastleRoof')
    saco(i, -5.0, f2, 11.0)
    lanterna(i, -6.6, f2 + 1.95, 12.9, tipo='teto', haste=2.55, alcance=8)
    saque(i, -8.0, f2, 14.4, 180, 'Living')
    area('estalagem3', (a0 + a1) / 2, f2, (z0 + z1) / 2, a1 - a0, 3.4, z1 - z0)


def passadico():
    b = bloco('passadico')
    y, z0, z1, x = 6.4, 12.45, 15.05, rua - 0.42
    laje(b, -x, x, z0, z1, y, 0.36, 'PlankDark', piso='tabua', teto='WoodDark', seed=31)
    for z in (z0 + 0.15, z1 - 0.15): b.k.tijolo(-x, y - 0.6, z - 0.15, x, y - 0.36, z + 0.15, 'WoodDark')
    for s in (-1, 1):
        for z in (z0 + 0.15, z1 - 0.15): b.k.tube((s * (x + 0.35), y - 2.0, z), (s * (x - 1.7), y - 0.5, z), 0.13, None, 4, 'WoodDark', (False, False), False, twist=math.pi / 4)
    for (a, c), sinal in ((((-x, z1 - 0.12), (x, z1 - 0.12)), 1), (((x, z0 + 0.12), (-x, z0 + 0.12)), -1)):
        furos = [furo(u, a[1], 1.15, y + 0.85, y + 1.95, 'vazia' if u == 0 else 'janela_arco', coluna=False, **madeira) for u in (-2.1, 0, 2.1)]
        muro(b, a, c, y, 2.3, 0.24, [dict(f, c=f['x'] + x if sinal > 0 else x - f['x']) for f in furos], fora='reboco_creme', dentro='reboco', seed=32 + sinal)
        with b.frame(0, 0, a[1], 0 if sinal > 0 else 180):
            for u in (-x + 0.1, -1.05, 1.05, x - 0.1): b.d.tijolo(u - 0.09, y, 0.11, u + 0.09, y + 2.3, 0.17, 'WoodDark', sem='t')
            for yy in (0.0, 0.62, 2.1): b.d.tijolo(-x, y + yy, 0.11, x, y + yy + 0.18, 0.165, 'WoodDark', sem='t')
    telhado(b, -x - 0.25, x + 0.25, z0, z1, y + 2.3, 1.35, 'x', 'telha_madeira', 0.3, None, seed=33, ponta=False, abas=(False, False))
    b.k.quad((-x - 0.1, y + 2.29, z0 + 0.2), (x + 0.1, y + 2.29, z0 + 0.2), (x + 0.1, y + 2.29, z1 - 0.2), (-x - 0.1, y + 2.29, z1 - 0.2), 'PlankDark')
    vigamento(b, -x, x, z0 + 0.24, z1 - 0.24, y + 2.29, 'z', 1.15, 0.14, 0.12)
    luz(b, 0, y + 1.9, (z0 + z1) / 2, 'TorchGlow', 6, 1.2, 0.1)
    lanterna(b, 0, y - 1.05, (z0 + z1) / 2, tipo='teto', haste=0.25, alcance=11, forca=2.0, s=1.4)
    tapete(b, -2.8, 2.8, 13.25, 14.25, y, 'CastleBanner', eixo='x')


def pedagio():
    b = bloco('pedagio')
    x0, x1, z0, z1, f1, f2, beiral = rua, 10.0, 12.0, 18.6, 3.3, 6.4, 9.0
    t = 0.35
    fs = [furo(x0 + t / 2, 13.3, 1.3, 0.06, 2.36, 'porta', folha=True, **madeira), furo(x0 + t / 2, 16.2, 1.9, 0.95, 2.35, 'vazia', coluna=False, **madeira), furo(x1 - t / 2, 14.0, 1.1, 0.95, 2.4, 'janela_arco', **madeira), furo(x1 - t / 2, 16.9, 1.1, 0.95, 2.4, 'vazia', coluna=False, **madeira)]
    caixa_casa(b, x0, x1, z0, z1, 0.0, f1 - 0.2, t, fs, 'castelo', cunhal=0.6, seed=111)
    a0, a1 = x0 - 0.4, x1 + 0.4
    fs1 = [furo(a0 + 0.15, z, 1.0, f1 + 0.9, f1 + 2.2, 'janela_arco', **madeira) for z in (13.6, 16.8)] + [furo(a1 - 0.15, 15.4, 1.6, f1 + 0.85, f1 + 2.2, 'vazia', **madeira), furo(7.2, z0 + 0.15, 1.0, f1 + 0.9, f1 + 2.2, 'janela_arco', **madeira)]
    andar_enxaimel(b, a0, a1, z0, z1, f1 - 0.2, f2 - f1, fs1, 'reboco', seed=112)
    fs2 = [furo(a0 + 0.15, 13.75, 1.3, f2, f2 + 2.1, 'porta', **madeira), furo(a0 + 0.15, 17.0, 1.0, f2 + 0.8, f2 + 1.95, 'janela_arco', **madeira), furo(a1 - 0.15, 14.4, 1.2, f2, f2 + 2.1, 'porta', folha=True, **madeira), furo(6.2, z0 + 0.15, 1.0, f2 + 0.8, f2 + 1.95, 'janela_arco', **madeira)]
    andar_enxaimel(b, a0, a1, z0, z1, f2 - 0.2, beiral - f2 + 0.2, fs2, 'reboco', seed=113)
    degrau = lambda y0, y1: math.ceil((y1 - y0) / 0.221 - 1e-6) * 0.28
    L1, L2 = degrau(0.06, f1), degrau(f1, f2)
    zs, zb = z1 - t - 0.8, z1 - t - 1.62
    laje(b, x0, x1, z0, z1, 0.06, 0.34, 'WoodDark', piso='tabua', seed=41)
    laje(b, a0, a1, z0, z1, f1, 0.2, 'PlankDark', furos=[(5.75, 4.75 + L1, zb, z1)], piso='tabua', teto='WoodDark', seed=42)
    laje(b, a0, a1, z0, z1, f2, 0.2, 'PlankDark', furos=[(5.75, 4.75 + L2, zb, z1)], piso='tabua', teto='WoodDark', seed=43)
    vigamento(b, x0 + t, x1 - t, z0 + t, zb, f1 - 0.2, 'x', 1.5, 0.2, 0.18)
    vigamento(b, a0 + 0.3, a1 - 0.3, z0 + t, zb, f2 - 0.2, 'x', 1.5, 0.2, 0.18)
    escada(b, 4.75, zs, 90, 0.06, f1, 1.5, 'WoodLight', 'WoodDark', (None, 'madeira'), 0.28, False, 0.221)
    escada(b, 4.75, zs, 90, f1, f2, 1.5, 'WoodLight', 'WoodDark', (None, 'madeira'), 0.28, False, 0.221)
    gradil(b, (5.75, zb), (4.75 + L1 - 0.1, zb), f1, 0.95, 'WoodDark')
    gradil(b, (5.75, zb), (4.75 + L2 - 0.1, zb), f2, 0.95, 'WoodDark')
    piramide(b, a0, a1, z0, z1, beiral, 4.4, 'telha', 0.3, 2.2, seed=44, ponta=True)
    balanco(b, 1, z0, z1, x1)
    varanda(b, a1, f2, 14.4, 90, 2.6, 1.3)
    placa_rua(b, x0 - 0.42, 3.45, 14.7, -90, 'moeda')
    with b.frame(x0, 0, 16.2, -90):
        b.d.tijolo(-1.15, 0.86, 0, 1.15, 0.95, 0.5, 'WoodLight')
        for s in (-1, 1): b.d.tijolo(s * 1.02 - 0.05, 0.95, 0.06, s * 1.02 + 0.55 * s, 2.3, 0.11, 'WoodDark') if s > 0 else b.d.tijolo(-1.57, 0.95, 0.06, -0.97, 2.3, 0.11, 'WoodDark')
        p = [(-1.4, 2.35, 0.95), (1.4, 2.35, 0.95), (1.4, 2.85, 0.02), (-1.4, 2.85, 0.02)]
        agua(b, *p, 'telha_madeira', 0.08, 'forro', False, 9)
    i = bloco('pedagio1')
    escrivaninha(i, 5.0, 0.06, 15.9, 90, 1.9, seed=11)
    cadeira(i, 6.0, 0.06, 16.0, -90, alta=True)
    bau(i, 8.9, 0.06, 12.75, 0, 1.0, 62, True)
    estante_livros(i, 7.2, 0.06, z0 + t, 0, 1.7, 2.3, seed=12, cheio=0.7)
    pilha_livros(i, 6.2, 0.06, 12.9, 6, 3)
    suporte_armas(i, 5.0, 0.06, z0 + t + 0.25, 0, 1.2, 3)
    lanterna(i, 6.6, 2.3, 14.6, tipo='teto', haste=0.65, alcance=8.5)
    saque(i, 8.0, 0.06, 14.0, 0, 'Office')
    saque(i, 5.0, 0.87, 15.4, 0, 'Office', 0.4, 1)
    area('pedagio1', (x0 + x1) / 2, 0.06, (z0 + z1) / 2, x1 - x0, 3.1, z1 - z0)
    i = bloco('pedagio2')
    cama(i, 9.3, f1, 13.35, 0, 1.3, 'CastleBanner', rica=True, seed=4)
    bau(i, 9.35, f1, 15.0, -90)
    espelho(i, 6.0, f1, z0 + 0.45, 0)
    tapete(i, 5.2, 7.8, 13.2, 15.8, f1, 'CastleBannerDark')
    mesinha(i, 4.6, f1, 15.2, 0.45, seed=9, bancos=2)
    luz(i, 7.0, f1 + 2.1, 14.6, 'TorchGlow', 8, 1.5, 0.12)
    velas(i, 9.35, f1 + 0.62, 15.0, 3, 0.1, 6)
    saque(i, 7.8, f1, 14.4, 0, 'Bedroom')
    area('pedagio2', (a0 + a1) / 2, f1, (z0 + z1) / 2, a1 - a0, 2.9, z1 - z0)
    i = bloco('pedagio3')
    mesa_longa(i, 7.0, f2, 14.4, 90, 2.2, 1.1, False, 5)
    folhas_soltas(i, 7.0, f2 + 0.81, 14.3, 0.45, 8, 5)
    globo(i, 9.6, f2, 16.2, 0.4)
    telescopio(i, 9.4, f2, 12.9, 60)
    escudos_parede(i, 8.4, f2 + 1.3, z0 + 0.3, 0, 2)
    caixa(i, 4.2, f2, 15.9, 90, 'castelo')
    lanterna(i, 7.0, f2 + 1.95, 14.4, tipo='teto', haste=3.36, alcance=8)
    saque(i, 7.0, f2 + 0.81, 14.9, 0, 'Office', 0.5, 1)
    area('pedagio3', (a0 + a1) / 2, f2, (z0 + z1) / 2, a1 - a0, 3.2, z1 - z0)


def candeeiro():
    b = bloco('candeeiro')
    x0, x1, z0, z1, f1, beiral = -9.6, -rua, 16.0, 21.6, 3.2, 5.9
    t = 0.35
    fs = [furo(x1 - t / 2, 17.3, 1.3, 0.06, 2.36, 'porta', folha=True, **madeira), furo(x1 - t / 2, 19.7, 2.0, 0.85, 2.35, 'vazia', coluna=False, **madeira), furo(x0 + t / 2, 18.8, 1.4, 0.9, 2.4, 'janela_arco', **madeira)]
    caixa_casa(b, x0, x1, z0, z1, 0.0, f1 - 0.2, t, fs, 'castelo', cunhal=0.6, seed=121)
    a0, a1 = x0 - 0.35, x1 + 0.35
    fs1 = [furo(a1 - 0.15, z, 0.95, f1 + 0.9, f1 + 2.1, 'janela_arco', **madeira) for z in (17.6, 20.0)] + [furo(a0 + 0.15, 18.8, 1.5, f1 + 0.85, f1 + 2.1, 'vazia', **madeira), furo(-6.6, z1 - 0.15, 0.95, f1 + 0.9, f1 + 2.1, 'janela_arco', **madeira)]
    andar_enxaimel(b, a0, a1, z0, z1, f1 - 0.2, beiral - f1 + 0.2, fs1, estilo('reboco_creme', base='PlasterOchre', tons=('PlasterOchre', 'PlasterCream')), seed=122)
    L = math.ceil((f1 - 0.06) / 0.221 - 1e-6) * 0.28
    laje(b, x0, x1, z0, z1, 0.06, 0.34, 'WoodDark', piso='tabua', seed=51)
    laje(b, a0, a1, z0, z1, f1, 0.2, 'PlankDark', furos=[(-4.6 - L, -5.6, z1 - t - 1.62, z1)], piso='tabua', teto='WoodDark', seed=52)
    vigamento(b, x0 + t, x1 - t, z0 + t, z1 - t - 1.7, f1 - 0.2, 'x', 1.4, 0.2, 0.18)
    escada(b, -4.6, z1 - t - 0.8, -90, 0.06, f1, 1.5, 'WoodLight', 'WoodDark', ('madeira', None), 0.28, False, 0.221)
    gradil(b, (-5.6, z1 - t - 1.62), (-4.6 - L + 0.1, z1 - t - 1.62), f1, 0.95, 'WoodDark')
    telhado(b, a0, a1, z0, z1, beiral, 4.3, 'z', 'ardosia_escura', 0.4, estilo('reboco_creme', base='PlasterOchre'), 0.3, seed=53, ponta=True, dentro='reboco')
    tesouras(b, a0, a1, z0, z1, beiral, 4.3, 'z')
    chamine(b, -8.6, beiral + 1.4, 17.0, 3.6, 0.8, 0.8, seed=8)
    balanco(b, -1, z0, z1, -x0)
    placa_rua(b, x1 + 0.38, 3.35, 18.4, 90, 'vela')
    with b.frame(x1, 0, 19.7, 90):
        b.d.tijolo(-1.2, 0.76, 0, 1.2, 0.85, 0.45, 'WoodLight')
        for q in range(9): b.d.tube((-1.0 + q * 0.25, 0.85, 0.22), (-1.0 + q * 0.25, 1.0 + 0.08 * (q * 7 % 4), 0.22), 0.04, None, 6, 'MushroomCream' if q % 3 else 'CastleBanner'), b.g.rings([[(-1.0 + q * 0.25 + math.cos(math.tau * s / 4) * 0.02, 1.03 + 0.08 * (q * 7 % 4), 0.22 + math.sin(math.tau * s / 4) * 0.02) for s in range(4)], [(-1.0 + q * 0.25, 1.12 + 0.08 * (q * 7 % 4), 0.22)] * 4], 'Flash', (True, False))
        p = [(-1.35, 2.35, 0.85), (1.35, 2.35, 0.85), (1.35, 2.8, 0.02), (-1.35, 2.8, 0.02)]
        for vira in (1, -1): b.d.quad(*p[::vira], 'CastleBanner' if vira > 0 else 'CastleBannerDark')
    i = bloco('candeeiro1')
    caldeirao(i, -8.3, 0.06, 17.6, 1.35, cheio='MushroomCream')
    balcao(i, -7.4, -5.2, 18.3, 18.95, 0.06, 0.95)
    velas(i, -6.9, 1.01, 18.6, 6, 0.2, 3)
    velas(i, -5.8, 1.01, 18.6, 7, 0.22, 5)
    for z in (17.2, 18.0):
        i.m.tube((-6.6, 2.35, z), (-4.6, 2.35, z), 0.025, None, 4, 'WoodDark')
        for q in range(9):
            i.m.tube((-6.5 + q * 0.22, 2.33, z), (-6.5 + q * 0.22, 2.12, z), 0.004, None, 3, 'Rope', (False, False), False)
            i.m.tube((-6.5 + q * 0.22, 2.12, z), (-6.5 + q * 0.22, 1.82, z), 0.028, 0.034, 5, 'MushroomCream')
    prateleira(i, x0 + t, 1.2, 20.4, 90, 1.5, 2, seed=8)
    estante_livros(i, -8.2, 0.06, z0 + t, 0, 1.4, 2.2, seed=9, cheio=0.5)
    velas(i, -8.8, 0.06, 19.6, 8, 0.3, 7)
    luz(i, -6.4, 1.7, 18.4, 'TorchGlow', 9, 1.9, 0.14)
    saque(i, -6.3, 1.01, 18.6, 0, 'Market', 0.5, 1)
    saque(i, -5.0, 0.06, 16.9, 0, 'Tools')
    area('candeeiro1', (x0 + x1) / 2, 0.06, (z0 + z1) / 2, x1 - x0, 3.0, z1 - z0)
    i = bloco('candeeiro2')
    cama(i, -9.2, f1, 17.3, 0, 1.1, 'PaintGreen', seed=6)
    caixa(i, -5.0, f1, 16.8, 0, 'castelo')
    cadeira(i, -4.6, f1, 18.9, -90)
    mesinha(i, -5.5, f1, 18.7, 0.45, seed=12, bancos=0)
    livro_aberto(i, -5.5, f1 + 0.78, 18.9, 70, 0.8)
    velas(i, -9.3, f1, 19.2, 5, 0.2, 9)
    luz(i, -7.0, f1 + 1.9, 18.4, 'TorchGlow', 7.5, 1.4, 0.12)
    saque(i, -7.6, f1, 17.2, 0, 'Bedroom')
    area('candeeiro2', (a0 + a1) / 2, f1, (z0 + z1) / 2, a1 - a0, 3.2, z1 - z0)


def capela():
    b = bloco('capela')
    x0, x1, z0, z1, h = rua, 9.6, 19.9, 27.3, 6.4
    t, zc = 0.6, (19.9 + 27.3) / 2
    X0, X1, Z0, Z1 = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2
    pts = [(X0, Z1), (X1, Z1), (X1 + 1.9, zc + 1.7), (X1 + 1.9, zc - 1.7), (X1, Z0), (X0, Z0)]
    fs = [furo(X0, zc, 2.2, 0.05, 3.7, 'portal', larg=0.34), furo(X0, zc, 1.5, 4.5, 6.0, 'vitral')]
    fs += [furo(x, z, 1.1, 1.7, 5.4, 'vitral') for x in (6.3, 8.6) for z in (Z0, Z1)]
    fs += [furo(X1 + 1.9, zc, 1.9, 1.5, 5.6, 'vitral'), furo(X1 + 0.95, zc + 2.55, 1.0, 1.7, 5.4, 'vitral'), furo(X1 + 0.95, zc - 2.55, 1.0, 1.7, 5.4, 'vitral')]
    paredes(b, pts, 0, h, t, fs, fora='castelo', dentro='nobre', cunhal=0.7, seed=131)
    fita(b, desloca(horario(pts), t / 2), h - 0.3, 0.3, 0.2, 'CastleStoneLight', True, 'k')
    laje_pol(b, desloca(horario(pts), t / 2 - 0.02), 0.05, 0.45, 'CastleStone')
    pavimento(b, x0 + t, x1 - t, z0 + t, z1 - t, 0.05, 'nobre', seed=61)
    for x in (4.9, 7.4):
        for s, z in ((-1, z0), (1, z1)): contraforte(b, x, z, 0 if s > 0 else 180, 0, h - 0.6, 0.6, 0.55 if s < 0 else 0.7, 2, seed=62 + s)
    telhado(b, x0, X1 + 0.1, z0, z1, h, 5.4, 'x', 'ardosia', 0.35, 'castelo', 0.5, seed=63, dentro='nobre', abas=(True, True))
    tesouras(b, x0 + 0.6, X1, z0 + 0.3, z1 - 0.3, h, 5.2, 'x', 2.0)
    topo = (X1 + 0.2, h + 4.4, zc)
    c = [(X1 + 0.1, h - 0.05, Z1 + 0.55), (X1 + 2.35, h - 0.05, zc + 1.95), (X1 + 2.35, h - 0.05, zc - 1.95), (X1 + 0.1, h - 0.05, Z0 - 0.55)]
    for a, d in zip(c, c[1:]): agua(b, a, d, topo, topo, 'ardosia', seed=64)
    remate(b, X1 + 0.2, h + 4.3, zc, 1.3)
    with b.frame(x0 + 0.1, h + 4.2, zc):
        for s in (-1, 1): b.k.tijolo(-0.25, 0, s * 0.62 - 0.16, 0.25, 2.1, s * 0.62 + 0.16, 'CastleStone', sem='b')
        b.k.tijolo(-0.32, 2.1, -0.85, 0.32, 2.35, 0.85, 'CastleStoneLight')
        piramide(b, -0.3, 0.3, -0.8, 0.8, 2.35, 1.1, 'ardosia', 0.12, 0.7, seed=65, ponta=False)
        b.d.rings([[(math.cos(math.tau * i / 8) * q, 1.75 + v, math.sin(math.tau * i / 8) * q) for i in range(8)] for q, v in ((0.08, 0), (0.2, -0.08), (0.26, -0.42), (0.36, -0.58))], 'Brass', (True, True), True)
        remate(b, 0, 3.35, 0, 0.9)
    balanco(b, 1, z0, z1, x1)
    i = bloco('capela1')
    altar_lume(i, 9.6, 0.05, zc, -90, 2.3)
    for x in (5.2, 6.4, 7.6):
        for s in (-1, 1):
            if x < 7 or s < 0: banco_capela(i, x, 0.05, zc + s * 1.85, 90, 1.9, quebrado=(x == 5.2 and s > 0))
    tapete(i, 4.4, 8.4, zc - 0.55, zc + 0.55, 0.05, 'CastleBanner', eixo='x')
    for s in (-1, 1):
        estatua(i, 8.9, 0.05, zc + s * 2.85, -90, 1.15, 'lume', h_base=0.7)
        castical(i, 8.4, 0.25 - 0.2 + 0.0, zc + s * 1.1, 5, alto=True)
    velas(i, 4.5, 0.05, zc + 2.9, 9, 0.35, 12)
    lustre(i, 6.4, 3.8, zc, 0.8, 8, 3.0, 11, 1.9)
    caixa(i, 7.8, 0.05, zc + 2.0, -90, 'nobre')
    saque(i, 6.4, 0.05, zc + 3.0, 0, 'Church')
    saque(i, 4.6, 0.05, zc - 2.9, 0, 'Church')
    area('capela1', 7.0, 0.05, zc, 8.6, 9.5, 7.4)
