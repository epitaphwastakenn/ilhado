from LUGAR_tundra_mansao_kit import *
from OFICINA_acervo_tundra_neve import neva
from OFICINA_acervo_tundra_familia import corrimao_nobre, tapete_escada

a, d, e, f, g = 1.2, 5.9, 10.2, 14.1, 18.2
alturaTorre = 22.7


def salas(c):
    xa, pq = 'casa_xadrez', 'casa_parque'
    t = dict(fundo=2.6)
    nobre = dict(piso=pq, teto='PlasterWhite')
    c.sala('hall', -8.6, 8.6, 2.6, 16.5, a, 8.5, piso=xa, parede='casa_hall', teto='PlasterWhite', **t)
    c.sala('hall_fundo', -8.6, 8.6, -1.7, 2.6, a, 4.2, piso=xa, parede='casa_hall', teto='PlasterWhite', **t)
    c.sala('jantar', -22.5, -9, 2.1, 12.5, a, 4.2, parede='casa_vinho', **nobre, **t)
    c.sala('cozinha', -22.5, -9, -8.1, 1.7, a, 4.2, piso='casa_cozinha', parede='casa_azulejo', teto='PlasterWhite', **t)
    c.sala('despensa', -14, -9, -16.5, -8.5, a, 4.2, piso='lajota', parede='casa_branco', teto='PlasterWhite', **t)
    c.sala('esc_o0', -22.5, -14.5, -16.5, -8.5, a, 4.2, piso='lajota', parede='casa_creme', teto='PlasterWhite', **t)
    c.sala('estar', -8.6, 8.6, -16.5, -2.1, a, 4.2, parede='casa_verde', **nobre, **t)
    c.sala('charutos', 9, 22.5, -8.1, 1.7, a, 4.2, parede='casa_vinho', **nobre, **t)
    c.sala('armas', 9, 14, -16.5, -8.5, a, 4.2, parede='casa_verde', **nobre, **t)
    c.sala('torre0', 14.5, 22.5, -16.5, -8.5, a, 4.2, piso=pq, parede='casa_creme', teto='PlasterWhite', **t)
    c.sala('biblioteca', 12.4, 20.2, 5.2, 12.5, a, 8.5, parede='nogueira', **nobre, **t)
    c.sala('bib_fundo', 12.4, 22.5, 2.1, 5.2, a, 4.2, parede='nogueira', **nobre, **t)
    c.sala('bib_leste', 20.2, 22.5, 5.2, 12.5, a, 4.2, parede='nogueira', **nobre, **t)
    c.sala('bib_canto', 9, 12.4, 2.1, 12.5, a, 4.2, parede='nogueira', **nobre, **t)

    c.sala('galeria', -8.6, 8.6, -1.7, 2.6, d, 3.8, parede='casa_vinho', **nobre)
    c.sala('nonna', -22.5, -9, -8.1, 1.7, d, 3.8, parede='casa_ocre', **nobre)
    c.sala('hospede_a', -15.5, -9, 2.1, 12.5, d, 3.8, parede='casa_azul', **nobre)
    c.sala('hospede_b', -22.5, -15.9, 2.1, 12.5, d, 3.8, parede='casa_verde', **nobre)
    c.sala('banheiro', -14, -9, -16.5, -8.5, d, 3.8, piso='casa_cozinha', parede='casa_azulejo', teto='PlasterWhite')
    c.sala('esc_o1', -22.5, -14.5, -16.5, -8.5, d, 3.8, piso=pq, parede='casa_creme', teto='PlasterWhite')
    c.sala('conselho', -8.6, 8.6, -16.5, -2.1, d, 3.8, parede='casa_vinho', **nobre)
    c.sala('saleta', 9, 22.5, -8.1, 1.7, d, 3.8, parede='casa_creme', **nobre)
    c.sala('hospede_c', 9, 14, -16.5, -8.5, d, 3.8, parede='casa_azul', **nobre)
    c.sala('torre1', 14.5, 22.5, -16.5, -8.5, d, 3.8, piso=pq, parede='casa_creme', teto='PlasterWhite')
    c.sala('mezanino', 12.4, 22.5, 2.1, 5.2, d, 3.8, parede='nogueira', **nobre)
    c.sala('mezanino_l', 20.2, 22.5, 5.2, 12.5, d, 3.8, parede='nogueira', **nobre)
    c.sala('segredo', 9.6, 12, 2.1, 12.5, d, 3.8, chega=(10.8, 3.1), piso='lajota', parede='tijolo', teto='WoodDark')

    alto = dict(piso='tabua', parede='casa_creme', cobre=0)
    c.sala('escritorio', -8.6, 8.6, 5, 16.5, e, 4.2, parede='nogueira', **nobre)
    c.sala('antessala', -8.6, 8.6, -1.7, 4.6, e, 3.4, parede='casa_verde', **nobre)
    c.sala('suite', -8.6, 8.6, -16.5, -2.1, e, 3.4, parede='casa_vinho', **nobre)
    c.sala('closet', 9, 14, -16.5, -8.5, e, 3.4, parede='casa_creme', **nobre)
    c.sala('banho_dom', -14, -9, -16.5, -8.5, e, 3.4, piso=xa, parede='casa_azulejo', teto='PlasterWhite')
    c.sala('sotao', -22.5, -9.6, -7.5, 12.5, e, 2.6, **alto)
    c.sala('dormitorio', 9.6, 22.5, -7.5, 1.7, e, 2.6, **alto)
    c.sala('dormitorio_n', 12.4, 22.5, 1.7, 12.5, e, 2.6, **alto)
    c.sala('segredo_alto', 9.6, 12, 2.1, 12.5, e, 2.6, chega=(10.8, 11.9), piso='tabua', parede='tijolo', teto='WoodDark', cobre=0)
    c.sala('esc_o2', -22.5, -14.5, -16.5, -8.5, e, 3.4, piso=pq, parede='casa_creme', teto='PlasterWhite')
    c.sala('torre2', 14.5, 22.5, -16.5, -8.5, e, 3.4, piso=pq, parede='casa_creme', teto='PlasterWhite')
    c.sala('torre3', 14.5, 22.5, -16.5, -8.5, f, 3.6, piso=pq, parede='casa_creme', teto='PlasterWhite')
    c.sala('radio', 14.5, 22.5, -16.5, -8.5, g, 4.0, piso='vinil', parede='casa_branco', teto='White')

    laje = dict(ceu=True, piso='lajota')
    c.sala('soleira_l', 23, 24.2, -1.5, 1.5, a - 0.03, fundo=2.5, **laje)
    c.sala('soleira_o', -24.2, -23, -1.2, 1.2, a - 0.03, fundo=2.5, **laje)
    c.sala('portico', -8.6, 8.6, 17, 21, a, ceu=True, piso=xa, fundo=2.6)
    c.sala('terraco', -8.6, 8.6, -21, -17, a, fundo=2.6, **laje)
    c.sala('sacada', -9, 9, 17, 21.3, e, laje=0.6, **laje)
    madeira = dict(ceu=True, piso='tabua', laje=0.3)
    c.sala('varanda_o', -24.7, -23, 8.9, 12.5, d, **madeira)
    c.sala('varanda_l', 23, 24.7, 8.9, 12.5, d, **madeira)
    c.sala('telhado', -9, 9, -17, 4.5, f, **laje)
    c.sala('telhado_l', 9, 14, -17, -8.2, f, **laje)
    c.sala('telhado_o', -14, -9, -17, -8.2, f, **laje)


def vaos(c):
    porta = c.porta
    c.porta = lambda *q, **op: porta(*q, **(op if len(q) > 7 else dict(dict(folha='estante' if q[0].startswith('segredo') else 'RoofShingleDark'), **op)))
    c.porta('hall', 'portico', 'n', 0, 2.8, 3.2)
    for u in (-3.2, 3.2): c.abre('hall_fundo', 'estar', 's', u, 2.6, 3.2)
    c.abre('hall_fundo', 'charutos', 'l', 0, 2.2, 3.0)
    c.porta('hall_fundo', 'cozinha', 'o', 0, 1.6, 2.6)
    c.porta('hall', 'jantar', 'o', 11.7, 1.4, 2.7)
    c.porta('hall', 'bib_canto', 'l', 11.7, 1.4, 2.7)
    c.porta('jantar', 'cozinha', 's', -19, 1.6, 2.6)
    c.abre('bib_fundo', 'charutos', 's', 19, 2.0, 2.9)
    c.porta('cozinha', 'despensa', 's', -11.5, 1.4, 2.5)
    c.porta('cozinha', 'esc_o0', 's', -16.6, 1.6, 2.6)
    c.porta('estar', 'armas', 'l', -12.5, 1.4, 2.6)
    c.porta('armas', 'charutos', 'n', 11.5, 1.4, 2.6)
    c.porta('charutos', 'torre0', 's', 16.6, 1.6, 2.6)
    for u in (-5, 5): c.porta('estar', 'terraco', 's', u, 2.0, 3.0)
    c.porta('charutos', 'soleira_l', 'l', 0, 2.0, 2.7)
    c.porta('cozinha', 'soleira_o', 'o', 0, 1.6, 2.6)

    c.porta('galeria', 'nonna', 'o', 0, 1.6, 2.6)
    c.abre('galeria', 'saleta', 'l', 0, 2.2, 2.9)
    for u in (-4.6, 4.6): c.porta('galeria', 'conselho', 's', u, 1.6, 2.6)
    c.porta('hospede_a', 'nonna', 's', -12.2, 1.3, 2.5)
    c.porta('hospede_b', 'nonna', 's', -19.2, 1.3, 2.5)
    c.porta('banheiro', 'nonna', 'n', -11.5, 1.3, 2.5)
    c.porta('nonna', 'esc_o1', 's', -16.6, 1.6, 2.6)
    c.porta('saleta', 'torre1', 's', 16.6, 1.6, 2.6)
    c.porta('hospede_c', 'saleta', 'n', 11.5, 1.3, 2.5)
    c.porta('conselho', 'saleta', 'l', -5.2, 1.4, 2.6)
    c.porta('saleta', 'mezanino', 'n', 17, 1.6, 2.6)
    c.porta('segredo', 'mezanino', 'l', 3.0, 1.2, 2.4)

    c.porta('hospede_b', 'varanda_o', 'o', 10.7, 1.4, 2.5)
    c.porta('mezanino_l', 'varanda_l', 'l', 10.7, 1.4, 2.5)
    c.porta('escritorio', 'antessala', 's', 0, 2.2, 2.8)
    c.porta('segredo_alto', 'escritorio', 'o', 11.8, 1.2, 2.4)
    for u in (-5.2, 5.2): c.porta('escritorio', 'sacada', 'n', u, 1.8, 2.9)
    c.porta('antessala', 'sotao', 'o', 0.4, 1.4, 2.5)
    c.porta('antessala', 'dormitorio', 'l', 0.4, 1.4, 2.5)
    c.porta('antessala', 'suite', 's', 0, 1.8, 2.7)
    c.porta('suite', 'closet', 'l', -11.5, 1.4, 2.5)
    c.porta('suite', 'banho_dom', 'o', -11.5, 1.4, 2.5)
    c.porta('sotao', 'esc_o2', 's', -16.6, 1.5, 2.45)
    c.porta('dormitorio', 'torre2', 's', 16.6, 1.5, 2.45)
    c.porta('torre3', 'telhado_l', 'o', -10.4, 1.4, 2.5)


def janelas(c):
    alta = dict(tipo='janela_arco', cor='WoodDark', cor_dentro='WoodDark')
    reta = dict(tipo='janela_reta', cor='WoodDark', cor_dentro='WoodDark')
    for u in (-4.6, 4.6): c.janela('hall', 'n', u, 1.8, 2.9, 0.9, **alta)
    for u in (-5.2, 0, 5.2): c.janela('hall', 'n', u, 1.8, 2.2, 5.6, **reta)
    for u in (-19.6, -15.75, -11.9):
        c.janela('jantar', 'n', u, 1.7, 2.7, 0.9, **alta)
    for u in (-20.6, -17.6): c.janela('hospede_b', 'n', u, 1.5, 2.1, 0.9, **reta)
    for u in (-13.9, -10.9): c.janela('hospede_a', 'n', u, 1.5, 2.1, 0.9, **reta)
    for u in (14.4, 18.0): c.janela('biblioteca', 'n', u, 1.9, 6.0, 1.0, **alta)
    c.janela('bib_canto', 'n', 10.8, 1.5, 2.7, 0.9, **alta)
    c.janela('mezanino_l', 'n', 21.35, 1.3, 2.1, 0.9, **reta)
    for s, l, us in (('jantar', 'o', (4.2, 10.6)), ('bib_leste', 'l', (7.4, 10.8)), ('cozinha', 'o', (-5.6,)), ('charutos', 'l', (-2.9,))):
        for u in us: c.janela(s, l, u, 1.7, 2.4, 1.0, **alta)
    for s, l, us in (('hospede_b', 'o', (5.4,)), ('mezanino_l', 'l', (7.4,)), ('nonna', 'o', (-5.6, -1.2)), ('saleta', 'l', (-5.6, -1.2))):
        for u in us: c.janela(s, l, u, 1.6, 2.0, 0.9, **reta)
    for s, h, t in (('despensa', 1.4, 1.8), ('banheiro', 1.3, 1.7), ('banho_dom', 1.3, 1.6)): c.janela(s, 's', -11.5, 1.5, h, t, **reta)
    for s, h, t in (('armas', 1.4, 1.8), ('hospede_c', 2.0, 0.9), ('closet', 1.3, 1.6)): c.janela(s, 's', 11.5, 1.5, h, t, **reta)
    for u in (-5.2, 5.2):
        c.janela('conselho', 's', u, 1.8, 2.2, 0.9, **reta)
        c.janela('suite', 's', u, 1.8, 2.0, 0.9, **reta)
    c.janela('escritorio', 'n', 0, 3.2, 2.8, 0.9, **alta)
    for u in (-19, -13.2): c.janela('sotao', 'n', u, 1.4, 1.6, 0.8, **reta)
    for u in (13.6, 19): c.janela('dormitorio_n', 'n', u, 1.4, 1.6, 0.8, **reta)
    for u in (-4, 2.4, 11): c.janela('sotao', 'o', u, 1.4, 1.3, 0.9, **reta)
    for u in (-2.6, 4, 9): c.janela('dormitorio', 'l', u, 1.4, 1.3, 0.9, **reta) if u < 1.7 else c.janela('dormitorio_n', 'l', u, 1.4, 1.3, 0.9, **reta)
    for i in range(3): c.janela('esc_o%d' % i, 's', -16.6, 1.5, 1.9, 1.0, **reta)
    for i in range(4): c.janela('torre%d' % i, 's', 16.6, 1.5, 1.9, 1.0, **reta)
    for i in range(3): c.janela('esc_o%d' % i, 'o', -9.8, 1.4, 1.9, 1.0, **reta)
    for i in range(4): c.janela('torre%d' % i, 'l', -9.8, 1.4, 1.9, 1.0, **reta)
    for u in (16.5, 20.5): c.janela('radio', 's', u, 2.2, 2.0, 0.95, **reta)
    for u in (-14.6, -10.4): c.janela('radio', 'l', u, 2.2, 2.0, 0.95, **reta)
    for u in (16.5, 20.5): c.janela('radio', 'n', u, 2.2, 1.5, 1.7, **reta)


def escadas(c):
    for x in (-7.3, 7.3): c.escada('hall', 'galeria', x, 9.8, 's', 2.4, material='pedra', guarda=None)
    c.escada('biblioteca', 'mezanino_l', 13.0, 6.1, 'l', 1.7, material='madeira')
    c.escada('segredo', 'segredo_alto', 10.8, 4.6, 'n', 1.6, material='madeira')
    for i in range(2): c.escada('esc_o%d' % i, 'esc_o%d' % (i + 1), -19.56, -11.1, 's', 1.8, 'U', 'madeira', 'd')
    alto = ('torre0', 'torre1', 'torre2', 'torre3', 'radio')
    for x, y in zip(alto, alto[1:]): c.escada(x, y, 19.56, -11.1, 's', 1.8, 'U', 'madeira', 'e')
    c.escada('fora', 'portico', 0, 23.0, 's', 8.0, guarda='pedra')
    c.escada('fora', 'terraco', 0, -23.0, 'n', 5.0, guarda='pedra')


def cobertura(o, c):
    c.telhado(-22.5, -9.6, -7.5, 12.5, 12.8, 6.6, 'z', 'ardosia_villa', 0.45, tesouras=3.4)
    c.telhado(9.6, 22.5, -7.5, 12.5, 12.8, 6.6, 'z', 'ardosia_villa', 0.45, tesouras=3.4)
    c.telhado(-8.6, 8.6, 5, 16.5, 14.9, 6.4, 'z', 'ardosia_villa', 0.5)

    def agulhas():
        with c.b.frame(c.x, c.y0, c.z, c.yaw):
            piramide(c.b, -23.1, -14.35, -17.1, -8.2, f, 5.2, 'ardosia_villa', 0.35, 0.0, 7, True)
            piramide(c.b, 14, 23, -17, -8, alturaTorre, 8.0, 'ardosia_villa', 0.6, 0.0, 9, True)
    c.telhados.append(agulhas)
    for q in ('telhado', 'telhado_l', 'telhado_o'): c.parapeito(c.salas[q], 1.0, 0.3, cor='CastleStoneLight')
    y = lambda q, *l: c.guardas.append(('pedra', [[Vector((x, q, z)) for x, z in l]]))
    y(e, (-8.8, 17.1), (-8.8, 21.1), (8.8, 21.1), (8.8, 17.1))
    for s in (-1, 1):
        y(a, (s * 8.4, 17.1), (s * 8.4, 20.8), (s * 4.3, 20.8))
        y(a, (s * 8.4, -17.1), (s * 8.4, -20.8), (s * 2.8, -20.8))
    for s in (-1, 1): c.guardas.append(('madeira', [[Vector((s * 23.1, d, 9.0)), Vector((s * 24.6, d, 9.0)), Vector((s * 24.6, d, 12.4)), Vector((s * 23.1, d, 12.4))]]))
    c.guardas.append(('madeira', [[Vector((12.5, d, 5.12)), Vector((20.28, d, 5.12))]]))
    c.guardas.append(('madeira', [[Vector((20.28, d, 7.05)), Vector((20.28, d, 12.4))]]))

    def neve():
        b = bloco('villa_neve')
        for s in (-1, 1):
            frontao(b, s * 16.05, 12.95, 13.0, 6.5, 6.1, False)
            for z in (-3.0, 2.2, 10.8) if s < 0 else (-1.0, 4.4, 9.8): lucarna(b, s * 21.7, 14.35, z, 90 * s, 6.6 / 6.95)
            for i in range(12):
                z = -7.0 + i * 1.8
                b.k.tijolo(*sorted((s * 23.0, s * 23.4))[:1], 12.05, z - 0.08, sorted((s * 23.0, s * 23.4))[1], 12.38, z + 0.08, 'WoodDark')
        frontao(b, 0, 15.05, 17.0, 8.6, 5.9, True)
        cimalhas(c)
        for s in (-1, 1):
            calhas(b, s, 23.5, 12.28, -7.9, 13.3, ((12.75, 0.0), (-7.75, 0.0)))
        pingentes(b, (-8.9, 21.3), (8.9, 21.3), 9.6, 18, 4)
        neveBorda(b, (-8.7, 21.1), (8.7, 21.1), e + 1.02, 0.3, 0.13, 2)
        w = bloco('verde_neve_pe')
        for i, (q, r) in enumerate((((-22.8, -17.35), (-12.9, -17.35)), ((16.0, -17.35), (22.8, -17.35)), ((-23.4, -16.6), (-23.4, -13.1)), ((-23.4, -10.9), (-23.4, -1.9)), ((-23.4, 1.7), (-23.4, 6.3)), ((-23.4, 8.5), (-23.4, 12.5)), ((23.4, -16.6), (23.4, -7.0)), ((23.4, -4.8), (23.4, -1.9)), ((23.4, 1.9), (23.4, 12.5)), ((-22.8, 13.35), (-9.8, 13.35)), ((9.8, 13.35), (22.8, 13.35)))): neveBorda(w, q, r, -0.06, 1.3, 0.5, i + 3)
        v = bloco('verde_hera')
        for x, z, yaw, larg, alto, k in ((-20.6, -17.02, 180, 3.4, 9.5, 1), (20.6, -17.02, 180, 3.2, 12.0, 2), (-23.02, -12.6, -90, 4.0, 8.0, 3), (23.02, -13.4, 90, 3.6, 10.5, 4), (-9.12, 14.9, -90, 2.4, 7.0, 5), (9.12, 14.9, 90, 2.4, 8.0, 6)): heraSeca(v, x, 0, z, yaw, larg, alto, k)
        for s in (-1, 1):
            corrimao_nobre(bloco('casa_hall'), [(s * 6.16, 1.39, 9.8), (s * 6.16, 5.91, 2.62)], vao=0.36)
            for z in (9.3, 12.1):
                ripaLado(b.k, s, (23.0, 4.6), (24.3, 5.5), z, 0.16)
        corrimao_nobre(bloco('casa_hall'), [(-6.0, 5.9, 2.52), (6.0, 5.9, 2.52)], vao=0.36, pilares=False)
        for x in (-8.2, -5.1, 5.1, 8.2): coluna(bloco('villa_colunas'), x, 20.4, a, 9.05)
        for x in (-8.2, 8.2): coluna(bloco('villa_colunas'), x, 17.6, a, 9.05)
        for x in (-5.4, -2.0, 2.0, 5.4): coluna(bloco('casa_hall'), x, 2.3, a, 5.4, 0.24, 'Marble', 12)
    o.depois.append(neve)
    for q in ((13.44, 23.56, -17.56, -16.9), (13.44, 23.56, -8.1, -7.44), (13.44, 14.1, -16.9, -8.1), (22.9, 23.56, -16.9, -8.1)): c.solido(*q, 22.46, 22.67, 'WoodDark', fora=True)
    c.solido(-9, 9, 19.9, 21.2, 9.05, 9.6, 'CastleStoneLight', fora=True)
    for x in (-8.5, 8.5): c.solido(x - 0.5, x + 0.5, 17, 19.9, 9.05, 9.6, 'CastleStoneLight', fora=True)


def lareiras(s):
    s['estar'].lareira('s', 0, 17.6, 'lareira_nobre')
    s['conselho'].lareira('s', 0, 17.6, 'lareira_nobre', False)
    s['suite'].lareira('s', 0, 17.6, 'lareira_nobre', False)
    s['jantar'].lareira('o', 7.4, 19.6, 'lareira_nobre')
    s['charutos'].lareira('l', -5.9, 19.6, 'lareira_nobre')


def casa():
    o = Obra('mansao_casa', 'TUNDRA/', 'Villa Bellacorte')
    c = o.corpo('casa', 0, 0, fora=[(5.4, 'villa'), (None, 'villa_reboco')], te=0.5, cor_soco='CastleStoneDark')
    salas(c)
    vaos(c)
    janelas(c)
    escadas(c)
    for q in ((-22.5, -9, -16.5, 12.5), (9, 22.5, -16.5, 12.5), (-8.6, 8.6, -16.5, 16.5)):
        c.soco(*q, -1.4, 1.05)
        c.friso(*q, 5.75, 0.34, 0.16)
        c.friso(*q, 10.05, 0.34, 0.16)
    for y in (14.0, 18.15, 22.45): c.friso(14.5, 22.5, -16.5, -8.5, y, 0.3, 0.14)
    cobertura(o, c)
    lareiras(c.salas)
    c.solido(-0.85, 0.85, -17.65, -17.0, a, 4.1, 'CastleStone')
    tapete_escada(c, 1.6, quais=('hall',))
    if 'nu' not in args():
        from LUGAR_tundra_mansao_moveis import mobilia
        mobilia(o, c)
    neva(o, grossura=0.42, degelo=0.0, menos=[(-2.0, 22.2, 2.3), (2.0, 22.2, 2.3), (-1.0, -22.2, 1.9), (1.0, -22.2, 1.9), (-22.0, -7.8, 0.7)])
    for s in (-1, 1): o.excecao('FACE QUE FALTA', s * 21.2, 3.6, -14.2, 4.5, 'vao fechado embaixo da escada de servico: a trava poe o olho dentro dele, ninguem entra')
    o.vistas += [('chegada', (9, 1.8, 46), (0, 9, 0), 40), ('alto', (46, 26, 58), (0, 8, 0), 50), ('fundos', (-34, 14, -48), (0, 8, 0), 45), ('lado', (52, 6, 10), (0, 9, 0), 40)]
    o.termina()


if __name__ == '__main__' and 'mansao_casa' in args(): casa()
