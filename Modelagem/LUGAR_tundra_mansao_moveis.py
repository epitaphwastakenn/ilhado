from LUGAR_tundra_mansao_kit import *
import OFICINA_acervo_tundra, OFICINA_acervo_cidade_navio, OFICINA_acervo_cidade_civico, OFICINA_acervo_cidade_loja, OFICINA_acervo_barcos, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_estrada, OFICINA_acervo_ilha_naval, OFICINA_acervo_ilha_aero, OFICINA_acervo_tundra_familia, OFICINA_acervo_tundra_villa


def lustres(s, nome, *pts, alcance=15, forca=1.9):
    for x, z in pts: s.teto(nome, x, z, cor='TorchGlow', alcance=alcance, forca=forca)


def arandelas(s, *lugares, y=1.8):
    for lado, u in lugares: s.encosta('casa_arandela', lado, u, y=y, cor='TorchGlow', alcance=8, forca=0.8)


def cortinas(s, lado, us, y=0.2, i=0):
    for u in us: s.encosta('casa_cortina', lado, u, y=y, semente=i, livre='pano aberto dos dois lados da janela')


def estantes(s, lado, *us):
    for k, u in enumerate(us): s.encosta('casa_estante', lado, u, semente=k % 3)


def cama(o, s, lado, u, nome='est_cama_motel', i=0):
    s.encosta(nome, lado, u, semente=i)
    for k in (-1.3, 1.3):
        m = s.encosta('criado_mudo', lado, u + k)
        if k > 0: o.sobre(m, 'vela_mesa', 0, 0)
        else: o.sobre(m, 'pilha_livros', 0, 0)


def mobilia(o, c):
    s = c.salas
    entrada(o, s)
    salao(o, s)
    servico(o, s)
    charutaria(o, s)
    livros(o, s)
    segundo(o, s)
    quartos(o, s)
    dono(o, s)
    altos(o, s)
    fora(o, c, s)


def entrada(o, s):
    q = s['hall']
    lustres(q, 'casa_lustre', (0, 9.4), alcance=24, forca=3.4)
    for z in (13.3, 7.3): q.poe('casa_passadeira', 0, z)
    for k in (-1, 1):
        q.poe('casa_urna', k * 5.0, 10.7, semente=1)
        q.poe('armadura_pe', k * 7.9, 15.8, 180)
        q.posto(k * 3.0, 13.4, 0, 'capanga', 14)
    cortinas(q, 'n', (-4.6, 4.6))
    cortinas(q, 'n', (-5.2, 0, 5.2), 4.65)
    for lado in 'ol':
        arandelas(q, (lado, 13.0), (lado, 15.2), y=2.75)
        arandelas(q, (lado, 5.0), y=6.0)
        q.encosta('quadro_grande', lado, 14.1, y=3.9, semente=0 if lado == 'o' else 1)
        q.encosta('quadro_grande', lado, 9.6, y=4.2, semente=1 if lado == 'o' else 0)
        q.encosta('quadro_dourado', lado, 11.9, y=4.0, semente=3 if lado == 'o' else 1)
    arandelas(q, ('n', -2.3), ('n', 2.3), y=2.75)
    q.encosta('relogio', 'l', 14.9)
    q.poe('cabide', -2.6, 15.9)
    q = s['hall_fundo']
    m = q.encosta('comoda', 's', 0)
    o.sobre(m, 'vela_mesa', -0.4, 0), o.sobre(m, 'vela_mesa', 0.4, 0)
    q.encosta('espelho', 's', 0, y=1.35)
    arandelas(q, ('s', -5.4), ('s', 5.4), ('s', -1.2), ('s', 1.2), y=2.75)
    lustres(q, 'casa_pendente', (-4.4, 0.4), (0, 0.4), (4.4, 0.4))
    q.posto(0, 1.0, 0, 'capanga_pesado', 16)


def salao(o, s):
    q = s['estar']
    q.poe('casa_tapete', 0, -11.9)
    for k in (-1, 1):
        q.poe('sofa_saguao', k * 2.7, -11.9, -90 * k, semente=0)
        q.poe('poltrona', k * 1.2, -9.0, 180)
    q.poe('mesa_centro', 0, -11.9)
    q.encosta('com_piano', 'o', -6.4)
    q.poe('casa_tapete', -4.6, -5.6, 90, semente=1)
    for k, yaw in ((-6.0, 140), (-3.6, -140)): q.poe('poltrona', k, -4.4, yaw)
    m = q.poe('mesa_pequena', -4.8, -5.4)
    o.sobre(m, 'umidor', 0, 0)
    q.encosta('mato_vitrola', 'o', -9.6)
    estantes(q, 'l', -8.9)
    q.encosta('com_garrafeira', 'l', -4.6)
    q.poe('com_balcao', 6.7, -4.6, -90)
    for z in (-4.0, -5.2): q.poe('banqueta_bar', 5.75, z, 90)
    q.encosta('quadro_dourado', 'o', -14.0, y=1.3, semente=2)
    q.encosta('quadro_dourado', 'o', -4.0, y=1.3, semente=1)
    q.canto('planta_vaso', 'so')
    q.canto('planta_vaso', 'sl')
    lustres(q, 'casa_pendente', (-4.6, -6.0), (4.4, -6.4), (0, -11.9), (-6.0, -13.0), (6.0, -13.0))
    q.poe('casa_passadeira', 0, -5.4)
    q.encosta('sofa_veludo', 'n', 0), q.encosta('quadro_grande', 'n', 0, y=1.45, semente=0)
    q.encosta('relogio_pe', 's', -2.5), q.encosta('busto_marmore', 's', 2.5)
    q.encosta('globo_bebidas', 'l', -6.7)
    q.canto('vaso_grande', 'no')
    m = q.poe('mesa_redonda', -6.0, -12.6)
    o.sobre(m, 'garrafas', 0.2, 0.15), o.sobre(m, 'moedas', -0.22, -0.16)
    for x, z, yaw in ((-6.0, -11.55, 180), (-6.0, -13.65, 0), (-7.05, -12.6, 90), (-4.95, -12.6, -90)): q.poe('cadeira_alta', x, z, yaw)
    q.encosta('quadro_grande', 'l', -15.0, y=1.45, semente=1)
    q.saque(-5.6, -8.0, 'Living'), q.saque(4.6, -9.0, 'Bar'), q.saque(7.6, -3.0, 'Bar')
    q.posto(-4.6, -7.4, 0, 'capanga', 14), q.posto(4.4, -7.6, 0, 'capanga_serrada', 14)

    q = s['jantar']
    for x in (-18.0, -14.0): q.poe('mesa_banquete', x, 7.3)
    for x in (-19.2, -17.7, -16.2, -14.7, -13.2):
        q.poe('cadeira_alta', x, 6.25, 0)
        q.poe('cadeira_alta', x, 8.35, 180)
    q.poe('cadeira_alta', -11.4, 7.3, -90)
    lustres(q, 'lustre_nobre', (-18, 7.3), (-14, 7.3))
    cortinas(q, 'n', (-19.6, -15.75, -11.9))
    for u in (-15.4, -12.2):
        m = q.encosta('comoda', 's', u)
        o.sobre(m, 'garrafas' if u > -14 else 'jarro', -0.3, 0), o.sobre(m, 'vela_mesa', 0.35, 0)
        q.encosta('quadro_dourado', 's', u, y=1.3, semente=2 if u > -14 else 0)
    arandelas(q, ('s', -13.8), ('l', 4.0), ('l', 9.4))
    q.encosta('relogio_pe', 'l', 5.4)
    q.encosta('com_garrafeira', 'l', 7.6)
    q.poe('casa_tapete', -18.0, 7.3, semente=0), q.poe('casa_tapete', -12.9, 7.3, semente=0)
    q.poe('biombo', -21.5, 3.9, 60), q.poe('busto_marmore', -21.9, 11.9, 135)
    q.encosta('comoda', 's', -10.9)
    o.sobre(o.itens[-1], 'jarro', -0.3, 0), o.sobre(o.itens[-2], 'garrafas', 0.25, 0)
    cortinas(q, 'o', (4.2, 10.6))
    q.saque(-19.6, 4.0, 'Kitchen'), q.saque(-10.2, 3.6, 'Living')
    q.posto(-10.4, 9.8, 180, 'capanga_serrada', 12)


def servico(o, s):
    q = s['cozinha']
    q.encosta('fogao_lenha', 's', -14.05)
    for u in (-15.3, -12.75): q.encosta('armario_cozinha_baixo', 's', u)
    for u in (-16.7, -14.9, -14.0): q.encosta('armario_cozinha_baixo', 'n', u)
    q.encosta('armario_cozinha_baixo', 'o', -3.3)
    m = q.poe('mesa_taverna', -18.2, -5.0)
    for z in (-5.95, -4.05): q.poe('banco', -18.2, z)
    o.sobre(m, 'jarro', 0, 0), o.sobre(m, 'vela_mesa', 0.5, 0)
    q.encosta('panelas_parede', 's', -14.05, y=2.2)
    q.encosta('pia_pedra', 'o', -5.6)
    q.encosta('armario_cozinha_baixo', 'o', -4.3)
    q.encosta('armario_cozinha_baixo', 'o', -6.9)
    for x in (-14.4, -12.6):
        m = q.poe('mesa_cozinha', x, -4.0)
        o.sobre(m, 'pao' if x < -13 else 'queijo', -0.3, 0)
    q.teto('carnes_teto', -18.6, -5.4)
    q.encosta('geladeira_cidade', 'l', -3.2)
    q.encosta('estante_potes', 'l', -4.6)
    q.canto('sacos_pilha', 'sl', 'l')
    q.canto('barril', 'no')
    for u in (-16.3, -14.5): q.encosta('prateleira_parede', 'n', u, y=1.5)
    q.encosta('armario_cozinha_baixo', 'n', -15.8)
    lustres(q, 'casa_plafon', (-19.4, -2.4), (-13.4, -4.0), (-12.6, 0.2))
    q.saque(-20.6, -7.2, 'Kitchen'), q.saque(-10.6, -2.0, 'Kitchen')
    q.posto(-16.8, -2.2, 90, 'capanga', 12)
    o.ponto(q, 'gancho', 'dom_cofre', -19.6, q.y, -2.6, 90)

    q = s['despensa']
    for u in (-15.6, -14.2, -12.8): q.encosta('estante_potes', 'o', u)
    q.encosta('barril', 'l', -10.4), q.encosta('caixa_champanhe', 'l', -11.4)
    q.encosta('sacos_pilha', 'l', -13.2)
    q.encosta('caixote', 'l', -14.6)
    lustres(q, 'casa_plafon', (-11.5, -12.0))
    q.caixa_saque('mercado', 's', -11.5)
    q.saque(-10.4, -15.6, 'Kitchen')

    q = s['esc_o0']
    q.encosta('banco', 'l', -13.6), q.encosta('pilha_lenha', 'l', -11.6)
    q.poe('cabide', -15.2, -15.6)
    q.saque(-16.4, -14.8, 'Outdoor')
    for i in range(3): lustres(s['esc_o%d' % i], 'casa_plafon', (-17.0, -12.4))
    s['esc_o1'].encosta('quadro_dourado', 'l', -12.4, y=1.3, semente=1)
    s['esc_o1'].encosta('comoda', 'l', -12.4)
    s['esc_o2'].encosta('arca', 'l', -12.4)
    for i in range(4): lustres(s['torre%d' % i], 'casa_plafon', (17.0, -12.4))
    s['torre0'].encosta('relogio', 'o', -13.4), s['torre0'].poe('armadura_pe', 15.2, -15.8, 45)
    s['torre1'].encosta('comoda', 'o', -13.0), s['torre1'].encosta('quadro_dourado', 'o', -13.0, y=1.3, semente=0)
    s['torre2'].encosta('armario_vestiario', 'o', -13.6), s['torre2'].encosta('armario_vestiario', 'o', -14.7)
    s['torre3'].poe('cabide', 15.2, -15.6), s['torre3'].encosta('caixote', 'o', -13.6)


def charutaria(o, s):
    q = s['charutos']
    q.poe('com_sinuca', 13.8, -4.0)
    lustres(q, 'casa_pendente', (13.8, -4.0), (19.4, -2.4))
    q.poe('casa_tapete', 18.9, -5.6, 90, semente=0)
    q.poe('poltrona', 18.9, -6.6, 75), q.poe('poltrona', 18.7, -4.2, 115)
    m = q.poe('mesa_pequena', 18.5, -5.4)
    o.sobre(m, 'umidor', 0, 0)
    q.encosta('sofa_saguao', 'n', 13.4, semente=0)
    q.encosta('mato_trofeu', 'n', 12.4, y=1.6), q.encosta('quadro_dourado', 'n', 14.6, y=1.3, semente=0)
    q.encosta('armario_armas', 's', 13.9)
    q.encosta('gramofone', 's', 18.4)
    q.encosta('quadro_dourado', 's', 18.6, y=1.3, semente=3)
    q.poe('globo_bebidas', 9.8, -2.9, 90)
    q.canto('planta_vaso', 'so')
    arandelas(q, ('n', 16.8), ('o', -4.0))
    q.saque(10.4, -6.4, 'Bar'), q.saque(20.6, -3.4, 'Living')
    q.posto(16.4, -2.2, -90, 'capanga', 14), q.posto(20.6, 0.4, -90, 'capanga', 12)
    q = s['armas']
    q.encosta('armario_armas', 'l', -15.6), q.encosta('nav_cofre_armas', 'l', -13.4), q.encosta('armario_armas', 'l', -11.2)
    m = q.poe('mesa_pequena', 11.3, -13.4)
    o.sobre(m, 'folhas_papel', 0, 0)
    q.encosta('mato_trofeu', 'o', -14.6, y=1.6)
    lustres(q, 'casa_plafon', (11.5, -12.0))
    q.caixa_saque('arsenal', 's', 11.5)
    q.saque(10.2, -15.4, 'Armory'), q.saque(10.4, -10.2, 'Armory')


def livros(o, s):
    q = s['biblioteca']
    lustres(q, 'casa_lustre', (16.2, 9.6), alcance=20, forca=3.0)
    q.poe('tapete_grande', 16.4, 10.0)
    q.poe('poltrona', 15.4, 10.2, 60), q.poe('poltrona', 17.6, 10.4, -70)
    m = q.poe('mesa_redonda', 16.4, 8.6)
    o.sobre(m, 'livro_aberto', 0, 0)
    q.poe('globo', 13.2, 9.0)
    q.poe('leitoril', 19.4, 11.7, 200)
    q.posto(18.6, 9.0, -90, 'capanga', 10)
    q = s['bib_canto']
    estantes(q, 'o', 3.4, 5.9, 8.4)
    lustres(q, 'casa_plafon', (10.7, 5.4), (10.7, 9.6))
    q.saque(10.9, 7.6, 'Office')
    q = s['bib_fundo']
    estantes(q, 's', 13.7, 16.2)
    lustres(q, 'casa_plafon', (17.4, 3.6))
    q = s['bib_leste']
    q.encosta('estante_livros', 'l', 5.6), q.encosta('estante_livros', 'l', 9.1)
    lustres(q, 'casa_plafon', (21.3, 9.0))
    q = s['mezanino']
    estantes(q, 's', 14.85, 19.15), q.encosta('estante_livros', 's', 21.2)
    q.encosta('estante_livros', 'o', 4.4, livre='forma a parede de estantes com a porta secreta ao lado')
    lustres(q, 'casa_plafon', (15.0, 3.9), (20.4, 3.9))
    q.saque(19.2, 4.2, 'Office')
    q = s['mezanino_l']
    q.encosta('estante_livros', 'l', 9.1)
    q.poe('poltrona', 21.4, 11.8, 180)
    lustres(q, 'casa_plafon', (21.3, 9.4))
    q = s['segredo']
    q.encosta('lanterna_parede', 'n', 10.8, y=1.9, livre='alta, acima da cabeca de quem passa')
    q.encosta('lanterna_parede', 'o', 3.0, y=1.9)
    q.saque(10.1, 2.6, 'Gold', 0.4)
    s['segredo_alto'].encosta('lanterna_parede', 'l', 9.2, y=1.7)


def segundo(o, s):
    q = s['galeria']
    q.encosta('casa_retrato', 's', 0, y=0.72)
    arandelas(q, ('s', -2.0), ('s', 2.0))
    lustres(q, 'casa_pendente', (-5.0, 0.4), (5.0, 0.4))
    q.posto(-1.6, 0.6, 0, 'capanga', 10), q.posto(3.4, 0.6, 0, 'capanga_atirador', 8)
    q = s['conselho']
    for z, coisas in ((-11.0, (('umidor', 0.55, 0.0), ('folhas_papel', -0.5, 0.2))), (-7.55, (('dinheiro_pilha', 0.5, 0.0), ('garrafas', -0.45, 0.1)))):
        m = q.poe('mesa_reuniao_civ', 0, z, 90)
        for coisa, x, w in coisas: o.sobre(m, coisa, x, w)
    q.encosta('comoda', 'n', 0), q.encosta('quadro_grande', 'n', 0, y=1.45, semente=1)
    for u in (-2.2, 2.2): q.encosta('busto_marmore', 'n', u)
    q.encosta('sofa_veludo', 'o', -12.5)
    q.encosta('relogio_pe', 's', -2.5), q.encosta('vaso_grande', 's', 2.5)
    q.canto('vaso_grande', 'nl')
    for z in (-12.1, -10.7, -9.3, -7.9, -6.5):
        q.poe('cadeira_alta', -1.25, z, 90), q.poe('cadeira_alta', 1.25, z, -90)
    q.poe('cadeira_alta', 0, -5.2, 180)
    q.poe('casa_tapete', 0, -9.3, 90, semente=0)
    q.poe('tapete_grande', -5.2, -14.2), q.poe('poltrona', -5.9, -13.7, 120), q.poe('poltrona', -4.4, -13.7, -120)
    q.encosta('casa_mapa_escuta', 'o', -9.0, y=0.9)
    q.encosta('mesa_cartas', 'o', -5.6)
    q.poe('globo', -7.4, -14.8)
    estantes(q, 'l', -9.4)
    q.encosta('quadro_dourado', 'l', -12.6, y=1.3, semente=0)
    q.encosta('comoda', 'l', -12.6)
    q.canto('planta_vaso', 'sl')
    lustres(q, 'lustre_nobre', (0, -7.6), (0, -11.0)), lustres(q, 'casa_pendente', (-5.6, -4.8), (5.6, -4.8), (-5.6, -12.8), (5.6, -12.8))
    arandelas(q, ('o', -12.0), ('l', -6.9))
    cortinas(q, 's', (-5.2, 5.2), 0.08)
    q.caixa_saque('nobre', 'l', -14.4)
    q.saque(-6.4, -12.0, 'Office'), q.saque(5.6, -9.0, 'Office')
    q.posto(-4.8, -7.0, 0, 'capanga', 12), q.posto(4.8, -10.6, 0, 'capanga_serrada', 12)
    o.ponto(q, 'gancho', 'sala_proibida', 0, q.y, -9.3, 0, 8.6, 7.2)
    q = s['nonna']
    q.encosta('casa_ternos', 's', -14.05)
    q.poe('caixote', -10.0, -7.2, 10)
    m = q.poe('mesa_taverna', -17.4, -3.0)
    o.sobre(m, 'folhas_papel', -0.5, 0), o.sobre(m, 'vela_mesa', 0.6, 0)
    q.poe('tapete_grande', -17.4, -3.0)
    q.encosta('com_costura', 'o', -3.4)
    q.poe('tear', -20.6, -6.6, 0)
    q.encosta('com_tecidos', 'l', -5.0)
    q.encosta('comoda', 'n', -15.7), q.encosta('quadro_dourado', 'n', -15.7, y=1.3, semente=2)
    q.poe('poltrona', -21.2, 0.8, 135)
    lustres(q, 'casa_plafon', (-19.4, -3.0), (-12.6, -3.0))
    q.caixa_saque('familia', 'l', -3.0)
    for x, z in ((-15.4, -5.6), (-19.6, -4.6), (-10.6, -6.4)): q.saque(x, z, 'Clothing')
    q.posto(-15.4, -1.0, 90, 'capanga', 12)
    q = s['saleta']
    m = q.poe('mesa_redonda', 13.4, -3.6)
    o.sobre(m, 'moedas', 0.22, 0.2), o.sobre(m, 'garrafas', -0.24, -0.18)
    for x, z, yaw in ((13.4, -2.55, 180), (13.4, -4.65, 0), (12.35, -3.6, 90), (14.45, -3.6, -90)): q.poe('cadeira_alta', x, z, yaw)
    lustres(q, 'casa_pendente', (13.4, -3.6), (19.4, -3.2))
    q.poe('tapete_grande', 19.6, -3.4, 90)
    q.poe('sofa_saguao', 18.0, -3.4, 90, semente=0), q.poe('poltrona', 20.8, -4.3, -80), q.poe('poltrona', 20.8, -2.5, -100)
    q.encosta('sofa_saguao', 'n', 13.0, semente=0)
    q.encosta('quadro_grande', 'n', 13.0, y=1.3, semente=0)
    q.encosta('comoda', 'l', -3.4)
    q.encosta('estante_livros', 's', 14.0)
    q.saque(21.4, -7.2, 'Living'), q.saque(10.4, -2.6, 'Bar')
    q.posto(16.6, -4.8, 0, 'capanga', 14)


def quartos(o, s):
    q = s['hospede_a']
    cama(o, q, 'l', 7.2)
    q.encosta('armario', 'o', 5.0), q.encosta('comoda', 'o', 8.6), q.encosta('com_espelho', 'o', 8.6, y=1.15)
    q.poe('tapete_grande', -12.4, 7.2, 90)
    q.poe('com_mala_aberta', -14.6, 11.0, 90)
    q.poe('poltrona', -9.9, 11.4, -140)
    lustres(q, 'casa_plafon', (-12.4, 7.2))
    q.saque(-13.9, 6.6, 'Bedroom'), q.saque(-10.4, 4.0, 'Clothing')
    q = s['hospede_b']
    cama(o, q, 'l', 7.2, i=1)
    q.encosta('armario', 'o', 7.5), q.encosta('escrivaninha', 'l', 4.4)
    q.poe('cadeira', -17.3, 4.4, 90)
    q.poe('tapete_grande', -19.4, 7.2, 90)
    lustres(q, 'casa_plafon', (-19.2, 7.2))
    q.saque(-20.8, 10.6, 'Bedroom'), q.saque(-17.6, 11.4, 'Office')
    q = s['hospede_c']
    cama(o, q, 'l', -13.2)
    q.encosta('armario', 'o', -11.4), q.encosta('comoda', 'o', -13.4), q.encosta('com_espelho', 'o', -13.4, y=1.15)
    q.poe('tapete_grande', 11.2, -13.2, 90)
    lustres(q, 'casa_plafon', (11.5, -12.0))
    q.saque(10.2, -15.6, 'Bedroom')
    for n, i in (('banheiro', 0), ('banho_dom', 1)):
        q = s[n]
        q.encosta('com_banheira', 's', -11.5, semente=i)
        q.encosta('com_vaso', 'o', -11.6, semente=i)
        q.encosta('com_pia', 'l', -13.4 if i else -11.6, semente=0), q.encosta('com_espelho', 'l', -13.4 if i else -11.6, y=1.2)
        q.encosta('biombo', 'o', -14.2)
        lustres(q, 'casa_plafon', (-11.5, -12.4))
        q.saque(-10.2, -15.0, 'Bathroom'), q.saque(-12.9, -10.0, 'Pharmacy' if i else 'Bathroom')


def dono(o, s):
    q = s['escritorio']
    q.poe('casa_tapete', 0, 11.2, semente=0)
    o.ponto(q, 'gancho', 'dom', 0, q.y, 13.3, 180)
    o.ponto(q, 'gancho', 'sala_proibida', 0, q.y, 10.75, 0, 8.6, 5.75)
    estantes(q, 'o', 7.1)
    q.encosta('cofre_grande', 'o', 9.3)
    q.encosta('casa_mapa_escuta', 'o', 13.2, y=0.95)
    q.encosta('mesa_cartas', 'o', 13.2, livre='mesa baixa embaixo do mapa')
    estantes(q, 'l', 7.1, 9.6)
    q.encosta('casa_estante', 'l', 14.0)
    q.poe('globo', 7.5, 15.4), q.poe('aero_cinzeiro', -6.0, 6.0)
    q.encosta('sofa_saguao', 's', -4.6, semente=0), q.encosta('sofa_saguao', 's', 4.6, semente=0)
    q.encosta('quadro_grande', 's', -4.6, y=1.3, semente=0), q.encosta('quadro_grande', 's', 4.6, y=1.3, semente=1)
    cortinas(q, 'n', (0,), 0.3)
    lustres(q, 'lustre_nobre', (0, 9.6), alcance=17, forca=2.4)
    lustres(q, 'casa_pendente', (-5.8, 9.6), (5.8, 9.6))
    q.encosta('busto_marmore', 's', -7.9), q.encosta('gramofone', 's', 7.9)
    arandelas(q, ('n', -7.5), ('n', 7.5), ('s', -2.2), ('s', 2.2))
    q.caixa_saque('familia', 'o', 15.4)
    q.saque(5.6, 9.0, 'Office'), q.saque(-5.6, 9.0, 'Gold')
    q = s['antessala']
    m = q.poe('escrivaninha', -4.9, 1.2, 0)
    q.poe('cadeira_alta', -4.9, 2.2, 180)
    o.sobre(m, 'folhas_papel', 0.16, 0.145)
    q.encosta('sofa_saguao', 'n', 4.4, semente=0), q.encosta('sofa_saguao', 's', 4.4, semente=0)
    q.encosta('quadro_grande', 's', 4.4, y=1.3, semente=0), q.encosta('quadro_dourado', 'n', 4.4, y=1.3, semente=3)
    estantes(q, 's', -5.2)
    q.poe('casa_passadeira', 0, 1.4)
    lustres(q, 'casa_pendente', (-3.6, 1.4), (3.6, 1.4))
    q.saque(-6.6, 3.4, 'Office')
    q.posto(-2.0, 2.2, 0, 'capanga_pesado', 12), q.posto(2.2, 1.0, 0, 'capanga', 12)
    q = s['suite']
    cama(o, q, 'o', -6.4)
    q.poe('casa_tapete', -4.6, -6.4, 90, semente=0)
    q.encosta('arca', 'n', -5.4), q.encosta('quadro_dourado', 'n', -5.4, y=1.3, semente=0)
    q.poe('poltrona', -1.5, -13.0, 160), q.poe('poltrona', 1.5, -13.0, -160)
    q.encosta('com_penteadeira', 'l', -7.6)
    q.encosta('gramofone', 'n', 7.0), q.encosta('casa_estante', 'n', 4.2)
    q.poe('sofa_saguao', 0, -10.6, 180, semente=0), q.poe('tapete_grande', 0, -12.6)
    q.poe('biombo', 6.2, -9.6, -60)
    q.poe('casa_passadeira', 0, -5.3)
    m = q.poe('mesa_redonda', 4.0, -6.3)
    o.sobre(m, 'jarro', 0.0, 0.0)
    q.poe('cadeira_alta', 4.0, -5.25, 180), q.poe('cadeira_alta', 2.95, -6.3, 90)
    q.encosta('relogio_pe', 's', -2.5), q.encosta('vaso_grande', 's', 2.5)
    q.encosta('busto_marmore', 'n', -1.9), q.encosta('poltrona_capitone', 'o', -9.3, semente=1)
    q.encosta('comoda', 'l', -4.6), q.encosta('quadro_dourado', 'l', -4.6, y=1.3, semente=1)
    cortinas(q, 's', (-5.2, 5.2), -0.28)
    lustres(q, 'casa_pendente', (-4.6, -6.4), (4.6, -6.4), (-4.0, -12.4), (4.0, -12.4))
    arandelas(q, ('o', -9.2), ('l', -9.4))
    q.caixa_saque('nobre', 'l', -14.4)
    q.saque(4.6, -10.0, 'Bedroom'), q.saque(-6.4, -10.0, 'Clothing')
    q = s['closet']
    for u in (-15.1, -12.6, -10.1): q.encosta('casa_ternos', 'l', u)
    q.encosta('casa_ternos', 'o', -14.8)
    q.poe('banqueta', 11.4, -13.2)
    lustres(q, 'casa_plafon', (11.4, -12.4))
    q.caixa_saque('familia', 's', 11.5)
    for z in (-14.2, -11.8, -10.0): q.saque(11.3 if z > -14 else 12.3, z, 'Clothing')


def altos(o, s):
    q = s['sotao']
    for x, z in ((-16, -4), (-16, 2.6), (-16, 9)): q.viga_lustre('lanterna_teto', x, z, 2.9, cor='TorchGlow', alcance=11, forca=1.2)
    q.poe('arca', -20.6, 0.2, 90), q.poe('arca', -20.6, 5.6, 80), q.poe('malas', -19.4, 7.6, 30)
    q.poe('caixote', -12.4, 9.8, 10), q.poe('caixote', -13.4, 10.6, 35), q.poe('caixote', -12.2, 10.9, 0)
    q.poe('cadeira_alta', -18.2, 10.6, 160)
    q.poe('armario', -11.0, -5.2, -90), q.poe('biombo', -12.6, -3.0, 20)
    q.poe('com_carrinho_mala', -13.0, 5.0, 60), q.poe('sacos_pilha', -11.0, 6.2, 90)
    q.poe('barril', -20.8, -5.6), q.poe('barril', -20.0, -6.2)
    q.caixa_saque('vila', 'n', -16.0), q.caixa_saque('roupas', 's', -13.0)
    for x, z, t in ((-18.6, 2.2, 'General'), (-14.4, 7.6, 'General'), (-18.4, -3.6, 'Clothing')): q.saque(x, z, t)
    q = s['dormitorio']
    for u in (20.8, 19.4, 13.4, 12.0): q.encosta('beliche', 's', u)
    q.viga_lustre('lanterna_teto', 15.8, -3.4, 2.9, cor='TorchGlow', alcance=11, forca=1.2)
    q.saque(14.6, -5.6, 'Bedroom'), q.saque(20.2, -3.4, 'Military')
    q.posto(17.4, -2.4, 0, 'capanga', 12)
    q = s['dormitorio_n']
    for u in (4.2, 5.2, 6.2): q.encosta('armario_vestiario', 'o', u)
    m = q.poe('mesa_taverna', 17.4, 5.6, 0)
    q.poe('banco', 17.4, 4.7, 0), q.poe('banco', 17.4, 6.5, 0)
    o.sobre(m, 'moedas', -0.4, 0), o.sobre(m, 'garrafas', 0.4, 0.1), o.sobre(m, 'lampiao', 0, 0)
    q.encosta('cama_solteiro', 'n', 16.3), q.encosta('cama_solteiro', 'n', 21.6)
    q.viga_lustre('lanterna_teto', 17.4, 5.6, 2.9, cor='TorchGlow', alcance=11, forca=1.2)
    q.caixa_saque('militar', 'o', 9.4)
    q.saque(20.4, 8.2, 'Military'), q.saque(14.6, 9.6, 'Clothing')
    q.posto(15.0, 7.6, 180, 'capanga', 10)
    q = s['radio']
    q.encosta('casa_aurora', 'o', -13.2)
    q.poe('cadeira_escritorio', 16.0, -13.2, -90)
    m = q.encosta('mesa_escritorio', 'n', 16.6)
    o.sobre(m, 'radio_mesa', 0, 0)
    q.encosta('rack_servidor', 'o', -15.6)
    q.encosta('quadro_avisos', 'o', -10.4, y=1.1)
    lustres(q, 'casa_plafon', (16.8, -11.0), forca=1.0)
    q.caixa_saque('arsenal', 'n', 19.2)
    q.saque(17.6, -15.6, 'Office')
    q.posto(17.6, -10.4, 180, 'capanga', 6)


def fora(o, c, s):
    for x, z, yaw in ((-23.75, -12.0, -90), (-11.6, -17.45, 180), (12.0, -17.45, 180)): o.poe('tu_lenha', x, z, yaw)
    o.poe('tu_barril', 15.0, -17.6, 0)
    for k in 'ol': s['varanda_' + k].poe('caixote', -24.2 if k == 'o' else 24.2, 9.5, 0)
    q = s['portico']
    for k in (-1, 1):
        q.poe('casa_urna', k * 2.9, 17.9)
    fachada = lambda x, y, z, yaw: o.item(None, 'casa_arandela', x, y, z, yaw, corpo=c, livre='presa na fachada ao lado da porta', cor='TorchGlow', alcance=10, forca=1.3)
    for k in (-1, 1):
        fachada(k * 2.2, 3.1, 17.02, 0)
        fachada(k * 6.9, 3.1, -17.02, 180)
        fachada(k * 7.6, 12.0, 17.02, 0)
        s['terraco'].poe('casa_urna', k * 7.6, -18.0)
    for x, y, z in ((-14.5, 4.2, 18.6), (14.5, 4.2, 18.6), (0.0, 13.6, 20.2)): o.ponto(None, 'luz', 'TorchGlow', x, y, z, 0, 14, 3.0, 1.5)
    s['sacada'].posto(-3.0, 19.2, 0, 'capanga_atirador', 6)
    o.ponto(s['sacada'], 'gancho', 'dom_sacada', 0, s['sacada'].y, 19.2, 0)
    s['telhado'].posto(0, 2.0, 0, 'capanga_atirador', 8)
    s['telhado'].posto(-6.0, -14.6, 180, 'capanga_atirador', 8)
    s['telhado_o'].poe('caixote', -12.9, -12.0)
    s['telhado_o'].saque(-11.6, -14.4, 'Military')

    def antena():
        b = bloco('villa_antena')
        with c.quadro():
            k = b.k
            x, z, y0, y1 = 12.4, -15.4, 14.1, 27.4
            k.tijolo(x - 0.5, y0, z - 0.5, x + 0.5, y0 + 0.3, z + 0.5, 'ConcreteDark', sem='b')
            pes = [(x + math.cos(math.tau * i / 3) * 0.26, z + math.sin(math.tau * i / 3) * 0.26) for i in range(3)]
            n = 12
            for px, pz in pes: k.tube((px, y0 + 0.28, pz), (px, y1, pz), 0.032, None, 6, 'EyeWhite')
            for i in range(n):
                ya, yb = y0 + 0.4 + (y1 - y0 - 0.5) * i / n, y0 + 0.4 + (y1 - y0 - 0.5) * (i + 1) / n
                for (ax, az), (bx, bz) in zip(pes, pes[1:] + pes[:1]):
                    k.tube((ax, ya, az), (bx, yb, bz), 0.016, None, 4, 'JumpOrange')
                    k.tube((ax, yb, az), (bx, yb, bz), 0.016, None, 4, 'JumpOrange')
            for y, giro in ((y1 - 0.4, 20), (y1 - 2.2, 110)):
                with b.frame(x, y, z, giro):
                    k.tube((0, 0, -1.3), (0, 0, 1.5), 0.026, None, 6, 'SteelGrayLight')
                    for i in range(7): k.tube((-0.75 + i * 0.07, 0, -1.2 + i * 0.42), (0.75 - i * 0.07, 0, -1.2 + i * 0.42), 0.014, None, 5, 'SteelGrayLight')
            b.solido(x - 0.3, y0, z - 0.3, x + 0.3, y0 + 4, z + 0.3)
            luz(b, x, y1 + 0.1, z, 'HotSpark', 6, 1.4)
            b.g.blob((x, y1 + 0.06, z), 0.1, 'HotSpark', 1)
            k.tijolo(x - 0.3, y1 - 0.03, z - 0.3, x + 0.3, y1, z + 0.3, 'SteelGrayDark')
    o.depois.append(antena)
