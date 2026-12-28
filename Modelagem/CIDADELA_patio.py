from CIDADELA_planta import *
import ABISMO_base
from CIDADELA_alto import chao
from CIDADELA_saber import corrimao_madeira
from CIDADELA_muralha import escada_adarve

qx0, qx1, qz0, qz1 = quartel


def quartel_():
    b = bloco('quartel')
    t, y1, y2 = 0.6, 4.7, 8.9
    leste = [furo(qx1, 20.0, 1.5, chao, chao + 2.6, 'porta', folha=True), furo(qx1, -2.6, 1.5, chao, chao + 2.6, 'porta', folha=True)] + [furo(qx1, z, 1.1, 1.6, 3.3, 'janela_arco') for z in (15.6, 11.4, 6.0, 1.6)]
    norte = [furo((qx0 + qx1) / 2, qz1, 1.2, 1.6, 3.4, 'janela_arco')]
    sul = [furo((qx0 + qx1) / 2, qz0, 1.2, 1.6, 3.4, 'janela_arco')]
    paredes(b, ret(qx0, qx1, qz0, qz1), -0.6, y1 + 0.3, t, leste + norte + sul, fora='castelo', dentro='reboco', cunhal=0.8, seed=1001, musgo=2.0, tampa=False)
    p = ret(qx0 - 0.1, qx1 + 0.55, qz0 - 0.35, qz1 + 0.35)
    fs = [furo(qx1 + 0.55, z, 1.1, y1 + 1.1, y1 + 2.7, 'janela_arco', cor='WoodDark') for z in (22.4, 17.0, 11.6, 6.2, 0.8, -4.6)] + [furo(x, z, 1.1, y1 + 1.1, y1 + 2.7, 'janela_arco', cor='WoodDark') for x in (-65.4, -60.0) for z in (qz0 - 0.35, qz1 + 0.35)]
    paredes(b, p, y1 - 0.3, y2 - y1 + 0.3, 0.32, fs, fora='reboco_creme', dentro='reboco', seed=1002, tampa=False)
    enxaimel(b, p, y1 - 0.3, y2 - y1 + 0.3, 0.32, fs, 1.5)
    for z in range(int(qz0) + 2, int(qz1), 3): b.d.tijolo(qx1 + 0.2, y1 - 0.75, z - 0.1, qx1 + 0.75, y1 - 0.3, z + 0.1, 'WoodDark', sem='c')
    telhado(b, qx0 - 0.3, qx1 + 0.75, qz0 - 0.55, qz1 + 0.55, y2, 5.6, 'z', 'telha_madeira', oitoes='reboco_creme', dentro='reboco', furos_oitao=[(1, 0, 1.2, 1.0, 2.6, 'janela'), (-1, 0, 1.2, 1.0, 2.6, 'janela')], caibros=4.4, seed=41, t=0.32, falhas=[(1, -9.0, 3.6, 2.6, 5.4)])
    chamine(b, qx0 - 0.7, -0.6, 2.4, 13.0, 0.9, 1.4, seed=7), chamine(b, qx0 + 0.41, y1, 19.4, 12.4 - y1, 0.7, 1.4, seed=4)
    laje(b, qx0 + 0.25, qx1 - 0.25, qz0 + 0.25, qz1 - 0.25, chao, 0.7, 'CastleStoneDark', piso='lajota', seed=101, sem_teto=True)
    laje(b, qx0 + 0.1, qx1 + 0.35, qz0 - 0.15, qz1 + 0.15, y1, 0.3, 'PlankDark', [(-68.5, -66.6, 5.6, 10.6)], teto='WoodDark', lado='WoodDark', piso='tabua', seed=102)
    vigamento(b, qx0 + 0.3, qx1 - 0.3, qz0 + 0.3, qz1 - 0.3, y1 - 0.3, 'x', 1.9, 0.24, 0.2, furos=[(-68.5, -66.6, 5.6, 10.6)])
    escada(b, -67.6, 4.6, 0, chao, y1, 1.7, 'WoodLight', 'WoodDark', (None, 'madeira'), 0.27, False)
    corrimao_madeira(b, (-66.5, 5.6), (-66.5, 10.6), y1), corrimao_madeira(b, (-68.5, 5.6), (-66.5, 5.6), y1)
    muro(b, (qx0 + 0.3, 12.4), (qx1 - 0.3, 12.4), chao, y1 - 0.3 - chao, 0.35, [(8.6, 1.5, chao, chao + 2.6, 'porta')], fora='reboco', dentro='reboco', seed=1005, tampa=False)
    muro(b, (qx0 + 0.3, -0.4), (qx1 - 0.3, -0.4), chao, y1 - 0.3 - chao, 0.35, [(8.6, 1.5, chao, chao + 2.6, 'porta')], fora='reboco', dentro='reboco', seed=1006, tampa=False)
    muro(b, (qx0 + 0.1, 17.6), (qx1 + 0.35, 17.6), y1, y2 - y1, 0.25, [(8.0, 1.4, y1, y1 + 2.4, 'porta', )], fora='reboco', dentro='reboco', seed=1007, tampa=False)
    m = bloco('quartel_moveis')
    for i in range(2): mesa_longa(m, -61.6 + i * 3.0, chao, 6.4, 90, 6.4, 1.05, seed=70 + i)
    for i, x in enumerate((-62.6, -60.7, -59.5, -57.7)): banco(m, x, chao, 6.4, 90, 5.6, tomba=i == 2)
    with m.frame(qx0 + 0.32, chao, 2.4, 90): lareira(m, 0, 0, 0, 0, 2.4, 4.1, 0.7, brasao=False)
    pipas(m, -58.2, chao, 0.8, 0, 2, 1.1, 2)
    lustre(m, -60.2, 3.1, 6.4, 1.1, 8, 0.2, 12, 2.0)
    escudos_parede(m, -62.0, 3.2, 12.2, 180, 2, 1.7)
    with m.frame(qx0 + 0.32, chao, 19.4, 90): lareira(m, 0, 0, 0, 0, 2.4, 4.1, 0.7, brasao=False)
    caldeirao(m, qx0 + 0.9, chao + 0.3, 19.4, 0.9, tripe=False, cheio='BarkDark')
    mesa_longa(m, -62.0, chao, 20.6, 90, 3.4, 1.0, posta=False, seed=73)
    prateleira(m, -63.6, 1.7, 12.6, 0, 2.6, 2, seed=8), prateleira(m, -58.6, 1.7, qz1 - 0.32, 180, 2.2, 2, seed=11)
    cozinha_forno(m, -66.6, chao, qz1 - 0.34, 180, 2.4)
    carnes(m, -64.8, y1 - 0.75, 16.4, 0, 2.4, 6, 9)
    mesa_longa(m, -57.6, chao, 17.0, 90, 2.4, 0.8, posta=False, seed=75), jarro(m, -57.6, chao + 0.8, 16.4, 'RoofTileDark'), livros(m, -58.0, -57.6, chao + 0.8, 17.4, 17.6, 0.2, 3)
    for x, z, g in ((-68.0, 13.4, 10), (-67.1, 13.3, 35), (-68.1, 14.3, 60)): saco(m, x, chao, z, g, 1.1)
    caixote(m, -62.6, chao, 13.2, 8, 0.8, aberto=True, coisa='HayDark'), caixote(m, -61.7, chao, 13.1, 30, 0.7)
    pipas(m, -58.4, chao, qz1 - 0.95, 180, 2, 1.1, 1)
    lustre(m, -62.2, 3.2, 20.6, 0.9, 7, 0.2, 12, 1.8)
    for i in range(3): saco(m, -57.4, chao, 24.8 - i * 0.65, i * 40)
    barril(m, -57.2, chao, 14.2), barril(m, -58.0, chao, 13.6, 20, aberto=True)
    lanterna(m, -61.0, 3.6, 19.0, 0, 'teto', haste=0.3, alcance=10)
    for z in (-3.0, -6.0): suporte_armas(m, qx0 + 0.32, chao, z, 90, 2.4, int(z) + 20)
    armadura(m, -63.4, chao, qz0 + 0.9, 0, 1.0, 'escudo', aceso=False), armadura(m, -58.0, chao, qz0 + 0.9, 0, 1.0, 'machado', 'ClothNavy', aceso=False, seed=6)
    mesa_longa(m, -61.6, chao, -4.4, 0, 2.6, 1.0, posta=False, seed=74), lamina(m, -61.4, chao + 0.86, -4.4, 30, 90, 0, 1.0)
    feixe = [(-57.0, -6.6), (-57.6, -7.0)]
    from CIDADELA_alto import feixe_flechas
    for x, z in feixe: feixe_flechas(m, x, chao, z)
    lanterna(m, -61.6, 3.6, -4.4, 0, 'teto', haste=0.3, alcance=10)
    for i in range(5):
        for s in (0, 1): beliche_quartel(m, (-67.6 if s == 0 else -57.2), y1, -5.8 + i * 2.5 if not (s == 0 and i in (4,)) else 13.6, 90, ('CastleBannerDark', 'ClothNavy', 'ClothBrown')[(i + s) % 3], i * 2 + s) if (s, i) != (1, 3) else None
    for i in range(4): bau(m, -65.4, y1, -5.6 + i * 2.5, 90, 0.85)
    for i, z in enumerate((7.6, 10.1, 12.6)): beliche_quartel(m, -57.2, y1, z, 90, ('ClothBrown', 'CastleBannerDark', 'ClothNavy')[i], 30 + i)
    for z in (-4.5, -2.0, 8.8, 11.4): bau(m, -59.3, y1, z, 270, 0.8, 70 if z == 8.8 else 0)
    mesa_longa(m, -64.9, y1, 13.9, 0, 2.2, 0.8, posta=False, seed=76), castical(m, -64.9, y1 + 0.8, 13.9, 3, 1.0, alcance=8)
    for x, z in ((-65.5, 13.0), (-64.4, 13.0), (-64.9, 14.8)): banqueta(m, x, y1, z)
    caneco(m, -65.5, y1 + 0.8, 13.7), caneco(m, -64.3, y1 + 0.8, 14.1, 'AgedGold', 1.0, False, 80)
    suporte_armas(m, -63.6, y1, 17.4, 180, 2.4, 35), escudos_parede(m, -58.2, y1 + 2.4, 17.46, 180, 2, 1.4)
    estandarte(m, qx0 + 0.06, y1 + 3.6, 2.0, 90, 0.9, 2.4, 'CastleBanner', seed=71, camada='m'), estandarte(m, qx0 + 0.06, y1 + 3.6, -3.4, 90, 0.9, 2.4, 'CastleRoof', seed=72, camada='m')
    tapete(m, -63.6, -60.8, -5.0, 14.0, y1, 'CastleBannerDark')
    lanterna(m, -62.0, 8.4, -1.0, 0, 'teto', haste=0.4, alcance=10), lanterna(m, -62.0, 8.4, 10.6, 0, 'teto', haste=0.4, alcance=10)
    cama(m, -66.6, y1, 23.6, 90, 1.5, 'CastleBanner', rica=True), escrivaninha(m, -58.4, y1, 24.6, 180, 1.7, 15), cadeira(m, -58.4, y1, 23.6, 0, alta=True, almofada='CastleBanner')
    estante_livros(m, -62.75, y1, 17.76, 0, 1.5, 2.2, seed=77), tapecaria(m, -62.0, y1 + 3.4, qz1 + 0.15, 180, 2.0, 2.2, 'castelo', 'CastleBannerDark')
    velas(m, -57.9, y1 + 0.8, 24.7, 4, 0.12, 3, alcance=7)
    lustre(m, -62.4, 8.5, 21.6, 1.0, 8, 0.5, 13, 2.2)
    tapete(m, -65.6, -59.8, 20.0, 24.0, y1, 'CastleRoof', eixo='x')
    armadura(m, -56.6, y1, 18.4, 300, 1.05, 'espada', 'CastleBanner', aceso=False, seed=12), suporte_armas(m, -65.0, y1, 17.78, 0, 2.0, 36)
    mesa_longa(m, -62.6, y1, 22.0, 0, 2.0, 1.0, posta=False, seed=77), globo(m, -63.2, y1 + 0.8, 22.0, 0.26, 4), folhas_soltas(m, -62.3, y1 + 0.81, 22.0, 0.4, 5, 8), lamina(m, -61.9, y1 + 0.84, 22.1, 60, 90, 0, 0.9)
    cadeira(m, -62.6, y1, 20.9, 0, alta=True, almofada='CastleRoof'), cadeira(m, -62.4, y1, 23.1, 170, tomba=True)
    bau(m, -68.0, y1, 21.6, 90, 1.1, 50), espelho(m, -68.2, y1, 25.4, 130, 0.7, 1.7)
    estandarte(m, qx0 + 0.06, y1 + 3.6, 21.4, 90, 1.0, 2.6, 'CastleBanner', seed=73, camada='m')
    caixa(m, -66.8, y1, 19.0, 90, 'castelo'), caixa(m, -66.9, chao, -7.0, 0, 'castelo')
    papel(m, -58.7, y1 + 0.82, 24.6, 180, 'abismo_capitao')
    saque(m, -61.4, chao + 0.82, 7.8, 0, 'Kitchen', 0.3, 1), saque(m, -62.0, chao + 0.82, 21.2, 0, 'Kitchen', 0.3, 1), saque(m, -60.0, chao, -6.4, 0, 'Armory', 0.6), saque(m, -62.6, y1, 3.0, 0, 'Bedroom', 0.6), saque(m, -60.0, y1, 21.0, 0, 'Living', 0.5)
    posto(m, -60.2, chao, 10.8, 180, 'armadura_oca', 14), posto(m, -64.0, chao, 17.6, 90, 'armadura_oca', 14), posto(m, -61.6, chao, -2.2, 0, 'lanceiro_oco', 14)
    posto(m, -62.0, y1, 6.0, 0, 'armadura_oca', 14), posto(m, -61.6, y1, 20.6, 180, 'capitao_oco', 10)
    area('quartel', (qx0 + qx1) / 2, chao, (qz0 + qz1) / 2, qx1 - qx0 + 1, 13, qz1 - qz0 + 1)
    area('quartel_moveis', (qx0 + qx1) / 2, chao, (qz0 + qz1) / 2, qx1 - qx0 + 1, 13, qz1 - qz0 + 1)


def cocho(m, x, za, zc, y=0.12):
    a, c, k = x - 0.62, x, m.m
    k.tijolo(a, y + 0.5, za, c, y + 0.58, zc, 'WoodDark')
    k.tijolo(a, y + 0.58, za, a + 0.06, y + 0.92, zc, 'PlankDark')
    for zz in (za, zc - 0.06): k.tijolo(a + 0.06, y + 0.58, zz, c, y + 0.92, zz + 0.06, 'WoodDark')
    for zz in (za + 0.04, zc - 0.14): k.tijolo(a + 0.02, y, zz, a + 0.12, y + 0.5, zz + 0.1, 'WoodDark', sem='b')
    k.tijolo(a + 0.06, y + 0.58, za + 0.06, c - 0.02, y + 0.74, zc - 0.06, 'PlankLight', sem='b')


def estabulo_():
    b = bloco('estabulo')
    x0, x1, z0, z1 = 58.0, 70.4, 14.6, 28.0
    laje(b, x0, x1, z0, z1, 0.12, 0.5, 'CastleStoneDark', piso='patio', seed=111, sem_teto=True)
    paredes(b, ret(x0, x1, z0, z1), -0.5, 6.0, 0.5, [furo((x0 + x1) / 2, z1, 1.0, 2.4, 3.6, 'grade')], pula=(3,), fora='castelo', dentro='sala', seed=1101, cunhal=0.8, musgo=1.8)
    n = 4
    for i in range(n + 1):
        z = z0 + (z1 - z0) * i / n
        b.k.tijolo(x0 - 0.17, 0, z - 0.17, x0 + 0.17, 5.5, z + 0.17, 'WoodDark', sem='b'), b.solido(x0 - 0.17, 0, z - 0.17, x0 + 0.17, 5.5, z + 0.17)
        if i < n:
            for s, u in ((1, z), (-1, z + (z1 - z0) / n)): b.d.tube((x0, 4.0, u + s * 0.1), (x0, 5.3, u + s * 1.3), 0.08, None, 4, 'WoodDark', (False, False), twist=math.pi / 4)
    b.k.tijolo(x0 - 0.2, 5.3, z0, x0 + 0.2, 5.65, z1, 'WoodDark')
    telhado(b, x0 - 0.5, x1 + 0.2, z0 - 0.3, z1 + 0.3, 5.5, 4.6, 'z', 'palha', oitoes='tabua', dentro='tabua', caibros=3.4, seed=51, t=0.25, ponta=False)
    for i in range(1, n):
        z = z0 + (z1 - z0) * i / n
        xa, xb = x0 + 3.74, x1 - 0.25
        for j, (ya, yc) in enumerate(((0.2, 0.55), (0.62, 0.97), (1.04, 1.39))): b.d.tijolo(xa, ya, z - 0.045, xb, yc, z + 0.045, ('PlankDark', 'PlankLight', 'PlankDark')[j])
        b.d.tijolo(xa, 1.44, z - 0.07, xb, 1.6, z + 0.07, 'WoodDark')
        for xp in ((xa + xb) / 2, xb - 0.08): b.d.tijolo(xp - 0.08, 0.12, z - 0.08, xp + 0.08, 1.6, z + 0.08, 'WoodDark', sem='b')
        b.solido(x0 + 3.6, 0.12, z - 0.06, x1 - 0.3, 1.7, z + 0.06)
        b.d.tijolo(x0 + 3.5, 0.12, z - 0.12, x0 + 3.74, 2.1, z + 0.12, 'WoodDark', sem='b')
    m = bloco('estabulo_moveis')
    for i, (x, z, g) in enumerate(((68.6, 16.2, 10), (68.8, 17.2, 90), (67.6, 16.6, 40), (69.0, 26.4, 0), (69.0, 26.4, 0))): feno(m, x, 0.12 + (0.48 if i == 4 else 0), z, 1.0, g)
    feno(m, 67.6, 0.12, 22.8, 1.3, 0, False)
    carroca(m, 63.4, 0.12, 16.9, 80, 'feno'), carroca(m, 60.6, 0.0, 32.4, 210, 'barris', True)
    for i in range(3): cocho(m, x1 - 0.25, z0 + 0.6 + i * 3.35, z0 + 2.6 + i * 3.35)
    for z in (18.6, 21.4): roda(m, 58.6, 0.75, z, 0.6)
    barril(m, 60.0, 0.12, 26.8, aberto=True, liquido='AquaDeep'), saco(m, 61.0, 0.12, 27.0), saco(m, 61.6, 0.12, 26.6, 60, deitado=True)
    lanterna(m, 63.0, 4.6, 21.3, 0, 'teto', haste=0.6, alcance=11), tocha(m, x0 - 0.2, 2.9, z0 + 0.1, 270, 10)
    saque(m, 65.4, 0.12, 20.0, 0, 'Farm', 0.6), saque(m, 66.0, 0.12, 26.0, 0, 'Farm', 0.6)
    caixa(m, 68.2, 0.12, 21.4, 270, 'castelo')
    posto(m, 60.4, 0.12, 21.4, 270, 'armadura_oca', 16)
    area('estabulo_moveis', 64.2, 0, 21.3, 13, 9, 14)
    f = bloco('ferraria')
    x0, x1, z0, z1 = 58.0, 70.0, -13.4, -3.4
    laje(f, x0, x1, z0, z1, 0.12, 0.5, 'CastleStoneDark', piso='patio', seed=113, sem_teto=True)
    paredes(f, ret(x0, x1, z0, z1), -0.5, 5.4, 0.5, [furo((x0 + x1) / 2, z0, 1.2, 1.8, 3.2, 'grade'), furo(x0, -8.4, 5.4, -0.5, 3.8, 'arco', larg=0.36)], pula=(), fora='castelo', dentro='sala', seed=1111, cunhal=0.8, musgo=1.8)
    telhado(f, x0 - 0.3, x1 + 0.2, z0 - 0.3, z1 + 0.3, 4.9, 4.2, 'x', oitoes='castelo', caibros=3.0, seed=52, t=0.4)
    with f.frame(x1 - 0.3, 0.12, -8.4, 270): forja(f, 0, 0, 0, 0, 2.8, alto=6.0)
    chamine(f, x1 - 0.9, 6.0, -8.4, 5.0, 1.4, 1.2, yaw=90, seed=3)
    m = bloco('ferraria_moveis')
    bigorna(m, 65.4, 0.12, -8.2, 70)
    som(m, x1 - 0.9, 1.4, -8.4, 'FireCrackle', 13, 0.5)
    mesa_longa(m, 62.8, 0.12, z1 - 1.0, 0, 3.4, 0.9, posta=False, seed=80)
    for i in range(3): lamina(m, 62.0 + i * 0.7, 0.97, z1 - 1.0, 80 + i * 14, 90, 0, 0.9 + i * 0.08)
    suporte_armas(m, 61.4, 0.12, z0 + 0.3, 0, 2.6, 81), escudos_parede(m, 66.6, 3.0, z0 + 0.28, 0, 2, 1.3)
    barril(m, 67.4, 0.12, -5.4, aberto=True, liquido='AquaDeep'), barril(m, 68.4, 0.12, -4.6), caixote(m, 68.8, 0.12, -12.4, 10, aberto=True, coisa='Soot')
    armadura(m, 59.4, 0.12, z0 + 1.1, 40, 1.0, 'escudo', aceso=False)
    saque(m, 63.2, 0.94, z1 - 1.0, 0, 'Tools', 0.3, 1), saque(m, 61.0, 0.12, -9.6, 0, 'Armory', 0.6)
    caixa(m, 59.2, 0.12, -4.8, 130, 'castelo'), papel(m, 63.9, 0.95, z1 - 0.9, 15, 'abismo_ferreiro')
    posto(m, 63.6, 0.12, -7.6, 270, 'armadura_oca', 14)
    area('ferraria_moveis', 64, 0, -8.4, 12, 9, 10)


def brecha():
    b = bloco('brecha')
    p, q = contorno[2], contorno[3]
    a, c = entre(p, q, raios[2] - 0.5, raios[3] - 0.5)
    x, z = no_eixo(a, c, 0.555, -1.1)
    yaw = rumo((0, 0), (x, z))
    fx, fz = no_eixo(a, c, 0.555, -1.1 - 4.6)
    rampa_entulho(b, fx, fz, rumo((fx, fz), (x, z)), 0, 2.0, 5.4, 4.8, 3)
    gx, gz = no_eixo(a, c, 0.555, 1.1)
    ox, oz = no_eixo(a, c, 0.555, 1.1 + 4.8)
    rampa_entulho(b, ox, oz, rumo((ox, oz), (gx, gz)), -0.4, 2.0, 5.4, 4.9, 5)
    for t0, t1, y0, y1, w, s in ((0.595, 0.68, 2.3, 5.2, (muro_t - 0.1) / 1.25, 11), (0.515, 0.445, 1.9, 4.4, (muro_t - 0.1) / 1.25, 12)):
        nx, nz = no_eixo(a, c, t0)
        mx, mz = no_eixo(a, c, t1)
        rampa_entulho(b, nx, nz, rumo((nx, nz), (mx, mz)), y0, y1, w, math.dist((nx, nz), (mx, mz)), s, cores=('Concrete', 'StoneDust', 'CastleStone', 'StoneBlock'), pedras=2.2, tam=(0.22, 0.6))
    rng = random.Random(4)
    for i in range(9):
        t, d = 0.555 + rng.uniform(-0.16, 0.16), rng.choice((-1, 1)) * rng.uniform(2.4, 7.5)
        ex, ez = no_eixo(a, c, t, d)
        entulho(b, ex, 0, ez, rng.uniform(0.8, 1.7), 9, rng.uniform(0.6, 1.0), 60 + i, monte_=i % 2 == 0)
    cristais(b, *(lambda v: (v[0], 0, v[1]))(no_eixo(a, c, 0.44, -3.4)), 1.4, 3.2, 8, seed=66, alcance=11)
    cristais(b, *(lambda v: (v[0], 0, v[1]))(no_eixo(a, c, 0.68, 3.0)), 1.1, 2.4, 7, seed=67, alcance=9)
    posto(b, fx - 3.6, 0, fz, 90, 'lanceiro_oco', 16), posto(b, fx - 5.0, 0, fz + 4.4, 90, 'armadura_oca', 16)
    papel(b, fx - 1.6, 0.02, fz - 2.4, 0, 'abismo_brecha')


def subida():
    b = bloco('andaime')
    p, q = contorno[6], contorno[7]
    a, c = entre(p, q, raios[6] - 0.5, raios[7] - 0.5)
    t = 0.42
    x, z = no_eixo(a, c, t, muro_t / 2 + 0.55 + 1.9)
    yaw = rumo(a, c) + 90
    andaime(b, x, 0, z, yaw, muro_h, 5.6, 1.95)
    with b.frame(x, 0, z, yaw):
        b.k.tijolo(-1.4, muro_h - 0.08, 1.9, 1.4, muro_h + 0.02, 3.6, 'PlankLight')
        b.solido(-1.4, muro_h - 0.12, 1.9, 1.4, muro_h, 3.6)
        caixa_mer(b, 3.8, 0, 0.6, 20), caixa_mer(b, 4.4, 0, 1.4, 80), mer(b, 'caixote', -4.2, 0, 1.0, 30, 7)
        refletor(b, -3.6, 0, -1.4, 20, 2.0, alcance=11)
        papel(b, -2.8, 1.5, -0.06, 180, 'abismo_andaime', 1), saque(b, 4.6, 0, -0.6, 0, 'Tools', 0.6)
    fx, fz = no_eixo(a, c, 0.78, 7.4)
    corrente(bloco('andaime'), fx, -0.3, fz, 2.5, 17.5)
    poca(b, fx, 0.02, fz, 1.9, 'LumeTeal', seed=9)
    for i in range(7): cristais(b, fx + math.sin(i * 0.9) * 2.6, 0, fz + math.cos(i * 0.9) * 2.6, 0.5, 1.1 + (i % 3) * 0.5, 5, seed=240 + i, alcance=9 if i == 3 else 0)


def pateo():
    b = bloco('patio')
    for x0, x1, z0, z1, s in ((-3.6, 3.6, 36.8, 58.8, 1), (-9.6, 9.6, 41.0, 52.4, 2)): pavimento(b, x0, x1, z0, z1, 0.05 if s == 1 else 0.035, 'laje' if s == 1 else 'patio', [] if s == 1 else [(-3.6, 3.6, 41.0, 52.4)], seed=s)
    laje(b, -3.6, 3.6, 36.4, 59.1, 0.05, 0.4, 'CastleStoneDark', solido=False, sem_teto=True)
    fonte(b, 0, 0.05, 46.6, 3.3, andares=1)
    som(b, 0, 1.4, 46.6, 'Waterfall', 16, 0.16)
    for s in (-1, 1):
        for z in (55.2, 39.6): lanterna(b, s * 5.4, 2.6, z, 90 * s, 'poste', alcance=11)
        estatua(b, s * 6.6, 0, 50.6, -90 * s, 1.7, ('espada', 'lanca')[s > 0], h_base=1.0)
    estatua(b, -6.6, 0, 43.0, 90, 1.7, 'lume', h_base=1.0, quebrada=True)
    entulho(b, 7.2, 0, 43.2, 1.3, 9, 0.6, 15)
    for x, z, g in ((-34, 50, 20), (-39, 47, 70), (-30.4, 53.6, 340)): boneco_treino(b, x, 0, z, g)
    for x, z in ((-50.6, 44.0), (-53.6, 41.2)): alvo(b, x, 0, z, 130)
    suporte_armas(b, -27.4, 0, 57.8, 180, 2.6, 91), suporte_armas(b, -31.0, 0, 57.8, 180, 2.6, 92)
    braseiro(b, -25.6, 0, 43.4, 1.1, 13), braseiro(b, 17.6, 0, 47.4, 1.1, 13), braseiro(b, -20.6, 0, 30.4, 1.1, 13), braseiro(b, 52.6, 0, 7.4, 1.1, 13), braseiro(b, -52.0, 0, -30.0, 1.1, 13), braseiro(b, 52.6, 0, -28.6, 1.1, 13)
    poco(b, -24.0, 0, 38.0)
    picadeiro(b, -36.0, 48.0, 6.9, abre=(100, 235), seed=4)
    pavilhao(b, 34.0, 0, 51.0, 250, 2.9, 5.2, seed=1), pavilhao(b, 41.6, 0, 47.6, 235, 2.1, 4.0, ('CastleRoof', 'CastleStoneLight'), seed=2, alcance=7)
    pilha_lenha(b, -54.6, 0, 25.4, 0, 6, 4, seed=3), pilha_lenha(b, 56.4, 0, -1.6, 90, 5, 3, seed=5)
    for x0, x1, z0, z1, s in ((-28.6, -9.8, 45.6, 48.4, 21), (-54.6, -7.0, 20.6, 23.4, 22)): pavimento(b, x0, x1, z0, z1, 0.03, dict(ABISMO_base.pisos['patio'], chance=0.62), seed=s)
    for x, z, s in ((-62.0, 42.6, 61), (57.6, 41.6, 62), (-62.6, -30.0, 63)): cogumelos(b, x, 0, z, 1.9, 6, 2.1, s, alcance=9)
    carroca(b, 12.6, 0, 54.4, 250, 'barris'), carroca(b, -13.6, 0, 53.8, 120, 'feno', True)
    for x, z, g in ((15.6, 56.6, 0), (16.5, 56.2, 30), (-16.8, 57.0, 10), (50.2, 1.6, 0), (50.3, 2.6, 40), (-51.6, 27.4, 10)): barril(b, x, 0, z, g)
    for x, z, g, a in ((-18.0, 56.8, 12, False), (18.4, 55.4, 40, True), (51.0, 0.0, 10, False), (-51.0, 28.8, 5, True)): caixote(b, x, 0, z, g, 0.85, aberto=a, coisa='HayDark')
    for x, z, r, s in ((-12.0, 30.0, 1.6, 1), (14.8, 24.0, 1.4, 2), (-44.0, 24.0, 1.8, 3), (49.4, 16.0, 1.5, 4), (-52.6, -14.0, 1.6, 5), (52.0, -16.0, 1.4, 6), (-58, -36, 1.7, 7), (58, -38, 1.7, 8), (20, 20, 1.3, 9)): capim(b, x, 0, z, r * 0.8, 9, s + 100)
    for x, z, s in ((-49.8, 20.0, 71), (49.8, -9.0, 72), (-60.0, -44.0, 73), (59.0, -46.0, 74)): cristais(b, x, 0, z, 1.0, 2.2, 7, seed=s, alcance=9)
    for x, z, s in ((-54.0, -40.0, 1), (54.4, -35.0, 2), (-14.6, 15.8, 3), (16.4, 15.8, 4)): cogumelos(b, x, 0, z, 0.8, 7, 0.55, s + 40, alcance=6)
    caixa(b, -56.6, 0, -45.8, 60, 'castelo')
    saque(b, 17.6, 0, 56.6, 0, 'General', 0.6), saque(b, -28.6, 0, 55.6, 0, 'Armory', 0.6), saque(b, -52.4, 0, 30.2, 0, 'General', 0.6)
    for x, z, g, q in ((-4.4, 57.0, 0, 'lanceiro_oco'), (4.4, 57.0, 0, 'lanceiro_oco'), (-8.0, 46.0, 30, 'armadura_oca'), (9.4, 40.6, 330, 'armadura_oca'), (-33.0, 46.0, 60, 'armadura_oca'), (-37.0, 52.0, 120, 'armadura_oca'), (20.0, 50.0, 300, 'capitao_oco'), (-53.0, -22.0, 0, 'armadura_oca'), (53.4, -22.0, 0, 'armadura_oca'), (52.0, 10.0, 300, 'armadura_oca')): posto(b, x, 0, z, g, q, 22)


def rondas():
    for i, t, lado in ((0, 0.16, 1), (6, 0.76, 1)): escada_adarve(i, t, lado)
    b = bloco('rondas')
    for i, ts in ((0, (0.12, 0.88)), (1, (0.5,)), (2, (0.2,)), (3, (0.42,)), (4, (0.22, 0.5, 0.78)), (5, (0.5,)), (6, (0.24, 0.72)), (7, (0.5,))):
        p, q = contorno[i], contorno[(i + 1) % 8]
        a, c = entre(p, q, raios[i], raios[(i + 1) % 8])
        for t in ts:
            x, z = no_eixo(a, c, t, -0.2)
            y = muro_h
            posto(b, x, y, z, rumo((0, 0), (x, z)), 'arqueiro_oco' if (i + int(t * 10)) % 3 else 'lanceiro_oco', 20)
            lx, lz = no_eixo(a, c, t + 0.06, -0.95)
            lanterna(b, lx, y + 2.6, lz, rumo((lx, lz), (x, z)), 'poste', alcance=10)
    for i in (2, 6, 4):
        x, z = contorno[i]
        y = (13.4 if i != 4 else 15.2) + 0.24
        braseiro(b, x + 0.6, y, z + 0.6, 1.0, 12), posto(b, x - 1.8, y, z - 0.6, rumo((0, 0), (x, z)), 'arqueiro_oco', 9)
    for i in (0, 1, 5, 7):
        x, z = contorno[i]
        luz(b, x, 12.4, z, 'TorchGlow', 9, 1.6, 0.1), luz(b, x, 3.6, z, 'TorchGlow', 8, 1.4, 0.12)
        posto(b, x + 1.2, muro_h, z - 1.0, rumo((0, 0), (x, z)), 'armadura_oca', 8)
        barril(b, x + 1.6, 0.06, z - 1.2), caixote(b, x - 1.4, 0.06, z + 1.4, 20, 0.8)
    x, z = contorno[5]
    caixa(b, x + 1.0, 13.8, z + 1.4, 200, 'nobre'), papel(b, x - 1.0, 13.82, z + 1.0, 40, 'abismo_torre'), luz(b, x, 16.4, z, 'TorchGlow', 9, 1.6, 0.1)
    x, z = contorno[7]
    caixa(b, x + 1.0, 13.8, z - 1.4, 330, 'castelo')
    x, z = contorno[3]
    cristais(b, x - 0.6, 0.05, z + 0.4, 1.8, 5.6, 9, seed=88, alcance=14), caixa(b, x + 2.0, 0.06, z - 2.0, 320, 'castelo')
    saque(b, contorno[0][0], 13.82, contorno[0][1], 0, 'Military', 0.6), saque(b, contorno[1][0], 13.82, contorno[1][1], 0, 'General', 0.6)
    h = bloco('muro_0')
    hera(h, -30.0, 8.6, 63 - muro_t / 2 - 0.05, 180, 5.0, 6.5, 201), hera(h, 24.0, 8.6, 63 + muro_t / 2 + 0.05, 0, 4.0, 5.5, 202), hera(h, -24.0, 8.4, 63 + muro_t / 2 + 0.05, 0, 5.0, 6.0, 203)


def patio_():
    quartel_()
    estabulo_()
    brecha()
    subida()
    pateo()
    rondas()


vistas = {
    'p_entrada': ((1.6, 1.7, 58.0), (0, 13, 14), 15), 'p_oeste': ((-22, 1.7, 56), (-56, 5, 20), 17), 'p_leste': ((14, 1.7, 56), (40, 3.0, 48), 18), 'p_quartel': ((-57.4, chao + 1.7, 3.0), (-65, chao + 1.6, 9), 16), 'p_cozinha': ((-57.4, chao + 1.7, 24.6), (-66, chao + 1.6, 17), 16), 'p_dorme': ((-60.0, 6.4, 16.4), (-63.6, 5.8, -4), 16),
    'p_capitao': ((-57.0, 6.4, 18.6), (-65, 5.6, 24.6), 16), 'p_estabulo': ((50, 1.7, 14), (66, 3, 22), 18), 'p_ferraria': ((54.6, 1.7, -4.6), (67, 2.0, -9), 18), 'p_brecha': ((56, 1.7, 6), (74, 3.6, 7), 18), 'p_brecha2': ((88, 1.7, 14), (72, 4, 6), 18), 'p_andaime': ((-88, 1.7, 22), (-76, 5, 6), 18), 'p_adarve': ((-52, 10.7, 55.4), (-10, 10.4, 62), 18)}
