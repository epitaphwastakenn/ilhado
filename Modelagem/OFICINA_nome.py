import math, os, random, sys, time

regra = 'NOME TAPADO (22)'
limite, placar, fino, angulos = 0.15, 0.17, 0.25, (0, -30, 30)
alturaOlho = 1.62
predios = 'ALOJAMENTO DELEGACIA HOSPITAL PREFEITURA HOTEL CINEMA CINE MERCADO CENTRAL ESTACAO RETRANSMISSOR BUNKER IGREJA CAPELA ESCOLA CASSINO ADEGA SERRARIA FAZENDA SITIO POSTO CABANA CHALE VILLA VILA OFICINA PADARIA FARMACIA BAR RESTAURANTE TAVERNA CORREIO BANCO MUSEU FAROL TELEFERICO POUSADA PENSAO ARMAZEM FERRARIA RADIO HANGAR AEROPORTO PORTO TORRE SAUNA EMPORIO MERCEARIA LOJA ACOUGUE FERRAGEM IMPORTADORA DOCERIA CHOCOLATE SANATORIO'.split()
comuns = 'PARA COMO MAIS GELO NEVE CASA NORTE FRIO AGUA'.split()
placas = ('placa', 'letreiro', 'tabuleta', 'portico', 'fachada', 'bonde')
caixotes = ('caixa', 'caixote', 'engradado', 'barril', 'barris', 'carga', 'saco')
nomesDoJogo = set()
mortos = []


def bancada():
    import ABISMO_marcenaria, ZM_molde
    from ABISMO_base import blocos, postos_
    return ABISMO_marcenaria, ZM_molde, blocos, postos_


def letras_de(blocos, marcenaria, molde):
    saida = []
    for q in marcenaria.escritas:
        k, faces, *_ = q
        if k.bm.is_valid: saida.append([marcenaria.frases.get(id(q), q[5]), [(k, f) for f in faces if f.is_valid], None])
    return saida


def letras_de_prop(blocos, molde, postos):
    dono, saida = {}, {}
    for i, (nome, _, faixas, *_r) in enumerate(postos):
        for k, a, z in faixas: dono.setdefault(id(k), []).append((a, z, i, nome))
    for b in blocos.values():
        for tag, k in b.kits.items():
            camada = k.bm.faces.layers.int.get('liso') if k.bm.is_valid else None
            if not camada: continue
            faixas = sorted(dono.get(id(k), []))
            n = 0
            for i, f in enumerate(k.bm.faces):
                v = f[camada]
                if v < 2: continue
                while n < len(faixas) and faixas[n][1] <= i: n += 1
                meu = faixas[n][2:] if n < len(faixas) and faixas[n][0] <= i else (None, None)
                saida.setdefault((v, meu[0]), [molde.textos[v // 2], [], meu])[1].append((k, f))
    return list(saida.values())


def frente_de(faces):
    from mathutils import Vector
    soma = Vector()
    for _, f in faces:
        f.normal_update()
        soma += f.normal * f.calc_area()
    return soma.normalized() if soma.length > 1e-9 else soma


def mede(letra):
    from mathutils import Vector
    texto, faces, dono = letra
    n = frente_de(faces)
    frente = [f for _, f in faces if f.normal.dot(n) > 0.35]
    pts = [v.co for f in frente for v in f.verts]
    if not pts or n.length < 0.5: return None
    plano = Vector((n.x, 0, n.z))
    if plano.length < 0.35: return None
    plano.normalize()
    lado = Vector((plano.z, 0, -plano.x))
    c = Vector([(min(p[i] for p in pts) + max(p[i] for p in pts)) / 2 for i in range(3)])
    w = max(p.dot(lado) for p in pts) - min(p.dot(lado) for p in pts)
    h = max(p.y for p in pts) - min(p.y for p in pts)
    return dict(texto=texto, faces=faces, frente=frente, dono=dono, n=plano, c=c, w=w, h=h, lado=lado)


def agrupa(lista):
    pai = list(range(len(lista)))

    def raiz_(i):
        while pai[i] != i: i = pai[i]
        return i
    for i, a in enumerate(lista):
        for j in range(i):
            b = lista[j]
            d = b['c'] - a['c']
            if a['n'].dot(b['n']) < 0.95 or abs(d.dot(a['n'])) > 0.25: continue
            if abs(d.y) < (a['h'] + b['h']) * 0.5 + max(a['h'], b['h']) * 1.1 and abs(d.dot(a['lado'])) < (a['w'] + b['w']) * 0.5 + max(a['h'], b['h']): pai[raiz_(i)] = raiz_(j)
    grupos = {}
    for i, a in enumerate(lista): grupos.setdefault(raiz_(i), []).append(a)
    return list(grupos.values())


def amostra(faces, n, rng):
    areas = [f.calc_area() for f in faces]
    saida = []
    for f in rng.choices(faces, areas, k=n):
        v = [q.co for q in f.verts]
        i = rng.randrange(len(v) - 2) + 1
        a, b = rng.random(), rng.random()
        if a + b > 1: a, b = 1 - a, 1 - b
        saida.append(v[0] + (v[i] - v[0]) * a + (v[i + 1] - v[0]) * b + f.normal * 0.006)
    return saida


def arvore_de(blocos):
    from mathutils.bvhtree import BVHTree
    pts, faces, donos = [], [], []
    for b in blocos.values():
        for tag, k in b.kits.items():
            if not k.bm.is_valid or tag[0] == 'v' or tag in ('mv', 'mvt', 'pv', 'a', 'ma', 'gn'): continue
            onde = {}
            for f in k.bm.faces:
                ids = []
                for v in f.verts:
                    if v not in onde:
                        onde[v] = len(pts)
                        pts.append(v.co.copy())
                    ids.append(onde[v])
                faces.append(ids)
                donos.append((b.nome, k.slots[f.material_index]))
    return (BVHTree.FromPolygons(pts, faces) if faces else None), donos


def sala_em(o, p):
    for c in o.corpos:
        v = c.volta @ p
        for s in c.salas.values():
            if s.ceu or not s.y - 0.2 < v.y < s.y + s.h + 0.1: continue
            x0, x1, z0, z1 = s.caixa
            if c.polar and math.hypot(v.x, v.z) < z1 or not c.polar and x0 - 0.02 < v.x < x1 + 0.02 and z0 - 0.02 < v.z < z1 + 0.02: return c.nome, s.nome
    return None


def atras_de_parede(o, arvore, olho, c):
    d = (c - olho).normalized()
    bate = arvore.ray_cast(olho, d, (c - olho).length - 0.6)[0]
    return bate is not None and o.cheio(*(bate + d * 0.06)) is not None


def quem_tapa(arvore, donos, olho, pts):
    from collections import Counter
    conta = Counter()
    for p in pts:
        d = p - olho
        ponto, _, i, _ = arvore.ray_cast(olho, d / d.length, d.length - 0.03)
        if i is not None: conta[(*donos[i], round((p - ponto).length, 1))] += 1
    return '%s %s a %.1f m' % conta.most_common(1)[0][0] if conta else ''


def limpo(t):
    import unicodedata
    return [p for p in ''.join(c if c.isalnum() else ' ' for c in unicodedata.normalize('NFD', t.upper()) if not unicodedata.combining(c)).split() if p]


def conhecidos():
    import re
    if not nomesDoJogo:
        caminho = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'Assets', 'Ilhado', 'Scripts', 'World', 'PieceCatalog.cs')
        nomesDoJogo.update(predios)
        if os.path.exists(caminho):
            with open(caminho, encoding='utf8') as f:
                for lista in re.findall(r'names = new\[\] \{([^}]*)\}', f.read()):
                    for nome in re.findall(r'"([^"]+)"', lista): nomesDoJogo.update(p for p in limpo(nome) if len(p) > 3 and p not in comuns)
    return nomesDoJogo


def eh_nome(o, texto, prop, h, dentro):
    if dentro or h < (placar if prop else 0.1) or prop and not any(p in prop for p in placas): return False
    meus = conhecidos() | {p for p in limpo(getattr(o, 'titulo', None) or '') if len(p) > 3}
    return any(p in meus for p in limpo(texto))


def olhos_de(o, arvore, c, n):
    from mathutils import Vector
    abaixo, saida = Vector((0, -1, 0)), []
    passos = (3.0, 6.0, 12.0) if c.y - o.terreno(c.x + n.x * 6, c.z + n.z * 6) < 6.5 else (3.0, 6.0, 12.0, 24.0)
    for d in passos:
        for g in angulos:
            a = math.radians(g)
            q = c + Vector((n.x * math.cos(a) + n.z * math.sin(a), 0, n.z * math.cos(a) - n.x * math.sin(a))) * d
            solo = o.terreno(q.x, q.z)
            bate = arvore.ray_cast(Vector((q.x, solo + 1.9, q.z)), abaixo, 2.2)[0]
            olho = Vector((q.x, (max(solo, bate.y) if bate is not None else solo) + alturaOlho, q.z))
            if o.cheio(*olho) or sala_em(o, olho) or arvore.ray_cast(olho, Vector((0, 1, 0)), 0.25)[0] is not None or atras_de_parede(o, arvore, olho, c): continue
            saida.append((d, g, olho))
    return saida


def some_em(lanca, olho, pts):
    import numpy as np
    P, olho = np.asarray(pts, float), np.asarray(olho, float)
    D = P - olho
    L = np.linalg.norm(D, axis=1)
    D /= L[:, None]
    bate = lanca(np.repeat([olho], len(P), 0), D, L - 0.03)
    tapa = np.isfinite(bate)
    if not tapa.any(): return 0.0
    i = np.where(tapa)[0]
    lado = np.column_stack((D[i, 2], np.zeros(len(i)), -D[i, 0]))
    lado /= np.linalg.norm(lado, axis=1)[:, None]
    magro = np.zeros(len(i), bool)
    for eixo in (lado, np.cross(D[i], lado)):
        livre = np.ones(len(i), bool)
        for s in (-1, 1):
            alvo = olho + D[i] * bate[i][:, None] + eixo * (s * fino)
            E = alvo - olho
            M = np.linalg.norm(E, axis=1)
            outro = lanca(np.repeat([olho], len(i), 0), E / M[:, None], np.minimum(M + 0.4, L[i] - 0.03))
            livre &= ~(np.abs(outro - M) < 0.4)
        magro |= livre
    magro &= L[i] - bate[i] > 0.5
    return float((~magro).sum() / len(P))


def veredito(medidas): return min((v for _, _, v in medidas), default=None)


def tira_tapados(o):
    from mathutils import Vector
    import numpy as np
    marcenaria, molde, blocos, postos = bancada()
    mortos.clear()
    t = time.time()
    lista = [q for q in (mede(l) for l in letras_de(blocos, marcenaria, molde) + letras_de_prop(blocos, molde, postos)) if q]
    if not lista: return []
    (arvore, donos), saida, rng = arvore_de(blocos), [], random.Random(5)
    pedidos, ficam, propsFora, calados = [limpo(p) for p in getattr(o, 'nomesFora', ())], [limpo(p) for p in getattr(o, 'nomesFicam', ())], {}, 0
    tem = lambda listas, texto: any(all(p in limpo(texto) for p in q) for q in listas)

    def lanca(O, D, L):
        fim = np.full(len(O), np.inf)
        for i in range(len(O)):
            if L[i] <= 0: continue
            d = arvore.ray_cast(Vector(O[i]), Vector(D[i]), float(L[i]))[3]
            if d is not None: fim[i] = d
        return fim
    for grupo in agrupa(lista):
        grupo.sort(key=lambda q: (-round(q['c'].y, 2), q['c'].dot(q['lado'])))
        texto = ' '.join(dict.fromkeys(q['texto'] for q in grupo))
        c, n, h = sum((q['c'] for q in grupo), Vector()) / len(grupo), grupo[0]['n'], max(q['h'] for q in grupo)
        dono = grupo[0]['dono']
        prop, dentro, pedido = dono[1] if dono else None, sala_em(o, c + n * 0.35), tem(pedidos, texto)
        if not pedido and not eh_nome(o, texto, prop, h, dentro):
            if prop and any(p in prop for p in caixotes) and esmagada(arvore, c, n, grupo):
                mortos.extend(f for g in grupo for f in g['faces'])
                calados += 1
            continue
        pts = amostra([f for q in grupo for f in q['frente']], 90, rng)
        olhos = olhos_de(o, arvore, c, n)
        medidas = [(d, g, some_em(lanca, e, pts)) for d, g, e in olhos]
        some, pior = veredito(medidas), max(zip(medidas, olhos), key=lambda w: w[0][2], default=None)
        saida.append(dict(texto=texto, prop=prop, centro=[round(v, 2) for v in c], giro=round(math.degrees(math.atan2(n.x, n.z))), h=round(h, 2), some=None if some is None else round(some, 2), medidas=[[d, g, round(v, 2)] for d, g, v in medidas], quem=quem_tapa(arvore, donos, pior[1][2], pts) if pior and pior[0][2] > limite else '', tirado=pedido or some is not None and some > limite and not tem(ficam, texto), pedido=pedido, olhos=[[d, g, [round(v, 3) for v in e]] for d, g, e in olhos], pontos=[[round(v, 3) for v in p] for p in pts]))
        saida[-1]['grupo'] = grupo
    for q in saida:
        if q['tirado'] and not q['pedido'] and any(p is not q and p['texto'] == q['texto'] and p['some'] is not None and p['some'] <= limite and math.dist(p['centro'], q['centro']) < 0.7 and abs((p['giro'] - q['giro']) % 360 - 180) < 20 for p in saida): q.update(tirado=False, costas=True)
    for q in saida:
        grupo, dono = q.pop('grupo'), None
        if q['tirado']:
            mortos.extend(f for g in grupo for f in g['faces'])
            print('  NOME TAPADO tirado: "%s" em (%.1f %.1f %.1f)%s, sumia %s%%, atras de %s' % (q['texto'], *q['centro'], ' de ' + q['prop'] if q['prop'] else '', '?' if q['some'] is None else round(q['some'] * 100), q['quem'] or 'pedido da planta'))
        dono = grupo[0]['dono']
        if dono and dono[0] is not None: propsFora.setdefault(dono[0], []).append(q['tirado'])
    for i, todos in propsFora.items():
        nome, _, faixas, *_r = postos[i]
        from OFICINA_acervo import acervo
        if not all(todos) or not any(p in nome for p in ('placa', 'letreiro', 'tabuleta')) or acervo[nome].onde != 'parede' or marcado(nome): continue
        for k, a, z in faixas:
            k.bm.faces.ensure_lookup_table()
            mortos.extend((k, k.bm.faces[j]) for j in range(a, z))
        print('  placa inteira tirada:', nome)
    if '-comnomes' not in sys.argv: encolhe()
    else: mortos.clear()
    print('NOMES: %d nomes de lugar, %d tirados, %d rotulos de caixa escondidos, %.1f s' % (len(saida), sum(q['tirado'] for q in saida), calados, time.time() - t))
    return saida


def esmagada(arvore, c, n, grupo):
    from mathutils import Vector
    lado, folga = Vector((n.z, 0, -n.x)), max(q['w'] for q in grupo) * 0.3
    return all(arvore.ray_cast(c + n * 0.03 + lado * (folga * s), n, 0.45)[0] is not None for s in (-1, 0, 1))


def marcado(nome):
    from OFICINA import chama_de
    return chama_de(nome) is not None


def encolhe():
    for k, f in mortos:
        if not f.is_valid: continue
        v = f.verts[0].co.copy()
        for q in f.verts: q.co = v


def enterra():
    import bmesh
    porKit = {}
    for k, f in mortos:
        if k.bm.is_valid and f.is_valid: porKit.setdefault(id(k), (k, {}))[1][f] = 1
    from ABISMO_base import blocos
    if mortos:
        for nome, b in blocos.items():
            if not nome.startswith('lod_'): continue
            for k in b.kits.values():
                if k.bm.is_valid: porKit.setdefault(id(k), (k, {}))[1].update((f, 1) for f in k.bm.faces if f.calc_area() < 1e-12)
    for k, faces in porKit.values(): bmesh.ops.delete(k.bm, geom=list(faces), context='FACES')
    mortos.clear()


def trava(mapa):
    import numpy as np
    from OFICINA_nucleo import Malha
    nomes = [q for q in mapa.info.get('nomes', []) if not q['tirado'] and not q.get('costas') and q['olhos']]
    if not nomes: return []
    T = np.concatenate([p.pontos[p.tris] for p in mapa.partes if p.campos[0] in ('malha', 'brilho') and len(p.tris) and not p.nome.endswith(('.longe', '.noite'))])
    malha, saida = Malha(T, np.zeros(len(T), np.int32)), []

    def lanca(O, D, L):
        k, t = malha.raios(O, D)
        return np.where((t >= 0) & (k < L), k, np.inf)
    for q in nomes:
        medidas = [(d, g, some_em(lanca, e, q['pontos'])) for d, g, e in q['olhos']]
        some = veredito(medidas)
        if some > limite: saida.append((regra, some, *q['centro'], '"%s"%s some %d%% na melhor posicao de quem chega' % (q['texto'], ' de ' + q['peca'] if q.get('peca') else '', some * 100)))
    return saida
