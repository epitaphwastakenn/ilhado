from OFICINA_mer_base import *
import OFICINA_mer_base as base
import ZM_molde

__all__ = ['Fina', 'fino', 'suaveFina', 'cantosFina', 'varreFina', 'malhaFina', 'laminaFina', 'prego', 'torneadaFina', 'almofadao', 'cortaFina', 'Pintura', 'tecidoFina', 'franjas', 'frisa', 'almofadaPorta', 'confereFina', 'bordaTapete', 'ferragemFina', 'cromado']
ferragemFina, cromado = 'SteelGrayDark', 'WinterShade'


class Fina(ZM_molde.Peca):
    def __init__(self):
        super().__init__()
        self.d = ZM_molde.Camada(self, 'd')
        self.pinturas = []

    def texto(self, txt, c, h, cor, **op):
        ZM_molde.finura[0] = 6 if h >= 0.1 else 3
        try: return super().texto(txt, c, h, cor, **op)
        finally: ZM_molde.finura[0] = 2


prontas = {}
camadasDe = {False: {'k': 'm', 'd': 'd', 'g': 'mg', 'v': 'mv', 'c': 'mc'}, True: {'k': 'k', 'd': 'd', 'g': 'g', 'v': 'v', 'c': 'c'}}


def fino(nome, w, d, h, texto='', onde='chao', centra=None, luz=None, familia='cidade', variantes=1, fora=False, solido='caixa', brilho=None, **op):
    eixos = centra if centra is not None else 'xyz' if solido == 'caixa' or solido is None else ''
    def guarda(faz):
        def desenhaFina(b, i=0, **variacao):
            chave = (nome, i, tuple(sorted((n, str(v)) for n, v in variacao.items())))
            if chave not in prontas:
                antes = len(Kit.solids)
                p = Fina()
                faz(p, random.Random(i * 7919 + sum(ord(c) * (q + 3) for q, c in enumerate(nome))), i, **variacao)
                for q in p.pinturas: q.seca()
                del Kit.solids[antes:]
                camadas = [getattr(p, t) for t in 'kdgvc']
                pts = [v.co for em in camadas for v in em.bm.verts if v.link_faces]
                lo, hi = [min(q[j] for q in pts) for j in range(3)], [max(q[j] for q in pts) for j in range(3)]
                anda = Vector((-(lo[0] + hi[0]) / 2 if 'x' in eixos else 0, 0 if 'y' not in eixos else -hi[1] if onde == 'teto' else -lo[1], 0 if 'z' not in eixos else -lo[2] if onde == 'parede' else -(lo[2] + hi[2]) / 2))
                saida = {}
                for tag, em in zip('kdgvc', camadas):
                    if len(em.bm.faces):
                        for v in [v for v in em.bm.verts if not v.link_faces]: em.bm.verts.remove(v)
                        em.bm.verts.index_update()
                        saida[tag] = ([v.co + anda for v in em.bm.verts], [([v.index for v in f.verts], em.slots[f.material_index], f[em.liso]) for f in em.bm.faces])
                    em.bm.free()
                prontas[chave] = saida
            m = b.mat
            for tag, (verts, faces) in prontas[chave].items():
                kit = getattr(b, camadasDe[fora][tag])
                bm = kit.bm
                liso = bm.faces.layers.int.get('liso') or bm.faces.layers.int.new('liso')
                novos = [bm.verts.new(m @ v) for v in verts]
                for ids, cor, l in faces:
                    f = bm.faces.new([novos[q] for q in ids])
                    f.material_index = kit.slot(cor)
                    f[liso], f.smooth = l, bool(l & 1)
        if luz: base.chamas[nome] = luz
        kit = sys.modules.get('OFICINA_acervo_cidade_kit')
        if kit:
            kit.descricoes[nome] = texto
            if brilho: kit.brilhos[nome] = brilho
        acervo.pop(nome, None)
        peca(nome, w, d, h, onde=onde, familia=familia, variantes=variantes, solido=solido, **op)(desenhaFina)
        return faz
    return guarda


def suaveFina(pts, k=4, fechado=False):
    q = [Vector(v) for v in pts]
    n, saida = len(q), []
    for i in range(n if fechado else n - 1):
        a, b, c, d = (q[(i + e) % n] if fechado else q[min(n - 1, max(0, i + e))] for e in (-1, 0, 1, 2))
        for s in range(k):
            t = s / k
            saida.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return saida if fechado else saida + [q[-1]]


def cantosFina(w, h, r, n=1):
    r = min(r, w * 0.499, h * 0.499)
    return [(cu + math.cos(math.radians(a0 + 90 * q / n)) * r, cv + math.sin(math.radians(a0 + 90 * q / n)) * r) for cu, cv, a0 in ((w / 2 - r, h / 2 - r, 0), (-w / 2 + r, h / 2 - r, 90), (-w / 2 + r, -h / 2 + r, 180), (w / 2 - r, -h / 2 + r, 270)) for q in range(n + 1)]


def varreFina(p, pts, w, h, cor, lado=(1, 0, 0), r=None, escala=None, n=1, em='k', liso=False, fechado=False):
    q, lado = [Vector(v) for v in pts], Vector(lado)
    m, linhas = len(q), []
    for i in range(m):
        a, c = (q[i - 1], q[(i + 1) % m]) if fechado else (q[max(0, i - 1)], q[min(m - 1, i + 1)])
        t = (c - a).normalized()
        s = (lado - t * lado.dot(t)).normalized()
        o = t.cross(s)
        e = escala(i / max(1, m - 1)) if escala else 1.0
        ew, eh = e if hasattr(e, '__len__') else (e, e)
        linhas.append([q[i] + s * u + o * v for u, v in cantosFina(w * ew, h * eh, (min(w, h) * 0.22 if r is None else r) * min(ew, eh), n)])
    return p.laco(linhas, cor, liso, em) if fechado else p.aneis(linhas, cor, (True, True), liso, em)


def malhaFina(p, f, nu, nv, cor, esp=0.01, em='k', avesso=None, liso=True): return p.folha([[f(i / nu, j / nv) for j in range(nv + 1)] for i in range(nu + 1)], cor, esp, liso, em, avesso)


def laminaFina(p, contorno, esp, cor, monta, ch=0.004, em='k', liso=False):
    cu, cv = sum(q[0] for q in contorno) / len(contorno), sum(q[1] for q in contorno) / len(contorno)
    n = len(contorno)
    area = sum(contorno[i][0] * contorno[(i + 1) % n][1] - contorno[(i + 1) % n][0] * contorno[i][1] for i in range(n))
    dentro = []
    for i in range(n):
        a, b, c = Vector(contorno[i - 1]), Vector(contorno[i]), Vector(contorno[(i + 1) % n])
        u, w = (b - a).normalized(), (c - b).normalized()
        o = Vector((-(u.y + w.y), u.x + w.x))
        o = o.normalized() * (1 if area > 0 else -1) if o.length > 1e-6 else Vector((0, 0))
        dentro.append(tuple(b + o * ch))
    linhas = [[monta(u, v, t) for u, v in q] for q, t in ((dentro, 0), (contorno, ch), (contorno, esp - ch), (dentro, esp))]
    return p.aneis(linhas, cor, (True, True), liso, em)


def prego(p, x, y, z, r=0.006, cor='Brass', eixo='z', sai=0.004, n=6, em='d'):
    c = (x, y, z)
    p.torno([(r, 0), (r * 0.6, sai)], cor, n, c, eixo, em=em)


def torneadaFina(p, x, z, y0, y1, r, cor, incl=(0, 0), n=10, em='k', perfil=None):
    perfil = perfil or ((0.0, 0.62), (0.05, 0.75), (0.1, 0.6), (0.38, 1.0), (0.52, 0.78), (0.56, 1.05), (0.6, 0.72), (0.78, 0.98), (0.88, 0.8), (1.0, 0.9))
    linhas = [[(x + incl[0] * (1 - t) + math.cos(math.tau * k / n) * r * e, y0 + (y1 - y0) * t, z + incl[1] * (1 - t) + math.sin(math.tau * k / n) * r * e) for k in range(n)] for t, e in perfil]
    return p.aneis(linhas, cor, (True, True), True, em)


def almofadao(p, contorno, y, h, cor, vies=None, em='k', gordo=0.3, fio=0.006):
    cu, cv = sum(q[0] for q in contorno) / len(contorno), sum(q[1] for q in contorno) / len(contorno)
    linhas = []
    for t, f in ((0.0, 0.93), (0.12, 0.985), (0.4, 1.0), (0.7, 0.985), (0.9, 0.92), (1.0, 0.78), (1.0 + gordo * 0.35, 0.45)): linhas.append([(cu + (u - cu) * f, y + h * t, cv + (v - cv) * f) for u, v in contorno])
    p.aneis(linhas, cor, liso=True, em=em)
    if vies: p.cano([(cu + (u - cu) * 0.997, y + h * 0.42, cv + (v - cv) * 0.997) for u, v in contorno], fio, vies, 5, em='d', fechado=True)


def cortaFina(pol, x0, y0, x1, y1):
    for eixo, lim, sinal in ((0, x0, 1), (0, x1, -1), (1, y0, 1), (1, y1, -1)):
        novo = []
        for a, b in zip(pol, pol[1:] + pol[:1]):
            da, db = (a[eixo] - lim) * sinal, (b[eixo] - lim) * sinal
            if da >= 0: novo.append(a)
            if da * db < 0:
                t = da / (da - db)
                novo.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
        pol = novo
        if len(pol) < 3: return []
    limpo = []
    for q in pol:
        if not limpo or math.dist(q, limpo[-1]) > 1e-4: limpo.append(q)
    while len(limpo) > 1 and math.dist(limpo[0], limpo[-1]) < 1e-4: limpo.pop()
    return limpo if len(limpo) > 2 else []


class Pintura:
    def __init__(self, p, x0, y0, x1, y1, z, passo=0.0, em='k'):
        self.p, self.q, self.z, self.em, self.n, self.pilha = p, (x0, y0, x1, y1), z, em, 0, []
        self.w, self.h, self.m = x1 - x0, y1 - y0, p.camada(em).m.copy()
        p.pinturas.append(self)

    def sobe(self, n=1): self.n += n

    def pol(self, pts, cor, sobe=True):
        x0, y0, x1, y1 = self.q
        pts = cortaFina([(x0 + u * self.w, y0 + v * self.h) for u, v in pts], x0, y0, x1, y1)
        if not pts: return
        if sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(pts, pts[1:] + pts[:1])) < 0: pts = pts[::-1]
        self.pilha.append((self.n, len(self.pilha), pts, cor))
        if sobe: self.sobe()

    def seca(self):
        from mathutils.geometry import delaunay_2d_cdt
        camadas, verts, faces = sorted(self.pilha, key=lambda q: q[:2]), [], []
        for _, _, pts, _ in camadas:
            faces.append(list(range(len(verts), len(verts) + len(pts))))
            verts += [Vector(q) for q in pts]
        vs, _, fs, _, _, donos = delaunay_2d_cdt(verts, [], faces, 1, 2e-5, True)
        em = self.p.camada(self.em)
        novos, feitas = [em.bm.verts.new(self.m @ Vector((v.x, v.y, self.z))) for v in vs], []
        for ids, dono in zip(fs, donos):
            if not dono: continue
            a, b, c = (vs[k] for k in ids)
            giro = (b - a).cross(c - a)
            if abs(giro) < 1e-10: continue
            f = em.bm.faces.new([novos[k] for k in (ids if giro > 0 else ids[::-1])])
            f.material_index = em.slot(camadas[max(dono)][3])
            feitas.append(f)
        arestas = list(dict.fromkeys(e for f in feitas for e in f.edges))
        pontos = list(dict.fromkeys(v for f in feitas for v in f.verts))
        bmesh.ops.dissolve_limit(em.bm, angle_limit=0.005, use_dissolve_boundaries=False, verts=pontos, edges=arestas, delimit={'MATERIAL'})

    def ret(self, u0, v0, u1, v1, cor, sobe=True): self.pol([(u0, v0), (u1, v0), (u1, v1), (u0, v1)], cor, sobe)

    def faixas(self, v0, v1, cores):
        for i, c in enumerate(cores): self.ret(0, v0 + (v1 - v0) * i / len(cores), 1, v0 + (v1 - v0) * (i + 1) / len(cores), c, False)
        self.sobe()

    def bola(self, u, v, r, cor, n=18, achata=1.0, giro=0.0, sobe=True):
        k = self.w / self.h
        c, s = math.cos(giro), math.sin(giro)
        self.pol([(u + (math.cos(a) * r * c - math.sin(a) * r * achata * s), v + (math.cos(a) * r * s + math.sin(a) * r * achata * c) * k) for a in (math.tau * i / n for i in range(n))], cor, sobe)

    def onda(self, base_, pts, cor, sobe=True): self.pol([(0, base_)] + [(1, base_)] + list(reversed(pts)), cor, sobe)

    def traco(self, pts, larg, cor, sobe=True, fino=False):
        k, a, b, n = self.w / self.h, [], [], len(pts)
        for i, (u, v) in enumerate(pts):
            q, r = pts[max(0, i - 1)], pts[min(n - 1, i + 1)]
            dx, dy = (r[0] - q[0]) * self.w, (r[1] - q[1]) * self.h
            m = math.hypot(dx, dy) or 1
            l = larg / 2 * (1 - i / (n - 1) * 0.85 if fino else 1)
            a.append((u - dy / m * l, v + dx / m * l * k))
            b.append((u + dy / m * l, v - dx / m * l * k))
        for i in range(n - 1): self.pol([a[i], b[i], b[i + 1], a[i + 1]], cor, False)
        if sobe: self.sobe()


def tecidoFina(p, w, d, y, nx, nz, cor_, em='k'):
    grade, feito = [[cor_(i, j) for i in range(nx)] for j in range(nz)], set()
    em = p.camada(em)
    for j in range(nz):
        for i in range(nx):
            c = grade[j][i]
            if (i, j) in feito or c is None: continue
            a = i
            while a < nx and grade[j][a] == c and (a, j) not in feito: a += 1
            b = j + 1
            while b < nz and all(grade[b][q] == c and (q, b) not in feito for q in range(i, a)): b += 1
            feito.update((q, r) for q in range(i, a) for r in range(j, b))
            x0, x1, z0, z1 = -w / 2 + w * i / nx, -w / 2 + w * a / nx, -d / 2 + d * j / nz, -d / 2 + d * b / nz
            em.face([(x0, y, z1), (x1, y, z1), (x1, y, z0), (x0, y, z0)], c)


def franjas(p, w, d, cor, comp=0.05, n=40, seed=1, em='d', eixo='x'):
    rng = random.Random(seed)
    for s in (-1, 1):
        for i in range(n):
            v = -d / 2 + d * (i + 0.5) / n
            t, l, meia = rng.uniform(-0.3, 0.3) * d / n, comp * rng.uniform(0.85, 1.0), d / n * 0.3
            a = [(s * (w / 2 - 0.006), 0.012, v - meia), (s * (w / 2 - 0.006), 0.012, v + meia), (s * (w / 2 + l), 0.004, v + meia * 0.9 + t), (s * (w / 2 + l), 0.004, v - meia * 0.9 + t)]
            if eixo == 'z': a = [(q[2], q[1], q[0]) for q in a]
            topo = a if (Vector(a[1]) - Vector(a[0])).cross(Vector(a[2]) - Vector(a[0])).y > 0 else a[::-1]
            p.face(topo, cor, em)


def frisa(p, x0, y0, x1, y1, perfil, cores, em='k'):
    em = p.camada(em)
    pinta = cores if callable(cores) else lambda i, k: cores if isinstance(cores, str) else cores[i]
    volta = lambda r, z: [em.vert(q) for q in ((x0 + r, y0 + r, z), (x1 - r, y0 + r, z), (x1 - r, y1 - r, z), (x0 + r, y1 - r, z))]
    linhas, faces = [volta(r, z) for r, z in perfil], []
    for i in range(len(linhas) - 1):
        for k in range(4):
            f = em.bm.faces.new((linhas[i][k], linhas[i][(k + 1) % 4], linhas[i + 1][(k + 1) % 4], linhas[i + 1][k]))
            f.material_index = em.slot(pinta(i, k))
            faces.append(f)
    return faces


def almofadaPorta(p, x0, y0, x1, y1, z, alto, cor, chanfro=0.014, em='k'): return p.aneis([[(x0 + e, y0 + e, t), (x1 - e, y0 + e, t), (x1 - e, y1 - e, t), (x0 + e, y1 - e, t)] for e, t in ((0, z), (0, z + alto * 0.3), (chanfro, z + alto))], cor, (True, True), em=em)


def confereFina(nomes):
    for n in nomes:
        p = acervo[n]
        erros, t, tri = [], [0, 0, 0], []
        for s in range(p.variantes):
            comeca()
            b = bloco('peca')
            desenha(b, n, 0, 0, 0, 0, s)
            m = medida(b)
            lado = lambda i: 2 * max(abs(m[i]), abs(m[i + 3]))
            medidas = (lado(0), lado(2) if p.onde != 'parede' else m[5], -m[1] if p.onde == 'teto' else m[4])
            t = [max(a, c) for a, c in zip(t, medidas)]
            tri.append(b.triangulos())
        print('%-22s %.2f %.2f %.2f  mede %.3f %.3f %.3f  tri %s  %s' % (n, p.w, p.d, p.h, *t, tri, ' | '.join(e.replace(n + ': ', '').replace(n, '') for e in confere_peca(n)[:5])))


def bordaTapete(p, w, d, cor, y=0.021): p.aneis([[(sx * w / 2 * f, h, sz * d / 2 * f) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for f, h in ((1.0, 0), (1.0, y - 0.003), (0.999, y))], cor, (True, False))
