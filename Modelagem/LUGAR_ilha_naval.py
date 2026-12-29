from LUGAR_ilha_naval_kit import *
from LUGAR_ilha_naval_sub import submarino
from OFICINA_chao import Chao
from OFICINA_acervo_mecanica import amarra_barco

agua_, fundo_, baixo, chao_, teto_ = -4.2, -8.8, -3.2, 0.1, 8.0
canal, passo_ = 5.5, 0.19


def desce(c, sala, x0, x1, z0, z1, rumo, y=baixo, n=12):
    eixo, sinal = lados_ret[rumo]
    c.vazios.append(((x0, x1, z0, z1, -7.2, y + 0.01), -sala.id))
    comp = (z1 - z0 if eixo else x1 - x0) / n
    for i in range(n):
        a = i * comp if sinal > 0 else (n - 1 - i) * comp
        q = (x0, x1, z0 + a, z0 + a + comp) if eixo else (x0 + a, x0 + a + comp, z0, z1)
        c.solido(*q, -7.3, y - (i + 1) * passo_, 'ConcreteDark' if y - (i + 1) * passo_ < agua_ + 0.3 else 'Concrete')


def terreo(c):
    ch = dict(ceu=True, sob=True, piso='nav_piso', laje=0.5)
    c.sala('patio', -29, 46, -20.2, 37, chao_, **ch)
    c.sala('cais_o', -64, -17.2, -28, -20.2, chao_, **dict(ch, laje=8.9))
    c.sala('cais_l', 17.2, 47.6, -28, -20.2, chao_, **dict(ch, laje=8.9))
    c.sala('cais_l2', 56.4, 64, -28, -20.2, chao_, **dict(ch, laje=8.9))
    b = c.sala('cais_baixo', -54, -26, -36, -28, baixo, **dict(ch, laje=5.6))
    c.escada('cais_baixo', 'cais_o', -30.4, -33.1, 'n', 2.0, material='concreto', guarda='amarelo')
    desce(c, b, -46, -41.9, -36, -34, 'o')
    desce(c, b, -30.1, -26, -36, -34.2, 'l')
    e = c.sala('cais_leste', 22, 40, -36, -28, baixo, **dict(ch, laje=5.6))
    c.escada('cais_leste', 'cais_l', 24.4, -33.1, 'n', 2.0, material='concreto', guarda='amarelo')
    desce(c, e, 35.9, 40, -36, -34, 'l')
    desce(c, e, 27.6, 31.7, -36, -34, 'o')
    for nome, x0, x1, z0, z1, f0, f1 in (('cais_proa_o', -21.6, -17, -69.4, -57, -21.6, -19.6), ('cais_proa_l', 17, 21.6, -60, -47.6, 19.6, 21.6)):
        p = c.sala(nome, x0, x1, z0, z1, baixo, **dict(ch, laje=5.6))
        desce(c, p, f0, f1, z0, z0 + 4.1, 's')
    c.parapeito(c.salas['cais_o'], 0.9, 0.35, cor='ConcreteDark', lados='so')
    c.parapeito(c.salas['cais_l'], 0.9, 0.35, cor='ConcreteDark', lados='sl')
    c.parapeito(c.salas['cais_l2'], 0.9, 0.35, cor='ConcreteDark', lados='slo')


def doca(c):
    c.solido(-17, 17, -74.6, -20.2, fundo_, teto_, fora=True)
    for u in (-13, 13): c.solido(u - 2.0, u + 2.0, -75.4, -74, fundo_, teto_ + 1.2, fora=True)
    c.solido(-17.4, 17.4, -75.0, -20.0, 6.6, 7.2, 'ConcreteDark', fora=True)
    d = c.sala('doca', -14, 14, -72.8, -21.9, baixo, 9.2, fundo=5.6, cobre=2.0, piso='nav_piso', parede='nav_doca', teto='ConcreteDark')
    c.vazios.append(((-canal, canal, -75.5, -24.6, -7.2, baixo + 0.01), -d.id))
    c.vazios.append(((-canal - 0.9, canal + 0.9, -75.5, -72.7, baixo, 3.4), -d.id))
    desce(c, d, -7.5, -5.5, -46, -41.9, 's')
    desce(c, d, 5.5, 7.5, -37.04, -29.9, 's', n=21)
    desce(c, d, -7.5, -5.5, -71, -66.9, 'n')
    desce(c, d, 5.5, 7.5, -58, -53.9, 'n')
    g = dict(ceu=True, interno=True, piso='nav_piso', parede='nav_doca')
    fino = dict(g, piso='nav_aco')
    y = 0.2
    for nome, x0, x1, z0, z1, op in (('gal_o', -14, -9.6, -72.8, -26, g), ('gal_l', 9.6, 14, -72.8, -26, g), ('gal_n', -14, 14, -26, -21.9, g), ('gal_s', 5.6, 9.6, -72.8, -70.2, g), ('ponte_o', -9.6, -2.95, -49.6, -47.4, fino), ('ponte_l', 2.95, 9.6, -38.4, -35.6, fino)):
        c.solido(x0, x1, z0, z1, y - 0.28, y, 'ConcreteDark' if op is g else 'SteelGrayDark')
        c.sala(nome, x0, x1, z0, z1, y, 3.4, **op).bloco = d.bloco
    c.solido(-canal, -2.95, -37.6, -35.4, baixo - 0.14, baixo, 'SteelGrayDark')
    c.sala('prancha', -canal, -2.95, -37.6, -35.4, baixo, 3, **fino).bloco = d.bloco
    am = dict(material='concreto', guarda='amarelo')
    c.escada('doca', 'gal_n', -8.4, -31.1, 'n', 1.8, **am)
    c.escada('doca', 'gal_s', 7.6, -65.1, 's', 1.8, **am)
    f = lambda *l, y=y: c.guardas.append(('amarelo', [[Vector((x, y, z)) for x, z in l]]))
    f((-9.7, -72.7), (-9.7, -49.6), (-3.1, -49.55))
    f((-3.1, -47.45), (-9.7, -47.45), (-9.7, -26.0), (-9.4, -26.0))
    f((-7.4, -25.9), (9.7, -25.9), (9.7, -35.65), (3.1, -35.65))
    f((3.1, -38.35), (9.7, -38.35), (9.7, -70.1), (8.6, -70.1))
    f((6.6, -70.1), (5.7, -70.1), (5.7, -72.7))
    f((-5.5, -35.45), (-3.0, -35.45), y=baixo)
    f((-5.5, -37.55), (-3.0, -37.55), y=baixo)
    for z in (-68, -60, -52.4, -44, -32): 
        for x in (-9.75, 9.35): c.solido(x, x + 0.4, z - 0.2, z + 0.2, baixo, y - 0.28, 'ConcreteDark')
    c.abre('gal_n', 'patio', 'n', 0, 5.2, 4.2, tipo='vao')
    c.porta('doca', 'tunel', 'n', 10, 2.0, 2.5, **forte)
    for nome, lado, x0, x1, z in (('eclusa_o', 'o', -16.6, -14.4, -67.2), ('eclusa_l', 'l', 14.4, 16.6, -53.7)):
        e = c.sala(nome, x0, x1, z - 1.4, z + 1.4, baixo, 2.7, fundo=5.6, cobre=0.3, piso='nav_piso', parede='nav_doca', teto='ConcreteDark')
        c.abre('doca', nome, lado, z, 2.0, 2.5, tipo='vao')
        c.abre(nome, 'cais_proa_' + lado, lado, z, 2.0, 2.5, tipo='vao')
        luzes(e, ((x0 + x1) / 2, z), alcance=6, forca=1.4)
    t = c.sala('teto_doca', -17.4, 17.0, -74.2, -20.2, teto_, ceu=True, sob=True, piso='nav_piso', laje=0.5)
    c.parapeito(t, 1.0, 0.45, cor='ConcreteDark')
    for x in (-14, 14):
        lado = 'o' if x < 0 else 'l'


def torre_o(c):
    op = dict(h=3.4, piso='nav_piso', parede='nav_sala', teto='PlasterWhite')
    ys = (0.2, 4.1, 8.0)
    for i, y in enumerate(ys): c.sala('torre%d' % i, -22.0, -17.9, -27.3, -20.7, y, **op)
    for i in range(2): c.escada('torre%d' % i, 'torre%d' % (i + 1), -18.8, -22.2, 's', 1.7, 'U', 'concreto', 'd', 'amarelo', degraus=22)
    c.porta('torre0', 'fora', 'o', -21.35, 1.2, 2.5, **ferro)
    c.porta('torre2', 'teto_doca', 'l', -21.5, 1.25, 2.5, **ferro)

    c.janela('torre1', 'o', -21.6, 1.2, 1.2, 1.2, **reta)


def comando(c):
    a, d, e = 0.2, 4.1, 8.0
    op = dict(h=3.4, piso='nav_vinil', teto='PlasterWhite')
    s = lambda nome, *m, **q: c.sala(nome, *m, **dict(op, **q))
    s('cmd_saguao', 21, 31, -14, -5, a, parede='nav_sala')
    s('cmd_armas', 31.4, 43, -14, -5, a, parede='nav_cofre', piso='nav_piso')
    s('cmd_arquivo', 21, 29, -23, -14.4, a, parede='nav_verde')
    s('cmd_enfermaria', 36.4, 43, -23, -14.4, a, parede='nav_clara', piso='nav_vinil_verde')
    s('cmd_radio', 21, 29, -23, -12, d, parede='nav_verde')
    s('cmd_oficiais', 21, 31, -11.6, -5, d, parede='nav_sala')
    s('cmd_gabinete', 31.4, 43, -14, -5, d, parede='nav_sala', piso='parquete')
    s('cmd_codigos', 36.4, 43, -23, -14.4, d, parede='nav_cofre')
    s('cmd_guerra', 21, 43, -14, -5, e, h=4.2, parede='nav_escura_sala')
    s('cmd_radar', 21, 29, -23, -14.4, e, parede='nav_verde')
    s('cmd_copa', 36.4, 43, -23, -14.4, e, parede='nav_clara', piso='nav_vinil_verde')
    for i, y in enumerate((a, d, e)): s('cmd_esc%d' % i, 29.4, 36, -21.4, -14.4, y, parede='nav_sala', piso='nav_piso')
    for nome, *q in (('cmd_terraco', 20.5, 28.9, -23.5, -14.5), ('cmd_terraco_l', 36.5, 43.5, -23.5, -14.5), ('cmd_terraco_s', 28.9, 36.5, -23.5, -21.9)):
        c.sala(nome, *q, 11.9, ceu=True, sob=True, piso='nav_piso', laje=0.4)
        c.parapeito(c.salas[nome], 1.0, 0.3, cor='ConcreteDark')
    s('cmd_cume', 29.4, 36, -21.4, -14.4, 11.9, h=2.7, parede='nav_sala', piso='nav_piso')
    u = dict(w=1.7, forma='U', material='concreto', vira='d', guarda='amarelo', degraus=22)
    ordem = ['sub_escada', 'cmd_esc0', 'cmd_esc1', 'cmd_esc2', 'cmd_cume']
    for de, para in zip(ordem, ordem[1:]): c.escada(de, para, 35.1, -16.3, 's', **u)
    p = c.sala('passarela', 17.0, 20.5, -22.9, -20.7, teto_, ceu=True, laje=0.4, piso='nav_aco')
    c.parapeito(p, 1.0, 0.14, cor='Hazard', lados='ns')
    c.porta('cmd_saguao', 'patio', 'n', 26, 2.2, 2.6, **ferro)
    c.porta('cmd_armas', 'cmd_saguao', 'o', -9.5, 1.4, 2.5, **forte)
    c.porta('cmd_saguao', 'cmd_arquivo', 's', 23.4, 1.3, 2.5, **ferro)
    c.abre('cmd_saguao', 'cmd_esc0', 's', 30.2, 1.4, 2.6, **livre)
    c.porta('cmd_enfermaria', 'cmd_armas', 'n', 40.8, 1.3, 2.5, **ferro)
    c.porta('cmd_enfermaria', 'fora', 'l', -16.4, 1.3, 2.5, **ferro)
    c.porta('cmd_esc1', 'cmd_radio', 'o', -15.8, 1.4, 2.5, **ferro)
    c.porta('cmd_esc1', 'cmd_gabinete', 'n', 32.2, 1.3, 2.5, **ferro)
    c.porta('cmd_oficiais', 'cmd_gabinete', 'l', -8, 1.4, 2.5, **ferro)
    c.porta('cmd_radio', 'cmd_oficiais', 'n', 24, 1.4, 2.5, **ferro)
    c.porta('cmd_codigos', 'cmd_gabinete', 'n', 39.6, 1.3, 2.5, **forte)
    c.abre('cmd_esc2', 'cmd_guerra', 'n', 30.9, 2.2, 2.6, **livre)
    c.porta('cmd_esc2', 'cmd_radar', 'o', -15.8, 1.4, 2.5, **ferro)
    c.porta('cmd_copa', 'cmd_guerra', 'n', 39.6, 1.3, 2.5, **ferro)
    c.porta('cmd_radar', 'passarela', 'o', -21.8, 1.3, 2.5, **ferro)
    c.porta('cmd_cume', 'cmd_terraco', 'o', -15.8, 1.3, 2.4, **ferro)
    for x in (22.6, 29.0): c.janela('cmd_saguao', 'n', x, 1.8, 1.6, 0.95, **reta)
    for x in (35.0, 38.1, 41.4): c.janela('cmd_armas', 'n', x, 1.8, 0.7, 2.2, **reta)
    for x in (22.7, 26.0, 29.0): c.janela('cmd_oficiais', 'n', x, 2.0, 1.6, 0.95, **reta)
    for x in (35.0, 38.1, 41.4): c.janela('cmd_gabinete', 'n', x, 2.0, 1.6, 0.95, **reta)
    for x in (22.9, 25.9, 28.9, 32.0, 35.0, 38.1, 41.1): c.janela('cmd_guerra', 'n', x, 2.6, 1.9, 1.1, **reta)
    for z in (-11.8, -7.4): c.janela('cmd_guerra', 'l', z, 3.0, 1.9, 1.1, **reta), c.janela('cmd_gabinete', 'l', z, 2.2, 1.6, 0.95, **reta)
    c.janela('cmd_guerra', 'o', -7.4, 3.0, 1.9, 1.1, **reta)
    c.janela('cmd_oficiais', 'o', -8.3, 2.4, 1.6, 0.95, **reta)
    for z in (-20.6, -16.8): c.janela('cmd_arquivo', 'o', z, 2.0, 1.5, 1.0, **reta)
    for z in (-20.6, -15.4): c.janela('cmd_radio', 'o', z, 2.2, 1.6, 0.95, **reta)
    c.janela('cmd_radar', 'o', -17.2, 2.2, 1.6, 0.95, **reta)
    for n in ('cmd_arquivo', 'cmd_radio', 'cmd_radar'): c.janela(n, 's', 25, 3.2, 1.5, 1.0, **reta)
    for n in ('cmd_enfermaria', 'cmd_codigos', 'cmd_copa'): c.janela(n, 's', 39.7, 3.0, 1.5, 1.0, **reta)
    for n in ('cmd_codigos', 'cmd_copa'): c.janela(n, 'l', -18.6, 2.6, 1.5, 1.0, **reta)
    pilares(c, 'n', -4.5, (20.8, 24.5, 27.5, 30.45, 33.5, 36.55, 39.6, 43.2), -1.2, 12.7, 0.45, 0.4, 'MetalPlateDark')
    for y in (3.75, 7.65): c.solido(20.3, 43.7, -4.52, -4.0, y, y + 0.35, 'Concrete', fora=True)
    c.solido(20.2, 43.8, -14.8, -4.0, 12.7, 13.0, 'ConcreteDark', fora=True)
    c.solido(22.6, 41.4, -4.52, -3.95, 11.45, 12.55, 'ClothNavy', fora=True)
    for q in ((20.3, 24.6, -4.52, -4.32), (27.4, 43.7, -4.52, -4.32), (20.3, 43.7, -23.72, -23.48), (43.48, 43.7, -23.6, -17.3), (43.48, 43.7, -15.5, -4.4), (20.3, 20.52, -23.6, -4.4)): c.solido(*q, 0.9, 1.2, 'ClothNavy', fora=True)
    c.solido(20.3, 20.52, -23.7, -14.4, 11.4, 11.75, 'Hazard', fora=True)
    c.solido(20.3, 43.7, -23.72, -23.48, 11.4, 11.75, 'Hazard', fora=True)
    c.solido(22.8, 29.2, -4.6, -1.8, 3.1, 3.45, 'ConcreteDark', fora=True)
    for x in (23.0, 28.6): c.solido(x, x + 0.4, -2.4, -2.0, -0.4, 3.1, 'Hazard', fora=True)


def subsolo(c):
    op = dict(y=baixo, h=2.8, cobre=0.4, laje=0.6, teto='Concrete', piso='nav_piso')
    s = lambda nome, *m, **q: c.sala(nome, *m, **dict(op, **q))
    s('tunel', 8.4, 11.6, -20.4, 21.2, parede='nav_tunel')
    s('tunel_l', 12.0, 19.6, -16.4, -13.4, parede='nav_tunel')
    s('crise', 20.0, 29.0, -21.4, -9.0, parede='nav_escura_sala', piso='nav_vinil')
    s('sub_escada', 29.4, 36.0, -21.4, -14.4, parede='nav_tunel')
    s('paiol', -10.6, 8.0, 4.0, 17.6, parede='nav_paiol')
    s('bombas', 12.0, 21.0, 2.0, 12.0, parede='nav_verde')
    s('tunel_c', -14.2, -11.0, 1.0, 31.4, parede='nav_tunel')
    s('segura', -10.6, 2.0, 21.0, 31.4, parede='nav_cofre', piso='nav_aco')
    s('sub_saida', -24.4, -14.6, 22.0, 29.0, parede='nav_tunel')
    c.sala('casamata', -24.4, -14.6, 22.0, 29.0, 0.2, 3.0, piso='nav_piso', parede='nav_tunel', teto='Concrete', cobre=0.8)
    c.solido(-26.0, -13.0, 20.4, 30.6, -0.4, 1.4, fora=True)
    c.escada('sub_saida', 'casamata', -15.9, 27.9, 'o', 1.8, material='concreto', guarda='amarelo')
    c.vazios.append(((-18.4, -15.6, 20.3, 21.5, chao_, 3.0), -c.salas['patio'].id))
    c.porta('casamata', 'patio', 's', -17, 1.6, 2.5, **forte)
    for u in (-22.6,): c.janela('casamata', 's', u, 2.2, 0.5, 1.45, tipo='vazia')
    c.janela('casamata', 'o', 24.4, 2.2, 0.5, 1.45, tipo='vazia')
    c.janela('casamata', 'l', 24.4, 2.2, 0.5, 1.45, tipo='vazia')
    c.abre('tunel', 'tunel_l', 'l', -14.9, 2.4, 2.5, **livre)
    c.porta('tunel_l', 'crise', 'l', -14.9, 1.6, 2.5, **forte)
    c.porta('crise', 'sub_escada', 'l', -15.7, 1.4, 2.5, **ferro)
    c.porta('tunel', 'paiol', 'o', 10.8, 2.2, 2.5, **forte)
    c.porta('tunel', 'bombas', 'l', 7.0, 1.4, 2.5, **ferro)
    c.porta('paiol', 'tunel_c', 'o', 10.8, 2.2, 2.5, **forte)
    c.porta('tunel_c', 'segura', 'l', 28.6, 1.6, 2.5, **forte)
    c.abre('tunel_c', 'sub_saida', 'o', 24.6, 2.0, 2.5, **livre)
    for x in (-4.6, 2.0):
        for z in (8.2, 13.4): c.solido(x - 0.35, x + 0.35, z - 0.35, z + 0.35, baixo, -0.4, 'Concrete')


estilos['nav_escura_sala'] = dict(estilos['nav_sala'], base='PlasterSky', tons=('PlasterSky',), raros=('PlasterSky',))


def quartel(o):
    c = o.corpo('quartel', -42, 7, 0, fora=[(1.2, 'nav_base'), (3.9, 'nav_pintado'), (None, 'nav_muro')], te=0.4, moderno=True, cor_soco='ConcreteDark')
    a, d, e = 0.2, 4.1, 8.0
    op = dict(h=3.4, piso='nav_vinil', teto='PlasterWhite')
    s = {}

    def sala(nome, *m, **q): s[nome] = c.sala(nome, *m, **dict(op, **q))
    sala('refeitorio', -14, 0, -6.5, 3.6, a, parede='nav_sala')
    sala('cozinha', 0.4, 7, -6.5, 3.6, a, parede='azulejo', piso='nav_vinil_verde')
    sala('entrada', 7.4, 14, -6.5, 3.6, a, parede='nav_sala', piso='nav_piso')
    sala('corredor0', -14, 14, 4.0, 6.6, a, parede='nav_sala', piso='nav_piso')
    sala('aloj_a', -14, -4.4, -6.5, 3.6, d, parede='nav_verde')
    sala('aloj_b', -4.0, 1.6, -6.5, 3.6, d, parede='nav_verde')
    sala('banho', 2.0, 7, -6.5, 3.6, d, parede='azulejo', piso='nav_vinil_verde')
    sala('entrada1', 7.4, 14, -6.5, 3.6, d, parede='nav_sala', piso='nav_piso')
    sala('corredor1', -14, 14, 4.0, 6.6, d, parede='nav_sala', piso='nav_piso')
    for nome, *q in (('terraco', -14.4, 7.0, -6.9, 7.0), ('terraco_l', 7.0, 14.4, 1.4, 7.0)):
        s[nome] = c.sala(nome, *q, e, ceu=True, sob=True, piso='nav_piso', laje=0.4)
        c.parapeito(s[nome], 0.95, 0.3, cor='ConcreteDark')
    sala('cume', 7.4, 14, -6.5, 1.0, e, h=2.7, parede='nav_sala', piso='nav_piso')
    for de, para in (('entrada', 'entrada1'), ('entrada1', 'cume')): c.escada(de, para, 13.1, -0.6, 's', 1.7, 'U', 'concreto', 'd', 'amarelo', degraus=22)
    c.porta('corredor0', 'fora', 'l', 5.3, 1.6, 2.6, **ferro)
    c.porta('corredor0', 'fora', 'o', 5.3, 1.4, 2.5, **ferro)
    c.abre('refeitorio', 'corredor0', 'n', -3, 2.4, 2.7, **livre)
    c.porta('refeitorio', 'cozinha', 'l', 1.4, 1.4, 2.5, **ferro)
    c.porta('cozinha', 'corredor0', 'n', 4, 1.4, 2.5, **ferro)
    c.abre('entrada', 'corredor0', 'n', 9.4, 2.4, 2.7, **livre)
    c.porta('refeitorio', 'fora', 's', -12.4, 1.4, 2.5, **ferro)
    c.porta('aloj_a', 'corredor1', 'n', -7, 1.6, 2.5, **ferro)
    c.porta('aloj_b', 'corredor1', 'n', -1.2, 1.4, 2.5, **ferro)
    c.porta('banho', 'corredor1', 'n', 4.4, 1.4, 2.5, **ferro)
    c.abre('entrada1', 'corredor1', 'n', 9.4, 2.4, 2.7, **livre)
    c.porta('cume', 'terraco', 'o', 0.0, 1.3, 2.4, **ferro)
    b = c.sala('sacada', -18.0, -14.4, 2.6, 7.0, d, ceu=True, laje=0.3, piso='nav_piso')
    c.escada('fora', 'sacada', -16.8, -3.8, 'n', 1.6, material='concreto', guarda='amarelo')
    c.parapeito(b, 1.0, 0.18, cor='Hazard', lados='non')
    c.porta('corredor1', 'sacada', 'o', 5.3, 1.4, 2.5, **ferro)
    for u in (-17.7, -14.9): c.solido(u, u + 0.3, 6.4, 6.7, -1.2, 3.8, 'Concrete')
    for u in (-9.6, -6.6, -3.4): c.janela('refeitorio', 's', u, 2.0, 1.6, 1.0, **reta)
    c.janela('refeitorio', 'o', -1.6, 2.4, 1.6, 1.0, **reta)
    c.janela('cozinha', 's', 3.7, 2.4, 1.2, 1.35, **reta)
    for u in (-11, -7, -3, 1, 5, 11.6): c.janela('corredor0', 'n', u, 1.9, 1.5, 1.05, **reta), c.janela('corredor1', 'n', u, 1.9, 1.5, 1.05, **reta)
    for u in (-12.2, -9.4, -6.2): c.janela('aloj_a', 's', u, 1.7, 1.3, 1.25, **reta)
    c.janela('aloj_b', 's', -1.2, 2.2, 1.3, 1.25, **reta)
    c.janela('banho', 's', 4.5, 2.0, 0.8, 1.9, **reta)
    for n in ('entrada1',): c.janela(n, 'l', 2.2, 1.6, 1.5, 1.0, **reta)
    pilares(c, 'n', 7.0, (-13, -9, -5, -1, 3, 7.4, 13.6), -1.2, 8.0, 0.5, 0.35, 'MetalPlateDark')
    pilares(c, 's', -6.9, (-11, -8.0, -5.0, -1.4, 1.9, 6.4, 13.6), -1.2, 8.0, 0.5, 0.35, 'MetalPlateDark')
    c.soco(-14, 14, -6.5, 6.6, y1=0.5)
    mobilia_quartel(o, c, s)
    return c


def mobilia_quartel(o, c, s):
    r = s['refeitorio']
    for x in (-9.4, -6.1, -2.8):
        for z in (-4.6, -1.7): r.poe('mesa_refeitorio', x, z, 0, semente=int(x + z))
    r.encosta('nav_quadro_turno', 'n', -7.2, 1.0)
    r.encosta('maquina_refri', 'n', -10.4)
    r.encosta('bebedouro', 'n', -12.6)
    r.encosta('com_freezer', 'l', -4.4)
    luzes(r, (-11, -3), (-7, -3), (-3, -3), (-8.6, 1.4))
    r.saque(-13.2, 2.6, 'Kitchen', 0.6)
    r.saque(-1.2, 2.8, 'Bar', 0.6)
    r.posto(-6, 1.2, 180, 'guarda', 10)
    k = s['cozinha']
    k.encosta('fogao_industrial', 's', 1.5)
    k.encosta('pia_inox', 's', 5.6)
    k.encosta('geladeira', 'l', -3.6)
    k.encosta('geladeira', 'l', -2.8, semente=1)
    k.encosta('estante_aco', 'l', 0.6)
    k.poe('com_balcao', 3.6, -1.6, 0)
    k.encosta('estante_aco', 'n', 1.4, semente=1)
    k.encosta('com_garrafeira', 'n', 6.0)
    luzes(k, (3.7, -3.2), (3.7, 1.4))
    k.caixa_saque('mercado', 'o', -1.4)
    k.saque(5.6, 2.6, 'Kitchen', 0.6)
    h = s['entrada']
    luzes(h, (9.2, 0.6), (9.2, -4.6))
    h.encosta('mesa_escritorio', 'o', -3.4)
    h.poe('cadeira_escritorio', 8.95, -3.4, -90)
    h.encosta('arara_fuzis', 'o', -0.6)
    h.encosta('quadro_avisos', 'o', -5.4, 1.0)
    h.encosta('cadeiras_espera', 'n', 12.3)
    h.encosta('civ_estante', 'o', 1.4)
    z = s['corredor0']
    luzes(z, (-11, 5.3), (-5.5, 5.3), (0.5, 5.3), (6.5, 5.3), (11.6, 5.3), alcance=7)
    z.encosta('extintor', 's', -9.2, 0.9)
    z.encosta('civ_mapa_ilha', 's', -11.6, 0.9)
    for i, u in enumerate((-9.4, -6.2, 0.4, 1.4, 6.3)): z.encosta('civ_cartaz' if i != 1 else 'quadro_avisos', 's', u if i else -5.6, 1.1, semente=i) if i else None
    for i, u in enumerate((-13.0, -4.6, -3.4, 1.2, 2.2, 7.2)): s['corredor1'].encosta('civ_cartaz', 's', u, 1.2, semente=i)
    s['corredor1'].encosta('banco_vestiario', 's', -9.4)
    for n in ('refeitorio', 'cozinha', 'entrada', 'corredor0', 'aloj_a', 'aloj_b', 'banho', 'corredor1'): conduites(s[n])
    q = s['aloj_a']
    for u in (-12.6, -9.2): q.encosta('nav_beliche', 'n', u - 0.2, semente=0) if u < -12 else None
    for z_ in (-5.4, -3.0, -0.6): q.encosta('nav_beliche', 'l', z_, semente=1)
    for z_ in (-5.4, -3.0, -0.6): q.encosta('nav_beliche', 'o', z_, semente=0)
    for z_ in (-4.0, -0.4): q.poe('nav_beliche', -9.3, z_, 0, semente=1)
    q.encosta('armario_vestiario', 'n', -10.4)
    q.encosta('armario_vestiario', 'n', -9.5, semente=1)
    luzes(q, (-11.2, -2), (-7, -2), cor='PlasterCream')
    q.saque(-11.6, 2.0, 'Bedroom', 0.6)
    q.saque(-6.8, -5.6, 'Clothing', 0.6)
    q.posto(-7.2, 1.4, 180, 'guarda', 8)
    q = s['aloj_b']
    for z_ in (-5.2, -2.6): q.encosta('nav_beliche', 'o', z_), q.encosta('nav_beliche', 'l', z_, semente=1)
    q.encosta('armario_vestiario', 'o', 0.4)
    luzes(q, (-1.2, -1.6), cor='PlasterCream')
    q.caixa_saque('roupas', 'l', 0.6)
    q.saque(-1.2, -5.4, 'Bedroom', 0.6)
    q = s['banho']
    for z_ in (-5.8, -4.6): q.encosta('chuveiro_box', 'l', z_ + 0.0)
    for z_ in (-5.6, -4.3, -3.0): q.encosta('vaso_sanitario', 'o', z_)
    for z_ in (-0.6, 0.6, 1.8): q.encosta('pia_banheiro', 'l', z_, 0.43)
    q.poe('banco_vestiario', 4.4, -0.2, 90)
    luzes(q, (4.4, -3.4), (4.4, 1.4))
    q.saque(3.0, 1.0, 'Bathroom', 0.6)
    q = s['corredor1']
    luzes(q, (-11, 5.3), (-5.5, 5.3), (0.5, 5.3), (6.5, 5.3), (11.6, 5.3), alcance=7)
    q.encosta('retrato', 's', -11.0, 1.4)
    q = s['entrada1']
    luzes(q, (9.2, 0.6), (9.2, -4.6))
    q.encosta('cadeiras_espera', 'o', -3.4)
    q.saque(8.6, 2.4, 'General', 0.6)
    acende_escadas(s, 'l', -4.45, 3.85, 'entrada', 'entrada1')
    q = s['cume']
    luzes(q, (9.0, -3.6), alcance=7)
    q = s['terraco']
    q.poe('com_caixa_dagua', -11.6, -4.4)
    q.poe('com_caixa_dagua', -9.6, -4.4, semente=1)
    q.poe('sacos_areia', -12.4, 5.7, 0)
    q.poe('sacos_areia', -9.9, 5.7, 0, semente=1)
    q.poe('nav_holofote_teto', 5.6, 5.2, 0, alcance=16, forca=2.6)
    q.poe('antena', 4.6, -4.6)
    q.saque(-6.0, 4.8, 'Military', 0.6)
    q.posto(-8.4, 3.8, 0, 'guarda', 9)

    def fora():
        with c.quadro() as b:
            escrita(b, 'QUARTEL', -3, 8.48, 7.014, 0, 0.62, 'EyeWhite')
            ancora_pintada(b, 14.415, 5.9, -1.4, 90, 3.2)
            escrita(b, 'Q-1', 14.415, 9.6, -3.0, 90, 1.0, 'Hazard')
            for z0, z1 in ((-6.9, 4.6), (6.1, 7.0)): b.d.tijolo(14.4, 3.78, z0, 14.46, 4.0, z1, 'ClothNavy', sem='o')
            b.d.tijolo(14.4, 7.5, -6.9, 14.46, 7.72, 7.0, 'ClothNavy')
            for z in (-6.2, 3.9): tubulacao(b, [(14.52, 0.2, z), (14.52, 7.4, z)], 0.07, 'SteelGrayLight', 1.8)
            respiro(b, 14.4, 1.6, -3.6, 90, 1.6, 0.8)
            for x in (-6.4, 1.0): condensador(b, x, 5.0, -6.9, 180)
            for x in (-4.6, 0.4): exaustor(b, x, 8.0, -3.0)
    o.depois.append(fora)
    for u in (-9.5, 0.7): fora_luz(o, c, u, 'n', 7.0, 3.1)
    fora_luz(o, c, 3.6, 'l', 14.4, 3.1)


def fora_luz(o, c, u, lado, borda, y, **op):
    eixo, _ = lados_ret[lado]
    return o.item(None, 'nav_luz_parede', u if eixo else borda, y, borda if eixo else u, giros[lado], corpo=c, livre='luminária presa na parede, acima da cabeça', **op)


def oficina(o):
    c = o.corpo('oficina', 34, 25, 0, fora=[(1.2, 'nav_base'), (None, 'nav_chapa')], te=0.35, moderno=True)
    q = c.sala('hangar', -11.5, 11.5, -8, 8, 0.2, 4.6, cobre=0, piso='nav_piso', parede='nav_verde')
    abobada(c, -11.5, 11.5, -8, 8, 4.8, 3.4, sem_tirante=(6.9, 11.6))
    c.solido(7.2, 11.5, -8, 8, 2.95, 3.2, 'SteelGrayDark')
    mz = c.sala('mezanino', 7.2, 11.5, -8, 8, 3.2, 3.0, ceu=True, interno=True, piso='nav_aco')
    mz.bloco = q.bloco
    c.escada('hangar', 'mezanino', 2.71, 6.9, 'l', 1.7, material='ferro', guarda='amarelo')
    c.guardas.append(('amarelo', [[Vector((7.3, 3.2, z)) for z in (5.9, -7.9)]]))
    for z in (-3.4, 2.4): c.solido(7.2, 7.5, z - 0.15, z + 0.15, 0.2, 2.95, 'Hazard')
    for u in (-7.4, -0.6): c.abre('hangar', 'fora', 's', u, 5.4, 4.0, tipo='vao')
    c.abre('hangar', 'fora', 'n', -7.4, 5.4, 4.0, tipo='vao')
    c.porta('hangar', 'fora', 'l', 0, 1.4, 2.5, **ferro)
    for z in (-4.6, 4.2): c.janela('hangar', 'o', z, 3.0, 1.3, 2.0, **reta)
    c.janela('hangar', 'n', 0.2, 2.6, 1.2, 2.2, **reta)
    q.encosta('bancada_oficina', 'n', 0.2)
    q.encosta('bancada_oficina', 'n', -2.4)
    q.encosta('compressor', 'l', -6.2)
    q.encosta('estante_aco', 'l', -3.6)
    q.encosta('estante_aco', 'l', -2.3, semente=1)
    q.encosta('cilindros_gas', 'l', 2.6)
    q.poe('nav_motor', 4.4, 0.6, 0)
    q.poe('jipe_mer', -0.6, 2.4, 180)
    q.poe('tambores_pallet', 5.6, -6.6)
    q.poe('empilhadeira', 3.6, -5.4, 200)
    q.encosta('tambor', 'o', 1.4)
    q.encosta('tambor', 'o', 0.7, semente=1)
    q.caixa_saque('ferramentas', 'l', 5.2)
    q.saque(-0.8, 5.4, 'Tools', 0.7)
    q.saque(-10.4, -0.6, 'Garage', 0.7)
    q.saque(6.0, 2.6, 'Tools', 0.6)
    for x, z in ((-7.4, 0), (-0.6, 0)): q.poe('lampada_porao', x, z, 0, 4.3, cor='PlasterCream', alcance=15, forca=3.6, livre='lâmpada pendurada no arco')
    q.poe('lampada_porao', 4.6, 3.0, 0, 4.3, cor='PlasterCream', alcance=11, forca=2.6, livre='lâmpada pendurada no arco')
    q.posto(-4.0, 1.6, 180, 'guarda', 11)
    mz.encosta('mesa_escritorio', 'l', -5.0)
    mz.encosta('armario_vestiario', 'l', -2.6)
    mz.encosta('caixas_militares', 'l', 1.0)
    mz.caixa_saque('militar', 's', 9.6)
    mz.saque(9.0, -1.0, 'Garage', 0.6)

    def faz():
        with c.quadro() as b:
            for u in (-7.4, -0.6):
                listra(b.d, u - 2.7, u + 2.7, -8.0, -7.7, 0.213)
                escrita(b, '12'[u > -3], u, 4.55, -8.37, 180, 0.6, 'Hazard')
            for u in (-7.4, -0.6):
                for z0, z1 in ((-5.5, 5.5),):
                    for s in (-1, 1): fita_chao(b.d, u + s * 2.2 - 0.06, u + s * 2.2 + 0.06, z0, z1, 0.213)
            escrita(b, 'OFICINA', 6.5, 3.6, -8.37, 180, 0.8, 'EyeWhite')
            for u, w in ((-4.55, 0.16), (-10.25, 0.16), (2.25, 0.16)): b.k.tijolo(u - w, 0.2, -8.5, u + w, 4.86, -8.35, 'Hazard')
            for x, z, y1 in ((-7.4, 0, 8.24), (-0.6, 0, 8.24), (4.6, 3.0, 7.86)): b.d.tube((x, 4.45, z), (x, y1, z), 0.02, None, 4, 'MetalDark')
    o.depois.append(faz)
    fora_luz(o, c, -4.0, 's', -8.35, 3.7)
    fora_luz(o, c, 4.6, 's', -8.35, 2.4)
    return c


def portaria(o):
    c = o.corpo('portaria', 0, 64, 0, fora=[(1.2, 'nav_base'), (5.2, 'nav_pintado'), (None, 'nav_muro')], te=0.4, moderno=True)
    a = c.sala('guarda_o', -10.4, -5.2, -4, 3, 0.2, 3.4, piso='nav_vinil', parede='nav_sala', teto='PlasterWhite', cobre=1.7)
    b_ = c.sala('guarda_l', 5.2, 10.4, -4, 3, 0.2, 4.5, piso='nav_piso', parede='nav_sala', teto='PlasterWhite', cobre=0.5)
    p = c.sala('ponte_alta', -10.4, 10.4, -4, 3, 5.2, 3.0, piso='nav_vinil', parede='nav_sala', teto='PlasterWhite', laje=0.6, cobre=0.4)
    c.escada('guarda_l', 'ponte_alta', 9.5, 1.6, 's', 1.6, 'U', 'concreto', 'd', 'amarelo', degraus=26)
    c.porta('guarda_o', 'fora', 'l', 1.6, 1.3, 2.5, **ferro)
    c.porta('guarda_l', 'fora', 'o', 2.0, 1.3, 2.5, **ferro)
    c.janela('guarda_o', 'n', -7.8, 2.6, 1.3, 1.1, **reta)
    c.janela('guarda_o', 'l', -1.6, 2.0, 1.3, 1.1, **reta)
    c.janela('guarda_o', 's', -7.8, 2.0, 1.3, 1.1, **reta)
    for u in (-8.4, -5.0, -1.7, 1.7, 5.0, 8.4): c.janela('ponte_alta', 'n', u, 2.4, 1.2, 1.1, **reta)
    for u in (-8.4, -5.0, -1.7, 1.7): c.janela('ponte_alta', 's', u, 2.4, 1.2, 1.1, **reta)
    c.solido(-11.2, 11.2, -4.8, 3.8, 8.6, 8.9, 'ConcreteDark', fora=True)
    c.solido(-4.8, 4.8, 3.4, 3.7, 4.6, 5.2, 'Hazard', fora=True)
    a.encosta('mesa_escritorio', 'o', 0.4)
    a.poe('cadeira_escritorio', -9.2, 0.4, -90)
    a.encosta('relogio_parede', 'o', -2.6, 2.2)
    a.encosta('arquivo_aco', 'o', -1.2)
    a.encosta('armario_vestiario', 's', -9.7)
    a.encosta('bebedouro', 's', -6.0)
    luzes(a, (-7.8, -0.6))
    a.saque(-6.2, -3.2, 'Office', 0.6)
    a.posto(-7.2, -1.8, 90, 'guarda', 7)
    luzes(b_, (6.2, 1.8), alcance=7)
    b_.encosta('lampada_bordo', 's', 8.6, 3.9, livre='luminária alta na parede da escada', cor='PlasterCream', alcance=7.5, forca=2.0)
    p.encosta('nav_radar_mesa', 'o', -0.6)
    p.encosta('arara_fuzis', 's', 3.7)
    p.encosta('caixas_militares', 's', -0.0)
    luzes(p, (-7.4, -0.5), (-1.6, -0.5), (4.0, -0.5))
    p.poe('nav_mesa_guerra', -4.6, -0.7, 0)
    p.encosta('rack_servidor', 'o', 1.6)
    p.encosta('armario_vestiario', 'o', -2.7)
    m_ = p.poe('mesa_escritorio', 1.2, 1.2, 180)
    o.sobre(m_, 'telefone', 0.4, 0.0)
    o.sobre(m_, 'radio_mochila', -0.4, 0.0)
    p.poe('cadeira_escritorio', 1.2, 0.35, 0)
    p.poe('com_tapete', -0.9, -1.2, 90)
    p.caixa_saque('militar', 's', -3.35)
    p.saque(-6.6, -3.2, 'Military', 0.6)
    p.posto(-3.2, 1.8, 0, 'guarda', 9)

    def faz():
        with c.quadro() as b:
            escrita(b, 'BASE NAVAL', 0, 4.9, 3.715, 0, 0.46, 'ClothBlack')
            escrita(b, 'ÁREA MILITAR', -7.8, 3.35, 3.415, 0, 0.42, 'Hazard')
            escrita(b, 'PARE', 7.8, 2.9, 3.415, 0, 0.9, 'HullRed')
            escrita(b, 'IDENTIFIQUE-SE', 7.8, 2.1, 3.415, 0, 0.32, 'EyeWhite')
            for s in (-1, 1):
                listra_v(b, s * 5.12, 3.414, 0.2, 2.6, 0.55)
                with b.frame(s * 4.6, 0.1, 4.3, s * 82):
                    x0, x1 = (0, 4.1) if s < 0 else (-4.1, 0)
                    b.k.tijolo(x0, 0.12, -0.05, x1, 3.0, 0.05, 'MetalPlateDark')
                    for u in (x0 + 0.1, (x0 + x1) / 2, x1 - 0.1): b.d.tijolo(u - 0.08, 0.1, -0.11, u + 0.08, 3.05, 0.11, 'SteelGrayDark')
                    for v in (0.3, 1.5, 2.8): b.d.tijolo(x0, v, -0.09, x1, v + 0.12, 0.09, 'SteelGrayDark')
                    b.solido(x0, 0.1, -0.1, x1, 3.05, 0.1)
                b.k.tijolo(s * 4.75 - 0.16, 0.1, 3.4, s * 4.75 + 0.16, 3.25, 4.42, 'ConcreteDark', sem='b')
                b.solido(s * 4.75 - 0.16, 0.1, 3.4, s * 4.75 + 0.16, 3.25, 4.42)
            luz(b, 0, 4.3, 0, 'PlasterCream', 12, 2.6)
            b.k.tijolo(-1.0, 4.5, -0.15, 1.0, 4.6, 0.15, 'SteelGrayDark')
            b.g.tijolo(-0.9, 4.46, -0.1, 0.9, 4.5, 0.1, 'LabWhite')
    o.depois.append(faz)
    for u in (-9.8, 9.8): fora_luz(o, c, u, 'n', 3.4, 3.4, cor='PlasterCream', alcance=15, forca=6.0)
    o.poe('cancela_mer', -4.7, 70.3, 0, livre='o braço levantado passa por cima da pista')
    for x in (-6.4, 6.4): o.poe('barreira_concreto', x, 69.4, 0)
    return c


def listra_v(b, x, z, y0, y1, w):
    n = round((y1 - y0) / 0.3)
    for i in range(n): b.d.quad((x - w / 2 if x < 0 else x - w / 2, y0 + i * 0.3, z), (x + w / 2, y0 + i * 0.3, z), (x + w / 2, y0 + (i + 1) * 0.3, z), (x - w / 2, y0 + (i + 1) * 0.3, z), 'Hazard' if i % 2 else 'ClothBlack')


def radar(o):
    t = o.torre('radar', 55, -9, 0, fora=[(1.4, 'nav_base'), (5.6, 'nav_pintado'), (10.8, 'nav_muro'), (None, 'nav_pintado')], te=0.45, n=12, moderno=True)
    op = dict(piso='nav_piso', parede='nav_sala', teto='PlasterWhite')
    t.disco('r0', 4.3, 0.2, 4.7, **op)
    t.disco('r1', 4.3, 5.4, 4.7, **op)
    t.disco('r2', 4.3, 10.6, 3.6, **dict(op, parede='nav_verde', piso='nav_vinil'))
    s = t.salas
    m = t.disco('topo', 4.75, 14.7, ceu=True, piso='nav_aco', laje=0.5)
    t.parapeito(m, 1.0, 0.2, cor='Hazard')
    t.porta('r0', 'fora', 300, w=1.3, h=2.5, **ferro)
    f = t.curva('r0', 'r1', 60, 1, 1.5, 'concreto', 'amarelo')
    f = t.curva('r1', 'r2', f + 60, 1, 1.5, 'concreto', 'amarelo')
    t.curva('r2', 'topo', f + 60, 1, 1.5, 'concreto', 'amarelo')
    t.janela_livre('r1', (0, 180), 1.2, 1.5, 1.2, **reta)
    t.janela_livre('r2', (0, 90, 180, 270), 1.6, 1.4, 1.2, **reta)
    luzes(s['r0'], (0, 0))
    luzes(s['r1'], (0, 0))
    luzes(s['r2'], (0, 0), cor='GhostBlue')
    s['r0'].poe('gerador', -0.2, -0.4, 30)
    s['r1'].poe('nav_radar_mesa', 0.0, -0.6, 20)
    s['r0'].saque(1.2, 1.4, 'Tools', 0.6)
    s['r1'].saque(0.4, 1.6, 'Office', 0.6)
    o.caixa(s['r2'], 'militar', 0, 0, 0)

    def faz():
        with bloco('radar_topo').frame(55, 14.7, -9) as b:
            b.k.tube((0, 0, 0), (0, 1.6, 0), 0.55, 0.4, 12, 'LeadGray')
            b.solido(-0.4, 0, -0.4, 0.4, 2.4, 0.4)
            for a in range(4):
                with b.frame(0, 0, 0, a * 90 + 45): b.k.tube((0.45, 0, 0), (0.45, 1.5, 0), 0.05, None, 5, 'SteelGrayDark')
            b.marca('gira', 'radar_antena', 0, 1.6, 0, 0, 26, 0)
        with bloco('radar_antena').frame(55, 16.3, -9) as b:
            b.k.tube((0, 0, 0), (0, 0.5, 0), 0.36, 0.3, 12, 'Hazard')
            b.k.tijolo(-0.25, 0.5, -0.5, 0.25, 0.9, 0.5, 'SteelGrayDark')
            n = 12
            curva = [(-3.4 + 6.8 * i / n, -0.6 + 0.09 * (abs(-3.4 + 6.8 * i / n)) ** 1.6) for i in range(n + 1)]
            for (x0, z0), (x1, z1) in zip(curva, curva[1:]):
                for y0, y1, d0, d1 in ((0.8, 1.5, 0.28, 0.06), (1.5, 2.3, 0.06, 0.24)):
                    for f, g in ((1, 0), (-1, -0.05)): vira(b.k, [(x0, y0, z0 + d0 + g), (x1, y0, z1 + d0 + g), (x1, y1, z1 + d1 + g), (x0, y1, z0 + d1 + g)], 'HullRed' if f < 0 else 'EyeWhite', (0, 0, f))
            for x, z in curva[::3]: b.k.tube((x, 0.75, z + 0.3), (x, 2.35, z + 0.26), 0.05, None, 5, 'SteelGrayDark')
            for s_ in (-1, 1): b.k.tube((0, 0.7, 0), (s_ * 2.2, 1.4, -0.3), 0.05, None, 5, 'SteelGrayDark')
            b.k.tube((0, 0.8, 0.3), (0, 1.5, 1.7), 0.06, None, 6, 'SteelGrayDark')
            b.k.box((0, 1.52, 1.75), (0.7, 0.3, 0.26), 'Hazard', bevel=0.04)
    o.depois.append(faz)
    return t


def mobilia_base(o, c):
    s = c.salas
    d = s['doca']
    d.poe('nav_torpedos', -12.6, -62, 0)
    d.poe('nav_torpedos', -12.6, -55.6, 0)
    d.poe('nav_carrinho_torpedo', -8.4, -53.6, 8)
    d.encosta('bancada_oficina', 'o', -38.4)
    d.encosta('compressor', 'o', -35.2)
    d.poe('tambores_pallet', -12.6, -29.0)
    d.encosta('painel_valvulas', 'o', -44.0)
    d.encosta('caixas_militares', 'l', -31.0)
    d.encosta('caixas_militares', 'l', -29.6, semente=1)
    d.encosta('gerador', 'l', -42.4)
    d.encosta('painel_eletrico', 'l', -45.4)
    d.poe('bobina_cabo', 12.2, -50.0, 90)
    d.poe('nav_mina', 12.4, -56.0)
    d.poe('nav_mina', 12.4, -58.0, 40)
    d.encosta('nav_obuses', 'l', -62.4)
    d.encosta('nav_obuses', 'l', -65.0, semente=1)
    d.encosta('extintor', 'n', 7.6, 0.9)
    d.caixa_saque('militar', 'o', -48.4)
    d.caixa_saque('ferramentas', 'o', -32.6)
    d.saque(-10.8, -69.6, 'Fishing', 0.7)
    d.saque(11.6, -47.4, 'Tools', 0.7)
    d.saque(8.0, -45.8, 'Garage', 0.7)
    d.saque(-11.6, -41.6, 'Military', 0.7)
    d.posto(-8.2, -58.8, 0, 'guarda', 14)
    d.posto(8.4, -42.0, 180, 'guarda', 14)
    for x in (-11.8, 11.8):
        for z in (-66, -58, -50, -42, -34): s['doca'].poe('nav_calha', x, z, 90, 3.1, cor='PlasterCream', alcance=8, forca=1.7, livre='calha presa embaixo da galeria')
    for z in (-66, -55, -44, -33):
        for x in (-7, 7): d.teto('lampada_porao', x, z, cor='PlasterCream', alcance=21, forca=7.5)
    g = s['gal_o']
    g.encosta('armario_vestiario', 'o', -33.0)
    g.encosta('armario_vestiario', 'o', -32.1, semente=1)
    g.encosta('arca_coletes', 'o', -40.0)
    g.encosta('boia_navio', 'o', -42.4, 1.2)
    g.saque(-13.0, -58.0, 'Military', 0.6)
    g.posto(-11.6, -62, 90, 'guarda', 12)
    g = s['gal_l']
    g.encosta('nav_painel_sub', 'l', -52.0, semente=1)
    g.encosta('nav_painel_sub', 'l', -54.2, semente=0)
    g.encosta('boia_navio', 'l', -47.0, 1.2)
    g.encosta('caixas_militares', 'l', -61.0)
    g.saque(12.8, -66.0, 'Fishing', 0.6)
    g = s['gal_n']
    for x in (-12.6, 12.0): g.encosta('nav_luz_vermelha', 'n', x, 2.4, cor='NadirRed', alcance=6, forca=1.4)
    g.encosta('nav_quadro_turno', 'n', -5.6, 1.0)
    subterraneo(o, s)
    predio(o, s)
    recheio(o, s)
    fora_(o, s)
    treino(o)
    acende_escadas(s, 's', -20.0, 3.85, 'torre0', 'torre1')
    acende_escadas(s, 's', 34.0, 3.6, 'sub_escada')
    acende_escadas(s, 's', 34.0, 3.85, 'cmd_esc0', 'cmd_esc1', 'cmd_esc2')
    refletores(o, c, (-4.4, 4.9, -20.2, 0), (4.4, 4.9, -20.2, 0), (-14.4, 5.6, -20.2, 0), (14.4, 5.6, -20.2, 0), (26.0, 2.75, -4.5, 0), (21.0, 7.0, -4.5, 0), (42.9, 7.0, -4.5, 0), (20.5, 5.6, -12.0, -90), (43.5, 5.6, -9.6, 90))
    refletores(o, c, (-9.0, 5.7, -74.6, 180), (9.0, 5.7, -74.6, 180), alcance=20, forca=5.0)
    refletores(o, c, (-46.0, -0.9, -28.0, 180), (-33.0, -0.9, -28.0, 180), (-20.0, 6.4, -27.8, 180), alcance=13, forca=3.0)
    for x, z in ((-11.0, -38.0), (12.4, -40.6), (-11.0, -50.0)): s['teto_doca'].poe('nav_holofote_teto', x, z, math.degrees(math.atan2(-x, -44 - z)), alcance=20, forca=4.0)
    for x, z, g in ((-27.8, 20.0, 90), (18.6, -1.0, 90), (4.8, 33.0, -90), (-38.0, -21.4, 180), (23.0, 36.0, 180)): o.poe('poste_luz', x, z, g, y=chao_, alcance=19, forca=4.0)


def subterraneo(o, s):
    t = s['tunel']
    for z in (-17.2, -7.6, -1.2, 6.8, 14.6): luzes(t, (10, z), yaw=90, alcance=8, forca=1.7)
    t.encosta('nav_luz_vermelha', 'n', 10, 2.0, cor='NadirRed', alcance=6, forca=1.6)
    t.encosta('caixas_militares', 'n', 10.7)
    t.encosta('extintor', 'l', -11.0, 0.9)
    t.encosta('caixa_disjuntor', 'o', 1.0, 1.2)
    t.saque(9.2, 18.8, 'Military', 0.6)
    t.posto(10.4, -4.0, 180, 'guarda', 14)
    q = s['tunel_l']
    luzes(q, (14.5, -14.9), alcance=8)
    q = s['crise']
    luzes(q, (22.6, -17.6), (26.4, -17.6), (24.5, -11.6), cor='LabWhite', alcance=9, forca=1.8)
    m = q.poe('mesa_reuniao_civ', 24.4, -13.2, 0)
    for x in (23.4, 24.4, 25.4):
        for v, g in ((1.0, 180), (-1.0, 0)): q.poe('cadeira_simples', x, -13.2 + v, g)
    o.sobre(m, 'telefone', -1.0, 0.1)
    o.sobre(m, 'pasta_papeis', 0.2, -0.1)
    q.encosta('nav_radar_mesa', 's', 22.4)
    q.encosta('rack_servidor', 's', 24.6)
    q.encosta('rack_servidor', 's', 25.3, semente=1)
    q.encosta('nav_sonar', 's', 27.4)
    q.encosta('nav_mapa_grande', 'n', 23.6, 0.12)
    q.saque(28.2, -11.6, 'Office', 0.6)
    q.caixa_saque('arsenal', 'n', 27.4)
    q.posto(26.6, -18.6, 0, 'guarda', 8)
    q = s['sub_escada']
    luzes(q, (30.9, -17.8), alcance=8)
    q.encosta('extintor', 'o', -18.4, 0.9)
    p = s['paiol']
    for z in (5.8, 15.8):
        for x in (-8.0, -4.6, -1.2, 2.2, 5.6): p.poe('nav_obuses', x, z + (-0.8 if z < 10 else 0.8), 0 if z < 10 else 180, semente=int(x))
    for x in (-7.8, 5.2): p.poe('nav_mina', x, 8.0 if x < 0 else 13.8)
    p.poe('caixas_militares', -1.3, 8.2, 90)
    p.poe('caixas_militares', -1.3, 13.4, 90, semente=1)
    luzes(p, (-7.4, 10.8), (-1.3, 10.8), (4.8, 10.8), cor='PlasterCream', alcance=10, forca=2.1)
    p.caixa_saque('militar', 'l', 14.6)
    p.caixa_saque('militar', 'o', 14.8)
    p.saque(-9.6, 7.4, 'Armory', 0.6)
    p.saque(6.8, 7.2, 'Military', 0.6)
    p.saque(1.4, 11.0, 'Military', 0.7)
    p.posto(-3.0, 10.8, 90, 'guarda', 10)
    b = s['bombas']
    b.encosta('bomba', 's', 14.0)
    b.encosta('bomba', 's', 16.2)
    b.encosta('gerador', 'l', 4.4)
    b.encosta('painel_eletrico', 'l', 7.4)
    b.encosta('painel_valvulas', 'n', 14.6)
    b.encosta('painel_valvulas', 'n', 16.8)
    b.encosta('tanque_diesel', 'n', 19.4)
    luzes(b, (14.6, 7), (18.4, 7), alcance=9)
    b.saque(13.4, 10.4, 'Tools', 0.6)
    b.saque(19.2, 9.4, 'Garage', 0.6)
    q = s['tunel_c']
    for z in (4.6, 13.4, 21.0, 29.0): luzes(q, (-12.6, z), yaw=90, alcance=8, forca=1.7)
    q.encosta('nav_luz_vermelha', 'l', 26.6, 2.0, cor='NadirRed', alcance=6, forca=2.0)
    q.encosta('caixas_militares', 's', -12.6)
    q.saque(-12.4, 2.8, 'Tools', 0.6)
    q.posto(-12.6, 18.0, 180, 'guarda', 11)
    q = s['segura']
    q.encosta('nav_cofre_armas', 's', -8.6)
    q.encosta('nav_cofre_armas', 's', -5.6)
    q.encosta('armario_armas', 's', -3.0)
    q.encosta('cofre_grande', 'l', 29.8)
    q.encosta('arara_fuzis', 'n', -4.6)
    q.encosta('nav_obuses', 'n', -1.4)
    q.encosta('caixas_militares', 'n', 0.8)
    m = q.poe('nav_mesa_guerra', -4.4, 26.4, 0)
    o.sobre(m, 'caixa_municao', 1.5, 0.6) if m.p.tampos else None
    for x in (-8.2, -4.4, -0.6): luzes(q, (x, 24.2), (x, 28.8), alcance=8, forca=1.6)
    q.caixa_saque('arsenal', 'l', 26.6)
    q.caixa_saque('arsenal', 'l', 23.6)
    q.caixa_saque('militar', 'n', -7.8)
    q.saque(-9.4, 25.2, 'Armory', 0.6)
    q.saque(-1.2, 29.4, 'Armory', 0.6)
    q.saque(-1.0, 23.2, 'Military', 0.6)
    q.posto(-8.6, 27.4, -90, 'guarda', 7)
    q.posto(-0.8, 25.0, -90, 'guarda', 7)
    q = s['sub_saida']
    luzes(q, (-19.0, 24.4), alcance=9)
    q.encosta('nav_beliche', 's', -20.0)
    q.encosta('nav_beliche', 's', -22.6, semente=1)
    q.saque(-23.4, 25.0, 'Clothing', 0.6)
    q = s['casamata']
    luzes(q, (-19.4, 24.2), cor='PlasterCream', alcance=8, forca=1.6)
    q.posto(-19.6, 24.2, 180, 'guarda', 8)
    q.saque(-15.8, 25.4, 'Military', 0.6)


def predio(o, s):
    q = s['cmd_saguao']
    luzes(q, (23.6, -9.5), (28.4, -9.5))
    b = q.poe('balcao_recepcao', 26.0, -11.6, 0)
    o.sobre(b, 'telefone', 0.7, 0.24)
    q.poe('cadeira_escritorio', 26.0, -12.8, 0)
    q.encosta('cadeiras_espera', 'o', -9.0)
    q.encosta('retrato', 'o', -12.0, 1.4)
    q.poe('bandeira_sala', 21.5, -13.4, 45)
    q.encosta('nav_quadro_turno', 'l', -7.4, 1.0)
    q.saque(29.8, -6.4, 'Office', 0.6)
    q.posto(28.2, -7.4, 0, 'guarda', 10)
    q = s['cmd_armas']
    luzes(q, (34.4, -9.5), (39.8, -9.5))
    q.encosta('nav_cofre_armas', 's', 33.2)
    q.encosta('nav_cofre_armas', 's', 36.0)
    q.encosta('armario_armas', 'l', -11.0)
    q.poe('mesa_reuniao_civ', 37.4, -9.0, 0)
    q.encosta('arara_fuzis', 'n', 35.6)
    q.encosta('caixas_militares', 'l', -6.4)
    q.caixa_saque('militar', 'n', 38.8)
    q.caixa_saque('arsenal', 'l', -8.6)
    q.saque(33.0, -6.4, 'Military', 0.6)
    q = s['cmd_arquivo']
    for z in (-21.8, -20.4, -19.0): q.encosta('estante_aco', 'l', z, semente=int(z))
    for x in (27.2, 27.7, 28.2): q.encosta('arquivo_aco', 'n', x)
    mesa_oficio(o, q, 24.2, -19.0, 180)
    luzes(q, (24.6, -20.6), (24.6, -16.4))
    q.saque(22.0, -15.4, 'Office', 0.6)
    q.saque(26.4, -22.2, 'Office', 0.6)
    q = s['cmd_enfermaria']
    q.poe('maca', 41.6, -21.6, 90, livre=False)
    q.poe('maca', 39.4, -21.6, 90)
    q.encosta('armario_vidro', 'o', -19.0)
    luzes(q, (39.7, -20.4), (39.7, -16.6))
    q.caixa_saque('farmacia', 'o', -21.4)
    q.saque(41.2, -17.0, 'Pharmacy', 0.6)
    q = s['cmd_radio']
    luzes(q, (25, -20), (25, -15), cor='PlasterCream')
    q.encosta('nav_radar_mesa', 'l', -20.6)
    q.encosta('rack_servidor', 's', 22.0)
    q.encosta('rack_servidor', 'n', 26.2, semente=1)
    mesa_oficio(o, q, 22.6, -18.0, 90, ('telefone', 'folhas_soltas'))
    q.encosta('registrador', 'n', 27.6)
    q.saque(27.6, -18.0, 'Office', 0.6)
    q = s['cmd_oficiais']
    luzes(q, (24, -8.3), (28.4, -8.3))
    m = q.poe('mesa_reuniao_civ', 26.2, -8.4, 0)
    for x in (25.1, 26.2, 27.3):
        for v, g in ((1.0, 180), (-1.0, 0)): q.poe('cadeira_simples', x, -8.4 + v, g, semente=1)
    o.sobre(m, 'garrafa_termica', 0.4, 0.1)
    q.encosta('quadro_negro', 's', 28.4, 0.9)
    q.saque(30.2, -5.8, 'Office', 0.6)
    q = s['cmd_gabinete']
    luzes(q, (34.4, -9.5), (39.4, -9.5), cor='PlasterCream')
    mesa_oficio(o, q, 39.6, -9.6, 90)
    q.encosta('civ_mapa_ilha', 's', 35.2, 1.0)
    q.encosta('sofa', 'o', -11.6)
    q.poe('bandeira_sala', 42.4, -11.6, -90)
    q.encosta('civ_estante', 's', 37.4)
    q.encosta('cofre_grande', 's', 41.4)
    q.saque(33.0, -6.0, 'Living', 0.6)
    q.saque(37.4, -6.2, 'Office', 0.6)
    q.posto(36.6, -8.0, -90, 'guarda', 8)
    q = s['cmd_codigos']
    luzes(q, (39.7, -20.4), (39.7, -16.6))
    q.encosta('rack_servidor', 'o', -20.6)
    q.encosta('rack_servidor', 'o', -19.9, semente=1)
    q.encosta('rack_servidor', 'o', -19.2)
    m = q.poe('mesa_escritorio', 40.6, -18.6, 90)
    senta(q, m)
    o.sobre(m, 'maquina_escrever', -0.3, 0.05)
    q.caixa_saque('militar', 'l', -21.2)
    q.saque(38.8, -21.4, 'Office', 0.6)
    q = s['cmd_guerra']
    m = q.poe('nav_mesa_guerra', 29.6, -9.0, 0)
    q.encosta('nav_mapa_grande', 's', 25.0, 0.6)
    q.encosta('nav_mapa_grande', 's', 35.4, 0.6)
    q.poe('nav_radar_mesa', 36.8, -9.0, 0)
    q.poe('nav_sonar', 39.4, -9.0, 0, semente=1)
    for x in (36.2, 37.5, 39.4): q.poe('cadeira_escritorio', x, -7.75, 180)
    q.encosta('quadro_branco', 'o', -12.0, 0.9)
    for x, z in ((25.0, -9.0), (29.6, -9.0), (34.0, -9.0), (39.0, -9.0)): luzes(q, (x, z), cor='GhostBlue', alcance=10, forca=1.9)
    q.saque(22.2, -6.2, 'Military', 0.6)
    q.saque(41.8, -6.2, 'Office', 0.6)
    q.saque(33.2, -6.0, 'Military', 0.6)
    q.posto(24.6, -9.0, 90, 'guarda', 10)
    q = s['cmd_radar']
    luzes(q, (25, -18.8), cor='PlasterCream', alcance=9, forca=1.3)
    q.encosta('nav_radar_mesa', 'l', -20.6)
    q.poe('nav_sonar', 24.4, -18.6, 0)
    q.poe('cadeira_escritorio', 24.4, -17.4, 180)
    q.saque(27.8, -17.6, 'Office', 0.6)
    q = s['cmd_copa']
    luzes(q, (39.7, -20.4), (39.7, -16.6), cor='PlasterCream')
    q.poe('mesa_refeitorio', 39.8, -18.4, 0)
    q.encosta('geladeira', 'o', -21.6)
    q.encosta('armario_cozinha_baixo', 'o', -20.6)
    q.saque(41.8, -15.6, 'Kitchen', 0.6)
    for n, y in (('cmd_esc0', 0), ('cmd_esc1', 0), ('cmd_esc2', 0), ('cmd_cume', 0)): luzes(s[n], (30.9, -18.4), alcance=9, forca=1.9)
    s['cmd_esc1'].encosta('cadeiras_espera', 'o', -19.4)
    s['cmd_esc2'].encosta('nav_quadro_turno', 'o', -19.4, 1.0)
    for i in range(3): luzes(s['torre%d' % i], (-21.2, -21.6), alcance=7, forca=1.7)
    s['cmd_terraco_l'].poe('mastro_radio', 40.0, -18.6)
    s['cmd_terraco_l'].poe('com_antena', 41.6, -21.4)
    q = s['cmd_terraco']
    q.poe('nav_antiaereo', 24.4, -18.6, 200)
    q.poe('sacos_areia', 23.2, -15.2, 0)

    q.saque(27.4, -22.0, 'Military', 0.6)


def fora_(o, s):
    t = s['teto_doca']
    t.poe('heliponto_mer', 0, -44, 0, livre='pintura no piso')
    for x, z, g in ((-11.4, -34.6, 130), (11.4, -34.6, 230), (-11.4, -53.4, 50), (11.4, -53.4, 310)): t.poe('holofote', x, z, g, alcance=14, forca=2.0), t.luz(x * 0.72, 3.2, -44 + (z + 44) * 0.72, 'LabWhite', 15, 2.6)
    t.poe('nav_antiaereo', -12.6, -70.0, 200)
    t.poe('nav_antiaereo', 12.6, -70.0, 160)
    for x in (-13.0, 13.0): t.poe('nav_holofote_teto', x, -58.0, 180, alcance=18, forca=3.0)
    for x, z, y in ((-10.4, -66.6, 20), (10.4, -66.6, -20)): t.poe('sacos_areia_curva', x, z, y)
    o.caixa(t, 'militar', 15.4, -29.0, -90)
    t.saque(-14.6, -52.0, 'Military', 0.6)
    t.posto(-9.6, -58.0, 180, 'guarda', 14)
    o.ponto(None, 'veiculo', 'helicoptero', 0, 8.3, -44, 180)
    q = s['cais_baixo']
    q.poe('amarrador', -47.8, -35.2)
    q.poe('amarrador', -32.6, -35.2)
    q.poe('tambores_pallet', -52.6, -29.6)
    q.poe('caixas_militares', -48.6, -28.6)
    q.poe('nav_carrinho_torpedo', -40.0, -29.2, 90)
    q.saque(-46.6, -30.0, 'Fishing', 0.7)
    q.saque(-34.4, -30.0, 'Tools', 0.7)
    q.posto(-39.0, -31.0, 180, 'guarda', 12)
    o.poe('nav_lancha', -36.6, -38.8, 90, y=agua_ - 0.85, livre='barco na água, encostado no cais')
    amarra_barco(o, 'nav_lancha', -36.6, agua_ - 0.85, -38.8, 90, [(1, (-47.8, baixo, -35.2)), (3, (-32.6, baixo, -35.2))], agua_, 0.12)
    q = s['cais_o']
    q.poe('torre_luz', -57.0, -24.4, 150, alcance=20, forca=4.5)
    q.poe('conteiner_fechado', -48.6, -22.4, 90, semente=0)
    q.poe('conteiner_fechado', -41.8, -22.4, 90, semente=1)
    q.saque(-37.4, -22.6, 'Garage', 0.7)
    q = s['cais_l']
    p = s['patio']
    for x, z, a in ((-20.0, -11, 90), (-20.0, -5.5, 90)): o.ponto(None, 'veiculo', 'caminhao', x, 0.12, z, a)
    o.ponto(None, 'veiculo', 'blindado_vaga', -8.0, 0.12, 27.0, 180)
    o.ponto(None, 'veiculo', 'jipe', 12.8, 0.12, 20.0, 180)
    o.ponto(None, 'veiculo', 'caminhao', 26.6, 0.24, 25.0, 0)
    p.poe('jipe_mer', 6.6, -8.0, 200)
    p.poe('mastro_bandeira', 0, 15.0, 0)
    for x, z in ((-13.4, -14.6), (15.4, 3.6), (-13.6, 33.4)): p.poe('canteiro_coqueiro', x, z, 0, semente=int(x))
    for x, z, y in ((-24.6, 15.0, 90), (-24.6, 17.4, 90)): p.poe('sacos_areia', x, z, y)
    for x, z, y in ((-7.4, 34.6, 0), (7.4, 34.6, 0), (-9.6, 34.6, 0), (9.6, 34.6, 0)): p.poe('sacos_areia', x, z, y)
    p.poe('tenda_campanha', -23.4, 7.0, 90)
    p.poe('torre_luz', -10.6, 20.6, 140, alcance=22, forca=5.0)
    p.poe('torre_luz', 13.2, -12.6, -40, alcance=22, forca=5.0)
    p.poe('caixas_militares', -21.6, 10.6, 90)
    p.poe('conteiner_fechado', 14.0, -17.4, 90, semente=1)
    p.poe('nav_carrinho_torpedo', 7.6, -13.4, 0)
    for x, y in ((-12.4, 0), (-3.8, 0)): p.poe('sacos_areia', x, 23.0, 90 + y), p.poe('sacos_areia', x, 26.0, 90 + y, semente=1)
    p.poe('caixas_militares', 21.4, 12.6, 0, semente=1)
    p.poe('tambores_pallet', 23.4, 12.8, 0)
    p.poe('barreira_concreto', -8.0, 35.4, 0)
    p.poe('barreira_concreto', 12.6, 35.4, 0)
    p.poe('caixas_militares', -14.6, -18.6, 0)
    for z in (-16.6, -14.4): p.poe('nav_mina', -10.2, z)
    p.poe('tanque_diesel', -26.6, -14.4, 90)
    p.poe('tanque_diesel', -26.6, -11.4, 90)
    p.saque(-19.6, 6.4, 'Military', 0.7)
    p.saque(9.6, 24.4, 'Garage', 0.7)
    p.posto(-5.6, 30.6, 0, 'guarda', 16)
    p.posto(5.0, 6.0, 0, 'guarda', 18)
    p.posto(18.4, 31.6, 0, 'guarda', 14)
    for x, z in ((-6.0, 45), (6.0, 56)): o.poe('poste_luz', x, z, 90 if x < 0 else -90, alcance=18, forca=3.6)
    o.posto(8.6, 73.0, 0, 'guarda', 10)
    o.posto(-52.0, 22.0, 90, 'guarda', 14)
    o.posto(50.0, 4.0, 0, 'guarda', 14)


def recheio(o, s):
    q = s['cmd_saguao']
    q.encosta('sofa', 'o', -6.7)
    q.encosta('relogio_parede', 's', 27.0, 2.2)
    q.encosta('retrato', 's', 25.6, 1.4, semente=1)
    q.canto('planta_vaso', 'nl')
    q.poe('com_tapete', 26.0, -8.6, 0)
    q = s['cmd_arquivo']
    for x in (24.6, 25.82): q.poe('estante_aco', x, -16.75, 180, semente=int(x)), q.poe('estante_aco', x, -16.3, 0, semente=int(x) + 1)
    q.encosta('cofre_pequeno', 'n', 21.9)
    q.encosta('civ_mapa_ilha', 'n', 25.6, 0.9)
    q = s['cmd_radio']
    q.encosta('nav_sonar', 'l', -18.3)
    m = q.poe('mesa_escritorio', 24.8, -19.2, 180)
    senta(q, m)
    o.sobre(m, 'radio_mochila', 0.4, 0.0)
    q.encosta('relogio_parede', 'l', -14.0, 2.2)

    q = s['cmd_codigos']
    q.encosta('civ_mapa_ilha', 'n', 41.9, 0.9)
    q.encosta('arquivo_aco', 's', 36.9)
    q.encosta('arquivo_aco', 's', 37.4)
    q.encosta('estante_aco', 'o', -17.6)
    q.encosta('estante_aco', 'o', -16.3, semente=1)
    q.encosta('cofre_pequeno', 'l', -15.2)
    q = s['cmd_radar']
    q.encosta('rack_servidor', 'n', 26.6)
    q.encosta('rack_servidor', 'n', 25.95, semente=1)
    q.encosta('arquivo_aco', 's', 22.9)
    m = q.poe('mesa_escritorio', 24.2, -15.8, 0)
    o.sobre(m, 'osciloscopio', -0.35, -0.1)
    o.sobre(m, 'telefone', 0.35, 0.0)
    q.encosta('quadro_branco', 'n', 22.4, 0.9)
    q = s['cmd_gabinete']
    q.poe('com_tapete_grande', 38.6, -9.6, 90)
    q.poe('poltrona_sala', 34.2, -10.4, -90)
    q.poe('mesa_centro', 33.0, -11.6, 90)
    q.encosta('retrato', 'l', -9.6, 1.4)
    q = s['cmd_guerra']
    for x, g in ((28.6, 180), (30.6, 180)): q.poe('cadeira_simples', x, -7.2, g)
    for x, g in ((28.6, 0), (30.6, 0)): q.poe('cadeira_simples', x, -10.8, g)
    q.poe('bandeira_sala', 21.6, -13.4, 45)
    q.poe('bandeira_sala', 32.42, -13.6, 0, semente=1)
    q.encosta('registrador', 'o', -9.9)

    q = s['cmd_enfermaria']
    q.poe('civ_biombo', 40.5, -19.7, 0)
    q.poe('suporte_soro', 42.5, -20.2, 0)
    q.encosta('armario_remedios', 'o', -17.8)
    q.encosta('mesa_escritorio', 'n', 38.2)
    q.poe('cadeira_escritorio', 38.2, -16.0, 0)
    q.encosta('pia_banheiro', 'l', -18.6, 0.43)
    q.encosta('civ_cartaz', 'l', -20.4, 1.2, semente=2)
    q = s['cmd_armas']
    q.encosta('bancada_oficina', 's', 39.0)
    q.encosta('caixas_militares', 'l', -12.9)
    for x in (36.2, 37.4, 38.6): q.poe('banqueta_bar', x, -7.6, 180)
    q.encosta('civ_cartaz', 'o', -7.4, 1.2, semente=1)
    q.poe('nav_obuses', 33.9, -9.6, 90)
    q = s['cmd_copa']
    q.encosta('maquina_refri', 'n', 37.2)
    q.encosta('quadro_avisos', 'o', -17.4, 1.0)
    q = s['crise']
    q.encosta('estante_aco', 'o', -11.4)
    q.encosta('estante_aco', 'o', -10.1, semente=1)
    q.encosta('cofre_pequeno', 'l', -10.8)
    q.encosta('armario_vestiario', 'l', -19.8)
    q = s['bombas']
    q.poe('nav_motor', 16.4, 6.4, 90)
    q.encosta('bancada_oficina', 's', 18.9)
    q.encosta('extintor', 'o', 9.6, 0.9)
    q = s['sub_saida']
    q.encosta('estante_aco', 'o', 24.0)
    q.encosta('estante_aco', 'o', 25.3, semente=1)
    q.poe('caixas_militares', -17.2, 22.5, 0)
    q = s['casamata']
    q.encosta('caixas_militares', 'n', -23.5)
    q.encosta('armario_vestiario', 'l', 26.2)
    q.encosta('arara_fuzis', 'o', 27.0)
    m = q.poe('mesa_escritorio', -21.4, 25.4, 0)
    o.sobre(m, 'radio_mochila', -0.4, 0.0)
    o.sobre(m, 'caixa_municao', 0.35, 0.0)
    q.poe('caixas_militares', -23.4, 22.7, 0, semente=1)
    q.encosta('nav_quadro_turno', 'n', -18.9, 1.0)
    for n in ('cmd_saguao', 'cmd_armas', 'cmd_arquivo', 'cmd_enfermaria', 'cmd_radio', 'cmd_oficiais', 'cmd_gabinete', 'cmd_codigos', 'cmd_radar', 'cmd_copa', 'crise', 'segura'): conduites(s[n])
    conduites(s['cmd_guerra'], 3.9)


def treino(o):
    for z in (17.0, 19.4, 21.8, 24.2): o.poe('nav_alvo', -55.8, z, 90)
    for z in (16.6, 18.7, 20.8, 22.9, 25.0): o.poe('sacos_areia', -57.4, z, 90, semente=int(z))
    for z in (17.0, 21.6): o.poe('barreira_concreto', -37.0, z, 90)
    o.poe('tenda_lona', -38.6, 39.4, 160)
    o.poe('tenda_lona', -44.2, 38.4, 170, semente=1)
    o.poe('caixas_militares', -41.4, 41.6, 10)
    o.poe('barricada', -45.4, 25.8, 20)
    o.poe('barricada', -40.4, 24.6, -15)
    o.poe('nav_caixa_agua', 53.2, 34.6, 0)
    o.poe('conteiner_fechado', 27.0, 47.0, 104, semente=2)
    o.poe('tambores_pallet', 22.6, 45.6, 0)
    o.poe('tambores_pallet', 22.4, 47.4, 20)
    for x, z, y in ((-16.6, 50.4, 0), (16.6, 52.0, 1)): o.poe('canteiro_coqueiro', x, z, y * 90, semente=int(x))
    o.ponto(None, 'saque', 'Military', -41.4, 0, 39.0, 0, 0.7, 0)
    o.ponto(None, 'saque', 'Garage', 24.6, 0, 44.6, 0, 0.7, 0)
    o.posto(-42.6, 34.6, 90, 'guarda', 12)


def pintura(o, c):
    b, p = bloco('patio_tinta'), bloco('doca_fora')
    y = chao_ + 0.014
    for x in (-8.0, 12.8):
        for s in (-1, 1): fita_chao(b.d, x + s * 2.1 - 0.06, x + s * 2.1 + 0.06, 22.6, 31.4, y)
        fita_chao(b.d, x - 2.1, x + 2.1, 31.28, 31.4, y)
    for z in (-13.4, -8.25, -3.1): fita_chao(b.d, -24.4, -15.6, z - 0.06, z + 0.06, y)
    fita_chao(b.d, -24.46, -24.34, -13.4, -3.1, y)
    for x0, x1, z0, z1 in ((-5.4, -5.2, -19.4, -3), (5.2, 5.4, -19.4, 32)): listra(b.d, x0, x1, z0, z1, y, 0.7)
    listra(b.d, -2.9, 2.9, -19.9, -19.5, y, 0.6)

    escrita(p, 'DOCA 1', 0, 5.2, -20.185, 0, 0.9, 'Hazard')
    ancora_pintada(p, -10.4, 3.5, -20.185, 0, 4.0)
    ancora_pintada(p, 10.4, 3.5, -20.185, 0, 4.0)
    escrita(p, 'COMANDO NAVAL', 32, 12.0, -3.935, 0, 0.7, 'EyeWhite')
    for s in (-1, 1): escrita(p, 'S-33', s * 17.012, 4.2, -44, 90 * s, 2.6, 'EyeWhite')
    escrita(p, 'S', -8.65, 0.6, -76.012, 180, 3.0, 'EyeWhite')
    escrita(p, '33', 8.65, 0.6, -76.012, 180, 3.0, 'EyeWhite')
    ancora_pintada(p, 0, 5.8, -74.612, 180, 1.3, 'Hazard')
    for u in (-2.95, 2.95): listra_v(p, u, -20.18, 0.2, 4.4, 0.5)
    for z in (-68, -60, -52, -36, -28):
        for s in (-1, 1):
            pe = -0.4 if (s, z) == (-1, -68) else fundo_
            p.k.tijolo(min(s * 16.9, s * 17.5), pe, z - 0.6, max(s * 16.9, s * 17.5), 6.6, z + 0.6, 'ConcreteDark')
            p.solido(min(s * 16.9, s * 17.5), pe, z - 0.6, max(s * 16.9, s * 17.5), 6.6, z + 0.6)
    rng = random.Random(4)
    for i in range(30):
        lado = rng.choice(('l', 'o', 's'))
        w, cai = rng.uniform(0.12, 0.5), rng.uniform(1.2, 4.2)
        if lado == 's': u = rng.choice((-1, 1)) * rng.uniform(12.0, 14.6)
        else: u = rng.uniform(-73, -24)
        if lado != 's' and (any(abs(u - z) < 1.2 for z in (-68, -60, -52, -36, -28)) or abs(u + 44) < 5): continue
        d = 0.008 + i * 0.0006
        f = lambda a, h: (a, h, -75.4 - d) if lado == 's' else ((17 + d if lado == 'l' else -17 - d), h, a)
        vira(p.d, [f(u - w, 6.55), f(u + w, 6.55), f(u + w * 0.5, 6.55 - cai), f(u - w * 0.3, 6.55 - cai * 0.8)], 'ConcreteDark', {'l': (1, 0, 0), 'o': (-1, 0, 0), 's': (0, 0, -1)}[lado])
    for s in (-1, 1):
        for q0, q1, z in ((5.9, 11.4, -76.0),):
            a, e = sorted((s * q0, s * q1))
            p.k.tijolo(a, -6.6, z, e, 4.6, z + 0.5, 'MetalPlateDark')
            p.solido(a, -6.6, z, e, 4.6, z + 0.5)
            for v in (-4.0, -1.9, 2.9): p.d.tijolo(a, v, z - 0.12, e, v + 0.25, z, 'SteelGrayDark')
            for u in (a + 0.3, e - 0.3): p.d.tijolo(u - 0.12, -6.4, z - 0.14, u + 0.12, 4.6, z, 'SteelGrayDark')
        listra(p.d, *sorted((s * 5.9, s * 11.4)), -76.0, -75.5, 4.61, 0.5)
    p.k.tijolo(-12.6, 4.6, -76.2, 12.6, 5.0, -75.3, 'Hazard')
    p.solido(-12.6, 4.6, -76.2, 12.6, 5.0, -75.3)
    for x, z in ((0, 11), (6.0, 24.4), (-5.4, 1.4), (16.8, -17.6), (-3.0, 19.4)): ventila(b, x, chao_, z, 0) if (x, z) != (0, 11) else None
    for x, z in ((-11, -34), (11, -34), (-11, -26)): ventila(p, x, teto_, z, 0, 1.7, 1.2)
    for x, z in ((-11.4, -61.6), (11.4, -61.6), (-10.6, -28.4), (4.6, -27.0)):
        claraboia(p, x, z)
        b.g.quad((x - 1.5, 5.985, z - 2.6), (x + 1.5, 5.985, z - 2.6), (x + 1.5, 5.985, z + 2.6), (x - 1.5, 5.985, z + 2.6), 'LabWhite')
    for x, z in ((-13.2, -34.6), (13.0, -36.0), (-14.0, -53.6)): exaustor(p, x, teto_, z, 0.8, 1.5)
    q = 15.9
    for x0, x1, z0, z1 in ((-q, q, -73.0, -72.85), (-q, q, -21.5, -21.35), (-q, -q + 0.15, -73, -21.35), (q - 0.15, q, -73, -21.35)): fita_chao(p.d, x0, x1, z0, z1, teto_ + 0.012)
    for x, z, t in ((0, -65.6, '33'), (0, -30.2, 'N')):
        with p.frame(x, teto_ + 0.012, z, 180, -90): escrita(p, t, 0, 0, 0, 0, 4.2 if t == '33' else 2.2, 'EyeWhite')


def claraboia(b, x, z, w=1.6, d=2.8, h=0.75):
    b.k.tijolo(x - w - 0.2, teto_, z - d - 0.2, x + w + 0.2, teto_ + 0.35, z + d + 0.2, 'ConcreteDark', sem='b')
    for s in (-1, 1): vira(b.k, [(x + s * w, teto_ + 0.35, z - d), (x + s * w, teto_ + 0.35, z + d), (x, teto_ + 0.35 + h, z + d), (x, teto_ + 0.35 + h, z - d)], 'Glass', (s, 1, 0))
    for s in (-1, 1): vira(b.k, [(x - w, teto_ + 0.35, z + s * d), (x + w, teto_ + 0.35, z + s * d), (x, teto_ + 0.35 + h, z + s * d)], 'MetalPlateDark', (0, 0, s))
    for i in range(6):
        v = z - d + 2 * d * i / 5
        for s in (-1, 1): b.d.tube((x + s * w, teto_ + 0.36, v), (x, teto_ + 0.36 + h, v), 0.04, None, 4, 'SteelGrayDark', (False, False))
    b.casco([(x + u, y, z + v) for v in (-d - 0.2, d + 0.2) for u, y in ((-w - 0.2, teto_), (w + 0.2, teto_), (-w, teto_ + 0.4), (w, teto_ + 0.4), (0, teto_ + 0.4 + h))])


def interior_doca(o, c):
    b = bloco(c.salas['doca'].bloco)
    for x0, x1 in ((-5.95, -5.5), (5.5, 5.95)):
        for z0, z1 in ((-66.9, -46), (-41.9, -37.6), (-35.4, -24.6)) if x0 < 0 else ((-72.8, -58), (-53.9, -37.04), (-29.9, -24.6)): listra(b.d, x0, x1, z0, z1, baixo + 0.012, 0.55)
    listra(b.d, -5.5, 5.5, -24.6, -24.15, baixo + 0.012, 0.55)
    for z in (-69, -61.5, -54, -46.5, -39, -31.5, -24.6):
        for s in (-1, 1):
            a, e = sorted((s * 13.55, s * 14))
            b.k.tijolo(a, 0.2, z - 0.35, e, 6, z + 0.35, 'ConcreteDark', sem='bc')
            b.solido(a, 0.2, z - 0.35, e, 6, z + 0.35)
        b.k.tijolo(-13.55, 5.25, z - 0.3, 13.55, 6, z + 0.3, 'ConcreteDark', sem='ce')
    for s in (-1, 1):
        b.k.tijolo(s * 8.6 - 0.16, 4.75, -72.7, s * 8.6 + 0.16, 5.25, -22.0, 'Hazard')
        for x, y, r, cor in ((13.44, 4.5, 0.12, 'CopperWorn'), (13.48, 4.15, 0.08, 'HullRed'), (13.5, 3.9, 0.06, 'LabTeal')): cano_teto(b, [(s * x, y, -72.6), (s * x, y, -22.1)], r, cor, 5)
    z = -57.5
    b.k.tijolo(-8.9, 4.85, z - 0.9, 8.9, 5.2, z - 0.55, 'MechaYellow'), b.k.tijolo(-8.9, 4.85, z + 0.55, 8.9, 5.2, z + 0.9, 'MechaYellow')
    for s in (-1, 1): b.k.tijolo(s * 8.6 - 0.34, 4.58, z - 1.25, s * 8.6 + 0.34, 5.12, z + 1.25, 'SteelGrayDark')
    b.k.box((3.4, 5.0, z), (1.6, 0.7, 1.7), 'SteelGrayDark', bevel=0.05)
    for u in (-0.2, 0.2): b.d.tube((3.4 + u, 4.7, z), (3.4 + u, 2.4, z), 0.025, None, 4, 'MetalDark')
    b.k.box((3.4, 2.25, z), (0.6, 0.45, 0.3), 'MechaYellow', bevel=0.04)
    b.d.tube((3.4, 2.05, z), (3.4, 1.7, z), 0.06, None, 6, 'SteelGrayDark')
    for z, t in ((-64, 'A'), (-52.4, 'B'), (-32, 'C')):
        escrita(b, t + '1', -13.988, 2.4, z, 90, 1.5, 'Hazard')
        escrita(b, t + '2', 13.988, 2.4, z, -90, 1.5, 'Hazard')
    escrita(b, 'SEGURANÇA EM PRIMEIRO LUGAR', 0, 4.75, -21.91, 180, 0.42, 'HullRed')
    escrita(b, 'PAIOL', 7.0, -0.95, -21.91, 180, 0.4, 'Hazard')
    for z in (-66, -52, -38, -27):
        for s in (-1, 1): b.marca('luz', 'PlasterCream', s * 6.4, 3.3, z, 0, 15, 1.7, 1.5)


def interior_subsolo(o, c):
    s = c.salas
    y, h = baixo, 2.8
    b = bloco(s['tunel'].bloco)
    nervuras(b, 8.4, 11.6, -20.4, 21.2, y, h, 3.2, ((-16.6, -13.2), (6.0, 8.0), (9.4, 12.2)))
    for x, r, cor in ((8.62, 0.07, 'CopperWorn'), (8.8, 0.05, 'HullRed'), (11.36, 0.08, 'LabTeal')): cano_teto(b, [(x, -0.55 - r, -20.3), (x, -0.55 - r, 21.1)], r, cor, 4)
    for x in (9.0, 11.0): fita_chao(b.d, x - 0.05, x + 0.05, -20.3, 21.0, y + 0.012)
    for z, t, g, x in ((-17.6, 'COMANDO', -90, 11.588), (4.0, 'PAIOL', 90, 8.412), (3.6, 'BOMBAS', -90, 11.588)): escrita(b, t, x, -1.35, z, g, 0.34, 'Hazard')
    b = bloco(s['tunel_c'].bloco)
    nervuras(b, -14.2, -11.0, 1.0, 31.4, y, h, 3.2, ((9.4, 12.2), (23.4, 25.8), (27.6, 29.6)))
    for x, r, cor in ((-13.98, 0.07, 'CopperWorn'), (-11.24, 0.08, 'LabTeal')): cano_teto(b, [(x, -0.68, 1.1), (x, -0.68, 31.3)], r, cor, 4)
    escrita(b, 'ACESSO RESTRITO', -11.012, -0.95, 24.6, -90, 0.3, 'HullRed')
    escrita(b, 'SAÍDA', -14.188, -1.4, 21.8, 90, 0.34, 'LightBladeGreen')
    b = bloco(s['tunel_l'].bloco)
    nervuras(b, 12.0, 19.6, -16.4, -13.4, y, h, 2.4)
    b = bloco(s['paiol'].bloco)
    for x in (-4.6, 2.0):
        for z in (8.2, 13.4):
            for q in range(4):
                with b.frame(x, 0, z, q * 90): listra_v(b, 0, 0.356, y + 0.02, y + 0.92, 0.68)
        b.k.tijolo(x - 0.25, -0.75, 4.0, x + 0.25, -0.4, 17.6, 'ConcreteDark', sem='c')
    for x0, x1, z0, z1 in ((-10.4, 7.8, 9.5, 9.62), (-10.4, 7.8, 12.0, 12.12)): fita_chao(b.d, x0, x1, z0, z1, y + 0.012)
    b = bloco(s['segura'].bloco)
    for x in (-7.4, -1.2): b.k.tijolo(x - 0.25, -0.75, 21.0, x + 0.25, -0.4, 31.4, 'MetalPlateDark', sem='c')
    escrita(b, 'RESERVA DE GUERRA', 1.988, -1.0, 25.0, -90, 0.34, 'Hazard')
    b = bloco(s['bombas'].bloco)
    for z in (2.1, 11.9): cano_teto(b, [(12.1, -0.75, z), (20.9, -0.75, z)], 0.1, 'LabTeal', 2)


def rampa(o):
    b = bloco('rampa')
    x0, x1, z0, z1 = 47.6, 56.4, -23.6, -46.0
    k = 0.29
    h = lambda z: min(0.06, 0.06 - (z0 - z) * k)
    n = 7
    for i in range(n):
        a, e = z0 + (z1 - z0) * i / n, z0 + (z1 - z0) * (i + 1) / n
        cor = 'Concrete' if h(e) > agua_ + 0.4 else 'ConcreteDark'
        vira(b.k, [(x0, h(a), a), (x1, h(a), a), (x1, h(e), e), (x0, h(e), e)], cor, (0, 1, 0.2))
        for x, f in ((x0, -1), (x1, 1)): vira(b.k, [(x, h(a), a), (x, h(e), e), (x, fundo_, e), (x, fundo_, a)], 'ConcreteDark', (f, 0, 0))
        for x in (x0 + 0.02, x1 - 0.32):
            vira(b.d, [(x, h(a) + 0.013, a), (x + 0.3, h(a) + 0.013, a), (x + 0.3, h(e) + 0.013, e), (x, h(e) + 0.013, e)], 'Hazard', (0, 1, 0))
    m = 26
    for i in range(m):
        a = z0 - 0.5 + (z1 - z0) * i / m
        if h(a) > -7: vira(b.d, [(x0 + 0.6, h(a) + 0.02, a), (x1 - 0.6, h(a) + 0.02, a), (x1 - 0.6, h(a - 0.12) + 0.02, a - 0.12), (x0 + 0.6, h(a - 0.12) + 0.02, a - 0.12)], 'ConcreteDark', (0, 1, 0))
    vira(b.k, [(x0, h(z1), z1), (x1, h(z1), z1), (x1, fundo_, z1), (x0, fundo_, z1)], 'ConcreteDark', (0, 0, -1))
    b.casco([(x, y, z) for x in (x0, x1) for z in (z0, z1) for y in (fundo_, h(z))])
    b.casco([(x, y, z) for x in (x0, x1) for z in (z0, -20.4) for y in (-1, 0.06)])
    b.k.quad((x0, 0.06, z0), (x0, 0.06, -20.2), (x1, 0.06, -20.2), (x1, 0.06, z0), 'Concrete')


def caminhos(o, q, f):
    chao = Chao(o, raio=2.4)
    chao.rua([(0, 72), (0, 36.9)], 8, faixa='centro')
    for s in (-1, 1):
        chao.calcada([(s * 4.55, 69.2), (s * 4.55, 36.9)], 1.3, 'cimento', ponta='redonda', solta=(0,), nome='calcada da entrada')
        chao.risca([(s * 3.75, 71.9), (s * 3.75, 37.6)], 0.14)
    chao.portao(0, 72, 0, 8)
    chao.praca((46, 61, -20.2, 2.4), 'concreto', alto=0.1, nome='patio da rampa', tons=('Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'Concrete', 'ConcreteDark'))
    liso = dict(piso='cimento', alto=0.1)
    chao.calcada([(-28.8, -5), (-61.8, -5), (-61.8, 12.3), (-57.6, 12.3)], 2.0, solta=(1,), **liso)
    chao.liga(q, 'corredor0', 'o', 5.3, ate=(-61.8, 12.3), **liso)
    chao.liga(q, 'refeitorio', 's', -12.4, **liso)
    chao.liga((-58.8, 2.9, 180, 1.6), **liso)
    chao.calcada([(-34.6, -5), (-34.6, -20.4)], 2.2, **liso)
    chao.calcada([(-49.8, -16.1), (-34.6, -16.1)], 1.8, solta=(0,), **liso)
    chao.calcada([(49.4, 26.2), (49.4, 2.2)], 2.2, solta=(0,), **liso)
    chao.liga(f, 'hangar', 'l', 0, ate=(49.6, 25), **liso)
    chao.liga((57.9, 14.6, 180, 1.5), **liso)
    chao.praca((-58.6, -36.0, 15.6, 26.4), 'terra', raio=2.5, nome='treino')
    chao.praca((-41.4, 39.4, 5.6), 'terra', nome='barracas')
    chao.trilha([(-28.8, 33.4), (-36.5, 33.0), (-47.4, 29.9)], 2.0, solta=(1,))
    chao.trilha([(-41.4, 36.0), (-41.0, 31.6)], 1.8)
    chao.trilha([(43.0, 36.8), (45.2, 41.4), (49.65, 46.2), (54.6, 50.6)], 2.0, solta=(1,))
    return chao


def base():
    o = Obra('base_naval', 'ILHA/', 'Base Naval')
    o.agua, o.alcance = agua_, 90
    o.chao = lambda x, z: 0.0 if z > -24 else -8.7
    o.cova(6.0, 4.0, 31.5, 28.6, -4.1, 2.0)
    c = o.corpo('base', 0, 0, 0, fora=[(1.2, 'nav_base'), (None, 'nav_muro')], te=0.5, moderno=True)
    terreo(c)
    doca(c)
    torre_o(c)
    subsolo(c)
    comando(c)
    submarino(o)
    q, f = quartel(o), oficina(o)
    portaria(o)
    radar(o)
    caminhos(o, q, f)
    mobilia_base(o, c)
    muralha(o, 'muro_n1', (-11.4, 64), (-34, 64))
    muralha(o, 'muro_n2', (34, 64), (11.4, 64))
    muralha(o, 'muro_no', (-34, 64), (-64, 30))
    muralha(o, 'muro_ne', (64, 30), (34, 64), abre=(20, 23.4))
    muralha(o, 'muro_o', (-64, 30), (-64, -27.7), mergulha=(40.0, 57.7, fundo_))
    muralha(o, 'muro_l', (64, -27.7), (64, 30), mergulha=(0.0, 17.7, fundo_))
    guarita(o, 'guarita_1', -58, 29, 0, numero='1')
    guarita(o, 'guarita_2', 57, 25, 90, numero='2')
    guarita(o, 'guarita_3', -60, -17, 0, numero='3')
    o.depois += [lambda: pintura(o, c), lambda: interior_doca(o, c), lambda: interior_subsolo(o, c), lambda: rampa(o)]
    refletores(o, None, (-63.7, 3.2, 12.0, 90), (-63.7, 3.2, -8.0, 90), (63.7, 3.2, 10.0, -90), (63.7, 3.2, -14.0, -90), (-22.0, 3.2, 63.7, 180), (22.0, 3.2, 63.7, 180))
    alivia(o)
    sitio(o, 'nivelado', 72, 16)
    mar(o, 24, 128, 4.5, agua_, 180)
    ronda(o, *[(x, 0.1, z) for x, z in ((0, 58), (0, 48), (0, 38), (2, 28), (2, 18), (2, 8), (2, -2), (-10, -2), (18, 12), (18, 22), (18, 32), (-22, 34))])
    for x, z, w, d, cor in ((0, -47, 34, 54, 'ConcreteDark'), (32, -14, 23, 19, 'MetalPlateDark'), (-42, 7, 29, 14, 'MetalPlate'), (34, 25, 24, 17, 'MetalPlateDark'), (0, 64, 22, 8, 'ConcreteDark')): o.ponto(None, 'marca', cor, x, 0, z, 0, w, 0, d)
    o.vistas += [('chegada', (3, 1.8, 92), (0, 4, 60), 18), ('patio', (-3.2, 1.9, 34), (6, 4.4, -12), 15), ('patio_oeste', (-10, 1.9, 9), (-46, 3.4, 9), 16), ('treino', (-34, 1.9, 27), (-56, 1.6, 20), 16), ('helices', (4.6, 1.9, -23.4), (-0.4, -1.4, -30), 14), ('do_mar', (30, -2.6, -130), (0, 3, -60), 22), ('portal', (0, -3.0, -92), (0, 0, -60), 20), ('doca_norte', (6.5, 1.9, -23.2), (-1, -0.6, -50), 14), ('doca_sul', (-11.6, 1.9, -71.4), (2, -0.5, -40), 14), ('sub_convés'.replace('é', 'e'), (1.8, 1.9, -62), (-0.5, 1.4, -40), 14), ('doca_baixo', (-8.2, -1.5, -40.5), (0, -1.6, -28), 14), ('heliponto', (15, 10, -24), (-4, 8.6, -50), 16), ('do_comando', (22, 13.6, -22), (-6, 7, -50), 16), ('lancha', (-24, 1.8, -25.5), (-37, -2.6, -39), 18), ('alto_60', (60, 26, 60), (0, 0, -10), 18), ('alto_200', (120, 60, -170), (0, 0, -10), 30)]
    o.saque_nas_salas({'base/paiol': ('Military', 11), 'base/cmd_armas': ('Military', 6), 'base/casamata': ('Military', 3), 'base/segura': ('Military', 4), 'base/doca': ('Military', 8), 'base/crise': ('Office', 4), 'sub/torpedos': ('Military', 3), 'quartel/aloj_a': ('Bedroom', 5), 'base/cmd_radio': ('Office', 4), 'quartel/banho': ('Bathroom', 3), 'quartel/cozinha': ('Kitchen', 3), 'quartel/refeitorio': ('Living', 3), 'quartel/aloj_b': ('Bedroom', 4), 'portaria/ponte_alta': ('Military', 3), 'portaria/guarda_o': ('Office', 2), 'base/cmd_enfermaria': ('Pharmacy', 3), 'base/bombas': ('Tools', 4), 'oficina/hangar': ('Tools', 5)})
    o.termina()


if __name__ == '__main__' and 'base_naval' in args(): base()
