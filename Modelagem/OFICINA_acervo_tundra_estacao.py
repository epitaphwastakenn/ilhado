from OFICINA_acervo_forma_lazer import *
from OFICINA_acervo_forma_casa import *
import OFICINA_acervo_forma as fm

laranja, branco, vidroEscuro, aco, acoClaro, preto = 'JumpOrange', 'EyeWhite', 'CharLens', 'SteelGrayDark', 'SteelGrayLight', 'Rubber'


def neveSobre(p, x0, x1, z0, z1, y, h=0.12, r=0.2):
    macio(p, x0, y, z0, x1, y + h, z1, 'Snow', r=min(r, (x1 - x0) * 0.45, (z1 - z0) * 0.45), ch=h * 0.9, seg=3, baixo=0.0)


def gelo(p, x0, x1, r, y, z, n=9, corte=False, semente=0):
    tons = ('GlacierIce', 'Ice', 'Ice', 'GlacierIce', 'Frost', 'SnowMid')
    passo = (x1 - x0) / n
    tor(p, [(r * (1.0 if q % 2 else 0.985), x0 + passo * q) for q in range(n + 1)], lambda i, q: tons[(i * 3 + semente) % 6], 10, (0, y, z), 'x')


def pano(p, x, y, z, w, h, cor, em='k', faixa=None, onda=0.05):
    malhaFina(p, lambda u, v: (x + (u - 0.5) * w * (0.86 + 0.14 * v), y - h * v, z + math.sin(u * 9.0) * onda * v), 8, 5, cor, 0.02, em)


@fino('te_testemunhos', 2.4, 0.62, 2.16, 'estante de testemunhos de gelo em tubos, etiquetada; encostar na parede', variantes=3)
def testemunhos(p, rng, i):
    for x in (-1.17, 1.17):
        for z in (-0.27, 0.27): cx(p, x - 0.03, 0, z - 0.03, x + 0.03, 2.14, z + 0.03, aco, 0.006)
        for y in (0.14, 1.1, 2.06): cx(p, x - 0.02, y, -0.25, x + 0.02, y + 0.05, 0.25, aco, 0)
        ripa(p, (x, 0.2, -0.25), (x, 1.06, 0.25), 0.03, 0.02, acoClaro, 0, 'd')
        ripa(p, (x, 1.18, -0.25), (x, 2.02, 0.25), 0.03, 0.02, acoClaro, 0, 'd')
    for q in range(5):
        y = 0.2 + q * 0.38
        cx(p, -1.15, y, -0.27, 1.15, y + 0.03, 0.29, acoClaro, 0.005)
        for k in range(3):
            z = -0.17 + k * 0.17
            if rng.random() < 0.1: continue
            comp = rng.uniform(1.86, 2.16)
            a = -comp / 2 + rng.uniform(-0.04, 0.04)
            aberto = rng.random() < 0.34
            if aberto: gelo(p, a, a + comp, 0.07, y + 0.1, z, 9, semente=q * 5 + k + i)
            else:
                tor(p, [(0.072, a), (0.072, a + comp)], ('WinterShade', 'Airliner', 'DeepPale')[(q + k + i) % 3], 9, (0, y + 0.103, z), 'x')
                for s in (a, a + comp - 0.05): tor(p, [(0.079, s), (0.079, s + 0.05)], laranja if (q + i) % 3 else 'LabTeal', 9, (0, y + 0.109, z), 'x', em='d')
            tor(p, [(0.0785, a + 0.22), (0.0785, a + 0.4)], 'Paper', 9, (0, y + 0.103, z), 'x', (False, False), 'd')
    for q in range(5): cx(p, -0.2, 0.196 + q * 0.38, 0.288, 0.2, 0.234 + q * 0.38, 0.298, laranja, 0, 'd')
    cx(p, -1.2, 2.1, -0.3, 1.2, 2.16, 0.3, aco, 0.01)


@fino('te_serra_gelo', 2.3, 0.86, 1.75, 'bancada fria com serra de fita e um testemunho sendo fatiado; trabalha em +z')
def serraGelo(p, rng, i):
    for x in (-1.05, 1.05):
        for z in (-0.33, 0.33): cx(p, x - 0.035, 0, z - 0.035, x + 0.035, 0.86, z + 0.035, aco, 0.006)
    cx(p, -1.1, 0.22, -0.36, 1.1, 0.26, 0.36, acoClaro, 0.005)
    macio(p, -1.14, 0.86, -0.42, 1.14, 0.92, 0.42, 'WinterShade', 0.03)
    for s in (-1, 1): ripa(p, (-0.95, 0.97, 0.02 + s * 0.1), (0.98, 0.97, 0.02 + s * 0.1), 0.03, 0.1, acoClaro)
    gelo(p, -0.92, 0.2, 0.09, 1.02, 0.02, 12)
    gelo(p, 0.36, 0.66, 0.09, 1.02, 0.02, 4, semente=2)
    gelo(p, 0.7, 0.74, 0.09, 1.02, 0.02, 1, semente=3)
    macio(p, 0.16, 0.92, -0.4, 0.46, 1.72, -0.2, laranja, 0.05)
    macio(p, 0.16, 1.44, -0.22, 0.46, 1.72, 0.26, laranja, 0.05)
    tor(p, [(0.1, -0.02), (0.1, 0.012)], aco, 14, (0.312, 1.58, 0.274), 'z', em='d')
    cx(p, 0.305, 0.92, 0.12, 0.315, 1.46, 0.15, acoClaro, 0, 'd')
    cx(p, 0.2, 1.5, 0.255, 0.42, 1.6, 0.268, 'Hazard', 0, 'd')
    for k in range(5): tor(p, [(0.07, 0), (0.07, 0.022)], ('GlacierIce', 'Ice', 'Frost')[k % 3], 12, (-0.98 + k * 0.17, 0.262, 0.05 + 0.04 * (k % 2)), 'y')
    macio(p, -0.85, 0.262, -0.28, -0.25, 0.5, -0.06, branco, 0.03)
    cx(p, -0.2, 0.92, 0.26, 0.02, 0.935, 0.39, 'Paper', 0, 'd')
    tubo(p, [(-1.0, 0.92, -0.34), (-1.0, 1.36, -0.34), (-0.72, 1.5, -0.12)], 0.016, aco, 6, 0.08, em='d')
    tor(p, [(0.03, 0.06), (0.1, -0.05)], laranja, 10, (-0.7, 1.46, -0.1), 'y', em='d')
    tor(p, [(0.08, -0.052), (0.08, -0.045)], 'Flash', 10, (-0.7, 1.46, -0.1), 'y', em='g')


def curvaDe(pts, k=5): return spline([Vector(q) for q in pts], k)


def membro(poe, linha, raios, n, perto, semente=1, aneis=10, placa=0.1, quilha=0.0):
    m = len(linha) - 1
    def em(t):
        u = min(m - 1e-6, max(0.0, t * m))
        q = int(u)
        return linha[q].lerp(linha[q + 1], u - q), raios[q] + (raios[q + 1] - raios[q]) * (u - q)
    fases = ((0.0, 1 - placa * 0.9), (0.3, 1.0), (0.72, 1 + placa * 0.8), (0.93, 1 + placa))
    voltas = [((a + f + (0.16 * math.sin(a * 2.3 + semente) if a else 0)) / aneis, e * (1 + 0.03 * math.sin(a * 3.1 + semente) * (q > 0)), q) for a in range(aneis) for q, (f, e) in enumerate(fases)] + [(1.0, 1 - placa * 0.9, 0)]
    linhas = []
    for t, e, fase in voltas:
        (p, raio), (a, _), (d, _) = em(t), em(t - 0.02), em(t + 0.02)
        eixo = (d - a).normalized()
        frente = Vector((0, 0.3, 1))
        u = (frente - eixo * frente.dot(eixo)).normalized()
        w = eixo.cross(u)
        raio *= e * (1 + 0.05 * math.sin(t * 17 + semente))
        linhas.append((p, [p + (u * math.cos(math.tau * k / n) * (1 + quilha * max(0.0, math.cos(math.tau * k / n - 1.25)) ** 9) + w * math.sin(math.tau * k / n) * (1 + quilha * max(0.0, math.cos(math.tau * k / n - 1.25)) ** 9)) * raio * (1 + 0.035 * math.sin(k * 2.7 + fase + semente)) for k in range(n)], fase))
    for (p, a, fase), (q, c, _) in zip(linhas, linhas[1:]):
        meio = (p + q) / 2
        for k in range(n):
            g = (a[k], a[(k + 1) % n], c[(k + 1) % n], c[k])
            centro = (g[0] + g[1] + g[2] + g[3]) / 4
            fora = centro - meio
            claro = fora.normalized().dot(Vector((0.1, 0.42, 0.9)))
            t, mancha = perto(centro.z), math.sin(centro.x * 7.3 + centro.y * 5.1 + semente) + math.sin(centro.y * 11.7 - centro.x * 3.3)
            if fase == 3: cor = 'DeepBlack'
            elif t > 0.62: cor = 'DeepSkin' if fase == 2 and claro > 0.93 and mancha > -0.3 else 'DeepSkinDark' if claro > 0.35 and mancha > -0.9 else 'DeepBlue'
            elif t > 0.3: cor = 'DeepSkinDark' if fase == 2 and claro > 0.7 else 'DeepBlue' if claro > 0.0 or mancha > 0.6 else 'DeepBlack'
            else: cor = 'DeepBlue' if fase == 2 and claro > 0.2 else 'DeepBlack'
            poe(list(g), cor, fora)
    poe(linhas[0][1], 'DeepBlack', linhas[0][0] - linhas[1][0])
    poe(linhas[-1][1], 'DeepBlack', linhas[-1][0] - linhas[-2][0])


def viraP(k):
    def poe(pts, cor, fora):
        q = [Vector(v) for v in pts]
        n = sum(((q[i] - q[0]).cross(q[i + 1] - q[0]) for i in range(1, len(q) - 1)), Vector())
        if n.length > 1e-9: k.face(q if n.dot(Vector(fora)) > 0 else q[::-1], cor)
    return poe


@fino('te_bloco_gelo', 2.7, 1.6, 2.24, 'bloco serrado da parede de gelo, com um pedaço do bicho congelado dentro; a ponta cortada aparece em +x', luz=(0, 1.3, 1.0), brilho=('LumeCyan', 5.0, 1.0))
def blocoGelo(p, rng, i):
    for x in (-1.05, 0, 1.05):
        cx(p, x - 0.07, 0.32, -0.66, x + 0.07, 0.46, 0.66, laranja, 0.012)
        for z in (-0.56, 0.56):
            cx(p, x - 0.05, 0.06, z - 0.05, x + 0.05, 0.34, z + 0.05, laranja, 0.008)
            cx(p, x - 0.11, 0, z - 0.11, x + 0.11, 0.06, z + 0.11, aco, 0.01)
    for z in (-0.56, 0.56): cx(p, -1.25, 0.34, z - 0.05, 1.25, 0.45, z + 0.05, laranja, 0.01)
    macio(p, -1.3, 0.45, -0.72, 1.3, 0.53, 0.72, acoClaro, 0.05)
    for a, e, c, d in ((-1.3, 1.3, 0.69, 0.72), (-1.3, 1.3, -0.72, -0.69), (-1.3, -1.27, -0.69, 0.69), (1.27, 1.3, -0.69, 0.69)): cx(p, a, 0.53, c, e, 0.6, d, acoClaro, 0)
    poe, vidro = viraP(p.k), viraP(p.v)
    y0, y1, ch = 0.535, 2.1, 0.24
    planta = [(-1.1, 0.55), (-1.1, -0.57 + ch), (-1.1 + ch, -0.57), (1.1 - ch, -0.57), (1.1, -0.57 + ch), (1.1, 0.55)]
    for (a, c), (d, e) in zip(planta, planta[1:]):
        fora = Vector(((a + d) / 2, 0, (c + e) / 2))
        for q in range(14):
            v0, v1 = y0 + (y1 - y0) * q / 14, y0 + (y1 - y0) * (q + 1) / 14
            poe([(a, v0, c), (d, v0, e), (d, v1, e), (a, v1, c)], ('GlacierIce', 'Ice', 'Frost', 'Ice')[q % 4], fora)
            poe([(a * 0.985, v0, c * 0.97), (d * 0.985, v0, e * 0.97), (d * 0.985, v1, e * 0.97), (a * 0.985, v1, c * 0.97)], 'IceDark' if q < 11 else 'Ice', -fora)
    poe([(x, y0, z) for x, z in planta], 'Ice', (0, 1, 0))
    frente = lambda u, h: Vector((u, h, 0.57 + 0.03 * math.sin(u * 4 + h * 3) - (0.02 if abs(u) > 1.09 else 0)))
    topo = lambda u, z: Vector((u, y1 + (0.035 * math.sin(u * 3 + z * 4) if abs(u) < 0.8 and -0.5 < z < 0.5 else 0), z))
    n = 40
    for monta, fora, (cu, cv), (mu, mv), (ru, rv), dobra in ((frente, Vector((0, 0, 1)), (-0.05, 1.3), (1.1, (y1 - y0) / 2), (0.86, 0.6), 0.0), (topo, Vector((0, 1, 0)), (0.0, 0.0), (1.1, 0.57), (0.72, 0.3), 2.0)):
        meioU, meioV = (0.0, (y0 + y1) / 2) if dobra == 0 else (0.0, 0.0)
        janela_, quadro_ = [], []
        for q in range(n):
            a = math.tau * q / n
            e = 1 + 0.13 * math.sin(a * 3 + 1 + dobra) + 0.08 * math.sin(a * 7 + dobra) + rng.uniform(-0.05, 0.05)
            janela_.append((cu + math.cos(a) * ru * e, cv + math.sin(a) * rv * e))
            k = min(mu / max(1e-6, abs(math.cos(a))), mv / max(1e-6, abs(math.sin(a))))
            u, v = math.cos(a) * k, math.sin(a) * k
            if dobra and v < -0.33: u = max(-1.1 + (-0.33 - v), min(1.1 - (-0.33 - v), u))
            quadro_.append((meioU + u, meioV + v))
        faixa = lambda q, t: tuple(janela_[q][w] + (quadro_[q][w] - janela_[q][w]) * t for w in (0, 1))
        niveis = (0.0, 0.16, 0.45, 1.0)
        for q in range(n):
            d = (q + 1) % n
            vidro([monta(cu, cv), monta(*janela_[q]), monta(*janela_[d])], 'Glass', fora)
            for c, (t0, t1) in enumerate(zip(niveis, niveis[1:])):
                g = [monta(*faixa(q, t0)), monta(*faixa(d, t0)), monta(*faixa(d, t1)), monta(*faixa(q, t1))]
                poe(g, (('Ice', 'GlacierIce'), ('GlacierIce', 'Frost'), ('SnowMid', 'Frost', 'Snow' if dobra else 'GlacierIce'))[c][(q * 2 + c) % (3 if c == 2 else 2)], fora)
                poe([v - fora * 0.02 for v in g], 'Ice', -fora)
        if dobra == 0: dentroDa = lambda u, h: math.hypot((u + 0.05) / 0.86, (h - 1.3) / 0.6) < 0.82
    for z, r_ in ((0.3, 0.92), (0.02, 0.8)): vidro([(math.cos(math.tau * q / 14) * r_, 1.3 + math.sin(math.tau * q / 14) * r_ * 0.76, z) for q in range(14)], 'Glass', (0, 0, 1))
    linha = curvaDe([(1.09, 1.315, 0.0), (0.72, 1.36, 0.03), (0.3, 1.66, 0.06), (-0.22, 1.72, 0.14), (-0.66, 1.42, 0.24), (-0.62, 1.0, 0.33), (-0.28, 0.92, 0.38), (-0.14, 1.12, 0.4)], 5)
    n = len(linha) - 1
    membro(poe, linha, [0.25 * (1 - q / n) ** 0.75 + 0.03 for q in range(n + 1)], 12, lambda z: min(1.0, max(0.0, 0.42 + z * 1.5)), 5, aneis=12, placa=0.13)
    for r_, cor, sai in ((0.262, 'DeepBlack', 0.004), (0.225, 'DeepMaw', 0.008), (0.15, 'AlienFleshDark', 0.012), (0.075, 'Bone', 0.016)): poe([(1.1 + sai, 1.315 + math.sin(math.tau * q / 14) * r_, math.cos(math.tau * q / 14) * r_) for q in range(14)], cor, (1, 0, 0))
    for q in range(26):
        x, h, z = rng.uniform(-0.75, 0.7), rng.uniform(0.85, 1.85), rng.choice((0.3, 0.02, 0.565))
        if math.hypot(x, (h - 1.3) / 0.76) < 0.72: p.bola((x, h, z), rng.uniform(0.012, 0.03), 'Frost', 0)
    for a, rumo in (((-0.3, 1.5), 2.3), ((0.2, 1.45), -1.0), ((-0.5, 1.15), 3.6), ((0.45, 1.5), 0.6)):
        u, h = a
        for q in range(5):
            rumo += rng.uniform(-0.5, 0.5)
            uu, hh = u + math.cos(rumo) * 0.13, h + math.sin(rumo) * 0.13
            e, g = 0.011 * (1 - q / 5), 0.011 * (1 - (q + 1) / 5) + 0.001
            ox, oh = -math.sin(rumo), math.cos(rumo)
            if dentroDa(uu, hh): poe([frente(u - ox * e, h - oh * e) + Vector((0, 0, 0.007)), frente(uu - ox * g, hh - oh * g) + Vector((0, 0, 0.007)), frente(uu + ox * g, hh + oh * g) + Vector((0, 0, 0.007)), frente(u + ox * e, h + oh * e) + Vector((0, 0, 0.007))], 'White', (0, 0, 1))
            u, h = uu, hh
    for x in (-0.66, 0.66):
        for z in (-0.6, 0.63): ripa(p, (x, 0.53, z), (x, 2.15, z), 0.07, 0.015, 'Hazard', 0, 'd')
        ripa(p, (x, 2.155, -0.6), (x, 2.155, 0.63), 0.07, 0.015, 'Hazard', 0, 'd')
    for q in range(9):
        x = -1.2 + q * 0.3 + rng.uniform(-0.08, 0.08)
        tor(p, [(0.03, 0.47), (0.018, 0.47 - rng.uniform(0.1, 0.18)), (0.003, 0.47 - rng.uniform(0.2, 0.3))], 'GlacierIce', 6, (x, 0, 0.7), 'y', em='d')
    for x, z, w in ((-0.7, 0.72, 0.16), (0.35, 0.74, 0.2)): tor(p, [(w, 0.0), (w * 0.85, 0.015), (w * 0.4, 0.022)], 'Ice', 10, (x, 0, z - 0.12), 'y')
    cx(p, 0.9, 0.34, 0.6, 1.24, 0.5, 0.735, 'Paper', 0, 'd')
    p.texto('3021 M', (1.07, 0.42, 0.738), 0.07, 'NadirRed', em='d')


@fino('te_andaime', 2.0, 0.95, 3.5, 'andaime de tubo com plataforma, escada e serra de gelo em cima; frente em +z', solido=[(-0.97, 2.2, -0.42, 0.97, 2.35, 0.42), (-0.97, 0, -0.45, -0.88, 3.3, 0.45), (0.88, 0, -0.45, 0.97, 3.3, 0.45)], centra='')
def andaime(p, rng, i):
    for x in (-0.92, 0.92):
        for z in (-0.4, 0.4):
            tor(p, [(0.09, 0), (0.09, 0.02), (0.03, 0.03), (0.03, 3.32), (0.034, 3.34)], acoClaro, 8, (x, 0, z))
        for y in (0.3, 1.2, 2.1, 2.9, 3.28): ripa(p, (x, y, -0.4), (x, y, 0.4), 0.045, 0.045, 'Hazard', 0)
    for z in (-0.4, 0.4):
        for y in (0.3, 2.16): ripa(p, (-0.92, y, z), (0.92, y, z), 0.045, 0.045, 'Hazard', 0)
    ripa(p, (-0.92, 0.3, -0.4), (0.92, 2.1, -0.4), 0.03, 0.03, acoClaro, 0)
    for y in (2.9, 3.28): ripa(p, (-0.92, y, 0.4), (0.92, y, 0.4), 0.04, 0.04, 'Hazard', 0)
    for q in range(4): ripa(p, (-0.96, 2.22, -0.33 + q * 0.22), (0.96, 2.22, -0.33 + q * 0.22), 0.2, 0.045, ('PlankLight', 'DeadWood')[q % 2], 0)
    for q in range(8): ripa(p, (0.5, 0.24 + q * 0.26, 0.43), (0.9, 0.24 + q * 0.26, 0.43), 0.03, 0.03, acoClaro, 0)
    for x in (0.5, 0.9): ripa(p, (x, 0, 0.43), (x, 2.3, 0.43), 0.04, 0.03, acoClaro, 0)
    macio(p, -0.5, 2.25, -0.14, -0.1, 2.43, 0.1, laranja, 0.04)
    cx(p, -0.14, 2.3, -0.035, 0.42, 2.4, -0.015, acoClaro, 0)
    macio(p, 0.26, 2.24, -0.08, 0.4, 2.31, 0.04, 'PlankLight', 0.01)
    tubo(p, [(-0.44, 2.4, 0.0), (-0.42, 2.52, 0.0), (-0.2, 2.52, 0.0), (-0.18, 2.4, 0.0)], 0.02, preto, 6, 0.04)
    tubo(p, [(-0.5, 2.32, 0.0), (-0.8, 2.27, 0.1), (-0.96, 2.2, 0.44), (-0.97, 1.0, 0.47), (-0.96, 0.03, 0.5)], 0.016, preto, 5, 0.08)


@fino('te_cadeira_caida', 0.9, 0.8, 0.52, 'cadeira moldada tombada para trás', solido=None)
def cadeiraCaida(p, rng, i):
    cor = laranja
    with p.frame(0, 0.262, 0.22, 24, -96, 0):
        malhaFina(p, lambda u, v: (lambda c: ((u - 0.5) * (0.46 - 0.06 * v), c.y + 0.05 * (2 * u - 1) ** 2, c.z))(suaveFina([(0, 0.44, 0.25), (0, 0.43, 0.05), (0, 0.44, -0.14), (0, 0.55, -0.2), (0, 0.82, -0.245)], 2)[min(8, round(v * 8))]), 4, 8, cor, 0.022)
        for s_ in (-1, 1):
            tubo(p, [(s_ * 0.23, 0, 0.23), (s_ * 0.18, 0.425, 0.17)], 0.014, aco, 6)
            tubo(p, [(s_ * 0.23, 0, -0.25), (s_ * 0.17, 0.425, -0.1)], 0.014, aco, 6)
            tubo(p, [(s_ * 0.18, 0.42, 0.17), (s_ * 0.17, 0.42, -0.1)], 0.014, aco, 6)
        for z in (0.17, -0.1): tubo(p, [(-0.18, 0.42, z), (0.18, 0.42, z)], 0.014, aco, 6)


def alface(p, x, y, z, r, tom, n=4):
    for a in range(n):
        g, k = a * 6.283 / n + 0.4, r * (0.8 + 0.2 * (a % 2))
        sobe = r * (1.1 - 0.28 * (a % 3))
        c = Vector((math.sin(g), 0, math.cos(g)))
        l = Vector((c.z, 0, -c.x)) * r * 0.56
        b0 = Vector((x, y, z))
        p.folha([[b0 - l * 0.2, b0 + l * 0.2], [b0 + c * k * 0.85 + Vector((0, sobe * 0.85, 0)) - l, b0 + c * k * 0.85 + Vector((0, sobe * 0.85, 0)) + l]], tom if a % 3 else 'LeafLight', 0.006, em='d')


@fino('te_hidroponia', 2.3, 0.72, 2.1, 'estante de cultivo sem terra, três andares com luz de cultivo; 0 alface, 1 morango, 2 tomate', luz=(0, 1.5, 0.3), brilho=('PlasterPink', 6.0, 1.4), variantes=3)
def hidroponia(p, rng, i):
    for x in (-1.1, 1.1):
        for z in (-0.3, 0, 0.3): cx(p, x - 0.025, 0, z - 0.025, x + 0.025, 2.08, z + 0.025, branco, 0.005)
        for y in (0.12, 0.74, 1.36, 2.02): cx(p, x - 0.02, y, -0.3, x + 0.02, y + 0.04, 0.3, branco, 0)
    for q in range(3):
        y = 0.3 + q * 0.62
        for k, z in enumerate((-0.17, 0.17)):
            tor(p, [(0.075, -1.08), (0.075, 1.08)], branco, 10, (0, y, z), 'x')
            for s in (-1.09, 1.03): tor(p, [(0.084, s), (0.084, s + 0.06)], 'LabTeal', 10, (0, y, z), 'x', em='d')
            for m in range(4):
                x = -0.84 + m * 0.56 + (0.08 if k else -0.04)
                tor(p, [(0.05, 0.06), (0.056, 0.085)], 'Black', 8, (x, y, z), 'y', em='d')
                if i == 0: alface(p, x, y + 0.08, z, rng.uniform(0.12, 0.16), rng.choice(('LeafMid', 'CropGreen')))
                elif i == 1:
                    alface(p, x, y + 0.08, z, 0.12, 'BushGreen')
                    for f in range(2): p.bola((x + (f - 0.5) * 0.11, y + 0.075, z + 0.1), 0.028, 'Red', 0)
                else:
                    topo = 0.4
                    tubo(p, [(x, y + 0.07, z), (x + 0.02, y + topo * 0.6, z), (x, y + topo, z)], [0.01, 0.008, 0.005], 'LeafDark', 5)
                    for f in range(4): alface(p, x, y + 0.12 + f * 0.08, z, 0.1, 'LeafMid', 4) if f % 2 else p.bola((x + 0.05, y + 0.14 + f * 0.07, z + 0.05), 0.036, 'Red' if f else 'BlossomYellow', 0)
        cx(p, -1.0, y + 0.48, -0.1, 1.0, y + 0.51, 0.1, acoClaro, 0)
        cx(p, -0.96, y + 0.468, -0.07, 0.96, y + 0.48, 0.07, 'BlossomPink', 0, 'g')
        for x in (-0.98, 0.98): ripa(p, (x * 1.12, y + 0.5, 0), (x * 0.98, y + 0.5, 0), 0.06, 0.02, acoClaro, 0)
        if q < 2: tubo(p, [(1.0 if q % 2 else -1.0, y, 0.17), (1.0 if q % 2 else -1.0, y + 0.3, 0.27), (1.0 if q % 2 else -1.0, y + 0.62, 0.17)], 0.018, 'LabTeal', 6, 0.08, em='d')
    macio(p, -0.5, 0.0, -0.25, 0.5, 0.2, 0.25, 'LabTeal', 0.04)


@fino('te_mesa_posta', 3.0, 1.02, 1.12, 'mesa comprida com o café da manhã servido e abandonado; 6 lugares')
def mesaPosta(p, rng, i):
    macio(p, -1.5, 0.72, -0.5, 1.5, 0.77, 0.5, 'DeepPale', 0.05)
    cx(p, -1.42, 0.66, -0.42, 1.42, 0.72, 0.42, acoClaro, 0.006)
    for x in (-1.2, 1.2):
        for z in (-0.36, 0.36): ripa(p, (x * 1.06, 0, z * 1.1), (x, 0.67, z), 0.05, 0.05, laranja)
        ripa(p, (x, 0.3, -0.38), (x, 0.3, 0.38), 0.03, 0.03, laranja, 0)
    for k, x in enumerate((-1.0, 0.0, 1.0)):
        for s in (-1, 1):
            z = s * 0.31
            tor(p, [(0.075, 0), (0.125, 0.018), (0.12, 0.022), (0.07, 0.008)], branco, 16, (x, 0.77, z), 'y')
            tor(p, [(0.035, 0), (0.042, 0.09), (0.036, 0.09), (0.034, 0.012)], (laranja, 'LabTeal', 'HullRed', 'BossReserved05')[(k * 2 + s) % 4], 12, (x + 0.2 * s, 0.77, z - 0.02), 'y', (True, True))
            tor(p, [(0.035, 0.074), (0.035, 0.078)], 'CharLeatherDark', 12, (x + 0.2 * s, 0.77, z - 0.02), 'y', em='d')
            aro(p, (x + 0.2 * s + 0.046, 0.818, z - 0.02), 0.022, 0.006, 'EyeWhite', 'z', 10, 5, 'd')
            for d, larg in ((-0.16, 0.012), (0.155, 0.012)): cx(p, x + d - larg, 0.771, z - 0.09, x + d + larg, 0.776, z + 0.09, acoClaro, 0, 'd')
            if (k + s) % 2:
                tor(p, [(0.055, 0.0), (0.05, 0.01), (0.02, 0.014)], branco, 12, (x - 0.02, 0.781, z), 'y')
                p.bola((x - 0.02, 0.797, z), (0.022, 0.012, 0.022), 'BlossomYellow', 1)
            else:
                with p.frame(x, 0.79, z, 20 * k): macio(p, -0.055, 0, -0.05, 0.055, 0.022, 0.05, 'WoodLight', 0.02, topo='LogEnd')
    tor(p, [(0.085, 0), (0.09, 0.02), (0.07, 0.2), (0.055, 0.25), (0.06, 0.27), (0.02, 0.3), (0.018, 0.33)], acoClaro, 14, (-0.5, 0.77, 0.02), 'y')
    aro(p, (-0.41, 0.9, 0.02), 0.06, 0.012, preto, 'z', 12, 6, 'd', -80, 80)
    tubo(p, [(-0.57, 0.86, 0.02), (-0.64, 0.95, 0.02), (-0.67, 1.0, 0.02)], [0.022, 0.016, 0.012], acoClaro, 7)
    macio(p, 0.32, 0.77, -0.11, 0.7, 0.785, 0.11, 'PlankLight', 0.03)
    macio(p, 0.36, 0.785, -0.06, 0.58, 0.87, 0.06, 'WoodLight', 0.045, 0.04)
    for q in range(2): macio(p, 0.6 + q * 0.035, 0.785, -0.055, 0.62 + q * 0.035, 0.86, 0.055, 'LogEnd', 0.01, 0.004)
    tor(p, [(0.04, 0), (0.042, 0.1), (0.036, 0.11)], 'HullRed', 12, (0.1, 0.77, 0.05), 'y')
    tor(p, [(0.04, 0.105), (0.04, 0.125)], branco, 12, (0.1, 0.77, 0.05), 'y')
    tor(p, [(0.03, 0), (0.034, 0.2), (0.014, 0.25), (0.014, 0.28)], 'GlacierIce', 12, (-0.18, 0.77, -0.04), 'y')
    cx(p, -0.24, 0.771, -0.46, 0.0, 0.776, -0.3, 'Paper', 0, 'd')


@fino('te_casacos', 2.06, 0.6, 1.98, 'cabideiro com casacos polares e botas embaixo; encostar na parede', variantes=2)
def casacos(p, rng, i):
    cx(p, -1.0, 1.72, -0.28, 1.0, 1.96, -0.24, 'PlankLight', 0.01)
    cx(p, -1.0, 0.36, -0.28, 1.0, 0.41, 0.22, 'PlankLight', 0.012)
    for x in (-0.94, 0.94):
        cx(p, x - 0.03, 0, -0.28, x + 0.03, 1.74, -0.2, 'PlankDark', 0.006)
        cx(p, x - 0.03, 0, 0.14, x + 0.03, 0.37, 0.2, 'PlankDark', 0.006)
    cores = ((laranja, 'BossReserved05', laranja, 'HullRed'), ('LabTeal', laranja, 'BossReserved02', laranja))[i]
    for k, cor in enumerate(cores):
        x = -0.72 + k * 0.48
        tubo(p, [(x, 1.84, -0.25), (x, 1.84, -0.16), (x, 1.9, -0.13)], 0.012, aco, 6, 0.02)
        if k == 2 and i == 1: continue
        secoes = [(1.78, 0.07, 0.05), (1.7, 0.17, 0.08), (1.52, 0.2, 0.11), (1.2, 0.19, 0.11), (0.9, 0.215, 0.12), (0.84, 0.21, 0.115)]
        p.aneis([[(x + u * w * 2, y, -0.12 + v * d * 2) for u, v in cantosFina(1, 1, 0.34, 2)] for y, w, d in secoes], cor, liso=True)
        for y in (1.02, 1.17, 1.32): cx(p, x - 0.17, y, 0.0 - 0.012, x + 0.17, y + 0.012, 0.004, 'CharStrap', 0, 'd')
        cx(p, x - 0.012, 0.86, -0.008, x + 0.012, 1.62, 0.008, 'CharStrap', 0, 'd')
        cx(p, x - 0.16, 1.4, -0.006, x + 0.16, 1.44, 0.01, 'Hazard', 0, 'd')
        for s in (-1, 1): tubo(p, [(x + s * 0.15, 1.66, -0.12), (x + s * 0.235, 1.36, -0.08), (x + s * 0.225, 1.02, -0.05)], [0.075, 0.07, 0.06], cor, 9)
        for s in (-1, 1): tor(p, [(0.05, 0), (0.055, -0.1), (0.03, -0.14)], preto, 8, (x + s * 0.225, 1.03, -0.05), 'y')
        aro(p, (x, 1.74, -0.08), 0.1, 0.045, 'CharFur', 'y', 14, 7, achata=1.0)
    for k in range(4):
        for s in (-1, 1):
            x, cor = -0.7 + k * 0.46 + s * 0.075, ('WolfDark', 'Leather', 'WolfDark', 'BossReserved05')[k]
            p.aneis([[(x + u, y, z + v) for u, v in cantosFina(w, d, 0.045, 2)] for y, w, d, z in ((0.412, 0.12, 0.3, 0.04), (0.5, 0.115, 0.28, 0.03), (0.54, 0.115, 0.17, -0.03), (0.68, 0.12, 0.16, -0.04))] if k % 2 else [[(x + u, y - 0.41, z + v) for u, v in cantosFina(w, d, 0.045, 2)] for y, w, d, z in ((0.412, 0.12, 0.3, 0.04), (0.5, 0.115, 0.28, 0.03), (0.54, 0.115, 0.17, -0.03), (0.68, 0.12, 0.16, -0.04))], cor, liso=True)


@fino('te_beliche', 2.18, 1.08, 2.26, 'beliche embutido em cabine, com cortina, luz e retratos; entra por +z', luz=(0.7, 1.0, 0.0), brilho=('TorchGlow', 3.5, 0.8), variantes=3)
def belicheCabine(p, rng, i):
    cor, manta = (('LabTeal', laranja), ('BossReserved05', 'HullRed'), (laranja, 'LabTeal'))[i]
    for x in (-1.05, 1.05): macio(p, x - 0.03, 0, -0.5, x + 0.03, 2.2, 0.5, 'PlankLight', 0.02, 0.01)
    cx(p, -1.02, 0, -0.5, 1.02, 2.2, -0.46, branco, 0)
    macio(p, -1.07, 2.2, -0.52, 1.07, 2.26, 0.52, 'PlankLight', 0.03)
    for y in (0.34, 1.36):
        macio(p, -1.02, y - 0.12, -0.46, 1.02, y, 0.46, 'PlankLight', 0.02, 0.01)
        almofadao(p, [(u, v) for u, v in cantosFina(1.98, 0.86, 0.08, 1)], y, 0.13, 'CharFur', em='k')
        travesseiro(p, (-0.76, y + 0.19, -0.02), 0.36, 0.12, 0.6, branco, n=4)
        malhaFina(p, lambda u, v, y=y: (-0.42 + u * 1.38, y + 0.152 + 0.012 * math.sin(u * 13 + v * 5) - (0.2 * max(0, v - 0.86) / 0.14), -0.43 + v * 0.9), 6, 4, manta, 0.02)
        cx(p, 0.62, y + 0.62, -0.46, 0.84, y + 0.7, -0.4, aco, 0.006)
        cx(p, 0.64, y + 0.605, -0.45, 0.82, y + 0.62, -0.41, 'TorchGlow', 0, 'g')
        for q in range(3): cx(p, -0.3 + q * 0.24, y + 0.5 + 0.05 * (q % 2), -0.46, -0.14 + q * 0.24, y + 0.64 + 0.05 * (q % 2), -0.45, ('Paper', 'PlasterSky', 'PlasterPeach')[(q + i) % 3], 0, 'd')
        tubo(p, [(-1.02, y + 0.78, 0.44), (1.02, y + 0.78, 0.44)], 0.012, aco, 6)
        malhaFina(p, lambda u, v, y=y: (0.62 + u * 0.38, y + 0.77 - v * 0.66, 0.44 + 0.03 * math.sin(u * 25)), 9, 1, cor, 0.012)
    for x in (-0.96, -0.6): ripa(p, (x, 0.24, 0.475), (x, 1.62, 0.475), 0.035, 0.04, aco, 0)
    for q in range(4): ripa(p, (-0.96, 0.52 + q * 0.3, 0.475), (-0.6, 0.52 + q * 0.3, 0.475), 0.03, 0.035, acoClaro, 0)
    for s in (-0.5, 0.5):
        macio(p, s - 0.46, 0.03, 0.44, s + 0.46, 0.2, 0.48, 'PlankDark', 0.02, 0.008)
        cx(p, s - 0.08, 0.1, 0.48, s + 0.08, 0.125, 0.495, aco, 0, 'd')


@fino('te_telescopio', 1.3, 3.0, 3.4, 'telescópio grande da cúpula em coluna, apontado para +z e para cima', centra='', solido=[(-0.5, 0, -0.5, 0.5, 1.7, 0.5), (-0.35, 1.5, -0.9, 0.35, 3.0, 1.4)])
def telescopioCupula(p, rng, i):
    tor(p, [(0.62, 0), (0.62, 0.08), (0.46, 0.14), (0.3, 0.24), (0.24, 0.9), (0.26, 1.34), (0.34, 1.4), (0.34, 1.5)], aco, 18)
    for q in range(8): rebite(p, math.cos(q * math.pi / 4) * 0.54, 0.09, math.sin(q * math.pi / 4) * 0.54, 'y', 0.025, acoClaro)
    macio(p, -0.3, 1.5, -0.26, 0.3, 1.66, 0.26, laranja, 0.06)
    for s in (-1, 1): macio(p, s * 0.42 - 0.07, 1.56, -0.2, s * 0.42 + 0.07, 2.32, 0.2, laranja, 0.05)
    cx(p, -0.45, 1.52, -0.2, 0.45, 1.6, 0.2, laranja, 0.01)
    tor(p, [(0.09, -0.56), (0.13, -0.55), (0.13, -0.49), (0.05, -0.48), (0.05, 0.48), (0.13, 0.49), (0.13, 0.55), (0.09, 0.56)], aco, 14, (0, 2.16, 0), 'x')
    with p.frame(0, 2.16, 0, 0, -36):
        tor(p, [(0.1, -1.24), (0.14, -1.22), (0.14, -0.98), (0.24, -0.9), (0.27, -0.88), (0.27, -0.3)], branco, 20, eixo='z')
        tor(p, [(0.31, -0.32), (0.31, 0.32)], aco, 20, eixo='z')
        tor(p, [(0.27, 0.3), (0.27, 1.24), (0.33, 1.28), (0.33, 1.6), (0.3, 1.6), (0.29, 1.42)], branco, 20, eixo='z')
        tor(p, [(0.29, 1.4), (0.2, 1.43), (0.02, 1.44)], 'DeepBlue', 20, eixo='z')
        for z in (-0.62, 0.8): tor(p, [(0.278, z), (0.278, z + 0.05)], laranja, 20, eixo='z', em='d')
        tubo(p, [(0, 0, -1.24), (0, 0, -1.34), (0, 0.16, -1.4)], 0.05, preto, 10, 0.05)
        tor(p, [(0.05, -0.78), (0.05, 0.1), (0.07, 0.12), (0.07, 0.26)], aco, 12, (0.0, 0.38, 0), 'z')
        for z in (-0.6, 0.0): cx(p, -0.02, 0.26, z - 0.02, 0.02, 0.36, z + 0.02, aco, 0)
    aro(p, (0.62, 1.9, 0), 0.16, 0.014, acoClaro, 'x', 16, 6, 'd')
    ripa(p, (0.47, 1.9, 0), (0.63, 1.9, 0), 0.035, 0.035, aco, 0)
    for a in range(3): ripa(p, (0.62, 1.9, 0), (0.62, 1.9 + math.sin(a * 2.094) * 0.16, math.cos(a * 2.094) * 0.16), 0.02, 0.02, acoClaro, 0, 'd')


@fino('te_caixas', 1.9, 1.0, 1.42, 'pilha de caixas térmicas de transportar testemunho', variantes=3, fora=True)
def caixasTermicas(p, rng, i):
    monta = (((0, 0, 0, 0), (0.05, 0.47, 0, 4), (-0.1, 0.94, 0.03, -7)), ((0, 0, 0.24, 0), (0, 0, -0.24, 1), (0.1, 0.47, 0, 6)), ((0, 0, 0, 0), (0.0, 0.47, 0.0, -5)))[i]
    for q, (x, y, z, g) in enumerate(monta):
        with p.frame(x, y, z, g):
            macio(p, -0.8, 0.03, -0.22, 0.8, 0.34, 0.22, ('WinterShade', 'Airliner')[q % 2], 0.04, n=2, seg=1)
            macio(p, -0.815, 0.34, -0.235, 0.815, 0.47, 0.235, laranja if (q + i) % 2 else 'LabTeal', 0.05, n=2, seg=1)
            for s in (-0.55, 0.55):
                cx(p, s - 0.05, 0.27, 0.218, s + 0.05, 0.41, 0.245, aco, 0.005, 'd')
                cx(p, s - 0.06, 0, -0.2, s + 0.06, 0.03, 0.2, preto, 0)
            for s in (-1, 1): tubo(p, [(s * 0.795, 0.2, -0.1), (s * 0.85, 0.2, -0.1), (s * 0.85, 0.2, 0.1), (s * 0.795, 0.2, 0.1)], 0.012, aco, 5, 0.02, em='d')
            cx(p, -0.2, 0.1, 0.219, 0.2, 0.24, 0.226, 'Paper', 0, 'd')
            p.texto('GELO', (0, 0.17, 0.229), 0.09, 'BossReserved02', em='d')


def esteiras(p, x, larg, z0, z1, r, cor=preto):
    n = 8
    arco = [(z1 + math.sin(math.pi * q / n) * r, r + 0.012 + math.cos(math.pi * q / n) * r) for q in range(n + 1)] + [(z0 - math.sin(math.pi * q / n) * r, r + 0.012 - math.cos(math.pi * q / n) * r) for q in range(n + 1)]
    meio = [((z0 if z < (z0 + z1) / 2 else z1) + (z - (z0 if z < (z0 + z1) / 2 else z1)) * 0.84, r + (y - r) * 0.84) for z, y in arco]
    a, c = x - larg / 2, x + larg / 2
    p.laco([[(t, y, z) for z, y in q] for t, q in ((a, meio), (a, arco), (c, arco), (c, meio))], cor)
    for z, y in [(z0 + (z1 - z0) * (q + 0.5) / 9, s) for q in range(9) for s in (0.0, 2 * r)]: cx(p, a - 0.015, y - 0.025 if y else 0.0, z - 0.03, c + 0.015, y + 0.03, z + 0.03, aco, 0)
    for z, s in ((z0, -1), (z1, 1)):
        for q in range(1, 5):
            g = math.pi * q / 5
            with p.frame(x, r + math.cos(g) * r, z + s * math.sin(g) * r, 0, s * math.degrees(g)): cx(p, -larg / 2 - 0.015, -0.03, -0.03, larg / 2 + 0.015, 0.03, 0.03, aco, 0)
    return n


def rodas(p, x, larg, zs, r, ys, cor=laranja):
    for z, rr, y in zip(zs, r, ys): tor(p, [(rr * 0.25, -larg / 2 - 0.02), (rr * 0.3, -larg / 2 + 0.01), (rr * 0.82, -larg / 2 + 0.03), (rr, -larg / 2 + 0.01), (rr, larg / 2 - 0.01), (rr * 0.82, larg / 2 - 0.03), (rr * 0.3, larg / 2 - 0.01), (rr * 0.25, larg / 2 + 0.02)], lambda i, q: aco if i in (3, 4) else cor, 16, (x, y, z), 'x')


@fino('te_trator_neve', 3.2, 6.6, 3.4, 'trator de neve de esteira larga com lâmina e caçamba; frente em +z', fora=True, centra='', solido=[(-1.5, 0, -2.6, 1.5, 1.1, 2.4), (-1.1, 1.1, -0.2, 1.1, 2.9, 2.2), (-1.3, 1.1, -2.7, 1.3, 1.7, -0.3), (-1.6, 0, 2.6, 1.6, 1.0, 3.3)])
def tratorNeve(p, rng, i):
    for s in (-1, 1):
        esteiras(p, s * 1.05, 0.84, -1.9, 1.75, 0.46)
        rodas(p, s * 1.05, 0.8, (-1.9, -1.0, -0.1, 0.8, 1.75), (0.36, 0.3, 0.3, 0.3, 0.36), (0.46, 0.37, 0.37, 0.37, 0.46))
        ripa(p, (s * 0.62, 0.52, -2.0), (s * 0.62, 0.52, 1.85), 0.1, 0.16, aco)
        macio(p, s * 0.62, 0.98, -2.3, s * 1.5, 1.04, 2.2, laranja, 0.05, 0.02)
        ripa(p, (s * 1.47, 0.94, -2.28), (s * 1.47, 0.94, 2.18), 0.03, 0.14, preto, 0)
    macio(p, -0.62, 0.42, -2.5, 0.62, 1.06, 2.35, aco, 0.08)
    macio(p, -1.02, 1.04, -0.2, 1.02, 1.72, 2.3, laranja, 0.14, 0.05)
    secao = lambda y, w, z0, z1: [(u * w * 2, y, (z0 + z1) / 2 + v * (z1 - z0)) for u, v in cantosFina(1, 1, 0.1, 2)]
    p.aneis([secao(1.7, 1.0, -0.2, 1.95), secao(1.78, 0.99, -0.19, 1.9), secao(2.62, 0.88, -0.12, 1.4), secao(2.76, 0.9, -0.16, 1.44), secao(2.84, 0.82, -0.1, 1.36)], branco)
    borda = lambda y: (y - 1.78) / 0.84
    lz = lambda y: 1.9 - 0.5 * borda(y) + 0.012
    lx = lambda y: 0.99 - 0.11 * borda(y) + 0.012
    for x0, x1 in ((-0.8, -0.03), (0.03, 0.8)): placaCor(p, [(x0 * 1.0, 1.86, lz(1.86)), (x1, 1.86, lz(1.86)), (x1 * 0.92, 2.56, lz(2.56)), (x0 * 0.92, 2.56, lz(2.56))], (0, 0.5, 1), vidroEscuro)
    for s in (-1, 1):
        for z0, z1, z2 in ((0.95, 1.62, 1.28), (-0.02, 0.86, 0.86)): placaCor(p, [(s * lx(1.86), 1.86, z0), (s * lx(1.86), 1.86, z1), (s * lx(2.56), 2.56, z2), (s * lx(2.56), 2.56, z0)], (s, 0.12, 0), vidroEscuro)
        cx(p, s * 1.02, 1.5, 0.75, s * 1.05, 1.56, 0.92, aco, 0, 'd')
        tubo(p, [(s * 0.9, 1.84, 1.7), (s * 1.29, 1.98, 1.86), (s * 1.29, 2.3, 1.86)], 0.018, aco, 6, 0.06)
        macio(p, s * 1.2, 2.06, 1.84, s * 1.38, 2.38, 1.88, preto, 0.03)
    placaCor(p, [(-0.7, 1.9, -0.215), (0.7, 1.9, -0.215), (0.66, 2.5, -0.165), (-0.66, 2.5, -0.165)], (0, 0, -1), vidroEscuro)
    ripa(p, (-0.86, 2.9, 1.2), (0.86, 2.9, 1.2), 0.06, 0.06, aco)
    for x in (-0.8, 0.8): ripa(p, (x, 2.8, 1.2), (x, 2.92, 1.2), 0.05, 0.05, aco, 0)
    for q in range(4):
        x = -0.63 + q * 0.42
        tor(p, [(0.05, -0.06), (0.1, 0.02), (0.1, 0.06)], aco, 12, (x, 3.02, 1.2), 'z')
        tor(p, [(0.085, 0.061), (0.085, 0.066)], 'Flash', 12, (x, 3.02, 1.2), 'z', em='g')
    tor(p, [(0.09, 0), (0.08, 0.14), (0.03, 0.17)], 'FilterBand', 12, (0, 2.84, 0.3), 'y')
    tubo(p, [(0.7, 2.8, 0.0), (0.7, 3.36, -0.06)], [0.014, 0.006], preto, 5)
    for s in (-1, 1):
        macio(p, s * 0.86, 1.32, 2.26, s * 0.56, 1.52, 2.33, aco, 0.05)
        cx(p, s * 0.82, 1.35, 2.33, s * 0.6, 1.49, 2.342, 'Flash', 0, 'g')
    for q in range(5): cx(p, -0.42, 1.2 + q * 0.075, 2.29, 0.42, 1.235 + q * 0.075, 2.315, preto, 0, 'd')
    for a, c, e, d in ((-1.25, 1.25, -2.62, -2.52), (-1.25, 1.25, -0.36, -0.26), (-1.25, -1.15, -2.52, -0.36), (1.15, 1.25, -2.52, -0.36)): cx(p, a, 1.12, e, c, 1.62, d, laranja, 0.012)
    cx(p, -1.25, 1.06, -2.62, 1.25, 1.13, -0.26, aco, 0.01)
    macio(p, -0.95, 1.13, -2.2, 0.1, 1.86, -1.3, 'WinterShade', 0.05)
    macio(p, 0.24, 1.13, -2.3, 0.98, 1.72, -1.5, 'LabTeal', 0.05)
    tor(p, [(0.28, 0), (0.29, 0.03), (0.28, 0.4), (0.29, 0.43), (0.28, 0.78), (0.2, 0.8)], 'HullRed', 14, (0.5, 1.13, -0.86), 'y')
    neveSobre(p, -0.9, 0.05, -2.15, -1.35, 1.86, 0.09)
    neveSobre(p, -0.7, 0.45, -0.02, 0.7, 2.84, 0.1)
    perfil = [(0.02, 2.95), (0.0, 3.05), (0.28, 2.88), (0.6, 2.84), (0.92, 2.94), (0.96, 2.9), (0.6, 2.77), (0.24, 2.8)]
    p.prisma([(z, y) for y, z in perfil], 'x', -1.6, 1.6, 'Hazard')
    for s in (-1, 1):
        ripa(p, (s * 0.5, 0.62, 2.2), (s * 0.9, 0.42, 2.8), 0.1, 0.1, aco)
        tubo(p, [(s * 0.3, 0.9, 2.3), (s * 0.4, 0.68, 2.8)], 0.045, acoClaro, 8)
    macio(p, -0.18, 0.55, -2.72, 0.18, 0.72, -2.48, aco, 0.03)
    for s in (-1, 1): cx(p, s * 1.18, 1.2, -2.64, s * 0.95, 1.32, -2.62, 'NadirRed', 0, 'g')


def placaCor(p, pts, fora, cor, em='k', esp=0.012):
    a, f = [Vector(q) for q in pts], Vector(fora).normalized()
    n = (a[1] - a[0]).cross(a[2] - a[1])
    if n.dot(f) < 0: a = a[::-1]
    p.aneis([[q - f * 0.03 for q in a], [q + f * esp for q in a]], cor, em=em)


@fino('te_moto_neve', 1.2, 3.1, 1.25, 'moto de neve; frente em +z', fora=True, centra='', solido=[(-0.45, 0, -1.4, 0.45, 0.95, 1.2)], variantes=2)
def motoNeve(p, rng, i):
    cor = (laranja, 'BossReserved05')[i]
    esteiras(p, 0, 0.42, -1.1, 0.1, 0.17)
    rodas(p, 0, 0.36, (-1.1, -0.7, -0.3, 0.1), (0.13, 0.1, 0.1, 0.13), (0.17, 0.14, 0.14, 0.17), acoClaro)
    secao = lambda z, y0, y1, w, r=0.3: [(u * w, (y0 + y1) / 2 + v * (y1 - y0), z) for u, v in cantosFina(1, 1, r, 3)]
    p.aneis([secao(-1.35, 0.4, 0.5, 0.36), secao(-1.2, 0.36, 0.62, 0.46), secao(-0.2, 0.34, 0.62, 0.5), secao(0.3, 0.26, 0.72, 0.66), secao(0.7, 0.24, 0.84, 0.76), secao(1.05, 0.24, 0.72, 0.7), secao(1.32, 0.28, 0.52, 0.42)], lambda a, q: cor if a > 1 or q < 6 else aco, liso=True)
    p.aneis([secao(-1.2, 0.6, 0.72, 0.3), secao(-1.1, 0.6, 0.78, 0.36), secao(-0.5, 0.6, 0.76, 0.36), secao(0.05, 0.6, 0.82, 0.3), secao(0.2, 0.62, 0.8, 0.22)], 'CharStrap', liso=True)
    p.aneis([[(x * w, y, z) for x in (-1, 1) for y, z in ((y0, z0),)] + [(x * w * 0.94, y1, z1) for x in (1, -1)] for w, y0, z0, y1, z1 in ((0.34, 0.82, 0.62, 1.2, 0.3), (0.34, 0.82, 0.65, 1.2, 0.33))], 'VisorGlass')
    tubo(p, [(0, 0.7, 0.36), (0, 1.06, 0.18)], 0.03, aco, 8)
    tubo(p, [(-0.36, 1.02, 0.1), (-0.2, 1.06, 0.18), (0.2, 1.06, 0.18), (0.36, 1.02, 0.1)], 0.018, aco, 7, 0.06)
    for s in (-1, 1):
        tor(p, [(0.026, s * 0.24), (0.028, s * 0.38)], preto, 8, (0, 1.025, 0.105), 'x')
        varreFina(p, suaveFina([(s * 0.5, 0.05, 0.2), (s * 0.5, 0.03, 0.8), (s * 0.5, 0.05, 1.25), (s * 0.5, 0.2, 1.52)], 4), 0.16, 0.035, cor)
        for a, c in (((s * 0.5, 0.08, 0.8), (s * 0.3, 0.42, 0.72)), ((s * 0.5, 0.08, 0.7), (s * 0.3, 0.36, 0.5))): tubo(p, [a, c], 0.024, aco, 7)
        tor(p, [(0.05, 0.12), (0.05, 0.3)], 'Hazard', 10, (s * 0.44, 0.0, 0.82), 'y', em='d')
        macio(p, s * 0.24, 0.24, -1.1, s * 0.42, 0.3, 0.2, aco, 0.03)
        macio(p, s * 0.1, 0.5, 1.02, s * 0.29, 0.66, 1.24, aco, 0.03)
        cx(p, s * 0.12, 0.53, 1.24, s * 0.27, 0.63, 1.252, 'Flash', 0, 'g')
    neveSobre(p, -0.15, 0.15, -1.1, -0.4, 0.77, 0.06)


@fino('te_treno', 1.24, 3.1, 1.2, 'trenó de carga carregado e amarrado; frente em +z', fora=True)
def treno(p, rng, i):
    for s in (-1, 1):
        varreFina(p, suaveFina([(s * 0.46, 0.03, -1.45), (s * 0.46, 0.03, 0.9), (s * 0.44, 0.14, 1.32), (s * 0.4, 0.4, 1.5)], 4), 0.1, 0.045, 'WoodLight')
        for z in (-1.2, -0.4, 0.4, 1.0): ripa(p, (s * 0.46, 0.04, z), (s * 0.42, 0.32, z), 0.05, 0.05, 'PlankDark')
        ripa(p, (s * 0.42, 0.32, -1.4), (s * 0.42, 0.32, 1.15), 0.06, 0.05, 'PlankDark')
    for q in range(9): ripa(p, (-0.52, 0.36, -1.32 + q * 0.3), (0.52, 0.36, -1.32 + q * 0.3), 0.2, 0.03, 'PlankLight')
    tubo(p, [(-0.4, 0.4, 1.48), (0, 0.44, 1.52), (0.4, 0.4, 1.48)], 0.025, 'PlankDark', 7)
    macio(p, -0.44, 0.38, -1.25, 0.42, 0.78, -0.3, 'WinterShade', 0.06)
    macio(p, -0.4, 0.38, -0.22, 0.12, 0.9, 0.42, laranja, 0.05)
    tor(p, [(0.15, 0), (0.15, 0.58), (0.05, 0.62), (0.05, 0.68)], 'HullRed', 12, (0.31, 0.38, 0.12), 'y')
    p.almofada((0.0, 0.92, -0.78), 0.8, 0.34, 0.82, 'BossReserved05', nx=5, nz=5)
    for z in (-1.0, -0.55): tubo(p, [(-0.52, 0.37, z), (-0.46, 0.8, z), (-0.22, 1.075, z), (0.22, 1.075, z), (0.46, 0.8, z), (0.52, 0.37, z)], 0.014, 'Hazard', 5, 0.06, em='d')
    tubo(p, [(-0.46, 0.37, 0.1), (-0.42, 0.88, 0.1), (0.1, 0.92, 0.1), (0.4, 0.9, 0.0), (0.5, 0.37, 0.0)], 0.014, 'Hazard', 5, 0.05, em='d')
    for x, g in ((-0.2, 0), (0.0, 12)): ripa(p, (x, 0.4, 0.72), (x + 0.02 * g / 12, 0.42, 1.2), 0.24, 0.05, acoClaro)


@fino('te_aviao', 11.4, 10.5, 3.9, 'avião de esqui de asa alta com motor redondo; bico em +z', fora=True, centra='', solido=[(-0.8, 0.8, -1.6, 0.8, 3.1, 4.3), (-0.5, 1.4, -5.0, 0.5, 3.0, -1.6), (-5.6, 2.9, 0.2, 5.6, 3.25, 1.8)])
def aviaoEsqui(p, rng, i):
    n = 20
    def anel(z, w, h, cy, e=0.62):
        pts = []
        for q in range(n):
            a = math.tau * q / n
            c, s = math.cos(a), math.sin(a)
            pts.append((math.copysign(abs(c) ** e, c) * w, cy + math.copysign(abs(s) ** e, s) * h, z))
        return pts
    secoes = [(3.5, 0.62, 0.64, 1.78, 0.9), (3.1, 0.68, 0.72, 1.8, 0.8), (2.5, 0.72, 0.8, 1.84, 0.7), (1.85, 0.75, 1.08, 2.02), (1.7, 0.76, 1.1, 2.03), (0.95, 0.77, 1.1, 2.03), (0.8, 0.77, 1.1, 2.03), (0.05, 0.77, 1.1, 2.03), (-0.1, 0.77, 1.1, 2.03), (-0.85, 0.76, 1.08, 2.04), (-1.0, 0.75, 1.06, 2.05), (-2.2, 0.58, 0.8, 2.12), (-3.8, 0.3, 0.44, 2.3, 0.8), (-5.0, 0.1, 0.26, 2.46, 0.9)]
    def pinta(a, q):
        if a == 2 and q in (1, 2, 3, 4, 5, 6, 7, 8): return vidroEscuro
        if a in (4, 6, 8) and q in (0, 1, 2, 7, 8, 9): return vidroEscuro
        if q in (19, 10, 18, 11): return branco if a > 1 else laranja
        return laranja if q < 10 or a < 2 else 'Airliner'
    p.aneis([anel(*q) for q in secoes], pinta)
    tor(p, [(0.42, 3.4), (0.64, 3.5), (0.72, 3.62), (0.72, 4.12), (0.62, 4.26), (0.5, 4.24), (0.48, 3.9)], branco, 22, (0, 1.78, 0), 'z')
    tor(p, [(0.48, 3.88), (0.46, 3.92)], preto, 22, (0, 1.78, 0), 'z')
    for q in range(7):
        a = math.tau * q / 7
        c = Vector((math.cos(a), math.sin(a), 0))
        tubo(p, [Vector((0, 1.78, 4.02)) + c * 0.12, Vector((0, 1.78, 4.02)) + c * 0.45], 0.075, aco, 8)
    tor(p, [(0.17, 3.95), (0.17, 4.3), (0.13, 4.44), (0.02, 4.54)], laranja, 14, (0, 1.78, 0), 'z')
    for q in range(3):
        with p.frame(0, 1.78, 4.34, 0, 0, 28 + q * 120):
            secao = lambda y, w, t, g: [(math.cos(g) * u - math.sin(g) * v, y, math.sin(g) * u + math.cos(g) * v) for u, v in ((-w, 0), (-w * 0.4, t), (w * 0.5, t), (w, 0), (w * 0.5, -t), (-w * 0.4, -t))]
            p.aneis([secao(0.1, 0.05, 0.04, 0.9), secao(0.35, 0.09, 0.025, 0.7), secao(0.8, 0.1, 0.018, 0.45), secao(1.12, 0.09, 0.012, 0.3)], preto)
            p.aneis([secao(1.12, 0.09, 0.012, 0.3), secao(1.24, 0.055, 0.008, 0.25)], 'Hazard')
    perfil = ((-0.75, 0.0), (-0.72, 0.07), (-0.5, 0.15), (-0.1, 0.17), (0.35, 0.1), (0.78, 0.01), (0.78, -0.01), (0.3, -0.03), (-0.5, -0.05))
    asa = lambda x, y, z, e=1.0, g=1.0: [(x, y + v * e, z - u * g) for u, v in perfil]
    p.aneis([asa(-5.62, 3.22, 1.02, 0.4, 0.6), asa(-5.5, 3.21, 1.02, 0.85, 0.9), asa(-4.2, 3.17, 1.02), asa(-0.75, 3.06, 1.02, 1.1), asa(0.75, 3.06, 1.02, 1.1), asa(4.2, 3.17, 1.02), asa(5.5, 3.21, 1.02, 0.85, 0.9), asa(5.62, 3.22, 1.02, 0.4, 0.6)], lambda a, q: laranja if a in (0, 1, 5, 6) else branco)
    for s in (-1, 1):
        for z0, z1 in ((1.35, 1.35), (0.55, 0.65)): p.aneis([[(s * 0.5 + u * 0.03, 1.02 + v * 0.02, z0 + w) for u, v, w in ((1, 0, -0.07), (0, 1, 0.0), (-1, 0, -0.07), (0, -1, -0.12))], [(s * 3.1 + u * 0.03, 3.1 + v * 0.02, z1 + w) for u, v, w in ((1, 0, -0.07), (0, 1, 0.0), (-1, 0, -0.07), (0, -1, -0.12))]], branco)
        p.aneis([[(s * x, 2.5 + v * e, -4.3 - u * g) for u, v in perfil] for x, e, g in ((0.1, 0.7, 0.62), (1.5, 0.55, 0.5), (1.72, 0.3, 0.32))], lambda a, q: branco if a == 0 else laranja)
        ski = suaveFina([(s * 1.05, 0.05, 0.1), (s * 1.05, 0.03, 1.4), (s * 1.05, 0.05, 2.5), (s * 1.05, 0.26, 3.05)], 4)
        varreFina(p, ski, 0.32, 0.05, laranja)
        for z in (1.35, 2.0): tubo(p, [(s * 1.05, 0.12, 1.75), (s * 0.6, 1.1, z)], 0.055, branco, 10)
        macio(p, s * 1.05 - 0.09, 0.05, 1.5, s * 1.05 + 0.09, 0.2, 2.0, aco, 0.03)
        tubo(p, [(s * 1.05, 0.2, 2.62), (s * 0.55, 1.16, 2.3)], 0.012, preto, 5)
        with p.frame(s * 0.0, 0, 0):
            cx(p, s * 0.755, 1.3, -0.05, s * 0.775, 2.72, -0.075, aco, 0, 'd')
            cx(p, s * 0.755, 1.3, 0.82, s * 0.778, 2.72, 0.845, aco, 0, 'd')
            cx(p, s * 0.76, 1.95, 0.12, s * 0.8, 1.99, 0.28, aco, 0, 'd')
    fin = [(-3.7, 2.62), (-4.3, 3.72), (-4.55, 3.86), (-5.02, 3.84), (-5.12, 3.6), (-5.08, 2.3), (-4.6, 2.3)]
    p.prisma(fin, 'x', -0.05, 0.05, laranja, encolhe=0.02)
    placaCor(p, [(0.052, 2.95, -4.3), (0.052, 2.95, -5.0), (0.052, 3.25, -5.04), (0.052, 3.25, -4.42)], (1, 0, 0), branco, 'd', 0.004)
    placaCor(p, [(-0.052, 2.95, -4.3), (-0.052, 2.95, -5.0), (-0.052, 3.25, -5.04), (-0.052, 3.25, -4.42)], (-1, 0, 0), branco, 'd', 0.004)
    tubo(p, [(0, 2.2, -4.7), (0, 1.62, -4.9)], 0.04, aco, 8)
    varreFina(p, suaveFina([(0, 1.6, -5.2), (0, 1.58, -4.8), (0, 1.7, -4.45)], 3), 0.16, 0.04, laranja)
    ripa(p, (0, 1.63, -4.98), (0, 1.63, -4.82), 0.06, 0.08, aco, 0)
    for s in (-1, 1): tor(p, [(0.05, 0), (0.05, 0.05), (0.02, 0.07)], 'NadirRed' if s < 0 else 'LightBladeGreen', 8, (s * 5.5, 3.24, 1.5), 'z', em='g')


@fino('te_estacao_tempo', 2.0, 2.0, 5.4, 'estação do tempo: mastro com cata-vento e conchas, abrigo de ripas branco', fora=True, centra='', solido=[(-0.3, 0, -0.3, 0.3, 5.0, 0.3), (0.35, 0, 0.35, 0.95, 1.9, 0.95)])
def estacaoTempo(p, rng, i):
    macio(p, -0.3, 0, -0.3, 0.3, 0.12, 0.3, 'Concrete', 0.05)
    tubo(p, [(0, 0.1, 0), (0, 5.0, 0)], [0.05, 0.035], branco, 10)
    for q in range(3):
        a = q * 2.094 + 0.5
        tubo(p, [(0, 3.2, 0), (math.cos(a) * 0.8, 0.02, math.sin(a) * 0.8)], 0.01, aco, 5)
        tor(p, [(0.05, 0), (0.05, 0.1), (0.02, 0.12)], aco, 8, (math.cos(a) * 0.8, 0, math.sin(a) * 0.8))
    ripa(p, (-0.62, 4.5, 0), (0.62, 4.5, 0), 0.05, 0.05, branco)
    tubo(p, [(-0.58, 4.5, 0), (-0.58, 4.84, 0)], 0.018, aco, 7)
    for q in range(3):
        a = q * 2.094
        c = Vector((-0.58 + math.cos(a) * 0.17, 4.84, math.sin(a) * 0.17))
        tubo(p, [(-0.58, 4.84, 0), c], 0.01, aco, 5)
        p.bola(c, 0.055, laranja, 1)
    tubo(p, [(0.58, 4.5, 0), (0.58, 4.82, 0)], 0.018, aco, 7)
    ripa(p, (0.58, 4.84, -0.3), (0.58, 4.84, 0.3), 0.025, 0.025, aco, 0)
    p.prisma([(-0.34, 4.84), (-0.12, 4.84), (-0.2, 5.02), (-0.4, 5.02)], 'x', 0.57, 0.59, laranja)
    tor(p, [(0.05, 0.28), (0.002, 0.42)], laranja, 8, (0.58, 4.84, 0), 'z')
    tubo(p, [(0, 4.98, 0), (0, 5.38, 0)], [0.012, 0.004], aco, 5)
    cx(p, -0.16, 1.3, 0.05, 0.16, 1.72, 0.22, 'WinterShade', 0.01)
    cx(p, -0.1, 1.5, 0.22, 0.1, 1.64, 0.226, 'LumeTeal', 0, 'g')
    for x in (0.42, 0.88):
        for z in (0.42, 0.88): ripa(p, (x, 0, z), (x, 1.2, z), 0.05, 0.05, branco, 0)
    for q in range(7):
        y = 1.2 + q * 0.085
        p.aneis([[(0.65 + u * w * 2, y + d, 0.65 + v * w * 2) for u, v in ((-0.5, -0.5), (0.5, -0.5), (0.5, 0.5), (-0.5, 0.5))] for w, d in ((0.3, 0.0), (0.3, 0.016), (0.24, 0.075), (0.24, 0.055))], branco)
    p.aneis([[(0.65 + u * w * 2, y, 0.65 + v * w * 2) for u, v in ((-0.5, -0.5), (0.5, -0.5), (0.5, 0.5), (-0.5, 0.5))] for w, y in ((0.35, 1.78), (0.35, 1.83), (0.1, 1.92))], branco)
    neveSobre(p, 0.35, 0.95, 0.35, 0.95, 1.86, 0.1)


@fino('te_perna', 2.4, 2.4, 2.76, 'perna hidráulica com sapata que segura os módulos', fora=True)
def perna(p, rng, i):
    p.aneis([[(u * w, y, v * w) for u, v in cantosFina(1, 1, 0.2, 1)] for y, w in ((-0.1, 1.2), (0.06, 1.24), (0.14, 1.0), (0.2, 0.56), (0.3, 0.5))], laranja)
    tor(p, [(0.15, 0.28), (0.15, 1.5)], acoClaro, 10)
    tor(p, [(0.25, 1.34), (0.22, 1.4), (0.22, 1.9), (0.22, 2.05), (0.22, 2.5), (0.34, 2.56), (0.34, 2.64)], lambda a, q: 'Hazard' if a == 2 else branco, 12)
    tubo(p, [(0.36, 0.14, 0), (0.4, 1.0, 0.0), (0.26, 2.56, 0)], 0.03, preto, 5, em='d')
    jeito = [rng.uniform(0.8, 1.15) for _ in range(12)]
    p.aneis([[(math.cos(math.tau * q / 12) * w * jeito[q], y, math.sin(math.tau * q / 12) * w * jeito[q]) for q in range(12)] for w, y in ((1.05, -0.06), (0.86, 0.06), (0.62, 0.14), (0.42, 0.17))], 'Snow')


@fino('te_mastro', 3.52, 0.5, 6.2, 'mastro com bandeira inventada, tremulando para +x', fora=True, centra='', solido=[(-0.12, 0, -0.12, 0.12, 6.0, 0.12)], variantes=5)
def mastroBandeira(p, rng, i):
    tor(p, [(0.24, 0), (0.24, 0.1), (0.1, 0.16), (0.055, 0.3), (0.045, 6.0), (0.08, 6.04), (0.09, 6.1), (0.03, 6.18)], lambda a, q: 'Concrete' if a < 2 else acoClaro if a < 5 else 'AgedGold', 12)
    def cor(u, v):
        if i == 0: return laranja if abs(v - 0.5) > 0.2 else branco
        if i == 1: return 'BossReserved02' if u + v < 0.8 else 'LumeTeal' if u + v < 1.15 else branco
        if i == 2: return branco if math.hypot((u - 0.45) * 1.5, v - 0.5) > 0.27 else 'HullRed' if math.hypot((u - 0.45) * 1.5, v - 0.5) < 0.16 else 'Hazard'
        if i == 3: return 'TrinitMid' if u < 0.34 else 'BlossomYellow' if int(v * 6) % 2 else 'TrinitMid'
        return 'BossReserved06' if v < 0.34 else 'BlossomPink' if v < 0.67 else 'LumeCyan'
    nu, nv = 18, 12
    pos = lambda u, v: (0.05 + u * 1.7, 5.86 - v * 1.12 - 0.12 * u * u, 0.16 * math.sin(u * 7.5 + v * 1.2) * u)
    grade = [[pos(q / nu, r / nv) for r in range(nv + 1)] for q in range(nu + 1)]
    faces = p.folha(grade, branco, 0.014)
    camada = p.camada('k')
    dobra = faces[len(faces) - 2 * nu * nv:]
    for k, f in enumerate(dobra):
        q, r = divmod(k // 2, nv)
        f.material_index = camada.slot(cor((q + 0.5) / nu, (r + 0.5) / nv))
    for y in (5.82, 4.8): aro(p, (0.03, y, 0), 0.06, 0.01, aco, 'y', 10, 5, 'd')
    tubo(p, [(0.0, 5.95, 0.07), (0.0, 1.2, 0.09)], 0.007, branco, 4, em='d')
    ripa(p, (-0.0, 1.12, 0.09), (0.0, 1.3, 0.09), 0.04, 0.04, aco, 0, 'd')


@fino('te_estaca', 0.9, 0.46, 2.5, 'estaca de bambu com bandeirola, marca o caminho na nevasca', fora=True, centra='', solido=[(-0.06, 0, -0.06, 0.06, 2.3, 0.06)], variantes=3)
def estaca(p, rng, i):
    tor(p, [(0.03, 0.0), (0.03, 0.5), (0.034, 0.51), (0.028, 0.53), (0.027, 1.1), (0.032, 1.11), (0.02, 2.46)], 'Hay', 6)
    pos = lambda u, v: (0.02 + u * 0.42, 2.4 - v * 0.3 * (1 - u * 0.75) - u * 0.1, 0.05 * math.sin(u * 7) * u)
    malhaFina(p, pos, 5, 1, (laranja, 'HullRed', 'Hazard')[i], 0.008)
    tor(p, [(0.036, 2.0), (0.036, 2.08)], 'Flash', 8, em='g')
    tor(p, [(0.22, 0), (0.17, 0.06), (0.05, 0.12)], 'Snow', 10)


@fino('te_boneco', 1.5, 0.95, 1.95, 'boneco de neve com capacete da estação e óculos de proteção', fora=True)
def boneco(p, rng, i):
    bolha(p, (0, 0.4, 0), 0.46, 'Snow', 18, 10)
    bolha(p, (0, 1.0, 0), 0.34, 'Snow', 18, 10)
    bolha(p, (0, 1.47, 0), 0.24, 'Snow', 18, 10)
    bolha(p, (0, 1.54, -0.01), 0.27, laranja, 18, 6, de=0, ate=90)
    tor(p, [(0.27, -0.02), (0.33, -0.015), (0.33, 0.01), (0.265, 0.03)], laranja, 18, (0, 1.55, 0.02))
    ripa(p, (0, 1.6, 0.235), (0, 1.82, 0.05), 0.05, 0.02, branco, 0, 'd')
    for s in (-1, 1):
        tor(p, [(0.075, 0.0), (0.08, 0.05), (0.06, 0.06)], preto, 12, (s * 0.085, 1.48, 0.19), 'z')
        tor(p, [(0.058, 0.055), (0.05, 0.068)], 'FilterBand', 12, (s * 0.085, 1.48, 0.19), 'z')
        tubo(p, [(s * 0.28, 1.08, 0.04), (s * 0.52, 1.24, 0.1), (s * 0.7, 1.46, 0.12)], [0.024, 0.018, 0.01], 'DeadWood', 6)
        tubo(p, [(s * 0.56, 1.29, 0.105), (s * 0.7, 1.28, 0.2)], [0.012, 0.007], 'DeadWood', 5)
    tubo(p, [(0, 1.4, 0.2), (0.01, 1.39, 0.36), (0.02, 1.37, 0.48)], [0.036, 0.024, 0.006], 'AirlinerOrange', 8)
    aro(p, (0, 1.27, 0), 0.23, 0.055, 'LabTeal', 'y', 18, 8)
    tubo(p, [(0.14, 1.25, 0.2), (0.17, 1.05, 0.33), (0.16, 0.86, 0.34)], [0.05, 0.05, 0.045], 'LabTeal', 8, achata=0.5)
    for q in range(3): p.bola((0, 0.82 + q * 0.15, 0.31 - 0.012 * abs(q - 1) * 2), 0.028, 'EyeBlack', 1)


@fino('te_tanque', 5.6, 2.5, 3.3, 'tanque de combustível deitado sobre berços, com escada e neve em cima', fora=True)
def tanqueNeve(p, rng, i):
    tor(p, [(0.5, -2.62), (0.9, -2.52), (1.05, -2.3), (1.05, 2.3), (0.9, 2.52), (0.5, 2.62)], lambda a, q: laranja if a in (0, 1, 3, 4) else branco, 24, (0, 1.62, 0), 'x')
    for x in (-1.5, 0.0, 1.5): tor(p, [(1.06, x - 0.05), (1.075, x), (1.06, x + 0.05)], acoClaro, 24, (0, 1.62, 0), 'x', em='d')
    for x in (-1.6, 1.6):
        p.prisma([(-1.0, 0.0), (1.0, 0.0), (0.98, 0.9), (0.72, 0.8), (0.4, 0.62), (0.0, 0.56), (-0.4, 0.62), (-0.72, 0.8), (-0.98, 0.9)], 'x', x - 0.13, x + 0.13, 'ConcreteDark')
    p.aneis([[(x, 1.62 + math.sin(a) * r, math.cos(a) * r) for a, r in [(math.radians(28 + 124 * q / 10), 1.05) for q in range(11)] + [(math.radians(152 - 124 * q / 10), 1.055 + e * math.sin(math.pi * q / 10) ** 0.5) for q in range(11)]] for x, e in ((-2.3, 0.02), (-2.15, 0.13), (-0.6, 0.2), (0.4, 0.15), (2.0, 0.17), (2.28, 0.02))], 'Snow', liso=True)
    tor(p, [(0.26, 2.6), (0.26, 2.98), (0.34, 2.98), (0.34, 3.06), (0.2, 3.1)], aco, 14, (0.9, 0, 0))
    for s in (-1, 1): tubo(p, [(-0.75 + s * 0.22, 0, 1.18), (-0.75 + s * 0.22, 2.7, 1.12), (-0.75 + s * 0.22, 2.95, 0.7), (-0.75 + s * 0.22, 2.62, 0.4)], 0.024, 'Hazard', 7, 0.14)
    for q in range(8): tubo(p, [(-0.97, 0.3 + q * 0.32, 1.17), (-0.53, 0.3 + q * 0.32, 1.17)], 0.016, 'Hazard', 6)
    tubo(p, [(2.0, 0.72, 0.4), (2.0, 0.4, 0.4), (2.0, 0.4, 1.0), (2.0, 0.1, 1.0)], 0.06, aco, 9, 0.12)
    aro(p, (2.0, 0.62, 1.0), 0.14, 0.018, 'HullRed', 'y', 14, 6)
    tubo(p, [(2.0, 0.4, 1.0), (2.0, 0.63, 1.0)], 0.02, aco, 6)
    for q in range(3): tubo(p, [(2.0, 0.62, 1.0), (2.0 + math.cos(q * 2.094) * 0.14, 0.62, 1.0 + math.sin(q * 2.094) * 0.14)], 0.01, 'HullRed', 5)
    with p.frame(0.9, 1.62, 1.062):
        cx(p, -0.6, -0.26, -0.12, 0.6, 0.26, 0.02, 'Hazard', 0.01)
        p.texto('DIESEL', (0, 0.05, 0.024), 0.22, 'EyeBlack', em='d')
        p.texto('NÃO FUME, NÃO CHORE', (0, -0.15, 0.024), 0.07, 'EyeBlack', em='d', largura=0.98)


@fino('te_farol_pista', 0.42, 0.42, 0.72, 'luz de pista em cone, enxerga-se na nevasca', fora=True)
def farolPista(p, rng, i):
    tor(p, [(0.2, 0), (0.2, 0.04), (0.08, 0.1), (0.055, 0.46), (0.11, 0.5), (0.11, 0.54)], laranja, 10)
    tor(p, [(0.09, 0.54), (0.095, 0.62), (0.06, 0.69), (0.01, 0.71)], 'TorchGlow', 10, em='g')
    aro(p, (0, 0.58, 0), 0.105, 0.009, aco, 'y', 10, 4, 'd')


@fino('te_calha', 1.3, 0.3, 0.2, 'luminária de teto em chapa com vidro leitoso', onde='teto', luz=(0, -0.16, 0), brilho=('LabWhite', 9.0, 1.7), centra='')
def calha(p, rng, i):
    p.aneis([[(u, y, v) for u, v in ((-w, -d), (w, -d), (w, d), (-w, d))] for w, d, y in ((0.56, 0.07, 0.0), (0.56, 0.07, -0.05), (0.64, 0.14, -0.14), (0.64, 0.14, -0.155))], branco)
    cx(p, -0.58, -0.185, -0.1, 0.58, -0.155, 0.1, 'Flash', 0, 'g')
    for s in (-1, 1): cx(p, s * 0.6 - 0.02, -0.19, -0.13, s * 0.6 + 0.02, -0.15, 0.13, laranja, 0)


@fino('te_cadeira', 0.52, 0.54, 0.84, 'cadeira moldada do refeitório, encosto em -z', variantes=2)
def cadeiraMoldada(p, rng, i):
    cor = (laranja, 'LabTeal')[i]
    perfil = suaveFina([(0, 0.44, 0.25), (0, 0.43, 0.05), (0, 0.44, -0.14), (0, 0.55, -0.2), (0, 0.82, -0.245)], 2)
    malhaFina(p, lambda u, v: (lambda c: ((u - 0.5) * (0.46 - 0.06 * v), c.y + 0.05 * (2 * u - 1) ** 2, c.z + (0.05 * (2 * u - 1) ** 2 if v > 0.5 else 0)))(perfil[min(len(perfil) - 1, round(v * (len(perfil) - 1)))]), 4, 8, cor, 0.022)
    for s in (-1, 1):
        tubo(p, [(s * 0.23, 0, 0.23), (s * 0.18, 0.425, 0.17)], 0.014, aco, 6)
        tubo(p, [(s * 0.23, 0, -0.25), (s * 0.17, 0.425, -0.1)], 0.014, aco, 6)
        tubo(p, [(s * 0.18, 0.42, 0.17), (s * 0.17, 0.42, -0.1)], 0.014, aco, 6)
    for z in (0.17, -0.1): tubo(p, [(-0.18, 0.42, z), (0.18, 0.42, z)], 0.014, aco, 6)


@fino('te_estante', 1.34, 0.36, 2.06, 'estante de livros e pastas da estação; encostar na parede', variantes=3)
def estanteLivros(p, rng, i):
    for x in (-0.64, 0.64): cx(p, x - 0.025, 0, -0.17, x + 0.025, 2.04, 0.17, 'PlankLight', 0.008)
    cx(p, -0.66, 2.0, -0.175, 0.66, 2.05, 0.175, 'PlankLight', 0.01)
    cx(p, -0.62, 0.02, -0.17, 0.62, 2.0, -0.15, 'PlankDark', 0)
    cores = ('BossReserved05', laranja, 'LabTeal', 'HullRed', 'Paper', 'TrinitMid', 'DeepBlue', 'Hazard', 'PlasterPeach')
    for q in range(5):
        y = 0.08 + q * 0.39
        cx(p, -0.615, y - 0.03, -0.15, 0.615, y, 0.165, 'PlankLight', 0)
        x = -0.6
        while x < 0.5:
            w, h, d = rng.uniform(0.05, 0.15), rng.uniform(0.22, 0.32), rng.uniform(0.08, 0.13)
            if rng.random() < 0.13:
                x += 0.14
                continue
            if rng.random() < 0.12: tor(p, [(0.05, 0), (0.06, 0.07), (0.045, 0.14)], rng.choice(cores), 8, (x + 0.07, y, 0.02))
            else: cx(p, x, y, -0.14, x + w - 0.006, y + h, d, rng.choice(cores), 0)
            x += max(w, 0.05)


@fino('te_hastes', 3.3, 1.0, 1.1, 'cavalete com hastes de perfuração empilhadas')
def hastes(p, rng, i):
    for x in (-1.1, 1.1):
        cx(p, x - 0.06, 0, -0.46, x + 0.06, 0.1, 0.46, aco, 0.01)
        for z in (-0.4, 0.4): cx(p, x - 0.05, 0.1, z - 0.05, x + 0.05, 1.06, z + 0.05, laranja, 0.01)
        cx(p, x - 0.05, 0.1, -0.35, x + 0.05, 0.16, 0.35, laranja, 0)
    for q, n in enumerate((6, 5, 6, 5)):
        for k in range(n):
            z, y, d = (k - (n - 1) / 2) * 0.115, 0.216 + q * 0.1, rng.uniform(-0.07, 0.07)
            tor(p, [(0.03, -1.56 + d), (0.055, -1.5 + d), (0.055, 1.44 + d), (0.045, 1.46 + d), (0.045, 1.54 + d)], lambda a, j: 'Brass' if a == 3 else acoClaro, 8, (0, y, z), 'x')


nomesEstacao = ['te_andaime', 'te_cadeira_caida', 'te_estante', 'te_hastes', 'te_calha', 'te_cadeira', 'te_testemunhos', 'te_serra_gelo', 'te_bloco_gelo', 'te_hidroponia', 'te_mesa_posta', 'te_casacos', 'te_beliche', 'te_telescopio', 'te_caixas', 'te_trator_neve', 'te_moto_neve', 'te_treno', 'te_aviao', 'te_estacao_tempo', 'te_perna', 'te_mastro', 'te_estaca', 'te_boneco', 'te_tanque', 'te_farol_pista']
if __name__ == '__main__': confereFina(nomesEstacao)
