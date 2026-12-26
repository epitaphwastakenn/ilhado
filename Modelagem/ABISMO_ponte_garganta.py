from ABISMO_ponte_mina import *


def peca_fundo():
    b = bloco('fundo')
    for i in range(6): b.d.tijolo(-3.6 + i * 1.2 + 0.02, 0.05, -7.7, -3.6 + (i + 1) * 1.2 - 0.02, 0.12, -4.4, 'PlankDark' if i % 2 else 'WoodDark', sem='b')
    b.solido(-3.6, -0.2, -7.7, 3.6, 0.12, -4.4)
    trilhos(b, [(-1.45, -6.4), (-1.45, -3.0), (0.6, 0.6), (4.4, 3.4), (9.4, 4.6)], y=0.1, dormentes=0.8)
    vagonete_lume(b, 3.4, 0.14, 2.7, 52, 4)
    vagonete_lume(b, -1.45, 0.14, -2.6, 2, 0, False)
    refletor(b, -4.4, 0, -2.6, 40, 2.8, True, 'Frost', 15, 2.4)
    for q in range(5): cilindro_lume(b, 5.6 + 0.45 * (q % 3), 0.02, -3.2 + 0.45 * (q // 3), 0, False, q != 1)
    with b.frame(6.6, 0, -0.6, -24):
        k = b.k
        for s in (-1, 1):
            k.quad(*[(s * 1.7, 0, -1.8), (s * 1.7, 0, 1.8), (0, 2.2, 1.8), (0, 2.2, -1.8)][::1 if s < 0 else -1], 'DiverCanvas')
            k.quad(*[(s * 1.7, 0, -1.8), (s * 1.7, 0, 1.8), (0, 2.2, 1.8), (0, 2.2, -1.8)][::-1 if s < 0 else 1], 'DiverCanvasDark')
        for zz in (-1.8, 1.8): b.d.tube((0, 0, zz), (0, 2.35, zz), 0.035, None, 4, 'MetalDark')
        k.tri((-1.7, 0, -1.78), (0, 2.2, -1.78), (1.7, 0, -1.78), 'DiverCanvasDark')
        k.tri((1.7, 0, -1.79), (0, 2.2, -1.79), (-1.7, 0, -1.79), 'DiverCanvas')
        b.casco([(-1.7, 0, -1.8), (-1.6, 0, -1.8), (0, 2.2, -1.8), (-1.7, 0, 1.8), (-1.6, 0, 1.8), (0, 2.2, 1.8)])
        b.casco([(1.7, 0, -1.8), (1.6, 0, -1.8), (0, 2.2, -1.8), (1.7, 0, 1.8), (1.6, 0, 1.8), (0, 2.2, 1.8)])
        with b.frame(-0.7, 0, 0): cama_palha(b, 0, 0, 0, 0, 'ClothOlive', 5)
        lanterna(b, 0, 1.3, 0.6, tipo='teto', haste=0.4, alcance=6)
        saque(b, 0.7, 0.02, -0.6, 0, 'Camp')
    mesa_campo(b, 8.8, 0, 1.4, 60, 1.7, 0.7, itens=('amostras', 'papeis'), seed=21)
    caixa_mer(b, 4.6, 0, -4.4, 12)
    caixa_mer(b, 4.7, 0.5, -4.4, -20, 0.7, 0.4, 0.45, 'LabWhite')
    caixa(b, 8.6, 0, -3.6, -30, 'mina')
    saque(b, 1.0, 0.02, 3.0, 0, 'Tools')
    fita_zebrada(b, (-4.4, 0, 1.2), (0.0, 0, 4.4))


def peca_saida():
    b = bloco('saida')
    for i in range(5): b.d.tijolo(-1.6 + 0.3 * (i % 2), 0.0, 2.2 - i * 1.15, 1.7 - 0.2 * (i % 3), 0.09, 3.2 - i * 1.15, 'CastleStoneDark' if i % 2 else 'CastleStone', sem='b')
    for s in (-1, 1): braseiro(b, s * 3.0, 0, 2.6, 1.1, 11)
    entulho(b, 4.2, 0, -1.4, 1.4, 11, 0.7, 5)
    cristais(b, -4.6, 0, -1.6, 0.9, 2.0, 7, seed=8, alcance=8)
    posto(b, -1.0, 0.1, 0.4, 180, 'armadura_oca', 14)
    posto(b, 2.2, 0.1, -1.0, 180, 'lanceiro_oco', 14)


def peca_ossada():
    b = bloco('ossada')
    k = b.k
    coluna_ = [(-6.4, 0.4, 0.2), (-4.4, 1.2, 0.0), (-2.2, 1.7, 0.1), (0.2, 1.8, 0.0), (2.6, 1.4, -0.1), (4.8, 0.8, 0.1), (7.0, 0.25, 0.3)]
    k.path(coluna_, (0.12, 0.2, 0.26, 0.28, 0.25, 0.2, 0.1), 6, 'OldBone', smooth=False)
    for i in range(9):
        t = i / 8
        x, y = -3.6 + 7.0 * t, 1.5 + 0.35 * math.sin(math.pi * t)
        r = 1.1 + 1.0 * math.sin(math.pi * (0.15 + 0.7 * t))
        for s in (-1, 1): b.d.path([(x, y, 0), (x + 0.1, y + 0.1, s * r * 0.7), (x + 0.2, y - 0.8, s * r), (x + 0.1, -0.1, s * r * 0.72)], (0.13, 0.12, 0.09, 0.03), 5, 'OldBone', smooth=False)
        b.d.tube((x, y + 0.1, 0), (x + 0.05, y + 0.62, 0), 0.1, 0.03, 4, 'OldBone')
    with b.frame(8.6, 0.5, 0.4, 82, 8):
        k.box((0, 0.3, 0), (1.2, 0.8, 1.5), 'OldBone', bevel=0.2)
        k.box((0, 0.1, 1.2), (0.8, 0.45, 1.2), 'OldBone', bevel=0.14)
        for s in (-1, 1):
            k.box((s * 0.42, 0.45, 0.55), (0.3, 0.3, 0.3), 'Soot', bevel=0.05)
            b.d.path([(s * 0.5, 0.65, -0.4), (s * 1.0, 1.0, -0.9), (s * 1.3, 1.6, -0.9)], (0.16, 0.11, 0.03), 5, 'OldBone', smooth=False)
            for q in range(4): b.d.tube((s * 0.33, -0.05, 0.75 + q * 0.28), (s * 0.33, -0.35, 0.77 + q * 0.28), 0.07, 0.01, 4, 'EyeWhite')
        b.casco([(sx * 0.6, yy, zz) for sx in (-1, 1) for yy in (-0.1, 0.7) for zz in (-0.7, 1.8)])
    b.casco([(x, y, s * 0.35) for x, y in ((-4, 1.0), (4, 1.0), (-4, 1.9), (4, 1.6)) for s in (-1, 1)])
    cristais(b, -0.6, 0, 1.0, 0.8, 1.7, 7, cores=('LumeBlue', 'VeilBlue', 'LumeTeal'), seed=12, alcance=8)
    cogumelos(b, 3.0, 0, -1.6, 0.7, 7, 0.5, 13, alcance=5)
    caixa(b, 1.4, 0, -0.1, 90, 'mina')
    saque(b, 5.6, 0.02, 1.8, 0, 'Hunting')


def peca_rochas():
    b = bloco('rochas')
    rng = random.Random(9)
    for i, (x, z, r) in enumerate(((0, 0, 2.2), (2.6, 1.0, 1.5), (-2.4, 0.8, 1.7), (0.8, -2.2, 1.2), (-1.2, 2.3, 1.0), (4.2, -0.8, 0.9), (-4.2, -0.6, 0.8))): b.k.blob((x, r * 0.32, z), (r, r * 0.78, r * rng.uniform(0.8, 1.1)), ('CavernRock', 'CavernRockDark', 'CavernRockLight')[i % 3], 1, 0.2, i + 4, False, True, 1.3)
    estalactites(b, 1.6, 0, 2.6, 1.6, 6, 2.6, 7, 'CavernRock', 'CavernRockLight', sobe=True)
    cristais(b, -2.6, 0.9, -1.4, 0.7, 1.6, 6, seed=17, alcance=7)
    musgo(b, 1.2, 1.55, 0.2, 0.9, 5)


def peca_gaiola():
    b = bloco('gaiola')
    gaiola(b, 0, 0, 0, 0)


pecas = {'fundo': peca_fundo, 'saida': peca_saida, 'ossada': peca_ossada, 'rochas': peca_rochas, 'gaiola': peca_gaiola}


if __name__ == '__main__':
    if '-exporta' in args():
        for nome, faz in pecas.items():
            comeca()
            faz()
            fecha('ponte_' + nome, exporta=True)
        remenda('ponte_fundo', 'ponte_ossada')
        sys.exit()
    comeca()
    for i, faz in enumerate((peca_fundo, peca_saida, peca_ossada, peca_rochas, peca_gaiola)):
        for q in ('fundo', 'saida', 'ossada', 'rochas', 'gaiola'): bloco(q).pilha[0] = at(i * 26, 0, 0)
        faz()
    for b in blocos.values(): print(b.nome, b.triangulos())
    fecha('x', exporta=False)
    acende_materiais()
    chao_foto(-0.02, 200)
    ambiente('estudio')
    for i, nome in enumerate(('fundo', 'saida', 'ossada', 'rochas', 'gaiola')): foto('ponte/peca_' + nome, (i * 26 + 9, 5, 13), (i * 26 + 1, 0.8, 0), 22)
    ambiente('caverna')
    foto('ponte/peca_fundo_n', (9, 3, 12), (2, 0.8, 0), 20)
