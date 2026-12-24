from ZM_ilha_terreo import *


def cracas(k, x, y, z, yaw=0, pitch=0, r=0.3, n=10, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw, pitch):
        postas = []
        fase = rng.random() * 6
        crosta = [(math.cos(math.tau * i / 14) * r * 0.86 * (1 + 0.16 * math.sin(3 * math.tau * i / 14 + fase) + 0.1 * math.sin(5 * math.tau * i / 14 + fase * 2)), math.sin(math.tau * i / 14) * r * 0.86 * (1 + 0.16 * math.sin(3 * math.tau * i / 14 + fase) + 0.1 * math.sin(5 * math.tau * i / 14 + fase * 2)), 0.0085) for i in range(14)]
        if pitch == 0: k.face(crosta, 'RockMid')
        n = round(n * 0.86)
        for _ in range(n * 14):
            if len(postas) >= n: break
            a, d = rng.random() * math.tau, r * 0.74 * rng.random() ** 0.62
            t = rng.uniform(0.04, 0.078) * (1.2 - 0.6 * d / r)
            u, v = math.cos(a) * d, math.sin(a) * d
            if any(math.hypot(u - p, v - q) < (t + s) * 0.72 for p, q, s in postas): continue
            postas.append((u, v, t))
            h, f, cor = t * rng.uniform(0.7, 1.2), rng.random(), rng.choice(('Bone', 'PaleRock', 'RockLight'))
            base_, topo_ = [[(u + math.cos(math.tau * (i + f) / 5) * q, v + math.sin(math.tau * (i + f) / 5) * q, w) for i in range(5)] for q, w in ((t, -0.004), (t * 0.52, h))]
            for i in range(5): k.face([base_[i], base_[(i + 1) % 5], topo_[(i + 1) % 5], topo_[i]], cor)
            k.face(topo_, 'BasaltDark')


def fiapos(k, x, y, z, yaw=0, w=0.7, comp=0.8, n=6, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for i in range(n):
            u, d = rng.uniform(-w / 2, w / 2), rng.uniform(0.07, 0.13)
            c, g, cor = comp * rng.uniform(0.45, 1.0), rng.uniform(0.035, 0.06), rng.choice(('TreantMoss', 'PineDark', 'MossRock', 'TreantMoss'))
            pts = [(u + 0.06 * math.sin(t * 3 + i), -c * t, d + 0.05 * math.sin(t * 4 + i * 2)) for t in (0.0, 0.35, 0.7, 1.0)]
            for (a, b, e), (p, q, f), (l0, l1) in zip(pts, pts[1:], ((1, 0.9), (0.9, 0.6), (0.6, 0.0))):
                quad = [(a - g * l0 / 2, b, e), (a + g * l0 / 2, b, e)] + ([(p + g * l1 / 2, q, f), (p - g * l1 / 2, q, f)] if l1 else [(p, q, f)])
                for ordem in (1, -1): k.face(quad[::ordem], cor)


def concha(k, x, y, z, yaw=0, s=0.07, cor='PlasterPink'):
    with k.frame(x, y, z, yaw, 0, 0, s):
        pts = [(math.sin(a), 0.0, math.cos(a) * 0.95) for a in [math.radians(-70 + 140 * i / 6) for i in range(7)]] + [(0.14, 0.0, -0.3), (-0.14, 0.0, -0.3)]
        k.hull(pts + [(p[0] * 0.55, 0.36, p[2] * 0.5) for p in pts[:7]] + [(0, 0.2, -0.2)], cor)


def estrela(k, x, y, z, yaw=0, s=0.13, cor='ClothOrange'):
    with k.frame(x, y, z, yaw):
        pts = [(math.sin(math.tau * i / 10) * (s if i % 2 == 0 else s * 0.42), 0.006, math.cos(math.tau * i / 10) * (s if i % 2 == 0 else s * 0.42)) for i in range(10)]
        for i in range(10): k.face([(0, 0.034, 0), pts[i], pts[(i + 1) % 10]], cor)


class Vagas:
    def __init__(self):
        self.lo = np.array([[min(p[i] for p in s) for i in range(3)] for s in Kit.solids])
        self.hi = np.array([[max(p[i] for p in s) for i in range(3)] for s in Kit.solids])
        self.pecas = [(f.m.inverted(), f.lo, f.hi) for f in Kit.pecas]

    def livre(self, x, y, z, r):
        p = np.array((x, y, z))
        if ((p > self.lo - r) & (p < self.hi + r)).all(axis=1).any(): return False
        q = Vector((x, y, z))
        for m, lo, hi in self.pecas:
            l = m @ q
            if all(lo[i] - r < l[i] < hi[i] + r for i in range(3)): return False
        return True


def maresia(o, de):
    vagas = Vagas()
    portas = [(p['x'], p['z'], p['larg'] / 2 + 0.5, p['y']) for p in o.portas] + [(p['x'], p['z'], p['larg'] / 2 + 0.4, p['y'] - 1) for p in o.janelas] + [(0, -9.0, 2.6, s1), (7.4, 0, 2.2, s2), (-7.4, 0, 2.2, s2), (0, 11, 2.6, s2), (0, -11, 2.6, s2), (14.2, 11.6, 2.2, s1)]
    forca = {'corr1_s': 0.35, 'arquivo': 0.12, 'laboratorio': 0.25, 'mapas': 0.15, 'doca': 0.45, 'ventilacao': 0.45, 'corr1_n': 0.5, 'eletrica': 0.4, 'compressores': 0.5, 'gal_o': 0.9, 'gal_l': 0.9, 'gal_n': 1.0, 'gal_s': 1.0, 'bombas': 0.8, 'cisterna': 0.9, 'valvulas': 0.8, 'mergulho': 0.7, 'noite': 0.6, 'escada_f': 1.0, 'camera': 0.8, 'antecamara': 1.1}
    for nome, f in forca.items():
        rng = random.Random(sum(ord(q) for q in nome))
        k = de(nome).m
        usados = [(-3.4, 20.5)] if nome == 'noite' else []
        a, b, c, d, e, g = o.salas[nome]['caixa']
        perto = lambda x, z: any(math.hypot(x - p, z - q) < r and c - 1.5 < y < d for p, q, r, y in portas)
        perimetro = 2 * (b - a + g - e)

        def parede_(t):
            for L, lugar in ((b - a, lambda u: (a + u, g, 180)), (g - e, lambda u: (b, g - u, 270)), (b - a, lambda u: (b - u, e, 0)), (g - e, lambda u: (a, e + u, 90))):
                if t < L: return (*lugar(t), min(t, L - t))
                t -= L
            return a, e, 90, 0.0

        def sorteia(quantos, r, alturas, pinta):
            feitos = 0
            for _ in range(quantos * 5):
                if feitos >= quantos: return
                x, z, yaw, canto = parede_(rng.random() * perimetro)
                if canto < r + 0.05 or perto(x, z) or any(math.hypot(x - p, z - q) < 0.95 for p, q in usados): continue
                y = rng.uniform(*alturas)
                n = Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
                if not vagas.livre(x + n.x * 0.06, y, z + n.z * 0.06, r): continue
                pinta(x, y, z, yaw)
                usados.append((x, z))
                feitos += 1
        sorteia(round(perimetro * 0.036 * f), 0.3, (c + 0.25, c + 1.3), lambda x, y, z, yaw: cracas(k, x, y, z, yaw, 0, rng.uniform(0.2, 0.3), rng.randrange(11, 18), rng.randrange(999)))
        sorteia(round(perimetro * 0.1 * max(0, f - 0.3)), 0.3, (d - 0.012, d - 0.01), lambda x, y, z, yaw: fiapos(k, x, y, z, yaw, rng.uniform(0.5, 1.0), rng.uniform(0.5, 1.1), 5, rng.randrange(999)))
        if nome in ('bombas', 'cisterna', 'escada_f'): continue
        for _ in range(round((b - a) * (g - e) * 0.1 * max(0.0, f - 0.2)) + 1):
            x, z = a + rng.random() * (b - a), e + rng.random() * (g - e)
            if perto(x, z) or not vagas.livre(x, c + 0.05, z, 0.25) or min(x - a, b - x, z - e, g - z) < 0.3: continue
            q = rng.random()
            if q < 0.55: concha(k, x, c, z, rng.random() * 360, rng.uniform(0.05, 0.09), rng.choice(('PlasterPink', 'PlasterPeach', 'Bone')))
            elif q < 0.72: estrela(k, x, c + 0.002, z, rng.random() * 360)
            else: cracas(k, x, c, z, rng.random() * 360, -90, rng.uniform(0.14, 0.24), rng.randrange(4, 8), rng.randrange(999))
    k = de('cisterna').m
    rng = random.Random(3)
    for x in (25.6, 30.4, 35.2):
        for z in (-11.2, -5.0, 5.0, 11.2):
            for yaw, dx, dz in rng.sample(((0, 0, 0.45), (90, 0.45, 0), (180, 0, -0.45), (270, -0.45, 0)), 1): cracas(k, x + dx, s2 + rng.uniform(-0.1, 0.5), z + dz, yaw, 0, 0.32, 15, rng.randrange(999))
    k = de('poco').m
    for a in (30, 120, 135, 225, 330):
        q = math.radians(a)
        h = s2 + rng.uniform(0.4, 1.4)
        cracas(k, math.sin(q) * rp, h, math.cos(q) * rp, a + 180, 0, 0.3, 14, a)


def tabique(o, sala_, eixo, fixo_, a, b, alto=None, esp=0.16, cor='PlasterWhite', barra='LabTeal', altura=1.25, friso='AirlinerTeal'):
    x0, x1, y0, y1, z0, z1 = o.salas[sala_]['caixa']
    h = y0 + alto if alto else y1
    f = [(0.12, 'MetalDark'), (altura, barra), (altura + 0.07, friso), (99.0, cor)]
    if eixo == 'x': o.bloco(a, b, fixo_ - esp / 2, fixo_ + esp / 2, y0, h, cor, sala_, 'MetalPlateDark', f)
    else: o.bloco(fixo_ - esp / 2, fixo_ + esp / 2, a, b, y0, h, cor, sala_, 'MetalPlateDark', f)


def camara_descompressao(k, g, x, y, z, yaw=0, r=1.05, comp=3.4):
    with k.frame(x, y, z, yaw):
        c = r + 0.32
        for u in (-1.0, 1.0): k.hull([(u + s * 0.16, h, d) for s in (-1, 1) for h, d in ((0, -r * 0.85), (0, r * 0.85), (r * 0.62, r * 0.93), (r * 0.62, -r * 0.93))], 'MetalPlateDark', solid=True)
        k.rings([[(u, c + math.sin(math.tau * i / 20) * q, math.cos(math.tau * i / 20) * q) for i in range(20)] for u, q in ((-comp / 2 - 0.3, 0.16), (-comp / 2 - 0.2, r * 0.62), (-comp / 2, r * 0.95), (-comp / 2 + 0.12, r), (comp / 2, r), (comp / 2, r + 0.1), (comp / 2 + 0.12, r + 0.1), (comp / 2 + 0.12, 0.62), (comp / 2 + 0.18, 0.58), (comp / 2 + 0.24, 0.3))], lambda i, s: 'EyeWhite' if i < 4 else 'HullRed' if i < 7 else 'SteelGrayLight', (True, True), True)
        k.path([(comp / 2 + 0.36, c + math.sin(math.tau * i / 14) * 0.3, math.cos(math.tau * i / 14) * 0.3) for i in range(15)], 0.022, 6, 'HullRed')
        for i in range(2):
            q = math.pi * i / 2
            k.tube((comp / 2 + 0.36, c + math.sin(q) * 0.3, math.cos(q) * 0.3), (comp / 2 + 0.36, c - math.sin(q) * 0.3, -math.cos(q) * 0.3), 0.016, None, 6, 'HullRed')
        k.tube((comp / 2 + 0.2, c, 0), (comp / 2 + 0.38, c, 0), 0.05, None, 8, 'MetalDark')
        for u in (-0.75, 0.45):
            aro = lambda q, e: [(u + math.cos(math.tau * i / 16) * q, c + 0.22 + math.sin(math.tau * i / 16) * q, r + e) for i in range(16)]
            k.rings([aro(0.27, -0.14), aro(0.27, 0.07), aro(0.2, 0.07), aro(0.2, 0.03)], 'Brass', (False, False), True)
            g.push(k.m)
            g.face(aro(0.205, 0.034), 'GhostBlue')
            g.stack.pop()
        cano(k, [(-0.2, c + r - 0.04, 0), (-0.2, c + r + 0.3, 0), (-1.2, c + r + 0.3, 0), (-1.2, c + r + 0.3, -r - 0.1)], 0.05, 'Hazard')
        for i in range(3):
            k.tube((-0.18 + i * 0.2, c - 0.38, r * 0.85), (-0.18 + i * 0.2, c - 0.38, r + 0.1), 0.075, None, 12, 'MetalPlateDark')
            k.tube((-0.18 + i * 0.2, c - 0.38, r + 0.09), (-0.18 + i * 0.2, c - 0.38, r + 0.108), 0.06, None, 12, 'EyeWhite')
        k.solid(k.m, [(sx * comp / 2, c + math.sin(math.tau * i / 8) * r, math.cos(math.tau * i / 8) * r) for sx in (-1, 1) for i in range(8)])


def balde(k, x, y, z, cor='MetalPlate', agua='BasaltDark'):
    k.rings([roda_de(q, y + h, 10, x, z) for q, h in ((0.11, 0.0), (0.15, 0.28), (0.16, 0.29), (0.14, 0.28), (0.13, 0.2))], cor, (True, False))
    k.face(roda_de(0.131, y + 0.2, 10, x, z), agua)
    k.path([(x - 0.15, y + 0.27, z), (x - 0.1, y + 0.13, z + 0.15), (x + 0.1, y + 0.13, z + 0.15), (x + 0.15, y + 0.27, z)], 0.007, 4, 'MetalDark')


def capacete_chao(k, x, y, z, yaw=0, cor='Hazard'):
    with k.frame(x, y, z, yaw):
        k.rings([[(math.sin(math.tau * i / 12) * q * 0.88, h, math.cos(math.tau * i / 12) * q) for i in range(12)] for q, h in ((0.17, 0.0), (0.175, 0.02), (0.14, 0.03), (0.135, 0.08), (0.1, 0.13), (0.03, 0.15))], cor, (True, True), True)
        k.box((0, 0.012, 0.17), (0.18, 0.016, 0.1), cor, (0, 6, 0))


def raio_x(k, g, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        k.box((0, 0, 0.04), (1.3, 0.7, 0.08), 'LabWhite', bevel=0.012)
        g.push(k.m)
        for s in (-1, 1): g.face([(s * 0.32 - 0.27, -0.28, 0.087), (s * 0.32 + 0.27, -0.28, 0.087), (s * 0.32 + 0.27, 0.28, 0.087), (s * 0.32 - 0.27, 0.28, 0.087)], 'GhostBlue')
        g.stack.pop()
        for s in (-1, 1):
            c = s * 0.32
            for l in (-1, 1):
                for pts, e, cor in ((((0.03, 0.2), (0.1, 0.2), (0.16, 0.08), (0.18, -0.1), (0.15, -0.17), (0.04, -0.12)), 0.094, 'SlateDark'), (((0.037, -0.02), (0.168, -0.02), (0.175, -0.1), (0.147, -0.162), (0.042, -0.114)), 0.101, 'WaterDeep')):
                    f = k.face([(c + l * u, v, e) for u, v in pts], cor)
                    f.normal_update()
                    if (k.m.inverted().to_3x3() @ f.normal).z < 0: f.normal_flip()
            k.box((c, 0.02, 0.096), (0.02, 0.44, 0.008), 'SlateDark')


def corneta(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        for i in range(3):
            a, b = giro(i, 3, 0.32)
            k.tube((a, 0, b), (0, 1.0, 0), 0.02, None, 6, 'WoodDark')
        k.box((0, 1.03, 0), (0.12, 0.1, 0.12), 'BrassDark', bevel=0.01)
        k.rings([[(math.cos(math.tau * i / 14) * q, 1.1 + math.sin(math.tau * i / 14) * q - 0.12 * max(0, t), t) for i in range(14)] for t, q in ((-0.35, 0.02), (-0.1, 0.035), (0.2, 0.07), (0.45, 0.15), (0.62, 0.27), (0.68, 0.33), (0.66, 0.31), (0.45, 0.13))], 'Brass', (True, True), True)
        k.path([(0, 1.1, -0.33), (0, 1.16, -0.5), (0, 1.3, -0.56)], 0.018, 6, 'Rubber')


def jangada(k, x, y, z, yaw=0):
    with k.frame(x, y, z, yaw):
        for s in (-1, 1):
            k.box((s * 0.95, 0.13, 0), (0.24, 0.26, 3.3), 'PlankDark', bevel=0.02)
            for q in (-1, 0, 1): k.rings([[(s * 0.95 + math.cos(math.tau * i / 12) * r, 0.53 + math.sin(math.tau * i / 12) * r, q * 1.05 + t) for i in range(12)] for t, r in ((-0.44, 0.24), (-0.42, 0.28), (0.42, 0.28), (0.44, 0.24))], ('ClothBlue', 'Rust', 'AirlinerTeal')[q + 1], (True, True), True)
        for i in range(9):
            if i != 6: k.box((0, 0.83, -1.5 + i * 0.375), (2.6, 0.06, 0.33), 'PlankLight' if i % 3 else 'WoodLight', (1.5 * math.sin(i * 2), 0, 0), 0.008)
        k.tube((0, 0.82, 0.4), (0, 3.0, 0.4), 0.05, 0.04, 8, 'WoodDark')
        k.tube((-0.85, 2.7, 0.4), (0.85, 2.7, 0.4), 0.03, None, 6, 'WoodDark')
        for l in (1, -1): k.face([(-0.8, 2.7, 0.42), (0.8, 2.7, 0.42), (0.7, 1.4, 0.5), (0.0, 1.25, 0.52), (-0.7, 1.4, 0.5)][::l], 'EyeWhite')
        solido_caixa(k, -1.3, 1.3, 0, 0.86, -1.65, 1.65)


def tiras(k, x, y, z, yaw, w, n=9, seed=1, comp=0.6):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for i in range(n):
            u, c = -w / 2 + (i + 0.5) * w / n, comp * rng.uniform(0.7, 1.1)
            pts = [(u + 0.03 * math.sin(t * 6 + i), c * t, 0.03 + 0.1 * t * math.sin(t * 3 + i * 1.7)) for t in (0, 0.33, 0.66, 1.0)]
            for (a, b, e), (p, q, f) in zip(pts, pts[1:]):
                for l in (1, -1): k.face([(a - 0.02, b, e), (a + 0.02, b, e), (p + 0.02, q, f), (p - 0.02, q, f)][::l], 'ClothRed' if i % 3 == 0 else 'EyeWhite')


def riscos(k, x, y, z, yaw, grupos=12, cor='ClothBlack', seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for i in range(grupos):
            u, v = 0.9 - (i % 6) * 0.36, -(i // 6) * 0.28
            for q in range(4): k.box((u - q * 0.05, v + rng.uniform(-0.01, 0.01), 0.003), (0.014, 0.17, 0.012), cor, (0, 0, rng.uniform(-6, 6)))
            if i < grupos - 1: k.box((u - 0.075, v, 0.009), (0.014, 0.26, 0.012), cor, (0, 0, 62))


def laje_caida(k, x, y, z, yaw=0, w=2.6, d=2.0, alto=1.9, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        pts = [(-w / 2, 0.02, d / 2), (w / 2, -0.03, d / 2 - 0.2), (w / 2 - 0.3, alto * 0.9, -d / 2), (-w / 2 + 0.2, alto, -d / 2 + 0.1)]
        n = (Vector(pts[1]) - Vector(pts[0])).cross(Vector(pts[3]) - Vector(pts[0])).normalized()
        if n.y < 0: n = -n
        k.hull([Vector(p) + n * e for p in pts for e in (0, 0.22)], 'ConcreteDark', solid=True)
        for i in range(5):
            p = Vector(pts[2]).lerp(Vector(pts[3]), (i + 0.5) / 5) + n * 0.11
            k.path([p, p + Vector((rng.uniform(-0.1, 0.1), 0.22, -0.16)), p + Vector((rng.uniform(-0.2, 0.2), 0.3, -0.42))], 0.014, 4, 'Rust', smooth=False)
        for i in range(6): k.rock(rng.uniform(-w / 2, w / 2), 0.02, d / 2 + rng.uniform(0.05, 0.5), rng.uniform(0.09, 0.22), rng.choice(('Concrete', 'ConcreteDark')), i + seed, False)


def gaiola(k, pontos, y, h, cor='MetalPlateDark', tela='MetalPlate'):
    for (ax, az), (bx, bz) in zip(pontos, pontos[1:]):
        L = math.hypot(bx - ax, bz - az)
        yaw = math.degrees(math.atan2(bx - ax, bz - az)) - 90
        with k.frame((ax + bx) / 2, y, (az + bz) / 2, yaw):
            n = max(1, round(L / 1.4))
            for i in range(n + 1): k.box((-L / 2 + i * L / n, h / 2, 0), (0.05, h, 0.05), cor)
            for q in (0.03, h / 2, h - 0.03): k.box((0, q, 0), (L, 0.045, 0.035), cor)
            m = round(L / 0.28)
            for i in range(m): k.box((-L / 2 + (i + 0.5) * L / m, h / 2, 0), (0.012, h - 0.05, 0.012), tela)
            solido_caixa(k, -L / 2, L / 2, 0, h, -0.04, 0.04)
