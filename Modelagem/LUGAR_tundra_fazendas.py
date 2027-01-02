from LUGAR_tundra_campo_kit import *
from OFICINA_gruta import cova_das_salas, confere_cova

guarda = 'guarda_roupa'


def casa_da_geada(o):
    c = o.corpo('casa', -25, 11, 90, fora=[(0.7, 'neve_pedra'), (3.02, 'tora'), (None, 'tabua_natural')], te=0.36, moderno=True, cor_soco='StoneBlockDark')
    r = lambda nome, *m, **op: c.sala(nome, *m, **dict(dict(piso='tabuao', parede='tora_dentro', teto='PlankLight', cobre=0.25), **op))
    sala_ = r('sala', -6.2, 1.4, -0.8, 4.4, 0.2, 3.0, vigas='z')
    cozinha = r('cozinha', 1.75, 6.6, -0.8, 4.4, 0.2, 3.0, piso='tijoleira', vigas='z')
    quarto = r('quarto', -6.2, -1.0, -5.2, -1.15, 0.2, 3.0)
    escrit = r('escritorio', -0.65, 6.6, -5.2, -1.15, 0.2, 3.0)
    vest = r('vestibulo', -3.7, -0.7, 4.76, 7.2, 0.2, 2.6, piso='tijoleira', parede='tabua_clara', cobre=0.1)
    c.soco(-6.2, 6.6, -5.2, 4.4, y1=0.18, sai=0.05)
    c.porta('vestibulo', 'fora', 'n', -2.2, 1.4, 2.4)
    c.porta('vestibulo', 'sala', 's', -2.2, 1.4, 2.4)
    c.janela('vestibulo', 'o', 6.0, 0.9, 1.1, 1.1)
    c.abre('sala', 'cozinha', 'l', 1.7, 2.0, 2.5, 'vao')
    c.porta('sala', 'quarto', 's', -3.0, 1.3, 2.4)
    c.porta('cozinha', 'escritorio', 's', 3.0, 1.3, 2.4)
    c.porta('cozinha', 'fora', 'l', 1.6, 1.3, 2.4)
    c.janela('sala', 'n', -4.95, 1.4, 1.4, 0.95)
    c.janela('sala', 'n', 0.45, 1.2, 1.4, 0.95)
    c.janela('sala', 'o', 3.3, 1.4, 1.4, 0.95)
    for x in (3.0, 5.3): c.janela('cozinha', 'n', x, 1.4, 1.3, 1.1)
    c.janela('quarto', 'o', -3.0, 1.5, 1.4, 0.95)
    for x in (0.9, 5.2): c.janela('escritorio', 's', x, 1.4, 1.4, 0.95)
    c.telhado(-6.2, 6.6, -5.2, 4.4, 3.45, 3.5, 'x', 'taubilha', 0.65, tesouras=0)
    c.telhado(-3.7, -0.7, 4.76, 7.2, 2.9, 0.85, 'z', 'taubilha', 0.4, abas=(False, True))
    pinta_portas(c, 'TimberRed', 'PlankLight')
    vest.encosta('tc_entrada', 'l', 6.1)
    vest.luz(-2.2, 2.2, 6.0, 'TorchGlow', 6, 1.5)
    sala_.lareira('o', 1.0, ate=7.3)
    depois(c, lambda b: [b.k.tijolo(-6.8, 0.0, 1.0 + s * 0.94 - 0.13, -6.5, 3.02, 1.0 + s * 0.94 + 0.13, 'WoodDark') for s in (-1, 1)])
    sala_.encosta('sofa_sala', 's', -0.6)
    sala_.poe('com_tapete_grande', -3.6, 1.5, 0)
    sala_.poe('mesa_centro', -3.8, 1.6, 0)
    sala_.poe('poltrona_sala', -3.7, 3.4, 180, semente=1)
    sala_.encosta('com_estante_livros', 'l', -0.1, semente=1)
    sala_.encosta('com_quadro', 's', -0.6, y=1.6, semente=3)
    lampadas(sala_, ((-3.6, 1.8), (-0.6, 1.0)), alcance=9)
    sala_.saque(-0.4, 3.2, 'Living')
    sala_.posto(-1.2, 2.2, 0, 'convidado')
    cozinha.encosta('fogao_lenha', 's', 5.4)
    cozinha.encosta('pia_cozinha', 'n', 4.2)
    m = cozinha.poe('mesa_jantar', 4.2, 1.7, 0, semente=1)
    volta(cozinha, m, ('t', 'f'), 'cadeira_simples')
    fartura(o, m, (('cesto_pao', -0.3, 0), ('queijo', 0.3, 0.1)))
    lampadas(cozinha, ((4.2, 1.7),), alcance=8)
    cozinha.saque(2.6, 3.4, 'Kitchen')
    cama(quarto, 's', -4.3, semente=1, criados=())
    quarto.encosta(guarda, 's', -2.1)
    quarto.poe('com_tapete', -3.0, -2.3, 0, semente=2)
    lampadas(quarto, ((-3.6, -3.0),), alcance=8)
    quarto.caixa_saque('roupas', 'l', -2.0)
    quarto.saque(-5.4, -1.9, 'Bedroom')
    e = escrit.poe('escrivaninha', 2.9, -4.0, 0)
    escrit.poe('cadeira_simples', 2.9, -4.75, 0)
    posta(o, e, (('livro_aberto', 0.2, 0.1),))
    escrit.encosta('com_estante_livros', 'o', -3.4, semente=2)
    escrit.encosta('armario', 'l', -4.4)
    lampadas(escrit, ((1.6, -3.0), (4.8, -3.0)), alcance=8)
    escrit.caixa_saque('farmacia', 'l', -2.0)
    escrit.saque(4.4, -2.0, 'Office')
    arandela(c, 1.45, 2.2, 4.76, 0, 8, 1.1)
    arandela(c, -0.95 - 2.3, 2.25, 7.56, 0, 9, 1.3)
    arandela(c, 6.96, 2.2, 2.9, 90, 8, 1.1)
    o.poe('tc_lenha', -27.0, 3.05, 180)
    o.vistas += [('casa', (-9, 1.8, 17), (-25, 2.6, 11))]
    return c


def fartura(o, q, coisas): posta(o, q, coisas)


def estufa_grande(o):
    c = o.corpo('estufa', 13, -9, 0, fora=[(0.72, 'campo_tijolo'), (None, 'estufa')], te=0.24, moderno=True, cor_soco='StoneBlockDark')
    op = dict(parede='estufa_dentro', piso='laje', cobre=0)
    centro = c.sala('centro', -4, 4, -7, 7, 0.2, 4.2, piso='tijoleira', parede='estufa_dentro', cobre=0)
    oeste = c.sala('ala_tomate', -13, -4.3, -3.6, 3.6, 0.2, 2.9, piso='tijoleira', parede='estufa_dentro', cobre=0)
    leste = c.sala('ala_repolho', 4.3, 13, -3.6, 3.6, 0.2, 2.9, piso='tijoleira', parede='estufa_dentro', cobre=0)
    c.soco(-4, 4, -7, 7, y1=0.18, sai=0.06)
    c.soco(-13, 13, -3.6, 3.6, y1=0.18, sai=0.06)
    c.porta('centro', 'fora', 'n', 0, 2.2, 2.6)
    c.porta('centro', 'fora', 's', 0, 1.6, 2.6)
    c.porta('ala_repolho', 'fora', 'l', 0, 1.5, 2.45)
    for s, ala in ((-1, 'ala_tomate'), (1, 'ala_repolho')):
        c.abre('centro', ala, 'l' if s > 0 else 'o', 0, 4.4, 2.6, 'vao')
        for q in range(4):
            for lado in 'ns': c.janela(ala, lado, s * (5.5 + q * 2.1), 1.8, 1.85, 0.75)
        for z in ((-2.35, 2.35) if s > 0 else (-2.3, 0, 2.3)): c.janela(ala, 'l' if s > 0 else 'o', z, 1.9, 1.85, 0.75)
        for z in (-5.55, 5.55): c.janela('centro', 'l' if s > 0 else 'o', z, 2.1, 3.1, 0.75)
    for x in (-2.6, 2.6):
        for lado in 'ns': c.janela('centro', lado, x, 2.0, 3.1, 0.75)
    telhado_vidro(o, c, -4, 4, -7, 7, 4.4, 3.0, 'z', semente=1)
    telhado_vidro(o, c, -13, -4.3, -3.6, 3.6, 3.16, 1.72, 'x', abas=(True, False), semente=2)
    telhado_vidro(o, c, 4.3, 13, -3.6, 3.6, 3.16, 1.72, 'x', abas=(False, True), semente=3)
    pinta_portas(c, 'PaintGreen', 'PaintGreen')
    for q in range(3):
        for z in (-2.7, 0.0 if q else 0.0, 2.7):
            if abs(z) > 1: oeste.poe('tc_canteiro', -11.4 + q * 2.75, z, 0 if z < 0 else 180, semente=0)
            if abs(z) > 1: leste.poe('tc_canteiro', 5.9 + q * 2.75, z, 0 if z < 0 else 180, semente=1)
    for s in (-1, 1):
        for z, i in ((5.0, 2 if s < 0 else 4), (-5.0, 3 if s < 0 else 5)): centro.poe('tc_canteiro', s * 3.3, z, -90 * s, semente=i, livre='canteiro na luz da vidraca: planta de estufa fica na janela')
    c.solido(-1.5, 1.5, -1.5, -1.2, 0.2, 0.85, 'StoneBlock')
    c.solido(-1.5, 1.5, 1.2, 1.5, 0.2, 0.85, 'StoneBlock')
    c.solido(-1.5, -1.2, -1.2, 1.2, 0.2, 0.85, 'StoneBlock')
    c.solido(1.2, 1.5, -1.2, 1.2, 0.2, 0.85, 'StoneBlock')

    def tanque_quente(b):
        b.k.quad((-1.2, 0.23, -1.2), (-1.2, 0.23, 1.2), (1.2, 0.23, 1.2), (1.2, 0.23, -1.2), 'MossRock')
        b.a.quad((-1.2, 0.68, -1.2), (-1.2, 0.68, 1.2), (1.2, 0.68, 1.2), (1.2, 0.68, -1.2), 'LumeTeal')
        tanque(b, 0, 0.68, 0, 1.2, 1.2, 0.42, 0, False)
        b.k.torneia([(0.3, 0.2), (0.3, 0.3), (0.13, 0.4), (0.12, 1.25), (0.2, 1.35), (0.16, 1.4)], 'CopperWorn', 16, (0, 0, 0))
        b.k.torneia([(0.1, 1.38), (0.62, 1.5), (0.7, 1.6), (0.66, 1.6), (0.1, 1.46)], 'CopperWorn', 24, (0, 0, 0))
        b.a.pol([(math.sin(math.tau * q / 20) * 0.62, 1.57, math.cos(math.tau * q / 20) * 0.62) for q in range(20)], 'LumeTeal')
        tanque(b, 0, 1.57, 0, 0.6, 0.6, 0.1)
        queda(b, 0, 1.58, 0, 0, 0.68, 0.1, estilo='sino')
        b.marca('fumaca', '', 0, 1.3, 0, 0, 0.35, 3)
        b.solido(-0.3, 0.2, -0.3, 0.3, 1.5, 0.3)
        for s in (-1, 1):
            b.k.tube((s * 1.05, 0.24, 1.05), (s * 1.05, 1.0, 1.05), 0.045, sides=8, color='CopperWorn')
            b.k.tube((s * 1.05, 1.0, 1.05), (s * 1.05, 1.0, 1.62), 0.045, sides=8, color='CopperWorn')
            b.k.tube((s * 1.05, 1.02, 1.62), (s * 1.05, 0.2, 1.62), 0.045, sides=8, color='CopperWorn')
    depois(c, tanque_quente)
    trepadeira(c, [(s * 4.0, 3.9, z, -90 * s, 1.5, 2.9) for s in (-1, 1) for z in (-3.35, 3.35)], flor='EyeWhite', semente=4)
    for sala_, s in ((oeste, -1), (leste, 1)):
        for x in (6.0, 9.0, 11.6): lampada_de_estufa(o, c, sala_, s * x, 0, 3.14)
    for z in (-4.2, 4.2): lampada_de_estufa(o, c, centro, 0, z, 4.44)
    oeste.encosta('tc_mudas', 'o', 0, livre='bancada de mudas na luz da vidraca')
    centro.saque(1.4, 5.6, 'Farm')
    oeste.saque(-7.8, 0.6, 'Farm')
    leste.saque(8.6, -0.4, 'Farm')
    centro.posto(2.0, 3.0, 0, 'bicho')
    leste.posto(10.6, 0.2, 90, 'convidado')
    for x in (-1.7, 1.7): arandela(c, x, 2.5, 7.24, 0, 9, 1.4)
    o.vistas += [('estufa', (2, 1.8, 12), (13, 3.4, -6)), ('estufa_dentro', (13, 1.8, -3.4), (11, 1.6, -12), 16), ('estufa_alta', (-6, 9, 8), (13, 2, -9))]
    return c


def lampada_de_estufa(o, c, s, x, z, y):
    def faz(b):
        b.d.tube((x, y, z), (x, y - 0.55, z), 0.012, sides=5, color='MetalDark')
        b.k.torneia([(0.02, y - 0.5), (0.07, y - 0.53), (0.24, y - 0.7), (0.25, y - 0.72), (0.05, y - 0.62)], 'PaintGreen', 16, (x, 0, z))
        b.g.blob((x, y - 0.69, z), (0.075, 0.09, 0.075), 'TorchGlow', 1)
    depois(c, faz)
    s.luz(x, y - 1.0, z, 'TorchGlow', 10, 2.0)


def rosal(o):
    t = o.torre('rosal', 26, 17, fora=[(0.72, 'campo_tijolo'), (None, 'estufa')], te=0.24, n=12, moderno=True)
    d = t.disco('jardim', 4.6, 0.2, 2.9, piso='laje_rasa' if 'laje_rasa' in pisos else 'laje', parede='estufa_dentro', cobre=0)
    t.soco(0, 360, 0, 4.6, y1=0.18, sai=0.06)
    t.porta('jardim', 'fora', 270, w=1.4, h=2.45)
    for a in range(0, 360, 30):
        if a != 270: t.janela('jardim', a, w=1.75, h=1.95, y=0.75)
    cupula_vidro(t, 4.84, 3.1, 3.2)
    for a, i in ((0, 4), (45, 2), (90, 3), (135, 5), (180, 4)): d.poe('tc_canteiro', math.sin(math.radians(a)) * 3.86, math.cos(math.radians(a)) * 3.86, a + 180, semente=i, livre='canteiro na luz da vidraca: planta de estufa fica na janela')
    m = d.poe('mesa_redonda', 0.3, 0)
    volta(d, m, ('t', 'f'), 'cadeira_simples')
    o.sobre(m, 'jarro', 0, 0)
    d.luz(0, 2.6, 0, 'TorchGlow', 10, 2.2)
    d.saque(-1.2, 2.2, 'Living')
    arandela(t, -4.68, 2.55, 1.1, -90, 9, 1.4)
    o.vistas += [('rosal', (13, 1.8, 24), (26, 3.0, 17))]
    return t


def casa_de_bombas(o):
    c = o.corpo('bombas', -9, -29, 0, fora=[(1.2, 'neve_pedra'), (None, 'tabua_vermelha')], te=0.36, moderno=True, cor_soco='StoneBlockDark')
    maq = c.sala('maquinas', -5.4, 3.0, -3.4, 3.4, 0.2, 3.3, piso='cimento', parede='campo_tijolo', cobre=0)
    ctl = c.sala('controle', 3.36, 7.0, -3.4, 3.4, 0.2, 2.9, piso='tabuao', parede='tabua_clara', teto='PlankLight', cobre=0.25)
    c.soco(-5.4, 7.0, -3.4, 3.4, y1=0.18, sai=0.05)
    c.porta('maquinas', 'fora', 'n', -0.6, 1.9, 2.6)
    c.porta('maquinas', 'controle', 'l', 1.2, 1.3, 2.4)
    c.porta('controle', 'fora', 'l', -1.6, 1.3, 2.4)
    for x in (-3.8,): c.janela('maquinas', 'n', x, 1.6, 1.4, 1.2)
    for x in (-3.4, 0.6): c.janela('maquinas', 's', x, 1.6, 1.4, 1.3)
    c.janela('controle', 'n', 5.4, 1.6, 1.3, 1.1)
    c.janela('controle', 's', 5.4, 1.5, 1.3, 1.1)
    c.telhado(-5.4, 7.0, -3.4, 3.4, 3.5, 2.3, 'x', 'zinco', 0.6, tesouras=2.8)
    oitao_interno(c, 3.18, -3.4, 3.4, 3.5, 2.3)
    o.excecao('VAO', -3.8, 3.4, -30.0, 1.6, 'forro da sala de controle: o vao em cima e fechado pelo oitao de tabua e pelo telhado')
    pinta_portas(c, 'PaintGreen', 'PlankLight')
    venezianas(c, 'PaintGreen', ('controle',))
    maq.poe('tc_trocador', -3.4, -2.2, 0)
    maq.poe('tc_bomba', -4.75, 1.5, 90)
    maq.poe('tc_bomba', 0.6, -2.4, 0, semente=1)
    lampadas(maq, ((-2.6, 0.4), (1.2, 0.4)), 2.95, alcance=11, forca=2.3)
    maq.saque(-1.4, 0.2, 'Tools')
    maq.caixa_saque('ferramentas', 'n', 1.9)
    maq.posto(-2.2, 1.6, 0, 'bicho')
    q = ctl.encosta('escrivaninha', 's', 5.3)
    ctl.poe('cadeira_simples', 5.3, -2.0, 180)
    ctl.encosta('armario', 'n', 4.0)
    lampadas(ctl, ((5.2, 0.2),), alcance=7)
    ctl.saque(4.4, -0.6, 'Office')
    chamine(c, 2.2, -2.2, 4.0, 6.9, 0.16)
    arandela(c, 0.95, 2.4, 3.76, 0, 9, 1.3)
    arandela(c, 7.36, 2.3, -0.5, 90, 8, 1.1)
    o.ponto(maq, 'som', 'OldPump', 0, 1, 0, 0, 14, 0.5)
    o.vistas += [('bombas', (-18, 1.9, -15), (-9, 2.0, -28)), ('bombas_dentro', (-6.6, 2.0, -26.4), (-12.5, 1.0, -31.4), 16)]
    return c


def tanque_termal(o):
    x, z, R, S = -28, -15.5, 4.3, 3.5
    o.cova(x, z, R - 1.5, S - 1.5, -0.75, 1.2)
    beira = lambda t, k=1.0: (x + math.cos(t) * R * k * (1 + 0.06 * math.sin(3 * t)), z + math.sin(t) * S * k * (1 + 0.06 * math.cos(2 * t)))

    def faz():
        b = bloco('termal')
        n = 28
        b.a.pol([(*(lambda q: (q[0], 0.2, q[1]))(beira(-math.tau * i / n, 1.03)),) for i in range(n)], 'LumeTeal')
        tanque(b, x, 0.2, z, R * 0.95, S * 0.95, 0.9)
        m = 21
        for i in range(m):
            t = math.tau * i / m
            if abs((math.degrees(t) - 38 + 180) % 360 - 180) < 14: continue
            px, pz = beira(t, 1.13)
            baixa = abs((math.degrees(t) - 300 + 180) % 360 - 180) < 12 or abs((math.degrees(t) - 197 + 180) % 360 - 180) < 11
            r = random.Random(i)
            penedo(b, px, -0.05 if not baixa else -0.35, pz, r.uniform(0.66, 0.86), r.uniform(0.55, 0.95) if not baixa else 0.42, r.uniform(0.6, 0.8), i + 3, neve=i % 3 != 0 and not baixa)
        for i, (t, k, s) in enumerate(((0.2, 1.42, 0.8), (1.9, 1.4, 1.1), (2.4, 1.5, 0.7), (4.4, 1.45, 0.9))):
            px, pz = beira(t, k)
            penedo(b, px, 0.0, pz, 0.7 * s, 0.6 * s, 0.6 * s, i + 40)
        for k, (d, y) in enumerate(((1.42, 0.12), (1.2, 0.3))):
            px, pz = beira(math.radians(38), d)
            with b.frame(px, 0, pz, 90 - 38 + 0):
                b.k.tijolo(-0.95, -0.5, -0.42, 0.95, y, 0.42, 'CastleStone')
                b.solido(-0.95, -0.5, -0.42, 0.95, y, 0.42)
        px, pz = beira(math.radians(38), 0.95)
        with b.frame(px, 0, pz, 52):
            b.k.tijolo(-0.95, -0.9, -0.5, 0.95, 0.02, 0.35, 'CastleStoneDark')
            b.solido(-0.95, -0.9, -0.5, 0.95, 0.02, 0.35)
        for dx, dz in ((-1.4, 0.6), (1.2, -0.8), (0.1, 0.9)): b.marca('fumaca', '', x + dx, 0.25, z + dz, 0, 0.5, 3)
    o.depois.append(faz)
    corrego(o, [(-41.0, 0.3, -12.6), (-37.6, 0.3, -14.4), (-35.4, 0.3, -16.0), (-32.5, 0.3, -16.3)], 0.8, comeca='nascente', acaba=None, semente=3)
    corrego(o, [(-25.6, 0.16, -19.0), (-23.4, 0.16, -22.6), (-21.0, 0.16, -25.4)], 0.7, comeca=None, acaba='bueiro', semente=5)
    o.excecao('CAMINHO', -21.0, 0.3, -25.4, 1.6, 'fim do rego dentro do bueiro, ninguem anda ali')
    o.excecao('CAMINHO', -33.5, 0.3, -16.3, 3.2, 'ponta do rego que desagua no tanque termal')
    o.poe('banco', -20.6, -12.2, -115)
    o.poe('lanterna_poste', -22.4, -9.6, 0)
    o.ponto(None, 'luz', 'LumeTeal', x, 1.0, z, 0, 9, 1.6, 1.0)
    o.ponto(None, 'tronco', '', x, 0, z, 0, 6.5)
    o.vistas += [('termal', (-19, 2.0, -7.5), (-29, 0.4, -16))]


def terreiro_da_geada(o):
    chao = chao_de(o)
    estradinha(o, [(0, 45), (0, 34), (0, 24)], 5.0, semente=1)
    rodados = [([(0, 44.0), (0, 30), (0, 22), (-3, 15), (-8, 9), (-10.5, 2)], 1.5), ([(1.0, 22), (5, 17), (11, 13), (13, 6), (13, 1.5)], 1.4)]
    patio_ = [(-15.4, 21), (-6, 25), (9, 24.5), (14, 20), (17.5, 12), (18, 3), (15.5, 0.2), (8, 0.2), (1, 0.5), (-4, -4), (-12.5, -4), (-14.5, 1), (-15.4, 9)]
    chao_batido(o, patio_, 'Gravel', semente=2)
    rastros(o, *rodados)
    trilhas = [([(-9, -3), (-9, -14), (-9.4, -22.6)], 2.4), ([(-12, -2.5), (-17, -6.5), (-23.5, -12.5)], 2.0), ([(-9, -20), (2, -20.4), (13, -20), (18.5, -20)], 2.2), ([(15, 17), (20.9, 17)], 2.2), ([(0.4, -28.6), (3.6, -26), (4.4, -20.4)], 1.8), ([(26.6, -9), (29.4, -9), (29, -14), (24, -19.8), (18.4, -20)], 1.8)]
    for i, (pts, w) in enumerate(trilhas): estradinha(o, pts, w, semente=3 + i, sulcos=False, solta=(0, 1), curva=4)
    liga_portas(o, o.corpos[0], (('vestibulo', 'n', -2.2),))
    liga_portas(o, o.corpos[1], (('centro', 'n', 0), ('centro', 's', 0)))
    liga_portas(o, o.corpos[3], (('maquinas', 'n', -0.6),))
    porteira_neve(o, 0, 43, 0, 6.0, 'FAZENDA GEADA', 'TimberRed')
    cerca(o, [(-3.9, 43), (-14, 41.5), (-25, 36)])
    cerca(o, [(3.9, 43), (14, 41.5), (25, 36.5)])
    cur = [(20.2, -21.5), (30, -21.5), (33, -27), (25, -37), (8, -40), (8, -21.5), (16.8, -21.5)]
    cerca(o, cur)
    cancela(o, 18.5, -21.5, 180, 3.2, abre=105, lado=1)
    abrigo(o, 26.4, -32.0, 215)
    o.poe('tc_bebedouro', 11.4, -36.4, 10)
    o.poe('tc_manjedoura', 13.5, -29.5, 80)
    o.poe('tc_boneco', -13.2, 22.6, 140)
    for x, z, g in ((-31.2, 14.2, 90), (-12.0, -33.5, 0)): o.poe('tc_lenha', x, z, g)
    o.poe(barril_, -15.3, -30.4), o.poe(barril_, -15.3, -29.5, semente=1)
    for x, z, g in ((-4.4, 30, 0), (4.4, 26.5, 0), (-11.8, -7.5, 0), (19.6, 6.5, 0), (15.6, -18.2, 0)): o.poe('lanterna_poste', x, z, g, y=0.0)
    cano_no_chao(o, [(-4.2, -25.3), (-4.2, -10.8), (-0.05, -10.8)])
    veiculo(o, 'trator', -10, 18.6, 140)
    veiculo(o, 'carro', 9.0, 18.5, 60)
    pinheiros(o, [(-38, 24, 0), (-34, 30, 1), (37, 24, 2), (35, 4, 0), (40, -4, 1), (-41, 2, 1), (-22, -38, 0), (-35, -25, 3), (36, 14, 3)])
    monte_neve(o, [(-14, 27.5, 4.5, 3.2, 1.0), (13.5, 25.6, 4.2, 2.8, 0.9, 30), (-18.6, 1.6, 2.4, 1.4, 0.4), (0.4, -14.3, 2.6, 1.2, 0.35), (32, 9.6, 4.2, 2.6, 0.8), (-17.0, -33.8, 3.0, 1.8, 0.6)])
    bermas(o, [([(0, 44), (0, 25)], 5.0), (patio_, 0, 1), *trilhas], menos=((18.5, -21.5, 3.0), (-9, -24.9, 1.6)))
    o.posto(3, 30, 180, 'bicho')
    o.posto(-8, 12, 90, 'convidado')
    o.posto(17.5, -26, 0, 'bicho')
    for tag, x, z in (('Farm', 7.0, 21.0), ('Outdoor', -20.4, -8.0), ('Garage', -12, 3.4)): o.ponto(None, 'saque', tag, x, 0, z, 0, 0.6, 0)
    o.passagem('portao', 0, 0, 43, 0, 5.4)


def abrigo(o, x, z, yaw, w=6.0, telha='zinco'):
    def faz():
        b = bloco('abrigo_%d' % round(x))
        with b.frame(x, 0, z, yaw):
            h0, h1, d = 2.3, 3.05, 1.5
            for u in (-w / 2, 0, w / 2):
                for v, h in ((-d, h0), (d, h1)):
                    b.k.tijolo(u - 0.1, -0.4, v - 0.1, u + 0.1, h, v + 0.1, 'WoodDark')
                    b.solido(u - 0.12, 0, v - 0.12, u + 0.12, h, v + 0.12)
                b.k.viga((u, h0 - 0.02, -d - 0.3), (u, h1 + 0.02, d + 0.3), 0.14, 0.16, 'WoodDark', 0)
            for v, h in ((-d, h0), (d, h1)): b.k.tijolo(-w / 2 - 0.2, h - 0.2, v - 0.08, w / 2 + 0.2, h, v + 0.08, 'PlankDark')
            sobe = (h1 - h0) / (2 * d)
            y0, y1 = h0 + 0.17 - sobe * 0.45, h1 + 0.17 + sobe * 0.45
            agua(b, (w / 2 + 0.35, y0, -d - 0.45), (-w / 2 - 0.35, y0, -d - 0.45), (-w / 2 - 0.35, y1, d + 0.45), (w / 2 + 0.35, y1, d + 0.45), telha, 0.1, seed=round(x))
            n = 7
            for q in range(n): b.k.tijolo(-w / 2 + 0.05, 0.1 + q * 0.31, -d - 0.13, w / 2 - 0.05, 0.38 + q * 0.31, -d - 0.09, ('PlankDark', 'WoodDark')[q % 2])
            b.solido(-w / 2, 0, -d - 0.14, w / 2, 2.2, -d - 0.08)
            for s in (-1, 1):
                for q in range(4): b.k.tijolo(s * w / 2 - 0.03, 0.1 + q * 0.31, -d + 0.1, s * w / 2 + 0.03, 0.38 + q * 0.31, d - 0.1, ('WoodDark', 'PlankDark')[q % 2])
                b.solido(s * w / 2 - 0.05, 0, -d, s * w / 2 + 0.05, 1.35, d)
            malhaLisa(b.k, b.mat, [[(-w / 2 + 0.05 + (w - 0.1) * i / 12, 0.05 + 0.05 * math.sin(i * 1.7 + j * 2.1) * (0 < j < 4 and 0 < i < 12) - 0.05 * (j in (0, 4)), -d + 0.05 + (2 * d + 0.3) * j / 4) for i in range(13)] for j in range(5)], 'Hay')
            b.marca('luz', 'TorchGlow', 0, 2.2, 0.4, 0, 7, 1.3, 1.5)
            desenha(b, 'tc_arandela', 0, 1.85, -d - 0.07, 0)
    o.depois.append(faz)
    a = math.radians(yaw)
    o.poe('tc_manjedoura', x + 1.3 * math.cos(a) - 0.75 * math.sin(a), z - 1.3 * math.sin(a) - 0.75 * math.cos(a), yaw, semente=1, livre='manjedoura debaixo do abrigo aberto do curral')


def fazenda_geada():
    o = Obra('fazenda_geada', 'TUNDRA/', 'Fazenda Geada')
    casa_da_geada(o)
    estufa_grande(o)
    rosal(o)
    casa_de_bombas(o)
    tanque_termal(o)
    terreiro_da_geada(o)
    neve_nos_telhados(o)
    pe_de_neve(o)
    conta(o)
    sitio(o, 'nivelado', 47, 14)
    portao(o, 0, 45, 0, 5)
    ronda(o, (0, 0, 40), (0, 0, 28), (6, 0, 20), (14, 0, 12), (8, 0, 3), (-8, 0, 2), (-10, 0, 14))
    o.vistas += [('aerea', (10, 34, 56), (0, 0, -4), 24), ('chegada', (0, 1.8, 41), (4, 3, 0)), ('curral', (18.5, 1.9, -16.5), (22, 0.6, -31))]
    o.termina()



def celeiro_vermelho(o):
    c = o.corpo('celeiro', -23, -12, 90, fora=[(0.8, 'neve_pedra'), (None, 'tabua_vermelha')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    nave = c.sala('nave', -7, 7, -10, 10, 0.2, 6.2, piso='terra_batida', parede='tabua_natural', cobre=0)
    loft = c.sala('mezanino', -7, 7, -10, -1.0, 3.7, 2.7, piso='tabuao', parede='tabua_natural', dentro=True, laje=0.3, cobre=0)
    c.solido(-7, 7, -10, -1.0, 3.4, 3.7, 'WoodDark')
    for x in (-2.4, 2.4):
        for z in (-1.3, -5.6): c.solido(x - 0.16, x + 0.16, z - 0.16, z + 0.16, 0.2, 3.4, 'WoodDark')
    c.soco(-7, 7, -10, 10, y1=0.18, sai=0.06)
    c.abre('nave', 'fora', 'n', 0, 4.2, 4.0, 'portao')
    c.porta('nave', 'fora', 's', 0, 2.4, 2.9)
    c.abre('nave', 'fora', 'o', 4.4, 3.0, 3.0, 'portao')
    c.porta('nave', 'fora', 'l', 6.6, 1.5, 2.6)
    for z in (-7.8, -3.4): c.janela('nave', 'l', z, 1.5, 1.2, 1.3), c.janela('nave', 'o', z, 1.5, 1.2, 1.3)
    for z in (-7.8, -3.4):
        for lado in 'lo': c.janela('mezanino', lado, z, 1.6, 1.2, 0.8)
    c.escada('nave', 'mezanino', 6.1, 4.4, 's', 1.6, material='madeira')
    c.guardas.append(('madeira', [[(-6.96, 3.7, -1.06), (-1.3, 3.7, -1.06)]]))
    c.guardas.append(('madeira', [[(1.3, 3.7, -1.06), (5.2, 3.7, -1.06)]]))
    mansarda(c, -7, 7, -10, 10, 6.4, (2.7, 3.1), 4.9, 'taubilha', 0.7, furos=(('n', 1.0, 0.9, 2.9), ('s', 0.9, 0.9, 2.5)))

    def enfeites(b):
        for s in (-1, 1): folha_de_correr(b, s * 3.4, 10.42, 0, 2.1, 4.0)
        b.k.tijolo(-4.75, 4.36, 10.42, 4.75, 4.5, 10.64, 'SteelGrayDark')
        folha_de_correr(b, -7.42, 7.3, -90, 2.9, 3.1)
        with b.frame(-7.42, 0, 5.9, -90): b.k.tijolo(-3.2, 3.36, 0.0, 3.2, 3.48, 0.2, 'SteelGrayDark')
        b.k.tijolo(-0.14, 10.05, 10.42, 0.14, 10.3, 12.3, 'WoodDark')
        b.k.viga((0, 9.2, 10.5), (0, 10.1, 11.6), 0.14, 0.14, 'WoodDark', 0)
        b.d.tube((0, 10.1, 11.95), (0, 8.7, 11.95), 0.022, sides=5, color='Rope')
        b.d.torneia([(0.05, 0), (0.13, 0.06), (0.13, 0.18), (0.05, 0.25)], 'HullRed', 12, (0, 9.8, 11.95))
        b.d.torneia([(0.02, 0), (0.05, 0.03), (0.05, 0.1), (0.02, 0.14)], 'MetalDark', 8, (0, 8.6, 11.95))
        for z in (-5.0, 5.0):
            with de_telhado(b):
                b.k.torneia([(0.72, 10.7), (0.72, 12.0)], 'PlasterWhite', 8, (0, 0, z), liso=False)
                b.k.torneia([(1.0, 11.96), (1.0, 12.04), (0.05, 12.85)], 'RoofShingleDark', 8, (0, 0, z), liso=False)
                malhaLisa(b.k, b.mat, [[(math.sin(math.tau * (k % 16) / 16) * r, y, z + math.cos(math.tau * (k % 16) / 16) * r) for k in range(17)] for r, y in ((1.03, 11.98), (1.1, 12.06), (0.95, 12.32), (0.45, 12.78), (0.0, 13.02))], 'Snow')
            for g in range(4):
                with b.frame(0, 0, z, 22.5 + g * 90):
                    for i in range(4): b.d.tijolo(-0.2, 11.3 + i * 0.14, 0.64, 0.2, 11.37 + i * 0.14, 0.72, 'WoodDark')
        b.k.tube((0, 12.9, 5.0), (0, 14.1, 5.0), 0.03, sides=6, color='MetalDark')
        with b.frame(0, 13.85, 5.0, 50):
            b.k.chapa([(-0.8, -0.03), (0.6, -0.03), (0.6, -0.15), (0.95, 0), (0.6, 0.15), (0.6, 0.03), (-0.8, 0.03)], -0.012, 0.012, 'MetalDark')
            b.k.chapa([(-0.42, 0.03), (-0.34, 0.03), (-0.3, 0.28), (0.18, 0.28), (0.22, 0.03), (0.3, 0.03), (0.32, 0.42), (0.52, 0.52), (0.5, 0.66), (0.36, 0.68), (0.42, 0.95), (0.3, 0.72), (0.12, 0.98), (0.24, 0.66), (0.16, 0.5), (-0.4, 0.48)], -0.014, 0.014, 'Rust')
        for x in (-2.4, 2.4):
            for h in (0.45, 0.9, 1.3): b.k.tijolo(x - 0.05, 0.2 + h - 0.08, -9.96, x + 0.05, 0.2 + h + 0.08, -6.2, 'PlankDark')
            for z in (-9.0, -6.2): b.k.tijolo(x - 0.09, 0.2, z - 0.09, x + 0.09, 1.7, z + 0.09, 'WoodDark')
            b.solido(x - 0.07, 0.2, -9.96, x + 0.07, 1.6, -6.1)
    depois(c, enfeites)
    for x in (-1.6, 1.6): arandela(c, x, 5.0, 10.4, 0, 11, 0.9)
    for i, x in enumerate((-4.8, 4.8)): nave.poe('ic_cocho', x, -9.4, 0, semente=i % 2)
    nave.poe('tc_manjedoura', -5.5, 0.6, 90, semente=0)
    nave.encosta('ic_arreios', 'o', 1.5, y=1.1)
    nave.encosta('ic_ferramentas_roca', 'n', 5.0, y=0.5)
    nave.encosta('bancada_carpinteiro', 'n', -5.2)
    nave.poe('ic_latao', 6.5, 8.6)
    nave.poe('ic_latao', 6.0, 8.8, semente=1)
    lampadas(nave, ((-2.6, 4.0), (2.6, 4.0), (0, 7.8)), 5.6, alcance=13, forca=2.5)
    for x in (-4.6, 0.4, 4.6): nave.luz(x, 2.6, -4.2, 'TorchGlow', 9, 1.7)
    nave.caixa_saque('ferramentas', 'o', -5.6)
    nave.saque(2.4, 6.0, 'Garage')
    nave.saque(-3.4, -4.2, 'Farm')
    nave.posto(0.6, 2.2, 0, 'convidado')
    fardos = [(-6.2, 0, -9.4), (-5.0, 0, -9.4), (-5.6, 0.49, -9.4), (-6.4, 0, -8.6), (6.2, 0, -9.4), (5.0, 0, -9.4), (5.6, 0.49, -9.4)]
    for i, (x, y_, z) in enumerate(fardos): loft.poe('tc_fardo', x, z, 0, y=y_, semente=i, livre=y_ > 0 and 'fardo empilhado em cima de outro fardo')
    loft.poe('ic_rolo_feno', -5.9, -5.6, 90, semente=1)
    loft.encosta('cama_palha', 'l', -5.6)
    loft.luz(0, 2.3, -5.4, 'TorchGlow', 11, 2.0)
    loft.poe('lampiao', 5.2, -7.6)
    loft.caixa_saque('vila', 's', 0.9)
    loft.saque(-1.6, -5.0, 'Farm')
    o.vistas += [('celeiro', (-1, 1.8, 2), (-22, 5, -12)), ('celeiro_dentro', (-14.5, 2.0, -10.0), (-30, 2.4, -13.5), 16), ('mezanino_vista', (-30.5, 5.6, -8), (-15, 2.6, -14), 16)]
    return c


def folha_de_correr(b, x, z, yaw, w, h):
    with b.frame(x, 0, z, yaw):
        m = w / 2
        b.k.tijolo(-m, 0.28, 0.03, m, h + 0.3, 0.12, 'TimberRed')
        for x0, y0, x1, y1 in ((-m, 0.28, -m + 0.18, h + 0.3), (m - 0.18, 0.28, m, h + 0.3), (-m + 0.18, 0.28, m - 0.18, 0.46), (-m + 0.18, h + 0.12, m - 0.18, h + 0.3), (-m + 0.18, h / 2 + 0.2, m - 0.18, h / 2 + 0.38)): b.k.tijolo(x0, y0, 0.12, x1, y1, 0.17, 'PlasterWhite')
        for y0, y1 in ((0.46, h / 2 + 0.2), (h / 2 + 0.38, h + 0.12)):
            b.k.viga((-m + 0.18, y0, 0.14), (m - 0.18, y1, 0.14), 0.05, 0.15, 'PlasterWhite', 0)
            b.k.viga((-m + 0.18, y1, 0.146), (m - 0.18, y0, 0.146), 0.05, 0.15, 'PlasterWhite', 0)
        for s in (-1, 1): b.k.tijolo(s * m * 0.7 - 0.04, h + 0.28, 0.06, s * m * 0.7 + 0.04, h + 0.5, 0.14, 'MetalDark')
        b.solido(-m, 0.2, 0, m, h + 0.3, 0.17)


def casa_de_tora(o):
    c = o.corpo('casa', 25, 8, -90, fora=[(0.8, 'neve_pedra'), (3.02, 'tora_escura'), (None, 'tabua_natural')], te=0.38, moderno=True, cor_soco='StoneBlockDark')
    r = lambda nome, *m, **op: c.sala(nome, *m, **dict(dict(piso='tabuao', parede='tora_dentro', teto='PlankLight', cobre=0.25), **op))
    sala_ = r('sala', -6.4, 1.6, -4.6, 4.0, 0.2, 3.25, cobre=0)
    cozinha = r('cozinha', 1.95, 6.6, -0.4, 4.0, 0.2, 3.0, piso='tijoleira', vigas='z')
    quarto = r('quarto', 1.95, 6.6, -4.6, -0.75, 0.2, 3.0)
    vest = r('vestibulo', -3.4, -0.4, 4.38, 6.8, 0.2, 2.6, piso='tijoleira', parede='tabua_natural', cobre=0.1)
    c.soco(-6.4, 6.6, -4.6, 4.0, y1=0.18, sai=0.05)
    c.porta('vestibulo', 'fora', 'n', -1.9, 1.4, 2.4)
    c.porta('vestibulo', 'sala', 's', -1.9, 1.4, 2.4)
    c.abre('sala', 'cozinha', 'l', 1.8, 2.0, 2.5, 'vao')
    c.porta('sala', 'quarto', 'l', -2.6, 1.3, 2.4)
    c.porta('cozinha', 'fora', 'l', 1.8, 1.3, 2.4)
    for x in (-5.0, 0.85): c.janela('sala', 'n', x, 1.1, 1.5, 0.9)
    for x in (-5.3, -0.6): c.janela('sala', 's', x, 1.5, 1.5, 0.9)
    c.janela('sala', 'o', 2.6, 1.5, 1.5, 0.9)
    c.janela('cozinha', 'n', 4.4, 1.6, 1.2, 1.15)
    c.janela('quarto', 's', 4.4, 1.6, 1.4, 0.95)
    c.telhado(-6.4, 6.6, -4.6, 4.0, 3.45, 3.9, 'x', 'taubilha', 0.7, tesouras=3.2)
    oitao_interno(c, 1.78, -4.6, 4.0, 3.45, 3.9)
    c.telhado(-3.4, -0.4, 4.38, 6.8, 2.9, 0.85, 'z', 'taubilha', 0.4, abas=(False, True))
    pinta_portas(c, 'PaintGreen', 'PlankLight')

    def chifres(b):
        desenha(b, 'tc_chifres', -1.9, 2.78, 7.2, 0, 0)
        for s, x in ((-1, -7.42), (1, 7.62)):
            for q in (-1, 1): b.k.viga((x, 6.85, -0.3 - q * 0.3), (x, 7.95, -0.3 + q * 0.3), 0.1, 0.14, 'WoodDark', 0)
    depois(c, chifres)
    vest.encosta('tc_entrada', 'l', 5.6, semente=1)
    vest.luz(-1.9, 2.2, 5.6, 'TorchGlow', 6, 1.5)
    sala_.lareira('o', -1.0, ate=7.5)
    sala_.poe('com_tapete_grande', -3.0, -1.0, 0)
    sala_.poe('poltrona_sala', -3.6, 0.6, -120, semente=1)
    sala_.poe('mesa_centro', -3.2, -2.0, 0)
    sala_.encosta('sofa_sala', 's', -3.2)
    sala_.encosta('com_estante_livros', 'l', -0.5, semente=0)
    sala_.encosta('mato_trofeu', 's', -3.2, y=1.75)
    sala_.encosta('com_quadro', 'l', 3.4, y=1.5, semente=3)
    sala_.viga_lustre('tc_lustre_chifres', -2.4, 0.4, 4.3, cor='TorchGlow', alcance=12, forca=2.6)
    sala_.luz(-0.4, 2.2, -3.4, 'TorchGlow', 7, 1.3)
    sala_.poe('violao', 1.0, -4.1, -30)
    sala_.saque(-1.0, 2.6, 'Living')
    sala_.posto(0.2, 1.2, 180, 'convidado')
    cozinha.encosta('fogao_lenha', 's', 5.6)
    cozinha.encosta('pia_cozinha', 'n', 4.4)
    m = cozinha.poe('mesa_jantar', 4.0, 1.6, 0, semente=2)
    volta(cozinha, m, ('t', 'f'), 'cadeira_simples')
    posta(o, m, (('cesto_pao', -0.3, 0), ('vasilha', 0.3, 0)))
    lampadas(cozinha, ((4.0, 1.7),), alcance=8)
    cozinha.saque(2.8, 3.2, 'Kitchen')
    cama(quarto, 'l', -3.3, semente=2, criados=(1,))
    quarto.encosta(guarda, 'n', 5.0)
    lampadas(quarto, ((4.0, -2.4),), alcance=8)
    quarto.caixa_saque('roupas', 's', 2.8)
    quarto.saque(3.0, -1.6, 'Bedroom')
    arandela(c, 1.4, 2.2, 4.38, 0, 9, 1.3)
    arandela(c, 6.98, 2.2, 0.5, 90, 8, 1.1)
    o.vistas += [('casa', (9, 1.8, 13), (25, 3, 8)), ('sala', (21.9, 2.0, 2.6), (28.6, 1.6, 9.4), 16)]
    return c


def oficina_de_trenos(o):
    c = o.corpo('oficina', 25, -13, -90, fora=[(0.8, 'neve_pedra'), (3.15, 'tora'), (None, 'tabua_natural')], te=0.36, moderno=True, cor_soco='StoneBlockDark')
    s_ = c.sala('oficina', -5.6, 5.6, -4.2, 4.2, 0.2, 3.4, piso='tabuao', parede='tabua_clara', cobre=0)
    c.soco(-5.6, 5.6, -4.2, 4.2, y1=0.18, sai=0.05)
    c.porta('oficina', 'fora', 'n', -1.6, 2.6, 2.9)
    c.porta('oficina', 'fora', 'l', 2.4, 1.3, 2.5)
    for x in (2.0, 4.2): c.janela('oficina', 'n', x, 1.6, 1.5, 1.0)
    for x in (-3.6, 0.0, 3.6): c.janela('oficina', 's', x, 1.8, 1.4, 1.2)
    c.telhado(-5.6, 5.6, -4.2, 4.2, 3.6, 3.0, 'x', 'taubilha', 0.7, tesouras=2.8)
    pinta_portas(c, 'BossReserved05', 'PlankLight')
    s_.poe('tc_treno_obra', 1.6, 0.4, 90)
    s_.poe('tc_treno', -4.4, -1.0, 0, semente=1)
    s_.encosta('bancada_carpinteiro', 's', 1.8)
    s_.encosta('tc_arreios_caes', 'o', 2.4, y=0.7)
    s_.encosta('ic_ferramentas_roca', 's', -1.8, y=0.5)
    s_.poe('serra_tronco', 4.7, -2.6, 90)
    lampadas(s_, ((-3.2, 0), (2.4, 0)), 3.0, alcance=11, forca=2.3)
    s_.caixa_saque('ferramentas', 'n', 3.2)
    s_.saque(-1.6, -1.2, 'Tools')
    s_.saque(3.6, 2.2 - 0.6, 'Garage')
    s_.posto(-2.4, 1.6, 0, 'bicho')
    placa_no_chao(o, 17.4, -8.2, -90, 'TRENÓS DO ALCE', 'FREIO É OPCIONAL', 'PlankLight')
    arandela(c, 0.4, 2.4, 4.56, 0, 10, 1.4)
    o.vistas += [('oficina', (10, 1.8, -6), (25, 2.4, -13)), ('oficina_dentro', (21.8, 2.0, -10.0), (28, 1.0, -15.5), 16)]
    return c


def defumador(o):
    c = o.corpo('defumador', -1, -27, 0, fora=[(1.3, 'neve_pedra'), (None, 'tabua_escura')], te=0.32, moderno=True, cor_soco='StoneBlockDark')
    s_ = c.sala('fumeiro', -2.1, 2.1, -2.2, 2.2, 0.2, 3.0, piso='laje', parede='tabua_natural', cobre=0)
    c.soco(-2.1, 2.1, -2.2, 2.2, y1=0.18, sai=0.05)
    c.porta('fumeiro', 'fora', 'n', 0, 1.3, 2.4)
    for lado in 'lo': c.janela('fumeiro', lado, 0, 0.8, 0.5, 1.55, 'grade')
    c.telhado(-2.1, 2.1, -2.2, 2.2, 3.2, 2.5, 'z', 'taubilha', 0.55)
    pinta_portas(c, 'WoodDark', 'WoodDark')
    s_.encosta('tc_defumado', 's', 0)
    s_.luz(0, 1.2, -0.4, 'HotSpark', 7, 1.9)
    s_.saque(1.2, 1.2, 'Kitchen')

    def lanterna(b):
        with de_telhado(b):
            b.k.chapa([(-0.45, 4.9), (0.45, 4.9), (0.45, 6.06), (0, 6.38), (-0.45, 6.06)], -0.9, 0.9, 'PlankDark')
            for s in (-1, 1):
                for i in range(3): b.d.tijolo(min(s * 0.45, s * 0.5), 5.74 - i * 0.14, -0.8, max(s * 0.45, s * 0.5), 5.8 - i * 0.14, 0.8, 'WoodDark')
        agua(b, (-0.72, 5.96, -1.1), (-0.72, 5.96, 1.1), (0, 6.5, 1.1), (0, 6.5, -1.1), 'taubilha', 0.08, seed=1)
        agua(b, (0.72, 5.96, 1.1), (0.72, 5.96, -1.1), (0, 6.5, -1.1), (0, 6.5, 1.1), 'taubilha', 0.08, seed=2)
        for s in (-1, 1): b.marca('fumaca', '', s * 0.7, 5.8, 0, 0, 0.35, 5)
    depois(c, lanterna)
    arandela(c, 1.15, 2.2, 2.52, 0, 8, 1.2)
    o.poe('tc_lenha', -4.4, -26.2, 90)
    o.vistas += [('defumador', (6, 1.8, -17), (-1, 2.6, -27))]
    return c


def ligacoes(o, *lista):
    for nome, *portas in lista: liga_portas(o, next(c for c in o.corpos if c.nome == nome), portas)


def terreiro_do_alce(o):
    estradinha(o, [(0, 45), (0, 34), (0, 24)], 5.0, semente=1)
    rodados = [([(0, 44.0), (0, 30), (0, 22), (1.6, 14), (4.5, 2), (2, -7), (-2, -11), (-6.0, -12)], 1.5), ([(1.5, 21), (6, 18), (9.4, 15)], 1.4)]
    patio_ = [(-5.6, 24), (7, 24), (12, 18), (13.4, 8), (13.4, -14), (9, -19), (-4, -20), (-8.4, -17), (-8.4, -2), (-6, 8)]
    chao_batido(o, patio_, 'Gravel', semente=2)
    rastros(o, *rodados)
    trilhas = [([(9, -18), (12.0, -23.2)], 2.2)]
    for i, (pts, w) in enumerate(trilhas): estradinha(o, pts, w, semente=3 + i, sulcos=False, solta=(0, 1), curva=4)
    ligacoes(o, ('casa', ('vestibulo', 'n', -1.9)), ('oficina', ('oficina', 'n', -1.6)), ('defumador', ('fumeiro', 'n', 0)), ('celeiro', ('nave', 'n', 0)))

    def galhadas(b):
        for g in (0, 180):
            with b.frame(0, 0, 0, g): desenha(b, 'tc_chifres', 0, 4.12, 0.17, 0, 0)
    porteira_neve(o, 0, 43, 0, 6.0, 'SÍTIO DO ALCE', 'PaintGreen', enfeite=galhadas)
    renas = [(-9.6, 9.0), (-9.6, 2.0), (-10.4, -4.1)], [(-31.8, -4.1), (-39, 0), (-41, 12), (-36, 24), (-25, 34), (-12, 38.4), (-9.6, 36), (-9.6, 12.6)]
    cerca(o, renas[0]), cerca(o, renas[1])
    cancela(o, -9.6, 10.8, 90, 3.2, abre=100, lado=1, nome='cancela_renas')
    alces = [(10.6, 25.6), (10.6, 23.6), (17, 19.4), (36, 19.4), (38, 24), (30, 33.5), (18, 40.0), (10.6, 40.0), (10.6, 29.4)]
    cerca(o, alces)
    cancela(o, 10.6, 27.5, 90, 3.2, abre=100, lado=-1, nome='cancela_alces')
    abrigo(o, -31, 21.5, 120, telha='taubilha')
    abrigo(o, 29, 28.0, 222, telha='taubilha')
    o.poe('tc_bebedouro', -15.5, 35.0, 20)
    o.poe('tc_manjedoura', -21.5, 11.5, 60)
    o.poe('tc_bebedouro', 24.5, 20.6, 180)
    o.poe('tc_rolo_neve', -36.4, 6.5, 40)
    o.poe('tc_rolo_neve', -34.4, 4.6, 20, semente=1)
    caes = [(13.6, -23.6), (24.5, -23.6), (27.5, -30), (18, -41.5), (4, -42.5), (4, -23.6), (10.4, -23.6)]
    cerca(o, caes, nome='canil')
    cancela(o, 12.0, -23.6, 180, 3.0, abre=100, lado=1, nome='cancela_canil')
    for i in range(6):
        a = -1.05 + i * 0.42
        o.poe('tc_casinha', 13.5 + math.sin(a) * 10.4, -28.6 - math.cos(a) * 9.8 + 0.4, -math.degrees(a), semente=i)
    placa_no_chao(o, 9.2, -22.6, 0, 'CANIL', 'SÓ ENTRA QUEM FAZ CARINHO')
    o.poe('tc_treno', 7.4, -13.8, 160)
    o.poe('tc_boneco', -4.0, 21.6, 30, semente=1)
    o.poe('fogueira_panela', 2.6, 6.0, 0)
    o.poe('banco', 2.6, 8.2, 180), o.poe('banco', 5.0, 6.0, -90), o.poe('banco', 0.2, 6.0, 90)
    for x, z in ((-4.6, 29), (5.2, 26), (11.6, 1.0), (-7.2, -18.6), (6.4, -20.4), (-10.8, 15.6)): o.poe('lanterna_poste', x, z, 0, y=0.0)
    veiculo(o, 'trator', -3.5, -14.5, 200)
    veiculo(o, 'carro', 9.4, 15.2, 200)
    pinheiros(o, [(-20, 40.5, 0), (38, 12, 1), (39.5, -6, 0), (36, -22, 3), (-30, -29, 1), (-41, -12, 0), (-14, -36, 3)])
    monte_neve(o, [(-6.4, 27.4, 3.0, 2.2, 0.7), (15.8, -1.6, 3.4, 2.4, 0.9, 20), (-33.6, -17, 3.0, 2.0, 0.6), (31.6, -19.0, 3.4, 2.4, 0.7), (-6.6, -22.6, 2.4, 1.6, 0.5)])
    bermas(o, [([(0, 44), (0, 25)], 5.0), (patio_, 0, 1), *trilhas], menos=((-9.6, 10.8, 3.2), (10.6, 27.5, 3.2), (12, -23.6, 3.2), (-12, -12, 3.4), (-11.2, -18.6, 2.0)))
    o.posto(2, 31, 180, 'bicho')
    o.posto(-22, 16, 90, 'bicho')
    o.posto(8, -4, 0, 'convidado')
    for tag, x, z in (('Farm', -26, 8.0), ('Outdoor', 16.0, -33.5), ('Garage', 10.4, -6.0), ('Hunting', 20.0, 30.0)): o.ponto(None, 'saque', tag, x, 0, z, 0, 0.6, 0)
    o.passagem('portao', 0, 0, 43, 0, 5.4)


def placa_no_chao(o, x, z, yaw, titulo, frase, cor='PlankLight'):
    def faz():
        b = bloco('placas')
        with b.frame(x, 0, z, yaw):
            for s in (-1, 1): b.k.tijolo(s * 0.62 - 0.05, -0.4, -0.05, s * 0.62 + 0.05, 1.75, 0.05, 'WoodDark')
            b.k.tijolo(-0.85, 1.0, 0.05, 0.85, 1.68, 0.1, cor)
            escrita(b, titulo, 0, 1.44, 0.106, 0, 0.28, 'TimberRedDark', placa=(1.5, 0.32))
            escrita(b, frase, 0, 1.16, 0.106, 0, 0.1, 'WoodDark', placa=(1.5, 0.22))
            b.solido(-0.85, 0, -0.06, 0.85, 1.75, 0.1)
            malhaLisa(b.d, b.mat, [[(-0.86 + 1.72 * t, 1.677 + y * k, zz) for zz, y in ((0.03, 0), (0.035, 0.07), (0.075, 0.1), (0.115, 0.07), (0.12, 0))] for t, k in ((0, 0.05), (0.06, 0.9), (0.5, 1.1), (0.94, 0.8), (1, 0.05))], 'Snow')
    o.depois.append(faz)


def sitio_do_alce():
    o = Obra('sitio_do_alce', 'TUNDRA/', 'Sítio do Alce')
    celeiro_vermelho(o)
    casa_de_tora(o)
    oficina_de_trenos(o)
    defumador(o)
    terreiro_do_alce(o)
    neve_nos_telhados(o)
    pe_de_neve(o)
    for x, z, g, i in ((-26, -20.3, 0, 0), (30.6, 11.0, 90, 0), (30.4, -11.0, 90, 0)): o.poe('tc_lenha', x, z, g, semente=i)
    o.poe('tc_treno', 31.0, 5.4, 0, semente=1)
    o.poe(barril_, -33.8, -8.0), o.poe(barril_, -33.8, -8.9, semente=1)
    conta(o)
    sitio(o, 'nivelado', 47, 14)
    portao(o, 0, 45, 0, 5)
    ronda(o, (0, 0, 40), (0, 0, 28), (4, 0, 18), (10, 0, 4), (8, 0, -10), (0, 0, -16), (-5, 0, -4), (-3, 0, 12))
    o.vistas += [('aerea', (6, 36, 58), (0, 0, -4), 24), ('chegada', (0, 1.8, 41), (-6, 3, 0)), ('renas', (-11.6, 2.2, 28), (-28, 1, 14)), ('canil', (11.8, 2.1, -20.6), (13.5, 0.5, -36))]
    o.termina()


def celeiro_redondo(o):
    t = o.torre('redondo', 17, -11, fora=[(1.0, 'neve_pedra'), (None, 'tabua_vermelha')], te=0.42, n=12, moderno=True, cor_soco='StoneBlockDark')
    d = t.disco('destilaria', 9.0, 0.2, 5.4, piso='tijoleira', parede='tabua_natural', cobre=0)
    t.soco(0, 360, 0, 9.0, y1=0.18, sai=0.06)
    t.abre('destilaria', 'fora', 0, w=3.4, h=3.6, tipo='portao')
    t.porta('destilaria', 'fora', 240, w=1.6, h=2.6)
    t.porta('destilaria', 'fora', 120, w=1.4, h=2.6)
    for a in (30, 60, 90, 150, 180, 210, 270, 300, 330):
        t.janela('destilaria', a, w=1.3, h=1.2, y=3.6)
        if a in (90, 180, 270): t.janela('destilaria', a, w=1.5, h=1.3, y=1.2)
    depois(t, lambda b: cone(b, 0, 5.6, 0, 9.42, 6.4, 12, 'taubilha', 0.7, 0.12, 3, False))

    def alto(b):
        with de_telhado(b):
            b.k.torneia([(1.15, 10.6), (1.15, 12.6)], 'PlasterWhite', 12, (0, 0, 0), liso=False)
            b.k.torneia([(1.55, 12.55), (1.55, 12.65), (0.06, 13.9), (0.05, 14.8), (0.01, 14.9)], 'RoofShingleDark', 12, (0, 0, 0), liso=False)
            malhaLisa(b.k, b.mat, [[(math.sin(math.tau * (k % 20) / 20) * r, y, math.cos(math.tau * (k % 20) / 20) * r) for k in range(21)] for r, y in ((1.58, 12.58), (1.66, 12.68), (1.5, 12.95), (0.7, 13.6), (0.12, 14.1))], 'Snow')
        for g in range(6):
            with b.frame(0, 0, 0, g * 60): b.d.tijolo(-0.3, 11.7, 1.1, 0.3, 12.35, 1.17, 'WoodDark')
        for s in (-1, 1): folha_redonda(b, s)
        for a in range(0, 360, 30):
            with b.frame(0, 0, 0, a + 15):
                b.d.tijolo(-0.14, 0.2, 8.98, 0.14, 5.5, 9.24, 'WoodDark')
                b.d.viga((0, 4.4, 9.0), (0, 6.02, 7.45), 0.18, 0.2, 'WoodDark', 0)
        for a in range(0, 360, 60):
            with b.frame(0, 0, 0, a): b.d.viga((0, 5.5, 9.1), (0, 5.9, 2.4), 0.2, 0.22, 'WoodDark', 0)
        b.d.argola((0, 5.92, 0), 2.45, 0.12, 'WoodDark', 24, 'y', 6)
    depois(t, alto)
    d.poe('tc_alambique', 0.4, -1.6, 0)
    for i, a in enumerate((195, 165, 100, 75)): d.poe('tc_dorna', math.sin(math.radians(a)) * (7.4 if a not in (100,) else 7.2), math.cos(math.radians(a)) * 7.4, a + 180, semente=i)
    d.poe('tc_lenha', -5.6, -1.4, 90, semente=1)
    d.poe(sacos_, -5.4, 3.7, 130)
    d.poe('tc_batatas', 5.6, 4.0, -120)
    fardos = [(x, y_, 5.0) for y_, xs in ((0, (-2.3, -1.15, 0.0, 1.15, 2.3)), (0.49, (-1.72, -0.57, 0.57, 1.72)), (0.98, (-2.3, -1.15, 0.0, 1.15, 2.3)), (1.47, (-1.72, -0.57, 0.57, 1.72))) for x in xs]
    for i, (x, y_, z) in enumerate(fardos): d.poe('tc_fardo', x, z, 0, y=y_, semente=i, livre=y_ > 0 and 'fardo empilhado em cima de outro fardo: parede de feno que esconde o alambique')
    for x, z in ((-3.6, 1.2), (3.6, 1.2), (0, -5.6), (0, 6.8)): d.luz(x, 3.6, z, 'TorchGlow', 11, 2.2)
    for a in (60, 150, 210, 300):
        with_luz(t, a, 8.96, 3.0)
    d.luz(-0.8, 0.9, 0.6, 'HotSpark', 6, 2.0)
    d.posto(-3.2, 2.4, 30, 'capanga', 12)
    d.posto(3.8, -1.0 + 2.4, -90, 'capanga', 10)
    d.caixa_saque('mercado', 270)
    d.saque(-3.0, -4.6, 'Kitchen')
    d.saque(3.6, 1.8 - 5.6, 'Farm')
    o.ponto(d, 'som', 'OldPump', 0, 1.5, 0, 0, 13, 0.4)
    o.vistas += [('redondo', (4, 1.8, 12), (17, 5, -11)), ('alambique', (13.0, 2.0, -7.6), (18.4, 2.6, -13.5), 15), ('alambique_b', (22.6, 1.9, -8.2), (16.4, 2.4, -13), 15)]
    return t


def with_luz(t, a, r, y):
    def faz(b):
        with b.frame(math.sin(math.radians(a)) * (9.0 * math.cos(math.pi / 12)), y, math.cos(math.radians(a)) * (9.0 * math.cos(math.pi / 12)), a + 180): desenha(b, 'tc_arandela', 0, 0, 0, 0)
    depois(t, faz)


def folha_redonda(b, s):
    with b.frame(0, 0, 9.42 * math.cos(math.pi / 12) + 0.0, 0):
        folha_de_correr(b, s * 2.62, 0.5, 0, 1.6, 3.6)
        b.k.tijolo(min(s * 1.6, s * 3.5), 3.86 + 0.1, 0.1, max(s * 1.6, s * 3.5), 4.08, 0.72, 'SteelGrayDark')


class PisoDaCasa:
    frente = math.inf

    def __init__(self, c, x0, x1, z0, z1, sai): self.c, self.lim = c, (x0 - sai, x1 + sai, z0 - sai, z1 + sai)

    def dist(self, x, z):
        p = self.c.volta @ Vector((x, 0, z))
        x0, x1, z0, z1 = self.lim
        return (0.0 if x0 < p.x < x1 and z0 < p.z < z1 else 2.0), 0.0


def galpao(o):
    c = o.corpo('galpao', -10, -20, 0, fora=[(1.0, 'neve_pedra'), (None, 'tabua_escura')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    doca = c.sala('doca', -8, 8, 0.8, 6.5, 0.2, 4.4, piso='cimento', parede='tabua_clara', cobre=0)
    linha = c.sala('engarrafamento', -8, 0.9, -9, 0.4, 0.2, 4.4, piso='tijoleira', parede='tabua_clara', cobre=0)
    fundo = c.sala('deposito', 1.3, 8, -9, 0.4, 0.2, 4.4, piso='tabuao', parede='tabua_natural', cobre=0)
    porao = c.sala('porao', -4.4, 4.7, -5.6, 3.0, -3.1, 2.95, piso='laje', parede='neve_pedra', teto='WoodDark', vigas='x', laje=0.5, cobre=0.35)
    c.soco(-8, 8, -9, 6.5, y1=0.18, sai=0.05)
    c.abre('doca', 'fora', 'n', -2.4, 4.0, 3.4, 'portao')
    c.porta('doca', 'fora', 'n', 5.2, 1.4, 2.5)
    c.abre('doca', 'engarrafamento', 's', -4.4, 2.4, 2.9, 'vao')
    c.porta('engarrafamento', 'deposito', 'l', -7.4, 1.4, 2.5)
    c.porta('deposito', 'fora', 'l', -7.4, 1.5, 2.5)
    for x in (-6.4, 2.4): c.janela('doca', 'n', x, 1.5, 1.3, 1.4)
    c.janela('doca', 'l', 3.6, 1.6, 1.3, 1.4), c.janela('doca', 'o', 3.6, 1.6, 1.3, 1.4)
    for z in (-6.8, -3.0): c.janela('engarrafamento', 'o', z, 1.6, 1.4, 1.3)
    c.janela('engarrafamento', 's', -4.4, 1.8, 1.4, 1.3)
    c.escada('porao', 'deposito', 2.2, -1.7, 's', 1.4, 'U', 'pedra', 'e')
    c.telhado(-8, 8, -9, 6.5, 4.6, 5.0, 'z', 'taubilha', 0.75, tesouras=3.1)

    def portas(b):
        b.k.tijolo(-4.9, 3.86, 6.9, 2.6, 4.0, 7.12, 'SteelGrayDark')
    depois(c, portas)
    c.friso(-8, 8, -9, 6.5, 4.55, 0.2, 0.08, cor='WoodDark')
    doca.poe('tc_engradados', 3.6, 1.6, 0)
    doca.poe('tc_batatas', -6.8, 3.3, 0, semente=1)
    doca.encosta('ic_balanca_saca', 'l', 5.6)
    lampadas(doca, ((-4.6, 3.8), (2.6, 3.8)), 3.9, alcance=12, forca=2.4)
    doca.saque(0.6, 3.0, 'Garage')
    doca.posto(-1.0, 4.4, 0, 'capanga', 14)
    linha.poe('tc_engarrafa', -4.6, -4.2, 0)
    linha.poe('tc_engradados', -7.3, -8.3, 90, semente=1)
    linha.encosta('ic_barril_tonel', 'l', -2.4)
    linha.encosta('tc_dorna', 'o', -1.0)
    linha.encosta('ic_ferramentas_roca', 'n', -1.4, y=0.5)
    linha.poe(sacos_, -2.9, -8.4, 0)
    linha.encosta(barril_, 's', -0.2)
    linha.encosta(barril_, 's', -0.95, semente=1)
    lampadas(linha, ((-4.6, -4.2), (-1.6, -7.0)), 3.9, alcance=12, forca=2.3)
    linha.saque(-2.0, -1.4, 'Kitchen')
    linha.caixa_saque('mercado', 'o', -4.9)
    fundo.poe(sacos_, 7.2, -4.6, 90)
    fundo.poe(sacos_, 7.2, -2.8, 80)
    fundo.poe(sacos_, 7.2, -1.0, 95)
    lampadas(fundo, ((4.8, -7.6),), 3.9, alcance=11, forca=2.0)
    fundo.luz(6.4, 2.4, -1.6, 'TorchGlow', 7, 1.5)
    porao.encosta('ic_barril_tonel', 'o', -4.2, semente=0)
    porao.encosta('tc_engradados', 'n', -0.4, semente=2)
    porao.encosta('tc_engradados', 'n', 1.4, semente=0)
    q = porao.poe('mesa_jantar', -1.2, 0.0, 0, semente=1)
    volta(porao, q, ('t', 'f'), 'cadeira_simples')
    o.sobre(q, 'moedas', 0.2, 0)
    porao.encosta('cofre_grande', 'o', -1.5)
    porao.caixa_saque('nobre', 's', -0.6)
    porao.saque(-0.2, 0.6, 'General')
    porao.posto(-0.6, -3.4, 45, 'capanga', 9)
    porao.teto('com_pendente', -1.2, 0.0, cor='PlasterCream', alcance=8, forca=1.8)
    porao.luz(2.0, 1.9, 1.4, 'TorchGlow', 7, 1.6)
    o.ponto(porao, 'gancho', 'pacote', -3.5, porao.y, 1.6, 90, 0.6, 0.6, 0)
    o.ponto(porao, 'gancho', 'sala_proibida', 0.15, porao.y, -1.3, 0, 4.5, 4.3, 0)
    o.ponto(None, 'seco', 'porao', -10, -6, -21.3, 0, 12, 12, 11)
    c.soco(-8, 8, -9, 6.5, y0=-1.4, y1=0.03, sai=0.8)
    cova_das_salas(o, c)
    confere_cova(o, PisoDaCasa(c, -8, 8, -9, 6.5, c.te + 0.8), meio=(c.x, c.z))
    letreiro(c, 'BATATA BOREAL', -2.4, 4.25, 6.92, 0, 5.4, 0.5, 'PaintGreen', 'PlasterCream', 'SÓ BATATA. PODE PERGUNTAR.', moldura='PlasterCream')
    arandela(c, 4.2, 2.5, 6.9, 0, 10, 1.4)
    arandela(c, 8.4, 2.4, -6.2, 90, 9, 1.2)
    o.vistas += [('galpao', (4, 1.8, 2), (-10, 3.5, -16)), ('engarrafa', (-9.8, 2.0, -20.6), (-16, 1.0, -26), 16), ('porao', (-7, -1.2, -22.4), (-13.8, -2.2, -20), 15)]
    return c


def silo_boreal(o):
    yp = 8.8
    a = o.torre('silo', 3.4, -25.4, fora='silo', te=0.25, n=12, moderno=True)
    base = a.disco('base', 3.9, 0.2, 3.7, piso='cimento', parede='silo_dentro', teto='MetalPlateDark')
    meio = a.disco('meio', 3.9, 4.4, 3.9, piso='tabuao', parede='silo_dentro', teto='MetalPlateDark')
    topo = a.disco('topo', 3.9, yp, 2.7, piso='tabuao', parede='silo_dentro', teto='MetalPlateDark')
    a.porta('base', 'fora', 0, w=1.3, h=2.5)
    f = a.curva('base', 'meio', 60, 1, 1.4, material='ferro', guarda='ferro')
    a.curva('meio', 'topo', (f + 60) % 360, 1, 1.4, material='ferro', guarda='ferro')
    a.janela_livre('meio', (180, 0), 1.0, 1.2, 1.1, tipo='grade')
    a.janela_livre('topo', (0, 30, 330), 1.1, 1.2, 1.0, tipo='grade')
    a.janela_livre('topo', (90, 60, 180), 1.1, 1.2, 1.0, tipo='grade')
    depois(a, lambda b: cone(b, 0, yp + 3.2, 0, 4.15, 2.6, 12, 'zinco', 0.25, 0.12, 3, False))

    def aneis(b):
        for y in (3.3, 7.6, 11.6): b.d.torneia([(4.12, y), (4.22, y + 0.02), (4.22, y + 0.12), (4.12, y + 0.14)], 'SteelGrayDark', 12, (0, 0, 0), fase=0.5, liso=False, tampas=(False, False))
        r = 4.15 * math.cos(math.pi / 12)
        b.k.tijolo(-1.4, 5.0, r + 0.1, 1.4, 6.6, r + 0.16, 'PlasterWhite')
        for u0, v0, u1, v1 in ((-1.47, 4.93, 1.47, 5.0), (-1.47, 6.6, 1.47, 6.67), (-1.47, 5.0, -1.4, 6.6), (1.4, 5.0, 1.47, 6.6)): b.k.tijolo(u0, v0, r + 0.08, u1, v1, r + 0.19, 'PaintGreen')
        for s in (-1, 1): b.k.tijolo(s * 1.1 - 0.06, 5.2, r - 0.35, s * 1.1 + 0.06, 6.4, r + 0.1, 'SteelGrayDark')
        escrita(b, 'BOREAL', 0, 5.8, r + 0.17, 0, 0.5, 'PaintGreen', placa=(2.7, 1.2))
    depois(a, aneis)
    base.poe(sacos_, -1.2, -1.4, 40)
    base.poe('saco_farinha', 0.4, -0.6)
    base.poe('caixote', -1.7, 0.3, 25)
    meio.poe('caixote', 0.2, 0.5, 20)
    meio.poe('saco_farinha', -0.8, -0.3)
    for s_ in (base, meio, topo): s_.luz(0, 1.9, 0, 'PlasterCream', 9, 1.8)
    topo.poe('caixote', -1.6, -1.2, 15)
    topo.saque(0.9, 0.4, 'Hunting')
    topo.caixa_saque('militar', 135)
    meio.saque(-0.4, 1.3, 'Farm')
    topo.posto(0.2, -0.8, 0, 'capanga_atirador', 4)
    arandela(a, 1.2, 2.7, 4.02, 0, 11, 1.5)
    o.vistas += [('silo', (6, 1.8, -4), (3.4, 6, -25))]
    return a


def casa_do_plantador(o):
    c = o.corpo('casa', -26, 14, 90, fora=[(0.7, 'neve_pedra'), (None, 'tabua_amarela')], te=0.36, moderno=True, cor_soco='StoneBlockDark')
    r = lambda nome, *m, **op: c.sala(nome, *m, **dict(dict(piso='tabuao', parede='tabua_clara', teto='PlankLight', cobre=0.25), **op))
    sala_ = r('sala', -5.6, 1.4, -0.6, 4.0, 0.2, 3.0, vigas='z')
    cozinha = r('cozinha', 1.75, 6.2, -4.4, 4.0, 0.2, 3.0, piso='tijoleira', vigas='x')
    quarto = r('quarto', -5.6, 1.4, -4.4, -0.95, 0.2, 3.0)
    vest = r('vestibulo', -1.6, 1.2, 4.36, 6.7, 0.2, 2.6, piso='tijoleira', cobre=0.1)
    c.soco(-5.6, 6.2, -4.4, 4.0, y1=0.18, sai=0.05)
    c.porta('vestibulo', 'fora', 'n', -0.2, 1.4, 2.4)
    c.porta('vestibulo', 'sala', 's', -0.2, 1.4, 2.4)
    c.abre('sala', 'cozinha', 'l', 1.6, 1.8, 2.5, 'vao')
    c.porta('sala', 'quarto', 's', -1.4, 1.3, 2.4)
    c.porta('cozinha', 'fora', 'l', -2.6, 1.3, 2.4)
    c.janela('sala', 'n', -3.6, 1.8, 1.4, 0.95)
    c.janela('cozinha', 'n', 4.0, 1.7, 1.3, 1.1)
    c.janela('cozinha', 'l', 1.6, 1.4, 1.3, 1.1)
    c.janela('quarto', 's', -2.2, 1.7, 1.4, 0.95)
    c.telhado(-5.6, 6.2, -4.4, 4.0, 3.45, 3.3, 'x', 'taubilha', 0.65)
    c.telhado(-1.6, 1.2, 4.36, 6.7, 2.9, 0.85, 'z', 'taubilha', 0.4, abas=(False, True))
    pinta_portas(c, 'PaintGreen', 'PlankLight')
    venezianas(c, 'PaintGreen')
    vest.encosta('tc_entrada', 'l', 5.5)
    vest.luz(-0.4, 2.2, 5.5, 'TorchGlow', 6, 1.5)
    sala_.lareira('o', 2.3, ate=7.5)
    sala_.encosta('sofa_sala', 's', -3.3)
    sala_.poe('com_tapete_grande', -3.2, 1.8, 0)
    sala_.poe('mesa_centro', -3.2, 1.7, 0)
    sala_.encosta('com_quadro', 's', -3.3, y=1.6, semente=5)
    lampadas(sala_, ((-2.6, 1.8),), alcance=9)
    sala_.saque(-1.2, 3.0, 'Living')
    cozinha.encosta('fogao_lenha', 's', 4.3)
    cozinha.encosta('pia_cozinha', 'n', 4.0)
    m = cozinha.poe('mesa_jantar', 4.2, 0.6, 90, semente=1)
    volta(cozinha, m, ('t', 'f'), 'cadeira_simples')
    posta(o, m, (('garrafas', 0, 0),))
    cozinha.encosta('armario', 'o', -3.4)
    lampadas(cozinha, ((4.0, 1.2), (4.0, -2.6)), alcance=8)
    cozinha.saque(4.8, -1.4, 'Kitchen')
    cama(quarto, 'o', -2.7, semente=1, criados=(1,))
    quarto.encosta(guarda, 'l', -2.6)
    lampadas(quarto, ((-2.4, -2.4),), alcance=8)
    quarto.caixa_saque('arsenal', 's', -0.2)
    quarto.saque(-3.0, -1.7, 'Bedroom')
    o.ponto(cozinha, 'gancho', 'entrega', 2.9, 0.2, -1.2, 90, 0.6, 0.6, 0)
    arandela(c, 1.65, 2.2, 4.36, 0, 8, 1.2)
    arandela(c, 6.56, 2.2, -1.4, 90, 8, 1.1)
    o.poe('tc_lenha', -23.4, 6.9, 180)
    o.vistas += [('casa', (-10, 1.8, 19), (-26, 2.6, 14))]
    return c


def leiras(o, x, z, w, d, n=8):
    def faz():
        for i in range(n):
            u = x - w / 2 + w * (i + 0.5) / n
            m = max(3, round(d / 0.8))
            aberta = i in (0, 1)
            grade = []
            for q in range(m + 1):
                t = q / m
                v = z - d / 2 + d * t
                k = min(1.0, min(t, 1 - t) * 14 + 0.05)
                g = 1 + 0.18 * noise.noise(Vector((u * 0.7, v * 0.8, 3.0)))
                grade.append([(u + s * 0.62, h * k * g - 0.02, v) for s, h in ((-1, 0), (-0.6, 0.2), (-0.25, 0.36), (0.25, 0.36), (0.6, 0.2), (1, 0))])
            b = bloco('leiras_%d' % (i // 4))
            malhaLisa(b.k, Matrix(), grade, 'Soil')
            if not aberta:
                neve = [[(px, py + (0.09 if 0 < k_ < 5 else 0), pz) for k_, (px, py, pz) in enumerate(((l[0][0] + l[1][0]) / 2 if k_ == 0 else (l[5][0] + l[4][0]) / 2 if k_ == 5 else p_[0], (l[0][1] + l[1][1]) / 2 - 0.02 if k_ in (0, 5) else p_[1], p_[2]) for k_, p_ in enumerate(l))] for l in grade]
                neve[0], neve[-1] = [(a_, c_ - 0.08, e_) for a_, c_, e_ in neve[0]], [(a_, c_ - 0.08, e_) for a_, c_, e_ in neve[-1]]
                malhaLisa(b.k, Matrix(), neve, 'Snow')
            else:
                rng = random.Random(i)
                for q in range(16):
                    v = z - d / 2 + d * rng.random()
                    b.d.blob((u + rng.uniform(-0.3, 0.3), 0.3, v), (rng.uniform(0.07, 0.1), 0.06, 0.07), ('DesertSandDark', 'DuneShadow', 'BrassDark')[q % 3], 1)
    o.depois.append(faz)
    limpos(o).append(('area', horario([(x - w / 2, z - d / 2), (x - w / 2, z + d / 2), (x + w / 2, z + d / 2), (x + w / 2, z - d / 2)]), 0.8))


def terreiro_boreal(o):
    estradinha(o, [(0, 45), (0, 34), (0, 22)], 5.0, semente=1)
    rodados = [([(0, 44.0), (0, 30), (0, 21), (-1.5, 12), (-3.8, 2), (-5.0, -5)], 1.6), ([(0.5, 19), (4, 11), (10, 4), (15, 1.2)], 1.5)]
    patio_ = [(-15.2, 20), (-6, 24), (6.5, 24), (10, 18), (12, 6), (22, 2.5), (21.5, 0.2), (7.2, -3), (5.4, -9), (5.2, -17), (0.0, -17), (-1.2, -11.6), (-18, -11.6), (-20, -6), (-16.5, 4)]
    chao_batido(o, patio_, 'Gravel', semente=2)
    rastros(o, *rodados)
    trilhas = [([(3.4, -16.5), (3.4, -20.6)], 2.0), ([(-17.5, -8.2), (-24.0, -7.6)], 2.6), ([(-0.8, -27.4), (-0.4, -31.6), (9, -31.0), (24, -24.5), (27.5, -17.2)], 1.8)]
    for i, (pts, w) in enumerate(trilhas): estradinha(o, pts, w, semente=3 + i, sulcos=False, solta=(0, 1), curva=4)
    ligacoes(o, ('casa', ('vestibulo', 'n', -0.2)), ('galpao', ('doca', 'n', -2.4), ('doca', 'n', 5.2)))
    porteira_neve(o, 0, 43, 0, 6.0, 'FAZENDA BOREAL', 'BossReserved05')
    cerca(o, [(-3.9, 43), (-14, 41.5), (-25, 36)])
    cerca(o, [(3.9, 43), (13, 41.8)])
    leiras(o, 25.5, 21.0, 21, 21, 14)
    o.poe('tc_batatas', 12.4, 13.0, 70)
    for x, z, g, y in ((-31.4, 16.6, 90, 0.0), (-19.0, -24.5, 90, 0.035), (-12.0, -29.95, 0, 0.035)): o.poe('tc_lenha', x, z, g, y=y)
    o.poe(barril_, -18.84, -17.6, y=0.035), o.poe(barril_, -18.84, -16.7, y=0.035, semente=1), o.poe(barril_, 7.4, -15.6)
    pasto = [(-24.4, -9.4), (-24.4, -12), (-30, -20), (-38, -18), (-42.5, -8), (-42, 3), (-34, 4.5), (-24.4, 3), (-24.4, -5.8)]
    cerca(o, pasto)
    cancela(o, -24.4, -7.6, 90, 3.2, abre=100, lado=1)
    abrigo(o, -37.4, -8.0, 90, telha='taubilha')
    o.poe('tc_bebedouro', -29.6, 2.4, 170)
    o.poe('tc_rolo_neve', -30.5, -16.6, 30)
    o.poe('est_caminhao', -4.6, -5.6, 8, semente=1)
    a = math.radians(8)
    o.poe('tc_carga', -4.6 - 1.92 * math.sin(a), -5.6 - 1.92 * math.cos(a), 8, y=1.175, livre='carga em cima da carroceria do caminhao')
    o.poe('tc_engradados', 0.4, -9.4, 15, semente=1)
    for x, z in ((-4.6, 28), (4.4, 25), (9.2, 1.0), (-19.0, -3.2), (1.0, -15.4), (-16.6, 21.6)): o.poe('lanterna_poste', x, z, 0, y=0.0)
    veiculo(o, 'trator', 11.0, 8.4, 30)
    veiculo(o, 'carro', -10.0, 16.8, 120)
    pinheiros(o, [(-34, 27, 0), (-20, 38.5, 1), (38, 5, 1), (39, -14, 0), (33, -27, 3), (-14, -39, 0), (12, -39, 1), (-36, -26, 3)])
    monte_neve(o, [(-13, 26.2, 4.0, 2.6, 0.9), (9.4, 26.4, 3.6, 2.4, 0.7, 20), (-20.6, -21, 1.8, 4.0, 0.5), (29.6, -6.0, 3.4, 2.6, 0.8), (-19.4, 6.2, 1.6, 2.4, 0.4)])
    bermas(o, [([(0, 44), (0, 24)], 5.0), (patio_, 0, 1), *trilhas], menos=((-24.4, -7.6, 3.4), (17, -1.6, 3.0), (3.4, -20.8, 1.4), (-0.8, -27.4, 2.0)))
    o.posto(2, 30, 180, 'capanga', 14)
    o.posto(4.2, 0, 0, 'capanga', 16)
    o.posto(-33, -2, 0, 'bicho')
    for tag, x, z in (('Farm', 14.6, 9.2), ('Outdoor', -29, -11), ('Garage', 2.4, -12.4)): o.ponto(None, 'saque', tag, x, 0, z, 0, 0.6, 0)
    o.passagem('portao', 0, 0, 43, 0, 5.4)


def fazenda_boreal():
    o = Obra('fazenda_boreal', 'TUNDRA/', 'Fazenda Boreal')
    galpao(o)
    celeiro_redondo(o)
    silo_boreal(o)
    casa_do_plantador(o)
    terreiro_boreal(o)
    neve_nos_telhados(o)
    pe_de_neve(o)
    conta(o)
    sitio(o, 'nivelado', 47, 14)
    portao(o, 0, 45, 0, 5)
    ronda(o, (0, 0, 40), (0, 0, 28), (3, 0, 16), (6, 0, 2), (2, 0, -10), (-14, 0, -8), (-14, 0, 4), (-8, 0, 18))
    o.vistas += [('aerea', (8, 36, 58), (0, 0, -4), 24), ('chegada', (0, 1.8, 41), (4, 4, 0)), ('caminhao', (2.4, 1.9, 2.6), (-5, 1.6, -7)), ('batatal', (11.6, 2.4, 33), (26, 0.2, 18))]
    o.termina()


if __name__ == '__main__' and (not args() or 'fazenda_geada' in args()): fazenda_geada()

if __name__ == '__main__' and (not args() or 'sitio_do_alce' in args()): sitio_do_alce()
if __name__ == '__main__' and (not args() or 'fazenda_boreal' in args()): fazenda_boreal()
