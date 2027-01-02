from OFICINA import *
from OFICINA_mapas import *
from OFICINA_acervo_tundra import *


def casinha(o, nome, x, z, yaw, fora, telha, dentro, piso, madeira=False, **op):
    c = o.corpo(nome, x, z, yaw, fora=fora, te=0.45)
    s = c.sala('sala', -3.2, 3.2, -3, 3, 0.2, 3.3, piso=piso, parede=dentro)
    c.soco(-3.2, 3.2, -3, 3)
    c.porta('sala', 'fora', 'n', -1.4, 1.4, 2.5)
    c.janela('sala', 'n', 1.4, 1.5, 1.4)
    c.janela('sala', 'l', 0, 1.5, 1.4)
    c.janela('sala', 'o', 0, 1.5, 1.4)
    c.telhado(-3.2, 3.2, -3, 3, 4.0, 2.8, 'x', telha, 0.6)
    s.teto('lanterna_teto', 0, 0)
    return c, s


def prova():
    o = Obra('prova_tundra', 'TUNDRA/', 'Prova do frio')
    lista = (('tora', 'ardosia', 'tora', 'tabua'), ('tabua_vermelha', 'escama', 'nogueira', 'nogueira'), ('tabua_amarela', 'grama', 'vinho', 'nogueira'), ([(1.4, 'pedra_escura_neve'), (None, 'pedra_neve')], 'ardosia', 'marmore', 'xadrez_nobre'), ([(1.45, 'modulo_laranja'), (None, 'modulo_branco')], 'telha', 'modulo_faixa', 'vinil_rede'), ('tora_escura', 'escama_vermelha', 'marmore_negro', 'xadrez_nobre'))
    for i, q in enumerate(lista): casinha(o, 'casa%d' % i, (i % 3 - 1) * 11, -5 if i < 3 else 9, 0, *q)
    m = o.corpo('muro', 0, 18, 0, fora='castelo', te=0.5)
    m.solido(-14, -4, -0.3, 0.3, 0, 1.4, 'CastleStone')
    m.solido(4, 14, -0.3, 0.3, 0, 1.4, 'CastleStone')
    t = m.sala('terraco', -3, 3, 4, 8, 1.6, 3, piso='patio', ceu=True)
    m.parapeito(t, 1.0, 0.35, 1.1)
    m.guardas.append(('madeira', [[(6, 0, 4), (12, 0, 4)]]))
    neva(o, degelo=0.0 if '-cheio' in args() else 0.36)

    def solto():
        b = bloco('verde_solto')
        monte_neve(b, 2.8, 0, 14, 1.1, 0.75, 2)
        beira_neve(b, [(-14, 0, 2), (0, 0, 2.6), (14, 0, 2)], 0.9, 0.9, 0.5, semente=3)
        b.k.tijolo(-1, 0, 14, 0, 0.8, 15, 'WoodDark')
        neve_em(b, -0.5, 0.8, 14.5, 1, 1, 0.16)
    o.depois.append(solto)
    o.vistas.append(('geral', (24, 12, 34), (0, 2, 4)))
    o.vistas.append(('tora', (-15, 3.2, 4), (-11, 2.6, -3)))
    o.vistas.append(('beiral', (-7.6, 2.2, 1.5), (-9.5, 4.0, -2)))
    o.vistas.append(('vermelha', (4, 3, 4), (0, 2.6, -3)))
    o.vistas.append(('grama', (15, 4.4, 5), (11, 3.6, -3)))
    o.vistas.append(('pedra', (-15.5, 3, 18), (-11, 2.4, 11)))
    o.vistas.append(('modulo', (3.6, 2.6, 17.4), (0, 2.4, 11)))
    o.vistas.append(('oitao', (-21, 3.4, 2), (-15, 4, -5)))
    o.vistas.append(('oitao_v', (20, 3.4, 1), (14, 4, -5)))
    o.vistas.append(('muro', (8, 3.4, 26), (3, 1.2, 20)))
    o.termina()


if args(): prova()
