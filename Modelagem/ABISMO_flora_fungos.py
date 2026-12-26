from ABISMO_flora_kit import *


def carvao(c, n=None): return mistura('Soot', 'BasaltDark', 0.25 + 0.5 * sorte(c[0], c[1], c[2]))


def c_(x): return mistura(c_(x[0]), c_(x[1]), x[2]) if isinstance(x, tuple) and len(x) == 3 and not isinstance(x[2], str) and isinstance(x[0], (str, tuple)) else rgb(x)


temas = {
    'magenta': dict(centro='FungusCapDark', meio='FungusCap', borda=('FungusCap', 'GeodePink', 0.55), verruga=('MushroomCream', 'GeodePink', 0.25), lume='FungusGlow', lamela=('FungusGlow', 'White', 0.35), corpo='GeodePink', haste='FungusStem'),
    'anil': dict(centro='VeilDeep', meio=('CastleRoof', 'LumeBlueDeep', 0.55), borda=('LumeBlue', 'CastleRoof', 0.3), verruga=('LumeCyan', 'CastleRoof', 0.25), lume='LumeCyan', lamela=('LumeCyan', 'White', 0.35), corpo='LumeBlue', haste=('FungusStem', 'IceDark', 0.35)),
    'violeta': dict(centro='BossReserved06', meio='GeodePurple', borda=('LumeViolet', 'GeodePink', 0.35), verruga=('GeodePink', 'White', 0.3), lume='LumeViolet', lamela=('LumeViolet', 'White', 0.4), corpo='LumeViolet', haste=('FungusStem', 'AlienShellLight', 0.3)),
    'verdete': dict(centro='CavernMossDark', meio=('CavernMoss', 'LumeTeal', 0.3), borda=('CavernGrassTip', 'CavernMoss', 0.3), verruga=('CavernGrassTip', 'White', 0.35), lume='LumeTeal', lamela=('LumeTeal', 'White', 0.4), corpo='LumeTeal', haste=('FungusStem', 'CavernGrassTip', 0.15)),
    'palido': dict(centro=('OldBone', 'CavernRock', 0.45), meio=('OldBone', 'CavernRockLight', 0.25), borda=('LumeWhite', 'OldBone', 0.3), verruga=('LumeWhite', 'OldBone', 0.4), lume='LumeCyan', lamela=('LumeCyan', 'White', 0.65), corpo='LumeWhite', haste='OldBone'),
    'ocre': dict(centro=('Clay', 'BarkDark', 0.35), meio=('PlasterOchre', 'Clay', 0.45), borda=('PlasterCream', 'PlasterOchre', 0.35), verruga=('MushroomCream', 'PlasterOchre', 0.2), lume='FungusGlow', lamela=('FungusGlow', 'PlasterCream', 0.45), corpo='TorchGlow', haste='FungusStem'),
}


def haste(b, caminho, raios, lados, claro='FungusStem', escuro='BarkGray', musgo=0.0, raiz=0.0, gomos=5, estria=0.09, seed=1, balanco=0.0, passos=None, fio=0.0, escamas=0, base=0.0, lume=None):
    H = caminho[-1][1]
    n = passos or b.lados(13, 7, 4)
    linha = curva(caminho, n)
    chave = [(i / (len(raios) - 1), r) for i, r in enumerate(raios)] if not isinstance(raios[0], tuple) else raios
    total = sum(np.linalg.norm(linha[i + 1] - linha[i]) for i in range(n - 1))
    feito, ts = 0.0, []
    for i in range(n):
        ts.append(feito / total)
        if i < n - 1: feito += np.linalg.norm(linha[i + 1] - linha[i])
    fase = sorte(seed, 3) * 6

    def raioEm(t, y, s):
        abre = raiz * max(0.0, 1 - max(0.0, y - base) / ((H - base) * 0.24)) ** 2.4
        return rampa(chave, t) * (1 + abre * (0.25 + 0.75 * max(0, math.cos(math.tau * s * gomos / 2 + fase)) ** 1.5) + 0.05 * math.cos(math.tau * s * 3 + y * 0.9 + fase) + 0.03 * math.sin(y * 2.3 + seed))

    def pinta(u, v, c, nn):
        if b.queimado: return carvao(c)
        faixa = 0.5 + 0.5 * math.cos(math.tau * round(v * lados - 0.5) / 2)
        q = mistura(claro, escuro, 0.06 + estria * 3 * faixa + 0.10 * sorte(round(v * lados), round(u * n), seed) + 0.32 * sobe(0.5, 0.0, (c[1] - base) / max(0.1, H - base)))
        if musgo > 0:
            m = musgo * sobe(H * 0.34, base, c[1] + H * 0.12 * ruido(c[0] * 1.3, c[1] * 0.8, c[2] * 1.3, seed)) * (0.75 + 0.5 * max(0, nn[1]))
            q = mistura(q, 'CavernMoss' if sorte(c[0], c[2], seed) > 0.4 else 'CavernMossDark', m)
        return q

    aneis, q = b.tubo(linha, [(lambda s, t=ts[i], y=linha[i][1]: raioEm(t, y, s)) for i in range(n)], lados, pinta, 0.0, topo=False, move=lambda t: (balanco * max(0.0, t) ** 1.7, 0.0))

    def naPele(t, a, fora=0.0):
        x = t * (n - 1)
        k = min(int(x), n - 2)
        f = x - k
        o = [q[j][0] + (q[j][1] * math.cos(a) + q[j][2] * math.sin(a)) * (raioEm(ts[j], linha[j][1], (a / math.tau) % 1.0) + fora) for j in (k, k + 1)]
        return o[0] + (o[1] - o[0]) * f

    if b.nivel == 0 and not b.queimado:
        for k in range(3 if fio > 0 else 0):
            a0 = fase + k * 2.1
            pts = [naPele(i / 16, a0 + 2.2 * i / 16 + 0.5 * math.sin(i * 0.6 + k), 0.012 + fio * 0.1) for i in range(1, 16)]
            b.fita(pts, lambda t: fio * (1 - 0.7 * t), mistura('FungusGlow', 'FungusStem', 0.4), lambda u, v, p, nn: 0.6 * (1 - u) ** 0.8, lume, dupla=True, move=lambda t: (balanco * t ** 1.7, 0.0))
        for k in range(escamas):
            t = 0.2 + 0.55 * (k + 0.5) / escamas
            a = k * ouro + fase
            w = rampa(chave, t) * (0.34 + 0.2 * sorte(k, seed, 8))
            da = w / rampa(chave, t) / 2
            p0, p1, pe = naPele(t, a - da, 0.01), naPele(t, a + da, 0.01), naPele(max(0.02, t - 0.055), a, w * 0.42)
            m = (balanco * t ** 1.7, 0.0)
            b.face([p0, pe, p1], mistura(claro, escuro, 0.45 + 0.3 * sorte(k, seed)), 0.0, dupla=True, move=m)
    return aneis, q, naPele


class Copa:
    def __init__(self, b, centro, eixo, R, topo, baixo, lados, lobos=5, onda_=0.05, cai=0.05, seed=1, move=(0, 0), respira=0.0, giro=0.0, prega=0.0):
        self.b, self.R, self.lados, self.seed, self.topo, self.baixo, self.lobos, self.onda, self.cai, self.prega = b, R, lados, seed, topo, baixo, lobos, onda_, cai, prega
        t = uni(eixo)
        self.x = uni(np.cross(t, v3(0, 0, 1)))
        self.z = np.cross(self.x, t)
        self.y, self.c, self.move, self.respira, self.giro = t, v3(centro), move, respira, giro

    def onde(self, f, y, a):
        o = self.onda * f ** 2
        r = self.R * f * (1 + o * math.cos(self.lobos * a + self.seed) + o * 0.6 * math.cos((self.lobos * 2 + 1) * a + self.seed * 2.3) + self.prega * f * math.cos(self.lados / 2 * a))
        queda = self.cai * self.R * max(0.0, f - 0.55) ** 2 * 4 * (math.cos(self.lobos * a + self.seed + 0.8) + 0.5 * math.cos(3 * a + self.seed * 1.7))
        return self.c + self.x * math.cos(a) * r + self.z * math.sin(a) * r + self.y * (y * self.R + queda)

    def mv(self, f): return (self.move[0], self.respira * f ** 1.6)

    def roda(self, f, y, fase=0.0, n=None):
        n = n or self.lados
        return [self.b.ponto(self.onde(f, y, math.tau * (s + fase) / n + self.giro), self.mv(f)) for s in range(n)]

    def faz(self, corTopo, corBaixo, brilhoBaixo, brilhoTopo=0.0, lumeBaixo=None, lumeTopo=None, bico=0.012):
        b = self.b
        cima = [self.roda(f, y) for f, y in self.topo]
        b.liga(cima[::-1], corTopo, brilhoTopo, lumeTopo, 0, False, False, 1.0, 0.0)
        apice = b.ponto(self.onde(0, self.topo[0][1] + bico, 0), self.mv(0))
        for s in range(self.lados): b.poli([cima[0][s], apice, cima[0][(s + 1) % self.lados]], corTopo, brilhoTopo, lumeTopo, 0, (0.0, (s + 0.5) / self.lados), [(0.0, 0), (0.0, 0), (0.0, 0)])
        if not self.baixo: return
        fundo = [cima[-1]] + [self.roda(f, y) for f, y in self.baixo]
        b.liga(fundo, corBaixo, brilhoBaixo, lumeBaixo, 0, True, False, 1.0, 0.0)

    def teto(self, f): return rampa(sorted(self.baixo), f)

    def casca(self, f): return rampa(self.topo, f)


def lamelas(copa, n, de, ate, fundura, cor, brilho, curtas=True, passos=3, lume=None, torce=0.0):
    b = copa.b
    for k in range(n):
        curta = curtas and k % 2
        a0 = math.tau * (k + 0.5) / n + copa.giro
        ini = de + (ate - de) * 0.45 if curta else de
        cima, baixo = [], []
        for i in range(passos + 1):
            t = i / passos
            f = ini + (ate - ini) * t
            a = a0 + torce * t
            y = copa.teto(f)
            d = fundura * (0.72 if curta else 1.0) * (0.25 + 0.75 * math.sin(math.pi * min(1, 0.22 + 0.78 * t)) ** 0.7) * (1 if i < passos else 0.15)
            cima.append((copa.onde(f, y + 0.004, a), copa.mv(f)))
            baixo.append((copa.onde(f, y - d, a), copa.mv(f)))
        for vez in (0, 1):
            ic, ib = [b.ponto(q, m) for q, m in cima], [b.ponto(q, m) for q, m in baixo]
            for i in range(passos):
                u0, u1 = i / passos, (i + 1) / passos
                g = [brilho(u0) * 0.2, brilho(u0), brilho(u1), brilho(u1) * 0.2]
                q = [ic[i], ib[i], ib[i + 1], ic[i + 1]]
                b.poli(q if vez else q[::-1], cor, g if vez else g[::-1], lume, 0, ((u0 + u1) / 2, k / n))


def gotas(copa, n, f, comprimentos, lume=None, cor='LumeWhite', seed=3, grossura=0.014, gota=0.05, y=None):
    b = copa.b
    for k in range(n):
        a = math.tau * (k + 0.8 * sorte(k, seed)) / n
        L = comprimentos[0] + (comprimentos[1] - comprimentos[0]) * sorte(k, seed, 2) ** 1.6
        o = copa.onde(f, copa.topo[-1][1] if y is None else y, a)
        g = gota * (0.8 + 0.6 * sorte(k, seed, 4))
        m0, m1 = copa.mv(1.0), (copa.move[0] + 0.05 * L, copa.respira)
        pts = [o + v3(0, 0.02, 0), o - v3(0, L * 0.55, 0), o - v3(0, L, 0)]
        lado = v3(math.cos(a), 0, math.sin(a))
        for eixo in ((lado, v3(-lado[2], 0, lado[0])) if b.nivel == 0 else (lado,)): b.fita(pts, grossura * 2, mistura('FungusStem', cor, 0.6), lambda u, v, p, nn: 0.15 + 0.6 * u, lume, normal=eixo, move=lambda t: (m0[0] + (m1[0] - m0[0]) * t, m0[1]))
        b.bola(o - v3(0, L + g * 0.9, 0), (g, g * 1.55, g), cor, 1.0, lume, 5, 2, 1, m1)


def verrugas(copa, n, raio, cor, brilho=0.0, seed=5, de=0.12, ate=0.86, alto=0.03, lume=None):
    b = copa.b
    for k in range(n):
        f = de + (ate - de) * math.sqrt((k + 0.5) / n)
        a = k * ouro + seed + 0.5 * sorte(k, seed)
        r = raio * (0.55 + 0.75 * sorte(k, seed, 1)) * (1.15 - 0.5 * f)
        lados = 5 + int(sorte(k, seed, 2) * 2)
        base, cume = [], []
        for s in range(lados):
            q = math.tau * s / lados + k
            e = r * (0.8 + 0.4 * sorte(k, s, seed))
            for lista, m, h in ((base, 1.0, -0.006), (cume, 0.62, alto * (0.7 + 0.6 * sorte(k, seed, 6)))):
                ff = f + e * m * math.cos(q)
                aa = a + e * m * math.sin(q) / max(0.12, f)
                if ff < 0: ff, aa = -ff, aa + math.pi
                ff = min(ff, 0.97)
                lista.append(b.ponto(copa.onde(ff, copa.casca(ff) + h, aa), copa.mv(f)))
        b.liga([base, cume], cor, brilho, lume, 0, True)
        b.poli(cume, cor, brilho, lume, 0)


def saia(b, quadro, raio, abre, desce, pontas, cor, seed=1, move=(0, 0), brilhoBorda=0.0, rasga=0.35, lume=None):
    c, x, z, y = quadro
    y = -y if y[1] < 0 else y
    x = uni(np.cross(y, v3(0, 0, 1)))
    z = np.cross(x, y)
    for vez in (0, 1):
        rodas = []
        for i, (f, d) in enumerate(((1.0, -0.08), (0.42 * abre + 0.58, 0.22), (abre, 1.0))):
            r = []
            for s in range(pontas * 2):
                a = math.tau * s / (pontas * 2)
                dente = 1 - rasga * (s % 2) * (0.5 + 0.8 * sorte(s, seed)) if i == 2 else 1.0
                rr = raio * f * (1 + (0.08 * math.cos(a * 3 + seed) if i else 0) + (0.05 * (1 if s % 2 else -1) if i == 1 else 0))
                r.append(b.ponto(c + x * math.cos(a) * rr + z * math.sin(a) * rr - y * desce * d * dente, move))
            rodas.append(r)
        b.liga(rodas, cor, lambda u, v, p, nn: brilhoBorda * u ** 3, lume, 0, vez == 0)


def topoDe(q): return q[-1][0], q[-1][3]


def pintaCopa(b, tema, lados, seed, faixas=0.0):
    t = temas[tema]
    a, m, o = c_(t['centro']), c_(t['meio']), c_(t['borda'])

    def pinta(u, v, c, n):
        if b.queimado: return carvao(c)
        q = mistura(a, m, sobe(0.0, 0.5, u)) if u < 0.5 else mistura(m, o, sobe(0.55, 1.0, u) * 0.85)
        risco = sorte(round(v * lados - 0.5), seed)
        q = tom(q, 0.88 + 0.24 * risco)
        if faixas: q = tom(q, 1 + faixas * math.sin(u * 22 + seed))
        return mistura(q, o, 0.3 * sobe(0.72, 1.0, risco) * u)

    return pinta


def coroa(b, c, eixo, R, tema, lados, seed, domo, move=(0, 0), respira=0.0, laminas=44, verrugasN=16, gotasN=12, colisao=True, raioHaste=0.15, giro=0.0, gota=1.0):
    t = temas[tema]
    if b.queimado:
        copa = Copa(b, c, eixo, R * 0.5, [(0.1, domo * 1.4), (0.5, domo * 0.9), (0.9, -0.25), (1.0, -0.75)], [(0.92, -0.72), (0.4, 0.1), (0.12, 0.2)], max(6, lados // 2), 4, 0.22, 0.4, seed, move)
        copa.faz(lambda u, v, p, n: carvao(p), lambda u, v, p, n: carvao(p), 0.0)
        return copa
    topo = [(0.1, domo * 1.0), (0.3, domo * 0.93), (0.52, domo * 0.74), (0.72, domo * 0.45), (0.88, domo * 0.1), (0.97, -domo * 0.26), (1.0, -domo * 0.48)] if b.nivel == 0 else [(0.16, domo * 0.98), (0.55, domo * 0.7), (0.86, domo * 0.14), (1.0, -domo * 0.46)] if b.nivel == 1 else [(0.35, domo * 0.88), (1.0, -domo * 0.4)]
    baixo = [(0.965, -domo * 0.55), (0.9, -domo * 0.2), (0.55, 0.015), (raioHaste * 0.7, 0.03)] if b.nivel == 0 else [(0.95, -domo * 0.5), (0.55, 0.0), (raioHaste * 0.7, 0.03)] if b.nivel == 1 else [(0.8, -domo * 0.18), (0.12, 0.02)]
    copa = Copa(b, c, eixo, R, topo, baixo, lados, 5, 0.045, 0.045, seed, move, respira, giro)
    lam, sombra = c_(t['lamela']), mistura(c_(t['meio']), t['lume'], 0.35)
    fundo = [lambda u, v, p, n: 0.13 + 0.6 * sobe(0.86, 1.0, u) + 0.12 * sobe(0.4, 0.0, u), lambda u, v, p, n: 0.2 + 0.4 * sobe(0.8, 1.0, u) + 0.2 * sobe(0.5, 0.0, u), 0.5][b.nivel]
    copa.faz(pintaCopa(b, tema, lados, seed), lambda u, v, p, n: mistura(lam, sombra, 0.35 + 0.35 * u) if u < 0.9 else lam, fundo, lambda u, v, p, n: 0.05 + 0.2 * sobe(0.55, 1.0, u) ** 2, None, t['corpo'])
    if b.nivel < 2 and laminas: lamelas(copa, laminas if b.nivel == 0 else laminas // 2, raioHaste * 1.05, 0.93, 0.085, lam, lambda u: 0.95 - 0.5 * u, True, 3 if b.nivel == 0 else 2)
    if b.nivel == 0:
        if verrugasN: verrugas(copa, verrugasN, 0.085, c_(t['verruga']), 0.16, seed, lume=t['corpo'])
        if gotasN: gotas(copa, gotasN, 0.985, (0.25 * gota, (0.16 * R + 0.3) * gota), cor=lam, seed=seed, gota=0.035 + R * 0.006)
    if colisao: b.casco([copa.onde(f, copa.casca(f), math.tau * s / 10) for f in (0.3, 0.72, 1.0) for s in range(10)])
    return copa


def colisaoHaste(b, caminho, r, partes=4, pe=1.5):
    pts = curva(caminho, partes + 1)
    for k in range(partes):
        f0, f1 = (pe, 1.0) if k == 0 else (0.95, 0.95)
        b.casco([p + v3(math.cos(t) * r * f, 0, math.sin(t) * r * f) for p, f in ((pts[k] - v3(0, 0.6 if k == 0 else 0, 0), f0), (pts[k + 1], f1)) for t in [math.tau * s / 7 for s in range(7)]])


def guarda(b, H=13.0, R=5.2, r=0.62, tema='magenta', seed=1, torto=1.1, gotasN=12, domo=0.34, verrugasN=16, andares=(), filhos=0):
    t = temas[tema]
    rng = random.Random(seed)
    a0 = rng.random() * math.tau
    d = v3(math.cos(a0), 0, math.sin(a0))
    e = v3(-d[2], 0, d[0])
    alto = H - R * domo
    caminho = [(0, -1.4, 0), (0, 0.0, 0), tuple(d * torto * 0.55 + e * torto * 0.25 + v3(0, alto * 0.34, 0)), tuple(d * torto * 0.95 - e * torto * 0.12 + v3(0, alto * 0.7, 0)), tuple(d * torto * 0.7 - e * torto * 0.3 + v3(0, alto + R * 0.05, 0))]
    balanco = 0.016 * H
    b.lume = t['lume']
    aneis, q, pele = haste(b, caminho, [(0, r * 1.45), (0.1, r * 1.3), (0.3, r * 0.92), (0.62, r * 0.74), (0.88, r * 0.78), (1.0, r * 1.3)], b.lados(12, 8, 5), c_(t['haste']), musgo=0.95, raiz=1.3, gomos=10, seed=seed, balanco=balanco, fio=r * 0.11)
    c, eixo = topoDe(q)
    c = c - v3(0, R * 0.05, 0)
    eixo = uni(eixo * 0.35 + v3(0, 1, 0) + d * 0.1)
    coroa(b, c, eixo, R, tema, b.lados(22, 14, 9), seed, domo, (balanco, 0), R * 0.022, 44, verrugasN, gotasN, raioHaste=r * 1.05 / R)
    b.halo(c - eixo * R * 0.12, R * 0.95, 1.0)
    for f, escala in andares:
        k = f * (len(q) - 1)
        i = min(int(k), len(q) - 2)
        p = q[i][0] + (q[i + 1][0] - q[i][0]) * (k - i)
        coroa(b, p, uni(v3(0, 1, 0) + (e if round(f * 10) % 2 else -e) * 0.13 + d * 0.05), R * escala, tema, b.lados(16, 11, 7), seed + round(f * 10), domo * 0.9, (balanco * f, 0), R * escala * 0.02, 28, 7, 7, raioHaste=r * 0.8 / (R * escala), giro=f * 3)
        b.halo(p - v3(0, R * escala * 0.12, 0), R * escala * 0.9, 0.7)
    if b.nivel < 2 and not b.queimado and not andares:
        i = round((len(q) - 1) * 0.8)
        saia(b, q[i], r * 0.78, 2.4, r * 1.7, b.lados(9, 6), mistura(c_(t['haste']), c_(t['meio']), 0.2), seed, (balanco * 0.75, 0), 0.4)
    for k in range(filhos):
        a = a0 + 2.2 + k * 2.3
        o = v3(math.cos(a), 0, math.sin(a)) * r * (2.6 + 0.8 * k)
        h = H * (0.2 + 0.07 * k)
        jovem(b, h, tema, seed + 20 + k, o)
    b.info.update(tronco=round(r * 1.75, 2), copa=round(R, 2), luz=dict(raio=round(R * 1.9, 2), forca=1.0, tom=lumes.index(t['lume'])))
    colisaoHaste(b, caminho[1:], r)


def jovem(b, H=1.8, tema='magenta', seed=1, onde=(0, 0, 0), fecha=0.75):
    t = temas[tema]
    b.lume = t['lume']
    o = v3(onde)
    a0 = seed * 1.7
    d = v3(math.cos(a0), 0, math.sin(a0)) * H * 0.1
    r = H * 0.085
    R = H * 0.3
    bal = 0.02 * H
    caminho = [tuple(o - v3(0, 0.45, 0)), tuple(o), tuple(o + d * 0.7 + v3(0, H * 0.4, 0)), tuple(o + d + v3(0, H * 0.74, 0))]
    aneis, q, _ = haste(b, caminho, [(0, r * 1.7), (0.3, r * 1.25), (0.7, r * 0.8), (1, r * 0.9)], b.lados(7, 5, 4), c_(t['haste']), musgo=0.8, raiz=0.5, gomos=6, seed=seed, balanco=bal, passos=b.lados(6, 4, 3))
    c = topoDe(q)[0] - v3(0, R * 0.05, 0)
    eixo = uni(d * 0.5 / H * 3 + v3(0, 1, 0))
    copa = Copa(b, c, eixo, R, [(0.25, 0.95), (0.6, 0.72), (0.9, 0.2), (1.0, -0.25), (0.96, -0.42)] if b.nivel == 0 else [(0.4, 0.9), (0.95, 0.05), (0.98, -0.35)], [(0.8, -0.3), (0.2, 0.0)], b.lados(11, 7, 5), 4, 0.05, 0.05, seed, (bal, 0), R * 0.03)
    if b.queimado:
        copa.faz(lambda u, v, p, n: carvao(p), lambda u, v, p, n: carvao(p), 0.0)
        return
    lam = c_(t['lamela'])
    copa.faz(pintaCopa(b, tema, copa.lados, seed), lam, lambda u, v, p, n: 0.45 + 0.4 * u, lambda u, v, p, n: 0.05 + 0.3 * sobe(0.55, 1.0, u) ** 2, None, t['corpo'], 0.06)
    if b.nivel == 0: verrugas(copa, 6, 0.13, c_(t['verruga']), 0.18, seed, alto=0.05, lume=t['corpo'])
    b.halo(c, R * 1.3, 0.5)
    b.casco([o + v3(math.cos(math.tau * s / 6) * r * 1.3, y, math.sin(math.tau * s / 6) * r * 1.3) for s in range(6) for y in (-0.3, H * 0.62)])
    b.info.setdefault('tronco', round(r * 1.8, 2))


def jovens(b, tema='magenta', seed=1, lista=((1.9, 0, 0), (1.1, 0.75, 0.3), (0.7, -0.35, 0.6))):
    for i, (h, x, z) in enumerate(lista): jovem(b, h, tema, seed + i * 3, (x, 0, z))
    b.info.update(tronco=round(lista[0][0] * 0.16, 2), luz=dict(raio=2.6, forca=0.55, tom=lumes.index(temas[tema]['lume'])))


def sino(b, tema='verdete', seed=1, lista=((8.8, 0.0, 0.0), (6.4, 1.5, 0.7), (4.6, -0.9, 1.4)), R=0.21):
    t = temas[tema]
    b.lume = t['lume']
    lam = c_(t['lamela'])
    for i, (H, x, z) in enumerate(lista):
        o = v3(x, 0, z)
        fora = uni(o) if np.linalg.norm(o) > 0.1 else v3(math.cos(seed), 0, math.sin(seed)) * 0.5
        r = 0.028 * H + 0.03
        rr = R * H
        fund = rr * 1.75
        alto = H - fund * 0.18
        bal = 0.03 * H
        caminho = [tuple(o * 0.55 - v3(0, 0.9, 0)), tuple(o * 0.6), tuple(o + fora * H * 0.03 + v3(0, alto * 0.45, 0)), tuple(o + fora * H * 0.10 + v3(0, alto * 0.82, 0)), tuple(o + fora * H * 0.155 + v3(0, alto, 0))]
        aneis, q, _ = haste(b, caminho, [(0, r * 1.9), (0.12, r * 1.6), (0.4, r), (1, r * 0.72)], b.lados(8, 6, 4), c_(t['haste']), musgo=0.9, raiz=0.8, gomos=8, seed=seed + i, balanco=bal, passos=b.lados(10, 6, 4))
        c, _ = topoDe(q)
        eixo = uni(fora * 0.22 + v3(0, 1, 0))
        lados = b.lados(20, 12, 8)
        k = fund / rr
        topo = [(0.12, 0.16), (0.34, 0.08), (0.56, -0.16), (0.7, -0.5), (0.8, -0.9), (0.88, -1.28), (1.0, -1.62)] if b.nivel == 0 else [(0.25, 0.12), (0.62, -0.28), (0.8, -0.9), (1.0, -1.62)] if b.nivel == 1 else [(0.5, 0.0), (1.0, -1.62)]
        if b.queimado:
            copa = Copa(b, c, eixo, rr * 0.7, [(0.25, 0.12), (0.62, -0.3), (0.7, -1.0), (0.6, -1.5)], [(0.5, -1.4), (0.3, -0.2)], 7, 3, 0.25, 0.3, seed + i, (bal, 0))
            copa.faz(lambda u, v, p, n: carvao(p), lambda u, v, p, n: carvao(p), 0.0)
            continue
        copa = Copa(b, c, eixo, rr, topo, [(0.95, -1.56), (0.78, -0.92), (0.6, -0.3), (0.1, 0.02)] if b.nivel < 2 else [(0.7, -0.9), (0.1, 0.0)], lados, 4, 0.05, 0.07, seed + i, (bal, 0), rr * 0.05, prega=0.055 if b.nivel < 2 else 0.0)
        a, m, d = c_(t['centro']), c_(t['meio']), c_(t['borda'])
        pinta = lambda u, v, p, n: tom(mistura(a, m, sobe(0.0, 0.45, u)) if u < 0.45 else mistura(m, d, sobe(0.45, 1.0, u)), 0.9 + 0.2 * (round(v * lados - 0.5) % 2))
        copa.faz(pinta, lam, lambda u, v, p, n: 0.25 + 0.45 * u, lambda u, v, p, n: 0.03 + 0.42 * sobe(0.3, 1.0, u) ** 1.8 * (1.0 if round(v * lados - 0.5) % 2 else 0.72), None, t['lume'], 0.05)
        if b.nivel == 0:
            for vez in (0, 1):
                franja, borda = [], []
                for s in range(lados * 2):
                    an = math.tau * s / (lados * 2)
                    g = 0.10 + (0.3 * sorte(s, seed, i) if s % 2 else 0.0)
                    borda.append(b.ponto(copa.onde(1.0, -1.62, an), copa.mv(1)))
                    franja.append(b.ponto(copa.onde(1.05, -1.62 - g, an), copa.mv(1)))
                b.liga([borda, franja], lam, lambda u, v, p, n: 0.55 + 0.35 * u, None, 0, vez == 0)
        ba = copa.onde(0, -1.25, 0)
        b.fita([copa.onde(0, 0.0, 0), copa.onde(0, -0.7, 0), ba], 0.03 + 0.004 * H, lam, 0.5, normal=v3(1, 0, 0), move=(bal, 0))
        g = rr * 0.2
        b.bola(ba, (g, g * 1.3, g), 'LumeWhite', 1.0, None, b.lados(8, 6, 4), b.lados(4, 3, 2), 1, (bal * 1.3, 0))
        b.halo(ba, rr * 1.5, 0.9 if i == 0 else 0.6)
        b.casco([copa.onde(f, y, math.tau * s / 8) for f, y in ((0.3, 0.1), (0.72, -0.6), (0.95, -1.6)) for s in range(8)])
        colisaoHaste(b, caminho[1:], r, 2)
    b.info.update(tronco=round(0.09 * lista[0][0], 2), copa=round(lista[0][0] * R + 1.2, 2), luz=dict(raio=round(lista[0][0] * 0.62, 2), forca=0.85, tom=lumes.index(t['lume'])))


def tampo(b, c, R, tema, seed, lados, haste_, move=(0, 0), grosso=0.13, inclina=(0, 0)):
    t = temas[tema]
    eixo = uni(v3(inclina[0], 1, inclina[1]))
    a, m, o = c_(t['centro']), c_(t['meio']), c_(t['borda'])
    topo = [(0.2, -0.02), (0.5, 0.0), (0.76, 0.018), (0.93, 0.01), (1.0, -grosso * 0.55)] if b.nivel == 0 else [(0.4, 0.0), (0.9, 0.012), (1.0, -grosso * 0.55)] if b.nivel == 1 else [(0.95, 0.0), (1.0, -grosso)]
    baixo = [(0.94, -grosso * 1.25), (0.6, -grosso * 1.05), (haste_ / R * 0.8, -grosso * 2.6)] if b.nivel < 2 else [(0.2, -grosso * 2)]
    copa = Copa(b, c, eixo, R, topo, baixo, lados, 4, 0.06, 0.012, seed, move)
    if b.queimado:
        copa.faz(lambda u, v, p, n: carvao(p), lambda u, v, p, n: carvao(p), 0.0)
        return copa

    def pinta(u, v, p, n):
        anel_ = 0.5 + 0.5 * math.sin(u * 19 + 2.2 * math.cos(v * math.tau * 2 + seed))
        return tom(mistura(mistura(a, m, 0.35 + 0.65 * anel_), o, 0.8 * sobe(0.78, 1.0, u)), 0.92 + 0.16 * sorte(round(v * lados), seed))

    lam = c_(t['lamela'])
    copa.faz(pinta, lambda u, v, p, n: mistura(lam, m, 0.35), lambda u, v, p, n: 0.62 * sobe(0.72, 1.0, u) + 0.12, lambda u, v, p, n: 0.4 * sobe(0.93, 1.0, u), None, t['lume'], -0.008)
    if b.nivel == 0: lamelas(copa, 22, haste_ / R * 1.1, 0.9, 0.05, lam, lambda u: 0.75 - 0.25 * u, False, 2)
    b.casco([copa.onde(1.0, y, math.tau * s / 12) for s in range(12) for y in (0.012, -grosso * 1.6)])
    return copa


def mesa(b, tema='verdete', seed=1, lista=((0.95, 1.7, 2.9, 0.4), (1.9, 1.75, 0.6, 2.4), (2.85, 1.8, -2.0, 1.2), (3.8, 2.6, -0.4, -1.2))):
    t = temas[tema]
    b.lume = t['lume']
    for i, (H, R, x, z) in enumerate(lista):
        r = 0.1 + R * 0.13 + H * 0.025
        o = v3(x, 0, z)
        g = v3(0, 0, 0)
        for (h2, r2, x2, z2) in lista: g += v3(x2, 0, z2) / len(lista)
        pe = o + (g - o) * 0.28
        bal = 0.004 * H
        caminho = [tuple(pe - v3(0, 0.8, 0)), tuple(pe), tuple(pe * 0.45 + o * 0.55 + v3(0, H * 0.45, 0)), tuple(o + v3(0, H - R * 0.2, 0))]
        haste(b, caminho, [(0, r * 1.35), (0.25, r * 1.1), (0.6, r * 0.82), (1, r * 1.35)], b.lados(9, 6, 4), c_(t['haste']), musgo=0.9, raiz=0.9, gomos=8, seed=seed + i, passos=b.lados(8, 5, 3), balanco=bal)
        tampo(b, o + v3(0, H, 0), R, tema, seed + i, b.lados(18, 12, 8), r * 1.3, (bal, 0))
        b.halo(o + v3(0, H - R * 0.16, 0), R * 0.9, 0.55)
        colisaoHaste(b, caminho[1:], r, 2, 1.3)
    if b.nivel == 0 and not b.queimado:
        for k in range(5):
            a = k * ouro + seed
            q = lista[k % len(lista)]
            jovem(b, 0.45 + 0.35 * sorte(k, seed), tema, seed + 40 + k, (q[2] * 0.5 + math.cos(a) * 1.5, 0, q[3] * 0.5 + math.sin(a) * 1.5))
    alcance = max(math.hypot(q[2], q[3]) + 0.35 * q[1] for q in lista)
    b.info.update(tronco=round(alcance, 2), copa=round(max(math.hypot(q[2], q[3]) + q[1] for q in lista), 2), luz=dict(raio=round(lista[-1][1] * 2.2, 2), forca=0.6, tom=lumes.index(t['lume'])))


def veu(b, H=8.4, tema='palido', seed=1, R=1.75, abre=2.7):
    t = temas[tema]
    b.lume = 'LumeCyan'
    r = 0.045 * H
    a0 = seed * 1.3
    d = v3(math.cos(a0), 0, math.sin(a0))
    alto = H - R * 0.75
    bal = 0.022 * H
    caminho = [(0, -1.0, 0), (0, 0, 0), tuple(d * 0.25 + v3(0, alto * 0.4, 0)), tuple(d * 0.5 + v3(0, alto, 0))]
    aneis, q, _ = haste(b, caminho, [(0, r * 1.7), (0.15, r * 1.45), (0.5, r * 1.0), (1, r * 0.85)], b.lados(11, 7, 5), c_(t['haste']), 'CavernRockLight', musgo=0.75, raiz=0.7, gomos=10, seed=seed, balanco=bal, fio=r * 0.14)
    c, _ = topoDe(q)
    eixo = uni(d * 0.12 + v3(0, 1, 0))
    lados = b.lados(16, 11, 7)
    topo = [(0.16, 0.7), (0.42, 0.55), (0.68, 0.26), (0.88, -0.12), (1.0, -0.5)] if b.nivel == 0 else [(0.3, 0.64), (0.8, 0.05), (1.0, -0.5)]
    copa = Copa(b, c, eixo, R, topo, [(0.9, -0.52), (0.5, -0.1), (0.15, 0.0)], lados, 5, 0.04, 0.05, seed, (bal, 0), R * 0.03)
    if b.queimado:
        copa.faz(lambda u, v, p, n: carvao(p), lambda u, v, p, n: carvao(p), 0.0)
        colisaoHaste(b, caminho[1:], r, 3)
        return
    copa.faz(lambda u, v, p, n: tom(mistura('DeepBlue', 'CavernRockLight', 0.15 + 0.5 * u), 0.85 + 0.3 * sorte(round(v * lados), round(u * 9), seed)), 'LumeCyan', 0.45, lambda u, v, p, n: 0.03 + 0.12 * u, None, 'LumeCyan', 0.05)
    if b.nivel == 0: verrugas(copa, 18, 0.1, 'LumeCyan', 0.75, seed, 0.1, 0.92, 0.035)
    n = b.lados(15, 10, 0)
    y0, y1 = alto - R * 0.1, H * 0.16
    passos = b.lados(8, 5)

    def pano(t, a):
        f = 0.16 + 0.84 * math.sin(min(1.0, t * 1.02) * math.pi / 2) ** 0.85
        rr = abre * f * (1 + 0.06 * math.cos(5 * a + seed) * t)
        eixo_ = d * (0.5 - 0.3 * t)
        return v3(math.cos(a) * rr, y0 + (y1 - y0) * t + 0.18 * math.cos(5 * a + seed + 0.7) * t, math.sin(a) * rr) + eixo_

    larg = (0.095 + 0.011 * H * 0.5) * (1 if b.nivel == 0 else 1.5)
    if n:
        for sentido in (1, -1):
            for k in range(n):
                an = math.tau * k / n
                pts = [pano(i / passos, an + sentido * 1.15 * (i / passos) ** 0.9) for i in range(passos + 1)]
                normal = lambda u, an=an, s=sentido: v3(math.cos(an + s * 1.15 * u), 0.45, math.sin(an + s * 1.15 * u))
                b.fita(pts, lambda u: larg * (0.55 + 0.6 * u), 'LumeWhite', lambda u, v, p, nn: 0.12 + 0.62 * u ** 1.6, None, normal, True, lambda u: (bal * (1 - 0.4 * u) + 0.05 * u, 0.06 * u))
        barra = [pano(1.0, math.tau * s / (n * 2)) for s in range(n * 2 + 1)]
        b.fita(barra, larg * 1.35, 'LumeWhite', 0.95, None, lambda u: v3(math.cos(math.tau * u), 0.3, math.sin(math.tau * u)), True, (bal * 0.6 + 0.05, 0.06))
        gola = [pano(0.02, math.tau * s / n) for s in range(n + 1)]
        b.fita(gola, larg * 1.2, 'LumeWhite', 0.3, None, lambda u: v3(math.cos(math.tau * u), 0.3, math.sin(math.tau * u)), True, (bal, 0))
    else:
        rodas = [[b.ponto(pano(tt, math.tau * s / 8), (bal * 0.7, 0)) for s in range(8)] for tt in (1.0, 0.6, 0.1)]
        b.liga(rodas, lambda u, v, p, nn: mistura('LumeWhite', 'DeepBlue', 0.75 * (round(v * 8 + u * 2) % 2)), lambda u, v, p, nn: 0.45 * (1 - u))
    b.halo((d[0] * 0.3, H * 0.42, d[2] * 0.3), abre * 1.05, 0.75)
    colisaoHaste(b, caminho[1:], r, 3)
    b.casco([copa.onde(f, copa.casca(f), math.tau * s / 10) for f in (0.3, 0.75, 1.0) for s in range(10)])
    b.info.update(tronco=round(r * 1.8, 2), copa=round(abre, 2), luz=dict(raio=round(abre * 2.1, 2), forca=0.9, tom=lumes.index('LumeCyan')))


def trombeta(b, tema='violeta', seed=1, lista=((3.6, 0.0, 0.0), (2.6, 1.35, 0.6), (1.8, -0.9, 1.1))):
    t = temas[tema]
    b.lume = t['lume']
    a, m, d, lam = c_(t['centro']), c_(t['meio']), c_(t['borda']), c_(t['lamela'])
    for i, (H, x, z) in enumerate(lista):
        o = v3(x, 0, z)
        fora = uni(o) if np.linalg.norm(o) > 0.1 else v3(math.cos(seed + 2), 0, math.sin(seed + 2)) * 0.6
        R = H * 0.46
        lados = b.lados(18, 11, 7)
        bal = 0.018 * H
        perfil = [(-0.12, 0.13), (0.0, 0.12), (0.2, 0.085), (0.42, 0.1), (0.62, 0.17), (0.8, 0.33), (0.92, 0.56), (0.98, 0.82), (0.96, 1.0)] if b.nivel == 0 else [(-0.12, 0.13), (0.1, 0.1), (0.5, 0.12), (0.8, 0.33), (0.97, 0.98)] if b.nivel == 1 else [(-0.1, 0.14), (0.5, 0.12), (0.97, 0.98)]
        fase = seed + i * 1.9

        def ponto(y, f, s, dentro=0.0):
            an = math.tau * s / lados
            onda_ = f ** 2.2
            rr = R * f * (1 + 0.10 * onda_ * math.cos(5 * an + fase) + (0.04 * (1 if s % 2 else -1) if b.nivel < 2 and y > 0.05 else 0))
            yy = H * y + H * 0.075 * onda_ * (math.cos(5 * an + fase + 1.0) + 0.5 * math.cos(2 * an + fase))
            q = v3(math.cos(an) * rr, yy, math.sin(an) * rr)
            q = q + fora * H * 0.16 * max(0, y) ** 2 - v3(0, dentro, 0)
            return o + q

        mv = lambda y: (bal * max(0, y) ** 1.6, 0.02 * H * max(0, y - 0.7))
        rodas = [[b.ponto(ponto(y, f, s), mv(y)) for s in range(lados)] for y, f in perfil]
        if b.queimado:
            b.liga(rodas, lambda u, v, p, n: carvao(p))
            b.liga([rodas[-1], [b.ponto(ponto(0.7, 0.2, s)) for s in range(lados)]], lambda u, v, p, n: carvao(p))
            continue
        fora_ = lambda u, v, p, n: tom(mistura(mistura(c_(t['haste']), a, sobe(0.1, 0.6, u)), m, sobe(0.5, 0.95, u)), 0.94 + (0.06 + 0.16 * sobe(0.3, 0.7, u)) * (round(v * lados - 0.5) % 2))
        b.liga(rodas, fora_, lambda u, v, p, n: (0.32 * sobe(0.35, 0.8, u) if round(v * lados) % 2 else 0.0) + 0.3 * sobe(0.9, 1.0, u), None, 0)
        dentro = [rodas[-1]] + [[b.ponto(ponto(y, f, s, 0.02 * H), mv(y)) for s in range(lados)] for y, f in (((0.955, 0.84), (0.9, 0.57), (0.8, 0.33), (0.7, 0.17)) if b.nivel == 0 else ((0.85, 0.4), (0.72, 0.17)))]
        b.liga(dentro, lambda u, v, p, n: mistura(d, a, sobe(0.1, 0.7, u)), lambda u, v, p, n: 0.25 * (1 - u) + 0.8 * u ** 2.5, None, 0)
        b.tampa(dentro[-1], 'LumeWhite', 1.0, None, False, None, (0, 0))
        meio = o + fora * H * 0.16 * 0.6 + v3(0, H * 0.72, 0)
        b.halo(meio + v3(0, H * 0.12, 0), R * 0.75, 0.8 if i == 0 else 0.5)
        if b.nivel == 0 and i == 0:
            for k in range(6):
                an = k * ouro
                q = o + v3(math.cos(an), 0, math.sin(an)) * 0.24 * H * (0.8 + 0.5 * sorte(k, seed)) - v3(0, 0.02, 0)
                b.bola(q, (0.07 * H * 0.35, 0.05 * H * 0.4, 0.07 * H * 0.35), 'CavernMoss', 0.0, None, 6, 2, 0)
        b.casco([ponto(y, f, s) for y, f in ((-0.08, 0.14), (0.5, 0.13)) for s in range(0, lados, max(1, lados // 6))])
        b.casco([ponto(y, f, s) for y, f in ((0.5, 0.13), (0.8, 0.36), (0.97, 0.95)) for s in range(0, lados, max(1, lados // 9))])
    H = lista[0][0]
    b.info.update(tronco=round(0.42 + 0.1 * H, 2), copa=round(H * 0.55 + 0.8, 2), luz=dict(raio=round(H * 1.15, 2), forca=0.7, tom=lumes.index(t['lume'])))


def cacho(b, tema='anil', seed=1, n=17, H=3.6, espalha=1.15):
    t = temas[tema]
    b.lume = t['lume']
    lam = c_(t['lamela'])
    n = b.lados(n, n - 5, 7)
    for k in range(n):
        f = math.sqrt((k + 0.4) / n)
        a = k * ouro + seed
        h = H * (1.0 - 0.62 * f ** 1.4) * (0.82 + 0.3 * sorte(k, seed))
        o = v3(math.cos(a), 0, math.sin(a)) * espalha * f * 0.45
        fora = v3(math.cos(a), 0, math.sin(a)) * (0.12 + 0.55 * f) * H * 0.3
        r = 0.022 * H * (0.7 + 0.5 * sorte(k, seed, 1))
        R = 0.105 * H * (0.65 + 0.7 * sorte(k, seed, 2)) * (1.1 if k < 3 else 0.9)
        bal = 0.03 * h
        pts = [o - v3(0, 0.35, 0), o + fora * 0.12 + v3(0, h * 0.3, 0), o + fora * 0.55 + v3(0, h * 0.72, 0), o + fora + v3(0, h, 0)]
        aneis, q = b.tubo(curva(pts, b.lados(6, 4, 3)), lambda u: r * (1.35 - 0.75 * u), b.lados(5, 4, 3), lambda u, v, p, nn: carvao(p) if b.queimado else mistura(mistura(c_(t['haste']), 'CavernMossDark', 0.75 * sobe(0.5, 0.0, u)), c_(t['centro']), 0.15), 0.0, topo=False, move=lambda u, bal=bal: (bal * u ** 1.6, 0))
        c, dd = topoDe(q)
        lados = b.lados(9, 7, 5)
        copa = Copa(b, c, uni(dd * 0.7 + v3(0, 0.8, 0)), R, [(0.35, 0.52), (0.78, 0.26), (1.0, -0.16)] if b.nivel == 0 else [(0.6, 0.42), (1.0, -0.14)], [(0.25, 0.02)], lados, 3, 0.03, 0.03, seed + k, (bal, 0), R * 0.08)
        if b.queimado:
            copa.faz(lambda u, v, p, nn: carvao(p), lambda u, v, p, nn: carvao(p), 0.0)
            continue
        copa.faz(pintaCopa(b, tema, lados, seed + k), lam, lambda u, v, p, nn: 0.4 + 0.5 * u, lambda u, v, p, nn: 0.06 + 0.35 * u ** 3, None, t['corpo'], 0.05)
    b.bola((0, -0.05, 0), (espalha * 0.62, 0.28, espalha * 0.62), lambda u, v, p, nn: carvao(p) if b.queimado else 'CavernMoss' if sorte(p[0], p[2]) > 0.45 else 'CavernMossDark', 0.0, None, b.lados(10, 7, 5), 3, 0, treme=0.12, seed=seed)
    b.halo((0, H * 0.62, 0), H * 0.42, 0.75)
    b.casco([v3(math.cos(math.tau * s / 7) * e, y, math.sin(math.tau * s / 7) * e) for s in range(7) for y, e in ((-0.2, espalha * 0.45), (H * 0.45, espalha * 0.42))])
    b.info.update(tronco=round(espalha * 0.55, 2), copa=round(H * 0.45, 2), luz=dict(raio=round(H * 0.95, 2), forca=0.7, tom=lumes.index(t['lume'])))


def disco(b, borda, fundo, alto, baixo, corTopo, corBaixo, brilhoTopo, brilhoBaixo, lume, move=(0, 0), n=11):
    niveis_ = [(0.0, 1.0), (0.45, 0.9), (0.8, 0.62), (1.0, 0.0)] if b.nivel == 0 else [(0.0, 1.0), (0.7, 0.7), (1.0, 0.0)] if b.nivel == 1 else [(0.0, 1.0), (1.0, 0.0)]
    meio = fundo
    poe = lambda t, h, s: b.ponto(meio + (borda(s / n) - meio) * t + v3(0, h, 0), move)
    cima = [[poe(max(0.02, t), alto * a, s) for s in range(n)] for t, a in niveis_]
    b.liga(cima[::-1], corTopo, brilhoTopo, lume, 0, False, False, 1.0, 0.0)
    b.poli(cima[0][::-1], corTopo, 0.0, lume, 0, (0.0, 0.0))
    embaixo = [cima[-1]] + [[poe(t, -baixo * a, s) for s in range(n)] for t, a in (((0.93, 0.35), (0.6, 0.8), (0.1, 1.0)) if b.nivel == 0 else ((0.8, 0.6), (0.1, 1.0)) if b.nivel == 1 else ((0.1, 1.0),))]
    b.liga(embaixo, corBaixo, brilhoBaixo, lume, 0, True, False, 1.0, 0.0)
    b.poli(embaixo[-1], corBaixo, 0.1, lume, 0, (0.0, 0.0))


def corPrateleira(b, tema, seed, n, faixa=0.5):
    if b.queimado: return (lambda u, v, p, nn: carvao(p)), (lambda u, v, p, nn: carvao(p)), 0.0, 0.0
    t = temas[tema]
    a, m, o, lam = c_(t['centro']), c_(t['meio']), c_(t['borda']), c_(t['lamela'])
    topo = lambda u, v, p, nn: tom(mistura(mistura(a, m, sobe(0.1, 0.6, u) * (1 - faixa) + faixa * (0.5 + 0.5 * math.sin(u * 14 + seed))), o, sobe(0.72, 0.98, u)), 0.9 + 0.2 * sorte(round(v * n), seed))
    return topo, lambda u, v, p, nn: mistura(mistura(lam, 'MushroomCream', 0.5), m, 0.2 + 0.3 * u), lambda u, v, p, nn: 0.22 * sobe(0.9, 1.0, u), lambda u, v, p, nn: 0.12 + 0.4 * sobe(0.6, 1.0, u)


def prateleira(b, c, fora, R, tema, seed, fundo=0.8, grosso=0.13, lados=12, move=(0, 0)):
    f, c = uni(fora), v3(c)
    x = uni(np.cross(v3(0, 1, 0), f))

    def borda(s):
        an = math.tau * s
        rr = R * (1 + 0.08 * math.cos(an * 5 + seed) + 0.05 * math.cos(an * 8 + seed * 2)) if math.sin(an) > 0 else R
        return c + x * math.cos(an) * rr + f * math.sin(an) * rr * (fundo if math.sin(an) > 0 else 0.35) + v3(0, 0.06 * R * math.cos(an * 3 + seed), 0)

    ct, cb, gt, gb = corPrateleira(b, tema, seed, lados)
    disco(b, borda, c - f * R * 0.05, R * grosso * 0.75, R * grosso * 1.5, ct, cb, gt, gb, temas[tema]['lume'], move, lados)
    return [borda(s / 10) + v3(0, h, 0) for s in range(10) for h in (R * grosso * 0.1, -R * grosso * 0.8)] + [c + v3(0, R * grosso * 0.7, 0)]


def aba(b, eixo, rt, a, alcance, abre, tema, seed, grosso=0.2, lados=13, move=(0, 0)):
    eixo = v3(eixo)

    def borda(s):
        if s < 0.62:
            t = s / 0.62 * 2 - 1
            an, r = a + t * abre, rt * 0.92 + alcance * max(0.0, 1 - abs(t) ** 2.4) ** 0.62 * (1 + 0.06 * math.cos(t * 7 + seed))
        else:
            t = 1 - (s - 0.62) / 0.38 * 2
            an, r = a + t * abre * 0.85, rt * 0.7
        return eixo + v3(math.cos(an) * r, 0.05 * math.cos(s * 19 + seed) * alcance * (s < 0.62), math.sin(an) * r)

    ct, cb, gt, gb = corPrateleira(b, tema, seed, lados, 0.35)
    meio = eixo + v3(math.cos(a), 0, math.sin(a)) * (rt + alcance * 0.3)
    disco(b, borda, meio, grosso * 0.35, grosso * 1.6, ct, cb, gt, gb, temas[tema]['lume'], move, lados)
    return [borda(s / 12) + v3(0, h, 0) for s in range(12) for h in (0.02, -grosso)] + [meio + v3(0, grosso * 0.34, 0)]


def escada(b, H=9.6, r=1.2, tema='ocre', seed=1, alcance=1.5):
    t = temas[tema]
    b.lume = t['lume']
    lados = b.lados(20, 12, 7)
    n = b.lados(14, 7, 4)
    linha = curva([(0, -1.3, 0), (0, 0, 0), (0.3, H * 0.4, 0.12), (0.12, H * 0.75, -0.18), (0.0, H, 0)], n)
    topoY = linha[-1][1]

    def raio(y, s):
        abre = max(0.0, 1 - max(0.0, y) / (H * 0.24)) ** 2.4
        return r * (1.05 - 0.16 * sobe(0, H * 0.7, y)) * (1.0 + abre * (0.2 + 1.0 * max(0, math.cos(math.tau * s * 5 / 2 + seed)) ** 2.2) + 0.085 * math.cos(math.tau * s * 5 + y * 0.35) + 0.035 * math.cos(math.tau * s * 9 - y * 0.9)) * (1.0 + 0.16 * sobe(H * 0.8, H, y))

    def pinta(u, v, c, nn):
        if b.queimado: return carvao(c)
        sulco = 0.5 + 0.5 * math.cos(math.tau * v * 5 + c[1] * 0.35)
        q = mistura('DeadWood', 'OldBone', 0.2 + 0.55 * sulco + 0.2 * sorte(round(v * lados), round(u * n), seed))
        return mistura(q, 'CavernMoss' if sorte(c[0], c[2]) > 0.4 else 'CavernMossDark', 0.95 * sobe(H * 0.4, 0.0, c[1] + H * 0.16 * ruido(c[0], c[1] * 0.7, c[2], seed)))

    rodas = []
    for i, p in enumerate(linha):
        ids = []
        for s in range(lados):
            a = math.tau * s / lados
            alto = 0.15 + 1.5 * max(0, ruido(math.cos(a) * 1.7, math.sin(a) * 1.7, seed)) + 0.4 * (s % 2) * sorte(s, seed) if i == n - 1 else 0.0
            ids.append(b.ponto(p + v3(math.cos(a) * raio(p[1], s / lados), alto, math.sin(a) * raio(p[1], s / lados))))
        rodas.append(ids)
    b.liga(rodas, pinta)
    dentro = [b.ponto(v3(math.cos(math.tau * s / lados) * r * 0.8, topoY - 0.02, math.sin(math.tau * s / lados) * r * 0.8)) for s in range(lados)]
    b.liga([rodas[-1], dentro], (lambda u, v, p, nn: carvao(p)) if b.queimado else (lambda u, v, p, nn: tom(mistura('BarkDark', 'DeadWood', 0.5), 0.8 + 0.4 * sorte(round(v * lados)))))
    b.tampa(dentro, (lambda u, v, p, nn: carvao(p)) if b.queimado else (lambda u, v, p, nn: 'CavernMoss' if sorte(p[0], p[2]) > 0.5 else 'CavernMossDark'), 0.0, None, False, (0, topoY + 0.06, 0))

    def eixoEm(y):
        for j in range(n - 1):
            if linha[j][1] <= y <= linha[j + 1][1]: return linha[j] + (linha[j + 1] - linha[j]) * (y - linha[j][1]) / (linha[j + 1][1] - linha[j][1])
        return linha[-1]

    if b.nivel < 2 and not b.queimado:
        for k in range(7):
            a, y = k * ouro + 0.4, H * (0.2 + 0.62 * ((k * 0.37) % 1))
            alto = 0.5 + 0.7 * sorte(k, seed)
            pts = []
            for j in range(5):
                yy = y + (j / 4 - 0.5) * alto * 2
                e = eixoEm(yy)
                aa = a + 0.12 * math.sin(j * 1.7 + k)
                pts.append(v3(e[0], yy, e[2]) + v3(math.cos(aa), 0, math.sin(aa)) * (raio(yy, (aa / math.tau) % 1) + 0.015))
            b.fita(pts, lambda u: 0.02 + 0.16 * math.sin(math.pi * u), 'LumeWhite', lambda u, v, p, nn: 0.95 * math.sin(math.pi * min(1, max(0, u))) ** 0.5, None, lambda u, a=a: v3(math.cos(a), 0, math.sin(a)), True)
    passos = int((topoY - 0.3) / 0.9)
    for k in range(passos):
        y = 0.75 + k * (topoY - 0.85) / passos
        a = 0.7 + k * math.radians(46) + seed
        e = eixoEm(y)
        rt = raio(y, (a / math.tau) % 1)
        casco = aba(b, (e[0], y, e[2]), rt, a, alcance * (0.9 + 0.25 * sorte(k, seed)), 0.92, tema, seed + k, 0.2, b.lados(15, 10, 6))
        b.casco(casco)
        if k % 2 == 0: b.halo(v3(e[0], y - 0.25, e[2]) + v3(math.cos(a), 0, math.sin(a)) * (rt + alcance * 0.4), alcance * 0.75, 0.4)
        if b.nivel == 0 and not b.queimado:
            for j in range(1 + k % 2):
                an = a + 1.6 + j * 1.35 + sorte(k, j)
                yy = y + 0.1 + 0.3 * sorte(j, k, 3)
                aba(b, (e[0], yy, e[2]), raio(yy, (an / math.tau) % 1), an, 0.28 + 0.3 * sorte(k, j, seed), 0.3, tema, seed + k * 7 + j, 0.12, 7)
    if b.nivel < 2 and not b.queimado:
        for k in range(4): jovem(b, 0.4 + 0.35 * sorte(k, seed), tema, seed + 60 + k, (math.cos(k * 1.3) * r * 0.5, topoY, math.sin(k * 1.3) * r * 0.5))
    for k in range(4):
        p0, p1 = topoY * k / 4, topoY * (k + 1) / 4
        b.casco([eixoEm(max(0, y)) * v3(1, 0, 1) + v3(math.cos(math.tau * s / 9) * r * f, y, math.sin(math.tau * s / 9) * r * f) for s in range(9) for y, f in ((p0 - (1.0 if k == 0 else 0), 1.6 if k == 0 else 1.0), (p1, 1.0))])
    b.halo((0, topoY + 0.7, 0), 1.4, 0.4)
    b.info.update(tronco=round(r * 2.0, 2), copa=round(r + alcance * 1.1, 2), luz=dict(raio=4.8, forca=0.65, tom=lumes.index(t['lume'])))


def bufas(b, tema='palido', seed=1, lista=((0.62, 0, 0), (0.4, 0.85, 0.25), (0.28, 0.35, -0.68), (0.2, -0.62, 0.4))):
    import bmesh
    t = temas[tema]
    b.lume = t['lume']
    for i, (r, x, z) in enumerate(lista):
        c = v3(x, r * 0.74, z)
        placa = lambda u, v, p, nn, c=c, r=r: carvao(p) if b.queimado else mistura(mistura(c_(t['meio']), 'CavernMossDark', 0.75 * sobe(0.1, -0.6, (p[1] - c[1]) / r)), c_(t['borda']), 0.75 * sobe(0.0, 0.9, (p[1] - c[1]) / r))
        bm = bmesh.new()
        bmesh.ops.create_icosphere(bm, subdivisions=2 if b.nivel == 0 and i < 2 else 1, radius=1.0)
        giro = lambda q: v3(q[0] * math.cos(seed + i) - q[2] * math.sin(seed + i), q[1], q[0] * math.sin(seed + i) + q[2] * math.cos(seed + i))
        chato = v3(1, 0.86, 1)
        if b.nivel == 2:
            for f in bm.faces: b.poli([b.ponto(c + giro(v3(*v.co)) * r * chato, (0, 0.03 * r)) for v in f.verts][::-1], placa, 0.25)
        else:
            for f in bm.faces: b.poli([b.ponto(c + giro(v3(*v.co)) * r * 0.9 * chato, (0, 0.03 * r)) for v in f.verts][::-1], 'LumeWhite', 0.0 if b.queimado else 1.0)
            for v in bm.verts:
                n = v3(*v.co)
                viz = sorted([v3(*f.calc_center_median()) for f in v.link_faces], key=lambda q: math.atan2(uni(np.cross(n, v3(0.3, 1, 0.2))) @ q, np.cross(uni(np.cross(n, v3(0.3, 1, 0.2))), n) @ q))
                fora = [uni(n + (uni(q) - n) * 0.8) for q in viz]
                base = [b.ponto(c + giro(q) * r * 0.9 * chato, (0, 0.03 * r)) for q in fora]
                cume = [b.ponto(c + giro(uni(n + (q - n) * 0.86)) * r * 1.0 * chato, (0, 0.03 * r)) for q in fora]
                meio = b.ponto(c + giro(n) * r * 1.05 * chato, (0, 0.03 * r))
                p = [b.p[j] for j in base]
                certo = np.cross(b.p[cume[0]] - p[0], p[1] - p[0]) @ giro(n) if len(p) > 2 else 1
                ordem = 1 if np.cross(p[1] - p[0], p[2] - p[0]) @ giro(n) > 0 else -1
                m = len(base)
                for s in range(m):
                    a_, b_ = base[s], base[(s + 1) % m]
                    c2, d2 = cume[(s + 1) % m], cume[s]
                    b.poli([a_, b_, c2, d2][::ordem], placa, 0.0)
                    b.poli([d2, c2, meio][::ordem], placa, 0.0 if b.queimado else 0.05)
        bm.free()
        b.casco([c + v3(math.sin(f) * math.cos(math.tau * s / 7) * r, math.cos(f) * r * 0.86, math.sin(f) * math.sin(math.tau * s / 7) * r) for f in (0.5, 1.2, 2.0) for s in range(7)])
        b.halo(c, r * 1.8, 0.5 if i == 0 else 0.3)
    b.info.update(tronco=round(lista[0][0] * 1.1, 2), luz=dict(raio=2.4, forca=0.5, tom=lumes.index(b.lume)))


def miudos(b, tema='anil', seed=1, tipo='sino', n=7, H=0.42):
    t = temas[tema]
    b.lume = t['lume']
    lam = c_(t['lamela'])
    n = b.lados(n, n - 2, 3)
    for k in range(n):
        f = math.sqrt((k + 0.3) / n)
        a = k * ouro + seed
        h = H * (1.0 - 0.55 * f) * (0.75 + 0.5 * sorte(k, seed))
        o = v3(math.cos(a), 0, math.sin(a)) * f * H * 0.75
        d = v3(math.cos(a), 0, math.sin(a)) * h * 0.22 * f
        r = 0.035 * h + 0.004
        bal = 0.05 * h
        b.tubo([o - v3(0, 0.06, 0), o + d * 0.3 + v3(0, h * 0.5, 0), o + d + v3(0, h * 0.86, 0)] if b.nivel == 0 else [o - v3(0, 0.06, 0), o + d + v3(0, h * 0.86, 0)], lambda u: r * (1.4 - 0.6 * u), 4 if b.nivel == 0 else 3, lambda u, v, p, nn: mistura(c_(t['haste']), 'CavernMossDark', 0.6 * (1 - u)), lambda u, v, p, nn: 0.25 * u, topo=False, move=lambda u, bal=bal: (bal * u, 0))
        c = o + d + v3(0, h * 0.84, 0)
        lados = 6 if b.nivel == 0 else 5
        if tipo == 'sino': topo, baixo, R = [(0.45, 0.55), (0.85, -0.15), (1.0, -0.75)], [(0.2, 0.1)], h * 0.2
        elif tipo == 'chapeu': topo, baixo, R = [(0.55, 0.34), (1.0, -0.1)], [(0.2, 0.04)], h * 0.36
        else: topo, baixo, R = [(0.3, -0.1), (0.75, 0.25), (1.0, 0.5)], [(0.2, -0.3)], h * 0.26
        copa = Copa(b, c, uni(d * 1.4 + v3(0, h, 0)), R, topo, baixo, lados, 3, 0.05, 0.04, seed + k, (bal, 0))
        if tipo == 'taca':
            copa.topo = [(0.12, -0.05), (0.55, 0.02), (1.0, 0.5)]
            copa.baixo = [(0.5, -0.22), (0.12, -0.35)]
        copa.faz(pintaCopa(b, tema, lados, seed + k), lam, lambda u, v, p, nn: 0.55 + 0.4 * u, (lambda u, v, p, nn: 0.12 + 0.55 * u ** 2) if tipo != 'taca' else (lambda u, v, p, nn: 0.95 - 0.6 * u), None, t['lume'], 0.15 if tipo != 'taca' else -0.02)
    b.info.update(luz=dict(raio=round(H * 2.6, 2), forca=0.35, tom=lumes.index(t['lume'])))


def orelhas(b, tema='ocre', seed=1, lista=((0.0, 0.0, 0.62), (0.45, 0.5, 0.42), (-0.4, 0.72, 0.36), (0.1, 1.05, 0.28), (-0.55, -0.35, 0.3))):
    b.lume = temas[tema]['lume']
    for i, (x, y, R) in enumerate(lista):
        casco = prateleira(b, (x, y, 0.0), v3(x * 0.25, 0, 1), R, tema, seed + i, 0.85, 0.15, b.lados(14, 9, 6))
        if R > 0.55: b.casco(casco)
    maior = max(q[2] for q in lista)
    b.halo((lista[0][0], lista[0][1] - 0.1, maior * 0.5), maior * 1.1, 0.45)
    b.info.update(luz=dict(raio=round(maior * 2.4, 2), forca=0.4, tom=lumes.index(b.lume)))


modelos = {
    'guarda_a': (guarda, dict(H=13.0, R=5.0, r=0.6, seed=1), dict(queima=True)),
    'guarda_b': (guarda, dict(H=17.5, R=6.6, r=0.82, seed=4, torto=1.6, tema='anil', gotasN=15, verrugasN=20, filhos=2), dict(queima=True)),
    'guarda_c': (guarda, dict(H=9.0, R=3.9, r=0.46, seed=9, torto=0.9, domo=0.42, gotasN=9, verrugasN=13, tema='violeta'), dict(queima=True)),
    'pagode_a': (guarda, dict(H=15.5, R=3.6, r=0.6, seed=12, torto=0.8, domo=0.36, tema='verdete', andares=((0.72, 1.3), (0.5, 1.02)), gotasN=8, verrugasN=9), dict(queima=True)),
    'pagode_b': (guarda, dict(H=10.5, R=2.6, r=0.44, seed=17, torto=0.7, domo=0.4, tema='magenta', andares=((0.66, 1.4),), gotasN=8, verrugasN=9), dict(queima=True)),
    'sino_a': (sino, dict(), dict(queima=True)),
    'sino_b': (sino, dict(tema='anil', seed=5, lista=((11.0, 0, 0), (7.6, -1.6, 0.9))), dict(queima=True)),
    'mesa_a': (mesa, dict(), dict(queima=True)),
    'mesa_b': (mesa, dict(tema='ocre', seed=6, lista=((1.0, 1.5, 3.3, -0.6), (1.95, 1.6, 2.6, 2.0), (2.9, 1.7, 0.1, 3.1), (3.85, 1.7, -2.3, 1.7), (4.8, 1.7, -2.6, -0.9), (5.75, 3.4, 0.4, -0.7))), dict(queima=True)),
    'veu_a': (veu, dict(), dict(queima=True)),
    'veu_b': (veu, dict(H=5.6, R=1.2, abre=1.8, seed=5), dict(queima=True)),
    'trombeta_a': (trombeta, dict(), dict(queima=True)),
    'trombeta_b': (trombeta, dict(tema='anil', seed=7, lista=((4.6, 0, 0), (3.0, -1.5, 0.5), (2.2, 0.7, 1.4), (1.5, 0.9, -1.0))), dict(queima=True)),
    'cacho_a': (cacho, dict(), dict(queima=True)),
    'cacho_b': (cacho, dict(tema='magenta', seed=8, n=13, H=2.4, espalha=0.85), dict(queima=True)),
    'escada_a': (escada, dict(), dict(queima=True)),
    'jovem_a': (jovens, dict(), dict(queima=True)),
    'jovem_b': (jovens, dict(tema='anil', seed=5, lista=((2.6, 0, 0), (1.5, -0.8, 0.4))), dict(queima=True)),
    'jovem_c': (jovens, dict(tema='violeta', seed=9, lista=((1.5, 0, 0), (1.1, 0.6, 0.5), (0.8, 0.5, -0.5), (0.6, -0.5, 0.2))), dict(queima=True)),
    'bufa_a': (bufas, dict(), dict()),
    'bufa_b': (bufas, dict(tema='violeta', seed=4, lista=((0.9, 0, 0), (0.45, 1.05, 0.2), (0.3, 0.75, 0.75))), dict()),
    'miudo_a': (miudos, dict(H=0.62, n=6), dict(niveis=(0, 1))),
    'miudo_b': (miudos, dict(tema='magenta', tipo='chapeu', seed=3, n=5, H=0.5), dict(niveis=(0, 1))),
    'miudo_c': (miudos, dict(tema='violeta', tipo='taca', seed=5, n=5, H=0.42), dict(niveis=(0, 1))),
    'miudo_d': (miudos, dict(tema='verdete', tipo='chapeu', seed=8, n=7, H=0.38), dict(niveis=(0, 1))),
    'orelha_a': (orelhas, dict(), dict(chao=False)),
    'orelha_b': (orelhas, dict(tema='verdete', seed=4, lista=((0, 0, 1.5), (1.3, 0.9, 1.0), (-1.2, 1.25, 0.8), (0.3, 1.9, 0.65), (-0.9, -0.8, 0.6))), dict(chao=False)),
    'orelha_c': (orelhas, dict(tema='anil', seed=7, lista=((0, 0, 2.6), (2.1, 1.2, 1.5), (-2.0, 1.0, 1.3), (0.4, 2.0, 1.1))), dict(chao=False)),
}


def modela(nomes_):
    for nome in nomes_:
        f, args, jeito = modelos[nome]
        faz(nome, f, **jeito, **args)


def fotos(lista, prefixo, giro=0.0, **mais):
    if not comFoto: return
    grupos = {}
    for n in lista: grupos.setdefault(n.rsplit('_', 1)[0], []).append(n)
    for g, ns in grupos.items(): vitrine('shots/%s_%s.png' % (prefixo, g), [(n, 'perto', 180.0 if g == 'orelha' else giro) for n in ns], passo=0.7 if g in ('miudo', 'bufa', 'jovem') else 2.0, tamanho=(1300, 760), fov=35, **mais)


if __name__ == '__main__':
    alvo = pedido()
    lista = [n for n in modelos if not alvo or any(n.startswith(a) for a in alvo)]
    modela(lista)
    fotos(lista, 'f')
