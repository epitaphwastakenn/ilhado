from OFICINA_acervo_cidade_kit import *


def voltasDe(r): return 5 if r < 0.012 else 6 if r < 0.022 else 8 if r < 0.05 else 12 if r < 0.13 else 16 if r < 0.4 else 20


class Fina(Objeto):
    def bloco(self, *a, **op): ZM_molde.Peca.bloco(self, *a, **op)

    def caixa(self, *a, **op): ZM_molde.Peca.caixa(self, *a, **op)

    def barra(self, *a, **op): ZM_molde.Peca.barra(self, *a, **op)

    def cano(self, pts, r, cor, lados=None, *resto, **op): return ZM_molde.Peca.cano(self, pts, r, cor, lados or voltasDe(max(r) if hasattr(r, '__len__') else r), *resto, **op)

    def torno(self, perfil, cor, lados=None, *resto, **op): return ZM_molde.Peca.torno(self, perfil, cor, lados or voltasDe(max(q[0] for q in perfil)), *resto, **op)


def refaz(nome, w, d, h, texto='', **op): return cid(nome, w, d, h, texto, classe=Fina, **op)


def ordena(a, c): return (a, c) if a < c else (c, a)


def paraf(p, x, y, z, r=0.009, cor=inox, eixo='z', s=1, em='d', lados=6): p.torno([(r, -0.002 * s), (r * 0.85, r * 0.7 * s)], cor, lados, (x, y, z), eixo, (False, True), em=em, liso=False)


def parafs(p, pontos, r=0.009, cor=inox, eixo='z', s=1, em='d'):
    for q in pontos: paraf(p, *q, r, cor, eixo, s, em)


def quatro(x, y, z, a, b, eixo='z'):
    for s in (-1, 1):
        for t in (-1, 1): yield (x + s * a, y + t * b, z) if eixo == 'z' else (x, y + t * b, z + s * a) if eixo == 'x' else (x + s * a, y, z + t * b)


def placaFina(p, txt, x, y, z, w, h, fundo='EyeWhite', letra='ClothNavy', borda=None, esp=0.014, fator=0.5, em='k', letras='d', parafuso=True, r=0.02):
    laje(p, x, y, z, w, esp, h, min(r, h * 0.3), borda or fundo, min(0.004, esp * 0.3), 2, em, 'z', False)
    frente = z + esp
    if borda:
        m = min(w, h) * 0.07
        laje(p, x, y, frente - 0.002, w - m * 2, 0.005, h - m * 2, min(r, h * 0.3), fundo, 0.001, 2, em, 'z', False)
        frente += 0.003
    linhas = txt.split('|')
    passo = h * 0.8 / len(linhas)
    for q, t in enumerate(linhas): p.texto(t, (x, y + (len(linhas) - 1) * passo / 2 - q * passo, frente + 0.002), min(h * fator, passo * 0.72), letra, em=letras, largura=w * (0.72 if parafuso else 0.82))
    if parafuso:
        for s in (-1, 1): paraf(p, x + s * w * 0.44, y, frente, min(0.012, h * 0.05), inox)


def venezianas(p, x0, x1, y0, y1, z, n, cor, funda='CharLens', em='d'):
    p.bloco(x0, y0, z - 0.004, x1, y1, z + 0.0035, funda, em=em)
    passo = (y1 - y0) / n
    for q in range(n): p.prisma([(z - 0.002, y0 + (q + 0.95) * passo), (z + 0.011, y0 + (q + 0.42) * passo), (z + 0.011, y0 + (q + 0.3) * passo), (z - 0.002, y0 + (q + 0.45) * passo)], 'x', x0 - 0.004, x1 + 0.004, cor, em=em)


def dobradica(p, x, y, z, cor=inox, h=0.07, r=0.009, em='d'): p.torno([(r, -h / 2), (r, h / 2)], cor, 6, (x, y, z), em=em)


def puxador(p, x, y, z, comp, cor=inox, vertical=False, r=0.007, sai=0.03, em='k'):
    a, c = ((x, y - comp / 2), (x, y + comp / 2)) if vertical else ((x - comp / 2, y), (x + comp / 2, y))
    p.cano([(*a, z - 0.003), (*a, z + sai), (*c, z + sai), (*c, z - 0.003)], r, cor, 6, 0.014, em=em)
    for q in (a, c): p.torno([(r * 1.9, -0.002), (r * 1.6, 0.005)], cor, 8, (*q, z), 'z', (False, True), em='d')


def etiqueta(p, x, y, z, w=0.09, h=0.045, papel='Paper', risco=True, moldura=inox):
    p.bloco(x - w / 2, y - h / 2, z - 0.002, x + w / 2, y + h / 2, z + 0.004, moldura, em='d')
    p.bloco(x - w / 2 + 0.006, y - h / 2 + 0.006, z + 0.002, x + w / 2 - 0.006, y + h / 2 - 0.006, z + 0.0058, papel, em='d')
    if risco:
        for q, f in ((0.55, 0.62), (0.3, 0.42)): p.bloco(x - w * 0.36, y - h / 2 + h * q, z + 0.0055, x - w * 0.36 + w * 0.72 * f, y - h / 2 + h * q + h * 0.09, z + 0.0072, 'StoneDust', em='d')


def telaFina(p, x0, x1, y0, y1, z=0.0, passo=0.13, r=0.0065, cor='MetalLight', em='k'):
    w, h = x1 - x0, y1 - y0
    for s in (-1, 1):
        t = -h + passo / 2
        while t < w:
            a, c = max(0.0, t), min(w, t + h)
            if c - a > 0.02: p.cano([(x0 + u if s > 0 else x1 - u, y0 + u - t, z + s * r * 0.8) for u in (a, c)], r, cor, 3, tampas=(False, False), liso=False, em=em)
            t += passo


def farpado(p, x0, x1, y, z=0.0, n=12, cor='MetalLight', r=0.005, em='d'):
    p.cano([(x0, y, z), (x1, y, z)], r, cor, 4, em=em)
    for q in range(n):
        x = x0 + (x1 - x0) * (q + 0.5) / n
        p.barra((x - 0.018, y - 0.024, z - 0.014), (x + 0.018, y + 0.024, z + 0.014), 0.006, 0.006, cor, em=em)


def oval(w, h, z, n=14, giro=0.5, e=2.4): return [(math.copysign(abs(math.cos(a)) ** (2 / e), math.cos(a)) * w / 2, math.copysign(abs(math.sin(a)) ** (2 / e), math.sin(a)) * h / 2, z) for a in [math.tau * (q + giro) / n for q in range(n)]]


def rodado(p, x, y, z, r, w, calota=inox, eixo='x', furos=5, lado=1, em='k', aro=0.62):
    p.torno([(r * aro, -w / 2), (r * 0.93, -w / 2), (r, -w * 0.3), (r, w * 0.3), (r * 0.93, w / 2), (r * aro, w / 2), (r * aro * 0.94, w * 0.36), (r * aro * 0.94, -w * 0.36), (r * aro, -w / 2)], 'Rubber', 18 if r > 0.2 else 14, (x, y, z), eixo, (False, False), em=em)
    p.torno([(r * aro * 0.99, -w * 0.38), (r * aro * 0.99, w * 0.4), (r * aro * 0.86, w * 0.42), (r * aro * 0.72, w * 0.18), (r * 0.24, w * 0.24), (r * 0.2, w * 0.4), (r * 0.08, w * 0.43)] if lado > 0 else [(r * aro * 0.99, w * 0.38), (r * aro * 0.99, -w * 0.4), (r * aro * 0.86, -w * 0.42), (r * aro * 0.72, -w * 0.18), (r * 0.24, -w * 0.24), (r * 0.2, -w * 0.4), (r * 0.08, -w * 0.43)], calota, 16 if r > 0.2 else 12, (x, y, z), eixo, em=em)
    if furos and eixo == 'x':
        for q in range(furos):
            a = math.tau * q / furos
            paraf(p, x + lado * w * 0.215, y + math.cos(a) * r * 0.36, z + math.sin(a) * r * 0.36, r * 0.05, 'SteelGrayDark', 'x', lado)


def manometro(p, x, y, z, r=0.07, ang=40, fundo='EyeWhite', aro='SteelGrayDark', ponteiro='HullRed', em='k'):
    p.torno([(r * 1.15, -0.004), (r * 1.18, 0.018), (r * 1.05, 0.026), (r * 0.98, 0.016)], aro, 14, (x, y, z), 'z', (False, False), em=em)
    p.torno([(r * 1.02, 0.008), (r * 1.0, 0.012)], fundo, 14, (x, y, z), 'z', (False, True), em=em)
    for q in range(7):
        a = math.radians(-120 + q * 40)
        p.barra((x + math.sin(a) * r * 0.7, y + math.cos(a) * r * 0.7, z + 0.013), (x + math.sin(a) * r * 0.88, y + math.cos(a) * r * 0.88, z + 0.013), r * 0.05, 0.002, 'ClothBlack', em='d')
    a = math.radians(ang)
    p.barra((x - math.sin(a) * r * 0.18, y - math.cos(a) * r * 0.18, z + 0.0155), (x + math.sin(a) * r * 0.75, y + math.cos(a) * r * 0.75, z + 0.0155), r * 0.07, 0.003, ponteiro, em='d')
    p.torno([(r * 0.09, 0.01), (r * 0.07, 0.02)], aro, 6, (x, y, z), 'z', (False, True), em='d')


def cordao(p, pts, r, cor='Rope', em='k', curva=0.0, lados=6): p.cano(pts, r, cor, lados, curva, em=em)


def argolaCano(p, c, r, grosso, cor, eixo='y', n=16, lados=6, em='k'):
    m = {'y': lambda u, v: (c[0] + u, c[1], c[2] + v), 'z': lambda u, v: (c[0] + u, c[1] + v, c[2]), 'x': lambda u, v: (c[0], c[1] + u, c[2] + v)}[eixo]
    p.cano([m(math.cos(math.tau * q / n) * r, math.sin(math.tau * q / n) * r) for q in range(n)], grosso, cor, lados, fechado=True, em=em)


def tubosGrade(p, x0, x1, y0, y1, z0, z1, r, cor, em='k'):
    for x in (x0, x1):
        for z in (z0, z1): p.cano([(x, y0, z), (x, y1, z)], r, cor, em=em)


def chapaR(p, *a, **op): return laje(p, *a, **op)


def onda(n, passo, fundo, u0): return [(u0 + (q // 4 + (0.0, 0.18, 0.5, 0.68)[q % 4]) * passo, 0.0 if q % 4 in (0, 3) else fundo) for q in range(n * 4 + 1)]


def despeja(b, p, fora=True): poeMolde(b, guardaMolde(p), fora)


def cacos(p, rng, lista, em='k'):
    for x, y, z, s, cor in lista:
        n = rng.choice((5, 6))
        base = [(math.cos(math.tau * q / n + 0.3) * s * rng.uniform(0.75, 1.15), math.sin(math.tau * q / n + 0.3) * s * rng.uniform(0.6, 0.95)) for q in range(n)]
        with p.frame(x, y, z, rng.uniform(0, 360), rng.uniform(-28, 28), rng.uniform(-20, 20)): p.aneis([[(u * 0.9, -s * 0.35, v * 0.9) for u, v in base], [(u, 0, v) for u, v in base], [(u * 0.72, s * 0.42, v * 0.7) for u, v in base]], cor, em=em)


def antenaEspinha(p, y, z0, z1, n, w0, w1, cor, em='k'):
    p.cano([(0, y, z0), (0, y, z1)], 0.013, cor, 8, em=em)
    for q in range(n):
        t = q / (n - 1)
        z, w = z0 + 0.04 + (z1 - z0 - 0.08) * t, w0 + (w1 - w0) * t
        if q == 1:
            argola = [(w, y + 0.016, z), (w + 0.02, y + 0.04, z), (w, y + 0.064, z), (-w, y + 0.064, z), (-w - 0.02, y + 0.04, z), (-w, y + 0.016, z)]
            p.cano(argola, 0.007, cor, 5, fechado=True, em=em)
            p.bloco(-0.035, y - 0.03, z - 0.03, 0.035, y + 0.022, z + 0.03, 'Rubber', 0.006)
        else:
            p.cano([(-w, y + 0.016, z), (w, y + 0.016, z)], 0.0065, cor, 5, em=em)
            p.bloco(-0.018, y - 0.004, z - 0.014, 0.018, y + 0.026, z + 0.014, 'SteelGrayDark', em='d')


def lateralArcos(z0, z1, y0, arcos, topo, n=9):
    pts = [(z0, y0)]
    for zc, yc, r in arcos:
        a0 = math.asin(max(-1, min(1, (y0 - yc) / r)))
        for q in range(n + 1):
            a = math.pi - a0 - (math.pi - 2 * a0) * q / n
            pts.append((zc + math.cos(a) * r, yc + math.sin(a) * r))
    return pts + [(z1, y0)] + topo


def carroceria(p, pol, w, cor, e=0.03):
    cu, cv = sum(q[0] for q in pol) / len(pol), sum(q[1] for q in pol) / len(pol)
    n = len(pol)
    dentro = []
    for q in range(n):
        a, b, c = Vector((*pol[q - 1], 0)), Vector((*pol[q], 0)), Vector((*pol[(q + 1) % n], 0))
        u, v = (b - a).normalized(), (c - b).normalized()
        m = Vector((-(u.y + v.y), u.x + v.x, 0))
        m = m.normalized() * e / max(0.5, m.normalized().dot(Vector((-u.y, u.x, 0)))) if m.length > 1e-6 else Vector((-u.y, u.x, 0)) * e
        dentro.append((b.x + m.x, b.y + m.y))
    p.aneis([[(x, v, u) for u, v in q] for x, q in ((-w, dentro), (-w + e, pol), (w - e, pol), (w, dentro))], cor)


def arcoRoda(p, x, y, z, r, lado, cor, sai=0.045):
    arco = lambda rr, dx: [(x + lado * dx, y + math.sin(math.radians(-14 + 208 * k / 12)) * rr, z + math.cos(math.radians(-14 + 208 * k / 12)) * rr) for k in range(13)]
    p.folha([arco(r, sai), arco(r + 0.055, sai * 0.7), arco(r + 0.075, -0.01)] if lado > 0 else [arco(r + 0.075, -0.01), arco(r + 0.055, sai * 0.7), arco(r, sai)], cor, 0.012)


def vidroLado(p, x, pts, lado, borda='Rubber', vidro='CharLens', e=0.03):
    cz, cy = sum(q[0] for q in pts) / len(pts), sum(q[1] for q in pts) / len(pts)
    raio = max(math.hypot(u - cz, v - cy) for u, v in pts)
    menor = [(cz + (u - cz) * (1 - e / raio), cy + (v - cy) * (1 - e / raio)) for u, v in pts]
    p.prisma(pts, 'x', x - lado * 0.01, x + lado * 0.01, borda)
    p.prisma(menor, 'x', x, x + lado * 0.0165, vidro)


def farol(p, x, y, z, r=0.1, s=1, lente='Flash', aro='SteelGrayLight', em='g'):
    p.torno([(r * 1.12, -0.03 * s), (r * 1.16, 0.012 * s), (r * 1.02, 0.03 * s), (r * 0.94, 0.012 * s)], aro, 16, (x, y, z), 'z')
    p.torno([(r * 0.97, 0.01 * s), (r * 0.8, 0.026 * s), (r * 0.3, 0.036 * s)], lente, 16, (x, y, z), 'z', em=em)


def retrovisor(p, x, y, z, lado, h=0.26, cor='Rubber'):
    p.cano([(x, y - 0.06, z), (x + lado * 0.16, y - 0.02, z + 0.03), (x + lado * 0.2, y + 0.02, z + 0.03)], 0.012, 'SteelGrayDark', 6, 0.03)
    chapaR(p, x + lado * 0.2, y + h * 0.4, z + 0.01, 0.17, 0.045, h, 0.03, cor, 0.01, 2, eixo='z')
    p.bloco(x + lado * 0.2 - 0.068, y + h * 0.4 - h * 0.41, z + 0.004, x + lado * 0.2 + 0.068, y + h * 0.4 + h * 0.41, z + 0.011, 'VisorShine', em='d')


def lencolDobras(p, x0, x1, z0, z1, y, cor, seed=1, dobra=0.012, esp=0.012, cai=0.0, n=12, m=7, em='k'):
    rng = random.Random(seed)
    f = [rng.uniform(0, 6) for _ in range(4)]
    alto = lambda u, v: y + dobra * (math.sin(u * 13 + f[0] + v * 4) * 0.5 + math.sin(v * 11 + f[1] - u * 5) * 0.5 + 1)
    linhas = []
    for q in range(n + 1):
        u = q / n
        linha = []
        for k in range(m + 1):
            v = k / m
            linha.append((x0 + (x1 - x0) * u + math.sin(v * 9 + f[2]) * 0.008, alto(u, v), z0 + (z1 - z0) * v))
        if cai: linha.append((linha[-1][0], y - cai * (0.85 + 0.15 * math.sin(u * 17 + f[3])), z1 + 0.012 + 0.012 * math.sin(u * 23 + f[3])))
        linhas.append(linha)
    p.folha(linhas[::-1], cor, esp, em=em)


def cabecaRefletor(p, x, y, z, incl=30, w=0.46, h=0.36):
    p.cano([(x - w / 2 - 0.02, y + 0.02, z), (x - w / 2 - 0.02, y - 0.2, z - 0.02), (x + w / 2 + 0.02, y - 0.2, z - 0.02), (x + w / 2 + 0.02, y + 0.02, z)], 0.016, 'SteelGrayLight', 6, 0.05)
    with p.frame(x, y, z, 0, incl):
        q4 = lambda a, c, t: [(u, v, t) for u, v in redondo(a, c, 0.03, 2)]
        p.aneis([q4(w * 0.62, h * 0.6, -0.17), q4(w * 0.68, h * 0.68, -0.14), q4(w * 0.96, h * 0.96, 0.05), q4(w, h, 0.07), q4(w, h, 0.115), q4(w * 0.93, h * 0.91, 0.12), q4(w * 0.9, h * 0.88, 0.09)], 'SteelGrayDark', (True, False))
        p.aneis([q4(w * 0.91, h * 0.89, 0.088), q4(w * 0.88, h * 0.86, 0.104)], 'Flash', em='g')
        for q in range(6): p.bloco(-w * 0.27 + q * w * 0.108 - 0.005, -h * 0.28, -0.215, -w * 0.27 + q * w * 0.108 + 0.005, h * 0.28, -0.12, 'LeadGray', em='d')
        p.prisma([(0.085, h / 2 - 0.004), (0.22, h / 2 - 0.03), (0.22, h / 2 - 0.018), (0.085, h / 2 + 0.01)], 'x', -w / 2, w / 2, 'SteelGrayDark')
        for s in (-1, 1): p.torno([(0.035, s * (w / 2 - 0.04)), (0.035, s * (w / 2 + 0.03)), (0.022, s * (w / 2 + 0.045))], 'SteelGrayLight', 10, (0, 0, 0), 'x', em='d')


def folhaConteiner(p, d, cor, escura):
    p.bloco(*ordena(d * 0.01, d * 1.1)[:1], 0.15, -0.028, ordena(d * 0.01, d * 1.1)[1], 2.43, 0.018, cor, 0.006)
    p.bloco(*ordena(d * 0.0, d * 1.115)[:1], 0.14, -0.034, ordena(d * 0.0, d * 1.115)[1], 2.44, -0.022, 'Rubber')
    p.bloco(*ordena(d * 0.03, d * 1.08)[:1], 0.17, -0.044, ordena(d * 0.03, d * 1.08)[1], 2.41, -0.03, escura, 0.006)
    for y in (0.34, 0.78, 1.22, 1.66, 2.1): chapaR(p, d * 0.555, y + 0.08, 0.015, 0.98, 0.014, 0.24, 0.03, cor, 0.008, 1, eixo='z', liso=False)
    for x in (0.3, 0.8):
        p.cano([(d * x, 0.1, 0.055), (d * x, 2.49, 0.055)], 0.017, 'SteelGrayLight', 8)
        for y in (0.2, 0.92, 1.75, 2.36): p.bloco(d * x - 0.045, y, 0.012, d * x + 0.045, y + 0.055, 0.078, escura, 0.006)
        for y in (0.1, 2.46): p.bloco(d * x - 0.03, y - 0.025, 0.02, d * x + 0.03, y + 0.035, 0.08, 'SteelGrayDark', 0.006)
        p.barra((d * x, 1.12 + 0.12 * (x > 0.5), 0.075), (d * (x + (0.24 if x < 0.5 else -0.24)), 1.1 + 0.12 * (x > 0.5), 0.08), 0.014, 0.04, 'SteelGrayLight', em='d')
    for y in (0.35, 0.95, 1.65, 2.25): p.bloco(*ordena(d * 1.02, d * 1.138)[:1], y, -0.018, ordena(d * 1.02, d * 1.138)[1], y + 0.09, 0.034, escura, 0.006)


def conteinerCaixa(p, cor, marca, aberto=False, numero=0):
    L, W, h = 3.03, 1.22, 2.59
    escura = {'HullRed': 'BossReserved04', 'BossReserved07': 'BossReserved02', 'TrinitMid': 'TrinitDark', 'JumpOrange': 'HullRed', 'LabTeal': 'VerdigrisDark', 'Rust': 'CharLeatherDark'}.get(cor, 'SteelGrayDark')
    for x in (-1, 1):
        for z in (-1, 1):
            a, c = ordena(x * L, x * (L - 0.15)), ordena(z * W, z * (W - 0.12))
            p.bloco(a[0], 0.11, c[0], a[1], h - 0.11, c[1], cor, 0.01)
            for y in (0, h - 0.12):
                p.bloco(ordena(x * (L + 0.004), x * (L - 0.18))[0], y, ordena(z * (W + 0.004), z * (W - 0.16))[0], ordena(x * (L + 0.004), x * (L - 0.18))[1], y + 0.12, ordena(z * (W + 0.004), z * (W - 0.16))[1], escura, 0.012)
                for eixo, q in (('z', (x * (L - 0.09), y + 0.06, z * (W + 0.0035))), ('x', (x * (L + 0.0035), y + 0.06, z * (W - 0.08)))): p.torno([(0.034, 0), (0.03, 0.002 * (z if eixo == 'z' else x))], 'CharLens', 8, q, eixo, (False, True), em='d')
    for z in (-1, 1):
        c = ordena(z * W, z * (W - 0.09))
        p.bloco(-L + 0.17, 0.01, c[0], L - 0.17, 0.172, c[1], cor, 0.008)
        p.bloco(-L + 0.17, h - 0.1, c[0], L - 0.17, h - 0.01, c[1], cor, 0.008)
        for x in (-0.95, 0.95): p.bloco(x - 0.18, 0.025, ordena(z * (W + 0.002), z * (W - 0.02))[0], x + 0.18, 0.125, ordena(z * (W + 0.002), z * (W - 0.02))[1], 'CharLens', em='d')
        n = 20
        pts = onda(n, (2 * L - 0.28) / n, 0.045, -L + 0.14)
        linhas = [[(x, y, z * (W - 0.012 - f)) for x, f in pts] for y in (0.167, h - 0.095)]
        p.folha(linhas if z < 0 else linhas[::-1], cor, 0.012, avesso=escura if aberto else cor, liso=False)
        with p.frame(0, 0, 0, 0 if z > 0 else 180):
            chapaR(p, -0.35, 1.72, W - 0.055, 3.5, 0.052, 0.72, 0.03, cor, 0.006, 1, eixo='z', liso=False)
            p.texto(marca, (-0.35, 1.72, W + 0.0005), 0.42, 'EyeWhite', largura=2.95)
            chapaR(p, 2.28, 2.08, W - 0.055, 0.98, 0.052, 0.3, 0.02, cor, 0.006, 1, 'd', 'z', False)
            p.texto('ILHU %d' % (204518 + numero * 7331), (2.28, 2.08, W + 0.0005), 0.1, 'EyeWhite', em='d', largura=0.8)
    pts = onda(9, (2 * W - 0.22) / 9, 0.045, -W + 0.11)
    p.folha([[(-L + 0.03 + f, y, x) for x, f in pts] for y in (0.1, h - 0.06)][::1], cor, 0.012, avesso=cor, liso=False)
    p.bloco(-L, 0.01, -W + 0.15, -L + 0.1, 0.16, W - 0.15, cor, 0.008)
    p.bloco(-L, h - 0.1, -W + 0.15, -L + 0.1, h - 0.01, W - 0.15, cor, 0.008)
    pts = onda(16, (2 * L - 0.1) / 16, 0.018, -L + 0.05)
    p.folha([[(x, h - 0.012 - f, z) for x, f in pts] for z in (W - 0.06, -W + 0.06)][::-1], cor, 0.012, avesso=escura if aberto else cor, liso=False)
    p.bloco(-L + 0.05, 0.07, -W + 0.08, L - 0.05, 0.144, W - 0.08, 'PlankDark')
    p.bloco(L - 0.1, 0.01, -W + 0.15, L, 0.13, W - 0.15, cor, 0.008)
    p.bloco(L - 0.1, h - 0.14, -W + 0.15, L, h - 0.01, W - 0.15, cor, 0.008)
    if aberto:
        for q in range(9): p.bloco(-L + 0.06, 0.143, -W + 0.09 + q * 0.258, L - 0.06, 0.158, -W + 0.335 + q * 0.258, ('PlankDark', 'WoodDark', 'PlankDark')[q % 3])
        for z in (-1, 1):
            with p.frame(L - 0.05, 0, z * (W + 0.092), 180 if z > 0 else 0): folhaConteiner(p, 1 if z > 0 else -1, cor, escura)
            for y in (0.35, 0.95, 1.65, 2.25): p.bloco(L - 0.075, y, ordena(z * (W - 0.02), z * (W + 0.1))[0], L - 0.035, y + 0.09, ordena(z * (W - 0.02), z * (W + 0.1))[1], escura)
        for x in (-1.8, -0.4, 1.0):
            for z in (-1, 1): argolaCano(p, (x, 1.3, z * (W - 0.062)), 0.045, 0.009, 'SteelGrayLight', 'z', 10, 5, 'd')
    else:
        for z in (-1, 1):
            with p.frame(L - 0.045, 0, z * (W - 0.1), 90): folhaConteiner(p, z, cor, escura)
        p.bloco(L - 0.03, 1.36, 0.42, L - 0.008, 1.5, 0.66, 'Paper', em='d')


def panoPregas(p, pontos, y0, y1, cor, amp=0.03, pregas=9, esp=0.006, n=None, seed=1, em='k'):
    rng = random.Random(seed)
    n = n or pregas * 4
    (x0, z0), (x1, z1) = pontos
    comp = math.hypot(x1 - x0, z1 - z0)
    ux, uz = (x1 - x0) / comp, (z1 - z0) / comp
    f = rng.uniform(0, 6)
    linhas = []
    for y, a in ((y1, 0.45), (y1 - (y1 - y0) * 0.08, 0.8), (y0 + (y1 - y0) * 0.45, 1.0), (y0, 1.15)):
        linha = []
        for q in range(n + 1):
            t = q / n
            o = amp * a * (math.sin(t * math.tau * pregas + f) + 0.3 * math.sin(t * math.tau * pregas * 0.5 + f * 2)) * min(1, 6 * min(t, 1 - t) + 0.2)
            linha.append((x0 + ux * comp * t - uz * o, y + (0.006 * math.sin(t * 40) if y == y0 else 0), z0 + uz * comp * t + ux * o))
        linhas.append(linha)
    p.folha(linhas, cor, esp, em=em)


def tamborAco(p, x, y, z, giro, cor, simbolo=None):
    with p.frame(x, y, z, giro):
        r = 0.284
        p.torno([(r - 0.012, 0.012), (r - 0.012, 0.0), (r + 0.006, 0.0), (r + 0.008, 0.01), (r, 0.022), (r, 0.27), (r + 0.007, 0.28), (r + 0.012, 0.295), (r + 0.007, 0.31), (r, 0.32), (r, 0.56), (r + 0.007, 0.57), (r + 0.012, 0.585), (r + 0.007, 0.6), (r, 0.61), (r, 0.858), (r + 0.008, 0.866), (r + 0.008, 0.878), (r - 0.004, 0.88), (r - 0.012, 0.872), (r - 0.014, 0.86)], cor, 20)
        p.torno([(0.034, 0.858), (0.034, 0.872), (0.024, 0.876)], 'SteelGrayLight', 10, (0.17, 0, 0.05), em='d')
        p.torno([(0.02, 0.858), (0.02, 0.87), (0.012, 0.873)], 'SteelGrayLight', 8, (-0.18, 0, -0.05), em='d')
        curvo = lambda g, u, v, e: (math.sin(math.radians(g) + u / (r + e)) * (r + e), v, math.cos(math.radians(g) + u / (r + e)) * (r + e))
        if simbolo == 'listra': p.torno([(r + 0.001, 0.4), (r + 0.004, 0.405), (r + 0.004, 0.475), (r + 0.001, 0.48)], 'Rubber', 20, tampas=(False, False))
        elif simbolo:
            p.folha([[curvo(0, u, v, 0.004) for u in (-0.095, -0.05, 0, 0.05, 0.095)] for v in (0.53, 0.35)], 'EyeWhite', 0.004)
            forma = [(0, 0.512), (0.03, 0.47), (0.045, 0.43), (0.04, 0.395), (0.02, 0.372), (0, 0.366)] if simbolo == 'gota' else [(0.006, 0.514), (0.02, 0.47), (0.046, 0.455), (0.05, 0.41), (0.03, 0.375), (0, 0.366)]
            pares = [([-forma[0][0], 0, forma[0][0]], forma[0][1])] + [([-u if simbolo == 'gota' else -u * 0.85, 0, u], v) for u, v in forma[1:]]
            p.folha([[curvo(0, u, v, 0.0075) for u in us] for us, v in pares], 'BossReserved02' if simbolo == 'gota' else 'Red', 0.003, em='d')
