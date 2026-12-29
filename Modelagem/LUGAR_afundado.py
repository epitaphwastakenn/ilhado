from OFICINA import *
from ABISMO_natureza import capim, cristais
from OFICINA_margem import escadaria
from OFICINA_natureza import pedregulho

agua = -3.0
fundura = 6.8
o = Obra('afundado', titulo='Castelo Afundado')
o.agua = agua


def margem_natural(x, z):
    k = max(0.0, min(1.0, (math.hypot(x, z) - 50) / 8))
    return -5.5 * k * k * (3 - 2 * k)


o.chao = margem_natural
c = o.corpo('castelo', fora='castelo', te=0.8, acesas=0.75)


def degraus(corpo, rumo, meio, larg, de, y, quantos, espelho_, piso_, base, cor=None):
    eixo, sinal = lados_ret[rumo]
    for i in range(quantos):
        a = sorted((de + sinal * i * piso_, de + sinal * (i + 1) * piso_))
        t = y - (i + 1) * espelho_
        corpo.solido(*((meio - larg / 2, meio + larg / 2, *a) if eixo else (*a, meio - larg / 2, meio + larg / 2)), base, t, cor)
    return de + sinal * quantos * piso_, y - quantos * espelho_


def desce(b, giro, i):
    with b.frame(0, 0, 0, giro): escadaria(b, -11.7, 0.2, 16, 0.204, 0.34, 5, -5.2, agua, 0, 0.5, 0.5, 0.6, -8.0, 0.75, i * 7 + 3)


def margem(b, x, z, ang, i):
    with b.frame(x, 0, z, ang):
        escadaria(b, 0.4, 0.12, 24, 0.2, 0.36, 2.6, -8, agua, 1.7, 0.95, 0.7, 0.62, 6.1, 0, i * 11 + 5)
        rng = random.Random(i + 40)
        for lado in (-1, 1):
            for s, sai, y, r in ((0.6, 3.95, -0.55, 1.1), (2.2, 4.15, -1.5, 1.15), (3.7, 4.75, -2.7, 0.9)):
                k = r * rng.uniform(0.85, 1.15)
                alto = (y + 0.7 * k + 6.5) / 2
                pedregulho(b, (lado * (sai + rng.uniform(-0.15, 0.25)), alto - 6.5, s + rng.uniform(-0.3, 0.3)), (k * 0.85, alto, k * 1.1), i * 40 + round(s * 10) + lado, 20, (rng.uniform(-14, 14), 0, 0), verde=0.35, chao=None)


def espelho_dagua():
    o.cova(0, 0, 14.2, 14.2, -7.0, 3.0)
    c.sala('espelho', -13, 13, -13, 13, -5.2, ceu=True, piso='patio', laje=1.2, fundo=1.2)
    volta = dict(piso='laje', parede='sala', teto='CastleStoneLight', fundo=fundura)
    c.sala('claustro_n', -17.3, 17.3, 13.8, 17.3, 0.2, 4.0, vigas='x', **volta)
    c.sala('claustro_s', -17.3, 17.3, -17.3, -13.8, 0.2, 4.0, vigas='x', **volta)
    c.sala('claustro_l', 13.8, 17.3, -13.8, 13.8, 0.2, 4.0, vigas='z', **volta)
    c.sala('claustro_o', -17.3, -13.8, -13.8, 13.8, 0.2, 4.0, vigas='z', **volta)
    for nome, lado in (('claustro_n', 's'), ('claustro_s', 'n'), ('claustro_l', 'o'), ('claustro_o', 'l')):
        for u in (-3.6, 0, 3.6): c.abre(nome, 'fora', lado, u, 2.8, 3.4, 'arco')
        for u in (-10.8, -7.2, 7.2, 10.8): c.janela(nome, lado, u, 2.8, 2.5, 0.9, 'arco')
    for lado in 'nslo':
        eixo, s = lados_ret[lado]
        cx = lambda a, b, d0, d1: (a, b, *sorted((s * d0, s * d1))) if eixo else (*sorted((s * d0, s * d1)), a, b)
        c.solido(*cx(-5, 5, 11.7, 13), -5.2, 0.2)
        oposto = {'n': 's', 's': 'n', 'l': 'o', 'o': 'l'}[lado]
        fim, y = s * (11.7 - 16 * 0.34), 0.2 - 16 * 0.2
        c.solido(*cx(-3, 3, abs(fim) - 0.5, abs(fim)), -5.2, y - 0.24)
        degraus(c, oposto, 0, 6, fim - s * 0.5, y, 8, 0.24, 0.3, -5.2)
        o.depois.append(lambda lado=lado, i='nslo'.index(lado): desce(bloco('espelho_escada_' + lado), giros[lado] + 180, i))
    for nome, x0, x1, z0, z1 in (('adarve_n', -17.3, 17.3, 13, 17.3), ('adarve_s', -17.3, 17.3, -17.3, -13), ('adarve_l', 13, 17.3, -13, 13), ('adarve_o', -17.3, -13, -13, 13)):
        c.parapeito(c.sala(nome, x0, x1, z0, z1, 4.7, ceu=True, piso='laje'), 1.0, 0.4)
    for x, z in ((-11.4, -11.4), (11.4, -11.4), (-11.4, 11.4), (11.4, 11.4)):
        o.depois.append(lambda x=x, z=z: cristais(bloco('espelho_cristais'), x * 0.93, -5.25, z * 0.93, 1.3, 4.4, 8, seed=round(x * 3 + z), alcance=0))
        c.salas['espelho'].luz(x * 0.8, 3.1, z * 0.8, 'LumeCyan', 16, 4.5)
    for m in (-1, 1):
        for q in (-1, 1):
            for i in range(12, 27):
                k = (i - 12) * 0.3
                u, v0, v1 = 5.3 + k, 11.7 - i * 0.34 if i < 17 else 5.04, 8 + k
                for a, d in (((5.04, u), (v0, v1)), ((v0, v1), (5.04, u))): c.solido(*sorted((m * a[0], m * a[1])), *sorted((q * d[0], q * d[1])), -5.2, 0.17 - i * 0.204, 'CastleStoneDark' if i > 14 else 'CastleStone')
    for m in (-1, 1):
        for q in (-1, 1):
            c.solido(*sorted((m * 5.5, m * 13)), *sorted((q * 12.82, q * 13)), -5.2, -2.55, 'CavernRockDark')
            c.solido(*sorted((q * 12.82, q * 13)), *sorted((m * 5.5, m * 12.82)), -5.2, -2.55, 'CavernRockDark')
    c.solido(-29.08, -28.9, -20, 5.3, -fundura, -2.55, 'CavernRockDark')
    c.solido(-18.1, -6.8, -27.28, -27.1, -fundura, -2.55, 'CavernRockDark')
    o.ponto(None, 'som', 'CrystalHum', 0, -2.5, 0, 0, 14, 0.4)
    for nome, pts in (('claustro_n', [(-14, 0), (14, 0)]), ('claustro_s', [(-14, 0), (-6, 0), (6, 0), (14.5, 0)])):
        s = c.salas[nome]
        for x, _ in pts: s.teto('lanterna_teto', x + 0.6, s.centro[1])
    for nome in ('claustro_l', 'claustro_o'):
        s = c.salas[nome]
        for z in (-8.6, 0.4, 8.6): s.teto('lanterna_teto', s.centro[0], z)
    n, s, l, w = (c.salas['claustro_' + q] for q in 'nslo')
    c.porta('claustro_s', 'fora', 'l', -15.5, 2.0, 2.6)
    c.porta('claustro_n', 'fora', 'o', 15.5, 2.0, 2.6)
    for u in (-9, 9): n.encosta('tapecaria_a', 'n', u, 1.5, 0.05)
    for u in (-6.4, 6.4): n.encosta('tocha_parede', 'n', u, 1.9)
    for u in (-8.8, 8.8): l.encosta('tapecaria_a', 'l', u, 1.5)
    for u in (-2, 2): l.encosta('tocha_parede', 'l', u, 1.9)
    for u in (-6.6, 3): w.encosta('tocha_parede', 'o', u, 1.9)
    c.janela('claustro_o', 'o', 8.6, 1.8, 1.8, 1.1, 'janela_arco')
    n.encosta('estatua_guarda', 'n', -14.6)
    n.encosta('banco_jardim', 'n', 14.6)
    l.encosta('estatua_guarda', 'l', 0)
    l.encosta('banco_jardim', 'l', 11.6)
    l.encosta('banco_jardim', 'l', -11.6)
    w.encosta('banco_jardim', 'o', 7.5)
    w.encosta('estatua_guarda', 'o', 11)
    w.encosta('banco_jardim', 'o', -10)
    s.encosta('estatua_guarda', 's', -8)
    for x in (-14.9, 14.9):
        for q in ('adarve_n', 'adarve_s'): c.salas[q].poe('braseiro', x, 14.9 if q == 'adarve_n' else -14.9)
    l.posto(15.5, -7, 0, 'lanceiro_oco', 16)
    n.saque(-10, 16.5, 'Outdoor')
    l.saque(16.6, 9.6, 'Outdoor')
    c.salas['adarve_n'].posto(-10.4, 15, 180, 'arqueiro_oco', 10)
    c.salas['adarve_l'].saque(15, -11, 'Hunting')


def portaria():
    p = c.sala('portaria', -4, 4, 18.1, 27.3, 0.2, 8.5, piso='lajota', parede='sala', teto='CastleStoneLight', vigas='z')
    g = c.sala('guarda_o', -12.5, -4.8, 18.1, 26, 0.2, 4.0, piso='laje', parede='sala')
    a = c.sala('intendencia', 4.8, 12.5, 18.1, 26, 0.2, 4.0, piso='tabua', parede='reboco', vigas='x')
    to = c.sala('vigia', -12.5, -4.8, 18.1, 26, 4.7, 4.0, piso='tabua', parede='sala')
    tl = c.sala('capitania', 4.8, 12.5, 18.1, 26, 4.7, 4.0, piso='tabua', parede='reboco', vigas='x')
    am = c.sala('ameias', -13.3, 13.3, 17.3, 26.8, 9.2, ceu=True, piso='laje')
    ap = c.sala('ameias_porta', -4.8, 4.8, 26.8, 28.1, 9.2, ceu=True, piso='laje')
    for s in (am, ap): c.parapeito(s, 1.0, 0.45, 1.2)
    c.friso(-12.5, 12.5, 18.1, 26, 9.2)
    c.friso(-4, 4, 18.1, 27.3, 9.2)
    c.soco(-12.5, 12.5, 18.1, 26)
    c.soco(-4, 4, 18.1, 27.3)
    c.abre('portaria', 'fora', 'n', 0, 5, 6, 'arco')
    c.abre('portaria', 'claustro_n', 's', 0, 4.6, 3.8, 'arco')
    c.janela('portaria', 's', 0, 2.4, 2.4, 5.3, 'vitral')
    c.porta('portaria', 'guarda_o', 'o', 22.6, 1.4, 2.5)
    c.porta('portaria', 'intendencia', 'l', 22.6, 1.4, 2.5)
    c.escada('guarda_o', 'vigia', -11.665, 19.7, 'n', 1.6, 'U', 'pedra', 'd', 'madeira')
    c.escada('vigia', 'ameias', -11.665, 19.7, 'n', 1.6, 'U', 'pedra', 'd', 'madeira')
    c.porta('vigia', 'adarve_n', 's', -6.4, 1.4, 2.5)
    c.porta('capitania', 'adarve_n', 's', 6.4, 1.4, 2.5)
    for s, u in (('guarda_o', -6.8), ('vigia', -7.9), ('intendencia', 7), ('intendencia', 10.4), ('capitania', 7), ('capitania', 10.4)): c.janela(s, 'n', u, 1.5, 1.7, 1.0, 'janela_arco')
    for s in ('intendencia', 'capitania'): c.janela(s, 'l', 21, 1.5, 1.7, 1.0, 'janela_arco')
    for x in (-3.4, 3.4): p.poe('estatua_guarda', x, 25.6, 90 if x < 0 else -90)
    for l in 'ol':
        p.encosta('tocha_parede', l, 24.4, 2.0)
        p.encosta('tocha_parede', l, 19.6, 2.0)
    p.encosta('estandarte', 'o', 21, 3.6)
    p.encosta('estandarte', 'l', 21, 3.6)
    p.posto(-2.6, 23.8, 0, 'armadura_oca', 14)
    p.posto(2.6, 23.8, 0, 'armadura_oca', 14)
    g.poe('mesa_redonda', -6.6, 21.4)
    g.poe('banqueta', -6.6, 22.4)
    g.poe('banqueta', -6.6, 20.4)
    g.canto('suporte_armas', 'sl', 's')
    g.encosta('tocha_parede', 'n', -5.4, 1.8)
    g.teto('lanterna_teto', -7, 22.6)
    g.luz(-11, 3.4, 23.6, alcance=8)
    to.luz(-11, 3.4, 23.6, alcance=8)
    to.luz(-8, 3.2, 21, alcance=9)
    g.saque(-8, 19, 'Hunting')
    to.canto('beliche', 'nl', 'l')
    to.encosta('arca', 'l', 21.5)
    to.encosta('tocha_parede', 'l', 20, 1.8)
    m = a.poe('escrivaninha', 8.6, 21.4, 180)
    o.sobre(m, 'vela_mesa', 0.5, 0.1)
    a.poe('cadeira', 8.6, 20.65)
    a.encosta('estante_potes', 's', 6)
    a.encosta('estante_potes', 's', 7.3)
    a.canto('barril', 'nl')
    a.encosta('caixote', 'l', 23.6)
    a.encosta('sacos_pilha', 'l', 18.9)
    a.teto('lanterna_teto', 8.6, 22.6)
    a.caixa_saque('castelo', 's', 10.6)
    a.saque(9.4, 24.5, 'Market')
    tl.canto('cama_casal', 'nl', 'l')
    tl.encosta('criado_mudo', 'l', 23.4)
    tl.encosta('armario', 'l', 19)
    m = tl.encosta('escrivaninha', 'o', 21.6)
    o.sobre(m, 'livro_aberto', 0.3, 0.1)
    tl.poe('cadeira', 5.98, 21.6, -90)
    tl.poe('tapete_grande', 9, 22.2)
    tl.teto('lanterna_teto', 8.6, 22)
    tl.caixa_saque('castelo', 's', 9.6)
    tl.saque(9, 21, 'Office')
    tl.saque(10.5, 21.8, 'Clothing')
    am.posto(0, 24.5, 0, 'arqueiro_oco', 10)
    am.poe('braseiro', -6.2, 25.4)
    am.poe('braseiro', 6.2, 25.4)
    am.poe('sino_grande', 10.4, 21.8)
    for x0, x1 in ((-13.3, -7.7), (7.7, 13.3)):
        for a0, a1 in ((x0, x0 + 0.9), (x1 - 0.9, x1)):
            for z0, z1 in ((17.3, 18.2), (25.9, 26.8)): c.solido(a0, a1, z0, z1, 9.2, 12.8)
        c.solido(x0, x1, 17.3, 26.8, 12.8, 13.3)

        def coroa(x0=x0, x1=x1): piramide(c.b, x0, x1, 17.3, 26.8, 13.3, 5.6, 'ardosia', 0.45, 1.6, 3, True)
        c.telhados.append(coroa)
        am.luz((x0 + x1) / 2, 2.6, 21.8, 'TorchGlow', 10, 2)
    o.ponto(None, 'mastro', 'azul', -3.6, 8.0, 28.22, 0, 1.3, 4.2)
    o.ponto(None, 'mastro', 'azul', 3.6, 8.0, 28.22, 0, 1.3, 4.2)


def ala_leste():
    s = c.sala('salao', 18.1, 30.1, -9, 9, 0.2, 7.5, piso='nobre', parede='nobre', cobre=0)
    k = c.sala('cozinha', 18.1, 27.1, 9.8, 17.3, 0.2, 4.0, piso='lajota', parede='reboco', vigas='x')
    t = c.sala('terraco_cozinha', 17.3, 27.9, 9.8, 18.1, 4.7, ceu=True, piso='lajota')
    c.parapeito(t, 1.0, 0.4)
    c.soco(18.1, 30.1, -9, 9)
    c.soco(18.1, 27.1, 9.8, 17.3)
    c.friso(18.1, 30.1, -9, 9, 7.7)
    c.telhado(18.1, 30.1, -9, 9, 7.7, 5.8, 'z', 'ardosia', 0.55, tesouras=3)
    for z in (-4.5, 4.5): c.abre('salao', 'claustro_l', 'o', z, 2.6, 3.3, 'arco')
    c.abre('salao', 'cozinha', 'n', 21, 1.8, 2.7, 'arco')
    c.porta('salao', 'fora', 'l', 0, 2.2, 2.7)
    for z in (-6.4, -3.2, 3.2, 6.4): c.janela('salao', 'l', z, 1.9, 4.6, 1.5, 'vitral')
    for z in (-9.7, 9.7): c.solido(30.9, 31.5, *sorted((z, z * 0.88)), -1.4, 5.2, fora=True)
    for z in (-1.75, 1.75): c.solido(30.9, 31.5, z - 0.3, z + 0.3, -1.4, 5.2, fora=True)
    c.janela('salao', 'n', 26, 2.6, 2.6, 4.6, 'rosacea')
    s.lareira('s', 24.1, 14.2, 'lareira_nobre')
    for i, z in enumerate((-4.02, 0, 4.02)):
        m = s.poe('mesa_banquete', 24.1, z, 90)
        for u in (-1.0, 1.0):
            s.poe('banco', 23.2, z + u, 90)
            s.poe('banco', 25.0, z + u, -90)
    s.encosta('trono', 'n', 25.6, folga=0.15)
    s.encosta('armadura_pe', 'n', 23.6)
    s.encosta('armadura_pe', 'n', 27.6)
    for z in (-7.4, 0): s.encosta('tapecaria_b', 'o', z, 2.6)
    s.encosta('comoda', 'o', 0)
    for z in (-7.9, 7.9): s.encosta('castical_alto', 'l', z)
    for z in (-3, 3): s.viga_lustre('lustre_nobre', 24.1, z, 4.6)
    for z in (-5, 0, 5): s.luz(24.1, 5.2, z, 'TorchGlow', 13, 2.6)
    for z in (-2.3, 2.3): s.encosta('tocha_parede', 'o', z, 2.2)
    s.encosta('estandarte', 's', 20, 3)
    s.encosta('estandarte', 's', 28.2, 3)
    s.caixa_saque('castelo', 's', 28.4)
    s.posto(27.8, 0, 90, 'armadura_oca', 14)
    s.posto(20.6, -7, 0, 'lanceiro_oco', 14)
    s.saque(27.6, 5, 'Living')
    s.saque(21, 7.4, 'Bar')
    s.saque(28, -4.6, 'Living')
    c.abre('cozinha', 'claustro_n', 'o', 15.5, 2.0, 2.8, 'arco')
    c.porta('cozinha', 'fora', 'l', 11.6, 1.4, 2.5)
    c.janela('cozinha', 'l', 14.8, 1.8, 1.6, 1.0, 'janela_arco')
    for x in (20.4, 24.8): c.janela('cozinha', 'n', x, 1.8, 1.6, 1.15, 'janela_arco')
    k.encosta('fogao_lenha', 's', 24.6)
    k.encosta('panelas_parede', 's', 24.6, 1.7)
    k.encosta('pia_pedra', 'n', 24.8)
    k.encosta('estante_potes', 'n', 22.6)
    m = k.poe('mesa_cozinha', 22.4, 13.6)
    o.sobre(m, 'pao', -0.4, 0)
    k.canto('barril', 'nl')
    k.canto('sacos_pilha', 'so', 'o')
    k.teto('lanterna_teto', 22.4, 13)
    k.teto('ervas_teto', 25.4, 11.4)
    k.caixa_saque('castelo', 's', 22.9)
    k.saque(24.6, 14.6, 'Kitchen')
    k.saque(20.4, 12, 'Kitchen')
    t.poe('mesa_redonda', 23, 14)
    t.poe('cadeira', 22.05, 14, 90)
    t.poe('cadeira', 23.95, 14, -90)
    t.poe('canteiro', 26.6, 14, -90)
    t.saque(20, 16.4, 'Outdoor')


def capela():
    s = c.sala('capela', 7.8, 17.3, -31, -18.1, 0.2, 8.5, piso='xadrez', parede='nave', cobre=0, fundo=fundura)
    c.telhado(7.8, 17.3, -31, -18.1, 8.7, 6.2, 'z', 'ardosia', 0.5, tesouras=3.2)
    c.soco(7.8, 17.3, -31, -18.1)
    c.abre('capela', 'claustro_s', 'n', 12.55, 2.6, 3.4, 'ogiva')
    c.janela('capela', 's', 12.55, 3.2, 3.2, 4.4, 'rosacea')
    for x in (9.4, 15.7): c.janela('capela', 's', x, 1.4, 4.4, 1.6, 'vitral')
    for z in (-28.4, -25.2, -22): c.janela('capela', 'l', z, 1.6, 4.6, 1.8, 'vitral')
    for z in (-30, -26.8, -23.6, -20.4): c.solido(18.1, 18.7, z - 0.35, z + 0.35, -1.4, 6.4, fora=True)
    a = s.encosta('altar', 's', 12.55)
    o.sobre(a, 'vela_mesa', -0.7, 0)
    o.sobre(a, 'vela_mesa', 0.7, 0)
    o.sobre(a, 'livro_aberto', 0, 0.1)
    s.encosta('estatua_rainha', 'o', -29.4)
    s.encosta('estatua_guarda', 'l', -30.1)
    s.poe('leitoril', 14.6, -28.6)
    for z in (-26, -24.5, -23):
        for x in (10.3, 14.8): s.poe('banco_capela', x, z, 180)
    s.poe('tapete_corredor', 12.55, -24.5)
    s.poe('tapete_corredor', 12.55, -21.4)
    s.encosta('castical_alto', 'o', -22)
    for z in (-28, -22): s.luz(12.55, 5, z, 'TorchGlow', 12, 2.2)
    s.poe('incensario', 10.6, -28.8)
    s.viga_lustre('lustre_ferro', 12.55, -24.6, 5.2)
    s.canto('sarcofago', 'no', 'o')
    s.caixa_saque('castelo', 'l', -19.4)
    s.posto(12.55, -20.2, 0, 'armadura_oca', 14)
    s.saque(11, -27.4, 'Church')
    s.saque(16, -21.4, 'Church')


def ala_sul():
    d = c.sala('deposito', -7, 7, -26.3, -18.1, 0.2, 4.0, piso='laje', parede='sala', vigas='x', fundo=fundura)
    a = c.sala('armaria', -17.3, -7.8, -26.3, -18.1, 0.2, 4.0, piso='laje', parede='sala', vigas='x', fundo=fundura)
    q = c.sala('dormitorio', -7, 7, -26.3, -18.1, 4.7, 3.5, piso='tabua', parede='reboco', vigas='x')
    m = c.sala('acampamento', -17.3, -7.8, -26.3, -18.1, 4.7, 3.5, piso='tabua', parede='sala', vigas='x')
    t = c.sala('terraco_cais', -6, 6, -31.4, -27.1, 0.2, ceu=True, piso='laje', fundo=fundura)
    c.parapeito(t, 1.0, 0.4, abre=[('s', 0, 6)])
    c.friso(-17.3, 7, -26.3, -18.1, 4.7)
    c.telhado(-17.3, 6.2, -26.3, -18.1, 8.7, 4.8, 'x', 'ardosia', 0.55)
    c.abre('deposito', 'claustro_s', 'n', 0, 2.8, 3.3, 'arco')
    c.porta('deposito', 'fora', 's', 0, 2.4, 2.8)
    for x in (-4.4, 4.2): c.janela('deposito', 's', x, 1.8, 1.7, 1.0, 'janela_arco')
    c.escada('deposito', 'dormitorio', 6.18, -19.7, 's', 1.6, 'U', 'pedra', 'd', 'madeira')
    c.abre('armaria', 'claustro_s', 'n', -12.55, 2.4, 3.0, 'arco')
    c.porta('armaria', 'deposito', 'l', -21, 1.4, 2.5)
    for x in (-14.8, -10.4): c.janela('armaria', 's', x, 1.6, 1.7, 1.0, 'janela_arco')
    c.porta('dormitorio', 'adarve_s', 'n', -2, 2.0, 2.6)
    c.porta('dormitorio', 'acampamento', 'o', -20.4, 1.4, 2.5)
    c.porta('acampamento', 'adarve_s', 'n', -12.55, 2.0, 2.6)
    for x in (-5, 1.4): c.janela('dormitorio', 'n', x, 1.6, 1.6, 0.95, 'janela_arco')
    for x in (-5, -1.6, 1.8): c.janela('dormitorio', 's', x, 1.6, 1.6, 0.95, 'janela_arco')
    for x in (-15, -10.2): c.janela('acampamento', 's', x, 1.6, 1.6, 0.95, 'janela_arco')
    d.poe('barco_virado', -4.6, -23.2, 0)
    d.canto('barril', 'no')
    d.encosta('caixote', 'n', -5.4)
    d.encosta('rede_pesca', 'n', -3.2)
    d.encosta('barril', 'o', -24.4)
    d.encosta('caixote', 'o', -25.4)
    d.encosta('tocha_parede', 'o', -19.6, 1.8)
    d.teto('lanterna_teto', -3, -20.6)
    d.teto('lanterna_teto', 1.4, -24)
    d.caixa_saque('castelo', 's', 2.2)
    d.luz(5, 3.2, -19, alcance=8)
    d.luz(5.2, 6.8, -23.8, alcance=8)
    d.saque(-1.6, -24.6, 'Fishing')
    d.saque(-2.4, -21.8, 'Fishing')
    d.posto(1.2, -21, 180, 'armadura_oca', 14)
    for z in (-24.8, -23): a.encosta('suporte_armas', 'o', z)
    a.encosta('armadura_pe', 'o', -21.4)
    a.poe('boneco_treino', -14.4, -23.6, 0)
    a.encosta('alvo', 'l', -24.6)
    a.encosta('bancada_ferreiro', 'n', -15.6)
    a.encosta('escudo_parede', 'l', -22.8, 1.6)
    a.encosta('arca', 'n', -9.4)
    a.teto('lanterna_teto', -12.55, -21.6)
    a.encosta('tocha_parede', 'l', -19, 1.8)
    a.caixa_saque('castelo', 's', -12.6)
    a.posto(-13.8, -21.4, 0, 'lanceiro_oco', 14)
    a.saque(-10, -21, 'Hunting')
    for z in (-25.2, -23.4): q.encosta('cama_solteiro', 'o', z)


    q.encosta('cama_solteiro', 's', -3.3)
    q.encosta('cama_solteiro', 's', 0.1)
    q.encosta('comoda', 'n', -0.2)
    q.canto('armario', 'no', 'o')
    q.poe('tapete_grande', -2, -22)
    q.teto('lanterna_teto', -2.6, -22.6)
    q.caixa_saque('castelo', 's', 5)
    q.teto('lanterna_teto', 2, -19.6)
    q.encosta('relogio', 'n', -3.8)
    q.encosta('arca', 's', -1.6)
    q.saque(-3.6, -20.4, 'Bedroom')
    q.saque(1.6, -21.4, 'Bedroom')
    q.saque(0, -23, 'Clothing')
    return m


def acampamento(m):
    m.encosta('beliche_aco', 'l', -24.9)
    m.canto('varal_macacoes', 'nl', 'n')
    mesa = m.poe('mesa_escritorio', -12.6, -23.4, 180)
    m.poe('cadeira_escritorio', -12.6, -24.25)
    o.papel(mesa, 'abismo_mergulho', -0.35, 0.05, 8)
    o.sobre(mesa, 'luz_mesa_portatil', 0.5, 0.15)
    o.sobre(mesa, 'caneca_mer', 0.15, 0.2)
    for z in (-25.6, -24.4): m.encosta('cilindros_gas', 'o', z)

    m.encosta('armario_vestiario', 'n', -15.8)
    m.encosta('mapa_parede', 'l', -22.6, 1.1, 0.04)
    m.encosta('caixas_militares', 'o', -22.6)
    m.encosta('compressor', 's', -12.6)
    m.encosta('tambor', 's', -16.4)
    m.poe('caixa_ferramentas', -11.2, -25.7)
    m.teto('lampada_gaiola', -12.6, -21)
    m.caixa_saque('militar', 'l', -22.6)
    m.saque(-15.4, -22, 'Camp')
    m.saque(-10.2, -21, 'Camp')
    m.saque(-14.8, -24.6, 'Fishing')


def ruina():
    r = c.sala('ruina', -28.1, -18.1, -25.3, -12.3, 0.2, ceu=True, piso='laje', fundo=fundura)
    l = c.sala('laje_ruina', -21.8, -18.1, -25.3, -18.1, 4.7, ceu=True, piso='laje')
    c.parapeito(l, 1.0, 0.4)
    for z0, z1, y in ((-15.2, -12.3, 9.4), (-17.6, -15.2, 7.0), (-19, -17.6, 4.4), (-20, -19, 2.0)): c.solido(-28.9, -28.1, z0, z1, -fundura, y)
    for x0, x1, y in ((-20.2, -18.1, 8.6), (-22, -20.2, 5.7), (-23.2, -22, 2.6)): c.solido(x0, x1, -26.1, -25.3, -fundura, y)
    c.solido(-21.8, -21, -21.6, -20.8, 0.2, 4.2)
    c.solido(-25.4, -24.6, -13.1, -12.3, 0.2, 6.2)
    c.vazio(-28.95, -28.05, -14.6, -13.1, 5.2, 7.6)
    c.vazio(-28.95, -28.05, -16.9, -15.4, 1.1, 3.6)
    x = -23.2
    for i in range(11): c.vazio(-28.2, x - 0.42 * i, -25.35, -20, 0.2 - 0.3 * (i + 1), 0.25, r)
    c.solido(-29.6, -28.1, -25.3, -20, -fundura, -3.4)
    c.abre('claustro_s', 'ruina', 'o', -15.55, 2.4, 3.2, 'arco')
    c.porta('acampamento', 'laje_ruina', 'o', -20.4, 1.4, 2.5)
    l.poe('torre_luz', -19.6, -23.8, -60)
    l.posto(-20.4, -19.6, -90, 'arqueiro_oco', 6)
    r.poe('entulho_a', -26.6, -14)
    r.poe('entulho_b', -26.9, -18.6, 60)
    r.poe('coluna_quebrada_a', -24.4, -17.8)
    r.poe('coluna_quebrada_b', -22.6, -14.4, 25)
    r.poe('pedra_a', -22.4, -24.3, 30)
    r.canto('entulho_a', 'sl')
    r.poe('braseiro', -20.2, -13.6)
    r.poe('cristal_lume_c', -25.6, -15.6)
    r.luz(-25, 2, -17, 'LumeTeal', 11, 2)
    r.saque(-20, -17.6, 'Outdoor')
    r.saque(-24, -16.2, 'Farm')


def ala_oeste():
    b = c.sala('biblioteca', -28.1, -18.1, -11.5, 4.5, 0.2, 4.0, piso='tabua', parede='reboco_creme', vigas='z', fundo=fundura)
    a = c.sala('almirante', -28.1, -18.1, -11.5, 4.5, 4.7, 3.5, piso='tabua', parede='reboco_creme', vigas='z')
    c.friso(-28.1, -18.1, -11.5, 4.5, 4.7)
    c.telhado(-28.1, -18.1, -11.5, 4.5, 8.7, 5.2, 'z', 'ardosia', 0.55)
    c.abre('biblioteca', 'claustro_o', 'l', -3.5, 2.8, 3.3, 'arco')
    c.porta('biblioteca', 'fora', 'o', -3.5, 2.0, 2.6)
    for z in (-9.4, -6.6, 0.0): c.janela('biblioteca', 'o', z, 1.7, 1.8, 0.95, 'janela_arco')
    c.escada('biblioteca', 'almirante', -19.5, 3.6, 'o', 1.7, material='madeira')
    c.porta('almirante', 'adarve_o', 'l', -3.5, 2.0, 2.6)
    for z in (-9.4, -6.4, -3.4, -0.4): c.janela('almirante', 'o', z, 1.7, 1.7, 0.95, 'janela_arco')
    for z in (-9.7, 1): c.janela('almirante', 'l', z, 1.6, 1.6, 0.95, 'janela_arco')
    for x in (-26.8, -25.5, -24.2, -22.9, -21.6, -20.3): b.encosta('estante_livros', 's', x)
    for z in (-9, -7.7, -6.4): b.encosta('estante_livros', 'l', z)
    m = b.poe('mesa_longa', -23, -7.6)
    o.sobre(m, 'pilha_livros', -1.2, 0)
    o.sobre(m, 'livro_aberto', 0.1, 0.1)
    o.sobre(m, 'vela_mesa', 1.0, 0)
    for x in (-24.2, -22.4):
        b.poe('cadeira', x, -8.4)
        b.poe('cadeira', x, -6.8, 180)
    b.poe('globo', -26.6, 1.6)
    b.poe('poltrona', -20, 0.6, -120)
    b.poe('tapete_redondo', -23, 0)
    b.luz(-23, 2.8, -3, alcance=11)
    b.encosta('mesa_pequena', 'o', 1.8)
    b.teto('lanterna_teto', -23, -6.2)
    b.teto('lanterna_teto', -23, 0.2)
    b.caixa_saque('castelo', 'l', -10.4)
    b.posto(-24.5, -3.5, 90, 'lanceiro_oco', 14)
    b.saque(-21, -4.6, 'Office')
    b.saque(-25.6, 0.4, 'Office')
    m = a.poe('mesa_mapa', -23, -4.4, 90)

    a.canto('cama_casal', 'so', 's')
    a.encosta('criado_mudo', 's', -25.8)
    a.encosta('armario', 's', -22.6)
    a.canto('estante_livros', 'sl', 's')
    a.encosta('comoda', 'l', -6.6)
    a.encosta('quadro_a', 'l', -6.6, 1.4)
    a.poe('globo', -20, -0.8)
    a.poe('mesa_redonda', -24.6, 0.4)
    a.poe('poltrona', -25.9, 0.4, 90)
    a.poe('poltrona', -23.3, 0.4, -90)
    a.encosta('relogio', 'l', -1.4)
    a.encosta('estante_livros', 'l', -7.9)
    a.poe('cadeira_alta', -24.3, -4.4, 90)
    a.poe('tapete_grande', -23, -8)
    a.teto('lanterna_teto', -23, -8)
    a.teto('lanterna_teto', -23, -1.4)
    a.saque(-21, -6.2, 'Living')
    a.saque(-25.4, -7, 'Clothing')


def torre_principal():
    p = c.sala('ponte', -35.36, -28.9, -5.2, -1.8, 0.2, ceu=True, piso='laje', laje=0.9, fundo=0.9)
    c.parapeito(p, 1.0, 0.4, abre=[('l', -3.5, 2.2), ('o', -3.5, 2.4)])
    c.solido(-32.6, -31.4, -4.7, -2.3, -8, -0.7)
    t = o.torre('torre', -40.3, -3.5, fora='castelo', te=0.9, n=12, acesas=1.0)
    op = dict(parede='sala')
    s = [t.disco('base', 4.2, 0.2, 4.5, piso='laje', fundo=8, **op), t.disco('mapas', 4.2, 5.2, 4.5, piso='tabua', **op), t.disco('camarote', 4.2, 10.2, 4.5, piso='tabua', **op), t.disco('observatorio', 4.2, 15.2, 4.5, piso='tabua', **op)]
    topo = t.disco('mirante', 5.1, 20.2, ceu=True, piso='laje')
    t.parapeito(topo, 1.0, 0.45, 1.2)
    for y in (5.2, 10.2, 15.2): t.friso(0, 360, 0, 4.2, y)
    t.friso(0, 360, 0, 4.2, 20.2, 0.7, 0.3)
    t.porta('base', 'fora', 90, w=1.4, h=2.5)
    a = 140
    for de, para in (('base', 'mapas'), ('mapas', 'camarote'), ('camarote', 'observatorio'), ('observatorio', 'mirante')):
        f = t.curva(de, para, a)
        a = (f + 60) % 360
    for q in s[1:]:
        t.janela_livre(q.nome, range(0, 360, 90), tipo='janela_arco')
    s[0].poe('mesa_redonda', 0, 0.2)
    s[0].encosta('barril', 30)
    for x in (-0.95, 0.95): s[0].poe('banqueta', x, 0.2, 90 if x < 0 else -90)
    topo.poe('braseiro', 0, 3.4)
    s[1].poe('mesa_mapa', 0, 0, 0)
    s[2].poe('tapete_redondo', 0, 0)
    s[2].poe('poltrona', 0.4, 0.4, 210)
    s[3].poe('telescopio', 0, 0, 180)
    for q in s: q.luz(0, 3.6, 0, alcance=10)
    for q in s: q.teto('lanterna_teto', 0, 0)
    s[0].posto(0.6, -1.7, 90, 'armadura_oca', 8)
    o.caixa(topo, 'nobre', -3.5, 0, 90)
    topo.posto(0, 0, 90, 'capitao_oco', 8)
    s[1].saque(1.8, 0, 'Office')
    s[2].saque(0.2, -1.2, 'Bedroom')
    s[3].saque(1.7, 0.4, 'Office')


def cais():
    fim = -31.4 - 12 * 0.34

    def desembarque():
        b = bloco('cais_escada')
        with b.frame(0, 0, 0, 180): escadaria(b, 31.4, 0.2, 12, 0.2, 0.34, 3, -fundura, agua, 0, 0, 0.5, 0.6, 31.4 + 11.6 * 0.34, 0, 91)
    o.depois.append(desembarque)
    k = o.corpo('cais', fora='tabua', te=0.3, alto=True)
    a = k.sala('passarela', -2.2, 2.2, -45, fim, -2.4, ceu=True, piso='tabua', laje=0.35)
    b = k.sala('ponta', -7, 7, -49, -45, -2.4, ceu=True, piso='tabua', laje=0.35)
    for x, z in [(x, z) for x in (-2.0, 2.0) for z in (-37, -41)] + [(x, z) for x in (-6.8, -2.0, 2.0, 6.8) for z in (-48.8, -45.2)]: k.solido(x - 0.18, x + 0.18, z - 0.18, z + 0.18, -9, -2.75, 'WoodDark')
    degraus(k, 'o', -47, 3, -7, -2.4, 8, 0.25, 0.4, -9, 'PlankDark')
    degraus(k, 'l', -47, 3, 7, -2.4, 8, 0.25, 0.4, -9, 'PlankDark')
    for x, z in ((-1.9, -39), (1.9, -39), (-1.9, -43), (1.9, -43)): a.poe('cais_poste', x, z)
    o.poe('barco_pequeno', -3.5, -41, 4, y=-3.2, livre=True)
    o.poe('barco_pequeno', 3.6, -41, 176, y=-3.2, livre=True)
    b.poe('rede_pesca', 3.6, -48.6)
    b.poe('lanterna_poste', -4.4, -48.5)
    b.poe('barril', -5.6, -48.5)
    b.poe('caixote', 5.6, -48.5)
    a.poe('lanterna_poste', 1.5, -37.6, 180)
    b.saque(0, -47.6, 'Fishing')


def lago():
    o.cova(-47, -14, 20, 24, -5.6, 3)
    o.cova(-29, -47.5, 38, 22.5, -5.6, 3)
    for i, ang in enumerate((52, 92, 128, -48)):
        s, q = math.sin(math.radians(ang)), math.cos(math.radians(ang))
        m = o.corpo('margem_%d' % i, s * 42, q * 42, ang, fora='castelo')
        o.cova(s * 54, q * 54, 7.2, 9.5, -6.0, 2.6, ang)
        m.solido(-3.3, 3.3, -1.2, 0.4, -2, 0.12, 'CastleStone')
        o.depois.append(lambda i=i, s=s, q=q, ang=ang: margem(bloco('margem_escada_%d' % i), s * 42, q * 42, ang, i))
        o.poe('lanterna_poste', s * 38 + q * 2.6, q * 38 - s * 2.6, ang)
    o.calcada([(0, 28.9), (0, 48)], 4.4)
    o.calcada([(31.6, 0), (37, 0.4), (41, -1.2)], 2.2)
    o.calcada([(18.9, -15.5), (30, -24.6), (33, -25.6)], 2.0)
    o.calcada([(-18.9, 15.5), (-29, 25.5), (-31, 28)], 2.0)
    for x in (-4.4, 4.4):
        for z in (33, 42): o.poe('lanterna_poste', x, z, 0 if x > 0 else 180)
    o.poe('barco_virado', 36, -12, 70)
    o.poe('rede_pesca', 33.6, -9, 20)
    o.poe('banco_jardim', -24, 14, 0)
    o.poe('poco', -26, 20)
    for x, z in ((36, 12), (-34, 18), (22, -30)): o.poe('pedra_a', x, z, x * 5)

    def verde():
        rng = random.Random(8)
        for i in range(60):
            a, r = rng.uniform(0, 360), rng.uniform(33, 45)
            x, z = math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r
            if abs(x) < 4 or o.terreno(x, z) < -0.05 or o.cheio(x, 0.3, z): continue
            capim(bloco('mato'), x, 0, z, 0.8, 7, i)
    o.depois.append(verde)



def luzes_fora():
    k = 0.012
    sul, norte, leste, oeste = 180, 0, 90, -90
    tochas = [(31.512, -1.75, leste, 2.2), (31.512, 1.75, leste, 2.2), (30.9 + k, -4.8, leste, 2.4), (30.9 + k, 4.8, leste, 2.4), (27.9 + k, 13.0, leste, 1.9), (22.6, 18.1 + k, norte, 2.2)]
    tochas += [(x, 28.1 + k, norte, 2.6) for x in (-3.7, 3.7)] + [(x, 26.8 + k, norte, 2.4) for x in (-10.4, 8.7)]
    tochas += [(-13.3 - k, 20, oeste, 2.4), (-13.3 - k, 24.4, oeste, 2.4), (13.3 + k, 23.8, leste, 2.6), (-18.1 - k, 13.6, oeste, 2.2), (18.1 + k, -13.4, leste, 2.2)]
    tochas += [(x, -27.1 - k, sul, 2.2) for x in (-2.3, 2.3, -12.6)] + [(x, -31.8 - k, sul, 2.4) for x in (11.3, 13.8)] + [(18.712, z, leste, 2.6) for z in (-26.8, -23.6)]
    tochas += [(-28.9 - k, z, oeste, 2.2) for z in (-5.3, -1.6)]
    for x, z, yaw, y in tochas: o.poe('tocha_parede', x, z, yaw, y=y)
    for u in (-5.4, 5.4):
        for x, z, yaw in ((u, 13 - k, sul), (u, k - 13, norte), (13 - k, u, oeste), (k - 13, u, leste)): o.poe('tocha_parede', x, z, yaw, y=2.0, alcance=11)
    for u in (-9, 9):
        for x, z, yaw in ((u, 12.9, sul), (u, -12.9, norte), (12.9, u, oeste), (-12.9, u, leste)): o.ponto(None, 'mastro', 'azul', x, 5.5, z, yaw, 0.8, 1.8)
    for x, z, yaw, y, w, h in ((-13.42, 22.2, oeste, 8.6, 1.6, 4.6), (-12.6, -27.22, sul, 8.0, 1.3, 3.6), (4.6, -27.22, sul, 8.0, 1.3, 3.6), (-10.4, 26.92, norte, 8.6, 1.3, 3.8), (31.02, 0, leste, 7.2, 1.6, 3.4)): o.ponto(None, 'mastro', 'azul', x, y, z, yaw, w, h)


espelho_dagua()
portaria()
ala_leste()
capela()
acampamento(ala_sul())
ruina()
ala_oeste()
torre_principal()
cais()
luzes_fora()
lago()
o.vistas += [('chegada', (9, 2.4, 52), (0, 5, 20)), ('espelho', (-15, 6.4, 15), (4, -2, -8)), ('eixo', (15.4, 1.9, -3.5), (-20, 1.5, -3.5)), ('agua', (6, -2.4, 6), (-14, 3, -14)), ('canto', (3.2, 3.2, 2.4), (8.6, -3.2, 8.6)), ('ruina', (-46, 1, -30), (-22, 3, -18)), ('ruina_dentro', (-19.5, 1.9, -13.2), (-27, 1, -24)), ('cais', (20, 1, -52), (-6, 3, -28)), ('ponte', (-33, 3, 14), (-38, 6, -4)), ('mirante', (-37.4, 22.1, -6), (0, 2, 2)), ('margem', (52, 3, 12), (38, -1, -2)), ('varanda', (6, 6.4, -15), (-6, 0, 12)), ('campo', (-19, 6.3, -19), (-20, 5, -25))]
o.termina()
