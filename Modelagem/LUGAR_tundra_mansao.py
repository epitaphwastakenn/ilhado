from LUGAR_tundra_mansao_vidro import *
from OFICINA_mapas import *
from OFICINA_chao import Chao, pisosDeChao, suaviza, normais
from OFICINA_acervo_forma import canteiro_de, bananeiraDe, vasoPlanta
from OFICINA_acervo_tundra_neve import neva, monte_neve
from ABISMO_leitor import le as le_peca
import OFICINA_acervo_cidade_porto, OFICINA_acervo_cidade_comercio, OFICINA_acervo_cidade_ordem, OFICINA_acervo_ilha_balneario, OFICINA_acervo_ilha_estrada, OFICINA_acervo_ilha_aero, OFICINA_acervo_ilha_campo, OFICINA_acervo_ilha_pesca, OFICINA_acervo_tundra_jardim, OFICINA_acervo_tundra_rua

pecas = {'mansao_casa': (0, 0, 46, 34, 17, 'PlasterCream'), 'mansao_cassino': (44, -2, 30, 24, 11, 'Velvet'), 'mansao_adega': (-42, -6, 22, 18, 7, 'CastleStone')}
muroPts = [(38, 86), (82, 44), (82, -44), (40, -84), (-26, -84), (-66, -46), (-84, -28), (-84, 44), (-38, 86)]
guaritas = [(10.6, 85.4), (-10.6, 85.4)]
anel = [(-11, 34), (-60, 34), (-60, -30), (52, -30), (63.5, -16), (63.5, 34), (11, 34)]
garagem, guarda, estufa, labirinto, mausoleu, pouso = (52, 45.4), (-46, 45.4), (34, -46), (0, -52), (-20, -73), (67, -32)
tunel = (-59, -62)
pisosDeChao['tj_pedra'] = dict(pisosDeChao['paralelepipedo'], malha=('fiada', 1.25, 1.0), tons=('StoneBlockDark', 'StoneBlock', 'StoneBlockDark', 'RockMid'))
pisosDeChao['tj_laje'] = dict(pisosDeChao['laje'], malha=('fiada', 1.7, 1.2))
pisosDeChao['tj_pisada'] = dict(ordem=2, alto=0.03, tons=('SnowShadow',), macia=0.5)
pisosDeChao['tj_estufa'] = dict(pisosDeChao['xadrez_pedra'], malha=('xadrez', 0.75, 0.75), tons=('FloorTile', 'Clay'), guia=None)
passo, cols, lins = 3.0, 7, 7
montes = [(27, 66, 7, 6, 0.9), (-27, 66, 7, 6, 0.8), (72, 14, 3, 12, 0.7), (-72, 8, 5, 14, 1.0), (-74, -22, 4, 4, 0.8), (62, -58, 5, 5, 0.9), (-35, -48, 6, 6, 0.9), (20, 24, 2.4, 1.6, 0.35), (-20, 24, 2.4, 1.6, 0.35), (4, -76, 5, 1.5, 0.5)]

pedraVila = dict(topo='CastleStoneLight', moldura='CastleStone', vao='CastleStoneLight', descasca=False)
estilos['tj_villa'] = dict(estilos['nave'], base='CastleStoneLight', tons=('CastleStoneLight',), raros=('CastleStoneLight',), tinta=0.0, relevo=0.0, **pedraVila)
estilos['tj_reboco'] = dict(estilos['tj_villa'], base='PlasterCream', tons=('PlasterCream',), raros=('PlasterCream',), vao='CastleStoneLight')
estilos['tj_base'] = dict(estilos['castelo'], base='CastleStone', tons=('CastleStone', 'StoneDust', 'StoneBlock'), raros=('CastleStone',), tinta=0.0, relevo=0.0, **pedraVila)
estilos['tj_ardosia'] = dict(estilos['ardosia'], base='RoofSlateDark', tons=('RoofSlateDark', 'RoofSlate'), raros=('RoofSlateDark',), topo='RoofSlateDark', moldura='RoofSlateDark', cume='RoofSlateDark', tinta=0.0, relevo=0.0)


def existe(nome): return os.path.exists(os.path.join(root, 'Assets', 'Ilhado', 'Modelos', 'TUNDRA', nome + '.bytes'))


def covas_dos_filhos(o):
    cavadas = []
    for nome, x, z, yaw in (('mansao_adega', -42, -6, 0), ('mansao_tunel', *tunel, 180)):
        if not existe(nome):
            print('AVISO: exporte', nome, 'antes, senão o terreno entra no subsolo dela')
            continue
        for q in le_peca('TUNDRA/' + nome):
            if q.campos[0] != 'cova': continue
            giro, hx, borda, hz = map(float, q.campos[2:6])
            p = at(x, 0, z, yaw) @ Vector((q.pivo[0], 0, q.pivo[2]))
            o.ponto(None, 'cova', '', p.x, float(q.pivo[1]), p.z, giro + yaw, hx, borda, hz)
            cavadas.append((p.x, p.z, hx, hz, float(q.pivo[1]), borda, giro + yaw))
    return cavadas


def junta(o):
    for nome, (x, z, w, d, h, cor) in pecas.items():
        o.peca(nome, x, z, 0, w, d, y=0)
        o.ponto(None, 'marca', 'RoofSlateDark', x, 0, z, 0, w * 0.95, 0, d * 0.95)
        if existe(nome): continue

        def faz(x=x, z=z, w=w, d=d, h=h, cor=cor): bloco('previa_' + nome).k.tijolo(x - w / 2, 0, z - d / 2, x + w / 2, h, z + d / 2, cor)
        if '-caixas' in args(): o.depois.append(faz)
    o.peca('mansao_tunel', *tunel, 180, y=0)


def ruas(o):
    chao = Chao(o, raio=3.0)
    chao.rua([(0, 90), (0, 50)], 7, 'tj_pedra', calcada=2.4, piso_calcada='tj_laje', nome='alameda')
    chao.portao(0, 90, 0, 7)
    chao.rua(anel, 4.6, 'tj_pedra', curva=9, nome='volta da casa')
    chao.praca((0, 40, 15), 'tj_pedra', raio=2.5, nome='pátio da fonte')
    chao.praca((0, 40, 6.6), 'xadrez_pedra', ordem=8, raio=0.0, nome='roda da fonte', alto=0.09, tons=('CastleStoneLight', 'BasaltDark'))
    chao.calcada([(0, 26.5), (0, 23.3)], 7.0, 'tj_laje', nome='entrada da casa')
    chao.calcada([(44, 32.5), (44, 12.0)], 5.0, 'tj_laje', nome='entrada do cassino')
    chao.calcada([(-43, 32.5), (-43, 7.3)], 3.0, 'tj_laje', nome='entrada da adega')
    chao.calcada([(-58, 0.0), (-53.2, 0.0)], 2.2, 'tj_laje', nome='doca da adega')
    chao.praca((40.0, 64.0, 35.5, garagem[1] - 4.55), 'tj_pedra', raio=0.6, nome='pátio da garagem')
    chao.praca((-52.0, -40.0, 35.5, guarda[1] - 3.95), 'tj_pedra', raio=0.6, nome='frente da guarda')
    chao.praca((*pouso, 8.6), 'concreto', raio=0.4, nome='heliponto')
    chao.calcada([(54.5, -30), (59.2, -31)], 2.6, 'tj_laje', nome='caminho do pouso')
    chao.calcada([(0, -28.4), (0, -23.3)], 3.6, 'tj_laje', nome='terraço')
    chao.calcada([(49.7, -14.05), (61.6, -14.05)], 2.0, 'tj_laje', nome='serviço do cassino')
    for x, z in ((49.7, -14.05), (0, 23), (44, 11.7), (-43, 7), (-53.2, 0), (0, -23), (-20, mausoleu[1] + 5.5)): chao.chega(x, z, 1.5)
    x, z = labirinto
    chao.calcada([(0, -31.6), (0, z + lins * passo / 2 + 0.9)], 2.4, 'laje_rasa', solta=(1,), ponta='redonda', nome='labirinto')
    chao.calcada([(-20, -31.6), (-20, mausoleu[1] + 5.52)], 2.4, 'laje_rasa', nome='caminho do mausoléu')
    chao.calcada([(-20, -66), (34, -66), (34, estufa[1] - 7.4)], 2.2, 'laje_rasa', curva=4, nome='caminho de trás')
    chao.calcada([(0, -66), (0, z - lins * passo / 2 - 0.9)], 2.2, 'laje_rasa', solta=(1,), ponta='redonda', nome='saída do labirinto')
    chao.calcada([(34, -31.6), (34, estufa[1] + 7.4)], 2.4, 'laje_rasa', nome='caminho da estufa')
    chao.praca((estufa[0] - 4.1, estufa[0] + 4.1, estufa[1] - 7.45, estufa[1] + 7.45), 'tj_estufa', raio=0.0, nome='estufa', alto=0.07)
    bx, bz, _, _ = brecha()
    chao.trilha([(bx, bz - 7), (bx, bz + 6), (22, -66)], 1.7, 'tj_pisada', solta=(0,), ponta='redonda', nome='trilha do muro caído')
    for p in ciprestes(): chao.canteiro((p[0], p[1], 0.9))
    r = 5.6
    chao.risca([(pouso[0] + math.cos(math.tau * q / 40) * r, pouso[1] + math.sin(math.tau * q / 40) * r) for q in range(41)], 0.35, 'EyeWhite')
    for u in (-1.5, 1.5): chao.risca([(pouso[0] + u, pouso[1] - 2.4), (pouso[0] + u, pouso[1] + 2.4)], 0.6, 'EyeWhite')
    chao.risca([(pouso[0] - 1.2, pouso[1]), (pouso[0] + 1.2, pouso[1])], 0.6, 'EyeWhite')
    chao.prepara()
    return chao


def ciprestes(): return [(s * 7.7, z) for s in (-1, 1) for z in (56.5, 62, 67.5, 73, 78.5)]


def trechos():
    for a, c in zip(muroPts, muroPts[1:]): yield a, c
    yield (12.75, 86), muroPts[0]
    yield muroPts[-1], (-12.75, 86)


def modulos_do_muro():
    for a, c in trechos():
        L = math.dist(a, c)
        n = max(1, round(L / 5.6))
        yaw = math.degrees(math.atan2(-(c[1] - a[1]), c[0] - a[0]))
        for q in range(n):
            t = (q + 0.5) / n
            yield a, c, q, n, L / n, a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t, yaw


def brecha():
    m = min((q for q in modulos_do_muro() if q[0] == (40, -84)), key=lambda q: abs(q[5] - 25))
    return m[5] - m[4] / 2, m[6], m[4] * 2, m[7]


def muros(o):
    encaixe = 'módulo do muro encaixado no pilar vizinho'
    bx, bz, larg, giro = brecha()
    postos = {}
    for a, c, q, n, comp, x, z, yaw in modulos_do_muro():
        u = ((c[0] - a[0]) / math.dist(a, c), (c[1] - a[1]) / math.dist(a, c))
        for k in (q, q + 1):
            p = (round(a[0] + (c[0] - a[0]) * k / n, 2), round(a[1] + (c[1] - a[1]) * k / n, 2))
            postos.setdefault(p, (yaw, k in (0, n)))
        if z == bz and abs(x - bx) < comp: continue
        o.poe('tj_muro', x, z, yaw, y=0, livre=encaixe, semente=q % 3, comp=round(comp - 0.72, 2))
    for (x, z), (yaw, quina) in postos.items():
        if abs(x) < 13 and z > 80 or math.dist((x, z), (bx, bz)) < 1: continue
        o.poe('tj_pilar', x, z, yaw, y=0, livre=encaixe, semente=1 if quina or round(x + z) % 3 == 0 else 0)
    for s in (-1, 1):
        o.poe('tj_muro', s * 7.05, 86, 0, y=0, livre=encaixe, comp=2.4)
        o.poe('tj_muro_quebrado', bx + s * (larg / 2 - 1.35), bz, 0 if s < 0 else 180, y=0, livre=encaixe)
    for x, z, g, i in ((bx - 3.0, bz - 2.0, 20, 0), (bx + 3.1, bz + 1.9, 130, 1), (bx + 3.4, bz - 2.4, 250, 2), (bx - 3.4, bz + 2.1, 70, 1)): o.poe('tj_pedras', x, z, g, semente=i)
    o.passagem('muro caído', bx, 0, bz, 0, 3.0)
    o.poe('tj_portao', 0, 86, 0, y=0, livre='portão por cima da alameda, as folhas abrem para dentro')


def torre_do_portao(o, i, x, z):
    c = o.corpo('guarita_%s' % 'lo'[i], x, z, 0, fora='tj_villa', te=0.42 if i else 0.43, cor_soco='CastleStoneDark')
    lado, s = ('o', 1) if i == 0 else ('l', -1)
    q = c.sala('vigia', -1.7, 1.7, -1.7, 1.7, 0.2, 2.9, piso='lajota', parede='reboco_creme', teto='PlasterWhite', cobre=0.4)
    t = c.sala('mirante', -2.1, 2.1, -2.1, 2.1, 4.0, ceu=True, sob=True, piso='lajota', laje=0.5)
    c.porta('vigia', 'fora', 's', -s * 0.7, 1.25, 2.45)
    c.janela('vigia', 'n', 0, 1.2, 1.2, 1.1)
    c.janela('vigia', lado, 0.2, 1.2, 1.2, 1.1)
    c.parapeito(t, 1.0, 0.24)
    c.escada('fora', 'mirante', s * 0.0 + (8.42 if i == 0 else -8.42), -0.95, 'o' if i == 0 else 'l', 1.5, material='pedra', guarda='ferro')
    for u in (-1.96, 1.96):
        for v in (-1.96, 1.96): c.solido(u - 0.14, u + 0.14, v - 0.14, v + 0.14, 4.0, 7.0, 'CastleStoneLight')
    for v in (-1.96, 1.96):
        c.solido(-2.1, 2.1, v - 0.14, v + 0.14, 7.0, 7.25, 'WoodDark')
        c.solido(v - 0.14, v + 0.14, -2.1, 2.1, 7.0, 7.25, 'WoodDark')
    c.chapeu(7.25, 2.3, 'tj_ardosia', 0.5)
    q.encosta('ic_radio_base', 'n', s * 0.9)
    q.poe('cadeira', s * 0.9, 0.6, 0, livre='cadeira puxada para a mesa do rádio')
    q.luz(0, 2.3, 0, 'TorchGlow', 7, 1.8)
    q.saque(-s * 1.2, -0.2, 'Office', 0.5)
    t.luz(0, 2.1, 0, 'TorchGlow', 9, 1.6)
    t.posto(0, 0.9, 0, 'capanga_atirador', 3)
    return c


def telheiro(c, y, w, d, h): c.telhado(-w, w, -d, d, y, h, 'x', 'tj_ardosia', 0.6)


def casa_dos_carros(o):
    c = o.corpo('garagem', *garagem, 180, fora=[(1.1, 'tj_villa'), (None, 'tj_reboco')], te=0.5, cor_soco='CastleStoneDark')
    q = c.sala('carros', -11.6, 11.6, -4, 4, 0.2, 4.0, piso='nobre', parede='reboco_creme', teto='PlasterWhite', vigas='z')
    vagas = [-9.2, -4.6, 0, 4.6, 9.2]
    for u in vagas: c.abre('carros', 'fora', 'n', u, 3.5, 3.3, tipo='arco')
    c.porta('carros', 'fora', 'l', -2.6, 1.3, 2.5)
    for u in vagas: c.janela('carros', 's', u, 1.8, 1.3, 2.2)
    c.janela('carros', 'o', 0, 2.0, 1.4, 1.6)
    telheiro(c, 4.7, 11.6, 4, 3.0)
    for u, nome, i in zip(vagas, ('tj_carro', 'tj_carro_capa', 'tj_carro', 'tj_carro', 'tj_carro_capa'), (1, 0, 0, 3, 1)): q.poe(nome, u, 0.15, 0, semente=i)
    for u in (-6.9, 6.9): q.encosta('com_arandela', 's', u, 2.3)
    q.encosta('est_armario_oleo', 's', 0.0)
    q.encosta('bancada_oficina', 's', 6.9)
    q.encosta('est_expositor_pneus', 's', -2.3)
    q.encosta('pesca_muamba', 's', 2.3)
    for u in (-6.9, 0, 6.9): q.luz(u, 3.3, 0.5, 'TorchGlow', 11, 2.4)
    q.caixa_saque('ferramentas', 's', -6.9)
    q.saque(-2.3, -2.2, 'Garage', 0.6)
    q.saque(6.9, -2.2, 'Tools', 0.6)
    q.posto(2.3, 2.6, 0, 'capanga', 12)
    o.ponto(q, 'gancho', 'pacote', 2.3, 0.2, -2.1, 0)
    for u in (-6.9, -2.3, 2.3, 6.9): o.item(None, 'lanterna_parede', u, 2.5, 4.52, 0, corpo=c, livre='lanterna presa na parede entre as portas')
    return c


def casa_da_guarda(o):
    c = o.corpo('guarda', *guarda, 180, fora=[(3.6, 'tj_villa'), (None, 'tj_reboco')], te=0.45, cor_soco='CastleStoneDark')
    q = c.sala('plantao', -5, 5, -3.4, 3.4, 0.2, 3.2, piso='tabua', parede='tabua', teto='PlasterCream', vigas='z')
    t = c.sala('dormitorio', -5, 5, -3.4, 3.4, 3.9, 2.8, piso='tabua', parede='reboco_creme', teto='PlasterCream')
    c.escada('plantao', 'dormitorio', -2.7, -2.5, 'l', 1.6, material='madeira', guarda='madeira')
    c.porta('plantao', 'fora', 'n', 0, 1.4, 2.5)
    c.porta('plantao', 'fora', 'o', 1.6, 1.3, 2.5)
    for u in (-3.4, 3.2): c.janela('plantao', 'n', u, 1.7, 1.5, 0.95), c.janela('dormitorio', 'n', u, 1.5, 1.3, 0.95)
    c.janela('dormitorio', 's', -3.2, 1.5, 1.3, 0.95)
    for a in 'o': c.janela('dormitorio', a, 0, 1.5, 1.3, 0.95)
    telheiro(c, 7.2, 5, 3.4, 2.8)
    q.lareira('l', 1.4, 11.0)
    q.poe('poltrona', 2.6, 1.3, 90)
    m = q.poe('mesa_redonda', -2.6, -0.4)
    for g, (dx, dz) in ((0, (0, -0.95)), (180, (0, 0.95)), (-90, (0.95, 0))): q.poe('cadeira', -2.6 + dx, -0.4 + dz, g)
    o.sobre(m, 'com_radio', 0.2, 0.1, 0)
    q.encosta('armario_armas', 'o', -2.0)
    q.caixa_saque('arsenal', 'n', -1.75)
    q.saque(1.6, 2.6, 'Armory', 0.6)
    q.saque(-4.2, 2.8, 'Kitchen', 0.5)
    for u in (-2.6, 2.4): q.luz(u, 2.7, 0.4, 'TorchGlow', 9, 2.2)
    q.posto(0.6, 0.4, 0, 'capanga_serrada', 12)
    o.ponto(q, 'gancho', 'entrega', -0.9, 0.2, 2.5, 180)
    [t.poe('cama_solteiro', u, 2.3, 180) for u in (-2.9, -1.3, 0.4, 2.0)]
    t.encosta('armario_vestiario', 'l', 2.6)
    t.encosta('armario_vestiario', 'l', 1.7, semente=1)
    t.caixa_saque('familia', 'o', -0.6)
    t.saque(-4.3, 2.8, 'Bedroom', 0.5)
    t.luz(-2.4, 2.3, 0, 'TorchGlow', 9, 2.0), t.luz(2.4, 2.3, 0.6, 'TorchGlow', 8, 1.8)
    t.posto(-2.0, 0.2, 90, 'capanga', 8)
    o.ponto(t, 'gancho', 'sala_proibida', 0, 3.9, 0, 0, 4.9, 3.3)
    o.item(None, 'lanterna_parede', 1.35, 2.2, 3.87, 0, corpo=c, livre='lanterna presa na parede ao lado da porta')
    return c


def mausoleu_da_familia(o):
    c = o.corpo('mausoleu', *mausoleu, 0, fora='castelo', te=0.5)
    q = c.sala('cripta', -2.7, 2.7, -2.9, 2.9, 0.2, 4.2, piso='nobre', parede='nobre', teto='CastleStoneLight')
    c.sala('portico', -3.2, 3.2, 3.4, 5.5, 0.2, ceu=True, sob=True, piso='nobre', laje=0.4)
    c.porta('cripta', 'fora', 'n', 0, 1.7, 2.8)
    for s in 'lo': c.janela('cripta', s, 0, 0.9, 1.9, 1.5, tipo='vitral')
    for u in (-2.75, -1.45, 1.45, 2.75): c.solido(u - 0.2, u + 0.2, 4.75, 5.15, 0.2, 4.4, 'CastleStoneLight')
    c.solido(-3.2, 3.2, 4.65, 5.25, 4.4, 4.9, 'CastleStoneLight')
    for u in (-2.95, 2.95): c.solido(u - 0.25, u + 0.25, 3.4, 4.65, 4.4, 4.9, 'CastleStoneLight')
    c.telhado(-2.7, 2.7, -2.9, 4.75, 4.9, 1.9, 'z', 'tj_ardosia', 0.4)
    for u in (-1.35, 1.35): o.item(None, 'lanterna_parede', u, 2.3, 3.43, 0, corpo=c, livre='lanterna presa na parede ao lado da porta')
    q.poe('sarcofago', 0, -1.3, 0)
    for u in (-1.7, 1.7): q.poe('castical_alto', u, -2.3), q.poe('castical_alto', u, 0.9)
    q.luz(0, 2.6, 0, 'TorchGlow', 9, 2.0)
    q.caixa_saque('nobre', 'l', 2.0)
    q.saque(-2.0, 2.0, 'Gold', 0.5)
    q.posto(0, 1.6, 0, 'capanga', 6)
    return c


def lustre_de_jardim(b, x, z, teto, y):
    with dentro(b) as p:
        p.cano([(x, teto, z), (x, y + 0.1, z)], 0.014, 'AgedGold', 5)
        p.torno([(0.05, y + 0.12), (0.2, y + 0.06), (0.22, y + 0.02), (0.05, y)], 'AgedGold', 12, (x, 0, z))
        p.torno([(0.06, y + 0.01), (0.17, y - 0.1), (0.15, y - 0.26), (0.03, y - 0.34)], 'TorchGlow', 12, (x, 0, z), em='g')


def horta_da_nonna(o):
    x, z = estufa
    for s in (-1, 1):
        o.poe('ic_horta', x + s * 2.8, z + s * 2.7, 0, semente=0)
        o.poe('tj_citro', x + s * 3.4, z - s * 5.6, semente=int(s > 0))
        o.poe('tj_citro', x + s * 3.4, z + s * 5.6, semente=int(s < 0))


def verde_da_estufa(o):
    x, z = estufa
    vidraca('estufa', x, z, 0, 8.6, 14.6, 0.07, 2.9, 2.3, 'VerdigrisDark', 0.55, 'Brick', ((1.8, 2.5), (1.8, 2.5)), 2.1, 0.7, 0.45)
    b = bloco('verde_estufa')
    for s in (-1, 1):
        for v, estilo in ((-2.7 * s, 'tropical'),):
            cx_, cz_ = x + s * 2.75, z + v
            canteiro_de(b, [(cx_ - 1.25, cz_ - 1.5), (cx_ + 1.25, cz_ - 1.5), (cx_ + 1.25, cz_ + 1.5), (cx_ - 1.25, cz_ + 1.5)], estilo, 'tijolo', h=0.42, y=0.07, semente=int(s + v * 3 + 9), cheio=0.14)
            b.solido(cx_ - 1.3, 0, cz_ - 1.55, cx_ + 1.3, 0.5, cz_ + 1.55)
    bananeiraDe(b, [(x + 3.0, 0.4, z - 3.0)], semente=3, folhas=6, n=5)
    for i, (u, v, planta) in enumerate(((3.6, 0.0, 'costela'), (-3.6, 0.0, 'samambaia'), (1.7, 6.5, 'palmeirinha'), (-1.7, -6.5, 'palmeirinha'))): vasoPlanta(b, x + u, 0.08, z + v, 0.24, 0.42, planta, 'Clay', semente=i + 2)
    for v in (-4.2, 0.0, 4.2):
        lustre_de_jardim(b, x, z + v, 5.24, 3.1)
        luz(b, x, 2.95, z + v, 'TorchGlow', 14, 4.6)


def galerias(o):
    def faz():
        for nome, x0, x1, w in (('galeria_leste', 23.0, 29.0, 3.2), ('galeria_oeste', -31.0, -23.0, 2.6)):
            b = bloco(nome)
            x, L = (x0 + x1) / 2, x1 - x0
            b.k.tijolo(x0, -0.5, -w / 2 - 0.3, x1, 1.196, w / 2 + 0.3, 'CastleStone', sem='c')
            b.k.tijolo(x0, 1.0, -w / 2 - 0.36, x1, 1.196, w / 2 + 0.36, 'CastleStoneLight')
            b.solido(x0, -0.5, -w / 2 - 0.3, x1, 1.2, w / 2 + 0.3)
            n, m = round(L / 0.8), round((w - 0.24) / 0.74)
            for i in range(n):
                for j in range(m):
                    a, c = x0 + L * i / n, x0 + L * (i + 1) / n
                    d, e = -w / 2 + 0.12 + (w - 0.24) * j / m, -w / 2 + 0.12 + (w - 0.24) * (j + 1) / m
                    b.k.quad((a, 1.2, d), (a, 1.2, e), (c, 1.2, e), (c, 1.2, d), 'Marble' if (i + j) % 2 else 'BasaltDark')
            b.k.tijolo(x0 + 0.02, 1.2, -0.62, x1 - 0.02, 1.222, 0.62, 'AgedGold', sem='b')
            b.k.tijolo(x0 + 0.02, 1.2, -0.54, x1 - 0.02, 1.232, 0.54, 'Velvet', sem='b')
            vidraca(nome, x, 0, 90, w, L, 1.2, 2.5, 1.0, 'DrillIron', 0.45, 'CastleStoneLight', (None, None), 2.0, 0.8)
            luz(b, x, 3.6, 0, 'TorchGlow', 10, 2.4)
            lustre_de_jardim(b, x, 0, 4.68, 4.0)
    o.depois.append(faz)


def labirinto_de_sebe(o):
    rng = random.Random(1987)
    x0, z0 = labirinto[0] - cols * passo / 2, labirinto[1] - lins * passo / 2
    praca = {(i, j) for i in (2, 3, 4) for j in (2, 3, 4)}
    abertas, visto, pilha = set(), {(3, 0)}, [(3, 0)]
    junto = lambda a: a if a not in praca else (3, 3)
    while pilha:
        i, j = pilha[-1]
        fontes = sorted(praca) if (i, j) in praca else [(i, j)]
        opcoes = [((a, b), (a + di, b + dj)) for a, b in fontes for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)) if 0 <= a + di < cols and 0 <= b + dj < lins and junto((a + di, b + dj)) not in visto and (a + di, b + dj) not in (praca if (i, j) in praca else ())]
        if not opcoes:
            pilha.pop()
            continue
        a, c = rng.choice(opcoes)
        abertas.add(frozenset((a, c)))
        visto.add(junto(c))
        pilha.append(junto(c))
    for a, c in (((0, 3), (1, 3)), ((5, 5), (5, 6)), ((5, 1), (6, 1)), ((3, 1), (3, 2)), ((3, 4), (3, 5))): abertas.add(frozenset((a, c)))
    nos, encaixe = {}, 'módulo de sebe encaixado no canto do labirinto'
    for i in range(cols + 1):
        for j in range(lins + 1):
            for horizontal in (True, False):
                a, c = ((i, j - 1), (i, j)) if horizontal else ((i - 1, j), (i, j))
                if horizontal and i == cols or not horizontal and j == lins: continue
                if a in praca and c in praca or frozenset((a, c)) in abertas or horizontal and i == 3 and j in (0, lins): continue
                x, z = x0 + i * passo, z0 + j * passo
                o.poe('tj_sebe', x + (passo / 2 if horizontal else 0), z + (0 if horizontal else passo / 2), 0 if horizontal else 90, livre=encaixe, semente=(i * 2 + j) % 3)
                for p in ((i, j), (i + 1, j) if horizontal else (i, j + 1)): nos[p] = True
    for i, j in nos: o.poe('tj_sebe_no', x0 + i * passo, z0 + j * passo, 0, livre=encaixe, semente=int(i in (0, 2, 5, cols) and j in (0, 2, 5, lins) or i in (3, 4) and j in (0, lins)))
    x, z = labirinto
    o.poe('tj_estatua', x, z, 0)
    for u in (-3.4, 3.4): o.poe('tu_banco', x + u, z, 90 if u < 0 else -90)
    for u in (-3.3, 3.3): o.poe('tu_poste', x + u * 1.109, z - 3.66, alcance=10.0, forca=4.0)
    o.caixa(None, 'castelo', x + 3.2, z + 3.0, 180)
    o.posto(x - 1.8, z + 2.6, 0, 'capanga', 9)
    o.ponto(None, 'saque', 'Gold', x - 2.8, 0, z - 2.4, 0, 0.6)


def jardim(o):
    o.poe('tj_fonte', 0, 40, 0)
    for a in (45, 165, 285): o.ponto(None, 'luz', 'LumeCyan', math.sin(math.radians(a)) * 2.45, 1.15, 40 + math.cos(math.radians(a)) * 2.45, 0, 8, 3.4)
    for s in (-1, 1): o.ponto(None, 'luz', 'TorchGlow', s * 4.0, 5.6, 87.9, 0, 13, 5.0)
    o.ponto(None, 'luz', 'TorchGlow', 0, 5.0, 83.5, 0, 12, 3.5)
    for i, (x, z) in enumerate(ciprestes()): o.poe('tj_cipreste', x, z, i * 67, semente=(0, 1, 0, 2, 1)[i % 5])
    outros = [(24, 70), (30, 63), (-24, 68), (-31, 64), (72, 6), (73, 20), (-73, 0), (-71, 16), (-75, -22), (63, -57), (-38, -46), (-32, -51), (-13.6, 22.2), (13.6, 22.2)]
    for i, (x, z) in enumerate(outros): o.poe('tj_cipreste', x, z, i * 41, semente=i % 3)
    for s in (-1, 1):
        for z in (59.2, 75.8): o.poe('tu_poste', s * 5.3, z, alcance=13.0, forca=5.5)
        for g in (35, 80, 145): o.poe('tu_poste', math.sin(math.radians(g)) * s * 16.4, 40 + math.cos(math.radians(g)) * 16.4, alcance=13.0, forca=5.5)
        o.poe('tu_banco', s * 8.7, 40, -90 * s)
        o.poe('tj_urna', s * 4.6, 24.6)
        o.poe('tj_urna', 44 + s * 3.3, 28)
        o.poe('tj_urna', 44 + s * 3.3, 16)
        o.poe('tj_urna', s * 2.8, -26)
    for x, z in ((66.8, 20), (66.8, -4), (-57, 20), (-57, -20), (-34, -33.2), (12, -33.2), (-22.3, -52), (22.6, -64), (57.2, -36.5), (76.4, -25.5), (-37.4, 38)): o.poe('tu_poste', x, z, alcance=13.0, forca=5.0)
    x, z = pouso
    for q in range(8): o.poe('bl_balizador', x + math.cos(math.tau * (q + 0.5) / 8) * 9.1, z + math.sin(math.tau * (q + 0.5) / 8) * 9.1, semente=2)
    o.poe('aero_biruta', x + 6.5, z + 8.3, 30)
    veiculo(o, 'helicoptero', x, z, 180, 0.12)
    veiculo(o, 'carro', 9.6, 47.0, 140, 0.1)
    for x, z, g, i in ((39.3, 43.0, 90, 0), (-39.4, 47.4, 90, 1), (46.5, 50.6, 0, 0), (57.5, 50.6, 0, 1), (-48, 49.9, 0, 0)): o.poe('ic_lenha', x, z, g, semente=i)
    o.poe('pesca_muamba', 58.0, -25.4, 40)
    o.poe('tu_trator_neve', 71.2, 40.2, -60, livre='estacionado na neve, ao lado da garagem')
    o.poe('tu_boneco', 12.2, 62.5, -110, semente=1)
    o.poe('tu_pa_neve', -36.2, 42.4, 30)
    o.poe('tu_pa_neve', 15.4, 49.8, 200)
    o.poe('fogueira_tambor', 6.9, 81.6, 0)
    o.poe('tu_moto_neve', -38.0, 45.2, 15, semente=0)
    for i, (x, z) in enumerate(((20.5, 72), (26.5, 62), (-20.5, 72), (-28, 60), (-34, 70), (74, -4), (-22, -46.5), (50, -68), (-8, -78))): o.poe('tu_pinheiro', x, z, i * 53, semente=i % 2)
    for x, z in ((26.5, -40), (41.6, -52)): o.poe('tu_banco', x, z, 90)


def gente(o):
    for x, z, g, quem, coleira in ((4.6, 79, 0, 'capanga', 14), (-4.8, 74, 0, 'capanga_serrada', 14), (-9.5, 35, 0, 'capanga', 18), (7.0, 27.5, 20, 'capanga_pesado', 12), (45.8, 30.4, 0, 'capanga', 16), (-60, 6, 180, 'capanga', 20), (4.5, -29, 180, 'capanga_pesado', 14), (63.5, 6, 0, 'capanga', 20), (57, -30, 90, 'capanga_serrada', 12), (-20, -44, 0, 'capanga', 16), (34, -46, 0, 'capanga', 8)): o.posto(x, z, g, quem, coleira)
    for x, z, tag in ((58.0, -23.6, 'Military'), (32.0, -40.2, 'Outdoor'), (22, -62.5, 'Outdoor'), (-63, 28, 'Outdoor')): o.ponto(None, 'saque', tag, x, o.terreno(x, z), z, 0, 0.6)


def cordao_de_neve(o, pts, dist, meia, alto, semente, vaos, curva=0.3, faces=(-1, 1)):
    eixo = suaviza(pts, curva, 1.2)[:, :2]
    linha = [eixo[0]]
    for a, c in zip(eixo, eixo[1:]):
        n = max(1, math.ceil(math.dist(a, c) / 1.3))
        linha += [a + (c - a) * i / n for i in range(1, n + 1)]
    linha = np.array(linha)
    lados = normais(linha)
    for s in faces:
        trecho = []
        for i in range(len(linha) + 1):
            p = linha[i] + lados[i] * dist * s if i < len(linha) else None
            livre = p is not None and not any(math.dist(p, (x, z)) < q + meia for x, z, q in vaos)
            if livre: trecho.append((p, lados[i] * s))
            if livre and len(trecho) < 9: continue
            if len(trecho) > 2: morrinho(o, trecho, meia, alto, semente + s)
            trecho = trecho[-1:] if livre else []


def morrinho(o, trecho, meia, alto, semente):
    linhas = []
    for i, (p, fora) in enumerate(trecho):
        ponta = 0.35 if i in (0, len(trecho) - 1) else 1.0
        h, w = alto * ponta * (1 + 0.7 * sopro(p[0] * 0.5, p[1] * 0.5, semente)), meia * (0.55 + 0.45 * ponta)
        perfil = ((-1, -0.14), (-0.86, 0.2), (-0.45, 0.82), (-0.05, 1.0), (0.45, 0.72), (0.85, 0.22), (1, -0.14))
        q = [(p[0] + fora[0] * u * w, p[1] + fora[1] * u * w, v) for u, v in perfil]
        linhas.append([(x, o.terreno(x, z) + (v if v < 0 else h * v), z) for x, z, v in q])
    with dentro(bloco('neve_beira_%d_%d' % (round(trecho[0][0][0] / 30), round(trecho[0][0][1] / 30)))) as p: p.aneis(linhas, 'Snow', liso=True)


def neve_ao_pe(o):
    def faz():
        x, z = brecha()[:2]
        abertos = [(x, z, 5.6), (0, 86, 5.4), (17, 84.6, 3.4), (-17, 84.6, 3.4)]
        for i, (a, c) in enumerate(trechos()):
            u = (np.array(c, float) - a) / math.dist(a, c)
            cordao_de_neve(o, [tuple(a + u * 1.2), tuple(c - u * 1.2)], 0.66, 0.62, 0.5, 7 + i * 3, abertos)
        for (x, z), w, d, portas in ((garagem, 12.1, 4.5, ((40, 48, 1.6),)), (guarda, 5.45, 3.85, ((-46, 41.5, 1.5), (-40.5, 43.8, 1.5), (-51.4, 44.0, 1.4))), (mausoleu, 3.2, 3.4, ())):
            frente = z - d if (x, z) != mausoleu else None
            lados = [((x - w, z - d), (x - w, z + d)), ((x - w, z + d), (x + w, z + d)), ((x + w, z + d), (x + w, z - d))] if frente else [((x - w, z + d), (x - w, z - d)), ((x - w, z - d), (x + w, z - d)), ((x + w, z - d), (x + w, z + d))]
            for k, (a, c) in enumerate(lados): cordao_de_neve(o, [a, c], 0.34, 0.6, 0.42, 31 + k, list(portas), faces=(-1,) if frente else (1,))
    o.depois.append(faz)


def neve_do_patio(o):
    def faz():
        x, z = brecha()[:2]
        vaos = [(-57.2, 0, 1.7), (60.2, -14, 1.8), (0, 40, 15.6), (0, 26, 5), (-43, 32, 2.4), (44, 32, 4), (44, 12, 5), (54, 37, 13), (-46, 37, 7.5), (*pouso, 10), (55, -30, 3), (0, -28, 3.5), (0, -33, 3), (-20, -32, 3), (34, -32, 3), (-60, 34, 1), (58, -25, 2.4), (47, 31, 1), (66.8, 20, 0.7), (66.8, -4, 0.7), (-57, 20, 1), (-57, -20, 1), (-34, -33.2, 1), (12, -33.2, 1), (30, -33.2, 1)]
        cordao_de_neve(o, anel, 2.75, 0.45, 0.42, 4, vaos, 9.0)
        cordao_de_neve(o, [(0, 83.5), (0, 56)], 6.35, 0.36, 0.34, 2, [])
        for i, (u, v, r, h) in enumerate(((15.5, 52, 1.6, 1.0), (-15.4, 51.5, 1.4, 0.8), (38, 38.4, 1.2, 0.8), (66.5, 38.6, 1.6, 1.0), (-54.8, 39, 1.4, 0.9), (x + 6, z + 2, 1.3, 0.6))): monte_neve(bloco('neve_montes'), u, 0, v, r, h, i + 1, solo=lambda a, c: o.terreno(a, c))
    o.depois.append(faz)


def mansao():
    o = Obra('mansao', 'TUNDRA/', 'Villa Bellacorte')
    o.alcance = 104.0
    for q in montes: o.cova(*q[:4], q[4], 6.0)
    ruas(o)
    muros(o)
    junta(o)
    cavadas = covas_dos_filhos(o)
    for i, (x, z) in enumerate(guaritas): torre_do_portao(o, i, x, z)
    casa_dos_carros(o)
    casa_da_guarda(o)
    mausoleu_da_familia(o)
    horta_da_nonna(o)
    o.depois.append(lambda: verde_da_estufa(o))
    galerias(o)
    labirinto_de_sebe(o)
    jardim(o)
    gente(o)
    neve_do_patio(o)
    neve_ao_pe(o)
    neva(o, 0.44, comp=0.22, menos=[(s * x, 84.45, 1.5) for s in (-1, 1) for x in (18.9, 17.2, 15.4, 13.8)])
    o.depois.append(lambda: o.covas.extend(cavadas))
    sitio(o, 'nivelado', 98, 18)
    o.ponto(None, 'vista', 'chegada', 1.5, 1.8, 94, 182)
    o.vistas += [('geral', (58, 62, 128), (0, 0, 8), 24), ('chegada', (2.5, 1.8, 100), (0, 4.2, 70)), ('patio', (-11, 2.4, 53), (3, 2.2, 36)), ('garagem', (45, 1.8, 30), (54, 2.2, 46)), ('estufa', (26, 2.4, -34), (34, 2.2, -46)), ('estufa_dentro', (34, 1.8, -39.4), (33.4, 1.5, -48)), ('labirinto', (-15, 13, -34), (0, 0, -53)), ('galeria', (26.2, 1.8, 8), (26, 3, 0)), ('galeria_dentro', (28.6, 2.9, 0.4), (22, 2.6, 0)), ('portao_dentro', (2, 1.9, 64), (0, 4.5, 86)), ('estatua', (2.6, 1.9, -47.6), (0, 2.6, -52)), ('pouso', (52, 5, -44), (67, 1, -30)), ('guarda', (-38, 2, 32), (-47, 3.4, 45)), ('mausoleu', (-15.5, 2, -60), (-20, 3, -70)), ('atras', (-9, 2.2, -36), (4, 5, -14)), ('oeste', (-66, 2.4, 14), (-44, 4, 0)), ('brecha', (24, 1.8, -94), (21, 1.4, -80)), ('fundos', (-60, 40, -115), (0, 0, -30), 24)]
    o.termina()


if 'mansao' in args() or not args(): mansao()
