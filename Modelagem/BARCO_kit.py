import random
import sys
from VEIC_kit import *


caixaCheia = box


def box(c, tam, cor, chanfro=0.02, giro=None, topo=None, afina=None):
    return caixaCheia(c, tam, cor, chanfro if chanfro > 0.006 else 0, giro, topo, afina)


vigaCheia = beam


def beam(a, b, larg, alto, cor, chanfro=0.012, lado=(1, 0, 0)):
    return vigaCheia(a, b, larg, alto, cor, chanfro if chanfro > 0.006 else 0, lado)


def suave(pontos):
    xs, ys = [p[0] for p in pontos], [p[1] for p in pontos]
    n = len(xs)
    d = [(ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]) for i in range(n - 1)]
    m = [d[0]] + [0 if d[i - 1] * d[i] <= 0 else 2 / (1 / d[i - 1] + 1 / d[i]) for i in range(1, n - 1)] + [d[-1]]

    def f(x):
        if x <= xs[0]: return ys[0]
        if x >= xs[-1]: return ys[-1]
        i = next(k for k in range(n - 1) if x <= xs[k + 1])
        h = xs[i + 1] - xs[i]
        u = (x - xs[i]) / h
        return (2 * u ** 3 - 3 * u * u + 1) * ys[i] + (u ** 3 - 2 * u * u + u) * h * m[i] + (3 * u * u - 2 * u ** 3) * ys[i + 1] + (u ** 3 - u * u) * h * m[i + 1]
    return f


def degrau(a, b, x):
    u = max(0.0, min(1.0, (x - a) / (b - a)))
    return u * u * (3 - 2 * u)


def passos(a, b, n):
    return [lerp(a, b, i / n) for i in range(n + 1)]


def chama(f, *a):
    return f(*a) if callable(f) else f


def grade(linhas, cor, rumo, fecha=False):
    n, verts, faces, tons = len(linhas[0]), [v for l in linhas for v in l], [], []
    for i in range(len(linhas) - 1):
        for j in range(n if fecha else n - 1):
            k = (j + 1) % n
            faces.append((i * n + j, i * n + k, (i + 1) * n + k, (i + 1) * n + j))
            tons.append(chama(cor, i, j))
    return vira(verts, faces, tons, rumo)


def vira(verts, faces, tons, rumo):
    soma = 0
    for f in faces:
        p = [P(*verts[i]) for i in f]
        nor = (p[2] - p[0]).cross(p[3] - p[1]) if len(p) > 3 else (p[1] - p[0]).cross(p[2] - p[0])
        meio = sum(p, Vector()) / len(p)
        soma += nor.dot(Vector(chama(rumo, meio)))
    return bruta(verts, faces if soma >= 0 else [f[::-1] for f in faces], tons)


def bruta(verts, faces, tons):
    dados = bpy.data.meshes.new('malha')
    limpas, cores = [], []
    for f, c in zip(faces, tons):
        pts = []
        for i in f:
            if not any((Vector(verts[i]) - Vector(verts[q])).length < 0.0005 for q in pts): pts.append(i)
        if len(pts) > 2: limpas.append(pts), cores.append(c)
    dados.from_pydata([P(*v) for v in verts], [], limpas)
    nomes = list(dict.fromkeys(cores))
    for c in nomes: dados.materials.append(swatch(c))
    for poly, c in zip(dados.polygons, cores): poly.material_index = nomes.index(c)
    obj = bpy.data.objects.new('malha', dados)
    bpy.context.scene.collection.objects.link(obj)
    bm = bmesh.new()
    bm.from_mesh(dados)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
    bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=0.0003)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    bm.to_mesh(dados)
    bm.free()
    return sharp(obj, 32)


def rumoP(x, y, z):
    alvo = P(x, y, z)
    return lambda m: alvo


class Casco:
    def __init__(s, popa, proa, boca, borda, quilha, quina=None, cheio=0.62, lanca=0.8, poapa=0.0, parede=0.06, linha=0.03, ponta=3.0, afina=0.62):
        s.popa, s.proa, s.lanca, s.poapa, s.parede, s.linha, s.ponta, s.cheio, s.afina = popa, proa, lanca, poapa, parede, linha, ponta, cheio, afina
        s.B, s.S, s.K = suave(boca), suave(borda), suave(quilha)
        s.Cx, s.Cy = (suave(quina[0]), suave(quina[1])) if quina else (None, None)
        s.fundo = min(s.K(i / 40) for i in range(41))
        s.t = [0, 0.05, 0.12, 0.2, 0.3, 0.4, 0.5, 0.58, 0.66, 0.73, 0.79, 0.84, 0.885, 0.92, 0.95, 0.975, 0.99, 1]

    def z(s, t, y):
        h = max(0.0, min(1.0, (y - s.fundo) / (s.S(t) - s.fundo)))
        return s.popa + (s.proa - s.lanca - s.popa) * t + s.lanca * t ** s.ponta * h ** 0.85 + s.poapa * (1 - h) * (1 - t) ** 6

    def sec(s, t, v):
        b, k, o = s.B(t), s.K(t), s.S(t)
        if s.Cx:
            cx, cy = b * s.Cx(t), max(s.Cy(t), k + 0.01)
            if v <= 0.5: return cx * v * 2, lerp(k, cy, v * 2)
            u = v * 2 - 1
            return lerp(cx, b, u ** 0.75), lerp(cy, o, u)
        a = v * math.pi / 2
        m = degrau(s.afina, 1, t) * 0.9
        return lerp(b * math.sin(a) ** s.cheio, b * v ** 1.05, m), lerp(k + (o - k) * (1 - math.cos(a)) ** 0.92, k + (o - k) * v, m)

    def ponto(s, t, v, fora=0.0):
        x, y = s.sec(t, v)
        if fora:
            a, b = s.sec(t, max(0, v - 0.01)), s.sec(t, min(1, v + 0.01))
            dx, dy = b[0] - a[0], b[1] - a[1]
            d = math.hypot(dx, dy) or 1
            x, y = max(0.0, x + dy / d * fora), y - dx / d * fora
        return x, y, s.z(t, y)

    def acha(s, z, y):
        a, b = 0.0, 1.0
        for _ in range(22):
            m = (a + b) / 2
            if s.z(m, min(y, s.S(m))) < z: a = m
            else: b = m
        return (a + b) / 2

    def vem(s, t, y, fora=0.0):
        a, b = 0.0, 1.0
        for _ in range(18):
            m = (a + b) / 2
            if s.ponto(t, m, fora)[1] < y: a = m
            else: b = m
        return (a + b) / 2

    def meia(s, z, y, th=None):
        th = s.parede if th is None else th
        t = s.acha(z, y)
        if y <= s.K(t) + 0.001: return 0.0
        return s.ponto(t, s.vem(t, y, -th), -th)[0]

    def topo(s, z):
        t = 0.5
        for _ in range(8): t = s.acha(z, s.S(t))
        return s.S(t)

    def vs(s, t, baixo, cima, faixa):
        if s.Cx: return [0.5 * i / baixo for i in range(baixo + 1)] + [0.5 + 0.5 * i / cima for i in range(1, cima + 1)]
        w = s.vem(t, s.linha)
        f = max(w, s.vem(t, s.linha + faixa)) if faixa else None
        lista = [w * i / baixo for i in range(baixo + 1)]
        if faixa: lista.append(f)
        base = lista[-1]
        return lista + [base + (1 - base) * i / cima for i in range(1, cima + 1)]

    def casca(s, cor, baixo=4, cima=5, faixa=0.06, ripa=0.0):
        linhas, conta = [], None
        for t in s.t:
            vs = s.vs(t, baixo, cima, faixa)
            meio = []
            for i, (a, b) in enumerate(zip(vs, vs[1:])):
                meio.append((s.ponto(t, a, ripa), i))
                if ripa: meio.append((s.ponto(t, b, ripa * 0.15), i))
            meio.append((s.ponto(t, 1, 0), None))
            conta = [i for _, i in meio]
            lado = [p for p, _ in meio]
            linhas.append([(-x, y, z) for x, y, z in lado[::-1]] + [(x, y, z) for x, y, z in lado])
        n = len(linhas[0])

        def tinta(i, j):
            k = j if j >= n // 2 else n - 2 - j
            k = max(0, min(n // 2 - 2, k - n // 2))
            return cor(conta[k], i)
        pele = grade(linhas, tinta, lambda m: Vector((m.x, 0, m.z - s.S(0.5))))
        espelho = linhas[0]
        faixas = [[espelho[n // 2 - 1 - i], espelho[n // 2 + i]] for i in range(n // 2)]
        tampa = grade(faixas, lambda i, j: cor(conta[i], 0), rumoP(0, 0, -1))
        return [pele, tampa]

    def miolo(s, cor, linhas=7, esp=0.06, th=None):
        th = s.parede if th is None else th
        te = s.acha(s.popa + esp, s.S(0))
        aneis = []
        for t in [te] + [t for t in s.t if t > te + 0.01]:
            lado = [s.ponto(t, v, -th) for v in passos(0, 1, linhas)]
            lado[-1] = (max(0, s.ponto(t, 1)[0] - th), s.S(t), s.z(t, s.S(t)))
            aneis.append([(-x, y, z) for x, y, z in lado[::-1]] + [(x, y, z) for x, y, z in lado[1:]])
        n = linhas
        pele = grade(aneis, lambda i, j: chama(cor, j - n if j >= n else n - 1 - j), lambda m: Vector((-m.x, 0, s.S(0.5) - m.z)))
        fim = aneis[0]
        return [pele, grade([[fim[n - i], fim[n + i]] for i in range(n + 1)], lambda i, j: chama(cor, i), rumoP(0, 0, 1))]

    def cavernas(s, ts, cor, w=0.045, d=0.03, v1=0.96, th=None, n=7):
        th = s.parede if th is None else th
        partes = []
        for t in ts:
            lado = [(s.ponto(t, v, -th + 0.004), s.ponto(t, v, -th - d)) for v in passos(0, v1, n)]
            todos = [((-a[0], a[1], a[2]), (-b[0], b[1], b[2])) for a, b in lado[::-1]] + lado[1:]
            partes.append(sharp(loft([[(a[0], a[1], a[2] - w / 2), (b[0], b[1], b[2] - w / 2), (b[0], b[1], b[2] + w / 2), (a[0], a[1], a[2] + w / 2)] for a, b in todos], cor, None, True, (True, True), cor), 50))
        return partes

    def coberta(s, t0, cor, curva=0.06, n=8, y=0.0, passot=None):
        ts = [t0] + [t for t in s.t if t > t0 + 0.01]
        aneis = []
        for t in ts:
            x, q, z = s.ponto(t, 1)
            aneis.append([(x * u, q + y + curva * (1 - u * u) * min(1, x * 1.6), z) for u in passos(-1, 1, n)])
        return [grade(aneis, lambda i, j: chama(cor, i, j), rumoP(0, 1, 0))]

    def talhamar(s, cor, w=0.03, d=0.05, t0=0.05, sobe=0.0, cai=None):
        linha = [s.ponto(t, 0) for t in s.t if t >= t0] + [s.ponto(1, v) for v in (0.15, 0.35, 0.6, 0.85, 1)]
        linha = [Vector((0, y, z)) for _, y, z in linha]
        if sobe: linha.append(linha[-1] + Vector((0, sobe, sobe * 0.35)))
        aneis = []
        for i, p in enumerate(linha):
            ao = (linha[min(i + 1, len(linha) - 1)] - linha[max(i - 1, 0)]).normalized()
            fora = Vector((0, -ao.z, ao.y))
            q, r = p + fora * (cai(i / len(linha)) if cai else d), p - fora * 0.045
            aneis.append([(-w, r.y, r.z), (-w * 0.7, q.y, q.z), (w * 0.7, q.y, q.z), (w, r.y, r.z)])
        return [loft(aneis, cor, None, True, (True, True), cor)]

    def trilho(s, t0, t1, y=0.0, n=16):
        return [s.ponto(t, 1) for t in passos(t0, t1, n)]

    def alca(s, dentro, fora, alto, cor, t0=0.0, t1=1.0, y=0.0, topo=None, v=1.0, travessa=True):
        partes, ts = [], [t for t in s.t if t0 <= t <= t1]
        for lado in (-1, 1):
            aneis = []
            for t in ts:
                x, q, z = s.ponto(t, v)
                q += y
                a, b = max(0.0, x - dentro), x + fora
                aneis.append([(lado * a, q - alto / 2, z), (lado * b, q - alto / 2, z), (lado * (b + 0.0), q + alto * 0.25, z), (lado * (b - min(0.012, fora + dentro)), q + alto / 2, z), (lado * a, q + alto / 2, z)])
            partes.append(sharp(loft(aneis, lambda i, j: (topo or cor) if j == 3 else cor, None, True, (True, True), cor), 30))
        if travessa and t0 == 0:
            x, q, z = s.ponto(0, v)
            partes.append(box((0, q + y, z + (dentro - fora) / 2), ((x + fora) * 2, alto, dentro + fora), cor, 0.01, None, topo))
        return partes

    def verdugo(s, v, w, h, cor, t0=0.0, t1=1.0, n=18):
        partes = []
        for lado in (-1, 1):
            aneis = []
            for t in passos(t0, t1, n):
                vv = chama(v, t)
                a, b, c = s.ponto(t, vv, -0.01), s.ponto(t, vv, w), s.ponto(t, vv)
                aneis.append([(lado * a[0], c[1] - h / 2, c[2]), (lado * b[0], b[1] - h * 0.32, c[2]), (lado * b[0], b[1] + h * 0.32, c[2]), (lado * a[0], c[1] + h / 2, c[2])])
            partes.append(sharp(loft(aneis, cor, None, True, (True, True), cor), 40))
        return partes

    def forro(s, y0, y1, z0, z1, cor, linhas=4, n=12, th=None, lados=(-1, 1), extras=()):
        zs = sorted(set(passos(z0, z1, n)) | set(extras))
        partes = []
        for lado in lados:
            m = []
            for z in zs:
                coluna = []
                for y in passos(chama(y0, z), chama(y1, z), linhas):
                    y = max(y, s.K(s.acha(z, y)) + 0.05)
                    coluna.append((lado * s.meia(z, y, th), y, min(z, s.z(1, y) - 0.1)))
                m.append(coluna)
            partes.append(grade(m, lambda i, j: chama(cor, j), lambda q, l=lado: P(-l, 0.2, 0)))
        return partes

    def largo(s, y, th=None):
        return lambda z: s.meia(z, chama(y, z), th)

    def poligono(s, y, th=0.0, n=18):
        ts = passos(0, 1, n)
        lado = [(max(0.0, s.ponto(t, s.vem(t, y))[0] - th), s.z(t, y)) for t in ts]
        return lado


def piso(y, zs, largo, xs, cor, furos=(), baixo=False, esq=None):
    xs = sorted(set(xs) | {f[0] for f in furos} | {f[1] for f in furos})
    zs = sorted(set(zs) | {f[2] for f in furos} | {f[3] for f in furos})
    verts, faces, tons = [], [], []
    for i, z in enumerate(zs):
        m = chama(largo, z)
        e = -m if esq is None else chama(esq, z)
        for x in xs: verts.append((max(e, min(m, x)), chama(y, z), z))
    n = len(xs)
    for i in range(len(zs) - 1):
        for j in range(n - 1):
            cx, cz = (xs[j] + xs[j + 1]) / 2, (zs[i] + zs[i + 1]) / 2
            if any(f[0] < cx < f[1] and f[2] < cz < f[3] for f in furos): continue
            faces.append((i * n + j, i * n + j + 1, (i + 1) * n + j + 1, (i + 1) * n + j))
            tons.append(chama(cor, j))
    return vira(verts, faces, tons, rumoP(0, -1 if baixo else 1, 0))


def ripas(meia, w, resto=()):
    n = math.ceil(meia / w)
    return sorted({round(i * w, 4) for i in range(-n, n + 1)} | set(resto))


def antepara(casco, z, y0, y1, esp, cor, furos=(), th=None, passo=0.22, rw=0.14, largo=None, lados=(-1, 1), tampa=False, corCostas=None):
    th = casco.parede - 0.02 if th is None else th
    ys = sorted(set(passos(y0, y1, max(1, round((y1 - y0) / passo)))) | {f[2] for f in furos} | {f[3] for f in furos})
    lg = largo or (lambda y: casco.meia(z, y, th))
    m = max(lg(y) for y in ys)
    xs = sorted(set(ripas(m, rw)) | {f[0] for f in furos} | {f[1] for f in furos})
    partes = []
    for lado in lados:
        verts = [(max(-lg(y), min(lg(y), x)), y, z + lado * esp / 2) for y in ys for x in xs]
        n, faces, tons = len(xs), [], []
        for i in range(len(ys) - 1):
            for j in range(n - 1):
                cx, cy = (xs[j] + xs[j + 1]) / 2, (ys[i] + ys[i + 1]) / 2
                if any(f[0] < cx < f[1] and f[2] < cy < f[3] for f in furos): continue
                faces.append((i * n + j, i * n + j + 1, (i + 1) * n + j + 1, (i + 1) * n + j))
                tons.append(chama(cor if lado > 0 or corCostas is None else corCostas, j))
        partes.append(vira(verts, faces, tons, rumoP(0, 0, lado)))
    for x0, x1, a, b in furos: partes += vao((x0, a, z - esp / 2), (x1, a, z - esp / 2), (x1, b, z - esp / 2), (x0, b, z - esp / 2), (0, 0, esp), chama(cor, 0))
    if tampa: partes.append(grade([[(-lg(y1), y1, z + q * esp / 2), (lg(y1), y1, z + q * esp / 2)] for q in (-1, 1)], chama(cor, 0), rumoP(0, 1, 0)))
    return partes


def vao(a, b, c, d, fundo, cor):
    q = [Vector(p) for p in (a, b, c, d)]
    f = Vector(fundo)
    meio = sum(q, Vector()) / 4 + f / 2
    partes = []
    for i in range(4):
        u, w = q[i], q[(i + 1) % 4]
        partes.append(vira([tuple(u), tuple(w), tuple(w + f), tuple(u + f)], [(0, 1, 2, 3)], [cor], lambda m, c=P(*meio): c - m))
    return partes


def painel(a, b, c, d, esp, fora, dentro=None, furos=(), vidro=None, moldura=None, mw=0.035, borda=None, rw=None):
    a, b, c, d = (Vector(p) for p in (a, b, c, d))
    n = (b - a).cross(d - a).normalized()
    em = lambda u, v, k=0.0: tuple((a.lerp(b, u)).lerp(d.lerp(c, u), v) - n * (esp * k))
    us = sorted({0, 1} | {f[0] for f in furos} | {f[1] for f in furos} | (set(passos(0, 1, round((b - a).length / rw))) if rw else set()))
    vs = sorted({0, 1} | {f[2] for f in furos} | {f[3] for f in furos})
    partes, vidros = [], []
    for k, cor in ((0, fora), (1, dentro or fora)):
        verts, faces, tons = [em(u, v, k) for v in vs for u in us], [], []
        m = len(us)
        for i in range(len(vs) - 1):
            for j in range(m - 1):
                cu, cv = (us[j] + us[j + 1]) / 2, (vs[i] + vs[i + 1]) / 2
                if any(f[0] < cu < f[1] and f[2] < cv < f[3] for f in furos): continue
                faces.append((i * m + j, i * m + j + 1, (i + 1) * m + j + 1, (i + 1) * m + j))
                tons.append(chama(cor, j) if callable(cor) else cor)
        alvo = P(*n) * (1 if k == 0 else -1)
        partes.append(vira(verts, faces, tons, lambda q, t=alvo: t))
    f = -n * esp
    beira = borda or (fora(0) if callable(fora) else fora)
    meio = P(*((a + b + c + d) / 4 + f / 2))
    for p, q in ((a, b), (b, c), (c, d), (d, a)): partes.append(vira([tuple(p), tuple(q), tuple(q + f), tuple(p + f)], [(0, 1, 2, 3)], [beira], lambda m: m - meio))
    for u0, u1, v0, v1 in furos:
        cantos = [em(u0, v0), em(u1, v0), em(u1, v1), em(u0, v1)]
        partes += vao(*cantos, tuple(f), moldura or beira)
        if moldura:
            q = [Vector(p) + n * 0.006 for p in cantos]
            for i in range(4): partes.append(beam(tuple(q[i]), tuple(q[(i + 1) % 4]), mw, 0.02, moldura, 0.004, tuple((q[(i + 1) % 4] - q[i]).cross(n))))
        if vidro is not None:
            k = 0.5
            vidro.append(vira([em(u0, v0, k), em(u1, v0, k), em(u1, v1, k), em(u0, v1, k)], [(0, 1, 2, 3)], ['Glass'], lambda m: P(*n)))
    return partes


def redondo(w, d, r, n=3):
    r = min(r, w / 2 - 0.001, d / 2 - 0.001)
    pts = []
    for cx, cz, g in ((w / 2 - r, d / 2 - r, 0), (-w / 2 + r, d / 2 - r, 90), (-w / 2 + r, -d / 2 + r, 180), (w / 2 - r, -d / 2 + r, 270)):
        for i in range(n + 1):
            a = math.radians(g + 90 * i / n)
            pts.append((cx + math.cos(a) * r, cz + math.sin(a) * r))
    return pts


def gomo(secoes, cor, n=3, ang=36):
    aneis = [[(x + u, y, z + v) for u, v in redondo(w, d, r, n)] for x, y, z, w, d, r in secoes]
    return sharp(loft(aneis, cor, None, True, (True, True), cor(len(aneis) - 2, 0) if callable(cor) else cor), ang)


def deita(obj, eixo, graus, centro=(0, 0, 0)):
    c = P(*centro)
    giro = Matrix.Rotation(math.radians(graus), 4, P(*eixo))
    obj.data.transform(Matrix.Translation(c) @ giro @ Matrix.Translation(-c))
    return obj


def leva(objs, d):
    for o in objs: o.data.transform(Matrix.Translation(P(*d)))
    return objs


def almofada(c, tam, cor, vivo=None, giro=None):
    w, h, d = tam
    partes = [box(c, tam, cor, min(tam) * 0.34, giro)]
    if vivo: partes.append(box(c, (w + 0.006, h * 0.12, d + 0.006), vivo, 0.002, giro))
    return partes


def helice(c, r, n, cor, sentido=1):
    x, y, z = c
    partes = [lathe(c, [(0, -r * 0.45), (r * 0.12, -r * 0.4), (r * 0.22, -r * 0.1), (r * 0.22, r * 0.25), (r * 0.16, r * 0.35), (0, r * 0.36)], cor, 12, (0, 0, 1), 40)]
    for i in range(n):
        g = i * math.tau / n
        aneis = []
        for k, (q, larg, torce) in enumerate(((0.15, 0.3, 58), (0.45, 0.62, 44), (0.8, 0.66, 30), (1.0, 0.22, 24))):
            a = math.radians(torce) * sentido
            e = 0.05 * r * (1 - 0.6 * q)
            pts = []
            for u, v in ((-larg / 2, 0), (0, e / r), (larg / 2, 0), (0, -e / r)):
                lx, lz = (u * math.cos(a) - v * math.sin(a)) * r, (u * math.sin(a) + v * math.cos(a)) * r
                pts.append((x + lx * math.cos(g) - q * r * math.sin(g), y + lx * math.sin(g) + q * r * math.cos(g), z + lz))
            aneis.append(pts)
        partes.append(sharp(loft(aneis, cor, None, True, (True, True), cor), 50))
    return partes


def corda(pts, r=0.014, cor='Rope', lados=6):
    return tube(pts, r, cor, lados)


def rolo(c, r, voltas=3, fio=0.02, cor='Rope', andar=1):
    x, y, z = c
    pts = []
    for k in range(voltas * 14 + 1):
        a = k / 14 * math.tau
        pts.append((x + math.cos(a) * (r - fio * 1.9 * (k / 14)), y + fio + (fio * 0.5 if (k // 14) % 2 else 0), z + math.sin(a) * (r - fio * 1.9 * (k / 14))))
    return [tube(pts, fio, cor, 5), tube([(x + math.cos(a) * r * 0.96, y + fio * 2.5, z + math.sin(a) * r * 0.96) for a in passos(0, math.tau, 14)], fio, cor, 5, False)] if andar > 1 else [tube(pts, fio, cor, 5)]


def rosca(c, R, r, cor, eixo=(0, 0, 1), faixas=None, n=24, m=8, achata=1.0):
    eixo = Vector(eixo).normalized()
    u = eixo.cross(Vector((0, 1, 0)) if abs(eixo.y) < 0.9 else Vector((1, 0, 0))).normalized()
    v = eixo.cross(u)
    linhas = []
    for i in range(n):
        d = u * math.cos(i * math.tau / n) + v * math.sin(i * math.tau / n)
        linhas.append([tuple(Vector(c) + d * (R + r * math.cos(k * math.tau / m)) + eixo * (r * achata * math.sin(k * math.tau / m))) for k in range(m)])
    linhas.append(linhas[0])
    verts = [p for l in linhas[:-1] for p in l]
    faces, tons = [], []
    for i in range(n):
        for k in range(m):
            a, b = i * m, ((i + 1) % n) * m
            faces.append((a + k, a + (k + 1) % m, b + (k + 1) % m, b + k))
            tons.append(faixas if faixas and (i % (n // 4)) < n // 12 else cor)
    return sharp(mesh('rosca', verts, faces, tons), 60)


def boia(c, eixo=(0, 0, 1), cor='ClothOrange', faixa='ClothWhite', R=0.29):
    partes = [rosca(c, R, 0.072, cor, eixo, faixa, 24, 8, 0.8)]
    return partes


def pneu(c, eixo=(1, 0, 0), R=0.25, r=0.1):
    partes = [rosca(c, R, r, 'Rubber', eixo, None, 20, 8, 0.85)]
    return partes


def defensa(topo, comp, r, cor='EyeWhite', ponta='RoofBlue'):
    x, y, z = topo
    return [lathe((x, y - comp, z), [(0, 0), (r * 0.5, 0.01), (r, comp * 0.16), (r, comp * 0.84), (r * 0.5, comp * 0.97), (r * 0.25, comp + 0.03), (0, comp + 0.03)], [ponta, ponta, cor, ponta, ponta, ponta], 12, (0, 1, 0), 45)]


def cunho(c, giro=0, s=1.0, cor='MetalPlate'):
    x, y, z = c
    a = math.radians(giro)
    d = lambda u, h: (x + math.sin(a) * u * s, y + h * s, z + math.cos(a) * u * s)
    return [box((x, y + 0.006 * s, z), (0.05 * s, 0.014 * s, 0.13 * s), cor, 0.004, (0, giro, 0)), tube([d(-0.03, 0), d(-0.03, 0.05)], 0.012 * s, cor, 6), tube([d(0.03, 0), d(0.03, 0.05)], 0.012 * s, cor, 6), tube([d(-0.11, 0.062), d(-0.06, 0.055), d(0.06, 0.055), d(0.11, 0.062)], 0.013 * s, cor, 6)]


def ancora(c, h=0.55, cor='MetalDark', deitada=False):
    partes = [tube([(0, 0.05, 0), (0, h, 0)], 0.02, cor, 7), tube([(-h * 0.3, h * 0.86, 0), (h * 0.3, h * 0.86, 0)], 0.014, cor, 6), rosca((0, h + 0.035, 0), 0.035, 0.01, cor, (0, 0, 1), None, 12, 5)]
    arco = [(math.sin(a) * h * 0.38, h * 0.38 - math.cos(a) * h * 0.38, 0) for a in passos(-1.25, 1.25, 10)]
    partes.append(tube(arco, 0.021, cor, 7))
    for q in (-1, 1):
        a = q * 1.2
        p = Vector((math.sin(a) * h * 0.38, h * 0.38 - math.cos(a) * h * 0.38, 0))
        partes.append(loft([[(p.x + q * u * 0.3 + dx, p.y + u + 0.0, dz) for dx, dz in ((0, -w), (q * 0.012, 0), (0, w), (-q * 0.012, 0))] for u, w in ((-0.07, 0.05), (0.0, 0.05), (0.075, 0.006))], cor, None, True, (True, True), cor))
    if deitada:
        for o in partes: deita(o, (1, 0, 0), 90)
    return leva(partes, c)


def caixote(c, tam, cor='PlankLight', escuro='PlankDark', cheio=None, giro=0):
    w, h, d = tam
    partes = [box((0, 0.015, 0), (w - 0.02, 0.03, d - 0.02), escuro, 0)]
    for q in range(2):
        y = 0.07 + (h - 0.11) * q + 0.01
        for lado in (-1, 1): partes += [box((0, y, lado * (d / 2 - 0.012)), (w, (h - 0.05) / 2 - 0.02, 0.022), cor, 0), box((lado * (w / 2 - 0.012), y, 0), (0.022, (h - 0.05) / 2 - 0.02, d - 0.04), cor, 0)]
    for a in (-1, 1):
        for b in (-1, 1): partes.append(box((a * (w / 2 - 0.035), h / 2, b * (d / 2 - 0.035)), (0.04, h, 0.04), escuro, 0))
    if cheio: partes += cheio(w, h, d)
    for o in partes: deita(o, (0, 1, 0), giro)
    return leva(partes, c)


def peixes(w, h, d, cores=('SteelGrayLight', 'AquaShallow', 'ClothOrange'), semente=3):
    r = random.Random(semente)
    partes = [box((0, h * 0.62, 0), (w - 0.06, 0.05, d - 0.06), 'SnowMid', 0.01)]
    for k in range(6):
        x, z, g, t, c = r.uniform(-w * 0.28, w * 0.28), r.uniform(-d * 0.25, d * 0.25), r.uniform(-50, 50) + 90 * (k % 2), r.uniform(0.9, 1.15), cores[k % len(cores)]
        corpo = loft([[(dx * 0.028 * e * t, dy * 0.06 * e * t, u * t) for dx, dy in ((-1, 0), (0, 1), (1, 0), (0, -1))] for u, e in ((-0.15, 0.25), (-0.08, 0.8), (0.03, 1), (0.1, 0.75), (0.15, 0.2))], c, None, True, (True, True), c)
        rabo = loft([[(dx * 0.006, dy * e, u * t) for dx, dy in ((-1, 0), (0, 1), (1, 0), (0, -1))] for u, e in ((-0.14, 0.012), (-0.21, 0.06))], c, None, True, (True, True), c)
        olho = box((0, 0.018, 0.1 * t), (0.05 * t, 0.014, 0.014), 'EyeBlack', 0)
        for o in (corpo, rabo, olho): partes += leva([deita(deita(o, (0, 0, 1), 78), (0, 1, 0), g)], (x, h * 0.62 + 0.045 + 0.018 * (k % 3), z))
    return partes


def motor(c, s, cor, faixa, cana=False, perna=0.62, nome=None):
    partes = [box((0, -0.05, -0.02), (0.2, 0.26, 0.035), 'DrillIron', 0.01)]
    partes += [gomo([(0, -perna * 0.98, -0.17, 0.05, 0.17, 0.02), (0, -perna * 0.6, -0.17, 0.07, 0.2, 0.03), (0, -0.14, -0.15, 0.1, 0.2, 0.04), (0, 0.06, -0.15, 0.13, 0.24, 0.05)], 'SteelGrayDark')]
    partes += [gomo([(0, 0.04, -0.17, 0.2, 0.3, 0.07), (0, 0.075, -0.17, 0.27, 0.4, 0.09), (0, 0.13, -0.17, 0.285, 0.42, 0.095)], 'DrillIron')]
    partes += [gomo([(0, 0.13, -0.17, 0.27, 0.405, 0.09), (0, 0.2, -0.17, 0.277, 0.41, 0.09), (0, 0.25, -0.17, 0.277, 0.41, 0.09), (0, 0.38, -0.165, 0.25, 0.375, 0.09), (0, 0.45, -0.155, 0.2, 0.31, 0.085), (0, 0.475, -0.15, 0.1, 0.18, 0.045)], lambda i, j: faixa if i == 1 else cor)]
    partes += [box((0, 0.29 + q * 0.03, -0.366), (0.17, 0.014, 0.03), 'DrillIron', 0.003) for q in range(4)]
    partes += [gomo([(0, -perna * 0.55, -0.21, 0.17, 0.36, 0.04), (0, -perna * 0.55 + 0.016, -0.21, 0.17, 0.36, 0.04)], 'SteelGrayDark')]
    y = -perna * 0.86
    partes += [lathe((0, y, -0.02), [(0, 0.03), (0.045, -0.02), (0.058, -0.1), (0.058, -0.24), (0.045, -0.31), (0, -0.315)], 'SteelGrayDark', 12, (0, 0, 1), 40)]
    partes += [plate([(0.008, y - 0.03, -0.12), (0.008, y - 0.03, -0.28), (0.008, y - 0.17, -0.25), (0.008, y - 0.15, -0.17)], (1, 0, 0), 0.016, 'SteelGrayDark', 0.003)]
    partes += [tube([(-0.05, 0.45, -0.02), (-0.05, 0.47, 0.0), (0.05, 0.47, 0.0), (0.05, 0.45, -0.02)], 0.01, 'Rubber', 6)]
    if cana:
        partes += [tube([(0.03, 0.1, 0.0), (0.05, 0.14, 0.1), (0.06, 0.16, 0.28)], 0.017, 'DrillIron', 8), lathe((0.06, 0.16, 0.26), [(0, 0), (0.024, 0.004), (0.026, 0.16), (0.02, 0.175), (0, 0.175)], 'Rubber', 10, (0.03, 0.03, 1), 40), rosca((0.06, 0.16, 0.262), 0.024, 0.006, 'Red', (0, 0, 1), None, 12, 4)]
    if nome:
        for l in (-1, 1): partes += letreiro(nome, (l * 0.1395, 0.3, -0.17), 0.055, faixa, l, 0.3)
    for o in partes: o.data.transform(Matrix.Scale(s, 4))
    return leva(partes, c), (c[0], c[1] + y * s, c[2] - 0.36 * s)


def garra(c, s=1.0):
    partes = []
    for x in (-0.075, 0.075):
        partes += [box((x, -0.055, 0.07), (0.044, 0.25, 0.035), 'DrillIron', 0.008), box((x, 0.055, 0.03), (0.044, 0.035, 0.11), 'DrillIron', 0.008), tube([(x, -0.11, 0.05), (x, -0.11, 0.14)], 0.011, 'SteelGrayLight', 7), tube([(x - 0.04, -0.11, 0.14), (x + 0.04, -0.11, 0.14)], 0.009, 'SteelGrayLight', 6)]
    partes.append(tube([(-0.12, 0.05, -0.01), (0.12, 0.05, -0.01)], 0.024, 'SteelGrayDark', 8))
    for o in partes: o.data.transform(Matrix.Scale(s, 4))
    return leva(partes, c)


def letras(texto, h, cor, largura=None):
    dados = bpy.data.curves.new('letra', 'FONT')
    dados.body, dados.size, dados.offset, dados.resolution_u = texto, 1.0, 0.028, 2
    dados.align_x = 'CENTER'
    obj = bpy.data.objects.new('letra', dados)
    bpy.context.scene.collection.objects.link(obj)
    malha = bpy.data.meshes.new_from_object(obj.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(obj, do_unlink=True)
    bm = bmesh.new()
    bm.from_mesh(malha)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.002)
    bmesh.ops.dissolve_limit(bm, angle_limit=0.02, verts=bm.verts, edges=bm.edges)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    bm.verts.index_update()
    pts = [(v.co.x, v.co.y) for v in bm.verts]
    faces = [[v.index for v in f.verts] for f in bm.faces]
    bm.free()
    alto = 0.7
    lado = max(p[0] for p in pts) - min(p[0] for p in pts)
    meio = (max(p[0] for p in pts) + min(p[0] for p in pts)) / 2
    e = h / alto
    if largura and lado * e > largura: e = largura / lado
    return [((x - meio) * e, (y - alto / 2) * e) for x, y in pts], faces


def letreiro(texto, c, h, cor, lado=1, largura=None, eixo='x', onde=None):
    pts, faces = letras(texto, h, cor, largura)
    x, y, z = c
    if onde: verts = [onde(u, v) for u, v in pts]
    elif eixo == 'x': verts = [(x, y + v, z + u * lado) for u, v in pts]
    else: verts = [(x - u * lado, y + v, z) for u, v in pts]
    return [vira(verts, faces, [cor] * len(faces), rumoP(*((lado, 0, 0) if eixo == 'x' else (0, 0, lado))))]


def batiza(casco, texto, z, y, h, cor, largura=None, sai=0.008, sombra=None):
    partes = []
    for lado in (-1, 1):
        for tinta, dx, dy, s in (((sombra, 0.012, -0.012, sai),) if sombra else ()) + ((cor, 0, 0, sai + (0.004 if sombra else 0)),):
            def onde(u, v, l=lado):
                q = z + u * l + dx
                w = chama(y, q) + v + dy
                t = casco.acha(q, w)
                p = casco.ponto(t, casco.vem(t, w), s)
                return (l * p[0], w, q)
            partes += letreiro(texto, (0, 0, 0), h, tinta, lado, largura, 'x', onde)
    return partes


def gelo(linha, larg, rng, alto=0.05, pingos=14, fora=None, comprido=0.22):
    partes, aneis = [], []
    linha = [Vector(p) for p in linha]
    for i, p in enumerate(linha):
        ao = (linha[min(i + 1, len(linha) - 1)] - linha[max(i - 1, 0)]).normalized()
        lado = Vector((ao.z, 0, -ao.x)).normalized()
        fim = 0.25 if i in (0, len(linha) - 1) else 1
        w, h = larg * rng.uniform(0.85, 1.2) * (0.6 + 0.4 * fim), alto * rng.uniform(0.6, 1.3) * fim
        aneis.append([tuple(p + lado * (u * w / 2) + Vector((0, v, 0))) for u, v in ((-1, -0.02), (-1.02, h * 0.45), (-0.55, h), (0.1, h * 1.1), (0.7, h * 0.85), (1.05, h * 0.3), (1.0, -0.03))])
    partes.append(sharp(loft(aneis, lambda i, j: 'Snow' if 1 <= j <= 3 else 'SnowMid', None, True, (True, True), 'SnowMid'), 70))
    for k in range(pingos):
        u = (k + rng.uniform(0.2, 0.8)) / pingos * (len(linha) - 1)
        i = min(int(u), len(linha) - 2)
        p = linha[i].lerp(linha[i + 1], u - i)
        ao = (linha[i + 1] - linha[i]).normalized()
        lado = Vector((ao.z, 0, -ao.x)).normalized()
        if fora and lado.dot(Vector(fora(p))) < 0: lado = -lado
        q = p + lado * larg * 0.5
        c, r = comprido * rng.uniform(0.35, 1), rng.uniform(0.013, 0.024)
        partes.append(lathe(tuple(q + Vector((0, 0.015, 0))), [(0, 0.012), (r, 0), (r * 0.7, -c * 0.45), (0, -c)], ['SnowMid', 'GlacierIce', 'Ice'], 4, (0, 1, 0), 80))
    return partes


def monte(c, rx, rz, h, rng, n=9, cor='Snow', base='SnowMid'):
    x, y, z = c
    aneis = [[(x + math.cos(a * math.tau / n) * rx * e * f[a], y + q * h, z + math.sin(a * math.tau / n) * rz * e * f[a]) for a in range(n)] for f in [[rng.uniform(0.85, 1.12) for _ in range(n)]] for q, e in ((-0.1, 1.0), (0.35, 0.86), (0.75, 0.55), (1, 0.18))]
    return [sharp(loft(aneis, lambda i, j: base if i == 0 else cor, None, True, (True, True), cor), 70)]


def toldo(z0, z1, w0, w1, y, cai, cores, franja=0.11, n=8, m=8, esp=0.014, ponta=True):
    larg = lambda z: lerp(w0, w1, (z - z0) / (z1 - z0))

    def em(i, j):
        u, v = i / n, j / m * 2 - 1
        z = lerp(z0, z1, u)
        return (v * larg(z), chama(y, z) - cai * v * v - 0.05 * math.sin(u * math.pi) * (1 - v * v) + 0.015 * math.sin(u * math.pi * 4), z)
    cima = [[em(i, j) for j in range(m + 1)] for i in range(n + 1)]
    baixo = [[(a, b - esp, c) for a, b, c in l] for l in cima]
    cor = lambda i, j: cores[j % len(cores)]
    partes = [grade(cima, cor, rumoP(0, 1, 0)), grade(baixo, cor, rumoP(0, -1, 0))]
    for lado, linha in ((-1, [l[0] for l in cima]), (1, [l[-1] for l in cima])):
        pares = []
        for i in range((len(linha) - 1) * 3 + 1):
            k = min(i // 3, len(linha) - 2)
            p = Vector(linha[k]).lerp(Vector(linha[k + 1]), i / 3 - k)
            pares.append((p, franja * (1.0 if i % 3 else 0.55)))
        aneis = [[(p.x - 0.006, p.y + 0.004, p.z), (p.x + 0.006, p.y + 0.004, p.z), (p.x + 0.006 + lado * 0.01, p.y - f, p.z), (p.x - 0.006 + lado * 0.01, p.y - f, p.z)] for p, f in pares]
        partes.append(loft(aneis, lambda i, j: cores[(i // 3) % len(cores)], None, True, (True, True), cores[0]))
    for linha, lado in ((cima[0], -1), (cima[-1], 1)): partes.append(tube([(a, b - esp / 2, c) for a, b, c in linha], 0.013, 'MetalPlate', 6))
    return partes


def convexo(nome, pts):
    bm = bmesh.new()
    for p in pts: bm.verts.new(P(*p))
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.004)
    r = bmesh.ops.convex_hull(bm, input=bm.verts)
    bmesh.ops.delete(bm, geom=[g for g in set(r['geom_interior'] + r['geom_unused']) if isinstance(g, bmesh.types.BMVert)], context='VERTS')
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    dados = bpy.data.meshes.new(nome)
    dados.materials.append(swatch('White'))
    bm.to_mesh(dados)
    bm.free()
    obj = bpy.data.objects.new(nome, dados)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def bloco(nome, a, b):
    return convexo(nome, [(x, y, z) for x in (a[0], b[0]) for y in (a[1], b[1]) for z in (a[2], b[2])])


def colideCasco(casco, zs, piso, borda=True, th=0.1, sobe=0.03):
    for i, (a, b) in enumerate(zip(zs, zs[1:])):
        baixo = []
        for z in (a, b):
            f = chama(piso, z)
            for y in passos(casco.fundo, f, 4):
                m = casco.meia(z, y, 0)
                if m > 0: baixo += [(m, y, z), (-m, y, z)]
            t = casco.acha(z, f)
            baixo.append((0, min(casco.K(t), f - 0.05), z))
        convexo('Casco%d' % i, baixo)
        if not borda: continue
        for lado, n in ((-1, 'E'), (1, 'D')):
            pts = []
            for z in (a, b):
                f, o = chama(piso, z) - 0.02, casco.topo(z) + sobe
                for y in (f, o):
                    m = casco.meia(z, min(y, o - sobe), 0)
                    pts += [(lado * m, y, z), (lado * max(0, m - th), y, z)]
            convexo('Borda%s%d' % (n, i), pts)


def contorno(casco, y=0.0, th=0.03):
    lado = casco.poligono(y, th)
    f = casco.fundo + 0.01
    verts = [(x, f, z) for x, z in lado] + [(-x, f, z) for x, z in lado]
    n = len(lado)
    o = vira(verts, [(i, i + 1, n + i + 1, n + i) for i in range(n - 1)], ['White'] * (n - 1), rumoP(0, 1, 0))
    o.name = 'Contorno'
    return o


def assento(i, quadril, pes, sai, maos=None):
    point('Assento%d' % i, quadril)
    for lado, p in zip('ED', pes): point('Assento%dPe%s' % (i, lado), p)
    point('Assento%dPorta' % i, sai)
    if maos:
        for lado, p in zip('ED', maos): point('Assento%dMao%s' % (i, lado), p)


def pes(x, piso, z, frente=1, larg=0.14):
    return [(x - larg * frente, piso + 0.09, z), (x + larg * frente, piso + 0.09, z)]


def fecha(nome, mapa, olhos=(), veda=('Corpo', 'Interior'), casco=None):
    if casco and 'Interior' in bpy.data.objects: vaza(casco)
    lista = [o for o in bpy.context.scene.objects if o.type == 'MESH' and not o.data.polygons]
    for o in lista: bpy.data.objects.remove(o, do_unlink=True)
    seal(veda, olhos, 72)
    export('BARCO/%s_%s' % (nome, mapa))


def camera(caminho, olho, alvo, fov=70, tam=(640, 480), some=('Contorno',)):
    cena = bpy.context.scene
    for o in cena.objects:
        if o.name in some: o.hide_render = True
    d = Vector(alvo) - Vector(olho)
    yaw, pitch = math.degrees(math.atan2(d.x, d.z)), math.degrees(math.atan2(d.y, math.hypot(d.x, d.z)))
    eye_view(caminho, olho, ((yaw, pitch),), fov, tam, tuple(some))


def retratos(nome, mapa, vistas):
    if '-semfoto' in sys.argv: return
    pasta = os.path.join(root, 'shots', 'barcos') + os.sep
    os.makedirs(pasta, exist_ok=True)
    for i, v in enumerate(vistas): camera('%s%s_%s_%02d.png' % (pasta, nome, mapa, i), *v)


def mapas():
    pedidos = [a for a in sys.argv[sys.argv.index('--') + 1:] if a in ('ilha', 'tundra', 'deserto')] if '--' in sys.argv else []
    return pedidos or ['ilha', 'tundra', 'deserto']


normalPainel, subidaPainel = Vector((0, 0.763, -0.646)), Vector((0, 0.646, 0.763))


def inclina(objs, c, graus=12):
    a = math.radians(graus)
    for o in objs:
        for v in o.data.vertices:
            x, y, z = -v.co.x - c[0], v.co.z - c[1], -v.co.y - c[2]
            v.co = P(x + c[0], y * math.cos(a) - z * math.sin(a) + c[1], y * math.sin(a) + z * math.cos(a) + c[2])
    return objs


def naRoda(c, x, y, graus=12):
    a = math.radians(graus)
    return (c[0] + x, c[1] + y * math.cos(a), c[2] + y * math.sin(a))


def bussola(c, r=0.05):
    x, y, z = c
    partes = [drum(c, r, 0.012, 'ClothWhite', (0, 1, 0), 16, 0.002), vira([(x - r * 0.2, y + 0.008, z), (x, y + 0.008, z + r * 0.85), (x + r * 0.2, y + 0.008, z)], [(0, 1, 2)], ['Red'], rumoP(0, 1, 0)), vira([(x - r * 0.2, y + 0.008, z), (x, y + 0.008, z - r * 0.85), (x + r * 0.2, y + 0.008, z)], [(0, 1, 2)], ['DrillIron'], rumoP(0, 1, 0))]
    join('Bussola', partes, c)


def ancoraSolta(c, h, cor='MetalDark', cabo=(), giro=0):
    partes = ancora((0, 0, 0), h, cor)
    for o in partes: deita(o, (0, 1, 0), giro)
    leva(partes, (c[0], 0, c[2]))
    fundo = max(v.co.z for o in partes for v in o.data.vertices)
    leva(partes, (0, c[1] - fundo, 0))
    partes.append(tube([(c[0], c[1] - 0.05, c[2]), *cabo], 0.022 if h > 0.6 else 0.012, 'MetalDark' if h > 0.6 else 'Rope', 6))
    join('AncoraSolta', partes, c)


def olha(i, graus):
    o = bpy.data.objects['Assento%d' % i].location
    a = math.radians(graus)
    point('Assento%dOlha' % i, (-o.x + math.sin(a), o.z, -o.y + math.cos(a)))


def vaza(casco, nome='Interior', folga=0.0):
    o = bpy.data.objects[nome]
    fora = {}
    for v in o.data.vertices:
        x, y, z = -v.co.x, v.co.z, -v.co.y
        if y > casco.topo(z) - 0.02 or not casco.popa < z < casco.proa: continue
        m = casco.meia(z, y, 0)
        if abs(x) > m - folga or y < casco.K(casco.acha(z, y)): fora.setdefault((round(x * 4) / 4, round(y * 4) / 4, round(z * 2) / 2), []).append(round(abs(x) - m, 3))
    print('VAZA', nome, len(fora), [(k, max(d)) for k, d in sorted(fora.items(), key=lambda q: -max(q[1]))[:14]])


def apagadas(acesos):
    tons = {'Flash': 'ClothWhite', 'TorchGlow': 'MushroomCream', 'NadirRed': 'NadirRedDark', 'ToxicLight': 'ToxicDark', 'Red': 'HullRed'}
    saida = []
    for o in acesos:
        if o.name.startswith('rosca'): continue
        c = o.copy()
        c.data = o.data.copy()
        bpy.context.scene.collection.objects.link(c)
        meio = sum((v.co for v in c.data.vertices), Vector()) / len(c.data.vertices)
        for v in c.data.vertices: v.co = meio + (v.co - meio) * 0.94
        for i, m in enumerate(c.data.materials): c.data.materials[i] = swatch(tons.get(m.name, 'ClothWhite'))
        saida.append(c)
    return saida
