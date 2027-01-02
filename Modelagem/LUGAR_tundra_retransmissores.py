from LUGAR_tundra_antenas_kit import *


def torre_grade(o, x, z, niveis, haste, lado=2.9):
    c = o.corpo('torre', x, z, 0, fora='aur_laranja', te=0.3, alto=True, moderno=True)
    m, n_, e = lado, 3.5, 0.06
    nomes = ['pe'] + ['nivel%d' % i for i in range(1, len(niveis))]
    c.sala('pe', -m, m, -n_, n_, niveis[0], ceu=True, piso='nav_piso', fundo=0.8)
    for nome, y in zip(nomes[1:], niveis[1:]):
        c.sala(nome, -m, m, -n_, n_, y, ceu=True, piso='grade', laje=0.24)
        c.guardas.append(('amarelo', [[(-m + e, y, -n_ + e), (-m + e, y, n_ - e), (m - e, y, n_ - e), (m - e, y, -n_ + e), (-m + e, y, -n_ + e)]]))
    for a, d in zip(nomes, nomes[1:]): c.escada(a, d, 0.92, 2.1, 's', 1.6, 'U', 'ferro', 'd', 'amarelo')
    topo = niveis[-1]

    def faz():
        p = lambda sx, sz, y: (sx * (m + 0.18), y, sz * (n_ + 0.18))
        with c.quadro() as b:
            for sx in (-1, 1):
                for sz in (-1, 1):
                    x_, _, z_ = p(sx, sz, 0)
                    b.k.viga((x_, -0.5, z_), (x_, topo, z_), 0.26, 0.26, 'AirlinerOrange', 0.02)
                    b.k.tijolo(x_ - 0.42, -0.5, z_ - 0.42, x_ + 0.42, 0.35, z_ + 0.42, 'Concrete')
                    b.solido(x_ - 0.13, 0, z_ - 0.13, x_ + 0.13, topo, z_ + 0.13)
                    b.solido(x_ - 0.42, -0.5, z_ - 0.42, x_ + 0.42, 0.35, z_ + 0.42)
            for i, y0 in enumerate(niveis[:-1]):
                y1 = niveis[i + 1] - 0.14
                for (ax, az), (bx, bz) in (((-1, 1), (1, 1)), ((1, 1), (1, -1)), ((1, -1), (-1, -1)), ((-1, -1), (-1, 1))):
                    b.k.viga(p(ax, az, y1), p(bx, bz, y1), 0.18, 0.22, 'SteelGrayDark', 0)
                    if i == 0 and az == bz == 1: continue
                    b.k.viga(p(ax, az, max(y0, 0.4)), p(bx, bz, y1), 0.08, 0.08, 'SteelGrayDark', 0)
                    b.k.viga(p(bx, bz, max(y0, 0.4)), p(ax, az, y1), 0.08, 0.08, 'SteelGrayDark', 0)
            hx, hz = -m + 0.75, -n_ + 0.75
            trelica(b, hx - 0.28, hx + 0.28, hz - 0.28, hz + 0.28, topo, topo + haste, 1.4, 0.05, 0.022, 'AirlinerOrange', claro='EyeWhite')
            b.k.tijolo(hx - 0.36, topo + haste - 0.02, hz - 0.36, hx + 0.36, topo + haste + 0.06, hz + 0.36, 'SteelGrayDark')
            b.solido(hx - 0.3, topo, hz - 0.3, hx + 0.3, topo + haste, hz + 0.3)
            for g, h in ((45, 0.75), (135, 0.6), (225, 0.45), (315, 0.88)):
                with b.frame(hx, topo + haste * h, hz, g):
                    b.k.tube((0, 0, 0.3), (0, 0, 0.62), 0.04, None, 6, 'SteelGrayDark')
                    b.k.tijolo(-0.16, -0.75, 0.6, 0.16, 0.75, 0.74, 'EyeWhite')
                    b.k.tijolo(-0.17, 0.75, 0.59, 0.17, 0.79, 0.75, 'Snow')
            for y in niveis[:-1]: luz(b, -2.2, y + 2.5, 2.8, 'PlasterCream', 7, 1.2)
    o.depois.append(faz)
    o.ponto(None, 'gancho', 'aurora_luz', x - m + 0.75, topo + haste + 0.06, z - n_ + 0.75, 0, 0)
    return c, nomes


def painel(o, s, qual, lado, u, giro):
    q = s.encosta('ant_painel_rele', lado, u, semente=qual)
    a = math.radians(giro)
    o.ponto(s, 'gancho', 'aurora_rele', q.x + math.sin(a) * 0.4, s.y, q.z + math.cos(a) * 0.4, giro, 0.7, 0.6)


def acesso(o, pontos, w=2.4, piso='brita'):
    chao = Chao(o, raio=2.0)
    chao.trilha([(0, 16), (0, 13), *pontos], w, piso, curva=3)
    chao.portao(0, 16, 0, w)
    return chao


def fecha_lugar(o, vistas):
    o.alcance = 24
    sitio(o, 'nivelado', 16, 8)
    ronda(o, (0, 0.06, 14), (0, 0.06, 11))
    o.vistas += [('chegada', (4, 1.8, 23), (0, 6, -2), 18), ('longe', (30, 10, 30), (0, 6, 0), 20), ('costas', (-14, 6, -20), (0, 4, 0), 18)] + vistas
    nevaFora(o)
    o.termina()


def norte():
    o = Obra('retransmissor_a', 'TUNDRA/', 'Retransmissor Norte')
    c = o.corpo('cabana', -4.6, -3.0, 0, fora=faixas, te=0.35, moderno=True, cor_soco='ConcreteDark')
    y = 0.3
    s = c.sala('abrigo', -4.0, 4.0, -3.4, 3.0, y, 2.9, piso='nav_vinil', parede='aur_sala', teto='PlankLight', cobre=0.3)
    q = c.sala('vestibulo', 0.6, 3.4, 3.35, 5.45, y, 2.6, piso='nav_vinil', parede='aur_sala', teto='PlasterWhite', cobre=0.3)
    c.telhado(-4.0, 4.0, -3.4, 3.0, y + 3.2, 2.0, 'x', 'aur_telha', 0.5)
    neve_telhado(c, -4.0, 4.0, -3.4, 3.0, y + 3.2, 2.0, 'x', 0.5, 0.5, semente=2)
    neve_plana(c, 0.4, 3.6, 4.1, 5.7, y + 2.9, 0.34, 4)
    c.porta('vestibulo', 'fora', 'n', 2.0, 1.4, 2.45, **rubra)
    c.porta('abrigo', 'vestibulo', 'n', 2.0, 1.4, 2.45, **aco)
    c.janela('abrigo', 'n', -0.6, 1.7, 1.2, 1.0, **reta)
    c.janela('abrigo', 'l', -0.8, 2.2, 1.2, 1.0, **reta)
    s.lareira('s', 2.2, ate=6.6)
    painel(o, s, 0, 'o', 0.9, 90)
    s.encosta('ant_baterias', 'o', -1.6, semente=0)
    s.encosta('cama_solteiro_cidade', 's', -1.2, semente=1)
    s.encosta('com_bancada_radio', 'n', -2.9)
    s.poe('com_tapete', 0.9, -0.6, 90, semente=1)
    luzes(s, (0, 0.2), cor='TorchGlow', alcance=9, forca=1.9, nome='com_pendente')
    luzes(q, (2.0, 4.3), yaw=90, cor='TorchGlow', alcance=5, forca=1.2)
    s.caixa_saque('ferramentas', 'l', 1.9)
    s.saque(2.6, -0.6, 'Office')
    s.saque(-2.6, -2.8, 'Tools')
    t, nomes = torre_grade(o, 5.6, -4.4, (0.2, 5.0, 9.8), 7.0)
    t.salas[nomes[-1]].saque(2.0, 2.8, 'Hunting')
    o.caixa(t.salas[nomes[1]], 'ferramentas', -2.3, 1.0, 90)
    o.posto(3.0, 6.4, 0, 'guarda', 9)
    o.posto(-10.6, 7.0, 40, 'bicho', 10)

    def neve():
        with c.quadro() as b:
            condensador(b, 4.36, 1.3, -2.6, 90)
            respiro(b, 4.36, 2.3, 1.6, 90, 1.0, 0.6)
            respiro(b, -0.2, 2.2, -3.76, 180, 1.2, 0.7)
            tubulacao(b, [(-3.6, 0.0, 3.46), (-3.6, 2.7, 3.46), (-2.2, 2.7, 3.46), (-2.2, 2.7, 3.3)], 0.06, 'CopperWorn')
        b = bloco('dunas')
        casa = (-8.8, -0.4, -6.6, 0.2)
        for d in ((-10.4, -3.4, 4.4, 6.0, 3.3, 0), (-5.6, -8.0, 6.6, 3.6, 2.7, 0), (-9.6, 2.2, 4.4, 4.0, 2.2, 30), (11.4, -7.6, 3.4, 4.0, 1.3, 20), (-5.9, 2.8, 2.6, 2.2, 1.0, 0)): duna(b, *d, semente=round(d[0] * 3), casa=casa)
        pe_de_neve(b, [(-8.95, -6.75), (-8.95, 0.35), (-4.35, 0.35), (-4.35, 2.8), (-0.85, 2.8), (-0.85, 0.35), (-0.25, 0.35), (-0.25, -6.75)], [(-2.6, 2.8, 1.3)], 4)
    o.depois.append(neve)
    chao = acesso(o, [(-2.6, 8.0), (-2.6, 2.86)])
    chao.chega(-2.6, 2.86, 1.2)
    chao.trilha([(-2.6, 6.8), (2.4, 4.4), (6.5, 2.2), (6.5, -0.9)], 1.7, 'brita', curva=2)
    o.poe('ant_monte', -5.4, 9.6, 20, semente=1)
    o.poe('ant_monte', 2.4, 9.4, 100, semente=0)
    o.poe('ant_placa', 3.0, 13.0, 0, semente=0)
    o.poe('poste_luz', -4.4, 11.2, 90)
    refletores(o, c, (3.15, 2.6, 5.81, 0), alcance=8, forca=1.1)
    for x, z, i in ((11.0, 8.0, 0), (-12.6, 9.6, 1)): o.poe('tu_pinheiro', x, z, x * 30, semente=i)
    fecha_lugar(o, [('subida', (12, 2, 6), (5, 6, -4), 18), ('alto', (5.0, 11.5, -2.4), (-6, 1, 10), 17)])


def lago():
    o = Obra('retransmissor_b', 'TUNDRA/', 'Retransmissor do Lago')
    t = o.torre('torre', 0, -3.0, fora=[(1.0, 'aur_base'), (4.2, 'aur_branco'), (5.0, 'aur_laranja'), (None, 'aur_branco')], te=0.5, n=16, moderno=True, cor_soco='ConcreteDark')
    r = 4.6
    e = t.disco('sala', r, 0.3, 3.8, piso='aur_tabua', parede='aur_quarto', teto='PlasterWhite')
    m = t.disco('radio', r, 4.6, 3.3, piso='nav_vinil', parede='aur_escuta', teto='PlasterWhite')
    v = t.disco('terraco', r + 0.1, 8.4, ceu=True, piso='nav_piso', laje=0.5)
    t.parapeito(v, 1.05, 0.3, cor='AirlinerOrange')
    f = t.curva('sala', 'radio', 60, 1, 1.5, 'concreto', 'amarelo')
    t.curva('radio', 'terraco', f + 70, 1, 1.5, 'concreto', 'amarelo')
    t.porta('sala', 'fora', 0, w=1.4, h=2.5, **rubra)
    t.janela_livre('sala', (315, 270, 225), 1.4, 1.5, 1.0, menos=(0,), **reta)
    t.janela_livre('radio', (45, 90, 180, 202.5), 1.4, 1.5, 1.0, menos=(337.5, 0, 22.5), **reta)
    face = math.cos(math.pi / 16)

    def parede_(s, nome, ang, u=0.0, y=0.0, **op):
        p = acervo[nome]
        d, a = s.caixa[3] * face - (p.d / 2 if p.onde != 'parede' else 0) - 0.03, math.radians(ang)
        return s.poe(nome, math.sin(a) * d + math.cos(a) * u, math.cos(a) * d - math.sin(a) * u, ang + 180, y, **op)
    e.poe('com_mesa_bar', -0.6, 0.2, 0, semente=0)
    for g in (60, 180, 300): e.poe('com_cadeira_bar', -0.6 + dir_(g, 0.98)[0], 0.2 + dir_(g, 0.98)[1], g + 180, semente=0)
    parede_(e, 'ant_champanhe', 247.5, semente=0)
    parede_(e, 'com_jukebox', 202.5, semente=0)
    luzes(e, (-0.6, 0.2), cor='TorchGlow', alcance=9, forca=2.0, nome='com_pendente')
    o.caixa(e, 'arsenal', *dir_(337.5, 4.0), 157.5)
    e.saque(-1.8, 2.4, 'Kitchen')
    e.posto(-2.4, -1.4, 40, 'capanga', 7)
    q = parede_(m, 'ant_painel_rele', 0, semente=1)
    o.ponto(m, 'gancho', 'aurora_rele', q.x, 4.6, q.z - 0.4, 180, 0.7, 0.6)
    parede_(m, 'ant_baterias', 337.5, semente=1)
    parede_(m, 'rack_servidor', 22.5)
    luzes(m, (0, 0), alcance=9, forca=1.7)
    m.saque(1.2, 1.2, 'Office')
    m.posto(0.4, -0.6, 0, 'capanga', 6)
    v.poe('ant_prato', -1.2, 0.6, -20, semente=0)
    v.posto(1.6, 2.6, 0, 'capanga_atirador', 5)
    v.saque(-0.6, 3.6, 'Hunting')

    def fora_():
        b = bloco('casca')
        with b.frame(0, 0, -3.0):
            w = 5.1 * face
            b.k.tijolo(-1.3, 2.98, w - 0.02, 1.3, 3.14, w + 1.3, 'AirlinerOrange')
            b.solido(-1.3, 2.98, w - 0.02, 1.3, 3.14, w + 1.3)
            for s in (-1, 1): b.k.tube((s * 1.1, 3.0, w + 1.1), (s * 0.9, 2.2, w - 0.08), 0.045, None, 6, 'SteelGrayDark')
            with b.frame(0, 3.14, w + 0.66): neve_placa(b, 2.5, 1.24, 0.24, 0.35, 5)
            luz(b, 0, 2.7, w + 1.0, 'TorchGlow', 8, 1.8)
            aba(b, 5.05, 5.35, 7.94, 8.16)
            for g, y in ((90.0, 1.2), (180.0, 1.2), (135.0, 5.6)):
                with b.frame(math.sin(math.radians(g)) * w, 0, math.cos(math.radians(g)) * w, g): condensador(b, 0, y, 0.005, 0)
            for g, y in ((112.5, 2.4), (202.5, 2.4), (270.0, 6.4)):
                with b.frame(math.sin(math.radians(g)) * w, 0, math.cos(math.radians(g)) * w, g): respiro(b, 0, y, 0.0, 0, 1.0, 0.7)
            for g in (146.25, 236.25):
                u, k = dir_(g, 5.2)
                b.k.tube((u, 0.0, k), (u, 7.9, k), 0.07, None, 8, 'CopperWorn')
            x, z = dir_(200, 4.2)
            trelica(b, x - 0.25, x + 0.25, z - 0.25, z + 0.25, 8.4, 17.0, 1.6, 0.05, 0.022, 'AirlinerOrange', claro='EyeWhite')
            b.k.tijolo(x - 0.33, 16.98, z - 0.33, x + 0.33, 17.06, z + 0.33, 'SteelGrayDark')
            b.solido(x - 0.27, 8.4, z - 0.27, x + 0.27, 17.0, z + 0.27)
            for g in (80, 200, 320):
                u, k = dir_(g, 8.6)
                an = ancora(b, x + u, z + k, 0.9)
                d_ = Vector((u, 0, k)).normalized() * 0.25
                estai(b, (x + d_.x, 16.6, z + d_.z), an)
    def neve():
        b = bloco('neve_pe')
        pe_de_neve(b, [(math.sin(math.tau * (i + 0.5) / 16) * 5.1, -3.0 + math.cos(math.tau * (i + 0.5) / 16) * 5.1) for i in range(16)], [(0.0, 2.0, 1.3)], 6)
        for i, d in enumerate(((-9.6, -3.0, 3.6, 5.0, 1.2, 10), (8.6, -6.0, 3.4, 4.6, 1.0, -20))): duna(b, *d, semente=i + 3)
    o.depois += [fora_, neve]
    x, z = dir_(200, 4.2)
    o.ponto(None, 'gancho', 'aurora_luz', x, 17.06, z - 3.0, 0, 0)
    acesso(o, [(0, 6), (0, 2.05)]).chega(0, 2.05, 1.2)
    o.ponto(None, 'veiculo', 'carro', 5.6, 0.1, 7.6, 200)
    o.poe('ant_champanhe', 3.0, 3.8, 20, semente=1)
    for x, z, i in ((-10.0, 3.0, 0), (10.6, -8.4, 1)): o.poe('tu_pinheiro', x, z, x * 30, semente=i)
    for x, z, y, i in ((-3.2, 11.2, 20, 0), (3.4, 10.6, 100, 1), (8.4, 0.6, 40, 2), (-7.6, -9.0, 0, 0)): o.poe('ant_monte', x, z, y, semente=i)
    o.posto(3.2, 6.0, 20, 'capanga', 9)
    fecha_lugar(o, [('terraco', (3.4, 10.0, -5.6), (-3, 9.4, 1), 17)])


def serra():
    o = Obra('retransmissor_c', 'TUNDRA/', 'Retransmissor da Serra')
    alto = 4.2
    c = o.corpo('palafita', 0, -4.0, 0, fora=[(alto + 1.6, 'aur_laranja'), (None, 'aur_branco')], te=0.35, moderno=True, alto=True)
    s = c.sala('radio', -4.4, 2.2, -3.0, 3.0, alto, 2.9, piso='nav_vinil', parede='aur_sala', teto='PlankLight', cobre=0.3, laje=0.4)
    v = c.sala('varanda', 2.55, 5.6, -3.3, 5.6, alto, ceu=True, piso='aur_tabua', laje=0.3)
    f = c.sala('frente', -4.7, 2.55, 3.35, 5.6, alto, ceu=True, piso='aur_tabua', laje=0.3)
    c.telhado(-4.4, 2.2, -3.0, 3.0, alto + 3.2, 1.9, 'x', 'aur_telha', 0.5)
    neve_telhado(c, -4.4, 2.2, -3.0, 3.0, alto + 3.2, 1.9, 'x', 0.5, 0.3, semente=6)
    c.escada('fora', 'varanda', 4.1, 5.6 + 22 * 0.3, 's', 1.8, material='madeira', guarda='madeira')
    y, e = alto, 0.07
    c.guardas.append(('madeira', [[(3.1, y, 5.6 - e), (-4.7 + e, y, 5.6 - e), (-4.7 + e, y, 3.42)], [(5.1, y, 5.6 - e), (5.6 - e, y, 5.6 - e), (5.6 - e, y, -3.3 + e), (2.62, y, -3.3 + e)]]))
    c.abre('radio', 'varanda', 'l', 0.6, 1.6, 2.5, tipo='vao')
    c.porta('radio', 'frente', 'n', -2.6, 1.4, 2.5, **rubra)
    c.janela('radio', 'n', 0.4, 2.2, 1.2, 1.0, **reta)
    c.janela('radio', 'o', 0.0, 2.2, 1.2, 1.0, **reta)
    c.janela('radio', 's', 0.6, 2.2, 1.2, 1.0, **reta)
    painel(o, s, 2, 's', -2.8, 0)
    s.encosta('estante_aco', 'l', -1.8)
    s.poe('ant_ninho', -0.2, 0.2, 0)
    luzes(s, (-1.2, 0.0), cor='PlasterCream', alcance=8, forca=1.5)
    s.caixa_saque('ferramentas', 'o', 2.2)
    s.saque(-3.2, 1.0, 'Office')
    s.posto(1.0, -1.6, 0, 'bicho', 8)
    v.saque(4.6, -2.2, 'Hunting')
    o.poe('ant_baterias', -2.6, -5.6, 0, semente=1)
    for x, z, y_ in ((-7.0, 6.6, 0), (7.6, -8.0, 90), (-1.0, -1.6, 200)): o.posto(x, z, y_, 'bicho', 12)

    def fora_():
        with c.quadro() as b:
            for x in (-4.4, -1.1, 2.4, 5.35):
                for z in (-3.0, 0.8, 5.3):
                    b.k.tijolo(x - 0.4, -0.5, z - 0.4, x + 0.4, 0.3, z + 0.4, 'Concrete')
                    b.k.tijolo(x - 0.15, 0.3, z - 0.15, x + 0.15, alto - 0.28, z + 0.15, 'AirlinerOrange')
                    b.solido(x - 0.4, -0.5, z - 0.4, x + 0.4, 0.3, z + 0.4)
                    b.solido(x - 0.15, 0.3, z - 0.15, x + 0.15, alto - 0.28, z + 0.15)
            for x0, x1 in ((-4.4, -1.1), (-1.1, 2.4), (2.4, 5.35)):
                for z in (-3.0,): b.k.viga((x0, 0.6, z), (x1, alto - 0.5, z), 0.09, 0.09, 'SteelGrayDark', 0), b.k.viga((x1, 0.6, z), (x0, alto - 0.5, z), 0.09, 0.09, 'SteelGrayDark', 0)
            for x in (-4.4, 5.35): b.k.viga((x, 0.6, -3.0), (x, alto - 0.5, 0.8), 0.09, 0.09, 'SteelGrayDark', 0), b.k.viga((x, 0.6, 0.8), (x, alto - 0.5, -3.0), 0.09, 0.09, 'SteelGrayDark', 0)
            condensador(b, -3.4, alto + 1.1, -3.36, 180)
            respiro(b, -1.6, alto + 2.3, -3.36, 180, 1.1, 0.6)
            respiro(b, -4.76, alto + 2.3, -2.0, -90, 1.0, 0.6)
            tubulacao(b, [(1.9, 0.0, -3.46), (1.9, alto + 2.8, -3.46), (-0.8, alto + 2.8, -3.46)], 0.07, 'CopperWorn')
            pingentes(b, (-4.7, alto - 0.28, 5.56), (2.8, alto - 0.28, 5.56), 0.4, 0.5, 8)
        b = bloco('hastes')
        for x, z, h, lados_ in ((-8.6, -7.4, 19.0, (0, 200, 290)), (8.4, -3.6, 15.0, (30, 100, 200))):
            mastro_simples(b, x, z, h, lados_)
        for i, d in enumerate(((-3.4, -6.8, 4.0, 1.8, 0.5, 0), (-10.0, -1.0, 2.6, 4.0, 1.1, 10), (9.4, -7.4, 3.4, 2.8, 1.0, 20), (1.0, 0.0, 2.6, 1.8, 0.45, 0))): duna(b, *d, semente=i + 5)
        cabo(b, (-8.35, 14.4, -7.15), (8.15, 13.6, -3.85), 0.8, 0.03, 'CharStrap')
        cabo(b, (-8.35, 11.0, -7.15), (-4.72, alto + 2.6, -5.8), 0.5, 0.03, 'CharStrap')
    o.depois.append(fora_)
    o.ponto(None, 'gancho', 'aurora_luz', -8.6, 19.08, -7.4, 0, 0)
    o.ponto(None, 'gancho', 'aurora_luz', 8.4, 15.08, -3.6, 0, 0)
    chao = acesso(o, [(1.6, 11.6), (4.1, 10.0), (4.1, 8.45)], 2.2)
    chao.chega(4.1, 8.45, 1.2)
    for x, z, y_, i in ((-3.4, 9.4, 20, 0), (8.6, 7.4, 100, 1), (-6.4, -0.6, 90, 2)): o.poe('ant_monte', x, z, y_, semente=i)
    o.poe('ant_placa', -4.0, 12.6, 20, semente=1)
    o.poe('poste_luz', 7.4, 11.6, -90)
    refletores(o, c, (-1.25, alto + 2.5, 3.36, 0), alcance=8, forca=1.1)
    for x, z, i in ((11.6, 9.0, 1), (-12.0, 10.0, 0)): o.poe('tu_pinheiro', x, z, x * 30, semente=i)
    fecha_lugar(o, [('varanda', (5.0, alto + 1.7, 1.0), (-2, alto + 1, -4), 17), ('embaixo', (-7, 1.6, 2), (2, 2, -6), 17)])


def mastro_simples(b, x, z, alto, lados_, cor='AirlinerOrange'):
    b.k.tijolo(x - 0.6, -0.5, z - 0.6, x + 0.6, 0.36, z + 0.6, 'Concrete')
    b.solido(x - 0.6, -0.5, z - 0.6, x + 0.6, 0.36, z + 0.6)
    trelica(b, x - 0.25, x + 0.25, z - 0.25, z + 0.25, 0.3, alto, 1.6, 0.05, 0.022, cor, claro='EyeWhite')
    b.k.tijolo(x - 0.34, alto - 0.02, z - 0.34, x + 0.34, alto + 0.08, z + 0.34, 'SteelGrayDark')
    b.solido(x - 0.27, 0.36, z - 0.27, x + 0.27, alto, z + 0.27)
    for g in lados_:
        u, k = dir_(g, 5.4)
        a = ancora(b, x + u, z + k, 0.9)
        d = Vector((u, 0, k)).normalized() * 0.26
        for h in (alto * 0.55, alto - 0.5): estai(b, (x + d.x, h, z + d.z), a)
    for g, h in ((45, 0.8), (135, 0.66), (225, 0.9)):
        with b.frame(x, alto * h, z, g):
            b.k.tube((0, 0, 0.3), (0, 0, 0.62), 0.04, None, 6, 'SteelGrayDark')
            b.k.tijolo(-0.16, -0.75, 0.6, 0.16, 0.75, 0.74, 'EyeWhite')
            b.k.tijolo(-0.17, 0.75, 0.59, 0.17, 0.79, 0.75, 'Snow')


for nome_, faz_ in (('retransmissor_a', norte), ('retransmissor_b', lago), ('retransmissor_c', serra)):
    if __name__ == '__main__' and nome_ in args(): faz_()
