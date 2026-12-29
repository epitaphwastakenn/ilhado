from ABISMO_defesa import *
from ZM_molde import letras

menor_chanfro = [0.0105]
lados_eixo = (('e', 'd'), ('b', 'c'), ('t', 'f'))


def quina(self, x0, y0, z0, x1, y1, z1, cor, sem='', topo=None, ch=None, eixo=None):
    lo, hi = (min(x0, x1), min(y0, y1), min(z0, z1)), (max(x0, x1), max(y0, y1), max(z0, z1))
    tam = [hi[i] - lo[i] for i in range(3)]
    if eixo is None: eixo = max(range(3), key=lambda i: tam[i])
    u, v = (eixo + 1) % 3, (eixo + 2) % 3
    if ch is None: ch = min(0.016, max(0.004, 0.17 * min(tam[u], tam[v])))
    ch = min(ch, 0.42 * min(tam[u], tam[v]))
    if ch < menor_chanfro[0] or min(tam[u], tam[v]) < 0.038: ch = 0.0
    lados = (lados_eixo[v][0], lados_eixo[u][1], lados_eixo[v][1], lados_eixo[u][0])
    cantos = ((lo[u], lo[v]), (hi[u], lo[v]), (hi[u], hi[v]), (lo[u], hi[v]))
    pts, donos = [], []
    for i in range(4):
        antes, depois = lados[i - 1], lados[i]
        p, a, d = cantos[i], cantos[i - 1], cantos[(i + 1) % 4]
        if ch == 0.0 or antes in sem or depois in sem:
            pts.append(p)
            donos.append(depois)
            continue
        para = lambda q: (p[0] + (ch if q[0] > p[0] + 1e-9 else -ch if q[0] < p[0] - 1e-9 else 0), p[1] + (ch if q[1] > p[1] + 1e-9 else -ch if q[1] < p[1] - 1e-9 else 0))
        pts += [para(a), para(d)]
        donos += ['', depois]
    m, novo = self.stack[-1], self.bm.verts.new
    def ponto(q, t):
        c = [0, 0, 0]
        c[eixo], c[u], c[v] = t, q[0], q[1]
        return novo(m @ Vector(c))
    baixo, alto = [ponto(q, lo[eixo]) for q in pts], [ponto(q, hi[eixo]) for q in pts]
    n = len(pts)
    for i in range(n):
        if donos[i] and donos[i] in sem: continue
        f = self.bm.faces.new((baixo[i], baixo[(i + 1) % n], alto[(i + 1) % n], alto[i]))
        f.material_index = self.slot(topo if topo and donos[i] == 'c' else cor)
    for anel, letra in ((baixo[::-1], lados_eixo[eixo][0]), (alto, lados_eixo[eixo][1])):
        if letra in sem: continue
        self.bm.faces.new(anel).material_index = self.slot(topo if topo and letra == 'c' else cor)
    for q in baixo + alto:
        if not q.link_faces: self.bm.verts.remove(q)


def viga(self, a, c, w, h, cor, ch=None, giro=0.0, sem=''):
    a, c = Vector(a), Vector(c)
    d = c - a
    L = d.length
    if L < 1e-5: return
    d.normalize()
    lado = (Vector((0, 1, 0)) if abs(d.y) < 0.95 else Vector((0, 0, 1))).cross(d).normalized()
    alto = d.cross(lado)
    if giro:
        r = math.radians(giro)
        lado, alto = lado * math.cos(r) + alto * math.sin(r), alto * math.cos(r) - lado * math.sin(r)
    m = Matrix(((lado.x, alto.x, d.x, a.x), (lado.y, alto.y, d.y, a.y), (lado.z, alto.z, d.z, a.z), (0, 0, 0, 1)))
    with self.push(m): self.quina(-w / 2, -h / 2, 0, w / 2, h / 2, L, cor, sem, None, ch, 2)


def torneia(self, perfil, cor, n=8, c=(0, 0, 0), eixo='y', tampas=(True, True), liso=None, fase=0.5, volta=None):
    x, y, z = c
    faz = {'y': lambda r, h, t: (x + math.cos(t) * r, y + h, z + math.sin(t) * r), 'z': lambda r, h, t: (x + math.cos(t) * r, y + math.sin(t) * r, z + h), 'x': lambda r, h, t: (x + h, y + math.cos(t) * r, z + math.sin(t) * r)}[eixo]
    return self.rings([[faz(max(r, 0.0006), h, math.tau * (i + fase) / n) for i in range(n)] for r, h in perfil], cor, tampas, n >= 8 if liso is None else liso)


def cravo(self, x, y, z, r=0.012, sai=0.008, eixo='z', sinal=1, cor='MetalDark'):
    u, v = {'z': ((1, 0, 0), (0, 1, 0)), 'x': ((0, 1, 0), (0, 0, 1)), 'y': ((0, 0, 1), (1, 0, 0))}[eixo]
    c, u, v = Vector((x, y, z)), Vector(u) * r, Vector(v) * r
    ponta = c + Vector((eixo == 'x', eixo == 'y', eixo == 'z')) * sai * sinal
    p = [c + u, c + v, c - u, c - v]
    if sinal < 0: p.reverse()
    for i in range(4): self.tri(p[i], p[(i + 1) % 4], ponta, cor)


def argola(self, c, r, fio, cor, n=8, eixo='z', lados=3, a0=0.0, a1=360.0):
    faz = {'z': lambda a: (math.cos(a) * r, math.sin(a) * r, 0), 'x': lambda a: (0, math.cos(a) * r, math.sin(a) * r), 'y': lambda a: (math.cos(a) * r, 0, math.sin(a) * r)}[eixo]
    fim = abs(a1 - a0) >= 359.9
    pts = [Vector(c) + Vector(faz(math.radians(a0 + (a1 - a0) * i / n))) for i in range(n + (0 if fim else 1))]
    if not fim: return self.path(pts, fio, lados, cor, smooth=False)
    eixo_ = Vector(((1, 0, 0), (0, 1, 0), (0, 0, 1))['xyz'.index(eixo)])
    linhas = []
    for p in pts:
        fora = (p - Vector(c)).normalized()
        linhas.append([p + (fora * math.cos(math.tau * i / lados) + eixo_ * math.sin(math.tau * i / lados)) * fio for i in range(lados)])
    self.rings(linhas + [linhas[0]], cor, (False, False))


def chapa(self, pts, z0, z1, cor, lado=None, ch=0.0):
    pts = list(pts)
    if sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1])) < 0: pts.reverse()
    n = len(pts)
    m, novo = self.stack[-1], self.bm.verts.new
    frente = pts
    if ch > 0:
        cx, cy = sum(p[0] for p in pts) / n, sum(p[1] for p in pts) / n
        raio = max(math.hypot(p[0] - cx, p[1] - cy) for p in pts)
        f = 1 - ch / raio
        frente = [(cx + (p[0] - cx) * f, cy + (p[1] - cy) * f) for p in pts]
    tras = [novo(m @ Vector((p[0], p[1], z0))) for p in pts]
    meio = [novo(m @ Vector((p[0], p[1], z1 - ch))) for p in pts] if ch > 0 else None
    cara = [novo(m @ Vector((p[0], p[1], z1))) for p in frente]
    voltas = [tras, meio, cara] if meio else [tras, cara]
    for a, c in zip(voltas, voltas[1:]):
        for i in range(n): self.bm.faces.new((a[i], a[(i + 1) % n], c[(i + 1) % n], c[i])).material_index = self.slot(lado or cor)
    self.bm.faces.new(cara).material_index = self.slot(cor)
    self.bm.faces.new(tras[::-1]).material_index = self.slot(lado or cor)


Camada.quina, Camada.viga, Camada.torneia, Camada.cravo, Camada.argola, Camada.chapa = quina, viga, torneia, cravo, argola, chapa


def medida_texto(texto, h, grosso=0.012):
    _, _, w, _ = letras(texto, grosso)
    return w * h / 0.70


def escrita(b, texto, x, y, z, yaw=0, h=0.3, cor='EyeWhite', camada='d', largura=None, grosso=0.012, pitch=0):
    verts, faces, w, alto = letras(texto, grosso)
    s = h / 0.70
    if largura and w * s > largura: s = largura / w
    with b.frame(x, y, z, yaw, pitch):
        for lado, vira in ((('', -1),) if not getattr(b, 'espelhada', False) or camada not in ('k', 'd', 'm', 'g', 'mg') else (('N', -1), ('E', 1))):
            k = getattr(b, camada + lado)
            for f in faces: k.pol([(vira * (verts[i][0] - w / 2) * s, (verts[i][1] - 0.35) * s, 0) for i in f[::vira]], cor)


def alvenaria(k, a, c, y0, y1, fiada=0.27, pedra=(0.3, 0.62), cores=('CastleStone', 'StoneBlock', 'Concrete', 'CastleStoneDark'), seed=1, alto=0.028, livre=None):
    a, c = Vector((a[0], 0, a[1])), Vector((c[0], 0, c[1]))
    L = (c - a).length
    u = (c - a).normalized()
    fora = Vector((-u.z, 0, u.x))
    if fora.length < 0.5: return
    rng = random.Random(seed)
    m = max(1, round((y1 - y0) / fiada))
    ponto = lambda s, v, z: a + u * s + fora * z + Vector((0, v, 0))
    for r in range(m):
        v0, v1 = y0 + (y1 - y0) * r / m, y0 + (y1 - y0) * (r + 1) / m
        s = 0.0
        meia = r % 2
        while s < L - 0.01:
            w = rng.uniform(*pedra) * (0.55 if meia else 1.0)
            meia = 0
            e = L if L - s - w < pedra[0] * 0.6 else s + w
            if not (livre and livre((s + e) / 2, (v0 + v1) / 2)):
                g, f, z = 0.007, 0.016, alto * rng.uniform(0.75, 1.25)
                q = [ponto(s + g, v0 + g, 0), ponto(e - g, v0 + g, 0), ponto(e - g, v1 - g, 0), ponto(s + g, v1 - g, 0)]
                t = [ponto(s + g + f, v0 + g + f, z), ponto(e - g - f, v0 + g + f, z), ponto(e - g - f, v1 - g - f, z), ponto(s + g + f, v1 - g - f, z)]
                cor = rng.choice(cores)
                k.rings([q, t], cor, (False, True))
            s = e
