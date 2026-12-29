from LUGAR_porto_comercio_kit import *

eixoZ, meiaZ, beira, sobe, lanterna = 2.75, 11.25, 8.66, 0.36, 2.0
verde = 'PaintGreen'
galeria, laje_alta = 4.3, 7.9


def alturaTelha(z): return beira + (meiaZ - abs(z - eixoZ)) * sobe


def estrutura(o):
    c = o.corpo('mercado', fora=[(1.05, 'barra_verde'), (1.2, 'faixa_verde'), (None, 'porto_ocre')], te=0.5, acesas=0.0, cor_soco='ConcreteDark')
    s = {}
    s['saguao'] = c.sala('saguao', -16.5, 16.5, -8, 13.5, 0.2, 8.4, piso='ladrilho', parede='porto_creme', cobre=0)
    alto = dict(piso='ladrilho_vinho', parede='porto_creme', teto='PlasterWhite', dentro=True, laje=0.4, cobre=0)
    s['mez_s'] = c.sala('mez_s', -16.5, 16.5, -8, -4.8, galeria, 4.3, **alto)
    s['mez_o'] = c.sala('mez_o', -16.5, -13.3, -4.8, 5.5, galeria, 4.3, **alto)
    s['mez_l'] = c.sala('mez_l', 13.3, 16.5, -4.8, 5.5, galeria, 4.3, **alto)
    for q in ((-16.5, 16.5, -8, -4.8), (-16.5, -13.3, -4.8, 5.5), (13.3, 16.5, -4.8, 5.5)): c.solido(*q, galeria - 0.4, galeria, verde)
    s['camara'] = c.sala('camara', -16.5, -9.6, -13.5, -8.5, 0.2, 3.3, piso='branco', parede='parede_azulejo', teto='PlasterWhite')
    s['deposito'] = c.sala('deposito', -9.1, 3.0, -13.5, -8.5, 0.2, 3.3, piso='cimento', parede='porto_branco', teto='PlasterWhite')
    s['escritorio'] = c.sala('escritorio', 3.4, 9.4, -13.5, -8.5, 0.2, 3.3, piso='taco', parede='porto_menta', teto='PlasterWhite')
    for k, y, h in ((0, 0.2, 3.3), (1, galeria, 3.1), (2, laje_alta, 2.9)): s['escada%d' % k] = c.sala('escada%d' % k, 9.9, 16.5, -13.5, -8.5 if k < 2 else -9.5, y, h, piso='granilite', parede='parede_azulejo', teto='PlasterWhite')
    for nome, x0, x1, parede in (('barbearia', -16.5, -8.8, 'porto_azul'), ('sapataria', -8.4, 0.2, 'porto_pessego'), ('ervas', 0.6, 9.4, 'porto_menta')): s[nome] = c.sala(nome, x0, x1, -13.5, -8.5, galeria, 3.1, piso='taco', parede=parede, teto='PlasterWhite')
    s['laje'] = c.sala('laje', -17, 9.4, -14, -8.5, laje_alta, ceu=True, piso='cimento')
    c.parapeito(s['laje'], 1.0, 0.25, cor='PlasterWhite')
    return c, s


def aberturas(c):
    for x in (-6, 6): c.abre('saguao', 'fora', 'n', x, 4.0, 4.0, 'portao')
    c.abre('saguao', 'fora', 'l', 1.6, 3.6, 3.3, 'portao', flecha=0.7)
    for x in (-13, 0, 13): c.janela('saguao', 'n', x, 2.8, 2.3, 1.0, 'janela_arco')
    for x in (-13, -6, 0, 6, 13): c.janela('saguao', 'n', x, 3.0, 2.0, 5.5, 'janela_arco')
    for lado in 'ol':
        for z in (-2.6, 2.2): c.janela('mez_' + lado, lado, z, 2.4, 2.2, 1.0, 'janela_arco')
        c.janela('saguao', lado, 10.6, 2.8, 2.4, 4.9, 'janela_arco')
    c.janela('saguao', 'l', -3.2, 2.2, 1.9, 1.0, 'janela_arco')
    for z in (-3.0, 1.6): c.janela('saguao', 'o', z, 2.4, 1.9, 1.0, 'janela_arco')
    c.porta('saguao', 'camara', 's', -11.2, 1.6, 2.5)
    c.porta('saguao', 'deposito', 's', -1.0, 1.8, 2.6)
    c.porta('saguao', 'escritorio', 's', 7.8, 1.3, 2.5)
    c.abre('saguao', 'escada0', 's', 10.72, 1.5, 2.7, 'vao')
    c.porta('deposito', 'fora', 's', -6.4, 2.2, 2.7)
    c.janela('deposito', 's', -1.0, 2.0, 1.0, 1.9)
    c.janela('escritorio', 's', 6.4, 2.4, 1.5, 0.95)
    for nome, x, w in (('barbearia', -12.6, 3.0), ('sapataria', -4.1, 3.0), ('ervas', 5.0, 3.0)): c.abre('mez_s', nome, 's', x, w, 2.7, 'vao')
    c.abre('mez_s', 'escada1', 's', 10.72, 1.5, 2.7, 'vao')
    for nome, x in (('barbearia', -14.6), ('barbearia', -10.6), ('sapataria', -6.2), ('sapataria', -2.0), ('ervas', 2.8), ('ervas', 7.2)): c.janela(nome, 's', x, 2.0, 1.6, 0.95)
    c.janela('barbearia', 'o', -11, 2.0, 1.6, 0.95)
    c.janela('escada1', 'l', -11.0, 2.0, 0.8, 1.95)
    c.porta('escada2', 'laje', 'o', -12.62, 1.4, 2.5, folha=False, tipo='vao')
    c.escada('saguao', 'mez_o', -15.55, 11.8, 's', 1.8, material='concreto', guarda='ferro')
    c.escada('saguao', 'mez_l', 15.55, 11.8, 's', 1.8, material='concreto', guarda='ferro')
    for k in (0, 1): c.escada('escada%d' % k, 'escada%d' % (k + 1), 11.4, -10.45, 'l', 1.6, 'U', escada_cor('LabWhite', 'LabTeal'), 'd', 'ferro')
    y = galeria
    c.guardas.append(('ferro', [[(-13.34, y, 5.46), (-13.34, y, -4.76), (13.34, y, -4.76), (13.34, y, 5.46)]]))
    c.guardas.append(('ferro', [[(-14.6, y, 5.46), (-13.34, y, 5.46)]]))
    c.guardas.append(('ferro', [[(13.34, y, 5.46), (14.6, y, 5.46)]]))


def ferragem(b):
    xs, zs = (-13.3, -9.3, -2.6, 2.6, 9.3, 13.3), (-4.9, 10.4)
    alto = 8.3
    for x in xs:
        for z in zs:
            if abs(x) > 13 and z > 0: continue
            b.k.tijolo(x - 0.26, 0.2, z - 0.26, x + 0.26, 0.62, z + 0.26, 'Concrete')
            b.k.torneia([(0.2, 0.62), (0.15, 0.78), (0.13, 1.0), (0.11, alto - 0.5), (0.2, alto - 0.3), (0.2, alto)], verde, 10, (x, 0, z), liso=False)
            b.solido(x - 0.24, 0.2, z - 0.24, x + 0.24, 0.62, z + 0.24)
            b.solido(x - 0.13, 0.62, z - 0.13, x + 0.13, alto, z + 0.13)
            for s_ in (-1, 1):
                b.d.tube((x, alto - 1.0, z), (x, alto, z + s_ * 0.95), 0.045, sides=4, color=verde)
                b.d.tube((x, alto - 1.0, z), (x + s_ * 0.95, alto, z), 0.045, sides=4, color=verde)
    for z in zs: b.k.tijolo(-16.5, alto, z - 0.09, 16.5, alto + 0.22, z + 0.09, verde)
    for x in (-13.3, -9.3, -2.6, 2.6, 9.3, 13.3):
        zi = [-8.0 + 21.5 * i / 10 for i in range(11)]
        cimo = lambda z: min(alturaTelha(z), alturaTelha(eixoZ + lanterna)) - 0.34
        b.k.tijolo(x - 0.07, alto + 0.02, -8.0, x + 0.07, alto + 0.2, 13.5, verde)
        for p, q in ((-8.0, eixoZ - lanterna), (eixoZ - lanterna, eixoZ + lanterna), (eixoZ + lanterna, 13.5)): b.k.tube((x, cimo(p), p), (x, cimo(q), q), 0.085, sides=4, color=verde, twist=math.pi / 4)
        for i in range(1, 10):
            z, w = zi[i], zi[i + 1] if zi[i] < eixoZ - 0.1 else zi[i - 1]
            if cimo(z) - alto < 0.4: continue
            b.d.tube((x, alto + 0.15, z), (x, cimo(z), z), 0.04, sides=4, color=verde, caps=(False, False))
            b.d.tube((x, alto + 0.15, z), (x, cimo(w), w), 0.035, sides=4, color=verde, caps=(False, False))
    b.k.tijolo(-13.3, alto + 0.21, eixoZ - 0.08, 13.3, alto + 0.38, eixoZ + 0.08, verde)


def telhas(b):
    x0, x1, fim = -17.6, 17.6, 14.2
    alta = lambda z: alturaTelha(z)
    baixoN, baixoS = eixoZ + meiaZ + 0.75, eixoZ - meiaZ - 0.02
    zn, zs = eixoZ + lanterna, eixoZ - lanterna
    agua(b, (x0, alta(baixoN), baixoN), (x1, alta(baixoN), baixoN), (x1, alta(zn), zn), (x0, alta(zn), zn), 'telha_barro', seed=5)
    agua(b, (x1, alta(baixoS), baixoS), (x0, alta(baixoS), baixoS), (x0, alta(zs), zs), (x1, alta(zs), zs), 'telha_barro', seed=6)
    for a, c in ((x0, -fim), (fim, x1)):
        agua(b, (a, alta(zn), zn), (c, alta(zn), zn), (c, alta(eixoZ), eixoZ), (a, alta(eixoZ), eixoZ), 'telha_barro', seed=7)
        agua(b, (c, alta(zs), zs), (a, alta(zs), zs), (a, alta(eixoZ), eixoZ), (c, alta(eixoZ), eixoZ), 'telha_barro', seed=8)
        b.k.tube((a, alta(eixoZ) + 0.03, eixoZ), (c, alta(eixoZ) + 0.03, eixoZ), 0.14, sides=6, color='TimberRedDark')
    y0, y1 = alta(zn) - 0.28, alta(zn) + 1.35
    for z, s_ in ((zn, 1), (zs, -1)):
        with b.frame(0, 0, z, 0 if s_ > 0 else 180):
            b.k.tijolo(-fim, y0, -0.1, fim, y0 + 0.42, 0.06, 'PlasterWhite')
            b.k.tijolo(-fim, y1 - 0.16, -0.1, fim, y1, 0.06, verde)
            n = 14
            for i in range(n + 1): b.k.tijolo(-fim + (2 * fim - 0.14) * i / n, y0 + 0.42, -0.1, -fim + (2 * fim - 0.14) * i / n + 0.14, y1 - 0.16, 0.06, verde, sem='bc')
            for i in range(n):
                a, c = -fim + (2 * fim - 0.14) * i / n + 0.14, -fim + (2 * fim - 0.14) * (i + 1) / n
                b.v.quad((a, y0 + 0.42, -0.02), (c, y0 + 0.42, -0.02), (c, y1 - 0.16, -0.02), (a, y1 - 0.16, -0.02), 'Glass')
                b.v.quad((c, y0 + 0.42, -0.03), (a, y0 + 0.42, -0.03), (a, y1 - 0.16, -0.03), (c, y1 - 0.16, -0.03), 'Glass')
            b.solido(-fim, y0, -0.1, fim, y1, 0.06)
    for x, g in ((-fim, -90), (fim, 90)):
        with b.frame(x, 0, eixoZ, g):
            b.k.tijolo(-lanterna, y0, -0.1, lanterna, y1, 0.06, 'PlasterWhite')
            b.k.pol([(-lanterna, y1, 0.06), (lanterna, y1, 0.06), (0, y1 + 0.78, 0.06)], 'PlasterWhite')
            b.k.pol([(lanterna, y1, -0.1), (-lanterna, y1, -0.1), (0, y1 + 0.78, -0.1)], 'PlasterCream')
            b.solido(-lanterna, y0, -0.1, lanterna, y1 + 0.3, 0.06)
    s2 = 0.78 / lanterna
    for s_ in (1, -1):
        z0, h0 = eixoZ + s_ * (lanterna + 0.45), y1 + 0.05 - 0.45 * s2
        p = [(-fim - 0.4, h0, z0), (fim + 0.4, h0, z0), (fim + 0.4, y1 + 0.83, eixoZ), (-fim - 0.4, y1 + 0.83, eixoZ)]
        if s_ < 0: p = [p[1], p[0], p[3], p[2]]
        agua(b, *p, 'telha_barro', seed=9 + s_)
    b.k.tube((-fim - 0.45, y1 + 0.87, eixoZ), (fim + 0.45, y1 + 0.87, eixoZ), 0.14, sides=6, color='TimberRedDark')
    for x, g in ((-16.75, -90), (16.75, 90)): oitao(b, x, eixoZ, g, meiaZ * 2, 8.6, meiaZ * sobe, 0.5, 'porto_ocre', 'porto_creme', [(0.0, 3.4, 0.45, 2.1, 'janela')], 4)


def fachada(o, c):
    depois(c, telhas)
    depois(c, ferragem)
    letreiro(c, 'MERCADO MUNICIPAL', 0, 4.55, 14.0, 0, 6.4, 0.8, 'PaintGreen', 'PlasterCream', moldura='Brass')
    letreiro(c, 'PEIXE  FRUTA  TEMPERO', 17.0, 4.4, 1.6, 90, 5.2, 0.6, 'PaintGreen', 'PlasterCream', moldura='Brass')
    for x in (-13, 0, 13): toldo(c, x, 3.95, 14.0, 0, 3.4, 1.2, 0.4, ('PaintGreen', 'PlasterWhite'))
    c.friso(-16.5, 16.5, -8, 13.5, 4.98, alto=0.2, sai=0.1, cor='PlasterWhite')
    c.soco(-16.5, 16.5, -13.5, 13.5, y1=0.18, sai=0.06)
    c.solido(-17.12, -16.4, 13.4, 14.12, 0, 8.2, 'PlasterWhite', fora=True)
    c.solido(16.4, 17.12, 13.4, 14.12, 0, 8.2, 'PlasterWhite', fora=True)
    c.solido(11.1, 15.1, -13.3, -9.9, 11.3, 13.7, 'PlasterCream')

    def torre(b):
        for x, z, g in ((13.1, -9.9, 0), (13.1, -13.3, 180), (15.1, -11.6, 90), (11.1, -11.6, -90)):
            with b.frame(x, 12.55, z, g):
                b.k.tube((0, 0, 0), (0, 0, 0.09), 0.92, sides=20, color='PaintGreen')
                b.k.tube((0, 0, 0.09), (0, 0, 0.11), 0.8, sides=20, color='PlasterCream')
                for k in range(12):
                    a = math.tau * k / 12
                    b.d.tube((math.sin(a) * 0.6, math.cos(a) * 0.6, 0.118), (math.sin(a) * 0.73, math.cos(a) * 0.73, 0.118), 0.022, sides=4, color='ClothBlack')
                b.d.tube((0, 0, 0.13), (-0.38, 0.22, 0.13), 0.03, sides=4, color='ClothBlack')
                b.d.tube((0, 0, 0.14), (0.1, -0.62, 0.14), 0.022, sides=4, color='ClothBlack')
        b.k.tijolo(10.9, 13.7, -13.5, 15.3, 13.92, -9.7, 'PlasterWhite')
        piramide(b, 11.1, 15.1, -13.3, -9.9, 13.92, 2.5, 'telha_barro', 0.4, 0.0, 3, True)
    depois(c, torre)
    for x in (-6, 6):
        for u in (-2.75, 2.75): o.poe('com_frade', x + u, 15.2)
    for u in (-2.6, 2.6): o.poe('com_frade', 18.2, 1.6 + u)


def banca(s, nome, x, z, yaw, semente=0): return s.poe(nome, x, z, yaw, semente=semente)


def recheio(o, s):
    q = s['saguao']
    for x, z, g, nome, i in ((-1.3, 1.1, 180, 'com_banca_fruta', 0), (1.3, 1.1, 180, 'com_banca_fruta', 1), (-1.3, 3.5, 0, 'com_banca_tempero', 0), (1.3, 3.5, 0, 'com_banca_fruta', 0), (-11.8, 1.1, 180, 'com_banca_peixe', 0), (-9.3, 1.1, 180, 'com_banca_peixe', 0), (-11.8, 3.5, 0, 'com_banca_peixe', 0), (9.3, 1.1, 180, 'com_banca_tempero', 0), (11.8, 1.1, 180, 'com_banca_fruta', 1), (9.3, 3.5, 0, 'com_banca_fruta', 1)): banca(q, nome, x, z, g, i)
    q.poe('com_freezer', -9.4, 3.5, 0, semente=1)
    for x, z, g, nome, i in ((-1.3, 7.0, 180, 'com_banca_flores', 0), (1.3, 7.0, 180, 'com_banca_fruta', 1), (-1.3, 9.3, 0, 'com_banca_fruta', 0), (1.3, 9.3, 0, 'com_banca_flores', 0), (-10.2, 7.4, 0, 'com_banca_tempero', 0)): banca(q, nome, x, z, g, i)
    q.poe('com_gondola', 11.7, 3.4, 0)
    for x in (-7.4, -4.9): q.poe('com_balcao_acougue', x, -6.2, 0)
    q.encosta('com_vitrine', 's', 3.2, semente=1)
    q.encosta('com_gondola', 's', 5.4, semente=1)
    b1 = q.poe('com_balcao', 11.0, 10.4, -90, semente=1)
    b2 = q.poe('com_balcao', 11.0, 8.4, -90, semente=1)
    posta(o, b1, (('com_registradora', 0.5, 0, 180), ('cesto_pao', -0.4, 0)))
    posta(o, b2, (('com_balanca', 0.5, 0, 180), ('garrafas', -0.4, 0)))
    for z in (7.9, 8.9, 9.9, 10.9): q.poe('banqueta_alta', 10.2, z)
    for x, z in ((-10.9, 11.6), (-13.4, 11.9)):
        mesa = q.poe('com_mesa_bar', x, z, semente=1)
        volta(q, mesa, 'ed', 'com_cadeira_bar', semente=1)
    for x, z, g in ((-8.0, 7.6, 0), (3.6, 5.4, 10), (12.4, -2.4, 0), (4.0, 0.6, 90)): q.poe('caixote_aberto', x, z, g)
    for x, z in ((-13.9, -3.0), (4.2, 3.6)): q.poe('saco_farinha', x, z, 30)
    q.poe('com_relogio', 0, eixoZ, 0, y=8.51, livre='pendurado na viga da cumeeira', cor='TorchGlow', alcance=9, forca=1.4)
    for x in (-9.3, -2.6, 2.6, 9.3):
        for z in (-0.6, 6.2): q.luz(x, 4.7, z, 'TorchGlow', 15, 3.6)
    o.depois.append(lambda: pendentes(bloco('mercado_saguao')))
    for x in (-12, -6, 0, 6, 12): q.luz(x, 2.7, -5.6, 'TorchGlow', 8, 1.5)
    q.caixa_saque('mercado', 'o', 4.4)
    q.caixa_saque('mercado', 's', 1.2)
    q.saque(-10.6, 2.3, 'Market')
    q.saque(0, 2.3, 'Market')
    q.saque(10.6, 2.3, 'Market')
    q.saque(12.6, 9.4, 'Bar')
    for x, z, g in ((-5.6, 8.6, 0), (5.8, -2.6, 180), (6.2, 8.4, 0)): q.posto(x, z, g, 'guarda')
    k = s['camara']
    for x in (-15.0, -13.2, -11.4):
        k.teto('carnes_teto', x, -11.6)
    k.encosta('estante_aco', 's', -15.6)
    k.encosta('estante_aco', 's', -14.2, semente=1)
    k.poe('com_freezer', -10.6, -12.9, 0)
    k.poe('caixote', -15.9, -9.4)
    k.teto('luminaria_teto', -13.0, -10.0, alcance=8, forca=1.6)
    k.caixa_saque('mercado', 's', -12.6)
    k.saque(-13.4, -10.6, 'Kitchen')
    d = s['deposito']
    for x, z, g in ((-8.3, -9.4, 0), (-8.4, -10.3, 0), (2.4, -9.3, 0), (2.3, -12.9, 4), (1.4, -12.9, 0)): d.poe('caixote', x, z, g)
    d.poe('sacos_pilha', -3.4, -12.9)
    d.poe('sacos_pilha', -3.6, -9.2, 180)
    d.poe('com_balanca', 2.3, -9.3, 0, y=0.7, livre='em cima do caixote')
    for i, (x, z) in enumerate(((-7.3, -9.0), (-7.3, -9.5), (-6.7, -9.0))): d.poe('com_engradado', x, z, 0, semente=i)
    for x in (-6.4, -0.6): d.teto('luminaria_teto', x, -11.0, alcance=8, forca=1.6)
    d.caixa_saque('ferramentas', 'o', -12.4)
    d.saque(-1.0, -11.2, 'Market')
    d.posto(-2.6, -11.0, 0, 'guarda')
    e = s['escritorio']
    mesa = e.poe('mesa_escritorio', 5.4, -11.2, 0)
    posta(o, mesa, (('telefone', -0.45, 0), ('calculadora', 0.4, 0.1), ('pasta_papeis', 0, 0)))
    e.poe('cadeira_escritorio', 5.4, -12.1, 0)
    for z in (0.35, 0.95): e.poe('cadeira_simples', 5.0 + z, -10.0, 180)
    e.encosta('arquivo_aco', 'o', -12.9)
    e.encosta('arquivo_aco', 'o', -12.4)
    e.encosta('cofre_pequeno', 'l', -12.9)
    e.encosta('quadro_avisos', 'l', -10.4, y=1.0)
    e.encosta('com_quadro', 'o', -10.6, y=1.6, semente=0)
    lustra(e, ((6.4, -11.0),))
    e.saque(8.2, -11.6, 'Office')
    for k in range(3): lustra(s['escada%d' % k], ((10.6, -11.5),), alcance=7, forca=1.5)
    m = s['mez_s']
    m.encosta('com_vitrine', 's', 0.4, semente=2)
    for x in (-14.6, 12.6): m.poe('com_mesa_bar', x, -5.6, semente=0)
    for x in (-10, -3.4, 3.4, 10): m.luz(x, 2.6, -5.4, 'TorchGlow', 9, 1.3)
    m.posto(-3.0, -6.6, 0, 'guarda')
    m.saque(8.0, -5.6, 'General')
    for lado, x in (('o', -14.9), ('l', 14.9)):
        g = s['mez_' + lado]
        g.luz(x, 2.6, 0, 'TorchGlow', 9, 1.3)
        for z in (-3.4, 0.0, 3.2): g.poe('com_mesa_bar', x + (0.95 if lado == 'l' else -0.95), z, semente=0) if z != 3.2 or lado == 'o' else g.poe('com_vitrine', 16.1, 3.4, -90, semente=2)
    s['mez_l'].posto(14.4, 1.4, -90, 'guarda')
    s['mez_o'].saque(-14.4, 1.6, 'General')
    r = s['barbearia']
    for z in (-12.2, -10.4):
        r.encosta('com_penteadeira', 'l', z)
        r.poe('com_cadeira_barbeiro', -10.6, z, 90)
    r.encosta('sofa_sala', 's', -12.6, semente=0)
    r.encosta('com_quadro', 'o', -9.3, y=1.6, semente=3)
    r.canto('planta_vaso', 'so', 's')
    r.encosta('cabide', 'n', -15.8)
    lustra(r, ((-13.6, -11.0), (-10.4, -11.0)))
    r.saque(-13.6, -10.4, 'Living')
    p = s['sapataria']
    p.encosta('com_costura', 's', -4.1)
    p.poe('banqueta', -4.1, -12.2)
    for x in (-7.9, -0.3): p.encosta('com_sapatos', 'o' if x < -4 else 'l', -11.0)
    v = p.poe('com_vitrine', -4.1, -11.0, 0, semente=2)
    posta(o, v, (('com_registradora', 0.5, 0, 180),))
    lustra(p, ((-4.1, -10.6),), alcance=9)
    p.caixa_saque('roupas', 'o', -9.3)
    p.saque(-1.8, -11.4, 'Clothing')
    h = s['ervas']
    for x in (1.4, 4.9): h.encosta('com_ervas', 's' if x > 3 else 'o', x if x > 3 else -11.6)
    h.encosta('com_ervas', 'l', -11.6)
    v = h.poe('com_vitrine', 5.0, -11.0, 0, semente=0)
    posta(o, v, (('com_balanca', 0.5, 0, 180), ('potes', -0.4, 0)))
    for x in (3.0, 7.2): h.teto('ervas_teto', x, -11.4)
    lustra(h, ((5.0, -10.2),), alcance=9)
    h.saque(7.6, -10.6, 'Pharmacy')
    t = s['laje']
    t.poe('com_caixa_dagua', -15.6, -12.4, semente=1)
    t.poe('com_caixa_dagua', -13.4, -12.4, semente=1)
    t.poe('com_antena', 4.0, -12.6)
    t.poe('varal', -6.0, -11.6)
    t.poe('com_engradado', 1.0, -9.4, 15, semente=2)
    t.posto(-2.0, -11.4, 180, 'guarda')
    t.saque(0.0, -10.2, 'Outdoor')


def pendentes(b):
    for x in (-9.3, -2.6, 2.6, 9.3):
        for z in (-0.6, 6.2):
            topo_ = 8.36
            b.d.tube((x, 5.35, z), (x, topo_, z), 0.012, sides=4, color='ClothBlack')
            b.k.tube((x, 5.0, z), (x, 5.35, z), 0.34, 0.07, 14, verde)
            b.g.tube((x, 4.89, z), (x, 5.05, z), 0.1, 0.09, 8, 'TorchGlow')


@predio
def mercado():
    o = Obra('mercado', 'ILHA/')
    c, s = estrutura(o)
    aberturas(c)
    pinta_portas(c, 'PaintGreen', 'PaintGreen', salas_servico=('camara',))
    fachada(o, c)
    recheio(o, s)
    o.vistas += [('praca', (10, 1.8, 34), (0, 6, 0)), ('sul', (38, 1.8, 14), (0, 6, 0)), ('saguao', (-6, 1.9, 12.6), (3, 4.6, -4)), ('galeria', (-15, galeria + 1.7, 3), (6, 3.0, 2)), ('laje', (-15.6, laje_alta + 1.7, -9.6), (8, laje_alta + 2.6, -11)), ('cima', (26, 24, 30), (0, 7, 0))]
    o.saque_nas_salas({'mercado/saguao': ('Market', 18), 'mercado/mez_s': ('Market', 4), 'mercado/camara': ('Kitchen', 2), 'mercado/deposito': ('Market', 6), 'mercado/sapataria': ('Clothing', 3), 'mercado/barbearia': ('Bathroom', 2), 'mercado/ervas': ('Pharmacy', 3)})
    o.termina()
