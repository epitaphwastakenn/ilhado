from ZM_patio import *

familias = {'Crystal': ('Crystal', 'GlacierBlue', 'CoreBlue'), 'ToxicLight': ('ToxicLight', 'TrinitLight', 'ToxicGlow'), 'Magic': ('Magic', 'FleaLight', 'Magic'), 'RedRock': ('HullRed', 'BossReserved04', 'LightBladeRed')}


def de_frente(p, superficie):
    if superficie == 'parede': return p.frame(0, 0, 0, 0, 90)
    if superficie == 'teto': return p.frame(0, 0, 0, 0, 180)
    return p.frame(0, 0, 0)


def lente(p, rng, r, h, cor, n=14, perfil=((1.0, 0.0), (0.9, 0.16), (0.66, 0.6), (0.34, 0.9), (0.1, 1.0)), torto=0.16, em='k', liso=True, rz=1.0):
    raios = [r * rng.uniform(1 - torto, 1 + torto) for _ in range(n)]
    raios = [(raios[i - 1] + raios[i] * 2 + raios[(i + 1) % n]) / 4 for i in range(n)]
    linhas = [[(math.cos(math.tau * s / n) * raios[s] * f, h * a * (1 + rng.uniform(-0.08, 0.08)), math.sin(math.tau * s / n) * raios[s] * f * rz) for s in range(n)] for f, a in perfil]
    p.aneis(linhas, cor, liso=liso, em=em)
    return raios


@peca
def cristal(p, rng, n=7, h=1.3, cor='Crystal', superficie='chao', base='SlateDark', brilha=True, alcance=4.5):
    clara, meia, luz = familias.get(cor, (cor, tom(cor), cor))
    with de_frente(p, superficie):
        lente(p, rng, h * 0.42, h * 0.12, base, 9, ((1.0, 0.0), (0.82, 0.7), (0.4, 1.0)), 0.2, liso=False)
        for i in range(n):
            alto = h * (1.0 if i == 0 else rng.uniform(0.32, 0.74))
            a = math.tau * i / max(1, n - 1) + rng.uniform(-0.3, 0.3)
            d = 0.0 if i == 0 else h * rng.uniform(0.14, 0.27)
            r = h * (0.105 if i == 0 else rng.uniform(0.05, 0.085))
            deita = rng.uniform(0, 7) if i == 0 else rng.uniform(16, 40)
            with p.frame(math.cos(a) * d, -0.0, math.sin(a) * d, 90 - math.degrees(a), deita):
                acende = brilha and i in (1, 4)
                fundo = -0.02 if deita < 10 else 0.03
                pontos = [[(math.cos(math.tau * s / 6) * q, y, math.sin(math.tau * s / 6) * q) for s in range(6)] for y, q in ((fundo, r * 0.8), (alto * 0.62, r), (alto * 0.8, r * 0.93))]
                desvio = (rng.uniform(-0.3, 0.3) * r, rng.uniform(-0.3, 0.3) * r)
                pontos.append([(desvio[0] + math.cos(math.tau * s / 6) * r * 0.05, alto, desvio[1] + math.sin(math.tau * s / 6) * r * 0.05) for s in range(6)])
                p.aneis(pontos, (lambda q, s: luz) if acende else (lambda q, s: clara if (s + i) % 3 else meia), em='g' if acende else 'c')
        for camada in 'kgc':
            for v in getattr(p, camada).bm.verts:
                q = p.m.inverted() @ v.co
                if q.y < 0:
                    q.y = 0
                    v.co = p.m @ q
        if brilha: p.luz(0, h * 0.6, h * 0.5, luz, alcance, 1.2, 0.12, 0.6)
        if h > 0.8: p.casco([(math.cos(math.tau * s / 6) * h * 0.26, y, math.sin(math.tau * s / 6) * h * 0.26) for s in range(6) for y in (0, h * 0.7)])


def ramo(p, rng, a, direcao, comp, r, cor, passos=5, solta=0.0, lados=5):
    pts, raios = [], []
    q, d = Vector(a), Vector(direcao).normalized()
    giro = rng.uniform(-0.5, 0.5)
    for i in range(passos + 1):
        t = i / passos
        grosso = r * (1 - t) ** 0.75 + 0.004
        q = q + d * (comp / passos if i else 0)
        pts.append(Vector((q.x, grosso * 0.35 + solta * math.sin(t * math.pi) * comp, q.z)))
        raios.append(grosso)
        giro = giro * 0.6 + rng.uniform(-0.55, 0.55)
        c, s = math.cos(giro), math.sin(giro)
        d = Vector((d.x * c - d.z * s, 0, d.x * s + d.z * c))
    p.cano(pts, raios, cor, lados)
    return pts


def casulo(p, rng, x, z, r, h, cor, escura, brilho, aceso=True, aberto=True):
    with p.frame(x, 0, z, rng.uniform(0, 360), rng.uniform(4, 20)):
        n = 9
        gomo = lambda s: 1.0 + (0.09 if s % 3 == 0 else -0.05)
        linhas = [[(math.cos(math.tau * s / n) * r * f * gomo(s), h * y, math.sin(math.tau * s / n) * r * f * gomo(s)) for s in range(n)] for y, f in ((-0.02, 0.85), (0.18, 1.06), (0.48, 1.0), (0.78, 0.66), (0.92, 0.52), (0.95, 0.42), (0.8, 0.38))]
        p.aneis(linhas, lambda i, s: escura if i == 0 or i > 3 else (escura if s % 3 == 0 else cor), liso=True)
        if aberto: p.torno([(r * 0.42, h * 0.8), (r * 0.36, h * 0.93), (r * 0.12, h * 1.02)], brilho if aceso else 'Black', 7, em='g' if aceso else 'k')


@peca
def crescimento(p, rng, r=1.2, superficie='chao', cor='LichPurple', escura='BossReserved06', brilho='LichGlow', casulos=3, ramos=9, aceso=True, h=3.0, alcance=4.5):
    em = 'g' if aceso else 'k'
    if superficie == 'coluna':
        for k in range(5):
            fase = math.tau * k / 5
            pts, raios = [], []
            for i in range(11):
                t = i / 10
                boca = (abs(t - 0.5) * 2) ** 2.4
                d = r * (0.16 + 0.55 * boca) * (0.85 + 0.3 * rng.random())
                a = fase + t * 2.4 + 0.3 * math.sin(t * 7 + k)
                pts.append((math.cos(a) * d, h * t, math.sin(a) * d))
                raios.append(r * (0.1 + 0.06 * boca) * (1.15 if i % 3 == 1 else 0.95))
            p.cano(pts, raios, cor if k % 2 else escura, 7)
            for i in (3, 5, 7):
                q = Vector(pts[i])
                fora = Vector((q.x, 0, q.z)).normalized()
                if rng.random() < 0.7: p.bola(q + fora * raios[i] * 0.75, raios[i] * rng.uniform(0.45, 0.7), brilho if aceso else 'MummyCloth', 1, em)
        for y in (0.0, h):
            with p.frame(0, y, 0, 0, 0 if y == 0 else 180):
                lente(p, rng, r * 0.95, r * 0.18, escura)
                for i in range(6): ramo(p, rng, (math.cos(math.tau * i / 6) * r * 0.6, 0, math.sin(math.tau * i / 6) * r * 0.6), (math.cos(math.tau * i / 6), 0, math.sin(math.tau * i / 6)), r * rng.uniform(0.6, 1.1), r * 0.075, cor if i % 2 else escura, 5)
        p.casco([(math.cos(math.tau * s / 6) * r * 0.4, y, math.sin(math.tau * s / 6) * r * 0.4) for s in range(6) for y in (0, h)])
        if aceso: p.luz(r * 0.7, h * 0.5, r * 0.4, brilho, alcance, 1.3, 0.2, 0.5)
        return
    with de_frente(p, superficie):
        lente(p, rng, r * 0.5, r * 0.22, cor, 11, torto=0.25)
        for i in range(4):
            a = math.tau * i / 4 + rng.uniform(-0.4, 0.4)
            with p.frame(math.cos(a) * r * 0.42, 0, math.sin(a) * r * 0.42): lente(p, rng, r * rng.uniform(0.24, 0.36), r * rng.uniform(0.06, 0.1), escura, 8, ((1, 0), (0.75, 0.65), (0.3, 1.0)), 0.3)
        for i in range(ramos):
            a = math.tau * i / ramos + rng.uniform(-0.25, 0.25)
            d = Vector((math.cos(a), 0, math.sin(a)))
            comp = r * rng.uniform(0.6, 0.95)
            pts = ramo(p, rng, d * r * 0.3, d, comp, r * rng.uniform(0.055, 0.1), cor if i % 3 else escura, 5, rng.choice((0, 0, 0.05)))
            if i % 2 == 0: ramo(p, rng, pts[3], (d.z * (1 if i % 4 else -1) + d.x * 0.5, 0, -d.x * (1 if i % 4 else -1) + d.z * 0.5), comp * 0.4, r * 0.035, escura, 4, lados=5)
            if rng.random() < 0.6: p.bola(pts[2] + Vector((0, r * 0.045, 0)), r * rng.uniform(0.028, 0.05), brilho if aceso else 'MummyCloth', 0, em)
        for i in range(casulos):
            a = math.tau * i / max(1, casulos) + rng.uniform(-0.4, 0.4)
            d = r * (0.12 if i == 0 else rng.uniform(0.3, 0.45))
            q = r * (0.2 if i == 0 else rng.uniform(0.11, 0.16))
            casulo(p, rng, math.cos(a) * d, math.sin(a) * d, q, q * rng.uniform(2.1, 2.8), cor, escura, brilho, aceso)
        for i in range(6):
            a, d = rng.random() * math.tau, r * rng.uniform(0.2, 0.55)
            p.bola((math.cos(a) * d, r * 0.17 * max(0, 1 - (d / (r * 0.5)) ** 2) + r * 0.02, math.sin(a) * d), r * rng.uniform(0.03, 0.055), brilho if aceso else 'MummyCloth', 0, em)
        if aceso: p.luz(0, r * 0.75, 0.05, brilho, alcance, 1.2, 0.2, 0.5)


@peca
def fungo(p, rng, n=5, h=0.45, superficie='chao', cor='TimberRed', luz='LichGlow', aceso=True, pe_='MushroomCream', terra='Mud', alcance=2.6):
    em = 'g' if aceso else 'k'
    if superficie == 'parede':
        for i in range(n):
            x, y = rng.uniform(-0.3, 0.3) * n / 5, (i - (n - 1) / 2) * h * 0.42
            r = h * rng.uniform(0.32, 0.6)
            meia = lambda f, yy, zz: [(x + math.cos(math.pi * s / 8) * r * f, y + yy, 0.0 + math.sin(math.pi * s / 8) * r * f * zz) for s in range(9)]
            g = r * 0.2
            p.aneis([meia(0.55, -g * 0.9, 0.7), meia(0.96, -g * 0.12, 0.86), meia(1.0, g * 0.1, 0.9), meia(0.8, g * 0.75, 0.8), meia(0.3, g * 1.15, 0.6)], lambda q, s: pe_ if q == 0 else cor if q == 1 or q == 3 else tom(cor), liso=True)
            for k in range(3):
                a, d = math.radians(rng.uniform(30, 150)), r * rng.uniform(0.45, 0.72)
                p.bola((x + math.cos(a) * d, y + g * 0.62, math.sin(a) * d * 0.82), r * 0.07, luz if aceso else 'EyeWhite', 0, em)
        if aceso: p.luz(0, 0, 0.35, luz, alcance, 0.7, 0.15, 0.5)
        return
    lente(p, rng, h * 0.82, h * 0.13, terra, 11, ((1, 0), (0.86, 0.45), (0.5, 0.9), (0.2, 1.0)), 0.3)
    for i in range(n):
        a = math.tau * i / n + rng.uniform(-0.3, 0.3)
        d = 0 if i == 0 else h * rng.uniform(0.32, 0.6)
        alto = h * (1.0 if i == 0 else rng.uniform(0.35, 0.72))
        x, z = math.cos(a) * d, math.sin(a) * d
        tx, tz = math.cos(a) * alto * 0.18, math.sin(a) * alto * 0.18
        g = alto * 0.085
        p.cano([(x, 0.0, z), (x + tx * 0.2, alto * 0.45, z + tz * 0.2), (x + tx, alto * 0.86, z + tz)], [g * 1.5, g, g * 0.85], pe_, 7)
        r = alto * rng.uniform(0.34, 0.46)
        with p.frame(x + tx, alto * 0.8, z + tz, 90 - math.degrees(a), 12):
            p.torno([(g * 0.9, alto * 0.025), (r * 0.94, -r * 0.03), (r, r * 0.06), (r * 0.86, r * 0.32), (r * 0.5, r * 0.56), (r * 0.12, r * 0.64)], lambda q, s: 'MushroomCream' if q == 0 else tom(cor) if q == 1 else cor, 10)
            for k in range(4):
                b = math.tau * k / 4 + i
                p.bola((math.cos(b) * r * 0.62, r * 0.46, math.sin(b) * r * 0.62), r * 0.09, luz if aceso else 'EyeWhite', 0, em)
    if aceso: p.luz(0, h * 0.9, h * 0.5, luz, alcance, 0.7, 0.15, 0.5)


@peca
def poca_acida(p, rng, r=1.2, borda='ToxicDark', meio='ToxicLight', centro='ToxicGlow', acesa=True, terreno=False, bolhas=6):
    n = 22
    fase = rng.uniform(0, 9)
    raio = [r * (1 + 0.34 * noise.noise(Vector((math.cos(math.tau * s / n) * 1.1 + fase, math.sin(math.tau * s / n) * 1.1, fase))) + 0.1 * noise.noise(Vector((math.cos(math.tau * s / n) * 2.6, math.sin(math.tau * s / n) * 2.6 + fase, 3)))) for s in range(n)]
    anel_ = lambda f, y: [(math.cos(math.tau * s / n) * raio[s] * f, y, math.sin(math.tau * s / n) * raio[s] * f) for s in range(n)]
    em = 'g' if acesa else 'k'
    sobe = 0.03 if terreno else 0.006
    p.aneis([anel_(1.2 if terreno else 1.0, -0.06 if terreno else 0.0), anel_(0.97 if terreno else 0.985, sobe), anel_(0.9, sobe + 0.008)], borda, (True, True), True)
    f = 0.006
    p.aneis([anel_(0.9, sobe + 0.002), anel_(0.89, sobe + 0.008 + f), anel_(0.58, sobe + 0.012 + f)], meio, (False, True), False, em)
    miolo = [0.5 * (1 + 0.5 * noise.noise(Vector((math.cos(math.tau * s / n) * 1.2 - fase, math.sin(math.tau * s / n) * 1.2, 7)))) for s in range(n)]
    dentro = [(math.cos(math.tau * s / n) * r * miolo[s], sobe + 0.02 + f, math.sin(math.tau * s / n) * r * miolo[s]) for s in range(n)]
    p.aneis([[(x * 1.01, sobe + 0.011 + f, z * 1.01) for x, _, z in dentro], dentro], centro, (False, True), False, em)
    for i in range(bolhas):
        a, d = rng.random() * math.tau, r * 0.6 * math.sqrt(rng.random())
        p.bola((math.cos(a) * d, sobe + 0.012, math.sin(a) * d), rng.uniform(0.03, 0.075) * min(1.3, r), centro, 0, em, chao=0.0)
    if acesa: p.luz(0, 0.5, 0, centro, 3.5 * max(0.7, min(1.4, r)), 0.9, 0.15, 0.7)


@peca
def gelo(p, rng, tipo='estalactites', w=1.6, h=0.7, d=0.22, cor='GlacierIce', n=None):
    if tipo == 'estalactites':
        n = n or max(4, round(w / 0.17))
        k = max(2, round(w / 0.42))
        for i in range(k):
            with p.frame(-w / 2 + (i + 0.5) * w / k, 0, rng.uniform(-0.2, 0.2) * d, 0, 180): lente(p, rng, w / k * 0.72, 0.05 + 0.004 * i, 'GlacierBlue' if i % 2 else cor, 9, ((1.0, 0.0), (0.8, 0.6), (0.35, 1.0)), 0.25, 'c', False, max(0.4, d * 1.2 / (w / k)))
        for i in range(n):
            x = -w / 2 + (i + 0.5) * w / n + rng.uniform(-0.03, 0.03)
            z = rng.uniform(-0.3, 0.3) * d
            a = h * rng.uniform(0.25, 1.0) ** 1.3
            r = min(0.075, 0.03 + a * 0.06)
            p.torno([(0.004, -0.03 - a), (r * 0.36, -0.03 - a * 0.62), (r * 0.6, -0.03 - a * 0.36), (r * 0.72, -0.03 - a * 0.3), (r, -0.02)], cor if i % 3 else 'Ice', 6, (x, 0, z), em='c')
    elif tipo == 'coluna':
        p.torno([(w * 0.5, 0.0), (w * 0.34, h * 0.04), (w * 0.2, h * 0.16), (w * 0.13, h * 0.42), (w * 0.12, h * 0.6), (w * 0.2, h * 0.86), (w * 0.36, h * 0.97), (w * 0.46, h)], lambda i, s: cor if (s + i) % 4 else 'Ice', 9, em='c')
        for i in range(6):
            a = math.tau * i / 6 + 0.4
            q = h * rng.uniform(0.12, 0.3)
            p.torno([(0.004, h - q), (0.03, h - q * 0.5), (0.055, h - 0.01)], 'Ice', 6, (math.cos(a) * w * 0.34, 0, math.sin(a) * w * 0.34), em='c')
        p.casco([(math.cos(math.tau * s / 6) * w * 0.2, y, math.sin(math.tau * s / 6) * w * 0.2) for s in range(6) for y in (0, h)])
    else:
        raios = lente(p, rng, w / 2, 0.02, cor, 13, ((1.0, 0.0), (0.97, 0.7), (0.9, 1.0)), 0.24, 'c', False)
        for i in range(4):
            a = rng.random() * math.tau
            q = Vector((math.cos(a), 0, math.sin(a))) * w * 0.05
            u = Vector((math.cos(a), 0, math.sin(a)))
            pts = [q]
            for k in range(4):
                g = rng.uniform(-0.6, 0.6)
                u = Vector((u.x * math.cos(g) - u.z * math.sin(g), 0, u.x * math.sin(g) + u.z * math.cos(g)))
                pts.append(pts[-1] + u * w * 0.08)
            for b, c in zip(pts, pts[1:]):
                l = Vector(((c - b).z, 0, -(c - b).x)).normalized() * 0.006
                quad = [tuple(v + Vector((0, 0.0262, 0))) for v in (b - l, b + l, c + l, c - l)]
                f = p.face(quad, 'EyeWhite', 'k')
                f.normal_update()
                if f.normal.y < 0: f.normal_flip()


@peca
def neve_monte(p, rng, r=1.3, h=0.5, encosto=None, cor='Snow', achata=0.8, pegadas=False):
    volta = {None: math.tau, 'parede': math.pi, 'canto': math.pi / 2}[encosto]
    n = {None: 16, 'parede': 10, 'canto': 7}[encosto]
    fecha = encosto is None
    total = n if fecha else n - 1
    crista = rng.uniform(0, math.tau)
    raios = [r * (1 + 0.28 * noise.noise(Vector((math.cos(volta * i / total) * 1.3 + crista, math.sin(volta * i / total) * 1.3, r)))) for i in range(n)]
    perfil = ((1.0, 0.0), (0.93, 0.05), (0.78, 0.24), (0.56, 0.58), (0.32, 0.86), (0.12, 0.98))
    linhas = []
    for f, a in perfil:
        linha = []
        for s in range(n):
            t = volta * s / total
            onda = 1 + (0.16 * math.sin(t * 2 + crista) + 0.08 * math.sin(t * 5 + crista * 2)) * f * (1 - f) * 4
            linha.append(Vector((math.cos(t) * raios[s] * f, h * a * onda, math.sin(t) * raios[s] * f * (achata if encosto != 'canto' else 1))))
        linhas.append(linha)
    if fecha:
        p.aneis(linhas, cor, liso=True)
    else:
        em = p.k
        rows = [[em.vert(q) for q in linha] for linha in linhas]
        topo = em.vert((0, h, 0))
        pe0 = em.vert((0, 0, 0))
        faces, lisas = [], []
        for i in range(len(rows) - 1):
            for s in range(n - 1): lisas.append(em.bm.faces.new((rows[i][s], rows[i][s + 1], rows[i + 1][s + 1], rows[i + 1][s])))
        for s in range(n - 1): lisas.append(em.bm.faces.new((rows[-1][s], rows[-1][s + 1], topo)))
        for lado in (0, n - 1): faces.append(em.bm.faces.new([row[lado] for row in rows] + [topo, pe0]))
        faces.append(em.bm.faces.new([pe0] + rows[0]))
        for f in faces + lisas: f.material_index = em.slot(cor)
        em.closed(faces + lisas)
        p.marca(lisas, em)
    if h > 0.35: p.casco([tuple(q) for q in linhas[1][::2]] + [tuple(q) for q in linhas[3][::2]] + ([] if fecha else [(0, 0, 0), (0, h * 0.9, 0)]))


@peca
def alga(p, rng, tipo='pendurada', n=7, comp=1.2, w=1.0, cor='TreantMoss', escura='PineDark'):
    def fita_alga(pts, larg, c, lado):
        k = len(pts)
        linhas = []
        for i, q in enumerate(pts):
            t = i / (k - 1)
            l = larg * (0.35 + 0.65 * math.sin(math.pi * min(1, t * 0.8 + 0.18))) * (1 if i < k - 1 else 0.25)
            a = Vector(lado) * l / 2
            linhas.append([Vector(q) - a, Vector(q) + a])
        p.folha(linhas, c, 0.007)
    if tipo == 'chao':
        lente(p, rng, w * 0.3, w * 0.09, escura, 10, torto=0.25)
        for i in range(n):
            a = math.tau * i / n + rng.uniform(-0.3, 0.3)
            u = Vector((math.cos(a), 0, math.sin(a)))
            pts, q, g = [], u * w * 0.06, a
            for k in range(6):
                t = k / 5
                pts.append(Vector((q.x, max(0.014, w * 0.088 * (1 - t * 1.9)) + 0.02 * abs(math.sin(k * 2 + i)) + 0.0005 * i, q.z)))
                g += rng.uniform(-0.45, 0.45)
                q = q + Vector((math.cos(g), 0, math.sin(g))) * w * 0.115
            fita_alga(pts, w * rng.uniform(0.07, 0.12), cor if i % 3 else escura, (-u.z, 0.0, u.x))
            if i % 2: p.bola(pts[3] + Vector((0, 0.012, 0)), w * 0.028, 'MossGreen', 0)
        return
    fundo = tipo == 'parede'
    m = max(3, round(w / 0.3))
    for i in range(m):
        with p.frame(-w / 2 + (i + 0.5) * w / m, 0.02 * (i % 2) if fundo else 0, 0 if fundo else rng.uniform(-0.05, 0.05) * w, 0, 90 if fundo else 180): lente(p, rng, w / m * rng.uniform(0.7, 0.95), 0.075 + 0.006 * i, escura if i % 2 else 'MossGreen', 8, ((1.0, 0.0), (0.85, 0.6), (0.4, 1.0)), 0.25, rz=0.6)
    for i in range(n):
        x = -w / 2 + (i + 0.5) * w / n + rng.uniform(-0.03, 0.03)
        z = 0.035 + 0.02 * (i % 2) if fundo else rng.uniform(-0.06, 0.06) * w
        l = comp * rng.uniform(0.45, 1.0)
        fase = rng.uniform(0, 6)
        pts = [(x + 0.035 * math.sin(fase + k * 1.1) * k / 5, (0.03 if fundo else -0.012) - l * k / 6, z + (0.03 * (1 + math.sin(fase + k * 1.4)) * k / 6 if fundo else 0.05 * math.sin(fase + k * 1.3) * k / 6)) for k in range(7)]
        fita_alga(pts, rng.uniform(0.06, 0.11), cor if i % 3 else escura, (math.cos(fase * 0.12), 0, math.sin(fase * 0.12) * 0.3))
        if i % 2 == 0: p.bola(Vector(pts[3]) + Vector((0.0, 0, 0.02)), 0.026, 'MossGreen', 0)
