from LUGAR_ilha_luzia_igreja import *
from LUGAR_porto_civico import chamas
from OFICINA_acervo_cidade_civico import leve
from LUGAR_ilha_luzia_casas import casas, ponte_mundo

levesLuzia = {'lz_santinho': 0.42, 'lz_santo_grande': 0.6, 'lz_vasos': 0.42, 'lz_paes': 0.5, 'lz_oratorio': 0.55, 'lz_renda': 0.7, 'lz_altar_lateral': 0.7, 'lz_bancada_santeiro': 0.7}
pedrasRua = ('StoneBlock', 'StoneBlockDark', 'StoneDust', 'RockMid', 'CastleStoneDark')
arvore = (centro[0] + 0.6, centro[1] - 1.2)
lages = ('CastleStoneLight', 'CastleStone', 'StoneDust')


def lugar(x, z, nome='rua'): return bloco('%s_%d_%d' % (nome, round(x / 20), round(z / 20)))


def alturas(o, terra):
    n, passo = 64.0, 0.5
    e = np.arange(-n, n + 0.01, passo)
    X, Z = np.meshgrid(e, e, indexing='ij')
    grade = terra.altura(X, Z)
    fino = 0.125
    ef = np.arange(-n, n + 0.01, fino)
    XF, ZF = np.meshgrid(ef, ef, indexing='ij')
    pisos_ = superficie(XF, ZF)
    fim = len(ef) - 1

    def solo(x, z):
        i, j = min(max(x + n, 0) / passo, len(e) - 1.001), min(max(z + n, 0) / passo, len(e) - 1.001)
        a, b = int(i), int(j)
        u, v = i - a, j - b
        return float(grade[a, b] * (1 - u) * (1 - v) + grade[a + 1, b] * u * (1 - v) + grade[a, b + 1] * (1 - u) * v + grade[a + 1, b + 1] * u * v)

    def chao(x, z):
        y = float(pisos_[min(max(round((x + n) / fino), 0), fim), min(max(round((z + n) / fino), 0), fim)])
        return solo(x, z) if y != y else y
    return solo, chao


def laje_solta(b, pts, sobe_=0.0, cor='CastleStone', saia=0.0, camada='k', corSaia=None):
    k = getattr(b, camada)
    p = [(x, y + sobe_, z) for x, y, z in pts]
    if sum(p[i - 1][0] * p[i][2] - p[i][0] * p[i - 1][2] for i in range(len(p))) > 0: p = p[::-1]
    k.pol(p, cor)
    if saia:
        for a, c in zip(p, p[1:] + p[:1]): k.quad((a[0], a[1] - saia, a[2]), a, c, (c[0], c[1] - saia, c[2]), corSaia or cor)


def rua(o):
    def faz():
        rng = random.Random(7)
        n = round(total / 0.62)
        na_praca = lambda x, z: quadraPraca[0] < x < quadraPraca[1] and quadraPraca[2] < z < quadraPraca[3] - 0.25
        for i in range(n):
            s0, s1 = total * i / n, total * (i + 1) / n
            p = lambda s, d, h=0.0: (lambda q: (q[0], float(sobe(s)) + h, q[1]))(ponto(s, d))
            meio = ponto((s0 + s1) / 2)
            b = lugar(*meio[:2])
            if not na_praca(*meio[:2]) or meio[1] > quadraPraca[3] - 1.4: b.k.pol([p(s0, meiaRua), p(s0, -meiaRua), p(s1, -meiaRua), p(s1, meiaRua)], 'StoneBlockDark')
            u = -meiaRua + rng.uniform(0, 0.2)
            while u < meiaRua - 0.15:
                w = min(rng.uniform(0.42, 0.85), meiaRua - 0.03 - u)
                if abs(u + w / 2) < 0.3 + w / 2: w = max(w, 0.7) if u < -0.05 else w
                a, c = p(s0 + 0.03, u + 0.03), p(s1 - 0.03, u + w - 0.03)
                if w > 0.2 and rng.random() > 0.05 and not na_praca(*ponto((s0 + s1) / 2, u + w / 2)[:2]):
                    h, cor = rng.uniform(0.018, 0.04), rng.choice(pedrasRua) if abs(u + w / 2) > 0.45 else 'CastleStoneLight'
                    q = [p(s0 + 0.03, u + 0.03, h), p(s0 + 0.03, u + w - 0.03, h), p(s1 - 0.03, u + w - 0.03, h), p(s1 - 0.03, u + 0.03, h)]
                    laje_solta(b, q, 0.0, cor, 0.06, 'd')
                u += w
            for d0, d1 in ((-meiaCalcada - 0.07, -meiaRua), (meiaRua, meiaCalcada + 0.07)):
                if na_praca(*ponto((s0 + s1) / 2, (d0 + d1) / 2)[:2]): continue
                laje_solta(b, [p(s0, d0, sobeCalcada), p(s0, d1, sobeCalcada), p(s1, d1, sobeCalcada), p(s1, d0, sobeCalcada)], 0.0, lages[(i // 2) % 3], 0.5, 'k', 'CastleStone')
        m = round(total / 1.6)
        for i in range(m):
            s0, s1 = total * i / m - 0.02, total * (i + 1) / m + 0.02
            for d0, d1, h in ((-meiaRua, meiaRua, 0.0), (-meiaCalcada, -meiaRua, sobeCalcada), (meiaRua, meiaCalcada, sobeCalcada)):
                pts = []
                for s in (max(0, s0), min(total, s1)):
                    for d in (d0, d1):
                        x, z, _ = ponto(s, d)
                        y = float(sobe(s)) + h
                        pts += [(x, y, z), (x, y - 1.4, z)]
                lugar(*ponto((s0 + s1) / 2 if i else 0.5)[:2]).casco(pts)
    o.depois.append(faz)


def corta_casa(pts, q, folga=0.0):
    a = math.radians(q.yaw)
    lado = [(x - q.x) * math.cos(a) - (z - q.z) * math.sin(a) - q.w / 2 - folga for x, _, z in pts]
    saida = []
    for i in range(len(pts)):
        p, r, d, e = pts[i - 1], pts[i], lado[i - 1], lado[i]
        if (d < 0) != (e < 0): saida.append(tuple(m + (n - m) * d / (d - e) for m, n in zip(p, r)))
        if e >= 0: saida.append(r)
    return saida


def pracinha(o):
    def faz():
        poe = lambda b, pts, cor: laje_solta(b, corta_casa(pts, lotes['farmacia']), 0.0, cor) if len(corta_casa(pts, lotes['farmacia'])) > 2 else None
        casco_ = lambda b, pts: b.casco([(x, y - q, z) for x, y, z in corta_casa(pts, lotes['farmacia']) for q in (0, 1.5)]) if len(corta_casa(pts, lotes['farmacia'])) > 2 else None
        b, n = lugar(*centro), 20
        r0, r1 = 2.6, raioCurva - meiaCalcada
        em = lambda a, r: (lambda x, z: (x, float(superficie(np.array([x]), np.array([z]), 0, False)[0]), z))(centro[0] + math.cos(a) * r, centro[1] + math.sin(a) * r)
        for i in range(n):
            a, c = math.tau * i / n, math.tau * (i + 1) / n
            lados = [(centro[0], yPatio, centro[1]), em(a, r0), em(c, r0)]
            lados = [(x, yPatio, z) for x, _, z in lados]
            poe(b, lados, lages[i % 3])
            fora_ = [lados[1], (lambda q: (q[0], q[1] if not math.isnan(q[1]) else yPatio, q[2]))(em(a, r1 - 0.02)), (lambda q: (q[0], q[1] if not math.isnan(q[1]) else yPatio, q[2]))(em(c, r1 - 0.02)), lados[2]]
            poe(b, fora_[:3], lages[(i + 1) % 3])
            poe(b, [fora_[0], fora_[2], fora_[3]], lages[(i + 1) % 3])
            f, g = fora_[1:3]
            if len(corta_casa([f, g], lotes['farmacia'])) == 2: b.k.quad((f[0], f[1] - 1.6, f[2]), f, g, (g[0], g[1] - 1.6, g[2]), 'CastleStone')
            casco_(b, lados)
            casco_(b, fora_)
        for i in range(10):
            a, c = math.tau * i / 10, math.tau * (i + 1) / 10
            q = lambda t, r, h: (arvore[0] + math.cos(t) * r, yPatio + h, arvore[1] + math.sin(t) * r)
            b.k.quad(q(a, 1.25, 0.46), q(c, 1.25, 0.46), q(c, 0.8, 0.46), q(a, 0.8, 0.46), 'CastleStoneLight')
            b.k.quad(q(a, 1.25, 0.46), q(a, 1.25, -0.1), q(c, 1.25, -0.1), q(c, 1.25, 0.46), 'PlasterWhite')
            b.k.quad(q(c, 0.8, 0.46), q(c, 0.8, 0.3), q(a, 0.8, 0.3), q(a, 0.8, 0.46), 'CastleStoneLight')
        b.k.pol([(arvore[0] + math.cos(-math.tau * i / 10) * 0.82, yPatio + 0.34, arvore[1] + math.sin(-math.tau * i / 10) * 0.82) for i in range(10)], 'Dirt')
        b.casco([(arvore[0] + math.cos(math.tau * i / 10) * 1.2, yPatio + h, arvore[1] + math.sin(math.tau * i / 10) * 1.2) for i in range(10) for h in (-0.2, 0.46)])
    o.depois.append(faz)
    mangueira(o, arvore[0], yPatio, arvore[1], 7.4, 2.5, 5)


def praca_baixa(o):
    def faz():
        x0, x1, z0, z1 = quadraPraca
        nx, nz, cor = 27, 20, lambda i, j: (i // 4 + j // 4) % 2
        for j in range(nz):
            d, e, i = z0 + (z1 - z0) * j / nz, z0 + (z1 - z0) * (j + 1) / nz, 0
            while i < nx:
                k = i
                while k < nx and cor(k, j) == cor(i, j) and not casa_em(x0 + (x1 - x0) * (k + 0.5) / nx, (d + e) / 2): k += 1
                if k > i:
                    a, c = x0 + (x1 - x0) * i / nx, x0 + (x1 - x0) * k / nx
                    b = lugar((a + c) / 2, (d + e) / 2)
                    laje_solta(b, [(a, praca, d), (a, praca, e), (c, praca, e), (c, praca, d)], 0.0, lages[cor(i, j)])
                    b.solido(a, praca - 1.6, d, c, praca, e)
                i = max(k, i + 1)
        b = lugar(x0, z0)
        for p, q in (((x0, z0), (x0, z1)), ((x0, z1), (x1, z1)), ((x1, z1), (x1, z0)), ((x1, z0), (x0, z0))):
            for i in range(24):
                u, v = [(p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t) for t in (i / 24, (i + 1) / 24)]
                if not casa_em((u[0] + v[0]) / 2, (u[1] + v[1]) / 2): b.k.quad((u[0], praca - 1.6, u[1]), (u[0], praca, u[1]), (v[0], praca, v[1]), (v[0], praca - 1.6, v[1]), 'CastleStone')
    o.depois.append(faz)


def patio_porta(o):
    def faz():
        for nome, u0, u1, v0, v1 in patios:
            q = lotes[nome]
            b, y = lugar(q.x, q.z, 'beco'), q.y - desce
            p = [(lambda k: (k[0], y, k[1]))(q.mundo(u, v)) for u, v in ((u0, v0), (u0, v1), (u1, v1), (u1, v0))]
            laje_solta(b, p, 0.0, 'CastleStone', 1.4, 'k', 'CastleStoneDark')
            b.casco([(x, y - h, z) for x, y, z in p for h in (0.0, 1.4)])
            meio = sum((Vector(k) for k in p), Vector()) / 4
            for a, c in zip(p, p[1:] + p[:1]):
                fora_ = (Vector(a) + Vector(c)) / 2 - meio
                fim = fora_.normalized() * 1.5
                if not any(casa_em(k[0] + fim.x * t, k[2] + fim.z * t) for k in (a, c) for t in (0.3, 1.0)): ombro(b, a, c, (fora_.x, fora_.z))
        q, n = lotes['coronel'], 26
        for i in range(n):
            cantos_ = []
            for u in (-q.w / 2 + q.w * i / n, -q.w / 2 + q.w * (i + 1) / n):
                v = next((t * 0.05 for t in range(120) if float(perto(*[np.array([k]) for k in q.mundo(u, t * 0.05)])[0][0]) < meiaCalcada), 0.0)
                for w in (0.0, v):
                    x, z = q.mundo(u, w)
                    cantos_.append((x, float(sobe(perto(np.array([x]), np.array([z]))[1][0])) + sobeCalcada, z))
            a, c, d, e = cantos_
            if math.dist(a, c) < 0.03 and math.dist(d, e) < 0.03: continue
            b = lugar(q.x, q.z)
            laje_solta(b, [a, c, e], 0.0, lages[i % 3])
            laje_solta(b, [a, e, d], 0.0, lages[i % 3])
            b.casco([(x, y - h, z) for x, y, z in cantos_ for h in (0.0, 1.4)])
    o.depois.append(faz)


def casa_em(x, z): return any(bool(q.dentro(np.array([x]), np.array([z]), 0.1, q.d + q.quintal)[0]) for q in lotes.values())


def ombro(b, p, q, fora, larg=1.5, desce_=1.05):
    v = [Vector(p), Vector(q)]
    f = Vector((fora[0], 0, fora[1])).normalized() * larg
    baixo = [k + f - Vector((0, desce_, 0)) for k in v]
    pts = [v[0] - Vector((0, 0.05, 0)), v[1] - Vector((0, 0.05, 0)), baixo[1], baixo[0]]
    n = (pts[1] - pts[0]).cross(pts[2] - pts[0])
    b.k.quad(*[tuple(k) for k in (pts if n.y > 0 else pts[::-1])], 'GrassMid')
    b.casco([k for k in pts] + [k - Vector((0, 0.9, 0)) for k in pts])


def beco(o, q):
    def faz():
        rng, w = random.Random(round(q['pts'][0][0] * 10)), q['w'] / 2
        pts = [Vector(p) for p in q['pts']]
        lado = []
        for i in range(len(pts)):
            ds = [Vector((d.z, 0, -d.x)).normalized() for d in (pts[min(i + 1, len(pts) - 1)] - pts[max(i, 0) if i + 1 < len(pts) else i - 1], pts[i] - pts[i - 1] if i else pts[1] - pts[0])]
            m = (ds[0] + ds[1]).normalized()
            lado.append(m / max(0.6, m.dot(ds[0])) * w)
        for (p, l), (r, g) in zip(zip(pts, lado), zip(pts[1:], lado[1:])):
            L = math.hypot(r.x - p.x, r.z - p.z)
            degraus_ = abs(r.y - p.y) / L > 0.19
            n = max(1, math.ceil(abs(r.y - p.y) / 0.18)) if degraus_ else max(1, round(L / 1.1))
            for i in range(n):
                t0, t1 = i / n, (i + 1) / n
                a, c, la, lc = p.lerp(r, t0), p.lerp(r, t1), l.lerp(g, t0), l.lerp(g, t1)
                y0, y1 = (a.y, a.y) if degraus_ and r.y < p.y else (a.y, c.y)
                b = lugar(a.x, a.z, 'beco')
                q4 = [(a.x - la.x, y0, a.z - la.z), (a.x + la.x, y0, a.z + la.z), (c.x + lc.x, y1, c.z + lc.z), (c.x - lc.x, y1, c.z - lc.z)]
                laje_solta(b, q4, 0.0, rng.choice(lages) if degraus_ else rng.choice(('StoneBlock', 'CastleStone', 'StoneDust')), 1.5 if degraus_ else 0.7, 'k', 'CastleStone')
            n = max(1, round(L / 1.3))
            for i in range(n):
                a, c, la, lc = p.lerp(r, i / n), p.lerp(r, (i + 1) / n), l.lerp(g, i / n), l.lerp(g, (i + 1) / n)
                for s in (-1, 1):
                    longe = [k + e * s * (1 + 1.5 / w) for k, e in ((a, la), (c, lc))] + [k + e * s * (1 + 0.6 / w) for k, e in ((a, la), (c, lc))]
                    if not any(casa_em(k.x, k.z) for k in longe): ombro(lugar(a.x, a.z, 'beco'), a + la * s, c + lc * s, ((la + lc) * s)[::2])
            m = max(1, round(L / 3.0))
            for i in range(m):
                a, c, la, lc = p.lerp(r, i / m), p.lerp(r, (i + 1) / m), l.lerp(g, i / m), l.lerp(g, (i + 1) / m)
                lugar(a.x, a.z, 'beco').casco([(v.x + s * e.x, v.y - h, v.z + s * e.z) for v, e in ((a, la), (c, lc)) for s in (-1, 1) for h in (0.0, 1.3)])
    o.depois.append(faz)


def ponte(o):
    x, z = ponte_mundo()
    a = lotes['acoteia'].yaw

    def faz():
        b = bloco('ponte')
        cs, sn = math.cos(math.radians(a)), math.sin(math.radians(a))
        e, d = (x - 0.95 * cs + 0.1 * sn, z + 0.95 * sn + 0.1 * cs), (x + 0.95 * cs + 0.1 * sn, z - 0.95 * sn + 0.1 * cs)
        if e[0] > d[0]: e, d = d, e
        p, q = (x - 1.15, 1.1), (x + 1.15, 1.1)
        n = 14
        y = largo + 0.045
        for i in range(n):
            t0, t1 = i / n + 0.004, (i + 1) / n - 0.004
            f = lambda u, v, t: (u[0] + (v[0] - u[0]) * t, y, u[1] + (v[1] - u[1]) * t)
            laje_solta(b, [f(p, e, t0), f(q, d, t0), f(q, d, t1), f(p, e, t1)], 0.0, ('PlankDark', 'WoodLight')[i % 2], 0.08)
        b.casco([(u, y - h, v) for u, v in (p, q, d, e) for h in (0.0, 0.3)])
        for u, v in ((p, e), (q, d)):
            b.k.tube((u[0], y - 0.2, u[1]), (v[0], y - 0.2, v[1]), 0.12, sides=4, color='WoodDark')
            guardas(b, [[Vector((u[0], y, 1.2)), Vector((v[0], y, v[1]))]], 'madeira')
    o.depois.append(faz)
    return x


def marco_entrada(o):
    x, z, rumo = ponto(1.4, -5.4)

    def faz():
        b = lugar(x, z, 'marco')
        with b.frame(x, 0.0, z, rumo + 180):
            b.k.tijolo(-1.7, -0.6, -0.3, 1.7, 0.3, 0.3, 'CastleStone', sem='b')
            b.k.tijolo(-1.5, 0.3, -0.18, 1.5, 1.75, 0.18, 'PlasterWhite', sem='b')
            for s in (-1, 1):
                b.k.tijolo(s * 1.5 - 0.24, 0.3, -0.26, s * 1.5 + 0.24, 2.15, 0.26, 'ClothBlue', sem='b')
                b.k.tijolo(s * 1.5 - 0.3, 2.15, -0.32, s * 1.5 + 0.3, 2.27, 0.32, 'White')
                vaso_pedra(b, s * 1.5, 2.27, 0, 0.7)
            b.k.tijolo(-1.3, 1.75, -0.24, 1.3, 1.87, 0.24, 'RoofTile')
            for lado in (0, 180):
                with b.frame(0, 0, 0, lado):
                    escrita(b, 'SANTA LUZIA', 0, 1.18, 0.19, 0, 0.36, 'ClothNavy', 'k', 2.3)
                    escrita(b, 'VILA DE 1742', 0, 0.72, 0.19, 0, 0.17, 'ClothNavy', 'd', 2.0)
            b.solido(-1.75, -0.6, -0.3, 1.75, 2.2, 0.3)
            b.marca('luz', 'TorchGlow', 0, 2.4, 1.6, 0, 7, 1.2, 1.5)
    o.depois.append(faz)


def rodameios(o):
    for c in o.corpos:
        grupos = {}
        for s in c.salas.values():
            m = estilos[s.op['parede']].get('meia') if not s.ceu else None
            if m: grupos.setdefault((m[0], 'ClothNavy' if 'azul' in m[1] and s.op['parede'] != 'in_azul' else 'PlasterOchre' if s.op['parede'] == 'in_padaria' else 'White'), []).append(s.nome)
        for (h, cor), nomes in grupos.items(): barras(c, nomes, cor, h, 'WoodDark')


def enfeites(o, solo):
    for i, (s, lado) in enumerate(((5.0, -1), (11.2, -1), (20.4, -1), (33.0, 1), (39.6, 1), (46.6, 1))):
        x, z, _ = ponto(s, lado * 3.45)
        o.poe('lz_poste', x, z, 0, y=float(sobe(s)) + sobeCalcada)
    for nome, us, y in (('rendeira', (0.85,), 2.2), ('venda', (-2.6,), 2.2), ('farmacia', (0.2,), 2.2), ('padaria', (-0.25, -3.6), 2.0), ('coronel', (-1.75, 1.75), 2.2), ('benzedeira', (-0.8,), 2.2), ('banda', (-2.6,), 2.2), ('acoteia', (-0.75,), 1.9), ('atelie', (-2.95, 1.6), 2.2)):
        c = next(k for k in o.corpos if k.nome == nome)
        for u in us: fora_em(c, 'lz_lampiao', 'n', u, y, 0.0)
    for i, s in enumerate((6.0, 10.5, 15.0, 19.0, 33.5, 37.5, 41.5, 45.5)):
        (x0, z0, _), (x1, z1, _) = ponto(s, meiaCalcada), ponto(s, -meiaCalcada)
        if 30 < s < 41.6 or s < 8.6: continue
        bandeirinhas(o, (x0, float(sobe(s)) + 3.75, z0), (x1, float(sobe(s)) + 3.75, z1), 0.55, i)
    c = next(k for k in o.corpos if k.nome == 'igreja')
    for i, x in enumerate((-10.6, -7.6, 6.4, 9.4, 11.8)): primavera(c, x, 1.2, 0, 2.6, 1.9, ('LeafMid', 'ClothPink', 'LeafDark', 'LeafMid') if i % 2 else ('LeafMid', 'LeafDark', 'ClothPink', 'ClothPink'), L + 0.9, 60 + i)
    marco_entrada(o)
    for i, (x, z, r) in enumerate(((-24, 4, 3.4), (-27, 22, 3.0), (17, 12, 3.2), (27, 8, 2.8), (-26, -16, 3.6), (16, -20, 3.4), (21, -30, 3.0), (-28, -31, 2.8), (30, 48, 0), (-26, 44, 3.2), (6, -46, 3.0), (-14, -48, 3.2))):
        if r: mangueira(o, x, solo(x, z) - 0.1, z, 6.0 + (i % 3) * 0.8, r, 20 + i)
    for i, (x, z) in enumerate(((-9.5, 53.0), (36.0, 33.0), (-20.0, 40.5), (33, 14), (-34, 8))): palmeira(o, x, solo(x, z) - 0.05, z, 7.5 + i % 3, 40 + i, 2.8)


def poucos_postos(o, salas, fora):
    guarda_, soltos = {}, 0
    for q in o.pontos[:]:
        if q[1] != 'posto': continue
        chave = (q[0].nome if q[0] else '', q[-1])
        if chave == ('', ''):
            soltos += 1
            if soltos <= fora: continue
        elif chave in salas and chave not in guarda_:
            guarda_[chave] = 1
            continue
        o.pontos.remove(q)


def santa_luzia():
    o = Obra('santa_luzia', 'ILHA/', 'Santa Luzia')
    o.alcance = 62.0
    terra = prepara()
    for x, z, h, f, borda in terra.covas: o.cova(round(x, 2), round(z, 2), h, h, round(f, 2), round(borda, 2))
    solo, chao = alturas(o, terra)
    o.chao = chao
    o.terreno, o.relevo = chao, lambda *a: None
    rua(o)
    pracinha(o)
    praca_baixa(o)
    patio_porta(o)
    for q in becos.values(): beco(o, q)
    x = ponte(o)
    igreja_(o, x)
    casas(o, x)
    enfeites(o, solo)
    rodameios(o)
    aligeira_vila(o)
    sitio(o, 'nivelado', 58, 14)
    portao(o, -1.0, 58.0, 0, 6)
    ronda(o, *[(ponto(s)[0], float(sobe(s)), ponto(s)[1]) for s in range(4, 49, 9)], (-6, praca, 12), (-6, largo, -2), (3.5, largo, -11), (-15.5, largo, -11), (2.6, largo, -20), (-17.2, largo, -20))
    for s, d, g in ((11.0, 0.8, 0), (29.0, -1.0, 0), (43.0, 0.5, 0)): o.posto(*ponto(s, d)[:2], g, 'guarda' if s != 29.0 else 'convidado', y=float(sobe(s)))
    o.posto(-5.0, 13.2, 0, 'convidado', y=praca)
    poucos_postos(o, (('igreja', 'cripta'), ('igreja', 'nave'), ('igreja', 'mirante'), ('igreja', 'cemiterio'), ('igreja', 'largo'), ('coronel', 'salao'), ('atelie', 'oficina'), ('botequim', 'bar')), 1)
    o.vistas += [('chegada', (-3.5, 1.9, 63), (2, 9, 20)), ('ladeira', (*(lambda q: (q[0], float(sobe(24)) + 1.7, q[1]))(ponto(24)),), (-6, 13, 0)), ('largo', (-6, praca + 1.7, 15.5), (-6, 19, -16)), ('igreja', (6, largo + 1.7, 0.2), (-7, 20, -20)), ('leste', (62, 14, 20), (-4, 9, 0)), ('oeste', (-66, 12, 10), (-4, 9, 0)), ('sul', (-20, 16, -78), (-4, 10, -10)), ('alto_norte', (30, 52, 84), (0, 4, 4)), ('longe', (40, 6, 190), (-2, 12, 0), 45), ('mirante', (-9.75, igreja + 10.55, -17.35), (4, 3, 40)), ('sino', (12, igreja + 17.4, -2), (-4, 18, -20)), ('praca', (-1.5, praca + 1.7, 9.2), (-14, 8, 12)), ('ladeira_desce', (*(lambda q: (q[0], float(sobe(46)) + 1.8, q[1]))(ponto(46)),), (*(lambda q: (q[0], float(sobe(20)) + 2.0, q[1]))(ponto(20)),))]
    o.saque_nas_salas({'venda/venda': ('Market', 8), 'padaria/padaria': ('Kitchen', 2), 'banda/alojamento': ('Bedroom', 4), 'coronel/quarto': ('Bedroom', 3), 'coronel/salao': ('Living', 4), 'coronel/cozinha': ('Kitchen', 2), 'coronel/cofre': ('Military', 2), 'igreja/cripta': ('General', 4), 'igreja/sacristia': ('Church', 3)})
    o.termina()


def aligeira_vila(o):
    for q in o.itens:
        if q.nome not in levesLuzia: continue
        foco, q.nome = chama_de(q.nome), leve(q.nome, levesLuzia[q.nome])
        if foco: chamas[q.nome] = foco
        q.p = acervo[q.nome]
    todos, o.itens = o.itens, [q for q in o.itens if q.nome in acervo and not q.nome.startswith('lz_')]
    aligeira(o)
    o.itens = todos


if 'santa_luzia' in args() or not args(): santa_luzia()
