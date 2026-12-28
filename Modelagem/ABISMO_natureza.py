from ABISMO_moveis import *

lumes = ('LumeCyan', 'LumeBlue', 'VeilBlue', 'LumeWhite')
geodos = ('GeodePink', 'GeodePurple', 'LumeViolet')


def cristais(b, x, y, z, r=1.0, h=2.0, n=7, cores=('LumeBlue', 'VeilBlue', 'LumeBlueDeep'), nucleo='LumeCyan', yaw=0, pitch=0, roll=0, seed=1, base='CavernRockDark', brilho=0.35, alcance=0.0, solido=True, abre=34, lados=6):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw, pitch, roll):
        if base:
            for i in range(max(4, n)):
                a, d = rng.random() * math.tau, r * rng.uniform(0.15, 0.75)
                b.d.blob((math.cos(a) * d, -0.02, math.sin(a) * d), (r * rng.uniform(0.16, 0.34), r * rng.uniform(0.08, 0.2), r * rng.uniform(0.16, 0.34)), base, 0, 0.2, seed + i)
        for i in range(n):
            a = math.tau * i / max(1, n - 1) + rng.uniform(-0.4, 0.4)
            centro = i == 0
            d = 0 if centro else r * rng.uniform(0.25, 0.7)
            alto = h * (1.0 if centro else rng.uniform(0.35, 0.78) * (1.15 - 0.4 * d / max(r, 0.01)))
            fino = alto * rng.uniform(0.1, 0.15) + 0.03
            tomba = 0 if centro else abre * d / r * rng.uniform(0.7, 1.3)
            with b.frame(math.cos(a) * d, -0.05, math.sin(a) * d, 90 - math.degrees(a), tomba):
                viva = rng.random() < brilho
                cristal_ponta(b.g if viva else b.c, 0, 0, 0, fino, alto, nucleo if viva else rng.choice(cores), seed * 7 + i, lados if alto > 0.8 else 5)
                if not viva and alto > 1.2: cristal_ponta(b.g, fino * 0.3, 0, fino * 0.5, fino * 0.42, alto * 0.62, nucleo, seed * 11 + i, 4)
        if solido and h > 0.7: b.casco([(math.cos(math.tau * i / 6) * r * 0.42 * f, yy, math.sin(math.tau * i / 6) * r * 0.42 * f) for i in range(6) for yy, f in ((-0.05, 1.0), (h * 0.5, 0.7), (h * 0.85, 0.15))])
        if alcance > 0: luz(b, 0, h * 0.6, r * 0.3, nucleo, alcance, 2.0, 0.04, 0.7)


def cristal_grande(b, base, topo, r, cores=('VeilDeep', 'LumeBlueDeep', 'LumeBlue', 'LumeCyan'), aresta='LumeCyan', n=7, seed=1, solido=True, torce=0.25, vivo=0.55, ponta_viva=True, cor=None, nucleo=None, casca=None, brilho=None):
    if isinstance(cores, str): cor = cores
    if cor: cores = (tom(cor), cor, cor, nucleo or aresta)
    aresta, vivo = nucleo or aresta, vivo if brilho is None else brilho
    rng = random.Random(seed)
    p, q = Vector(base), Vector(topo)
    d = (q - p)
    L = d.length
    eixo = d.normalized()
    ref = eixo.cross(Vector((0, 0, 1)) if abs(eixo.z) < 0.9 else Vector((1, 0, 0))).normalized()
    outro = eixo.cross(ref)
    perfil = [(0.0, 0.84), (0.12, 0.95), (0.42, 1.0), (0.68, 0.88), (0.86, 0.56)]
    raios = [rng.uniform(0.84, 1.14) for _ in range(n)]
    linhas = [[p + eixo * L * t + (ref * math.cos(math.tau * i / n + torce * t) + outro * math.sin(math.tau * i / n + torce * t)) * r * f * raios[i] for i in range(n)] for t, f in perfil]
    ponta = q + (ref * rng.uniform(-0.3, 0.3) + outro * rng.uniform(-0.3, 0.3)) * r
    centro = lambda t: p + eixo * L * t
    acesas = [((i * 5) % n) / n < vivo for i in range(n)]
    sombra = [(0, 0.35, -0.35, 0.15, -0.2)[(i * 3 + seed) % 5] for i in range(n)]
    giro = b.mat.to_3x3()

    def vira(f, meio):
        f.normal_update()
        if f.normal.dot(giro @ (meio - centro((meio - p).dot(eixo) / L))) < 0: f.normal_flip()

    def cor_em(i, t): return cores[max(0, min(len(cores) - 1, int((t * 0.95 + sombra[i] * 0.55 + 0.12) * len(cores))))]
    for m, (a, c) in enumerate(zip(linhas, linhas[1:])):
        for i in range(n):
            j = (i + 1) % n
            t = (perfil[m][0] + perfil[m + 1][0]) / 2
            vira((b.g if acesas[i] else b.c).quad(a[i], a[j], c[j], c[i], cor_em(i, t)), (a[i] + c[j]) / 2)
    a = linhas[-1]
    for i in range(n): vira((b.g if acesas[i] or ponta_viva and i % 2 else b.c).tri(a[i], a[(i + 1) % n], ponta, cor_em(i, 0.95)), (a[i] + a[(i + 1) % n]) / 2)
    for i in range(0, n, 2):
        fio = [l[i] for l in linhas] + [ponta]
        for u, w in zip(fio, fio[1:]): b.g.tube(u, w, r * 0.02 + 0.008, None, 4, aresta, (False, False), False)
    if solido:
        for a, c in zip(linhas[:-1], linhas[1:]): b.casco([*a, *c])
        b.casco([*linhas[-1], ponta])


def manchas(rng, r, n=9):
    raios = [r * rng.uniform(0.62, 1.15) for _ in range(n)]
    return [(math.sin(math.tau * i / n) * raios[i], math.cos(math.tau * i / n) * raios[i]) for i in range(n)]


def musgo(b, x, y, z, r=1.0, seed=1, cores=('CavernMossDark', 'CavernMoss', 'CavernGrass'), tufos=5, camada='d'):
    rng = random.Random(seed)
    k = getattr(b, camada)
    for i, cor in enumerate(cores):
        f = (1.0, 0.72, 0.4)[i % 3]
        dx, dz = rng.uniform(-0.15, 0.15) * r, rng.uniform(-0.15, 0.15) * r
        k.pol([(x + dx + u, y + 0.014 + i * 0.008, z + dz + w) for u, w in manchas(rng, r * f)], cor)
    capim(b, x, y, z, r * 0.8, tufos, seed, camada=camada)


def capim(b, x, y, z, r=0.6, n=6, seed=1, alto=0.34, cores=('CavernGrass', 'CavernMoss', 'CavernGrassTip'), camada='d'):
    rng = random.Random(seed * 3 + 1)
    k = getattr(b, camada)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        px, pz = x + math.cos(a) * d, z + math.sin(a) * d
        for q in range(4):
            t = rng.random() * math.tau
            h = alto * rng.uniform(0.6, 1.3)
            ux, uz = math.cos(t), math.sin(t)
            p0, p1, topo = (px - uz * 0.03, y, pz + ux * 0.03), (px + uz * 0.03, y, pz - ux * 0.03), (px + ux * h * 0.5, y + h, pz + uz * h * 0.5)
            cor = rng.choice(cores)
            k.tri(p0, p1, topo, cor)
            k.tri(p1, p0, topo, cor)


def hera(b, x, y, z, yaw=0, w=1.6, h=2.4, seed=1, densa=1.0, cores=('CavernMossDark', 'CavernMoss', 'CavernMossDark', 'CavernGrass'), sobe=False, camada='d'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = getattr(b, camada)
        n = max(2, round(w / 0.3 * densa))
        for i in range(n):
            u = -w / 2 + w * (i + 0.5) / n + rng.uniform(-0.08, 0.08)
            comp = h * (0.35 + 0.65 * rng.random() ** 0.8)
            passos = max(2, round(comp / 0.2))
            for q in range(passos):
                f = q / passos
                yy = (-comp if not sobe else comp) * f
                u += rng.uniform(-0.05, 0.05)
                s = rng.uniform(0.17, 0.27) * (1.1 - 0.6 * f)
                zz = 0.03 + rng.uniform(0, 0.06)
                g = rng.uniform(-0.7, 0.7)
                gira = lambda a, c: (u + a * math.cos(g) - c * math.sin(g), yy + a * math.sin(g) + c * math.cos(g))
                p, e, t, d = gira(0, -s), gira(s * 0.62, -s * 0.1), gira(0, s * 0.55), gira(-s * 0.62, -s * 0.1)
                k.quad((p[0], p[1], zz + 0.05), (e[0], e[1], zz), (t[0], t[1], zz - 0.02), (d[0], d[1], zz), rng.choice(cores))


def franja(b, a, c, y, h=0.8, seed=1, cores=('CavernMossDark', 'CavernMoss', 'CavernMossDark'), sai=0.03, camada='d', cima=0.16):
    rng = random.Random(seed)
    L = math.dist(a, c)
    n = max(2, round(L / 0.42))
    with b.frame(a[0], y, a[1], vento(a, c)):
        k = getattr(b, camada)
        for i in range(n):
            if rng.random() < 0.18: continue
            u0, u1 = L * i / n - 0.05, L * (i + 1) / n + 0.05
            d = h * rng.uniform(0.25, 1.0)
            cor, m = rng.choice(cores), (u0 + u1) / 2 + rng.uniform(-0.1, 0.1)
            k.pol([(u0, cima, sai - 0.02), (u0 + 0.02, -d * 0.45, sai + 0.01), (m, -d, sai), (u1 - 0.02, -d * 0.5, sai + 0.01), (u1, cima, sai - 0.02)], cor)


def entulho(b, x, y, z, r=1.6, n=14, big=0.7, seed=1, cores=('CastleStone', 'StoneBlock', 'CastleStoneDark', 'Concrete'), solido=True, monte_=True, po='CastleStoneDark', camada='d'):
    rng = random.Random(seed)
    k = getattr(b, camada)
    if monte_: k.blob((x, y - 0.03, z), (r * 0.78, big * 0.55, r * 0.7), po, 1, 0.14, seed, squash=0.0)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        s = big * (0.35 + 0.65 * rng.random() ** 1.6)
        alto = max(0.0, 1 - (d / (r * 0.8)) ** 2) * big * 0.45 if monte_ else 0.0
        with b.frame(x + math.cos(a) * d, y + alto + s * 0.2, z + math.sin(a) * d, rng.random() * 360, rng.uniform(-24, 24), rng.uniform(-24, 24)):
            w, h, e = s * rng.uniform(0.8, 1.5), s * rng.uniform(0.45, 0.75), s * rng.uniform(0.6, 1.0)
            k.tijolo(-w / 2, -h / 2, -e / 2, w / 2, h / 2, e / 2, rng.choice(cores))
            if solido and s > 0.5: b.solido(-w / 2, -h / 2, -e / 2, w / 2, h / 2, e / 2)
    if solido and monte_ and r > 1.0: b.casco([(x + math.cos(math.tau * i / 7) * r * 0.7 * f, y + yy, z + math.sin(math.tau * i / 7) * r * 0.62 * f) for i in range(7) for yy, f in ((-0.05, 1.0), (big * 0.42, 0.45))])


def rampa_entulho(b, x, z, yaw, y0, y1, w=3.0, comp=None, seed=1, cores=('CastleStone', 'StoneBlock', 'CastleStoneDark', 'Concrete'), pedras=0.8, tam=(0.16, 0.42)):
    rng = random.Random(seed)
    comp = comp or (y1 - y0) * 1.7
    with b.frame(x, y0, z, yaw):
        H, n, m = y1 - y0, max(3, round(comp / 0.9)), max(3, round(w / 0.9))
        g = [[(-w / 2 * (1.25 - 0.25 * j / n) + w * (1.25 - 0.25 * j / n) * i / m, max(-0.05, H * j / n - (0.55 * H * (1 - j / n) + 0.25 if i in (0, m) else 0) + (rng.uniform(-0.12, 0.12) if 0 < j < n else 0)), comp * j / n + (rng.uniform(-0.12, 0.12) if 0 < j < n else 0)) for i in range(m + 1)] for j in range(n + 1)]
        for j in range(n):
            for i in range(m):
                a, c, d, e = g[j][i], g[j + 1][i], g[j + 1][i + 1], g[j][i + 1]
                b.k.tri(a, c, d, cores[2] if (i + j) % 3 else cores[0])
                b.k.tri(a, d, e, cores[2] if (i * 2 + j) % 3 else cores[1])
        piso = lambda p: (p[0], -0.3, p[2])
        borda = [g[j][0] for j in range(n + 1)] + g[n][1:] + [g[j][m] for j in range(n - 1, -1, -1)]
        for p, q in zip(borda, borda[1:]): b.k.quad(piso(q), piso(p), p, q, cores[2])
        b.casco([(s * w * 0.5, yy, zz) for s in (-1, 1) for yy, zz in ((-0.05, -0.15), (H - 0.03, comp), (-0.05, comp))])
        for i in range(round(comp * w * pedras)):
            u, t = rng.uniform(-0.6, 0.6) * w, rng.random()
            s = rng.uniform(*tam)
            with b.frame(u, H * t + 0.02 - (0.35 * H * (1 - t) if abs(u) > w * 0.46 else 0), comp * t, rng.random() * 360, rng.uniform(-25, 25), rng.uniform(-25, 25)): b.d.tijolo(-s * 0.75, -s * 0.35, -s * 0.5, s * 0.75, s * 0.35, s * 0.5, rng.choice(cores))


def viga_caida(b, p, q, grosso=0.24, cor='WoodDark', queimada=False, camada='d', solido=True):
    p, q = Vector(p), Vector(q)
    d = q - p
    yaw, pitch = math.degrees(math.atan2(d.x, d.z)), -math.degrees(math.atan2(d.y, math.hypot(d.x, d.z)))
    c = (p + q) / 2
    with b.frame(c.x, c.y, c.z, yaw, pitch, 8):
        k = getattr(b, camada)
        k.box((0, 0, 0), (grosso, grosso, d.length), 'Soot' if queimada else cor, bevel=0.02)
        for i in range(3): k.tijolo(-grosso * 0.3 + i * grosso * 0.25, -grosso * 0.3, d.length / 2, -grosso * 0.2 + i * grosso * 0.25, grosso * 0.1, d.length / 2 + 0.12 + 0.1 * (i % 2), 'WoodLight', sem='t')
        if solido: b.solido(-grosso / 2, -grosso / 2, -d.length / 2, grosso / 2, grosso / 2, d.length / 2)


def cogumelos(b, x, y, z, r=0.5, n=5, h=0.4, seed=1, cor='FungusCap', brilho='FungusGlow', alcance=0.0, camada='d'):
    rng = random.Random(seed)
    k = getattr(b, camada)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        s = h * rng.uniform(0.45, 1.15)
        with b.frame(x + math.cos(a) * d, y, z + math.sin(a) * d, rng.random() * 360, rng.uniform(-12, 12)):
            k.tube((0, 0, 0), (0, s, 0), s * 0.12, s * 0.09, 5, 'FungusStem', (False, False))
            w = s * rng.uniform(0.36, 0.55)
            m = 7
            anel = lambda q, yy: [(math.cos(math.tau * j / m) * q, yy, math.sin(math.tau * j / m) * q) for j in range(m)]
            a0, a1 = anel(w, s * 0.92), anel(w * 0.62, s * 1.18)
            for j in range(m): k.quad(a0[(j + 1) % m], a0[j], a1[j], a1[(j + 1) % m], cor)
            k.pol(list(reversed(a1)), cor)
            b.g.pol(anel(w * 0.94, s * 0.925), brilho)
            for j in range(3):
                t = j * 2.1
                c0 = Vector((math.cos(t) * w * 0.86, s * 1.07, math.sin(t) * w * 0.86))
                o = Vector((-math.sin(t), 0, math.cos(t))) * w * 0.13
                u = Vector((-math.cos(t) * 0.55, 0.6, -math.sin(t) * 0.55)) * w * 0.2
                b.g.quad(c0 + o, c0 - o, c0 - o + u, c0 + o + u, brilho)
    if alcance > 0: luz(b, x, y + h * 1.4, z, brilho, alcance, 1.4, 0.05, 0.6)


def poca(b, x, y, z, r=1.0, cor='LumeTeal', brilha=True, seed=1, borda='CavernRockDark'):
    rng = random.Random(seed)
    pts = manchas(rng, r, 12)
    b.d.pol([(x + u * 1.16, y + 0.012, z + w * 1.16) for u, w in pts], borda)
    (b.g if brilha else b.d).pol([(x + u, y + 0.02, z + w) for u, w in pts], cor)


def raiz(b, pts, r=0.16, cor='RootDark', camada='d', solido=False):
    n = len(pts)
    getattr(b, camada).path(pts, [r * (1 - 0.75 * i / max(1, n - 1)) for i in range(n)], 6, cor)
    if solido:
        for p, q in zip(pts, pts[1:]): b.casco([Vector(w) + Vector(d) * r for w in (p, q) for d in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))])


def teia(b, x, y, z, yaw=0, s=0.9, camada='m', cor='ClothGray'):
    with b.frame(x, y, z, yaw):
        k = getattr(b, camada)
        for i in range(4):
            a = math.radians(i * 30)
            k.path([(0, 0, 0), (math.cos(a) * s * 0.5, -math.sin(a) * s * 0.55, 0), (math.cos(a) * s, -math.sin(a) * s, 0)], 0.006, 3, cor, (False, False), False)
        for q in (0.35, 0.6, 0.85): k.path([(math.cos(math.radians(i * 30)) * s * q, -math.sin(math.radians(i * 30)) * s * q * (0.93 if i in (1, 2) else 1), 0) for i in range(4)], 0.005, 3, cor, (False, False), False)


def estalactites(b, x, y, z, r=1.0, n=6, h=1.4, seed=1, cor='CavernRock', ponta=None, camada='d', sobe=False):
    rng = random.Random(seed)
    k = getattr(b, camada)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        s = h * rng.uniform(0.35, 1.0)
        px, pz, v = x + math.cos(a) * d, z + math.sin(a) * d, 1 if sobe else -1
        meio = (px + rng.uniform(-0.05, 0.05), y + v * s * 0.5, pz + rng.uniform(-0.05, 0.05))
        k.tube((px, y - v * 0.1, pz), meio, s * 0.16, s * 0.09, 6, cor, (False, False), False)
        k.tube(meio, (px, y + v * s, pz), s * 0.09, 0.005, 6, ponta or cor, (False, False), False)


def pedras(b, x, y, z, r=1.0, n=5, s=0.5, seed=1, cores=('CavernRock', 'CavernRockDark', 'CavernRockLight'), solido=True, camada='d'):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        t = s * rng.uniform(0.4, 1.1)
        getattr(b, camada).blob((x + math.cos(a) * d, y + t * 0.25, z + math.sin(a) * d), (t, t * 0.7, t * rng.uniform(0.7, 1.1)), rng.choice(cores), 0 if t < 0.4 else 1, 0.18, seed * 5 + i, False, solido and t > 0.4, 1.3)
