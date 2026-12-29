from LUGAR_porto_comercio_kit import *

altura = lambda k: 0.2 if k == 0 else 4.7 + 3.7 * (k - 1)
topo = altura(5)
borda = 'PlasterWhite'
raioSacada = 2.0


def estrutura(o):
    c = o.corpo('hotel', fora=[(0.62, 'barra_azul'), (0.76, 'faixa_mar'), (4.35, 'porto_branco'), (None, 'porto_rosa')], te=0.45, moderno=True, cor_soco='ConcreteDark')
    claro = dict(piso='granilite', parede='porto_branco', teto='PlasterWhite')
    s = {}
    s['saguao'] = c.sala('saguao', -6, 4.25, -2.6, 10.4, 0.2, 4.0, **claro)
    s['restaurante'] = c.sala('restaurante', -6, 4.25, -12.4, -2.95, 0.2, 4.0, piso='ladrilho', parede='porto_menta', teto='PlasterWhite')
    s['galeria'] = c.sala('galeria', 4.6, 8.65, -2.6, 0.65, 0.2, 4.0, **claro)
    s['servico'] = c.sala('servico', 4.6, 8.65, -5.45, -2.95, 0.2, 4.0, piso='branco', parede='porto_branco', teto='PlasterWhite')
    s['elevador'] = c.sala('elevador', 4.6, 7.0, 1.0, 3.45, 0.2, 2.8, piso='vinil', parede='chapa', teto='SteelGrayLight', cobre=1.7)
    s['bar'] = c.sala('bar', 9.1, 16.5, -2.6, 10.4, 0.2, 4.0, piso='taco', parede='porto_ocre', teto='PlasterCream')
    s['cozinha'] = c.sala('cozinha', 9.1, 16.5, -12.4, -2.95, 0.2, 4.0, piso='branco', parede='parede_azulejo', teto='PlasterWhite')
    c.solido(7.4, 8.7, 0.9, 3.5, -1.2, 4.6)
    s['terraco'] = c.sala('terraco', -16.9, -6.45, -12.85, 4.0, 0.2, ceu=True, piso='varanda')
    c.parapeito(s['terraco'], 0.85, 0.25, cor=borda, abre=[('o', -4.4, 3.0), ('n', -11.6, 3.0)])
    for k in range(5):
        y, h = altura(k), 4.0 if k == 0 else 3.2
        for lado, z0, z1 in (('a', 3.8, 10.4), ('b', -12.4, -5.8)): s['escada_%s%d' % (lado, k)] = c.sala('escada_%s%d' % (lado, k), 4.6, 8.65, z0, z1, y, h, piso='vinil', parede='porto_branco', teto='PlasterWhite')
        if not k: continue
        parede = (None, 'porto_creme', 'porto_pessego', 'porto_menta', 'porto_ocre')[k]
        s['corredor%d' % k] = c.sala('corredor%d' % k, 1.75, 4.25, -12.4, 10.4, y, h, piso='granilite', parede='porto_creme', teto='PlasterWhite')
        s['quarto_s%d' % k] = c.sala('quarto_s%d' % k, -6, 1.4, -12.4, -2.85, y, h, piso='taco', parede=parede, teto='PlasterWhite')
        s['quarto_n%d' % k] = c.sala('quarto_n%d' % k, -6, 1.4, 0.85, 10.4, y, h, piso='taco', parede=parede, teto='PlasterWhite')
        s['banho_s%d' % k] = c.sala('banho_s%d' % k, -6, -2.5, -2.5, 0.5, y, h, piso='branco', parede='parede_azulejo', teto='PlasterWhite')
        s['banho_n%d' % k] = c.sala('banho_n%d' % k, -2.15, 1.4, -2.5, 0.5, y, h, piso='branco', parede='parede_azulejo', teto='PlasterWhite')
        s['rouparia%d' % k] = c.sala('rouparia%d' % k, 4.6, 8.65, -5.45, 3.45, y, h, piso='vinil', parede='porto_creme', teto='PlasterWhite')
        mar = s['sacada_mar%d' % k] = c.sala('sacada_mar%d' % k, -8.45, -6.45, -12.85, 10.85, y, ceu=True, piso='varanda', laje=0.34)
        rua = s['sacada_rua%d' % k] = c.sala('sacada_rua%d' % k, -6.45, 9.1, 10.85, 12.85, y, ceu=True, piso='varanda', laje=0.34)
        c.parapeito(mar, 1.0, 0.18, cor=borda, abre=[('n', -7.36, 1.82)])
        c.parapeito(rua, 1.0, 0.18, cor=borda, abre=[('o', 11.76, 1.82)])
        depois(c, lambda b, y=y: quarto_de_roda(b, -6.45, 10.85, raioSacada, -90, 0, y, 0.34, 1.0, 'Clay', borda))
    s['solario'] = c.sala('solario', 9.1, 16.95, -12.85, 10.85, 4.7, ceu=True, piso='varanda')
    c.parapeito(s['solario'], 1.0, 0.25, cor=borda)
    for lado, z0, z1 in (('a', 3.8, 10.4), ('b', -12.4, -5.8)): s['escada_%s5' % lado] = c.sala('escada_%s5' % lado, 4.6, 8.65, z0, z1, topo, 3.0, piso='vinil', parede='porto_branco', teto='PlasterWhite')
    s['bar_alto'] = c.sala('bar_alto', 1.6, 8.65, -5.45, 3.45, topo, 3.0, piso='ladrilho', parede='porto_menta', teto='PlasterWhite')
    deque = topo + 1.1
    for nome, x0, x1, z0, z1 in (('cobertura', -6.45, 4.15, 6.0, 10.85), ('cobertura_n', -1.2, 4.15, 3.9, 6.0), ('cobertura_m', -1.2, 1.15, -5.9, 3.9), ('cobertura_s', -1.2, 4.15, -10, -5.9), ('cobertura_f', -6.45, 4.15, -12.85, -10)):
        s[nome] = c.sala(nome, x0, x1, z0, z1, topo, ceu=True, piso='varanda')
        c.parapeito(s[nome], 1.05, 0.18, cor=borda)
    s['deque'] = c.sala('deque', -6.45, -1.2, -10, 6.0, deque, ceu=True, piso='tabua', fundo=1.2)
    c.parapeito(s['deque'], 1.0, 0.18, cor=borda)
    c.vazio(-5.5, -2.1, -8, 2.6, topo - 0.02, deque + 0.5, s['deque'])
    c.vazio(-5.5, -2.1, 2.6, 3.3, topo + 0.36, deque + 0.5, s['deque'])
    c.vazio(-5.5, -2.1, 3.3, 4.0, topo + 0.74, deque + 0.5, s['deque'])
    return c, s


def aberturas(c):
    c.porta('saguao', 'fora', 'n', -1.2, 2.6, 2.9)
    for u in (-4.4, 2.6): c.janela('saguao', 'n', u, 2.2, 2.5, 0.6)
    c.porta('saguao', 'terraco', 'o', 1.6, 2.0, 2.7)
    c.janela('saguao', 'o', 7.4, 3.4, 2.4, 0.7)
    c.abre('saguao', 'restaurante', 's', -2.6, 3.4, 3.2, 'vao')
    c.abre('saguao', 'galeria', 'l', -1.0, 2.6, 3.0, 'vao')
    c.abre('galeria', 'bar', 'l', -1.0, 2.6, 3.0, 'vao')
    c.abre('saguao', 'elevador', 'l', 2.2, 1.6, 2.5, 'vao')
    c.abre('restaurante', 'servico', 'l', -4.2, 1.6, 2.7, 'vao')
    c.porta('servico', 'cozinha', 'l', -4.2, 1.5, 2.6)
    for z in (-10.7, -4.6): c.abre('restaurante', 'terraco', 'o', z, 2.4, 2.9, 'vao')
    c.janela('restaurante', 'o', -7.65, 2.4, 2.2, 0.8)
    for x in (-3.8, 1.6): c.janela('restaurante', 's', x, 2.8, 2.2, 0.9)
    c.porta('bar', 'fora', 'n', 14.6, 2.0, 2.7)
    c.janela('bar', 'n', 11.0, 2.6, 2.3, 0.7)
    for z in (0.6, 4.2, 7.8): c.janela('bar', 'l', z, 2.4, 2.1, 0.9)
    c.porta('cozinha', 'fora', 'l', -4.6, 1.5, 2.6)
    for z in (-10.6, -7.6): c.janela('cozinha', 'l', z, 1.8, 1.3, 1.5)
    c.janela('cozinha', 's', 12.4, 2.6, 1.3, 1.5)
    c.abre('saguao', 'escada_a0', 'l', 4.62, 1.5, 2.8, 'vao')
    c.abre('restaurante', 'escada_b0', 'l', -6.62, 1.5, 2.8, 'vao')
    for k in range(5):
        a, b = ('escada_a%d' % k, 'escada_a%d' % (k + 1)), ('escada_b%d' % k, 'escada_b%d' % (k + 1))
        c.escada(*a, 5.65, 5.3, 'n', 1.7, 'U', 'concreto', 'd', 'ferro')
        c.escada(*b, 7.6, -7.3, 's', 1.7, 'U', 'concreto', 'd', 'ferro')
        if not k: continue
        corredor, qs, qn, mar, rua = ('%s%d' % (n, k) for n in ('corredor', 'quarto_s', 'quarto_n', 'sacada_mar', 'sacada_rua'))
        c.abre(corredor, a[0], 'l', 4.62, 1.5, 2.6, 'vao')
        c.abre(corredor, b[0], 'l', -6.62, 1.5, 2.6, 'vao')
        c.porta(corredor, qs, 'o', -4.1, 1.3, 2.5)
        c.porta(corredor, qn, 'o', 2.1, 1.3, 2.5)
        c.porta(corredor, 'rouparia%d' % k, 'l', -2.2, 1.3, 2.5)
        c.porta(corredor, rua, 'n', 3.0, 1.4, 2.5)
        c.janela(corredor, 's', 3.0, 1.5, 1.7)
        c.porta(qs, 'banho_s%d' % k, 'n', -4.6, 1.25, 2.5)
        c.porta(qn, 'banho_n%d' % k, 's', -0.9, 1.25, 2.5)
        c.porta(qs, mar, 'o', -5.4, 2.0, 2.5)
        c.porta(qn, mar, 'o', 3.6, 2.0, 2.5)
        c.janela(qs, 'o', -9.4, 3.0, 1.8, 0.85)
        c.janela(qn, 'o', 7.6, 3.0, 1.8, 0.85)
        c.janela(qs, 's', -2.6, 3.0, 1.8, 0.85)
        c.janela(qn, 'n', -2.6, 3.4, 1.8, 0.85)
        c.janela('banho_s%d' % k, 'o', -0.6, 1.1, 0.8, 1.6)
        for lado, z in (('escada_a%d' % k, 'n'), ('escada_b%d' % k, 's')): c.janela(lado, z, 6.62, 2.4, 1.0, 2.0)
        if k > 1: c.janela('rouparia%d' % k, 'l', -1.0, 3.0, 1.5, 0.95)
    c.porta('rouparia1', 'solario', 'l', -2.2, 1.4, 2.5)
    c.janela('rouparia1', 'l', 1.2, 2.2, 1.5, 0.95)
    c.porta('escada_a5', 'cobertura_n', 'o', 4.62, 1.4, 2.5, folha=False, tipo='vao')
    c.porta('escada_b5', 'cobertura_s', 'o', -6.62, 1.4, 2.5, folha=False, tipo='vao')
    c.abre('bar_alto', 'cobertura_m', 'o', -1.0, 4.0, 2.6, 'vao')
    c.porta('bar_alto', 'cobertura_s', 's', 2.9, 1.4, 2.5)
    c.porta('bar_alto', 'cobertura_n', 'n', 2.9, 1.4, 2.5)
    for z in (-3.2, 1.2): c.janela('bar_alto', 'l', z, 3.0, 1.5, 0.95)
    c.escada('cobertura', 'deque', -3.8, 7.5, 's', 2.4, material='madeira', guarda=None)
    c.escada('cobertura_f', 'deque', -3.8, -11.5, 'n', 2.4, material='madeira', guarda=None)


def fachada(o, c, s):
    def enfeite(b):
        y = 3.45
        frente = [(-5.2, 10.85), (-5.2, 13.0), (-4.7, 13.9), (-3.8, 14.35), (1.4, 14.35), (2.3, 13.9), (2.8, 13.0), (2.8, 10.85)]
        placa_plana(b, frente, y, y + 0.26, borda, 'PlasterWhite', 'HullRed')
        for x in (-3.9, -2.9, 0.5, 1.5):
            b.k.tube((x, 0, 13.55), (x + (0.35 if x in (-3.9, 0.5) else -0.35), y, 13.55), 0.05, sides=8, color='MetalLight')
        for x in (-3.4, 1.0): b.solido(x - 0.55, 0, 13.5, x + 0.55, y, 13.6)
        for x in (-4.0, -2.4, 0.0, 1.6): b.g.tijolo(x - 0.16, y - 0.05, 12.0, x + 0.16, y - 0.002, 12.32, 'TorchGlow', sem='c')
        b.marca('luz', 'TorchGlow', -1.2, y - 0.5, 12.4, 0, 9.0, 1.8, 1.5)
        escrita(b, 'HOTEL CORAL', -1.2, y + 0.62, 14.2, 0, 0.62, 'LightBladeRed', 'g')
        escrita(b, 'HOTEL CORAL', -1.2, y + 0.62, 14.17, 180, 0.62, 'HullRed', 'k')
        b.k.tijolo(-4.1, y + 0.26, 14.12, 1.7, y + 0.33, 14.24, 'MetalDark')
        alto = topo + 3.35
        for texto, x, h in (('HOTEL', -1.15, 1.35), ('CORAL', -1.15, 1.9)):
            v = alto + (1.95 if texto == 'HOTEL' else 0.0)
            escrita(b, texto, x, v, 10.72, 0, h, 'LightBladeRed', 'g', 9.6)
            escrita(b, texto, x, v, 10.6, 180, h, 'HullRed', 'k', 9.6)
        for x in (-6.0, -3.6, -1.15, 1.3, 3.7):
            b.k.tube((x, topo + 1.0, 10.66), (x, alto + 2.75, 10.66), 0.05, sides=6, color='MetalDark')
            b.d.tube((x, topo + 0.05, 9.2), (x, alto + 1.0, 10.62), 0.035, sides=5, color='MetalDark')
        for v in (alto - 1.05, alto + 1.05, alto + 2.75): b.k.tube((-6.2, v, 10.66), (3.9, v, 10.66), 0.04, sides=5, color='MetalDark')
        for x in (-4.0, 1.7): b.marca('luz', 'Fire', x, alto + 0.6, 11.8, 0, 13.0, 2.4, 1.5)
        for k in range(1, 5):
            v = altura(k) + 2.3
            escrita(b, '%dº ANDAR' % k, 4.235, v, -0.55, -90, 0.16, 'LabTeal', 'd')
    depois(c, enfeite)
    toldo(c, 11.0, 3.35, 10.85, 0, 3.2, 1.2, 0.4, ('ClothRed', 'PlasterWhite'))
    toldo(c, 14.6, 3.35, 10.85, 0, 2.6, 1.2, 0.4, ('ClothRed', 'PlasterWhite'))
    letreiro(c, 'BAR ATLÂNTICO', 6.4, 2.6, 10.85, 0, 3.4, 0.7, 'ClothNavy', 'TorchGlow', 'PIANO E COQUETÉIS', True, 'Brass')
    for z in (0.6, 4.2, 7.8): toldo(c, 16.95, 3.35, z, 90, 2.8, 1.0, 0.36, ('ClothRed', 'PlasterWhite'))
    c.friso(4.6, 8.65, -12.4, 10.4, topo + 3.5, alto=0.3, sai=0.16, cor=borda)

    def piscina(b):
        x0, x1, z0, z1, f, d, nivel = -5.5, -2.1, -8.0, 4.0, topo - 0.02, topo + 1.1, topo + 0.92
        b.a.quad((x0, nivel, z0), (x0, nivel, z1), (x1, nivel, z1), (x1, nivel, z0), 'WaterShallow')
        tanque(b, (x0 + x1) / 2, nivel, (z0 + z1) / 2, (x1 - x0) / 2, (z1 - z0) / 2, 0.92, redondo=False)
        b.k.quad((x0, f + 0.012, z0), (x0, f + 0.012, 2.6), (x1, f + 0.012, 2.6), (x1, f + 0.012, z0), 'LabTeal')
        for i in range(3): b.d.quad((x0 + 0.6 + i * 0.95, f + 0.02, z0 + 0.4), (x0 + 0.6 + i * 0.95, f + 0.02, 2.2), (x0 + 0.78 + i * 0.95, f + 0.02, 2.2), (x0 + 0.78 + i * 0.95, f + 0.02, z0 + 0.4), 'ClothNavy')
        for x, s_ in ((x0, 1), (x1, -1)):
            q = [(x + s_ * 0.012, f, z1), (x + s_ * 0.012, f, z0), (x + s_ * 0.012, d - 0.03, z0), (x + s_ * 0.012, d - 0.03, z1)]
            b.k.quad(*(q if s_ > 0 else q[::-1]), 'PlasterSky')
        b.k.quad((x0, f, z0 + 0.012), (x1, f, z0 + 0.012), (x1, d - 0.03, z0 + 0.012), (x0, d - 0.03, z0 + 0.012), 'PlasterSky')
        for a, c_, e, g in ((x0 - 0.3, x1 + 0.3, z0 - 0.3, z0), (x0 - 0.3, x1 + 0.3, z1, z1 + 0.3), (x0 - 0.3, x0, z0, z1), (x1, x1 + 0.3, z0, z1)): b.k.tijolo(a, d - 0.02, e, c_, d + 0.035, g, 'PlasterWhite', sem='b')
        for z in (-6.0, -1.0): b.g.tijolo(x1 - 0.03, topo + 0.45, z - 0.12, x1 - 0.014, topo + 0.65, z + 0.12, 'LumeCyan')
        b.marca('luz', 'LumeCyan', (x0 + x1) / 2, topo + 1.5, -2.0, 0, 8.0, 1.5, 1.5)
    depois(c, piscina)


def terreo(o, s):
    q = s['saguao']
    balcao = q.poe('balcao_hotel', 2.4, 7.4, -90) if 'balcao_hotel' in acervo else q.poe('balcao_recepcao', 2.2, 7.6, -90)
    q.encosta('com_escaninho', 'l', 7.7, y=1.15)
    q.poe('cadeira_escritorio', 3.55, 8.4, -90)
    q.encosta('cofre_pequeno', 'l', 9.7)
    q.poe('com_tapete', -3.4, 7.0, 90, semente=0)
    q.poe('com_sofa', -4.9, 7.2, 90, semente=1)
    q.poe('mesa_centro', -3.4, 7.2, 90)
    for z in (6.4, 8.0): q.poe('poltrona_sala', -2.0, z, -90, semente=1)
    q.poe('com_carrinho_mala', 1.2, 3.2, 70)
    q.encosta('com_mural', 's', 1.8, y=1.0)
    q.encosta('relogio', 'o', 4.4)
    q.encosta('com_mala_aberta', 'o', -1.2)
    q.teto('com_lustre', -1.2, 6.2, cor='PlasterCream', alcance=12, forca=2.4)
    lustra(q, ((-1.0, 0.0),), alcance=9)
    q.saque(-3.4, 4.0, 'General')
    q.posto(-0.6, 2.4, 0, 'guarda')
    r = s['restaurante']
    for i, (x, z) in enumerate(((-4.2, -8.2), (-1.4, -10.4), (-1.2, -6.4), (1.9, -10.4))):
        mesa = r.poe('com_mesa_restaurante', x, z, semente=i % 2)
        volta(r, mesa, 'ed' if i % 2 else 'ft', 'com_cadeira', semente=1)
        posta(o, mesa, (('prato', 0.24, 0.05), ('prato', -0.24, -0.05)))
    r.encosta('comoda', 'n', 2.4)
    o.sobre(o.itens[-1], 'jarro', -0.3, 0)
    r.encosta('com_quadro', 'n', 2.4, y=1.7, semente=4)
    r.canto('planta_vaso', 'sl', 's')
    lustra(r, ((-3.4, -9.6), (1.4, -9.6), (-0.9, -5.4)), 'com_pendente')
    r.saque(0.4, -8.4, 'Kitchen')
    r.posto(-3.0, -5.0, 90, 'guarda')
    g = s['galeria']
    for x in (5.5, 7.6): g.encosta('com_quadro', 'n', x, y=1.6, semente=3)
    g.encosta('maquina_refri', 's', 6.6, semente=1)
    lustra(g, ((6.6, -1.0),))
    v = s['servico']
    v.encosta('armario_vestiario', 's', 6.4)
    v.encosta('com_engradado', 's', 5.3)
    lustra(v, ((6.6, -4.2),))
    e = s['elevador']
    e.encosta('extintor', 'l', 1.6, y=0.9)
    e.teto('luminaria_teto', 5.8, 2.2, 90, alcance=5, forca=1.2)
    b = s['bar']
    b.encosta('com_piano', 's', 11.6)
    b1, b2 = b.poe('com_balcao', 13.6, 5.2, -90, semente=1), b.poe('com_balcao', 13.6, 7.2, -90, semente=1)
    for z in (4.6, 5.5, 6.4, 7.3): b.poe('banqueta_alta', 12.85, z)
    posta(o, b1, (('garrafas', -0.5, 0.05), ('caneca', 0.4, 0.1)))
    posta(o, b2, (('com_registradora', 0.5, 0.0, 180), ('caneca', -0.3, 0.1)))
    for x, z, i in ((11.0, 1.6, 0), (14.4, 0.6, 1), (11.0, 8.4, 1)):
        mesa = b.poe('mesa_redonda', x, z)
        volta(b, mesa, 'fte' if i else 'fd', 'com_cadeira', semente=2)
        posta(o, mesa, (('caneca', 0.2, 0.1), ('garrafas', -0.15, -0.1)))
    b.encosta('com_quadro', 'o', 5.0, y=1.7, semente=3)
    b.encosta('com_quadro', 'o', 6.6, y=1.7, semente=0)
    lustra(b, ((11.0, 1.6), (14.0, 6.2), (11.0, 8.4)), 'com_pendente')
    b.saque(15.4, 3.4, 'Bar')
    b.posto(11.6, 4.4, -90, 'guarda')
    k = s['cozinha']
    k.encosta('fogao_industrial', 'n', 13.2)
    k.encosta('pia_inox', 's', 12.4)
    k.encosta('geladeira_cidade', 'o', -11.6)
    k.encosta('geladeira_cidade', 'o', -10.8)
    k.encosta('com_gondola', 'o', -8.6)
    k.poe('mesa_cozinha', 12.6, -7.8)
    k.poe('mesa_cozinha', 14.3, -7.8)
    k.encosta('panelas_parede', 'n', 13.2, y=1.75)
    k.caixa_saque('mercado', 's', 14.9)
    lustra(k, ((12.8, -9.6), (12.8, -5.4)), 'luminaria_teto')
    k.saque(11.2, -5.6, 'Kitchen')
    t = s['terraco']
    for i, (x, z) in enumerate(((-9.6, -10.6), (-13.4, -10.0), (-10.0, -6.6), (-14.0, -6.0), (-10.4, 1.4))):
        if i in (0, 3, 4):
            t.poe('com_guarda_sol', x - 1.0, z, semente=i % 3)
        mesa = t.poe('com_mesa_bar', x + 0.7, z, semente=i % 2)
        volta(t, mesa, 'ft', 'com_cadeira_bar', semente=i % 2)
    t.poe('canteiro', -15.6, 1.6, 90)
    t.poe('canteiro', -8.0, 3.2, 180)
    t.saque(-12.0, -2.6, 'Outdoor')
    t.posto(-12.6, -1.4, -90, 'guarda')


def quartos(o, c, s):
    for k in range(1, 5):
        i, cor = s['corredor%d' % k], k % 4
        lustra(i, ((3.0, -9.4), (3.0, -1.0), (3.0, 7.4)), alcance=7, forca=1.5)
        i.encosta('com_quadro', 'o', -9.0, y=1.55, semente=k)
        i.encosta('com_quadro', 'o', 7.6, y=1.55, semente=k + 1)
        i.encosta('extintor', 'l', -4.6, y=0.9)
        i.encosta('com_porta_elevador', 'l', 2.2)
        i.poe('tapete_corredor', 3.0, -9.6)
        i.poe('tapete_corredor', 3.0, 7.6)
        for lado in 'sn':
            q, n = s['quarto_%s%d' % (lado, k)], lado == 'n'
            z = (lambda v: v) if n else (lambda v: -2.0 - v)
            lustra(q, ((-2.3, z(3.4)), (-2.3, z(8.2))))
            cortinas(q, 'n' if n else 's', -2.6, cor) if k != 3 else None
            q.encosta('guarda_roupa', 'n' if n else 's', 0.5, semente=k) if k != 4 or not n else None
        for lado, x0, x1 in (('s', -6, -2.5), ('n', -2.15, 1.4)):
            q = s['banho_%s%d' % (lado, k)]
            q.encosta('com_pia', 'l', -1.0 if lado == 'n' else -1.5, semente=k)
            q.encosta('com_espelho', 'l', -1.0 if lado == 'n' else -1.5, y=1.25)
            if lado == 's': q.encosta('com_vaso', 'n', -4.3 if k < 4 else -3.2, semente=k)
            else: q.encosta('com_vaso', 'l', -2.0 if k < 4 else -0.2, semente=k)
            if k < 4: q.canto('com_box', 'nl' if lado == 's' else 'so', 'n' if lado == 's' else 's')
            else: q.encosta('com_banheira', 's' if lado == 'n' else 'n', -1.1 if lado == 'n' else -4.9)
            lustra(q, (((x0 + x1) / 2, -1.0),), alcance=5, forca=1.5)
    q = s['quarto_s1']
    for z in (-8.0, -10.3): q.encosta('cama_solteiro_cidade', 'l', z, semente=1)
    q.encosta('com_criado', 'l', -9.15, cor='TorchGlow', alcance=3.5, forca=0.7)
    q.encosta('com_quadro', 'l', -9.15, y=1.6, semente=0)
    q.poe('com_mala_aberta', -2.6, -9.2, 30)
    q.encosta('comoda_espelho', 'n', -0.9, semente=1)
    q.poe('poltrona_sala', -4.9, -11.2, 45)
    q.caixa_saque('roupas', 'n', -2.6)
    q = s['quarto_n1']
    cama(q, 'l', 7.0, semente=0)
    q.encosta('rack_tv', 's', -3.6, semente=0)
    q.poe('com_tapete', -2.4, 6.4, 90, semente=1)
    q.poe('poltrona_sala', -4.6, 6.0, 120, semente=0)
    mesa = q.poe('com_mesa_bar', -4.9, 9.4, semente=1)
    posta(o, mesa, (('garrafas', 0, 0),))
    q.saque(-1.6, 9.2, 'Bedroom')
    q = s['quarto_s2']
    cama(q, 'l', -9.0, semente=2, criados=(1, -1))
    q.poe('com_tapete', -2.4, -9.0, 90, semente=3)
    q.encosta('comoda_espelho', 'n', -1.4, semente=0)
    q.poe('poltrona_sala', -4.8, -11.0, 45, semente=2)
    mesa = q.poe('com_mesa_restaurante', -4.6, -8.0, semente=1)
    volta(q, mesa, 'd', 'com_cadeira', semente=2)
    q.saque(-2.0, -6.0, 'Clothing')
    q.posto(-3.0, -4.4, 0, 'guarda')
    q = s['quarto_n2']
    cama(q, 'l', 7.2, casal=False, semente=0)
    q.poe('com_tapete', -2.8, 7.0, 90, semente=0)
    q.poe('com_cadeira', -2.8, 7.2, -60, semente=3)
    q.encosta('com_estante_livros', 'l', 4.4)
    mesa = q.encosta('comoda', 's', -3.8)
    posta(o, mesa, (('com_radio', 0, 0),))
    q.poe('com_mala_aberta', -4.6, 5.8, 120, semente=1)
    q.caixa_saque('roupas', 's', -5.3)
    q = s['quarto_s3']
    cama(q, 'l', -10.0, casal=False, semente=1, quadro=False)
    mesa = q.poe('mesa_escritorio', -4.2, -9.4, 90)
    posta(o, mesa, (('maquina_escrever', 0.0, 0.05), ('folhas_soltas', -0.45, 0.0), ('luminaria_mesa', 0.5, -0.15)))
    q.poe('cadeira_simples', -3.35, -9.4, -90)
    q.encosta('com_estante_livros', 'l', -7.6, semente=1)
    q.encosta('com_estante_livros', 'n', -1.0)
    q.encosta('com_estante_livros', 'n', -2.3, semente=1)
    q.poe('folhas_soltas', -2.4, -8.2, 20, livre=True)
    q.poe('folhas_soltas', -2.0, -10.2, 70, livre=True)
    q.encosta('lixeira', 's', -4.9)
    q.saque(-1.4, -6.0, 'Office')
    q = s['quarto_n3']
    q.poe('cama_solteiro_cidade', -0.6, 8.0, -90, semente=2)
    q.poe('mesa_jantar', -3.0, 4.6, 20)
    posta(o, o.itens[-1], (('radio_mesa', 0, 0),))
    q.poe('com_cadeira', -3.2, 5.6, 200, semente=0)
    for x, z, g in ((-5.4, 8.6, 0), (-5.4, 7.8, 10), (-4.7, 9.6, 90)): q.poe('com_engradado', x, z, g)
    q.encosta('com_gondola', 's', -3.2, semente=1)
    q.poe('caixa_municao', -4.0, 8.4, 30)
    q.poe('luz_mesa_portatil', -1.2, 5.6)
    q.caixa_saque('vila', 'l', 5.0)
    q.posto(-1.8, 3.4, 180, 'guarda')
    q = s['quarto_s4']
    cama(q, 'l', -9.0, semente=1, criados=(1, -1))
    q.poe('com_tapete', -2.4, -9.0, 90, semente=0)
    q.poe('com_sofa', -4.9, -10.6, 90, semente=0)
    q.encosta('comoda_espelho', 'n', -1.2, semente=1)
    q.encosta('cofre_pequeno', 'l', -6.6)
    q.caixa_saque('castelo', 'n', -2.6)
    q.posto(-3.4, -6.4, 90, 'guarda')
    q = s['quarto_n4']
    q.poe('ventilador_pe', -5.4, 5.2, 130)
    q.poe('com_tapete', -3.0, 7.4, 0, semente=1)
    q.poe('com_sofa', -1.0, 7.6, -90, semente=2)
    q.poe('mesa_centro', -2.5, 7.6, 90)
    q.poe('poltrona_sala', -4.2, 9.2, 160, semente=2)
    q.encosta('rack_tv', 's', -3.8, semente=1)
    q.encosta('com_garrafeira', 'l', 4.6)
    q.encosta('com_estante_livros', 'l', 9.6)
    q.canto('planta_vaso', 'no', 'n')
    q.saque(-4.6, 5.8, 'Living')
    q = s['rouparia1']
    q.encosta('com_arara', 'n', 6.6, semente=1)
    q.encosta('estante_aco', 's', 5.4)
    q.encosta('estante_aco', 's', 6.7)
    q.poe('mesa_cozinha', 6.2, 1.2, 90)
    q.caixa_saque('roupas', 'l', -4.4)
    lustra(q, ((6.6, -3.4), (6.6, 1.0)))
    q = s['rouparia2']
    q.encosta('com_sofa', 'n', 6.6, semente=0)
    q.encosta('rack_tv', 's', 6.6, semente=1)
    q.poe('mesa_centro', 6.6, 1.2)
    q.poe('com_tapete', 6.6, 1.0, 0, semente=2)
    q.encosta('planta_vaso', 'l', -4.6)
    lustra(q, ((6.6, -3.4), (6.6, 1.0)))
    q.saque(6.6, -1.6, 'Living')
    q = s['rouparia3']
    for z in (-4.6, 1.6): q.encosta('armario_vestiario', 'l' if z < 0 else 'o', z)
    q.encosta('estante_aco', 's', 6.4)
    q.poe('com_carrinho_mala', 6.6, 0.4, 10, semente=1)
    q.encosta('com_costura', 'n', 6.8)
    lustra(q, ((6.6, -3.4), (6.6, 1.0)))
    q.saque(6.4, -2.2, 'Clothing')
    q = s['rouparia4']
    cozinha(q, 'n', 4.7, ('fogao_gas', 'pia_cozinha', 'armario_cozinha_baixo'), 1)
    q.encosta('geladeira_cidade', 's', 5.2, semente=1)
    q.encosta('com_gondola', 's', 6.7)
    q.poe('mesa_jantar', 6.6, -0.6)
    volta(q, o.itens[-1], 'ft', 'com_cadeira', semente=1)
    lustra(q, ((6.6, -3.4), (6.6, 0.6)))
    q.saque(6.6, -2.6, 'Kitchen')
    for k in range(6):
        for lado, z in (('a', 4.5), ('b', -6.5)): lustra(s['escada_%s%d' % (lado, k)], ((6.6, z),), alcance=7, forca=1.6)
    for k, z in ((1, -9.0), (2, 7.0), (3, -9.6), (4, 0.6)): s['sacada_mar%d' % k].poe('com_espreguicadeira', -7.3, z, 180 if z < 0 else 0, semente=k)


def cobertura(o, s):
    b = s['bar_alto']
    b1, b2 = b.poe('com_balcao', 6.6, -2.0, -90, semente=0), b.poe('com_balcao', 6.6, 0.0, -90, semente=0)
    for z in (-2.5, -1.5, -0.5, 0.5): b.poe('banqueta_alta', 5.85, z)
    posta(o, b1, (('garrafas', 0.3, 0), ('caneca', -0.4, 0.1)))
    posta(o, b2, (('com_radio', 0.5, 0, 0), ('vasilha', -0.3, 0)))
    b.encosta('com_garrafeira', 's', 7.0)
    b.encosta('com_freezer', 'n', 7.2, semente=0)
    b.encosta('com_boia', 'n', 5.0, y=1.4)
    b.poe('com_mesa_bar', 4.4, 1.0, semente=0)
    volta(b, o.itens[-1], 'ft', 'com_cadeira_bar', semente=0)
    lustra(b, ((3.6, -1.0), (6.6, -1.0)), 'com_pendente')
    b.saque(4.4, -4.2, 'Bar')
    b.posto(3.6, -2.6, -90, 'guarda')
    d = s['deque']
    c = s['cobertura']
    for i, x in enumerate((-5.6, -2.0, 2.8)): c.poe('com_espreguicadeira', x, 8.7, 180, semente=i)
    c.poe('com_guarda_sol', 0.8, 7.6, semente=0)
    c.posto(0.6, 9.6, 0, 'guarda')
    n = s['cobertura_f']
    n.poe('com_caixa_dagua', 1.0, -11.6, semente=0)
    n.poe('com_caixa_dagua', 3.0, -11.6, semente=0)
    n.poe('com_antena', -1.0, -11.7)
    s['cobertura_s'].poe('com_engradado', 0.4, -8.6, 20)
    s['cobertura_s'].saque(0.6, -7.4, 'General')
    q = s['solario']
    q.poe('varal_roupa', 13.0, -7.0, 0)
    q.poe('varal_roupa', 13.0, -4.8, 0, semente=1)
    q.poe('com_antena', 15.8, 9.4)
    for i, z in enumerate((3.0, 4.2)): q.poe('com_espreguicadeira', 13.4, z, 90, semente=i)
    q.poe('com_guarda_sol', 13.4, 6.4, semente=1)
    q.saque(11.4, 1.0, 'Outdoor')
    q.posto(12.4, -1.4, 90, 'guarda')


@predio
def hotel():
    o = Obra('hotel', 'ILHA/')
    c, s = estrutura(o)
    aberturas(c)
    pinta_portas(c, 'LabTeal', 'PlasterWhite', salas_servico=('cozinha', 'servico'))
    fachada(o, c, s)
    terreo(o, s)
    quartos(o, c, s)
    cobertura(o, s)
    o.vistas += [('praca', (-20, 2.4, 30), (0, 10, 0)), ('mar', (-34, 2.4, -14), (0, 10, 0)), ('piscina', (2.6, topo + 1.7, 9.6), (-4.5, topo + 0.8, -4)), ('telhado', (-14, 34, 20), (0, 18, 0)), ('entrada', (-1.2, 1.7, 21), (-1.2, 3.2, 8))]
    o.termina()
