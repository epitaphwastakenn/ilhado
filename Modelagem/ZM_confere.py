import bpy, bmesh, math, os, random, re, runpy, sys, time
from collections import Counter, defaultdict
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
import ilhado_blender

pasta = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, pasta)
exportar = ilhado_blender.export
mapas = ('ilha', 'tundra', 'deserto', 'abismo')
entram = {'entulho_teto', 'neve_monte', 'gelo', 'gelo_da_queda', 'cristal', 'crescimento', 'fungo', 'alga', 'tubulacao', 'duto_ar', 'trilho'}
opcoes, totais = set(), []
criaturas = {'': (), 'comum': ('zumbi', 'corredor', 'inchado', 'brutal'), 'deserto': ('parasita', 'cientista', 'vidente', 'couracado'), 'tundra': ('lobo_mutante', 'alce_mutante', 'corvos_mutantes', 'liquidador', 'urso_mutante'), 'ilha': ('afogado', 'lanterna', 'caranguejo_broca', 'mergulhador'), 'abismo': ('mineiro_cristal', 'eco_nadir', 'verme_lume', 'capataz')}


def unity(v): return Vector((-v[0], v[2], -v[1]))


class Tri:
    __slots__ = ('a', 'b', 'c', 'n', 'cor', 'parte', 'peca', 'grupo', 'tam')


def texto(p): return '(%.2f %.2f %.2f)' % (p.x, p.y, p.z)


class Cena:
    def __init__(self, nome):
        self.nome = nome
        self.tema = nome.split('_')[0]
        self.principal = nome in mapas
        self.raio = 56 if self.principal else 13
        self.tris, self.pontos, self.indices, self.marcas, self.nomes = [], [], [], defaultdict(list), {}
        self.partes = Counter()
        pecas = getattr(sys.modules['DEADZONE_base'].Kit, 'pecas', []) if 'DEADZONE_base' in sys.modules else []
        bpy.context.view_layer.update()
        solta = 0
        self.solidos = 0
        for obj in bpy.context.scene.objects:
            campos = obj.name.split(';')
            if obj.type == 'EMPTY':
                if len(campos) >= 7: self.marcas[campos[0]].append((campos[1], unity(obj.matrix_world.translation), float(campos[2]), tuple(float(q) for q in campos[3:6])))
                continue
            if obj.type != 'MESH' or len(campos) < 2: continue
            if campos[0] == 'solido':
                self.solidos += 1
                continue
            mesh = obj.data
            mesh.calc_loop_triangles()
            cores = [s.material.name.split('.')[0] if s.material else 'White' for s in obj.material_slots] or ['White']
            base = len(self.pontos)
            self.pontos += [unity(obj.matrix_world @ v.co) for v in mesh.vertices]
            pai = {}

            def raiz(i):
                while pai.setdefault(i, i) != i:
                    pai[i] = pai[pai[i]]
                    i = pai[i]
                return i
            solda = {}
            for v in mesh.vertices:
                p = self.pontos[base + v.index]
                chave = (round(p.x * 2000), round(p.y * 2000), round(p.z * 2000))
                pai[raiz(v.index)] = raiz(solda.setdefault(chave, v.index))
            for f in mesh.polygons:
                for i in f.vertices[1:]: pai[raiz(i)] = raiz(f.vertices[0])
            camada = mesh.attributes.get('peca')
            donos = [d.value for d in camada.data] if camada else None
            for t in mesh.loop_triangles:
                q = Tri()
                i, j, k = t.vertices
                q.a, q.b, q.c = self.pontos[base + i], self.pontos[base + k], self.pontos[base + j]
                n = (q.b - q.a).cross(q.c - q.a)
                q.tam = n.length / 2
                if q.tam < 1e-9: continue
                q.n = n.normalized()
                q.cor = cores[min(t.material_index, len(cores) - 1)]
                q.parte = campos[0] + ';' + campos[1]
                q.peca = donos[t.polygon_index] if donos else 0
                q.grupo = (len(self.partes), raiz(i))
                self.tris.append(q)
                self.indices.append((base + i, base + k, base + j))
            self.partes[campos[0] + ';' + campos[1]] += len(mesh.loop_triangles)
        for i, p in enumerate(pecas): self.nomes[i + 1] = p.nome

    def dono(self, t): return self.nomes.get(t.peca, 'peca %d' % t.peca) if t.peca else t.parte


def brigas(c):
    planos = defaultdict(list)
    for i, t in enumerate(c.tris):
        if t.tam < 2e-5 or t.parte.startswith(('vidro', 'terra', 'agua', 'ceu')): continue
        n = t.n
        planos[round(n.x * 60), round(n.y * 60), round(n.z * 60), round(n.dot(t.a) / 0.01)].append(i)
    arvore = BVHTree.FromPolygons(c.pontos, c.indices)
    achados, vistos = [], {}

    def recorta(alvo, corte, u, w, o):
        q = [((p - o).dot(u), (p - o).dot(w)) for p in alvo]
        r = [((p - o).dot(u), (p - o).dot(w)) for p in corte]
        if sum(a[0] * b[1] - a[1] * b[0] for a, b in zip(r, r[1:] + r[:1])) < 0: r.reverse()
        for a, b in zip(r, r[1:] + r[:1]):
            lado = lambda p: (b[0] - a[0]) * (p[1] - a[1]) - (b[1] - a[1]) * (p[0] - a[0])
            novo = []
            for p, s in zip(q, q[1:] + q[:1]):
                x, y = lado(p), lado(s)
                if x >= 0: novo.append(p)
                if (x >= 0) != (y >= 0): novo.append((p[0] + (s[0] - p[0]) * x / (x - y), p[1] + (s[1] - p[1]) * x / (x - y)))
            q = novo
            if len(q) < 3: return 0.0, None
        area = abs(sum(a[0] * b[1] - a[1] * b[0] for a, b in zip(q, q[1:] + q[:1]))) / 2
        return area, o + u * (sum(p[0] for p in q) / len(q)) + w * (sum(p[1] for p in q) / len(q))
    for chave, lista in planos.items():
        vizinhos = lista + planos.get((*chave[:3], chave[3] + 1), [])
        if len(vizinhos) < 2: continue
        t0 = c.tris[lista[0]]
        u = t0.n.orthogonal().normalized()
        w = t0.n.cross(u)
        casas = defaultdict(list)
        caixas = {}
        for i in vizinhos:
            t = c.tris[i]
            xs, ys = [p.dot(u) for p in (t.a, t.b, t.c)], [p.dot(w) for p in (t.a, t.b, t.c)]
            caixas[i] = (min(xs), max(xs), min(ys), max(ys))
            casa = 1.5
            for x in range(math.floor(min(xs) / casa), math.floor(max(xs) / casa) + 1):
                for y in range(math.floor(min(ys) / casa), math.floor(max(ys) / casa) + 1): casas[x, y].append(i)
        feitos = set()
        meus = set(lista)
        for grupo in casas.values():
            for m, i in enumerate(grupo):
                for j in grupo[m + 1:]:
                    if i not in meus and j not in meus or (i, j) in feitos: continue
                    s, t = c.tris[i], c.tris[j]
                    if s.cor == t.cor and s.parte.split(';')[0] == t.parte.split(';')[0] or s.grupo == t.grupo or s.peca and s.peca == t.peca: continue
                    p, q = caixas[i], caixas[j]
                    if min(p[1], q[1]) - max(p[0], q[0]) < 0.003 or min(p[3], q[3]) - max(p[2], q[2]) < 0.003: continue
                    feitos.add((i, j))
                    if s.n.dot(t.n) < 0.9998 or abs(s.n.dot(t.a - s.a)) > 0.005: continue
                    area, meio = recorta((s.a, s.b, s.c), (t.a, t.b, t.c), u, w, s.a)
                    if area < 0.00008: continue
                    if arvore.ray_cast(meio + s.n * 0.007, s.n, 0.03)[0] is not None: continue
                    k = (c.dono(s), c.dono(t), round(meio.x), round(meio.y), round(meio.z))
                    if k in vistos: vistos[k][0] += area
                    else: vistos[k] = [area, meio, s, t]
    for k, (area, meio, s, t) in sorted(vistos.items(), key=lambda q: -q[1][0]): achados.append('ZFIGHTING %s: %s (%s) com %s (%s), %.0f cm2' % (texto(meio), k[0], s.cor, k[1], t.cor, area * 10000))
    return achados


def malha(tris):
    pts, idx = [], []
    for t in tris:
        idx.append((len(pts), len(pts) + 1, len(pts) + 2))
        pts += [t.a, t.b, t.c]
    return BVHTree.FromPolygons(pts, idx)


def amostras(tris, limite=240):
    pts = {}
    for t in tris:
        for p in (t.a, t.b, t.c): pts[round(p.x, 3), round(p.y, 3), round(p.z, 3)] = p
        if t.tam > 0.01:
            m = (t.a + t.b + t.c) / 3
            pts[round(m.x, 3), round(m.y, 3), round(m.z, 3)] = m
            for a, b in ((t.a, t.b), (t.b, t.c), (t.c, t.a)):
                n = int((b - a).length / 0.3)
                for i in range(1, n): 
                    p = a.lerp(b, i / n)
                    pts[round(p.x, 3), round(p.y, 3), round(p.z, 3)] = p
    pts = list(pts.values())
    return pts if len(pts) <= limite else random.Random(3).sample(pts, limite)


def cortes(c):
    achados = []
    por = defaultdict(list)
    base = []
    for t in c.tris:
        if t.peca: por[t.peca].append(t)
        elif not t.parte.startswith(('vidro', 'terra', 'agua', 'ceu')) and t.tam > 0.002: base.append(t)
    if not por: return ['AVISO sem pecas da ZM_props neste modelo: cortes entre objetos nao conferidos']
    estrutura = malha(base) if base else None
    dados = {}
    for n, tris in por.items():
        pts = [p for t in tris for p in (t.a, t.b, t.c)]
        lo, hi = Vector([min(p[i] for p in pts) for i in range(3)]), Vector([max(p[i] for p in pts) for i in range(3)])
        dados[n] = [amostras(tris), lo, hi, None, tris]

    def fundo(arvore, p, alcance):
        q, n, _, d = arvore.find_nearest(p, alcance)
        return 0.0 if q is None or (p - q).dot(n) >= -d * 0.5 else d
    livres = entram | getattr(sys.modules['DEADZONE_base'].Kit, 'entram', set())
    for n, (pts, lo, hi, _, tris) in dados.items():
        if c.nomes.get(n) in livres or not estrutura: continue
        pior, onde, quantos = 0.0, None, 0
        for p in pts:
            d = fundo(estrutura, p, 0.6)
            if d > 0.018: quantos += 1
            if d > pior: pior, onde = d, p
        if pior > 0.018 and quantos > 1:
            _, _, i, _ = estrutura.find_nearest(onde)
            achados.append('CORTA %s: %s entra %.0f cm em %s' % (texto(onde), c.nomes.get(n, n), pior * 100, base[i].parte + ' ' + base[i].cor))
    ordem = sorted(dados)
    casas = defaultdict(set)
    for n in ordem:
        _, lo, hi, _, _ = dados[n]
        for x in range(math.floor(lo.x / 2), math.floor(hi.x / 2) + 1):
            for z in range(math.floor(lo.z / 2), math.floor(hi.z / 2) + 1): casas[x, z].add(n)
    pares = {(a, b) for s in casas.values() for a in s for b in s if a < b}
    for a, b in sorted(pares):
        if c.nomes.get(a) in livres or c.nomes.get(b) in livres: continue
        da, db = dados[a], dados[b]
        if any(min(da[2][i], db[2][i]) - max(da[1][i], db[1][i]) < 0.018 for i in range(3)): continue
        folga = 0.07 if 'esqueleto' in (c.nomes.get(a), c.nomes.get(b)) else 0.018
        pior, onde, quantos = 0.0, None, 0
        for u, w in ((da, db), (db, da)):
            if w[3] is None: w[3] = malha(w[4])
            for p in u[0]:
                if any(p[i] < w[1][i] + 0.015 or p[i] > w[2][i] - 0.015 for i in range(3)): continue
                d = fundo(w[3], p, 0.5)
                if d > folga: quantos += 1
                if d > pior: pior, onde = d, p
        if pior > folga and quantos > 1: achados.append('CORTA %s: %s e %s se atravessam %.0f cm' % (texto(onde), c.nomes.get(a, a), c.nomes.get(b, b), pior * 100))
    return achados


def dentro(p, centro, yaw, meia, y0, y1):
    a = math.radians(yaw)
    d = p - centro
    x, z = d.x * math.cos(a) - d.z * math.sin(a), d.x * math.sin(a) + d.z * math.cos(a)
    return meia[0] <= x <= meia[1] and meia[2] <= z <= meia[3] and y0 <= d.y <= y1


def livre(c):
    volumes = []
    for tag, p, yaw, s in c.marcas['porta']: volumes.append(('porta ' + tag, p, yaw, (-s[0] / 2 + 0.06, s[0] / 2 - 0.06, -1.1, 1.3), 0.12, s[1] - 0.06))
    for tag, p, yaw, s in c.marcas['folha']: volumes.append(('folha ' + tag, p, yaw, (-s[0] / 2 + 0.06, s[0] / 2 - 0.06, -0.8, max(0.8, s[0] * (0.5 if s[0] > 1.45 else 1.0))), 0.12, s[1] - 0.06))
    for tag, p, yaw, s in c.marcas['passa']: volumes.append(('passagem ' + tag, p, yaw, (-s[0] / 2 + 0.05, s[0] / 2 - 0.05, -s[2] / 2, s[2] / 2), 0.12, s[1] - 0.05))
    for tag, p, yaw, s in c.marcas['entrada']: volumes.append(('entrada ' + tag, p, yaw, (-s[0] / 2 + 0.1, s[0] / 2 - 0.1, -0.3, 1.5), 0.45, 2.1))
    for tag, p, yaw, s in c.marcas['caixa']: volumes.append(('caixa ' + tag, p, yaw, (-0.58, 0.58, -0.38, 0.38), 0.06, 0.75))
    achados = []
    if not volumes: return achados
    casas = defaultdict(list)
    for t in c.tris:
        if t.parte.startswith('vidro') and t.tam < 0.01: continue
        x0, x1 = min(t.a.x, t.b.x, t.c.x), max(t.a.x, t.b.x, t.c.x)
        z0, z1 = min(t.a.z, t.b.z, t.c.z), max(t.a.z, t.b.z, t.c.z)
        if (x1 - x0) * (z1 - z0) > 900: continue
        for x in range(math.floor(x0 / 2), math.floor(x1 / 2) + 1):
            for z in range(math.floor(z0 / 2), math.floor(z1 / 2) + 1): casas[x, z].append(t)
    for nome, p, yaw, meia, y0, y1 in volumes:
        r = max(abs(q) for q in meia) + 0.2
        perto = {id(t): t for x in range(math.floor((p.x - r) / 2), math.floor((p.x + r) / 2) + 1) for z in range(math.floor((p.z - r) / 2), math.floor((p.z + r) / 2) + 1) for t in casas[x, z]}
        a = math.radians(yaw)
        cantos = [p + Vector((x * math.cos(a) + z * math.sin(a), y, -x * math.sin(a) + z * math.cos(a))) for x in meia[:2] for y in (y0, y1) for z in meia[2:]]
        caixa = BVHTree.FromPolygons(cantos, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)])
        lista = list(perto.values())
        bate = Counter()
        if lista:
            for i, _ in malha(lista).overlap(caixa): bate[c.dono(lista[i])] += 1
            for t in lista:
                if dentro(t.a, p, yaw, meia, y0, y1): bate[c.dono(t)] += 1
        for dono, n in bate.most_common(4): achados.append('NO CAMINHO %s: %s dentro do espaco livre de %s' % (texto(p), dono, nome))
    return achados


def regras(c):
    m, a = c.marcas, []
    total = sum(c.partes.values())
    lim = (600000, 1900, 96) if c.principal else (45000, 250, 8)
    for nome, valor, teto in (('triangulos', total, lim[0]), ('solidos', c.solidos, lim[1]), ('luzes', len(m['luz']), lim[2])):
        if valor > teto: a.append('LIMITE %s %d, maximo %d' % (nome, valor, teto))
    if c.principal:
        moveis = Counter()
        for parte, n in c.partes.items():
            nome = parte.split(';')[1]
            resto = nome.split('.', 1)[1] if '.' in nome else ''
            if resto.startswith('moveis') or resto.endswith(('_moveis', '_moveis_longe')): moveis[nome.split('.')[0]] += n
        mobilia = sum(moveis.values())
        print('    arquitetura %d, moveis %d triangulos' % (total - mobilia, mobilia))
        if total - mobilia > 250000: a.append('LIMITE arquitetura %d triangulos, maximo 250000' % (total - mobilia))
        if mobilia > 350000: a.append('LIMITE moveis %d triangulos, maximo 350000' % mobilia)
        for nome, n in moveis.items():
            if n > 40000: a.append('LIMITE moveis da area %s: %d triangulos, maximo 40000' % (nome, n))
    for parte, n in c.partes.items():
        if n > 60000: a.append('LIMITE parte %s com %d triangulos, maximo 60000' % (parte, n))
    longe = max((math.hypot(p.x, p.z) for p in c.pontos), default=0)
    if longe > c.raio + 0.05: a.append('FORA DO RAIO %.1f m, maximo %d' % (longe, c.raio))
    if len(m['distrito']) != 1: a.append('REGRA falta fecha() com titulo')
    elif m['distrito'][0][3][0] > c.raio + 0.05: a.append('REGRA fecha() com raio %.1f, maximo %d' % (m['distrito'][0][3][0], c.raio))
    fundo = min((p.y for _, p, _, _ in m['cova']), default=0)
    if fundo < (-16.2 if c.principal else -4.2): a.append('REGRA cova com %.1f m' % fundo)
    aceitas = criaturas['comum'] + criaturas.get(c.tema, ())
    for tag, p, yaw, s in m['toca'] + m['covil']:
        if tag not in aceitas: a.append('REGRA criatura desconhecida "%s" em %s' % (tag, texto(p)))
        for nome, q, giro, t in m['limpo'] + m['segredo']:
            if dentro(p, q, giro, (-t[0] / 2, t[0] / 2, -t[2] / 2, t[2] / 2), -0.4, t[1]): a.append('REGRA criatura dentro de sala limpa ou secreta %s em %s' % (nome, texto(p)))
    texto_sons = open(os.path.join(ilhado_blender.root, 'Assets/Ilhado/Scripts/Core/Sfx.cs'), encoding='utf8').read()
    sons = set(re.findall(r'\w+', texto_sons.split('enum SfxId', 1)[1].split('}', 1)[0]))
    if len(m['som']) > (30 if c.principal else 3): a.append('LIMITE %d sons, maximo %d' % (len(m['som']), 30 if c.principal else 3))
    for tag, p, yaw, s in m['som']:
        if tag not in sons: a.append('REGRA som desconhecido "%s" em %s' % (tag, texto(p)))
        if not 2 <= s[0] <= 40 or not 0.05 <= s[1] <= 1: a.append('REGRA som %s com raio %.1f e volume %.2f (raio 2 a 40, volume 0.05 a 1)' % (tag, s[0], s[1]))
    if c.principal:
        cores = sorted(q[0] for q in m['porta'])
        if cores != ['amarelo', 'azul', 'vermelho']: a.append('REGRA portas: ' + ', '.join(cores))
        if sorted(q[0] for q in m['segredo']) != ['amarelo', 'azul', 'vermelho']: a.append('REGRA precisa de um segredo de cada cor')
        ids = sorted(q[0] for q in m['documento'])
        if ids != sorted(c.tema + q for q in ('_solto', '_azul', '_amarelo', '_vermelho')): a.append('REGRA documentos: ' + ', '.join(ids))
        if not 12 <= len(m['cartao']) <= 16: a.append('REGRA %d lugares de cartao, sao 12 a 16' % len(m['cartao']))
        if len(m['limpo']) != 3: a.append('REGRA %d salas limpas, sao 3' % len(m['limpo']))
        if len(m['entrada']) < 3: a.append('REGRA %d entradas, no minimo 3' % len(m['entrada']))
        if not any(abs(math.degrees(math.atan2(p.x, p.z))) < 25 for _, p, _, _ in m['entrada']): a.append('REGRA falta entrada na frente (z+)')
        for nome, p, yaw, s in m['segredo']:
            n = sum(q[0].startswith('secreto') and dentro(q[1], p, yaw, (-s[0] / 2, s[0] / 2, -s[2] / 2, s[2] / 2), -0.4, s[1]) for q in m['caixa'])
            if not 2 <= n <= 3: a.append('REGRA segredo %s com %d caixas, sao 2 ou 3' % (nome, n))
        if not 12 <= len(m['area']) <= 40: a.append('REGRA %d areas, sao 12 a 40' % len(m['area']))
    nomes = {q[0].rstrip('*') for q in m['area']}
    for nome in nomes:
        if not any(p.split(';')[1].split('.')[0] == nome for p in c.partes): a.append('REGRA area %s sem nenhuma parte' % nome)
    return a


def andar(nome, c):
    import ZONAS_confere as z
    caminho = 'DEADZONE/' + nome
    terra = z.relevo(caminho)
    linhas = []
    muros = []
    for tag, p, yaw, s in c.marcas['porta']:
        a = math.radians(yaw)
        muros.append(BVHTree.FromPolygons([p + Vector((x * math.cos(a) + q * math.sin(a), y, -x * math.sin(a) + q * math.cos(a))) for x in (-s[0] / 2 - 0.1, s[0] / 2 + 0.1) for y in (0, s[1]) for q in (-0.14, 0.14)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]))
    giros = ((0, (0, 0)),) if 'rapido' in opcoes else ((0, (0, 0)), (27, (1.2, 0.7)))
    for giro, desvio in giros:
        w = z.World(caminho, terra, c.raio, giro, desvio)
        partida = [(math.sin(a / 8 * math.tau) * (c.raio + 2), math.cos(a / 8 * math.tau) * (c.raio + 2)) for a in range(8)]
        if giro == 0 and muros:
            cabe = w.fits
            w.fits = lambda x, y, zz, corpo: all(m.find_nearest(Vector((x, y + 0.9, zz)), corpo[0])[0] is None for m in muros) and cabe(x, y, zz, corpo)
            fechado = list(w.flood(partida, z.slim).values())
            w.fits = cabe
            for tag, p, yaw, s in c.marcas['segredo']:
                n = sum(dentro(Vector(q), p, yaw, (-s[0] / 2 + 0.3, s[0] / 2 - 0.3, -s[2] / 2 + 0.3, s[2] / 2 - 0.3), -0.3, s[1]) for q in fechado)
                if n: linhas.append('SEGREDO ABERTO %s: %d pontos alcancados com a porta fechada' % (tag, n))
            for tag, p, yaw, s in c.marcas['porta']:
                a = math.radians(yaw)
                if w.near(fechado, p + Vector((math.sin(a), 0, math.cos(a))) * 0.9, tall=0.6) > 0.8: linhas.append('INALCANCAVEL frente da porta %s %s' % (tag, texto(p)))
        w.fields = None
        for q in w.reach_report(partida):
            if q.startswith('ANDAVEL'): print('   ', q)
            else: linhas.append(q)
        for tipo in ('cartao', 'documento'):
            for tag, p, yaw, s in c.marcas[tipo]:
                d = min((math.hypot(x - p.x, q - p.z) for x, y, q in w.cells if -0.4 < p.y - y < 1.9), default=99)
                if d > 1.5: linhas.append('INALCANCAVEL %s %s %s: %.1f m' % (tipo, tag, texto(p), d))
                if tipo == 'documento' and s[0] > 0.5: continue
                hit = w.view.ray_cast(p + Vector((0, 0.06, 0)), Vector((0, -1, 0)), 0.5)
                if hit[0] is None or hit[3] > 0.1: linhas.append('NO AR %s %s %s' % (tipo, tag, texto(p)))
        chao = BVHTree.FromPolygons(*z.ground_mesh(terra, c.raio + 14, 2.5, giro, desvio))
        for tag, p, yaw, s in c.marcas['area'] + c.marcas['segredo'] + c.marcas['limpo']:
            a = math.radians(yaw)
            pior = 0.0
            nx, nz = max(2, int(s[0] / 0.8)), max(2, int(s[2] / 0.8))
            for i in range(nx + 1):
                for j in range(nz + 1):
                    u, q = (i / nx - 0.5) * (s[0] - 0.1), (j / nz - 0.5) * (s[2] - 0.1)
                    hit = chao.ray_cast(p + Vector((u * math.cos(a) + q * math.sin(a), s[1] - 0.05, -u * math.sin(a) + q * math.cos(a))), Vector((0, -1, 0)), s[1] - 0.06)
                    if hit[0] is not None: pior = max(pior, hit[0].y - p.y)
            if pior > 0.0: linhas.append('TERRA DENTRO de %s %s: %.2f m acima do piso' % (tag, texto(p), pior))
        if giro == 0:
            from ZM_confere_uso import confere_uso
            linhas += confere_uso(w, c)
            linhas += [q for q in w.backs(500 if 'rapido' in opcoes else 1400, 90) if not q.startswith('COSTAS')]
            linhas += descobertas(w, c) + buracos(w, c) + rocha_aberta(w)
            linhas += [q for q in w.floating() if not q.startswith('SOLTAS')]
    return list(dict.fromkeys(linhas))


def rocha_aberta(w):
    rng = random.Random(23)
    saida = []
    for parte in [p for p in w.parts if p.fields[0] == 'rocha' and p.tris]:
        lo, hi = [Vector(f(q[i] for q in parte.points) for i in range(3)) for f in (min, max)]
        pele = BVHTree.FromPolygons([Vector(q) for q in parte.points], [tuple(t) for t in parte.tris])
        celas = [q for q in w.cells if all(lo[i] - 0.3 < q[i] < hi[i] + 0.3 for i in range(3)) and pele.find_nearest(Vector(q) + Vector((0, 1.2, 0)), 2.6)[0] is not None]
        grupos, terra = defaultdict(lambda: [0, Vector()]), defaultdict(list)
        for x, y, z in celas:
            alto = max(w.ground(x + math.cos(a * math.tau / 8) * 2.5, z + math.sin(a * math.tau / 8) * 2.5) for a in range(8)) if y < -1 else -99
            if alto > y: terra[round(x / 3), round(z / 3)].append(Vector((x, alto, z)))
        for x, y, z in rng.sample(celas, min(260, len(celas))):
            olho = Vector((x, y + rng.choice((0.8, 1.6, 1.75)), z))
            for _ in range(260):
                d = Vector((rng.gauss(0, 1), rng.gauss(0, 0.7), rng.gauss(0, 1))).normalized()
                hit = w.view.ray_cast(olho, d, 70)
                if hit[0] is not None and (w.normals[hit[2]].dot(d) <= 0 or any(w.normals[n[2]].dot(d) < 0 for n in w.view.find_nearest_range(hit[0], 0.012))): continue
                if hit[0] is None and olho.y > -1: continue
                p = hit[0] if hit[0] is not None else olho + d * 3
                g = grupos[round(p.x / 2), round(p.y / 2), round(p.z / 2)]
                g[0] += 1
                g[1] += p
        saida += ['ROCHA ABERTA %s: da para ver atraves em %s, %d raios' % (parte.name, texto(g[1] / g[0]), g[0]) for g in grupos.values() if g[0] >= 4]
        saida += ['TERRENO PERTO DEMAIS de %s: perto de %s, falta cova em volta' % (parte.name, texto(g[0])) for g in terra.values()]
    return saida


def descobertas(w, c):
    grupos = defaultdict(lambda: [0, Vector()])
    n = int(c.raio / 0.8)
    for i in range(-n, n + 1):
        for j in range(-n, n + 1):
            hit = w.view.ray_cast(Vector((i * 0.8 + 0.03, 60, j * 0.8 + 0.03)), Vector((0, -1, 0)), 90)
            if hit[0] is None or hit[0].y > -0.5 or w.owners[hit[2]][0] != 'chao': continue
            g = grupos[round(hit[0].x / 8), round(hit[0].z / 8)]
            g[0] += 1
            g[1] += hit[0]
    return ['COVA DESCOBERTA %s: %.0f m2 de buraco na terra sem tampa' % (texto(g[1] / g[0]), g[0] * 0.64) for g in grupos.values() if g[0] >= 2]


def buracos(w, c):
    rng = random.Random(11)
    baixo = [q for q in w.cells if q[1] < -1.5]
    grupos = defaultdict(lambda: [0, Vector()])
    abertas = [q for q in c.marcas['area'] if q[0].endswith('*')]
    for x, y, z in rng.sample(baixo, min(900, len(baixo))):
        olho = Vector((x, y + 1.6, z))
        if any(dentro(olho, p, yaw, (-s[0] / 2, s[0] / 2, -s[2] / 2, s[2] / 2), -0.4, s[1] + 40) for _, p, yaw, s in abertas): continue
        for _ in range(70):
            d = Vector((rng.gauss(0, 1), rng.gauss(0, 0.8), rng.gauss(0, 1))).normalized()
            hit = w.view.ray_cast(olho, d, 90)
            if hit[0] is None: onde = olho + d * (max(0.0, -0.3 - olho.y) / d.y if d.y > 0.02 else 6)
            elif w.owners[hit[2]][0] == 'chao' and hit[0].y < -0.6: onde = hit[0]
            else: continue
            if hit[0] is None and any(dentro(onde, p, yaw, (-s[0] / 2, s[0] / 2, -s[2] / 2, s[2] / 2), -0.4, s[1] + 40) for _, p, yaw, s in abertas): continue
            g = grupos[round(onde.x / 3), round(onde.y / 3), round(onde.z / 3), hit[0] is None]
            g[0] += 1
            g[1] += onde
    return ['BURACO %s: %s (x%d)' % (texto(g[1] / g[0]), 'ceu visto do subterraneo' if k[3] else 'terra crua aparecendo no subterraneo', g[0]) for k, g in sorted(grupos.items(), key=lambda q: -q[1][0]) if g[0] >= 2][:30]


def confere(nome):
    c = Cena(nome)
    print('== %s: %d triangulos, %d partes, %d solidos, %d pecas, %d luzes' % (nome, len(c.tris), len(c.partes), c.solidos, len({t.peca for t in c.tris if t.peca}), len(c.marcas['luz'])))
    achados = []
    for titulo, passo in (('regras', lambda: regras(c)), ('z-fighting', lambda: brigas(c)), ('cortes', lambda: cortes(c)), ('espacos livres', lambda: livre(c)), ('andar', lambda: [] if 'semandar' in opcoes else andar(nome, c))):
        antes = time.time()
        linhas = passo()
        print('  -- %s: %d achados, %.0f s' % (titulo, sum(not q.startswith('AVISO') for q in linhas), time.time() - antes))
        for q in linhas[:45] if 'todos' not in opcoes else linhas: print('    ' + q)
        if len(linhas) > 45 and 'todos' not in opcoes: print('    ... mais %d' % (len(linhas) - 45))
        achados += [q for q in linhas if not q.startswith('AVISO')]
        sys.stdout.flush()
    totais.append((nome, len(achados)))


def gancho(nome, objects=None):
    exportar(nome, objects)
    curto = nome.split('/')[-1]
    if nome.startswith('DEADZONE/') and (curto in mapas or '_d_' in curto): confere(curto)


if __name__ == '__main__':
    pedidos = sys.argv[sys.argv.index('--') + 1:]
    opcoes |= {q for q in pedidos if q in ('rapido', 'semandar', 'todos')}
    pedidos = [q for q in pedidos if q not in opcoes]
    script, resto = pedidos[0], pedidos[1:]
    if not script.endswith('.py'): script += '.py'
    ilhado_blender.export = gancho
    sys.argv = [script, '--'] + resto
    runpy.run_path(os.path.join(pasta, os.path.basename(script)), run_name='__main__')
    for nome, n in totais: print('RESULTADO %s: %s' % (nome, 'OK, zero achados' if n == 0 else '%d achados' % n))
