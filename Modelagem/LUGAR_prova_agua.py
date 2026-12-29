from LUGAR_ilha_campo_kit import *
from OFICINA_corrego import corrego


def prova_agua():
    o = Obra('prova_agua', 'PROVA/', 'Prova de agua')
    c = o.corpo('patamar', 0, 0, 0, fora='campo_pedra', te=0.4, moderno=True)
    alto = c.sala('alto', -9, 9, -14, -5.01, 4.0, ceu=True, piso='terra_batida', fundo=5.2)
    meio = c.sala('meio', -9, 9, -5, 4, 2.0, ceu=True, piso='terra_batida', fundo=3.2)
    c.parapeito(alto, 0.75, 0.4, cor='StoneBlock', lados='nlo')
    c.parapeito(meio, 0.75, 0.4, cor='StoneBlock', lados='nlo')
    c.escada('fora', 'meio', -6, 7.0, 's', 1.8, material='pedra', guarda='pedra')
    c.escada('meio', 'alto', -6, -2.0, 's', 1.8, material='pedra', guarda='pedra')
    corrego(o, [(2, 3.88, -11.5), (2, 3.88, -8.0), (4, 3.88, -8.0), (4, 3.88, -4.9), (4, 1.88, -3.4), (4, 1.88, -1.0), (1.5, 1.88, -1.0), (1.5, 1.88, 4.1), (1.5, 0.2, 5.6), (1.5, 0.2, 9.5), (5.5, 0.2, 9.5)], 1.2, corpo=c, travessias=((1.5, 1.88, 1.6, 90),))
    sitio(o, 'nivelado', 20, 8)
    portao(o, 0, 18, 0, 4)
    for x, z, y in ((-1, 6.5, 0), (-1.5, 0, 2), (0, -7, 4)): o.poe('lanterna_poste', x, z, 0, y=y)
    o.vistas += [('chegada', (7, 1.8, 15), (2, 1.6, 0)), ('queda', (-1.5, 3.6, 2.2), (4, 2.4, -4)), ('nascente', (5.0, 5.7, -6.2), (2, 4.2, -11.6)), ('leito', (1.5, 3.3, 3.6), (3, 1.9, -2)), ('bueiro', (3.0, 1.7, 12.5), (5.6, 0.2, 9.4)), ('alto', (9, 11, 13), (2, 1.5, -2))]
    o.termina()


prova_agua()
