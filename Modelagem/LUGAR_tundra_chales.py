from LUGAR_ilha_mato_kit import *
from OFICINA_acervo_tundra import *
from OFICINA_acervo_forma_casa import suaveFina
import OFICINA_acervo_tundra_chales, OFICINA_acervo_cidade_bordo, OFICINA_acervo_cidade_navio, OFICINA_acervo_ilha_campo, OFICINA_acervo_ilha_luzia

estilos['tc_tora'] = dict(estilos['tora'], tora=0.46)
estilos['tc_nogueira'] = dict(estilos['nogueira'], folga_vao=0.1)
estilos['tc_escuro'] = dict(estilos['m_vinho'], base='TimberRedDark', tons=('TimberRedDark',), moldura='WoodDark')
estilos['tc_vagao'] = dict(estilos['m_ripa_branca'], moldura='WoodDark', vao='WoodDark')
estilos['tc_dentro'] = dict(estilos['m_ripa_branca'], meia=(1.0, 'm_ripa_verde'))
estilos['tc_rico'] = dict(estilos['m_tabua'], base='WoodDark', tons=('WoodDark', 'RoofShingleDark'), moldura='LogLight')


def ligada(q, v):
    a = math.radians(q.yaw)
    return q.x + v * math.sin(a), q.z + v * math.cos(a)


def cano_fogo(o, sala, q, topo, gola=None):
    x, z = ligada(q, -0.17)
    y0 = sala.y + 0.98

    def faz(b):
        b.k.tube((x, y0, z), (x, topo, z), 0.085, None, 10, 'CharStrap', solid=True)
        for y in range(int(y0) + 1, int(topo), 1): b.d.torneia([(0.086, y), (0.1, y + 0.015), (0.1, y + 0.045), (0.086, y + 0.06)], 'SteelGrayDark', 10, (x, 0, z), tampas=(False, False))
        if gola: b.k.torneia([(0.3, gola - 0.35), (0.12, gola + 0.12), (0.09, gola + 0.14)], 'SteelGrayDark', 12, (x, 0, z))
        b.k.torneia([(0.09, topo - 0.02), (0.2, topo + 0.06), (0.03, topo + 0.24)], 'SteelGrayDark', 12, (x, 0, z))
    depois(sala.c, faz)
    o.ponto(sala, 'fumaca', '', x, topo + 0.35, z, 0, 0.35, 7)


def trilha(o, pts, w=1.6, solta=(1,), margem=True, piso='laje_rasa', **op):
    caminho(o, pts, w, piso, solta=solta, **op)
    if margem: o.depois.append(lambda: beira_neve(bloco('verde_beira'), pts, w / 2 + 0.12, 0.7, 0.34, semente=round(pts[0][0] * 7) + 3, vaos=[(x, z, w * 0.9) for x, z in pts[1:]], passo=0.8))


def montes(o, *lugares):
    def faz():
        for i, (x, z, r, h, *e) in enumerate(lugares): monte_neve(bloco('verde_monte_%d' % round(x / 14)), x, 0, z, r, h, i + round(x * 3), *(e or (1.0,)), n=12)
    o.depois.append(faz)


def pinheiros(o, *lugares):
    for x, z, s in lugares: o.poe('tc_pinheiro', x, z, round(x * 37 + z * 11) % 360, semente=s)


def fecha_lugar(o, portao_, chegada, alvo=(0, 2.4, 0), grossura=0.32, degelo=0.0, gelo=0.45, **op):
    neva(o, grossura, gelo, degelo, **op)
    sitio(o, 'nivelado')
    portao(o, *portao_, 0, 4)
    o.vistas += [('chegada', chegada, alvo), ('longe', (-24, 4, 38), alvo), ('costas', (13, 6, -17), alvo)]
    o.termina()


def pano_de_chao(b, pts, larg, tons, passo=0.5, esp=0.014):
    linha = []
    for a, c in zip(pts, pts[1:]):
        a, c = Vector(a), Vector(c)
        n = max(1, round((c - a).length / passo))
        linha += [a.lerp(c, i / n) for i in range(n)]
    linha.append(Vector(pts[-1]))
    aneis_ = []
    for i, q in enumerate(linha):
        d = (linha[min(len(linha) - 1, i + 1)] - linha[max(0, i - 1)]).normalized()
        s = Vector((d.z, 0, -d.x)) if abs(d.y) < 0.8 else Vector((1, 0, 0))
        s = s.normalized() * larg / 2
        c = d.cross(s).normalized() * esp
        if c.y < 0: c = -c
        aneis_.append([q - s, q - s + c, q + s + c, q + s])
    b.d.rings(aneis_, lambda a, i: tons[a % len(tons)], (True, True), False)


@predio
def chale_a():
    o = Obra('chale_a', 'TUNDRA/')
    c = o.corpo('aurora', 0, -1.6, fora='tabua_escura', te=0.3, moderno=True, cor_soco='CastleStoneDark')
    y, d, H = 0.45, 3.3, 6.2
    sala = c.sala('sala', -3.6, 3.6, -0.2, 5.4, y, 2.85, piso='taco', parede='m_tabua', cobre=0)
    escuro = c.sala('revelacao', -3.6, -1.0, -4.4, -0.5, y, 2.6, piso='tabua', parede='tc_escuro', teto='WoodDark', cobre=0.25)
    copa = c.sala('copa', -0.7, 3.6, -4.4, -0.5, y, 2.6, piso='tabua', parede='m_tabua', teto='PlankLight', cobre=0.25)
    jirau = c.sala('jirau', -2.0, 2.0, -4.4, -0.2, d, ceu=True, piso='taco', laje=0.2)
    deque = c.sala('deque', -3.4, 3.4, 5.7, 7.3, y, ceu=True, piso='tabua', laje=0.3, fundo=1.0)
    c.telhado(-3.6, 3.6, -4.4, 5.4, d, H, 'z', 'm_cavaco', 1.85, furos=((-1, 0.0, 3.4, 0.3, 2.7, 'janela'), (1, 0.0, 1.6, 0.9, 2.3, 'janela')))
    c.porta('sala', 'deque', 'n', -2.45, 1.3, 2.5)
    c.janela('sala', 'n', 0.95, 4.0, 2.3, 0.3)
    c.porta('revelacao', 'sala', 'n', -2.1, 1.2, 2.4)
    c.porta('copa', 'sala', 'n', 0.15, 1.2, 2.4)
    c.janela('copa', 's', 2.0, 1.6, 1.2, 1.15)
    c.escada('sala', 'jirau', 1.7, 3.85, 's', 1.4, material='madeira', guarda='madeira')
    c.escada('fora', 'deque', -2.4, 7.9, 's', 1.8, material='madeira', guarda=None)
    pinta_portas(c, 'JumpOrange', 'WoodDark')
    c.guardas.append(('madeira', [[(0.9, d, -0.3), (-1.9, d, -0.3), (-1.9, d, -4.3)]]))
    c.guardas.append(('madeira', [[(-1.2, y, 7.2), (3.3, y, 7.2), (3.3, y, 5.8)]]))

    def frente(b):
        for z0, z1 in ((5.42, 5.6), (-4.6, -4.42)):
            for s in (-1, 1): placa(b, [(s * 3.9, -0.3), (s * 5.5, -0.3), (s * 5.5, 0.42), (s * 3.96, 2.95)], z0, z1, 'PlankDark')
        topo = d + H
        for z in (7.22, -6.22):
            for s in (-1, 1): b.k.path([(s * 5.66, 0.22, z), (s * 0.03, topo - 0.32, z)], 0.12, 4, 'LogLight', (True, True), False)
        for z in (6.4,):
            for h in (5.9, 7.4):
                m = 3.9 * (1 - (h - d) / H) - 0.05
                b.k.path([(-m, h, z), (m, h, z)], 0.09, 4, 'LogLight', (True, True), False)
        with bloco('aurora_noite').frame(0, 0, -1.6, 0) as bn: bn.gn.pol([(-1.6, d + 0.35, 5.52), (1.6, d + 0.35, 5.52), (1.6, d + 2.6, 5.52), (-1.6, d + 2.6, 5.52)][::1], 'TorchGlow')
    depois(c, frente)
    f = sala.encosta('lareira_ferro', 'o', 1.2)
    cano_fogo(o, sala, f, 7.6, 3.9)
    sala.poe('com_tapete_grande', -0.9, 2.3, 90, semente=2)
    sala.poe('sofa_sala', -0.95, 1.55, 0, semente=2)
    sala.poe('mesa_centro', -0.95, 2.65, 0)
    sala.poe('tc_camera', -0.35, 4.55, 8, semente=0, livre='a câmera olha o céu pela vidraça')
    sala.poe('poltrona_sala', -2.1, 3.3, 150, semente=1)
    sala.encosta('tc_botas', 'o', 2.3, semente=0)
    sala.encosta('tc_gorro_parede', 'o', 2.5, y=0.85, semente=2)
    sala.encosta('tc_quadro_aurora', 'l', 1.0, y=1.0, semente=0)
    sala.encosta('tc_quadro_aurora', 'l', 3.4, y=1.0, semente=1)
    sala.viga_lustre('lanterna_teto', -0.4, 2.4, y=3.1)
    sala.luz(-0.5, 2.6, 2.4, 'TorchGlow', 10, 1.7)
    escuro.encosta('tc_revelacao', 's', -2.45)
    escuro.encosta('tc_varal_fotos', 'o', -2.5, y=1.45)
    escuro.encosta('tc_quadro_aurora', 'l', -2.6, y=1.05, semente=2)
    copa.encosta('pia_cozinha', 's', 2.05, semente=1)
    copa.encosta('fogao_gas', 's', 1.1, semente=1)
    copa.canto('geladeira_cidade', 'sl', 's', semente=2)
    m = copa.encosta('mesa_jantar', 'l', -1.6, semente=0)
    posta(o, m, (('caneca', 0.2, 0.1), ('jarro', -0.35, 0)))
    copa.poe('com_cadeira', 2.4, -1.6, 90, semente=1)
    copa.luz(1.4, 2.2, -2.4, 'TorchGlow', 7, 1.4)
    copa.teto('com_pendente', 1.4, -2.4)
    jirau.encosta('cama_casal', 's', 0.2)
    jirau.canto('com_criado', 'so', 's', semente=1)
    jirau.poe('com_tapete', 0.0, -1.25, 0, semente=1)
    jirau.luz(0.0, 2.2, -2.4, 'TorchGlow', 7, 1.2)
    deque.poe('com_cadeira', 1.2, 6.5, 0, semente=1)
    deque.poe('tc_camera', 2.5, 6.6, -14, semente=1)
    lampiao_fora(o, -1.45, 4.12, 0, 2.5)
    escuro.saque(-1.5, -1.4, 'Office')
    sala.saque(0.5, 3.4, 'Living')
    copa.saque(1.4, -2.9, 'Kitchen')
    jirau.saque(-1.4, -2.4, 'Bedroom')
    copa.caixa_saque('maleta', 'o', -2.9)
    o.poe('tc_lenha', 7.9, -3.4, -90, semente=0)
    pinheiros(o, (-9.6, -4.4, 0), (9.6, -8.6, 2), (-7.6, -9.6, 1), (10.2, 4.6, 1))
    trilha(o, [(-2.4, 12.0), (-2.4, 9.4), (-2.4, 6.2)])
    montes(o, (-6.9, 1.6, 0.8, 0.5, 2.2, 90), (6.9, 0.6, 0.8, 0.5, 2.4, 90), (-6.8, -4.0, 0.7, 0.4, 1.6, 90), (3.4, 8.8, 0.9, 0.4, 1.8))
    placas_no_poste(o, 0.4, 11.0, -8, (('ÍRIS, FOTÓGRAFA', 'JumpOrange', 'EyeWhite', 0), ('SILÊNCIO: O CÉU POSA', 'PlankLight', 'WoodDark', 5)))
    poste(o, -4.6, 10.6, 0, False)
    achado(o, 'Outdoor', 4.6, 7.8)
    o.vistas += [('vidraca', (6.5, 1.7, 9.5), (0, 3.6, 3)), ('jirau', (0.9, d + 1.6, -2.0), (-1.0, 2.2, 4))]
    fecha_lugar(o, (-2.4, 12.0), (7.5, 1.8, 15.5), (0, 4.0, -1), menos=((-2.4, 7.4, 1.45),))


@predio
def chale_b():
    o = Obra('chale_b', 'TUNDRA/')
    c = o.corpo('tora', -1.8, -0.6, fora='tc_tora', te=0.4, moderno=True, cor_soco='CastleStoneDark')
    y = 0.4
    sala = c.sala('sala', -3.6, 3.6, -2.2, 3.4, y, 3.4, piso='tabua', parede='m_tora', cobre=0)
    quarto = c.sala('quarto', -2.6, 2.6, -6.0, -2.6, y, 2.6, piso='tabua', parede='m_tora', cobre=0)
    vest = c.sala('vestibulo', -1.3, 1.3, 3.8, 6.0, y, 2.6, piso='tabua', parede='m_tora', cobre=0)
    galpao = c.sala('galpao', 4.0, 8.4, -2.8, 3.4, 0.12, ceu=True, piso='terra', fundo=0.6)
    for q in ((-3.6, 3.6, -2.2, 3.4), (-2.6, 2.6, -6.0, -2.6), (-1.3, 1.3, 3.8, 6.0)): c.soco(*q, -1.4, 0.38, 0.1)
    c.telhado(-3.6, 3.6, -2.2, 3.4, y + 3.48, 3.3, 'z', 'm_cavaco', 0.7, tesouras=2.8)
    c.telhado(-2.6, 2.6, -6.0, -2.6, y + 2.68, 2.3, 'z', 'm_cavaco', 0.55, abas=(True, False), tesouras=1.7)
    c.telhado(-1.3, 1.3, 3.8, 6.0, y + 2.68, 1.4, 'z', 'm_cavaco', 0.45, abas=(False, True))
    def coroa(b):
        for x0, x1, z0, z1, h, lados in ((-3.6, 3.6, -2.2, 3.4, y + 3.4, 'nslo'), (-2.6, 2.6, -6.0, -2.6, y + 2.6, 'slo'), (-1.3, 1.3, 3.8, 6.0, y + 2.6, 'nlo')):
            for lado, (p0, q0, p1, q1) in dict(n=(x0 - 0.4, z1 + 0.01, x1 + 0.4, z1 + 0.39), s=(x0 - 0.4, z0 - 0.39, x1 + 0.4, z0 - 0.01), l=(x1 + 0.01, z0, x1 + 0.37, z1), o=(x0 - 0.37, z0, x0 - 0.01, z1)).items():
                if lado in lados: b.k.tijolo(p0, h - 0.06, q0, p1, h + (0.11 if lado in 'ns' else 0.08), q1, 'WoodDark')
    depois(c, coroa)
    telheiro(c, 4.0, 8.4, -2.8, 3.4, 'l', 3.1, 2.72, (-2.6, 0.3, 3.2), 0.12, 'm_cavaco', 0.4, 'BarkDark', 0.12)
    c.porta('vestibulo', 'fora', 'n', 0.0, 1.3, 2.4)
    c.porta('sala', 'vestibulo', 'n', 0.0, 1.3, 2.4)
    c.porta('sala', 'quarto', 's', 1.1, 1.3, 2.4)
    c.porta('sala', 'galpao', 'l', 2.2, 1.3, 2.4)
    c.janela('sala', 'n', -2.5, 1.5, 1.4)
    c.janela('sala', 'n', 2.5, 1.5, 1.4)
    c.janela('sala', 'l', -0.6, 1.5, 1.3)
    c.janela('sala', 'o', -1.0, 1.4, 1.3)
    c.janela('quarto', 's', 0.0, 1.25, 1.3)
    c.janela('quarto', 'o', -4.2, 1.3, 1.2)
    c.janela('vestibulo', 'l', 4.9, 0.8, 1.1, 1.1)
    pinta_portas(c, 'TimberRed', 'PlankDark')
    sala.lareira('o', 1.4, ate=8.0)
    sala.poe('tapete_grande', -1.7, 1.4, 90)
    sala.poe('poltrona', -1.5, 2.4, 230)
    sala.poe('banqueta', -1.5, 0.4)
    m = sala.poe('mesa_taverna', 1.6, 0.4, 90)
    posta(o, m, (('caneca', 0.5, 0.1), ('pao', 0.0, 0.05), ('lampiao', -0.5, 0)))
    sala.poe('banco', 0.75, 0.4, 90)
    sala.encosta('fogao_lenha', 's', -2.4)
    sala.encosta('pia_pedra', 's', -0.7)
    sala.encosta('panelas_parede', 's', -0.7, y=1.5)
    sala.encosta('pilha_lenha', 's', 2.7)
    sala.viga_lustre('lanterna_teto', 0.0, 0.8, y=3.35)
    sala.luz(0.0, 2.5, 0.8, 'TorchGlow', 10, 1.7)
    vest.canto('tc_botas', 'no', 'o', semente=3)
    vest.encosta('tc_gorro_parede', 'o', 4.55, y=0.85, semente=0)
    vest.luz(0.0, 2.2, 4.9, 'TorchGlow', 5, 1.0)
    quarto.canto('cama_casal', 'so', 's')
    quarto.canto('armario', 'sl', 'l')
    quarto.canto('arca', 'no', 'n')
    quarto.poe('com_tapete', 1.0, -4.0, 90, semente=0)
    quarto.viga_lustre('lanterna_teto', 0.2, -4.3, y=2.85)
    quarto.luz(0.2, 2.1, -4.3, 'TorchGlow', 7, 1.4)
    b_ = galpao.poe('bancada_carpinteiro', 7.4, 2.2, -90)
    o.sobre(b_, 'tc_motosserra', 0.425, 0.0, 90)
    galpao.poe('serra_tronco', 5.5, -0.6, 90)
    galpao.poe('ic_serragem', 7.2, -1.7, 30, semente=0)
    galpao.luz(6.0, 2.1, 0.8, 'TorchGlow', 8, 1.4)
    lampiao_fora(o, -0.68, 5.83, 0, 1.95)
    galpao.caixa_saque('ferramentas', 'o', -2.1)
    sala.saque(0.4, -1.2, 'Kitchen')
    sala.saque(-2.8, 2.7, 'Living')
    quarto.saque(0.2, -3.4, 'Bedroom')
    galpao.saque(6.4, 1.0, 'Tools')
    galpao.saque(6.2, 2.7, 'Hunting')
    o.poe('tc_monte_lenha', 9.6, -6.6, 30)
    for i, (x, z, g) in enumerate(((-8.4, 6.6, 0), (-8.4 + 3.05, 6.6, 0), (-10.2, 4.6, 90), (-10.2, 1.5, 90), (5.6, 8.0, 0))): o.poe('tc_lenha', x, z, g, semente=i % 2)
    o.poe('tc_cepo', 3.6, 9.6, 40)
    o.ponta_livre(3.91, 1.05, 9.34)
    o.poe('tc_treno', -5.0, 8.6, 70, semente=0)
    pinheiros(o, (-8.0, -8.2, 1), (3.6, -11.2, 2), (-10.6, 10.0, 1))
    trilha(o, [(-1.8, 12.0), (-1.8, 8.6), (-1.8, 5.9)])
    montes(o, (-6.4, -3.6, 1.1, 0.6, 1.6, 90), (3.2, 5.0, 0.8, 0.4, 1.4), (1.8, -7.6, 1.1, 0.7, 1.8), (-4.6, 4.6, 0.8, 0.45))
    placas_no_poste(o, 0.8, 11.2, -6, (('SEU TORQUATO', 'TimberRed', 'EyeWhite', 0), ('NUNCA É LENHA DEMAIS', 'PlankLight', 'WoodDark', -4)))
    poste(o, -4.2, 11.0, 0, False)
    achado(o, 'Outdoor', 5.4, 9.8)
    o.vistas += [('galpao', (12.0, 1.8, 6.6), (4.4, 1.2, -1)), ('muralha', (-5.6, 1.7, 11.4), (-9.4, 0.9, 3))]
    fecha_lugar(o, (-1.8, 12.0), (8.6, 1.8, 14.5), (-1, 2.8, -1), gelo=0.0)


@predio
def chale_c():
    o = Obra('chale_c', 'TUNDRA/')
    c = o.corpo('radio', 0.4, -1.6, fora=[(0.62, 'concreto'), (1.7, 'modulo_laranja'), (None, 'modulo_branco')], te=0.3, moderno=True, cor_soco='ConcreteDark')
    y, d = 0.5, 3.6
    sala = c.sala('radio', -4.4, 1.2, -2.6, 3.2, y, 2.85, piso='vinil_rede', parede='m_tabua', teto='PlankLight', cobre=0.25)
    casa = c.sala('moradia', 1.5, 5.6, -4.0, 1.8, y, 3.6, piso='tabua', parede='m_tabua', cobre=0)
    vest = c.sala('vestibulo', -2.9, -0.5, 3.5, 5.6, y, 2.6, piso='grade', parede='chapa', teto='SteelGrayLight', cobre=0.2)
    terraco = c.sala('terraco', -4.7, 0.6, -2.9, 3.5, d, ceu=True, piso='grade', laje=0.25)
    chega = c.sala('chegada', -6.5, -4.7, -2.9, -1.4, d, ceu=True, piso='grade', laje=0.2)
    patamar = c.sala('patamar', -2.9, -0.5, 5.92, 7.3, y, ceu=True, piso='grade', laje=0.25, fundo=1.0)
    c.soco(-4.4, 1.2, -2.6, 3.2, -1.4, 0.48, 0.08)
    c.soco(1.5, 5.6, -4.0, 1.8, -1.4, 0.48, 0.08)
    c.telhado(1.5, 5.6, -4.0, 1.8, y + 3.6, 2.0, 'z', 'm_zinco', 0.3, tesouras=2.8)
    c.escada('fora', 'chegada', -5.62, 4.1, 's', 1.6, material='ferro', guarda='ferro')
    grade_ferro(c, d, [(-6.4, -1.5), (-6.4, -2.8), (0.5, -2.8), (0.5, 3.4), (-4.6, 3.4), (-4.6, -1.3)], passo=0.55)
    c.porta('vestibulo', 'fora', 'n', -1.7, 1.3, 2.4)
    c.porta('radio', 'vestibulo', 'n', -1.7, 1.3, 2.4)
    c.abre('radio', 'moradia', 'l', 0.2, 1.4, 2.4, tipo='vao')
    c.janela('radio', 'n', 0.5, 1.2, 1.3)
    c.janela('radio', 'n', -3.78, 0.9, 1.3)
    c.janela('radio', 's', -1.6, 2.6, 0.75, 1.75)
    c.janela('moradia', 'n', 3.55, 2.2, 1.7, 0.8)
    c.janela('moradia', 'l', -0.4, 1.6, 1.4)
    c.janela('moradia', 's', 3.65, 1.5, 1.3, 1.1)
    c.escada('fora', 'patamar', -1.7, 7.9, 's', 1.9, material='ferro', guarda=None)
    pinta_portas(c, 'SteelGrayDark', 'JumpOrange')
    r = sala.encosta('tc_radioamador', 's', -1.6)
    sala.poe('cadeira_escritorio', -1.6, -1.15, 180)
    sala.encosta('tc_mapa_escuta', 'o', 0.9, y=0.95)
    sala.encosta('tc_prateleira_radios', 'o', -1.3, semente=0)
    f = sala.canto('lareira_ferro', 'nl', 'l')
    cano_fogo(o, sala, f, d + 1.9, d + 0.3)
    sala.poe('com_tapete', -1.4, 1.1, 90, semente=3)
    sala.poe('poltrona_sala', -3.4, 2.2, 140, semente=0)
    sala.teto('com_pendente', -1.6, 0.2)
    sala.luz(-1.6, 2.2, 0.2, 'TorchGlow', 9, 1.7)
    vest.encosta('tc_gorro_parede', 'o', 4.4, y=0.85, semente=2)
    vest.canto('tc_botas', 'sl', 'l', semente=1)
    vest.teto('com_globo', -1.7, 4.55)
    casa.canto('cama_solteiro', 'sl', 's')
    casa.encosta('com_criado', 's', 4.35, semente=0)
    casa.canto('estante_livros', 'so', 's')
    casa.encosta('pia_cozinha', 'n', 5.0 - 0.05, semente=2)
    m = casa.poe('mesa_jantar', 3.6, -0.6, 90, semente=1)
    volta(casa, m, (('t', 0.0), ('f', 0.0)), 'com_cadeira', semente=2)
    posta(o, m, (('com_radio', -0.3, 0.0), ('caneca', 0.3, 0.1)))
    casa.canto('geladeira_cidade', 'no', 'n', semente=0)
    casa.viga_lustre('lanterna_teto', 3.5, -1.0, y=3.3)
    casa.luz(3.5, 2.4, -1.0, 'TorchGlow', 9, 1.6)
    terraco.poe('tc_parabola', -3.0, -1.0, 25)
    terraco.poe('antena', -0.2, -1.6, 0)
    terraco.poe('com_antena', -3.4, 2.2, 30)
    terraco.poe('com_cadeira', -1.6, 1.4, 200, semente=2)

    def fios(b):
        for i, (p, q, cai) in enumerate((((-3.0, d + 0.25, -1.0), (-1.6, d + 0.02, -2.75), 0.0), ((-1.6, d + 0.02, -2.75), (-1.6, 2.95, -2.98), 0.0))): fm_corda(b, p, q, 0.022, 'CharStrap')
        for z in (-2.8, -1.5): b.k.tube((-6.4, -0.3, z), (-6.4, d - 0.1, z), 0.07, None, 8, 'SteelGrayDark', solid=True)
        for u in (-2.0, -1.8, -1.2): b.d.tube((u, 0.3, -2.945), (u, d - 0.05, -2.945), 0.022, None, 6, 'CharStrap')
        for h in (1.1, 2.2, 3.2): b.d.tijolo(-2.1, h, -2.975, -1.1, h + 0.05, -2.9, 'SteelGrayLight')
    depois(c, fios)
    o.depois.append(lambda: neve_em(bloco('neve_topos'), -1.3, 3.3, 3.25, 2.8, 2.3, 0.2))
    lampiao_fora(o, -0.1, 4.34, 0, 2.0)
    sala.saque(-3.3, 0.0, 'Office')
    sala.saque(0.2, 0.9, 'Tools')
    casa.saque(2.2, -2.4, 'Bedroom')
    casa.saque(4.9, 0.4, 'Kitchen')
    terraco.saque(-0.6, 0.4, 'Tools')
    o.caixa(None, 'ferramentas', 8.6, -2.0, -90)
    o.poe('gerador', 8.4, -5.6, 90)
    o.poe('pilha_lenha', 7.0, 0.2, 90)
    o.poe('tc_parabola', -9.2, 3.6, -40)
    pinheiros(o, (-9.8, -7.6, 0), (4.6, -10.8, 1), (10.8, 5.8, 2))
    trilha(o, [(-1.3, 12.0), (-1.3, 9.4), (-1.3, 6.6)])
    montes(o, (-7.4, -3.0, 0.9, 0.5), (3.6, 1.6, 1.0, 0.5, 1.7), (0.6, -5.6, 1.1, 0.7, 2.0))
    placas_no_poste(o, 2.6, 11.0, -8, (('EX-REDE AURORA', 'JumpOrange', 'EyeWhite', 0), ('FALE BAIXO, ESTOU OUVINDO', 'EyeWhite', 'CharStrap', 4)))
    poste(o, -3.9, 10.8, 0, False)
    achado(o, 'Garage', 8.2, -3.8)
    o.excecao('VAO', 1.6, 3.6, -3.7, 4.5, 'laje da sala passa por baixo do beiral da moradia')
    o.excecao('VAO', -2.2, 3.6, -2.9, 4.5, 'terraço aberto com o prato de escuta em cima')
    o.ponto(sala, 'som', 'LightHum', -1.6, y + 1.2, -2.0, 0, 9, 0.4)
    o.vistas += [('telhado', (-9.5, 6.4, 8.0), (-1.4, 4.0, -2)), ('bancada', (-1.6, 2.2, -0.2), (-1.6, 1.4, -4), 18)]
    fecha_lugar(o, (-1.3, 12.0), (8.2, 1.8, 14.5), (0.4, 2.8, -1), menos=((-1.3, 6.2, 1.5), (-5.2, 2.0, 1.0), (-5.2, 0.8, 1.0), (-5.2, -0.4, 1.0), (-5.2, -1.6, 1.0)), grossura=0.26)


def fm_corda(b, p, q, r, cor):
    p, q = Vector(p), Vector(q)
    b.d.path([p, p.lerp(q, 0.5) - Vector((0, 0.05, 0)), q], r, 6, cor, (True, True), False)


def berma(b, r0, r1, altura, a0, a1, n=30):
    aneis_ = []
    for i in range(n + 1):
        t = i / n
        a, h = math.radians(a0 + (a1 - a0) * t), altura(a0 + (a1 - a0) * t) * min(1.0, 0.12 + min(t, 1 - t) * 9)
        fora = r0 + (r1 - r0) * (0.55 + 0.45 * h / 2.2) * (1 + 0.05 * math.sin(i * 1.7))
        s, c = math.sin(a), math.cos(a)
        aneis_.append([(s * r, yy, c * r) for r, yy in ((r0, -0.4), (r0, h), (r0 + (fora - r0) * 0.22, h * 0.97), (r0 + (fora - r0) * 0.5, h * 0.66), (r0 + (fora - r0) * 0.78, h * 0.26), (fora, -0.05), (fora, -0.4))])
    b.k.rings(aneis_, lambda a, i: 'Snow', (True, True), True)
    for p, q in zip(aneis_, aneis_[1:]): b.casco([Vector(v) for v in p + q])


@predio
def chale_d():
    o = Obra('chale_d', 'TUNDRA/')
    t = o.torre('toca', 0, -2.4, fora='pedra_escura_neve', te=0.8, n=16, moderno=True)
    y, R = 0.15, 4.5
    casa = t.disco('casa', R, y, 2.75, piso='tabua', parede='q_cal', teto='WoodLight', cobre=0.1)
    depois(t, lambda b: cone(b, 0, 3.0, 0, float(t.B[-1]), 2.3, 16, 'grama', 0.15, 0.12, 3, False))
    t.abre('casa', 'fora', 0, w=1.44, h=2.4, tipo='vao')
    for a in (45, 90, 135, 315): t.janela('casa', a, w=1.2, h=1.1, y=1.15)
    c = o.corpo('entrada', 0, 0, fora='pedra_escura_neve', te=0.4, moderno=True)
    vest = c.sala('vestibulo', -1.3, 1.3, 3.3, 5.5, y, 2.6, piso='laje', parede='q_cal', cobre=0)
    c.telhado(-1.3, 1.3, 3.3, 5.5, y + 2.6, 1.25, 'z', 'grama', 0.4, abas=(False, True))
    depois(c, lambda b: placa(b, [(-1.66, y + 2.6), (1.66, y + 2.6), (0, y + 3.84)], 3.12, 3.3, 'CastleStoneDark'))
    c.porta('vestibulo', 'fora', 'n', 0, 1.3, 2.4)
    c.abre('vestibulo', 'fora', 's', 0, 1.44, 2.4, tipo='vao')
    pinta_portas(c, 'TimberRed', 'TimberRed')

    def altura(a): return 1.05 + 1.15 * max(0.0, min(1.0, (a - 148) / 14)) * max(0.0, min(1.0, (302 - a) / 14))

    def terra(b):
        berma(b, 5.18, 8.4, altura, 26, 334)
        ang = math.radians(225)
        x, z = math.sin(ang) * 4.1, math.cos(ang) * 4.1
        b.k.torneia([(0.52, 2.9), (0.5, 3.6), (0.44, 4.7), (0.44, 5.3), (0.54, 5.34), (0.54, 5.5), (0.3, 5.52), (0.28, 5.2)], 'CastleStoneDark', 10, (x, 0, z), liso=False)
        rng = random.Random(4)
        for i in range(26):
            a, h = rng.uniform(0, math.tau), rng.uniform(3.5, 5.2)
            b.d.blob((x + math.cos(a) * 0.46, h, z + math.sin(a) * 0.46), (0.13, 0.1, 0.13), ('CastleStone', 'StoneBlock', 'SlateRock')[i % 3], 1, 0.1, i)
        b.casco([(x + u, v, z + w) for u in (-0.45, 0.45) for v in (2.9, 5.5) for w in (-0.45, 0.45)])
    depois(t, terra)
    o.excecao('PORTA', 0.0, 1.5, 2.1, 0.6, 'dois batentes em sequência na parede redonda: sobram 1,28 m livres')
    o.excecao('VAO', -1.6, 2.2, -8.0, 9.0, 'é o monte de neve encostado na casa, não é telhado')
    o.ponto(None, 'fumaca', '', math.sin(math.radians(225)) * 4.1, 5.75, -2.4 + math.cos(math.radians(225)) * 4.1, 0, 0.4, 7)

    def vigas(b):
        for a in range(0, 180, 45):
            s, k = math.sin(math.radians(a + 11.25)), math.cos(math.radians(a + 11.25))
            b.k.path([(s * -4.45, 2.78 + 0.0 * a, k * -4.45), (s * 4.45, 2.78, k * 4.45)], 0.11, 6, 'BarkDark', (True, True), False)
        b.k.torneia([(0.2, 2.62), (0.26, 2.66), (0.26, 2.9)], 'BarkDark', 10)
        tons = ('HullRed',) * 5 + ('EyeWhite',) + ('HullRed',) * 2 + ('PineMid',) * 5 + ('EyeWhite',) + ('PineMid',) * 2 + ('BlossomYellow',) * 4 + ('BossReserved02',) * 5 + ('EyeWhite',) + ('BossReserved02',) * 2
        volta_ = [(math.sin(math.radians(a)) * r, y + 0.05, math.cos(math.radians(a)) * r) for a, r in ((232, 1.7), (215, 2.2), (185, 2.35), (150, 2.2), (110, 1.95), (70, 2.0), (30, 2.0), (-5, 1.8), (-40, 1.5), (-80, 1.0), (-140, 0.7), (-200, 0.8), (-260, 1.0), (-320, 1.15), (-350, 1.3), (-359, 2.4), (-360, 3.6), (-360, 5.2))]
        pano_de_chao(b, suaveFina(volta_, 4), 0.26, tons, 0.2)
    depois(t, vigas)
    casa.encosta('lareira_canto_pedra', 225)
    casa.poe('tc_cadeira_balanco', -1.75, -1.35, 235, semente=0, livre='a ponta do cachecol sai do colo da cadeira')
    casa.poe('tc_cesto_la', -0.75, -2.3, 30, semente=0)
    casa.poe('tapete_grande', -0.9, -0.4, 40)
    casa.encosta('cama_solteiro', 292.5)
    casa.encosta('tc_prateleira_novelos', 180, semente=0)
    casa.encosta('comoda', 157.5)
    casa.encosta('fogao_lenha', 112.5)
    casa.encosta('pia_pedra', 90)
    casa.encosta('arca', 337.5 - 22.5)
    m = casa.poe('mesa_jantar', 1.6, 0.7, 90, semente=1)
    posta(o, m, (('jarro', 0.1, 0.1), ('caneca', -0.2, -0.1)))
    casa.poe('cadeira', 2.32, 0.7, -90)
    casa.encosta('com_quadro', 247.5, y=1.4, semente=4)
    casa.encosta('com_quadro', 202.5, y=1.5, semente=1)
    casa.luz(0, 2.2, 0, 'TorchGlow', 9, 1.8)
    casa.luz(1.8, 2.0, -2.0, 'TorchGlow', 6, 1.0)
    vest.canto('tc_botas', 'no', 'o', semente=2)
    vest.encosta('tc_gorro_parede', 'o', 4.1, y=0.85, semente=1)
    vest.luz(0, 2.1, 4.4, 'TorchGlow', 5, 1.0)
    lampiao_fora(o, 1.0, 5.92, 0, 1.85)
    casa.saque(-0.2, -1.2, 'Living')
    casa.saque(-1.5, 1.4, 'Bedroom')
    casa.saque(2.6, -0.5, 'Kitchen')
    casa.saque(1.0, -2.6, 'Clothing')
    casa.caixa_saque('roupas', 22.5)
    o.poe('varal', 8.6, 5.6, 70)
    o.poe('tc_lenha', -5.4, 6.2, 20, semente=1)
    o.poe('banco_jardim', 3.4, 6.7, -10)
    o.poe('tc_treno', 5.0, 9.4, 140, semente=0)
    pinheiros(o, (9.8, -6.8, 0), (-10.2, -6.6, 2), (-9.8, 8.8, 1))
    trilha(o, [(0, 12.0), (0.4, 9.0), (0, 5.8)])
    montes(o, (-2.6, 5.0, 0.8, 0.5), (-7.8, 9.6, 0.9, 0.5))
    placas_no_poste(o, 2.2, 11.0, -8, (('DONA ZULMIRA', 'TimberRed', 'EyeWhite', 0), ('ACEITO LÃ', 'PlankLight', 'WoodDark', -5)))
    poste(o, -2.4, 11.0, 0, False)
    achado(o, 'Farm', 5.8, 7.2)
    o.vistas += [('tricô', (1.4, 1.9, -0.6), (-3, 0.8, -5.4), 15), ('porta', (4.0, 1.7, 9.6), (0, 1.8, 3))]
    fecha_lugar(o, (0, 12.0), (8.5, 1.8, 14.5), (0, 2.0, -1), degelo=0.4, menos=((0, 1.6, 2.0),))


@predio
def chale_e():
    o = Obra('chale_e', 'TUNDRA/')
    c = o.corpo('chale', 0, -1.7, fora=[(3.9, 'pedra_neve'), (None, 'tabua_escura')], te=0.4, moderno=True, cor_soco='CastleStoneDark')
    y, d = 0.35, 3.85
    salao = c.sala('salao', -4.6, 1.2, -4.4, 4.4, y, 3.1, piso='nogueira', parede='tc_nogueira', teto='WoodLight', cobre=0.1)
    coz = c.sala('cozinha', 1.6, 4.6, -4.4, 1.0, y, 3.1, piso='xadrez_nobre', parede='porto_creme', teto='PlasterWhite', cobre=0.1)
    vest = c.sala('vestibulo', 1.6, 4.6, 1.4, 4.4, y, 3.1, piso='xadrez_nobre', parede='porto_creme', teto='PlasterWhite', cobre=0.1)
    gal = c.sala('galeria', -4.6, -1.5, -4.4, 4.4, d, 2.7, piso='nogueira', parede='porto_creme', teto='WoodLight', cobre=0.2)
    quarto = c.sala('quarto', -1.2, 4.6, 0.2, 4.4, d, 2.7, piso='nogueira', parede='vinho', teto='WoodLight', cobre=0.2)
    esc = c.sala('escritorio', -1.2, 4.6, -4.4, -0.1, d, 2.7, piso='nogueira', parede='porto_creme', teto='WoodLight', cobre=0.2)
    varanda = c.sala('varanda', -5.0, 5.0, 4.8, 6.5, y, ceu=True, piso='laje', fundo=1.0)
    sacada = c.sala('sacada', -5.0, 5.0, 4.8, 6.3, d, ceu=True, piso='tabua', laje=0.26)
    for x in (-4.85, -1.6, 1.6, 4.85): c.solido(x - 0.13, x + 0.13, 6.0, 6.26, y, d - 0.26, 'LogLight')
    c.telhado(-4.6, 4.6, -4.4, 4.4, d + 2.9, 3.1, 'z', 'm_cavaco', 1.25)
    c.escada('salao', 'galeria', -3.86, 3.0, 's', 1.4, material='madeira', guarda='madeira')
    c.escada('fora', 'varanda', 3.1, 7.1, 's', 2.0, material='pedra', guarda=None)
    c.porta('vestibulo', 'varanda', 'n', 3.1, 1.4, 2.5)
    c.porta('salao', 'vestibulo', 'l', 2.9, 1.3, 2.5)
    c.abre('salao', 'cozinha', 'l', -1.0, 1.6, 2.5, tipo='vao')
    c.porta('cozinha', 'fora', 's', 2.4, 1.3, 2.5)
    c.janela('salao', 'n', -1.2, 3.2, 2.0, 0.5)
    c.janela('cozinha', 'l', -1.7, 1.8, 1.3, 1.1)
    c.janela('salao', 's', 0.2, 1.2, 1.5)
    c.porta('quarto', 'galeria', 'o', 2.4, 1.3, 2.4)
    c.porta('escritorio', 'galeria', 'o', -2.4, 1.3, 2.4)
    c.janela('galeria', 'o', -3.4, 1.3, 1.4)
    c.janela('galeria', 'o', 1.2, 1.5, 1.4)
    c.janela('galeria', 'n', -2.9, 1.5, 1.5, 0.8)
    c.porta('quarto', 'sacada', 'n', 0.9, 1.9, 2.4)
    c.janela('quarto', 'n', 3.3, 1.5, 1.5, 0.8)
    c.janela('quarto', 'l', 1.3, 1.4, 1.4)
    c.janela('escritorio', 's', 2.9, 1.8, 1.4)
    c.janela('escritorio', 'l', -2.6, 1.3, 1.4)
    pinta_portas(c, 'TimberRed', 'WoodDark')
    c.guardas.append(('madeira', [[(-4.9, d, 4.9), (-4.9, d, 6.2), (4.9, d, 6.2), (4.9, d, 4.9)]]))

    def enfeite(b):
        for i in range(10):
            x = -4.45 + i * 0.99
            laminaDeSacada(b, x, d + 0.1, 6.24)
        topo = d + 2.9 + 3.1
        for z in (5.98,):
            for s in (-1, 1): b.k.path([(s * 6.12, d + 2.1, z), (s * 0.04, topo - 0.1, z)], 0.13, 4, 'TimberRed', (True, True), False)
        with b.frame(0, d + 4.4, 4.82):
            b.k.tube((0, 0, 0), (0, 0, 0.05), 0.6, None, 18, 'LogLight')
            b.g.tube((0, 0, 0.03), (0, 0, 0.06), 0.48, None, 18, 'TorchGlow')
            for a in (0, 90): b.k.box((0, 0, 0.07), (0.98, 0.05, 0.03), 'LogLight', (0, 0, a))
        with b.frame(-0.55, y + 1.78, -4.4 + 0.075):
            pass
    depois(c, enfeite)
    salao.lareira('s', -1.7, ate=10.2, nome='lareira_nobre')
    salao.poe('tapete_grande', -1.6, -1.6, 0)
    salao.poe('sofa_saguao', -1.6, -0.2, 180, semente=0)
    salao.poe('poltrona_sala', 0.1, -3.0, -70, semente=2)
    salao.poe('mesa_centro', -1.6, -1.5, 0)
    salao.encosta('relogio', 'n', 0.78)
    salao.poe('malas', 0.45, 1.35, -80, semente=0)
    salao.poe('civ_mala_viagem', -0.6, 1.5, 20, semente=0)
    salao.teto('com_pendente', -1.6, -1.4)
    salao.luz(-1.0, 2.3, -1.4, 'TorchGlow', 10, 1.7)
    salao.luz(-1.4, 2.3, 2.6, 'TorchGlow', 8, 1.2)
    vest.canto('tc_botas', 'nl', 'l', semente=0)
    vest.encosta('tc_gorro_parede', 'l', 2.6, y=0.85, semente=1)
    vest.teto('com_globo', 3.1, 2.9)
    coz.encosta('pia_cozinha', 'l', -1.7, semente=1)
    coz.encosta('armario_cozinha_baixo', 'l', -2.8, semente=1)
    coz.canto('geladeira_cidade', 'sl', 'l', semente=0)
    coz.encosta('fogao_gas', 'l', -0.7, semente=1)
    coz.encosta('armario_cozinha_baixo', 'n', 4.1, semente=1)
    coz.teto('com_pendente', 2.8, -1.6)
    coz.luz(2.8, 2.2, -1.6, 'TorchGlow', 8, 1.5)
    gal.canto('estante_livros', 'sl', 's')
    gal.teto('com_globo', -2.3, 1.5)
    gal.luz(-2.3, 2.1, 1.5, 'TorchGlow', 8, 1.3)
    quarto.encosta('cama_casal_cidade', 's', 2.4, semente=1)
    quarto.encosta('com_criado', 's', 1.2, semente=0)
    quarto.encosta('comoda_espelho', 'l', 3.4)
    quarto.poe('mala_aberta', 0.6, 1.6, 20, semente=0)
    quarto.poe('com_tapete', 2.4, 3.2, 0, semente=2)
    quarto.teto('com_globo', 1.8, 2.3)
    quarto.luz(1.8, 2.1, 2.3, 'TorchGlow', 8, 1.4)
    e = esc.poe('mesa_escritorio', 1.75, -2.2, 0)
    posta(o, e, (('folhas_papel', -0.3, 0.05), ('folhas_papel', 0.3, 0.02, 25)))
    esc.poe('cadeira_escritorio', 1.75, -1.2, 180)
    esc.canto('tc_cofre_vazio', 'sl', 's')
    esc.encosta('estante_livros', 'n', 0.1)
    esc.encosta('arquivo_aco', 's', 0.4)
    esc.teto('com_globo', 1.6, -2.0)
    esc.luz(1.6, 2.1, -2.0, 'TorchGlow', 8, 1.4)

    def ameaca(b):
        with b.frame(1.2 - 0.035, y + 1.75, -3.2, -90):
            for u, v, w, h, g in ((0.0, 0.0, 0.62, 0.42, -4),):
                with b.frame(u, v, 0, 0, 0, g):
                    b.d.tijolo(-w / 2, -h / 2, 0, w / 2, h / 2, 0.012, 'Paper', sem='t')
                    escrita(b, 'ATÉ DOMINGO', 0, 0.06, 0.018, 0, 0.09, 'HullRed', 'd', w * 0.86)
                    escrita(b, 'COM JUROS. ABRAÇO, F.', 0, -0.09, 0.018, 0, 0.045, 'CharStrap', 'd', w * 0.86)
            b.d.tijolo(-0.012, 0.15, 0.0, 0.012, 0.19, 0.17, 'SteelGrayLight')
            b.d.tijolo(-0.02, 0.135, 0.17, 0.02, 0.205, 0.19, 'AgedGold')
            b.d.tube((0, 0.17, 0.19), (0, 0.17, 0.31), 0.02, 0.024, 8, 'CharStrap')
        for x, yy, z, yaw, w, h in ((-1.5 - 0.0, d + 1.55, 0.1, -90, 0.95, 0.7), (-1.5, d + 1.6, -0.95, -90, 0.6, 0.8), (1.6 - 0.4 - 0.075, y + 1.75, 1.0, -90, 0.9, 0.7)):
            with b.frame(x - (0.012 if x < 0 else 0), yy, z, yaw):
                b.d.tijolo(-w / 2, -h / 2, -0.01, w / 2, h / 2, 0.01, 'PlasterWhite')
                b.d.tube((0, h / 2 + 0.05, 0), (0, h / 2 + 0.05, 0.03), 0.008, None, 6, 'Brass')
    depois(c, ameaca)
    lampiao_fora(o, 2.05, 3.12, 0, 2.3)
    lampiao_fora(o, 4.15, 3.12, 0, 2.3)
    esc.caixa_saque('maleta', 'l', -1.2)
    salao.saque(-2.6, -3.0, 'Living')
    coz.saque(2.5, -0.2, 'Kitchen')
    quarto.saque(-0.5, 3.2, 'Clothing')
    quarto.saque(3.8, 1.6, 'Bedroom')
    esc.saque(3.2, -2.1, 'Office')
    varanda.poe('civ_mala_viagem', 1.2, 5.5, 15, semente=1)
    varanda.poe('banco_jardim', -2.6, 5.35, 0)
    o.poe('tc_lenha', 6.6, -3.4, -90, semente=0)
    o.poe('tc_lenha', -5.5, -3.8, -90, semente=1)
    pinheiros(o, (-9.4, -5.0, 0), (9.6, -8.2, 2), (-10.2, 6.6, 1), (10.4, 7.0, 1))
    trilha(o, [(3.1, 12.4), (3.1, 9.0), (3.1, 5.1)], 2.0)
    montes(o, (-6.0, 1.0, 0.9, 0.5, 1.5, 90), (-2.4, 6.0, 1.0, 0.45, 2.0), (6.4, 1.6, 0.9, 0.5, 1.6, 90), (-2.8, -8.0, 1.0, 0.6, 1.6) )
    placas_no_poste(o, 5.4, 11.4, -8, (('VENDE-SE', 'HullRed', 'EyeWhite', 0), ('COM PRESSA', 'EyeWhite', 'HullRed', -5)))
    poste(o, 0.8, 11.4, 0, False)
    achado(o, 'General', -6.4, 3.0)
    o.vistas += [('ameaca', (-2.6, 2.1, -3.6), (1.4, 1.8, -5.0), 18), ('cofre', (0.4, d + 1.7, -2.6), (4.2, d + 0.6, -6), 18)]
    fecha_lugar(o, (3.1, 12.4), (-8.5, 1.8, 15.0), (0, 4.0, -1), menos=((3.1, 5.9, 1.45),), grossura=0.36)


def laminaDeSacada(b, x, y, z):
    pts = [(-0.13, 0.0), (0.13, 0.0), (0.13, 0.22), (0.06, 0.32), (0.13, 0.44), (0.13, 0.74), (-0.13, 0.74), (-0.13, 0.44), (-0.06, 0.32), (-0.13, 0.22)]
    with b.frame(x, y, z): placa(b, pts, -0.02, 0.02, 'TimberRed', False)


def arco_teto(b, x0, x1, z, y, meia, alto, esp, cor, n=12, treme=0.0, solido=True, nx=1, dentro=None):
    def anel(x, f):
        cima = [(x, y + math.sin(math.pi * i / n) * alto * (1 + treme * math.sin(x * 2.1 + i)) * f + (esp if not treme else 0), z - math.cos(math.pi * i / n) * (meia + (esp if not treme else 0)) * (1 - (1 - f) * 0.1)) for i in range(n + 1)]
        baixo = [(x, y + math.sin(math.pi * i / n) * (alto - (esp if treme else 0)), z - math.cos(math.pi * i / n) * (meia - (esp if treme else 0))) for i in range(n, -1, -1)]
        return cima + baixo
    aneis_ = [anel(x0 + (x1 - x0) * i / nx, 0.96 if treme and i in (0, nx) else 1.0) for i in range(nx + 1)]
    b.k.rings(aneis_, lambda a, i: cor if i < n or not dentro else dentro, (True, True), bool(treme))
    if solido:
        for i in range(0, n, 2): b.casco([Vector((x, y + math.sin(math.pi * j / n) * alto + e, z - math.cos(math.pi * j / n) * (meia + e))) for x in (x0, x1) for j in (i, i + 2) for e in (0, esp)])


def vidraca(b, p, q, y0, y1, n, cor='EyeWhite', meio=True, baixo=0.0):
    p, q = Vector((p[0], 0, p[1])), Vector((q[0], 0, q[1]))
    for i in range(n + 1):
        a = p.lerp(q, i / n)
        b.k.tijolo(a.x - 0.045, y0 - baixo, a.z - 0.045, a.x + 0.045, y1, a.z + 0.045, cor)
    s = Vector((0.03, 0, 0.03))
    for h in (y0 + 0.03, (y0 + y1) / 2 + 0.25, y1 - 0.05) if meio else (y0 + 0.03, y1 - 0.05):
        lo, hi = [Vector((min(p.x, q.x), 0, min(p.z, q.z))) - s, Vector((max(p.x, q.x), 0, max(p.z, q.z))) + s]
        b.k.tijolo(lo.x, h - 0.035, lo.z, hi.x, h + 0.035, hi.z, cor)
    v = [(p.x, y0, p.z), (q.x, y0, q.z), (q.x, y1, q.z), (p.x, y1, p.z)]
    b.v.pol(v, 'Glass')
    b.v.pol(v[::-1], 'Glass')
    b.solido(min(p.x, q.x) - 0.04, y0, min(p.z, q.z) - 0.04, max(p.x, q.x) + 0.04, y1, max(p.z, q.z) + 0.04)


@predio
def chale_f():
    o = Obra('chale_f', 'TUNDRA/')
    y = 1.15
    c = o.corpo('vagao', 0, -3.4, fora=[(y + 0.92, 'tabua_vermelha'), (None, 'tc_vagao')], te=0.16, moderno=True, alto=True)
    sala = c.sala('sala', -1.2, 6.2, -1.6, 1.6, y, 2.7, piso='tabua', parede='tc_dentro', teto='PlankLight', laje=0.34, cobre=0.12)
    quarto = c.sala('cabine', -5.4, -1.5, -1.6, 1.6, y, 2.7, piso='tabua', parede='tc_dentro', teto='PlankLight', laje=0.34, cobre=0.12)
    plat = c.sala('plataforma', -7.2, -5.56, -1.5, 1.5, y, ceu=True, piso='tabua', laje=0.3)
    c.porta('sala', 'cabine', 'o', 0.0, 1.2, 2.4)
    c.porta('cabine', 'plataforma', 'o', 0.0, 1.2, 2.4)
    c.abre('sala', 'fora', 'n', 1.6, 1.5, 2.4, tipo='vao')
    for u in (-0.3, 3.7, 5.2): c.janela('sala', 'n', u, 1.0, 1.15, 1.0)
    for u in (0.0, 1.5, 3.0, 4.6): c.janela('sala', 's', u, 1.0, 1.15, 1.0)
    for u in (-4.5, -2.5): c.janela('cabine', 'n', u, 1.0, 1.15, 1.0)
    c.janela('cabine', 's', -3.4, 1.2, 1.15, 1.0)
    c.janela('sala', 'l', 0.0, 1.5, 1.15, 1.0)
    pinta_portas(c, 'PaintGreen', 'WoodDark')
    c.guardas.append(('ferro', [[(-5.7, y, 1.4), (-7.1, y, 1.4), (-7.1, y, 0.75)]]))
    c.guardas.append(('ferro', [[(-7.1, y, -0.75), (-7.1, y, -1.4), (-5.7, y, -1.4)]]))
    c.escada('fora', 'plataforma', -9.0, 0.0, 'l', 1.4, material='madeira', guarda=None)
    e = o.corpo('jardim', 1.6, 0, fora='tijolo', te=0.2, moderno=True)
    jardim = e.sala('inverno', -2.5, 2.5, -1.6, 2.8, y, ceu=True, piso='varanda', fundo=1.7)
    e.escada('fora', 'inverno', 0, 4.65, 's', 1.7, material='pedra', guarda='ferro')

    def vagao(b):
        topo = y + 2.82
        arco_teto(b, -7.3, 6.7, 0, topo, 1.86, 0.62, 0.07, 'CharStrap', 12, dentro='WoodDark')
        arco_teto(b, -7.2, 6.55, 0, topo + 0.12, 1.66, 0.76, 0.2, 'Snow', 10, 0.1, False, 14)
        for s in (-1, 1):
            b.k.tijolo(-7.25, topo - 0.09, s * 1.7 - 0.09, 6.62, topo + 0.02, s * 1.7 + 0.09, 'WoodDark')
            b.k.tijolo(-7.17, y - 0.4, s * 1.56 - 0.07, 6.4, y - 0.16, s * 1.56 + 0.07, 'SteelGrayDark')
            pingentes(b, (-7.0, topo - 0.06, s * 1.83), (6.4, topo - 0.06, s * 1.83), 0.24, 1.2, 3, 0.026)
            b.k.tijolo(-7.12, y, s * 1.45 - 0.05, -7.02, topo, s * 1.45 + 0.05, 'WoodDark')
        for x in (-7.3, 6.7):
            for s in (-0.95, 0.95):
                b.k.tube((x, y - 0.3, s), (x + (0.34 if x > 0 else -0.34), y - 0.3, s), 0.07, None, 8, 'SteelGrayDark')
                b.k.tube((x + (0.34 if x > 0 else -0.34), y - 0.3, s), (x + (0.4 if x > 0 else -0.4), y - 0.3, s), 0.17, None, 14, 'SteelGrayDark')
            b.k.tijolo(min(x, x * 0.955), y - 0.46, -1.47, max(x, x * 0.955), y - 0.14, 1.47, 'SteelGrayDark')
        escrita(b, 'LINHA DO FIORDE', -3.5, y + 2.42, -1.79, 180, 0.24, 'HullRed')
        escrita(b, 'LINHA DO FIORDE', 4.5, y + 2.42, 1.79, 0, 0.22, 'HullRed', 'k', 2.6)
        with b.frame(0, 0, 0):
            for s in (-0.76, 0.76):
                b.k.tijolo(-8.4, -0.02, s - 0.035, 8.0, 0.05, s + 0.035, 'Rust')
            for i in range(17): b.d.tijolo(-8.0 + i * 0.98, -0.12, -1.15, -7.76 + i * 0.98, -0.02, 1.15, ('BarkDark', 'WoodDark')[i % 2], sem='b')
            b.k.tijolo(7.9, -0.1, -1.1, 8.2, 0.75, 1.1, 'BarkDark')
            for s in (-0.6, 0.6): b.k.tube((8.05, 0.55, s), (7.6, 0.6, s), 0.15, None, 10, 'HullRed')
            b.solido(7.9, 0, -1.1, 8.2, 0.75, 1.1)
    depois(c, vagao)

    def estufa(b):
        x0, x1, z0, z1, lo, hi, cume = -2.45, 2.45, -1.72, 2.75, y + 0.55, y + 2.35, y + 3.45
        for a, q, f, g in ((x0, x0, z0, z1), (x1, x1, z0, z1)):
            b.k.tijolo(a - 0.09, y - 0.01, f, a + 0.09, lo, g, 'Brick')
            b.solido(a - 0.09, y, f, a + 0.09, lo, g)
            vidraca(b, (a, f), (q, g), lo, hi, 4)
        for a, q in ((x0, -0.85), (0.85, x1)):
            b.k.tijolo(a, y - 0.01, z1 - 0.09, q, lo, z1 + 0.09, 'Brick')
            b.solido(a, y, z1 - 0.09, q, lo, z1 + 0.09)
            vidraca(b, (a, z1), (q, z1), lo, hi, 2)
        b.k.tijolo(-0.9, hi - 0.1, z1 - 0.05, 0.9, hi, z1 + 0.05, 'EyeWhite')
        for s in (-1, 1): b.k.tijolo(s * 0.85 - 0.05, y, z1 - 0.06, s * 0.85 + 0.05, hi, z1 + 0.06, 'EyeWhite')
        zs = [z0 + (z1 + 0.12 - z0) * i / 4 for i in range(5)]
        for z in zs:
            for s in (-1, 1): b.k.path([(s * (x1 + 0.12), hi - 0.05, z), (0, cume, z)], 0.045, 4, 'EyeWhite', (True, True), False)
        for t in (0.0, 0.5):
            for s in (-1, 1): b.k.tijolo(*(lambda u, h: (min(u, u + 0.07 * s), h - 0.03, z0, max(u, u + 0.07 * s), h + 0.04, z1 + 0.14))(s * (x1 + 0.06) * (1 - t), hi + (cume - hi) * t), 'EyeWhite')
        b.k.tube((0, cume + 0.02, z0 - 0.05), (0, cume + 0.02, z1 + 0.2), 0.07, None, 8, 'EyeWhite')
        for s in (-1, 1):
            v = [(s * (x1 + 0.1), hi, z0), (s * (x1 + 0.1), hi, z1 + 0.1), (0, cume, z1 + 0.1), (0, cume, z0)]
            b.v.pol(v, 'Glass')
            b.v.pol(v[::-1], 'Glass')
            b.casco([Vector(q) + Vector((0, k, 0)) for q in v for k in (0, 0.06)])
            for i, (a, q, u0, u1) in enumerate(((0.05, 0.5, 0.02, 0.5), (0.5, 0.96, 0.05, 0.34))):
                pt = lambda u, w: (s * (x1 + 0.1) * (1 - u), hi + (cume - hi) * u + 0.04, z0 + (z1 - z0) * w)
                linhas = [[Vector(pt(u0 + (u1 - u0) * k, a + (q - a) * w)) + Vector((0, h, 0)) for k, w, h in ((0, 0.06, -0.02), (0, 0.94, -0.02), (0.75, 1.0, -0.02), (1.0, 0.6, -0.02), (0.9, 0.05, -0.02))], [Vector(pt(u0 + (u1 - u0) * k, a + (q - a) * w)) + Vector((0, h, 0)) for k, w, h in ((0.1, 0.12, 0.1), (0.1, 0.88, 0.1), (0.7, 0.9, 0.08), (0.88, 0.55, 0.06), (0.8, 0.14, 0.08))]]
                b.k.rings(linhas, 'Snow', (True, True), True, s < 0)
        tri = [(-x1, hi, z1 + 0.02), (x1, hi, z1 + 0.02), (0, cume, z1 + 0.02)]
        b.v.pol(tri, 'Glass')
        b.v.pol(tri[::-1], 'Glass')
        b.k.tijolo(-0.04, hi, z1 - 0.02, 0.04, cume, z1 + 0.06, 'EyeWhite')
        area('jardim_inverno', 1.6, y, 0.5, 4.9, 2.6, 4.4)
        luz(b, 0, y + 2.2, 0.6, 'TorchGlow', 8, 1.5)
    depois(e, estufa)
    for x, z in ((-1.3, -3.4), (1.6, -1.7), (4.1, -4.3)):
        for regra in ('CHAO', 'VAO'): o.excecao(regra, x, 1.1 if regra == 'CHAO' else 4.0, z, 9.0, 'vagão de verdade: assoalho em cima dos truques, teto em arco')
    for x in (-4.6, 4.4): o.poe('tc_truque', x, -3.4, 0, livre='as rodas ficam embaixo do assoalho do vagão')
    f = sala.canto('lareira_ferro', 'sl', 'l')
    cano_fogo(o, sala, f, y + 4.6)
    sala.encosta('tc_banco_trem', 's', 3.7, semente=0)
    m = sala.encosta('mesa_pequena', 's', 2.7)
    posta(o, m, (('caneca', 0.0, 0.1),))
    sala.encosta('tc_banco_trem', 's', 1.6, semente=0)
    sala.encosta('pia_cozinha', 'n', 5.4, semente=1)
    sala.luz(1.0, 2.2, 0, 'TorchGlow', 8, 1.4)
    sala.luz(4.6, 2.2, 0, 'TorchGlow', 7, 1.2)
    for x in (0.4, 3.4): sala.teto('com_globo', x, 0)
    sala.poe('tapete_corredor', 3.2, 0.3, 90)
    sala.encosta('retratos', 'o', -1.1, y=1.3)
    quarto.encosta('com_quadro', 'l', 1.1, y=1.4, semente=0)
    quarto.canto('cama_solteiro', 'sl', 'l')
    quarto.canto('armario', 'so', 's')
    quarto.encosta('comoda', 'n', -3.4)
    quarto.teto('com_globo', -3.4, 0)
    quarto.luz(-3.4, 2.1, 0, 'TorchGlow', 7, 1.4)
    jardim.poe('tc_horta', -1.95, 0.5, 90, semente=0)
    jardim.poe('tc_horta', 1.95, 1.4, -90, semente=1)
    jardim.poe('com_cadeira', 1.7, -0.5, -120, semente=3)
    jardim.poe('tc_botas', -1.75, 2.3, 180, semente=1)
    jardim.poe('planta_vaso', -1.9, -1.1, 0, semente=1)
    jardim.saque(-0.7, -0.2, 'Farm')
    sala.saque(4.6, 0.6, 'Kitchen')
    sala.saque(-0.4, 0.4, 'Living')
    quarto.saque(-2.2, 0.95, 'Bedroom')
    quarto.saque(-4.7, 0.9, 'Clothing')
    o.caixa(None, 'mercado', 8.6, 2.2, -100)
    o.poe('tc_lenha', -5.6, 0.4, 180, semente=1)
    pinheiros(o, (-10.2, -8.2, 0), (7.4, -9.6, 2), (-9.6, 5.4, 1), (10.4, 6.4, 1))
    trilha(o, [(1.6, 12.0), (1.6, 8.6), (1.6, 4.5)])
    montes(o, (-1.8, -6.4, 1.0, 0.6, 2.4), (4.6, -6.4, 1.0, 0.7, 2.0), (6.0, 0.0, 0.9, 0.5, 1.4), (-2.0, 2.0, 0.8, 0.4))
    placas_no_poste(o, 3.9, 10.8, -8, (('PARADA FINAL', 'PaintGreen', 'EyeWhite', 0), ('MAQUINISTA APOSENTADO', 'PlankLight', 'WoodDark', 4)))
    poste(o, -0.9, 10.8, 0, False)
    achado(o, 'Garage', -7.6, 1.6)
    o.vistas += [('jardim', (-3.6, 3.0, 5.4), (1.6, 2.0, 0)), ('trilho', (-11.0, 1.7, 1.8), (0, 1.8, -3.4))]
    fecha_lugar(o, (1.6, 12.0), (9.0, 1.8, 14.0), (0, 2.4, -2), menos=((1.6, 3.9, 1.4), (1.6, 5.0, 1.2), (-8.4, -3.4, 1.3)))


if __name__ == '__main__': monta_pedida()
