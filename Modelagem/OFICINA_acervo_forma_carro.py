from OFICINA_acervo_forma_lazer import *
from mathutils import noise as ruidoCarro


def entre(controles, z):
    for a, b in zip(controles, controles[1:]):
        if a[0] <= z <= b[0]:
            t = (z - a[0]) / max(1e-6, b[0] - a[0])
            return [u + (v - u) * t for u, v in zip(a[1:], b[1:])]
    return list((controles[0] if z < controles[0][0] else controles[-1])[1:])


class Lataria:
    def __init__(self, controles, eixos, piso=0.23, raio=0.375, roda=0.31, coroa=0.03, vinco=0.62, meio=0.0):
        self.controles, self.eixos, self.piso, self.raio, self.roda, self.coroa, self.vinco = controles, eixos, piso, raio, roda, coroa, vinco

    def baixo(self, z):
        y = self.piso
        fim, comeco = self.controles[-1][0], self.controles[0][0]
        y += 0.14 * max(0.0, 1 - min(fim - z, z - comeco) / 0.22)
        for e in self.eixos:
            d = abs(z - e)
            if d < self.raio + 1e-5: y = max(y, self.roda + math.sqrt(max(0.0, self.raio ** 2 - d * d)))
        return y

    def lado(self, z):
        w, y1 = entre(self.controles, z)[:2]
        y0 = self.baixo(z)
        niveis = [(0.8, y0), (0.982, y0 + 0.045), (1.0, self.vinco), (0.985, y1 - 0.075), (0.94, y1 - 0.018), (0.55, y1 + self.coroa * 0.72), (0.0, y1 + self.coroa)]
        saida, piso = [], y0
        for f, y in niveis:
            piso = max(y, piso + 0.004) if saida else y
            saida.append((f * w, piso))
        return saida

    def largura(self, z, y):
        pts = self.lado(z)
        for a, b in zip(pts, pts[1:]):
            if a[1] <= y <= b[1]: return a[0] + (b[0] - a[0]) * (y - a[1]) / max(1e-6, b[1] - a[1])
        return pts[2][0]

    def topo(self, z, x=0.0):
        pts = self.lado(z)[::-1]
        for a, b in zip(pts, pts[1:]):
            if a[0] <= x <= b[0]: return a[1] + (b[1] - a[1]) * (x - a[0]) / max(1e-6, b[0] - a[0])
        return pts[0][1]

    def estacoes(self, passos=8):
        zs = [c[0] for c in self.controles]
        for e in self.eixos: zs += [e + self.raio * math.cos(math.pi * k / passos) for k in range(passos + 1)] + [e - self.raio - 0.002, e + self.raio + 0.002]
        saida = []
        for z in sorted(zs):
            if not saida or z - saida[-1] > 0.0015: saida.append(z)
        return saida

    def monta(self, p, cor, saia=None, passos=8):
        zs = self.estacoes(passos)
        linhas = []
        for z in zs:
            m = self.lado(z)
            linhas.append([(x, y, z) for x, y in m] + [(-x, y, z) for x, y in m[-2::-1]])
        n = len(linhas[0])

        def pinta(i, k):
            if k == n - 1: return 'ClothBlack'
            z = (zs[min(i, len(zs) - 1)] + zs[min(i + 1, len(zs) - 1)]) / 2
            if saia and k in (0, n - 2): return saia
            return cor(z, k) if callable(cor) else cor
        faces = p.aneis(linhas, pinta, liso=True)
        for f, z in zip(faces[-2:], (zs[0], zs[-1])): f.material_index = p.k.slot(cor(z, 3) if callable(cor) else cor)
        return faces

    def risco(self, p, z, de=1, ate=4, cor='ClothBlack', lados=(-1, 1), r=0.0055, em='d'):
        for s in lados: tubo(p, [(s * (x + 0.001), y, z) for x, y in self.lado(z)[de:ate + 1]], r, cor, 4, em=em)

    def friso(self, p, z0, z1, y, cor='SteelGrayLight', r=0.013, n=10, em='k', lados=(-1, 1), sai=0.004):
        for s in lados: tubo(p, [(s * (self.largura(z, y) + sai), y, z) for z in [z0 + (z1 - z0) * k / n for k in range(n + 1)]], r, cor, 5, em=em, achata=1.0)

    def arcos(self, p, cor, r=0.017):
        for e in self.eixos:
            for s in (-1, 1): tubo(p, [(s * (self.largura(e + self.raio * math.cos(math.radians(a)), max(0.35, self.roda + self.raio * math.sin(math.radians(a)) + 0.02)) + 0.002), self.roda + self.raio * math.sin(math.radians(a)), e + self.raio * math.cos(math.radians(a))) for a in range(0, 181, 18)], r, cor, 5)


def rodas(p, eixos, x, r=0.31, w=0.19, aroCor='SteelGrayLight', faixa=None, falta=(), murcha=(), estilo='calota', tijolo='Brick', n=18):
    for q, (z, s) in enumerate((z, s) for z in eixos for s in (-1, 1)):
        if q in falta:
            for k in range(4): cx(p, s * x - 0.11, k * 0.075, z - 0.14 + 0.02 * (k % 2), s * x + 0.11, k * 0.075 + (0.07 if k < 3 else 0.075), z + 0.14, (tijolo, 'Clay')[k % 2], 0.008)
            continue
        pneuBom(p, s * x, r - (0.05 if q in murcha else 0), z, r, w, s, aroCor, faixa, n, estilo, 0.06 if q in murcha else 0.0)
    for z in eixos:
        tubo(p, [(-x, r, z), (x, r, z)], 0.03, 'SteelGrayDark', 6)
        for s in (-1, 1): cx(p, s * 0.42, r, z - 0.05, s * 0.5, 0.74, z + 0.05, 'SteelGrayDark', 0)


def cabine(p, base, cima, cor, teto=None, colunas=(0.52,), vidro='Glass', janelas=True, esp=0.055, abaulado=0.05, quebra=()):
    z0, z1, w0, y0, y0b = base
    t0, t1, w1, y1 = cima
    teto = teto or cor
    A = {(s, 0): Vector((s * w0, y0, z0)) for s in (-1, 1)} | {(s, 1): Vector((s * w0, y0b, z1)) for s in (-1, 1)}
    B = {(s, 0): Vector((s * w1, y1, t0)) for s in (-1, 1)} | {(s, 1): Vector((s * w1, y1, t1)) for s in (-1, 1)}
    n = 6
    grade = []
    for k in range(n + 1):
        t = -1 + 2 * k / n
        z = (t0 + t1) / 2 + t * (t1 - t0) / 2 * 1.03
        grade.append([(u * w1 * 1.035, y1 + 0.012 + abaulado * (1 - u * u) * 0.8 + abaulado * (1 - t ** 4) * 0.6, z) for u in (-1, -0.86, -0.45, 0, 0.45, 0.86, 1)])
    pele(p, grade, teto, 0.03)
    for s in (-1, 1):
        for f in (0, 1): ripa(p, A[s, f] - Vector((0, 0.03, 0)), B[s, f] + Vector((0, 0.012, 0)), esp, esp, cor, 0.012)
        for t in colunas: ripa(p, A[s, 0].lerp(A[s, 1], t) - Vector((0, 0.02, 0)), B[s, 0].lerp(B[s, 1], t) + Vector((0, 0.01, 0)), 0.03, esp, cor, 0.008)
        ripa(p, B[s, 0], B[s, 1], 0.045, 0.045, teto, 0.01)
        tubo(p, [A[s, 0] + Vector((s * 0.012, 0.012, 0)), A[s, 1] + Vector((s * 0.012, 0.012, 0))], 0.011, 'SteelGrayLight', 5, em='d')
        tubo(p, [B[s, 0] + Vector((s * 0.03, 0.02, 0)), B[s, 1] + Vector((s * 0.03, 0.02, 0))], 0.01, 'SteelGrayLight', 5, em='d')
    for f in (0, 1):
        ripa(p, B[-1, f], B[1, f], 0.045, 0.045, teto, 0.01)
        tubo(p, [A[-1, f] + Vector((0, 0.012, 0)), A[1, f] + Vector((0, 0.012, 0))], 0.014, 'ClothBlack', 5)
    chao = [A[-1, 0], A[-1, 1], A[1, 1], A[1, 0]]
    p.k.face([(q.x * 0.96, q.y + 0.004 + 0.032, q.z) for q in chao], 'ClothBlack')
    if janelas and vidro:
        panos = [(A[-1, 1], A[1, 1], B[1, 1], B[-1, 1], 'frente'), (A[1, 0], A[-1, 0], B[-1, 0], B[1, 0], 'tras')]
        cortes = [0.0, *colunas, 1.0]
        for s in (-1, 1):
            for k, (a, b) in enumerate(zip(cortes, cortes[1:])): panos.append((A[s, 0].lerp(A[s, 1], a), A[s, 0].lerp(A[s, 1], b), B[s, 0].lerp(B[s, 1], b), B[s, 0].lerp(B[s, 1], a), 'lado%d%d' % (s, k)))
        for a, b, c, d, nome in panos:
            if nome in quebra: continue
            p.v.face([tuple(a), tuple(b), tuple(c), tuple(d)], vidro, both=True)
    return A, B


def bancos(p, y, zs, cor='Leather', vies=None, x=0.36, alto=0.34, larg=0.5):
    for z in zs:
        for s in (-1, 1):
            with p.frame(s * x, y, z, 0, -10):
                macio(p, -larg / 2, 0, -0.06, larg / 2, alto, 0.06, cor, 0.05, 0.035, 2, 2, eixo='y')
                if vies: macio(p, -0.12, alto - 0.01, -0.045, 0.12, alto + 0.11, 0.045, vies, 0.03, 0.02, 2, 1)


def volante(p, x, y, z, r=0.17, cor='ClothBlack', inclina=28):
    with p.frame(x, y, z, 180, -inclina):
        aro(p, (0, 0, 0), r, 0.013, cor, 'z', 18, 6)
        tor(p, [(0.04, -0.03), (0.035, 0.012)], cor, 10, (0, 0, 0), 'z')
        for a in (90, 210, 330): tubo(p, [(0, 0, 0), (math.cos(math.radians(a)) * r, math.sin(math.radians(a)) * r, 0)], 0.009, 'SteelGrayLight', 5)


def choque(p, z, w, y, s, cor='SteelGrayLight', alto=0.05, garras=True, volta=0.22, n=8, apoio=0.55, braco=0.24):
    linhas = []
    for k in range(-1, n + 2):
        u = max(-1, min(1, -1 + 2 * k / n))
        zz = z + s * (0.05 - 0.07 * u * u) if 0 <= k <= n else z - s * volta
        x = u * w
        nx = s if 0 <= k <= n else 0
        fora = Vector((0, 0, s)) if 0 <= k <= n else Vector((u, 0, 0))
        c = Vector((x, y, zz))
        linhas.append([tuple(c + fora * d + Vector((0, h, 0))) for d, h in ((-0.02, -alto), (0.012, -alto), (0.03, -alto * 0.4), (0.03, alto * 0.4), (0.012, alto), (-0.02, alto))])
    p.aneis(linhas, cor, liso=True)
    if garras:
        for u in (-0.42, 0.42): macio(p, u * w - 0.026, y - 0.1, z + s * 0.02, u * w + 0.026, y + 0.09, z + s * 0.1, cor, 0.018, 0.02, 2, 2)
    for u in (-apoio, apoio): cx(p, u * w - 0.025, y - 0.03, min(z + s * 0.03, z - s * braco), u * w + 0.025, y + 0.03, max(z + s * 0.03, z - s * braco), 'SteelGrayDark', 0)


def placaCarro(p, z, y, s, texto='SB 1985', cor='PlasterOchre'):
    with p.frame(0, y, z, 0 if s > 0 else 180):
        macio(p, -0.2, -0.065, -0.01, 0.2, 0.065, 0.008, cor, 0.015, 0.003, 2, 1, eixo='z')
        p.texto(texto, (0, 0, 0.0095), 0.07, 'ClothBlack', em='d', largura=0.34)


def farolRedondo(p, x, y, z, r=0.09, s=1, luz='Flash', aroCor='SteelGrayLight', quebrado=False, aceso=False):
    tor(p, [(r + 0.022, -s * 0.09), (r + 0.024, s * 0.02), (r + 0.006, s * 0.036), (r * 0.96, s * 0.02)], aroCor, 18, (x, y, z), 'z', tampas=(False, False))
    if quebrado: tor(p, [(r * 0.98, s * 0.0), (r * 0.4, -s * 0.05), (0.004, -s * 0.06)], 'ClothBlack', 14, (x, y, z), 'z', (False, True))
    else: tor(p, [(r * 0.98, s * 0.016), (r * 0.7, s * 0.04), (r * 0.3, s * 0.052), (0.004, s * 0.055)], luz, 16, (x, y, z), 'z', (False, True), em='g' if aceso else 'k')


def ferrugem(cor, seed, quanto=0.0, mancha='Rust', outra='CopperWorn'):
    def pinta(z, k):
        v = ruidoCarro.noise(Vector((z * 1.9 + seed * 7.3, min(k, 13 - k) * 0.6 + (k > 6) * 5, seed * 1.7))) + (0.26 if k in (0, 1, 11, 12) else 0.06 if k in (2, 10) else -0.12)
        return mancha if v > 0.42 - quanto else outra if v > 0.36 - quanto else cor
    return pinta if quanto > 0 else cor


def grade_(p, z, w, y0, y1, barras=5, cor='SteelGrayLight', s=1):
    macio(p, -w, y0, min(z - s * 0.04, z + s * 0.012), w, y1, max(z - s * 0.04, z + s * 0.012), 'ClothBlack', 0.02, 0.004, 2, 1, eixo='z')
    for k in range(barras):
        y = y0 + (y1 - y0) * (k + 0.5) / barras
        cx(p, -w * 0.97, y - 0.007, z + s * 0.008, w * 0.97, y + 0.007, z + s * 0.024, cor, 0)
    for x in (-w * 0.5, 0, w * 0.5): cx(p, x - 0.005, y0 + 0.01, z + s * 0.008, x + 0.005, y1 - 0.01, z + s * 0.02, cor, 0, 'd')
    aro_ = [(-w, y0), (w, y0), (w, y1), (-w, y1)]
    tubo(p, [(x, y, z + s * 0.014) for x, y in aro_], 0.01, cor, 5, fechado=True)


formasCarro = {
    'seda': dict(controles=[(-2.16, 0.70, 0.80), (-2.1, 0.79, 0.88), (-1.55, 0.845, 0.925), (-0.4, 0.865, 0.945), (0.8, 0.86, 0.94), (1.55, 0.835, 0.885), (2.02, 0.79, 0.82), (2.12, 0.72, 0.74)], base=(-1.42, 0.86, 0.80, 0.94, 0.955), cima=(-0.88, 0.26, 0.62, 1.40), colunas=(0.5,), portas=(-0.93, -0.12, 0.74), bancos=(-0.72, 0.02)),
    'perua': dict(controles=[(-2.16, 0.72, 0.84), (-2.1, 0.80, 0.93), (-1.55, 0.85, 0.945), (-0.4, 0.865, 0.945), (0.8, 0.86, 0.94), (1.55, 0.835, 0.885), (2.02, 0.79, 0.82), (2.12, 0.72, 0.74)], base=(-2.06, 0.86, 0.79, 0.945, 0.955), cima=(-1.86, 0.26, 0.64, 1.42), colunas=(0.36, 0.64), portas=(-0.98, -0.12, 0.74), bancos=(-0.72, 0.02)),
    'picape': dict(controles=[(-2.16, 0.78, 0.70), (-2.12, 0.82, 0.76), (-1.5, 0.845, 0.78), (-0.452, 0.86, 0.78), (-0.45, 0.862, 0.945), (0.8, 0.86, 0.95), (1.55, 0.84, 0.905), (2.02, 0.80, 0.85), (2.12, 0.74, 0.76)], base=(-0.42, 0.88, 0.79, 0.95, 0.96), cima=(-0.3, 0.34, 0.65, 1.46), colunas=(), portas=(-0.36, 0.76), bancos=(0.06,))}


def carroDeLinha(p, forma, cor, teto=None, seed=0, farois=1, ruina=0.0, falta=(), murcha=(), capo=None, semVidro=(), simples=False, calota='SteelGrayLight', faixa=None, madeira=False, bagageiro=False):
    f = formasCarro[forma]
    eixos = (-1.32, 1.32)
    corpo = Lataria(f['controles'], eixos)
    tinta = ferrugem(cor, seed, ruina)
    corpo.monta(p, tinta, 'ClothBlack' if not ruina else 'Rust', 6 if simples else 8)
    if not simples: corpo.arcos(p, 'SteelGrayLight' if ruina < 0.05 else cor)
    rodas(p, eixos, 0.735, 0.31, 0.2, calota if not ruina else 'SteelGrayDark', faixa, falta, murcha, 'calota' if not ruina or simples else 'aro', n=10 if simples else 18)
    colTeto = teto or cor
    if ruina: colTeto = 'Rust' if seed % 3 == 1 else colTeto
    vidro = None if ruina and not simples and ruina > 0.25 else 'Glass'
    cabine(p, f['base'], f['cima'], cor, colTeto, f['colunas'], vidro, not simples, quebra=semVidro)
    if forma == 'picape':
        for s in (-1, 1):
            lista = [-2.12 + 1.66 * k / 6 for k in range(7)]
            p.aneis([[(s * (corpo.largura(z, 0.72) - e), y, z) for e, y in ((0.0, 0.72), (-0.004, 1.02), (0.0, 1.13), (0.02, 1.15), (0.075, 1.15), (0.085, 1.13), (0.085, 0.76))] for z in lista], cor, liso=False)
            for z in (-1.9, -1.25, -0.6): cx(p, s * 0.71, 0.77, z - 0.03, s * 0.775, 1.12, z + 0.03, cor, 0.006)
        cx(p, -0.78, 0.7, -2.15, 0.78, 1.14, -2.09, cor, 0.012), cx(p, -0.78, 0.76, -0.5, 0.78, 1.14, -0.44, cor, 0.012)
        for q in range(9): cx(p, -0.72 + q * 0.16, 0.8, -2.09, -0.58 + q * 0.16, 0.826, -0.5, ('WoodDark', 'WoodLight', 'PlankDark')[(q * 2 + seed) % 3], 0)
    if not simples:
        bancos(p, 0.93, f['bancos'], 'Leather' if seed % 2 else 'ClothBlack', 'PlasterCream' if not ruina else None)
        volante(p, 0.36, 1.03, f['base'][1] - 0.2)
        macio(p, -0.74, 0.93, f['base'][1] - 0.16, 0.74, 1.03, f['base'][1] - 0.02, 'ClothBlack', 0.04, 0.02, 2)
    if not simples:
        for z in f['portas']: corpo.risco(p, z)
    if ruina < 0.25 and not simples:
        corpo.friso(p, -1.92, 1.95, 0.66)
        for a, b in zip(f['portas'], f['portas'][1:]):
            for s in (-1, 1):
                x = corpo.largura(a + 0.12, 0.83)
                tubo(p, [(s * x, 0.83, a + 0.06), (s * (x + 0.03), 0.832, a + 0.08), (s * (x + 0.03), 0.832, a + 0.2), (s * x, 0.83, a + 0.22)], 0.011, 'SteelGrayLight', 6, em='d')
        for s in (-1, 1):
            z = f['base'][1] - 0.14
            tubo(p, [(s * 0.80, 0.95, z), (s * 0.9, 1.0, z)], 0.012, 'SteelGrayLight', 5), macio(p, s * 0.88, 0.97, z - 0.035, s * 0.98, 1.075, z + 0.03, 'SteelGrayLight', 0.03, 0.012, 3, 1, eixo='z')
            A, B = Vector((0, f['base'][4] + 0.02, f['base'][1] + 0.012)), Vector((0, f['cima'][3], f['cima'][1] + 0.012))
            a, b = A.lerp(B, 0.05), A.lerp(B, 0.62)
            ripa(p, (s * 0.38, a.y, a.z), (s * 0.38 - 0.24, b.y, b.z), 0.012, 0.01, 'ClothBlack', 0, 'd')
    if capo is None and simples: pass
    elif capo is None:
        for s in (-1, 1): tubo(p, [(s * 0.62, corpo.topo(z, 0.62) + 0.001, z) for z in [f['base'][1] + 0.12 + (2.0 - f['base'][1] - 0.12) * k / 6 for k in range(7)]], 0.005, 'ClothBlack', 4, em='d')
        tubo(p, [(0, corpo.topo(z) + 0.004, z) for z in [f['base'][1] + 0.16 + (1.98 - f['base'][1] - 0.16) * k / 6 for k in range(7)]], 0.012, 'SteelGrayLight' if not ruina else cor, 5)
    else:
        zd = f['base'][1] + 0.1
        pele(p, [[(x, corpo.topo(z, abs(x)) + 0.012, z) for x in (-0.6, -0.3, 0, 0.3, 0.6)] for z in [zd + 0.06 + (1.86 - zd - 0.06) * k / 4 for k in range(5)]], 'ClothBlack', 0.012)
        macio(p, -0.22, 0.9, zd + 0.25, 0.22, 1.03, zd + 0.78, 'SteelGrayDark', 0.03, 0.02, 2), tor(p, [(0.17, 1.02), (0.17, 1.08), (0.05, 1.095)], capo, 14, (0, 0, zd + 0.5)), macio(p, 0.32, 0.9, zd + 0.62, 0.52, 1.02, zd + 0.86, 'ClothBlack', 0.01, 0.006, 1, 1)
        with p.frame(0, corpo.topo(zd) + 0.02, zd, 0, -52): pele(p, [[(x, 0.02 * (1 - (x / 0.66) ** 2), z) for x in (-0.66, -0.33, 0, 0.33, 0.66)] for z in (0, 0.35, 0.7, 1.05)], capo, 0.025)
        ripa(p, (-0.55, 0.93, 1.5), (-0.55, corpo.topo(zd) + 0.72, zd + 0.62), 0.014, 0.014, 'SteelGrayDark', 0)
    zf, zt = f['controles'][-1][0], f['controles'][0][0]
    yf = 0.63
    grade_(p, zf + 0.004, 0.42 if farois == 1 else 0.34, yf - 0.075, yf + 0.075, 4 + seed % 3, 'SteelGrayLight' if ruina < 0.25 else 'SteelGrayDark')
    for s in (-1, 1):
        for k in range(farois): farolRedondo(p, s * (0.58 - k * 0.165), yf, zf - 0.005, 0.09 if farois == 1 else 0.072, 1, 'Flash', quebrado=ruina > 0 and (s > 0) != (seed % 2 == 0))
        if simples: continue
        macio(p, s * 0.5 - 0.09, 0.485, zf - 0.05, s * 0.5 + 0.09, 0.53, zf + 0.012, 'JumpOrange', 0.015, 0.005, 2, 1, eixo='z')
        macio(p, s * 0.56 - 0.12, 0.62, zt - 0.02, s * 0.56 + 0.12, 0.75, zt + 0.06, 'ClothRed', 0.03, 0.012, 3, 1, eixo='z'), macio(p, s * 0.42 - 0.03, 0.64, zt - 0.027, s * 0.42 + 0.03, 0.73, zt + 0.02, 'JumpOrange', 0.012, 0.004, 2, 1, eixo='z')
    choque(p, zf + 0.05, 0.80, 0.40, 1, 'SteelGrayLight' if ruina < 0.3 else 'SteelGrayDark', garras=not simples)
    if not (ruina > 0.2 and seed % 2): choque(p, zt - 0.05, 0.80, 0.42, -1, 'SteelGrayLight' if ruina < 0.3 else 'SteelGrayDark', garras=not simples)
    placaCarro(p, zf + 0.146, 0.4, 1, ('SB 1985', 'IL 0470', 'MA 7707', 'RU 1963')[seed % 4]) if ruina < 0.25 and not simples else None
    if not simples: placaCarro(p, zt - (0.146 if not (ruina > 0.2 and seed % 2) else 0.014), 0.42 if not (ruina > 0.2 and seed % 2) else 0.5, -1, ('SB 1985', 'IL 0470', 'MA 7707', 'RU 1963')[seed % 4])
    if not simples: tubo(p, [(-0.48, 0.27, zt + 0.4), (-0.48, 0.25, zt - 0.05)], 0.028, 'SteelGrayDark', 8)
    if forma != 'picape' and not simples:
        tubo(p, [(-0.55, 0.88, zt + 0.045), (-0.55, corpo.topo(zt + 0.1, 0.55) + 0.002, zt + 0.1), (0.55, corpo.topo(zt + 0.1, 0.55) + 0.002, zt + 0.1), (0.55, 0.88, zt + 0.045)], 0.0055, 'ClothBlack', 4, em='d') if forma == 'seda' else None
        tor(p, [(0.018, 0), (0.014, -0.014)], 'SteelGrayLight', 8, (0, 0.78, zt - 0.0), 'z')
    if madeira:
        for s in (-1, 1):
            for a, b in ((-1.94, -1.75), (-0.88, 0.7)):
                pele(p, [[(s * (corpo.largura(z, y) + 0.007), y, z) for y in (0.45, 0.62, 0.8)] for z in [a + (b - a) * k / 5 for k in range(6)]][::s], 'WoodLight', 0.006)
                for y in (0.45, 0.8): tubo(p, [(s * (corpo.largura(z, y) + 0.01), y, z) for z in [a + (b - a) * k / 5 for k in range(6)]], 0.013, 'PlankLight', 5)
    if bagageiro:
        y = f['cima'][3] + 0.13
        t0, t1 = f['cima'][0] + 0.15, f['cima'][1] - 0.1
        for s in (-1, 1):
            tubo(p, [(s * 0.5, y, t0), (s * 0.5, y, t1)], 0.013, 'SteelGrayLight', 6)
            for z in (t0 + 0.1, t1 - 0.1): tubo(p, [(s * 0.5, y, z), (s * 0.5, y - 0.12, z)], 0.012, 'SteelGrayLight', 6)
        for k in range(5): tubo(p, [(-0.5, y, t0 + (t1 - t0) * k / 4), (0.5, y, t0 + (t1 - t0) * k / 4)], 0.011, 'SteelGrayLight', 6)
        macio(p, -0.4, y + 0.01, t0 + 0.1, 0.12, y + 0.17, t0 + 0.72, 'Leather', 0.04, 0.02, 3), macio(p, 0.16, y + 0.01, t0 + 0.2, 0.42, y + 0.13, t0 + 0.7, 'ClothRed', 0.03, 0.02, 3)
        for z in (t0 + 0.25, t0 + 0.58): macio(p, -0.41, y + 0.005, z - 0.015, 0.13, y + 0.178, z + 0.015, 'PlasterOchre', 0.04, 0.004, 3, 1)


def paralama(p, s, x0, x1, zc, yc, R, cor, de=-20, ate=200, estica=(1.0, 1.0), n=12, esp=0.07):
    linhas = []
    for k in range(n + 1):
        a = math.radians(de + (ate - de) * k / n)
        c, q = math.cos(a), math.sin(a)
        ex = estica[0] if c > 0 else estica[1]
        ponta = 1 - 0.55 * max(0.0, -q) - 0.12 * abs(c) ** 3
        meia = x0 + (x1 - x0) * (0.72 + 0.28 * max(0.0, 1 - abs(c) ** 4))
        linhas.append([(s * x, yc + q * (R + d), zc + c * (R * ex + d)) for x, d in ((abs(x0), -0.03), (abs(x0), 0.05 * ponta + 0.02), ((abs(x0) + abs(meia)) / 2, 0.055 * ponta + 0.02), (abs(meia) - 0.02, 0.03 * ponta + 0.005), (abs(meia), -0.02), (abs(meia) - 0.012, -0.05), (abs(meia) - 0.05, -0.04))])
    p.aneis(linhas, cor, liso=True)


def fusquinha(p, cor, seed=0, ruina=0.0, falta=(), murcha=(), simples=False, calota='SteelGrayLight', faixa='EyeWhite', prancha=False):
    tinta = ferrugem(cor, seed, ruina)
    pinta = lambda i, k: tinta(-1.9 + i * 0.3, k) if callable(tinta) else tinta

    def anel(z, w, y0, y1, q=2.6, topo=0.0, n=18): return [(math.copysign(abs(math.cos(a)) ** (2 / q), math.cos(a)) * w * (1 - topo * max(0, math.sin(a))), (y0 + y1) / 2 + math.copysign(abs(math.sin(a)) ** (2 / q), math.sin(a)) * (y1 - y0) / 2, z) for a in [math.tau * (k + 0.5) / n for k in range(n)]]
    p.aneis([anel(*l) for l in ((-1.96, 0.28, 0.46, 0.64), (-1.86, 0.44, 0.34, 0.82), (-1.62, 0.54, 0.27, 0.98), (-1.3, 0.60, 0.25, 1.05), (-0.9, 0.64, 0.24, 1.02), (0, 0.665, 0.24, 0.98), (0.7, 0.645, 0.24, 0.97), (1.05, 0.58, 0.26, 0.955), (1.4, 0.47, 0.3, 0.9), (1.68, 0.33, 0.35, 0.8), (1.86, 0.18, 0.42, 0.66), (1.9, 0.08, 0.48, 0.58))], pinta, liso=True)
    y0 = 0.96
    A = [(-0.61, y0, -1.18), (0.61, y0, -1.18), (0.60, y0, 0.84), (-0.60, y0, 0.84)]
    n = 7
    teto = []
    perfilT = [(-1.42, 0.9, 0.46), (-1.28, 1.08, 0.50), (-1.05, 1.28, 0.52), (-0.72, 1.44, 0.535), (-0.3, 1.52, 0.54), (0.12, 1.5, 0.53), (0.42, 1.4, 0.51), (0.5, 1.36, 0.5)]
    for z, y, w in perfilT: teto.append([(u * w * (1.0 if abs(u) < 1 else 1.06), y - (0.075 if abs(u) == 1 else 0.03 if abs(u) > 0.7 else 0.0) - 0.02 * u * u, z) for u in (-1, -0.8, -0.4, 0, 0.4, 0.8, 1)])
    pele(p, teto, lambda i, k: pinta(i, k + 2), 0.035)
    for s in (-1, 1):
        ripa(p, (s * 0.61, 0.94, 0.84), (s * 0.525, 1.35, 0.5), 0.05, 0.05, cor, 0.012)
        ripa(p, (s * 0.645, 0.94, -0.3), (s * 0.56, 1.45, -0.32), 0.03, 0.075, cor, 0.01)
        pele(p, [[(s * w * 1.05, y - 0.07, z), (s * (w * 0.42 + b * 0.6), y * 0.45 + 0.5, z), (s * b, 0.86, z)] for (z, y, w), b in zip(((-1.42, 0.98, 0.46), (-1.28, 1.08, 0.50), (-1.05, 1.28, 0.52), (-0.84, 1.40, 0.53)), (0.52, 0.565, 0.60, 0.625))][::s], cor, 0.03)
        tubo(p, [(s * 0.655, 0.955, -1.0), (s * 0.67, 0.955, -0.3), (s * 0.635, 0.955, 0.84)], 0.014, 'SteelGrayLight', 5)
        if not ruina > 0.25:
            for pts in ([(s * 0.625, 0.955, -0.26), (s * 0.61, 0.955, 0.8), (s * 0.535, 1.34, 0.46), (s * 0.55, 1.42, -0.28)], [(s * 0.61, 0.955, -0.97), (s * 0.63, 0.955, -0.35), (s * 0.55, 1.42, -0.36), (s * 0.545, 1.33, -0.86)]):
                for q in (pts[:3], [pts[0], pts[2], pts[3]]): p.v.face(q, 'Glass', both=True)
        paralama(p, s, 0.5, 0.82, 1.2, 0.31, 0.36, cor if seed % 2 == 0 or not ruina else 'Rust', -28, 205, (1.12, 1.0))
        paralama(p, s, 0.5, 0.82, -1.22, 0.31, 0.36, cor, -20, 212, (1.0, 1.16))
        macio(p, s * 0.60, 0.24, -0.86, s * 0.80, 0.29, 0.82, 'ClothBlack', 0.03, 0.014, 2, 1), tubo(p, [(s * 0.805, 0.27, -0.86), (s * 0.805, 0.27, 0.82)], 0.011, 'SteelGrayLight', 5)
        farolRedondo(p, s * 0.63, 0.64, 1.555, 0.095, 1, 'Flash', quebrado=ruina > 0 and s < 0)
        tor(p, [(0.1, -0.2), (0.115, -0.05), (0.118, 0.0)], cor, 16, (s * 0.63, 0.64, 1.50), 'z')
        tor(p, [(0.035, 0), (0.05, 0.01), (0.042, 0.05), (0.015, 0.065)], 'JumpOrange', 10, (s * 0.64, 0.74, 1.3))
        tor(p, [(0.075, 0.03), (0.078, -0.01), (0.05, -0.035), (0.01, -0.04)], 'ClothRed', 14, (s * 0.64, 0.62, -1.63), 'z', em='k'), tor(p, [(0.084, 0.04), (0.086, 0.0)], 'SteelGrayLight', 14, (s * 0.64, 0.62, -1.625), 'z', tampas=(True, False))
        for z in (-0.28, 0.72): tubo(p, [(s * (0.664 - 0.02 * (z > 0) + 0.002), y, z) for y in (0.36, 0.6, 0.9)], 0.0055, 'ClothBlack', 4, em='d')
        tubo(p, [(s * 0.655, 0.84, -0.2), (s * 0.695, 0.842, -0.18), (s * 0.695, 0.842, -0.05), (s * 0.655, 0.84, -0.03)], 0.011, 'SteelGrayLight', 6)
        tubo(p, [(s * 0.62, 0.98, 0.72), (s * 0.76, 1.04, 0.7)], 0.01, 'SteelGrayLight', 5), tor(p, [(0.055, -0.012), (0.058, 0.0), (0.03, 0.02)], 'SteelGrayLight', 14, (s * 0.8, 1.06, 0.7), 'z')
        tubo(p, [(s * 0.655, 0.72, -0.86), (s * 0.672, 0.72, 0.0), (s * 0.64, 0.72, 0.84)], 0.009, 'SteelGrayLight', 5)
    rodas(p, (-1.22, 1.2), 0.70, 0.31, 0.17, calota if not ruina else 'SteelGrayDark', faixa if not ruina else None, falta, murcha, 'calota' if not ruina else 'aro')
    ripa(p, (-0.54, 1.36, 0.5), (0.54, 1.36, 0.5), 0.05, 0.04, cor, 0.01), tubo(p, [(-0.6, 0.955, 0.85), (0, 0.985, 0.95), (0.6, 0.955, 0.85)], 0.014, 'ClothBlack', 5)
    p.k.face([(x * 0.98, y + 0.045, z) for x, y, z in ((-0.6, y0, -1.1), (-0.6, y0, 0.84), (0.6, y0, 0.84), (0.6, y0, -1.1))], 'ClothBlack')
    if not ruina > 0.25:
        p.v.face([(-0.58, 0.96, 0.85), (0.58, 0.96, 0.85), (0.505, 1.34, 0.51), (-0.505, 1.34, 0.51)], 'Glass', both=True)
        for s in (-1, 1): ripa(p, (s * 0.3, 0.985, 0.85), (s * 0.3 - 0.2, 1.2, 0.665), 0.011, 0.01, 'ClothBlack', 0, 'd')
    oval = [(math.cos(math.tau * k / 16) * 0.27, math.sin(math.tau * k / 16) * 0.115) for k in range(16)]
    with p.frame(0, 1.225, -1.13, 180, -46.5):
        p.prisma(oval, 'z', -0.02, 0.012, 'VisorGlass'), tubo(p, [(x, y, 0.012) for x, y in oval], 0.014, 'SteelGrayLight', 6, fechado=True)
    for q in range(6):
        with p.frame(-0.2 + q * 0.08, 0.985, -1.5, 0, 14): cx(p, -0.012, 0.0, -0.1, 0.012, 0.018, 0.12, 'ClothBlack', 0)
    tubo(p, [(-0.36, 0.5, -1.93), (-0.4, 0.75, -1.84), (-0.3, 0.93, -1.68), (0.3, 0.93, -1.68), (0.4, 0.75, -1.84), (0.36, 0.5, -1.93)], 0.0055, 'ClothBlack', 4, 0.06, 2, em='d')
    tubo(p, [(0, 0.99 - 0.0, 1.0), (0, 0.935, 1.38), (0, 0.83, 1.66), (0, 0.69, 1.85)], 0.012, 'SteelGrayLight', 5)
    tor(p, [(0.05, 0.0), (0.045, 0.02), (0.01, 0.026)], 'SteelGrayLight', 14, (0, 0.62, 1.88), 'z')
    if not simples:
        bancos(p, 0.94, (-0.78, 0.02), ('PlasterCream', 'Leather')[seed % 2], None, 0.3, 0.32, 0.46)
        volante(p, 0.3, 1.06, 0.55, 0.17, 'EyeWhite')
        macio(p, -0.56, 0.95, 0.62, 0.56, 1.04, 0.8, cor, 0.04, 0.02, 2)
    choque(p, 1.94, 0.70, 0.40, 1, volta=0.38, apoio=0.2, braco=0.42), choque(p, -2.0, 0.70, 0.40, -1, volta=0.42, apoio=0.3, braco=0.42)
    placaCarro(p, 2.036, 0.4, 1, 'IL 0470'), placaCarro(p, -1.985, 0.57, -1, 'IL 0470')
    for x in (-0.16, 0.16): tubo(p, [(x, 0.27, -1.8), (x, 0.26, -2.08)], 0.022, 'SteelGrayLight', 8)
    if prancha:
        for z in (-0.85, 0.1):
            tubo(p, [(-0.52, 1.44, z), (-0.5, 1.6, z), (0.5, 1.6, z), (0.52, 1.44, z)], 0.013, 'SteelGrayLight', 6, 0.04)
        n, m = 14, 10
        p.aneis([[(math.cos(math.tau * s / m) * max(0.01, 0.23 * math.sin(math.pi * (0.06 + 0.9 * k / n)) ** 0.75), 1.65 + math.sin(math.tau * s / m) * 0.028 + 0.05 * (2 * k / n - 1) ** 4, -1.5 + 2.35 * k / n) for s in range(m)] for k in range(n + 1)], lambda k, s: ('ClothOrange', 'EyeWhite')[s in (2,) or k in (4, 6)], liso=True)
        for z in (-0.85, 0.1): tubo(p, [(-0.3, 1.6, z), (-0.23, 1.69, z), (0.23, 1.69, z), (0.3, 1.6, z)], 0.009, 'ClothBlack', 5, 0.03)


def kombinha(p, cor, claro_='EyeWhite', seed=0, cortina='ClothPink', bagagem=False):
    eixos, R, roda_ = (-1.22, 1.22), 0.37, 0.31
    controles = [(-2.1, 0.70, 0.86), (-2.06, 0.79, 0.93), (-1.9, 0.835, 0.98), (0.0, 0.86, 1.0), (1.6, 0.845, 0.99), (1.92, 0.80, 0.93), (2.06, 0.72, 0.82), (2.1, 0.62, 0.72)]
    casca = Lataria([(z, w, 1.9) for z, w, _ in controles], eixos, 0.25, R, roda_)

    def lado(z):
        w, e = entre(controles, z)
        y0 = casca.baixo(z)
        teto = 1.93 * (0.965 + 0.035 * min(1, e / 1.0)) - (1.0 - e) * 0.55
        lista = [(0.82, y0), (0.99, y0 + 0.05), (1.0, 0.72), (0.995, 1.06), (0.985, 1.15), (0.93, 1.6 - (1 - e) * 0.2), (0.84, teto - 0.13), (0.6, teto - 0.04), (0.0, teto)]
        saida, piso = [], y0
        for f, y in lista:
            piso = max(y, piso + 0.004) if saida else y
            saida.append((f * w, piso))
        return saida
    zs = casca.estacoes(8)
    linhas = []
    for z in zs:
        m = lado(z)
        linhas.append([(x, y, z) for x, y in m] + [(-x, y, z) for x, y in m[-2::-1]])
    n = len(linhas[0])
    p.aneis(linhas, lambda i, k: 'ClothBlack' if k == n - 1 else cor if k in (0, 1, 2, n - 2, n - 3, n - 4) else claro_, (False, False), liso=True)
    for z, vira in ((zs[0], 1), (zs[-1], -1)):
        m = lado(z)
        for k, (a, b) in enumerate(zip(m, m[1:])):
            pts = [(-a[0], a[1], z), (-b[0], b[1], z), (b[0], b[1], z), (a[0], a[1], z)] if b[0] > 0.001 else [(-a[0], a[1], z), (0, b[1], z), (a[0], a[1], z)]
            p.k.face(pts[::vira], cor if k < 3 else claro_)
    larg = lambda z, y: next((a[0] + (b[0] - a[0]) * (y - a[1]) / max(1e-6, b[1] - a[1]) for a, b in zip(lado(z), lado(z)[1:]) if a[1] <= y <= b[1]), 0.8)
    for s in (-1, 1):
        for e in eixos: tubo(p, [(s * (larg(e + R * math.cos(math.radians(a)), max(0.36, roda_ + R * math.sin(math.radians(a)) + 0.03)) + 0.002), roda_ + R * math.sin(math.radians(a)), e + R * math.cos(math.radians(a))) for a in range(0, 181, 18)], 0.017, cor, 5)
        tubo(p, [(s * (larg(z, 1.06) + 0.006), 1.06, z) for z in [-2.0 + 3.9 * k / 12 for k in range(13)]], 0.015, 'SteelGrayLight', 6)
        for a, b in ((-1.88, -1.2), (-1.1, -0.42), (-0.32, 0.36), (0.5, 1.02), (1.1, 1.62)):
            q = [(a + 0.03, 1.2), (b - 0.03, 1.2), (b - 0.03, 1.55), (a + 0.03, 1.55)]
            cantos = [(s * (larg(z, y) + 0.004), y, z) for z, y in q]
            p.k.face(cantos if s < 0 else cantos[::-1], 'VisorGlass')
            tubo(p, [(x + s * 0.002, y, z) for x, y, z in cantos], 0.014, 'SteelGrayLight', 6, fechado=True)
            if a < 0.4:
                for (u, v) in ((0.0, 0.26), (0.74, 1.0)):
                    faixa_ = [(a + 0.05 + (b - a - 0.1) * u, 1.22), (a + 0.05 + (b - a - 0.1) * v, 1.22), (a + 0.05 + (b - a - 0.1) * v, 1.53), (a + 0.05 + (b - a - 0.1) * u, 1.53)]
                    c = [(s * (larg(z, y) + 0.012), y, z) for z, y in faixa_]
                    p.k.face(c if s < 0 else c[::-1], cortina)
        for z in (-0.38, 0.43, 1.06): tubo(p, [(s * (larg(z, y) + 0.001), y, z) for y in (0.36, 0.72, 1.06, 1.6)], 0.0055, 'ClothBlack', 4, em='d')
        for z in (-0.3, 0.52): tubo(p, [(s * larg(z, 0.95), 0.95, z), (s * (larg(z, 0.95) + 0.03), 0.95, z + 0.02), (s * (larg(z, 0.95) + 0.03), 0.95, z + 0.13), (s * larg(z, 0.95), 0.95, z + 0.15)], 0.011, 'SteelGrayLight', 6)
        farolRedondo(p, s * 0.5, 0.78, 2.065, 0.105, 1, 'Flash')
        macio(p, s * 0.5 - 0.055, 0.98, 2.0, s * 0.5 + 0.055, 1.03, 2.075, 'JumpOrange', 0.02, 0.01, 2, 1, eixo='z')
        macio(p, s * 0.62 - 0.055, 0.7, -2.12, s * 0.62 + 0.055, 0.92, -2.04, 'ClothRed', 0.05, 0.015, 3, 2, eixo='z')
        tubo(p, [(s * 0.80, 1.18, 1.7), (s * 0.98, 1.24, 1.76)], 0.011, 'SteelGrayLight', 5), macio(p, s * 0.95 - 0.04, 1.2, 1.74, s * 0.95 + 0.04, 1.36, 1.77, 'SteelGrayLight', 0.035, 0.01, 3, 1, eixo='z')
    for s in (-1, 1):
        q = [(s * 0.025, 1.2, 2.105), (s * 0.565, 1.2, 2.105), (s * 0.5, 1.53, 2.105), (s * 0.025, 1.56, 2.105)]
        p.k.face(q if s > 0 else q[::-1], 'VisorGlass'), tubo(p, q, 0.014, 'SteelGrayLight', 6, fechado=True)
        ripa(p, (s * 0.34, 1.2, 2.116), (s * 0.34 - 0.18, 1.43, 2.114), 0.012, 0.01, 'ClothBlack', 0, 'd')
    v = [(-0.6, 1.09), (-0.28, 0.76), (0.0, 0.54), (0.28, 0.76), (0.6, 1.09)]
    pele(p, [[(x, y, 2.107) for x, y in ((u * 0.98, w_), (u * 0.98, 1.12))] for u, w_ in v][::-1], claro_, 0.012)
    tubo(p, [(u * 0.98, w_, 2.11) for u, w_ in v], 0.013, 'SteelGrayLight', 6)
    tor(p, [(0.14, 2.09), (0.14, 2.125), (0.12, 2.13)], 'SteelGrayLight', 22, (0, 0.92, 0), 'z', tampas=(True, False)), tor(p, [(0.12, 2.1), (0.12, 2.122)], cor, 22, (0, 0.92, 0), 'z')
    p.prisma([(math.sin(math.tau * k / 10) * (0.09 if k % 2 == 0 else 0.04), 0.92 + math.cos(math.tau * k / 10) * (0.09 if k % 2 == 0 else 0.04)) for k in range(10)], 'z', 2.12, 2.132, 'SteelGrayLight')
    q = [(0.5, 1.2, -2.104), (-0.5, 1.2, -2.104), (-0.46, 1.56, -2.104), (0.46, 1.56, -2.104)]
    p.k.face(q, 'VisorGlass'), tubo(p, q, 0.014, 'SteelGrayLight', 6, fechado=True)
    for k in range(5): cx(p, -0.3, 0.98 + k * 0.022, -2.112, 0.3, 0.99 + k * 0.022, -2.09, 'ClothBlack', 0)
    tubo(p, [(-0.4, 0.95, -2.1), (-0.4, 0.5, -2.09), (0.4, 0.5, -2.09), (0.4, 0.95, -2.1)], 0.0055, 'ClothBlack', 4, 0.05, 2, em='d')
    rodas(p, eixos, 0.74, roda_, 0.19, 'SteelGrayLight', 'EyeWhite')
    choque(p, 2.13, 0.80, 0.42, 1, 'EyeWhite', 0.06), choque(p, -2.13, 0.80, 0.42, -1, 'EyeWhite', 0.06)
    placaCarro(p, 2.235, 0.42, 1, 'SB 1974'), placaCarro(p, -2.112, 0.72, -1, 'SB 1974')
    if bagagem:
        for s in (-1, 1):
            tubo(p, [(s * 0.55, 2.02, -1.5), (s * 0.55, 2.02, 0.7)], 0.014, 'SteelGrayLight', 6)
            for z in (-1.35, -0.4, 0.55): tubo(p, [(s * 0.55, 2.02, z), (s * 0.62, 1.84, z)], 0.013, 'SteelGrayLight', 6)
        for k in range(8): cx(p, -0.56, 1.985, -1.48 + k * 0.3, 0.56, 2.005, -1.36 + k * 0.3, 'WoodLight', 0)


def amassa(p, faz, y, h, seed, giro=0.0, dx=0.0, dz=0.0):
    antes = {t: len(getattr(p, t).bm.verts) for t in 'kdgvc'}
    faz()
    for t in 'kdgvc':
        bm = getattr(p, t).bm
        novos = list(bm.verts)[antes[t]:]
        if t == 'v':
            for f in [f for f in bm.faces if any(v in set(novos) for v in f.verts)]: bm.faces.remove(f)
            continue
        c, s = math.cos(math.radians(giro)), math.sin(math.radians(giro))
        for v in novos:
            q = v.co.copy()
            alto = min(1.0, max(0.0, q.y / 1.5))
            forca = 0.07 * (0.4 + alto)
            a = ruidoCarro.noise(Vector((q.x * 2.3 + seed * 5, q.y * 1.7, q.z * 2.1)))
            b = ruidoCarro.noise(Vector((q.x * 1.9, q.y * 2.3 + seed * 3, q.z * 2.6 + 9)))
            yy = h * (0.72 * min(1, alto / 0.62) + 0.28 * max(0, alto - 0.62) / 0.38)
            q = Vector((q.x * 1.03 + a * forca, min(h, max(0.0, yy + b * 0.05 * (0.2 + alto) * (alto > 0.1))), q.z * 0.97 + b * forca))
            v.co = Vector((q.x * c + q.z * s + dx, q.y + y, -q.x * s + q.z * c + dz))
