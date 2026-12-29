from LUGAR_ilha_estrada_kit import *
from LUGAR_porto_cais import trelica


def armazem(o):
    c = o.corpo('armazem', 0, -9.0, fora=[(0.8, 'est_pedra'), (4.2, 'est_tabua_vermelha'), (None, 'est_tabua')], te=0.35, moderno=True, cor_soco='CastleStoneDark')
    s = c.sala('armazem', -7.0, 7.0, -5.0, 2.4, 0.2, 3.6, piso='tabua', parede='m_madeira', teto='PlankLight', vigas='z')
    dep = c.sala('deposito', -7.0, -0.4, -9.2, -5.4, 0.2, 3.2, piso='tabua', parede='est_tabua', teto='PlankDark')
    ofi = c.sala('bancada', 0.0, 7.0, -9.2, -5.4, 0.2, 3.2, piso='cimento', parede='m_oficina', teto='PlankLight')
    qt = c.sala('quarto', -7.0, 7.0, -5.0, -0.4, 4.3, 3.0, piso='tabua', parede='m_ocre', teto='PlankLight')
    mir = c.sala('mirante', -7.35, 7.35, -0.05, 2.75, 4.3, ceu=True, piso='tabua')
    var = c.sala('varanda', -7.8, 7.8, 2.75, 6.6, 0.2, ceu=True, piso='tabua')
    c.porta('armazem', 'varanda', 'n', 0, 2.4, 2.7)
    for x in (-4.3, 4.3): c.janela('armazem', 'n', x, 2.6, 1.7, 0.95)
    for z in (-1.2,): c.janela('armazem', 'o', z, 2.0, 1.6)
    c.janela('armazem', 'l', -0.6, 2.0, 1.6)
    c.porta('armazem', 'deposito', 's', -4.6, 1.5, 2.5)
    c.porta('bancada', 'fora', 'l', -7.4, 1.5, 2.5)
    c.abre('deposito', 'bancada', 'l', -7.2, 1.7, 2.6, tipo='vao')
    c.janela('bancada', 's', 3.4, 2.2, 1.3, 1.1)
    c.janela('deposito', 's', -4.0, 1.8, 1.0, 1.6)
    c.escada('armazem', 'quarto', 5.85, -4.15, 'o', 1.6, material='madeira', guarda='madeira')
    c.porta('quarto', 'mirante', 'n', 0.6, 1.8, 2.5)
    for x in (-4.4, 4.6): c.janela('quarto', 'n', x, 2.0, 1.4)
    for l in 'lo': c.janela('quarto', l, -2.2, 1.7, 1.4)
    c.telhado(-7.0, 7.0, -5.0, -0.4, 7.8, 1.9, 'x', 'telha_barro', 0.6)
    c.guardas.append(('madeira', [[(-7.25, 4.3, 0.1), (-7.25, 4.3, 2.65), (7.25, 4.3, 2.65), (7.25, 4.3, 0.1)]]))
    telheiro(c, -7.8, 7.8, 2.8, 6.6, 'n', 3.98, 3.0, (-7.6, -4.1, 4.1, 7.6), 0.2, e='telha_barro', sai=0.45)
    c.guardas.append(('madeira', [[(-7.7, 0.2, 2.9), (-7.7, 0.2, 6.45), (-2.4, 0.2, 6.45)]]))
    c.guardas.append(('madeira', [[(2.4, 0.2, 6.45), (7.7, 0.2, 6.45), (7.7, 0.2, 2.9)]]))
    pinta_portas(c, 'PaintGreen', 'MechaYellow')
    venezianas(c, 'PaintGreen', ('quarto',))

    def fachada(b):
        k = b.k
        pts = [(-4.6, 5.7), (4.6, 5.7), (4.6, 6.85), (2.6, 7.2), (1.5, 7.85), (-1.5, 7.85), (-2.6, 7.2), (-4.6, 6.85)]
        k.rings([[(x, y, z) for x, y in pts] for z in (2.72, 2.86)], 'MechaYellow', (True, True))
        for i in range(len(pts)):
            (x0, y0), (x1, y1) = pts[i], pts[(i + 1) % len(pts)]
            b.d.viga((x0, y0, 2.86), (x1, y1, 2.86), 0.12, 0.1, 'TimberRed', 0)
        for x in (-4.2, -1.4, 1.4, 4.2): b.d.viga((x, 4.6, 2.66), (x, 6.9, 2.66), 0.1, 0.1, 'WoodDark', 0)
        escrita(b, 'ARMAZÉM DO ZÉ', 0, 6.5, 2.88, 0, 0.92, 'TimberRed', 'd', 8.4)
        escrita(b, 'TEM DE TUDO, SE NÃO TEM O ZÉ FAZ', 0, 5.97, 2.88, 0, 0.26, 'ClothNavy', 'd', 8.2)
        escrita(b, 'DESDE 1961', 0, 7.4, 2.88, 0, 0.3, 'PaintGreen', 'd', 2.4)
        for i in range(17):
            x = -4.4 + i * 0.55
            b.g.blob((x, 5.62, 2.9), 0.06, 'HotSpark')
        for x in (-3.0, 0, 3.0): b.marca('luz', 'TorchGlow', x, 6.2, 4.3, 0, 8, 1.3, 1.5)
        for x in (-7.6, -4.1, 4.1, 7.6):
            for s_ in (-1, 1):
                if abs(x + s_ * 0.6) < 7.7: b.d.viga((x, 2.35, 6.45), (x + s_ * 0.62, 2.92, 6.45), 0.08, 0.1, 'WoodDark', 0)
    depois(c, fachada)
    pintado(c, 'ARMAZÉM DO ZÉ', -0.3, 2.2, -9.56, 180, 4.4, 1.3, 'MechaYellow', 'TimberRed', 'A ENTRADA É DO OUTRO LADO')
    pintado(c, 'FERRO-VELHO', -7.36, 2.3, -7.3, -90, 3.2, 1.1, 'PlankLight', 'ClothNavy', 'POR AQUI')
    c.solido(-7.4, 7.4, -9.6, -5.4, 3.86, 3.98, 'WoodDark', fora=True)
    for nome_, x_, z_ in (('com_antena', -4.8, -7.4), ('com_caixa_dagua', 4.6, -7.4)): o.item(None, nome_, x_, 3.98, z_, 0, corpo=c, livre='em cima da laje dos fundos')
    o.ponto(None, 'vendedor', '', 5.0, 0.0, 0.9, 0)
    o.ponto(None, 'luz', 'TorchGlow', 5.0, 3.1, 3.4, 0, 9, 1.9, 1.5)
    bz = var.poe('com_balcao', 4.0, 4.45, 0, semente=2)
    posta(o, bz, (('com_balanca', -0.6, 0.0), ('com_registradora', 0.6, 0.0, 180)))
    var.poe('est_papagaio', -2.2, 3.6, 25)
    placa(o, -2.2, 2.3, 2.765, 0, 'LOURO MORDE', 1.2, 0.42, corpo=c, sub='E COBRA', fundo='PlankLight', letra='TimberRed')
    var.poe('est_rede', -5.6, 5.2, 0, semente=0)
    var.poe('barril', -7.2, 3.5)
    var.poe('cesto_frutas', -3.4, 3.4)
    var.poe('est_geladeirinha', 6.2, 3.45, 0, semente=0)
    var.poe('com_cadeira', 6.9, 5.4, -120, semente=1)
    for x in (-5.2, 0.0, 5.2): var.luz(x, 2.5, 4.9, 'TorchGlow', 9, 1.9)

    b1 = s.poe('com_balcao', -1.0, -1.3, 0, semente=2)
    b2 = s.poe('com_vitrine', 1.0, -1.32, 0, semente=1)
    posta(o, b1, (('com_radio', -0.6, 0.0), ('moedas', 0.2, 0.05), ('caneca', 0.65, 0.0)))
    s.encosta(leve('com_garrafeira', 0.55), 'o', -3.6, semente=0)
    s.encosta(leve('com_bancada_radio', 0.6), 'o', 1.1)
    s.encosta('com_sapatos', 's', -2.6)
    s.encosta(leve('com_gondola', 0.55), 'l', 1.4, semente=0)
    for x, z in ((-3.9, 0.3), (3.9, 0.3)):
        s.poe(leve('com_gondola', 0.55), x, z + 0.22, 0, semente=1)
        s.poe(leve('com_gondola', 0.55), x, z - 0.24, 180, semente=0)
    s.encosta('relogio_parede', 's', -3.2, y=2.6)
    s.encosta('violao', 'n', 1.95)
    s.poe(leve('com_banca_tempero', 0.55), -4.9, -2.2, 0)
    s.poe('com_arara', 3.3, -1.75, 0, semente=1)
    s.poe('com_manequim', 4.75, -1.7, 0, semente=1)
    s.encosta('com_peixe_parede', 'o', 1.1, y=2.35)
    s.encosta('com_quadro', 'l', 1.4, y=2.3, semente=0)
    s.teto('carnes_teto', 2.4, -2.6)
    s.encosta('cesto_frutas', 'n', -2.0)
    for x in (-3.8, 0.0, 3.8): s.teto('est_lustre_roda', x, 0.6)
    s.teto('ervas_teto', -1.0, -2.8)
    dep.encosta('estante_aco', 's', -6.2, semente=0)
    dep.encosta('sacos_pilha', 's', -2.2)
    dep.poe('caixote', -6.4, -6.2)
    dep.encosta('barril_deitado', 's', -1.0)
    dep.encosta('prateleira_parede', 'n', -2.0, y=1.5)
    dep.teto('lanterna_teto', -5.4, -7.2)
    dep.teto('com_globo', -2.2, -7.2, cor='TorchGlow', alcance=8, forca=1.8)
    dep.encosta('com_engradado', 'o', -7.4, semente=0)
    dep.encosta('com_engradado', 'o', -7.85, semente=2)
    b = ofi.encosta('bancada_oficina', 'n', 2.0)
    ofi.encosta('est_bancada_sucata', 'n', 5.0, semente=0)
    ofi.encosta('compressor', 's', 1.1)
    ofi.encosta('com_costura', 's', 5.6)
    ofi.teto('luminaria_teto', 3.4, -7.2, 0, cor='TorchGlow', alcance=9, forca=1.9)
    cama(qt, 's', -4.6, casal=True, semente=2, criados=(1,), quadro=False)
    qt.encosta('com_quadro', 's', -4.6, y=1.7, semente=1)
    qt.encosta('com_estante_livros', 'n', -1.6)
    m = qt.encosta('escrivaninha', 'n', 2.75)
    qt.encosta('civ_mapa_ilha', 's', -2.75, y=1.2)
    qt.poe('com_tapete', -3.2, -1.7, 0, semente=2)
    lustra(qt, ((-3.6, -2.4), (3.4, -2.0)))
    mir.poe('telescopio', -5.8, 1.3, 0)
    mir.poe('com_cadeira', -4.6, 1.2, -20, semente=1)
    mir.poe('com_jardineira', 3.0, 0.45, 0, semente=1)
    mir.luz(-3, 2.0, 1.4, 'TorchGlow', 8, 1.2)
    return c


def ferro_velho(o):
    for x, z, g, v in ((-21.8, -10.2, 0, 0), (-19.4, -10.4, 0, 1), (-17.0, -10.2, 0, 2), (-21.6, -4.4, 0, 2), (-19.2, -4.6, 0, 0)): o.poe('est_carro_prensado', x, z, g, semente=v)
    o.poe('est_carro', -21.4, 5.6, 80, semente=4)
    o.poe('p_carcaca_carro', -21.4, 2.2, 95, semente=1)
    for z, i in ((-7.0, 0), (-3.4, 1)): o.poe('est_bancada_sucata', -11.2, z, -90, semente=i)
    o.poe('est_pilha_pneus', -14.6, -12.0, 0, semente=0)
    o.poe('est_pilha_pneus', -13.0, -11.9, 90, semente=1)
    o.poe('est_pilha_pneus', -17.6, 7.4, 40, semente=2)
    o.poe('tambor', -11.0, 0.0, 0, semente=0)
    o.poe('tambor', -11.0, 0.7, 0, semente=2)
    o.poe('bobina_cabo', -12.0, 7.4, 20)

    def guindaste():
        b = bloco('ima')
        with b.frame(-16.0, 0, -1.6):
            b.k.tijolo(-1.1, -0.5, -1.1, 1.1, 0.35, 1.1, 'Concrete')
            b.solido(-1.1, -0.5, -1.1, 1.1, 0.35, 1.1)
            b.solido(-0.5, 0.35, -0.5, 0.5, 7.6, 0.5)
            trelica(b.d, (0, 0.35, 0), (0, 7.6, 0), 0.9, 0.9, 1.05, 'MechaYellow', 0.05, 0.025)
            b.k.tijolo(-0.7, 7.5, -0.7, 0.7, 7.75, 0.7, 'SteelGrayDark')
        g = bloco('lanca')
        with g.frame(-16.0, 7.75, -1.6):
            g.k.tijolo(-0.55, 0.0, -0.9, 0.55, 1.2, 0.7, 'TimberRed')
            g.k.tijolo(-0.45, 0.45, 0.7, 0.45, 1.0, 0.73, 'VisorGlass')
            trelica(g.d, (0, 0.8, 0.6), (0, 1.5, 7.2), 0.7, 0.6, 1.1, 'MechaYellow', 0.045, 0.022)
            g.k.tijolo(-0.6, 0.2, -2.6, 0.6, 1.0, -0.9, 'SteelGrayDark')
            g.d.tube((0, 1.45, 6.6), (0, -2.9, 6.6), 0.025, None, 5, 'ClothBlack')
            g.k.rings([[(math.cos(math.tau * i / 14) * r, y, 6.6 + math.sin(math.tau * i / 14) * r) for i in range(14)] for r, y in ((0.1, -2.7), (0.75, -2.95), (0.8, -3.2), (0.7, -3.3))], lambda i, q: 'ClothRed' if i == 1 else 'SteelGrayDark', (True, True))
            for i in range(5): g.d.rings([[(math.cos(math.tau * q / 9) * r + (i - 2) * 0.24, y, 6.6 + math.sin(math.tau * q / 9) * r + 0.2 * ((i * 7) % 3 - 1)) for q in range(9)] for r, y in ((0.18, -3.31), (0.2, -3.34 - 0.03 * i), (0.05, -3.38 - 0.03 * i))], ('SteelGrayLight', 'Rust', 'MechaYellow')[i % 3], (True, True))
            g.g.blob((0, 1.35, -0.1), 0.12, 'LightBladeRed')
            g.marca('gira', 'lanca', 0, 0, 0, 0, 5.0)
        spot('luz', -14.4, 5.2, 0.6, 0, (13, 1.7, 1.5), 'TorchGlow')
        spot('luz', -19.6, 4.0, -7.4, 0, (11, 1.4, 1.5), 'TorchGlow')
    o.depois.append(guindaste)


def cozinha_fora(o):

    def pergola():
        b = bloco('pergola')
        with b.frame(14.6, 0, -1.4):
            for x in (-4.2, 0.0, 4.2):
                for z in (-3.2, 3.2):
                    b.k.tijolo(x - 0.1, -0.5, z - 0.1, x + 0.1, 2.9, z + 0.1, 'WoodDark')
                    b.solido(x - 0.1, -0.5, z - 0.1, x + 0.1, 2.9, z + 0.1)
            for z in (-3.2, 3.2): b.k.tijolo(-4.9, 2.9, z - 0.09, 4.9, 3.08, z + 0.09, 'WoodDark')
            for i in range(9):
                x = -4.6 + i * 1.15
                b.k.tijolo(x - 0.05, 3.08, -3.9, x + 0.05, 3.22, 3.9, 'PlankLight')
            rng = random.Random(5)
            for i in range(9):
                x = -4.6 + i * 1.15
                jardim.trepadeira(b, [(x, 3.21, -3.8), (x + 0.12, 3.23, -1.2), (x - 0.1, 3.23, 1.3), (x, 3.21, 3.8)], (0, 1, 0), 0.8, semente=i + 2, folhas=15, flor=('BlossomPink', 'BlossomPinkDark')[i % 2])
            for z in (-3.75, 3.75):
                for i in range(4): jardim.cascata(b, -3.4 + i * 2.3, 3.16, z + math.copysign(0.03, z), 0 if z > 0 else 180, 1.5, 0.75, semente=i + (z > 0) * 5)
    o.depois.append(pergola)
    m = o.poe('mesa_longa', 13.4, -1.4, 0)
    o.sobre(m, 'cesto_pao', -0.9, 0.0)
    o.sobre(m, 'garrafas', 0.2, 0.1)
    for u in (-1.5, -0.3, 0.9): o.sobre(m, 'prato', u, -0.3)
    o.poe('banco', 12.4, -0.4, 180)
    o.poe('banco', 14.5, -0.4, 180)
    o.poe('banco', 12.4, -2.4, 0)
    o.poe('banco', 14.5, -2.4, 0)
    o.poe('est_forno_barro', 19.2, -1.6, -90)
    o.poe('pilha_lenha', 18.6, 1.2, -100)
    o.poe('mesa_cozinha', 17.4, -4.0, 180)
    o.poe('est_rede', 12.5, 1.15, 0, semente=1)
    o.poe('fogueira', 15.6, 7.6, 0)
    for a in (20, 110, 200, 290): o.poe('banqueta', 15.6 + dir_(a, 1.7)[0], 7.6 + dir_(a, 1.7)[1], a + 180)
    lampadinhas(o, (10.4, 2.85, -4.6), (18.8, 2.85, 1.8), 13, 0.45, ('HotSpark', 'ClothOrange'), 2, 'TorchGlow', 8, 1.6)
    lampadinhas(o, (10.4, 2.85, 1.8), (18.8, 2.85, -4.6), 13, 0.5, ('HotSpark', 'ClothOrange'), 1, 'TorchGlow', 8, 1.6)


def cataventos(o, lista):
    for i, (x, z, g) in enumerate(lista):
        o.poe('est_cata_vento', x, z, g, livre=False)

        def pas(i=i, x=x, z=z, g=g):
            b = bloco('pas_%d' % i)
            cores = (('ClothRed', 'MechaYellow', 'ClothBlue', 'PaintGreen'), ('LabTeal', 'PlasterCream', 'JumpOrange'), ('MechaYellow', 'ClothRed'))[i % 3]
            with b.frame(x, 4.1, z, g), b.frame(0, 0, 0.46):
                b.k.rings([[(math.cos(math.tau * q / 10) * r, math.sin(math.tau * q / 10) * r, d) for q in range(10)] for r, d in ((0.12, -0.06), (0.12, 0.05), (0.04, 0.09))], 'SteelGrayDark', (True, True))
                for q in range(8):
                    a = math.tau * q / 8
                    u, v = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
                    p = [u * 0.1 + v * 0.04, u * 0.85 + v * 0.24 + Vector((0, 0, 0.08)), u * 0.9 - v * 0.02 - Vector((0, 0, 0.05)), u * 0.1 - v * 0.04]
                    b.k.pol(p, cores[q % len(cores)])
                    b.k.pol([w - Vector((0, 0, 0.012)) for w in p[::-1]], cores[q % len(cores)])
                b.marca('gira', 'pas_%d' % i, 0, 0, 0, 0, 70.0 + 25 * i, 1.0)
        o.depois.append(pas)


def pneus_canteiro(o, pts):
    def faz():
        for i, (x, z, r) in enumerate(pts):
            b = bloco('pneus_%d' % round(x / 14))
            with b.frame(x, 0, z):
                cor = ('ClothRed', 'MechaYellow', 'ClothBlue', 'EyeWhite', 'PaintGreen')[i % 5]
                b.k.rings([circulo(q, 14, 0, y, False) for q, y in ((r * 0.62, 0.02), (r, 0.0), (r * 1.04, 0.14), (r, 0.3), (r * 0.62, 0.3), (r * 0.6, 0.22))], cor, (False, True))
                b.k.pol([(u, 0.23, w) for u, _, w in circulo(r * 0.62, 14, 0, 0, False)], 'Soil')
                b.solido(-r * 0.75, 0, -r * 0.75, r * 0.75, 0.3, r * 0.75)
                jardim.flores(b, [(math.cos(q * 2.4) * r * 0.27 * math.sqrt(q), 0.23, math.sin(q * 2.4) * r * 0.27 * math.sqrt(q)) for q in range(4)], (('margarida', 'geranio'), ('rosa', 'geranio'), ('tulipa', 'margarida'))[i % 3], s=0.95, semente=i)
                for q in range(4): jardim.forracao(b, math.cos(q * 1.57 + 0.7) * r * 0.34, 0.225, math.sin(q * 1.57 + 0.7) * r * 0.34, 0.16, semente=q + i, n=6)
    o.depois.append(faz)


def marcos(o, raio=25.0, abertura=9):
    def faz():
        for k in range(18):
            a = k * 20
            if min(a, 360 - a) < abertura: continue
            x, z = dir_(a, raio)
            b = bloco('marcos_%d' % (k // 3))
            with b.frame(x, 0, z, a + 90):
                b.d.tube((0, -0.4, 0), (0, 2.7, 0), 0.05, 0.035, 6, 'WoodLight', (True, True))
                b.d.blob((0, 2.74, 0), 0.08, 'MechaYellow')
                cor = ('ClothRed', 'MechaYellow', 'ClothBlue', 'PaintGreen', 'ClothOrange')[k % 5]
                for s in (-1, 1): b.d.pol([(0.04, 2.6, s * 0.008), (0.75, 2.36, s * 0.008), (0.04, 2.1, s * 0.008)][::s], cor)
                b.solido(-0.06, -0.4, -0.06, 0.06, 2.7, 0.06)
    o.depois.append(faz)


def arco_entrada(o):
    def faz():
        b = bloco('entrada')
        with b.frame(0, 0, 22.4):
            for s in (-1, 1):
                x = s * 4.6
                for i in range(6):
                    b.k.rings([[(x + u, y, w) for u, _, w in circulo(q, 12, 0, 0, False)] for q, y in ((0.3, 0.02 + i * 0.27), (0.48, 0.0 + i * 0.27), (0.5, 0.13 + i * 0.27), (0.48, 0.265 + i * 0.27), (0.3, 0.255 + i * 0.27))], ('ClothRed', 'MechaYellow', 'ClothBlue')[i % 3], (True, True))
                b.k.tube((x, 1.4, 0), (x, 4.5, 0), 0.13, 0.11, 8, 'WoodDark', (True, True))
                b.solido(x - 0.42, 0, -0.42, x + 0.42, 1.65, 0.42)
                b.solido(x - 0.13, 1.6, -0.13, x + 0.13, 4.5, 0.13)
                for y in (3.1, 3.7): b.k.rings([[(x + math.cos(math.tau * i / 14) * r, y + math.sin(math.tau * i / 14) * r, d) for i in range(14)] for r, d in ((0.26, 0.14), (0.24, 0.17), (0.08, 0.21))], 'SteelGrayLight', (True, True))
            b.k.viga((-5.2, 4.45, 0), (5.2, 4.45, 0), 0.2, 0.22, 'WoodDark', 0)
            pts = [(-3.6, 3.35), (3.6, 3.45), (3.5, 4.25), (-3.5, 4.3)]
            b.k.rings([[(x, y, z) for x, y in pts] for z in (-0.06, 0.06)], 'PlankLight', (True, True))
            for g in (0, 180):
                with b.frame(0, 0, 0, g):
                    escrita(b, 'POSTO DO ZÉ' if g == 0 else 'VOLTE SEMPRE', 0, 3.94, 0.075, 0, 0.44, 'TimberRed', 'd', 6.4)
                    escrita(b, 'COMPRO · VENDO · TROCO · CONSERTO' if g == 0 else 'O ZÉ AGRADECE', 0, 3.55, 0.075, 0, 0.18, 'ClothNavy', 'd', 6.2)
            for x in (-3.0, 3.0): b.d.tube((x, 4.4, 0), (x, 4.24, 0), 0.02, None, 5, 'ClothBlack')
        for s in (-1, 1): spot('luz', s * 3.0, 3.0, 24.2, 0, (9, 1.6, 1.5), 'TorchGlow')
    o.depois.append(faz)


@lugar
def posto_ze():
    o = Obra('posto_ze', 'ILHA/', 'Posto do Zé')
    sitio(o, 'nivelado', 25, 12)
    casa_ = armazem(o)
    chao = Chao(o, raio=3.0)
    chao.rua([(0, 26.8), (0, 10)], 6, 'estrada_terra')
    chao.portao(0, 25.4, 0, 6)
    chao.praca((0, 7.2, 8.8), 'terra', nome='largo')
    chao.trilha([(0, -2.7), (0, 1.0)], 4.6, solta=(0,))
    chao.praca((-23.4, -10.4, -13.0, 8.4), 'brita', raio=1.5, nome='patio da sucata')
    chao.trilha([(-6.4, 4.4), (-12.6, 2.6)], 3.2)
    chao.praca((14.6, -1.4, 6.4), 'tijolo', nome='terreiro da cozinha')
    chao.trilha([(7.2, 4.4), (12.0, 0.6)], 2.2)
    chao.liga(casa_, 'bancada', 'l', piso='terra', via=[(9.6, -16.4), (11.4, -12.6)], ate=(13.6, -6.6))
    chao.trilha([(4.0, 12.4), (15.4, 7.6)], 1.8, solta=(1,))
    ferro_velho(o)
    cozinha_fora(o)
    arco_entrada(o)
    marcos(o)
    cataventos(o, ((-8.8, 13.4, 20), (9.4, 13.8, -20), (-9.4, -15.4, 60), (20.4, 9.4, -60)))
    o.poe('est_galo_sucata', -5.4, 15.8, 150)
    o.poe('est_robo_sucata', 5.6, 16.0, 25)
    tapume(o, [(-24.4, 9.4), (-24.6, -2), (-22.6, -14.2), (-14.6, -20.2)], 'cerca_o', ('TimberRed', 'PlankLight', 'LabTeal', 'MechaYellow'), 1.7)
    tapume(o, [(14.6, -20.2), (22.0, -13.4), (24.6, -5.0)], 'cerca_l', ('LabTeal', 'PlankLight', 'JumpOrange', 'PlasterCream'), 1.7)
    tapume(o, [(-10.6, 9.0), (-23.4, 9.4)], 'cerca_o', ('MechaYellow', 'PlankLight', 'TimberRed'), 1.3)
    o.depois.append(lambda: [bloco('cerca_o').k.tijolo(x - 0.06, -0.4, 9.18, x + 0.06, 2.2, 9.3, 'WoodDark') for x in (-15.7, -13.3)])
    placa(o, -14.5, 1.62, 9.31, 0, 'FERRO-VELHO', 3.2, 0.85, sub='TUDO TEM CONSERTO', fundo='PlankLight', letra='TimberRed')
    pneus_canteiro(o, [(-3.6, 21.2, 0.42), (3.6, 21.2, 0.42), (-3.6, 19.2, 0.38), (3.6, 19.2, 0.38), (-8.8, 0.6, 0.5), (8.9, 0.4, 0.5), (9.4, 5.6, 0.42), (-8.6, 4.2, 0.42), (20.4, 4.4, 0.5)])
    lampadinhas(o, (-4.6, 4.4, 22.4), (-7.25, 5.2, -6.35), 15, 1.0, ('HotSpark', 'ClothOrange', 'PlasterCream', 'LumeCyan'), 2, 'TorchGlow', 9, 1.5)
    lampadinhas(o, (4.6, 4.4, 22.4), (7.25, 5.2, -6.35), 15, 1.0, ('HotSpark', 'ClothOrange', 'PlasterCream', 'LumeCyan'), 2, 'TorchGlow', 9, 1.5)
    lampadinhas(o, (-4.6, 4.3, 22.4), (-8.8, 3.9, 13.4), 6, 0.5, ('HotSpark', 'LumeCyan'), 1, 'TorchGlow', 8, 1.2)
    lampadinhas(o, (4.6, 4.3, 22.4), (9.4, 3.9, 13.8), 6, 0.5, ('HotSpark', 'LumeCyan'), 1, 'TorchGlow', 8, 1.2)
    for x, z in ((-8.8, 12.2), (7.9, 7.4), (-9.6, -2.6), (3.4, 14.8), (18.0, 5.4)): o.poe('p_poste_praca', x, z)
    for x, y, z in ((0.0, 4.4, 7.0), (0.0, 4.4, 12.5), (-13.4, 3.6, 3.4), (-13.6, 3.6, -7.6), (14.6, 2.7, -1.4), (17.4, 2.7, -1.6)): o.ponto(None, 'luz', 'TorchGlow', x, y, z, 0, 13, 2.2, 1.5)
    o.poe('banco_cidade', -6.6, 8.6, 110)
    o.poe('banco_cidade', 6.6, 9.4, -110, semente=1)
    o.poe('com_banca_fruta', 9.9, 9.6, -110, semente=1)
    o.poe('varal_roupa', 11.6, -13.4, 20)
    o.poe('com_caixa_dagua', 9.4, -17.0)
    o.poe('mastro_bandeira', -9.6, 18.4, 90)
    for x, z, i in ((19.6, 14.4, 0), (-16.4, 16.4, 1), (17.6, -10.2, 2)): o.poe('p_arvore_rua', x, z, i * 80, semente=i)
    for x, z, i in ((-19.8, 14.6, 1), (12.4, 19.2, 0), (22.2, 1.6, 3)): o.poe('p_coqueiro', x, z, i * 77, semente=i)
    o.ponto(None, 'som', 'FireCrackle', 19.2, 1.0, -1.6, 0, 12, 0.4)
    mato(o, [(-14.2, 17.4), (10.6, 17.2), (19.0, 11.2), (-12.6, -17.6), (13.4, -17.4), (22.4, -2.4), (-7.0, 20.4)])
    flores(o, [(-8.7, 7.4), (8.8, 11.6), (-6.8, 13.2), (7.4, 18.6), (9.0, -4.0)])
    o.vistas += [('chegada', (3, 1.8, 34), (0, 3.4, 0), 20), ('largo', (-3.4, 1.75, 11.0), (3.0, 2.2, -5), 15), ('trocador', (1.6, 1.8, 7.6), (4.2, 1.4, -2), 17), ('longe', (38, 7, 34), (0, 3, -2), 30), ('sucata', (-13.0, 1.8, 7.0), (-20, 2.6, -10), 15), ('cozinha', (9.4, 1.75, 2.6), (16.4, 1.4, -2.6), 15), ('mirante', (-6.2, 6.0, -6.6), (3, 2.0, 12), 15)]
    o.termina()


roda_lugares()
