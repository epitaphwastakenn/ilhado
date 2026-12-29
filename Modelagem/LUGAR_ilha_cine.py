from LUGAR_ilha_estrada_kit import *
from LUGAR_porto_cais import trelica

telaZ, telaBaixo, telaAlto, telaMeia = -26.4, 3.4, 12.6, 8.2
bolaN = lambda x, y, r, n=18, e=1.0: [(x + math.cos(math.tau * i / n) * r, y + math.sin(math.tau * i / n) * r * e) for i in range(n)]


def quadro(n, fundo, formas):
    def faz():
        b = bloco('filme_%02d' % n)
        w, h = telaMeia - 0.12, (telaAlto - telaBaixo) / 2 - 0.12
        with b.frame(0, (telaAlto + telaBaixo) / 2, telaZ + 0.46):
            b.g.quad((-w, -h, 0), (w, -h, 0), (w, h, 0), (-w, h, 0), fundo)
            for i, (pts, cor) in enumerate(formas):
                z = 0.004 * (i + 1)
                if isinstance(pts, str):
                    texto, x, y, alto = pts, *cor[1:]
                    escrita(b, texto, x, y, z, 0, alto, cor[0], 'g', w * 1.8)
                    continue
                area_ = sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1]))
                pts = pts if area_ > 0 else pts[::-1]
                b.g.pol([(max(-w, min(w, x)), max(-h, min(h, y)), z) for x, y in pts], cor)
    return faz


def palmeira(x, y, s, cor='PineDark'):
    f = [([(x - 0.12 * s, y), (x + 0.12 * s, y), (x + 0.34 * s, y + 2.2 * s), (x + 0.2 * s, y + 2.2 * s)], cor)]
    cx, cy = x + 0.28 * s, y + 2.2 * s
    for a in (-10, 25, 62, 118, 155, 190):
        c, q = math.cos(math.radians(a)), math.sin(math.radians(a))
        f.append(([(cx, cy), (cx + c * 0.6 * s - q * 0.13 * s, cy + q * 0.6 * s + 0.2 * s), (cx + c * 1.25 * s, cy + q * 1.1 * s - 0.24 * s), (cx + c * 0.55 * s + q * 0.1 * s, cy + q * 0.5 * s)], cor))
    return f


def disco(x, y, s, luz_='HotSpark'):
    return [(bolaN(x, y + 0.28 * s, 0.62 * s, 16, 0.8), 'VeilBlue'), (bolaN(x, y, 1.6 * s, 20, 0.28), 'SteelGrayLight'), (bolaN(x, y - 0.12 * s, 1.1 * s, 16, 0.2), 'SteelGrayDark')] + [(bolaN(x + u * s, y - 0.02 * s, 0.11 * s, 8), luz_) for u in (-1.1, -0.55, 0, 0.55, 1.1)]


def gente(x, y, s, cor, braco=0.0):
    return [([(x - 0.22 * s, y), (x - 0.04 * s, y), (x, y + 0.5 * s), (x + 0.04 * s, y), (x + 0.22 * s, y), (x + 0.2 * s, y + 1.15 * s), (x - 0.2 * s, y + 1.15 * s)], cor), (bolaN(x, y + 1.38 * s, 0.2 * s, 10), 'PlasterPeach'), ([(x + 0.16 * s, y + 1.1 * s), (x + 0.7 * s, y + (1.1 + braco) * s), (x + 0.66 * s, y + (0.95 + braco) * s), (x + 0.16 * s, y + 0.9 * s)], cor), ([(x - 0.16 * s, y + 1.1 * s), (x - 0.7 * s, y + (1.1 + braco) * s), (x - 0.66 * s, y + (0.95 + braco) * s), (x - 0.16 * s, y + 0.9 * s)], cor)]


def filme(o):
    mar_ = ([(-9, -5), (9, -5), (9, -1.8), (-9, -1.8)], 'AirlinerTeal')
    praia = ([(-9, -5), (9, -5), (9, -2.9), (3, -2.5), (-3, -3.1), (-9, -2.6)], 'DuneLight')
    ceu = 'LumeBlueDeep'
    conta = lambda t: [(bolaN(0, 0, 3.3, 28), 'StoneDust'), (bolaN(0, 0, 3.0, 28), 'EyeWhite'), ([(-9, -0.05), (9, -0.05), (9, 0.05), (-9, 0.05)], 'ClothBlack'), ([(-0.05, -5), (0.05, -5), (0.05, 5), (-0.05, 5)], 'ClothBlack'), (t, ('ClothBlack', 0, 0, 2.8))]
    lua = (bolaN(5.4, 2.6, 0.9, 20), 'PlasterCream')
    feixe = lambda x, y, m: ([(x - 0.7, y), (x + 0.7, y), (x + m, -3.0), (x - m, -3.0)], 'TorchGlow')
    cenas = [
        ('PlasterCream', conta('3')), ('PlasterCream', conta('2')), ('PlasterCream', conta('1')),
        ('DeepBlue', [(bolaN(0, 0.6, 3.4, 24, 0.75), 'LumeBlueDeep')] + disco(0, 2.4, 1.3) + [('DISCO VOADOR', ('HotSpark', 0, -0.4, 1.5)), ('ELES GOSTAM DE COCO', ('PlasterCream', 0, -2.4, 0.7))]),
        (ceu, [lua, mar_, praia] + palmeira(-5.2, -2.9, 1.7) + palmeira(4.4, -3.0, 1.3) + gente(-1.4, -3.2, 1.3, 'ClothRed') + gente(0.6, -3.3, 1.2, 'MechaYellow')),
        (ceu, [lua, mar_, praia] + palmeira(-5.2, -2.9, 1.7) + palmeira(4.4, -3.0, 1.3) + gente(-1.4, -3.2, 1.3, 'ClothRed', 0.5) + gente(0.6, -3.3, 1.2, 'MechaYellow', 0.5) + disco(3.4, 2.4, 0.9)),
        (ceu, [mar_, praia, feixe(4.8, 2.0, 2.2)] + palmeira(-5.2, -2.9, 1.7) + palmeira(4.4, -2.2, 1.3) + disco(4.8, 2.4, 1.7) + gente(-3.0, -3.2, 1.3, 'ClothRed', 0.6)),
        ('ClothBlack', [(bolaN(0, -0.3, 2.9, 22, 1.15), 'LightBladeGreen'), (bolaN(-1.15, 0.2, 0.85, 14, 1.4), 'ClothBlack'), (bolaN(1.15, 0.2, 0.85, 14, 1.4), 'ClothBlack'), (bolaN(-0.95, 0.6, 0.22, 8), 'EyeWhite'), (bolaN(1.35, 0.6, 0.22, 8), 'EyeWhite'), ([(-0.8, -2.1), (0.8, -2.1), (0.5, -2.4), (-0.5, -2.4)], 'PineDark')]),
        ('ClothBlack', [(bolaN(0, -0.3, 2.9, 22, 1.15), 'LightBladeGreen'), (bolaN(-1.15, 0.2, 0.85, 14, 1.4), 'ClothBlack'), (bolaN(1.15, 0.2, 0.85, 14, 1.4), 'ClothBlack'), (bolaN(0, -2.3, 0.8, 12, 0.9), 'PineDark'), (bolaN(3.4, -2.6, 1.0, 14), 'WoodDark'), ('COCO?', ('HotSpark', 0, 3.6, 1.2))]),
        (ceu, [lua, mar_, praia, feixe(0, 1.6, 1.8), (bolaN(-0.4, -0.6, 0.35, 10), 'WoodDark'), (bolaN(0.5, 0.2, 0.3, 10), 'WoodDark')] + disco(0, 2.2, 1.9) + gente(-4.6, -3.2, 1.3, 'ClothRed', 0.7) + gente(4.6, -3.2, 1.2, 'MechaYellow', 0.7)),
        (ceu, [lua, mar_, praia] + disco(-5.0, 3.0, 0.45) + palmeira(4.4, -3.0, 1.3) + gente(-1.0, -3.2, 1.3, 'ClothRed', 0.4) + gente(0.9, -3.3, 1.2, 'MechaYellow', 0.4)),
        ('DeepBlue', [('FIM', ('PlasterCream', 0, 0.2, 2.6)), ('COMPRE PIPOCA NA LANCHONETE', ('HotSpark', 0, -2.9, 0.6))])]
    for i, (fundo, formas) in enumerate(cenas): o.depois.append(quadro(i, fundo, formas))


def tela(o):
    c = o.corpo('tela', 0, telaZ, fora='chapa', te=0.2, alto=True, moderno=True)
    h = dict(ceu=True, piso='grade', laje=0.22)
    p1 = c.sala('plataforma', -8.6, 8.6, -4.15, -0.12, 4.0, **h)
    p2 = c.sala('esconderijo', -8.6, 8.6, -4.15, -0.12, 8.0, **h)
    p3 = c.sala('passarela', -8.6, 8.6, -4.15, -0.12, 12.0, **h)
    c.solido(-telaMeia - 0.25, telaMeia + 0.25, 0.0, 0.36, telaBaixo - 0.25, telaAlto + 0.25, 'PlasterWhite')
    for x in (-8.3, -4.2, 0.0, 4.2, 8.3):
        for z in (-0.32, -3.95): c.solido(x - 0.14, x + 0.14, z - 0.14, z + 0.14, -0.8, 3.78, 'SteelGrayDark')
        for y0, y1 in ((4.0, 7.78), (8.0, 11.78)): c.solido(x - 0.1, x + 0.1, -0.34, 0.02, y0, y1, 'SteelGrayDark')
    c.escada('fora', 'plataforma', -14.9, -1.7, 'l', 1.7, material='ferro', guarda='amarelo', solta=True)
    c.escada('plataforma', 'esconderijo', -7.2, -2.68, 'l', 1.5, material='ferro', guarda='amarelo', solta=True)
    c.escada('esconderijo', 'passarela', 7.0, -2.68, 'o', 1.5, material='ferro', guarda='amarelo', solta=True)
    for y, falta in ((4.0, 1), (8.0, 0), (12.0, 0)):
        c.guardas.append(('ferro', [[(-8.5, y, -0.25), (-8.5, y, -0.75)] if falta else [(-8.5, y, -0.25), (-8.5, y, -4.05)]]))
        c.guardas.append(('ferro', [[(-8.5, y, -2.65), (-8.5, y, -4.05), (8.5, y, -4.05), (8.5, y, -0.25)] if falta else [(-8.5, y, -4.05), (8.5, y, -4.05), (8.5, y, -0.25)]]))

    def faz():
        with c.quadro():
            b, k = c.b, c.b.k
            w, y0, y1 = telaMeia, telaBaixo, telaAlto
            n, m = 8, 5
            for i in range(n):
                for j in range(m):
                    a, d, e, f = -w + 2 * w * i / n + 0.012, -w + 2 * w * (i + 1) / n - 0.012, y0 + (y1 - y0) * j / m + 0.012, y0 + (y1 - y0) * (j + 1) / m - 0.012
                    k.quad((a, e, 0.375), (d, e, 0.375), (d, f, 0.375), (a, f, 0.375), 'White' if (i * 3 + j * 5) % 11 else 'PlasterWhite')
            for x0, x1, e, f in ((-w - 0.45, w + 0.45, y1, y1 + 0.45), (-w - 0.45, w + 0.45, y0 - 0.45, y0), (-w - 0.45, -w, y0, y1), (w, w + 0.45, y0, y1)): k.tijolo(x0, e, -0.02, x1, f, 0.5, 'ClothNavy')
            for i in range(26):
                x = -w - 0.2 + (2 * w + 0.4) * i / 25
                for y in (y1 + 0.22, y0 - 0.22): b.g.blob((x, y, 0.53), 0.07, 'HotSpark' if i % 2 else 'PlasterCream')
            for z in (-3.97,):
                for x0, x1 in ((-8.3, -4.2), (0.0, 4.2)):
                    b.d.viga((x0, 0, z), (x1, 3.7, z), 0.08, 0.08, 'SteelGrayDark', 0)
                    b.d.viga((x1, 0, z), (x0, 3.7, z), 0.08, 0.08, 'SteelGrayDark', 0)
            for x in (-8.3, 8.3): b.d.viga((x, 0, -3.95), (x, 3.7, -0.3), 0.08, 0.08, 'SteelGrayDark', 0)
            for s in (-1, 1):
                b.k.tijolo(s * 5.2 - 0.9, 0.0, 0.1, s * 5.2 + 0.9, 2.2, 0.75, 'ClothBlack')
                for x, y in ((-0.42, 0.6), (0.42, 0.6), (-0.42, 1.55), (0.42, 1.55)):
                    b.d.rings([[(s * 5.2 + x + math.cos(math.tau * i / 14) * r, y + math.sin(math.tau * i / 14) * r, z) for i in range(14)] for r, z in ((0.36, 0.76), (0.34, 0.78), (0.12, 0.765))], lambda i, q: 'SteelGrayDark' if i else 'SteelGrayLight', (False, True))
                b.solido(s * 5.2 - 0.9, 0, 0.1, s * 5.2 + 0.9, 2.2, 0.75)
    o.depois.append(faz)
    def cunhas():
        with c.quadro():
            for x0, y, z, w, s in ((-14.9, 0.0, -1.7, 1.7, 1), (-7.2, 4.0, -2.68, 1.5, 1), (7.0, 8.0, -2.68, 1.5, -1)):
                pts = [(x0 + s * 0.3, y), (x0 + s * 3.75, y), (x0 + s * 3.75, y + 2.02), (x0 + s * 0.45, y + 0.02)]
                anel = [[(u, v, z + d * (w / 2 - 0.08)) for u, v in pts] for d in (-1, 1)]
                c.b.k.rings(anel, 'MetalPlate', (True, True))
                c.b.casco(anel[0] + anel[1])
    o.depois.append(cunhas)
    p2.poe('cama_palha', -6.25, -0.66, 90)
    o.excecao('CAMA', -6.25, 8.2, -27.06, 1.5, 'colchão de palha improvisado no canto do esconderijo: deita-se pelo pé')
    p2.poe('caixote', -3.5, -0.6)
    p2.poe('com_engradado', -2.2, -0.5, 0, semente=1)
    p2.poe('lampiao', -2.9, -0.5, livre='lampião no chão, ao lado do caixote')
    p2.luz(-6.4, 1.2, -1.4, 'TorchGlow', 7, 1.2)
    p1.luz(-6, 2.4, -2.0, 'TorchGlow', 8, 1.2)
    p1.luz(5, 2.4, -2.0, 'TorchGlow', 8, 1.2)
    p3.luz(6, 2.2, -2.0, 'TorchGlow', 7, 1.0)
    o.caixa(p3, 'policia', 7.6, -1.6, -90)
    p2.saque(-0.2, -1.0, 'Camp')
    p1.saque(5.4, -1.5, 'General')
    p3.saque(-5.2, -1.6, 'Hunting')
    p3.posto(2.4, -1.4, 0, 'guarda', 8)
    return c


def lanchonete(o):
    x, z = 0.0, 8.6
    faixas = [(0.95, 'barra_verde'), (1.15, 'est_petroleo'), (3.45, 'est_cal'), (4.1, 'est_petroleo'), (None, 'est_laranja')]
    t = o.torre('lanchonete', x, z, fora=faixas, te=0.35, n=16)
    s = t.disco('salao', 6.3, 0.2, 3.3, piso='ladrilho', parede='m_diner', teto='PlasterWhite')
    cab = t.disco('cabine', 4.0, 4.0, 3.0, piso='vinil', parede='m_laranja', teto='PlasterWhite', cobre=0.25)
    deck = t.disco('deque', 6.65, 3.97, ceu=True, r0=4.37, piso='concreto', laje=0.45)
    t.solido(112, 418, 6.3, 7.5, 3.45, 3.7, 'Red', fora=True)
    t.solido(112, 418, 6.3, 7.3, 3.3, 3.45, 'PlasterWhite', fora=True)
    t.solido(0, 360, 4.0, 5.1, 7.0, 7.2, 'Red', fora=True)
    t.porta('salao', 'fora', 0, w=1.9, h=2.6, folha='Red')
    t.porta('salao', 'fora', 180, w=1.9, h=2.6, folha='Red')
    for i in range(16):
        a = 22.5 * i
        if a in (0, 180): continue
        if a in (67.5, 90, 112.5): t.janela('salao', a, w=1.5, h=0.75, y=2.3, tipo='janela_reta') if a == 112.5 else None
        else: t.janela('salao', a, w=2.0, h=1.75, y=1.05, tipo='janela_reta')
    t.porta('cabine', 'deque', 45, w=1.2, h=2.45, folha='Red')
    t.janela('cabine', 180, w=1.2, h=0.8, y=1.0, tipo='vazia')
    for a in (157.5, 202.5): t.janela('cabine', a, w=0.9, h=0.7, y=1.15, tipo='janela_reta')
    for a in (270, 315, 0, 90): t.janela('cabine', a, w=1.2, h=1.4, y=1.0, tipo='janela_reta')
    pts = [(math.sin(math.radians(a)) * 6.5, 4.0, math.cos(math.radians(a)) * 6.5) for a in range(82, 423, 20) if a <= 422]
    t.guardas.append(('ferro', [pts]))
    e = o.corpo('escada_deque', x, z, 72, fora='est_cal', te=0.2, moderno=True)
    pat = e.sala('patamar', -0.95, 0.95, 6.35, 8.4, 3.94, ceu=True, piso='concreto', laje=0.4)
    e.solido(-0.95, 0.95, 7.75, 8.4, -0.6, 3.6, 'PlasterWhite')
    e.escada('fora', 'patamar', 6.95, 7.5, 'o', 1.7, material='concreto', guarda='ferro')
    e.guardas.append(('ferro', [[(0.85, 4.0, 8.3), (-0.85, 4.0, 8.3), (-0.85, 4.0, 6.75)]]))

    def coroa():
        b = t.b
        with b.frame(x, 0, z):
            aro = lambda r, y, n=32: [(math.sin(math.tau * i / n) * r, y, math.cos(math.tau * i / n) * r) for i in range(n)]
            for r, y, cor in ((7.56, 3.62, 'LightBladeRed'), (7.38, 3.36, 'LumeCyan')): b.g.path([(math.sin(math.radians(a)) * r, y, math.cos(math.radians(a)) * r) for a in np.linspace(113, 417, 34)], 0.045, 6, cor, (True, True), False)
            b.g.path(aro(5.16, 7.1) + aro(5.16, 7.1)[:1], 0.045, 6, 'LightBladeRed', (False, False), False)
            b.k.rings([circulo(r, 16, 11.25, y, False) for r, y in ((4.9, 7.2), (4.9, 7.32), (3.0, 7.9), (0.6, 8.25), (0.6, 8.6))], lambda i, q: 'AirlinerTeal' if q % 2 else 'PlasterCream', (True, True))
            b.casco(circulo(4.9, 16, 11.25, 7.2, False) + circulo(0.6, 16, 11.25, 8.6, False))
            b.k.tube((0, 8.5, 0), (0, 12.6, 0), 0.11, 0.07, 8, 'SteelGrayDark', (True, True))
        g = bloco('estrela')
        with g.frame(x, 11.0, z):
            for lado in (0, 180):
                with g.frame(0, 0, 0, lado):
                    estrela = [(math.sin(math.radians(36 * i)) * (1.75 if i % 2 == 0 else 0.78), math.cos(math.radians(36 * i)) * (1.75 if i % 2 == 0 else 0.78)) for i in range(10)]
                    for i in range(10):
                        a, c = estrela[i], estrela[(i + 1) % 10]
                        g.k.tri((0, 0, 0.3), (c[0], c[1], 0.06), (a[0], a[1], 0.06), 'Red' if i % 2 else 'HullRed')
                        g.g.path([(a[0], a[1], 0.08), (c[0], c[1], 0.08)], 0.04, 5, 'HotSpark', (True, True), False)
            g.marca('gira', 'estrela', 0, 0, 0, 0, 26.0)
        spot('luz', x, 10.6, z + 2.4, 0, (14, 1.8, 1.5), 'TorchGlow')
        for a in (45, 135, 225, 315): spot('luz', x + dir_(a, 8.6)[0], 2.6, z + dir_(a, 8.6)[1], 0, (9, 1.5, 1.5), 'TorchGlow')
    o.depois.append(coroa)
    b1 = [s.poe('com_balcao', *dir_(a, 2.32), a, semente=1) for a in (0, 180, 270)]
    s.poe('prateleira_fundo', 0.35, 0.0, -90)
    for dz, i in ((-0.5, 1), (0.5, 3)): o.item(None, 'est_cartaz_filme', 0.535, 0.75, dz, 90, corpo=t, livre='cartaz pregado nas costas da prateleira', semente=i)
    for a in (-22, 0, 22): s.poe(leve('banqueta_bar', 0.55), *dir_(a, 3.12), 0, semente=0)
    for a in (158, 180, 202): s.poe(leve('banqueta_bar', 0.55), *dir_(a, 3.12), 0, semente=0)
    for a in (270 - 20, 270 + 20): s.poe(leve('banqueta_bar', 0.55), *dir_(a, 3.12), 0, semente=0)
    o.sobre(b1[0], 'est_estufa', 0.15, 0.0, 0)
    o.sobre(b1[1], 'com_registradora', -0.5, 0.0, 180)
    posta(o, b1[2], (('garrafas', 0.4, 0.0), ('caneca', -0.4, 0.1)))
    for a in (220, 294, 328): 
        m = s.poe(leve('com_mesa_restaurante', 0.55), *dir_(a, 4.9), a, semente=0)
        if m: volta(s, m, 'ed', leve('com_cadeira_bar', 0.6), semente=0)
    s.encosta('com_jukebox', 247.5)
    s.encosta('maquina_refri', 90, semente=0)
    s.encosta(leve('com_vitrine', 0.55), 112.5)
    s.encosta('est_pipoqueira', 67.5)
    s.encosta(leve('com_freezer', 0.6), 135, semente=1)
    for a in (45, 135, 225, 315): s.teto('com_globo', *dir_(a, 4.2), cor='TorchGlow', alcance=8, forca=1.8)
    o.caixa(s, 'mercado', *dir_(155, 5.1), 335)
    s.saque(*dir_(40, 4.4), 'Kitchen')
    s.saque(*dir_(205, 4.2), 'Bar')
    s.posto(*dir_(20, 4.4), 0, 'guarda')
    cab.poe('est_projetor', 0, -2.35, 180)
    cab.poe('est_projetor', -1.75, -1.9, 180)
    cab.encosta(leve('est_rolos_filme', 0.45), 247.5)
    cab.encosta(leve('est_rolos_filme', 0.45), 292.5)
    cab.poe('cadeira_escritorio', -0.4, 0.4, 150)
    cab.encosta('est_cartaz_filme', 337.5, y=1.0, semente=4)
    cab.encosta('est_cartaz_filme', 22.5, y=1.0, semente=0)
    cab.encosta('est_cartaz_filme', 112.5, y=1.0, semente=2)
    cab.teto('com_globo', 0.6, 0.8, cor='TorchGlow', alcance=7.5, forca=1.6)
    o.caixa(cab, 'policia', *dir_(90, 3.35), 270)
    cab.saque(1.2, -1.6, 'Office')
    deck.saque(*dir_(200, 5.4), 'General')
    deck.poe(leve('com_cadeira_bar', 0.6), *dir_(150, 5.6), 160, semente=1)
    deck.poe(leve('com_cadeira_bar', 0.6), *dir_(165, 5.6), 170, semente=1)
    return t


def apoio(o):
    c = o.corpo('apoio', -24.0, 9.0, 60, fora=[(0.9, 'est_petroleo'), (None, 'porto_creme')], te=0.4, moderno=True, cor_soco='ConcreteDark')
    esc = c.sala('escritorio', -4.6, 0.6, -2.6, 2.6, 0.2, 3.2, piso='taco', parede='m_madeira', teto='PlasterWhite')
    wc = c.sala('banheiro', 1.0, 4.6, -2.6, 2.6, 0.2, 3.2, piso='branco', parede='m_banho', teto='PlasterWhite')
    c.porta('escritorio', 'fora', 'n', -0.8, 1.3, 2.5)
    c.porta('banheiro', 'fora', 'n', 1.9, 1.25, 2.5)
    c.janela('escritorio', 'n', -3.0, 1.8, 1.4)
    c.janela('escritorio', 's', -2.0, 1.8, 1.4)
    c.janela('banheiro', 's', 2.8, 1.4, 0.7, 1.9)
    c.telhado(-4.6, 4.6, -2.6, 2.6, 3.9, 1.5, 'x', 'telha_barro', 0.6)
    pinta_portas(c, 'JumpOrange', 'PlasterWhite')
    letreiro(c, 'GERÊNCIA E TOALETE', 0.5, 3.15, 3.02, 0, 3.6, 0.42, 'AirlinerTeal', 'PlasterCream', moldura='PlasterWhite', luz=False)
    m = esc.poe('mesa_escritorio', -2.6, -0.5, 0, semente=0)
    esc.poe('cadeira_escritorio', -2.6, 0.45, 180)
    posta(o, m, (('telefone', -0.45, 0.0), ('folhas_soltas', 0.05, 0.05), ('luminaria_mesa', 0.55, -0.1)))
    esc.encosta('cofre_pequeno', 's', -4.1)
    esc.encosta('civ_estante', 'o', 0.6)
    esc.encosta('est_cartaz_filme', 'l', 1.6, y=1.15, semente=1)
    esc.encosta('est_cartaz_filme', 'l', 0.2, y=1.15, semente=2)
    esc.encosta('sofa_sala', 'l', 0.45)
    lustra(esc, ((-2.0, 0),))
    wc.encosta('com_vaso', 'l', -1.8, semente=0)
    wc.encosta('com_vaso', 'l', -0.6, semente=0)
    wc.encosta('com_pia', 'o', -1.7, semente=0)
    wc.encosta('com_pia', 'o', -0.7, semente=0)
    wc.encosta('com_espelho', 'o', -1.7, y=1.25)
    wc.encosta('com_espelho', 'o', -0.7, y=1.25)
    lustra(wc, ((2.8, 0),), alcance=6, forca=1.5)
    esc.caixa_saque('mercado', 's', -0.7)
    esc.saque(-1.2, 1.4, 'Office')
    wc.saque(2.8, 1.6, 'Bathroom')
    o.item(None, 'com_arandela', -1.9, 2.0, 3.02, 0, corpo=c, livre='arandela presa na fachada')
    o.luzes.append((c, -1.9, 2.5, 3.9, 'TorchGlow', 8.0, 1.3))
    return c


def bilheteria(o):
    c = o.corpo('bilheteria', 0, 23.6, fora=[(1.0, 'est_vermelho'), (None, 'est_cal')], te=0.25, moderno=True, cor_soco='ConcreteDark')
    s = c.sala('guiche', -1.4, 1.4, -1.5, 1.5, 0.2, 2.8, piso='vinil', parede='m_laranja', teto='PlasterWhite', cobre=0.3)
    c.porta('guiche', 'fora', 's', 0, 1.25, 2.45)
    for l in 'lo': c.janela('guiche', l, 0.2, 1.6, 1.1, 1.05, 'janela_reta')
    c.janela('guiche', 'n', 0, 1.6, 1.1, 1.05, 'janela_reta')
    c.solido(-2.6, 2.6, -2.5, 2.5, 3.3, 3.55, 'Red', fora=True)
    pinta_portas(c, 'Red')
    s.encosta('mesa_pequena', 'n', -0.8)
    s.poe(leve('banqueta_bar', 0.55), 0.5, 0.2)
    s.teto('com_globo', 0, 0, cor='TorchGlow', alcance=6, forca=1.5)
    s.saque(0.6, -0.8, 'Office')
    letreiro(c, 'INGRESSOS', 0, 3.95, 1.9, 0, 3.4, 0.62, 'ClothNavy', 'HotSpark', aceso=True, moldura='PlasterCream', luz=False)

    def cancela():
        b = bloco('cancela')
        for s_ in (-1, 1):
            with b.frame(s_ * 2.1, 0, 24.4):
                b.k.tijolo(-0.2, 0, -0.2, 0.2, 1.05, 0.2, 'MechaYellow')
                b.solido(-0.2, 0, -0.2, 0.2, 1.05, 0.2)
                p = [Vector((0, 0.95, 0.24)), Vector((s_ * 1.2, 3.9, 0.24))]
                for i in range(6): b.k.viga(p[0].lerp(p[1], i / 6), p[0].lerp(p[1], (i + 1) / 6), 0.1, 0.05, 'Red' if i % 2 else 'White', 0)
    o.depois.append(cancela)


def marquise(o):
    def faz():
        b = bloco('marquise')
        with b.frame(0, 0, 30.2):
            for s in (-1, 1):
                x = s * 6.6
                b.k.tijolo(x - 0.55, -0.6, -0.55, x + 0.55, 7.6, 0.55, 'AirlinerTeal')
                b.k.tijolo(x - 0.65, -0.7, -0.65, x + 0.65, 0.9, 0.65, 'CastleStoneDark')
                for q in range(3): b.k.tijolo(x - 0.62, 5.16 + q * 0.72, -0.62, x + 0.62, 5.42 + q * 0.72, 0.62, 'PlasterCream')
                b.k.tijolo(x - 0.16, 7.6, -0.16, x + 0.16, 10.2 - 0.6 * (s > 0), 0.16, 'JumpOrange')
                b.solido(x - 0.65, -0.6, -0.65, x + 0.65, 7.6, 0.65)
            b.k.tijolo(-6.05, 4.7, -0.4, 6.05, 6.7, 0.4, 'PlasterCream', sem='bc')
            for y0, y1 in ((4.45, 4.7), (6.7, 6.95)): b.k.tijolo(-6.05, y0, -0.5, 6.05, y1, 0.5, 'Red')
            b.solido(-6.05, 4.45, -0.5, 6.05, 6.95, 0.5)
            for lado in (0, 180):
                with b.frame(0, 0, 0, lado):
                    for y in (5.05, 5.7, 6.35): b.d.tijolo(-5.9, y - 0.31, 0.4, 5.9, y - 0.285, 0.43, 'SteelGrayDark')
                    linhas = ('HOJE  DISCO VOADOR', 'SÁBADO  AMOR NA ILHA', 'PIPOCA GRÁTIS NA QUARTA') if lado == 0 else ('OBRIGADO PELA VISITA', 'DEVOLVA O ALTO-FALANTE', 'BOA VIAGEM')
                    for i, l in enumerate(linhas): escrita(b, l, 0, 6.33 - i * 0.64, 0.44, 0, 0.42, 'ClothBlack' if i else 'Red', 'd', 11.0)
                    escrita(b, 'CINE COQUEIRO', 0, 7.84, 0.095, 0, 1.25, 'LightBladeRed', 'g', placa=(12.0, 1.7))
                    for i in range(15):
                        for y in (4.57, 6.83): b.g.blob((-5.74 + 0.82 * i, y, 0.52), 0.06, 'HotSpark')
            b.k.tijolo(-6.05, 6.95, -0.08, 6.05, 8.72, 0.08, 'ClothNavy', sem='b')
            b.k.tijolo(-6.05, 8.72, -0.14, 6.05, 8.84, 0.14, 'Red')
        for x in (-3, 3):
            for z in (28.2, 32.4): spot('luz', x, 4.6, z, 0, (11, 1.7, 1.5), 'TorchGlow')
    o.depois.append(faz)


@lugar
def drive_in():
    o = Obra('drive_in', 'ILHA/', 'Cine Drive-in')
    sitio(o, 'nivelado', 32, 14)
    filme(o)
    tela(o)
    lanchonete(o)
    casa_ = apoio(o)
    bilheteria(o)
    marquise(o)
    chao = Chao(o, raio=2.4)
    chao.rua([(0, 33), (0, 28)], 7, 'asfalto')
    chao.portao(0, 33, 0, 7)
    chao.praca([(-3.5, 31.5), (3.5, 31.5), (5.8, 27.5), (5.8, 18), (-5.8, 18), (-5.8, 27.5)], 'asfalto', nome='entrada')
    chao.praca((-19, 19, -18.5, 20.0), 'asfalto', nome='patio')
    chao.praca((-7.9, 7.9, 1.2, 16.4), 'cimento', raio=2.0, nome='lanchonete')
    chao.praca((-2.7, 2.7, 21.0, 26.4), 'cimento', raio=1.2, nome='ilha da bilheteria')
    chao.praca((-9.4, 8.8, -25.4, -18.0), 'areia', raio=2.0, nome='parquinho')
    for s in (-1, 1):
        for z in (17.4, 19.6, 27.4): chao.risca([(s * 4.2, z), (s * 4.2, z + 1.4)], 0.24, 'White')
    for sala_ in ('escritorio', 'banheiro'): chao.liga(casa_, sala_, 'n')
    carros = {(-14.0, 0): 0, (-7.0, 0): 1, (3.5, 0): 2, (10.5, 0): 5, (-10.5, 1): 3, (0.0, 1): 4, (7.0, 1): 6, (14.0, 1): 1, (-3.5, 2): 7, (10.5, 2): 0}
    for f, z in enumerate((-15.2, -8.6, -2.0)):
        for i in range(10):
            x = -15.75 + i * 3.5
            chao.risca([(x, z - 2.5), (x, z + 2.3)], 0.1, 'White')
            if i % 2 == 0 or f == 1: o.poe('est_falante', x, z - 0.4, 0)
    for (x, f), v in carros.items(): o.poe('est_carro', x, (-15.2, -8.6, -2.0)[f] - 0.1, 180 + (x * 7 % 5 - 2), semente=v)
    veiculo(o, 'carro', -14.0, -2.0, 180)
    veiculo(o, 'carro', 3.5, -2.1, 178)
    o.poe('est_gangorra', -3.6, -21.6, 20)
    o.poe('est_balanco', 5.6, -22.2, 0)
    o.poe('est_escorregador', 0.6, -21.8, 90)
    o.poe('est_gira_gira', -6.6, -22.0, 0)
    o.poe('banco_cidade', -10.6, -21.5, 90)
    o.poe('banco_cidade', 9.4, -21.8, -90, semente=1)
    tapume(o, [(-20.4, -19.5), (-24.5, -10), (-26.2, 0)], 'tapume_o')
    tapume(o, [(20.4, -19.5), (25.0, -10), (26.6, 2), (24.8, 13), (20.4, 21.2)], 'tapume_l')
    tapume(o, [(-20.2, 21.4), (-14.0, 26.6), (-7.9, 29.6)], 'tapume_n')
    tapume(o, [(14.0, 26.6), (7.9, 29.6)], 'tapume_n')
    for a, q in (((-6.6, 7.0, 30.2), (-3.2, 7.14, 12.4)), ((6.6, 7.0, 30.2), (3.2, 7.14, 12.4)), ((-7.13, 6.4, 29.9), (-18.5, 5.2, 18.6)), ((7.13, 6.4, 29.9), (18.5, 5.2, 18.6))): lampadinhas(o, a, q, 13, 1.2, ('HotSpark', 'ClothOrange', 'PlasterCream', 'LumeCyan'), 2, 'TorchGlow', 9, 1.2)
    for x, z in ((-18.5, 18.6), (18.5, 18.6), (-19.6, -4.0), (19.6, -4.0)): o.poe('p_poste_rua', x, z, 90 if x < 0 else -90, semente=0)
    for x, z in ((-8.6, 14.6), (8.6, 14.6)): o.poe('p_mesa_guarda_sol', x, z, 0, semente=int(x > 0))
    for x, z, g in ((-10.3, 14.6, 90), (-6.9, 14.6, -90), (6.9, 14.6, 90), (10.3, 14.6, -90)): o.poe('p_cadeira_plastico', x, z, g)
    o.poe('lixeira_rua', 6.9, 2.4)
    o.poe('lixeira_rua', -6.9, 2.4, semente=1)
    o.poe('orelhao', 12.4, 18.8, 180)
    for x, z, i in ((-15.0, 23.0, 0), (12.6, 23.6, 1), (-26.8, -16.0, 2), (26.6, -14.0, 3), (-28.6, 18.0, 1)): o.poe('p_coqueiro', x, z, i * 77, semente=i)
    o.ponto(None, 'cinema', 'lente', 0, 5.35, 8.6 - 4.4, 180, 1.5)
    o.ponto(None, 'cinema', 'tela', 0, (telaAlto + telaBaixo) / 2, telaZ + 0.5, 0, telaMeia * 2, telaAlto - telaBaixo)
    for x in (-5.5, 0, 5.5): o.ponto(None, 'luz', 'Frost', x, 6.4, telaZ + 4.0, 0, 15, 1.7, 1.5)
    o.posto(-9.5, -5.2, 160, 'guarda')
    o.posto(8.8, -11.8, 190, 'guarda')
    o.posto(-3.0, 19.0, 0, 'guarda')
    for x, z, tag in ((-12.2, -14.6, 'Garage'), (12.2, -8.4, 'Garage'), (4.0, -18.2, 'Outdoor'), (15.6, 12.4, 'Outdoor')): o.ponto(None, 'saque', tag, x, 0.06, z, 0, 0.6, 0)
    mato(o, [(-22.4, -14.2), (22.8, -13.0), (24.6, 6.4), (-9.4, 23.4), (9.4, 24.6), (-12.0, -25.0), (12.6, -25.4), (-28.4, 2.0)])
    flores(o, [(-7.8, 31.6), (7.8, 31.6), (-7.6, 28.0), (7.6, 28.0)])
    o.vistas += [('chegada', (5, 1.8, 43), (0, 5.4, 10), 20), ('plateia', (4.5, 1.75, 0.6), (-1, 7.2, -26), 15), ('longe', (48, 7, 42), (0, 5, -6), 30), ('atras', (-20, 3.0, -42), (0, 6.5, -26), 20), ('alto_tela', (-3.0, 13.7, -28.2), (3, 6, 8), 15), ('parquinho', (-11, 1.8, -17.6), (2, 1.0, -23), 15), ('deque', (-4.9, 5.6, 9.6), (3, 6, -24), 15)]
    o.saque_nas_salas({'lanchonete/salao': ('Bar', 6)})
    o.termina()


roda_lugares()
