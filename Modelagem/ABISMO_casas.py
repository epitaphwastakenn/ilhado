from ABISMO_vila_foto import *

casas = {}


def casa(nome, meia_w, meia_d, alto=10.0):
    def guarda(f):
        casas[nome] = dict(f=f, w=meia_w, d=meia_d, alto=alto)
        return f
    return guarda


def base_pedra(b, cx, t, y0=0.15, cor='CastleStoneDark', piso='lajota', chao='CastleStoneDark', fundo=0.6):
    fita(b, ret(*cx), y0 - fundo - 0.01, fundo, 0.12, cor, desl=t / 2, solido=True)
    laje(b, *cresce(cx, t / 2, t / 2, t / 2, t / 2), y0, 0.45, chao, piso=piso, sem_teto=True)


def quarto(b, x, y, z, yaw, seed=1, cor='CastleBannerDark', w=1.25):
    cama(b, x, y, z, yaw, w=w, cor=cor, seed=seed)


def lareira_chamine(b, x, y, z, w, h, sai):
    lareira(b, x, y, z, 0, w, h, sai, acesa=False, brasao=False)
    boca = w * 0.62
    with b.frame(x, y, z, 0): b.d.quad((-boca / 2, 0, 0.09), (boca / 2, 0, 0.09), (boca / 2, 1.35, 0.09), (-boca / 2, 1.35, 0.09), 'Soot')


@casa('casa_padeiro', 5.0, 5.0, 11.6)
def casa_padeiro(b, v=0):
    reboco, telha, pano = (('reboco_creme', 'telha', ('CastleBanner', 'ClothWhite')), ('reboco', 'ardosia', ('CastleRoof', 'ClothWhite')), ('reboco_ocre', 'telha_madeira', ('PaintGreen', 'ClothWhite')))[v % 3]
    y0, y1, t = 0.15, 3.4, 0.5
    cx = (-4.4, 4.4, -3.9, 3.9)
    baixo = [V('f', -2.0, 1.4, 0, 2.35, 'porta', degrau=0.15, luz_=1, seed=1), V('f', 1.5, 2.6, 0.95, 2.35, 'balcao', toldo=pano, coisas='pao'), V('e', -0.6, 0.9, 1.0, 2.2), V('t', 1.4, 0.8, 1.1, 2.2), V('d', 2.3, 0.7, 1.2, 2.2)]
    base_pedra(b, cx, t)
    volume_pedra(b, cx, y0, y1 - y0 - 0.26, t, baixo, seed=3 + v)
    cy = cresce(cx, 0.55, 0.1, 0.12, 0.12)
    vao = (2.75, 4.15, -3.08, 0.35)
    assoalho(b, cresce(cy, 0.13, 0.13, 0.13, 0.13), y1, [vao], vigas='x', seed=2)
    cachorros(b, cresce(cx, 0.25), 'f', y1 - 0.26, 0.42)
    maos(b, cx, 'f', y1 - 0.26, 0.5, (0.25, 4.05, 8.55), t=0.25)
    cima = [V('f', -2.7, 0.95, 0.95, 2.05, venez=('CastleRoof', 'CastleBannerDark', 'PaintGreen')[v % 3], flor=True), V('f', 0, 0.95, 0.95, 2.05, venez=('CastleRoof', 'CastleBannerDark', 'PaintGreen')[v % 3], flor=True), V('f', 2.7, 0.95, 0.95, 2.05, venez=('CastleRoof', 'CastleBannerDark', 'PaintGreen')[v % 3], flor=True), V('e', 1.6, 0.85, 0.95, 2.0), V('d', 2.2, 0.85, 0.95, 2.0), V('t', -1.6, 0.85, 0.95, 2.0)]
    volume_enxaimel(b, cy, y1, 2.6, 0.26, cima, reboco, seed=5 + v)
    cobertura(b, cy, y1 + 2.6, 5.1, 'z', telha, 0.5, reboco=reboco, seed=3 + v, janela_oitao=(0.85, 1.0, 2.0), caibros=2.0)
    chamine_casa(b, -3.0, -3.48, y1, 11.4, 1.1, 0.8, seed=v, teto=y1 + 3.6)
    placa_loja(b, -3.75, 2.75, 4.15, 0, 'pao')
    cozinha_forno(b, -2.9, y0, -3.64, 0, 2.5)
    b.k.tijolo(-3.4, y0 + 2.1, -3.65, -2.4, y1 - 0.26, -2.9, 'CastleStone', sem='tc')
    prateleira(b, -0.35, y0 + 1.15, -3.62, 0, 1.9, 3, 'potes', 3)
    mesa_longa(b, -0.4, y0, -0.7, 90, 2.4, 1.0, False, 2)
    for i, (x, z) in enumerate(((-0.6, -1.4), (-0.2, -0.9), (-0.55, -0.35))): b.m.blob((x, y0 + 0.86, z), (0.17, 0.09, 0.13), 'PlasterCream', 0, smooth=True)
    for i, (x, z, s) in enumerate(((3.75, 2.3, 1.0), (3.2, 2.75, 0.9), (3.85, 3.1, 1.05))): saco(b, x, y0, z, i * 40, s, 'Canvas')
    barril(b, -3.8, y0, 2.9)
    lanterna_dentro(b, -0.6, y1 - 0.98, 0.6, alcance=8, forca=2.0)
    escada_casa(b, 3.45, 1.5, 180, y0, y1, 1.25, (None, 'madeira'))
    guarda_dentro(b, [(vao[0], vao[3]), (vao[0], vao[2] - 0.0)], y1)
    guarda_dentro(b, [(vao[0], vao[3]), (vao[1] + 0.1, vao[3])], y1)
    quarto(b, -3.3, y1, 0.4, 90, 2, 'CastleBannerDark')
    quarto(b, -3.3, y1, 2.6, 90, 3, 'ClothNavy')
    bau(b, -3.8, y1, -1.3, 90, 0.9)
    tapete(b, -1.6, 1.4, 0.2, 2.6, y1 + 0.012, 'CastleRoof', 'AgedGold')
    escrivaninha(b, 0.6, y1, -3.3, 0, 1.4, 4)
    espelho(b, 3.6, y1, 2.9, 215)
    lanterna_dentro(b, 0.2, y1 + 2.05, 1.0, alcance=8, forca=1.8, haste=1.2)
    sala(b, -0.3, y0, 0.4, 6.4, 5.4, 4, 'Kitchen')
    sala(b, -0.8, y1, 0.8, 5.6, 5.4, 3, 'Bedroom')
    saque(b, 1.9, y1, 3.1, 180, 'Kitchen', 0.9)


estilos['reboco_ocre'] = dict(estilos['reboco_creme'], base='AdobeLight', tons=('PlasterOchre', 'AdobeLight'), vao='AdobeLight')
estilos['reboco_rosa'] = dict(estilos['reboco_creme'], base='PlasterPeach', tons=('PlasterPeach', 'AdobeLight'), vao='PlasterPeach')
estilos['reboco_azul'] = dict(estilos['reboco_creme'], base='PlasterSky', tons=('PlasterSky', 'BossReserved00'), vao='PlasterSky')
estilos['reboco_verde'] = dict(estilos['reboco_creme'], base='PlasterMint', tons=('PlasterMint', 'TrinitLight'), vao='PlasterMint')


def lar_velas(b, y0, y1):
    b.k.tijolo(-4.65, y0, -3.15, -2.62, y0 + 0.16, -1.55, 'CastleStoneDark', sem='b')
    b.k.tijolo(-4.65, y0 + 0.16, -3.15, -2.62, y0 + 0.2, -1.52, 'CastleStoneLight', sem='b')
    b.solido(-4.65, y0, -3.15, -2.62, y0 + 0.2, -1.52)
    for x in (-4.12, -3.17): caldeirao(b, x, y0 + 0.2, -2.35, 0.95, True, 'MushroomCream', True)
    coifa_parede(b, (-4.65, -2.62, -3.15, -1.55), (-3.8, -2.6, -3.15, -2.58), y0 + 1.95, y1 - 0.26)


@casa('casa_velas', 5.6, 4.6, 10.6)
def casa_velas(b, v=0):
    reboco, telha, pano, venez = (('reboco', 'ardosia', ('CastleRoof', 'AgedGold'), 'CastleBannerDark'), ('reboco_creme', 'telha_madeira', ('CastleBanner', 'AgedGold'), 'CastleRoof'), ('reboco_rosa', 'ardosia_escura', ('PaintGreen', 'ClothWhite'), 'PaintGreen'))[v % 3]
    y0, y1, t = 0.15, 3.4, 0.5
    cx = (-4.9, 4.9, -3.4, 3.4)
    base_pedra(b, cx, t)
    volume_pedra(b, cx, y0, y1 - y0 - 0.26, t, [V('f', 3.1, 1.4, 0, 2.35, 'porta', degrau=0.15, luz_=-1, telhadinho=None), V('f', -1.0, 3.4, 0.95, 2.35, 'balcao', toldo=pano, coisas='vela'), V('t', -1.85, 0.8, 1.1, 2.1), V('d', 0.4, 0.8, 1.1, 2.2)], seed=13 + v)
    cy = cresce(cx, 0.5, 0.1, 0.14, 0.14)
    vao = (0.6, 4.23, -3.05, -1.85)
    assoalho(b, cresce(cy, 0.13, 0.13, 0.13, 0.13), y1, [vao], vigas='z', seed=4)
    cachorros(b, cresce(cx, 0.25), 'f', y1 - 0.26, 0.38)
    maos(b, cx, 'f', y1 - 0.26, 0.46, (0.25, 6.95, 9.5), t=0.25)
    cima = [V('f', q, 0.95, 0.95, 2.05, venez=venez, flor=q in (-3.4, 3.4)) for q in (-3.4, -1.15, 1.15, 3.4)] + [V('e', 0.6, 0.85, 0.95, 2.0), V('d', 0.6, 0.85, 0.95, 2.0), V('t', -2.0, 0.85, 0.95, 2.0)]
    volume_enxaimel(b, cy, y1, 2.55, 0.26, cima, reboco, seed=6 + v, baixo='ox^', cima='|/\\')
    cobertura(b, cy, y1 + 2.55, 4.5, 'x', telha, 0.5, reboco=reboco, seed=4 + v, janela_oitao=(0.8, 0.9, 1.85), caibros=2.4)
    for q in (-2.3, 2.3): trapeira(b, q, y1 + 3.34, 3.45, 0, 3.7 / 4.5, e=telha, fora=reboco, seed=7)
    chamine_casa(b, -3.2, -2.98, y1, 11.0, 1.2, 0.8, seed=v + 2, teto=y1 + 3.2)
    placa_loja(b, 4.45, 2.75, 3.65, 0, 'vela')
    lar_velas(b, y0, y1)
    cabide_velas(b, -4.05, y0, 0.1, 90, 2.2, 1.95, 3, 1)
    prateleira(b, 4.55, y0 + 0.95, 0.4 + 1.6, -90, 1.6, 3, 'potes', 5)
    mesa_longa(b, 1.0, y0, 0.2, 90, 2.2, 0.9, False, 3)
    for i in range(9): vela_solta(b, 0.7 + (i % 3) * 0.3, y0 + 0.8, -0.6 + (i // 3) * 0.6, 0.12 + (i * 7 % 5) * 0.05, 0.04, acesa=i % 2 == 0)
    luz(b, 1.0, y0 + 1.75, 0.2, 'TorchGlow', 7, 1.8, 0.1)
    escada_casa(b, -0.35, -2.45, 90, y0, y1, 1.2, ('madeira', None))
    guarda_dentro(b, [(vao[0], vao[3]), (vao[1], vao[3])], y1)
    guarda_dentro(b, [(vao[0], vao[2]), (vao[0], vao[3])], y1)
    quarto(b, -3.83, y1, 1.9, 90, 5, 'PaintGreen', 1.5)
    quarto(b, -3.83, y1, -0.4, 90, 6, 'ClothBrown')
    bau(b, 0.2, y1, 3.3, 180, 0.95)
    caixote(b, 4.3, y1, 2.9, 10, 0.7, coisa='MushroomCream', aberto=True)
    tapete(b, -2.6, 0.4, 0.4, 2.4, y1 + 0.012, 'CastleBannerDark', 'AgedGold', 'x')
    lanterna_dentro(b, -1.2, y1 + 2.0, 1.2, alcance=8.5, forca=1.8, haste=1.3)
    sala(b, 0, y0, 0.2, 8.6, 5.2, 4, 'Living')
    sala(b, -0.4, y1, 0.8, 8.0, 5.0, 3, 'Bedroom')
    saque(b, 1.6, y1, 3.1, 180, 'General', 0.9)


@casa('casa_tecela', 4.4, 6.6, 11.8)
def casa_tecela(b, v=0):
    reboco, telha, venez, panos = (('reboco_rosa', 'ardosia', 'CastleRoof', ('CastleBanner', 'AgedGold', 'GeodePurple')), ('reboco', 'telha', 'PaintGreen', ('PaintGreen', 'AgedGold', 'CastleRoof')), ('reboco_creme', 'ardosia_escura', 'CastleBannerDark', ('GeodePurple', 'ClothWhite', 'CastleBanner')))[v % 3]
    y0, y1, t = 0.15, 3.4, 0.5
    cx = (-3.6, 3.6, -4.2, 4.2)
    base_pedra(b, cx, t)
    volume_pedra(b, cx, y0, y1 - y0 - 0.26, t, [V('f', 1.6, 1.4, 0, 2.35, 'porta', degrau=0.15, telhadinho=telhas[telha], luz_=0), V('f', -1.5, 1.5, 0.95, 2.2, flor=True), V('e', 1.2, 1.1, 1.0, 2.2), V('e', -2.2, 0.8, 1.1, 2.1), V('t', 0.8, 1.2, 0, 2.2, 'porta', degrau=0.15)], seed=23 + v)
    cy = cresce(cx, 0.55, 0.1, 0.12, 0.12)
    vao = (1.95, 3.25, -2.53, 0.9)
    assoalho(b, cresce(cy, 0.13, 0.13, 0.13, 0.13), y1, [vao], vigas='x', seed=5)
    cachorros(b, cresce(cx, 0.25), 'f', y1 - 0.26, 0.42)
    maos(b, cx, 'f', y1 - 0.26, 0.5, (0.25, 6.95), t=0.25)
    cima = [V('f', -1.7, 0.95, 0.95, 2.05, venez=venez), V('f', 1.7, 0.95, 0.95, 2.05, venez=venez), V('e', 1.4, 0.85, 0.95, 2.0), V('d', 2.4, 0.85, 0.95, 2.0), V('t', -1.5, 1.2, 0.0, 2.15, 'porta')]
    volume_enxaimel(b, cy, y1, 2.6, 0.26, cima, reboco, seed=8 + v, baixo='o^x', cima='\\|/')
    cobertura(b, cy, y1 + 2.6, 5.2, 'z', telha, 0.55, reboco=reboco, seed=8 + v, janela_oitao=(0.85, 0.95, 2.0), caibros=2.1)
    galeria(b, cresce(cy, t=0.13), 't', y1, 0.35, 7.09, 1.35, telha=telhas[telha], h=2.35, vao=(2.92, 4.52) if v == 0 else None)
    chamine_casa(b, -2.9, -3.8, y1, 11.6, 0.95, 0.75, seed=v + 4, teto=y1 + 3.2)
    placa_loja(b, 3.1, 2.8, 4.45, 0, 'tesoura')
    with na_parede(b, cresce(cy, 0.13), 'f', y1):
        for i, u in enumerate((3.05, 3.72, 4.39)): pano_janela(b, u, 1.0, 0.02, 0.56, 0.95 + (i % 2) * 0.3, panos[i], 'AgedGold' if panos[i] != 'AgedGold' else 'CastleBannerDark', i)
        b.d.tube((2.6, 1.02, 0.09), (4.84, 1.02, 0.09), 0.03, None, 5, 'WoodDark')
    tear(b, -1.9, y0, 1.7, 90, 'CastleBanner', 1)
    roda_fiar(b, 0.4, y0, 0.2, 40)
    rolos_pano(b, -2.0, y0, -3.93, 0, 1.9, 4, 3)
    for i, (x, z, c) in enumerate(((-2.8, -1.2, 'CastleBanner'), (-1.7, -1.4, 'CastleRoof'))): tina(b, x, y0, z, 0.48, 0.66, c)
    cesto(b, 1.0, y0, 1.1, 'la', 1.2, 1)
    cesto(b, -0.3, y0, -0.9, 'la', 1.1, 2)
    lanterna_dentro(b, -0.4, y1 - 0.98, 1.4, alcance=8, forca=2.0)
    escada_casa(b, 2.6, 2.05, 180, y0, y1, 1.2, (None, 'madeira'))
    guarda_dentro(b, [(vao[0], vao[3]), (vao[0], vao[2])], y1)
    guarda_dentro(b, [(vao[0], vao[3]), (vao[1] + 0.1, vao[3])], y1)
    quarto(b, -2.5, y1, 3.0, 90, 7, 'GeodePurple', 1.5)
    bau(b, -3.1, y1, 1.2, 90, 0.95)
    lareira_chamine(b, -2.9, y1, -3.425, 1.1, 2.2, 0.45)
    espelho(b, 3.0, y1, 3.6, 215)
    rolos_pano(b, -3.35, y1, -1.2, 90, 1.6, 3, 9)
    tapete(b, -1.4, 1.2, 1.6, 3.9, y1 + 0.012, 'PaintGreen', 'AgedGold')
    cadeira(b, 0.6, y1, 2.0, 200)
    lanterna_dentro(b, -0.3, y1 + 2.0, 1.6, alcance=8, forca=1.8, haste=1.6)
    sala(b, -0.6, y0, 0.0, 5.0, 7.0, 4, 'Clothing')
    sala(b, -0.8, y1, 0.8, 4.6, 6.0, 3, 'Bedroom')
    saque(b, 2.8, y1, -3.7, 0, 'Clothing', 0.9)


@casa('casa_botica', 4.2, 4.8, 13.6)
def casa_botica(b, v=0):
    reboco, telha, venez = (('reboco_verde', 'ardosia', 'CastleRoofDark'), ('reboco_azul', 'telha_madeira', 'CastleBannerDark'), ('reboco_ocre', 'ardosia_escura', 'PaintGreen'))[v % 3]
    y0, y1, y2, t = 0.15, 3.3, 6.0, 0.5
    cx = (-3.4, 3.4, -3.6, 3.6)
    base_pedra(b, cx, t)
    volume_pedra(b, cx, y0, y1 - y0 - 0.26, t, [V('f', -1.8, 1.35, 0, 2.3, 'porta', degrau=0.15, luz_=1), V('f', 1.2, 2.0, 0.85, 2.2, vidro='LumeTeal'), V('d', 1.2, 0.8, 1.0, 2.1), V('t', -1.6, 0.8, 1.1, 2.1)], seed=33 + v, fora='escuro')
    cy = cresce(cx, 0.45, 0.1, 0.12, 0.12)
    vao1, vao2 = (1.8, 3.1, -2.76, 0.6), (-3.1, -1.85, -2.47, 0.4)
    assoalho(b, cresce(cy, 0.13, 0.13, 0.13, 0.13), y1, [vao1], vigas='x', seed=5)
    cachorros(b, cresce(cx, 0.25), 'f', y1 - 0.26, 0.32)
    volume_enxaimel(b, cy, y1, 2.44, 0.26, [V('f', -1.9, 0.9, 0.9, 1.95, venez=venez), V('f', 1.15, 1.95, 0.0, 2.1, 'vao'), V('d', 1.8, 0.85, 0.9, 1.95), V('e', 1.4, 0.85, 0.9, 1.95), V('t', 0.5, 0.85, 0.9, 1.95)], reboco, seed=9 + v, baixo='x^o', cima='/\\|')
    oriel(b, cresce(cy, 0.13), 'f', 1.15, y1, 2.1, 0.95, 2.3, reboco, telha=telha, seed=5 + v, pe=0.8, cume=1.1)
    cz = cresce(cy, 0.4, 0.05, 0.1, 0.1)
    assoalho(b, cresce(cz, 0.13, 0.13, 0.13, 0.13), y2, [vao2], vigas='x', seed=6)
    cachorros(b, cresce(cy, 0.13), 'f', y2 - 0.26, 0.3)
    volume_enxaimel(b, cz, y2, 2.2, 0.24, [V('f', -1.5, 0.85, 0.8, 1.75, venez=venez, flor=True), V('f', 1.5, 0.85, 0.8, 1.75, venez=venez, flor=True), V('d', 0.0, 0.8, 0.85, 1.75), V('e', 1.6, 0.8, 0.85, 1.75), V('t', 0.6, 0.8, 0.85, 1.75)], reboco, seed=10 + v, baixo='^xo', cima='|\\/')
    cobertura(b, cz, y2 + 2.2, 4.8, 'z', telha, 0.5, 0.24, reboco, seed=9 + v, janela_oitao=(0.75, 0.9, 1.8), caibros=2.0)
    chamine_casa(b, -0.9, -3.29, y2, 13.4, 0.9, 0.7, seed=v + 5, teto=y2 + 4.6)
    placa_loja(b, -2.95, 2.75, 3.85, 0, 'frasco')
    b.m.tijolo(-0.86, y0, 0.24, 1.61, y0 + 0.89, 0.7, 'WoodDark', sem='b')
    b.m.tijolo(-0.89, y0, 0.21, 1.64, y0 + 0.1, 0.73, 'RoofShingleDark', sem='b')
    b.m.tijolo(-0.95, y0 + 0.89, 0.16, 1.7, y0 + 0.95, 0.79, 'PlankLight')
    for i in range(3): b.m.tijolo(-0.74 + i * 0.8, y0 + 0.2, 0.7, -0.08 + i * 0.8, y0 + 0.8, 0.722, 'PlankDark', sem='t')
    b.solido(-0.9, y0, 0.2, 1.65, y0 + 0.95, 0.75)
    for i in range(5): b.mg.tube((-0.6 + i * 0.5, y0 + 0.951, 0.45), (-0.6 + i * 0.5, y0 + 1.12 + (i % 3) * 0.05, 0.45), 0.055, 0.03, 6, ('LumeTeal', 'GeodePink', 'LumeViolet', 'FungusGlow', 'LumeCyan')[i])
    alambique(b, -2.3, y0, -2.7, 0)
    for z, s in ((-3.32, 3), (-3.32, 8)): prateleira(b, 0.1 if s == 3 else 0.1, y0 + (0.9 if s == 3 else 2.0), z, 0, 2.2, 2 if s == 3 else 1, 'pocoes', s)
    estante_livros(b, 3.1, y0, 2.4, -90, 1.3, 2.3, seed=6)
    ervas(b, (-3.0, 0.4), (1.4, 0.4), y0 + 2.62, 9, 2)
    lanterna_dentro(b, 0.6, y1 - 0.98, 1.6, cor='TorchGlow', alcance=7.5, forca=1.9)
    escada_casa(b, 2.42, 1.55, 180, y0, y1, 1.15, (None, 'madeira'))
    guarda_dentro(b, [(vao1[0], vao1[3]), (vao1[0], vao1[2])], y1)
    guarda_dentro(b, [(vao1[0], vao1[3]), (vao1[1] + 0.1, vao1[3])], y1)
    escrivaninha(b, 0.6, y1, 1.6, 180, 1.6, 7)
    cadeira(b, 0.6, y1, 0.8, 0, almofada='CastleBanner')
    estante_livros(b, -0.85, y1, -3.45, 0, 1.5, 2.1, seed=8)
    globo(b, -0.9, y1, 3.2, 0.34)
    luz(b, 1.15, y1 + 1.8, 2.8, 'TorchGlow', 7, 1.6, 0.1)
    lanterna_dentro(b, -0.7, y2 - 0.62, -0.4, alcance=7, forca=1.6)
    escada_casa(b, -2.48, 1.3, 180, y1, y2, 1.15, ('madeira', None))
    guarda_dentro(b, [(vao2[1], vao2[2]), (vao2[1], vao2[3])], y2)
    guarda_dentro(b, [(vao2[1], vao2[3]), (vao2[0] - 0.1, vao2[3])], y2)
    quarto(b, 2.42, y2, 0.2, -90, 9, 'CastleRoof', 1.5)
    bau(b, 1.0, y2, -3.2, 0, 0.9)
    lareira_chamine(b, -0.9, y2, -2.94, 1.1, 2.0, 0.42)
    telescopio(b, 0.7, y2, 3.25, 45, 12, 0.8)
    tapete(b, -1.2, 1.2, -0.4, 1.8, y2 + 0.012, 'GeodePurple', 'AgedGold')
    lanterna_dentro(b, 0.2, y2 + 2.05, 0.6, alcance=7.5, forca=1.7, haste=1.4)
    sala(b, 0.2, y0, 0.6, 5.0, 5.4, 4, 'Pharmacy')
    sala(b, -0.6, y1, 0.2, 4.6, 5.6, 3, 'Office')
    sala(b, 0.6, y2, 0.4, 4.4, 5.4, 2, 'Bedroom')
    caixa(b, 2.5, y2, 3.0, 215, 'medica')


@casa('casa_simples', 5.2, 4.4, 8.2)
def casa_simples(b, v=0):
    telha, porta_ = (('palha', 'CastleBannerDark'), ('telha_madeira', 'CastleRoof'), ('musgo', 'WoodDark'))[v % 3]
    y0, y1, t = 0.15, 2.95, 0.5
    cx = (-3.4, 3.4, -2.9, 2.9)
    base_pedra(b, cx, t, piso='lajota')
    volume_pedra(b, cx, y0, 2.75, t, [V('f', 0.9, 1.35, 0, 2.25, 'porta', degrau=0.15, luz_=1), V('f', -1.7, 1.1, 0.95, 2.0, flor=True, venez='CastleRoof'), V('d', -2.0, 0.9, 1.0, 2.0), V('t', -1.4, 0.8, 1.1, 2.0)], seed=43 + v, fora=estilo('castelo', relevo=0.5, pedra=(0.5, 1.1), fiada=0.45))
    cobertura(b, cx, y0 + 2.75, 4.0, 'x', telha, 0.55, 0.3, 'reboco_creme', seed=11 + v, janela_oitao=(0.75, 0.75, 1.6), tw=0.5)
    vao = (1.55, 3.05, -1.22, 1.15)
    sobe = (0.0, 3.25, -2.75, 2.75)
    assoalho(b, sobe, y1, [vao], vigas='x', seed=4)
    b.k.tijolo(-0.14, y1 - 0.34, -2.75, 0.08, y1 + 0.02, 2.75, 'WoodDark')
    guarda_dentro(b, [(0.06, 1.95), (0.06, -1.95)], y1)
    chamine_casa(b, -4.01, 0.0, 0.0, 8.6, 1.5, 0.9, yaw=90, seed=v + 6)
    lareira(b, -3.15, y0, 0.0, 90, 1.9, 2.6, 0.6, brasao=False)
    escada_casa(b, 2.45, 1.85, 180, y0, y1, 1.15, (None, 'madeira'), 0.22)
    guarda_dentro(b, [(vao[0], vao[3]), (vao[0], vao[2])], y1)
    mesa_redonda(b, -1.4, y0, 0.9, seed=3 + v)
    prateleira(b, 0.05, y0 + 1.1, -2.62, 0, 1.6, 2, 'potes', 6)
    quarto(b, -2.07, y0, -1.9, 90, 11, 'ClothBrown')
    barril(b, 0.35, y0, -2.3)
    lenha(b, -2.75, y0, 1.9, 90, 1.0, 0.7, 0.4)
    cama_palha(b, 0.85, y1, 1.6, 90)
    bau(b, 0.7, y1, -2.0, 90, 0.85)
    lanterna_dentro(b, 0.5, y0 + 2.12, 0.8, alcance=7.5, forca=1.8, haste=0.3)
    sala(b, -0.6, y0, 0.0, 5.0, 4.6, 4, 'Living')
    saque(b, 0.85, y1, 0.3, 90, 'General', 0.9)
    horta(b, -2.0, 4.35, 3.4, 1.5, 0, 3 + v)
    cerca_vara(b, [(-4.0, 3.4), (-4.0, 5.4), (0.0, 5.4)], 0.7)
    lenha(b, 4.05, 0, 0.8, 90, 2.2, 1.0, 0.45, 3)


@casa('casa_alta', 4.0, 5.9, 14.6)
def casa_alta(b, v=0):
    reboco, telha, venez = (('reboco_ocre', 'ardosia_escura', 'PaintGreen'), ('reboco', 'telha', 'CastleRoof'), ('reboco_azul', 'ardosia', 'CastleBannerDark'))[v % 3]
    y0, y1, y2, t = 0.15, 3.4, 6.1, 0.5
    cx = (-3.1, 3.1, -4.0, 4.0)
    base_pedra(b, cx, t)
    volume_pedra(b, cx, y0, y1 - y0 - 0.26, t, [V('f', 1.3, 1.35, 0, 2.3, 'porta', degrau=0.15, luz_=-1), V('f', -1.3, 1.5, 0.95, 2.25, 'balcao', coisas='jarro', toldo=('CastleRoof', 'ClothWhite')), V('t', 1.0, 0.8, 1.1, 2.1)], seed=53 + v)
    cy = cresce(cx, 0.45, 0.1, 0.1, 0.1)
    vao1, vao2 = (1.55, 2.8, -2.63, 0.9), (-2.85, -1.6, -1.72, 1.5)
    assoalho(b, cresce(cy, 0.13, 0.13, 0.13, 0.13), y1, [vao1], vigas='x', seed=7)
    cachorros(b, cresce(cx, 0.25), 'f', y1 - 0.26, 0.32)
    maos(b, cx, 'f', y1 - 0.26, 0.4, (0.2, 6.0), t=0.25)
    volume_enxaimel(b, cy, y1, 2.44, 0.26, [V('f', -1.5, 0.95, 0.9, 1.95, venez=venez, flor=True), V('f', 1.5, 0.95, 0.9, 1.95, venez=venez, flor=True), V('d', 2.6, 0.8, 0.9, 1.95), V('e', -3.0, 0.8, 0.9, 1.95), V('t', -1.0, 1.2, 0.0, 2.1, 'porta')], reboco, seed=11 + v, baixo='xo', cima='\\/|')
    galeria(b, cresce(cy, t=0.13), 't', y1, 0.3, 6.1, 1.3, h=2.3, telha=telhas[telha], vao=(2.4, 4.0) if v == 0 else None)
    cz = cresce(cy, 0.45, 0.05, 0.1, 0.1)
    assoalho(b, cresce(cz, 0.13, 0.13, 0.13, 0.13), y2, [vao2], vigas='x', seed=8)
    cachorros(b, cresce(cy, 0.13), 'f', y2 - 0.26, 0.34)
    maos(b, cy, 'f', y2 - 0.26, 0.4, (0.2, 6.2), t=0.13)
    volume_enxaimel(b, cz, y2, 2.4, 0.24, [V('f', 0.0, 1.6, 0.85, 1.95, venez=venez, flor=True), V('d', 1.5, 0.8, 0.9, 1.9), V('e', 2.6, 0.8, 0.9, 1.9), V('t', 1.2, 0.8, 0.9, 1.9)], reboco, seed=12 + v, baixo='o^', cima='/|\\')
    cobertura(b, cz, y2 + 2.4, 5.0, 'z', telha, 0.6, 0.24, reboco, seed=12 + v, janela_oitao=(0.8, 0.95, 1.95), caibros=2.1)
    chamine_casa(b, 2.3, -3.69, y2, 14.4, 0.9, 0.7, seed=v + 7, teto=y2 + 3.2)
    placa_loja(b, 2.55, 2.8, 4.25, 0, 'caneca' if v == 1 else 'chave')
    roda_oleiro(b, -1.7, y0, -0.2, 90)
    cozinha_forno(b, -2.0, y0, -3.74, 0, 1.6, teto=y1 - 0.26 - y0)
    chamine_casa(b, -2.35, -3.63, y1, 13.0, 0.85, 0.8, seed=v + 9, teto=10.6)
    prateleira(b, -2.82, y0 + 0.8, 1.7, 90, 2.0, 3, 'potes', 7)
    for i, (x, z) in enumerate(((0.3, -3.2), (0.7, -2.9), (0.2, -2.6))): jarro(b, x, y0, z, ('Clay', 'RoofTileDark', 'CastleRoof')[i], 1.5 + i * 0.3)
    lanterna_dentro(b, 0.0, y1 - 0.98, 1.0, alcance=7.5, forca=1.9)
    escada_casa(b, 2.18, 1.95, 180, y0, y1, 1.15, (None, 'madeira'))
    guarda_dentro(b, [(vao1[0], vao1[3]), (vao1[0], vao1[2])], y1)
    guarda_dentro(b, [(vao1[0], vao1[3]), (vao1[1] + 0.1, vao1[3])], y1)
    mesa_longa(b, 0.0, y1, 2.4, 0, 2.4, 0.9, True, 5, toalha='CastleRoof')
    for q in (-0.7, 0.7): cadeira(b, q, y1, 1.6, 0)
    prateleira(b, 0.2, y1 + 1.0, -3.9, 0, 1.0, 2, 'potes', 9)
    lanterna_dentro(b, 0.1, y2 - 0.62, 0.6, alcance=7.5, forca=1.7)
    escada_casa(b, -2.22, 2.05, 180, y1, y2, 1.15, ('madeira', None))
    guarda_dentro(b, [(vao2[1], vao2[2]), (vao2[1], vao2[3])], y2)
    guarda_dentro(b, [(vao2[1], vao2[3]), (vao2[0] - 0.1, vao2[3])], y2)
    quarto(b, 2.1, y2, 2.4, -90, 12, 'CastleBannerDark', 1.5)
    quarto(b, 2.1, y2, 0.2, -90, 13, 'ClothNavy')
    bau(b, 2.6, y2, -1.4, -90, 0.9)
    lareira_chamine(b, 2.3, y2, -3.34, 1.1, 2.0, 0.42)
    escrivaninha(b, -1.7, y2, 4.0, 180, 1.4, 6)
    tapete(b, -1.0, 0.9, 0.0, 2.6, y2 + 0.012, 'CastleBanner', 'AgedGold')
    lanterna_dentro(b, -0.3, y2 + 2.05, 0.8, alcance=7.5, forca=1.7, haste=1.5)
    sala(b, 0.0, y0, 0.0, 4.6, 6.6, 3, 'Tools')
    sala(b, 0.0, y1, 1.0, 4.4, 5.0, 3, 'Kitchen')
    sala(b, 0.2, y2, 0.6, 4.4, 6.0, 3, 'Bedroom')
    saque(b, 0.7, y2, -3.6, 0, 'Kitchen', 0.9)


@casa('casa_par', 6.6, 4.6, 10.4)
def casa_par(b, v=0):
    reboco, telha, venez = (('reboco_creme', 'telha_madeira', 'CastleBannerDark'), ('reboco_verde', 'ardosia', 'CastleRoof'), ('reboco_rosa', 'telha', 'PaintGreen'))[v % 3]
    y0, y1, t = 0.15, 3.5, 0.5
    esq, dire = (-6.0, -1.75, -3.4, 3.4), (1.75, 6.0, -3.4, 3.4)
    for cx in (esq, dire): base_pedra(b, cx, t)
    laje(b, -1.5, 1.5, -3.4, 3.4, 0.1, 0.4, 'CastleStoneDark', piso='lajota', sem_teto=True)
    volume_pedra(b, esq, y0, y1 - y0 - 0.26, t, [V('f', -3.9, 1.6, 0.9, 2.2, 'balcao', coisas='jarro', toldo=('ClothBrown', 'Canvas')), V('d', 0.6, 1.3, 0, 2.3, 'porta', luz_=1), V('e', -0.6, 0.9, 1.0, 2.1)], seed=63 + v)
    volume_pedra(b, dire, y0, y1 - y0 - 0.26, t, [V('f', 3.9, 1.2, 1.0, 2.2, flor=True), V('e', 0.6, 1.3, 0, 2.3, 'porta'), V('d', 2.6, 0.9, 1.0, 2.1), V('t', 3.6, 0.8, 1.1, 2.1)], seed=65 + v)
    todo = (-6.0, 6.0, -3.4, 3.4)
    cy = cresce(todo, 0.5, 0.1, 0.14, 0.14)
    vao = (4.5, 5.74, -2.83, 0.55)
    assoalho(b, cresce(cy, 0.13, 0.13, 0.13, 0.13), y1, [vao], vigas='z', seed=4)
    cachorros(b, cresce(todo, 0.25), 'f', y1 - 0.26, 0.38)
    for z in (-2.9, -0.4, 2.6):
        b.k.tijolo(-1.6, y1 - 0.62, z - 0.13, 1.6, y1 - 0.26, z + 0.13, 'WoodDark', sem='c')
        for s in (-1, 1): b.d.tube((s * 1.52, y1 - 1.35, z), (s * 0.7, y1 - 0.6, z), 0.1, None, 4, 'WoodDark', (False, False), twist=math.pi / 4)
    cima = [V('f', q, 0.95, 0.95, 2.05, venez=venez, flor=abs(q) > 4) for q in (-4.6, -2.0, 2.0, 4.6)] + [V('f', 0.0, 1.1, 0.0, 2.15, 'porta', folha_=True)] + [V('e', 0.8, 0.85, 0.95, 2.0), V('d', 0.8, 0.85, 0.95, 2.0), V('t', -3.0, 0.85, 0.95, 2.0), V('t', 0.4, 0.85, 0.95, 2.0)]
    volume_enxaimel(b, cy, y1, 2.55, 0.26, cima, reboco, seed=16 + v, baixo='xo', cima='/|\\')
    galeria(b, cresce(cy, 0.13), 'f', y1, 4.95, 7.33, 1.25, h=2.3, pes=False)
    cobertura(b, cy, y1 + 2.55, 4.5, 'x', telha, 0.5, reboco=reboco, seed=14 + v, janela_oitao=(0.8, 0.9, 1.85), caibros=2.4)
    for q in (-3.2, 0.0, 3.2): trapeira(b, q, y1 + 3.34, 3.45, 0, 3.7 / 4.5, e=telha, fora=reboco, seed=9 + round(q))
    chamine_casa(b, -4.6, -3.0, y1, 10.9, 1.1, 0.75, seed=v + 12, teto=y1 + 3.2)
    placa_loja(b, -2.4, 2.75, 3.65, 0, 'chave' if v % 2 else 'caneca')
    with b.frame(0, 0, 1.2): lanterna(b, 0, y1 - 1.35, 0, 0, 'teto', alcance=8, forca=1.8, haste=0.76)
    for i, (x, z, d) in enumerate(((-4.9, -2.5, False), (-3.9, -2.6, False), (-4.5, -1.6, False), (-2.7, -2.6, True))): barril(b, x, y0, z, 20 * i, 1.0, deitado=d)
    mesa_longa(b, -4.6, y0, 1.0, 90, 2.2, 0.9, False, 6)
    lanterna_dentro(b, -3.9, y1 - 0.98, 0.0, alcance=7, forca=1.7)
    escada_casa(b, 5.14, 1.75, 180, y0, y1, 1.15, (None, 'madeira'))
    for i, (x, z) in enumerate(((2.5, 2.7), (3.2, 2.8), (2.4, -2.7))): saco(b, x, y0, z, i * 50, 1.0)
    caixote(b, 3.4, y0, -2.6, 12, 0.8, coisa='FungusCap', aberto=True)
    lanterna_dentro(b, 3.9, y1 - 0.98, 1.0, alcance=7, forca=1.7)
    guarda_dentro(b, [(vao[0], vao[3]), (vao[1] + 0.2, vao[3])], y1)
    guarda_dentro(b, [(vao[0], vao[2] + 1.0), (vao[0], vao[3])], y1)
    mesa_longa(b, -1.6, y1, 0.8, 0, 2.6, 0.95, True, 8, toalha='CastleBanner')
    for q in (-2.3, -0.9): cadeira(b, q, y1, 0.0, 0)
    prateleira(b, -1.3, y1 + 1.0, -3.3, 0, 1.6, 3, 'potes', 12)
    quarto(b, -4.93, y1, 1.6, 90, 14, 'CastleRoof', 1.5)
    quarto(b, 4.93, y1, 2.3, -90, 15, 'CastleBannerDark')
    quarto(b, 2.2, y1, -2.27, 0, 16, 'PaintGreen')
    bau(b, -5.6, y1, -0.6, 90, 0.95)
    lareira_chamine(b, -4.6, y1, -2.625, 1.2, 2.1, 0.45)
    tapete(b, -4.2, -2.8, 0.4, 2.9, y1 + 0.012, 'CastleBannerDark', 'AgedGold')
    lanterna_dentro(b, -2.6, y1 + 2.0, 1.4, alcance=8, forca=1.7, haste=1.3)
    lanterna_dentro(b, 3.2, y1 + 2.0, 1.2, alcance=8, forca=1.7, haste=1.3)
    sala(b, -3.9, y0, 0, 3.4, 5.6, 3, 'Tools')
    sala(b, 4.0, y0, 0.8, 3.2, 4.0, 3, 'Farm')
    sala(b, 0, y1, 0.6, 10.0, 4.6, 4, 'Living')
    saque(b, 2.6, y0, -1.4, 90, 'Bedroom', 0.9)


@casa('casa_pescador', 5.4, 4.9, 9.8)
def casa_pescador(b, v=0):
    telha, venez = (('telha_madeira', 'CastleRoof'), ('ardosia', 'CastleBannerDark'), ('musgo', 'PaintGreen'))[v % 3]
    y0, y1, t = 0.12, 3.2, 0.5
    cx = (-3.7, 3.7, -3.2, 3.2)
    base_pedra(b, cx, t, y0)
    paredes(b, ret(*cx), y0, y1 - y0 - 0.24, t, [furo(-1.2, 3.2, 2.9, y0, y0 + 2.6, 'arco'), furo(3.7, -1.0, 0.9, 1.1, 2.1, 'vao'), furo(-3.7, 0.6, 0.9, 1.1, 2.1, 'vao')], fora=estilo('castelo', relevo=0.45), dentro='interno_creme', cunhal=0.62, musgo=0.8, seed=71 + v, tampa=False)
    veste(b, cx, y0, t, [V('d', -1.0, 0.9, 1.0, 2.0), V('e', 0.6, 0.9, 1.0, 2.0)], seed=3)
    cy = cresce(cx, 0.1, 0.1, 0.1, 0.1)
    assoalho(b, cresce(cy, 0.12, 0.12, 0.12, 0.12), y1, [], vigas='z', seed=9)
    volume_enxaimel(b, cy, y1, 2.45, 0.26, [V('f', 1.9, 1.3, 0, 2.15, 'porta', luz_=-1), V('f', -1.5, 1.1, 0.95, 2.05, venez=venez), V('d', 0.4, 0.9, 0.95, 2.05, venez=venez), V('e', -0.8, 0.9, 0.95, 2.05), V('t', 0.6, 0.9, 0.95, 2.05)], estilo('tabua', base='PlasterSky', tons=('PlasterSky', 'BossReserved00', 'SnowShadow'), raros=('WoodLight',), tinta=0.55), seed=18 + v, baixo='|', cima='|')
    cobertura(b, cy, y1 + 2.45, 3.9, 'x', telha, 0.5, reboco='reboco_creme', seed=17 + v, janela_oitao=(0.7, 0.7, 1.5), caibros=2.4)
    galeria_canto(b, -3.8, 5.25, 3.43, 4.85, y1, (3.95, 5.2))
    escada_ate(b, 4.58, 3.43, 0, 0.0, y1, 1.2, cor='WoodLight', lado='WoodDark', cheia=False, guarda=(None, 'madeira'), piso=0.27)
    chamine_casa(b, -2.6, -2.8, y1, 9.8, 0.95, 0.75, seed=v + 14, teto=y1 + 2.9)
    placa_loja(b, -3.2, 2.7, 3.45, 0, 'peixe')
    barco(b, -1.2, y0 + 0.28, 0.2, 0, 4.2, 1.3, 'CastleRoof', roll=0, camada='m')
    for z in (-0.9, 1.3): b.m.tijolo(-1.9, y0, z - 0.09, -0.5, y0 + 0.3, z + 0.09, 'WoodDark', sem='b')
    rede_pesca(b, 1.6, y0 + 2.4, -2.935, 0, 2.6, 1.5, 2)
    peixes_varal(b, (1.3, 1.2), (3.3, 1.2), y0 + 2.35, 6, 3)
    for i, (x, z) in enumerate(((2.9, -2.3), (3.0, 2.4))): barril(b, x, y0, z, 0, 0.95, aberto=i == 1, liquido='DeepSkin')
    mesa_longa(b, 2.6, y0, 0.1, 90, 1.9, 0.8, False, 9)
    cesto(b, 2.6, y0 + 0.8, 0.5, 'peixe', 0.9, 4)
    lanterna_dentro(b, 0.8, y1 - 0.98, 1.6, alcance=8, forca=1.8)
    quarto(b, -2.59, y1, 2.0, 90, 17, 'CastleRoof', 1.4)
    mesa_redonda(b, 0.4, y1, -0.6, seed=8)
    lareira(b, -2.6, y1, -2.42, 0, 1.7, 2.4, 0.5, brasao=False)
    bau(b, -3.2, y1, 0.2, 90, 0.9)
    prateleira(b, 2.1, y1 + 1.0, -3.0, 0, 1.5, 2, 'potes', 14)
    lanterna_dentro(b, 0.6, y1 + 2.05, 0.8, alcance=8, forca=1.8, haste=1.0)
    sala(b, 1.6, y0, 0, 3.6, 5.0, 4, 'Fishing')
    sala(b, 0, y1, 0, 6.6, 5.6, 4, 'Living')
    saque(b, 2.9, y1, -1.6, -90, 'Fishing', 0.9)


@casa('casa_guarda', 5.0, 4.9, 9.8)
def casa_guarda(b, v=0):
    y0, y1, y2, t = 0.15, 3.5, 6.5, 0.7
    cx = (-4.0, 4.0, -3.7, 3.7)
    laje(b, *cx, y0, 0.45, 'CastleStoneDark', piso='laje', sem_teto=True)
    fs = [furo(0.0, 3.7, 1.5, y0, y0 + 2.45, 'porta', folha=True, timpano=True), furo(-2.7, 3.7, 0.24, 1.3, 2.6, 'seteira'), furo(2.7, 3.7, 0.24, 1.3, 2.6, 'seteira'), furo(4.0, 1.6, 0.8, 1.6, 2.5, 'grade'), furo(4.0, -1.8, 0.8, 1.6, 2.5, 'grade'), furo(-1.8, 3.7, 0.95, 4.5, 5.7, 'janela', vidro_dentro='DeepBlue'), furo(1.8, 3.7, 0.95, 4.5, 5.7, 'janela', vidro_dentro='DeepBlue'), furo(-4.0, 0.6, 0.9, 4.5, 5.7, 'janela', vidro_dentro='DeepBlue'), furo(4.0, 2.6, 0.8, 4.5, 5.7, 'janela', vidro_dentro='DeepBlue'), furo(-2.0, -3.7, 0.24, 4.3, 5.6, 'seteira')]
    paredes(b, ret(*cx), y0, y2 - y0, t, fs, fora='castelo', dentro=[(y1 - 0.1, 'sala'), (None, 'interno_creme')], cunhal=0.75, musgo=0.8, seed=81 + v)
    talude(b, ret(-4.35, 4.35, -4.05, 4.05), -0.5, 1.0, 0.32, abre=[(0.0, 4.05, 2.4)], seed=3)
    fita(b, ret(-4.35, 4.35, -4.05, 4.05), y1 - 0.2, 0.22, 0.1, 'CastleStoneLight', True, 'd')
    vao1 = (-3.6, -2.1, -2.85, 1.0)
    laje(b, -3.75, 3.75, -3.45, 3.45, y1, 0.32, 'PlankDark', [vao1], 'WoodDark', piso='tabua')
    vigamento(b, -2.0, 3.6, -3.4, 3.4, y1 - 0.32, 'x', 1.1, 0.2, 0.18, camada='m')
    vao2 = (2.1, 3.6, -2.29, 1.0)
    laje(b, -4.28, 4.28, -3.98, 3.98, y2, 0.35, 'CastleStoneDark', [vao2], 'WoodDark', piso='laje')
    vigamento(b, -3.6, 2.0, -3.4, 3.4, y2 - 0.35, 'x', 1.1, 0.2, 0.18, camada='m')
    fora_ = ret(-4.35, 4.35, -4.05, 4.05)
    matacaes(b, fora_, y2, 0.4, 0.7, 1.0, 0.3)
    ameias(b, fora_, y2 + 0.15, 0.15, 0.45, seed=v)
    escada(b, -2.875, 1.9, 180, y0, y1, 1.55, 'CastleStoneLight', 'CastleStone', ('madeira', None), 0.28)
    guarda_dentro(b, [(vao1[1], vao1[2]), (vao1[1], vao1[3])], y1)
    guarda_dentro(b, [(vao1[1], vao1[3]), (vao1[0], vao1[3])], y1)
    escada(b, 2.875, 1.9, 180, y1, y2, 1.55, 'CastleStoneLight', 'CastleStone', (None, 'madeira'), 0.28, cheia=False)
    guarda_madeira(b, [(vao2[0], vao2[2]), (vao2[0], vao2[3])], y2)
    guarda_madeira(b, [(vao2[0], vao2[3]), (vao2[1], vao2[3])], y2)
    with interno(b):
        muro(b, (0.7, -0.75), (3.66, -0.75), y0, y1 - y0 - 0.32, 0.24, [], fora='sala', dentro='sala', seed=4)
    grade_cela(b, (0.7, -3.35), (0.7, -0.87), y0, 2.7, 1.2, aberta=62)
    grade_cela(b, (0.7, -0.63), (0.7, 1.6), y0, 2.7, 1.1, aberta=0)
    with interno(b): muro(b, (0.7, 1.6), (3.66, 1.6), y0, y1 - y0 - 0.32, 0.24, [], fora='sala', dentro='sala', seed=5)
    cama_palha(b, 2.72, y0, -2.6, 90)
    cama_palha(b, 2.72, y0, 0.3, 90)
    correntes_parede(b, 3.64, y0 + 1.8, -2.75, -90)
    mesa_redonda(b, -0.7, y0, -1.9, seed=9, posta=True)
    jogo_cartas(b, -0.7, y0 + 0.77, -1.9)
    suporte_armas(b, 1.65, y0, 2.9, 180, 1.2, 3)
    tocha(b, -0.4, y0 + 2.0, -3.33, 0, 8)
    lanterna_dentro(b, -0.6, y1 - 1.1, 1.5, alcance=7.5, forca=1.7)
    for i, z in enumerate((-2.4, -0.2)): beliche_quartel(b, 1.0, y1, z, 90, 'CastleBannerDark' if i else 'ClothNavy', i)
    escudos_parede(b, 0.0, y1 + 1.7, -3.33, 0, 2, 1.6)
    bau(b, -1.2, y1, -2.9, 0, 1.0)
    mesa_longa(b, -0.6, y1, 2.5, 0, 2.2, 0.8, True, 10)
    lanterna_dentro(b, -0.4, y2 - 0.88, 1.0, alcance=8, forca=1.8)
    braseiro(b, -2.8, y2, -2.4, 0.9, 10)
    mastro(b, -3.2, y2, 2.9, 5.0)
    for s in (-1, 1): tocha(b, s * 1.5, 2.5, 4.07, 0, 9, seed=s + 2)
    escudo(b, 0, 4.9, 4.035, 0, 0.8)
    sala(b, -0.8, y0, 0.6, 3.0, 5.2, 3, 'Police')
    sala(b, -0.4, y1, 0.0, 4.2, 6.0, 3, 'Armory')
    caixa(b, 2.6, y1, -2.95, 0, 'vila')
    saque(b, 0.6, y2, 2.4, 0, 'Hunting', 0.8)


@casa('estabulo', 6.2, 4.6, 8.4)
def estabulo(b, v=0):
    telha = ('palha', 'telha_madeira', 'musgo')[v % 3]
    cx = (-5.4, 5.4, -3.4, 3.4)
    calcada(b, ret(-5.6, 5.6, -3.6, 4.4), 0.05, 'Mud', ('Hay', 'HayDark', 'Soil', 'Mud'), chance=0.3)
    volume_pedra(b, cx, 0.0, 1.3, 0.45, [V('f', 0, 10.4, 0.0, 1.31, 'nada')], dentro='sala', seed=91 + v, cunhal=0, topo='CastleStoneLight')
    postes = [(-5.4, 3.4), (-1.8, 3.4), (1.8, 3.4), (5.4, 3.4)]
    for x, z in postes:
        b.k.tijolo(x - 0.15, 0, z - 0.15, x + 0.15, 3.3, z + 0.15, 'WoodDark', sem='bc')
        b.solido(x - 0.15, 0, z - 0.15, x + 0.15, 3.3, z + 0.15)
        b.d.tijolo(x - 0.22, 0, z - 0.22, x + 0.22, 0.3, z + 0.22, 'CastleStoneDark', sem='b')
        for s in (-1, 1):
            if -5.3 < x + s * 0.8 < 5.3: b.d.tube((x + s * 0.1, 2.45, z), (x + s * 0.85, 3.2, z), 0.08, None, 4, 'WoodDark', (False, False), twist=math.pi / 4)
    tab = estilo('tabua', base='PlankDark', tinta=0.6)
    for a, c in (((-5.4, -3.4), (-5.4, 3.4)), ((5.4, 3.4), (5.4, -3.4)), ((5.4, -3.4), (-5.4, -3.4))): muro(b, a, c, 1.3, 2.0, 0.16, [(math.dist(a, c) / 2, 0.9, 2.0, 2.8, 'vao')], fora=tab, dentro=tab, seed=92)
    b.k.tijolo(-5.6, 3.15, 3.25, 5.6, 3.45, 3.55, 'WoodDark')
    for s in (-1, 1): b.k.tijolo(s * 5.4 - 0.13, 3.15, -3.55, s * 5.4 + 0.13, 3.45, 3.55, 'WoodDark')
    cobertura(b, cx, 3.4, 4.0, 'x', telha, 0.6, 0.18, tab, seed=19 + v, janela_oitao=(1.0, 0.7, 1.7), dentro=tab, caibros=2.7, trancas=False)
    vao = (3.6, 5.2, -1.61, 0.62)
    assoalho(b, (-5.3, 5.3, -3.3, 0.6), 3.2, [vao], 0.2, vigas=None, seed=3)
    b.k.tijolo(-5.3, 2.75, 0.45, 3.55, 3.0, 0.7, 'WoodDark')
    guarda_dentro(b, [(3.55, 0.5), (3.55, -1.55)], 3.2)
    for x in (-1.8, 1.8):
        b.k.tijolo(x - 0.12, 0, 0.46, x + 0.12, 2.8, 0.7, 'WoodDark', sem='bc')
        b.solido(x - 0.12, 0, 0.46, x + 0.12, 2.8, 0.7)
    guarda_dentro(b, [(-5.3, 0.5), (3.6, 0.5)], 3.2)
    escada_casa(b, 4.4, 1.9, 180, 0.05, 3.2, 1.3, (None, 'madeira'), 0.22)
    for x in (-1.8, 1.8):
        b.m.tijolo(x - 0.05, 0.05, -3.2, x + 0.05, 1.3, 0.5, 'PlankDark', sem='b')
        b.solido(x - 0.05, 0.05, -3.2, x + 0.05, 1.3, 0.5)
    for i, (x, z, f) in enumerate(((-4.6, -2.4, False), (-3.0, -2.6, True), (0.0, -2.6, True), (0.9, -1.6, True))): feno(b, x, 0.05, z, 1.0, i * 25, f, i)
    for i, x in enumerate((-3.4, -2.2, -0.6, 0.6, 1.8)): feno(b, x, 3.2, -1.4 + (i % 2) * 0.7, 1.0, i * 12, i % 3 > 0, i + 5)
    tina(b, 0.7, 0.05, 1.5, 0.55, 0.55, 'WaterDeep')
    carroca(b, -3.4, 0.05, 2.1, 100, 'sacos' if v else 'barris')
    lenha(b, -6.0, 0.0, 0.4, 90, 1.6, 1.0, 0.4, 5)
    with b.frame(1.8, 0, 3.4): lanterna(b, 0, 2.2, 0.15, 0, 'parede', alcance=9, forca=1.8)
    lanterna_dentro(b, 0.0, 2.15, -0.6, alcance=9, forca=1.7)
    sala(b, -1.6, 0.05, -1.2, 6.6, 3.6, 4, 'Farm')
    sala(b, -1.0, 3.2, -1.4, 7.6, 3.2, 2, 'Farm')
    saque(b, -4.6, 3.2, -2.6, 45, 'Farm', 0.9)


@casa('estufa_fungos', 5.0, 4.6, 6.0)
def estufa_fungos(b, v=0):
    y0, t = 0.12, 0.6
    cx = (-4.2, 4.2, -3.0, 3.0)
    base_pedra(b, cx, t, y0, piso='patio')
    volume_pedra(b, cx, y0, 2.35, t, [V('f', 0, 1.5, 0, 2.2, 'porta', degrau=0.12, luz_=1), V('f', -2.6, 1.0, 0.9, 1.7, vidro='FungusGlow'), V('f', 2.6, 1.0, 0.9, 1.7, vidro='FungusGlow'), V('e', 0, 0.9, 0.9, 1.7, vidro='FungusGlow'), V('d', 0, 0.9, 0.9, 1.7, vidro='FungusGlow')], seed=101 + v, fora=estilo('escuro', relevo=0.5), musgo=1.6)
    cobertura(b, cx, y0 + 2.35, 2.5, 'x', 'musgo', 0.55, 0.3, 'reboco_creme', seed=22 + v, tw=0.6, caibros=2.0)
    for i, (x, z) in enumerate(((-2.4, 3.1), (1.6, 2.9), (-0.8, -2.6), (3.0, -2.2))): cogumelos(b, x, 2.62 + (3.0 - abs(z)) * 0.85, z, 0.3, 3, 0.3, i + 3)
    for x in (-3.2, 3.2): canteiro_fungo(b, x, y0, -0.6, 90, 3.4, 1.1, 2 + v, 'FungusCap' if x < 0 else 'MushroomCream')
    canteiro_fungo(b, 0.0, y0, -2.1, 0, 3.4, 1.0, 5 + v, 'FungusCapDark')
    ervas(b, (-3.4, 1.6), (3.4, 1.6), y0 + 2.5, 8, 7, ('FungusCap', 'MushroomCream', 'FungusCapDark'))
    luz(b, 0, y0 + 1.5, -0.8, 'FungusGlow', 8, 1.6)
    lanterna_dentro(b, 0.0, y0 + 2.1, 1.2, alcance=6, forca=1.4)
    cesto(b, -1.4, y0, 2.0, 'cogumelo', 1.1, 5)
    cesto(b, 1.6, y0, 2.1, 'cogumelo', 1.0, 6)
    sala(b, 0, y0, 0.4, 5.0, 3.6, 5, 'Farm')
    saque(b, 1.9, y0, 2.2, 180, 'Farm', 0.9)
    horta(b, -2.8, 4.3, 2.8, 1.5, 0, 6 + v)
    cerca_vara(b, [(-4.4, 3.5), (-4.4, 5.2), (-1.2, 5.2)], 0.65)


def prova(nome, v=0):
    comeca()
    b = bloco('casa')
    casas[nome]['f'](b, v)
    for q in blocos.values(): print('TRI', nome, q.nome, {t: sum(len(f.verts) - 2 for f in k.bm.faces) for t, k in q.kits.items()}, q.triangulos(), 'solidos', len(Kit.solids))
    fecha(nome, exporta=False)
    acende_materiais()
    chao_foto(-0.0)


padrao = lambda n: [('claro', (casas[n]['w'] + 5, 5.5, casas[n]['d'] + 10.5), (0, casas[n]['alto'] * 0.44, 0), 24), ('claro', (-casas[n]['w'] - 8.5, 7.5, -casas[n]['d'] - 6.5), (0, casas[n]['alto'] * 0.44, 0), 24), ('dia', (casas[n]['w'] + 1.5, 1.7, casas[n]['d'] + 7), (0, casas[n]['alto'] * 0.4, 0), 19)]
vistas_casa = {
    'casa_par': padrao('casa_par') + [('dia', (0.2, 1.7, 7.5), (0, 2.2, -2), 18), ('dentro', (3.8, 5.2, 1.4), (-2.4, 4.3, -0.6), 15), ('dentro', (-2.4, 1.8, 2.7), (-4.8, 1.2, -1.8), 15)],
    'casa_pescador': padrao('casa_pescador') + [('dia', (0.8, 1.7, 6.5), (-0.6, 1.4, -1), 18), ('dentro', (3.0, 5.0, 2.4), (-1.6, 4.0, -1.6), 15)],
    'casa_guarda': padrao('casa_guarda') + [('dentro', (-0.4, 1.8, 3.0), (0.6, 1.4, -2.4), 14), ('dentro', (2.8, 5.2, 2.8), (-1.0, 4.2, -1.8), 14), ('dia', (3.0, 8.3, 3.0), (-1.6, 7.0, -1.6), 15)],
    'estabulo': padrao('estabulo') + [('dentro', (1.2, 1.7, 5.0), (-1.4, 1.6, -1.8), 15), ('dentro', (3.0, 4.8, -0.2), (-2.6, 3.9, -1.4), 15)],
    'estufa_fungos': padrao('estufa_fungos') + [('dentro', (0.4, 1.7, 2.4), (-0.6, 1.0, -2), 14)],
    'casa_velas': padrao('casa_velas') + [('dentro', (3.2, 1.75, 2.6), (-2.5, 1.2, -1.4), 15), ('dentro', (4.2, 5.1, -0.8), (-2.4, 4.3, 1.4), 15)],
    'casa_tecela': padrao('casa_tecela') + [('dentro', (1.6, 1.75, 3.6), (-1.4, 1.2, -1.4), 15), ('dentro', (2.4, 5.1, 2.6), (-1.4, 4.4, -1.6), 15)],
    'casa_botica': padrao('casa_botica') + [('dentro', (-1.9, 1.75, 3.0), (0.8, 1.3, -1.8), 15), ('dentro', (-1.4, 5.0, 3.0), (1.0, 4.1, -1.4), 15), ('dentro', (-1.4, 7.7, -3.0), (0.6, 6.8, 1.4), 15)],
    'casa_simples': padrao('casa_simples') + [('dentro', (1.0, 1.75, 2.3), (-2.0, 1.2, -0.8), 15), ('dentro', (-2.9, 1.9, 2.4), (1.6, 2.4, -1.4), 15)],
    'casa_alta': padrao('casa_alta') + [('dentro', (1.2, 1.75, 3.4), (-1.0, 1.2, -1.8), 15), ('dentro', (1.0, 5.0, -3.4), (-0.3, 4.2, 1.8), 15), ('dentro', (-0.9, 7.8, -3.4), (0.4, 6.9, 1.6), 15)],
    'casa_padeiro': [('claro', (9, 4.5, 14), (0, 4.8, 0), 24), ('claro', (-13, 7, -11), (0, 5.2, 0), 24), ('dia', (6, 1.7, 11.5), (0, 4.4, 0), 20), ('noite', (-7, 1.7, 11), (0, 4.4, 0), 20), ('dentro', (-1.0, 1.75, 3.3), (0.6, 1.4, -3), 15), ('dentro', (3.4, 5.1, 3.0), (-2.4, 4.4, -1.6), 15)]}


def executa():
    if 'mede' in args():
        import ABISMO_vila_kit, ABISMO_moveis, ABISMO_defesa, ABISMO_obra, ABISMO_natureza, ABISMO_base
        for m in (ABISMO_base, ABISMO_obra, ABISMO_defesa, ABISMO_moveis, ABISMO_natureza, ABISMO_vila_kit, sys.modules['__main__']): mede(m)
        for nome in [a for a in args() if a in casas]:
            comeca()
            gasto.clear()
            casas[nome]['f'](bloco('casa'), 0)
            relata()
        sys.exit()
    for nome in [a for a in args() if a in casas] or casas:
        prova(nome)
        folha_fotos('casas/' + nome, vistas_casa[nome])
        junta_fotos('casas/' + nome)


if __name__ == '__main__': executa()
