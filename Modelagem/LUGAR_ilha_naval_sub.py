from LUGAR_ilha_naval_kit import *

raioSub, meioSub, convesSub = 3.7, -1.9, 0.2
retoS, retoN, bicoS, bicoN = -63.4, -32.0, -70.2, -26.6
recorte = (-37.7, -35.3)


def escala(z):
    if z < retoS: return math.sqrt(max(0.0, 1 - ((retoS - z) / (retoS - bicoS)) ** 2)) ** 0.9
    if z > retoN: return max(0.12, 1 - ((z - retoN) / (bicoN - retoN)) ** 1.7 * 0.9)
    return 1.0


def secao(z, n=24):
    s = escala(z)
    pts = []
    for i in range(n):
        a = math.tau * (i + 0.5) / n
        x, y = math.sin(a) * raioSub * s, meioSub + math.cos(a) * raioSub * s
        pts.append(Vector((x, min(y, convesSub - 0.004), z)))
    return pts


def cor_casco(y): return 'HullRed' if y < -3.55 else 'LeadGray'


def pele(b):
    zs = [bicoS + 0.003, bicoS + 0.04, bicoS + 0.16, bicoS + 0.42, bicoS + 0.85, bicoS + 1.5, bicoS + 2.4, bicoS + 3.6, bicoS + 5.0, retoS] + [retoS + (recorte[0] - retoS) * i / 8 for i in range(1, 9)] + [recorte[1], retoN, retoN + 1.4, retoN + 2.8, retoN + 4.0, retoN + 5.0, bicoN]
    aneis = [secao(z) for z in zs]
    n = len(aneis[0])
    for p, q, z0, z1 in zip(aneis, aneis[1:], zs, zs[1:]):
        aberto = z0 >= recorte[0] - 0.01 and z1 <= recorte[1] + 0.01
        for i in range(n):
            j = (i + 1) % n
            f = [p[i], p[j], q[j], q[i]]
            m = sum(f, Vector()) / 4
            if aberto and m.x < -2.4 and m.y > -3.5: continue
            topo = m.y > convesSub - 0.02
            if topo and retoS <= z0 and z1 <= retoN + 0.01: continue
            ys = sorted(v.y for v in f)
            if ys[0] < -3.55 < ys[-1] and not topo:
                corta = lambda a, c: a.lerp(c, (-3.55 - a.y) / (c.y - a.y)) if abs(c.y - a.y) > 1e-5 else a
                alto, baixo = (((p[i], q[i]), (p[j], q[j])) if p[i].y > p[j].y else ((p[j], q[j]), (p[i], q[i])))
                c0, c1 = corta(alto[0], baixo[0]), corta(alto[1], baixo[1])
                if min(alto[0].y, alto[1].y) > -3.5 and max(baixo[0].y, baixo[1].y) < -3.6:
                    vira(b.k, (alto[0], alto[1], c1, c0), 'LeadGray', (m.x, m.y - meioSub, 0))
                    fora_ = Vector((m.x, m.y - meioSub, 0)).normalized() * 0.014
                    sobe = [(c + (a - c).normalized() * 0.14) for a, c in zip(alto, (c0, c1))]
                    vira(b.d, (c0 + fora_, c1 + fora_, sobe[1] + fora_, sobe[0] + fora_), 'EyeWhite', fora_)
                    vira(b.k, (c0, c1, baixo[1], baixo[0]), 'HullRed', (m.x, m.y - meioSub, 0))
                    continue
            vira(b.k, f, 'SteelGrayDark' if topo else cor_casco(m.y), (m.x, m.y - meioSub + 0.01, (-3 if z1 <= retoS else 1.5 if z0 >= retoN else 0)))
    vira(b.k, aneis[0], 'SteelGrayDark', (0, 0, -1))
    vira(b.k, aneis[-1], 'SteelGrayDark', (0, 0, 1))
    for p, q, z0, z1 in zip(aneis, aneis[1:], zs, zs[1:]):
        if z1 <= retoS + 0.01 or z0 >= retoN - 0.01:
            b.casco(p + q)
            continue
        aberto = z0 >= recorte[0] - 0.01 and z1 <= recorte[1] + 0.01
        for s in (-1, 1):
            if aberto and s < 0: continue
            lado = [v for v in p + q if v.x * s > 2.0]
            b.casco(lado + [Vector((s * 2.9, y, z)) for y in (-3.7, 0.19) for z in (z0, z1)])
        b.casco([v for v in p + q if v.y < -3.9] + [Vector((x, -3.7, z)) for x in (-2.9, 2.9) for z in (z0, z1)])
    for z, f in ((recorte[0], 1), (recorte[1], -1)):
        curva = sorted([v for v in secao(z) if v.x < -2.85 and v.y > -3.8], key=lambda v: v.y)
        vira(b.k, [Vector((-2.89, curva[0].y, z))] + curva + [Vector((-2.89, curva[-1].y, z))], 'Rust', (0, 0, f))
    for z in (recorte[0] - 0.06, recorte[1] + 0.06):
        pts = [v * 1.0 for v in sorted([v for v in secao(z) if v.x < -2.6 and v.y > -3.6], key=lambda v: v.y)]
        for a, c in zip(pts, pts[1:]): b.d.tube(a + Vector((-0.03, 0, 0)), c + Vector((-0.03, 0, 0)), 0.07, None, 5, 'Hazard')


def detalhes(b):
    for z in [retoS + 0.02 + i * 3.92 for i in range(9)]:
        pts = [v + Vector((v.x, v.y - meioSub, 0)).normalized() * 0.012 for v in secao(z)]
        for a, c in zip(pts, pts[1:] + pts[:1]):
            m = (a + c) / 2
            if m.y > convesSub - 0.05 or recorte[0] < z < recorte[1] and m.x < 0: continue
            vira(b.d, (a + Vector((0, 0, -0.05)), c + Vector((0, 0, -0.05)), c + Vector((0, 0, 0.05)), a + Vector((0, 0, 0.05))), 'SteelGrayDark' if m.y > -3.5 else 'Rust', (m.x, m.y - meioSub, 0))
    rng = random.Random(6)
    for i in range(40):
        s, z, w, cai = rng.choice((-1, 1)), rng.uniform(retoS, retoN), rng.uniform(0.04, 0.11), rng.uniform(0.35, 1.5)
        if s < 0 and recorte[0] - 0.4 < z < recorte[1] + 0.4: continue
        y0 = rng.choice((0.0, -0.6, -1.2))
        na = lambda y, u: Vector((s * (math.sqrt(raioSub ** 2 - (y - meioSub) ** 2) * math.cos(math.pi / 20) + 0.045), y, u))
        passos = 4
        for k in range(passos):
            a, e = y0 - cai * k / passos, y0 - cai * (k + 1) / passos
            la, le = w * (1 - k / passos), w * (1 - (k + 1) / passos)
            vira(b.d, (na(a, z - la), na(a, z + la), na(e, z + le), na(e, z - le)), 'RoofTileDark' if i % 4 == 0 else 'SteelGrayDark', (s, 0.2, 0))
    for s in (-1, 1):
        for i in range(7):
            z = -61.5 + i * 1.5
            q = [Vector((s * (math.sqrt(raioSub ** 2 - (y - meioSub) ** 2) + 0.012), y, z + d)) for y, d in ((-0.35, -0.5), (-0.35, 0.5), (-0.62, 0.5), (-0.62, -0.5))]
            vira(b.d, q, 'DeepBlack', (s, 0.4, 0))
        x = s * (raioSub + 0.06)
        zt = retoS + 0.02 + 3.92 * (math.floor(((-46.6 if s > 0 else recorte[0] - 3.7) - retoS) / 3.92) + 0.5)
        b.k.box((x - s * 0.32, -1.15, zt), (0.7, 1.3, 3.3), 'SteelGrayDark', bevel=0.05)
        escrita(b, 'S-33', x + s * 0.034, -1.15, zt, 90 * s, 0.9, 'EyeWhite', placa=(3.2, 1.2))
        b.k.box((s * 3.6, -2.0, -66.6), (2.6, 0.16, 1.1), 'SteelGrayDark', bevel=0.05)
        b.casco([(s * u, y, z) for u in (2.3, 4.9) for y in (-2.08, -1.92) for z in (-67.1, -66.1)])
        for k in range(2):
            for j in range(2): b.k.tube((s * (0.85 + k * 0.95), -1.75 - j * 1.1, -69.62 + k * 0.62 + j * 0.05), (s * (0.85 + k * 0.95), -1.75 - j * 1.1, -69.1), 0.29, None, 12, 'Rust' if j else 'DeepBlack')
    z = bicoN
    b.k.tube((0, meioSub, z - 0.3), (0, meioSub, z + 0.45), 0.42, 0.12, 12, 'Brass')
    for i in range(5):
        with b.frame(0, meioSub, z + 0.1, 0, 0, i * 72):
            k = b.k
            pts = [(-0.12, 0.3, 0.1), (0.14, 0.3, -0.1), (0.42, 1.05, -0.12), (0.26, 1.5, -0.02), (-0.12, 1.45, 0.12), (-0.24, 0.9, 0.14)]
            vira(k, pts, 'Brass', (0.3, 0, 1))
            vira(k, [(x, y, w - 0.04) for x, y, w in pts], 'Brass', (-0.3, 0, -1))
            for p, q in zip(pts, pts[1:] + pts[:1]): vira(k, [p, q, (q[0], q[1], q[2] - 0.04), (p[0], p[1], p[2] - 0.04)], 'BrassDark', ((p[0] + q[0]) / 2, (p[1] + q[1]) / 2 - 0.9, 0))
    for y0, y1 in ((meioSub + 0.7, 1.0), (meioSub - 0.7, -5.4)):
        a, e = min(y0, y1), max(y0, y1)
        b.k.tijolo(-0.1, a, -29.4, 0.1, e, -27.6, 'SteelGrayDark' if y0 > meioSub else 'HullRed')
        b.solido(-0.1, a, -29.4, 0.1, e, -27.6)
    for s in (-1, 1):
        b.k.tijolo(min(s * 0.8, s * 3.3), meioSub - 0.09, -29.6, max(s * 0.8, s * 3.3), meioSub + 0.09, -28.0, 'SteelGrayDark')
        b.solido(min(s * 0.8, s * 3.3), meioSub - 0.09, -29.6, max(s * 0.8, s * 3.3), meioSub + 0.09, -28.0)
    for z in (-60, -54, -48, -42, -34.5):
        b.k.tijolo(-1.3, -7.2, z - 0.55, 1.3, -5.55, z + 0.55, 'WoodDark')
        b.solido(-1.3, -7.2, z - 0.55, 1.3, -5.55, z + 0.55)
        for s in (-1, 1):
            b.k.tijolo(min(s * 2.0, s * 3.0), -7.2, z - 0.4, max(s * 2.0, s * 3.0), -4.55, z + 0.4, 'Concrete')
            b.solido(min(s * 2.0, s * 3.0), -7.2, z - 0.4, max(s * 2.0, s * 3.0), -4.55, z + 0.4)


def vela(b):
    for x in (-0.55, 0.05, 0.55):
        h = (2.2, 3.1, 1.6)[int(x * 2 + 1.2)]
        b.k.tube((x, 3.3, -53.4 - x), (x, 3.3 + h, -53.4 - x), 0.13, 0.09, 8, 'LeadGray')
        b.k.box((x, 3.3 + h, -53.4 - x), (0.26, 0.3, 0.32), 'SteelGrayDark', bevel=0.04)
    b.k.tube((0.7, 3.3, -51.6), (0.7, 5.4, -51.4), 0.03, 0.015, 5, 'MetalLight')
    for s in (-1, 1):
        b.k.tijolo(min(s * 1.4, s * 3.0), 2.58, -55.3, max(s * 1.4, s * 3.0), 2.72, -54.1, 'SteelGrayDark')
        b.solido(min(s * 1.4, s * 3.0), 2.58, -55.3, max(s * 1.4, s * 3.0), 2.72, -54.1)
        escrita(b, '33', s * 1.412, 1.1, -52.6, 90 * s, 1.1, 'EyeWhite')
        for z in (-55.4, -54.8, -54.2, -53.6): b.d.box((s * 1.41, 2.75, z), (0.05, 0.26, 0.4), 'DeepBlack')
        b.k.tijolo(min(s * 1.38, s * 1.5), 3.12, -56.0, max(s * 1.38, s * 1.5), 3.3, -51.0, 'SteelGrayDark')
        for k in range(7): b.d.tijolo(min(s * 1.4, s * 1.5), 0.55 + k * 0.38, -51.55, max(s * 1.4, s * 1.5), 0.6 + k * 0.38, -51.15, 'Hazard')
    z, ponta = -56.0, -57.0
    for s in (-1, 1): vira(b.k, [(s * 1.4, 0.2, z), (s * 1.4, 3.3, z), (0, 3.2, ponta), (0, 0.2, ponta)], 'LeadGray', (s, 0, -1))
    vira(b.k, [(-1.4, 3.3, z), (1.4, 3.3, z), (0, 3.2, ponta)], 'SteelGrayDark', (0, 1, 0))
    b.casco([(x, y, w) for x, w in ((-1.4, z), (1.4, z), (0, ponta)) for y in (0.2, 3.2)])


def vela_frente(b):
    for s in (-1, 1):
        n = Vector((s * 1.0, 0, -1.4)).normalized()
        yaw = math.degrees(math.atan2(n.x, n.z))
        with b.frame(s * 0.7, 0, -56.5, yaw):
            for u in (-0.42, 0.0, 0.42): b.d.tijolo(u - 0.17, 2.55, 0.0, u + 0.17, 2.85, 0.03, 'DeepBlack')
            b.d.tijolo(-0.8, 2.93, 0.0, 0.8, 3.0, 0.05, 'Hazard')
            escrita(b, '33', 0, 1.5, 0.02, 0, 0.8, 'EyeWhite')
            for v in (0.5, 2.3): b.d.tijolo(-0.82, v, 0.0, 0.82, v + 0.035, 0.018, 'SteelGrayDark')
    for s in (-1, 1):
        for y in (0.85, 2.3): b.d.tijolo(min(s * 1.4, s * 1.418), y, -56.0, max(s * 1.4, s * 1.418), y + 0.035, -51.0, 'SteelGrayDark')
        for z in (-54.0, -52.0): b.d.tijolo(min(s * 1.4, s * 1.418), 0.25, z - 0.02, max(s * 1.4, s * 1.418), 3.1, z + 0.02, 'SteelGrayDark')
    pts = [(-1.3, -51.1), (-1.3, -55.9), (0, -56.85), (1.3, -55.9), (1.3, -51.1), (-1.3, -51.1)]
    for p, q in zip(pts, pts[1:]):
        b.d.tube((p[0], 4.15, p[1]), (q[0], 4.15, q[1]), 0.03, None, 5, 'SteelGrayLight')
        n = max(1, round(math.dist(p, q) / 1.3))
        for i in range(n): b.d.tube((p[0] + (q[0] - p[0]) * i / n, 3.28, p[1] + (q[1] - p[1]) * i / n), (p[0] + (q[0] - p[0]) * i / n, 4.15, p[1] + (q[1] - p[1]) * i / n), 0.025, None, 4, 'SteelGrayLight')


def ripas(b):
    n = 0
    z = retoS + 0.2
    while z < retoN - 0.1:
        n += 1
        for x0, x1 in ((-2.75, -2.1), (2.1, 2.75)):
            if not (-48.4 < z < -41.5 and x0 < 0): b.d.quad((x0, convesSub + 0.022, z), (x0, convesSub + 0.022, z + 0.1), (x1, convesSub + 0.022, z + 0.1), (x1, convesSub + 0.022, z), 'DeepBlack')
        z += 0.62
    for z in (-61.6, -34.6):
        b.k.tube((0.2, convesSub, z), (0.2, convesSub + 0.1, z), 0.52, 0.48, 14, 'MetalPlateDark')
        b.d.tube((0.2, convesSub + 0.1, z), (0.2, convesSub + 0.16, z), 0.14, None, 8, 'Hazard')


def molduras(b, vaos):
    for z in vaos:
        for f in (-0.21, 0.21):
            pts = [(-0.84, -3.19), (-0.84, -1.2), (-0.6, -0.86), (0.6, -0.86), (0.84, -1.2), (0.84, -3.19)]
            for p, q in zip(pts, pts[1:]): b.k.tube((p[0], p[1], z + f), (q[0], q[1], z + f), 0.07, None, 6, 'Hazard', (True, True))
        for s in (-1, 1):
            for f in (-1, 1): vira(b.k, [(s * 0.8, -1.2, z), (s * 0.8, -0.8, z), (s * 0.56, -0.8, z)], 'MetalPlateDark', (0, 0, f))


def entranhas(c, b, s, z0, z1, pula=()):
    n = max(2, round((z1 - z0) / 1.5))
    for i in range(1, n):
        z = z0 + (z1 - z0) * i / n
        for lado in (-1, 1):
            if any(q[0] == lado and q[1] < z < q[2] for q in pula): continue
            pts = [(lado * 2.6, -3.2), (lado * 2.6, -1.3), (lado * 2.05, -0.6)]
            for p, q in zip(pts, pts[1:]): b.k.tube((p[0], p[1], z), (q[0], q[1], z), 0.06, None, 4, 'SteelGrayDark', (False, False))
    for lado in (-1, 1):
        for x, y, r, cor in ((2.3, -0.75, 0.055, 'CopperWorn'), (2.1, -0.7, 0.04, 'HullRed'), (1.92, -0.68, 0.03, 'LabTeal')):
            if any(q[0] == lado and q[3] for q in pula if len(q) > 3): continue
            b.k.tube((lado * x, y, z0 + 0.02), (lado * x, y, z1 - 0.02), r, None, 6, cor, (False, False), True)


def submarino(o):
    c = o.corpo('sub', 0, 0, 0, fora='nav_escuro', te=0.3, moderno=True, alto=True)
    op = dict(h=2.6, piso='nav_aco', teto='PlasterCream', cobre=0.8)
    torp = c.sala('torpedos', -2.6, 2.6, -63.1, -55.4, -3.2, parede='nav_sub', **op)
    cmd = c.sala('comando', -2.6, 2.6, -55.0, -48.1, -3.2, parede='nav_sub', **op)
    aloj = c.sala('alojamento', -2.6, 2.6, -47.7, -41.1, -3.2, parede='nav_sub', **op)
    maq = c.sala('maquinas', -2.6, 2.6, -40.7, -32.3, -3.2, parede='nav_sub_motor', **op)
    fora = dict(ceu=True, sob=True, laje=0.5, piso='nav_aco')
    con = c.sala('conves', -2.9, 2.9, -50.9, retoN, convesSub, **fora)
    proa = c.sala('proa', -2.9, 2.9, retoS, -56.0, convesSub, **fora)
    for nome, x0, x1 in (('bordo_o', -2.9, -1.4), ('bordo_l', 1.4, 2.9)): c.sala(nome, x0, x1, -56.0, -50.9, convesSub, **fora)
    vel = c.sala('vela', -1.1, 1.1, -55.7, -51.2, convesSub, 2.6, piso='nav_aco', parede='nav_sub', teto='PlasterCream')
    c.porta('vela', 'conves', 'n', 0, 1.2, 2.4, **ferro)
    c.escada('alojamento', 'conves', -1.5, -42.3, 's', 1.5, material='ferro', guarda='amarelo')
    vaos = (-55.2, -47.9, -40.9)
    for a, e, w in (('torpedos', 'comando', 0), ('comando', 'alojamento', 0), ('alojamento', 'maquinas', 0)): c.abre(a, e, 'n', w, 1.6, 2.4, tipo='vao')
    c.abre('maquinas', 'fora', 'o', sum(recorte) / 2, 2.2, 2.4, tipo='vao')
    g = lambda *l: c.guardas.append(('ferro', [[Vector((x, convesSub, z)) for x, z in l]]))
    g((-2.8, -49.6), (-2.8, retoS + 0.1), (2.8, retoS + 0.1), (2.8, -38.6))
    g((2.8, -35.4), (2.8, retoN - 0.1), (-2.8, retoN - 0.1), (-2.8, -47.4))
    t = torp
    t.encosta('nav_tubos', 's', 0)
    t.poe('nav_torpedos', -1.78, -58.9)
    t.encosta('nav_painel_sub', 'l', -57.0)
    t.encosta('caixas_militares', 'l', -61.2)
    t.caixa_saque('militar', 'l', -59.4)
    t.saque(1.0, -56.4, 'Military', 0.6)
    t.posto(0.4, -58.6, 0, 'guarda', 7)
    q = cmd
    q.poe('nav_periscopio', 0.25, -51.6)
    q.encosta('nav_leme', 'l', -53.7)
    q.encosta('nav_painel_sub', 'o', -53.7, semente=1)
    q.encosta('nav_sonar', 'o', -51.4, semente=1)
    q.encosta('nav_sonar', 'l', -50.4, semente=0)
    q.encosta('telefone_navio', 'o', -49.6, 1.3)
    q.saque(-1.2, -49.0, 'Office', 0.5)
    q.saque(-0.5, -54.1, 'Military', 0.5)
    a = aloj
    for z in (-46.5, -44.3): a.encosta('nav_beliche', 'l', z, semente=int(-z))
    a.encosta('armario_vestiario', 'l', -42.7)
    a.saque(0.9, -46.8, 'Clothing', 0.5)
    a.saque(0.8, -41.9, 'Bedroom', 0.5)
    m = maq
    m.poe('nav_motor', 1.55, -36.6)
    m.encosta('nav_painel_sub', 'n', -1.4, semente=2)
    m.encosta('caixa_disjuntor', 'o', -39.4, 1.2)
    m.canto('tambor', 'nl')
    m.encosta('caixas_militares', 'o', -33.9)
    m.saque(-1.2, -39.6, 'Tools', 0.6)
    m.saque(-0.8, -34.4, 'Garage', 0.6)
    m.posto(-0.6, -38.4, 0, 'guarda', 6)
    v = vel
    v.encosta('telegrafo', 's', 0.4)
    v.saque(0, -53.4, 'Armory', 0.6)
    proa.poe('nav_antiaereo', 0, -61.3, 180, livre='canhão no convés curvo da proa')
    con.saque(1.8, -49.6, 'Fishing', 0.6)
    for s_, z in ((t, -61.0), (t, -57.4), (q, -53.2), (a, -46.2), (m, -34.4), (m, -39.0)): luzes(s_, (0.4 if s_ is a else 0, z), yaw=90, cor='PlasterCream', alcance=6.5, forca=1.5)
    for s_, l, z in ((t, 'l', -55.9), (q, 'l', -48.7), (q, 'o', -48.7), (m, 'o', -40.3)): s_.encosta('nav_luz_vermelha', l, z, 2.0, cor='NadirRed', alcance=5, forca=1.5)
    luzes(v, (0, -52.4), yaw=90, cor='PlasterCream', alcance=5, forca=1.2)
    v.encosta('nav_luz_vermelha', 's', -0.7, 2.0, cor='NadirRed', alcance=3.5, forca=0.8)
    v.encosta('telefone_navio', 'l', -52.6, 1.2)
    v.encosta('nav_quadro_turno', 'o', -53.6, 1.0)

    def faz():
        b, d = bloco('sub_casco'), bloco('sub_detalhe')
        pele(b)
        detalhes(d)
        vela(b)
        vela_frente(d)
        ripas(d)
        molduras(bloco('sub_molduras'), vaos)
        entranhas(c, bloco(t.bloco), t, -63.1, -55.4, ((-1, -62, -56), (1, -58.2, -55.8)))
        entranhas(c, bloco(q.bloco), q, -55.0, -48.1, ((-1, -55, -50), (1, -55, -49.4)))
        entranhas(c, bloco(a.bloco), a, -47.7, -41.1, ((-1, -47.7, -41.1, True), (1, -47.7, -42)))
        entranhas(c, bloco(m.bloco), m, -40.7, -32.3, ((-1, -38, -33), (1, -40.7, -40.6)))
    o.depois.append(faz)
    return c
