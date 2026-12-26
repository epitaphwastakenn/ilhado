from ABISMO_kit import *

comeca()
b = bloco('t')
muro(b, (-8, 0), (8, 0), 0, 12, 1.0, [(8, 6, 4, 10, 'rosacea'), (2.4, 1.6, 2, 8, 'vitral')], fora='castelo', dentro='nave', fecha=(True, True))
fecha('t', exporta=False)
acende_materiais()
chao_foto()
ambiente('estudio')
foto('kit/r0', (3, 5, 14), (0, 6.5, 0), 28)
foto('kit/r1', (-4, 5, -14), (0, 6.5, 0), 28)
