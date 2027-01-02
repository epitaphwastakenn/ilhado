from OFICINA_acervo_forma_casa import *
import OFICINA_acervo_forma as fm
from OFICINA_acervo_mecanica import chanfro, torneado, lenho, polia, eixo_de, mancal, manopla, parafuso, curvado, cordel, barrote, corrente, caixa_peixe, rolo
import math, random
from mathutils import Vector


def ondula(u, v, s): return 0.5 * math.sin(u * 1.7 + s * 2.1) * math.cos(v * 1.3 + s) + 0.3 * math.sin(u * 3.9 + v * 2.7 + s * 0.7) + 0.2 * math.cos(v * 4.6 - u * 1.1 + s * 1.9)


def cortesDe(L, r, passo):
    r = min(r, L * 0.45)
    meio = max(1, round((L - 2 * r) / passo))
    return [q / L for q in [0, r * 0.1, r * 0.42] + [r + (L - 2 * r) * i / meio for i in range(meio + 1)] + [L - r * 0.42, L - r * 0.1, L]]


@fm.forma
def capaNeve(p, base, lu, lv, esp=0.2, raio=0.32, passo=1.1, semente=1, dobras=(), cor='Snow', sob='SnowShadow', em='k', onda=0.3):
    cam = p.camada(em)
    us, vs = cortesDe(lu, raio, passo), cortesDe(lv, raio, passo)
    for d in dobras:
        if all(abs(v - d) > 1e-4 for v in vs): vs = sorted([v for v in vs if abs(v - d) * lv > 0.12 or v in (vs[0], vs[-1])] + [d])
    nu, nv, r = len(us) - 1, len(vs) - 1, min(raio, lu * 0.45, lv * 0.45)
    g = []
    for u in us:
        linha = []
        for v in vs:
            q = Vector(base(u, v))
            d = min(u * lu, (1 - u) * lu, v * lv, (1 - v) * lv)
            t = 1 - min(1.0, d / r)
            h = math.sqrt(max(0.0, 1 - t * t)) * esp * (1 + onda * ondula(u * lu, v * lv, semente))
            linha.append(cam.vert(q + Vector((0, h, 0))))
        g.append(linha)
    lisas, chatas = [], []
    for i in range(nu):
        for j in range(nv):
            f = cam.bm.faces.new((g[i][j], g[i][j + 1], g[i + 1][j + 1], g[i + 1][j]))
            f.material_index = cam.slot(cor)
            lisas.append(f)
    marcos = [0] + [min(range(nv + 1), key=lambda j: abs(vs[j] - d)) for d in sorted(dobras)] + [nv]
    for a, c in zip(marcos, marcos[1:]):
        volta = [g[0][j] for j in range(a, c + 1)]
        if c == nv: volta += [g[i][nv] for i in range(1, nu)]
        volta += [g[nu][j] for j in range(c, a - 1, -1)]
        if a == 0: volta += [g[i][0] for i in range(nu - 1, 0, -1)]
        f = cam.bm.faces.new(volta)
        f.material_index = cam.slot(sob)
        chatas.append(f)
    cam.closed(lisas + chatas)
    cima = cam.m.to_3x3() @ Vector((0, 1, 0))
    if sum(f.normal.dot(cima) * f.calc_area() for f in lisas) < 0:
        for f in lisas + chatas: f.normal_flip()
    p.marca(lisas, cam)


def neveChapa(p, x0, x1, z0, z1, y, esp=0.12, raio=0.16, passo=0.9, semente=1, em='k'): capaNeve(p, lambda u, v: (x0 + (x1 - x0) * u, y, z0 + (z1 - z0) * v), x1 - x0, z1 - z0, esp, raio, passo, semente, em=em)


def neveViga(p, a, c, larg, esp=0.1, semente=1, em='k'):
    a, c = Vector(a), Vector(c)
    d = c - a
    l = Vector((-d.z, 0, d.x)).normalized() * larg
    capaNeve(p, lambda u, v: a + d * u + l * (v - 0.5), d.length, larg, esp, larg * 0.48, 1.3, semente, em=em)


def neveDuasAguas(p, x0, x1, z0, z1, y, h, eixo='x', esp=0.24, sai=0.12, semente=1, passo=1.3):
    if eixo == 'x':
        z0, z1, x0, x1 = z0 - sai, z1 + sai, x0 - 0.04, x1 + 0.04
        meio, meia = (z0 + z1) / 2, (z1 - z0) / 2
        sobe = h / (meia - sai)
        capaNeve(p, lambda u, v: (x0 + (x1 - x0) * u, y + h - abs(z0 + (z1 - z0) * v - meio) * sobe, z0 + (z1 - z0) * v), x1 - x0, z1 - z0, esp, 0.34, passo, semente, (0.5,))
    else:
        x0, x1, z0, z1 = x0 - sai, x1 + sai, z0 - 0.04, z1 + 0.04
        meio, meia = (x0 + x1) / 2, (x1 - x0) / 2
        sobe = h / (meia - sai)
        capaNeve(p, lambda u, v: (x0 + (x1 - x0) * v, y + h - abs(x0 + (x1 - x0) * v - meio) * sobe, z0 + (z1 - z0) * u), z1 - z0, x1 - x0, esp, 0.34, passo, semente, (0.5,))


@fm.forma
def monteNeve(p, x, y, z, rx, rz, h, semente=1, n=18, em='k', cor='Snow'):
    linhas = []
    for r, t in ((1.0, -0.35), (0.97, 0.06), (0.86, 0.34), (0.68, 0.64), (0.46, 0.86), (0.22, 0.97), (0.04, 1.0)):
        linhas.append([(x + math.sin(math.tau * i / n) * rx * r * (1 + 0.13 * ondula(math.cos(math.tau * i / n) * 1.6, math.sin(math.tau * i / n) * 1.6, semente)), y + (max(-0.3, h * t) if t < 0 else h * t * (1 + 0.12 * ondula(i * 0.5 * r, r * 3, semente) * (r < 0.9))), z + math.cos(math.tau * i / n) * rz * r * (1 + 0.13 * ondula(math.cos(math.tau * i / n) * 1.6, math.sin(math.tau * i / n) * 1.6, semente))) for i in range(n)])
    p.aneis(linhas, cor, (True, True), True, em)


@fm.forma
def pingentes(p, a, c, n=9, comp=0.4, semente=1, em='d', cor='Ice', pula=None):
    a, c, rng = Vector(a), Vector(c), random.Random(semente * 71)
    for i in range(n):
        q, L = a.lerp(c, (i + rng.uniform(0.15, 0.85)) / n), comp * rng.uniform(0.35, 1.0)
        if pula and pula[0] < q.x < pula[1]: continue
        r = 0.018 + L * 0.05
        p.torno([(r * 0.8, 0.05), (r, 0.0), (r * 0.62, -L * 0.4), (r * 0.3, -L * 0.78), (0.003, -L)], cor, 6, tuple(q), em=em)


@fino('tt_pinheiro', 4.2, 4.2, 7.6, 'pinheiro alto com neve nos galhos', fora=True, variantes=3, solido=[(-0.24, 0, -0.24, 0.24, 6.0, 0.24)], pegada=(-1.2, 0, -1.2, 1.2, 7.0, 1.2), centra='')
def ttPinheiro(p, rng, i):
    H, R, m = ((7.4, 1.95, 7), (5.6, 1.6, 6), (8.6, 1.75, 8))[i]
    p.torno([(0.27, -0.25), (0.21, 0.1), (0.17, 1.4), (0.07, H * 0.94)], 'BarkDark', 9, em='k')
    y0, n = 0.95, 16
    alto = (H - y0) / m
    for k in range(m):
        q = 1 - k / m
        r, y, giro = R * q ** 0.86 * rng.uniform(0.92, 1.06), y0 + alto * (k + rng.uniform(-0.07, 0.07) * (k > 0)), rng.uniform(0, math.tau)
        fatores = [(1.0 if s % 2 == 0 else 0.7) * rng.uniform(0.9, 1.06) for s in range(n)]
        pt = lambda s, raio, yy: (math.cos(giro + math.tau * s / n) * raio, yy, math.sin(giro + math.tau * s / n) * raio)
        linhas = [[pt(s, 0.1 + r * 0.16, y + alto * 0.5) for s in range(n)], [pt(s, r * fatores[s], y - (0.16 * r if s % 2 == 0 else 0.02)) for s in range(n)], [pt(s, r * fatores[s] * 0.74, y + alto * 0.38) for s in range(n)], [pt(s, r * 0.3, y + alto * 1.02) for s in range(n)], [pt(s, 0.03, y + alto * 1.8) for s in range(n)]]
        p.aneis(linhas, lambda a, s, k=k: 'PineDark' if a == 0 else 'PineMid' if a == 1 or (s * 7 + k * 5 + i) % 6 == 0 else 'Snow', (True, True), False)


@fino('tt_maquina_vapor', 2.30, 4.50, 2.70, 'máquina a vapor horizontal com volante de dois metros; o eixo sai para +x', centra='', solido=[(-0.55, 0, -2.2, 0.55, 1.5, 1.7), (0.6, 0, 0.0, 1.3, 2.1, 2.0)], pegada=(-0.7, 0, -2.25, 1.45, 2.5, 2.25))
def ttMaquinaVapor(p, rng, i):
    cor, esc, ez, ey = 'PineMid', 'DrillIron', 1.0, 1.12
    chanfro(p, -0.62, 0, -2.2, 0.56, 0.3, 1.75, 'Concrete', 0.03)
    for x in (-0.32, 0.32):
        chanfro(p, x - 0.1, 0.29, -2.05, x + 0.1, 0.62, 1.55, cor, 0.02)
        chanfro(p, x - 0.14, 0.29, -2.1, x + 0.14, 0.36, 1.6, esc, 0.01)
        for z in (-1.8, -0.9, 0.1, 1.3): parafuso(p, (x + math.copysign(0.115, x), 0.36, z), 'y', 0.026, 0.04, 'Rust', 'k')
    for z in (-1.95, -0.2, 1.45): chanfro(p, -0.23, 0.36, z - 0.08, 0.23, 0.56, z + 0.08, cor, 0.01)
    c = (0, ey, -1.35)
    torneado(p, [(0.08, -0.62), (0.4, -0.62), (0.42, -0.6), (0.42, -0.53), (0.34, -0.5), (0.34, 0.5), (0.42, 0.53), (0.42, 0.6), (0.4, 0.62), (0.14, 0.62), (0.12, 0.74), (0.05, 0.75)], cor, c, 'z', 28)
    for z in (-0.3, 0.0, 0.3): torneado(p, [(0.338, z - 0.03), (0.352, z - 0.025), (0.352, z + 0.025), (0.338, z + 0.03)], 'Brass', c, 'z', 28, (False, False))
    for s in (-1, 1):
        for q in range(10):
            a = math.tau * q / 10
            parafuso(p, (math.cos(a) * 0.375, ey + math.sin(a) * 0.375, c[2] + s * 0.62), 'z', 0.024, 0.03, 'SteelGrayLight', 'd', s)
    for z in (-1.75, -0.95): chanfro(p, -0.3, 0.6, z - 0.1, 0.3, 0.86, z + 0.1, cor, 0.015)
    chanfro(p, -0.2, ey + 0.28, -1.68, 0.2, ey + 0.56, -1.02, esc, 0.025)
    p.cano([(0, ey + 0.5, -1.35), (0, ey + 1.0, -1.35), (-0.5, ey + 1.0, -1.35), (-0.5, ey + 1.0, -2.0), (-0.5, 0.05, -2.0)], 0.07, 'CopperWorn', 12, 0.16)
    torneado(p, [(0.11, -0.03), (0.11, 0.03)], 'Brass', (0, ey + 0.72, -1.35), 'y', 14)
    p.cano([(0, ey + 0.86, -1.35), (0, ey + 0.86, -1.1)], 0.018, 'Brass', 8)
    manopla(p, (0, ey + 0.86, -1.1), 0.13, 'z', 'HullRed')
    for s in (-1, 1): chanfro(p, s * 0.17 - 0.035, ey - 0.03, -0.68, s * 0.17 + 0.035, ey + 0.03, 0.3, 'SteelGrayLight', 0.006)
    for z in (-0.68, 0.24):
        for s in (-1, 1): chanfro(p, s * 0.17 - 0.05, 0.6, z, s * 0.17 + 0.05, ey - 0.02, z + 0.07, cor, 0.008)
    eixo_de(p, (0, ey, 0), 'z', 0.035, -0.66, -0.2, 'SteelGrayLight')
    chanfro(p, -0.14, ey - 0.09, -0.24, 0.14, ey + 0.09, 0.0, 'Brass', 0.014)
    ang = 0.7
    pino = (0, ey + math.sin(ang) * 0.3, ez - math.cos(ang) * 0.3)
    barrote(p, (0, ey, -0.1), pino, 0.1, 0.055, 'SteelGrayLight', 0.01)
    torneado(p, [(0.1, -0.05), (0.1, 0.05)], 'Brass', pino, 'x', 14)
    for s in (-1, 1):
        torneado(p, [(0.05, s * 0.06), (0.44, s * 0.06), (0.45, s * 0.075), (0.45, s * 0.14), (0.44, s * 0.155), (0.05, s * 0.155)], esc, (0, ey, ez), 'x', 26)
        mancal(p, (s * 0.32, ey, ez), 'x', 0.075, cor, -(ey - 0.62), 0.12)
    eixo_de(p, (0, ey, ez), 'x', 0.06, -0.44, 1.36, 'SteelGrayLight', 'k', 14)
    polia(p, (0.8, ey, ez), 1.02, 0.2, cor, 'x', 6, 0.05, None, 0.14, 0.2, 40)
    torneado(p, [(1.021, -0.085), (1.03, -0.08), (1.03, 0.08), (1.021, 0.085)], 'HullRed', (0.8, ey, ez), 'x', 40, (False, False))
    polia(p, (1.18, ey, ez), 0.46, 0.22, 'DrillIron', 'x', 5, 0.05, None, 0.05, 0.3, 26)
    torneado(p, [(0.07, 0.6), (0.07, 0.66), (0.035, 0.7), (0.028, 1.5), (0.05, 1.52), (0.05, 1.56), (0.02, 1.62)], 'Brass', (0.32, 0, -0.45), 'y', 12)
    for s in (-1, 1):
        b = Vector((0.32, 1.26, -0.45 + s * 0.2))
        p.barra((0.32, 1.5, -0.45 + s * 0.03), b, 0.018, 0.018, 'SteelGrayLight')
        p.barra((0.32, 1.06, -0.45 + s * 0.03), b, 0.018, 0.018, 'SteelGrayLight')
        p.bola(b, 0.065, 'Brass', 2)
    with p.frame(-0.425, 0.0, 0.0, 90): p.texto('VAPOR', (0, 0.45, 0.012), 0.12, 'Brass', em='d', largura=0.6)


@fino('tt_portico', 15.60, 5.00, 7.90, 'guindaste de pórtico com carrinho, cabo e tora presa; vão livre de 11 m em x', fora=True, centra='', solido=[(-7.0, 0, -2.4, -6.0, 1.1, 2.4), (6.0, 0, -2.4, 7.0, 1.1, 2.4), (-6.8, 1.1, -0.5, -6.2, 6.0, 0.5), (6.2, 1.1, -0.5, 6.8, 6.0, 0.5)], pegada=(5.9, 0, -2.5, 7.1, 6.0, 2.5), frente=0.0)
def ttPortico(p, rng, i):
    cor, esc, topo = 'MechaYellow', 'DrillIron', 6.0
    for s in (-1, 1):
        x = s * 6.5
        chanfro(p, x - 0.26, 0.42, -2.3, x + 0.26, 0.86, 2.3, cor, 0.03)
        for z in (-1.85, 1.85):
            for a in (-0.32, 0.32): torneado(p, [(0.1, -0.1), (0.3, -0.1), (0.3, -0.07), (0.25, -0.06), (0.25, 0.06), (0.3, 0.07), (0.3, 0.1), (0.1, 0.1)], esc, (x, 0.32, z + a), 'x', 20)
            for t in (-1, 1): chanfro(p, x + t * 0.2 - 0.035, 0.2, z - 0.66, x + t * 0.2 + 0.035, 0.62, z + 0.66, 'SteelGrayDark', 0.01)
        for t in (-1, 1): barrote(p, (x, 0.8, t * 1.75), (x, topo + 0.15, t * 0.5), 0.3, 0.26, cor, 0.02)
        for y in (2.4, 4.2):
            w = 1.75 - 1.25 * (y - 0.8) / (topo - 0.65)
            barrote(p, (x, y, -w), (x, y, w), 0.16, 0.14, cor, 0.012)
        w0, w1 = 1.75 - 1.25 * 1.6 / (topo - 0.65), 1.75 - 1.25 * 3.4 / (topo - 0.65)
        barrote(p, (x, 2.4, -w0), (x, 4.2, w1), 0.09, 0.09, cor, 0.008)
        barrote(p, (x, 2.4, w0), (x, 4.2, -w1), 0.09, 0.09, cor, 0.008)
        chanfro(p, x - 0.32, topo, -0.95, x + 0.32, topo + 0.24, 0.95, cor, 0.02)
        barrote(p, (x, 4.6, 0.86), (x - s * 1.7, topo + 0.27, 0.62), 0.16, 0.16, cor, 0.01)
        barrote(p, (x, 4.6, -0.86), (x - s * 1.7, topo + 0.27, -0.62), 0.16, 0.16, cor, 0.01)
    for z in (-0.62, 0.62):
        chanfro(p, -7.6, topo + 0.2, z - 0.12, 7.6, topo + 0.34, z + 0.12, cor, 0.01)
        chanfro(p, -7.6, topo + 0.96, z - 0.12, 7.6, topo + 1.08, z + 0.12, cor, 0.01)
        n = 16
        for q in range(n):
            a, c = -7.5 + 15 * q / n, -7.5 + 15 * (q + 1) / n
            p.barra((a, topo + (0.3 if q % 2 else 1.0), z), (c, topo + (1.0 if q % 2 else 0.3), z), 0.08, 0.08, cor)
    for x in (-7.55, 7.55): chanfro(p, x - 0.06, topo + 0.2, -0.72, x + 0.06, topo + 1.08, 0.72, 'HullRed', 0.01)
    cx = 1.4
    chanfro(p, cx - 0.75, topo + 1.14, -0.82, cx + 0.75, topo + 1.3, 0.82, esc, 0.015)
    for x in (-0.55, 0.55):
        for z in (-0.62, 0.62): torneado(p, [(0.13, -0.07), (0.13, 0.07)], 'SteelGrayLight', (cx + x, topo + 1.17, z), 'z', 14)
    torneado(p, [(0.28, -0.46), (0.28, -0.42), (0.19, -0.4), (0.19, 0.4), (0.28, 0.42), (0.28, 0.46)], 'SteelGrayDark', (cx, topo + 1.56, 0), 'z', 20)
    for z in (-0.5, 0.5): chanfro(p, cx - 0.2, topo + 1.28, z - 0.04, cx + 0.2, topo + 1.68, z + 0.04, esc, 0.01)
    chanfro(p, cx - 0.72, topo + 1.28, -0.3, cx - 0.3, topo + 1.68, 0.3, 'HullRed', 0.03)
    for z in (-0.2, 0.2): p.cano([(cx + 0.14, topo + 1.5, z), (cx + 0.14, 4.5, z * 0.6)], 0.022, 'SteelGrayDark', 6)
    chanfro(p, cx - 0.1, 4.14, -0.2, cx + 0.38, 4.56, 0.2, 'HullRed', 0.03)
    p.cano([(cx + 0.14, 4.18, 0), (cx + 0.14, 3.96, 0)], 0.04, 'SteelGrayLight', 8)
    for t in (-1, 1):
        p.cano([(cx + 0.14, 4.0, t * 0.02), (cx + 0.14, 3.42, t * 1.3)], 0.03, 'SteelGrayDark', 7)
        for s in (-1, 1): p.cano([(cx + 0.14, 3.44, t * 1.3), (cx + 0.14 + s * 0.3, 3.34, t * 1.3), (cx + 0.14 + s * 0.45, 3.0, t * 1.3), (cx + 0.14 + s * 0.3, 2.66, t * 1.3)], 0.045, 'SteelGrayDark', 7, 0.08)
    lenho(p, (cx + 0.14, 2.98, -2.35), (cx + 0.14, 2.98, 2.4), 0.4, 'BarkDark', 0.36, 14, seed=4)
    neveViga(p, (cx + 0.14, 3.33, -2.1), (cx + 0.14, 3.31, 2.1), 0.36, 0.1, 2)
    for z in (-0.62, 0.62):
        neveViga(p, (-7.4, topo + 1.075, z), (cx - 0.85, topo + 1.075, z), 0.24, 0.12, 3 + z)
        neveViga(p, (cx + 0.85, topo + 1.075, z), (7.4, topo + 1.075, z), 0.24, 0.12, 5 + z)
    chanfro(p, 5.0, 3.3, 0.86, 6.35, 3.42, 2.0, esc, 0.01)
    for x in (5.05, 6.3):
        for z in (0.91, 1.95): chanfro(p, x - 0.045, 3.42, z - 0.045, x + 0.045, 5.2, z + 0.045, cor, 0.006)
    for x0, z0, x1, z1 in ((5.05, 1.93, 6.3, 1.97), (5.05, 0.89, 6.3, 0.93), (5.03, 0.95, 5.07, 1.95), (6.28, 0.95, 6.32, 1.95)): chanfro(p, x0, 3.42, z0, x1, 4.2, z1, cor, 0.006)
    chanfro(p, 4.9, 5.2, 0.75, 6.45, 5.3, 2.1, 'HullRed', 0.02)
    neveChapa(p, 4.88, 6.47, 0.73, 2.12, 5.3, 0.2, 0.22, 0.6, 4)
    chanfro(p, 6.2, 3.32, 0.3, 6.4, 3.42, 0.95, esc, 0.01)
    chanfro(p, 6.2, 5.05, 0.3, 6.4, 5.18, 0.95, esc, 0.01)
    with p.frame(0, topo + 0.65, 0.78):
        chanfro(p, -1.75, -0.36, -0.045, 1.75, 0.36, 0.02, 'EyeWhite', 0.01)
        p.texto('8 TONELADAS', (0, 0, 0.032), 0.26, 'HullRed', em='d', largura=3.0)


@fino('tt_canhao', 2.05, 4.00, 2.10, 'canhão antigo de derrubar avalanche, em rodas de ferro; aponta para +z', fora=True, centra='', solido=[(-0.95, 0, -0.5, 0.95, 1.5, 0.6), (-0.4, 0, -2.2, 0.4, 0.8, -0.5)], pegada=(-1.0, 0, -2.3, 1.0, 2.0, 0.9), frente=0.4)
def ttCanhao(p, rng, i):
    cor, esc = 'OliveDark', 'DrillIron'
    for s in (-1, 1):
        x = s * 0.84
        torneado(p, [(0.58, -0.07), (0.66, -0.07), (0.68, -0.05), (0.68, 0.05), (0.66, 0.07), (0.58, 0.07), (0.58, -0.07)], esc, (x, 0.68, 0), 'x', 32, (False, False))
        torneado(p, [(0.06, -0.12), (0.12, -0.1), (0.13, 0.08), (0.08, 0.13), (0.03, 0.14)], 'Rust', (x, 0.68, 0), 'x', 16) if s > 0 else torneado(p, [(0.03, -0.14), (0.08, -0.13), (0.13, -0.08), (0.12, 0.1), (0.06, 0.12)], 'Rust', (x, 0.68, 0), 'x', 16)
        for q in range(10):
            a = math.tau * q / 10
            p.barra((x, 0.68 + math.sin(a) * 0.1, math.cos(a) * 0.1), (x, 0.68 + math.sin(a) * 0.6, math.cos(a) * 0.6), 0.06, 0.045, cor, 0.008)
        barrote(p, (s * 0.28, 0.72, 0.05), (s * 0.2, 0.22, -2.0), 0.12, 0.2, cor, 0.015)
    eixo_de(p, (0, 0.68, 0), 'x', 0.055, -0.78, 0.78, 'SteelGrayDark', 'k', 12)
    chanfro(p, -0.3, 0.12, -2.16, 0.3, 0.36, -1.94, esc, 0.02)
    p.prisma([(-0.28, 0.14), (0.28, 0.14), (0.2, -0.12), (-0.2, -0.12)], 'z', -2.1, -2.02, 'Rust')
    p.cano([(-0.13, 0.34, -2.05), (-0.13, 0.44, -2.12), (-0.13, 0.48, -2.24), (0.13, 0.48, -2.24), (0.13, 0.44, -2.12), (0.13, 0.34, -2.05)], 0.032, 'Rust', 8, 0.05)
    for z in (-0.7, -1.4): chanfro(p, -0.25, 0.4 - (z + 0.7) * -0.17, z - 0.05, 0.25, 0.52 - (z + 0.7) * -0.17, z + 0.05, cor, 0.01)
    for s in (-1, 1): p.prisma([(-0.34, 0.6), (0.3, 0.6), (0.14, 1.0), (0.09, 1.28), (-0.15, 1.28), (-0.2, 1.0)], 'x', s * 0.25 - 0.03, s * 0.25 + 0.03, cor)
    eixo_de(p, (0, 1.18, -0.03), 'x', 0.06, -0.33, 0.33, 'SteelGrayLight', 'k', 12)
    with p.frame(0, 1.18, -0.03, 0, -24):
        chanfro(p, -0.17, -0.2, -0.7, 0.17, -0.08, 0.95, esc, 0.015)
        torneado(p, [(0.05, -0.95), (0.17, -0.93), (0.19, -0.9), (0.19, -0.42), (0.16, -0.38), (0.15, 0.3), (0.13, 0.36), (0.105, 1.5), (0.135, 1.54), (0.14, 1.72), (0.12, 1.75), (0.075, 1.75), (0.07, 1.3)], cor, (0, 0.05, 0), 'z', 22)
        torneado(p, [(0.0705, 1.29), (0.004, 1.3)], 'Soot', (0, 0.05, 0), 'z', 22, (False, True))
        for z in (0.5, 0.62): torneado(p, [(0.13, z - 0.035), (0.142, z - 0.03), (0.142, z + 0.03), (0.13, z + 0.035)], 'HullRed', (0, 0.05, 0), 'z', 22, (False, False))
        chanfro(p, -0.05, 0.22, -0.72, 0.05, 0.3, -0.5, 'SteelGrayLight', 0.01)
        p.cano([(0.18, 0.05, -0.7), (0.3, 0.05, -0.7), (0.3, -0.12, -0.7)], 0.02, 'SteelGrayLight', 8, 0.03)
        neveViga(p, (0, 0.155, 0.75), (0, 0.145, 1.45), 0.15, 0.05, 3)
    with p.frame(0, 0, 0.32, 0, 12):
        for s in (-1, 1): p.prisma([(s * 0.21, 0.72), (s * 0.74, 0.72), (s * 0.74, 1.62), (s * 0.6, 1.8), (s * 0.21, 1.8)][::s], 'z', -0.014, 0.014, cor)
        chanfro(p, -0.22, 1.62, -0.02, 0.22, 1.8, 0.02, cor, 0.004)
        chanfro(p, -0.22, 0.72, -0.02, 0.22, 0.86, 0.02, cor, 0.004)
        for s in (-1, 1):
            for y in (0.82, 1.2, 1.56): parafuso(p, (s * 0.66, y, 0.014), 'z', 0.018, 0.015, 'SteelGrayLight')
        neveChapa(p, -0.6, 0.6, -0.05, 0.05, 1.795, 0.07, 0.05, 0.3, 5)
    p.cano([(-0.27, 1.0, -0.2), (-0.44, 1.0, -0.2)], 0.02, 'SteelGrayLight', 8)
    manopla(p, (-0.44, 1.0, -0.2), 0.15, 'x', 'Brass')
    for s in (-1, 1): p.barra((s * 0.36, 0.7, 0.06), (s * 0.45, 0.95, 0.35), 0.05, 0.04, cor)


@fino('tt_salamandra', 0.72, 0.80, 2.60, 'salamandra de ferro acesa, com cano até o teto de 2,6 m', centra='', solido=[(-0.34, 0, -0.34, 0.34, 1.15, 0.34)], pegada=(-0.36, 0, -0.38, 0.36, 2.55, 0.42), frente=0.6, luz=(0, 0.55, 0.55), brilho=('TorchGlow', 5.5, 1.5))
def ttSalamandra(p, rng, i):
    fe, esc = 'MetalDark', 'Soot'
    chanfro(p, -0.36, 0, -0.38, 0.36, 0.05, 0.42, 'StoneBlockDark', 0.015)
    for a in (45, 135, 225, 315):
        d = (math.cos(math.radians(a)), math.sin(math.radians(a)))
        p.cano([(d[0] * 0.2, 0.3, d[1] * 0.2), (d[0] * 0.27, 0.2, d[1] * 0.27), (d[0] * 0.25, 0.1, d[1] * 0.25), (d[0] * 0.3, 0.05, d[1] * 0.3)], [0.035, 0.03, 0.024, 0.032], fe, 8)
    p.torno([(0.1, 0.26), (0.22, 0.27), (0.25, 0.31), (0.25, 0.35), (0.22, 0.37), (0.27, 0.46), (0.3, 0.58), (0.28, 0.72), (0.22, 0.86), (0.24, 0.9), (0.27, 0.93), (0.27, 0.97), (0.2, 0.99), (0.12, 1.03), (0.085, 1.06)], fe, 24)
    p.torno([(0.075, 1.04), (0.075, 1.08), (0.068, 1.09), (0.068, 2.56), (0.05, 2.57)], esc, 14)
    for y in (1.5, 2.1): p.torno([(0.068, y - 0.03), (0.08, y - 0.02), (0.08, y + 0.02), (0.068, y + 0.03)], fe, 14, tampas=(False, False))
    with p.frame(0, 0.58, 0.27):
        chanfro(p, -0.13, -0.12, -0.06, 0.13, 0.12, 0.05, fe, 0.02)
        for q in range(3): p.bloco(-0.09, -0.07 + q * 0.055, 0.045, 0.09, -0.04 + q * 0.055, 0.058, 'HotSpark', em='g')
        p.cano([(0.1, 0.02, 0.05), (0.1, 0.02, 0.1), (0.1, -0.05, 0.1)], 0.01, 'Brass', 7, 0.01)
    p.torno([(0.08, 0.99), (0.1, 1.0), (0.11, 1.02), (0.11, 1.09), (0.08, 1.12), (0.03, 1.13)], 'HullRed', 14, (0.15, 0.0, 0.1))
    p.cano([(0.23, 1.06, 0.13), (0.3, 1.09, 0.16), (0.32, 1.13, 0.17)], [0.018, 0.014, 0.01], 'HullRed', 7)
    p.cano([(0.07, 1.1, 0.06), (0.1, 1.21, 0.08), (0.2, 1.21, 0.12), (0.23, 1.1, 0.14)], 0.007, 'SteelGrayLight', 6, 0.02)


@fino('tt_buraco', 1.30, 1.70, 0.80, 'furo de pesca no gelo com varinha armada em forquilha; quem pesca senta em -z', fora=True, centra='', solido=None, pegada=(-0.5, 0, -0.5, 0.5, 0.6, 0.5), frente=0.0)
def ttBuraco(p, rng, i):
    n = 22
    anel = lambda r, y, q: [(math.cos(math.tau * k / n) * r * (1 + q * ondula(math.cos(math.tau * k / n) * 2, math.sin(math.tau * k / n) * 2, 3)), y, math.sin(math.tau * k / n) * r * (1 + q * ondula(math.cos(math.tau * k / n) * 2, math.sin(math.tau * k / n) * 2, 3))) for k in range(n)]
    p.aneis([anel(0.62, -0.05, 0.12), anel(0.56, 0.05, 0.12), anel(0.45, 0.1, 0.08), anel(0.37, 0.075, 0.04), anel(0.32, 0.02, 0.0)], lambda a, k: 'Snow' if a < 3 else 'GlacierBlue', (False, False), True)
    p.aneis([anel(0.33, 0.028, 0.0), anel(0.02, 0.03, 0.0)], 'DeepBlue', (False, True))
    for x in (-0.05, 0.05): p.cano([(x * 0.6, 0.06, -0.5), (x * 0.6, 0.3, -0.5), (x * 1.4, 0.4, -0.5)], 0.014, 'BarkDark', 7)
    p.cano([(0, 0.24, -0.72), (0, 0.33, -0.5), (0, 0.46, -0.18), (0, 0.44, -0.02)], [0.02, 0.014, 0.009, 0.005], 'WoodLight', 7)
    torneado(p, [(0.03, -0.03), (0.045, -0.028), (0.045, 0.028), (0.03, 0.03)], 'HullRed', (0, 0.25, -0.6), 'x', 12)
    p.cano([(0, 0.44, -0.02), (0, 0.03, 0.02)], 0.003, 'EyeWhite', 4, em='d')
    p.bola((0, 0.06, 0.017), 0.03, 'HullRed', 1)


@fino('tt_trado', 0.70, 0.60, 1.25, 'trado de furar gelo fincado na neve', fora=True, centra='', solido=[(-0.1, 0, -0.1, 0.1, 1.1, 0.1)], pegada=(-0.3, 0, -0.25, 0.3, 1.2, 0.25))
def ttTrado(p, rng, i):
    monteNeve(p, 0, 0, 0, 0.34, 0.3, 0.16, 2, 14)
    p.cano([(0, 0.05, 0), (0, 0.85, 0)], 0.018, 'SteelGrayLight', 9)
    voltas = 44
    p.folha([[(math.cos(k * 0.55) * r, 0.1 + 0.45 * k / voltas, math.sin(k * 0.55) * r) for r in (0.014, 0.085)] for k in range(voltas + 1)], 'HullRed', 0.008)
    p.cano([(0, 0.84, 0), (0, 0.9, 0), (0.2, 0.95, 0), (0.2, 1.05, 0), (0, 1.1, 0), (0, 1.16, 0)], 0.016, 'SteelGrayLight', 8, 0.03)
    p.torno([(0.024, 0.95), (0.028, 0.97), (0.028, 1.03), (0.024, 1.05)], 'WoodDark', 10, (0.2, 0, 0))
    p.torno([(0.03, 1.13), (0.06, 1.15), (0.06, 1.18), (0.02, 1.2)], 'WoodDark', 14)


@fino('tt_treno', 1.00, 2.30, 1.00, 'trenó de pesca com caixa de peixe, corda e lampião', fora=True, centra='', solido=[(-0.42, 0, -0.9, 0.42, 0.6, 0.9)], pegada=(-0.46, 0, -1.1, 0.46, 0.9, 1.15), luz=(0.24, 0.62, -0.72), brilho=('TorchGlow', 6.0, 1.1))
def ttTreno(p, rng, i):
    for s in (-1, 1):
        x = s * 0.36
        varreFina(p, suaveFina([(x, 0.03, -1.05), (x, 0.025, 0.0), (x, 0.03, 0.6), (x, 0.12, 0.92), (x, 0.34, 1.08), (x, 0.46, 0.98)], 4), 0.05, 0.035, 'WoodDark', (1, 0, 0))
        for z in (-0.8, -0.1, 0.6): p.cano([(x, 0.04, z), (x * 0.94, 0.25, z)], 0.02, 'WoodLight', 8)
        chanfro(p, x * 0.94 - 0.025, 0.23, -1.0, x * 0.94 + 0.025, 0.28, 0.98 - 0.06, 'WoodLight', 0.008)
        p.cano([(x * 0.94, 0.26, -0.92), (x * 0.94, 0.7, -1.02), (x * 0.9, 0.9, -1.1)], 0.02, 'WoodLight', 8)
    p.cano([(-0.34, 0.88, -1.09), (0.34, 0.88, -1.09)], 0.02, 'WoodDark', 9)
    for z in (-0.8, -0.1, 0.6): p.barra((-0.37, 0.22, z), (0.37, 0.22, z), 0.05, 0.035, 'WoodDark', 0.006)
    for k in range(7): chanfro(p, -0.42, 0.279, -0.95 + k * 0.255, 0.42, 0.3, -0.75 + k * 0.255, 'PlankLight' if k % 3 else 'WoodLight', 0.005)
    p.cano([(-0.34, 0.45, 0.99), (0, 0.5, 1.04), (0.34, 0.45, 0.99)], 0.018, 'WoodDark', 8)
    caixa_peixe(p, -0.04, 0.3, 0.42, 90, 'AirlinerTeal', rng, 0.62, 0.26, 0.5, 6)
    rolo(p, -0.14, 0.3, -0.32, 0.17, 3, 2, 0.035)
    p.torno([(0.07, 0.3), (0.085, 0.31), (0.085, 0.36), (0.06, 0.38)], 'HullRed', 14, (0.24, 0, -0.72))
    p.torno([(0.05, 0.38), (0.062, 0.45), (0.05, 0.53)], 'TorchGlow', 12, (0.24, 0, -0.72), em='g')
    p.torno([(0.06, 0.53), (0.075, 0.54), (0.03, 0.6), (0.02, 0.62)], 'HullRed', 14, (0.24, 0, -0.72))
    for a in (0, 120, 240): p.cano([(0.24 + math.cos(math.radians(a)) * 0.07, 0.36, -0.72 + math.sin(math.radians(a)) * 0.07), (0.24 + math.cos(math.radians(a)) * 0.07, 0.54, -0.72 + math.sin(math.radians(a)) * 0.07)], 0.005, 'Brass', 5)


@fino('tt_foca', 1.10, 2.10, 0.95, 'foca descansando, de cabeça erguida para +z', fora=True, variantes=3, centra='', solido=[(-0.34, 0, -0.8, 0.34, 0.5, 0.75)], pegada=(-0.45, 0, -1.0, 0.45, 0.8, 1.0))
def ttFoca(p, rng, i):
    dorso, barriga, s = (('LeadGray', 'Bone', 1.0), ('WolfGray', 'CharFur', 0.92), ('EyeWhite', 'White', 0.62))[i]
    dobra = (0.0, 0.16, -0.12)[i]
    f = lambda x, y, z: ((x + dobra * max(0, z) ** 1.5) * s, y * s, z * s)
    chaves = [((0, 0.1, -0.86), 0.05, 0.05, 0.05), ((0, 0.13, -0.74), 0.11, 0.09, 0.1), ((0, 0.19, -0.52), 0.21, 0.17, 0.17), ((0, 0.26, -0.2), 0.32, 0.27, 0.25), ((0, 0.3, 0.12), 0.36, 0.31, 0.29), ((0, 0.33, 0.4), 0.32, 0.29, 0.31), ((0, 0.42, 0.6), 0.245, 0.24, 0.27), ((0, 0.56, 0.74), 0.19, 0.17, 0.2), ((0, 0.67, 0.85), 0.165, 0.15, 0.15), ((0, 0.69, 0.96), 0.135, 0.12, 0.11), ((0, 0.665, 1.05), 0.09, 0.075, 0.07), ((0, 0.65, 1.09), 0.045, 0.04, 0.04)]
    secoes = fm.seccoes([(Vector(f(*c)), w * s, a * s, b * s) for c, w, a, b in chaves], 2)
    lados = 18
    fm.pele(p, secoes, lambda a, k: barriga if lados * 0.56 < k < lados * 0.94 else dorso, lados)

    def nadadeira(base, ponta, larg, giro):
        base, ponta = Vector(base), Vector(ponta)
        d, l = ponta - base, Vector(giro).normalized()
        n = d.cross(l).normalized()
        linhas = []
        for t, w, e in ((0, 0.6, 0.045), (0.3, 0.95, 0.035), (0.65, 1.0, 0.024), (0.9, 0.7, 0.014), (1.0, 0.36, 0.008)):
            c = base + d * t + Vector((0, 0.05 * math.sin(math.pi * t), 0))
            linhas.append([Vector(f(*(c + l * math.cos(math.tau * k / 10) * larg * w + n * math.sin(math.tau * k / 10) * e))) for k in range(10)])
        p.aneis(linhas, dorso, (True, True), True)
    for q in (-1, 1):
        nadadeira((q * 0.27, 0.16, 0.34), (q * 0.56, 0.03, 0.2), 0.095, (0.1 * q, 0, 1))
        nadadeira((q * 0.04, 0.11, -0.78), (q * 0.2, 0.08, -1.08), 0.085, (1, 0, -0.35 * q))
        o_ = Vector(f(q * 0.105, 0.735, 0.955))
        p.bola(o_, 0.034 * s, 'EyeBlack', 2)
        p.bola(o_ + Vector((q * 0.012, 0.018, 0.022)) * s, 0.009 * s, 'White', 1, em='d')
        p.bola(Vector(f(q * 0.035, 0.64, 1.075)), 0.042 * s, barriga, 2)
        for k in range(4): p.cano([f(q * 0.05, 0.645 + k * 0.012, 1.09), f(q * 0.13, 0.65 + k * 0.022, 1.12), f(q * 0.2, 0.625 + k * 0.03, 1.1)], [0.003 * s, 0.0025 * s, 0.001 * s], 'EyeWhite' if i < 2 else 'LeadGray', 4, em='d')
    p.bola(Vector(f(0, 0.675, 1.108)), 0.024 * s, 'EyeBlack', 1)


@fino('tt_banco_balde', 0.42, 0.42, 0.50, 'balde virado com almofada: banco de pescador', fora=True, pegada=(-0.2, 0, -0.2, 0.2, 0.5, 0.2), variantes=3)
def ttBancoBalde(p, rng, i):
    p.torno([(0.17, 0.0), (0.185, 0.0), (0.19, 0.012), (0.18, 0.03), (0.145, 0.36), (0.135, 0.375), (0.03, 0.375)], ('AirlinerTeal', 'EyeWhite', 'HullRed')[i], 22)
    p.torno([(0.13, 0.37), (0.165, 0.385), (0.175, 0.41), (0.16, 0.44), (0.1, 0.455), (0.01, 0.45)], ('HullRed', 'AirlinerTeal', 'MechaYellow')[i], 22)
    p.torno([(0.178, 0.05), (0.186, 0.055), (0.183, 0.085), (0.174, 0.09)], 'SteelGrayDark', 22, tampas=(False, False))
