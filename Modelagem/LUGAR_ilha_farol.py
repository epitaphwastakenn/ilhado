from LUGAR_ilha_estrada_kit import *
from OFICINA_acervo_mecanica import amarra_barco

nivelMar, beira = -5.0, -24.0
andar, primeiro = 4.9, 0.4
raioDentro = 4.3
raioVidro = raioDentro + 0.32
altoLente = primeiro + andar * 5


def torre(o):
    faixas = [(primeiro + 2.05, 'est_pedra')]
    for i in range(9): faixas.append((primeiro + 2.05 + 2.45 * (i + 1), 'est_vermelho' if i % 2 else 'est_branco'))
    t = o.torre('torre', 0, -9, fora=faixas + [(None, 'est_vermelho')], te=1.2, n=16)
    nomes = ('entrada', 'deposito', 'descanso', 'oficina', 'vigia')
    pisos = ('ladrilho_vinho', 'tabua', 'taco', 'tabua', 'ladrilho_vinho')
    s = {}
    for i, nome in enumerate(nomes):
        t.te = (1.25, 1.05, 0.88, 0.72, 0.58)[i]
        s[nome] = t.disco(nome, raioDentro, primeiro + andar * i, andar - 0.5, piso=pisos[i], parede='m_farol', teto='PlasterWhite')
    t.te = 0.32
    lente = t.disco('lente', raioDentro, altoLente, 3.4, piso='ladrilho_vinho', parede='est_vermelho', teto='PlasterWhite', cobre=0.3)
    galeria = t.disco('galeria', raioVidro + 1.6, altoLente - 0.04, ceu=True, r0=raioVidro, piso='grade', laje=0.45)
    s.update(lente=lente, galeria=galeria)
    t.solido(0, 360, 0, 6.0, -1.4, 0.32, 'CastleStoneDark', fora=True)
    t.solido(0, 360, 0, 5.78, 0.32, 1.1, 'CastleStone', fora=True)
    for i in range(1, 5): t.solido(0, 360, 4, 4.3 + (1.25, 1.05, 0.88, 0.72, 0.58)[i - 1] + 0.1, primeiro + andar * i - 0.42, primeiro + andar * i - 0.2, 'PlasterWhite', fora=True)
    for i in range(16):
        a = 22.5 * i + 7.0
        for r, y0, y1 in ((5.3, altoLente - 1.5, altoLente - 1.05), (5.7, altoLente - 1.05, altoLente - 0.7), (6.1, altoLente - 0.7, altoLente - 0.45)): t.solido(a, a + 8.5, 4.6, r, y0, y1, 'PlasterWhite', fora=True)
    passo = math.degrees(0.3 / (raioDentro - 0.75))
    comeco = 62.0
    fins = {}
    for i, (a, b) in enumerate(zip(nomes, nomes[1:] + ('lente',))):
        ang = comeco if i % 2 == 0 else comeco + 180
        fins[b] = t.curva(a, b, ang, material='madeira' if i else 'pedra', guarda='ferro', w=1.5)
    t.porta('entrada', 'fora', 0, w=1.35, h=2.5, folha='Red')
    t.porta('entrada', 'fora', 270, w=1.35, h=2.5, folha='Red')
    t.porta('lente', 'galeria', 225, w=1.25, h=2.45, folha=False)
    for i in range(16):
        if i != 10: t.janela('lente', 22.5 * i, w=1.2, h=2.45, y=0.55, tipo='janela_reta')
    for a in (225, 315): t.janela('entrada', a, w=1.1, h=1.8, y=1.1, tipo='janela_arco')
    for n, angs in (('deposito', (45, 90, 202.5)), ('descanso', (22.5, 225, 270)), ('oficina', (45, 90, 202.5)), ('vigia', (22.5, 202.5, 225, 247.5, 270))):
        for a in angs: t.janela(n, a, w=1.2, h=2.1, y=0.98, tipo='janela_arco')
    for n in nomes[1:]: t.vazio(0, 360, 0, 1.15, s[n].y - 0.52, s[n].y + 0.01)
    for n in nomes[1:]: t.guardas.append(('ferro', [[(x, s[n].y, z) for x, _, z in circulo(1.32, 10, 18)]]))
    t.guardas.append(('ferro', [[(x, altoLente, z) for x, _, z in circulo(raioVidro + 1.43, 16)]]))
    return t, s


def cupula(o, t):
    def faz():
        b, y = t.b, altoLente + 3.7
        perfil = [(4.8, -0.02), (5.2, 0.0), (5.2, 0.16), (4.7, 0.5), (4.0, 1.05), (2.9, 1.65), (1.7, 2.1), (0.75, 2.32), (0.75, 2.75), (1.0, 2.82), (0.92, 3.0), (0.35, 3.3), (0.1, 3.5)]
        anel = lambda r, h: [(math.sin(math.tau * (i + 0.5) / 16) * r, y + h, math.cos(math.tau * (i + 0.5) / 16) * r) for i in range(16)]
        with b.frame(t.x, t.y0, t.z, t.yaw):
            b.k.rings([anel(r, h) for r, h in perfil], lambda i, q: 'PlasterWhite' if i in (0, 1, 8, 9) else 'HullRed' if i == 7 else 'Red', (True, True))
            b.d.tube((0, y + 3.45, 0), (0, y + 5.4, 0), 0.05, 0.02, 6, 'SteelGrayDark', (True, True))
            b.d.blob((0, y + 3.62, 0), 0.17, 'AgedGold', 1)
            for i in range(16):
                a = math.tau * (i + 0.5) / 16
                for (r0, h0), (r1, h1) in zip(perfil[2:7], perfil[3:8]): b.d.viga((math.sin(a) * r0, y + h0 + 0.03, math.cos(a) * r0), (math.sin(a) * r1, y + h1 + 0.03, math.cos(a) * r1), 0.07, 0.07, 'HullRed', 0)
            b.casco(anel(5.2, 0) + anel(5.2, 0.16) + anel(2.9, 1.65) + anel(0.75, 2.75))
            for g, letra in ((0, 'N'), (90, 'L'), (180, 'S'), (270, 'O')):
                x, z = dir_(g, 0.62)
                b.d.tube((0, y + 4.5, 0), (x, y + 4.5, z), 0.018, None, 6, 'SteelGrayDark')
                o.ponta_livre(t.x + x, t.y0 + y + 4.5, t.z + z)
                with b.frame(x, y + 4.63, z): b.d.tijolo(-0.17, -0.15, -0.02, 0.17, 0.17, 0.0, 'PlasterWhite')
                escrita(b, letra, x, y + 4.63, z, 0, 0.26, 'AgedGold', 'd')
    o.depois.append(faz)


def lampada_grande(o, t):
    def faz():
        p = bloco('pedestal')
        with p.frame(t.x, altoLente, t.z):
            p.k.rings([circulo(r, 16, 0, y, False) for r, y in ((1.05, 0.03), (1.05, 0.12), (0.8, 0.2), (0.62, 0.32), (0.5, 0.4), (0.5, 0.75), (0.92, 0.85), (0.92, 0.95))], lambda i, q: 'SteelGrayDark' if i in (0, 5, 6) else 'PaintGreen', (True, True))
            p.solido(-0.75, 0, -0.75, 0.75, 3.0, 0.75)
        f = bloco('lente')
        with f.frame(t.x, altoLente, t.z):
            for y0, y1, r in ((0.96, 1.06, 0.88), (2.72, 2.82, 0.88)): f.k.rings([circulo(q, 16, 0, h, False) for q, h in ((r - 0.06, y0), (r, y0), (r, y1), (r - 0.06, y1))], 'Brass', (True, True))
            f.k.tube((0, 0.98, 0), (0, 2.8, 0), 0.045, sides=10, color='Brass')
            f.g.rings([circulo(r, 10, 0, y, False) for r, y in ((0.05, 1.3), (0.2, 1.45), (0.24, 1.85), (0.2, 2.25), (0.05, 2.4))], 'HotSpark', (True, True))
            for i in range(8):
                x, z = dir_(45 * i + 22.5, 0.84)
                f.k.tijolo(x - 0.035, 1.06, z - 0.035, x + 0.035, 2.72, z + 0.035, 'Brass')
            for q in range(9):
                y = 1.12 + q * 0.185
                r = 0.8 + 0.05 * math.sin(math.pi * q / 8)
                f.v.rings([circulo(a, 16, 0, h, False) for a, h in ((r - 0.03, y), (r + 0.045, y + 0.05), (r - 0.03, y + 0.13))], 'Glass', (False, False))
                f.d.rings([circulo(a, 16, 0, h, False) for a, h in ((r - 0.02, y + 0.135), (r + 0.01, y + 0.135), (r + 0.01, y + 0.15), (r - 0.02, y + 0.15))], 'BrassDark', (False, False))
            for s in (0, 180):
                with f.frame(0, 1.89, 0, s):
                    for r0, r1, z, cor in ((0.5, 0.58, 0.96, 'Brass'), (0.3, 0.34, 0.98, 'Brass')):
                        f.k.rings([[(math.cos(math.tau * i / 18) * r, math.sin(math.tau * i / 18) * r, d) for i in range(18)] for r, d in ((r0, z - 0.14), (r1, z - 0.14), (r1, z), (r0, z), (r0, z - 0.14))], cor, (False, False))
                    f.g.pol([(math.cos(math.tau * i / 18) * 0.5, math.sin(math.tau * i / 18) * 0.5, 0.9) for i in range(18)], 'HotSpark')
            f.k.rings([circulo(r, 12, 0, y, False) for r, y in ((0.6, 2.82), (0.45, 2.95), (0.16, 3.02), (0.16, 3.39))], 'BrassDark', (True, True))
            f.marca('gira', 'lente', 0, 0, 0, 0, 40.0)
    o.depois.append(faz)
    farol(o, t.x, altoLente + 1.89, t.z)


def peso_do_relogio(o, t, s):
    def faz():
        b = bloco('poco_peso')
        with b.frame(t.x, 0, t.z):
            teto = altoLente - 0.5
            for x in (-0.12, 0.12): b.d.tube((x, 8.6, 0), (x, teto, 0), 0.018, None, 5, 'SteelGrayDark')
            b.k.rings([circulo(r, 12, 0, y, False) for r, y in ((0.1, 6.7), (0.42, 6.85), (0.42, 8.1), (0.3, 8.3), (0.14, 8.45), (0.14, 8.62))], lambda i, q: 'Brass' if i in (0, 3) else 'HullRed' if q % 3 == 0 else 'SteelGrayDark', (True, True))
            b.k.rings([circulo(r, 14, 0, y, False) for r, y in ((0.95, primeiro), (0.95, primeiro + 0.42), (0.75, primeiro + 0.42), (0.75, primeiro + 0.3))], lambda i, q: 'CastleStoneLight' if i < 2 else 'Sand', (True, True))
            b.solido(-0.8, primeiro, -0.8, 0.8, primeiro + 0.42, 0.8)
            for y in (5.0, 9.8, 14.7, 19.6): b.d.rings([circulo(r, 16, 0, h, False) for r, h in ((1.16, y + 0.32), (1.2, y + 0.32), (1.2, y + 0.18), (1.16, y + 0.18))], 'Brass', (False, False))
    o.depois.append(faz)


def mobilia_torre(o, t, s):
    e, d, r, f, v, l = (s[n] for n in ('entrada', 'deposito', 'descanso', 'oficina', 'vigia', 'lente'))
    e.poe('est_maquete_farol', *dir_(315, 3.2), 135)
    e.encosta('civ_mapa_ilha', 337.5, y=1.2)
    e.encosta('com_boia', 292.5, y=1.6)
    e.encosta('arca', 202.5)
    e.encosta('com_quadro', 247.5, y=1.5, semente=0)
    e.encosta('cabide', 22.5)
    d.encosta('com_quadro', 112.5, y=1.7, semente=3)
    r.encosta('com_quadro', 202.5, y=1.7, semente=4)
    r.encosta('com_quadro', 292.5, y=2.2, semente=0)
    f.encosta('com_quadro', 112.5, y=1.7, semente=1)
    v.encosta('relogio_parede', 292.5, y=2.2)
    e.teto('com_pendente', *dir_(290, 2.6), cor='TorchGlow', alcance=8.5, forca=2.0, semente=0)
    e.teto('com_pendente', *dir_(40, 2.4), cor='TorchGlow', alcance=7, forca=1.4, semente=0)
    e.saque(*dir_(235, 3.2), 'General')
    e.posto(*dir_(330, 2.2), 0, 'guarda')
    d.encosta('tambor', 22.5, semente=1)
    d.encosta('p_corda_rolo', 45)
    d.encosta('estante_aco', 67.5)
    d.encosta('barril', 90)
    d.teto('com_pendente', *dir_(60, 2.6), cor='TorchGlow', alcance=8.5, forca=2.0, semente=1)
    d.saque(*dir_(40, 2.4), 'Tools')
    r.encosta('cama_solteiro_cidade', 247.5, semente=2)
    r.encosta('com_criado', 270, semente=1, cor='TorchGlow', alcance=4, forca=0.8)
    r.poe(leve('poltrona_sala', 0.6), *dir_(211, 3.2), 20)
    r.teto('com_globo', *dir_(235, 2.6), cor='TorchGlow', alcance=8.5, forca=2.0)
    r.saque(*dir_(228, 2.0), 'Bedroom')
    b = f.encosta('escrivaninha', 67.5)
    o.sobre(b, 'luminaria_mesa', 0.5, 0.12)
    f.encosta('armario_vidro', 22.5)
    f.encosta('barril', 90)
    f.teto('com_pendente', *dir_(60, 2.6), cor='TorchGlow', alcance=8.5, forca=2.0, semente=1)
    f.saque(*dir_(28, 2.5), 'Tools')
    f.posto(*dir_(50, 2.2), 200, 'guarda')
    m = v.poe('mesa_escritorio', *dir_(270, 3.35), 90, semente=0)
    v.poe('cadeira_escritorio', *dir_(262, 2.45), -100)
    o.sobre(m, 'radio_mesa', -0.2, 0.0, 0)
    v.poe(leve('telescopio', 0.6), *dir_(207, 2.9), 207)
    v.teto('com_globo', *dir_(240, 2.6), cor='TorchGlow', alcance=8.5, forca=2.0)
    o.caixa(v, 'policia', *dir_(238, 3.6), 58)
    v.saque(*dir_(28, 2.6), 'Office')
    l.saque(*dir_(330, 2.7), 'General')
    l.luz(0, 2.1, 1.7, 'TorchGlow', 9, 1.4)
    g = s['galeria']
    g.posto(*dir_(20, 5.1), 20, 'guarda', 6)
    g.saque(*dir_(300, 5.1), 'Hunting')


def casa(o):
    c = o.corpo('casa', -15.2, 9.2, fora=[(0.95, 'est_vermelho'), (None, 'est_cal')], te=0.42, moderno=True, cor_soco='CastleStoneDark')
    sala = c.sala('sala', 0.2, 6.4, -4.4, 4.4, 0.2, 3.3, piso='taco', parede='m_casa', teto='PlankLight', vigas='x')
    quarto = c.sala('quarto', -5.8, -0.2, 0.0, 4.4, 0.2, 3.3, piso='taco', parede='m_quarto', teto='PlasterWhite')
    coz = c.sala('cozinha', -5.8, -0.2, -4.4, -0.4, 0.2, 3.3, piso='ladrilho', parede='m_casa', teto='PlasterWhite')
    wc = c.sala('banheiro', -9.0, -6.2, 0.6, 3.8, 0.2, 2.8, piso='branco', parede='parede_azulejo', teto='PlasterWhite', cobre=0.35)
    varanda = c.sala('varanda', -6.2, 6.8, -7.6, -4.8, 0.2, ceu=True, piso='varanda')
    c.soco(-5.8, 6.4, -4.4, 4.4, y1=0.3)
    c.porta('sala', 'fora', 'n', 3.4, 1.5, 2.5)
    c.porta('sala', 'varanda', 's', 4.6, 1.9, 2.5)
    c.porta('cozinha', 'varanda', 's', -1.6, 1.3, 2.5)
    c.porta('sala', 'quarto', 'o', 1.4, 1.3, 2.5)
    c.abre('sala', 'cozinha', 'o', -1.5, 1.6, 2.6, tipo='arco')
    c.porta('quarto', 'banheiro', 'o', 1.6, 1.25, 2.5)
    janelas(c, 'sala', ('n', 1.4, 1.4), ('l', -2.0, 1.8), ('l', 2.0, 1.8), ('s', 1.6, 1.8))
    janelas(c, 'quarto', ('n', -4.5, 1.4), ('n', -1.45, 1.4), h=1.4, y=1.12)
    c.janela('cozinha', 's', -4.2, 1.8, 1.25, 1.2)
    c.janela('cozinha', 'o', -2.4, 1.8, 1.25, 1.2)
    c.janela('banheiro', 'n', -7.6, 1.0, 0.7, 1.75)
    c.telhado(-5.8, 6.4, -4.4, 4.4, 4.0, 2.7, 'x', 'telha_barro', 0.55)
    telheiro(c, -6.0, 6.6, -7.5, -4.8, 's', 3.62, 2.75, (-5.9, -2.0, 1.9, 6.5), 0.2, sai=0.3, cor='PlasterWhite')
    c.guardas.append(('madeira', [[(-6.1, 0.2, -4.9), (-6.1, 0.2, -7.5), (0.2, 0.2, -7.5)]]))
    c.guardas.append(('madeira', [[(2.4, 0.2, -7.5), (6.7, 0.2, -7.5), (6.7, 0.2, -4.9)]]))
    pinta_portas(c, 'Red', 'PlasterWhite')
    venezianas(c, 'HullRed', ('sala', 'quarto'), (('sala', 's'), ('sala', 'n')))
    letreiro(c, 'CASA DO FAROLEIRO', 3.4, 3.1, 4.83, 0, 3.0, 0.4, 'PlasterCream', 'DeepBlue', moldura='HullRed', luz=False)
    pintado(c, 'FAROL DA ILHA', -9.43, 1.95, 2.2, -90, 2.6, 0.9, 'PlasterCream', 'DeepBlue', 'ACESO DESDE 1911')
    sala.lareira('l', 0.0, ate=7.2)
    sala.poe('com_tapete', 4.3, 0.0, 90, semente=1)
    sala.poe(leve('poltrona_sala', 0.6), 3.6, 1.7, 145, semente=1)
    sala.poe(leve('poltrona_sala', 0.6), 3.9, -1.5, 35, semente=1)
    m = sala.poe('mesa_redonda', 1.95, -3.35)
    volta(sala, m, 'df', leve('com_cadeira', 0.6), semente=1)
    posta(o, m, (('garrafas', 0.0, 0.1),))
    sala.encosta('com_estante_livros', 'o', 3.4)
    sala.canto('civ_estante', 'nl', 'n')
    sala.encosta('com_peixe_parede', 'o', 3.4, y=2.3)
    lustra(sala, ((3.3, 2.4), (3.3, -2.4)))
    o.item(None, 'com_arandela', 4.7, 2.05, 4.83, 0, corpo=c, livre='arandela presa na fachada, ao lado da porta')
    c.obra.luzes.append((c, 4.7, 2.5, 5.7, 'TorchGlow', 8.0, 1.3))
    cama(quarto, 'n', -2.25, semente=0, criados=(-1, 1), quadro=False)
    esc = quarto.encosta('mesa_escritorio', 's', -4.2, semente=1)
    quarto.poe('cadeira_simples', -4.2, 1.35, 180)
    o.papel(esc, 'ilha_faroleiro', 0.05, 0.0)
    o.sobre(esc, 'luminaria_mesa', -0.52, -0.1)
    quarto.encosta(leve('guarda_roupa', 0.6), 's', -1.9)
    quarto.canto('com_mala_aberta', 'no')
    lustra(quarto, ((-3.0, 2.0),))
    u = cozinha(coz, 's', -5.75, (leve('pia_cozinha', 0.55),))
    coz.encosta(leve('fogao_gas', 0.5), 'n', -5.3)
    coz.encosta(leve('geladeira_cidade', 0.5), 'n', -4.4, semente=1)
    coz.encosta('armario_cozinha_baixo', 'n', -3.4, semente=1)
    coz.encosta('armario_cozinha_alto', 'n', -3.4, y=1.55, semente=1)
    coz.encosta('panelas_parede', 'n', -5.2, y=1.75)
    m = coz.poe('mesa_jantar', -2.9, -2.3, 0, semente=1)
    volta(coz, m, 'ed', 'cadeira_jantar', semente=1)
    posta(o, m, (('cesto_pao', 0.1, 0.0), ('caneca', -0.4, 0.1)))
    lustra(coz, ((-3.0, -2.3),))
    wc.encosta('com_vaso', 's', -8.4, semente=0)
    wc.canto('com_box', 'no')
    wc.encosta('com_pia', 'n', -6.9, semente=0)
    wc.encosta('com_espelho', 's', -7.3, y=1.25)
    lustra(wc, ((-7.5, 2.4),), alcance=5, forca=1.4)
    varanda.poe('est_rede', -4.0, -5.75, 0, semente=1)
    varanda.poe(leve('com_cadeira', 0.6), 5.9, -6.6, -60, semente=1)
    varanda.poe('pilha_lenha', 2.4, -5.12, 180)
    varanda.luz(-4, 2.3, -6.2, 'TorchGlow', 8, 1.6)
    varanda.luz(3.6, 2.3, -6.2, 'TorchGlow', 8, 1.6)
    sala.caixa_saque('mercado', 'o', 0.1)
    quarto.saque(-3.0, 1.0, 'Bedroom')
    coz.saque(-3.0, -3.4, 'Kitchen')
    sala.saque(4.9, 1.2, 'Living')
    varanda.saque(0.6, -6.4, 'Fishing')
    sala.posto(2.6, 0.4, 0, 'guarda')
    return c


def maquinas(o):
    c = o.corpo('maquinas', 14.6, 5.4, fora=[(1.15, 'est_vermelho'), (None, 'est_branco')], te=0.45, moderno=True, cor_soco='CastleStoneDark')
    s = c.sala('sala_maquinas', -4.6, 4.6, -3.4, 3.4, 0.2, 3.9, piso='cimento', parede='m_maquina', teto='PlasterWhite', cobre=0.4)
    teto = c.sala('terraco', -4.6, 4.6, -3.4, 3.4, 4.6, ceu=True, piso='concreto', laje=0.4)
    patamar = c.sala('patamar', 5.05, 6.75, -3.4, -1.9, 4.6, ceu=True, piso='concreto', laje=0.4)
    c.solido(5.05, 6.75, -3.4, -1.9, 3.9, 4.2, 'Concrete')
    for x in (5.2, 6.35): c.solido(x, x + 0.25, -3.3, -3.05, -0.6, 4.2, 'Concrete')
    c.parapeito(teto, 0.95, 0.25, cor='PlasterWhite', lados='nso')
    c.escada('fora', 'patamar', 5.9, 5.35, 's', 1.6, material='concreto', guarda='ferro')
    c.guardas.append(('ferro', [[(4.5, 4.6, 3.3), (4.5, 4.6, -1.8)]]))
    c.guardas.append(('ferro', [[(4.5, 4.6, -3.3), (6.65, 4.6, -3.3), (6.65, 4.6, -1.95)]]))
    c.porta('sala_maquinas', 'fora', 'o', -0.2, 1.9, 2.6)
    c.porta('sala_maquinas', 'fora', 'n', 3.0, 1.3, 2.5)
    for x in (-2.8, -0.2): c.janela('sala_maquinas', 'n', x, 1.8, 1.5, 1.6)
    for x in (-2.6, 0.4): c.janela('sala_maquinas', 's', x, 1.8, 1.5, 1.6)
    c.friso(-4.6, 4.6, -3.4, 3.4, 4.35, 0.3, 0.16, 'PlasterWhite')
    pinta_portas(c, 'Red')
    letreiro(c, 'CASA DE MÁQUINAS', -5.045, 3.45, -0.2, -90, 3.4, 0.46, 'AirlinerTeal', 'PlasterCream', moldura='PlasterWhite')
    s.poe(leve('gerador', 0.6), 0.0, 1.0, 0)
    s.poe(leve('gerador', 0.6), 0.0, -1.1, 0)
    s.encosta('painel_eletrico', 'l', -1.2)
    s.encosta('tanque_diesel', 's', -2.4)
    s.encosta(leve('compressor', 0.6), 's', 2.4)
    s.canto('tambor', 'no', semente=0)
    s.encosta('tambor', 'n', -3.5, semente=2)
    s.encosta('extintor', 'l', 0.6, y=0.95)
    o.caixa(s, 'ferramentas', 4.05, 1.4, -90)
    for x in (-2.4, 2.2): s.teto('luminaria_teto', x, 0, 90, cor='Flash', alcance=9, forca=1.9)
    s.saque(-2.6, 0.2, 'Tools')
    s.posto(-3.2, 1.6, -90, 'guarda')
    o.ponto(s, 'som', 'GeneratorLoop', 0, 1.4, 0, 0, 16, 0.45)
    teto.poe('est_sirene', -2.4, -1.2, 180)
    teto.poe('com_caixa_dagua', 2.8, 1.6)
    teto.saque(0.6, 0.4, 'General')
    return c


def descida(o):
    c = o.corpo('descida', 0, 0, fora='est_pedra', te=0.4, alto=True, moderno=True)
    laje = dict(ceu=True, piso='lajota', laje=9.0)
    topo = c.sala('topo', 12.4, 15.4, -27.2, -22.9, 0.05, **laje)
    meio_ = c.sala('descanso', 5.9, 12.4, -27.2, -24.6, -2.2, **laje)
    pier = c.sala('pier', -7.4, 5.9, -30.6, -24.6, -4.5, **laje)
    c.escada('descanso', 'topo', 9.1, -25.9, 'l', 2.5, material='pedra', guarda=None)
    c.escada('pier', 'descanso', 2.3, -25.9, 'l', 2.5, material='pedra', guarda=None)
    c.solido(-24, 24, -24.6, -23.0, -10, -0.03, 'CastleStoneDark', fora=True)
    c.solido(-24, 24, -23.0, -20.6, -3.4, -0.03, 'CastleStoneDark', fora=True)
    c.guardas.append(('ferro', [[(12.5, 0.05, -27.1), (15.3, 0.05, -27.1), (15.3, 0.05, -23.1)]]))
    c.guardas.append(('ferro', [[(12.4, 0.05, -27.1), (9.1, -2.2, -27.1), (5.9, -2.2, -27.1), (2.3, -4.5, -27.1)]]))
    for x, z in ((-6.9, -30.1), (0.4, -30.1), (3.4, -30.1)): pier.poe('p_amarrador', x, z)
    pier.poe('p_caixote_peixe', -6.6, -25.4, 0)
    pier.poe('rede_pilha', -4.6, -25.3, 10)
    pier.poe('p_corda_rolo', 2.4, -29.2)
    pier.poe('banco_cidade', -1.7, -25.1, 180)
    pier.saque(-3.0, -27.4, 'Fishing')
    pier.posto(-5.0, -28.2, 180, 'guarda')

    def agua_():
        b = bloco('rampa_mar')
        with b.frame(-3.2, 0, -30.6, 180): escadaria(b, 0.0, -4.5, 9, 0.2, 0.36, 1.7, -10.5, nivelMar, muro=0.5, alto=0.3)
        for x, z, giro in ((-7.4, -28.75, -90), (5.9, -28.95, 90)):
            with b.frame(x, 0, z, giro): escadaria(b, 0.0, -4.5, 9, 0.2, 0.36, 1.05, -10.5, nivelMar, muro=0.4, alto=0.3)
        for x, z in ((1.6, -30.9), (4.2, -30.9)):
            for y in (-4.75, -5.3): b.d.rings([[(x + math.cos(math.tau * i / 12) * r, y + math.sin(math.tau * i / 12) * r, z + d) for i in range(12)] for r, d in ((0.2, 0.0), (0.36, 0.0), (0.36, 0.24), (0.2, 0.24))], 'Rubber', (True, True))
    o.depois.append(agua_)
    o.depois.append(lambda: desenha(bloco('bote_mar'), 'bote', 2.9, nivelMar - 0.25, -32.4, 85, 0))
    amarra_barco(o, 'bote', 2.9, nivelMar - 0.25, -32.4, 85, [(0, (3.4, -4.5, -30.1))], nivelMar, 0.15)
    return c


@lugar
def farol_ilha():
    o = Obra('farol_ilha', 'ILHA/', 'Farol da Ilha')
    o.agua, o.alcance = nivelMar, 40.0
    o.chao = lambda x, z: 0.0 if z > beira else -10.0
    sitio(o, 'nivelado', 25, 14)
    mar(o, -beira, 46, 5, nivelMar, 180)
    portao(o, 0, 27, 0, 6)
    t, s = torre(o)
    chao = Chao(o, raio=1.6)
    chao.rua([(0, 28.4), (0, 17)], 6, 'estrada_terra', solta=(1,))
    chao.portao(0, 27, 0, 6)
    cupula(o, t)
    lampada_grande(o, t)
    peso_do_relogio(o, t, s)
    mobilia_torre(o, t, s)
    c, m = casa(o), maquinas(o)
    descida(o)
    chao.praca((0, 16.6, 4.4), 'laje_rasa')
    chao.calcada([(0, 14), (0, -2.6)], 3.0, 'laje_rasa', solta=(1,))
    chao.calcada([(-1, 16.2), (-11.8, 16.2), (-11.8, 13.7)], 2.0, 'laje_rasa', curva=2, solta=(1,))
    chao.calcada([(0, 5.2), (9.4, 5.2)], 2.2, 'laje_rasa', solta=(1,))
    chao.calcada([(0, 0.4), (4.6, -2.2), (13.9, -13), (13.9, -22.8)], 2.2, 'laje_rasa', curva=4, solta=(1,))
    chao.calcada([(-6.0, -9), (-9.6, -9), (-11.2, -2.0), (-11.2, 1.6)], 1.8, 'laje_rasa', curva=3, solta=(0, 1))
    chao.liga(m, 'sala_maquinas', 'n', 3.0, piso='laje_rasa')
    chao.calcada([(1.0, 14.2), (3.0, 11.0), (17.0, 11.6), (20.5, 11.8)], 1.8, 'laje_rasa', curva=3, solta=(1,))
    mureta(o, [(-23.4, -7.5), (-19.5, -15.5), (-12.5, -21.8), (11.9, -21.8)], nome='mureta_o')
    mureta(o, [(15.9, -21.8), (20.6, -17), (23.6, -8), (24.4, 1.0)], nome='mureta_l')
    pedras_soltas(o, [(-21.6, -5.6, -25.6, 3.4, 5.6, 2.2, 10), (-16.8, -6.4, -25.8, 3.4, 5.2, 2.4, 60), (-12.6, -5.8, -25.2, 2.7, 4.4, 1.6, 130), (20.4, -5.4, -25.6, 3.0, 5.4, 2.2, 200), (24.0, -6.4, -25.2, 2.8, 5.6, 2.2, 20), (-14.6, -6.6, -24.9, 2.3, 4.6, 1.9, 95), (-19.3, -6.6, -24.9, 2.3, 4.6, 1.9, 35), (22.3, -6.6, -24.9, 2.3, 4.6, 1.9, 165)], nome='costao', chao=-10.4)
    pedras_soltas(o, [(20.8, 0.1, -12.6, 1.5, 1.1, 1.2, 10), (-20.9, 0.1, -9.6, 1.3, 1.0, 1.6, 70), (9.0, 0.0, -18.6, 1.4, 0.9, 1.1, 150), (-9.6, 0.0, -17.8, 1.6, 1.1, 1.3, 210), (23.4, 0.1, 12.4, 1.4, 1.2, 1.5, 270)], nome='pedra_topo', chao=-0.6)
    for x, z in ((-5.4, 19.6), (6.5, 9.6), (11.2, -17.2), (-8.0, 1.6)): o.poe('p_poste_praca', x, z)
    for x, z, i in ((-21.5, 18.2, 0), (10.2, 19.5, 1), (20.4, 14.4, 2), (-14.4, 20.4, 3)): o.poe('p_coqueiro', x, z, i * 70, semente=i)
    for x, y, z in ((3.6, 3.4, -1.0), (-7.6, 3.4, -9.0), (0.0, 3.4, -17.0), (8.6, 0.6, -25.2), (-1.0, -2.0, -26.0)): o.ponto(None, 'luz', 'TorchGlow', x, y, z, 0, 11, 1.9, 1.5)
    for x, y, z in ((13.6, 0.05, -23.4), (-3.6, -4.5, -25.0)): o.poe('lanterna_poste', x, z, 0, y=y, livre='poste na beira da plataforma')
    o.poe('mastro_bandeira', 6.6, 16.4, 90)
    o.poe('banco_cidade', -4.6, -19.6, 180)
    o.poe('banco_cidade', 5.4, -19.6, 180, semente=1)
    o.poe('varal_roupa', -22.4, 2.2, 80)
    o.poe('bote', -9.4, 22.6, 62, semente=1)
    o.poe('ancora', 5.2, 22.8, -40)
    o.excecao('VAO', -21.6, 3.4, 12.6, 2.0, 'beiral da empena passa por cima da laje do banheiro')
    for x, z in ((1.52, -32.1), (1.59, -32.94)): o.ponta_livre(x, -4.8, z)
    veiculo(o, 'carro', 9.6, 21.0, 60)
    o.posto(3.2, 12.0, 0, 'guarda')
    flores(o, [(-2.6, 18.4), (2.6, 14.6), (-2.7, 9.8), (-8.6, 14.4), (-18.8, 14.6), (9.0, 9.6)])
    mato(o, [(-23.8, 8.5), (-17.6, 20.6), (13.4, 14.2), (22.6, 6.0), (18.4, -13.6), (-15.8, -13.2), (7.6, -4.2), (-6.4, -19.4)])
    o.vistas += [('chegada', (7, 1.8, 40), (0, 13, -6), 20), ('mar', (24, -2.8, -52), (0, 11, -6), 20), ('longe', (-60, 6, 60), (0, 14, -6), 32), ('galeria', (dir_(300, 5.2)[0], altoLente + 1.65, dir_(300, 5.2)[1] - 9), (6, altoLente - 6, 30), 15), ('lente', (dir_(300, 3.4)[0], altoLente + 1.6, dir_(300, 3.4)[1] - 9), (0, altoLente + 1.9, -9), 15), ('poco', (0.0, 1.9, -7.7), (0, 14, -9.05), 14), ('varanda', (-21.0, 1.8, 2.4), (-9, 1.5, 3.6), 15), ('pier', (4.9, -2.8, -29.8), (-6, -4.2, -27), 15)]
    o.termina()


roda_lugares()
