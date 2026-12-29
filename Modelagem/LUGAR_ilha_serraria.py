from LUGAR_ilha_campo_kit import *

pilha_, baixas_ = 'ic_pilha_toras', 'ic_toras_baixas'
topo_parede = 7.4


def galpao(o):
    c = o.corpo('galpao', 7, -10, 0, fora=[(1.0, 'concreto'), (4.6, 'tabua_natural'), (None, 'tabua_verde')], te=0.4, moderno=True, cor_soco='ConcreteDark')
    g = c.sala('galpao', -15, 8.0, -9, 9, 0.2, topo_parede - 0.2, piso='cimento', parede='tabua_clara', cobre=0)
    ofi = c.sala('afiacao', 8.4, 15, -9, -1.0, 0.2, 3.3, piso='cimento', parede='duas_barro', teto='PlankDark', vigas='x', cobre=0.5)
    alm = c.sala('almoxarifado', 8.4, 15, -0.6, 9, 0.2, 3.3, piso='cimento', parede='duas_vinho', teto='PlankDark', vigas='x', cobre=0.5)
    esc = c.sala('escritorio', 8.4, 15, -9, -1.0, 4.0, 3.0, piso='tabuao', parede='duas_verde', teto='PlasterWhite', cobre=0.4)
    cop = c.sala('copa', 8.4, 15, -0.6, 9, 4.0, 3.0, piso='tabuao', parede='duas_mar', teto='PlasterWhite', cobre=0.4)
    mez = c.sala('passarela', 5.8, 8.0, -9, 9, 4.0, 3.0, piso='grade', parede='tabua_clara', dentro=True, laje=0.2, cobre=0)
    c.solido(5.8, 8.0, -9, 9, 3.76, 4.0, 'MechaYellow')
    for z in (-5.6, -1.4, 2.8, 6.4): c.solido(5.86, 6.06, z - 0.1, z + 0.1, 0.2, 3.76, 'SteelGrayDark')
    c.soco(-15, 15, -9, 9, y1=0.18, sai=0.06)
    c.abre('galpao', 'fora', 'o', 0.4, 7.0, 5.0, 'portao')
    for x in (-11.0, -4.0): c.abre('galpao', 'fora', 'n', x, 5.2, 4.6, 'portao')
    c.abre('galpao', 'fora', 's', -8.0, 5.2, 4.6, 'portao')
    for x in (-1.6, 2.4): c.janela('galpao', 's', x, 2.6, 2.0, 1.4)
    for x in (-12.6, -8.0, -3.4, 1.2, 4.4): c.janela('galpao', 's', x, 2.4, 1.0, 5.4)
    for x in (-12.6, -7.5, -2.4, 2.6): c.janela('galpao', 'n', x, 2.4, 1.0, 5.6)
    c.porta('galpao', 'afiacao', 'l', -3.6, 2.0, 2.7)
    c.porta('galpao', 'almoxarifado', 'l', 4.6, 2.0, 2.7)
    c.porta('almoxarifado', 'fora', 'n', 11.8, 2.4, 2.8)
    c.porta('afiacao', 'almoxarifado', 'n', 13.4, 1.3, 2.5)
    c.janela('afiacao', 's', 11.6, 2.4, 1.5, 1.2)
    c.janela('afiacao', 'l', -5.0, 2.0, 1.5, 1.2)
    c.janela('almoxarifado', 'n', 9.4, 1.2, 1.5, 1.2)
    c.porta('passarela', 'escritorio', 'l', -2.2, 1.3, 2.5)
    c.porta('passarela', 'copa', 'l', 1.0, 1.3, 2.5)
    c.janela('escritorio', 'o', -6.0, 3.4, 1.5, 0.9, para='passarela')
    c.porta('escritorio', 'copa', 'n', 13.4, 1.25, 2.5)
    for x in (10.0, 13.2): c.janela('escritorio', 's', x, 1.8, 1.5, 0.95)
    c.janela('escritorio', 'l', -5.0, 2.0, 1.5, 0.95)
    for x in (10.0, 13.2): c.janela('copa', 'n', x, 1.8, 1.5, 0.95)
    c.janela('copa', 'l', 5.8, 2.0, 1.5, 0.95)
    c.porta('copa', 'sacada', 'l', 1.4, 1.3, 2.5)
    sac = c.sala('sacada', 15.4, 17.2, -0.6, 3.4, 4.0, ceu=True, piso='grade', laje=0.2)
    c.escada('fora', 'sacada', 16.3, 9.7, 's', 1.6, material='ferro', guarda='ferro')
    c.escada('galpao', 'passarela', 0.16, 7.95, 'l', 1.7, material='ferro', guarda='ferro')
    c.guardas.append(('ferro', [[(5.86, 4.0, 7.0), (5.86, 4.0, -8.96)]]))
    c.guardas.append(('ferro', [[(15.44, 4.0, -0.54), (17.14, 4.0, -0.54), (17.14, 4.0, 3.34)]]))

    def serrilhado(b):
        n, x0, x1, alto = 4, -15.4, 15.4, 2.7
        w = (x1 - x0) / n
        for i in range(n):
            a, d = x0 + w * i, x0 + w * (i + 1)
            agua(b, (a - (0.5 if i == 0 else 0.0), topo_parede - (0.17 if i == 0 else 0), -9.9), (a - (0.5 if i == 0 else 0.0), topo_parede - (0.17 if i == 0 else 0), 9.9), (d + 0.3, topo_parede + alto + 0.1, 9.9), (d + 0.3, topo_parede + alto + 0.1, -9.9), 'zinco', seed=11 + i, forro='forro')
            for z, g in ((9.2, 0), (-9.2, 180)):
                with b.frame(0, 0, z, g):
                    s = 1 if g == 0 else -1
                    pol = [(s * a, topo_parede), (s * d, topo_parede), (s * d, topo_parede + alto - 0.14)]
                    b.k.chapa(pol, -0.2, 0.2, 'MossGreen')
                    b.k.chapa([(u, v) for u, v in pol], -0.23, -0.2, 'PlankLight')
                    b.casco([(u, v, zz) for u, v in pol for zz in (-0.2, 0.2)])
                    for q in range(1, 12):
                        u = a + (d - a) * q / 12
                        h = (alto - 0.2) * q / 12
                        if h > 0.25: b.d.tijolo(s * u - 0.035, topo_parede, 0.2, s * u + 0.035, topo_parede + h - 0.04, 0.23, 'PaintGreen', sem='t')
                    b.k.viga((s * a, topo_parede - 0.17, 0.26), (s * d, topo_parede + alto - 0.25, 0.26), 0.24, 0.1, 'PlasterCream', 0, 90)
            with b.frame(d - 0.06, 0, 0, 90):
                y0, y1 = topo_parede, topo_parede + alto - 0.1
                b.k.tijolo(-8.94, y0, -0.06, 8.94, y0 + 0.5, 0.06, 'PaintGreen')
                b.k.tijolo(-8.94, y1 - 0.2, -0.06, 8.94, y1, 0.06, 'PaintGreen')
                for q in range(9): b.k.tijolo(-8.94 + q * 2.22, y0 + 0.5, -0.06, -8.94 + q * 2.22 + 0.12, y1 - 0.2, 0.06, 'PaintGreen', sem='bc')
                for g, zz in ((0, 0.0), (180, 0.0)):
                    with b.frame(0, 0, zz, g): b.v.quad((-8.94, y0 + 0.5, 0.012), (8.94, y0 + 0.5, 0.012), (8.94, y1 - 0.2, 0.012), (-8.94, y1 - 0.2, 0.012), 'Glass')
                b.solido(-8.94, y0, -0.06, 8.94, y1, 0.06)
        for i in range(1, n):
            x = x0 + w * i
            if x > 7: continue
            b.k.tijolo(x - 0.14, topo_parede - 0.55, -9, x + 0.14, topo_parede, 9, 'WoodDark')
            for z in (-9.04, 9.04): b.k.viga((x, topo_parede - 1.75, z), (x, topo_parede - 0.42, z * 0.85), 0.18, 0.18, 'WoodDark', 0)
        for z in (-3.0, 3.0):
            b.k.tijolo(-15, topo_parede - 0.3, z - 0.1, 7.9, topo_parede - 0.02, z + 0.1, 'WoodDark')
    depois(c, serrilhado)
    for x in (-7.7, 0.0):
        for z in (4.6,): c.solido(x - 0.17, x + 0.17, z - 0.17, z + 0.17, 0.2, topo_parede - 0.55, 'WoodDark') if x < -7 else None
    pinta_portas(c, 'TimberRed', 'PlankLight', 'ferro', ('almoxarifado',))
    zs = 1.4
    for x in (-11.4, -8.4, -5.4): g.poe('ic_trilho_serra', x, zs - 1.62, 90)
    g.poe('ic_serra_fita', -1.6, zs, 90)
    g.poe('ic_carrinho_tora', -7.6, zs - 1.62, 90, livre='carrinho em cima do trilho da serra')
    for i, x in enumerate((1.9, 4.95 - 0.02)): g.poe('ic_esteira', x, zs - 1.3, 90, semente=1 - i) if i == 0 else None
    g.poe('ic_tabuas_pilha', 4.3, -4.2, 0)
    g.poe('ic_tabuas_pilha', 2.2, -4.4, 0, semente=1)
    g.poe('ic_serra_circular', -3.4, -6.0, 0)
    g.poe('ic_serragem', -1.4, 4.6, 0)
    g.poe('ic_serragem', 0.4, -7.6, 30, semente=1)
    g.poe('ic_tabuas_pilha', -12.4, -6.6, 90, semente=2)
    g.poe(barril_, -14.4, 8.3)
    g.poe('tambor', -14.4, -8.3)

    def lampadas_altas(b):
        for x, z in ((-11.4, 3.0), (-3.8, 3.0), (3.4, 3.0), (-11.4, -3.0), (-3.8, -3.0), (3.4, -3.0)):
            b.d.tube((x, topo_parede - 0.3, z), (x, 5.7, z), 0.015, sides=4, color='MetalDark')
            b.d.torneia([(0.02, 0.36), (0.06, 0.34), (0.1, 0.24), (0.36, 0.02), (0.38, 0.0), (0.35, 0.01), (0.09, 0.21), (0.02, 0.22)], 'PaintGreen', 16, (x, 5.4, z), tampas=(True, True))
            b.g.torneia([(0.02, -0.03), (0.09, 0.0), (0.11, 0.07), (0.06, 0.15), (0.04, 0.24)], 'Flash', 12, (x, 5.4, z))
    depois(c, lampadas_altas)
    for x, z in ((-11.4, 3.0), (-3.8, 3.0), (3.4, 3.0), (-11.4, -3.0), (1.6, -3.0)): g.luz(x, 4.9, z, 'TorchGlow', 12, 2.0)
    mez.luz(6.9, 2.6, -4.0, 'TorchGlow', 8, 1.4)
    g.caixa_saque('ferramentas', 's', 4.9)
    g.saque(-6.0, 5.6, 'Tools')
    g.saque(-6.4, -4.4, 'Garage')
    g.posto(-5.0, 6.0, 0, 'convidado')
    ofi.encosta('bancada_carpinteiro', 's', 13.9)
    ofi.encosta('ic_ferramentas_roca', 'l', -2.7, y=0.5)
    ofi.encosta('estante_aco', 'n', 10.6)
    ofi.poe('compressor', 14.2, -6.6, -90)
    lustra(ofi, ((11.6, -5.0),), 'com_pendente')
    ofi.encosta('ic_laminas', 'o', -7.3, y=0.9)
    ofi.poe('ic_serra_circular', 11.6, -5.6, 90)
    ofi.poe('caixote', 14.4, -1.6)
    ofi.saque(11.6, -3.4, 'Tools')
    alm.poe('ic_tabuas_pilha', 9.4, 0.9 + 0.4, 0, semente=1)
    alm.encosta('estante_aco', 'l', 1.6)
    for x, z in ((14.5, 8.4), (13.8, 8.4)): alm.poe('tambor', x, z)
    lustra(alm, ((11.6, 4.4),), 'com_pendente')
    alm.poe('gerador', 14.1, 3.6, -90)
    for x, z, g in ((9.0, 7.0, 0), (9.0, 7.9, 8)): alm.poe('caixote', x, z, g)
    alm.encosta(sacos_, 's', 11.0)
    alm.caixa_saque('ferramentas', 'l', 6.8)
    alm.saque(11.2, 6.0, 'Garage')
    m = esc.poe('escrivaninha', 10.8, -5.6, -90)
    esc.poe('cadeira_escritorio', 11.7, -5.6, -90)
    posta(o, m, (('livro_aberto', 0.2, 0.14),))
    esc.encosta('com_estante_livros', 'n', 9.5 + 0.2)
    esc.encosta('arquivo_aco', 'o', -8.5)
    esc.encosta('com_quadro', 'n', 11.4, y=1.5, semente=0)
    lustra(esc, ((11.6, -4.6),), 'com_globo')
    esc.caixa_saque('militar', 'l', -7.6)
    esc.poe('com_tapete', 12.0, -3.6, 0, semente=0)
    esc.encosta('cofre_grande', 's', 11.6)
    esc.encosta('cadeira_simples', 'l', -2.4)
    esc.saque(12.6, -3.0, 'Office')
    m = cop.poe('mesa_jantar', 11.0, 5.0, 0, semente=1)
    volta(cop, m, (('t', -0.3), ('t', 0.3), ('f', 0.0), 'e'), 'com_cadeira', semente=1)
    o.sobre(m, 'caneca', 0.2, 0)
    cop.encosta('fogao_gas', 'l', 8.3)
    cop.encosta('geladeira_cidade', 'o', 8.3)
    cop.encosta('cama_solteiro_cidade', 'o', 3.2, semente=1)
    lustra(cop, ((11.4, 4.4),), 'com_pendente')
    cop.encosta('pia_cozinha', 'n', 11.6)
    cop.encosta('sofa_sala', 's', 10.4)
    cop.encosta('com_quadro', 's', 10.4, y=1.6, semente=1)
    cop.poe('com_tapete', 11.0, 1.6, 0, semente=2)
    cop.encosta('com_quadro', 'o', 5.6, y=1.6, semente=2)
    cop.saque(12.8, 2.6, 'Kitchen')
    letreiro(c, 'SERRARIA IPÊ-AMARELO', -7.5, 5.18, 9.4, 0, 7.6, 0.6, 'MechaYellow', 'ClothBlack', moldura='WoodDark')
    arandela(c, 11.8 - 1.9, 3.0, 9.4, 0, 9)
    o.vistas += [('galpao', (-2, 1.8, 18), (6, 4, -8)), ('serra', (-4.5, 2.2, -4.0), (6, 2.4, -10), 15), ('de_cima', (13.9, 5.7, -6.0), (2, 1.0, -10), 15), ('escritorio_janela', (18.6, 5.7, -15.4), (4, 2.0, -11), 15)]
    return c


def estufa(o):
    c = o.corpo('estufa', 20.5, 11.0, -90, fora='campo_tijolo', te=0.45, moderno=True, cor_soco='ConcreteDark')
    a = c.sala('camara', -5.4, 1.4, -4.2, 4.2, 0.2, 3.6, piso='cimento', parede='campo_tijolo', teto='ConcreteDark', cobre=0.4)
    f = c.sala('fornalha', 1.8, 5.4, -4.2, 4.2, 0.2, 3.6, piso='cimento', parede='campo_tijolo', teto='ConcreteDark', cobre=0.4)
    c.soco(-5.4, 5.4, -4.2, 4.2, y1=0.18, sai=0.06)
    c.abre('camara', 'fora', 'n', -2.0, 4.4, 3.0, 'portao')
    c.porta('camara', 'fornalha', 'l', -3.3, 1.3, 2.5)
    c.porta('fornalha', 'fora', 'n', 3.6, 1.4, 2.5)
    c.janela('fornalha', 'l', 0.6, 1.4, 1.2, 1.3)
    c.janela('camara', 'o', 0.0, 1.6, 0.9, 2.2)
    c.telhado(-5.4, 5.4, -4.2, 4.2, 4.2, 1.5, 'x', 'zinco', 0.6)
    for x in (-3.55, -0.45): a.poe('ic_vagoneta', x, -0.85, 0)
    f.poe('ic_tacho', 4.4, -3.2, -90)
    f.poe('ic_lenha', 2.2, 0.6, 90)
    f.poe('ic_lenha', 4.7, 1.6 + 0.6, 90, semente=1)
    f.luz(3.8, 1.0, -2.4, 'HotSpark', 7, 1.9)
    lustra(f, ((3.4, 0.8),), 'com_pendente')
    a.luz(-2.0, 3.0, 2.6, 'TorchGlow', 9, 1.7)
    f.caixa_saque('vila', 'o', 2.6)
    a.saque(-2.0, 2.6, 'Farm')

    def fora(b):
        b.k.torneia([(0.5, 0), (0.5, 4.8), (0.36, 5.0), (0.32, 9.2), (0.4, 9.25), (0.4, 9.5)], 'MetalPlate', 12, (4.4, 0, -5.4), liso=False)
        b.casco([(4.4 + math.cos(math.tau * i / 8) * 0.48, y, -5.4 + math.sin(math.tau * i / 8) * 0.48) for i in range(8) for y in (0, 9)])
        b.k.tijolo(4.1, 1.6, -4.95, 4.7, 2.2, -4.64, 'MetalPlateDark')
        for x in (-4.5, -0.0 + 0.5):
            b.k.tijolo(x - 0.05, 0.02, 4.7, x + 0.05, 0.1, 10.5, 'Rust') if x > 5 else None
        for x in (-4.0, -3.1, -0.9, 0.0): b.k.tijolo(x - 0.03, 0.2, -4.1, x + 0.03, 0.26, 4.6, 'Rust')
        for s, u in ((-1, -4.35), (1, 0.35)):
            b.k.tijolo(u - 1.0, 0.24, 4.68, u + 1.0, 3.2, 4.8, 'MetalPlateDark') if s < 0 and False else None
    depois(c, fora)
    o.ponto(None, 'fumaca', '', 20.5 + 5.4, 9.7, 11.0 + 4.4, 0, 0.5, 9)
    pinta_portas(c, 'TimberRed', 'TimberRed')
    letreiro(c, 'ESTUFA', -2.0, 3.5, 4.65, 0, 2.4, 0.42, 'ClothBlack', 'MechaYellow', moldura='Rust')
    o.vistas += [('estufa', (7, 1.8, 14), (20, 2.4, 11))]


def ciclone(o):
    def faz():
        b, x, z = bloco('ciclone'), 1.0, -24.0
        for sx in (-1, 1):
            for sz in (-1, 1):
                b.k.tube((x + sx * 1.5, -0.3, z + sz * 1.5), (x + sx * 1.2, 6.4, z + sz * 1.2), 0.08, sides=6, color='SteelGrayDark')
                b.casco([(x + sx * 1.5 + a, y, z + sz * 1.5 + d) for a in (-0.09, 0.09) for d in (-0.09, 0.09) for y in (0, 6)])
        for y in (2.2, 4.4):
            w = 1.5 - y * 0.047
            for g in range(4):
                with b.frame(x, 0, z, g * 90):
                    b.d.tube((-w, y, w), (w, y, w), 0.045, sides=4, color='SteelGrayDark')
                    b.d.tube((-w - 0.03, y - 2.0, w + 0.03), (w, y, w), 0.03, sides=4, color='SteelGrayDark')
        for sx in (-1, 1):
            for sz in (-1, 1): b.k.tube((x + sx * 1.24, 6.36, z + sz * 1.24), (x + sx * 0.98, 6.36, z + sz * 0.98), 0.08, sides=8, color='SteelGrayDark')
        b.k.torneia([(0.28, 3.2), (0.3, 3.6), (1.5, 6.2), (1.5, 8.2), (0.5, 8.5), (0.5, 9.3), (0.8, 9.35), (0.05, 9.8)], 'MetalPlate', 16, (x, 0, z), liso=False)
        for y in (6.2, 7.2, 8.15): b.d.torneia([(1.5, y), (1.56, y + 0.03), (1.56, y + 0.1), (1.5, y + 0.13)], 'SteelGrayDark', 16, (x, 0, z), liso=False)
        b.k.path([(x + 1.0, 7.6, z + 1.2), (x + 1.4, 7.6, z + 3.4), (x + 1.4, 7.4, z + 4.5), (x + 1.4, 6.2, z + 4.8), (x + 1.4, 6.0, z + 5.0)], [0.34] * 5, 10, 'MetalPlate', (True, True), False)
        b.solido(x - 1.2, 5.6, z - 1.2, x + 1.2, 8.4, z + 1.2)
        desenha(b, 'ic_serragem', x, 0, z, 0, 0)
        desenha(b, 'ic_serragem', x + 0.4, 0.2, z + 0.3, 60, 1)
    o.depois.append(faz)


def patio(o):
    estradinha(o, [(0, 33), (0, 24), (-1, 14), (-2, 5)], 5.4, semente=31)
    chao_batido(o, [(-30, 17), (-12, 22), (10, 20), (15.9, 16.4), (15.9, 4), (21.4, 3.4), (21.4, -0.7), (-8.3, -0.7), (-8.3, -19.3), (6, -19.3), (6, -28), (-9, -27), (-24, -20), (-31, -6)], semente=32)
    porteira(o, 0, 31.5, 0, 6.6, 'rustica', 'SERRARIA', 'WoodDark', 'MechaYellow')
    cerca_linha(o, [(3.8, 31.5), (13, 29.8), (22, 24)], 'rustica')
    cerca_linha(o, [(-3.8, 31.5), (-13, 29.8), (-22, 24)], 'rustica')
    fila = [(-14.5, 15.0, 90, 0), (-20.6, 14.6, 90, 1), (-26.6, 10.2, 0, 2), (-21.6, 8.0, 0, 0), (-16.4, 8.8, 0, 1), (-26.8, 2.2, 0, 1), (-21.4, 0.6, 0, 2), (-15.4, 1.0, 90, 0), (-26.4, -6.2, 0, 0), (-20.2, -7.4, 90, 1), (-21.2, -14.4, 0, 2)]
    for x, z, g, i in fila: o.poe(pilha_, x, z, g, y=0.0, semente=i)
    for x, z, g, i in ((-10.4, 10.6, 90, 0), (-15.2, -14.2, 90, 1), (-29.6, 6.2 - 11.4, 0, 1)): o.poe(baixas_, x, z, g, y=0.0, semente=i) if x > -29 else None
    o.poe('ic_guincho', -13.4, -5.8, 60)
    o.poe('ic_caminhao_toras', 5.6, 13.6, -70)
    o.poe('serra_tronco', -6.2, 17.8, 20)
    o.poe('ic_serragem', -7.6, 14.6, 0)
    for x, z, g, i in ((25.5, -8, 0, 0), (28, -4.4, 0, 1)): o.poe('ic_tabuas_pilha', x, z, g, semente=i)
    o.poe('ic_tabuas_pilha', 11.4, 3.4, 90, semente=2)
    for x, z, g in ((4.4, 21, 180), (-10.8, 5.6, 0), (-24, -11, 0), (12, 16.8, 90)): o.poe('lanterna_poste', x, z, g, y=0.0)
    planta_fora(o, [('ic_arvore', 25, 23 - 1.4, 0, 1), ('ic_arvore', -28, 17.6, 0, 1), ('ic_arvore', -13, -27, 0, 0), ('ic_arvore', 14, -27.6, 0, 1), ('ic_arvore', 28.4, -15.4, 0, 2)])

    def tocos():
        rng, b = random.Random(12), bloco('tocos')
        for x, z in ((-24, 22.4), (-18.6, 25), (-8.4, 26), (9.6, 27.4), (15.4, 24.6), (-29.6, -13), (-26.4, -18.6), (-18.6, -24.6), (-6.6, -29), (8, -30), (21, -25.4), (30.4, 2.4), (31.2, 7)):
            r, h = rng.uniform(0.3, 0.5), rng.uniform(0.3, 0.6)
            b.k.torneia([(r * 1.4, -0.2), (r * 1.05, h * 0.4), (r, h)], 'BarkDark', 8, (x, 0, z), liso=False, tampas=(False, False))
            b.k.torneia([(r, h), (r * 0.5, h + 0.02)], 'LogEnd', 8, (x, 0, z), liso=False, tampas=(False, True))
            b.casco([(x + math.cos(math.tau * i / 6) * r, y, z + math.sin(math.tau * i / 6) * r) for i in range(6) for y in (0, h)])
    o.depois.append(tocos)
    veiculo(o, 'trator', -8, 4.6, 200)
    veiculo(o, 'carro', 11.4, 22.4, 160)
    o.posto(-18.4, 4.4, 0, 'bicho')
    o.posto(-24, -2.0, 90, 'bicho')
    o.posto(-2, 19, 0, 'convidado')
    o.posto(14, 8.6, 0, 'bicho')
    o.ponto(None, 'saque', 'Tools', -23.8, 0, 5.4, 0, 0.6, 0)
    o.ponto(None, 'saque', 'Hunting', -18.2, 0, -10.4, 0, 0.6, 0)
    o.caixa(None, 'vila', -29.4, 6.0, 90)


def serraria():
    o = Obra('serraria', 'ILHA/', 'Serraria')
    galpao(o)
    estufa(o)
    ciclone(o)
    patio(o)
    mato(o, 33, 110, 4)
    sitio(o, 'nivelado', 34, 12)
    portao(o, 0, 33, 0, 6)
    ronda(o, (0, 0, 29), (0, 0, 21), (-3, 0, 12), (-9, 0, 7), (-12, 0, 0.6), (8, 0, 8))
    o.vistas += [('chegada', (1, 1.8, 40), (2, 4, -4)), ('aerea', (-16, 26, 40), (0, 0, -2), 24), ('labirinto', (-12.5, 1.8, 12.2), (-24, 1.2, 4)), ('longe', (40, 6, 44), (4, 4, -6), 28)]
    o.termina()


if __name__ == '__main__' and (not args() or 'serraria' in args()): serraria()
