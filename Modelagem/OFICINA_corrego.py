from OFICINA_corpo import *
from ABISMO_base import tanque, queda

tons_margem = {'pedra': ('StoneBlock', 'StoneBlockDark', 'StoneDust'), 'rio': ('RockMid', 'StoneBlockDark', 'MossRock'), 'castelo': ('CastleStone', 'CastleStoneDark', 'CastleStoneLight')}


def trechos_de(pontos):
    trechos, quedas = [[Vector(pontos[0])]], []
    for a, c in zip(pontos, pontos[1:]):
        a, c = Vector(a), Vector(c)
        plano = math.hypot(c.x - a.x, c.z - a.z)
        if a.y - c.y > 0.3 and plano < 1.6:
            quedas.append((a, c))
            trechos.append([c])
        else: trechos[-1].append(Vector((c.x, trechos[-1][0].y, c.z)))
    return trechos, quedas


def beiradas(pts, m):
    saida = []
    for i, p in enumerate(pts):
        ds = [Vector((q.z - a.z, 0, a.x - q.x)).normalized() for a, q in zip(pts[max(0, i - 1):i + 1], pts[max(0, i - 1) + 1:i + 2])]
        n = sum(ds, Vector()).normalized()
        saida.append((p - n * (m / max(0.5, n.dot(ds[0]))), p + n * (m / max(0.5, n.dot(ds[0])))))
    return saida


def amacia(pts, raio=0.9, n=5):
    if len(pts) < 3: return pts
    saida = [pts[0]]
    for a, p, c in zip(pts, pts[1:], pts[2:]):
        r = min(raio, (p - a).length * 0.45, (c - p).length * 0.45)
        u, v = p + (a - p).normalized() * r, p + (c - p).normalized() * r
        saida += [u.lerp(p, t).lerp(p.lerp(v, t), t) for t in (i / n for i in range(n + 1))]
    return saida + [pts[-1]]


def face_cima(k, f, cor):
    f = [Vector(q) for q in f]
    k.quad(*(f if (f[1] - f[0]).cross(f[2] - f[0]).y > 0 else f[::-1]), cor)


def pedra(b, p, r, alto, cor, i, solta=False): b.d.blob((p.x, p.y, p.z), (r, alto, r * 0.86), cor, 1, 0.16, i)


def leito(b, pts, m, rng, cores, folga, erguido):
    y = pts[0].y
    dentro, fora = beiradas(pts, m), beiradas(pts, m + 0.34)
    fundo = 0.34
    for (a, c), (a1, c1), (e, g), (e1, g1) in zip(dentro, dentro[1:], fora, fora[1:]):
        nivel = lambda q, h: (q.x, y + h, q.z)
        face_cima(b.a, [nivel(a, 0), nivel(a1, 0), nivel(c1, 0), nivel(c, 0)], 'LumeTeal')
        face_cima(b.k, [nivel(a, -fundo), nivel(a1, -fundo), nivel(c1, -fundo), nivel(c, -fundo)], 'RockMid')
        for p, p1, q, q1 in ((a, a1, e, e1), (c, c1, g, g1)):
            face_cima(b.k, [nivel(p, folga), nivel(p1, folga), nivel(q1, folga), nivel(q, folga)], cores[0])
            for r, r1, s in ((p, p1, 1), (q, q1, -1)):
                f = [Vector(nivel(r, -fundo)), Vector(nivel(r1, -fundo)), Vector(nivel(r1, folga)), Vector(nivel(r, folga))]
                n = (f[1] - f[0]).cross(f[2] - f[0])
                para = (p + p1 - q - q1) * s
                b.k.quad(*(f if n.dot(para) > 0 else f[::-1]), cores[1 if s > 0 else 0])
            b.casco([nivel(r, h) for r in (p, p1, q, q1) for h in (-fundo - 0.1, folga)])
    for linha in (0, 1):
        resto = 0.1
        for (e, e1), (f, f1) in zip(zip(dentro, dentro[1:]), zip(fora, fora[1:])):
            p, p1 = e[linha].lerp(f[linha], 0.5), e1[linha].lerp(f1[linha], 0.5)
            L = (p1 - p).length
            while resto < L:
                r = rng.uniform(0.17, 0.27)
                q = p.lerp(p1, resto / L)
                if rng.random() < 0.82: pedra(b, Vector((q.x, y + folga + r * 0.12, q.z)), r, r * rng.uniform(0.5, 0.75), rng.choice(cores), rng.randrange(999))
                resto += r * rng.uniform(1.75, 2.3)
            resto -= L
    for linha in (0, 1) if erguido else ():
        for e, e1 in zip(fora, fora[1:]):
            L = (e1[linha] - e[linha]).length
            for i in range(int(L / 0.62 + rng.random())):
                r, q = rng.uniform(0.16, 0.34), e[linha].lerp(e1[linha], rng.random())
                pedra(b, Vector((q.x, y - 0.2 + r * 0.15, q.z)), r, r * rng.uniform(0.7, 1.0), rng.choice(cores), rng.randrange(999))
    for _ in range(int(sum((q - p).length for p, q in zip(pts, pts[1:])) * 0.9)):
        i = rng.randrange(len(pts) - 1)
        q = pts[i].lerp(pts[i + 1], rng.random()) + Vector((rng.uniform(-0.6, 0.6) * m, 0, rng.uniform(-0.6, 0.6) * m))
        r = rng.uniform(0.09, 0.2)
        pedra(b, Vector((q.x, y - fundo + r * 0.4, q.z)), r, r * 0.7, rng.choice(cores), rng.randrange(999))


def corre(b, pts, m, fundo=0.34):
    for a, c in zip(pts, pts[1:]):
        L = (c - a).length
        if L < 0.02: continue
        yaw = math.degrees(math.atan2(c.x - a.x, c.z - a.z))
        meio = (a + c) / 2
        tanque(b, meio.x, a.y, meio.z, m, L / 2 + 0.02, fundo, yaw, False)


def fio_corrente(b, pts, m):
    i = 0
    while i < len(pts) - 1:
        j = i + 1
        rumo = (pts[j] - pts[i]).normalized()
        while j < len(pts) - 1 and (pts[j + 1] - pts[j]).normalized().dot(rumo) > 0.985: j += 1
        a, c = pts[i] - rumo * 0.16, pts[j] + rumo * 0.16
        b.marca('queda', 'corre', a.x, a.y, a.z, math.degrees(math.atan2(rumo.x, rumo.z)), m * 1.94, 0, (c - a).length)
        i = j


def poco(b, p, r, rng, cores, folga, rumo, sai):
    y, n, fundo = p.y, 14, 0.7
    anel = [(math.sin(math.tau * i / n), math.cos(math.tau * i / n)) for i in range(n)]
    em = lambda i, raio_, h: (p.x + anel[i % n][0] * raio_, y + h, p.z + anel[i % n][1] * raio_)
    b.a.pol([em(i, r, 0.002) for i in range(n)], 'LumeTeal')
    b.k.pol([em(i, r, -fundo) for i in range(n)], 'RockMid')
    tanque(b, p.x, y, p.z, r, r, fundo)
    for i in range(n):
        v = Vector((anel[i][0] + anel[(i + 1) % n][0], 0, anel[i][1] + anel[(i + 1) % n][1])).normalized()
        livre = any(d is not None and v.dot(d) > 0.84 for d in sai)
        alto = -0.1 if livre else folga
        b.k.quad(em(i + 1, r, -fundo), em(i, r, -fundo), em(i, r, alto), em(i + 1, r, alto), cores[1])
        if livre: continue
        b.k.quad(em(i, r, folga), em(i, r + 0.4, folga), em(i + 1, r + 0.4, folga), em(i + 1, r, folga), cores[0])
        b.k.quad(em(i, r + 0.4, -fundo), em(i + 1, r + 0.4, -fundo), em(i + 1, r + 0.4, folga), em(i, r + 0.4, folga), cores[1])
        b.casco([em(q, raio_, h) for q in (i, i + 1) for raio_ in (r, r + 0.4) for h in (-fundo, folga)])
        a = Vector(em(i, r + 0.2, folga)).lerp(Vector(em(i + 1, r + 0.2, folga)), 0.5)
        s = rng.uniform(0.24, 0.36)
        pedra(b, a + Vector((0, s * 0.1, 0)), s, s * rng.uniform(0.55, 0.85), rng.choice(cores), rng.randrange(999))


def boca_de_agua(b, p, rumo, m, folga, cores, rng):
    yaw = math.degrees(math.atan2(rumo.x, rumo.z))
    with b.frame(p.x, p.y, p.z, yaw):
        w = m + 0.42
        b.k.tijolo(-w, -0.45, -0.02, -m, folga + 0.62, 0.62, cores[0])
        b.k.tijolo(m, -0.45, -0.02, w, folga + 0.62, 0.62, cores[0])
        b.k.tijolo(-w - 0.05, folga + 0.34, -0.06, w + 0.05, folga + 0.72, 0.66, cores[1])
        b.k.tijolo(-m, -0.45, 0.5, m, folga + 0.4, 0.6, 'Black')
        for i in range(5):
            x = -m + 2 * m * (i + 0.5) / 5
            b.d.tube((x, -0.34, 0.1), (x, folga + 0.36, 0.1), 0.018, None, 6, 'MetalDark', (False, False), True)
        b.a.quad((-m, 0.001, 0), (-m, 0.001, 0.5), (m, 0.001, 0.5), (m, 0.001, 0), 'LumeTeal')
        b.solido(-w, -0.45, 0.0, w, folga + 0.72, 0.62)


def olho_d_agua(b, p, rumo, m, cores, rng):
    yaw = math.degrees(math.atan2(rumo.x, rumo.z))
    cai = 0.62
    with b.frame(p.x, p.y, p.z, yaw):
        for x, y, z, r in ((-0.95, 0.35, -0.9, 0.85), (0.95, 0.3, -0.95, 0.8), (0.0, 1.35, -1.15, 0.85), (-0.5, 0.2, -1.6, 0.95), (0.65, 0.5, -1.65, 0.9), (-1.25, 0.0, -0.1, 0.5), (1.3, 0.0, -0.15, 0.46)): b.k.blob((x * max(1.0, m / 0.7), y, z), (r, r * 0.84, r * 0.9), rng.choice(cores), 2, 0.14, rng.randrange(999))
        b.casco([(math.sin(math.tau * i / 8) * 1.7 * max(1.0, m / 0.7), y, -1.15 + math.cos(math.tau * i / 8) * 0.95) for i in range(8) for y in (-0.4, 1.7)])
        b.k.tijolo(-0.3, cai - 0.2, -0.75, 0.3, cai - 0.06, 0.12, cores[1])
        for s in (-1, 1): b.k.tijolo(min(s * 0.3, s * 0.4), cai - 0.2, -0.75, max(s * 0.3, s * 0.4), cai + 0.09, 0.12, cores[0])
        b.k.quad((-0.3, cai - 0.06, -0.74), (0.3, cai - 0.06, -0.74), (0.3, cai + 0.34, -0.74), (-0.3, cai + 0.34, -0.74), 'Black')
        b.a.quad((-0.3, cai, -0.74), (-0.3, cai, 0.12), (0.3, cai, 0.12), (0.3, cai, -0.74), 'LumeTeal')
        b.marca('queda', 'corre', 0, cai, -0.72, 0, 0.56, 0, 0.84)
        queda(b, 0, cai, 0.12, 0, 0.54, 0.3)


def cava(corpo, pts, raio, fundo, passo=0.18):
    y = pts[0].y
    i0, i1 = math.floor((min(p.x for p in pts) - raio) / passo), math.ceil((max(p.x for p in pts) + raio) / passo)
    j0, j1 = math.floor((min(p.z for p in pts) - raio) / passo), math.ceil((max(p.z for p in pts) + raio) / passo)
    X, Z = np.meshgrid(np.arange(i0, i1 + 1) * passo, np.arange(j0, j1 + 1) * passo, indexing='ij')
    perto = np.full(X.shape, 1e9)
    for a, c in zip(pts, pts[1:]):
        ex, ez = c.x - a.x, c.z - a.z
        t = np.clip(((X - a.x) * ex + (Z - a.z) * ez) / max(ex * ex + ez * ez, 1e-9), 0, 1)
        perto = np.minimum(perto, np.hypot(X - a.x - t * ex, Z - a.z - t * ez))
    dentro = perto < raio
    for a, c, e, f in retangulos(dentro[:-1, :-1] & dentro[1:, :-1] & dentro[:-1, 1:] & dentro[1:, 1:]): corpo.vazio((i0 + a) * passo, (i0 + c) * passo, (j0 + e) * passo, (j0 + f) * passo, y - fundo, y + 1.5)


def corrego(o, pontos, largura=1.2, corpo=None, comeca='nascente', acaba='bueiro', margem='rio', folga=0.18, pocos=1.5, travessias=(), semente=1):
    trechos, quedas = trechos_de(pontos)
    trechos = [amacia(t) for t in trechos]
    m = largura / 2
    mundo = lambda p: list(corpo.mundo(*p)) if corpo else list(p)
    if any(len(t) < 2 for t in trechos): raise ValueError('corrego: cada nivel precisa de dois pontos ou mais')
    for i, (a, c) in enumerate(quedas):
        if (trechos[i + 1][1] - c).length < pocos * 0.6: o.erro('corrego: o nivel depois da queda em (%.1f %.1f %.1f) e curto para o poco' % tuple(c))
    if corpo:
        corpo.regos = True
        for t in trechos: cava(corpo, t, m + 0.31, 0.42)
        for _, c in quedas: cava(corpo, [c, c + Vector((0, 0, 0.001))], pocos + 0.36, 0.75)
    for t in trechos: o.correntes.append(dict(tipo='corrego', p=mundo(t[0]), w=largura))
    for t in trechos: o.correntes.append(dict(tipo='corrego', p=mundo(t[-1]), w=largura))
    if comeca == 'nascente': o.correntes.append(dict(tipo='nascente', p=mundo(trechos[0][0]), w=largura))
    if acaba == 'bueiro': o.correntes.append(dict(tipo='ralo', p=mundo(trechos[-1][-1]), w=largura))

    def faz():
        b, rng, cores = bloco('corrego_%d' % semente), random.Random(semente * 97 + 5), tons_margem[margem]
        with b.frame(*((corpo.x, corpo.y0, corpo.z, corpo.yaw) if corpo else (0, 0, 0, 0))):
            for t in trechos: leito(b, t, m, rng, cores, folga, not corpo or corpo.em(t[len(t) // 2].x, t[0].y - 0.6, t[len(t) // 2].z) <= 0)
            for t in trechos: corre(b, t, m)
            for i, (a, c) in enumerate(quedas):
                vai, chega = (trechos[i + 1][1] - c).normalized(), Vector((c.x - trechos[i][-2].x, 0, c.z - trechos[i][-2].z)).normalized()
                poco(b, c, pocos, rng, cores, folga, chega, (vai, -chega))
                L = math.hypot(c.x - a.x, c.z - a.z)
                queda(b, a.x, a.y, a.z, math.degrees(math.atan2(chega.x, chega.z)), largura * 0.94, max(0.3, min(L * 0.7, 0.35 + 0.18 * (a.y - c.y))))
                with b.frame(a.x, a.y, a.z, math.degrees(math.atan2(chega.x, chega.z))):
                    b.k.tijolo(-m - 0.34, -0.42, -0.34, m + 0.34, -0.03, 0.06, cores[1])
                    for s in (-1, 1): pedra(b, Vector((s * (m + 0.2), folga + 0.08, -0.06)), 0.34, 0.3, cores[0], i * 7 + s + 2)
            for t in trechos: fio_corrente(b, t, m)
            if comeca == 'nascente': olho_d_agua(b, trechos[0][0], (trechos[0][1] - trechos[0][0]).normalized(), m, cores, rng)
            if acaba == 'bueiro': boca_de_agua(b, trechos[-1][-1], (trechos[-1][-1] - trechos[-1][-2]).normalized(), m, folga, cores, rng)
            for x, y, z, yaw in travessias:
                with b.frame(x, y, z, yaw):
                    b.k.tijolo(-0.75, folga - 0.02, -m - 0.5, 0.75, folga + 0.12, m + 0.5, cores[1])
                    b.solido(-0.75, folga - 0.02, -m - 0.5, 0.75, folga + 0.12, m + 0.5)
    o.depois.append(faz)
