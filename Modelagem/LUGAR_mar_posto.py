from LUGAR_ilha_pesqueiros import *
from LUGAR_mar_kit import *
from OFICINA_mapas import bomba


def posto_flutuante():
    o = Obra('posto_flutuante', 'MAR/', 'Posto Maré Mansa')
    tona(o, 0.0, 30, 7)
    o.alcance = 40
    y, v = 0.9, 4.5
    w = o.corpo('tablado', 0, 0, 0, fora='m_estrado', te=0.2, alto=True, moderno=True)
    c = o.corpo('casa', 0, 0, 0, fora=[(y + 1.1, 'm_ripa_mar'), (None, 'm_ripa_branca')], te=0.2, alto=True, moderno=True)
    deque = w.sala('deque', -11, 12, -7, 6.5, y, ceu=True, piso='tabua', laje=0.34)
    pier = w.sala('pier', 12, 26, -1.7, 1.7, y, ceu=True, piso='tabua', laje=0.34)
    dedo = w.sala('dedo', -19.5, -11, 1.4, 5.0, y, ceu=True, piso='tabua', laje=0.34)
    bar = c.sala('bar', -10.2, -2.4, -6.2, -1.0, y + 0.06, 3.0, piso='tabua', parede='q_guarda', teto='PlankDark', laje=0.06, cobre=0.09)
    loja = c.sala('loja', -2.0, 4.6, -6.2, -1.0, y + 0.06, 3.0, piso='tabua', parede='q_guarda', teto='PlankDark', laje=0.06, cobre=0.09)
    alto = w.sala('mirante', -2.25, 4.85, -6.45, -0.75, v, ceu=True, piso='tabua', laje=0.25)
    w.escada('deque', 'mirante', 10.05, -5.3, 'o', 1.6, material='madeira', guarda='madeira')
    c.abre('bar', 'fora', 'n', -6.3, 5.2, 2.5, 'vao')
    c.abre('loja', 'fora', 'n', 1.3, 4.4, 2.5, 'vao')
    c.porta('bar', 'loja', 'l', -2.2, 1.3, 2.4, folha=False)
    c.porta('loja', 'fora', 'l', -2.0, 1.3, 2.4, folha=False)
    c.janela('bar', 'o', -4.0, 1.6, 1.3, 1.0)
    c.janela('loja', 's', 3.2, 1.6, 1.2, 1.1)
    w.guardas.append(('madeira', [[(4.75, v, -4.3), (4.75, v, -0.85), (-2.15, v, -0.85), (-2.15, v, -6.35), (4.75, v, -6.35), (4.75, v, -6.25)]]))
    w.guardas.append(('madeira', [[(-10.9, y, 1.2), (-10.9, y, -6.9), (11.9, y, -6.9), (11.9, y, -1.9)]]))

    def telhado(b):
        agua(b, (-2.15, 4.35, -0.1), (-2.15, 4.35, -6.9), (-10.9, 4.75, -6.9), (-10.9, 4.75, -0.1), 'm_zinco', 0.1, seed=4)
        for z in (-6.1, -1.1):
            b.k.tijolo(-10.35, 4.02, z - 0.09, -2.25, 4.3, z + 0.09, 'WoodDark')
        b.k.tijolo(-10.4, 4.02, -6.35, -10.2, 4.72, -0.85, 'WoodDark')
        for x in (-1.95, 4.55):
            for z in (-6.15, -1.05): b.k.tube((x, v, z), (x, v + (2.9 if x > 0 else 2.5), z), 0.075, None, 8, 'BarkDark', solid=True)
        agua(b, (5.1, v + 2.95, -0.5), (5.1, v + 2.95, -6.7), (-2.5, v + 2.5, -6.7), (-2.5, v + 2.5, -0.5), 'm_zinco', 0.1, seed=9)
        b.k.tube((4.55, v + 2.9, -6.15), (4.55, v + 6.0, -6.15), 0.06, 0.04, 8, 'SteelGrayDark', (True, True))
        b.g.blob((4.55, v + 6.08, -6.15), 0.14, 'LightBladeRed', 1)
        for q in range(4): b.k.tube((4.0, v + 4.3 + q * 0.35, -6.15), (5.1, v + 4.3 + q * 0.35, -6.15), 0.018, 0.018, 5, 'SteelGrayLight', (True, True))
    depois(w, telhado)

    def letreiro_():
        b = bloco('letreiro')
        b.k.tijolo(-9.4, 4.55, -0.28, -3.2, 5.65, -0.16, 'AirlinerTeal')
        b.k.tijolo(-9.5, 4.45, -0.3, -3.1, 4.55, -0.12, 'EyeWhite')
        b.k.tijolo(-9.5, 5.65, -0.3, -3.1, 5.75, -0.12, 'EyeWhite')
        for x in (-8.8, -3.8): b.k.tijolo(x - 0.06, 3.95, -0.42, x + 0.06, 5.5, -0.28, 'WoodDark')
        escrita(b, 'MARÉ MANSA', -6.3, 5.1, -0.155, 0, 0.72, 'EyeWhite', 'k', placa=(6.0, 1.0))
        b.k.tijolo(18.9, 2.95, 1.3, 22.1, 3.75, 1.4, 'HullRed')
        for x in (19.1, 21.9): b.k.tijolo(x - 0.06, y, 1.28, x + 0.06, 3.8, 1.42, 'WoodDark')
        for x in (19.1, 21.9): b.solido(x - 0.06, y, 1.28, x + 0.06, 3.8, 1.42)
        escrita(b, 'GASOLINA', 20.5, 3.35, 1.295, 180, 0.5, 'EyeWhite', 'k', placa=(3.0, 0.7))
    o.depois.append(letreiro_)
    flutuadores(o, [(-10.6, 10.6, z) for z in (-6.3, -3.2, 0, 3.2, 5.8)] + [(11.3, 25.6, z) for z in (-1.1, 1.1)] + [(-19.2, -11.3, z) for z in (2.0, 4.4)])
    estaca_guia(o, [(-11.3, -7.3), (12.3, -7.3), (-11.3, 6.8), (12.3, 6.8), (0, 6.8), (26.3, 0), (18.5, -2.0), (18.5, 2.0), (-19.8, 3.2), (0, -7.3)], 2.6, -9.0, y)
    desce_agua(o, 5.6, 6.5, 0, y)
    desce_agua(o, 26.0, -0.95, 90, y, w=1.4)
    desce_agua(o, -15.2, 1.4, 180, y)

    loja.poe('com_balcao', 0.3, -3.5, 0)
    loja.poe('com_balcao', 2.3, -3.5, 0)
    o.ponto(None, 'vendedor', 'mar', 1.3, y + 0.06, -4.7, 0)
    loja.encosta('est_armario_oleo', 's', -0.6)
    loja.encosta('com_boia', 'o', -4.6, y=1.6)
    loja.encosta('ic_estante_queijo', 's', 1.2)
    loja.caixa_saque('ferramentas', 'l', -4.6)
    loja.saque(4.0, -3.2, 'Garage')
    loja.teto('com_pendente', 1.3, -3.4, cor='TorchGlow', alcance=9, forca=1.9)
    bar.encosta('cs_bar_fundo', 's', -7.0)
    for x in (-8.0, -6.0): bar.poe('com_balcao', x, -4.15, 0)
    for x in (-8.5, -7.3, -6.1, -5.2): bar.poe('banqueta_bar', x, -3.3, 180)
    bar.encosta('com_freezer', 's', -3.6)
    bar.caixa_saque('mercado', 'o', -2.0)
    bar.encosta('com_peixe_parede', 'l', -5.4, y=1.7)
    for x in (-8.2, -5.0): bar.teto('com_pendente', x, -3.2, cor='TorchGlow', alcance=8.5, forca=1.7)
    bar.saque(-9.6, -5.5, 'Bar')
    bar.saque(-3.0, -2.9, 'Bar')
    bar.saque(-3.1, -1.6, 'Kitchen')
    deque.poe('est_papagaio', -9.7, 0.5, 20)
    for x, z in ((-7.4, 3.6), (-2.6, 4.0)):
        deque.poe('p_mesa_guarda_sol', x, z)
        for g in (35, 155, 275): deque.poe('p_cadeira_plastico', x + math.sin(math.radians(g)) * 1.15, z + math.cos(math.radians(g)) * 1.15, g + 180, livre='cadeira debaixo do guarda-sol da mesa')
    deque.poe('pesca_mesa_limpeza', 9.0, 5.6, 180)
    deque.poe('ic_tabuas_pilha', 8.6, 2.6, 90)
    deque.poe('tambores_tres', 7.3, -2.2, 0)
    deque.poe('pesca_caixa_isopor', 2.4, 5.8, 0)
    deque.saque(-4.9, 5.8, 'Outdoor')
    deque.saque(9.6, 0.6, 'Outdoor')
    for x in (14.4, 17.2):
        pier.poe('est_bomba_moderna', x, -1.15, 0)
        bomba(o, x, y + 0.95, -1.15, 0, 1.0, 1.9, 0.7)
    pier.saque(22.8, 1.0, 'Outdoor')
    dedo.poe('pesca_rede_dormir', -16.8, 3.7, 0)
    dedo.saque(-13, 2.0, 'Outdoor')
    dedo.poe('pesca_lanterna', -18.7, 4.3, 90)
    alto.poe('ic_luneta', -1.3, -1.6, -30)
    alto.poe('com_espreguicadeira', 1.0, -3.4, 0)
    alto.poe('com_espreguicadeira', 2.4, -3.4, 0)
    alto.caixa_saque('tesouro', 's', -0.9)
    alto.saque(3.6, -1.6, 'Outdoor')
    alto.luz(1.3, 2.0, -3.6, 'TorchGlow', 8, 1.5)
    varal_de_luz(o, [(-10.9, 4.0, 6.3), (-5.5, 4.0, 6.3), (0, 4.0, 6.3), (5.0, 4.0, 6.3)])
    varal_de_luz(o, [(13.6, 3.9, 1.5), (18.5, 3.9, 1.5), (25.7, 3.9, 1.5)], nome='festa2')

    def postes():
        b = bloco('postes')
        for x, z in ((-10.9, 6.3), (-5.5, 6.3), (0, 6.3), (5.0, 6.3), (13.6, 1.5), (18.5, 1.5), (25.7, 1.5)):
            b.k.tube((x, y - 0.05, z), (x, 4.08, z), 0.07, 0.055, 8, 'BarkDark', (True, True))
            b.solido(x - 0.07, y, z - 0.07, x + 0.07, 4.08, z + 0.07)
        for x in (13.8, 20.6, 24.6):
            for s in (-1, 1):
                with b.frame(x, y, s * 1.45):
                    b.k.rings([[(math.sin(math.tau * j / 10) * r, h, math.cos(math.tau * j / 10) * r) for j in range(10)] for r, h in ((0.16, 0), (0.1, 0.06), (0.09, 0.28), (0.15, 0.3), (0.15, 0.38), (0.05, 0.42))], 'SteelGrayDark', (True, True))
    o.depois.append(postes)
    for x, z, g in ((14.4, 4.3, 90), (22.0, 4.3, 90), (22.2, -4.3, 90)): o.ponto(None, 'veiculo', 'barco', x, 0, z, g)
    jardim(o, [(-6, -6.9, -2), (3, -6.9, 4), (12, -6.9, -6), (-14, -6.9, 7)], 'fundo', 1.1, 2)
    olhares(o, ('chegada', (24, 3, 26), (0, 2.5, -1), 24), ('do_mar', (-24, 1.2, 20), (-2, 2.5, -1), 24), ('bar', (-6.3, 2.6, 1.6), (-6.3, 2.0, -6), 20), ('loja', (1.3, 2.6, 1.6), (1.3, 1.8, -6), 20), ('mirante', (3.9, 6.3, -1.3), (-1.5, 5, -6), 18), ('pier', (10.2, 3.2, 3.4), (20, 1.4, 0), 20), ('embaixo', (4, -2.4, 14), (0, 0, 0), 24), ('papagaio', (-8.2, 2.3, 2.6), (-9.9, 2.0, 0.3), 24))
    o.termina()


if __name__ == '__main__': posto_flutuante()
