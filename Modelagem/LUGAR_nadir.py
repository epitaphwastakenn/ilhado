from NADIR_pecas import *
from OFICINA_rocha import *
from LUGAR_mer_kit import viga_i

metal = dict(folha='metal')
limpa = dict(folha='limpa')
sobe, fundo_mina = 4.3, -5.3
interno = dict(parede='nadir_dentro', piso='nadir', teto='PlasterWhite')
cru = dict(parede='concreto', piso='concreto', teto='ConcreteDark')
azul_, teal, ocre, verde = 'ClothBlue', 'LabTeal', 'Hazard', 'PlasterMint'


def estrutura(o, c):
    s = {}
    s['mina'] = c.sala('mina', -12, 12, -12, 8, fundo_mina, 5.0, piso='batido', parede='rocha_lisa', teto='CavernRockDark')
    s['galeria'] = c.sala('galeria', -20, 20, -21, -12.6, fundo_mina, 4.6, piso='batido', parede='rocha_lisa', teto='CavernRockDark')
    s['refugio'] = c.sala('refugio', 12.6, 20, -12.1, -3, fundo_mina, 3.6, piso='concreto', parede='rocha_lisa', teto='RockDark')
    s['lampisteria'] = c.sala('lampisteria', -20, -12.6, -12.1, -3, fundo_mina, 3.6, piso='batido', parede='rocha_lisa', teto='CavernRockDark')
    s['acordo'] = c.sala('acordo', -6.5, 6.5, -31, -21.5, fundo_mina, 4.4, piso='nobre', parede='rocha_lisa', teto='CavernRockDark')
    s['saguao'] = c.sala('saguao', -8, 8, 12.4, 21.6, 0.2, 3.6, **interno)
    s['atrio'] = c.sala('atrio', -12, 12, -12, 12, 0.2, 10.0, **interno)
    s['corr_o'] = c.sala('corr_o', -31, -12.4, -1.5, 1.5, 0.2, 3.6, **interno)
    s['corr_l'] = c.sala('corr_l', 12.4, 31, -1.5, 1.5, 0.2, 3.6, **interno)
    s['enfermaria'] = c.sala('enfermaria', -20.3, -12.4, 1.9, 12, 0.2, 3.6, piso='vinil_lab', parede='azulejo', teto='PlasterWhite')
    s['refeitorio'] = c.sala('refeitorio', -31, -20.7, 1.9, 12, 0.2, 3.6, **dict(interno, piso='vinil_dorm'))
    s['vestiario'] = c.sala('vestiario', -31, -22, -12, -1.9, 0.2, 3.6, piso='vinil_lab', parede='azulejo', teto='PlasterWhite')
    s['maquinas'] = c.sala('maquinas', -21.6, -12.4, -12, -1.9, 0.2, 3.6, **cru)
    s['lab_lume'] = c.sala('lab_lume', 12.4, 21.4, 1.9, 12, 0.2, 3.6, piso='vinil_lab', parede='azulejo', teto='PlasterWhite')
    s['lab_amostras'] = c.sala('lab_amostras', 21.8, 31, 1.9, 12, 0.2, 3.6, piso='vinil_lab', parede='azulejo', teto='PlasterWhite')
    s['limpa_4'] = c.sala('limpa_4', 12.4, 22, -12, -1.9, 0.2, 3.6, piso='vinil_lab', parede='azulejo', teto='PlasterWhite')
    s['servidores'] = c.sala('servidores', 22.4, 31, -12, -1.9, 0.2, 3.6, **interno)
    s['doca'] = c.sala('doca', -25, 4, -24, -12.4, 0.2, 3.6, **cru)
    s['armazem'] = c.sala('armazem', 4.4, 25, -24, -12.4, 0.2, 3.6, **cru)
    s['patio'] = c.sala('patio', -25, 25, -37.5, -24.5, 0.2, 10, ceu=True, piso='concreto')
    s['corr_o2'] = c.sala('corr_o2', -31, -12.4, -1.5, 1.5, sobe, 3.6, **interno)
    s['corr_l2'] = c.sala('corr_l2', 12.4, 31, -1.5, 1.5, sobe, 3.6, **interno)
    s['dormitorio'] = c.sala('dormitorio', -31, -21.9, 1.9, 12, sobe, 3.6, **dict(interno, piso='vinil_dorm'))
    s['estar'] = c.sala('estar', -21.5, -12.4, 1.9, 12, sobe, 3.6, **dict(interno, piso='vinil_dorm'))
    s['dormitorio_2'] = c.sala('dormitorio_2', -31, -21.9, -12, -1.9, sobe, 3.6, **dict(interno, piso='vinil_dorm'))
    s['banheiro'] = c.sala('banheiro', -21.5, -12.4, -12, -1.9, sobe, 3.6, piso='vinil_lab', parede='azulejo', teto='PlasterWhite')
    s['catalogo'] = c.sala('catalogo', 12.4, 21.9, 1.9, 12, sobe, 3.6, **interno)
    s['direcao'] = c.sala('direcao', 22.3, 31, 1.9, 12, sobe, 3.6, **interno)
    s['sala_11'] = c.sala('sala_11', 12.4, 20, -12, -1.9, sobe, 3.6, **interno)
    s['radio'] = c.sala('radio', 20.4, 31, -12, -1.9, sobe, 3.6, **interno)
    s['controle'] = c.sala('controle', -9, 9, -20, -12.4, sobe, 3.6, **interno)
    for nome, x0, x1, z0, z1 in (('mezz_n', -12, 12, 9, 12), ('mezz_s', -12, 12, -12, -9), ('mezz_o', -12, -9, -9, 9), ('mezz_l', 9, 12, -9, 9)):
        c.solido(x0, x1, z0, z1, 3.8, sobe, 'FloorTile')
        s[nome] = c.sala(nome, x0, x1, z0, z1, sobe, 3, ceu=True, interno=True, piso='nadir', parede='nadir_dentro')
        s[nome].bloco = s['atrio'].bloco
    s['terraco_n'] = c.sala('terraco_n', -8.5, 8.5, 12.5, 22.1, sobe, ceu=True, piso='concreto')
    s['terraco_s'] = c.sala('terraco_s', -25.5, 25.5, -24.5, -20.5, sobe, ceu=True, piso='concreto')
    s['terraco_so'] = c.sala('terraco_so', -25.5, -9.5, -20.5, -12.5, sobe, ceu=True, piso='concreto')
    s['terraco_sl'] = c.sala('terraco_sl', 9.5, 25.5, -20.5, -12.5, sobe, ceu=True, piso='concreto')
    s['terraco_o'] = c.sala('terraco_o', -36, -31.5, -4, 4, sobe, ceu=True, piso='concreto')
    s['terraco_l'] = c.sala('terraco_l', 31.5, 36, -4, 4, sobe, ceu=True, piso='concreto')
    for n in ('terraco_n', 'terraco_s', 'terraco_so', 'terraco_sl', 'terraco_o', 'terraco_l'): c.parapeito(s[n], 1.05, 0.25)
    return s


def vaos(c):
    c.porta('saguao', 'fora', 'n', 0, 2.2, 2.7, **metal)
    for u in (-5, 5): c.janela('saguao', 'n', u, 3.4, 2.2, 0.6)
    c.janela('saguao', 'o', 17, 3.4, 1.7, 0.95)
    c.abre('saguao', 'atrio', 's', 0, 5.0, 3.1, 'porta')
    c.abre('atrio', 'corr_o', 'o', 0, 2.4, 2.9, 'porta')
    c.abre('atrio', 'corr_l', 'l', 0, 2.4, 2.9, 'porta')
    c.abre('atrio', 'doca', 's', -1.5, 3.0, 2.9, 'porta')
    c.porta('atrio', 'armazem', 's', 8.4, 2.0, 2.6, **metal)
    c.porta('corr_o', 'fora', 'o', 0, 2.0, 2.6, **metal)
    c.porta('corr_l', 'fora', 'l', 0, 2.0, 2.6, **metal)
    c.porta('atrio', 'enfermaria', 'o', 10.2, 1.4, 2.5, **limpa)
    c.porta('enfermaria', 'corr_o', 's', -14.4, 1.4, 2.5, **limpa)
    c.janela('enfermaria', 's', -18.2, 2.6, 1.4, 1.0, para='corr_o')
    for u in (-18.3, -14.6): c.janela('enfermaria', 'n', u, 2.0, 1.5, 1.05)
    c.abre('refeitorio', 'corr_o', 's', -26, 2.2, 2.7, 'porta')
    c.porta('refeitorio', 'fora', 'n', -23, 1.6, 2.6, **metal)
    c.janela('refeitorio', 'n', -27.6, 3.4, 1.7, 0.95)
    c.porta('vestiario', 'corr_o', 'n', -29, 1.4, 2.5, **metal)
    c.porta('vestiario', 'maquinas', 'l', -4.5, 1.4, 2.5, **metal)
    c.janela('vestiario', 'o', -5.0, 2.0, 0.9, 1.9)
    c.porta('maquinas', 'corr_o', 'n', -18.5, 2.0, 2.6, **metal)
    c.porta('maquinas', 'atrio', 'l', -10.4, 1.4, 2.5, **metal)
    c.janela('maquinas', 'n', -14.8, 2.4, 1.4, 1.0, para='corr_o')
    c.porta('lab_lume', 'atrio', 'o', 10.2, 1.4, 2.5, **metal)
    c.janela('lab_lume', 'o', 5.2, 4.0, 1.7, 0.95, para='atrio')
    c.porta('lab_lume', 'corr_l', 's', 19.6, 1.4, 2.5, **metal)
    c.janela('lab_lume', 's', 15.6, 3.6, 1.6, 0.95, para='corr_l')
    c.janela('lab_lume', 'n', 16.9, 3.4, 1.4, 1.3)
    c.porta('lab_amostras', 'lab_lume', 'o', 7, 1.4, 2.5, **metal)
    c.porta('lab_amostras', 'corr_l', 's', 28.4, 1.4, 2.5, **metal)
    c.janela('lab_amostras', 's', 24.6, 3.2, 1.6, 0.95, para='corr_l')
    c.janela('lab_amostras', 'n', 26.4, 3.4, 1.4, 1.3)
    c.janela('lab_amostras', 'l', 8.6, 2.6, 1.4, 1.3)
    c.abre('corr_l', 'limpa_4', 's', 14.9, 2.0, 2.6, 'vao')
    c.janela('limpa_4', 'n', 19.4, 2.6, 1.6, 0.95, para='corr_l')
    c.porta('servidores', 'corr_l', 'n', 24.2, 1.4, 2.5, **metal)
    c.porta('servidores', 'fora', 's', 28.6, 1.4, 2.5, **metal)
    c.janela('servidores', 'l', -7, 2.6, 1.5, 1.0)
    c.abre('doca', 'patio', 's', 0, 4.4, 3.2, 'porta')
    c.janela('doca', 's', -8, 2.4, 1.3, 1.3, para='patio')
    c.janela('doca', 'o', -17, 3.0, 1.3, 1.3)
    c.abre('doca', 'armazem', 'l', -21, 2.4, 2.8, 'porta')
    c.porta('armazem', 'patio', 's', 8, 2.0, 2.7, **metal)
    c.janela('armazem', 'l', -18, 3.0, 1.3, 1.3)
    c.abre('corr_o2', 'mezz_o', 'l', 0, 2.4, 2.8, 'porta')
    c.abre('corr_l2', 'mezz_l', 'o', 0, 2.4, 2.8, 'porta')
    c.porta('corr_o2', 'terraco_o', 'o', 0, 1.6, 2.6, **metal)
    c.porta('corr_l2', 'terraco_l', 'l', 0, 1.6, 2.6, **metal)
    c.porta('dormitorio', 'corr_o2', 's', -24, 1.4, 2.5, **metal)
    c.porta('dormitorio', 'estar', 'l', 9.8, 1.4, 2.5, **metal)
    for u in (-28.6, -24.4): c.janela('dormitorio', 'n', u, 2.4, 1.1, 1.95)
    c.janela('dormitorio', 'o', 7, 2.4, 1.5, 1.0)
    c.porta('estar', 'corr_o2', 's', -17, 1.4, 2.5, **metal)
    c.abre('estar', 'mezz_o', 'l', 6, 2.2, 2.7, 'porta')
    c.janela('estar', 'n', -17, 4.4, 1.7, 0.95)
    c.porta('dormitorio_2', 'corr_o2', 'n', -24, 1.4, 2.5, **metal)
    c.porta('dormitorio_2', 'banheiro', 'l', -4.4, 1.4, 2.5, **metal)
    for u in (-28.6, -24.4): c.janela('dormitorio_2', 's', u, 2.4, 1.1, 1.95)
    c.porta('banheiro', 'mezz_o', 'l', -6, 1.4, 2.5, **metal)
    c.janela('banheiro', 's', -17, 2.4, 0.8, 2.2)
    c.porta('catalogo', 'corr_l2', 's', 19.4, 1.4, 2.5, **metal)
    c.abre('catalogo', 'mezz_l', 'o', 6, 2.2, 2.7, 'porta')
    c.janela('catalogo', 'n', 17, 4.4, 1.7, 0.95)
    c.porta('direcao', 'corr_l2', 's', 25, 1.4, 2.5, **metal)
    c.porta('direcao', 'catalogo', 'o', 9.6, 1.4, 2.5, **metal)
    c.janela('direcao', 'n', 26.6, 4.4, 1.7, 0.95)
    c.janela('direcao', 'l', 7, 3.4, 1.7, 0.95)
    c.abre('corr_l2', 'sala_11', 's', 15.4, 2.0, 2.6, 'vao')
    c.janela('sala_11', 'o', -5.4, 3.2, 1.6, 0.95, para='mezz_l')
    c.porta('radio', 'corr_l2', 'n', 23, 1.4, 2.5, **metal)
    c.porta('radio', 'terraco_l', 'l', -2.9, 1.4, 2.5, **metal)
    c.janela('radio', 's', 25.6, 4.4, 1.7, 0.95)
    c.janela('radio', 'l', -8, 2.4, 1.6, 1.0)
    c.janela('controle', 'n', 0, 7.0, 1.9, 0.95, para='mezz_s')
    for u in (-6.6, 6.6): c.porta('controle', 'mezz_s', 'n', u, 1.4, 2.5, **metal)
    c.porta('controle', 'terraco_s', 's', 6, 1.6, 2.6, **metal)
    c.janela('controle', 's', -1.5, 5.0, 1.7, 0.95)
    c.porta('mezz_s', 'terraco_so', 's', -10.9, 1.4, 2.5, **metal)
    c.porta('mezz_s', 'terraco_sl', 's', 10.9, 1.4, 2.5, **metal)
    c.porta('mezz_n', 'terraco_n', 'n', 0, 2.0, 2.6, **metal)
    for u in (-5.5, 5.5): c.janela('mezz_n', 'n', u, 3.2, 1.7, 0.9, para='terraco_n')
    for lado in 'nslo':
        for u in (-7.5, 0, 7.5): c.janela('atrio', lado, u, 5.4, 1.1, 8.6)
    for u in (-7, 7): c.abre('mina', 'galeria', 's', u, 4.0, 3.6, 'vao')
    c.porta('mina', 'refugio', 'l', -6, 1.4, 2.5, **limpa)
    c.porta('refugio', 'galeria', 's', 17, 1.4, 2.5, **limpa)
    c.abre('mina', 'lampisteria', 'o', -7, 2.2, 2.7, 'porta')
    c.abre('lampisteria', 'galeria', 's', -16.5, 2.4, 2.8, 'porta')
    c.abre('galeria', 'acordo', 's', 0, 2.0, 2.6, 'vao')


def massa(o, c, s):
    c.soco(-31, 31, -12, 12, y1=0.6)
    c.soco(-8, 8, 12.4, 21.6, y1=0.6)
    c.friso(-31, 31, -12, 12, sobe, 0.3, 0.08, 'LabTeal')
    c.friso(-31, 31, -12, 12, 8.75, 0.45, 0.25, 'SteelGrayDark')
    c.friso(-9, 9, -20, -12, 8.75, 0.45, 0.25, 'SteelGrayDark')
    c.friso(-12, 12, -12, 12, 11.1, 0.5, 0.3, 'SteelGrayDark')
    c.solido(8.52, 12.6, 13.6, 18, -1.3, 13.2, 'Concrete', True)
    c.solido(8.3, 12.8, 13.4, 18.2, 13.2, 13.6, 'SteelGrayDark', True)
    c.solido(-5, 5, 22.1, 25.6, 3.5, 3.85, 'SteelGrayDark', True)
    for x in (-4.6, 4.2): c.solido(x, x + 0.4, 24.8, 25.2, -1.3, 3.5, 'Concrete', True)
    for x in (-35.6, 35.2):
        for z in (-3.7, 3.3): c.solido(x, x + 0.4, z, z + 0.4, -1.3, 3.8, 'Concrete', True)
    for x in (-9, 9):
        for z in (-9, 0, 9) if x else (): c.solido(x - 0.25 if x < 0 else x - 0.05, x + 0.05 if x < 0 else x + 0.25, z - 0.25, z + 0.25, 0.2, 3.8, 'Concrete')
    c.vazio(-4, 4, -4, 4, -0.3, 0.2, s['atrio'])
    grade(o, c, [(-4.12, 0.2, -4.12), (4.12, 0.2, -4.12), (4.12, 0.2, 4.12), (-4.12, 0.2, 4.12), (-4.12, 0.2, -4.12)], sala=s['atrio'])
    grade(o, c, [(-9.1, sobe, -9.1), (-9.1, sobe, 9.1), (9.1, sobe, 9.1), (9.1, sobe, -9.1)], sala=s['atrio'])
    grade(o, c, [(-6.62, sobe, -9.1), (6.62, sobe, -9.1)], sala=s['atrio'])
    c.escada('atrio', 'mezz_s', 7.8, -2.7, 's', 2.2, material='concreto', guarda='amarelo')
    c.escada('atrio', 'mezz_s', -7.8, -2.7, 's', 2.2, material='concreto', guarda='amarelo')
    c.escada('mina', 'atrio', -10.8, -0.9, 'n', 2.2, material='concreto', guarda='amarelo')
    c.escada('galeria', 'doca', -6, -19.8, 'o', 2.2, material='concreto', guarda='amarelo')
    c.escada('fora', 'terraco_o', -34.4, 10.6, 's', 2.0, material='concreto', guarda='amarelo')
    c.escada('fora', 'terraco_l', 34.4, -10.6, 'n', 2.0, material='concreto', guarda='amarelo')
    c.escada('patio', 'terraco_s', 14, -30.8, 'n', 2.0, material='concreto', guarda='amarelo')
    o.cova(0, -6.6, 21.4, 15.9, -7.4, 2.0)
    o.cova(0, -26.5, 7.8, 5.8, -7.4, 2.0)


def luzes(o, s):
    for n, q in dict(saguao=(2, 1), enfermaria=(1, 2), refeitorio=(2, 1), vestiario=(1, 2), maquinas=(1, 2), lab_lume=(1, 2), lab_amostras=(1, 2), limpa_4=(2, 1), servidores=(1, 1), dormitorio=(1, 2), estar=(1, 1), dormitorio_2=(1, 2), banheiro=(1, 2), catalogo=(1, 2), direcao=(1, 2), sala_11=(1, 1), radio=(2, 1), controle=(2, 1)).items(): lampadas(s[n], *q)
    lampadas(s['refugio'], 2, 1, alcance=11, forca=4.2)
    for n in ('doca', 'armazem'): lampadas(s[n], 3, 1, alcance=12, forca=3.2)
    for n in ('corr_o', 'corr_l', 'corr_o2', 'corr_l2'): lampadas(s[n], 2, 1)
    for x, z in ((-10.5, -10.5), (10.5, -10.5), (-10.5, 3.6), (10.5, 0), (5, 10.5), (-5, 10.5)): s['atrio'].poe('luminaria_teto', x, z, 0 if abs(z) > 5 else 90, 3.6, alcance=11, forca=3.0)
    for x in (-5.5, 5.5):
        for z in (-5.5, 5.5): s['atrio'].teto('luminaria_teto', x, z, alcance=17, forca=4.2)
    gambiarra(o, s['mina'], [(-8.8, -2.6), (-8.6, -8.6), (0, -9.4), (8.6, -8.6), (9.4, -1.0), (9.4, 6.9), (1.6, 6.9), (-4.6, 7.0)], 0.95, alcance=14, forca=4.0)
    gambiarra(o, s['galeria'], [(x, -17.2) for x in (-17, -9.4, -1.0, 6.8, 12.0, 17.4)], 0.8, alcance=13, forca=3.9)
    gambiarra(o, s['lampisteria'], [(-16.3, -10.0), (-16.3, -5.4)], 0.55, alcance=10, forca=3.0)
    s['mina'].luz(0, 2.6, 3.4, 'NadirRed', 13, 3.2)
    s['mina'].luz(0, 2.6, -3.4, 'NadirRed', 13, 3.2)


def terreo(o, s):
    q = s['saguao']
    q.encosta('elevador', 'l', 14.4)
    q.encosta('quadro_avisos', 'l', 18.6, 1.0)
    o.ponto(q, 'documento', 'abismo_solto', 7.94, q.y + 1.36, 18.3, -90, 1)
    b = q.poe('balcao_recepcao', -4.6, 15.6, 0)
    o.sobre(b, 'telefone', 0.7, 0.24)
    q.poe('cadeira_escritorio', -4.6, 14.5, 0)
    q.encosta('arquivo_aco', 's', -6.2)
    q.encosta('relogio_ponto', 's', -4.2, 0.9)
    q.encosta('sofa', 'o', 13.9)
    q.canto('planta_vaso', 'no')
    q.encosta('bebedouro', 's', 3.6)
    q.encosta('cadeira_simples', 's', 5.0)
    q.encosta('cadeira_simples', 's', 5.7)
    fila = (('garrafa_termica', 0), ('marmita', 20), ('caneca_mer', 0), ('radio_mochila', -90), ('caixa_ferramentas', 90), ('pilha_livros', 10), ('lampiao', 0), ('luz_mesa_portatil', 0))
    for i, (nome, yaw) in enumerate(fila):
        q.poe(nome, 6.6, 16.6 + i * 0.6, yaw, 0.02)

        def ficha(i=i):
            with bloco(q.bloco).frame(6.15, q.y, 16.6 + i * 0.6, -90, -25): placa_mer(bloco(q.bloco), '%02d' % (i + 7), 0, 0.12, 0, 0, 0.2, 0.16, 'EyeWhite', 'Black')
        o.depois.append(ficha)
    corpo_morto(o, q, 4.6, 19.8, 60)

    q = s['atrio']
    for x in (-2.0, 2.0): q.poe('console_controle', x, 5.4, 0)
    for x in (-3.2, 3.2):
        q.encosta('sofa', 'n', x * 2.1)
        q.encosta('planta_vaso', 'n', x * 1.45)
    q.encosta('planta_vaso', 'l', -4)
    q.encosta('tanque_amostra', 'o', -4.4)
    q.encosta('extintor', 'l', 2.4, 0.9)
    q.encosta('hidrante_parede', 'o', -2.6, 0.8)
    q.encosta('mapa_parede', 's', 3.4, 0.9)
    for z in (-6.5, 7.5): s['mezz_l'].encosta('banco_vestiario', 'l', 8.4 if z > 0 else -8.2)
    for x in (-7.6, 7.6): s['mezz_n'].poe('mesa_redonda', x, 10.6, 0)
    s['mezz_n'].encosta('planta_vaso', 'n', -2.6)
    s['mezz_n'].encosta('planta_vaso', 'n', 2.6)

    q = s['enfermaria']
    for u in (-18.6, -15.4): q.encosta('maca', 'n', u)
    q.poe('maca', -18.6, 7.6, 0)
    q.encosta('armario_vidro', 'o', 10.4)
    q.encosta('armario_vidro', 'o', 5.4)
    q.encosta('geladeira_lab', 'o', 4.3)
    b = q.encosta('bancada_pia', 'l', 5.4)
    q.encosta('carrinho_lab', 'l', 7.4)
    q.caixa_saque('medica', 's', -19.6 + 0.4)
    q.caixa_saque('medica', 'l', 3.0)
    b = q.poe('mesa_escritorio', -16.0, 4.6, 180)
    q.poe('cadeira_escritorio', -16.0, 3.8, 0)
    marca_em(o, b, 'cartao', 'qualquer', 0.4, 0, 30)
    o.sobre(b, 'prancheta', -0.4, 0)

    q = s['refeitorio']
    for x in (-27.4, -23.6):
        for z in (5.2, 8.6): q.poe('mesa_refeitorio', x, z, 0)
    q.encosta('fogao_industrial', 'o', 9.6)
    b = q.encosta('pia_inox', 'o', 7.6)
    q.canto('geladeira', 'no', 'o')
    q.encosta('geladeira', 'o', 6.0)
    q.encosta('estante_aco', 'o', 4.6)
    q.encosta('quadro_avisos', 's', -22.6, 1.0)
    q.encosta('lixeira', 'l', 11.3)
    q.encosta('bebedouro', 's', -29)
    q.caixa_saque('maleta', 'l', 3.4)
    corpo_morto(o, q, -25.4, 10.9, 80)

    q = s['vestiario']
    for z in (-3.0, -7.6, -8.5, -9.4): q.encosta('armario_vestiario', 'o', z)
    for x in (-29.6, -28.3, -27.0, -25.7): q.encosta('chuveiro_box', 's', x)
    q.poe('banco_vestiario', -28.2, -6.6, 90)
    q.poe('banco_vestiario', -26.0, -6.6, 90)
    q.encosta('varal_macacoes', 'l', -7.4)
    q.encosta('varal_macacoes', 'l', -9.6)
    q.encosta('armario_vestiario', 'n', -26.6)
    q.encosta('armario_vestiario', 'n', -25.6)
    q.encosta('pia_banheiro', 's', -23.8, 0.43)

    q = s['maquinas']
    q.poe('gerador', -18.2, -8.0, 90)
    q.poe('bomba', -15.6, -7.6, 90)
    q.encosta('painel_eletrico', 's', -20.2)
    q.encosta('painel_eletrico', 's', -18.4)
    q.encosta('compressor', 's', -15.8)
    q.encosta('tanque_diesel', 'o', -8.4)
    q.encosta('caixa_disjuntor', 'l', -6.4, 1.3)
    q.encosta('bancada_oficina', 'l', -4.0)

    q = s['corr_o']
    q.encosta('extintor', 's', -23.4, 0.9)
    q.encosta('quadro_avisos', 'n', -22.6, 1.0)
    q = s['corr_l']
    q.encosta('extintor', 's', 26.4, 0.9)
    q.encosta('carrinho_lab', 's', 29.0)
    q.encosta('bebedouro', 'n', 21.6)

    q = s['lab_lume']
    for z in (4.6, 7.0, 9.4): q.poe('tanque_amostra', 17.0, z, 0)
    b = q.encosta('bancada_lab', 'l', 3.6)
    q.encosta('capela_exaustao', 'l', 9.6)
    q.canto('armario_vidro', 'nl', 'l')
    b = q.encosta('bancada_lab', 'n', 14.4)
    o.sobre(b, 'microscopio', -0.5, 0)
    q.encosta('bancada_pia', 's', 17.2)
    b = q.encosta('bancada_lab', 'n', 16.8)
    marca_em(o, b, 'cartao', 'azul', 0.3, 0, 94)
    o.sobre(b, 'bandeja_amostras', -0.5, 0)
    q.caixa_saque('maleta', 's', 13.2)

    q = s['lab_amostras']
    for x in (23.4, 25.6, 27.8):
        b = q.encosta('bancada_lab', 'n', x)
        o.sobre(b, ('osciloscopio', 'centrifuga', 'microscopio')[int(x) % 3], 0.4, 0)
    q.encosta('geladeira_lab', 'n', 29.8)
    for z in (3.6, 5.2): q.encosta('estante_aco', 'l', z)
    b = q.poe('bancada_lab', 26.4, 7.0, 0)
    q.poe('bancada_lab', 26.4, 6.22, 180)
    o.sobre(b, 'bandeja_amostras', 0.4, -0.05)
    marca_em(o, b, 'cartao', 'amarelo', -0.4, 0, 20)
    q.encosta('registrador', 'o', 10.4)
    q.encosta('armario_vidro', 'o', 4.4)
    q.caixa_saque('maleta', 'l', 10.4)
    corpo_morto(o, q, 23.6, 8.6, 10)

    q = s['limpa_4']
    al = q.poe('altar', 17.4, -9.4, 0)
    q.encosta('relevos_candeia', 's', 17.4, 1.15)
    for x in (14.9, 19.9):
        q.poe('pilar_vela', x, -9.6, 0)
    for x in (15.6, 19.2): q.poe('banco_capela', x, -5.4, 180)
    b = q.encosta('bancada_lab', 'l', -7.4)
    o.ponto(q, 'documento', 'abismo_azul', b.x, b.y + b.p.tampos[0][0] + 0.01, b.z - 0.3, -90, 0)
    q.encosta('registrador', 'l', -5.0)
    q.poe('refletor', 13.4, -9.0, 60)
    o.caixa(q, 'secreto', 13.2, -11.3, 0)
    o.caixa(q, 'secreto', 21.2, -11.3, 0)
    s['corr_l'].encosta('sinal_perigo', 's', 17.2, 1.6)

    q = s['servidores']
    for x in (24.4, 25.1, 25.8, 26.5): q.poe('rack_servidor', x, -6.4, 0)
    for x in (24.4, 25.1, 25.8, 26.5): q.poe('rack_servidor', x, -9.6, 0)
    q.encosta('painel_eletrico', 'l', -10.6)
    b = q.encosta('mesa_escritorio', 'n', 28.4)
    q.poe('cadeira_escritorio', 28.4, -3.55, 180)
    marca_em(o, b, 'cartao', 'azul', 0.3, 0, 200)
    q.encosta('monitor_parede', 'n', 28.4, 1.7)
    q.caixa_saque('maleta', 'o', -11.2)

    q = s['doca']
    q.poe('empilhadeira', -3.4, -15.2, 90 + 60)
    q.poe('pallet_sacos', 2.6, -14.0, 0)
    q.poe('broca_reserva', 2.8, -16.2, 0)
    q.canto('bobina_cabo', 'no', 'o')
    q.encosta('bancada_oficina', 'n', -15.6)
    q.encosta('bancada_oficina', 'n', -12.8)
    q.poe('tambores_pallet', -23.9, -20.4, 0)
    q.poe('tambores_pallet', -23.9, -22.6, 0)
    q.poe('pallet_sacos', -21.9, -16.6, 0)
    q.poe('vagonete_mer', -20.4, -15.0, 60)
    q.poe('pallet_sacos', -20.6, -22.8, 0)
    q.encosta('arquivo_aco', 'n', -5.2)
    q.encosta('estante_aco', 's', -4.4)
    q.encosta('compressor', 's', -14)
    q.caixa_saque('maleta', 'n', -7.0)
    q.encosta('extintor', 's', 3.0, 0.9)

    q = s['armazem']
    for x in (13.2, 15.4, 17.6, 19.8):
        for z in (-16.4, -19.4): q.poe('fila_cilindros', x, z, 0)
    for u in (12.6, 14.0, 15.4, 16.8, 18.2, 19.6): q.encosta('estante_aco', 'n', u)
    q.poe('pallet_sacos', 6.2, -14.4, 0)
    b = q.encosta('mesa_escritorio', 'o', -17.4)
    q.poe('cadeira_escritorio', 5.95, -17.4, -90)
    marca_em(o, b, 'cartao', 'qualquer', 0.35, 0, 70)
    o.sobre(b, 'prancheta', -0.3, 0)
    q.caixa_saque('maleta', 'l', -22.8)
    q.encosta('tambores_pallet', 's', 16)


def superior(o, s):
    q = s['controle']
    for x in (-2.6, 0, 2.6):
        q.encosta('console_controle', 'n', x)
        q.poe('cadeira_escritorio', x, -14.0, 0)
    for u in (-14.6, -17.0): q.encosta('rack_servidor', 'o', u)
    q.encosta('registrador', 'o', -15.8)
    q.encosta('mapa_parede', 'l', -16, 0.9)
    b = q.poe('mesa_escritorio', -4.4, -17.4, 0)
    q.poe('cadeira_escritorio', -4.4, -16.4, 180)
    marca_em(o, b, 'cartao', 'amarelo', 0.4, 0, 63)
    o.sobre(b, 'telefone', -0.4, 0)
    q.encosta('arquivo_aco', 's', -7.4)
    q.encosta('arquivo_aco', 's', -6.8)
    q.poe('mesa_mapa_mer', 2.6, -17.6, 0)
    q.encosta('relogio_parede', 'n', 5.2, 2.6)
    q.caixa_saque('maleta', 'l', -18.6)
    corpo_morto(o, q, -0.8, -16.6, 110, qual='ossada_b')

    for nome, sinal in (('dormitorio', 1), ('dormitorio_2', -1)):
        q = s[nome]
        for x in (-29.2, -24.9 if sinal > 0 else -25.2):
            q.encosta('beliche_aco', 'n' if sinal > 0 else 's', x)
        q.encosta('beliche_aco', 'o', sinal * 3.4)
        q.poe('beliche_aco', -27.2, sinal * 6.6, 90)
        for i in range(3): q.encosta('armario_vestiario', 'l', sinal * (6.2 + i * 0.92))
        q.encosta('banco_vestiario', 's' if sinal > 0 else 'n', -27.8)
        if sinal > 0: q.caixa_saque('maleta', 'l', 3.6)
        if sinal < 0: q.poe('beliche_aco', -24.6, -7.6, 90)
        q.encosta('relogio_parede', 's' if sinal > 0 else 'n', -26, 2.2)
    b = s['dormitorio'].poe('mesa_escritorio', -24.4, 6.2, 90)
    s['dormitorio'].poe('cadeira_simples', -23.6, 6.2, -90)
    marca_em(o, b, 'cartao', 'vermelho', 0.4, 0, 30)

    q = s['estar']
    q.encosta('sofa', 'n', -18.2)
    q.encosta('sofa', 'o', 6.4)
    q.poe('mesa_redonda', -15.6, 8.8, 0)
    for a in (0, 120, 240): q.poe('cadeira_simples', -15.6 + math.sin(math.radians(a)) * 1.2, 8.8 + math.cos(math.radians(a)) * 1.2, a + 180)
    q.encosta('estante_livros', 's', -20.6)
    q.encosta('estante_livros', 's', -19.3)
    q.encosta('geladeira', 's', -14.6)
    q.encosta('quadro_avisos', 's', -13.6 + 0.2, 1.0)
    q.canto('planta_vaso', 'no')

    q.poe('tapete_redondo', -18.4, 6.4, 0)
    q.poe('mesa_pequena', -18.4, 6.4, 0)
    q.poe('poltrona', -17.0, 5.4, -50)
    q.encosta('monitor_parede', 'o', 7.8, 1.7)
    q.encosta('relogio_parede', 'n', -13.6, 2.2)

    q = s['banheiro']
    for x in (-20.6, -19.2, -17.8): q.encosta('vaso_sanitario', 's', x)
    for x in (-15.4, -14.6, -13.8): q.encosta('pia_banheiro', 's', x, 0.43)
    for x in (-14.0, -15.3, -16.6): q.encosta('chuveiro_box', 'n', x)
    q.encosta('armario_vestiario', 'o', -8.6)
    q.encosta('armario_vestiario', 'o', -7.6)
    q.poe('banco_vestiario', -17.2, -6.6, 0)
    q.poe('armario_vestiario', -18.0, -8.6, 0)
    q.poe('armario_vestiario', -17.1, -8.6, 0)
    q.poe('armario_vestiario', -16.2, -8.6, 0)
    q.encosta('lixeira', 's', -16.4)
    q.caixa_saque('medica', 'l', -10.6)

    q = s['catalogo']
    for x in (14.6, 17.0):
        b = q.poe('bancada_lab', x, 6.4, 0)
        if x < 15: marca_em(o, b, 'cartao', 'azul', 0.5, 0, 120)
        else: o.sobre(b, 'caveira', 0.3, 0)
    for x in (13.4, 14.8): q.encosta('armadura_pe', 's', x)
    q.encosta('suporte_armas', 's', 16.8)
    q.encosta('sarcofago', 'n', 13.6)
    for z in (4.2, 5.6, 7.0): q.encosta('estante_aco', 'l', z)
    q.poe('estatua_guarda', 19.4, 7.6, -90)
    q.poe('caixote', 15.8, 8.9, 10)
    q.encosta('quadro_branco', 's', 21.0, 0.9)
    q.encosta('caixote', 'n', 20.8)
    q.encosta('escudo_parede', 'o', 10.4, 1.4)
    q.caixa_saque('maleta', 'o', 8.6)

    q = s['direcao']
    q.poe('tapete_grande', 27.0, 7.4, 0)
    b = q.poe('mesa_escritorio', 27.0, 7.4, 180)
    q.poe('cadeira_escritorio', 27.0, 8.5, 180)
    marca_em(o, b, 'cartao', 'amarelo', 0.4, 0, 50)
    o.sobre(b, 'luminaria_mesa', -0.5, 0)
    o.sobre(b, 'caneca_mer', 0.05, -0.1)
    for x in (26.3, 27.7): q.poe('cadeira_simples', x, 6.3, 0)
    q.encosta('cofre_pequeno', 'l', 11.2)
    q.encosta('arquivo_aco', 's', 27.2)
    q.encosta('arquivo_aco', 's', 27.8)
    q.encosta('estante_livros', 's', 29.2)
    q.encosta('mapa_parede', 'o', 5.6, 0.9)
    q.encosta('sofa', 'o', 7.4 - 4.0)
    q.canto('planta_vaso', 'no')
    q.caixa_saque('maleta', 'l', 3.2)

    q = s['sala_11']
    m = q.poe('mesa_escritorio', 16.4, -8.2, 0)
    o.sobre(m, 'cupula_vela', 0.0, 0)
    q.luz(16.4, 1.5, -8.0, 'TorchGlow', 6, 2.6)
    q.poe('registrador', 17.9, -8.2, 0)
    q.poe('registrador', 14.9, -8.2, 0)
    b = q.encosta('mesa_escritorio', 'l', -6.6)
    q.poe('cadeira_escritorio', 18.45, -6.6, 90)
    marca_em(o, b, 'documento', 'abismo_amarelo', 0, 0, 0)
    q.encosta('estante_aco', 's', 18.9)
    q.encosta('estante_aco', 's', 17.6)
    q.encosta('quadro_negro', 'l', -10.2, 0.9)
    o.caixa(q, 'secreto', 13.2, -11.3, 0)
    o.caixa(q, 'secreto', 15.4, -11.3, 0)
    s['corr_l2'].encosta('sinal_perigo', 's', 17.8, 1.6)

    q = s['radio']
    for i, x in enumerate((22.6, 24.8, 27.0)):
        b = q.encosta('mesa_escritorio', 's', x)
        q.poe('cadeira_escritorio', x, -10.45, 180)
        o.sobre(b, ('radio_mesa', 'fitas_rolo', 'maquina_escrever')[i], -0.2, 0)
        if i == 1: marca_em(o, b, 'cartao', 'azul', 0.5, 0, 16)
    for z in (-4.0, -4.6, -5.2, -5.8): q.encosta('arquivo_aco', 'o', z)
    q.encosta('rack_servidor', 'n', 26.8)
    q.encosta('rack_servidor', 'n', 27.5)
    q.encosta('quadro_negro', 'o', -9, 0.9)
    q.poe('mesa_mapa_mer', 26.4, -7.0, 0)
    q.encosta('estante_aco', 'n', 25.4)
    q.encosta('relogio_parede', 's', 28.4, 2.2)
    q.encosta('planta_vaso', 'l', -5.4)
    q.caixa_saque('maleta', 's', 29.0)


def subsolo(o, s):
    q = s['mina']
    q.poe('sonda', 0, 0, 0, livre=True)
    for i, (x, z, e, yaw, nome) in enumerate(((2.6, 1.4, 0.8, 20, 'espinho_a'), (-2.5, -1.2, 0.72, 160, 'espinho_a'), (1.0, -2.7, 0.8, 250, 'espinho_b'), (-1.2, 2.7, 0.85, 80, 'espinho_b'), (0, 0, 1.25, 40, 'crosta'), (2.2, -2.0, 0.8, 100, 'crosta'), (-2.4, 1.8, 0.8, 210, 'crosta'))): cristal(o, x, fundo_mina + 0.12 - i * 0.013, z, yaw, e, 0, nome, 0, q.bloco, q.c)
    o.ponto(None, 'nucleo', '', 0, fundo_mina + 1.5, 0, 0, 1, 1, 1)
    q.encosta('compressor', 'n', 3)
    for x, z, a, e, nome in ((-11.2, -11.2, 0, 1.0, 'pedras_b'), (11.0, 5.6, 90, 0.7, 'pedras_a'), (1.6, -11.4, 180, 0.8, 'pedras_a'), (-1.8, 7.4, 20, 0.7, 'pedras_a'), (-3.2, -11.3, 60, 0.7, 'espinho_b')): cristal(o, x, fundo_mina, z, a, e, 0, nome, 0, q.bloco, q.c)
    q.encosta('bobina_cabo', 'n', 6)
    q.canto('broca_reserva', 'nl', 'l')
    q.encosta('tambor', 'l', 3.4)
    q.encosta('tambor', 'l', 4.1)
    b = q.encosta('bancada_lab', 'l', 0)
    marca_em(o, b, 'cartao', 'amarelo', 0.3, 0, 63)
    q.encosta('caixas_militares', 's', 0)
    o.caixa(q, 'nucleo', 10.9, -11.2, -45)
    q.caixa_saque('maleta', 'n', -3.4)

    q = s['galeria']
    for i in range(18): q.poe('trilho_mer', -17 + i * 2, -14.6, 90, livre=True)
    for x in (-14.4, 5.0, 8.0): q.poe('vagonete_mer', x, -14.6, 90, 0.2, livre=True)
    for i, x in enumerate((-19.2, 19.0)): cristal(o, x, fundo_mina + 0.1, -20.0 if i else -16.8, 40 + i * 90, 0.8, 0, 'espinho_a', 8, q.bloco, q.c)
    for x in (-17.4, 8, 17): cristal(o, x, fundo_mina, -20.2, x * 9, 0.75, 0, 'lume_a' if x != 8 else 'lume_b', 0, q.bloco, q.c)
    for x in (-17.4, 8, 17): s['galeria'].luz(x, 1.6, -19.2, 'LumeCyan', 9, 2.8)
    for x, z, a in ((-10.8, -4.4, 40), (10.8, -8.6, 200), (3.0, 7.0, 100)): cristal(o, x, fundo_mina, z, a, 0.7, 0, 'lume_a', 0, s['mina'].bloco, s['mina'].c)
    for x, z in ((-10.2, -4.4), (10.2, -8.6), (3.0, 6.2)): s['mina'].luz(x, 1.6, z, 'LumeCyan', 9, 2.6)
    for x, a in ((-13.0, 0), (11.9, 120)): cristal(o, x, fundo_mina, -13.4 if a else -20.3, a, 0.6, 0, 'pedras_a', 0, q.bloco, q.c)
    q.encosta('barril', 's', -4.0)
    q.encosta('caixote', 's', 4.4)
    o.caixa(q, 'nucleo', 14.0, -20.3, 0)
    q.caixa_saque('maleta', 'l', -17)
    corpo_morto(o, q, 11.6, -18.2, 40)

    q = s['refugio']
    q.encosta('beliche_aco', 'l', -4.6)
    q.encosta('beliche_aco', 'n', 14.2)
    q.encosta('armario_vidro', 'l', -8.6)
    q.encosta('armario_vidro', 'l', -9.6)
    b = q.poe('mesa_escritorio', 16.4, -7.4, 0)
    q.poe('cadeira_simples', 16.4, -6.5, 180)
    marca_em(o, b, 'cartao', 'vermelho', 0.3, 0, 110)
    q.encosta('bebedouro', 'o', -8.4)
    q.caixa_saque('maleta', 's', 13.6)

    q = s['lampisteria']
    b = q.encosta('bancada_oficina', 'n', -14.6)
    q.encosta('estante_aco', 'n', -17)
    for z in (-4.4, -5.4, -6.4): q.encosta('armario_vestiario', 'o', z)
    q.encosta('varal_macacoes', 'o', -8.8)
    b = q.poe('mesa_escritorio', -16.2, -7.0, 0)
    for i, x in enumerate((-0.4, 0, 0.4)): o.sobre(b, 'luz_mesa_portatil', x, -0.1) if i != 1 else marca_em(o, b, 'cartao', 'qualquer', 0, 0.1, 157)
    q.caixa_saque('maleta', 'l', -10.4)

    q = s['acordo']
    q.poe('tapete_grande', 0, -26.4, 0)
    m = q.poe('mesa_acordo', 0, -26.4, 0)
    q.poe('cadeira_alta', -1.0, -27.75, 0)
    q.poe('cadeira_escritorio', 1.0, -25.05, 180)
    q.poe('cadeira_alta', 2.75, -26.4, -90)
    marca_em(o, m, 'documento', 'abismo_vermelho', 1.0, 0.35, 180)
    o.sobre(m, 'vela_mesa', -1.2, 0)
    o.sobre(m, 'luminaria_mesa', 1.7, -0.4)
    for x in (-5.7, 5.7): q.poe('castical_alto', x, -22.4, 0)
    q.encosta('estandarte', 's', -2.4, 1.2)
    q.encosta('mapa_parede', 's', 2.4, 0.9)
    q.encosta('armadura_pe', 'o', -26.4)
    q.encosta('arquivo_aco', 'l', -25.2)
    q.encosta('arquivo_aco', 'l', -25.8)
    o.caixa(q, 'secreto', -4.6, -30.3, 0)
    o.caixa(q, 'secreto', 4.6, -30.3, 0)
    q.luz(0, 3.2, -26.4, 'TorchGlow', 10, 2.0)
    for x, z, a in ((-6.0, -30.4, 40), (6.0, -30.4, 200)): cristal(o, x, fundo_mina, z, a, 0.55, 0, 'espinho_b', 6, q.bloco, q.c)


def escavado(o, s, c):
    m, g, y, yg = s['mina'], s['galeria'], fundo_mina, fundo_mina
    escava(o, m, (2.6, 1.7), 1.3, 0.26, 0.18, 0.85, livres=[(-4.05, 4.05, -0.8, 0.4, -4.05, 4.05), (11.6, 12.4, y + 2.7, y + 3.4, -6.9, -5.1)], brita_=0.55)
    escava(o, g, (3.4, 2.1), 1.2, 0.24, 0.16, 0.85, brita_=0.6)
    escava(o, s['refugio'], (1.6, 1.2), 0.7, 0.12, 0.07, 0.8, jato, chao=False, baixo=0.16)
    escava(o, s['lampisteria'], (1.7, 1.3), 0.8, 0.2, 0.13, 0.8, brita_=0.4)
    escava(o, s['acordo'], (2.4, 1.7), 0.9, 0.2, 0.13, 0.8, chao=False, livres=[(-1.4, 1.4, y, y + 3.0, -21.8, -21.2)])
    for i, (x, z, r) in enumerate(((6.2, -4.6, 1.1), (-6.2, -4.6, 1.1), (6.3, 4.8, 1.1), (-5.5, 4.9, 0.98))): pilar(o, c, x, z, r, y, 5.0, i + 4, bloco_=m.bloco)
    lastro(o, g, -18.4, 18.4, -14.6, -14.6)
    pernas = (-18.7, -3.0, 2.6, 10.6, 13.0, 15.4, 18.9)

    def madeiras():
        b = bloco(m.bloco)
        quadro(b, (7.0, -4.6), (12, -4.6), y, 5.0, 0.3, 0.34, True, 1)
        quadro(b, (-12, -4.6), (-7.0, -4.6), y, 5.0, 0.3, 0.34, True, 2)
        quadro(b, (7.1, 4.8), (12, 4.8), y, 5.0, 0.3, 0.34, True, 3)
        for i in range(6):
            x = 8.0 + i * 0.68
            for z0, z1 in ((4.7, 7.6),): viga(b.d, (x, y + 4.62, z0), (x + 0.05, y + 4.5, z1), 0.44, 0.055, ('PlankDark', 'WoodDark')[i % 2])
        for p, q in (((-5.6, -4.5), (6.0, -4.5)), ((-5.2, 4.5), (6.0, 4.5)), ((-4.5, -4.4), (-4.5, 4.4)), ((4.5, -4.4), (4.5, 4.4))): viga_i(b, (p[0], -0.52, p[1]), (q[0], -0.52, q[1]), 0.26, 0.36, 'Rust')
        for u in (-7, 7): quadro(bloco(g.bloco), (u - 2, -12.3), (u + 2, -12.3), y, 3.6, 0.12, 0.28, False, 9 + u, 0.34)

    def acos():
        b = bloco(g.bloco)
        for x in pernas: arco(b, x, -21, -12.6, y, 4.6)
        portas_ = ((1, -9.3, -4.7, 4.0), (1, 4.7, 9.3, 4.0), (1, -18, -15, 3.2), (1, 16, 18, 3.0), (-1, -1.4, 1.4, 3.0))
        for i, (a, d, falta, de) in enumerate(((10.6, 13.0, 0.12, 0.0), (13.0, 15.4, 0.3, 0.22), (15.4, 18.9, 0.35, 0.5), (-3.0, 2.6, 0.3, 0.62))): tabuado(b, a, d, -21, -12.6, y, 4.6, falta=falta, semente=i + 2, vaos=portas_, de=de)
        for a, d in zip(pernas, pernas[1:]):
            if d - a > 7 and a < -10: continue
            for v, w in ((1.7, 3.84), (3.35, 3.0)):
                for q in (-1, 1): b.d.tube((a, y + v, -16.8 + q * w), (d, y + v, -16.8 + q * w), 0.03, None, 6, 'SteelGrayDark', (False, False)) if v > 3 or not any(l == q and p < d and r_ > a for l, p, r_, _ in portas_) else None
        n = 26
        eixo = [(-19.4 + 38.6 * i / n, y + 3.42 - 0.07 * abs(math.sin(i * 1.4)), -14.45) for i in range(n + 1)]
        b.d.path(eixo, 0.23, 10, 'JumpOrange', (True, True), True)
        for p in eixo[1:-1]:
            b.d.tube((p[0] - 0.03, p[1], p[2]), (p[0] + 0.03, p[1], p[2]), 0.255, None, 10, 'MetalDark')
            b.d.tube((p[0], p[1] + 0.2, p[2]), (p[0], y + 4.35, p[2]), 0.012, None, 4, 'Black', (False, False))
        for x, yaw in ((18.5, -90), (-18.5, 90)): batoque(b, x, -14.6, y, yaw)
        for i, (x, z) in enumerate(((-9.6, -16.6), (4.2, -20.4), (9.4, -20.2), (-19.4, -13.4), (19.4, -13.3))): goteiras(b, x, -1.0, z, 0.9, 5, 0.7, i + 40)
    o.depois += [madeiras, acos]
    for lugar_, lado, u0, u1, v0, v1, cor, k in ((m, 'n', -1.8, 1.8, 0.9, 2.7, 'LumeCyan', 1), (m, 'l', -11.4, -8.2, 2.6, 1.1, 'NadirRed', 2), (m, 'o', -11.4, -8.8, 1.0, 2.6, 'NadirRed', 3), (g, 's', 5.2, 8.4, 1.1, 2.9, 'LumeCyan', 4), (g, 'o', -19.8, -16.0, 2.7, 1.0, 'NadirRed', 5), (g, 'l', -20.2, -18.4, 2.8, 1.4, 'LumeCyan', 6), (s['acordo'], 'o', -30, -28, 0.8, 2.4, 'NadirRed', 7)): veio(o, lugar_, lado, u0, u1, v0, v1, cor, 12, k, 0.3, 5.0)


def recheio(o, s):
    q = s['atrio']
    b = q.poe('balcao_recepcao', 0, 9.0, 0)
    q.poe('cadeira_escritorio', 0, 7.9, 0)
    o.sobre(b, 'telefone', -0.7, 0.24)
    q.encosta('quadro_avisos', 'o', -7.6, 1.0)
    for z in (-6.4, -7.2, -8.0): q.encosta('cadeira_simples', 'o', z)
    q.encosta('bebedouro', 'l', -2.4)
    q.encosta('quadro_avisos', 'l', -7.6, 1.0)
    for z in (-6.4, -7.2, -8.0): q.encosta('cadeira_simples', 'l', z)
    q.encosta('estante_aco', 's', -8.6)
    q.encosta('cilindros_gas', 's', -7.2)
    q.encosta('relogio_parede', 's', 5.6, 2.3)
    q.poe('sofa', 7.4, 8.0, 0)
    q.poe('mesa_pequena', 7.4, 9.2, 0)
    q.poe('carrinho_lab', 5.6, -5.4, 20)
    q.encosta('caixas_militares', 's', 5.2)
    canos(o, q, 's', 0.6, 7.0, 3.0)
    s['mezz_o'].encosta('estante_aco', 'o', -2.6)
    s['mezz_o'].encosta('arquivo_aco', 'o', -3.8)
    s['mezz_l'].encosta('sofa', 'l', 2.9)
    s['mezz_l'].encosta('lixeira', 'l', -2.4)
    for x in (-6.6, 6.6): s['mezz_n'].poe('cadeira_simples', x, 10.6, -90 if x > 0 else 90)

    q = s['doca']
    q.poe('container', -19.6, -19.6, 0)
    q.poe('guincho', -10.6, -15.8, 0)
    q.poe('pallet_sacos', 0.8, -20.6, 0)
    q.poe('tambores_pallet', 2.9, -18.2, 0)
    for u in (-10.4, -11.0): q.encosta('tambor', 's', u)
    for u in (-22.4, -21.0, -19.6): q.encosta('estante_aco', 'n', u)
    q.encosta('quadro_avisos', 'n', -10.4, 1.0)
    q.encosta('cilindros_gas', 'n', -8.9)
    q.poe('cone', -5.6, -17.4, 0)
    q.poe('cone', -1.4, -17.4, 0)
    q.poe('caixas_militares', -5.6, -20.4, 90)
    q.encosta('tanque_diesel', 's', -17.4)
    canos(o, q, 's', -24.6, -3.0, 2.95)
    canos(o, q, 'n', -24.6, -4.0, 2.95)

    q = s['armazem']
    for z in (-16.4, -19.4): q.poe('estante_aco', 22.4, z, 90)
    q.poe('pallet_sacos', 9.6, -21.6, 0)
    q.poe('tambores_pallet', 11.4, -21.6, 0)
    q.encosta('caixas_militares', 'l', -20.6)
    q.encosta('cilindros_gas', 's', 18.4)
    q.encosta('cilindros_gas', 's', 19.8)
    q.encosta('tambor', 's', 21.2)
    q.encosta('tambor', 's', 21.9)
    q.encosta('quadro_avisos', 'o', -15.4, 1.0)
    q.encosta('arquivo_aco', 'o', -18.8)
    q.poe('bobina_cabo', 9.4, -14.6, 0)
    q.encosta('extintor', 'l', -15.4, 0.9)
    canos(o, q, 's', 11.0, 24.6, 2.95)
    canos(o, q, 'n', 11.0, 24.6, 2.95)

    q = s['estar']
    b = q.encosta('bancada_pia', 'l', 9.6)
    o.sobre(b, 'maquina_cafe', -0.6, 0, 0)
    q.encosta('geladeira', 'l', 11.4)
    q.encosta('lixeira', 'l', 8.2)
    q.encosta('globo', 'o', 3.6)
    q.poe('poltrona', -19.8, 8.4, 160)
    q.encosta('comoda', 'n', -14.9)
    q.encosta('quadro_c', 'o', 5.6, 1.5)
    q.poe('mesa_pequena', -14.0, 4.4, 0)
    for z, a in ((3.6, 0), (5.2, 180)): q.poe('cadeira_simples', -14.0, z, a)

    for nome, sg in (('dormitorio', 1), ('dormitorio_2', -1)):
        q = s[nome]
        q.poe('tapete_redondo', -29.2, sg * 7.2, 0)
        q.encosta('estante_aco', 's' if sg > 0 else 'o', -22.62 if sg > 0 else -5.6)
        q.encosta('lixeira', 'n' if sg > 0 else 's', -27.2)
        q.poe('mesa_pequena', -29.4, sg * 7.2, 0)
        q.poe('varal_macacoes', -26.0, sg * 9.2, 0)
        q.encosta('quadro_c', 's' if sg > 0 else 'n', -27.0, 1.4)
    q = s['maquinas']
    canos(o, q, 's', -21.2, -12.8, 2.95)
    canos(o, q, 'o', -11.6, -2.3, 2.95)
    q.encosta('cilindros_gas', 's', -14.0)


def crosta(o, s, c):
    cristal(o, 31.6, 0, 12.4, 45, 1.25, 0, 'espinho_a', 12, 'nadir', c)
    cristal(o, 33.4, 0, 9.6, 200, 1.0, 0, 'crosta', 0, 'nadir', c)
    cristal(o, 29.6, 0, 14.0, 10, 0.9, 0, 'crosta', 0, 'nadir', c)
    cristal(o, 30.4, 0.2, 11.4, 120, 0.5, 0, 'espinho_b', 6, s['lab_amostras'].bloco, c)
    cristal(o, 30.6, sobe + 0.06, 11.7, 0, 0.5, 0, 'crosta', 0, s['direcao'].bloco, c)
    cristal(o, -31.8, 0, -12.2, 70, 1.05, 0, 'espinho_a', 12, 'nadir', c)
    cristal(o, -33.2, 0, -10.0, 70, 0.9, 0, 'crosta', 0, 'nadir', c)
    cristal(o, 11.2, 0.2, -11.3, 30, 0.55, 0, 'espinho_a', 7, s['atrio'].bloco, c)


def patio(o, s, c):
    q = s['patio']
    for x in (-15.6, -10.6): q.poe('tanque_lume', x, -33.6, 0)
    for x in (-5.6, -3.2, -0.8, 1.6, 4.0): q.poe('fila_cilindros', x, -36.2, 0)
    for x in (-5.6, -3.2): q.poe('fila_cilindros', x, -34.4, 0)
    q.poe('container', 8.6, -35.4, 0)
    q.poe('torre_luz', 18.4, -36.0, -45)
    q.poe('caixas_militares', 17.6, -27.4, 90)
    q.poe('tambores_pallet', -18.4, -27.4, 0)
    o.ponto(q, 'caixa', 'maleta', 10.4, q.y + 0.01, -31.8, 20, 1, 1, 1)
    for x in (-15.2, -7.6): s['terraco_s'].poe('antena' if x < -10 else 'caixas_militares', x, -21.8 if x < -10 else -22, 0)
    s['terraco_n'].poe('banco_vestiario', -4, 20.4, 0)
    s['terraco_n'].poe('banco_vestiario', 4, 20.4, 0)
    o.poe('derrick', 0, 0, 0, 11.1, livre=True)
    o.itens[-1].corpo = c
    c.solido(-0.01, 0.01, -0.01, 0.01, 10.8, 10.9, 'SteelGrayDark', True)
    o.poe('letreiro_nadir', 0, 25.62, 0, 3.86, livre=True)
    o.poe('torre_luz', -11, 30, 160)
    o.poe('torre_luz', 13, 31, 200)
    for x in (-6.4, 6.4):
        for z in (30, 34.6): o.poe('barreira_concreto', x, z, 90)
    o.poe('container', -22, 24, 90)
    o.poe('container', -25.4, 23, 80)
    o.poe('tenda_campanha', 22, 26, -150)
    o.poe('holofote', 17.8, 24.4, 20)
    b = o.poe('caixas_militares', 25.6, 23.6, 20)
    o.poe('sacos_areia', 8.4, 37.4, 0)
    o.poe('sacos_areia', -8.4, 37.4, 0)
    o.poe('estatua_cavaleiro', -9.6, 25.4, 0)
    o.poe('vagonete_mer', 31.6, -20, 30)
    o.poe('bobina_cabo', 29.2, -18.4, 10)
    o.poe('tambores_pallet', 28.4, -22.6, 15)
    o.poe('container', -30.6, -21.4, 80)
    o.poe('torre_luz', -28.6, -29, 40)
    o.poe('mesa_refeitorio', -23.0, 16.2, 0)
    for meio in (48, 72, 112, 136, 224, 248, 288, 312):
        for i in range(5):
            a = meio + (i - 2) * 3.75
            o.poe('cerca_tela', math.sin(math.radians(a)) * 47, math.cos(math.radians(a)) * 47, a)
    for x, z, a, e, n in ((38, 22, 30, 1.2, 'espinho_a'), (-38, 20, 200, 1.0, 'lume_a'), (36, -26, 110, 1.1, 'espinho_a'), (-36, -28, 80, 1.0, 'espinho_b'), (40, 14, 0, 1.0, 'crosta'), (-18, 38, 20, 1.0, 'espinho_b'), (24, 38, 200, 1.1, 'lume_a')): cristal(o, x, 0, z, a, e, 0, n, 0)
    corpo_morto(o, None, 5.0, 28.2, 40)


def marcas(o, s, c):
    y0, y2, yb = 0.2, sobe, fundo_mina
    o.ponto(None, 'distrito', 'Estação Nadir', 0, 0, 0, 0, 56, 3, 0)
    for nome, x, z, yaw, w in (('frente', 0, 24.0, 0, 3.4), ('oeste', -33.4, 0, -90, 3.0), ('leste', 33.4, 0, 90, 3.0), ('doca', -2.0, -38.6, 180, 5.0)): o.ponto(None, 'entrada', nome, x, 0, z, yaw, w)
    o.ponto(s['corr_l'], 'porta', 'azul', 14.9, y0, -1.7, 0, 2.0, 2.6)
    o.ponto(s['corr_l2'], 'porta', 'amarelo', 15.4, y2, -1.7, 0, 2.0, 2.6)
    o.ponto(s['galeria'], 'porta', 'vermelho', 0, yb, -21.25, 0, 2.0, 2.6)
    for tom_, n in (('azul', 'limpa_4'), ('amarelo', 'sala_11'), ('vermelho', 'acordo')):
        q = s[n]
        x, z = q.centro
        o.ponto(q, 'segredo', tom_, x, q.y, z, 0, q.caixa[1] - q.caixa[0] + 0.2, q.h, q.caixa[3] - q.caixa[2] + 0.2)
    for tag, n in (('Enfermaria', 'enfermaria'), ('Refúgio 3', 'refugio')):
        q = s[n]
        x, z = q.centro
        o.ponto(q, 'limpo', tag, x, q.y, z, 0, q.caixa[1] - q.caixa[0], q.h, q.caixa[3] - q.caixa[2])
    for tag, n, k in (('Office', 'saguao', 4), ('Deadzone', 'atrio', 5), ('Pharmacy', 'enfermaria', 5), ('Kitchen', 'refeitorio', 6), ('Bedroom', 'vestiario', 4), ('Tools', 'maquinas', 4), ('Deadzone', 'lab_lume', 4), ('Pharmacy', 'lab_amostras', 4), ('Office', 'servidores', 3), ('Tools', 'doca', 6), ('Tools', 'armazem', 5), ('Bedroom', 'dormitorio', 5), ('Bedroom', 'dormitorio_2', 5), ('Kitchen', 'estar', 4), ('Pharmacy', 'banheiro', 3), ('Deadzone', 'catalogo', 4), ('Office', 'direcao', 4), ('Office', 'radio', 4), ('Office', 'controle', 5), ('Tools', 'mina', 5), ('Deadzone', 'galeria', 5), ('Pharmacy', 'refugio', 3), ('Tools', 'lampisteria', 4), ('Deadzone', 'limpa_4', 2), ('Deadzone', 'sala_11', 2), ('Deadzone', 'acordo', 3)):
        q = s[n]
        x, z = q.centro
        o.ponto(q, 'sala', tag, x, q.y, z, 0, q.caixa[1] - q.caixa[0] - 0.8, k, q.caixa[3] - q.caixa[2] - 0.8)
    for quem, n, x, z, r, k in (('zumbi', 'saguao', 1.5, 18, 2, 2), ('eco_nadir', 'atrio', 6.5, 3.5, 1.5, 1), ('corredor', 'atrio', -6.6, 3.5, 1.5, 1), ('zumbi', 'refeitorio', -25.4, 3.4, 1.0, 2), ('zumbi', 'vestiario', -24, -5, 1, 1), ('inchado', 'maquinas', -14.4, -5.6, 0.8, 1), ('eco_nadir', 'lab_lume', 14.6, 7, 1.2, 1), ('verme_lume', 'lab_amostras', 24.4, 5.2, 0.8, 1), ('mineiro_cristal', 'doca', -9, -15.6, 1.5, 1), ('corredor', 'armazem', 10, -18, 1.5, 1), ('zumbi', 'dormitorio', -24.6, 9.4, 0.8, 1), ('corredor', 'corr_o2', -18, 0, 0.8, 1), ('eco_nadir', 'catalogo', 17, 9, 1.0, 1), ('inchado', 'controle', 5.4, -15.6, 1.2, 1), ('eco_nadir', 'radio', 25.6, -4.6, 1.2, 1), ('mineiro_cristal', 'mina', 8.8, 1.4, 1.2, 2), ('mineiro_cristal', 'mina', -4.0, -7.4, 1.4, 1), ('verme_lume', 'galeria', 7, -17.6, 1.4, 1), ('mineiro_cristal', 'galeria', -16.4, -18.6, 1.2, 1), ('verme_lume', 'lampisteria', -15.4, -10, 1.0, 1), ('zumbi', 'patio', -8, -28, 2, 1), ('mineiro_cristal', 'patio', 6, -30, 2, 1), ('zumbi', 'terraco_n', 0, 17, 1.5, 1)):
        o.ponto(s[n], 'toca', quem, x, s[n].y, z, 0, r, k)
    o.ponto(s['galeria'], 'covil', 'capataz', 15.2, yb, -17.6, -90, 1, 1)
    for x in (-21.5, 21.5): o.ponto(None, 'sombra', '', x, 4.3, 0, 0, 19, 9.4, 25)
    o.ponto(None, 'sombra', '', 0, 2, -18.2, 0, 51, 4.6, 12)
    o.ponto(None, 'sombra', '', 0, -7.4, -9.3, 0, 48, 10.4, 50)
    for quem, x, y, z, r, v in (('NadirPulse', 0, -4, 0, 34, 0.9), ('LiftMotor', 9.6, 2, 14.4, 13, 0.25), ('SteelCreak', 0, 14, 0, 34, 0.7), ('ServerRoom', 25.4, 1.4, -8, 9, 0.5), ('PumpHall', -16, 1.4, -8, 16, 0.6), ('RailCreak', -14, -4.6, -14.6, 20, 0.6), ('OldVent', -26, 3, 0, 13, 0.35), ('OldVent', 26, 7, 0, 13, 0.35), ('LumeDraft', 17, -4, -19, 18, 0.6), ('CrystalHum', 17, 1.4, 7, 9, 0.5), ('CrystalHum', -19, -4, -17, 12, 0.6), ('DerrickGroan', 0, 13, 0, 30, 0.6), ('NadirEcho', 0, -3.5, -26, 12, 0.6), ('NadirEcho', 15.8, 6, -7, 10, 0.4)): o.ponto(None, 'som', quem, x, y, z, 0, r, v)
    o.ponto(None, 'feixe', 'NadirRed', 0, 11.2, 0, 0, 1.4, 70)
    for n, q in s.items():
        if not q.ceu:
            x0, x1, z0, z1 = q.caixa
            o.ponto(q, 'vista', n, x1 - 0.8, q.y + 1.65, z0 + 0.8, math.degrees(math.atan2(x0 - x1, z1 - z0)))


def sinais(o, s):
    for n, cor in (('corr_o', ocre), ('corr_o2', ocre), ('refeitorio', ocre), ('dormitorio', ocre), ('dormitorio_2', ocre), ('estar', ocre), ('enfermaria', 'Ember'), ('corr_l', teal), ('corr_l2', teal), ('lab_lume', teal), ('lab_amostras', teal), ('catalogo', teal), ('direcao', azul_), ('radio', azul_), ('servidores', azul_), ('controle', azul_), ('saguao', azul_), ('vestiario', ocre), ('maquinas', 'JumpOrange'), ('doca', 'JumpOrange'), ('armazem', 'JumpOrange')): faixa(o, s[n], cor)
    a = s['atrio']
    linha_piso(o, a, [(-2.2, 11.8), (-2.2, 7.6), (-5.6, 7.6), (-5.6, 0), (-11.8, 0)], ocre)
    linha_piso(o, a, [(2.2, 11.8), (2.2, 7.6), (5.6, 7.6), (5.6, 0), (11.8, 0)], teal)
    for n, lado, u, t, cor, sub in (('atrio', 'o', 0, 'SETOR OESTE', ocre, 'ENFERMARIA  REFEITÓRIO  VESTIÁRIO'), ('atrio', 'l', 0, 'SETOR LESTE', teal, 'LABORATÓRIOS  SALA LIMPA 4'), ('atrio', 's', -1.5, 'DOCA', 'JumpOrange', 'CARGA E PÁTIO'), ('atrio', 's', 8.4, 'ARMAZÉM', 'JumpOrange', None), ('atrio', 'o', 10.2, 'ENFERMARIA', 'Ember', None), ('atrio', 'l', 10.2, 'LAB. DE LUME', teal, None), ('corr_o', 'n', -26, 'REFEITÓRIO', ocre, None), ('corr_o', 's', -29, 'VESTIÁRIO', ocre, None), ('corr_o', 's', -18.5, 'MÁQUINAS', 'JumpOrange', None), ('corr_o', 'n', -14.4, 'ENFERMARIA', 'Ember', None), ('corr_l', 's', 14.9, 'SALA LIMPA 4', azul_, 'CANDEIA  PEÇAS 0001 A 0212'), ('corr_l', 'n', 19.6, 'LAB. DE LUME', teal, None), ('corr_l', 'n', 28.4, 'AMOSTRAS', teal, None), ('corr_l', 's', 24.2, 'SERVIDORES', azul_, None), ('corr_l2', 's', 15.4, 'SALA 11', ocre, 'MEDIÇÃO CONTÍNUA DESDE 1987'), ('corr_l2', 's', 23, 'RÁDIO', azul_, None), ('corr_l2', 'n', 19.4, 'CATÁLOGO', teal, None), ('corr_l2', 'n', 25, 'DIREÇÃO', azul_, None), ('corr_o2', 'n', -24, 'DORMITÓRIO A', ocre, None), ('corr_o2', 's', -24, 'DORMITÓRIO B', ocre, None), ('corr_o2', 'n', -17, 'SALA DE ESTAR', ocre, None), ('mina', 'l', -6, 'REFÚGIO 3', 'PlasterMint', None)):
        placa(o, s[n], lado, u, t, cor, 3.32 if n in ('corr_l', 'corr_l2') and lado == 's' and u in (14.9, 15.4) else 3.2 if sub else 3.0, 2.2 if sub else 1.5, sub)
    for u in (-6.6, 6.6): placa(o, s['mezz_s'], 's', u, 'CONTROLE', azul_, 2.95)


def abismo():
    o = Obra('abismo', 'DEADZONE/')
    c = o.corpo('predio', fora=[(1.3, 'concreto'), (None, 'nadir')], te=0.5, moderno=True, cor_soco='ConcreteDark')
    s = estrutura(o, c)
    vaos(c)
    massa(o, c, s)
    luzes(o, s)
    terreo(o, s)
    superior(o, s)
    subsolo(o, s)
    escavado(o, s, c)
    recheio(o, s)
    crosta(o, s, c)
    patio(o, s, c)
    marcas(o, s, c)
    sinais(o, s)
    o.vistas += [('chegada', (14, 1.8, 46), (0, 6, 0)), ('corr', (-12.8, 1.8, 0), (-30, 1.6, 0)), ('atrio_n', (-3, 1.9, 11), (2, 4.5, -8)), ('atrio_mezz', (10.6, 6, 10.6), (-6, 1, -7)), ('poco', (3.3, 5.9, 9.6), (-1, -4, -1)), ('mina', (9.5, -3.6, 7), (-2, -2.5, -2)), ('mina_leste', (9.6, -3.6, -10.6), (6.5, -3.0, 6)), ('mina_oeste', (-8.0, -3.6, -11), (-4, -3.0, 4)), ('boca_mina', (7, -3.6, -16.6), (6.4, -3.3, 0)), ('galeria_l', (-3.6, -3.6, -17.4), (18, -3.6, -16.4)), ('galeria_o', (9.6, -3.6, -17), (-18, -3.5, -16)), ('galeria_fim', (12.0, -3.6, -19.2), (19.5, -3.5, -13.5)), ('patio', (17, 1.9, -28), (-10, 2.5, -34)), ('controle', (0, 6, -16.5), (0, 4, 4)), ('fila', (2.5, 1.9, 17), (7.5, 1.0, 18)), ('fundos', (-34, 7, -46), (0, 4, -10))]
    o.termina()


if __name__ == '__main__': abismo()
