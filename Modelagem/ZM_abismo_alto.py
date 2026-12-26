from ZM_abismo_terreo import *

ordem = []


def quarto(f):
    ordem.append(f)
    return f


@quarto
def corredor_u1():
    y = em('corredor_u1')
    placa_sala('corredor_u1', 'n', 0, 2.78, 'SALA DE CONTROLE', cor='HullRed', h=0.13)
    placa_sala('corredor_u1', 'n', -13.0, 2.62, 'DIREÇÃO', cor='BrassDark', h=0.12)
    placa_sala('corredor_u1', 'n', 13.2, 2.62, 'RÁDIO', cor='ClothNavy', h=0.12)
    placa_sala('corredor_u1', 'o', 10.1, 2.78, 'CANTINA', cor='PlasterOchre', letra='CharLeatherDark', h=0.13)
    par('banco_espera', 'corredor_u1', 's', 0.4, n=4, cor='CastleRoof')
    fixa('quadro_mapa', 'corredor_u1', 's', -2.6, 1.7, w=2.6, h=1.3)
    fixa('corte_caverna', 'corredor_u1', 's', 3.4, 2.0, w=2.6, h=1.9)
    fixa('relogio', 'corredor_u1', 'n', 3.4, 2.4, r=0.24)
    fixa('extintor', 'corredor_u1', 'n', -5.4, 0.5, 0.04)
    canto('corredor_u1', 's', 7.6, 3)
    P.papeis(-8.4, y, 10.0, 0, r=1.1, n=9, seed=50)
    P.papeis(11.0, y, 10.6, 0, r=0.9, n=6, seed=51)
    cacho(20.6, y, 9.4, 0, seed=9, h=1.1, n=6)
    fixa('veias', 'corredor_u1', 'n', 20.6, 1.7, seed=9, r=1.3, superficie='parede')


@quarto
def controle():
    y = em('controle')
    for i, x in enumerate((-7.4, 7.4)): par('mesa_comando', 'controle', 'n', x, w=3.2, ligado=i == 1, seed=i + 1)
    for i, x in enumerate((-3.6, -1.1, 1.4, 3.9)):
        m = poe('mesa_escritorio', x, y, -5.7, 0, seed=i + 60, w=1.7, itens=('papel',) if i % 2 else ('caneca',), cor='LabTeal')
        if 'computador' in m.pontos: P.computador_antigo(*m.ponto('computador'), 0, ligado=i == 2, seed=i, gabinete=False)
        poe('cadeira_giratoria', x + 0.1, y, -4.75, 180 + i * 37 - 40, seed=i, cor='LabTeal')
    for s in (-1, 1):
        for k, x in enumerate((3.4, 7.6)):
            poe('mesa_comando', s * x, y + 0.4, 0.2, 0, w=3.0, ligado=(s, k) in ((1, 0), (-1, 1)), seed=k * 3 + s + 4)
            poe('cadeira_giratoria', s * x + 0.3, y + 0.4, 1.5, 170 + k * 40, seed=k + 9 * s, cor='LabTeal')
        painel = poe('mesa_comando', s * 5.2, y + 0.8, 4.3, 0, w=4.6, seed=8 + s, ligado=s > 0)
        poe('cadeira_giratoria', s * 5.0, y + 0.8, 5.5, 190 + s * 20, seed=14 + s, cor='CharLeatherDark')
    fixa('sinoptico', 'controle', 'n', 7.62, 2.75, w=4.1, h=1.9)
    fixa('sinoptico', 'controle', 'n', -7.62, 2.75, w=4.1, h=1.9, ligado=False)
    for i, (t, x) in enumerate((('NADIR', -2.6), ('INSTITUTO', 0.0), ('CANDEIA', 2.6))):
        fixa('relogio', 'controle', 's', x, 3.55, r=0.3)
        obra(fixa, 'placa', 'controle', 's', x, 3.02, 0.002, texto=t, cor='ClothNavy', h=0.1)
    fixa('lampada_emergencia', 'controle', 'n', -5.0, 4.2, cor='LightBladeRed', alcance=9, forca=1.9)
    P.papeis(0.2, y, 2.6, 0, r=1.4, n=12, seed=55)
    P.papeis(-4.6, y, -3.4, 0, r=1.0, n=7, seed=56)
    m = poe('registrador', 9.3, y, -4.7, 270, seed=1)
    par('rack', 'controle', 'l', 1.5, 0.4, n=3, ligado=True, seed=2)
    par('rack', 'controle', 'o', 1.5, 0.4, n=3, ligado=False, seed=3)
    carta(3, painel)
    veias(-6.0, salas['controle'].topo, -4.2, 0, seed=11, r=2.2, superficie='teto')
    lasca_janela(-3.0, y, -6.2)


def lasca_janela(x, y, z):
    crosta(x, y, z + 0.5, 0, seed=21, r=0.9)


@quarto
def direcao():
    y = em('direcao')
    m = poe('mesa_antiga', -13.0, y, 4.4, 0, w=2.0, d=0.95, cor='PlankDark', couro='CastleRoof')
    poe('cadeira_giratoria', -13.1, y, 3.3, 10, cor='CharLeatherDark', seed=9)
    for x in (-13.7, -12.2): poe('cadeira_madeira', x, y, 5.9, 180 + (10 if x < -13 else -8))
    par('estante_livros', 'direcao', 'o', 2.6, w=1.8, seed=2)
    fixa('estandarte', 'direcao', 'o', 7.1, 2.7, w=0.9, h=2.0, cor='CastleBanner')
    fixa('relogio', 'direcao', 's', -11.2, 2.4)
    elmo(*tuple(Vector(m.ponto('tampo')) + Vector((0.55, 0.0, 0.1))), 20, seed=3, etiqueta=False, suporte=False, cor='HollowSteelDark')
    P.papeis(-11.6, y, 6.6, 0, r=0.8, n=7, seed=12)
    carta(4, m, -0.4, 0.1)
    fixa('quadro_memoria', 'direcao', 'n', -14.6, 1.7, texto='PRIMEIRA TURMA', n=1, w=1.3)
    P.mala_leve(-15.0, y, 7.2, 80, cor='CharLeatherDark')


@quarto
def fitas():
    y = em('fitas')
    par('estante_fitas', 'fitas', 'o', -5.2, w=2.0, seed=1)
    par('estante_fitas', 'fitas', 'o', -3.0, w=2.0, seed=2)
    par('estante_fitas', 'fitas', 'o', -0.8, w=2.0, seed=3)
    for i, x in enumerate((-12.6, -11.9, -11.2)): par('gravador_rolo', 'fitas', 'n', x, seed=i, ligado=i != 1)
    poe('estante_fitas', -13.0, y, -3.3, 90, w=2.4, seed=5)
    m = posto(-11.5, y, -0.8, 270, 23, True)
    placa_sala('fitas', 'n', -14.4, 2.4, 'NÃO ESCUTE SOZINHO', cor='HullRed', h=0.1)
    P.papeis(-11.9, y, -4.6, 0, r=0.6, n=5, seed=57)


@quarto
def radio():
    y = em('radio')
    for i, z in enumerate((2.3, 6.4)): par('mesa_comando', 'radio', 'l', z, w=2.6, cor='ClothOlive', ligado=i == 0, seed=i + 20)
    poe('cadeira_giratoria', 14.5, y, 2.4, 80, seed=31)
    poe('cadeira_giratoria', 14.2, y, 6.2, 110, seed=32, caida=True)
    par('rack', 'radio', 'n', 11.6, n=2, ligado=True, seed=5)
    par('mesa_escritorio', 'radio', 'o', 2.6, seed=33, itens=('papel', 'telefone', 'caneca'))
    fixa('quadro_negro', 'radio', 's', 11.42, 1.6, w=1.8, h=1.1)
    fixa('relogio', 'radio', 'l', 4.4, 2.4)
    placa_sala('radio', 'n', 15.1, 2.4, 'A SUPERFÍCIE NÃO RESPONDE', cor='HullRed', h=0.074)
    P.papeis(12.6, y, 4.4, 0, r=0.9, n=8, seed=58)
    P.radio_banco(11.0, y, 6.9, 60)
    cartas[5] = tuple(Vector((10.4 + 0.45, y + 0.76, 2.2)))


@quarto
def traducao():
    y = em('traducao')
    poe('mesa_luz', 15.2, y, -3.6, 0, seed=1)
    poe('mesa_luz', 18.2, y, -3.4, 0, seed=2, alumia=False)
    for i, (x, z, a) in enumerate(((15.0, -2.4, 176), (18.4, -2.2, 200), (17.8, -4.7, 10))): poe('cadeira_giratoria', x, y, z, a, seed=i + 50, cor='LabTeal')
    for i, (x, q) in enumerate(((12.6, (0,)), (14.0, (1,)), (15.4, (2,)))): fixa('decalque', 'traducao', 'n', x, 1.85, w=1.15, h=1.5, quais=q, seed=i, texto=('NINGUÉM CHEGA', 'NINGUÉM SAI', 'NADA ACABA')[i])
    fixa('quadro_negro', 'traducao', 'n', 18.6, 1.7, w=3.4, h=1.5, textos=('PORTÃO = CHEGAR', 'CAMINHO = SAIR', 'VELA = ACABAR'))
    par('estante_livros', 'traducao', 'l', -4.6, w=1.8, seed=7)
    fixa('tapecaria', 'traducao', 's', 18.4, 1.85, w=3.6, h=1.8, tipo='tres')
    poe('pedra_numerada', 20.6, y, 0.0 - 0.55, 180, seed=3, n=4)
    P.papeis(16.6, y, -1.2, 0, r=1.0, n=8, seed=59)
    m = poe('mesa_antiga', 11.6, y, -5.6, 0, w=1.5, d=0.75)
    carta(6, m)


@quarto
def cantina():
    y = em('cantina')
    for i, (x, z, a) in enumerate(((-33.2, 14.2, 90), (-30.4, 14.2, 90), (-27.6, 14.0, 90), (-33.2, 9.4, 90), (-30.4, 9.2, 90), (-27.4, 9.6, 82))): poe('mesa_refeitorio', x, y, z, a, seed=i + 1, bandejas=2, banco='LabTeal')
    bolo(-30.4, y + 0.745, 14.2, 0, seed=1)
    faixa_festa(((-35.99, y + 3.1, 13.0), (-20.01, y + 3.1, 12.2)), seed=2)
    par('maquina_lanche', 'cantina', 'l', 14.0, seed=7, cor='CastleBanner')
    par('maquina_lanche', 'cantina', 'l', 12.8, cor='CastleRoof', seed=8, acesa=True)
    par('lixeira', 'cantina', 'l', 15.4, seed=9)
    par('bebedouro', 'cantina', 'l', 7.4)
    fixa('relogio', 'cantina', 'n', -31.0, 2.8, r=0.3)
    fixa('quadro_avisos', 'cantina', 'n', -32.8, 1.6, w=1.8, titulo='CARDÁPIO', seed=3)
    placa_sala('cantina', 'n', -27.6, 2.62, 'SIRVA-SE. FALTA MUITO.', cor='PlasterOchre', letra='CharLeatherDark', h=0.14)
    canto('cantina', 's', -21.2, 21)
    P.cadeira(-24.8, y, 8.6, 40, seed=2, caida=True)
    P.papeis(-25.0, y, 11.4, 0, r=1.1, n=6, seed=60)
    cartas[7] = (-27.4, y + 0.75, 9.9)


@quarto
def cozinha():
    y = em('cozinha')
    par('fogao_industrial', 'cozinha', 'n', -28.0, bocas=3)
    P.coifa(-28.0, y + 2.2, -4.4 + 0.5, 0, w=1.9, alto=0.95)
    par('bancada_inox', 'cozinha', 'n', -30.4, w=2.2, cuba=True, seed=2)
    par('bancada_inox', 'cozinha', 'n', -25.4, w=2.4, seed=3)
    par('geladeira_industrial', 'cozinha', 'o', 1.6, portas=3, seed=1)
    par('geladeira_industrial', 'cozinha', 'l', -2.6, portas=2, seed=2, aberta=True)
    poe('bancada_inox', -25.6, y, 0.2, 0, w=3.2, d=0.9, seed=5)
    par('prateleira_industrial', 'cozinha', 'l', 1.0, w=1.8, carga='mista', cheia=0.45, seed=14, cor='MetalPlate', viga='MetalPlate')
    P.tabuas_soltas(-23.0, y, 2.4, 0, seed=3)


@quarto
def corredor_u2():
    y = em('corredor_u2')
    placa_sala('corredor_u2', 'n', -14.6, 2.3, 'ALOJAMENTO', cor='LabTeal', h=0.13)
    for i, (x, t) in enumerate(((-13.2, '1'), (-5.6, '2'), (2.0, '3'))): placa_sala('corredor_u2', 'n', x, 1.75, t, cor='WoodDark', h=0.2)
    placa_sala('corredor_u2', 'n', 11.9, 1.9, 'BANHEIROS', cor='LabTeal', h=0.1)
    P.barricada(1.9, y, 10.5, 24, w=1.6, seed=2)
    par('banco_vestiario', 'corredor_u2', 's', -14.4, w=2.0, seed=2)
    canto('corredor_u2', 's', -4.6, 31)
    canto('corredor_u2', 'l', 10.3, 33)
    varal(-9.2, y + 2.78, 9.8, 90, seed=1, w=2.8, n=5)
    varal(6.4, y + 2.78, 9.8, 90, seed=2, w=2.8, n=5)
    fixa('quadro_avisos', 'corredor_u2', 'n', -8.0, 1.6, w=1.6, titulo='RECADOS', seed=8)
    P.papeis(-1.4, y, 9.4, 0, r=0.9, n=7, seed=61)
    P.balde(6.0, y, 10.6, 0)


@quarto
def dorm_1():
    y = em('dorm_1')
    for i, z in enumerate((2.0, 4.4)):
        poe('beliche', -14.5, y, z, 90, seed=i + 1, manta='CastleRoof', arrumada=True)
        if i == 0: poe('beliche', -9.5, y, z, 270, seed=i + 5, manta='CastleRoof', arrumada=True)
    par('armario_metal', 'dorm_1', 'n', -12.0, n=3, portas='ffe', cor='LabTeal', seed=21)
    par('mesa_escritorio', 'dorm_1', 's', -14.2, seed=62, itens=('papel', 'caneca', 'pasta'))
    par('mesa_escritorio', 'dorm_1', 's', -9.6, seed=63, itens=('caneca', 'pasta'))
    fixa('decalque', 'dorm_1', 'l', 6.6, 1.7, w=0.7, h=0.9, quais=(2,), moldura='WoodLight')
    P.mala_leve(-12.0, y, 3.4, 30, cor='CastleBanner', seed=2)
    P.papeis(-12.2, y, 5.6, 0, r=0.7, n=5, seed=64)


@quarto
def dorm_2():
    y = em('dorm_2')
    poe('beliche', -6.9, y, 2.0, 90, seed=3, manta='PaintGreen', arrumada=False)
    poe('beliche', -1.9, y, 2.0, 270, seed=4, manta='PaintGreen', arrumada=False)
    P.barricada(-6.6, y, 6.4, 64, w=2.0, seed=1)
    fixa('riscos', 'dorm_2', 'l', 4.4, 1.6, colunas=9, linhas=5)
    fixa('mural_velas', 'dorm_2', 'o', 4.4, 1.7, w=1.4, h=1.0, falta=0.3)
    P.lampiao(-4.6, y, 4.0, 0)
    P.esqueleto(-7.4, y, 4.2, 90, seed=11, pose='encostado', roupa='ClothOlive')
    P.papeis(-4.0, y, 5.0, 0, r=1.1, n=8, seed=65)
    cartas[8] = (-6.9, y + 0.55, 2.0)


@quarto
def dorm_3():
    y = em('dorm_3')
    poe('beliche', 0.7, y, 2.0, 90, seed=7, manta='CastleBanner', arrumada=False)
    espinho(4.6, y, 6.0, 0, seed=9, h=2.6, n=6, r=0.34)
    crosta(3.4, y, 5.2, 0, seed=16, r=1.4)
    fixa('veias', 'dorm_3', 'l', 5.6, 1.5, seed=8, r=1.4, superficie='parede')
    veias(4.0, salas['dorm_3'].topo, 5.4, 0, seed=12, r=1.6, superficie='teto')
    par('armario_metal', 'dorm_3', 'n', 3.2, n=3, portas='fea', cor='LabTeal', seed=23)
    par('mesa_escritorio', 'dorm_3', 'o', 5.4, seed=66, itens=('papel', 'caneca'))
    P.mala(0.6, y, 7.2, 20, seed=2)


@quarto
def banheiro():
    y = em('banheiro')
    for i in range(3):
        x = 8.0 + i * 1.15
        par('vaso', 'banheiro', 'n', x, seed=i)
        poe('divisoria', x + 0.575, y, 0.8, 0, comp=1.5, seed=i, cor='LabTeal')
    for i in range(2): par('chuveiro', 'banheiro', 'n', 12.0 + i * 1.1, seed=i)
    for i, z in enumerate((3.8, 4.8, 5.8, 6.8)): par('pia', 'banheiro', 'l', z, seed=i, quebrado=i == 2, suja=i == 1)
    par('banco_vestiario', 'banheiro', 'o', 5.6, w=1.6, seed=4)
    P.poca_agua(11.4, y, 3.2, 0, r=0.6)
    P.lixeira(13.4, y, 7.5, 0, seed=2)
