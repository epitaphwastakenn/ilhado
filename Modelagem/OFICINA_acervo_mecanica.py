from OFICINA_acervo_cidade_kit import *

planos = {'x': (Vector((0, 1, 0)), Vector((0, 0, 1)), Vector((1, 0, 0))), 'y': (Vector((1, 0, 0)), Vector((0, 0, 1)), Vector((0, 1, 0))), 'z': (Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, 1)))}


def curvado(pts, n=6, fechado=False):
    q = [Vector(a) for a in pts]
    m, saida = len(q), []
    for i in range(m if fechado else m - 1):
        a, b, c, d = (q[(i + k) % m] if fechado else q[min(m - 1, max(0, i + k))] for k in (-1, 0, 1, 2))
        for s in range(n):
            t = s / n
            saida.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return saida if fechado else saida + [q[-1]]


def repassa(pts, passo):
    soma = [0.0]
    for a, b in zip(pts, pts[1:]): soma.append(soma[-1] + (b - a).length)
    n, saida, j = max(2, round(soma[-1] / passo)), [], 0
    for i in range(n + 1):
        s = soma[-1] * i / n
        while j < len(pts) - 2 and soma[j + 1] < s: j += 1
        saida.append(pts[j].lerp(pts[j + 1], (s - soma[j]) / max(1e-9, soma[j + 1] - soma[j])))
    return saida


escurosCorda = {'Rope': 'DryBush', 'KhakiLight': 'CharCanvas'}


def cordao(kit, pts, r, cor='Rope', passo=None, giro=None, liso=True, suave=6, lados=6):
    pts = repassa(curvado(pts, suave) if suave else [Vector(a) for a in pts], passo or r * 2.6)
    dist = sum((b - a).length for a, b in zip(pts, pts[1:])) / max(1, len(pts) - 1)
    giro = giro or min(46 if lados == 6 else 34, dist / r * 17)
    linhas, ref = [], None
    for i, q in enumerate(pts):
        eixo = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        if ref is None: ref = eixo.cross(Vector((0, 1, 0)) if abs(eixo.y) < 0.9 else Vector((1, 0, 0))).normalized()
        ref = (ref - eixo * ref.dot(eixo)).normalized()
        w = eixo.cross(ref)
        linhas.append([q + (ref * math.cos(a) + w * math.sin(a)) * r * (1.06 if k % 2 else 0.78 if lados == 6 else 0.84) for k in range(lados) for a in (math.radians(giro * i + 360 / lados * k),)])
    escura = escurosCorda.get(cor, cor)
    marca = (kit.bm.faces.layers.int.get('liso') or kit.bm.faces.layers.int.new('liso')) if liso else None
    faces = kit.rings(linhas, lambda i, k: escura if k % (3 if lados == 6 else 4) == 0 else cor, (True, True), liso)
    if liso:
        for f in faces:
            if len(f.verts) == 4: f[marca] = 1
    return faces


def cordel(p, pts, r, cor='Rope', em='k', **op): return cordao(p.camada(em), pts, r, cor, **op)


def rolo(p, x, y, z, r, voltas=4, camadas=3, g=0.045, cor='Rope', sobra=True, em='k', passo=None):
    lados, passo, d = (8, g * 1.75, 1.93) if g > 0.025 else (6, g * 3.0, 1.93)
    for c in range(camadas):
        cima = c == camadas - 1
        n, a0, pts = voltas if cima else min(2, voltas), c * 2.1, []
        for k in range(int(n * 14) + 1):
            t = k / 14
            raio, a = r - g * d * t - (g * 0.5 if c % 2 else 0), a0 - math.tau * t
            pts.append((x + math.cos(a) * raio, y + g + c * g * 1.72, z + math.sin(a) * raio))
        if cima and sobra:
            q = Vector((math.cos(a0), 0, math.sin(a0)))
            u = Vector((-q.z, 0, q.x))
            o = Vector((x, y + g, z))
            pts = [tuple(o + q * r * 0.62 + u * r * 1.0 + Vector((0, 0, 0))), tuple(o + q * r * 1.02 + u * r * 0.86 + Vector((0, c * g * 0.4, 0))), tuple(o + q * r * 1.1 + u * r * 0.42 + Vector((0, c * g * 1.35, 0)))] + pts
        cordel(p, pts, g, cor, em=em, suave=2, passo=passo, lados=lados)


def tranca(kit, c, r, voltas, g, cor='Rope', y0=0.0, abre=0.0, saida=None):
    n = 14
    pts = [(c[0] + math.cos(math.tau * k / n + abre) * (r + g * 0.7), c[1] + y0 + g * 1.85 * k / n, c[2] + math.sin(math.tau * k / n + abre) * (r + g * 0.7)) for k in range(int(voltas * n) + 1)]
    return cordao(kit, pts + (saida or []), g, cor, passo=g * 1.9, suave=2, lados=8)


def viga_curva(p, pts, w, h, cor, lado=None, em='k', tampas=(True, True), liso=False, sobe=0.0):
    pts, linhas = [Vector(q) for q in pts], []
    n = len(pts)
    for i, q in enumerate(pts):
        d = (pts[min(i + 1, n - 1)] - pts[max(i - 1, 0)]).normalized()
        s = Vector(lado).normalized() if lado else d.cross(Vector((0, 1, 0))).normalized()
        c = s.cross(d).normalized()
        ww, hh = (w[i] if hasattr(w, '__len__') else w) / 2, (h[i] if hasattr(h, '__len__') else h) / 2
        o = q + c * sobe
        linhas.append([o - s * ww - c * hh, o + s * ww - c * hh, o + s * ww + c * hh, o - s * ww + c * hh])
    return p.aneis(linhas, cor, tampas, liso, em)


def chanfro(p, x0, y0, z0, x1, y1, z1, cor, ch=0.008, em='k', topo=None): ZM_molde.Peca.bloco(p, x0, y0, z0, x1, y1, z1, cor, max(ch, 0.0056), em, topo)


def barrote(p, a, b, w, h, cor, ch=0.008, em='k', giro=0.0): ZM_molde.Peca.barra(p, a, b, w, h, cor, max(ch, 0.0056), em, giro)


def torneado(p, perfil, cor, c, eixo='y', lados=16, tampas=(True, True), em='k', liso=False): return ZM_molde.Peca.torno(p, perfil, cor, lados, c, eixo, tampas, em, liso)


def parafuso(p, c, eixo='z', r=0.014, sai=0.012, cor='MetalDark', em='d', lado=1):
    torneado(p, [(r * 1.5, 0), (r * 1.5, lado * sai * 0.3)] if lado > 0 else [(r * 1.5, lado * sai * 0.3), (r * 1.5, 0)], cor, c, eixo, 8, (lado < 0, lado > 0), em)
    torneado(p, [(r, 0), (r, lado * sai)] if lado > 0 else [(r, lado * sai), (r, 0)], cor, c, eixo, 6, (lado < 0, lado > 0), em)


def ponto_eixo(c, eixo, a, r, h=0.0):
    u, v, w = planos[eixo]
    return Vector(c) + u * math.cos(a) * r + v * math.sin(a) * r + w * h


def eixo_de(p, c, eixo, r, h0, h1, cor='SteelGrayLight', em='k', lados=10): torneado(p, [(r * 0.8, h0), (r, h0 + r * 0.25), (r, h1 - r * 0.25), (r * 0.8, h1)], cor, c, eixo, lados, em=em, liso=True)


def polia(p, c, r, larg, cor, eixo='z', raios=5, furo=0.02, cubo=None, aro=None, giro=0.0, lados=20, em='k', canal=False):
    aro, m = aro or max(0.014, r * 0.13), larg / 2
    topo = [(r, -m), (r * 0.94, 0), (r, m)] if canal else [(r * 0.985, -m), (r, -m * 0.4), (r, m * 0.4), (r * 0.985, m)]
    torneado(p, [(r - aro, -m)] + topo + [(r - aro, m), (r - aro, -m)], cor, c, eixo, lados, (False, False), em)
    cubo = cubo or max(furo * 2.0, r * 0.2)
    torneado(p, [(cubo, -m * 1.15), (cubo, m * 1.15)], cor, c, eixo, 12, (True, True), em)
    for q in range(raios):
        a = math.tau * q / raios + giro
        i, f = ponto_eixo(c, eixo, a, cubo * 0.7), ponto_eixo(c, eixo, a, r - aro * 0.6)
        u, v = ponto_eixo((0, 0, 0), eixo, a + math.pi / 2, 1.0), planos[eixo][2]
        linhas = [[o + u * su * l + v * sv * m * 0.55 for su, sv in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for o, l in ((i, cubo * 0.42), (f, cubo * 0.26))]
        p.aneis(linhas, cor, (False, False), em=em)


def correia(p, c1, r1, c2, r2, larg, cor='Leather', eixo='z', esp=0.008, h=0.0, n=10, em='k'):
    u, v, w = planos[eixo]
    c1, c2 = Vector(c1), Vector(c2)
    d = c2 - c1
    fi, al = math.atan2(d.dot(v), d.dot(u)), math.acos(max(-1, min(1, (r1 - r2) / max(1e-6, math.hypot(d.dot(u), d.dot(v))))))
    caminho = [(c1, r1, fi + al + (math.tau - 2 * al) * k / n) for k in range(n + 1)] + [(c2, r2, fi - al + 2 * al * k / n) for k in range(n + 1)]
    linhas = []
    for c, r, a in caminho:
        o = u * math.cos(a) + v * math.sin(a)
        linhas.append([c + o * (r + 0.001) + w * (h - larg / 2), c + o * (r + esp) + w * (h - larg / 2), c + o * (r + esp) + w * (h + larg / 2), c + o * (r + 0.001) + w * (h + larg / 2)])
    return p.laco(linhas, cor, em=em)


def engrenagem(p, c, r, dentes, larg, cor, eixo='z', giro=0.0, raios=5, cubo=None, alto=None, em='k'):
    alto, m, passo = alto or math.tau * r / dentes * 0.55, larg / 2, math.tau / dentes
    ri, linhas = max(r * 0.74, r - alto * 2.6), []
    for q in range(dentes):
        for f, sai in ((0.02, 0), (0.24, 1), (0.52, 1), (0.74, 0)):
            a = passo * (q + f) + giro
            linhas.append([ponto_eixo(c, eixo, a, ra, h) for ra, h in ((ri, -m), (r - alto * 0.5 + alto * sai, -m), (r - alto * 0.5 + alto * sai, m), (ri, m))])
    p.laco(linhas, cor, em=em)
    cubo = cubo or r * 0.24
    torneado(p, [(cubo, -m * 1.4), (cubo, m * 1.4)], cor, c, eixo, 12, em=em)
    for q in range(raios):
        a = math.tau * q / raios + giro
        i, f = ponto_eixo(c, eixo, a, cubo * 0.7), ponto_eixo(c, eixo, a, ri + 0.004)
        u, v = ponto_eixo((0, 0, 0), eixo, a + math.pi / 2, 1.0), planos[eixo][2]
        p.aneis([[o + u * su * r * l + v * sv * m * 0.6 for su, sv in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for o, l in ((i, 0.09), (f, 0.06))], cor, (False, False), em=em)


def mancal(p, c, eixo, r=0.05, cor='MetalDark', base=0.0, larg=0.07, fixa='y'):
    x, y, z = c
    w = r * 2.6
    if eixo == 'z': caixas, eixos = (x - w, y - r * 1.3 - base, z - larg / 2, x + w, y - r * 0.9, z + larg / 2), ((x - w * 0.75, z), (x + w * 0.75, z))
    else: caixas, eixos = (x - larg / 2, y - r * 1.3 - base, z - w, x + larg / 2, y - r * 0.9, z + w), ((x, z - w * 0.75), (x, z + w * 0.75))
    chanfro(p, *caixas, cor)
    torneado(p, [(r * 1.25, -larg * 0.5), (r * 1.35, -larg * 0.35), (r * 1.35, larg * 0.35), (r * 1.25, larg * 0.5)], cor, c, eixo, 12)
    for a, b in eixos: parafuso(p, (a, y - r * 0.9, b), 'y', 0.011, 0.014, 'SteelGrayLight')


def manopla(p, c, r, eixo='z', cor='Red', g=None, raios=4, em='k', cubo=0.02):
    g = g or r * 0.1
    p.cano([ponto_eixo(c, eixo, math.tau * q / 18, r) for q in range(18)], g, cor, 7, fechado=True, em=em)
    for q in range(raios): p.cano([ponto_eixo(c, eixo, math.tau * q / raios + 0.3, cubo * 0.5), ponto_eixo(c, eixo, math.tau * q / raios + 0.3, r)], g * 0.75, cor, 6, em=em, tampas=(False, False))
    torneado(p, [(cubo, -g * 1.3), (cubo * 1.15, 0), (cubo, g * 1.3)], cor, c, eixo, 10, em=em)


def lenho(p, a, c, r, casca='BarkLight', r1=None, lados=12, seed=1, em='k', nos=2, aneisCor=('LogEnd', 'LogLight', 'LogEnd'), trechos=4, torto=0.03, escura=None):
    rng = random.Random(seed)
    a, c = Vector(a), Vector(c)
    d = (c - a).normalized()
    L, r1 = (c - a).length, r1 or r * 0.92
    u = d.cross(Vector((0, 1, 0)) if abs(d.y) < 0.9 else Vector((1, 0, 0))).normalized()
    v = d.cross(u)
    sulco = [1 + (0.045 if k % 2 else -0.045) + rng.uniform(-0.03, 0.03) for k in range(lados)]
    vai = (rng.uniform(-1, 1) * r * torto * 4, rng.uniform(-1, 1) * r * torto * 4)
    escuros = {'BarkLight': 'DesertVarnish', 'BarkDark': 'RootDark', 'BarkGray': 'AshBark', 'TreantBark': 'BarkDark', 'LogLight': 'BarkLight'}
    escura = escura or escuros.get(casca, casca)
    faixa = [rng.random() < 0.36 for _ in range(lados)]
    sorte = [faixa[q % lados] != (rng.random() < 0.12) for q in range(lados * trechos)]
    anel = lambda o, rr, sul=1.0: [o + (u * math.cos(math.tau * k / lados) + v * math.sin(math.tau * k / lados)) * rr * (1 + (sulco[k] - 1) * sul) for k in range(lados)]
    linhas = []
    for q in range(trechos + 1):
        t = q / trechos
        o = a + d * L * t + (u * vai[0] + v * vai[1]) * math.sin(math.pi * t)
        linhas.append(anel(o, (r + (r1 - r) * t) * (1 + rng.uniform(-0.02, 0.02)) * 0.97))
    p.aneis(linhas, lambda i, k: escura if sorte[(i * lados + k) % len(sorte)] else casca, (False, False), em=em)
    for s, o, rr in ((-1, a, r * 0.97), (1, c, r1 * 0.97)):
        faixas_ = ((1.0, 0.0), (0.88, 0.005), (0.6, 0.007), (0.58, 0.012), (0.28, 0.013), (0.05, 0.014))
        rings = [anel(o + d * s * h, rr * f, 1.0 if f == 1.0 else 0.3) for f, h in faixas_]
        cor = lambda i, k: (escura, aneisCor[0], aneisCor[1], aneisCor[1], aneisCor[2])[min(4, i)]
        p.camada(em).rings(rings if s > 0 else [q[::-1] for q in rings], cor, (False, True))
    for q in range(nos):
        t, g = rng.uniform(0.15, 0.85), rng.uniform(0, math.tau)
        w = u * math.cos(g) + v * math.sin(g)
        o = a + d * L * t + (u * vai[0] + v * vai[1]) * math.sin(math.pi * t) + w * r * 0.88
        p.cano([o, o + w * r * 0.2], [r * 0.24, r * 0.17], casca, 6, em=em, tampas=(False, False))
        p.cano([o + w * r * 0.17, o + w * r * 0.205], r * 0.16, aneisCor[0], 6, em=em, tampas=(False, True))


def lancil(rng, cores): return cores[rng.randrange(len(cores))]


def saca(p, c, w, h, d, cor='Canvas', giro=0, costura='Rope', em='k', orelha=True, tomba=(0, 0), seed=1, texto=None, tinta='PineDark'):
    rng, n = random.Random(seed), 14
    ruga = [1 + rng.uniform(-0.035, 0.035) for _ in range(n)]
    def secao(t):
        cheio = max(0.0, 1 - abs(t) ** 4.2) ** 0.5
        larg, alto = d / 2 * (0.93 + 0.07 * cheio), h / 2 * max(0.07, cheio)
        saida = []
        for k in range(n):
            a = math.tau * (k + 0.5) / n
            co, si, e = math.cos(a), math.sin(a), 0.62
            saida.append((t * w / 2, math.copysign(abs(si) ** e, si) * alto * (1 + (ruga[k] - 1) * cheio), math.copysign(abs(co) ** e, co) * larg * (1 + (ruga[(k + 3) % n] - 1) * cheio)))
        return saida
    with p.frame(*c, giro, *tomba):
        p.aneis([secao(t) for t in (-1.0, -0.95, -0.87, -0.7, -0.35, 0.0, 0.35, 0.7, 0.87, 0.95, 1.0)], cor, liso=True, em=em)
        for s in (-1, 1):
            p.cano([(s * (w / 2 - 0.012), h * 0.045, d * 0.44 * t) for t in (-1, 1)], 0.006, costura, 4, em='d')
            if orelha:
                for t in (-1, 1): p.cano([(s * w * 0.46, 0, t * d * 0.4), (s * w * 0.515, 0.008, t * d * 0.5)], [h * 0.13, h * 0.05], cor, 6, em=em)
        if texto: p.texto(texto, (0, 0.0, d / 2 * 1.008 + 0.002), h * 0.36, tinta, em='d')


def sacoEmPe(p, c, r, h, cor='Canvas', no='Rope', giro=0, em='k', aberto=None, lados=14, seed=1):
    rng = random.Random(seed)
    prega = [1 + (0.03 if k % 2 else -0.03) + rng.uniform(-0.02, 0.02) for k in range(lados)]
    def anel(y, rr, sul=1.0, ov=0.86):
        saida = []
        for k in range(lados):
            a = math.tau * k / lados
            q = rr * (1 + (prega[k] - 1) * sul)
            quad = 1 + 0.07 * (1 - abs(math.cos(2 * a))) * (1 if y < h * 0.4 else 0.3)
            saida.append((math.cos(a) * q * quad, y, math.sin(a) * q * ov * quad))
        return saida
    with p.frame(*c, giro):
        if aberto:
            perfil = [(0.0, 0.86), (0.05, 0.98), (0.3, 1.04), (0.62, 0.98), (0.82, 0.92), (0.9, 0.98), (0.88, 1.08), (0.95, 1.12), (1.0, 1.06), (0.98, 0.94), (0.86, 0.84)]
            p.aneis([anel(h * t, r * q, 1.0 if t < 0.8 else 1.6) for t, q in perfil], cor, (True, False), True, em)
            p.aneis([anel(h * t, r * q, 0.4) for t, q in ((0.86, 0.87), (0.92, 0.62), (0.97, 0.3), (0.985, 0.03))], aberto, (False, True), True, em)
            for q in range(14):
                a, t = rng.uniform(0, math.tau), rng.uniform(0.1, 0.75)
                p.bola((math.cos(a) * r * t, h * (0.985 - 0.09 * t), math.sin(a) * r * t * 0.86), r * 0.055, aberto, 0, em='d')
        else:
            perfil = [(0.0, 0.84), (0.05, 0.98), (0.28, 1.05), (0.55, 0.98), (0.72, 0.74), (0.8, 0.42), (0.835, 0.3), (0.87, 0.3), (0.92, 0.46), (0.99, 0.62), (1.0, 0.58), (0.95, 0.3)]
            p.aneis([anel(h * t, r * q, 1.0 if t < 0.6 else 4.5) for t, q in perfil], cor, (True, True), True, em)
            p.cano([(math.cos(math.tau * k / 12) * r * 0.315, h * 0.852, math.sin(math.tau * k / 12) * r * 0.27) for k in range(12)], r * 0.055, no, 5, fechado=True, em=em)
            p.cano([(0, h * 0.852, r * 0.27), (r * 0.12, h * 0.82, r * 0.42), (r * 0.14, h * 0.7, r * 0.68)], r * 0.035, no, 5, em='d')


def monte(p, w, d, h, cor, graos, rng, n=22, m=8, quantos=40, y=0.0, grao=(0.05, 0.03, 0.04), forma=1.25, sorte=0.0, em='k', bolinha=False):
    fase = [rng.uniform(0, math.tau) for _ in range(4)]
    borda = lambda a: 1 - 0.05 + 0.05 * math.sin(3 * a + fase[0]) + 0.035 * math.sin(5 * a + fase[1])
    def ponto(a, t):
        s = t * borda(a)
        cume = ((1.0149 - math.sqrt(t * t + 0.03)) / 0.8417) ** forma * (1 + 0.05 * math.sin(4 * a + fase[2]) * t) + 0.02 * math.sin(7 * a + fase[3] + t * 6) * (1 - t) * t * 4
        return Vector((math.cos(a) * w / 2 * s, y + h * cume, math.sin(a) * d / 2 * s))
    raios = [1.0 - (q / m) ** 0.9 * 0.985 for q in range(m + 1)]
    tons = {}
    cores = (cor,) if isinstance(cor, str) else cor
    def tom(i, k):
        if (i, k) not in tons: tons[i, k] = cores[1 + rng.randrange(len(cores) - 1)] if len(cores) > 1 and rng.random() < sorte else cores[0]
        return tons[i, k]
    p.aneis([[ponto(math.tau * (k + 0.5 * (q % 2) * 0) / n, t) for k in range(n)] for q, t in enumerate(raios)], tom, (False, True), True, em)
    for q in range(quantos):
        a, t = rng.uniform(0, math.tau), rng.uniform(0.05, 0.98) ** 0.6
        o = ponto(a, t)
        if bolinha: p.bola((o.x, o.y + grao[1] * 0.2, o.z), tuple(g * 0.5 * rng.uniform(0.8, 1.2) for g in grao), graos[q % len(graos)], 0, em='d')
        else: p.caixa((o.x, o.y + grao[1] * 0.2, o.z), tuple(g * rng.uniform(0.7, 1.2) for g in grao), graos[q % len(graos)], rot=(rng.uniform(0, 180), rng.uniform(-30, 30), rng.uniform(-30, 30)), em='d')


class Casco:
    def __init__(self, L, W, H, popa=0.8, bico=0.5, lanca=0.3, pe=0.3, cheio=0.62, meio=0.42, afina=1.7, duplo=False, alca=0.12, poapa=0.06, corte=0.72, base=0.0):
        self.L, self.W, self.H, self.popa, self.bico, self.lanca, self.pe, self.cheio, self.meio, self.afina, self.duplo, self.alca, self.inclina, self.corte, self.base = L, W, H, popa, bico, lanca, pe, cheio, meio, afina, duplo, alca, poapa, corte, base

    def meia(self, t):
        if self.duplo: f = max(0.0, 1 - abs(2 * t - 1) ** 2.5) ** 0.75 * (1 - (1 - self.popa) * max(0, 0.5 - t))
        elif t < self.meio: f = self.popa + (1 - self.popa) * math.sin(t / self.meio * math.pi / 2)
        else: f = math.cos(((t - self.meio) / (1 - self.meio)) ** self.afina * math.pi / 2)
        return max(0.02, self.W / 2 * f)

    def borda(self, t): return self.H + self.bico * max(0.0, (t - 0.4) / 0.6) ** 2 + self.alca * max(0.0, (0.35 - t) / 0.35) ** 2

    def quilha(self, t):
        k = self.pe * max(0.0, (t - self.corte) / (1 - self.corte)) ** 2.2
        return self.base + k + (self.pe * max(0.0, (1 - self.corte - t) / (1 - self.corte)) ** 2.2 if self.duplo else 0.0)

    def lado(self, t, v):
        a = max(0.0, min(1.0, v)) * math.pi / 2
        e = self.cheio + 0.55 * max(0.0, (t - 0.55) / 0.45) ** 1.5 + (0.55 * max(0.0, (0.45 - t) / 0.45) ** 1.5 if self.duplo else 0.0)
        return self.meia(t) * math.sin(a) ** e, self.quilha(t) + (self.borda(t) - self.quilha(t)) * (1 - math.cos(a))

    def fundo(self, t, y):
        k, b = self.quilha(t), self.borda(t)
        x, _ = self.lado(t, math.acos(max(0.0, min(1.0, 1 - (y - k) / (b - k)))) / (math.pi / 2))
        return x

    def z(self, t, y):
        v = (y - self.borda(t)) / max(1e-6, self.borda(t) - self.quilha(t))
        saida = -self.L / 2 + self.L * t + self.lanca * v * max(0.0, (t - 0.55) / 0.45) ** 1.6
        if self.duplo: return saida - self.lanca * v * max(0.0, (0.45 - t) / 0.45) ** 1.6
        return saida - self.inclina * v * max(0.0, (0.3 - t) / 0.3)

    def t_de(self, z, y=None):
        t = max(0.0, min(1.0, (z + self.L / 2) / self.L))
        if y is not None:
            for _ in range(6): t = max(0.0, min(1.0, t + (z - self.z(t, y)) / self.L))
        return t

    def dentro(self, z, y, esp=0.05):
        t = self.t_de(z, y)
        x = self.fundo(t, y)
        return max(0.004, x - min(esp, self.meia(t) * 0.45))

    def ponto(self, t, v, s=1, sai=0.0):
        x, y = self.lado(t, v)
        x2, y2 = self.lado(t, min(1.0, v + 0.04))
        x1, y1 = self.lado(t, max(0.0, v - 0.04))
        n = Vector((y2 - y1, x1 - x2)).normalized() if (x2 - x1) ** 2 + (y2 - y1) ** 2 > 1e-10 else Vector((1, 0))
        x, y = x + n.x * sai, y + n.y * sai
        return Vector((s * x, y, self.z(t, y)))

    def tempos(self, n):
        if self.duplo: return [0.5 - 0.5 * math.cos(math.pi * q / n) if q % n else float(q > 0) for q in range(n + 1)]
        return [1 - (1 - q / n) ** 1.25 for q in range(n + 1)]

    def monta(self, p, cor, conves=0.15, n=16, tabuas=7, lapa=0.012, esp=0.05, dentro='WoodLight', chao=None, topo='WoodDark', em='k', v0=0.0):
        linhas, ts = [], self.tempos(n)
        cores = [cor(j) if callable(cor) else cor for j in range(tabuas)]
        for t in ts:
            w = self.meia(t)
            l, e, b = lapa * min(1.0, w / 0.22), min(esp, w * 0.45), self.borda(t)
            sobe = []
            for j in range(tabuas): sobe += [self.ponto(t, v0 + (1 - v0) * j / tabuas, 1, l), self.ponto(t, v0 + (1 - v0) * (j + 1) / tabuas, 1, 0)]
            c = min(max(conves, self.quilha(t) + 0.08), b - 0.02)
            interno = []
            for f in (1.0, 0.62, 0.3, 0.0):
                y = c + (b - c) * f
                interno.append(Vector((max(0.004, self.fundo(t, y) - e), y, self.z(t, y))))
            espelha_ = lambda lista: [Vector((-q.x, q.y, q.z)) for q in lista]
            linhas.append(espelha_(sobe)[::-1] + sobe + interno + espelha_(interno)[::-1])
        m, chao = tabuas * 2, chao or dentro
        def tinta(i, k):
            if k < m: return cores[(m - 1 - k) // 2]
            if k == m - 1 or k == m: return cores[0]
            if k < 2 * m - 1 + 0: return cores[(k - m) // 2]
            if k == 2 * m - 1: return topo
            if k == 2 * m + 3: return chao
            return dentro if k < 2 * m + 7 else topo
        p.aneis(linhas, tinta, em=em)
        return linhas

    def espelho(self, p, cor, esp=0.06, coroa=0.05, em='k', topo=None, n=9):
        lado = [self.ponto(0, q / (n - 1), 1, 0.012) for q in range(n)]
        z = lambda y: self.z(0, y)
        pol = [(q.x, q.y) for q in lado] + [(lado[-1].x * 0.5, lado[-1].y + coroa)] + [(-lado[-1].x * 0.5, lado[-1].y + coroa)] + [(-q.x, q.y) for q in lado[:0:-1]]
        p.aneis([[(x, y, z(y) + d) for x, y in pol] for d in (-esp, esp * 0.5)], cor, em=em)
        if topo: viga_curva(p, [(x, y + 0.012, z(y) - esp * 0.25) for x, y in ((lado[-1].x * 1.02, lado[-1].y), (lado[-1].x * 0.5, lado[-1].y + coroa), (-lado[-1].x * 0.5, lado[-1].y + coroa), (-lado[-1].x * 1.02, lado[-1].y))], esp * 1.9, 0.035, topo, em=em)

    def roda_proa(self, p, cor, w=0.07, h=0.1, t0=0.03, sobe=0.08, em='k', ferro=None):
        baixo = [(0, self.quilha(t) - h * 0.3, self.z(t, self.quilha(t))) for t in [t0 + (0.985 - t0) * q / 9 for q in range(10)]]
        if self.duplo: baixo = [(0, self.borda(0) + sobe - (self.borda(0) + sobe - self.quilha(0)) * q / 4, self.z(0, self.borda(0) + sobe - (self.borda(0) + sobe - self.quilha(0)) * q / 4) - 0.012) for q in range(4)] + [(0, self.quilha(t) - h * 0.3, self.z(t, self.quilha(t))) for t in [0.015 + 0.97 * q / 10 for q in range(11)]]
        frente = [(0, y, self.z(1, y) + 0.012) for y in [self.quilha(1) + (self.borda(1) + sobe - self.quilha(1)) * (q + 1) / 5 for q in range(5)]]
        viga_curva(p, baixo + frente, w, h, cor, lado=(1, 0, 0), em=em)
        if ferro: viga_curva(p, [(0, y, z + h * 0.52) for _, y, z in frente], w * 0.5, 0.014, ferro, lado=(1, 0, 0), em='d')

    def verdugo(self, p, cor, w=0.05, h=0.05, v=1.0, t0=0.0, t1=0.985, n=16, sai=0.0, em='k', sobe=0.0):
        for s in (-1, 1): viga_curva(p, [self.ponto(t, v, s, sai) + Vector((0, sobe, 0)) for t in [t0 + (t1 - t0) * (1 - (1 - q / n) ** 1.25) for q in range(n + 1)]], w, h, cor, em=em)

    def cavernas(self, p, ts, conves, cor='WoodDark', g=0.03, esp=0.05, em='k', ate=0.03):
        for t in ts:
            b, c = self.borda(t) - ate, max(conves, self.quilha(t) + 0.08)
            for s in (-1, 1): viga_curva(p, [(s * (self.fundo(t, y) - min(esp, self.meia(t) * 0.45) - g * 0.3), y, self.z(t, y)) for y in [b + (c - b) * f for f in (0, 0.3, 0.6, 0.85, 1.0)]], g, g, cor, lado=(0, 0, 1), em=em, tampas=(True, False))

    def banco(self, p, z, y, larg, cor='WoodLight', esp=0.035, base='WoodDark', casca=0.05, em='k', joelho=True):
        a, c = self.dentro(z - larg / 2, y, casca) + 0.006, self.dentro(z + larg / 2, y, casca) + 0.006
        za, zc = z - larg / 2, z + larg / 2
        p.aneis([[(-a, yy, za), (a, yy, za), (c, yy, zc), (-c, yy, zc)] for yy in (y, y + esp)], cor, em=em)
        if joelho:
            for s in (-1, 1):
                m = min(a, c) - 0.004
                pol = [(s * (m + 0.005), y - 0.002), (s * (m - 0.13), y - 0.002), (s * (self.dentro(z, y - 0.12, casca) + 0.004), y - 0.12)]
                p.prisma(pol, 'z', z - 0.018, z + 0.018, base, em=em)

    def texto(self, p, txt, s, z, y, h, cor, largura=None, sai=0.012, em='d'):
        k = p.camada(em)
        k.bm.verts.ensure_lookup_table()
        antes = len(k.bm.verts)
        p.texto(txt, (0, 0, 0), h, cor, em=em, largura=largura)
        k.bm.verts.ensure_lookup_table()
        inv = p.m.inverted()
        for v in list(k.bm.verts)[antes:]:
            q = inv @ v.co
            yy, zz = y + q.y, z - s * q.x
            v.co = p.m @ Vector((s * (self.fundo(self.t_de(zz, yy), yy) + sai), yy, zz))

    def tabuado(self, p, y, n, cores, t0=0.02, t1=0.95, esp=0.014, casca=0.05, m=10, folga=0.012, meia=1.0, em='k', borda_=0.004):
        ts = [t0 + (t1 - t0) * (1 - (1 - q / m) ** 1.7) for q in range(m + 1)]
        for j in range(n):
            u0, u1 = -1 + 2 * j / n, -1 + 2 * (j + 1) / n
            linhas = []
            for t in ts:
                w = min(self.dentro(self.z(t, y), y + esp, casca) - borda_, self.dentro(self.z(t, y), y, casca)) * meia
                f = min(folga / 2, w * 0.03)
                z = self.z(t, y)
                e = 0.0046 * (j % 3)
                linhas.append([(u0 * w + f, y - 0.004 - e, z), (u1 * w - f, y - 0.004 - e, z), (u1 * w - f, y + esp - e, z), (u0 * w + f, y + esp - e, z)])
            p.aneis(linhas, cores[j % len(cores)], em=em)


def cunho(kit, c, giro=0, s=1.0, cor='SteelGrayLight', volta=None):
    with kit.frame(*c, giro):
        kit.box((0, 0.008 * s, 0), (0.07 * s, 0.016 * s, 0.16 * s), cor, bevel=0.006 * s)
        for z in (-0.035, 0.035): kit.tube((0, 0.01 * s, z * s), (0, 0.055 * s, z * s), 0.014 * s, sides=8, color=cor)
        kit.path([(0, 0.075 * s, -0.13 * s), (0, 0.06 * s, -0.06 * s), (0, 0.06 * s, 0.06 * s), (0, 0.075 * s, 0.13 * s)], [0.009 * s, 0.015 * s, 0.015 * s, 0.009 * s], 7, cor)
        if volta:
            cordao(kit, [(0.02 * s, 0.03 * s, -0.09 * s), (0.045 * s, 0.03 * s, -0.045 * s), (-0.045 * s, 0.045 * s, 0.045 * s), (0, 0.04 * s, 0.095 * s), (0.045 * s, 0.05 * s, 0.045 * s), (-0.045 * s, 0.075 * s, -0.045 * s), (0, 0.05 * s, -0.095 * s), (0.045 * s, 0.04 * s, 0)], 0.014 * s, volta, suave=3)


amarracoes = {}


def amarracao(nome, *pontos): amarracoes[nome] = pontos


def ponto_barco(nome, x, y, z, yaw, qual=0, pitch=0, roll=0): return tuple(at(x, y, z, yaw, pitch, roll) @ Vector(amarracoes[nome][qual]))


def amarra(b, cabeco, barco, raio=0.115, altura=0.24, r=0.026, cai=0.35, voltas=3, quina=None, cor='Rope', chicote=True, agua=None, alca=False):
    k, c, fim = b.k, Vector(cabeco), Vector(barco)
    alvo = Vector(quina) if quina else fim
    d = Vector((alvo.x - c.x, 0, alvo.z - c.z)).normalized()
    lado = Vector((-d.z, 0, d.x))
    pega = c + Vector((0, altura, 0))
    a0 = math.atan2(lado.z, lado.x)
    n, alto = 12, r * 1.85
    helice = [pega + Vector((math.cos(a0 + math.tau * (q / n - voltas)) * (raio + r * 0.75), alto * (q / n - voltas), math.sin(a0 + math.tau * (q / n - voltas)) * (raio + r * 0.75))) for q in range(int(voltas * n) + 1)]
    solta = helice[-1]
    cordao(k, helice, r, cor, passo=r * 1.9, suave=2, lados=8)
    trechos = [solta] + ([Vector(quina) + Vector((0, r * 0.8, 0))] if quina else []) + [fim]
    for i, (p, q) in enumerate(zip(trechos, trechos[1:])):
        L = (q - p).length
        barriga = cai * (0.12 if quina and i == 0 else 1.0)
        if agua is not None:
            baixo = min(p.y, q.y) - barriga
            if baixo < agua + 0.08: barriga = max(0.02, min(p.y, q.y) - agua - 0.08)
        m = max(6, round(L / 0.35))
        cordao(k, [p.lerp(q, t / m) - Vector((0, 4 * barriga * (t / m) * (1 - t / m), 0)) for t in range(m + 1)], r, cor, passo=max(r * 4, 0.1), suave=2)
    if alca:
        w = (trechos[-2] - fim).normalized()
        u = w.cross(Vector((0, 1, 0))).normalized()
        cordao(k, [fim + w * 0.16, fim + w * 0.06 + u * 0.05, fim - w * 0.06, fim + w * 0.06 - u * 0.05, fim + w * 0.17], r * 0.9, cor, suave=4)
        for s in (0.15, 0.19): k.path([fim + w * s, fim + w * (s + 0.03)], r * 1.5, 7, 'DryBush')
    if chicote:
        q = helice[0]
        p0 = Vector((q.x - c.x, 0, q.z - c.z)).normalized()
        t = Vector((-p0.z, 0, p0.x))
        cordao(k, [q, q - t * 0.05 + p0 * 0.02 - Vector((0, 0.02, 0)), q - t * 0.1 + p0 * 0.07 - Vector((0, (q.y - c.y) * 0.6, 0)), Vector((q.x, c.y + r, q.z)) - t * 0.13 + p0 * 0.13, Vector((q.x, c.y + r, q.z)) - t * 0.02 + p0 * 0.24, Vector((q.x, c.y + r, q.z)) + t * 0.14 + p0 * 0.2], r, cor, passo=r * 3, suave=4)


def remo(p, a, c, cor='LogLight', pa='ClothRed', punho='WoodDark', r=0.02, em='k', larg=0.075, giro=0.0):
    a, c = Vector(a), Vector(c)
    d, L = (c - a).normalized(), (c - a).length
    u = Vector((d.z, 0, -d.x)).normalized()
    u = u * math.cos(math.radians(giro)) + d.cross(u) * math.sin(math.radians(giro))
    v = d.cross(u)
    p.cano([a, a + d * 0.11], r * 0.8, punho, 7, em=em)
    p.cano([a + d * 0.1, a + d * 0.12, a + d * L * 0.4, a + d * L * 0.74], [r * 0.9, r * 1.15, r * 1.15, r * 0.9], cor, 8, em=em)
    p.cano([a + d * L * 0.36, a + d * L * 0.44], r * 1.4, 'Leather', 8, em=em)
    perfil = ((0.7, 0.016, 0.016), (0.76, larg * 0.55, 0.012), (0.84, larg * 0.95, 0.009), (0.94, larg, 0.007), (1.0, larg * 0.8, 0.005))
    p.aneis([[a + d * L * t - u * w, a + d * L * t - v * e, a + d * L * t + u * w, a + d * L * t + v * e] for t, w, e in perfil], lambda i, k: cor if i == 0 else pa, em=em)


def forqueta(p, x, y, z, s, cor='Brass'):
    chanfro(p, x - 0.03, y - 0.03, z - 0.06, x + 0.03, y + 0.008, z + 0.06, 'WoodDark')
    p.cano([(x, y, z), (x, y + 0.045, z)], 0.011, cor, 7)
    p.cano([(x, y + 0.13, z - 0.045), (x, y + 0.075, z - 0.042), (x, y + 0.045, z), (x, y + 0.075, z + 0.042), (x, y + 0.13, z + 0.045)], 0.01, cor, 6)


def balde(p, x, y, z, r, h, cor, aro='MetalDark', alca=True, agua=None, em='k'):
    torneado(p, [(r * 0.8, 0), (r * 0.98, h * 0.94), (r * 1.06, h * 0.95), (r * 1.06, h), (r * 0.93, h), (r * 0.76, h * 0.12), (0.01, h * 0.11)], cor, (x, y, z), 'y', 14, (True, False), em, True)
    if agua: torneado(p, [(r * 0.9, h * 0.74), (0.01, h * 0.745)], agua, (x, y, z), 'y', 14, (False, False), em)
    if alca: p.cano([(x - r * 1.06, y + h * 0.88, z), (x - r * 1.0, y + h * 0.72, z + r * 0.75), (x, y + h * 0.62, z + r * 1.22), (x + r * 1.0, y + h * 0.72, z + r * 0.75), (x + r * 1.06, y + h * 0.88, z)], 0.006, aro, 5, em='d')


def argola_proa(p, y, z, r=0.032, cor='SteelGrayLight'):
    torneado(p, [(0.028, -0.03), (0.028, 0.004)], cor, (0, y, z), 'z', 10)
    p.cano([(0, y + math.sin(math.tau * q / 10) * 0.02, z + 0.016 + math.cos(math.tau * q / 10) * 0.02) for q in range(10)], 0.008, cor, 6, fechado=True)
    p.cano([(math.cos(math.tau * q / 14) * r, y - r + 0.006 + math.sin(math.tau * q / 14) * r, z + 0.022) for q in range(14)], 0.007, cor, 6, fechado=True)


def janela(p, w, h, vidro='CharLens', moldura='WoodDark', g=0.05, sai=0.035, brilho='VisorGlass', em='k'):
    for x0, y0, x1, y1 in ((-w / 2 - g, -h / 2 - g, w / 2 + g, -h / 2), (-w / 2 - g, h / 2, w / 2 + g, h / 2 + g), (-w / 2 - g, -h / 2, -w / 2, h / 2), (w / 2, -h / 2, w / 2 + g, h / 2)): chanfro(p, x0, y0, -0.01, x1, y1, sai, moldura, 0.007, em)
    p.bloco(-w / 2, -h / 2, -0.005, w / 2, h / 2, sai * 0.35, vidro, em=em)
    e = min(w, h) * 0.2
    for d, l in ((-0.12, 1.0), (0.2, 0.4)): p.prisma([(w * d - e * 0.8, -h * 0.42), (w * d - e * 0.8 + e * l, -h * 0.42), (w * d + e * 0.8 + e * l, h * 0.42), (w * d + e * 0.8, h * 0.42)], 'z', sai * 0.35, sai * 0.35 + 0.007, brilho, em='d')


def vigia(p, c, eixo, r, aro='Brass', lado=1, em='k'):
    torneado(p, [(r, 0), (r * 1.28, lado * 0.004), (r * 1.28, lado * 0.02), (r, lado * 0.03), (r * 0.98, lado * 0.012)] if lado > 0 else [(r * 0.98, -0.012), (r, -0.03), (r * 1.28, -0.02), (r * 1.28, -0.004), (r, 0)], aro, c, eixo, 16, (False, False), em)
    torneado(p, [(r, 0), (r, lado * 0.01)] if lado > 0 else [(r, -0.01), (r, 0)], 'CharLens', c, eixo, 16, (lado < 0, lado > 0), em)
    for q in range(6): parafuso(p, ponto_eixo(c, eixo, math.tau * q / 6, r * 1.14, lado * 0.022), eixo, 0.007, 0.007, 'BrassDark', 'd', lado)


def cabine(p, w, z0, z1, y0, y1, parede, barra, teto, moldura='WoodDark', inclina=0.2, janelas=3, porta=True):
    ym = y0 + (y1 - y0) * 0.48
    p.prisma([(z0, y0), (z1, y0), (z1, ym), (z1 - inclina, y1), (z0, y1)], 'x', -w, w, parede)
    p.prisma([(z0 - 0.012, y0 - 0.006), (z1 + 0.012, y0 - 0.006), (z1 + 0.012, y0 + 0.24), (z0 - 0.012, y0 + 0.24)], 'x', -w - 0.012, w + 0.012, barra)
    viga_curva(p, [(-w - 0.01, ym - 0.03, z0), (-w - 0.01, ym - 0.03, z1 + 0.015), (w + 0.01, ym - 0.03, z1 + 0.015), (w + 0.01, ym - 0.03, z0)], 0.035, 0.05, moldura)
    for s in (-1, 1):
        for z in (z0, z1): chanfro(p, s * w - 0.035, y0, z - 0.035, s * w + 0.035, ym if z == z1 else y1, z + 0.035, moldura)
        barrote(p, (s * w, ym, z1), (s * w, y1, z1 - inclina), 0.07, 0.07, moldura)
    alto, larg = (y1 - ym) * 0.62, (2 * w - 0.12) / janelas
    giro = math.degrees(math.atan2(inclina, y1 - ym))
    for q in range(janelas):
        with p.frame(-w + 0.06 + larg * (q + 0.5), (ym + y1) / 2 + 0.01, z1 - inclina / 2 + 0.002, 0, -giro): janela(p, larg - 0.13, alto, moldura=moldura)
    lado = (z1 - z0 - inclina)
    for s in (-1, 1):
        n = 2 if lado > 1.5 else 1
        for q in range(n):
            with p.frame(s * w, (ym + y1) / 2 + 0.01, z0 + 0.1 + (lado - 0.05) * (q + 0.5) / n, s * 90): janela(p, (lado - 0.1) / n - 0.17, alto, moldura=moldura)
    if porta:
        with p.frame(0, y0, z0, 180):
            chanfro(p, -0.42, 0.02, -0.01, 0.42, 1.8, 0.035, moldura)
            chanfro(p, -0.35, 0.08, 0.02, 0.35, 1.73, 0.05, 'WoodLight')
            for x in (-0.175, 0.175): chanfro(p, x - 0.14, 0.16, 0.04, x + 0.14, 0.86, 0.06, 'PlankLight')
            vigia(p, (0, 1.3, 0.05), 'z', 0.15)
            for y in (0.35, 1.45): p.cano([(-0.355, y - 0.06, 0.055), (-0.355, y + 0.06, 0.055)], 0.013, 'Brass', 7)
            p.cano([(0.28, 0.92, 0.045), (0.28, 0.92, 0.09), (0.18, 0.92, 0.095)], 0.011, 'Brass', 7)
    aba, linhas = 0.15, []
    for z, f in ((z0 - 0.22, 0.0), (z0 - 0.19, 1.0), (z1 + 0.06, 1.0), (z1 + 0.09, 0.0)):
        wx = w + aba - 0.03 * (1 - f)
        linhas.append([(-wx, y1 - 0.012, z), (wx, y1 - 0.012, z), (wx, y1 + 0.03 + 0.025 * f, z)] + [(wx * math.cos(math.pi * (0.1 + 0.8 * k / 6)) / math.cos(math.pi * 0.1), y1 + 0.03 + 0.025 * f + 0.09 * math.sin(math.pi * k / 6), z) for k in range(1, 6)] + [(-wx, y1 + 0.03 + 0.025 * f, z)])
    p.aneis(linhas, lambda i, k: moldura if k in (0,) else teto)
    return y1 + 0.13


def defensa(p, x, y, z, topo, s, r=0.21, corda_='Rope'):
    torneado(p, [(r * 0.52, -0.075), (r * 0.82, -0.09), (r * 0.98, -0.055), (r, 0), (r * 0.98, 0.055), (r * 0.82, 0.09), (r * 0.52, 0.075), (r * 0.46, 0.0), (r * 0.52, -0.075)], 'Rubber', (x, y, z), 'x', 14, (False, False), liso=True)
    for q in range(9): p.caixa(tuple(ponto_eixo((x, y, z), 'x', math.tau * q / 9, r * 0.99)), (0.08, 0.02, 0.04), 'WolfDark', rot=(0, math.degrees(math.tau * q / 9), 0), em='d')
    p.cano([(topo[0] - s * 0.05, topo[1] + 0.03, z), (topo[0] + s * 0.02, topo[1] + 0.035, z), (x, topo[1] - 0.1, z), (x, y + r * 0.8, z), (x - s * 0.02, y + r * 0.42, z)], 0.012, corda_, 6, 0.03, em='d')


def ancorote(p, s=1.0, cor='MetalDark', em='k'):
    p.cano([(0, 0, 0), (0, 0.62 * s, 0)], [0.03 * s, 0.022 * s], cor, 8, em=em)
    arco = [(math.sin(math.radians(a)) * 0.27 * s, 0.27 * s - math.cos(math.radians(a)) * 0.27 * s, 0) for a in range(-70, 71, 20)]
    p.cano(arco, [0.012 * s, 0.022 * s, 0.028 * s, 0.032 * s, 0.032 * s, 0.028 * s, 0.022 * s, 0.012 * s], cor, 8, em=em)
    for q in (-1, 1): p.prisma([(q * 0.18 * s, 0.13 * s), (q * 0.3 * s, 0.13 * s), (q * 0.262 * s, 0.27 * s)], 'z', -0.05 * s, 0.05 * s, cor, em=em)
    p.cano([(0, 0.52 * s, -0.2 * s), (0, 0.52 * s, 0.2 * s)], 0.018 * s, cor, 7, em=em)
    p.cano([(math.cos(math.tau * q / 12) * 0.05 * s, 0.665 * s + math.sin(math.tau * q / 12) * 0.05 * s, 0) for q in range(12)], 0.011 * s, cor, 6, em=em, fechado=True)


def corrente(p, pts, elo=0.05, g=0.009, cor='MetalDark', em='d', suave=5):
    pts = repassa(curvado(pts, suave), elo * 1.35)
    for i, (a, c) in enumerate(zip(pts, pts[1:])):
        d = (c - a).normalized()
        u = d.cross(Vector((0, 1, 0)) if abs(d.y) < 0.9 else Vector((1, 0, 0))).normalized()
        if i % 2: u = d.cross(u)
        m, l, w = (a + c) / 2, elo * 0.95, elo * 0.36
        p.cano([m + d * x * l + u * y * w for x, y in ((-0.75, 0.75), (-0.95, 0), (-0.75, -0.75), (0.75, -0.75), (0.95, 0), (0.75, 0.75))], g, cor, 4, em=em, fechado=True)


def peixinho(p, c, comp, cor='SteelGrayLight', barriga='EyeWhite', giro=0, tomba=(0, 0), em='d', gordo=0.13):
    h, w = comp * gordo, comp * gordo * 0.55
    with p.frame(*c, giro, *tomba):
        perfil = ((-0.5, 0.1), (-0.42, 0.55), (-0.28, 0.92), (-0.1, 1.0), (0.12, 0.78), (0.3, 0.36), (0.38, 0.22))
        p.aneis([[(math.cos(math.tau * (k + 0.5) / 8) * w * f, math.sin(math.tau * (k + 0.5) / 8) * h * f, comp * z) for k in range(8)] for z, f in perfil], lambda i, k: cor if k < 4 else barriga, liso=True, em=em)
        p.prisma([(comp * 0.36, h * 0.2), (comp * 0.5, h * 1.0), (comp * 0.455, 0), (comp * 0.5, -h * 1.0), (comp * 0.36, -h * 0.2)], 'x', -0.004, 0.004, cor, em=em)
        p.prisma([(-comp * 0.16, h * 0.9), (-comp * 0.04, h * 1.5), (comp * 0.13, h * 0.7)], 'x', -0.003, 0.003, cor, em=em)
        for s in (-1, 1): p.bola((s * w * 0.62, h * 0.25, -comp * 0.38), h * 0.13, 'EyeBlack', 0, em=em)


def caixa_peixe(p, x, y, z, giro, cor, rng, w=0.62, h=0.24, d=0.4, cheia=5, gelo='GlacierIce', em='k'):
    with p.frame(x, y, z, giro):
        fora = lambda yy, e: [(-w / 2 - e, yy, -d / 2 - e), (w / 2 + e, yy, -d / 2 - e), (w / 2 + e, yy, d / 2 + e), (-w / 2 - e, yy, d / 2 + e)]
        p.aneis([fora(0, -0.025), fora(h * 0.86, -0.004), fora(h * 0.86, 0.012), fora(h, 0.012), fora(h, -0.02), fora(0.03, -0.045)], cor, (True, True), em=em)
        for s in (-1, 1):
            p.bloco(-w * 0.14, h * 0.52, s * (d / 2 - 0.012) - 0.004, w * 0.14, h * 0.68, s * (d / 2 - 0.012) + 0.004, 'DrillIron', em='d')
            for q in (-1, 1): p.bloco(q * w * 0.36 - 0.012, 0.02, s * (d / 2 - 0.008) - 0.01, q * w * 0.36 + 0.012, h * 0.86, s * (d / 2 - 0.008) + 0.01, cor, em='d')
        if cheia:
            p.aneis([fora(h * 0.55, -0.034), fora(h * 0.66, -0.036), fora(h * 0.72, -0.1)], gelo, (False, True), em=em)
            for q in range(cheia): peixinho(p, (rng.uniform(-0.03, 0.03), h * 0.78 + 0.018 * (q % 2), -d * 0.36 + d * 0.72 * q / max(1, cheia - 1)), w * 0.82, ('SteelGrayLight', 'Denim', 'MangeSkin')[q % 3], giro=90 + 180 * (q % 2) + rng.uniform(-6, 6), tomba=(0, 78))


def traineira(p, rng, c, cor, faixa, fundo, casa, deck, cab, mastroZ, alturaMastro, guinchoZ, cargaZ, nome, letra='EyeWhite', trans=0.0):
    c.monta(p, lambda j: (fundo, fundo, fundo, 'EyeWhite', cor, cor, cor, faixa)[j], deck - 0.02, 20, 8, 0.02, 0.07, casa, 'WoodDark')
    c.espelho(p, cor, 0.08, 0.06, topo='WoodDark')
    c.roda_proa(p, 'WoodDark', 0.1, 0.14, t0=0.06, sobe=0.14, ferro='SteelGrayDark')
    c.verdugo(p, 'WoodDark', 0.13, 0.05, sobe=0.02, sai=-0.02)
    c.verdugo(p, 'WoodDark', 0.05, 0.06, v=0.87, sai=0.03)
    c.tabuado(p, deck, 11, ('PlankLight', 'WoodLight', 'PlankLight', 'LogLight'), 0.015, 0.93, 0.018, 0.07, 12, 0.014)
    c.cavernas(p, [0.1 + q * 0.1 for q in range(9)], deck, 'WoodDark', 0.05, 0.07)
    topo = deck + 0.018
    for s in (-1, 1):
        for q in range(5):
            t = 0.16 + q * 0.12
            a = c.ponto(t, c_v(c, t, deck + 0.06), s, 0.012)
            p.caixa(tuple(a), (0.02, 0.05, 0.2), 'DrillIron', em='d')
    zc0, zc1, wc, altoC = cab
    teto = cabine(p, wc, zc0, zc1, topo - 0.01, topo + altoC, 'EyeWhite', cor, cor)
    zt = (zc0 + zc1) / 2
    for s in (-1, 1):
        p.cano([(s * (wc - 0.02), teto - 0.08, zc0 + 0.05), (s * (wc - 0.02), teto + 0.17, zc0 + 0.1), (s * (wc - 0.02), teto + 0.17, zc1 - 0.35), (s * (wc - 0.02), teto - 0.08, zc1 - 0.3)], 0.017, 'SteelGrayLight', 7, 0.07)
        p.cano([(s * (wc - 0.02), teto - 0.08, zt - 0.05), (s * (wc - 0.02), teto + 0.17, zt - 0.05)], 0.014, 'SteelGrayLight', 6)
        chanfro(p, s * (wc + 0.03) - 0.02, teto - 0.09, zc1 - 0.42, s * (wc + 0.03) + 0.02, teto + 0.1, zc1 - 0.12, 'WoodDark')
        torneado(p, [(0.035, 0), (0.045, 0.02), (0.045, 0.1), (0.03, 0.125)], 'LightBladeRed' if s < 0 else 'LightBladeGreen', (s * (wc + 0.075), teto - 0.04, zc1 - 0.27), 'y', 10, em='g')
        chanfro(p, s * (wc + 0.075) - 0.05, teto - 0.065, zc1 - 0.32, s * (wc + 0.075) + 0.05, teto - 0.04, zc1 - 0.22, 'MetalDark')
    torneado(p, [(0.04, 0), (0.035, 0.12), (0.21, 0.14), (0.24, 0.17), (0.24, 0.24), (0.16, 0.3), (0.01, 0.31)], 'EyeWhite', (0, teto - 0.02, zt - 0.2), 'y', 18, liso=True)
    p.cano([(-0.34, teto - 0.03, zc1 - 0.35), (-0.34, teto + 0.12, zc1 - 0.35)], 0.018, 'MetalDark', 7)
    torneado(p, [(0.05, -0.1), (0.09, -0.06), (0.11, 0.06), (0.1, 0.07)], 'MetalDark', (-0.34, teto + 0.16, zc1 - 0.32), 'z', 12, liso=True)
    torneado(p, [(0.09, 0.066), (0.02, 0.078)], 'Flash', (-0.34, teto + 0.16, zc1 - 0.32), 'z', 12, (False, True), em='g')
    p.cano([(wc * 0.62, topo + altoC * 0.55, zc0 - 0.05), (wc * 0.62, teto + 0.45, zc0 - 0.05)], 0.055, 'MetalDark', 10)
    p.cano([(wc * 0.62, teto + 0.44, zc0 - 0.05), (wc * 0.62, teto + 0.6, zc0 - 0.07), (wc * 0.62, teto + 0.64, zc0 - 0.2)], 0.066, 'Rust', 10)
    for y in (topo + altoC * 0.6, topo + altoC * 0.9): p.bloco(wc * 0.62 - 0.08, y, zc0 - 0.12, wc * 0.62 + 0.08, y + 0.035, zc0 + 0.01, 'SteelGrayDark')
    with p.frame(-wc - 0.012, topo + 0.52, zc0 + 0.36, -90): boiaSalva(p, 0.24, 0.05)
    M = Vector((0, topo - 0.01, mastroZ))
    alto = Vector((0, alturaMastro - 0.14, mastroZ - 0.06))
    base = teto - 0.03 if zc0 - 0.1 < mastroZ < zc1 else topo
    M.y = base
    chanfro(p, -0.13, base - 0.01, mastroZ - 0.13, 0.13, base + 0.1, mastroZ + 0.13, 'WoodDark', 0.015)
    p.cano([M, alto], [0.068, 0.04], 'LogLight', 12)
    for t in (0.35, 0.68): p.cano([M.lerp(alto, t), M.lerp(alto, t + 0.018)], 0.066, 'SteelGrayDark', 12)
    torneado(p, [(0.03, 0), (0.052, 0.02), (0.052, 0.1), (0.02, 0.135)], 'HotSpark', tuple(alto), 'y', 12, em='g')
    atras = -1 if cargaZ < mastroZ else 1
    pe = M.lerp(alto, 0.06) + Vector((0, 0, atras * 0.07))
    alcance = min(3.3, abs(cargaZ - mastroZ) + 0.1)
    ponta = Vector((0, min(alturaMastro - 0.9, pe.y + 1.45), mastroZ + atras * alcance))
    p.cano([pe, ponta], [0.05, 0.034], 'LogLight', 10)
    p.cano([pe + Vector((-0.07, 0, 0)), pe + Vector((0.07, 0, 0))], 0.03, 'SteelGrayDark', 8)
    no = M.lerp(alto, 0.95)
    p.cano([no, ponta], 0.011, 'DrillIron', 5, em='d')
    def talha(o, cor2='WoodDark'):
        torneado(p, [(0.045, -0.028), (0.06, -0.02), (0.06, 0.02), (0.045, 0.028)], cor2, tuple(o), 'x', 12)
        p.cano([(o.x, o.y + 0.05, o.z), (o.x, o.y + 0.12, o.z)], 0.012, 'SteelGrayDark', 6)
    talha(ponta - Vector((0, 0.13, 0)))
    baixo = Vector((0, topo + 0.95, ponta.z))
    for x in (-0.03, 0.03): p.cano([(x, ponta.y - 0.13, ponta.z), (x, baixo.y + 0.06, baixo.z)], 0.009, 'Rope', 5, em='d')
    talha(baixo)
    p.cano([(0, baixo.y - 0.04, baixo.z), (0, baixo.y - 0.12, baixo.z), (0, baixo.y - 0.17, baixo.z + 0.045), (0, baixo.y - 0.13, baixo.z + 0.085)], [0.014, 0.014, 0.012, 0.006], 'SteelGrayLight', 7)
    tb, tp = c.t_de(mastroZ - 0.5), 0.985
    for s in (-1, 1):
        f = c.ponto(tb, 1.0, s, -0.06) + Vector((0, 0.05, 0))
        chanfro(p, f.x - 0.03, f.y - 0.03, f.z - 0.04, f.x + 0.03, f.y + 0.03, f.z + 0.04, 'SteelGrayDark')
        g = f.lerp(no, 0.07)
        p.cano([f, g], 0.017, 'SteelGrayLight', 6)
        p.cano([g, no], 0.011, 'DrillIron', 5, em='d')
    if mastroZ > zc1 or teto + 0.4 < alturaMastro:
        f = Vector((0, c.borda(tp) + 0.1, c.z(1, c.borda(1)) - 0.02))
        p.cano([f, no], 0.011, 'DrillIron', 5, em='d')
    z = guinchoZ
    for s in (-1, 1): p.prisma([(z - 0.3, topo - 0.005), (z + 0.3, topo - 0.005), (z + 0.1, topo + 0.55), (z - 0.1, topo + 0.55)], 'x', s * 0.56 - 0.035, s * 0.56 + 0.035, cor)
    eixo_de(p, (0, topo + 0.45, z), 'x', 0.04, -0.78, 0.78)
    torneado(p, [(0.12, -0.5), (0.33, -0.495), (0.33, -0.455), (0.13, -0.45), (0.13, 0.45), (0.33, 0.455), (0.33, 0.495), (0.12, 0.5)], 'MetalPlateDark', (0, topo + 0.45, z), 'x', 18)
    torneado(p, [(0.14, -0.44), (0.24, -0.4), (0.21, -0.27), (0.26, -0.12), (0.22, 0.03), (0.26, 0.18), (0.22, 0.3), (0.24, 0.41), (0.14, 0.44)], lambda q, k: ('Verdigris', 'VerdigrisDark')[(q + k) % 2], (0, topo + 0.45, z), 'x', 18)
    for s in (-1, 1): torneado(p, [(0.07, 0), (0.1, 0.02), (0.075, 0.09), (0.1, 0.16), (0.07, 0.18)] if s > 0 else [(0.07, -0.18), (0.1, -0.16), (0.075, -0.09), (0.1, -0.02), (0.07, 0)], 'SteelGrayDark', (s * 0.6, topo + 0.45, z), 'x', 12, liso=True)
    ca = cargaZ
    for k, (x, dz, dy, g, cx) in enumerate(((0.72, 0.0, 0, 4, 'BossReserved07'), (0.7, -0.5, 0, -5, 'HullRed'), (0.71, -0.2, 0.25, 90, 'EyeWhite'))): caixa_peixe(p, x, topo + dy, ca + dz, g, cx, rng, cheia=0 if k == 0 else 4)
    with p.frame(-0.62, topo - 0.01, ca - 0.1):
        monte(p, 1.15, 1.45, 0.42, ('VerdigrisDark', 'Verdigris', 'CavernMoss'), ('Verdigris', 'VerdigrisDark'), rng, 18, 6, 14, forma=0.75, sorte=0.45, grao=(0.09, 0.02, 0.02))
        for q in range(8):
            a = math.tau * q / 8 + 0.2
            with p.frame(math.cos(a) * 0.4, 0.21 + 0.04 * (q % 2), math.sin(a) * 0.5, math.degrees(-a), 0, 30): torneado(p, [(0.025, -0.07), (0.055, -0.035), (0.055, 0.035), (0.025, 0.07)], ('JumpOrange', 'EyeWhite')[q % 3 == 0], (0, 0, 0), 'x', 10, em='d', liso=True)
    rolo(p, -0.2 * 0, topo, 2.55 if zc1 < 2.0 else 2.75, 0.22, 4, 2, 0.022, em='k', sobra=False)
    zb = c.z(0.9, deck + 0.3)
    chanfro(p, -0.09, topo - 0.01, zb - 0.62, 0.09, topo + 0.3, zb - 0.45, 'WoodDark', 0.015)
    p.cano([(-0.2, topo + 0.22, zb - 0.535), (0.2, topo + 0.22, zb - 0.535)], 0.022, 'SteelGrayLight', 8)
    with p.frame(0.1, topo + 0.05, zb - 0.28, 90, 88, 0): ancorote(p, 0.75)
    for s, t in ((-1, 0.12), (1, 0.12), (-1, 0.78), (1, 0.78)):
        o = c.ponto(t, 1.0, s, -0.03)
        cunho(p.k, (o.x, o.y + 0.045, o.z), math.degrees(math.atan2((c.ponto(t + 0.03, 1, s) - o).x, (c.ponto(t + 0.03, 1, s) - o).z)), 1.25, 'SteelGrayLight', 'Rope' if t < 0.5 and s > 0 else None)
    for s in (-1, 1):
        for t in (0.2, 0.42, 0.62):
            o, m = c.ponto(t, 1.0, s, 0.0), c.ponto(t, 0.7, s, 0.0)
            defensa(p, m.x + s * 0.13, m.y, o.z, (o.x, o.y + 0.01), s, 0.215)
    for s in (-1, 1):
        t = 0.79
        a, d = c.ponto(t - 0.05, 0.8, s, 0.0), c.ponto(t + 0.05, 0.8, s, 0.0)
        g = math.degrees(math.atan2(-(d - a).z, (d - a).x)) if s > 0 else math.degrees(math.atan2((d - a).z, -(d - a).x))
        o = c.ponto(t, 0.8, s, 0.045)
        nh = Vector(((d - a).z, 0, -(d - a).x)).normalized() * s
        with p.frame(o.x, o.y - 0.02, o.z, math.degrees(math.atan2(nh.x, nh.z))):
            chanfro(p, -0.47, -0.1, -0.05, 0.47, 0.1, 0.006, 'WoodDark')
            p.texto(nome, (0, 0, 0.009), 0.115, letra, largura=0.8, em='d')
    with p.frame(0, deck + 0.02, c.z(0, deck + 0.02) - 0.086, 180, math.degrees(math.atan(c.inclina / (c.borda(0) - c.quilha(0))))): p.texto(nome, (0, 0.02, 0.012), 0.2, letra, largura=1.7, em='d')
    zl = c.z(0, 0.5) - 0.09
    chanfro(p, -0.03, 0.05, zl - 0.27, 0.03, 0.78, zl, 'WoodDark', 0.012)
    for y in (0.3, 0.66): p.cano([(0, y, zl - 0.02), (0, y, zl + 0.08)], 0.035, 'SteelGrayDark', 8)


def c_v(c, t, y): return math.acos(max(0.0, min(1.0, 1 - (y - c.quilha(t)) / (c.borda(t) - c.quilha(t))))) / (math.pi / 2)


def boiaSalva(p, R, r, cores=('EyeWhite', 'HullRed'), em='k'):
    for q in range(8):
        graus = [q * 45 + k * 15 + 10 for k in range(4)]
        p.aneis([[(math.cos(math.radians(g)) * (R + math.cos(a) * r), math.sin(math.radians(g)) * (R + math.cos(a) * r), r + math.sin(a) * r) for a in (math.tau * w / 8 for w in range(8))] for g in graus], cores[q % 2], (False, False), True, em)
    p.cano([(math.cos(math.radians(g)) * (R + r * (1.05 if g % 90 == 55 else 1.55)), math.sin(math.radians(g)) * (R + r * (1.05 if g % 90 == 55 else 1.55)), r) for g in range(10, 370, 15)], 0.008, 'Rope', 5, em='d', fechado=True)
    p.bloco(-0.03, R + r * 0.7, 0, 0.03, R + r * 1.4, r * 0.8, 'SteelGrayDark', em='d')


def helice(p, c, r, n=3, cor='Brass', eixo='z', sentido=1, cubo=0.2, em='k'):
    u, v, w = planos[eixo]
    torneado(p, [(r * cubo * 0.8, -r * 0.2), (r * cubo, -r * 0.12), (r * cubo, r * 0.12), (r * cubo * 0.35, r * 0.34)] if sentido > 0 else [(r * cubo * 0.35, -r * 0.34), (r * cubo, -r * 0.12), (r * cubo, r * 0.12), (r * cubo * 0.8, r * 0.2)], cor, tuple(c), eixo, 12, em=em, liso=True)
    for q in range(n):
        a = math.tau * q / n
        d, t = u * math.cos(a) + v * math.sin(a), v * math.cos(a) - u * math.sin(a)
        linhas = []
        for f, l, g in ((0.12, 0.26, 62), (0.4, 0.46, 46), (0.7, 0.52, 34), (0.92, 0.36, 28), (1.0, 0.12, 25)):
            m = t * math.cos(math.radians(g)) + w * math.sin(math.radians(g))
            linhas.append([Vector(c) + d * r * f + m * r * l * k + d * r * 0.05 * (1 - abs(k)) for k in (-1, 0, 1)])
        p.folha(linhas, cor, r * 0.045, em=em)


def gomo(p, secoes, cor, n=3, em='k', liso=True, tampas=(True, True)): return p.aneis([[(x + u, y, z + v) for u, v in redondo(w, d, r, n)] for x, y, z, w, d, r in secoes], cor, tampas, liso, em)


def motor_popa(p, cor, faixa='EyeWhite', s=1.0, cana=True, perna=0.62, em='k', nome=None):
    with p.frame(0, 0, 0, 0, 0, 0, s):
        chanfro(p, -0.11, -0.2, 0.0, 0.11, 0.05, 0.035, 'DrillIron')
        chanfro(p, -0.11, 0.02, -0.07, 0.11, 0.055, 0.03, 'DrillIron')
        for x in (-0.075, 0.075):
            chanfro(p, x - 0.022, -0.17, -0.085, x + 0.022, 0.05, -0.055, 'DrillIron')
            p.cano([(x, -0.11, -0.05), (x, -0.11, -0.15)], 0.011, 'SteelGrayLight', 7)
            p.cano([(x - 0.04, -0.11, -0.15), (x + 0.04, -0.11, -0.15)], 0.009, 'SteelGrayLight', 7)
        p.cano([(-0.12, -0.08, 0.05), (0.12, -0.08, 0.05)], 0.028, 'SteelGrayDark', 10)
        gomo(p, [(0, -perna * 0.98, 0.17, 0.05, 0.17, 0.02), (0, -perna * 0.6, 0.17, 0.07, 0.2, 0.03), (0, -0.14, 0.15, 0.1, 0.2, 0.04), (0, 0.06, 0.15, 0.13, 0.22, 0.05)], 'SteelGrayDark', em=em)
        gomo(p, [(0, 0.04, 0.17, 0.2, 0.3, 0.07), (0, 0.075, 0.17, 0.27, 0.4, 0.09), (0, 0.13, 0.17, 0.285, 0.42, 0.095)], 'DrillIron', em=em)
        gomo(p, [(0, 0.13, 0.17, 0.27, 0.405, 0.09), (0, 0.24, 0.17, 0.275, 0.41, 0.09), (0, 0.38, 0.165, 0.25, 0.375, 0.09), (0, 0.45, 0.155, 0.2, 0.31, 0.085), (0, 0.475, 0.15, 0.1, 0.18, 0.045)], lambda i, k: faixa if i == 0 else cor, em=em)
        for q in range(4): p.bloco(-0.09, 0.3 + q * 0.028, 0.345, 0.09, 0.313 + q * 0.028, 0.379 - q * 0.004, 'DrillIron', em='d')
        if nome:
            for x in (-1, 1):
                with p.frame(x * 0.136, 0.185, 0.17, x * 90): p.texto(nome, (0, 0, 0.004), 0.055, cor, largura=0.3, em='d')
        y = -perna * 0.55
        gomo(p, [(0, y, 0.21, 0.17, 0.36, 0.04), (0, y + 0.014, 0.21, 0.17, 0.36, 0.04)], 'SteelGrayDark', em=em, liso=False)
        y = -perna * 0.86
        torneado(p, [(0.012, 0.0), (0.045, 0.04), (0.058, 0.12), (0.058, 0.24), (0.045, 0.31)], 'SteelGrayDark', (0, y, 0.02), 'z', 12, liso=True)
        helice(p, (0, y, 0.36), 0.135, 3, 'Brass', em=em)
        p.prisma([(0.12, y - 0.03), (0.28, y - 0.03), (0.25, y - 0.17), (0.17, y - 0.15)], 'x', -0.01, 0.01, 'SteelGrayDark', em=em)
        if cana:
            p.cano([(0.03, 0.1, 0.02), (0.05, 0.14, -0.1), (0.06, 0.16, -0.3)], 0.017, 'DrillIron', 8, 0.05)
            p.cano([(0.06, 0.16, -0.28), (0.065, 0.165, -0.45)], [0.025, 0.022], 'Rubber', 10)
            torneado(p, [(0.03, -0.012), (0.03, 0.0)], 'HullRed', (0.0605, 0.161, -0.3), 'z', 10, em='d')
        p.cano([(-0.05, 0.45, 0.0), (-0.05, 0.47, -0.02), (0.05, 0.47, -0.02), (0.05, 0.45, 0.0)], 0.01, 'Rubber', 6, em='d')


def cabecoCais(p, cor='MetalDark', topo='MechaYellow', r=0.25, h=0.62, base=True):
    if base:
        pol = [(math.cos(math.tau * (k + 0.5) / 8) * r * 1.36, math.sin(math.tau * (k + 0.5) / 8) * r * 1.36) for k in range(8)]
        p.aneis([[(x, 0, z) for x, z in pol], [(x, 0.03, z) for x, z in pol], [(x * 0.95, 0.042, z * 0.95) for x, z in pol]], cor)
        for a in range(4):
            g = math.tau * (a + 0.5) / 4
            parafuso(p, (math.cos(g) * r * 1.08, 0.04, math.sin(g) * r * 1.08), 'y', 0.024, 0.026, 'Rust', 'k')
    k = r / 0.25
    perfil = [(0.2 * k, 0.03), (0.165 * k, 0.06), (0.14 * k, 0.12), (0.128 * k, 0.2), (0.128 * k, 0.36 * h / 0.62), (0.145 * k, 0.43 * h / 0.62), (0.2 * k, 0.475 * h / 0.62), (0.235 * k, 0.5 * h / 0.62), (0.24 * k, 0.545 * h / 0.62), (0.215 * k, 0.585 * h / 0.62), (0.13 * k, 0.61 * h / 0.62), (0.02 * k, h)]
    torneado(p, perfil, lambda i, s: topo if i >= 7 else 'Rust' if i == 0 and s % 5 == 0 else cor, (0, 0, 0), 'y', 18, (False, True), liso=True)


def ferroAncora(p, h, larg, g, cor='MetalDark', ponta='Rust', argola=True):
    R = larg * 0.5
    secao = lambda o, w, d: [(o[0] + a, o[1], o[2] + b) for a, b in ((-w, -d * 0.55), (-w * 0.55, -d), (w * 0.55, -d), (w, -d * 0.55), (w, d * 0.55), (w * 0.55, d), (-w * 0.55, d), (-w, d * 0.55))]
    p.aneis([secao((0, y, 0), w, d) for y, w, d in ((g * 0.6, g * 1.05, g * 0.95), (h * 0.3, g * 0.85, g * 0.75), (h * 0.8, g * 0.68, g * 0.6), (h * 0.92, g * 0.85, g * 0.75), (h * 0.95, g * 0.6, g * 0.5))], cor)
    arco = [(math.sin(math.radians(a)) * R * 0.98, g * 0.9 + R * 0.78 * (1 - math.cos(math.radians(a))), 0) for a in range(-80, 81, 10)]
    m = len(arco)
    viga_curva(p, arco, [g * (0.7 + 1.1 * (1 - abs(2 * k / (m - 1) - 1))) for k in range(m)], [g * (0.7 + 1.25 * (1 - abs(2 * k / (m - 1) - 1))) for k in range(m)], cor, lado=(0, 0, 1))
    for s in (-1, 1):
        o = Vector(arco[-2 if s > 0 else 1])
        d = (Vector(arco[-1 if s > 0 else 0]) - Vector(arco[-4 if s > 0 else 3])).normalized()
        n = Vector((-d.y, d.x, 0)) * s
        a = o - d * larg * 0.13 + n * g * 0.4
        corpo = [(-0.02, 0.35), (0.06, 1.0), (0.17, 0.72), (0.27, 0.05)]
        p.aneis([[a + d * larg * u + Vector((0, 0, -larg * 0.115 * w)), a + d * larg * u + n * g * 0.55, a + d * larg * u + Vector((0, 0, larg * 0.115 * w)), a + d * larg * u - n * g * 0.12] for u, w in corpo], ponta)
    y = h * 0.86
    p.cano([(0, y, -larg * 0.2), (0, y, -larg * 0.1), (0, y, larg * 0.1), (0, y, larg * 0.2)], [g * 0.36, g * 0.5, g * 0.5, g * 0.36], cor, 10)
    for s in (-1, 1): torneado(p, [(g * 0.2, -g * 0.7), (g * 0.68, -g * 0.35), (g * 0.68, g * 0.35), (g * 0.2, g * 0.7)], cor, (0, y, s * larg * 0.21), 'z', 12, liso=True)
    if argola: p.cano([(math.cos(math.tau * q / 16) * g * 1.5, h * 0.95 + g * 0.8 + math.sin(math.tau * q / 16) * g * 1.5, 0) for q in range(16)], g * 0.34, ponta, 8, fechado=True)


def amarra_barco(o, nome, x, y, z, yaw, lacos, agua=None, cai=0.22, pitch=0, roll=0, **op):
    def faz():
        for i, (qual, cabeco, *medidas) in enumerate(lacos):
            raio, altura = (medidas + [0.128, 0.41])[:2] if not medidas else (medidas + [0.41])[:2]
            fim = ponto_barco(nome, x, y, z, yaw, qual, pitch, roll)
            amarra(bloco('cabos_%d_%d' % (round(fim[0] / 40), round(fim[2] / 40))), cabeco, fim, raio, altura, cai=cai, voltas=2, agua=agua, chicote=False, alca=nome != 'bote', **op)
    o.depois.append(faz)


def bica(p, a, c, w0, w1, alt, cor='SteelGrayLight', esp=0.006, em='k'):
    a, c = Vector(a), Vector(c)
    d = (c - a).normalized()
    s = d.cross(Vector((0, 1, 0))).normalized()
    u = s.cross(d)
    linhas = []
    for o, w in ((a, w0), (c, w1)):
        f = w / 2
        linhas.append([o - s * f + u * alt, o - s * f, o + s * f, o + s * f + u * alt, o + s * (f - esp) + u * alt, o + s * (f - esp) + u * esp, o - s * (f - esp) + u * esp, o - s * (f - esp) + u * alt])
    return p.aneis(linhas, cor, em=em)


def tremonha(p, c, boca, saida, h, esp, cor, filete='WoodDark', em='k', grao=None):
    x, y, z = c
    pol = lambda w, d, yy: [(x - w / 2, yy, z - d / 2), (x + w / 2, yy, z - d / 2), (x + w / 2, yy, z + d / 2), (x - w / 2, yy, z + d / 2)]
    n = 5
    for q in range(n):
        t0, t1 = q / n, (q + 1) / n
        m = lambda t: (saida[0] + (boca[0] - saida[0]) * t, saida[1] + (boca[1] - saida[1]) * t)
        (w0, d0), (w1, d1), g = m(t0), m(t1), 0.004 if q % 2 else 0.0
        p.laco([[(x + sx * (w / 2 - e + g * 0), y + h * t + (0.0 if t == t0 else -0.004), z + sz * (d / 2 - e)) for (w, d), t, e in (((w0, d0), t0, -g), ((w1, d1), t1, -g), ((w1, d1), t1, esp), ((w0, d0), t0, esp))] for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))], cor[q % len(cor)], em=em)
    for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1)): barrote(p, (x + sx * (saida[0] / 2 + 0.006), y, z + sz * (saida[1] / 2 + 0.006)), (x + sx * (boca[0] / 2 + 0.006), y + h, z + sz * (boca[1] / 2 + 0.006)), 0.045, 0.045, filete, em=em)
    w, d = boca
    for s in (-1, 1):
        chanfro(p, x - w / 2 - 0.05, y + h - 0.045, z + s * d / 2 - 0.03, x + w / 2 + 0.05, y + h + 0.03, z + s * d / 2 + 0.03, filete, 0.01, em)
        chanfro(p, x + s * w / 2 - 0.03, y + h - 0.045, z - d / 2 + 0.03, x + s * w / 2 + 0.03, y + h + 0.03, z + d / 2 - 0.03, filete, 0.01, em)
    if grao:
        t = 0.72
        w, d = saida[0] + (boca[0] - saida[0]) * t - 0.03, saida[1] + (boca[1] - saida[1]) * t - 0.03
        p.aneis([[(x + a * w / 2 * f, y + h * (t - 0.03) + k, z + b_ * d / 2 * f) for a, b_ in ((-1, -1), (0, -1.0), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0))] for f, k in ((1.0, 0.0), (0.72, 0.03), (0.4, 0.065), (0.05, 0.08))], grao, (True, True), True, em)


def texto_curvo(p, txt, y, h, raio, cor, ov=1.0, largura=None, em='d', centro=(0, 0), giro=0.0):
    k = p.camada(em)
    k.bm.verts.ensure_lookup_table()
    antes = len(k.bm.verts)
    p.texto(txt, (0, 0, 0), h, cor, em=em, largura=largura)
    k.bm.verts.ensure_lookup_table()
    inv = p.m.inverted()
    for v in list(k.bm.verts)[antes:]:
        q = inv @ v.co
        yy = y + q.y
        R = (raio(yy) if callable(raio) else raio) + 0.004
        a = q.x / R + math.radians(giro)
        v.co = p.m @ Vector((centro[0] + math.sin(a) * R, yy, centro[1] + math.cos(a) * R * ov))


def rebites(p, a, c, n, r=0.009, cor='SteelGrayLight', em='d'):
    a, c = Vector(a), Vector(c)
    for q in range(n): p.bola(tuple(a.lerp(c, (q + 0.5) / n)), r, cor, 0, em=em)


def tijolinhos(p, x0, x1, y0, y1, z, rng, lado=1, eixo='z', cores=('Clay', 'RedRockDark', 'Brick'), em='d', w=0.23, h=0.075):
    n = round((y1 - y0) / h)
    for j in range(n):
        u = x0 - (w / 2 if j % 2 else 0)
        while u < x1 - 0.02:
            a, c = max(x0, u + 0.005), min(x1, u + w - 0.005)
            if c - a > 0.04:
                y, s = y0 + (y1 - y0) * j / n + 0.005, rng.uniform(0.006, 0.012)
                caixa = (a, y, min(z, z + lado * s), c, y + (y1 - y0) / n - 0.01, max(z, z + lado * s))
                if eixo == 'x': caixa = (caixa[2], caixa[1], caixa[0], caixa[5], caixa[4], caixa[3])
                p.bloco(*caixa, cores[rng.randrange(len(cores))], em=em)
            u += w


def coroa_de_corte(p, c, r, dentes, esp, cor='EyeWhite', eixo='x', em='k', furo=0.04, a0=0.0, a1=math.tau, gancho=0.4, alto=0.07):
    linhas, m = [], esp / 2
    n = dentes if a1 - a0 > 6.2 else round(dentes * (a1 - a0) / math.tau)
    pol = []
    for q in range(n):
        for f, k in ((0.0, 1 - alto), (0.75, 1.0), (0.9, 1 - alto * 0.9)): pol.append((a0 + (a1 - a0) * (q + f) / n, r * k))
    p.aneis([[ponto_eixo(c, eixo, a, rr, h) for a, rr in pol] for h in (-m, m)], cor, em=em)


def motor_eletrico(p, x, y, z, r, comp, cor='BossReserved05', eixo='z', em='k'):
    c = (x, y + r * 1.25, z)
    torneado(p, [(r * 0.75, -comp / 2 - 0.02), (r, -comp / 2 + 0.02), (r, comp / 2 - 0.02), (r * 0.75, comp / 2 + 0.02)], cor, c, eixo, 16, em=em)
    for q in range(10):
        a = math.tau * q / 10
        o = ponto_eixo(c, eixo, a, r * 1.02)
        u, v = ponto_eixo((0, 0, 0), eixo, a + math.pi / 2, 0.008), planos[eixo][2] * comp * 0.4
        w = ponto_eixo((0, 0, 0), eixo, a, 0.014)
        p.aneis([[o + s * u + v * k for s, k in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [o + s * u + v * k + w for s, k in ((-1, -1), (1, -1), (1, 1), (-1, 1))]], cor, em='d')
    lado = comp * 0.4
    if eixo == 'z': chanfro(p, x - r * 1.05, y, z - lado, x + r * 1.05, y + r * 0.42, z + lado, cor)
    else: chanfro(p, x - lado, y, z - r * 1.05, x + lado, y + r * 0.42, z + r * 1.05, cor)
    chanfro(p, x - r * 0.45, y + r * 2.1, z - r * 0.45, x + r * 0.45, y + r * 2.6, z + r * 0.45, 'SteelGrayDark')
    return Vector(c)


def pilhaToras(p, rng, filas, n, comp, r, casca):
    for q in range(filas):
        for k in range(n - q):
            rr = r * rng.uniform(0.985, 1.03)
            x, y = (k - (n - q - 1) / 2) * r * 1.94, r * 0.96 + q * r * 1.67
            lenho(p, (x, y, -comp / 2 + rng.uniform(-0.12, 0.12)), (x, y, comp / 2 + rng.uniform(-0.12, 0.12)), rr, casca[(q + k) % len(casca)], rr * rng.uniform(0.96, 1.0), 12, seed=rng.randrange(9999), nos=2, trechos=4, torto=0.012)


def palha(p, onde, n, rng, comp=0.16, cores=('Hay', 'HayDark', 'CharCanvas'), em='d', sobe=35):
    for q in range(n):
        o, g, e = onde(), rng.uniform(0, math.tau), math.radians(rng.uniform(-10, sobe))
        normal = Vector(o[1]) if hasattr(o[0], '__len__') else None
        o = Vector(o[0]) if normal else Vector(o)
        d = Vector((math.cos(g) * math.cos(e), math.sin(e), math.sin(g) * math.cos(e)))
        if normal:
            d = Vector([rng.uniform(-1, 1) for _ in range(3)])
            d = (d - normal * d.dot(normal)).normalized() + normal * rng.uniform(0.0, 0.16)
        d, cima = d * comp * rng.uniform(0.6, 1.2), normal or Vector((0, 1, 0))
        s = d.cross(cima).normalized() * 0.006
        p.aneis([[a - s * w, a + s * w, a + cima * 0.007 * w] for a, w in ((o, 1), (o + d * 0.55 + cima * 0.012, 1), (o + d, 0.4))], cores[q % len(cores)], em=em)


def flor(p, c, r, cor, miolo, n=6, deitada=False, em='d'):
    u, v, w = (Vector((1, 0, 0)), Vector((0, 0, 1)), Vector((0, 1, 0))) if deitada else (Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, 1)))
    c = Vector(c)
    for q in range(n):
        a = math.tau * q / n
        d, l = u * math.cos(a) + v * math.sin(a), v * math.cos(a) - u * math.sin(a)
        pol = [d * 0.2, d * 0.55 + l * 0.27, d * 0.92 + l * 0.2, d * 1.02, d * 0.92 - l * 0.2, d * 0.55 - l * 0.27]
        p.aneis([[c + k * r + w * (h + r * 0.12 * k.length) for k in pol] for h in (0.0, r * 0.07)], cor, em=em)
    p.bola(tuple(c + w * r * 0.12), tuple(abs(a) for a in (u * r * 0.26 + v * r * 0.26 + w * r * 0.16)), miolo, 0, em=em)


def faixaPlana(pts, w, e):
    saida, n = [], len(pts)
    for i, q in enumerate(pts):
        d = (pts[min(i + 1, n - 1)] - pts[max(i - 1, 0)]).normalized()
        z = Vector((0, 0, 1))
        u = d.cross(z).normalized()
        v = u.cross(d).normalized()
        saida.append((q, [u * a * w / 2 + v * b * e / 2 for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]))
    return saida


def rede_de_balanco(p, meio, y0, sobe, larg, cores, faixas_, corda='Rope', franja=None, argola=((-1.34, 1.3), (1.34, 1.3)), n=16):
    m = len(faixas_)
    y = lambda u: y0 + sobe * u * u
    def ponto(u, v):
        w = larg * (1 - 0.34 * abs(u) ** 2.4)
        return Vector((u * meio, y(u) + (0.3 * (1 - 0.35 * u * u)) * abs(v) ** 2.2 + 0.006 * math.sin(v * 20 + u * 5), v * w))
    for j in range(m):
        v0, v1 = -1 + 2 * j / m, -1 + 2 * (j + 1) / m
        p.folha([[ponto(-1 + 2 * k / n, v) for v in (v0, (v0 + v1) / 2, v1)] for k in range(n + 1)], cores[faixas_[j]], 0.011)
    for s in (-1, 1):
        x, yy = argola[0 if s < 0 else 1]
        p.cano([ponto(s, -1 + 2 * k / 8) for k in range(9)], 0.016, corda, 6)
        for k in range(9):
            a, c = ponto(s, -1 + 2 * k / 8), Vector((x, yy, 0))
            p.cano([a, a.lerp(c, 0.5) - Vector((0, 0.02, 0)), c], 0.006, corda, 4, em='k' if k % 2 == 0 else 'd')
        p.cano([(x + math.cos(math.tau * q / 12) * 0.032 * 0.4, yy + math.sin(math.tau * q / 12) * 0.032, math.cos(math.tau * q / 12) * 0.032) for q in range(12)], 0.008, 'SteelGrayDark', 6, fechado=True)
        if franja:
            for k in range(22):
                u = -0.9 + 1.8 * k / 21
                o = ponto(u, s)
                p.cano([o, o + Vector((0.008 * math.sin(k * 2), -0.07, s * 0.02)), o + Vector((0.02 * math.sin(k * 3), -0.17 - 0.02 * (k % 2), s * 0.012))], [0.008, 0.007, 0.012], franja, 4, em='d')
            p.cano([ponto(-1 + 2 * k / n, s) for k in range(n + 1)], 0.013, franja, 6)


def cana(p, a, c, r, q, em='k'):
    a, c = Vector(a), Vector(c)
    cor, no = (('CropGreen', 'KhakiLight'), ('OasisGrass', 'KhakiLight'), ('JoshuaLeaf', 'CharCanvas'), ('BirchLeaf', 'KhakiLight'))[q % 4]
    n = max(3, round((c - a).length / 0.42))
    p.cano([a, a.lerp(c, 0.5) + Vector((0, 0.006, 0)), c], r, cor, 7, em=em, tampas=(False, False), liso=True)
    d = (c - a).normalized()
    for s in (0.0, 1.0): p.cano([a.lerp(c, s) - d * 0.004, a.lerp(c, s) + d * 0.004], r * 1.005, 'DeepPale', 7, em=em)
    for k in range(1, n):
        o = a.lerp(c, (k + 0.13 * (q % 3)) / n) + Vector((0, 0.006 * math.sin(math.pi * k / n), 0))
        p.cano([o - d * 0.011, o + d * 0.011], r * 1.1, no, 7, em='d', tampas=(False, False))


def pneu(p, x, y, z, R, larg, s, aro='EyeWhite', duplo=False, em='k'):
    m = larg / 2
    torneado(p, [(R * 0.56, -m * 0.8), (R * 0.72, -m), (R * 0.93, -m * 0.96), (R, -m * 0.7), (R, m * 0.7), (R * 0.93, m * 0.96), (R * 0.72, m), (R * 0.56, m * 0.8), (R * 0.56, -m * 0.8)], 'Rubber', (x, y, z), 'x', 22, (False, False), em, True)
    for q in range(0 if duplo else 13):
        for l in (-1, 1): p.caixa(tuple(ponto_eixo((x + l * m * 0.4, y, z), 'x', math.tau * (q + 0.25 * l) / 13, R * 1.002)), (m * 0.62, R * 0.035, R * 0.2), 'WolfDark', rot=(0, math.degrees(math.tau * (q + 0.25 * l) / 13), 0), em='d')
    f = m * 0.55
    prato = [(R * 0.57, -f), (R * 0.57, f * 1.3), (R * 0.52, f * 1.35), (R * 0.46, f * 0.7), (R * 0.26, f * 0.55), (R * 0.22, f * 1.2), (R * 0.12, f * 1.35), (0.004, f * 1.35)]
    if s < 0: prato = [(r, -h) for r, h in prato[::-1]]
    torneado(p, prato, aro, (x, y, z), 'x', 20, (True, True), em)
    for q in range(6): parafuso(p, tuple(ponto_eixo((x + s * f * 0.6, y, z), 'x', math.tau * q / 6, R * 0.35)), 'x', R * 0.035, R * 0.05, 'SteelGrayDark', 'd', s)


