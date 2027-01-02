from LUGAR_ilha_naval_kit import *
from OFICINA_rocha import onda, suave
from OFICINA_natureza import manchado
from OFICINA_acervo_tundra_estacao import membro, curvaDe

brutos, raspados = ('Ice', 'GlacierIce', 'IceDark'), ('GlacierIce', 'Frost', 'SnowMid')
fundos = ((0.12, 'GlacierIce'), (0.4, 'Frost'), (0.85, 'Ice'), (1.4, 'IceDark'), (2.05, 'BossReserved05'), (9.0, 'DeepBlue'))
centroLimpo, raiosLimpos, fundoLimpo = (31.3, 3.55), (3.15, 2.75), 2.75
corte = (28.15, 30.45, 0.36, 1.98, 1.24)
planoGelo = -20.4
corpoDoBicho = ((26.9, 1.7, -23.7, 0.95), (28.3, 2.75, -23.05, 1.08), (29.9, 3.6, -22.25, 1.18), (31.4, 4.05, -21.96, 1.22), (33.0, 4.75, -22.1, 1.12), (34.5, 6.0, -22.65, 0.96), (35.7, 7.3, -23.1, 0.8))


def faceDe(k): return lambda pts, cor, fora: vira(k, pts, cor, fora)


def perto(z): return min(1.0, max(0.0, 1 - (planoGelo - 0.05 - z) / 1.9))


class Parede:
    def __init__(self, y0):
        self.y0 = y0
        linha = curvaDe([Vector(q[:3]) for q in corpoDoBicho], 4)
        self.eixo = [Vector((q.x, q.y, 0)) for q in linha]

    def quanto(self, x, h):
        u, v = (x - centroLimpo[0]) / raiosLimpos[0], (h - centroLimpo[1]) / raiosLimpos[1]
        return math.hypot(u, v) + 0.16 * onda((x, h, 0), 0.55, 4.0) + 0.07 * onda((x, h, 0), 1.5, 9.0)

    def doCorte(self, x, h):
        x0, x1, h0, h1, _ = corte
        return math.hypot(max(x0 - x, 0, x - x1), max(h0 - h, 0, h - h1))

    def fundo(self, x, h): return fundoLimpo * suave((1 - self.quanto(x, h)) / 0.66) * suave(self.doCorte(x, h) / 0.55)

    def z(self, x, h):
        q = self.quanto(x, h)
        bruto = 1 - suave((1.3 - q) / 0.42)
        p = (x, h, 0)
        sobra = (0.24 + 0.3 * onda(p, 0.45, 2.0) + 0.2 * onda(p, 1.1, 7.0) + 0.1 * onda(p, 2.4, 3.0)) * bruto + 0.03 * onda(p, 1.3, 5.0)
        beira = suave(min(x - 27.4, 35.4 - x, 7.5 - h) / 0.9)
        sobra += 0.35 * (1 - beira)
        return planoGelo + sobra * suave(self.doCorte(x, h) / 0.3) - self.fundo(x, h)

    def cor(self, x, h, n):
        q, d = self.quanto(x, h), self.fundo(x, h)
        if q > 1.24: return brutos[2] if onda((x, h, 0), 0.8, 6.0) > 0.32 else brutos[manchado(Vector((x, h, 0)), 5) > 0.1]
        if d < 0.06: return raspados[(round(x * 2.3 + h * 1.1) + n) % 3]
        i = next(i for i, (f, _) in enumerate(fundos) if d < f)
        longe = min((Vector((x, h, 0)) - e).length for e in self.eixo)
        if longe < 1.75 and d > 0.25: i = min(i + 1, len(fundos) - 1)
        return fundos[i][1]


def eixoDe(a, c, passo, cortes):
    marcos = sorted({a, c, *cortes})
    saida = [a]
    for p, q in zip(marcos, marcos[1:]):
        n = max(1, round((q - p) / passo))
        saida += [p + (q - p) * i / n for i in range(1, n + 1)]
    return saida


def paredeDeGelo(b, parede):
    x0, x1, h0, h1, f = corte
    X, H = eixoDe(27.2, 35.6, 0.27, (x0, x1)), eixoDe(-0.1, 7.5, 0.27, (h0, h1))
    rng = random.Random(6)
    y = parede.y0
    v = {}
    for i, x in enumerate(X):
        for j, h in enumerate(H):
            solto = 0 < i < len(X) - 1 and 0 < j < len(H) - 1 and parede.doCorte(x, h) > 0.3
            a, c = (x + rng.uniform(-0.07, 0.07), h + rng.uniform(-0.07, 0.07)) if solto else (x, h)
            v[i, j] = Vector((a, y + c, parede.z(a, c)))
    for i in range(len(X) - 1):
        for j in range(len(H) - 1):
            if x0 - 0.01 < (X[i] + X[i + 1]) / 2 < x1 + 0.01 and h0 - 0.01 < (H[j] + H[j + 1]) / 2 < h1 + 0.01: continue
            q = [v[i, j], v[i + 1, j], v[i + 1, j + 1], v[i, j + 1]]
            for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))):
                m = sum((q[a] for a in t), Vector()) / 3
                vira(b.k, [q[a] for a in t], parede.cor(m.x, m.y - y, i + j), (0, 0, 1))
    for a, c, z0, z1, h in ((27.3, x0 - 0.05, -20.55, -21.72, 1.4), (x1 + 0.05, 35.5, -20.55, -21.72, 1.4), (27.3, 35.5, -21.72, -23.45, 2.3)): vira(b.k, ((a, y - 0.02, z0), (c, y - 0.02, z0), (c, y + h, z1), (a, y + h, z1)), 'IceDark', (0, 1, 1))
    b.solido(27.2, y - 0.2, -23.4, 35.6, y + 7.3, planoGelo + 0.02)


def vidros(b, parede):
    y = parede.y0
    for fundo_, passo, onda_ in ((1.55, 0.6, 0.1), (0.75, 0.5, 0.06), (0.05, 0.42, 0.025)):
        X, H = eixoDe(27.9, 34.8, passo, ()), eixoDe(0.4, 6.8, passo, ())
        p = lambda x, h: Vector((x, y + h, planoGelo - fundo_ + onda_ * onda((x, h, 0), 1.2, fundo_ * 9)))
        for x, xx in zip(X, X[1:]):
            for h, hh in zip(H, H[1:]):
                if max(parede.fundo(u, w) for u in (x, (x + xx) / 2, xx) for w in (h, (h + hh) / 2, hh)) > fundo_: vira(b.v, (p(x, h), p(xx, h), p(xx, hh), p(x, hh)), 'Glass', (0, 0, 1))


def bicho(b, parede):
    y = parede.y0
    poe = faceDe(b.k)
    em = lambda *pts: [Vector((q[0], y + q[1], q[2])) for q in pts]
    linha = curvaDe(em(*corpoDoBicho), 7)
    raios = [q.x for q in curvaDe([Vector((q[3], 0, 0)) for q in corpoDoBicho], 7)]
    membro(poe, linha, raios, 20, perto, 3, aneis=15, placa=0.085, quilha=0.16)
    bracos = (
        (((30.5, 3.0, -21.5), (31.5, 2.5, -21.2), (32.1, 1.75, -21.05), (31.6, 1.2, -21.02), (30.9, 1.1, -21.02), (corte[1] - 0.01, 1.14, -21.02)), (0.46, 0.4, 0.34, 0.3, 0.27, 0.25), 11),
        (((32.4, 4.0, -21.35), (33.5, 3.9, -21.15), (33.75, 3.1, -21.0), (33.2, 2.6, -20.92)), (0.42, 0.36, 0.3, 0.33), 7),
        (((30.0, 4.0, -21.9), (29.3, 5.1, -21.8), (29.9, 6.1, -22.1), (31.2, 6.7, -22.6), (32.0, 7.4, -23.0)), (0.5, 0.42, 0.37, 0.34, 0.3), 12),
        (((29.2, 2.7, -21.9), (28.7, 3.6, -21.5), (29.0, 4.5, -21.4), (29.7, 4.4, -21.35), (29.75, 3.9, -21.3)), (0.4, 0.31, 0.22, 0.14, 0.04), 13))
    for i, (pts, rs, n) in enumerate(bracos): membro(poe, curvaDe(em(*pts), 6), [q.x for q in curvaDe([Vector((r, 0, 0)) for r in rs], 6)], 10, perto, 20 + i, aneis=n, placa=0.14)
    punho = em((33.2, 2.6, -20.92))[0]
    for i, (dx, dy) in enumerate(((-0.95, 0.12), (-0.86, -0.42), (-0.42, -0.82), (0.16, -0.78))):
        a, d = punho + Vector((dx, dy, 0)) * 0.05, Vector((dx, dy, 0))
        nos = [a, punho + d * 0.5 + Vector((0, 0, 0.13)), punho + d * 0.8 + Vector((0, 0, 0.22)), punho + d * 1.0 + Vector((0, -0.04, 0.34))]
        membro(poe, curvaDe(nos, 4), [0.15, 0.145, 0.14, 0.13, 0.125, 0.12, 0.12, 0.115, 0.1, 0.085, 0.06, 0.035, 0.012], 8, lambda z: 1.0, 40 + i, aneis=3, placa=0.1)
    olho = em((31.95, 4.62, -20.76))[0]
    pisca(poe, olho)


def pisca(poe, c, w=0.5, h=0.3, f=0.16):
    n, m = 14, 5
    p = lambda a, e: c + Vector((math.cos(a) * math.sin(e) * w, math.sin(a) * math.sin(e) * h + 0.1 * math.cos(a) * math.sin(e) * w, math.cos(e) * f - 0.05))
    tons = ('DeepSkinDark', 'HostSkinDark', 'DeepSkinDark', 'DeepBlue', 'DeepBlack')
    for i in range(n):
        a, d = math.tau * i / n, math.tau * (i + 1) / n
        for j in range(m):
            e, g = math.pi / 2 * j / m, math.pi / 2 * (j + 1) / m
            poe([p(a, e), p(d, e), p(d, g), p(a, g)], tons[j], Vector((math.cos((a + d) / 2) * math.sin(e), math.sin((a + d) / 2) * math.sin(e), 0.5)))
    for desce, larg, cor, sai in ((0.0, 0.035, 'DeepBlack', 0.012), (0.075, 0.018, 'DeepBlue', 0.01), (-0.07, 0.018, 'DeepBlue', 0.01)):
        fio_ = []
        for i in range(11):
            u = -1 + 2 * i / 10
            x, y = u * w * 0.86, -0.1 * (1 - u * u) + desce + 0.1 * u * w
            z = f * math.sqrt(max(0.03, 1 - (x / w) ** 2 - ((y - 0.1 * u * w) / h) ** 2)) - 0.05 + sai
            fio_.append((c + Vector((x, y, z)), larg * (1.05 - abs(u))))
        for (a, r), (d, s) in zip(fio_, fio_[1:]): poe([a - Vector((0, r, 0)), d - Vector((0, s, 0)), d + Vector((0, s, 0)), a + Vector((0, r, 0))], cor, (0, 0, 1))


def rabisco(b, a, rumo, comp, larg, rng, z, cor, parede, ramos=2):
    p, r, pts = Vector(a), rumo, [Vector(a)]
    n = max(3, round(comp / 0.24))
    for i in range(n):
        r += rng.uniform(-0.55, 0.55)
        p = p + Vector((math.cos(r), math.sin(r), 0)) * comp / n
        pts.append(p)
        if ramos and i and rng.random() < 0.5:
            rabisco(b, p, r + rng.choice((-0.9, 0.9)), comp * 0.4, larg * 0.6, rng, z, cor, parede, 0)
            ramos -= 1
    em = lambda q: Vector((q.x, parede.y0 + q.y, max(z, parede.z(q.x, q.y)) + 0.012))
    for i, (q, w) in enumerate(zip(pts, pts[1:])):
        d = (w - q).normalized()
        o = Vector((-d.y, d.x, 0))
        s, t = larg * (1 - i / n), larg * (1 - (i + 1) / n) + 0.002
        vira(b.k, (em(q - o * s), em(w - o * t), em(w + o * t), em(q + o * s)), cor, (0, 0, 1))


def marcasNoGelo(b, parede):
    rng = random.Random(12)
    for x, h, rumo, comp in ((30.4, 4.5, 1.9, 1.7), (31.9, 5.4, 1.2, 1.5), (33.2, 5.2, 0.4, 1.6), (33.9, 3.4, -0.3, 1.1), (32.9, 2.0, -1.0, 1.1), (31.2, 2.7, -1.7, 1.5), (29.6, 3.0, 3.5, 1.6), (29.4, 4.6, 2.7, 1.5), (31.0, 3.3, -2.5, 1.0)): rabisco(b, (x, h, 0), rumo, comp, 0.021, rng, planoGelo - 0.05, 'White' if comp > 1.3 else 'Frost', parede)
    for fundo_, quantas in ((0.05, 26), (0.75, 24), (1.55, 14)):
        for _ in range(quantas):
            x, h = rng.uniform(28.8, 34.0), rng.uniform(1.2, 6.2)
            if parede.fundo(x, h) < fundo_ + 0.1: continue
            for i in range(rng.choice((1, 2, 3))):
                r = rng.uniform(0.02, 0.06) * (1 - 0.25 * i)
                b.k.blob((x + 0.03 * i, parede.y0 + h + 0.13 * i, planoGelo - fundo_), (r, r * 1.25, r * 0.7), 'Frost' if fundo_ < 1 else 'Ice', 0, 0, i)
    linha, raios = curvaDe([Vector((q[0], parede.y0 + q[1], q[2])) for q in corpoDoBicho], 7), [q.x for q in curvaDe([Vector((q[3], 0, 0)) for q in corpoDoBicho], 7)]
    for i, g, r in ((15, 0.5, 0.05), (18, -0.25, 0.045), (20, 0.7, 0.04), (24, 0.1, 0.04), (29, 0.4, 0.035), (11, 0.3, 0.03)): b.g.blob(linha[i] + Vector((0, math.sin(g), math.cos(g))) * raios[i] * 1.02, r, 'DeepGlow', 1, 0, 1)


def corteDaSerra(b, parede):
    x0, x1, h0, h1, f = corte
    y, z0, z1, ch = parede.y0, planoGelo, planoGelo - f, 0.24
    planta = [(x0, z0), (x0, z1 + ch), (x0 + ch, z1), (x1 - ch, z1), (x1, z1 + ch), (x1, z0)]
    meio = Vector(((x0 + x1) / 2, 0, (z0 + z1) / 2))
    n = 15
    for (a, c), (d, e) in zip(planta, planta[1:]):
        fora = meio - Vector(((a + d) / 2, 0, (c + e) / 2))
        for i in range(n):
            v0, v1 = h0 + (h1 - h0) * i / n, h0 + (h1 - h0) * (i + 1) / n
            vira(b.k, ((a, y + v0, c), (d, y + v0, e), (d, y + v1, e), (a, y + v1, c)), ('GlacierIce', 'Ice', 'Frost', 'Ice')[i % 4], fora)
    for h, lado, cores in ((h0, 1, 'SnowMid'), (h1, -1, 'Ice')): vira(b.k, [(a, y + h, c) for a, c in planta], cores, (0, lado, 0))
    c = Vector((x1 - 0.006, y + 1.14, -21.02))
    for r, cor, sai in ((0.255, 'DeepBlack', 0.0), (0.22, 'DeepMaw', 0.006), (0.15, 'AlienFleshDark', 0.012), (0.075, 'Bone', 0.018)): vira(b.k, [c + Vector((-sai, math.sin(math.tau * i / 14) * r, math.cos(math.tau * i / 14) * r)) for i in range(14)], cor, (-1, 0, 0))
    for i, (x, w, r) in enumerate(((28.5, 0.26, 0.13), (29.1, 0.18, 0.1), (29.9, 0.32, 0.15), (30.2, 0.2, 0.09))): b.k.blob((x, y + h0 + r * 0.5, z0 - 0.2 - w), (w, r, w * 0.7), ('SnowMid', 'GlacierIce')[i % 2], 1, 0.2, i)


def escorrido(b, parede):
    rng = random.Random(21)
    y = parede.y0
    for i, x in enumerate((30.85, 31.4, 31.85, 32.5, 33.1, 33.7)):
        h, pts, raios = 1.35 + 0.35 * rng.random(), [], []
        n = 7
        for j in range(n + 1):
            v = h * (1 - j / n)
            u = x + 0.1 * math.sin(j * 1.1 + i)
            pts.append(Vector((u, y + v + 0.02, parede.z(u, max(v, 0.02)) + 0.015 + 0.05 * (j / n))))
            raios.append(0.05 + 0.05 * math.sin(j * 1.9 + i) ** 2 + 0.11 * (j / n) ** 2)
        b.k.path(pts, raios, 7, ('GlacierIce', 'Frost', 'Ice')[i % 3], (True, True), True)
        for cor, raio, alto in (('Ice', 0.62, 0.064), ('GlacierIce', 0.4, 0.072)):
            jeito = [rng.uniform(0.75, 1.2) for _ in range(12)]
            vira(b.k, [(pts[-1].x + math.cos(math.tau * q / 12) * raio * jeito[q], y + alto, pts[-1].z + 0.12 + math.sin(math.tau * q / 12) * raio * 0.8 * jeito[q]) for q in range(12)], cor, (0, 1, 0))


def racha(b, parede):
    rng = random.Random(33)
    y = parede.y0
    def rasga(p, r, comp, larg, ramos):
        n = max(3, round(comp / 0.3))
        pts = [Vector((p[0], y, p[1]))]
        for i in range(n):
            r += rng.uniform(-0.5, 0.5) if i % 2 else rng.uniform(-0.2, 0.2)
            pts.append(pts[-1] + Vector((math.sin(r), 0, math.cos(r))) * comp / n)
            if ramos and i in (2, 5, 8): rasga((pts[-1].x, pts[-1].z), r + (0.9 if i % 2 else -0.9), comp * 0.34, larg * 0.55, 0)
        for i, (a, c) in enumerate(zip(pts, pts[1:])):
            d = (c - a).normalized()
            o = Vector((d.z, 0, -d.x))
            s, t = larg * (1 - i / n) + 0.006, larg * (1 - (i + 1) / n) + 0.006
            alto = Vector((0, 0.066, 0))
            vira(b.k, (a - o * s + alto, c - o * t + alto, c + o * t + alto, a + o * s + alto), 'DeepBlue', (0, 1, 0))
            for lado in (-1, 1):
                u, w = a + o * lado * s, c + o * lado * t
                sobe, fora = Vector((0, rng.uniform(0.09, 0.09 + larg), 0)), o * lado * rng.uniform(0.12, 0.26)
                m = (u + w) / 2 + sobe
                vira(b.d, (u, w, m), 'IceDark', -o * lado + Vector((0, 0.3, 0)))
                vira(b.d, (u, m, u + fora), 'GlacierIce', o * lado * 0.3 + Vector((0, 1, 0)) - d)
                vira(b.d, (w, w + fora, m), 'Frost', o * lado * 0.3 + Vector((0, 1, 0)) + d)
                vira(b.d, (u + fora, m, w + fora), 'SnowMid', o * lado + Vector((0, 1, 0)))
    rasga((30.75, planoGelo + 0.05), -0.12, 4.6, 0.085, 3)


def trabalho(b, parede):
    y = parede.y0
    for i, (x, h) in enumerate(((29.6, 5.9), (30.9, 2.45), (32.3, 5.95), (33.9, 4.9), (28.5, 4.4))):
        z = parede.z(x, h)
        b.d.tube((x, y + h, z - 0.08), (x, y + h, z + 0.1), 0.016, None, 6, 'Hazard')
        with b.frame(x, y + h - 0.13, z + 0.085):
            b.d.tijolo(-0.11, -0.12, -0.006, 0.11, 0.12, 0.006, 'Paper')
            escrita(b, str(i + 1), 0, 0, 0.0125, 0, 0.14, 'NadirRed', 'd')
    x, z = 30.72, parede.z(30.72, 0.3) + 0.12
    for i in range(12): b.d.tijolo(x - 0.045, y + 0.02 + i * 0.2, z - 0.012, x + 0.045, y + 0.02 + (i + 1) * 0.2, z + 0.012, 'HullRed' if i % 2 else 'EyeWhite')
    b.d.tube((x, y + 2.36, z), (x, y + 2.36, parede.z(x, 2.36) - 0.05), 0.014, None, 5, 'SteelGrayDark')
    for pts in (((28.5, -17.3), (28.9, -16.2), (30.1, -15.0), (31.4, -13.9), (32.3, -13.4)), ((31.8, -17.5), (31.3, -16.7), (31.1, -15.2), (31.7, -14.0), (32.3, -13.2)), ((32.1, -16.0), (32.7, -15.1), (32.5, -14.2), (32.5, -13.5))): b.d.path(curvaDe([Vector((u, y + 0.075, w)) for u, w in pts], 5), 0.024, 5, 'Black', (True, True), True)


def coisa(y0):
    parede = Parede(y0)
    b = bloco('sonda_camara_gelo')
    paredeDeGelo(b, parede)
    bicho(b, parede)
    marcasNoGelo(b, parede)
    corteDaSerra(b, parede)
    escorrido(b, parede)
    racha(b, parede)
    trabalho(b, parede)
    vidros(b, parede)
    luz(b, 30.0, y0 + 2.2, -21.0, 'LumeCyan', 5, 1.1)
    luz(b, 32.6, y0 + 5.0, -21.0, 'LumeBlue', 5, 1.2)


def broca(c, s, nome):
    b = bloco(nome)
    x0, x1, z0, z1 = s.caixa
    y0, alto, passo, volta = s.y, s.h, 0.11, 0.44
    for eixo, a, d, fixo, g in ((1, x0, x1, z1, -1), (1, x0, x1, z0, 1), (0, z0, z1, x1, -1), (0, z0, z1, x0, 1)):
        nu, nh = max(2, round((d - a) / 0.55)), round(alto / passo)
        por = lambda u, h, w: (u, y0 + h, fixo + g * w) if eixo else (fixo + g * w, y0 + h, u)
        U, H = [a + (d - a) * i / nu for i in range(nu + 1)], [alto * j / nh for j in range(nh + 1)]
        livre = [[all(c.em(*por(u, (H[j] + H[j + 1]) / 2, -0.06)) > 0 and c.em(*por(u, (H[j] + H[j + 1]) / 2, 0.08)) <= 0 for u in (U[i] + 0.02, (U[i] + U[i + 1]) / 2, U[i + 1] - 0.02)) for j in range(nh)] for i in range(nu)]
        def sai(i, j):
            if any(not (0 <= p < nu) or not (0 <= q < nh) or not livre[p][q] for p in (i - 1, i) for q in (j - 1, j)): return 0.006
            return 0.02 + 0.075 * abs(math.sin(math.pi * (H[j] + 0.16 * (U[i] - a)) / volta)) + 0.02 * onda(por(U[i], H[j], 0), 1.3, 3.0)
        for i in range(nu):
            for j in range(nh):
                if not livre[i][j]: continue
                q = [por(U[p], H[w], sai(p, w)) for p, w in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))]
                crista = abs(math.sin(math.pi * (H[j] + passo / 2 + 0.16 * (U[i] - a)) / volta))
                vira(b.k, q, 'GlacierIce' if crista > 0.5 else 'Ice', (0, 0, g) if eixo else (g, 0, 0))


def apoios(b, y, alto, x0, x1, zs, cor='SteelGrayDark'):
    for z in zs:
        b.k.viga((x0 - 0.15, alto, z), (x1 + 0.15, alto, z), 0.18, 0.24, cor, 0)
        for x, s in ((x0, 1), (x1, -1)):
            b.k.tijolo(min(x, x + s * 0.06), alto - 0.3, z - 0.24, max(x, x + s * 0.06), alto + 0.14, z + 0.24, 'LeadGray')
            for h in (-0.22, 0.06):
                for w in (-0.17, 0.17): b.d.tube((x + s * 0.05, alto + h, z + w), (x + s * 0.1, alto + h, z + w), 0.028, None, 6, 'SteelGrayLight')


def apoiaPoco(meioY, fundoY):
    b = bloco('sonda_poco_apoio')
    apoios(b, meioY, meioY + 13 * 4.6 / 25 - 0.47, 21.2, 26.8, (-13.85, -15.0))
    for x in (28.9, 31.0, 33.0):
        b.k.viga((x, meioY - 0.45, -9.6), (x, meioY - 2.05, -7.15), 0.16, 0.16, 'SteelGrayDark', 0)
        b.k.viga((x, meioY - 0.46, -9.75), (x, meioY - 0.46, -7.1), 0.16, 0.14, 'SteelGrayDark', 0)
        b.k.tijolo(x - 0.22, meioY - 2.35, -7.26, x + 0.22, meioY - 1.75, -7.16, 'LeadGray')
    rng = random.Random(3)
    for i in range(15): b.k.blob((27.9 + i * 0.5, meioY - 0.3 + rng.uniform(-0.1, 0.05), -9.82), (rng.uniform(0.3, 0.45), rng.uniform(0.18, 0.28), rng.uniform(0.1, 0.18)), brutos[i % 2], 1, 0.16, i) if 27.9 + i * 0.5 < 33.2 else None
    for y in (fundoY,):
        for i, (x, z) in enumerate(((21.5, -15.0), (26.5, -15.0), (21.45, -7.5), (26.55, -7.45), (21.4, -11.4))): b.k.blob((x, y + 0.02, z), (0.5, 0.3 + 0.06 * (i % 3), 0.42), ('SnowMid', 'GlacierIce')[i % 2], 1, 0.16, i)
