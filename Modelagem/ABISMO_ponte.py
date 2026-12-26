from ABISMO_ponte_mina import *


f1c = 3.3


def monta(partes):
    todas = {'vao': (tabuleiro_norte, pegao, vao_sul, encostos, rebaixos, pista, jaulas), 'fosso': (fosso,), 'sentinelas': (sentinelas_pegao,), 'torre': (torre_meio,), 'casas': (estalagem, passadico, pedagio, candeeiro, capela), 'norte': (portao_norte, cantos_norte, beirada_norte, quartel, arsenal, patio_norte), 'sul': (portao_sul, muros_sul), 'dentro': (galeria_norte, galeria_sul, salas_torre, rua_da_ponte, lado_oeste_do_pegao, fundo_do_poco), 'mina': (ferraria_sul, ruina_sul, elevador, patio_mina, pecas_da_garganta)}
    for nome, fs in todas.items():
        if partes and nome not in partes: continue
        for f in fs: f()


rotas = {'capitao': (1.8, andar2, -3.0), 'terraco': (-5.2, terraco, 4.6), 'poco': (0.5, fundo, 0.5), 'galeria': (3.4, galeria, 11.4), 'maquinas': (0.0, galeria, -22.6), 'ledge': (13.4, -13.7, -3.4), 'secreto': (-13.4, -13.7, 2.4), 'estalagem': (-7.0, 6.4, 13.0), 'pedagio': (7.8, 6.4, 13.4), 'candeeiro': (-6.6, 3.2, 17.8), 'capela': (8.0, 0.05, 23.6), 'portanorte': (-1.8, ronda, 45.4), 'torrenorte': (7.5, 12.4, 46.0), 'quartel': (-31.5, 3.65, 35.4), 'portasul': (-1.0, 13.0, -44.8), 'ferraria': (-6.6, 3.6, -22.8), 'cantonoroeste': (-42.0, ronda, 40.0), 'passarela': (0.0, galeria, -11.0)}


def rebaixado(x, z): return solo(x, z) if max(abs(x) - 6.6, 0) > 2.7 or abs(abs(z) - 25.4) > 5.3 else min(solo(x, z), -6.0)


def conta():
    total = {}
    for b in blocos.values():
        n = {t: sum(len(f.verts) - 2 for f in k.bm.faces) for t, k in b.kits.items()}
        for t, q in n.items(): total[t] = total.get(t, 0) + q
        print('BLOCO %-16s %6d  %s' % (b.nome, sum(n.values()), n))
    print('TOTAL', sum(total.values()), total, 'solidos', len(Kit.solids))


if __name__ == '__main__':
    pedidos = [a for a in args() if not a.startswith('-')]
    comeca()
    monta([p for p in pedidos if p[0] != '@'])
    conta()
    if '-anda' in args():
        confere_tudo((0, 0, 62), rebaixado, 'ponte', (('fundo', (-46, -30)), ('ledge', (-29, -8)), ('galeria', (-7.9, -1.5)), ('rua', (-1.4, 2.4)), ('andar', (2.5, 9)), ('alto', (9.1, 40))), rotas=rotas)
    fecha('ponte', exporta='-exporta' in args())
    remenda('ponte')
    acende_materiais()
    chao_garganta()
    modo = 'caverna' if '-n' in args() else 'interior' if '-i' in args() else 'estudio'
    ambiente(modo, 0.0016)
    if modo != 'estudio':
        for o in bpy.data.objects:
            if o.type == 'LIGHT' and o.name.startswith('lampada'): o.data.energy *= 0.5
    fotos = {
        'posto': ((2.0, galeria + 1.7, 7.6), (5, galeria + 0.9, 12), 14), 'deposito': ((1.8, galeria + 1.7, 14.2), (5, galeria + 0.8, 18.6), 14), 'celas': ((-1.8, galeria + 1.7, 13.6), (-4.8, galeria + 0.9, 8), 14), 'oratorio': ((-1.8, galeria + 1.7, 20.6), (-5, galeria + 1.0, 17.4), 14), 'corredor': ((0, galeria + 1.7, 26.6), (0, galeria + 1.4, 7), 16), 'maquinas': ((4.6, galeria + 1.7, -21.6), (-2, galeria + 1.2, -20), 14), 'passarela': ((-0.2, galeria + 1.7, -15.4), (0, galeria + 1.2, -7), 18), 'correntes': ((5.4, andar1 + 1.7, 4.4), (-1.5, andar1 + 1.2, -3), 14), 'capitao': ((-5.6, andar2 + 1.75, 4.6), (2, andar2 + 1.0, -2), 14),
        'elevador': ((13, 2.2, -31), (21, 0, -18), 18), 'elevador2': ((40, -14, 8), (18, -20, -18), 20), 'patiomina': ((8, 1.7, -36), (28, 1.4, -34), 18), 'estrebaria': ((-15.6, 1.7, -35.0), (-26, 1.2, -37.4), 15), 'ferraria': ((-4.6, 1.75, -18.4), (-7, 1.0, -25), 15), 'escadafora': ((-26, -4, 20), (-10, -9, 0), 24), 'ruasul': ((-1.5, 1.7, -29.5), (1, 3.4, -14), 18),
        'chegada': ((0.6, 1.7, 71), (0, 8, 46), 20), 'chegada2': ((-14, 1.7, 66), (4, 8, 48), 18), 'patio': ((-2, 1.7, 40), (-26, 3, 36), 18), 'patio2': ((2, 1.7, 40), (24, 3, 37), 18), 'aereo': ((78, 52, 84), (0, -2, 4), 24), 'aereo2': ((-80, 40, -70), (0, 0, -6), 24),
        'sul': ((2, 1.7, -72), (0, 8, -46), 20), 'patiosul': ((-3, 1.7, -40), (-26, 3, -36), 18), 'patiosul2': ((3, 1.7, -40), (26, 2, -36), 18), 'letreiro': ((0.6, 1.7, 58), (0, 7, 50), 26), 'fundoletras': ((4.4, fundo + 1.9, -2.4), (-5.8, fundo + 2.4, 0.4), 16), 'portasul1': ((5.6, ronda + 1.75, -47.6), (-3, ronda + 1.2, -44.6), 14), 'escadasul': ((-4.2, 1.75, -49.4), (-5.6, 3.4, -43), 14), 'corpoguarda': ((1.8, galeria + 1.7, 26.4), (4.6, galeria + 0.9, 21), 14), 'estalagem3': ((-4.4, 8.1, 11.2), (-9, 7.2, 14.4), 14), 'pedagio2': ((4.3, 5.0, 17.4), (9, 4.2, 13), 14), 'candeeiro2': ((-4.4, 4.9, 19.6), (-9, 4.0, 17), 14), 'escadaoeste': ((-2.2, galeria + 1.7, 22.4), (-4.8, galeria + 1.2, 26), 14), 'fossofundo': ((4.8, fundo + 1.9, 0.6), (-3, fundo + 1.6, -3), 14), 'camaranorte': ((-3.6, ronda + 1.7, 43.8), (3, ronda + 1.2, 48), 15), 'quartel1': ((-22.2, 1.75, 33.4), (-29, 1.2, 37), 15), 'quartel2': ((-21.4, f1c + 2.1, 33), (-34, f1c + 1.2, 37), 15), 'arsenal': ((28.8, 1.75, 34.2), (20.6, 1.2, 38.4), 15), 'portasul2': ((5.6, 14.8, -42.6), (-4, 14.0, -48), 15), 'ronda': ((-34, ronda + 1.7, 41.8), (-8, ronda + 2, 45.4), 18),
        'rua': ((0, 1.7, 30), (0, 4.2, 8), 18), 'rua2': ((2.2, 1.7, 8.4), (-2, 3.6, 24), 16), 'casasoeste': ((-34, 2, 30), (-6, 1, 14), 24), 'casasleste': ((36, 4, 30), (6, 2, 16), 24),
        'taverna': ((-4.6, 1.75, 14.6), (-9, 1.0, 11), 15), 'taverna2': ((-9.6, f1c + 1.7, 11), (-5, f1c + 1.0, 14.5), 15), 'pedagio1': ((4.6, 1.75, 12.7), (9, 1.0, 16.5), 15), 'pedagio3': ((4.0, 8.1, 17.6), (8.6, 7.2, 13.2), 15), 'candeeiro1': ((-4.5, 1.75, 16.7), (-9, 1.1, 20), 15), 'capela1': ((4.6, 1.75, 23.6), (10, 2.4, 23.6), 15), 'passadico': ((-3.0, 8.1, 13.75), (3, 7.7, 13.75), 15),
        'geral': ((62, 14, 38), (0, -8, 0), 20), 'lado': ((70, -12, 0), (0, -10, 0), 20), 'baixo': ((46, -38, 6), (4, -14, 0), 18), 'cima': ((40, 46, 52), (0, -4, 0), 22),
        'pista': ((0, 1.7, 29), (0, 5, 0), 20), 'pistasul': ((-1, 1.7, -29), (0, 5, 0), 20), 'capuz': ((3.5, 1.7, 9.5), (14, 0, -1), 22), 'galeria': ((0, galeria + 1.7, 28), (0, galeria + 1.4, 8), 18),
        'poco': ((-5, galeria + 1.7, -4.4), (2, -16, 3), 14), 'pocofundo': ((-3, fundo + 1.8, -3.6), (1, -20, 1), 14), 'andar1': ((-3, andar1 + 1.7, -4.8), (3, andar1 + 1.5, 4), 16), 'andar2': ((3.4, andar2 + 1.7, -4.8), (-3, andar2 + 1.5, 4), 16), 'terraco': ((-6.6, terraco + 1.9, 5.8), (3, terraco + 2.5, -1), 16)}
    grava_vistas('ponte', fotos)
    quero = [p[1:] for p in pedidos if p[0] == '@'] or list(fotos)
    for nome in quero:
        if nome in fotos: foto('ponte/' + nome + ('_n' if modo != 'estudio' else ''), *fotos[nome])
