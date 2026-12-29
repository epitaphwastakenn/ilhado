from ABISMO_natureza import *
from ABISMO_base import Camada
from ilhado_blender import palette
import numpy as np
import bmesh, json, struct

lumesFlora = ('LumeCyan', 'FungusGlow', 'LumeBlue', 'LumeViolet', 'GeodePink', 'LumeTeal', 'LumeWhite', 'TorchGlow', 'GeodePurple', 'VeilBlue', 'LumeBlueDeep', 'NadirRed')
naturais = [n for n in palette if n.startswith(('Cavern', 'Lume', 'Geode', 'Fungus', 'Veil', 'Rock', 'Slate', 'Basalt', 'Bone', 'OldBone', 'Root', 'Bark', 'Stone', 'Moss', 'DeadWood', 'Mud', 'Scree', 'Concrete', 'Crystal', 'Wood', 'Plank'))]
valoresNaturais = np.array([palette[n] for n in naturais], float) / 255
lidas = {}
cinza = ('CavernRock', 'SlateDark')
corLimo = ['CavernMossDark']
clarao = Vector((0.35, 1.0, 0.45)).normalized()


def leFlora(nome):
    if nome in lidas: return lidas[nome]
    raw = open(os.path.join(root, 'Assets/Ilhado/Modelos/ABISMOFLORA', nome + '.bytes'), 'rb').read()
    onde = 8

    def inteiro():
        nonlocal onde
        onde += 4
        return struct.unpack_from('<i', raw, onde - 4)[0]

    def texto():
        nonlocal onde
        n = inteiro()
        onde += n
        return raw[onde - n:onde].decode('utf8')

    def tabela(tipo, n, colunas):
        nonlocal onde
        t = np.frombuffer(raw, tipo, n * colunas, onde).reshape(n, colunas)
        onde += t.nbytes
        return t
    info, partes = json.loads(texto()), {}
    for _ in range(inteiro()):
        rotulo, n, cantos = texto(), inteiro(), inteiro()
        pos = tabela('<f4', n, 3).astype(float)
        tabela('<i2', n, 3)
        olhar = tabela('<u2', n, 4) / 40000
        cor = tabela('u1', n, 5)
        tabela('<i2', n, 1)
        partes[rotulo] = (pos, olhar[:, 0], cor[:, :3] / 255, cor[:, 4].astype(int), tabela('<u2' if n < 65536 else '<i4', cantos // 3, 3).astype(int))
    cascos = [tabela('<f4', inteiro(), 3).astype(float) for _ in range(inteiro())]
    n, m = inteiro(), inteiro()
    lidas[nome] = (info, partes, cascos, (tabela('<f4', n, 3).astype(float), tabela('<i4', m // 3, 3)) if n else None)
    return lidas[nome]


def flora(b, nome, x, y, z, yaw=0, s=1.0, nivel='perto', solido=True, luzes=1, forca=1.6, camada='k', pitch=0, roll=0, tintas=99, cores_=None):
    info, partes, cascos, malha = leFlora(nome)
    pos, viva, cores, tons, tri = partes.get(nivel, partes['perto'])
    with b.frame(x, y, z, yaw, pitch, roll, s):
        feitos = {}

        def canto(k, i):
            if (k.name, i) not in feitos: feitos[k.name, i] = k.vert(pos[i])
            return feitos[k.name, i]
        media = cores[tri].mean(axis=1)
        longe = ((valoresNaturais[None] - media[:, None]) ** 2).sum(axis=2)
        conta = np.bincount(np.argmin(longe, axis=1), minlength=len(naturais))
        poucas = np.argsort(-conta)[:tintas]
        perto = poucas[np.argmin(longe[:, poucas], axis=1)]
        luzDaFace = media.mean(axis=1)
        corte = np.quantile(luzDaFace, [(i + 1) / len(cores_) for i in range(len(cores_) - 1)]) if cores_ else None
        osso = nome.startswith(('cranio', 'costela', 'vertebra', 'ossinhos'))
        for face, (q, cor) in enumerate(zip(tri, perto)):
            aceso = viva[q].mean() > 0.42
            k = b.g if aceso else getattr(b, camada)
            try: f = k.bm.faces.new([canto(k, int(i)) for i in q])
            except ValueError: continue
            f.material_index = k.slot(lumesFlora[tons[q[0]]] if aceso else cores_[int(np.searchsorted(corte, luzDaFace[face]))] if cores_ else naturais[cor])
            if osso:
                g = k.bm.faces.new([k.vert(pos[int(v)]) for v in reversed(q)])
                g.material_index = f.material_index
        if solido:
            for c in cascos: b.casco([tuple(p) for p in c])
            if malha:
                pts, faces = malha
                for q in faces:
                    p = pts[q]
                    n = np.cross(p[1] - p[0], p[2] - p[0])
                    if np.linalg.norm(n) < 1e-6 or p[:, 1].max() < -0.05 / s: continue
                    n = n / np.linalg.norm(n) * 0.22 / s
                    b.casco([tuple(v) for v in p] + [tuple(v - n) for v in p])
        for h in sorted(info['halos'], key=lambda h: -h['forca'])[:luzes]:
            if h['forca'] > 0: luz(b, h['x'], h['y'], h['z'], lumesFlora[h['tom']], min(16, h['raio'] * 2.2 * s), forca, 0.04, 0.5)


def manchado(p, s=0.0): return ruido(p[0] * 0.17 + s, p[1] * 0.26 - s, p[2] * 0.17 + s * 1.3) + 0.3 * ruido(p[0] * 0.6 - s, p[1] * 0.6, p[2] * 0.6 + s)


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
        d *= rng.uniform(0.86, 1.04)
        pts.append(Vector(centro) + m @ Vector((d.x * raios[0], d.y * raios[1], d.z * raios[2])))
    return pts


def rocha(b, pts, tons=cinza, seed=1, solido=True, camada='k', verde=0.0, chao=None):
    rng = random.Random(seed)
    if chao is not None: pts = [Vector((p[0], max(chao, p[1]), p[2])) for p in pts]
    vs, faces = casca_convexa(pts)
    k = getattr(b, camada)
    c = sum(vs, Vector()) / len(vs)
    for a, d, e in [(vs[q[0]], vs[q[i]], vs[q[i + 1]]) for q in faces for i in range(1, len(q) - 1)]:
        n = (d - a).cross(e - a)
        if n.length < 1e-7: continue
        n.normalize()
        if n.dot((a + d + e) / 3 - c) < 0: a, d, e, n = a, e, d, -n
        if chao is not None and max(a.y, d.y, e.y) <= chao + 0.01: continue
        m = (a + d + e) / 3 if tons is cinza else c
        cor = tons[min(1, len(tons) - 1)] if manchado(m, 5.0) > 0.12 else tons[0]
        if n.y > 0.55 and verde:
            limo = ruido(m.x * 0.3 + 3.1, m.y * 0.3, m.z * 0.3 - 7.7) * 1.4 + 0.5
            if limo < verde: cor = corLimo[0]
        k.tri(a, d, e, cor)
    if solido: b.casco(vs)


def pedregulho(b, centro, raios, seed, n=20, giro=(0, 0, 0), tons=cinza, solido=True, camada='k', verde=0.0, chao=-1.2, bruto=0.12): rocha(b, nuvem(centro, raios, seed, n, giro, bruto), tons, seed, solido, camada, verde, chao)


def agulha(b, x, z, h, r, seed, verde=0.2, y=0.0):
    rng = random.Random(seed)
    n, giro_ = 8, rng.random() * math.tau
    with b.frame(x, y, z):
        lados = [rng.uniform(0.8, 1.14) for _ in range(n)]
        perfil = [(-0.14, 1.12), (0.1, 1.0), (0.27, 0.8), (0.45, 0.62), (0.62, 0.47), (0.78, 0.3), (0.92, 0.14)]
        aneis = [[Vector((math.sin(giro_ + math.tau * i / n + 0.16 * j) * r * q * lados[i], h * t + rng.uniform(-0.03, 0.03) * h, math.cos(giro_ + math.tau * i / n + 0.16 * j) * r * q * lados[i])) for i in range(n)] for j, (t, q) in enumerate(perfil)]
        for j in range(len(perfil) - 1): rocha(b, aneis[j] + aneis[j + 1] + ([Vector((0, h, 0))] if j == len(perfil) - 2 else []), seed=seed + j, verde=verde)


def colina(b, x0, x1, z0, z1, altura, bocas, seed=1, parede=1.6, pico=10.0, abertas=(), verde=0.45, tons=cinza):
    rng = random.Random(seed)
    livre = lambda lado, u, meia, baixo: not any(l == lado and abs(u - c) < w + meia and baixo < 4.6 for l, c, w in bocas)
    i = seed * 100
    for lado, a, c, fixo, sinal in (('n', x0, x1, z1, 1), ('s', x0, x1, z0, -1), ('l', z0, z1, x1, 1), ('o', z0, z1, x0, -1)):
        for nivel, (sobe, alto, raio_, sai) in enumerate(((0.5, 2.6, 2.1, 0.75), (3.9, 2.3, 1.75, 0.35))):
            n = max(2, round((c - a) / 2.5))
            for q in range(n + 1):
                u = a + (c - a) * q / n + rng.uniform(-0.3, 0.3)
                larga = rng.uniform(1.7, 2.3)
                y = sobe + rng.uniform(-0.3, 0.5)
                if not livre(lado, u, larga * 1.04, y - alto * 1.04): continue
                i += 1
                teto_ = altura(*((u, fixo) if lado in 'ns' else (fixo, u)))
                if y + alto > teto_ + 1.6: y = teto_ + 1.6 - alto
                p = (u, y, fixo + sinal * sai) if lado in 'ns' else (fixo + sinal * sai, y, u)
                r = (larga, alto, raio_) if lado in 'ns' else (raio_, alto, larga)
                pedregulho(b, p, r, i, 20, verde=verde, tons=tons, chao=-1.4)
    nx, nz = max(2, round((x1 - x0) / 3.1)), max(2, round((z1 - z0) / 3.1))
    for q in range(nx + 1):
        for w in range(nz + 1):
            x, z = x0 + (x1 - x0) * (q + rng.uniform(-0.2, 0.2)) / nx, z0 + (z1 - z0) * (w + rng.uniform(-0.2, 0.2)) / nz
            r = rng.uniform(2.3, 3.0)
            x, z = min(max(x, x0 + 0.6), x1 - 0.6), min(max(z, z0 + 0.6), z1 - 0.6)
            if any(a - r < x < c + r and d - r < z < e + r for a, c, d, e in abertas): continue
            t = altura(x, z)
            d = max(abs(x - (x0 + x1) / 2) / (x1 - x0), abs(z - (z0 + z1) / 2) / (z1 - z0)) * 2
            topo = t + 0.8 + (pico - t - 0.8) * max(0.0, 1 - d ** 1.6) * rng.uniform(0.8, 1.05)
            base = t - 0.9
            i += 1
            pedregulho(b, (x, (topo + base) / 2, z), (r, (topo - base) / 2, r), i, 22, verde=verde, tons=tons, chao=None)


def forra(b, x0, x1, z0, z1, y0, y1, vaos, seed=1, sai=0.42, verde=0.12, porte=1.0, tons=cinza):
    rng, i = random.Random(seed), seed * 100
    for lado, a, c, fixo in (('n', x0, x1, z1), ('s', x0, x1, z0), ('l', z0, z1, x1), ('o', z0, z1, x0)):
        fiadas = max(1, round((y1 - y0) / 1.7 / porte))
        for j in range(fiadas):
            y, n = y0 + (y1 - y0) * (j + 0.5) / fiadas, max(2, round((c - a) / 2.0 / porte))
            for q in range(n + 1):
                u, larga, alto = a + (c - a) * (q + (0.5 if j % 2 else 0)) / n + rng.uniform(-0.2, 0.2), rng.uniform(1.2, 1.5) * porte, rng.uniform(1.05, 1.3) * porte
                i += 1
                if u > c + 0.2 or any(l == lado and u + larga > p and u - larga < r and y - alto < h for l, p, r, h in vaos): continue
                pedregulho(b, (u, y, fixo) if lado in 'ns' else (fixo, y, u), (larga, alto, sai) if lado in 'ns' else (sai, alto, larga), i, 20, verde=verde, tons=tons, chao=y0 - 0.1, bruto=0.07)


def lago(b, x, z, rx, rz, y, cor='LumeTeal', seed=1, n=28):
    b.a.pol([(x + math.sin(math.tau * i / n) * rx, y, z + math.cos(math.tau * i / n) * rz) for i in range(n)], cor)
    tanque(b, x, y, z, rx, rz, 1.0)


def fioTeia(b, a, c, cai=0.0, r=0.03, n=5, cor='ClothWhite', camada='d'):
    a, c = Vector(a), Vector(c)
    pts = [a.lerp(c, i / n) - Vector((0, math.sin(math.pi * i / n) * cai, 0)) for i in range(n + 1)]
    getattr(b, camada).path(pts, r, 4, cor, (False, False), True)
    return pts


def lencol(b, linhaA, linhaC, cai=0.5, voltas=6, r=0.026, seed=1, falhas=0.12, panos=True):
    rng = random.Random(seed)
    n = len(linhaA)
    ponto = lambda i, t: Vector(linhaA[i]).lerp(Vector(linhaC[i]), t) - Vector((0, math.sin(math.pi * t) * cai, 0))
    for i in range(n): b.d.path([ponto(i, t / 6) for t in range(7)], r * 1.25, 4, 'ClothWhite', (False, False), True)
    for v in range(1, voltas):
        for i in range(n - 1):
            if rng.random() < falhas: continue
            t0, t1 = v / voltas + rng.uniform(-0.03, 0.03), v / voltas + rng.uniform(-0.03, 0.03)
            p, q = ponto(i, t0), ponto(i + 1, t1)
            b.d.path([p, p.lerp(q, 0.5) - Vector((0, 0.06, 0)), q], r * 0.8, 3, 'ClothWhite', (False, False), True)
    if not panos: return
    for lado in (0, 1):
        for i in range(n - 1):
            f = rng.uniform(0.12, 0.3)
            t = f if lado == 0 else 1 - f
            g = (ponto(i, lado), ponto(i + 1, lado), ponto(i + 1, t), ponto(i, (t + lado) / 2))
            b.d.quad(*g, 'ClothWhite')
            b.d.quad(*g[::-1], 'ClothWhite')


def casuloSeda(b, x, y, z, comp, r, seed=1, fio=None, tomba=0, yaw=0, solido=True):
    rng = random.Random(seed)
    n, perfil = 12, [(0.0, 0.12), (0.1, 0.5), (0.3, 0.92), (0.55, 1.0), (0.8, 0.74), (0.94, 0.4), (1.0, 0.1)]
    with b.frame(x, y, z, yaw, tomba):
        aneis = [[(math.sin(math.tau * i / n) * r * q, comp * t, math.cos(math.tau * i / n) * r * q) for i in range(n)] for t, q in perfil]
        b.d.rings(aneis, 'OldBone', (True, True), True)
        for v in range(6):
            t = 0.12 + v * 0.14
            q = np.interp(t, [p[0] for p in perfil], [p[1] for p in perfil])
            s = rng.uniform(-0.08, 0.08)
            b.d.path([(math.sin(math.tau * i / 12) * r * q * 1.03, comp * (t + s * math.sin(math.tau * i / 12)), math.cos(math.tau * i / 12) * r * q * 1.03) for i in range(13)], 0.022, 4, 'ClothWhite', (False, False), True)
        if solido: b.casco([p for a in (aneis[0], aneis[2], aneis[4], aneis[-1]) for p in a[::2]])
        topo = b.mat @ Vector((0, comp, 0))
    if fio: fioTeia(b, b.mat.inverted() @ topo, fio, 0, 0.035, 3)


def ovosLume(b, x, y, z, r, n, seed, cores=('GeodePink', 'LumeViolet')):
    rng = random.Random(seed)
    for i in range(n):
        a, d = math.tau * i * 0.382, r * math.sqrt((i + 0.3) / n)
        s = rng.uniform(0.16, 0.3)
        b.g.blob((x + math.cos(a) * d, y + s * 0.8, z + math.sin(a) * d), (s, s * 1.3, s), cores[i % 3 == 0], 1, 0.03, seed + i, True)


def goteiras(b, x, y, z, r, n, h, seed, cor='CavernRock', ponta='SlateDark', aceso=0.0):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        px, pz, s = x + math.cos(a) * d, z + math.sin(a) * d, h * rng.uniform(0.4, 1.0)
        meio = (px + rng.uniform(-0.05, 0.05), y - s * 0.5, pz + rng.uniform(-0.05, 0.05))
        b.d.tube((px, y + 1.0, pz), meio, s * 0.2 + 0.12, s * 0.1, 7, cor, (False, False), False)
        (b.g if rng.random() < aceso else b.d).tube(meio, (px, y - s, pz), s * 0.1, 0.006, 7, 'LumeCyan' if aceso else ponta, (False, False), False)
