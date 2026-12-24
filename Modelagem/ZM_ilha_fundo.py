from ZM_ilha_terreo import *


def dormitorios(o, de):
    s = Sala(o, de, 'corr_1')
    y = s.y
    s.placa('n', -14.6, 1.9, 'DORMITÓRIO 1', cor='LabTeal')
    s.placa('n', -9.2, 1.9, 'DORMITÓRIO 2', cor='LabTeal')
    s.placa('s', -6.8, 1.9, 'CONTROLE DA SONDA', cor='HullRed')
    s.placa('s', 6.8, 1.9, 'CONTROLE DA SONDA', cor='HullRed')
    s.placa('n', 12.35, 1.9, '', simbolo='escada', cor='PaintGreen')
    s = Sala(o, de, 'convivio')
    y, m = s.y, s.k
    sofa_velho(m, -24.9, y, 23.6, 90, 2.2, 'ClothRed', 'Velvet')
    sofa_velho(m, -23.2, y, 21.1, 0, 2.0, 'ClothRed', 'Velvet')
    m.box((-23.1, y + 0.36, 23.5), (0.8, 0.05, 1.2), 'WoodDark', bevel=0.01)
    for sx in (-1, 1):
        for sz in (-1, 1): m.box((-23.1 + sx * 0.33, y + 0.17, 23.5 + sz * 0.52), (0.06, 0.34, 0.06), 'WoodDark')
    solido_caixa(m, -23.5, -22.7, y, y + 0.38, 22.9, 24.1)
    copo(m, -23.0, y + 0.386, 23.2, 'Hazard')
    copo(m, -23.25, y + 0.386, 23.8, 'PlasterSky')
    sinuca(m, -20.4, y, 27.9, 8)
    estante_livros(m, -16.0, y, 23.4, 270, 1.8, 2.1, 5)
    estante_livros(m, -16.0, y, 25.4, 270, 1.8, 2.1, 8)
    m.box((-24.9, y + 0.3, 28.2), (0.6, 0.6, 1.4), 'WoodDark', bevel=0.02)
    monitor_nuvem(m, s.mg, -24.62, y + 0.9, 28.2, 90, 0.8, 0.62, False)
    solido_caixa(m, -25.2, -24.6, y, y + 1.2, 27.5, 28.9)
    mesa_escritorio(-17.4, y, 30.2, 180, 21, itens=('caneca', 'livro'), cor='WoodDark', tampo='WoodDark')
    cadeira(-17.4, y, 29.3, 0, 6, tipo='ripa', cor='WoodLight')
    cadeira(-18.9, y, 30.0, 120, 7, tipo='ripa', cor='WoodLight', caida=True)
    s.par(quadro_avisos, 's', -18.6, 21, y=y + 1.6, w=1.4, titulo='CAMPEONATO')
    relogio(m, -16.0, y + 2.5, 29.2, 270, 3, 12, 0.22)
    vaso_planta(m, -16.6, y, 21.0, 15)
    for nome, x0, x1, sem in (('dorm_a', -15.7, -10.6, 81), ('dorm_b', -10.3, -5.3, 85)):
        s = Sala(o, de, nome)
        y = s.y
        for i, z in enumerate((23.0, 25.3, 27.6)):
            beliche(x0 + 0.64, y, z, 0 if i % 2 else 180, i + sem, manta=('ClothOlive', 'ClothNavy', 'ClothBrown')[i], arrumada=i != 1)
            if (nome, i) not in (('dorm_b', 1), ('dorm_a', 2), ('dorm_a', 0)): beliche(x1 - 0.64, y, z, 180 if i % 2 else 0, i + sem + 4, manta=('ClothBrown', 'ClothOlive', 'ClothNavy')[i], arrumada=i == 2, escada=-1)
        s.par(armario_metal, 'o', 30.3, sem, n=3, portas='fae')
        mala((x0 + x1) / 2 + 0.5, y, 24.6, 40, sem, cor=('ClothBlue', 'ClothRed')[nome == 'dorm_b'], estado='aberta')
    s = Sala(o, de, 'dorm_b')
    esqueleto(-6.3, s.y, 25.2, 160, 87, roupa='operario')
    sanitario(o, de, 'banheiro_1')


def chefia(o, de):
    s = Sala(o, de, 'gerencia')
    y, m, k = s.y, s.k, s.k
    f = mesa_escritorio(8.6, y, 27.6, 0, 31, w=2.0, d=0.9, cor='WoodDark', tampo='WoodDark', itens=('luminaria', 'livro', 'papel', 'telefone', 'livre'))
    cadeira_giratoria(8.6, y, 28.6, 180, 11, cor='Leather')
    esqueleto(8.6, y, 28.6, 180, 89, pose='sentado', roupa='guarda', assento=0.49, cor='ClothBlack', capacete='')
    for x in (7.9, 9.3): cadeira(x, y, 26.3, 0, 9, tipo='ripa', cor='WoodDark')
    estante_livros(m, 12.0, y, 26.4, 270, 2.0, 2.1, 21)
    estante_livros(m, 12.0, y, 24.2, 270, 2.0, 2.1, 22)
    cofre_parede(m, 11.4, y, 22.0, 270)
    sofa_velho(m, 5.85, y, 23.6, 90, 2.0, 'ClothBrown', 'Leather')
    corte_geologico(m, 5.3, y + 1.75, 27.9, 90, 3.0, 1.5)
    vaso_planta(m, 5.8, y, 31.0, 31)
    vaso_planta(m, 5.8, y, 21.0, 33)
    relogio(m, 10.4, y + 2.5, 20.4, 0, 3, 12, 0.22)
    s = Sala(o, de, 'radio')
    y, m = s.y, s.m
    for i, u in enumerate((23.4, 25.0)):
        f = s.par(mesa_escritorio, 'o', u, 41 + i, itens=('papel', 'livre'), cor='ClothOlive', tampo='PlasterOchre')
        radio_mesa(m, s.mg, 16.75, y + 0.76, u + 0.1, 90, i == 0)
    cadeira_giratoria(17.8, y, 23.4, 270, 13)
    esqueleto(17.8, y, 23.4, 270, 91, pose='mesa', roupa='operario', assento=0.49, mesa=0.75)
    s.par(servidor, 'l', 28.4, 14, n=1)
    s.par(quadro_avisos, 'l', 25.2, 23, y=y + 1.6, w=1.8, titulo='FREQUÊNCIAS', fios=True)
    s.par(arquivo_gaveta, 'l', 22.6, 8, n=2)
    s.placa('o', 27.6, 1.9, 'NINGUÉM RESPONDE', cor='LabWhite', letra='HullRed')


def controle(o, de):
    s = Sala(o, de, 'controle')
    y, m = s.y, s.m
    for i, x in enumerate((-5.0, 0.0, 5.0)):
        painel_controle(x, y, 13.05, 0, i + 6, w=2.4 if i % 2 == 0 else 1.8, ligado=i == 1, cor='PlasterMint')
        cadeira_giratoria(x + (0.3, -0.2, 0.4)[i], y, 14.35, 180 + (12, -20, 160)[i], i + 20, caida=i == 2) if i else None
    esqueleto(-0.2, y, 14.35, 160, 93, pose='sentado', roupa='jaleco', assento=0.49)
    s.par(servidor, 'n', -4.0, 15, n=2, portas='-v')
    s.par(quadro_avisos, 'n', 0.2, 25, y=y + 1.6, w=1.8, titulo='TURNO DA NOITE', fios=True)
    s.par(arquivo_gaveta, 'o', 14.6, 9, n=3)
    s.par(armario_metal, 'l', 15.0, 22, n=3, portas='fea')
    relogio(m, -14.0, y + 2.5, 13.2, 90, 3, 12, 0.24)
    s = Sala(o, de, 'passarela_s')
    tubulacao([(-3.8, 7.2, -14.6), (3.8, 7.2, -14.6)], 5, raio=0.1, cor='Hazard', teto=7.6, colide=False, cada=4.6)


def amostras(o, de):
    s = Sala(o, de, 'corr1_s')
    y, m = s.y, s.m
    tubulacao([(-19.8, -1.6, -11.3), (25.8, -1.6, -11.3)], 7, raio=0.12, cor='AirlinerTeal', teto=-1.2, lados=8, colide=False, cada=4.6)
    tubulacao([(-19.8, -1.5, -11.0), (25.8, -1.5, -11.0)], 8, raio=0.06, cor='HullRed', teto=-1.2, lados=8, colide=False, cada=4.6)
    linha_guia(s.k, [(1.0, -9.2), (1.0, -10.0), (-11.0, -10.0), (-11.0, -11.6)], y, 'ClothBlue')
    s.placa('s', -8.3, 1.9, 'ARQUIVO DE TESTEMUNHOS', cor='ClothNavy')
    s.placa('s', 5.9, 1.9, 'LABORATÓRIO', cor='LabTeal')
    s.placa('s', 16.9, 1.9, 'MAPAS', cor='LabTeal')
    s.placa('s', 21.3, 1.9, 'DESCONTAMINAÇÃO', simbolo='chuveiro', cor='PaintGreen')
    s.placa('n', -2.6, 1.9, 'POÇO MESTRE', cor='HullRed')
    s.placa('n', -12.1, 1.9, 'VENTILAÇÃO', cor='LabTeal')
    s.placa('n', 18.6, 1.9, 'DOCA', cor='LabTeal')
    caixote(-5.6, y, -9.38, 3, 11, w=1.2, h=0.5, d=0.6, texto='AMOSTRAS')
    s = Sala(o, de, 'arquivo')
    y, m, k = s.y, s.m, s.k
    fila = ((-18.3, -14.0), (-18.3, -16.6), (-18.3, -19.2), (-15.9, -16.6), (-15.9, -19.2), (-8.4, -14.6), (-8.4, -21.2), (-8.4, -23.8), (-5.6, -14.6), (-5.6, -21.2))
    for i, (x, z) in enumerate(fila): estante_caixas(k, x, y, z, 90, 2.4, 3.0, 6, seed=i + 1, falta=0.3)
    f = mesa_escritorio(-11.2, y, -18.2, 90, 33, w=1.8, itens=('luminaria', 'livro', 'papel', 'pasta', 'livre'), cor='WoodDark', tampo='WoodDark')
    cadeira(-10.35, y, -18.2, 262, 12, tipo='ripa', cor='WoodLight')
    s.cartao((-11.25, y + 0.76, -17.75), 100, 'azul')
    for i in range(3): testemunho(m, (-12.7 + 0.13 * i, y + 0.07, -21.8), (-12.72 + 0.13 * i, y + 0.07, -20.7), 0.055, i + 2)
    caixote(-12.0, y, -22.6, 12, 14, w=1.3, h=0.42, d=0.6, texto='412 M')
    s.placa('s', -11.9, 1.95, 'SOMENTE\nDIREÇÃO', cor='ClothNavy')
    s = Sala(o, de, 'laboratorio')
    y, m = s.y, s.m
    mesa_lab(-0.2, y, -15.2, 90, 14, w=2.4, estante=True, microscopios=2)
    mesa_lab(1.5, y, -19.2, 0, 15, w=2.4, microscopios=1)
    f = mesa_lab(6.4, y, -16.4, 0, 16, w=2.4, estante=False, pia=False, vidros=False, microscopios=1)
    for i in range(3): testemunho(m, (5.5, y + 0.965, -16.55 + 0.13 * i), (6.5, y + 0.965, -16.55 + 0.13 * i), 0.055, i + 8)
    cadeira(1.4, y, -18.1, 170, 13, cor='LabWhite')
    cadeira(6.6, y, -15.2, 190, 14, cor='LabWhite', caida=True)
    s.par(estante_amostras, 's', 0.2, 7, tipo='potes', cor='LabWhite')
    s.par(quadro_negro, 's', 6.2, 4, y=y + 1.65, w=2.8, textos=('ROCHA... ROCHA... CÉU', '03:12'))
    esqueleto(3.6, y, -13.6, 60, 97, roupa='jaleco')
    s.par(armario_metal, 'l', -18.8, 24, n=2, cor='LabWhite', portas='af')
    s = Sala(o, de, 'mapas')
    y, m = s.y, s.m
    mesa_mapa(m, 15.6, y, -17.0, 0)
    corte_geologico(m, 15.6, y + 1.75, -22.0, 0, 5.4, 2.4)
    s.par(arquivo_gaveta, 'o', -18.6, 10, n=3, gavetas=3)
    s.par(quadro_avisos, 'o', -20.9, 27, y=y + 1.65, w=1.5, titulo='ROTAS', fios=True)
    for x in (13.6, 17.6): cadeira(x, y, -15.4, 180 + (x - 15) * 6, round(x), tipo='ripa', cor='WoodLight')
    limpa(o, de, 'limpo_b', banco=('s', 23.2), armario=('l', -14.4), ducha=('o', (-12.7,)))


def azul(o, de):
    s = Sala(o, de, 'azul')
    y, k, g, m = s.y, s.k, s.g, s.m
    x0, x1, z = -19.7, -9.3, -34.5
    k.box(((x0 + x1) / 2, y + 0.16, z + 0.34), (x1 - x0, 0.32, 0.68), 'WoodDark', bevel=0.02)
    k.box(((x0 + x1) / 2, y + 3.02, z + 0.3), (x1 - x0, 0.24, 0.6), 'WoodDark', bevel=0.02)
    for x in (x0 + 0.06, x1 - 0.06): k.box((x, y + 1.61, z + 0.3), (0.12, 2.58, 0.56), 'WoodDark')
    k.box(((x0 + x1) / 2, y + 1.61, z + 0.03), (x1 - x0 - 0.24, 2.58, 0.05), 'Black')
    solido_caixa(k, x0, x1, y, y + 3.1, z, z + 0.66)
    n = 40
    passo = (x1 - x0 - 0.5) / n
    camadas_ = (('Sand', 'SandWet', 'Clay'), ('Clay', 'Sandstone', 'Mud'), ('SandstoneDark', 'BasaltLight', 'Gravel'), ('Basalt', 'BasaltLight', 'RockDark'), ('BasaltDark', 'Basalt', 'SlateDark'), ('SlateDark', 'BasaltDark', 'RoofSlateDark'))
    for i in range(n):
        x = x0 + 0.25 + (i + 0.5) * passo
        for h in (0.335, 2.88): k.tube((x, y + h, z + 0.3), (x, y + h + 0.022, z + 0.3), 0.108, None, 12, 'Brass')
        if i < n - 5:
            a = 'camada', min(5, i * 6 // (n - 5))
            testemunho(k, (x, y + 0.357, z + 0.3), (x, y + 2.878, z + 0.3), 0.088, i + 40, camadas_[a[1]])
        else:
            f = (i - (n - 6)) / 5
            g.push(k.m)
            g.tube((x, y + 0.36, z + 0.3), (x, y + 2.876, z + 0.3), 0.03 + 0.022 * f, None, 10, 'GhostBlue' if f < 0.7 else 'EyeWhite')
            g.stack.pop()
            for q in range(3): k.tube((x, y + 0.9 + q * 0.75, z + 0.3), (x, y + 0.925 + q * 0.75, z + 0.3), 0.092, None, 12, 'Brass')
            for q in range(4):
                a, b = giro(q, 4, 0.088, 0.5)
                k.tube((x + a, y + 0.357, z + 0.3 + b), (x + a, y + 2.878, z + 0.3 + b), 0.006, None, 4, 'BrassDark', (False, False))
        k.box((x, y + 0.22, z + 0.688), (0.16, 0.07, 0.012), 'Paper')
    for i, t in enumerate(('0 M', '100 M', '200 M', '300 M', '400 M', '412 M')): placa(x0 + 0.9 + i * (x1 - x0 - 1.8) / 5, y + 3.02, z + 0.6, 0, texto=t, cor='Brass', letra='Black', h=0.09)
    spot('luz', x1 - 1.0, y + 1.7, z + 1.5, 4, (8, 2.6, 0.5), 'GhostBlue')
    lampada(k, g, -16.4, s.teto, -29.6, 0, 'Fire', 8, 1.5, 0.05, 1, 'sino')
    m.box((-14.4, y + 0.45, -31.5), (1.8, 0.07, 0.42), 'Leather', bevel=0.02)
    for sx in (-0.86, 0.86): m.box((-14.4 + sx, y + 0.21, -31.5), (0.08, 0.42, 0.36), 'BrassDark')
    solido_caixa(m, -15.3, -13.5, y, y + 0.48, -31.7, -31.3)
    m.box((-11.7, y + 0.03, -31.7), (0.5, 0.06, 0.4), 'WoodDark', bevel=0.012)
    m.box((-11.7, y + 0.55, -31.7), (0.09, 1.0, 0.09), 'WoodDark')
    with m.frame(-11.7, y + 1.09, -31.7, 0, 24): m.box((0, 0, 0), (0.62, 0.035, 0.48), 'WoodDark', bevel=0.01)
    solido_caixa(m, -12.0, -11.4, y, y + 1.15, -31.95, -31.45)
    m.box((-12.9, y + 0.72, -31.5), (0.46, 0.04, 0.46), 'WoodDark', bevel=0.01)
    m.tube((-12.9, y, -31.5), (-12.9, y + 0.7, -31.5), 0.04, 0.03, 8, 'BrassDark')
    m.tube((-12.9, y, -31.5), (-12.9, y + 0.03, -31.5), 0.18, None, 12, 'BrassDark')
    solido_caixa(m, -13.13, -12.67, y, y + 0.74, -31.73, -31.27)
    spot('documento', -12.9, y + 0.752, -31.5, 180, (0, 0, 0), 'ilha_azul')
    m.box((-14.4, y + 0.006, -28.9), (1.5, 0.012, 4.9), 'Velvet')
    for s_ in (-1, 1): m.box((-14.4 + s_ * 0.68, y + 0.016, -28.9), (0.05, 0.008, 4.8), 'Brass')


def subsolo(o, de):
    s = Sala(o, de, 'doca')
    y, k, m = s.y, s.k, s.m
    for x, z in ((24.4, -5.6), (24.4, 1.6), (24.4, 8.4)): pilar(k, x, z, y, s.teto, 0.4)
    for z in (-5.6, 1.6, 8.4): viga(k, (16.05, s.teto - 0.2, z), (31.95, s.teto - 0.2, z), 0.4, 0.3, 'MetalPlateDark')
    container(28.6, y, 9.9, 270, 5, comp=6.0, cor='LabTeal', texto='AMOSTRAS', portas=(0, 95))
    empilhadeira(21.6, y, 0.4, 120, 4)
    for i, (x, z, q, h, t) in enumerate(((29.9, -7.6, 1.0, 0, 'AMOSTRAS'), (28.7, -7.7, 0.9, 0, ''), (29.3, -7.65, 0.85, 1.04, 'FRÁGIL'), (31.2, -6.6, 0.9, 0, ''))): caixote(x, y + h, z, 5 * i - 8, i + 20, s=q, texto=t)
    s.par(barril, 'o', -5.7, 9, cor='ClothBlue', simbolo='')
    barreira_concreto(29.8, y, -4.9, 4, 2)
    esqueleto(26.8, y, -1.4, 100, 99, roupa='guarda')
    s.placa('s', 23.4, 2.0, 'AMOSTRAS', seta='dir', cor='ClothNavy')
    s.placa('l', 2.0, 2.0, 'SAÍDA', seta='dir', cor='PaintGreen', luminosa=True)
    poca('doca', 27.2, 4.4, 1.3, y, 3)
    s = Sala(o, de, 'ventilacao')
    y, k, m = s.y, s.k, s.m
    ventilador(k, -8.0, y + 1.74, -3.6, 270, 1.36, 6)
    ventilador(k, -8.0, y + 1.74, 3.6, 270, 1.36, 6, angulo=27)
    ventilador(k, -20.0, y + 1.74, -4.4, 90, 1.36, 6, motor=False, angulo=5)
    duto_ar([(-17.6, -1.45, -8.5), (-17.6, -1.45, 8.5)], 3, w=0.9, h=0.6, teto=s.teto, grelhas=(0,))
    duto_ar([(-17.1, -1.45, 6.4), (-9.0, -1.45, 6.4)], 4, w=0.7, h=0.5, teto=s.teto)
    gerador(-12.6, y, 0.0, 90, 5, cor='AirlinerTeal')
    s.par(barril, 'o', 7.6, 11, cor='PaintGreen', simbolo='')
    entulho_teto(-15.4, y, -6.0, 30, 9, r=0.9, h=0.45)
    s.placa('o', 5.6, 2.0, 'BOMBAS', seta='esq', cor='LabTeal')
    s = Sala(o, de, 'corr1_n')
    y = s.y
    eletrocalha(s.m, (-19.8, -1.75, 11.25), (15.5, -1.75, 11.25), -1.2, 0.5, 6, 4)
    tubulacao([(-19.8, -1.6, 9.3), (15.5, -1.6, 9.3)], 9, raio=0.1, cor='Hazard', teto=-1.2, lados=8, colide=False, cada=4.6)
    s.placa('n', 4.4, 1.9, 'SALA ELÉTRICA', simbolo='raio', cor='Hazard', letra='Black')
    s.placa('n', -12.8, 1.9, 'COMPRESSORES', cor='LabTeal')
    s.placa('s', -12.1, 1.9, 'VENTILAÇÃO', cor='LabTeal')
    s.placa('n', 12.3, 1.9, '', simbolo='escada', cor='PaintGreen')
    s = Sala(o, de, 'eletrica')
    quadro_eletrico(s.k, s.g, -0.4, s.y, 17.5, 180, 6, 3, teto=s.teto, seed=5)
    transformador(s.k, s.g, 5.1, s.y, 13.6, 90)
    s.par(servidor, 'o', 13.3, 17, n=2, ligado=True)
    esqueleto(1.0, s.y, 15.2, 20, 103, roupa='operario')
    s = Sala(o, de, 'compressores')
    for i, x in enumerate((-17.4, -14.6, -11.8)): compressor(s.k, x, s.y, 16.6, 180, ('HullRed', 'HullRed', 'ClothBlue')[i])
    tubulacao([(-18.8, -1.8, 17.1), (-7.0, -1.8, 17.1), (-7.0, -1.8, 13.0)], 10, raio=0.08, cor='AirlinerTeal', teto=s.teto, valvulas=(0,), colide=False, cada=4.6)


def fundo_do_poco(o, de):
    s = Sala(o, de, 'gal_n')
    k = s.k
    for nome, z, itens in (('gal_n', 14.05, ((0.0, 0.17, 'AirlinerTeal'), (0.42, 0.09, 'HullRed'))), ('gal_s', -11.35, ((0.0, 0.17, 'Rust'), (0.42, 0.09, 'Hazard')))):
        s = Sala(o, de, nome)
        for h, r, cor in itens:
            for a, b in (((-19.9, -1.9), (1.9, 19.9)) if nome == 'gal_s' else ((-19.9, -5.4), (-3.4, 14.8), (17.0, 19.9))): cano(s.k, [(a, s2 + 2.35 + h * 0.75, z), (b, s2 + 2.35 + h * 0.75, z)], r, cor, cada=2.37)
    s = Sala(o, de, 'gal_n')
    alga(-14.6, s.teto, 12.2, 0, 3, comp=0.9)
    fungo(-17.6, s.y, 11.45, 0, 2, h=0.4)
    s.placa('n', -14.9, 2.0, 'ALOJAMENTO', seta='dir', cor='Hazard', letra='Black')
    s.placa('n', 14.35, 2.0, '', simbolo='escada', cor='HullRed')
    s = Sala(o, de, 'gal_s')
    alga(-7.4, s.teto, -12.6, 20, 5, comp=1.0)
    s.placa('s', -5.6, 2.0, 'VÁLVULAS', cor='LabTeal')
    s.placa('s', 7.6, 2.0, 'MERGULHO', cor='ClothNavy')
    entulho_teto(14.72, s.y, -14.1, 15, 12, r=0.6, h=0.4)
    for nome, x0, x1 in (('gal_o', -19.9, -7.6), ('gal_l', 7.6, 19.9)):
        s = Sala(o, de, nome)
        cano(s.k, [(x0, s2 + 2.4, 1.38), (x1, s2 + 2.4, 1.38)], 0.16, 'AirlinerTeal')
    s = Sala(o, de, 'bombas')
    y, k, m = s.y, s.k, s.m
    for i, z in enumerate((-9.6, -3.4, 7.2)):
        bomba_gigante(k, -32.4, y, z, 270, ('AirlinerTeal', 'AirlinerTeal', 'HullRed')[i])
        cano(k, [(-34.5, y + 0.95, z + 0.75), (-36.6, y + 0.95, z + 0.75), (-36.6, -2.0, z + 0.75), (-37.95, -2.0, z + 0.75)], 0.4, ('AirlinerTeal', 'AirlinerTeal', 'HullRed')[i], lados=14, cada=1.8)
        solido_caixa(k, -37.25, -35.95, y + 0.4, -1.8, z + 0.05, z + 1.45)
    cano(k, [(-37.3, -1.75, -14.2), (-37.3, -1.75, 14.2)], 0.24, 'MetalPlate', lados=12)
    for z in (-11.5, -3.5, 4.5, 11.0): trelica(k, (-37.9, -1.05, z), (-20.4, -1.05, z), 0.7, 12)
    quadro_eletrico(k, s.g, -20.3, s2, 7.2, 270, 3, 1, seed=8)
    esqueleto(-27.4, s2, 12.2, 80, 105, roupa='operario')
    alga(-26.0, s.teto - 0.74, -3.5, 0, 9, comp=1.6)
    s.na(alga, 'o', 1.8, 2.4, 11, tipo='parede', comp=1.6, w=1.6)
    s.placa('l', -3.2, 2.7, 'GALERIAS', cor='LabTeal')
    holofote(-24.2, s2, 13.6, 190, 5, alcance=12.0, forca=2.4)
    s = Sala(o, de, 'cisterna')
    y, k, m = s.y, s.k, s.m
    for i, (x, z) in enumerate(((25.6, -8.1), (30.4, 5.9), (27.8, 3.4), (33.0, 9.4))): alga(x, s.teto - (0.35 if abs(z) in (5.9, 11.9) else 0.0), z, 30 * i, i + 20, comp=1.0 + 0.15 * (i % 3), w=1.2)
    holofote(21.4, s2, 5.2, 110, 6, alcance=13.0, forca=2.6)
    esqueleto(35.6, s2, 0.4, 92, 107, roupa='mergulhador')
    caixote(27.4, y, -6.8, 24, 31, s=0.9)
    barril(32.4, y, 7.6, 40, 13, cor='Rust', simbolo='', deitado=True)
    s.placa('o', 2.6, 2.6, 'NÃO ACENDER LUZ\nNA ÁGUA', cor='Hazard', letra='Black')
    s = Sala(o, de, 'valvulas')
    y, k, m = s.y, s.k, s.k
    for i, (h, r, cor) in enumerate(((0.7, 0.13, 'AirlinerTeal'), (1.25, 0.1, 'HullRed'), (1.75, 0.13, 'Hazard'))):
        cano(m, [(-11.98, y + h, -21.1), (-2.02, y + h, -21.1)], r, cor, cada=1.6)
        for q in range(4): valvula(m, (-10.6 + q * 2.4 + 0.5 * (i % 2), y + h + r * 0.2, -21.1 + r), 0.17, 'z', ('HullRed', 'Hazard', 'PaintGreen')[(i + q) % 3])
    for x in (-9.4, -4.6): m.box((x, y + 1.0, -21.42), (0.12, 2.0, 0.12), 'MetalPlateDark')
    m.solid(m.m, [(x, h, z) for x in (-11.98, -2.02) for h in (y + 0.5, y + 1.95) for z in (-21.45, -20.95)])
    s.par(painel_controle, 'o', -18.2, 27, w=1.2, ligado=True, cor='SteelGrayLight', tela='Fire')
    s.par(armario_metal, 'n', -10.6, 26, n=2, portas='fa', cor='ClothOlive')
    s = Sala(o, de, 'mergulho')
    y, k, m = s.y, s.k, s.m
    a = Kit('agua;mergulho.tanque')
    bacia(k, a, 5.2, y, -19.7, 0, 3.8, 2.8, 0.5)
    a.bake()
    for x in (3.0, 7.4): k.box((x, y + 1.5, -21.9), (0.16, 3.0, 0.16), 'Hazard', solid=True)
    viga(k, (2.8, y + 3.1, -21.9), (7.6, y + 3.1, -21.9), 0.24, 0.18, 'Hazard')
    k.box((5.2, y + 3.1, -20.7), (0.16, 0.2, 2.3), 'Hazard')
    k.tube((5.2, y + 3.0, -19.9), (5.2, y + 0.42, -19.9), 0.02, None, 6, 'MetalDark')
    for i, z in enumerate((-16.2, -17.2, -18.2)):
        escafandro(m, 10.5, y, z, 270, ('ClothKhaki', 'ClothOlive', 'ClothKhaki')[i])
    m.box((-0.6, y + 0.45, -21.9), (1.8, 0.06, 0.6), 'WoodDark', bevel=0.01)
    for sx in (-0.75, 0.75): m.box((-0.6 + sx, y + 0.21, -21.9), (0.08, 0.42, 0.5), 'MetalPlateDark')
    solido_caixa(m, -1.5, 0.3, y, y + 0.48, -22.2, -21.6)
    for i, x in enumerate((-1.15, -0.55)): capacete_mergulho(m, x, y + 0.48, -21.9, 10 - 24 * i)
    s.par(cilindro_gas, 'o', -21.0, 14, n=3)
    banco_vestiario(8.6, y, -15.6, 0, 12, w=1.6, cor='LabTeal')
    s.placa('s', 1.5, 2.0, 'MÁXIMO 9 MINUTOS', cor='ClothNavy')
    poca('mergulho', 2.2, -16.4, 1.0, y, 5)


def noite(o, de):
    s = Sala(o, de, 'noite')
    y, m = s.y, s.m
    beliche(-12.36, y, 16.0, 180, 95, manta='ClothOlive', arrumada=True)
    beliche(-12.36, y, 18.3, 0, 96, manta='ClothNavy', arrumada=False)
    s.par(armario_metal, 's', -9.6, 28, n=3, portas='fae')
    s.par(cabide_parede, 'l', 16.6, 6, n=4, cor='Hazard')
    s.placa('l', 17.7, 2.45, 'TURNO DA NOITE', cor='Hazard', letra='Black')
    relogio(m, -7.4, y + 2.7, 14.7, 0, 3, 12, 0.24)


def amarelo(o, de):
    s = Sala(o, de, 'amarelo')
    y, k, g, m = s.y, s.k, s.g, s.m
    cx, cz = -5.6, 25.8
    mesa_longa(k, cx, y, cz, 0, 6.6, 1.25, 'ClothNavy')
    rng = random.Random(3)
    comida = (None, 'Meat', 'MossGreen', 'PlasterOchre', None)
    n = 15
    for lado in (-1, 1):
        for i in range(n):
            x = cx - 3.02 + i * 6.04 / (n - 1)
            prato(k, x, y + 0.775, cz + lado * 0.44, rng.choice(comida), False, 0 if lado > 0 else 180)
            k.box((x + 0.155, y + 0.778, cz + lado * 0.44), (0.012, 0.005, 0.17), 'MetalLight')
            if i % 2 == 0: copo(k, x + 0.12, y + 0.775, cz + lado * 0.22, rng.choice(('PlasterSky', 'Velvet')))
    for x in (-2.2, 0.0, 2.2): vela(k, g, cx + x, y + 0.775, cz + 0.02, 0.22)
    for x in (-1.1, 1.1):
        torno_y(k, [(0.1, y + 0.775), (0.17, y + 0.83), (0.18, y + 0.95), (0.165, y + 0.95), (0.15, y + 0.84)], 'LabTeal', 14, cx + x, cz)
        k.tube((cx + x, y + 0.9, cz), (cx + x, y + 0.905, cz), 0.16, None, 14, 'Meat')
    for i in range(6):
        for lado in (-1, 1):
            if (i, lado) == (4, -1): continue
            cadeira(cx - 2.75 + i * 1.1, y, cz + lado * 1.0, 180 if lado > 0 else 0, i + 30, tipo='ripa', cor='WoodLight')
    for pilha, (x, z) in enumerate(((1.65, 23.2), (1.72, 24.7), (0.9, 23.6), (1.35, 23.9), (1.0, 24.3))):
        for i in range(rng.randrange(5, 12)): torno_y(k, [(0.06, y + 0.001 + i * 0.0135), (0.12, y + 0.014 + i * 0.0135)], 'EyeWhite', 10, x + rng.uniform(-0.01, 0.01), z + rng.uniform(-0.01, 0.01))
    for i, (x, z, yaw) in enumerate(((-12.36, 24.2, 180), (-12.36, 26.6, 180))): cama_ferro(x + 0.0, y, z, yaw, i + 9, manta=('PlasterPeach', 'PlasterSky')[i], arrumada=True, cor='MetalLight')
    areia(k, y)
    barco_pequeno(0.35, y + 0.16, 28.7, 214, 2, k=k, g=g, v=s.v)
    lampada(k, g, cx, s.teto, cz, 0, 'Fire', 10, 2.4, 0.06, 0.8, 'sino')
    spot('luz', 0.6, y + 2.2, 28.2, 4, (6, 1.3, 0.6), 'Flash')
    s.par(cabide_parede, 'o', 29.0, 8, n=3, cor='LifeVest')
    relogio(m, -13.0, y + 2.6, 22.6, 90, 3, 12, 0.24)
    s.peca(quadro_mar, 'n', cx, y=1.7)
    spot('documento', cx + 1.38, y + 0.786, cz - 0.02, 180, (0, 0, 0), 'ilha_amarelo')


def areia(k, y):
    borda = [(2.0, 25.0), (1.0, 25.3), (0.0, 26.1), (-0.9, 27.2), (-1.7, 28.2), (-2.7, 29.2), (-3.4, 30.5)]
    n = 5
    for i in range(len(borda) - 1):
        for j in range(n):
            f = lambda b, t: (b[0] + (2.0 - b[0]) * t, y + 0.012 + 0.16 * step(0, 0.7, t) * (1 if t > 0 else 0) + 0.018 * math.sin(b[0] * 5 + t * 9) * step(0, 0.3, t), b[1] + (30.5 - b[1]) * t)
            a, b, c, d = f(borda[i], j / n), f(borda[i + 1], j / n), f(borda[i + 1], (j + 1) / n), f(borda[i], (j + 1) / n)
            pts = [p for q, p in enumerate((a, b, c, d)) if all((Vector(p) - Vector(r)).length > 1e-4 for r in (a, b, c, d)[:q])]
            if len(pts) < 3: continue
            q = k.face(pts, 'SandWet' if j == 0 else 'Sand', True)
            q.normal_update()
            if q.normal.y < 0: q.normal_flip()


def quadro_mar(k, x, y, z, yaw=0, w=2.6, h=1.2):
    with k.frame(x, y, z, yaw):
        k.box((0, 0, 0.025), (w, h, 0.05), 'Brass', bevel=0.014)
        a, b = w / 2 - 0.09, h / 2 - 0.09
        k.face([(-a, -0.05, 0.058), (a, -0.05, 0.058), (a, b, 0.058), (-a, b, 0.058)], 'PlasterPeach')
        k.face([(-a, -b, 0.058), (a, -b, 0.058), (a, -0.05, 0.058), (-a, -0.05, 0.058)], 'WaterDeep')
        k.face([(-a, -b, 0.065), (a, -b, 0.065), (a * 0.6, -b * 0.55, 0.065), (-a * 0.3, -b * 0.7, 0.065)], 'Sand')
        k.face([(math.cos(math.tau * i / 14) * 0.14 + 0.5, 0.1 + math.sin(math.tau * i / 14) * 0.14, 0.065) for i in range(14)], 'EyeWhite')
        for i in range(3): k.face([(-0.7 + i * 0.32 + u, -0.02 + v, 0.066) for u, v in ((-0.07, 0.0), (0.07, 0.0), (0.05, 0.03), (0.005, 0.03), (0.005, 0.12), (-0.005, 0.12), (-0.005, 0.03), (-0.05, 0.03))], 'TimberRed')


def fundo(o, de):
    s = Sala(o, de, 'escada_f')
    s.placa('n', 15.9, 3.9, 'BOCA DO POÇO', cor='HullRed')
    s = Sala(o, de, 'camera')
    y, k, g, m = s.y, s.k, s.g, s.k
    carretel(m, 11.2, y, 13.0, 90, 0.8, 1.2, 'Hazard')
    m.path([(10.4, y + 1.2, 13.0), (9.0, y + 2.35, 13.0), (7.4, y + 2.6, 13.0)], 0.022, 6, 'Hazard')
    m.tube((7.4, y + 2.6, 12.85), (7.4, y + 2.6, 13.15), 0.2, None, 14, 'MetalLight')
    for q in (-0.22, 0.22):
        m.tube((6.9, y, 13.0 + q * 3), (7.4, y + 2.6, 13.0 + q), 0.05, None, 8, 'Hazard')
        m.tube((8.1, y, 13.0 + q * 3), (7.4, y + 2.6, 13.0 + q), 0.05, None, 8, 'Hazard')
    m.tube((7.2, y + 2.6, 13.0), (7.2, y + 0.06, 13.0), 0.02, None, 6, 'Hazard')
    m.tube((7.2, y, 13.0), (7.2, y + 0.05, 13.0), 0.5, None, 18, 'MetalPlateDark')
    m.tube((7.2, y + 0.05, 13.0), (7.2, y + 0.07, 13.0), 0.12, None, 12, 'Black')
    for q in (-1, 1): m.solid(m.m, [(x, h, 13.0 + q * z) for x, h, z in ((6.8, y, 0.74), (7.0, y, 0.74), (6.8, y, 0.5), (7.0, y, 0.5), (7.35, y + 2.6, 0.2), (7.45, y + 2.6, 0.2), (8.0, y, 0.74), (8.2, y, 0.74), (8.0, y, 0.5), (8.2, y, 0.5))])
    sonda_camera(m, s.mg, 5.6, y, 16.7, 0)
    f = s.par(mesa_escritorio, 's', 8.0, 51, w=2.2, itens=('papel', 'livre'), cor='SteelGrayLight')
    for i, x in enumerate((7.3, 8.05, 8.8)): monitor_nuvem(m, s.mg, x, y + 1.02, 9.78, 0, 0.64, 0.5, i < 2)
    monitor_nuvem(m, s.mg, 8.05, y + 1.56, 9.78, 0, 0.64, 0.5, True)
    cadeira_giratoria(7.9, y, 10.75, 188, 17)
    esqueleto(7.9, y, 10.75, 188, 113, pose='sentado', roupa='jaleco', assento=0.49)
    spot('luz', 8.0, y + 1.3, 10.6, 12, (5, 1.6, 2.2), 'GhostBlue')
    s.par(quadro_negro, 'l', 12.0, 5, y=y + 1.7, w=2.4, textos=('NUVEM = LÁ EMBAIXO', '412 M'))
    limpa(o, de, 'limpo_c', banco=('n', 7.4), armario=('l', 19.6), ducha=('o', (19.0, 20.2)))
    s = Sala(o, de, 'antecamara')
    y, k, g, m = s.y, s.k, s.g, s.m
    pegadas(m, [(0.25, 10.0), (0.5, 11.4), (1.6, 12.4), (3.7, 12.6)], y, 'Black')
    s.par(banco_vestiario, 'n', -2.4, 16, w=1.6)
    s.na(cabide_parede, 'n', 1.6, seed=9, n=4, casacos='1101', cor='ClothBlack')
    s.placa('s', 2.9, 1.8, 'NÃO CORRA', cor='HullRed')
    lampada_emergencia(-3.1, y + 2.75, 9.3, 0, 3, alcance=5.0, forca=1.4)
    poca('fundo', -1.8, 11.4, 0.9, y, 9)


def vermelha(o, de):
    c = de('vermelha')
    usar(c.m, c.mg, c.mv, c.mc)
    r, a = 4.72, 30.93
    gravata(math.sin(math.radians(a)) * r, s3 + 1.05, math.cos(math.radians(a)) * r, a, 1, k=c.k, raio=0.03)
    spot('documento', math.sin(math.radians(196)) * 5.5, s3 + 0.012, math.cos(math.radians(196)) * 5.5, 16, (0, 0, 0), 'ilha_vermelho')


def poco_moveis(o, de):
    c = de('poco')
    usar(c.m, c.mg, c.mv, c.mc)
    k, m = c.k, c.m
    a = math.radians(286)
    with k.frame(math.sin(a) * 2.7, s1 - 0.12, math.cos(a) * 2.7, 286 + 90 - 90, 3, -4):
        w = 1.05
        k.box((0, 0.05, 0), (2 * w, 0.1, 2 * w), 'MetalPlateDark', solid=True)
        k.box((0, 2.45, 0), (2 * w, 0.1, 2 * w), 'MetalPlateDark')
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * (w - 0.05), 1.25, sz * (w - 0.05)), (0.09, 2.3, 0.09), 'Hazard')
        for lado in (90, 180, 270):
            with k.frame(0, 0, 0, lado):
                for i in range(8): k.box((-w + 0.16 + i * (2 * w - 0.32) / 7, 1.25, w - 0.05), (0.025, 2.3, 0.025), 'MetalPlate')
                k.box((0, 0.7, w - 0.05), (2 * w - 0.18, 0.06, 0.05), 'MetalPlate')
                k.solid(k.m, [(x, h, z) for x in (-w, w) for h in (0.1, 2.4) for z in (w - 0.09, w)])
        for s_ in (-0.4, 0.4): k.box((s_, 2.6, 0), (0.1, 0.24, 1.2), 'MetalPlateDark')
        k.tube((0, 2.62, -0.5), (0, 2.62, 0.5), 0.14, None, 12, 'HullRed')
        chao = k.m @ Vector((0, 0.1, 0))
    b = [math.radians(v) for v in (274, 298)]
    for v in b: k.tube((math.sin(v) * 4.0, s2, math.cos(v) * 4.0), (math.sin(v) * 4.0, t0 - 0.36, math.cos(v) * 4.0), 0.07, None, 8, 'SteelGrayDark', solid=True)
    for h in (s2 + 1.6, s1 - 1.2, s1 + 3.4): k.tube((math.sin(b[0]) * 4.0, h, math.cos(b[0]) * 4.0), (math.sin(b[1]) * 4.0, h, math.cos(b[1]) * 4.0), 0.05, None, 6, 'SteelGrayDark')
    y = s2
    bomba_agua(3.0, y, 3.4, 40, 11, escala=1.2)
    holofote(-3.6, y, 3.6, 130, 7, alcance=10.0, forca=2.2)
    sacos_areia([(3.2, y, -3.4), (4.3, y, -2.3)], 3, fileiras=3)
    barril(-4.6, y, -1.8, 20, 15, cor='Rust', simbolo='')
    poca('poco', 1.6, -2.6, 1.5, y, 12)
    poca('poco', -1.4, 2.9, 1.2, y, 13)


def tudo(o, de):
    terreo(o, de)
    for f in (dormitorios, chefia, controle, amostras, azul, subsolo, fundo_do_poco, noite, amarelo, fundo, vermelha, poco_moveis): f(o, de)
