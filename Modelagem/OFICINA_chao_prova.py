from OFICINA import *
from OFICINA_mapas import *
from OFICINA_chao import Chao


def casa(o, nome, x, z, yaw=0, y=0.0):
    c = o.corpo(nome, x, z, yaw, y=y, fora='reboco_creme', te=0.45)
    s = c.sala('sala', -4, 4, -3, 3, 0.2, 3.2, piso='tabua', parede='reboco_creme')
    c.soco(-4, 4, -3, 3)
    c.porta('sala', 'fora', 'n', 0, 1.4, 2.5)
    c.janela('sala', 's', 0, 1.6, 1.5)
    c.telhado(-4, 4, -3, 3, 3.9, 2.6, 'x', 'telha', 0.5)
    s.teto('lanterna_teto', 0, 0)
    return c


def plano():
    o = Obra('prova_chao', 'PROVA/', 'Prova do chao')
    a, b, d = casa(o, 'a', -14, 6, 90), casa(o, 'b', 16, 4, -90), casa(o, 'd', -16, -20, 0)
    chao = Chao(o)
    chao.rua([(0, 40), (0, 10), (6, -10), (4, -36)], 6, calcada=2.2, faixa='centro')
    chao.rua([(0, 14), (-20, 18), (-38, 16)], 5, calcada=1.8, solta=(1,))
    chao.rua([(3, -4), (40, -8)], 5, solta=(1,))
    chao.portao(0, 40, 0, 6)
    chao.chega(4, -36, 2)
    praca = chao.praca((22, -26, 7), 'laje', nome='praca')
    chao.canteiro((22, -26, 2.2))
    chao.calcada([(5, -20), (16, -24)], 2.6, 'faixas_praia', curva=4)
    quadra = chao.quadra(24, 22, 10.97, 23.77, 20, linhas=[[(-4.1, -11.9), (-4.1, 11.9)], [(4.1, -11.9), (4.1, 11.9)], [(-5.4, -11.8), (5.4, -11.8)], [(-5.4, 11.8), (5.4, 11.8)]])
    chao.calcada([(0, 30), (12, 32), (20, 26)], 2.2, 'xadrez_praia', curva=5)
    chao.trilha([(-8, 16.5), (-12, 28), (-24, 34)], 1.8, solta=(1,))
    chao.rua([(-36, -4), (-20, -8), (4, -16)], 4.4, 'estrada_terra', solta=(0,))
    chao.praca((8, 14, -36, -30), 'deque')
    for c in (a, b, d): chao.liga(c, 'sala', 'n', 0)
    chao.pedestre(0, 26, 6)
    sitio(o, 'nivelado')
    o.vistas += [('cima', (0, 62, 1), (0, 0, 0)), ('cruz', (9, 4, 24), (-3, 0, 12)), ('cruz2', (-10, 7, 2), (3, 0, 15)), ('praca', (12, 5, -18), (22, 0, -26)), ('quadra', (8, 4, 34), (20, 0, 25)), ('terra', (-22, 3, 0), (-8, 0, -12)), ('porta', (-6, 2, 9), (-10, 0.5, 6)), ('ponta', (4, 2, 43), (0, 0, 36))]
    o.termina()


def morro():
    o = Obra('prova_morro', 'PROVA/', 'Prova do morro')
    a = casa(o, 'a', 13, 3, -90, 4.0)
    chao = Chao(o, guarda='muro')
    chao.rua([(-6, 0.0, 44), (-6, 0.0, 34), (4, 2.0, 16), (4, 4.0, 0), (-4, 6.0, -16)], 5.0, 'paralelepipedo', calcada=1.2, piso_calcada='laje', curva=8)
    chao.portao(-6, 44, 0, 5)
    chao.praca((-16, 2, -34, -16), 'laje', y=6.0)
    chao.praca((-20, -10, 4, 14), 'laje_rasa', y=2.0, nome='de baixo')
    chao.escada([(-15, 2.06, 4), (-15, 6.16, -6), (-15, 6.16, -8)], 2.6, muro=0.7)
    chao.praca((-18, -12, -17, -8), 'laje', y=6.0, nome='largo da escada')
    chao.calcada([(-10.5, 2.0, 9), (3, 2.6, 11)], 2.0, 'laje')
    chao.liga(a, 'sala', 'n', 0, piso='laje')
    chao.relevo(56, mais=[(7, 20, -2, 8, 4.0)])
    sitio(o, 'nivelado', 52, 12)
    o.vistas += [('cima', (0, 62, 1), (0, 0, 0)), ('chega', (-8, 2, 48), (0, 3, 10)), ('escada', (-15, 3.8, 11), (-15, 5, -8)), ('escada2', (-24, 5, 6), (-14, 4, -6)), ('muro', (-14, 5, 24), (4, 3, 6)), ('muro2', (24, 6, -20), (0, 5, -8)), ('topo', (-3, 7.8, -14), (4, 3.4, 8)), ('porta', (3, 5.6, 6), (10, 4.5, 3))]
    o.termina()


if 'prova_morro' in args(): morro()
else: plano()
