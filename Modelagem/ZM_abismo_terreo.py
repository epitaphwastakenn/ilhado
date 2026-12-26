from ZM_abismo_salas import *
import ABISMO_kit as K
from mathutils.bvhtree import BVHTree

ordem = []
castelos = {}


class Catalogo:
    def __getattr__(self, nome): return catalogo[nome] if nome in catalogo else getattr(R, nome)


R = P
P = Catalogo()


def quarto(f):
    ordem.append(f)
    return f


def castelo(area, nome, longe=True):
    chave = area + '.' + nome
    if chave not in castelos: castelos[chave] = (K.bloco('nadir_' + chave), longe)
    return castelos[chave][0]


def descola(grupo, folga=0.006):
    faces, pontos, polis = [], [], []
    for tag, k in grupo:
        k.bm.normal_update()
        k.bm.faces.ensure_lookup_table()
        for f in k.bm.faces:
            faces.append((tag, f, f.normal.copy(), f.calc_area(), k))
            polis.append(tuple(range(len(pontos), len(pontos) + len(f.verts))))
            pontos += [v.co.copy() for v in f.verts]
    arvore, move, pesos = BVHTree.FromPolygons(pontos, polis), {}, dict(k=0, d=1, m=2)
    for n, (tag, f, normal, area, k) in enumerate(faces):
        c = f.calc_center_median()
        meios = [(e.verts[0].co + e.verts[1].co) / 2 for e in f.edges]
        for q in [c] + [c.lerp(v.co, t) for v in f.verts for t in (0.4, 0.8)] + [c.lerp(m, t) for m in meios for t in (0.35, 0.65, 0.97)]:
            for hit in arvore.find_nearest_range(q, 0.0045):
                outro, g, contra, area2, k2 = faces[hit[2]]
                if hit[2] == n or normal.dot(contra) < 0.998 or (k2 is k and g.material_index == f.material_index) or n in move or hit[2] in move: continue
                fica = (pesos.get(tag, 1), -area) < (pesos.get(outro, 1), -area2)
                alvo, base = (hit[2], n) if fica else (n, hit[2])
                sobe = faces[alvo][2]
                move[alvo] = sobe * (folga + (faces[base][1].verts[0].co - faces[alvo][1].verts[0].co).dot(sobe))
    for n, passo in move.items():
        for v in faces[n][1].verts: v.co += passo
    return len(move)


def junta_castelos():
    camada = dict(k='malha', d='malha', m='malha', g='brilho', mg='brilho', v='vidro', mv='vidro', c='cristal', mc='cristal')
    for chave, (b, longe) in castelos.items():
        for _ in range(4):
            if not descola([(tag, k) for tag, k in b.kits.items() if tag in 'kdm' and k.bm.is_valid and len(k.bm.faces)]): break
        for tag, k in list(b.kits.items()):
            if not k.bm.is_valid or not len(k.bm.faces): continue
            k.name = '%s;%s%s%s' % (camada[tag], chave, tag, '_moveis_longe' if longe else '_moveis')
            kits[k.name] = k


fila = ('caneca', 'sapatos', 'marmita', 'livros', 'boneco', 'garrafa', 'capacete', 'mochila', 'retrato', 'radio', 'travesseiro', 'tenis', 'chapeu', 'caneca')


@quarto
def saguao():
    y = em('saguao')
    s = salas['saguao']
    b = poe('balcao_recepcao', -5.7, y, 28.0, 0, w=5.0, tampo='CastleStoneLight')
    P.computador_antigo(*b.ponto('mesa'), 180, seed=2, gabinete=False)
    poe('cadeira_giratoria', -6.6, y, 26.6, 20, seed=1, cor='CastleBanner')
    poe('cadeira_giratoria', -4.2, y, 26.2, 200, seed=2, caida=True, cor='CastleBanner')
    for i, t in enumerate(fila): poe('lugar_na_fila', 1.5, y, 21.0 + i * 0.62, 0, seed=i + 1, tipo=t, n=i + 1)
    for s_ in (-1, 1): poe('armadura', s_ * 3.35, y, 20.15, 0, seed=4 + s_, pose='lanca', etiqueta='CANDEIA', cor='HollowSteel')
    fixa('mostrador_elevador', 'saguao', 'n', 0, 3.72, r=0.86)
    fixa('painel_subidas', 'saguao', 'n', 6.6, 2.35, w=3.3, h=1.9)
    fixa('relogio_ponto', 'saguao', 'n', -8.9, 1.25)
    fixa('quadro_avisos', 'saguao', 'n', -5.2, 1.6, w=1.8, h=1.2, seed=3)
    papel['abismo_solto'] = (-5.2, y + 1.6, 19.4 + 0.062, 0, 1)
    fixa('dias_sem_subir', 'saguao', 'n', -7.15, 3.6)
    for z in (24.6, 27.5): poe('banco_espera', 5.6, y, z, 270, n=4, cor='CastleRoof')
    P.esqueleto(5.72, y, 28.05, 270, seed=3, pose='sentado', roupa='ClothNavy')
    for i, (x, z, c) in enumerate(((2.7, 21.4, 'Leather'), (2.85, 22.1, 'ClothNavy'), (2.62, 23.5, 'CastleBanner'), (2.8, 24.4, 'KhakiDark'), (2.7, 25.6, 'PaintGreen'), (2.6, 27.9, 'ClothBrown'))): P.mala_leve(x, y, z, 90 + i * 7 - 18, cor=c, seed=i % 3)
    par('lembrancas', 'saguao', 'l', 23.4, seed=2)
    poe('malote', -2.5, y, 20.02, 14, seed=1)
    poe('emblema_chao', -1.4, y, 31.4, 0, seed=1)
    lustre_lume(0, s.topo + 2.0, 26.4, 0, seed=3, cai=3.6, r=2.3)
    fixa('corte_caverna', 'saguao', 'n', 0, A1 - T + 1.72, w=4.4, h=2.9)
    for x, t in ((-7.4, 'lume'), (-4.4, 'tres'), (4.4, 'tres'), (7.4, 'lume')): fixa('estandarte', 'saguao', 'n', x, A1 - T + 2.78, w=1.2, h=2.5, tipo=t, cor='CastleBanner' if t == 'lume' else 'CastleRoof')
    espinho(6.8, y, 32.0, 0, seed=4, h=5.6, n=7, r=0.55)
    crosta(5.0, y, 33.4, 0, seed=6, r=1.5)
    crosta(8.8, y, 30.2, 0, seed=7, r=1.3)
    fixa('veias', 'saguao', 'l', 30.9 + 2.6, 2.6, seed=2, r=1.9, superficie='parede')
    veias(8.0, A1 - 0.42, 21.0, 0, seed=5, r=1.8, superficie='teto')
    canto('saguao', 's', -6.4, 1)
    P.papeis(-6.0, y, 31.6, 0, r=1.3, n=8, seed=3)
    P.papeis(3.4, y, 29.8, 0, r=1.0, n=6, seed=4)
    titulo('saguao', 'o', 25.0, 3.34, 'MUSEU DO REINO', h=0.17, cor='CastleBannerDark', letra='AgedGold')
    placa_sala('saguao', 'n', -11.1, 3.0, 'AUDITÓRIO\nSALÃO DO REI', seta=('cima', 'cima'), cor='ClothNavy', h=0.12)
    placa_sala('saguao', 'n', 11.1, 3.0, 'ENFERMARIA\nDOCA DE CARGA', seta=('cima', 'cima'), cor='ClothNavy', h=0.12)
    placa_sala('saguao', 'l', 27.0, 2.72, 'SEGURANÇA', cor='HullRed', h=0.13)
    placa_sala('saguao', 'n', -11.1, A1 - T + 2.72, 'CONTROLE\nCANTINA', seta=('cima', 'cima'), cor='ClothNavy', h=0.11)
    y = A1
    poe('banco_espera', -2.0, y, 20.3, 0, n=4, cor='CastleRoof', seed=4)
    poe('luneta', 3.2, y, 22.0, 0, seed=1)
    poe('vaso_seco', 9.4, y, 20.2, 40, seed=5)
    P.mala_leve(0.4, y, 20.6, 40, cor='CharLeatherDark')


@quarto
def elevador():
    y = em('elevador') + 0.09
    P.mala_leve(-1.4, y, 14.4, 20, cor='ClothNavy')
    P.mala_leve(-0.7, y, 14.1, 74, cor='CastleBanner', seed=1)
    crosta(1.5, y, 13.9, 0, seed=8, r=0.9)
    cacho(2.0, y, 13.6, 0, seed=4, h=1.2, n=6)
    P.papeis(0.4, y, 16.2, 0, r=0.9, n=6, seed=8)
    obra('placa', 0, y + 2.2, 13.032, 0, texto='SUBIDA 38 MIN\nMÁSCARA NO ROSTO', cor='ClothNavy', h=0.1)


@quarto
def seguranca():
    y = em('seguranca')
    par('mesa_comando', 'seguranca', 's', 15.2, w=2.8, cor='SteelGrayLight', ligado=True, seed=3)
    poe('cadeira_giratoria', 15.2, y, 32.4, 20, seed=5)
    par('armario_metal', 'seguranca', 'n', 18.4, n=4, cor='CastleRoof', portas='ffef', seed=2)
    m = poe('mesa_escritorio', 20.7, y, 31.4, 270, seed=6, itens=('papel', 'telefone', 'caneca'))
    poe('cadeira_giratoria', 19.8, y, 31.2, 80, seed=6)
    carta(1, m)
    fixa('relogio', 'seguranca', 'l', 28.6, 2.4)
    fixa('quadro_mapa', 'seguranca', 'l', 28.6 - 1.9, 1.6, w=1.8, h=1.1)
    par('prateleira_industrial', 'seguranca', 'o', 25.2 + 0.2, w=0.9, h=1.9, carga='mista', cheia=0.45, seed=4, cor='MetalPlateDark', viga='MetalPlateDark')
    placa_sala('seguranca', 's', 20.4, 2.5, 'QUEM DESCE ASSINA', cor='HullRed', h=0.11)
    P.papeis(17.6, y, 29.0, 0, r=1.0, n=7, seed=71)
    fixa('extintor', 'seguranca', 'n', 14.4, 0.55)


@quarto
def museu():
    y = em('museu')
    poe('maquete_cidadela', -23.6, y, 25.2, 0, r=1.7)
    q = 3.0
    cordao([(-23.6 + math.cos(math.radians(a)) * q, y, 25.2 + math.sin(math.radians(a)) * q) for a in range(100, 381, 40)], caido=(3,))
    fig = (('GUARDA DO PORTÃO', 'guarda', 'CastleBanner'), ('LANCEIRO', 'lanca', 'CastleRoof'), ('GUARDA DA PONTE', None, None), ('ARQUEIRO', 'guarda', 'PaintGreen'), ('PORTA-VOZ', 'solta', 'CastleBanner'))
    for i, (t, pose, tab) in enumerate(fig):
        x = -16.2 - i * 3.15
        if pose: poe('armadura', x, y, 31.75, 180, seed=i, pose=pose, etiqueta=t, tabardo=tab, cor='HollowSteel' if i % 2 == 0 else 'HollowSteelDark')
        else:
            poe('pedestal', x, y, 31.75, 180, h=0.16, w=0.8, topo='PlankDark')
            P.pegadas(x, y, 31.0, 180, passos=9, cor='CavernRockDark', curva=-0.35)
            obra('placa', x, y + 0.238, 31.56, 180, texto='SAIU PARA ANDAR', cor='EyeWhite', letra='Black', h=0.07, montagem='parede')
    poe('vitrine_alta', -31.8, y, 30.4, 90, seed=1, w=2.0, d=1.0, texto='ELMOS', fundo='CastleBannerDark')
    for i, z in enumerate((29.8, 30.4, 31.0)): elmo(-31.86, y + 0.388, z, 90, seed=i, coroa=i == 1, etiqueta=False, cor='HollowSteelDark' if i == 2 else 'HollowSteel')
    poe('vitrine_alta', -31.8, y, 20.6, 90, seed=2, w=2.0, d=1.0, texto='LÂMINAS', fundo='CastleBannerDark', quebrada=True)
    for z in (20.0, 21.2): poe('espada_pe', -32.05, y + 0.388, z, 90)
    fixa('tapecaria', 'museu', 'o', 25.5, 2.4, w=4.8, h=2.7, tipo='rei')
    fixa('tapecaria', 'museu', 'n', -19.2, 2.4, w=4.4, h=2.5, tipo='veu')
    fixa('tapecaria', 'museu', 'n', -31.8, 2.5, w=3.4, h=1.7, tipo='tres')
    poe('pedestal', -17.2, y, 22.4, 0, h=1.0, placa='COROA MENOR')
    elmo(-17.2, y + 1.01, 22.4, 20, seed=2, coroa=True, suporte=False, etiqueta=False, cor='HollowSteelDark')
    cordao(((-18.4, y, 23.6), (-16.0, y, 23.6), (-16.0, y, 21.2)))
    m = poe('pedestal', -21.0, y, 20.4, 0, h=1.0, placa='SINETE DO REI')
    carta(2, m)
    poe('banco_espera', -27.4, y, 21.6, 0, n=3, cor='CastleBannerDark')
    for x in (-15.2, -34 + 2.0): canto('museu', 'n', x, int(-x))
    crosta(-15.6, y, 29.4, 0, seed=9, r=1.3)
    cacho(-15.2, y, 29.6, 0, seed=5, h=1.7, n=8)
    veias(-15.0, salas['museu'].topo, 30.0, 0, seed=8, r=2.0, superficie='teto')
    P.papeis(-20.6, y, 28.0, 0, r=1.2, n=7, seed=72)
    titulo('museu', 's', -29.6, 3.6, 'CANDEIA, O REINO DE BAIXO', h=0.2, cor='CastleBannerDark', letra='AgedGold')
    titulo('museu', 'n', -27.4, 3.65, 'SALÃO DO REI', h=0.18, cor='CastleBannerDark', letra='AgedGold')


@peca
def passadeira(p, rng, w=2.6, comp=10.0):
    def q(x0, x1, z0, z1, camada, cor): p.face([(x0, 0.007 + camada * 0.0065, z0), (x0, 0.007 + camada * 0.0065, z1), (x1, 0.007 + camada * 0.0065, z1), (x1, 0.007 + camada * 0.0065, z0)], cor)
    q(-w / 2, w / 2, -comp / 2, comp / 2, 0, 'CastleBanner')
    for s in (-1, 1): q(*sorted((s * (w / 2 - 0.1), s * (w / 2 - 0.24))), -comp / 2, comp / 2, 1, 'AgedGold')
    n = int(comp / 1.8)
    for i in range(n):
        z = -comp / 2 + (i + 0.5) * comp / n
        for r, camada, cor in ((0.62, 1, 'AgedGold'), (0.46, 2, 'CastleBannerDark')): p.face([(0, 0.007 + camada * 0.0065, z - r), (-r * 0.7, 0.007 + camada * 0.0065, z), (0, 0.007 + camada * 0.0065, z + r), (r * 0.7, 0.007 + camada * 0.0065, z)], cor)
    p.soltos = True


@peca
def espada_pe(p, rng, comp=1.0):
    p.bloco(-0.16, 0, -0.1, 0.16, 0.05, 0.1, 'CharLeatherDark', 0.008)
    espada_em(p, (0, 1.22, 0), (0, -1, 0), comp + 0.12, (1, 0, 0))
    p.cano([(0, 0.05, -0.05), (0, 1.0, -0.03), (0, 1.0, 0)], 0.008, 'MetalDark', 4)
    p.soltos = True


@quarto
def salao_rei():
    y = em('salao_rei')
    b = castelo('salao_rei', 'dossel')
    poe('trono', -32.9, y, 10.9, 90, seed=1, quebrado=True)
    poe('passadeira', -26.1, y, 10.9, 90, seed=1, comp=11.2)
    with b.frame(-34.55, y, 10.9, 90):
        for s in (-1, 1): K.estatua(b, s * 4.0, 0, 1.15, 0, s=1.45, arma='espada', quebrada=s > 0, h_base=0.7, capa=False)
    for z in (8.7, 13.1): fixa('estandarte', 'salao_rei', 'o', z, 4.3, w=1.3, h=3.4, seed=int(z), cor='CastleRoof')
    fixa('tapecaria', 'salao_rei', 'n', -27.2, 2.5, w=5.0, h=2.8, tipo='veu', moldura='AgedGoldDark')
    for x in (-23.0, -31.6): fixa('estandarte', 'salao_rei', 'n', x, 4.2, w=1.1, h=3.0, tipo='tres', seed=int(-x))
    fixa('tapecaria', 'salao_rei', 's', -22.6, 2.45, w=3.4, h=2.0, tipo='tres')
    poe('pedestal', -30.6, y, 14.9, 180, h=1.0, placa='CETRO')
    for i, (x, z) in enumerate(((-25.6, 13.6), (-22.6, 13.8), (-25.4, 8.0), (-22.4, 7.8))): poe('banco_espera', x, y, z, 180 if z > 10 else 0, n=3, cor='CastleBannerDark', seed=i)
    espinho(-29.6, y, 7.6, 30, seed=6, h=3.0, n=6, r=0.36)
    crosta(-28.0, y, 6.8, 0, seed=3, r=1.4)
    crosta(-31.0, y, 7.9, 0, seed=4, r=0.8)
    fixa('veias', 'salao_rei', 'o', 6.2, 1.8, seed=3, r=1.6, superficie='parede')
    cordao(((-30.2, y, 9.2), (-29.6, y, 10.9), (-30.2, y, 12.6)), caido=(1,))
    P.caixote(-21.2, y, 15.8, 12, seed=1, s=0.9, texto='REINO')
    P.caixote(-21.4, y, 5.9, -8, seed=2, s=1.0, texto='REINO')
    cartas[14] = (-32.9, y + 0.968, 11.1)


@quarto
def corredor_t():
    y = em('corredor_t')
    placa_sala('corredor_t', 's', 0.2, 2.5, 'SAGUÃO', cor='ClothNavy', h=0.13)
    placa_sala('corredor_t', 'n', -13.6, 2.4, 'ESCADA A', seta='dir', cor='PaintGreen', h=0.12)
    placa_sala('corredor_t', 'n', 14.0, 2.4, 'ESCADA B', seta='esq', cor='PaintGreen', h=0.12)
    placa_sala('corredor_t', 'n', -9.6, 2.72, 'AUDITÓRIO', cor='CastleBannerDark', h=0.12)
    placa_sala('corredor_t', 'n', 9.8, 2.72, 'ENFERMARIA', cor='HullRed', h=0.12)
    placa_sala('corredor_t', 'n', 0, 2.72, 'DESCONTAMINAÇÃO A', cor='ClothBlue', h=0.11)
    placa_sala('corredor_t', 'l', 10.1, 2.85, 'DOCA', cor='BrassDark', h=0.13)
    fixa('relogio', 'corredor_t', 's', -2.6, 2.4, r=0.26)
    fixa('extintor', 'corredor_t', 'n', -5.6, 0.5, 0.04)
    par('banco_espera', 'corredor_t', 's', 3.4, n=4, cor='CastleRoof')
    par('banco_espera', 'corredor_t', 's', -5.0, n=3, cor='CastleRoof', seed=2)
    P.maca(13.6, y, 9.35, 86, seed=2, manta='PlasterSky')
    fixa('decalque', 'corredor_t', 's', 6.4, 1.7, w=1.0, h=1.3, quais=(2,))
    fixa('decalque', 'corredor_t', 's', -6.9, 1.7, w=0.95, h=1.25, quais=(0,))
    P.papeis(-2.0, y, 10.2, 0, r=1.0, n=7, seed=20)
    P.papeis(18.0, y, 10.4, 0, r=0.9, n=6, seed=21)
    crosta(20.6, y, 9.2, 0, seed=5, r=0.9)
    fixa('veias', 'corredor_t', 'n', 21.0, 1.4, seed=6, r=1.1, superficie='parede')
    canto('corredor_t', 's', -14.6, 5)
    for x, z in ((-11.1, 17.0), (11.1, 16.2)): P.papeis(x, y, z, 0, r=0.7, n=4, seed=int(x) + 40)
    par('bebedouro', 'corredor_t', 'l', 14.4)
    fixa('quadro_memoria', 'corredor_t', 'o', 14.6, 1.7, texto='AS PRIMEIRAS DESCIDAS', n=0)


@quarto
def auditorio():
    y = em('auditorio')
    fixa('tela_projecao', 'auditorio', 'o', 4.4, 2.3, w=4.2, h=2.5)
    for i, x in enumerate((-12.4, -11.3)): poe('poltronas', x, y, 4.4, 270, n=8, seed=i)
    for i, x in enumerate((-7.4, -6.2)): poe('poltronas', x, y, 4.4, 270, n=8, seed=i + 5)
    poe('projetor', -4.35, y, 4.4, 270)
    poe('leitoril', -14.7, y, 6.9, 260)
    P.papeis(-9.6, y, 4.0, 0, r=1.2, n=9, seed=30)
    fixa('estandarte', 'auditorio', 'o', 1.4, 3.9, w=0.8, h=2.8, seed=1)
    fixa('relogio', 'auditorio', 'l', 6.9, 2.9)


@quarto
def limpa_1():
    y = em('limpa_1')
    fixa('chuveiro_descon', 'limpa_1', 'l', 4.4, 0.0)
    par('banco_espera', 'limpa_1', 'o', 5.6, n=3, cor='PlasterSky')
    placa_sala('limpa_1', 's', -2.2, 2.0, 'AR LIMPO', cor='ClothBlue', h=0.13)
    fixa('relogio', 'limpa_1', 'n', 2.2, 2.3)


@quarto
def enfermaria():
    y = em('enfermaria')
    for i, z in enumerate((2.0, 4.3, 6.6)): par('cama_hospital', 'enfermaria', 'l', z, seed=i + 1, arrumada=i != 1)
    for i, z in enumerate((3.2,)): par('cama_hospital', 'enfermaria', 'o', z, seed=i + 7, arrumada=False, reclina=0)
    P.esqueleto(4.68, y + 0.69, 3.2, 90, seed=4, pose='deitado', roupa='PlasterMint')
    for i, (dx, dz, h) in enumerate(((0.2, 0.0, 0.55), (0.55, 0.12, 0.42), (-0.2, -0.1, 0.4))): cacho(4.7 + dx, y + 0.72, 3.2 + dz, i * 50, seed=i + 3, h=h, n=5, base=False, solido=False)
    P.biombo(7.3, y, 4.4, 88, seed=1)
    par('mesa_lab', 'enfermaria', 'n', 6.6, w=1.8, microscopios=1, seed=3, portas='PlasterMint')
    par('armario_metal', 'enfermaria', 'n', 12.6, n=3, portas='fef', cor='EyeWhite', seed=5)
    fixa('quadro_luz', 'enfermaria', 's', 6.4, 1.7)
    fixa('raiox_elmo', 'enfermaria', 's', 12.4, 1.75)
    P.lixeira(8.2, y, 7.3, 0, seed=5)
    P.papeis(9.6, y, 4.6, 0, r=1.2, n=8, seed=29)
    par('cilindro_gas', 'enfermaria', 's', 14.6, n=2, seed=1)
    m = poe('mesa_escritorio', 11.4, y, 3.0, 180, seed=12, itens=('papel', 'telefone', 'pasta'))
    carta(5, m)


@quarto
def galeria():
    y = em('galeria')
    for x in (-9.6, -4.6, 0.6): poe('banco_espera', x, y, -2.9, 180, n=4, cor='CastleBannerDark', seed=int(x) + 12)
    for x in (-4.0, -1.0, 2.2): poe('luneta', x, y, -5.7, 180, seed=int(x) + 9)
    for i, (x, t) in enumerate(((-11.8, 'A DESCOBERTA'), (-6.4, 'O LUME'), (-3.4, 'O NÚCLEO'), (3.4, 'O REINO'), (6.4, 'O FUTURO'))): fixa('quadro_memoria', 'galeria', 's', x, 1.95, texto=t, n=i % 3, w=1.7)
    titulo('galeria', 'n', -8.6, 2.6, 'NÃO ENCOSTE NO VIDRO', h=0.16, cor='HullRed', letra='EyeWhite')
    espinho(9.8, y, -4.9, 0, seed=7, h=3.1, n=6, r=0.36)
    crosta(7.4, y, -5.0, 0, seed=11, r=1.7, n=20)
    crosta(11.4, y, -3.4, 0, seed=12, r=1.2)
    fixa('veias', 'galeria', 'n', 7.6, 2.3, seed=4, r=1.6, superficie='parede')
    veias(6.2, salas['galeria'].topo, -4.6, 0, seed=5, r=2.0, superficie='teto')
    cacho(12.2, y, -1.0, 0, seed=8, h=1.5, n=7)
    P.papeis(-2.0, y, -1.4, 0, r=1.3, n=9, seed=22)
    par('maquina_lanche', 'galeria', 'o', -1.4, seed=5, cor='ClothBlue')
    placa_sala('galeria', 'n', 4.3, 2.75, 'SACADA DO NÚCLEO', cor='HullRed', h=0.12)
    placa_sala('galeria', 's', 0, 2.72, 'DESCONTAMINAÇÃO A', cor='ClothBlue', h=0.11)


@quarto
def doca():
    y = em('doca')
    P.empilhadeira(30.8, y, 9.6, 214, seed=1, carga=False)
    for i, (x, z, a, e) in enumerate(((24.4, -5.6, 90, 'aafaa'), (29.6, -5.9, 0, 'vvava'))): poe('berco_cilindros', x, y, z, a, seed=i, n=5, niveis=2, estados=e)
    P.container(41.4, y, 0.6, 270, seed=2, comp=5.0, cor='CastleRoof', portas=(105, 60), texto='NADIR 04')
    for i, (x, z, a) in enumerate(((24.0, 3.6, 0), (24.2, 5.4, 6), (26.2, 3.8, -4))): poe('pedra_numerada', x, y, z, a, seed=i + 2, n=6 if i != 1 else 5)
    b = castelo('doca', 'carga')
    with b.frame(35.6, y, -1.0, 24): K.estatua(b, 0, 0.0, 0, 0, s=1.7, arma='espada', h_base=0.7, capa=False)
    for i in range(3): P.caixote(27.6 + i * 1.15, y, 13.9, i * 7 - 6, seed=i, s=1.0, texto='SUPERFÍCIE' if i != 1 else 'FRÁGIL')
    P.caixote(28.2, y + 1.045, 13.85, 9, seed=5, s=0.85, texto='FRÁGIL')
    P.pilha_lona(41.6, y, 12.9, 12, seed=2, w=2.4, d=1.6, h=1.5)
    for i, (x, z) in enumerate(((43.2, 5.2), (42.4, 5.5), (43.0, 6.0))): P.barril(x, y, z, i * 40, seed=i, cor='CastleRoof', faixa='Hazard', lados=10)
    par('prateleira_industrial', 'doca', 'o', 13.6, w=2.6, h=2.8, niveis=4, carga='mista', cheia=0.7, seed=7)
    par('mesa_comando', 'doca', 'o', 6.7, w=2.0, seed=8, cor='CastleRoof')
    trilho_teto(33.4, y + 7.7, 3.0, 0, w=21.6, gancho=3.6, carro=0.6, sobe=0.5)
    poe('cristal_preso', 34.0, y, 3.0, 20)
    espinho(39.2, y, -5.0, 0, seed=8, h=4.2, n=6, r=0.5)
    crosta(37.2, y, -5.6, 0, seed=13, r=2.0, n=24)
    crosta(40.8, y, -3.8, 0, seed=14, r=1.6)
    fixa('veias', 'doca', 'n', 35.6, 3.2, seed=7, r=2.4, superficie='parede')
    titulo('doca', 'n', 31.0, 4.6, 'DOCA DE CARGA', sub='LUME SÓ SOBE LACRADO', h=0.42, cor='Hazard', letra='Black')
    placa_sala('doca', 'n', 39.7, 3.7, 'PLANO INCLINADO', cor='HullRed', h=0.2)
    placa_sala('doca', 'o', 10.1, 2.95, 'EIXO TÉRREO', cor='ClothNavy', h=0.14)
    P.papeis(33.0, y, 11.0, 0, r=1.5, n=9, seed=41)
    P.cone(30.6, y, 14.8, 0)
    P.cone(37.6, y, 14.9, 0, caido=True)


@peca
def cristal_preso(p, rng, h=2.3):
    for s in (-1, 1):
        for z in (-0.6, 0.6): p.bloco(s * 0.75 - 0.05, 0, z - 0.05, s * 0.75 + 0.05, h + 0.2, z + 0.05, 'MetalPlateDark')
    p.bloco(-0.85, 0, -0.7, 0.85, 0.16, 0.7, 'MetalPlateDark')
    p.bloco(-0.85, h + 0.2, -0.7, 0.85, h + 0.32, 0.7, 'MetalPlateDark')
    for y in (0.8, 1.5):
        for z in (-0.6, 0.6): p.cano([(-0.75, y, z), (0.75, y, z)], 0.02, 'MetalLight', 4)
        for s in (-1, 1): p.cano([(s * 0.75, y, -0.6), (s * 0.75, y, 0.6)], 0.02, 'MetalLight', 4)
    lasca(p, rng, (0, 0.15, 0), (0.04, 1, 0.02), 0.34, 2.1, 'LumeBlue', 'LumeBlueDeep', 'LumeCyan', 3)
    for i in range(5): lasca(p, rng, (math.cos(i * 1.26) * 0.2, 0.15, math.sin(i * 1.26) * 0.2), (math.cos(i * 1.26) * 0.35, 1, math.sin(i * 1.26) * 0.35), 0.13, rng.uniform(0.6, 1.2), 'LumeBlue' if i % 2 else 'LumeCyan', 'LumeBlueDeep', 'LumeCyan', 1)
    p.torno([(0.12, h + 0.32), (0.12, h + 0.5), (0.05, h + 0.6)], 'MetalDark', 8)
    p.luz(0, 1.2, 1.1, 'LumeCyan', 6.5, 1.9, 0.12, 0.8)
    p.solido(-0.85, 0, -0.7, 0.85, h + 0.3, 0.7)
    p.soltos = True


inteiras.update({'cristal_preso', 'espada_pe'})
