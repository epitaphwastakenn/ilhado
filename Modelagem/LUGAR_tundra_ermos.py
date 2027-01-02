from LUGAR_ilha_mato_kit import *
import OFICINA_acervo_forma as jardim
import OFICINA_acervo_tundra_ermos as gelo
from OFICINA_acervo_forma_casa import suaveFina
from ABISMO_natureza import ruido
from OFICINA_acervo_tundra_ermos import alisa, almofadaNeve, bloco_gelo, cristalGelo, pedraGelo, tomGelo
from OFICINA_acervo_tundra_neve import beira_neve, neva, pingentes

if gelo not in OFICINA.modulos: OFICINA.modulos.append(gelo)

estilos['erm_vagao'] = dict(estilos['chapa'], base='HullRed', tons=('HullRed',), raros=('BossReserved04',), moldura='Bone', vao='Bone', topo='SteelGrayDark', juntas=(1.55, 0, 0.05, 0.02, 'BossReserved04'))
estilos['erm_carga'] = dict(estilos['m_tabua'], base='PlankDark', tons=('PlankDark', 'WoodDark'), raros=('PlankLight',), moldura='SteelGrayDark')
estilos['erm_dentro'] = dict(estilos['m_ripa_branca'], moldura='WoodDark', vao='WoodLight', meia=(1.0, 'm_ripa_vinho'))
estilos['erm_blocos'] = dict(estilos['fundacao'], base='SnowMid', tons=('SnowMid', 'Snow', 'SnowShadow'), raros=('Ice',), topo='Snow', moldura='SnowShadow', vao='SnowMid')
estilos['erm_navio'] = dict(estilos['chapa'], base='EyeWhite', tons=('EyeWhite',), raros=('EyeWhite',), moldura='JumpOrange', vao='SteelGrayDark', topo='JumpOrange', juntas=(1.4, 0, 0.05, 0.015, 'Airliner'))
estilos['erm_porao'] = dict(estilos['chapa'], base='BossReserved01', tons=('BossReserved01',), raros=('BossReserved01',), moldura='SteelGrayDark', vao='SteelGrayDark', topo='SteelGrayDark', juntas=(1.2, 0, 0.05, 0.02, 'BossReserved05'))
estilos['erm_gelo'] = dict(estilos['rocha_lisa'], base='IceDark', tons=('IceDark', 'Ice'), raros=('Ice',), topo='Snow', vao='IceDark', moldura='IceDark')
estilos['erm_rocha'] = dict(estilos['rocha_lisa'], base='SlateDark', tons=('SlateDark', 'RockDark'), raros=('RockDark',), topo='Snow', vao='SlateDark', moldura='SlateDark')
corLimo[0] = 'Snow'
neveSuja = ('SnowShadow', 'SnowMid')
osso = ('OldBone', 'Bone', 'Bone')


def rodeia(q, m, aro, k, quina, cor):
    d = [v.lerp(m, aro) for v in q]
    for i in range(len(q)):
        j = (i + 1) % len(q)
        k.pol([q[i], q[j], d[j], d[i]], quina)
    k.pol(d, cor)


def deriva(b, o, x, z, r, h, semente=1, estica=1.0, yaw=0, n=16):
    onda_ = [1 + 0.09 * math.sin(2 * math.tau * i / n + semente) + 0.06 * math.sin(3 * math.tau * i / n + semente * 2.3) for i in range(n)]
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    aneis = []
    for q, v in ((1.1, -1), (1.0, 0.0), (0.84, 0.34), (0.6, 0.7), (0.33, 0.93), (0.1, 1.0)):
        anel = []
        for i in range(n):
            a = math.tau * i / n
            u, w = math.cos(a) * r * estica * q * onda_[i], math.sin(a) * r * q * onda_[i]
            px, pz = x + u * c + w * s, z - u * s + w * c
            anel.append((px, o.terreno(px, pz) + (v * h if v >= 0 else -0.1 - 0.015 * (semente % 9)), pz))
        aneis.append(anel)
    alisa(b.k, b.k.rings(aneis, lambda i, k: 'SnowMid' if i < 1 else 'Snow', (True, True), smooth=True))


def duna(b, x, y, z, r, h, semente=1, estica=1.0, yaw=0, n=16):
    onda_ = [1 + 0.09 * math.sin(2 * math.tau * i / n + semente) + 0.06 * math.sin(3 * math.tau * i / n + semente * 2.3) for i in range(n)]
    with b.frame(x, y, z, yaw): alisa(b.k, b.k.rings([[(math.cos(math.tau * i / n) * r * estica * q * onda_[i], v * h * (1 + 0.1 * math.sin(3 * math.tau * i / n + semente + q * 4) * (0 < v < 1)) if v >= 0 else -0.12 - 0.017 * (semente % 9), math.sin(math.tau * i / n) * r * q * onda_[i]) for i in range(n)] for q, v in ((1.06, -1), (1.0, 0.04), (0.86, 0.32), (0.64, 0.66), (0.36, 0.91), (0.13, 1.0))], lambda i, k: 'SnowMid' if i < 2 else 'Snow', (True, True), smooth=True))


class PeleFria(Pele):
    def dentro(self, p, rumo):
        self.lado = rumo
        return rumo if self.sinal < 0 else super().dentro(p, rumo)

    def quatro(self, k, q, rumo, rng, vira):
        if self.sinal > 0 and not self.aros: return super().quatro(k, q, rumo, rng, vira)
        gira = (-self.lado.y + self.lado.x + self.lado.z) < 0
        for t in (((0, 1, 2), (0, 2, 3)) if vira else ((1, 2, 3), (1, 3, 0))):
            a, d, e = (q[i] for i in t)
            n = (d - a).cross(e - a)
            if n.length < 1e-5: continue
            n.normalize()
            if gira if self.sinal < 0 else n.dot(rumo) < 0: a, d, n = d, a, -n
            self.pinta(k, a, d, e, n, (a + d + e) / 3, rng)
            if self.sinal < 0:
                self.__dict__.setdefault('pele', []).extend((a, d, e))
                miolo = Vector(((self.x0 + self.x1) / 2, self.y0 + (self.y1 - self.y0) * 0.35, (self.z0 + self.z1) / 2))
                if self.forro: k.tri(*[v + (miolo - v).normalized() * 0.12 for v in (d, a, e)], 'SlateDark')

    def nevado(self, m, n):
        alto = (m.y - self.y0) / (self.y1 - self.y0)
        return alto > 0.86 and n.y > 0.02 or alto > 0.7 and n.y > 0.5


class PeleGelo(PeleFria):
    aros, forro = True, False

    def pinta(self, k, a, d, e, n, m, rng):
        if self.sinal < 0 and self.nevado(m, n): return k.tri(a, d, e, 'Snow')
        alto = (m.y - self.y0) / (self.y1 - self.y0)
        v = (0.9 - alto * 0.55 if self.sinal > 0 else 0.12 + alto * 0.62) + 0.5 * onda(m, 0.22, self.semente) + rng.uniform(-0.12, 0.14)
        cor = tomGelo(max(0.02, min(0.98, v)))
        if self.sinal < 0: k.tri(a, d, e, cor)
        else: rodeia([a, d, e], m, 0.05, k, 'GlacierIce' if v < 0.75 else 'LumeWhite', cor)


class PeleNeve(PeleFria):
    aros, forro = False, True

    def ponto(self, p):
        if self.sinal > 0: return super().ponto(p)
        inteiro = self.passo
        self.passo = inteiro * 0.3
        try: return super().ponto(p)
        finally: self.passo = inteiro

    def pinta(self, k, a, d, e, n, m, rng): k.tri(a, d, e, 'Snow' if self.nevado(m, n) else super().cor(m, n, rng))


def penhasco(o, c, caixa, bocas, pele=PeleGelo, semente=1, raio=(3.0, 2.6), quina=1.8, fundo=0.7, bruto=0.55, passo=1.35, tons=('IceDark', 'Ice'), nome='penhasco'):
    x0, x1, y0, y1, z0, z1 = caixa

    def faz():
        b = bloco(nome)
        p = pele(caixa, raio, quina, fundo, bruto, passo, -1, semente, tons)
        cx, cy, cz = set(), set(), set()
        for eixo, u, y, w in bocas:
            q = (u[0] - 0.02, u[1] + 0.02, y[0] - 0.4, y[1] + 0.02, w - 0.3, w + 0.3) if eixo else (w - 0.3, w + 0.3, y[0] - 0.4, y[1] + 0.02, u[0] - 0.02, u[1] + 0.02)
            p.bloqueios.append((q, 1.3))
            (cx if eixo else cz).update(linhas((), *u, 0.7))
            cy.update(linhas((), *y, 0.7))
            p.bocas.append((bool(eixo), u, y, (w - 0.01, w + 0.01)))
        fura = lambda eixo, m: any((e and eixo == 2 or not e and eixo == 0) and u[0] < (m[0] if e else m[2]) < u[1] and y[0] < m[1] < y[1] and abs((m[2] if e else m[0]) - w) < 0.1 for e, u, y, w in bocas)
        with b.frame(c.x, c.y0, c.z, c.yaw):
            p.desenha(b.k, (cx, cy, cz), lambda eixo, alto, m: not fura(eixo, m), ((0, 0), (0, 1), (2, 0), (2, 1), (1, 1)))
            a0, a1 = min(s.caixa[0] for s in c.salas.values()) - c.te, max(s.caixa[1] for s in c.salas.values()) + c.te
            r0, r1 = min(s.caixa[2] for s in c.salas.values()) - c.te, max(s.caixa[3] for s in c.salas.values()) + c.te
            t = max(s.y + s.h for s in c.salas.values()) + 0.3
            casca = list({tuple(round(w, 2) for w in v): v for v in p.pele}.values())

            def enche(pega, prende_):
                pts = [v for v in casca if pega(v)]
                if len(pts) < 6: return
                meio = sum(pts, Vector()) / len(pts)
                pts = pts[::len(pts) // 90 + 1]
                b.casco([meio + (v - meio) * 0.96 for v in pts] + [prende_(v) for v in pts])
            enche(lambda v: v.y >= t - 0.1, lambda v: Vector((min(max(v.x, x0 + 0.4), x1 - 0.4), t, min(max(v.z, z0 + 0.4), z1 - 0.05))))
            if a0 - x0 > 0.3: enche(lambda v: v.x <= a0, lambda v: Vector((a0, min(v.y, t), min(v.z, z1))))
            if x1 - a1 > 0.3: enche(lambda v: v.x >= a1, lambda v: Vector((a1, min(v.y, t), min(v.z, z1))))
            if r0 - z0 > 0.3: enche(lambda v: v.z <= r0, lambda v: Vector((v.x, min(v.y, t), r0)))
    o.depois.append(faz)


def cava_gelo(o, s, raio=(2.0, 1.8), quina=1.0, semente=None, livres=()): escava(o, s, raio, quina, 0.2, 0.2, 0.95, tons=('IceDark', 'Ice'), brita_=0.0, baixo=0.22, pele=PeleGelo, solo=neveSuja, semente=semente, livres=livres)


pedraFria = ('SlateDark', 'RockDark', 'WolfGray', 'SlateDark')


def perto_de(pts, x, z):
    melhor, total = (1e9, 0.0), 0.0
    comp = sum(math.hypot(c[0] - a[0], c[1] - a[1]) for a, c in zip(pts, pts[1:]))
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        dx, dz = x1 - x0, z1 - z0
        L2 = math.hypot(dx, dz)
        s = min(1.0, max(0.0, ((x - x0) * dx + (z - z0) * dz) / (L2 * L2)))
        d = math.hypot(x - x0 - dx * s, z - z0 - dz * s)
        if d < melhor[0]: melhor = (d, (total + s * L2) / comp)
        total += L2
    return melhor


class Encosta:
    def __init__(self, o, cx, cz, alto, raio, ganho, semente, planos, canais, cumes=()):
        self.cumes = cumes
        self.o, self.cx, self.cz, self.alto, self.raio, self.ganho, self.semente, self.planos, self.canais = o, cx, cz, alto, raio, ganho, semente, planos, canais
        solo = o.terreno
        o.terreno = lambda x, z: solo(x, z) + self.altura(x, z)

    def dist(self, x, z):
        a = math.atan2(x - self.cx, z - self.cz)
        frente, lado, fundo = self.raio
        f = math.cos(a)
        r = lado + ((frente if f > 0 else fundo) - lado) * f * f
        return math.hypot(x - self.cx, z - self.cz) / (r * (1 + 0.1 * ruido(math.cos(a) * 1.7 + self.semente, math.sin(a) * 1.7, 0.3)))

    def cheia(self, x, z):
        d = self.dist(x, z)
        if d >= 1: return 0.0
        k = suave((1 - d) * self.ganho)
        pico = sum(h * math.exp(-((x - mx) / rx) ** 2 - ((z - mz) / rz) ** 2) for mx, mz, rx, rz, h in self.cumes)
        return max(0.0, self.alto * k + k * (pico + 1.1 * ruido(x * 0.14 + self.semente, z * 0.14, 1.7) + 0.55 * ruido(x * 0.38, z * 0.38, self.semente)) + 0.25 * (1 - k) * min(1, 6 * (1 - d)) * ruido(x * 0.5, 2.2, z * 0.5))

    def dentro(self, x, z): return all((z if eixo else x) <= p + 1e-4 for eixo, p in self.planos)

    def vale(self, x, z):
        f = 1.0
        for pts, w0, w1, ladeira_ in self.canais:
            d, s = perto_de(pts, x, z)
            f *= suave((d - (w0 + (w1 - w0) * s) * (1 + 0.16 * ruido(x * 0.4, self.semente, z * 0.4))) / ladeira_)
        return f

    def altura(self, x, z): return self.cheia(x, z) * (1.0 if self.dentro(x, z) else self.vale(x, z))

    def confere(self):
        for c in self.o.corpos:
            for s in c.salas.values():
                topo = s.y + s.h + s.op['cobre'] + 0.12
                x0, x1, z0, z1 = s.caixa
                for x in np.linspace(x0 - c.te, x1 + c.te, 9):
                    for z in np.linspace(z0 - c.te, z1 + c.te, 9):
                        if self.cheia(x + c.x, z + c.z) < topo: return self.o.erro('MORRO BAIXO: o teto de', s.nome, 'sai em (%.1f %.1f): teto %.2f, morro %.2f' % (x + c.x, z + c.z, topo, self.cheia(x + c.x, z + c.z)))

    def eixo(self, qual, a, d, passo):
        fixos = sorted({a, d} | {p for e, p in self.planos if e == qual})
        return [q for q in linhas(fixos, a, d, passo)], fixos

    def desenha(self, nome='encosta', passo=1.15, alcance=19.7):
        def faz():
            b, rng = bloco(nome), random.Random(self.semente)
            X, fx = self.eixo(0, -alcance, alcance, passo)
            Z, fz = self.eixo(1, -alcance, alcance, passo)
            pos = {}
            for i, x in enumerate(X):
                for j, z in enumerate(Z):
                    preso = any(abs(x - q) < 0.01 for q in fx) or any(abs(z - q) < 0.01 for q in fz)
                    pos[i, j] = (x, z) if preso else (x + rng.uniform(-0.24, 0.24) * passo, z + rng.uniform(-0.24, 0.24) * passo)
            self.linhasX = X

            def vert(i, j, dentro_):
                x, z = pos[i, j]
                h = self.cheia(x, z) * (1.0 if dentro_ else self.vale(x, z))
                return Vector((x, h - 0.16 * (1 - suave(h / 0.3)), z)), h
            for i in range(len(X) - 1):
                for j in range(len(Z) - 1):
                    lado = self.dentro((X[i] + X[i + 1]) / 2, (Z[j] + Z[j + 1]) / 2)
                    q = [vert(*w, lado) for w in ((i, j), (i, j + 1), (i + 1, j + 1), (i + 1, j))]
                    for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))):
                        if max(q[w][1] for w in t) < 0.01: continue
                        b.t.tri(*(q[w][0] for w in t), 'Snow')
                        if self.planos and lado and min(q[w][1] for w in t) > 2.5: b.k.tri(*(q[w][0] - Vector((0, 0.2, 0)) for w in t[::-1]), 'SlateDark')
        self.o.depois.append(faz)
        self.confere()

    def rosto(self, eixo, p, u0, u1, boca, semente, relevo_, nome):
        o, (b0, b1, by) = self.o, boca
        ponto_ = (lambda u, y, w: Vector((u, y, p + w))) if eixo else (lambda u, y, w: Vector((p + w, y, u)))
        por = (lambda u: (u, p)) if eixo else (lambda u: (p, u))
        topo = lambda u: self.cheia(*por(u))
        pe = lambda u: self.cheia(*por(u)) * self.vale(*por(u))

        def faz():
            b = bloco(nome)
            pele = PeleNeve((u0, u1, -0.6, 9.0, p - 3, p) if eixo else (p - 3, p, -0.6, 9.0, u0, u1), (0.6, 0.6), 0.3, 0.3, 0.2, 0.55, -1, semente, pedraFria)
            pele.bocas.append((bool(eixo), (b0, b1), (0.04, by), (p - 0.01, p + 0.01)))
            U = linhas([b0, b1], u0, u1, 0.52)
            joelho = by + 0.2
            V = linhas([by], -0.5, joelho, 0.52) + [joelho + 1.0 * q / 9 for q in range(1, 10)]
            g = {}
            for i, u in enumerate(U):
                alto = self.borda(eixo, p, u)
                for j, v in enumerate(V):
                    real = v if v <= joelho else joelho + (v - joelho) * max(0.0, alto - joelho)
                    real = min(real, alto)
                    perto = math.hypot(max(0, b0 - u, u - b1), max(0, real - by))
                    m = suave(perto / 0.8)
                    sai = 0.16 + 0.34 * max(0.0, ruido(u * 0.5, real * 0.5, semente) + 0.4) + 0.26 * ruido(u * 1.3, real * 1.3, semente + 4) + relevo_(u, real)
                    sai = 0.04 * min(1.0, (alto - real) / 0.3) + max(0.02, sai) * m * suave((alto - real) / 0.8) * suave((alto - pe(u)) / 1.6)
                    q = ponto_(u, real, sai)
                    if m < 1: q += pele.desvia(tuple(ponto_(u, real, 0))) * (1 - m)
                    g[i, j] = q
            vira = eixo
            for i in range(len(U) - 1):
                for j in range(len(V) - 1):
                    mu, mv = (U[i] + U[i + 1]) / 2, (V[j] + V[j + 1]) / 2
                    if b0 < mu < b1 and mv < by: continue
                    q = [g[i, j], g[i + 1, j], g[i + 1, j + 1], g[i, j + 1]]
                    for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))):
                        a, d, e = (q[w] for w in t)
                        n = (d - a).cross(e - a)
                        if n.length < 2e-4: continue
                        n.normalize()
                        if not vira: a, d, n = d, a, -n
                        recuo = Vector((0, 0, -0.11)) if eixo else Vector((-0.11, 0, 0))
                        b.k.tri(d + recuo, a + recuo, e + recuo, 'SlateDark')
                        meio = (a + d + e) / 3
                        v = ruido(meio.x * 0.24 + 3, meio.y * 0.3, meio.z * 0.24) + 0.25 * n.y
                        b.k.tri(a, d, e, 'Snow' if n.y > 0.5 else pedraFria[0 if v < 0.02 else 1 if v < 0.34 else 2])
            cortes = sorted({u0, u1, b0, b1})
            for a, d in zip(cortes, cortes[1:]):
                n = max(1, round((d - a) / 1.3))
                for i in range(n):
                    q0, q1 = a + (d - a) * i / n, a + (d - a) * (i + 1) / n
                    base = by if b0 <= (q0 + q1) / 2 <= b1 else -0.5
                    t0, t1 = topo(q0) - 0.1, topo(q1) - 0.1
                    if max(t0, t1) < base + 0.2: continue
                    b.casco([ponto_(u, y, w) for u, t in ((q0, t0), (q1, t1)) for y in (base, max(base + 0.05, t)) for w in (-0.3, 0.24)])
        o.depois.append(faz)

    def borda(self, eixo, p, u):
        L = self.eixo(1 - eixo if eixo == 0 else 0, -19.7, 19.7, 1.15)[0]
        k = max(0, min(len(L) - 2, next((i - 1 for i, q in enumerate(L) if q >= u), len(L) - 2)))
        a, d = L[k], L[k + 1]
        h = lambda v: self.cheia(v, p) if eixo else self.cheia(p, v)
        s = (u - a) / (d - a)
        return h(a) * (1 - s) + h(d) * s

    def aflora(self, n, semente, porte=(0.8, 2.1), menos=(), nome='aflora'):
        def faz():
            rng, feitos, voltas = random.Random(semente), 0, 0
            while feitos < n and voltas < n * 30:
                voltas += 1
                a, d = rng.uniform(0, math.tau), rng.uniform(4.0, 17.5)
                x, z = self.cx + math.sin(a) * d, self.cz + math.cos(a) * d
                h = self.altura(x, z)
                r = rng.uniform(*porte)
                cai = math.hypot(self.altura(x + 0.6, z) - self.altura(x - 0.6, z), self.altura(x, z + 0.6) - self.altura(x, z - 0.6)) / 1.2
                if h < 0.3 or math.hypot(x, z) > 18.6 - r or not self.dentro(x, z) and self.vale(x, z) < 0.75 or rng.random() > 0.25 + cai or any(math.hypot(x - q[0], z - q[1]) < q[2] + r for q in menos): continue
                pedregulho(bloco('%s_%d' % (nome, feitos // 7)), (x, h - r * 0.22, z), (r * rng.uniform(0.9, 1.35), r * rng.uniform(0.55, 0.85), r * rng.uniform(0.8, 1.15)), semente * 50 + voltas, 20, (rng.uniform(0, 360), rng.uniform(-14, 14), 0), pedraFria[feitos % 3:feitos % 3 + 2], True, 'k', 2, h - r * 1.5)
                feitos += 1
        self.o.depois.append(faz)


class Bacia(Encosta):
    def __init__(self, o, montes_, livre, semente):
        self.montes_, self.livre = montes_, livre
        super().__init__(o, 0, 0, 1, (19, 19, 19), 1, semente, (), ())

    def cheia(self, x, z):
        r = math.hypot(x, z)
        f = self.livre(x, z) * (1 - suave((r - 15.5) / 3.4))
        if f <= 0: return 0.0
        h = sum(alto * math.exp(-((x - mx) / rx) ** 2 - ((z - mz) / rz) ** 2) for mx, mz, rx, rz, alto in self.montes_)
        h = h * (1 + 0.35 * ruido(x * 0.2 + self.semente, z * 0.2, 0.7)) + 0.12 * ruido(x * 0.5, 1.3, z * 0.5) - 0.12
        return max(0.0, h * f)

    def dentro(self, x, z): return True

    def confere(self): pass


def lingua(o, pts, w0, w1, y0=0.05, y1=0.115, semente=1, nome='lingua'):
    def faz():
        b, rng = bloco(nome), random.Random(semente)
        curva = suaveFina([(x, 0, z) for x, z in pts], 4)
        n, linhas_ = len(curva), []
        for i, q in enumerate(curva):
            s = i / (n - 1)
            d = curva[min(n - 1, i + 1)] - curva[max(0, i - 1)]
            lado = Vector((d.z, 0, -d.x)).normalized()
            w = (w0 + (w1 - w0) * s) * (1 if i < n - 1 else 0.55)
            linhas_.append([q + lado * (w * v * (1 + (0.14 * math.sin(i * 1.9 + semente) if v < 0 else 0.14 * math.sin(i * 2.3 + 1 + semente)) * (abs(v) > 0.9))) + Vector((0, (y0 + (y1 - y0) * min(1, s * 1.6)) + 0.02 * math.sin(i * 1.3 + v * 4) * (abs(v) < 0.9) - 0.07 * (abs(v) > 0.9), 0)) for v in (-1, -0.72, -0.3, 0.1, 0.5, 0.78, 1)])
        for i in range(n - 1):
            for j in range(6):
                q = [linhas_[i][j], linhas_[i + 1][j], linhas_[i + 1][j + 1], linhas_[i][j + 1]]
                if (q[1] - q[0]).cross(q[2] - q[0]).y < 0: q = q[::-1]
                b.d.quad(*q, 'SnowMid' if (i * 3 + j) % 5 else 'SnowShadow')
    o.depois.append(faz)


def pegadas_de(o, pts, passo=1.15, escala=1.25, y=0.05, nome='pegadas'):
    def faz():
        b = bloco(nome)
        curva = suaveFina([(x, 0, z) for x, z in pts], 8)
        anda, pe = 0.0, 1
        for a, c in zip(curva, curva[1:]):
            anda += (c - a).length
            if anda < passo: continue
            anda, pe, d = 0.0, -pe, (c - a).normalized()
            x, z = c.x + d.z * 0.36 * pe, c.z - d.x * 0.36 * pe
            with b.frame(x, y + 0.045 if z < 12.4 else 0.03, z, math.degrees(math.atan2(d.x, d.z)) + 8 * pe, 0, 0, escala):
                b.d.pol([(math.sin(math.tau * k / 14) * (0.21 + 0.07 * math.cos(math.tau * k / 14)), 0.012, math.cos(math.tau * k / 14) * 0.42) for k in range(14)], 'BossReserved00')
                for k in range(4): b.d.pol([(-0.24 + k * 0.16 + math.sin(math.tau * j / 8) * 0.07, 0.012, 0.56 - 0.03 * abs(k - 1.5) + math.cos(math.tau * j / 8) * 0.09) for j in range(8)], 'BossReserved00')
    o.depois.append(faz)


def arrasto(o, pts, w=0.75, semente=3):
    def faz():
        b = bloco('arrasto')
        curva = suaveFina([(x, 0, z) for x, z in pts], 5)
        for i in range(len(curva) - 1):
            a, c = curva[i], curva[i + 1]
            d = (c - a).normalized()
            lado = Vector((d.z, 0, -d.x))
            f0, f1 = w * (1 + 0.14 * math.sin(i * 1.7)), w * (1 + 0.14 * math.sin(i * 1.7 + 1.7))
            q = [a - lado * f0, c - lado * f1, c + lado * f1, a + lado * f0]
            q = [v + Vector((0, 0.148 if v.z < 12.4 else 0.03, 0)) for v in q]
            if (q[1] - q[0]).cross(q[2] - q[0]).y < 0: q = q[::-1]
            b.d.quad(*q, 'BossReserved00')
        for s in (-1, 1):
            beira_ = [curva[i] + Vector(((curva[min(len(curva) - 1, i + 1)] - curva[max(0, i - 1)]).normalized().z, 0, -(curva[min(len(curva) - 1, i + 1)] - curva[max(0, i - 1)]).normalized().x)) * s * w * 1.12 + Vector((0, 0.02, 0)) for i in range(len(curva))]
            b.d.path(beira_, [0.05 + 0.09 * abs(math.sin(i * 1.3 + s + semente)) for i in range(len(beira_))], 6, 'Snow', (True, True), True)
    o.depois.append(faz)


def pisa(o, pts, w=1.8, solta=(), monte=True, vaos=()):
    chao_de(o).calcada(pts, w, 'terra', curva=3.0, solta=solta, nome='trilha_neve', tons=('SnowShadow',))
    if monte: o.depois.append(lambda: beira_neve(bloco('beira_neve'), pts, w / 2 + 0.12, 0.75, 0.34, vaos=vaos))


def limpo(o, x, z, rx, rz, semente=1): clareira(o, x, z, rx, rz, 'SnowShadow', semente, 24)


def recolhe(o, x, z, folga):
    teto, d = (17.6 if o.nome.startswith('abrigo') else 19.4) - folga, math.hypot(x, z)
    return (x, z) if d <= teto else (x * teto / d, z * teto / d)


def montes(o, *lista):
    lista = [(*recolhe(o, x, z, r * 1.3), r, h) for x, z, r, h in lista]

    def faz():
        for i, (x, z, r, h) in enumerate(lista): deriva(bloco('montes_%d' % (i // 4)), o, x, z, r, h, 11 + i, 1.0 + 0.25 * (i % 3), i * 47)
    o.depois.append(faz)


def lascas(o, *lista, nome='lascas'):
    def faz():
        for i, (x, z, r, h, tomba_) in enumerate(lista):
            b = bloco('%s_%d' % (nome, i // 6))
            a = i * 2.4
            y = o.terreno(x, z)
            pts = cristalGelo(b.k, (x, y - 0.6, z), (x + math.sin(a) * tomba_, y + h, z + math.cos(a) * tomba_), r, 5 + i, 5 + i % 3)
            deriva(b, o, x + 0.25 * r, z + 0.3 * r, r * 1.9, r * 0.6, 7 + i, 1.2, i * 70, 10)
            if h > 0.7: b.casco(pts)
    o.depois.append(faz)


def cacos(o, *lista):
    def faz():
        for i, (x, z, r) in enumerate(lista):
            vs = pedraGelo(bloco('cacos_%d' % (i // 6)).k, (x, o.terreno(x, z) + r * 0.2, z), (r, r * 0.72, r * 0.85), 60 + i)
            if r > 0.5: bloco('cacos_%d' % (i // 6)).casco(vs)
    o.depois.append(faz)


def ossos(o, *itens):
    def faz():
        for nome, x, z, yaw, s, *y in itens: flora(bloco('ossos'), nome, x, y[0] if y else o.terreno(x, z), z, yaw, s, luzes=0, solido=nome.startswith('cranio'), tintas=5, cores_=osso)
    o.depois.append(faz)


def rochedos(o, *lista, tons=('SlateDark', 'RockDark'), nome='rochedos'):
    def faz():
        for i, (x, y, z, rx, ry, rz) in enumerate(lista): pedregulho(bloco('%s_%d' % (nome, i // 3)), (x, y, z), (rx, ry, rz), 400 + i, 22, tons=tons, verde=2, chao=-0.6)
    o.depois.append(faz)


def secas(o, *itens):
    itens = [(*recolhe(o, x, z, h * 0.55), h, tomba_) for x, z, h, tomba_ in itens]

    def faz():
        for i, (x, z, h, tomba_) in enumerate(itens): arvore_morta(bloco('seca_%d' % (i // 3)), x, o.terreno(x, z) - 0.35, z, h, 0.2 + h * 0.018, 30 + i, tomba_)
    o.depois.append(faz)


def arvore_morta(b, x, y, z, h, r, semente, tomba_=0.6, galhos=7, neve=True):
    rng = random.Random(semente)
    g = rng.uniform(0, math.tau)
    pt = lambda t: Vector((x + math.cos(g) * tomba_ * t * t + 0.12 * h * 0.1 * math.sin(t * 7 + semente), y + h * t, z + math.sin(g) * tomba_ * t * t + 0.012 * h * math.sin(t * 5 + semente * 2)))
    b.k.path([pt(i / 8) for i in range(9)], [r * q for q in (1.7, 1.05, 0.92, 0.84, 0.72, 0.58, 0.42, 0.26, 0.08)], 9, 'TreantBark', (True, True), True)
    b.casco([pt(t) + Vector((math.cos(a) * r, 0, math.sin(a) * r)) for t in (0.0, 0.6) for a in (0, 1.57, 3.14, 4.71)])
    for i in range(galhos):
        t = 0.34 + 0.58 * i / galhos
        a, p = i * 2.4 + semente, pt(t)
        L = h * (0.5 - 0.36 * t) * rng.uniform(0.8, 1.2)
        d = Vector((math.cos(a), rng.uniform(0.25, 0.6), math.sin(a)))
        m, f = p + d * L * 0.5, p + d * L + Vector((0, L * 0.12, 0))
        b.k.path([p, m, f], [r * 0.42 * (1.1 - t), r * 0.26 * (1.1 - t), 0.012], 6, 'TreantBark', (False, True), True)
        for s, q in ((-0.9, 0.3), (0.8, 0.55), (-0.6, 0.78)):
            e = m.lerp(f, q)
            b.d.path([e, e + Vector((math.cos(a + s), 0.5, math.sin(a + s))) * L * (0.42 - 0.24 * q)], [r * 0.17 * (1.1 - t) * (1.2 - q), 0.008], 5, 'TreantBark', (False, True), True)
        if neve:
            w = r * (1.1 - t)
            q = [p.lerp(m, 0.4) + Vector((0, w * 0.24, 0)), m + Vector((0, w * 0.2, 0)), m.lerp(f, 0.45) + Vector((0, w * 0.1, 0))]
            b.d.path(q, [0.02, w * 0.22 + 0.01, 0.015], 6, 'Snow', (True, True), True)


def bandeirolas(b, a, c, cai=0.5, n=12, semente=1):
    a, c = Vector(a), Vector(c)
    pt = lambda t: a.lerp(c, t) - Vector((0, cai * math.sin(math.pi * t), 0))
    b.k.path([pt(i / 10) for i in range(11)], 0.012, 5, 'Bone', (True, True), True)
    d = (c - a).normalized()
    for i in range(n):
        t = (i + 0.6) / (n + 0.2)
        p, s = pt(t), d * 0.13
        v = Vector((d.z, 0, -d.x)) * (0.09 * math.sin(i * 1.9 + semente))
        q = [p - s, p + s, p + v - Vector((0, 0.34, 0))]
        cor = ('HullRed', 'Gold', 'BossReserved05', 'EyeWhite', 'JumpOrange')[(i + semente) % 5]
        dupla(b.d, q, cor)


def bicharada(o, *lugares, coleira=16):
    for x, z in lugares: o.posto(x, z, math.degrees(math.atan2(x, z)), 'bicho', coleira)


def quem_tentou(o, x, z, yaw=0, semente=0):
    s, c = math.sin(math.radians(yaw)), math.cos(math.radians(yaw))
    limpo(o, x, z, 2.5, 2.3, 20 + semente)
    o.poe('fogueira', x, z)
    o.poe('mato_roupas', x + 2.05 * c, z - 2.05 * s, yaw, semente=semente)
    o.poe('erm_barraca', x - 2.9 * c, z + 2.9 * s, yaw + 90, semente=semente)


def teto_vagao(c, x0, x1, z0, z1, y, cor='SteelGrayDark', alto=0.72):
    meia, cz = (z1 - z0) / 2, (z0 + z1) / 2
    arco = lambda f, s=0.0: [(cz - math.cos(math.pi * i / 10) * meia * f, y + s + math.sin(math.pi * i / 10) ** 0.8 * alto * f) for i in range(11)]

    def faz(b):
        fora, pe = arco(1.0), y - 0.1
        for x, s in ((x0, -1), (x1, 1)): b.k.pol([(x, h, z) for z, h in ([(z0, pe)] + fora + [(z1, pe)])][::s], cor)
        perfil = [(z0, pe)] + fora + [(z1, pe)]
        for (za, ha), (zb, hb) in zip(perfil, perfil[1:]): b.k.quad((x0, ha, za), (x0, hb, zb), (x1, hb, zb), (x1, ha, za), cor)
        b.k.quad((x0, pe, z0), (x1, pe, z0), (x1, pe, z1), (x0, pe, z1), cor)
        n = max(3, round((x1 - x0) / 1.6))
        aneis = []
        for i in range(n + 1):
            x, k = x0 + 0.04 + (x1 - x0 - 0.08) * i / n, 0.55 if i in (0, n) else 1.0
            g = 0.2 * k * (1 + 0.35 * math.sin(i * 1.9 + x0))
            cima = [(x, h + g * (0.35 + 0.65 * math.sin(math.pi * (j + 1) / 11)), cz + (z - cz) * 1.035) for j, (z, h) in enumerate(fora[1:-1])]
            baixo = [(x, h - 0.02, z) for z, h in fora[1:-1]]
            aneis.append(cima + baixo[::-1])
        b.k.rings(aneis, 'Snow', (True, True), smooth=True)
        for s, z in ((1, z1), (-1, z0)): pingentes(b, (x0 + 0.2, pe + 0.02, z - s * 0.03), (x1 - 0.2, pe + 0.02, z - s * 0.03), 0.3, 2.0, 3 + s)
        b.casco([(x, h, z) for x in (x0, x1) for z, h in [(z0, pe), *fora[::2], (z1, pe)]])
    depois(c, faz)


@predio
def abrigo_neve_a():
    o = Obra('abrigo_neve_a', 'TUNDRA/')
    c = o.corpo('vagao', 1.4, -2.4, 6, fora='erm_vagao', te=0.16, moderno=True, alto=True)
    y = 0.22
    mesa_ = c.sala('restaurante', -6.2, 0.4, -1.65, 1.65, y, 2.7, piso='tabua', parede='erm_dentro', teto='PlankLight', laje=0.45, cobre=0.12)
    leito = c.sala('leito', 0.7, 6.2, -1.65, 1.65, y, 2.7, piso='tabua', parede='erm_dentro', teto='PlankLight', laje=0.45, cobre=0.12)
    c.abre('restaurante', 'leito', 'l', 0.4, 1.3, 2.45, tipo='vao')
    c.porta('restaurante', 'fora', 'n', -0.75, 1.35, 2.45)
    c.porta('leito', 'fora', 's', 1.7, 1.3, 2.45)
    for u in (-5.1, -3.1): c.janela('restaurante', 'n', u, 1.35, 1.0, 1.05)
    for u in (-3.3, -1.0): c.janela('restaurante', 's', u, 1.35, 1.0, 1.05)
    for u in (2.75,): c.janela('leito', 'n', u, 1.35, 1.0, 1.05)
    pinta_portas(c, 'BossReserved05', 'Bone')
    teto_vagao(c, -6.5, 6.5, -1.98, 1.98, y + 2.86)

    def friso_vagao(b):
        for z, s in ((1.81, 1), (-1.81, -1)):
            for h, a, cor in ((2.62, 0.26, 'Bone'), (0.12, 0.2, 'SteelGrayDark')): b.k.tijolo(-6.36, h, min(z, z + s * 0.03), 6.36, h + a, max(z, z + s * 0.03), cor)
            escrita(b, 'EXPRESSO BOREAL', -3.6 if s > 0 else -2.4, 2.75, z + s * 0.04, 0 if s > 0 else 180, 0.19, 'HullRed', placa=(4, 0.26))
        for x, s in ((-6.36, -1), (6.36, 1)):
            b.k.tube((x, 0.35, 0), (x + s * 0.3, 0.35, 0), 0.09, None, 8, 'SteelGrayDark')
            b.k.tijolo(min(x + s * 0.28, x + s * 0.42), 0.18, -0.2, max(x + s * 0.28, x + s * 0.42), 0.52, 0.2, 'SteelGrayDark')
            for z in (-1.0, 1.0):
                b.k.tube((x, 0.4, z), (x + s * 0.3, 0.4, z), 0.07, None, 8, 'SteelGrayLight')
                b.k.tube((x + s * 0.28, 0.4, z), (x + s * 0.34, 0.4, z), 0.2, None, 12, 'SteelGrayDark')
            b.k.tijolo(min(x, x + s * 0.05), 0.22, -0.55, max(x, x + s * 0.05), 2.5, 0.55, 'Bone')
            b.k.tijolo(min(x, x + s * 0.09), 0.26, -0.47, max(x, x + s * 0.09), 2.42, 0.47, 'BossReserved05')
            b.k.tijolo(min(x, x + s * 0.11), 1.35, -0.3, max(x, x + s * 0.11), 2.15, 0.3, 'BossReserved01')
            for z in (-1.35, 1.35):
                b.k.path([(x, 0.7, z), (x + s * 0.1, 0.75, z), (x + s * 0.1, 2.2, z), (x, 2.25, z)], 0.025, 7, 'SteelGrayLight', (True, True), True)
        for x in (-4.6, 5.3): duna(b, x, 0, -2.0, 1.1, 0.6, round(x) + 9, 1.5, 0, 12)
    depois(c, friso_vagao)
    for x, z in ((-4.9, 1.0), (-2.9, 1.0)):
        m = mesa_.poe('mesa_pequena', x, z)
        posta(o, m, (('prato', -0.15, 0.1), ('caneca', 0.2, -0.12), ('vela_mesa', -0.05, -0.2)))
        for s in (-1, 1): mesa_.poe('cadeira', x + s * 0.68, z - 0.02, -90 * s)
    mesa_.encosta('fogao_lenha', 's', -5.1)
    mesa_.teto('lanterna_teto', -3.6, -0.2)
    mesa_.luz(-3.6, 2.0, 0, 'TorchGlow', 9, 0.9)
    mesa_.caixa_saque('mercado', 's', -2.15)
    mesa_.saque(-1.2, -0.3, 'Kitchen')
    leito.canto('beliche', 'nl', 'l')
    leito.canto('beliche', 'sl', 'l')
    leito.encosta('arca', 'n', 1.55)
    leito.encosta('cabide', 's', 3.3)
    leito.teto('lanterna_teto', 3.0, 0.0)
    leito.luz(3.0, 2.0, 0, 'TorchGlow', 8, 0.9)
    leito.saque(3.6, 0.0, 'Bedroom')
    leito.saque(2.2, 0.5, 'Camp')
    c.obra.ponto(mesa_, 'fumaca', '', -5.1, 4.9, -1.1, 0, 0.35, 6)
    depois(c, lambda b: (b.k.tube((-5.1, 3.0, -1.1), (-5.1, 4.7, -1.1), 0.13, None, 12, 'SteelGrayDark'), b.k.rings([[(-5.1 + math.cos(math.tau * i / 12) * r, h, -1.1 + math.sin(math.tau * i / 12) * r) for i in range(12)] for r, h in ((0.2, 4.7), (0.22, 4.76), (0.06, 4.92))], 'SteelGrayDark')))
    g = o.corpo('carga', 9.6, -9.6, -38, fora='erm_carga', te=0.15, moderno=True, alto=True)
    carga = g.sala('carga', -3.0, 3.0, -1.5, 1.5, 0.2, 2.7, piso='tabua', parede='m_tabua', teto='PlankDark', laje=0.4, cobre=0.12)
    g.abre('carga', 'fora', 'n', -0.2, 2.3, 2.45, tipo='vao')
    teto_vagao(g, -3.3, 3.3, -1.8, 1.8, 3.02, 'BossReserved04', 0.6)

    def portao_vagao(b):
        b.k.tube((-3.0, 2.86, 1.72), (3.0, 2.86, 1.72), 0.04, None, 8, 'SteelGrayDark')
        b.k.tijolo(1.2, 0.2, 1.67, 2.98, 2.78, 1.75, 'BossReserved04')
        for a, d in (((1.3, 0.35), (2.88, 2.6)), ((2.88, 0.35), (1.3, 2.6))): b.k.path([(a[0], a[1], 1.77), (d[0], d[1], 1.77)], 0.045, 4, 'PlankDark', (True, True), False)
        for x in (1.4, 2.78): b.k.tijolo(x - 0.05, 2.7, 1.69, x + 0.05, 2.9, 1.78, 'SteelGrayDark')
        for x in (-3.17, -1.05, 1.05, 3.17): b.k.tijolo(x - 0.07, 0.0, -1.73, x + 0.07, 2.95, -1.65, 'SteelGrayDark')
        for x0, x1 in ((-3.1, -1.12), (-0.98, 0.98), (1.12, 3.1)): b.k.path([(x0, 0.25, -1.69), (x1, 2.8, -1.69)], 0.05, 4, 'BossReserved04', (True, True), False)
        for x, s in ((-3.15, -1), (3.15, 1)):
            for z in (-1.56, 0.0, 1.56): b.k.tijolo(min(x, x + s * 0.08), 0.0, z - 0.07, max(x, x + s * 0.08), 2.95, z + 0.07, 'SteelGrayDark')
            for h in (0.5, 0.95, 1.4, 1.85, 2.3): b.k.path([(x, h, 0.45), (x + s * 0.16, h, 0.45), (x + s * 0.16, h, 0.95), (x, h, 0.95)], 0.022, 6, 'SteelGrayLight', (True, True), True)
        b.k.tijolo(-0.95, 1.26, -1.79, 0.95, 1.74, -1.72, 'PlankLight')
        escrita(b, 'LOUÇA FINA', 0, 1.5, -1.8, 180, 0.28, 'HullRed', placa=(1.9, 0.48))
        duna(b, 1.2, 0, -1.9, 1.2, 0.65, 5, 1.7, 0, 12)
        for x in (-2.0, 2.0): b.k.tijolo(x - 0.7, -0.3, -1.5, x + 0.7, -0.19, 1.5, 'SteelGrayDark')
    depois(g, portao_vagao)
    o.caixa(carga, 'ferramentas', 2.2, 0.2, -90)
    carga.canto('sacos_pilha', 'so', 's')
    carga.encosta('caixote', 's', -0.3)
    carga.saque(-1.6, 0.6, 'Tools')
    carga.luz(0, 2.0, 0, 'TorchGlow', 7, 0.8)
    carga.teto('lanterna_teto', 0.0, 0.0)
    tomba(o, 'erm_locomotiva', -10.2, -0.9, -76, -8, 5, -0.3, bloco_='loco')

    def linha():
        b = bloco('trilhos')
        with b.frame(1.4, 0, -2.4, 6):
            for s in (-1, 1):
                b.k.path([(6.9, 0.09, s * 0.72), (12.0, 0.09, s * 0.72)], 0.05, 6, 'Rust', (True, True), False)
                b.k.path([(-6.7, 0.0, s * 0.72 + 0.5), (-6.9 - s * 0.05, 0.5, s * 0.72 + 1.7), (-7.3, 1.5 + s * 0.3, s * 0.72 + 2.5)], 0.05, 6, 'Rust', (True, True), False)
            for i in range(8): b.k.tijolo(7.0 + i * 0.7 + 0.04 * (i % 3), -0.1, -1.15 + 0.06 * (i % 2), 7.24 + i * 0.7 + 0.04 * (i % 3), 0.045, 1.15 - 0.05 * (i % 3), ('PlankDark', 'WoodDark')[i % 2])
        duna(b, -12.6, 0, -0.3, 2.7, 1.15, 5, 1.35, 14)
        duna(b, -15.0, 0, 0.3, 2.3, 1.9, 6)
        duna(b, -7.9, 0, -2.6, 1.3, 0.8, 7)
        b.casco([(-15.0 + math.cos(a) * r, h, 0.3 + math.sin(a) * r) for r, h in ((2.3, 0), (1.1, 1.3)) for a in (0, 0.8, 1.6, 2.4, 3.2, 4.0, 4.8, 5.6)])
        luz(b, -6.6, 1.5, -1.6, 'Ember', 6, 1.3, 0.1, 2)
        luz(b, -14.6, 3.9, 0.3, 'TorchGlow', 9, 1.5)
    o.depois.append(linha)
    for s in (-1, 1): o.ponta_livre(1.4 - 7.3 * math.cos(math.radians(6)) + (s * 0.72 + 2.5) * math.sin(math.radians(6)), 1.5 + s * 0.3, -2.4 + 7.3 * math.sin(math.radians(6)) + (s * 0.72 + 2.5) * math.cos(math.radians(6)))
    o.ponto(None, 'fumaca', '', -12.9, 4.7, -0.2, 0, 0.35, 8)
    m = o.poe('mesa_taverna', -6.4, 4.0, 14)
    posta(o, m, (('pao', -0.65, 0.1), ('pao', -0.1, -0.12), ('lampiao', 0.25, 0.1), ('cesto_pao', 0.65, 0.0)))
    o.depois.append(lambda: luz(bloco('padaria'), -6.2, 1.9, 4.3, 'TorchGlow', 6, 1.2))
    placas_no_poste(o, -8.4, 3.4, 20, (('PÃO QUENTE', 'Bone', 'HullRed', 0), ('SAI DA FORNALHA', 'PlankLight', 'WoodDark', -4)))
    o.poe('fogueira_panela', 2.6, 5.6)
    bancos_de_tora(o, 2.6, 5.6, 2.1, (60, 180, 300))
    limpo(o, 0.4, 4.3, 7.8, 4.0, 11)
    coloca(o, ('mato_recados', 7.0, 3.4, -30, {'semente': 1}), ('erm_treno', -3.6, 7.4, 50, {'semente': 0}), ('pilha_lenha', 5.4, 0.6, 6), ('erm_truque', 14.2, -4.0, 40), ('erm_boneco_neve', 5.2, 9.0, 200, {'semente': 0}), ('erm_esquis', 8.6, 0.9, 6, {'semente': 1}), ('barril', -1.8, 0.75, 0))
    o.caixa(None, 'roupas', -4.6, -6.2, 190)
    for q in ((4.6, 7.4), (-1.6, 6.8), (-6.8, 6.4), (10.8, -3.2), (3.0, -7.6), (-9.0, -5.0)): achado(o, 'Camp', *q)
    pisa(o, [(2.0, 15.6), (2.2, 11.6), (1.4, 7.0)], 1.9, vaos=((1.4, 6.0, 4.4),))
    liga_portas(o, c, [('restaurante', 'n', -0.75)])
    montes(o, (-6.4, -5.2, 1.5, 0.9), (10.4, 5.4, 1.3, 0.7), (-10.0, 8.0, 1.6, 0.9), (-2.4, 12.0, 1.1, 0.6), (13.4, -13.2, 1.6, 1.0), (5.6, -12.2, 1.3, 0.7))
    secas(o, (-13.0, 8.6, 6.0, 0.8), (13.2, 3.6, 5.2, -0.6), (-9.6, -10.4, 6.6, 0.5))
    poste(o, 5.6, 12.0, 0, False)
    placas_no_poste(o, -0.8, 13.8, 10, (('PRÓXIMA PARADA: AQUI', 'BossReserved05', 'EyeWhite', 0),))
    sitio(o, 'nivelado', 17, 7)
    portao(o, 2.0, 15.6, 0, 4)
    o.vistas += [('chegada', (8, 1.8, 15.5), (-2, 1.6, -2)), ('longe', (-24, 6, 34), (-2, 2, -2)), ('loco', (-13.5, 1.9, 6.4), (-10.2, 1.8, -0.9)), ('pao', (-4.0, 1.75, 7.4), (-8.5, 1.4, 0)), ('trilho', (14.5, 2.2, 3.0), (6, 1.4, -6))]
    o.ponto(None, 'gancho', 'entrega', -4.9, 0.05, 5.6, 20)
    o.termina()


def muralha_neve(o, raio, larg, alto, vaos, n=72, nome='muralha'):
    def h(a):
        g = math.degrees(a) % 360
        q = alto(g)
        for c, meia in vaos:
            d = abs((g - c + 180) % 360 - 180)
            q *= suave((d - meia) / 9.0) if d < meia + 9 else 1.0
        return q

    def faz():
        b = bloco(nome)
        rng = random.Random(3)
        trechos, atual = [], []
        for i in range(n + 1):
            a = math.tau * i / n
            if h(a) > 0.12: atual.append(a)
            elif atual: trechos, atual = trechos + [atual], []
        if atual: trechos.append(atual)
        if len(trechos) > 1 and trechos[0][0] == 0.0 and abs(trechos[-1][-1] - math.tau) < 1e-6: trechos = trechos[1:-1] + [trechos[-1] + trechos[0][1:]]
        for t in trechos:
            linhas_ = []
            for a in t:
                q, f = h(a), 1 + 0.05 * math.sin(a * 5) + 0.03 * math.sin(a * 11 + 1)
                w = larg * (0.55 + 0.45 * min(1, q / 1.6))
                perfil = ((-w * 0.5, -0.2), (-w * 0.47, 0.02), (-w * 0.42, q * 0.5), (-w * 0.33, q * 0.9), (-w * 0.1, q * 1.02), (w * 0.2, q * 0.86), (w * 0.6, q * 0.42), (w * 0.95, 0.03), (w * 1.0, -0.2))
                linhas_.append([(math.sin(a) * (raio + u) * f, v * (1 + 0.08 * math.sin(a * 17 + u * 3) * (v > 0.1)), math.cos(a) * (raio + u) * f) for u, v in perfil])
            alisa(b.k, b.k.rings(linhas_, lambda i, k: 'SnowShadow' if k in (1, 8) else ('SnowMid', 'Snow')[(i // 2 + k) % 2] if k == 2 else 'Snow', (True, True), smooth=True))
            for p, q in zip(linhas_, linhas_[1:]): b.casco([l[k] for l in (p, q) for k in (0, 2, 4, 6, 8)])
    o.depois.append(faz)


@predio
def abrigo_neve_b():
    o = Obra('abrigo_neve_b', 'TUNDRA/')
    muralha_neve(o, 11.4, 2.4, lambda g: 1.35 + 1.9 * suave((abs((g - 180 + 180) % 360 - 180) * -1 + 120) / 90), ((0, 13), (112, 9)))

    def avalanche():
        b = bloco('avalanche')
        for i, (x, z, r, h) in enumerate(((-3.8, -12.2, 4.0, 5.2), (3.8, -12.2, 4.0, 4.2), (0.2, -13.0, 4.0, 6.0), (-8.2, -10.8, 2.8, 3.0), (8.0, -11.0, 2.7, 2.6))):
            duna(b, x, 0, z, r, h, 20 + i, 1.15, i * 40, 24)
            b.casco([(x + math.cos(a) * r * f, h * v, z + math.sin(a) * r * f) for f, v in ((0.98, 0), (0.72, 0.5), (0.3, 0.92)) for a in [math.tau * k / 8 for k in range(8)]])
        for i, (x, y, z, yaw, deita, h) in enumerate(((-6.6, 2.6, -12.4, 30, 58, 5.0), (6.2, 2.4, -12.0, -40, 64, 4.4), (-1.8, 4.0, -13.0, 100, 46, 4.2))):
            with b.frame(x, y, z, yaw, deita): arvore_morta(b, 0, -1.6, 0, h + 1.6, 0.24, 50 + i, 0.4, 6, False)
        for i, (x, y, z, r) in enumerate(((-4.6, 0.9, -11.0, 0.85), (2.4, 1.5, -10.8, 0.9), (5.6, 0.5, -10.2, 0.6), (-1.2, 3.4, -11.0, 0.8), (-8.0, 1.4, -9.0, 0.7))): pedraGelo(b.k, (x, y, z), (r, r * 0.8, r * 0.9), 70 + i)
        with b.frame(1.5, 3.2, -11.6, 152, 14, 16): desenha(b, 'erm_gondola', 0, 0, 0)
    o.depois.append(avalanche)
    t = o.torre('iglu', -5.4, -1.2, fora='erm_blocos', te=0.5, n=9, alto=True)
    s = t.disco('iglu', 2.5, 0.1, 2.75, piso='tabua', parede='erm_blocos', teto='SnowMid', laje=0.35, cobre=0.2)
    t.abre('iglu', 'fora', 40, 0, 1.35, 2.4, tipo='vao')

    def cupula(b):
        R, y0 = 3.2, 2.85
        aneis = [[(math.cos(math.tau * (k + 0.5 * (i % 2)) / 24) * R * math.cos(q), y0 + 1.5 * math.sin(q), math.sin(math.tau * (k + 0.5 * (i % 2)) / 24) * R * math.cos(q)) for k in range(24)] for i, q in enumerate([math.radians(v) for v in (0, 16, 33, 50, 67, 82)])]
        b.k.rings([[(x, y0 - 0.14, z) for x, _, z in aneis[0]]] + aneis, lambda i, k: ('SnowMid', 'Snow', 'SnowShadow')[(i * 2 + k // 2) % 3], (True, True), smooth=False)
        for lado in range(9):
            if lado == 1: continue
            with b.frame(0, 0, 0, lado * 40):
                for q in range(5):
                    y0, cortes = 0.06 + q * 0.54, (-1.08, -0.36, 0.36, 1.08) if q % 2 else (-1.08, 0.0, 1.08)
                    for u, v in zip(cortes, cortes[1:]): b.d.tijolo(u + 0.025, y0 + 0.025, 2.97, v - 0.025, y0 + 0.515, 3.06, ('SnowMid', 'Snow', 'SnowShadow')[(q * 2 + lado + round(u * 3)) % 3])
        b.k.tube((0.4, 4.1, -0.5), (0.4, 4.9, -0.5), 0.1, None, 10, 'SteelGrayDark')
        b.casco([p for a in aneis[::2] for p in a[::3]])
    depois(t, cupula)
    o.ponto(None, 'fumaca', '', -5.0, 5.0, -1.7, 0, 0.3, 6)
    s.poe('mato_catre', -1.35, -0.1, 0, semente=0)
    s.poe('mato_catre', 0.25, -1.4, 90, semente=2)
    s.poe('lampiao', -0.3, -0.4)
    s.luz(0, 1.8, 0, 'TorchGlow', 7, 0.8)
    s.saque(0.3, 0.1, 'Bedroom')
    for x, z, yaw, k in ((5.8, -4.6, -52, 0), (7.6, 0.6, -95, 1), (5.6, 5.4, -130, 2), (-7.4, 4.8, 120, 0)): o.poe('erm_barraca', x, z, yaw, semente=k)
    limpo(o, 0.2, 0.2, 9.0, 8.4, 11)
    o.poe('fogueira_panela', 0.4, 0.6)
    bancos_de_tora(o, 0.4, 0.6, 2.2, (45, 135, 225, 315))

    def bancada():
        b = bloco('bancada')
        with b.frame(0.2, 0, -7.2, 0):
            almofadaNeve(b.k, 0, 0, 0, 4.6, 0.95, 0.84, 0.14, 5)
            b.solido(-2.3, 0, -0.47, 2.3, 0.84, 0.47)
            b.k.tijolo(-2.15, 0.84, -0.36, 2.15, 0.9, 0.36, 'PlankLight')
        b.k.tube((-1.6, -0.3, -3.6), (-1.6, 6.4, -3.6), 0.07, 0.05, 9, 'BarkLight', solid=True)
        for alvo in ((5.8, 1.68, -4.6), (7.6, 1.68, 0.6), (-7.4, 1.68, 4.8), (5.6, 1.68, 5.4)): bandeirolas(b, (-1.6, 6.3, -3.6), alvo, 0.7, 13, round(alvo[0]))
        for x, nome in ((-1.7, 'potes'), (-0.7, 'pao'), (0.4, 'panelao'), (1.5, 'lampiao')):
            if nome in acervo: desenha(b, nome, x, 0.902, -7.2)
        luz(b, 1.5, 1.7, -6.8, 'TorchGlow', 7, 1.4)
    o.depois.append(bancada)
    coloca(o, ('erm_esquis', -2.2, 7.9, 10, {'semente': 0}), ('erm_treno', 2.9, 8.0, 70, {'semente': 1}), ('mato_recados', -4.4, 7.4, 150, {'semente': 0}), ('erm_boneco_neve', 3.4, -6.6, 20, {'semente': 2}), ('pilha_lenha', 3.4, 3.8, 40), ('erm_placa', -3.4, 13.6, 14, {'semente': 3}))
    o.caixa(None, 'roupas', 7.8, -2.2, -80)
    o.caixa(None, 'mercado', -3.4, -6.8, 20)
    o.caixa(None, 'ferramentas', -8.2, 2.2, 95)
    for q in ((2.6, -2.8), (-2.2, 3.0), (4.4, 2.0), (3.6, 6.8), (-2.6, -4.8), (0.6, -5.8), (6.8, 3.2), (-4.8, 2.6)): achado(o, 'Camp', *q)
    pisa(o, [(0, 15.8), (0.2, 12.0), (0.2, 7.0)], 2.0, vaos=((0, 8.0, 4.0),))
    montes(o, (-13.4, 9.6, 1.4, 0.8), (13.6, 8.4, 1.6, 0.9), (4.0, 14.6, 1.0, 0.5))
    secas(o, (14.4, 1.0, 5.6, 0.7), (-14.6, 2.4, 6.4, -0.6))
    poste(o, 3.6, 10.2, 0, False)
    sitio(o, 'nivelado', 17, 7)
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('chegada', (3.6, 1.8, 17), (-0.6, 2.2, -8)), ('longe', (25, 8, 36), (0, 2.4, -4)), ('roda', (4.0, 1.9, 7.4), (-2.0, 1.6, -9)), ('iglu', (-1.4, 1.75, 3.2), (-5.6, 1.6, -1.4)), ('gondola', (3.4, 1.8, -5.4), (1.2, 4.4, -12))]
    o.ponto(None, 'gancho', 'entrega', 2.6, 0.05, 3.0, 0)
    o.termina()


@predio
def abrigo_neve_c():
    o = Obra('abrigo_neve_c', 'TUNDRA/')
    c = o.corpo('navio', 0.6, -2.2, 14, fora=[(2.9, 'erm_porao'), (None, 'erm_navio')], te=0.2, moderno=True, alto=True)
    y, yc, yp = 0.22, 3.1, 6.1
    porao = c.sala('porao', -5.0, 3.2, -2.0, 2.0, 0.2, 2.6, piso='grade', parede='erm_porao', teto='SteelGrayLight', laje=0.35, cobre=0.0)
    conves = c.sala('conves', -1.55, 5.4, -2.5, 2.5, yc, ceu=True, piso='tabua', laje=0.3)
    popa = c.sala('popa', -9.0, -6.65, -2.2, 2.2, yc, ceu=True, piso='tabua', laje=0.3)
    cabine = c.sala('cabine', -6.45, -1.75, -2.1, 2.1, yc, 2.6, piso='tabua', parede='erm_dentro', teto='PlankLight', laje=0.3, cobre=0.1)
    ponte = c.sala('ponte', -6.45, -1.75, -2.1, 2.1, yp, ceu=True, piso='tabua', laje=0.3)
    c.abre('porao', 'fora', 'n', -1.4, 1.7, 2.4, tipo='vao')
    c.porta('cabine', 'conves', 'l', 0.95, 1.3, 2.42)
    c.porta('cabine', 'popa', 'o', 1.15, 1.3, 2.42)
    for l, u in (('n', -5.2), ('n', -3.2), ('s', -4.35)): c.janela('cabine', l, u, 1.1, 0.95, 1.05)
    pinta_portas(c, 'JumpOrange', 'EyeWhite')
    c.escada('fora', 'conves', 3.6, 2.5 + 4.95, 's', 1.5, material='madeira', guarda='madeira')
    c.escada('conves', 'ponte', -1.75 + 4.5, -1.35, 'o', 1.4, material='ferro', guarda='ferro')
    c.guardas.append(('ferro', [[(-1.85, yp, -0.45), (-1.85, yp, 2.0), (-6.35, yp, 2.0), (-6.35, yp, -2.0), (-2.3, yp, -2.0)]]))
    us = (-9.8, -9.3, -8.0, -6.0, -4.0, -2.4, -0.4, 1.2, 2.75, 4.45, 6.0, 7.6, 9.2, 10.6, 11.3)

    def meia(x, h):
        cheio = 2.95 - 0.34 * (1 - min(1, max(0, h) / 3.1)) ** 1.6
        if h < 0: cheio += 0.5 * h
        if x > 2.75: cheio *= max(0.012, 1 - ((x - 2.75) / (8.3 + 0.35 * min(1.3, h / 3.1))) ** 2.1)
        if x < -6: cheio *= max(0.4, 1 - 0.6 * ((-6 - x) / 3.8) ** 2.6)
        return cheio
    proa = lambda x, h: x + (max(0, x - 6) / 5.3) * (h - 3.1) * 0.42
    niveis = (-0.7, 0.2, 1.25, 1.5, 3.1, 4.0)

    def sobe(x, h): return h + (max(0, x - 5.0) * 0.12 if h > 3 else 0)

    def casco(b):
        k = b.k
        cor = lambda j, i: ('BossReserved04', 'BossReserved04', 'EyeWhite', 'JumpOrange', 'JumpOrange')[j]
        for s in (-1, 1):
            for i, (a, d) in enumerate(zip(us, us[1:])):
                for j, (h0, h1) in enumerate(zip(niveis, niveis[1:])):
                    if s > 0 and a >= -2.41 and d <= -0.39 and h0 < 2.6:
                        if h0 < 1.5: continue
                        h0 = 2.75
                    if s > 0 and a >= 2.7 and d <= 4.5 and h0 >= 3.05: continue
                    q = [(proa(x, h), sobe(x, h), s * meia(x, h)) for x, h in ((a, h0), (d, h0), (d, h1), (a, h1))]
                    k.quad(*(q if s > 0 else q[::-1]), cor(j, i))
                    e = [(x, h, z - s * 0.13) for x, h, z in q]
                    b.casco(q + e)
                    k.quad(*(e[::-1] if s > 0 else e), 'EyeWhite' if j == 4 else 'SteelGrayDark')
                    if j == 4:
                        k.path([(q[3][0], q[3][1], q[3][2] - s * 0.065), (q[2][0], q[2][1], q[2][2] - s * 0.065)], 0.1, 7, 'EyeWhite', (True, True), False)
            for x, y0, y1 in ((2.75, 3.1, 4.0), (4.45, 3.1, 4.0)):
                if s > 0:
                    z = meia(x, 3.5)
                    k.tijolo(x - 0.06, y0 - 0.05, z - 0.2, x + 0.06, y1 + 0.05, z + 0.06, 'EyeWhite')
        for x0, x1 in ((3.5, 7.2), (7.2, 11.0), (-9.6, -5.3)): b.casco([(x, h, s * max(0.01, meia(x, h) - 0.16)) for x in (x0, (x0 + x1) / 2, x1) for h in (-0.5, 1.4, 2.75) for s in (-1, 1)])
        x = us[0]
        for j, (h0, h1) in enumerate(zip(niveis, niveis[1:])):
            q = [(x, h0, -meia(x, h0)), (x, h0, meia(x, h0)), (x, h1, meia(x, h1)), (x, h1, -meia(x, h1))]
            k.quad(*q, cor(j, 0)), k.quad(*[(u + 0.1, v, w) for u, v, w in q][::-1], 'EyeWhite')
            b.casco(q + [(u + 0.13, v, w) for u, v, w in q])
        k.path([(x + 0.05, 4.0, -meia(x, 4.0)), (x + 0.05, 4.0, meia(x, 4.0))], 0.1, 7, 'EyeWhite', (True, True), False)
        k.path([(proa(11.3, h), sobe(11.3, h), 0) for h in niveis] + [(proa(11.3, 4.0) + 0.05, 4.95, 0)], 0.11, 7, 'SteelGrayDark', (True, True), False)
        for lado, x0, x1 in (('p', 5.4, 11.3), ('t', -9.75, -9.0)):
            pts = [u for u in us if x0 < u < x1]
            pts = [x0] + pts + [x1]
            for a, d in zip(pts, pts[1:]):
                q = [(proa(v, 3.1) - 0.05 * (v > 11), yc, w * max(0.01, meia(v, 3.1) - 0.06)) for v, w in ((a, -1), (a, 1), (d, 1), (d, -1))]
                k.quad(*q, 'PlankDark'), k.quad(*[(u, yc - 0.14, w) for u, v, w in q][::-1], 'SteelGrayDark')
                b.casco(q + [(u, yc - 0.25, w) for u, v, w in q])
        for s in (-1, 1):
            for x0, x1, dentro_ in ((-1.55, 5.4, 2.5), (-9.0, -6.65, 2.2), (-6.65, -1.55, 2.3)):
                pts = [x0] + [u for u in us if x0 + 0.05 < u < x1 - 0.05] + [x1]
                for a, d in zip(pts, pts[1:]):
                    q = [(a, yc, s * (dentro_ - 0.02)), (d, yc, s * (dentro_ - 0.02)), (d, yc, s * (meia(d, 3.1) - 0.06)), (a, yc, s * (meia(a, 3.1) - 0.06))]
                    k.quad(*(q[::-1] if s > 0 else q), 'PlankDark'), k.quad(*[(u, yc - 0.14, w) for u, v, w in (q if s > 0 else q[::-1])], 'SteelGrayDark')
                    b.casco(q + [(u, yc - 0.25, w) for u, v, w in q])
        zf = meia(-1.4, 1.2)
        for x0, x1, y0, y1 in ((-2.42, -2.22, -0.3, 2.8), (-0.58, -0.38, -0.3, 2.8), (-2.42, -0.38, 2.58, 2.8), (-2.42, -0.38, -0.3, 0.215)):
            k.tijolo(x0, y0, 2.18, x1, y1, zf + 0.16, 'SteelGrayDark')
            b.solido(x0, y0, 2.18, x1, y1, zf + 0.16)
        for i in range(9): b.d.tube((-2.5 + 0.27 * i, 2.86, zf + 0.1), (-2.5 + 0.27 * i, 2.86, zf + 0.19), 0.05, 0.03, 7, 'JumpOrange')
        for x in (-7.2, 5.6):
            z = meia(x, 2.3)
            for s in (-1, 1):
                k.tube((x, 2.3, s * (z - 0.05)), (x, 2.3, s * (z + 0.05)), 0.3, None, 16, 'SteelGrayDark')
                k.tube((x, 2.3, s * (z + 0.05)), (x, 2.3, s * (z + 0.06)), 0.22, None, 16, 'BossReserved01')
        for s in (-1, 1):
            z = (meia(7.6, 3.6) + meia(6.0, 3.6)) / 2
            giro = math.degrees(math.atan2(meia(6.0, 3.6) - meia(7.6, 3.6), 1.6))
            with b.frame(proa(6.8, 3.6), 3.75, s * (z + 0.03), (giro if s > 0 else 180 - giro)): escrita(b, 'URSA', 0, 0, 0.012, 0, 0.42, 'EyeWhite')
        k.tube((-4.4, yp, -1.2), (-4.4, yp + 4.6, -1.2), 0.09, 0.05, 9, 'EyeWhite', solid=True)
        k.tube((-5.4, yp + 3.0, -1.2), (-3.4, yp + 3.0, -1.2), 0.04, None, 7, 'EyeWhite')
        bandeirolas(b, (-4.4, yp + 4.5, -1.2), (11.2, 4.9, 0.0), 0.5, 22, 2)
        bandeirolas(b, (-4.4, yp + 4.5, -1.2), (-9.7, 4.0, 0.0), 0.3, 9, 4)
        almofadaNeve(k, 8.2, yc - 0.02, 0, 2.4, 1.9, 0.3, 0.8, 2)
    depois(c, casco)
    bancada = porao.encosta('mesa_cozinha', 's', 1.9)
    posta(o, bancada, (('potes', -0.4, 0),))

    def horta(b):
        for x0, x1, tipo in ((-4.8, -2.6, 'tulipas'), (-1.9, 0.6, 'sitio')):
            jardim.canteiro_de(b, [(x0, -1.9), (x1, -1.9), (x1, -0.85), (x0, -0.85)], tipo, 'madeira', h=0.34, y=y, semente=round(x1 * 3), cheio=0.3)
            b.solido(x0, y, -1.95, x1, y + 0.36, -0.8)
            m = (x0 + x1) / 2
            b.k.tijolo(m - 0.8, 2.46, -1.6, m + 0.8, 2.56, -1.15, 'SteelGrayDark')
            b.g.tijolo(m - 0.74, 2.44, -1.54, m + 0.74, 2.462, -1.21, 'Flash')
            for u in (-0.6, 0.6): b.k.tube((m + u, 2.55, -1.38), (m + u, 2.83, -1.38), 0.02, None, 6, 'SteelGrayDark')
            luz(b, m, 2.2, -1.2, 'TorchGlow', 7, 1.7)
    depois(c, horta)
    porao.caixa_saque('mercado', 'l', 0.9)
    porao.encosta('estante_potes', 'n', 0.9)
    porao.canto('mato_catre', 'no', 'o', semente=1)
    porao.luz(-0.6, 2.2, 0.4, 'TorchGlow', 8, 1.4)
    porao.saque(-3.4, -0.3, 'Kitchen')
    porao.saque(1.4, 0.2, 'Camp')
    cabine.canto('beliche', 'so', 's')
    cabine.encosta('fogao_lenha', 's', -2.75)
    cabine.encosta('mesa_pequena', 'n', -4.2)
    cabine.teto('lanterna_teto', -4.0, 0.0)
    cabine.luz(-4.0, 2.0, 0, 'TorchGlow', 9, 1.0)
    cabine.saque(-3.6, 0.6, 'Bedroom')
    ponte.poe('timao', -2.7, 0.7, -90)
    ponte.saque(-4.0, 1.0, 'Hunting')
    o.caixa(popa, 'ferramentas', -8.3, -1.3, 0)
    c.obra.ponto(cabine, 'fumaca', '', -5.75, 8.4, 0.9, 0, 0.35, 6)
    depois(c, lambda b: (b.k.tube((-5.75, yp - 0.02, 0.9), (-5.75, yp + 2.0, 0.9), 0.28, 0.24, 14, 'JumpOrange', solid=True), b.k.tube((-5.75, yp + 1.5, 0.9), (-5.75, yp + 1.8, 0.9), 0.275, 0.262, 14, 'EyeWhite'), b.k.tube((-5.75, yp + 2.0, 0.9), (-5.75, yp + 2.14, 0.9), 0.2, 0.2, 14, 'SteelGrayDark')))
    lascas(o, (13.6, -5.8, 0.8, 2.6, 0.9), (14.4, -3.4, 0.6, 1.9, -0.8), (12.6, -7.6, 0.7, 1.8, 0.9), (15.0, -6.6, 0.5, 1.3, 0.6), (11.4, -9.0, 0.6, 1.4, -0.7))
    cacos(o, (10.8, -0.6, 0.8), (12.4, -1.4, 0.6), (8.6, -8.6, 0.8), (-10.4, 3.6, 0.7), (6.4, -8.8, 0.55), (-12.0, -1.0, 0.8))
    montes(o, (-10.8, 1.2, 1.7, 0.95), (-3.6, -6.4, 1.5, 0.8), (3.2, -7.6, 1.6, 0.9), (-13.0, 6.4, 1.3, 0.7), (11.2, 6.6, 1.4, 0.8), (7.4, 1.2, 1.0, 0.6))
    o.poe('fogueira_panela', -1.6, 7.6)
    bancos_de_tora(o, -1.6, 7.6, 2.1, (0, 90, 180, 270))
    limpo(o, -0.6, 6.2, 6.4, 4.0, 11)
    coloca(o, ('erm_treno', 6.6, 9.4, -60, {'semente': 1}), ('erm_barraca', -7.4, 7.6, 100, {'semente': 1}), ('pilha_lenha', -4.6, 3.2, 14), ('mato_recados', -4.4, 11.0, 150, {'semente': 1}), ('ancora', 10.4, 4.0, 120), ('erm_boneco_neve', 3.4, 11.4, 190, {'semente': 1}))
    o.caixa(None, 'roupas', 7.8, 5.2, -50)
    for q in ((2.0, 8.8), (-4.2, 8.6), (-1.0, 10.8), (8.6, 7.6), (-6.4, 5.0), (0.6, -7.8)): achado(o, 'Camp', *q)
    pisa(o, [(0.4, 15.6), (0.2, 12.6), (-0.4, 9.8)], 1.9, vaos=((-0.6, 8.6, 3.6),))
    liga_portas(o, c, [('porao', 'n', -1.4)])
    secas(o, (-13.8, 9.4, 5.8, 0.7), (13.4, 10.6, 6.2, -0.7))
    placas_no_poste(o, 3.0, 13.6, -12, (('NAVIO ENCALHADO', 'Bone', 'WoodDark', 0), ('O MAR FOI EMBORA', 'PlankLight', 'WoodDark', 4)))
    poste(o, -3.0, 12.6, 0, False)
    neva(o, 0.24, menos=((3.0, -4.5, 1.7), (1.2, -4.1, 1.7), (-1.6, -3.7, 1.3)))
    sitio(o, 'nivelado', 17, 7)
    portao(o, 0.4, 15.6, 0, 4)
    o.vistas += [('chegada', (10, 2.0, 14.5), (0, 3.0, -2)), ('longe', (-24, 7, 34), (0, 3, -2)), ('proa', (15.4, 2.0, 3.0), (6, 3.0, -4)), ('entrada', (-2.4, 1.75, 5.6), (-1.6, 1.6, -3)), ('conves', (6.8, 5.0, -3.6), (-4, 4.6, -1.6))]
    o.ponto(None, 'gancho', 'entrega', 1.4, 0.05, 8.4, 0)
    o.termina()


@predio
def abrigo_neve_d():
    o = Obra('abrigo_neve_d', 'TUNDRA/')
    c = o.corpo('capela', -1.4, -3.4, fora='erm_gelo', te=1.0)
    op = dict(piso='batido', parede='erm_gelo', teto='IceDark', cobre=1.0)
    nave = c.sala('nave', -3.8, 3.8, -8.0, 4.4, 0.08, 6.0, **op)
    lado = c.sala('dormitorio', 5.0, 9.4, -4.8, 4.4, 0.08, 3.4, **op)
    c.abre('nave', 'fora', 'n', 0, 2.8, 3.5, 'vao')
    c.abre('nave', 'dormitorio', 'l', -2.4, 2.4, 3.1, 'vao')
    c.abre('dormitorio', 'fora', 'n', 7.2, 1.9, 2.7, 'vao')
    cava_gelo(o, nave, (2.8, 2.6), 1.0, livres=((-2.5, 2.5, 1.5, 6.1, -8.3, -7.4),))
    cava_gelo(o, lado, (1.6, 1.3), 0.7)
    penhasco(o, c, (-8.6, 12.2, -0.3, 11.5, -10.6, 5.42), ((1, (-1.42, 1.42), (0.06, 3.6), 5.42), (1, (6.23, 8.17), (0.06, 2.8), 5.42)), PeleGelo, 5, (3.6, 4.6), 2.2, 0.8, 0.8, 1.4)

    def fachada(b):
        z = 5.42
        for s in (-1, 1):
            for i, (x, h, r) in enumerate(((2.3, 6.6, 0.62), (3.7, 8.8, 0.8), (5.3, 6.4, 0.75))):
                if s > 0 and i == 2: continue
                b.casco(cristalGelo(b.k, (s * x, -0.6, z + 0.35), (s * (x + 0.25), h, z + 0.05), r, 11 + i * 3 + s, 6))
        for a, d, r in (((-1.9, 3.5, z + 0.35), (0.1, 5.9, z + 0.3), 0.42), ((1.9, 3.5, z + 0.35), (-0.1, 5.9, z + 0.3), 0.42)): cristalGelo(b.k, a, d, r, 41, 6)
        pingentes(b, (-1.35, 3.9, z + 0.3), (1.35, 3.9, z + 0.3), 0.55, 3.0, 4, 0.05)
        for i, (a, d, r) in enumerate((((-6.4, 5.0, -5.6), (-7.6, 15.4, -6.4), 1.5), ((0.2, 8.0, -6.6), (0.6, 18.4, -7.2), 1.9), ((5.8, 7.0, -5.6), (6.8, 14.8, -6.2), 1.5), ((9.6, 4.0, -3.6), (11.2, 12.0, -4.2), 1.25), ((-3.4, 8.0, -2.4), (-3.9, 14.2, -2.6), 1.15), ((3.4, 8.0, -1.0), (3.9, 13.0, -0.8), 1.0))): cristalGelo(b.k, a, d, r, 61 + i * 2, 6 + i % 2)
        for i, (x, y, w, rx, ry, rz) in enumerate(((-8.8, 1.0, 3.0, 1.7, 1.8, 1.7), (12.2, 1.1, 2.4, 1.6, 1.8, 1.9), (-9.0, 1.2, -4.6, 1.7, 2.2, 2.4), (12.4, 1.2, -6.0, 1.7, 2.0, 2.3), (1.6, 1.2, -11.0, 2.8, 2.3, 1.6))): b.casco(pedraGelo(b.k, (x, y, w), (rx, ry, rz), 90 + i, 17))
        b.k.box((0, 7.35, z + 0.32), (0.2, 2.6, 0.2), 'BarkLight')
        b.k.box((0, 7.9, z + 0.32), (1.35, 0.2, 0.2), 'BarkLight')
        almofadaNeve(b.d, 0, 8.0, z + 0.32, 1.38, 0.24, 0.1, 0.08, 2)
        luz(b, 0, 3.2, z + 1.4, 'TorchGlow', 7, 1.2)
    depois(c, fachada)

    def rosacea(b):
        cx, cy, z = 0, 4.05, -7.55
        aneis = [(0.34, 0.0), (0.95, 0.26), (1.6, 0.0), (2.0, 0.196)]
        cores = ('LumeWhite', 'Crystal', 'LumeCyan', 'LumeBlue', 'BossReserved03')
        n = 16
        pt = lambda r, a, q=0.0: (cx + math.sin(a) * r, cy + math.cos(a) * r, z + q)
        for i in range(n):
            a0, a1 = math.tau * i / n, math.tau * (i + 1) / n
            f = 0.03
            b.g.pol([pt(0.02, a0 + 0.19, 0.12), pt(0.4, a1 - f * 2, 0.1), pt(0.4, a0 + f * 2, 0.1)], cores[0])
            b.g.quad(pt(0.46, a0 + f, 0.08), pt(0.46, a1 - f, 0.08), pt(1.1, a1 - f, 0.05), pt(1.1, a0 + f, 0.05), cores[1 + i % 2])
            b.g.pol([pt(1.17, a0 + f, 0.05), pt(1.17, a1 - f, 0.05), pt(1.75, a1 - f, 0.03), pt(1.95, (a0 + a1) / 2, 0.03), pt(1.75, a0 + f, 0.03)], cores[2 + i % 3])
        b.k.pol([pt(2.12, -math.tau * i / 24, -0.02) for i in range(24)][::-1], 'BossReserved07')
        b.k.pol([pt(2.12, -math.tau * i / 24, -0.02) for i in range(24)], 'BossReserved07')
        volta = [pt(2.14, math.tau * i / 24) for i in range(25)]
        b.k.path(volta, 0.16, 7, 'GlacierIce', (True, True), False)
        for r in (0.43, 1.135): b.k.path([pt(r, math.tau * i / 24, 0.06) for i in range(25)], 0.045, 6, 'GlacierIce', (True, True), False)
        for i in range(n): b.k.path([pt(0.43, math.tau * i / n, 0.07), pt(2.1, math.tau * i / n, 0.02)], 0.035, 5, 'GlacierIce', (False, False), False)
        luz(b, 0, 3.8, -5.4, 'LumeCyan', 13, 1.5, 0.02, 0.4)
    depois(c, rosacea)
    nave.poe('altar', 0, -5.6, 0)
    nave.encosta('erm_orgao', 'o', -5.0)
    for z in (-2.6, -0.8, 1.0):
        nave.poe('banco_capela', -1.95, z, 180)
        if z > -1: nave.poe('banco_capela', 1.95, z, 180)
    nave.poe('velas_grupo', -1.6, -5.4)
    nave.poe('velas_grupo', 1.6, -5.4)
    nave.poe('castical_alto', 2.6, -5.8)
    nave.luz(0, 3.4, 1.6, 'LumeBlue', 10, 1.6)
    nave.luz(0, 1.9, -4.2, 'TorchGlow', 6, 0.7)
    nave.saque(0, -4.0, 'Church')
    nave.saque(2.6, 2.8, 'Camp')
    lado.canto('mato_catre', 'sl', 's', semente=0)
    lado.poe('mato_catre', 7.4, -3.6, 0, semente=2)
    lado.poe('braseiro', 8.75, -0.1)
    lado.luz(7.4, 2.1, -0.4, 'TorchGlow', 9, 1.0)
    lado.poe('mesa_taverna', 8.75, 1.9, 90)
    lado.poe('banco', 7.95, 1.9, 90)
    o.caixa(lado, 'farmacia', 8.85, -1.6, -90)
    lado.saque(6.2, -1.4, 'Bedroom')
    lado.saque(6.2, -3.9, 'Clothing')
    o.poe('fogueira_panela', 7.2, 9.4)
    bancos_de_tora(o, 7.2, 9.4, 2.1, (60, 180, 300))
    limpo(o, 5.4, 7.4, 5.2, 3.8, 11)

    def sino():
        b = bloco('sino')
        with b.frame(-7.0, 0, 7.6, 24):
            for s in (-1, 1): b.k.tube((s * 1.15, -0.3, 0), (s * 0.95, 3.5, 0), 0.13, 0.11, 9, 'BarkLight', solid=True)
            b.k.tube((-1.4, 3.4, 0), (1.4, 3.4, 0), 0.12, None, 9, 'BarkLight')
            almofadaNeve(b.d, 0, 3.48, 0, 2.9, 0.26, 0.13, 0.12, 4)
            b.k.tube((0, 3.35, 0), (0, 2.95, 0), 0.05, None, 8, 'SteelGrayDark')
            b.k.rings([[(math.cos(math.tau * i / 18) * r, h, math.sin(math.tau * i / 18) * r) for i in range(18)] for r, h in ((0.08, 3.0), (0.24, 2.94), (0.3, 2.75), (0.33, 2.45), (0.42, 2.2), (0.47, 2.12), (0.4, 2.14), (0.27, 2.45), (0.2, 2.8))], 'Brass', (True, True), smooth=True)
            b.k.tube((0, 2.8, 0), (0, 2.12, 0), 0.03, 0.07, 8, 'SteelGrayDark')
            b.k.path([(0, 2.14, 0), (0.05, 1.5, 0.04), (0.0, 1.15, 0.0)], 0.014, 5, 'Rope', (True, True), True)
            pingentes(b, (-1.2, 3.3, 0), (1.2, 3.3, 0), 0.3, 2.4, 6)
    o.depois.append(sino)
    o.ponta_livre(-7.0, 1.15, 7.6)
    coloca(o, ('erm_treno', 11.4, 7.2, -30, {'semente': 0}), ('mato_recados', 5.0, 13.0, 16, {'semente': 1}), ('erm_boneco_neve', -4.6, 10.2, 170, {'semente': 2}), ('pilha_lenha', 11.2, 3.4, 0))
    o.caixa(None, 'ferramentas', 10.8, 10.2, -130)
    o.caixa(None, 'mercado', -8.6, 5.0, 60)
    for q in ((5.2, 11.4), (9.4, 7.0), (-5.6, 5.6), (-2.8, 11.6), (3.8, 6.4), (-9.6, 9.4)): achado(o, 'Camp', *q)
    pisa(o, [(-1.4, 15.6), (-1.4, 9.0), (-1.4, 4.2)], 2.4, vaos=((4.0, 7.4, 5.4), (-1.4, 3.6, 2.6)))
    liga_portas(o, c, [('nave', 'n', 0), ('dormitorio', 'n', 7.2)])
    lascas(o, (-11.6, 2.6, 0.8, 3.0, -0.9), (-10.4, 4.0, 0.5, 1.7, 0.6), (13.0, 0.8, 0.7, 2.4, 0.8), (13.8, 3.2, 0.45, 1.4, 0.5))
    cacos(o, (-12.4, 5.6, 0.8), (14.2, 5.2, 0.7), (-4.2, 6.6, 0.5))
    montes(o, (-12.8, 9.4, 1.5, 0.8), (13.4, 11.2, 1.4, 0.7), (1.6, 13.4, 0.9, 0.45))
    secas(o, (-13.4, 12.0, 5.4, 0.6))
    poste(o, 0.9, 12.4, 0, False)
    sitio(o, 'nivelado', 17, 7)
    portao(o, -1.4, 15.6, 0, 4)
    o.vistas += [('chegada', (4.4, 1.8, 15.6), (-1.6, 3.6, -1)), ('longe', (-24, 7, 34), (0, 4, -3)), ('nave', (-1.4, 1.85, 0.2), (-1.4, 3.2, -11), 15), ('orgao', (0.9, 1.8, -5.6), (-5.4, 1.9, -8.4)), ('quarto', (5.8, 1.75, 2.0), (6.2, 1.2, -7))]
    o.ponto(None, 'gancho', 'entrega', 5.0, 0.05, 7.0, 0)
    o.termina()


def raizama(b, topo, n, semente, evita=()):
    rng = random.Random(semente)
    for i in range(n):
        a = math.tau * (i + rng.uniform(-0.2, 0.2)) / n
        if any(abs((math.degrees(a) - c + 180) % 360 - 180) < m for c, m in evita): continue
        r = rng.uniform(0.3, 0.46)
        pts = []
        for d, h in topo:
            g = a + 0.13 * math.sin(d * 0.7 + i)
            pts.append(Vector((math.sin(g) * d, h + 0.15 * math.sin(d * 1.3 + i), math.cos(g) * d)))
        curva = suaveFina(pts, 3)
        b.k.path(curva, [r * float(np.interp(q / (len(curva) - 1), (0, 0.2, 0.4, 0.6, 0.8, 1), (1.9, 1.5, 1.2, 0.95, 0.62, 0.2))) for q in range(len(curva))], 8, 'TreantBark', (True, True), True)
        for k in (2, 4):
            if k + 1 >= len(pts): continue
            f = pts[k] + (pts[k + 1] - pts[k]) * 0.9 + Vector((math.cos(a), 0, -math.sin(a))) * rng.choice((-1, 1)) * 1.1 - Vector((0, 0.35, 0))
            b.k.path([pts[k], pts[k].lerp(f, 0.55) + Vector((0, 0.12, 0)), f], [r * 0.5, r * 0.34, 0.03], 6, 'TreantBark', (False, True), True)


@predio
def ninho_neve_a():
    o = Obra('ninho_neve_a', 'TUNDRA/')
    c = o.corpo('toca', 0, -2.6, fora='erm_rocha', te=0.9)
    op = dict(piso='batido', parede='erm_rocha', teto='SlateDark', cobre=0.5)
    sala = c.sala('covil', -4.4, 3.4, -5.0, 2.8, 0.06, 3.6, **op)
    cria = c.sala('ninhada', 4.6, 8.0, -4.2, 2.8, 0.06, 3.0, **op)
    c.abre('covil', 'fora', 'n', -0.6, 3.0, 2.9, 'vao')
    c.abre('covil', 'ninhada', 'l', -2.4, 2.0, 2.6, 'vao')
    c.abre('ninhada', 'fora', 'n', 6.3, 1.8, 2.6, 'vao')
    for s, raio, quina in ((sala, (2.4, 1.6), 1.0), (cria, (1.0, 0.6), 0.6)): escava(o, s, raio, quina, 0.2, 0.18, 0.8, tons=('SlateDark', 'RockDark'), brita_=0.25, baixo=0.22, solo=('Soil', 'AshBark'))
    serra = Encosta(o, 1.4, -4.0, 6.7, (15.6, 16.2, 14.2), 1.75, 7, ((1, 1.1),), (([(-0.6, 1.1), (-0.3, 6.0), (0, 11.0), (0, 20.0)], 1.9, 4.6, 2.9), ([(6.3, 1.1), (5.4, 4.6), (2.6, 9.0), (0.4, 13.0)], 1.3, 2.4, 2.3)), ((-3.6, -7.0, 4.0, 3.6, 1.7), (0.2, -3.6, 3.0, 2.6, 0.9), (8.4, -1.0, 3.0, 3.4, -1.1)))
    serra.desenha()
    contrafortes = ((-5.6, 1.5, 1.7, 5.6), (-3.5, 0.8, 0.8, 3.2), (2.5, 0.85, 1.5, 4.6), (4.2, 0.6, 0.9, 3.0), (9.3, 1.3, 1.5, 4.2))
    beiral_ = lambda u, y: 0.9 * suave((y - 2.9) / 1.4) * (0.6 + 0.5 * ruido(u * 0.7, 3.3, 1.0)) + max(s * math.exp(-((u + 0.25 * math.sin(y * 1.3 + m) - m) / r) ** 2) * (1 - 0.75 * suave(y / t)) for m, r, s, t in contrafortes) + 0.3 * max(0.0, ruido(u * 0.9, y * 0.55, 6.0))
    serra.rosto(1, 1.1, -7.0, 3.7, (-2.12, 0.92, 2.96), 7, beiral_, 'rosto_a')
    serra.rosto(1, 1.1, 3.1, 10.6, (5.38, 7.22, 2.66), 7, beiral_, 'rosto_b')
    serra.aflora(26, 11, (0.7, 1.9), ((0.2, -4.4, 2.6),))

    def arvore():
        b = bloco('arvore_mae')
        pe = serra.altura(0.2, -4.4)
        arvore_morta(b, 0.2, pe - 1.3, -4.4, 11.0, 1.35, 12, 2.6, 12)
        rng = random.Random(4)
        for i in range(10):
            a = math.radians(62 + i * 26.5 + rng.uniform(-7, 7))
            pts = [Vector((0.2 + math.sin(a) * 0.5, pe + 1.5, -4.4 + math.cos(a) * 0.5))]
            fim = rng.uniform(5.5, 8.6)
            for q in range(1, 8):
                d, g = 0.5 + fim * q / 7, a + 0.16 * math.sin(q * 1.1 + i)
                x, z = 0.2 + math.sin(g) * d, -4.4 + math.cos(g) * d
                pts.append(Vector((x, serra.altura(x, z) + (0.5 if q == 1 else 0.16 * (1 - q / 7) + 0.12 * (q % 2)) - 0.5 * (q == 7), z)))
            curva = suaveFina(pts, 3)
            r = rng.uniform(0.32, 0.46)
            b.k.path(curva, [r * float(np.interp(q / (len(curva) - 1), (0, 0.2, 0.5, 0.8, 1), (1.8, 1.25, 0.9, 0.55, 0.16))) for q in range(len(curva))], 8, 'TreantBark', (True, True), True)
        for i, (x0, x1) in enumerate(((-2.7, -2.3), (1.5, 1.2))): b.k.path(suaveFina([(0.2 + x0 * 0.25, pe + 1.2, -3.9), (x0 * 0.7, serra.cheia(x0 * 0.7, -1.6) - 0.12, -1.6), (x0 * 0.9, serra.cheia(x0 * 0.9, 0.0) - 0.16, 0.0), (x0 * 1.05, serra.cheia(x0 * 1.05, 1.0) - 0.15, 1.3), (x0 * 1.14, 3.9, 2.25), (x1 * 1.15, 1.9, 1.95), (x1 * 1.35, -0.4, 2.5)], 3), [0.66 - 0.024 * q for q in range(19)], 8, 'TreantBark', (True, True), True)
        for i in range(7): b.d.path([(-2.0 + i * 0.45, 4.3, 1.5), (-2.05 + i * 0.45, 3.3, 1.85), (-2.0 + i * 0.45 + 0.1 * (i % 3 - 1), 2.95 - 0.22 * (i % 3), 1.75)], [0.06, 0.04, 0.012], 5, 'TreantBark', (True, True), True)
    o.depois.append(arvore)

    def pe_do_rosto():
        b = bloco('pe_do_rosto')
        for m, r, s, t in contrafortes: b.casco([(m + k * r * 0.75, y, 1.1 + w) for k in (-1, 1) for y, w in ((-0.4, 0.2), (-0.4, s * 0.8), (t * 0.55, 0.2), (t * 0.55, s * 0.4))])
        for i, (x, z, r, h) in enumerate(((-6.0, 3.4, 1.5, 0.75), (-3.6, 2.7, 1.0, 0.5), (3.1, 3.1, 1.1, 0.6), (9.6, 3.0, 1.5, 0.8))): deriva(b, o, x, z, r, h, 30 + i, 1.5, i * 35, 14)
        for i, (x, r, sobe) in enumerate(((-6.4, 1.1, 0.1), (-4.5, 0.8, 0.0), (-3.0, 1.3, 0.05), (2.4, 1.0, 0.1), (3.9, 1.5, 0.05), (5.6, 0.8, 0.0), (7.6, 1.2, 0.1), (9.2, 0.9, 0.0))): pedregulho(b, (x, serra.cheia(x, 0.8) + sobe * r, 1.1 - 0.1 * r), (r * 1.3, r * 0.68, r * 0.85), 790 + i, 20, (i * 37, 6, 0), pedraFria[i % 2:i % 2 + 2], True, 'k', 2, None)
        for i, (x, z, r) in enumerate(((-5.7, 2.3, 1.35), (-3.9, 2.0, 0.8), (2.9, 2.3, 1.2), (4.1, 2.0, 0.75), (9.4, 2.2, 1.25))): pedregulho(b, (x, o.terreno(x, z) + r * 0.45, z), (r, r * 1.15, r * 0.8), 810 + i, 20, (i * 50, 10, 4), pedraFria[i % 3:i % 3 + 2], True, 'k', 2, o.terreno(x, z) - r)
    o.depois.append(pe_do_rosto)
    rochedos(o, (-4.3, 0.1, 4.3, 0.9, 0.7, 0.8), (3.2, 0.1, 4.0, 1.0, 0.9, 0.9), (-5.2, 0.0, 6.4, 0.6, 0.5, 0.7), (8.4, 0.1, 4.2, 0.9, 0.7, 0.8), tons=('SlateDark', 'CavernRock'))
    ossos(o, ('cranio_a', 2.4, 7.2, -30, 0.5), ('costela_a', -4.4, 10.2, 40, 0.42), ('ossinhos_a', -3.0, -4.8, 0, 1.0, 0.09), ('ossinhos_a', 1.6, -3.4, 60, 1.0, 0.09), ('vertebra_a', -2.6, 5.4, 70, 0.6), ('ossinhos_a', -1.0, 8.6, 90, 1.2))

    def cama_de_bicho(b, x, y, z, r, semente):
        rng = random.Random(semente)
        alisa(b.k, b.k.rings([[(x + math.cos(math.tau * k / 14) * r * q, y + h, z + math.sin(math.tau * k / 14) * r * q * 0.86) for k in range(14)] for q, h in ((1.04, -0.05), (1.0, 0.1), (0.84, 0.17), (0.6, 0.09), (0.25, 0.06))], lambda a, k: ('TreantBark', 'AshBark', 'AshBark', 'Soil')[min(3, a)], (True, True), smooth=True))
        for i in range(30):
            a, q, w = rng.uniform(0, math.tau), r * rng.uniform(0.84, 0.96), rng.uniform(0.3, 0.45)
            b.d.path([(x + math.cos(a + w * t / r) * q, y + 0.085 + 0.04 * math.sin(t * 3) + 0.015 * (i % 3), z + math.sin(a + w * t / r) * q * 0.86) for t in (0, 0.5, 1)], [0.022, 0.02, 0.008], 4, ('TreantBark', 'BarkGray', 'DeadWood')[i % 3], (True, True), False)

    def camas():
        b = bloco('camas')
        for i, (x, z, r) in enumerate(((-2.8, -6.2, 0.9), (1.8, -5.8, 0.8), (5.8, -6.1, 0.75))): cama_de_bicho(b, x, 0.08, z, r, i + 2)
        for x, z in ((-2.0, -5.0), (2.2, -3.0)): luz(b, x, 2.0, z, 'TorchGlow', 7, 1.1)
    o.depois.append(camas)
    sala.poe('erm_treno', -3.3, -1.0, 8, semente=0)
    sala.poe('lampiao', -0.6, -3.2)
    sala.poe('mato_roupas', -3.4, 1.9, 0, semente=2)
    cria.luz(6.4, 1.9, -2.4, 'TorchGlow', 7, 1.4)
    o.caixa(cria, 'roupas', 7.45, -2.5, -90)
    o.caixa(None, 'ferramentas', -4.6, 13.2, 150)
    o.caixa(None, 'mercado', 5.0, 8.4, -150)
    sala.saque(-1.2, -3.8, 'Camp')
    sala.saque(2.0, -3.6, 'Hunting')
    cria.saque(6.5, -2.2, 'Clothing')
    sala.posto(-0.8, -1.4, 0, 'bicho', 11)
    bicharada(o, (-2.4, 10.6), (3.0, 10.4), (0.0, 6.4), (5.6, 4.4))
    for q in ((-2.0, 7.4), (5.4, 6.2), (-7.4, 14.2), (1.0, 10.0), (1.6, 12.4), (11.4, 12.6)): achado(o, 'Camp', *q)
    quem_tentou(o, 8.6, 13.6, -24, 1)
    lingua(o, [(0, 12.6), (-0.3, 8.0), (-0.6, 4.0), (-0.7, 0.2), (-0.5, -1.9)], 1.7, 1.25, semente=4, nome='lingua_a')
    lingua(o, [(2.6, 8.8), (5.2, 5.0), (6.3, 2.0), (6.3, -0.9)], 0.95, 0.8, semente=6, nome='lingua_b')
    montes(o, (-9.4, 11.2, 1.6, 0.8), (13.6, 8.0, 1.5, 0.7), (-12.8, 8.4, 1.3, 0.6))
    secas(o, (-10.6, 4.4, 5.6, 0.8), (12.4, -8.4, 5.4, -0.5))
    placas_no_poste(o, -2.8, 13.8, 10, (('VOLTE', 'PlankLight', 'HullRed', -6), ('ELES OUVEM', 'PlankDark', 'Bone', 5)))
    pisa(o, [(0, 15.8), (0.1, 11.8)], 2.2, monte=False, solta=(1,))
    for x, z in ((-3, -5), (2, -7), (7, -6), (-9, -4), (11, -3), (-7, 3), (2, -12)): tronco(o, x, z, 4)
    mapa(o, 'SlateDark', 1, -6, 18, 13)
    sitio(o, 'nivelado', 19, 9)
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('longe60', (16, 5, 60), (0, 4, 0)), ('chegada', (5, 1.9, 20), (0.6, 4, 0)), ('boca', (0.2, 1.75, 7.0), (-0.6, 2.4, 0)), ('lado', (24, 5, 10), (4, 3, -2)), ('costas', (-19, 6, -22), (0, 4, -4)), ('fundo', (2.0, 1.75, -0.6), (-3.2, 1.0, -7), 15)]
    o.termina()


@predio
def ninho_neve_b():
    o = Obra('ninho_neve_b', 'TUNDRA/')
    c = o.corpo('caverna', 0, -2.0, fora='erm_rocha', te=0.9)
    op = dict(piso='batido', parede='erm_rocha', teto='SlateDark', cobre=0.6)
    salao = c.sala('salao', -5.6, 5.0, -4.6, 3.6, 0.06, 5.2, **op)
    toca = c.sala('tesouro', -3.6, 2.6, -9.4, -5.8, 0.06, 3.5, **op)
    c.abre('salao', 'fora', 'n', 0, 4.4, 4.0, 'vao')
    c.abre('salao', 'tesouro', 's', 0.8, 2.4, 2.8, 'vao')
    c.abre('salao', 'fora', 'l', -1.6, 2.0, 2.7, 'vao')
    escava(o, salao, (3.0, 2.6), 1.2, 0.24, 0.24, 1.0, tons=('SlateDark', 'RockDark'), brita_=0.3, baixo=0.24, solo=('AshBark', 'Soil'))
    escava(o, toca, (1.7, 1.3), 0.8, 0.2, 0.18, 0.85, tons=('SlateDark', 'RockDark'), brita_=0.3, baixo=0.22, solo=('AshBark', 'Soil'))
    serra = Encosta(o, -0.2, -3.5, 8.5, (16.6, 17.0, 15.2), 1.62, 9, ((1, 2.5), (0, 5.9)), (([(0, 2.5), (0.3, 7.0), (0, 12.0), (0, 20.0)], 2.5, 5.2, 3.3), ([(5.9, -3.6), (10.0, -3.3), (14.5, -2.0), (20.0, 0.4)], 1.5, 3.2, 2.5)), ((-3.4, -3.4, 4.2, 4.4, 2.9), (3.8, -8.4, 3.4, 3.2, 1.5), (4.2, 1.6, 2.6, 2.4, -0.9)))
    serra.desenha()
    monte_ = lambda u, y, cu, cy, ru, ry: math.exp(-((u - cu) / ru) ** 2 - ((y - cy) / ry) ** 2)

    def feicao(u, y):
        testa = 1.15 * monte_(y, 0, 7.3 + 0.13 * u + 0.3 * ruido(u * 0.9, 1.0, 4.0), 0, 0.62, 1) * suave((4.6 - abs(u + 0.3)) / 2.0) * (0.75 + 0.6 * ruido(u * 0.8, 5.0, 2.0))
        nariz = 0.5 * monte_(u, y, 0.1, 5.7, 0.55, 1.0)
        cheio = 0.95 * suave((y - 4.15) / 0.75) + testa + nariz
        olho = max(monte_(u, y, -2.0, 6.25, 0.85, 0.6), monte_(u, y, 1.75, 6.0, 0.84, 0.62))
        return cheio - 3.0 * suave(olho * 1.7 - 0.35)
    serra.rosto(1, 2.5, -8.0, 5.9, (-2.22, 2.22, 4.06), 9, feicao, 'rosto')
    serra.rosto(0, 5.9, -8.4, 2.5, (-4.62, -2.58, 2.76), 12, lambda u, y: 0.6 * suave((y - 2.8) / 1.2), 'rosto_lado')
    serra.aflora(30, 5, (0.8, 2.2), ((0, 2.5, 3.5), (5.9, -3.6, 2.0)))

    def boca():
        b, rng = bloco('boca'), random.Random(3)
        for u, r, h, w in ((-2.05, 0.2, 1.05, 0.5), (-1.72, 0.13, 0.5, 0.35), (-1.28, 0.26, 1.6, 0.75), (-1.02, 0.1, 0.35, 0.6), (-0.62, 0.17, 0.8, 0.45), (-0.36, 0.09, 0.3, 0.8), (0.5, 0.12, 0.45, 0.55), (0.98, 0.24, 0.24, 0.7), (1.38, 0.15, 0.7, 0.4), (1.86, 0.2, 1.0, 0.7), (2.08, 0.12, 0.6, 0.45)): cristalGelo(b.k, (u, 4.85, 2.6 + w * 0.5), (u + rng.uniform(-0.05, 0.05), 4.25 - h, 2.64 + w * 0.5 + rng.uniform(-0.05, 0.05)), r, 21 + round(u * 7), 5 + round(u * 3) % 2, tons=('IceDark', 'Ice', 'Ice', 'GlacierIce'))
        cristalGelo(b.k, (1.0, 0.24, 4.3), (1.9, 0.14, 5.1), 0.22, 44, 6, tons=('IceDark', 'Ice', 'Ice', 'GlacierIce'))
        for i, (x, z, r) in enumerate(((0.75, 4.15, 0.16), (1.55, 4.3, 0.1), (1.75, 5.5, 0.16), (1.2, 5.0, 0.08))): pedraGelo(b.k, (x, 0.1 + r * 0.4, z), (r, r * 0.7, r), 90 + i, 9)
        for i, (u, y, r, n) in enumerate(((-2.0, 6.15, 0.42, 5), (1.75, 5.95, 0.42, 5))):
            for q in range(n):
                a = math.tau * q / n + i
                d = r * (0.25 + 0.5 * (q % 2))
                cristalGelo(b.g, (u + math.cos(a) * d, y + math.sin(a) * d * 0.55 - 0.08, 2.46), (u + math.cos(a) * d * 1.3, y + math.sin(a) * d * 0.7 - 0.03 * (q % 3), 2.5 + 0.3 + 0.16 * (q % 3)), 0.13 + 0.05 * (q % 2), 60 + i * 9 + q, 5, tons=('BossReserved07', 'LumeBlue', 'LumeBlue', 'LumeCyan'), quina='LumeCyan')
            luz(b, u, y, 2.5 + 0.62, 'LumeBlue', 3.0, 1.5, 0.1, 0.25)
        for i, (x, z, r) in enumerate(((-3.95, 3.3, 1.05), (3.3, 3.0, 0.55), (-4.9, 5.7, 0.8), (4.7, 6.2, 0.7), (-3.0, 5.9, 0.4), (3.0, 6.3, 0.34), (8.2, -6.0, 0.8), (9.0, -1.2, 0.7), (7.2, -5.4, 0.4))): pedregulho(b, (x, o.terreno(x, z) + r * 0.15, z), (r * 1.15, r * 0.8, r), 730 + i, 20, (i * 50, 8, 0), pedraFria[i % 3:i % 3 + 2], True, 'k', 2, o.terreno(x, z) - r)
        b.casco([(x, y, z) for x, t in ((3.5, 1.9), (4.4, 3.2), (5.4, 5.2)) for y in (-0.3, t) for z in (2.5, 2.75)] + [(x, y, 3.5) for x, t in ((3.5, 1.3), (4.4, 2.5), (5.4, 4.4)) for y in (-0.3, t)])
        for i, (x, r, sobe) in enumerate(((-5.4, 0.9, 0.0), (-3.5, 1.3, 0.1), (-1.2, 0.8, 0.0), (0.9, 1.0, 0.05), (3.1, 0.75, 0.0), (4.6, 1.2, 0.0))): pedregulho(b, (x, serra.cheia(x, 2.2) + sobe * r, 2.5 - 0.1 * r), (r * 1.3, r * 0.62, r * 0.8), 760 + i, 20, (i * 37, 6, 0), pedraFria[i % 2:i % 2 + 2], True, 'k', 2, None)
        for i, (x, z, r, h) in enumerate(((-3.9, 4.9, 1.3, 0.6), (4.1, 5.5, 1.4, 0.65))): deriva(b, o, x, z, r, h, 50 + i, 1.4, i * 40, 14)
    o.depois.append(boca)
    lingua(o, [(0.1, 13.0), (0.2, 9.0), (0.0, 5.4), (0.0, 2.4), (-0.3, 0.3), (-0.1, -1.0)], 2.3, 1.9, semente=2, nome='lingua')
    lingua(o, [(14.0, -2.2), (10.0, -3.3), (7.0, -3.6), (4.4, -3.5)], 1.3, 0.9, semente=5, nome='lingua_lado')
    pegadas_de(o, [(4.6, 19.0), (1.8, 14.5), (0.9, 9.5), (0.7, 5.0), (0.3, 1.8)], y=0.12)
    arrasto(o, [(-5.6, 18.4), (-3.0, 14.6), (-1.5, 10.0), (-0.9, 6.4), (-0.8, 3.6)])

    def colecao():
        b = bloco('colecao')
        with b.frame(c.x, c.y0, c.z, c.yaw):
            with b.frame(-3.4, 0.1, -2.6, 32, 0, 0, 1.75): desenha(b, 'erm_boneco_neve', 0, 0, 0, 0, 1)
            with b.frame(-3.4, 3.03, -2.6, 32, 5, 7):
                b.k.rings([[(math.cos(math.tau * i / 16) * r, h, math.sin(math.tau * i / 16) * r) for i in range(16)] for r, h in ((0.37, 0), (0.39, 0.02), (0.4, 0.14), (0.31, 0.14), (0.3, 0.0), (0.37, 0))], 'Gold', (False, False))
                for i in range(8): b.k.tube((math.cos(math.tau * i / 8) * 0.365, 0.12, math.sin(math.tau * i / 8) * 0.365), (math.cos(math.tau * i / 8) * 0.43, 0.34, math.sin(math.tau * i / 8) * 0.43), 0.055, 0.012, 6, 'Gold')
            luz(b, -0.4, 3.0, -0.6, 'TorchGlow', 12, 1.5)
            luz(b, -0.4, 2.3, -7.4, 'TorchGlow', 9, 1.1)
    o.depois.append(colecao)
    for i, (x, z, yaw) in enumerate(((-4.6, 0.2, 70), (-4.7, 2.3, 85), (-1.2, -3.85, 10))): salao.poe('erm_boneco_neve', x, z, yaw, semente=i)
    salao.poe('erm_placa', 3.9, 1.8, -100, semente=0)
    salao.poe('erm_placa', 3.3, 2.95, -150, semente=1)
    salao.poe('erm_placa', -2.65, -4.1, 15, semente=2)
    salao.poe('erm_esquis', 3.7, -3.8, -30, semente=0)
    salao.poe('sofa_sala', -1.0, 0.9, 180, semente=1)
    salao.poe('rack_tv', -1.0, -1.6, 0, semente=0)
    salao.poe('erm_placa', 4.1, 0.45, -90, semente=3)
    toca.poe('geladeira_cidade', -3.0, -8.8, 30, semente=2)
    toca.poe('com_manequim', -2.0, -8.8, 10, semente=1)
    toca.poe('hidrante', -3.1, -7.0, 60)
    toca.poe('erm_esquis', -0.6, -8.9, 0, semente=1)
    toca.poe('lampiao', -1.6, -7.6)
    o.caixa(toca, 'roupas', 2.0, -8.5, -90)
    toca.saque(0.5, -8.2, 'Gold')
    toca.saque(-1.0, -7.0, 'Clothing')
    salao.saque(0.8, 0.4, 'Camp')
    salao.saque(-2.6, 2.4, 'Bedroom')
    salao.posto(0.8, -0.6, 0, 'bicho', 13)
    o.caixa(None, 'mercado', -3.6, 12.6, 150)
    o.caixa(None, 'ferramentas', 13.6, -1.0, -120)
    bicharada(o, (-1.6, 9.6), (2.4, 11.6), (0.2, 6.4), (11.6, -2.9))
    for q in ((-2.2, 7.4), (2.8, 8.0), (-6.4, 13.6), (9.4, -3.4), (1.4, 12.4), (-9.6, 13.4)): achado(o, 'Camp', *q)

    coloca(o, ('erm_placa', 3.4, 13.0, -20, {'semente': 1}), ('erm_esqui_solto', 1.9, 9.8, 64, {'semente': 0}))
    tomba(o, 'erm_treno', -2.3, 10.9, 200, 4, 74, 0.34, semente=1)
    quem_tentou(o, 8.6, 14.2, -24, 2)
    montes(o, (-9.8, 11.4, 1.7, 0.8), (6.4, 9.6, 1.5, 0.8), (14.4, -6.2, 1.6, 0.8), (-5.0, 9.2, 1.2, 0.6), (15.6, 3.4, 1.5, 0.7))
    secas(o, (-10.8, 6.4, 6.0, 0.9), (10.4, 5.4, 5.0, -0.7), (-3.4, -13.2, 5.0, 0.8))
    pisa(o, [(0, 15.8), (0.2, 12.4)], 2.4, monte=False, solta=(1,))
    placas_no_poste(o, -2.6, 13.6, 10, (('NÃO É URSO', 'PlankLight', 'HullRed', -4),))
    for x, z in ((-3, -5), (2, -7), (0, -11), (-9, -4), (9, -9), (-8, 4), (8, 5), (-7, -11), (12, 2)): tronco(o, x, z, 4)
    mapa(o, 'SlateDark', -1, -6, 17, 16)
    sitio(o, 'nivelado', 19, 9)
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('longe60', (16, 5, 60), (0, 3.6, 0)), ('chegada', (4.5, 1.9, 21), (-0.4, 4, 0)), ('cara', (0.8, 1.8, 11.4), (-0.2, 4.2, 2)), ('perto', (-1.4, 1.75, 6.4), (1.2, 5.0, 2.4)), ('dentro', (0.4, 1.75, 4.6), (-0.6, 1.5, -5)), ('lado', (26, 5, 8), (4, 2.5, -3)), ('costas', (-20, 6, -24), (0, 3, -4)), ('sala', (2.0, 1.9, 0.4), (-4.0, 1.4, -5.2), 15), ('tesouro', (1.6, 1.8, -8.2), (-2.6, 1.0, -10.8), 15)]
    o.termina()


@predio
def ninho_neve_c():
    o = Obra('ninho_neve_c', 'TUNDRA/')
    X, Z, RX, RZ = -0.4, -2.6, 9.4, 7.8
    n = 36
    onda_ = [0.97 + 0.085 * math.sin(2 * math.tau * i / n + 1) + 0.07 * math.sin(3 * math.tau * i / n + 2.3) + 0.045 * math.sin(5 * math.tau * i / n + 0.6) for i in range(n)]
    margem = lambda x, z: math.hypot((x - X) / RX, (z - Z) / RZ) / (0.97 + 0.085 * math.sin(2 * math.atan2((x - X) / RX, (z - Z) / RZ) + 1) + 0.07 * math.sin(3 * math.atan2((x - X) / RX, (z - Z) / RZ) + 2.3) + 0.045 * math.sin(5 * math.atan2((x - X) / RX, (z - Z) / RZ) + 0.6))
    Bacia(o, ((-10.5, -10.0, 6.0, 4.6, 3.6), (0.5, -14.6, 8.0, 4.2, 4.2), (11.5, -9.6, 5.4, 5.6, 3.4), (14.6, 0.6, 3.6, 6.0, 2.0), (-14.6, -1.2, 3.6, 6.4, 2.6)), lambda x, z: suave((margem(x, z) - 1.13) / 0.42) * suave((7.5 - z) / 4.0), 4).desenha('vale', 1.3)
    volta = lambda f, y: [(X + math.sin(math.tau * i / n) * RX * f * onda_[i], y, Z + math.cos(math.tau * i / n) * RZ * f * onda_[i]) for i in range(n)]
    o.cova(X, Z, 4.6, 3.6, -3.0, 4.6)
    firme = o.cheio
    o.cheio = lambda x, y, z, menos=None: firme(x, y, z, menos) or ((c, 1) if ((x - X) / RX) ** 2 + ((z - Z) / RZ) ** 2 < 0.9 and -0.3 < y < 0.05 else None)

    def lagoa():
        b = bloco('lagoa')
        rng = random.Random(4)
        solta_ = lambda f, y, k: [Vector(q) + Vector((0, max(0.0, 0.05 + k * ruido(q[0] * 0.7, 4.4, q[2] * 0.7)), 0)) for q in volta(f, y)]
        aneis = [volta(1.24, -0.45), solta_(1.15, 0.03, 0.5), solta_(1.06, 0.07, 0.45), volta(0.985, 0.075), volta(0.965, 0.0), *([(X + (x - X) * (1 + 0.2 * ruido(x * 0.3, i * 0.7, z * 0.3)), y, Z + (z - Z) * (1 + 0.2 * ruido(x * 0.3, i * 0.7, z * 0.3))) for x, y, z in volta(f, h)] for i, (f, h) in enumerate(((0.88, -0.42), (0.77, -0.95), (0.65, -1.45), (0.5, -1.8), (0.33, -2.0), (0.15, -2.06))))]
        cores = ('Snow', 'Snow', 'Snow', 'GlacierIce', 'GlacierIce', 'Ice', 'Ice', 'IceDark', 'IceDark', 'BossReserved07')
        for i, (a, d) in enumerate(zip(aneis, aneis[1:])):
            for k in range(n):
                u, v, w, s = (Vector(q) for q in (a[k], a[(k + 1) % n], d[(k + 1) % n], d[k]))
                for f in ((u, v, w), (u, w, s)):
                    b.k.tri(*f, cores[i])
                    if i >= 4: b.k.tri(*[q - Vector((0, 0.08, 0)) for q in f[::-1]], 'IceDark')
        b.k.pol(aneis[-1], 'BossReserved07')
        capa = volta(0.978, 0.045)
        b.v.pol(capa, 'Ice')
        for i in range(8):
            fatia = [capa[(i * n // 8 + k) % n] for k in range(n // 8 + 2)]
            b.casco([(X, y, Z) for y in (0.045, -0.3)] + [(x, y, z) for x, _, z in fatia for y in (0.045, -0.3)])
        centro = Vector((5.0, 0.052, -5.4))
        for i in range(9):
            a, p = i * 0.7 + 0.2, centro + Vector((math.cos(i * 0.7 + 0.2) * 1.5, 0, math.sin(i * 0.7 + 0.2) * 1.5))
            L = rng.uniform(2.2, 6.0)
            for q in range(5):
                g = a + rng.uniform(-0.5, 0.5)
                f = p + Vector((math.cos(g), 0, math.sin(g))) * L / 5
                if ((f.x - X) / RX) ** 2 + ((f.z - Z) / RZ) ** 2 > 0.8: break
                w = Vector((-math.sin(g), 0, math.cos(g))) * 0.045 * (1 - q / 5.5)
                b.k.quad(p - w, p + w, f + w * 0.8, f - w * 0.8, 'LumeWhite') if (p - w - f).cross(w).y > 0 else b.k.quad(p + w, p - w, f - w * 0.8, f + w * 0.8, 'LumeWhite')
                p = f
    o.depois.append(lagoa)

    def fera():
        b = bloco('fera')
        espinha = [Vector(q) for q in ((-6.0, -1.05, -1.0), (-5.0, -0.98, -0.2), (-3.4, -0.95, 0.4), (-1.4, -1.0, 0.2), (0.6, -1.05, -0.9), (2.4, -1.05, -2.4), (3.9, -0.9, -3.8), (4.8, -0.45, -4.9), (5.15, 0.5, -5.5), (5.1, 1.7, -5.75), (4.9, 2.7, -5.9))]
        larg = (0.42, 0.86, 1.0, 1.05, 0.98, 0.84, 0.74, 0.62, 0.52, 0.4, 0.3)
        alto = (0.3, 0.55, 0.66, 0.7, 0.66, 0.58, 0.52, 0.48, 0.42, 0.33, 0.24)
        aneis = []
        for i, q in enumerate(espinha):
            t = (espinha[min(i + 1, 10)] - espinha[max(0, i - 1)]).normalized()
            s = t.cross(Vector((0, 1, 0)) if abs(t.y) < 0.8 else Vector((1, 0, 0.6))).normalized()
            u = s.cross(t)
            aneis.append([q + s * math.cos(math.tau * k / 14) * larg[i] + u * math.sin(math.tau * k / 14) * alto[i] for k in range(14)])
        alisa(b.k, b.k.rings(aneis, lambda i, k: 'BossReserved07' if k in (2, 3, 4) else 'BossReserved05' if k < 7 else 'BossReserved01', (True, True), smooth=True))
        for i in range(1, 9):
            for f in (0.0, 0.5):
                q = espinha[i].lerp(espinha[i + 1], f)
                t = (espinha[i + 1] - espinha[i]).normalized()
                a = (alto[i] * (1 - f) + alto[i + 1] * f)
                u = Vector((0, 1, 0)) if i < 7 else Vector((0.75, 0.3, 0.55)).normalized()
                e = q + u * a * 0.86
                alta = 0.45 + 0.75 * abs(math.sin(i * 2.3 + f * 5))
                if (i * 2 + round(f * 2)) % 5 == 3 or e.y > -0.5 and i < 9: continue
                if e.y > -0.3 and i < 7: continue
                b.k.hull([e - t * 0.24, e + t * 0.24, e + Vector((0.06, 0, 0.06)), e - Vector((0.06, 0, 0.06)), e + u * (0.42 if i < 7 else 0.34) * alta - t * 0.26], 'BossReserved01' if i > 6 else 'BossReserved05')
        cab, r = espinha[0], Vector((-0.86, 0, -0.5)).normalized()
        s = Vector((-r.z, 0, r.x))
        pt = lambda f, l, h: cab + r * f + s * l + Vector((0, h, 0))
        cima = [[pt(f, math.cos(math.pi * k / 8) * w, 0.02 + math.sin(math.pi * k / 8) * h) for k in range(9)] + [pt(f, w * v, -0.06) for v in (-0.5, 0.0, 0.5)] for f, w, h in ((-0.1, 0.5, 0.34), (0.4, 0.66, 0.46), (1.0, 0.56, 0.36), (1.6, 0.36, 0.24), (2.0, 0.16, 0.12))]
        alisa(b.k, b.k.rings(cima, lambda i, k: 'BossReserved01' if k > 7 else 'BossReserved05', (True, True), smooth=True))
        baixo = [[pt(f, math.cos(math.pi * k / 6) * w, -0.42 - f * 0.12 - math.sin(math.pi * k / 6) * 0.16) for k in range(7)] for f, w in ((0.0, 0.42), (0.6, 0.5), (1.2, 0.38), (1.75, 0.16))]
        alisa(b.k, b.k.rings(baixo, 'DeepBlue', (True, True), smooth=True))
        for k in range(8):
            f, l = 0.55 + (k // 2) * 0.36, (0.46 - 0.08 * (k // 2)) * (1 if k % 2 else -1)
            b.k.tube(pt(f, l, -0.04), pt(f, l, -0.36), 0.05, 0.008, 6, 'Bone')
        for l in (-1, 1):
            b.g.blob(pt(0.55, l * 0.5, 0.26), (0.13, 0.12, 0.13), 'LumeCyan', 1, 0, 1, True)
            asa = [pt(-1.4, l * 0.5, -0.1), pt(-2.0, l * 2.0, -0.15), pt(-2.9, l * 2.3, -0.2), pt(-2.5, l * 0.5, -0.15)]
            placa_dupla(b.k, asa, 0.08, 'BossReserved01')
        luz(b, -6.6, -0.5, -1.2, 'LumeCyan', 6, 1.6, 0.25, 0.35)
        luz(b, 3.9, 1.1, -3.6, 'LumeBlue', 10, 2.0, 0.1, 0.3)
        luz(b, -1.6, -0.5, -1.4, 'LumeBlue', 8, 1.5, 0.1, 0.3)
        ponta = espinha[-1]
        vao, corda_ = Vector((0.9, 0.0, 0.43)), Vector((-0.1, 0.97, -0.2)).normalized()
        grosso = vao.cross(corda_).normalized()
        for l in (-1, 1):
            secoes, m = [], 13
            for i in range(m):
                s = i / (m - 1)
                frente, tras = -0.62 + 1.5 * s ** 1.45, 0.3 + 0.62 * math.sin(math.pi * min(1, s * 0.92) ** 0.8) ** 0.8 + 0.72 * s ** 2
                tras += 0.055 * math.sin(i * 2.6 + l) * (0 < s < 1)
                if s == 1: tras = frente + 0.07
                e = 0.27 * (1 - s) ** 0.75 + 0.035
                eixo = ponta + vao * (l * 2.35 * s ** 0.95) + grosso * (0.85 * s * s - 0.1 * s)
                secoes.append([eixo + corda_ * (frente + (tras - frente) * c) + grosso * (e * h) for c, h in ((0.0, 0.0), (0.1, 0.62), (0.34, 1.0), (0.68, 0.6), (1.0, 0.1), (1.0, -0.1), (0.68, -0.6), (0.34, -1.0), (0.1, -0.62))])
            for i in (2, 4, 5, 7, 9):
                q = secoes[i][0] + corda_ * 0.05
                gelo.pingente(b.d, q.x, q.y + 0.04, q.z, 0.3 + 0.35 * abs(math.sin(i * 2.1 + l)), 0.04, i + 3)
            for i in (1, 4, 7):
                q = [(secoes[j][3] + secoes[j][4]) / 2 for j in (i, i + 1, i + 2, i + 3)]
                b.d.path(q, [0.02, 0.07, 0.06, 0.02], 6, 'Snow', (True, True), True)
            alisa(b.k, b.k.rings(secoes, lambda i, k: 'BossReserved07' if k in (0, 8) else 'BossReserved01' if k in (3, 4, 5) else 'BossReserved05', (True, True), smooth=True))
        rng = random.Random(6)
        for i in range(15):
            q = espinha[i % 7].lerp(espinha[i % 7 + 1], rng.random())
            s = 1 if i % 2 else -1
            t = (espinha[i % 7 + 1] - espinha[i % 7]).normalized()
            p = q + Vector((t.z, 0, -t.x)) * s * (larg[i % 7] + rng.uniform(0.0, 0.45)) - Vector((0, rng.uniform(0.35, 0.7), 0))
            r = rng.uniform(0.35, 0.75)
            pedraGelo(b.k, p, (r, r * 0.75, r * 0.9), 620 + i, 11, tons=('BossReserved07', 'BossReserved07', 'IceDark', 'IceDark'), quina='Ice', neve=2)
        for i in range(8):
            f = i / 7
            q = Vector((2.3, 0.02, -2.2)).lerp(Vector((4.1, 0.02, -4.2)), f) + Vector((0.72, 0, 0.66)) * (1 if i % 2 else -1) * (0.75 + 0.3 * f + rng.uniform(-0.1, 0.15))
            w = rng.uniform(0.4, 0.75)
            with b.frame(q.x, 0.05, q.z, 42 + (0 if i % 2 else 180), -rng.uniform(10, 24), rng.uniform(-6, 6)): bloco_gelo(b.k, [(math.cos(v) * w * rng.uniform(0.75, 1.2), y, math.sin(v) * w * rng.uniform(0.6, 1.0)) for v in [math.tau * k / 6 for k in range(6)] for y in (-0.16, 0.1)], 540 + i, neve=2)
        for k, (dx, dz, r, h) in enumerate(((0.3, 0.2, 1.5, 0.55), (-0.9, -0.7, 1.1, 0.4), (0.9, -0.9, 1.2, 0.5))): duna(b, 5.05 + dx, 0.03, -5.6 + dz, r, h, 70 + k, 1.2, k * 70, 14)
        for i in range(13):
            a = math.tau * i / 13 + rng.uniform(-0.15, 0.15)
            d = 1.75 + 0.75 * (i % 2) + rng.uniform(-0.15, 0.15)
            x, z = 5.05 + math.cos(a) * d, -5.6 + math.sin(a) * d
            w = rng.uniform(0.34, 0.6)
            with b.frame(x, 0.04, z, 90 - math.degrees(a), -rng.uniform(12, 30), rng.uniform(-8, 8)): bloco_gelo(b.k, [(math.cos(q) * w * rng.uniform(0.75, 1.15), y, math.sin(q) * w * rng.uniform(0.7, 1.1)) for q in [math.tau * v / 6 for v in range(6)] for y in (-0.16, 0.14)], 500 + i, neve=2)
        b.casco([espinha[8] + Vector((x, 0, z)) for x in (-0.4, 0.4) for z in (-0.4, 0.4)] + [ponta + Vector((x, 0, z)) for x in (-0.25, 0.25) for z in (-0.25, 0.25)])
        for i in range(8):
            a = math.tau * i / 8 + 0.2
            if 1.2 < a < 1.8: continue
            h = (2.4, 1.3, 1.9, 1.0, 2.8, 1.5, 2.1, 1.1)[i]
            x, z = 5.05 + math.cos(a) * 1.15, -5.6 + math.sin(a) * 1.15
            b.casco(cristalGelo(b.k, (x, -0.25, z), (x + math.cos(a) * h * 0.42, h, z + math.sin(a) * h * 0.42), 0.34 + h * 0.07, 80 + i, 5 + i % 2))
    o.depois.append(fera)
    for l in (-1, 1): o.ponta_livre(-3.493 + l * 1.156, -1.25, 0.457 - l * 1.988)
    for l in (-1, 1): o.ponta_livre(4.9 + l * 2.1, 3.6, -5.9 + l)

    def placa_dupla(k, pts, esp, cor):
        nrm = (pts[1] - pts[0]).cross(pts[2] - pts[0]).normalized() * esp / 2
        a, d = [q + nrm for q in pts], [q - nrm for q in pts]
        k.pol(a, cor), k.pol(d[::-1], cor)
        for i in range(len(pts)):
            j = (i + 1) % len(pts)
            k.quad(a[i], d[i], d[j], a[j], cor)
    lascas(o, (9.6, -7.4, 0.8, 2.6, -0.9), (8.4, -8.8, 0.55, 1.6, 0.7), (10.4, -6.0, 0.45, 1.2, 0.5))
    rochedos(o, *((x, o.terreno(x, z) + r * 0.1, z, r * 1.3, r * 0.85, r) for x, z, r in ((-10.9, -5.0, 1.1), (-9.6, -7.6, 1.5), (-7.4, -9.9, 0.9), (-3.0, -11.6, 1.2), (1.6, -12.2, 1.7), (5.4, -11.4, 0.8), (11.3, -3.4, 1.0), (11.8, 0.4, 0.7), (-11.4, 0.6, 0.8), (-10.6, 3.2, 0.5), (-5.4, -13.8, 1.8), (6.8, -14.0, 1.6), (13.4, -8.6, 1.7), (-13.6, -7.4, 1.6), (9.9, 2.6, 0.45))), tons=('RockDark', 'CavernRock'))
    cacos(o, (2.8, -4.2, 0.45), (7.0, -4.6, 0.4), (3.6, -7.4, 0.5), (10.8, -1.6, 0.7), (-9.4, 4.8, 0.7))
    c = o.corpo('casinha', -7.6, 8.2, 122, fora='m_ripa_vinho', te=0.14, moderno=True, alto=True)
    casa = c.sala('casinha', -1.9, 1.9, -1.6, 1.6, 0.16, 2.6, piso='tabua', parede='m_tabua', teto='PlankLight', laje=0.4, cobre=0.12)
    c.telhado(-1.9, 1.9, -1.6, 1.6, 2.88, 1.3, 'x', 'taubilha', 0.42)
    c.abre('casinha', 'fora', 'n', 0.6, 1.4, 2.42, tipo='vao')
    for x in (-2.04, 2.04):
        for z in (-1.74, 1.74): c.solido(x - 0.09, x + 0.09, z - 0.09, z + 0.09, -0.3, 2.84, 'PlasterCream', fora=True)
    c.janela('casinha', 'l', 0.0, 1.0, 1.0, 1.0)
    casa.canto('mato_catre', 'so', 's', semente=2)
    casa.poe('lampiao', 0.2, -1.2)
    casa.luz(0.2, 1.9, 0, 'TorchGlow', 7, 0.8)
    poste(o, 2.6, 9.4, 0, False)
    casa.encosta('mesa_pequena', 'o', 1.1)
    casa.encosta('panelas_parede', 's', -0.9, y=1.5)
    casa.saque(0.5, 0.0, 'Fishing')
    o.caixa(casa, 'ferramentas', 1.2, -1.1, 0)
    o.caixa(None, 'roupas', 11.2, 7.2, -120)
    o.caixa(None, 'mercado', -12.6, 9.2, 110)
    coloca(o, ('mato_varas', -4.6, 9.4, 200), ('pilha_lenha', -9.5, 9.4, 302), ('erm_treno', 6.6, 9.6, 100, {'semente': 1}), ('erm_placa', 4.8, 12.6, -14, {'semente': 1}))

    def buraco():
        b = bloco('buraco')
        x, z = -3.2, 2.6
        b.d.pol([(x + math.sin(math.tau * i / 14) * 0.4, 0.056, z + math.cos(math.tau * i / 14) * 0.4) for i in range(14)], 'DeepBlack')
        for i in range(11):
            a = math.tau * i / 11
            pedraGelo(b.k, (x + math.sin(a) * 0.52, 0.09, z + math.cos(a) * 0.52), (0.13, 0.08, 0.1), 90 + i, 8)
    o.depois.append(buraco)
    o.poe('banqueta', -2.1, 2.9, 0, y=0.05)
    for x, z in ((-3.6, -3.4), (1.6, 1.4)): o.ponto(None, 'posto', 'bicho', x, 0.06, z, 20, 16)
    bicharada(o, (6.6, 5.8), (-10.4, 1.4), (4.4, -11.2), coleira=18)
    for q in ((-6.4, -4.2), (0.6, -7.4), (3.4, 3.2)): achado(o, 'Camp', *q, 0.06)
    for q in ((8.8, 7.4), (0.4, 9.6), (-10.4, 5.6), (-3.4, 7.8), (3.0, 11.4)): achado(o, 'Camp', *q)
    o.ponto(None, 'saque', 'Gold', 3.4, 0.06, -5.0, 0, 0.5, 0)
    montes(o, (13.6, 9.0, 1.4, 0.7), (-4.0, 13.4, 1.2, 0.5), (10.6, 1.4, 1.5, 0.5), (-10.4, 2.0, 1.4, 0.45), (-2.4, -11.0, 1.8, 0.5))
    secas(o, (-13.8, 0.6, 6.4, 0.7), (14.2, 1.4, 5.6, -0.7), (6.2, -13.6, 5.8, 0.5))
    pisa(o, [(0.4, 15.8), (0.6, 11.6), (0.2, 6.2)], 1.9, solta=(1,), vaos=((0.2, 6.6, 2.4),))
    placas_no_poste(o, -2.4, 13.6, 12, (('NÃO PISE FORTE', 'Bone', 'HullRed', 0), ('ELE DORME LEVE', 'PlankLight', 'WoodDark', -5)))
    neva(o, 0.24)
    tronco(o, 5, -5.6, 3)
    mapa(o, 'Ice', X, Z, 19, 16)
    sitio(o, 'nivelado', 19, 9)
    portao(o, 0.4, 15.8, 0, 4)
    o.vistas += [('longe60', (16, 6, 60), (0, 2.5, 0)), ('media', (9, 4.5, 24), (0, 0.6, -3)), ('chegada', (5, 2.2, 16), (-0.4, 0.4, -3)), ('longe', (-22, 11, 32), (0, 0.5, -3)), ('olho', (-7.6, 1.8, 0.8), (-6.4, -1.0, -1.6)), ('corpo', (0.4, 2.0, 3.0), (0.4, -1.0, -2.6)), ('cauda', (1.4, 1.9, -2.6), (5.2, 1.6, -6))]
    o.termina()


def monolito(b, x, z, h, w, e, yaw, semente, tomba_=0.0, neve=True):
    rng = random.Random(semente)
    with b.frame(x, 0, z, yaw, tomba_):
        lin = []
        for t, f in ((-0.09, 1.1), (0.0, 1.06), (0.3, 1.0), (0.62, 0.9), (0.88, 0.76), (1.0, 0.5)):
            g = 0.06 * math.sin(t * 5 + semente)
            lin.append([(g + sx * w / 2 * f * (1 + 0.1 * rng.uniform(-1, 1)), h * t + (0.12 * h * sx * (0.5 if semente % 2 else -0.5) if t == 1.0 else 0), sz * e / 2 * f * (1 + 0.12 * rng.uniform(-1, 1))) for sx, sz in ((1, 0.55), (0.62, 1), (-0.62, 1), (-1, 0.55), (-1, -0.55), (-0.62, -1), (0.62, -1), (1, -0.55))])
        b.k.rings(lin, lambda i, k: ('TundraRock', 'SlateDark', 'RockDark')[(k * 2 + semente + (i > 2)) % 3], (True, True), smooth=False)
        b.casco([p for l in (lin[0], lin[2], lin[4], lin[5]) for p in l])
        topo = [(sum(p[0] for p in lin[5]) / 8, h * 1.0, 0)]
        if neve: almofadaNeve(b.k, topo[0][0], h * 0.96, 0, w * 0.62, e * 0.66, 0.24 + 0.02 * h, 0.16, semente)
        return lin


@predio
def ninho_neve_d():
    o = Obra('ninho_neve_d', 'TUNDRA/')
    R, pedras = 8.6, []
    for i in range(9):
        g = 22 + i * 39.5
        a = math.radians(g)
        pedras.append((math.sin(a) * R, -1.6 + math.cos(a) * R, g, (3.6, 4.6, 5.6, 4.2, 5.0, 6.2, 4.8, 3.9, 5.3)[i], 1.25 + 0.15 * (i % 3)))

    Bacia(o, ((-13.4, -8.6, 5.0, 5.0, 2.6), (-3.0, -15.8, 7.0, 4.0, 3.2), (9.6, -14.0, 6.4, 4.4, 3.0), (15.4, -2.6, 3.6, 6.0, 1.9), (-15.4, 2.0, 3.4, 5.4, 1.7)), lambda x, z: suave((math.hypot(x, z + 1.6) - 9.9) / 3.0) * suave((7.0 - z) / 4.0), 8).desenha('vale', 1.3)
    rochedos(o, *((x, o.terreno(x, z) + r * 0.05, z, r * 1.25, r * 0.8, r) for x, z, r in ((4.2, 7.0, 0.45), (-6.6, 5.0, 0.55), (8.6, 2.4, 0.5), (-9.9, -3.2, 0.7), (9.8, -4.4, 0.8), (-7.6, -9.4, 0.9), (2.6, -11.6, 1.0), (11.8, -10.4, 1.6), (-12.6, -9.8, 1.7), (-3.6, -14.6, 1.8), (6.4, -14.6, 1.3))), tons=('SlateDark', 'RockDark'))

    def circulo():
        b = bloco('pedras')
        for i, (x, z, g, h, w) in enumerate(pedras):
            if i == 3: continue
            monolito(b, x, z, h, w, 0.72, g + 180, i + 1, -3 + 2 * (i % 3))
            with b.frame(x, 0, z, g + 180):
                for q in range(3):
                    y, zf = h * (0.34 + 0.15 * q), 0.4 - 0.02 * q + math.tan(math.radians(-3 + 2 * (i % 3))) * h * (0.34 + 0.15 * q)
                    d = [(-0.2, 0), (0, 0.24), (0.2, 0), (0, -0.24)] if q == 1 else [(-0.16, 0.16), (0.16, 0.16), (0, -0.16)]
                    for u, v in zip(d, d[1:] + d[:1]): b.g.path([(u[0], y + u[1], zf), (v[0], y + v[1], zf)], 0.028, 5, 'LumeCyan', (True, True), False)
        x, z, g, h, w = pedras[3]
        a = math.radians(g)
        x, z = x + math.sin(a) * 1.3, z + math.cos(a) * 1.3
        with b.frame(x, 0.26, z, g + 180, 90.5, 0): monolito(b, 0, 0, h, 1.5, 0.74, 0, 4, 0, False)
        for s in (-1, 1): duna(b, x - math.sin(a) * h * 0.45 + math.cos(a) * 0.85 * s, 0, z - math.cos(a) * h * 0.45 - math.sin(a) * 0.85 * s, 0.7, 0.34, 12 + s, 2.6, g + 90, 12)
        with b.frame(x, 0, z, g + 180): almofadaNeve(b.k, 0.05, 0.5, h * 0.48, 1.0, h * 0.66, 0.2, 0.35, 9)
        for i, (x, z, g, h, w) in enumerate(pedras):
            a = math.radians(g)
            duna(b, x + math.sin(a) * 1.1, 0, z + math.cos(a) * 1.1, 1.35, 0.7 + 0.1 * (i % 3), 40 + i, 1.2, g, 12)
        alto = lambda i, f: (pedras[i][0] * (1 - 0.42 / R), pedras[i][3] * f, -1.6 + (pedras[i][1] + 1.6) * (1 - 0.42 / R))
        for i, j in ((0, 1), (1, 2), (4, 5), (5, 6), (6, 7), (7, 8)): bandeirolas(b, alto(i, 0.78), alto(j, 0.78), 0.55, 13, i)
    o.depois.append(circulo)

    def centro():
        b = bloco('altar')
        n = 20
        cs = [(math.sin(math.tau * i / n), math.cos(math.tau * i / n)) for i in range(n)]
        b.k.rings([[(x * r, y, -1.6 + z * r) for x, z in cs] for r, y in ((3.4, -0.2), (3.35, 0.14), (3.28, 0.18))], lambda i, k: ('SlateDark', 'TundraRock')[k % 2], (True, False), smooth=False)
        for r0, r1, m in ((3.28, 2.1, 20), (2.1, 0.95, 10)):
            for i in range(m):
                t0, t1 = math.tau * i / m, math.tau * (i + 1) / m
                passos = [t0 + (t1 - t0) * k / (n // m) for k in range(n // m + 1)]
                fora = [(math.sin(t) * r0, 0.18, -1.6 + math.cos(t) * r0) for t in passos]
                dentro_ = [(math.sin(t) * r1, 0.18, -1.6 + math.cos(t) * r1) for t in passos]
                b.k.pol(fora + dentro_[::-1], ('TundraRock', 'RockDark', 'SlateDark')[(i * 2 + m) % 3])
        b.k.pol([(math.sin(math.tau * i / 10) * 0.95, 0.18, -1.6 + math.cos(math.tau * i / 10) * 0.95) for i in range(10)], 'SlateDark')
        b.casco([(x * 3.3, y, -1.6 + z * 3.3) for x, z in cs[::2] for y in (-0.2, 0.18)])
        for s in (-1, 1):
            for i, (x, z, r) in enumerate(((1.15, 0.5, 0.5), (1.0, -0.52, 0.55), (1.85, 0.05, 0.42))): pedregulho(b, (s * x, 0.3, -1.6 + z * s), (r, r * 0.75, r * 0.8), 700 + i + 5 * s, 16, tons=('SlateDark', 'RockDark'), verde=2, chao=0.1)
        duna(b, 0, 0.16, -1.15, 0.85, 0.3, 4, 1.9, 0, 12)
        duna(b, 0.2, 0.16, -2.1, 0.8, 0.26, 9, 1.8, 0, 12)
        with b.frame(0, -0.62, -1.6, 0):
            m = 26
            anel = []
            for i in range(m):
                a = math.tau * i / m
                f = 1 + 0.05 * math.sin(a * 3 + 1) + 0.03 * math.sin(a * 7)
                cx, cy = math.sin(a), math.cos(a)
                y = lambda r: 2.55 + cy * r * f
                anel.append([(cx * 2.0 * f, y(2.35), 0.42), (cx * 1.1, 2.75 + cy * 1.1, 0.34), (cx * 1.1, 2.75 + cy * 1.1, -0.34), (cx * 2.0 * f, y(2.35), -0.42)])
            anel.append(anel[0])
            faces = b.k.rings(anel, lambda i, k: ('SlateDark', 'TundraRock', 'RockDark')[(i // 2 + k) % 3], (False, False), smooth=False)
            for i in range(0, m, 2):
                q = anel[i] + anel[i + 1] + anel[(i + 2) % m]
                b.casco(q)
            for i in range(m): b.g.quad(*[(math.sin(t) * r, 2.75 + math.cos(t) * r, 0.352) for t, r in ((math.tau * i / m + 0.03, 1.2), (math.tau * i / m + 0.03, 1.27), (math.tau * (i + 1) / m - 0.03, 1.27), (math.tau * (i + 1) / m - 0.03, 1.2))], 'LumeCyan') if i % 3 else None
            almofadaNeve(b.k, 0, 4.72, 0, 1.7, 0.7, 0.38, 0.3, 3)
            for x in (-0.45, 0.0, 0.42):
                b.d.tube((x, 2.79 + math.sqrt(1.21 - x * x), 0.2), (x, 3.1, 0.2), 0.008, None, 5, 'Bone')
                b.k.rings([[(x + math.cos(math.tau * k / 10) * r, h, 0.2 + math.sin(math.tau * k / 10) * r) for k in range(10)] for r, h in ((0.02, 3.14), (0.07, 3.08), (0.1, 2.92), (0.085, 2.92))], 'Brass', (True, True), smooth=True)
        luz(b, 0, 2.8, -0.4, 'LumeCyan', 10, 2.0, 0.1, 0.4)
    o.depois.append(centro)
    firme = o.cheio
    o.cheio = lambda x, y, z, menos=None: firme(x, y, z, menos) or ((None, 1) if math.hypot(x, z + 1.6) < 3.25 and -0.2 < y < 0.18 else None)
    o.poe('erm_oferenda', -1.0, 0.45, 8, y=0.18, semente=0)
    o.poe('erm_oferenda', 0.4, -3.9, 172, y=0.18, semente=1)
    coloca(o, ('erm_dolmen_osso', -3.6, 11.0, 200, {'semente': 0}), ('erm_dolmen_osso', 4.4, 10.4, 160, {'semente': 1}), ('erm_dolmen_osso', -9.6, 10.2, 140, {'semente': 1}), ('erm_dolmen_osso', 10.6, 8.2, -130, {'semente': 0}))
    x, z, g, h, w = pedras[3]
    ossos(o, ('ossinhos_a', x - 2.2, z + 1.8, 30, 1.2), ('cranio_a', -5.0, 9.0, 160, 0.4), ('vertebra_a', 8.8, 6.6, 30, 0.6), ('costela_b', -10.6, -9.8, 60, 0.42))
    o.poe('mato_roupas', x * 0.62, -1.6 + (z + 1.6) * 0.62, 20, semente=1)
    o.caixa(None, 'roupas', 5.0, -4.2, -60)
    o.caixa(None, 'mercado', -5.2, -5.4, 45)
    o.caixa(None, 'ferramentas', -10.6, 8.4, 125)
    o.ponto(None, 'saque', 'Gold', 1.4, 0.2, 0.6, 0, 0.4, 0)
    o.ponto(None, 'saque', 'Gold', -1.7, 0.2, -3.5, 0, 0.3, 0)
    for q in ((4.6, 2.2), (-4.8, 1.0), (2.6, -7.2), (-3.4, -7.4), (9.8, 5.0), (-8.4, 10.4), (0.8, 8.6)): achado(o, 'Camp', *q)
    bicharada(o, (4.6, 0.2), (-5.0, -1.8), (1.4, 4.6), (-2.2, -8.0), (11.0, 5.6))
    limpo(o, 0, -0.6, 6.4, 5.8, 25)
    quem_tentou(o, 9.8, 11.4, -20, 0)
    pisa(o, [(0, 15.8), (-0.2, 11.0), (0, 4.6)], 1.8, monte=False)
    montes(o, (-12.6, 10.4, 1.4, 0.7), (13.4, -2.4, 1.4, 0.8), (-13.2, -10.6, 1.6, 0.9))
    secas(o, (-14.0, 0.6, 6.0, 0.9), (13.4, -11.6, 6.6, -0.8))
    placas_no_poste(o, -2.2, 14.0, 12, (('DEIXE ALGO', 'PlankLight', 'WoodDark', 0), ('NÃO LEVE NADA', 'PlankDark', 'Bone', -5)))
    for x, z, g, h, w in pedras: tronco(o, x, z, 2)
    mapa(o, 'SlateDark', 0, -1.6, 20, 20)
    sitio(o, 'nivelado', 19, 9)
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('longe60', (16, 6, 60), (0, 3, 0)), ('chegada', (4, 1.8, 16.5), (0, 2.8, -2)), ('longe', (-26, 7, 36), (0, 2.6, -2)), ('altar', (2.4, 1.85, 4.4), (-0.4, 2.0, -2)), ('caida', (4.0, 1.9, -4.0), (pedras[3][0], 0.5, pedras[3][1])), ('costas', (-3.0, 1.9, -9.0), (0.4, 2.4, -1))]
    o.termina()


@predio
def ninho_neve_e():
    o = Obra('ninho_neve_e', 'TUNDRA/')
    grandes = []
    for i in range(15):
        g = 180 + (i - 7) * 21.5
        d = abs((g + 180) % 360 - 180)
        if d < 24 or abs(g - 97) < 9: continue
        a, k = math.radians(g), 1 - abs(i - 7) / 9
        r = 8.0 + 0.7 * math.sin(i * 2.1)
        grandes.append((math.sin(a) * r, -1.6 + math.cos(a) * r, g, 4.2 + 5.6 * k + 1.2 * math.sin(i * 3.3), 0.78 + 0.42 * k))

    Bacia(o, ((-12.6, -9.0, 5.0, 5.0, 2.6), (0.0, -14.8, 8.0, 4.4, 3.4), (12.4, -9.4, 5.0, 5.2, 2.8), (14.2, 1.0, 3.6, 5.4, 1.5), (-14.4, 0.6, 3.6, 5.6, 1.7), (-8.0, -11.0, 5.0, 4.0, 1.4), (8.4, -11.0, 5.0, 4.0, 1.4)), lambda x, z: suave((math.hypot(x, z + 1.6) - 7.3) / 3.2) * suave((6.5 - z) / 4.0), 6).desenha('vale', 1.3)

    def coroa():
        for i, (x, z, g, h, r) in enumerate(grandes):
            b, a = bloco('coroa_%d' % (i // 3)), math.radians(g)
            f = h * 0.3
            b.casco(cristalGelo(b.k, (x, -0.8, z), (x + math.sin(a) * f, h, z + math.cos(a) * f), r, 100 + i, 6 + i % 2))
            deriva(b, o, x, z, r * 1.2, r * 0.4, 30 + i, 1.1, g, 12)
            for q in range(4):
                s, w = a + (q - 1.5) * 0.13, r * (0.2 + 0.1 * (q % 3))
                d = 7.35 + 0.9 * (q % 2)
                px, pz = math.sin(s) * d, -1.6 + math.cos(s) * d
                pedraGelo(b.k, (px, o.terreno(px, pz) + w * 0.25, pz), (w * 1.2, w * 0.8, w), 660 + i * 5 + q, 9)
            for q in range(3):
                s = a + (-0.24, 0.22, 0.05)[q]
                d = 8.0 + (0.9, 1.2, -1.15)[q]
                hh = h * (0.42, 0.34, 0.2)[q]
                b.casco(cristalGelo(b.k, (math.sin(s) * d, -0.6, -1.6 + math.cos(s) * d), (math.sin(s) * (d + hh * 0.4 * (1 if q < 2 else -0.5)), hh, -1.6 + math.cos(s) * (d + hh * 0.4 * (1 if q < 2 else -0.5))), r * 0.55, 200 + i * 5 + q, 5))
    o.depois.append(coroa)

    def piso():
        b, rng = bloco('piso_gelo'), random.Random(9)
        n = 18
        pt = lambda r, i: Vector((math.sin(math.tau * i / n) * r, 0.05, -1.6 + math.cos(math.tau * i / n) * r))
        raios = (0.0, 1.9, 3.8, 5.7, 7.0)
        desvio = {(q, i): Vector((rng.uniform(-0.3, 0.3), rng.uniform(-0.012, 0.016), rng.uniform(-0.3, 0.3))) for q in range(1, 4) for i in range(n)}
        v = lambda q, i: pt(raios[q], i % n) + desvio.get((q, i % n), Vector())
        for q in range(4):
            for i in range(n):
                f = [v(q, i), v(q + 1, i), v(q + 1, i + 1), v(q, i + 1)] if q else [v(0, 0), v(1, i), v(1, i + 1)]
                m = sum(f, Vector()) / len(f)
                rodeia(f, m, 0.05, b.k, 'LumeWhite', ('BossReserved07', 'IceDark', 'Ice', 'GlacierIce')[min(3, q + (rng.random() < 0.3))])
        for i in range(n): b.k.quad(pt(7.6, i) - Vector((0, 0.3, 0)), pt(7.6, i + 1) - Vector((0, 0.3, 0)), v(4, i + 1), v(4, i), 'Snow')
        b.casco([pt(7.0, i) + Vector((0, y, 0)) for i in range(n) for y in (0, -0.3)])
    o.depois.append(piso)

    def coracao():
        b = bloco('coracao')
        for i, (g, h, r, t) in enumerate(((10, 3.4, 0.6, 0.3), (80, 2.4, 0.5, 0.8), (150, 2.8, 0.55, 0.9), (215, 2.0, 0.45, 0.9), (290, 2.6, 0.5, 0.8), (340, 1.5, 0.4, 0.9))):
            a = math.radians(g)
            b.casco(cristalGelo(b.k, (math.sin(a) * 0.5, -0.4, -2.6 + math.cos(a) * 0.5), (math.sin(a) * (0.5 + t), h, -2.6 + math.cos(a) * (0.5 + t)), r, 300 + i, 6, tons=('LumeBlueDeep', 'BossReserved07', 'LumeBlue', 'LumeCyan')))
        ovosLume(b, 0.0, 0.1, -0.9, 0.9, 7, 5, ('LumeCyan', 'Crystal'))
        ovosLume(b, -1.9, 0.1, -3.2, 0.7, 5, 8, ('LumeCyan', 'Crystal'))
        luz(b, 0, 2.4, -0.8, 'LumeCyan', 14, 2.6, 0.12, 0.35)
        topo = [Vector((x + math.sin(math.radians(g)) * h * 0.16, h * 0.55, z + math.cos(math.radians(g)) * h * 0.16)) for x, z, g, h, r in grandes]
        for i in (0, 2, 4, 6, 8):
            if i + 1 >= len(topo): continue
            p, q = topo[i], topo[i + 1]
            if (p - q).length > 5.2: continue
            fim = [Vector((0.2 * k - 0.4, 2.3 - 0.12 * k, -2.6)) for k in range(5)]
            lencol(b, [p.lerp(q, k / 4) for k in range(5)], fim, 0.9, 5, 0.022, 3 + i, 0.1, False)
    o.depois.append(coracao)
    for i, (x, z, yaw, k) in enumerate(((-4.6, 0.8, 110, 0), (4.8, -0.2, -100, 1), (-3.6, -5.4, 40, 1), (3.4, -5.8, -30, 0), (-5.6, -2.4, 80, 0), (5.6, -3.4, -70, 2), (0.2, -6.9, 5, 1))): o.poe('erm_casulo', x, z, yaw, semente=k, y=0.03)

    def lanterna():
        b = bloco('achado_lanterna')
        desenha(b, 'lampiao', 4.5, 0.06, -3.0, 0)
        luz(b, 4.5, 0.9, -3.0, 'TorchGlow', 6, 1.6, 0.1, 2)
    o.depois.append(lanterna)
    o.poe('mato_roupas', 3.6, -2.2, 40, y=0.05, semente=2)
    o.caixa(None, 'roupas', -2.0, -6.4, 20, y=0.05)
    o.caixa(None, 'ferramentas', -9.6, 9.0, 130)
    o.caixa(None, 'mercado', 11.2, 8.6, -130)
    for q, tag in (((4.0, -4.2), 'Clothing'), ((-2.4, 1.6), 'Camp'), ((2.2, 1.8), 'Camp'), ((-0.4, -5.2), 'Gold')): o.ponto(None, 'saque', tag, q[0], 0.07, q[1], 0, 0.4, 0)
    for q in ((3.0, 7.4), (-3.4, 8.2), (12.4, 1.0), (-12.4, -4.4), (1.0, 11.6)): achado(o, 'Camp', *q)
    bicharada(o, (-2.8, 2.6), (3.0, 2.8), (2.6, -3.6), (-7.4, 8.0), (8.4, 6.0))
    quem_tentou(o, 7.4, 11.8, -20, 2)
    lascas(o, (-9.8, 7.0, 0.5, 1.7, -0.6), (11.0, 3.6, 0.5, 1.8, 0.6), (-4.4, 12.0, 0.4, 1.1, 0.4))
    montes(o, (-12.8, 10.0, 1.4, 0.7), (13.6, 9.4, 1.3, 0.7), (-3.4, 14.2, 0.9, 0.4))
    secas(o, (-14.4, 1.8, 5.6, 0.7), (14.4, 4.0, 6.0, -0.6))
    pisa(o, [(0, 15.8), (0.2, 11.0), (0, 6.1)], 2.0, monte=False, solta=(1,))
    placas_no_poste(o, -2.4, 13.4, 12, (('SÓ OLHAR', 'PlankLight', 'WoodDark', 0),))
    for x, z, *_ in grandes: tronco(o, x, z, 3)
    mapa(o, 'Ice', 0, -2, 22, 22)
    sitio(o, 'nivelado', 19, 9)
    portao(o, 0, 15.8, 0, 4)
    o.vistas += [('longe60', (16, 6, 60), (0, 4, 0)), ('chegada', (4, 1.8, 17), (0, 3.4, -3)), ('longe', (-28, 8, 38), (0, 4, -3)), ('dentro', (0.6, 1.9, 5.4), (0, 2.0, -5)), ('casulos', (1.0, 1.8, 1.8), (-5.0, 1.0, -3)), ('aberto', (2.4, 1.7, -1.4), (5.4, 1.0, -3.4))]
    o.termina()


if __name__ == '__main__': monta_pedida()
