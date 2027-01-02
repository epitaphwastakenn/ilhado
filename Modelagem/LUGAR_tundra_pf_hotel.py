from LUGAR_tundra_pf_comercio_kit import *

y0, y1, y2, y3 = 0.2, 3.9, 7.2, 10.5
frente, tras = 7.9, -10.6
cume, eaves = 16.7, 10.55


def telha_centro(x): return eaves + (6.95 - abs(x)) * (cume - eaves) / 6.95


def estrutura(o):
    c = o.corpo('hotel', fora=[(1.25, 'castelo'), (None, 'reboco_creme')], te=te, madeira=True, acesas=0.0)
    s = {}
    def sala(nome, *a, **op): s[nome] = c.sala(nome, *a, **op)
    sala('vestibulo', -2.6, 2.6, 8.35, 10.5, y0, 2.9, piso='tc_pedra', parede='tc_madeira', teto='PlankLight')
    sala('saguao', -6.5, 6.5, -3.0, frente, y0, 6.6, piso='tc_xadrez', parede='tc_saguao', teto='PlasterCream', cobre=0.4)
    sala('galeria', -6.5, 6.5, -3.0, 0.5, y1, 2.9, piso='tc_tabua', parede='tc_saguao', teto='PlasterCream', dentro=True, laje=0.4, cobre=0.4)
    sala('restaurante', -14, -6.95, -3.0, frente, y0, 3.3, piso='tc_tabua', parede='tc_quarto_verde', teto='PlasterCream', cobre=0.4, vigas='x')
    sala('sauna', 6.95, 14, 2.4, frente, y0, 3.3, piso='tc_ripa', parede='tc_sauna', teto='LogLight', cobre=0.4)
    sala('vestiario', 6.95, 14, -3.0, 1.95, y0, 3.3, piso='tc_pedra', parede='tc_sauna', teto='LogLight', cobre=0.4)
    sala('cozinha', -14, -2.45, tras, -3.45, y0, 3.3, piso='branco', parede='tc_cozinha', teto='PlasterWhite', cobre=0.4)
    sala('lenha', 2.45, 8.2, tras, -3.45, y0, 3.3, piso='tc_pedra', parede='castelo', teto='PlankDark', cobre=0.4)
    sala('lavanderia', 8.65, 14, tras, -3.45, y0, 3.3, piso='branco', parede='tc_cozinha', teto='PlasterWhite', cobre=0.4)
    for k, y in enumerate((y0, y1, y2, y3)): sala('servico%d' % k, -2.02, 2.02, tras, -3.45, y, (3.3, 2.9, 2.9, 2.6)[k], piso='tc_tabua', parede='tc_madeira', teto='PlasterCream', laje=0.4, cobre=0.4 if k < 3 else 0.15)
    alto = dict(piso='tc_tabua', teto='PlasterCream', laje=0.4, cobre=0.3, vigas='x')
    sala('quarto_neve', -14, -6.95, -1.2, frente, y1, 2.9, parede='tc_quarto_azul', **alto)
    sala('quarto_alce', -14, -6.95, tras, -1.6, y1, 2.9, parede='tc_quarto_verde', **alto)
    sala('quarto_noivos', 6.95, 14, -1.2, frente, y1, 2.9, parede='tc_quarto_ocre', **alto)
    sala('quarto_velho', 6.95, 14, tras, -1.6, y1, 2.9, parede='tc_quarto_azul', **alto)
    sala('banho', -6.5, -2.45, tras, -3.45, y1, 2.9, piso='branco', parede='tc_cozinha', teto='PlasterWhite', laje=0.4, cobre=0.4)
    sala('rouparia', 2.45, 6.5, tras, -3.45, y1, 2.9, piso='tc_tabua', parede='tc_madeira', teto='PlasterCream', laje=0.4, cobre=0.4)
    sala('salao', -6.5, 6.5, -3.0, frente, y2, 2.9, piso='tc_carpete', parede='vinho', teto='PlasterCream', laje=0.4, cobre=0.4, vigas='x')
    sala('escritorio', -6.5, -2.45, tras, -3.45, y2, 2.9, piso='tc_tabua', parede='vinho', teto='PlasterCream', laje=0.4, cobre=0.4)
    sala('quarto_familia', 2.45, 6.5, tras, -3.45, y2, 2.9, piso='tc_carpete', parede='vinho', teto='PlasterCream', laje=0.4, cobre=0.4)
    sala('sotao', -3.2, 3.2, -3.0, frente, y3, 2.6, piso='tabua', parede='tc_madeira', teto='PlankDark', laje=0.4, cobre=0.15)
    for nome, x0, x1, z1, y in (('sacada_o', -13.6, -7.8, 10.0, y1), ('sacada_l', 7.8, 13.6, 10.0, y1), ('sacada_f', -4.6, 4.6, 10.2, y2)):
        sala(nome, x0, x1, 8.35, z1, y, ceu=True, piso='tc_tabua', laje=0.28)
        c.guardas.append(('madeira', [[(x0 + 0.1, y, 8.45), (x0 + 0.1, y, z1 - 0.1), (x1 - 0.1, y, z1 - 0.1), (x1 - 0.1, y, 8.45)]]))
        n = 3 if y == y1 else 4
        maos(c, y - 0.28, [(x0 + 0.5 + (x1 - x0 - 1.0) * i / n, 8.35, 0) for i in range(n + 1)], z1 - 8.55, 'WoodDark', 0.9)
    c.solido(-6.5, 6.5, -3.0, 0.5, 3.5, y1, 'WoodLight')
    c.solido(5.75, 6.5, 4.0, 6.8, y0, 6.8, 'CastleStone')
    c.solido(5.75, 6.5, 4.0, 6.8, y2, 10.1, 'CastleStone')
    c.solido(5.2, 6.3, 4.85, 5.95, 10.2, 15.0, 'CastleStone', fora=True)
    c.solido(5.1, 6.4, 4.75, 6.05, 15.0, 15.25, 'CastleStoneDark', fora=True)
    c.solido(-12.6, -11.6, tras + 1.0, tras + 2.0, 7.3, 12.4, 'CastleStone', fora=True)
    c.solido(-12.7, -11.5, tras + 0.9, tras + 2.1, 12.4, 12.62, 'CastleStoneDark', fora=True)
    c.solido(-2.3, 2.3, 10.95, 11.8, -0.8, 0.1, 'CastleStone', fora=True)
    return c, s


def aberturas(c):
    c.porta('vestibulo', 'fora', 'n', 0, 2.2, 2.6)
    c.porta('saguao', 'vestibulo', 'n', 0, 2.2, 2.6)
    c.janela('vestibulo', 'l', 9.5, 1.2, 1.4, 1.0)
    for x in (-4.6, 4.6): c.janela('saguao', 'n', x, 1.8, 4.6, 0.95)
    c.abre('saguao', 'restaurante', 'o', -1.4, 2.0, 2.6, 'vao')
    c.porta('saguao', 'vestiario', 'l', 0.4, 1.3, 2.5)
    c.porta('saguao', 'servico0', 's', 0.7, 1.4, 2.5)
    c.porta('vestiario', 'sauna', 'n', 8.4, 1.3, 2.5)
    c.porta('vestiario', 'lavanderia', 's', 12.4, 1.3, 2.5)
    c.porta('lavanderia', 'lenha', 'o', -5.0, 1.3, 2.5)
    c.porta('lenha', 'fora', 's', 5.6, 1.4, 2.5)
    c.porta('lenha', 'servico0', 'o', -4.15, 1.2, 2.5)
    c.porta('cozinha', 'servico0', 'l', -4.15, 1.2, 2.5)
    c.porta('cozinha', 'fora', 's', -4.6, 1.4, 2.5)
    c.abre('restaurante', 'cozinha', 's', -8.4, 1.6, 2.6, 'vao')
    for x in (-12.4, -8.5): c.janela('restaurante', 'n', x, 1.7, 1.7, 0.9)
    for z in (-1.2, 2.4, 5.8): c.janela('restaurante', 'o', z, 1.7, 1.7, 0.9)
    for x in (-12.2, -8.2): c.janela('cozinha', 's', x, 1.6, 1.3, 1.3)
    c.janela('sauna', 'n', 10.5, 2.0, 0.8, 1.7)
    c.janela('vestiario', 'l', -0.6, 1.6, 0.9, 1.7)
    c.janela('lavanderia', 'l', -7.0, 1.6, 1.3, 1.2)
    c.janela('lavanderia', 's', 11.4, 1.6, 1.3, 1.2)
    for k in range(3):
        c.escada('servico%d' % k, 'servico%d' % (k + 1), 0.97, -4.95, 's', 1.7, 'U', 'madeira', 'd', 'madeira')
        c.janela('servico%d' % k, 's', 0, 1.4, 1.0, 2.1 if k < 1 else 1.75)
    c.escada('saguao', 'galeria', -5.6, 6.25, 's', 1.75, material='madeira', guarda='madeira')
    c.guardas.append(('madeira', [[(-4.66, y1, 0.44), (6.44, y1, 0.44)]]))
    c.porta('galeria', 'quarto_neve', 'o', -0.45, 1.2, 2.5)
    c.porta('galeria', 'quarto_alce', 'o', -2.3, 1.2, 2.5)
    c.porta('galeria', 'quarto_noivos', 'l', -0.45, 1.2, 2.5)
    c.porta('galeria', 'quarto_velho', 'l', -2.3, 1.2, 2.5)
    c.porta('galeria', 'banho', 's', -4.4, 1.2, 2.5)
    c.porta('galeria', 'rouparia', 's', 4.4, 1.2, 2.5)
    c.abre('galeria', 'servico1', 's', 0, 1.7, 2.5, 'vao')
    for q, x, lado in (('quarto_neve', -1, 'o'), ('quarto_noivos', 1, 'l')):
        c.porta(q, 'sacada_' + lado, 'n', x * 10.7, 1.5, 2.5)
        for u in (8.7, 12.7): c.janela(q, 'n', x * u, 1.3, 1.5, 0.95)
        for z in (1.4, 5.2): c.janela(q, lado, z, 1.6, 1.5, 0.95)
    for q, x, lado in (('quarto_alce', -1, 'o'), ('quarto_velho', 1, 'l')):
        for u in (9.0, 12.4): c.janela(q, 's', x * u, 1.5, 1.5, 0.95)
        c.janela(q, lado, -5.6, 1.6, 1.5, 0.95)
    for u, q in ((-4.4, 'banho'), (4.4, 'rouparia')): c.janela(q, 's', u, 1.4, 1.2, 1.2)
    c.abre('salao', 'servico2', 's', 0, 1.7, 2.5, 'vao')
    c.porta('salao', 'escritorio', 's', -4.4, 1.3, 2.5)
    c.porta('salao', 'quarto_familia', 's', 4.4, 1.3, 2.5)
    c.porta('salao', 'sacada_f', 'n', 0, 2.0, 2.5)
    for x in (-3.4, 3.4): c.janela('salao', 'n', x, 1.6, 1.6, 0.9)
    for u, q in ((-4.4, 'escritorio'), (4.4, 'quarto_familia')): c.janela(q, 's', u, 1.6, 1.4, 1.0)
    c.abre('sotao', 'servico3', 's', 0, 1.6, 2.4, 'vao')
    c.janela('sotao', 'n', 0, 2.0, 1.5, 0.7)
    retas(c)


def telhados(o, c):
    for s in (-1, 1): duas_aguas(c, s * 14.45, s * 6.95, s * 10.7, tras - te, frente + te, 7.12, 11.2, 'ardosia', 0.45, 0.0, semente=5 + s)
    duas_aguas(c, 6.95, -6.95, 0.0, tras - te, frente + te, eaves, cume, 'ardosia', 0.5, 0.5, semente=11)

    def paredes_do_alto(b):
        for sinal, z, meio, q in ((1, frente + te / 2, 3.65, 'n'), (-1, tras - te / 2, 2.47, 's')):
            for s in (-1, 1): oitao(b, s * 10.7, z, 0 if sinal > 0 else 180, 7.5, 7.1, 4.05, te, 'reboco_creme', 'reboco_creme', (), 5)
            alto = 13.25
            for s in (-1, 1): chapa_parede(b, [(s * meio, 10.45), (s * 6.95, 10.45), (s * 6.95, eaves), (s * meio, telha_centro(meio) - 0.1)], z, te, 'PlasterCream', sinal)
            chapa_parede(b, [(-meio, alto), (meio, alto), (meio, telha_centro(meio) - 0.1), (0, cume - 0.1), (-meio, telha_centro(meio) - 0.1)], z, te, 'PlasterCream', sinal)
            face = z + sinal * te / 2 + sinal * 0.02
            enxaimel(b, face, sinal, [((-6.9, 10.5), (6.9, 10.5)), ((-meio - 0.1, 10.5), (-meio - 0.1, telha_centro(meio) - 0.3)), ((meio + 0.1, 10.5), (meio + 0.1, telha_centro(meio) - 0.3)), ((-meio, 13.3), (meio, 13.3)), ((0, 13.3), (0, cume - 0.25)), ((-meio, 13.3), (-0.1, 15.6)), ((meio, 13.3), (0.1, 15.6)), ((-meio - 0.1, 12.3), (-5.9, 10.5)), ((meio + 0.1, 12.3), (5.9, 10.5))])
            for s in (-1, 1): enxaimel(b, face, sinal, [((s * 6.98, 7.14), (s * 14.4, 7.14)), ((s * 10.7, 7.14), (s * 10.7, 11.0)), ((s * 8.6, 7.14), (s * 10.6, 9.4)), ((s * 12.8, 7.14), (s * 10.8, 9.4)), ((s * 9.1, 9.35), (s * 12.3, 9.35))])
        for s in (-1, 1):
            for zz in (frente + te + 0.5, tras - te - 0.5):
                passo = 0.045 if zz > 0 else -0.045
                for xr, larg, a, y in ((0, 7.45, cume, eaves - 0.45), (s * 10.7, 3.75, 11.2, 7.12)):
                    if xr == 0 or True: b.k.viga((xr, a - 0.24, zz + passo), (xr + s * larg, y - 0.24, zz + passo), 0.22, 0.07, 'WoodDark', 0)
                    if xr: b.k.viga((xr, a - 0.24, zz + passo), (xr - s * larg, y - 0.24, zz + passo), 0.22, 0.07, 'WoodDark', 0)
    depois(c, paredes_do_alto)
    o.poe('tcm_letreiro_hotel', 0, 8.4, 0, y=17.0, livre='letreiro de telhado apoiado nos postes de ferro', cor='Fire')

    def postes(b):
        for x in (-3.65, -1.25, 1.15, 3.55):
            pe = telha_centro(x) + 0.07
            for dz in (0.0,): b.k.tijolo(x - 0.05, pe, 8.35, x + 0.05, 17.05, 8.45, 'CharStrap')
            b.k.tube((x, 16.9, 8.38), (x, pe, 7.0), 0.035, None, 5, 'CharStrap')
        for y in (16.2,): b.k.tijolo(-1.25, y, 8.36, 1.15, y + 0.06, 8.44, 'CharStrap')
        for x0, x1 in ((-3.65, -1.25), (3.55, 1.15)): b.k.viga((x0, telha_centro(x0) + 0.4, 8.4), (x1, 16.9, 8.4), 0.06, 0.06, 'CharStrap', 0)
    depois(c, postes)


def fachada(o, c):
    letreiro(c, 'GRANDE HOTEL ALPINO', 0, 3.33, 10.95, 0, 4.7, 0.44, 'CastleBanner', 'TorchGlow', None, True, 'AgedGold', luz=False)
    venezianas(c, 'TimberRed', salas=('quarto_alce', 'quarto_velho', 'banho', 'rouparia', 'cozinha', 'lavanderia', 'escritorio', 'quarto_familia', 'salao', 'restaurante'))

    def enfeite(b):
        for x in (-1.9, 1.9):
            b.k.tube((x, 3.05, 10.95), (x, 2.9, 11.85), 0.03, None, 5, 'CharStrap')
            b.k.tube((x, 3.5, 10.97), (x, 2.92, 11.8), 0.02, None, 5, 'CharStrap')
        b.k.quad((-2.1, 2.93, 11.9), (2.1, 2.93, 11.9), (2.1, 3.08, 10.95), (-2.1, 3.08, 10.95), 'LabTeal')
        b.k.quad((2.1, 2.88, 11.9), (-2.1, 2.88, 11.9), (-2.1, 3.03, 10.95), (2.1, 3.03, 10.95), 'WoodDark')
        b.k.quad((-2.1, 2.88, 11.9), (2.1, 2.88, 11.9), (2.1, 2.93, 11.9), (-2.1, 2.93, 11.9), 'AgedGold')
        for s in (-1, 1):
            q = [(s * 2.1, 2.88, 11.9), (s * 2.1, 3.03, 10.95), (s * 2.1, 3.08, 10.95), (s * 2.1, 2.93, 11.9)]
            b.k.quad(*(q if s > 0 else q[::-1]), 'AgedGold')
        for i in range(9): b.g.blob((-1.8 + i * 0.45, 2.83, 11.82), 0.05, 'HotSpark' if i % 2 else 'PlasterCream', 1)
        b.marca('luz', 'TorchGlow', 0, 2.5, 11.4, 0, 9.0, 1.8, 1.5)
        for x, y, z in ((-10.7, y1, 9.9), (10.7, y1, 9.9), (0, y2, 10.1)):
            for k in range(-2, 3): b.d.quina(x + k * 0.9 - 0.3, y - 0.26, z + 0.1, x + k * 0.9 + 0.3, y - 0.1, z + 0.14, 'TimberRed')
        for x, z, g, y in ((14.45, 7.6, 90, 6.7), (14.45, -10.4, 90, 6.7), (-14.45, 7.6, -90, 6.7), (-14.45, -10.4, -90, 6.7), (7.2, -11.05, 180, 6.9), (-7.2, -11.05, 180, 6.9)): calha(b, x, z, g, 0.05, y)
    depois(c, enfeite)
    o.poe('pilha_lenha', 9.9, -11.42, 180), o.poe('pilha_lenha', 11.6, -11.42, 180), o.poe('barril', 3.0, -11.48, 0), o.poe('caixote', 2.1, -11.5, 8), o.poe('caixote', -9.9, -11.5, -6), o.poe('barril', -10.8, -11.46, 0)
    o.poe('pilha_lenha', -12.4, 8.72, 0)
    o.poe('pilha_lenha', -10.6, 8.72, 0)
    o.poe('tcm_esquis', 9.2, 8.75, 0, semente=1)
    o.poe('banco_jardim', 11.9, 8.95, 0)
    for x in (-10.45, 11.9): o.item(None, 'lanterna_parede', x, 1.9, 8.38, 0, corpo=c, alcance=8, forca=1.8, livre='lanterna presa na parede embaixo da sacada')
    for x, y in ((-12.0, y1 + 2.0), (12.0, y1 + 2.0), (-2.0, y2 + 1.9), (2.0, y2 + 1.9)): o.item(None, 'com_arandela', x, y, 8.38, 0, corpo=c, alcance=7, forca=1.4, livre='arandela presa na parede da sacada')
    for x in (-3.4, 3.4): o.item(None, 'lanterna_parede', x, 1.9, 8.38, 0, corpo=c, alcance=9, forca=2.0, livre='lanterna presa na parede ao lado da entrada')


def terreo(o, s):
    q = s['vestibulo']
    q.encosta('roupas_gancho', 'o', 9.45, y=1.05)
    q.teto('luminaria_globo', 0, 9.4, alcance=6, forca=1.4)
    q = s['saguao']
    q.poe('tcm_elevador', -2.6, 1.6, 0)
    q.poe('lareira_nobre', 5.735, 5.4, -90)
    depois(s['saguao'].c, lambda b: desenha(b, 'mato_trofeu', 5.735, 2.5, 5.4, -90, 1))
    q.poe('com_tapete_grande', 1.9, 4.6, 90, semente=1)
    q.poe('sofa_saguao', 0.3, 4.9, 90)
    q.poe('poltrona', 2.6, 7.1, 180)
    q.poe('poltrona', 2.4, 2.9, 20)
    q.poe('mesa_centro', 2.0, 5.0, 90)
    q.poe('balcao_hotel', 4.0, -0.9, 0)
    q.encosta('escaninho_chaves', 's', 3.2, y=1.4)
    q.poe('cadeira_escritorio', 4.6, -2.1, 0)
    q.encosta('cofre_pequeno', 's', 5.9)
    q.encosta('relogio', 's', -2.2)
    q.encosta('com_quadro', 's', -3.7, y=1.6, semente=2)
    q.poe('com_carrinho_mala', -3.0, 6.9, 90)
    q.encosta('tcm_esquis', 's', -5.6)
    q.teto('lustre_nobre', 1.2, 4.2, cor='TorchGlow', alcance=15, forca=2.6)
    luzes(q, ((4.0, -1.8), (-4.4, -1.6), (0.2, -1.6)), 'com_globo', 9, 1.9)
    q.luz(-4.2, 4.6, 5.2, 'TorchGlow', 9, 1.6)
    q.saque(-0.2, -2.2, 'General')
    q.caixa_saque('roupas', 'l', 2.6)
    q.posto(0.4, 1.4, 0, 'capanga', 12)
    r = s['restaurante']
    for i, (x, z) in enumerate(((-12.4, 5.9), (-9.2, 5.6), (-10.8, 3.4), (-12.4, 1.0), (-9.2, 1.4))): mesa_posta(o, r, x, z, lugares='ed' if i % 2 else 'ft', semente=i % 2)
    r.encosta('com_garrafeira', 'l', 4.6)
    r.encosta('mato_trofeu', 'l', 1.6, y=1.5)
    r.encosta('comoda_espelho', 'l', 6.9)
    luzes(r, ((-10.7, 4.2), (-10.7, 0.4)), 'lustre_ferro', 10, 2.0)
    r.saque(-10.6, -1.2, 'Living')
    r.posto(-10.8, 4.0, 90, 'capanga', 9)
    k = s['cozinha']
    k.encosta('fogao_industrial', 's', -10.2)
    k.encosta('pia_inox', 's', -12.6)
    k.encosta('geladeira', 'o', -8.0)
    k.encosta('estante_potes', 'o', -6.0)
    k.encosta('lz_paes', 'n', -12.4)
    k.encosta('panelas_parede', 'n', -10.6, y=1.6)
    q = k.poe('mesa_cozinha', -9.6, -7.0)
    posta(o, q, (('pao', -0.52, -0.18), ('queijo', -0.17, 0.12)))
    k.poe('mesa_cozinha', -6.4, -7.0, 90)
    k.encosta('sacos_pilha', 'n', -6.0)
    k.teto('carnes_teto', -9.6, -7.0)
    luzes(k, ((-11.4, -7.0), (-5.2, -6.0)), 'com_globo', 9, 1.9)
    k.saque(-7.8, -5.2, 'Kitchen')
    k.caixa_saque('mercado', 'l', -7.4)
    q = s['lenha']
    q.encosta('fogao_lenha', 'l', -8.6)
    q.encosta('pilha_lenha', 'n', 5.4)
    q.encosta('ic_lenha', 'n', 7.2)
    q.encosta('serra_tronco', 'o', -8.0)
    q.encosta('caixa_ferramentas', 'o', -6.2)
    luzes(q, ((5.0, -6.6),), 'com_pendente', 9, 1.9)
    q.saque(5.0, -6.0, 'Tools')
    q = s['lavanderia']
    for z in (-9.6, -8.8): q.encosta('maquina_lavar', 'o', z, semente=int(z < -9))
    q.encosta('tanque_roupa', 's', 9.6)
    q.encosta('com_rouparia', 'n', 9.6)
    q.encosta('com_rouparia', 'l', -4.9, semente=1)
    luzes(q, ((11.4, -6.8),), 'com_globo', 9, 1.9)
    q.saque(11.4, -6.4, 'Clothing')
    q = s['vestiario']
    for z in (-2.4, 1.1): q.encosta('armario_vestiario', 'l', z)
    q.encosta('banco_vestiario', 's', 9.6)
    q.poe('banco_vestiario', 10.6, -0.2)
    q.encosta('com_rouparia', 'n', 11.6)
    q.encosta('roupas_gancho', 's', 9.6, y=1.2)
    luzes(q, ((10.4, -0.6),), 'com_globo', 8, 1.7)
    q.saque(8.4, -1.0, 'Clothing')
    q = s['sauna']
    q.encosta('tcm_banco_sauna', 'l', 3.9)
    q.encosta('tcm_banco_sauna', 'n', 10.6, semente=1)
    q.poe('tcm_fornalha', 7.7, 5.6, 90)
    q.luz(10.4, 2.6, 4.6, 'TorchGlow', 8, 1.6)
    q.teto('com_globo', 10.4, 4.2, cor='TorchGlow', alcance=6, forca=0.9)
    q.saque(10.4, 3.6, 'Clothing')


def quartos(o, s):
    q = s['quarto_neve']
    cama(q, 'o', 3.3, semente=0, criados=(1, -1), quadro=False)
    q.poe('com_tapete', -10.6, 3.3, 90, semente=0)
    q.encosta('guarda_roupa', 'l', 3.4)
    q.encosta('comoda_espelho', 's', -11.2)
    q.poe('poltrona', -13.0, 6.9, 135)
    q.poe('mesa_centro', -12.0, 5.9, 45)
    q.poe('poltrona', -8.6, 0.4, -60)
    q.encosta('arca', 's', -9.4)
    q.encosta('estante_livros', 'l', 5.4)
    luzes(q, ((-10.5, 3.4),), 'com_globo', 12, 2.6)
    q.saque(-9.4, 1.2, 'Bedroom')
    q.caixa_saque('roupas', 's', -13.0)
    q.encosta('com_quadro', 's', -9.4, y=1.5, semente=2)
    q = s['quarto_alce']
    cama(q, 'o', -8.6, semente=1, criados=(1,), quadro=False)
    q.encosta('cama_solteiro_cidade', 'l', -8.8, semente=1)
    q.poe('com_tapete', -10.5, -7.6, 90, semente=1)
    q.encosta('mato_trofeu', 'n', -10.8, y=1.4)
    q.encosta('sofa_sala', 'n', -10.8, semente=1)
    q.encosta('guarda_roupa', 'l', -5.6)
    q.encosta('mala_aberta', 'o', -3.4)
    q.poe('mesa_centro', -10.8, -4.0, 0)
    q.poe('poltrona', -12.7, -4.6, 60)
    q.poe('com_tapete', -10.8, -4.0, 0, semente=3)
    q.encosta('comoda', 's', -10.7)
    luzes(q, ((-10.5, -6.0),), 'com_globo', 12, 2.6)
    q.saque(-10.6, -4.6, 'Bedroom')
    q.posto(-9.2, -4.2, 90, 'capanga', 8)
    q = s['quarto_noivos']
    cama(q, 'l', 3.3, semente=2, criados=(1, -1), quadro=False)
    q.poe('com_tapete', 10.6, 3.3, 90, semente=2)
    q.encosta('com_banheira', 's', 11.4)
    q.encosta('com_penteadeira', 'o', 5.6)
    q.encosta('guarda_roupa', 'o', 3.2, semente=1)
    q.encosta('comoda_espelho', 's', 9.2, semente=1)
    q.poe('poltrona', 9.0, 6.9, 200)
    q.encosta('arca', 'l', 0.6)
    mesa_posta(o, q, 12.8, 6.6, 'com_mesa_bar', 'e', 'com_cadeira_bar')
    luzes(q, ((10.5, 3.4),), 'com_globo', 12, 2.6)
    q.saque(9.4, 1.2, 'Bedroom')
    q = s['quarto_velho']
    q.encosta('cama_solteiro_cidade', 'l', -8.4, semente=0)
    q.encosta('com_criado', 'l', -7.4, cor='TorchGlow', alcance=3.5, forca=0.35)
    q.poe('balde_goteira', 10.4, -6.2) if 'balde_goteira' in acervo else None
    m = q.encosta('mesa_escritorio', 'o', -6.4)
    posta(o, m, (('maquina_escrever', 0.0, 0.05), ('folhas_soltas', -0.5, 0.0)))
    q.poe('cadeira_simples', 8.5, -6.4, -90)
    q.encosta('com_estante_livros', 'n', 10.4)
    q.encosta('com_estante_livros', 'n', 11.8, semente=1)
    q.encosta('poltrona', 'o', -9.4)
    q.poe('com_tapete', 10.9, -6.4, 90, semente=3)
    q.encosta('guarda_roupa', 's', 10.7, semente=1)
    q.encosta('malas', 'l', -3.0)
    q.poe('mesa_redonda', 11.2, -3.6)
    volta(q, o.itens[-1], 'e', 'cadeira_simples')
    q.encosta('com_quadro', 'o', -4.3, y=1.5, semente=6)
    luzes(q, ((10.5, -6.0),), 'com_globo', 12, 2.6)
    q.saque(10.8, -4.4, 'Office')
    q = s['banho']
    q.encosta('com_banheira', 'o', -8.6)
    q.encosta('com_vaso', 'l', -8.8), q.encosta('com_pia', 'l', -7.2), q.encosta('com_espelho', 'l', -7.2, y=1.25)
    q.encosta('com_pia', 'l', -6.2), q.encosta('com_espelho', 'l', -6.2, y=1.25)
    luzes(q, ((-4.4, -7.0),), 'com_globo', 7, 1.7)
    q.saque(-4.6, -5.6, 'Bathroom')
    q = s['rouparia']
    q.encosta('com_rouparia', 'l', -8.8), q.encosta('com_rouparia', 'l', -7.2, semente=1), q.encosta('com_arara', 'o', -8.0)
    luzes(q, ((4.4, -7.0),), 'com_globo', 7, 1.7)
    q.saque(4.2, -6.0, 'Clothing')
    q = s['galeria']
    None
    q.poe('tapete_corredor', 0.0, -1.4, 90)
    luzes(q, ((-3.4, -1.4), (3.4, -1.4)), 'com_globo', 7, 1.4)


def familia(o, s):
    q = s['salao']
    q.poe('lareira_nobre', 5.735, 5.4, -90)
    q.poe('com_tapete_grande', 2.0, 5.2, 90, semente=0)
    q.poe('sofa_saguao', 1.0, 5.4, 90)
    q.poe('poltrona', 3.2, 7.2, 180)
    q.poe('bl_roleta', 2.4, 0.6, 0)
    m = q.poe('mesa_redonda', -3.4, 1.8)
    volta(q, m, 'fted', 'cadeira_alta')
    posta(o, m, (('moedas', 0.25, 0.2), ('garrafas', -0.2, -0.2)))
    q.encosta('com_piano', 'o', 5.6)
    for z in (-1.6, 0.4): q.encosta('com_garrafeira', 'o', z) if z < 0 else None
    None
    q.encosta('com_quadro', 'l', 0.4, y=1.5, semente=4)
    q.encosta('com_quadro', 'l', -1.6, y=1.5, semente=6)
    q.encosta('com_jukebox', 's', -2.2)
    q.encosta('com_garrafeira', 's', 2.4)
    luzes(q, ((-3.4, 1.8), (2.4, 0.6)), 'com_pendente', 9, 1.9)
    luzes(q, ((2.4, 5.2),), 'com_lustre', 10, 2.0)
    q.saque(-1.0, 4.4, 'Bar')
    q.posto(-0.6, 3.4, 180, 'capanga', 10)
    q.posto(4.6, 2.4, -90, 'capanga_serrada', 8)
    o.ponto(q, 'gancho', 'sala_proibida', 0, y2, 2.45, 0, 6.3, 5.3)
    q = s['escritorio']
    q.poe('escrivaninha', -4.4, -8.4, 0)
    q.poe('cadeira_alta', -4.4, -7.45, 180)
    q.encosta('cofre_grande', 'o', -9.6)
    q.encosta('estante_livros', 'l', -8.6)
    q.encosta('arquivo_aco', 'l', -7.2)
    q.encosta('quadro_investigacao', 'o', -6.4, y=0.95)
    luzes(q, ((-4.4, -6.4),), 'com_pendente', 8, 1.9)
    q.caixa_saque('nobre', 'l', -5.6)
    q.saque(-5.4, -5.2, 'Office')
    q = s['quarto_familia']
    cama(q, 'l', -8.6, semente=2, criados=(1,), quadro=False)
    q.encosta('guarda_roupa', 'o', -8.4, semente=1)
    q.encosta('roupas_gancho', 'o', -6.4, y=1.0)
    luzes(q, ((4.4, -6.6),), 'com_pendente', 8, 1.8)
    q.caixa_saque('familia', 'o', -5.4)
    q.posto(4.2, -6.2, 0, 'capanga', 6)
    q = s['sotao']
    for i, (x, z, g) in enumerate(((-2.5, 6.6, 0), (-2.4, 4.9, 20))): q.poe('malas', x, z, g + 90)
    q.encosta('arca', 'l', 6.4), q.encosta('arca', 'l', 4.8)
    q.encosta('tcm_esquis', 'o', 2.6), q.encosta('com_manequim', 'l', 2.4), q.encosta('cama_palha', 'l', 0.6)
    q.encosta('com_costura', 'o', 0.4)
    luzes(q, ((0, 5.2), (0, 0.4)), 'lanterna_teto', 8, 1.7)
    q.caixa_saque('castelo', 'o', -1.6)
    q.saque(0.4, 3.4, 'Clothing')
    for k in range(4):
        luzes(s['servico%d' % k], ((0, -4.4),), 'com_globo', 9, 1.7)
        if k < 3: s['servico%d' % k].luz(0, 2.9 if k == 0 else 2.6, -9.4, 'TorchGlow', 7, 1.2)
    s['sacada_f'].poe('com_espreguicadeira', -3.2, 9.35, 90)
    s['sacada_f'].posto(2.6, 9.3, 0, 'capanga_atirador', 4)
    s['sacada_o'].poe('com_cadeira_bar', -13.0, 9.1, 40)


@peca_tundra
def pf_hotel():
    o = Obra('pf_hotel', 'TUNDRA/')
    sitio(o, 'nivelado', 16)
    c, s = estrutura(o)
    aberturas(c)
    telhados(o, c)
    fachada(o, c)
    terreo(o, s)
    quartos(o, s)
    familia(o, s)
    tudo_aceso(o)
    neva(o, 0.3)
    o.vistas += [('rua', (7, 1.8, 30), (0, 8, 0)), ('esquina', (-24, 6, 26), (0, 7, 0)), ('entrada', (2.5, 1.7, 17), (0, 2.8, 9)), ('fundos', (16, 5, -26), (0, 7, 0)), ('telhado', (12, 22, 24), (0, 14, 0))]
    o.termina()
