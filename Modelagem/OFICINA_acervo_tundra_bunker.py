from OFICINA_acervo_ilha_naval import *
from OFICINA_acervo_forma_casa import *
from OFICINA_acervo_ferragem import tamborAco
from OFICINA_acervo_forma_lazer import macio, tor, cx, tubo, aro, bolha, ripa, rebites, spline, arte
from OFICINA_natureza import ruido

milico, milicoEscuro = 'OliveLight', 'OliveDark'


def suaveNeve(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def neveSobre(b, x0, x1, z0, z1, y, h=0.28, semente=1, sai=0.07, passo=0.7, camada='k', cor='Snow', beira=0.32, desce=0.05, lados='nslo'):
    topo = y if callable(y) else (lambda x, z: y)
    beira = min(beira, (x1 - x0) * 0.45, (z1 - z0) * 0.45)
    s = {l: sai if l in lados else 0.0 for l in 'nslo'}
    a0, a1, c0, c1 = x0 - s['o'], x1 + s['l'], z0 - s['s'], z1 + s['n']

    def eixo(p, q):
        v = [p, p + beira * 0.18, p + beira * 0.5, p + beira]
        n = max(1, round((q - p - 2 * beira) / passo))
        return v + [p + beira + (q - p - 2 * beira) * i / n for i in range(1, n)] + [q - beira, q - beira * 0.5, q - beira * 0.18, q]
    X, Z = eixo(a0, a1), eixo(c0, c1)
    g = {}
    for i, x in enumerate(X):
        for j, z in enumerate(Z):
            t = [min(1.0, d / beira) if l in lados else 1.0 for d, l in ((x - a0, 'o'), (a1 - x, 'l'), (z - c0, 's'), (c1 - z, 'n'))]
            k = math.sqrt(max(0.0, 1 - (1 - min(t)) ** 2))
            alto = h * k * (0.86 + 0.34 * ruido(x * 0.45 + semente * 3.7, z * 0.45, semente * 1.3))
            g[i, j] = Vector((x, topo(x, z) - desce + alto + (desce if k > 0.99 else desce * k), z))
    kit = getattr(b, camada)
    for i in range(len(X) - 1):
        for j in range(len(Z) - 1):
            q = [g[i, j], g[i, j + 1], g[i + 1, j + 1], g[i + 1, j]]
            for t in (((0, 1, 2), (0, 2, 3)) if (i + j) % 2 else ((1, 2, 3), (1, 3, 0))):
                p = [q[k] for k in t]
                if (p[1] - p[0]).cross(p[2] - p[0]).length < 1e-7: continue
                kit.tri(*p, cor)
    n, m = len(X) - 1, len(Z) - 1
    volta = [g[i, 0] for i in range(n)] + [g[n, j] for j in range(m)] + [g[i, m] for i in range(n, 0, -1)] + [g[0, j] for j in range(m, 0, -1)]
    dentro = [Vector((min(max(p.x, a0 + 0.3), a1 - 0.3), p.y - 0.012, min(max(p.z, c0 + 0.3), c1 - 0.3))) for p in volta]
    for i in range(len(volta)):
        j = (i + 1) % len(volta)
        q = [volta[i], volta[j], dentro[j], dentro[i]]
        for t in ((0, 1, 2), (0, 2, 3)):
            p = [q[k] for k in t]
            w = (p[1] - p[0]).cross(p[2] - p[0])
            if w.length < 1e-7: continue
            kit.tri(*(p if w.y < 0 else p[::-1]), 'SnowShadow')


def montao(b, x, z, rx, rz, h, y=0.0, semente=1, yaw=0.0, camada='k', cor='Snow', solido=False):
    n, m = max(16, round((rx + rz) * 5)), 5
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    base = y if callable(y) else (lambda u, w: y)

    def pt(i, j):
        a, t = math.tau * i / n, j / m
        r = t * (1 + 0.3 * ruido(math.cos(a) * 1.4 + semente, math.sin(a) * 1.4, semente * 0.7) + 0.22 * ruido(math.cos(a) * 3.6 + semente, math.sin(a) * 3.6, semente * 1.9))
        u, w = math.cos(a) * rx * r, math.sin(a) * rz * r
        px, pz = x + u * c + w * s, z - u * s + w * c
        alto = h * (1 - suaveNeve(t)) * (0.85 + 0.5 * ruido(px * 1.1, pz * 1.1, semente))
        return Vector((px, base(px, pz) + alto - 0.09 * suaveNeve((t - 0.8) / 0.2), pz))
    kit = getattr(b, camada)
    g = [[pt(i, j) for i in range(n)] for j in range(m + 1)]
    for j in range(m):
        for i in range(n):
            k = (i + 1) % n
            for q in ((g[j][i], g[j + 1][k], g[j + 1][i]), (g[j][i], g[j][k], g[j + 1][k])):
                w = (q[1] - q[0]).cross(q[2] - q[0])
                if w.length < 1e-7: continue
                kit.tri(*(q if w.y > 0 else q[::-1]), cor)
    if solido: b.casco([g[3][i] for i in range(0, n, 2)] + [g[0][0]] + [g[3][i] - Vector((0, 0.4, 0)) for i in range(0, n, 2)])


def geloPendente(b, x0, x1, y, z, n=8, semente=1, comp=0.5, eixo='x'):
    rng = random.Random(semente)
    for i in range(n):
        u = x0 + (x1 - x0) * (i + rng.uniform(0.15, 0.85)) / n
        L, r = comp * rng.uniform(0.35, 1.0), rng.uniform(0.022, 0.045)
        p = Vector((u, y, z) if eixo == 'x' else (z, y, u))
        b.d.path([p + Vector((0, 0.03, 0)), p - Vector((0, L * 0.45, 0)), p - Vector((0, L, 0))], [r, r * 0.62, 0.003], 6, 'Ice', (True, True), False)


@fino('tb_canhao_lona', 3.16, 5.60, 2.90, 'canhão antiaéreo debaixo da lona, amarrado e com neve em cima; canos em +z', fora=True, solido=[(-1.0, 0, -1.7, 1.0, 1.9, 1.3), (-1.5, 0, -0.35, 1.5, 0.35, 0.35), (-0.2, 0, -2.4, 0.2, 0.35, 2.4)], centra='')
def canhaoLona(p, rng, i):
    p.torno([(0.0, 0.0), (1.02, 0.0), (1.02, 0.1), (0.72, 0.16), (0.66, 0.42), (0.0, 0.42)], milicoEscuro, 20)
    for a in range(4):
        d = Vector((math.cos(math.tau * a / 4), 0, math.sin(math.tau * a / 4)))
        L = 1.46 if a % 2 == 0 else 2.3
        ripa(p, d * 0.6 + Vector((0, 0.2, 0)), d * L + Vector((0, 0.16, 0)), 0.2, 0.18, milico, 0.02)
        p.torno([(0.24, 0.0), (0.24, 0.05), (0.1, 0.08), (0.055, 0.1), (0.055, 0.44), (0.09, 0.45), (0.09, 0.5), (0.0, 0.52)], acoEscuro, 12, tuple(d * L))
        ripa(p, d * L + Vector((-0.13 if a % 2 else 0, 0.47, -0.13 if a % 2 == 0 else 0)), d * L + Vector((0.13 if a % 2 else 0, 0.47, 0.13 if a % 2 == 0 else 0)), 0.03, 0.03, acoClaro, 0.004)
    secoes = ((-1.72, 0.6, 1.02), (-1.6, 0.82, 1.36), (-1.1, 0.95, 1.74), (-0.5, 1.0, 1.98), (0.0, 0.98, 2.02), (0.5, 0.86, 1.98), (0.95, 0.62, 2.0), (1.35, 0.42, 2.1), (1.7, 0.34, 2.24))

    def lona(u, v):
        t = u * (len(secoes) - 1)
        k = min(int(t), len(secoes) - 2)
        f = t - k
        z, w, alto = (secoes[k][q] + (secoes[k + 1][q] - secoes[k][q]) * f for q in range(3))
        frente = suaveNeve((z - 0.75) / 0.6)
        baixo = 0.22 + 0.05 * math.sin(z * 9.0) + 1.24 * frente
        a = math.pi * (1 - v)
        c, s = math.cos(a), math.sin(a)
        x = math.copysign(abs(c) ** 0.62, c) * w * (1 + 0.16 * (1 - s) * (1 - frente))
        y = baixo + (alto - baixo) * max(0.0, s) ** 0.72
        dobra = 0.045 * math.sin(z * 7.3 + 2.4 * c) * (1 - s * 0.7) + 0.03 * math.sin(v * 34 + z * 2.0) * (1 - s) * (1 - frente * 0.7)
        return (x * (1 + dobra), y - 0.035 * math.sin(v * 11 + z * 5) * s, z + 0.03 * math.sin(v * 23))
    malhaFina(p, lona, 30, 22, ('KhakiDark', 'Canvas')[i % 2], 0.03, 'k', 'ClothBrown')
    p.prisma([(math.cos(math.tau * q / 14) * 0.5, 1.4 + math.sin(math.tau * q / 14) * 0.36) for q in range(14)], 'z', -1.67, -1.6, 'ClothBrown')
    for z, w, alto in ((-1.25, 0.92, 1.68), (-0.15, 1.0, 2.02), (0.72, 0.76, 2.0)):
        pts = []
        for q in range(15):
            u = min(range(41), key=lambda e: abs(lona(e / 40, 0.5)[2] - z)) / 40
            x, y, w_ = lona(u, q / 14)
            pts.append((x * 1.025, y + 0.02, z))
        tubo(p, pts, 0.017, 'Rope', 6)
        for s in (0, -1): tubo(p, [pts[s], (pts[s][0] * 1.03, 0.2, z * 0.7), (math.copysign(0.75, pts[s][0]), 0.12, z * 0.5)], 0.015, 'Rope', 5)
    for x in (-0.17, 0.17):
        a, d = Vector((x, 2.03, 1.3)), Vector((0, 0.4, 1)).normalized()
        p.cano([a, a + d * 0.55], 0.075, milicoEscuro, 14)
        p.cano([a + d * 0.5, a + d * 1.75], [0.05, 0.042], acoEscuro, 12)
        p.cano([a + d * 1.7, a + d * 1.78, a + d * 2.0], [0.045, 0.078, 0.07], acoEscuro, 12)
        for q in range(3): p.cano([a + d * (0.62 + q * 0.12), a + d * (0.66 + q * 0.12)], 0.062, acoEscuro, 12)

    def neve(u, v):
        x0, y0, z0 = lona(0.13 + u * 0.55, 0.27 + v * 0.46)
        t = min(u, 1 - u, v, 1 - v) * 5
        return (x0, y0 + 0.015 + 0.15 * math.sqrt(1 - (1 - min(1.0, t)) ** 2) * (1 + 0.3 * math.sin(u * 9 + v * 5)), z0)
    malhaFina(p, neve, 16, 10, 'Snow', 0.02, 'k')


@fino('tb_porta_blindada', 4.70, 0.95, 4.30, 'folha de porta blindada de correr, com roda, ferrolhos e faixa; frente em +z', frente=0.6, solido=[(-2.3, 0, -0.35, 2.3, 4.2, 0.3)])
def portaBlindada(p, rng, i):
    macio(p, -2.3, 0.12, -0.26, 2.3, 4.2, 0.14, milicoEscuro, 0.42, 0.05, 5, 2, 'z')
    macio(p, -2.02, 0.4, 0.13, 2.02, 3.92, 0.2, milico, 0.34, 0.03, 5, 2, 'z')
    for y in (1.05, 3.25): macio(p, -1.96, y - 0.14, 0.18, 1.96, y + 0.14, 0.3, milicoEscuro, 0.05, 0.02, 2, 1, 'z')
    for x in (-1.62, 1.62): macio(p, x - 0.12, 0.55, 0.18, x + 0.12, 3.75, 0.28, milicoEscuro, 0.05, 0.02, 2, 1, 'z')
    t = Pintura(p, -1.4, 0.52, 1.4, 0.84, 0.206)
    t.ret(0, 0, 1, 1, 'ClothBlack')
    for q in range(-1, 9): t.pol([(q * 0.125, 0), (q * 0.125 + 0.0625, 0), (q * 0.125 + 0.125, 1), (q * 0.125 + 0.0625, 1)], 'Hazard', False)
    p.torno([(0.52, 0.19), (0.52, 0.27), (0.44, 0.31), (0.0, 0.31)], acoEscuro, 24, (0, 2.15, 0), 'z')
    aro(p, (0, 2.15, 0.52), 0.56, 0.042, 'HullRed', 'z', 28, 8)
    p.torno([(0.12, 0.29), (0.12, 0.5), (0.16, 0.5), (0.16, 0.58), (0.0, 0.6)], acoClaro, 14, (0, 2.15, 0), 'z')
    for q in range(5): p.cano([(math.cos(math.tau * q / 5) * 0.12, 2.15 + math.sin(math.tau * q / 5) * 0.12, 0.53), (math.cos(math.tau * q / 5) * 0.55, 2.15 + math.sin(math.tau * q / 5) * 0.55, 0.52)], 0.028, 'HullRed', 8)
    for s in (-1, 1):
        for y in (0.9, 1.74, 2.56, 3.4):
            p.cano([(s * 1.72, y, 0.26), (s * 2.34, y, 0.26)], 0.075, acoClaro, 12)
            macio(p, s * 1.98 - 0.13, y - 0.13, 0.12, s * 1.98 + 0.13, y + 0.13, 0.36, acoEscuro, 0.03, 0.015, 2, 1, 'z')
        p.cano([(s * 0.5, 2.15, 0.27), (s * 1.62, 2.15, 0.27)], 0.05, acoClaro, 10)
        for y in (0.62, 3.68): rebites(p, [(s * x, y if y > 2 else 0.47, 0.2) for x in (0.5, 1.0, 1.5)], 'z', 0.035, acoClaro, 1, 'd', 8)
        p.torno([(0.16, -0.12), (0.2, -0.1), (0.2, 0.02), (0.16, 0.04)], acoEscuro, 16, (s * 1.5, 0.2, 0), 'z')
        for y in (1.0, 2.15, 3.3): macio(p, s * 1.1 - 0.9, y - 0.09, -0.34, s * 1.1 + 0.9, y + 0.09, -0.25, milico, 0.03, 0.02, 2, 1, 'z')
    p.texto(('B1', 'B2')[i % 2], (0, 3.56, 0.206), 0.42, 'EyeWhite')


@fino('tb_mapa_luz', 6.40, 0.34, 3.30, 'painel de parede com o mapa da região aceso, lâmpadas e legenda; base a 0,6 m', onde='parede', solido=None, luz=(0, 1.6, 1.0), brilho=('GhostBlue', 8.0, 1.6))
def mapaLuz(p, rng, i):
    macio(p, -3.2, 0, 0, 3.2, 3.3, 0.16, milicoEscuro, 0.08, 0.03, 3, 2, 'z')
    for x0, x1, y0, y1 in ((-3.08, 3.08, 3.06, 3.2), (-3.08, 3.08, 0.1, 0.42), (-3.08, -2.94, 0.42, 3.06), (2.94, 3.08, 0.42, 3.06)): cx(p, x0, y0, 0.15, x1, y1, 0.22, acoEscuro, 0.012)
    t = Pintura(p, -2.94, 0.42, 2.94, 3.06, 0.168)
    t.ret(0, 0, 1, 1, 'ClothNavy')
    for q in range(1, 10): t.traco([(q / 10, 0), (q / 10, 1)], 0.012, 'RoofBlue', False)
    for q in range(1, 5): t.traco([(0, q / 5), (1, q / 5)], 0.012, 'RoofBlue', False)
    t.sobe()
    forma = lambda k, r: [(0.5 + math.cos(a) * 0.39 * r * (1 + 0.11 * math.sin(a * 3 + 0.7) + 0.06 * math.sin(a * 7 + 2) + 0.03 * math.sin(a * 13 + k)), 0.5 + math.sin(a) * 0.4 * r * (1 + 0.12 * math.sin(a * 2 + 1.1) + 0.06 * math.sin(a * 5 + 1) + 0.03 * math.sin(a * 11 + k))) for a in (math.tau * q / 72 for q in range(44))]
    for k, (r, cor) in enumerate(((1.0, 'GlacierIce'), (0.965, 'IceDark'), (0.72, 'GlacierIce'), (0.69, 'WinterShade'), (0.44, 'GlacierIce'), (0.4, 'SnowMid'))): t.pol(forma(1, r) if k < 2 else [(u * 0.92 + 0.02 * k / 5, v * 0.9 + 0.07) for u, v in forma(1 + k // 2, r)], cor)
    t.traco([(0.2, 0.42), (0.3, 0.47), (0.42, 0.4), (0.55, 0.5), (0.7, 0.46), (0.8, 0.55)], 0.03, 'Hazard')
    t.traco([(0.42, 0.4), (0.44, 0.26), (0.52, 0.18)], 0.03, 'Hazard')
    t.traco([(0.55, 0.5), (0.52, 0.66), (0.6, 0.78)], 0.03, 'Hazard')
    for u, v, cor in ((0.2, 0.42, 'NadirRed'), (0.3, 0.47, 'LightBladeGreen'), (0.42, 0.4, 'LightBladeGreen'), (0.55, 0.5, 'HotSpark'), (0.8, 0.55, 'LightBladeGreen'), (0.52, 0.18, 'LightBladeGreen'), (0.6, 0.78, 'NadirRed'), (0.36, 0.7, 'LightBladeGreen'), (0.68, 0.28, 'HotSpark'), (0.74, 0.7, 'LightBladeGreen')):
        x, y = -2.94 + u * 5.88, 0.42 + v * 2.64
        p.torno([(0.06, 0.16), (0.06, 0.185), (0.045, 0.19)], acoClaro, 12, (x, y, 0), 'z')
        p.torno([(0.042, 0.18), (0.036, 0.205), (0.0, 0.215)], cor, 10, (x, y, 0), 'z', em='g')
    x, y = -2.94 + 0.55 * 5.88, 0.42 + 0.5 * 2.64
    for r in (0.34, 0.62): p.torno([(r - 0.012, 0.166), (r - 0.012, 0.18), (r + 0.012, 0.18), (r + 0.012, 0.166)], 'HotSpark', 36, (x, y, 0), 'z', tampas=(False, False), em='g')
    p.texto('BOREAL', (-2.45, 0.262, 0.224), 0.17, 'EyeWhite')
    for q in range(9):
        a = -1.2 + q * 0.46
        p.torno([(0.05, 0.21), (0.05, 0.24), (0.03, 0.27), (0.0, 0.275)], ('HullRed', acoClaro, 'Hazard')[q % 3], 10, (a, 0.27, 0), 'z')
    for s in (-1, 1):
        for y in (0.7, 2.7): macio(p, s * 3.16 - 0.05, y - 0.16, 0.02, s * 3.16 + 0.05, y + 0.16, 0.26, acoEscuro, 0.02, 0.01, 2, 1, 'z')
    p.cano([(-2.6, 3.24, 0.12), (-2.6, 3.24, 0.3), (2.6, 3.24, 0.3), (2.6, 3.24, 0.12)], 0.025, acoEscuro, 8, 0.05)


@fino('tb_estufa', 0.86, 1.02, 3.02, 'estufa a lenha feita de tambor, com chaminé que entra na parede; encoste', frente=0.8, luz=(0, 0.55, 0.75), brilho=('TorchGlow', 8.0, 2.0), solido=[(-0.4, 0, -0.45, 0.4, 1.1, 0.42)])
def estufaTambor(p, rng, i):
    macio(p, -0.42, 0, -0.42, 0.42, 0.07, 0.5, 'Brick', 0.03, 0.01, 2, 1, 'y')
    for x in (-0.24, 0.24):
        for z in (-0.18, 0.22): p.cano([(x * 1.15, 0.06, z * 1.15), (x, 0.3, z)], 0.024, acoEscuro, 8)
    p.torno([(0.0, 0.26), (0.28, 0.26), (0.31, 0.29), (0.31, 0.52), (0.325, 0.54), (0.31, 0.56), (0.31, 0.8), (0.325, 0.82), (0.31, 0.84), (0.31, 1.06), (0.33, 1.08), (0.33, 1.1), (0.0, 1.1)], 'SteelGrayDark', 18)
    macio(p, -0.17, 0.38, 0.27, 0.17, 0.7, 0.345, acoEscuro, 0.04, 0.012, 3, 1, 'z')
    macio(p, -0.125, 0.43, 0.335, 0.125, 0.65, 0.352, 'TorchGlow', 0.03, 0.004, 3, 1, 'z', 'g')
    for q in range(4): p.cano([(-0.09 + q * 0.06, 0.43, 0.36), (-0.09 + q * 0.06, 0.65, 0.36)], 0.009, acoEscuro, 6)
    p.cano([(0.17, 0.54, 0.35), (0.2, 0.54, 0.39), (0.2, 0.46, 0.41)], 0.012, acoClaro, 6)
    p.cano([(0, 1.08, -0.05), (0, 2.8, -0.05), (0, 2.8, -0.5)], 0.075, acoEscuro, 14, 0.16)
    for y in (1.12, 1.7, 2.3): p.torno([(0.085, y), (0.085, y + 0.05)], acoClaro, 14, (0, 0, -0.05))
    p.torno([(0.14, -0.5), (0.14, -0.47), (0.08, -0.46)], acoClaro, 16, (0, 2.8, 0), 'z')
    p.torno([(0.0, 1.1), (0.115, 1.1), (0.13, 1.13), (0.12, 1.24), (0.07, 1.3), (0.04, 1.31), (0.035, 1.34), (0.0, 1.345)], 'HullRed', 16, (0.15, 0, 0.1))
    tubo(p, [(0.04, 1.25, 0.1), (0.03, 1.4, 0.1), (0.27, 1.4, 0.1), (0.26, 1.25, 0.1)], 0.009, acoClaro, 6, 0.05)
    p.cano([(0.22, 1.18, 0.16), (0.3, 1.25, 0.22)], [0.026, 0.014], 'HullRed', 8)


@fino('tb_berco_foguete', 6.20, 6.20, 3.70, 'berço de lançamento vazio: anel, defletor de chama e quatro braços abertos', solido=[(-2.3, 0, -2.3, 2.3, 0.5, 2.3), (-0.55, 0, -3.05, 0.55, 3.4, -2.2), (-0.55, 0, 2.2, 0.55, 3.4, 3.05), (-3.05, 0, -0.55, -2.2, 3.4, 0.55), (2.2, 0, -0.55, 3.05, 3.4, 0.55)], centra='')
def bercoFoguete(p, rng, i):
    p.torno([(1.55, 0.0), (2.45, 0.0), (2.45, 0.36), (2.36, 0.46), (1.66, 0.46), (1.55, 0.38), (1.55, 0.0)], 'ConcreteDark', 40, tampas=(False, False))
    p.torno([(1.72, 0.45), (1.72, 0.56), (2.3, 0.56), (2.3, 0.45)], acoEscuro, 40, tampas=(False, False))
    p.torno([(1.56, 0.0), (1.2, 0.05), (0.7, 0.26), (0.34, 0.72), (0.1, 1.15), (0.0, 1.2)], 'SteelGrayDark', 24)
    for q in range(20):
        a = math.tau * (q + 0.5) / 20
        p.torno([(0.05, 0.555), (0.05, 0.62), (0.0, 0.64)], acoClaro, 6, (math.cos(a) * 2.01, 0, math.sin(a) * 2.01))
    for q in range(4):
        a = math.tau * q / 4
        d, l = Vector((math.cos(a), 0, math.sin(a))), Vector((-math.sin(a), 0, math.cos(a)))
        em = lambda r, y, s=0.0: d * r + l * s + Vector((0, y, 0))
        for s in (-0.34, 0.34):
            ripa(p, em(2.62, 0.0, s), em(2.72, 2.5, s), 0.16, 0.2, 'Hazard', 0.02)
            ripa(p, em(3.02, 0.05, s), em(2.7, 1.9, s), 0.1, 0.12, 'Hazard', 0.012)
            ripa(p, em(2.6, 2.4, s), em(2.92, 3.62, s * 0.6), 0.13, 0.16, 'HullRed', 0.015)
        ripa(p, em(2.6, 0.12, -0.5), em(2.6, 0.12, 0.5), 0.24, 0.24, acoEscuro, 0.02)
        p.cano([em(2.68, 2.42, -0.48), em(2.68, 2.42, 0.48)], 0.085, acoClaro, 14)
        ripa(p, em(2.93, 3.58, -0.36), em(2.93, 3.58, 0.36), 0.3, 0.14, 'Rubber', 0.02)
        p.cano([em(2.92, 0.5), em(2.84, 1.7)], 0.09, acoEscuro, 12)
        p.cano([em(2.84, 1.6), em(2.8, 2.9)], 0.05, acoClaro, 12)
        ripa(p, em(2.8, 2.86, -0.26), em(2.8, 2.86, 0.26), 0.12, 0.1, acoEscuro, 0.012)
        ripa(p, em(2.94, 0.5, -0.4), em(2.94, 0.5, 0.4), 0.12, 0.14, acoEscuro, 0.012)
    for q in range(3):
        a = math.tau * (q + 0.62) / 3.4
        c, s = math.cos(a), math.sin(a)
        tubo(p, [(c * 1.9, 0.5, s * 1.9), (c * 2.0, 0.95, s * 2.0), (c * 2.45, 0.8, s * 2.45), (c * 2.75, 0.06, s * 2.75), (c * 2.9 + 0.2, 0.05, s * 2.9 - 0.2)], 0.05, 'Rubber', 8, 0.2)


@fino('tb_caixa_livre', 1.50, 0.90, 0.92, 'caixote comprido aberto com palha e o molde vazio do que foi embora', variantes=2)
def caixaLivre(p, rng, i):
    for z in (-0.41, 0.41):
        for q in range(3): cx(p, -0.74, 0.08 + q * 0.21, z - 0.018, 0.74, 0.275 + q * 0.21, z + 0.018, ('PlankLight', 'WoodLight', 'PlankLight')[q], 0.006)
    for x in (-0.722, 0.722):
        for q in range(3): cx(p, x - 0.018, 0.08 + q * 0.21, -0.39, x + 0.018, 0.275 + q * 0.21, 0.39, ('WoodLight', 'PlankLight', 'WoodLight')[q], 0.006)
    cx(p, -0.72, 0.05, -0.4, 0.72, 0.1, 0.4, 'PlankDark', 0.006)
    for x in (-0.55, 0.55):
        cx(p, x - 0.06, 0.0, -0.42, x + 0.06, 0.06, 0.42, 'PlankDark', 0.006)
        for z in (-0.44, 0.44): cx(p, x - 0.05, 0.05, z - 0.012, x + 0.05, 0.71, z + 0.012, milico, 0.004)

    def palha(u, v):
        x, z = -0.7 + 1.4 * u, -0.39 + 0.78 * v
        cava = math.exp(-((z / 0.2) ** 2)) * suaveNeve((0.62 - abs(x)) / 0.15)
        return (x, 0.56 + 0.05 * math.sin(x * 23 + z * 9) * math.sin(z * 31) - 0.26 * cava, z)
    malhaFina(p, palha, 18, 12, 'Hay', 0.02)
    ripa(p, (-0.62, 0.12, -0.52), (0.66, 0.9, -0.47), 0.02, 0.24, 'PlankLight', 0.005)
    p.texto(('FRAGIL', 'BOREAL')[i % 2], (0, 0.39, 0.4325), 0.14, 'ClothBlack')


@fino('tb_usina', 1.74, 4.30, 2.24, 'grupo gerador a diesel com alternador, radiador, escape e painel; comprido em z', frente=0.5)
def usina(p, rng, i):
    for x in (-0.5, 0.5):
        cx(p, x - 0.09, 0, -2.1, x + 0.09, 0.2, 2.1, acoEscuro, 0.012)
        for z in (-1.8, 0, 1.8): cx(p, x - 0.15, 0, z - 0.12, x + 0.15, 0.05, z + 0.12, acoClaro, 0.006)
    for z in (-1.7, 0.4): cx(p, -0.45, 0.06, z - 0.07, 0.45, 0.2, z + 0.07, acoEscuro, 0.01)
    macio(p, -0.46, 0.2, -0.75, 0.46, 0.62, 1.35, milicoEscuro, 0.08, 0.03, 3, 2, 'z')
    macio(p, -0.52, 0.6, -0.7, 0.52, 1.2, 1.3, milico, 0.05, 0.02, 2, 1, 'z')
    for k in range(4):
        z = -0.42 + k * 0.48
        macio(p, -0.36, 1.18, z - 0.19, 0.36, 1.46, z + 0.19, milicoEscuro, 0.05, 0.03, 3, 2, 'y')
        for x in (-0.2, 0.2): p.torno([(0.05, 1.45), (0.05, 1.5), (0.028, 1.53), (0.0, 1.535)], 'Brass', 8, (x, 0, z))
        p.cano([(0.5, 1.02, z), (0.68, 1.02, z), (0.68, 1.12, z)], 0.055, 'Rust', 10, 0.06)
        for y in (0.78, 0.98): paraf(p, -0.52, y, z + 0.1, 0.02, acoClaro, 'x', -1)
        p.cano([(-0.36, 1.32, z), (-0.6, 1.24, z), (-0.6, 0.85, z)], 0.012, 'CopperWorn', 6, 0.05)
    p.cano([(0.68, 1.12, -0.6), (0.68, 1.12, 1.22), (0.68, 1.6, 1.22), (0.68, 2.2, 1.22)], 0.09, 'Rust', 12, 0.12)
    p.torno([(0.09, 1.55), (0.15, 1.58), (0.15, 1.98), (0.09, 2.01)], 'Rust', 14, (0.68, 0, 1.22))
    p.cano([(-0.6, 0.85, -0.5), (-0.6, 0.85, 1.12)], 0.045, acoClaro, 10)
    p.torno([(0.42, -0.78), (0.46, -0.82), (0.46, -1.68), (0.4, -1.84), (0.2, -1.88), (0.0, -1.88)], acoClaro, 22, (0, 0.78, 0), 'z')
    for k in range(6): p.torno([(0.475, -0.95 - k * 0.12), (0.475, -0.99 - k * 0.12)], acoEscuro, 22, (0, 0.78, 0), 'z', tampas=(True, True))
    macio(p, -0.3, 0.2, -1.6, 0.3, 0.42, -0.95, acoEscuro, 0.03, 0.01, 2, 1, 'y')
    cx(p, -0.62, 0.2, 1.62, 0.62, 1.5, 1.92, milicoEscuro, 0.03)
    for k in range(9): cx(p, -0.54, 0.32 + k * 0.125, 1.9, 0.54, 0.38 + k * 0.125, 1.95, acoClaro, 0.004)
    p.cano([(0, 1.24, 1.28), (0, 1.38, 1.45), (0, 1.38, 1.7)], 0.07, 'Rubber', 10, 0.08)
    p.torno([(0.34, 1.42), (0.38, 1.44), (0.38, 1.5), (0.34, 1.52)], acoEscuro, 20, (0, 0.8, 0), 'z')
    for k in range(6):
        a = math.tau * k / 6
        ripa(p, (math.cos(a) * 0.05, 0.8 + math.sin(a) * 0.05, 1.5), (math.cos(a) * 0.44, 0.8 + math.sin(a) * 0.44, 1.53), 0.12, 0.012, 'Hazard', 0.003)
    p.torno([(0.09, 1.34), (0.09, 1.58), (0.0, 1.6)], acoClaro, 12, (0, 0.8, 0), 'z')
    for x in (-0.2, 0.2): cx(p, x - 0.03, 1.1, -1.42, x + 0.03, 1.32, -1.36, acoEscuro, 0.004)
    macio(p, -0.42, 1.3, -1.56, 0.42, 1.95, -1.22, milicoEscuro, 0.04, 0.02, 2, 1, 'y')
    for q, s in ((-1, -1),):
        for k, x in enumerate((-0.24, 0.0, 0.24)): manometro(p, x, 1.74, -1.215, 0.08, -50 + k * 45)
        for k in range(5): p.torno([(0.024, -1.225), (0.024, -1.2), (0.0, -1.19)], ('LightBladeGreen', 'NadirRed', 'HotSpark', 'LightBladeGreen', 'LightBladeGreen')[k], 8, (-0.28 + k * 0.14, 1.5, 0), 'z', em='g')
    p.cano([(-0.3, 1.32, -1.4), (-0.55, 1.1, -1.4), (-0.62, 0.3, -1.3), (-0.62, 0.04, -1.8)], 0.035, 'Rubber', 8, 0.1)


@fino('tb_calha', 1.30, 0.26, 0.17, 'calha de luz de teto com dois tubos', onde='teto', solido=None, luz=(0, -1.0, 0))
def calha(p, rng, i):
    p.prisma([(-0.13, 0.03), (-0.13, 0.055), (-0.06, 0.12), (0.06, 0.12), (0.13, 0.055), (0.13, 0.03), (0.05, 0.075), (-0.05, 0.075)][::-1], 'x', -0.65, 0.65, milico)
    for z in (-0.055, 0.055): p.cano([(-0.6, 0.042, z), (0.6, 0.042, z)], 0.018, 'Flash', 6, em='g')
    for x in (-0.625, 0.625): cx(p, x - 0.02, 0.012, -0.1, x + 0.02, 0.09, 0.1, acoEscuro, 0.004)
    for x in (-0.45, 0.45): p.cano([(x, 0.11, 0), (x, 0.17, 0)], 0.012, acoEscuro, 6)


@fino('tb_luz_parede', 0.24, 0.24, 0.32, 'tartaruga de parede com vidro e grade; base a 2 m ou mais', onde='parede', solido=None, luz=(0, 0.12, 0.5), brilho=('PlasterCream', 10.0, 2.2), fora=True)
def luzParede(p, rng, i):
    p.prisma([(math.cos(math.tau * q / 12) * 0.12, 0.16 + math.sin(math.tau * q / 12) * 0.16) for q in range(12)], 'z', 0, 0.06, acoEscuro)
    p.aneis([[(math.cos(math.tau * q / 12) * r, 0.16 + math.sin(math.tau * q / 12) * r * 1.33, z) for q in range(12)] for r, z in ((0.092, 0.055), (0.088, 0.13), (0.055, 0.185))], 'Flash', em='g')
    for y in (0.08, 0.16, 0.24): p.cano([(-0.105, y, 0.05), (-0.09, y, 0.15), (0, y, 0.215), (0.09, y, 0.15), (0.105, y, 0.05)], 0.009, acoEscuro, 5)
    p.cano([(0, 0.01, 0.05), (0, 0.05, 0.17), (0, 0.16, 0.222), (0, 0.27, 0.17), (0, 0.31, 0.05)], 0.009, acoEscuro, 5)


@fino('tb_cerca', 3.20, 0.46, 2.34, 'três metros de cerca militar: mourões de concreto com ponta virada e arame farpado', fora=True, solido=[(-1.5, 0, -0.05, 1.5, 2.0, 0.05)], pegada=(-1.5, 0, -0.05, 1.5, 2.1, 0.05), centra='', variantes=3)
def cercaMilitar(p, rng, i):
    for x in (-1.5, 1.5)[:2 if i == 2 else 1]:
        ripa(p, (x, -0.25, 0), (x, 1.86, 0), 0.15, 0.15, 'Concrete', 0.02)
        ripa(p, (x, 1.8, 0), (x, 2.22, 0.32), 0.13, 0.13, 'Concrete', 0.02)
        p.torno([(0.0, 2.22), (0.08, 2.225), (0.085, 2.28), (0.05, 2.33), (0.0, 2.34)], 'Snow', 8, (x, 0, 0.31))
    for y, z in ((0.3, 0.08), (0.75, 0.08), (1.2, 0.08), (1.65, 0.08), (2.0, 0.19), (2.16, 0.31)):
        p.cano([(-1.5, y, z), (0, y - 0.03, z), (1.5, y, z)], 0.0085, acoClaro, 3)
        for k in range(2):
            x = -0.75 + k * 1.5 + rng.uniform(-0.08, 0.08)
            p.cano([(x - 0.035, y - 0.045, z - 0.03), (x + 0.035, y + 0.02, z + 0.03)], 0.006, acoClaro, 3)
    if i == 1:
        cx(p, -0.45, 1.1, 0.085, 0.45, 1.62, 0.105, 'Hazard', 0.006)
        p.texto('ALTO', (0, 1.4, 0.108), 0.17, 'ClothBlack')
        p.texto('ÁREA MILITAR', (0, 1.21, 0.108), 0.085, 'ClothBlack')


@fino('tb_sacos', 2.10, 0.52, 0.80, 'mureta de sacos de areia com neve em cima', fora=True, variantes=2)
def sacosNeve(p, rng, i):
    for fila in range(3):
        n = 4 if fila % 2 == 0 else 3
        for q in range(n):
            x, y = (q - (n - 1) / 2) * 0.52 + rng.uniform(-0.02, 0.02), 0.12 + fila * 0.215
            w, h, d = 0.27, 0.125, 0.21 + rng.uniform(-0.01, 0.015)
            z = rng.uniform(-0.02, 0.02)
            p.aneis([[(x + t * w, y + math.sin(math.tau * k / 8 + 0.39) * h * r, z + math.cos(math.tau * k / 8 + 0.39) * d * r) for k in range(8)] for t, r in ((-1, 0.55), (-0.72, 1.0), (0.72, 1.0), (1, 0.55))], ('Canvas', 'KhakiDark', 'Canvas')[(q + fila + i) % 3], liso=True)

    def neve(u, v):
        t = min(1.0, min(u, 1 - u) * 7, min(v, 1 - v) * 3)
        return (-0.8 + 1.6 * u, 0.62 + 0.13 * math.sqrt(1 - (1 - t) ** 2) * (1 + 0.25 * math.sin(u * 11 + i)), -0.2 + 0.4 * v)
    malhaFina(p, neve, 10, 5, 'Snow', 0.03)


@fino('tb_pinheiro', 3.6, 3.6, 7.0, 'pinheiro com neve nos galhos', fora=True, centra='', solido=[(-0.2, 0, -0.2, 0.2, 5.0, 0.2)], pegada=(-0.5, 0, -0.5, 0.5, 6.5, 0.5), variantes=3)
def pinheiroNeve(p, rng, i):
    alto = (7.0, 5.9, 6.5)[i % 3]
    p.cano([(0, -0.4, 0), (0.03, alto * 0.5, 0.02), (0, alto * 0.93, 0)], [0.19, 0.12, 0.03], 'BarkGray', 8)
    camadas, n = 6, 10
    for k in range(camadas):
        t = k / (camadas - 1)
        r, y, queda_ = (1.72 - 1.32 * t) * (alto / 7.0), alto * (0.16 + 0.68 * t), 0.62 - 0.3 * t
        gira = rng.uniform(0, 1)
        raio = [r * (1.0 if q % 2 == 0 else 0.66) * rng.uniform(0.9, 1.1) for q in range(n)]
        ponta = lambda q, f, h: (math.cos(math.tau * (q + gira) / n) * raio[q] * f, y + h, math.sin(math.tau * (q + gira) / n) * raio[q] * f)
        topo = queda_ + alto * 0.12
        p.aneis([[ponta(q, 0.12, queda_ * 0.55) for q in range(n)], [ponta(q, 1.0, 0.0) for q in range(n)], [ponta(q, 0.97, 0.07) for q in range(n)], [ponta(q, 0.45, queda_ * 0.72) for q in range(n)], [ponta(q, 0.06, topo) for q in range(n)]], ('PineDark', 'PineMid')[k % 2])
        p.aneis([[ponta(q, 0.3, queda_ * 0.6) for q in range(n)], [ponta(q, 0.86, 0.16 - 0.05 * (q % 2)) for q in range(n)], [ponta(q, 0.8, 0.27) for q in range(n)], [ponta(q, 0.42, queda_ * 0.72 + 0.13) for q in range(n)], [ponta(q, 0.07, topo + 0.05) for q in range(n)]], 'Snow')


if __name__ == '__main__': trabalha(__file__, {'tb_bunker': ['tb_canhao_lona', 'tb_porta_blindada', 'tb_mapa_luz', 'tb_estufa', 'tb_berco_foguete', 'tb_caixa_livre', 'tb_usina', 'tb_calha', 'tb_luz_parede', 'tb_cerca', 'tb_sacos', 'tb_pinheiro']})
