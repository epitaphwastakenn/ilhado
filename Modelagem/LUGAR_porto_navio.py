from OFICINA_navio import *
from LUGAR_navio_pecas import *
from LUGAR_navio_dentro import interior
from OFICINA_mapas import mar, portao, sitio

nome_navio = 'DONA MARESIA'
beira = lambda x: 13.1 + 0.1763 * x


def aberturas(c):
    c.vazio(-22.4, -17.6, 8.4, 9.1, 0.1, 4.3, c.salas['rasgo'])
    c.vazio(-11, -4, -4, 4, 5.7, 6.5, c.salas['porao'])


def conveses(o, c):
    s = {}
    fundo = dict(fundo=2.5)
    porao = dict(piso='porao_piso', parede='nau_porao', teto='SteelGrayDark')
    maq = dict(piso='chapa_piso', parede='nau_maquinas', teto='SteelGrayDark')

    def sala(nome, *medidas, **op):
        s[nome] = c.sala(nome, *medidas, **op)
        return s[nome]
    sala('porao', -23.5, -1, -8.5, 8.5, -1.5, 7.4, **fundo, **porao)
    sala('maquinas', -0.6, 13.4, -8.5, 8.5, -1.5, 7.4, **fundo, **maq)
    sala('oficina', 13.8, 23.6, -8.5, 8.5, -1.5, 3.5, piso='chapa_piso', parede='nau_menta', teto='Airliner', **fundo)
    sala('despensa', 24, 32.5, -6, 8.5, -1.5, 3.5, piso='chapa_piso', parede='nau_branca', teto='Airliner', **fundo)
    c.solido(23.6, 33, -9, -6.4, -4, 6.4, None, fora=True)
    for nome, x0, x1, z0, z1 in (('gal_s', -23.5, -3.2, -8.5, -6.4), ('gal_l', -3.2, -1, -8.5, 8.5), ('gal_n', -14, -3.2, 6.4, 8.5)): galeria(c, sala, 'porao', nome, x0, x1, z0, z1, porao)
    for nome, x0, x1, z0, z1 in (('maq_l', 8.6, 13.4, -8.5, 8.5), ('maq_n', 1.4, 8.6, 6.4, 8.5), ('maq_o', -0.6, 1.4, -8.5, 8.5)): galeria(c, sala, 'maquinas', nome, x0, x1, z0, z1, maq)
    c.solido(-22.7, -17.4, 5.2, 8.5, -1.5, 0.1, 'SteelGrayDark')
    c.solido(-17.4, -15.4, 6.65, 8.5, -1.5, -0.34, 'SteelGrayDark')
    c.solido(5.0, 8, -4.6, 0.9, 6.4, 6.8, 'WoodDark')
    sala('rasgo', -22.7, -17.4, 5.2, 8.5, 0.1, 3, ceu=True, interno=True, **porao)
    s['rasgo'].bloco = s['porao'].bloco
    cab = dict(h=3.4, piso='linoleo_claro', teto='Airliner')
    sala('corredor', 13.8, 27.2, -1.2, 1.2, 2.5, 3.4, piso='linoleo_verde', parede='nau_creme', teto='Airliner')
    for i, (x0, x1) in enumerate(((13.8, 18.0), (18.4, 22.8), (23.2, 27.2))):
        sala('cab_n%d' % i, x0, x1, 1.6, 8.5, 2.5, parede=('nau_creme', 'nau_celeste', 'nau_menta')[i], **cab)
        sala('cab_s%d' % i, x0, x1, -8.5, -1.6, 2.5, parede=('nau_celeste', 'nau_menta', 'nau_creme')[i], **cab)
    sala('hall_b1', 27.6, 32.5, -6, 8.5, 2.5, 3.4, piso='linoleo_claro', parede='nau_creme', teto='Airliner')
    alto = dict(h=4.4, cobre=0.4, teto='Airliner')
    sala('salao', -0.6, 8, -6, 6, 6.4, piso='parquete', parede='nau_salao', **alto)
    sala('hall', 8.4, 13.4, -6, 6, 6.4, piso='linoleo_verde', parede='nau_creme', **alto)
    sala('refeitorio', 13.8, 21.6, -6, 6, 6.4, piso='linoleo_azul', parede='nau_celeste', **alto)
    sala('cozinha', 22, 27.2, -6, 6, 6.4, 2.85, cobre=1.95, piso='azulejo_piso', parede='azulejo', teto='Airliner')
    sala('hall_b2', 27.6, 32.5, -6, 6, 6.4, piso='linoleo_claro', parede='nau_creme', **alto)
    tres = dict(h=3.2, cobre=0.4, teto='Airliner')
    sala('corredor3', -0.6, 8, -1.2, 1.2, 11.2, piso='linoleo_verde', parede='nau_creme', **tres)
    sala('capitao', -0.6, 8, 1.6, 6, 11.2, piso='parquete', parede='nau_lambri', **tres)
    sala('radio', -0.6, 3.4, -6, -1.6, 11.2, piso='linoleo_azul', parede='nau_celeste', **tres)
    sala('luxo', 3.8, 8, -6, -1.6, 11.2, piso='carpete', parede='nau_lambri', **tres)
    sala('hall3', 8.4, 13.4, -6, 6, 11.2, piso='linoleo_verde', parede='nau_creme', **tres)
    sala('enfermaria', 13.8, 20, -6, 6, 11.2, piso='linoleo_claro', parede='nau_branca', **tres)
    sala('ponte', -0.6, 8, -6, 6, 14.8, piso='parquete', parede='nau_lambri', **tres)
    sala('hall4', 8.4, 13.4, -6, 6, 14.8, piso='parquete', parede='nau_lambri', **tres)
    ceu = dict(ceu=True, piso='conves')
    sala('conves_proa', -24, -1.1, -9, 9, 6.4, **ceu)
    sala('conves_bico', -29, -24, -8.2, 8.2, 6.4, **ceu)
    sala('bordo_n', -1.1, 33, 6.5, 9, 6.4, **ceu)
    sala('bordo_s', -1.1, 33, -9, -6.5, 6.4, **ceu)
    sala('popa', 33, 38.5, -6.3, 6.3, 6.4, **ceu)
    sala('paiol', -34, -29.5, -5.2, 5.2, 6.4, 2.6, cobre=0.4, piso='conves', parede='nau_branca', teto='Airliner')
    sala('castelo', -32, -29, -6.5, 6.5, 9.4, **ceu)
    sala('castelo_b', -34.5, -32, -5.7, 5.7, 9.4, **ceu)
    fino = dict(ceu, laje=0.3)
    sala('frente3', -3.4, -1.1, -9, 9, 11.2, **fino)
    sala('barcos_n', -1.1, 20.5, 6.5, 9, 11.2, **fino)
    sala('barcos_s', -1.1, 20.5, -9, -6.5, 11.2, **fino)
    sala('lido', 20.5, 33, -9, 9, 11.2, **fino)
    sala('piscina', 22.6, 26.6, -4, 4, 9.75, 1.45, ceu=True, piso='azulejo_piso', parede='azulejo', interno=True)
    sala('teto_e', 13.9, 20.5, -6.5, 6.5, 14.8, **ceu)
    sala('asa_n', 0, 6, 6.5, 9, 14.8, **fino)
    sala('asa_s', 0, 6, -9, -6.5, 14.8, **fino)
    return s


def galeria(c, sala, dono, nome, x0, x1, z0, z1, cores):
    c.solido(x0, x1, z0, z1, 2.24, 2.5, 'SteelGrayDark')
    sala(nome, x0, x1, z0, z1, 2.5, 3.4, ceu=True, interno=True, **dict(cores, piso='grade')).bloco = '%s_%s' % (c.nome, dono)


def escadas(c):
    ferro = dict(material='ferro', guarda='ferro')
    c.escada('porao', 'rasgo', -20.1, 2.8, 'n', 3.0, **ferro)
    c.escada('rasgo', 'gal_n', -17.6, 7.55, 'l', 1.7, **ferro)
    c.escada('porao', 'gal_l', -9.5, -5.3, 'l', 1.7, **ferro)
    c.escada('gal_s', 'conves_proa', -22.4, -6.4, 'n', 1.7, **ferro)
    c.escada('maquinas', 'maq_l', 2.3, -7.6, 'l', 1.7, **ferro)
    for de, para, mat in (('maq_l', 'hall', 'ferro'), ('hall', 'hall3', 'madeira'), ('hall3', 'hall4', 'madeira')): c.escada(de, para, 12.6, -0.7, 's', 1.6, 'U', mat, 'd', 'ferro' if mat == 'ferro' else 'madeira', degraus=26)
    for de, para in (('despensa', 'hall_b1'), ('hall_b1', 'hall_b2'), ('hall_b2', 'lido')): c.escada(de, para, 31.7, -0.8, 's', 1.6, 'U', 'ferro', 'd', 'ferro', degraus=26)
    for z in (-5.2, 5.2): c.escada('conves_bico', 'castelo', -24.5, z, 'o', 1.5, material='ferro', guarda='navio')
    c.escada('lido', 'teto_e', 25.9, 5.6, 'o', 1.6, material='ferro', guarda='navio')
    c.escada('piscina', 'lido', 23.45, -1.9, 's', 1.6, material='concreto', guarda=None)


def portas(c):
    estanque = dict(folha='ferro', cor='SteelGrayLight', cor_dentro='SteelGrayDark')
    livre = dict(tipo='vao')
    c.abre('porao', 'maquinas', 'l', 3.4, 2.2, 2.6, **livre)
    c.abre('gal_l', 'maq_o', 'l', 0.0, 1.8, 2.5, **livre)
    c.abre('maquinas', 'oficina', 'l', 4.6, 2.2, 2.6, **livre)
    c.abre('oficina', 'despensa', 'l', 5.0, 2.2, 2.6, **livre)
    c.porta('maq_l', 'corredor', 'l', 0.0, 1.4, 2.5, **estanque)
    c.abre('corredor', 'hall_b1', 'l', 0.0, 2.0, 2.6, **livre)
    for i, u in enumerate((15.9, 20.6, 25.2)):
        for l, n in (('n', 'cab_n%d'), ('s', 'cab_s%d')): c.porta('corredor', n % i, l, u, 1.3, 2.5, cor='SteelGrayLight', cor_dentro='SteelGrayLight', folha='ferro' if (i, l) not in ((1, 'n'), (2, 's')) else False)
    c.abre('cab_n1', 'cab_n2', 'l', 6.8, 1.4, 2.5, tipo='vao')
    c.abre('cab_s0', 'cab_s1', 'l', -6.8, 1.4, 2.5, tipo='vao')
    for l in 'ns': c.abre('oficina', 'fora', l, 18.7, 2.6, 2.7, tipo='vao')
    c.porta('salao', 'hall', 'l', 2.6, 2.2, 2.6, cor='WoodDark', cor_dentro='WoodDark')
    for l, u in (('n', 6.6), ('s', 6.6)): c.porta('salao', 'fora', l, u, 1.8, 2.6, cor='WoodDark', cor_dentro='WoodDark')
    c.porta('hall', 'fora', 'n', 10.9, 2.0, 2.6, **estanque)
    c.porta('hall', 'fora', 's', 9.08, 1.2, 2.5, **estanque)
    c.abre('hall', 'refeitorio', 'l', 3.0, 2.4, 2.8, **livre)
    c.abre('refeitorio', 'cozinha', 'l', -3.4, 1.6, 2.5, **livre)
    c.abre('refeitorio', 'cozinha', 'l', 3.4, 1.6, 2.5, **livre)
    for l in 'ns': c.porta('refeitorio', 'fora', l, 15.0, 1.4, 2.5, **estanque)
    c.porta('cozinha', 'hall_b2', 'l', 3.0, 1.4, 2.5, **estanque)
    c.porta('hall_b2', 'fora', 'l', 3.0, 2.0, 2.6, **estanque)
    c.porta('hall_b2', 'fora', 'n', 29.2, 1.4, 2.5, **estanque)
    c.porta('corredor3', 'fora', 'o', 0.0, 1.4, 2.5, **estanque)
    c.abre('hall3', 'corredor3', 'o', 0.0, 1.8, 2.5, **livre)
    c.porta('corredor3', 'capitao', 'n', 5.6, 1.4, 2.5, cor='SteelGrayLight', cor_dentro='SteelGrayLight', folha='ferro')
    c.porta('corredor3', 'radio', 's', 1.4, 1.3, 2.5, cor='SteelGrayLight', cor_dentro='SteelGrayLight', folha='ferro')
    c.porta('corredor3', 'luxo', 's', 5.9, 1.3, 2.5, cor='SteelGrayLight', cor_dentro='SteelGrayLight', folha='ferro')
    c.porta('capitao', 'fora', 'n', 6.6, 1.3, 2.5, **estanque)
    c.porta('hall3', 'fora', 'n', 10.9, 1.4, 2.5, **estanque)
    c.porta('hall3', 'fora', 's', 9.08, 1.2, 2.5, **estanque)
    c.abre('hall3', 'enfermaria', 'l', 3.0, 2.0, 2.6, **livre)
    c.porta('enfermaria', 'fora', 'l', 1.8, 2.0, 2.6, **estanque)
    c.abre('ponte', 'hall4', 'l', 3.2, 2.2, 2.6, **livre)
    for l in 'ns': c.porta('ponte', 'fora', l, 4.6, 1.4, 2.5, **estanque)
    c.porta('hall4', 'fora', 'l', 4.8, 1.4, 2.5, **estanque)
    for z in (-2.3, 2.3): c.porta('paiol', 'fora', 'l', z, 1.4, 2.5, **estanque)


def janelas(c):
    vigia_ = dict(tipo='janela_vigia', cor='SteelGrayLight')
    for i, us in enumerate(((14.9, 16.9), (19.4, 21.8), (24.2, 26.2))):
        for u in us:
            c.janela('cab_n%d' % i, 'n', u, 0.8, 0.8, 1.35, **vigia_)
            c.janela('cab_s%d' % i, 's', u, 0.8, 0.8, 1.35, **vigia_)
    for u in (28.8, 31.2): c.janela('hall_b1', 'n', u, 0.8, 0.8, 1.35, **vigia_)
    for u in (1, 4, 7, 10, 12.4):
        c.janela('maquinas', 'n', u, 0.8, 0.8, 5.35, **vigia_)
        c.janela('maquinas', 's', u, 0.8, 0.8, 5.35, **vigia_)
    for u in (-20.6, -17.4, -14.2, -11, -7.8, -4.6):
        if u > -16: c.janela('porao', 'n', u, 0.8, 0.8, 5.35, **vigia_)
        c.janela('porao', 's', u, 0.8, 0.8, 5.35, **vigia_)
    clara = dict(tipo='janela_navio', cor='SteelGrayLight', cor_dentro='SteelGrayLight', larg=0.1)
    for u in (-4.2, -1.4, 1.4, 4.2): c.janela('salao', 'o', u, 2.0, 2.2, 0.9, **clara)
    for l in 'ns':
        for u in (0.9, 3.7): c.janela('salao', l, u, 2.0, 2.2, 0.9, **clara)
        for u in (17.4, 20.1): c.janela('refeitorio', l, u, 2.0, 1.9, 1.1, **clara)
        for u in (23.6, 25.8): c.janela('cozinha', l, u, 1.4, 1.1, 1.35, **clara)
        for u in (15.4, 18.2): c.janela('enfermaria', l, u, 1.7, 1.3, 1.1, **clara)
        for u, w in ((0.92, 2.76), (3.12, 1.3)): c.janela('ponte', l, u, w, 1.7, 1.05, **clara)
        c.janela('ponte', l, 6.72, 2.3, 1.7, 1.05, **clara)
    c.janela('hall', 'n', 9.2, 0.8, 0.8, 1.35, **vigia_)
    c.janela('hall3', 'n', 9.2, 0.8, 0.8, 1.35, **vigia_)
    c.janela('hall4', 'n', 10.9, 2.0, 1.4, 1.1, **clara)
    for u in (0.9, 3.6): c.janela('capitao', 'n', u, 1.7, 1.4, 1.0, **clara)
    c.janela('capitao', 'o', 3.8, 2.2, 1.4, 1.0, **clara)
    c.janela('radio', 'o', -3.8, 1.7, 1.4, 1.0, **clara)
    c.janela('radio', 's', 1.4, 1.7, 1.4, 1.0, **clara)
    c.janela('luxo', 's', 5.9, 2.0, 1.4, 1.0, **clara)
    c.janela('enfermaria', 'l', -3.4, 1.7, 1.3, 1.1, **clara)
    for u in (-4.44, -1.48, 1.48, 4.44): c.janela('ponte', 'o', u, 2.76, 1.7, 1.05, **clara)


def guardas_fora(c):
    c.parapeito(c.salas['conves_proa'], 1.1, 0.2, cor='Airliner', lados='ns')
    c.parapeito(c.salas['bordo_n'], 1.1, 0.2, cor='Airliner', lados='n', abre=[('n', 2.0, 3.0), ('n', 21.3, 2.5)])
    c.parapeito(c.salas['bordo_s'], 1.1, 0.2, cor='Airliner', lados='s')
    for n, l in (('asa_n', 'nlo'), ('asa_s', 'slo')): c.parapeito(c.salas[n], 1.1, 0.12, cor='Airliner', lados=l)
    g = lambda *l: c.guardas.append(('navio', [[Vector((x, y, z)) for x, y, z in l]]))
    y = 11.2
    g((-3.3, y, 0), (-3.3, y, 8.9), (32.9, y, 8.9), (32.9, y, -8.9), (-3.3, y, -8.9), (-3.3, y, 0.01))
    y = 14.8
    g((14.0, y, 6.4), (20.4, y, 6.4))
    g((14.0, y, -6.4), (20.4, y, -6.4), (20.4, y, 4.7))
    y = 9.4
    g((-29.1, y, -7.9), (-29.1, y, -6.05))
    g((-29.1, y, -4.35), (-29.1, y, 4.35))
    g((-29.1, y, 6.05), (-29.1, y, 7.9))
    for x0, x1, z0, z1 in ((-11, -4, -4, 4),):
        for q in ((x0 - 0.22, x1 + 0.22, z0 - 0.22, z0), (x0 - 0.22, x1 + 0.22, z1, z1 + 0.22), (x0 - 0.22, x0, z0, z1), (x1, x1 + 0.22, z0, z1)): c.solido(*q, 6.4, 7.35, 'AquaDeep')
    c.solido(-20, -13.9, -3.6, 3.6, 6.4, 7.35, 'AquaDeep')
    f = lambda *l: c.guardas.append(('ferro', [[Vector((x, 2.5, z)) for x, z in l]]))
    f((-13.9, 6.5), (-3.1, 6.5), (-3.1, -4.35))
    f((-21.45, -6.5), (-3.2, -6.5))
    c.guardas.append(('ferro', [[Vector((x, 0.1, z)) for x, z in q] for q in (((-17.5, 6.6), (-17.5, 5.3), (-18.5, 5.3)), ((-21.7, 5.3), (-22.6, 5.3)))]))
    f((8.7, -6.7), (8.7, 6.5), (1.3, 6.5), (1.3, -8.4))


def chamine(o):
    t = o.torre('chamine', 17.2, 0, 0, 14.8, fora=[(1.4, 'casco_branco'), (4.0, 'casco_azul'), (None, 'casco_branco')], te=0.3, n=12, moderno=True)
    t.disco('fuste', 3.0, 0.02, 4.88, fundo=0.2, piso='chapa_piso', parede='nau_maquinas', teto='SteelGrayDark')
    t.salas['fuste'].luz(0, 3.0, 2.0, 'NadirRed', 7, 0.9)
    m = t.disco('mirante', 3.0, 5.4, ceu=True, piso='chapa_piso')
    t.parapeito(m, 1.1, 0.14, cor='Soot')
    t.porta('fuste', 'fora', 0, w=1.22, h=2.45, folha='ferro', cor='SteelGrayLight', cor_dentro='SteelGrayDark')
    t.curva('fuste', 'mirante', 50, 1, 1.25, 'ferro', 'ferro')
    return t


def acessos(o):
    p = o.corpo('prancha', 0, beira(0) + 0.4, -10, 0.1, fora='concreto', te=0.4, alto=True)
    chega = p.sala('patamar', 0.4, 3.6, 0.6, 3.4, 6.3, ceu=True, laje=0.3, piso='grade')
    p.escada('fora', 'patamar', 13.5, 2.0, 'o', 2.2, material='ferro', guarda='amarelo', solta=True)
    for i in range(2): p.solido(12.3 - i * 1.3, 13.4 - i * 1.3, 1.0, 3.0, -0.1, 0.12 + i * 0.8, 'ConcreteDark')
    p.solido(9.1, 10.8, 1.0, 3.0, -0.1, 1.05, 'ConcreteDark')
    for x in (6.0, 9.4):
        for z in (0.95, 2.95): p.solido(x, x + 0.16, z, z + 0.16, 0, (13.5 - x) * 0.617 - 0.2, 'MechaYellow')
    for x in (0.5, 3.3):
        for z in (0.7, 3.1): p.solido(x, x + 0.2, z, z + 0.2, 0, 6.0, 'MechaYellow')
    l = lambda *q: p.guardas.append(('amarelo', [[Vector((x, 6.3, z)) for x, z in q]]))
    l((0.5, 0.6), (0.5, 3.3), (3.6, 3.3))
    c = o.corpo('pilha', 25.0, beira(25.0) + 0.3, -10, 0.1, fora='chapa', te=0.3, alto=True)
    c.sala('topo1', 1.45, 7.6, 0.4, 2.9, 2.74, ceu=True, laje=0.14, piso='grade')
    c.sala('topo2', -2.2, 1.45, 0.4, 2.9, 5.36, ceu=True, laje=0.14, piso='grade')
    c.sala('topo3', -4.7, -2.2, 0.4, 2.9, 6.42, ceu=True, laje=1.1, piso='grade')
    c.escada('fora', 'topo1', 11.8, 1.65, 'o', 1.8, material='ferro', guarda='amarelo')
    c.escada('topo1', 'topo2', 5.35, 1.65, 'o', 1.6, material='ferro', guarda='amarelo')
    c.escada('topo2', 'topo3', -0.7, 1.65, 'o', 1.6, material='ferro', guarda=None)
    for lado in (-1, 1):
        d = o.corpo('doca_n' if lado > 0 else 'doca_s', 18.7, lado * 10.35, 0, 0, fora='chapa', te=0.3, alto=True)
        d.solido(-2.6, 2.6, -1.35, 1.35, -2.6, -1.5, 'MetalPlateDark')
        for x in (-5.1, -2.2, 1.8, 4.7):
            for z in (-1.15, 0.75): d.solido(x, x + 0.4, z, z + 0.4, -9.4, -2.6 if abs(x) < 2.5 else -3.6, 'SteelGrayDark')
        for i in range(1, 11):
            for s in (-1, 1): d.solido(*sorted((s * (2.6 + (i - 1) * 0.3), s * (2.6 + i * 0.3))), -1.35, 1.35, -3.9, -1.5 - i * 0.19, 'MetalPlateDark' if i % 2 else 'SteelGrayDark')


def navio():
    o = Obra('navio', 'ILHA/', nome_navio.title())
    o.agua = -2.2
    o.chao = lambda x, z: 0.1 if z > beira(x) else -9.2
    c = o.corpo('navio', 0, 0, 0, fora=[(0.35, 'casco_vermelho'), (4.9, 'casco_azul'), (None, 'casco_branco')], te=0.5, moderno=True, desde=-3.0)
    s = conveses(o, c)
    aberturas(c)
    escadas(c)
    portas(c)
    janelas(c)
    guardas_fora(c)
    chamine(o)
    acessos(o)
    h = Casco()
    h.rugas = [((-28.5, 2.4, 8.2), 5.6, 0.42)]
    h.amassos = [((-26.8, 1.2, 8.8), 3.6, (0.3, 0, -1.5)), ((-30.0, 3.4, 8.0), 3.4, (0.5, 0, -1.4)), ((-32.8, 0.8, 6.4), 2.8, (0.4, 0, -1.0)), ((-41, 7.5, 0.4), 3.0, (0.9, 0, -0.5))]
    o.depois.append(lambda: exterior(o, c, h))
    carga_no_cais(o)
    o.depois.append(lambda: reveste_salas(o, c))
    if '-oco' not in args(): interior(o, s)
    else:
        for q in s.values():
            if not q.ceu: q.op['escuro'] = True
    for nome, d in (('60', 60), ('150', 150), ('300', 300)):
        for lado, a in (('cais', 28), ('mar', 205), ('proa', -62)):
            v = Vector((math.sin(math.radians(a)), 0, math.cos(math.radians(a)))) * d
            o.vistas.append(('longe_%s_%s' % (nome, lado), (v.x, 1.8 if lado == 'cais' else 1.0, v.z), (0, 6.5, 0), 20 if d == 60 else 42 if d == 150 else 80))
    o.vistas += [('chegada', (-6, 1.8, 24), (-20, 4, 6), 18), ('rasgo', (-17, 1.8, 17), (-20, 2, 7), 20), ('conves', (-27, 11.2, 2), (0, 10, 0), 18), ('do_mirante', (17.2, 22, -2), (-30, 8, 0), 18), ('popa', (46, 9, -14), (30, 8, 0), 20), ('piscina', (31, 13, -7), (22, 10.5, 1), 18)]
    o.termina()


def prova():
    o = Obra('navio_prova', 'ILHA/', 'Cais de prova')
    o.agua = -2.2
    o.chao = lambda x, z: 0.0 if z > -43 else -9.2
    cais = o.corpo('cais', 0, 0, 0, fora='concreto', te=0.5, alto=True)
    cais.solido(-92, 92, -52, -28, -9.4, 0.1, 'Concrete', fora=True)
    for i in range(1, 20): cais.solido(60 + i * 0.34, 60.34 + i * 0.34, -54.4, -52, -9.4, 0.1 - i * 0.19, 'ConcreteDark', fora=True)
    cais.solido(56, 60.34, -54.4, -52, -9.4, 0.1, 'Concrete', fora=True)
    o.peca('navio', -46, -64.9, 10, y=0.0)
    o.calcada([(0, 44), (0, 24), (0, -20)], 5)
    sitio(o, 'nivelado', 115, 24)
    mar(o, 43, 208, 7, -2.2, 180)
    portao(o, 0, 110, 0, 8)
    o.termina()


if __name__ == '__main__':
    for nome in args() or ['navio']:
        if nome in ('navio', 'prova'): globals()[nome]()
