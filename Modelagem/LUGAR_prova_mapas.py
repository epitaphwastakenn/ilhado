from OFICINA import *
from OFICINA_mapas import *


def casa(o, x, z, yaw, nome='casa'):
    c = o.corpo(nome, x, z, yaw, fora='reboco_creme', te=0.45)
    sala = c.sala('sala', -5, 3, -4, 4, 0.2, 3.3, piso='tabua', parede='reboco_creme')
    copa = c.sala('copa', 3.35, 8.5, -4, 4, 0.2, 3.3, piso='lajota', parede='reboco')
    c.soco(-5, 8.5, -4, 4)
    c.porta('sala', 'fora', 'n', -1, 1.4, 2.5)
    c.porta('copa', 'fora', 'l', 1.5, 1.3, 2.5)
    c.abre('sala', 'copa', 'l', 1, 2.0, 2.6)
    for u in (-3.4, 1.5): c.janela('sala', 'n', u, 1.6, 1.5)
    c.janela('sala', 's', -1, 1.8, 1.5)
    c.janela('copa', 'n', 6, 1.6, 1.5)
    c.telhado(-5, 8.5, -4, 4, 4.0, 3.2, 'x', 'telha', 0.6)
    sala.teto('lanterna_teto', -1, 0)
    copa.teto('lanterna_teto', 6, 0)
    sala.canto('armario', 'so')
    copa.encosta('pia_pedra', 's', 6)
    return c, sala, copa


def vila():
    o = Obra('prova_vila', 'PROVA/', 'Lugar de prova')
    c, sala, copa = casa(o, 0, -6, 0)
    sala.caixa_saque('mercado', 'o', 1)
    copa.caixa_saque('militar', 's', 4.6)
    c2, sala2, copa2 = casa(o, -17, 8, 90, 'casa2')
    sala2.caixa_saque('farmacia', 'o', 1)
    sala.posto(0.5, -2, 0, 'guarda')
    o.posto(10, 12, 0, 'guarda')
    o.posto(-6, 14, 0, 'bicho')
    o.calcada([(0, 30), (0, 14), (0, 4)], 4)
    o.calcada([(30, 4), (14, 4), (0, 4)], 3)
    for x, z in ((4, 22), (-4, 10), (18, 7)): o.poe('lanterna_poste', x, z)
    sitio(o, 'nivelado')
    portao(o, 0, 30, 0, 6)
    portao(o, 30, 4, 90, 0, 'lado')
    ronda(o, (0, 0, 26), (0, 0, 16), (2, 0, 6), (12, 0, 5), (22, 0, 4), (12, 0, 14))
    veiculo(o, 'carro', 8, 18, 30)
    bomba(o, 14, 1, 14)
    o.ponto(None, 'som', 'GeneratorBigLoop', 0, 2, 0, 0, 20, 0.5)
    espelha(o)
    o.termina()


def porto():
    o = Obra('prova_porto', 'PROVA/', 'Porto de prova')
    o.agua = -2.2
    o.chao = lambda x, z: 0.0 if z > -26 else -8.2
    c, sala, copa = casa(o, 0, 4, 0)
    cais = o.corpo('cais', 0, 0, 0, fora='concreto', te=0.5, alto=True)
    cais.solido(-36, 36, -34, -22, -9, 0.1, 'Concrete', fora=True)
    cais.solido(-3, 3, -58, -34, -0.6, 0.1, 'PlankDark', fora=True)
    for z in (-40, -48, -56):
        for x in (-2.6, 2.2): cais.solido(x, x + 0.4, z, z + 0.4, -9, -0.6, 'WoodDark', fora=True)
    cais.solido(8, 30, -52, -44, -8, 1.6, 'MetalPlateDark', fora=True)
    sala.caixa_saque('ferramentas', 'o', 1)
    o.posto(-10, -14, 0, 'guarda')
    o.calcada([(0, 44), (0, 24), (0, 12)], 4)
    sitio(o, 'nivelado', 48, 16)
    mar(o, 30, 76, 6, -2.2, 180)
    portao(o, 0, 44, 0, 7)
    veiculo(o, 'carro', 12, 20, 30)
    o.termina()


for nome in args():
    if nome in ('prova_vila', 'prova_porto'): globals()[nome[6:]]()
