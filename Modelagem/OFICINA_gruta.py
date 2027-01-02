from OFICINA_rocha import *
from OFICINA_natureza import *

umida = ('RockDark', 'SlateRock', 'SlateDark')
humus = ('AshBark', 'AshBark')
casca_raiz = ('TreantBark', 'Soil')


def perto_da_linha(pts, x, z):
    melhor = (1e9, 0.0)
    total = 0.0
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        dx, dz = x1 - x0, z1 - z0
        L = math.hypot(dx, dz)
        t = min(1.0, max(0.0, ((x - x0) * dx + (z - z0) * dz) / (L * L)))
        d = math.hypot(x - x0 - dx * t, z - z0 - dz * t)
        if d < melhor[0]: melhor = (d, total + t * L)
        total += L
    return melhor[0], melhor[1], total


class PeleVerde(Pele):
    def dentro(self, p, rumo):
        if self.sinal < 0: return rumo
        r, alto = min(self.raio[0], (self.x1 - self.x0) * 0.45, (self.z1 - self.z0) * 0.45), self.y1 - self.raio[1]
        nucleo = Vector((min(max(p.x, self.x0 + r), self.x1 - r), min(p.y, alto), min(max(p.z, self.z0 + r), self.z1 - r)))
        return (nucleo - p).normalized() if p.y > alto and (nucleo - p).length > 0.1 else rumo

    def cor(self, meio, n, rng):
        v = manchado(meio, self.semente)
        alto = suave((meio.y - self.y0 - 1.2) / 2.4)
        if ruido(meio.x * 0.15 + self.semente, meio.y * 0.17, meio.z * 0.15) + 0.14 * alto > 0.2: return 'MossRock'
        return self.tons[1] if v > 0.2 else self.tons[0]


class PeleDaFachada(PeleVerde):
    def cor(self, meio, n, rng):
        desce = 0.9 + 2.2 * max(0.0, ruido(meio.x * 0.22 + 3.0, 0.4, self.semente) + 0.35) + 0.7 * ruido(meio.x * 0.9, 1.4, self.semente)
        return 'MossRock' if self.topo(meio.x) - meio.y < desce else self.tons[1] if manchado(meio, self.semente) > 0.2 else self.tons[0]


class Morro:
    def __init__(self, cx, cz, raio, alto, frente, ganho, puxa=0.75, semente=1, furos=(), leitos=(), aba=0.5):
        self.cx, self.cz, self.raio, self.alto, self.frente, self.ganho, self.puxa, self.semente, self.furos, self.leitos, self.aba = cx, cz, raio, alto, frente, ganho, puxa, semente, furos, leitos, aba

    def dist(self, x, z):
        dx, dz = x - self.cx, z - self.cz
        if dz > 0: dz *= self.puxa
        r = math.hypot(dx, dz)
        a = math.atan2(dx, dz)
        return r / (self.raio * (1 - 0.02 * (1 + ruido(math.cos(a) * 1.9 + self.semente, math.sin(a) * 1.9, 0.3)))), a

    def altura(self, x, z):
        d, a = self.dist(x, z)
        if d >= 1: return 0.0
        g = self.ganho(math.degrees(a) % 360) if callable(self.ganho) else self.ganho
        k = suave((1 - d) * g)
        h = self.alto * k + k * (0.7 * ruido(x * 0.12 + self.semente, z * 0.12, 1.7) + 0.3 * ruido(x * 0.33, z * 0.33, self.semente))
        for pts, larg, fundo in self.leitos:
            e, _, _ = perto_da_linha(pts, x, z)
            h -= fundo * (1 - suave((e - larg / 2) / 0.9))
        return max(0.0, h)

    def beira(self, x, z):
        d, _ = self.dist(x, z)
        px, pz = self.cx + (x - self.cx) / d, self.cz + (z - self.cz) / d
        return px, pz

    def desenha(self, o, nome='morro', passo=1.2, cor='MeadowGrass'):
        def faz():
            b, rng = bloco(nome), random.Random(self.semente)
            R, f = self.raio, self.frente + self.aba
            lx = linhas([v for q in self.furos for v in q[:2]], self.cx - R - 0.3, self.cx + R + 0.3, passo)
            lz = linhas([v for q in self.furos for v in q[2:]] + [self.frente], self.cz - R - 0.3, f, passo)
            presos_x, presos_z = {round(v, 3) for q in self.furos for v in q[:2]}, {round(v, 3) for q in self.furos for v in q[2:]} | {round(self.frente, 3), round(f, 3)}
            dentro, v = {}, {}
            for i, x in enumerate(lx):
                for j, z in enumerate(lz):
                    solto_x, solto_z = round(x, 3) not in presos_x and 0 < i < len(lx) - 1, round(z, 3) not in presos_z and 0 < j < len(lz) - 1
                    if not (solto_x and solto_z): px, pz = x, z
                    else: px, pz = x + rng.uniform(-0.2, 0.2) * passo, z + rng.uniform(-0.2, 0.2) * passo
                    d = self.dist(px, pz)[0]
                    dentro[i, j] = d < 0.985
                    if d >= 0.985:
                        px, pz = self.beira(px, pz)
                        pz = min(pz, f)
                        v[i, j] = Vector((px, -0.28, pz))
                    else: v[i, j] = Vector((px, max(-0.12, self.altura(px, min(pz, self.frente + 0.2)) - 0.12 * suave((d - 0.8) / 0.18) - (0.32 if pz > self.frente + 0.3 else 0.0)), pz))
            bordas = {}
            for i in range(len(lx) - 1):
                for j in range(len(lz) - 1):
                    mx, mz = (lx[i] + lx[i + 1]) / 2, (lz[j] + lz[j + 1]) / 2
                    if any(x0 < mx < x1 and z0 < mz < z1 for x0, x1, z0, z1 in self.furos): continue
                    c = ((i, j), (i, j + 1), (i + 1, j + 1), (i + 1, j))
                    for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))):
                        q = [c[a] for a in t]
                        if not any(dentro[a] for a in q): continue
                        p = [v[a] for a in q]
                        if (p[1] - p[0]).cross(p[2] - p[0]).y < 1e-3: continue
                        b.t.tri(*p, cor)
                        for a, d in zip(q, q[1:] + q[:1]): bordas[(a, d)] = 1
            for (a, d) in list(bordas):
                if (d, a) in bordas: continue
                p, q = v[a], v[d]
                if any(x0 - 0.01 <= w.x <= x1 + 0.01 and z0 - 0.01 <= w.z <= z1 + 0.01 for x0, x1, z0, z1 in self.furos for w in (p.lerp(q, 0.5),)): continue
                fora = Vector((p.x + q.x - 2 * self.cx, 0, p.z + q.z - 2 * self.cz)).normalized() * 0.12
                desce = 0.55 if min(p.z, q.z) > self.frente + 0.1 and max(p.y, q.y) > 0.3 else 1.4
                if desce < 1: fora = Vector((0, 0, -0.45))
                b.t.quad(q, p, p + fora - Vector((0, desce, 0)), q + fora - Vector((0, desce, 0)), cor)
        o.depois.append(faz)

    def confere(self, o, folga=0.12):
        for c in o.corpos:
            for s in c.salas.values():
                topo = s.y + s.h + s.op['cobre']
                if topo < 0: continue
                x0, x1, z0, z1 = s.caixa
                for x in np.linspace(x0 - c.te, x1 + c.te, 9):
                    for z in np.linspace(z0 - c.te, z1 + c.te, 9):
                        if z > self.frente or any(a - 0.4 < x < d + 0.4 and e - 0.4 < z < g + 0.4 for a, d, e, g in self.furos): continue
                        if self.altura(x, z) < topo + folga: return o.erro('MORRO BAIXO: o teto de', s.nome, 'sai do morro em (%.1f %.1f): teto %.2f, morro %.2f' % (x, z, topo, self.altura(x, z)))


def confere_cova(o, morro, passo=2.5, meio=(0.0, 0.0)):
    def bloco_(q, x, z):
        cx, cz, hx, hz, fundo, borda, yaw = q
        g = math.radians(yaw)
        u, v = (x - cx) * math.cos(g) - (z - cz) * math.sin(g), (x - cx) * math.sin(g) + (z - cz) * math.cos(g)
        d = math.hypot(max(0, abs(u) - hx), max(0, abs(v) - hz))
        t = min(1.0, max(0.0, d / max(borda, 0.1)))
        return fundo * (1 - t * t * (3 - 2 * t))
    X, Z = np.meshgrid(np.arange(-26, 26.01, 0.25) + meio[0], np.arange(-26, 26.01, 0.25) + meio[1], indexing='ij')
    rng = random.Random(4)
    ruins = {}
    for giro_ in range(0, 90, 9):
        a, ox, oz = math.radians(giro_), rng.uniform(0, passo), rng.uniform(0, passo)
        n = 20 + math.ceil(math.hypot(*meio) / passo)
        nos = np.zeros((2 * n + 2, 2 * n + 2))
        for i in range(-n, n + 2):
            for j in range(-n, n + 2):
                gx, gz = i * passo + ox, j * passo + oz
                x, z = gx * math.cos(a) - gz * math.sin(a), gx * math.sin(a) + gz * math.cos(a)
                nos[i + n, j + n] = min([0.0] + [bloco_(q, x, z) for q in o.covas])
        U, V = (X * math.cos(a) + Z * math.sin(a) - ox) / passo + n, (-X * math.sin(a) + Z * math.cos(a) - oz) / passo + n
        i, j = np.floor(U).astype(int), np.floor(V).astype(int)
        u, v = U - i, V - j
        Y = np.where(u >= v, nos[i, j] + u * (nos[i + 1, j] - nos[i, j]) + v * (nos[i + 1, j + 1] - nos[i + 1, j]), nos[i, j] + v * (nos[i, j + 1] - nos[i, j]) + u * (nos[i + 1, j + 1] - nos[i, j + 1]))
        for x, z, y in zip(X.ravel(), Z.ravel(), Y.ravel()):
            if y < -0.03 and (morro.dist(x, z)[0] > 0.985 or z > morro.frente - 0.1):
                if y < ruins.get('COVA APARECE (15)', (0,))[0]: ruins['COVA APARECE (15)'] = (y, x, z, 'o terreno afunda %.2f m fora do morro' % -y)
            for c in o.corpos:
                if not any(s.y < -0.5 for s in c.salas.values()): continue
                p = c.volta @ Vector((x, 0, z))
                for s in c.salas.values():
                    x0, x1, z0, z1 = s.caixa
                    if s.y < -0.5 and x0 + 0.1 < p.x < x1 - 0.1 and z0 + 0.1 < p.z < z1 - 0.1 and y > s.y - 0.5:
                        if s.nome not in ruins or ruins[s.nome][0] < y: ruins[s.nome] = (y, x, z, 'terreno do mundo dentro de %s, em y %.2f' % (s.nome, y))
    for k, (y, x, z, texto) in ruins.items(): o.erro(k if k.startswith('COVA') else 'TERRENO DENTRO DA SALA (13)', '(%.1f %.1f)' % (x, z), texto)


def cova_das_salas(o, c, fundo=-40.0, margem=0.95):
    for s in c.salas.values():
        if s.y > -0.5: continue
        x0, x1, z0, z1 = s.caixa
        meio = c.mundo((x0 + x1) / 2, 0, (z0 + z1) / 2)
        o.cova(meio[0], meio[2], (x1 - x0) / 2 + margem, (z1 - z0) / 2 + margem, fundo, 0.12, c.yaw)


def paredao(o, x0, x1, z, topo, bocas, semente=1, passo=0.62, nome='paredao', joelho=3.9, tons=umida):
    def faz():
        caixa = (x0, x1, -0.6, joelho + 4.0, z - 3.0, z)
        p = PeleDaFachada(caixa, (0.6, 0.6), 0.3, 0.3, 0.2, passo, -1, semente, tons)
        p.topo = topo
        for u, y in bocas: p.bocas.append((True, u, y, (z - 0.01, z + 0.01)))
        U = linhas([q for u, _ in bocas for q in u], x0, x1, passo)
        V = linhas([q for _, y in bocas for q in y], -0.6, joelho + 4.0, passo)
        rng = random.Random(semente)
        g = {}

        def pt(i, j):
            if (i, j) in g: return g[i, j]
            x, y = U[i], V[j]
            alto = max(0.02, topo(x)) - 0.3
            real = y if y <= joelho else joelho + (y - joelho) * max(0.0, alto - joelho) / 4.0
            real = min(real, alto)
            perto = min([9.0] + [math.hypot(max(0, u0 - x, x - u1), max(0, y0 - y, y - y1)) for (u0, u1), (y0, y1) in bocas])
            m = suave(perto / 1.0)
            sai = (0.18 + 0.55 * max(0.0, onda((x, real, 0), 0.32, semente) + 0.35) + 0.3 * onda((x, real, 0), 1.0, semente + 3)) * m + 0.03 + 0.09 * (1 - m)
            sai = max(0.03, sai) * suave((alto - real) / 0.5 + 0.35)
            q = Vector((x, real, z + sai)) + p.desvia((x, y, z))
            if 0 < i < len(U) - 1 and real < alto - 0.05 and perto > 0.4: q += Vector((rng.uniform(-0.14, 0.14), rng.uniform(-0.14, 0.14), 0))
            g[i, j] = q
            return q
        k = bloco(nome).k
        for i in range(len(U) - 1):
            for j in range(len(V) - 1):
                mx, my = (U[i] + U[i + 1]) / 2, (V[j] + V[j + 1]) / 2
                if any(u0 < mx < u1 and y0 < my < y1 for (u0, u1), (y0, y1) in bocas): continue
                p.quatro(k, [pt(i, j), pt(i + 1, j), pt(i + 1, j + 1), pt(i, j + 1)], Vector((0, 0, 1)), rng, (i + j) % 2)
        b = bloco(nome)
        cortes = sorted([x0, x1] + [q for u, _ in bocas for q in u])
        for a, d in zip(cortes, cortes[1:]):
            n = max(1, round((d - a) / 1.6))
            for i in range(n):
                p0, p1 = a + (d - a) * i / n, a + (d - a) * (i + 1) / n
                boca = next((y for u, y in bocas if u[0] <= (p0 + p1) / 2 <= u[1]), None)
                base = boca[1] if boca else -0.6
                t0, t1 = topo(p0) - 0.1, topo(p1) - 0.1
                if max(t0, t1) < base + 0.2: continue
                b.casco([(q, y, w) for q, t in ((p0, t0), (p1, t1)) for y in (base, max(base + 0.05, t)) for w in (z - 0.35, z + 0.2)])
    o.depois.append(faz)


def penedo(b, centro, raios, semente, yaw=0, tons=('RockMid', 'RockMid'), n=26, musgo=0.6, solido=True):
    pts = [Vector((p.x, centro[1] - raios[1] if p.y < centro[1] - raios[1] * 0.12 else p.y, p.z)) for p in nuvem(centro, raios, semente, n, (yaw, 0, 0), 0.1)]
    vs, faces = casca_convexa(pts)
    c = sum(vs, Vector()) / len(vs)
    topo = max(v.y for v in vs)
    for q in faces:
        for i in range(1, len(q) - 1):
            a, d, e = vs[q[0]], vs[q[i]], vs[q[i + 1]]
            m = (d - a).cross(e - a)
            if m.length < 1e-7: continue
            m.normalize()
            if m.dot((a + d + e) / 3 - c) < 0: a, d, e, m = a, e, d, -m
            b.k.tri(a, d, e, 'MossRock' if m.y > musgo or m.y > 0.2 and (a.y + d.y + e.y) / 3 > topo - raios[1] * 0.35 else tons[0])
    if solido: b.casco(vs)


def ladeira(o, s, eixo, a0, a1, b0, b1, ya, yb, semente=1, solo=humus, raizes=1.15, pe=None, nome=None):
    c, sinal = s.c, 1 if a1 > a0 else -1
    comp, dy = abs(a1 - a0), yb - ya
    n = max(2, math.ceil(abs(dy) / 0.2))
    base = s.y if pe is None else pe
    for i in range(n):
        p, q = a0 + sinal * comp * i / n, a0 + sinal * comp * (i + 1) / n
        topo = min(ya + dy * i / n, ya + dy * (i + 1) / n) - 0.03
        if topo < base + 0.02: continue
        u0, u1 = sorted((p, q))
        c.solido(*((u0, u1, b0, b1) if eixo == 'x' else (b0, b1, u0, u1)), base, topo, solo[0])
    nivel = lambda a: ya + dy * min(1.0, max(0.0, (a - a0) / (a1 - a0)))
    por = lambda a, y, w: Vector((a, y, w)) if eixo == 'x' else Vector((w, y, a))

    def faz():
        b, rng = bloco(nome or s.bloco), random.Random(semente * 7 + 1)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            A, W = linhas((), 0, comp + 0.3, 0.55), linhas((), b0 - 0.02, b1 + 0.02, 0.6)
            g = {}
            for i, t in enumerate(A):
                for j, w in enumerate(W):
                    a = a0 + sinal * (t - 0.15)
                    borda = i in (0, len(A) - 1)
                    beira_ = j in (0, len(W) - 1)
                    h = -0.02 if borda else 0.035 + 0.035 * onda((a, 0, w), 1.3, semente) + (0.05 if beira_ else 0)
                    g[i, j] = por(a + (0 if borda else rng.uniform(-0.12, 0.12)), nivel(a) + h, w + (0 if beira_ else rng.uniform(-0.12, 0.12)))
            for i in range(len(A) - 1):
                for j in range(len(W) - 1):
                    q = [g[i, j], g[i + 1, j], g[i + 1, j + 1], g[i, j + 1]]
                    for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))):
                        p = [q[k] for k in t]
                        if (p[1] - p[0]).cross(p[2] - p[0]).y < 0: p = [p[0], p[2], p[1]]
                        b.k.tri(*p, solo[manchado(sum(p, Vector()) / 3, semente + 4) > 0.14])
            m = max(2, round(comp / raizes))
            for i in range(m):
                a = a0 + sinal * comp * (i + 0.5) / m
                r = rng.uniform(0.055, 0.095)
                torto = rng.uniform(-0.3, 0.3)
                pts = [por(a + torto * (t - 0.5) * 2 + 0.12 * math.sin(t * 5 + i), nivel(a + torto * (t - 0.5) * 2) + 0.05 + 0.03 * math.sin(t * 9 + i), b0 - 0.1 + (b1 - b0 + 0.2) * t) for t in (0, 0.2, 0.4, 0.6, 0.8, 1.0)]
                b.d.path(pts, [r * 1.25, r, r * 0.8, r * 0.9, r * 0.75, r * 1.1], 6, casca_raiz[i % 2], (False, False), False)
            b.casco([por(a, y, w) for a, t in ((a0, ya), (a1, yb)) for y in (t + 0.02, min(ya, yb) - 0.5) for w in (b0, b1)])
    o.depois.append(faz)
    return nivel


def talude(o, s, linha, base, semente=1, passo=0.62, nome=None, tons=umida):
    c = s.c

    def faz():
        b, rng = bloco(nome or s.bloco), random.Random(semente)
        p = PeleVerde((-20, 20, base, base + 12, -20, 20), semente=semente, tons=tons)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            pts = []
            for (x0, z0, y0), (x1, z1, y1) in zip(linha, linha[1:]):
                n = max(1, round(math.hypot(x1 - x0, z1 - z0) / passo))
                L = math.hypot(x1 - x0, z1 - z0)
                fora = Vector(((z1 - z0) / L, 0, -(x1 - x0) / L))
                b.casco([(x + fora.x * w, y, z + fora.z * w) for x, z, y_ in ((x0, z0, y0), (x1, z1, y1)) for y in (base, max(base + 0.05, y_)) for w in (-0.15, 0.16)])
                for i in range(n): pts.append((Vector((x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n, z0 + (z1 - z0) * i / n)), fora))
            pts.append((Vector((linha[-1][0], linha[-1][2], linha[-1][1])), fora))
            alto = max(q[0].y for q in pts) - base
            m = max(2, round(alto / passo))
            g = []
            for i, (q, fora) in enumerate(pts):
                if 0 < i < len(pts) - 1: fora = (pts[i - 1][1] + pts[i + 1][1]).normalized()
                col = []
                for j in range(m + 1):
                    y = min(q.y, base + alto * j / m)
                    k = (q.y - y) / max(0.3, q.y - base)
                    sai = 0.12 + 0.2 * suave(k * 1.4) + 0.24 * onda((q.x, y, q.z), 0.7, semente) + 0.12 * onda((q.x, y, q.z), 1.9, semente + 2)
                    sai = max(0.04, sai) if y < q.y - 0.02 else -0.05
                    col.append(Vector((q.x, y + 0.03, q.z)) + fora * sai + (Vector((rng.uniform(-0.1, 0.1), rng.uniform(-0.12, 0.12), rng.uniform(-0.1, 0.1))) if 0 < j < m and y < q.y - 0.2 else Vector()))
                g.append((col, fora))
            for i in range(len(g) - 1):
                for j in range(m): p.quatro(b.k, [g[i][0][j], g[i + 1][0][j], g[i + 1][0][j + 1], g[i][0][j + 1]], g[i][1] + g[i + 1][1], rng, (i + j) % 2)
    o.depois.append(faz)


def beirada(o, s, linha, semente=1, alto=(0.32, 0.5), passo=0.72, menos=()):
    c = s.c

    def faz():
        b, rng, i = bloco(s.bloco), random.Random(semente), 0
        with b.frame(c.x, c.y0, c.z, c.yaw):
            for (x0, z0, y0), (x1, z1, y1) in zip(linha, linha[1:]):
                L, feito, marcas = math.hypot(x1 - x0, z1 - z0), 0.0, []
                while feito < L - 0.3:
                    w = min(passo * rng.uniform(0.75, 1.7), L - feito)
                    marcas.append(((feito + w / 2) / L, w))
                    feito += w * 0.92
                for t, larga in marcas:
                    x, y, z = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, z0 + (z1 - z0) * t
                    if any(a < x < d and e < z < f for a, d, e, f in menos): continue
                    i += 1
                    h = rng.uniform(*alto)
                    penedo(b, (x, y + h * 0.35, z), (larga * 0.6, h * rng.uniform(0.6, 0.95), rng.uniform(0.24, 0.32)), semente * 50 + i, math.degrees(math.atan2(x1 - x0, z1 - z0)) - 90 + rng.uniform(-12, 12), ('RockDark',), 14, 0.55)
    o.depois.append(faz)


def raiz_grossa(b, pts, r=0.16, ponta=0.35, semente=1, fios=3, musgo=0.4, solido=False, camada='k'):
    rng = random.Random(semente)
    pts = [Vector(p) for p in pts]
    n = max(6, 3 * (len(pts) - 1))
    curva_ = []
    for i in range(n + 1):
        t = i / n * (len(pts) - 1)
        k = min(int(t), len(pts) - 2)
        u = t - k
        p0, p1, p2, p3 = pts[max(0, k - 1)], pts[k], pts[k + 1], pts[min(len(pts) - 1, k + 2)]
        curva_.append(0.5 * (2 * p1 + (p2 - p0) * u + (2 * p0 - 5 * p1 + 4 * p2 - p3) * u * u + (3 * p1 - p0 - 3 * p2 + p3) * u ** 3))
    raios = [r * (1 - (1 - ponta) * i / n) * rng.uniform(0.88, 1.14) for i in range(n + 1)]
    getattr(b, camada).path(curva_, raios, 7, lambda i, k: ('TreantBark', 'Soil', 'TreantBark')[(k + semente) % 3], (True, True), False)
    for q in range(fios):
        i = rng.randrange(1, n)
        p, a = curva_[i], rng.uniform(0, math.tau)
        d = Vector((math.cos(a) * 0.5, -rng.uniform(0.5, 1.0), math.sin(a) * 0.5)) * rng.uniform(0.5, 1.1)
        b.d.path([p, p + d * 0.45 + Vector((0.06, 0, -0.05)), p + d], [raios[i] * 0.42, raios[i] * 0.26, 0.012], 5, 'Soil', (False, True), False)
    if solido:
        for i in range(0, n, 2):
            j = min(n, i + 2)
            b.casco([curva_[k] + Vector((x, y, z)) * raios[k] * 0.8 for k in (i, j) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)])
    return curva_


def ramo_lume(b, x, y, z, comp=0.7, n=3, semente=1, cor='TorchGlow', luz_=0.0, alcance=7.0):
    rng = random.Random(semente)
    for i in range(n):
        a = math.tau * i / n + rng.uniform(-0.4, 0.4)
        L = comp * rng.uniform(0.7, 1.15)
        p = Vector((x + math.cos(a) * 0.12, y, z + math.sin(a) * 0.12))
        q = p + Vector((math.cos(a) * 0.14, -L, math.sin(a) * 0.14))
        b.d.path([p, p.lerp(q, 0.5) + Vector((0.04, 0, 0.03)), q], [0.022, 0.016, 0.012], 5, 'Soil', (False, False), False)
        s = rng.uniform(0.085, 0.13)
        b.g.torneia([(0.02, 0.0), (s, -s * 0.9), (s * 0.92, -s * 1.7), (s * 0.35, -s * 2.4), (0.0, -s * 2.6)], cor, 7, tuple(q))
        for k in range(4):
            g = math.tau * k / 4 + i
            u, w = Vector((math.cos(g), 0, math.sin(g))), Vector((-math.sin(g), 0, math.cos(g)))
            t = [q + Vector((0, 0.03, 0)), q + u * s * 0.95 + w * s * 0.55 - Vector((0, s * 0.5, 0)), q + u * s * 1.35 - Vector((0, s * 1.35, 0)), q + u * s * 0.95 - w * s * 0.55 - Vector((0, s * 0.5, 0))]
            b.d.pol(t, 'JungleGrassDark')
            b.d.pol([v + u * 0.004 for v in t[::-1]], 'MossGreen')
    if luz_: luz(b, x, y - comp - 0.2, z, cor, alcance, luz_, 0.04, 0.5)


def ninho(b, x, y, z, r=1.0, ovos=5, semente=1, cor='OldBone', brilho=1):
    rng = random.Random(semente)
    for i in range(round(30 * r)):
        a, d = rng.uniform(0, math.tau), r * rng.uniform(0.82, 1.12)
        g, h = rng.uniform(0.3, 0.5) / r, rng.uniform(0.02, 0.3)
        pts = [(x + math.cos(a + g * (t - 0.5)) * d * (1 + 0.06 * math.sin(t * 6 + i)), y + h + 0.05 * math.sin(t * 5 + i), z + math.sin(a + g * (t - 0.5)) * d * (1 + 0.06 * math.sin(t * 6 + i))) for t in (0, 0.33, 0.66, 1)]
        b.d.path(pts, [0.03, 0.045, 0.04, 0.016], 5, ('DeadWood', 'TreantBark', 'BarkGray', 'HayDark')[i % 4], (True, True), False)
    b.d.torneia([(r * 1.16, 0.0), (r * 1.14, 0.17), (r * 0.98, 0.25), (r * 0.8, 0.12), (0.0, 0.05)], 'HayDark', 18, (x, y, z))
    for i in range(ovos):
        a, d = i * 2.4 + semente, r * 0.68 * math.sqrt((i + 0.25) / ovos)
        s = rng.uniform(0.17, 0.25)
        with b.frame(x + math.cos(a) * d, y + 0.05, z + math.sin(a) * d, rng.uniform(0, 360), rng.uniform(-16, 16)):
            perfil = [(0.0, 0.0), (s * 0.62, s * 0.18), (s * 0.95, s * 0.7), (s * 0.98, s * 1.15), (s * 0.72, s * 1.9), (s * 0.36, s * 2.35), (0.0, s * 2.5)]
            aceso = i < brilho
            (b.g if aceso else b.k).torneia(perfil, 'VenomLimeLight' if aceso else cor, 10, liso=True)
            for q in range(5):
                h, g = s * rng.uniform(0.5, 1.9), rng.uniform(0, math.tau)
                w = np.interp(h, [p[1] for p in perfil], [p[0] for p in perfil])
                b.d.blob((math.cos(g) * w * 0.97, h, math.sin(g) * w * 0.97), (0.035, 0.05, 0.035), 'VenomMoss' if aceso else 'BarkGray', 0)
    b.casco([(x + math.cos(math.tau * i / 8) * r * 0.9, h, z + math.sin(math.tau * i / 8) * r * 0.9) for i in range(8) for h in (y, y + 0.24)])


def teia_de_raizes(b, x0, x1, z0, z1, y, n=8, semente=1, r=0.11, desce=(0.5, 1.6)):
    rng = random.Random(semente)
    for i in range(n):
        lado = rng.random() < 0.5
        t0, t1 = rng.uniform(0.05, 0.95), rng.uniform(0.05, 0.95)
        a = (x0, z0 + (z1 - z0) * t0) if lado else (x0 + (x1 - x0) * t0, z0)
        c = (x1, z0 + (z1 - z0) * t1) if lado else (x0 + (x1 - x0) * t1, z1)
        cai = rng.uniform(0.05, 0.5)
        pts = [(a[0] + (c[0] - a[0]) * t + rng.uniform(-0.3, 0.3) * (0 < t < 1), y + 0.12 - cai * math.sin(math.pi * t) * rng.uniform(0.6, 1.2), a[1] + (c[1] - a[1]) * t + rng.uniform(-0.3, 0.3) * (0 < t < 1)) for t in (0, 0.25, 0.5, 0.75, 1)]
        cur = raiz_grossa(b, pts, r * rng.uniform(0.7, 1.4), 0.7, semente * 40 + i, 0, 0.35)
        for q in range(2):
            p = cur[rng.randrange(2, len(cur) - 2)]
            L = rng.uniform(*desce)
            b.d.path([p, p + Vector((0.08, -L * 0.5, 0.05)), p + Vector((-0.03, -L, 0.1))], [r * 0.45, r * 0.3, 0.012], 5, 'Soil', (False, True), False)


def ponte_de_raizes(o, s, a, c, w=1.8, arco_=0.35, semente=1, solido=True):
    corpo = s.c

    def faz():
        b, rng = bloco(s.bloco), random.Random(semente)
        with b.frame(corpo.x, corpo.y0, corpo.z, corpo.yaw):
            p, q = Vector(a), Vector(c)
            d = q - p
            plano = Vector((d.x, 0, d.z)).normalized()
            lado = Vector((plano.z, 0, -plano.x))
            em = lambda t, u, h=0.0: p + d * t + lado * u + Vector((0, h + arco_ * math.sin(math.pi * t), 0))
            for i in range(7):
                u = -w / 2 + w * (i + 0.5) / 7
                pts = [em(t, u + 0.13 * math.sin(t * 7 + i * 1.9), -0.17 + 0.05 * math.cos(t * 9 + i)) for t in (-0.08, 0.15, 0.38, 0.62, 0.85, 1.08)]
                raiz_grossa(b, pts, 0.16, 0.95, semente * 20 + i, 0, 0.3)
            n = round(d.length / 0.34)
            for i in range(n):
                t = (i + 0.5) / n
                b.d.path([em(t + rng.uniform(-0.02, 0.02), u, -0.045 + 0.02 * math.sin(u * 6 + i)) for u in (-w / 2 - 0.08, -w / 4, 0, w / 4, w / 2 + 0.08)], rng.uniform(0.045, 0.07), 5, casca_raiz[i % 2], (True, True), False)
            for s_ in (-1, 1):
                pts = [em(t, s_ * (w / 2 + 0.1), 0.05 + 0.92 * suave(min(t, 1 - t) * 5 + 0.12)) for t in (0.0, 0.12, 0.3, 0.5, 0.7, 0.88, 1.0)]
                raiz_grossa(b, pts, 0.075, 0.9, semente * 30 + s_, 2, 0.4)
                for i in range(1, 7):
                    t = i / 7
                    b.d.path([em(t, s_ * (w / 2 - 0.02), -0.12), em(t + 0.02, s_ * (w / 2 + 0.13), 0.45), em(t, s_ * (w / 2 + 0.1), 0.05 + 0.92 * suave(min(t, 1 - t) * 5 + 0.12))], [0.05, 0.035, 0.03], 5, 'Soil', (False, False), False)
            for i in range(6):
                t0, t1 = i / 6, (i + 1) / 6
                b.casco([em(t, u, h) for t in (t0, t1) for u in (-w / 2 - 0.05, w / 2 + 0.05) for h in (-0.3, 0.0)])
                if solido:
                    for s_ in (-1, 1): b.casco([em(t, s_ * u, h) for t in (t0, t1) for u in (w / 2 + 0.04, w / 2 + 0.16) for h in (-0.1, 0.9)])
    o.depois.append(faz)


def poca_viva(o, c, forma, y, fundo, x0, x1, z0, faixas=8, cor='LumeTeal', leito=('SlateDark', 'RockDark'), semente=1, nome='lago', nivel=-0.1, abre=()):
    L = (x1 - x0) / faixas
    fim = lambda x: forma(min(x1 - 0.05, max(x0 + 0.05, x)))
    tiras = []
    for i in range(faixas):
        a, d = x0 + L * i, x0 + L * (i + 1)
        z1 = fim((a + d) / 2)
        piso_z0 = next((q for p, r, q in abre if p <= (a + d) / 2 <= r), z0)
        tiras.append((a, d, piso_z0, z1))
        c.vazio(a, d, piso_z0, z1, y - fundo, y + 0.02)

    def faz():
        b, rng = bloco(nome), random.Random(semente)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            def rampa_(pts_alto, pts_baixo):
                b.casco([(x, h, z) for x, z in pts_alto for h in (y - fundo - 0.1, y - 0.005)] + [(x, y - fundo + 0.005, z) for x, z in pts_baixo])
            for i, (a, d, w0, w1) in enumerate(tiras):
                rampa_([(a, w1 + 0.02), (d, w1 + 0.02)], [(a, w1 - 1.0), (d, w1 - 1.0)])
                if i == 0: rampa_([(a - 0.02, w0), (a - 0.02, w1)], [(a + 1.0, w0), (a + 1.0, w1)])
                if i == faixas - 1: rampa_([(d + 0.02, w0), (d + 0.02, w1)], [(d - 1.0, w0), (d - 1.0, w1)])
                if w0 == z0: rampa_([(a, w0 - 0.02), (d, w0 - 0.02)], [(a, w0 + 0.7), (d, w0 + 0.7)])
            n = 40
            linha = []
            for i in range(n + 1):
                x = x0 + (x1 - x0) * i / n
                linha.append((x, fim(x)))
            volta_ = [(x0 - 0.05, z0)] + [(x, z + 0.0) for x, z in linha] + [(x1 + 0.05, z0)]
            for i in range(len(volta_) - 1):
                (xa, za), (xb, zb) = volta_[i], volta_[i + 1]
                m = Vector(((x0 + x1) / 2, 0, (z0 + max(z for _, z in linha)) / 2 - 0.4))
                pa, pb = Vector((xa, 0, za)), Vector((xb, 0, zb))
                if (pb - pa).length < 0.02: continue
                da, db = (m - pa).normalized(), (m - pb).normalized()
                faixa_ = [(-0.35, 0.03), (0.12, 0.012), (0.55, -fundo * 0.55), (1.15, -fundo + 0.02)]
                for (r0, h0), (r1, h1) in zip(faixa_, faixa_[1:]):
                    q = [pa + da * r0 + Vector((0, y + h0, 0)), pb + db * r0 + Vector((0, y + h0, 0)), pb + db * r1 + Vector((0, y + h1, 0)), pa + da * r1 + Vector((0, y + h1, 0))]
                    if (q[1] - q[0]).cross(q[2] - q[0]).y < 0: q = q[::-1]
                    b.k.quad(*q, leito[0] if h1 < -0.1 else 'Mud')
            agua_ = [(x0 - 0.05, z0 - 0.05)] + linha + [(x1 + 0.05, z0 - 0.05)]
            b.a.pol([(x, y + nivel, z) for x, z in (agua_ if giro_pol(agua_) < 0 else agua_[::-1])], cor)
            for i in range(len(linha)):
                x, z = linha[i]
                if rng.random() < 0.6: penedo(b, (x + rng.uniform(-0.1, 0.1), y + 0.02, z + rng.uniform(0.0, 0.3)), (rng.uniform(0.16, 0.34), rng.uniform(0.1, 0.2), rng.uniform(0.16, 0.3)), semente * 90 + i, rng.uniform(0, 90), ('RockDark',), 12, 0.5, False)
    o.depois.append(faz)


def correnteza(b, lin, niveis, w):
    for i in range(len(lin) - 1):
        j = i + 1
        rumo = (lin[j] - lin[i]).normalized()
        yaw, L, m = math.degrees(math.atan2(rumo.x, rumo.z)), (lin[j] - lin[i]).length, (lin[i] + lin[j]) / 2
        b.marca('queda', 'corre', lin[i].x - rumo.x * 0.1, niveis[i] + 0.02, lin[i].z - rumo.z * 0.1, yaw, w[i] * 1.8, 0, L + 0.2)
        tanque(b, m.x, (niveis[i] + niveis[j]) / 2, m.z, w[i], L / 2, 0.2, yaw, False)


def riacho(o, morro, pts, larg, semente=1, nome='riacho', cor='LumeTeal', fundo=0.2, pedras=True):
    def faz():
        b, rng = bloco(nome), random.Random(semente)
        lin, total = [], sum(math.dist(p, q) for p, q in zip(pts, pts[1:]))
        n = max(4, round(total / 0.5))
        for i in range(n + 1):
            alvo, feito = total * i / n, 0.0
            for p, q in zip(pts, pts[1:]):
                L = math.dist(p, q)
                if alvo <= feito + L + 1e-6:
                    t = (alvo - feito) / L
                    lin.append(Vector((p[0] + (q[0] - p[0]) * t, 0, p[1] + (q[1] - p[1]) * t)))
                    break
                feito += L
        n = len(lin) - 1
        niveis, antes = [], 1e9
        for q in lin:
            antes = min(antes - 0.004, morro.altura(q.x, q.z) + fundo * 0.55)
            niveis.append(antes)
        lados = []
        for i, q in enumerate(lin):
            d = (lin[min(n, i + 1)] - lin[max(0, i - 1)]).normalized()
            lados.append(Vector((d.z, 0, -d.x)))
        w = [larg / 2 * (1 + 0.18 * math.sin(i * 1.3 + semente)) for i in range(n + 1)]
        for i in range(n):
            q = [lin[k] + lados[k] * (s * (w[k] + 0.12)) + Vector((0, niveis[k], 0)) for k, s in ((i, -1), (i + 1, -1), (i + 1, 1), (i, 1))]
            if (q[1] - q[0]).cross(q[2] - q[0]).y < 0: q = q[::-1]
            b.a.quad(*q, cor)
        correnteza(b, lin, niveis, w)
        for i in range(n + 1):
            for s in (-1, 1):
                if not pedras or rng.random() < 0.12: continue
                q = lin[i] + lados[i] * s * (w[i] + rng.uniform(0.12, 0.3))
                r = rng.uniform(0.16, 0.34)
                penedo(b, (q.x, niveis[i] - 0.02, q.z), (r * 1.2, r * 0.7, r), semente * 60 + i * 2 + (s > 0), rng.uniform(0, 90), ('RockMid',), 12, 0.6, False)
        return niveis
    o.depois.append(faz)
    return faz


def raiz_de_parede(b, x, z, lado, alto, chao, r=0.24, semente=1, anda=0.8, sai=0.26, dedos=3, piso=None):
    eixo, sinal = lados_ret[lado]
    rng = random.Random(semente)
    por = lambda u, y, w: (x + u, y, z - sinal * w) if eixo else (x - sinal * w, y, z + u)
    n = max(5, round((alto - chao) / 1.0))
    pts = [por(rng.uniform(-0.2, 0.2), alto + 0.5, 1.1), por(0, alto - 0.05, 0.62)]
    for i in range(1, n):
        t = i / n
        pts.append(por(anda * (0.5 * math.sin(t * 5.1 + semente) + 0.35 * math.sin(t * 11 + semente * 2)), alto - (alto - chao) * t, sai + 0.1 * math.sin(t * 9 + semente)))
    fim = pts[-1]
    base = (anda * 0.5 * math.sin(5.1 + semente))
    def no_chao(u, h, w):
        q = por(u, 0, w)
        return (q[0], (piso(q[0], q[2]) if piso else chao) + h, q[2])
    pts += [no_chao(base, 0.25, sai + 0.12), no_chao(base + 0.1, -0.12, sai + 0.5)]
    raiz_grossa(b, pts, r, 0.85, semente, max(3, n // 2), 0.45)
    for i in range(dedos):
        a = -0.9 + 1.8 * i / max(1, dedos - 1)
        raiz_grossa(b, [no_chao(base * 0.9, 0.75, sai + 0.05), no_chao(base + a * 0.35, 0.3, sai + 0.25), no_chao(base + a * 0.85, 0.05, sai + 0.55 + 0.1 * (i % 2)), no_chao(base + a * 1.3, -0.12, sai + 0.85)], r * 0.62, 0.3, semente * 7 + i, 0, 0.4)
    q = por(base, 0, sai)
    b.solido(q[0] - 0.22, chao, q[2] - 0.22, q[0] + 0.22, chao + 2.4, q[2] + 0.22)


def cogumelo(b, x, y, z, h=1.2, r=0.55, semente=1, cor='MushroomRed', pinta='MushroomCream', irmaos=2, solido=True):
    rng = random.Random(semente)
    for q in range(irmaos + 1):
        s = 1.0 if q == 0 else rng.uniform(0.35, 0.6)
        a = rng.uniform(0, math.tau)
        px, pz = x + (math.cos(a) * r * rng.uniform(0.8, 1.15) if q else 0), z + (math.sin(a) * r * rng.uniform(0.8, 1.15) if q else 0)
        H, R, tomba_ = h * s, r * s, rng.uniform(-9, 9)
        with b.frame(px, y - 0.03, pz, rng.uniform(0, 360), tomba_, rng.uniform(-7, 7)):
            b.k.torneia([(R * 0.34, 0.0), (R * 0.27, H * 0.12), (R * 0.19, H * 0.4), (R * 0.17, H * 0.62), (R * 0.22, H * 0.8)], 'MushroomCream', 10, liso=True)
            b.d.torneia([(R * 0.2, H * 0.6), (R * 0.36, H * 0.56), (R * 0.38, H * 0.53), (R * 0.2, H * 0.57)], 'FungusStem', 12)
            b.k.torneia([(R * 0.2, H * 0.78), (R * 0.88, H * 0.7), (R * 1.0, H * 0.71), (R * 1.0, H * 0.76), (R * 0.9, H * 0.88), (R * 0.68, H * 1.0), (R * 0.36, H * 1.09), (0.0, H * 1.12)], cor, 14, liso=True)
            for i in range(16):
                g = math.tau * i / 16
                u, w = Vector((math.cos(g), 0, math.sin(g))), Vector((-math.sin(g), 0, math.cos(g))) * 0.012
                p0, p1, p2 = u * R * 0.2 + Vector((0, H * 0.77, 0)), u * R * 0.93 + Vector((0, H * 0.695, 0)), u * R * 0.5 + Vector((0, H * 0.67, 0))
                b.d.tri(p0 + w, p1 + w, p2 + w, 'FungusStem')
                b.d.tri(p2 - w, p1 - w, p0 - w, 'FungusStem')
            for i in range(11):
                g, t = i * 2.4, 0.12 + 0.8 * math.sqrt((i + 0.4) / 11)
                alto_ = np.interp(t, [0, 0.36, 0.68, 0.9, 1.0], [1.12, 1.09, 1.0, 0.88, 0.76])
                b.d.blob((math.cos(g) * R * t, H * alto_, math.sin(g) * R * t), (R * rng.uniform(0.07, 0.13), 0.022 * s + 0.01, R * rng.uniform(0.07, 0.13)), pinta, 1)
    if solido: b.solido(x - r * 0.3, y, z - r * 0.3, x + r * 0.3, y + h, z + r * 0.3)


def tapete_de_musgo(b, x, y, z, rx, rz, semente=1, cores=('MossGreen', 'JungleGrassDark', 'JungleGrass')):
    rng = random.Random(semente)
    n = max(6, round(rx * rz * 13))
    for i in range(n):
        a, d = i * 2.4 + semente, math.sqrt((i + 0.3) / n)
        r = rng.uniform(0.2, 0.42) * (1.15 - 0.5 * d)
        px, pz = x + math.cos(a) * rx * d, z + math.sin(a) * rz * d
        b.d.blob((px, y - 0.02, pz), (r * 1.15, r * rng.uniform(0.32, 0.5), r), cores[i % 3 if d > 0.35 else 0], 1, 0.1, semente * 17 + i, squash=0.0)
        for q in range(3):
            g, h = rng.uniform(0, math.tau), rng.uniform(0.07, 0.15)
            p = Vector((px + math.cos(g) * r * 0.5, y + r * 0.25, pz + math.sin(g) * r * 0.5))
            for d_ in (-0.7, 0.0, 0.7): b.d.tube(p, p + Vector((math.cos(g + d_) * h * 0.55, h, math.sin(g + d_) * h * 0.55)), 0.014, 0.002, 3, ('JungleGrass', 'JungleGrassDark', 'LeafMid')[q], (False, True), False)
