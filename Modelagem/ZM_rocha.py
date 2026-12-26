from DEADZONE_base import *
from mathutils.bvhtree import BVHTree


def onda(x, y, z, freq=0.5, seed=0): return noise.noise(Vector((x * freq + seed * 17.3, y * freq - seed * 5.1, z * freq + seed * 9.7)))


def arco(d, alto, largura=1.6, quina=2.6):
    lado = 1 - max(-0.6, min(1.0, d / largura))
    return lambda h: (1 - lado ** quina - max(0.0, h / alto) ** quina) * min(largura, alto) * 0.6


def escava(k, campo, caixa, cor, passo=0.55, bocas=()):
    x0, x1, y0, y1, z0, z1 = caixa
    n = [max(2, round((b - a) / passo)) for a, b in ((x0, x1), (y0, y1), (z0, z1))]
    s = [(b - a) / q for (a, b), q in zip(((x0, x1), (y0, y1), (z0, z1)), n)]
    ponto = lambda i, j, l: (x0 + i * s[0], y0 + j * s[1], z0 + l * s[2])
    valor = {}
    for i in range(n[0] + 1):
        for j in range(n[1] + 1):
            for l in range(n[2] + 1):
                beira = i in (0, n[0]) or j in (0, n[1]) or l in (0, n[2])
                v = campo(*ponto(i, j, l))
                valor[i, j, l] = min(v, -0.02) if beira else (v if abs(v) > 1e-5 else 1e-5)
    cantos = [(a, b, c) for a in (0, 1) for b in (0, 1) for c in (0, 1)]
    arestas = [(p, q) for p in cantos for q in cantos if sum(q[w] - p[w] for w in range(3)) == 1 and all(q[w] >= p[w] for w in range(3))]
    nos = {}
    for i in range(n[0]):
        for j in range(n[1]):
            for l in range(n[2]):
                vs = {c: valor[i + c[0], j + c[1], l + c[2]] for c in cantos}
                if all(v > 0 for v in vs.values()) or all(v < 0 for v in vs.values()): continue
                soma, conta = Vector(), 0
                for p, q in arestas:
                    a, b = vs[p], vs[q]
                    if (a > 0) == (b > 0): continue
                    t = a / (a - b)
                    soma += Vector(p) + (Vector(q) - Vector(p)) * t
                    conta += 1
                m = soma / conta
                nos[i, j, l] = k.vert((x0 + (i + m.x) * s[0], y0 + (j + m.y) * s[1], z0 + (l + m.z) * s[2]))
    for (i, j, l), v in valor.items():
        for eixo in range(3):
            q = [i, j, l]
            q[eixo] += 1
            w = valor.get(tuple(q))
            if w is None or (w > 0) == (v > 0): continue
            u, o = (eixo + 1) % 3, (eixo + 2) % 3
            celas = []
            for du, do in ((0, 0), (-1, 0), (-1, -1), (0, -1)):
                c = [i, j, l]
                c[u] += du
                c[o] += do
                celas.append(nos.get(tuple(c)))
            if any(c is None for c in celas): continue
            f = k.bm.faces.new(celas if w > 0 else celas[::-1])
    for eixo, plano, lado, c, meia in bocas:
        co, no = Vector((plano, 0, c)) if eixo == 'x' else Vector((c, 0, plano)), Vector((lado, 0, 0)) if eixo == 'x' else Vector((0, 0, lado))
        outro = 2 if eixo == 'x' else 0
        fora = {f for f in k.bm.faces if any((v.co - co).dot(no) > 0 and abs(v.co[outro] - c) < meia for v in f.verts)}
        geom = set(fora)
        for f in fora: geom |= set(f.verts) | set(f.edges)
        bmesh.ops.bisect_plane(k.bm, geom=list(geom), dist=1e-4, plane_co=co, plane_no=no, clear_outer=True, clear_inner=False)
    bmesh.ops.triangulate(k.bm, faces=list(k.bm.faces), quad_method='BEAUTY')
    for f in k.bm.faces:
        f.normal_update()
        p = f.calc_center_median()
        f.smooth = True
        f.material_index = k.slot(cor(p, f.normal))
    return k


def quadro(k, eixo, plano, lado, c, w, lo, hi, a0, a1, y0, y1, cor):
    us, ys = [a0, c - w / 2, c + w / 2, a1], [y0, lo, hi, y1]
    for i in range(3):
        for j in range(3):
            if (i == 1 and j == 1) or us[i + 1] - us[i] < 0.004 or ys[j + 1] - ys[j] < 0.004: continue
            retangulo(k, eixo, plano, lado, us[i], us[i + 1], ys[j], ys[j + 1], cor)


def retangulo(k, eixo, plano, lado, u0, u1, y0, y1, cor):
    pts = [(plano, y0, u0), (plano, y0, u1), (plano, y1, u1), (plano, y1, u0)] if eixo == 'x' else [(u0, y0, plano), (u1, y0, plano), (u1, y1, plano), (u0, y1, plano)]
    f = k.face(pts, cor)
    f.normal_update()
    if f.normal.dot(k.m.to_3x3() @ (Vector((lado, 0, 0)) if eixo == 'x' else Vector((0, 0, lado)))) < 0: f.normal_flip()


def manga(k, eixo, a, b, c, w, lo, hi, cor, piso=None):
    P = lambda t, y, u: (t, y, u) if eixo == 'x' else (u, y, t)
    lados = [([(a, lo, c - w / 2), (b, lo, c - w / 2), (b, hi, c - w / 2), (a, hi, c - w / 2)], (0, 1), cor), ([(a, lo, c + w / 2), (b, lo, c + w / 2), (b, hi, c + w / 2), (a, hi, c + w / 2)], (0, -1), cor),
             ([(a, hi, c - w / 2), (b, hi, c - w / 2), (b, hi, c + w / 2), (a, hi, c + w / 2)], (-1, 0), cor), ([(a, lo, c - w / 2), (b, lo, c - w / 2), (b, lo, c + w / 2), (a, lo, c + w / 2)], (1, 0), piso or cor)]
    for pts, (sobe, vai), q in lados:
        f = k.face([P(*p) for p in pts], q)
        f.normal_update()
        alvo = Vector((0, sobe, vai)) if eixo == 'x' else Vector((vai, sobe, 0))
        if f.normal.dot(k.m.to_3x3() @ alvo) < 0: f.normal_flip()


def vazamentos(malhas, olhos, raios=160, seed=3, alcance=70, margem=0.012):
    pontos, tris = [], []
    for bm in malhas:
        base = len(pontos)
        bm.verts.index_update()
        pontos += [v.co.copy() for v in bm.verts]
        for f in bm.faces:
            idx = [base + v.index for v in f.verts]
            tris += [(idx[0], idx[i], idx[i + 1]) for i in range(1, len(idx) - 1)]
    arvore = BVHTree.FromPolygons(pontos, tris)
    rng = random.Random(seed)
    achados = {}
    for olho in olhos:
        for _ in range(raios):
            d = Vector((rng.gauss(0, 1), rng.gauss(0, 0.7), rng.gauss(0, 1))).normalized()
            hit = arvore.ray_cast(Vector(olho), d, alcance)
            if hit[0] is None: nome, p = 'VAZIO', Vector(olho) + d * 3
            else:
                a, b, c = (pontos[i] for i in tris[hit[2]])
                if (b - a).cross(c - a).dot(d) < 0: continue
                if any((lambda q: (pontos[q[1]] - pontos[q[0]]).cross(pontos[q[2]] - pontos[q[0]]).dot(d) < 0)(tris[n[2]]) for n in arvore.find_nearest_range(hit[0], margem)): continue
                nome, p = 'COSTAS', hit[0]
            chave = (nome, round(p.x), round(p.y), round(p.z))
            achados[chave] = achados.get(chave, 0) + 1
    return sorted(achados.items(), key=lambda q: -q[1])
