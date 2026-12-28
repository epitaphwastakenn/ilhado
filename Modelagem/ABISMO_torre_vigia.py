from ABISMO_kit import *

estilos['aparelho'] = estilo('sala', base='ConcreteDark', tons=('CastleStone', 'StoneBlock', 'Concrete', 'CastleStone', 'StoneDust'), raros=('StoneBlock', 'Concrete'), tinta=1.0, relevo=0.0, fiada=0.5, pedra=(0.7, 1.5))

niveis = [0.12, 4.4, 8.6, 12.62]


def torre_de_vigia(teste=False):
    comeca()
    b = bloco('torre')
    furos = [dict(furo(0, 0, 1.5, niveis[0], niveis[0] + 2.55, 'porta', folha=True), ang=0, folha_z=-0.56)]
    furos += [dict(furo(0, 0, 0.34, y + 1.0, y + 2.4, 'seteira'), ang=a) for y, a in ((niveis[0], 135), (niveis[0], 225), (niveis[1], 45), (niveis[1], 180), (niveis[1], 315))]
    furos += [dict(furo(0, 0, 0.9, niveis[2] + 0.9, niveis[2] + 2.7, 'janela'), ang=a) for a in (0, 90, 180, 270)]
    voltas = escada_torre(b, 0, 0, 3.8, niveis, ang=62, sentido=1, larg=1.7, ultimo=False, patamar=46)
    torre(b, 0, 0, 4.7, niveis[0], 12.4, 0.85, None, 0.0, furos, fora='castelo', dentro='aparelho', topo='ameias', pe=dict(alto=2.0, sai=0.8, fundo=5), frisos=(4.3, 8.5), bandeira=None, seed=5, musgo=1.8, furo_topo=voltas[-1]['furo'])
    escada_ate(b, 0, 5.55, 180, -0.2, niveis[0], 2.4)
    for s in (-1, 1): tocha(b, s * 1.5, 2.2, 4.54, 0, 13)
    piso_redondo(b, 0, 0, 4.1, niveis[0], 0.4, 'CastleStoneDark', 24)
    b.k.tijolo(-0.75, niveis[0] - 0.4, 3.8, 0.75, niveis[0] - 0.004, 5.6, 'CastleStoneDark', sem='b', topo='CastleStoneLight')
    b.solido(-0.75, niveis[0] - 0.4, 3.8, 0.75, niveis[0] - 0.004, 5.6)
    lanterna(b, 0, 3.5, 0, tipo='teto')
    lanterna(b, 0, 7.8, 0, tipo='teto')
    m = bloco('torre')
    suporte_armas(m, -1.1, niveis[0], -1.5, 20)
    barril(m, 0.9, niveis[0], -1.4)
    barril(m, 1.5, niveis[0], -0.7)
    cama_palha(m, -0.9, niveis[1], 0.9, 40)
    caixote(m, 0.9, niveis[1], 1.4, 15)
    escrivaninha(m, 0, niveis[2], -2.9, 0)
    estandarte(b, 0, 9.2, 4.69, 0, 1.6, 4.2)
    mastro(b, 0, niveis[3], 0, 4.4)
    caixa(b, 1.2, niveis[1], -0.9, 0, 'castelo')
    saque(b, -0.6, niveis[0], 1.2, 0, 'Armory', 1.2)
    saque(b, 1.7, niveis[2], -1.9, 0, 'Office', 1.0)
    sala(b, 0, niveis[1], 0, 4.0, 4.0, 2, 'Hunting')
    posto(b, 2.6, 0, 7.4, 0, 'lanceiro_oco', 20)
    posto(b, 0.2, niveis[2], -0.4, 0, 'armadura_oca', 16)
    posto(b, -2.4, niveis[3], 2.4, 0, 'arqueiro_oco', 14)
    b.marca('tronco', '', 0, 0, 0, 0, 4)
    b.marca('marca', 'CastleStoneDark', 0, 0, 0, 0, 10, 1, 10)
    b.marca('vista', 'terreo', 0.9, niveis[0] + 1.7, 1.6, 200)
    b.marca('vista', 'quarto', 1.2, niveis[1] + 1.7, 1.2, 215)
    b.marca('vista', 'topo', -2.6, niveis[3] + 1.7, -2.6, 40)
    for i, (a, c) in enumerate(((0.2, 4.2), (4.4, 8.2), (8.6, 12.2))): area('torre', 0, a, 0, 7.6, 4.0, 7.6) if i == 0 else None
    if teste:
        papel(b, 0.2, niveis[2] + 0.02, 1.4, 20, 'ilha_solto')
        corrente(b, 9.5, 0, 0, 3, 16)
        b.marca('vendedor', '', -9, 0, 3, 90)
        som(b, 0, 3, 0, 'CrystalHum', 16, 0.4)
        b.marca('peca', 'torre_vigia', -30, 0, 0, 90, 1)
        b.marca('fogo', '', -8, 0, 9)
    return voltas


if __name__ == '__main__':
    if '-teste' in args():
        torre_de_vigia(True)
        fecha('teste_torre')
    torre_de_vigia()
    fecha('torre_vigia')
    acende_materiais()
    chao_foto()
    ambiente('estudio')
    foto('torre/fora', (13, 7, 19), (0, 7, 0), 26)
    foto('torre/tras', (-15, 13, -12), (0, 7.5, 0), 26)
    foto('torre/topo', (-2.9, niveis[3] + 1.7, -2.9), (2, niveis[3] + 0.4, 1), 18)
    ambiente('interior')
    foto('torre/terreo', (1.2, niveis[0] + 1.7, 2.2), (-1.2, 1.2, -1.6), 16)
    foto('torre/quarto', (1.6, niveis[1] + 1.7, 1.4), (-1.4, niveis[1] + 0.8, -1.4), 16)
    ambiente('caverna')
    foto('torre/caverna', (9, 1.7, 17), (0, 6.4, 0), 24)
