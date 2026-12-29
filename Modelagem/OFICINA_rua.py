from OFICINA import *

asfaltoAlto, calcadaAlta, larguraCalcada = 0.04, 0.14, 2.5


class Ruas:
    def __init__(self, o, ruas, limite, extras=(), rebaixos=(), sem=()):
        self.o, self.ruas, self.limite, self.extras, self.rebaixos, self.sem = o, ruas, limite, extras, rebaixos, sem
        w = larguraCalcada
        xs = [v for r in ruas for v in (r[0] - w, r[0], r[1], r[1] + w)] + [v for r in (*extras, *sem) for v in r[:2]] + list(limite[:2])
        zs = [v for r in ruas for v in (r[2] - w, r[2], r[3], r[3] + w)] + [v for r in (*extras, *sem) for v in r[2:4]] + list(limite[2:])
        self.X, self.Z = unicos([v for v in xs if limite[0] <= v <= limite[1]]), unicos([v for v in zs if limite[2] <= v <= limite[3]])
        meio = lambda e, i: (e[i] + e[i + 1]) / 2
        self.rua = np.array([[any(r[0] < meio(self.X, i) < r[1] and r[2] < meio(self.Z, j) < r[3] for r in ruas) for j in range(len(self.Z) - 1)] for i in range(len(self.X) - 1)])
        self.passeio = np.array([[not self.rua[i, j] and not any(r[0] < meio(self.X, i) < r[1] and r[2] < meio(self.Z, j) < r[3] for r in sem) and (any(r[0] < meio(self.X, i) < r[1] and r[2] < meio(self.Z, j) < r[3] for r in extras) or any(r[0] - w < meio(self.X, i) < r[1] + w and r[2] - w < meio(self.Z, j) < r[3] + w for r in ruas)) for j in range(len(self.Z) - 1)] for i in range(len(self.X) - 1)])

    def em(self, x, z):
        i, j = bisect_right(self.X, x) - 1, bisect_right(self.Z, z) - 1
        if not (0 <= i < len(self.X) - 1 and 0 <= j < len(self.Z) - 1): return 0
        return 1 if self.rua[i, j] else 2 if self.passeio[i, j] else 0

    def altura(self, x, z):
        q = self.em(x, z)
        if q == 2 and any(a <= x <= b and c <= z <= d for a, b, c, d in self.rebaixos): return asfaltoAlto + 0.03
        return (0.0, asfaltoAlto, calcadaAlta)[q]

    def desenha(self): self.o.depois.append(self.faz)

    def pedaco(self, x0, x1, z0, z1, passo):
        nx, nz = max(1, round((x1 - x0) / passo)), max(1, round((z1 - z0) / passo))
        for i in range(nx):
            for j in range(nz): yield x0 + (x1 - x0) * i / nx, x0 + (x1 - x0) * (i + 1) / nx, z0 + (z1 - z0) * j / nz, z0 + (z1 - z0) * (j + 1) / nz

    def lugar(self, x, z): return bloco('rua_%d_%d' % (round(x / 36), round(z / 36)))

    def faz(self):
        rng = random.Random(11)
        for i0, i1, j0, j1 in retangulos(self.rua):
            x0, x1, z0, z1 = self.X[i0], self.X[i1], self.Z[j0], self.Z[j1]
            for a, b, c, d in self.pedaco(x0, x1, z0, z1, 12):
                q = self.lugar((a + b) / 2, (c + d) / 2)
                q.k.tijolo(a, -0.6, c, b, asfaltoAlto, d, 'Asphalt', sem='b')
                q.solido(a, -0.6, c, b, asfaltoAlto, d)
        for i in range(len(self.X) - 1):
            for j in range(len(self.Z) - 1):
                if not self.passeio[i, j]: continue
                for x0, x1, z0, z1 in self.fatia(self.X[i], self.X[i + 1], self.Z[j], self.Z[j + 1]):
                    y = self.altura((x0 + x1) / 2, (z0 + z1) / 2)
                    for a, b, c, d in self.pedaco(x0, x1, z0, z1, 2.7):
                        q = self.lugar((a + b) / 2, (c + d) / 2)
                        q.k.quad((a, y, c), (a, y, d), (b, y, d), (b, y, c), 'Concrete' if rng.random() > 0.13 else 'ConcreteDark')
                    self.lugar((x0 + x1) / 2, (z0 + z1) / 2).solido(x0, -0.6, z0, x1, y, z1)
                    self.bordas(x0, x1, z0, z1, y)

    def fatia(self, x0, x1, z0, z1):
        xs = unicos([x0, x1] + [v for r in self.rebaixos if r[2] < z1 and r[3] > z0 for v in r[:2] if x0 < v < x1])
        zs = unicos([z0, z1] + [v for r in self.rebaixos if r[0] < x1 and r[1] > x0 for v in r[2:] if z0 < v < z1])
        return [(a, b, c, d) for a, b in zip(xs, xs[1:]) for c, d in zip(zs, zs[1:])]

    def bordas(self, x0, x1, z0, z1, y):
        e = 0.03
        for lado, (px, pz) in (('o', (x0 - e, (z0 + z1) / 2)), ('l', (x1 + e, (z0 + z1) / 2)), ('s', ((x0 + x1) / 2, z0 - e)), ('n', ((x0 + x1) / 2, z1 + e))):
            vizinho, baixo = self.em(px, pz), self.altura(px, pz)
            if baixo > y - 0.01: continue
            guia = vizinho == 1
            larg, cor = (0.16, 'CastleStoneLight') if guia else (0.1, 'ConcreteDark')
            comp = z1 - z0 if lado in 'ol' else x1 - x0
            n = max(1, round(comp / 1.3))
            for i in range(n):
                a, b = comp * i / n + 0.006, comp * (i + 1) / n - 0.006
                q = (x0 - 0.02, x0 + larg, z0 + a, z0 + b) if lado == 'o' else (x1 - larg, x1 + 0.02, z0 + a, z0 + b) if lado == 'l' else (x0 + a, x0 + b, z0 - 0.02, z0 + larg) if lado == 's' else (x0 + a, x0 + b, z1 - larg, z1 + 0.02)
                k = self.lugar((x0 + x1) / 2, (z0 + z1) / 2)
                k.d.tijolo(q[0], -0.05, q[2], q[1], y + 0.012, q[3], cor, sem='b')

    def faixa(self, x0, z0, x1, z1, larg=0.14, traco=0.0, vao=0.0, cor='White', gasto=0.12, semente=3):
        def faz():
            rng = random.Random(semente)
            L, yaw = math.hypot(x1 - x0, z1 - z0), math.degrees(math.atan2(x1 - x0, z1 - z0))
            v = 0.0
            while v < L - 0.05:
                fim = min(L, v + (traco or 6.0))
                if rng.random() > gasto:
                    x, z = x0 + (x1 - x0) * (v + fim) / 2 / L, z0 + (z1 - z0) * (v + fim) / 2 / L
                    b = self.lugar(x, z)
                    with b.frame(x0, asfaltoAlto + 0.012, z0, yaw): b.d.quad((-larg / 2, 0, v), (-larg / 2, 0, fim), (larg / 2, 0, fim), (larg / 2, 0, v), cor)
                v = fim + vao
        self.o.depois.append(faz)

    def pedestre(self, x, z, larg, rumo='x', comp=3.0):
        n = int(larg / 0.9)
        for i in range(n):
            u = -larg / 2 + (i + 0.5) * larg / n
            if rumo == 'x': self.faixa(x + u, z - comp / 2, x + u, z + comp / 2, 0.46, gasto=0.06, semente=i)
            else: self.faixa(x - comp / 2, z + u, x + comp / 2, z + u, 0.46, gasto=0.06, semente=i)


def massa(o, nome, x, z, yaw, w, d, h, cor='PlasterCream', y=0.0):
    def faz():
        b = bloco('lugar_' + nome)
        with b.frame(x, y, z, yaw):
            b.k.tijolo(-w / 2, 0, -d / 2, w / 2, h, d / 2, cor, sem='b')
            b.k.tijolo(-0.8, 0, d / 2, 0.8, 2.4, d / 2 + 0.1, 'WoodDark', sem='bt')
            b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)
    o.depois.append(faz)
