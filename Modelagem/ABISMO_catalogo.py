from ABISMO_kit import *

grupos = {
    'mesa': [('mesa_longa', lambda b: mesa_longa(b, 0, 0, 0, toalha='CastleBanner'), 4), ('banco', lambda b: banco(b, 0, 0, 0), 4), ('cadeira', lambda b: (cadeira(b, -0.6, 0, 0, 20), cadeira(b, 0.6, 0, 0, -20, alta=True, bracos=True, almofada='CastleBanner')), 2.4), ('trono', lambda b: trono(b, 0, 0, 0), 8), ('escrivaninha', lambda b: escrivaninha(b, 0, 0, 0), 2.4), ('mesa_campo', lambda b: mesa_campo(b, 0, 0, 0, itens=('radio', 'amostras', 'lampada')), 2.4), ('prateleira', lambda b: prateleira(b, 0, 1, 0, coisas='pocoes'), 2.4), ('banqueta', lambda b: (banqueta(b, 0, 0, 0), caneco(b, 0, 0.45, 0, taca=True), jarro(b, 0.5, 0, 0), prato(b, -0.5, 0, 0)), 1.6)],
    'quarto': [('cama', lambda b: cama(b, 0, 0, 0), 3), ('cama_dossel', lambda b: cama(b, 0, 0, 0, w=1.9, cor='CastleBanner', dossel=True, rica=True), 4), ('beliche_quartel', lambda b: beliche_quartel(b, 0, 0, 0), 3), ('espelho', lambda b: espelho(b, 0, 0, 0), 2.4), ('quadro', lambda b: (quadro(b, -0.7, 1.5, 0), quadro(b, 0.7, 1.5, 0, tema='veu')), 3), ('bau', lambda b: (bau(b, -0.7, 0, 0), bau(b, 0.7, 0, 0, aberto=70, ouro=True)), 3), ('cortina', lambda b: cortina(b, 0, 3, 0), 3.6), ('tapete', lambda b: tapete(b, -1, 1, -2, 2, 0), 5)],
    'guarda': [('barril', lambda b: (barril(b, -0.8, 0, 0), barril(b, 0, 0, 0, aberto=True), barril(b, 1, 0, 0, deitado=True)), 3), ('pipas', lambda b: pipas(b, 0, 0, 0), 4), ('caixote', lambda b: (caixote(b, -0.6, 0, 0), caixote(b, 0.6, 0, 0, aberto=True, coisa='FungusCap')), 3), ('saco', lambda b: (saco(b, -0.4, 0, 0), saco(b, 0.4, 0, 0, deitado=True)), 2), ('suporte_armas', lambda b: suporte_armas(b, 0, 0, 0), 3), ('escudos_parede', lambda b: escudos_parede(b, 0, 1.6, 0), 4), ('armadura', lambda b: (armadura(b, -0.7, 0, 0), armadura(b, 0.7, 0, 0, arma='alabarda', capa='ClothNavy')), 3.4), ('armadura_tombada', lambda b: armadura(b, 0, 0, 0, tomba=True, pedestal=False), 3), ('boneco_treino', lambda b: (boneco_treino(b, -0.8, 0, 0), alvo(b, 0.8, 0, 0)), 3.4), ('feno', lambda b: (feno(b, -0.8, 0, 0), feno(b, 0.9, 0, 0, fardo=False)), 3), ('manivela', lambda b: manivela(b, 0, 0, 0), 3.4), ('grade_cela', lambda b: (grade_cela(b, (-2, 0), (2, 0), 0, porta=2, aberta=40), correntes_parede(b, 0, 1.8, -1)), 5)],
    'saber': [('estante_livros', lambda b: estante_livros(b, 0, 0, 0, escada_=True), 3.6), ('estante_dupla', lambda b: estante_livros(b, 0, 0, 0, dupla=True, d=0.7), 3.6), ('pilha_livros', lambda b: pilha_livros(b, 0, 0, 0, 5, aberto=True), 1.4), ('leitoril', lambda b: leitoril(b, 0, 0, 0), 2), ('globo', lambda b: globo(b, 0, 0, 0), 2.2), ('armila', lambda b: armila(b, 0, 0, 0), 3), ('telescopio', lambda b: telescopio(b, 0, 0, 0), 3), ('quadro_notas', lambda b: quadro_notas(b, 0, 0, 0), 3)],
    'cozinha': [('caldeirao', lambda b: caldeirao(b, 0, 0, 0), 1.6), ('cozinha_forno', lambda b: cozinha_forno(b, 0, 0, 0), 3.6), ('carnes', lambda b: carnes(b, 0, 2, 0), 2.4), ('prateleira_potes', lambda b: prateleira(b, 0, 1, 0), 2.4), ('lareira', lambda b: lareira(b, 0, 0, 0), 4.4), ('castical', lambda b: (castical(b, -0.4, 0, 0), castical(b, 0.5, 0, 0, 5, alto=True)), 2.4)],
    'sagrado': [('altar_lume', lambda b: altar_lume(b, 0, 0, 0), 4), ('banco_capela', lambda b: banco_capela(b, 0, 0, 0), 3), ('sarcofago', lambda b: sarcofago(b, 0, 0, 0), 3.4), ('sarcofago_aberto', lambda b: sarcofago(b, 0, 0, 0, aberto=True, brilho='LumeTeal'), 3.4), ('nicho_ossos', lambda b: (nicho_ossos(b, 0, 0, 0), nicho_ossos(b, 0, 0.9, 0, corpo=False)), 2.6), ('ossos', lambda b: ossos(b, 0, 0, 0), 2), ('estatua', lambda b: estatua(b, 0, 0, 0), 5), ('estatua_lume', lambda b: estatua(b, 0, 0, 0, arma='lume'), 5)],
    'vila': [('carroca', lambda b: carroca(b, 0, 0, 0), 5), ('barraca_mercado', lambda b: barraca_mercado(b, 0, 0, 0), 4.6), ('barraca_panos', lambda b: barraca_mercado(b, 0, 0, 0, pano=('ClothNavy', 'AgedGold'), coisas='panos'), 4.6), ('bigorna', lambda b: bigorna(b, 0, 0, 0), 1.8), ('forja', lambda b: forja(b, 0, 0, 0), 4.6), ('poco', lambda b: poco(b, 0, 0, 0), 4), ('fonte', lambda b: fonte(b, 0, 0, 0), 6), ('lanterna', lambda b: lanterna(b, 0, 2.6, 0, tipo='poste'), 4)],
    'tecidos': [('estandarte', lambda b: (estandarte(b, -0.8, 3.4, 0), estandarte(b, 0.8, 3.4, 0, cor='ClothNavy', rasgado=0.3)), 4.4), ('tapecaria_veu', lambda b: tapecaria(b, 0, 3, 0), 4), ('tapecaria_castelo', lambda b: tapecaria(b, 0, 3, 0, tema='castelo', cor='CastleBannerDark'), 4), ('tapecaria_descida', lambda b: tapecaria(b, 0, 3, 0, tema='descida', cor='CastleRoofDark'), 4)],
    'meridiano': [('refletor', lambda b: refletor(b, 0, 0, 0), 3), ('caixa_mer', lambda b: caixa_mer(b, 0, 0, 0), 1.6), ('cabo', lambda b: cabo(b, [(-1.5, 0.03, 0), (1.5, 0.03, 0.6)]), 3.4), ('fita_zebrada', lambda b: fita_zebrada(b, (-2, 0, 0), (2, 0, 0)), 5), ('mer_gerador', lambda b: mer(b, 'gerador', 0, 0, 0, ligado=True), 2.8), ('mer_esqueleto', lambda b: mer(b, 'esqueleto', 0, 0, 0, pose='encostado', roupa='jaleco'), 2)],
    'natureza': [('cristais', lambda b: cristais(b, 0, 0, 0), 3.4), ('cristais_geodo', lambda b: cristais(b, 0, 0, 0, cores=('GeodePurple', 'LumeViolet'), nucleo='GeodePink', seed=4), 3.4), ('cristal_grande', lambda b: cristal_grande(b, (0, -0.4, 0), (1.4, 7, 0.4), 0.9), 9), ('musgo', lambda b: musgo(b, 0, 0, 0), 2.6), ('hera', lambda b: hera(b, 0, 2.6, 0), 3.4), ('entulho', lambda b: entulho(b, 0, 0, 0), 4), ('rampa_entulho', lambda b: rampa_entulho(b, 0, 2.5, 180, 0, 3), 8), ('cogumelos', lambda b: cogumelos(b, 0, 0, 0), 1.8), ('poca', lambda b: poca(b, 0, 0, 0), 3), ('teia', lambda b: teia(b, 0, 1, 0), 2), ('viga_caida', lambda b: viga_caida(b, (-1.5, 0.1, 0), (1.4, 1.6, 0.4)), 4), ('pedras', lambda b: pedras(b, 0, 0, 0), 3)]}


def casa_teste(b):
    fs = [furo(-1.2, 2.5, 1.2, 0, 2.3, 'porta', cor='WoodDark'), furo(1.4, 2.5, 1.0, 1.0, 2.2, 'janela_arco', cor='WoodDark'), furo(3.5, 0, 0.9, 1.0, 2.2, 'janela_arco', cor='WoodDark')]
    fs2 = [furo(-1.4, 2.8, 0.9, 3.9, 5.1, 'janela_arco', cor='WoodDark'), furo(1.4, 2.8, 0.9, 3.9, 5.1, 'janela_arco', cor='WoodDark'), furo(3.8, 0, 0.9, 3.9, 5.1, 'janela_arco', cor='WoodDark')]
    paredes(b, ret(-3.5, 3.5, -2.5, 2.5), 0, 2.9, 0.35, fs, fora='castelo', dentro='reboco', cunhal=0.6)
    p = ret(-3.8, 3.8, -2.8, 2.8)
    paredes(b, p, 2.9, 2.8, 0.3, fs2, fora='reboco_creme', dentro='reboco')
    enxaimel(b, p, 2.9, 2.8, 0.3, fs2)
    laje(b, -3.9, 3.9, -2.9, 2.9, 2.95, 0.25, 'WoodDark')
    telhado(b, -4, 4, -3, 3, 5.7, 3.6, 'x', 'telha_madeira', oitoes='reboco_creme', dentro='reboco')
    chamine(b, 2.4, 6.6, -1.2)


grupos['casas'] = [('casa_enxaimel', casa_teste, 11)]


def catalogo_fotos(nome, lado=12.0):
    comeca()
    tris = {}
    for i, (rotulo, desenha, tam) in enumerate(grupos[nome]):
        b = bloco(rotulo)
        with b.frame(i * lado, 0, 0): desenha(b)
        tris[rotulo] = b.triangulos()
    fecha('x', exporta=False)
    acende_materiais()
    chao_foto(-0.005, 400)
    ambiente('estudio')
    for i, (rotulo, desenha, tam) in enumerate(grupos[nome]):
        foto('kit/%s_%02d_%s_%d' % (nome, i, rotulo, tris[rotulo]), (i * lado + tam * 0.62, tam * 0.62, tam * 1.02), (i * lado, tam * 0.27, 0), 30, (480, 420))


for nome in [a for a in args() if a in grupos] or grupos: catalogo_fotos(nome)
