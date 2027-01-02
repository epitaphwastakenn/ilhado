from DEADZONE_base import *
import inspect
from mathutils.bvhtree import BVHTree
from mathutils.geometry import intersect_point_line

alvo = dict(k=None, g=None, v=None, c=None)
moldes, pecas = {}, []
Kit.pecas = pecas


def usar(k, brilho=None, vidro=None, cristal=None):
    alvo.update(k=k, g=brilho, v=vidro, c=cristal)


def rotacao(a, b):
    d = Vector(b) - Vector(a)
    return math.degrees(math.atan2(d.x, d.z)) - 90


class Camada(Kit):
    def __init__(self, dono, nome):
        super().__init__(nome)
        self.dono = dono
        self.stack = dono.pilha
        self.liso = self.bm.faces.layers.int.new('liso')

    def solid(self, matrix, points): self.dono.solidos.append([matrix @ Vector(q) for q in points])


class Peca:
    def __init__(self):
        self.pilha = [Matrix()]
        self.solidos, self.pontos, self.luzes, self.marcas, self.soltos = [], {}, [], [], False
        self.k, self.g, self.v, self.c = (Camada(self, n) for n in 'kgvc')

    @property
    def m(self): return self.pilha[-1]

    def frame(self, x=0, y=0, z=0, yaw=0, pitch=0, roll=0, scale=1.0): return self.k.frame(x, y, z, yaw, pitch, roll, scale)

    def camada(self, em): return em if isinstance(em, Kit) else getattr(self, em)

    def marca(self, faces, em):
        for f in faces:
            f[em.liso] = 1
            f.smooth = True
        return faces

    def bloco(self, x0, y0, z0, x1, y1, z1, cor, ch=0.0, em='k', topo=None, base=None):
        if ch <= 0.0055: ch = 0.0
        self.camada(em).box(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (abs(x1 - x0), abs(y1 - y0), abs(z1 - z0)), cor, bevel=ch, top=topo, bottom=base)

    def caixa(self, c, s, cor, ch=0.0, rot=(0, 0, 0), em='k', topo=None):
        if ch <= 0.0055: ch = 0.0
        self.camada(em).box(c, s, cor, rot, ch, top=topo)

    def barra(self, a, b, w, h, cor, ch=0.0, em='k', giro=0.0):
        a, b = Vector(a), Vector(b)
        d = b - a
        yaw = math.degrees(math.atan2(d.x, d.z))
        pitch = -math.degrees(math.atan2(d.y, math.hypot(d.x, d.z)))
        c = (a + b) / 2
        self.camada(em).box((c.x, c.y, c.z), (w, h, d.length), cor, (yaw, pitch, giro), ch)

    def aneis(self, linhas, cor, tampas=(True, True), liso=False, em='k', fechado=True, avesso=False):
        em = self.camada(em)
        faces = em.rings(linhas, cor, tampas, False, avesso, fechado)
        if liso: self.marca(faces[:len(faces) - sum(1 for t in tampas if t)], em)
        return faces

    def cano(self, pts, r, cor, lados=6, curva=0.0, tampas=(True, True), em='k', liso=True, fechado=False, achata=1.0):
        pts = [Vector(q) for q in pts]
        if curva > 0 and len(pts) > 2:
            novo = [pts[0]]
            for a, b, c in zip(pts, pts[1:], pts[2:]):
                u, w = a - b, c - b
                e = min(curva, u.length * 0.49, w.length * 0.49)
                p0, p1 = b + u.normalized() * e, b + w.normalized() * e
                if u.normalized().dot(w.normalized()) < -0.985: novo.append(b)
                else:
                    novo += [p0, b + ((p0 - b) + (p1 - b)) * 0.293, p1]
            pts = novo + [pts[-1]]
        n = len(pts)
        raios = list(r) if hasattr(r, '__len__') else [r] * n
        if len(raios) != n: raios = [raios[min(len(raios) - 1, round(i * (len(raios) - 1) / max(1, n - 1)))] for i in range(n)]
        linhas, ref, antes = [], None, None
        for i, q in enumerate(pts):
            u = (q - pts[i - 1]).normalized() if i > 0 or fechado else None
            w = (pts[(i + 1) % n] - q).normalized() if i < n - 1 or fechado else None
            eixo = ((u or w) + (w or u)).normalized()
            reta = u or w
            if ref is None: ref = reta.cross(Vector((0, 1, 0)) if abs(reta.y) < 0.9 else Vector((1, 0, 0))).normalized()
            else: ref = antes.rotation_difference(reta) @ ref
            ref = (ref - reta * ref.dot(reta)).normalized()
            outro = reta.cross(ref)
            anel = []
            for s in range(lados):
                t = math.tau * (s + 0.5) / lados
                o = (ref * math.cos(t) + outro * math.sin(t) * achata) * raios[i]
                d = reta.dot(eixo)
                o -= reta * (o.dot(eixo) / max(0.25, d))
                anel.append(q + o)
            linhas.append(anel)
            antes = reta
            if u and w:
                ref = u.rotation_difference(w) @ ref
                antes = w
        if not fechado: return self.aneis(linhas, cor, tampas, liso, em)
        em = self.camada(em)
        linhas.append(linhas[0])
        faces = self.aneis(linhas, cor, (False, False), liso, em)
        bmesh.ops.remove_doubles(em.bm, verts=list(dict.fromkeys(v for f in faces for v in f.verts)), dist=1e-5)
        em.closed(faces)
        return faces

    def laco(self, linhas, cor, liso=False, em='k'):
        em = self.camada(em)
        faces = self.aneis(list(linhas) + [linhas[0]], cor, (False, False), liso, em)
        bmesh.ops.remove_doubles(em.bm, verts=list(dict.fromkeys(v for f in faces for v in f.verts)), dist=1e-5)
        em.closed(faces)
        return faces

    def torno(self, perfil, cor, lados=12, c=(0, 0, 0), eixo='y', tampas=(True, True), em='k', liso=True, volta=1.0, inicio=0.0):
        c = Vector(c)
        monta = {'y': lambda a, h, r: Vector((math.cos(a) * r, h, math.sin(a) * r)), 'z': lambda a, h, r: Vector((math.cos(a) * r, math.sin(a) * r, h)), 'x': lambda a, h, r: Vector((h, math.cos(a) * r, math.sin(a) * r))}[eixo]
        linhas = [[c + monta(math.tau * (inicio + volta * (s + 0.5) / lados), h, max(r, 0.0004)) for s in range(lados)] for r, h in perfil]
        return self.aneis(linhas, cor, tampas, liso, em)

    def prisma(self, pol, eixo, a, b, cor, em='k', liso=False, encolhe=0.0):
        monta = {'x': lambda u, v, t: (t, v, u), 'y': lambda u, v, t: (u, t, v), 'z': lambda u, v, t: (u, v, t)}[eixo]
        if encolhe > 0:
            cu, cv = sum(q[0] for q in pol) / len(pol), sum(q[1] for q in pol) / len(pol)
            raio = max(math.hypot(q[0] - cu, q[1] - cv) for q in pol)
            f = 1 - encolhe / raio
            menor = [(cu + (u - cu) * f, cv + (v - cv) * f) for u, v in pol]
            s = 1 if b > a else -1
            linhas = [[monta(u, v, a) for u, v in menor], [monta(u, v, a + s * encolhe) for u, v in pol], [monta(u, v, b - s * encolhe) for u, v in pol], [monta(u, v, b) for u, v in menor]]
        else: linhas = [[monta(u, v, t) for u, v in pol] for t in (a, b)]
        return self.aneis(linhas, cor, (True, True), liso, em)

    def folha(self, linhas, cor, esp=0.012, liso=True, em='k', avesso=None):
        em = self.camada(em)
        g = [[Vector(q) for q in linha] for linha in linhas]
        nl, nc = len(g), len(g[0])
        cima, baixo = [], []
        for i in range(nl):
            a, b = [], []
            for j in range(nc):
                u = g[min(i + 1, nl - 1)][j] - g[max(i - 1, 0)][j]
                w = g[i][min(j + 1, nc - 1)] - g[i][max(j - 1, 0)]
                n = u.cross(w)
                n = n.normalized() if n.length > 1e-9 else Vector((0, 1, 0))
                a.append(em.vert(g[i][j]))
                b.append(em.vert(g[i][j] - n * esp))
            cima.append(a)
            baixo.append(b)
        faces, dobra = [], []
        for i in range(nl - 1):
            for j in range(nc - 1):
                for quad, c in (((cima[i][j], cima[i + 1][j], cima[i + 1][j + 1], cima[i][j + 1]), cor), ((baixo[i][j], baixo[i][j + 1], baixo[i + 1][j + 1], baixo[i + 1][j]), avesso or cor)):
                    f = em.bm.faces.new(quad)
                    f.material_index = em.slot(c)
                    dobra.append(f)
        volta = [(0, j) for j in range(nc)] + [(i, nc - 1) for i in range(1, nl)] + [(nl - 1, j) for j in range(nc - 2, -1, -1)] + [(i, 0) for i in range(nl - 2, 0, -1)]
        for (i, j), (ii, jj) in zip(volta, volta[1:] + volta[:1]):
            f = em.bm.faces.new((cima[i][j], cima[ii][jj], baixo[ii][jj], baixo[i][j]))
            f.material_index = em.slot(cor)
            faces.append(f)
        em.closed(faces + dobra)
        if liso: self.marca(dobra, em)
        return faces + dobra

    def bola(self, c, r, cor, detalhe=0, em='k', liso=True, treme=0.0, seed=1, chao=None):
        em = self.camada(em)
        antes = set(em.bm.faces)
        em.blob(c, r, cor, detalhe, treme, seed, False, False, 0, chao)
        novas = [f for f in em.bm.faces if f not in antes]
        if liso: self.marca(novas, em)
        return novas

    def face(self, pts, cor, em='k'): return self.camada(em).face(pts, cor)

    def disco(self, c, r, cor, lados=10, em='k', giro=0.0, achata=1.0):
        self.camada(em).face([(c[0] + math.cos(math.tau * (s + giro) / lados) * r, c[1] + math.sin(math.tau * (s + giro) / lados) * r * achata, c[2]) for s in range(lados)], cor)

    def disco_chao(self, c, r, cor, lados=10, em='k'):
        self.camada(em).face([(c[0] + math.cos(math.tau * s / lados) * r, c[1], c[2] - math.sin(math.tau * s / lados) * r) for s in range(lados)], cor)

    def anel(self, c, r0, r1, cor, lados=12, em='k'):
        em = self.camada(em)
        a = [em.vert((c[0] + math.cos(math.tau * s / lados) * r1, c[1] + math.sin(math.tau * s / lados) * r1, c[2])) for s in range(lados)]
        b = [em.vert((c[0] + math.cos(math.tau * s / lados) * r0, c[1] + math.sin(math.tau * s / lados) * r0, c[2])) for s in range(lados)]
        for s in range(lados):
            f = em.bm.faces.new((a[s], a[(s + 1) % lados], b[(s + 1) % lados], b[s]))
            f.material_index = em.slot(cor)

    def trevo(self, c, r, cor, em='k'):
        x, y, z = c
        for i in range(3):
            meio = math.radians(i * 120 - 90)
            fora = [(x + math.cos(meio + math.radians(t)) * r, y + math.sin(meio + math.radians(t)) * r, z) for t in (-30, -10, 10, 30)]
            dentro = [(x + math.cos(meio + math.radians(t)) * r * 0.32, y + math.sin(meio + math.radians(t)) * r * 0.32, z) for t in (30, -30)]
            self.face(fora + dentro, cor, em)
        self.disco((x, y, z), r * 0.2, cor, 8, em)

    def texto(self, txt, c, h, cor, em='k', largura=None, alinha='centro', grosso=0.012):
        verts, faces, w, alto = letras(txt, grosso)
        s = h / 0.70
        if largura and w * s > largura: s = largura / w
        x0 = c[0] + {'centro': w * s / 2, 'esquerda': 0.0, 'direita': w * s}[alinha]
        em = self.camada(em)
        novos, rotulo, camada = [em.vert((x0 - u * s, c[1] + (v - 0.35) * s, c[2])) for u, v in verts], rotula(txt), getattr(em, 'liso', None)
        for f in faces:
            try: g = em.bm.faces.new([novos[i] for i in f][::-1])
            except ValueError: continue
            g.material_index = em.slot(cor)
            if camada: g[camada] = rotulo
        return w * s

    def solido(self, x0, y0, z0, x1, y1, z1): self.k.solid(self.m, [(x, y, z) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)])

    def casco(self, pts): self.k.solid(self.m, pts)

    def ponto(self, nome, x, y, z): self.pontos[nome] = self.m @ Vector((x, y, z))

    def almofada(self, c, w, h, d, cor, giro=(0, 0, 0), em='k', nx=3, nz=3):
        em = self.camada(em)
        with em.frame(c[0], c[1], c[2], *giro):
            alto = lambda u, v: h / 2 * max(0.0, 1 - abs(u) ** 3) ** 0.5 * max(0.0, 1 - abs(v) ** 3) ** 0.5
            aperta = lambda u, v: 1 - 0.1 * (1 - abs(v)) * abs(u) ** 4
            grade = [(-1 + 2 * i / nx, -1 + 2 * j / nz) for i in range(nx + 1) for j in range(nz + 1)]
            faces = []
            cima = {(u, v): em.vert((u * w / 2 * aperta(u, v), alto(u, v), v * d / 2 * aperta(v, u))) for u, v in grade}
            baixo = {(u, v): cima[u, v] if max(abs(u), abs(v)) > 0.999 else em.vert((u * w / 2, -alto(u, v), v * d / 2)) for u, v in grade}
            for i in range(nx):
                for j in range(nz):
                    q = [grade[a * (nz + 1) + b] for a, b in ((i, j), (i, j + 1), (i + 1, j + 1), (i + 1, j))]
                    for lado, ordem in ((cima, q), (baixo, q[::-1])):
                        f = em.bm.faces.new([lado[n] for n in ordem])
                        f.material_index = em.slot(cor)
                        faces.append(f)
            self.marca(faces, em)

    def tomba(self, yaw=0, pitch=0, roll=0, sobe=True):
        giro = turn(yaw, pitch, roll)
        verts = [v for tag in 'kgvc' for v in getattr(self, tag).bm.verts]
        baixo = min((giro @ v.co).y for v in verts) if sobe else 0.0
        m = Matrix.Translation((0, -baixo, 0)) @ giro
        for v in verts: v.co = m @ v.co
        self.solidos = [[m @ q for q in s] for s in self.solidos]
        self.pontos = {n: m @ q for n, q in self.pontos.items()}
        self.luzes = [(m @ l[0], *l[1:]) for l in self.luzes]

    def luz(self, x, y, z, cor, alcance, forca, pisca=0.0, vel=1.5): self.luzes.append((self.m @ Vector((x, y, z)), cor, alcance, forca, pisca, vel))


tipos, finura, textos = {}, [2], ['']


def rotula(txt):
    textos.append(txt)
    return 2 * (len(textos) - 1)


def letras(txt, grosso):
    chave = (txt, grosso, finura[0])
    if chave in tipos: return tipos[chave]
    curva = bpy.data.curves.new('letra', 'FONT')
    curva.body, curva.resolution_u, curva.size, curva.offset, curva.space_character = txt, finura[0], 1.0, grosso, 1.08
    obj = bpy.data.objects.new('letra', curva)
    bpy.context.scene.collection.objects.link(obj)
    bpy.context.view_layer.update()
    mesh = obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.002)
    bmesh.ops.dissolve_limit(bm, angle_limit=math.radians(3), verts=bm.verts, edges=bm.edges)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    bm.verts.index_update()
    verts = [(v.co.x, v.co.y) for v in bm.verts]
    faces = []
    for f in bm.faces:
        f.normal_update()
        ids = [v.index for v in f.verts]
        faces.append(ids if f.normal.z > 0 else ids[::-1])
    bm.free()
    bpy.data.objects.remove(obj, do_unlink=True)
    bpy.data.curves.remove(curva)
    x0, x1 = min(v[0] for v in verts), max(v[0] for v in verts)
    tipos[chave] = ([(x - x0, y) for x, y in verts], faces, x1 - x0, max(v[1] for v in verts))
    return tipos[chave]


class Molde:
    def __init__(self, nome, p):
        self.nome, self.solidos, self.pontos, self.luzes, self.marcas, self.camadas, self.soltos = nome, p.solidos, p.pontos, p.luzes, p.marcas, {}, p.soltos
        todos = []
        for tag in 'kgvc':
            em = getattr(p, tag)
            if len(em.bm.faces):
                for v in [v for v in em.bm.verts if not v.link_faces]: em.bm.verts.remove(v)
                em.bm.verts.index_update()
                verts = [v.co.copy() for v in em.bm.verts]
                faces = [([v.index for v in f.verts], em.slots[f.material_index], f[em.liso]) for f in em.bm.faces]
                self.camadas[tag] = (verts, faces)
                todos += verts
            em.bm.free()
        self.lo = Vector([min(v[i] for v in todos) for i in range(3)]) if todos else Vector()
        self.hi = Vector([max(v[i] for v in todos) for i in range(3)]) if todos else Vector()

    @property
    def triangulos(self): return sum(len(f[0]) - 2 for _, faces in self.camadas.values() for f in faces)


class Pegada:
    def __init__(self, molde, m):
        self.nome, self.m, self.lo, self.hi, self.molde = molde.nome, m, molde.lo.copy(), molde.hi.copy(), molde
        self.w, self.h, self.d = self.hi - self.lo
        self.centro = tuple(m @ ((self.lo + self.hi) / 2))
        self.cantos = [tuple(m @ Vector((x, self.lo.y, z))) for x, z in ((self.lo.x, self.lo.z), (self.hi.x, self.lo.z), (self.hi.x, self.hi.z), (self.lo.x, self.hi.z))]
        self.pontos = {n: tuple(m @ q) for n, q in molde.pontos.items()}

    def ponto(self, nome): return self.pontos[nome]

    def __repr__(self): return '%s %.2f x %.2f x %.2f' % (self.nome, self.w, self.h, self.d)


def assenta(molde, x, y, z, yaw=0, pitch=0, roll=0):
    k = alvo['k']
    local = at(x, y, z, yaw, pitch, roll)
    m = k.m @ local
    pegada = Pegada(molde, m)
    pecas.append(pegada)
    numero = len(pecas)
    for tag, (verts, faces) in molde.camadas.items():
        kit = alvo[tag] or k
        bm = kit.bm
        liso = bm.faces.layers.int.get('liso') or bm.faces.layers.int.new('liso')
        dono = bm.faces.layers.int.get('peca') or bm.faces.layers.int.new('peca')
        novos = [bm.verts.new(m @ v) for v in verts]
        for ids, cor, l in faces:
            f = bm.faces.new([novos[i] for i in ids])
            f.material_index = kit.slot(cor)
            f[liso], f[dono], f.smooth = l, numero, bool(l & 1)
    for pts in molde.solidos: k.solid(m, pts)
    for q, cor, alcance, forca, pisca, vel in molde.luzes:
        q = m @ q
        spot('luz', q.x, q.y, q.z, pisca * 100, (alcance, forca, vel), cor)
    for tipo, q, giro, tam, tag in molde.marcas:
        q = m @ q
        d = (m.to_3x3() @ Vector((0, 0, 1)))
        spot(tipo, q.x, q.y, q.z, math.degrees(math.atan2(d.x, d.z)) + giro, tam, tag)
    return pegada


def encosta(coloca, x, y, z, yaw=0, seed=0, folga=0.012, **variacao):
    molde = molda(coloca.__name__, coloca.desenha, seed, variacao)
    a, e = math.radians(yaw), folga - molde.lo.z
    return coloca(x + math.sin(a) * e, y, z + math.cos(a) * e, yaw, seed, **variacao)


def fixo(v):
    if isinstance(v, (list, tuple, Vector)): return tuple(fixo(q) for q in v)
    return v


catalogo = {}


def molda(nome, desenha, seed, variacao):
    chave = (nome, seed, tuple(sorted((n, fixo(v)) for n, v in variacao.items())))
    if chave not in moldes:
        p = Peca()
        desenha(p, random.Random(seed * 7919 + sum(ord(c) * (i + 3) for i, c in enumerate(nome))), **variacao)
        moldes[chave] = Molde(nome, p)
    return moldes[chave]


def peca(desenha):
    nome = desenha.__name__
    aceita = set(inspect.signature(desenha).parameters)

    def coloca(x, y, z, yaw=0, seed=0, **variacao):
        errado = set(variacao) - aceita
        if errado: raise TypeError('%s nao conhece %s; aceita %s' % (nome, sorted(errado), sorted(aceita - {'p', 'rng'})))
        return assenta(molda(nome, desenha, seed, variacao), x, y, z, yaw)
    coloca.__name__ = nome
    coloca.desenha = desenha
    catalogo[nome] = coloca
    return coloca


def trecho(desenha):
    nome = desenha.__name__
    aceita = set(inspect.signature(desenha).parameters)

    def coloca(pontos, seed=0, **variacao):
        errado = set(variacao) - aceita
        if errado: raise TypeError('%s nao conhece %s; aceita %s' % (nome, sorted(errado), sorted(aceita - {'p', 'rng'})))
        o = Vector(pontos[0])
        rel = tuple(tuple(round(c, 4) for c in Vector(q) - o) for q in pontos)
        for q in ('piso', 'teto', 'furo'):
            if variacao.get(q) is not None: variacao[q] = round(variacao[q] - o.y, 4)
        return assenta(molda(nome, desenha, seed, dict(variacao, pontos=rel)), o.x, o.y, o.z)
    coloca.__name__ = nome
    coloca.desenha = desenha
    catalogo[nome] = coloca
    return coloca


def ilhas(molde):
    saida = []
    for tag, (verts, faces) in molde.camadas.items():
        pai = list(range(len(verts)))

        def raiz(i):
            while pai[i] != i:
                pai[i] = pai[pai[i]]
                i = pai[i]
            return i
        for ids, _, _ in faces:
            for i in ids[1:]: pai[raiz(i)] = raiz(ids[0])
        grupos = {}
        for f in faces: grupos.setdefault(raiz(f[0][0]), []).append(f)
        for fs in grupos.values(): saida.append((tag, verts, fs))
    return saida


def confere(molde, chao=True, folga=0.004):
    achados = []
    lista = ilhas(molde)
    dados = []
    for n, (tag, verts, faces) in enumerate(lista):
        arestas, volume = {}, 0.0
        planos = []
        for ids, cor, _ in faces:
            for a, b in zip(ids, ids[1:] + ids[:1]): arestas[a, b] = arestas.get((a, b), 0) + 1
            o = verts[ids[0]]
            normal = Vector()
            for a, b in zip(ids[1:], ids[2:]):
                normal += (verts[a] - o).cross(verts[b] - o)
                volume += o.dot(verts[a].cross(verts[b]))
            if normal.length < 1e-10: continue
            planos.append((normal.normalized(), normal.length / 2, ids, cor))
        aberta = [e for e in arestas if (e[1], e[0]) not in arestas]
        dobrada = [e for e, q in arestas.items() if q > 1]
        plana = len(faces) == 1 or all(abs(q[0].dot(planos[0][0])) > 0.9999 for q in planos)
        if dobrada: achados.append('normal trocada na ilha %d %s' % (n, faces[0][1]))
        if aberta and not plana and len(aberta) > 8: achados.append('ilha aberta %d %s arestas %d perto de %s' % (n, faces[0][1], len(aberta), tuple(round(c, 2) for c in verts[aberta[0][0]])))
        if not aberta and volume < 0: achados.append('ilha virada %d %s perto de %s' % (n, faces[0][1], tuple(round(c, 2) for c in verts[faces[0][0][0]])))
        usados = sorted({i for f in faces for i in f[0]})
        pts = [verts[i] for i in usados]
        lo = Vector([min(q[i] for q in pts) for i in range(3)])
        hi = Vector([max(q[i] for q in pts) for i in range(3)])
        dados.append(dict(n=n, planos=planos, verts=verts, faces=faces, lo=lo, hi=hi, plana=plana, arvore=None, tag=tag, pts=pts, aberta=bool(aberta)))
    if chao:
        baixo = min(d['lo'].y for d in dados)
        if baixo < -0.003: achados.append('atravessa o chao %.3f' % baixo)

    def arvore(d):
        if d['arvore'] is None: d['arvore'] = BVHTree.FromPolygons(d['verts'], [f[0] for f in d['faces']])
        return d['arvore']

    def perto(a, b):
        e = 0.0078
        if any(a['lo'][i] > b['hi'][i] + e or b['lo'][i] > a['hi'][i] + e for i in range(3)): return False
        if arvore(a).overlap(arvore(b)): return True
        for u, w in ((a, b), (b, a)):
            passo = max(1, len(u['pts']) // 60)
            for q in u['pts'][::passo]:
                if arvore(w).find_nearest(q, e)[0] is not None: return True
                if not w['aberta'] and not w['plana'] and all(w['lo'][i] < q[i] < w['hi'][i] for i in range(3)):
                    hit = arvore(w).ray_cast(q, Vector((0.0123, 1, 0.0077)).normalized())
                    if hit[0] is not None and hit[1].dot(Vector((0.0123, 1, 0.0077))) > 0: return True
        return False
    pai = list(range(len(dados)))

    def raiz(i):
        while pai[i] != i: i = pai[i]
        return i
    for i in range(len(dados)):
        for j in range(i + 1, len(dados)):
            if raiz(i) != raiz(j) and perto(dados[i], dados[j]): pai[raiz(i)] = raiz(j)
    grupos = {}
    for d in dados: grupos.setdefault(raiz(d['n']), []).append(d)
    if len(grupos) > 1 and not molde.soltos:
        maior = max(grupos.values(), key=lambda g: sum(len(d['faces']) for d in g))
        for g in grupos.values():
            if g is maior: continue
            if chao and min(d['lo'].y for d in g) < 0.012: continue
            d = g[0]
            achados.append('solto: %s em %s' % (d['faces'][0][1], tuple(round(c, 2) for c in (d['lo'] + d['hi']) / 2)))
    por = {}
    for d in dados:
        for normal, area, ids, cor in d['planos']:
            if area < 0.00004: continue
            o = d['verts'][ids[0]]
            por.setdefault(tuple(round(c, 1) for c in normal), []).append((normal, normal.dot(o), ids, d, area, cor))
    vistos = set()
    for chave, fs in por.items():
        fs.sort(key=lambda f: f[1])
        for i, a in enumerate(fs):
            for b in fs[i + 1:]:
                if b[1] - a[1] > folga: break
                if a[3] is b[3] or a[5] == b[5] or a[0].dot(b[0]) < 0.9995: continue
                area = cobre(a, b)
                if area > (0.00004 if b[1] - a[1] < 0.0018 else 0.0025):
                    par = (a[5], b[5], round(a[1], 2))
                    if par in vistos: continue
                    vistos.add(par)
                    q = sum((a[3]['verts'][n] for n in a[2]), Vector()) / len(a[2])
                    achados.append('briga de faces %s/%s a %.1f mm em %s' % (a[5], b[5], (b[1] - a[1]) * 1000, tuple(round(c, 2) for c in q)))
    return achados


def cobre(a, b):
    n = a[0]
    u = n.cross(Vector((0, 1, 0)) if abs(n.y) < 0.9 else Vector((1, 0, 0))).normalized()
    w = n.cross(u)
    pa = [(a[3]['verts'][i].dot(u), a[3]['verts'][i].dot(w)) for i in a[2]]
    pb = [(b[3]['verts'][i].dot(u), b[3]['verts'][i].dot(w)) for i in b[2]]
    if max(q[0] for q in pa) <= min(q[0] for q in pb) or max(q[0] for q in pb) <= min(q[0] for q in pa) or max(q[1] for q in pa) <= min(q[1] for q in pb) or max(q[1] for q in pb) <= min(q[1] for q in pa): return 0.0
    area = lambda pol: sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pol, pol[1:] + pol[:1])) / 2
    if area(pb) < 0: pb = pb[::-1]
    if area(pa) < 0: pa = pa[::-1]
    for (x0, y0), (x1, y1) in zip(pb, pb[1:] + pb[:1]):
        lado = lambda q: (x1 - x0) * (q[1] - y0) - (y1 - y0) * (q[0] - x0)
        novo = []
        for p, q in zip(pa, pa[1:] + pa[:1]):
            dp, dq = lado(p), lado(q)
            if dp >= 0: novo.append(p)
            if dp * dq < 0:
                t = dp / (dp - dq)
                novo.append((p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t))
        pa = novo
        if len(pa) < 3: return 0.0
    return abs(area(pa))
