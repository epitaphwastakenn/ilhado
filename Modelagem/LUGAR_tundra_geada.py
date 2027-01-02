import LUGAR_ilha_pesca_kit as kitMar
from LUGAR_ilha_pesca_casas import *
from mathutils.geometry import tessellate_polygon
from OFICINA_chao import Chao
from OFICINA_acervo_mecanica import amarra_barco
from OFICINA_acervo_tundra import *
import OFICINA_acervo_tundra_geada, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_campo, OFICINA_acervo_ilha_luzia, OFICINA_acervo_ilha_naval, OFICINA_acervo_cidade_porto

for modulo_ in (OFICINA_acervo_tundra_geada, OFICINA_acervo_ilha_mato, OFICINA_acervo_ilha_campo, OFICINA_acervo_ilha_luzia, OFICINA_acervo_ilha_naval, OFICINA_acervo_cidade_porto):
    if modulo_ not in OFICINA.modulos: OFICINA.modulos.append(modulo_)

deque = 0.5
molhada = ('PlankDark', 'WoodDark', 'PlankDark', 'BarkDark')
pisos['deque_molhado'] = dict(pisos['tabua'], tons=molhada)
cor_piso['deque_molhado'], borda_piso['deque_molhado'] = 'PlankDark', 'WoodDark'
gelo = ((-15.0, -15.2), (-12.4, -13.6), (-9.6, -14.4), (-8.0, -16.6), (-7.75, -20.0), (-7.9, -24.0), (-7.0, -26.6), (-7.6, -29.6), (-9.8, -31.2), (-12.8, -30.6), (-14.9, -28.6), (-15.3, -24.0), (-14.7, -19.6))
furo = (-11.4, -25.7, 1.2, 2.1)


def trecho(*dados, **op): kitMar.trecho(*dados, **dict(dict(cores=molhada), **op))


def praca(*dados, **op): kitMar.praca(*dados, **dict(dict(cores=molhada), **op))


def placa(k, pts, esp, cor):
    a, c, d = (Vector(q) for q in pts[:3])
    n = (c - a).cross(d - a).normalized() * esp
    costas = [Vector(q) - n for q in pts]
    k.pol(pts, cor)
    k.pol(costas[::-1], cor)
    for i in range(len(pts)):
        j = (i + 1) % len(pts)
        k.quad(pts[i], costas[i], costas[j], pts[j], cor)


def chamine(c, s, x, z, topo, meia=0.3, cor='Brick', fumo=0.4):
    def faz(b):
        y0 = s.y + s.h + 0.12
        b.k.tijolo(x - meia, y0, z - meia, x + meia, topo, z + meia, cor, sem='b')
        b.k.tijolo(x - meia - 0.07, topo - 0.3, z - meia - 0.07, x + meia + 0.07, topo - 0.14, z + meia + 0.07, 'ConcreteDark')
        b.k.tijolo(x - meia - 0.05, topo, z - meia - 0.05, x + meia + 0.05, topo + 0.08, z + meia + 0.05, 'ConcreteDark')
        b.k.tube((x, topo + 0.08, z), (x, topo + 0.34, z), 0.13, 0.11, 10, 'MetalDark')
        b.solido(x - meia, y0, z - meia, x + meia, topo + 0.08, z + meia)
    depois(c, faz)
    c.obra.ponto(s, 'fumaca', '', x, topo + 0.4, z, 0, fumo, 7)


def fogareiro(c, s, lado, u, topo, semente=0):
    q = s.encosta('gd_fogareiro', lado, u, semente=semente)
    a = math.radians(q.yaw)
    chamine(c, s, q.x - math.sin(a) * 0.14, q.z - math.cos(a) * 0.14, topo)
    return q


def beiraDeque(o, pts, y):
    corda(o, pts, y)

    def faz():
        for i, (a, q) in enumerate(zip(pts, pts[1:])):
            if math.dist(a, q) > 1.2: lombada(bloco('verde_neve_deque'), [(a[0], y, a[1]), (q[0], y, q[1])], 0.3, 0.12, i + round(abs(a[0]) + abs(a[1])), passo=0.7)
    o.depois.append(faz)


def rampa(o, x, w):
    trecho(o, (x, 0.0), (x, -6), w, 0.1, deque)
    o.depois.append(lambda: caixote(lugar(x, -6), x - w / 2 + 0.12, x + w / 2 - 0.12, -5.98, -1.3, 0.155, -0.16, -1.9))


def casaVermelha(o):
    c = o.corpo('vermelha', -24.9, -16.0, 90, deque, fora='tabua_vermelha', te=0.32, moderno=True, alto=True, cor_corte='WoodDark')
    s = c.sala('sala', -5.2, 1.4, -4.4, 3.4, 0.12, 3.0, piso='tabua', parede='dentro_azul', teto='PlankLight', vigas='z')
    e = c.sala('entrada', 1.75, 5.2, 0.75, 3.4, 0.12, 3.0, piso='tabua', parede='dentro_mar', teto='PlankLight')
    q = c.sala('quarto', 1.75, 5.2, -4.4, 0.4, 0.12, 3.0, piso='tabua', parede='dentro_mar', teto='PlankLight')
    v = c.sala('varanda', -5.5, 5.5, 3.72, 6.4, 0.12, ceu=True, piso='deque_molhado', laje=0.4)
    f = c.sala('fundos', -5.5, 0.4, -6.9, -4.72, 0.12, ceu=True, piso='deque_molhado', laje=0.4)
    c.porta('entrada', 'varanda', 'n', 3.5, 1.3, 2.5)
    c.porta('sala', 'entrada', 'l', 2.1, 1.3, 2.5)
    c.porta('quarto', 'sala', 'o', -2.0, 1.3, 2.5)
    c.porta('sala', 'fundos', 's', -0.6, 1.3, 2.5)
    for u in (-3.6, -0.6): c.janela('sala', 'n', u, 1.6, 1.4)
    c.janela('sala', 'o', -0.6, 1.8, 1.4)
    c.janela('sala', 's', -3.3, 1.7, 1.3, 1.1)
    c.janela('quarto', 's', 4.1, 1.4, 1.3)
    c.janela('quarto', 'l', -2.6, 1.5, 1.3)
    c.telhado(-5.2, 5.2, -4.4, 3.4, 3.62, 3.2, 'x', 'grama', 0.6)
    telheiro(c, -5.5, 5.5, 3.72, 6.4, 'n', 3.45, 2.72, (-5.3, -2.0, 1.6, 5.3), 0.12, 'ardosia', cor='PlasterWhite')
    pinta_portas(c, 'PlasterWhite', 'PlasterWhite')
    letreiro(c, 'PENSÃO DO ARENQUE', -1.9, 2.78, 3.75, 0, 3.0, 0.36, 'PlasterCream', 'TimberRed', moldura='TimberRed', luz=False)
    fogareiro(c, s, 'o', -3.5, 6.6)
    s.encosta('sofa_sala', 'o', 1.9, semente=0)
    s.poe('mesa_centro', -3.5, 1.9, 90, semente=0)
    s.encosta('mato_trofeu', 'o', 1.9, y=1.6, semente=2)
    mesa = s.poe('mesa_jantar', -0.9, 0.6, 90, semente=0)
    volta(s, mesa, ('f', 't'), 'cadeira_jantar', semente=1)
    posta(o, mesa, (('jarro', 0.0, 0.0), ('prato', 0.4, 0.1), ('prato', -0.4, -0.1)))
    s.encosta('pia_cozinha', 's', -1.98, semente=0)
    s.encosta('estante_potes', 'l', -3.6)
    s.encosta('violao', 'n', -2.1, semente=0)
    s.poe('com_tapete', -3.4, 1.9, 90, semente=1)
    s.poe('com_tapete', -0.9, 0.6, 90, semente=2)
    pendentes(s, ((-0.9, 0.6), (-3.6, -1.6)))
    s.caixa_saque('vila', 'l', -0.75)
    s.saque(-2.4, -2.4, 'Kitchen')
    s.saque(-2.0, 2.6, 'Living')
    e.encosta('gd_casacos', 'l', 2.05, y=0.0, folga=0.002, semente=0)
    lustra(e, ((3.4, 2.0),), alcance=5, forca=1.3)
    q.encosta('beliche', 'l', -0.7, semente=0)
    q.encosta('cama_solteiro_cidade', 's', 4.6, semente=0)
    q.encosta('com_criado', 's', 3.7, cor='TorchGlow', alcance=4, forca=0.9)
    q.encosta('armario', 's', 2.38)
    lustra(q, ((3.2, -1.8),), forca=1.4)
    q.saque(3.0, -3.2, 'Bedroom')
    v.poe('banco', -3.6, 4.05, 0)
    v.poe('pilha_lenha', 0.4, 4.1, 0)
    v.luz(0, 2.3, 5.0, 'TorchGlow', 9, 1.5)
    f.poe('pesca_covo', -4.7, -5.9, 0, semente=0)
    f.saque(-2.6, -5.8, 'Fishing')
    f.luz(-0.6, 2.2, -5.4, 'TorchGlow', 6, 1.0)
    c.guardas.append(('madeira', [[(-5.4, 0.12, -4.85), (-5.4, 0.12, -6.8), (-3.0, 0.12, -6.8)]]))
    c.guardas.append(('madeira', [[(-1.0, 0.12, -6.8), (0.3, 0.12, -6.8), (0.3, 0.12, -4.85)]]))
    palafita(o, c, -5.5, 5.5, -6.7, 6.2)


def casaAmarela(o):
    c = o.corpo('amarela', -24.7, -31.0, 90, deque, fora='tabua_amarela', te=0.32, moderno=True, alto=True, cor_corte='WoodDark')
    s = c.sala('sala', -5.1, 5.1, -5.6, 0.6, 0.12, 3.0, piso='tabua', parede='dentro_verde', teto='PlankLight', vigas='z')
    e = c.sala('entrada', 2.2, 5.1, 0.95, 3.4, 0.12, 3.0, piso='tabua', parede='dentro_ocre', teto='PlankLight')
    w = c.sala('banho', -1.5, 1.85, 0.95, 3.4, 0.12, 3.0, piso='branco', parede='parede_azulejo', teto='PlasterWhite')
    g = c.sala('despensa', -5.1, -1.85, 0.95, 3.4, 0.12, 3.0, piso='tabua', parede='ripa_crua', teto='PlankDark')
    h = c.sala('cima', -5.1, 5.1, -5.6, -1.2, 3.62, 2.8, piso='tabua', parede='dentro_mar', teto='PlankLight')
    p = c.sala('casal', -5.1, -0.2, -0.85, 3.4, 3.62, 2.8, piso='tabua', parede='dentro_rosa', teto='PlankLight')
    m = c.sala('criancas', 0.15, 5.1, -0.85, 3.4, 3.62, 2.8, piso='tabua', parede='dentro_azul', teto='PlankLight')
    v = c.sala('varanda', -5.4, 5.4, 3.72, 6.2, 0.12, ceu=True, piso='deque_molhado', laje=0.4)
    c.porta('entrada', 'varanda', 'n', 3.6, 1.3, 2.5)
    c.porta('sala', 'entrada', 'n', 3.6, 1.3, 2.5)
    c.porta('banho', 'entrada', 'l', 2.1, 1.25, 2.5)
    c.porta('despensa', 'varanda', 'n', -3.5, 1.3, 2.5)
    c.janela('banho', 'n', 0.2, 0.9, 0.7, 1.7)
    c.janela('sala', 's', 3.0, 2.0, 1.5)
    c.janela('sala', 'l', -2.4, 1.8, 1.4)
    c.janela('sala', 'o', -1.9, 1.8, 1.4)
    c.escada('sala', 'cima', -3.9, -4.82, 'l', 1.5, material='madeira')
    c.porta('cima', 'casal', 'n', -2.4, 1.3, 2.4)
    c.porta('cima', 'criancas', 'n', 3.4, 1.3, 2.4)
    for u in (-2.4, 2.8): c.janela('cima', 's', u, 1.7, 1.4)
    c.janela('cima', 'l', -2.6, 1.4, 1.4)
    c.janela('casal', 'n', -2.8, 1.8, 1.4)
    c.janela('criancas', 'n', 2.8, 1.8, 1.4)
    c.janela('criancas', 'l', 0.8, 1.4, 1.3)
    c.telhado(-5.1, 5.1, -5.6, 3.4, 6.92, 3.4, 'x', 'grama', 0.55)
    telheiro(c, -5.4, 5.4, 3.72, 6.2, 'n', 3.38, 2.7, (-5.2, -1.8, 1.8, 5.2), 0.12, 'ardosia', cor='PlasterWhite')
    pinta_portas(c, 'TrinitDark', 'PlasterWhite')
    fogareiro(c, s, 'l', -4.3, 9.4, 1)
    s.encosta('sofa_sala', 'l', -2.3, semente=1)
    s.poe('mesa_centro', 3.3, -2.3, 90, semente=1)
    mesa = s.poe('mesa_longa', -1.6, -2.1, 0)
    volta(s, mesa, (('f', -1.3), ('f', 0.0), ('f', 1.3), ('t', -1.3), ('t', 0.0), ('t', 1.3)), 'com_cadeira')
    posta(o, mesa, (('jarro', 0.2, 0), ('prato', -1.2, 0.2), ('prato', 1.2, -0.2), ('pao', 0.8, 0), ('vasilha', -0.6, 0)))
    s.encosta('pia_cozinha', 'n', -2.9, semente=1)
    s.encosta('fogao_gas', 'n', -1.9, semente=1)
    s.encosta('com_estante_livros', 'n', 1.6)
    pendentes(s, ((-1.6, -2.1), (2.6, -1.8)), semente=1)
    s.caixa_saque('vila', 'n', 0.1)
    s.saque(1.8, -3.6, 'Living')
    s.saque(-4.3, -1.9, 'Kitchen')
    e.encosta('gd_casacos', 'l', 2.1, folga=0.002, semente=1)
    lustra(e, ((3.6, 2.2),), alcance=5, forca=1.3)
    w.encosta('com_vaso', 'o', 1.6, semente=0)
    w.encosta('com_pia', 's', 0.5, semente=0)
    w.canto('com_box', 'no')
    lustra(w, ((0.2, 2.1),), alcance=5, forca=1.3)
    g.encosta('estante_potes', 's', -4.3)
    g.encosta('barril', 'l', 1.4)
    g.encosta('saco_farinha', 's', -2.9)
    g.teto('lampada_porao', -3.5, 2.2, cor='TorchGlow', alcance=5, forca=1.2)
    g.saque(-2.8, 2.4, 'Kitchen')
    h.encosta('com_estante_livros', 'o', -2.4)
    h.poe('com_tapete', 2.6, -2.9, 0, semente=3)
    h.encosta('poltrona_sala', 'l', -2.6, semente=1)
    lustra(h, ((3.0, -2.8), (-3.0, -2.6)), alcance=7, forca=1.4)
    h.saque(3.0, -3.6, 'General')
    p.encosta('cama_casal_cidade', 'o', 1.6, semente=2)
    p.encosta('guarda_roupa', 'l', 2.2)
    lustra(p, ((-2.4, 1.6),))
    p.caixa_saque('roupas', 's', -0.9)
    p.saque(-1.6, 2.0, 'Bedroom')
    m.encosta('beliche', 'o', 1.3, semente=0)
    m.encosta('comoda', 'l', 2.6)
    m.poe('brinquedos', 3.2, 1.4, 20, semente=1)
    lustra(m, ((2.6, 1.6),))
    m.saque(2.6, 2.4, 'Bedroom')
    v.poe('banco', 0.2, 4.05, 0)
    v.luz(0, 2.3, 5.0, 'TorchGlow', 9, 1.5)
    palafita(o, c, -5.4, 5.4, -5.9, 6.0)


def cafe(o):
    c = o.corpo('cafe', 24.7, -31.0, -90, deque, fora='tabua_branca', te=0.32, moderno=True, alto=True, cor_corte='WoodDark')
    s = c.sala('salao', -5.0, 2.2, -4.8, 3.4, 0.12, 3.2, piso='xadrez', parede='dentro_vinho', teto='PlankLight', vigas='z')
    d = c.sala('estoque', 2.55, 5.0, -4.8, 3.4, 0.12, 3.2, piso='cimento', parede='porto_branco', teto='PlasterWhite')
    v = c.sala('varanda', -5.3, 5.3, 3.72, 6.2, 0.12, ceu=True, piso='deque_molhado', laje=0.4)
    c.porta('salao', 'varanda', 'n', -1.4, 1.9, 2.6)
    c.porta('salao', 'estoque', 'l', -3.6, 1.25, 2.5)
    c.porta('estoque', 'varanda', 'n', 3.8, 1.3, 2.5)
    c.janela('salao', 'n', -3.8, 1.7, 1.6, 0.8)
    c.janela('salao', 'n', 1.0, 1.4, 1.6, 0.8)
    for u in (-2.8, 0.8): c.janela('salao', 'o', u, 2.0, 1.6, 0.8)
    c.janela('salao', 's', -3.4, 1.8, 1.4)
    c.janela('estoque', 'l', -0.6, 1.4, 0.9, 1.6)
    c.telhado(-5.0, 5.0, -4.8, 3.4, 3.82, 3.6, 'z', 'ardosia', 0.55)
    telheiro(c, -5.3, 5.3, 3.72, 6.2, 'n', 3.5, 2.75, (-5.1, -2.7, 0.0, 2.4, 5.1), 0.12, 'ardosia', cor='WoodDark')
    pinta_portas(c, 'TimberRed', 'PlasterCream')
    letreiro(c, 'CAFÉ QUEBRA-GELO', 0, 4.75, 3.75, 0, 4.4, 0.78, 'TimberRed', 'PlasterCream', 'SOPA QUENTE, PAPO MORNO', True, 'PlasterCream')
    for u, i in ((-2.0, 0), (0.05, 1)): s.poe('com_balcao', u, -2.6, 0, semente=i)
    s.encosta('com_garrafeira', 's', -0.9)
    s.encosta('gd_escudos', 'l', 0.2, y=1.3, semente=0)
    for u in (-2.7, -1.6, -0.5, 0.6): s.poe('banqueta_alta', u, -1.75)
    for x, z, i in ((-3.9, 0.9, 0), (0.9, 1.2, 1)):
        s.poe('com_mesa_bar', x, z, 0, semente=i)
        for k in (-1, 1): s.poe('com_cadeira_bar', x + k * 0.68, z, -90 * k, semente=i)
    s.encosta('com_jukebox', 'l', 2.5)
    pendentes(s, ((-3.9, 0.9), (0.9, 1.2), (-1.0, -2.6)), semente=0)
    s.caixa_saque('mercado', 'o', -4.2)
    s.saque(-1.4, 0.6, 'Bar')
    s.saque(1.2, -0.6, 'Kitchen')
    s.posto(-1.4, 1.8, 0, 'guarda')
    d.encosta('prateleira_bordo', 'l', 1.6)
    d.encosta('sacos_pilha', 'l', -0.9)
    d.canto('barril', 'sl')
    d.encosta('geladeira_cidade', 'l', -2.4, semente=0)
    d.teto('lampada_porao', 3.8, -0.8, cor='TorchGlow', alcance=7, forca=1.4)
    d.saque(3.6, -2.6, 'Market')
    for x in (-3.9, 1.6):
        v.poe('com_mesa_bar', x, 5.0, 0, semente=0)
        for k in (-1, 1): v.poe('com_cadeira_bar', x + k * 0.68, 5.0, -90 * k, semente=0)
    v.luz(0, 2.4, 5.0, 'TorchGlow', 10, 1.6)
    palafita(o, c, -5.3, 5.3, -5.1, 6.0)
    o.excecao('VAO', 21.0, 4.3, -27.8, 6.0, 'telheiro da varanda nasce na parede, embaixo do beiral')


def fabrica(o):
    c = o.corpo('fabrica', 25.9, -14.5, -90, deque, fora=[(1.0, 'fundacao'), (None, 'tabua_branca')], te=0.36, moderno=True, alto=True, cor_corte='WoodDark')
    s = c.sala('linha', -8.4, 2.2, -6.0, 5.0, 0.12, 4.6, piso='cimento', parede='dentro_peixe', teto='PlasterWhite', vigas='z')
    k = c.sala('caldeira', 2.55, 8.4, -6.0, -0.4, 0.12, 4.6, piso='cimento', parede='tijolo', teto='ConcreteDark')
    e = c.sala('expedicao', 2.55, 8.4, -0.05, 5.0, 0.12, 4.6, piso='tabua', parede='ripa_crua', teto='PlankDark', vigas='z')
    v = c.sala('doca', -8.7, 8.7, 5.36, 7.4, 0.12, ceu=True, piso='deque_molhado', laje=0.4)
    c.porta('linha', 'doca', 'n', -3.0, 2.0, 2.7)
    c.porta('expedicao', 'doca', 'n', 5.4, 2.0, 2.7)
    c.abre('linha', 'caldeira', 'l', -2.0, 1.8, 2.7, 'vao')
    c.abre('linha', 'expedicao', 'l', 2.6, 1.8, 2.7, 'vao')
    for u in (-6.6, 0.4): c.janela('linha', 'n', u, 2.2, 1.7, 1.2)
    for u in (-6.4, -3.0, 0.4): c.janela('linha', 's', u, 2.2, 1.6, 2.5)
    for u in (-3.4, 1.8): c.janela('linha', 'o', u, 2.2, 1.7, 1.2)
    c.janela('caldeira', 's', 3.9, 1.8, 1.5, 1.6)
    c.janela('expedicao', 'l', 2.4, 2.0, 1.5, 1.2)
    c.telhado(-8.4, 8.4, -6.0, 5.0, 5.22, 3.7, 'x', 'zinco_velho', 0.55)
    telheiro(c, -8.7, 8.7, 5.36, 7.4, 'n', 4.0, 3.3, (-8.5, -5.2, -0.8, 2.7, 8.5), 0.12, 'zinco_velho', cor='WoodDark')
    pinta_portas(c, 'BossReserved05', 'PlasterWhite')
    depois(c, lambda b: [b.k.tijolo(u - 0.07, 3.05, 7.18, u + 0.07, 4.9, 7.32, 'WoodDark') for u in (-3.3, 0.0, 3.3)])
    letreiro(c, 'CONSERVAS GEADA', 0, 4.35, 7.32, 0, 7.4, 0.96, 'ClothNavy', 'PlasterCream', 'ARENQUE QUE NÃO RECLAMA', moldura='PlasterCream')
    for u in (-6.7, -3.68): s.poe('gd_esteira_latas', u, -0.4, 0)
    s.poe('gd_recravadora', -1.4, -0.4, 0)
    for u in (-6.8, -4.6): s.poe('gd_autoclave', u, -4.35, 0)
    s.encosta('tanque_roupa', 's', -1.6)
    s.encosta('pesca_caixa_isopor', 's', -0.6, semente=0)
    s.encosta('pesca_mesa_limpeza', 's', 1.0)
    s.poe('gd_latas', -5.1, 4.0, 0, semente=0)
    s.poe('pesca_caixa_isopor', -7.6, 2.2, 90, semente=1)
    s.encosta('carrinho_carga', 'n', 1.8, semente=0)
    for x, z in ((-5.4, 0.8), (-5.4, -3.2), (-0.6, 1.4), (-0.6, -3.2)): s.teto('nav_calha', x, z, cor='Flash', alcance=10, forca=1.9)
    s.caixa_saque('ferramentas', 'o', 4.2)
    s.saque(-3.4, 2.0, 'Market')
    s.saque(0.6, -2.6, 'Tools')
    s.saque(-7.4, -1.6, 'Kitchen')
    s.posto(-2.6, 2.6, 180, 'guarda')
    k.poe('caldeira', 6.6, -4.12, 0)
    k.encosta('painel_valvulas', 'n', 6.4)
    k.encosta('pilha_lenha', 's', 3.9)
    k.encosta('barril', 'n', 3.1)
    k.teto('lampada_porao', 4.4, -2.6, cor='TorchGlow', alcance=8, forca=1.8)
    k.luz(6.6, 1.0, -1.9, 'Ember', 6, 1.8)
    k.saque(4.6, -3.4, 'Tools')
    for x, z, i in ((7.5, 4.0, 1), (3.5, 4.2, 2)): e.poe('gd_latas', x, z, 0, semente=i)
    e.encosta('caixa_carga', 's', 4.0)
    e.encosta('com_engradado', 's', 5.6)
    e.teto('lampada_porao', 5.4, 2.4, cor='TorchGlow', alcance=8, forca=1.7)
    e.caixa_saque('mercado', 's', 6.7)
    e.saque(5.6, 1.6, 'Market')
    v.poe('caixote', -7.8, 5.95)
    v.poe('pesca_caixa_isopor', -5.9, 5.85, 0, semente=0)
    v.poe('gd_latas', 1.0, 6.0, 0, semente=0)
    v.luz(-3.0, 2.8, 6.4, 'TorchGlow', 10, 1.6)
    v.luz(5.4, 2.8, 6.4, 'TorchGlow', 9, 1.5)

    def duto(b):
        x, z = 12.0, -4.12
        b.k.tube((6.6, 2.35, z), (6.6, 4.0, z), 0.3, 0.3, 14, 'SteelGrayDark')
        b.k.tube((6.6, 3.9, z), (x, 3.9, z), 0.28, 0.28, 14, 'SteelGrayDark')
        for u in (8.95, 10.2): b.k.tube((u - 0.06, 3.9, z), (u + 0.06, 3.9, z), 0.34, 0.34, 14, 'Rust')
        q = bloco('chamine_fabrica')
        with q.frame(c.x, c.y0, c.z, c.yaw):
            q.k.tijolo(x - 1.5, -2.2, z - 1.5, x + 1.5, 0.5, z + 1.5, 'CastleStoneDark')
            q.k.tijolo(x - 1.25, 0.5, z - 1.25, x + 1.25, 2.4, z + 1.25, 'Brick')
            q.k.torneia([(1.2, 2.4), (1.05, 2.9), (0.74, 14.2), (0.9, 14.3), (0.9, 14.9), (0.55, 14.95), (0.5, 14.3)], 'Brick', 14, (x, 0, z))
            for y, r in ((5.4, 1.0), (8.6, 0.91), (11.6, 0.83)): q.k.torneia([(r, y), (r + 0.05, y + 0.02), (r + 0.05, y + 0.2), (r - 0.01, y + 0.22)], 'MetalDark', 14, (x, 0, z))
            q.solido(x - 1.5, -2.2, z - 1.5, x + 1.5, 0.5, z + 1.5)
            q.solido(x - 1.2, 0.5, z - 1.2, x + 1.2, 2.4, z + 1.2)
            q.solido(x - 0.85, 2.4, z - 0.85, x + 0.85, 14.9, z + 0.85)
    depois(c, duto)
    o.ponto(k, 'fumaca', '', 12.0, 15.2, -4.12, 0, 0.8, 12)
    palafita(o, c, -8.7, 8.7, -6.3, 7.2, 4.2)
    o.depois.append(lambda: caixote(bloco('fabrica_pe'), 18.75, 32.05, -13.4, -5.55, 0.11, 0.11, -3.6, 'CastleStoneDark'))
    o.excecao('VAO', 19.9, 4.6, -15.9, 9.5, 'telheiro da doca nasce na parede, embaixo do beiral')


def armazem_(o):
    c = o.corpo('armazem', 17.0, -43.8, 0, deque, fora='tabua_azul', te=0.34, moderno=True, alto=True, cor_corte='WoodDark')
    s = c.sala('galpao', -5.6, 5.6, -5.0, 5.0, 0.12, 5.8, piso='tabua', parede='ripa_crua', cobre=0)
    j = c.sala('escritorio', -5.6, 5.6, -5.0, -1.6, 3.2, 2.7, piso='nogueira', parede='nogueira', dentro=True, laje=0.3, cobre=0)
    c.solido(-5.6, 5.6, -5.0, -1.6, 2.9, 3.2, 'WoodDark')
    v = c.sala('varanda', -5.9, 5.9, 5.34, 7.4, 0.12, ceu=True, piso='deque_molhado', laje=0.4)
    c.porta('galpao', 'varanda', 'n', 0.6, 2.0, 2.7)
    c.porta('galpao', 'fora', 'o', 0.6, 2.0, 2.7)
    c.janela('galpao', 'n', -3.4, 1.6, 1.2, 1.5)
    c.janela('galpao', 'l', 4.0, 1.3, 1.2, 1.6)
    c.janela('galpao', 'n', 0.6, 2.0, 1.2, 3.95)
    for u in (-3.0, 3.0): c.janela('escritorio', 's', u, 2.0, 1.4, 0.9)
    c.escada('galpao', 'escritorio', 4.75, 3.3, 's', 1.6, material='madeira')
    c.guardas.append(('madeira', [[(-5.54, 3.2, -1.66), (3.85, 3.2, -1.66)]]))
    esteios(c, (-4.4, -0.4), -1.8, 0.12, 2.9, 0.11)
    c.telhado(-5.6, 5.6, -5.0, 5.0, 5.92, 3.4, 'z', 'ardosia', 0.55, tesouras=0)
    for z_ in (0.6, 3.6): c.solido(-5.6, 5.6, z_ - 0.1, z_ + 0.1, 5.7, 5.92, 'WoodDark')
    pinta_portas(c, 'Soot', 'WoodDark')
    letreiro(c, 'IMPORTADORA BELLACORTE', 0.6, 3.5, 5.37, 0, 5.6, 0.66, 'RootDark', 'AgedGold', 'SÓ BACALHAU, SEU GUARDA', moldura='AgedGold')
    s.encosta('gd_carga_familia', 'o', 3.6)
    s.poe('gd_carga_familia', 2.2, -0.6, 180)
    s.encosta('gd_carga_familia', 's', 0.0)
    s.encosta('pesca_muamba', 's', 2.4, semente=0)
    s.encosta('pesca_muamba', 's', -2.2, semente=1)
    s.encosta('caixa_carga', 's', 4.2)
    mesa = s.poe('mesa_redonda', 1.4, 1.4)
    volta(s, mesa, ('d', 'e', 't'), 'cadeira')
    posta(o, mesa, (('moedas', 0.2, 0.1), ('garrafas', -0.2, 0.1), ('caneca', 0.0, -0.3)))
    for z_ in (0.6, 3.6): s.poe('com_pendente', 1.4, z_, 0, y=5.58, semente=0, livre='pendurado na viga do galpão', **quente)
    s.luz(1.4, 3.4, 1.2, 'TorchGlow', 10, 2.0)
    s.luz(0.0, 2.3, -3.4, 'TorchGlow', 7, 1.5)
    s.poe('com_pendente', 1.6, -3.4, 0, y=2.78, semente=0, livre='pendurado embaixo do jirau', **quente)
    s.caixa_saque('militar', 's', -4.6)
    s.saque(-1.6, 1.6, 'Bar')
    s.saque(-4.6, -2.6, 'Military')
    s.posto(-1.4, 3.2, 0, 'capanga')
    s.posto(-2.8, -0.6, 0, 'capanga_serrada')
    o.ponto(s, 'gancho', 'pacote', 0.2, 0.12, -1.0, 0)
    o.ponto(s, 'gancho', 'entrega', -2.6, 0.12, 4.2, 180)
    d = j.poe('mesa_escritorio', 1.6, -3.6, 0)
    posta(o, d, (('radio_mesa', -0.2, 0),))
    j.encosta('cofre_grande', 'l', -3.6)
    j.poe('poltrona', -0.5, -3.4, 90)
    j.encosta('quadro_c', 's', 0.0, y=1.4)
    j.poe('cadeira_alta', 1.6, -4.35, 0)
    j.encosta('com_garrafeira', 'o', -2.9)
    j.poe('tapete_grande', -1.4, -3.3, 0)
    j.luz(0, 2.0, -3.3, 'TorchGlow', 8, 1.6)
    j.caixa_saque('familia', 's', -1.4)
    j.saque(-3.6, -3.6, 'Office')
    j.posto(-2.8, -2.7, 0, 'capanga')
    o.ponto(j, 'gancho', 'sala_proibida', 0.0, 3.2, -3.3, 0, 5.6, 1.7)
    v.poe('barril', -5.2, 6.0)
    v.poe('caixa_carga', 4.9, 6.1, 0)
    v.luz(0.6, 2.6, 6.6, 'TorchGlow', 9, 1.6)
    palafita(o, c, -5.9, 5.9, -5.3, 7.2)
    trecho(o, (9.5, -39.2), (9.5, -47.6), 3.1, deque + 0.12)
    escada_mar(o, 9.5, -47.6, 180, deque + 0.12, 1.9)


def sauna(o):
    c = o.corpo('sauna', 0.0, -23.2, 0, deque, fora='tora', te=0.36, moderno=True, alto=True, cor_corte='WoodDark')
    s = c.sala('vapor', -2.6, 2.6, -5.0, -1.0, 0.12, 2.6, piso='tabua', parede='tora', teto='PlankLight')
    e = c.sala('vestiario', -2.6, 2.6, -0.6, 2.0, 0.12, 2.6, piso='tabua', parede='tora', teto='PlankLight')
    v = c.sala('varanda', -2.96, 2.96, 2.36, 4.2, 0.12, ceu=True, piso='deque_molhado', laje=0.4)
    c.porta('vestiario', 'varanda', 'n', 0.0, 1.3, 2.4)
    c.porta('vapor', 'vestiario', 'n', 0.9, 1.25, 2.4)
    c.porta('vestiario', 'fora', 'o', 0.7, 1.3, 2.4)
    c.janela('vapor', 's', 0.4, 2.2, 1.2, 1.0)
    c.janela('vestiario', 'l', 0.7, 1.2, 1.1, 1.0)
    c.telhado(-2.6, 2.6, -5.0, 2.0, 3.3, 1.9, 'z', 'grama', 0.6)
    pinta_portas(c, 'TimberRed', 'WoodLight')
    letreiro(c, 'SAUNA', 0, 3.5, 2.42, 0, 1.7, 0.42, 'TimberRed', 'PlasterCream', moldura='PlasterCream', luz=False)
    q = s.encosta('gd_sauna_forno', 'o', -1.9)
    a = math.radians(q.yaw)
    chamine(c, s, q.x - math.sin(a) * 0.22, q.z - math.cos(a) * 0.22, 5.2, 0.26, 'SteelGrayDark', 0.5)
    s.encosta('gd_sauna_banco', 's', 1.3, semente=0)
    s.luz(0.6, 2.1, -3.0, 'TorchGlow', 6, 1.5)
    s.encosta('lampada_bordo', 'l', -2.2, y=2.0)
    s.saque(-0.9, -4.0, 'Bathroom')
    e.encosta('gd_casacos', 's', -1.2, folga=0.002, semente=1)
    e.luz(0, 2.1, 0.7, 'TorchGlow', 6, 1.5)
    e.encosta('lanterna_parede', 'n', 1.6, y=1.7, alcance=4.5, forca=0.7)
    e.saque(1.4, 1.0, 'Clothing')
    v.poe('pilha_lenha', 1.9, 2.75, 0)
    v.luz(0, 2.4, 3.4, 'TorchGlow', 8, 1.4)
    palafita(o, c, -2.96, 2.96, -5.36, 4.0)
    trecho(o, (0, -9), (0, -19.0), 2.8, deque)
    trecho(o, (-5.3, -25.2), (-5.3, -20.4), 4.68, deque + 0.12)
    escada_mar(o, -7.64, -21.4, -90, deque + 0.12, 1.7, ate=-1.86)
    beiraDeque(o, [(-7.55, -22.4), (-7.55, -25.1), (-3.1, -25.1)], deque + 0.12)
    beiraDeque(o, [(-7.55, -20.5), (-3.1, -20.5)], deque + 0.12)


def farolete(o):
    praca(o, -21.0, -6.8, -51.2, -42.0, deque, 3)
    c = o.corpo('farolete', -17.0, -47.0, 0, deque, fora=[(0.9, 'fundacao'), (None, 'tabua_branca')], te=0.36, moderno=True, alto=True, cor_corte='WoodDark')
    s = c.sala('guarda', -2.5, 2.5, -2.5, 2.5, 0.12, 3.0, piso='tabua', parede='dentro_mar', teto='PlankLight', cobre=0.0)
    g = c.sala('galeria', -3.1, 3.1, -3.1, 3.1, 3.62, ceu=True, piso='deque_molhado', laje=0.5)
    c.porta('guarda', 'fora', 'n', 0.0, 1.3, 2.5)
    c.janela('guarda', 'o', 0.0, 1.5, 1.4)
    c.janela('guarda', 's', 0.0, 1.5, 1.4)
    c.escada('fora', 'galeria', 8.4, -1.6, 'o', 1.6, material='madeira')
    c.guardas.append(('madeira', [[(3.02, 3.62, -0.7), (3.02, 3.62, 3.02), (-3.02, 3.62, 3.02), (-3.02, 3.62, -3.02), (3.02, 3.62, -3.02), (3.02, 3.62, -2.5)]]))
    pinta_portas(c, 'TimberRed', 'PlasterWhite')
    s.encosta('cama_solteiro_cidade', 'l', -1.2, semente=1)
    s.encosta('ic_radio_base', 'l', 1.7)
    s.encosta('com_estante_livros', 's', -1.6)
    lustra(s, ((-0.4, 0.2),), forca=1.5)
    s.poe('com_tapete', -0.4, 0.4, 0, semente=0)
    s.encosta('poltrona_sala', 'o', 1.9, semente=0)
    s.saque(-1.2, 0.6, 'Tools')
    g.poe('gd_lente', 0, 0, 0)
    g.saque(-2.1, 1.4, 'Hunting')

    def lanterna_(b):
        k, n, r = b.k, 8, 1.32
        q = lambda i, r_: (math.sin(math.tau * (i + 0.5) / n) * r_, math.cos(math.tau * (i + 0.5) / n) * r_)
        for i in range(n):
            (x0, z0), (x1, z1) = q(i, r), q(i + 1, r)
            k.tube((x0, 3.62, z0), (x0, 6.5, z0), 0.055, None, 8, 'TimberRed')
            for y in (3.7, 6.42): k.tube((x0, y, z0), (x1, y, z1), 0.06, None, 6, 'TimberRed')
        k.torneia([(1.75, 6.42), (1.8, 6.5), (1.72, 6.6), (0.95, 7.3), (0.3, 7.75), (0.26, 8.0), (0.34, 8.1), (0.26, 8.26), (0.03, 8.34)], 'TimberRed', 16)
        k.torneia([(0.02, 6.44), (1.75, 6.42)], 'PlasterWhite', 16)
        k.tube((0, 8.3, 0), (0, 9.5, 0), 0.03, 0.02, 6, 'MetalDark')
        k.tijolo(-0.3, 8.86, -0.015, 0.42, 8.92, 0.015, 'MetalDark')
        k.pol([(0.42, 8.74, 0.012), (0.72, 8.89, 0.012), (0.42, 9.04, 0.012)], 'MetalDark')
        k.pol([(0.42, 8.74, -0.012), (0.72, 8.89, -0.012), (0.42, 9.04, -0.012)][::-1], 'MetalDark')
        b.casco([(math.sin(math.tau * i / 8) * 1.8, y, math.cos(math.tau * i / 8) * 1.8) for i in range(8) for y in (6.42, 7.4)])
    depois(c, lanterna_)
    depois(c, lambda b: [b.k.pol([(u, y, z) for u, y in ((7.2, 0.0), (8.42, 0.0), (7.2, 0.72))[::s_]], 'PlankDark') for z, s_ in ((-0.782, 1), (-2.418, -1))] + [b.k.tijolo(7.3, -0.76, -0.9, 8.5, 0.14, -0.806, 'WoodDark')])
    farol(o, -17.0, deque + 4.95, -47.0, 160, 9)
    palafita(o, c, -3.0, 3.0, -3.0, 3.0)
    beiraDeque(o, [(-20.9, -42.1), (-20.9, -51.1), (-6.9, -51.1), (-6.9, -45.4)], deque)
    beiraDeque(o, [(-6.9, -43.4), (-6.9, -42.1), (-15.4, -42.1)], deque)
    escada_mar(o, -6.8, -44.4, 90, deque, 1.7)


def casaDeBarcos(o):
    c = o.corpo('barcos', 41.0, 12.0, 0, 0, fora='tabua_vermelha', te=0.4, moderno=True, cor_corte='WoodDark')
    s = c.sala('salao', -6.2, 6.2, -10.6, 10.4, 0.12, 6.2, piso='tabua', parede='ripa_crua', cobre=0)
    c.abre('salao', 'fora', 's', 0.0, 5.0, 5.2, 'vao')
    c.porta('salao', 'fora', 'n', 3.9, 2.0, 2.7)
    c.porta('salao', 'fora', 'o', 7.4, 1.5, 2.6)
    for z in (-7.4, -3.4, 0.6, 4.4): c.janela('salao', 'l', z, 1.8, 1.6, 1.6)
    for z in (-6.4, -1.8, 2.8): c.janela('salao', 'o', z, 1.8, 1.6, 1.6)
    c.janela('salao', 'n', -2.4, 2.0, 1.6, 2.6)
    c.telhado(-6.2, 6.2, -10.6, 10.4, 6.32, 4.6, 'z', 'escama', 0.7, tesouras=0)
    for z in (-7.8, -3.2, 1.4, 6.0): c.solido(-6.2, 6.2, z - 0.14, z + 0.14, 6.04, 6.32, 'WoodDark')
    pinta_portas(c, 'WoodDark', 'WoodDark')
    letreiro(c, 'ESTALEIRO DO AVÔ', -1.0, 5.6, 10.83, 0, 5.2, 0.74, 'WoodDark', 'PlasterCream', 'PRAZO DE ENTREGA: 1200 ANOS', moldura='PlasterCream')
    s.poe('gd_barco_viking', 0, 0.5, 180)
    s.encosta('bancada_carpinteiro', 'l', 8.4)
    s.encosta('bancada_ferreiro', 'l', 0.6)
    s.encosta('forja', 'o', -4.1)
    s.poe('bigorna', -3.5, -5.5, 30)
    s.poe('ic_serra_circular', 4.5, -3.8, -90)
    s.poe('ic_serragem', 3.78, -1.0, 0, semente=0)
    s.poe('cavalete', 3.6, 3.2, 80)
    s.poe('pesca_corda', 3.3, 7.4, semente=0)
    s.poe('p_corda_rolo', 4.9, -6.4, semente=1)
    s.poe('pesca_carretel', -4.3, -8.6, 20)
    s.encosta('ic_laminas', 'o', 0.5, y=1.6)
    s.encosta('ic_ferramentas_roca', 'n', 0.9, y=0.4)
    for x, z in ((3.6, -7.8), (-3.9, 6.0)): s.poe('pesca_rede_teto', x, z, 0, y=6.04, livre='pendurada na viga do salão')
    for x, z in ((4.4, -3.6), (-4.4, -4.0), (4.4, 4.6), (-4.4, 5.6)): s.luz(x, 2.6, z, 'TorchGlow', 7.5, 1.7)

    def fumeiro(b):
        b.k.tijolo(-6.19, 1.5, -4.5, -5.62, 9.6, -3.7, 'Brick')
        b.k.tijolo(-6.26, 9.3, -4.57, -5.55, 9.46, -3.63, 'ConcreteDark')
        b.solido(-6.19, 1.5, -4.5, -5.62, 9.6, -3.7)
    depois(c, fumeiro)
    o.ponto(s, 'fumaca', '', -5.9, 9.8, -4.1, 0, 0.5, 8)
    s.encosta('serra_tronco', 'o', 4.6)
    s.encosta('ic_tabuas_pilha', 'o', 0.4, semente=0)
    s.encosta('gd_escudos', 'l', 2.5, y=3.6, semente=0)
    s.encosta('gd_escudos', 'l', -1.4, y=3.6, semente=1)
    s.encosta('barril', 'l', -9.6)
    s.encosta('pesca_remos', 'l', -5.4, y=0.0, folga=0.002, semente=1)
    for x, z in ((-2.6, -7.8), (2.6, -3.2), (-2.6, 1.4), (2.6, 6.0)): s.poe('com_pendente', x, z, 0, y=6.04, semente=0, livre='pendurado na viga do salão', cor='TorchGlow', alcance=11.0, forca=2.2)
    for z in (-6, 0, 6): s.luz(0, 4.6, z, 'TorchGlow', 11, 1.8)
    s.caixa_saque('ferramentas', 'l', 5.9)
    s.caixa_saque('castelo', 'n', -4.6)
    s.saque(-3.0, -7.0, 'Tools')
    s.saque(4.6, -7.4, 'Garage')
    s.saque(-3.6, 8.8, 'General')
    s.posto(-4.4, 7.4, 180, 'guarda')
    s.posto(4.4, -8.6, 180, 'guarda')

    def carreira(b):
        pontos = [(-10.9, 0.13)] + [(z - 12, kitMar.areia(38, z) + 0.12) for z in (0, -2.6, -6.4, -10.4, -15)]
        trilho = lambda z: next((y0 + (y1 - y0) * (z - z0) / (z1 - z0) for (z0, y0), (z1, y1) in zip(pontos, pontos[1:]) if z >= z1), pontos[-1][1])
        for x in (-1.3, 1.3):
            for (z0, y0), (z1, y1) in zip(pontos, pontos[1:]): b.k.tube((x, y0, z0), (x, y1, z1), 0.13, None, 4, 'WoodDark', twist=math.pi / 4)
        for q in range(8):
            z = -12.4 - q * 1.9
            b.k.tube((-2.0, trilho(z) + 0.1, z), (2.0, trilho(z) + 0.1, z), 0.1, None, 7, 'LogLight')
    depois(c, carreira)


def igrejinha(o):
    c = o.corpo('igreja', 28.0, 38.0, -90, 0, fora=[(0.6, 'fundacao'), (None, 'tabua_branca')], te=0.4, moderno=True, cor_corte='WoodDark')
    s = c.sala('nave', -3.7, 3.7, -7.0, 3.4, 0.2, 4.6, piso='tabua', parede='dentro_capela', cobre=0)
    a = c.sala('atrio', -1.7, 1.7, 3.8, 6.4, 0.2, 3.2, piso='tabua', parede='dentro_capela', teto='PlankLight')
    c.massas.append(((-2.1, 2.1, 3.4, 6.8, 3.5, 8.8), 1))
    c.porta('atrio', 'fora', 'n', 0, 1.6, 2.6)
    c.porta('nave', 'atrio', 'n', 0, 1.6, 2.6)
    for z_ in (-4.6, -1.7, 1.2):
        for l in 'lo': c.janela('nave', l, z_, 1.1, 2.2, 1.3, 'vitral')
    c.telhado(-3.7, 3.7, -7.0, 3.4, 4.8, 4.4, 'z', 'escama', 0.55, tesouras=0, abas=(True, False))
    depois(c, lambda b: oitao(b, 0, 3.6, 0, 8.2, 4.8, 4.4, 0.4, 'tabua_branca', 'dentro_capela', (), 3))
    c.solido(-3.7, 3.7, -7.0, -4.9, 0.2, 0.38, 'PlankLight')
    for z_ in (-3.4, -0.2, 2.8): c.solido(-3.7, 3.7, z_ - 0.1, z_ + 0.1, 4.58, 4.8, 'WoodDark')
    pinta_portas(c, 'TimberRed', 'PlasterWhite')

    def torrinha(b):
        q = bloco('igreja_telha_torre')
        with q.frame(c.x, c.y0, c.z, c.yaw), q.frame(0, 0, 5.1, 0):
            for y0, y1, s_ in ((8.8, 9.0, 2.2),): q.k.tijolo(-s_, y0, -s_, s_, y1, s_, 'TimberRed')
            for i in (-1.25, 1.25):
                for d in (-1.25, 1.25): q.k.tijolo(i - 0.13, 9.0, d - 0.13, i + 0.13, 11.2, d + 0.13, 'PlasterWhite')
            for i in (-1.25, 1.25):
                q.k.tijolo(-1.25, 9.75, i - 0.05, 1.25, 9.85, i + 0.05, 'PlasterWhite')
                q.k.tijolo(i - 0.05, 9.75, -1.25, i + 0.05, 9.85, 1.25, 'PlasterWhite')
            q.k.tijolo(-1.45, 11.2, -1.45, 1.45, 11.4, 1.45, 'TimberRed')
            q.k.tijolo(-0.08, 11.02, -1.3, 0.08, 11.2, 1.3, 'WoodDark')
            q.k.torneia([(0.46, 9.95), (0.4, 10.06), (0.29, 10.4), (0.24, 10.75), (0.07, 10.92), (0.05, 11.04)], 'AgedGold', 16)
            q.k.tube((0, 10.3, 0), (0, 9.88, 0), 0.05, 0.06, 8, 'MetalDark')
            piramide(q, -1.35, 1.35, -1.35, 1.35, 11.4, 4.6, 'ardosia', 0.25)
            q.k.tijolo(-0.05, 15.7, -0.05, 0.05, 17.2, 0.05, 'AgedGold')
            q.k.tijolo(-0.4, 16.6, -0.045, 0.4, 16.7, 0.045, 'AgedGold')
            q.solido(-1.4, 8.8, -1.4, 1.4, 14.0, 1.4)
    depois(c, torrinha)
    s.poe('altar', 0, -5.9, 0, y=0.18)
    for x_ in (-2.6, 2.6): s.poe('castical_alto', x_, -5.9, 0, y=0.18)
    for z_ in (-2.6, -1.0, 0.6):
        for x_ in (-2.25, 2.25): s.poe('banco_capela', x_, z_, 180)
    s.poe('tapete_corredor', 0, -1.6, 0)
    for z_ in (-3.4, 2.4): s.luz(0, 3.6, z_, 'TorchGlow', 9, 1.9)
    for z_ in (-3.15, -0.25):
        for l in 'lo': s.encosta('lanterna_parede', l, z_, y=1.9, alcance=4.5, forca=0.7)
    s.caixa_saque('vila', 'l', 2.5)
    s.saque(1.2, 2.2, 'Church')
    s.saque(0, -4.2, 'Church')
    a.luz(0, 2.4, 5.1, 'TorchGlow', 5, 1.3)
    a.encosta('lanterna_parede', 'l', 5.1, y=1.8, alcance=4, forca=0.6)


def capitao(o):
    c = o.corpo('capitao', -14.6, 36.0, 90, 0, fora=[(0.6, 'fundacao'), (None, 'tabua_vermelha')], te=0.4, moderno=True, cor_corte='WoodDark')
    s = c.sala('sala', -5.4, 1.4, -4.4, 3.4, 0.2, 3.0, piso='tabua', parede='dentro_vinho', teto='PlankLight', vigas='z')
    e = c.sala('entrada', 1.75, 5.2, 0.75, 3.4, 0.2, 3.0, piso='tabua', parede='dentro_vinho', teto='PlankLight')
    q = c.sala('quarto', 1.75, 5.2, -4.4, 0.4, 0.2, 3.0, piso='tabua', parede='dentro_azul', teto='PlankLight')
    c.porta('entrada', 'fora', 'n', 3.5, 1.3, 2.5)
    c.porta('sala', 'entrada', 'l', 2.1, 1.3, 2.5)
    c.porta('quarto', 'sala', 'o', -0.95, 1.3, 2.5)
    c.porta('sala', 'fora', 's', -3.8, 1.3, 2.5)
    for u in (-3.6, -0.6): c.janela('sala', 'n', u, 1.7, 1.4)
    c.janela('quarto', 's', 3.5, 1.6, 1.3)
    c.janela('quarto', 'l', -2.6, 1.5, 1.3)
    c.janela('sala', 's', -0.9, 1.7, 1.3)
    c.telhado(-5.4, 5.2, -4.4, 3.4, 3.7, 3.4, 'x', 'grama', 0.6)
    pinta_portas(c, 'TrinitDark', 'PlasterWhite')
    s.lareira('o', -0.4, ate=8.2)
    s.poe('poltrona', -3.3, 1.2, -140)
    s.poe('poltrona', -3.3, -1.9, -40)
    s.poe('com_tapete', -2.6, -0.4, 90, semente=1)
    mesa = s.poe('mesa_cartas', -0.5, 0.9, 90)
    s.encosta('globo', 's', 0.8)
    s.encosta('estante_livros', 'l', -2.9)
    s.encosta('mato_trofeu', 'o', 2.4, y=1.6, semente=2)
    s.encosta('quadro_c', 'o', -3.0, y=1.4)
    pendentes(s, ((-0.8, -2.2), (-2.6, 2.4)))
    s.caixa_saque('vila', 'n', -2.1)
    s.saque(-2.0, -3.2, 'Living')
    s.saque(-4.4, 2.6, 'Hunting')
    e.encosta('gd_casacos', 'l', 2.05, folga=0.002, semente=0)
    lustra(e, ((3.4, 2.0),), alcance=5, forca=1.3)
    q.encosta('cama_casal_cidade', 's', 4.25, semente=1)
    q.encosta('arca', 's', 2.55)
    q.encosta('armario', 'l', -0.4)
    lustra(q, ((3.2, -2.4),), forca=1.4)
    q.saque(2.9, -1.6, 'Bedroom')
    o.poe('gd_harpao', -7.2, 41.4, 40)


def baleeira(o):
    c = o.corpo('baleeira', -41.0, 1.0, 240, 0.1, fora=[(0.9, 'casco_verm'), (1.0, 'casco_faixa'), (3.3, 'casco_negro'), (None, 'tabua_branca')], te=0.3, moderno=True, alto=True, cor_corte='WoodDark')
    p = c.sala('porao', -6.4, 6.4, -2.3, 2.3, 0.12, 2.9, piso='tabua', parede='ripa_crua', teto='WoodDark', laje=0.4, cobre=0.0)
    d = c.sala('conves', -6.7, 6.7, -2.6, 2.6, 3.42, ceu=True, piso='deque_molhado', laje=0.4)
    c.abre('porao', 'fora', 's', 3.4, 2.0, 2.5, 'vao')
    c.escada('porao', 'conves', 1.6, 1.45, 'o', 1.5, material='madeira')
    c.janela('porao', 's', -4.6, 0.7, 0.7, 1.7, 'vigia')
    c.janela('porao', 'n', 4.4, 0.7, 0.7, 1.7, 'vigia')

    def bojo(b):
        k = b.k
        niveis = ((-1.9, 0.12, 0.72, 'TimberRedDark'), (-0.6, 0.66, 0.84, 'TimberRedDark'), (0.9, 0.9, 0.93, 'TimberRed'), (1.0, 0.91, 0.935, 'EyeWhite'), (3.42, 1.0, 1.0, 'Soot'), (4.25, 1.05, 1.04, 'Soot'))
        for s_, comp, exp in ((1, 6.2, 1.8), (-1, 3.6, 3.2)):
            n = 9
            ts = [1 - (1 - i / n) ** 1.3 for i in range(n + 1)]
            pt = lambda t, y, r, cx, lado, menos=0.0: (s_ * (6.7 + (comp * cx + (0.35 * max(0, y - 3.4) if s_ > 0 else 0)) * t), y + 0.55 * t * t * (1 if y > 3 else 0.3), lado * max(0.0, 2.6 * (r + (1 - r) * (1 - t)) * (1 - t ** exp) - menos))
            for lado in (-1, 1):
                for (y0, r0, c0, _), (y1, r1, c1, cor) in zip(niveis, niveis[1:]):
                    for t0, t1 in zip(ts, ts[1:]):
                        q = [pt(t0, y0, r0, c0, lado), pt(t1, y0, r0, c0, lado), pt(t1, y1, r1, c1, lado), pt(t0, y1, r1, c1, lado)]
                        k.quad(*(q if lado * s_ > 0 else q[::-1]), cor)
                for t0, t1 in zip(ts, ts[1:]):
                    q = [pt(t0, 3.42, 1.0, 1.0, lado, 0.16), pt(t1, 3.42, 1.0, 1.0, lado, 0.16), pt(t1, 4.25, 1.05, 1.04, lado, 0.16), pt(t0, 4.25, 1.05, 1.04, lado, 0.16)]
                    k.quad(*(q[::-1] if lado * s_ > 0 else q), 'PlasterWhite')
                    q = [pt(t0, 4.25, 1.05, 1.04, lado, 0.2), pt(t1, 4.25, 1.05, 1.04, lado, 0.2), pt(t1, 4.25, 1.05, 1.04, lado, -0.04), pt(t0, 4.25, 1.05, 1.04, lado, -0.04)]
                    alto = [(x, y + 0.07, z) for x, y, z in q]
                    k.quad(*(alto[::-1] if lado * s_ > 0 else alto), 'WoodLight')
                    k.quad(*(q if lado * s_ > 0 else q[::-1]), 'WoodLight')
                    for i, j in ((0, 1), (3, 2)):
                        f = [q[i], q[j], alto[j], alto[i]]
                        k.quad(*(f if (i == 3) == (lado * s_ > 0) else f[::-1]), 'WoodLight')
                    b.casco([pt(t, y, 1.0, 1.0, lado, m) for t in (t0, t1) for y in (3.0, 4.25) for m in (0.0, 0.2)])
            for t0, t1 in zip(ts, ts[1:]):
                q = [pt(t0, 3.42, 1.0, 1.0, -1, 0.1), pt(t1, 3.42, 1.0, 1.0, -1, 0.1), pt(t1, 3.42, 1.0, 1.0, 1, 0.1), pt(t0, 3.42, 1.0, 1.0, 1, 0.1)]
                k.quad(*(q[::-1] if s_ > 0 else q), 'PlankLight')
                b.casco([(x, y - g, z) for x, y, z in q for g in (0, 0.3)])
            for t0, t1 in ((ts[i], ts[i + 3]) for i in (0, 3, 6)): b.casco([pt(t, y, r, cx, lado) for t in (t0, t1) for y, r, cx in ((-1.9, 0.2, 0.72), (0.9, 0.9, 0.93), (3.3, 1.0, 1.0)) for lado in (-1, 1)])
        roda = [(6.7 + 6.2 * 0.72 + 0.02, -1.9 + 0.165, 0), (6.7 + 6.2 * 0.84, -0.44, 0), (6.7 + 6.2 * 0.93, 1.07, 0), (6.7 + 6.2, 3.97, 0), (6.7 + 6.2 * 1.04 + 0.3, 4.95, 0)]
        for a, q in zip(roda, roda[1:]): k.tube(a, q, 0.12, None, 8, 'WoodDark')
        for z in (-1, 1):
            for x0, x1 in ((-6.75, 6.75),):
                k.tijolo(x0, 3.42, z * 2.62 - 0.07, x1, 4.25, z * 2.62 + 0.07, 'Soot')
                k.tijolo(x0, 4.25, z * 2.62 - 0.12, x1, 4.32, z * 2.62 + 0.12, 'WoodLight')
                k.tijolo(x0, 3.42, z * 2.535 - 0.015, x1, 4.25, z * 2.535 + 0.015, 'PlasterWhite')
                b.solido(x0, 3.42, z * 2.62 - 0.1, x1, 4.3, z * 2.62 + 0.07)
        k.tijolo(-6.72, -1.9, -2.6, 6.72, -0.27, 2.6, 'TimberRedDark')
        b.solido(-6.7, -1.9, -2.6, 6.7, -0.29, 2.6)
        with b.frame(-4.3, 3.42, 0):
            for x0, x1, y0, y1, cor in ((-1.9, 1.7, 0, 2.3, 'PlasterWhite'),):
                k.tijolo(x0, y0, -1.35, x1, y1, 1.35, cor, sem='b')
                b.solido(x0, y0, -1.35, x1, y1, 1.35)
            k.tijolo(-2.1, 2.3, -1.55, 1.95, 2.46, 1.55, 'TimberRed')
            for z in (-0.75, 0.0, 0.75): k.tijolo(1.7, 1.15, z - 0.28, 1.74, 1.85, z + 0.28, 'CharLens')
            for z in (-1, 1):
                for x in (-1.1, 0.6): k.tijolo(x - 0.35, 1.15, z * 1.35 - 0.02, x + 0.35, 1.85, z * 1.35 + 0.02, 'CharLens')
            k.torneia([(0.52, 2.4), (0.5, 4.6), (0.56, 4.62), (0.56, 4.8), (0.4, 4.82), (0.38, 4.4)], 'Soot', 18, (-0.9, 0, 0))
            k.torneia([(0.515, 3.6), (0.525, 3.62), (0.52, 4.1), (0.505, 4.12)], 'TimberRed', 18, (-0.9, 0, 0))
        k.tube((3.2, 3.42, 0), (3.2, 10.2, 0), 0.16, 0.09, 12, 'WoodLight')
        k.torneia([(0.02, 7.9), (0.5, 7.9), (0.56, 7.95), (0.6, 8.9), (0.52, 8.9), (0.48, 8.0), (0.02, 8.0)], 'WoodLight', 14, (3.2, 0, 0))
        for z in (-2.6, 2.6):
            for x in (1.6, 4.6):
                k.tijolo(x - 0.06, 4.3, z - 0.05, x + 0.06, 4.52, z + 0.05, 'WoodDark')
                b.d.tube((x, 4.48, z), (3.2, 9.6, 0), 0.022, None, 5, 'Rope')
        b.d.tube((13.3, 4.9, 0), (3.2, 9.9, 0), 0.025, None, 5, 'MetalDark')
        b.d.tube((-5.9, 5.86, 0), (3.2, 9.9, 0), 0.025, None, 5, 'MetalDark')
        b.solido(3.04, 3.42, -0.16, 3.36, 9, 0.16)
        rng = random.Random(41)
        for lado, x in ((-1, 2.4), (1, 4.4)):
            y = 0.02
            while y < 2.55:
                h = rng.uniform(0.24, 0.62)
                y1, sai, dobra = min(2.68, y + h), rng.uniform(0.3, 0.62), rng.uniform(0.08, 0.34)
                base, ponta = x + lado * 0.03, x + lado * (0.05 + sai)
                cor = 'TimberRed' if y1 < 0.95 else 'Soot'
                meio = [(base + lado * rng.uniform(0.0, 0.05), y + rng.uniform(0.02, 0.07), -2.63 - dobra), (ponta, y, -2.58), (ponta, y1 - 0.015, -2.58), (base + lado * rng.uniform(0.02, 0.12), y1 - rng.uniform(0.03, 0.12), -2.63 - dobra * rng.uniform(0.5, 1.2))]
                placa(k, meio if lado > 0 else meio[::-1], 0.03, cor)
                y = y1
            for q in range(5):
                y, sobe, comp = 0.18 + q * 0.52 + rng.uniform(-0.06, 0.06), rng.uniform(-0.05, 0.05), rng.uniform(0.28, 0.5)
                k.tube((x + lado * comp, y, -2.64), (x + lado * 0.03, y + sobe, -2.645 - rng.uniform(0.0, 0.05)), 0.075, 0.03, 4, ('WoodDark', 'BarkDark')[q % 2], twist=math.pi / 4)
        for x0, x1, desce in ((2.28, 3.2, 0.12), (3.25, 4.5, 0.16)): placa(k, [(x0, 2.6, -2.62), (x0 + 0.1, 2.6 - desce * 0.3, -2.8), (x1 - 0.14, 2.6 - desce * 0.3, -2.84), (x1, 2.6, -2.62), (x1, 2.9, -2.57), (x0, 2.9, -2.57)], 0.03, 'Soot')
    depois(c, bojo)
    m = c.mundo(9.0, 3.49, 0)
    o.ponta_livre(-40.72, 2.67, 6.31)
    o.excecao('CAMINHO', -39.9, -0.1, 5.1, 1.0, 'a trilha acaba na boca do casco e o piso seguinte é o do porão')
    o.poe('gd_harpao', m[0], m[2], 330, y=m[1], livre='na proa da baleeira, convés desenhado à mão')
    p.poe('cama_palha', -5.2, -1.7, 90)
    p.encosta('barril', 'l', 1.6)
    p.encosta('barril', 'l', 0.8)
    p.encosta('rede_pilha', 'n', 4.6, semente=0)
    mesa = p.poe('mesa_pequena', -1.9, -1.9)
    posta(o, mesa, (('lampiao', 0.0, 0.0),))
    p.poe('banqueta', -1.9, -1.25)
    p.encosta('caixote', 's', 0.6)
    for x in (-3.6, 0.4, 4.6): p.teto('lampada_porao', x, -0.8, cor='TorchGlow', alcance=6.5, forca=1.5)
    p.caixa_saque('castelo', 'o', 0.9)
    p.caixa_saque('ferramentas', 's', -3.3)
    p.saque(-3.4, -0.6, 'Hunting')
    p.saque(3.6, 0.4, 'Fishing')
    p.posto(-1.0, -0.8, 90, 'guarda')
    d.saque(0.4, -1.4, 'Fishing')
    d.luz(1.0, 2.4, 0, 'TorchGlow', 9, 1.5)
    d.poe('caixote', 5.6, -1.7, 10)


def gelos(o):
    def placa():
        b = bloco('gelo_banquisa')
        fx, fz, rx, rz = furo
        n = 16
        aro = [(fx + math.copysign(abs(math.sin(math.tau * i / n)) ** 0.6, math.sin(math.tau * i / n)) * rx * (1 + 0.05 * math.sin(i * 2.3)), fz + math.copysign(abs(math.cos(math.tau * i / n)) ** 0.6, math.cos(math.tau * i / n)) * rz * (1 + 0.03 * math.sin(i * 2.3))) for i in range(n)]
        cx, cz = sum(q[0] for q in gelo) / len(gelo), sum(q[1] for q in gelo) / len(gelo)
        topo = lambda x, z: -1.86 + 0.02 * math.sin(x * 1.7 + z)
        fora = []
        for a, c in zip(gelo, gelo[1:] + gelo[:1]): fora += [(a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t) for t in (0, 0.5)]
        tris = tessellate_polygon([[Vector((*q, 0)) for q in fora], [Vector((*q, 0)) for q in aro]])
        todos = fora + aro
        for t in tris:
            q = [(todos[i][0], topo(*todos[i]), todos[i][1]) for i in t]
            if (Vector(q[1]) - Vector(q[0])).cross(Vector(q[2]) - Vector(q[0])).y < 0: q = q[::-1]
            b.k.tri(*q, 'Snow')
        def lateral(p, dentro, cores, fundo):
            meio = (sum(q[0] for q in p) / len(p), sum(q[1] for q in p) / len(p))
            for a, c in zip(p, p[1:] + p[:1]):
                for (y0, s0), (y1, s1), cor in zip(((None, 1), (-2.05, 1), (-2.6, 0.985)), ((-2.05, 1), (-2.6, 0.985), (fundo, 0.95)), cores):
                    e = lambda q, s: (meio[0] + (q[0] - meio[0]) * (s if not dentro else 2 - s), meio[1] + (q[1] - meio[1]) * (s if not dentro else 2 - s))
                    A, C, D, E = e(a, s0), e(c, s0), e(c, s1), e(a, s1)
                    q = [(A[0], topo(*a) if y0 is None else y0, A[1]), (C[0], topo(*c) if y0 is None else y0, C[1]), (D[0], y1, D[1]), (E[0], y1, E[1])]
                    n_ = (Vector(q[1]) - Vector(q[0])).cross(Vector(q[2]) - Vector(q[0]))
                    para = Vector((A[0] - meio[0], 0, A[1] - meio[1])) * (-1 if dentro else 1)
                    b.k.quad(*(q if n_.dot(para) > 0 else q[::-1]), cor)
        lateral(fora, False, ('Frost', 'GlacierIce', 'GlacierBlue'), -6.4)
        lateral(aro, True, ('Frost', 'GlacierIce', 'GlacierBlue'), -6.4)
        def bloco_(x0, x1, z0, z1): b.solido(x0, -6.6, z0, x1, -1.86, z1)
        bloco_(-15.0, -7.95, -23.4, -16.2)
        bloco_(-14.8, fx - rx, -29.8, -23.4)
        bloco_(fx + rx, -7.6, -29.8, -23.4)
        bloco_(fx - rx, fx + rx, fz + rz - 0.05, -23.4)
        bloco_(fx - rx, fx + rx, -30.8, fz - rz)
        bloco_(-13.4, -9.2, -16.2, -14.2)
        bloco_(-13.2, -9.4, -31.0, -29.8)
        for q, y in enumerate((-2.18, -2.5, -2.84, -3.18)):
            z1, z0 = fz + rz + 0.1, fz + rz - 0.5 * (q + 1)
            b.k.tijolo(fx - 1.16 + 0.03 * q, -6.4, z0, fx + 1.16 - 0.03 * q, y, z1 if q == 0 else z0 + 0.52, ('Frost', 'GlacierIce')[q % 2])
            b.solido(fx - 1.2, -6.6, z0, fx + 1.2, y, z1)
        for s_ in (-1, 1):
            x = fx + s_ * 1.45
            for z in (fz + rz + 0.25, fz + rz - 1.5):
                b.k.tube((x, -2.1, z), (x, -0.9, z), 0.06, 0.05, 8, 'LogLight')
                b.solido(x - 0.05, -1.86, z - 0.05, x + 0.05, -0.9, z + 0.05)
            b.d.tube((x, -1.0, fz + rz + 0.25), (x, -1.0, fz + rz - 1.5), 0.028, None, 7, 'Rope')
    o.depois.append(placa)

    def soltos():
        b = bloco('verde_gelo')
        rng = random.Random(88)
        livre = [(x, z, r) for x, z, r in ((-13.2, -38.0, 5.2), (13.4, -20.0, 5.4), (8.0, -42.0, 5.0), (0, -24, 6.5), (4.6, -16.0, 3.4), (-2.6, -13.0, 3.0), (9, -11, 3.4), (-9, -11, 3.4))]
        fora = [(-51, -8, -8, -30), (33, 50, -40, -12), (-32, 34, -54, -46), (-14, 14, -50, -11)]
        postos = []
        for x0, x1, z0, z1 in fora:
            for _ in range(26 if x1 - x0 > 40 or x0 == -14 else 18):
                x, z, r = rng.uniform(x0, x1), rng.uniform(*sorted((z0, z1))), rng.choice((0.5, 0.8, 1.1, 1.6, 2.2))
                if any(math.hypot(x - a, z - c) < r + d + 0.4 for a, c, d in livre + postos): continue
                if math.hypot(x, z) + r > 54.5 or kitMar.leito(x, z) > -2.9 or any(math.hypot(x - a, z - c) < r + 0.4 for a, c in o.fincadas) or -32.5 < x < -15 and -53 < z < -8 or 10 < x < 33 and -52 < z < -4 or -15.4 < x < -7 and -32 < z < -13: continue
                postos.append((x, z, r))
                n = rng.randrange(6, 9)
                f = [rng.uniform(0.78, 1.15) for _ in range(n)]
                g = rng.uniform(0, 6)
                anel = lambda e, y: [(x + math.sin(g + math.tau * i / n) * r * f[i] * e, y, z + math.cos(g + math.tau * i / n) * r * f[i] * e) for i in range(n)]
                linhas = [anel(0.8, marY - 0.35), anel(1.0, marY - 0.02), anel(1.0, marY + 0.09), anel(0.9, marY + 0.16)]
                b.k.pol(linhas[3], 'Snow')
                b.k.pol(linhas[0][::-1], 'GlacierBlue')
                for (l0, l1), cor in zip(zip(linhas, linhas[1:]), ('GlacierIce', 'Frost', 'Snow')):
                    for i in range(n): b.k.quad(l0[i], l0[(i + 1) % n], l1[(i + 1) % n], l1[i], cor)
        for q in range(46):
            x = rng.uniform(-49, 49)
            z = rng.uniform(-12.6, -9.8)
            y = kitMar.areia(x, z)
            if -1.0 < abs(x) - 17 < 14 or any(math.hypot(x - a, z - c) < 1.6 for a, c in o.fincadas) or abs(x) < 20 and z > -10.4: continue
            r = rng.uniform(0.3, 0.8)
            b.k.blob((x, max(y, marY - 0.1) + 0.05, z), (r, r * 0.32, r * 0.8), rng.choice(('GlacierIce', 'Frost', 'Snow')), 1, 0.22, q)
    o.depois.append(soltos)


def praiaFria(o):
    def faz():
        xs, zs = [-50.0 + 2.5 * i for i in range(41)], [z for z, _ in kitMar.perfilPraia]
        zs = sorted({*zs, -1.7, -4.5, -8.4, -12.9}, reverse=True)
        for x0, x1 in zip(xs, xs[1:]):
            for z0, z1 in zip(zs, zs[1:]):
                b = bloco('praia_%d_%d' % (round(x0 / 30), round(z0 / 30)))
                p = [(x, kitMar.areia(x, z), z) for x, z in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))]
                meio = (p[0][1] + p[2][1]) / 2 + 0.22 * math.sin(x0 * 0.7) * math.cos(z0 + x0 * 0.3)
                b.k.quad(*p, 'Snow' if meio > -0.9 else 'Gravel' if meio > -1.9 else 'SlateDark')
        for x0, x1 in zip(range(-50, 50, 10), range(-40, 60, 10)):
            for z0, z1 in zip([z for z, _ in kitMar.perfilPraia], [z for z, _ in kitMar.perfilPraia][1:]): bloco('praia_%d_%d' % (round(x0 / 30), round(z0 / 30))).casco([(x, kitMar.areia(x, z) - d, z) for x in (x0, x1) for z in (z0, z1) for d in (0, 1.2)])
    o.depois.append(faz)


def cais(o):
    for x, w in ((0, 4.0), (-17, 3.0), (17, 3.0)): rampa(o, x, w)
    trecho(o, (-18.5, -7.5), (18.5, -7.5), 3.0, deque)
    o.depois.append(lambda: [caixote(lugar(x, -7.5), x - 6.1, x + 6.1, -8.9, -6.1, 0.155, 0.155, -2.5) for x in (-12.2, 0, 12.2)])
    trecho(o, (-17, -9), (-17, -42), 3.0, deque)
    trecho(o, (17, -9), (17, -36.4), 3.0, deque)
    trecho(o, (-18.5, -23.5), (-27.0, -23.5), 2.4, deque)
    escada_mar(o, -27.0, -23.5, -90, deque, 1.8)
    for x, z, yaw in ((-9, -9, 180), (9, -9, 180), (-15.5, -36.0, 90), (-18.5, -39.4, -90), (15.5, -31.0, -90), (18.5, -24.6, 90)): escada_mar(o, x, z, yaw, deque, 1.8)
    for pts in ([(-15.6, -9.2), (-15.6, -13.5)], [(-15.6, -29.0), (-15.6, -34.9)], [(-15.6, -37.1), (-15.6, -41.9)], [(15.6, -9.2), (15.6, -16.6)], [(15.6, -23.4), (15.6, -29.9)], [(-1.3, -9.2), (-1.3, -18.9)], [(1.3, -9.2), (1.3, -18.9)], [(-7.9, -8.9), (-1.6, -8.9)], [(1.6, -8.9), (7.9, -8.9)], [(-15.4, -8.9), (-10.1, -8.9)], [(10.1, -8.9), (15.4, -8.9)], [(-18.6, -22.4), (-26.9, -22.4)], [(-18.6, -24.6), (-26.9, -24.6)], [(-18.4, -40.5), (-18.4, -41.9)]): beiraDeque(o, pts, deque)
    for x, z, g in ((-1.75, -5.4, 90), (1.75, -1.0, -90), (-18.2, -9.6, 90), (-15.7, -20.4, -90), (-15.7, -28.6, -90), (-18.2, -38.0, 90), (15.7, -12.6, 90), (15.7, -23.0, 90), (15.7, -27.6, 90), (18.2, -24.0, -90), (-8.0, -6.2, 180), (8.0, -6.2, 180), (-1.2, -10.4, 90)): lanterna(o, x, z, deque if z < -5.9 else 0.45 if z < -5 else 0.2, g)
    for a, c in (((-15.6, 4.2, -9.4), (1.32, 4.6, -9.25)), ((1.32, 4.6, -9.25), (15.6, 4.2, -9.4)), ((1.32, 4.6, -9.25), (0, 5.8, -20.2))): colar(o, a, c, 0.8)
    for x, z, h in ((-15.6, -9.4, 3.8), (15.6, -9.4, 3.8)): mastro(o, x, z, deque, h)
    mastro(o, 1.32, -9.25, deque, 4.2)
    for nome, x, z, g in (('pesca_covo', -16.0, -26.0, 0), ('armadilha_lagosta', 17.9, -23.0, 0), ('pesca_caixa_isopor', 13.4, -6.7, 0), ('barril', -13.4, -6.5, 0), ('gd_treno', -5.6, -6.8, 90)): o.poe(nome, x, z, g, y=deque)
    o.ponto(None, 'saque', 'Fishing', -11.2, deque, -7.4, 0, 0.6)
    o.ponto(None, 'saque', 'Fishing', 11.2, deque, -7.4, 0, 0.6)
    o.ponto(None, 'gancho', 'entrega', -12.0, deque, -45.0, 0)
    o.posto(-17, -27, 0, 'guarda', y=deque)
    o.posto(4.0, -7.6, 0, 'guarda', y=deque)
    o.posto(17, -33.5, 0, 'capanga', y=deque)


def barcos(o):
    for nome, x, z, g, y, i in (('barco_pesca', 13.3, -20.0, 0, 0.75, 0), ('barco_pesca', -13.2, -38.0, 180, 0.75, 2), ('bote', -2.9, -14.4, 6, 0.25, 0), ('bote', 14.2, -33.6, 0, 0.25, 1), ('bl_lancha', 6.4, -43.2, 0, 0.55, 0), ('boia_mar', 0, -52.5, 0, 0.45, 0), ('boia_mar', 27.5, -45.5, 0, 0.45, 1)):
        o.poe(nome, x, z, g, y=marY - y, semente=i, livre='na água, fora de qualquer piso')
    for nome, x, z, g, y, lacos in (('barco_pesca', 13.3, -20.0, 0, 0.75, ((0, 15.6, deque, -16.7), (2, 15.6, deque, -23.3))), ('barco_pesca', -13.2, -38.0, 180, 0.75, ((0, -15.6, deque, -41.4), (2, -15.6, deque, -34.8))), ('bote', -2.9, -14.4, 6, 0.25, ((0, -1.3, deque, -11.7),)), ('bote', 14.2, -33.6, 0, 0.25, ((0, 15.6, deque, -30.0),))):
        amarra_barco(o, nome, x, marY - y, z, g, [(q, (a, b, c), 0.062, 0.62) for q, a, b, c in lacos], marY, 0.3)
    for z in (-40.6, -45.8): o.poe('p_amarrador', 8.35, z, 90, y=deque + 0.12)
    amarra_barco(o, 'bl_lancha', 6.4, marY - 0.55, -43.2, 0, [(0, (8.35, deque + 0.12, -40.6)), (2, (8.35, deque + 0.12, -45.8))], marY)


def assenta(b, pts, meio, larg=1.1, alto=0.34, semente=1, vaos=(), dist=-0.3):
    solo = lambda x, z: 0.0 if z > 0.25 else kitMar.areia(x, z)
    (x0, z0), (x1, z1) = pts[0], pts[1]
    fora = (z1 - z0) * ((x0 + x1) / 2 - meio[0]) - (x1 - x0) * ((z0 + z1) / 2 - meio[1])
    beira_neve(b, [(x, 0, z) for x, z in pts], dist, larg, alto, (1 if fora > 0 else -1,), semente, solo, vaos, 0.7)


def pesDasCasas(o):
    b = bloco('verde_neve_pe')
    igreja, barcos_, dono = (28.0, 38.0), (41.0, 12.0), (-15.0, 36.0)
    assenta(b, [(24.0, 42.1), (35.4, 42.1)], igreja, 1.2, 0.42, 21)
    assenta(b, [(24.0, 33.9), (35.4, 33.9)], igreja, 1.0, 0.34, 22, ((24.0, 33.4, 1.4),))
    assenta(b, [(35.4, 33.9), (35.4, 42.1)], igreja, 1.3, 0.5, 23)
    assenta(b, [(34.4, 1.6), (34.4, 22.8)], barcos_, 1.0, 0.36, 24, ((34.0, 19.4, 2.0), (33.8, 15.6, 1.0), (33.4, 9.4, 2.0)))
    assenta(b, [(47.6, 1.6), (47.6, 22.8)], barcos_, 1.3, 0.5, 25, ((48.4, 16.0, 1.4),))
    assenta(b, [(34.4, 22.8), (47.6, 22.8)], barcos_, 1.1, 0.42, 26, ((44.9, 23.4, 2.0),))
    assenta(b, [(-19.4, 30.4), (-19.4, 41.8)], dono, 1.1, 0.4, 27, ((-19.9, 39.8, 1.5), (-19.8, 34.4, 1.0)))
    assenta(b, [(-19.4, 41.8), (-10.8, 41.8)], dono, 1.2, 0.45, 28, ((-15.0, 42.4, 1.1),))
    assenta(b, [(-19.4, 30.4), (-10.8, 30.4)], dono, 1.0, 0.36, 29)
    assenta(b, [(-10.8, 30.4), (-10.8, 41.8)], dono, 0.9, 0.3, 30, ((-10.2, 32.5, 1.6),))
    nau = next(c for c in o.corpos if c.nome == 'baleeira')
    for lado in (-1, 1):
        linha = [nau.mundo(x, 0, lado * w) for x, w in ((-9.9, 0.9), (-8.6, 1.9), (-6.7, 2.45), (0.0, 2.6), (6.7, 2.45), (9.0, 1.75), (11.0, 0.7), (11.8, 0.15))]
        assenta(b, [(p[0], p[2]) for p in linha], (nau.x, nau.z), 2.0, 0.85, 31 + lado, ((-39.4, 5.9, 2.2),), -0.45)
    rng = random.Random(52)
    for q in range(26):
        x, lado = rng.uniform(-9.5, 10.5), rng.choice((-1, 1))
        p = nau.mundo(x, 0, lado * (2.9 + rng.uniform(0.0, 1.5)))
        if math.hypot(p[0] + 39.4, p[2] - 5.9) < 2.6: continue
        t = rng.uniform(0.18, 0.5)
        chao_ = 0.0 if p[2] > 0.25 else kitMar.areia(p[0], p[2])
        b.k.blob((p[0], chao_ + t * 0.2, p[2]), (t, t * 0.7, t * 0.85), rng.choice(('RockMid', 'SlateDark', 'TundraRock')), 1, 0.16, q)
    assenta(b, [(28.5, -1.0), (31.5, -1.0)], (30.0, -2.5), 1.0, 0.45, 41)


def terraFria(o):
    chao = Chao(o)
    chao.rua([(0, 54), (0, 34), (0, 14)], 6, 'estrada_terra', raio=3.0, nome='rua da vila')
    chao.portao(0, 54, 0, 6)
    chao.praca((0, 13.0, 7.6), 'laje_rasa', nome='largo do fogo')
    chao.praca((-20.0, 20.0, -0.05, 3.4), 'estrada_terra', raio=1.6, nome='orla')
    chao.trilha([(0, 7), (0, 2)], 4.0, 'estrada_terra', nome='descida do cais')
    chao.trilha([(5, 11), (17, 9), (28, 14), (31, 19.4), (34.3, 19.4)], 2.8, 'estrada_terra', curva=5, solta=(1,), nome='caminho do estaleiro')
    chao.trilha([(16, 3), (17, 9)], 2.4, 'estrada_terra', nome='atalho da fábrica')
    chao.trilha([(-5, 11), (-17, 8), (-30, 6.4), (-35.4, 8.1), (-40.35, 5.3)], 2.6, 'estrada_terra', curva=5, solta=(1,), nome='caminho da baleeira')
    chao.trilha([(-2, 24), (-12, 24), (-25, 24.6), (-33, 24.4), (-33, 30)], 2.4, 'estrada_terra', curva=3, ponta='redonda', solta=(1,), nome='caminho dos secadores')
    igreja = next(c for c in o.corpos if c.nome == 'igreja')
    dono = next(c for c in o.corpos if c.nome == 'capitao')
    chao.liga(igreja, 'atrio', 'n', 0)
    chao.liga(dono, 'entrada', 'n', 3.5)
    o.poe('gd_arco_baleia', 0, 46.5, 0, y=0.0)
    for z in (44.9, 48.1): o.ponto(None, 'luz', 'TorchGlow', 0, 3.9, z, 0, 7, 1.7, 1.5)
    o.poe('fogueira', 0, 13.0, 0)
    for x, z, g in ((0, 16.4, 180), (-3.3, 12.0, 80), (3.3, 12.0, -80)): o.poe('banco', x, z, g)
    o.poe('p_ancora', -7.0, 17.6, 150)
    for i, (x, z) in enumerate(((-46.0, 18.0), (-48.0, 33.5), (-43.6, 40.6), (-24.0, 48.6), (-30.4, 42.8), (14.6, 46.6), (40.8, 31.0), (39.8, 37.4), (47.4, 29.6), (16.6, 21.4), (-12.6, 20.4))): o.poe('gd_pinheiro', x, z, i * 67, semente=i % 3)
    o.poe('gd_boneco_neve', 6.6, 17.4, 205)
    for i, z in enumerate((19.0, 28.2, 32.3, 36.4)):
        o.poe('gd_secador', -29.0, z, 0, semente=i % 2)
        if i != 0: o.poe('gd_secador', -37.0, z, 0, semente=(i + 1) % 2)
    o.poe('gd_secador', -21.0, 15.4, 90, semente=0)
    o.poe('pesca_mesa_limpeza', -23.4, 20.4, 180)
    o.poe('gd_treno', -20.6, 27.2, 60, semente=1)
    o.poe('pilha_lenha', -10.6, 28.4, 0)
    o.poe('barco_virado', 22.4, 4.4, 70)
    o.poe('barco_virado', 26.8, 6.6, 95)
    o.poe('bote', -24.6, 2.4, 200, semente=2)
    for x, i in ((23.6, 0), (26.4, 1), (29.4, 0)): o.poe('tumulo_b' if i else 'tumulo_a', x, 46.0, 180)
    o.poe('pilha_lenha', -19.72, 34.4, -90)
    o.poe('ic_tabuas_pilha', 33.2, 9.4, 0, semente=1)
    o.poe('pilha_lenha', 34.05, 15.6, -90)
    o.poe('barco_virado', 48.6, 8.0, 4)
    o.poe('rede_pesca', 48.2, 16.0, 90)
    o.poe('banco', 24.0, 33.3, 180)
    o.poe('pesca_covo', -25.0, 29.4, 20, semente=1)
    o.poe('pesca_covo', -24.6, 31.4, 70, semente=0)
    veiculo(o, 'carro', 6.4, 30.0, 8)
    veiculo(o, 'carro', 6.8, 24.4, 4)
    for x, z, g in ((4.0, 42.0, -90), (-4.2, 28.8, 90), (4.0, 20.6, -90), (-14.0, 6.2, 0), (20.0, 12.2, 180), (-26.0, 27.2, 90)): o.poe('lz_poste', x, z, g)
    o.caixa(None, 'vila', 5.8, 8.8, -60, y=0.06)
    for tag, x, z in (('Market', -4.6, 8.8), ('Camp', 1.8, 15.6), ('Fishing', -25.6, 22.4), ('Fishing', -33.0, 30.0), ('Church', 18.6, 41.6), ('General', 8.6, 36.6)): o.ponto(None, 'saque', tag, x, 0.0, z, 0, 0.6)
    for x, z in ((-33.0, 25.0), (14.0, 24.0), (-10.0, 18.0), (34.0, 28.4)): o.posto(x, z, 0, 'guarda')

    def neves():
        b = bloco('verde_neve')
        solo = lambda x, z: -0.02
        beira_neve(b, [(0, 0, 53), (0, 0, 22)], 3.1, 1.2, 0.55, semente=4, vaos=((-3.8, 24, 2.4), (3.8, 38, 2.2), (-3.8, 32.5, 2.4), (4.4, 30, 2.6), (4.4, 24.4, 2.6), (0, 46.5, 5.6), (4, 42, 1), (-4, 32, 1), (4, 20.6, 1.2)))
        beira_neve(b, [(9, 0, 9.8), (17, 0, 9), (28, 0, 14)], 1.6, 0.9, 0.4, semente=5, vaos=((17, 7.4, 2.4), (20, 12.2, 1), (26.8, 6.6, 2.6)))
        beira_neve(b, [(-9, 0, 9.8), (-17, 0, 8), (-30, 0, 6.4)], 1.5, 0.9, 0.4, semente=6, vaos=((-14, 6.2, 1), (-21, 13.0, 3.2)))
        for x, z, r, h, q in ((-12.2, 4.6, 1.2, 0.5, 1), (12.6, 5.6, 1.5, 0.7, 2), (-40.4, 14.6, 2.2, 0.9, 3), (31.4, 3.0, 1.6, 0.8, 4), (33.0, 24.6, 1.4, 0.8, 5), (20.0, 34.2, 1.2, 0.6, 6), (36.4, 33.0, 1.8, 0.9, 7), (-20.8, 42.4, 1.6, 0.8, 8), (-44.6, 24.0, 2.0, 0.8, 9), (10.4, 45.6, 1.7, 0.8, 10), (-9.4, 47.6, 1.8, 0.8, 11), (48.8, 24.4, 1.5, 0.7, 12)): monte_neve(b, x, 0, z, r, h, q)
    o.depois.append(neves)
    o.depois.append(lambda: pesDasCasas(o))


def vila_geada():
    o = Vila('vila_geada', 'TUNDRA/', 'Vila Geada')
    o.agua, o.alcance, o.chao = marY, 62.0, kitMar.leito
    praiaFria(o)
    casaVermelha(o)
    casaAmarela(o)
    cafe(o)
    fabrica(o)
    armazem_(o)
    sauna(o)
    farolete(o)
    casaDeBarcos(o)
    igrejinha(o)
    capitao(o)
    baleeira(o)
    cais(o)
    barcos(o)
    terraFria(o)
    gelos(o)
    neva(o, 0.28, 0.6, 0.0, comp=0.42)
    sitio(o, 'nivelado', 54, 14)
    mar(o, 2.0, 104, 4, marY, 180)
    ronda(o, *[(0, 0.05, z) for z in range(50, 3, -9)], (0, 0.3, -4), (-9, 0.5, -7.5), (-17, 0.5, -18), (-17, 0.5, -34), (9, 0.5, -7.5), (17, 0.5, -20), (17, 0.5, -34), (18, 0.05, 9), (-18, 0.05, 8), (-14, 0.05, 24))
    o.vistas += [('chegada', (1.5, 1.9, 53.4), (0, 3.4, 20)), ('largo', (5.0, 1.9, 22), (-6, 2.5, -10)), ('cais', (-3.6, 2.2, -5.4), (4, 2.6, -34)), ('oeste', (-13.0, 2.4, -7.4), (-26, 3, -36)), ('leste', (12.5, 2.4, -7.4), (24, 3.4, -36)), ('familia', (15.8, 2.2, -27.6), (17, 3, -44)), ('ponta', (-16, 2.2, -33), (-15, 4, -47)), ('mar', (0, 1.4, -84), (0, 3, -20)), ('mar_oeste', (-66, 4, -52), (-18, 2, -20)), ('mar_leste', (68, 5, -56), (18, 3, -20)), ('alto_mar', (40, 38, -88), (0, 0, -14)), ('alto_terra', (-38, 42, 72), (0, 0, -2)), ('secadores', (-19.4, 1.8, 30.5), (-36, 2.6, 26)), ('baleeira', (-29, 2.0, 10.6), (-41, 2.6, 0)), ('estaleiro', (41, 1.5, -5.4), (41, 3.0, 14)), ('igreja', (12, 2.0, 30), (28, 6, 38)), ('gelo', (-5.0, 2.2, -23.6), (-13, -2.4, -27))]
    o.termina()


for nome_, base_, tons_ in (('casco_verm', 'TimberRed', ('TimberRed', 'TimberRedDark')), ('casco_negro', 'Soot', ('Soot', 'Soot')), ('casco_faixa', 'EyeWhite', ('EyeWhite', 'EyeWhite'))): estilos[nome_] = dict(estilos['ripa_vinho'], base=base_, tons=tons_, raros=(base_,))

if 'vila_geada' in args() or not args(): vila_geada()
