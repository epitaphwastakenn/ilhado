from OFICINA import *
from mathutils.bvhtree import BVHTree
from mathutils.geometry import tessellate_polygon
from ABISMO_marcenaria import escrita, letras, medida_texto

liso_ = dict(raros=('Airliner',), fiada=1.2, pedra=(1.2, 2.4), tinta=0.0, relevo=0.0, alto=0.02)
estilos.update({
    'casco_branco': dict(liso_, base='Airliner', tons=('Airliner',), topo='SteelGrayDark', moldura='SteelGrayLight', vao='SteelGrayLight'),
    'casco_azul': dict(liso_, base='AquaDeep', tons=('AquaDeep',), topo='SteelGrayDark', moldura='SteelGrayLight', vao='SteelGrayDark'),
    'casco_vermelho': dict(liso_, base='HullRed', tons=('HullRed',), topo='SteelGrayDark', moldura='SteelGrayDark', vao='SteelGrayDark'),
    'nau_creme': dict(liso_, baixo=('VerdigrisDark', 1.15), base='Airliner', tons=('Airliner',), topo='SteelGrayDark', moldura='SteelGrayDark', vao='SteelGrayDark'),
    'nau_menta': dict(liso_, baixo=('Verdigris', 1.15), base='Airliner', tons=('Airliner',), topo='SteelGrayDark', moldura='SteelGrayDark', vao='SteelGrayDark'),
    'nau_celeste': dict(liso_, baixo=('DeepBlue', 1.15), base='Airliner', tons=('Airliner',), topo='SteelGrayDark', moldura='SteelGrayDark', vao='SteelGrayDark'),
    'nau_lambri': dict(liso_, baixo=('WoodDark', 1.15), base='PlasterCream', tons=('PlasterCream',), topo='WoodDark', moldura='WoodDark', vao='WoodDark'),
    'nau_branca': dict(liso_, baixo=('SteelGrayLight', 1.15), base='Airliner', tons=('Airliner',), topo='SteelGrayDark', moldura='SteelGrayLight', vao='SteelGrayLight'),
    'nau_salao': dict(liso_, baixo=('WoodDark', 1.15), base='PlasterPeach', tons=('PlasterPeach',), topo='WoodDark', moldura='WoodDark', vao='WoodDark'),
    'nau_porao': dict(liso_, base='MetalPlate', tons=('MetalPlate',), topo='SteelGrayDark', moldura='SteelGrayDark', vao='SteelGrayDark'),
    'nau_maquinas': dict(liso_, base='MetalPlate', tons=('MetalPlate',), topo='SteelGrayDark', moldura='SteelGrayDark', vao='SteelGrayDark')})
pisos.update({
    'conves': dict(lado=(3.4, 0.36), tons=('PlankLight', 'WoodLight', 'PlankLight', 'DeadWood', 'PlankDark'), chance=1.0),
    'parquete': dict(lado=(1.2, 0.4), tons=('WoodLight', 'PlankLight', 'PlankDark'), chance=1.0),
    'chapa_piso': dict(lado=(2.0, 2.0), xadrez=('MetalPlateDark', 'SteelGrayDark')),
    'porao_piso': dict(lado=(2.4, 2.4), xadrez=('SteelGrayDark', 'MetalPlateDark')),
    'damas': dict(lado=(0.6, 0.6), xadrez=('PlasterWhite', 'TimberRed'), falta=0.0),
    'azulejo_piso': dict(lado=(0.8, 0.8), xadrez=('LabTeal', 'Verdigris')),
    'linoleo_verde': dict(lado=(2.0, 2.0), tons=('VerdigrisDark',), chance=0.0),
    'linoleo_azul': dict(lado=(2.0, 2.0), tons=('DeepBlue',), chance=0.0),
    'linoleo_claro': dict(lado=(2.0, 2.0), tons=('LeadGray',), chance=0.0),
    'carpete': dict(lado=(2.0, 2.0), tons=('Velvet',), chance=0.0)})
cor_piso.update({'conves': 'PlankLight', 'parquete': 'WoodLight', 'chapa_piso': 'MetalPlateDark', 'porao_piso': 'SteelGrayDark', 'damas': 'PlasterWhite', 'azulejo_piso': 'SteelGrayLight', 'carpete': 'Velvet', 'linoleo_verde': 'VerdigrisDark', 'linoleo_azul': 'DeepBlue', 'linoleo_claro': 'LeadGray'})
borda_piso.update({'conves': 'SteelGrayDark', 'parquete': 'WoodDark', 'chapa_piso': 'Hazard', 'porao_piso': 'Hazard', 'damas': 'SteelGrayDark', 'azulejo_piso': 'SteelGrayDark', 'carpete': 'WoodDark', 'linoleo_verde': 'Hazard', 'linoleo_azul': 'Hazard', 'linoleo_claro': 'Hazard'})


def meio_termo(a, c, t): return a + (c - a) * min(1.0, max(0.0, t))


class Casco:
    fundo, vermelho, branco = -9.6, 0.35, 4.9

    def __init__(self, xa=-24.0, xb=33.0, boca=9.0, conves=6.4, castelo=9.4, xc=-29.0, lisos=20):
        self.xa, self.xb, self.boca, self.conves, self.castelo, self.xc = xa, xb, boca, conves, castelo, xc
        self.ts = [1 - (1 - i / lisos) ** 1.25 for i in range(lisos + 1)]
        self.ps = [math.sin(i / lisos * math.pi / 2) for i in range(lisos + 1)]
        self.amassos, self.rugas = [], []

    def roda(self, y): return -38.7 - 0.31 * y

    def popa(self, y): return meio_termo(35.2, 42.0, ((y + 4.2) / 7.4)) if y > -4.2 else 35.2

    def bojo(self, y):
        if y >= -4: return 1.0
        return 0.55 + 0.45 * math.cos(min(1.0, (-4 - y) / 5.6) * math.pi / 2)

    def planta(self, x, y):
        if x < self.xa:
            t = min(1.0, (self.xa - x) / (self.xa - self.roda(y)))
            q = self.boca * (1 - t ** max(1.3, 1.62 + 0.09 * (y + 2.2)))
        elif x > self.xb:
            t = min(1.0, (x - self.xb) / (self.popa(y) - self.xb))
            k = min(1.0, max(0.0, (y + 4.2) / 7.4))
            q = self.boca * (1 - t ** meio_termo(1.5, 2.5, k)) ** meio_termo(0.95, 0.5, k)
        else: q = self.boca
        return max(0.11, q * self.bojo(y))

    def ponto(self, lado, ponta, t, y):
        x = self.xa + (self.roda(y) - self.xa) * t if ponta < 0 else self.xb + (self.popa(y) - self.xb) * t
        z = self.planta(x, y)
        p = Vector((x, y, lado * z))
        for c, r, f in self.amassos:
            d = (p - Vector(c)).length
            if d < r:
                k = (1 - d / r) ** 1.4
                p += Vector(f) * k * (0.75 + 0.5 * ruido(p.x * 1.3, p.y * 1.3, p.z))
                p.y += 0.25 * k * ruido(p.x * 2.1, p.y * 1.7, 3.0)
        for c, r, alto in self.rugas:
            d = (Vector((x, y, lado * z)) - Vector(c)).length
            if d < r: p.z += lado * alto * (1 - d / r) ** 0.8 * math.sin(x * 2.9 + y * 1.1 + 0.8 * math.sin(y * 1.9))
        return p

    def pele(self, x, y, lado):
        if self.xa <= x <= self.xb: return lado * self.boca
        ponta, fim = (-1, self.roda(y)) if x < self.xa else (1, self.popa(y))
        t = (self.xa - x) / (self.xa - fim) if ponta < 0 else (x - self.xb) / (fim - self.xb)
        ts = self.ts if ponta < 0 else self.ps
        t = min(max(t, 0.0), 1.0)
        i = min(len(ts) - 2, max(0, next((j for j in range(len(ts) - 1) if ts[j + 1] >= t), len(ts) - 2)))
        a, c = self.ponto(lado, ponta, ts[i], y), self.ponto(lado, ponta, ts[i + 1], y)
        k = 0.0 if abs(c.x - a.x) < 1e-6 else min(1.0, max(0.0, (x - a.x) / (c.x - a.x)))
        return a.z + (c.z - a.z) * k

    def borda(self, x):
        if x > 0: return self.conves + 1.1 + 0.55 * max(0.0, (x - self.xb) / 9) ** 1.6
        if x > self.xc + 2.2: return self.conves + 1.1
        if x > self.xc - 0.6: return meio_termo(self.castelo + 1.05, self.conves + 1.1, (x - self.xc + 0.6) / 2.8)
        return self.castelo + 1.05 + 0.75 * ((self.xc - x) / 13) ** 1.5

    def xs(self, y, passo=1.6):
        n = round((self.xb - self.xa) / passo)
        return [self.xa + (self.roda(y) - self.xa) * t for t in self.ts[::-1]] + [self.xa + (self.xb - self.xa) * i / n for i in range(1, n)] + [self.xb + (self.popa(y) - self.xb) * t for t in self.ps]

    def desenha(self, b):
        k = b.k
        for ponta, ts in ((-1, self.ts), (1, self.ps)):
            for lado in (1, -1):
                niveis = [self.fundo, -6.8, -4.0, -2.4, -1.0, self.vermelho, 1.3, 2.2, 3.1, 4.0, self.branco, 5.7, self.conves]
                cor = lambda y: 'HullRed' if y < self.vermelho - 0.01 else 'AquaDeep' if y < self.branco - 0.01 else 'Airliner'
                for y0, y1 in zip(niveis, niveis[1:]):
                    for t0, t1 in zip(ts, ts[1:]):
                        f = [self.ponto(lado, ponta, t, y) for t, y in ((t0, y0), (t1, y0), (t1, y1), (t0, y1))]
                        m = sum(f, Vector()) / 4
                        azul = cor(y0)
                        if azul == 'AquaDeep': azul = tom_da_chapa(m.x, y0, lado)
                        vira(k, f, azul, (ponta * 0.2, 0, lado) if t1 < 0.98 else (ponta, 0, lado * 0.4))
                self.amurada(b, ponta, lado, ts)
            for y0, y1 in ((self.fundo, self.vermelho), (self.vermelho, self.branco), (self.branco, self.conves)):
                if ponta > 0: continue
                n = max(1, round((y1 - y0) / 2))
                for i in range(n):
                    a, c = y0 + (y1 - y0) * i / n, y0 + (y1 - y0) * (i + 1) / n
                    vira(k, [self.ponto(1, -1, 1, a), self.ponto(-1, -1, 1, a), self.ponto(-1, -1, 1, c), self.ponto(1, -1, 1, c)], 'HullRed' if y1 <= self.vermelho else 'AquaDeep' if y1 <= self.branco else 'Airliner', (-1, 0, 0))
            self.miolo(b, ponta, ts)
        niveis = [-3.0, -4.0, -6.0, -8.0, self.fundo]
        for lado in (1, -1):
            for y0, y1 in zip(niveis, niveis[1:]):
                f = [Vector((x, y, lado * self.planta(0, y))) for x, y in ((self.xa, y0), (self.xb, y0), (self.xb, y1), (self.xa, y1))]
                vira(k, f, 'HullRed', (0, -0.5, lado))
        b.solido(self.xa, self.fundo, -8.0, self.xb, -4.0, 8.0)
        for lado in (1, -1): b.solido(self.xa, -4.0, min(lado * 8.4, lado * 9.0), self.xb, -2.9, max(lado * 8.4, lado * 9.0))

    def amurada(self, b, ponta, lado, ts):
        k, esp = b.k, 0.2
        base = [self.ponto(lado, ponta, t, self.conves) for t in ts]
        topo = [self.ponto(lado, ponta, t, self.borda(p.x)) for t, p in zip(ts, base)]
        meio = [self.ponto(lado, ponta, t, (self.conves + self.borda(p.x)) / 2) for t, p in zip(ts, base)]

        def dentro(p):
            z = max(0.0, abs(p.z) - esp * 1.15)
            q = Vector((p.x, p.y, math.copysign(z, lado)))
            limite = self.roda(p.y) + 0.45 if ponta < 0 else self.popa(p.y) - 0.24
            q.x = max(q.x, limite) if ponta < 0 else min(q.x, limite)
            return q
        for i in range(len(ts) - 1):
            fora = Vector((ponta * 0.2, 0, lado)) if ts[i + 1] < 0.98 else Vector((ponta, 0, lado * 0.4))
            a, c = base[i], base[i + 1]
            for u, v in ((base, meio), (meio, topo)): vira(k, (u[i], u[i + 1], v[i + 1], v[i]), 'Airliner', fora)
            piso_ = [self.castelo if ponta < 0 and p.x < self.xc else self.conves for p in (a, c)]
            t0, t1 = dentro(topo[i]), dentro(topo[i + 1])
            m0, m1 = [dentro(self.ponto(lado, ponta, ts[j], y - 0.05)) for j, y in ((i, piso_[0]), (i + 1, piso_[1]))]
            vira(k, (m0, m1, t1, t0), 'Airliner', -fora)
            vira(k, (topo[i], topo[i + 1], t1, t0), 'SteelGrayDark', (0, 1, 0))
            b.casco([a, c, topo[i], topo[i + 1], dentro(a), dentro(c), t0, t1])

    def miolo(self, b, ponta, ts):
        for i in range(0, len(ts) - 1, 2):
            j = min(i + 2, len(ts) - 1)
            for y0, y1 in ((self.fundo, -4.0), (-4.0, 0.6), (0.6, self.conves - 0.02)): b.casco([self.ponto(lado, ponta, t, y) for lado in (1, -1) for t in (ts[i], ts[j]) for y in (y0, y1)])

    def tabuado(self, b, x0, x1, y, dentro, cor='conves', seed=5):
        k, tons, rng = b.d, pisos[cor]['tons'], random.Random(seed)
        larg = 0.36
        n = max(1, round((x1 - x0) / 0.8))
        zs = int(self.boca / larg) + 1
        base = []
        for i in range(n):
            a, c = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
            za, zc = self.planta(a, y) - 0.12, self.planta(c, y) - 0.12
            for lado in (1, -1):
                d = dentro if isinstance(dentro, (int, float)) else dentro(a)
                if max(za, zc) <= d + 0.02: continue
                f = [(a, y, lado * min(d, za)), (c, y, lado * min(d, zc)), (c, y, lado * max(d, zc)), (a, y, lado * max(d, za))]
                vira(b.k, f, cor_piso[cor], (0, 1, 0))
                vira(b.k, [(p[0], y - 0.4, p[2]) for p in f], 'SteelGrayDark', (0, -1, 0))
                b.casco([(p[0], q, p[2]) for p in f for q in (y - 0.4, y)])
        for lado in (1, -1):
            for j in range(zs):
                u0, u1 = j * larg + 0.012, (j + 1) * larg - 0.012
                desl = rng.uniform(0, 2.6)
                x = x0 - desl
                while x < x1:
                    a, c = max(x0, x) + 0.012, min(x1, x + 3.2) - 0.012
                    x += 3.2
                    tom_ = rng.choice(tons)
                    m = max(1, round((c - a) / 0.8))
                    for q in range(m):
                        p0, p1 = a + (c - a) * q / m, a + (c - a) * (q + 1) / m
                        d = dentro if isinstance(dentro, (int, float)) else dentro((p0 + p1) / 2)
                        z0, z1 = max(u0, d), [min(u1, self.planta(w, y) - 0.14) for w in (p0, p1)]
                        if min(z1) - z0 < 0.03: continue
                        vira(k, [(p0, y + 0.012, lado * z0), (p1, y + 0.012, lado * z0), (p1, y + 0.012, lado * z1[1]), (p0, y + 0.012, lado * z1[0])], tom_, (0, 1, 0))


def tom_da_chapa(x, y, lado):
    sorte = random.Random(math.floor((x + 60) / 4.6) * 131 + (17 if y > 2.0 else 0) + (7 if lado > 0 else 0)).random()
    return 'DeepBlue' if sorte < 0.2 else 'DeepBlack' if sorte > 0.86 else 'AquaDeep'


class Pele:
    def __init__(self, casco, corpo): self.h, self.c = casco, corpo

    def cheio(self, x, y, lado, folga=0.0):
        if not self.h.xa < x < self.h.xb: return True
        return all(self.c.em(x + d, y, lado * (self.h.boca - 0.06)) > 0 for d in ((-folga, 0, folga) if folga else (0,)))

    def fio(self, y, lado):
        pts = [Vector((x, y, lado * self.h.planta(x, y))) for x in self.h.xs(y)]
        for ponta, ts, i0 in ((-1, self.h.ts[::-1], 0), (1, self.h.ps, len(pts) - len(self.h.ps))):
            for i, t in enumerate(ts): pts[i0 + i] = self.h.ponto(lado, ponta, t, y)
        return pts

    def cinta(self, b, y, alto=0.16, sai=0.09, cor='SteelGrayLight', x0=-99, x1=99):
        for lado in (1, -1):
            pts = self.fio(y, lado)
            fora = []
            for i, p in enumerate(pts):
                d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
                fora.append(Vector((-d.z, 0, d.x)) * lado if d.x > 0 else Vector((d.z, 0, -d.x)) * lado)
            for i in range(len(pts) - 1):
                a, c = pts[i], pts[i + 1]
                m = (a + c) / 2
                if not x0 <= m.x <= x1 or not all(self.cheio(q.x, y + w, lado) for q in (a.lerp(c, 0.1), m, a.lerp(c, 0.9)) for w in (0, alto)): continue
                n0, n1 = fora[i], fora[i + 1]
                g = lambda p, n, u, v: p + n * u + Vector((0, v, 0))
                n = n0 + n1
                vira(b.d, (g(a, n0, sai, alto * 0.25), g(c, n1, sai, alto * 0.25), g(c, n1, sai, alto * 0.75), g(a, n0, sai, alto * 0.75)), cor, n)
                vira(b.d, (g(a, n0, sai, alto * 0.75), g(c, n1, sai, alto * 0.75), g(c, n1, -0.02, alto), g(a, n0, -0.02, alto)), cor, n + Vector((0, 2, 0)))
                vira(b.d, (g(a, n0, sai, alto * 0.25), g(c, n1, sai, alto * 0.25), g(c, n1, -0.02, 0), g(a, n0, -0.02, 0)), cor, n - Vector((0, 2, 0)))

    def rebites(self, b, y, passo=0.42, r=0.045, cor='SteelGrayLight', x0=-99, x1=99):
        for lado in (1, -1):
            pts, resto = self.fio(y, lado), 0.0
            for a, c in zip(pts, pts[1:]):
                L = (c - a).length
                d = (c - a) / max(L, 1e-6)
                n = Vector((-d.z, 0, d.x)) * lado
                if n.z * lado < 0: n = -n
                s = resto
                while s < L:
                    p = a + d * s
                    s += passo
                    if x0 <= p.x <= x1 and self.cheio(p.x, y, lado, 0.1) and not (lado > 0 and any((p - Vector(q[0])).length < q[1] for q in self.h.amassos + self.h.rugas)): self.rebite(b.d, p, d, n, r, cor)
                resto = s - L

    def rebite(self, k, p, d, n, r, cor):
        q = [p + d * r * u + Vector((0, r * v, 0)) for u, v in ((-1, 0), (0, -1), (1, 0), (0, 1))]
        t = p + n * r * 0.7
        for i in range(4): vira(k, (q[i], q[(i + 1) % 4], t), cor, n + (q[i] + q[(i + 1) % 4]) / 2 - p)

    def emenda(self, b, x, y0, y1, passo=0.42):
        cortes = [q for q in (y0, self.h.vermelho, self.h.branco, y1) if y0 <= q <= y1]
        trechos = [(p + (q - p) * i / n, p + (q - p) * (i + 1) / n) for p, q in zip(cortes, cortes[1:]) for n in (max(1, round((q - p) / 0.4)),) for i in range(n)]
        for lado in (1, -1):
            z = lado * self.h.boca
            for a, c in trechos:
                if not all(self.cheio(x + d, q, lado) for d in (-0.14, 0.14) for q in (a, (a + c) / 2, c)): continue
                cor = 'HullRed' if c <= self.h.vermelho + 0.05 else 'AquaDeep' if c <= self.h.branco + 0.05 else 'Airliner'
                p = lambda u, v, w: (x + u, v, z + lado * w)
                vira(b.d, (p(-0.1, a, 0.014), p(0.1, a, 0.014), p(0.1, c, 0.014), p(-0.1, c, 0.014)), cor, (0, 0, lado))
                for u in (-0.1, 0.1): vira(b.d, (p(u, a, 0), p(u, a, 0.014), p(u, c, 0.014), p(u, c, 0)), 'SteelGrayDark', (u, 0, 0))
                for u in (-0.055, 0.055) if trechos.index((a, c)) % 2 else (): self.rebite(b.d, Vector(p(u, (a + c) / 2, 0.014)), Vector((1, 0, 0)), Vector((0, 0, lado)), 0.035, 'SteelGrayLight')

    def mancha(self, b, x, y, larg, desce, lado, cor='Rust', seed=1, sai=0.02):
        rng = random.Random(seed)
        fios, u = [], x - larg / 2
        while u < x + larg / 2:
            w = rng.uniform(0.035, 0.11)
            fios.append((u, w, desce * rng.uniform(0.3, 1.0) * (1.05 - abs(u - x) / larg)))
            u += w + rng.uniform(0.0, 0.05)
        for u, w, cai in fios:
            f = [(u, y), (u + w, y), (u + w * 0.62, y - cai * 0.75), (u + w * 0.5, y - cai), (u + w * 0.3, y - cai * 0.7)]
            if not all(self.cheio(u, v, lado) for u, v in f): continue
            pts = [Vector((u, v, lado * (abs(self.h.pele(u, v, lado)) + sai))) for u, v in f]
            vira(b.d, pts, cor, (0, 0, lado))

    def chapas(self, b, seams, y0, y1, sai=0.008):
        for lado in (1, -1):
            for x0, x1 in zip(seams, seams[1:]):
                n = max(1, round((x1 - x0) / 4.6))
                for i in range(n):
                    for a, c in ((y0, 1.62), (1.78, y1)):
                        p, q = x0 + 0.12 + (x1 - x0 - 0.24) * i / n, x0 + 0.12 + (x1 - x0 - 0.24) * (i + 1) / n - 0.04
                        cor = tom_da_chapa((p + q) / 2, a, lado)
                        if cor == 'AquaDeep': continue
                        u, passo = p, 0.5
                        trechos = []
                        while u < q - 0.01:
                            v = min(q, u + passo)
                            for j in range(4):
                                g, h = a + (c - a) * j / 4, a + (c - a) * (j + 1) / 4
                                if all(self.cheio(s, t, lado) for s in (u, v) for t in (g + 0.01, h - 0.01)): trechos.append((u, v, g, h))
                            u = v
                        for j in range(4):
                            g = a + (c - a) * j / 4
                            linha = [t for t in trechos if abs(t[2] - g) < 1e-6]
                            k = 0
                            while k < len(linha):
                                m = k
                                while m + 1 < len(linha) and abs(linha[m + 1][0] - linha[m][1]) < 1e-6: m += 1
                                u, v, _, h = linha[k][0], linha[m][1], 0, linha[k][3]
                                z = lado * (self.h.boca + sai)
                                vira(b.d, [(u, g, z), (v, g, z), (v, h, z), (u, h, z)], cor, (0, 0, lado))
                                k = m + 1

    def ferrugem(self, b, x, y, larg, desce, lado, seed=1, sai=0.024):
        rng = random.Random(seed)
        tons = ('MangeDeep', 'RoofTileDark', 'Rust') if y < self.h.branco else ('DrillWorn', 'SandstoneDark', 'Rust')
        for fator, cor, s in ((1.0, tons[0], sai), (0.66, tons[1], sai + (0.02 if x < -24 else 0.008)), (0.34, tons[2], sai + (0.04 if x < -24 else 0.016))):
            w = larg * fator
            n = max(2, round(w / 0.2))
            for i in range(n):
                q = 1 - abs((i + 0.5) / n * 2 - 1) ** 1.5
                cai = desce * (0.35 + 0.65 * fator) * max(0.1, q) * rng.uniform(0.35, 1.0)
                meio, meia = x - w / 2 + w * (i + 0.5) / n + rng.uniform(-0.03, 0.03), w / n * rng.uniform(0.5, 0.75)
                m = max(1, math.ceil(cai / 1.2))
                for j in range(m):
                    a, c = y - cai * j / m, y - cai * (j + 1) / m
                    g, h = meia * (1 - j / m) ** 0.8 + 0.012, meia * (1 - (j + 1) / m) ** 0.8 + 0.012
                    f = [(meio - g, a), (meio + g, a), (meio + h, c), (meio - h, c)]
                    if not all(self.cheio(p, v - 0.01, lado) for p, v in f + [(meio + d, a + (c - a) * t) for t in (0.25, 0.5, 0.75) for d in (-meia, meia)]): break
                    pts = [Vector((p, v, lado * (abs(self.h.pele(p, v, lado)) + s + 0.0004 * i))) for p, v in f]
                    vira(b.d, pts, cor, (0, 0, lado))

    def risco(self, b, x0, x1, y0, y1, alto, lado, cor='SteelGrayLight', sai=0.03):
        n = max(2, round(abs(x1 - x0) / 0.8))
        for i in range(n):
            a, c = i / n, (i + 1) / n
            f = [(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t + s * alto * math.sin(math.pi * min(0.97, max(0.03, t))) / 2) for t, s in ((a, -1), (c, -1), (c, 1), (a, 1))]
            if not all(self.cheio(p, v, lado) for p, v in f): continue
            vira(b.d, [Vector((p, v, lado * (abs(self.h.pele(p, v, lado)) + sai))) for p, v in f], cor, (0, 0, lado))

    def limo(self, b, y0, base, alto, cor, seed=1, sai=0.013, passo=0.8):
        for lado in (1, -1):
            pts = []
            for p in self.fio(y0, lado):
                if not pts or (p - pts[-1]).length > 0.95: pts.append(p)
            for a, c in zip(pts, pts[1:]):
                m = max(1, round((c - a).length / passo))
                for i in range(m):
                    p, q = a.lerp(c, i / m), a.lerp(c, (i + 1) / m)
                    h = [max(0.05, base + alto * (0.5 + 0.9 * ruido(w.x * 0.9, seed * 3.1 + lado, w.x * 0.21))) for w in (p, q)]
                    if not all(self.cheio(w.x, y0 + g, lado) for w, g in ((p, 0.02), (q, 0.02), (p, h[0]), (q, h[1]))): continue
                    d = (q - p).normalized()
                    n = Vector((-d.z, 0, d.x)) * lado
                    if n.z * lado < 0: n = -n
                    topo = [Vector((w.x, y0 + g, lado * self.h.planta(w.x, y0 + g))) if abs(w.z) > 0.3 else w + Vector((0, g, 0)) for w, g in zip((p, q), h)]
                    vira(b.d, [w + n * sai for w in (p, q, topo[1], topo[0])], cor, n)

    def cracas(self, b, y0, y1, n, seed=4):
        rng = random.Random(seed)
        for _ in range(n):
            lado, x, y = rng.choice((1, -1)), rng.uniform(-36, 38), rng.uniform(y0, y1)
            if not self.cheio(x, y, lado, 0.4): continue
            for _ in range(rng.randint(3, 6)):
                u, v, r = x + rng.uniform(-0.3, 0.3), y + rng.uniform(-0.12, 0.12), rng.uniform(0.03, 0.07)
                p, q = [Vector((u + g, v, lado * self.h.planta(u + g, v))) for g in (0, 0.1)]
                d = (q - p).normalized()
                n_ = Vector((-d.z, 0, d.x)) * lado
                if n_.z * lado < 0: n_ = -n_
                b.d.tube(p - n_ * 0.02, p + n_ * r * 0.9, r, r * 0.5, 5, rng.choice(('Marble', 'StoneDust', 'PlasterCream')), (False, True), False)

    def nome(self, b, texto, x, y, lado, h=0.8, cor='Airliner', sub=None):
        w = medida_texto(texto, h)
        u = -w / 2
        for letra in texto:
            g = medida_texto(letra, h) if letra != ' ' else h * 0.45
            meio = x - (u + g / 2) * lado
            u += g + h * 0.09
            if letra == ' ': continue
            pinta_letra(b, letra, h, cor, lambda u, v: (Vector((meio - u * lado, y + v, lado * 14.0)), Vector((0, 0, -lado))))
        return w


def pinta_letra(b, letra, h, cor, raio, sai=0.035, parte=0.16):
    if not hasattr(b, 'arvore_casco'):
        b.k.bm.normal_update()
        b.arvore_casco = BVHTree.FromBMesh(b.k.bm)
    verts, faces, w, _ = letras(letra, 0.012)
    s = h / 0.70

    def pousa(u, v):
        origem, rumo = raio(u, v)
        p, n, _, _ = b.arvore_casco.ray_cast(origem, rumo, 40)
        if p is None: return None
        return p + (n if n.dot(rumo) < 0 else -n) * sai
    for f in faces:
        pol = [Vector(((verts[i][0] - w / 2) * s, (verts[i][1] - 0.35) * s, 0)) for i in f]
        fila = [tuple(pol[i] for i in t) for t in tessellate_polygon([pol])]
        while fila:
            t = fila.pop()
            i = max(range(3), key=lambda j: (t[j] - t[(j + 1) % 3]).length)
            a, c, e = t[i], t[(i + 1) % 3], t[(i + 2) % 3]
            if (a - c).length > parte:
                fila += [(a, (a + c) / 2, e), ((a + c) / 2, c, e)]
                continue
            pts = [pousa(q.x, q.y) for q in t]
            if None not in pts and (pts[1] - pts[0]).cross(pts[2] - pts[0]).length > 1e-7: vira(b.d, pts, cor, -raio(a.x, a.y)[1])


def vigia_solta(b, p, n, r=0.27, cor='SteelGrayLight', aceso=False, noite=None):
    p, n = Vector(p), Vector(n).normalized()
    u = Vector((0, 1, 0)).cross(n).normalized()
    v = n.cross(u)
    roda_ = lambda raio, s: [p + n * s + (u * math.cos(math.tau * i / 12) + v * math.sin(math.tau * i / 12)) * raio for i in range(12)]
    a, c, d, e = roda_(r + 0.1, -0.03), roda_(r + 0.08, 0.05), roda_(r, 0.05), roda_(r - 0.02, 0.0)
    for x, y, fora in ((a, c, 1), (c, d, 0), (d, e, -1)):
        for i in range(12):
            j = (i + 1) % 12
            m = (x[i] + x[j]) / 2 - p
            vira(b.d, (x[i], x[j], y[j], y[i]), cor, m * fora + n * (1 if fora == 0 else 0.3))
    vira(b.k, e, 'DeepBlack', n)
    if aceso and hasattr_noite(noite): vira(noite.gn, [q + n * 0.03 for q in roda_(r + 0.03, 0.0)], 'TorchGlow', n)


def hasattr_noite(b): return b is not None and 'gn' in Bloco.nomes


def placa_solta(b, p, larg, alto, dobra, gira, lado, cor='AquaDeep', n=5, em_pe=True):
    p, k = Vector(p), b.k
    linhas = []
    y, z, a = 0.0, 0.02, 0.0
    for i in range(n + 1):
        linhas.append((y, z))
        a += math.radians(dobra) / n
        y -= alto / n * math.cos(a)
        z += alto / n * math.sin(a)
    with b.frame(p.x, p.y, p.z, 0 if lado > 0 else 180, 0, gira):
        normais = [Vector((0, a[1] - c[1], a[0] - c[0])).normalized() for a, c in zip(linhas, linhas[1:])]
        nos = [(normais[max(i - 1, 0)] + normais[min(i, n - 1)]).normalized() * 0.03 for i in range(n + 1)]
        ponto = lambda i, u, s: Vector((u * larg / 2, linhas[i][0], linhas[i][1])) + nos[i] * s
        for i in range(n):
            for s, c in ((1, cor), (-1, 'Rust')): vira(k, [ponto(i, -1, s), ponto(i, 1, s), ponto(i + 1, 1, s), ponto(i + 1, -1, s)], c, normais[i] * s)
            for u in (-1, 1): vira(k, [ponto(i, u, 1), ponto(i, u, -1), ponto(i + 1, u, -1), ponto(i + 1, u, 1)], 'Rust', (u, 0, 0))
        for i, s in ((0, 1), (n, -1)): vira(k, [ponto(i, -1, 1), ponto(i, 1, 1), ponto(i, 1, -1), ponto(i, -1, -1)], 'Rust', (Vector((0, linhas[0][0], linhas[0][1])) - Vector((0, linhas[1][0], linhas[1][1]))) if s > 0 else Vector((0, linhas[n][0], linhas[n][1])) - Vector((0, linhas[n - 1][0], linhas[n - 1][1])))
        for u in (-larg / 2 + 0.08, 0, larg / 2 - 0.08): b.d.tijolo(u - 0.03, -0.1, 0.03, u + 0.03, -0.04, 0.065, 'SteelGrayLight', 'b')


def placa_rasgada(k, pts, n, grosso, cor, dentro='SteelGrayDark'):
    n = Vector(n).normalized()
    pts = [Vector(p) for p in pts]
    vira(k, pts, cor, n)
    vira(k, [p - n * grosso for p in pts], dentro, -n)
    meio = sum(pts, Vector()) / len(pts)
    for a, c in zip(pts, pts[1:] + pts[:1]): vira(k, (a, c, c - n * grosso, a - n * grosso), 'Rust', (a + c) / 2 - meio)


def cabo(b, a, c, folga=0.6, r=0.035, cor='MetalDark', n=8, camada='d'):
    a, c = Vector(a), Vector(c)
    pts = [a.lerp(c, i / n) - Vector((0, folga * 4 * (i / n) * (1 - i / n), 0)) for i in range(n + 1)]
    getattr(b, camada).path(pts, r, 5, cor, (True, True), True)
