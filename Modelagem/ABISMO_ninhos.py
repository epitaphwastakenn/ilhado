from ABISMO_kit import *
from mathutils.bvhtree import BVHTree
import numpy as np

cinza = ('CavernRockLight', 'CavernRock', 'CavernRockDark')
clarao = Vector((0.35, 1.0, 0.45)).normalized()


def nuvem(centro, raios, seed, n=18, giro=(0, 0, 0), bruto=0.14):
    rng = np.random.default_rng(seed)
    m = turn(*giro).to_3x3()
    pts = []
    for i in range(n):
        y = 1 - 2 * (i + 0.5) / n
        r = math.sqrt(1 - y * y)
        a = math.pi * (3 - math.sqrt(5)) * i + seed
        d = Vector((math.cos(a) * r, y, math.sin(a) * r)) + Vector(rng.normal(0, bruto, 3))
        d.normalize()
        d *= rng.uniform(0.86, 1.08)
        pts.append(Vector(centro) + m @ Vector((d.x * raios[0], d.y * raios[1], d.z * raios[2])))
    return pts


def rocha(b, pts, tons=cinza, seed=1, solido=True, camada='k', verde=0.0, chao=None):
    rng = random.Random(seed)
    if chao is not None: pts = [Vector((p[0], max(chao, p[1]), p[2])) for p in pts]
    bm = bmesh.new()
    for p in pts: bm.verts.new(p)
    feito = bmesh.ops.convex_hull(bm, input=bm.verts)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    bmesh.ops.triangulate(bm, faces=bm.faces)
    k = getattr(b, camada)
    c = sum((v.co for v in bm.verts), Vector()) / len(bm.verts)
    for f in bm.faces:
        a, d, e = [v.co.copy() for v in f.verts]
        n = (d - a).cross(e - a)
        if n.length < 1e-7: continue
        n.normalize()
        if n.dot((a + d + e) / 3 - c) < 0: a, d, e, n = a, e, d, -n
        if chao is not None and max(a.y, d.y, e.y) <= chao + 0.01: continue
        v = n.dot(clarao) + rng.uniform(-0.1, 0.1)
        cor = tons[0] if v > 0.5 else tons[1] if v > -0.12 else tons[2]
        if n.y > 0.62 and rng.random() < verde: cor = 'CavernMoss' if rng.random() < 0.55 else 'CavernMossDark'
        k.tri(a, d, e, cor)
    if solido: b.casco([v.co.copy() for v in bm.verts])
    bm.free()


def pedregulho(b, centro, raios, seed, n=18, giro=(0, 0, 0), tons=cinza, solido=True, camada='k', verde=0.0, chao=-0.6, bruto=0.14): rocha(b, nuvem(centro, raios, seed, n, giro, bruto), tons, seed, solido, camada, verde, chao)


def agulha(b, x, z, h, r, seed, inclina=(0, 0), verde=0.2):
    rng = random.Random(seed)
    n = 8
    with b.frame(x, 0, z, 0, inclina[0], inclina[1]):
        lados = [rng.uniform(0.78, 1.16) for _ in range(n)]
        giro_ = rng.random() * math.tau
        perfil = [(-0.08, 1.12), (0.1, 1.0), (0.27, 0.8), (0.45, 0.62), (0.62, 0.47), (0.78, 0.3), (0.92, 0.14)]
        aneis = [[Vector((math.sin(giro_ + math.tau * i / n + 0.16 * j) * r * q * lados[i] * rng.uniform(0.9, 1.12), h * t + rng.uniform(-0.03, 0.03) * h, math.cos(giro_ + math.tau * i / n + 0.16 * j) * r * q * lados[i] * rng.uniform(0.9, 1.12))) for i in range(n)] for j, (t, q) in enumerate(perfil)]
        bico = Vector((rng.uniform(-0.1, 0.1) * r, h, rng.uniform(-0.1, 0.1) * r))
        for j, (a, c) in enumerate(((0, 2), (1, 3), (2, 4), (3, 5), (4, 6))):
            pts = aneis[a] + aneis[a + 1] + aneis[c] + ([bico] if c == 6 else [])
            rocha(b, pts, seed=seed + j, verde=verde)
        for i in range(3):
            a = giro_ + math.tau * (i + rng.uniform(-0.2, 0.2)) / 3
            t = rng.uniform(0.12, 0.5)
            rk = r * (1.05 - t)
            q = Vector((math.sin(a) * rk * 0.72, h * t, math.cos(a) * rk * 0.72))
            pedregulho(b, q, (r * 0.34, h * rng.uniform(0.09, 0.15), r * 0.34), seed + 20 + i, 14, (rng.random() * 360, 0, 0), solido=False, verde=verde, chao=None)
        return [b.mat @ Vector((0, h * f, 0)) for f in (0.24, 0.5, 0.8)]


def arvore_de(b):
    b.k.bm.normal_update()
    return BVHTree.FromBMesh(b.k.bm)


def teto_em(arvore, x, z, de=1.2):
    p, n, _, _ = arvore.ray_cast(Vector((x, de, z)), Vector((0, 1, 0)))
    return None if p is None or abs(n.y) < 0.62 else p.y


def goteiras(b, arvore, x, z, r, n, h, seed, cor='CavernRock', ponta_='CavernRockLight', baixo=4.6):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        px, pz = x + math.cos(a) * d, z + math.sin(a) * d
        y = teto_em(arvore, px, pz)
        if y is None or y < baixo or y > 8: continue
        s = h * rng.uniform(0.4, 1.0)
        meio = (px + rng.uniform(-0.05, 0.05), y - s * 0.5, pz + rng.uniform(-0.05, 0.05))
        b.d.tube((px, y + 0.3, pz), meio, s * 0.2 + 0.05, s * 0.1, 6, cor, (False, False), False)
        b.d.tube(meio, (px, y - s, pz), s * 0.1, 0.006, 6, ponta_, (False, False), False)


def lona(k, linhas, cor, avesso=None):
    for a, c in zip(linhas, linhas[1:]):
        for i in range(len(a) - 1):
            k.quad(a[i], a[i + 1], c[i + 1], c[i], cor)
            k.quad(a[i + 1], a[i], c[i], c[i + 1], avesso or cor)


def barraca_rasgada(b, x, y, z, yaw=0, cor='ClothKhaki', dentro='ClothBrown', seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        for zz, tomba in ((-1.2, 0.0), (1.15, 0.34)):
            b.d.tube((0, -0.05, zz), (tomba, 1.62 - abs(tomba) * 0.7, zz), 0.035, None, 6, 'WoodDark')
            for s in (-1, 1): b.d.tube((s * 1.15, -0.05, zz + 0.05), (tomba * 0.9, 1.56 - abs(tomba) * 0.7, zz), 0.022, None, 5, 'WoodDark')
        for s in (-1, 1):
            linhas = []
            for i in range(5):
                t = i / 4
                topo = 1.58 - 0.24 * math.sin(math.pi * t) * 0.5 - 0.24 * t
                rasgo = 0.55 if s > 0 and i in (3, 4) else 0.0
                linhas.append([(0.3 * t, topo, -1.2 + 2.35 * t), (s * 0.62 + 0.12 * t, topo * 0.52 - 0.05 + rng.uniform(-0.04, 0.04), -1.2 + 2.35 * t), (s * (1.2 - rasgo * 0.7), 0.02 + rasgo + rng.uniform(0, 0.05), -1.2 + 2.35 * t + rng.uniform(-0.06, 0.06))])
            lona(b.d, linhas, cor, dentro)
        b.d.box((-0.42, 0.09, -0.1), (0.62, 0.14, 1.7), 'ClothRed', bevel=0.05)
        b.d.box((-0.42, 0.17, -0.82), (0.44, 0.12, 0.28), 'ClothWhite', bevel=0.05)
        b.solido(-1.05, 0, -1.25, -0.95, 1.0, 1.15)


def capacete(b, x, y, z, yaw=0, tomba=0, aceso=True, cor='ClothYellow'):
    with b.frame(x, y, z, yaw, tomba):
        anel = lambda r, yy, n=10: [(math.sin(math.tau * i / n) * r, yy, math.cos(math.tau * i / n) * r * 1.12) for i in range(n)]
        linhas = [anel(0.19, 0.0), anel(0.155, 0.01), anel(0.15, 0.07), anel(0.11, 0.13), anel(0.04, 0.155)]
        for a, c in zip(linhas, linhas[1:]):
            for i in range(10): b.d.quad(a[i], a[(i + 1) % 10], c[(i + 1) % 10], c[i], cor)
        b.d.pol(linhas[-1], cor)
        b.d.pol(linhas[0][::-1], 'Black')
        b.d.tube((0, 0.08, 0.15), (0, 0.075, 0.21), 0.035, 0.045, 8, 'MetalDark')
        (b.g if aceso else b.d).tube((0, 0.075, 0.21), (0, 0.075, 0.215), 0.036, None, 8, 'Flash' if aceso else 'Glass')


def fogueira_apagada(b, x, y, z, seed=1):
    rng = random.Random(seed)
    for i in range(9):
        a = math.tau * i / 9
        pedregulho(b, (x + math.cos(a) * 0.55, y + 0.05, z + math.sin(a) * 0.55), (0.17, 0.13, 0.15), seed + i, 9, (rng.random() * 360, 0, 0), camada='d', solido=False, chao=-0.1)
    b.d.pol([(x + math.sin(math.tau * i / 10) * 0.46, y + 0.02, z + math.cos(math.tau * i / 10) * 0.46) for i in range(10)], 'Soot')
    for i in range(5):
        a = i * 1.3
        b.d.tube((x + math.cos(a) * 0.4, y + 0.05, z + math.sin(a) * 0.4), (x - math.cos(a) * 0.1, y + 0.24, z - math.sin(a) * 0.1), 0.05, 0.035, 6, 'Soot' if i % 2 else 'WoodDark')


def ossada(b, x, y, z, seed=1, n=6, r=0.7):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        with b.frame(x + math.cos(a) * d, y + 0.04, z + math.sin(a) * d, rng.random() * 360, rng.uniform(-8, 8)):
            c = rng.uniform(0.18, 0.36)
            b.d.tube((0, 0, -c / 2), (0, 0, c / 2), 0.022, None, 5, 'OldBone')
            for s in (-1, 1):
                for q in (-1, 1): b.d.blob((q * 0.022, 0, s * c / 2), (0.032, 0.026, 0.034), 'OldBone', 0)


def poleiro(b, x, y, z, r, seed):
    rng = random.Random(seed)
    b.d.pol([(x + u * 1.5, y + 0.008, z + w * 1.5) for u, w in manchas(rng, r, 11)], 'CavernRockDark')
    b.d.pol([(x + u, y + 0.016, z + w) for u, w in manchas(rng, r * 0.94, 11)], 'Soot')
    for i in range(12):
        a, d = rng.random() * math.tau, r * 1.35 * math.sqrt(rng.random())
        s = r * rng.uniform(0.05, 0.17) * (1.2 - 0.5 * d / r)
        px, pz = x + math.cos(a) * d, z + math.sin(a) * d
        b.d.pol([(px + u, y + 0.024 + 0.001 * i, pz + w) for u, w in manchas(rng, s, 7)], 'Soil' if i % 2 else 'Mud')


def ninho_morcego():
    comeca()
    b = bloco('lapa')
    pes = [((-7.6, 1.6, 1.0), (2.5, 3.4, 2.7), 11), ((-8.5, 4.4, -1.6), (2.4, 4.3, 2.7), 12), ((-6.5, 3.0, -4.6), (2.7, 5.4, 2.4), 13), ((-2.8, 3.3, -6.9), (2.9, 5.6, 1.9), 14), ((1.6, 3.2, -7.3), (2.9, 5.8, 1.9), 15), ((6.0, 3.4, -5.4), (2.9, 5.9, 2.7), 16), ((8.5, 3.0, -1.4), (2.3, 5.6, 2.6), 17), ((9.0, 1.0, 1.7), (1.7, 2.2, 1.8), 18), ((-10.0, 1.0, -4.2), (1.7, 2.3, 1.9), 19), ((4.0, 1.0, -9.2), (2.1, 2.0, 1.5), 20)]
    for q, r, i in pes: pedregulho(b, q, r, i, 26, (i * 40, 0, 0), verde=0.3, bruto=0.1)
    teto = [((-5.8, 7.4, -1.2), (4.4, 1.8, 4.0), 21), ((-1.4, 7.9, -3.6), (4.5, 1.9, 3.9), 22), ((3.4, 7.8, -3.4), (4.4, 1.8, 3.9), 23), ((7.0, 7.3, -0.6), (3.5, 1.8, 3.8), 24), ((-2.7, 7.7, 1.8), (3.8, 1.55, 2.8), 25), ((3.7, 7.6, 2.1), (3.7, 1.5, 2.9), 26), ((0.8, 9.4, -2.6), (3.8, 1.6, 3.2), 27), ((-4.6, 9.0, -3.0), (2.4, 1.1, 2.2), 28)]
    for q, r, i in teto: pedregulho(b, q, r, i, 26, (i * 33, 0, 0), verde=0.75, chao=None)
    arvore = arvore_de(b)
    d = bloco('lapa_dentro')
    for i, (x, z, r, n, h) in enumerate(((-6.4, 1.8, 1.4, 8, 1.5), (-3.4, 3.4, 1.5, 8, 1.1), (3.9, 3.9, 1.6, 9, 1.2), (6.9, 1.8, 1.3, 7, 1.4), (-6.8, -2.2, 1.2, 6, 1.3), (6.9, -2.8, 1.2, 6, 1.4), (0.5, 2.9, 1.2, 5, 0.8), (-0.8, -5.0, 1.6, 7, 1.7), (4.2, -5.0, 1.3, 6, 1.2))): goteiras(d, arvore, x, z, r, n, h, 50 + i)
    for i, (x, z, h) in enumerate(((-5.4, 2.0, 0.8), (6.2, 1.9, 0.9), (-4.6, -3.7, 1.0), (4.9, -4.1, 0.8), (-0.6, -5.2, 1.1))): estalactites(d, x, 0.0, z, 0.6, 5, h, 70 + i, 'CavernRock', 'CavernRockLight', sobe=True)
    for i, (x, z, n, r) in enumerate(((-5.4, -1.2, 6, 0.6), (5.8, -1.8, 6, 0.55), (0.4, -4.4, 7, 0.65))): cristais(d, x, (teto_em(arvore, x, z) or 6) + 0.05, z, r, 0.8, n, ('LumeCyan', 'LumeBlue', 'VeilBlue'), 'LumeCyan', i * 80, 180, 0, 90 + i, 'CavernRockDark', 0.3, 8.0 if i < 2 else 9.0, False)
    for i, (x, z, r) in enumerate(((-3.2, -1.0, 0.8), (0.8, -2.0, 1.0), (3.6, -0.2, 0.75), (-0.8, 1.7, 0.6), (5.2, -2.6, 0.55))): poleiro(d, x, 0, z, r, 30 + i)
    luz(d, 0.6, 0.9, -1.4, 'LumeTeal', 9, 1.3, 0.05, 0.5)
    barraca_rasgada(d, -4.3, 0, -2.7, 42, seed=3)
    e = bloco('lapa_coisas')
    pedregulho(e, (1.7, 0.16, -5.0), (0.62, 0.36, 0.5), 61, 13, camada='d', chao=-0.1)
    mer(e, 'esqueleto', 1.7, 0.02, -4.55, 0, 3, pose='sentado', roupa='nenhuma')
    capacete(e, 2.6, 0.0, -3.7, -20, 14)
    luz(e, 2.6, 0.42, -3.3, 'TorchGlow', 6.0, 1.7, 0.22, 2.2)
    caixa(e, 3.3, 0, -3.8, 340, 'mina')
    caixa(e, -4.4, 0, 0.5, 80, 'mina')
    caixote(e, 4.8, 0, -3.3, 25, seed=4)
    ossada(e, 0.4, 0, -0.4, 5, 7, 1.0)
    ossada(e, -2.0, 0, -4.1, 8, 5, 0.8)
    f = bloco('lapa_fora')
    fogueira_apagada(f, 1.4, 0, 5.4, 7)
    for i, (x, z, r, q) in enumerate(((-10.2, 4.6, 1.5, 0.95), (10.4, 4.6, 1.3, 0.8), (-11.4, -6.6, 1.6, 1.0), (10.8, -6.4, 1.7, 1.0), (-0.6, -10.4, 1.4, 0.8))): pedras(f, x, 0, z, r, 5, q, 110 + i)
    for i, (x, z, r) in enumerate(((-6.2, 4.8, 1.2), (7.4, 5.4, 1.1), (-10.8, 0.6, 1.0), (11.2, -1.0, 1.2), (3.2, 7.8, 0.9), (-3.4, 8.2, 1.0))): musgo(f, x, 0, z, r, 130 + i)
    saque(f, 0.2, 0, 6.8, 0, 'General')
    saque(d, -2.2, 0, -4.9, 0, 'Tools')
    for x, z, r in ((-7.8, -1.6, 3.6), (7.8, -2.4, 3.6), (0, -7.0, 3.6)): f.marca('tronco', '', x, 0, z, 0, r)
    f.marca('marca', 'CavernRockLight', 0, 0, -1.6, 0, 19, 1, 19)
    f.marca('vista', 'frente', 0, 1.7, 12, 180)
    f.marca('vista', 'dentro', 0, 1.7, 3, 180)
    return ('ninho_morcego', [((3.4, 1.7, 13.5), (0, 3.6, -1), 22), ((-2.5, 1.6, 4.2), (1.0, 3.0, -4), 18), ((-14, 6.5, 11), (0, 3.4, -1), 26), ((0.8, 1.2, 0.6), (0.2, 6.6, -2.6), 15)])


def geodo_partido(b, x, y, z, yaw, R, abre=118, seed=1, solido=True):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        n, m = 13, 7
        fora, dentro = [], []
        for j in range(m + 1):
            f = math.radians(-24 + 104 * j / m)
            a0, a1 = [], []
            for i in range(n + 1):
                t = i / n
                meia = 180 - abre / 2 * (1 - 0.42 * (j / m) ** 2)
                a = math.radians(180 - meia + 2 * meia * t)
                corte = rng.uniform(-0.05, 0.05) if 0 < i < n else rng.uniform(-0.12, 0.12)
                q = Vector((math.sin(a + corte) * math.cos(f), math.sin(f), math.cos(a + corte) * math.cos(f)))
                borda_ = 1.0 if i in (0, n) or j == m else 0.0
                bojo = 0.1 * math.sin(a * 3 + seed) * math.cos(f * 4 + a) + rng.uniform(-0.055, 0.055)
                a0.append(q * R * (1 + bojo) + Vector((rng.uniform(-0.3, 0.3), rng.uniform(-0.32, 0.4), rng.uniform(-0.3, 0.45))) * borda_)
                a1.append(q * R * 0.8 * (1 + rng.uniform(-0.03, 0.03)))
            fora.append(a0)
            dentro.append(a1)
        def pele(g, tons, lado):
            for j in range(m):
                for i in range(n):
                    q = (g[j][i], g[j][i + 1], g[j + 1][i + 1], g[j + 1][i])
                    for tri in ((q[0], q[1], q[2]), (q[0], q[2], q[3])):
                        a, c, e = tri
                        nn = (c - a).cross(e - a).normalized()
                        fora_ = (a + c + e) / 3 * lado
                        if nn.dot(fora_) < 0: a, c, e, nn = a, e, c, -nn
                        v = nn.dot(clarao) + rng.uniform(-0.12, 0.12)
                        b.k.tri(a, c, e, tons[0] if v > 0.45 else tons[1] if v > -0.15 else tons[2])
        pele(fora, cinza, 1)
        pele(dentro, ('GeodePink', 'GeodePurple', 'LumeViolet'), -1)
        borda = [(fora[j][0], dentro[j][0]) for j in range(m + 1)] + [(fora[m][i], dentro[m][i]) for i in range(1, n + 1)] + [(fora[j][n], dentro[j][n]) for j in range(m - 1, -1, -1)]
        for (a, c), (e, g) in zip(borda, borda[1:]):
            for p in ((a, e, g), (a, g, c)):
                b.k.tri(*p, 'CastleStoneLight')
                b.k.tri(p[0], p[2], p[1], 'CastleStoneLight')
        for j in range(1, m):
            for i in range(1, n):
                if rng.random() < 0.22: continue
                p = dentro[j][i]
                alvo = p * rng.uniform(0.3, 0.62) + Vector((rng.uniform(-0.12, 0.12), rng.uniform(0, 0.2), rng.uniform(-0.12, 0.12))) * R
                d = alvo - p
                comp = min(d.length, R * rng.uniform(0.14, 0.42))
                d.normalize()
                for w in range(3):
                    viva = w == 0 and rng.random() < 0.28
                    lado = Vector((rng.uniform(-1, 1), rng.uniform(-1, 1), rng.uniform(-1, 1))) * R * 0.09 * w
                    size = comp * (1.0 if w == 0 else rng.uniform(0.35, 0.65))
                    ponta(b.g if viva else b.c, p + lado - d * 0.12, p + lado * 1.7 + d * size, size * rng.uniform(0.12, 0.17) + 0.03, 'GeodePurple' if viva else rng.choice(('GeodePurple', 'LumeViolet', 'GeodePink', 'GeodePurple')), rng)
        if solido:
            for i in range(0, n, 2):
                for j0, j1 in ((0, 3), (3, 5), (5, m)): b.casco([g[j][k] for g in (fora, dentro) for j in (j0, j1) for k in (i, min(n, i + 2))] + [fora[(j0 + j1) // 2][min(n, i + 1)]])


def ponta(k, a, c, r, cor, rng, n=6):
    a, c = Vector(a), Vector(c)
    d = (c - a).normalized()
    u = d.cross(Vector((0.3, 0.9, 0.2))).normalized()
    v = d.cross(u)
    t = rng.random() * math.tau
    anel = lambda f, q: [a + (c - a) * f + (u * math.cos(t + math.tau * i / n) + v * math.sin(t + math.tau * i / n)) * r * q for i in range(n)]
    p, q = anel(0, 0.78), anel(0.5, 1.0)
    for i in range(n):
        j = (i + 1) % n
        for tri in ((p[i], p[j], q[j]), (p[i], q[j], q[i]), (q[i], q[j], c)):
            m = (tri[0] + tri[1] + tri[2]) / 3
            nn = (tri[1] - tri[0]).cross(tri[2] - tri[0])
            eixo = a + d * (m - a).dot(d)
            k.tri(*(tri if nn.dot(m - eixo) > 0 else (tri[0], tri[2], tri[1])), cor)


def sulco(b, pts, w=0.3, seed=1):
    rng = random.Random(seed)
    n = len(pts)
    lado = []
    for i, p in enumerate(pts):
        a, c = Vector((*pts[max(0, i - 1)], 0)), Vector((*pts[min(n - 1, i + 1)], 0))
        d = (c - a).normalized()
        largo = w * math.sin(math.pi * (i + 0.25) / (n - 0.5)) ** 0.5
        lado.append((Vector((p[0] - d.y * largo * rng.uniform(0.7, 1.25), 0.014, p[1] + d.x * largo * rng.uniform(0.7, 1.25))), Vector((p[0] + d.y * largo * rng.uniform(0.7, 1.25), 0.014, p[1] - d.x * largo * rng.uniform(0.7, 1.25)))))
    for (a, c), (e, g) in zip(lado, lado[1:]):
        f = b.d.quad(a, c, g, e, 'CavernRockDark')
        f.normal_update()
        if f.normal.y < 0: f.normal_flip()
    for a, c in lado[1:-1]:
        for q in (a, c):
            if rng.random() < 0.75: pedregulho(b, (q.x + rng.uniform(-0.12, 0.12), 0.02, q.z + rng.uniform(-0.12, 0.12)), (rng.uniform(0.08, 0.2), rng.uniform(0.05, 0.11), rng.uniform(0.08, 0.18)), rng.randrange(999), 8, (rng.random() * 360, 0, 0), camada='d', solido=False, chao=-0.05)


def casulo(b, x, z, yaw, s, seed):
    rng = random.Random(seed)
    with b.frame(x, 0, z, yaw, 0, 0, s):
        for i in range(3):
            pedregulho(b, (0, 0.34 + 0.04 * i, -0.5 + i * 0.5), (0.62 - 0.07 * abs(i - 1), 0.4, 0.34), seed + i, 13, (0, -14 + i * 14, 0), camada='d', solido=False, chao=-0.05)
        for i in range(4):
            a = rng.uniform(-0.7, 0.7)
            raiz_ = Vector((math.sin(a) * 0.45, 0.62, rng.uniform(-0.6, 0.6)))
            ponta(b.c, raiz_, raiz_ + Vector((math.sin(a) * 0.3, 0.34, rng.uniform(-0.1, 0.1))), 0.075, rng.choice(('GeodePurple', 'LumeViolet')), rng, 5)
        b.casco([(sx * 0.6, yy, zz) for sx in (-1, 1) for yy in (0, 0.7) for zz in (-0.8, 0.8)])


def ninho_cristal():
    comeca()
    b = bloco('geodo')
    geodo_partido(b, 0, 1.15, -1.6, 0, 4.3, 122, 3)
    with b.frame(0, 0, -1.6):
        cristais(b, 0, 0.0, -1.7, 1.5, 2.7, 10, ('GeodePink', 'GeodePurple', 'LumeViolet'), 'GeodePink', 0, 0, 0, 5, 'CavernRockDark', 0.3, 13, True, 40)
        cristais(b, -2.2, 0.0, -0.5, 0.9, 1.5, 7, ('GeodePurple', 'LumeViolet'), 'GeodePink', 30, 0, 0, 6, 'CavernRockDark', 0.3, 0, True, 44)
        cristais(b, 2.3, 0.0, -0.7, 0.8, 1.2, 6, ('GeodePurple', 'GeodePink'), 'GeodePink', 80, 0, 0, 7, 'CavernRockDark', 0.3, 0, False, 44)
        poca(b, 0.3, 0.0, 1.0, 1.5, 'GeodePurple', True, 4)
    caixa(b, 1.2, 0, -1.6, 10, 'mina')
    for i, (a, d, r) in enumerate(((58, 4.7, 1.0), (92, 5.0, 1.3), (128, 5.0, 1.1), (164, 5.1, 1.4), (200, 5.0, 1.2), (236, 5.0, 1.4), (270, 4.9, 1.1), (303, 4.7, 1.0))):
        t = math.radians(a)
        pedregulho(b, (math.sin(t) * d, 0.1, -1.6 + math.cos(t) * d), (r, r * 0.8, r), 160 + i, 16, (i * 50, 0, 0), verde=0.3, solido=i % 2 == 1)
    c = bloco('volta')
    for i, (a, d, r, h) in enumerate(((36, 9.4, 1.5, 3.4), (84, 8.4, 1.1, 2.2), (128, 9.8, 1.7, 3.9), (176, 9.2, 1.2, 2.4), (222, 9.7, 1.6, 3.5), (268, 8.6, 1.1, 2.3), (318, 9.6, 1.4, 3.1))):
        t = math.radians(a)
        x, z = math.sin(t) * d, math.cos(t) * d
        cristais(c, x, 0, z, r, h, 9, ('GeodePurple', 'LumeViolet', 'GeodePink') if i % 2 else ('GeodePink', 'GeodePurple', 'LumeViolet'), 'GeodePurple', a, 0, 0, 40 + i, 'CavernRockDark', 0.18, 8.5 if i % 3 == 0 else 0, True, 38)
        pedras(c, x * 1.18, 0, z * 1.18, 1.3, 4, 0.8, 60 + i, solido=False)
    rng = random.Random(9)
    for i, (p, q, dobra) in enumerate((((-6.4, 5.0), (6.6, 6.2), 1.2), ((5.8, -6.6), (-5.2, 5.6), -7.5), ((7.2, 1.8), (1.4, 8.8), 1.0), ((-8.6, 1.6), (-2.6, 9.0), -1.0))):
        pts = []
        for k in range(9):
            t = k / 8
            m = math.sin(math.pi * t) * dobra
            dx, dz = q[0] - p[0], q[1] - p[1]
            L = math.hypot(dx, dz)
            pts.append((p[0] + dx * t - dz / L * m, p[1] + dz * t + dx / L * m))
        sulco(c, pts, 0.24 + 0.03 * i, 140 + i)
    e = bloco('mudas')
    casulo(e, -4.6, 3.4, 30, 1.0, 81)
    casulo(e, 6.4, -2.2, 110, 0.85, 82)
    casulo(e, 3.2, 6.4, -40, 0.7, 83)
    for i, (x, z, r) in enumerate(((-3.0, 5.6, 0.9), (4.6, 3.2, 1.1), (-6.6, -1.6, 0.9), (0.4, 7.4, 0.8), (6.8, 5.2, 0.7), (-2.4, 2.6, 0.7))):
        for k in range(7):
            a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
            p = Vector((x + math.cos(a) * d, 0.02, z + math.sin(a) * d))
            s = rng.uniform(0.1, 0.3)
            w = rng.random() * math.tau
            ponta(e.g if k % 3 == 0 else e.c, p, p + Vector((math.cos(w) * s, s * rng.uniform(0.05, 0.5), math.sin(w) * s)), s * 0.24, rng.choice(('GeodePink', 'GeodePurple', 'LumeViolet')), rng, 5)
    g = bloco('escavacao')
    mer(g, 'vagonete', -5.4, 0, 6.8, 62, 2)
    with g.frame(3.6, 0, 1.9, 214):
        viga_caida(g, (0, 0.05, 0), (1.9, 1.5, 0.3), 0.13)
        g.d.tube((0.4, 0.03, 0.9), (1.2, 0.05, 1.3), 0.025, None, 6, 'WoodDark')
        g.d.path([(1.02, 0.05, 1.5), (1.2, 0.08, 1.3), (1.5, 0.05, 1.2)], [0.01, 0.035, 0.01], 5, 'MetalLight')
    capacete(g, 2.4, 0, 3.4, 120, 30)
    luz(g, 2.4, 0.5, 3.8, 'TorchGlow', 6, 1.5, 0.2, 2.0)
    caixa(g, -3.6, 0, 7.6, 160, 'mina')
    saque(g, 4.6, 0, 5.2, 0, 'Tools')
    saque(g, -6.6, 0, 2.6, 0, 'General')
    g.marca('tronco', '', 0, 0, -2, 0, 4)
    g.marca('marca', 'GeodePurple', 0, 0, -1.6, 0, 9, 1, 9)
    g.marca('vista', 'frente', 1, 1.7, 13, 180)
    return ('ninho_cristal', [((4.6, 1.7, 13.5), (0, 2.2, -1), 22), ((-1.4, 1.6, 5.0), (0.2, 2.2, -3), 18), ((-13, 7.5, 12), (0, 1.4, 0), 26), ((8.4, 1.6, 1.6), (0, 1.8, -1.6), 20)])


def chapeu(b, x, y, z, R, H, alto, tons=('FungusCap', 'FungusCapDark'), seed=1, tomba=(0, 0), pintas=9, solido=True, camada='k', haste=0.34, saia=True):
    rng = random.Random(seed)
    k = getattr(b, camada)
    n = 16
    with b.frame(x, y, z, rng.random() * 360, tomba[0], tomba[1]):
        anel = lambda r, yy, ond=0.0: [(math.sin(math.tau * i / n) * r * (1 + ond * math.sin(3 * math.tau * i / n + seed)), yy + ond * R * 0.5 * math.cos(2 * math.tau * i / n + seed), math.cos(math.tau * i / n) * r * (1 + ond * math.sin(3 * math.tau * i / n + seed))) for i in range(n)]
        h0 = alto - H
        caule = [anel(R * haste * 1.35, -0.1), anel(R * haste * 1.12, h0 * 0.16), anel(R * haste * 0.92, h0 * 0.55), anel(R * haste, h0 * 1.02)]
        for a, c in zip(caule, caule[1:]):
            for i in range(n): k.quad(a[i], a[(i + 1) % n], c[(i + 1) % n], c[i], 'FungusStem')
        if saia:
            a, c = anel(R * haste * 1.02, h0 * 0.74), anel(R * haste * 1.75, h0 * 0.58, 0.06)
            for i in range(n):
                k.quad(a[(i + 1) % n], a[i], c[i], c[(i + 1) % n], 'OldBone')
                k.quad(a[i], a[(i + 1) % n], c[(i + 1) % n], c[i], 'FungusStem')
        perfil = [(1.0, 0.0), (1.03, 0.1), (0.97, 0.3), (0.82, 0.58), (0.58, 0.82), (0.3, 0.96), (0.08, 1.0)]
        copa = [anel(R * r, h0 + H * v, 0.03 * (1 - v)) for r, v in perfil]
        for m, (a, c) in enumerate(zip(copa, copa[1:])):
            for i in range(n): k.quad(a[i], a[(i + 1) % n], c[(i + 1) % n], c[i], tons[1] if m == 0 or (m == 1 and i % 3 == 0) else tons[0])
        k.pol(copa[-1], tons[0])
        for i in range(n):
            t0, t1 = math.tau * i / n, math.tau * (i + 1) / n
            p = lambda t, r, yy: (math.sin(t) * R * r, h0 + yy, math.cos(t) * R * r)
            b.g.quad(copa[0][(i + 1) % n], copa[0][i], p(t0, haste * 0.95, H * 0.16), p(t1, haste * 0.95, H * 0.16), 'FungusGlow' if i % 2 else 'LumeTeal')
        for i in range(pintas):
            v = rng.uniform(0.16, 0.86)
            r = np.interp(v, [q[1] for q in perfil], [q[0] for q in perfil])
            t = math.tau * i / pintas + rng.uniform(-0.3, 0.3)
            c = Vector((math.sin(t) * R * r, h0 + H * v, math.cos(t) * R * r))
            fora = Vector((c.x / R, (c.y - h0) / H * 0.9 + 0.15, c.z / R)).normalized()
            u = fora.cross(Vector((0.1, 1, 0.2))).normalized()
            w = fora.cross(u)
            s = R * rng.uniform(0.07, 0.15)
            pts = [c + fora * 0.022 + (u * math.cos(math.tau * q / 7) + w * math.sin(math.tau * q / 7)) * s for q in range(7)]
            f = b.g.pol(pts, 'FungusGlow')
            f.normal_update()
            if f.normal.dot(b.mat.to_3x3() @ fora) < 0: f.normal_flip()
        if solido:
            b.casco([(math.cos(math.tau * i / 8) * R * haste * f, yy, math.sin(math.tau * i / 8) * R * haste * f) for i in range(8) for yy, f in ((-0.1, 1.3), (h0, 0.95))])
            b.casco([(math.cos(math.tau * i / 10) * R * f, h0 + yy, math.sin(math.tau * i / 10) * R * f) for i in range(10) for yy, f in ((0.0, 1.0), (H * 0.5, 0.88), (H * 0.95, 0.32))])


def ninho_cogumelo():
    comeca()
    b = bloco('roda')
    rng = random.Random(12)
    for i in range(11):
        a = math.tau * i / 11 + rng.uniform(-0.09, 0.09)
        d = 9.6 + rng.uniform(-0.7, 0.8)
        R = rng.uniform(0.95, 1.35)
        chapeu(b, math.sin(a) * d, 0, math.cos(a) * d, R, R * rng.uniform(0.62, 0.78), R * rng.uniform(1.42, 1.72), seed=20 + i, tomba=(rng.uniform(-6, 6), rng.uniform(-6, 6)), pintas=8 + i % 4)
    for i, (x, z, R, alto, t) in enumerate(((-12.2, -5.6, 2.3, 7.2, (5, -6)), (-10.4, -9.4, 1.6, 4.6, (-4, -9)), (12.4, -6.2, 2.0, 6.0, (3, 7)), (11.6, 6.4, 1.5, 4.0, (-6, 6)))): chapeu(b, x, 0, z, R, R * 0.62, alto, ('FungusCapDark', 'FungusCap') if i % 2 else ('FungusCap', 'FungusCapDark'), 40 + i, t, 12, haste=0.2)
    for i in range(3): luz(b, (-6, 6, 0.5)[i], 1.5, (4, 3, -8)[i], 'FungusGlow', 10, 1.5, 0.05, 0.4)
    c = bloco('tapete')
    for i in range(12):
        a, d = rng.random() * math.tau, 8.6 * math.sqrt(rng.random())
        musgo(c, math.cos(a) * d, 0.0008 * i, math.sin(a) * d, rng.uniform(1.0, 2.1), 60 + i)
    for i in range(13):
        a, d = math.tau * i / 13 + 0.2, rng.choice((5.2, 7.2, 11.2, 12.2)) + rng.uniform(-0.5, 0.5)
        cogumelos(c, math.sin(a) * d, 0, math.cos(a) * d, 0.8, 6, rng.uniform(0.35, 0.75), 80 + i)
    e = bloco('isca')
    fogueira_apagada(e, 0, 0, 0, 3)
    barraca_rasgada(e, -2.9, 0, -1.8, 58, 'ClothOrange', 'ClothBrown', 5)
    for i, (x, z, yaw) in enumerate(((1.9, 0.6, 96), (0.4, 2.1, 10))):
        with e.frame(x, 0.2, z, yaw):
            e.d.tube((-0.75, 0, 0), (0.75, 0, 0), 0.2, 0.17, 8, 'WoodDark')
            e.solido(-0.75, -0.2, -0.18, 0.75, 0.18, 0.18)
    caixa(e, 2.5, 0, -1.6, -40, 'mina')
    caixa(e, -1.0, 0, -3.1, 20, 'mina')
    caixote(e, 3.3, 0, -0.6, 15, seed=6)
    capacete(e, 1.4, 0, 1.5, 200, 24)
    luz(e, 1.3, 0.5, 1.3, 'TorchGlow', 6.5, 1.6, 0.2, 2.0)
    cogumelos(e, -2.9, 0, -0.4, 0.5, 6, 0.42, 91)
    cogumelos(e, 2.2, 0.36, 0.7, 0.24, 5, 0.22, 92)
    cogumelos(e, 2.6, 0.5, -1.7, 0.26, 4, 0.2, 93)
    saque(e, 0.9, 0, -2.2, 0, 'General')
    saque(e, -3.4, 0, 1.6, 0, 'Pharmacy')
    e.marca('marca', 'FungusCap', 0, 0, 0, 0, 20, 1, 20)
    e.marca('vista', 'frente', 0, 1.7, 13.5, 180)
    return ('ninho_cogumelo', [((4.0, 1.7, 14.5), (0, 1.2, 0), 22), ((-3.0, 1.6, 5.6), (1.6, 1.0, -3), 18), ((-14, 8.0, 13), (0, 0.8, 0), 26), ((3.4, 1.6, -4.4), (-3.0, 1.3, 6), 20)])


def fio(b, a, c, cai=0.0, r=0.013, n=6, cor='LumeWhite', vivo=True):
    a, c = Vector(a), Vector(c)
    pts = [a.lerp(c, i / n) - Vector((0, math.sin(math.pi * i / n) * cai, 0)) for i in range(n + 1)]
    (b.g if vivo else b.d).path(pts, r, 3, cor, (False, False), False)
    return pts


def teia_grande(b, ancoras, centro, voltas=9, seed=1, r=0.012):
    rng = random.Random(seed)
    centro = Vector(centro)
    raios = []
    fechado = list(ancoras) + [ancoras[0]]
    for a, c in zip(fechado, fechado[1:]):
        a, c = Vector(a), Vector(c)
        raios.append((a, 1.0))
        meio = max(1, round((a - c).length / 2.4) - 1)
        for k in range(meio): raios.append((a.lerp(c, (k + 1) / (meio + 1)), 0.9))
        fio(b, a, c, (a - c).length * 0.06, r * 1.5, 5, 'LumeWhite', False)
    for a, q in raios: fio(b, centro, a if q == 1.0 else centro.lerp(a, 0.94), 0.05, r, 3, 'LumeWhite', False)
    for v in range(voltas):
        f = 0.1 + 0.78 * (v / max(1, voltas - 1)) ** 0.9
        for i, ((a, _), (c, _)) in enumerate(zip(raios, raios[1:] + raios[:1])):
            if rng.random() < 0.09: continue
            p, q = centro.lerp(a, f + 0.7 / voltas * i / len(raios) + rng.uniform(-0.012, 0.012)), centro.lerp(c, f + 0.7 / voltas * (i + 1) / len(raios) + rng.uniform(-0.012, 0.012))
            fio(b, p, q, (p - q).length * 0.1, r * 0.62, 2, 'VeilBlue' if (v + i) % 3 else 'LumeWhite', (v + i) % 2 == 0)


def na_rocha(arvore, p, fundo=0.06):
    p = Vector(p)
    perto, n, _, d = arvore.find_nearest(p)
    if perto is None or (p - perto).dot(n) < 0: return p
    return perto - n * fundo


def no_fio(fios, x, z):
    melhor = None
    for pts in fios:
        for a, c in zip(pts, pts[1:]):
            for k in range(9):
                q = a.lerp(c, k / 8)
                d = math.hypot(q.x - x, q.z - z)
                if melhor is None or d < melhor[0]: melhor = (d, q)
    return melhor[1]


def casulo_seda(b, x, y, z, comp, r, pende=True, seed=1, dentro=None, ate=None):
    rng = random.Random(seed)
    n = 9
    perfil = [(0.0, 0.1), (0.14, 0.62), (0.36, 1.0), (0.62, 0.95), (0.84, 0.6), (1.0, 0.1)]
    aneis = [[(x + math.sin(math.tau * i / n) * r * q * (1 + 0.08 * rng.uniform(-1, 1)), y - comp * t, z + math.cos(math.tau * i / n) * r * q * (1 + 0.08 * rng.uniform(-1, 1))) for i in range(n)] for t, q in perfil]
    for m, (a, c) in enumerate(zip(aneis, aneis[1:])):
        for i in range(n): b.d.quad(c[i], c[(i + 1) % n], a[(i + 1) % n], a[i], ('ClothWhite', 'OldBone', 'ClothGray')[(i * 2 + m) % 3])
    for v in range(4):
        t = 0.2 + v * 0.18
        q = np.interp(t, [p[0] for p in perfil], [p[1] for p in perfil])
        b.g.path([(x + math.sin(math.tau * i / 8 + v) * r * q * 1.05, y - comp * (t + 0.06 * math.sin(math.tau * i / 8)), z + math.cos(math.tau * i / 8 + v) * r * q * 1.05) for i in range(9)], 0.011, 3, 'LumeWhite', (False, False), False)
    if ate is not None: fio(b, (x, y - 0.05, z), tuple(ate), 0, 0.02, 3, 'LumeWhite', False)
    elif pende: fio(b, (x, y - 0.05, z), (x + rng.uniform(-0.2, 0.2), y + pende, z + rng.uniform(-0.2, 0.2)), 0, 0.02, 3, 'LumeWhite', False)
    b.casco([(x + sx * r * 0.8, yy, z + sz * r * 0.8) for sx in (-1, 1) for sz in (-1, 1) for yy in (y - comp * 0.95, y - comp * 0.15)])
    if dentro == 'escavador':
        capacete(b, x, y - comp * 0.98, z + r * 0.25, 20, 168)
        luz(b, x, y - comp - 0.15, z + r * 0.8, 'TorchGlow', 7, 1.7, 0.3, 2.6)
        for s in (-1, 1): b.d.tube((x + s * r * 0.35, y - comp * 0.1, z + r * 0.3), (x + s * r * 0.42, y + 0.18, z + r * 0.42), 0.075, 0.07, 6, 'Leather')


def ovos(b, x, y, z, r, n, seed):
    rng = random.Random(seed)
    for i in range(n):
        a, d = math.tau * i * 0.382, r * math.sqrt((i + 0.3) / n)
        s = rng.uniform(0.11, 0.2)
        b.g.blob((x + math.cos(a) * d, y + s * 0.8, z + math.sin(a) * d), (s, s * 1.25, s), 'GeodePink' if i % 3 else 'LumeViolet', 1, 0.05, seed + i)
        fio(b, (x + math.cos(a) * d, y + 0.02, z + math.sin(a) * d), (x + math.cos(a) * d * 2.2, y + 0.02, z + math.sin(a) * d * 2.2), 0, 0.012, 2, 'LumeWhite', False)


def ninho_teia():
    comeca()
    b = bloco('agulhas')
    topos = [agulha(b, x, z, h, r, i, inclina) for x, z, h, r, inclina, i in ((-5.4, -1.8, 10.4, 2.3, (-5, 5), 3), (5.2, -3.0, 12.6, 2.6, (4, -6), 4), (-0.6, -7.8, 14.0, 2.9, (-6, 1), 5), (8.0, 4.0, 7.2, 1.9, (6, -8), 6), (-8.2, 4.8, 6.4, 1.8, (8, 8), 7))]
    w = bloco('teias')
    A, B, C, D, E = topos
    arvore = arvore_de(b)
    ra = lambda pts: [na_rocha(arvore, p) for p in pts]
    teia_grande(w, ra([A[2] + Vector((0.3, 0, 0.1)), B[2] + Vector((-0.4, -0.6, 0.1)), B[1] + Vector((-0.9, -0.4, 0.4)), B[0] + Vector((-1.7, -0.9, 0.4)), A[0] + Vector((1.5, -0.6, 0.4)), A[1] + Vector((0.8, 0, 0.3))]), (-0.2, 5.3, -2.0), 11, 3)
    teia_grande(w, ra([A[1] + Vector((0.4, 0.9, -0.6)), C[2] + Vector((-0.4, -2.0, 0.4)), C[0] + Vector((-1.4, -0.4, 1.2)), A[0] + Vector((0.6, -0.6, -1.4))]), (-3.4, 4.8, -5.0), 9, 4)
    teia_grande(w, ra([B[1] + Vector((0.5, 0, 0.7)), D[2] + Vector((-0.2, 0.2, -0.4)), D[0] + Vector((-0.8, -0.6, -1.0)), B[0] + Vector((1.2, -1.0, 1.2))]), (6.8, 3.2, 0.6), 8, 5)
    teia_grande(w, ra([A[0] + Vector((-1.0, 0.9, 0.8)), E[2] + Vector((0.2, 0.1, -0.4)), E[0] + Vector((0.8, -0.6, -0.8)), A[0] + Vector((0.2, -1.4, 1.8))]), (-6.7, 2.6, 1.8), 8, 6)
    fios = [fio(w, *ra([A[2], C[2]]), 0.9, 0.022, 8, 'LumeWhite', False), fio(w, *ra([B[2], C[2]]), 0.7, 0.022, 8, 'LumeWhite', False), fio(w, *ra([A[2], B[2]]), 1.5, 0.014, 10, 'VeilBlue', True)]
    for x, z, desce, comp, r, seed, dentro in ((-2.3, -1.2, 1.6, 1.95, 0.44, 2, 'escavador'), (1.6, -3.4, 1.4, 1.5, 0.4, 3, None), (3.6, -0.4, 1.9, 1.2, 0.32, 4, None), (-1.0, -3.6, 0.9, 0.9, 0.3, 5, None)):
        q = no_fio(fios, x, z)
        casulo_seda(w, q.x, q.y - desce, q.z, comp, r, desce, seed, dentro, ate=q)
    o = bloco('chao')
    ovos(o, -1.2, 0, -4.6, 0.9, 13, 7)
    ovos(o, 5.8, 0, 0.8, 0.6, 7, 8)
    luz(o, -1.2, 0.9, -4.0, 'GeodePink', 9, 1.8, 0.06, 0.8)
    luz(o, 5.6, 1.0, 1.2, 'LumeViolet', 7, 1.4, 0.06, 0.7)
    ossada(o, 0.8, 0, -1.2, 21, 9, 1.4)
    ossada(o, -3.6, 0, 2.4, 22, 6, 1.0)
    caixa(o, 1.6, 0, -4.5, 20, 'mina')
    caixa(o, 5.2, 0, 2.6, -60, 'mina')
    for i in range(5):
        a = i * 1.25
        fio(o, (1.6 + math.cos(a) * 0.5, 0.5, -4.5 + math.sin(a) * 0.45), (1.6 + math.cos(a) * 1.5, 0.02, -4.5 + math.sin(a) * 1.4), 0.03, 0.016, 3, 'LumeWhite', i % 2 == 0)
    barraca_rasgada(o, -1.8, 0, 5.4, 150, 'ClothOlive', 'ClothBrown', 9)
    fogueira_apagada(o, 1.4, 0, 5.0, 11)
    for i, (x, z, r, s) in enumerate(((9.6, -5.6, 1.5, 0.9), (-9.6, -4.4, 1.5, 1.0), (3.4, -9.6, 1.5, 0.9), (-10.2, 8.0, 1.0, 0.6), (10.6, 7.4, 1.1, 0.7))): pedras(o, x, 0, z, r, 5, s, 120 + i)
    saque(o, 0.2, 0, 6.8, 0, 'Clothing')
    saque(o, 3.0, 0, -6.6, 0, 'General')
    for x, z, r in ((-5.2, -1.6, 2.2), (4.9, -2.8, 2.4), (-0.6, -7.4, 2.8), (7.6, 3.8, 1.8), (-7.8, 4.6, 1.8)): o.marca('tronco', '', x, 0, z, 0, r)
    o.marca('marca', 'GeodePink', 0, 0, -1.6, 0, 16, 1, 16)
    o.marca('vista', 'frente', 1, 1.7, 13, 180)
    return ('ninho_teia', [((4.4, 1.7, 14.0), (0, 4.4, -2), 22), ((0.4, 1.6, 3.4), (-0.6, 4.6, -4), 18), ((-14, 7.5, 12), (0, 4.0, -1), 26), ((2.6, 1.6, -5.0), (-3.6, 3.6, 1), 18)])


def lago_lume(b, x, z, r, seed=1):
    rng = random.Random(seed)
    n = 24
    borda = [1 + 0.1 * math.sin(3 * math.tau * i / n + seed) + rng.uniform(-0.06, 0.06) for i in range(n)]
    ponto = lambda i, f, y: (x + math.sin(math.tau * i / n) * r * f * borda[i % n], y, z + math.cos(math.tau * i / n) * r * f * borda[i % n])
    b.d.pol([ponto(i, 1.14, 0.006) for i in range(n)], 'CavernRockDark')
    b.c.pol([ponto(i, 1.0, 0.02) for i in range(n)], 'LumeBlueDeep')
    b.c.pol([ponto(i, 0.6, 0.024) for i in range(n)], 'VeilDeep')
    for i in range(n):
        f = 0.955 + 0.02 * math.sin(i * 1.7)
        b.g.quad(ponto(i, 1.0, 0.03), ponto(i + 1, 1.0, 0.03), ponto(i + 1, f, 0.03), ponto(i, f, 0.03), 'LumeTeal')
    for q in range(17):
        f, i0, comp = rng.uniform(0.2, 0.88), rng.randrange(n), rng.randint(2, 5)
        w = rng.uniform(0.007, 0.016)
        for i in range(i0, i0 + comp):
            t0, t1 = 1 - abs((i - i0) / comp * 2 - 1), 1 - abs((i + 1 - i0) / comp * 2 - 1)
            b.g.quad(ponto(i, f + w * t0, 0.031), ponto(i + 1, f + w * t1, 0.031), ponto(i + 1, f - w * t1 - 0.001, 0.031), ponto(i, f - w * t0 - 0.001, 0.031), 'LumeCyan' if q % 4 == 0 else 'LumeTeal')
    for i in range(34):
        a = math.tau * i / 34 + rng.uniform(-0.06, 0.06)
        f = r * borda[round(a / math.tau * n) % n] * rng.uniform(1.03, 1.16)
        s = rng.uniform(0.22, 0.55)
        pedregulho(b, (x + math.sin(a) * f, 0.05, z + math.cos(a) * f), (s, s * 0.62, s * 0.8), seed * 10 + i, 11, (rng.random() * 360, 0, 0), camada='d', solido=False, verde=0.4, chao=-0.1)


def flor_lume(b, x, y, z, s, seed):
    rng = random.Random(seed)
    for anel_, (n, abre, comp, cor) in enumerate(((7, 62, 1.0, 'LumeBlue'), (6, 38, 0.86, 'LumeCyan'), (4, 14, 0.62, 'LumeWhite'))):
        for i in range(n):
            with b.frame(x, y + 0.02, z, 360 * i / n + anel_ * 25 + rng.uniform(-6, 6), abre):
                p = [(0, 0, 0), (-0.16 * s, 0.5 * s * comp, 0.03 * s), (0, s * comp, 0.12 * s), (0.16 * s, 0.5 * s * comp, 0.03 * s)]
                b.g.quad(*p, cor)
                b.g.quad(*p[::-1], cor)


def ninho_lume():
    comeca()
    b = bloco('arco')
    rng = random.Random(31)
    n = 10
    with b.frame(0, 0, -0.8, 14):
        for i in range(n):
            a = math.pi * i / (n - 1)
            grosso = 1.5 + 1.5 * abs(math.cos(a)) ** 1.5 + rng.uniform(-0.12, 0.2)
            longo = 2.5 + 0.5 * abs(math.cos(a))
            pedregulho(b, (-math.cos(a) * 8.4 + rng.uniform(-0.2, 0.2), math.sin(a) ** 0.8 * 7.8 - 0.1, math.sin(a * 2) * 0.9 + rng.uniform(-0.25, 0.25)), (longo, grosso * 0.86, grosso * 1.25), 200 + i, 26, (0, 0, 90 - math.degrees(a) + rng.uniform(-9, 9)), verde=0.55 if 2 < i < n - 3 else 0.25, chao=-0.6 if i in (0, 1, n - 2, n - 1) else None, bruto=0.12)
        for i, (a, h) in enumerate(((62, 0.9), (84, 1.2), (104, 0.8), (128, 1.0))):
            t = math.radians(a)
            pedregulho(b, (-math.cos(t) * 8.4, math.sin(t) ** 0.8 * 7.8 + 1.1, rng.uniform(-0.6, 0.6)), (1.5, h, 1.3), 230 + i, 18, (i * 60, 0, 90 - a), verde=0.8, chao=None, solido=False)
        for s in (-1, 1):
            pedregulho(b, (s * 9.4, 0.9, 1.3), (1.9, 1.9, 1.7), 220 + s, 20, (s * 30, 0, 0), verde=0.3)
            pedregulho(b, (s * 8.9, 0.7, -2.0), (1.6, 1.5, 1.8), 224 + s, 20, (s * 60, 0, 0), verde=0.3)
    arvore = arvore_de(b)
    d = bloco('fosso')
    lago_lume(d, 0, 0.6, 4.7, 5)
    for i, (x, z, s) in enumerate(((-2.4, 1.9, 0.75), (2.5, -0.6, 0.62), (0.9, 3.1, 0.55), (-1.1, -1.9, 0.5), (3.0, 2.2, 0.45))): flor_lume(d, x, 0.03, z, s, 40 + i)
    for i, (x, z, r) in enumerate(((-3.7, -1.7, 0.62), (-2.5, -0.9, 0.55), (-1.25, -0.1, 0.6))): pedregulho(d, (x, 0.02, z), (r, 0.24, r * 0.9), 60 + i, 15, (i * 70, 0, 0), chao=-0.1)
    pedregulho(d, (0.3, 0.05, 0.8), (1.35, 0.42, 1.25), 66, 20, (20, 0, 0), chao=-0.1)
    cristais(d, 1.1, 0.3, 1.5, 0.5, 1.3, 6, ('LumeCyan', 'LumeBlue', 'VeilBlue'), 'LumeWhite', 20, 0, 0, 67, None, 0.3, 0, False, 30)
    caixa(d, 0.1, 0.46, 0.6, 190, 'mina')
    luz(d, 0.0, 1.3, 1.6, 'LumeCyan', 13, 2.0, 0.05, 0.45)
    for i, (x, z, r, k, h) in enumerate(((-2.4, -1.4, 1.2, 6, 1.1), (0.6, -0.8, 1.4, 7, 1.5), (3.0, -0.2, 1.2, 6, 1.0))): goteiras(d, arvore, x, z, r, k, h, 240 + i)
    for i, (x, z, r, h) in enumerate(((-5.9, 3.4, 0.9, 1.9), (6.2, 3.6, 0.8, 1.5), (-5.6, -4.9, 0.9, 1.7), (5.2, -4.6, 1.0, 2.2))): cristais(d, x, 0, z, r, h, 8, ('LumeCyan', 'LumeBlue', 'VeilBlue'), 'LumeCyan', i * 60, 0, 0, 70 + i, 'CavernRockDark', 0.2, 8 if i in (0, 3) else 0, True, 36)
    for i in range(9):
        a = math.tau * i / 9 + 0.35
        e = 6.0 + rng.uniform(-0.3, 1.2)
        cogumelos(d, math.sin(a) * e, 0, 0.6 + math.cos(a) * e, 0.6, 5, rng.uniform(0.3, 0.6), 80 + i)
        musgo(d, math.sin(a + 0.3) * (e + 0.8), 0.0006 * i, 0.6 + math.cos(a + 0.3) * (e + 0.8), rng.uniform(0.8, 1.4), 95 + i)
    f = bloco('garimpo')
    barril(f, 6.6, 0, 0.9, 20)
    barril(f, 7.3, 0, 1.8, 60, aberto=True)
    f.g.pol([(7.3 + math.sin(math.tau * i / 9) * 0.24, 0.84, 1.8 + math.cos(math.tau * i / 9) * 0.24) for i in range(9)], 'LumeCyan')
    f.d.path([(7.2, 0.95, 1.6), (6.6, 1.15, 1.7), (5.8, 0.3, 1.9), (4.9, 0.1, 2.0), (4.1, 0.05, 1.8)], 0.045, 6, 'Rubber')
    for i in range(6):
        px, pz = 5.7 + (i % 3) * 0.26, -1.5 + (i // 3) * 0.3
        f.d.tube((px, 0, pz), (px, 0.05, pz), 0.075, None, 7, 'MetalDark')
        f.g.tube((px, 0.05, pz), (px, 0.23, pz), 0.066, 0.06, 7, 'LumeCyan' if i % 3 else 'LumeTeal')
        f.d.tube((px, 0.23, pz), (px, 0.29, pz), 0.04, 0.034, 6, 'WoodDark')
    caixote(f, 6.1, 0, -2.6, 12, aberto=True, seed=9)
    barraca_rasgada(f, -5.4, 0, 6.6, 120, 'ClothNavy', 'ClothBrown', 13)
    fogueira_apagada(f, -2.0, 0, 7.4, 15)
    capacete(f, -0.9, 0, 6.5, 30, 20)
    luz(f, -0.9, 0.45, 6.9, 'TorchGlow', 6, 1.6, 0.2, 2.1)
    caixa(f, 5.55, 0, -0.35, -70, 'mina')
    ossada(f, 3.6, 0, 6.4, 33, 6, 0.9)
    saque(f, -3.0, 0, 5.8, 0, 'General')
    saque(f, 5.0, 0, 5.2, 0, 'Kitchen')
    for i, (x, z, r, q) in enumerate(((-9.8, 5.0, 1.4, 0.8), (9.6, 6.0, 1.3, 0.8), (-3.6, -8.2, 1.5, 0.9), (4.4, -8.0, 1.4, 0.8))): pedras(f, x, 0, z, r, 5, q, 150 + i)
    for x, z, r in ((-8.4, -2.0, 3.0), (8.0, 1.6, 3.0), (0, 0.6, 3.9)): f.marca('tronco', '', x, 0, z, 0, r)
    f.marca('marca', 'LumeCyan', 0, 0, 0.6, 0, 9, 1, 9)
    f.marca('vista', 'frente', 1, 1.7, 13, 180)
    return ('ninho_lume', [((4.6, 1.7, 13.5), (0, 2.8, 0), 22), ((-4.6, 1.6, 6.2), (1.4, 2.4, -1.6), 18), ((-13, 7.5, 12), (0, 2.0, 0), 26), ((1.0, 1.4, 5.4), (0.2, 5.8, -1.6), 16)])


if __name__ == '__main__':
    todos = {'morcego': ninho_morcego, 'cristal': ninho_cristal, 'cogumelo': ninho_cogumelo, 'teia': ninho_teia, 'lume': ninho_lume}
    escolha = [a for a in sys.argv if a in todos] or list(todos)
    for q in escolha:
        nome, fotos = todos[q]()
        fecha(nome)
        tri = {}
        for o in bpy.data.objects:
            if o.type == 'MESH' and not o.name.startswith('solido'): tri[o.name.split('.')[-1] if '.' in o.name else 'casca'] = tri.get(o.name.split('.')[-1] if '.' in o.name else 'casca', 0) + sum(len(p.vertices) - 2 for p in o.data.polygons)
        print('NINHO', nome, 'triangulos', sum(tri.values()), tri, 'solidos', len(Kit.solids))
        acende_materiais()
        chao_foto(-0.012)
        ambiente('caverna')
        for i, (olho, alvo, lente) in enumerate(fotos): foto(nome + '/f%d' % i, olho, alvo, lente)
        ambiente('estudio')
        foto(nome + '/e0', fotos[2][0], fotos[2][1], fotos[2][2])
