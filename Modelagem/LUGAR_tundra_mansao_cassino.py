from OFICINA import *
from OFICINA_mapas import *
from OFICINA_acervo_tundra import *
from ABISMO_obra import lucarna
import OFICINA_acervo_cidade_navio, OFICINA_acervo_cidade_civico, OFICINA_acervo_cidade_comercio, OFICINA_acervo_tundra_cassino

pedraVila = dict(topo='CastleStoneLight', moldura='WoodDark', vao='CastleStoneLight', descasca=False)
estilos['cs_villa'] = dict(estilos['nave'], base='CastleStoneLight', tons=('CastleStoneLight', 'FloorTile'), raros=('CastleStoneLight',), tinta=0.05, relevo=0.02, **pedraVila)
estilos['cs_villa_base'] = dict(estilos['castelo'], base='CastleStone', tons=('CastleStone', 'StoneDust', 'StoneBlock'), raros=('CastleStoneLight',), tinta=0.1, relevo=0.12, **dict(pedraVila, moldura='CastleStoneLight'))
lambri = dict(estilos['reboco_creme'], base='WoodDark', tons=('WoodDark',), raros=('WoodDark',), vao='WoodDark', moldura='WoodDark', topo='WoodDark', descasca=False, relevo=0.0, tinta=0.0)
estilos['cs_lambri'] = lambri
for nome_, cor_ in (('creme', 'PlasterCream'), ('cinza', 'PlasterWhite')): estilos['cs_' + nome_] = dict(lambri, base=cor_, tons=(cor_,), raros=(cor_,), meia=(1.15, 'cs_lambri'))
estilos['cs_contas'] = dict(lambri, base='PaintGreen', tons=('PaintGreen',), raros=('PaintGreen',), meia=(1.35, 'cs_lambri'))
pisos['cs_xadrez'] = dict(lado=(1.0, 1.0), xadrez=('Marble', 'SlateDark'), falta=0.0)
pisos['cs_carpete'] = dict(lado=(0.55, 0.55), xadrez=('CharMouth', 'BossReserved04'), falta=0.0)
pisos['cs_banho'] = dict(lado=(0.5, 0.5), xadrez=('Marble', 'SlateDark'), falta=0.0)
cor_piso.update(cs_xadrez='Marble', cs_carpete='CharMouth', cs_banho='Marble')
borda_piso.update(cs_xadrez='SlateDark', cs_carpete='AgedGoldDark', cs_banho='SlateDark')

terreo, cima, beiral_ = 1.2, 5.4, 9.4
fundoSala, frenteSala = -3.7, 3.1


def salas(c):
    t = dict(fundo=2.6)
    baixo = dict(h=3.9, laje=0.3, cobre=0.3, teto='PlasterCream', **t)
    jogo = dict(parede='vinho', piso='cs_carpete')
    c.sala('salao', -11.9, 14.5, fundoSala, frenteSala, terreo, 7.7, teto='PlasterCream', parede='vinho', piso='nogueira', **t)
    c.sala('sob_o', -14.5, -11.9, -6.1, 5.3, terreo, parede='vinho', piso='cs_xadrez', **baixo)
    c.sala('sob_n', -11.9, 14.5, frenteSala, 5.3, terreo, parede='vinho', piso='cs_xadrez', **baixo)
    c.sala('sob_s', -11.9, 14.5, -6.1, fundoSala, terreo, parede='vinho', piso='cs_xadrez', **baixo)
    alto = dict(h=3.5, laje=0.3, teto='PlasterCream')
    c.sala('gal_o', -14.5, -11.9, -6.1, 5.3, cima, **jogo, **alto)
    c.sala('gal_n', -11.9, 14.5, frenteSala, 5.3, cima, **jogo, **alto)
    c.sala('gal_s', -11.9, 14.5, -6.1, fundoSala, cima, **jogo, **alto)
    frente = dict(h=3.7, cobre=0.5, teto='PlasterCream', **t)
    c.sala('niqueis', -14.5, -4.0, 5.7, 8.8, terreo, piso='cs_carpete', parede='vinho', **frente)
    c.sala('vestibulo', -3.6, 3.6, 5.7, 8.8, terreo, piso='cs_xadrez', parede='marmore', **frente)
    c.sala('chapelaria', 4.0, 7.9, 5.7, 8.8, terreo, piso='nogueira', parede='nogueira', **frente)
    for n, x0, x1 in (('toalete_a', 8.3, 11.2), ('toalete_b', 11.6, 14.5)): c.sala(n, x0, x1, 5.7, 8.8, terreo, piso='cs_banho', parede='marmore', **frente)
    tras = dict(h=3.7, cobre=0.5, teto='PlasterWhite', **t)
    c.sala('seguranca', -14.5, -10.0, -10.7, -6.5, terreo, piso='tabua', parede='cs_cinza', **tras)
    c.sala('contagem', -9.6, -5.0, -10.7, -6.5, terreo, piso='nogueira', parede='cs_contas', **tras)
    c.sala('caixa', -4.6, -0.2, -10.7, -6.5, terreo, piso='nogueira', parede='nogueira', **tras)
    c.sala('servico', 0.2, 2.8, -10.7, -6.5, terreo, piso='lajota', parede='cs_cinza', **tras)
    c.sala('vestiario', 3.2, 7.8, -10.7, -6.5, terreo, piso='lajota', parede='cs_cinza', **tras)
    c.sala('escada0', 8.2, 14.5, -10.7, -6.5, terreo, piso='tabua', parede='cs_creme', **tras)
    nobre = dict(h=3.5, teto='PlasterCream')
    c.sala('gerencia', -14.5, -7.4, -10.7, -6.5, cima, piso='nogueira', parede='nogueira', **nobre)
    c.sala('alto', -7.0, 3.4, -10.7, -6.5, cima, piso='cs_carpete', parede='nogueira', **nobre)
    c.sala('camarim', 3.8, 7.8, -10.7, -6.5, cima, piso='nogueira', parede='vinho', **nobre)
    c.sala('escada1', 8.2, 14.5, -10.7, -6.5, cima, piso='tabua', parede='cs_creme', **nobre)
    c.sala('terraco', -15, 15, 5.8, 9.3, cima, ceu=True, sob=True, piso='lajota')
    c.sala('portico', -4.2, 4.2, 9.3, 11.9, terreo, ceu=True, piso='cs_xadrez', fundo=2.6)
    c.sala('soleira_galeria', -16.3, -15, 0.7, 3.3, 1.0, ceu=True, piso='lajota', fundo=2.4)
    c.sala('patamar', 0.0, 3.0, -12.9, -11.2, terreo, ceu=True, piso='lajota', fundo=2.6)


def vaos(c):
    vao, arco, reta = dict(tipo='vao'), dict(tipo='janela_arco'), dict(tipo='janela_reta')
    nobre = dict(folha='WoodDark')
    c.porta('vestibulo', 'portico', 'n', 0, 2.4, 2.9, **nobre)
    c.porta('vestibulo', 'sob_n', 's', 0, 2.4, 2.8, **nobre)
    c.abre('sob_o', 'fora', 'o', 2.0, 2.2, 2.8, y=0.0)
    c.abre('sob_o', 'niqueis', 'n', -13.2, 2.2, 2.9)
    c.abre('sob_n', 'niqueis', 'n', -5.6, 2.4, 2.9)
    c.porta('sob_n', 'chapelaria', 'n', 6.9, 1.3, 2.5, **nobre)
    c.janela('vestibulo', 'l', 7.4, 1.9, 1.35, 1.1, 'vazia', para='chapelaria', coluna=False, flecha=0.0)
    for n, u in (('toalete_a', 9.2), ('toalete_b', 13.6)): c.porta('sob_n', n, 'n', u, 1.3, 2.5, **nobre)
    c.porta('sob_o', 'seguranca', 's', -13.2, 1.3, 2.5, **nobre)
    c.porta('seguranca', 'contagem', 'l', -7.3, 1.3, 2.5, folha='ferro')
    c.porta('contagem', 'caixa', 'l', -8.2, 1.3, 2.5, folha='ferro')
    c.janela('caixa', 'n', -2.4, 4.28, 2.92, 0.0, 'vazia', para='sob_s', coluna=False, flecha=0.0)
    c.porta('caixa', 'servico', 'l', -9.4, 1.3, 2.5, folha='ferro')
    c.porta('sob_s', 'servico', 's', 1.5, 1.4, 2.5, **nobre)
    c.porta('servico', 'patamar', 's', 1.5, 1.4, 2.5, folha='ferro')
    c.porta('servico', 'vestiario', 'l', -8.6, 1.3, 2.5, **nobre)
    c.porta('sob_s', 'escada0', 's', 13.78, 1.3, 2.5, **nobre)
    c.porta('gal_s', 'gerencia', 's', -11.0, 1.4, 2.5, **nobre)
    c.porta('gerencia', 'alto', 'l', -8.0, 1.3, 2.5, **nobre)
    c.porta('gal_s', 'alto', 's', -1.4, 2.0, 2.6, **nobre)
    c.porta('gal_s', 'camarim', 's', 6.6, 1.3, 2.5, **nobre)
    c.porta('gal_s', 'escada1', 's', 13.78, 1.3, 2.5, **nobre)
    for u in (-4.7, 1.4): c.janela('alto', 'n', u, 3.0, 2.3, 0.5, para='gal_s', cego=True, vidro='VisorGlass', vidro_dentro='VisorGlass', dentro_em='k', **reta)
    for u in (-6.0, 7.6): c.porta('gal_n', 'terraco', 'n', u, 1.8, 2.6, **nobre)
    for u in (-10.0, -2.4, 0.8, 4.0, 11.4): c.janela('gal_n', 'n', u, 1.7, 2.2, 0.7, **arco)
    c.janela('gal_s', 'l', -4.9, 1.6, 2.2, 0.7, **arco), c.janela('gal_n', 'l', 4.1, 1.6, 2.2, 0.7, **arco), c.janela('sob_s', 'l', -4.9, 1.4, 1.5, 1.6, **reta)
    for u in (-3.4, 2.0): c.janela('gal_o', 'o', u, 1.7, 2.2, 0.7, **arco)
    c.janela('sob_o', 'o', -2.6, 1.7, 2.3, 0.9, **arco)
    for u in (-10.2, -7.5, -4.95): c.janela('niqueis', 'n', u, 1.4, 1.15, 2.1, **reta)
    c.janela('chapelaria', 'n', 6.0, 1.4, 1.15, 2.1, **reta)
    c.janela('toalete_b', 'n', 13.05, 1.4, 0.95, 2.45, **reta)
    c.janela('niqueis', 'o', 7.2, 1.4, 1.15, 2.1, **reta)
    c.janela('seguranca', 'o', -8.6, 1.5, 1.0, 2.2, **reta)
    for n, us in (('contagem', (-7.3,)), ('caixa', (-2.4,)), ('vestiario', (4.4, 6.6))):
        for u in us: c.janela(n, 's', u, 1.5, 0.95, 2.35, **reta)
    for n, us in (('gerencia', (-12.2, -9.2)), ('alto', (-5.0, -1.8, 1.4)), ('camarim', (5.8,))):
        for u in us: c.janela(n, 's', u, 1.7, 2.1, 0.8, **arco)
    for i, h in ((0, 1.9), (1, 2.0)): c.janela('escada%d' % i, 'l', -8.4, 1.5, h, 1.0, **reta)
    c.escada('salao', 'gal_o', -5.3, -0.3, 'o', 2.4, material='pedra', guarda='pedra')
    c.escada('escada0', 'escada1', 13.2, -8.285, 'o', 1.45, 'U', 'madeira', 'e')
    c.escada('fora', 'portico', 0, 13.7, 's', 6.0, guarda='pedra')
    c.escada('fora', 'patamar', 4.8, -12.05, 'o', 1.6, guarda='ferro')


def estrutura(o, c):
    alto_, pedra_ = 1.98, 'CastleStone'
    for x0, x1, z0, z1 in ((-15.14, -4.3, 9.2, 9.46), (4.3, 15.14, 9.2, 9.46), (-15.16, -14.9, 3.4, 9.46), (-15.16, -14.9, -7.7, 0.6), (-15.16, -14.9, -11.36, -9.5), (14.9, 15.16, -11.36, 9.46), (-15.14, -0.1, -11.36, -11.1), (3.1, 15.14, -11.36, -11.1)): c.solido(x0, x1, z0, z1, 1.05, alto_, pedra_, fora=True)
    c.solido(-15.14, 15.14, 5.2, 9.5, 5.02, 5.3, 'CastleStoneLight', fora=True)
    c.soco(-14.5, 14.5, -10.7, 8.8, -1.4, 1.05)
    c.friso(-14.5, 14.5, -10.7, 5.3, 5.3, 0.34, 0.16)
    c.friso(-14.5, 14.5, -10.7, 5.3, 9.35, 0.34, 0.16)
    c.telhado(-14.5, 14.5, -10.7, 5.3, beiral_, 5.4, 'x', 'ardosia', 0.5)
    c.parapeito(c.salas['terraco'], 1.0, 0.32, cor='CastleStoneLight')
    c.solido(-4.0, 4.0, 8.7, 9.42, cima, cima + 1.04, 'CastleStoneLight', fora=True)
    for x0, x1, z1, y1 in ((8.25, 9.85, -7.65, 3.0), (9.9, 11.0, -9.3, 3.2), (11.0, 12.0, -9.3, 3.85), (12.0, 12.85, -9.3, 4.45)): c.solido(x0, x1, -10.65, z1, terreo, y1, 'WoodDark')
    c.solido(9.9, 13.05, -9.25, -9.01, terreo, cima - 0.06, 'PlasterCream')
    c.solido(11.2, 14.5, -3.5, 2.9, terreo, terreo + 0.6, 'RoofShingleDark')
    c.solido(10.75, 11.2, -1.1, 0.5, terreo, terreo + 0.3, 'RoofShingleDark')
    borda = lambda *q: c.guardas.append(('pedra', [[Vector((x, cima, z)) for x, z in q]]))
    borda((-11.9, 1.05), (-11.9, frenteSala + 0.02), (14.4, frenteSala + 0.02))
    borda((-11.9, -1.65), (-11.9, fundoSala - 0.02), (14.4, fundoSala - 0.02))
    ferro = lambda *q: c.guardas.append(('ferro', [[Vector((x, terreo, z)) for x, z in q]]))
    ferro((0.1, -11.3), (0.1, -12.8), (2.9, -12.8))
    pedra = lambda s: c.guardas.append(('pedra', [[Vector((x, terreo, z)) for x, z in ((s * 4.05, 9.5), (s * 4.05, 11.75), (s * 3.2, 11.75))]]))
    pedra(-1), pedra(1)

    def trapeiras():
        with c.b.frame(c.x, c.y0, c.z, c.yaw):
            inclina = 5.4 / 8.5
            for x in (-10.4, -3.5, 3.5, 10.4): lucarna(c.b, x, beiral_ + (5.8 - 3.9) * inclina + 0.1, 3.9, 0, 1.5, 1.7, 1.8, 'ardosia', 'cs_villa', True, 7, inclina)
    c.telhados.append(trapeiras)


def pilastra(k, u, y0, y1, w=0.27, sai=0.13):
    k.tijolo(u - w, y0 + 0.28, -0.02, u + w, y1 - 0.3, sai, 'CastleStone', sem='tbc')
    k.tijolo(u - w - 0.06, y0, -0.02, u + w + 0.06, y0 + 0.2, sai + 0.07, 'CastleStoneLight', sem='t')
    k.tijolo(u - w - 0.03, y0 + 0.2, -0.02, u + w + 0.03, y0 + 0.28, sai + 0.035, 'CastleStoneLight', sem='t')
    k.tijolo(u - w - 0.03, y1 - 0.3, -0.02, u + w + 0.03, y1 - 0.2, sai + 0.035, 'AgedGold', sem='t')
    k.tijolo(u - w - 0.08, y1 - 0.2, -0.02, u + w + 0.08, y1, sai + 0.09, 'CastleStoneLight', sem='t')


def painel(k, u0, u1, y0, y1):
    k.tijolo(u0, y0, -0.02, u1, y1, 0.05, 'WoodDark', sem='t')
    n = max(1, round((u1 - u0) / 0.75))
    for i in range(n):
        a, c = u0 + (u1 - u0) * i / n + 0.07, u0 + (u1 - u0) * (i + 1) / n - 0.07
        k.almofada(a, c, y0 + 0.08, y1 - 0.08, 0.05, 0.035, 0.05, 1, 'RoofShingleDark')


def moldura(k, u, w, y0, y1, arco):
    m = w / 2
    k.tijolo(u - m - 0.38, y0 - 0.34, -0.02, u + m + 0.38, y0 - 0.16, 0.2, 'CastleStoneLight', sem='t')
    for s in (-1, 1): k.tijolo(u + s * (m + 0.12) - 0.1, y0 - 0.62, -0.02, u + s * (m + 0.12) + 0.1, y0 - 0.34, 0.15, 'CastleStoneLight', sem='t')
    if arco: return
    k.tijolo(u - m - 0.34, y1 + 0.16, -0.02, u + m + 0.34, y1 + 0.32, 0.12, 'CastleStoneLight', sem='t')
    k.tijolo(u - m - 0.42, y1 + 0.32, -0.02, u + m + 0.42, y1 + 0.42, 0.2, 'CastleStoneLight', sem='t')


def empena(b, h=5.4, meia=8.5):
    k, cor = b.k, 'WoodDark'
    topo = lambda u: h * (1 - abs(u) / meia) - 0.34
    k.tijolo(-7.6, 0.08, -0.02, 7.6, 0.36, 0.1, cor, sem='t')
    k.tijolo(-5.0, 1.62, -0.02, 5.0, 1.84, 0.1, cor, sem='t')
    for u in (-5.6, -3.7, -1.5, 1.5, 3.7, 5.6):
        y1 = topo(abs(u) + 0.11)
        k.tijolo(u - 0.11, 0.36, -0.02, u + 0.11, y1, 0.08, cor, sem='tbc')
    k.tijolo(-0.11, 3.5, -0.02, 0.11, topo(0.11), 0.08, cor, sem='tb')
    for s in (-1, 1):
        for p, q in (((s * 3.6, 0.36), (s * 1.6, 1.62)), ((s * 3.8, 1.62), (s * 5.5, 0.36))): k.tube((p[0], p[1], 0.03), (q[0], q[1], 0.03), 0.09, None, 4, cor, (False, False), False)
    n, y = 20, 2.6
    roda = lambda r, z: [(math.sin(math.tau * i / n) * r, y + math.cos(math.tau * i / n) * r, z) for i in range(n)]
    fora, meio, dentro_ = roda(1.02, -0.02), roda(0.98, 0.16), roda(0.76, 0.16)
    fundo = roda(0.74, 0.04)
    for a, c in ((fora, meio), (meio, dentro_), (dentro_, fundo)):
        for i in range(n): k.quad(c[i - 1], c[i], a[i], a[i - 1], 'CastleStoneLight')
    k.pol(fundo[::-1], 'CharLens')
    b.gn.pol(roda(0.73, 0.05)[::-1], 'TorchGlow')
    for w, e in ((0.05, 0.74), (0.74, 0.05)): k.tijolo(-w, y - e, 0.05, w, y + e, 0.1, cor, sem='t')


def fachada(o, c):
    lados = dict(n=(0, 0, 5.8), f=(0, 0, 9.3), s=(0, 0, -11.2), o=(0, -15.0, 0), l=(0, 15.0, 0))
    lados = {q: (x, z, {'n': 0, 'f': 0, 's': 180, 'o': -90, 'l': 90}[q]) for q, (_, x, z) in lados.items()}
    baixo = dict(f=(-14.66, -11.55, -8.85, -6.2, 7.95, 11.4, 14.66), s=(-14.66, -10.3, -5.0, 8.6, 11.6, 14.66), o=(-10.86, -6.3, -0.8, 4.6, 8.96), l=(-10.86, -6.3, -2.9, 2.3, 5.4, 8.96))
    cimas = dict(n=(-14.66, -12.4, -8.0, -4.15, -0.8, 2.4, 5.75, 9.45, 13.2, 14.66), s=(-14.66, -10.7, -7.1, -3.4, -0.2, 3.6, 8.6, 11.6, 14.66), o=(-10.86, -6.3, -0.7, 4.6), l=(-10.86, -6.3, -2.9, 2.3))
    paineis = dict(s=((8.95, 11.25), (11.95, 14.3)), l=((-2.5, 1.9),))

    def faz():
        with c.quadro() as b:
            for lado, (x, z, yaw) in lados.items():
                sinal = {'n': 1, 'f': 1, 's': -1, 'o': 1, 'l': -1}[lado]
                with b.frame(x, 0, z, yaw):
                    for u in baixo.get(lado, ()): pilastra(b.k, u * sinal, 1.98, 5.02)
                    for u in cimas.get(lado, ()): pilastra(b.k, u * sinal, 5.45, 9.02)
                    if lado == 'f': continue
                    meia = 15.0
                    a0, a1 = (-meia, meia) if lado in 'ns' else (-11.2, 5.8) if lado == 'o' else (-5.8, 11.2)
                    us = sorted(u * sinal for u in cimas[lado])
                    for p, q in zip(us, us[1:]):
                        if q - p < 0.9: continue
                        painel(b.d, p + 0.33, q - 0.33, 8.42, 8.94)
                        if lado != 'n' or not any(p < u < q for u in (-6.0, 7.6)): painel(b.k, p + 0.33, q - 0.33, 5.42, 5.76)
                    n = round((a1 - a0) / 0.62)
                    for i in range(n):
                        u = a0 + (a1 - a0) * (i + 0.5) / n
                        if lado == 'o' and abs(u + 8.6) < 1.1: continue
                        b.d.tijolo(u - 0.1, 9.0, -0.03, u + 0.1, 9.2, 0.27, 'CastleStoneLight', sem='t')
                    for p, q in paineis.get(lado, ()):
                        p, q = sorted((p * sinal, q * sinal))
                        painel(b.k, p, q, 5.9, 8.2)
            for f in c.furadas:
                if f['para'] != 'fora' or f['passagem'] or not f['tipo'].startswith('janela'): continue
                x, z, yaw = f['frente']
                with b.frame(x, 0, z, yaw), b.frame(0, 0, f['t'] / 2):
                    moldura(b.k, 0, f['w'], f['lo'], f['hi'], f['tipo'] == 'janela_arco')
            for x, yaw in ((-15.0, -90), (15.0, 90)):
                with b.frame(x, beiral_, -2.7, yaw): empena(b)
            for x, z in ((-14.15, -11.2), (14.15, -11.2), (15.0, -10.35), (-15.0, 4.0)):
                dx, dz = (0, -0.1) if z < -11 else (math.copysign(0.1, x), 0)
                b.k.tube((x + dx, -0.1, z + dz), (x + dx, 9.1, z + dz), 0.07, None, 8, 'CopperWorn')
                for y in (1.4, 3.4, 5.9, 8.2): b.d.tube((x + dx, y, z + dz), (x + dx, y + 0.1, z + dz), 0.1, None, 8, 'VerdigrisDark')
    o.depois.append(faz)
    o.poe('pilha_lenha', 10.1, -11.75, 180, livre='lenha encostada no soco dos fundos'), o.poe('pilha_lenha', -12.5, -11.75, 180, livre='lenha encostada no soco dos fundos')
    presa = 'lanterna presa na pilastra da fachada'
    for x in (-11.55, -8.85, -6.2, 7.95, 11.4): o.item(None, 'lanterna_parede', x, 3.55, 9.43, 0, corpo=c, livre=presa, forca=0.7, alcance=6)
    for z in (-6.3, -0.8, 4.6): o.item(None, 'lanterna_parede', -15.13, 3.55, z, -90, corpo=c, livre=presa, forca=0.7, alcance=6)
    for z in (-6.3, -2.9, 2.3, 5.4): o.item(None, 'lanterna_parede', 15.13, 3.55, z, 90, corpo=c, livre=presa, forca=0.7, alcance=6)
    for x in (-10.3, -5.0, 8.6, 11.6): o.item(None, 'lanterna_parede', x, 3.55, -11.33, 180, corpo=c, livre=presa, forca=0.7, alcance=6)
    for i, z in enumerate((-0.3, 3.85)): o.item(None, 'cs_poster', 15.0, 2.35, z, 90, i + 1, corpo=c, livre='cartaz na fachada, acima do soco de pedra')


def jogos(o, s):
    q = s['salao']
    luz = dict(cor='LureGlow')
    q.poe('cs_tapete', 1.0, -0.3, 0, semente=0), q.poe('cs_tapete', 7.0, -0.3, 0, semente=1), q.poe('cs_passadeira', -3.6, -0.3, 90)
    for x in (-7.6, -4.9, 0.6, 10.75): s['sob_s'].poe('cs_pilar', x, fundoSala - 0.24, 0, livre='coluna na beira do mezanino')
    for x in (-8.6, -4.0, 3.4, 10.75): s['sob_n'].poe('cs_pilar', x, frenteSala + 0.24, 0, livre='coluna na beira do mezanino')
    q.poe('cs_roleta', 1.0, -0.3, 0)
    q.poe('cs_dados', 7.0, -0.3, 0)
    for x, n in ((-2.6, 0), (4.0, 1)): q.poe('cs_mesa_cartas', x, 1.95 if n else 2.0, 0, semente=n)
    for x, z, y in ((-0.2, -1.65, 0), (1.1, -1.65, 0), (2.3, -1.65, 0), (0.4, 1.05, 180), (1.7, 1.05, 180)): q.poe('cs_cadeira', x, z, y, semente=0)
    for x in (-2.6, 4.0):
        for u, v, y in ((-0.86, 0.86, 134), (0, 1.14, 180), (0.86, 0.86, 226)): s['sob_n' if v > 0.9 else 'salao'].poe('cs_cadeira', x + u, 2.0 + v, y, semente=0, livre='cadeira puxada para a borda redonda da mesa')
    q.teto('cs_lustre', 1.0, -0.3, semente=0)
    for x in (-7.2, 7.4): q.teto('cs_lustre', x, -0.3, semente=1)
    p = s['salao']
    p.encosta('cs_cortina_palco', 'l', -0.3, 0.6)
    p.poe('cs_piano', 13.1, -1.85, 0, 0.6)
    p.poe('microfone', 11.8, 0.4, -90, 0.6)
    p.poe('bateria', 13.2, 1.7, -90, 0.6)
    p.luz(11.4, 4.8, -0.3, 'LureGlow', 9, 2.4)
    n = s['sob_n']
    n.encosta('cs_cabine', 'n', -9.2)
    n.encosta('cs_champanhe', 'n', -7.5)
    n.encosta('cs_poster', 'n', 10.6, 1.0, semente=1)
    n.poe('cs_torre_tacas', 11.75, 4.75, 0)
    for u in (-2.2, 2.2, 5.4, 8.05): n.encosta('cs_arandela', 'n', u, 1.8)
    for x in (-10.5, -5.5, 0, 6.5, 12.5): n.luz(x, 3.4, 4.2, 'LureGlow', 8, 1.3)
    m = s['sob_s']
    for u in (-8.9, -6.4): m.encosta('cs_cabine', 's', u)
    m.encosta('cs_arandela', 's', -7.65, 1.8)
    for k in range(2): m.encosta('cs_bar_fundo', 's', 5.0 + 3.02 * k, semente=k)
    balcoes = [m.poe('cs_balcao', 4.5 + 2.0 * k, -4.24, 0, semente=k) for k in range(3)]
    for x in (4.2, 5.2, 6.2, 7.2, 8.2, 9.2): q.poe('cs_banqueta', x, -3.42, 180)
    o.sobre(balcoes[0], 'cs_balde', -0.5, 0), o.sobre(balcoes[1], 'cs_balde', 0.45, 0)
    for x in (-8.0, -2.4, 1.6, 6.5, 12.6): m.luz(x, 3.3, -4.6, 'LureGlow', 8, 1.4)
    w = s['sob_o']
    w.encosta('cs_roda_sorte', 'o', -0.6)
    w.encosta('cs_poster', 'o', 4.4, 1.0, semente=0)
    for z in (-3.6, 2.6): w.luz(-13.2, 3.3, z, 'LureGlow', 8, 1.4)
    g = s['niqueis']
    for k in range(8): g.encosta('cs_caca_niquel', 'n', -13.5 + 1.15 * k, semente=k)
    for k in (0, 2, 3, 5, 7): g.poe('cs_banqueta', -13.5 + 1.15 * k, 7.6, 180)
    for k in range(2): g.encosta('cs_caca_niquel', 's', -9.9 + 1.2 * k, semente=k + 1)
    for x in (-12.4, -9.2, -6.0): g.teto('cs_pendente', x, 6.9)
    e = s['vestibulo']
    e.poe('cs_passadeira', 0, 7.25, 0)
    e.encosta('cs_poster', 'o', 7.25, 1.0, semente=2)
    e.teto('cs_pendente', 0, 7.25)
    e.encosta('cs_champanhe', 's', -3.0), e.canto('planta_vaso', 'nl', 'n')
    h = s['chapelaria']
    h.poe('com_cadeira', 4.9, 7.4, -90)
    h.encosta('roupas_gancho', 'l', 6.9, 0.9), h.encosta('malas', 'n', 6.0), h.teto('cs_pendente', 6.2, 7.2)


def servico(o, s):
    for n, x, lado in (('toalete_a', 8.98, 'l'), ('toalete_b', 13.82, 'o')):
        t = s[n]
        t.poe('cs_reservado', x, 7.98, 180, semente=0)
        t.encosta('cs_lavatorio', lado, 7.78)
        t.teto('cs_pendente', (t.caixa[0] + t.caixa[1]) / 2, 7.0)
        t.saque(t.caixa[0] + (2.3 if lado == 'l' else 0.6), 6.3, 'Bathroom', 0.5)
    q = s['seguranca']
    q.encosta('cs_monitores', 's', -12.9), q.poe('cadeira_escritorio', -12.9, -9.0, 180)
    q.encosta('armario_armas', 'o', -8.35)
    q.caixa_saque('arsenal', 'l', -9.05), q.teto('cs_pendente', -12.2, -8.4)
    q.saque(-11.0, -10.2, 'Armory', 0.5)
    k = s['contagem']
    k.poe('cs_contagem', -7.32, -8.6, 0), k.poe('cs_cadeira', -7.32, -7.55, 180)
    k.encosta('cofre_grande', 's', -8.9), k.caixa_saque('familia', 's', -5.72)
    k.teto('cs_pendente', -7.4, -8.7), k.saque(-9.1, -8.5, 'Gold', 0.35), k.saque(-5.5, -9.2, 'Gold', 0.35)
    k.encosta('arquivo_aco', 'n', -8.05), k.encosta('arquivo_aco', 'n', -5.35, semente=1), k.encosta('civ_estante', 'n', -6.65), k.poe('cs_passadeira', -7.32, -8.4, 90)
    k.encosta('com_quadro', 'l', -9.7, 1.5, semente=4), k.encosta('cs_poster', 'o', -8.75, 1.45, semente=1)
    b = s['caixa']
    b.poe('cs_gaiola', -2.4, -6.3, 0, livre='gaiola encaixada no vão aberto da parede')
    b.encosta('cofre_grande', 's', -3.9), b.encosta('arquivo_aco', 's', -1.9), b.teto('cs_pendente', -2.4, -8.8)
    for x in (-2.95, -1.5): b.poe('cadeira_escritorio', x, -7.75, 0)
    b.saque(-2.7, -9.1, 'Gold', 0.4)
    v = s['servico']
    v.encosta('carrinho_carga', 'o', -8.1), v.teto('cs_pendente', 1.5, -8.6)
    r = s['vestiario']
    for i in range(4): r.encosta('armario_vestiario', 'n', 4.3 + 0.9 * i, semente=i)
    r.poe('banco', 6.1, -8.5, 0), r.encosta('com_quadro', 'o', -10.0, 1.2, semente=6)
    r.caixa_saque('roupas', 's', 6.7), r.teto('cs_pendente', 5.5, -8.6), r.saque(7.2, -9.4, 'Clothing', 0.5)
    for n in ('escada0', 'escada1'): s[n].luz(12.2, 3.0, -8.6, 'LureGlow', 8, 1.6)


def andarAlto(o, s):
    a = s['alto']
    for x, n in ((-4.0, 0), (1.1, 1)):
        a.poe('cs_poquer', x, -8.6, 0, semente=n)
        for u, v, y in ((-0.6, -1.08, 0), (0.6, -1.08, 0), (-0.6, 1.08, 180), (0.6, 1.08, 180), ((-1.64, 0, 90) if n else (1.64, 0, -90))): a.poe('cs_cadeira', x + u, -8.6 + v, y, semente=1 - n)
        a.teto('cs_pendente', x, -8.6)
    a.poe('cs_champanhe', -0.65, -10.4, 0), a.encosta('com_quadro', 'l', -8.6, 1.2, semente=2)
    a.luz(-1.4, 2.8, -8.6, 'LureGlow', 9, 1.6)
    a.saque(-1.4, -9.5, 'Bar', 0.4), a.saque(3.0, -10.2, 'Gold', 0.35)
    g = s['gerencia']
    g.lareira('o', -8.6, 14.0, 'lareira_nobre')
    m = g.poe('escrivaninha', -9.6, -9.0, 0)
    g.poe('poltrona', -9.6, -7.85, 180), g.poe('poltrona', -12.1, -9.5, -70)
    g.poe('com_tapete', -12.0, -8.7, 90)
    g.encosta('com_estante_livros', 's', -10.7), g.encosta('com_quadro', 'n', -9.0, 1.3, semente=5)
    g.caixa_saque('familia', 'n', -12.55), g.teto('cs_pendente', -10.8, -8.6), g.saque(-8.1, -10.1, 'Office', 0.4)
    c = s['camarim']
    c.encosta('com_penteadeira', 'o', -9.0), c.poe('cs_banqueta', 4.95, -9.0, -90), c.encosta('biombo', 'l', -9.2)
    c.teto('cs_pendente', 5.8, -8.6), c.saque(4.5, -7.2, 'Clothing', 0.5)
    n, t, w = s['gal_n'], s['gal_s'], s['gal_o']
    for u in (-8.0, -4.2, 2.4, 5.8, 9.4): n.encosta('cs_arandela', 'n', u, 1.8)
    for u in (-9.2, 3.5, 9.6): t.encosta('cs_arandela', 's', u, 1.8)
    for u in (0.8, -0.8): w.encosta('cs_arandela', 'o', u - 1.0, 1.8)
    t.encosta('com_quadro', 's', 10.8, 1.2, semente=1), t.encosta('com_quadro', 's', -8.0, 1.2, semente=3)
    w.poe('cs_champanhe', -14.1, 4.8, 0), w.poe('planta_vaso', -14.0, -5.6, 0)
    for x in (-9.0, -2.5, 4.0, 10.5): n.luz(x, 2.8, 4.2, 'LureGlow', 8, 1.3), t.luz(x, 2.8, -4.9, 'LureGlow', 8, 1.2)


def gente(o, s):
    for n, x, z, y, quem, coleira in (('salao', 9.6, 2.2, -90, 'capanga', 12), ('sob_s', -3.0, -4.6, 0, 'capanga', 11), ('sob_o', -13.2, -4.4, 90, 'capanga', 10), ('niqueis', -7.0, 6.6, 90, 'capanga', 9), ('gal_n', 0.6, 4.2, 180, 'capanga', 12), ('gal_s', 9.6, -4.9, 0, 'capanga', 12), ('alto', -1.4, -8.0, 0, 'capanga_pesado', 9), ('seguranca', -12.0, -8.2, 90, 'capanga', 7), ('contagem', -5.6, -8.7, -90, 'capanga_serrada', 7), ('vestiario', 4.4, -8.9, -90, 'capanga', 8)): s[n].posto(x, z, y, quem, coleira)
    s['terraco'].posto(-9.0, 7.4, 0, 'capanga_atirador', 8)
    for x in (-5.6, 5.6): o.posto(x, 12.6, 0, 'capanga', 12)
    for n in ('seguranca', 'contagem'):
        q = s[n]
        x0, x1, z0, z1 = q.caixa
        o.ponto(q, 'gancho', 'sala_proibida', (x0 + x1) / 2, q.y, (z0 + z1) / 2, 0, (x1 - x0) / 2, (z1 - z0) / 2)
    s['sob_s'].saque(9.9, -5.2, 'Bar', 0.45), s['sob_s'].saque(4.0, -5.1, 'Bar', 0.4), s['salao'].saque(4.9, 0.9, 'Gold', 0.5), s['chapelaria'].saque(7.0, 6.4, 'Clothing', 0.5), s['niqueis'].saque(-4.6, 6.3, 'Gold', 0.45)


def cassino():
    o = Obra('mansao_cassino', 'TUNDRA/', 'Cassino Bellacorte')
    c = o.corpo('cassino', 0, 0, fora=[(1.15, 'cs_villa_base'), (None, 'cs_villa')], te=0.5, cor_soco='CastleStoneDark')
    salas(c)
    vaos(c)
    estrutura(o, c)
    fachada(o, c)
    if 'nu' not in args():
        jogos(o, c.salas)
        servico(o, c.salas)
        andarAlto(o, c.salas)
        gente(o, c.salas)
        o.item(None, 'cs_marquise', 0, 4.4, 9.3, 0, corpo=c, livre='marquise presa na fachada, por cima das colunas e da porta')
        for x in (-3.75, 3.75): o.item(None, 'cs_coluna', x, terreo, 11.35, 0, corpo=c, livre='coluna no canto do pórtico, segurando a marquise')
        o.item(None, 'cs_letreiro', 0, cima + 1.04, 9.0, 0, corpo=c, livre='letreiro de pé em cima da mureta do terraço')
        for i, x in enumerate((-12.9, 9.75)): o.item(None, 'cs_poster', x, 2.02, 9.3, 0, i, corpo=c, livre='cartaz na fachada, acima da base de pedra')
    neva(o, 0.42, 0.5, 0.12, menos=((0, 12.5, 4.6), (2.4, -12.3, 4.6), *[(x + d, 1.8, 0.6) for x in (-10.4, -3.5, 3.5, 10.4) for d in (-1.35, 1.35)]))
    def pe():
        b = bloco('verde_neve_pe')
        for i, pts in enumerate((((-15.3, 9.5), (-4.7, 9.5)), ((4.7, 9.5), (15.3, 9.5)), ((15.2, 9.4), (15.2, -11.3)), ((15.2, -11.4), (7.6, -11.4)), ((-0.7, -11.4), (-15.2, -11.4)), ((-15.2, -11.3), (-15.2, 0.2)), ((-15.2, 3.9), (-15.2, 9.4)))):
            beira_neve(b, pts, -0.12, 1.15, 0.5, (-1,), 5 + i, vaos=((10.1, -11.9, 0.7), (-12.5, -11.9, 0.7)))
    o.depois.append(pe)
    o.vistas += [('frente', (3, 2.4, 29), (0, 5.6, 5), 20), ('quina', (25, 3.2, 22), (4, 5.4, 2), 20), ('leste', (34, 7, -9), (6, 5.2, 0), 20), ('oeste', (-31, 6, 16), (-4, 5.2, 0), 20), ('fundos', (-16, 6, -30), (0, 5.2, -6), 20), ('porta', (3.6, 2.2, 17.5), (-0.6, 3.6, 9), 16), ('servico', (8.5, 2.6, -18), (2.4, 2.6, -11), 14), ('mezanino', (-13.2, 7.1, 3.9), (4, 2.6, -1.5), 14), ('salao', (-4.4, 2.9, 1.6), (8, 2.4, -1.0), 14), ('palco', (4.6, 3.2, 1.6), (14, 3.2, -0.9), 14), ('bar', (1.4, 2.8, -1.8), (8, 2.2, -5.6), 12), ('escadaria', (3.2, 2.9, -2.6), (-11, 3.8, -0.2), 14), ('guiche', (-1.0, 2.8, -2.6), (-2.5, 2.5, -6.4), 12), ('galeria', (9.0, 7.1, -4.4), (-4, 6.6, -6.0), 12), ('escadinha', (14.0, 7.0, -7.0), (9.0, 4.6, -9.6), 12), ('soteta', (13.9, 2.8, -9.9), (9.5, 2.9, -10.0), 12), ('empena', (26, 9, -2), (15, 9, -3), 16), ('contagem', (-5.6, 2.9, -7.2), (-8.4, 2.0, -10.0), 12)]
    o.termina()


if __name__ == '__main__' and 'mansao_cassino' in args(): cassino()
