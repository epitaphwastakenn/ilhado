from LUGAR_ilha_mato_kit import *


def estaca(b, x, z, rumo_):
    a = math.radians(rumo_)
    b.k.tube((x - math.sin(a) * 0.14, -0.3, z - math.cos(a) * 0.14), (x + math.sin(a) * 0.06, 0.3, z + math.cos(a) * 0.06), 0.035, 0.045, 7, 'BarkDark')
    b.d.torneia([(0.045, 0.14), (0.065, 0.16), (0.065, 0.2), (0.045, 0.22)], 'Rope', 8, (x, 0, z))


def lona(o, cantos_, cor='Tarp', postes=(2, 3), cai=0.35, nome='lona', n=6):
    def faz():
        b = bloco(nome)
        a, c, d, e = [Vector(q) for q in cantos_]
        pt = lambda u, v: a.lerp(c, u).lerp(e.lerp(d, u), v) - Vector((0, cai * math.sin(math.pi * u) * math.sin(math.pi * v), 0))
        for i in range(n):
            for j in range(n):
                q = [pt(i / n, j / n), pt((i + 1) / n, j / n), pt((i + 1) / n, (j + 1) / n), pt(i / n, (j + 1) / n)]
                b.k.pol(q[::-1], cor)
                b.k.pol([p - Vector((0, 0.03, 0)) for p in q], cor)
        for i in postes:
            p = (a, c, d, e)[i]
            b.k.tube((p.x, -0.3, p.z), (p.x, p.y + 0.12, p.z), 0.055, 0.045, 7, 'BarkDark', solid=True)
        casca_grossa(b, (a, c, d, e), 0.08)
    o.depois.append(faz)


@predio
def abrigo_a():
    o = Obra('abrigo_a', 'ILHA/')
    c = o.corpo('onibus', 0, -2.6, 12, fora='m_onibus', te=0.14, moderno=True, alto=True)
    y = 0.16
    quarto = c.sala('fundo', -5.8, -1.3, -1.55, 1.55, y, 2.7, piso='grade', parede='m_onibus_dentro', teto='SteelGrayLight', laje=0.3, cobre=0.14)
    sala = c.sala('frente', -1.05, 5.8, -1.55, 1.55, y, 2.7, piso='grade', parede='m_onibus_dentro', teto='SteelGrayLight', laje=0.3, cobre=0.14)
    v = y + 2.84 + 0.12
    alto = c.sala('teto', -5.0, 1.4, -1.69, 1.69, v, ceu=True, piso='tabua', laje=0.12)
    c.escada('fora', 'teto', -3.4, -1.69 - 4.8, 'n', 1.5, material='madeira', guarda='madeira')
    c.guardas.append(('madeira', [[(-2.4, v, -1.6), (1.3, v, -1.6), (1.3, v, 1.6), (-4.9, v, 1.6), (-4.9, v, -1.6), (-4.4, v, -1.6)]]))
    c.abre('fundo', 'frente', 'l', -0.5, 1.25, 2.45, tipo='vao')
    c.abre('frente', 'fora', 'l', 0.0, 1.9, 2.45, tipo='vao')
    c.abre('frente', 'fora', 'n', 1.3, 1.6, 2.45, tipo='vao')
    c.janela('fundo', 's', -2.0, 0.9, 0.9, 1.1)

    def carcaca(b):
        x0, x1, z0, z1, h = -5.94, 5.94, -1.69, 1.69, y + 2.84
        for z in (z0, z1):
            for yy, cor in ((0.04, 'MechaYellow'), (h - 0.04, 'MechaYellow')): b.k.path([(x0 + 0.02, yy, z), (x1 - 0.02, yy, z)], 0.17, 8, cor, (True, True), False)
        for x in (x0, x1):
            for z in (z0, z1): b.k.path([(x, 0.0, z), (x, h, z)], 0.15, 8, 'MechaYellow', (True, True), False)
        for a0, a1, y0 in ((x0 + 0.15, 0.36, 0.2), (0.36, 2.24, 2.78), (2.24, x1 - 0.15, 0.2)): b.k.tijolo(a0, y0, z1, a1, h - 0.18, z1 + 0.05, 'MetalDark', sem='t')
        for yy in (0.75, 2.2):
            for a0, a1 in ((x0 + 0.1, 0.3), (2.3, x1 - 0.1)): b.k.tube((a0, yy, z1 + 0.13), (a1, yy, z1 + 0.13), 0.09, sides=8, color='MetalDark')
        for i in range(10):
            x = x0 + 0.5 + i * 1.2
            if not 0.2 < x < 2.4: b.d.tijolo(x - 0.05, 0.3, z1 + 0.05, x + 0.05, h - 0.3, z1 + 0.14, 'SteelGrayDark', sem='t')
        for x in (-4.3, 4.3):
            b.k.tube((x, 0.4, z1 + 0.42), (x, 2.5, z1 + 0.42), 0.1, None, 8, 'Rust')
            b.k.blob((x, 1.45, z1 + 0.42), 0.27, 'SteelGrayDark', 1)
            for yy in (0.16, 2.2):
                with b.frame(x, yy, z1 + 0.46):
                    b.k.rings([[(math.cos(math.tau * i / 16) * q, k, math.sin(math.tau * i / 16) * q) for i in range(16)] for q, k in ((0.34, 0.05), (0.54, 0.0), (0.6, 0.07), (0.6, 0.33), (0.54, 0.4), (0.34, 0.35))], 'Rubber', (True, True))
                    b.k.tube((0, -0.02, 0), (0, 0.42, 0), 0.23, None, 10, 'SteelGrayLight')
                    b.casco([(math.cos(math.tau * i / 8) * 0.58, k, math.sin(math.tau * i / 8) * 0.58) for i in range(8) for k in (0, 0.4)])
        b.k.tube((-3.3, 1.45, z1 + 0.3), (0.2, 1.45, z1 + 0.3), 0.075, None, 7, 'SteelGrayLight')
        for x in (-3.0, -1.4, 0.0): b.k.tijolo(x - 0.04, 1.37, z1 + 0.04, x + 0.04, 1.53, z1 + 0.32, 'Rust')
        b.k.tube((2.4, 0.5, z1 + 0.18), (5.3, 0.5, z1 + 0.18), 0.07, None, 7, 'Rust')
        b.k.tube((2.7, 1.9, z1 + 0.3), (3.6, 1.9, z1 + 0.3), 0.27, None, 10, 'SteelGrayDark')
        for i in range(9): b.d.tijolo(x0 + 0.7 + i * 1.32, 0.2, z0 - 0.035, x0 + 0.76 + i * 1.32, h - 0.15, z0, 'PlasterCream', sem='f') if not -4.4 < x0 + 0.73 + i * 1.32 < -0.9 else None
        b.k.tijolo(3.2, 1.0, z0 - 0.12, 4.1, 1.9, z0, 'SteelGrayDark', sem='f')
        b.k.tijolo(-0.4, 2.1, z0 - 0.045, 5.6, 2.68, z0 - 0.036, 'EyeWhite', sem='f')
        escrita(b, 'VIAÇÃO COQUEIRO', 2.6, 2.39, z0 - 0.055, 180, 0.36, 'TimberRed')
        for p, q in (((x1 + 0.06, 0.15, -1.1), (x1 + 0.06, 0.15, 1.1)), ((x1 + 0.06, 2.68, -1.1), (x1 + 0.06, 2.68, 1.1)), ((x1 + 0.06, 0.15, -1.08), (x1 + 0.06, 2.68, -1.08)), ((x1 + 0.06, 0.15, 1.08), (x1 + 0.06, 2.68, 1.08))): b.k.path([p, q], 0.085, 6, 'Rubber', (True, True), False)
        for v in ([(2.62, 1.02), (2.62, 0.35), (2.25, 1.02)], [(2.62, -1.02), (2.25, -1.02), (2.62, -0.5)]): dupla(b.k, [(x1 + 0.06, yy, z) for yy, z in v], 'Glass')
        for yy in (0.45, 2.45):
            b.k.tube((x1, yy, 1.4), (x1 + 0.1, yy, 1.4), 0.2, None, 12, 'SteelGrayLight')
            b.k.tube((x1 + 0.1, yy, 1.4), (x1 + 0.13, yy, 1.4), 0.15, None, 12, 'EyeWhite')
            b.k.tube((x0 - 0.05, yy, 1.35), (x0, yy, 1.35), 0.14, None, 8, 'ClothRed')
        b.k.path([(x1 + 0.2, 0.1, z1 + 0.02), (x1 + 0.2, 2.9, z1 + 0.02)], 0.13, 7, 'SteelGrayLight', (True, True), False)
        with b.frame(x1 + 0.03, 1.45, -1.42, 90, 0, 90):
            b.k.tijolo(-1.0, -0.17, 0, 1.0, 0.17, 0.05, 'Black')
            escrita(b, '12 CENTRO', 0, 0, 0.06, 0, 0.2, 'BlossomYellow', 'g')
        for i in range(5):
            x = (-4.2, 2.0, 3.05, 4.1, 5.15)[i]
            b.k.quad((x - 0.4, y + 2.68, -0.9), (x + 0.4, y + 2.68, -0.9), (x + 0.4, y + 2.68, 0.9), (x - 0.4, y + 2.68, 0.9), 'SteelGrayDark')
            b.g.quad((x - 0.34, y + 2.67, -0.84), (x + 0.34, y + 2.67, -0.84), (x + 0.34, y + 2.67, 0.84), (x - 0.34, y + 2.67, 0.84), 'Flash')
            if i: b.k.tijolo(x - 0.4, h, -0.9, x + 0.4, h + 0.03, 0.9, 'VisorGlass', sem='b')
        for x, s in ((2.12, 1), (0.48, -1)): dupla(b.k, [(x, 2.6, z1 + 0.2), (x + s * 0.5, 2.6, z1 + 0.24), (x + s * 0.42, 0.4, z1 + 0.34), (x + s * 0.05, 0.4, z1 + 0.24)], 'ClothRed', 'ClothBrown')
    depois(c, carcaca)
    quarto.canto('mato_catre', 'so', 's', semente=1)
    quarto.poe('mato_catre', -3.9, -0.5, 0, semente=2)
    quarto.luz(-3.4, 2.0, 0.2, 'TorchGlow', 7, 1.4)
    quarto.caixa_saque('roupas', 'n', -3.0)
    sala.poe('mesa_pequena', 0.95, -1.12)
    sala.encosta('estante_potes', 's', 2.7)
    sala.poe('poltrona', 3.95, -0.95, -20)
    sala.encosta('caixote_aberto', 'n', 3.0)
    sala.luz(2.2, 2.2, 0, 'TorchGlow', 8, 1.5)
    sala.saque(1.9, 0.0, 'Kitchen')
    sala.saque(4.4, 0.4, 'Camp')
    quarto.saque(-2.6, 0.2, 'Camp')
    alto.poe('sacos_areia', -1.0, 1.1, 0)
    alto.poe('com_cadeira', -3.0, 0.6, 150)
    alto.saque(-0.6, -0.6, 'Hunting')
    lona(o, ((-3.0, 2.98, 0.0), (2.7, 2.98, -1.2), (3.6, 2.4, 3.6), (-2.1, 2.4, 4.8)), 'ClothOrange')
    m = o.poe('mesa_taverna', -1.3, 2.7, -12)
    posta(o, m, (('lampiao', -0.6, 0.1), ('vasilha', 0.3, 0), ('garrafas', 0.65, -0.2)))
    o.poe('banco', -1.1, 3.6, -12)
    coloca(o, ('mato_recados', -5.8, 5.6, 30, {'semente': 0}), ('mato_chuva', 9.6, -2.4, 10, {'semente': 0}), ('varal', -9.4, 1.6, 70), ('mato_pneus', 10.6, 3.2, 0, {'semente': 0}), ('p_carcaca_carro', -10.6, -5.6, 30, {'semente': 1}), ('p_arvore_rua', 8.4, -9.8, 0, {'semente': 0}), ('p_arvore_rua', -6.4, -12.2, 0, {'semente': 2}), ('mato_bananeira', 2.4, -10.4, 0), ('sacos_areia', -7.8, 8.0, -35), ('sacos_areia', -9.6, 6.6, -45), ('barricada', -2.2, 12.4, -10), ('com_engradado', 3.4, 1.4, 20), ('gerador', 4.6, -7.4, 12), ('mato_roupas', -7.4, -5.0, 0, {'semente': 1}))
    o.caixa(None, 'ferramentas', 8.6, 0.8, -70)
    o.caixa(None, 'mercado', -6.6, 3.4, 110)
    o.poe('fogueira_panela', 1.6, 7.2)
    bancos_de_tora(o, 1.6, 7.2, 2.0, (60, 180, 300))
    clareira(o, 0.6, 5.6, 6.6, 4.6, 'Dirt', 11)
    horta_simples(o, -9.0, -1.8, 20)
    for q in ((4.0, 5.2), (-3.4, 6.8), (6.4, 5.4), (-7.6, -2.8), (3.4, 9.6), (9.0, -5.0)): achado(o, 'Camp', *q)
    poste(o, -4.8, 9.4, 0, False)
    placas_no_poste(o, 4.4, 11.6, -14, (('PONTO FINAL', 'BlossomYellow', 'Black', 0), ('AQUI AINDA MORA GENTE', 'PlankLight', 'WoodDark', 5)))
    mato(o, (-3.0, -7.4, 1.0), (6.8, -8.0, 1.0), (11.8, -0.4, 0.9), (-11.6, 4.4, 0.9), (-1.0, 11.4, 0.8))
    sitio(o, 'nivelado')
    portao(o, 1.4, 13.4, 0, 4)
    o.vistas += [('chegada', (10, 1.8, 11.5), (0, 1.4, -2)), ('longe', (-24, 5, 40), (0, 2, 0)), ('chassi', (7.5, 1.8, -10.5), (0, 1.4, -3))]
    o.termina()


def horta_simples(o, x, z, yaw=0, w=3.0, d=2.0):
    def faz():
        b, rng = bloco('horta'), random.Random(round(x * 3 + z))
        with b.frame(x, 0, z, yaw):
            for s in (-1, 1):
                b.k.tijolo(-w / 2, -0.1, s * d / 2 - 0.06, w / 2, 0.24, s * d / 2 + 0.06, 'PlankDark', sem='b')
                b.k.tijolo(s * w / 2 - 0.06, -0.1, -d / 2 + 0.06, s * w / 2 + 0.06, 0.24, d / 2 - 0.06, 'PlankDark', sem='btf')
            b.k.quad((-w / 2 + 0.06, 0.17, -d / 2 + 0.06), (-w / 2 + 0.06, 0.17, d / 2 - 0.06), (w / 2 - 0.06, 0.17, d / 2 - 0.06), (w / 2 - 0.06, 0.17, -d / 2 + 0.06), 'Soil')
            b.solido(-w / 2, -0.1, -d / 2, w / 2, 0.2, d / 2)
            for i in range(12):
                u, v, g = -w / 2 + 0.4 + (i % 4) * (w - 0.8) / 3, -d / 2 + 0.4 + (i // 4) * (d - 0.8) / 2, i // 4
                verde.forracao(b, u, 0.16, v, (0.34, 0.26, 0.3)[g], (('CropGreen', 'JungleLeafLight'), ('JungleLeafLight', 'LeafMid'), ('LeafMid', 'JungleGrassDark'))[g], semente=i + round(x), n=11)
                if g == 1:
                    for q in range(2): verde.fruta(b, u + (q - 0.5) * 0.12, 0.27, v + 0.08, 'tomate', 0.045)
    o.depois.append(faz)


@predio
def abrigo_b():
    o = Obra('abrigo_b', 'ILHA/')
    y, a2 = 4.4, 7.55
    w = o.corpo('estrado', 0, 0, fora='m_estrado', te=0.2, alto=True, moderno=True)
    grande = w.sala('estrado', -4.6, 4.6, -7.1, 4.4, y, ceu=True, piso='tabua', laje=0.33)
    w.sala('ponte_o', -8.6, -4.6, 1.2, 2.8, y, ceu=True, piso='tabua', laje=0.18)
    oeste = w.sala('posto_o', -12.2, -8.6, -0.4, 4.2, y, ceu=True, piso='tabua', laje=0.33)
    w.sala('ponte_l', 4.6, 8.6, -4.6, -3.0, y, ceu=True, piso='tabua', laje=0.18)
    leste = w.sala('posto_l', 8.6, 12.2, -5.8, -0.9, y, ceu=True, piso='tabua', laje=0.33)
    gavea = w.sala('gavea', -4.4, 2.3, -6.9, -2.5, a2, ceu=True, piso='tabua', laje=0.25)
    w.sala('chega', 2.3, 4.5, -6.9, -1.7, a2, ceu=True, piso='tabua', laje=0.25)
    w.escada('fora', 'estrado', -2.2, 4.4 + 6.9, 's', 1.7, material='madeira', guarda='madeira')
    w.escada('fora', 'posto_l', 10.4, -0.9 + 6.9, 's', 1.5, material='madeira', guarda='madeira')
    w.escada('estrado', 'chega', 3.6, -1.7 + 4.8, 's', 1.5, material='madeira', guarda='madeira')
    g = lambda *p: w.guardas.append(('madeira', [[(u, h, v) for u, h, v in p]]))
    g((-1.2, y, 4.3), (4.5, y, 4.3), (4.5, y, -3.1))
    g((-3.2, y, 4.3), (-4.5, y, 4.3), (-4.5, y, 2.7))
    g((-8.7, y, 2.7), (-8.7, y, 4.1), (-12.1, y, 4.1), (-12.1, y, -0.3), (-8.7, y, -0.3), (-8.7, y, 1.3))
    g((-4.5, y, 1.3), (-4.5, y, -7.0), (4.5, y, -7.0), (4.5, y, -4.5))
    g((8.7, y, -4.5), (8.7, y, -5.7), (12.1, y, -5.7), (12.1, y, -1.0), (11.25, y, -1.0))
    g((8.7, y, -3.1), (8.7, y, -1.0), (9.55, y, -1.0))
    g((2.75, a2, -1.8), (2.2, a2, -1.8), (2.2, a2, -2.6), (-4.3, a2, -2.6), (-4.3, a2, -6.8), (4.4, a2, -6.8), (4.4, a2, -1.8))
    c = o.corpo('casa', -1.0, -4.7, fora=[(y + 1.0, 'm_ripa_mar'), (None, 'm_tabua')], te=0.2, alto=True, moderno=True)
    casa = c.sala('casa', -3.0, 3.0, -1.95, 1.95, y + 0.05, 2.65, piso='tabua', parede='m_tabua', teto='PlankDark', laje=0.05, cobre=0.14)
    c.porta('casa', 'fora', 'n', 1.6, 1.3, 2.4)
    c.janela('casa', 'n', -1.2, 1.7, 1.2, 0.95)
    c.janela('casa', 'o', 0, 1.8, 1.2, 0.95)
    c.janela('casa', 's', 0.2, 2.2, 1.2, 0.95)
    c.porta('casa', 'fora', 'l', 0.6, 1.25, 2.4)
    pinta_portas(c, 'TimberRed', 'PlankDark')
    casa.canto('mato_catre', 'so', 's', semente=0)
    casa.poe('mato_catre', -1.35, -0.9, 0, semente=3)
    casa.encosta('com_estante_livros', 's', 2.4)
    casa.encosta('mesa_pequena', 'n', -2.5)
    casa.encosta('com_quadro', 'n', 0.35, y=1.5, semente=3)
    casa.poe('com_tapete', 1.2, 0.2, 0, semente=1)
    casa.teto('lanterna_teto', 0.6, 0)
    casa.caixa_saque('roupas', 'n', -1.35)
    casa.saque(0.4, -0.6, 'Bedroom')
    arvorona(o, 0.2, 0.4, 12.5, 0.95, ((-3.6, 11.4, 2.6, 3.0), (3.8, 11.9, 2.0, 3.1), (0.2, 13.8, -0.6, 3.4), (-4.4, 12.0, -3.4, 2.7), (4.4, 12.4, -3.6, 2.8)), semente=3)
    arvorona(o, -11.0, 1.8, 9.6, 0.55, ((-11.0, 10.4, 1.8, 2.6), (-12.6, 9.0, 3.2, 1.8), (-8.4, 9.2, 0.0, 1.9)), semente=5)
    arvorona(o, 11.0, -4.4, 9.8, 0.6, ((11.0, 10.6, -4.4, 2.6), (12.8, 9.0, -2.8, 1.8), (9.2, 9.4, -6.0, 1.9)), semente=8)
    estacas(o, [(-4.2, 4.0), (4.2, 4.0), (-4.2, -6.7), (4.2, -6.7), (-4.2, -1.4), (4.2, -1.4), (-11.8, 3.8), (-8.9, 0.0), (-8.9, 3.8), (-11.8, 0.0), (8.9, -5.4), (11.9, -1.2), (8.9, -1.2)], y - 0.3, -0.4, 0.16)

    def cordas():
        b = bloco('cordas')
        for x0, x1, z0, z1 in ((-8.6, -4.6, 1.2, 2.8), (4.6, 8.6, -4.6, -3.0)):
            for z in (z0 + 0.1, z1 - 0.1):
                a, d = (x0 + 0.05, x1 - 0.05)
                onde = lambda t, h, cai: (a + (d - a) * t, y + h - cai * math.sin(math.pi * t), z)
                for h, cai in ((0.98, 0.16), (0.52, 0.12)):
                    b.k.path([onde(i / 10, h, cai) for i in range(11)], 0.04 if h > 0.9 else 0.028, 7, 'Rope', (True, True), False)
                    for x, s in ((a, -1), (d, 1)):
                        b.k.tube((x + s * 0.12, y + h, z), (x - s * 0.02, y + h, z), 0.022, sides=8, color='MetalDark')
                        b.k.tube((x + s * 0.03, y + h, z), (x - s * 0.05, y + h - 0.01, z), 0.055 if h > 0.9 else 0.042, sides=10, color='MetalDark')
                for i in range(1, 10): b.d.tube((onde(i / 10, 0, 0)[0], y - 0.05, z), onde(i / 10, 0.98, 0.16), 0.018, None, 5, 'Rope', (False, False), False)
                b.solido(x0, y, z - 0.05, x1, y + 0.95, z + 0.05)
        for s in (-1, 1): b.d.tube((-6.6 + s * 0.35, 0.62, 2.0), (-6.6 + s * 0.35, y - 0.2, 2.0), 0.02, None, 4, 'Rope', (False, False), False)
        b.k.tijolo(-7.1, 0.55, 1.8, -6.1, 0.62, 2.2, 'PlankLight')
        lampadas = [(-4.4, y + 2.6, 4.2), (0.2, y + 3.3, 0.4), (4.4, y + 2.6, 4.2)]
        for p, q in zip(lampadas, lampadas[1:]):
            p, q = Vector(p), Vector(q)
            pts = [p.lerp(q, i / 8) - Vector((0, 0.7 * math.sin(math.pi * i / 8), 0)) for i in range(9)]
            b.d.path(pts, 0.014, 4, 'Black', (False, False), False)
            for i in (1, 3, 5, 7): b.g.blob(pts[i] - Vector((0, 0.12, 0)), 0.09, 'TorchGlow', 0)
        for x in (-4.4, 4.4): b.k.tube((x, y, 4.2), (x, y + 2.65, 4.2), 0.045, None, 6, 'BarkDark')
        luz(b, 0.0, y + 2.4, 2.4, 'TorchGlow', 11, 1.9)
        for i, (x, z, cor) in enumerate(((-4.2, -6.6, 'ClothRed'), (4.2, -6.6, 'BlossomYellow'))):
            b.k.tube((x, a2, z), (x, a2 + 3.0, z), 0.05, 0.035, 6, 'BarkDark')
            dupla(b.k, [(x, a2 + 2.95, z), (x, a2 + 2.2, z), (x + (1.0 if i == 0 else -1.0), a2 + 2.6, z + 0.12)], cor)
    o.depois.append(cordas)
    grande.poe('mesa_redonda', -2.9, 0.6)
    grande.poe('banqueta', -3.8, 0.3)
    grande.poe('banqueta', -2.6, -0.4)
    grande.poe('banqueta', -2.4, 1.7)
    grande.saque(1.8, 3.4, 'Camp')
    grande.saque(-3.8, -1.6, 'Camp')
    oeste.poe('mato_varas', -11.4, 3.2, 90)
    oeste.saque(-9.4, 0.5, 'Camp')
    oeste.luz(-10.2, 2.4, 2.4, 'TorchGlow', 8, 1.4)
    o.caixa(oeste, 'mercado', -11.4, 0.4, 0)
    leste.poe('mato_catre', 11.68, -2.55, 0, semente=2)
    leste.saque(10.0, -2.4, 'Camp')
    leste.luz(10.2, 2.4, -2.4, 'TorchGlow', 8, 1.4)
    gavea.poe('telescopio', -2.6, -5.4, 200)
    gavea.poe('com_cadeira', -0.6, -5.8, 0)
    gavea.saque(0.8, -4.2, 'Hunting')
    gavea.luz(-1.2, 2.2, -4.6, 'TorchGlow', 9, 1.3)
    o.caixa(None, 'ferramentas', 2.4, -5.2, 0)
    coloca(o, ('bancada_carpinteiro', -0.4, -5.6, 0), ('serra_tronco', -3.0, -3.4, 40), ('pilha_lenha', 2.6, -1.8, 90), ('mato_chuva', 6.6, 5.2, 0, {'semente': 1}), ('mato_galinheiro', -9.4, -6.4, 30), ('varal', 6.4, -9.4, 10), ('barril', 3.6, 2.4), ('mato_recados', -6.8, 7.6, 25, {'semente': 1}))
    horta_simples(o, 8.6, 8.6, -25)
    horta_simples(o, -8.8, 9.8, 15, 2.6, 1.8)
    o.poe('fogueira_panela', 2.6, 8.4)
    bancos_de_tora(o, 2.6, 8.4, 2.0, (30, 150, 270))
    clareira(o, 2.6, 8.4, 3.2, 3.0, 'Dirt', 12)
    clareira(o, -0.6, -2.4, 4.6, 5.0, 'Dirt', 13)
    for q in ((5.4, 7.6), (-4.8, 6.0), (0.8, -3.6), (-6.4, -3.4)): achado(o, 'Camp', *q)
    poste(o, -4.4, 12.0, 0, False)
    placas_no_poste(o, 3.2, 13.0, -10, (('REFÚGIO DA MATA', 'PaintGreen', 'EyeWhite', 0), ('SUBA DEVAGAR', 'PlankLight', 'WoodDark', -5)))
    mato(o, (-5.6, -8.4, 1.1), (5.6, 1.4, 0.9), (11.0, 3.0, 1.0), (-12.4, 6.2, 1.0), (9.6, -8.4, 1.0), (-6.2, 12.0, 0.9))
    sitio(o, 'nivelado')
    portao(o, -0.8, 13.6, 0, 4)
    o.vistas += [('chegada', (8, 1.8, 17), (0, 5, -1)), ('longe', (-26, 6, 40), (0, 6, 0)), ('estrado', (-3.9, y + 1.7, 3.6), (4, y + 1.2, -4)), ('corda', (-6.2, y + 1.7, 2.0), (-8.9, y + 0.7, 2.9)), ('ponte', (-11.4, y + 1.7, 2.0), (0, y + 0.8, 2.0)), ('gavea', (3.6, a2 + 1.7, -2.4), (-3, a2 + 1.0, -6))]
    o.termina()


@predio
def abrigo_c():
    o = Obra('abrigo_c', 'ILHA/')
    c = o.corpo('casa', 0, -2.4, -10, fora=[(1.3, 'm_pedra'), (None, 'm_estrado')], te=0.4, moderno=True, cor_soco='CastleStoneDark')
    y, borda = 0.18, 2.72
    sala = c.sala('sala', -4.6, 1.0, -2.3, 2.3, y, 2.65, piso='tabua', parede='q_cal', cobre=0)
    quarto = c.sala('quarto', 1.35, 5.0, -2.3, 2.3, y, 2.65, piso='tabua', parede='q_ripa_mar', cobre=0)
    c.porta('sala', 'fora', 'n', -0.6, 1.4, 2.42)
    c.porta('sala', 'fora', 'o', 0.9, 1.3, 2.42)
    c.porta('sala', 'quarto', 'l', 0.8, 1.25, 2.42)
    c.janela('sala', 'n', -2.9, 1.7, 1.15, 0.95)
    c.janela('sala', 's', -0.6, 1.8, 1.15, 0.95)
    c.janela('quarto', 'n', 3.2, 1.6, 1.15, 0.95)
    c.janela('quarto', 's', 3.2, 1.6, 1.15, 0.95)
    pinta_portas(c, 'ClothBlue', 'PlankDark')
    L, W, H = 8.6, 3.75, 3.1

    def ponto(u, k, f=1.0):
        t = abs(u)
        larg = W * max(0.02, 1 - t ** 3.2) ** 0.75
        alto = H * (1 - 0.16 * t ** 2) * (max(0.0, 1 - t ** 6)) ** 0.3
        a = math.pi * k / 2
        q = 0.78
        return Vector((u * L * f + 0.2, borda + 0.55 * t ** 3 + alto * f * math.sin(abs(a)) ** (1.0 if q else 1), math.copysign(larg * f * math.cos(a) ** q, 1)))

    def casco(b):
        us = [-0.985, -0.9, -0.75, -0.56, -0.34, -0.1, 0.14, 0.38, 0.6, 0.78, 0.91, 0.985]
        ks = [0, 0.16, 0.34, 0.55, 0.78, 1.0]
        cores = ('TimberRedDark', 'TimberRedDark', 'ClothNavy', 'PlasterWhite', 'PlasterWhite')
        espelha_ = lambda p, s: Vector((p.x, p.y, p.z * s))
        for s in (-1, 1):
            for i in range(len(us) - 1):
                for j in range(len(ks) - 1):
                    f = [espelha_(ponto(us[i], ks[j]), s), espelha_(ponto(us[i + 1], ks[j]), s), espelha_(ponto(us[i + 1], ks[j + 1]), s), espelha_(ponto(us[i], ks[j + 1]), s)]
                    d = [espelha_(ponto(us[i], ks[j], 0.955), s), espelha_(ponto(us[i + 1], ks[j], 0.955), s), espelha_(ponto(us[i + 1], ks[j + 1], 0.955), s), espelha_(ponto(us[i], ks[j + 1], 0.955), s)]
                    if s < 0: f, d = f[::-1], d[::-1]
                    if (f[2] - f[1]).length < 0.03 or (f[1] - f[0]).length < 0.03 or (f[3] - f[2]).length < 0.03 or (f[0] - f[3]).length < 0.03:
                        f, d = unidos(f), unidos(d)
                    if len(f) < 3 or len(d) < 3: continue
                    b.k.pol(f, 'Rust' if (i * 7 + j * 5) % 23 == 0 else cores[4 - j])
                    b.k.pol(d[::-1], 'PlankDark' if (i + j) % 2 else 'WoodDark')
                    b.casco([*f, *d])
                a, e = espelha_(ponto(us[i], 0), s), espelha_(ponto(us[i + 1], 0), s)
                p, q = espelha_(ponto(us[i], 0, 0.955), s), espelha_(ponto(us[i + 1], 0, 0.955), s)
                b.k.pol([a, e, q, p] if s < 0 else [a, p, q, e], 'WoodLight')
                b.k.path([a, e], 0.09, 6, 'WoodLight', (True, True), False)
        for u in us[2:-2]: b.d.path([espelha_(ponto(u, k, 0.94), s) for s, ksx in ((-1, ks), (1, ks[::-1])) for k in ksx], 0.07, 5, 'WoodLight', (False, False), False)
        b.k.path([ponto(u, 1) + Vector((0, 0.08, 0)) for u in us], 0.16, 6, 'TimberRedDark', (True, True), False)
        p = ponto(-0.9, 1)
        b.k.tube(p + Vector((-1.0, -0.2, 0)), p + Vector((0.2, -0.1, 0)), 0.09, None, 7, 'SteelGrayDark')
        for i in range(3):
            a = i * 2.094 + 0.4
            dupla(b.k, [p + Vector((-0.9, -0.2, 0)), p + Vector((-1.0, -0.2 + math.sin(a - 0.3) * 0.7, math.cos(a - 0.3) * 0.7)), p + Vector((-0.85, -0.2 + math.sin(a + 0.3) * 0.7, math.cos(a + 0.3) * 0.7))], 'BrassDark')
        with b.frame(3.2, borda + 0.62, W * 0.955 + 0.06, 0, -10, 180):
            b.k.tijolo(-1.9, -0.36, -0.5, 1.9, 0.36, 0.06, 'TimberRedDark')
            escrita(b, 'ESPERANÇA', 0, 0, 0.07, 0, 0.46, 'EyeWhite', placa=(3.8, 0.72))
    depois(c, casco)

    def altura(x, z):
        ks = [i / 60 for i in range(61)]
        return min((ponto((x - 0.2) / L / 0.955, k, 0.955) for k in ks), key=lambda p: abs(p.z - abs(z))).y + 0.03

    def fecha(b):
        topo_ = y + 2.62
        for s, giro in ((1, 0), (-1, 180)):
            us = [-4.98 + 10.36 * i / 16 for i in range(17)]
            for u, v in zip(us, us[1:]): placa(b, [(u, topo_), (v, topo_), (v, altura(v, 2.5)), (u, altura(u, 2.5))], s * 2.5 - 0.1, s * 2.5 + 0.1, 'PlankLight' if round(u * 3) % 3 else 'PlankDark')
        for x0 in (-4.8, 5.2):
            zs = [-2.4 + 4.8 * i / 10 for i in range(11)]
            with b.frame(x0, 0, 0, 90):
                for u, v in zip(zs, zs[1:]): placa(b, [(u, topo_), (v, topo_), (v, altura(x0, v)), (u, altura(x0, u))], -0.1, 0.1, 'PlankLight' if round(u * 3) % 3 else 'PlankDark')
    depois(c, fecha)

    def unidos(q):
        s = []
        for p in q:
            if all((p - r).length > 0.03 for r in s): s.append(p)
        return s
    for x in (-6.9, 7.0):
        for z in (-0.9, 0.9): c.solido(x - 0.1, x + 0.1, z - 0.1, z + 0.1, -0.4, borda + 0.32, 'BarkDark')
    sala.encosta('fogao_lenha', 's', -2.4)
    m = sala.poe('mesa_taverna', -2.3, 0.0)
    posta(o, m, (('jarro', 0.5, 0), ('vasilha', -0.2, 0.1), ('lampiao', -0.7, -0.1)))
    sala.poe('banqueta', -3.75, -0.15)
    sala.encosta('com_boia', 'l', -1.0, y=1.4)
    sala.viga_lustre('lanterna_teto', -1.8, 0.0, y=2.5)
    sala.luz(-1.8, 2.2, 0.0, 'TorchGlow', 9, 1.5)
    quarto.canto('mato_catre', 'sl', 's', semente=1)
    quarto.canto('mato_catre', 'so', 's', semente=0)
    quarto.canto('arca', 'nl', 'n')
    quarto.encosta('mato_trofeu', 'l', 0, y=1.4, semente=2)
    quarto.viga_lustre('lanterna_teto', 3.2, 0.2, y=2.5)
    quarto.luz(3.2, 2.1, 0.2, 'TorchGlow', 8, 1.5)
    sala.caixa_saque('mercado', 's', 0.35)
    sala.saque(-0.2, 0.2, 'Kitchen')
    quarto.saque(3.2, -0.4, 'Bedroom')
    quarto.saque(2.2, 1.4, 'Camp')

    def sos():
        b, rng = bloco('sos'), random.Random(3)
        letras = {'S': ((1, 1), (0, 1), (0, 0.5), (1, 0.5), (1, 0), (0, 0)), 'O': ((0, 0), (0, 1), (1, 1), (1, 0), (0, 0))}
        for i, l in enumerate('SOS'):
            for (a, c_), (d, e) in zip(letras[l], letras[l][1:]):
                n = 4
                for q in range(n):
                    t = (q + 0.5) / n
                    b.d.blob((-10.6 + i * 2.1 + (a + (d - a) * t) * 1.4, 0.06, 6.6 - (c_ + (e - c_) * t) * -2.2), (0.2, 0.13, 0.17), ('EyeWhite', 'PlasterWhite', 'RockLight')[rng.randrange(3)], 0, 0.15, i * 40 + q)
    o.depois.append(sos)
    coloca(o, ('mato_recados', 6.0, 4.6, -30, {'semente': 1}), ('mato_chuva', -7.6, 2.0, 0, {'semente': 1}), ('mato_jirau', 8.4, 1.2, 80, {'semente': 1}), ('mato_rede', -8.6, -6.4, 40, {'semente': 0}), ('p_coqueiro', 10.8, -6.6, 0, {'semente': 1}), ('p_coqueiro', -12.4, -1.6, 0, {'semente': 3}), ('p_coqueiro', 12.8, 5.0, 0, {'semente': 0}), ('p_coqueiro', -11.0, -8.0, 0, {'semente': 2}), ('mato_bananeira', 3.0, -9.6, 0, {'semente': 1}), ('barril', -1.8, 2.7), ('barril', -2.5, 2.95), ('rede_pilha', 9.6, -2.6, 0, {'semente': 1}), ('p_ancora', 9.4, 8.6, -30), ('bote', -4.6, -8.6, 70, {'semente': 1}))
    horta_simples(o, 7.6, -8.4, 25)
    o.caixa(None, 'ferramentas', 5.8, 1.6, 0)
    o.caixa(None, 'roupas', -5.6, 4.0, 30)
    o.poe('fogueira_panela', 1.6, 7.0)
    bancos_de_tora(o, 1.6, 7.0, 2.0, (0, 120, 240))
    clareira(o, 1.0, 5.4, 6.4, 5.0, 'Sand', 14)
    clareira(o, -7.6, 7.6, 4.2, 2.6, 'SandWet', 17)

    def mastro():
        b = bloco('mastro')
        b.k.tube((4.6, -0.4, 9.8), (4.9, 7.4, 9.9), 0.12, 0.07, 8, 'WoodLight', solid=True)
        b.k.tube((3.4, 5.6, 9.8), (6.3, 5.8, 9.9), 0.06, None, 6, 'WoodLight')
        n = 6
        for i in range(n):
            u, v = i / n, (i + 1) / n
            z = lambda t: 9.95 + 0.16 * math.sin(t * 5)
            baixo = lambda t: 3.4 + 0.5 * math.sin(t * 9)
            dupla(b.k, [(3.5 + 2.7 * u, baixo(u), z(u)), (3.5 + 2.7 * v, baixo(v), z(v)), (3.5 + 2.7 * v, 5.6 + 0.2 * v, z(v)), (3.5 + 2.7 * u, 5.6 + 0.2 * u, z(u))], 'ClothOrange' if i in (2, 3) else 'EyeWhite')
        for x, z in ((2.4, 9.4), (6.8, 9.0), (4.9, 12.0)):
            estaca(b, x, z, math.degrees(math.atan2(x - 4.88, z - 9.9)))
            b.d.tube((x, 0.18, z), (4.88, 7.0, 9.9), 0.018, None, 5, 'Rope', (False, False), False)
    o.depois.append(mastro)
    for q in ((4.0, 5.0), (-2.2, 5.6), (-7.6, 5.2), (7.4, 6.2), (-2.0, -7.6), (0.6, -7.4), (6.6, -4.8)): achado(o, 'Camp', *q)
    poste(o, -3.4, 10.4, 0, False)
    mato(o, (-3.0, -7.0, 1.0), (11.4, 0.6, 0.9), (-12.0, 3.4, 1.0), (7.6, 11.0, 0.9))
    sitio(o, 'nivelado')
    portao(o, 0.6, 13.4, 0, 4)
    o.vistas += [('chegada', (-8, 1.8, 16.5), (0.5, 2.2, -2)), ('longe', (26, 5, 40), (0, 2.4, 0)), ('popa', (-14.5, 2.2, -10), (0, 2.6, -2.4))]
    o.termina()


@predio
def abrigo_d():
    o = Obra('abrigo_d', 'ILHA/')
    cx0, cz0, R = 0.0, -3.4, 8.8
    mastros = ((-2.6, cz0), (2.6, cz0))
    topo, beiral_ = 8.6, 3.1

    def tenda():
        b, rng = bloco('tenda'), random.Random(5)
        for x, z in mastros:
            b.k.tube((x, -0.3, z), (x, topo + 1.4, z), 0.15, 0.11, 9, 'WoodLight', solid=True)
            for i in range(9): b.d.tube((x, 0.4 + i * 0.5, z), (x, 0.62 + i * 0.5, z), 0.158, None, 9, 'ClothRed', (False, False))
            dupla(b.k, [(x, topo + 1.35, z), (x, topo + 0.75, z), (x + 1.2, topo + 1.05, z + 0.15)], 'BlossomYellow')
        n = 22
        ang = lambda i: math.tau * i / n
        fora = lambda i, q=1.0: Vector((cx0 + math.sin(ang(i)) * (R + 1.6) * q, 0, cz0 + math.cos(ang(i)) * R * q))
        def alto(i):
            x = max(-2.6, min(2.6, math.sin(ang(i)) * 5.2))
            return Vector((x, topo, cz0))
        falta = (0, 1, 2, 21, 6, 7, 14)
        for i in range(n):
            p = fora(i)
            b.k.tube((p.x, -0.3, p.z), (p.x, beiral_ + 0.1, p.z), 0.06, 0.05, 6, 'EyeWhite' if i % 2 else 'ClothRed')
            b.solido(p.x - 0.06, 0, p.z - 0.06, p.x + 0.06, beiral_, p.z + 0.06)
            e = fora(i, 1.2)
            b.k.tube((p.x, beiral_, p.z), (fora(i + 1).x, beiral_, fora(i + 1).z), 0.03, None, 6, 'Rope', (False, False), False)
            if i % 2 == 0 and i not in (0, 2, 20):
                estaca(b, e.x, e.z, math.degrees(math.atan2(e.x - cx0, e.z - cz0)))
                b.d.tube((p.x, beiral_, p.z), (e.x, 0.18, e.z), 0.015, None, 5, 'Rope', (False, False), False)
            cor = ('ClothRed', 'PlasterCream')[i % 2]
            a0, a1, q0, q1 = alto(i), alto(i + 1), fora(i) + Vector((0, beiral_, 0)), fora(i + 1) + Vector((0, beiral_, 0))
            pt = lambda u, t: (a0.lerp(a1, u)).lerp(q0.lerp(q1, u), t) - Vector((0, 0.9 * math.sin(math.pi * t) * (0.6 + 0.25 * math.sin(math.pi * u)), 0))
            ate = 6 if i not in falta else rng.randrange(1, 4)
            for j in range(ate):
                t0, t1 = j / 6, (j + 1) / 6
                r = 0.0 if j < ate - 1 or ate == 6 else rng.uniform(-0.5, 0.5)
                f = [pt(0, t0), pt(0, t1 + r / 8), pt(1, t1 - r / 8), pt(1, t0)]
                if (f[3] - f[0]).length < 0.02: f = f[:3]
                b.k.pol(f, cor)
                b.k.pol([v - Vector((0, 0.03, 0)) for v in f[::-1]], ('TimberRedDark', 'PlasterPeach')[i % 2])
                casca_grossa(b, f, 0.06)
            if ate == 6:
                m = (q0 + q1) / 2
                g = Vector((m.x - cx0, 0, m.z - cz0)).normalized() * 0.07
                dupla(b.k, [v + g for v in (q0, q1, q1 - Vector((0, 0.35, 0)), m - Vector((0, 0.62, 0)), q0 - Vector((0, 0.35, 0)))], ('BlossomYellow', 'ClothNavy')[i % 2])
            if ate == 6 and 8 <= i <= 14 or i in (4, 17):
                for s in range(3):
                    u, v = q0.lerp(q1, s / 3), q0.lerp(q1, (s + 1) / 3)
                    h = rng.uniform(0.05, 1.3) if i in (4, 17) else 0.03
                    dupla(b.k, [Vector((u.x, h, u.z)), Vector((v.x, h * rng.uniform(0.6, 1.4), v.z)), v - Vector((0, 0.02, 0)), u - Vector((0, 0.02, 0))], cor)
                with b.frame((q0.x + q1.x) / 2, 0, (q0.z + q1.z) / 2, math.degrees(math.atan2(q1.x - q0.x, q1.z - q0.z)) - 90): b.solido(-(q1 - q0).length / 2, 0, -0.05, (q1 - q0).length / 2, 2.8, 0.05)
        for i in range(24):
            a, c = math.tau * i / 24, math.tau * (i + 1) / 24
            p = lambda q, r: (cx0 + math.sin(q) * r, cz0 + math.cos(q) * r)
            if i in (0, 23, 12, 11): continue
            (x0, z0), (x1, z1), (x2, z2), (x3, z3) = p(a, 4.6), p(c, 4.6), p(c, 4.15), p(a, 4.15)
            placa_plana(b, [(x0, z0), (x1, z1), (x2, z2), (x3, z3)], -0.1, 0.4, ('ClothRed', 'EyeWhite', 'ClothBlue', 'EyeWhite')[i % 4])
        for x in (-0.9, 0.9): b.d.tube((x * 0.5, 3.0, cz0), (x * 0.5, topo - 0.75, cz0), 0.018, None, 4, 'Rope', (False, False), False)
        b.k.tube((-2.6, topo - 0.75, cz0), (2.6, topo - 0.75, cz0), 0.07, None, 8, 'WoodLight')
        b.k.tube((-0.65, 3.0, cz0), (0.65, 3.0, cz0), 0.035, None, 7, 'BlossomYellow')
        for x in (-2.0, 2.0): luz(b, x, 4.2, cz0 + 0.6, 'TorchGlow', 12, 2.0)
        for x, z in mastros:
            for i in range(6): b.g.blob((x + math.cos(i * 1.047) * 0.42, 4.6, z + math.sin(i * 1.047) * 0.42), 0.09, ('TorchGlow', 'Flash')[i % 2], 0)
            b.k.tube((x, 4.62, z), (x, 4.7, z), 0.46, None, 12, 'AgedGold')
    o.depois.append(tenda)
    clareira(o, cx0, cz0, 4.5, 4.5, 'Sand', 15, n=26)
    arq = o.corpo('arquibancada', -6.2, cz0 - 1.0, 78, fora='m_tabua', te=0.1, alto=True, moderno=True)
    for i in range(3):
        arq.solido(-2.6, 2.6, -0.3 - 0.75 * (i + 1), -0.3 - 0.75 * i, -0.3, 0.38 * (i + 1) - 0.07, ('TimberRed', 'PlankDark', 'TimberRed')[i])
        arq.solido(-2.66, 2.66, -0.3 - 0.75 * (i + 1), -0.26 - 0.75 * i, 0.38 * (i + 1) - 0.07, 0.38 * (i + 1), 'PlankLight')
    c = o.corpo('carroca', 9.4, 5.4, -100, fora=[(1.35, 'm_vinho'), (None, 'm_mostarda')], te=0.15, alto=True, moderno=True)
    y = 0.95
    cam = c.sala('camarim', -2.9, 2.9, -1.45, 1.45, y, 2.6, piso='tabua', parede='m_circo', teto='PlankLight', laje=0.2, cobre=0.12)
    c.sala('soleira', 0.5, 2.3, 1.6, 2.8, y, ceu=True, piso='tabua', laje=0.15)
    c.escada('fora', 'soleira', 1.4, 2.8 + 1.2, 's', 1.5, material='madeira', guarda=None)
    c.porta('camarim', 'soleira', 'n', 1.4, 1.25, 2.42)
    c.janela('camarim', 'n', -1.1, 1.8, 1.1, 1.0)
    c.janela('camarim', 's', 0.4, 1.8, 1.1, 1.0)
    pinta_portas(c, 'ClothBlue', 'PlasterCream')

    def carroca(b):
        n = 8
        arco_ = lambda i: (math.cos(math.pi * i / n) * 1.95, y + 2.66 + math.sin(math.pi * i / n) * 0.75)
        for i in range(n):
            (z0, y0), (z1, y1) = arco_(i), arco_(i + 1)
            f = [(-3.35, y0, z0), (3.35, y0, z0), (3.35, y1, z1), (-3.35, y1, z1)]
            b.k.pol(f, ('ClothBlue', 'PlasterCream')[i % 2])
            b.k.pol([(x, h - 0.05, z) for x, h, z in f[::-1]], 'WoodDark')
            casca_grossa(b, f, 0.06)
        for x in (-3.02, 3.02): dupla(b.k, [(x, h - 0.04, z * 0.98) for z, h in (arco_(i) for i in range(n + 1))], 'TimberRed')
        for x in (-2.0, 2.0):
            for z in (-1.35, 1.35):
                b.k.rings([[(x + math.cos(math.tau * i / 14) * r, 0.52 + math.sin(math.tau * i / 14) * r, z + w) for i in range(14)] for r, w in ((0.4, -0.06), (0.52, -0.06), (0.52, 0.06), (0.4, 0.06), (0.4, -0.06))], 'BlossomYellow', (False, False))
                for i in range(4): b.k.box((x, 0.52, z), (0.86, 0.06, 0.05), 'TimberRed', (0, 0, i * 45))
                b.solido(x - 0.45, 0, z - 0.08, x + 0.45, 1.0, z + 0.08)
        b.k.tijolo(-2.9, 0.55, -1.3, 2.9, 0.78, 1.3, 'WoodDark')
        for i in range(9): b.g.blob((-2.8 + i * 0.7, y + 2.6, 1.68), 0.07, 'TorchGlow', 0)
        for i in range(5): b.k.pol([(-2.3 + i * 1.15 + math.cos(math.pi / 2 + math.tau * q / 10) * (0.2 if q % 2 == 0 else 0.09), 1.12 + math.sin(math.pi / 2 + math.tau * q / 10) * (0.2 if q % 2 == 0 else 0.09), 1.615) for q in range(10)], 'BlossomYellow') if i not in (3,) else None
    depois(c, carroca)
    cam.poe('mato_catre', -1.85, -0.97, 90, semente=1)
    cam.encosta('com_penteadeira', 'l', -0.5)
    cam.luz(0, 2.1, 0, 'TorchGlow', 8, 1.6)
    cam.caixa_saque('roupas', 'o', 0.65)
    cam.saque(0.6, 0.1, 'Clothing')

    def jaula():
        b = bloco('jaula')
        with b.frame(12.6, 0, -8.8, -40):
            w, d, h = 2.1, 1.5, 2.7
            for y0, y1, cor in ((-0.05, 0.16, 'PlankDark'), (h, h + 0.16, 'TimberRed')):
                b.k.tijolo(-w - 0.1, y0, -d - 0.1, w + 0.1, y1, d + 0.1, cor)
                b.solido(-w - 0.1, y0, -d - 0.1, w + 0.1, y1, d + 0.1)
            for x in (-w, w):
                for z in (-d, d): b.k.tijolo(x - 0.07, 0.16, z - 0.07, x + 0.07, h, z + 0.07, 'BlossomYellow', sem='bc')
            barra = lambda x, z: b.k.tube((x, 0.16, z), (x, h, z), 0.028, None, 5, 'MetalDark', (False, False))
            for i in range(1, 14): barra(-w + 2 * w * i / 14, -d)
            for i in range(1, 10):
                barra(-w, -d + 2 * d * i / 10)
                if i not in (4, 5): barra(w, -d + 2 * d * i / 10)
                else: b.k.path([(w, 0.16, -d + 2 * d * i / 10), (w + 0.16 * (1 if i == 4 else 0.8), 1.2, -d + 2 * d * i / 10 + (0.2 if i == 5 else -0.2)), (w, h, -d + 2 * d * i / 10)], 0.028, 5, 'MetalDark', (False, False), False)
            for i in range(1, 14):
                if i < 5 or i > 10: barra(-w + 2 * w * i / 14, d)
            for a, e, f, g in ((-w, w, -d - 0.05, -d + 0.05), (-w - 0.05, -w + 0.05, -d, d), (w - 0.05, w + 0.05, -d, d), (-w, -w + 2 * w * 4.5 / 14, d - 0.05, d + 0.05), (-w + 2 * w * 10.5 / 14, w, d - 0.05, d + 0.05)): b.solido(a, 0.16, f, e, h, g)
            with b.frame(-w + 2 * w * 4.5 / 14, 0, d, 100):
                for i in range(7): b.k.tube((0.05 + i * 0.27, 0.22, 0.05), (0.05 + i * 0.27, 2.4, 0.05), 0.028, None, 5, 'MetalDark')
                for h_ in (0.22, 2.4): b.k.tijolo(0, h_ - 0.04, 0.01, 1.72, h_ + 0.04, 0.09, 'BlossomYellow')
            escrita(b, 'FERA', 0, h + 0.08, d + 0.112, 0, 0.13, 'EyeWhite')
            for i in range(10): b.d.blob((-1.5 + (i % 5) * 0.6, 0.18, -0.9 + (i // 5) * 0.9), (0.34, 0.04, 0.28), ('Hay', 'HayDark')[i % 2], 0, 0.2, i)
    o.depois.append(jaula)
    o.ponto(None, 'caixa', 'mercado', 12.2, 0.18, -9.3, -40, 1, 1, 1)

    def porta_do_circo():
        b = bloco('arco')
        for x in (-3.6, 3.6):
            b.k.tijolo(x - 0.35, -0.3, 11.65, x + 0.35, 4.3, 12.35, 'TimberRed')
            for i in range(4): b.d.tijolo(x - 0.37, 0.4 + i, 11.63, x + 0.37, 0.75 + i, 12.37, 'BlossomYellow')
            b.solido(x - 0.35, -0.3, 11.65, x + 0.35, 4.3, 12.35)
            b.k.blob((x, 4.6, 12.0), 0.36, lambda d: ('ClothBlue', 'EyeWhite')[int((math.atan2(d.x, d.z) + 9) * 1.3) % 2], 1)
        n = 10
        for i in range(n):
            u, v = -3.6 + 7.2 * i / n, -3.6 + 7.2 * (i + 1) / n
            h = lambda x: 4.0 + 1.1 * math.cos(x / 3.6 * math.pi / 2)
            q = [(u, 3.5), (v, 3.5), (v, h(v)), (u, h(u))]
            placa(b, q, 11.9, 12.1, 'PlasterCream' if i % 2 else 'BlossomYellow')
            b.g.blob(((u + v) / 2, (h(u) + h(v)) / 2 + 0.08, 12.05), 0.09, 'TorchGlow', 0)
        for z, g in ((12.112, 0), (11.888, 180)):
            escrita(b, 'CIRCO', 0, 4.62, z, g, 0.34, 'ClothBlue')
            escrita(b, 'ESTRELA DO SUL', 0, 4.02, z, g, 0.52, 'TimberRed')
        luz(b, 0, 3.6, 12.9, 'TorchGlow', 11, 1.9)
    o.depois.append(porta_do_circo)

    def bilheteria():
        b = bloco('bilheteria')
        with b.frame(-7.6, 0, 8.2, 35):
            b.k.tijolo(-0.9, -0.2, -0.8, 0.9, 1.05, 0.8, 'ClothBlue')
            b.k.tijolo(-1.0, 1.05, -0.9, 1.0, 1.13, 0.95, 'PlankLight')
            for x in (-0.82, 0.82):
                for z in (-0.72, 0.72): b.k.tijolo(x - 0.06, 1.13, z - 0.06, x + 0.06, 2.7, z + 0.06, 'EyeWhite', sem='bc')
            for i in range(8):
                a, e = math.tau * i / 8, math.tau * (i + 1) / 8
                f = [(math.sin(a) * 1.5, 2.4, math.cos(a) * 1.4), (math.sin(e) * 1.5, 2.4, math.cos(e) * 1.4), (0, 3.5, 0)]
                dupla(b.k, f, ('ClothRed', 'PlasterCream')[i % 2])
            b.k.blob((0, 3.6, 0), 0.16, 'AgedGold', 0)
            b.solido(-0.95, 0, -0.85, 0.95, 2.6, 0.9)
            for i in range(4): b.d.tijolo(-0.7 + i * 0.42, 0.25, 0.8, -0.44 + i * 0.42, 0.85, 0.815, ('BlossomYellow', 'EyeWhite')[i % 2])
            b.k.tijolo(-0.86, 2.08, 0.76, 0.86, 2.42, 0.82, 'PlasterCream')
            escrita(b, 'BILHETES', 0, 2.25, 0.83, 0, 0.22, 'TimberRed', placa=(1.72, 0.34))
    o.depois.append(bilheteria)
    coloca(o, ('mato_canhao_circo', 6.6, -2.2, -60, {'semente': 1}), ('mato_cavalinho', -1.6, cz0 - 2.4, 30, {'semente': 0}), ('mato_cavalinho', 1.8, cz0 - 2.2, -20, {'semente': 1}), ('mato_picadeiro', -1.2, cz0 + 2.2, 10, {'semente': 0}), ('mato_picadeiro', 6.2, -6.2, 60, {'semente': 1}), ('mato_catre', 3.6, -9.6, 90, {'semente': 3}), ('mato_catre', 0.6, -10.2, 90, {'semente': 0}), ('mato_roupas', -2.4, -9.6, 0, {'semente': 2}), ('mato_recados', -5.4, 5.4, 25, {'semente': 0}), ('mato_chuva', -11.4, 3.2, 10, {'semente': 1}), ('p_arvore_rua', -12.8, -10.0, 0, {'semente': 3}), ('p_arvore_rua', 13.8, -1.8, 0, {'semente': 1}), ('p_arvore_rua', 12.4, 10.4, 0, {'semente': 0}))
    tomba(o, 'mato_cavalinho', -9.8, 0.6 + 6.0, 70, 82, 0, 0.32, 1.0, 2, 'caido')
    o.caixa(None, 'ferramentas', 0.4, cz0 - 3.2, 0)
    o.poe('fogueira_panela', 0.0, 5.6 + 1.6)
    bancos_de_tora(o, 0.0, 7.2, 2.0, (70, 180, 290))
    clareira(o, 0.0, 8.6, 3.4, 4.6, 'Dirt', 16)
    for q in ((2.6, cz0 + 1.6), (-3.0, cz0 - 0.4), (4.4, -7.8), (3.6, 8.4), (-4.0, 7.4), (-9.4, 9.4), (6.4, 2.6), (-3.8, -10.4)): achado(o, 'Camp', *q)
    placas_no_poste(o, 5.6, 13.0, -12, (('HOJE NÃO TEM ESPETÁCULO', 'EyeWhite', 'TimberRed', 0), ('A FERA FUGIU', 'BlossomYellow', 'Black', 5)))
    mato(o, (-8.0, 12.0, 0.9), (12.6, 2.2, 0.9), (-13.4, -2.0, 1.0), (8.6, -14.0, 0.9), (0.0, -14.0, 0.9))
    for x, z in ((-2.6, cz0), (2.6, cz0), (0, cz0 - 6), (0, cz0 + 5), (-7, cz0), (7, cz0)): tronco(o, x, z, 4)
    mapa(o, 'ClothRed', cx0, cz0, 19, 17)
    sitio(o, 'nivelado')
    portao(o, 0, 13.6, 0, 5)
    o.vistas += [('chegada', (5.5, 1.8, 17.5), (0, 3.4, -2)), ('longe', (-26, 6, 40), (0, 3.6, -2)), ('dentro', (2.6, 1.8, 3.2), (-2.6, 2.8, -7)), ('jaula', (13.4, 1.8, -3.4), (12.6, 1.4, -8.8))]
    o.termina()


if __name__ == '__main__': monta_pedida()
