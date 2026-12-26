from ABISMO_afundado_entrada import *


def monta(partes):
    todas = {'salao': (salao, banquete, escadaria, terraco_do_veu), 'ala': (ala_real, quartos), 'capela': (capela_submersa, passagem_da_capela, cripta_real), 'barcos': (casa_dos_barcos,), 'torres': (torre_torta, torre_caida, torre_do_sino, rochas_do_lago), 'entrada': (porta_da_mare, calcada, patio, claustro, cozinha_velha, muralha_da_mare)}
    for nome, fs in todas.items():
        if partes and nome not in partes: continue
        for f in fs: f()
    marca_covas(bloco('salao'))


rotas = {'rainha': (-14.8, andar_b, -19.0), 'salinha': (-21.4, andar_b, -20.0), 'mergulhador': (-17.0, andar_a, -21.6), 'tortatopo': (-29.8, 10.6, -31.2), 'barcos': (-31.0, -2.3, -5.0), 'coro': (20.1, mezanino, -11.4), 'varanda': (0.0, mezanino, -42.4), 'caida': (7.6, -2.1, -52.4), 'sinotopo': (-4.6, 14.4, -61.0), 'mezanino': (6.6, mezanino, -21.0), 'cozinha': (18.6, 0.05, 26.8), 'claustro': (-26.0, 0.06, 26.0), 'portatopo': (6.8, 11.6, 47.0), 'portatorta': (-6.4, 5.0, 45.0), 'noroeste': (-30.4, 4.6, 36.4)}


def conta():
    total = {}
    for b in blocos.values():
        n = {t: sum(len(f.verts) - 2 for f in k.bm.faces) for t, k in b.kits.items()}
        for t, q in n.items(): total[t] = total.get(t, 0) + q
        print('BLOCO %-16s %6d  %s' % (b.nome, sum(n.values()), n))
    print('TOTAL', sum(total.values()), total, 'solidos', len(Kit.solids))


fotos = {
    'trono': ((0, -5.4, -27.0), (0, -5.6, -36), 16), 'criptaletras': ((17.5, -9.9, -8.6), (17.5, -9.9, -3.8), 15), 'sinodentro': ((-5.6, 15.4, -58.6), (-3.8, 15.0, -63), 14),
    'pontecapela': ((11.4, 1.7, 1.6), (22, 0.6, -4), 16), 'pontecapela2': ((30, -1.6, -2), (17, 0.5, 1), 18), 'passagem': ((7.0, 2.3, -9.0), (12, 1.8, -11.6), 14), 'escadaala': ((-20.6, 2.4, -12.4), (-24, 1.8, -13.4), 13), 'guardaroupa': ((-22.4, 6.7, -6.6), (-13, 5.8, -11), 14), 'salinha': ((-19.8, 6.7, -17.4), (-23, 5.8, -24.4), 14), 'barcos2': ((-28.0, -0.6, -3.4), (-26.4, 0.4, -9), 15),
    'chegada': ((0.4, 1.7, 63.5), (0, 4, 40), 18), 'patio': ((3.0, 1.7, 42), (-1, 2.2, 14), 18), 'patio2': ((-3.4, 1.7, 21), (3, 2.5, 44), 17), 'claustro': ((-14.6, 1.8, 26.4), (-24, 1.6, 27), 15), 'cozinha': ((21.6, 1.75, 20.8), (15.6, 1.2, 29), 14), 'caida': ((11.2, 0.6, -46.6), (4, -1.0, -60), 16), 'caida2': ((26, -1.0, -60), (4, 0.5, -52), 22), 'torta': ((-46, -1.0, -52), (-26, 6, -28), 22), 'tortadentro': ((-28.4, 12.2, -29.0), (-31.6, 10.6, -33.6), 14), 'sino': ((-14, -0.6, -48), (-4, 7, -60), 18), 'lago2': ((40, 4, -86), (0, 4, -30), 24), 'aereo': ((64, 44, 70), (0, 0, -8), 26),
    'biblioteca': ((-21.6, andar_a + 1.7, -15.4), (-13, andar_a + 1.0, -8), 14), 'mergulhador': ((-10.8, andar_a + 1.7, -17.4), (-18, andar_a + 0.8, -24), 14), 'rainha': ((-18.2, andar_b + 1.7, -15.2), (-12, andar_b + 1.1, -23), 14), 'adega': ((-21.6, agua_y + 0.5, -7.2), (-14, -4.4, -20), 14), 'capela': ((17.5, mezanino + 1.7, -11.6), (17.5, -3, -26), 15), 'capelafundo': ((17.5, -5.0, -14.4), (17.5, -5.2, -30), 15), 'cripta': ((17.5, -10.6, -14.6), (17.5, -10.8, -5), 15), 'cripta2': ((13.6, -9.7, -4.2), (19, -11.6, -11), 14), 'barcos': ((-29.9, -0.6, -13.6), (-38, -2.6, -8), 15), 'oeste': ((-58, 6, 8), (-24, 0, -16), 22), 'leste': ((56, 5, -2), (18, 2, -20), 22),
    'eixo': ((0, 1.7, 17.5), (0, 0.6, -10), 18), 'eixo2': ((-2.4, 1.7, 13), (1, -1, -12), 17), 'geral': ((48, 22, 34), (0, 2, -16), 22), 'lago': ((-26, 3, -78), (0, 5, -30), 24), 'cima': ((-46, 40, 30), (0, 0, -18), 24),
    'nave': ((0, -1.6, -5), (0, 0.6, -36), 16), 'mezanino': ((-6.6, mezanino + 1.7, -5), (3, -3, -24), 16), 'mezanino2': ((6.4, mezanino + 1.7, -32), (-3, -2, -12), 16), 'mergulho': ((0.0, -6.4, -7), (0, -6.8, -30), 16), 'mergulho2': ((-3.6, -5.2, -28.5), (0.5, -7.2, -36), 16), 'varanda': ((-5.4, mezanino + 1.7, -38), (2, mezanino + 3, -60), 16), 'janela': ((0, mezanino + 1.7, -30), (0, mezanino + 5, -60), 18)}


if __name__ == '__main__':
    pedidos = [a for a in args() if not a.startswith('-')]
    comeca()
    monta([p for p in pedidos if p[0] != '@'])
    conta()
    if '-anda' in args():
        confere_tudo((0, 0, 60), solo_lago, 'afundado', (('agua', (-16, -2.4)), ('terreo', (-2.3, 3.4)), ('alto', (3.5, 40))), agua=agua_y, rotas=rotas)
    fecha('afundado', exporta='-exporta' in args())
    remenda('afundado')
    acende_materiais()
    chao_lago()
    agua_foto()
    veu_foto()
    modo = 'caverna' if '-n' in args() else 'interior' if '-i' in args() else 'estudio'
    ambiente(modo, 0.0016)
    grava_vistas('afundado', fotos)
    for nome in [p[1:] for p in pedidos if p[0] == '@'] or list(fotos): foto('afundado/' + nome + ('_n' if modo != 'estudio' else ''), *fotos[nome])
