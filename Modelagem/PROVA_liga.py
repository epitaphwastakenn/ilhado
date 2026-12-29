from OFICINA import *

o = Obra('prova_liga', 'ILHA/')
c = o.corpo('casa', 0, 0, fora='reboco', te=0.3)
s = c.sala('sala', -3, 3, -3, 3, 0.2, 3)
c.porta('sala', 'fora', 'n', 0)
c.telhado(-3, 3, -3, 3, 3.7, 1.5, 'x', 'telha', 1.2)


def faz():
    b = bloco('teste')
    print('PILAR', pilar_ate(o, b, 3.9, 0, 0, 0.2, 'WoodDark'))
    print('LIGA', estica(o, b, (3.5, 2.4, 0.0), (3.7, 2.6, 0.0), 0.05, 'WoodDark'))
    b.k.tijolo(-1.5, 1.0, 5.0, 1.5, 1.8, 5.1, 'White')
    escrita(b, 'LETREIRO', 0, 1.6, 5.115, 0, 0.6, 'ClothRed', 'g')
    escrita(b, 'SÃO BENTO DO MAR', 0, 1.4, 4.985, 180, 0.6, 'ClothRed', 'g', placa=(3.0, 0.8))


o.depois.append(faz)
s.luz(0, 2.4, 0, 'TorchGlow', 8, 1.5)
o.termina()
