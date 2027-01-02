from OFICINA_acervo_cidade_kit import *
from OFICINA_acervo_forma_casa import *
import OFICINA_acervo_forma as fm
from OFICINA_acervo_mecanica import balde, barrote, chanfro, curvado, lenho, manopla, motor_eletrico, polia, correia, saca, sacoEmPe, texto_curvo, torneado, viga_curva, palha, monte, mancal, eixo_de

cobre, cobreFundo = 'CopperWorn', 'AgedGoldDark'
grupos = {}


def malhaLisa(kit, m, grade, cor, cima=True):
    bm = kit.bm
    liso = bm.faces.layers.int.get('liso') or bm.faces.layers.int.new('liso')
    pts = [[Vector(m @ Vector(q)) for q in linha] for linha in grade]
    soma = Vector((0, 0, 0))
    for a, b in zip(pts, pts[1:]):
        for i in range(len(a) - 1): soma += (a[i + 1] - a[i]).cross(b[i] - a[i])
    vira = (soma.y < 0) == cima
    unidos = {}

    def vert(q):
        chave = tuple(round(v, 3) for v in q)
        if chave not in unidos: unidos[chave] = bm.verts.new(q)
        return unidos[chave]
    vs = [[vert(q) for q in linha] for linha in pts]
    for a, b in zip(vs, vs[1:]):
        for i in range(len(a) - 1):
            quad = list(dict.fromkeys((a[i], a[i + 1], b[i + 1], b[i])))
            if len(quad) < 3 or len(quad) == 4 and bm.faces.get(quad) or len(quad) == 3 and bm.faces.get(quad): continue
            f = bm.faces.new(quad[::-1] if vira else quad)
            f.material_index = kit.slot(cor)
            f[liso], f.smooth = 1, True


def passos(L, passo, a, b, r=0.26):
    beira = [0.0, 0.03, 0.1, 0.2]
    if L < 1.1: beira = [q * L / 1.1 for q in beira]
    s0, s1 = beira if a else [0.0], [L - q for q in reversed(beira)] if b else [L]
    n = max(1, round((s1[0] - s0[-1]) / passo))
    return s0 + [s0[-1] + (s1[0] - s0[-1]) * i / n for i in range(1, n)] + s1


def boleado(d, r=0.26): return 1.0 if d >= r else math.sqrt(max(0.0, 1 - (1 - max(0.0, d) / r) ** 2))


def neveEm(kit, m, p, T=0.24, redondas=(True, True, True, True), aba=True, passo=0.6, cor='Snow', fase=0.0):
    p = [Vector(q) for q in p]
    L, H = max((p[1] - p[0]).length, (p[2] - p[3]).length), ((p[2] + p[3]) / 2 - (p[0] + p[1]) / 2).length
    U, V = passos(L, passo, redondas[3], redondas[1]), passos(H, passo, redondas[0] and not aba, redondas[2])
    r = min(0.26, L * 0.3, H * 0.3)
    eixo = (p[1] - p[0]) if (p[1] - p[0]).length > 0.01 else (p[2] - p[3])
    fora = Vector((eixo.z, 0, -eixo.x)).normalized()
    if fora.dot((p[0] + p[1]) / 2 - (p[2] + p[3]) / 2) < 0: fora = -fora

    def onda(q):
        w = m @ q
        return 1 + 0.2 * noise.noise(Vector((w.x * 0.55 + fase, w.y * 0.3, w.z * 0.55))) + 0.09 * noise.noise(Vector((w.x * 1.7, 3.1 + fase, w.z * 1.7)))
    lado = lambda u: min(boleado(u, r) if redondas[3] else 1.0, boleado(L - u, r) if redondas[1] else 1.0)
    linhas = []
    if aba and redondas[0]:
        for sai, y, k in ((0.0, -0.08, 0), (0.06, -0.1, 0), (0.125, -0.03, 0), (0.12, 0.45, 1), (0.05, 0.85, 1)):
            linha = []
            for u in U:
                q, s = p[0].lerp(p[1], u / L), lado(u)
                linha.append(q + fora * sai * (0.35 + 0.65 * s) * onda(q) + Vector((0, (y * T * onda(q) if k else y) * max(s, 0.02 if k else 0.3), 0)))
            linhas.append(linha)
    for v in V:
        if v == 0 and linhas: continue
        s = min(boleado(v, r) if redondas[0] and not aba else 1.0, boleado(H - v, r) if redondas[2] else 1.0)
        linha = []
        for u in U:
            q = p[0].lerp(p[1], u / L).lerp(p[3].lerp(p[2], u / L), v / H)
            linha.append(q + Vector((0, T * s * lado(u) * onda(q) - 0.004, 0)))
        linhas.append(linha)
    malhaLisa(kit, m, linhas, cor)


def neveP(p, x0, x1, z0, z1, y, T=0.12, passo=0.3, y1=None): neveEm(p.k, p.m, [(x0, y, z1), (x1, y, z1), (x1, y if y1 is None else y1, z0), (x0, y if y1 is None else y1, z0)], T, aba=False, passo=passo)


def ripado(p, x0, x1, y0, y1, z0, z1, n, cores, lado='x', vao=0.012, em='k'):
    a, b = {'x': (x0, x1), 'y': (y0, y1), 'z': (z0, z1)}[lado]
    w = (b - a) / n
    for q in range(n):
        q0, q1 = a + w * q + vao / 2, a + w * (q + 1) - vao / 2
        c = cores if isinstance(cores, str) else cores[q % len(cores)]
        chanfro(p, *((q0, y0, z0, q1, y1, z1) if lado == 'x' else (x0, q0, z0, x1, q1, z1) if lado == 'y' else (x0, y0, q0, x1, y1, q1)), c, 0.006, em)


def galhoNevado(p, base, giro, comp, larg, cai, cor, neve=1.0, em='k'):
    base, (d, l) = Vector(base), fm.rumo(giro)
    centro = lambda t: base + d * comp * t + Vector((0, comp * (0.1 * t - cai * t * t), 0))
    verde = [[centro(t) + l * u * larg * w + Vector((0, h * larg, 0)) for u, h in ((-1, -0.12 * w), (0, -0.3 * w), (1, -0.12 * w), (0, 0.2 * w))] for t, w in ((0, 0.16), (0.36, 0.5), (0.72, 0.46), (1, 0.04))]
    p.aneis(verde, cor, em=em, liso=False)
    if neve: p.aneis([[centro(t) + l * u * larg * w + Vector((0, h, 0)) for u, h in ((-1, 0.05 * larg), (0, 0.02 * larg), (1, 0.05 * larg), (0.5, (0.12 + 0.1 * w) * larg * neve + 0.03), (-0.5, (0.12 + 0.1 * w) * larg * neve + 0.03))] for t, w in ((0.12, 0.12), (0.46, 0.4), (0.9, 0.16))], 'Snow', liso=True, em=em)


@fino('tc_pinheiro', 4.6, 4.6, 8.6, 'pinheiro com neve nos galhos, quatro portes', solido=[(-0.2, 0, -0.2, 0.2, 5.0, 0.2)], pegada=(-0.35, 0, -0.35, 0.35, 5.0, 0.35), centra='', fora=True, variantes=4)
def tcPinheiro(p, rng, i):
    h, r, n = ((8.6, 2.2, 8), (6.2, 1.75, 7), (10.2, 2.45, 9), (4.2, 1.35, 6))[i]
    p.cano([(0, -0.15, 0), (0.03, h * 0.4, 0.02), (0, h * 0.94, 0)], [h * 0.026, h * 0.017, 0.02], 'BarkDark', 8, tampas=(False, True))
    for q in range(n):
        t = q / (n - 1)
        y, rr, m = h * (0.15 + 0.74 * (1 - (1 - t) ** 1.45)), r * (1 - t) ** 0.8 + 0.34, max(5, round(8 - 3 * t))
        for k in range(m):
            comp = rr * rng.uniform(0.86, 1.08)
            galhoNevado(p, (0, y + rng.uniform(-0.1, 0.1), 0), 360 * (k + 0.5 * (q % 2)) / m + rng.uniform(-9, 9), comp, comp * 0.42 + 0.16, 0.38 - 0.02 * t, ('PineDark', 'PineMid')[(q + k) % 2], rng.uniform(0.75, 1.15))
    p.aneis([[(math.cos(math.tau * k / 6) * w, y, math.sin(math.tau * k / 6) * w) for k in range(6)] for y, w in ((h * 0.84, 0.34), (h * 0.92, 0.18), (h, 0.01))], 'PineMid')
    p.aneis([[(math.cos(math.tau * k / 6) * w, y, math.sin(math.tau * k / 6) * w) for k in range(6)] for y, w in ((h * 0.925, 0.185), (h * 0.955, 0.16), (h * 1.012, 0.02))], 'Snow', liso=True)


def caixaCanteiro(p, w, d, h):
    for z in (-d / 2 + 0.03, d / 2 - 0.03): ripado(p, -w / 2, w / 2, 0.02, h, z - 0.03, z + 0.03, 2, ('PlankDark', 'WoodLight'), 'y')
    for x in (-w / 2 + 0.03, w / 2 - 0.03): ripado(p, x - 0.03, x + 0.03, 0.02, h, -d / 2 + 0.06, d / 2 - 0.06, 2, ('WoodLight', 'PlankDark'), 'y')
    for x in (-w / 2 + 0.02, 0, w / 2 - 0.02):
        for z in (-d / 2 - 0.015, d / 2 + 0.015): chanfro(p, x - 0.045, 0, z - 0.03, x + 0.045, h + 0.05, z + 0.03, 'WoodDark')
    nx, nz = 10, 4
    malhaLisa(p.k, p.m, [[(-w / 2 + 0.05 + (w - 0.1) * a / nx, h - 0.05 + 0.03 * math.sin(a * 2.3 + b * 1.7), -d / 2 + 0.05 + (d - 0.1) * b / nz) for a in range(nx + 1)] for b in range(nz + 1)], 'Soil')


def pePlaca(p, x, z, y, texto):
    chanfro(p, x - 0.012, y - 0.1, z - 0.008, x + 0.012, y + 0.2, z + 0.008, 'WoodLight', em='d')
    chanfro(p, x - 0.15, y + 0.17, z + 0.008, x + 0.15, y + 0.29, z + 0.022, 'PlankLight', em='d')
    p.texto(texto, (x, y + 0.23, z + 0.024), 0.055, 'BarkDark', em='d', largura=0.25)


@fino('tc_canteiro', 2.4, 1.0, 1.7, 'canteiro de estufa em caixote: tomate, repolho, tulipa, lavanda, rosa e girassol', variantes=6)
def tcCanteiro(p, rng, i):
    w, d, h = 2.34, 0.92, 0.46
    caixaCanteiro(p, w, d, h)
    pePlaca(p, -w / 2 + 0.24, d / 2 - 0.1, h, ('TOMATE', 'REPOLHO', 'TULIPA', 'LAVANDA', 'ROSA', 'GIRASSOL')[i])
    if i == 0:
        for q in range(4):
            x = -0.84 + q * 0.56
            p.cano([(x, h - 0.1, 0), (x + 0.01, h + 1.22, 0)], 0.014, 'WoodLight', 6)
            pts = [(x + 0.05 + 0.035 * math.sin(t * 1.9 + q), h - 0.06 + t * 0.2, 0.03 * math.cos(t * 2.1)) for t in range(7)]
            p.cano(pts, 0.013, 'CropGreen', 5)
            for k in range(12):
                y = h + 0.1 + k * 0.095
                fm.folhaViva(p, (x + 0.04, y, 0), k * 137 + q * 40, rng.uniform(0.24, 0.36), 0.17, 'LeafMid' if k % 2 else 'CropGreen', 'LeafLight', 0.5, 0.75, 3)
            for k in range(8):
                g, y = math.radians(k * 100 + q * 60), h + 0.18 + k * 0.105
                c = (x + 0.04 + math.sin(g) * 0.14, y, math.cos(g) * 0.14)
                p.cano([(x + 0.05, y + 0.07, 0), (c[0] * 0.6 + (x + 0.05) * 0.4, y + 0.08, c[2] * 0.6), (c[0], y + 0.035, c[2])], 0.006, 'CropGreen', 4, em='d')
                p.aneis([anelFlor((c[0], c[1] + y_ * g_, c[2]), r_ * g_, 6) for g_ in [0.05 if k % 3 else 0.042] for y_, r_ in ((-0.9, 0.35), (-0.4, 0.93), (0.35, 0.95), (0.85, 0.4))], ('Red', 'JumpOrange', 'Red')[k % 3], liso=True)
    elif i == 1:
        for q in range(8): fm.repolho(p, -0.84 + (q % 4) * 0.56, h - 0.02, -0.21 + (q // 4) * 0.42, rng.uniform(0.17, 0.2), semente=q + 1, n=11)
    else:
        n = (0, 0, 9, 11, 7, 5)[i]
        for f, z in enumerate((-0.27, 0.0, 0.27) if i != 5 else (-0.2, 0.2)):
            for a in range(n): florNova(p, -w / 2 + 0.2 + (w - 0.4) * (a + 0.5 * (f % 2)) / (n - 0.5) + rng.uniform(-0.03, 0.03), h - 0.05, z + rng.uniform(-0.03, 0.03), i, a * 3 + f, rng)


def anelFlor(c, r, n, d=(0, 1, 0), fase=0.0, onda=0.0):
    eixo = Vector(d).normalized()
    u = eixo.cross(Vector((0, 0, 1) if abs(eixo.z) < 0.9 else (1, 0, 0))).normalized()
    v = eixo.cross(u)
    return [Vector(c) + (u * math.cos(math.tau * k / n + fase) + v * math.sin(math.tau * k / n + fase)) * r * (1 + onda * (-1) ** k) for k in range(n)]


def florNova(p, x, y, z, i, q, rng):
    alto = {2: 0.4, 3: 0.5, 4: 0.5, 5: 1.05}[i] * rng.uniform(0.86, 1.14)
    tomba = Vector((rng.uniform(-0.06, 0.06), 0, rng.uniform(-0.05, 0.08))) * alto * 2
    topo = Vector((x, y + alto, z)) + tomba
    verde = ('CropGreen', 'LeafMid', 'JungleGrass')[q % 3]
    p.aneis([anelFlor((x, y, z), 0.011, 3), anelFlor(Vector((x, y + alto * 0.55, z)) + tomba * 0.35, 0.009, 3), anelFlor(topo, 0.007, 3)], 'CropGreen', (False, False))
    giro = rng.uniform(0, 360)
    if i == 2:
        cor = ('Red', 'BlossomYellow', 'BlossomPink', 'JumpOrange')[(q // 4 + q % 2) % 4]
        for k in range(2): fm.folhaViva(p, (x, y, z), giro + k * 170, 0.3, 0.075, verde, None, 1.15, 0.6, 3)
        p.aneis([anelFlor(topo + Vector((0, d, 0)), r, 6, onda=o) for d, r, o in ((-0.015, 0.012, 0), (0.02, 0.042, 0), (0.06, 0.044, 0), (0.105, 0.03, 0.28))], cor, liso=True)
    elif i == 3:
        for k in range(3): fm.folhaViva(p, (x, y, z), giro + k * 120, 0.24, 0.03, ('LeafLight', 'JungleGrass')[k % 2], None, 1.3, 0.5, 2)
        for k in range(3):
            c = topo + Vector((math.cos(k * 2.1) * 0.035 * (k > 0), -0.03 * k, math.sin(k * 2.1) * 0.035 * (k > 0)))
            p.aneis([anelFlor(c + Vector((0, d, 0)), r, 5, fase=d * 20, onda=0.12) for d, r in ((-0.12, 0.01), (-0.08, 0.026), (0.0, 0.024), (0.09, 0.004))], ('GeodePurple', 'BossReserved05', 'GeodePurple')[k])
    elif i == 4:
        for k in range(5): fm.folhaViva(p, (x, y + 0.08 + k * 0.075, z), giro + k * 137, 0.17, 0.1, verde, None, 0.5, 0.6, 2)
        cor = ('Red', 'BlossomPink', 'EyeWhite', 'HullRed')[(q // 3) % 4]
        for k, (r, d) in enumerate(((0.062, 0.0), (0.045, 0.02), (0.024, 0.035))): p.aneis([anelFlor(topo + Vector((0, -0.03 + d * 0.5, 0)), r * 0.35, 6, fase=k * 0.5), anelFlor(topo + Vector((0, d, 0)), r, 6, fase=k * 0.5, onda=0.1), anelFlor(topo + Vector((0, d + 0.018, 0)), r * 0.8, 6, fase=k * 0.5, onda=0.1)], cor, (True, True), liso=True)
    else:
        for k in range(5): fm.folhaViva(p, (x, y + 0.15 + k * 0.15, z), giro + k * 137, 0.26, 0.19, verde, 'LeafLight', 0.4, 0.8, 3)
        d = Vector((rng.uniform(-0.3, 0.3), 0.35, 1.0)).normalized()
        c = topo + d * 0.03
        p.aneis([anelFlor(c - d * 0.03, 0.05, 9, d), anelFlor(c + d * 0.012, 0.085, 9, d), anelFlor(c + d * 0.024, 0.05, 9, d)], 'BarkDark', liso=True)
        fora_, dentro_ = anelFlor(c - d * 0.005, 0.19, 24, d), anelFlor(c, 0.075, 24, d)
        for k in range(12): fm.dupla(p.k, [dentro_[2 * k], fora_[2 * k + 1], dentro_[(2 * k + 2) % 24]], ('BlossomYellow', 'MechaYellow')[k % 2])


@fino('tc_mudas', 2.2, 0.75, 1.25, 'bancada de mudas com bandejas, regador e vasos', tampos=[(0.86, -1.0, -0.6, -0.3, 0.3)], frente=0.7, variantes=2)
def tcMudas(p, rng, i):
    for x in (-1.0, 1.0):
        for z in (-0.3, 0.3): chanfro(p, x - 0.04, 0, z - 0.04, x + 0.04, 0.82, z + 0.04, 'WoodDark')
        chanfro(p, x - 0.03, 0.2, -0.27, x + 0.03, 0.27, 0.27, 'WoodDark')
    ripado(p, -1.08, 1.08, 0.82, 0.86, -0.36, 0.36, 5, ('PlankLight', 'WoodLight'), 'z')
    ripado(p, -0.98, 0.98, 0.27, 0.3, -0.28, 0.28, 4, ('PlankDark', 'WoodLight'), 'z')
    for q in range(3):
        x = -0.32 + q * 0.5
        chanfro(p, x - 0.21, 0.86, -0.17, x + 0.21, 0.93, 0.17, 'TrinitDark', 0.01)
        chanfro(p, x - 0.19, 0.928, -0.15, x + 0.19, 0.937, 0.15, 'Soil')
        for a in range(4):
            for b in range(3):
                c = (x - 0.14 + a * 0.094, 0.93, -0.1 + b * 0.1)
                for g in range(2): fm.folhaViva(p, c, g * 180 + a * 31 + b * 47 + q * 11, rng.uniform(0.08, 0.13), 0.05, ('LeafLight', 'CropGreen', 'LeafMid')[(q + i) % 3], None, 1.1, 0.7, 2, em='d')
    for q in range(4): fm.vasoPlanta(p, -0.78 + q * 0.48, 0.3, 0.02 * (-1) ** q, 0.1, 0.17, ('samambaia', 'geranio', 'espada', 'margarida')[(q + i) % 4], semente=q + 5, s=0.55)
    torneado(p, [(0.095, 0.0), (0.1, 0.01), (0.1, 0.2), (0.075, 0.23)], 'BossReserved05', (-0.83, 0.86, 0.02), lados=16, liso=True)
    p.cano([(-0.74, 0.9, 0.02), (-0.6, 1.0, 0.02), (-0.52, 1.1, 0.02)], [0.018, 0.014, 0.012], 'BossReserved05', 8)
    torneado(p, [(0.012, 0), (0.035, 0.04), (0.02, 0.046)], 'Brass', (-0.525, 1.09, 0.02), lados=12)
    p.cano([(-0.83, 1.08, 0.02), (-0.88, 1.2, 0.02), (-0.98, 1.12, 0.02), (-0.93, 0.95, 0.02)], 0.011, 'BossReserved05', 7, 0.04)


@fino('tc_bomba', 1.9, 0.95, 1.75, 'bomba de agua termal com motor, manometro e registro', frente=0.7, variantes=2)
def tcBomba(p, rng, i):
    cor = ('JumpOrange', 'BossReserved07')[i]
    chanfro(p, -0.92, 0, -0.42, 0.92, 0.16, 0.42, 'Concrete', 0.03)
    chanfro(p, -0.8, 0.16, -0.3, 0.8, 0.22, 0.3, 'SteelGrayDark', 0.01)
    motor_eletrico(p, -0.42, 0.22, 0, 0.21, 0.58, cor, 'x')
    torneado(p, [(0.035, -0.12), (0.035, 0.24)], 'SteelGrayLight', (0, 0.4825, 0), 'x', 12)
    torneado(p, [(0.09, -0.02), (0.09, 0.04)], 'SteelGrayDark', (0.02, 0.4825, 0), 'x', 14)
    torneado(p, [(0.1, 0.17), (0.26, 0.2), (0.3, 0.26), (0.3, 0.4), (0.26, 0.46), (0.12, 0.49), (0.12, 0.62)], cor, (0, 0.4825, 0), 'x', 24, liso=True)
    chanfro(p, 0.22, 0.2, -0.16, 0.44, 0.3, 0.16, cor)
    p.cano([(0.33, 0.6, 0), (0.33, 1.05, 0), (0.33, 1.32, 0), (0.33, 1.44, 0.0), (0.33, 1.44, -0.42)], 0.085, 'SteelGrayLight', 14, 0.1)
    p.cano([(0.6, 0.4825, 0), (0.78, 0.4825, 0), (0.78, 0.4825, -0.44)], 0.085, 'SteelGrayLight', 14, 0.1)
    for c, e in (((0.33, 0.84, 0), 'y'), ((0.33, 1.44, -0.3), 'z'), ((0.78, 0.4825, -0.3), 'z'), ((0.62, 0.4825, 0), 'x')):
        torneado(p, [(0.14, -0.035), (0.14, 0.035)], cor, c, e, 16)
        for q in range(6):
            a = math.tau * q / 6
            u, v = math.cos(a) * 0.115, math.sin(a) * 0.115
            d = {'y': (u, 0, v), 'z': (u, v, 0), 'x': (0, u, v)}[e]
            torneado(p, [(0.014, -0.05), (0.014, 0.05)], 'SteelGrayDark', tuple(c[k] + d[k] for k in range(3)), e, 6, em='d')
    chanfro(p, 0.24, 0.96, -0.09, 0.42, 1.14, 0.09, cor, 0.02)
    p.cano([(0.33, 1.05, 0.08), (0.33, 1.05, 0.2)], 0.016, 'SteelGrayLight', 8)
    manopla(p, (0.33, 1.05, 0.21), 0.13, 'z', 'Red')
    p.cano([(0.33, 1.24, 0.07), (0.33, 1.24, 0.13)], 0.015, 'Brass', 8)
    torneado(p, [(0.075, 0.13), (0.085, 0.14), (0.085, 0.175), (0.07, 0.18)], 'Brass', (0.33, 1.24, 0), 'z', 20)
    torneado(p, [(0.07, 0.18), (0.069, 0.183)], 'EyeWhite', (0.33, 1.24, 0), 'z', 20, (False, True))
    barrote(p, (0.33, 1.24, 0.187), (0.37, 1.28, 0.187), 0.008, 0.004, 'Red', em='d')
    chanfro(p, -0.75, 0.86, -0.1, -0.35, 1.3, 0.06, 'SteelGrayLight', 0.02)
    for x in (-0.7, -0.4): chanfro(p, x - 0.025, 0.2, -0.27, x + 0.025, 1.2, -0.22, 'SteelGrayDark'), chanfro(p, x - 0.025, 1.0, -0.23, x + 0.025, 1.06, -0.09, 'SteelGrayDark')
    for x, c in ((-0.65, 'Red'), (-0.55, 'BlossomYellow'), (-0.45, 'CropGreen')): torneado(p, [(0.026, 0.055), (0.026, 0.085), (0.015, 0.09)], c, (x, 1.2, 0), 'z', 12)
    chanfro(p, -0.68, 0.95, 0.058, -0.42, 1.09, 0.068, 'EyeWhite')
    p.cano([(-0.42, 0.74, 0), (-0.42, 0.8, -0.02), (-0.5, 0.88, -0.02)], 0.018, 'Rubber', 7, 0.03)


@fino('tc_trocador', 2.9, 1.15, 2.2, 'tanque trocador de calor deitado, forrado de cobre, com canos e mostradores', frente=0.7)
def tcTrocador(p, rng, i):
    for x in (-0.9, 0.9):
        p.prisma([(-0.44, 0.0), (0.44, 0.0), (0.44, 0.5), (0.36, 0.62), (-0.36, 0.62), (-0.44, 0.5)], 'x', x - 0.1, x + 0.1, 'Brick')
        chanfro(p, x - 0.15, 0, -0.5, x + 0.15, 0.1, 0.5, 'Concrete', 0.02)
    torneado(p, [(0.02, -1.35), (0.2, -1.33), (0.38, -1.24), (0.46, -1.1), (0.46, 1.1), (0.38, 1.24), (0.2, 1.33), (0.02, 1.35)], cobre, (0, 0.98, 0), 'x', 28, liso=True)
    for x in (-1.08, -0.62, 0, 0.62, 1.08):
        torneado(p, [(0.462, x - 0.035), (0.478, x - 0.03), (0.478, x + 0.03), (0.462, x + 0.035)], cobreFundo, (0, 0.98, 0), 'x', 28, (False, False))
        for q in range(3): p.bola((x, 0.98 + math.sin(math.radians(20 + q * 55)) * 0.48, math.cos(math.radians(20 + q * 55)) * 0.48), 0.018, 'Brass', 0, em='d')
    for x, cor in ((-0.4, 'HullRed'), (0.4, 'BossReserved05')):
        p.cano([(x, 1.38, 0), (x, 1.85, 0), (x, 1.98, -0.1), (x, 1.98, -0.55)], 0.075, cor, 14, 0.12)
        torneado(p, [(0.125, 1.5), (0.125, 1.56)], 'SteelGrayDark', (x, 0, 0), 'y', 16)
        torneado(p, [(0.125, -0.42), (0.125, -0.36)], 'SteelGrayDark', (x, 1.98, 0), 'z', 16)
        p.cano([(x, 1.7, 0.06), (x, 1.7, 0.16)], 0.014, 'SteelGrayLight', 8)
        manopla(p, (x, 1.7, 0.17), 0.1, 'z', 'EyeWhite')
    for q, x in enumerate((-0.3, 0.0, 0.3)):
        torneado(p, [(0.08, 0.45), (0.095, 0.46), (0.095, 0.51), (0.08, 0.52)], 'Brass', (x, 1.05, 0), 'z', 20)
        torneado(p, [(0.08, 0.52), (0.079, 0.523)], 'EyeWhite', (x, 1.05, 0), 'z', 20, (False, True))
        a = math.radians(40 + q * 45)
        barrote(p, (x, 1.05, 0.527), (x + math.cos(a) * 0.06, 1.05 + math.sin(a) * 0.06, 0.527), 0.009, 0.004, 'Red', em='d')
    p.texto('FONTE 71', (0, 0.82, 0.462), 0.1, 'EyeWhite', em='d')


def treno(p, rng, y=0.0, cor='LogLight', escuro='WoodLight', carga=True, falta=False):
    with p.frame(0, y, 0):
        for s in (-1, 1):
            if falta and s > 0: continue
            pts = curvado([(s * 0.27, 0.03, -1.3), (s * 0.27, 0.025, 0.6), (s * 0.26, 0.05, 0.95), (s * 0.24, 0.2, 1.2), (s * 0.2, 0.4, 1.28)], 4)
            viga_curva(p, pts, 0.055, 0.032, cor, (1, 0, 0), liso=True)
            viga_curva(p, [(q[0], q[1] - 0.019, q[2]) for q in pts[:-3]], 0.04, 0.007, 'SteelGrayLight', (1, 0, 0), liso=True)
        for s in (-1, 1):
            for z, h in ((-0.75, 0.62), (-0.2, 0.44), (0.4, 0.38)):
                barrote(p, (s * 0.265, 0.04, z), (s * 0.235, h, z - 0.05), 0.045, 0.03, escuro)
                for q in (0.2, h - 0.06): p.cano([(s * 0.285, q, z - 0.02), (s * 0.255, q, z + 0.012), (s * 0.225, q, z - 0.02), (s * 0.255, q, z - 0.055)], 0.007, 'Rope', 5, fechado=True, em='d')
            p.cano([(s * 0.235, 0.88, -1.02), (s * 0.235, 0.6, -0.8), (s * 0.235, 0.42, -0.2), (s * 0.235, 0.36, 0.4), (s * 0.22, 0.38, 1.24)], 0.018, cor, 8, 0.1)
            barrote(p, (s * 0.265, 0.045, -1.15), (s * 0.235, 0.86, -1.02), 0.04, 0.028, escuro)
        for z in (-0.75, -0.2, 0.4): barrote(p, (-0.255, 0.2, z), (0.255, 0.2, z), 0.04, 0.03, escuro)
        ripado(p, -0.23, 0.23, 0.215, 0.235, -0.85, 0.9, 5, (cor, escuro), 'x', 0.03)
        p.cano([(-0.235, 0.86, -1.02), (-0.2, 1.0, -1.08), (0, 1.05, -1.1), (0.2, 1.0, -1.08), (0.235, 0.86, -1.02)], 0.02, cor, 9, 0.08)
        for q in range(7): p.cano([(-0.12 + q * 0.04, 1.02 + 0.03 * math.sin(math.pi * q / 6), -1.1 - 0.021), (-0.1 + q * 0.04, 1.03 + 0.03 * math.sin(math.pi * q / 6), -1.1 + 0.021)], 0.012, 'Leather', 5, em='d')
        p.cano([(-0.21, 0.385, 1.24), (-0.14, 0.42, 1.38), (0, 0.44, 1.44), (0.14, 0.42, 1.38), (0.21, 0.385, 1.24)], 0.018, cor, 8, 0.08)
        if carga:
            fm.manta(p, [[(-0.24 + 0.48 * a / 8, 0.24 + (0.34 * (1 - (abs(a - 4) / 4) ** 3.2) + 0.03 * math.sin(a * 2 + b)) * (max(0.0, math.sin(math.pi * b / 9)) ** 0.4) * (1.0 if b < 6 else 0.8), -0.72 + 1.5 * b / 9) for a in range(9)] for b in range(10)], 'HullRed')
            for z in (-0.45, 0.02, 0.45):
                p.cano([(-0.265, 0.24, z)] + [(-0.25 + 0.5 * a / 6, 0.24 + 0.4 * (1 - (abs(a - 3) / 3) ** 3) * (0.98 if z < 0.4 else 0.8), z) for a in range(1, 6)] + [(0.265, 0.24, z)], 0.01, 'Rope', 5)
            saca(p, (0, 0.66, -0.5), 0.38, 0.17, 0.26, 'Canvas', 90)


@fino('tc_treno', 0.62, 2.8, 1.1, 'treno de caes com carga amarrada ou vazio; frente em +z', fora=True, variantes=2, solido=[(-0.29, 0, -1.2, 0.29, 0.6, 1.3)])
def tcTreno(p, rng, i): treno(p, rng, 0.0, ('LogLight', 'BirchBark')[i], ('WoodLight', 'WoodDark')[i], i == 0)


@fino('tc_treno_obra', 1.15, 2.8, 1.85, 'treno em construcao sobre dois cavaletes, falta um patim', frente=0.7, solido=[(-0.5, 0, -1.2, 0.5, 1.2, 1.3)])
def tcTrenoObra(p, rng, i):
    for z in (-0.7, 0.55):
        chanfro(p, -0.52, 0.66, z - 0.05, 0.52, 0.76, z + 0.05, 'WoodDark')
        for s in (-1, 1):
            for v in (-1, 1): barrote(p, (s * 0.52, 0.0, z + v * 0.22), (s * 0.44, 0.68, z + v * 0.03), 0.06, 0.05, 'PlankDark')
            barrote(p, (s * 0.485, 0.3, z - 0.14), (s * 0.485, 0.3, z + 0.14), 0.05, 0.03, 'WoodDark')
    treno(p, rng, 0.76, 'BirchBark', 'LogLight', False, True)
    for q in range(16): p.cano([(rng.uniform(-0.5, 0.5), 0.012, rng.uniform(-1.1, 1.1) + d) for d in (0, 0.035, 0.07)], 0.012, ('LogLight', 'BirchBark')[q % 2], 5, 0.02, em='d')
    chanfro(p, 0.36, 0.76, -0.75, 0.5, 0.82, -0.55, 'WoodLight')


@fino('tc_casinha', 1.2, 1.45, 1.35, 'casinha de cao de treno com nome, palha e neve no telhado; boca em +z', fora=True, variantes=6, frente=0.8)
def tcCasinha(p, rng, i):
    cor, telha = (('TimberRed', 'RoofShingleDark'), ('PaintGreen', 'RoofShingle'), ('PlankDark', 'TimberRedDark'), ('BossReserved05', 'RoofShingleDark'), ('LogLight', 'PaintGreen'), ('MechaYellow', 'RoofShingleDark'))[i]
    w, d, h = 0.5, 0.58, 0.72
    chanfro(p, -w - 0.03, 0, -d - 0.02, w + 0.03, 0.1, d + 0.12, 'WoodDark', 0.012)
    for s in (-1, 1): ripado(p, s * w - 0.025, s * w + 0.025, 0.1, h, -d, d, 4, cor, 'y', 0.008)
    p.prisma([(-w, 0.1), (w, 0.1), (w, h), (0, h + 0.36), (-w, h)], 'z', -d - 0.01, -d + 0.04, cor)
    arco = [(math.cos(math.radians(a)) * 0.24, 0.42 + math.sin(math.radians(a)) * 0.22) for a in range(0, 181, 20)]
    p.prisma([(0.24, 0.1), (w, 0.1), (w, h), (0, h + 0.36), (0, 0.64)] + [q for q in reversed(arco[:4])], 'z', d - 0.04, d + 0.01, cor)
    p.prisma([(-w, 0.1), (-0.24, 0.1)] + [q for q in reversed(arco[-4:])] + [(0, 0.64), (0, h + 0.36), (-w, h)], 'z', d - 0.04, d + 0.01, cor)
    p.cano([(-0.25, 0.1, d + 0.012)] + [(x * 1.03, y, d + 0.012) for x, y in reversed(arco)] + [(0.25, 0.1, d + 0.012)], 0.022, 'BirchBark', 6)
    chanfro(p, -w + 0.02, 0.098, -d + 0.03, w - 0.02, 0.11, d - 0.03, 'Hay')
    palha(p, lambda: (rng.uniform(-0.4, 0.4), 0.115, rng.uniform(-0.4, 0.62)), 34, rng, 0.17)
    for s in (-1, 1):
        a, b = Vector((s * (w + 0.12), h - 0.09, 0)), Vector((0, h + 0.37, 0))
        nx = Vector((s * 0.46, 0.62, 0)).normalized() * 0.04
        p.aneis([[tuple(q + e + Vector((0, 0, z))) for q, e in ((a, Vector()), (b, Vector()), (b, Vector((0, 0.05, 0))), (a, nx))] for z in (-d - 0.13, d + 0.17)], telha)
        pq = [(s * (w + 0.12) + nx.x, h - 0.09 + nx.y, s * (d + 0.13)), (s * (w + 0.12) + nx.x, h - 0.09 + nx.y, -s * (d + 0.13)), (0, h + 0.415, -s * (d + 0.13)), (0, h + 0.415, s * (d + 0.13))]
        neveEm(p.k, p.m, pq, 0.12 + 0.02 * (i % 3), (True, True, False, True), False, 0.3, fase=i)
    chanfro(p, -0.3, 0.72, d + 0.01, 0.3, 0.86, d + 0.035, 'BirchBark', 0.008)
    p.texto(('TROVÃO', 'PIPOCA', 'NEVASCA', 'BOLACHA', 'FAROL', 'DONA NETA')[i], (0, 0.79, d + 0.037), 0.085, 'BarkDark', em='d', largura=0.52)
    p.cano([(w - 0.06, 0.32, d + 0.0), (w - 0.06, 0.32, d + 0.07), (w - 0.06, 0.24, d + 0.07)], 0.012, 'SteelGrayDark', 6)
    torneado(p, [(0.1, 0), (0.13, 0.02), (0.11, 0.09), (0.09, 0.09), (0.085, 0.03)], ('HullRed', 'BossReserved05')[i % 2], (-0.42, 0.0, d + 0.26), lados=16)
    torneado(p, [(0.09, 0.05), (0.001, 0.052)], 'GlacierIce', (-0.42, 0, d + 0.26), lados=14, tampas=(False, True))


def galhada(p, c, giro, s=1.0, cor='Bone', em='k', alce=True, lado=1, tomba=0.0):
    with p.frame(*c, giro, tomba, 0, s):
        if alce:
            eixo = [Vector(q) for q in ((0.0, 0, 0), (0.12, 0.02, 0.05), (0.26, 0.03, 0.1), (0.42, 0.1, 0.13), (0.56, 0.24, 0.12), (0.64, 0.42, 0.08), (0.66, 0.56, 0.04))]
            abre = (0.03, 0.028, 0.036, 0.1, 0.17, 0.14, 0.03)
            linhas = []
            for k, q in enumerate(eixo):
                d = (eixo[min(k + 1, 6)] - eixo[max(k - 1, 0)]).normalized()
                n = Vector((0, 0, 1)).cross(d).normalized()
                linhas.append([(lado * (q + n * u * abre[k] + Vector((0, 0, v))).x, (q + n * u * abre[k]).y, q.z + v) for u, v in ((-1, 0), (-0.5, -0.022), (0.5, -0.022), (1, 0), (0.5, 0.022), (-0.5, 0.022))])
            p.aneis(linhas, cor, liso=True, em=em)
            for a, b, m in (((0.3, 0.02, 0.1), (0.36, -0.1, 0.26), (0.34, -0.04, 0.2)), ((0.44, 0.04, 0.13), (0.6, -0.04, 0.24), (0.53, -0.02, 0.18)), ((0.58, 0.14, 0.12), (0.84, 0.14, 0.17), (0.72, 0.11, 0.15)), ((0.68, 0.28, 0.1), (0.94, 0.38, 0.1), (0.82, 0.3, 0.11)), ((0.7, 0.4, 0.07), (0.9, 0.62, 0.03), (0.82, 0.5, 0.05)), ((0.66, 0.5, 0.05), (0.72, 0.78, -0.02), (0.7, 0.64, 0.02))): p.cano([(lado * q[0], q[1], q[2]) for q in (a, m, b)], [0.034, 0.022, 0.004], cor, 7, 0.03, em=em)
        else:
            f = lambda pts, r: p.cano([(lado * q[0], q[1], q[2]) for q in pts], r, cor, 7, 0.04, em=em)
            f([(0, 0, 0), (0.12, 0.1, -0.05), (0.26, 0.3, -0.06), (0.3, 0.54, 0.02), (0.24, 0.76, 0.12)], [0.026, 0.024, 0.02, 0.014, 0.004])
            f([(0.04, 0.03, -0.01), (0.08, 0.08, 0.12), (0.1, 0.16, 0.22)], [0.018, 0.013, 0.004])
            f([(0.2, 0.2, -0.06), (0.32, 0.26, 0.04), (0.36, 0.36, 0.1)], [0.017, 0.012, 0.004])
            f([(0.3, 0.46, 0.0), (0.4, 0.56, -0.02), (0.46, 0.68, 0.0)], [0.014, 0.01, 0.003])


@fino('tc_chifres', 1.9, 0.34, 0.95, 'galhada de alce num escudo de madeira', onde='parede', solido=None, variantes=2)
def tcChifres(p, rng, i):
    laminaFina(p, [(-0.17, 0.12), (0.0, 0.0), (0.17, 0.12), (0.2, 0.36), (0.12, 0.46), (0, 0.42), (-0.12, 0.46), (-0.2, 0.36)], 0.04, 'WoodDark', lambda u, v, t: (u, v, t), 0.008)
    torneado(p, [(0.09, 0.0), (0.085, 0.04), (0.05, 0.075), (0.01, 0.085)], 'BarkLight', (0, 0.26, 0.038), 'z', 16, liso=True)
    for s in (-1, 1): galhada(p, (s * 0.03, 0.27, 0.08), 0, 1.0, ('Bone', 'BirchBark')[i], alce=i == 0, lado=s)


@fino('tc_lustre_chifres', 1.7, 1.7, 1.45, 'lustre redondo feito de galhadas de rena com velas eletricas', onde='teto', solido=None, luz=(0, -1.0, 0))
def tcLustre(p, rng, i):
    torneado(p, [(0.02, -0.04), (0.08, -0.035), (0.08, 0.0)], 'BarkDark', (0, 0, 0), lados=16)
    p.cano([(0, -0.03, 0), (0, -0.62, 0)], 0.012, 'MetalDark', 8)
    torneado(p, [(0.01, -1.12), (0.05, -1.08), (0.07, -1.0), (0.05, -0.9), (0.035, -0.6), (0.02, -0.55)], 'BarkDark', (0, 0, 0), lados=14, liso=True)
    n = 6
    for q in range(n):
        g = 360 * q / n
        d, l = fm.rumo(g)
        with p.frame(0, 0, 0, g):
            p.cano([(0, -1.0, 0.04), (0.03, -1.12, 0.3), (0.0, -1.1, 0.58), (0.0, -0.98, 0.74)], [0.024, 0.026, 0.022, 0.016], 'BirchBark', 8, 0.08)
            p.cano([(0.02, -1.12, 0.3), (0.14, -1.0, 0.44), (0.2, -0.8, 0.5)], [0.02, 0.014, 0.004], 'BirchBark', 7, 0.05)
            p.cano([(0.0, -1.1, 0.5), (-0.13, -1.02, 0.62), (-0.18, -0.84, 0.72)], [0.018, 0.012, 0.004], 'BirchBark', 7, 0.05)
            torneado(p, [(0.02, -0.99), (0.055, -0.965), (0.05, -0.955)], 'BrassDark', (0, 0, 0.75), lados=14)
            torneado(p, [(0.018, -0.96), (0.018, -0.86)], 'EyeWhite', (0, 0, 0.75), lados=10)
            p.aneis([[(math.cos(math.tau * k / 8) * r, y, 0.75 + math.sin(math.tau * k / 8) * r) for k in range(8)] for y, r in ((-0.86, 0.012), (-0.82, 0.028), (-0.78, 0.018), (-0.74, 0.002))], 'TorchGlow', em='g', liso=True)


@fino('tc_manjedoura', 2.4, 1.05, 1.5, 'manjedoura de curral: grade de feno em cima e cocho embaixo', fora=True, frente=0.9, variantes=2)
def tcManjedoura(p, rng, i):
    for x in (-1.1, 1.1):
        for s in (-1, 1): barrote(p, (x, 0, s * 0.42), (x, 1.42, s * 0.4), 0.1, 0.1, 'WoodDark')
        barrote(p, (x, 0.28, -0.42), (x, 0.28, 0.42), 0.09, 0.08, 'WoodDark')
        barrote(p, (x, 1.36, -0.42), (x, 1.36, 0.42), 0.09, 0.08, 'WoodDark')
    for s in (-1, 1):
        barrote(p, (-1.16, 1.36, s * 0.42), (1.16, 1.36, s * 0.42), 0.09, 0.09, 'PlankDark')
        for q in range(9): barrote(p, (-0.96 + q * 0.24, 1.33, s * 0.4), (-0.96 + q * 0.24, 0.72, s * 0.08), 0.03, 0.03, 'WoodLight')
        p.aneis([[(x, y, z) for y, z in ((0.32, s * 0.24), (0.36, s * 0.24 - s * 0.03), (0.62, s * 0.43), (0.62, s * 0.47))] for x in (-1.05, 1.05)], 'PlankDark')
    chanfro(p, -1.05, 0.3, -0.27, 1.05, 0.35, 0.27, 'PlankDark')
    for x in (-1.05, 1.05): p.prisma([(-0.24, 0.32), (0.24, 0.32), (0.46, 0.63), (-0.46, 0.63)], 'x', x - 0.025, x + 0.025, 'WoodLight')
    barrote(p, (-1.05, 0.71, 0), (1.05, 0.71, 0), 0.1, 0.06, 'WoodDark')
    malhaLisa(p.k, p.m, [[(-1.02 + 2.04 * a / 10, 0.46 + 0.035 * math.sin(a * 1.9 + b), -0.32 + 0.64 * b / 3) for a in range(11)] for b in range(4)], 'Hay' if i == 0 else 'HayDark')
    secao = lambda x, k: [(x, y * k + 0.76 * (1 - k), z * k) for y, z in ((0.78, -0.09), (0.78, 0.09), (1.1, 0.24), (1.38, 0.33), (1.52, 0.16), (1.55, -0.12), (1.38, -0.33), (1.1, -0.24))]
    p.aneis([secao(-1.02, 0.86), secao(-0.7, 1.02), secao(-0.2, 0.95), secao(0.3, 1.03), secao(0.8, 0.97), secao(1.02, 0.85)], 'Hay', liso=True)
    palha(p, lambda: (rng.uniform(-1.0, 1.0), rng.uniform(1.36, 1.52), rng.uniform(-0.3, 0.3)), 50, rng, 0.24)


@fino('tc_bebedouro', 2.3, 0.8, 0.75, 'bebedouro de tora cavada com agua morna e bica', fora=True, frente=0.9, centra='')
def tcBebedouro(p, rng, i):
    for x in (-0.72, 0.72): p.prisma([(-0.34, 0), (0.34, 0), (0.26, 0.2), (0.12, 0.13), (-0.12, 0.13), (-0.26, 0.2)], 'x', x - 0.09, x + 0.09, 'WoodDark')
    fora_ = [(math.cos(math.radians(a)) * 0.36, 0.5 + math.sin(math.radians(a)) * 0.36) for a in range(180, 361, 20)]
    dentro_ = [(math.cos(math.radians(a)) * 0.28, 0.5 + math.sin(math.radians(a)) * 0.22) for a in range(360, 179, -20)]
    perfil = [(z, y) for z, y in fora_] + [(z, y) for z, y in dentro_]
    p.aneis([[(x, y, z) for z, y in perfil] for x in (-0.95, -0.4, 0.3, 0.95)], 'BarkLight', (False, False))
    for s in (-1, 1): p.prisma([(z, y) for z, y in fora_], 'x', s * 1.0 - 0.05, s * 1.0 + 0.05, 'LogEnd')
    malhaLisa(p.k, p.m, [[(-0.95 + 1.9 * a / 4, 0.44, -0.268 + 0.536 * b) for a in range(5)] for b in range(2)], 'LumeTeal')
    chanfro(p, 0.82, 0, -0.37 - 0.12, 0.94, 0.9, -0.37, 'WoodDark')
    p.cano([(0.88, 0.05, -0.34), (0.88, 0.8, -0.34), (0.88, 0.82, -0.22), (0.88, 0.8, -0.05), (0.88, 0.68, -0.03)], 0.028, cobre, 9, 0.05)
    p.cano([(0.88, 0.69, -0.03), (0.88, 0.44, -0.03)], [0.016, 0.02], 'AquaShallow', 7)


@fino('tc_defumado', 2.3, 0.85, 2.05, 'armacao de defumar com peixe, pernil e linguica pendurados', frente=0.6, variantes=2)
def tcDefumado(p, rng, i):
    for x in (-1.08, 1.08):
        for z in (-0.34, 0.34): chanfro(p, x - 0.04, 0, z - 0.04, x + 0.04, 2.0, z + 0.04, 'WoodDark')
        chanfro(p, x - 0.03, 0.25, -0.3, x + 0.03, 0.33, 0.3, 'WoodDark'), chanfro(p, x - 0.03, 1.9, -0.36, x + 0.03, 2.0, 0.36, 'WoodDark')
    for z in (-0.24, 0.0, 0.24): p.cano([(-1.12, 1.92, z), (1.12, 1.92, z)], 0.022, 'BarkLight', 8)
    chanfro(p, -1.05, 0.27, -0.03, 1.05, 0.33, 0.03, 'WoodDark')
    for q in range(8):
        x, z = -0.86 + q * 0.245, (-0.24, 0.0, 0.24)[(q * 2 + i) % 3]
        p.cano([(x, 1.93, z), (x, 1.72, z)], 0.006, 'Rope', 5)
        tipo = (q + i) % 3
        if tipo == 0:
            with p.frame(x, 1.44, z, q * 20, 0, 90): fm.peixeDe(p, 0, 0, 0, 0.56, 90, dorso='BrassDark', meio=cobre, barriga='DesertSandDark', deitado=False)
        elif tipo == 1:
            torneado(p, [(0.012, 1.72), (0.03, 1.68), (0.045, 1.58), (0.11, 1.42), (0.13, 1.28), (0.1, 1.16), (0.03, 1.12)], 'RotFlesh', (x, 0, z), lados=12, liso=True)
            p.cano([(x, 1.72, z), (x, 1.78, z)], 0.022, 'Bone', 7)
        else:
            for k in range(4): torneado(p, [(0.008, 1.73 - k * 0.17), (0.036, 1.7 - k * 0.17), (0.038, 1.6 - k * 0.17), (0.008, 1.565 - k * 0.17)], ('Brick', 'RotFlesh')[k % 2], (x + 0.02 * (-1) ** k, 0, z), lados=9, liso=True)


@fino('tc_alambique', 5.2, 3.3, 5.4, 'alambique gigante de cobre, coluna de discos e condensador; fornalha em +z', frente=1.0, centra='', solido=[(-2.6, 0, -1.45, 0.1, 3.9, 1.45), (0.3, 0, -0.75, 1.2, 4.6, 0.75), (1.3, 0, -0.9, 2.6, 2.7, 0.9)])
def tcAlambique(p, rng, i):
    cx = -1.2
    torneado(p, [(1.36, 0), (1.36, 0.16), (1.3, 0.18), (1.3, 1.02)], 'StoneBlockDark', (cx, 0, 0), lados=28)
    for f in range(6):
        for q in range(26):
            a0, a1 = math.tau * (q + 0.5 * (f % 2) + 0.03) / 26, math.tau * (q + 0.5 * (f % 2) + 0.97) / 26
            meio = math.degrees((a0 + a1) / 2) % 360
            if f < 4 and 70 < meio < 110: continue
            sai = 1.335 + rng.uniform(0, 0.012)
            p.aneis([[(cx + math.cos(a) * r, y, math.sin(a) * r) for a, r in ((a0, 1.28), (a1, 1.28), (a1, sai), (a0, sai))] for y in (0.19 + f * 0.14, 0.31 + f * 0.14)], ('Clay', 'RedRockDark', 'Brick')[rng.randrange(3)], em='k' if meio < 190 or meio > 350 else 'd')
    torneado(p, [(1.28, 1.02), (1.42, 1.03), (1.42, 1.13), (1.28, 1.15)], 'StoneBlock', (cx, 0, 0), lados=28)
    p.prisma([(cx - 0.36, 0.1), (cx + 0.36, 0.1), (cx + 0.36, 0.55), (cx + 0.2, 0.72), (cx - 0.2, 0.72), (cx - 0.36, 0.55)], 'z', 0.9, 1.31, 'Soot')
    p.aneis([[(cx + x, y, z) for x, y in ((-0.44, 0.1), (-0.44, 0.58), (-0.24, 0.8), (0.24, 0.8), (0.44, 0.58), (0.44, 0.1), (0.35, 0.1), (0.35, 0.54), (0.19, 0.7), (-0.19, 0.7), (-0.35, 0.54), (-0.35, 0.1))] for z in (1.22, 1.4)], 'DrillIron')
    with p.frame(cx + 0.42, 0, 1.39, -70):
        p.prisma([(-0.72, 0.12), (0, 0.12), (0, 0.5), (-0.18, 0.68), (-0.54, 0.68), (-0.72, 0.5)], 'z', 0, 0.04, 'DrillIron')
        p.cano([(-0.62, 0.36, 0.03), (-0.62, 0.36, 0.1), (-0.48, 0.36, 0.1)], 0.016, 'SteelGrayLight', 7)
    for q in range(3): lenho(p, (cx - 0.2 + q * 0.18, 0.17 + 0.05 * (q % 2), 1.0), (cx - 0.16 + q * 0.15, 0.17 + 0.05 * (q % 2), 1.36), 0.055, 'BarkDark', 0.05, 8, seed=q, nos=0, trechos=1)
    for q in range(5): p.aneis([[(cx - 0.24 + q * 0.12 + math.cos(math.tau * k / 7) * r, 0.2 + (0.3 + 0.08 * ((q * 2) % 3)) * t, 1.318 + math.sin(math.tau * k / 7) * r * 0.25) for k in range(7)] for t, r in ((0, 0.03), (0.35, 0.06), (0.7, 0.035), (1.0, 0.002))], ('Fire', 'HotSpark')[q % 2], em='g', liso=True)
    torneado(p, [(1.12, 1.12), (1.24, 1.3), (1.28, 1.6), (1.25, 1.95), (1.12, 2.3), (0.86, 2.62), (0.56, 2.82), (0.4, 2.94), (0.35, 3.06), (0.35, 3.24), (0.42, 3.36), (0.6, 3.52), (0.68, 3.76), (0.64, 4.0), (0.48, 4.22), (0.3, 4.36), (0.2, 4.46), (0.18, 4.62)], cobre, (cx, 0, 0), lados=36, liso=True)
    for y, r in ((1.36, 1.252), (2.0, 1.24), (3.06, 0.35), (3.24, 0.35), (3.76, 0.678)):
        torneado(p, [(r, y - 0.045), (r + 0.026, y - 0.035), (r + 0.026, y + 0.035), (r, y + 0.045)], cobreFundo, (cx, 0, 0), lados=36, tampas=(False, False))
        m = 30 if r > 1 else 14
        for q in range(m): p.bola((cx + math.cos(math.tau * q / m) * (r + 0.026), y, math.sin(math.tau * q / m) * (r + 0.026)), 0.02, 'Brass', 0, em='d')
    a = math.radians(62)
    with p.frame(cx, 1.68, 0, 28):
        torneado(p, [(0.25, 1.18), (0.27, 1.2), (0.27, 1.29), (0.22, 1.32), (0.05, 1.34)], cobreFundo, (0, 0, 0), 'z', 22, liso=False)
        manopla(p, (0, 0, 1.36), 0.15, 'z', 'HullRed')
        for q in range(8): p.bola((math.cos(math.tau * q / 8) * 0.235, math.sin(math.tau * q / 8) * 0.235, 1.315), 0.022, 'Brass', 0, em='d')
    with p.frame(cx, 1.68, 0, -28):
        torneado(p, [(0.14, 1.2), (0.16, 1.24), (0.16, 1.3), (0.13, 1.32)], 'Brass', (0, 0, 0), 'z', 20)
        torneado(p, [(0.13, 1.32), (0.129, 1.325)], 'EyeWhite', (0, 0, 0), 'z', 20, (False, True))
        barrote(p, (0, 0, 1.33), (0.08, 0.05, 1.33), 0.014, 0.006, 'Red', em='d')
    cano_ = curvado([(cx, 4.56, 0), (cx, 4.95, 0), (cx + 0.3, 5.2, 0), (cx + 0.9, 5.2, 0), (0.75, 5.1, 0), (0.75, 4.7, 0), (0.75, 4.5, 0)], 5)
    p.cano(cano_, 0.17, cobre, 16)
    for x, y in ((0.75, 4.56),): torneado(p, [(0.17, y - 0.04), (0.24, y - 0.03), (0.24, y + 0.03), (0.17, y + 0.04)], cobreFundo, (x, 0, 0), lados=20)
    for y in (0.0,): chanfro(p, 0.3, 0, -0.45, 1.2, 0.34, 0.45, 'StoneBlockDark', 0.03)
    torneado(p, [(0.3, 0.34), (0.42, 0.4), (0.42, 4.2), (0.36, 4.38), (0.17, 4.52)], cobre, (0.75, 0, 0), lados=28, liso=True)
    for q in range(7):
        y = 0.72 + q * 0.54
        torneado(p, [(0.42, y - 0.05), (0.49, y - 0.04), (0.49, y + 0.04), (0.42, y + 0.05)], cobreFundo, (0.75, 0, 0), lados=28, tampas=(False, False))
        if q < 6:
            torneado(p, [(0.12, 0.38), (0.14, 0.42), (0.14, 0.46), (0.105, 0.47)], 'Brass', (0.75, y + 0.27, 0), 'z', 18)
            torneado(p, [(0.105, 0.462), (0.104, 0.466)], 'VisorGlass', (0.75, y + 0.27, 0), 'z', 18, (False, True))
    dx = 1.95
    p.cano(curvado([(1.15, 3.9, 0), (1.5, 3.9, 0), (dx, 3.75, 0), (dx, 3.3, 0), (dx, 2.4, 0)], 5), 0.09, cobre, 14)
    n = 26
    for q in range(n):
        a0, a1 = math.tau * (q + 0.03) / n, math.tau * (q + 0.97) / n
        p.aneis([[(dx + math.cos(a) * r, y, math.sin(a) * r) for a, r in ((a0, r1 - 0.05), (a1, r1 - 0.05), (a1, r1), (a0, r1))] for y, r1 in ((0.14, 0.58), (0.9, 0.64), (1.7, 0.64), (2.55, 0.58))], ('PlankDark', 'WoodDark', 'DesertVarnish')[(q * 5) % 3])
    torneado(p, [(0.55, 0.14), (0.55, 0.22)], 'WoodDark', (dx, 0, 0), lados=n)
    for y, r in ((0.34, 0.6), (0.95, 0.64), (1.65, 0.64), (2.36, 0.597)): torneado(p, [(r - 0.004, y - 0.04), (r + 0.014, y - 0.038), (r + 0.014, y + 0.038), (r - 0.004, y + 0.04)], 'SteelGrayDark', (dx, 0, 0), lados=n, tampas=(False, False))
    torneado(p, [(0.555, 2.36), (0.55, 2.365)], 'LumeTeal', (dx, 0, 0), lados=n, tampas=(False, True))
    p.cano([(dx + math.cos(math.tau * q / 20) * 0.38, 2.38, math.sin(math.tau * q / 20) * 0.38) for q in range(20)], 0.045, cobre, 9, fechado=True)
    p.cano([(dx, 2.4, 0), (dx + 0.2, 2.38, 0.1), (dx + 0.33, 2.38, 0.19)], 0.05, cobre, 9, 0.05)
    for x, z in ((-0.36, -0.36), (0.36, -0.36), (-0.36, 0.36), (0.36, 0.36)): chanfro(p, dx + x - 0.12, 0, z - 0.12, dx + x + 0.12, 0.15, z + 0.12, 'StoneBlock', 0.02)
    p.cano([(dx, 0.62, 0.57), (dx, 0.62, 0.78), (dx, 0.56, 0.84), (dx, 0.46, 0.85)], 0.034, cobreFundo, 10, 0.04)
    torneado(p, [(0.075, 0.6), (0.075, 0.65)], cobreFundo, (dx, 0.62, 0), 'z', 14)
    p.cano([(dx, 0.65, 0.74), (dx, 0.73, 0.74)], 0.014, cobreFundo, 7), p.cano([(dx - 0.07, 0.73, 0.74), (dx + 0.07, 0.73, 0.74)], 0.014, 'Red', 7)
    balde(p, dx, 0.0, 0.86, 0.17, 0.32, cobre, agua='AquaShallow')
    chanfro(p, 0.36, 0.0, -1.0, 0.66, 1.5, -0.8, 'SteelGrayDark'), p.cano([(0.51, 1.4, -0.82), (0.51, 1.4, -0.45), (0.6, 1.4, -0.38)], 0.03, 'SteelGrayLight', 8, 0.05)
    for y in (0.95, 1.2): torneado(p, [(0.08, 0.0), (0.08, 0.02), (0.07, 0.024)], 'EyeWhite', (0.51, y, -0.8), 'z', 16)


@fino('tc_dorna', 2.1, 2.1, 1.95, 'dorna de fermentar mosto de batata, com espuma, pa e torneira', frente=0.6, variantes=2, centra='')
def tcDorna(p, rng, i):
    n = 28
    for q in range(n):
        a0, a1 = math.tau * (q + 0.02) / n, math.tau * (q + 0.98) / n
        p.aneis([[(math.cos(a) * r, y, math.sin(a) * r) for a, r in ((a0, r1 - 0.06), (a1, r1 - 0.06), (a1, r1), (a0, r1))] for y, r1 in ((0.2, 0.98), (0.8, 0.95), (1.62, 0.88))], ('PlankDark', 'WoodLight', 'PlankDark', 'WoodDark')[(q * 5) % 4])
    torneado(p, [(0.93, 0.2), (0.93, 0.28)], 'WoodDark', (0, 0, 0), lados=n)
    for y, r in ((0.42, 0.972), (0.96, 0.942), (1.42, 0.9)): torneado(p, [(r - 0.005, y - 0.04), (r + 0.016, y - 0.038), (r + 0.016, y + 0.038), (r - 0.005, y + 0.04)], 'SteelGrayDark', (0, 0, 0), lados=n, tampas=(False, False))
    for x in (-0.55, 0, 0.55): chanfro(p, x - 0.08, 0, -0.75 if x else -0.9, x + 0.08, 0.2, 0.75 if x else 0.9, 'WoodDark')
    malhaLisa(p.k, p.m, [[(math.cos(math.tau * k / 18) * r, 1.4 + 0.05 * math.sin(k * 1.9 + r * 6) * (r > 0.05), math.sin(math.tau * k / 18) * r) for k in range(19)] for r in (0.86, 0.6, 0.3, 0.0)], ('DesertSandDark', 'DuneLight')[i])
    for q in range(26):
        a, r = rng.uniform(0, math.tau), rng.uniform(0.05, 0.74)
        p.bola((math.cos(a) * r, 1.42, math.sin(a) * r), (rng.uniform(0.04, 0.1), 0.03, rng.uniform(0.04, 0.1)), 'EyeWhite', 1 if q < 6 else 0, em='d')
    p.cano([(0.12, 1.2, -0.2), (0.12, 1.66, 0.87), (0.12, 1.84, 1.29)], 0.022, 'LogLight', 8)
    p.cano([(0, 0.4, 0.95), (0, 0.4, 1.02), (0, 0.33, 1.04)], 0.03, 'Brass', 9, 0.03), p.cano([(0, 0.42, 1.0), (0, 0.5, 1.0)], 0.012, 'Brass', 6)


def garrafa(p, x, y, z, s=1.0, cor='GlacierIce', em='k', lados=8):
    torneado(p, [(0.035 * s, 0), (0.036 * s, 0.17 * s), (0.014 * s, 0.22 * s), (0.013 * s, 0.262 * s)], cor, (x, y, z), lados=lados, liso=True, em=em)
    torneado(p, [(0.016 * s, 0.26 * s), (0.016 * s, 0.295 * s)], 'HullRed', (x, y, z), lados=5, em=em, tampas=(False, True))
    if lados > 6: torneado(p, [(0.0395 * s, 0.05 * s), (0.0395 * s, 0.13 * s)], 'BirchBark', (x, y, z), lados=lados, tampas=(False, False), em=em)


def engradado(p, x, y, z, giro, rng, cheia=True, selo='B', simples=False):
    w, d, h = 0.29, 0.21, 0.27
    with p.frame(x, y, z, giro):
        if not cheia: p.bloco(-w + 0.008, 0.004, -d + 0.008, w - 0.008, 0.262, d - 0.008, 'WoodDark')
        else: p.bloco(-w, 0, -d, w, 0.02, d, 'WoodDark')
        for s in (-1, 1):
            for q in range(2):
                y0 = 0.02 + q * 0.13
                p.bloco(-w, y0, s * d - 0.01, w, y0 + 0.11, s * d + 0.01, ('PlankLight', 'WoodLight')[q])
                p.bloco(s * w - 0.01, y0, -d + 0.01, s * w + 0.01, y0 + 0.11, d - 0.01, ('WoodLight', 'PlankLight')[q])
        if simples: return
        torneado(p, [(0.058, 0.0), (0.056, 0.004)], 'HullRed', (0, 0.135, d + 0.0105), 'z', 14, (False, True))
        p.texto(selo, (0, 0.135, d + 0.0165), 0.066, 'Brass', em='d')
        if cheia:
            for a in range(4):
                for b in range(3): garrafa(p, -0.2 + a * 0.133, 0.022, -0.125 + b * 0.125, 1.0, ('GlacierIce', 'AquaShallow')[(a + b) % 2], lados=6)


@fino('tc_engradados', 1.35, 0.95, 1.25, 'pilha de engradados de aguardente da Familia com selo vinho', variantes=3, frente=0.4)
def tcEngradados(p, rng, i):
    chanfro(p, -0.66, 0.08, -0.45, 0.66, 0.11, 0.45, 'PlankDark')
    for z in (-0.38, 0, 0.38): chanfro(p, -0.66, 0, z - 0.05, 0.66, 0.08, z + 0.05, 'WoodDark')
    altos = ((3, 3, 2, 3), (2, 3, 3, 1), (4, 3, 3, 4))[i]
    for q, (x, z) in enumerate(((-0.32, -0.225), (0.32, -0.225), (-0.32, 0.225), (0.32, 0.225))):
        for k in range(altos[q]): engradado(p, x + rng.uniform(-0.012, 0.012), 0.11 + k * 0.291, z, rng.uniform(-1.2, 1.2), rng, k == altos[q] - 1)


def batata(p, c, r, cor, rng, em='k', d=0): p.bola(c, (r * rng.uniform(1.1, 1.4), r * rng.uniform(0.75, 0.95), r), cor, d, em=em, treme=0.12, seed=rng.randrange(999))


@fino('tc_batatas', 2.1, 1.6, 0.95, 'monte de batata com caixotes cheios', variantes=2, frente=0.4, fora=True)
def tcBatatas(p, rng, i):
    monte(p, 1.5, 1.3, 0.62, 'DesertVarnish', ('DesertSandDark',), rng, 16, 5, 0)
    for q in range(110):
        a, t = rng.uniform(0, math.tau), rng.random() ** 0.55
        y = 0.62 * (1 - t) ** 0.95 + 0.03
        batata(p, (math.cos(a) * 0.76 * t, y, math.sin(a) * 0.66 * t), rng.uniform(0.045, 0.07), ('DesertSandDark', 'DuneShadow', 'BrassDark')[q % 3], rng)
    for k, (x, z, g) in enumerate(((0.98, -0.42, 8), (0.98, 0.32, -6))):
        with p.frame(x, 0, z, g):
            for s in (-1, 1):
                ripado(p, -0.24, 0.24, 0.02, 0.32, s * 0.31 - 0.01, s * 0.31 + 0.01, 3, ('PlankLight', 'WoodLight'), 'y', 0.02)
                ripado(p, s * 0.24 - 0.01, s * 0.24 + 0.01, 0.02, 0.32, -0.3, 0.3, 3, ('WoodLight', 'PlankLight'), 'y', 0.02)
                for u in (-1, 1): chanfro(p, s * 0.21 - 0.02, 0, u * 0.28 - 0.02, s * 0.21 + 0.02, 0.35, u * 0.28 + 0.02, 'WoodDark')
            chanfro(p, -0.222, 0.012, -0.292, 0.222, 0.2, 0.292, 'DesertVarnish')
            for q in range(26): batata(p, (rng.uniform(-0.18, 0.18), 0.23 + rng.uniform(0, 0.07), rng.uniform(-0.25, 0.25)), 0.055, ('DesertSandDark', 'DuneShadow', 'BrassDark')[q % 3], rng)


@fino('tc_engarrafa', 2.6, 0.9, 1.75, 'mesa de engarrafar com deposito de cobre, quatro bicas e arrolhador', frente=0.8)
def tcEngarrafa(p, rng, i):
    for x in (-1.15, 1.15):
        for z in (-0.34, 0.34): chanfro(p, x - 0.045, 0, z - 0.045, x + 0.045, 0.8, z + 0.045, 'WoodDark')
        chanfro(p, x - 0.03, 0.2, -0.3, x + 0.03, 0.28, 0.3, 'WoodDark')
    chanfro(p, -1.15, 0.2, -0.03, 1.15, 0.27, 0.03, 'WoodDark')
    ripado(p, -1.28, 1.28, 0.8, 0.86, -0.43, 0.43, 5, ('PlankDark', 'WoodLight'), 'z')
    for x in (-0.95, 0.05): chanfro(p, x - 0.03, 0.86, -0.36, x + 0.03, 1.4, -0.3, 'SteelGrayDark'), chanfro(p, x - 0.03, 1.32, -0.36, x + 0.03, 1.38, -0.04, 'SteelGrayDark')
    torneado(p, [(0.02, -0.62), (0.17, -0.6), (0.2, -0.54), (0.2, 0.54), (0.17, 0.6), (0.02, 0.62)], cobre, (-0.45, 1.52, -0.18), 'x', 22, liso=True)
    for x in (-0.85, -0.45, -0.05): torneado(p, [(0.202, x + 0.45 - 0.02), (0.212, x + 0.45), (0.202, x + 0.45 + 0.02)], cobreFundo, (-0.45, 1.52, -0.18), 'x', 22, (False, False))
    for q in range(4):
        x = -0.87 + q * 0.28
        p.cano([(x, 1.38, -0.1), (x, 1.32, 0.0), (x, 1.22, 0.02)], 0.016, 'Brass', 8, 0.04), p.cano([(x - 0.03, 1.36, -0.02), (x + 0.03, 1.36, -0.02)], 0.009, 'HullRed', 6)
        garrafa(p, x, 0.86, 0.02, 1.1)
    for q in range(9): garrafa(p, -1.1 + (q % 5) * 0.13, 0.86, 0.24 + 0.12 * (q // 5), 1.0, ('GlacierIce', 'AquaShallow')[q % 2])
    chanfro(p, 0.42, 0.86, -0.15, 0.62, 0.9, 0.15, 'SteelGrayDark')
    p.cano([(0.52, 0.89, -0.1), (0.52, 1.5, -0.1)], 0.025, 'SteelGrayDark', 9), p.cano([(0.52, 1.44, -0.12), (0.52, 1.56, 0.32)], 0.016, 'SteelGrayLight', 8), p.cano([(0.52, 1.47, 0.03), (0.52, 1.2, 0.03)], 0.018, 'Brass', 8)
    garrafa(p, 0.52, 0.9, 0.03, 1.0)
    engradado(p, 0.95, 0.86, 0.05, 0, rng, True)
    fm.cesta(p, 0.35, 0.86, 0.3, 0.1, 0.12)


@fino('tc_carga', 2.1, 5.2, 1.5, 'carga do caminhao: engradados da Familia meio cobertos de lona', fora=True)
def tcCarga(p, rng, i):
    for a in range(3):
        for b in range(8):
            alto = 4 if b < 5 else 3 if b < 7 else 2
            for k in range(alto):
                vista = k == alto - 1 and b >= 6
                if vista or a != 1 and k < 2 or b in (0, 5, 6, 7) or k == alto - 1: engradado(p, -0.66 + a * 0.66, k * 0.293, -2.22 + b * 0.62, 0, rng, vista, simples=not (vista or b == 7))
            if b < 5: p.bloco(-0.66 + a * 0.66 - 0.28, 0, -2.22 + b * 0.62 + 0.23, -0.66 + a * 0.66 + 0.28, alto * 0.25, -2.22 + b * 0.62 + 0.39, 'WoodDark')
    linhas = []
    for b in range(11):
        z = -2.6 + 0.31 * b
        cai = 0.0 if b else 0.95
        linhas.append([(x + 0.02 * math.sin(b * 1.3 + q), (y if b else 0.26) + 0.025 * math.sin(b * 2.1 + q * 1.4), z) for q, (x, y) in enumerate(((-1.03, 0.25), (-1.02, 0.8), (-1.0, 1.2), (-0.5, 1.235), (0, 1.25), (0.5, 1.235), (1.0, 1.2), (1.02, 0.8), (1.03, 0.25)))])
    fm.manta(p, linhas, 'KhakiDark')
    for z in (-2.05, -1.2, -0.35): p.cano([(-1.05, 0.05, z), (-1.05, 0.8, z), (-1.02, 1.24, z), (0, 1.29, z), (1.02, 1.24, z), (1.05, 0.8, z), (1.05, 0.05, z)], 0.014, 'Rope', 6, 0.06)
    neveEm(p.k, p.m, [(-0.96, 1.23, 0.4), (0.96, 1.23, 0.4), (0.96, 1.23, -2.5), (-0.96, 1.23, -2.5)], 0.13, aba=False, passo=0.4)


@fino('tc_lenha', 2.5, 0.95, 1.65, 'lenha empilhada entre estacas; variante 0 com neve em cima, 1 seca', fora=True, variantes=2)
def tcLenha(p, rng, i):
    for x in (-1.18, 1.18):
        for z in (-0.3, 0.3): chanfro(p, x - 0.045, 0, z - 0.045, x + 0.045, 1.42, z + 0.045, 'WoodDark')
        chanfro(p, x - 0.035, 1.2, -0.3, x + 0.035, 1.27, 0.3, 'WoodDark')
    for z in (-0.26, 0.26): chanfro(p, -1.22, 0.02, z - 0.045, 1.22, 0.1, z + 0.045, 'WoodDark')
    r = 0.096
    for f in range(8):
        n = 11 if f % 2 == 0 else 10
        for k in range(n):
            x, y = (k - (n - 1) / 2) * 0.198, 0.1 + r + f * 0.163
            comp, rr, casca = 0.4 + rng.uniform(-0.03, 0.05), r * rng.uniform(0.93, 1.05), ('BarkLight', 'BarkDark', 'BirchBark', 'BarkLight')[rng.randrange(4)]
            pol = [(x + math.cos(math.tau * q / 7 + k) * rr, y + math.sin(math.tau * q / 7 + k) * rr) for q in range(7)]
            if rng.random() < 0.45: pol = [(x + u * rr, y + v * rr) for u, v in (((-1, -0.7), (1, -0.7), (0.75, 0.3), (0, 0.98), (-0.75, 0.3)))]
            p.prisma(pol, 'z', -comp, comp, casca)
            for s in (-1, 1): p.face([(x + (u - x) * 0.86, y + (v - y) * 0.86, s * (comp + 0.004)) for u, v in (pol if s > 0 else pol[::-1])], 'LogEnd', 'd')
    if i == 0: neveEm(p.k, p.m, [(-1.1, 1.42, 0.42), (1.1, 1.42, 0.42), (1.1, 1.42, -0.42), (-1.1, 1.42, -0.42)], 0.2, aba=False, passo=0.35)


@fino('tc_entrada', 1.7, 0.5, 1.95, 'banco de vestibulo com botas embaixo e casacos pendurados', frente=0.6, variantes=2)
def tcEntrada(p, rng, i):
    ripado(p, -0.82, 0.82, 0.4, 1.87, -0.23, -0.2, 9, ('PlankLight', 'WoodLight'), 'x', 0.008)
    chanfro(p, -0.85, 1.86, -0.24, 0.85, 1.93, -0.1, 'WoodDark'), chanfro(p, -0.82, 1.52, -0.2, 0.82, 1.62, -0.175, 'WoodDark')
    chanfro(p, -0.84, 0.44, -0.24, 0.84, 0.49, 0.2, 'PlankDark', 0.012)
    for x in (-0.78, 0.78): chanfro(p, x - 0.03, 0, -0.22, x + 0.03, 0.44, 0.17, 'WoodDark')
    chanfro(p, -0.76, 0.36, -0.02, 0.76, 0.42, 0.02, 'WoodDark')
    for q in range(4):
        x = -0.57 + q * 0.38
        p.cano([(x, 1.57, -0.18), (x, 1.56, -0.08), (x, 1.61, -0.06)], 0.01, 'BrassDark', 6)
        if q == 3 - i: continue
        cor, pelo = (('HullRed', 'Bone'), ('PineDark', 'BirchBark'), ('BossReserved07', 'Bone'), ('LogLight', 'Bone'))[(q + i) % 4]
        sec = lambda y, w, d, z=-0.11: [(x + math.cos(math.tau * k / 14) * w * (1 + 0.06 * math.sin(k * 3 + y * 5)), y, z + math.sin(math.tau * k / 14) * d) for k in range(14)]
        p.aneis([sec(0.72, 0.17, 0.075), sec(0.95, 0.16, 0.08), sec(1.25, 0.15, 0.08), sec(1.42, 0.15, 0.075), sec(1.53, 0.07, 0.05), sec(1.57, 0.03, 0.03)], cor, liso=True)
        for y, w, d in ((0.72, 0.18, 0.085), (1.5, 0.095, 0.075)): p.aneis([sec(y - 0.03, w * 0.93, d * 0.93), sec(y - 0.015, w * 1.03, d * 1.03), sec(y + 0.02, w * 1.03, d * 1.03), sec(y + 0.04, w * 0.9, d * 0.9)], pelo, liso=True)
        for s in (-1, 1): p.cano([(x + s * 0.12, 1.42, -0.11), (x + s * 0.17, 1.2, -0.09), (x + s * 0.165, 0.94, -0.07)], [0.05, 0.048, 0.042], cor, 9, 0.05)
    for q in range(4):
        x, cor = -0.58 + q * 0.38, ('BarkDark', 'SteelGrayDark', 'WoodDark', 'Rubber')[(q + i) % 4]
        for s in (-1, 1):
            u = x + s * 0.06
            p.aneis([[(u + math.cos(math.tau * k / 10) * w, y, 0.0 + z + math.sin(math.tau * k / 10) * d) for k in range(10)] for y, w, d, z in ((0.03, 0.046, 0.115, 0.05), (0.075, 0.048, 0.115, 0.05), (0.11, 0.046, 0.075, 0.01), (0.2, 0.044, 0.05, -0.02), (0.3, 0.05, 0.055, -0.02))], cor, (True, False), liso=True)
            p.aneis([[(u + math.cos(math.tau * k / 10) * w, y, -0.02 + math.sin(math.tau * k / 10) * d) for k in range(10)] for y, w, d in ((0.29, 0.047, 0.052), (0.3, 0.057, 0.062), (0.325, 0.057, 0.062), (0.33, 0.04, 0.045), (0.2, 0.03, 0.036))], 'Bone', liso=True)
            chanfro(p, u - 0.05, 0, -0.065, u + 0.05, 0.034, 0.165, 'CharLens', 0.012)


@fino('tc_arreios_caes', 1.9, 0.2, 1.5, 'arreios de cao, guias, lampiao e esquis pendurados na parede', onde='parede', solido=None)
def tcArreiosCaes(p, rng, i):
    for y in (0.95, 1.05): chanfro(p, -0.92, y, 0, 0.5, y + 0.09, 0.025, ('PlankDark', 'WoodLight')[y > 1])
    for q in range(4):
        x, cor = -0.76 + q * 0.36, ('HullRed', 'BossReserved05', 'JumpOrange', 'PineMid')[q]
        p.cano([(x, 1.0, 0.02), (x, 1.0, 0.09), (x, 1.05, 0.1)], 0.01, 'SteelGrayDark', 6)
        p.cano([(x, 1.0, 0.085), (x - 0.11, 0.8, 0.07), (x - 0.12, 0.62, 0.05), (x, 0.52, 0.05), (x + 0.12, 0.62, 0.05), (x + 0.11, 0.8, 0.07)], 0.014, cor, 6, 0.06, fechado=True)
        p.cano([(x - 0.11, 0.72, 0.055), (x, 0.66, 0.06), (x + 0.11, 0.72, 0.055)], 0.012, cor, 6, 0.04)
        p.cano([(x, 0.53, 0.05), (x - 0.04, 0.34, 0.04), (x + 0.03, 0.2, 0.04)], 0.009, cor, 6, 0.05)
        torneado(p, [(0.02, 0.0), (0.028, 0.008), (0.02, 0.016)], 'Brass', (x, 0.655, 0.062), 'z', 10, em='d')
    for s, x in ((-1, 0.68), (1, 0.84)):
        viga_curva(p, curvado([(x, 0.02, 0.05), (x, 1.2, 0.035), (x, 1.38, 0.06), (x, 1.48, 0.13)], 4), 0.085, 0.018, 'BirchBark', (1, 0, 0), liso=True)
        chanfro(p, x - 0.048, 0.55, 0.045, x + 0.048, 0.8, 0.075, 'BarkDark')
    chanfro(p, 0.58, 0.92, 0, 0.94, 0.98, 0.03, 'WoodDark')


@fino('tc_boneco', 1.3, 1.05, 1.95, 'boneco de neve com cachecol, chapeu velho e cenoura', fora=True, solido=[(-0.4, 0, -0.4, 0.4, 1.7, 0.4)], variantes=2)
def tcBoneco(p, rng, i):
    bola = lambda y, r, a=0.9: p.aneis([[(math.cos(math.tau * k / 18) * w * (1 + 0.015 * math.sin(k * 2.3 + y * 7)), y + h, math.sin(math.tau * k / 18) * w) for k in range(18)] for h, w in [(math.sin(math.radians(t)) * r * a, max(0.004, math.cos(math.radians(t)) * r)) for t in (-62, -40, -18, 4, 26, 48, 68, 90)]], 'Snow', liso=True)
    bola(0.4, 0.5), bola(0.98, 0.35), bola(1.43, 0.235)
    p.cano([(0, 1.44, 0.22), (0.01, 1.43, 0.46)], [0.032, 0.004], 'JumpOrange', 9)
    for x in (-0.085, 0.085): p.bola((x, 1.51, 0.2), 0.024, 'CharLens', 1)
    for q in range(5): p.bola((-0.1 + q * 0.05, 1.34 - 0.022 * (1 - (q - 2) ** 2 / 4), 0.215 - 0.006 * (q - 2) ** 2), 0.013, 'CharLens', 0)
    for y, z in ((1.12, 0.33), (0.98, 0.352), (0.84, 0.335)): p.bola((0, y, z), 0.024, 'CharLens', 1)
    cor = ('HullRed', 'BossReserved05')[i]
    p.aneis([[(math.cos(a) * (0.21 + r), 1.24 + y + 0.015 * math.sin(a * 3), math.sin(a) * (0.21 + r)) for r, y in ((-0.05, -0.05), (0.035, -0.055), (0.05, 0.0), (0.03, 0.05), (-0.05, 0.05))] for a in [math.tau * k / 20 for k in range(21)]], cor, (False, False), liso=True)
    fm.manta(p, [[(-0.17 + 0.13 * a / 3 + 0.02 * b / 5, 1.24 - 0.085 * b, 0.265 + 0.035 * math.sin(math.pi * b / 5) + 0.01 * math.sin(a * 2)) for a in range(4)] for b in range(6)], cor)
    torneado(p, [(0.27, 1.59), (0.28, 1.6), (0.27, 1.62), (0.165, 1.625), (0.155, 1.84), (0.14, 1.86), (0.01, 1.865)], 'CharLens', (0, 0, -0.01), lados=20)
    torneado(p, [(0.166, 1.63), (0.163, 1.69)], cor, (0, 0, -0.01), lados=20, tampas=(False, False))
    for s in (-1, 1):
        p.cano([(s * 0.3, 1.02, 0), (s * 0.5, 1.16, 0.03), (s * 0.64, 1.3, 0.05)], [0.018, 0.014, 0.008], 'BarkDark', 6, 0.03)
        for d in ((0.06, 0.1), (0.1, 0.02), (0.0, 0.12)): p.cano([(s * 0.6, 1.26, 0.045), (s * (0.6 + d[0]), 1.26 + d[1], 0.06)], [0.008, 0.003], 'BarkDark', 5)


@fino('tc_rolo_neve', 1.5, 1.3, 1.6, 'rolo de feno com touca de neve', fora=True, variantes=2)
def tcRoloNeve(p, rng, i):
    r = 0.72
    p.aneis([[(math.cos(math.tau * k / 26) * rr, r + math.sin(math.tau * k / 26) * rr, z) for k in range(26)] for z, rr in ((-0.59, r * 0.5), (-0.6, r * 0.97), (-0.55, r), (0, r * 1.01), (0.55, r), (0.6, r * 0.97), (0.59, r * 0.5))], 'Hay', liso=True)
    for s in (-1, 1): p.cano([(math.cos(t * 0.5) * r * (0.94 - 0.021 * t), r + math.sin(t * 0.5) * r * (0.94 - 0.021 * t), s * (0.6 - 0.0004 * t)) for t in range(43)], 0.022, 'HayDark', 4, em='d')
    for z in (-0.35, 0.0, 0.35): p.cano([(math.cos(math.tau * k / 24) * (r * 1.012), r + math.sin(math.tau * k / 24) * (r * 1.012), z) for k in range(24)], 0.008, 'Rope', 4, fechado=True, em='d')
    grade = []
    for a in range(13):
        t = math.radians(38 + 104 * a / 12)
        k = boleado(min(a, 12 - a) / 12 * 1.2, 0.3)
        grade.append([(math.cos(t) * (r + 0.13 * k * w), r + math.sin(t) * (r + 0.13 * k * w), z) for z, w in ((-0.585, -0.1), (-0.57, 0.6), (-0.45, 1), (0, 1.1), (0.45, 1), (0.57, 0.6), (0.585, -0.1))])
    malhaLisa(p.k, p.m, grade, 'Snow')
    palha(p, lambda: (rng.uniform(-0.6, 0.6), 0.02, rng.uniform(-0.6, 0.6)), 24, rng, 0.25)


@fino('tc_fardo', 1.14, 0.56, 0.5, 'fardo de feno retangular, leve, para empilhar', variantes=3)
def tcFardo(p, rng, i):
    w, h, d = 0.55, 0.48, 0.26
    def sec(x, e): return [(x, y, z) for y, z in ((e, -d), (0, -d + e), (0, d - e), (e, d), (h - e, d), (h, d - e), (h, -d + e), (h - e, -d))]
    linhas = [[(x + rng.uniform(-0.012, 0.012), y + rng.uniform(-0.01, 0.01) * (y > 0.02), z + rng.uniform(-0.012, 0.012)) for x, y, z in sec(x0, e)] for x0, e in ((-w, 0.05), (-w + 0.03, 0.035), (-0.2, 0.03), (0.2, 0.035), (w - 0.03, 0.03), (w, 0.05))]
    p.aneis(linhas, 'Hay')
    for x in (-0.26, 0.26): p.aneis([[(x + u, y * 1.0 + (0.012 if y > 0.1 else -0.002) * s, z * (1 + 0.03 * s)) for _, y, z in sec(x, 0.03)] for u, s in ((-0.012, 0), (0, 1), (0.012, 0))], 'Rope', (False, False))
    palha(p, lambda: (rng.choice((-1, 1)) * rng.uniform(0.5, 0.56), rng.uniform(0.05, 0.44), rng.uniform(-0.22, 0.22)), 9, rng, 0.13)
    palha(p, lambda: (rng.uniform(-0.5, 0.5), 0.48, rng.uniform(-0.22, 0.22)), 7, rng, 0.13)


@fino('tc_arandela', 0.36, 0.52, 0.5, 'luminaria de parede esmaltada de fazenda, acesa', onde='parede', solido=None, luz=(0, 0.1, 0.34))
def tcArandela(p, rng, i):
    torneado(p, [(0.07, 0.0), (0.07, 0.015), (0.03, 0.03)], 'MetalDark', (0, 0.3, 0), 'z', 12)
    p.cano(curvado([(0, 0.3, 0.02), (0, 0.42, 0.12), (0, 0.46, 0.24), (0, 0.4, 0.33), (0, 0.3, 0.34)], 2), 0.014, 'MetalDark', 7)
    torneado(p, [(0.02, 0.33), (0.045, 0.32), (0.06, 0.26), (0.165, 0.15), (0.175, 0.13), (0.155, 0.135), (0.05, 0.235), (0.02, 0.24)], 'PineDark', (0, 0, 0.34), lados=18, liso=True)
    p.aneis([[(math.cos(math.tau * q / 10) * rr, y, 0.34 + math.sin(math.tau * q / 10) * rr) for q in range(10)] for y, rr in ((0.25, 0.03), (0.2, 0.055), (0.14, 0.06), (0.1, 0.03))], 'TorchGlow', em='g', liso=True)


fm.enraiza('tc_pinheiro')
grupos['estufa'] = ['tc_canteiro', 'tc_mudas', 'tc_bomba', 'tc_trocador', 'tc_boneco', 'tc_lenha']
grupos['alce'] = ['tc_treno', 'tc_treno_obra', 'tc_casinha', 'tc_chifres', 'tc_lustre_chifres', 'tc_manjedoura', 'tc_bebedouro', 'tc_defumado', 'tc_entrada', 'tc_arreios_caes', 'tc_rolo_neve', 'tc_pinheiro']
grupos['miudos'] = ['tc_fardo', 'tc_arandela']
grupos['boreal'] = ['tc_alambique', 'tc_dorna', 'tc_engradados', 'tc_batatas', 'tc_engarrafa', 'tc_carga']

if __name__ == '__main__': trabalha(__file__, grupos)
