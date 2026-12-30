from LUGAR_ilha_campo_kit import *

y1, y2, y3 = 3.0, 6.0, 9.0
faces = (6.0, -8.0, -22.0, -37.5)
estilos['muro_seco'] = dict(estilos['campo_pedra'], tinta=0.7, relevo=0.35, fiada=0.55, pedra=(0.7, 1.6))
estilos['muro_seco']['tons'] = ('StoneBlockDark', 'StoneDust', 'Concrete', 'StoneBlock')


def patamares(o):
    c = o.corpo('patamares', 0, 0, 0, fora='muro_seco', te=0.4, moderno=True)
    a, b_, d, e = faces
    chao = dict(ceu=True, piso='terra_batida')
    t1 = c.sala('baixo', -34, 34, b_, a, y1, fundo=y1 + 1.2, **chao)
    t2 = c.sala('meio', -32, 32, d, b_ - 0.01, y2, fundo=y2 + 1.2, **chao)
    t3 = c.sala('alto_', -25, 25, e, d - 0.01, y3, fundo=y3 + 1.2, **chao)
    c.escada('fora', 'baixo', -3.0, a + 4.5, 's', 2.8, material='pedra', guarda='pedra')
    c.escada('baixo', 'meio', -3.0, b_ + 4.5, 's', 2.8, material='pedra', guarda='pedra')
    c.escada('meio', 'alto_', -3.0, d + 4.5, 's', 2.8, material='pedra', guarda='pedra')
    c.escada('baixo', 'meio', 30.4, b_ + 4.5, 's', 1.8, material='pedra', guarda='ferro')
    c.escada('meio', 'alto_', -22.6, d + 4.5, 's', 1.8, material='pedra', guarda='ferro')
    c.escada('fora', 'baixo', 32.0, a + 4.5, 's', 1.8, material='pedra', guarda='ferro')
    for s_, extra in ((t1, [('n', -24.0, 2.4)]), (t2, []), (t3, [])): c.parapeito(s_, 0.75, 0.4, cor='StoneBlock', abre=extra, lados='nlo')
    trepadeira(c, [(-31, y1 + 0.76, 6.02, 0, 4, 2.6), (-13.5, y1 + 0.76, 6.02, 0, 5.5, 2.4), (14, y1 + 0.76, 6.02, 0, 5, 2.8), (24, y1 + 0.76, 6.02, 0, 4, 1.8), (-20, y2 + 0.76, -7.98, 0, 6, 2.4), (14, y2 + 0.76, -7.98, 0, 4, 2.2), (24, y2 + 0.76, -7.98, 0, 5, 2.6), (-15, y3 + 0.76, -21.98, 0, 4, 2.4), (12.5, y3 + 0.76, -21.98, 0, 5, 2.6), (21, y3 + 0.76, -21.98, 0, 4, 2.0), (34.02, y1 + 0.76, -2, 90, 6, 2.4), (32.02, y2 + 0.76, -15, 90, 7, 2.6), (-34.02, y1 + 0.76, -2, -90, 6, 2.4), (-32.02, y2 + 0.76, -15, -90, 6, 2.4), (25.02, y3 + 0.76, -30, 90, 6, 2.4), (-25.02, y3 + 0.76, -30, -90, 6, 2.2)])
    o.cova(0, -21, 29, 14.5, 2.5, 9)
    o.cova(0, -26, 27, 11.0, 5.4, 9.5)
    o.cova(0, -31, 20, 4.2, 8.4, 11)
    return c


def agua_do_morro(o, c):
    a, b_, d, e = faces
    n1, n2, n3 = y1 - 0.12, y2 - 0.12, y3 - 0.12
    corrego(o, [(7.4, n3, e + 3.2), (7.4, n3, -29.5), (5.9, n3, -27.0), (5.9, n3, d + 0.1), (5.9, n2, d + 1.6), (5.9, n2, -16.6), (4.4, n2, -13.4), (5.9, n2, -10.4), (5.9, n2, b_ + 0.1), (5.9, n1, b_ + 1.6), (5.9, n1, -3.4), (7.2, n1, -0.4), (5.9, n1, 2.6), (5.9, n1, a + 0.1), (5.9, 0.2, a + 1.6), (5.9, 0.2, 10.4), (9.0, 0.2, 11.6), (27.4, 0.2, 11.6)], 1.3, corpo=c, travessias=((5.9, n3, -24.6, 90), (5.9, n2, -11.0 + 1.6, 90), (5.9, n1, 4.0, 90), (12.0, 0.2, 11.6, 0), (22.6, 0.2, 11.6, 0)), semente=3)
    corrego(o, [(10.3, n2, -17.2), (6.3, n2, -17.2)], 0.6, corpo=c, comeca=None, acaba=None, semente=4)

    def bica():
        b = bloco('bica')
        with b.frame(12.1, y2, -17.2):
            tanque(b, -2.72, 0.95, 0, 0.44, 0.24, 0.1, 0, False)
            queda(b, -3.16, 0.94, 0, -90, 0.34, 0.12)
        for i in range(6):
            g = math.radians(-20 + i * 44)
            b.k.blob((10.42 + math.cos(g) * 0.5, y2 + 0.02, -17.2 - math.sin(g) * 0.5), (0.26, 0.24, 0.24), ('RockMid', 'StoneBlockDark', 'MossRock')[i % 3], 1, 0.16, i + 5)
        p, q = Vector((6.35, y2 + 2.35, d + 0.62)), Vector((9.55, y2 + 1.72, -17.2))
        k, L = (q - p).normalized(), (q - p).length
        lado = Vector((k.z, 0, -k.x)).normalized()
        cima = lado.cross(k) * (1 if lado.cross(k).y > 0 else -1)
        for s, h, w, t in ((0, 0.0, 0.44, 0.06), (-1, 0.13, 0.06, 0.32), (1, 0.13, 0.06, 0.32)):
            o_ = lado * s * 0.22 + cima * h
            b.k.viga(tuple(p + o_), tuple(q + o_), w, t, 'PlankDark' if s == 0 else 'WoodDark', 0)
        f_ = [p - lado * 0.19 + cima * 0.16, q - lado * 0.19 + cima * 0.16, q + lado * 0.19 + cima * 0.16, p + lado * 0.19 + cima * 0.16]
        b.a.quad(*(f_ if (f_[1] - f_[0]).cross(f_[2] - f_[0]).y > 0 else f_[::-1]), 'LumeTeal')
        yaw = math.degrees(math.atan2(k.x, k.z))
        b.marca('queda', 'corre', p.x, p.y + 0.16, p.z, yaw, 0.36, p.y - q.y, L)
        queda(b, q.x, q.y + 0.15, q.z, yaw, 0.34, 0.12)
        for t in (0.12, 0.55, 0.93):
            m = p.lerp(q, t)
            for s in (-1, 1): b.k.tube((m.x + lado.x * s * 0.34, y2 - 0.1, m.z + lado.z * s * 0.34), (m.x + lado.x * s * 0.27, m.y + 0.3, m.z + lado.z * s * 0.27), 0.06, 0.05, 7, 'BarkDark', solid=True)
            b.k.tube((m.x - lado.x * 0.36, m.y - 0.07, m.z - lado.z * 0.36), (m.x + lado.x * 0.36, m.y - 0.07, m.z + lado.z * 0.36), 0.055, sides=7, color='BarkDark')
    o.depois.append(bica)


def monjolo(o):
    x, z, y = 12.1, -17.2, y2
    c = o.corpo('monjolo', x, z, 0, y=y, fora='tabua_natural', te=0.2, alto=True, moderno=True)
    for sx in (-2.4, 2.4):
        for sz in (-2.0, 2.0): c.solido(sx - 0.11, sx + 0.11, sz - 0.11, sz + 0.11, 0, 2.7, 'WoodDark')

    def faz(b):
        for s in (1, -1):
            p = [(-3.0, 2.55, s * 2.6), (3.0, 2.55, s * 2.6), (3.0, 3.75, 0), (-3.0, 3.75, 0)]
            if s < 0: p = [p[1], p[0], p[3], p[2]]
            agua(b, *p, 'taubilha', seed=5 + s)
        for sz in (-2.0, 2.0): b.k.tijolo(-2.9, 2.5, sz - 0.1, 2.9, 2.7, sz + 0.1, 'WoodDark')
        for sx in (-2.4, 2.4):
            b.k.tijolo(sx - 0.08, 2.7, -2.0, sx + 0.08, 2.86, 2.0, 'WoodDark')
            b.k.tijolo(sx - 0.08, 2.86, -0.08, sx + 0.08, 3.6, 0.08, 'WoodDark')
        with b.frame(-0.5, 1.0, 0.0, 0, 0, 7):
            b.k.tijolo(-2.4, -0.17, -0.19, 2.3, 0.17, 0.19, 'BarkLight')
            b.k.tijolo(-2.75, -0.2, -0.3, -1.7, 0.2, 0.3, 'PlankDark')
            b.a.quad((-2.69, 0.205, -0.24), (-2.69, 0.205, 0.24), (-1.76, 0.205, 0.24), (-1.76, 0.205, -0.24), 'LumeTeal')
            for q in ((-2.75, -0.3, -2.69, 0.3), (-1.76, -0.3, -1.7, 0.3), (-2.69, -0.3, -1.76, -0.24), (-2.69, 0.24, -1.76, 0.3)): b.k.tijolo(q[0], 0.2, q[1], q[2], 0.26, q[3], 'WoodDark')
            b.k.tijolo(2.05, -0.95, -0.1, 2.25, 0.3, 0.1, 'WoodDark')
            b.d.torneia([(0.1, -1.15), (0.12, -0.95)], 'MetalDark', 8, (2.15, 0, 0))
        for s in (-1, 1): b.k.tijolo(-0.62, 0, s * 0.33 - 0.08, -0.38, 1.25, s * 0.33 + 0.08, 'WoodDark')
        b.k.tube((-0.5, 1.0, -0.5), (-0.5, 1.0, 0.5), 0.06, sides=8, color='MetalDark')
        b.solido(-3.1, 0.6, -0.3, 1.9, 1.3, 0.3)
        b.k.torneia([(0.42, 0), (0.45, 0.1), (0.36, 0.3), (0.44, 0.6), (0.38, 0.6), (0.2, 0.3)], 'BarkDark', 12, (1.72, 0, 0))
        b.solido(1.3, 0, -0.42, 2.14, 0.6, 0.42)
    depois(c, faz)
    o.poe('saco_farinha', 13.7, -18.4, 0, y=y)
    o.poe('ic_formas', 13.5, -16.2, 90, y=y)
    o.ponto(None, 'saque', 'Farm', 11.4, y, -15.2, 0, 0.6, 0)
    o.ponto(None, 'luz', 'TorchGlow', x, y + 2.3, z, 0, 8, 1.3, 1.5)


def casa_azul(o):
    c = o.corpo('casa', -7.0, -32.1, 0, y=y3, fora=[(0.8, 'campo_cal'), (None, 'campo_azul')], te=0.4, moderno=True, cor_soco='StoneBlock')
    sala_ = c.sala('sala', 0.8, 7.2, -4.6, 4.2, 0.2, 3.1, piso='tabuao', parede='duas_mar', teto='PlasterWhite')
    cozinha = c.sala('cozinha', -7.2, 0.4, -4.6, -0.4, 0.2, 3.1, piso='tijoleira', parede='duas_azulejo', teto='PlankLight', cobre=0.25)
    quarto = c.sala('quarto', -7.2, 0.4, 0.0, 4.2, 0.2, 3.1, piso='tabuao', parede='duas_rosa', teto='PlankLight', cobre=0.25)
    alto_ = c.sala('mirante', 0.8, 7.2, -4.6, 4.2, 3.8, 3.0, piso='tabuao', parede='duas_ceu', cobre=0)
    var = c.sala('alpendre', -7.6, 7.6, 4.6, 7.4, 0.2, ceu=True, piso='tijoleira')
    sac = c.sala('sacada', 1.6, 6.4, 4.6, 6.0, 3.8, ceu=True, piso='tabuao', laje=0.22)
    c.soco(-7.2, 7.2, -4.6, 4.2, y1=0.18, sai=0.05)
    c.porta('sala', 'alpendre', 'n', 2.4, 1.6, 2.6)
    c.janela('sala', 'n', 5.4, 1.7, 1.5, 0.95)
    c.janela('sala', 'l', 1.8, 1.7, 1.5, 0.95)
    c.porta('sala', 'cozinha', 'o', -3.2, 1.3, 2.5)
    c.porta('sala', 'quarto', 'o', 2.2, 1.3, 2.5)
    c.porta('cozinha', 'fora', 'o', -2.4, 1.3, 2.5)
    c.janela('cozinha', 's', -5.0, 1.6, 1.3, 1.1)
    c.janela('cozinha', 's', -2.0, 1.6, 1.3, 1.1)
    c.janela('quarto', 'n', -4.8, 1.7, 1.5, 0.95)
    c.janela('quarto', 'n', -1.6, 1.5, 1.5, 0.95)
    c.janela('quarto', 'o', 2.2, 1.5, 1.5, 0.95)
    c.porta('mirante', 'sacada', 'n', 4.0, 1.8, 2.5)
    c.janela('mirante', 'l', 2.0, 1.7, 1.5, 0.95)
    c.janela('mirante', 'l', -2.4, 1.7, 1.5, 0.95)
    c.janela('mirante', 's', 3.2, 1.7, 1.4, 0.95)
    c.janela('mirante', 'o', 2.6, 1.2, 1.2, 1.2)
    c.escada('sala', 'mirante', 6.3, 2.3, 's', 1.6, material='madeira')
    c.telhado(0.8, 7.2, -4.6, 4.2, 6.8, 2.3, 'z', 'telha_barro', 0.55, tesouras=2.8)
    c.telhado(-7.2, -0.01, -4.6, 4.2, 3.55, 2.3, 'x', 'telha_barro', 0.5, tesouras=2.6, abas=(True, False))
    telheiro(c, -7.6, 0.2, 4.6, 7.4, 'n', 3.08, 2.8, (-7.3, -3.7, 0.0), 0.2, 'telha_barro', 0.35, 'PlasterWhite', 0.1)
    for x in (1.7, 6.3): c.solido(x - 0.1, x + 0.1, 7.1, 7.3, 0.2, 2.95, 'PlasterWhite')
    c.solido(0.9, 7.1, 7.08, 7.32, 2.95, 3.15, 'PlasterWhite')
    depois(c, lambda b: agua(b, (0.75, 3.1, 7.8), (7.65, 3.1, 7.8), (7.65, 3.52, 6.0), (0.75, 3.52, 6.0), 'telha_barro', seed=23))
    grade_ferro(c, 3.8, [(1.66, 4.62), (1.66, 5.94), (6.34, 5.94), (6.34, 4.62)], cor='PlasterWhite')
    pinta_portas(c, 'ClothNavy', 'PlasterWhite')
    venezianas(c, 'PlasterWhite', ('sala', 'quarto', 'mirante'))
    sala_.encosta('sofa_sala', 'o', -0.6)
    sala_.poe('mesa_centro', 3.0, -0.6, 90)
    sala_.encosta(estante_, 's', 1.6)
    sala_.encosta('relogio', 's', 3.0)
    sala_.poe('com_tapete', 3.6, 0.4, 90, semente=1)
    lustra(sala_, ((3.4, 1.4),), 'com_pendente')
    sala_.saque(4.0, 2.6, 'Living')
    m = cozinha.poe('mesa_jantar', -3.4, -2.6, 0, semente=2)
    volta(cozinha, m, ('d', ('f', -0.3), ('f', 0.3)), 'cadeira_simples')
    posta(o, m, (('garrafa_termica' if 'garrafa_termica' in acervo else 'jarro', 0.2, 0), ('caneca', -0.2, 0.1)))
    cozinha.encosta('fogao_lenha', 'n', -5.8)
    cozinha.encosta('panelas_parede', 'n', -5.8, y=1.7)
    cozinha.encosta('pia_pedra', 's', -3.5)
    cozinha.encosta('com_engradado', 's', -6.6)
    lampadas(cozinha, ((-3.4, -2.4),), 2.7, alcance=9)
    cozinha.saque(-1.0, -3.6, 'Kitchen')
    cama(quarto, 's', -5.6, semente=0, criados=())
    quarto.encosta(guarda_, 's', -2.2)
    lampadas(quarto, ((-3.2, 2.0),), 2.7, alcance=9)
    quarto.caixa_saque('roupas', 's', -0.6)
    quarto.saque(-2.6, 2.8, 'Bedroom')
    alto_.encosta('escrivaninha', 'o', -0.8)
    alto_.poe('cadeira_simples', 2.05, -0.8, -90)
    alto_.encosta(estante_, 'o', -2.6)
    alto_.poe('ic_luneta', 2.0, 2.8, 0)
    lampadas(alto_, ((3.0, 0.6),), 2.75, alcance=10)
    alto_.caixa_saque('nobre', 's', 3.6)
    alto_.saque(3.0, -1.6, 'Office')
    alto_.posto(2.8, 1.4, 0, 'convidado')
    var.poe('ic_rede', -5.4, 5.9, 0, semente=1)
    var.poe('com_cadeira_bar', -2.6, 5.2, 0)
    var.poe('com_jardineira', 5.4, 5.1, 0, semente=1)
    arandela(c, 1.2, 2.3, 4.6, 0, 8, 1.1)
    o.vistas += [('casa', (2.4, y3 + 1.8, -23.2), (-7, y3 + 2.6, -31)), ('sacada', (-3.0, y3 + 5.5, -26.8), (0, 2, 14), 17)]


guarda_ = leve('guarda_roupa', 0.6)


def colonos(o):
    c = o.corpo('colonos', 19.5, -2.6, 0, y=y1, fora=[(0.5, 'campo_pedra'), (None, 'tabua_clara')], te=0.3, moderno=True, cor_soco='StoneBlockDark')
    a = c.sala('casa_a', -7.0, -0.2, -3.4, 1.8, 0.2, 2.9, piso='tabuao', parede='tabua_clara', cobre=0)
    b_ = c.sala('casa_b', 0.2, 7.0, -3.4, 1.8, 0.2, 2.9, piso='tabuao', parede='tabua_verde', cobre=0)
    var = c.sala('varanda', -7.3, 7.3, 2.1, 4.3, 0.2, ceu=True, piso='tabuao')
    c.soco(-7.0, 7.0, -3.4, 1.8, y1=0.45, sai=0.05)
    for nome, m in (('casa_a', -3.6), ('casa_b', 3.6)):
        c.porta(nome, 'varanda', 'n', m + 1.9, 1.3, 2.5)
        c.janela(nome, 'n', m - 1.2, 1.7, 1.3, 1.0)
        c.janela(nome, 's', m, 1.7, 1.2, 1.1)
    c.janela('casa_a', 'o', -0.8, 1.4, 1.2, 1.0)
    c.janela('casa_b', 'l', -0.8, 1.4, 1.2, 1.0)
    c.telhado(-7.0, 7.0, -3.4, 1.8, 3.1, 1.9, 'x', 'taubilha', 0.5, tesouras=3.4)
    telheiro(c, -7.3, 7.3, 2.1, 4.3, 'n', 3.05, 2.78, (-7.0, -2.4, 2.4, 7.0), 0.2, 'taubilha', 0.3, 'WoodDark', 0.09)
    pinta_portas(c, 'TimberRed', 'TimberRed')
    for s_, m, i in ((a, -3.6, 0), (b_, 3.6, 1)):
        s_.encosta('beliche' if i else 'cama_solteiro', 'l' if i else 's', -2.6 if i else m - 2.4)
        q = s_.poe('mesa_pequena', m + 0.2, -0.4)
        s_.poe('banqueta', m - 0.6, -0.4)
        o.sobre(q, 'lampiao', 0, 0)
        lampadas(s_, ((m, 0.2),), 2.55, 'lanterna_teto', alcance=8)
    a.encosta('arca', 'o', 0.9)
    a.saque(-2.0, -2.2, 'Bedroom')
    b_.encosta('armario', 'o', -2.4)
    b_.poe('violao', 6.5, 1.3, -120)
    b_.caixa_saque('vila', 'o', 0.2)
    b_.saque(3.0, 0.8, 'Living')
    var.poe('banco', -4.9, 2.4, 0)
    var.poe('barril', 6.6, 2.6)
    o.vistas += [('colonos', (10, y1 + 1.8, 4.6), (20, y1 + 1.8, -2))]


def tulha(o):
    c = o.corpo('tulha', -24, 13.4, 0, fora=[(1.2, 'campo_pedra'), (None, 'tabua_natural')], te=0.4, moderno=True, cor_soco='StoneBlockDark')
    maq = c.sala('maquinas', -7, 7, -5, 5, 0.2, 6.2, piso='tijoleira', parede='tabua_clara', cobre=0)
    mez = c.sala('tulhas', -7, 7, -5, -1.0, y1, 3.4, piso='tabuao', parede='tabua_clara', dentro=True, laje=0.3, cobre=0)
    c.solido(-7, 7, -5, -1.0, y1 - 0.3, y1, 'WoodDark')
    for x in (-3.4, 0.6, 4.0): c.solido(x - 0.13, x + 0.13, -1.3, -1.04, 0.2, y1 - 0.3, 'WoodDark')
    c.soco(-7, 7, -5, 5, y1=0.18, sai=0.06)
    c.abre('maquinas', 'fora', 'n', 0, 3.6, 3.4, 'portao')
    c.porta('maquinas', 'fora', 'o', 2.4, 2.0, 2.7)
    c.porta('tulhas', 'fora', 's', 0.0, 1.6, 2.6, folha=False, tipo='vao')
    for x in (-4.8, 4.8): c.janela('maquinas', 'n', x, 1.8, 1.5, 1.2)
    for x in (-4.8, 0, 4.8): c.janela('maquinas', 'n', x, 1.7, 1.1, 4.4)
    for z in (-3.0,):
        for lado in 'lo': c.janela('tulhas', lado, z, 1.6, 1.4, 0.95)
    c.janela('tulhas', 's', -4.4, 1.6, 1.3, 1.0)
    c.janela('tulhas', 's', 4.4, 1.6, 1.3, 1.0)
    c.escada('maquinas', 'tulhas', 6.1, 3.2, 's', 1.6, material='madeira')
    for u0, u1 in ((-6.96, -1.98), (-1.22, 5.2)): c.guardas.append(('madeira', [[(u0, y1, -1.06), (u1, y1, -1.06)]]))
    c.telhado(-7, 7, -5, 5, 6.4, 3.1, 'x', 'taubilha', 0.7, tesouras=3.4)
    p = o.corpo('ponte_tulha', -24, 0, 0, fora='tabua_natural', te=0.3, alto=True, moderno=True)
    p.sala('ponte', -1.12, 1.12, 6.02, 7.98, y1, ceu=True, piso='tabuao', laje=0.22)
    for x in (-1.0, 1.0): p.solido(x - 0.1, x + 0.1, 6.6, 6.8, -0.4, y1 - 0.2, 'WoodDark')
    for s in (-1, 1): p.guardas.append(('madeira', [[(s * 1.05, y1, 6.35), (s * 1.05, y1, 7.95)]]))

    def bica(b):
        b.k.viga((-1.6, 3.35, -1.4), (-1.6, 3.2, 0.9), 0.5, 0.1, 'PlankDark', 0)
        for s in (-1, 1): b.k.viga((-1.6 + s * 0.25, 3.45, -1.4), (-1.6 + s * 0.25, 3.3, 0.9), 0.06, 0.26, 'WoodDark', 0)
        for x in (-6.93, -4.12, -1.31): b.k.tijolo(x - 0.05, y1, -4.98, x + 0.05, y1 + 1.18, -2.5, 'WoodDark')
        for x, monte in ((-5.525, 'Berry'), (-2.715, 'BarkDark')):
            for h in range(4):
                for zz in (-4.98, -2.6): b.k.tijolo(x - 1.355, y1 + 0.02 + h * 0.28, zz, x + 1.355, y1 + 0.28 + h * 0.28, zz + 0.08, ('PlankDark', 'WoodLight', 'PlankDark')[h % 3])
            grao = lambda u, v: (x - 1.355 + 2.71 * u / 6, y1 + 0.62 + 0.3 * math.sin(math.pi * u / 6) * math.sin(math.pi * v / 5) + 0.05 * math.sin(u * 2.1 + v * 1.7), -4.9 + 2.3 * v / 5)
            for u in range(6):
                for v in range(5): b.k.quad(grao(u, v), grao(u, v + 1), grao(u + 1, v + 1), grao(u + 1, v), monte)
        b.solido(-6.98, y1, -4.98, -1.26, y1 + 1.15, -2.5)
    depois(c, bica)
    maq.poe('ic_beneficiadora', -1.4, 1.4, 0)
    maq.encosta('ic_sacas_cafe', 'o', -2.2)
    maq.encosta('ic_sacas_cafe', 's', -3.6, semente=0)
    maq.encosta('ic_sacas_cafe', 's', -1.2, semente=1)
    maq.poe('ic_balanca_saca', 2.6, -3.2, 0)
    maq.encosta('ic_peneiras', 's', 1.4, y=1.1)
    maq.poe('ic_rodo', -6.7, 0.2, 90)
    lampadas(maq, ((-3.2, 2.4), (3.2, 2.4)), 5.2, alcance=12, forca=2.3)
    maq.luz(-1.6, 2.2, -3.2, 'TorchGlow', 8, 1.5)
    maq.caixa_saque('ferramentas', 's', 4.6)
    maq.saque(2.4, 2.2, 'Farm')
    maq.posto(2.2, 0.4, 0, 'convidado')
    mez.luz(-0.4, 2.6, -2.4, 'TorchGlow', 9, 1.6)
    mez.caixa_saque('mercado', 's', 2.4)
    mez.saque(3.4, -2.4, 'Farm')
    letreiro(c, 'CAFÉ DO MORRO', 0, 4.02, 5.4, 0, 4.6, 0.5, 'TimberRed', 'PlasterCream', 'TORRADO NA HORA', moldura='PlasterCream')
    o.vistas += [('tulha', (-10, 1.8, 30), (-24, 4, 13)), ('maquinas', (-18.2, 1.9, 17.6), (-26, 2, 12), 15)]


def terreiro(o):
    c = o.corpo('secagem', 12, 22, 0, fora='campo_pedra', te=0.3, moderno=True)
    s = c.sala('terreiro', -13, 13, -7.5, 7.5, 0.16, ceu=True, piso='tijoleira', fundo=0.8)
    for q in ((-13.25, -13, -7.75, 7.75), (13, 13.25, -7.75, 7.75), (-13, 13, -7.75, -7.5), (-13, -3, 7.5, 7.75), (3, 13, 7.5, 7.75)): c.solido(*q, -0.4, 0.34, 'StoneBlock')
    for i, (x, z, g) in enumerate(((-9.5, -4.2, 0), (-5.2, -4.4, 10), (-0.8, -4.2, 0), (4.0, -4.4, 5), (9.0, -4.0, 0), (-8.6, 3.6, 0), (9.4, 3.4, 20))): s.poe('ic_cafe_monte', x, z, g, semente=i)

    def leiras(b):
        rng = random.Random(8)
        for j in range(5):
            z, n = -1.6 + j * 0.95, 20
            aneis = []
            for i in range(n + 1):
                x, q = -6.0 + 12.1 * i / n, 0.35 if i in (0, n) else rng.uniform(0.85, 1.1)
                aneis.append([(x, 0.15 + h * q, z + v * q) for h, v in ((0, 0.34), (0.11, 0.2), (0.17, 0.0), (0.11, -0.2), (0, -0.34))])
            for i, (a, d) in enumerate(zip(aneis, aneis[1:])):
                for k in range(4): b.d.quad(a[k], d[k], d[k + 1], a[k + 1], ('BarkDark', 'TimberRedDark', 'Berry', 'BarkDark')[(i * 3 + j + k) % 4])
    depois(c, leiras)
    s.poe('ic_carrinho' if 'ic_carrinho' in acervo else 'carrinho_carga', 6.9, 1.2, 40)

    def rodos(b):
        for x, z, g in ((-3.4, 2.9, 25), (3.2, -2.6, 200), (11.0, -1.0, 95)):
            with b.frame(x, 0.2, z, g):
                b.d.tube((0, 0.05, 0), (0, 0.32, 1.7), 0.02, sides=5, color='WoodLight')
                b.d.tijolo(-0.45, 0.0, -0.03, 0.45, 0.15, 0.02, 'PlankDark')
    depois(c, rodos)
    s.saque(0.6, 5.2, 'Farm')
    o.posto(14, 26, 180, 'bicho', y=0.18)
    estradinha(o, [(-3, 45), (-3, 35), (-4.1, 28), (-4.1, 20), (-3, 14.4), (-3, 10.4)], 5.0, semente=21, solta=(1,))
    chao_batido(o, [(-15, 26), (-5.4, 27), (-5, 12), (-1.2, 10.4), (-15, 8.6), (-19, 18.9), (-32, 18.9), (-31, 23)], semente=22)
    estradinha(o, [(-3, 12.6), (4, 13.2), (26, 13.2), (30.6, 12.8), (32, 10.8)], 1.8, semente=23, sulcos=False, solta=(1,), curva=3)
    porteira(o, -3, 43.5, 0, 6.0, 'rustica', 'FAZENDA DO MORRO', 'PlasterWhite', 'ClothNavy')
    cerca_linha(o, [(0.6, 43.5), (12, 42), (22, 37.5), (31, 31)], 'rustica')
    cerca_linha(o, [(-6.6, 43.5), (-16, 41), (-26, 35.6)], 'rustica')
    lavoura(o, 'cafe', -19.5, 30.5, 17, 9)
    lavoura(o, 'cafe', -20.4, -1.4, 22, 9.6, 0, y1)
    lavoura(o, 'cafe', -17.4, -14.2, 19, 8.6, 0, y2)
    lavoura(o, 'cafe', 22.6, -15.6, 14, 10, 0, y2)
    lavoura(o, 'abobora', 15.6, -30, 9, 12, 0, y3)
    planta_fora(o, [('ic_arvore', 29.4, 17.4, 0, 0), ('ic_arvore', -11.5, 33.5, 0, 2), ('ic_bananeira', 30, 22), ('ic_bananeira', 32, 25.5), ('ic_arvore', -37, 9, 0, 1), ('ic_arvore', 33.5, 33 - 14.4, 0, 1)])
    for x, z, i in ((-21.4, -32.0, 0), (22, -24.6, 2)): o.poe('ic_arvore', x, z, 30, y=y3, semente=i)
    for x, z in ((-17.6, -35.4), (-17.8, -27.4)): o.poe('ic_bananeira', x, z, 0, y=y3)
    o.poe('ic_horta', 11.0, -24.6, 0, y=y3)
    o.poe('varal_roupa', 11.6, 3.4, 0, y=y1)
    for x, z, y, g in ((-6.4, 30, 0, 0), (0.8, 13.4, 0, 180), (-5.8, 4.4, y1, 0), (1.0, -9.6, y2, 180), (1.8, -23.2, y3, 0), (28.2, 4.6, y1, 180)): o.poe('lanterna_poste', x, z, g, y=y)
    for x, z in ((-28.5, 21.5), (-27.2, 21.8)): o.poe(barril_, x, z)
    o.poe('ic_rolo_feno', 27.4, 22.4, 20)
    veiculo(o, 'trator', -13, 24.6, 100)
    veiculo(o, 'colheitadeira', -8.6, 38.4, 240)
    veiculo(o, 'carro', 2.8, 34.5, 200)
    o.posto(-8, 22, 0, 'bicho')
    o.posto(9.6, 0.2, 90, 'bicho', y=y1)
    o.posto(-8, -19.4, 0, 'bicho', y=y2)
    o.posto(9, -26, 0, 'convidado', y=y3)
    o.ponto(None, 'saque', 'Outdoor', -6.8, y2, -17.4, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Garage', -11, 0, 20.4, 0, 0.6, 0)

    def pedras_do_morro():
        rng = random.Random(5)
        b = bloco('pedras_morro')
        for i in range(34):
            a = rng.uniform(math.radians(100), math.radians(260))
            r = rng.uniform(39, 47)
            x, z = math.sin(a) * r, math.cos(a) * r
            if abs(x) < 35 and -8 < z < 6 or abs(x) < 33 and -22 < z < -7 or abs(x) < 26 and -38.4 < z < -21: continue
            y, s = o.terreno(x, z), rng.uniform(0.6, 1.8)
            b.d.blob((x, y + s * 0.1, z), (s, s * 0.7, s * 0.9), ('RockMid', 'StoneBlockDark', 'MossRock')[i % 3], 1, 0.22, i)
            b.casco([(x + math.cos(math.tau * q / 6) * s * 0.85, y + h, z + math.sin(math.tau * q / 6) * s * 0.8) for q in range(6) for h in (-0.4, s * 0.55)])
    o.depois.append(pedras_do_morro)


def fazenda_morro():
    o = Obra('fazenda_morro', 'ILHA/', 'Fazenda do Morro')
    c = patamares(o)
    agua_do_morro(o, c)
    monjolo(o)
    casa_azul(o)
    colonos(o)
    tulha(o)
    terreiro(o)
    mato(o, 45, 170, 3)
    sitio(o, 'nivelado', 46, 14)
    portao(o, -3, 45, 0, 6)
    ronda(o, (-3, 0, 40), (-3, 0, 31), (-3, 0, 22), (-3, 0, 14), (-12, 0, 21), (-3, 0.2, 27), (4, 0.2, 22), (14, 0.2, 21))
    o.vistas += [('chegada', (-1, 1.8, 48), (0, 6, -10)), ('aerea', (10, 34, 52), (0, 3, -6), 24), ('longe', (-34, 5, 60), (0, 5, -6), 28), ('cascata', (0.4, 1.8, 17), (6, 4, 0)), ('corrego', (1.6, y2 + 2.6, -8.8), (7, y2 + 0.8, -20)), ('monjolo', (6.9, y2 + 1.7, -13.4), (11, y2 + 1.0, -18)), ('tulhas', (-19.2, y1 + 1.7, 11.6), (-25, y1 + 0.6, 9.6), 15), ('terraco', (-9.0, y2 + 1.7, -9.4), (-24, y1, 0)), ('fundos', (30, 6, -54), (0, 8, -28))]
    o.termina()


if __name__ == '__main__' and (not args() or 'fazenda_morro' in args()): fazenda_morro()
