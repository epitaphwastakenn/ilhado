import math
import numpy as np

praca, largo, igreja = 6.6, 10.4, 11.16
meiaRua, meiaCalcada, sobeCalcada = 2.6, 3.85, 0.12
vertices, raioCurva = [(-1.0, 58.0), (11.0, 35.0), (-5.0, 13.0)], 8.0


def traca():
    a, v, c = (np.array(q) for q in vertices)
    u, w = (a - v) / np.linalg.norm(a - v), (c - v) / np.linalg.norm(c - v)
    meio = math.acos(float(u @ w)) / 2
    d = raioCurva / math.tan(meio)
    p, q = v + u * d, v + w * d
    centro = v + (u + w) / np.linalg.norm(u + w) * raioCurva / math.sin(meio)
    a0, a1 = (math.atan2(*(t - centro)[::-1]) for t in (p, q))
    while a1 - a0 > math.pi: a1 -= math.tau
    while a1 - a0 < -math.pi: a1 += math.tau
    arco = [centro + raioCurva * np.array((math.cos(a0 + (a1 - a0) * i / 12), math.sin(a0 + (a1 - a0) * i / 12))) for i in range(13)]
    n = 20
    return np.array([a + (p - a) * i / n for i in range(n)] + arco + [q + (c - q) * i / n for i in range(1, n + 1)])


eixo = traca()
passos = np.concatenate(([0.0], np.cumsum(np.linalg.norm(np.diff(eixo, axis=0), axis=1))))
total = float(passos[-1])


def sobe(s):
    t = np.clip((np.asarray(s, float) - 2.5) / (total - 6.0), 0, 1)
    return np.maximum(praca * (t - 0.03 * np.sin(math.tau * t)), 0.07)


def ponto(s, d=0.0):
    s = min(max(s, 0.0), total - 1e-6)
    i = int(np.searchsorted(passos, s, 'right')) - 1
    v = (eixo[i + 1] - eixo[i]) / (passos[i + 1] - passos[i])
    p = eixo[i] + v * (s - passos[i])
    return float(p[0] + v[1] * d), float(p[1] - v[0] * d), math.degrees(math.atan2(v[0], v[1]))


def perto(X, Z):
    X, Z = np.asarray(X, float), np.asarray(Z, float)
    melhor, s = np.full(X.shape, np.inf), np.zeros(X.shape)
    for a, c, s0 in zip(eixo, eixo[1:], passos):
        v = c - a
        L = np.linalg.norm(v)
        t = np.clip(((X - a[0]) * v[0] + (Z - a[1]) * v[1]) / L ** 2, 0, 1)
        d = np.hypot(X - a[0] - v[0] * t, Z - a[1] - v[1] * t)
        m = d < melhor
        melhor, s = np.where(m, d, melhor), np.where(m, s0 + t * L, s)
    return melhor, s


class Lote:
    def __init__(self, nome, x, z, yaw, y, w, d, quintal=3.0): self.nome, self.x, self.z, self.yaw, self.y, self.w, self.d, self.quintal = nome, x, z, yaw, y, w, d, quintal

    def dentro(self, X, Z, folga=0.0, fundo=None):
        a = math.radians(self.yaw)
        u, v = (X - self.x) * math.cos(a) - (Z - self.z) * math.sin(a), (X - self.x) * math.sin(a) + (Z - self.z) * math.cos(a)
        return (np.abs(u) < self.w / 2 + folga) & (v < folga) & (v > -(self.d if fundo is None else fundo) - folga)

    def mundo(self, u, v):
        a = math.radians(self.yaw)
        return self.x + u * math.cos(a) + v * math.sin(a), self.z - u * math.sin(a) + v * math.cos(a)


def na_rua(nome, s0, w, lado, d, quintal=3.0, recuo=0.0, ergue=0.14, onde=0.82):
    x, z, rumo = ponto(s0 + w / 2, lado * (meiaCalcada + recuo))
    return Lote(nome, x, z, rumo - 90 * lado, float(sobe(s0 + w * onde)) + ergue, w, d, quintal)


class Terra:
    def __init__(self): self.covas = []

    def altura(self, X, Z):
        X, Z = np.asarray(X, float), np.asarray(Z, float)
        y = np.zeros(np.broadcast(X, Z).shape)
        for cx, cz, h, f, b in self.covas:
            k = np.clip(1 - np.hypot(np.maximum(0, np.abs(X - cx) - h), np.maximum(0, np.abs(Z - cz) - h)) / b, 0, 1)
            y = np.maximum(y, f * k * k * (3 - 2 * k))
        return y

    def amontoa(self, alvo, limites, passo=4.0, meia=1.6, borda=6.0, raio=60.0):
        n = int(raio // passo)
        eixos = [i * passo for i in range(-n, n + 1)]
        lx, lz, ly = limites
        feitas = []
        for cx in eixos:
            for cz in eixos:
                f = float(alvo(np.array([cx]), np.array([cz]))[0])
                if f < 0.25: continue
                melhor = None
                for b, h in ((borda, meia), (borda * 0.6, meia), (borda * 0.4, meia * 0.6), (borda * 0.25, meia * 0.5)):
                    k = np.clip(1 - np.hypot(np.maximum(0, np.abs(lx - cx) - h), np.maximum(0, np.abs(lz - cz) - h)) / b, 0, 1)
                    k = k * k * (3 - 2 * k)
                    m = k > 0.01
                    g = min(f, float(np.min(ly[m] / k[m])) if m.any() else f)
                    if melhor is None or g > melhor[0] + 0.35: melhor = (g, b, h)
                if melhor[0] > 0.2: feitas.append((cx, cz, melhor[2], melhor[0], melhor[1]))
        self.covas = feitas
        X, Z = np.meshgrid(np.arange(-raio, raio + 1, 1.0), np.arange(-raio, raio + 1, 1.0), indexing='ij')
        tudo = []
        for cx, cz, h, f, b in feitas:
            k = np.clip(1 - np.hypot(np.maximum(0, np.abs(X - cx) - h), np.maximum(0, np.abs(Z - cz) - h)) / b, 0, 1)
            tudo.append(f * k * k * (3 - 2 * k))
        tudo = np.array(tudo)
        vale = tudo.max(axis=0)
        usados = np.unique(np.argmax(tudo, axis=0)[vale > 0.05])
        self.covas = [feitas[i] for i in usados]
        return self.covas


centro = ponto(25.6, raioCurva)[:2]
lotes = {q.nome: q for q in (
    na_rua('rendeira', 1.2, 6.5, 1, 8.8, 3.2), na_rua('venda', 7.8, 6.1, 1, 9.2, 3.0), na_rua('farmacia', 14.0, 5.9, 1, 9.0, 0.0),
    na_rua('padaria', 8.6, 8.2, -1, 8.6, 0.0), na_rua('coronel', 17.1, 17.0, -1, 16.0, 0.0, 0.1),
    na_rua('benzedeira', 32.4, 6.6, -1, 8.6, 3.4), na_rua('banda', 39.2, 6.4, -1, 9.0, 2.4), na_rua('acoteia', 45.8, 6.4, -1, 7.6, 0.0),
    na_rua('atelie', 41.6, 10.0, 1, 10.0, 3.0, onde=0.5))}
lotes['botequim'] = Lote('botequim', -12.6, 11.2, 90, praca + 0.14, 8.6, 8.0, 0.0)
lotes['coronel'].y = float(sobe(25.6)) + 0.3
quadraPraca = (-12.7, 0.6, 7.9, 17.6)
mxIgreja = -6.0
patios = (('farmacia', -2.95, -0.6, -11.4, -8.94), ('padaria', -5.9, -4.04, -6.4, -4.2), ('coronel', 8.44, 10.6, -14.4, -12.0), ('acoteia', -3.1, 3.1, -9.0, -7.54))
desce = 0.16
patioIgreja = (-19.0, 7.0, -40.0, 1.2)
escadaria = (-10.0, -2.0, 1.2, 8.0)
yPatio = float(sobe(25.6)) + 0.16
ladoA, rumoA = (-0.886, -0.463), (0.463, -0.886)
da_praca = lambda a, b: (centro[0] + ladoA[0] * a + rumoA[0] * b, centro[1] + ladoA[1] * a + rumoA[1] * b)
becos = {
    'oeste': dict(w=2.4, pts=[(da_praca(2.6, 1.7)[0], yPatio, da_praca(2.6, 1.7)[1]), (da_praca(10.5, 2.2)[0], 2.35, da_praca(10.5, 2.2)[1]), (-19.0, 1.2, 32.6), (-30.0, 0.0, 37.0)]),
    'leste': dict(w=1.7, pts=[(*(lambda q: (q[0], float(sobe(31.2)), q[1]))(ponto(31.2, -3.0)),), (11.9, float(sobe(30.6)) - 0.1, 25.5), (15.5, 3.75, 24.0), (20.5, 3.2, 22.0), (30.0, 1.7, 21.0), (42.0, 0.0, 24.0)]),
    'largo': dict(w=2.6, pts=[(7.0, largo, -6.0), (9.4, largo, -6.0), (17.6, 7.3, -6.0), (23.0, 6.5, -4.0), (30.0, 3.4, 1.0), (43.0, 0.0, 4.0)]),
    'padaria': dict(w=1.7, pts=[(*(lambda q: (q[0], lotes['padaria'].y - 0.16, q[1]))(lotes['padaria'].mundo(-5.0, -4.6)),), (*(lambda q: (q[0], float(sobe(17.6)) + sobeCalcada, q[1]))(ponto(17.6, -3.9)),)]),
    'cripta': dict(w=2.2, pts=[(-19.0, 7.26, -35.8), (-21.5, 7.26, -35.8), (-28.0, 5.2, -33.0), (-37.0, 2.4, -27.0), (-46.0, 0.0, -20.0)])}


def no_beco(X, Z, q, folga=0.0):
    y = np.full(X.shape, np.nan)
    for (x0, y0, z0), (x1, y1, z1) in zip(q['pts'], q['pts'][1:]):
        L = math.hypot(x1 - x0, z1 - z0)
        ux, uz = (x1 - x0) / L, (z1 - z0) / L
        s, d = (X - x0) * ux + (Z - z0) * uz, (X - x0) * uz - (Z - z0) * ux
        m = (np.abs(d) < q['w'] / 2 + folga) & (s > -q['w'] * 0.4 - folga) & (s < L + q['w'] * 0.4 + folga)
        v = y0 + (y1 - y0) * np.clip(s / L, 0, 1)
        y = np.where(m & (np.isnan(y) | (v < y)), v, y)
    return y


def local(q, X, Z):
    a = math.radians(q.yaw)
    return (X - q.x) * math.cos(a) - (Z - q.z) * math.sin(a), (X - q.x) * math.sin(a) + (Z - q.z) * math.cos(a)


def frente(q, X, Z, ate):
    u, v = local(q, X, Z)
    return (np.abs(u) < q.w / 2) & (v > -0.02) & (v < ate)


def superficie(X, Z, folga=0.0, dentro=True):
    X, Z = np.asarray(X, float), np.asarray(Z, float)
    y = np.full(np.broadcast(X, Z).shape, np.nan)
    for q in becos.values():
        v = no_beco(X, Z, q, folga)
        y = np.where(np.isnan(v), y, v)
    d, s = perto(X, Z)
    v = sobe(s) + np.where(d > meiaRua, sobeCalcada, 0.0)
    y = np.where(d < meiaCalcada + folga, v, y)
    x0, x1, z0, z1 = quadraPraca
    y = np.where((X > x0 - folga) & (X < x1 + folga) & (Z > z0 - folga) & (Z < z1 + folga), praca, y)
    q = lotes['coronel']
    y = np.where(frente(q, X, Z, 4.5) & (d >= meiaCalcada) & (d < 8.0), sobe(s) + sobeCalcada, y)
    r = np.hypot(X - centro[0], Z - centro[1])
    t = np.clip((r - 2.6) / (raioCurva - meiaCalcada - 2.6), 0, 1)
    y = np.where(r < raioCurva - meiaCalcada + 0.01, yPatio + (sobe(s) + sobeCalcada - yPatio) * t * (d < 5.2) + 0.0, y)
    x0, x1, z0, z1 = escadaria
    m = (X > x0) & (X < x1) & (Z >= z0) & (Z < z1)
    y = np.where(m, praca + (largo - praca) * np.clip((z1 - Z) / (z1 - z0), 0, 1), y)
    for nome, u0, u1, v0, v1 in patios:
        q = lotes[nome]
        u, v = local(q, X, Z)
        y = np.where((u > u0 - folga) & (u < u1 + folga) & (v > v0 - folga) & (v < v1 + folga), q.y - desce, y)
    if dentro:
        for q in lotes.values(): y = np.where(q.dentro(X, Z, folga, q.d + q.quintal), q.y, y)
    x0, x1, z0, z1 = patioIgreja
    return np.where((X > x0 - folga) & (X < x1 + folga) & (Z > z0 - folga) & (Z < z1 + folga * 0.3), largo, y)


def cripta_limite(X, Z, y):
    m = (X > -19.8) & (X < 7.8) & (Z > -40.6) & (Z < -32.0)
    return np.where(m, np.minimum(y, 7.26), y)


def prepara(raio=62.0):
    e = np.arange(-raio, raio + 0.01, 0.75)
    X, Z = (q.ravel() for q in np.meshgrid(e, e, indexing='ij'))
    y = cripta_limite(X, Z, superficie(X, Z, 0.5))
    m = ~np.isnan(y)
    px, pz, py = X[m], Z[m], y[m]
    limite = (np.concatenate((px, X[np.hypot(X, Z) > 57.5])), np.concatenate((pz, Z[np.hypot(X, Z) > 57.5])), np.concatenate((py - 0.32, np.full(int((np.hypot(X, Z) > 57.5).sum()), 0.02))))

    def alvo(x, z):
        h = float(np.max(py - 0.3 - 0.6 * np.maximum(0, np.hypot(px - x[0], pz - z[0]) - 1.0)))
        r = math.hypot(float(x[0]), float(z[0]))
        return np.array([max(0.0, min(h, (57.0 - r) * 0.75))])
    terra = Terra()
    terra.amontoa(alvo, limite)
    return terra


if __name__ == '__main__':
    from PIL import Image, ImageDraw
    terra = prepara()
    print('covas', len(terra.covas), 'maior', max(q[3] for q in terra.covas))
    n, k = 1240, 10
    X, Z = np.meshgrid((np.arange(n) - n / 2) / k, (n / 2 - np.arange(n)) / k)
    S, T = superficie(X, Z), terra.altura(X, Z)
    print('terra acima do piso', float(np.nanmax(T - cripta_limite(X, Z, S))))
    img = np.zeros((n, n, 3), np.uint8)
    v = np.where(np.isnan(S), T, S) / 11.2
    img[..., 0], img[..., 1], img[..., 2] = 60 + 190 * v, 110 + 120 * v, 60 + 90 * v
    img[~np.isnan(S)] = (np.stack([90 + 160 * v, 90 + 150 * v, 100 + 150 * v], -1))[~np.isnan(S)]
    vao = np.where(np.isnan(S), 0, S - T)
    img[vao > 1.6] = (200, 60, 60)
    img[(np.floor(T) != np.floor(np.roll(T, 1, 0))) & np.isnan(S)] = (20, 60, 20)
    im = Image.fromarray(img)
    d = ImageDraw.Draw(im)
    px = lambda x, z: (n / 2 + x * k, n / 2 - z * k)
    d.ellipse([*px(-58, 58), *px(58, -58)], outline=(255, 255, 0))
    for q in lotes.values():
        d.polygon([px(*q.mundo(u, w)) for u, w in ((-q.w / 2, 0), (q.w / 2, 0), (q.w / 2, -q.d), (-q.w / 2, -q.d))], outline=(0, 0, 0))
        d.text(px(*q.mundo(0, -q.d / 2)), '%s %.1f' % (q.nome, q.y), fill=(0, 0, 160))
    im.save('v8/J_VILAB/shots/planta_luzia.png')
