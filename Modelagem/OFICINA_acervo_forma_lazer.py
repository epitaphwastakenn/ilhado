from OFICINA_acervo_cidade_kit import *

molde = ZM_molde.Peca


esmaltes = {'ClothRed': 'MushroomRed', 'ClothBlue': 'SlimeDark', 'ClothNavy': 'BossReserved02', 'ClothOrange': 'AirlinerOrange', 'ClothYellow': 'BlossomYellow', 'ClothPink': 'BlossomPink', 'ClothGreen': 'BushGreen', 'ClothBlack': 'CharStrap', 'ClothGray': 'WolfGray', 'ClothBrown': 'Leather', 'TimberRed': 'HullRed', 'PaintGreen': 'CactusDark'}


def esmalta(faz):
    def pintado(p, rng, i, **variacao):
        faz(p, rng, i, **variacao)
        for em in (p.k, p.d): em.slots = [esmaltes.get(c, c) for c in em.slots]
    return pintado


def tor(p, perfil, cor, n=16, c=(0, 0, 0), eixo='y', tampas=(True, True), em='k', liso=True, volta=1.0, inicio=0.0): return molde.torno(p, perfil, cor, n, c, eixo, tampas, em, liso, volta, inicio)


def cx(p, x0, y0, z0, x1, y1, z1, cor, ch=0.008, em='k', topo=None, base=None):
    x0, x1, y0, y1, z0, z1 = *sorted((x0, x1)), *sorted((y0, y1)), *sorted((z0, z1))
    molde.bloco(p, x0, y0, z0, x1, y1, z1, cor, ch, em, topo, base)


def ripa(p, a, b, w, h, cor, ch=0.007, em='k', giro=0.0): molde.barra(p, a, b, w, h, cor, ch, em, giro)


def dobra_(pts, raio, seg=3):
    pts = [Vector(q) for q in pts]
    novo = [pts[0]]
    for a, b, c in zip(pts, pts[1:], pts[2:]):
        u, w = a - b, c - b
        e = min(raio, u.length * 0.49, w.length * 0.49)
        p0, p1 = b + u.normalized() * e, b + w.normalized() * e
        novo += [p0.lerp(b, k / seg).lerp(b.lerp(p1, k / seg), k / seg) for k in range(seg + 1)]
    return novo + [pts[-1]]


def spline(pts, passos=4, fechado=False):
    pts = [Vector(q) for q in pts]
    n, saida = len(pts), []
    pega = (lambda i: pts[i % n]) if fechado else (lambda i: pts[max(0, min(n - 1, i))])
    for i in range(n if fechado else n - 1):
        a, b, c, d = pega(i - 1), pega(i), pega(i + 1), pega(i + 2)
        for k in range(passos):
            t = k / passos
            saida.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t))
    return saida if fechado else saida + [pts[-1]]


def tubo(p, pts, r, cor, n=8, curva=0.0, seg=3, em='k', tampas=(True, True), fechado=False, achata=1.0, liso=True):
    if curva > 0 and len(pts) > 2: pts = dobra_(pts, curva, seg)
    return molde.cano(p, pts, r, cor, n, 0.0, tampas, em, liso, fechado, achata)


def aro(p, c, R, r, cor, eixo='y', n=20, m=8, em='k', de=0.0, ate=360.0, achata=1.0, ex=1.0):
    monta = {'y': lambda u, v: (c[0] + u, c[1], c[2] + v), 'z': lambda u, v: (c[0] + u, c[1] + v, c[2]), 'x': lambda u, v: (c[0], c[1] + v, c[2] + u)}[eixo]
    cheio = abs(ate - de) > 359.9
    k = n if cheio else n + 1
    pts = [monta(math.cos(math.radians(de + (ate - de) * q / n)) * R * ex, math.sin(math.radians(de + (ate - de) * q / n)) * R) for q in range(k)]
    return molde.cano(p, pts, r, cor, m, 0.0, (True, True), em, True, cheio, achata)


def quinas(w, d, r, n=3):
    r = max(0.0005, min(r, w * 0.499, d * 0.499))
    return [(cx_ + math.cos(math.radians(a0 + 90 * q / n)) * r, cz_ + math.sin(math.radians(a0 + 90 * q / n)) * r) for cx_, cz_, a0 in ((w / 2 - r, d / 2 - r, 0), (-w / 2 + r, d / 2 - r, 90), (-w / 2 + r, -d / 2 + r, 180), (w / 2 - r, -d / 2 + r, 270)) for q in range(n + 1)]


def macio(p, x0, y0, z0, x1, y1, z1, cor, r=0.03, ch=None, n=3, seg=2, eixo='y', em='k', topo=None, liso=True, baixo=None):
    x0, x1, y0, y1, z0, z1 = *sorted((x0, x1)), *sorted((y0, y1)), *sorted((z0, z1))
    xm, ym, zm = (x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2
    w, d, a, b, monta = {'y': (x1 - x0, z1 - z0, y0, y1, lambda u, v, t: (xm + u, t, zm + v)), 'z': (x1 - x0, y1 - y0, z0, z1, lambda u, v, t: (xm + u, ym + v, t)), 'x': (z1 - z0, y1 - y0, x0, x1, lambda u, v, t: (t, ym + v, zm + u))}[eixo]
    ch = min(r * 0.6 if ch is None else ch, (b - a) * 0.49, w * 0.45, d * 0.45)
    chb = ch if baixo is None else baixo
    niveis = []
    for q in range(seg + 1 if chb > 0 else 1):
        t = math.radians(90 * q / seg)
        niveis.append((chb * (1 - math.sin(t)), a + chb * (1 - math.cos(t))) if chb > 0 else (0.0, a))
    for q in range(seg + 1 if ch > 0 else 1):
        t = math.radians(90 * q / seg)
        niveis.append((ch * (1 - math.cos(t)), b - ch * (1 - math.sin(t))) if ch > 0 else (0.0, b))
    linhas = [[monta(u, v, t) for u, v in quinas(w - e * 2, d - e * 2, max(r - e, 0.001), n)] for e, t in niveis]
    fim = len(linhas) - 2
    return p.aneis(linhas, (lambda i, q: topo if i >= fim else cor) if topo else cor, liso=liso, em=em)


def rebite(p, x, y, z, eixo='z', r=0.011, cor='SteelGrayLight', s=1, em='d', n=6): tor(p, [(r, 0), (r, s * r * 0.5), (r * 0.5, s * r * 0.9)], cor, n, (x, y, z), eixo, (False, True), em)


def rebites(p, pts, eixo='z', r=0.011, cor='SteelGrayLight', s=1, em='d', n=6):
    for x, y, z in pts: rebite(p, x, y, z, eixo, r, cor, s, em, n)


def letreiro(p, txt, c, h, cor, lado=None, prof=0.0, em='g', largura=None, gordo=0.012, fina=3, arco=None, emLado='k', alinha='centro', cilindro=None):
    ZM_molde.finura[0] = fina
    try: verts, faces, w, alto = ZM_molde.letras(txt, gordo)
    finally: ZM_molde.finura[0] = 2
    s = h / 0.70
    if largura and w * s > largura: s = largura / w
    x0 = {'centro': w * s / 2, 'esquerda': 0.0, 'direita': w * s}[alinha]

    def em_(u, v, z):
        x, y = x0 - u * s, (v - 0.35) * s
        if arco: return (c[0] + math.sin(x / arco) * (arco + y), c[1] + math.cos(x / arco) * (arco + y) - arco, z)
        if cilindro: return (c[0] + math.sin(x / cilindro) * z, c[1] + y, math.cos(x / cilindro) * z)
        return (c[0] + x, c[1] + y, z)
    k = p.camada(em)
    novos, rotulo = [k.vert(em_(u, v, c[2])) for u, v in verts], ZM_molde.rotula(txt)
    arestas = {}
    for f in faces:
        ids = f[::-1]
        try: g = k.bm.faces.new([novos[i] for i in ids])
        except ValueError: continue
        g.material_index, g[k.liso] = k.slot(cor), rotulo
        for a, b in zip(ids, ids[1:] + ids[:1]): arestas[a, b] = 1
    if prof > 0:
        k2 = p.camada(emLado)
        for a, b in arestas:
            if (b, a) in arestas: continue
            va, vb = verts[a], verts[b]
            g = k2.bm.faces.new([k2.vert(em_(*vb, c[2])), k2.vert(em_(*va, c[2])), k2.vert(em_(*va, c[2] - prof)), k2.vert(em_(*vb, c[2] - prof))])
            g.material_index, g[k2.liso] = k2.slot(lado or cor), rotulo
    return w * s


def pele(p, grade, cor, esp=0.01, em='k', liso=True, fundo=None):
    em = p.camada(em)
    g = [[Vector(q) for q in linha] for linha in grade]
    nl, nc = len(g), len(g[0])
    pinta = cor if callable(cor) else (lambda i, j: cor)
    cima, baixo = [], []
    for i in range(nl):
        a, b = [], []
        for j in range(nc):
            n = (g[min(i + 1, nl - 1)][j] - g[max(i - 1, 0)][j]).cross(g[i][min(j + 1, nc - 1)] - g[i][max(j - 1, 0)])
            n = n.normalized() if n.length > 1e-9 else Vector((0, 1, 0))
            a.append(em.vert(g[i][j]))
            b.append(em.vert(g[i][j] - n * esp))
        cima.append(a)
        baixo.append(b)
    macias, borda = [], []
    for i in range(nl - 1):
        for j in range(nc - 1):
            for quad, c in (((cima[i][j], cima[i + 1][j], cima[i + 1][j + 1], cima[i][j + 1]), pinta(i, j)), ((baixo[i][j], baixo[i][j + 1], baixo[i + 1][j + 1], baixo[i + 1][j]), fundo or pinta(i, j))):
                try: f = em.bm.faces.new(quad)
                except ValueError: continue
                f.material_index = em.slot(c)
                macias.append(f)
    volta = [(0, j) for j in range(nc)] + [(i, nc - 1) for i in range(1, nl)] + [(nl - 1, j) for j in range(nc - 2, -1, -1)] + [(i, 0) for i in range(nl - 2, 0, -1)]
    for (i, j), (ii, jj) in zip(volta, volta[1:] + volta[:1]):
        f = em.bm.faces.new((cima[i][j], cima[ii][jj], baixo[ii][jj], baixo[i][j]))
        f.material_index = em.slot(pinta(min(i, ii, nl - 2), min(j, jj, nc - 2)))
        borda.append(f)
    em.closed(macias + borda)
    if liso: p.marca(macias, em)
    return macias


def corta(p, pol, eixo, a, b, cor, em='k', ch=0.0):
    if ch > 0: return p.prisma(pol, eixo, a, b, cor, em, False, ch)
    return p.prisma(pol, eixo, a, b, cor, em)


def bolha(p, c, r, cor, n=14, m=8, em='k', de=-90, ate=90, eixo='y', liso=True):
    rx, ry, rz = r if hasattr(r, '__len__') else (r, r, r)
    linhas = []
    for q in range(m + 1):
        a = math.radians(de + (ate - de) * q / m)
        k, h = max(math.cos(a), 0.004), math.sin(a)
        linhas.append([(c[0] + math.cos(math.tau * s / n) * k * rx, c[1] + h * ry, c[2] + math.sin(math.tau * s / n) * k * rz) if eixo == 'y' else (c[0] + math.cos(math.tau * s / n) * k * rx, c[1] + math.sin(math.tau * s / n) * k * ry, c[2] + h * rz) if eixo == 'z' else (c[0] + h * rx, c[1] + math.cos(math.tau * s / n) * k * ry, c[2] + math.sin(math.tau * s / n) * k * rz) for s in range(n)])
    return p.aneis(linhas, cor, liso=liso, em=em)


def travesseiro(p, c, w, h, d, cor, giro=(0, 0, 0), n=6, em='k', vies=None):
    p.almofada(c, w, h, d, cor, giro, em, n, n)
    if vies:
        with p.frame(*c, *giro):
            aperta = lambda u, v: 1 - 0.1 * (1 - abs(v)) * abs(u) ** 4
            volta = [(-1 + 2 * k / n, -1) for k in range(n)] + [(1, -1 + 2 * k / n) for k in range(n)] + [(1 - 2 * k / n, 1) for k in range(n)] + [(-1, 1 - 2 * k / n) for k in range(n)]
            molde.cano(p, [(u * w / 2 * aperta(u, v), 0, v * d / 2 * aperta(v, u)) for u, v in volta], 0.007, vies, 4, 0.0, (True, True), em, True, True)


def palhal(p, x, z, y0, r0, y1, camadas=3, n=26, rng=None, cores=('Hay', 'HayDark', 'DryBush'), r1=0.05, oco=True):
    seg = max(12, n // 2)
    anel = lambda r, y, g=0.0: [(x + math.cos(math.tau * (q + g) / seg) * r, y, z + math.sin(math.tau * (q + g) / seg) * r) for q in range(seg)]
    if oco: p.aneis([anel(0.03, y1 - 0.14), anel(r0 * 0.55, (y0 + y1) / 2 - 0.12), anel(r0 - 0.05, y0 - 0.02), anel(r0, y0), anel(r0 * 0.55, (y0 + y1) / 2 - 0.02), anel(0.05, y1 - 0.02)], cores[1], liso=True)
    for k in range(camadas):
        t0, t1 = k / camadas, min(1.0, (k + 1.35) / camadas)
        raio = lambda t: r1 + (r0 - r1) * (1 - t)
        alto = lambda t: y0 + (y1 - y0) * t
        cheios = max(9, round(n * (0.35 + 0.65 * (1 - t0))))
        for q in range(cheios):
            a = math.tau * (q + 0.5 * (k % 2) + rng.uniform(-0.2, 0.2)) / cheios
            larg = math.pi * 1.25 / cheios
            sobra, cai = rng.uniform(0.05, 0.16), rng.uniform(0.1, 0.24)
            ra, rb = raio(t0) + sobra, max(raio(t1), 0.02)
            ya, yb = alto(t0) - cai, alto(t1)
            ponto = lambda f, r, y: (x + math.cos(a + f) * r, y, z + math.sin(a + f) * r)
            rm, ym = raio(t0) * 0.98 + 0.06, alto(t0) + 0.045
            cor = cores[rng.choice((0, 0, 0, 1, 2) if k else (0, 0, 1, 2))]
            fios = 4
            pe = [ponto(larg * (1 - 2 * (f + 0.5) / fios) * 0.92, ra + rng.uniform(-0.03, 0.03), ya + rng.uniform(-0.07, 0.05)) for f in range(fios)]
            borda = [ponto(larg * (1 - 2 * f / fios), rm, ym - 0.012 * (f % 2)) for f in range(fios + 1)]
            meio = [ponto(larg * (1 - 2 * f / fios), rm * 0.6 + ra * 0.4 + 0.012, ym * 0.62 + ya * 0.38) for f in range(fios + 1)]
            em = p.k
            topo = [ponto(larg, rb, yb + 0.02), ponto(-larg, rb, yb + 0.02)]
            em.face([topo[0], borda[0], *borda[1:-1], borda[-1], topo[1]], cor)
            for f in range(fios):
                c = cor if f % 2 else cores[(cores.index(cor) + (rng.random() < 0.3)) % len(cores)]
                q1 = [borda[f], meio[f], meio[f + 1], borda[f + 1]]
                q2 = [meio[f], pe[f], meio[f + 1]]
                for lista in (q1, q2): em.face(lista, c), em.face([(u, v - 0.012, w) for u, v, w in lista[::-1]], cores[1])


def garrafa(p, x, y, z, h=0.28, cor='PaintGreen', rotulo='PlasterCream', tampa='AgedGold', n=8, em='k'):
    r = h * 0.14
    tor(p, [(r * 0.9, y), (r, y + h * 0.04), (r, y + h * 0.56), (r * 0.42, y + h * 0.74), (r * 0.38, y + h * 0.92)], cor, n, (x, 0, z), em=em)
    tor(p, [(r * 0.46, y + h * 0.91), (r * 0.46, y + h)], tampa, n, (x, 0, z), em=em)
    if rotulo: tor(p, [(r * 1.03, y + h * 0.18), (r * 1.03, y + h * 0.44)], rotulo, n, (x, 0, z), tampas=(False, False), em=em)


def copo(p, x, y, z, bebida='ClothOrange', h=0.13, r=0.036, canudo='ClothRed', n=10, em='k'):
    tor(p, [(r * 0.72, y), (r, y + h), (r * 0.86, y + h), (r * 0.66, y + h * 0.82)], 'Frost', n, (x, 0, z), tampas=(True, False), em=em)
    tor(p, [(r * 0.82, y + h * 0.83), (r * 0.84, y + h * 0.86)], bebida, n, (x, 0, z), em=em)
    if canudo: tubo(p, [(x - r * 0.4, y + h * 0.5, z), (x + r * 0.5, y + h * 1.45, z), (x + r * 1.5, y + h * 1.62, z)], 0.005, canudo, 5, em=em)


def taca(p, x, y, z, bebida='LightBladeRed', h=0.2, n=12, em='k'):
    tor(p, [(0.036, y), (0.034, y + 0.006), (0.006, y + 0.014), (0.005, y + h * 0.55), (0.05, y + h * 0.98), (0.052, y + h), (0.047, y + h), (0.03, y + h * 0.84)], 'Frost', n, (x, 0, z), tampas=(True, False), em=em)
    tor(p, [(0.032, y + h * 0.85), (0.036, y + h * 0.88)], bebida, n, (x, 0, z), em=em)


def cocoGelado(p, x, y, z, r=0.085, canudo='ClothPink', guarda=None, n=12):
    tor(p, [(r * 0.45, y), (r * 0.82, y + r * 0.3), (r, y + r * 0.95), (r * 0.9, y + r * 1.5), (r * 0.62, y + r * 1.86)], 'LeafMid', n, (x, 0, z))
    tor(p, [(r * 0.61, y + r * 1.84), (r * 0.56, y + r * 1.98), (r * 0.36, y + r * 1.98), (r * 0.32, y + r * 1.7)], 'EyeWhite', n, (x, 0, z), tampas=(True, False))
    tor(p, [(r * 0.35, y + r * 1.74), (r * 0.34, y + r * 1.78)], 'PlasterCream', n, (x, 0, z))
    tubo(p, [(x, y + r * 1.2, z), (x + r * 0.42, y + r * 2.9, z + r * 0.1), (x + r * 1.0, y + r * 3.15, z + r * 0.15)], 0.006, canudo, 6)
    if guarda:
        q = (x - r * 0.38, y + r * 2.9, z)
        tubo(p, [(x - r * 0.1, y + r * 1.4, z), (q[0], q[1] + 0.018, q[2])], 0.003, 'WoodLight', 4)
        p.aneis([[(q[0] + math.cos(math.tau * k / 10) * rr, q[1] + hh, q[2] + math.sin(math.tau * k / 10) * rr) for k in range(10)] for rr, hh in ((0.058, -0.012), (0.03, 0.01), (0.003, 0.02))], lambda a, k: (guarda, 'EyeWhite')[k % 2], liso=False)


def pneuBom(p, x, y, z, r=0.32, w=0.2, s=1, aroCor='SteelGrayLight', faixa=None, n=18, estilo='calota', murcha=0.0):
    perfil = [(r * 0.62, -w * 0.4), (r * 0.68, -w * 0.5), (r * 0.9, -w * 0.5), (r * 0.985, -w * 0.38), (r, -w * 0.2), (r, w * 0.2), (r * 0.985, w * 0.38), (r * 0.9, w * 0.5), (r * 0.68, w * 0.5), (r * 0.62, w * 0.4)]
    linhas = [[(x + s * h, y + math.sin(math.tau * (q + 0.5) / n) * rr, z + math.cos(math.tau * (q + 0.5) / n) * rr) for q in range(n)] for rr, h in perfil]
    if murcha > 0:
        chao = y - r + murcha
        linhas = [[(u + (s * w * 0.1 if i > 4 else -s * w * 0.1) * max(0, (chao + 0.06 - v) / 0.06), max(v, chao), t) for u, v, t in l] for i, l in enumerate(linhas)]
    p.aneis(linhas, lambda i, q: faixa if faixa and i == 7 else 'Rubber', tampas=(True, False), liso=True)
    if estilo is None:
        tor(p, [(r * 0.63, 0), (r * 0.63, s * w * 0.41), (r * 0.6, s * w * 0.1), (r * 0.2, s * w * 0.06)], 'ClothBlack', n, (x, y, z), 'x')
        return
    if estilo == 'calota': tor(p, [(r * 0.655, 0), (r * 0.655, s * w * 0.43), (r * 0.61, s * w * 0.52), (r * 0.5, s * w * 0.44), (r * 0.36, s * w * 0.48), (r * 0.24, s * w * 0.62), (r * 0.02, s * w * 0.66)], aroCor, n, (x, y, z), 'x')
    else:
        tor(p, [(r * 0.655, 0), (r * 0.655, s * w * 0.43), (r * 0.61, s * w * 0.5), (r * 0.56, s * w * 0.4), (r * 0.52, s * w * 0.16), (r * 0.26, s * w * 0.24), (r * 0.22, s * w * 0.42), (r * 0.02, s * w * 0.46)], aroCor, n, (x, y, z), 'x')
        for q in range(5):
            a = math.tau * q / 5
            rebite(p, x + s * w * 0.2, y + math.sin(a) * r * 0.36, z + math.cos(a) * r * 0.36, 'x', 0.016, 'SteelGrayDark', s)


def fiada(p, x0, x1, y0, y1, z, esp, n, cor, vao=0.006, eixo='x', ch=0.006, em='k'):
    pinta = cor if callable(cor) else (lambda q: cor)
    for q in range(n):
        a, b = x0 + (x1 - x0) * q / n + vao / 2, x0 + (x1 - x0) * (q + 1) / n - vao / 2
        if eixo == 'x': cx(p, a, y0, z, b, y1, z + esp, pinta(q), ch, em)
        else: cx(p, y0, a, z, y1, b, z + esp, pinta(q), ch, em)


def arte(p, formas, z, monta=None):
    from mathutils.geometry import delaunay_2d_cdt
    verts, faces = [], []
    for pts, *_ in formas:
        limpo = [q for k, q in enumerate(pts) if math.dist(q, pts[k - 1]) > 1e-5]
        area = sum(limpo[k - 1][0] * limpo[k][1] - limpo[k][0] * limpo[k - 1][1] for k in range(len(limpo)))
        faces.append(list(range(len(verts), len(verts) + len(limpo))))
        verts += [Vector(q) for q in (limpo if area > 0 else limpo[::-1])]
    monta = monta or (lambda x, y: (x, y, z))
    novos, _, tris, _, _, origem = delaunay_2d_cdt(verts, [], faces, 1, 1e-6)
    for tri, de in zip(tris, origem):
        if not de: continue
        _, cor, *em = formas[max(de)]
        k = p.camada(em[0] if em else 'k')
        q = [novos[i] for i in tri]
        if (q[1] - q[0]).cross(q[2] - q[0]) < 0: q = q[::-1]
        f = k.bm.faces.new([k.vert(monta(*v)) for v in q])
        f.material_index = k.slot(cor)


def confereForma(nomes):
    for n in nomes:
        q = acervo[n]
        erros, tris = confere_peca(n), []
        for s in range(q.variantes):
            comeca()
            b = bloco('peca')
            desenha(b, n, 0, 0, 0, 0, s)
            m = medida(b)
            tris.append(b.triangulos())
        print('%-20s decl %.2f %.2f %.2f  mede x %.2f %.2f y %.2f %.2f z %.2f %.2f  tri %s %s' % (n, q.w, q.d, q.h, m[0], m[3], m[1], m[4], m[2], m[5], tris, '; '.join(e.replace(n, '') for e in erros[:14])))
