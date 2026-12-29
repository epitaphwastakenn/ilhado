from LUGAR_ilha_campo_kit import *

andares = (0.2, 5.0, 9.8, 14.6, 19.4)


def torre(o):
    c = o.corpo('torre', 0, -3, 0, fora='tabua_clara', te=0.3, alto=True, moderno=True, madeira=True)
    m = 2.9
    c.sala('pe', -m, m, -m - 0.6, m + 0.6, andares[0], ceu=True, piso='tabuao', fundo=0.8)
    for i, y in enumerate(andares[1:-1]): c.sala('andar%d' % (i + 1), -m, m, -m - 0.6, m + 0.6, y, ceu=True, piso='tabuao', laje=0.24)
    y = andares[-1]
    cab = c.sala('cabana', -4.3, 4.3, -4.3, 4.3, y, 2.9, piso='tabuao', parede='tabua_verde', teto='PlankLight', cobre=0.3, laje=0.36)
    for nome, q in (('var_n', (-6.3, 6.3, 4.6, 6.3)), ('var_s', (-6.3, 6.3, -6.3, -4.6)), ('var_l', (4.6, 6.3, -4.6, 4.6)), ('var_o', (-6.3, -4.6, -4.6, 4.6))): c.sala(nome, *q, y, ceu=True, piso='tabuao', laje=0.24)
    nomes = ['pe', 'andar1', 'andar2', 'andar3', 'cabana']
    for a, d in zip(nomes, nomes[1:]): c.escada(a, d, 0.92, 2.1, 's', 1.6, 'U', 'madeira', 'd', 'madeira')
    for i in (1, 2, 3):
        yy = andares[i]
        zf = m + 0.56
        c.guardas.append(('madeira', [[(-m + 0.05, yy, -zf), (-m + 0.05, yy, zf), (m - 0.05, yy, zf), (m - 0.05, yy, -zf), (-m + 0.05, yy, -zf)]]))
    c.guardas.append(('madeira', [[(-6.24, y, -6.24), (-6.24, y, 6.24), (6.24, y, 6.24), (6.24, y, -6.24), (-6.24, y, -6.24)]]))
    c.porta('cabana', 'var_n', 'n', -2.4, 1.3, 2.4)
    c.porta('cabana', 'var_o', 'o', -2.2, 1.3, 2.4)
    c.janela('cabana', 'n', 1.4, 3.6, 1.4, 1.0)
    c.janela('cabana', 'l', 0.0, 3.4, 1.4, 1.0)
    c.janela('cabana', 'o', 1.4, 3.6, 1.4, 1.0)
    c.janela('cabana', 's', 0.0, 4.6, 1.4, 1.0)
    pinta_portas(c, 'TimberRed', 'TimberRed')

    def telha(b):
        piramide(b, -6.0, 6.0, -6.0, 6.0, y + 3.2, 2.5, 'taubilha', 0.6, 0.9, 5, False)
        b.k.tube((0, y + 5.5, 0.3), (0, y + 8.4, 0.3), 0.05, 0.03, 6, 'SteelGrayDark')
        for i in range(3): b.d.tube((-0.5 + i * 0.1, y + 6.5 + i * 0.6, 0.3), (0.5 - i * 0.1, y + 6.5 + i * 0.6, 0.3), 0.018, sides=4, color='SteelGrayDark')
        b.g.torneia([(0.02, 0), (0.09, 0.05), (0.09, 0.16), (0.02, 0.2)], 'LightBladeRed', 8, (0, y + 8.38, 0.3))
        b.marca('luz', 'LightBladeRed', 0, y + 8.6, 0.3, 0.3, 16, 2.2, 1.0)
        for x in (-6.15, 6.15):
            for z in (-6.15, 0.0, 6.15): b.k.tijolo(x - 0.09, y, z - 0.09, x + 0.09, y + 3.22, z + 0.09, 'WoodDark')
        for x in (-6.15, 6.15): b.k.tijolo(x - 0.08, y + 3.02, -6.2, x + 0.08, y + 3.2, 6.2, 'WoodDark')
        for z in (-6.15, 6.15): b.k.tijolo(-6.2, y + 3.02, z - 0.08, 6.2, y + 3.2, z + 0.08, 'WoodDark')
    depois(c, telha)

    def estrutura(b):
        base, topo = (5.8, 6.0), (4.4, 4.4)
        alto = y - 0.36
        pt = lambda sx, sz, h: (sx * (base[0] + (topo[0] - base[0]) * h / alto), h, sz * (base[1] + (topo[1] - base[1]) * h / alto))
        for sx in (-1, 1):
            for sz in (-1, 1):
                b.k.viga(pt(sx, sz, -0.4), pt(sx, sz, alto), 0.36, 0.36, 'WoodDark', 0.03)
                p, q = pt(sx, sz, 0), pt(sx, sz, alto)
                b.k.tijolo(p[0] - 0.55, -0.6, p[2] - 0.55, p[0] + 0.55, 0.5, p[2] + 0.55, 'Concrete')
                b.solido(p[0] - 0.55, -0.6, p[2] - 0.55, p[0] + 0.55, 0.5, p[2] + 0.55)
                for i in range(4):
                    u, v = pt(sx, sz, alto * i / 4), pt(sx, sz, alto * (i + 1) / 4)
                    b.casco([(w[0] + a, w[1], w[2] + d) for w in (u, v) for a in (-0.18, 0.18) for d in (-0.18, 0.18)])
        niveis = [0.6, 4.72, 9.52, 14.32, alto]
        for h0, h1 in zip(niveis, niveis[1:]):
            for (ax, az), (bx, bz) in (((-1, 1), (1, 1)), ((1, 1), (1, -1)), ((1, -1), (-1, -1)), ((-1, -1), (-1, 1))):
                p, q, r, s = pt(ax, az, h0), pt(bx, bz, h0), pt(ax, az, h1), pt(bx, bz, h1)
                b.k.viga(r, s, 0.2, 0.24, 'WoodDark', 0)
                if h0 < 1 and az == bz == 1:
                    for q0, q1 in ((ax, r), (bx, s)): b.k.viga(pt(q0, 1, h1 - 1.7), (q1[0] - q0 * 1.6, h1, q1[2]), 0.16, 0.18, 'WoodDark', 0)
                    continue
                b.k.viga(p, s, 0.09, 0.09, 'SteelGrayDark', 0)
                b.k.viga(q, r, 0.09, 0.09, 'SteelGrayDark', 0)
                m_ = [(a + d) / 2 for a, d in zip(p, s)]
                fino = (0.15, 0.15, 0.055) if az == bz else (0.055, 0.15, 0.15)
                b.d.tijolo(*[v - t for v, t in zip(m_, fino)], *[v + t for v, t in zip(m_, fino)], 'SteelGrayDark')
                for v in (p, q, r, s): b.d.tijolo(*[w - t * 1.1 - (w - k) * 0.03 for w, k, t in zip(v, m_, fino)], *[w + t * 1.1 - (w - k) * 0.03 for w, k, t in zip(v, m_, fino)], 'SteelGrayDark')
        for h in andares[1:-1]:
            for sx in (-1, 1):
                for sz in (-1, 1):
                    p = pt(sx, sz, h - 0.3)
                    b.k.viga((sx * 2.8, h - 0.3, sz * 3.4), p, 0.16, 0.2, 'WoodDark', 0)
        cinta = y - 2.2
        for (ax, az), (bx, bz) in (((-1, 1), (1, 1)), ((1, 1), (1, -1)), ((1, -1), (-1, -1)), ((-1, -1), (-1, 1))): b.k.viga(pt(ax, az, cinta), pt(bx, bz, cinta), 0.22, 0.24, 'WoodDark', 0)
        m_ = pt(1, 1, cinta)[0]
        for sz in (-1, 1):
            b.k.tijolo(-6.25, y - 0.66, sz * 6.05 - 0.1, 6.25, y - 0.24, sz * 6.05 + 0.1, 'WoodDark')
            b.k.tijolo(-6.25, y - 0.62, sz * 4.4 - 0.12, 6.25, y - 0.34, sz * 4.4 + 0.12, 'WoodDark')
        for sx in (-1, 1): b.k.tijolo(sx * 6.05 - 0.1, y - 0.66, -5.95, sx * 6.05 + 0.1, y - 0.24, 5.95, 'WoodDark')
        for u in (-4.4, 0.0, 4.4):
            for s in (-1, 1):
                b.k.tijolo(min(s * 4.3, s * 6.0), y - 0.46, u - 0.09, max(s * 4.3, s * 6.0), y - 0.23, u + 0.09, 'WoodDark')
                b.k.viga((s * m_, cinta, u), (s * 5.97, y - 0.56, u), 0.16, 0.18, 'WoodDark', 0)
                b.k.tijolo(u - 0.09, y - 0.46, min(s * 4.3, s * 6.0), u + 0.09, y - 0.23, max(s * 4.3, s * 6.0), 'WoodDark')
                b.k.viga((u, cinta, s * m_), (u, y - 0.56, s * 5.97), 0.16, 0.18, 'WoodDark', 0)
    depois(c, estrutura)
    cab.poe('ic_alidade', 3.55, 3.5, 180)
    cab.poe('cama_solteiro_cidade', -3.72, 1.5, 0, semente=1)
    cab.encosta('ic_radio_base', 's', 3.2)
    cab.encosta('armario', 's', -3.2)
    cab.teto('com_pendente', -2.8, 0.6, cor='PlasterCream', alcance=9, forca=1.9)
    cab.teto('com_pendente', 3.1, -1.6, cor='PlasterCream', alcance=8, forca=1.4)
    cab.caixa_saque('militar', 'l', -1.6 - 0.8)
    cab.saque(2.8, 0.4, 'Hunting')
    c.salas['var_n'].poe('ic_luneta', 1.9, 5.5, 0)
    cab.poe('com_cadeira_bar', 2.2, 3.5, -90)
    c.salas['var_l'].saque(5.0, 1.0, 'Hunting')
    c.salas['andar2'].saque(-2.2, 2.4, 'Tools')
    for i in (0, 1, 2, 3): o.luzes.append((c, -2.3, andares[i] + 2.3, 2.9, 'TorchGlow', 8, 1.2))

    def lampioes(b):
        for i in (0, 1, 2, 3): desenha(b, 'lampiao', -2.5, andares[i] + 0.0, -3.1, 0)
    depois(c, lampioes)
    c.salas['var_n'].posto(-0.2, 5.4, 0, 'guarda')
    o.vistas += [('vista', (0, y + 1.7, 2.6), (6, y - 8, 60), 17), ('subida', (8, 1.8, 10), (0, 11, -3), 17), ('embaixo', (9.5, 14.0, -12.5), (0, 19, -3), 17), ('meio', (2.2, andares[2] + 1.7, -0.1), (-12, 6, 14), 17)]


def cabaninha(o):
    c = o.corpo('posto', -11.6, 4.6, 70, fora=[(0.7, 'campo_pedra'), (None, 'tabua_verde')], te=0.32, moderno=True, cor_soco='StoneBlockDark')
    s = c.sala('sala', -3.2, 3.2, -2.4, 2.2, 0.2, 2.9, piso='tabuao', parede='tabua_clara', teto='PlankDark', vigas='x', cobre=0.25)
    v = c.sala('varanda', -3.5, 3.5, 2.52, 4.3, 0.2, ceu=True, piso='tabuao')
    c.soco(-3.2, 3.2, -2.4, 2.2, y1=0.5, sai=0.05)
    c.porta('sala', 'varanda', 'n', 1.4, 1.3, 2.45)
    c.janela('sala', 'n', -1.4, 1.7, 1.3, 1.0)
    c.janela('sala', 'o', 0.0, 1.5, 1.3, 1.0)
    c.janela('sala', 's', 1.0, 1.6, 1.2, 1.1)
    c.telhado(-3.2, 3.2, -2.4, 2.2, 3.35, 1.7, 'x', 'taubilha', 0.45)
    telheiro(c, -3.5, 3.5, 2.52, 4.3, 'n', 3.0, 2.64, (-3.3, 0.0, 3.3), 0.2, 'taubilha', 0.3, 'WoodDark', 0.09)
    pinta_portas(c, 'TimberRed', 'TimberRed')
    s.encosta('escrivaninha', 's', -1.8)
    s.poe('cadeira_simples', -1.8, -1.2, 180)
    s.encosta('estante_aco', 'l', -0.6)
    lustra(s, ((0, 0),), 'com_pendente')
    s.caixa_saque('ferramentas', 'o', 1.5)
    s.encosta('banqueta', 's', 2.7)
    s.poe('com_tapete', 0.0, -0.2, 0, semente=0)
    s.saque(0.2, 0.2, 'Tools')
    letreiro(c, 'GUARDA FLORESTAL', 0, 2.44, 4.24, 0, 3.4, 0.36, 'PaintGreen', 'PlasterCream', moldura='WoodDark', luz=False)
    v.poe('banco', -2.0, 2.95, 0)
    arandela(c, 0.4, 2.1, 2.52, 0, 7, 1.0)


def campo(o):
    x, z, r = 9.6, 9.2, 5.6
    chao = chao_de(o)
    estradinha(o, [(0, 20), (0, 13), (0, 7), (0, 0.4)], 3.6, semente=42, solta=(1,))
    estradinha(o, [(0, 12), (-4, 8.8), (-7.7, 6.3)], 2.0, semente=43, sulcos=False, curva=4, solta=(1,))
    chao.praca((x, z, r), 'concreto', radial=0)
    for pts in ([(-1.02, -1.7), (-1.02, 1.7)], [(1.02, -1.7), (1.02, 1.7)], [(-1.02, 0), (1.02, 0)]): chao.risca([(x + u, z + v) for u, v in pts], 0.55)
    chao.risca([(x + math.cos(math.tau * i / 40) * 3.5, z + math.sin(math.tau * i / 40) * 3.5) for i in range(41)], 0.4)

    def marcas():
        b = bloco('heliponto')
        for i in range(10):
            a = math.tau * (i + 0.5) / 10
            b.d.blob((x + math.cos(a) * 5.95, 0.08, z + math.sin(a) * 5.9), (0.26, 0.2, 0.24), 'EyeWhite' if i % 2 else 'AirlinerOrange', 0, 0.15, i)
    o.depois.append(marcas)
    o.poe('ic_biruta', 16.2, 4.2, 0)
    o.poe('ic_lenha', -8.4, -4.6, 30)
    o.poe('lanterna_poste', 2.6, 14.4, 180)
    o.poe('fogueira', -5.4, 13.4)
    o.poe('banco', -5.4, 15.4, 180)
    o.poe('banco', -7.6, 12.6, 70)
    planta_fora(o, [('ic_arvore', -13.6, -9.4, 0, 0), ('ic_arvore', 12.6, -12, 0, 2), ('ic_arvore', -3, -16.6, 0, 1), ('ic_arvore', 15.6, -4.6, 0, 0)])
    o.posto(-4.0, 8.4 + 1.6, 0, 'bicho')
    o.posto(5.0, -13.4, 0, 'bicho')
    o.ponto(None, 'saque', 'Hunting', -9.4, 0, -6.8, 0, 0.6, 0)


def torre_vigia_ilha():
    o = Obra('torre_vigia_ilha', 'ILHA/', 'Torre de Vigia')
    torre(o)
    cabaninha(o)
    campo(o)
    mato(o, 19.5, 90, 5)
    sitio(o, 'nivelado', 20, 10)
    portao(o, 0, 20, 0, 4)
    ronda(o, (0, 0, 17), (0, 0, 10), (-5, 0, 8), (4, 0, 7))
    o.vistas += [('chegada', (3, 1.8, 26), (0, 12, -3), 17), ('longe', (30, 6, 44), (0, 10, 0), 24), ('heliponto', (2, 9, 20), (9, 0, 8))]
    o.termina()


if __name__ == '__main__' and (not args() or 'torre_vigia_ilha' in args()): torre_vigia_ilha()
