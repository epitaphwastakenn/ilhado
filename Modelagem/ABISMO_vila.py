from ABISMO_vila_obras import *
from ABISMO_meridiano import poste_cabo, cabo_aereo, sensor
from mathutils.geometry import tessellate_polygon

giro = 13.5
t1, t2 = 4.0, 9.0
porta_sul, porta_norte = (-15.9, 66.1), (15.9, -66.1)
muro_leste = [(30, 62), (54, 46), (68, 30), (77, 12), (78, -10), (68, -32), (44, -56)]
frente1 = [(40, -57.5), (28, -45), (20, -30), (13, -15), (13, 15), (9, 28), (3, 44), (6, 58), (8, 67.5)]
frente2 = [(58, -37), (47, -34), (37, -29), (36, -13), (36, 13), (37, 30), (46, 36), (61, 36)]
pol1 = frente1 + muro_leste
pol2 = frente2 + [(68, 30), (77, 12), (78, -10), (68, -32)]
rua_principal = [(-16.6, 71), (-15.4, 62), (-14.5, 52), (-11, 38), (-6, 24), (-1.5, 12), (0, 0), (1.5, -12), (6, -26), (10.5, -40), (14.5, -54), (15.8, -63), (16.8, -71)]
rua_cima = [(20, 60), (21, 48), (21.5, 34), (23, 20), (24, 8), (24, -8), (26, -20), (32, -34), (38, -42)]
ruelas = [([(43, 9.5), (46, 14), (52, 17.4), (58, 18.6)], 3.2), ([(43, -9.5), (46, -14), (52, -17)], 2.6)]
casas_vila = [
    ('casa_tecela', -4.8, 50.5, -90, 0, 0), ('casa_alta', -2.4, 39.5, -90, 0, 0), ('casa_padeiro', 0.8, 28.3, -90, 0, 0),
    ('casa_velas', 17.0, -35.0, -112, 0, 0), ('casa_botica', 20.2, -45.8, -90, 0, 0),
    ('vila_loja', -20.0, 28.0, 180, 0, 0), ('casa_par', -38.6, 26.2, 180, 0, 0), ('casa_pescador', -54.4, 24.6, 180, 0, 0),
    ('estabulo', -32.3, 50.2, 90, 0, 0), ('casa_simples', -45.0, 39.0, 100, 0, 0), ('casa_guarda', -24.6, 38.0, 90, 0, 0),
    ('vila_estalagem', -22.0, -27.6, 0, 0, 0), ('casa_alta', -41.0, -27.0, 0, 0, 1), ('vila_ferraria', 2.2, -42.5, 90, 0, 0),
    ('estufa_fungos', -8.5, -56.0, 10, 0, 0), ('casa_simples', -25.5, -49.5, 20, 0, 1), ('casa_pescador', -56.0, -23.5, 0, 0, 1),
    ('casa_velas', 12.2, 53.0, 90, t1, 1), ('casa_botica', 12.6, 38.0, 90, t1, 1), ('casa_padeiro', 30.6, 23.0, -90, t1, 1), ('casa_par', 29.6, 46.5, -90, t1, 1),
    ('casa_simples', 44.6, 42.6, -140, t1, 2), ('casa_simples', 47.0, -43.4, -70, t1, 2), ('vila_moinho', 31.0, -21.0, -90, t1, 0),
    ('vila_capela', 54.0, 0.0, -90, t2, 0), ('casa_mestre', 53.0, 26.6, 180, t2, 0), ('vila_trailer', -41.0, -45.0, 35, 0, 0)]


def quadra(nome):
    b = bloco(nome)
    if len(b.pilha) == 1: b.pilha[0] = at(0, 0, 0, giro)
    return b


def convexos(pol): return [[pol[i] for i in t] for t in tessellate_polygon([[Vector((p[0], p[1], 0)) for p in pol]])]


def terreno_alto(pol, y, folga=3.7, fora=(), passo=3.0, sobe=-0.14, limite=16, vale=None):
    dentro_ = lambda x, z: dentro_de(pol, x, z) and all(dentro_de(pol, x + math.cos(a) * folga, z + math.sin(a) * folga) for a in [math.tau * i / 12 for i in range(12)]) and not any(f[0] - folga < x < f[1] + folga and f[2] - folga < z < f[3] + folga for f in fora) and (vale is None or vale(x, z))
    x0, x1, z0, z1 = min(p[0] for p in pol), max(p[0] for p in pol), min(p[1] for p in pol), max(p[1] for p in pol)
    M, N = int((x1 - x0) / passo), int((z1 - z0) / passo)
    cheio = [[all(dentro_(x0 + (i + a) * passo, z0 + (j + c) * passo) for a in (0, 1) for c in (0, 1)) for j in range(N)] for i in range(M)]
    caixas = []
    while True:
        melhor = None
        for i in range(M):
            for j in range(N):
                if not cheio[i][j]: continue
                larg, i1 = N, i
                while i1 < M and cheio[i1][j]:
                    n = 0
                    while j + n < N and n < larg and cheio[i1][j + n]: n += 1
                    larg = min(larg, n)
                    area_ = (i1 - i + 1) * larg
                    if melhor is None or area_ > melhor[0]: melhor = (area_, i, i1, j, j + larg - 1)
                    i1 += 1
        if not melhor or melhor[0] < 3 or len(caixas) > limite: break
        _, a, c, d, e = melhor
        for i in range(a, c + 1):
            for j in range(d, e + 1): cheio[i][j] = False
        caixas.append((x0 + a * passo, x0 + (c + 1) * passo, z0 + d * passo, z0 + (e + 1) * passo))
    b = quadra('terracos')
    for a, c, d, e in caixas: b.marca('cova', '', (a + c) / 2, y + sobe, (d + e) / 2, 0, (c - a) / 2, 0.1, (e - d) / 2)
    return caixas


def na_rua(x, z, folga):
    p = Vector((x, z))
    for linha, larg in ruelas + [(rua_cima, 4.4)]:
        for a, c in zip(linha, linha[1:]):
            a, c = Vector(a), Vector(c)
            t = max(0, min(1, (p - a).dot(c - a) / (c - a).length_squared))
            if (a.lerp(c, t) - p).length < larg / 2 + folga: return True
    return False


def gramado(b, pol, y, seed=1, terraco=None, fora=(), lado=1.15, tons=('CavernMossDark', 'CavernMoss', 'CavernMoss', 'CavernGrass')):
    rng = random.Random(seed)
    x0, x1, z0, z1 = min(p[0] for p in pol), max(p[0] for p in pol), min(p[1] for p in pol), max(p[1] for p in pol)
    M, N = math.ceil((x1 - x0) / lado) + 2, math.ceil((z1 - z0) / lado) + 2
    grade = [[(x0 + (i - 1 + rng.uniform(-0.3, 0.3)) * lado, y, z0 + (j - 1 + rng.uniform(-0.3, 0.3)) * lado) for j in range(N + 1)] for i in range(M + 1)]
    cheio = set()
    for i in range(M):
        for j in range(N):
            x, z = x0 + (i - 0.5) * lado, z0 + (j - 0.5) * lado
            r = lado * (0.9 * ruido(x * 0.31 + seed, z * 0.31, 2.7) + 0.15)
            if all(dentro_de(pol, x + math.cos(a) * r, z + math.sin(a) * r) for a in (0, math.pi / 2, math.pi, math.pi * 1.5)): cheio.add((i, j))
    for i, j in sorted(cheio):
        x, z = x0 + (i - 0.5) * lado, z0 + (j - 0.5) * lado
        campo = ruido(x * 0.16 + seed * 3, z * 0.16, 5.3) * 1.1 + 0.5 + rng.uniform(-0.09, 0.09)
        b.k.quad(grade[i][j], grade[i][j + 1], grade[i + 1][j + 1], grade[i + 1][j], tons[max(0, min(len(tons) - 1, int(campo * len(tons))))])
        if perto_de_algo(x, z, -1.2) or na_rua(x, z, 0.5): continue
        borda = sum((i + a, j + c) not in cheio for a, c in ((1, 0), (-1, 0), (0, 1), (0, -1)))
        if borda and rng.random() < 0.55: capim(b, x, y, z, 0.7, rng.randint(4, 8), seed * 100 + i * 31 + j, rng.uniform(0.26, 0.42))
        elif not borda and rng.random() < 0.16: capim(b, x, y, z, 0.6, rng.randint(3, 6), seed * 100 + i * 31 + j, rng.uniform(0.2, 0.36))
        if borda and rng.random() < 0.28:
            r = rng.uniform(0.12, 0.26)
            b.d.blob((x + rng.uniform(-0.4, 0.4), y + r * 0.25, z + rng.uniform(-0.4, 0.4)), (r, r * 0.6, r * rng.uniform(0.7, 1.1)), rng.choice(('CavernRock', 'CastleStoneDark', 'CavernRockLight')), 0)
    if terraco:
        longe = [(math.cos(math.tau * i / 12) * 3.7, math.sin(math.tau * i / 12) * 3.7) for i in range(12)]
        terreno_alto(pol, y, 0.35, fora, 1.0, 0.045, 5, lambda x, z: not na_rua(x, z, 0.6) and all(dentro_de(terraco, x + p, z + q) for p, q in longe))


def piso_terraco(b, pol, y, cor, t=0.5, vazios=()):
    b.k.pol([(p[0], y, p[1]) for p in horario(pol)], cor)
    b.k.pol([(p[0], y - t, p[1]) for p in horario(pol)[::-1]], 'CavernRock')
    for tri in convexos(pol): b.casco([(p[0], yy, p[1]) for p in tri for yy in (y - t, y)])


def arvore_cogumelo(b, x, y, z, h=6.0, r=2.4, seed=1, cor='FungusCap', escuro='FungusCapDark', brilho='FungusGlow', alcance=9.0, inclina=0.12, banco=False):
    rng = random.Random(seed)
    a = rng.random() * math.tau
    topo = Vector((x + math.cos(a) * h * inclina, y + h * 0.74, z + math.sin(a) * h * inclina))
    base = Vector((x, y - 0.3, z))
    pts = [base.lerp(topo, t) + Vector((math.sin(t * 3 + seed) * 0.12, 0, math.cos(t * 2.4 + seed) * 0.12)) * h * 0.12 for t in (0, 0.25, 0.55, 0.85, 1.0)]
    b.k.path(pts + [pts[-1] + Vector((0, r * 0.14, 0))], (h * 0.085, h * 0.055, h * 0.045, h * 0.05, h * 0.07, h * 0.07), 8, 'FungusStem')
    b.casco([p + Vector((math.cos(q) * h * 0.055, 0, math.sin(q) * h * 0.055)) for p in (pts[0], pts[-1]) for q in [math.tau * i / 6 for i in range(6)]])
    n = 12
    anel = lambda q, v, onda=0.0: [topo + Vector((math.cos(math.tau * i / n) * q * (1 + onda * math.sin(i * 2.3 + seed)), v + onda * r * 0.5 * math.cos(i * 1.7 + seed), math.sin(math.tau * i / n) * q * (1 + onda * math.sin(i * 2.3 + seed)))) for i in range(n)]
    b.k.rings([anel(r, 0.0, 0.05), anel(r * 0.96, r * 0.2, 0.04), anel(r * 0.72, r * 0.46, 0.02), anel(r * 0.38, r * 0.62), anel(0.05, r * 0.68)], lambda i, k: escuro if (k * 5 + i * 3 + seed) % 7 == 0 else cor, (False, False), True)
    b.g.rings([anel(r, 0.0, 0.05), anel(r * 0.52, r * 0.1), anel(h * 0.07, r * 0.02)], lambda i, k: brilho if (k + i) % 2 else 'LumeTeal', (False, False), False, True)
    b.g.rings([anel(r, 0.0, 0.05), anel(r * 0.52, r * 0.1), anel(h * 0.03, r * 0.02)], lambda i, k: brilho if (k + i) % 2 else 'LumeTeal', (False, False), False, True)
    for i in range(7):
        q, u = rng.random() * math.tau, rng.uniform(0.25, 0.8)
        b.d.blob(topo + Vector((math.cos(q) * r * u, r * (0.68 - 0.52 * u * u) + 0.02, math.sin(q) * r * u)), (0.2, 0.07, 0.2), 'MushroomCream', 0, smooth=True)
    b.casco([p for p in anel(r * 0.92, 0.0)] + [p for p in anel(r * 0.7, r * 0.44)] + [topo + Vector((0, r * 0.66, 0))])
    if alcance: luz(b, topo.x, topo.y - 0.6, topo.z, brilho, alcance, 1.5, 0.05, 0.5)
    if banco:
        m = 8
        ring = lambda q, v: [(x + math.cos(math.tau * i / m) * q, y + v, z + math.sin(math.tau * i / m) * q) for i in range(m)]
        b.k.rings([ring(1.35, 0), ring(1.35, 0.46), ring(0.95, 0.46), ring(0.95, 0.3)], 'CastleStoneLight', (False, False))
        b.k.pol(ring(0.96, 0.32)[::-1], 'Soil')
        b.casco(ring(1.35, 0) + ring(1.35, 0.46))
        capim(b, x, y + 0.32, z, 0.7, 12, seed, 0.4)


def praca_aneis(b, x, z, r0, r1, y=0.045, larg=1.05, seed=1, chance=0.72, tons=('CastleStone', 'CastleStoneLight', 'StoneDust', 'StoneBlock', 'CavernRockLight', 'CastleStoneDark')):
    rng = random.Random(seed)
    n = max(1, round((r1 - r0) / larg))
    for j in range(n):
        a, c = r0 + (r1 - r0) * j / n + 0.03, r0 + (r1 - r0) * (j + 1) / n - 0.03
        m = max(8, round(math.tau * c / 1.25))
        escolha = ('CastleStoneLight',) if j % 4 == 3 else tons
        for i in range(m):
            if rng.random() > chance: continue
            u0, u1 = math.tau * (i + (j % 2) * 0.5) / m, math.tau * (i + (j % 2) * 0.5 + 1) / m
            g = 0.03 / c
            q = lambda r, u: (x + math.sin(u) * r, y, z + math.cos(u) * r)
            b.d.quad(q(a, u0 + g), q(c, u0 + g), q(c, u1 - g), q(a, u1 - g), rng.choice(escolha))


def parapeito(b, pts, y, h=1.05, t=0.34, cor='CastleStone', topo='CastleStoneLight', vaos=(), pilares=4.0, solido=True):
    for (ax, az), (cx, cz) in zip(pts, pts[1:]):
        L = math.dist((ax, az), (cx, cz))
        with b.frame(ax, y, az, vento((ax, az), (cx, cz))):
            u = 0.0
            cortes = sorted((max(0.0, v - w / 2), min(L, v + w / 2)) for v, w in [((Vector((p[0] - ax, p[1] - az))).dot(Vector((cx - ax, cz - az)).normalized()), p[2]) for p in vaos if abs((p[0] - ax) * (cz - az) - (p[1] - az) * (cx - ax)) / L < 1.6] if v + w / 2 > 0.05 and v - w / 2 < L - 0.05)
            for a, c in cortes + [(L, L)]:
                if a - u > 0.2:
                    b.k.tijolo(u, -0.05, -t / 2, a, h - 0.12, t / 2, cor, sem='bc')
                    b.k.tijolo(u - 0.02, h - 0.12, -t / 2 - 0.06, a + 0.02, h, t / 2 + 0.06, topo)
                    if solido: b.solido(u, 0, -t / 2, a, h, t / 2)
                    m = max(1, round((a - u) / pilares))
                    for i in range(m + 1):
                        q = u + (a - u) * i / m
                        b.d.tijolo(q - 0.225, -0.02, -0.225, q + 0.225, h + 0.12, 0.225, cor, sem='b', topo=topo)
                    rng = random.Random(round(ax * 5 + az * 3))
                    for i in range(max(1, round((a - u) / 1.4))):
                        if rng.random() < 0.45: continue
                        q = u + (a - u) * (i + rng.random() * 0.4) / max(1, round((a - u) / 1.4))
                        w = rng.uniform(0.5, 0.9)
                        if q + w > a: continue
                        v = rng.uniform(0.05, 0.4)
                        for s in (1, -1):
                            f = [(q, v, s * (t / 2 + 0.012)), (q + w, v, s * (t / 2 + 0.012)), (q + w, v + 0.3, s * (t / 2 + 0.012)), (q, v + 0.3, s * (t / 2 + 0.012))]
                            b.d.quad(*f[::s], rng.choice(('StoneBlock', 'CastleStoneDark', 'StoneDust', 'CavernMossDark')))
                u = c


def escadaria_lume(b, x0, x1, y0, y1, zc=0.0, meia=3.6, agua_=0.6, luzes=True):
    L = x1 - x0
    n = max(1, round((y1 - y0) / 0.2))
    w = meia - agua_ - 0.28
    for s in (-1, 1): escada(b, x0, zc + s * (agua_ + 0.28 + w / 2), 90, y0, y1, w, guarda=('muro', None) if s > 0 else (None, 'muro'), piso=L / n, cheia=True, alto=0.9)
    m = n // 2
    for i in range(m):
        a, c = x0 + L * i / m, x0 + L * (i + 1) / m
        y = y0 + (y1 - y0) * (i + 1) / m
        for s in (-1, 1):
            q = zc + s * (agua_ + 0.14)
            b.k.tijolo(a, y0 - 0.1, q - 0.14, c, y + 0.18, q + 0.14, 'CastleStoneLight', sem='bd')
        b.a.quad((a, y + 0.02, zc - agua_), (a, y + 0.02, zc + agua_), (c, y + 0.02, zc + agua_), (c, y + 0.02, zc - agua_), 'LumeCyan' if i % 2 else 'LumeTeal')
        b.a.quad((a, y - (y1 - y0) / m + 0.02, zc + agua_), (a, y + 0.02, zc + agua_), (a, y + 0.02, zc - agua_), (a, y - (y1 - y0) / m + 0.02, zc - agua_), 'LumeWhite' if i % 3 else 'LumeCyan')
    b.casco([(x, y, zc + s * (agua_ + 0.28)) for s in (-1, 1) for x, y in ((x0, y0 - 0.1), (x0, y0 + 0.2), (x1, y1 + 0.18), (x1, y0 - 0.1))])
    if luzes: luz(b, (x0 + x1) / 2, (y0 + y1) / 2 + 1.0, zc, 'LumeCyan', 9, 1.6, 0.06, 0.8)


raios_torre = {(-64, 28): 3.0, (-50, 48): 2.7, (-32, 60): 2.8, (-28, -62): 2.8, (-50, -48): 2.7, (-64, -28): 3.0}
vaos_torre = {(-64, 28): [(-50, 48)], (-32, 60): [(-50, 48), (-23.74, 64.08)], (-28, -62): [(-6, -68.2), (-50, -48)], (-64, -28): [(-50, -48)]}
giros_torre = {(-32, 60): 18.7}


def fim_guarda(t, outro, q):
    r = raios_torre.get(tuple(t))
    if r is None: return 0.08 * (Vector(outro) - Vector(t)).length
    u = (Vector(outro) - Vector(t)).normalized()
    if tuple(outro) not in vaos_torre.get(tuple(t), []): return r + 0.05
    a = math.degrees(math.atan2(u.x, u.y)) % 360
    porta = min((giros_torre.get(tuple(t), 0.0) + g for g in range(0, 360, 45)), key=lambda g: abs((g - a + 180) % 360 - 180))
    ponta = u * (r + 0.05) + Vector((q[0], q[1]))
    phi = math.degrees(math.atan2(ponta.x, ponta.y)) % 360
    livre = math.degrees(math.asin(min(1.0, (0.625 + 0.3) / ponta.length)))
    return r + 0.05 if abs((phi - porta + 180) % 360 - 180) > livre else r + 0.9


def muralha():
    b = quadra('muralha')
    antes = {n: estilos[n] for n in ('forte', 'escuro', 'fundacao')}
    estilos['forte'] = estilo('forte', fiada=1.05, pedra=(1.3, 2.9), tinta=0.26, relevo=0.3)
    estilos['escuro'] = estilo('escuro', fiada=1.0, pedra=(1.2, 2.6), tinta=0.22, relevo=0.12)
    estilos['fundacao'] = estilo('fundacao', fiada=1.1, pedra=(1.4, 3.0), tinta=0.26, relevo=0.3)
    for (x, z), yaw, s in ((porta_sul, -giro, 1), (porta_norte, 180 - giro, 2)):
        portaria(b, x, z, yaw, vao=5.0, alto=5.2, fundo=6.4, r=3.2, h=11.0, h_meio=8.4, folga=0.5, grade=3.7, seed=20 + s)
    oeste = [[(-64, 28), (-50, 48), (-32, 60), (-23.74, 64.08)], [(8.0, -67.86), (-6, -68.2), (-28, -62), (-50, -48), (-64, -28)]]
    e = estilo('forte', fiada=1.2, pedra=(1.6, 3.4), tinta=0.2, relevo=0.24)
    for k, pts in enumerate(oeste):
        for i, (a, c) in enumerate(zip(pts, pts[1:])): muro(b, a, c, -1.4, 6.0, 2.2, [], fora=e, dentro=estilo('castelo', fiada=1.1, pedra=(1.4, 3.0), tinta=0.18, relevo=0.1), seed=30 + k * 7 + i, musgo=1.4, topo='CastleStoneDark')
        portas_ = ((-23.74, 64.08), (8.0, -67.86))
        for i, (a, c) in enumerate(zip(pts, pts[1:])):
            v = (Vector(c) - Vector(a)).normalized()
            p, q = Vector(a) + v * (0 if a in portas_ else 2.55), Vector(c) - v * (0 if c in portas_ else 2.55)
            ameias(b, [tuple(p), tuple(q)], 4.6, 0.87, 0.46, 0.85, 0.9, 1.4, 0.9, fechado=False, seed=k * 5 + i + 3, falhas=0.04)
        for a, c in zip(pts, pts[1:]):
            q = Vector((c[1] - a[1], a[0] - c[0])).normalized() * 0.98
            comp = (Vector(c) - Vector(a)).length
            t0, t1 = fim_guarda(a, c, q) / comp, 1 - fim_guarda(c, a, q) / comp
            guarda_madeira(b, [(a[0] + (c[0] - a[0]) * t + q[0], a[1] + (c[1] - a[1]) * t + q[1]) for t in (t0, t1)], 4.6, passo=0.9)
    leste = [(8.2, 67.4)] + muro_leste + [(23.74, -64.08)]
    alt = {0: t1, 1: t1, 2: t1, 3: t2, 4: t2, 5: t2, 6: t1, 7: t1}
    for i, (a, c) in enumerate(zip(leste, leste[1:])):
        topo = alt[i] + 1.3
        muro(b, a, c, -1.4, topo + 1.4, 1.2, [], fora=e, dentro=estilo('castelo', fiada=1.1, pedra=(1.4, 3.0), tinta=0.2, relevo=0.1), seed=50 + i, musgo=1.4)
        ameias(b, [a, c], topo, 0.35, 0.46, 0.25, 0.85, 1.4, 0.9, fechado=False, seed=i + 13, falhas=0.05, friso=True)
        for q in (0.33, 0.67): contraforte(b, a[0] + (c[0] - a[0]) * q, a[1] + (c[1] - a[1]) * q, vento(a, c), -1.2, topo - 0.6, 1.3, 1.5, 3, seed=i * 3 + round(q * 9))
    muro(b, (-8.0, 67.83), (8.2, 67.4), -1.4, 6.0, 1.2, [], fora=e, dentro=estilo('castelo', fiada=1.1, pedra=(1.4, 3.0), tinta=0.2, relevo=0.1), seed=61, musgo=1.4)
    ameias(b, [(-8.0, 67.83), (8.2, 67.4)], 4.6, 0.35, 0.46, 0.3, 0.9, 1.4, 0.9, fechado=False, seed=5)
    torres = [((-64, 28), 3.0, 9.0, 0.0, 'cone', 150), ((-50, 48), 2.7, 7.6, 0.0, 'ameias', None), ((-32, 60), 2.8, 9.6, 0.0, 'cone', 170), ((-28, -62), 2.8, 9.6, 0.0, 'cone', 10), ((-50, -48), 2.7, 7.6, 0.0, 'ameias', None), ((-64, -28), 3.0, 9.0, 0.0, 'cone', 30), ((8.2, 67.4), 2.6, 9.4, 0.0, 'cone', None), ((54, 46), 2.8, 10.6, t1, 'cone', None), ((77, 12), 2.9, 15.0, t2, 'cone', None), ((78, -10), 2.9, 15.0, t2, 'cone', None), ((68, -32), 2.7, 13.2, t2, 'ameias', None), ((44, -56), 2.8, 10.6, t1, 'cone', None)]
    for i, ((x, z), r, h, chao, topo, porta) in enumerate(torres):
        g = giros_torre.get((x, z), 0.0)
        fs = [dict(furo(0, 0, 0.8, h - 2.6, h - 1.2, 'janela', vidro_dentro='DeepBlue'), ang=g + a) for a in (0, 90, 180, 270)] if topo == 'cone' else []
        if porta is not None:
            meio = math.degrees(math.atan2(-x, -z)) % 360
            lados_ = [g + 45 * k for k in range(8)]
            perto = min(lados_, key=lambda a: abs((a - meio + 180) % 360 - 180))
            fs += [dict(furo(0, 0, 1.3, 0.05, 2.4, 'porta', folha=True), ang=perto)]
            viz = {(-64, 28): [(-50, 48)], (-32, 60): [(-50, 48), (-23.74, 64.08)], (-28, -62): [(-6, -68.2), (-50, -48)], (-64, -28): [(-50, -48)]}[(x, z)]
            for v in viz:
                a = math.degrees(math.atan2(v[0] - x, v[1] - z)) % 360
                fs += [dict(furo(0, 0, 1.25, 4.6, 6.8, 'vao'), ang=min(lados_, key=lambda q: abs((q - a + 180) % 360 - 180)))]
            fs = [f for f in fs if not (f['tipo'] == 'janela' and any(g is not f and g['tipo'] != 'janela' and abs((g['ang'] - f['ang'] + 180) % 360 - 180) < 30 and g['hi'] > f['lo'] - 0.2 for g in fs))]
        torre(b, x, z, r, 0.0 if porta is not None else -1.4, h, 0.6 if porta is not None else 0.7, 8, giro=g, furos=fs, fora=e, topo=topo, pe=dict(alto=1.8, sai=0.6, fundo=1.4), frisos=(4.5,), telhado_=telhas['ardosia'], h_telhado=r * 2.0, seed=70 + i, bandeira='CastleBanner' if i in (0, 5, 8, 9) else None, pula=())
        if porta is not None:
            piso_redondo(b, x, z, r - 0.55, 0.05, 0.3, 'CastleStoneDark', 16)
            saidas = [f['ang'] for f in fs if f['tipo'] == 'vao']
            primeira = saidas[0] if len(saidas) < 2 or (saidas[1] - saidas[0]) % 360 <= 190 else saidas[1]
            escada_torre(b, x, z, r - 0.62, [0.05, 4.6], sentido=1, porta=[perto, primeira])
            lanterna_miolo(b, x, z, perto)
            caixa(b, *ponto3(x, 4.6, z, primeira + 27, r - 1.25), (primeira + 207) % 360, 'vila') if i in (0, 3) else saque(b, *ponto3(x, 4.6, z, primeira + 27, r - 1.3), 0, 'Hunting', 0.5)
            lanterna_dentro(b, x, 6.9, z, alcance=6, forca=1.4, haste=1.0)
    estilos.update(antes)
    return b


def ponto3(x, y, z, ang, r):
    q = ponto_em(x, z, ang, r)
    return q[0], y, q[1]


def terracos():
    b = quadra('terracos')
    adegas = ((13.4, 19.6, 4.6, 14.2), (13.4, 19.6, -14.2, -4.6))
    terreno_alto(pol1, t1, fora=adegas)
    terreno_alto(pol2, t2)
    piso_terraco(b, pol1, t1, 'CavernRockLight')
    piso_terraco(b, pol2, t2, 'CavernRockLight')
    e = estilo('fundacao', tinta=0.34, relevo=0.42, fiada=0.7, pedra=(0.8, 2.0), base='CastleStoneDark')
    for pts in (frente1[:4], frente1[4:]):
        talude(b, pts, -0.3, t1 - 0.12, 0.55, e, fechado=False, seed=3)
        fita(b, pts, t1 - 0.2, 0.26, 0.24, 'CastleStoneLight', False, 'k')
    furos = [(q, 1.9, 0.0, 2.75, 'arco') for q in (3.2, 8.2, 21.8, 26.8)] + [(q, 0.9, 1.3, 2.5, 'janela_arco') for q in (5.7, 24.3)]
    muro(b, (13.0, -15.0), (13.0, 15.0), -0.3, t1 + 0.3, 0.8, [dict(zip(('c', 'w', 'lo', 'hi', 'tipo'), f), vidro_dentro='DeepBlue') for f in furos], fora='castelo', dentro='sala', seed=77, tampa=False, musgo=1.0)
    fita(b, [(13.0, -15.0), (13.0, 15.0)], t1 - 0.2, 0.26, 0.5, 'CastleStoneLight', False, 'k')
    talude(b, frente2, t1 - 0.3, t2 - 0.12, 0.7, e, fechado=False, seed=5)
    fita(b, frente2, t2 - 0.2, 0.26, 0.24, 'CastleStoneLight', False, 'k')
    parapeito(b, frente1, t1, vaos=[(13, 0, 6.6), (4.1, 50.5, 1.7), (4.7, 39.5, 1.7), (11.6, 20.0, 2.6)])
    parapeito(b, frente2, t2, vaos=[(36, 0, 6.6), (36.2, -15.95, 1.1)])
    escadaria_lume(b, 5.8, 13.0, 0.0, t1)
    escadaria_lume(b, 27.4, 36.0, t1, t2)
    for x0, x1, z0, z1 in adegas: adega(x0, x1, z0, z1)
    c = quadra('caminhos')
    for pol, y, evita in ((pol1, t1, [horario(pol2)]), (pol2, t2, [])): pedras_soltas(c, pol, y + 0.012, 0.16 if y < 5 else 0.2, evita, round(y))
    rua(c, rua_cima, 4.4, t1 + 0.03, seed=5, pedra_=(0.6, 0.46))
    calcada(c, [(13.4, -14.6), (13.4, 14.6), (26.8, 12.5), (26.8, -12.5)], t1 + 0.02, 'CastleStoneDark', seed=6, lado=(1.0, 0.8), chance=0.55)
    calcada(c, [(36.4, -12), (36.4, 12), (41.5, 9), (41.5, -9)], t2 + 0.02, 'CastleStoneDark', seed=7, chance=0.6)
    for i, (pts, larg) in enumerate(ruelas): rua(c, pts, larg, t2 + 0.03, seed=8 + i, pedra_=(0.6, 0.46))
    for pol in ([(15, 21), (20, 22), (18.6, 32), (13, 31)], [(38, 52), (50, 43), (42, 36.6), (36.5, 41)], [(26, -30), (24, -24), (17.4, -21), (15, -16.8), (21.5, -17.4)], [(39, -53), (52, -42), (50, -36.4), (40, -39)]): gramado(c, pol, t1 + 0.025, round(pol[0][0]), pol1, adegas)
    for pol in ([(47, -20), (62, -33), (74, -12), (72, -9), (47, -9.4)], [(62, 20), (72, 14), (73, 8.5), (60, 8.8)]): gramado(c, pol, t2 + 0.025, round(pol[0][0]), pol2)
    return b


def pedras_soltas(b, pol, y, chance, evita, seed, lado=1.5, tons=('CastleStoneDark', 'CavernRock', 'CastleStone', 'StoneBlockDark', 'CavernMossDark', 'CavernMoss')):
    rng = random.Random(seed)
    x0, x1, z0, z1 = min(p[0] for p in pol), max(p[0] for p in pol), min(p[1] for p in pol), max(p[1] for p in pol)
    x = x0
    while x < x1:
        z = z0
        while z < z1:
            campo = ruido(x * 0.09 + seed, z * 0.09, 3.1) + 0.5
            if rng.random() < chance * 2.2 * campo:
                a, r = rng.random() * math.tau, rng.uniform(0.35, 0.8)
                n = rng.randint(4, 6)
                f = [(x + math.cos(a + math.tau * i / n) * r * rng.uniform(0.75, 1.1), z + math.sin(a + math.tau * i / n) * r * rng.uniform(0.75, 1.1)) for i in range(n)]
                if all(dentro_de(pol, *p) and not any(dentro_de(q, *p) for q in evita) for p in f): b.d.pol([(p[0], y, p[1]) for p in f[::-1]], rng.choice(tons))
            z += lado
        x += lado


def adega(x0, x1, z0, z1):
    b = quadra('adega_' + ('sul' if z0 > 0 else 'norte'))
    h = 3.35
    for a, c in (((x0, z1), (x1, z1)), ((x1, z1), (x1, z0)), ((x1, z0), (x0, z0))): muro(b, a, c, -0.1, h + 0.1, 0.4, [], fora='liso', dentro='sala', seed=round(z0 * 3 + a[0]), lados='d', tampa=False)
    laje(b, x0 - 0.4, x1, z0, z1, 0.06, 0.4, 'CastleStoneDark', piso='laje', sem_teto=True)
    b.k.quad((x0, h + 0.2, z0), (x1, h + 0.2, z0), (x1, h + 0.2, z1), (x0, h + 0.2, z1), 'CastleStoneDark')
    berco(b, x0 - 0.05, x1, z0 + 0.2, z1 - 0.2, 1.9, 1.5, 'x', 'CastleStone', 'CastleStoneLight', 8, 3.0)
    zc = (z0 + z1) / 2
    if z0 < 0:
        pipas(b, x1 - 1.0, 0.06, zc - 2.2, -90, 3, 1.35, 2, 3)
        pipas(b, x1 - 1.0, 0.06, zc + 2.4, -90, 2, 1.3, 2, 5)
        mesa_redonda(b, x0 + 2.2, 0.06, zc + 0.4, seed=91)
        for i, (x, z) in enumerate(((x0 + 1.0, z1 - 0.8), (x0 + 1.8, z1 - 0.9), (x0 + 1.2, z0 + 0.9))): barril(b, x, 0.06, z, 30 * i, 1.0)
        caixa(b, x1 - 1.6, 0.06, zc, -90, 'vila')
        sala(b, x0 + 2.4, 0.06, zc, 4.2, 7.6, 3, 'General')
    else:
        mesa_longa(b, x0 + 2.8, 0.06, zc, 90, 2.8, 1.2, False, 92)
        for i, (dx, dz) in enumerate(((-0.25, -0.6), (0.15, 0.2), (-0.2, 0.8))): folhas_soltas(b, x0 + 2.8 + dx, 0.858, zc + dz, 0.12, 2, 3 + i)
        globo(b, x1 - 0.9, 0.06, z1 - 1.0, 0.45)
        estante_livros(b, x1 - 0.32, 0.06, zc - 1.8, -90, 1.8, 2.4, seed=12)
        estante_livros(b, x1 - 0.32, 0.06, zc + 1.6, -90, 1.8, 2.4, seed=13)
        cadeira(b, x0 + 2.8, 0.06, zc - 1.9, 0, almofada='CastleRoof')
        caixa(b, x1 - 1.0, 0.06, z0 + 0.8, -45, 'vila')
        sala(b, x0 + 2.4, 0.06, zc, 4.2, 7.6, 3, 'Office')
    lanterna_dentro(b, x0 + 2.6, 2.1, zc, alcance=8, forca=1.9, haste=0.9)
    with b.frame(0, 0, 0): area_em(b, (x0 + x1) / 2, 0.06, zc, x1 - x0, h, z1 - z0)


def area_em(b, x, y, z, w, h, d, yaw=0): b.marca('area', b.nome, x, y, z, yaw, w, h, d)


def praca():
    b = quadra('praca')
    fx = -23.0
    calcada(b, [(-44, -18.8), (-44, 19.4), (-14, 19.4), (-4.2, 17), (-1.6, 8), (-1.4, -8), (0.4, -18.8)], 0.03, 'CastleStoneDark', chance=0.0)
    praca_aneis(b, fx, 0, 4.4, 18.4, seed=4)
    calcada(b, [(2.2, -14.5), (2.0, 14.5), (12.6, 14.5), (12.6, -14.5)], 0.028, 'CastleStoneDark', seed=9, chance=0.55, lado=(1.0, 0.8), fora=[[(5.6, -3.9), (5.6, 3.9), (12.8, 3.9), (12.8, -3.9)]])
    fonte(b, fx, 0, 0, 4.0, andares=3)
    for s in (-1, 1): estatua(b, 3.6, 0, s * 5.0, -90, 1.35, 'lume', h_base=1.0)
    canal(b, [(5.7, 0), (2.9, 0)], 0.9)
    canal(b, [(-2.9, 0), (fx + 4.4, 0)], 0.9)
    b.k.tijolo(-2.9, -0.1, -0.75, 2.9, 0.075, 0.75, 'CastleStoneLight', sem='b')
    for i in range(6): b.a.quad((-2.5 + i * 0.9, 0.08, -0.1), (-2.5 + i * 0.9, 0.08, 0.1), (-1.95 + i * 0.9, 0.08, 0.1), (-1.95 + i * 0.9, 0.08, -0.1), 'LumeCyan')
    canal(b, [(fx - 4.4, 0), (-44, 0), (-57, 0)], 0.9)
    feira = [(-33.5, 10.5, 200, ('CastleBanner', 'ClothWhite'), 'frutas'), (-28.4, 13.4, 185, ('CastleRoof', 'AgedGold'), 'panos'), (-13.4, 12.2, 160, ('PaintGreen', 'ClothWhite'), 'potes'), (-9.0, 7.4, 130, ('CastleBannerDark', 'AgedGold'), 'frutas'), (-34.6, -10.2, -20, ('ClothNavy', 'ClothWhite'), 'potes'), (-29.4, -13.2, -5, ('CastleBanner', 'AgedGold'), 'frutas'), (-12.0, -11.6, 25, ('GeodePurple', 'ClothWhite'), 'panos')]
    for i, (x, z, yaw, pano, coisas) in enumerate(feira):
        barraca_mercado(b, x, 0.03, z, yaw, pano=pano, coisas=coisas, seed=i + 2)
        saque(b, *atras(x, 0.03, z, yaw, 1.5), yaw, 'Market', 0.7)
    for x, z, h, s in ((-39.8, 14.6, 7.2, 3), (-39.4, -14.8, 6.4, 5), (-7.4, 15.0, 5.4, 8)): arvore_cogumelo(b, x, 0, z, h, h * 0.4, s, banco=True)
    for x, z, yaw in ((-18.2, 8.0, 32), (-27.8, 8.0, -32), (-18.2, -8.0, 148), (-27.8, -8.0, 212)): banco_rua(b, x, 0.04, z, yaw, 2.0)
    gato(b, -18.5, 0.52, 8.2, 200, 'ClothGray', 'MushroomCream', True)
    gato(b, -27.4, 0.52, -8.2, 80, 'WoodDark', 'WoodLight')
    for x, z in ((-43, 6), (-43, -6), (-33, 0.0 + 4.2), (-13.6, -4.4), (-14.6, 5.2), (3.4, 9.6), (3.4, -9.6)): poste_lume(b, x, 0, z, 90 if x < -20 else -90, 3.3, 11, 2.0, x in (-43, -33))
    carroca(b, -8.4, 0.03, -14.4, 60, 'barris')
    for x, z, yaw in ((-36.6, 5.6, 30), (-17.0, -14.6, 0)): caixote(b, x, 0.03, z, yaw, 0.8, coisa='FungusCap', aberto=True)
    pontos = [(-20, 6.18, 21.97), (-37, 6.0, 22.04), (-30.03, 6.29, -21.37), (-14, 6.37, -21.42), (-41, 6.33, -21.95), (13.55, 6.8, 9.5), (13.55, 6.8, -9.5), (-11.6, 7.4, 18.4)]
    alto = (fx, 7.4, 0)
    b.k.tube((fx, 3.9, 0), (fx, 7.6, 0), 0.06, 0.04, 6, 'MetalDark')
    for z in (-9.5, 9.5):
        b.d.tube((13.55, t1, z), (13.55, 6.9, z), 0.07, 0.05, 6, 'WoodDark')
        b.solido(13.47, t1, z - 0.08, 13.63, 6.9, z + 0.08)
    for i, p in enumerate(pontos): varal_luzes(b, p, alto, 1.2, 1.9, seed=i + 3, s=1.25)
    bandeirolas(b, (-10.4, 6.0, 18.8), (-3.88, 5.3, 24.58), 0.5)
    return b


def atras(x, y, z, yaw, d):
    a = math.radians(yaw)
    return x - math.sin(a) * d, y, z - math.cos(a) * d


def mirante():
    b = quadra('mirante')
    calcada(b, [(-44, -18.8), (-46, -20), (-66, -25.4), (-66, 25.4), (-46, 20), (-44, 19.4)], 0.028, 'CastleStoneDark', seed=21, chance=0.42, lado=(1.3, 1.0))
    r, cx = 11.0, -66.0
    arco_ = [(cx + math.cos(math.radians(a)) * r, math.sin(math.radians(a)) * r) for a in range(100, 261, 16)]
    calcada(b, arco_ + [(-65.9, -11), (-65.9, 11)], 0.03, 'CastleStoneDark', chance=0)
    praca_aneis(b, cx, 0, 2.6, 10.3, seed=8, chance=0.75)
    talude(b, [(-66, -25.4)] + arco_[::-1] + [(-66, 25.4)], -14.0, 0.0, 2.4, estilo('fundacao', tinta=0.3, relevo=0.4), fechado=False, seed=9)
    borda = [(-65.7, -25.0), (-65.7, -11.2)] + [(cx + math.cos(math.radians(a)) * (r - 0.35), math.sin(math.radians(a)) * (r - 0.35)) for a in range(256, 99, -16)] + [(-65.7, 11.2), (-65.7, 25.0)]
    balaustrada(b, borda, 0.03, passo=0.42)
    canal(b, [(-57, 0), (cx + 2.4, 0)], 0.9)
    estatua(b, cx, 0.03, 0, -90, 2.7, 'lume', h_base=1.4)
    n = 12
    anel = lambda q, v: [(cx + math.sin(math.tau * i / n) * q, v, math.cos(math.tau * i / n) * q) for i in range(n)]
    b.k.rings([anel(2.55, 0.03), anel(2.55, 0.5), anel(2.2, 0.5), anel(2.2, 0.3)], 'CastleStoneLight', (False, False))
    b.a.pol(anel(2.24, 0.38), 'LumeCyan')
    b.casco(anel(2.55, 0) + anel(2.55, 0.5))
    luz(b, cx, 2.0, 0, 'LumeCyan', 12, 2.0, 0.05, 0.7)
    ralo_bacia(b, cx, 0.03)
    for a in (118, 150, 210, 242): poste_lume(b, cx + math.cos(math.radians(a)) * 9.4, 0, math.sin(math.radians(a)) * 9.4, 90, 3.1, 10, 1.8)
    for a in (134, 180, 226):
        x, z = cx + math.cos(math.radians(a)) * 9.3, math.sin(math.radians(a)) * 9.3
        banco_rua(b, x, 0.04, z, math.degrees(math.atan2(-(x - cx), -z)) + 180, 2.0)
    for x, z, h, s in ((-60.2, 15.6, 6.8, 13), (-60.0, -15.0, 7.6, 16)): arvore_cogumelo(b, x, 0, z, h, h * 0.42, s, banco=True, cor='FungusCapDark' if s == 13 else 'FungusCap')
    for z in (-19.0, 19.0): banco_rua(b, -64.6, 0.04, z, 90, 2.0)
    telescopio(b, -74.6, 0.04, 4.0, -100, 12, 1.0)
    saque(b, -63.6, 0.04, -21.8, 90, 'Outdoor', 0.8)
    for z in (-13.4, 13.4): vaso(b, -64.9, 0.03, z, 1.4, 'CastleStone', seed=round(z) + 30)
    b.marca('vista', '', -72, 1.8, 0, -90, 0)
    return b


def alto():
    b = quadra('alto')
    n = 12
    x0 = 38.6
    anel = lambda q, v: [(x0 + math.sin(math.tau * i / n) * q, t2 + v, math.cos(math.tau * i / n) * q) for i in range(n)]
    b.k.rings([anel(1.55, 0.0), anel(1.55, 0.6), anel(1.25, 0.6), anel(1.25, 0.35)], 'CastleStoneLight', (False, False))
    b.a.pol(anel(1.28, 0.46), 'LumeCyan')
    b.casco(anel(1.55, 0) + anel(1.55, 0.6))
    cristais(b, x0, t2 + 0.35, 0, 0.5, 1.7, 7, ('LumeCyan', 'LumeWhite', 'LumeTeal'), 'LumeWhite', seed=3, solido=False)
    canal(b, [(36.75, 0), (36.0, 0)], 1.2, t2, borda=0.28)
    canal(b, [(38.33, -1.93), (38.0, -8), (37.6, -14.6), (36.6, -15.95), (35.8, -15.95)], 0.6, t2)
    bica(b, (x0, t2, 0), (-1, 0), 1.25, 1.85, 0.4, 0.07, 0.3)
    bica(b, (x0, t2, 0), (-0.137, -0.99), 1.25, 1.85, 0.4, 0.07, 0.24)
    c = quadra('caminhos')
    c.k.tijolo(37.0, t2 - 0.1, -10.4, 39.2, t2 + 0.16, -9.0, 'CastleStoneLight', sem='b')
    jardim_capela(b)
    for x, z in ((40.8, 10.5), (40.8, -10.8), (61.5, 15.6), (47.5, 18.5), (58, -9.6)): poste_lume(b, x, t2, z, 90 if z > 0 else -90, 3.1, 10, 1.8)
    calha(b)
    return b


def calha(b):
    y, z = t2 - 0.02, -15.95
    b.k.tijolo(31.2, y - 0.12, z - 0.42, 36.1, y, z + 0.42, 'WoodDark')
    for s in (-1, 1): b.k.tijolo(31.2, y, z + s * 0.42 - 0.06, 36.1, y + 0.36, z + s * 0.42 + 0.06, 'PlankDark')
    b.a.quad((31.2, y + 0.2, z - 0.36), (31.2, y + 0.2, z + 0.36), (36.1, y + 0.2, z + 0.36), (36.1, y + 0.2, z - 0.36), 'LumeCyan')
    b.solido(31.2, y - 0.12, z - 0.45, 36.1, y + 0.3, z + 0.45)
    for x in (32.0, 34.4):
        for s in (-1, 1): b.k.tube((x, t1, z + s * 0.75), (x, y - 0.12, z + s * 0.36), 0.1, None, 5, 'WoodDark', (False, False))
        b.d.tijolo(x - 0.08, y - 0.3, z - 0.6, x + 0.08, y - 0.12, z + 0.6, 'WoodDark')
    queda_lume(b, (31.2, y + 0.2, z), (30.45, y - 0.13, z), 0.56, n=3)
    queda_lume(b, (28.68, t1 + 1.0, z), (28.05, t1 + 0.07, z), 0.56, n=4, seed=3)
    c = quadra('caminhos')
    canal(c, [(33.4, z), (28.4, z), (20.8, z), (20.8, -0.6)], 0.7, t1, tampas=(False, True))
    canal(c, [(27.4, 0), (13.0, 0)], 1.2, t1, borda=0.28, abre=[(0, 1, (27.4 - 21.35) / 14.4, (27.4 - 20.25) / 14.4)])
    bueiro(c, 22.9, 27.7, z, t1, 0.75, 'x')
    bueiro(c, 21.6, 26.4, 0.0, t1, 1.1, 'x')


def bueiro(c, a, e, zc, y, meia, eixo):
    c.k.tijolo(a, y - 0.05, zc - meia, e, y + 0.15, zc + meia, 'CastleStoneLight', sem='b')
    c.solido(a, y - 0.05, zc - meia, e, y + 0.15, zc + meia)
    n = max(2, round((e - a) / 0.9))
    for i in range(n):
        u = a + (e - a) * (i + 0.5) / n
        c.k.quad((u - 0.27, y + 0.153, zc - 0.1), (u - 0.27, y + 0.153, zc + 0.1), (u + 0.27, y + 0.153, zc + 0.1), (u + 0.27, y + 0.153, zc - 0.1), 'Black')
        c.a.quad((u - 0.24, y + 0.158, zc - 0.06), (u - 0.24, y + 0.158, zc + 0.06), (u + 0.24, y + 0.158, zc + 0.06), (u + 0.24, y + 0.158, zc - 0.06), 'LumeCyan')


def ralo_bacia(b, cx, y):
    b.k.tijolo(cx - 2.6, y + 0.3, -0.14, cx - 2.53, y + 0.5, 0.14, 'AgedGoldDark')
    b.k.tube((cx - 2.55, y + 0.4, 0), (cx - 3.0, y + 0.4, 0), 0.085, 0.07, 8, 'AgedGoldDark', (False, False))
    b.k.tube((cx - 3.0, y + 0.4, 0), (cx - 3.06, y + 0.4, 0), 0.1, 0.1, 8, 'AgedGoldDark', (True, True))
    queda_lume(b, (cx - 3.06, y + 0.37, 0), (cx - 3.5, y + 0.03, 0), 0.15, n=4, seed=7)
    m, e, a, h = cx - 3.5, 0.5, 0.34, y + 0.1
    for x0, x1, z0, z1 in ((m - e, m + e, -e, -a), (m - e, m + e, a, e), (m - e, m - a, -a, a), (m + a, m + e, -a, a)):
        b.k.tijolo(x0, y - 0.02, z0, x1, h, z1, 'CastleStoneLight', sem='b')
    b.solido(m - e, y - 0.02, -e, m + e, h, e)
    b.a.quad((m - a, y + 0.022, -a), (m - a, y + 0.022, a), (m + a, y + 0.022, a), (m + a, y + 0.022, -a), 'LumeCyan')
    for i in range(6):
        u = m - a + 2 * a * (i + 0.5) / 6
        b.k.tijolo(u - 0.022, y + 0.045, -a - 0.01, u + 0.022, y + 0.075, a + 0.01, 'MetalDark')
    b.k.tijolo(m - a - 0.01, y + 0.045, -0.022, m + a + 0.01, y + 0.075, 0.022, 'MetalDark')


def bica(b, centro, d, r0, r1, y, y_agua, w):
    d = Vector((d[0], d[1])).normalized()
    x, y0, z = centro
    p, q = (x + d.x * r0, y0 + y, z + d.y * r0), (x + d.x * r1, y0 + y, z + d.y * r1)
    b.k.tube(p, q, 0.06, 0.05, 6, 'AgedGoldDark', (False, True))
    queda_lume(b, (q[0], q[1] - 0.02, q[2]), (x + d.x * (r1 + 0.32), y0 + y_agua, z + d.y * (r1 + 0.32)), w, n=3, seed=7)


def jardim_capela(b):
    rng = random.Random(8)
    for i, (x, z, yaw) in enumerate(((50, -21, 0), (53, -21.4, 6), (56, -21, -5), (59, -21.6, 3), (52, -25.4, -4), (55.4, -25.8, 0), (58.6, -26, 8), (62, -22.6, -6), (61.6, -27, 2))):
        with b.frame(x, t2, z, yaw):
            tipo = i % 3
            b.d.tijolo(-0.42, 0, -0.1, 0.42, 0.95 if tipo else 0.7, 0.1, 'CastleStone', sem='b')
            if tipo == 1: b.d.pol([(-0.42, 0.95, 0.1), (0.42, 0.95, 0.1), (0.0, 1.3, 0.1)], 'CastleStoneLight')
            if tipo == 1: b.d.pol([(0.42, 0.95, -0.1), (-0.42, 0.95, -0.1), (0.0, 1.3, -0.1)], 'CastleStone')
            if tipo == 2: b.d.tijolo(-0.52, 0.95, -0.14, 0.52, 1.1, 0.14, 'CastleStoneLight')
            b.d.tijolo(-0.45, 0, 0.12, 0.45, 0.14, 1.9, 'CastleStoneDark', sem='b')
            emblema_lume(b.d, 0, 0.62, 0.112, 0.2, 'AgedGoldDark')
            b.solido(-0.45, 0, -0.1, 0.45, 0.9, 0.1)
            if rng.random() < 0.6: vela_solta(b, 0.2, 0.14, 0.4, 0.16, 0.05, 'd', 'g')
            if rng.random() < 0.6: cogumelos(b, -0.6, 0, 0.6, 0.3, 4, 0.26, i + 4)
    arvore_cogumelo(b, 66.0, t2, -20.0, 9.4, 4.2, 23, 'FungusCapDark', 'FungusCap', 'LumeViolet', alcance=12)
    arvore_cogumelo(b, 47.6, t2, -27.2, 6.2, 2.5, 25)
    parapeito(b, [(47.6, -18.4), (62.5, -18.4)], t2, 0.7, 0.3, vaos=[(55, -18.4, 2.2)])
    saque(b, 63.8, t2, -25.0, 200, 'Church', 0.9)
    banco_rua(b, 66.5, t2 + 0.02, -13.2, 20, 1.8)
    for i, (x, z) in enumerate(((66, 17.0), (70.2, 11.6), (64.4, 11.2))): cogumelos(b, x, t2, z, 0.7, 6, 0.5, 40 + i)


def enfeites():
    b = quadra('enfeites')
    for x, z, y, yaw in ((-10.4, 57.5, 0, -90), (-19.2, 46.0, 0, 90), (-6.4, 33.2, 0, -90), (-16.0, 34.6, 0, 90), (5.0, 15.6, 0, -90), (5.6, -21.4, 0, -90), (1.9, -31.8, 0, 90), (14.4, -41.6, 0, -90), (9.8, -50.6, 0, 90), (18.6, 47.2, t1, 90), (24.6, 34.4, t1, -90), (15.0, 17.0, t1, 90), (15.0, -12.6, t1, 90), (25.8, 13.4, t1, -90), (28.0, -29.4, t1, 90), (38.4, -37.6, t1, -90), (39.0, 39.6, t1, 180), (-36.0, 37.0, 0, 90), (-47.2, 31.4, 0, 180), (-34.4, -35.2, 0, 90), (-17.4, -42.0, 0, 90), (-47.0, -34.5, 0, 0)): poste_lume(b, x, y, z, yaw, 3.2, 11, 1.9)
    ponte_madeira(b, (0.7, 3.42, 50.5), (4.4, t1, 50.5), 1.5)
    ponte_madeira(b, (3.05, 3.42, 39.5), (4.9, t1, 39.5), 1.5)
    arco_da_candeia(b)
    for p, q, s in (((-9.42, 5.53, 52.6), (-19.0, 5.2, 54.6), 1), ((-7.44, 6.33, 41.5), (-20.32, 6.15, 41.0), 2), ((-3.8, 5.8, 30.65), (-14.54, 5.39, 31.62), 3), ((12.03, 5.63, -34.33), (3.66, 4.33, -37.33), 4), ((15.36, 6.46, -46.97), (6.27, 3.69, -47.34), 5), ((16.03, 9.6, 41.0), (25.42, 9.19, 42.94), 6), ((16.28, 9.38, 50.42), (25.48, 9.19, 49.56), 7), ((-30.0, 6.12, -21.56), (-37.6, 5.84, -22.27), 8)): varal_luzes(b, p, q, 0.8, 1.3, seed=s + 20, s=1.15)
    for p, q, s in (((16.8, 8.37, 34.32), (26.05, 8.61, 27.65), 3), ((-31.95, 5.51, 21.97), (-25.46, 5.39, 23.4), 5), ((-37.55, 6.2, -31.33), (-29.56, 6.26, -31.0), 7), ((25.43, 8.61, 52.12), (16.42, 8.32, 57.4), 9)): varal_roupa(b, p, q, s)
    b.d.tube((-19.0, -0.1, 54.6), (-19.0, 5.3, 54.6), 0.08, 0.055, 6, 'WoodDark')
    b.solido(-19.09, 0, 54.51, -18.91, 5.3, 54.69)
    bandeirolas(b, (-9.72, 6.32, 46.94), (-20.13, 6.3, 42.8), 0.6)
    bandeirolas(b, (13.91, 5.75, -38.96), (5.95, 3.91, -40.05), 0.3)
    poco(b, -39.6, 0, 47.6)
    poco(b, 41.0, t1, 47.4, telha='telha')
    carroca(b, -21.8, 0, 54.6, 200, 'sacos')
    carroca(b, 9.0, 0, -57.6, 30, 'barris', True)
    horta(b, 17.0, 27.4, 4.2, 4.2, 6, 4, t1)
    horta(b, -17.6, -56.0, 5.0, 3.0, 8, 5)
    horta(b, -49.8, 44.2 - 1.4, 3.6, 2.6, 35, 6)
    cerca_vara(b, [(-20.6, -54.0), (-20.6, -58.6), (-14.8, -58.2)], 0.7)
    for x, z, y, h, s in ((-34.6, 41.8, 0, 5.2, 31), (6.4, -20.0, 0, 5.6, 33), (22.4, -26.6, t1, 6.0, 35), (38.4, 48.8, t1, 7.0, 37), (-33.2, -55.0, 0, 6.6, 39), (15.6, 27.0 - 4.6, t1, 4.8, 41), (-54, 34.5, 0, 6.0, 43), (42.6, -50.2, t1, 6.6, 45)): arvore_cogumelo(b, x, y, z, h, h * 0.4, s, ('FungusCap', 'FungusCapDark')[s // 2 % 2], ('FungusCapDark', 'FungusCap')[s // 2 % 2], alcance=8 if s % 4 == 3 else 0)
    rng = random.Random(4)
    for i in range(46):
        x, z = rng.uniform(-60, 74), rng.uniform(-60, 60)
        y = t2 if dentro_de(pol2, x, z) else t1 if dentro_de(pol1, x, z) else 0
        if math.hypot(x, z) > 64 and x < 40 or perto_de_algo(x, z, 1.4): continue
        if i % 3: cogumelos(b, x, y, z, 0.5, rng.randint(3, 6), rng.uniform(0.25, 0.55), i, ('FungusCap', 'MushroomCream', 'FungusCapDark')[i % 3])
        else: capim(b, x, y, z, 0.8, 9, i, 0.4)
    for x, z, y, yaw in ((-7.0, 45.0, 0, 0), (-3.4, 34.0, 0, 0), (12.6, -39.8, 0, 0), (-30.6, 18.6, 0, 0), (-32.0, -20.6, 0, 0), (26.4, 40.0, t1, 0), (26.6, 29.4, t1, 0), (16.8, 45.6, t1, 0), (39.6, 5.6, t2, 0), (39.6, -5.6, t2, 0)): vaso(b, x, y, z, 1.1, ('RoofTileDark', 'CastleRoof', 'CastleStone')[round(abs(x)) % 3], seed=round(x * 3 + z))
    for x, z, yaw in ((-11.5, 60.6, 30), (-20.4, 60.0, 100)): barril(b, x, 0, z, yaw, camada='d')
    for x, z, yaw in ((20.6, -56.6, 10), (21.5, -56.2, 40), (-10.2, -46.5, 15)): caixote(b, x, 0, z, yaw, 0.85)
    for x, z, y, yaw, tag in ((-23.0, 57.0, 0, 200, 'Farm'), (17.6, 23.6, t1, 120, 'Outdoor'), (40.0, 51.0, t1, 200, 'Outdoor'), (-37.0, 45.2, 0, 90, 'Outdoor'), (23.0, -54.0, 0, 0, 'Outdoor'), (-31.0, -57.8, 0, 30, 'Outdoor'), (34.0, -49.0, t1, 60, 'Outdoor')): saque(b, x, y, z, yaw, tag, 0.9)
    caixa(b, -28.0, 0, 57.4, 150, 'vila')
    caixa(b, 35.6, t1, -52.0, 20, 'vila')
    caixa(b, 50.6, t1, 39.8, -120, 'vila')
    return b


def arco_da_candeia(b):
    a, c = Vector((11.4, 20.0)), Vector((-9.6, 20.2))
    n = 12
    alt = lambda t: t1 + (5.3 - t1) * t + 1.1 * math.sin(math.pi * t) * 0.8
    w = 1.35
    d = (c - a).normalized()
    s = Vector((d.y, -d.x))
    L = (c - a).length
    baixo = lambda t: alt(t) - 0.55 - (2.6 * (abs(t * 2 - 1.12)) ** 3.2 if t < 0.92 else 3.0)
    for i in range(n):
        u0, u1 = i / n, (i + 1) / n
        p, q = a + d * L * u0, a + d * L * u1
        ya, yc, ba, bc = alt(u0), alt(u1), baixo(u0), baixo(u1)
        b.k.quad((p.x + s.x * w, ya, p.y + s.y * w), (p.x - s.x * w, ya, p.y - s.y * w), (q.x - s.x * w, yc, q.y - s.y * w), (q.x + s.x * w, yc, q.y + s.y * w), 'CastleStoneDark')
        b.k.quad((p.x - s.x * w, ba, p.y - s.y * w), (p.x + s.x * w, ba, p.y + s.y * w), (q.x + s.x * w, bc, q.y + s.y * w), (q.x - s.x * w, bc, q.y - s.y * w), 'CastleStoneDark')
        for k in (1, -1):
            f = [(p.x + s.x * w * k, ba, p.y + s.y * w * k), (q.x + s.x * w * k, bc, q.y + s.y * w * k), (q.x + s.x * w * k, yc, q.y + s.y * w * k), (p.x + s.x * w * k, ya, p.y + s.y * w * k)]
            f = f if k > 0 else f[::-1]
            b.k.quad(*f[::-1], 'CastleStone')
            reveste(b, [Vector(v) for v in f[::-1]] if k > 0 else [Vector(f[3 - j]) for j in range(4)], estilo('castelo', fiada=0.5, pedra=(0.5, 1.1), relevo=0.4), random.Random(i * 2 + k), i)
            g = [(p.x + s.x * (w - 0.14) * k, p.y + s.y * (w - 0.14) * k), (q.x + s.x * (w - 0.14) * k, q.y + s.y * (w - 0.14) * k)]
            o = s * 0.15 * k
            topo = [(g[0][0] - o.x, ya + 1.0, g[0][1] - o.y), (g[1][0] - o.x, yc + 1.0, g[1][1] - o.y), (g[1][0] + o.x, yc + 1.0, g[1][1] + o.y), (g[0][0] + o.x, ya + 1.0, g[0][1] + o.y)]
            b.k.quad(*(topo if k > 0 else topo[::-1]), 'CastleStoneLight')
            for lado in (-1, 1):
                r = [(g[0][0] + o.x * lado, ya, g[0][1] + o.y * lado), (g[1][0] + o.x * lado, yc, g[1][1] + o.y * lado), (g[1][0] + o.x * lado, yc + 1.0, g[1][1] + o.y * lado), (g[0][0] + o.x * lado, ya + 1.0, g[0][1] + o.y * lado)]
                b.k.quad(*(r[::-1] if lado * k > 0 else r), 'CastleStone')
            b.casco([(x + o.x * lado, y, z + o.y * lado) for lado in (-1, 1) for (x, z), y0 in ((g[0], ya), (g[1], yc)) for y in (y0, y0 + 1.0)])
        b.casco([(v.x + s.x * w * k, y, v.y + s.y * w * k) for k in (-1, 1) for v, yy in ((p, ya), (q, yc)) for y in (yy, yy - 0.5)])
    x, z = -12.0, 20.3
    torre(b, x, z, 2.7, 0.0, 9.4, 0.6, 8, furos=[dict(furo(0, 0, 1.3, 0.05, 2.45, 'porta', folha=True), ang=180), dict(furo(0, 0, 1.4, 5.3, 7.6, 'vao'), ang=90), dict(furo(0, 0, 0.9, 5.9, 7.3, 'janela', vidro_dentro='DeepBlue'), ang=180), dict(furo(0, 0, 0.9, 5.9, 7.3, 'janela', vidro_dentro='DeepBlue'), ang=0), dict(furo(0, 0, 0.24, 2.4, 3.6, 'seteira'), ang=45)], topo='cone', pe=dict(alto=1.4, sai=0.5, fundo=0.5), frisos=(5.1,), telhado_=telhas['ardosia'], h_telhado=6.0, bandeira='CastleBanner', seed=88)
    piso_redondo(b, x, z, 2.15, 0.05, 0.3, 'CastleStoneDark', 16)
    escada_torre(b, x, z, 2.08, [0.05, 5.3], sentido=1, porta=[180, 90])
    lanterna_miolo(b, x, z, 180)
    caixa(b, *ponto3(x, 5.3, z, 330, 1.3), 150, 'vila')
    lanterna_dentro(b, x, 7.6, z, alcance=6, forca=1.4, haste=0.9)
    m = a + d * L * 0.5
    ym = alt(0.5)
    for k in (-1, 1):
        with b.frame(m.x + s.x * w * k, ym - 0.75, m.y + s.y * w * k, 0 if k > 0 else 180): escudo(b, 0, 0.35, 0.03, 0, 0.8)
        lanterna(b, m.x + s.x * (w + 0.008) * k + d.x * 2.4, ym - 0.9, m.y + s.y * (w + 0.008) * k + d.y * 2.4, 0 if s.y * k > 0 else 180, 'parede', alcance=9, forca=1.7)


def perto_de_algo(x, z, folga):
    for nome, cx, cz, yaw, y, v in casas_vila:
        d = casas[nome]
        a = math.radians(yaw)
        dx, dz = x - cx, z - cz
        lx, lz = dx * math.cos(a) - dz * math.sin(a), dx * math.sin(a) + dz * math.cos(a)
        if abs(lx) < d['w'] + folga and abs(lz) < d['d'] + folga: return True
    for linha, w in ((rua_principal, 3.6), (rua_cima, 2.6)):
        for p, q in zip(linha, linha[1:]):
            p, q = Vector(p), Vector(q)
            t = max(0, min(1, (Vector((x, z)) - p).dot(q - p) / (q - p).length_squared))
            if (p.lerp(q, t) - Vector((x, z))).length < w + folga * 0.5: return True
    if -66 < x < 13 and -19 < z < 19: return True
    if 12 < x < 28 and abs(z) < 1.6 or 19.6 < x < 22 and -17 < z < 0 or 20 < x < 34 and -17.2 < z < -14.7: return True
    if 26 < x < 48 and abs(z) < 10: return True
    for linha in (frente1, frente2):
        for p, q in zip(linha, linha[1:]):
            p, q = Vector(p), Vector(q)
            t = max(0, min(1, (Vector((x, z)) - p).dot(q - p) / (q - p).length_squared))
            if (p.lerp(q, t) - Vector((x, z))).length < 1.6: return True
    return False


def ruas():
    c = quadra('caminhos')
    rua(c, rua_principal, 6.6, 0.04, seed=3, pedra_=(0.62, 0.5))
    rua(c, [(-28.6, 20), (-28.8, 32), (-32, 38), (-38, 42)], 3.6, 0.034, seed=11)
    rua(c, [(-34.2, -20), (-34, -32), (-36, -40)], 3.6, 0.034, seed=12)
    rua(c, [(4.8, -31.5), (-8, -33.6), (-12, -39), (-13, -48)], 3.2, 0.034, seed=13)
    pedras_soltas(c, [(-26, 42), (-18.4, 42), (-19, 60), (-27, 58)], 0.022, 0.3, [], 5, 1.4, ('Mud', 'Mud', 'Soil', 'CavernRock'))
    return c


def nome_peca(nome, v): return nome + ('_' + 'abc'[v] if v else '')


def pecas_vila(desenha=False, so=None):
    b = quadra('enfeites')
    for i, (nome, x, z, yaw, y, v) in enumerate(casas_vila):
        if nome not in casas or so and nome not in so: continue
        if not desenha and nome != 'vila_moinho':
            b.marca('peca', nome_peca(nome, v), x, y, z, yaw)
            if nome == 'vila_loja': b.marca('vendedor', '', *local(x, y + banca_loja[1], z, yaw, banca_loja[0], banca_loja[2]), yaw)
            continue
        c = quadra('moinho' if nome == 'vila_moinho' else 'c%02d' % i)
        with c.frame(x, y, z, yaw): casas[nome]['f'](c, v)
    for nome, x, z, yaw, y, v in casas_vila:
        if nome in casas: b.marca('marca', 'CastleRoof' if not nome.startswith('estab') else 'DryBush', x, y, z, yaw, casas[nome]['w'] * 1.8, 0, casas[nome]['d'] * 1.7)


def local(x, y, z, yaw, lx, lz):
    a = math.radians(yaw)
    return x + lx * math.cos(a) + lz * math.sin(a), y, z - lx * math.sin(a) + lz * math.cos(a)


def monta_vila():
    ruas()
    terracos()
    muralha()
    praca()
    mirante()
    alto()
    enfeites()
    adros()
    cabos()
    sons_vila()


def adros():
    b = bloco('adros')
    for lado, seed in ((0, 1), (180, 2)):
        with b.frame(0, 0, 0, lado):
            rua(b, [(0, 69.2), (0, 75.6)], 6.4, 0.03, seed=seed + 20, pedra_=(0.8, 0.6))
            for s in (-1, 1):
                parapeito(b, [(s * 10.2, 71.4), (s * 12.6, 76.4), (s * 12.0, 81.0)][::1 if s > 0 else -1], 0, 0.95, 0.4, pilares=3.2)
                poste_lume(b, s * 5.6, 0, 74.4, 180 if s < 0 else 0, 3.3, 12, 2.0)
                poste_lume(b, s * 10.4, 0, 80.6, 180 if s < 0 else 0, 3.0, 10, 1.8)
                pedras(b, s * 14.6, 0, 74.0 + s * 1.4, 1.5, 5, 0.8, seed + s + 4, camada='k')
                capim(b, s * 13.4, 0, 79.4, 1.3, 14, seed + s + 9, 0.5)
            arvore_cogumelo(b, 16.4 if lado else -16.8, -0.2, 78.6, 6.8, 2.9, seed + 40, 'FungusCapDark', 'FungusCap', alcance=9)
            arvore_cogumelo(b, -15.0 if lado else 15.4, -0.2, 82.0, 4.6, 2.1, seed + 43)
            carroca(b, 9.0 if lado else -9.2, 0, 77.2, 150 if lado else 205, 'sacos' if lado else 'barris')
            for x, h in ((7.2, 1.0), (9.8, 1.0)): b.k.tube((-x if lado else x, 0, 72.6), (-x if lado else x, h, 72.6), 0.08, 0.07, 6, 'WoodDark')
            xs = sorted((-7.2, -9.8) if lado else (7.2, 9.8))
            b.k.tube((xs[0] - 0.3, 0.92, 72.6), (xs[1] + 0.3, 0.92, 72.6), 0.06, None, 6, 'WoodLight')
            b.solido(xs[0] - 0.2, 0, 72.5, xs[1] + 0.2, 1.0, 72.7)
            tina(b, (xs[0] + xs[1]) / 2, 0, 73.5, 0.5, 0.5, 'LumeTeal', True, 'd')
            banco_rua(b, -7.4 if lado else -7.0, 0, 79.8, 90, 1.8)
            b.marca('peca', 'vila_placa', -7.6 if lado else 7.6, 0, 78.4, -14 if lado else 14, 0)


def cabos():
    b = quadra('cabos')
    postes = [(-32.6, -38.4, 0, 40), (-31.4, -20.2, 0, 10), (-24.6, -9.4, 0, 60)]
    ramal = [(-3.6, -19.8, 0, 80), (14.2, -16.8, t1, 85), (26.2, -11.6, t1, 70), (37.6, -11.8, t2, 85), (43.6, -11.8, t2, 45)]
    pontos = {}
    for x, z, y, yaw in postes + ramal:
        poste_cabo(b, x, y, z, 5.6, yaw)
        pontos[x, z] = Vector((x, y + 5.45, z))
        if any(abs(x - q[1]) < casas[q[0]]['w'] and abs(z - q[2]) < casas[q[0]]['d'] for q in casas_vila): print('AVISO poste dentro de casa', x, z)
    seq = [Vector((-37.4, 3.6, -41.4))] + [pontos[p[0], p[1]] for p in postes]
    for p, q in zip(seq, seq[1:]):
        for d in (-0.3, 0.3): cabo_aereo(b, p + Vector((d, 0, 0)), q + Vector((d, 0, 0)), 0.5)
    seq = [pontos[postes[1][0], postes[1][1]]] + [pontos[p[0], p[1]] for p in ramal] + [Vector((49.4, t2 + 4.6, -4.7))]
    for p, q in zip(seq, seq[1:]): cabo_aereo(b, p, q, 0.6)
    cabo(b, [(-24.6, 0.04, -9.4), (-22.0, 0.04, -6.6), (-19.4, 0.04, -5.2)], 0.035, camada='d', seed=3)
    sensor(b, -19.0, 0, -5.0, 40)
    sensor(b, -10.2, 0, -5.4, -40)
    cabo(b, [(-19.0, 0.04, -5.0), (-14.6, 0.04, -6.6), (-10.2, 0.04, -5.4)], 0.03, camada='d', seed=5)
    caixa_mer(b, -21.0, 0, -7.6, 30)
    sensor(b, 46.2, t2, -6.8, 60)
    caixa_mer(b, 45.0, t2, -8.4, 15, 0.7, 0.45, 0.5, 'LabTeal')
    refletor(b, 44.0, t2, -7.0, 62, 2.0, alcance=12, forca=1.6)
    saque(b, -22.0, 0, -8.6, 0, 'Office', 0.8)


def sons_vila():
    b = quadra('sons')
    som(b, -14.0, 1.2, 0.0, 'Waterfall', 24, 0.3)
    som(b, 9.4, 2.4, 0.0, 'Waterfall', 18, 0.22)
    som(b, 31.8, t1 + 3.0, -14.6, 'Waterfall', 18, 0.3)
    som(b, 54.0, t2 + 21.6, 0.0, 'CrystalHum', 40, 0.3)


def ver(olho, alvo_):
    m = at(0, 0, 0, giro)
    return tuple(m @ Vector(olho)), tuple(m @ Vector(alvo_))


vistas_vila = {
    'cima': ('claro', (0, 175, -8), (0, 0, 0), 24), 'cima2': ('dia', (-95, 78, 60), (-4, 2, 0), 24), 'lago': ('noite', (-150, 26, 30), (0, 10, 0), 30), 'portao': ('dia', (-20, 1.7, 92), (-14, 6, 60), 20),
    'rua': ('noite', (-13.6, 1.75, 46), (-4, 5, 18), 18), 'praca': ('dia', (-42, 1.75, -9), (0, 7, 4), 17), 'praca_noite': ('noite', (-38, 2.2, 12), (6, 7, -4), 17), 'escadaria': ('dia', (-8, 1.75, 0.6), (40, 16, 0), 20),
    'cima_rua': ('noite', (21.4, 5.75, 57), (24, 7, 20), 18), 'alto': ('dia', (38, 10.7, 12), (56, 16, -2), 16), 'da_capela': ('dia', (37.4, 10.8, 5.6), (-60, -6, -4), 20), 'mirante': ('dia', (-52, 1.75, 6), (-80, 3, -4), 18), 'norte': ('noite', (12, 1.75, -52), (4, 4, -22), 18), 'moinho': ('dia', (22, 5.75, -9), (31, 6, -18), 18), 'torre': ('noite', (54 - 13, 33, 6), (-30, 4, 10), 18), 'adro': ('noite', (-23.6, 1.75, 89), (-14, 4.4, 66), 18), 'adro_norte': ('dia', (24, 1.75, -89), (14, 4.4, -66), 18), 'cabos': ('dia', (-36, 1.75, -14), (-10, 5, -12), 18)}


def confere_vila():
    import ABISMO_anda
    a, vistos, ruins = ABISMO_anda.confere((0.0, 0.0, 82.0), terreno=92.0)
    ABISMO_anda.desenha_mapa(vistos, 'anda_vila.png')
    return a, vistos, ruins


if __name__ == '__main__':
    pedidos = [a for a in args() if a in vistas_vila] or list(vistas_vila)
    comeca()
    monta_vila()
    foto_ = 'foto' in args()
    for q in blocos.values(): print('TRI', q.nome, {t: sum(len(f.verts) - 2 for f in k.bm.faces) for t, k in q.kits.items()}, q.triangulos())
    print('SHELL', sum(q.triangulos() for q in blocos.values()), 'solidos', len(Kit.solids))
    pecas_vila(foto_)
    if 'anda' in args(): confere_vila()
    fecha('vila', exporta=not foto_)
    if foto_:
        acende_materiais()
        chao_foto(0.0, 86, 'CavernRock')
        for i, nome in enumerate(pedidos):
            tipo, olho, alvo_, lente = vistas_vila[nome]
            olho, alvo_ = ver(olho, alvo_)
            clima(tipo, perto=olho, limite=70, sol=(58, 300), nevoa=0.0022 if nome != 'cima' else 0)
            foto('vila/' + nome, olho, alvo_, lente, (1280, 720))
