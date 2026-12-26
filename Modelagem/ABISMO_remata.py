import json, os
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree

folga, quer, alcance = 0.0045, 0.006, 0.02


def raiz(pai):
    while True:
        novo = pai[pai]
        if (novo == pai).all(): return pai
        pai = novo


def junta(n, a, b):
    pai = np.arange(n)
    while len(a):
        pai = raiz(pai)
        x, y = pai[a], pai[b]
        f = x != y
        if not f.any(): break
        a, b, x, y = a[f], b[f], x[f], y[f]
        np.minimum.at(pai, np.maximum(x, y), np.minimum(x, y))
    return raiz(pai)


def corta(p, q):
    for i in range(len(q)):
        ax, ay = q[i - 1]
        bx, by = q[i]
        novo = []
        lados = [(bx - ax) * (y - ay) - (by - ay) * (x - ax) for x, y in p]
        for k in range(len(p)):
            (x0, y0), (x1, y1), s0, s1 = p[k - 1], p[k], lados[k - 1], lados[k]
            if (s0 >= 0) != (s1 >= 0):
                t = s0 / (s0 - s1)
                novo.append((x0 + (x1 - x0) * t, y0 + (y1 - y0) * t))
            if s1 >= 0: novo.append((x1, y1))
        p = novo
        if len(p) < 3: return 0.0
    return abs(sum(p[k - 1][0] * p[k][1] - p[k][0] * p[k - 1][1] for k in range(len(p)))) / 2


def le(kits):
    verts, tris, donos, cor, kit = [], [], [], [], []
    base = 0
    for i, k in enumerate(kits):
        k.bm.verts.index_update()
        k.bm.faces.ensure_lookup_table()
        verts += [v.co[:] for v in k.bm.verts]
        for t in k.bm.calc_loop_triangles():
            tris.append([l.vert.index + base for l in t])
            cor.append(k.slots[t[0].face.material_index])
        kit += [i] * (len(tris) - len(kit))
        base += len(k.bm.verts)
    nomes = {c: i for i, c in enumerate(dict.fromkeys(cor))}
    return np.array(verts), np.array(tris), np.array([nomes[c] for c in cor]), np.array(kit)


def separa(kits, vezes=4):
    for volta in range(vezes):
        por_cor = volta >= 2
        V, T, cor, kit = le(kits)
        vk = np.zeros(len(V), np.int64)
        vk[T.ravel()] = np.repeat(kit, 3)
        vc = np.zeros(len(V), np.int64)
        if por_cor: vc[T.ravel()] = np.repeat(cor, 3)
        _, ponto = np.unique(np.c_[np.round(V * 5000).astype(np.int64), vk, vc], axis=0, return_inverse=True)
        ponto = ponto.ravel()
        P = V[T]
        n = np.cross(P[:, 1] - P[:, 0], P[:, 2] - P[:, 0])
        area = np.linalg.norm(n, axis=1) / 2
        boas = area > 1e-5
        n = n / np.maximum(area[:, None] * 2, 1e-12)
        d = np.einsum('ij,ij->i', n, P.mean(axis=1))
        dono, quina = np.repeat(np.arange(len(T)), 3), ponto[T].ravel()
        o = np.lexsort((np.round(d[dono] / 0.002), *np.round(n[dono] * 50).T, quina))
        dono, quina = dono[o], quina[o]
        igual = quina[1:] == quina[:-1]
        a, b = dono[1:][igual], dono[:-1][igual]
        f = (np.einsum('ij,ij->i', n[a], n[b]) > 0.9999) & (np.abs(d[a] - d[b]) < 0.0004) & boas[a] & boas[b]
        chapa = junta(len(T), a[f], b[f])
        tam = np.bincount(chapa, area, len(T))
        pares = {}
        vistos = set()
        for desvio in (0.0, 0.5):
            chave = np.c_[np.floor(n * 40 + desvio + 0.013).astype(np.int64), np.floor(d / 0.04 + desvio).astype(np.int64)]
            ids = np.flatnonzero(boas)
            _, onde = np.unique(chave[ids], axis=0, return_inverse=True)
            onde = onde.ravel()
            ids = ids[np.argsort(onde, kind='stable')]
            cortes = np.flatnonzero(np.diff(np.sort(onde))) + 1
            for g in np.split(ids, cortes):
                if len(g) < 2 or len(np.unique(chapa[g])) < 2: continue
                eixo = np.argmax(np.abs(n[g[0]]))
                q = P[g][:, :, [i for i in range(3) if i != eixo]]
                lo, hi = q.min(axis=1), q.max(axis=1)
                ordem = np.argsort(lo[:, 0])
                g, q, lo, hi = g[ordem], q[ordem], lo[ordem], hi[ordem]
                fim = np.searchsorted(lo[:, 0], hi[:, 0] - 0.002)
                for i in range(len(g)):
                    j = np.arange(i + 1, fim[i])
                    if not len(j): continue
                    j = j[(lo[j, 1] < hi[i, 1] - 0.002) & (hi[j, 1] > lo[i, 1] + 0.002) & (chapa[g[j]] != chapa[g[i]])]
                    j = j[(np.abs(d[g[j]] - d[g[i]]) < alcance) & (n[g[j]] @ n[g[i]] > 0.9997) & ((cor[g[j]] != cor[g[i]]) | (kit[g[j]] != kit[g[i]]))]
                    for h in j:
                        par = (min(g[i], g[h]), max(g[i], g[h]))
                        if par in vistos: continue
                        vistos.add(par)
                        x, y = q[i].tolist(), q[h].tolist()
                        if (y[1][0] - y[0][0]) * (y[2][1] - y[0][1]) - (y[1][1] - y[0][1]) * (y[2][0] - y[0][0]) < 0: y = y[::-1]
                        s = corta(x, y)
                        if s < 0.0002: continue
                        k = (min(chapa[g[i]], chapa[g[h]]), max(chapa[g[i]], chapa[g[h]]))
                        pares[k] = pares.get(k, 0.0) + s
        sobe = {}
        camada = [2 if '.moveis' in k.name else 1 if '.detalhe' in k.name or k.name.startswith('brilho') else 0 for k in kits]
        chave = lambda c: (round(d[c] / 0.0005), camada[kit[c]], -tam[c], c)
        lista = [(a, b) if chave(a) < chave(b) else (b, a) for (a, b), s in pares.items() if s > 0.0008]
        lista.sort(key=lambda par: chave(par[0]))
        for _ in range(30):
            mexeu = False
            for a, b in lista:
                ya, yb = d[a] + sobe.get(a, 0.0), d[b] + sobe.get(b, 0.0)
                if yb - ya >= folga: continue
                sobe[b] = ya + quer - d[b]
                mexeu = True
            if not mexeu: break
        desl = np.zeros((ponto.max() + 1, 3))
        feito = set()
        ordem = np.argsort(chapa, kind='stable')
        c = chapa[ordem]
        for k, h in sobe.items():
            for t in ordem[np.searchsorted(c, k):np.searchsorted(c, k, 'right')]:
                for v in ponto[T[t]]:
                    if (v, k) in feito: continue
                    feito.add((v, k))
                    m = n[k]
                    falta = h - desl[v] @ m
                    if falta > 0: desl[v] += m * falta
        base = 0
        for k in kits:
            for i, v in enumerate(k.bm.verts):
                w = desl[ponto[base + i]]
                if w.any(): v.co += Vector(w)
            base += len(k.bm.verts)
        print('SEPARA volta', volta, 'pares', len(lista), 'chapas movidas', len(sobe), 'maior', round(max(sobe.values(), default=0) * 1000, 1), 'mm')


def avessos(kits, arquivo):
    if not os.path.exists(arquivo): return
    pontos = json.load(open(arquivo))
    faces, V, F = [], [], []
    for k in kits:
        for f in k.bm.faces:
            F.append(range(len(V), len(V) + len(f.verts)))
            V += [v.co for v in f.verts]
            faces.append((k, f))
    arvore = BVHTree.FromPolygons(V, F)
    pega, perdidos = {}, 0
    novas = []
    for x, y, z, nx, ny, nz, *resto in pontos:
        n = Vector((nx, ny, nz))
        perto = arvore.find_nearest_range(Vector((x, y, z)), 0.03)
        achou = [i for _, m, i, dist in perto if m.dot(n) > 0.99]
        if any(m.dot(n) < -0.99 for _, m, _, dist in perto if dist < 0.006): continue
        if not achou:
            perdidos += 1
            if resto and perto: novas.append((faces[perto[0][2]][0], resto[0], resto[1], n))
        for i in achou[:1]: pega[i] = faces[i]
    for k, f in pega.values():
        f.normal_update()
        n = f.normal.copy()
        g = k.bm.faces.new([k.bm.verts.new(v.co - n * 0.004) for v in reversed(f.verts)])
        g.material_index = f.material_index
        g.smooth = f.smooth
    for k, pts, cor, n in novas:
        g = k.bm.faces.new([k.bm.verts.new(Vector(p) - n * 0.004) for p in reversed(pts)])
        g.material_index = k.slot(cor)
    print('AVESSOS', len(pega), 'faces, pontos sem face', perdidos)
