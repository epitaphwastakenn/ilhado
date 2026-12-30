from LUGAR_ilha_luzia_igreja import *
from LUGAR_porto_civico import chamas
from OFICINA_acervo_cidade_civico import leve
from LUGAR_ilha_luzia_casas import casas, ponte_mundo
from OFICINA_chao import Chao

levesLuzia = {'lz_santinho': 0.42, 'lz_santo_grande': 0.6, 'lz_vasos': 0.42, 'lz_paes': 0.5, 'lz_oratorio': 0.55, 'lz_renda': 0.7, 'lz_altar_lateral': 0.7, 'lz_bancada_santeiro': 0.7}
arvore = (centro[0] + 0.6, centro[1] - 1.2)


def lugar(x, z, nome='rua'): return bloco('%s_%d_%d' % (nome, round(x / 20), round(z / 20)))


def laje_solta(b, pts, sobe_=0.0, cor='CastleStone', saia=0.0, camada='k', corSaia=None):
    k = getattr(b, camada)
    p = horario3(pts, sobe_)
    k.pol(p, cor)
    if saia:
        for a, c in zip(p, p[1:] + p[:1]): k.quad((a[0], a[1] - saia, a[2]), (c[0], c[1] - saia, c[2]), c, a, corSaia or cor)


def horario3(p, sobe_=0.0):
    p = [(x, y + sobe_, z) for x, y, z in p]
    return p[::-1] if sum(p[i - 1][0] * p[i][2] - p[i][0] * p[i - 1][2] for i in range(len(p))) > 0 else p


def acha_plano():
    beira = [ponto(s, meiaCalcada) for s in np.linspace(21.5, 30.5, 19)]
    A = np.array([(x - centro[0], z - centro[1], 1.0) for x, z, _ in beira])
    return np.linalg.lstsq(A, np.array([float(sobe(s)) for s in np.linspace(21.5, 30.5, 19)]), rcond=None)[0]


planoPatio = acha_plano()


def no_patio(x, z):
    return float(planoPatio @ (x - centro[0], z - centro[1], 1.0))


def apara(pol, x, z, rumo):
    ux, uz = math.sin(math.radians(rumo)), math.cos(math.radians(rumo))
    lado = lambda p: (p[0] - x) * ux + (p[1] - z) * uz
    saida = []
    for a, c in zip(pol, pol[1:] + pol[:1]):
        da, dc = lado(a), lado(c)
        if da >= 0: saida.append(a)
        if (da >= 0) != (dc >= 0): saida.append((a[0] + (c[0] - a[0]) * da / (da - dc), a[1] + (c[1] - a[1]) * da / (da - dc)))
    return saida


def ruas(o):
    chao = Chao(o, raio=1.4, guarda='muro', arrimo='CastleStone')
    pontos_ = [(x, float(sobe(s)), z) for s in np.linspace(0, total, 53) for x, z, _ in (ponto(s),)]
    chao.rua(pontos_, meiaRua * 2, 'paralelepipedo', calcada=meiaCalcada - meiaRua, piso_calcada='laje', curva=3, nome='ladeira', alto=0.0)
    chao.grupos['laje']['alto'] = sobeCalcada
    chao.portao(-1.0, 58.0, ponto(0)[2] - 180, meiaRua * 2)
    x0, x1, z0, z1 = quadraPraca
    quadro = [(x0, z0 - 0.4), (x1, z0 - 0.4), (x1, z1), (x0, z1)]
    beiraAtelie = ponto(total - 0.75, meiaCalcada)
    for pol in (apara(quadro, *ponto(total)), apara(apara(quadro, *beiraAtelie), *beiraAtelie[:2], beiraAtelie[2] + 90)): chao.praca(pol, 'xadrez_pedra', y=praca, raio=0.0, centro=((x0 + x1) / 2, (z0 - 0.4 + z1) / 2), nome='praca de baixo', alto=0.0)
    chao.praca((*centro, raioCurva - meiaCalcada + 0.3), 'laje', y=no_patio, nome='pracinha', radial=0, yaw=ponto(25.6)[2])
    chao.abre(centro[0] - 3.8, centro[1] - 2.4, 3.6)
    chao.canteiro((arvore[0], arvore[1], 0.95))
    q = lotes['coronel']
    chao.praca([q.mundo(u, v) for u, v in ((-q.w / 2, -0.2), (q.w / 2, -0.2), (q.w / 2, 3.4), (-q.w / 2, 3.4))], 'laje', y=lambda x, z: float(sobe(perto(np.array([x]), np.array([z]))[1][0])), yaw=q.yaw, nome='frente do sobrado')
    for nome, u0, u1, v0, v1 in patios:
        q = lotes[nome]
        chao.praca([q.mundo(u, v) for u, v in ((u0, v0), (u1, v0), (u1, v1), (u0, v1))], 'laje', y=q.y - desce - sobeCalcada, yaw=q.yaw, raio=0.0, nome='patio ' + nome, alto=sobeCalcada)
    becos['oeste']['pts'][0] = (becos['oeste']['pts'][0][0], no_patio(becos['oeste']['pts'][0][0], becos['oeste']['pts'][0][2]) + sobeCalcada, becos['oeste']['pts'][0][2])
    for nome, q in becos.items():
        junto = sobeCalcada if nome in ('oeste', 'leste', 'padaria') else 0.0
        chao.beco([(x, y - junto, z) for x, y, z in q['pts']], q['w'], 'laje' if junto else 'laje_rasa', muro=0.7, solta=(0,) if nome in ('largo', 'cripta', 'padaria') else (), nome='beco ' + nome, alto=junto)
    for pts in trilhas: chao.trilha(pts, 1.8, raio=1.6, curva=6)
    casas_ = [([q.mundo(u, -v) for u, v in ((-q.w / 2, 0), (q.w / 2, 0), (q.w / 2, q.d + q.quintal), (-q.w / 2, q.d + q.quintal))], q.y) for q in lotes.values()]
    x0, x1, z0, z1 = escadaria
    x2, x3, z2, z3 = patioIgreja
    chao.relevo(61.0, mais=[*casas_, ([(x0, z0), (x1, z0), (x1, z1), (x0, z1)], lambda x, z: praca + (largo - praca) * min(1.0, max(0.0, (z1 - z) / (z1 - z0))) - 0.2), ([(x2, z2), (x3, z2), (x3, z3), (x2, z3)], largo)], cavas=[(-19.8, 7.8, -40.6, -32.0, 7.26), (2.0, 7.5, -0.5, 6.0, 7.4)])
    return chao


def ponta_do_beco(nome): return becos[nome]['pts'][-1]


trilhas = [[ponta_do_beco('leste'), (43.6, 0.0, 18.0), (44.6, 0.0, 10.0), ponta_do_beco('largo')], [ponta_do_beco('cripta'), (-47.0, 0.0, -4.0), (-42.0, 0.0, 18.0), (-36.0, 0.0, 30.0), ponta_do_beco('oeste')], [ponta_do_beco('oeste'), (-26.0, 0.0, 46.0), (-14.0, 0.0, 54.6), (-1.6, 0.05, 56.4)]]


def vaso_da_mangueira(o):
    y = no_patio(*arvore) + sobeCalcada

    def faz():
        b = lugar(*centro)
        for i in range(16):
            a, c = math.tau * i / 16, math.tau * (i + 1) / 16
            q = lambda t, r, h: (arvore[0] + math.cos(t) * r, y + h, arvore[1] + math.sin(t) * r)
            b.k.quad(q(a, 0.86, 0.46), q(c, 0.86, 0.46), q(c, 1.32, 0.46), q(a, 1.32, 0.46), 'CastleStoneLight')
            b.k.quad(q(a, 1.32, 0.38), q(c, 1.32, 0.38), q(c, 1.24, 0.38), q(a, 1.24, 0.38), 'CastleStoneLight')
            b.k.quad(q(a, 1.32, 0.46), q(c, 1.32, 0.46), q(c, 1.32, 0.38), q(a, 1.32, 0.38), 'CastleStoneLight')
            b.k.quad(q(a, 1.24, 0.38), q(c, 1.24, 0.38), q(c, 1.24, -0.4), q(a, 1.24, -0.4), 'PlasterWhite')
            b.k.quad(q(c, 0.86, 0.46), q(a, 0.86, 0.46), q(a, 0.86, 0.3), q(c, 0.86, 0.3), 'CastleStoneLight')
        b.k.pol(horario3([(arvore[0] + math.cos(math.tau * i / 16) * 0.88, y + 0.34, arvore[1] + math.sin(math.tau * i / 16) * 0.88) for i in range(16)]), 'Dirt')
        b.casco([(arvore[0] + math.cos(math.tau * i / 12) * 1.27, y + h, arvore[1] + math.sin(math.tau * i / 12) * 1.27) for i in range(12) for h in (-0.3, 0.46)])
    o.depois.append(faz)
    mangueira(o, arvore[0], y, arvore[1], 7.4, 2.5, 5)


def ponte(o):
    x, z = ponte_mundo()
    a = lotes['acoteia'].yaw

    def faz():
        b = bloco('ponte')
        cs, sn = math.cos(math.radians(a)), math.sin(math.radians(a))
        e, d = (x - 0.95 * cs + 0.1 * sn, z + 0.95 * sn + 0.1 * cs), (x + 0.95 * cs + 0.1 * sn, z - 0.95 * sn + 0.1 * cs)
        if e[0] > d[0]: e, d = d, e
        p, q = (x - 1.15, 1.1), (x + 1.15, 1.1)
        n = 14
        y = largo + 0.045
        for u, v in ((p, e), (q, d)): b.k.tube((u[0], y - 0.17, u[1]), (v[0], y - 0.17, v[1]), 0.14, sides=4, color='WoodDark')
        m0, m1 = ((p[0] + q[0]) / 2, p[1]), ((e[0] + d[0]) / 2, (e[1] + d[1]) / 2)
        b.k.tube((m0[0], y - 0.17, m0[1]), (m1[0], y - 0.17, m1[1]), 0.14, sides=4, color='WoodDark')
        for i in range(n):
            t0, t1 = i / n + 0.004, (i + 1) / n - 0.004
            f = lambda u, v, t: (u[0] + (v[0] - u[0]) * t, y, u[1] + (v[1] - u[1]) * t)
            tabua_ = [f(p, e, t0), f(q, d, t0), f(q, d, t1), f(p, e, t1)]
            laje_solta(b, tabua_, 0.0, ('PlankDark', 'WoodLight')[i % 2], 0.08)
            b.k.pol([(x_, y_ - 0.08, z_) for x_, y_, z_ in horario3(tabua_)[::-1]], 'WoodDark')
        b.casco([(u, y - h, v) for u, v in (p, q, d, e) for h in (0.0, 0.3)])
        for u, v in ((p, e), (q, d)):
            guardas(b, [[Vector((u[0], y, 1.2)), Vector((v[0], y, v[1]))]], 'madeira')
    o.depois.append(faz)
    return x


def marco_entrada(o):
    x, z, rumo = ponto(1.4, -5.4)

    def faz():
        b = lugar(x, z, 'marco')
        with b.frame(x, 0.0, z, rumo + 180):
            b.k.tijolo(-1.7, -0.6, -0.3, 1.7, 0.3, 0.3, 'CastleStone', sem='b')
            b.k.tijolo(-1.5, 0.3, -0.18, 1.5, 1.75, 0.18, 'PlasterWhite', sem='b')
            for s in (-1, 1):
                b.k.tijolo(s * 1.5 - 0.24, 0.3, -0.26, s * 1.5 + 0.24, 2.15, 0.26, 'ClothBlue', sem='b')
                b.k.tijolo(s * 1.5 - 0.3, 2.15, -0.32, s * 1.5 + 0.3, 2.27, 0.32, 'White')
                vaso_pedra(b, s * 1.5, 2.27, 0, 0.7)
            b.k.tijolo(-1.3, 1.75, -0.24, 1.3, 1.87, 0.24, 'RoofTile')
            for lado in (0, 180):
                with b.frame(0, 0, 0, lado):
                    escrita(b, 'SANTA LUZIA', 0, 1.18, 0.19, 0, 0.36, 'ClothNavy', 'k', 2.3)
                    escrita(b, 'VILA DE 1742', 0, 0.72, 0.19, 0, 0.17, 'ClothNavy', 'd', 2.0)
            b.solido(-1.75, -0.6, -0.3, 1.75, 2.2, 0.3)
            b.marca('luz', 'TorchGlow', 0, 2.4, 1.6, 0, 7, 1.2, 1.5)
    o.depois.append(faz)


def rodameios(o):
    for c in o.corpos:
        grupos = {}
        for s in c.salas.values():
            m = estilos[s.op['parede']].get('meia') if not s.ceu else None
            if m: grupos.setdefault((m[0], 'ClothNavy' if 'azul' in m[1] and s.op['parede'] != 'in_azul' else 'PlasterOchre' if s.op['parede'] == 'in_padaria' else 'White'), []).append(s.nome)
        for (h, cor), nomes in grupos.items(): barras(c, nomes, cor, h, 'WoodDark')


def enfeites(o, solo):
    for i, (s, lado) in enumerate(((5.0, -1), (11.2, -1), (20.4, -1), (33.0, 1), (39.6, 1), (46.6, 1))):
        x, z, _ = ponto(s, lado * 3.18)
        o.poe('lz_poste', x, z, 0, y=float(sobe(s)) + sobeCalcada)
    for x in (-10.7, -1.3): o.poe('lz_poste', x, 8.75, 0, y=praca)
    for nome, us, y in (('rendeira', (0.85,), 2.2), ('venda', (-2.6,), 2.2), ('farmacia', (0.2,), 2.2), ('padaria', (-0.25, -3.6), 2.0), ('coronel', (-1.75, 1.75), 2.2), ('benzedeira', (-0.8,), 2.2), ('banda', (-2.6,), 2.2), ('acoteia', (-0.75,), 1.9), ('atelie', (-2.95, 1.6), 2.2)):
        c = next(k for k in o.corpos if k.nome == nome)
        for u in us: fora_em(c, 'lz_lampiao', 'n', u, y, 0.0)
    for i, s in enumerate((6.0, 10.5, 15.0, 19.0, 33.5, 37.5, 41.5, 45.5)):
        (x0, z0, _), (x1, z1, _) = ponto(s, meiaCalcada), ponto(s, -meiaCalcada)
        if 30 < s < 41.6 or s < 8.6: continue
        bandeirinhas(o, (x0, float(sobe(s)) + 3.75, z0), (x1, float(sobe(s)) + 3.75, z1), 0.55, i)
    c = next(k for k in o.corpos if k.nome == 'igreja')
    for i, x in enumerate((-10.6, -7.6, 6.4, 9.4, 11.8)): primavera(c, x, 1.2, 0, 2.6, 1.9, L + 0.98, 60 + i, ('BlossomPink', 'BlossomYellow')[i % 3 == 1], True)
    marco_entrada(o)
    for i, (x, z, r) in enumerate(((-24, 4, 3.4), (-27, 22, 3.0), (17, 12, 3.2), (27, 8, 2.8), (-26, -16, 3.6), (16, -20, 3.4), (21, -30, 3.0), (-28, -31, 2.8), (30, 48, 0), (-26, 44, 3.2), (6, -46, 3.0), (-14, -48, 3.2))):
        if r: mangueira(o, x, solo(x, z) - 0.1, z, 6.0 + (i % 3) * 0.8, r, 20 + i)
    for i, (x, z) in enumerate(((-15.4, 47.6), (36.0, 33.0), (-20.0, 40.5), (33, 14), (-34, 8))): palmeira(o, x, solo(x, z) - 0.05, z, 7.5 + i % 3, 40 + i, 2.8)


def poucos_postos(o, salas, fora):
    guarda_, soltos = {}, 0
    for q in o.pontos[:]:
        if q[1] != 'posto': continue
        chave = (q[0].nome if q[0] else '', q[-1])
        if chave == ('', ''):
            soltos += 1
            if soltos <= fora: continue
        elif chave in salas and chave not in guarda_:
            guarda_[chave] = 1
            continue
        o.pontos.remove(q)


def santa_luzia():
    o = Obra('santa_luzia', 'ILHA/', 'Santa Luzia')
    o.alcance = 62.0
    chao = ruas(o)
    solo = chao.solo
    vaso_da_mangueira(o)
    x = ponte(o)
    igreja_(o, x)
    casas(o, x)
    enfeites(o, solo)
    rodameios(o)
    aligeira_vila(o)
    sitio(o, 'nivelado', 58, 14)
    ronda(o, *[(ponto(s)[0], float(sobe(s)), ponto(s)[1]) for s in range(4, 49, 9)], (-6, praca, 12), (-6, largo, -2), (3.5, largo, -11), (-15.5, largo, -11), (2.6, largo, -20), (-17.2, largo, -20))
    for s, d, g in ((11.0, 0.8, 0), (29.0, -1.0, 0), (43.0, 0.5, 0)): o.posto(*ponto(s, d)[:2], g, 'guarda' if s != 29.0 else 'convidado', y=float(sobe(s)))
    o.posto(-5.0, 13.2, 0, 'convidado', y=praca)
    poucos_postos(o, (('igreja', 'cripta'), ('igreja', 'nave'), ('igreja', 'mirante'), ('igreja', 'cemiterio'), ('igreja', 'largo'), ('coronel', 'salao'), ('atelie', 'oficina'), ('botequim', 'bar')), 1)
    o.vistas += [('chegada', (-3.5, 1.9, 63), (2, 9, 20)), ('ladeira', (*(lambda q: (q[0], float(sobe(24)) + 1.7, q[1]))(ponto(24)),), (-6, 13, 0)), ('largo', (-6, praca + 1.7, 15.5), (-6, 19, -16)), ('igreja', (6, largo + 1.7, 0.2), (-7, 20, -20)), ('leste', (62, 14, 20), (-4, 9, 0)), ('oeste', (-66, 12, 10), (-4, 9, 0)), ('sul', (-20, 16, -78), (-4, 10, -10)), ('alto_norte', (30, 52, 84), (0, 4, 4)), ('longe', (40, 6, 190), (-2, 12, 0), 45), ('mirante', (-9.75, igreja + 10.55, -17.35), (4, 3, 40)), ('sino', (12, igreja + 17.4, -2), (-4, 18, -20)), ('praca', (-1.5, praca + 1.7, 9.2), (-14, 8, 12)), ('ladeira_desce', (*(lambda q: (q[0], float(sobe(46)) + 1.8, q[1]))(ponto(46)),), (*(lambda q: (q[0], float(sobe(20)) + 2.0, q[1]))(ponto(20)),))]
    o.saque_nas_salas({'venda/venda': ('Market', 8), 'padaria/padaria': ('Kitchen', 2), 'banda/alojamento': ('Bedroom', 4), 'coronel/quarto': ('Bedroom', 3), 'coronel/salao': ('Living', 4), 'coronel/cozinha': ('Kitchen', 2), 'coronel/cofre': ('Military', 2), 'igreja/cripta': ('General', 4), 'igreja/sacristia': ('Church', 3)})
    o.termina()


def aligeira_vila(o):
    for q in o.itens:
        if q.nome not in levesLuzia: continue
        foco, q.nome = chama_de(q.nome), leve(q.nome, levesLuzia[q.nome])
        if foco: chamas[q.nome] = foco
        q.p = acervo[q.nome]
    todos, o.itens = o.itens, [q for q in o.itens if q.nome in acervo and not q.nome.startswith('lz_')]
    aligeira(o)
    o.itens = todos


if 'santa_luzia' in args() or not args(): santa_luzia()
