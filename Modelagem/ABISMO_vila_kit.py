import ABISMO_moveis as MOV
from ABISMO_kit import *

escuras = ('WoodDark', 'RoofShingleDark', 'RootDark')
plantas = ('CavernGrass', 'CavernMoss', 'CavernGrassTip')
flores = ('FungusGlow', 'LumeCyan', 'GeodePink', 'LumeViolet')


class interno:
    def __init__(self, b): self.b = b

    def __enter__(self):
        self.b.m, self.b.mg, self.b.d, self.b.g
        self.antes = {q: self.b.kits[q] for q in 'dg'}
        self.b.kits['d'], self.b.kits['g'] = self.b.kits['m'], self.b.kits['mg']
        return self.b

    def __exit__(self, *_): self.b.kits.update(self.antes)


estilos['interno'] = dict(estilos['reboco'], base='PlasterWhite', tons=('Marble',), raros=('PlasterWhite',), tinta=0.0, relevo=0.0)
estilos['interno_creme'] = dict(estilos['interno'], base='PlasterCream', tons=('PlasterCream',), raros=('PlasterCream',))
estilos['interno_ocre'] = dict(estilos['interno'], base='AdobeLight', tons=('AdobeLight',), raros=('AdobeLight',))
estilos['lambri'] = dict(estilos['tabua'], base='PlankDark', tinta=0.3, relevo=0.0)
for nome_ in ('sala', 'nobre'): estilos[nome_] = dict(estilos[nome_], tinta=0.0, relevo=0.0)


def lado_de(cx, s):
    x0, x1, z0, z1 = cx
    return {'f': ((x0, z1), (x1, z1)), 'd': ((x1, z1), (x1, z0)), 't': ((x1, z0), (x0, z0)), 'e': ((x0, z0), (x0, z1))}[s]


def u_de(cx, s, p):
    x0, x1, z0, z1 = cx
    return {'f': p - x0, 'd': z1 - p, 't': x1 - p, 'e': p - z0}[s]


def cresce(cx, f=0.0, t=0.0, e=0.0, d=0.0): return (cx[0] - e, cx[1] + d, cx[2] - t, cx[3] + f)


def na_parede(b, cx, s, y0):
    a, c = lado_de(cx, s)
    return b.frame(a[0], y0, a[1], vento(a, c))


def comprimento(cx, s): return math.dist(*lado_de(cx, s))


def V(s, p, w, lo, hi, tipo='janela', **op): return dict(s=s, p=p, w=w, lo=lo, hi=hi, tipo=tipo, **op)


def ponto_parede(cx, s, p, t=0.0):
    x0, x1, z0, z1 = cx
    return {'f': (p, z1), 'd': (x1, p), 't': (p, z0), 'e': (x0, p)}[s]


def ripa(b, p, q, w, z, sai, cor, camada='k', lados=True):
    (u0, v0), (u1, v1) = p, q
    d = Vector((u1 - u0, v1 - v0))
    if d.length < 0.03: return
    n = Vector((-d.y, d.x)).normalized() * w / 2
    f = [(u0 - n.x, v0 - n.y), (u1 - n.x, v1 - n.y), (u1 + n.x, v1 + n.y), (u0 + n.x, v0 + n.y)]
    s = z + sai
    getattr(b, camada).pol([(x, y, s) for x, y in f], cor)
    if lados:
        for (x0, y0), (x1, y1) in ((f[0], f[1]), (f[2], f[3])): b.d.quad((x0, y0, z), (x1, y1, z), (x1, y1, s), (x0, y0, s), tom(cor))


def reta(b, u0, v0, u1, v1, z, sai, cor, camada='k', junta=''):
    if u1 - u0 < 0.02 or v1 - v0 < 0.02: return
    s = z + sai
    getattr(b, camada).quad((u0, v0, s), (u1, v0, s), (u1, v1, s), (u0, v1, s), cor)
    b.d.tijolo(u0, v0, z, u1, v1, s, tom(cor), sem=('tfbc' if v1 - v0 > (u1 - u0) * 2 else 'tfed' if u1 - u0 > (v1 - v0) * 2 else 'tf') + junta)


def painel(b, u0, u1, v0, v1, z, sai, cor, desenho, larg=0.13):
    w, h = u1 - u0, v1 - v0
    if w < 0.4 or h < 0.35: return
    g = larg * 0.5
    if desenho == 'x':
        ripa(b, (u0, v0 + g), (u1, v1 - g), larg, z, sai, cor)
        ripa(b, (u0, v1 - g), (u1, v0 + g), larg, z, sai * 0.8, cor)
    elif desenho == '/': ripa(b, (u0, v0 + g), (u1, v1 - g), larg * 1.1, z, sai, cor)
    elif desenho == '\\': ripa(b, (u0, v1 - g), (u1, v0 + g), larg * 1.1, z, sai, cor)
    elif desenho == '^':
        m = (u0 + u1) / 2
        ripa(b, (u0, v0 + g), (m, v1 - g), larg, z, sai, cor)
        ripa(b, (m, v1 - g), (u1, v0 + g), larg, z, sai, cor)
    elif desenho == 'v':
        m = (u0 + u1) / 2
        ripa(b, (u0, v1 - g), (m, v0 + g), larg, z, sai, cor)
        ripa(b, (m, v0 + g), (u1, v1 - g), larg, z, sai, cor)
    elif desenho == 'o':
        m, n = (u0 + u1) / 2, (v0 + v1) / 2
        for p, q in (((u0, n), (m, v0 + g)), ((m, v0 + g), (u1, n)), ((u1, n), (m, v1 - g)), ((m, v1 - g), (u0, n))): ripa(b, p, q, larg, z, sai, cor)
    elif desenho == '|':
        n = max(1, round(w / 0.62))
        for i in range(1, n): reta(b, u0 + w * i / n - larg / 2, v0, u0 + w * i / n + larg / 2, v1, z, sai, cor)


def trama(b, cx, y0, h, t, furos=(), cor='WoodDark', lados='fdte', sai=0.05, larg=0.2, meio=None, baixo='xox', cima='/|\\', passo=1.45, seed=1):
    rng = random.Random(seed)
    for s in lados:
        L = comprimento(cx, s)
        meus = sorted((u_de(cx, s, f['p']) - f['w'] / 2, u_de(cx, s, f['p']) + f['w'] / 2, f['lo'], f['hi'], f['tipo']) for f in furos if f['s'] == s)
        z, e = t / 2, t / 2 + sai
        with na_parede(b, cx, s, y0):
            corta = lambda v0, v1, r: sorted({-t / 2 - r, L + t / 2 + r} | {q for p0, p1, lo, hi, k in meus if lo < v1 - 0.02 and hi > v0 + 0.02 for q in (p0, p1)})
            aberto = lambda u, v: any(p0 < u < p1 and lo < v < hi for p0, p1, lo, hi, k in meus)
            alturas = [f for f in meus if f[2] > 0.4]
            regua = meio if meio is not None else (min(f[2] for f in alturas) - 0.17 if alturas else h * 0.42)
            for v0, v1, r in ((0.0, larg * 1.15, sai * 1.25), (regua, regua + larg * 0.8, sai * 0.9), (h - larg * 0.95, h, sai * 1.15)):
                q = corta(v0, v1, r)
                for u0, u1 in zip(q, q[1:]):
                    if u1 - u0 > 0.05 and not aberto((u0 + u1) / 2, (v0 + v1) / 2): reta(b, u0, v0, u1, v1, z, r, cor)
            fixos = [0.0, L] + [q for p0, p1, lo, hi, k in meus for q in (p0 - larg / 2, p1 + larg / 2)]
            fixos = sorted(q for q in fixos if -0.01 <= q <= L + 0.01)
            postes = []
            for u in fixos:
                if postes and u - postes[-1] < larg * 1.3: continue
                if postes and u - postes[-1] > passo * 1.25:
                    a, n = postes[-1], round((u - postes[-1]) / passo)
                    postes += [a + (u - a) * i / n for i in range(1, n)]
                postes.append(u)
            for u in postes:
                p, q = u - larg / 2, u + larg / 2
                if u < 0.06: p, q = -e, larg * 1.1 - e
                if u > L - 0.06: p, q = L + e - larg * 1.1, L + e
                junta = ('e' if u < 0.06 else 'd' if u > L - 0.06 else '') if len(lados) == 4 else ''
                tapa = sorted((lo, hi) for p0, p1, lo, hi, k in meus if p0 < q - 0.03 and p1 > p + 0.03)
                v = larg * 1.15
                for lo, hi in tapa + [(h - larg * 0.95, 9)]:
                    if lo > v + 0.08: reta(b, p, v, q, lo, z, sai, cor, junta=junta)
                    v = max(v, hi)
            n = 0
            for u0, u1 in zip(postes, postes[1:]):
                a, c = u0 + larg / 2 if u0 > 0.06 else larg * 1.1 - e, u1 - larg / 2 if u1 < L - 0.06 else L + e - larg * 1.1
                m = (a + c) / 2
                dono = next((f for f in meus if f[0] - 0.02 < m < f[1] + 0.02), None)
                ponta = -1 if u0 < 0.06 else 1 if u1 > L - 0.06 else 0
                if dono:
                    if dono[2] > 0.6: painel(b, a, c, larg * 1.15, min(regua, dono[2] - 0.1), z, sai * 0.7, cor, baixo[(n + 1) % len(baixo)])
                    if h - larg - dono[3] > 0.5: painel(b, a, c, dono[3] + 0.12, h - larg * 0.95, z, sai * 0.7, cor, '|')
                else:
                    painel(b, a, c, larg * 1.15, regua, z, sai * 0.7, cor, baixo[n % len(baixo)])
                    if ponta: painel(b, a, c, regua + larg * 0.8, h - larg * 0.95, z, sai * 0.7, cor, '/' if ponta < 0 else '\\')
                    else: painel(b, a, c, regua + larg * 0.8, h - larg * 0.95, z, sai * 0.7, cor, cima[n % len(cima)])
                n += 1


def frontao(b, x, y, z, yaw, L, h, t=0.3, cor='WoodDark', sai=0.05, larg=0.18, furo_=None, trancas=True, colar=0.42):
    lado = lambda v: L / 2 * (1 - v / h)
    with b.frame(x, y, z, yaw):
        m = t / 2
        reta(b, -L / 2 - m, 0, L / 2 + m, larg * 1.1, m, sai * 1.2, cor)
        niveis = [colar * h] + ([0.72 * h] if h > 4.2 else [])
        for v in niveis:
            a = lado(v + larg * 0.5) - 0.04
            if furo_ and furo_[2] < v + larg and furo_[3] > v:
                for u0, u1 in ((-a, furo_[0] - furo_[1] / 2 - larg * 0.4), (furo_[0] + furo_[1] / 2 + larg * 0.4, a)): reta(b, u0, v, u1, v + larg * 0.85, m, sai, cor)
            else: reta(b, -a, v, a, v + larg * 0.85, m, sai, cor)
        base, v1 = larg * 1.1, niveis[0]
        a = lado(v1)
        if furo_:
            fw = furo_[1] / 2 + larg * 0.5
            for s in (-1, 1):
                reta(b, furo_[0] + s * fw - larg / 2, base, furo_[0] + s * fw + larg / 2, min(furo_[3] + 0.1, h - 0.3), m, sai, cor)
                if trancas and a - fw > 0.6: ripa(b, (s * (a - 0.05), v1), (s * (fw + 0.1), base + 0.05), larg * 0.8, m, sai * 0.7, cor)
            if furo_[2] - base > 0.35: painel(b, furo_[0] - fw + larg / 2, furo_[0] + fw - larg / 2, base, furo_[2] - 0.1, m, sai * 0.7, cor, 'x')
        else:
            reta(b, -larg / 2, base, larg / 2, h - larg, m, sai, cor)
            for s in (-1, 1):
                if trancas: ripa(b, (s * (a - 0.05), v1), (s * larg, base + 0.05), larg * 0.8, m, sai * 0.7, cor)
        if h > 4.2:
            for s in (-1, 1): ripa(b, (s * lado(0.72 * h) * 0.9, 0.72 * h), (s * 0.12, v1 + larg), larg * 0.7, m, sai * 0.7, cor)
        hip, r = math.hypot(h, L / 2), larg * 0.68
        for s in (-1, 1): ripa(b, (s * (L / 2 - h / hip * r + 0.02), 0.04), (0, h - r * hip / (L / 2)), larg * 1.05, m, sai * 0.95, cor)


def testeira(b, x0, x1, z0, z1, y, h, eixo='x', beiral=0.45, cor='WoodDark', abas=(True, True), alto=0.26, recorte=True, ponta='AgedGold'):
    if eixo == 'z':
        with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, 90): testeira(b, -(z1 - z0) / 2, (z1 - z0) / 2, -(x1 - x0) / 2, (x1 - x0) / 2, y, h, 'x', beiral, cor, abas, alto, recorte, ponta)
        return
    cz, meia = (z0 + z1) / 2, (z1 - z0) / 2
    baixo, topo = y - h / meia * beiral, y + h
    for x, yaw, on in ((x0 - beiral, -90, abas[0]), (x1 + beiral, 90, abas[1])):
        if not on: continue
        with b.frame(x, 0, cz, yaw):
            for s in (-1, 1):
                p, q = Vector((s * (meia + beiral + 0.06), baixo - 0.06)), Vector((0, topo + 0.03))
                d = (q - p).normalized()
                n = Vector((d.y, -d.x)) if s < 0 else Vector((-d.y, d.x))
                n = -n if n.y > 0 else n
                f = [p, q, q + Vector((0, -alto * 1.35)), p + n * alto]
                if s > 0: f = [f[1], f[0], f[3], f[2]]
                b.k.pol([(v.x, v.y, 0.03) for v in f][::-1], cor)
                b.d.pol([(v.x, v.y, -0.04) for v in f], tom(cor))
                a, c = (f[3], f[2])
                b.d.quad((c.x, c.y, 0.03), (a.x, a.y, 0.03), (a.x, a.y, -0.04), (c.x, c.y, -0.04), tom(cor)) if s < 0 else b.d.quad((c.x, c.y, 0.03), (a.x, a.y, 0.03), (a.x, a.y, -0.04), (c.x, c.y, -0.04), tom(cor))
                if recorte:
                    L = (q - p).length
                    m = max(3, round(L / 0.42))
                    for i in range(m):
                        r = p + d * L * (i + 0.5) / m + n * (alto - 0.04)
                        b.d.pol([(r.x - d.x * 0.14, r.y - d.y * 0.14, 0.02), (r.x + n.x * 0.12, r.y + n.y * 0.12, 0.02), (r.x + d.x * 0.14, r.y + d.y * 0.14, 0.02)][::1 if s < 0 else -1], cor)
            b.d.tijolo(-0.07, topo - alto * 1.9, -0.03, 0.07, topo + 0.32, 0.06, cor)
            if ponta: b.d.blob((0, topo + 0.4, 0.015), (0.09, 0.13, 0.09), ponta, 0, smooth=True)


def cachorros(b, cx, s, y, sai, passo=0.78, cor='WoodDark', alto=0.18, larg=0.16):
    L = comprimento(cx, s)
    n = max(2, round(L / passo))
    with na_parede(b, cx, s, y):
        for i in range(n):
            u = L * (i + 0.5) / n
            b.d.tijolo(u - larg / 2, -alto, -0.05, u + larg / 2, 0.0, sai + 0.1, cor, sem='tcf')
            b.d.quad((u - larg / 2, -alto, sai + 0.1), (u + larg / 2, -alto, sai + 0.1), (u + larg / 2, 0, sai + 0.1), (u - larg / 2, 0, sai + 0.1), tom(cor))


def maos(b, cx, s, y, sai, us, desce=0.75, cor='WoodDark', t=0.0, larg=0.15):
    with na_parede(b, cx, s, y):
        for u in us:
            p = [(t, -desce), (t, -0.02), (t + sai, -0.02), (t + sai * 0.85, -desce * 0.18), (t + sai * 0.42, -desce * 0.5), (t + 0.12, -desce * 0.86)]
            for x, vira in ((u - larg / 2, True), (u + larg / 2, False)): b.d.pol([(x, v, z) for z, v in (p if vira else p[::-1])][::-1], cor)
            for (z0, v0), (z1, v1) in zip(p[2:], p[3:] + p[:1]): b.d.quad((u - larg / 2, v1, z1), (u + larg / 2, v1, z1), (u + larg / 2, v0, z0), (u - larg / 2, v0, z0), tom(cor))


def floreira(b, u, v, z, w, seed=1, cor='WoodDark', brilho=None):
    rng = random.Random(seed * 7 + round(u * 13))
    k = b.d
    k.tijolo(u - w / 2, v - 0.2, z, u + w / 2, v, z + 0.24, cor, sem='t')
    k.quad((u - w / 2 + 0.03, v - 0.02, z + 0.02), (u - w / 2 + 0.03, v - 0.02, z + 0.21), (u + w / 2 - 0.03, v - 0.02, z + 0.21), (u + w / 2 - 0.03, v - 0.02, z + 0.02), 'Soil')
    n = max(3, round(w / 0.17))
    tipo = brilho or rng.choice(flores)
    for i in range(n):
        x = u - w / 2 + w * (i + 0.5) / n + rng.uniform(-0.03, 0.03)
        alto, abre = rng.uniform(0.12, 0.26), rng.uniform(-0.09, 0.12)
        c = rng.choice(plantas)
        for s in (-1, 1): k.pol([(x - 0.05, v - 0.03, z + 0.12), (x + 0.05, v - 0.03, z + 0.12), (x + 0.02 + s * 0.05, v + alto, z + 0.12 + abre)][::s], c)
        if rng.random() < 0.62: b.g.blob((x + rng.uniform(-0.04, 0.04), v + alto + 0.02, z + 0.12 + abre), rng.uniform(0.035, 0.055), tipo, 0)
        if rng.random() < 0.4: k.pol([(x - 0.05, v - 0.02, z + 0.2), (x + 0.06, v - 0.02, z + 0.2), (x + rng.uniform(-0.05, 0.05), v - rng.uniform(0.18, 0.36), z + 0.28)][::-1], c)


def veneziana(b, u, lo, hi, z, w, lado, cor='CastleRoof', abre=9):
    with b.frame(u, 0, z, -lado * abre):
        x0, x1 = (0, w) if lado > 0 else (-w, 0)
        b.d.tijolo(x0, lo, 0.0, x1, hi, 0.045, cor, sem='')
        for v in (lo + (hi - lo) * 0.18, lo + (hi - lo) * 0.78): b.d.tijolo(x0 + 0.04, v, 0.045, x1 - 0.04, v + 0.08, 0.065, tom(cor), sem='t')
        m = (x0 + x1) / 2
        b.d.quad((m - 0.012, lo + 0.03, 0.053), (m + 0.012, lo + 0.03, 0.053), (m + 0.012, hi - 0.03, 0.053), (m - 0.012, hi - 0.03, 0.053), tom(cor))


def janela_casa(b, u, w, lo, hi, t, cor='WoodDark', aceso=True, vidro=None, venez=None, flor=None, grade=True, seed=1, toldo=None, dentro=True, solido=True, sai=0.05):
    rng = random.Random(seed * 31 + round(u * 17 + lo * 5))
    m, g = t / 2, 0.09
    fora = vidro or (rng.choice(quentes) if aceso else None)
    with b.frame(u, 0, 0):
        reta(b, -w / 2 - g, lo - g, w / 2 + g, lo, m, sai, cor, 'd')
        reta(b, -w / 2 - g - 0.03, hi, w / 2 + g + 0.03, hi + g * 1.2, m, sai * 1.3, cor, 'd')
        for s in (-1, 1): reta(b, *sorted((s * w / 2, s * (w / 2 + g)))[:1], lo, sorted((s * w / 2, s * (w / 2 + g)))[1], hi, m, sai, cor, 'd')
        b.d.tijolo(-w / 2 - g - 0.05, lo - 0.07, m, w / 2 + g + 0.05, lo - 0.01, m + 0.14, cor, sem='t')
        pts = [(-w / 2, lo), (w / 2, lo), (w / 2, hi), (-w / 2, hi)]
        if dentro: b.v.pol([(x, y, 0.015) for x, y in pts], 'Glass')
        elif fora:
            b.g.pol([(x, y, 0.03) for x, y in pts], fora)
            b.g.pol([(x, y, 0.0) for x, y in pts[::-1]], 'DeepBlue')
        else:
            b.k.pol([(x, y, 0.03) for x, y in pts], 'DeepBlack')
            b.k.pol([(x, y, 0.0) for x, y in pts[::-1]], 'CastleRoofDark')
        if grade:
            nx, ny = max(2, round(w / 0.42)), max(2, round((hi - lo) / 0.42))
            for i in range(1, nx): b.d.tijolo(-w / 2 + w * i / nx - 0.02, lo, -0.03, -w / 2 + w * i / nx + 0.02, hi, 0.06, cor, sem='bc')
            for j in range(1, ny): b.d.tijolo(-w / 2, lo + (hi - lo) * j / ny - 0.018, -0.026, w / 2, lo + (hi - lo) * j / ny + 0.018, 0.056, cor, sem='ed')
        if dentro:
            with interno(b), b.frame(0, 0, 0, 180):
                reta(b, -w / 2 - 0.08, lo - 0.08, w / 2 + 0.08, lo, m, 0.03, cor, 'd')
                reta(b, -w / 2 - 0.08, hi, w / 2 + 0.08, hi + 0.08, m, 0.03, cor, 'd')
                for s in (-1, 1): reta(b, min(s * w / 2, s * (w / 2 + 0.08)), lo, max(s * w / 2, s * (w / 2 + 0.08)), hi, m, 0.03, cor, 'd')
        if venez:
            for s in (-1, 1): veneziana(b, s * (w / 2 + g + 0.01), lo - 0.03, hi + 0.03, m + 0.01, w / 2 + 0.02, s, venez, rng.uniform(4, 22))
        if flor: floreira(b, 0, lo - 0.02, m + 0.02, w + 0.16, seed, cor, flor if isinstance(flor, str) else None)
        if toldo: toldo_pano(b, 0, hi + 0.12, m, w + 0.5, 0.75, toldo)
        if solido: b.solido(-w / 2, lo, -0.06, w / 2, hi, 0.06)


def balcao_casa(b, u, w, lo, hi, t, cor='WoodDark', toldo=None, coisas='pao', seed=1, sai=0.42):
    rng = random.Random(seed * 23)
    m = t / 2
    with b.frame(u, 0, 0):
        for volta in (0, 180):
            with b.frame(0, 0, 0, volta):
                for s in (-1, 1): reta(b, min(s * w / 2, s * (w / 2 + 0.14)), lo, max(s * w / 2, s * (w / 2 + 0.14)), hi, m, 0.07, cor, 'd')
                reta(b, -w / 2 - 0.22, hi, w / 2 + 0.22, hi + 0.18, m, 0.09, cor, 'd')
        b.k.tijolo(-w / 2 - 0.12, lo - 0.09, -m - 0.12, w / 2 + 0.12, lo + 0.012, m + sai, 'PlankLight', sem='')
        b.solido(-w / 2 - 0.12, lo - 0.09, -m - 0.12, w / 2 + 0.12, lo, m + sai)
        for s in (-1, 1): b.d.tube((s * (w / 2 - 0.15), lo - 0.09, m + sai - 0.08), (s * (w / 2 - 0.15), lo - 0.6, m), 0.05, None, 4, cor, (False, False), twist=math.pi / 4)
        n = max(2, round(w / 0.62))
        for i in range(n):
            x = -w / 2 + w * (i + 0.5) / n
            if coisas in ('pao', 'cogumelo', 'peixe', 'pedra', 'la'): cesto(b, x, lo, m + 0.12, coisas, 0.8, seed * 3 + i, 'd')
            elif coisas == 'vela':
                for q in range(3): vela_solta(b, x + rng.uniform(-0.2, 0.2), lo, m + rng.uniform(-0.1, 0.3), rng.uniform(0.12, 0.34), rng.uniform(0.035, 0.06), 'd', 'g')
            else: jarro(b, x, lo, m + 0.1, rng.choice(('RoofTileDark', 'CastleRoof', 'Clay', 'HollowSteelDark')), rng.uniform(0.7, 1.05), camada='d')
        if toldo: toldo_pano(b, 0, hi + 0.3, m, w + 0.6, 1.05, toldo)


def vela_solta(b, x, y, z, h=0.2, r=0.04, camada='m', brilho='mg', acesa=True, cor='MushroomCream'):
    getattr(b, camada).tube((x, y, z), (x, y + h - 0.014, z), r, r * 0.9, 8, cor, (False, False))
    getattr(b, camada).tube((x, y + h - 0.014, z), (x, y + h, z), r * 0.9, r * 0.55, 8, cor, (False, True))
    if acesa: chama_vela(b, x, y + h, z, max(0.8, r / 0.035), brilho, camada)


def toldo_pano(b, u, v, z, w, sai=1.0, cores=('CastleBanner', 'ClothWhite'), cai=0.42, varas=True):
    n = max(3, round(w / 0.34)) | 1
    for i in range(n):
        a, c = u - w / 2 + w * i / n, u - w / 2 + w * (i + 1) / n
        cor = cores[i % len(cores)]
        p = [(a, v, z + 0.01), (c, v, z + 0.01), (c, v - cai, z + sai), (a, v - cai, z + sai)]
        b.d.quad(p[3], p[2], p[1], p[0], cor)
        b.d.quad(p[0], p[1], p[2], p[3], tom(cor))
        q = [(a, v - cai, z + sai), ((a + c) / 2, v - cai - 0.2, z + sai + 0.01), (c, v - cai, z + sai)]
        b.d.pol(q, cor)
        b.d.pol(q[::-1], tom(cor))
    if varas:
        for s in (-1, 1): b.d.tube((u + s * (w / 2 - 0.04), v - cai - 0.02, z + sai - 0.03), (u + s * (w / 2 - 0.04), v - cai - 0.35, z), 0.018, None, 4, 'MetalDark', (False, False))


def porta_casa(b, u, w, lo, hi, t, cor='WoodDark', pedra_=False, folha_=True, telhadinho=None, degrau=0.0, luz_=0, seed=1, arco=False, placa=None, alcance=7.5):
    m = t / 2
    rng = random.Random(seed * 19 + round(u * 11))
    with b.frame(u, 0, 0):
        if pedra_:
            f = dict(w=w, lo=lo, hi=hi, tipo='porta')
            ombreiras(b.d, f, m, 0.24, 0.07, 'CastleStoneLight', rng)
            pedra(b.d, [(-w / 2 - 0.36, hi + 0.01), (w / 2 + 0.36, hi + 0.01), (w / 2 + 0.3, hi + 0.36), (-w / 2 - 0.3, hi + 0.36)], m, 0.09, 0.04, 'CastleStoneLight')
        else:
            for s in (-1, 1): reta(b, min(s * w / 2, s * (w / 2 + 0.18)), lo, max(s * w / 2, s * (w / 2 + 0.18)), hi, m, 0.08, cor, 'd')
            reta(b, -w / 2 - 0.28, hi, w / 2 + 0.28, hi + 0.24, m, 0.11, cor, 'd')
        with interno(b), b.frame(0, 0, 0, 180):
            for s in (-1, 1): reta(b, min(s * w / 2, s * (w / 2 + 0.14)), lo, max(s * w / 2, s * (w / 2 + 0.14)), hi, m, 0.04, cor, 'd')
            reta(b, -w / 2 - 0.14, hi, w / 2 + 0.14, hi + 0.14, m, 0.04, cor, 'd')
        if folha_:
            fz = -m - 0.11 if t >= 0.3 else 0.0
            b.marca('folha', 'madeira', 0, lo + 0.012, fz, 0, w - 0.06, hi - lo - 0.05)
            batentes(b.d, w, lo, hi, fz, 1, cor)
        if degrau > 0.02:
            b.k.tijolo(-w / 2 - 0.35, lo - degrau, m - 0.02, w / 2 + 0.35, lo, m + 0.55, 'CastleStoneLight', sem='bt')
            b.solido(-w / 2 - 0.35, lo - degrau, m - 0.02, w / 2 + 0.35, lo, m + 0.55)
            if degrau > 0.24:
                b.k.tijolo(-w / 2 - 0.6, lo - degrau, m - 0.02, w / 2 + 0.6, lo - degrau / 2, m + 0.95, 'CastleStone', sem='bt')
                b.solido(-w / 2 - 0.6, lo - degrau, m - 0.02, w / 2 + 0.6, lo - degrau / 2, m + 0.95)
        if telhadinho:
            y, sai, meia = hi + 0.42, 1.05, w / 2 + 0.5
            agua(b, (-meia, y, m + sai), (0, y + 0.62, m + sai), (0, y + 0.62, m - 0.05), (-meia, y, m - 0.05), telhadinho, 0.08, 'forro', False, seed)
            agua(b, (0, y + 0.62, m + sai), (meia, y, m + sai), (meia, y, m - 0.05), (0, y + 0.62, m - 0.05), telhadinho, 0.08, 'forro', False, seed + 1)
            b.d.pol([(-meia + 0.1, y - 0.03, m + sai - 0.12), (meia - 0.1, y - 0.03, m + sai - 0.12), (0, y + 0.5, m + sai - 0.12)], cor)
            for s in (-1, 1):
                b.d.tube((s * (meia - 0.16), y, m + sai - 0.15), (s * (meia - 0.16), y - 0.75, m), 0.055, None, 4, cor, (False, False), twist=math.pi / 4)
                b.d.tijolo(s * (meia - 0.16) - 0.05, y - 0.06, m, s * (meia - 0.16) + 0.05, y + 0.04, m + sai, cor, sem='t')
        if luz_: lanterna(b, luz_ * (w / 2 + 0.55), hi - 0.45, m, 0, 'parede', alcance=alcance, forca=1.7)


def veste(b, cx, y0, t, furos, cor='WoodDark', seed=1, **padrao):
    for i, f in enumerate(furos):
        op = {k: v for k, v in f.items() if k not in ('s', 'p', 'w', 'lo', 'hi', 'tipo')}
        with na_parede(b, cx, f['s'], y0):
            u = u_de(cx, f['s'], f['p'])
            if f['tipo'] == 'janela': janela_casa(b, u, f['w'], f['lo'], f['hi'], t, **{**padrao, 'cor': cor, 'seed': seed * 5 + i, **op})
            elif f['tipo'] == 'balcao': balcao_casa(b, u, f['w'], f['lo'], f['hi'], t, **{'cor': cor, 'seed': seed * 5 + i, **op})
            elif f['tipo'] == 'porta': porta_casa(b, u, f['w'], f['lo'], f['hi'], t, **{'cor': cor, 'seed': seed * 5 + i, **op})


def como_furos(cx, y0, furos): return [furo(*ponto_parede(cx, f['s'], f['p']), f['w'], y0 + f['lo'], y0 + f['hi'], 'vao') for f in furos]


def volume_pedra(b, cx, y0, h, t, furos, fora='castelo', dentro='interno_creme', cunhal=0.62, musgo=0.55, cor='WoodDark', seed=1, topo=None, pula=(), **janela):
    paredes(b, ret(*cx), y0, h, t, como_furos(cx, y0, furos), fora=fora, dentro=dentro, cunhal=cunhal, musgo=musgo, seed=seed, tampa=topo is not None, pula=pula)
    veste(b, cx, y0, t, furos, cor, seed, **janela)


def volume_enxaimel(b, cx, y0, h, t, furos, fora='reboco_creme', dentro='interno', cor='WoodDark', seed=1, baixo='xox', cima='/|\\', lados='fdte', passo=1.45, meio=None, larg=0.2, **janela):
    paredes(b, ret(*cx), y0, h, t, como_furos(cx, y0, furos), fora=fora, dentro=dentro, seed=seed, tampa=False)
    trama(b, cx, y0, h, t, furos, cor, lados, baixo=baixo, cima=cima, passo=passo, seed=seed, meio=meio, larg=larg)
    veste(b, cx, y0, t, furos, cor, seed, **janela)


def cobertura(b, cx, y, h, eixo='x', e='ardosia', beiral=0.5, t=0.28, reboco='reboco_creme', cor='WoodDark', seed=1, janela_oitao=None, abas=(True, True), caibros=0.0, dentro='interno', frontal=True, ponta='AgedGold', trancas=True, tw=None):
    x0, x1, z0, z1 = cx
    meia = (z1 - z0) / 2 if eixo == 'x' else (x1 - x0) / 2
    folga = ((tw or t) / 2 + 0.1) * h / meia
    fo = []
    if janela_oitao:
        w, lo, hi = janela_oitao
        fo = [(-1, 0.0, w, lo, hi, 'vao'), (1, 0.0, w, lo, hi, 'vao')]
    parede_ate, y = y, y + folga
    telhado(b, x0, x1, z0, z1, y, h, eixo, telhas.get(e, e), beiral, reboco, t, fo, (), seed, False, abas, dentro, 0.0)
    cumeeira(b, x0, x1, z0, z1, y + h, eixo, beiral, abas, estilo(telhas.get(e, e))['base'])
    if caibros:
        with interno(b): tesouras(b, x0, x1, z0, z1, y, h, eixo, caibros)
    testeira(b, x0, x1, z0, z1, y, h, eixo, beiral, cor, abas, ponta=ponta)
    frechal(b, x0, x1, z0, z1, parede_ate, y, h, eixo, tw or t, cor)
    cxm, czm = (x0 + x1) / 2, (z0 + z1) / 2
    if eixo == 'x': pontas = ((x0, czm, -90, z1 - z0, abas[0]), (x1, czm, 90, z1 - z0, abas[1]))
    else: pontas = ((cxm, z1, 0, x1 - x0, abas[0]), (cxm, z0, 180, x1 - x0, abas[1]))
    for x, z, yaw, L, on in pontas:
        if not on: continue
        with b.frame(x, 0, z, yaw):
            b.k.tijolo(-L / 2 - t / 2 - 0.05, parede_ate - 0.02, -t / 2 - 0.015, L / 2 + t / 2 + 0.05, y + 0.02, t / 2 + 0.05, cor, sem='c')
            b.solido(-L / 2, parede_ate, -t / 2, L / 2, y, t / 2)
        if frontal: frontao(b, x, y, z, yaw, L, h, t, cor, furo_=(0.0, w, lo, hi) if janela_oitao else None, trancas=trancas)
        if janela_oitao:
            with b.frame(x, y, z, yaw): janela_casa(b, 0, w, lo, hi, t, cor, seed=seed)


def frechal(b, x0, x1, z0, z1, baixo, y, h, eixo, t, cor='WoodDark'):
    if eixo == 'z':
        with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, 90): frechal(b, -(z1 - z0) / 2, (z1 - z0) / 2, -(x1 - x0) / 2, (x1 - x0) / 2, baixo, y, h, 'x', t, cor)
        return
    cz, meia = (z0 + z1) / 2, (z1 - z0) / 2
    alto = lambda d: y + h * (1 - d / meia) - 0.09 * math.hypot(h, meia) / meia
    dentro, fora = meia - t / 2 - 0.03, meia + t / 2 + 0.02
    baixo -= 0.03
    for s in (-1, 1):
        p = [(baixo, dentro), (baixo, fora), (max(baixo + 0.01, alto(fora)), fora), (alto(dentro), dentro)]
        for (ya, da), (yc, dc) in zip(p, p[1:] + p[:1]):
            q = [(x0, ya, cz + s * da), (x1, ya, cz + s * da), (x1, yc, cz + s * dc), (x0, yc, cz + s * dc)]
            b.k.quad(*(q if s > 0 else q[::-1]), cor)
        b.casco([(x, v, cz + s * d) for x in (x0, x1) for v, d in p])


telhas = {'telha': estilo('telha', fiada=0.62, pedra=(0.7, 1.5), tinta=0.5, relevo=0.3), 'telha_barro': estilo('telha_barro', fiada=0.62, pedra=(0.7, 1.5), tinta=0.4, relevo=0.3), 'ardosia': estilo('ardosia', fiada=0.62, pedra=(0.7, 1.5), tinta=0.5, relevo=0.32), 'telha_madeira': estilo('telha_madeira', fiada=0.6, pedra=(0.6, 1.3), tinta=0.55, relevo=0.32), 'ardosia_escura': estilo('ardosia_escura', fiada=0.62, pedra=(0.7, 1.5), tinta=0.5, relevo=0.3), 'palha': estilo('palha', base='DryBush', tons=('DryBush', 'HayDark', 'KhakiDark', 'DryBush'), raros=('DiverCanvasDark', 'MossRock'), topo='DiverCanvasDark', fiada=0.85, pedra=(1.4, 3.0), tinta=0.4, relevo=0.42, alto=0.08)}


def cumeeira(b, x0, x1, z0, z1, y, eixo, beiral, abas, cor):
    a = (x0 if eixo == 'x' else z0) - (beiral if abas[0 if eixo == 'x' else 1] else 0) - 0.07
    c = (x1 if eixo == 'x' else z1) + (beiral if abas[1 if eixo == 'x' else 0] else 0) + 0.07
    m = (z0 + z1) / 2 if eixo == 'x' else (x0 + x1) / 2
    n = max(2, round((c - a) / 0.75))
    for i in range(n):
        p, q = a + (c - a) * i / n, a + (c - a) * (i + 1) / n
        f = lambda t: (t, y + 0.05, m) if eixo == 'x' else (m, y + 0.05, t)
        b.k.tube(f(p), f(q + 0.02), 0.205 if i % 2 else 0.185, None, 6, cor if i % 2 else tom(cor) if cor in sombras else 'TimberRedDark' if 'Tile' in cor else 'DiverCanvasDark' if cor == 'DryBush' else cor, (True, True))


def tesouras(b, x0, x1, z0, z1, y, h, eixo, passo, cor='WoodDark'):
    if eixo == 'z':
        with b.frame((x0 + x1) / 2, 0, (z0 + z1) / 2, 90): tesouras(b, -(z1 - z0) / 2, (z1 - z0) / 2, -(x1 - x0) / 2, (x1 - x0) / 2, y, h, 'x', passo, cor)
        return
    cz, meia = (z0 + z1) / 2, (z1 - z0) / 2
    n = max(1, round((x1 - x0) / passo))
    dentro = 0.34 * math.hypot(h, meia) / meia
    for i in range(1, n):
        x = x0 + (x1 - x0) * i / n
        for s in (-1, 1): b.d.tube((x, y + 0.12, cz + s * (meia - 0.12 - dentro * meia / h * 0.5)), (x, y + h - dentro, cz + s * 0.02), 0.11, None, 4, cor, (False, False), False, twist=math.pi / 4)
        v = 0.52
        b.d.tijolo(x - 0.09, y + h * v, cz - meia * (1 - v) + 0.2, x + 0.09, y + h * v + 0.2, cz + meia * (1 - v) - 0.2, cor)
        b.d.tijolo(x - 0.07, y + h * v + 0.2, cz - 0.07, x + 0.07, y + h - dentro - 0.02, cz + 0.07, cor, sem='bc')


def assoalho(b, cx, y, furos=(), t=0.26, cor='PlankDark', vigas='x', passo=0.95, seed=1, folga=0.0):
    x0, x1, z0, z1 = cx
    with interno(b): laje(b, x0 + folga, x1 - folga, z0 + folga, z1 - folga, y, t, cor, furos, 'WoodDark', 'WoodDark', piso='tabua', seed=seed)
    if vigas:
        for a, c, d, e in viga_livre(x0 + 0.2, x1 - 0.2, z0 + 0.2, z1 - 0.2, furos, vigas): vigamento(b, a, c, d, e, y - t, vigas, passo, 0.168, 0.15, 'RoofShingleDark', 'm')


def viga_livre(x0, x1, z0, z1, furos, eixo):
    if not furos: return [(x0, x1, z0, z1)]
    fx0, fx1, fz0, fz1 = furos[0]
    saida = [(x0, fx0, z0, z1), (fx1, x1, z0, z1)] if eixo == 'z' else [(x0, x1, z0, fz0), (x0, x1, fz1, z1)]
    return [q for q in saida if q[1] - q[0] > 0.6 and q[3] - q[2] > 0.6]


def guarda_madeira(b, pts, y, h=0.95, cor='WoodDark', claro='WoodLight', passo=0.42, solido=True, camada='d'):
    k = getattr(b, camada)
    for (ax, az), (cx, cz) in zip(pts, pts[1:]):
        L = math.hypot(cx - ax, cz - az)
        if L < 0.1: continue
        with b.frame(ax, y, az, vento((ax, az), (cx, cz))):
            k.tijolo(-0.04, h - 0.09, -0.055, L + 0.04, h, 0.055, claro)
            k.tijolo(0, 0.08, -0.035, L, 0.15, 0.035, cor, sem='ed')
            n = max(1, round(L / passo))
            for i in range(n): k.tijolo(L * (i + 0.5) / n - 0.03, 0.15, -0.025, L * (i + 0.5) / n + 0.03, h - 0.09, 0.025, cor, sem='bc')
            for u in (0, L): k.tijolo(u - 0.06, 0, -0.06, u + 0.06, h + 0.1, 0.06, cor, sem='b')
            if solido: b.solido(-0.05, 0, -0.06, L + 0.05, h, 0.06)


def escada_casa(b, x, z, yaw, y0, y1, w=1.2, guarda=('madeira', None), piso=0.27):
    with interno(b): return escada(b, x, z, yaw, y0, y1, w, 'WoodLight', 'WoodDark', guarda, piso, False, 0.2)


def guarda_dentro(b, pts, y, **op):
    with interno(b): guarda_madeira(b, pts, y, **op)


def lanterna_dentro(b, x, y, z, **op):
    p = b.mat @ Vector((x, y + 0.4, z))
    teto = raio(p, Vector((0, 1, 0)))
    if teto: op['haste'] = max(0.05, teto + 0.012)
    cor, alcance, forca = op.pop('cor', 'TorchGlow'), op.pop('alcance', 8.0), op.pop('forca', 1.8)
    with interno(b):
        lanterna(b, x, y, z, 0, 'teto', cor, alcance, forca, acesa=False, **op)
        b.g.tube((x, y + 0.02, z), (x, y + 0.29, z), 0.1, 0.085, 6, cor)
        luz(b, x, y - 0.08, z, cor, alcance, forca, 0.08, 1.4)


def encosta(b, x, y, z, yaw, w, alto, longe=0.3):
    m = b.mat @ at(x, y, z, yaw)
    d = (m.to_3x3() @ Vector((0, 0, -1))).normalized()
    ds = [raio(m @ Vector((w * u, v, 0.1)), d, 0.1 + longe) for u in (-0.42, -0.2, 0.0, 0.2, 0.42) for v in (0.05, alto)]
    ds = [q for q in ds if q]
    if not ds: return x, z
    a, s = math.radians(yaw), min(ds) - 0.1 - 0.004
    return x - math.sin(a) * s, z - math.cos(a) * s


def prateleira(b, x, y, z, yaw=0, w=1.8, niveis=2, *resto, **op):
    x, z = encosta(b, x, y, z, yaw, w, (niveis - 1) * 0.42 + 0.03)
    MOV.prateleira(b, x, y, z, yaw, w, niveis, *resto, **op)


def cozinha_forno(b, x, y, z, yaw=0, w=2.4, **op):
    x, z = encosta(b, x, y, z, yaw, w, 0.8)
    MOV.cozinha_forno(b, x, y, z, yaw, w, **op)


def amarra(b, p, fora):
    p = b.mat @ Vector(p)
    fora = (b.mat.to_3x3() @ Vector(fora)).normalized()
    alto, lado = raio(p, Vector((0, 1, 0)), 3.0), raio(p, fora, 1.2)
    if not alto and not lado: return
    q = p + (fora * (lado + 0.01) if lado and (not alto or lado < alto) else Vector((0, alto + 0.01, 0)))
    if (q - p).length > 0.03: b.m.path([b.mat.inverted() @ p, b.mat.inverted() @ q], 0.012, 3, 'Rope', smooth=False)


def amarrado(f):
    def novo(b, a, c, y, *resto, **op):
        p, q = Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
        for u, v in ((p, q), (q, p)): amarra(b, u, u - v)
        f(b, a, c, y, *resto, **op)
    return novo


def trapeira(b, x, y, z, yaw, k, w=1.25, h=1.35, cume=0.75, e='ardosia', fora='reboco_creme', cor='WoodDark', aceso=True, seed=1, beiral=0.28):
    e = telhas.get(e, e)
    with b.frame(x, y, z, yaw):
        m = w / 2
        muro(b, (-m, 0), (m, 0), 0, h, 0.12, [(m, w * 0.62, 0.32, h - 0.14, 'vao')], fora=fora, dentro='interno', seed=seed, fecha=(True, True), tampa=False)
        reta(b, -m - 0.05, 0, m + 0.05, 0.16, 0.06, 0.05, cor)
        reta(b, -m - 0.05, h - 0.12, m + 0.05, h + 0.03, 0.06, 0.05, cor)
        for s in (-1, 1): reta(b, min(s * m, s * (m - 0.14)), 0.16, max(s * m, s * (m - 0.14)), h - 0.12, 0.06, 0.045, cor)
        janela_casa(b, 0, w * 0.62, 0.32, h - 0.14, 0.12, cor, aceso, seed=seed, dentro=False)
        b.k.tri((-m, h, 0.05), (m, h, 0.05), (0, h + cume * 0.92, 0.05), estilo(fora)['base'])
        reta(b, -0.06, h, 0.06, h + cume * 0.8, 0.05, 0.04, cor)
        for s in (-1, 1):
            f = [(s * m, 0, 0.05), (s * m, h, 0.05), (s * m, h, -h * k)]
            b.k.tri(*(f if s < 0 else f[::-1]), estilo(fora)['base'])
            p = [(s * (m + 0.24), h - 0.24 * cume / m, beiral), (s * (m + 0.24), h - 0.24 * cume / m, -(h - 0.24 * cume / m) * k), (0, h + cume, -(h + cume) * k), (0, h + cume, beiral)]
            agua(b, *(p if s > 0 else [p[1], p[0], p[3], p[2]]), e, 0.08, 'forro', False, seed + s)
            b.d.quad(*[(px, py - 0.02, beiral - 0.01) for px, py in ((0, h + cume), (s * (m + 0.24), h - 0.24 * cume / m), (s * (m + 0.24), h - 0.24 * cume / m - 0.16), (0, h + cume - 0.22))][::-1 if s > 0 else 1], cor)


def galeria(b, cx, s, y, u0, u1, sai=1.2, cor='WoodDark', telha=None, h=2.5, pes=True, guarda=True, vao=None):
    with na_parede(b, cx, s, y):
        b.k.tijolo(u0, -0.26, 0.0, u1, 0.0, sai, 'PlankDark', sem='t')
        n = max(3, round((u1 - u0) / 0.32))
        for i in range(0, n, 2): b.d.quad((u0 + (u1 - u0) * i / n, 0.006, 0.02), (u0 + (u1 - u0) * i / n, 0.006, sai - 0.02), (u0 + (u1 - u0) * (i + 1) / n, 0.006, sai - 0.02), (u0 + (u1 - u0) * (i + 1) / n, 0.006, 0.02), 'WoodLight')
        b.solido(u0, -0.26, 0, u1, 0, sai)
        m = max(2, round((u1 - u0) / 1.6))
        for i in range(m + 1):
            u = u0 + 0.08 + (u1 - u0 - 0.16) * i / m
            b.d.tijolo(u - 0.07, -0.42, 0, u + 0.07, -0.26, sai - 0.04, cor, sem='t')
            if pes: b.d.tube((u, -0.38, sai - 0.12), (u, -1.2, 0.03), 0.07, None, 4, cor, (False, False), twist=math.pi / 4)
            if telha: b.d.tijolo(u - 0.07, 0, sai - 0.16, u + 0.07, h, sai - 0.02, cor, sem='bc')
        if guarda:
            trechos = [(u0, u1)] if not vao else [(u0, vao[0]), (vao[1], u1)]
            for a, c in trechos:
                if c - a > 0.15: guarda_madeira(b, [(a + 0.06, sai - 0.09), (c - 0.06, sai - 0.09)], 0, solido=True)
            guarda_madeira(b, [(u0 + 0.06, 0.05), (u0 + 0.06, sai - 0.09)], 0)
            guarda_madeira(b, [(u1 - 0.06, sai - 0.09), (u1 - 0.06, 0.05)], 0)
        if telha: agua(b, (u0 - 0.2, h, sai + 0.25), (u1 + 0.2, h, sai + 0.25), (u1 + 0.2, h + 0.55, 0), (u0 - 0.2, h + 0.55, 0), telha, 0.1, 'forro', False, 5)


def galeria_canto(b, x0, x1, z0, z1, y, desce, cor='WoodDark'):
    b.k.tijolo(x0, y - 0.26, z0, x1, y, z1, 'PlankDark', sem='')
    n = max(3, round((x1 - x0) / 0.32))
    for i in range(0, n, 2): b.d.quad((x0 + (x1 - x0) * i / n, y + 0.006, z0 + 0.02), (x0 + (x1 - x0) * i / n, y + 0.006, z1 - 0.02), (x0 + (x1 - x0) * (i + 1) / n, y + 0.006, z1 - 0.02), (x0 + (x1 - x0) * (i + 1) / n, y + 0.006, z0 + 0.02), 'WoodLight')
    b.solido(x0, y - 0.26, z0, x1, y, z1)
    m = max(2, round((x1 - x0) / 1.8))
    for i in range(m + 1):
        x = x0 + 0.1 + (x1 - x0 - 0.2) * i / m
        b.d.tijolo(x - 0.07, y - 0.42, z0, x + 0.07, y - 0.26, z1 - 0.04, cor, sem='t')
        if i in (0, m) or x > desce[0]:
            b.k.tijolo(x - 0.08, 0, z1 - 0.2, x + 0.08, y - 0.26, z1 - 0.04, cor, sem='bc')
            b.solido(x - 0.08, 0, z1 - 0.2, x + 0.08, y - 0.26, z1 - 0.04)
        else: b.d.tube((x, y - 0.4, z1 - 0.12), (x, y - 1.25, z0 + 0.03), 0.07, None, 4, cor, (False, False), twist=math.pi / 4)
    guarda_madeira(b, [(x0 + 0.06, z0 + 0.05), (x0 + 0.06, z1 - 0.09), (x1 - 0.06, z1 - 0.09), (x1 - 0.06, z0 + 0.05)], y)


def lanterninha(b, x, y, z, s=1.0, cor='TorchGlow', tipo=0):
    k = b.d
    if tipo % 3 == 0:
        k.tube((x, y - 0.04 * s, z), (x, y, z), 0.05 * s, 0.03 * s, 6, 'MetalDark')
        b.g.tube((x, y - 0.24 * s, z), (x, y - 0.04 * s, z), 0.075 * s, 0.085 * s, 6, cor)
        k.tube((x, y - 0.27 * s, z), (x, y - 0.24 * s, z), 0.05 * s, 0.075 * s, 6, 'MetalDark')
    elif tipo % 3 == 1: b.g.blob((x, y - 0.15 * s, z), (0.13 * s, 0.15 * s, 0.13 * s), cor, 0)
    else: b.g.rings([[(x + math.cos(math.tau * i / 6) * r * s, y - h * s, z + math.sin(math.tau * i / 6) * r * s) for i in range(6)] for r, h in ((0.05, 0.02), (0.14, 0.1), (0.1, 0.24), (0.04, 0.3))], cor)


def varal_luzes(b, p, q, folga=0.7, passo=1.5, cores=('TorchGlow', 'Flash', 'TorchGlow', 'Fire'), seed=1, s=1.0):
    rng = random.Random(seed)
    p, q = Vector(p), Vector(q)
    L = (q - p).length
    n = max(2, round(L / passo))
    pos = lambda t: p.lerp(q, t) - Vector((0, folga * 4 * t * (1 - t), 0))
    b.d.path([pos(i / n) for i in range(n + 1)], 0.014, 3, 'Rope', smooth=False)
    for i in range(1, n):
        c = pos(i / n)
        b.d.tube(c, c - Vector((0, 0.1, 0)), 0.008, None, 3, 'Rope', (False, False))
        lanterninha(b, c.x, c.y - 0.08, c.z, s * rng.uniform(0.9, 1.25), cores[i % len(cores)], rng.randrange(3))


def bandeirolas(b, p, q, folga=0.6, passo=0.42, cores=('CastleBanner', 'AgedGold', 'CastleRoof', 'ClothWhite'), seed=1):
    rng = random.Random(seed)
    p, q = Vector(p), Vector(q)
    L = (q - p).length
    n = max(3, round(L / passo))
    pos = lambda t: p.lerp(q, t) - Vector((0, folga * 4 * t * (1 - t), 0))
    m = max(8, min(24, n))
    b.d.path([pos(i / m) for i in range(m + 1)], 0.012, 4, 'Rope', smooth=False)
    for i in range(n):
        a, c = pos((i + 0.14) / n), pos((i + 0.86) / n)
        w = (c - a).length / 2
        cor = cores[i % len(cores)]
        pano_no_fio(b.d, a, c, [(-w, 0.012), (w, 0.012), (w * 0.94, -0.05), (0, -0.33), (-w * 0.94, -0.05)], 0.004, cor, None, rng.uniform(-0.05, 0.05))
        pano_no_fio(b.d, a, c, [(-w - 0.004, 0.018), (w + 0.004, 0.018), (w + 0.004, -0.034), (-w - 0.004, -0.034)], 0.016, tom(cor))


def varal_roupa(b, p, q, seed=1, folga=0.35):
    rng = random.Random(seed)
    p, q = Vector(p), Vector(q)
    L = (q - p).length
    pos = lambda t: p.lerp(q, t) - Vector((0, folga * 4 * t * (1 - t), 0))
    m = max(8, round(L / 0.6))
    b.d.path([pos(i / m) for i in range(m + 1)], 0.012, 4, 'Rope', smooth=False)
    u = 0.35
    while u < L - 0.7:
        tipo = rng.choice(('camisa', 'calca', 'lencol', 'toalha', 'vestido', 'meia'))
        w = {'camisa': 0.62, 'calca': 0.44, 'lencol': rng.uniform(0.8, 1.0), 'toalha': 0.42, 'vestido': 0.5, 'meia': 0.16}[tipo]
        if u + w > L - 0.2: break
        cor = rng.choice(('ClothWhite', 'Canvas', 'CastleBannerDark', 'ClothNavy', 'KhakiLight', 'PlasterSky', 'ClothBrown'))
        a, c = pos(u / L), pos((u + w) / L)
        l, y = w / 2, 0.012
        forma = {
            'camisa': [(-0.3 * w, y), (0.3 * w, y), (l, -0.12), (l * 0.86, -0.26), (0.3 * w, -0.17), (0.31 * w, -0.66), (-0.31 * w, -0.66), (-0.3 * w, -0.17), (-l * 0.86, -0.26), (-l, -0.12)],
            'calca': [(-l, y), (l, y), (l * 1.02, -0.8), (l * 0.3, -0.8), (0, -0.26), (-l * 0.3, -0.8), (-l * 1.02, -0.8)],
            'lencol': [(-l, y), (l, y), (l, -0.86), (0, -0.9), (-l, -0.85)],
            'toalha': [(-l, y), (l, y), (l, -0.6), (-l, -0.6)],
            'vestido': [(-0.28 * w, y), (0.28 * w, y), (0.34 * w, -0.14), (0.26 * w, -0.34), (l, -0.9), (-l, -0.9), (-0.26 * w, -0.34), (-0.34 * w, -0.14)],
            'meia': [(-l, y), (l * 0.5, y), (l * 0.5, -0.24), (l * 1.4, -0.32), (l * 1.2, -0.4), (-l * 0.7, -0.36)]}[tipo]
        ar = rng.uniform(-0.12, 0.12)
        pano_no_fio(b.d, a, c, forma, 0.006, cor, None, ar)
        if tipo == 'toalha': pano_no_fio(b.d, a, c, [(-l - 0.003, -0.52), (l + 0.003, -0.52), (l + 0.003, -0.603), (-l - 0.003, -0.603)], 0.0135, tom(cor) if tom(cor) != cor else 'KhakiLight', None, ar)
        d = (c - a).normalized()
        for s in ((-0.26, 0.26) if tipo != 'meia' else (0,)):
            e = (a + c) / 2 + d * w * s
            b.d.quina(e.x - 0.011, e.y - 0.045, e.z - 0.02, e.x + 0.011, e.y + 0.035, e.z + 0.02, 'WoodLight')
        u += w + rng.uniform(0.12, 0.35)


simbolos = {}


def simbolo(nome):
    def guarda(f):
        simbolos[nome] = f
        return f
    return guarda


def chapa(k, pts, z, cor, esp=0.02):
    k.chapa(pts, z - esp, z + esp, cor)


def roda_pts(cx, cy, r, n=10, giro=0.0, rx=1.0): return [(cx + math.cos(giro + math.tau * i / n) * r * rx, cy + math.sin(giro + math.tau * i / n) * r) for i in range(n)]


@simbolo('caneca')
def _(k, g, z):
    chapa(k, [(-0.2, -0.24), (0.12, -0.24), (0.14, 0.12), (-0.22, 0.12)], z, 'AgedGold')
    chapa(k, [(0.12, -0.16), (0.27, -0.12), (0.27, 0.04), (0.13, 0.06), (0.13, -0.01), (0.21, -0.02), (0.21, -0.08), (0.12, -0.1)], z, 'AgedGold')
    chapa(k, [(-0.24, 0.12), (0.16, 0.12), (0.14, 0.23), (0.04, 0.28), (-0.08, 0.25), (-0.18, 0.28), (-0.27, 0.2)], z, 'ClothWhite', 0.024)


@simbolo('bigorna')
def _(k, g, z): chapa(k, [(-0.16, -0.26), (0.18, -0.26), (0.18, -0.18), (0.07, -0.1), (0.07, 0.0), (0.24, 0.02), (0.24, 0.16), (-0.12, 0.16), (-0.34, 0.1), (-0.12, 0.0), (-0.05, 0.0), (-0.05, -0.1), (-0.16, -0.18)], z, 'HollowSteel')


@simbolo('pao')
def _(k, g, z):
    chapa(k, roda_pts(0, 0, 0.17, 12, rx=1.75), z, 'PlasterOchre')
    for x in (-0.15, 0.0, 0.15): chapa(k, [(x - 0.05, -0.1), (x - 0.01, -0.11), (x + 0.06, 0.11), (x + 0.02, 0.12)], z, 'ScorpionDark', 0.024)


@simbolo('vela')
def _(k, g, z):
    chapa(k, [(-0.09, -0.27), (0.09, -0.27), (0.09, 0.04), (-0.09, 0.06)], z, 'MushroomCream')
    for s in (1, -1): g.pol([(x, y, z + 0.022 * s) for x, y in [(0, 0.07), (0.075, 0.15), (0.05, 0.24), (0, 0.34), (-0.05, 0.24), (-0.075, 0.15)][::s]], 'TorchGlow')


@simbolo('frasco')
def _(k, g, z):
    chapa(k, [(-0.05, 0.3), (-0.05, 0.12), (-0.21, -0.12), (-0.18, -0.25), (0.18, -0.25), (0.21, -0.12), (0.05, 0.12), (0.05, 0.3)], z, 'GlacierIce')
    for s in (1, -1): g.pol([(x, y, z + 0.024 * s) for x, y in [(-0.17, -0.1), (-0.14, -0.21), (0.14, -0.21), (0.17, -0.1), (0.1, 0.0), (-0.1, 0.0)][::s]], 'LumeTeal')


@simbolo('peixe')
def _(k, g, z):
    chapa(k, [(-0.3, 0.0), (-0.16, -0.12), (0.06, -0.13), (0.2, -0.02), (0.34, -0.14), (0.32, 0.0), (0.34, 0.14), (0.2, 0.02), (0.06, 0.13), (-0.16, 0.12)], z, 'PlasterSky')
    chapa(k, roda_pts(-0.19, 0.03, 0.03, 6), z, 'EyeBlack', 0.024)


@simbolo('tesoura')
def _(k, g, z):
    for s in (-1, 1):
        chapa(k, [(s * 0.02, -0.04), (s * 0.17, 0.28), (s * 0.11, 0.3), (-s * 0.04, 0.0)][::s], z, 'HollowSteel')
        chapa(k, roda_pts(-s * 0.11, -0.17, 0.095, 8), z, 'AgedGold')
        chapa(k, roda_pts(-s * 0.11, -0.17, 0.05, 6), z, 'WoodDark', 0.024)


@simbolo('livro')
def _(k, g, z):
    for s in (-1, 1): chapa(k, [(0, -0.2), (s * 0.3, -0.14), (s * 0.3, 0.2), (0, 0.13)][::s], z, 'Paper')
    chapa(k, [(-0.02, -0.21), (0.02, -0.21), (0.02, 0.14), (-0.02, 0.14)], z, 'CastleBanner', 0.024)


@simbolo('cogumelo')
def _(k, g, z):
    chapa(k, [(-0.07, -0.26), (0.07, -0.26), (0.05, 0.02), (-0.05, 0.02)], z, 'FungusStem')
    chapa(k, [(-0.26, 0.0), (0.26, 0.0), (0.22, 0.14), (0.1, 0.25), (-0.1, 0.25), (-0.22, 0.14)], z, 'FungusCap')
    for x, y in ((-0.11, 0.09), (0.05, 0.16), (0.13, 0.06)):
        for s in (1, -1): g.pol([(p, q, z + 0.024 * s) for p, q in roda_pts(x, y, 0.035, 6)[::s]], 'FungusGlow')


@simbolo('chave')
def _(k, g, z):
    chapa(k, roda_pts(0, 0.17, 0.13, 10), z, 'AgedGold')
    chapa(k, roda_pts(0, 0.17, 0.06, 8), z, 'WoodDark', 0.024)
    chapa(k, [(-0.035, -0.28), (0.035, -0.28), (0.035, 0.06), (-0.035, 0.06)], z, 'AgedGold')
    for y in (-0.26, -0.15): chapa(k, [(0.035, y), (0.15, y), (0.15, y + 0.06), (0.035, y + 0.06)], z, 'AgedGold')


@simbolo('escudo')
def _(k, g, z):
    chapa(k, [(-0.22, 0.24), (-0.22, -0.02), (-0.13, -0.2), (0, -0.3), (0.13, -0.2), (0.22, -0.02), (0.22, 0.24)], z, 'CastleBanner')
    chapa(k, [(0, 0.17), (0.07, 0.03), (0.05, -0.1), (0, -0.14), (-0.05, -0.1), (-0.07, 0.03)][::-1], z, 'AgedGold', 0.024)


def placa_loja(b, x, y, z, yaw, qual, s=1.0, cor='WoodDark', braco=1.0):
    with b.frame(x, y, z, yaw):
        k = b.d
        k.tijolo(-0.05, -0.25, 0, 0.05, 0.3, 0.05, 'MetalDark', sem='t')
        k.path([(0, 0.2, 0.03), (0, 0.24, braco * 0.55), (0, 0.17, braco * 1.05)], 0.022, 4, 'MetalDark', smooth=False)
        k.path([(0, -0.18, 0.03), (0, 0.05, braco * 0.32), (0, 0.2, braco * 0.6)], 0.016, 4, 'MetalDark', smooth=False)
        m, w = braco * 0.62, 0.42 * s
        for d in (-w * 0.7, w * 0.7): k.tube((0, 0.21, m + d), (0, -0.02, m + d), 0.01, None, 3, 'MetalDark', (False, False))
        with b.frame(0, -0.02 - 0.42 * s, m, 90, 0, 0, s):
            chapa(k, [(-0.44, -0.4), (0.44, -0.4), (0.44, 0.34), (0.3, 0.42), (-0.3, 0.42), (-0.44, 0.34)], 0, cor, 0.011)
            chapa(k, [(-0.39, -0.35), (0.39, -0.35), (0.39, 0.31), (0.27, 0.37), (-0.27, 0.37), (-0.39, 0.31)], 0, 'PlankLight', 0.0158)
            simbolos[qual](k, b.g, 0)


def chamine_casa(b, x, z, y0, y1, w=0.95, d=0.75, e='castelo', yaw=0, seed=1, fumaca=True, teto=None):
    if teto and teto > y0 + 0.5:
        with interno(b), b.frame(x, y0, z, yaw):
            h, m, n = teto - y0, w / 2, d / 2
            b.k.tijolo(-m, 0, -n, m, h, n, 'CastleStone', sem='bc')
            rng = random.Random(seed)
            for a, c in (((-m, n), (m, n)), ((m, n), (m, -n)), ((-m, -n), (-m, n))): reveste(b, [(a[0], 0, a[1]), (c[0], 0, c[1]), (c[0], h, c[1]), (a[0], h, a[1])], estilo('castelo', pedra=(0.4, 0.8), fiada=0.45, relevo=0.3, tinta=0.3), rng, seed)
            b.solido(-m, 0, -n, m, h, n)
        y0 = teto
    chamine(b, x, y0, z, y1 - y0, w, d, estilo(e, fiada=0.5, tinta=0.25), yaw, 2, seed=seed)
    if fumaca: b.marca('fumaca', '', x, y1 + 0.6, z, 0, 0.5, 4)


def rua(b, pts, larg, y=0.03, base='CastleStoneDark', tons=('CastleStone', 'StoneBlockDark', 'CavernRockLight', 'RockMid', 'StoneDust', 'CastleStoneDark'), pedra_=(0.55, 0.42), chance=0.62, guia='CastleStone', seed=1, fecha=False):
    rng = random.Random(seed)
    pts = [Vector(p) for p in pts]
    comp = [0.0]
    for p, q in zip(pts, pts[1:]): comp.append(comp[-1] + (q - p).length)
    total = comp[-1]

    def em(s):
        s = min(total, max(0.0, s))
        i = next((i for i in range(len(pts) - 1) if comp[i + 1] >= s - 1e-6), len(pts) - 2)
        t = (s - comp[i]) / max(1e-6, comp[i + 1] - comp[i])
        d = (pts[i + 1] - pts[i]).normalized()
        if t < 0.5 and i > 0: d = ((pts[i] - pts[i - 1]).normalized().lerp(d, 0.5 + t)).normalized()
        elif t >= 0.5 and i < len(pts) - 2: d = (d.lerp((pts[i + 2] - pts[i + 1]).normalized(), t - 0.5)).normalized()
        return pts[i].lerp(pts[i + 1], t), Vector((-d.y, d.x))
    n = max(1, round(total / 2.4))
    bordas = []
    for i in range(n + 1):
        c, l = em(total * i / n)
        bordas.append((c + l * larg / 2, c - l * larg / 2))
    for (a, c), (d, e) in zip(bordas, bordas[1:]):
        b.k.quad((a.x, y, a.y), (d.x, y, d.y), (e.x, y, e.y), (c.x, y, c.y), base)
        if guia:
            for p, q, s in ((a, d, 1), (c, e, -1)):
                fora = (q - p).normalized()
                w = Vector((-fora.y, fora.x)) * 0.16 * s
                f = [(p.x - w.x, y + 0.03, p.y - w.y), (p.x + w.x, y + 0.03, p.y + w.y), (q.x + w.x, y + 0.03, q.y + w.y), (q.x - w.x, y + 0.03, q.y - w.y)]
                b.d.quad(*(f if s > 0 else f[::-1]), guia)
                for (u, v), lado in (((f[0], f[3]), -1), ((f[1], f[2]), 1)):
                    q0, q1 = Vector(u), Vector(v)
                    r = [q0, q1, q1 - Vector((0, 0.1, 0)), q0 - Vector((0, 0.1, 0))]
                    if (r[1] - r[0]).cross(r[2] - r[0]).dot(Vector((w.x, 0, w.y)) * lado) < 0: r = r[::-1]
                    b.d.quad(*r, guia)
    m = max(1, round(total / pedra_[0]))
    for i in range(m):
        s0, s1 = total * i / m, total * (i + 1) / m
        (c0, l0), (c1, l1) = em(s0), em(s1)
        k = max(1, round((larg - 0.4) / pedra_[1]))
        off = (i % 2) * 0.5
        for j in range(k):
            if rng.random() > chance: continue
            u0, u1 = -0.5 + (j + off) / k, -0.5 + min(k, j + off + 1) / k
            if u1 - u0 < 0.3 / k: continue
            g = 0.03
            w = larg - 0.4
            p = [c0 + l0 * (u0 * w + g), c0 + l0 * (u1 * w - g), c1 + l1 * (u1 * w - g), c1 + l1 * (u0 * w + g)]
            dd = (c1 - c0).normalized() * g
            p = [p[0] + dd, p[1] + dd, p[2] - dd, p[3] - dd]
            b.d.quad(*[(q.x, y + 0.012, q.y) for q in p], rng.choice(tons))
    return total


def calcada(b, pol, y=0.03, base='CastleStoneDark', tons=('CastleStone', 'StoneBlockDark', 'CavernRockLight', 'RockMid', 'StoneDust'), lado=(0.9, 0.7), chance=0.5, seed=1, solido=False, t=0.25, fora=()):
    pol = horario(pol)
    b.k.pol([(p[0], y, p[1]) for p in pol], base)
    if solido: b.casco([(p[0], yy, p[1]) for p in pol for yy in (y - t, y)])
    x0, x1 = min(p[0] for p in pol), max(p[0] for p in pol)
    z0, z1 = min(p[1] for p in pol), max(p[1] for p in pol)
    ok = lambda x, z: dentro_de(pol, x, z) and not any(dentro_de(f, x, z) for f in fora)
    pavimento(b, x0, x1, z0, z1, y, dict(lado=lado, tons=tons, chance=chance), seed=seed, dentro=ok)


def canal(b, pts, larg=0.7, y=0.0, fundo=0.16, borda=0.2, agua_='LumeCyan', cor='CastleStoneLight', alto=0.12, solido=True, tampas=(False, False), abre=()):
    pts = [Vector(p) for p in pts]
    lados = []
    for i, p in enumerate(pts):
        d = ((pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)])).normalized()
        lados.append(Vector((-d.y, d.x)))
    for i in range(len(pts) - 1):
        p, q, l, m = pts[i], pts[i + 1], lados[i], lados[i + 1]
        w = larg / 2
        b.a.quad(*[(v.x, y + 0.05, v.y) for v in (p + l * w, q + m * w, q - m * w, p - l * w)], agua_)
        for s in (1, -1):
            trechos = [(0.0, 1.0)]
            for j, lado, t0, t1 in abre:
                if j == i and lado == s: trechos = [(a0, a1) for u0, u1 in trechos for a0, a1 in ((u0, min(u1, t0)), (max(u0, t1), u1)) if a1 - a0 > 1e-4]
            for f0, f1 in trechos:
                a, c = (p + l * s * w).lerp(q + m * s * w, f0), (p + l * s * w).lerp(q + m * s * w, f1)
                e, d = (p + l * s * (w + borda)).lerp(q + m * s * (w + borda), f0), (p + l * s * (w + borda)).lerp(q + m * s * (w + borda), f1)
                topo = [(v.x, y + alto, v.y) for v in (a, c, d, e)]
                b.k.quad(*(topo[::-1] if s > 0 else topo), cor)
                f = [(a.x, y + 0.02, a.y), (c.x, y + 0.02, c.y), (c.x, y + alto, c.y), (a.x, y + alto, a.y)]
                b.k.quad(*(f[::-1] if s > 0 else f), 'CastleStoneDark')
                f = [(e.x, y - 0.02, e.y), (d.x, y - 0.02, d.y), (d.x, y + alto, d.y), (e.x, y + alto, e.y)]
                b.k.quad(*(f if s > 0 else f[::-1]), 'CastleStone')
                for ponta, (u, v, cap) in enumerate(((a, e, f0 < 1e-4 and i == 0 and tampas[0]), (c, d, f1 > 1 - 1e-4 and i == len(pts) - 2 and tampas[1]))):
                    if not cap: continue
                    g = [(u.x, y - 0.02, u.y), (v.x, y - 0.02, v.y), (v.x, y + alto, v.y), (u.x, y + alto, u.y)]
                    b.k.quad(*(g if (s > 0) == (ponta == 0) else g[::-1]), 'CastleStone')
                if solido: b.casco([(v.x, yy, v.y) for v in (a, c, d, e) for yy in (y - 0.1, y + alto)])


def queda_lume(b, p, q, w=0.7, cor='LumeCyan', claro='LumeWhite', n=5, esp=0.1, seed=1, arco=0.35):
    rng = random.Random(seed)
    p, q = Vector(p), Vector(q)
    d = Vector((q.x - p.x, 0, q.z - p.z))
    lado = Vector((0, 0, 1)) if d.length < 1e-3 else Vector((-d.z, 0, d.x)).normalized()
    if d.length < 1e-3: d = Vector((1, 0, 0))
    linha = []
    for i in range(n + 1):
        t = i / n
        linha.append(Vector((p.x + (q.x - p.x) * min(1, t * 2.2) ** 0.8, p.y + (q.y - p.y) * t ** 1.6, p.z + (q.z - p.z) * min(1, t * 2.2) ** 0.8)))
    for faixa in range(4):
        u0, u1 = -w / 2 + w * faixa / 4, -w / 2 + w * (faixa + 1) / 4
        c = claro if faixa in (1, 2) and rng.random() < 0.6 else cor
        for a, e in zip(linha, linha[1:]):
            f = [a + lado * u0, a + lado * u1, e + lado * u1, e + lado * u0]
            b.a.quad(*f, c)
            b.a.quad(*f[::-1], c)


def vaso(b, x, y, z, s=1.0, cor='RoofTileDark', planta=True, seed=1, brilho=None):
    rng = random.Random(seed)
    n = 8
    anel = lambda r, h: [(x + math.cos(math.tau * i / n) * r * s, y + h * s, z + math.sin(math.tau * i / n) * r * s) for i in range(n)]
    b.d.rings([anel(0.16, 0), anel(0.24, 0.22), anel(0.22, 0.38), anel(0.26, 0.42), anel(0.215, 0.42), anel(0.21, 0.36)], cor, (False, False), True)
    b.d.pol(anel(0.215, 0.38)[::-1], 'Soil')
    if planta:
        for i in range(7):
            a, r = i * 2.4, rng.uniform(0.1, 0.32)
            h = rng.uniform(0.3, 0.75)
            c = (x + math.cos(a) * r * s, y + (0.38 + h) * s, z + math.sin(a) * r * s)
            l = Vector((-math.sin(a), 0, math.cos(a))) * 0.06 * s
            o = Vector((x + math.cos(a) * 0.05, y + 0.36 * s, z + math.sin(a) * 0.05))
            f = [o - l, o + l, Vector(c)]
            cor_ = rng.choice(plantas)
            b.d.pol(f, cor_)
            b.d.pol(f[::-1], cor_)
            if i % 2 == 0: b.g.blob(c, 0.05 * s, brilho or rng.choice(flores), 0)


def lenha(b, x, y, z, yaw=0, w=1.6, h=0.9, d=0.45, seed=1, camada='d'):
    rng = random.Random(seed)
    k = getattr(b, camada)
    with b.frame(x, y, z, yaw):
        r = 0.085
        linhas = int(h / (r * 1.75))
        for j in range(linhas):
            n = int(w / (r * 2.05)) - (j % 2)
            for i in range(n):
                if j == linhas - 1 and rng.random() < 0.35: continue
                u = -w / 2 + r + (i + (j % 2) * 0.5) * r * 2.05
                k.tube((u, r + j * r * 1.75, -d / 2 + rng.uniform(-0.03, 0.03)), (u, r + j * r * 1.75, d / 2 + rng.uniform(-0.03, 0.03)), r * rng.uniform(0.85, 1.0), None, 6, rng.choice(('LogLight', 'LogEnd', 'BarkLight')), smooth=False)
        b.solido(-w / 2, 0, -d / 2, w / 2, h, d / 2)


def cesto(b, x, y, z, coisa='cogumelo', s=1.0, seed=1, camada='m'):
    rng = random.Random(seed)
    k = getattr(b, camada)
    n = 8
    anel = lambda r, h: [(x + math.cos(math.tau * i / n) * r * s, y + h * s, z + math.sin(math.tau * i / n) * r * s) for i in range(n)]
    k.rings([anel(0.17, 0), anel(0.24, 0.24)], 'Hay', (True, False))
    k.rings([anel(0.25, 0.21), anel(0.25, 0.27)], 'HayDark', (False, False))
    k.pol(anel(0.246, 0.235)[::-1], 'HayDark')
    cores = dict(cogumelo=('FungusCap', 'MushroomCream', 'FungusCapDark'), pao=('PlasterOchre', 'ScorpionAmber'), vela=('MushroomCream', 'PlasterWhite'), peixe=('PlasterSky', 'DeepSkin'), pedra=('CavernRockLight', 'GeodePurple'), la=('ClothWhite', 'CastleBanner', 'CastleRoof'))[coisa]
    for i in range(4): k.blob((x + math.cos(i * 1.7) * 0.1 * s, y + (0.23 + rng.random() * 0.05) * s, z + math.sin(i * 1.7) * 0.1 * s), rng.uniform(0.08, 0.105) * s, rng.choice(cores), 0)


def banco_rua(b, x, y, z, yaw=0, w=1.8, cor='CastleStoneLight'):
    with b.frame(x, y, z, yaw):
        k = b.d
        escura = tom(cor) if tom(cor) != cor else 'CastleStone'
        k.box((0, 0.425, 0), (w, 0.115, 0.48), cor, bevel=0.022)
        k.quina(-w / 2 + 0.07, 0.33, -0.17, w / 2 - 0.07, 0.372, 0.17, escura, ch=0.012, eixo=0)
        for s in (-1, 1):
            with b.frame(s * (w / 2 - 0.32), 0, 0, 90): k.chapa([(-0.2, 0), (0.2, 0), (0.2, 0.07), (0.13, 0.12), (0.105, 0.2), (0.13, 0.27), (0.17, 0.335), (-0.17, 0.335), (-0.13, 0.27), (-0.105, 0.2), (-0.13, 0.12), (-0.2, 0.07)], -0.085, 0.085, escura, ch=0.014)
        b.solido(-w / 2, 0, -0.22, w / 2, 0.48, 0.22)


def poste_lume(b, x, y, z, yaw=0, h=3.1, alcance=10.0, forca=2.0, dupla=False, cor='TorchGlow', luz_=True):
    with b.frame(x, y, z, yaw):
        b.k.tube((0, 0, 0), (0, h, 0), 0.075, 0.05, 6, 'MetalDark')
        b.d.tube((0, 0, 0), (0, 0.42, 0), 0.2, 0.11, 8, 'CastleStoneDark')
        b.d.tube((0, h * 0.62, 0), (0, h * 0.66, 0), 0.11, None, 6, 'AgedGold')
        for s in ((-1, 1) if dupla else (1,)):
            b.d.path([(0, h - 0.35, 0), (s * 0.3, h - 0.08, 0), (s * 0.55, h - 0.02, 0)], 0.026, 4, 'MetalDark', smooth=False)
            b.d.path([(s * 0.12, h - 0.4, 0), (s * 0.4, h - 0.32, 0), (s * 0.5, h - 0.04, 0)], 0.016, 4, 'MetalDark', smooth=False)
            with b.frame(s * 0.55, h - 0.5, 0): lanterna(b, 0, 0, 0, 0, 'teto', cor, alcance, forca, 1.15, True, 0.05) if luz_ and s == 1 else lanterna_muda(b, cor, 1.15)
        b.solido(-0.12, 0, -0.12, 0.12, h, 0.12)


def lanterna_muda(b, cor='TorchGlow', s=1.0):
    with b.frame(0, 0, 0, 0, 0, 0, s):
        b.d.tube((0, 0.3, 0), (0, 0.44, 0), 0.16, 0.03, 6, 'MetalDark')
        b.d.tube((0, -0.03, 0), (0, 0.02, 0), 0.14, None, 6, 'MetalDark')
        b.g.tube((0, 0.02, 0), (0, 0.29, 0), 0.1, 0.085, 6, cor)


def corrimao_corda(b, pts, h=0.95, folga=0.14):
    for i, p in enumerate(pts):
        b.d.tube(p, Vector(p) + Vector((0, h + 0.05, 0)), 0.055, 0.045, 6, 'WoodDark')
        if i: corda(b, Vector(pts[i - 1]) + Vector((0, h, 0)), Vector(p) + Vector((0, h, 0)), 0.025, folga)


def ponte_madeira(b, p, q, w=1.6, cor='PlankDark', guarda=True, arco=0.0, solido=True, n=None):
    p, q = Vector(p), Vector(q)
    d = Vector((q.x - p.x, 0, q.z - p.z))
    L = d.length
    n = n or max(4, round(L / 0.36))
    rng = random.Random(round(L * 100))
    with b.frame(p.x, 0, p.z, math.degrees(math.atan2(d.x, d.z))):
        alt = lambda t: p.y + (q.y - p.y) * t + arco * 4 * t * (1 - t)
        for i in range(n):
            a, c = L * i / n + 0.012, L * (i + 1) / n - 0.012
            y0, y1 = alt(i / n), alt((i + 1) / n)
            x = w / 2 + rng.uniform(-0.05, 0.05)
            cor_ = rng.choice((cor, 'WoodDark', 'WoodLight', cor))
            b.k.quad((-x, y0, a), (-x, y1, c), (x, y1, c), (x, y0, a), cor_)
            b.d.quad((-x, y0 - 0.07, a), (x, y0 - 0.07, a), (x, y1 - 0.07, c), (-x, y1 - 0.07, c), 'WoodDark')
            for s in (-1, 1):
                f = [(s * x, y0 - 0.07, a), (s * x, y1 - 0.07, c), (s * x, y1, c), (s * x, y0, a)]
                b.d.quad(*(f if s < 0 else f[::-1]), 'WoodDark')
        m = max(1, round(L / 2.2))
        for i in range(m):
            t0, t1 = i / m, (i + 1) / m
            for s in (-1, 1): b.k.tube((s * (w / 2 - 0.18), alt(t0) - 0.18, L * t0), (s * (w / 2 - 0.18), alt(t1) - 0.18, L * t1), 0.11, None, 4, 'WoodDark', (True, True), twist=math.pi / 4)
            if solido: b.casco([(s * w / 2, yy, zz) for s in (-1, 1) for zz, yy in ((L * t0, alt(t0)), (L * t0, alt(t0) - 0.25), (L * t1, alt(t1)), (L * t1, alt(t1) - 0.25))])
            if guarda:
                for s in (-1, 1):
                    u = s * (w / 2 - 0.05)
                    for t in ((t0, t1) if i == m - 1 else (t0,)): b.d.tijolo(u - 0.05, alt(t) - 0.05, L * t - 0.05, u + 0.05, alt(t) + 1.05, L * t + 0.05, 'WoodDark')
                    for hh in (0.5, 0.96): b.d.tube((u, alt(t0) + hh, L * t0), (u, alt(t1) + hh, L * t1), 0.035, None, 4, 'WoodLight' if hh > 0.6 else 'WoodDark', (False, False))
                    b.casco([(u + e, yy, zz) for e in (-0.04, 0.04) for zz, yy in ((L * t0, alt(t0)), (L * t0, alt(t0) + 1.0), (L * t1, alt(t1)), (L * t1, alt(t1) + 1.0))])
    return L


def tear(b, x, y, z, yaw=0, cor='CastleBanner', seed=1):
    with b.frame(x, y, z, yaw):
        k = b.m
        w, d, h = 1.7, 1.5, 1.75
        for sx in (-1, 1):
            for sz in (-1, 1): k.quina(sx * w / 2 - 0.05, 0, sz * d / 2 - 0.05, sx * w / 2 + 0.05, h - 0.02 if sz < 0 else 1.0, sz * d / 2 + 0.05, 'WoodDark', sem='b', ch=0.014, eixo=1)
            k.quina(sx * w / 2 - 0.035, 0.85, -d / 2, sx * w / 2 + 0.035, 0.95, d / 2, 'PlankDark', sem='tf', ch=0.012, eixo=2)
            k.quina(sx * w / 2 - 0.035, 0.15, -d / 2, sx * w / 2 + 0.035, 0.23, d / 2, 'PlankDark', sem='tf', ch=0.012, eixo=2)
        k.tube((-w / 2, 0.92, d / 2), (w / 2, 0.92, d / 2), 0.08, None, 8, 'WoodLight')
        k.tube((-w / 2, 0.92, -d / 2), (w / 2, 0.92, -d / 2), 0.1, None, 8, 'WoodLight')
        k.quina(-w / 2 - 0.09, h - 0.1, -d / 2 - 0.065, w / 2 + 0.09, h, -d / 2 + 0.065, 'WoodLight', ch=0.016, eixo=0)
        k.quad((-w / 2 + 0.12, 1.0, d / 2), (w / 2 - 0.12, 1.0, d / 2), (w / 2 - 0.12, 0.99, 0.05), (-w / 2 + 0.12, 0.99, 0.05), cor)
        for i in range(3): k.quad((-w / 2 + 0.12, 1.012, d / 2 - 0.12 - i * 0.2), (w / 2 - 0.12, 1.012, d / 2 - 0.12 - i * 0.2), (w / 2 - 0.12, 1.009, d / 2 - 0.18 - i * 0.2), (-w / 2 + 0.12, 1.009, d / 2 - 0.18 - i * 0.2), 'AgedGold')
        for i in range(12):
            u = -w / 2 + 0.16 + (w - 0.32) * i / 11
            k.quad((u - 0.008, 0.99, 0.05), (u + 0.008, 0.99, 0.05), (u + 0.008, 0.99, -d / 2), (u - 0.008, 0.99, -d / 2), 'Rope')
        for dz in (0.0, -0.18):
            k.tijolo(-w / 2 + 0.1, 1.28, dz - 0.03, w / 2 - 0.1, 1.33, dz + 0.0, 'WoodDark')
            k.tijolo(-w / 2 + 0.1, 0.72, dz - 0.03, w / 2 - 0.1, 0.77, dz + 0.0, 'WoodDark')
            for sx in (-1, 1): k.tube((sx * 0.5, 1.33, dz), (sx * 0.5, h - 0.08, -d / 2), 0.01, None, 3, 'Rope', (False, False))
            for sx in (-1, 1): k.tijolo(sx * (w / 2 - 0.1) - 0.014, 0.72, dz - 0.03, sx * (w / 2 - 0.1) + 0.014, 1.33, dz, 'WoodDark')
            for i in range(2): k.tube((-0.175 + i * 0.36, 0.12, 0.16), (-0.175 + i * 0.36, 0.72, dz - 0.015), 0.008, None, 3, 'Rope', (False, False))
        k.tijolo(-0.36, 0.0, 0.07, 0.36, 0.08, 0.15, 'WoodDark')
        for i in range(2): k.tijolo(-0.3 + i * 0.36, 0.08, 0.1, -0.05 + i * 0.36, 0.12, d / 2 + 0.2, 'WoodLight')
        b.solido(-w / 2, 0, -d / 2, w / 2, 1.0, d / 2)
    banco(b, x + math.sin(math.radians(yaw)) * 1.15, y, z + math.cos(math.radians(yaw)) * 1.15, yaw, 1.3, 0.5)


def roda_fiar(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        roda(b, -0.28, 0.72, 0, 0.42, 8, 'WoodLight', 'WoodDark')
        k = b.m
        k.tijolo(-0.4, 0.34, -0.09, 0.62, 0.4, 0.09, 'WoodDark')
        for u, s in ((-0.35, -1), (-0.35, 1), (0.55, 0)): k.tube((u, 0.36, s * 0.05), (u * 1.15, 0, s * 0.2), 0.025, None, 4, 'WoodDark', (False, False))
        for s in (-1, 1): k.tijolo(-0.31, 0.38, s * 0.09 - 0.02, -0.25, 0.76, s * 0.09 + 0.02, 'WoodDark')
        k.tijolo(0.4, 0.38, -0.02, 0.46, 0.8, 0.02, 'WoodDark')
        k.blob((0.43, 0.88, 0), (0.09, 0.14, 0.09), 'ClothWhite', 0, smooth=True)


def cabide_velas(b, x, y, z, yaw=0, w=1.8, h=1.9, fileiras=3, seed=1, acesas=0.0, cores=('MushroomCream', 'PlasterWhite', 'BlossomYellow')):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        for sx in (-1, 1):
            u = sx * w / 2
            k.quina(u - 0.045, 0.07, -0.045, u + 0.045, h, 0.045, 'WoodDark', sem='b', ch=0.012, eixo=1)
            k.quina(u - 0.05, 0.0, -0.32, u + 0.05, 0.09, 0.32, 'WoodDark', ch=0.014, eixo=2)
            for s in (-1, 1): k.tube((u, 0.09, s * 0.26), (u, 0.55, s * 0.035), 0.022, None, 4, 'WoodDark', (False, False), False)
        k.quina(-w / 2 - 0.08, h, -0.055, w / 2 + 0.08, h + 0.08, 0.055, 'WoodDark', ch=0.014, eixo=0)
        for j in range(fileiras):
            v = h - 0.24 - j * (h - 0.86) / max(1, fileiras - 1)
            k.tube((-w / 2 + 0.04, v, 0), (w / 2 - 0.04, v, 0), 0.024, None, 6, 'WoodLight', (True, True), False)
            n = max(2, round((w - 0.3) / 0.19))
            for i in range(n):
                if rng.random() < 0.1: continue
                u = -w / 2 + 0.16 + (w - 0.32) * i / (n - 1)
                c, cor = rng.uniform(0.2, 0.27), cores[(i + j) % len(cores)]
                k.path([(u, v - 0.05, -0.034), (u, v + 0.03, -0.012), (u, v + 0.036, 0.0), (u, v + 0.03, 0.012), (u, v - 0.05, 0.034)], 0.0065, 4, 'Rope', (False, False), False)
                for s in (-1, 1):
                    k.tube((u, v - 0.05, s * 0.036), (u, v - 0.05 - c, s * 0.036), 0.014, 0.023, 8, cor, (True, False), False)
                    k.blob((u, v - 0.05 - c, s * 0.036), 0.025, cor, 0, squash=-0.008)
        k.quina(-w / 2 + 0.1, 0.0, -0.2, w / 2 - 0.1, 0.07, 0.2, 'PlankDark', sem='b', ch=0.01, eixo=0)
        k.quina(-w / 2 + 0.14, 0.07, -0.16, w / 2 - 0.14, 0.076, 0.16, 'MushroomCream', sem='b')
        b.solido(-w / 2 - 0.06, 0, -0.32, w / 2 + 0.06, h + 0.08, 0.32)


aguas = ('WaterDeep', 'WaterShallow', 'DeepBlue', 'LumeTeal', 'LumeCyan')


def tina(b, x, y, z, r=0.55, h=0.7, liquido='LumeTeal', brilha=False, camada='m', cor='PlankDark', solido=True):
    k = getattr(b, camada)
    n = max(12, round(r * 28))
    raio = lambda v: r * (0.88 + 0.12 * v / h)
    anel = lambda q, v: [(x + math.cos(math.tau * i / n) * q, y + v, z + math.sin(math.tau * i / n) * q) for i in range(n)]
    tons = (cor, tom(cor), cor, 'WoodLight' if cor != 'WoodLight' else 'PlankDark')
    k.rings([anel(raio(0), 0), anel(raio(h), h), anel(raio(h) - 0.035, h), anel(raio(h * 0.15) - 0.035, h * 0.15)], lambda i, q: tons[q % 4] if i == 0 else tom(cor) if i == 2 else cor, (False, False), False)
    k.pol(anel(raio(h * 0.15) - 0.035, h * 0.15)[::-1], tom(cor))
    for v in (0.09, h * 0.5, h - 0.1):
        a, c = v - 0.022, v + 0.022
        k.rings([anel(raio(a), a), anel(raio(a) + 0.008, a), anel(raio(c) + 0.008, c), anel(raio(c), c)], 'MetalDark', (False, False), False)
    for s in (1, -1):
        cx, cz = x + s * (raio(h) - 0.017), z
        k.quina(cx - 0.017, y + h - 0.12, cz - 0.075, cx + 0.017, y + h + 0.11, cz - 0.04, cor, sem='b', ch=0.006)
        k.quina(cx - 0.017, y + h - 0.12, cz + 0.04, cx + 0.017, y + h + 0.11, cz + 0.075, cor, sem='b', ch=0.006)
        k.quina(cx - 0.017, y + h + 0.07, cz - 0.04, cx + 0.017, y + h + 0.11, cz + 0.04, cor, sem='b', ch=0.006, eixo=2)
    alvo_ = (b.ma if camada == 'm' else b.a) if liquido in aguas else (b.mg if camada == 'm' else b.g) if brilha else k
    alvo_.pol(anel(raio(h * 0.76) - 0.036, h * 0.76)[::-1], liquido)
    if solido: b.casco([p for v in (0, h) for p in anel(r, v)])


def rolos_pano(b, x, y, z, yaw=0, w=1.6, niveis=3, seed=1):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k = b.m
        h = niveis * 0.5 + 0.1
        for sx in (-1, 1): k.tijolo(sx * w / 2 - 0.03, 0, 0, sx * w / 2 + 0.03, h, 0.45, 'WoodDark', sem='b')
        for j in range(niveis + 1): k.tijolo(-w / 2, j * 0.5 + 0.02, 0, w / 2, j * 0.5 + 0.06, 0.45, 'WoodDark', sem='t')
        for j in range(niveis):
            u = -w / 2 + 0.16
            while u < w / 2 - 0.12:
                r = rng.uniform(0.09, 0.13)
                k.tube((u, j * 0.5 + 0.06 + r, 0.03), (u, j * 0.5 + 0.06 + r, 0.47), r, None, 7, rng.choice(('CastleBanner', 'CastleRoof', 'ClothWhite', 'PaintGreen', 'PlasterOchre', 'GeodePurple', 'Canvas')))
                u += r * 2.1
        b.solido(-w / 2, 0, 0, w / 2, h, 0.45)


def alambique(b, x, y, z, yaw=0, cor='CopperWorn', brilho='LumeTeal'):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.rings([[(math.cos(math.tau * i / 9) * r, h, math.sin(math.tau * i / 9) * r) for i in range(9)] for r, h in ((0.16, 0.12), (0.26, 0.26), (0.24, 0.46), (0.09, 0.62), (0.08, 0.72), (0.13, 0.82), (0.05, 0.92))], cor, (True, True), True)
        for i in range(3): k.tube((math.cos(i * 2.1) * 0.2, 0, math.sin(i * 2.1) * 0.2), (math.cos(i * 2.1) * 0.17, 0.18, math.sin(i * 2.1) * 0.17), 0.018, None, 4, 'MetalDark', (False, False))
        k.path([(0, 0.88, 0), (0.18, 0.98, 0), (0.42, 0.8, 0), (0.6, 0.42, 0), (0.6, 0.3, 0)], (0.045, 0.04, 0.03, 0.022, 0.02), 6, cor)
        b.mg.tube((0.6, 0.02, 0), (0.6, 0.2, 0), 0.08, 0.06, 7, brilho)
        k.tube((0.6, 0.2, 0), (0.6, 0.28, 0), 0.03, None, 6, 'GlacierIce')


@amarrado
def ervas(b, a, c, y, n=7, seed=1, cores=('DryBush', 'HayDark', 'KhakiDark', 'CavernMossDark', 'DryBush')):
    rng = random.Random(seed)
    a, c = Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
    b.m.path([a, c], 0.012, 3, 'Rope', smooth=False)
    for i in range(n):
        p = a.lerp(c, (i + 0.5) / n)
        h, abre, cor = rng.uniform(0.2, 0.3), rng.uniform(0.05, 0.08), rng.choice(cores)
        laco = p - Vector((0, rng.uniform(0.05, 0.09), 0))
        baixo = laco - Vector((0, 0.035, 0))
        b.m.tube(p, laco, 0.004, None, 3, 'Rope', (False, False))
        b.m.tube(laco + Vector((0, 0.004, 0)), baixo, 0.021, None, 6, 'Rope', (True, True))
        for k in range(4):
            q = math.tau * (k + 0.5) / 4
            b.m.tube(laco, laco + Vector((math.cos(q) * 0.012, 0.028, math.sin(q) * 0.012)), 0.005, None, 3, 'KhakiDark', (False, True))
        giro = rng.uniform(0, math.tau)
        for k in range(7):
            q = giro + math.tau * k / 7 + rng.uniform(-0.25, 0.25)
            fora, cai = abre * rng.uniform(0.7, 1.0), h * rng.uniform(0.8, 1.0)
            d = Vector((math.cos(q), 0, math.sin(q)))
            pts = [baixo + d * 0.012, baixo + d * (fora * 0.45) - Vector((0, cai * 0.5, 0)), baixo + d * fora - Vector((0, cai, 0))]
            b.m.path(pts, 0.005, 3, 'KhakiDark', smooth=False)
            lado = Vector((-d.z, 0, d.x))
            for t in (0.45, 0.75, 1.0):
                m = pts[1].lerp(pts[2], (t - 0.45) / 0.55) if t > 0.45 else pts[1]
                for s in (1, -1):
                    raiz = m + lado * s * 0.004
                    ponta = m + lado * s * 0.03 + d * 0.012 - Vector((0, 0.035, 0))
                    meio_ = raiz.lerp(ponta, 0.5) + d * 0.01
                    b.m.tri(raiz, meio_, ponta, cor)
                    b.m.tri(raiz, ponta, meio_, cor)

def barco(b, x, y, z, yaw=0, comp=3.4, w=1.15, cor='WoodDark', dentro_='PlankDark', roll=0, remos=True, camada='d', solido=True):
    with b.frame(x, y, z, yaw, 0, roll):
        k = getattr(b, camada)
        fator = lambda t: max(0.0, math.sin(math.pi * min(1.0, 0.16 + t * 0.84))) ** 0.6 if t < 0.999 else 0.0
        sobe = lambda t: 0.26 * max(0.0, t - 0.45) ** 2 * 3.3 + 0.1 * max(0.0, 0.4 - t) ** 2 * 6
        n = 7

        def costela(t, folga):
            a, s, u = max(0.022, w / 2 * fator(t)) - folga, sobe(t), (t - 0.5) * comp
            a = max(0.004, a)
            return [(-a, 0.52 + s, u), (-a * 0.93, 0.27 + s * 0.9, u), (-a * 0.5, 0.03 + s * 0.55 + folga, u), (a * 0.5, 0.03 + s * 0.55 + folga, u), (a * 0.93, 0.27 + s * 0.9, u), (a, 0.52 + s, u)]
        ts = [i / (n - 1) for i in range(n)]
        fora, dentro__ = [costela(t, 0.0) for t in ts], [costela(min(t, 0.975), 0.045) for t in ts]
        dentro__[0] = [(p[0], p[1], p[2] + 0.05) for p in dentro__[0]]
        for i in range(n - 1):
            for j in range(5):
                a, c, d, e = fora[i][j], fora[i + 1][j], fora[i + 1][j + 1], fora[i][j + 1]
                k.quad(a, e, d, c, cor if j in (0, 4) else tom(cor))
                a, c, d, e = dentro__[i][j], dentro__[i + 1][j], dentro__[i + 1][j + 1], dentro__[i][j + 1]
                k.quad(a, c, d, e, dentro_ if (i + j) % 2 else 'WoodDark' if dentro_ != 'WoodDark' else 'PlankDark')
            for j, s in ((0, -1), (5, 1)):
                a, c, d, e = [Vector(p) for p in (fora[i][j], fora[i + 1][j], dentro__[i + 1][j], dentro__[i][j])]
                lado = Vector((s * 0.028, 0, 0))
                sec = lambda f, g: [f + lado - Vector((0, 0.045, 0)), f + lado + Vector((0, 0.012, 0)), g - lado * 0.4 + Vector((0, 0.012, 0)), g - lado * 0.4 - Vector((0, 0.045, 0))]
                k.rings([sec(a, e), sec(c, d)], 'WoodLight', (i == 0, i == n - 2))
        k.pol(fora[0][::-1], cor)
        k.pol(dentro__[0], dentro_)
        k.quina(-w / 2 * fator(0) - 0.02, 0.5 + sobe(0), -comp / 2 - 0.022, w / 2 * fator(0) + 0.02, 0.56 + sobe(0), -comp / 2 + 0.055, 'WoodLight', ch=0.012, eixo=0)
        topo = 0.52 + sobe(1.0)
        k.rings([[(sx * 0.03, yy, u + sz * 0.03) for sx, sz in ((-1, -1), (1, -1), (0.4, 1), (-0.4, 1))] for yy, u in ((0.1, comp * 0.44), (0.3, comp / 2 + 0.0), (topo, comp / 2 + 0.03), (topo + 0.14, comp / 2 + 0.05))], 'WoodLight')
        k.rings([[(sx * 0.024, yy - dy, u) for sx, dy in ((-1, 0), (1, 0), (1, 0.05), (-1, 0.05))] for yy, u in ((0.04 + sobe(0) * 0.55, -comp / 2 - 0.01), (0.035, -comp * 0.25), (0.035, comp * 0.12), (0.16, comp * 0.45))], tom(cor))
        for t in (0.2, 0.5, 0.74):
            a = w / 2 * fator(t) - 0.02
            k.quina(-a, 0.36 + sobe(t), (t - 0.5) * comp - 0.13, a, 0.405 + sobe(t), (t - 0.5) * comp + 0.13, 'WoodLight', sem='ed', ch=0.012, eixo=0)
        for t in (0.33, 0.62):
            p = costela(t, 0.04)
            for q, r in zip(p, p[1:]): k.viga(q, r, 0.05, 0.032, 'WoodDark' if dentro_ != 'WoodDark' else 'PlankDark', sem='tf')
        k.argola((0, topo - 0.12, comp / 2 + 0.065), 0.045, 0.01, 'MetalDark', 7, 'x')
        for s in (-1, 1):
            t = 0.56
            a, u = w / 2 * fator(t), (t - 0.5) * comp
            k.viga((s * (a + 0.0), 0.5 + sobe(t), u - 0.045), (s * (a + 0.0), 0.62 + sobe(t), u - 0.05), 0.018, 0.018, 'MetalDark')
            k.viga((s * (a + 0.0), 0.5 + sobe(t), u + 0.045), (s * (a + 0.0), 0.62 + sobe(t), u + 0.05), 0.018, 0.018, 'MetalDark')
            if remos:
                p, q = Vector((s * 0.16, 0.43, -comp * 0.3)), Vector((s * 0.24, 0.45 + sobe(0.74), comp * 0.34))
                k.path([p, p.lerp(q, 0.12), p.lerp(q, 0.14), q], (0.018, 0.018, 0.026, 0.024), 5, 'WoodLight', smooth=False)
                d = (q - p).normalized()
                with b.frame(q.x, q.y, q.z, math.degrees(math.atan2(d.x, d.z)), -math.degrees(math.asin(d.y))): k.rings([[(sx * r, sy * 0.012, zz) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for r, zz in ((0.02, -0.05), (0.062, 0.06), (0.072, 0.24), (0.055, 0.3))], 'PlankLight')
        if solido: b.casco([(s * w * 0.48, 0.52, u) for s in (-1, 1) for u in (-comp * 0.32, comp * 0.32)] + [(0, 0.65, -comp / 2), (0, 0.65, comp / 2)] + [(s * 0.2, 0, u) for s in (-1, 1) for u in (-comp * 0.34, comp * 0.34)])


def rede_pesca(b, x, y, z, yaw=0, w=2.0, h=1.5, seed=1, cor='Rope'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        nx, ny = 7, 5
        pt = lambda i, j: (-w / 2 + w * i / nx, -h * (j / ny) * (1 - 0.35 * math.sin(math.pi * i / nx)) - 0.25 * math.sin(math.pi * i / nx), 0.04 + 0.05 * math.sin(i * 2 + j))
        for i in range(nx + 1):
            for j in range(ny):
                for a, c in ((pt(i, j), pt(i + 1, j + 1)), (pt(i + 1, j), pt(i, j + 1))) if i < nx else ():
                    d = (Vector(c) - Vector(a)).normalized()
                    o = Vector((-d.y, d.x, 0)) * 0.01
                    q = [Vector(a) - o, Vector(c) - o, Vector(c) + o, Vector(a) + o]
                    b.m.quad(*q, cor)
        for i in range(0, nx + 1, 2): b.m.blob(pt(i, 0), 0.05, 'TimberRed' if i % 4 else 'CastleRoof', 0)


@amarrado
def peixes_varal(b, a, c, y, n=6, seed=1):
    rng = random.Random(seed)
    a, c = Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
    d = (c - a).normalized()
    fora = Vector((-d.z, 0, d.x))
    k = b.m
    k.path([a, c], 0.014, 4, 'WoodDark', smooth=False)
    for i in range(n):
        p = a.lerp(c, (i + 0.5) / n)
        h, w = rng.uniform(0.32, 0.48), rng.uniform(0.06, 0.085)
        cor = rng.choice(('DeepSkin', 'PlasterSky', 'DeepPale'))
        linhas = [[p + d * u * r + fora * v * g + Vector((0, t * h - 0.02, 0)) for u, v in ((1, 0), (0.45, 0.8), (-0.45, 0.8), (-1, 0), (-0.45, -0.8), (0.45, -0.8))] for r, g, t in ((0.015, 0.012, 0.0), (w * 0.62, w * 0.42, -0.14), (w, w * 0.5, -0.42), (w * 0.55, w * 0.3, -0.72), (w * 0.2, w * 0.14, -0.86), (w * 0.95, w * 0.08, -1.0))]
        k.rings(linhas, lambda i_, s: tom(cor) if i_ in (0, 4) else cor)
        for s in (-1, 1): k.blob(tuple(p + fora * s * w * 0.36 + d * w * 0.1 + Vector((0, -0.12 * h, 0))), 0.012, 'Soot', 0)
        k.path([p + Vector((0, 0.016, 0)), p - Vector((0, 0.03, 0))], 0.006, 3, 'Rope', smooth=False)


def roda_oleiro(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tube((0, 0.06, 0), (0, 0.14, 0), 0.42, None, 12, 'CastleStoneDark')
        k.tube((0, 0.14, 0), (0, 0.72, 0), 0.05, None, 6, 'WoodDark', (False, False))
        k.tube((0, 0.72, 0), (0, 0.78, 0), 0.24, None, 12, 'WoodLight')
        k.rings([[(math.cos(math.tau * i / 9) * r, h, math.sin(math.tau * i / 9) * r) for i in range(9)] for r, h in ((0.09, 0.78), (0.16, 0.88), (0.15, 1.02), (0.08, 1.1), (0.1, 1.15))], 'Clay', (False, False), True)
        k.pol([(math.cos(math.tau * i / 9) * 0.08, 1.12, -math.sin(math.tau * i / 9) * 0.08) for i in range(9)], 'SandstoneDark')
        for s in (-1, 1): k.tijolo(s * 0.55 - 0.05, 0, -0.35, s * 0.55 + 0.05, 0.62, 0.35, 'WoodDark', sem='b')
        k.tijolo(-0.6, 0.62, 0.36, 0.6, 0.68, 0.7, 'WoodLight')
        for s in (-1, 1): k.tijolo(s * 0.52 - 0.04, 0, 0.6, s * 0.52 + 0.04, 0.62, 0.68, 'WoodDark', sem='bc')
        b.solido(-0.6, 0, -0.42, 0.6, 0.7, 0.7)


def canteiro_fungo(b, x, y, z, yaw=0, w=2.4, d=0.9, seed=1, cor='FungusCap', brilho='FungusGlow', camada='m'):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        k, g = getattr(b, camada), b.mg if camada == 'm' else b.g
        k.tijolo(-w / 2, 0, -d / 2, w / 2, 0.42, d / 2, 'WoodDark', sem='bc')
        k.quad((-w / 2 + 0.04, 0.38, -d / 2 + 0.04), (-w / 2 + 0.04, 0.38, d / 2 - 0.04), (w / 2 - 0.04, 0.38, d / 2 - 0.04), (w / 2 - 0.04, 0.38, -d / 2 + 0.04), 'Soil')
        for s in (-1, 1): k.tijolo(-w / 2 - 0.03, 0.36, s * d / 2 - 0.05, w / 2 + 0.03, 0.46, s * d / 2 + 0.05, 'PlankDark')
        for i in range(round(w * 5)):
            u, v, h = rng.uniform(-w / 2 + 0.15, w / 2 - 0.15), rng.uniform(-d / 2 + 0.15, d / 2 - 0.15), rng.uniform(0.12, 0.36)
            r = h * rng.uniform(0.38, 0.55)
            k.tube((u, 0.36, v), (u, 0.38 + h, v), r * 0.28, r * 0.2, 5, 'FungusStem', (False, False))
            k.rings([[(u + math.cos(math.tau * q / 7) * rr, 0.38 + h + yy, v + math.sin(math.tau * q / 7) * rr) for q in range(7)] for rr, yy in ((r, 0), (r * 0.82, r * 0.42), (r * 0.3, r * 0.66))], cor if i % 4 else 'MushroomCream', (False, True), True)
            g.pol([(u + math.cos(math.tau * q / 7) * r * 0.93, 0.383 + h, v + math.sin(math.tau * q / 7) * r * 0.93) for q in range(7)], brilho)
        b.solido(-w / 2, 0, -d / 2, w / 2, 0.45, d / 2)


def jogo_cartas(b, x, y, z, seed=1):
    rng = random.Random(seed)
    for i in range(7):
        with b.frame(x + rng.uniform(-0.3, 0.3), y + 0.004 + i * 0.001, z + rng.uniform(-0.22, 0.22), rng.uniform(0, 360)): b.m.quad((-0.035, 0, -0.05), (-0.035, 0, 0.05), (0.035, 0, 0.05), (0.035, 0, -0.05), rng.choice(('Paper', 'Paper', 'CastleBanner')))
    for i in range(5): b.m.tube((x + 0.2 + rng.uniform(-0.05, 0.05), y + i * 0.012, z - 0.1 + rng.uniform(-0.05, 0.05)), (x + 0.2, y + 0.012 + i * 0.012, z - 0.1), 0.03, None, 6, 'Coin')


def mesa_redonda(b, x, y, z, r=0.65, h=0.76, cor='PlankDark', seed=1, posta=True, bancos=3):
    rng = random.Random(seed)
    n = max(4, round(r * 2 / 0.26))
    cores = (cor, 'WoodLight', tom(cor), cor, 'WoodLight', tom(cor))
    with b.frame(x, y, z, rng.uniform(0, 180)):
        k = b.m
        for i in range(n):
            a, c = -r + 2 * r * i / n + 0.003, -r + 2 * r * (i + 1) / n - 0.003
            us = [a + (c - a) * j / 3 for j in range(4)]
            borda = [(u, math.sqrt(max(r * r - u * u, 0.0016))) for u in us]
            anel = [(u, -v) for u, v in borda] + [(u, v) for u, v in reversed(borda)]
            topo = h - rng.uniform(0.0, 0.003)
            k.rings([[(p, h - 0.05, q) for p, q in anel], [(p, topo, q) for p, q in anel]], cores[i % len(cores)], (True, True), False)
        for s in (-1, 1): k.quina(-r * 0.78, h - 0.1, s * r * 0.42 - 0.035, r * 0.78, h - 0.05, s * r * 0.42 + 0.035, 'WoodDark', ch=0.01, eixo=0)
        k.quina(-0.035, h - 0.1, -r * 0.6, 0.035, h - 0.05, r * 0.6, 'WoodDark', ch=0.01, eixo=2)
        k.torneia([(0.07, 0.1), (0.075, 0.14), (0.055, 0.2), (0.05, h - 0.2), (0.068, h - 0.15), (0.068, h - 0.1)], 'WoodDark', 8, tampas=(False, True), liso=False)
        for i in range(4):
            a = math.tau * (i + 0.5) / 4
            k.viga((math.cos(a) * 0.03, 0.16, math.sin(a) * 0.03), (math.cos(a) * 0.36, 0.03, math.sin(a) * 0.36), 0.06, 0.07, 'WoodDark')
            k.quina(math.cos(a) * 0.36 - 0.045, 0.0, math.sin(a) * 0.36 - 0.045, math.cos(a) * 0.36 + 0.045, 0.045, math.sin(a) * 0.36 + 0.045, 'WoodDark', ch=0.01)
    b.casco([(x + math.cos(math.tau * i / 8) * r * 0.92, y + v, z + math.sin(math.tau * i / 8) * r * 0.92) for i in range(8) for v in (0, h)])
    for i in range(bancos):
        a = math.tau * (i + rng.random() * 0.4) / max(1, bancos)
        banqueta(b, x + math.cos(a) * (r + 0.3), y, z + math.sin(a) * (r + 0.3), seed=i)
    if posta:
        caneco(b, x + 0.2, y + h, z + 0.15, 'WoodDark')
        caneco(b, x - 0.25, y + h, z - 0.1, 'HollowSteel', 1.0, False, 90 if rng.random() < 0.3 else 0)
        vela_solta(b, x, y + h, z + 0.02, 0.12, 0.035)
        if rng.random() < 0.6: prato(b, x - 0.05, y + h, z + 0.35, seed=seed)

telhas['musgo'] = dict(estilos['ardosia'], base='CavernMossDark', tons=('CavernMossDark', 'CavernMoss', 'CavernGrass'), raros=('CavernGrassTip', 'MossRock'), topo='WoodDark', fiada=0.7, pedra=(0.8, 1.8), tinta=0.55, relevo=0.35, alto=0.06)


def oriel(b, cx, s, p, y, w=2.0, sai=0.85, h=2.4, fora='reboco_creme', cor='WoodDark', telha='ardosia', chao=None, seed=1, abre=2.05, pe=0.9, luz_=False, cume=1.5):
    with na_parede(b, cx, s, y):
        u = u_de(cx, s, p)
        with b.frame(u, 0, 0):
            c = 0.42
            pol = [(-w / 2, 0), (-w / 2 + c, sai), (w / 2 - c, sai), (w / 2, 0)]
            lado_ = math.hypot(c, sai)
            polo = [(-w / 2 - 0.12 * lado_ / sai, 0.0)] + abre_fita(pol, 0.12)[1:3] + [(w / 2 + 0.12 * lado_ / sai, 0.0)]
            b.k.pol([(x, 0.0, z) for x, z in polo], chao or 'PlankDark')
            b.k.pol([(x, -0.28, z) for x, z in polo[::-1]], 'WoodDark')
            b.casco([(x, yy, z) for x, z in polo for yy in (-0.28, 0.0)])
            for p0, p1 in zip(polo, polo[1:]): b.k.quad((p0[0], -0.28, p0[1]), (p1[0], -0.28, p1[1]), (p1[0], 0.0, p1[1]), (p0[0], 0.0, p0[1]), cor)
            for x, z in pol[1:3]: b.k.tube((x, 0.0, z), (x, h, z), 0.1, None, 8, cor, (False, True))
            fundo = [(x * 0.35, 0.02 + z * 0.25) for x, z in pol]
            for i in range(3):
                a, d = polo[i], polo[i + 1]
                q, r = fundo[i], fundo[i + 1]
                b.k.quad((q[0], -pe, q[1]), (r[0], -pe, r[1]), (d[0], -0.26, d[1]), (a[0], -0.26, a[1]), cor if i == 1 else tom(cor))
                a, d = pol[i], pol[i + 1]
                L = math.dist(a, d)
                with b.frame(a[0], 0, a[1], vento(a, d)):
                    ww = min(1.05, L - 0.36)
                    muro(b, (0, 0), (L, 0), 0, h, 0.14, [(L / 2, ww, 0.72, h - 0.34, 'vao')], fora=fora, dentro='reboco', seed=seed + i, tampa=False, fecha=(True, True), solido=True)
                    reta(b, -0.04, 0, L + 0.04, 0.2, 0.07, 0.05, cor)
                    reta(b, -0.04, h - 0.18, L + 0.04, h, 0.07, 0.05, cor)
                    for x in (0.0, L): reta(b, x - 0.09, 0.2, x + 0.09, h - 0.18, 0.07, 0.045, cor)
                    painel(b, 0.1, L - 0.1, 0.2, 0.62, 0.07, 0.035, cor, 'x')
                    janela_casa(b, L / 2, ww, 0.72, h - 0.34, 0.14, cor, seed=seed + i, dentro=False)
            topo = [(x * 1.12, z * 1.1 + (0.12 if z > 0 else 0)) for x, z in pol]
            for i in range(3): agua(b, (topo[i][0], h - 0.03, topo[i][1]), (topo[i + 1][0], h - 0.03, topo[i + 1][1]), (0, h + cume, 0.0), (0, h + cume, 0.0), telhas.get(telha, telha), 0.08, 'forro', False, seed + i)
            if luz_: luz(b, 0, h - 0.4, sai * 0.5, 'TorchGlow', 5, 1.2)


def pano_janela(b, u, v, z, w=0.7, h=1.6, cor='CastleBanner', faixa='AgedGold', seed=1):
    rng = random.Random(seed)
    n = 5
    pt = lambda i, x: (x, v - h * i / n, z + 0.05 + 0.03 * math.sin(i * 1.4 + seed))
    for i in range(n):
        a, c = pt(i, u - w / 2), pt(i, u + w / 2)
        d, e = pt(i + 1, u + w / 2), pt(i + 1, u - w / 2)
        b.d.quad(e, d, c, a, faixa if i in (0, n - 2) else cor)
        b.d.quad(a, c, d, e, tom(cor))


def cerca_vara(b, pts, h=0.8, cor='WoodDark', passo=0.5, camada='d'):
    k = getattr(b, camada)
    for (ax, az), (cx_, cz) in zip(pts, pts[1:]):
        L = math.hypot(cx_ - ax, cz - az)
        n = max(1, round(L / passo))
        rng = random.Random(round(ax * 7 + az * 13))
        with b.frame(ax, 0, az, vento((ax, az), (cx_, cz))):
            for i in range(n + 1): k.tube((L * i / n, -0.1, 0), (L * i / n + rng.uniform(-0.04, 0.04), h + rng.uniform(-0.06, 0.12), 0), 0.035, 0.022, 5, cor)
            for v in (0.3, 0.62): k.tube((0, v, 0.03), (L, v + rng.uniform(-0.05, 0.05), 0.03), 0.025, None, 4, 'WoodLight', (False, False))
            b.solido(0, 0, -0.05, L, h, 0.05)


def horta(b, x, z, w, d, yaw=0, seed=1, y=0.0):
    rng = random.Random(seed)
    with b.frame(x, y, z, yaw):
        b.k.quad((-w / 2, 0.035, -d / 2), (-w / 2, 0.035, d / 2), (w / 2, 0.035, d / 2), (w / 2, 0.035, -d / 2), 'Soil')
        n = max(1, round(d / 0.7))
        for j in range(n):
            v = -d / 2 + d * (j + 0.5) / n
            b.d.tijolo(-w / 2 + 0.15, 0.03, v - 0.16, w / 2 - 0.15, 0.12, v + 0.16, 'Mud', sem='b')
            m = max(2, round(w / 0.55))
            for i in range(m):
                u = -w / 2 + w * (i + 0.5) / m
                if j % 2: cogumelos(b, u, 0.1, v, 0.12, 2, rng.uniform(0.16, 0.3), seed * 9 + i + j, 'FungusCap' if i % 2 else 'MushroomCream')
                else:
                    c = rng.choice(plantas)
                    for q in range(4):
                        a = q * math.pi / 2 + rng.random()
                        f = [(u, 0.11, v), (u + math.cos(a) * 0.1 - math.sin(a) * 0.05, 0.2, v + math.sin(a) * 0.1 + math.cos(a) * 0.05), (u + math.cos(a) * 0.2, 0.27, v + math.sin(a) * 0.2), (u + math.cos(a) * 0.1 + math.sin(a) * 0.05, 0.2, v + math.sin(a) * 0.1 - math.cos(a) * 0.05)]
                        b.d.pol(f, c)
                        b.d.pol(f[::-1], c)


def rosacea(b, x, y, z, yaw, r=1.4, cores=('LumeBlue', 'TorchGlow', 'LumeViolet', 'LumeCyan'), petalas=8, pedra_='CastleStoneLight', chumbo='CastleRoofDark'):
    with b.frame(x, y, z, yaw):
        n = petalas * 2
        p = lambda q, a: (math.sin(math.tau * a / n) * q, math.cos(math.tau * a / n) * q)
        for lado, zz in ((1, 0.03), (-1, -0.03)):
            def poe(pts, cor): b.g.pol([(u * lado, v, zz) for u, v in (pts[::-1] if lado > 0 else pts[::-1])], cor)
            for i in range(petalas):
                a = i * 2
                poe([p(r * 0.24, a - 1), p(r * 0.62, a - 0.8), p(r * 0.72, a), p(r * 0.62, a + 0.8), p(r * 0.24, a + 1)], cores[i % 2])
                poe([p(r * 0.66, a - 0.85), p(r * 0.97, a - 0.95), p(r * 0.97, a), p(r * 0.76, a)], cores[2])
                poe([p(r * 0.76, a), p(r * 0.97, a), p(r * 0.97, a + 0.95), p(r * 0.66, a + 0.85)], cores[3])
            poe([p(r * 0.22, i) for i in range(n)], cores[1])
        for i in range(petalas):
            a, c = p(r * 0.2, i * 2 + 1), p(r, i * 2 + 1)
            d = (Vector(c) - Vector(a)).normalized()
            o = Vector((-d.y, d.x)) * 0.04
            for s in (1, -1):
                f = [(a[0] - o.x, a[1] - o.y, 0.07 * s), (c[0] - o.x, c[1] - o.y, 0.07 * s), (c[0] + o.x, c[1] + o.y, 0.07 * s), (a[0] + o.x, a[1] + o.y, 0.07 * s)]
                b.d.quad(*f[::s], chumbo)
        for s in (0, 180):
            with b.frame(0, 0, 0, s):
                for i in range(n):
                    q = [p(r * 0.98, i), p(r * 0.98, i + 1), p(r * 1.2, i + 1), p(r * 1.2, i)]
                    b.d.quad(*[(u, v, 0.14) for u, v in q[::-1]], pedra_ if i % 2 else 'CastleStone')
                    b.d.quad((q[3][0], q[3][1], 0.14), (q[2][0], q[2][1], 0.14), (q[2][0], q[2][1], 0), (q[3][0], q[3][1], 0), pedra_)
                    b.d.quad((q[1][0], q[1][1], 0.14), (q[0][0], q[0][1], 0.14), (q[0][0], q[0][1], 0), (q[1][0], q[1][1], 0), 'CastleStoneDark')


def sino(b, x, y, z, r=0.8, cor='AgedGold', travessa=2.6, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.d
        n = 14
        k.rings([[(math.cos(math.tau * i / n) * q, h, math.sin(math.tau * i / n) * q) for i in range(n)] for q, h in ((r * 0.94, 0.02 * r), (r, 0.0), (r * 1.02, 0.1 * r), (r * 0.78, 0.42 * r), (r * 0.62, 0.9 * r), (r * 0.56, 1.25 * r), (r * 0.36, 1.45 * r), (r * 0.1, 1.5 * r))], lambda i, j: tom(cor) if i in (0, 3) else cor, (False, True), True)
        k.rings([[(math.cos(math.tau * i / n) * q, h, math.sin(math.tau * i / n) * q) for i in range(n)] for q, h in ((r * 0.94, 0.02 * r), (r * 0.7, 0.42 * r), (r * 0.5, 1.2 * r))], 'AgedGoldDark', (False, True), True, True)
        k.tube((0, 1.2 * r, 0), (0, 0.1 * r, 0), 0.05 * r, None, 5, 'MetalDark', (False, False))
        k.blob((0, 0.05 * r, 0), 0.15 * r, 'MetalDark', 0)
        k.tijolo(-travessa / 2, 1.5 * r, -0.14, travessa / 2, 1.5 * r + 0.3, 0.14, 'WoodDark')
        for s in (-1, 1): k.tijolo(s * r * 0.3 - 0.04, 1.3 * r, -0.16, s * r * 0.3 + 0.04, 1.5 * r + 0.36, 0.16, 'MetalDark')


def grande_chama(b, x, y, z, s=1.0, cores=('TorchGlow', 'Flash'), camada='g'):
    k = getattr(b, camada)
    n = 7
    for perfil, cor, giro in ((((0.34, 0.0), (0.62, 0.34), (0.66, 0.8), (0.44, 1.5), (0.18, 2.15), (0.0, 2.75)), cores[0], 0.0), (((0.42, 0.06), (0.52, 0.5), (0.3, 1.1), (0.0, 1.7)), cores[1], 0.5)):
        lado = 0.13 if cor == cores[1] else 0.0
        k.rings([[(x + (math.cos(math.tau * (i + giro + j * 0.16) / n) * q * (1.12 if (i + j) % 2 else 0.92) + lado * j * 0.3) * s, y + h * s, z + math.sin(math.tau * (i + giro + j * 0.16) / n) * q * (1.12 if (i + j) % 2 else 0.92) * s) for i in range(n)] for j, (q, h) in enumerate(perfil)], cor, (True, False))


def candeia(b, x, y, z, r=2.2, h=5.2, cor='AgedGoldDark', claro='AgedGold', s=1.25, colunas=8, alcance=34.0):
    with b.frame(x, y, z):
        n = colunas
        p = lambda q, i, v: (math.sin(math.tau * (i + 0.5) / n) * q, v, math.cos(math.tau * (i + 0.5) / n) * q)
        b.k.rings([[p(r * 1.12, i, v) for i in range(n)] for v in (0, 0.7)], 'CastleStoneLight', (False, True))
        b.casco([p(r * 1.12, i, v) for i in range(n) for v in (0, 0.7)])
        b.d.rings([[p(r * 1.2, i, v) for i in range(n)] for v in (0.62, 0.8)], 'CastleStone', (True, True))
        for i in range(n):
            q = p(r, i, 0.8)
            b.k.tube(q, (q[0], h - 0.35, q[2]), 0.13, 0.11, 6, cor)
            b.d.tube(q, (q[0], 1.05, q[2]), 0.2, 0.15, 6, claro)
            b.d.tube((q[0], h - 0.6, q[2]), (q[0], h - 0.35, q[2]), 0.13, 0.22, 6, claro)
            a, c = p(r, i, h - 0.35), p(r, i + 1, h - 0.35)
            m = [(a[j] + c[j]) / 2 for j in range(3)]
            for u, w in ((a, (m[0], h - 0.12, m[2])), ((m[0], h - 0.12, m[2]), c)): b.d.tube((u[0], u[1] - (0.35 if u is not m else 0), u[2]), w if w is not c else (c[0], c[1] - 0.35, c[2]), 0.07, None, 4, cor, (False, False))
        b.k.rings([[p(r * 1.14, i, v) for i in range(n)] for v in (h - 0.35, h)], cor, (True, True))
        b.d.rings([[p(r * 1.22, i, v) for i in range(n)] for v in (h - 0.1, h + 0.06)], claro, (True, True))
        b.k.rings([[p(q, i, v) for i in range(n)] for q, v in ((r * 0.3, 0.8), (r * 0.22, 1.1), (r * 0.62, 1.55), (r * 0.66, 1.75), (r * 0.56, 1.72))], claro, (False, True), True)
        grande_chama(b, 0, 1.6, 0, s)
        luz(b, 0, 3.2, 0, 'TorchGlow', alcance, 3.2, 0.12, 0.8)


@simbolo('bolsa')
def _(k, g, z):
    chapa(k, [(-0.07, 0.12), (-0.24, -0.08), (-0.22, -0.24), (0.22, -0.24), (0.24, -0.08), (0.07, 0.12)], z, 'Leather')
    chapa(k, [(-0.13, 0.26), (-0.07, 0.12), (0.07, 0.12), (0.13, 0.26), (0.0, 0.2)], z, 'WoodLight')
    chapa(k, [(-0.1, 0.09), (0.1, 0.09), (0.1, 0.14), (-0.1, 0.14)], z, 'AgedGold', 0.026)
    chapa(k, roda_pts(0, -0.08, 0.09, 8), z, 'Coin', 0.028)


def paraquedas_toldo(b, x0, x1, y0, z0, y1, z1, cores=('JumpOrange', 'ClothWhite'), n=10, m=5, folga=0.55, postes=True):
    k = b.d
    pt = lambda i, j: Vector((x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * (j / m) - folga * math.sin(math.pi * j / m) * 0.55 - 0.13 * math.sin(math.pi * (i % 2)) + (0.16 if i % 2 else 0.0) * math.sin(math.pi * min(1, j / m + 0.25)), z0 + (z1 - z0) * j / m))
    for i in range(n):
        for j in range(m):
            q = [pt(i, j), pt(i + 1, j), pt(i + 1, j + 1), pt(i, j + 1)]
            c = cores[(i // 2 + (j == 2)) % 2]
            k.quad(q[3], q[2], q[1], q[0], c)
            k.quad(*q, tom(c) if c in sombras else 'SandstoneDark' if c == 'JumpOrange' else 'SnowShadow')
        a, c = pt(i, m), pt(i + 1, m)
        meio = (a + c) / 2 - Vector((0, 0.22, 0))
        k.pol([a, meio, c], cores[(i // 2) % 2])
        k.pol([c, meio, a], cores[(i // 2) % 2])
    if postes:
        for x in (x0 + 0.1, (x0 + x1) / 2, x1 - 0.1):
            k.tube((x, 0, z1 - 0.05), (x, y1 + 0.05, z1 - 0.05), 0.06, 0.05, 6, 'WoodDark')
            b.solido(x - 0.07, 0, z1 - 0.12, x + 0.07, y1, z1 + 0.02)
            corda(b, (x, y1, z1), (x + (0.7 if x > 0 else -0.7) * (abs(x) > 0.6), 0.05, z1 + 0.8), 0.014, 0.05)


@amarrado
def pendurados(b, a, c, y, n=6, seed=1, coisas=('lanterna', 'panela', 'corda', 'cesto', 'presunto')):
    rng = random.Random(seed)
    a, c = Vector((a[0], y, a[1])), Vector((c[0], y, c[1]))
    b.m.tube(a, c, 0.03, None, 5, 'WoodDark')
    for i in range(n):
        p = a.lerp(c, (i + 0.5) / n)
        q = coisas[(i + seed) % len(coisas)]
        h = rng.uniform(0.12, 0.35)
        b.m.tube(p, p - Vector((0, h, 0)), 0.01, None, 3, 'Rope', (False, False))
        z = p - Vector((0, h, 0))
        if q in ('panela', 'cesto'):
            raio, desce = (0.145, 0.0) if q == 'panela' else (0.15, 0.09)
            for s in range(3): b.m.tube(z + Vector((0, 0.1, 0)), z + Vector((math.cos(math.tau * s / 3) * raio, -desce, math.sin(math.tau * s / 3) * raio)), 0.007, None, 3, 'Rope', (False, False))
        if q == 'lanterna':
            with interno(b): lanterninha(b, z.x, z.y, z.z, 1.1, rng.choice(('TorchGlow', 'LumeCyan', 'GeodePink', 'Flash')), rng.randrange(3))
        elif q == 'panela':
            b.m.tube(z - Vector((0, 0.1, 0)), z, 0.13, 0.15, 8, 'MetalDark', (True, False))
            b.m.tijolo(z.x - 0.02, z.y - 0.03, z.z + 0.13, z.x + 0.02, z.y - 0.01, z.z + 0.4, 'MetalDark')
        elif q == 'corda':
            for r in (0.1, 0.13): b.m.rings([[(z.x + math.cos(math.tau * s / 8) * r, z.y - 0.14 + math.sin(math.tau * s / 8) * r, z.z + d) for s in range(8)] for d in (-0.03, 0.03)], 'Rope', (False, False))
        elif q == 'cesto': cesto(b, z.x, z.y - 0.3, z.z, rng.choice(('cogumelo', 'vela', 'la')), 0.7, i)
        elif q == 'presunto': b.m.rings([[(z.x + math.cos(math.tau * s / 6) * r, z.y - v, z.z + math.sin(math.tau * s / 6) * r) for s in range(6)] for r, v in ((0.02, 0), (0.05, 0.08), (0.12, 0.22), (0.09, 0.36), (0.02, 0.4))], rng.choice(('ScorpionDark', 'WormDark', 'TimberRed')), (False, True), True)


def balanca(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tube((0, 0, 0), (0, 0.03, 0), 0.1, 0.08, 8, 'AgedGoldDark')
        k.tube((0, 0.03, 0), (0, 0.42, 0), 0.014, None, 5, 'AgedGold')
        k.tijolo(-0.24, 0.4, -0.012, 0.24, 0.425, 0.012, 'AgedGold')
        for s, d in ((-1, 0.0), (1, 0.05)):
            k.tube((s * 0.22, 0.4, 0), (s * 0.22, 0.2 - d, 0), 0.006, None, 3, 'AgedGold', (False, False))
            k.tube((s * 0.22, 0.17 - d, 0), (s * 0.22, 0.2 - d, 0), 0.04, 0.09, 8, 'AgedGold')


def fole(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        for v, a in ((0.72, 8), (0.72, -14)):
            with b.frame(0, v, 0, 0, a): k.pol([(-0.32, 0.02 * (1 if a > 0 else -1), -0.5), (-0.36, 0.02, 0.1), (-0.1, 0.02, 0.62), (0.1, 0.02, 0.62), (0.36, 0.02, 0.1), (0.32, 0.02 * (1 if a > 0 else -1), -0.5)][::1 if a > 0 else -1], 'WoodDark')
        k.rings([[(-0.32, 0.8, -0.5), (0.32, 0.8, -0.5), (0.34, 0.76, 0.1), (0.08, 0.72, 0.6), (-0.08, 0.72, 0.6), (-0.34, 0.76, 0.1)], [(-0.32, 0.52, -0.5), (0.32, 0.52, -0.5), (0.34, 0.66, 0.1), (0.08, 0.7, 0.6), (-0.08, 0.7, 0.6), (-0.34, 0.66, 0.1)]], 'Leather', (True, True))
        k.tube((0, 0.71, 0.55), (0, 0.6, 1.05), 0.06, 0.035, 6, 'MetalDark')
        for s in (-1, 1): k.tijolo(s * 0.3 - 0.04, 0, -0.1, s * 0.3 + 0.04, 0.62, 0.0, 'WoodDark', sem='b')
        k.tube((0, 0.82, -0.45), (0, 1.25, -0.8), 0.03, None, 5, 'WoodLight')


def rebolo(b, x, y, z, yaw=0):
    with b.frame(x, y, z, yaw):
        k = b.m
        k.tube((-0.07, 0.62, 0), (0.07, 0.62, 0), 0.4, None, 14, 'StoneBlock')
        k.tube((-0.4, 0.62, 0), (0.4, 0.62, 0), 0.03, None, 6, 'MetalDark')
        k.path([(0.4, 0.62, 0), (0.4, 0.42, 0.05), (0.52, 0.42, 0.05)], 0.02, 4, 'MetalDark', smooth=False)
        for s in (-1, 1):
            for d in (-1, 1): k.tube((s * 0.26, 0.64, 0), (s * 0.3, 0, d * 0.42), 0.035, None, 4, 'WoodDark', (False, False))
            k.tijolo(s * 0.26 - 0.04, 0.28, -0.3, s * 0.26 + 0.04, 0.34, 0.3, 'WoodDark')
        b.solido(-0.32, 0, -0.4, 0.32, 1.0, 0.4)


def roda_dagua(b, x, y, z, yaw=0, r=2.5, w=1.1, raios=8, pas=16, camada='k', eixo=1.4):
    k = getattr(b, camada)
    with b.frame(x, y, z, yaw):
        n = pas
        p = lambda q, a, d: (d, math.cos(math.tau * a / n) * q, math.sin(math.tau * a / n) * q)
        for s in (-1, 1):
            d = s * w / 2
            for i in range(n):
                f = [p(r, i, d), p(r, i + 1, d), p(r - 0.34, i + 1, d), p(r - 0.34, i, d)]
                k.quad(*(f if s < 0 else f[::-1]), 'WoodDark')
                g = [(q[0] - s * 0.09, q[1], q[2]) for q in f]
                k.quad(*(g[::-1] if s < 0 else g), 'RoofShingleDark')
                k.quad(*([f[0], g[0], g[1], f[1]] if s < 0 else [f[1], g[1], g[0], f[0]]), 'PlankDark')
                k.quad(*([f[3], f[2], g[2], g[3]] if s < 0 else [g[3], g[2], f[2], f[3]]), 'PlankDark')
            for i in range(raios):
                a = i * n / raios
                q0, q1 = Vector(p(0.18, a, d - s * 0.05)), Vector(p(r - 0.3, a, d - s * 0.05))
                k.tube(q0, q1, 0.075, None, 4, 'WoodDark', (False, False), False)
        for i in range(n):
            a = i + 0.5
            f = [p(r - 0.02, a + 0.18, -w / 2 + 0.08), p(r - 0.02, a + 0.18, w / 2 - 0.08), p(r - 0.42, a - 0.22, w / 2 - 0.08), p(r - 0.42, a - 0.22, -w / 2 + 0.08)]
            k.quad(*f, 'PlankLight')
            k.quad(*f[::-1], 'PlankDark')
        k.tube((-w / 2 - eixo, 0, 0), (w / 2 + 0.35, 0, 0), 0.17, None, 8, 'WoodLight')
        for d in (-w / 2, w / 2): k.tube((d - 0.1, 0, 0), (d + 0.1, 0, 0), 0.34, None, 8, 'MetalDark')


def engrenagem(b, x, y, z, yaw=0, r=0.8, w=0.16, dentes=16, eixo='x', camada='m', cor='WoodDark'):
    k = getattr(b, camada)
    with b.frame(x, y, z, yaw, 0, 90 if eixo == 'y' else 0):
        k.tube((-w / 2, 0, 0), (w / 2, 0, 0), r, None, dentes, cor, smooth=False)
        k.tube((-w * 0.8, 0, 0), (w * 0.8, 0, 0), r * 0.24, None, 8, 'MetalDark')
        for i in range(dentes):
            a = math.tau * i / dentes
            c, s = math.cos(a), math.sin(a)
            k.tube((0, c * r * 0.98, s * r * 0.98), (0, c * (r + 0.12), s * (r + 0.12)), 0.05, None, 4, 'WoodLight')


def moenda(b, x, y, z):
    k = b.m
    k.tube((x, y, z), (x, y + 0.5, z), 0.85, None, 14, 'CastleStoneDark')
    k.tube((x, y + 0.52, z), (x, y + 0.82, z), 0.8, 0.78, 14, 'StoneBlock')
    k.tube((x, y + 0.82, z), (x, y + 0.86, z), 0.16, None, 8, 'Soot')
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        k.tube((x + math.cos(a) * 0.95, y, z + math.sin(a) * 0.95), (x + math.cos(a) * 0.55, y + 1.7, z + math.sin(a) * 0.55), 0.045, None, 4, 'WoodDark', (False, False))
    k.rings([[(x + sx * r, y + h, z + sz * r) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for r, h in ((0.12, 1.0), (0.55, 1.75), (0.55, 1.85))], 'PlankDark', (False, False))
    k.quad((x - 0.5, y + 1.78, z - 0.5), (x - 0.5, y + 1.78, z + 0.5), (x + 0.5, y + 1.78, z + 0.5), (x + 0.5, y + 1.78, z - 0.5), 'HayDark')
    b.casco([(x + math.cos(math.tau * i / 8) * 0.9, y + v, z + math.sin(math.tau * i / 8) * 0.9) for i in range(8) for v in (0, 0.85)])


def alaude(b, x, y, z, yaw=0, pitch=0, roll=0):
    with b.frame(x, y, z, yaw, pitch, roll):
        k = b.m
        k.rings([[(math.cos(math.tau * i / 8) * r, h, math.sin(math.tau * i / 8) * r * 0.55) for i in range(8)] for r, h in ((0.05, 0.0), (0.15, 0.08), (0.17, 0.2), (0.11, 0.36), (0.035, 0.46))], 'WoodLight', (True, True), True)
        k.tijolo(-0.022, 0.44, -0.02, 0.022, 0.8, 0.02, 'WoodDark')
        k.tijolo(-0.05, 0.8, -0.05, 0.05, 0.9, 0.0, 'WoodDark')
        k.pol([(math.cos(math.tau * i / 8) * 0.045, 0.22 + math.sin(math.tau * i / 8) * 0.045, 0.1) for i in range(8)], 'Soot')


def gato(b, x, y, z, yaw=0, cor='ClothGray', claro='MushroomCream', senta=False, camada='d'):
    k = getattr(b, camada)
    with b.frame(x, y, z, yaw):
        if senta:
            k.blob((0, 0.13, -0.02), (0.1, 0.15, 0.13), cor, 1, smooth=True)
            k.blob((0, 0.2, 0.06), (0.075, 0.13, 0.07), claro, 1, smooth=True)
            k.blob((0, 0.35, 0.06), (0.075, 0.068, 0.075), cor, 1, smooth=True)
            for s in (-1, 1):
                k.tube((s * 0.045, 0, 0.1), (s * 0.04, 0.17, 0.08), 0.024, 0.028, 5, claro)
                k.pol([(s * 0.066, 0.385, 0.05), (s * 0.02, 0.4, 0.05), (s * 0.05, 0.465, 0.045)][::s], cor)
                k.pol([(s * 0.066, 0.385, 0.05), (s * 0.02, 0.4, 0.05), (s * 0.05, 0.465, 0.045)][::-s], cor)
                k.blob((s * 0.032, 0.36, 0.127), (0.012, 0.014, 0.008), 'TorchGlow', 0)
            k.blob((0, 0.332, 0.135), (0.026, 0.018, 0.018), claro, 0)
            k.path([(0.05, 0.03, -0.12), (0.17, 0.03, -0.1), (0.2, 0.035, 0.03), (0.13, 0.04, 0.13)], (0.03, 0.028, 0.026, 0.018), 6, cor, smooth=True)
        else:
            k.path([(math.cos(a) * 0.13, 0.075 - 0.012 * abs(i - 3), math.sin(a) * 0.13) for i, a in enumerate([q * 0.72 for q in range(7)])], (0.05, 0.085, 0.095, 0.098, 0.095, 0.085, 0.07), 7, cor, smooth=True)
            k.blob((0, 0.05, 0), (0.09, 0.05, 0.09), claro, 1, smooth=True)
            k.blob((0.15, 0.085, -0.06), (0.066, 0.055, 0.066), cor, 1, smooth=True)
            for s in (-1, 1): k.tube((0.15 + s * 0.035, 0.12, -0.055 - s * 0.012), (0.155 + s * 0.045, 0.172, -0.05 - s * 0.012), 0.026, 0.003, 4, cor)
            k.path([(-0.05, 0.045, -0.14), (0.05, 0.05, -0.19), (0.16, 0.05, -0.16), (0.21, 0.05, -0.08)], (0.032, 0.03, 0.026, 0.014), 6, cor, smooth=True)


def andar_fino():
    import ABISMO_anda, inspect
    if ABISMO_anda.passo == 0.28: return ABISMO_anda
    fonte = inspect.getsource(ABISMO_anda.Andador.pisos).replace('ny < 0.62', 'ny < 0.42')
    linhas = fonte.split('\n')
    recuo = len(linhas[0]) - len(linhas[0].lstrip())
    exec('\n'.join(l[recuo:] for l in linhas), ABISMO_anda.__dict__)
    ABISMO_anda.Andador.pisos = ABISMO_anda.__dict__['pisos']
    ABISMO_anda.passo = 0.28
    return ABISMO_anda


def anda_por(nome, inicio, terreno):
    import contextlib, io
    ABISMO_anda = andar_fino()
    saida = io.StringIO()
    with contextlib.redirect_stdout(saida): volta = ABISMO_anda.confere(inicio, terreno=terreno)
    texto = saida.getvalue()
    with open('anda_%s.txt' % nome, 'w', encoding='utf8') as f: f.write(texto)
    print('ANDA', nome, {k: len(v) for k, v in volta[2].items()} or 'tudo alcancado')
    return volta


def pano_no_fio(k, a, c, pts, esp, cor, borda=None, vento_=0.0):
    a, c = Vector(a), Vector(c)
    d = (c - a).normalized()
    fora = Vector((-d.z, 0, d.x)).normalized()
    meio = (a + c) / 2
    if sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pts, pts[1:] + pts[:1])) < 0: pts = pts[::-1]
    fundo = max(1e-3, -min(v for _, v in pts))
    faz = lambda s: [meio + d * u + Vector((0, v, 0)) + fora * (s * esp + vento_ * (max(0.0, -v) / fundo) ** 1.6 + 0.018 * math.sin(u * 9 + v * 5) * min(1.0, -v * 3 if v < 0 else 0)) for u, v in pts]
    k.rings([faz(-1), faz(1)], cor)


def fita_corte(b, pol, p, q, y, h, sai, cor='CastleStoneLight', camada='k', desl=0.0, mais=()):
    hh = [Vector(v) for v in horario(pol)]
    n = len(hh)
    marcos = [0.0]
    for i in range(n): marcos.append(marcos[-1] + (hh[(i + 1) % n] - hh[i]).length)
    total = marcos[-1]

    def onde(r):
        melhor = None
        for i in range(n):
            a, c = hh[i], hh[(i + 1) % n]
            d = c - a
            t = max(0.0, min(1.0, (Vector(r) - a).dot(d) / d.length_squared))
            e = (a + d * t - Vector(r)).length
            if melhor is None or e < melhor[0]: melhor = (e, marcos[i] + d.length * t)
        return melhor[1]

    def ponto(u):
        u %= total
        for i in range(n):
            if marcos[i + 1] >= u: return hh[i].lerp(hh[(i + 1) % n], (u - marcos[i]) / max(1e-9, marcos[i + 1] - marcos[i]))
        return hh[0]

    cortes = []
    for a, c in [(p, q)] + list(mais):
        sa, sc = onde(a), onde(c)
        ida = (sc - sa) % total
        cortes.append((sa, sa + ida) if ida <= total / 2 else (sc, sc + (total - ida)))
    cortes.sort()
    for k, (a0, a1) in enumerate(cortes):
        b0 = cortes[(k + 1) % len(cortes)][0] + (total if k == len(cortes) - 1 else 0.0)
        if b0 - a1 < 0.05: continue
        pts = [ponto(a1)] + [ponto(marcos[i] + m * total) for m in (0, 1, 2) for i in range(n) if a1 < marcos[i] + m * total < b0] + [ponto(b0)]
        fita(b, [(v.x, v.y) for v in pts], y, h, sai, cor, False, camada, desl=desl)


def coifa_parede(b, base, topo, h0, h1, cor='CastleStone'):
    anel = lambda q, y: [(q[0], y, q[2]), (q[1], y, q[2]), (q[1], y, q[3]), (q[0], y, q[3])]
    dentro_ = lambda q, m: (q[0] + m, q[1] - m, q[2], q[3] - m)
    b.k.rings([anel(base, h0), anel(base, h0 + 0.14), anel(topo, h1)], lambda i, s: 'CastleStoneLight' if i == 0 else cor, (False, True))
    b.k.rings([anel(dentro_(base, 0.06), h0), anel(dentro_(topo, 0.06), h1 - 0.02)], 'Soot', (False, True), inside_out=True)
    fora, dentro__ = anel(base, h0), anel(dentro_(base, 0.06), h0)
    for i in (1, 2, 3): b.k.quad(fora[i], fora[(i + 1) % 4], dentro__[(i + 1) % 4], dentro__[i], 'CastleStoneLight')
    b.d.quina(base[0] - 0.04, h0 - 0.04, base[3] - 0.02, base[1] + 0.04, h0 + 0.12, base[3] + 0.08, 'WoodDark', ch=0.014, eixo=0)


def lanterna_miolo(b, x, z, ang, y=1.75, r0=0.31):
    q = ponto_em(x, z, ang, r0)
    lanterna(b, q[0], y, q[1], ang, 'parede', acesa=False)
    with b.frame(q[0], y, q[1], ang): b.g.tube((0, 0.02, 0.42), (0, 0.29, 0.42), 0.1, 0.085, 6, 'TorchGlow')
    p = ponto_em(x, z, ang, r0 + 0.84)
    luz(b, p[0], y + 0.1, p[1], 'TorchGlow', 5.5, 1.0, 0.08, 1.4)
