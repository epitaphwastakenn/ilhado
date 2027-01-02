import time
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from OFICINA_planos import area_comum, pares_de

rente, folga, minimo, voltas = 0.0055, 0.0065, 0.0015, 2
camadas = ('k', 'd', 'm', 'g', 'mg')


def colhe(blocos, letras=()):
    faces, T, C, F, cores = [], [], [], [], {}
    for b in blocos.values():
        if b.nome.startswith(('filme_', 'verde', 'lod_', 'chama_')): continue
        for tag, k in b.kits.items():
            if tag not in camadas or not k.bm.is_valid: continue
            for f in k.bm.faces:
                if f in letras: continue
                v = [tuple(q.co) for q in f.verts]
                tom = cores.setdefault(k.slots[f.material_index], len(cores))
                for i in range(1, len(v) - 1):
                    T.append((v[0], v[i], v[i + 1]))
                    C.append(tom)
                    F.append(len(faces))
                faces.append((k, f))
    return faces, np.array(T, float).reshape(-1, 3, 3), np.array(C), np.array(F)


def acha(T, C):
    n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
    A = np.linalg.norm(n, axis=1)
    bons = np.where(A > 0.0004)[0]
    T, C, N, A = T[bons], C[bons], n[bons] / A[bons, None], A[bons] / 2
    d, vistos = np.einsum('ij,ij->i', N, T.mean(axis=1)), {}
    for giro, sobe in ((0.0, 0.0), (0.0, 0.5), (0.5, 0.0), (0.5, 0.5)):
        _, h = np.unique(np.column_stack((np.floor(N / 0.02 + giro), np.floor(d / (rente * 2.5) + sobe))), axis=0, return_inverse=True)
        h = h.ravel()
        menor, maior = np.full(h.max() + 1, 1 << 30), np.full(h.max() + 1, -1)
        np.minimum.at(menor, h, C)
        np.maximum.at(maior, h, C)
        q = np.where(menor[h] != maior[h])[0]
        if not len(q): continue
        _, primeiro, k = np.unique(h[q], return_index=True, return_inverse=True)
        fora = np.argmax(np.abs(N[q[primeiro]]), axis=1)[k.ravel()]
        uv = np.array(((1, 2), (0, 2), (0, 1)))[fora]
        t = np.take_along_axis(T[q], uv[:, None, :].repeat(3, 1), 2)
        a0, b0 = t.min(axis=1), t.max(axis=1)
        for i, j in pares_de(k.ravel(), a0, b0):
            a, b = q[i], q[j]
            m = (C[a] != C[b]) & (np.einsum('ij,ij->i', N[a], N[b]) > 0.9995)
            i, j, a, b = i[m], j[m], a[m], b[m]
            if not len(a): continue
            meio, f, w, r = (np.maximum(a0[i], a0[j]) + np.minimum(b0[i], b0[j])) / 2, fora[i], uv[i], np.arange(len(a))
            alto = lambda x: (np.einsum('ij,ij->i', N[x], T[x, 0]) - N[x, w[:, 0]] * meio[:, 0] - N[x, w[:, 1]] * meio[:, 1]) / N[x, f]
            ya, yb = alto(a), alto(b)
            vao = (ya - yb) * N[a, f]
            m = np.abs(vao) < rente
            if not m.any(): continue
            area = np.zeros(len(a))
            area[m] = area_comum(t[i[m]], t[j[m]]) / np.abs(N[a[m], f[m]])
            for z in np.where(area > minimo)[0]:
                sobe_a = vao[z] > 0.0003 or vao[z] > -0.0003 and (A[a[z]], a[z]) < (A[b[z]], b[z])
                x, y = (a[z], b[z]) if sobe_a else (b[z], a[z])
                P = np.zeros(3)
                P[w[z]], P[f[z]] = meio[z], ya[z] if vao[z] > 0 else yb[z]
                vistos[bons[x], bons[y]] = max(0.0, abs(vao[z])), N[x], P
    return vistos


def frases_de(blocos):
    from OFICINA_nome import letras_de, letras_de_prop
    import ABISMO_marcenaria, ZM_molde
    from ABISMO_base import postos_
    return letras_de(blocos, ABISMO_marcenaria, ZM_molde) + letras_de_prop(blocos, ZM_molde, postos_)


def solta_letras(frases, blocos, letras):
    faces, T, _, _ = colhe(blocos, letras)
    if not len(T): return
    arvore, soltas = BVHTree.FromPolygons(T.reshape(-1, 3).tolist(), np.arange(len(T) * 3).reshape(-1, 3).tolist()), 0
    for texto, grupo, *_ in frases:
        normais, fundos, amostras = {}, [], 0
        for k, f in grupo:
            f.normal_update()
            n, area, meio = f.normal.copy(), f.calc_area(), f.calc_center_median()
            for v in f.verts: normais[v] = normais.get(v, Vector()) + n * area
            for q in [meio] + [v.co * 0.9 + meio * 0.1 for v in f.verts]:
                amostras += 1
                _, face, _, longe = arvore.ray_cast(q + n * 0.03, -n, 0.05)
                if longe is None or face.dot(n) < 0.9: continue
                alto = 0.03 - longe
                if -0.004 < alto < 0.014: fundos.append(alto)
        if not fundos or len(fundos) < amostras * 0.2: continue
        passo = max(fundos) + folga
        for v, n in normais.items():
            if n.length > 1e-12: v.co += n.normalized() * passo
        soltas += 1
    if soltas: print('LETRAS: %d de %d textos tirados de dentro da placa' % (soltas, len(frases)))


def descola(o, blocos):
    t0, mexidas = time.time(), 0
    frases = frases_de(blocos)
    letras = {f for _, grupo, *_ in frases for _, f in grupo}
    for _ in range(voltas):
        faces, T, C, F = colhe(blocos, letras)
        if not len(T): return
        pares = acha(T, C)
        if not pares: break
        sobe, arvore = {}, BVHTree.FromPolygons(T.reshape(-1, 3).tolist(), np.arange(len(T) * 3).reshape(-1, 3).tolist())
        for (x, _), (vao, n, p) in pares.items():
            i = int(F[x])
            if folga - vao <= sobe.get(i, (0.0,))[0] or arvore.ray_cast(Vector(p + n * 0.006), Vector(n), 0.03)[0] is not None: continue
            sobe[i] = folga - vao, n
        porKit = {}
        for i, q in sobe.items(): porKit.setdefault(id(faces[i][0]), (faces[i][0], []))[1].append((faces[i][1], *q))
        for k, lista in porKit.values():
            k.bm.normal_update()
            onde = {}
            for v in k.bm.verts: onde.setdefault(tuple(round(c * 5000) for c in v.co), []).append(v)
            dentro_, passos = {f for f, _, _ in lista}, {}
            for f, h, n in lista:
                fila = [f]
                while fila:
                    q = fila.pop()
                    for v in q.verts:
                        for g in v.link_faces:
                            if g not in dentro_ and g.material_index == q.material_index and g.normal.dot(q.normal) > 0.9999:
                                dentro_.add(g)
                                fila.append(g)
                        for w in onde[tuple(round(c * 5000) for c in v.co)]:
                            if w is not v and any(g not in dentro_ and sum(a * b for a, b in zip(g.normal, n)) > 0.999 for g in w.link_faces): continue
                            if passos.get(w, (0.0,))[0] < h: passos[w] = h, n
            for v, (h, n) in passos.items(): v.co = [a + h * b for a, b in zip(v.co, n)]
            mexidas += len(lista)
    if mexidas: print('DESCOLA: %d faces afastadas da de baixo, %.1f s' % (mexidas, time.time() - t0))
    solta_letras(frases, blocos, letras)
