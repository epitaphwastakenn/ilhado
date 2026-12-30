import sys, time
import numpy as np
from OFICINA_liga import Cena
from OFICINA_planos import pares_de, area_comum

folga, rente, minimo, chao, frente = 0.008, 0.0025, 0.05, 0.5, 1.2


def pares(c):
    bons = np.where((c.A > 0.0008) & (c.N[:, 1] > -0.97))[0]
    T, N = c.T[bons], c.N[bons]
    d = np.einsum('ij,ij->i', N, T.mean(axis=1))
    saida = []
    for giro in (0.0, 0.5):
        for sobe in (0.0, 0.5):
            _, h = np.unique(np.column_stack((np.floor(N / 0.02 + giro), np.floor(d / (folga * 2) + sobe))), axis=0, return_inverse=True)
            h = h.ravel()
            menor, maior = np.full(h.max() + 1, 1 << 30), np.full(h.max() + 1, -1)
            np.minimum.at(menor, h, c.C[bons])
            np.maximum.at(maior, h, c.C[bons])
            q = np.where(menor[h] != maior[h])[0]
            if not len(q): continue
            _, primeiro, k = np.unique(h[q], return_index=True, return_inverse=True)
            fora = np.argmax(np.abs(N[q[primeiro]]), axis=1)[k]
            uv = np.array(((1, 2), (0, 2), (0, 1)))[fora]
            t = np.take_along_axis(T[q], uv[:, None, :].repeat(3, 1), 2)
            a0, b0 = t.min(axis=1), t.max(axis=1)
            for i, j in pares_de(k, a0, b0):
                a, b = q[i], q[j]
                m = (c.C[bons[a]] != c.C[bons[b]]) & (np.einsum('ij,ij->i', N[a], N[b]) > 0.9995)
                i, j, a, b = i[m], j[m], a[m], b[m]
                if not len(a): continue
                meio = (np.maximum(a0[i], a0[j]) + np.minimum(b0[i], b0[j])) / 2
                f, w = fora[i], uv[i]
                r = np.arange(len(a))
                alto = lambda x: (np.einsum('ij,ij->i', N[x], T[x, 0]) - N[x, w[:, 0]] * meio[:, 0] - N[x, w[:, 1]] * meio[:, 1]) / N[x, f]
                p, s = alto(a), alto(b)
                vao = (p - s) * N[a, f]
                m = np.abs(vao) < folga
                if not m.any(): continue
                i, j, a, b, f, w, meio, p, s, vao, r = i[m], j[m], a[m], b[m], f[m], w[m], meio[m], p[m], s[m], vao[m], r[:m.sum()]
                area = area_comum(t[i], t[j]) / np.abs(N[a, f])
                P = np.zeros((len(a), 3))
                P[r, w[:, 0]], P[r, w[:, 1]], P[r, f] = meio[:, 0], meio[:, 1], np.where(vao > 0, p, s)
                m = area > 0.0008
                saida += list(zip(np.minimum(bons[a], bons[b])[m], np.maximum(bons[a], bons[b])[m], area[m], np.abs(vao)[m], P[m], N[a][m]))
    return list({(q[0], q[1]): q for q in saida}.values())


def a_vista(c, P, N):
    lado = np.cross(N, np.where(np.abs(N[:, 1:2]) > 0.9, (1.0, 0, 0), (0, 1.0, 0)))
    lado /= np.linalg.norm(lado, axis=1)[:, None]
    outro, ve = np.cross(N, lado), np.zeros(len(P), bool)
    for x, y in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1), (0.9, 0.9), (-0.9, 0.9), (0.9, -0.9), (-0.9, -0.9)):
        D = N + lado * x + outro * y
        D /= np.linalg.norm(D, axis=1)[:, None]
        k, t = c.malha.raios(P + N * 0.003, D * frente)
        ve |= ~np.isfinite(k) | (k * frente > 0.3) & (np.einsum('ij,ij->i', c.N[t], D) < 0)
    return ve


def duplos(c, minimo=minimo):
    L = pares(c)
    if not L: return []
    a, b, area, vao = (np.array([q[i] for q in L]) for i in range(4))
    P, N = np.array([q[4] for q in L]), np.array([q[5] for q in L])
    m = c.minha[c.Q[a]] | c.minha[c.Q[b]]
    ve = np.zeros(len(L), bool)
    ve[m] = a_vista(c, P[m], N[m])
    grupos = {}
    for i in np.where(ve)[0]:
        x, y = sorted((int(c.g[a[i]]), int(c.g[b[i]])))
        grupos.setdefault((x, y, *np.round(N[i], 1)), []).append(i)
    zonas = {}
    for (x, y, *_), q in grupos.items():
        q = np.array(q)
        lugar = np.average(P[q], axis=0, weights=area[q])
        cores = sorted({c.cores[c.C[a[q[0]]]], c.cores[c.C[b[q[0]]]]})
        chave = (c.nome(x) or c.nomes[c.parte[x]], c.nome(y) or c.nomes[c.parte[y]], *cores, *np.round(lugar / 1.5))
        zonas.setdefault(chave, []).append((area[q].sum(), vao[q].min(), lugar, x, y, cores, N[q[0], 1]))
    saida = []
    for q in zonas.values():
        soma = sum(v[0] for v in q)
        if soma < minimo: continue
        s, v, lugar, x, y, cores, cima = max(q, key=lambda v: v[0])
        if v > rente and (cima < 0.9 or soma < chao or c.nome(x) or c.nome(y) or not any(c.nomes[c.parte[k]].split(';')[-1].startswith('chao') for k in (x, y))): continue
        saida.append(('PLANO DUPLO (5)', float(soma), *map(float, lugar), '%s/%s a %.1f mm em %.2f m2: %s com %s' % (*cores, v * 1000, soma, c.diz(x), c.diz(y))))
    return sorted(saida, key=lambda q: -q[1])


def cena(partes, info):
    fica = [i for i, p in enumerate(partes) if not p.nome.split(';')[-1].startswith('filme_')]
    return Cena([partes[i] for i in fica], info, ('malha', 'brilho'), sum(i < info['proprias'] for i in fica))


def trava(mapa): return duplos(cena(mapa.partes, mapa.info))


def uma(q):
    from OFICINA_confere import junta
    nome, pasta = q
    t = time.time()
    partes, info = junta(nome, pasta)
    return nome, duplos(cena(partes, info)), time.time() - t


if __name__ == '__main__':
    from concurrent.futures import ProcessPoolExecutor
    from OFICINA_trava import raiz, grava
    lista = [l.split()[0] for l in open(raiz + '/Modelagem/LUGARES.txt', encoding='utf8') if l.startswith('ILHA/')]
    onde = {n.split('/')[-1]: 'ILHA/' for q in lista for n in q.split(',')}
    pecas = [n for a in sys.argv[1:] for n in a.split(',')] or list(onde)
    with ProcessPoolExecutor(4) as fila:
        for nome, achados, t in fila.map(uma, [(n, onde.get(n, 'ABISMO/')) for n in pecas]):
            grava(nome, 'duplo', achados)
            print('%-22s %3d  %.2f m2  %.0f s' % (nome, len(achados), sum(q[1] for q in achados), t), flush=True)
            for q in achados[:60 if len(pecas) < 3 else 0]: print('   %.2f (%.1f %.1f %.1f) %s' % q[1:])
