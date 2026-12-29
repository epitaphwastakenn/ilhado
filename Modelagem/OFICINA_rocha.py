from OFICINA import *
from OFICINA_natureza import manchado, flora, goteiras, pedregulho, rocha

mina_ = ('SlateDark', 'CavernRock', 'CavernRockDark')
frio = cinza_ = ('CavernRock', 'SlateDark', 'CavernRockDark')
jato = ('ConcreteDark', 'ConcreteDark', 'ConcreteDark')
terra = ('BasaltDark', 'SlateDark')
pisos['batido'] = dict(lado=(2.0, 2.0), tons=('BasaltDark',), chance=0.0)
cor_piso['batido'] = 'BasaltDark'


def suave(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def onda(p, f, s=0.0): return ruido(p[0] * f + s, p[1] * f - s * 0.7, p[2] * f + s * 1.3)


def longe(p, q): return math.sqrt(sum(max(q[2 * i] - p[i], 0.0, p[i] - q[2 * i + 1]) ** 2 for i in range(3)))


def linhas(cortes, a, c, passo):
    v = unicos([a, c] + [q for q in cortes if a + 0.03 < q < c - 0.03], 0.03)
    saida = []
    for p, q in zip(v, v[1:]):
        n = max(1, math.ceil((q - p) / passo - 0.05))
        saida += [p + (q - p) * i / n for i in range(n)]
    return saida + [v[-1]]


class Pele:
    def __init__(self, caixa, raio=(1.6, 1.4), quina=0.8, fundo=0.24, bruto=0.14, passo=0.7, sinal=1, semente=1, tons=mina_, base=False, baixo=0.3, abre=0.0, aba=0.0, sombra=None):
        self.x0, self.x1, self.y0, self.y1, self.z0, self.z1 = caixa
        self.caixa, self.raio, self.quina, self.fundo, self.bruto, self.passo, self.sinal, self.semente, self.tons, self.base, self.baixo, self.abre = caixa, raio, quina, fundo, bruto, passo, sinal, semente, tons, base, baixo, abre
        self.aba, self.sombra, self.solo = aba, sombra, terra
        self.bloqueios, self.bocas, self.novas, self.vaga = [], [], [], [{}, {}, {}]

    def mascara(self, p):
        m = 1.0
        for q, alcance in self.bloqueios:
            d = longe(p, q)
            if d < alcance: m = min(m, suave(d / alcance))
        return m

    def desvia(self, p):
        v = Vector()
        for eixo, (u0, u1), (y0, y1), (w0, w1) in self.bocas:
            u, w = (p[0], p[2]) if eixo else (p[2], p[0])
            if not w0 - 0.4 < w < w1 + 0.4: continue
            qu, qy = min(max(u, u0), u1), min(max(p[1], y0), y1)
            d = math.hypot(u - qu, p[1] - qy)
            if d > 0.7: continue
            r = min(1.25, (u1 - u0) * 0.4)
            lado = min(qu - u0, u1 - qu)
            a, e = max(0.0, 1 - lado / r), max(0.0, 1 - (y1 - qy) / r)
            n = math.hypot(a, e)
            s = 1 if qu < (u0 + u1) / 2 else -1
            dentro = 0.03 + (0.05 + 0.16 * suave((qy - y0 - 1.7) / 0.9)) * (1 + onda((qu, qy, w), 1.1, 5.0))
            du = s * a * (r * (1 - 1 / n) + dentro / n) if n > 1 else s * a * dentro
            dy = -e * (r * (1 - 1 / n) + dentro / n) if n > 1 else -e * dentro
            k = 1 - suave(d / 0.7)
            v += Vector((du, dy, 0) if eixo else (0, dy, du)) * k
        return v

    def ponto(self, p):
        x, y, z = p
        ry = self.raio[1]
        e = max(0.0, 1 - (self.y1 - y) / ry)
        eb = max(0.0, 1 - (y - self.y0) / ry) if self.base else 0.0
        rh = self.quina + (self.raio[0] - self.quina) * suave(max(e, eb))
        sx, tx = (-1, x - self.x0) if x - self.x0 < self.x1 - x else (1, self.x1 - x)
        sz, tz = (-1, z - self.z0) if z - self.z0 < self.z1 - z else (1, self.z1 - z)
        a, c = max(0.0, 1 - tx / rh), max(0.0, 1 - tz / rh)
        n = max(1.0, math.sqrt(a * a + c * c + e * e + eb * eb))
        fora = Vector((sx * a, e - eb, sz * c)) / n
        novo = Vector((x - sx * a * rh * (1 - 1 / n), y - (e - eb) * ry * (1 - 1 / n), z - sz * c * rh * (1 - 1 / n)))
        s = self.semente
        fo = self.fundo * (1.0 + 0.75 * onda(p, 0.42, s)) + self.bruto * (onda(p, 1.15, s + 9) + 0.45 * onda(p, 2.6, s + 3))
        if self.sinal > 0:
            alto = suave((y - self.y0 - 1.7) / 1.0)
            fo = min(max(fo, 0.05), self.baixo + (0.75 - self.baixo) * alto)
            fo += alto * 0.12
        else: fo = max(0.05, fo) + self.abre * max(0.0, y - self.y0 - 3.5) + self.aba * max(0.0, min(y - self.y0, 18.0) - 5.0) ** 2
        rnd = Vector((onda(p, 3.1, 1.7), onda(p, 3.1, 8.1), onda(p, 3.1, 4.4))) * self.passo * 0.42
        novo -= fora * (fo * self.sinal)
        for i, (lo, hi) in enumerate(((self.x0, self.x1), (self.y0, self.y1), (self.z0, self.z1))):
            if min(abs(p[i] - lo), abs(p[i] - hi)) < 0.02: rnd[i] = 0
            solta = self.vaga[i].get(round(p[i], 4), 9.0) * 0.36
            rnd[i] = max(-solta, min(solta, rnd[i]))
        m = self.mascara(p)
        return Vector(p) - fora * (0.012 * self.sinal) * (1 - m) + (novo + rnd - Vector(p)) * m + self.desvia(p)

    def cor(self, meio, n, rng):
        t = self.tons
        v = manchado(meio, self.semente)
        if self.sombra and suave((meio.y - self.sombra[0]) / (self.sombra[1] - self.sombra[0])) + v * 0.5 > 0.5: return t[2]
        veio_ = abs(meio.y + 0.35 * meio.x - 0.2 * meio.z + 5.0 * onda(meio, 0.12, self.semente + 2) - 2.0) < 0.38
        return t[1] if veio_ or v > 0.2 else t[0]

    def desenha(self, k, cortes, vale, faces):
        X = linhas(cortes[0], self.x0, self.x1, self.passo)
        Y = linhas(cortes[1], self.y0, self.y1, self.passo)
        Z = linhas(cortes[2], self.z0, self.z1, self.passo)
        self.XYZ = (X, Y, Z)
        self.vaga = [{round(q, 4): min(b - a for a, b in ((e[max(0, i - 1)], q), (q, e[min(len(e) - 1, i + 1)])) if b > a) for i, q in enumerate(e)} for e in (X, Y, Z)]
        feitos = {}

        def vert(p):
            q = tuple(round(v, 3) for v in p)
            if q not in feitos: feitos[q] = self.ponto(p)
            return feitos[q]
        rng = random.Random(self.semente * 31)
        for eixo, alto in faces:
            fixo = self.caixa[2 * eixo + alto]
            U, V = [q for i, q in enumerate((X, Y, Z)) if i != eixo]
            por = lambda u, v: [(fixo, u, v), (u, fixo, v), (u, v, fixo)][eixo]
            rumo = Vector([0, 0, 0])
            rumo[eixo] = (-1 if alto else 1) * self.sinal
            for i in range(len(U) - 1):
                for j in range(len(V) - 1):
                    if not vale(eixo, alto, por((U[i] + U[i + 1]) / 2, (V[j] + V[j + 1]) / 2)): continue
                    q = [vert(por(*w)) for w in ((U[i], V[j]), (U[i + 1], V[j]), (U[i + 1], V[j + 1]), (U[i], V[j + 1]))]
                    self.quatro(k, q, self.dentro(sum(q, Vector()) / 4, rumo), rng, (i + j) % 2)

    def dentro(self, p, rumo):
        if self.sinal < 0: return rumo
        r, alto = min(self.raio[0], (self.x1 - self.x0) * 0.45, (self.z1 - self.z0) * 0.45), self.y1 - self.raio[1]
        nucleo = Vector((min(max(p.x, self.x0 + r), self.x1 - r), min(p.y, alto), min(max(p.z, self.z0 + r), self.z1 - r)))
        return (nucleo - p).normalized() if p.y > alto and (nucleo - p).length > 0.1 else rumo

    def quatro(self, k, q, rumo, rng, vira):
        for t in (((0, 1, 2), (0, 2, 3)) if vira else ((1, 2, 3), (1, 3, 0))):
            a, d, e = (q[i] for i in t)
            n = (d - a).cross(e - a)
            if n.length < 1e-5: continue
            n.normalize()
            if n.dot(rumo) < 0: a, d, n = d, a, -n
            k.tri(a, d, e, self.cor((a + d + e) / 3, n, rng))

    def batente(self, k):
        rng = random.Random(self.semente * 17)
        X, Y, Z = self.XYZ
        for (eixo, (u0, u1), (y0, y1), (w0, w1)), nova in zip(self.bocas, self.novas):
            if not nova: continue
            U = [q for q in (X if eixo else Z) if u0 - 0.02 <= q <= u1 + 0.02]
            V = [q for q in Y if y0 - 0.02 <= q <= y1 + 0.02]
            U = U if len(U) > 1 else linhas((), u0, u1, self.passo)
            U[0], U[-1], V[0], V[-1] = u0, u1, y0, y1
            volta = [(u0, y, Vector((1, 0))) for y in V] + [(u, y1, Vector((0, -1))) for u in U[1:-1]] + [(u1, y, Vector((-1, 0))) for y in V[::-1]]
            W = linhas((), w0, w1, 0.45)
            por = lambda u, y, w: (u, y, w) if eixo else (w, y, u)
            g = [[Vector(por(u, y, w)) + self.desvia(por(u, y, w)) for w in W] for u, y, _ in volta]
            for i in range(len(U) - 1):
                for j in range(len(W) - 1):
                    q = [Vector(por(u, y0 + (0.014 if self.solo is terra else 0.014 + (0.02 + 0.012 * onda((u, 0, w), 1.3) if u not in (U[0], U[-1]) and w not in (W[0], W[-1]) else 0)), w)) for u, w in ((U[i], W[j]), (U[i], W[j + 1]), (U[i + 1], W[j + 1]), (U[i + 1], W[j]))]
                    q = q if eixo else q[::-1]
                    for t in ((0, 1, 2), (0, 2, 3)): k.tri(*(q[a] for a in t), self.solo[0])
            for i in range(len(volta) - 1):
                r = volta[i][2] + volta[i + 1][2]
                r = Vector((r.x, r.y, 0)) if eixo else Vector((0, r.y, r.x))
                for j in range(len(W) - 1): self.quatro(k, [g[i][j], g[i + 1][j], g[i + 1][j + 1], g[i][j + 1]], r, rng, (i + j) % 2)


def cortes_de(c, caixa, planos, y):
    x0, x1, y0, y1, z0, z1 = caixa
    saida = [set(), set(), set()]
    eixos = [[q for q in map(float, e) if a - 1e-6 < q < d + 1e-6] for e, a, d in ((c.A, x0, x1), (c.Y, y0, y1), (c.B, z0, z1))]
    meios = [[(p + q) / 2 for p, q in zip(e, e[1:])] for e in eixos]
    for eixo, alto in planos:
        fixo = caixa[2 * eixo + alto]
        g = 0.03 if alto else -0.03
        a, d = [i for i in range(3) if i != eixo]

        def sinal(u, v):
            p, q = [0, 0, 0], [0, 0, 0]
            p[eixo], q[eixo] = fixo + g, fixo - g
            p[a] = q[a] = u
            p[d] = q[d] = v
            return (c.em(*p) > 0, c.em(*q) > 0)
        m = [[sinal(u, v) for v in meios[d]] for u in meios[a]]
        for i in range(1, len(m)):
            if m[i] != m[i - 1]: saida[a].add(eixos[a][i])
        for j in range(1, len(meios[d])):
            if any(l[j] != l[j - 1] for l in m): saida[d].add(eixos[d][j])
    return saida


def escava(o, s, raio=(1.6, 1.4), quina=0.8, fundo=0.22, bruto=0.14, passo=0.7, tons=mina_, bocas=True, chao=True, livres=(), brita_=0.5, semente=None, baixo=0.26, pele=None, solo=None, sobe=2.8):
    c = s.c

    def faz():
        x0, x1, z0, z1 = s.caixa
        caixa = (x0, x1, s.y, s.y + s.h, z0, z1)
        p = (pele or Pele)(caixa, raio, quina, fundo, bruto, passo, 1, semente or s.id * 3 + 2, tons, baixo=baixo)
        p.solo = solo or terra
        for f in c.furadas:
            if s.nome not in (f['de'], f['para']): continue
            fx, fz, fy = f['frente']
            eixo = abs(math.cos(math.radians(fy))) > 0.5
            u, w = (fx, fz) if eixo else (fz, fx)
            boca = bocas and f['tipo'] == 'vao' and not f['folha'] and f['hi'] - f['lo'] > 2.4
            folga = 0.02 if boca else 0.32
            q = ((u - f['w'] / 2 - folga, u + f['w'] / 2 + folga), (f['lo'] - 0.02, f['hi'] + folga), (w - f['t'] / 2 - 0.3, w + f['t'] / 2 + 0.3))
            p.bloqueios.append(((*q[0], *q[1], *q[2]) if eixo else (*q[2], *q[1], *q[0]), 0.75))
            if boca: p.novas.append(not f.get('forrada'))
            if boca: f['forrada'] = True
            if boca: p.bocas.append((eixo, (u - f['w'] / 2, u + f['w'] / 2), (f['lo'], f['hi']), (w - f['t'] / 2, w + f['t'] / 2)))
        for e in c.escadas:
            if s in (e['de'], e['para']) and e['forma'] != 'curva':
                k = e['caixa']
                p.bloqueios.append(((k[0] - 0.05, k[1] + 0.05, k[4], k[5] + 2.2, k[2] - 0.05, k[3] + 0.05), 0.6))
        for q in o.itens:
            if q.sala is not s or q.livre or q.p.h < 0.05 or q.pai: continue
            a = q.p.caixa()
            pol = cantos(q.x, q.z, a[0], a[3], a[2], a[5], q.yaw)
            p.bloqueios.append(((min(v[0] for v in pol), max(v[0] for v in pol), q.y + a[1], q.y + a[4], min(v[1] for v in pol), max(v[1] for v in pol)), 0.55))
        for q in livres: p.bloqueios.append((q, 0.55))
        planos = ((0, 0), (0, 1), (2, 0), (2, 1), (1, 1))
        cortes = cortes_de(c, caixa, planos, s.y)

        def vale(eixo, alto, m):
            a, d = list(m), list(m)
            g = 0.03 if alto else -0.03
            a[eixo] += g
            d[eixo] -= g
            return c.em(*a) > 0 and c.em(*d) <= 0
        b = bloco(s.bloco)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            p.desenha(b.k, cortes, vale, planos)
            p.batente(b.k)
            if chao: assoalho(b, c, s, p, brita_, solo or terra)
            encosto(b, c, s, p, quina, min(baixo, fundo + 0.04), sobe)
    o.depois.append(faz)


def encosto(b, c, s, p, quina, esp, sobe=2.8):
    x0, x1, z0, z1 = s.caixa
    y0, y1 = s.y, s.y + min(s.h, sobe)
    for eixo, a, d, fixo, g in ((1, x0, x1, z1, -1), (1, x0, x1, z0, 1), (0, z0, z1, x1, -1), (0, z0, z1, x0, 1)):
        n = max(1, round((d - a) / 0.1))
        livre = []
        for i in range(n):
            u = a + (d - a) * (i + 0.5) / n
            por = lambda y, w: (u, y, w) if eixo else (w, y, u)
            ok = all(c.em(*por(y, fixo - g * 0.03)) > 0 and c.em(*por(y, fixo + g * 0.03)) <= 0 and all(longe(por(y, fixo), q) > 0.12 for q, _ in p.bloqueios) for y in (y0 + 0.1, y0 + 1.0, y0 + 2.0))
            livre.append(ok)
        i = 0
        while i < n:
            if not livre[i]:
                i += 1
                continue
            j = i
            while j < n and livre[j]: j += 1
            u0, u1 = a + (d - a) * i / n, a + (d - a) * j / n
            i = j
            if u1 - u0 < 0.7: continue
            r = min(0.45, (u1 - u0) * 0.4)
            pts = [(u0 + (0 if u0 > a + 0.05 else -0.1), 0), (u0 + (r if u0 > a + 0.05 else -0.1), esp), (u1 - (r if u1 < d - 0.05 else -0.1), esp), (u1 + (0 if u1 < d - 0.05 else 0.1), 0)]
            b.casco([(u, y, fixo + g * w) if eixo else (fixo + g * w, y, u) for u, w in pts for y in (y0, y1)])
    perna = 0.586 * quina + esp * 1.7
    for x, gx in ((x0, 1), (x1, -1)):
        for z, gz in ((z0, 1), (z1, -1)):
            zona = (min(x, x + gx * perna), max(x, x + gx * perna), y0, y1, min(z, z + gz * perna), max(z, z + gz * perna))
            if any(all(min(zona[2 * i + 1], q[2 * i + 1]) - max(zona[2 * i], q[2 * i]) > 0 for i in range(3)) for q, _ in p.bloqueios): continue
            b.casco([(x + gx * u, y, z + gz * w) for u, w in ((0, 0), (perna, 0), (0, perna)) for y in (y0, y1)])


def assoalho(b, c, s, p, quanto=0.5, tons=terra):
    X, _, Z = p.XYZ
    X, Z = linhas([q for q in X], X[0], X[-1], 0.8), linhas([q for q in Z], Z[0], Z[-1], 0.8)
    rng = random.Random(s.id * 5 + 1)
    y = s.y
    ok = lambda x, z: c.em(x, y - 0.03, z) > 0 and c.em(x, y + 0.05, z) <= 0
    v = {}

    def vert(i, j):
        if (i, j) not in v:
            x, z = X[i], Z[j]
            borda = i in (0, len(X) - 1) or j in (0, len(Z) - 1)
            solto = not borda and all(ok(x + a, z + d) for a, d in ((0.3, 0), (-0.3, 0), (0, 0.3), (0, -0.3)))
            h = 0.013 + (0.022 + 0.02 * onda((x, 0, z), 0.9, s.id) if solto else 0)
            v[i, j] = Vector((x + (rng.uniform(-0.2, 0.2) if solto else 0), y + h, z + (rng.uniform(-0.2, 0.2) if solto else 0)))
        return v[i, j]
    for i in range(len(X) - 1):
        for j in range(len(Z) - 1):
            mx, mz = (X[i] + X[i + 1]) / 2, (Z[j] + Z[j + 1]) / 2
            if not ok(mx, mz): continue
            q = [vert(i, j), vert(i, j + 1), vert(i + 1, j + 1), vert(i + 1, j)]
            for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))):
                m = sum((q[a] for a in t), Vector()) / 3
                b.d.tri(*(q[a] for a in t), tons[manchado(m, s.id + 4) > 0.14])
    x0, x1, z0, z1 = s.caixa
    for _ in range(round((x1 - x0) * (z1 - z0) * quanto)):
        x, z = rng.uniform(x0 + 0.2, x1 - 0.2), rng.uniform(z0 + 0.2, z1 - 0.2)
        perto = min(x - x0, x1 - x, z - z0, z1 - z)
        if perto > 1.0 and rng.random() < 0.75 or not ok(x, z): continue
        if any(q[0] - 0.1 < x < q[1] + 0.1 and q[4] - 0.1 < z < q[5] + 0.1 and q[2] < y + 0.3 for q, _ in p.bloqueios): continue
        pedra(b.d, x, y, z, rng.uniform(0.05, 0.12) if perto > 0.7 else rng.uniform(0.08, 0.26), rng, p.tons)


def pedra(k, x, y, z, r, rng, tons=mina_):
    a0, n = rng.random() * math.tau, 5
    e = [(x + math.sin(a0 + math.tau * i / n) * r * rng.uniform(0.75, 1.2), y - 0.02, z + math.cos(a0 + math.tau * i / n) * r * rng.uniform(0.75, 1.2)) for i in range(n)]
    t = [(x + (p[0] - x) * 0.55, y + r * rng.uniform(0.55, 0.95), z + (p[2] - z) * 0.55) for p in e]
    cor = tons[manchado((x, y, z), 1.0) > 0]
    for i in range(n):
        j = (i + 1) % n
        k.quad(e[i], e[j], t[j], t[i], cor)
    k.pol(t, cor)


def viga(k, p, q, w, h, cor, cima=(0, 1, 0), pontas=True):
    p, q = Vector(p), Vector(q)
    d = (q - p).normalized()
    cima = Vector(cima)
    l = cima.cross(d)
    if l.length < 0.01: l = Vector((1, 0, 0)).cross(d) if abs(d.x) < 0.9 else Vector((0, 0, 1)).cross(d)
    l.normalize()
    u = d.cross(l) * (h / 2)
    l = l * (w / 2)
    a = [p - l - u, p + l - u, p + l + u, p - l + u]
    e = [v + (q - p) for v in a]
    for i in range(4):
        j = (i + 1) % 4
        k.quad(a[i], a[j], e[j], e[i], cor)
    if pontas:
        k.quad(a[3], a[2], a[1], a[0], cor)
        k.quad(e[0], e[1], e[2], e[3], cor)


def quadro(b, a, c, y, h, folga=0.3, grossura=0.32, mao=True, semente=1, teto=0.42):
    rng = random.Random(semente * 7 + round(a[0] * 3 + a[1]))
    a, c = Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
    d = (c - a).normalized()
    l = Vector((0, 1, 0)).cross(d)
    k, g = b.d, grossura
    alto = y + h - teto
    viga(k, a - d * 0.25 + Vector((0, alto - y - g / 2, 0)), c + d * 0.25 + Vector((0, alto - y - g / 2, 0)), g * 1.05, g, 'WoodDark')
    pes = []
    for p, s in ((a, 1), (c, -1)):
        pe, topo = p + d * (s * (folga + 0.02)), p + d * (s * (folga + 0.2)) + Vector((0, h - teto - g, 0))
        viga(k, pe + Vector((0, 0.1, 0)), topo, g, g, 'PlankDark', d)
        viga(k, pe - l * 0.36 + Vector((0, 0.07, 0)), pe + l * 0.36 + Vector((0, 0.07, 0)), 0.42, 0.14, 'WoodDark')
        b.casco([pe + d * i + l * j + Vector((0, v, 0)) for i in (-g / 2, g / 2) for j in (-g / 2, g / 2) for v in (0, h - teto - g)])
        for v in (0.55, h - teto - g - 0.35): viga(k, pe.lerp(topo, v / (h - teto - g)) - d * (s * 0.02) - Vector((0, 0.045, 0)), pe.lerp(topo, v / (h - teto - g)) + Vector((0, 0.045, 0)) - d * (s * 0.02), g + 0.03, g + 0.03, 'Rust', d, False)
        for v in (0.9, 1.9, 2.7):
            if y + v < alto - 0.6: viga(k, p + d * (s * -0.05) + Vector((0, v, 0)), pe.lerp(topo, v / (h - teto - g)), 0.16, 0.12, 'WoodDark')
        if mao: viga(k, topo + d * (s * 0.02) - Vector((0, 0.95, 0)), topo + d * (s * 0.92) + Vector((0, 0.02, 0)), 0.17, 0.17, 'WoodDark')
        pes.append(pe)
    n = max(2, round((c - a).length / 1.1))
    for i in range(n):
        q = a.lerp(c, (i + 0.5) / n) + Vector((0, h - teto, 0))
        viga(k, q - d * 0.17 + Vector((0, 0.05, 0)), q + d * 0.17 + Vector((0, 0.09 + rng.uniform(0, 0.05), 0)), 0.24, 0.12, 'PlankLight')
        viga(k, q, q + Vector((0, teto * 0.9, 0)), 0.2, 0.26, 'WoodDark', d)


def arco(b, x, z0, z1, y, h, yaw=0, nasce=2.2, folga=0.36, teto=0.44, larg=0.2, passos=10, cor='Rust', marcas=True):
    meio, w = (z0 + z1) / 2, (z1 - z0) / 2 - folga
    curva_ = [(-w, 0.0), (-w, nasce)] + [(-w * math.cos(math.pi * i / passos), nasce + (h - teto - nasce) * math.sin(math.pi * i / passos)) for i in range(1, passos)] + [(w, nasce), (w, 0.0)]
    with b.frame(x, y, meio, yaw):
        for i in range(len(curva_) - 1):
            p, q = curva_[i], curva_[i + 1]
            d = Vector((0, q[1] - p[1], q[0] - p[0])).normalized()
            f = Vector((0, d.z, -d.y))
            if f.y < 0 or abs(f.y) < 0.02 and f.z * (p[0] + q[0]) < 0: f = -f
            p, q = Vector((0, p[1], p[0])) - d * 0.012, Vector((0, q[1], q[0])) + d * 0.012
            for desl, a, e in ((0.09, larg, 0.03), (-0.09, larg, 0.03), (0.0, 0.04, 0.17)): viga(b.k, p + f * desl, q + f * desl, a, e, cor, f, i in (0, len(curva_) - 2))
        for s in (-1, 1):
            b.d.tijolo(-0.24, 0.0, s * w - 0.22, 0.24, 0.06, s * w + 0.22, 'SteelGrayDark', sem='b')
            viga(b.d, (0, nasce - 0.32, s * w), (0, nasce + 0.18, s * w), larg + 0.05, 0.25, 'SteelGrayDark', (0, 0, 1))
            for v in (0.12, -0.2): b.d.tijolo(-0.15, nasce + v - 0.05, s * w - 0.15, 0.15, nasce + v + 0.03, s * w + 0.15, 'MetalDark')
            if marcas: viga(b.d, (0, 0.9, s * (w - 0.1)), (0, 1.25, s * (w - 0.1)), larg + 0.02, 0.04, 'Hazard', (0, 0, 1))
            b.solido(-0.13, 0, s * w - 0.14, 0.13, nasce + 0.3, s * w + 0.14)
    return [(q[0], q[1]) for q in curva_], meio


def tabuado(b, xa, xc, z0, z1, y, h, nasce=2.2, folga=0.36, teto=0.44, falta=0.25, semente=1, vaos=(), de=0.0, ate=1.0, passo=0.42, eixo='x'):
    rng = random.Random(semente)
    meio, w = (z0 + z1) / 2, (z1 - z0) / 2 - folga
    sobe = h - teto - nasce
    comp = nasce + (w + sobe) * 0.8
    n = round(comp * 2 / passo)
    for i in range(n):
        t = (i + 0.5) / n * 2 - 1
        s, m = (-1 if t < 0 else 1), comp * (1 - abs(t))
        if m < nasce: v, u, f = m, w, Vector((0, 0, s))
        else:
            a = (m - nasce) / (comp - nasce) * math.pi / 2
            v, u = nasce + sobe * math.sin(a), w * math.cos(a)
            f = Vector((0, math.sin(a) / sobe, s * math.cos(a) / w)).normalized()
        if not de <= m / comp <= ate or rng.random() < falta: continue
        z = meio + s * u
        if any(l == s and v < alto and min(xc, q) - max(xa, p) > 0 for l, p, q, alto in vaos): continue
        p = Vector((0, y + v, z)) + f * 0.15
        d = Vector((0, 0, rng.uniform(-0.05, 0.05)))
        viga(b.d, p + Vector((xa - rng.uniform(0.02, 0.22), 0, 0)) + d, p + Vector((xc + rng.uniform(0.02, 0.22), 0, 0)) - d, passo * rng.uniform(0.7, 0.88), 0.05, rng.choice(('PlankDark', 'WoodDark', 'PlankDark', 'RoofShingleDark')), f)


def pilar(o, c, x, z, r, y, h, semente=1, tons=mina_, bloco_=None, alto=1.55, baixo=1.22):
    c.solido(x - r * 0.55, x + r * 0.55, z - r * 0.55, z + r * 0.55, y, y + h, tons[1])

    def faz():
        b = bloco(bloco_ or c.nome)
        n, rng, feitos = 14, random.Random(semente * 13), []
        for t in (-0.04, 0.05, 0.16, 0.3, 0.45, 0.6, 0.74, 0.87, 0.98, 1.05):
            f = baixo - (baixo - 0.98) * suave(t / 0.25) + (alto - 0.98) * suave((t - 0.55) / 0.5)
            anel = []
            for i in range(n):
                a = math.tau * (i + 0.35 * math.sin(t * 9 + i)) / n
                p = (x + math.sin(a), y + t * h, z + math.cos(a))
                q = r * f * (1 + 0.16 * onda(p, 0.9, semente) + 0.1 * onda(p, 2.4, semente + 4))
                anel.append(Vector((x + math.sin(a) * q, y + t * h + onda(p, 2.0, 7.0) * 0.1, z + math.cos(a) * q)))
            feitos.append(anel)
        p = Pele((x - r, x + r, y, y + h, z - r, z + r), semente=semente, tons=tons)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            for j in range(len(feitos) - 1):
                for i in range(n):
                    w = (i + 1) % n
                    a = math.tau * (i + 0.5) / n
                    p.quatro(b.k, [feitos[j][i], feitos[j][w], feitos[j + 1][w], feitos[j + 1][i]], Vector((math.sin(a), 0, math.cos(a))), rng, (i + j) % 2)
            b.casco([(x + math.sin(math.tau * i / 10) * r * 1.03, v, z + math.cos(math.tau * i / 10) * r * 1.03) for i in range(10) for v in (y, y + 2.8)])
            for i in range(9):
                a = rng.random() * math.tau
                pedra(b.d, x + math.sin(a) * r * 1.3, y, z + math.cos(a) * r * 1.3, rng.uniform(0.08, 0.24), rng, tons)
    o.depois.append(faz)


def fio(b, pts, cai=0.22, r=0.022, cor='Black'):
    for p, q in zip(pts, pts[1:]):
        p, q = Vector(p), Vector(q)
        n = max(3, round((q - p).length / 0.9))
        b.d.path([p.lerp(q, i / n) - Vector((0, math.sin(math.pi * i / n) * cai, 0)) for i in range(n + 1)], r, 5, cor, (False, False), True)


def gambiarra(o, s, pontos, desce=0.75, nome='lampada_gaiola', cai=0.25, **op):
    for x, z in pontos: s.poe(nome, x, z, 0, s.h - desce, livre=True, **op)

    def faz():
        b, c = bloco(s.bloco), s.c
        with b.frame(c.x, c.y0, c.z, c.yaw):
            alto = s.y + s.h - desce
            fio(b, [(x, alto + 0.03, z) for x, z in pontos], cai)
            for x, z in pontos:
                b.d.tube((x, alto, z), (x, s.y + s.h + 0.05, z), 0.016, None, 5, 'Black', (False, False))
                b.d.tijolo(x - 0.07, alto - 0.01, z - 0.07, x + 0.07, alto + 0.09, z + 0.07, 'MetalDark')
    o.depois.append(faz)


def lastro(o, s, x0, x1, z0, z1, w=2.1, h=0.075, tons=('BasaltDark', 'SlateDark')):
    def faz():
        b, c = bloco(s.bloco if s else 'fora'), s.c if s else None
        rng = random.Random(round(x0 * 3 + z0 * 7))
        L = math.hypot(x1 - x0, z1 - z0)
        y = s.y if s else 0.0
        with b.frame(*((c.x, c.y0, c.z, c.yaw) if c else (0, 0, 0, 0))):
            with b.frame(x0, y, z0, math.degrees(math.atan2(x1 - x0, z1 - z0))):
                n = max(2, round(L / 0.6))
                perfil = (-1.0, -0.66, -0.2, 0.2, 0.66, 1.0)
                g = [[Vector((u * w / 2 + (rng.uniform(-0.09, 0.09)), 0.016 if abs(u) > 0.9 else h * rng.uniform(0.75, 1.1), L * i / n + (rng.uniform(-0.12, 0.12) if 0 < i < n else 0))) for u in perfil] for i in range(n + 1)]
                for i in range(n):
                    for j in range(len(perfil) - 1):
                        q = [g[i][j], g[i + 1][j], g[i + 1][j + 1], g[i][j + 1]]
                        for t in ((0, 1, 2), (0, 2, 3)): b.d.tri(*(q[a] for a in t), tons[1])
                for _ in range(round(L * 5)):
                    pedra(b.d, rng.choice((-1, 1)) * w * rng.uniform(0.3, 0.56), 0.02, rng.uniform(0.1, L - 0.1), rng.uniform(0.035, 0.08), rng, tons)
    o.depois.append(faz)


def batoque(b, x, z, y, yaw):
    with b.frame(x, y, z, yaw):
        for s in (-1, 1):
            viga(b.d, (s * 0.5, 0, 0), (s * 0.5, 0.95, 0), 0.2, 0.2, 'WoodDark', (0, 0, 1))
            viga(b.d, (s * 0.5, 0.75, -0.04), (s * 0.5, 0.05, -0.8), 0.15, 0.15, 'PlankDark')
        b.d.tijolo(-0.75, 0.5, 0.08, 0.75, 0.86, 0.3, 'PlankDark')
        for i in range(4): b.d.tijolo(-0.72 + i * 0.37, 0.53, 0.3, -0.55 + i * 0.37, 0.83, 0.312, ('Hazard', 'Black')[i % 2], sem='t')
        b.solido(-0.75, 0, -0.7, 0.75, 0.95, 0.3)


def veio(o, s, lado, u0, u1, y0, y1, cor='LumeCyan', n=9, semente=1, sai=0.24, luz_=6.0):
    def faz():
        b, c, rng = bloco(s.bloco), s.c, random.Random(semente)
        eixo, sinal = lados_ret[lado]
        fixo = {'n': s.caixa[3], 's': s.caixa[2], 'l': s.caixa[1], 'o': s.caixa[0]}[lado]
        with b.frame(c.x, c.y0, c.z, c.yaw):
            for i in range(n):
                t = (i + rng.uniform(0.2, 0.8)) / n
                u, y = u0 + (u1 - u0) * t, s.y + y0 + (y1 - y0) * t + rng.uniform(-0.14, 0.14)
                w = fixo - sinal * (sai - 0.1)
                p = Vector((u, y, w) if eixo else (w, y, u))
                f = Vector((0, 0, -sinal) if eixo else (-sinal, 0, 0))
                d = (f + Vector((rng.uniform(-0.6, 0.6), rng.uniform(-0.3, 0.9), rng.uniform(-0.6, 0.6)))).normalized()
                r = rng.uniform(0.05, 0.13)
                q = p + d * rng.uniform(0.22, 0.5)
                (b.g if i % 3 else b.c).tube(p, q, r, r * 0.75, 5, cor, (False, True), False)
                (b.g if i % 3 else b.c).tube(q, q + d * r * 1.7, r * 0.75, 0.005, 5, cor, (False, False), False)
            m = Vector(((u0 + u1) / 2, s.y + (y0 + y1) / 2, fixo - sinal * 0.9) if eixo else (fixo - sinal * 0.9, s.y + (y0 + y1) / 2, (u0 + u1) / 2))
            if luz_: luz(b, *m, cor, luz_, 1.8, 0.05, 0.5)
    o.depois.append(faz)


def testeira(o, eixo, alto, caixa, boca, semente=1, tons=cinza_, passo=0.6):
    def faz():
        w = caixa[2 * eixo + alto]
        p = Pele(caixa, (0.6, 0.6), 0.3, 0.3, 0.2, passo, -1, semente, tons)
        u, y = boca
        q = (u[0] - 0.02, u[1] + 0.02, y[0] - 0.4, y[1] + 0.02, w - 0.3, w + 0.3) if eixo else (w - 0.3, w + 0.3, y[0] - 0.4, y[1] + 0.02, u[0] - 0.02, u[1] + 0.02)
        p.bloqueios.append((q, 0.9))
        p.bocas.append((bool(eixo), u, y, (w - 0.01, w + 0.01)))
        lado = 0 if eixo else 2
        cortes = [(), linhas((), *y, passo), ()]
        cortes[lado] = linhas((), *u, passo)
        p.desenha(bloco('testeira').k, cortes, lambda e, a, m: not (u[0] < m[lado] < u[1] and y[0] < m[1] < y[1]), ((eixo, alto),))
    o.depois.append(faz)


def macico(b, caixa, bocas, semente=1, raio=(3.2, 2.2), quina=2.4, fundo=0.9, bruto=0.7, passo=1.25, abre=0.32, aba=0.0, sombra=None, tons=frio):
    p = Pele(caixa, raio, quina, fundo, bruto, passo, -1, semente, tons, True, abre=abre, aba=aba, sombra=sombra)
    cx, cy, cz = set(), set(), set()
    for eixo, u, y, w in bocas:
        q = (u[0] - 0.02, u[1] + 0.02, y[0] - 0.02, y[1] + 0.02, w - 0.3, w + 0.3) if eixo else (w - 0.3, w + 0.3, y[0] - 0.02, y[1] + 0.02, u[0] - 0.02, u[1] + 0.02)
        p.bloqueios.append((q, 2.0))
        (cx if eixo else cz).update(linhas((), *u, 0.6))
        cy.update(linhas((), *y, 0.6))
        p.bocas.append((eixo, u, y, (w - 0.01, w + 0.01)))
    dentro = lambda eixo, m: any((e and eixo == 2 or not e and eixo == 0) and u[0] < (m[0] if e else m[2]) < u[1] and y[0] < m[1] < y[1] and abs((m[2] if e else m[0]) - w) < 0.1 for e, u, y, w in bocas)
    p.desenha(b.k, (cx, cy, cz), lambda eixo, alto, m: not dentro(eixo, m), ((0, 0), (0, 1), (2, 0), (2, 1), (1, 0)))
    return p
