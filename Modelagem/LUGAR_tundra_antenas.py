from LUGAR_tundra_antenas_kit import *

fundo = -3.3
centro = (4.0, 7.6)
prato = (-22.0, -26.0)
eixoY, raioPrato, foco, passarelaY = 20.65, 16.0, 13.0, 14.6
trilho_ = 13.0
rampa = math.sqrt(0.5)
face16 = math.cos(math.pi / 16)


def base(o):
    c = o.corpo('base', 0, 0, 0, fora=faixas, te=0.35, moderno=True, cor_soco='ConcreteDark')
    tun = dict(h=2.6, cobre=0.3, laje=0.4, piso='nav_piso', parede='aur_tunel', teto='Concrete')
    boca = 7.7 * face16
    c.sala('porao_o', -33.6, -30.0, 1.0, 9.0, fundo, **tun)
    c.sala('tunel_o', -29.65, centro[0] - boca - 0.36, 6.5, 8.7, fundo, **tun)
    c.sala('tunel_l', centro[0] + boca + 0.36, 27.65, 6.5, 8.7, fundo, **tun)
    c.sala('porao_l', 28.0, 31.6, 1.0, 9.0, fundo, **tun)
    c.sala('tunel_s', -23.1, -20.9, -20.8, 6.15, fundo, **tun)
    c.sala('desvio', -20.55, -14.4, -8.6, -2.6, fundo, **tun)
    c.sala('porao_s', -23.9, -20.3, -29.4, -21.15, fundo, **tun)
    c.abre('tunel_o', 'porao_o', 'o', 7.6, 1.7, 2.45, **livre)
    c.abre('tunel_l', 'porao_l', 'l', 7.6, 1.7, 2.45, **livre)
    c.abre('tunel_s', 'tunel_o', 'n', -22.0, 1.7, 2.45, **livre)
    c.abre('tunel_s', 'porao_s', 's', -22.0, 1.7, 2.45, **livre)
    c.porta('desvio', 'tunel_s', 'o', -5.6, 1.4, 2.45, **rubra)
    c.abre('tunel_o', 'fora', 'l', 7.6, 1.7, 2.45, **livre)
    c.abre('tunel_l', 'fora', 'o', 7.6, 1.7, 2.45, **livre)
    alojamento(o, c)
    gerador(o, c)
    pivo(o, c)
    return c


def alojamento(o, c):
    y = 0.9
    op = dict(y=y, h=2.9, cobre=0.3, laje=0.4, teto='PlankLight')
    claro = dict(op, teto='PlasterWhite')
    c.sala('escada_o', -33.6, -30.0, 1.0, 9.0, piso='nav_vinil', parede='aur_sala', fundo=1.9, **claro)
    c.sala('banho', -33.6, -30.0, 9.35, 13.0, piso='nav_vinil_verde', parede='azulejo', **claro)
    c.sala('refeitorio', -42.55, -33.95, 1.0, 13.0, piso='aur_tabua', parede='aur_quarto', vigas='x', **op)
    c.sala('cozinha', -50.0, -42.9, 7.35, 13.0, piso='nav_vinil', parede='aur_sala', **claro)
    c.sala('dormitorio', -50.0, -42.9, 1.0, 7.0, piso='aur_tabua', parede='aur_quarto', **op)
    c.sala('vestibulo', -40.0, -36.4, 13.35, 15.65, y, 2.7, piso='nav_vinil', parede='aur_sala', cobre=0.3, laje=0.4)
    c.sala('varanda', -42.0, -34.4, 16.0, 18.5, y, ceu=True, piso='aur_tabua', laje=0.3)
    c.telhado(-50.0, -30.0, 1.0, 13.0, y + 3.2, 2.7, 'x', 'aur_telha', 0.6)
    neve_telhado(c, -50.0, -30.0, 1.0, 13.0, y + 3.2, 2.7, 'x', 0.6, 0.3, semente=3)
    neve_plana(c, -40.2, -36.2, 14.2, 15.95, y + 3.0, 0.28, 5)
    c.escada('fora', 'varanda', -38.2, 19.7, 's', 2.0, material='madeira', guarda='madeira')
    c.guardas.append(('madeira', [[(-39.3, y, 18.42), (-41.92, y, 18.42), (-41.92, y, 16.05)], [(-37.1, y, 18.42), (-34.48, y, 18.42), (-34.48, y, 16.05)]]))
    c.porta('vestibulo', 'varanda', 'n', -38.2, 1.4, 2.45, **rubra)
    c.porta('refeitorio', 'vestibulo', 'n', -38.2, 1.4, 2.45, **aco)
    c.porta('refeitorio', 'escada_o', 'l', 7.6, 1.4, 2.45, **aco)
    c.porta('banho', 'refeitorio', 'o', 11.2, 1.3, 2.45, **aco)
    c.abre('refeitorio', 'cozinha', 'o', 10.6, 2.2, 2.5, tipo='vao')
    c.porta('dormitorio', 'refeitorio', 'l', 4.6, 1.3, 2.45, **aco)
    enche_escada(c, -33.6, 1.0, 2.85, 6.0, fundo, -1.6)
    c.escada('porao_o', 'escada_o', -30.84, 6.1, 's', 1.68, 'U', 'concreto', 'd', 'amarelo', degraus=22)
    for u in (-40.8, -35.7): c.janela('refeitorio', 's', u, 2.0, 1.3, 0.95, **reta)
    c.janela('dormitorio', 's', -46.5, 2.2, 1.2, 1.0, **reta)
    c.janela('dormitorio', 'o', 4.0, 2.0, 1.2, 1.0, **reta)
    c.janela('cozinha', 'n', -46.6, 2.2, 1.2, 1.15, **reta)
    c.janela('cozinha', 'o', 10.2, 1.8, 1.2, 1.15, **reta)
    c.janela('banho', 'l', 11.2, 1.1, 0.8, 1.6, **reta)
    c.janela('escada_o', 'l', 7.6, 1.4, 1.2, 1.1, **reta)
    for x in (-49.6, -46.4, -43.0, -39.6, -36.4):
        for z in (1.2, 4.9, 9.1, 12.8): c.solido(x - 0.16, x + 0.16, z - 0.16, z + 0.16, -0.8, 0.5, 'SteelGrayDark')
    for x in (-41.7, -34.7): c.solido(x - 0.12, x + 0.12, 18.1, 18.34, -0.8, 0.6, 'WoodDark')
    for x in (-39.8, -36.6): c.solido(x - 0.14, x + 0.14, 15.2, 15.48, -0.8, 0.5, 'SteelGrayDark')
    s = c.salas['refeitorio']
    s.lareira('s', -38.25, ate=8.2)
    luzes(s, (-38.2, 9.4), (-38.2, 4.6), cor='TorchGlow', alcance=9.5, forca=2.0, nome='com_pendente')
    s.poe('ant_mesa_posta', -38.2, 8.6, 0)
    for u, lado in ((-0.8, 1), (0.0, 1), (0.8, 1), (-0.8, -1), (0.8, -1)): s.poe('cadeira_jantar', -38.2 + u, 8.6 + lado * 0.96, 0 if lado < 0 else 180, semente=1, livre='cadeira puxada para a mesa posta')
    s.poe('cadeira_jantar', -37.2, 6.5, 140, semente=1)
    s.poe('poltrona_sala', -36.4, 3.9, 215, semente=1)
    s.poe('poltrona_sala', -40.2, 3.8, 145, semente=1)
    s.encosta('estante_livros', 'l', 3.4)
    s.encosta('com_quadro', 'l', 9.45, 1.4, semente=0)
    s.encosta('com_quadro', 'n', -40.9, 1.4, semente=2)
    s.encosta('violao', 'n', -35.0)
    s.poe('com_tapete', -38.25, 3.9, 0, semente=1)
    s.saque(-41.2, 6.4, 'Living')
    s.saque(-35.0, 6.0, 'Kitchen')
    s.posto(-40.6, 7.0, 60, 'capanga', 9)
    q = c.salas['vestibulo']
    q.encosta('cabide', 'o', 14.1)
    q.encosta('banqueta', 'l', 14.3)
    luzes(q, (-38.2, 14.5), yaw=90, cor='TorchGlow', alcance=6, forca=1.3)
    q = c.salas['cozinha']
    q.encosta('fogao_gas', 'n', -44.3, semente=1)
    q.encosta('armario_cozinha_baixo', 'n', -45.2, semente=1)
    q.encosta('pia_cozinha', 'n', -46.6, semente=1)
    q.encosta('armario_cozinha_baixo', 'n', -47.8, semente=1)
    q.encosta('geladeira_cidade', 'n', -49.2, semente=1)
    q.encosta('estante_potes', 's', -48.6)
    q.poe('mesa_cozinha', -46.4, 9.6, 0)
    luzes(q, (-46.4, 10.0), cor='PlasterCream', alcance=8)
    q.caixa_saque('mercado', 's', -45.6)
    q.saque(-44.4, 8.6, 'Kitchen')
    q = c.salas['dormitorio']
    q.encosta('beliche_bordo', 'n', -48.6, semente=0)
    q.encosta('beliche_bordo', 'n', -46.0, semente=0)
    q.encosta('beliche_bordo', 's', -48.9, semente=1)
    q.encosta('guarda_roupa', 'n', -43.95, semente=0)
    q.poe('com_tapete', -46.4, 4.0, 0, semente=2)
    luzes(q, (-46.4, 4.0), cor='TorchGlow', alcance=8, forca=1.6, nome='com_pendente')
    q.caixa_saque('roupas', 'l', 2.5)
    q.saque(-44.0, 5.8, 'Bedroom')
    q = c.salas['banho']
    q.encosta('chuveiro_box', 'n', -30.7)
    q.encosta('vaso_sanitario', 'l', 10.0, semente=0)
    q.encosta('pia_banheiro', 'n', -32.4, 0.43)
    luzes(q, (-31.8, 11.2), alcance=6)
    q.saque(-32.6, 9.9, 'Bathroom')
    q = c.salas['escada_o']
    q.encosta('extintor', 'n', -32.9, 0.9)
    luzes(q, (-31.8, 7.8), alcance=7)
    conduites(q, 2.66)
    q = c.salas['varanda']
    q.encosta('pilha_lenha', 's', -35.4)
    q.encosta('banco', 's', -41.0)
    refletores(o, c, (-36.9, 3.3, 16.0, 0), alcance=9, forca=1.0)

    def letras():
        with c.quadro() as b:
            escrita(b, 'ALOJAMENTO', -45.6, 3.35, 13.362, 0, 0.5, 'SteelGrayDark')
            pingentes(b, (-40.3, y + 3.0, 16.0), (-36.1, y + 3.0, 16.0), 0.3, 0.3, 4)
    o.depois.append(letras)


def gerador(o, c):
    y = 0.3
    c.sala('escada_l', 28.0, 31.6, 1.0, 9.0, y, 3.0, piso='nav_piso', parede='aur_maquina', teto='PlasterWhite', cobre=0.4)
    s = c.sala('gerador', 31.95, 42.6, -0.2, 9.0, y, 3.9, piso='nav_piso', parede='aur_maquina', teto='Concrete', cobre=0.3)
    e = c.sala('estufa', 31.95, 42.6, -9.4, -0.55, y, 3.3, piso='nav_vinil', parede='aur_sala', teto='PlasterWhite', cobre=0.3)
    c.telhado(31.95, 42.6, -0.2, 9.0, y + 4.2, 2.0, 'z', 'aur_telha', 0.55)
    c.telhado(31.95, 42.6, -9.4, -0.9, y + 3.6, 2.0, 'z', 'aur_telha', 0.3)
    neve_telhado(c, 31.95, 42.6, -0.2, 9.0, y + 4.2, 2.0, 'z', 0.55, 0.28, semente=8)
    neve_telhado(c, 31.95, 42.6, -9.4, -1.7, y + 3.6, 2.0, 'z', 0.3, 0.26, semente=9)
    neve_plana(c, 27.8, 30.9, 0.8, 9.2, y + 3.4, 0.3, 6)
    c.porta('escada_l', 'fora', 'n', 29.8, 1.4, 2.5, **rubra)
    c.porta('gerador', 'escada_l', 'o', 7.7, 1.4, 2.5, **aco)
    c.porta('gerador', 'fora', 'n', 38.0, 2.4, 2.8, **rubra)
    c.porta('estufa', 'gerador', 'n', 33.6, 1.4, 2.5, **aco)
    c.porta('estufa', 'fora', 's', 37.3, 1.4, 2.5, **rubra)
    enche_escada(c, 28.0, 1.0, 3.1, 6.0, fundo, -1.9)
    c.escada('porao_l', 'escada_l', 30.76, 6.1, 's', 1.68, 'U', 'concreto', 'd', 'amarelo', degraus=20)
    c.janela('gerador', 'l', 3.2, 3.0, 1.0, 2.4, **reta)
    for u in (-7.5, -2.9): c.janela('estufa', 'l', u, 2.0, 1.7, 0.9, **reta)
    for u in (-7.5, -2.9): c.janela('estufa', 'o', u, 2.0, 1.7, 0.9, **reta)
    c.janela('escada_l', 'o', 4.0, 2.0, 1.0, 1.9, **reta)
    s.poe('nav_motor', 39.0, 2.6, 0)
    s.poe('gerador', 35.2, 2.0, 90)
    s.encosta('painel_eletrico', 'l', 6.9)
    s.encosta('ant_baterias', 'n', 34.6, semente=0)
    s.encosta('extintor', 'n', 36.2, 0.9)
    s.encosta('tambor', 'l', 0.6)
    s.encosta('estante_aco', 'o', 1.4)
    luzes(s, (35.6, 6.6), (40.2, 6.6), (37.0, 1.6), alcance=10, forca=1.9)
    s.caixa_saque('ferramentas', 'o', 4.4)
    s.saque(41.4, 8.2, 'Tools')
    s.saque(33.0, 3.0, 'Garage')
    s.posto(37.2, 6.4, 0, 'guarda', 9)
    conduites(s, 3.6)
    e.encosta('ant_secador', 'n', 37.2, semente=0)
    e.encosta('ant_horta', 'l', -5.2)
    e.poe('ant_horta', 36.6, -5.2, 90)
    e.poe('bancada_carpinteiro', 39.4, -3.0, 0)
    e.encosta('bancada_oficina', 's', 34.2)
    e.encosta('estante_aco', 's', 40.4, semente=1)
    e.encosta('com_bancada_radio', 'o', -5.3)
    luzes(e, (35.0, -5.0), (39.6, -5.0), cor='PlasterCream', alcance=9, forca=1.9)
    e.caixa_saque('ferramentas', 'l', -8.3)
    e.saque(40.6, -6.6, 'Office')
    e.saque(33.2, -2.2, 'Tools')
    e.posto(38.4, -6.6, 180, 'bicho', 10)
    luzes(c.salas['escada_l'], (29.8, 7.8), alcance=7)
    refletores(o, c, (38.0, 3.5, 9.35, 0), (29.8, 2.95, 9.35, 0), (37.3, 3.0, -9.75, 180), alcance=11, forca=1.2)

    def fora_():
        with c.quadro() as b:
            escrita(b, 'GERADOR', 34.4, 3.35, 9.362, 0, 0.5, 'SteelGrayDark')
            escrita(b, 'ESTUFA', 40.6, 2.9, -9.762, 180, 0.44, 'SteelGrayDark')
            for x in (35.2, 39.0):
                b.k.tube((x, y + 1.3, 1.3), (x, 8.0, 1.3), 0.17, None, 12, 'CopperWorn')
                b.k.tube((x, 7.95, 1.3), (x, 8.3, 1.3), 0.26, 0.2, 12, 'SteelGrayDark')
                b.solido(x - 0.17, 6.0, 1.13, x + 0.17, 8.3, 1.47)
                b.marca('fumaca', '', x, 8.4, 1.3, 0, 0.4, 6)
            pingentes(b, (28.0, y + 3.4, 9.36), (31.4, y + 3.4, 9.36), 0.3, 0.35, 2)
    o.depois.append(fora_)


def pivo(o, c):
    y = 0.3
    s = c.sala('pivo', -27.6, -16.4, -31.0, -21.2, y, 3.9, piso='nav_piso', parede='aur_maquina', teto='Concrete', cobre=0.4)
    enche_escada(c, -23.9, -29.4, -27.0, -24.1, fundo, -1.9)
    c.escada('porao_s', 'pivo', -21.14, -24.0, 's', 1.68, 'U', 'concreto', 'd', 'amarelo', degraus=20)
    c.porta('pivo', 'fora', 'n', -18.2, 1.4, 2.5, **rubra)
    c.porta('pivo', 'fora', 's', -26.2, 1.4, 2.5, **rubra)
    c.janela('pivo', 'o', -25.4, 2.4, 1.1, 1.6, **reta)
    c.janela('pivo', 'l', -28.0, 2.4, 1.1, 1.6, **reta)
    s.encosta('com_bancada_radio', 'o', -28.6)
    s.encosta('painel_eletrico', 's', -18.2)
    s.encosta('rack_servidor', 'l', -23.3)
    s.encosta('rack_servidor', 'l', -25.4, semente=1)
    luzes(s, (-25.8, -25.4), (-18.4, -25.4), (-22, -29.9), alcance=9.5, forca=1.3)
    s.caixa_saque('ferramentas', 'n', -25.4)
    s.saque(-25.4, -24.0, 'Tools')
    s.saque(-18.0, -23.0, 'Office')
    s.posto(-25.6, -26.6, 90, 'guarda', 8)
    refletores(o, c, (-18.2, 3.0, -20.85, 0), (-26.2, 3.0, -31.35, 180), alcance=10, forca=1.2)
    neve_plana(c, -27.8, -23.2, -31.1, -21.0, y + 4.3, 0.28, 11)
    neve_plana(c, -20.8, -16.2, -31.1, -21.0, y + 4.3, 0.28, 12)


def tuneis(o, c):
    s = c.salas
    luzes(s['tunel_o'], (-26.0, 7.6), (-17.0, 7.6), (-8.4, 7.6), yaw=90, cor='PlasterCream', alcance=7.5, forca=1.5)
    luzes(s['tunel_l'], (15.6, 7.6), (23.8, 7.6), yaw=90, cor='PlasterCream', alcance=7.5, forca=1.5)
    luzes(s['tunel_s'], (-22, 1.4), (-22, -5.6), (-22, -11.6), (-22, -17.6), cor='PlasterCream', alcance=7.5, forca=1.5)
    for n, x, z in (('porao_o', -31.8, 7.8), ('porao_l', 29.8, 7.8), ('porao_s', -22.1, -22.4)): luzes(s[n], (x, z), alcance=7)
    q = s['desvio']
    luzes(q, (-17.5, -5.6), cor='TorchGlow', alcance=8.5, forca=1.8, nome='com_pendente')
    q.encosta('ant_champanhe', 's', -19.6, semente=0)
    q.encosta('ant_champanhe', 's', -18.5, semente=1)
    q.encosta('estante_aco', 's', -16.8)
    q.encosta('ant_champanhe', 'l', -4.0, semente=1)
    q.poe('com_mesa_bar', -17.3, -5.4, 0, semente=0)
    q.poe('com_cadeira_bar', -16.5, -5.4, -90, semente=0)
    q.poe('com_cadeira_bar', -18.1, -5.4, 90, semente=0)
    q.encosta('caixote', 'n', -19.8)
    q.caixa_saque('arsenal', 'l', -7.2)
    q.saque(-15.4, -3.4, 'Military')
    q.posto(-18.9, -4.0, -90, 'capanga', 7)

    def bandeja(b, eixo, fixo, u0, u1, lado):
        n = max(1, round((u1 - u0) / 1.6))
        for h in (0.95, 1.35):
            y = fundo + h
            for i in range(n + 1):
                u, v = u0 + 0.1 + (u1 - u0 - 0.2) * i / n, sorted((fixo, fixo + lado * 0.2))
                if eixo == 'x': b.d.tijolo(u - 0.02, y - 0.03, v[0], u + 0.02, y, v[1], 'SteelGrayDark')
                else: b.d.tijolo(v[0], y - 0.03, u - 0.02, v[1], y, u + 0.02, 'SteelGrayDark')
            for i, cor in enumerate(('CharStrap', 'AirlinerOrange', 'BossReserved02')):
                w = fixo + lado * (0.05 + i * 0.055)
                p, q = ((u0, y + 0.024, w), (u1, y + 0.024, w)) if eixo == 'x' else ((w, y + 0.024, u0), (w, y + 0.024, u1))
                b.d.tube(p, q, 0.025, None, 5, cor, (True, True), True)

    def cabos():
        with c.quadro() as b:
            a, d = s['tunel_o'].caixa[:2]
            bandeja(b, 'x', 8.7, a, d, -1)
            bandeja(b, 'x', 6.5, a, -23.3, 1)
            bandeja(b, 'x', 6.5, -20.7, d, 1)
            bandeja(b, 'x', 8.7, *s['tunel_l'].caixa[:2], -1)
            bandeja(b, 'z', -23.1, -20.8, 6.15, 1)
            for t, x, z, g, w in (('CENTRAL', -5.2, 8.69, 180, 1.1), ('ALOJAMENTO', -28.2, 8.69, 180, 1.5), ('ANTENA', -19.4, 6.51, 0, 1.1), ('GERADOR', 26.0, 8.69, 180, 1.2)): placa_mer(b, t, x, fundo + 1.9, z, g, w, 0.3, 'AirlinerOrange', 'EyeWhite')
    o.depois.append(cabos)


def facha(s, nome, ang, u=0.0, y=0.0, **op):
    p = acervo[nome]
    d, a = s.caixa[3] * face16 - (p.d / 2 if p.onde != 'parede' else 0) - 0.03, math.radians(ang)
    return s.poe(nome, math.sin(a) * d + math.cos(a) * u, math.cos(a) * d - math.sin(a) * u, ang + 180, y, **op)


def central(o):
    t = o.torre('central', *centro, fora=[(1.0, 'aur_base'), (4.3, 'aur_laranja'), (None, 'aur_branco')], te=0.5, n=16, moderno=True, cor_soco='ConcreteDark')
    r = 7.2
    p = t.disco('porao', r, fundo, 2.9, piso='nav_piso', parede='aur_tunel', teto='Concrete', cobre=0.2)
    e = t.disco('escuta', r, 0.3, 3.9, piso='nav_vinil', parede='aur_escuta', teto='PlasterWhite')
    m = t.disco('sala_mapa', r, 4.7, 3.5, piso='aur_tabua', parede='aur_quarto', teto='PlasterWhite')
    v = t.disco('terraco', r, 8.7, ceu=True, piso='nav_piso', laje=0.5)
    t.parapeito(v, 1.05, 0.3, cor='AirlinerOrange')
    t.curva('porao', 'escuta', 110, 1, 1.5, 'concreto', 'amarelo')
    t.curva('escuta', 'sala_mapa', 200, 1, 1.5, 'concreto', 'amarelo')
    t.curva('sala_mapa', 'terraco', 310, 1, 1.5, 'concreto', 'amarelo')
    t.porta('escuta', 'fora', 0, w=2.0, h=2.6, **rubra)
    t.porta('escuta', 'fora', 90, w=1.5, h=2.5, **rubra)
    for a in (90, 270): t.abre('porao', 'fora', a, w=1.7, h=2.45, tipo='vao')
    for a in (22.5, 45.0, 67.5): t.janela('escuta', a, w=2.2, h=1.35, y=1.5, **reta)
    t.janela_livre('sala_mapa', (22.5, 45, 67.5, 90, 112.5), 2.2, 1.7, 0.95, menos=(157.5, 180, 202.5, 247.5, 270, 292.5), **reta)
    e.poe('ant_console_mestre', 0, -1.9, 0)
    o.ponto(e, 'gancho', 'aurora_central', 0.0, 0.3, -1.5, 0, 1.3, 0.6)
    e.poe('cadeira_escritorio', -2.4, 0.4, 150)
    for i, g in enumerate((22.5, 45.0, 67.5)):
        facha(e, 'ant_console', g, semente=i)
        e.poe('cadeira_escritorio', *dir_(g, r * face16 - 1.75), g)
    for i, g in enumerate((292.5, 315.0, 337.5)):
        for u in (-0.64, 0.64):
            if g < 337 or u < 0: facha(e, 'ant_fitas', g, u, semente=(i * 2 + (u > 0)) % 3)
    facha(e, 'relogio_parede', 180, 0, 2.6)
    luzes(e, (0, 2.4), (-3.4, -0.6), (3.4, -0.6), (0, -4.6), alcance=9, forca=1.6)
    e.saque(*dir_(330, 4.4), 'Office')
    e.saque(*dir_(70, 3.8), 'Office')
    e.posto(*dir_(300, 3.6), 20, 'capanga', 9)
    o.caixa(e, 'ferramentas', *dir_(180, 6.4), 0)
    m.poe('ant_mapa_escuta', 0.0, -0.9, 0)
    facha(m, 'ant_quadro_barcos', 180.0, 0, 0.85)
    m.poe('ant_champanhe', *dir_(135, 5.9), 315, semente=0)
    m.poe('com_mesa_bar', 2.5, 3.0, 0, semente=0)
    for g in (30, 150, 270): m.poe('cadeira', 2.5 + dir_(g, 1.18)[0], 3.0 + dir_(g, 1.18)[1], g + 180)
    facha(m, 'sofa_saguao', 90, semente=0)
    facha(m, 'com_bancada_radio', 45)
    facha(m, 'rack_servidor', 22.5)
    luzes(m, (2.5, 3.0), (-3.0, 1.2), (0, -4.4), cor='TorchGlow', alcance=9.5, forca=1.9, nome='com_pendente')
    o.caixa(m, 'arsenal', *dir_(157.5, 6.3), 337.5)
    m.saque(*dir_(60, 3.0), 'Office')
    m.saque(*dir_(200, 4.0), 'Military')
    m.posto(*dir_(135, 3.6), 0, 'capanga', 8)
    v.poe('ant_radome', -1.2, -0.6, 0)
    v.poe('ant_prato', 4.0, -3.2, 140, semente=0)
    v.poe('nav_holofote_teto', *dir_(30, 5.9), 30, cor='Flash', alcance=18, forca=3.0)
    v.posto(*dir_(60, 4.4), 0, 'capanga_atirador', 6)
    v.saque(*dir_(190, 5.6), 'Hunting')
    facha(p, 'ant_baterias', 0, 0, semente=1)
    facha(p, 'ant_baterias', 337.5, 0, semente=0)
    facha(p, 'painel_eletrico', 22.5)
    facha(p, 'estante_aco', 202.5)
    facha(p, 'estante_aco', 225, semente=1)
    o.caixa(p, 'ferramentas', *dir_(315, 6.2), 135)
    luzes(p, (0, 3.4), (0, -3.4), (-4.2, 0), (4.2, 0), alcance=8, forca=1.5)
    p.saque(1.4, 1.6, 'Tools')
    p.posto(0, 0.6, 90, 'guarda', 8)

    def casca():
        b = bloco('central_fora')
        with b.frame(centro[0], 0, centro[1]):
            aba(b, 7.6, 7.86, 4.24, 4.5, gelo=0)
            aba(b, 7.6, 7.95, 8.42, 8.72)
            w = 7.7 * face16
            b.k.tijolo(-1.7, 3.1, w - 0.02, 1.7, 3.28, w + 1.5, 'AirlinerOrange')
            b.solido(-1.7, 3.1, w - 0.02, 1.7, 3.28, w + 1.5)
            for s in (-1, 1): b.k.tube((s * 1.5, 3.14, w + 1.3), (s * 1.4, 2.3, w - 0.05), 0.05, None, 6, 'SteelGrayDark')
            with b.frame(0, 3.28, w + 0.75): neve_placa(b, 3.3, 1.44, 0.24, 0.35, 3)
            placa_mer(b, 'CENTRAL DE ESCUTA', 0, 3.88, w + 0.03, 0, 2.5, 0.5, 'ClothNavy', 'EyeWhite')
            luz(b, 0, 2.9, w + 1.2, 'TorchGlow', 9, 2.0)
    o.depois.append(casca)
    return t


def bowl(x, v):
    q = (x * x + v * v) / (4 * foco)
    return Vector((x, eixoY + 1.77 + rampa * v + rampa * q, 1.77 - rampa * v + rampa * q))


def noPrato(r, a): return bowl(math.cos(a) * r, math.sin(a) * r)


def normalPrato(r, a): return (Vector((0, rampa, rampa)) - (Vector((1, 0, 0)) * math.cos(a) * r + Vector((0, rampa, -rampa)) * math.sin(a) * r) / (2 * foco)).normalized()


def concha(b):
    n, rs = 48, (1.2, 3.6, 6.2, 8.9, 11.4, 13.8, raioPrato)
    eixo_ = Vector((0, rampa, rampa))
    P = [[(noPrato(r, math.tau * i / n), normalPrato(r, math.tau * i / n)) for i in range(n)] for r in rs]
    for k in range(len(rs) - 1):
        for i in range(n):
            j = (i + 1) % n
            q = [P[k][i], P[k + 1][i], P[k + 1][j], P[k][j]]
            m = sum((w for _, w in q), Vector())
            vira(b.k, [p for p, _ in q], 'EyeWhite', m)
            vira(b.k, [p - w * 0.1 for p, w in q], 'WolfGray', -m)
        for i in range(0, n, 2): b.casco([p - w * h for p, w in (P[k][i], P[k + 1][i], P[k + 1][(i + 2) % n], P[k][(i + 2) % n]) for h in (0.0, 0.14)])
    for k in range(1, len(rs) - 1):
        for i in range(0, n): tubo(b, P[k][i][0], P[k][(i + 1) % n][0], 0.03, 'WolfGray', 'd', 3)
    for i in range(0, n, 4):
        for k in range(len(rs) - 1): tubo(b, P[k][i][0], P[k + 1][i][0], 0.03, 'WolfGray', 'd', 3)
    for i in range(n): b.k.tube(P[-1][i][0], P[-1][(i + 1) % n][0], 0.17, None, 6, 'AirlinerOrange', (False, False))
    c0 = bowl(0, 0)
    b.k.tube(c0 - eixo_ * 0.9, c0 + eixo_ * 0.16, 1.5, 1.32, 20, 'SteelGrayDark')
    tras = lambda r, a: noPrato(r, a) - normalPrato(r, a) * (0.14 + 1.5 * (1 - (r / raioPrato) ** 1.6))
    for i in range(24):
        a = math.tau * i / 24
        pts = [noPrato(r, a) - normalPrato(r, a) * 0.13 for r in rs]
        fora = [tras(r, a) for r in rs]
        for k in range(len(rs) - 1):
            tubo(b, pts[k], pts[k + 1], 0.07, 'SteelGrayLight')
            tubo(b, fora[k], fora[k + 1], 0.08, 'SteelGrayDark')
            tubo(b, fora[k], pts[k + 1], 0.05, 'SteelGrayLight')
            tubo(b, pts[k], fora[k], 0.05, 'SteelGrayLight')
        for r in (3.6, 8.9, 13.8): tubo(b, tras(r, a), tras(r, a + math.tau / 24), 0.06, 'SteelGrayDark')
    f = c0 + eixo_ * (foco - 0.4)
    for i in range(4):
        p = noPrato(12.4, math.tau * (i + 0.5) / 4)
        b.k.tube(p - (f - p).normalized() * 0.1, f, 0.17, 0.12, 8, 'AirlinerOrange')
    for a, d, r0, r1, cor in ((-0.9, 1.1, 0.95, 0.95, 'EyeWhite'), (-1.25, -0.9, 0.55, 0.95, 'AirlinerOrange'), (1.1, 1.4, 0.95, 0.4, 'AirlinerOrange')): b.k.tube(f + eixo_ * a, f + eixo_ * d, r0, r1, 16, cor)
    topo, cume = f + eixo_ * 1.35, noPrato(raioPrato, math.pi / 2)
    luz_topo(b, topo.x, topo.y - 0.05, topo.z, 0.75, 34, 4.0)
    luz_topo(b, cume.x, cume.y + 0.1, cume.z, 0.75, 30, 3.0)
    return f - eixo_ * 1.6


def garfo(b):
    y1 = 1.55

    def viga(p, q, w=0.55, cor='AirlinerOrange'):
        p, q = Vector(p), Vector(q)
        b.k.viga(p, q, w, w, cor, 0.04)
        d = (q - p).normalized()
        l = d.cross(Vector((0, 1, 0)))
        l = (l if l.length > 0.1 else Vector((1, 0, 0))).normalized() * w / 2
        h = l.cross(d).normalized() * w / 2
        b.casco([v + l * s + h * r for v in (p, q) for s in (-1, 1) for r in (-1, 1)] + ([v + Vector((0, w / 2 + 0.5, 0)) for v in (p, q)] if abs(d.y) < 0.2 else []))
    fino = lambda p, q, w=0.18, cor='SteelGrayDark': b.k.viga(tuple(p), tuple(q), w, w, cor, 0)
    perna = lambda sx, sz, f: Vector((sx * 9.2, y1, sz * 9.2)).lerp(Vector((sx * 8.0, eixoY - 0.5, sz * 0.5)), f)
    for sx in (-1, 1):
        for sz in (-1, 1):
            with b.frame(sx * 9.2, 0, sz * 9.2, math.degrees(math.atan2(sx, sz))):
                b.k.tijolo(-1.5, 0.75, -0.55, 1.5, 1.6, 0.55, 'AirlinerOrange')
                b.k.tijolo(-1.62, 0.95, -0.62, 1.62, 1.1, 0.62, 'SteelGrayDark')
                for u in (-0.85, 0.85):
                    b.k.tube((u, 0.66, -0.22), (u, 0.66, 0.22), 0.36, None, 16, 'SteelGrayLight')
                    b.k.tube((u, 0.66, -0.36), (u, 0.66, 0.36), 0.12, None, 10, 'SteelGrayDark')
                    for s in (-1, 1): b.k.tijolo(u - 0.2, 0.5, s * 0.42 - 0.07, u + 0.2, 0.96, s * 0.42 + 0.07, 'SteelGrayDark')
                b.solido(-1.62, 0.3, -0.62, 1.62, 2.6, 0.62)
            viga(perna(sx, sz, 0), perna(sx, sz, 1), 0.62)
        for f in (0.28, 0.58): viga(perna(sx, -1, f), perna(sx, 1, f), 0.4, 'EyeWhite')
        for f0, f1 in ((0.0, 0.28), (0.28, 0.58)): fino(perna(sx, -1, f0), perna(sx, 1, f1)), fino(perna(sx, 1, f0), perna(sx, -1, f1))
        x = sx * 8.0
        b.k.tijolo(x - 0.7, eixoY - 1.0, -0.9, x + 0.7, eixoY + 0.9, 0.9, 'AirlinerOrange')
        b.k.tube((x - sx * 1.0, eixoY, 0), (x + sx * 1.0, eixoY, 0), 0.62, None, 18, 'SteelGrayDark')
        b.k.tube((x + sx * 0.95, eixoY, 0), (x + sx * 1.08, eixoY, 0), 0.4, None, 14, 'SteelGrayLight')
        viga((sx * 9.2, y1 + 0.1, -9.2), (sx * 9.2, y1 + 0.1, 9.2), 0.5)
    for sz in (-1, 1):
        viga((-9.2, y1 + 0.1, sz * 9.2), (9.2, y1 + 0.1, sz * 9.2), 0.5)
        viga(perna(-1, sz, 0.28), perna(1, sz, 0.28), 0.45, 'EyeWhite')
        for s in (-1, 1): fino(perna(s, sz, 0), perna(-s, sz, 0.28))
    b.k.tube((-7.4, eixoY, 0), (7.4, eixoY, 0), 0.55, None, 14, 'AirlinerOrange')
    ex = Vector((0, rampa, rampa))
    for sx in (-1, 1):
        for x, v, w, d in ((6.2, 0, 0.35, 0.12), (4.6, 6.2, 0.26, 0.12), (4.6, -6.2, 0.26, 0.12)): fino((sx * 5.0, eixoY, 0), bowl(sx * x, v) - ex * d, w)
    fino((0, eixoY, 0), bowl(0, 0) - ex * 0.7, 1.3)
    R, meio = 7.6, Vector((0, eixoY, 0))
    arco = [Vector((0, eixoY - math.cos(math.radians(a)) * R, -math.sin(math.radians(a)) * R)) for a in range(-14, 97, 5)]
    dente = [p + (p - meio).normalized() * 0.24 for p in arco]
    for i in range(len(arco) - 1): b.k.viga(arco[i], arco[i + 1], 0.5, 0.42, 'AirlinerOrange', 0), b.k.viga(dente[i], dente[i + 1], 0.3, 0.12, 'SteelGrayDark', 0)
    for k in (1, 8, 15, 21): fino(arco[k], meio, 0.24)
    for s in (-1, 1): b.k.tijolo(min(s * 0.24, s * 1.9), eixoY - 0.9, -R - 0.7, max(s * 0.24, s * 1.9), eixoY + 0.9, -R + 0.7, 'ConcreteDark')
    plat = eixoY - R - 0.75
    f = (plat - 0.35 - y1) / (eixoY - 0.5 - y1)
    for sx in (-1, 1):
        viga(perna(sx, -1, f), perna(sx, 1, f), 0.42, 'EyeWhite')
        viga((perna(sx, 1, f).x, plat - 0.35, 0), (0, plat - 0.35, 0), 0.42, 'EyeWhite')
    b.k.tijolo(-1.4, plat - 0.14, -1.0, 1.4, plat, 1.0, 'SteelGrayDark')
    b.solido(-1.4, plat - 0.14, -1.0, 1.4, plat, 1.0)
    for s in (-1, 1): b.k.tijolo(s * 0.75 - 0.4, plat, -0.5, s * 0.75 + 0.4, plat + 0.85, 0.5, 'EyeWhite')
    b.k.tube((-0.4, plat + 0.45, 0), (0.4, plat + 0.45, 0), 0.32, None, 14, 'SteelGrayLight')
    b.k.tube((0, 4.55, 0), (0, plat - 0.5, 0), 0.5, None, 14, 'EyeWhite')
    for h in (5.6, 7.4, 9.2, 11.0): b.k.tube((0, h, 0), (0, h + 0.16, 0), 0.62, None, 14, 'AirlinerOrange')
    b.solido(-0.5, 4.55, -0.5, 0.5, plat, 0.5)


def anelTrilho(b):
    n = 48
    ponto = lambda r, i, y: Vector((math.sin(math.tau * i / n) * r, y, math.cos(math.tau * i / n) * r))
    for i in range(n):
        for r0, r1, y0, y1, cor in ((trilho_ - 0.8, trilho_ + 0.8, -0.4, 0.17, 'Concrete'), (trilho_ - 0.2, trilho_ + 0.2, 0.17, 0.2, 'SteelGrayDark'), (trilho_ - 0.07, trilho_ + 0.07, 0.2, 0.3, 'SteelGrayLight')):
            meio = ponto(1, i + 0.5, 0)
            vira(b.k, [ponto(r0, i, y1), ponto(r1, i, y1), ponto(r1, i + 1, y1), ponto(r0, i + 1, y1)], cor, (0, 1, 0))
            for r, f in ((r1, 1), (r0, -1)): vira(b.k, [ponto(r, i, y0), ponto(r, i + 1, y0), ponto(r, i + 1, y1), ponto(r, i, y1)], cor, meio * f)
        for a, y0, y1 in ((0.8, -0.4, 0.17), (0.12, 0.17, 0.3)): b.casco([ponto(r, k, y) for r in (trilho_ - a, trilho_ + a) for k in (i, i + 1) for y in (y0, y1)])


def antena(o):
    f = bowl(0, 0) + Vector((0, rampa, rampa)) * (foco - 2.0)
    for x in (-7.0, 7.0): o.luzes.append((None, prato[0] + x, 25.0, prato[1] + 7.5, 'PlasterCream', 19, 2.2))
    o.ponto(None, 'gancho', 'aurora_luz', prato[0] + f.x, f.y, prato[1] + f.z, 0, 2)

    def faz():
        for nome, desenho_ in (('antena_prato', concha), ('antena_garfo', garfo), ('antena_trilho', anelTrilho)):
            b = bloco(nome)
            with b.frame(prato[0], 0, prato[1]): desenho_(b)
    o.depois.append(faz)


def subida(o):
    zc = -2.2
    c = o.corpo('subida', prato[0], zc, 0, fora='aur_laranja', te=0.3, alto=True, moderno=True)
    m, n_, e = 2.9, 3.5, 0.06
    niveis, nomes = (0.2, 5.0, 9.8, passarelaY), ('pe', 'andar1', 'andar2', 'mirante')
    c.sala('pe', -m, m, -n_, n_, niveis[0], ceu=True, piso='nav_piso', fundo=0.8)
    sul, norte = -5.3, 4.7
    for nome, y in zip(nomes[1:], niveis[1:]): c.sala(nome, -m, m, sul if y == passarelaY else -n_, norte if y == passarelaY else n_, y, ceu=True, piso='grade', laje=0.24)
    for a, d in zip(nomes, nomes[1:]): c.escada(a, d, 0.92, 2.1, 's', 1.6, 'U', 'ferro', 'd', 'amarelo')
    fim = prato[1] + noPrato(raioPrato, -math.pi / 2).z - 0.14 - zc
    c.sala('passarela', -1.3, 1.3, fim, sul, passarelaY, ceu=True, piso='grade', laje=0.24)
    y = passarelaY
    c.guardas.append(('amarelo', [[(-1.24, y, fim + 0.1), (-1.24, y, sul + e), (-m + e, y, sul + e), (-m + e, y, norte - e), (m - e, y, norte - e), (m - e, y, sul + e), (1.24, y, sul + e), (1.24, y, fim + 0.1)]]))
    for yy in niveis[1:-1]: c.guardas.append(('amarelo', [[(-m + e, yy, -n_ + e), (-m + e, yy, n_ - e), (m - e, yy, n_ - e), (m - e, yy, -n_ + e), (-m + e, yy, -n_ + e)]]))

    def estrutura():
        p = lambda sx, sz, y: (sx * (m + 0.18), y, sz * (n_ + 0.18))
        with c.quadro() as b:
            for sx in (-1, 1):
                for sz in (-1, 1):
                    x, _, z = p(sx, sz, 0)
                    b.k.viga((x, -0.5, z), (x, passarelaY, z), 0.3, 0.3, 'AirlinerOrange', 0.02)
                    b.k.tijolo(x - 0.45, -0.5, z - 0.45, x + 0.45, 0.35, z + 0.45, 'Concrete')
                    b.solido(x - 0.15, 0, z - 0.15, x + 0.15, passarelaY, z + 0.15)
                    b.solido(x - 0.45, -0.5, z - 0.45, x + 0.45, 0.35, z + 0.45)
            for i, y0 in enumerate(niveis[:-1]):
                y1 = niveis[i + 1] - 0.14
                for (ax, az), (bx, bz) in (((-1, 1), (1, 1)), ((1, 1), (1, -1)), ((1, -1), (-1, -1)), ((-1, -1), (-1, 1))):
                    b.k.viga(p(ax, az, y1), p(bx, bz, y1), 0.2, 0.24, 'SteelGrayDark', 0)
                    if i == 0 and az == bz == 1: continue
                    b.k.viga(p(ax, az, max(y0, 0.4)), p(bx, bz, y1), 0.09, 0.09, 'SteelGrayDark', 0)
                    b.k.viga(p(bx, bz, max(y0, 0.4)), p(ax, az, y1), 0.09, 0.09, 'SteelGrayDark', 0)
            for s in (-1, 1):
                x = s * (m + 0.18)
                for de, ate in ((-n_ - 0.18, sul), (n_ + 0.18, norte)):
                    fora_ = math.copysign(0.1, ate)
                    b.k.viga((x, passarelaY - 0.14, de), (x, passarelaY - 0.14, ate + fora_), 0.2, 0.28, 'AirlinerOrange', 0)
                    b.k.viga((x, passarelaY - 2.2, de), (x, passarelaY - 0.2, ate - fora_), 0.16, 0.16, 'SteelGrayDark', 0)
            for ate in (sul + 0.1, norte - 0.1): b.k.viga((-m - 0.28, passarelaY - 0.36, ate), (m + 0.28, passarelaY - 0.36, ate), 0.18, 0.22, 'AirlinerOrange', 0)
            for s in (-1, 1): b.k.viga((s * 1.15, passarelaY - 0.36, sul + 0.1), (s * 1.15, passarelaY - 0.36, fim + 0.02), 0.16, 0.26, 'AirlinerOrange', 0)
            placa_mer(b, 'NÃO DANCE NO PRATO', 0, passarelaY + 0.55, norte + 0.02, 0, 1.9, 0.36, 'AirlinerOrange', 'EyeWhite')
            for h in niveis[:-1]: luz(b, -2.2, h + 2.6, 2.8, 'PlasterCream', 8, 1.4)
            luz(b, 0, passarelaY + 2.2, 0, 'PlasterCream', 12, 2.0)
    o.depois.append(estrutura)
    s = c.salas['mirante']
    s.poe('aero_telescopio', -2.2, 3.9, 0)
    s.poe('nav_holofote_teto', 2.15, -4.55, 180, cor='Flash', alcance=16, forca=2.4)
    o.caixa(s, 'militar', -2.2, -4.6, 0)
    s.saque(2.2, 4.0, 'Hunting')
    c.salas['andar2'].saque(-2.1, 2.6, 'Tools')
    s.posto(0.4, 3.9, 0, 'capanga_atirador', 5)


def mastros(o):
    pontos = [(20.0, -20.0), (42.0, -20.0), (42.0, -46.0), (20.0, -46.0)]
    alto, cx_, cz_ = 31.0, 31.0, -33.0

    def faz():
        for i, (x, z) in enumerate(pontos):
            b = bloco('mastro_%d' % i)
            mastro(b, x, z, alto)
            fx, fz = math.copysign(1, x - cx_), math.copysign(1, z - cz_)
            for ax, az in ((x + fx * 5.0, z + fz * 5.0), (x + fx * 6.2, z - fz * 3.6), (x - fx * 3.6, z + fz * 6.2)):
                a = ancora(b, ax, az)
                d = Vector((ax - x, 0, az - z)).normalized()
                s = min(0.4 / max(abs(d.x), 1e-6), 0.4 / max(abs(d.z), 1e-6))
                for h in (alto * 0.55, alto - 0.5): estai(b, (x + d.x * s, h, z + d.z * s), a)
        b = bloco('mastros_cabos')
        varal = []
        for h, cai in ((alto - 1.0, 1.3), (alto - 11.0, 1.1)):
            linhas_ = []
            for a, d in ((0, 1), (1, 2), (2, 3), (3, 0)):
                p, q = Vector((pontos[a][0], h, pontos[a][1])), Vector((pontos[d][0], h, pontos[d][1]))
                u = (q - p).normalized() * 0.4
                pts = cabo(b, p + u, q - u, cai, 0.035, 'SteelGrayDark', 12)
                for k in (1, 11): b.d.tube(pts[k] - u * 0.6, pts[k] + u * 0.6, 0.1, None, 7, 'BossReserved07', (True, True))
                linhas_.append(pts)
            varal.append(linhas_)
            for k in range(2, 11, 2 if h > 25 else 4): cabo(b, linhas_[0][k], linhas_[2][12 - k], 0.9, 0.022, 'CopperWorn', 10, 'k', 4)
        for q in (0, 2):
            for k in (4, 8): b.k.tube(varal[0][q][k], varal[1][q][k], 0.022, None, 4, 'CopperWorn')
        b.k.tijolo(cx_ - 1.6, -0.5, cz_ - 1.2, cx_ + 1.6, 0.2, cz_ + 1.2, 'Concrete')
        b.solido(cx_ - 1.6, -0.5, cz_ - 1.2, cx_ + 1.6, 0.2, cz_ + 1.2)
        meio = varal[1][0][6].lerp(varal[1][2][6], 0.5) - Vector((0, 0.9, 0))
        for s in (-0.5, 0.5):
            isolador(b, cx_ + s, 2.36, cz_ - 0.3)
            b.k.tube((cx_ + s, 2.62, cz_ - 0.3), meio, 0.022, None, 4, 'CopperWorn')
    o.depois.append(faz)
    o.poe('painel_eletrico', cx_, cz_ - 0.3, 0, y=0.2, livre='em cima da base de concreto desenhada no meio do campo')
    o.poe('ant_placa', 33.8, -21.4, 0, semente=2)
    for x, z in ((33.6, -31.0), (24.0, -42.0)): o.ponto(None, 'saque', 'Tools', x, 0, z, 0, 0.7, 0)


def paredesDeFora(o, c):
    def faz():
        with c.quadro() as b:
            for x, y, z, g in ((-49.2, 1.5, 13.36, 0), (-43.3, 1.5, 0.64, 180), (42.96, 1.1, 7.6, 90), (34.2, 1.1, -9.76, 180), (-16.04, 1.0, -24.4, 90), (-27.96, 1.0, -28.6, -90), (-21.6, 1.0, -31.36, 180)): condensador(b, x, y, z, g)
            for x, y, z, g, w, h in ((-32.0, 2.4, 13.36, 0, 1.3, 0.7), (-50.36, 2.5, 7.2, -90, 1.2, 0.7), (-31.9, 2.3, 0.64, 180, 1.3, 0.8), (27.64, 1.7, 7.4, -90, 1.0, 0.8), (31.59, 2.7, -5.2, -90, 1.0, 0.6), (40.3, 1.6, -9.76, 180, 1.2, 0.7), (42.96, 3.1, 7.6, 90, 1.2, 0.6), (-16.04, 2.6, -22.6, 90, 1.0, 0.6), (-20.9, 2.9, -20.84, 0, 1.4, 0.8), (-18.6, 2.4, -31.36, 180, 1.4, 0.8)): respiro(b, x, y, z, g, w, h)
            tubulacao(b, [(-50.45, 0.2, 5.8), (-50.45, 1.15, 5.8), (-50.45, 1.15, 12.4), (-50.45, 3.6, 12.4), (-50.2, 3.6, 12.4)], 0.07, 'CopperWorn')
            tubulacao(b, [(-29.55, 0.0, 2.4), (-29.55, 3.5, 2.4), (-29.55, 3.5, 5.0), (-29.55, 2.9, 5.0)], 0.07, 'SteelGrayLight')
            tubulacao(b, [(-48.4, 0.2, 0.55), (-48.4, 1.1, 0.55), (-44.4, 1.1, 0.55)], 0.06, 'CopperWorn')
            tubulacao(b, [(45.8, 0.5, 5.3), (45.8, 0.5, 5.9), (43.05, 0.5, 5.9), (43.05, 2.2, 5.9)], 0.06, 'HullRed')
            tubulacao(b, [(31.5, 0.3, -1.2), (31.5, 3.2, -1.2), (31.5, 3.2, -9.3)], 0.06, 'SteelGrayLight')
            tubulacao(b, [(27.55, 0.0, 1.5), (27.55, 2.9, 1.5), (27.55, 2.9, 8.6)], 0.06, 'CopperWorn')
            tubulacao(b, [(-28.05, 0.0, -22.0), (-28.05, 4.0, -22.0), (-28.05, 4.0, -30.4)], 0.07, 'CopperWorn')
            escrita(b, 'PRATO 1', -23.9, 2.9, -20.838, 0, 0.7, 'SteelGrayDark')
            for x in (-27.3, -27.0, -26.7): b.d.tube((x, 4.0, -20.74), (x, 0.0, -20.74), 0.05, None, 6, 'CharStrap', (True, True), True)
        b = bloco('central_canos')
        with b.frame(centro[0], 0, centro[1]):
            w = 7.7 * face16
            for g, y in ((112.5, 1.1), (157.5, 5.4), (202.5, 1.1), (292.5, 5.3), (315.0, 1.1)):
                with b.frame(*[v * w for v in (math.sin(math.radians(g)), 0, math.cos(math.radians(g)))], g): condensador(b, 0, y, 0.005, 0)
            for g, y in ((180.0, 2.5), (270.0, 2.5), (337.5, 2.4), (135.0, 2.6)):
                with b.frame(*[v * w for v in (math.sin(math.radians(g)), 0, math.cos(math.radians(g)))], g): respiro(b, 0, y, 0.0, 0, 1.3, 0.8)
            for g in (168.75, 236.25, 281.25):
                x, z = dir_(g, 7.8)
                for h0, h1 in ((0.0, 4.2), (4.52, 8.4)): b.k.tube((x, h0, z), (x, h1, z), 0.07, None, 8, 'CopperWorn')
    o.depois.append(faz)


def peDaNeve(o):
    def faz():
        b = bloco('neve_pe')
        pe_de_neve(b, [(27.65, 0.65), (27.65, 9.35), (42.95, 9.35), (42.95, -9.75), (31.6, -9.75), (31.6, 0.65)], [(29.8, 9.35, 1.3), (38.0, 9.35, 1.8), (37.3, -9.75, 1.3)], 3)
        pe_de_neve(b, [(-27.95, -31.35), (-27.95, -20.85), (-16.05, -20.85), (-16.05, -31.35)], [(-18.2, -20.85, 1.3), (-26.2, -31.35, 1.3)], 5)
        volta = [(centro[0] + math.sin(math.tau * (i + 0.5) / 16) * 7.7, centro[1] + math.cos(math.tau * (i + 0.5) / 16) * 7.7) for i in range(16)]
        pe_de_neve(b, volta, [(centro[0], centro[1] + 7.55, 1.9), (centro[0] + 7.55, centro[1], 1.4)], 8)
        for i, d in enumerate(((-47.0, 0.4, 4.6, 1.8, 0.42, 0), (-50.6, 8.0, 1.6, 4.2, 0.42, 0), (-33.0, 13.4, 3.0, 1.5, 0.4, 0))): duna(b, *d, semente=i + 2)
        for i, d in enumerate(((-13.0, 50.0, 7.0, 4.0, 1.3, 20), (17.0, 47.0, 6.0, 4.2, 1.1, -30), (52.0, -4.0, 4.0, 7.0, 1.4, 10), (-7.0, -47.0, 8.0, 4.4, 1.5, 0), (-45.0, 34.0, 5.4, 3.8, 1.2, 40), (-45.0, -20.0, 5.0, 7.4, 1.5, 15), (54.0, -30.0, 3.6, 6.0, 1.2, 0))): duna(b, *d, semente=i + 11)
    o.depois.append(faz)


def patio(o):
    chao = Chao(o, raio=3.0)
    chao.rua([(0, 66), (0, 52), (4, 40), (4, 30)], 5.0, 'brita', curva=9)
    chao.portao(0, 66, 0, 5.0)
    liso = dict(tons=('Concrete',))
    chao.praca((4, 28.4, 9.4), 'concreto', nome='roda', **liso)
    for pts, w, curva, solta_ in (
        ([(4, 22), (4, 15.35)], 3.0, 2, ()),
        ([(-2, 30), (-22, 28.5), (-38.2, 25.0), (-38.2, 20.0)], 2.2, 5, ()),
        ([(11, 25), (24, 19.5), (29.8, 14.5), (29.8, 9.5)], 2.2, 4, ()),
        ([(29.8, 14.0), (38.0, 14.0), (38.0, 9.5)], 2.4, 2, ()),
        ([(11.8, 7.6), (17.0, 7.6), (20.4, 19.6)], 1.9, 3, ()),
        ([(-1.4, 21.8), (-12.0, 14.0), (-21.1, 9.4), (-21.1, 1.5)], 2.0, 5, ()),
        ([(-21.1, 5.6), (-15.6, 3.0), (-14.6, -6.0), (-16.7, -13.15)], 1.9, 4, (1,)),
        ([(-17.35, -14.75), (-18.2, -18.0), (-18.2, -20.75)], 1.9, 2, (0,)),
        ([(18.6, 13.0), (17.0, 2.0), (22.0, -12.0), (31.0, -20.0), (31.0, -31.7)], 1.8, 5, ()),
        ([(37.3, -9.9), (37.3, -13.4), (25.4, -15.4)], 1.7, 2, ())): chao.calcada(pts, w, 'concreto', curva=curva, raio=1.4, solta=solta_, **liso)
    for x, z in ((-38.2, 20.0), (11.8, 7.6), (31.0, -31.7), (-16.7, -13.15), (-17.35, -14.75), (-18.2, -20.75)): chao.chega(x, z, 1.2)


def solta(o):
    o.poe('ant_placa', -5.2, 58.0, 12, semente=0)
    o.poe('ant_placa', 33.4, 12.2, 0, semente=1)
    o.poe('ant_boneco', -3.6, 19.8, 25)
    o.poe('ant_balao', -10.4, 21.6, 0, semente=0)
    for i, (x, z, y) in enumerate(((-13.0, 38.0, -30), (-20.6, 40.6, -20), (-28.2, 42.4, -10))): o.poe('ant_prato', x, z, y, semente=(i + 1) % 2)
    for x, z, y in ((13.4, 17.2, 60),): o.poe('bobina_cabo', x, z, y)
    o.poe('tanque_diesel', 45.8, 4.0, 90)
    o.poe('torre_luz', 15.4, 32.2, 230, alcance=22, forca=4.0)
    for x, z, i in ((-56.0, 30.0, 0), (-52.0, 36.0, 1), (54.0, 20.0, 0), (18.0, 50.0, 0), (-50.0, -28.0, 1)): o.poe('tu_pinheiro', x, z, i * 70 + x, semente=i)
    for x, z, y in ((-3.6, 54.0, 90), (7.6, 42.0, -90), (-24.0, 31.2, 180)): o.poe('poste_luz', x, z, y)
    o.ponto(None, 'veiculo', 'carro', 9.0, 0.2, 31.0, 40)
    for x, z, y, i in ((-4.6, 48, 20, 0), (4.9, 50, 200, 1), (-8.4, 32.4, 10, 2), (13.4, 20.4, 40, 0), (-14.6, 26.0, 0, 1), (-26, 30.8, 170, 2), (-35.6, 22.2, 30, 0), (-41.8, 22.6, 80, 1), (24.4, 14.2, 120, 2), (41.4, 11.0, 15, 0), (-17.6, 17.4, 40, 2), (-26.4, 3.2, 90, 0), (20.0, 1.6, 100, 1), (29.6, -11.8, 30, 2), (33.4, -24, 90, 0), (-50.8, 16.0, 40, 2), (12.6, -3.4, 60, 1), (-6.4, -2.6, 20, 0)): o.poe('ant_monte', x, z, y, semente=i)
    for x, z, y, r in ((7.4, 24.6, 200, 12), (-24.0, 25.0, 100, 14)): o.posto(x, z, y, 'capanga', r)
    for x, z, y, r in ((27.0, -30.0, 0, 16), (-6.0, -34.0, 60, 18), (-44.0, -12.0, 90, 18)): o.posto(x, z, y, 'bicho', r)
    o.posto(-17.0, -17.5, 0, 'guarda', 12)
    for tag, x, z in (('Tools', 15.6, 24.4), ('Garage', 44.0, 7.6), ('Hunting', -47.0, 17.6), ('General', -13.0, -24.0)): o.ponto(None, 'saque', tag, x, 0, z, 0, 0.7, 0)


def rede_aurora():
    o = Obra('rede_aurora', 'TUNDRA/', 'Rede Aurora')
    c = base(o)
    m = 5.2
    tapete = Tapete(o, c, [(-33.8, -29.8, 0.8, 9.2), (27.8, 31.8, 0.8, 9.2), (-27.8, -16.2, -31.2, -21.0), (centro[0] - m, centro[0] + m, centro[1] - m, centro[1] + m)])
    tapete.junta(centro[0] - 7.2, centro[0] + 7.2, centro[1] - 7.2, centro[1] + 7.2)
    tapete.cobre()
    tuneis(o, c)
    central(o)
    antena(o)
    subida(o)
    mastros(o)
    paredesDeFora(o, c)
    peDaNeve(o)
    patio(o)
    solta(o)
    sitio(o, 'nivelado', 66, 22)
    ronda(o, *[(x, 0.06, z) for x, z in ((0, 62), (0, 52), (4, 40), (4, 28), (-10, 29.5), (-22, 28.5), (17, 22), (24, 19.5))])
    for x, z, w, d, cor in ((4, 7.6, 15, 15, 'EyeWhite'), (-40, 7, 20.7, 12.7, 'AirlinerOrange'), (37.3, 0, 11, 19, 'AirlinerOrange'), (-22, -26, 30, 26, 'EyeWhite')): o.ponto(None, 'marca', cor, x, 0, z, 0, w, 1 if w == 15 else 0, d)
    for x, z in ((-46.3, 7.7), (-38.2, 14.7), (-31.8, 10.5)): o.excecao('CHAO', x, 0.9, z, 4.0, 'módulo polar sobre estacas, de propósito: a neve passa por baixo')
    o.excecao('VAO', 31.05, 3.75, 8.59, 2.0, 'laje baixa da escada encostada no beiral mais alto da casa do gerador, como puxadinho')
    o.alcance = 74
    o.vistas += [('chegada', (3, 1.9, 70), (-6, 14, -10), 20), ('praca', (11, 1.8, 38), (-16, 12, -20), 18), ('passarela', (-22, passarelaY + 1.7, -1.0), (-22, 22, -30), 17), ('vista', (-23.6, passarelaY + 1.7, -1.0), (20, 6, 60), 17), ('embaixo', (-8, 1.8, -12), (-22, 16, -26), 17), ('mastros', (13, 1.8, -10), (34, 16, -36), 18), ('alto', (62, 46, 60), (-2, 4, -8), 22), ('costas', (-52, 14, -58), (-20, 14, -20), 20), ('longe', (110, 26, 120), (0, 16, 0), 40)]
    o.saque_nas_salas({'central/escuta': ('Office', 4), 'central/sala_mapa': ('Living', 3)})
    nevaFora(o)
    o.termina()


if __name__ == '__main__' and 'rede_aurora' in args(): rede_aurora()
