from ABISMO_afundado_salao import *

ala = dict(x0=-25.6, x1=-9.6, z0=-27.4, z1=-4.8)
andar_a, andar_b, beiral_ala = 0.6, 5.0, 9.4
nave_c = dict(x0=10.4, x1=24.6, z0=-31.4, z1=-8.8)


def ala_real():
    b = bloco('ala')
    x0, x1, z0, z1, t = ala['x0'], ala['x1'], ala['z0'], ala['z1'], 0.9
    X0, X1, Z0, Z1 = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2
    fs = [furo(X0, z, 1.3, andar_a + 1.0, andar_a + 3.0, 'janela' if k % 2 else 'vazia') for k, z in enumerate((-24.4, -19.4, -14.6))] + [furo(X0, z, 1.2, andar_b + 0.9, andar_b + 2.9, 'janela') for z in (-23.6, -15.4, -10.4)]
    fs += [furo(X0, -8.4, 1.4, andar_a, andar_a + 2.4, 'porta', folha=True), furo(X0, -19.6, 1.5, andar_b, andar_b + 2.6, 'arco')]
    fs += [furo(X0, -21.0, 2.6, raso, -1.2, 'arco'), furo(X0, -12.0, 1.4, raso + 1.6, -2.0, 'grade')]
    fs += [furo(x, Z1, 1.3, andar_a + 1.0, andar_a + 3.0, 'janela') for x in (-22.6, -13.4)] + [furo(x, Z1, 1.2, andar_b + 0.9, andar_b + 2.9, 'janela') for x in (-22.6, -17.6, -12.6)] + [furo(-18.0, Z1, 1.5, andar_a, andar_a + 2.5, 'porta', folha=True)]
    fs += [furo(x, Z0, 1.3, andar_a + 1.0, andar_a + 3.0, 'vazia') for x in (-20.8, -13.2)] + [furo(x, Z0, 1.3, andar_b + 0.9, andar_b + 3.1, 'vitral') for x in (-15.6, -12.4)] + [furo(-24.0, Z0, 1.3, andar_a, andar_a + 2.4, 'arco')]
    for z in (meios[1], meios[3]): fs.append(furo(X1, z, 1.5, andar_a, andar_a + 2.6, 'vao'))
    fs.append(furo(X1, -24.6, 1.6, raso, raso + 2.6, 'vao'))
    paredes(b, ret(X0, X1, Z0, Z1), -7.6, beiral_ala + 7.6, t, fs, fora=molhado, dentro=[(agua_y + 0.35, 'lodo'), (andar_b - 0.2, 'sala'), (None, 'reboco')], cunhal=0.9, seed=501, tampa=False)
    for y in (0.1, andar_b - 0.3): fita(b, [(x1, z1), (x0, z1), (x0, z0), (x1, z0)][::-1], y, 0.28, 0.14, 'CastleStoneLight', False, 'd')
    laje(b, X0, X1, Z0, Z1, raso, 0.6, 'CastleStoneDark', piso='cripta', seed=502)
    laje(b, X0, X1, Z0, Z1, andar_a, 0.4, 'CastleStoneDark', furos=[(-24.8, -22.93, -22.6, -17.1), (-13.4, -11.0, -25.4, -22.8)], piso='lajota', teto='CastleStone', seed=503)
    laje(b, X0, X1, Z0, Z1, andar_b, 0.35, 'PlankDark', furos=[(-24.8, -22.9, -13.5, -9.6)], piso='tabua', teto='WoodDark', seed=504)
    vigamento(b, -22.6, x1 - t, z0 + t, z1 - t, andar_b - 0.35, 'x', 2.4)
    escada_quebrada(b)
    escada(b, -23.8, -15.2, 0, andar_a, andar_b, 1.7, 'WoodLight', 'WoodDark', (None, 'madeira'), 0.28, False, 0.221)
    gradil(b, (-22.85, -9.6), (-22.85, -13.5), andar_b, 0.95, 'WoodDark')
    gradil(b, (-24.6, -13.5), (-22.85, -13.5), andar_b, 0.95, 'WoodDark')
    gradil(b, (-22.93, -17.1), (-22.93, -22.6), andar_a)
    gradil(b, (-24.65, -17.1), (-22.93, -17.1), andar_a)
    muro(b, (-9.9 - 0.7, -16.6), (-22.4, -16.6), andar_a, 4.05, 0.35, [(3.4, 1.4, andar_a, andar_a + 2.4, 'porta')], fora='sala', dentro='sala', seed=505, tampa=False)
    muro(b, (-19.0, z0 + t), (-19.0, -16.8), andar_b, 4.35, 0.3, [(6.6, 1.3, andar_b, andar_b + 2.3, 'porta')], fora='reboco', dentro='reboco', seed=506, tampa=False)
    muro(b, (-10.5, -14.4), (-22.8, -14.4), andar_b, 4.35, 0.3, [(6.0, 1.3, andar_b, andar_b + 2.3, 'porta')], fora='reboco', dentro='reboco', seed=507, tampa=False)
    telhado(b, x0, x1, z0, z1, beiral_ala, 6.6, 'z', 'ardosia', 0.5, 'castelo', t, falhas=[(1, 7.4, 3.6, 1.6, 6.6)], seed=508)
    tesouras(b, x0 + 0.2, x1 - 0.2, z0, z1, beiral_ala, 6.6, 'z', 3.2)
    for z in (-21.6, -13.0): lucarna(b, x0 + 1.0, beiral_ala + 0.72, z, -90, 1.4, 1.6, 2.0, seed=round(-z), inclina=0.825)
    chamine(b, x1 - t / 2, beiral_ala - 0.3, -21.0, 2.4, 1.0, 1.3, seed=21, vasos=2)
    sacada(b, x0, andar_b, -19.6, -90, 4.2, 1.6, cheia=True)
    m = 1.9
    tx, tz = x0 - 1.4, z1 + 1.4
    fs2 = [furo(tx + a * (m - 0.3), tz + c * (m - 0.3), 1.0, 15.6, 18.2, 'ogiva', ornado=False) for a, c in ((1, 0), (-1, 0), (0, 1), (0, -1))] + [furo(tx, tz + m - 0.3, 0.9, 11.2, 13.0, 'janela'), furo(tx - m + 0.3, tz, 0.9, 11.2, 13.0, 'janela')]
    paredes(b, ret(tx - m + 0.3, tx + m - 0.3, tz - m + 0.3, tz + m - 0.3), beiral_ala - 1.6, 11.4, 0.6, fs2, fora='castelo', dentro='sala', cunhal=0.7, seed=509)
    talude(b, ret(tx - m, tx + m, tz - m, tz + m), beiral_ala - 2.8, beiral_ala - 1.5, -0.35, 'castelo', seed=510, pedras=False)
    fita(b, ret(tx - m, tx + m, tz - m, tz + m), 14.6, 0.3, 0.16, 'CastleStoneLight', True, 'd')
    fita(b, ret(tx - m, tx + m, tz - m, tz + m), 18.8, 0.4, 0.28, 'CastleStoneLight', True, 'k')
    piramide(b, tx - m, tx + m, tz - m, tz + m, 19.2, 8.2, 'ardosia', 0.4, seed=512, bandeira='CastleBanner')
    luz(b, tx, 17.0, tz, 'TorchGlow', 9, 1.6, 0.1)
    for z in (-24.6, -17.0, -10.0): contraforte(b, x0, z, -90, -7.0, 3.4, 1.0, 1.4, 2, estilo('castelo', relevo=0.05), seed=round(-z))


def escada_quebrada(b):
    escada(b, -23.8, -17.4, 180, -3.7, andar_a, 1.7, 'CastleStone', 'CastleStoneDark', ('ferro', None), 0.247, False, 0.206)
    entulho(b, -23.2, raso, -15.4, 1.7, 12, 0.8, 511)


def quartos():
    i = bloco('biblioteca')
    y = andar_a
    for k, (x, z, yaw) in enumerate(((-11.0, -7.0, -90), (-11.0, -9.4, -90), (-19.8, -5.72, 180), (-16.0, -5.72, 180))): estante_livros(i, x if k < 2 else x, y, z, yaw, 1.8 if k < 2 else 1.7, 2.6, seed=520 + k, cheio=0.75, escada_=k == 0)
    escrivaninha(i, -16.4, y, -10.6, 160, 1.8, seed=521)
    cadeira(i, -16.2, y, -9.4, 170, alta=True, almofada='CastleBanner')
    leitoril(i, -20.4, y, -12.6, 40)
    globo(i, -13.4, y, -13.0, 0.5, 4)
    tapete(i, -18.6, -13.4, -13.4, -8.4, y, 'CastleRoof')
    folhas_soltas(i, -14.4, y, -9.2, 1.2, 12, 522)
    pilha_livros(i, -18.0, y, -15.8, 6, 523, True)
    pilha_livros(i, -12.0, y, -15.6, 5, 524)
    lustre(i, -16.0, y + 2.9, -11.0, 1.0, 9, 0.7, 11, 2.0)
    caixa(i, -20.6, y, -15.6, 0, 'castelo')
    saque(i, -16.4, y + 0.81, -10.6, 0, 'Office', 0.4, 1)
    saque(i, -13.0, y, -7.4, 0, 'Office')
    posto(i, -14.6, y, -14.6, 0, 'armadura_oca', 10)
    area('biblioteca', -17.6, y, -10.8, 14, 4, 11)
    i = bloco('mergulhador')
    zc = -21.6
    cama_campo(i, -20.9, y, -24.4, 8)
    papel(i, -20.0, y + 0.47, -23.5, 100, 'abismo_mergulho')
    caixa_mer(i, -19.8, y, -23.6, 10, 0.7, 0.46, 0.5)
    mesa_campo(i, -16.4, y, -26.0, 0, 1.9, 0.75, itens=('amostras', 'papeis', 'cafe'), seed=531)
    cadeira(i, -16.4, y, -25.0, 180, 'SteelGrayDark')
    quadro_notas(i, -19.0, y, -17.4, 180, 1.8, 1.2, True, 532)
    for q in range(5): cilindro_ar(i, -16.9 + 0.36 * q, y, -17.2, vazio=q > 2)
    cilindro_ar(i, -11.6, y, -21.2, deitado=True)
    varal_mergulho(i, (-12.5, y + 2.3, -16.79), (-10.53, y + 2.3, -18.9))
    refletor(i, -14.6, y, -22.0, 120, 1.9, True, 'Frost', 10, 2.0, False)
    compressor(i, -11.6, y, -26.0, -30)
    for px, pz in ((-13.4, -22.8), (-11.0, -22.8), (-13.4, -25.4), (-11.0, -25.4)): i.m.tube((px, y, pz), (px, y + 0.95, pz), 0.03, None, 5, 'JumpOrange')
    i.d.path([(-12.2, y + 2.6, -24.1), (-12.1, y, -24.0), (-12.3, -3.4, -24.2), (-12.0, raso + 0.3, -24.0)], 0.025, 4, 'JumpOrange', smooth=False)
    i.m.tijolo(-13.6, y + 2.5, -24.2, -10.8, y + 2.62, -24.0, 'DrillPaint')
    for px in (-13.6, -10.8): i.m.tijolo(px - 0.06, y, -24.16, px + 0.06, y + 2.5, -24.04, 'DrillPaint')
    luz(i, -12.2, -4.2, -24.0, 'Frost', 8, 1.6, 0.02, 0.6)
    for q, (x, z) in enumerate(((-16.8, -20.0), (-16.0, -19.6), (-17.4, -19.2))): peca_catalogada(i, x, y, z, q)
    caixa(i, -10.9, y, -19.6, -90, 'militar')
    saque(i, -18.0, y, -20.6, 0, 'Fishing')
    saque(i, -16.0, y + 0.77, -26.0, 0, 'Camp', 0.4, 1)
    cabo(i, [(-14.8, y + 0.03, -22.2), (-12.4, y + 0.03, -19.8), (-9.9, y + 0.03, -19.6)], seed=533)
    area('mergulhador', -17.0, y, zc, 14, 4, 9.6)
    i = bloco('quartorainha')
    y = andar_b
    cama(i, -13.0, y, -24.8, 0, 2.0, 'CastleBanner', True, True, seed=541)
    tapete(i, -15.6, -10.8, -23.6, -19.0, y, 'CastleBanner')
    espelho(i, -17.4, y, -26.0, 20, 0.95, 2.0)
    bau(i, -13.0, y, -22.4, 180, 1.2)
    escrivaninha(i, -11.4, y, -18.0, -90, 1.6, seed=542)
    cadeira(i, -12.4, y, -18.0, 90, alta=True, almofada='CastleBannerDark')
    quadro(i, -18.85, y + 1.9, -22.4, 90, 1.3, 1.6, 'veu', 3)
    quadro(i, -18.85, y + 1.9, -25.0, 90, 0.9, 1.2, 'retrato', 4)
    cortina(i, -15.6, y + 3.4, -26.49, 0, 1.9, 3.2, aberta=0.5)
    armila(i, -17.4, y, -16.6, 0.7)
    lareira(i, ala['x1'] - 0.9, y, -21.0, -90, 2.2, beiral_ala - y, 0.7)
    lustre(i, -14.4, y + 2.9, -21.0, 1.0, 9, 1.2, 11, 2.0)
    caixa(i, -18.2, y, -18.4, 90, 'nobre')
    saque(i, -11.6, y + 0.81, -18.2, 0, 'Clothing', 0.4, 1)
    saque(i, -15.4, y, -18.6, 0, 'Bedroom')
    posto(i, -14.8, y, -16.4, 180, 'capitao_oco', 12)
    area('quartorainha', -14.4, y, -20.8, 9.2, 5, 12)
    i = bloco('salinha')
    cadeira(i, -21.4, y, -24.6, 40, alta=True, bracos=True, almofada='CastleRoof')
    cadeira(i, -22.8, y, -22.4, 100, alta=True, bracos=True, almofada='CastleRoof')
    mesinha(i, -22.2, y, -23.8, 0.5, 551, 0)
    tapecaria(i, -21.8, y + 3.3, -14.525, 180, 2.6, 2.8, 'veu')
    luz(i, -22.2, y + 1.55, -23.8, 'TorchGlow', 6, 1.2, 0.12)
    saque(i, -20.4, y, -18.4, 0, 'Living')
    caixa(i, -24.0, y, -25.6, 45, 'castelo')
    area('salinha', -22.0, y, -20.8, 6, 5, 12)
    i = bloco('guardaroupa')
    for q in range(3): bau(i, -12.0 - 1.4 * q, y, -5.9, 180, 1.1)
    armadura(i, -20.6, y, -6.4, 180, 1.0, 'espada', seed=17)
    biombo(i, -14.0, y, -11.2)
    espelho(i, -10.35, y, -9.4, -90)
    lanterna(i, -16.0, y + 2.4, -9.8, tipo='teto', haste=6.68, alcance=10)
    saque(i, -13.4, y, -8.0, 0, 'Clothing')
    saque(i, -18.4, y, -12.0, 0, 'Bedroom')
    area('guardaroupa', -17.0, y, -9.8, 14, 5, 9)
    i = bloco('adega')
    y = raso
    pipas(i, -20.4, y, -25.6, 0, 4, 1.5, 2)
    pipas(i, -15.2, y, -6.6, 180, 3, 1.5, 1)
    for q in range(3):
        with i.frame(-19.0 + 2.6 * q, agua_y - 0.1, -12.0 - 3.2 * (q % 2), 40 * q, 76, 12): barril(i, 0, -0.4, 0, s=0.9)
    cristais(i, -11.6, y, -14.0, 1.0, 2.4, 8, nucleo='LumeCyan', cores=('LumeBlue', 'LumeTeal'), seed=561)
    cristais(i, -23.8, y, -24.6, 0.8, 1.8, 7, nucleo='LumeCyan', cores=('LumeBlue', 'LumeTeal'), seed=562)
    luz(i, -15.6, y + 2.2, -15.0, 'LumeTeal', 14, 2.2, 0.03, 0.4)
    for x in (-20.6, -15.2):
        for z in (-21.6, -16.0, -10.4): coluna(i, x, z, y, andar_a - 0.4, 0.42, 'CastleStoneDark', n=8)
    caixa(i, -13.0, y, -18.4, 0, 'castelo')
    saque(i, -17.8, y, -22.4, 0, 'Bar')
    nenufares(i, -21.0, -20.0, 1.6, 6, 563)
    area('adega', -17.6, y, -16.0, 15, 6, 21, 0, True)


def cama_campo(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.box((0, 0.4, 0), (0.75, 0.05, 1.9), 'ClothOlive')
        for zz in (-0.8, 0, 0.8):
            for s in (-1, 1): k.tube((s * 0.36, 0, zz), (-s * 0.1, 0.38, zz), 0.018, None, 4, 'MetalLight', (False, False))
        k.box((0, 0.47, 0.25), (0.78, 0.08, 1.2), 'ClothNavy', (4, 0, 2), 0.03)
        k.box((0, 0.48, -0.75), (0.5, 0.12, 0.3), 'ClothWhite', bevel=0.04)
        b.solido(-0.38, 0, -0.95, 0.38, 0.45, 0.95)


def cilindro_ar(b, x, y, z, vazio=False, deitado=False, yaw=0):
    with b.frame(x, y + (0.13 if deitado else 0), z, yaw + 40 * deitado, 90 if deitado else 0):
        k = b.m
        k.tube((0, 0.0 if not deitado else -0.35, 0), (0, 0.62 if not deitado else 0.27, 0), 0.12, None, 9, 'Hazard' if not vazio else 'SteelGrayDark')
        y0 = 0.62 if not deitado else 0.27
        k.tube((0, y0, 0), (0, y0 + 0.08, 0), 0.12, 0.04, 9, 'Hazard' if not vazio else 'SteelGrayDark')
        k.tube((0, y0 + 0.08, 0), (0, y0 + 0.16, 0), 0.03, None, 5, 'Brass')
        k.tube((-0.06, y0 + 0.13, 0), (0.06, y0 + 0.13, 0), 0.02, None, 5, 'Rubber')
        k.tube((0, y0 - 0.2, 0), (0, y0 - 0.14, 0), 0.125, None, 9, 'LabWhite', (False, False))


def varal_mergulho(b, p, q):
    corda(b, p, q, 0.012, 0.12, 'Rope', 6, 'm')
    p, q = Vector(p), Vector(q)
    k = b.m
    c = p.lerp(q, 0.3) - Vector((0, 0.1, 0))
    with b.frame(c.x, c.y, c.z, math.degrees(math.atan2((q - p).x, (q - p).z)) - 90):
        k.box((0, -0.42, 0), (0.5, 0.72, 0.09), 'Rubber', bevel=0.03)
        for s in (-1, 1):
            k.box((s * 0.33, -0.36, 0), (0.14, 0.62, 0.08), 'Rubber', (0, 0, s * 9), 0.02)
            k.box((s * 0.13, -1.12, 0), (0.18, 0.78, 0.09), 'Rubber', (0, 0, s * 2), 0.02)
            k.box((s * 0.33, -0.3, 0.05), (0.15, 0.08, 0.02), 'JumpOrange', (0, 0, s * 9))
        k.box((0, -0.3, 0.05), (0.28, 0.1, 0.02), 'JumpOrange')
        for s in (0.95, 1.2): k.box((s, -0.3, 0), (0.2, 0.5, 0.03), 'Hazard', (0, 0, 3), 0.01)
        k.box((1.75, -0.14, 0), (0.26, 0.18, 0.1), 'VisorGlass', bevel=0.03)
        k.box((1.75, -0.14, -0.05), (0.3, 0.22, 0.05), 'Rubber', bevel=0.02)


def compressor(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tube((-0.45, 0.3, 0), (0.45, 0.3, 0), 0.22, None, 9, 'HullRed')
        k.box((0.0, 0.62, 0), (0.6, 0.3, 0.32), 'DrillIron', bevel=0.03)
        with b.frame(-0.38, 0.62, 0.2): roda(b, 0, 0, 0, 0.2, 5, 'DrillIron', 'DrillSteel')
        for s in (-1, 1): k.box((s * 0.36, 0.05, 0), (0.08, 0.1, 0.4), 'DrillIron')
        k.path([(0.45, 0.4, 0), (0.9, 0.1, 0.2), (1.2, 0.03, 0.8), (0.6, 0.03, 1.4)], 0.02, 5, 'Rubber', smooth=False)
        b.solido(-0.5, 0, -0.22, 0.5, 0.78, 0.22)


def peca_catalogada(b, x, y, z, n):
    k = b.m
    k.tijolo(x - 0.28, y, z - 0.22, x + 0.28, y + 0.05, z + 0.22, 'LabWhite', sem='b')
    if n == 0: jarro(b, x, y + 0.05, z, 'CastleRoof', 1.1)
    elif n == 1: caveira(b, x, y + 0.05, z, 30)
    else: caneco(b, x, y + 0.05, z, 'AgedGold', 1.7, True)
    k.tijolo(x + 0.12, y + 0.05, z + 0.14, x + 0.26, y + 0.12, z + 0.16, 'Hazard', sem='b')


def biombo(b, x, y, z):
    for i in range(3):
        with b.frame(x + 0.62 * i, y, z + 0.12 * (i % 2), 14 if i % 2 else -14):
            b.m.tijolo(-0.32, 0.08, -0.025, 0.32, 1.75, 0.025, 'WoodDark')
            for u in (-0.25, 0.25): b.m.tijolo(u - 0.035, 0.0, -0.07, u + 0.035, 0.09, 0.07, 'WoodDark')
            for s in (-1, 1): b.m.tijolo(-0.27, 0.16, s * 0.026 - 0.002, 0.27, 1.67, s * 0.026 + 0.002, 'CastleBanner' if i % 2 else 'CastleRoof')
            b.solido(-0.32, 0, -0.04, 0.32, 1.75, 0.04)


def capela_submersa():
    b = bloco('capelalago')
    x0, x1, z0, z1, t, h = nave_c['x0'], nave_c['x1'], nave_c['z0'], nave_c['z1'], 0.9, 15.4
    X0, X1, Z0, Z1, xc, y = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2, 17.5, capela_piso
    pts = [(X0, Z1), (X1, Z1), (X1, Z0), (xc + 3.0, Z0 - 3.2), (xc - 3.0, Z0 - 3.2), (X0, Z0)]
    zs = (-12.6, -18.0, -23.4, -28.6)
    fs = [furo(X1, z, 2.0, -4.6, 5.4, 'vitral') for z in zs[:1] + zs[2:]] + [furo(X1, zs[1], 2.0, -4.6, 5.4, 'quebrada', falta=0.7)]
    fs += [furo(X0, z, 1.7, 2.4, 5.6, 'vitral') for z in (-18.0, -23.4)] + [furo(X0, meios[1], 1.5, mezanino, mezanino + 2.6, 'vao')]
    fs += [furo(xc, Z0 - 3.2, 2.6, -4.2, 5.8, 'vitral')] + [furo(xc + s * 5.0, Z0 - 1.6, 1.8, -4.2, 5.4, 'vitral') for s in (-1, 1)]
    fs += [furo(xc, Z1, 2.4, 1.6, 6.4, 'vitral'), furo(x1 - 2.6, Z1, 1.5, mezanino, mezanino + 2.5, 'porta', folha=True), furo(xc, Z1, 2.2, y, -3.6, 'ogiva')]
    paredes(b, pts, y - 1.4, h + 1.4, t, fs, fora=molhado, dentro=[(agua_y + 0.35, 'lodo'), (None, 'nobre')], cunhal=0.9, seed=601, tampa=False)
    topo = y + h
    casca = desloca(horario(pts), t / 2)
    fita(b, casca, topo - 0.4, 0.4, 0.26, 'CastleStoneLight', True, 'k')
    for z in (-15.3, -20.7, -26.0): contraforte(b, x1, z, 90, -8.4, topo - 1.2, 1.0, 1.9, 3, estilo('castelo', relevo=0.05), seed=round(-z))
    laje(b, X0, X1, -24.0, Z1, y, 0.7, 'CastleStoneDark', furos=[], piso='nobre', seed=602)
    laje_pol(b, [(X0, -27.6), (X1, -27.6), (X1, Z0), (xc + 3.0, Z0 - 3.2), (xc - 3.0, Z0 - 3.2), (X0, Z0)], y, 0.7, 'CastleStoneDark')
    laje(b, X0, X1, -27.6, -24.0, y, 0.7, 'CastleStoneDark', furos=[(xc - 1.42, xc + 1.42, -28.0, -24.0)], piso='nobre', seed=603)
    laje(b, X0 + 0.3, X1 - 0.3, -13.0, Z1, mezanino, 0.4, 'CastleStoneDark', piso='lajota', seed=604)
    peitoril(b, (X1 - 0.5, -12.9), (X0 + 0.5, -12.9), mezanino, falhas=0.2, seed=605)
    for x in (xc - 3.4, xc + 3.4): coluna(b, x, -12.7, y, mezanino - 0.4, 0.4, 'CastleStoneLight', feixe=True)
    for z in (-15.3, -20.7, -26.0):
        for s in (-1, 1): pilastra(b, xc + s * 6.18, z, -90 * s, y, topo - 1.6, 0.7, 0.3)
        nervura(b, [(xc + u, topo - 3.0 + v, z) for u, v in curva_arco('ogiva', 12.4, 5.6, 7)], 0.7, 0.55, 'CastleStoneLight', 'k')
    telhado(b, x0, x1, z0 + 0.1, z1, topo, 7.8, 'z', 'ardosia', 0.45, 'castelo', t, falhas=[(1, 3.0, 4.6, 2.2, 7.4), (-1, -4.6, 3.4, 4.0, 8.2)], abas=(True, True), seed=606)
    tesouras(b, x0, x1, z0, z1, topo, 7.6, 'z', 5.2)
    pico = (xc, topo + 6.2, Z0 + 0.3)
    c = [(x1 + 0.1, topo - 0.05, Z0 - 0.2), (xc + 3.4, topo - 0.05, Z0 - 3.9), (xc - 3.4, topo - 0.05, Z0 - 3.9), (x0 - 0.1, topo - 0.05, Z0 - 0.2)]
    for a, d in zip(c, c[1:]): agua(b, a, d, pico, pico, 'ardosia', seed=607)
    agulha(b, xc, topo + 7.2, -19.6, 0.95, 7.4)
    i = bloco('capelalago1')
    altar_lume(i, xc, y, -30.4, 0, 2.8)
    for q, z in enumerate((-15.4, -17.2, -19.0, -20.8, -22.6)):
        for s in (-1, 1):
            if (q, s) == (3, 1):
                with i.frame(xc + 3.4, y + 0.265, z, 160, 70, 0): banco_capela(i, 0, 0, 0, 0, 3.4)
            else: banco_capela(i, xc + s * 3.1, y, z, 180, 3.4, quebrado=(q * 2 + s) % 5 == 0)
    tapete(i, xc - 0.7, xc + 0.7, -24.6, -13.6, y, 'CastleBanner')
    for s in (-1, 1):
        estatua(i, xc + s * 5.2, y, -28.6, -20 * s, 1.7, 'lume', h_base=1.0)
        castical(i, xc + s * 2.2, y, -28.6, 5, 1.2, alto=True)
        cristais(i, xc + s * 5.6, y, -24.4 + s, 0.9, 2.2, 7, cores=('LumeBlue', 'VeilBlue', 'LumeViolet'), nucleo='LumeCyan', seed=610 + s)
    luz(i, xc, y + 2.4, -28.0, 'LumeCyan', 13, 2.4, 0.03, 0.4)
    luz(i, xc, y + 2.0, -18.6, 'LumeTeal', 14, 2.2, 0.03, 0.4)
    for s in (-1, 1): tocha(i, xc + s * 6.18, mezanino + 2.1, -14.5, -90 * s, 9, seed=20 + s)
    with i.frame(xc + 1.65, y, -26.2, 0, 0, 0):
        i.k.tijolo(-0.1, 0, -1.5, 1.6, 0.26, 1.4, 'CastleStoneLight', sem='b')
        i.solido(-0.1, 0, -1.5, 1.6, 0.26, 1.4)
    caixa(i, xc - 5.4, y, -14.4, 90, 'castelo')
    caixa(i, x1 - 2.4, mezanino, -11.6, -160, 'castelo')
    saque(i, xc - 1.4, y, -23.4, 0, 'Church')
    saque(i, xc + 2.6, mezanino, -11.4, 0, 'Church')
    nenufares(i, xc - 3.6, -17.0, 1.7, 7, 613)
    nenufares(i, xc + 4.0, -21.4, 1.5, 6, 614)
    posto(i, xc - 2.0, mezanino, -11.0, 180, 'arqueiro_oco', 8)
    area('capelalago1', xc, y, -20.0, 13, 14, 25, 0, True)


def passagem_da_capela():
    b = bloco('capelalago')
    z = meios[1]
    x0, x1, y = sala_x + 0.5, nave_c['x0'] + 0.1, mezanino
    laje(b, x0, x1, z - 1.35, z + 1.35, y, 0.7, 'CastleStoneDark', piso='lajota', seed=641)
    for s in (-1, 1):
        a, c = ((x1, z - 1.2), (x0, z - 1.2)) if s < 0 else ((x0, z + 1.2), (x1, z + 1.2))
        muro(b, a, c, y, 2.9, 0.35, (), fora='castelo', dentro='sala', seed=642 + s, pedras=False)
        cume = [(x0, y + 3.7, z), (x1, y + 3.7, z)]
        beira = [(x0, y + 2.75, z + s * 1.55), (x1, y + 2.75, z + s * 1.55)]
        agua(b, *((beira[0], beira[1], cume[1], cume[0]) if s > 0 else (beira[1], beira[0], cume[0], cume[1])), 'ardosia', 0.1, seed=643 + s)
    b.d.path([(x0 + 0.5, y - 0.7, z - 1.0), (x0 + 0.5, y - 2.6, z - 1.0)], 0.12, 4, 'CastleStoneDark')
    b = bloco('pontecapela')
    y, larg, xa, xb, zc = 0.0, 1.15, 10.0, 22.0, 2.4
    fim = nave_c['z1'] - 0.3
    base = -7.4
    for x, w in ((13.9, 0.9), (18.0, 0.9)):
        b.k.tijolo(x - w / 2, base, zc - larg + 0.1, x + w / 2, -2.0, zc + larg - 0.1, 'CastleStone', sem='tb')
        b.solido(x - w / 2, base, zc - larg + 0.1, x + w / 2, -0.8, zc + larg - 0.1)
        for s in (-1, 1): b.k.tijolo(x - w / 2 + 0.12, base, zc + s * larg - 0.22, x + w / 2 - 0.12, -1.6, zc + s * larg + 0.22, 'CastleStoneDark', sem='b')
    b.k.tijolo(xb - larg - 0.1, base, zc - larg, xb + larg, -0.7, zc + larg + 0.1, 'CastleStone', sem='bt')
    b.solido(xb - larg - 0.1, base, zc - larg, xb + larg, -0.7, zc + larg + 0.1)
    b.k.tijolo(xb - larg + 0.1, base, -3.6, xb + larg - 0.1, -2.0, -2.7, 'CastleStone', sem='tb')
    b.solido(xb - larg + 0.1, base, -3.6, xb + larg - 0.1, -0.8, -2.7)

    def arcos_(p, q, eixo):
        curva = curva_arco('arco', q - p, 1.15, 6)
        pts = [((p + q) / 2 + u, -2.0 + v) for u, v in curva]
        em = (lambda u, v, s: (u, v, zc + s * larg)) if eixo == 'x' else (lambda u, v, s: (xb + s * larg, v, u))
        for (a, h0), (c, h1) in zip(pts, pts[1:]):
            for s in (-1, 1):
                f = [em(a, h0, s), em(c, h1, s), em(c, -0.05, s), em(a, -0.05, s)]
                b.k.quad(*(f if (s > 0) == (eixo == 'x') else f[::-1]), 'CastleStone')
            f = [em(a, h0, -1), em(c, h1, -1), em(c, h1, 1), em(a, h0, 1)]
            b.k.quad(*(f if eixo == 'x' else f[::-1]), 'CastleStoneDark')
        for s in (-1, 1):
            fora = [em((p + q) / 2 + u * 1.16, -2.0 + v * 1.2 + 0.02, s * 1.035) for u, v in curva]
            dentro_ = [em(u, v, s * 1.035) for u, v in pts]
            for i in range(len(pts) - 1):
                f = [dentro_[i], dentro_[i + 1], fora[i + 1], fora[i]]
                b.d.quad(*(f if (s > 0) == (eixo == 'x') else f[::-1]), 'CastleStoneLight' if i % 2 else 'CastleStoneDark')
    for p, q in ((xa, 13.45), (14.35, 17.55), (18.45, xb - larg - 0.1)): arcos_(p, q, 'x')
    for p, q in ((-2.7, zc - larg), (fim + 0.3, -3.6)): arcos_(p, q, 'z')
    laje(b, xa - 0.1, xb + larg, zc - larg, zc + larg, y, 0.5, 'CastleStoneDark', piso='lajota', seed=645)
    laje(b, xb - larg, xb + larg, fim + 2.4, zc - larg, y, 0.5, 'CastleStoneDark', piso='lajota', seed=646)
    laje(b, xb - larg, xb + larg, fim, fim + 1.5, mezanino, 1.1, 'CastleStoneDark', piso='lajota', seed=647)
    escada(b, xb, fim + 2.42, 180, y, mezanino, larg * 2, 'CastleStoneLight', cheia=True, base=-0.5)
    peitoril(b, (xa + 0.2, zc + larg - 0.16), (xb + larg - 0.16, zc + larg - 0.16), y, falhas=0.2, seed=648)
    peitoril(b, (xb - larg + 0.16, zc - larg + 0.16), (xa + 0.2, zc - larg + 0.16), y, falhas=0.25, seed=649)
    peitoril(b, (xb + larg - 0.16, zc + larg - 0.2), (xb + larg - 0.16, fim + 1.5), y, falhas=0.15, seed=650)
    peitoril(b, (xb - larg + 0.16, fim + 1.5), (xb - larg + 0.16, zc - larg + 0.2), y, falhas=0.15, seed=651)
    for x, z in ((xb + larg - 0.16, zc + larg - 0.16), (xb - larg + 0.16, -3.15)):
        b.k.tijolo(x - 0.24, 0, z - 0.24, x + 0.24, 1.25, z + 0.24, 'CastleStone', sem='b', topo='CastleStoneLight')
        b.g.blob((x, 1.58, z), (0.18, 0.27, 0.18), 'LumeCyan', 0)
        b.d.tube((x, 1.25, z), (x, 1.36, z), 0.2, 0.14, 6, 'VerdigrisDark')
        luz(b, x, 1.8, z, 'LumeCyan', 8, 1.5, 0.03, 0.5)
    hera(b, 16.0, -0.4, zc + larg + 0.02, 0, 2.2, 1.8, 652)
    musgo(b, 20.6, 0.02, zc - 0.5, 0.7, 653)


def agulha(b, x, y, z, r=0.9, h=7.0):
    paredes(b, poligono(x, z, r, 6), y - 1.4, 2.6, 0.2, [furo(*ponto_em(x, z, a, r * 0.86), 0.5, y - 0.6, y + 0.9, 'ogiva', ornado=False) for a in (0, 60, 120, 180, 240, 300)], fora='castelo', dentro='liso', seed=round(x))
    cone(b, x, y + 1.2, z, r * 0.95, h, 6, 'ardosia_escura', 0.2, seed=round(z), solido=False)


def cripta_real():
    b = bloco('criptalago')
    xc, y = 17.5, cripta_piso
    x0, x1, z0, z1 = 12.3, 22.7, -16.6, -3.4
    escada(b, xc, -17.4, 180, y, capela_piso, 2.8, 'CastleStone', 'CastleStoneDark', (None, None), 0.29, True, 0.205, base=y - 0.6)
    for s in (-1, 1):
        a, c = ((xc - 1.75, -28.4), (xc - 1.75, z0)) if s < 0 else ((xc + 1.75, z0), (xc + 1.75, -28.4))
        muro(b, a, c, y - 0.6, capela_piso - y - 0.1, 0.7, (), fora='cripta', dentro='cripta', seed=620 + s, tampa=False)
    muro(b, (xc + 1.8, -28.3), (xc - 1.8, -28.3), y - 0.6, capela_piso - y - 0.1, 0.6, (), fora='cripta', dentro='cripta', seed=622, tampa=False)
    laje(b, xc - 1.8, xc + 1.8, -23.4, z0, capela_piso - 0.72, 0.4, 'CastleStoneDark')
    laje(b, xc - 1.8, xc + 1.8, -28.4, z0 + 0.4, y, 0.6, 'CastleStoneDark', piso='cripta', seed=623)
    alto = -8.0 - y
    paredes(b, ret(x0, x1, z0, z1), y - 0.6, alto + 0.6, 0.8, [furo(xc, z0, 2.6, y, y + 2.7, 'arco')], fora='escuro', dentro='cripta', seed=624, tampa=False)
    laje(b, x0 - 0.4, x1 + 0.4, z0 - 0.4, z1 + 0.4, y, 0.6, 'CastleStoneDark', piso='cripta', seed=625)
    laje(b, x0 - 0.4, x1 + 0.4, z0 - 0.4, z1 + 0.4, -7.6, 0.4, 'CastleStoneDark', teto='CavernRockLight')
    p = -11.4
    escada(b, xc, -13.2, 0, y, p, 6.0, 'CastleStoneLight', 'CastleStone', (None, None), 0.28, True, 0.2)
    Lp = math.ceil((p - y) / 0.2 - 1e-6) * 0.28
    b.k.tijolo(x0 + 0.4, y, -13.2 + Lp, x1 - 0.4, p, z1 - 0.4, 'CastleStone', sem='b', topo='CastleStoneDark')
    b.solido(x0 + 0.4, y, -13.2 + Lp, x1 - 0.4, p, z1 - 0.4)
    for s in (-1, 1):
        x2, x3 = sorted((xc + s * 3.0, xc + s * 4.8))
        b.k.tijolo(x2, y, -13.2 + Lp * 0.4, x3, p, -13.2 + Lp, 'CastleStone', sem='bf', topo='CastleStoneDark')
        b.solido(x2, y, -13.2 + Lp * 0.4, x3, p, -13.2 + Lp)
    pavimento(b, x0 + 0.5, x1 - 0.5, -13.2 + Lp, z1 - 0.4, p, 'nobre', seed=626)
    zm = (z0 + z1) / 2
    for za, zc in ((z0 + 0.4, zm), (zm, z1 - 0.4)): abobada(b, x0 + 0.4, x1 - 0.4, za, zc, -10.4, 2.3, 'CastleStoneDark', 'CastleStoneLight')
    b.v.quad((x0 + 0.42, -12.05, z0 + 0.42), (x0 + 0.42, -12.05, -13.2 + Lp * 0.86), (x1 - 0.42, -12.05, -13.2 + Lp * 0.86), (x1 - 0.42, -12.05, z0 + 0.42), 'LumeTeal')
    b.marca('seco', '', xc, -12.05, zm, 0, x1 - x0 - 0.8, 4.4, z1 - z0 - 0.8)
    i = bloco('criptalago1')
    for s in (-1, 1): sarcofago(i, xc + s * 1.7, p, -5.6, 0, brilho=None, seed=630 + s)
    for s in (-1, 1):
        cristais(i, xc + s * 4.0, p, -4.7, 0.9, 2.3, 8, cores=('LumeBlue', 'VeilBlue', 'LumeViolet'), nucleo='LumeCyan', seed=632 + s)
        estatua(i, xc + s * 4.0, p, -7.6, -90 * s, 1.25, 'espada', h_base=0.5)
        nicho_ossos(i, x0 + 0.42 if s < 0 else x1 - 0.42, -9.9, -9.4, 90 if s < 0 else -90, 1.6, 0.7, 0.05, 634 + s, False)
    for q, (x, z, a) in enumerate(((xc, -4.4, 180), (xc - 0.1, -7.6, 0))): bau(i, x, p, z, a, 1.1, 68, True)
    ouro_solto(i, xc, p, -6.8, 1.3, 34, 636)
    lapide(i, ['DORMEM SOB', 'A AGUA'], xc, p + 1.9, z1 - 0.42, 180, 0.26, cor='CastleStone', moldura_='CastleStoneLight', brilha='LumeCyan')
    velas(i, xc - 1.7, p + 0.98, -5.2, 6, 0.24, 637)
    velas(i, xc + 1.7, p + 0.98, -5.9, 6, 0.24, 638)
    velas(i, xc - 3.0, p, -8.6, 7, 0.3, 639)
    velas(i, xc + 3.0, p, -8.7, 7, 0.3, 640)
    luz(i, xc, p + 1.8, -6.4, 'TorchGlow', 9, 2.2, 0.14)
    luz(i, xc, y + 1.4, -15.0, 'LumeCyan', 9, 2.2, 0.03, 0.4)
    caixa(i, xc - 3.4, p, -6.2, 90, 'nobre')
    caixa(i, xc + 3.4, p, -6.2, -90, 'nobre')
    caixa(i, x0 + 1.3, y, -15.4, 60, 'castelo')
    saque(i, xc, p, -8.4, 0, 'Church')
    som(i, xc, p + 1, -7, 'CrystalHum', 14, 0.4)
    area('criptalago1', xc, y, zm, 10, 6.4, 13)


def ouro_solto(b, x, y, z, r=1.0, n=24, seed=1):
    rng = random.Random(seed)
    for q in range(3): b.m.blob((x + rng.uniform(-0.6, 0.6) * r, y, z + rng.uniform(-0.6, 0.6) * r), (r * 0.42, 0.2, r * 0.36), 'AgedGold', 1, 0.14, seed + q, squash=0.0)
    for q in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        with b.frame(x + math.cos(a) * d, y + 0.01, z + math.sin(a) * d, rng.random() * 360, rng.uniform(-30, 30)): b.m.tube((0, 0, 0), (0, 0.022, 0), 0.055, None, 6, rng.choice(('AgedGold', 'Coin', 'AgedGoldDark')))
    for q in range(3): caneco(b, x + rng.uniform(-1, 1) * r, y, z + rng.uniform(-1, 1) * r, 'AgedGold', 1.4, True, 90 if q else 0)


def casa_dos_barcos():
    b = bloco('barcos')
    x0, x1, z0, z1, t, h = -41.0, -28.6, -15.8, -3.4, 0.7, 5.2
    X0, X1, Z0, Z1, y = x0 + t / 2, x1 - t / 2, z0 + t / 2, z1 - t / 2, -2.3
    fs = [furo(X0, -9.6, 5.4, -7.0, 1.0, 'arco', larg=0.4), furo(X1, -6.0, 1.5, y, y + 2.4, 'porta'), furo(-34.8, Z1, 1.5, y, y + 2.4, 'porta'), furo(-38.0, Z1, 1.1, -0.6, 1.2, 'janela'), furo(-31.4, Z1, 1.1, -0.6, 1.2, 'janela'), furo(-34.8, Z0, 1.4, -0.7, 1.3, 'vazia')]
    paredes(b, ret(X0, X1, Z0, Z1), -7.4, h + 5.1, t, fs, fora=molhado, dentro=molhado_dentro, cunhal=0.7, seed=701, tampa=False)
    topo = h - 2.3
    for zz, d in ((z1 - t - 2.2, 1), (z0 + t, -1)): b.k.tijolo(x0 + t, -7.2, zz, x1 - t, y, zz + 2.2, 'CastleStone', sem='b', topo='CastleStoneDark'), b.solido(x0 + t, -7.2, zz, x1 - t, y, zz + 2.2)
    b.k.tijolo(x1 - t - 2.4, -7.2, z0 + t + 2.2, x1 - t, y, z1 - t - 2.2, 'CastleStone', sem='btf', topo='CastleStoneDark')
    b.solido(x1 - t - 2.4, -7.2, z0 + t + 2.2, x1 - t, y, z1 - t - 2.2)
    for r in ((x0 + t, x1 - t, z1 - t - 2.2, z1 - t), (x0 + t, x1 - t, z0 + t, z0 + t + 2.2), (x1 - t - 2.4, x1 - t, z0 + t + 2.2, z1 - t - 2.2)): pavimento(b, *r, y, 'laje', seed=round(r[2] * 5))
    telhado(b, x0, x1, z0, z1, topo, 4.6, 'x', 'telha_madeira', 0.5, 'castelo', t, falhas=[(1, -2.6, 2.6, 1.0, 4.0)], seed=703, ponta=False)
    tesouras(b, x0, x1, z0, z1, topo, 4.6, 'x', 3.0)
    laje(b, x1 - 0.2, ala['x0'] + 0.3, -9.4, -2.4, y, 0.5, 'CastleStoneDark', piso='laje', seed=704)
    b.k.tijolo(x1, -7.2, -9.3, ala['x0'], y - 0.4, -2.5, 'CastleStoneDark', sem='bc')
    b.solido(x1, -7.2, -9.3, ala['x0'], y - 0.4, -2.5)
    b.k.tijolo(-27.45, y, -9.3, -25.5, andar_a, -7.6, 'CastleStone', sem='b', topo='CastleStoneDark')
    b.solido(-27.45, y, -9.3, -25.5, andar_a, -7.6)
    escada(b, -26.6, -7.6 + 14 * 0.27, 180, y, andar_a, 1.7, 'CastleStone', 'CastleStoneDark', ('ferro', None), 0.27, True, 0.21, base=-7.2)
    gradil(b, (-27.4, -9.25), (-27.4, -7.6), andar_a)
    gradil(b, (-25.6, -9.25), (-27.4, -9.25), andar_a)
    peitoril(b, (x1 + 0.1, -2.6), (ala['x0'], -2.6), y, falhas=0.2, seed=705)
    i = bloco('barcos1')
    barco_vivo(i, -37.2, -10.9, 92, 'a')
    barco_vivo(i, -34.6, -8.4, 84, 'b')
    with i.frame(-31.0, y + 0.07, -14.4, 88, 0, 176): barco(i, 0, -0.5, 0, 0, 0, 0, 0.9, remos=False, camada='d')
    for q in range(4): i.m.tube((-39.0 + 0.3 * q, y, -4.3), (-39.2 + 0.3 * q, y + 2.6, -4.15), 0.03, None, 4, 'WoodLight')
    for q in range(3): barril(i, -29.9, y, -11.4 + 0.8 * q, s=0.95)
    for q in range(3): caixote(i, -37.0 + 0.95 * q, y, -14.6, 9 * q, 0.8, aberto=q == 1, coisa='AquaShallow')
    corda(i, (-36.0, y + 0.1, -12.9), (-36.6, agua_y + 0.4, -11.6), 0.025, 0.2)
    lanterna(i, -34.6, 1.0, -9.6, tipo='teto', haste=4.4, alcance=12, forca=2.2, s=1.3)
    luz(i, -36.0, -5.4, -9.6, 'LumeTeal', 10, 1.8, 0.03, 0.4)
    cristais(i, -39.0, -6.2, -6.8, 0.7, 1.6, 6, cores=('LumeBlue', 'LumeTeal'), nucleo='LumeCyan', seed=711)
    caixa(i, -29.8, y, -13.2, -90, 'castelo')
    saque(i, -33.0, y, -4.6, 0, 'Fishing')
    saque(i, -38.6, y, -14.4, 0, 'Fishing')
    posto(i, -31.0, y, -5.0, 90, 'lanceiro_oco', 12)
    area('barcos1', -34.8, y, -9.6, 11, 6, 11, 0, True)
