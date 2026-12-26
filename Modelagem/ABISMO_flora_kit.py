import json, math, os, random, struct, sys, zlib
import numpy as np
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from ilhado_blender import palette, root

pasta = 'ABISMOFLORA'
lumes = ['LumeCyan', 'FungusGlow', 'LumeBlue', 'LumeViolet', 'GeodePink', 'LumeTeal', 'LumeWhite', 'TorchGlow', 'GeodePurple', 'VeilBlue', 'LumeBlueDeep', 'NadirRed']
ouro = math.pi * (3 - math.sqrt(5))


def rgb(cor):
    if isinstance(cor, str):
        if cor not in palette: raise ValueError('cor inexistente na paleta: ' + cor)
        return tuple(c / 255 for c in palette[cor])
    return tuple(cor)


def mistura(a, b, t):
    a, b, t = rgb(a), rgb(b), max(0.0, min(1.0, t))
    return tuple(x + (y - x) * t for x, y in zip(a, b))


def tom(cor, f): return tuple(max(0.0, min(1.0, c * f)) for c in rgb(cor))


def sobe(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def sorte(*n):
    h = 2166136261
    for k in n:
        h = ((h ^ (int(k * 1000) & 0xffffffff)) * 16777619) & 0xffffffff
        h ^= h >> 13
    h = (h * 2654435769) & 0xffffffff
    return ((h ^ (h >> 15)) & 0xffffff) / 16777216


def onda(x, seed=0):
    i = math.floor(x)
    f = x - i
    f = f * f * (3 - 2 * f)
    return (sorte(i, seed) * (1 - f) + sorte(i + 1, seed) * f) * 2 - 1


def ruido(x, y, z=0.0, seed=0):
    ix, iy, iz = math.floor(x), math.floor(y), math.floor(z)
    fx, fy, fz = x - ix, y - iy, z - iz
    fx, fy, fz = (f * f * (3 - 2 * f) for f in (fx, fy, fz))
    total = 0.0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1): total += sorte(ix + a, iy + b, iz + c, seed) * (fx if a else 1 - fx) * (fy if b else 1 - fy) * (fz if c else 1 - fz)
    return total * 2 - 1


def mancha(c, seed=0): return 0.5 + 0.5 * ruido(c[0] * 0.6, c[1] * 0.6, c[2] * 0.6, seed + 17)


def v3(*q): return np.array(q if len(q) == 3 else q[0], float)


def uni(v):
    v = np.asarray(v, float)
    n = np.linalg.norm(v)
    return v / n if n > 1e-12 else v3(0, 1, 0)


def gira(v, eixo, graus):
    v, k, a = np.asarray(v, float), uni(eixo), math.radians(graus)
    return v * math.cos(a) + np.cross(k, v) * math.sin(a) + k * (k @ v) * (1 - math.cos(a))


def curva(pontos, n):
    p = [v3(q) for q in pontos]
    if len(p) == 2: return [p[0] + (p[1] - p[0]) * i / (n - 1) for i in range(n)]
    p = [2 * p[0] - p[1]] + p + [2 * p[-1] - p[-2]]
    out = []
    for i in range(n):
        s = i / (n - 1) * (len(p) - 3)
        k = min(int(s), len(p) - 4)
        t = s - k
        a, b, c, d = p[k:k + 4]
        out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return out


def rampa(chaves, x):
    if x <= chaves[0][0]: return chaves[0][1]
    for (a, va), (b, vb) in zip(chaves, chaves[1:]):
        if x <= b:
            t = (x - a) / max(1e-9, b - a)
            t = t * t * (3 - 2 * t) * 0.5 + t * 0.5
            return va + (vb - va) * t
    return chaves[-1][1]


def quadros(caminho, ref=None):
    p = [v3(q) for q in caminho]
    saida, lado = [], None
    for i in range(len(p)):
        t = uni(p[min(i + 1, len(p) - 1)] - p[max(i - 1, 0)])
        if lado is None: lado = v3(ref) if ref is not None else (v3(1, 0, 0) if abs(t[0]) < 0.9 else v3(0, 0, 1))
        lado = uni(lado - t * (lado @ t))
        outro = np.cross(lado, t)
        saida.append((p[i], lado, outro, t))
    return saida


class Broto:
    def __init__(self, nivel=0, queimado=False):
        self.nivel, self.queimado = nivel, queimado
        self.p, self.polis, self.move = [], [], {}
        self.solidos, self.malhas, self.halos, self.info = [], [], [], {}
        self.origem, self.giro = v3(0, 0, 0), np.eye(3)
        self.lume, self.vivo = 'FungusGlow', (0.0, 0.0)
        self.pilha = []

    def lados(self, perto, meio=None, longe=None):
        if self.nivel == 0: return perto
        if self.nivel == 1: return meio if meio is not None else max(3, round(perto * 0.6))
        return longe if longe is not None else max(3, round(perto * 0.35))

    def em(self, origem=(0, 0, 0), yaw=0.0, pitch=0.0, roll=0.0, escala=1.0, eixo=None):
        dono = self

        class Quadro:
            def __enter__(self):
                dono.pilha.append((dono.origem, dono.giro))
                m = np.eye(3)
                if eixo is not None:
                    t = uni(eixo)
                    lado = uni(np.cross(t, v3(0, 0, 1) if abs(t[2]) < 0.95 else v3(1, 0, 0)))
                    m = np.stack([lado, t, np.cross(lado, t)], axis=1)
                for ax, g in ((v3(0, 1, 0), yaw), (v3(1, 0, 0), pitch), (v3(0, 0, 1), roll)): m = m @ np.stack([gira(v3(1, 0, 0), ax, g), gira(v3(0, 1, 0), ax, g), gira(v3(0, 0, 1), ax, g)], axis=1)
                dono.origem = dono.origem + dono.giro @ v3(origem)
                dono.giro = dono.giro @ m * escala

            def __exit__(self, *_): dono.origem, dono.giro = dono.pilha.pop()

        return Quadro()

    def mundo(self, q): return self.origem + self.giro @ v3(q)

    def ponto(self, q, move=None):
        self.p.append(self.mundo(q))
        m = self.vivo if move is None else move
        if m[0] or m[1]: self.move[len(self.p) - 1] = m
        return len(self.p) - 1

    def poli(self, ids, cor, brilho=0.0, lume=None, liso=0, uv=(0.5, 0.5), canto=None):
        ids = [i for k, i in enumerate(ids) if i != ids[k - 1]]
        if len(ids) < 3: return
        self.polis.append((ids, cor, brilho, lume or self.lume, liso, uv, canto))

    def face(self, pontos, cor, brilho=0.0, lume=None, liso=0, dupla=False, move=None):
        ids = [self.ponto(q, move) for q in pontos]
        self.poli(ids, cor, brilho, lume, liso)
        if dupla:
            b = brilho[::-1] if isinstance(brilho, (list, tuple)) else brilho
            self.poli([self.ponto(q, move) for q in pontos][::-1], cor, b, lume, liso)

    def anel(self, quadro, raio, lados, fase=0.0, achata=1.0, move=None):
        c, lado, outro, _ = quadro
        ids = []
        for s in range(lados):
            a = math.tau * (s + fase) / lados
            r = raio(s / lados) if callable(raio) else raio
            ids.append(self.ponto(c + lado * math.cos(a) * r + outro * math.sin(a) * r * achata, move))
        return ids

    def liga(self, aneis, cor, brilho=0.0, lume=None, liso=0, avesso=False, aberto=False, u0=0.0, u1=1.0):
        n = len(aneis[0])
        for i in range(len(aneis) - 1):
            for s in range(n - 1 if aberto else n):
                a, b, c, d = aneis[i][s], aneis[i][(s + 1) % n], aneis[i + 1][(s + 1) % n], aneis[i + 1][s]
                uv = (u0 + (u1 - u0) * (i + 0.5) / (len(aneis) - 1), (s + 0.5) / n)
                ua, ub = u0 + (u1 - u0) * i / (len(aneis) - 1), u0 + (u1 - u0) * (i + 1) / (len(aneis) - 1)
                cantos = [(ua, s / n), (ub, s / n), (ub, (s + 1) / n), (ua, (s + 1) / n)]
                ids = [a, d, c, b]
                if avesso: ids, cantos = ids[::-1], cantos[::-1]
                self.poli(ids, cor, brilho, lume, liso, uv, cantos)

    def tampa(self, anel, cor, brilho=0.0, lume=None, avesso=False, centro=None, uv=(0.0, 0.0), move=None):
        if centro is None:
            self.poli(anel[::-1] if not avesso else anel, cor, brilho, lume, 0, uv)
            return
        c = self.ponto(centro, move)
        for s in range(len(anel)):
            a, b = anel[s], anel[(s + 1) % len(anel)]
            self.poli([a, c, b] if not avesso else [b, c, a], cor, brilho, lume, 0, uv)

    def tubo(self, caminho, raios, lados, cor, brilho=0.0, lume=None, liso=0, base=False, topo=True, fase=0.0, torce=0.0, move=None, achata=1.0, ref=None, ponta=None):
        q = quadros(caminho, ref)
        n = len(q)
        aneis = []
        for i in range(n):
            t = i / (n - 1)
            r = raios(t) if callable(raios) else raios[i] if hasattr(raios, '__len__') else raios
            m = move(t) if callable(move) else move
            aneis.append(self.anel(q[i], r, lados, fase + torce * t, achata, m))
        self.liga(aneis, cor, brilho, lume, liso)
        m = (move(1.0) if callable(move) else move)
        if ponta is not None: self.tampa(aneis[-1], cor, brilho, lume, False, q[-1][0] + q[-1][3] * ponta, (1.0, 0.0), m)
        elif topo: self.tampa(aneis[-1], cor, brilho, lume, False, q[-1][0], (1.0, 0.0), m)
        if base: self.tampa(aneis[0], cor, brilho, lume, True, q[0][0], (0.0, 0.0), move(0.0) if callable(move) else move)
        return aneis, q

    def bola(self, c, r, cor, brilho=0.0, lume=None, lados=6, aneis=3, liso=1, move=None, treme=0.0, seed=0):
        r = v3(r, r, r) if np.isscalar(r) else v3(r)
        c = v3(c)
        linhas = []
        for i in range(1, aneis + 1):
            f = math.pi * i / (aneis + 1)
            linhas.append([self.ponto(c + v3(math.sin(f) * math.cos(math.tau * (s + 0.5 * (i % 2)) / lados), -math.cos(f), math.sin(f) * math.sin(math.tau * (s + 0.5 * (i % 2)) / lados)) * r * (1 + treme * (sorte(i, s, seed) - 0.5) * 2), move) for s in range(lados)])
        self.liga(linhas, cor, brilho, lume, liso)
        self.tampa(linhas[0], cor, brilho, lume, True, c - v3(0, r[1], 0), (0.0, 0.0), move)
        self.tampa(linhas[-1], cor, brilho, lume, False, c + v3(0, r[1], 0), (1.0, 0.0), move)

    def fita(self, pontos, larguras, cor, brilho=0.0, lume=None, normal=None, dupla=True, move=None, dobra=0.0):
        p = [v3(q) for q in pontos]
        n = len(p)
        linhas = []
        for i in range(n):
            t = uni(p[min(i + 1, n - 1)] - p[max(i - 1, 0)])
            nn = normal(i / (n - 1)) if callable(normal) else normal
            lado = uni(np.cross(t, v3(nn) if nn is not None else v3(0, 1, 0) if abs(t[1]) < 0.95 else v3(1, 0, 0)))
            l = larguras(i / (n - 1)) if callable(larguras) else larguras[i] if hasattr(larguras, '__len__') else larguras
            m = move(i / (n - 1)) if callable(move) else move
            cima = np.cross(lado, t) * dobra * l
            linhas.append(([p[i] - lado * l / 2, p[i] + cima, p[i] + lado * l / 2] if dobra else [p[i] - lado * l / 2, p[i] + lado * l / 2], m, l))
        for vez in range(2 if dupla else 1):
            ids = [[self.ponto(q, m) for q in (linha if l > 1e-4 else linha[:1] * len(linha))] if l > 1e-4 else [self.ponto(linha[0], m)] * len(linha) for linha, m, l in linhas]
            for i in range(n - 1):
                for k in range(len(ids[0]) - 1):
                    u = (i + 0.5) / (n - 1)
                    cantos = [(i / (n - 1), k), ((i + 1) / (n - 1), k), ((i + 1) / (n - 1), k + 1), (i / (n - 1), k + 1)]
                    q = [ids[i][k], ids[i + 1][k], ids[i + 1][k + 1], ids[i][k + 1]]
                    if vez: q, cantos = q[::-1], cantos[::-1]
                    if len(set(q)) < 4:
                        juntos = [(a, b) for j, (a, b) in enumerate(zip(q, cantos)) if a != q[j - 1]]
                        q, cantos = [a for a, _ in juntos], [b for _, b in juntos]
                    self.poli(q, cor, brilho, lume, 0, (u, k), cantos)

    def cristal(self, base, direcao, comp, raio, cor, brilho=0.0, lume=None, lados=6, ponta=0.28, fase=0.0, torto=0.12, seed=0, cintura=1.0, enterra=0.0):
        d = uni(direcao)
        lado = uni(np.cross(d, v3(0, 0, 1) if abs(d[2]) < 0.9 else v3(1, 0, 0)))
        outro = np.cross(lado, d)
        raios = [raio * (1 + torto * (sorte(s, seed, 5) * 2 - 1)) for s in range(lados)]

        def roda(y, f, corte=0.0):
            ids = []
            for s in range(lados):
                a = math.tau * (s + fase) / lados
                ids.append(self.ponto(v3(base) + d * (y + corte * raio * math.cos(a - seed)) + (lado * math.cos(a) + outro * math.sin(a)) * raios[s] * f))
            return ids

        linhas = [roda(-enterra, 0.82 * cintura), roda(comp * (1 - ponta), 1.0, 0.35), ]
        if self.nivel == 0 and comp > raio * 3: linhas.insert(1, roda(comp * (1 - ponta) * 0.5, 0.94))
        self.liga(linhas, cor, brilho, lume, 0, False, False, 0.0, 1 - ponta)
        bico = v3(base) + d * comp + (lado * math.cos(seed) + outro * math.sin(seed)) * raio * 0.25
        c = self.ponto(bico)
        for s in range(lados):
            a, b = linhas[-1][s], linhas[-1][(s + 1) % lados]
            self.poli([a, c, b], cor, brilho, lume, 0, (1.0 - ponta * 0.4, (s + 0.5) / lados), [(1 - ponta, s / lados), (1.0, (s + 0.5) / lados), (1 - ponta, (s + 1) / lados)])

    def pedra(self, centro, tamanho, cor, seed=1, cortes=13, quadrado=0.45, afina=0.0, chato=None, musgo=None, brilho=0.0, liso=0):
        import bmesh
        rng = random.Random(seed)
        s = v3(tamanho)
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=4.0 * max(s))
        dirs = [v3(1, 0, 0), v3(-1, 0, 0), v3(0, 1, 0), v3(0, -1, 0), v3(0, 0, 1), v3(0, 0, -1)]
        for i in range(cortes):
            y = 1 - 2 * (i + 0.5) / cortes
            r = math.sqrt(1 - y * y)
            a = i * ouro + rng.random() * 0.7
            dirs.append(v3(math.cos(a) * r, y, math.sin(a) * r))
        for d in dirs:
            d = uni(d + v3(rng.uniform(-0.16, 0.16), rng.uniform(-0.13, 0.13), rng.uniform(-0.16, 0.16)))
            alcance = (math.sqrt(sum((s * d) ** 2)) * (1 - quadrado) + sum(abs(s * d)) * quadrado) * rng.uniform(0.82, 1.0)
            geo = bm.verts[:] + bm.edges[:] + bm.faces[:]
            corte = bmesh.ops.bisect_plane(bm, geom=geo, plane_co=Vector(d * alcance), plane_no=Vector(d), clear_outer=True)
            arestas = [e for e in corte['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
            if arestas: bmesh.ops.contextual_create(bm, geom=arestas)
        bmesh.ops.remove_doubles(bm, verts=bm.verts[:], dist=min(s) * (0.2 if self.nivel == 0 else 0.32 if self.nivel == 1 else 0.5))
        pontos = [v3(*v.co) for v in bm.verts]
        bm.free()
        for q in pontos:
            t = (q[1] / s[1] + 1) / 2
            q[0] *= 1 - afina * t
            q[2] *= 1 - afina * t
        bm = bmesh.new()
        for q in pontos: bm.verts.new(Vector(q))
        bmesh.ops.convex_hull(bm, input=bm.verts[:])
        soltos = [v for v in bm.verts if not v.link_faces]
        if soltos: bmesh.ops.delete(bm, geom=soltos, context='VERTS')
        bmesh.ops.dissolve_limit(bm, angle_limit=math.radians(12), verts=bm.verts[:], edges=bm.edges[:])
        bm.verts.index_update()
        c = v3(centro)
        ids = [self.ponto(c + v3(*v.co)) for v in bm.verts]
        for f in bm.faces:
            f.normal_update()
            q = [ids[v.index] for v in f.verts]
            n, m = v3(*f.normal), v3(*f.calc_center_median())
            pp = [v3(*v.co) for v in f.verts]
            if np.cross(pp[1] - pp[0], pp[2] - pp[0]) @ m < 0: q = q[::-1]
            self.poli(q, cor, brilho, None, liso, ((m[1] / s[1] + 1) / 2, sorte(m[0], m[2], seed)))
        bm.free()
        return [c + q for q in pontos]

    def casco(self, pontos): self.solidos.append([self.mundo(q) for q in pontos])

    def pele(self, inicio, fim=None):
        tris = []
        for ids, *_ in self.polis[inicio:fim]: tris += [(ids[0], ids[i], ids[i + 1]) for i in range(1, len(ids) - 1)]
        usados = sorted({i for t in tris for i in t})
        novo = {i: k for k, i in enumerate(usados)}
        arvore = BVHTree.FromPolygons([Vector(self.p[i]) for i in usados], [tuple(novo[i] for i in t) for t in tris])
        volta = np.linalg.inv(self.giro)

        def toca(centro, direcao, fora=0.0):
            c, d = self.mundo(centro), uni(self.giro @ v3(direcao))
            alcance = 60.0
            hit = arvore.ray_cast(Vector(c + d * alcance), Vector(-d), alcance)
            if hit[0] is None: return None
            n = v3(*hit[1])
            if n @ d < 0: n = -n
            return volta @ (v3(*hit[0]) + n * fora - self.origem), uni(volta @ n)

        return toca

    def halo(self, q, raio, forca=1.0, lume=None): self.halos.append((self.mundo(q), raio, forca, lume or self.lume))


def triangula(ids, p):
    if len(ids) == 3: return [(0, 1, 2)]
    if len(ids) == 4:
        a, b, c, d = (p[i] for i in ids)
        return [(0, 1, 2), (0, 2, 3)] if np.linalg.norm(a - c) <= np.linalg.norm(b - d) else [(0, 1, 3), (1, 2, 3)]
    return [(0, i, i + 1) for i in range(1, len(ids) - 1)]


class Malha: pass


def assa(b, raios=36, alcance=None, chao=True, luz=2.6, amostras=72):
    p = np.array(b.p)
    nor, areas = [], []
    for ids, *_ in b.polis:
        n = np.zeros(3)
        for i in range(1, len(ids) - 1): n += np.cross(p[ids[i]] - p[ids[0]], p[ids[i + 1]] - p[ids[0]])
        areas.append(np.linalg.norm(n) / 2)
        nor.append(uni(n))
    nor, areas = np.array(nor), np.array(areas)
    suaves = {}
    chave = lambda q: (round(q[0], 4), round(q[1], 4), round(q[2], 4))
    for k, (ids, cor, brilho, lume, liso, uv, canto) in enumerate(b.polis):
        if not liso: continue
        for i in ids:
            j = (chave(p[i]), liso)
            suaves[j] = suaves.get(j, np.zeros(3)) + nor[k] * areas[k]
    tris = [(k, t) for k, (ids, *_) in enumerate(b.polis) for t in triangula(ids, p)]
    lista = [tuple(b.polis[k][0][c] for c in t) for k, t in tris]
    usados = [i for i in range(len(p))]
    alto = p[:, 1].max() if len(p) else 1.0
    largo = max(np.abs(p[:, 0]).max(), np.abs(p[:, 2]).max(), 0.1)
    verts, faces = [Vector(q) for q in p], list(lista)
    if chao:
        base = len(verts)
        g = largo * 4 + alto
        verts += [Vector((-g, -0.002, -g)), Vector((-g, -0.002, g)), Vector((g, -0.002, g)), Vector((g, -0.002, -g))]
        faces += [(base, base + 1, base + 2), (base, base + 2, base + 3)]
    arvore = BVHTree.FromPolygons(verts, faces)
    alcance = alcance or max(0.6, 0.45 * max(alto, largo))
    m = Malha()
    pos, normal, cores, olhar, tons, move, tri, visto, plano, tintas = [], [], [], [], [], [], [], {}, [], []
    centros = [p[ids].mean(axis=0) for ids, *_ in b.polis]
    fontes = []
    for k, (ids, cor, brilho, lume, liso, uv, canto) in enumerate(b.polis):
        c = centros[k]
        f = 1 + 0.05 * (sorte(c[0], c[1], c[2], 3) * 2 - 1)
        cantos_ = [tuple(max(0.0, min(1.0, x * f)) for x in rgb(q)) for q in (cor if isinstance(cor, list) else [cor(uv[0], uv[1], c, nor[k]) if callable(cor) else cor])]
        novo = []
        media = 0.0
        for j, i in enumerate(ids):
            base = cantos_[j % len(cantos_)]
            n = uni(suaves[(chave(p[i]), liso)]) if liso else nor[k]
            if liso and n @ nor[k] < 0.2: n = nor[k]
            if callable(brilho): g = brilho(*(canto[j] if canto else uv), p[i], nor[k])
            elif isinstance(brilho, (list, tuple)): g = brilho[j]
            else: g = brilho
            media += g / len(ids)
            mv = b.move.get(i, (0.0, 0.0))
            ch = (chave(p[i]), round(n[0], 2), round(n[1], 2), round(n[2], 2), tuple(round(x, 3) for x in base), round(g, 2), lume)
            if ch not in visto:
                visto[ch] = len(pos)
                pos.append(p[i])
                normal.append(n)
                cores.append(base)
                tintas.append(tuple(sum(q[x] for q in cantos_) / len(cantos_) for x in range(3)))
                olhar.append((g, 0.0, mv[0], mv[1]))
                tons.append(lumes.index(lume))
                move.append(c)
                plano.append(0 if liso else 1)
            novo.append(visto[ch])
        if media > 0.02: fontes.append((c, nor[k], areas[k] * media, tons[novo[0]]))
        for t in triangula(ids, p): tri.append(tuple(novo[q] for q in t))
    pos, normal, cores, olhar, centro = np.array(pos), np.array(normal), np.array(cores), np.array(olhar), np.array(move)
    n = len(pos)
    ao = np.ones(n)
    if raios:
        cache = {}

        def ceu(q, w, i):
            ch = (round(q[0], 2), round(q[1], 2), round(q[2], 2), round(w[0], 1), round(w[1], 1), round(w[2], 1))
            if ch in cache: return cache[ch]
            lado = uni(np.cross(w, v3(0, 1, 0) if abs(w[1]) < 0.9 else v3(1, 0, 0)))
            topo = np.cross(w, lado)
            o = Vector(q + w * max(0.004, alcance * 0.004))
            livre = total = 0.0
            for k in range(raios):
                u = (k + 0.5) / raios
                r, a = math.sqrt(u), k * ouro + i * 0.7
                d = lado * (r * math.cos(a)) + topo * (r * math.sin(a)) + w * math.sqrt(1 - u)
                peso = 0.65 + 0.35 * d[1]
                toque = arvore.ray_cast(o, Vector(d), alcance)
                total += peso
                if toque[0] is None: livre += peso
                else:
                    solo = chao and toque[2] >= len(lista)
                    livre += peso * (0.85 if solo else 0.5) * min(1.0, toque[3] / alcance) ** (0.5 if solo else 1.2)
            cache[ch] = livre / total
            return cache[ch]

        for i in range(n):
            canto_ = ceu(pos[i] + (centro[i] - pos[i]) * 0.04, normal[i], i)
            ao[i] = canto_ if plano[i] == 0 else canto_ * 0.45 + ceu(centro[i], normal[i], i) * 0.55
    if fontes and luz > 0:
        rng = random.Random(7)
        pesos = np.array([f[2] for f in fontes])
        if len(fontes) > amostras:
            passo, soma, novas, alvo = pesos.sum() / amostras, 0.0, [], pesos.sum() / amostras * rng.random()
            for f, w in zip(fontes, pesos):
                soma += w
                vezes = 0
                while alvo < soma:
                    alvo += passo
                    vezes += 1
                if vezes: novas.append((f[0], f[1], passo * vezes, f[3]))
            fontes = novas
        fc, fn, fw = np.array([f[0] for f in fontes]), np.array([f[1] for f in fontes]), np.array([f[2] for f in fontes])
        for i in range(n):
            if olhar[i, 0] > 0.6: continue
            d = fc - pos[i]
            r2 = np.maximum((d * d).sum(axis=1), 0.0025 + fw * 0.12)
            u = d / np.sqrt(r2)[:, None]
            f = fw * np.maximum(0, u @ normal[i] * 0.85 + 0.15) * np.maximum(0.12, -(u * fn).sum(axis=1)) / (math.pi * r2)
            total = f.sum()
            if total < 0.004: continue
            ve = 0.0
            o = Vector(pos[i] + (centro[i] - pos[i]) * 0.04 + normal[i] * 0.01)
            for k in np.argsort(-f)[:14]:
                if f[k] < total * 0.01: break
                alvo = Vector(fc[k] + fn[k] * 0.02) - o
                longe = alvo.length
                toque = arvore.ray_cast(o, alvo / max(longe, 1e-6), longe - 0.03)
                if toque[0] is None: ve += f[k]
            olhar[i, 1] = min(1.0, ve * luz)
    m.pos, m.normal, m.cores, m.olhar, m.tons, m.ao, m.tri = pos, normal, cores, olhar, np.array(tons), ao, np.array(tri, int)
    m.tintas = tintas
    return m


nomes, valores = list(palette), np.array([[c / 255 for c in palette[n]] for n in palette])


def amostra(cor): return int(np.argmin(((valores - np.asarray(cor)[None, :]) ** 2).sum(axis=1)))


def grava(nome, partes, info, solidos=(), malha=None):
    caminho = os.path.join(root, 'Assets/Ilhado/Modelos', pasta, nome + '.bytes')
    os.makedirs(os.path.dirname(caminho), exist_ok=True)
    out = bytearray(b'ABFL' + struct.pack('<i', 2))

    def texto(v):
        raw = v.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)

    texto(json.dumps(info, separators=(',', ':')))
    out.extend(struct.pack('<i', len(partes)))
    for rotulo, m in partes.items():
        texto(rotulo)
        n = len(m.pos)
        out.extend(struct.pack('<ii', n, m.tri.size))
        out.extend(m.pos.astype('<f4').tobytes())
        out.extend(np.round(np.clip(m.normal, -1, 1) * 32767).astype('<i2').tobytes())
        out.extend(np.round(np.clip(m.olhar, 0, 1.6) * 40000).astype('<u2').tobytes())
        cor = np.zeros((n, 6), np.uint8)
        cor[:, 0:3] = np.clip(np.round(m.cores * 255), 0, 255)
        cor[:, 3] = np.clip(np.round(m.ao * 255), 0, 255)
        cor[:, 4] = m.tons
        out.extend(cor[:, :5].tobytes())
        cache = {}
        proximas = np.zeros(n, '<i2')
        for i in range(n):
            ch = tuple(round(x * 255) for x in m.tintas[i])
            if ch not in cache: cache[ch] = amostra(m.tintas[i])
            proximas[i] = cache[ch]
        out.extend(proximas.tobytes())
        out.extend(m.tri.astype('<u2' if n < 65536 else '<i4').tobytes())
    out.extend(struct.pack('<i', len(solidos)))
    for casco in solidos:
        out.extend(struct.pack('<i', len(casco)))
        for q in casco: out.extend(struct.pack('<3f', *q))
    if malha is None: out.extend(struct.pack('<ii', 0, 0))
    else:
        pts, tri = malha
        out.extend(struct.pack('<ii', len(pts), len(tri) * 3))
        out.extend(np.asarray(pts, '<f4').tobytes())
        out.extend(np.asarray(tri, '<i4').tobytes())
    open(caminho, 'wb').write(out)
    return len(out)


feitos = {}


def faz(nome, funcao, niveis=(0, 1, 2), queima=False, chao=True, raios=36, luz=2.6, alcance=None, exporta=True, **args):
    partes, principal = {}, None
    for rotulo, nivel, carvao in [(r, n, False) for r, n in zip(('perto', 'medio', 'longe'), (0, 1, 2)) if n in niveis] + ([('queimado', 0, True), ('queimadoLonge', 2, True)] if queima else []):
        b = Broto(nivel, carvao)
        funcao(b, **args)
        m = assa(b, raios if nivel == 0 else max(12, raios // 2), alcance, chao, 0 if carvao else luz)
        partes[rotulo] = m
        if principal is None: principal = b
    b = principal
    info = dict(b.info)
    pos = partes['perto'].pos
    info.setdefault('altura', float(pos[:, 1].max()))
    info.setdefault('tronco', 0.0)
    info.setdefault('copa', float(np.hypot(pos[:, 0], pos[:, 2]).max()))
    info['halos'] = [dict(x=round(float(c[0]), 3), y=round(float(c[1]), 3), z=round(float(c[2]), 3), raio=round(r, 3), forca=round(f, 3), tom=lumes.index(l)) for c, r, f, l in b.halos]
    malha = None
    if b.malhas:
        pts, tri = [], []
        for q, t in b.malhas:
            base = len(pts)
            pts += [tuple(x) for x in q]
            tri += [tuple(base + i for i in f) for f in t]
        malha = (pts, tri)
    if exporta: tamanho = grava(nome, partes, info, b.solidos, malha)
    print('FLORA', nome, ' '.join('%s=%d/%d' % (r, len(m.tri), len(m.pos)) for r, m in partes.items()), 'alt %.1f copa %.1f' % (info['altura'], info['copa']))
    feitos[nome] = (partes, info, b)
    return partes


def linear(c):
    c = np.asarray(c, float)
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)


cenario = {}


def cena(ambiente=(0.045, 0.10, 0.13), sol=(0.55, 0.85, 0.9), forca=0.55, lume=1.0, chao='CavernMossDark', luzes=True):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene
    w = bpy.data.worlds.new('mundo')
    s.world = w
    w.use_nodes = True
    f = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND')
    f.inputs[0].default_value = (*ambiente, 1)
    f.inputs[1].default_value = 1.0
    if forca > 0:
        d = bpy.data.lights.new('sol', 'SUN')
        d.energy, d.color, d.angle = forca, sol, 0.6
        o = bpy.data.objects.new('sol', d)
        o.rotation_euler = (math.radians(28), math.radians(14), 0)
        s.collection.objects.link(o)
    for alvo, campo, valor in ((s.eevee, 'taa_render_samples', 20), (s.eevee, 'use_shadow_jitter_viewport', False), (s.eevee, 'shadow_ray_count', 1)):
        if hasattr(alvo, campo): setattr(alvo, campo, valor)
    cenario.clear()
    cenario.update(lume=lume, luzes=luzes, malhas={}, chao=chao)
    if chao:
        m = bpy.data.meshes.new('chao')
        g = 400
        m.from_pydata([(-g, -g, 0), (g, -g, 0), (g, g, 0), (-g, g, 0)], [], [(0, 1, 2, 3)])
        mat = bpy.data.materials.new('chao')
        mat.use_nodes = True
        sh = next(n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
        sh.inputs['Base Color'].default_value = (*linear(rgb(chao)), 1)
        sh.inputs['Roughness'].default_value = 1.0
        m.materials.append(mat)
        s.collection.objects.link(bpy.data.objects.new('chao', m))


def material():
    if 'material' in cenario: return cenario['material']
    mat = bpy.data.materials.new('flora')
    mat.use_nodes = True
    mat.use_backface_culling = True
    t = mat.node_tree
    sh = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED')
    a, l = t.nodes.new('ShaderNodeVertexColor'), t.nodes.new('ShaderNodeVertexColor')
    a.layer_name, l.layer_name = 'cor', 'luz'
    t.links.new(a.outputs['Color'], sh.inputs['Base Color'])
    t.links.new(l.outputs['Color'], sh.inputs['Emission Color'])
    sh.inputs['Emission Strength'].default_value = 1.0
    sh.inputs['Roughness'].default_value = 1.0
    if 'Specular IOR Level' in sh.inputs: sh.inputs['Specular IOR Level'].default_value = 0.0
    cenario['material'] = mat
    return mat


def objeto(nome, rotulo='perto', lugar=(0, 0, 0), yaw=0.0, escala=1.0, luz=True):
    partes, info, b = feitos[nome]
    ch = (nome, rotulo)
    if ch not in cenario['malhas']:
        m = partes[rotulo]
        d = bpy.data.meshes.new(nome)
        d.from_pydata([(-q[0], -q[2], q[1]) for q in m.pos.tolist()], [], m.tri[:, ::-1].tolist())
        g = cenario['lume']
        tons = np.array([linear(rgb(n)) for n in lumes])[m.tons]
        cor = linear(m.cores) * (0.25 + 0.75 * m.ao)[:, None]
        luzes = tons * (m.olhar[:, 0:1] * 1.7 * g) + linear(m.cores) * (tons * 0.8 + 0.2) * (m.olhar[:, 1:2] * 1.8 * g)
        for rot, val in (('cor', cor), ('luz', luzes)):
            camada = d.color_attributes.new(rot, 'FLOAT_COLOR', 'POINT')
            camada.data.foreach_set('color', np.column_stack([val, np.ones(len(val))]).astype(np.float32).ravel())
        d.normals_split_custom_set_from_vertices([(-n[0], -n[2], n[1]) for n in m.normal.tolist()])
        for f in d.polygons: f.use_smooth = True
        d.materials.append(material())
        cenario['malhas'][ch] = d
    o = bpy.data.objects.new(nome, cenario['malhas'][ch])
    o.location = (-lugar[0], -lugar[2], lugar[1])
    o.rotation_euler = (0, 0, math.radians(-yaw))
    o.scale = (escala, escala, escala)
    bpy.context.scene.collection.objects.link(o)
    if luz and cenario['luzes'] and rotulo == 'perto':
        for h in info['halos']:
            if h['forca'] <= 0: continue
            d = bpy.data.lights.new('lume', 'POINT')
            d.energy = 90 * h['raio'] ** 2 * h['forca'] * cenario['lume'] * escala ** 2
            d.color = tuple(linear(rgb(lumes[h['tom']])))
            d.shadow_soft_size = h['raio'] * 0.5
            a = math.radians(yaw)
            x, z = h['x'] * math.cos(a) + h['z'] * math.sin(a), h['z'] * math.cos(a) - h['x'] * math.sin(a)
            q = bpy.data.objects.new('lume', d)
            q.location = (-(lugar[0] + x * escala), -(lugar[2] + z * escala), lugar[1] + h['y'] * escala)
            bpy.context.scene.collection.objects.link(q)
    return o


def gente(x=0.0, z=0.0, y=0.0):
    m = bpy.data.meshes.new('gente')
    pts, fcs = [], []
    for (cx, cy, cz), (sx, sy, sz) in (((0, 1.15, 0), (0.42, 0.62, 0.24)), ((0, 1.62, 0), (0.26, 0.3, 0.26)), ((-0.11, 0.42, 0), (0.17, 0.84, 0.2)), ((0.11, 0.42, 0), (0.17, 0.84, 0.2)), ((-0.29, 1.12, 0), (0.12, 0.62, 0.16)), ((0.29, 1.12, 0), (0.12, 0.62, 0.16))):
        i = len(pts)
        pts += [(-(cx + a * sx / 2), -(cz + c * sz / 2), cy + b * sy / 2) for a in (-1, 1) for b in (-1, 1) for c in (-1, 1)]
        fcs += [tuple(i + k for k in f) for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3))]
    m.from_pydata(pts, [], fcs)
    mat = bpy.data.materials.new('gente')
    mat.use_nodes = True
    sh = next(n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    sh.inputs['Base Color'].default_value = (*linear(rgb('ClothOrange')), 1)
    m.materials.append(mat)
    o = bpy.data.objects.new('gente', m)
    o.location = (-x, -z, y)
    bpy.context.scene.collection.objects.link(o)


def png(caminho, img):
    img = np.clip(np.round(img * 255), 0, 255).astype(np.uint8)
    h, w = img.shape[:2]
    linhas = np.concatenate([np.zeros((h, 1), np.uint8), img.reshape(h, w * 3)], axis=1).tobytes()
    bloco = lambda t, d: struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d))
    open(caminho, 'wb').write(b'\x89PNG\r\n\x1a\n' + bloco(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 2, 0, 0, 0)) + bloco(b'IDAT', zlib.compress(linhas, 6)) + bloco(b'IEND', b''))


def borra(img, s):
    n = max(1, int(s * 2.5))
    k = np.exp(-0.5 * (np.arange(-n, n + 1) / s) ** 2)
    k /= k.sum()
    for eixo in (0, 1):
        q = np.pad(img, [(n, n) if e == eixo else (0, 0) for e in range(3)], mode='edge')
        soma = np.zeros_like(img)
        for i, w in enumerate(k): soma += w * np.take(q, range(i, i + img.shape[eixo]), axis=eixo)
        img = soma
    return img


def foto(caminho, olho, alvo, fov=55, tamanho=(1100, 760), neblina=0.0, cor=(0.018, 0.055, 0.075), brilho=0.55, revela=1.0):
    s = bpy.context.scene
    t = lambda q: Vector((-q[0], -q[2], q[1]))
    d = bpy.data.cameras.new('camera')
    d.sensor_fit = 'VERTICAL'
    d.angle = math.radians(fov)
    d.angle_y = math.radians(fov)
    d.clip_start, d.clip_end = 0.05, 2500
    c = bpy.data.objects.new('camera', d)
    c.location = t(olho)
    c.rotation_euler = (t(alvo) - t(olho)).to_track_quat('-Z', 'Y').to_euler()
    s.collection.objects.link(c)
    s.camera = c
    s.render.resolution_x, s.render.resolution_y = tamanho
    s.render.resolution_percentage = 100
    s.view_settings.view_transform = 'Standard'
    ajuste = s.render.image_settings
    if hasattr(ajuste, 'media_type'): ajuste.media_type = 'IMAGE'
    ajuste.file_format = 'OPEN_EXR'
    ajuste.color_depth = '32'
    base = os.path.splitext(os.path.abspath(caminho))[0]
    os.makedirs(os.path.dirname(base), exist_ok=True)

    def tira(arquivo):
        s.render.filepath = arquivo
        bpy.ops.render.render(write_still=True)
        img = bpy.data.images.load(arquivo)
        w, h = img.size
        dados = np.empty(w * h * img.channels, np.float32)
        img.pixels.foreach_get(dados)
        dados = dados.reshape(h, w, img.channels)[::-1, :, :3].astype(float)
        bpy.data.images.remove(img)
        os.remove(arquivo)
        return dados

    imagem = tira(base + '_cor.exr')
    if neblina > 0:
        mat = cenario.get('fundo')
        if mat is None:
            mat = bpy.data.materials.new('fundo')
            mat.use_nodes = True
            arv = mat.node_tree
            for n in list(arv.nodes): arv.nodes.remove(n)
            saida, emite, cam = arv.nodes.new('ShaderNodeOutputMaterial'), arv.nodes.new('ShaderNodeEmission'), arv.nodes.new('ShaderNodeCameraData')
            conta = arv.nodes.new('ShaderNodeMath')
            conta.operation = 'MULTIPLY'
            conta.inputs[1].default_value = 0.001
            arv.links.new(cam.outputs['View Distance'], conta.inputs[0])
            arv.links.new(conta.outputs[0], emite.inputs['Color'])
            arv.links.new(emite.outputs[0], saida.inputs['Surface'])
            cenario['fundo'] = mat
        camada = s.view_layers[0]
        camada.material_override = mat
        fundo = s.world.node_tree.nodes
        ceu = next(n for n in fundo if n.type == 'BACKGROUND')
        antes = tuple(ceu.inputs[0].default_value)
        ceu.inputs[0].default_value = (2.0, 2.0, 2.0, 1)
        longe = tira(base + '_fundo.exr')[:, :, 0] * 1000
        ceu.inputs[0].default_value = antes
        camada.material_override = None
        f = 1 - np.exp(-(longe * neblina) ** 2)
        espalha = borra(np.maximum(imagem - 0.8, 0), 22) * 0.5
        imagem = imagem * (1 - f)[:, :, None] + (np.array(cor)[None, None] + espalha) * f[:, :, None]
    if brilho > 0:
        forte = np.maximum(imagem - 1.0, 0)
        forte = np.minimum(forte, 6)
        imagem = imagem + (borra(forte, 3) * 0.5 + borra(forte, 10) * 0.35 + borra(forte, 28) * 0.35) * brilho
    imagem *= revela
    x = np.maximum(imagem, 0)
    neutra = np.where(x < 0.76, x, 0.76 + (1 - 0.76) * (1 - np.exp(-(x - 0.76) / (1 - 0.76))))
    final = np.where(neutra <= 0.0031308, neutra * 12.92, 1.055 * np.maximum(neutra, 1e-9) ** (1 / 2.4) - 0.055)
    cinza = final.mean(axis=2, keepdims=True)
    final = cinza + (final - cinza) * 1.12
    png(base + '.png', final)
    bpy.data.objects.remove(c, do_unlink=True)
    print('FOTO', base + '.png')


def vitrine(arquivo, linhas, passo=4.0, fov=40, tamanho=(1500, 900), altura=None, dist=None, extras=True, **mood):
    cena(**mood)
    x = 0.0
    maior = 0.0
    lugares = []
    for item in linhas:
        nome, rotulo, yaw = (item + ('perto', 0.0))[:3] if isinstance(item, tuple) else (item, 'perto', 0.0)
        info = feitos[nome][1]
        r = info['copa']
        x += r if lugares else 0.0
        lugares.append((nome, rotulo, yaw, x))
        x += r + passo
        maior = max(maior, info['altura'])
    meio = (lugares[0][3] + lugares[-1][3]) / 2
    for nome, rotulo, yaw, q in lugares: objeto(nome, rotulo, (q - meio, 0, 0), yaw)
    if extras: gente(lugares[0][3] - meio - feitos[lugares[0][0]][1]['copa'] - passo * 0.4, 0.0)
    largura = lugares[-1][3] - lugares[0][3] + feitos[lugares[0][0]][1]['copa'] + feitos[lugares[-1][0]][1]['copa'] + passo
    alto = altura if altura is not None else maior * 0.45
    asp = tamanho[0] / tamanho[1]
    d = dist or max(maior * 1.25 / 2, largura / 2 / asp) / math.tan(math.radians(fov / 2)) + 1.5
    foto(arquivo, (0, max(1.7, alto * 0.75), -d), (0, alto, 0), fov, tamanho)


comFoto = 'semfoto' not in sys.argv


def pedido(padrao=''):
    args = [a for a in (sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []) if a != 'semfoto']
    return args or [a for a in padrao.split() if a]
