import math
import numpy as np
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import connected_components
from OFICINA_retrato import paleta


def ponto(v): return ((v[:, 0] + (1 << 20)) << 42) + ((v[:, 1] + (1 << 20)) << 21) + v[:, 2] + (1 << 20)


def numera(*colunas):
    ordem = np.lexsort(colunas)
    novo = np.zeros(len(ordem), bool)
    for c in colunas: novo[1:] |= c[ordem][1:] != c[ordem][:-1]
    inv = np.empty(len(ordem), np.int64)
    inv[ordem] = np.cumsum(novo)
    return inv


class Pecas:
    def __init__(self, partes, tipos=('malha',), fora=('.chama',)):
        T, C, Q, nomes, cores = [], [], [], [], {}
        for p in partes:
            if p.campos[0] not in tipos or not len(p.tris) or any(f in p.campos[1] for f in fora): continue
            de = np.array([cores.setdefault(c, len(cores)) for c in p.cores])
            T.append(p.pontos[p.tris])
            C.append(de[p.cor[p.tris[:, 0]]])
            Q.append(np.full(len(p.tris), len(nomes)))
            nomes.append(p.campos[1])
        self.nomes, self.cores = nomes, list(cores)
        self.T, self.C, Q = np.concatenate(T), np.concatenate(C), np.concatenate(Q)
        n = np.cross(self.T[:, 1] - self.T[:, 0], self.T[:, 2] - self.T[:, 0])
        A = np.linalg.norm(n, axis=1)
        ok = A > 1e-7
        self.T, self.C, Q, n, A = self.T[ok], self.C[ok], Q[ok], n[ok], A[ok]
        self.N, self.A = n / A[:, None], A / 2
        m = len(self.T)
        self.g = self.junta(np.round(self.T * 1000).astype(np.int64), Q * 10000 + self.C)
        self.n = int(self.g.max()) + 1
        ordem = np.argsort(self.g, kind='stable')
        self.inicio = np.searchsorted(self.g[ordem], np.arange(self.n + 1))
        self.ordem = ordem
        self.parte = Q[ordem[self.inicio[:-1]]]
        self.area = np.bincount(self.g, self.A, self.n)
        self.tris = np.diff(self.inicio)
        self.eixos()

    def junta(self, V, chave):
        m = len(V)
        a, b = np.concatenate((V[:, 0], V[:, 1], V[:, 2])), np.concatenate((V[:, 1], V[:, 2], V[:, 0]))
        t, k = np.tile(np.arange(m), 3), np.tile(chave, 3)
        troca = (a[:, 0] > b[:, 0]) | (a[:, 0] == b[:, 0]) & ((a[:, 1] > b[:, 1]) | (a[:, 1] == b[:, 1]) & (a[:, 2] > b[:, 2]))
        a[troca], b[troca] = b[troca], a[troca]
        inv = numera(ponto(a), ponto(b), k)
        o = np.lexsort((t, inv))
        e, t = inv[o], t[o]
        lugar = np.arange(len(e)) - np.searchsorted(e, e)
        par = (e[:-1] == e[1:]) & (lugar[:-1] % 2 == 0) & (t[1:] - t[:-1] < 40)
        _, g = connected_components(coo_matrix((np.ones(par.sum(), np.int8), (t[:-1][par], t[1:][par])), (m, m)), False)
        return g

    def eixos(self):
        o = self.ordem
        T, N, A, g = self.T[o], self.N[o], self.A[o], self.g[o]
        E = np.concatenate((T[:, 1] - T[:, 0], T[:, 2] - T[:, 1], T[:, 0] - T[:, 2]))
        ge, L = np.tile(g, 3), np.linalg.norm(E, axis=1)
        eixo_face = np.concatenate((N, N, N))
        maior = np.zeros(self.n)
        np.maximum.at(maior, g, A)
        k = np.lexsort((-A, g))
        prim = k[np.searchsorted(g[k], np.arange(self.n))]
        self.w = N[prim]
        quina = np.full(len(E), False)
        va = np.round(np.concatenate((T[:, 0], T[:, 1], T[:, 2])) * 1000).astype(np.int64)
        vb = np.round(np.concatenate((T[:, 1], T[:, 2], T[:, 0])) * 1000).astype(np.int64)
        troca = (va[:, 0] > vb[:, 0]) | (va[:, 0] == vb[:, 0]) & ((va[:, 1] > vb[:, 1]) | (va[:, 1] == vb[:, 1]) & (va[:, 2] > vb[:, 2]))
        va[troca], vb[troca] = vb[troca], va[troca]
        inv = numera(ponto(va), ponto(vb), ge)
        soma = np.zeros((inv.max() + 1, 3))
        np.add.at(soma, inv, eixo_face)
        vezes = np.bincount(inv)
        lisa = (vezes > 1) & (np.linalg.norm(soma, axis=1) > vezes * 0.9995)
        quina = ~lisa[inv]
        k = np.lexsort((-(L * quina), ge))
        prim = k[np.searchsorted(ge[k], np.arange(self.n))]
        u = E[prim] / np.maximum(L[prim], 1e-9)[:, None]
        w = self.w - u * np.einsum('ij,ij->i', self.w, u)[:, None]
        ruim = np.linalg.norm(w, axis=1) < 0.05
        aux = np.where(np.abs(u[:, 1:2]) > 0.9, np.array([[1.0, 0, 0]]), np.array([[0, 1.0, 0]]))
        w[ruim] = (aux - u * np.einsum('ij,ij->i', aux, u)[:, None])[ruim]
        w /= np.linalg.norm(w, axis=1)[:, None]
        self.F = np.stack((u, np.cross(w, u), w), axis=1)
        P = np.einsum('nij,nkj->nki', self.F[g], T)
        lo, hi = np.full((self.n, 3), np.inf), np.full((self.n, 3), -np.inf)
        np.minimum.at(lo, g, P.min(axis=1))
        np.maximum.at(hi, g, P.max(axis=1))
        self.tam, self.meio = hi - lo, np.einsum('nij,ni->nj', self.F, (lo + hi) / 2)
        self.lo, self.hi = lo, hi

    def ts(self, i): return self.ordem[self.inicio[i]:self.inicio[i + 1]]

    def cor(self, i):
        t = self.ts(i)
        return self.cores[int(np.bincount(self.C[t], self.A[t]).argmax())]


class Raios:
    def __init__(self, q, usa=None, lado=0.6):
        self.q, self.lado = q, lado
        usa = np.arange(len(q.T)) if usa is None else np.where(usa)[0]
        a, b = np.floor(q.T[usa].min(axis=1) / lado - 1e-6).astype(np.int64), np.floor(q.T[usa].max(axis=1) / lado + 1e-6).astype(np.int64)
        self.base = a.min(axis=0)
        self.vezes = b.max(axis=0) - self.base + 1
        quem, onde = self.celulas(a, b)
        ordem = np.argsort(onde, kind='stable')
        self.quem, self.onde = usa[quem[ordem]], onde[ordem]

    def celulas(self, a, b):
        n = b - a + 1
        total = n.prod(axis=1)
        quem = np.repeat(np.arange(len(a)), total)
        k = np.arange(total.sum()) - np.repeat(np.cumsum(total) - total, total)
        m = n[quem]
        c = a[quem] + np.column_stack((k // (m[:, 1] * m[:, 2]), k // m[:, 2] % m[:, 1], k % m[:, 2])) - self.base
        return quem, np.where(((c < 0) | (c >= self.vezes)).any(axis=1), -1, (c[:, 0] * self.vezes[1] + c[:, 1]) * self.vezes[2] + c[:, 2])

    def lanca(self, P, D, ignora=None):
        perto, qual = np.full(len(P), np.inf), np.full(len(P), -1)
        for i0 in range(0, len(P), 20000):
            p, d = P[i0:i0 + 20000], D[i0:i0 + 20000]
            f = p + d
            s, c = self.celulas(np.floor(np.minimum(p, f) / self.lado).astype(np.int64), np.floor(np.maximum(p, f) / self.lado).astype(np.int64))
            ini, fim = np.searchsorted(self.onde, c), np.searchsorted(self.onde, c, 'right')
            ini[c < 0] = fim[c < 0] = 0
            n = fim - ini
            s = np.repeat(s, n)
            t = self.quem[np.arange(n.sum()) - np.repeat(np.cumsum(n) - n, n) + np.repeat(ini, n)]
            if ignora is not None:
                ok = self.q.g[t] != ignora[i0:i0 + 20000][s]
                s, t = s[ok], t[ok]
            den = np.einsum('ij,ij->i', self.q.N[t], d[s])
            k = np.einsum('ij,ij->i', self.q.N[t], self.q.T[t, 0] - p[s]) / np.where(np.abs(den) < 1e-9, np.inf, den)
            ok = (np.abs(den) > 1e-9) & (k >= 0) & (k <= 1)
            s, t, k = s[ok], t[ok], k[ok]
            x, tri, nn = p[s] + d[s] * k[:, None], self.q.T[t], self.q.N[t]
            ok = np.ones(len(s), bool)
            for i in range(3):
                e = tri[:, (i + 1) % 3] - tri[:, i]
                ok &= np.einsum('ij,ij->i', np.cross(e, x - tri[:, i]), nn) >= -1e-4 * np.linalg.norm(e, axis=1)
            s, t, k = s[ok], t[ok], k[ok]
            ordem = np.lexsort((k, s))
            s, t, k = s[ordem], t[ordem], k[ordem]
            prim = np.concatenate(([True], s[1:] != s[:-1])) if len(s) else np.zeros(0, bool)
            perto[i0 + s[prim]], qual[i0 + s[prim]] = k[prim], t[prim]
        return perto, qual


def tipo_de(q, *fins): return np.array([any(n.endswith(f) for f in fins) for n in q.nomes])[q.parte]


def diz(q, i): return '%s %s de %.2f x %.2f x %.2f' % (q.nomes[q.parte[i]], q.cor(i), *q.tam[i])


def pontas(q, r):
    s = np.sort(q.tam[:, 1:], axis=1)
    c = np.where((q.tam[:, 0] >= 0.45) & (s[:, 1] <= 0.4) & (s[:, 1] >= 0.1) & (s[:, 0] >= 0.025) & (q.tam[:, 0] >= 2.5 * s[:, 1]) & (s[:, 1] < s[:, 0] * 9) & (np.abs(q.F[:, 0, 1]) < 0.9) & tipo_de(q, '.detalhe'))[0]
    c = np.array([i for i in c if not q.nomes[q.parte[i]].startswith(('ruina', 'colunas', 'rochedo')) and not pano(q, i)], int)
    if not len(c): return []
    movel = tipo_de(q, '.moveis')
    tudo, r = r, Raios(q, (movel | np.array([x.startswith(('Cloth', 'CastleBanner')) for x in q.cores])[np.array([q.C[q.ordem[a]] for a in q.inicio[:-1]])])[q.g] == 0)
    alto = np.abs(q.F[c, 1, 1]) * q.tam[c, 1] / 2 + np.abs(q.F[c, 2, 1]) * q.tam[c, 2] / 2 + 0.15
    vao = np.zeros((3, len(c)), bool)
    for m, onde in enumerate((-0.23, 0.07, 0.27)):
        meio = q.meio[c] + q.F[c, 0] * (q.tam[c, 0] * onde)[:, None]
        for eixo in (1, 2):
            for lado in (1, -1):
                d, al = q.F[c, eixo] * lado, q.tam[c, eixo] / 2 + 0.25
                for v in (1, -1):
                    sobe = np.column_stack((np.zeros(len(c)), v * alto, np.zeros(len(c))))
                    k = r.lanca(meio, sobe, c)[0]
                    k0, k1 = r.lanca(meio, d * al[:, None], c)[0], r.lanca(meio + sobe, d * al[:, None], c)[0]
                    with np.errstate(invalid='ignore'): vao[m] |= (np.abs(d[:, 1]) < 0.5) & np.isfinite(k0) & ~(np.abs(k1 - k0) * al < 0.03) & ~np.isfinite(k)
    vao = vao.sum(axis=0) > 1
    c, alto, saida = c[~vao], alto[~vao], []
    desce = np.column_stack((np.zeros(len(c)), -(np.abs(q.F[c, 1, 1]) * q.tam[c, 1] / 2 + np.abs(q.F[c, 2, 1]) * q.tam[c, 2] / 2 + 0.06), np.zeros(len(c))))
    na_parede = np.zeros(len(c), bool)
    for eixo in (1, 2):
        for lado in (1, -1): na_parede |= (np.abs(q.F[c, eixo, 1]) < 0.5) & np.isfinite(r.lanca(q.meio[c], q.F[c, eixo] * (lado * (q.tam[c, eixo] / 2 + 0.03))[:, None], c)[0])
    recuo = np.minimum(0.15, q.tam[c, 0] / 2)[:, None]
    for e in (-1, 1):
        u = q.F[c, 0] * e
        E, livre = q.meio[c] + u * q.tam[c, 0][:, None] / 2, np.ones(len(c), bool)
        for a in (-0.3, 0, 0.3):
            for b in (-0.3, 0, 0.3): livre &= ~np.isfinite(tudo.lanca(E - u * recuo + q.F[c, 1] * (q.tam[c, 1] * a)[:, None] + q.F[c, 2] * (q.tam[c, 2] * b)[:, None], u * (recuo + 0.12), c)[0])
        for eixo in (1, 2):
            for lado in (1, -1):
                d, al = q.F[c, eixo] * lado, q.tam[c, eixo] / 2 + 0.03
                lado_ = np.cross(u, d) * 0.12
                (k0, t0), (k1, t1) = r.lanca(E - u * 0.05, d * al[:, None], c), r.lanca(E + u * 0.06, d * al[:, None], c)
                mais = [r.lanca(E + u * 0.2, d * al[:, None], c)[0]] + [r.lanca(E + u * 0.06 + lado_ * s_, d * al[:, None], c)[0] for s_ in (1, -1)]
                teto_ = d[:, 1] > 0.7
                with np.errstate(invalid='ignore'):
                    ok = livre & (np.abs(k0 - k1) * al < 0.012) & (d[:, 1] > -0.7) & (np.abs(mais[0] - k0) * al < 0.012) & (q.tam[q.g[t1], 1] > 0.6) & (q.C[t0] == q.C[t1])
                    for k2 in mais[1:]: ok &= ~teto_ | (np.abs(k2 - k0) * al < 0.012)
                with np.errstate(invalid='ignore'):
                    if abs(d[:, 1]).max(initial=0) < 0.7: ok &= ~(np.isfinite(r.lanca(E - u * 0.05, desce, c)[0]) & ~np.isfinite(r.lanca(E + u * 0.09, desce, c)[0]))
                ok &= (d[:, 1] < 0.7) | (q.tam[c, 0] > 2.5) & ~na_parede
                ok &= ~np.isfinite(tudo.lanca(E + u * 0.06 - d * 0.02, -d, c)[0])
                ok &= ~np.isfinite(r.lanca(E - u * 0.05, -d * (al + 0.25)[:, None], c)[0])
                for v_ in (1, -1):
                    k2, t2 = r.lanca(E - u * 0.1, np.column_stack((np.zeros(len(c)), v_ * alto, np.zeros(len(c)))), c)
                    ok &= ~(np.isfinite(k2) & (q.C[t2] == q.C[q.ordem[q.inicio[c]]]) & (q.tam[q.g[t2], 1:].max(axis=1) < 0.45))
                for fora_ in (0.0, 0.06): ok &= ~movel[q.g[tudo.lanca(E - u * 0.05 - d * fora_, u * 0.45, c)[1]]] | ~np.isfinite(tudo.lanca(E - u * 0.05 - d * fora_, u * 0.45, c)[0])
                livre &= ~ok
                for i in np.where(ok)[0]: saida.append(('PONTA SOLTA', q.tam[c[i], 0], *E[i], '%s para antes do fim %s' % (diz(q, c[i]), 'do teto' if d[i, 1] > 0.7 else 'da parede')))
    return saida


def quadrados(q, c):
    a = np.stack((q.F[c, 1][:, [0, 2]], q.F[c, 2][:, [0, 2]]), axis=1)
    return q.meio[c][:, [0, 2]], a / np.maximum(np.linalg.norm(a, axis=2, keepdims=True), 1e-9), q.tam[c, 1:] / 2


def entra(m, a, h, i, j):
    fundo = np.full(len(i), np.inf)
    for quem in (i, j):
        for e in (0, 1):
            n = a[quem, e]
            ri, rj = (sum(np.abs(np.einsum('ij,ij->i', a[x, k], n)) * h[x, k] for k in (0, 1)) for x in (i, j))
            fundo = np.minimum(fundo, ri + rj - np.abs(np.einsum('ij,ij->i', m[i] - m[j], n)))
    return fundo


def contido(m, a, h, i, j, folga=0.006):
    return np.all([np.abs(np.einsum('ij,ij->i', m[j] - m[i], a[i, e])) + sum(np.abs(np.einsum('ij,ij->i', a[j, k], a[i, e])) * h[j, k] for k in (0, 1)) < h[i, e] + folga for e in (0, 1)], axis=0)


def natural(cor): return cor.startswith(('Cavern', 'Slate', 'Rock', 'Basalt', 'Scree', 'Mushroom', 'Lume', 'Veil', 'Moss', 'Bark', 'Root', 'TreantBark', 'AshBark', 'Soil', 'Mud', 'Dirt', 'Crystal', 'Ice', 'Glacier'))


pedra = ('CastleStone', 'StoneBlock', 'StoneDust')


def pano(q, i): return q.cor(i).startswith(('Khaki', 'Cloth', 'Canvas', 'CastleBanner')) or q.nomes[q.parte[i]].startswith('fora_')


def dobrados(q, r):
    from scipy.spatial import cKDTree
    s = np.sort(q.tam[:, 1:], axis=1)
    c = np.where((np.abs(q.F[:, 0, 1]) > 0.95) & (q.tam[:, 0] >= 0.5) & (s[:, 1] <= 0.6) & (s[:, 0] >= 0.03) & tipo_de(q, '.detalhe'))[0]
    if len(c) < 2: return []
    m, a, h = quadrados(q, c)
    par = cKDTree(m).query_pairs(0.7, output_type='ndarray')
    if not len(par): return []
    i, j = par[:, 0], par[:, 1]
    y0, y1 = q.meio[c, 1] - q.tam[c, 0] / 2, q.meio[c, 1] + q.tam[c, 0] / 2
    junto = np.minimum(y1[i], y1[j]) - np.maximum(y0[i], y0[j])
    fundo = entra(m, a, h, i, j)
    chapado = (s[c, 0] < 0.13) & (s[c, 1] > s[c, 0] * 1.9)
    ok = (junto > 0.4) & (fundo > 0.025) & ~contido(m, a, h, i, j) & ~contido(m, a, h, j, i)
    saida = []
    for x, y, f, plano in zip(c[i[ok]], c[j[ok]], fundo[ok], (chapado[i] | chapado[j])[ok]):
        if natural(q.cor(x)) or pano(q, x) or pano(q, y) or plano and (q.cor(x) == q.cor(y) or q.cor(x).startswith(pedra) and q.cor(y).startswith((*pedra, 'AgedGold'))) or 'Gold' in q.cor(y): continue
        saida.append(('PILAR DOBRADO', f, *q.meio[x], '%s com %s' % (diz(q, x), diz(q, y))))
    return saida


def aneis(q, r):
    fino = q.tam.argmin(axis=1)
    eixo = q.F[np.arange(q.n), fino]
    outros = np.sort(q.tam, axis=1)
    c = np.where((np.abs(eixo[:, 1]) < 0.1) & (outros[:, 0] > 0.03) & (outros[:, 0] < 0.25) & (outros[:, 1] > 0.6) & (q.tris >= 18) & (q.tris < 160) & tipo_de(q, '.detalhe'))[0]
    frente = np.array([q.A[q.ts(i)][np.abs(q.N[q.ts(i)] @ eixo[i]) > 0.98].sum() for i in c])
    c = c[(frente > 0.05) & (frente < outros[c, 1] * outros[c, 2] * 0.55)] if len(c) else c
    saida = []
    for n, i in enumerate(c):
        lado = np.cross(eixo[i], (0, 1, 0))
        for j in c[n + 1:]:
            d = q.meio[j] - q.meio[i]
            if d @ d > 1.5 or abs(eixo[i] @ eixo[j]) < 0.99 or abs(d @ eixo[i]) > 0.12 or abs(d @ lado) > 0.06: continue
            li, lj = (np.ptp(q.T[q.ts(x)].reshape(-1, 3) @ lado) for x in (i, j))
            if max(li, lj) > min(li, lj) * 1.4 or max(li, lj) > 3.2: continue
            saida.append(('MOLDURA DOBRADA', 0.0, *q.meio[i], '%s com %s' % (diz(q, i), diz(q, j))))
    return saida


def chapas(q, r):
    c = np.where((np.abs(q.w[:, 1]) < 0.5) & (q.tam[:, 2] < 0.02) & (q.tris <= 4) & (q.tam[:, 0] * q.tam[:, 1] > 0.1) & (np.minimum(q.tam[:, 0], q.tam[:, 1]) > 0.2) & tipo_de(q, '.detalhe'))[0]
    c = np.array([i for i in c if not natural(q.cor(i)) and not q.cor(i).startswith(pedra) and not q.nomes[q.parte[i]].startswith('teia')], int)
    if not len(c): return []
    livre = np.ones(len(c), bool)
    for lado in (0.08, -0.08): livre &= ~np.isfinite(r.lanca(q.meio[c], q.F[c, 2] * lado, c)[0])
    return [('CHAPA LISA', q.tam[i, 0] * q.tam[i, 1], *q.meio[i], diz(q, i)) for i in c[livre]]


def cor_longe(q, a, b):
    tons = paleta()
    a, b = (laboratorio(tons.get(q.cores[np.bincount(x).argmax()], (128, 128, 128))) for x in (a, b))
    return np.linalg.norm(a - b)


def pisos(q, r, info):
    if not info.get('salas'): return []
    serve = np.array(['.moveis' not in n and '.chama' not in n for n in q.nomes])[q.parte[q.g]]
    cima = np.where(serve & (q.N[:, 1] > 0.98))[0]
    alto, cx, cz, c, saida = q.T[cima, :, 1].mean(axis=1), q.T[cima, :, 0].mean(axis=1), q.T[cima, :, 2].mean(axis=1), 0.1, []
    for s in info['salas']:
        x, y, z = s['centro']
        R = s['raio'] or max(s['w'], s['d']) / 2
        ts = cima[(np.abs(alto - y - 0.03) < 0.09) & (np.abs(cx - x) < R + 0.4) & (np.abs(cz - z) < R + 0.4)]
        n = int(R / c) * 2 + 1
        topo, dono = np.full((n, n), -9.0), np.full((n, n), -1)
        gx, gz = x + (np.arange(n) - n // 2) * c + 0.0137, z + (np.arange(n) - n // 2) * c + 0.0071
        for i in ts:
            a = q.T[i]
            i0, i1 = np.searchsorted(gx, (a[:, 0].min(), a[:, 0].max()))
            j0, j1 = np.searchsorted(gz, (a[:, 2].min(), a[:, 2].max()))
            if i0 == i1 or j0 == j1: continue
            X, Z = np.meshgrid(gx[i0:i1], gz[j0:j1], indexing='ij')
            ok = np.ones(X.shape, bool)
            for k in range(3):
                u, v = a[k], a[(k + 1) % 3]
                ok &= ((v[2] - u[2]) * (X - u[0]) - (v[0] - u[0]) * (Z - u[2])) >= -1e-9
            ok &= a[:, 1].mean() > topo[i0:i1, j0:j1]
            topo[i0:i1, j0:j1][ok], dono[i0:i1, j0:j1][ok] = a[:, 1].mean(), q.g[i]
        m = dono >= 0
        if s.get('w') and s.get('d'):
            giro = np.radians(s.get('yaw') or 0)
            DX, DZ = np.meshgrid(gx - x, gz - z, indexing='ij')
            m &= (np.abs(DX * np.cos(giro) - DZ * np.sin(giro)) < s['w'] / 2) & (np.abs(DX * np.sin(giro) + DZ * np.cos(giro)) < s['d'] / 2)
        if m.sum() < 100: continue
        h, g = np.round(topo[m] - y, 3), dono[m]
        peca = (h > 0.004) & (h < 0.022)
        if peca.sum() < 40: continue
        de_ = q.C[q.ordem[q.inicio[g]]]
        if np.isin(de_[peca], [i for i, x in enumerate(q.cores) if natural(x)]).mean() > 0.3: continue
        niveis, quantos = np.unique(h[peca], return_counts=True)
        muitos = niveis[quantos > 0.06 * peca.sum()]
        if len(muitos) > 1: saida.append(('PISO EM VARIAS ALTURAS', float(np.ptp(muitos)), x, y, z, 'sala %s: pecas a %s mm do contrapiso' % (s['nome'], ' '.join('%.0f' % (v * 1000) for v in muitos))))
        falha = (np.abs(h) < 0.002).mean()
        nua = np.abs(h) < 0.002
        if falha > 0.46 and peca.mean() > 0.43 and cor_longe(q, de_[nua], de_[peca]) > 8 and not q.cores[np.bincount(de_[peca]).argmax()].startswith(('Steel', 'Metal')) and len(np.unique(g[peca])) > 12: saida.append(('PISO COM FALHAS', falha, x, y, z, 'sala %s: %.0f%% do contrapiso aparece entre as pecas' % (s['nome'], falha * 100)))
        u = np.where(np.abs(q.F[g, 0, 1:2]) > 0.5, q.F[g, 1], q.F[g, 0])
        longa = peca & (q.tam[g, 0] > 2.5 * q.tam[g, 1]) & (q.tam[g, 1] > 0.05)
        if longa.sum() < 0.4 * len(g): continue
        rumo = np.round(np.degrees(np.arctan2(u[longa, 2], u[longa, 0])) / 5).astype(int) % 36
        soma = np.bincount(rumo, minlength=36)
        reto = soma.argmax()
        torto = 1 - sum(soma[(reto + d) % 36] for d in (-1, 0, 1, 17, 18, 19)) / soma.sum()
        if torto > 0.05: saida.append(('PISO EM VARIAS DIRECOES', torto, x, y, z, 'sala %s: %.0f%% das tabuas fora do sentido' % (s['nome'], torto * 100)))
    return saida


def blocos_na_corda(q, r):
    casa = tipo_de(q, '.detalhe')
    y = np.abs(q.F[:, 0, 1])
    corda = np.where((y > 0.3) & (y < 0.85) & (q.tam[:, 0] > 1.0) & (np.sort(q.tam[:, 1:], axis=1)[:, 0] < 0.5) & (q.tam[:, 1:].max(axis=1) < 0.8) & casa)[0]
    s = np.sort(q.tam, axis=1)
    c = np.where((s[:, 0] > 0.15) & (s[:, 2] < 0.7) & (s[:, 2] < s[:, 0] * 1.7) & (q.tris >= 8) & casa)[0]
    saida = []
    for i in c:
        d = q.meio[i] - q.meio[corda]
        ao = np.einsum('ij,ij->i', d, q.F[corda, 0])
        perto = np.where((np.linalg.norm(d - q.F[corda, 0] * ao[:, None], axis=1) < 0.12) & (np.abs(ao) < q.tam[corda, 0] / 2 - 0.5))[0]
        for k in perto:
            j = corda[k]
            u = q.F[j, 0]
            lado = np.cross(u, (0, 1, 0))
            lado /= np.linalg.norm(lado)
            meu, dela = (np.ptp(q.T[q.ts(x)].reshape(-1, 3) @ lado) for x in (i, j))
            if meu < dela + 0.03: continue
            saida.append(('BLOCO NA CORDA', (meu - dela) / 2, *q.meio[i], '%s sai %.0f cm de cada lado da corda inclinada' % (diz(q, i), (meu - dela) * 50)))
            break
    return saida


def laboratorio(c):
    c = np.asarray(c, float) / 255
    c = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    v = np.array(((0.4124, 0.3576, 0.1805), (0.2126, 0.7152, 0.0722), (0.0193, 0.1192, 0.9505))) @ c / np.array((0.9505, 1, 1.089))
    f = np.where(v > 0.008856, np.cbrt(v), 7.787 * v + 16 / 116)
    return np.array((116 * f[1] - 16, 500 * (f[0] - f[1]), 200 * (f[1] - f[2])))


def retalhos(q, r):
    tons = paleta()
    cor = np.array([laboratorio(tons.get(c, (128, 128, 128))) for c in q.cores])
    pedra_ = np.array([c.startswith(('Cavern', 'Slate', 'Rock', 'Basalt')) and 'Moss' not in c and 'Grass' not in c for c in q.cores])
    t = np.where(pedra_[q.C] & (q.A > 0.02))[0]
    if len(t) < 50: return []
    T = np.round(q.T[t] * 100).astype(np.int64)
    a, b, k = np.concatenate((T[:, 0], T[:, 1], T[:, 2])), np.concatenate((T[:, 1], T[:, 2], T[:, 0])), np.tile(t, 3)
    troca = (a[:, 0] > b[:, 0]) | (a[:, 0] == b[:, 0]) & ((a[:, 1] > b[:, 1]) | (a[:, 1] == b[:, 1]) & (a[:, 2] > b[:, 2]))
    a[troca], b[troca] = b[troca], a[troca]
    _, inv = np.unique(np.column_stack((a, b)), axis=0, return_inverse=True)
    o = np.argsort(inv.ravel(), kind='stable')
    e, k, comp = inv.ravel()[o], k[o], np.linalg.norm(a - b, axis=1)[o] / 100
    m = (e[:-1] == e[1:]) & (q.parte[q.g[k[:-1]]] == q.parte[q.g[k[1:]]])
    i, j, comp = k[:-1][m], k[1:][m], comp[:-1][m]
    salto, saida = np.linalg.norm(cor[q.C[i]] - cor[q.C[j]], axis=1), []
    for p in np.unique(q.parte[q.g[i]]):
        n = q.parte[q.g[i]] == p
        total, ruim = comp[n].sum(), comp[n & (salto > 7)]
        if total < 80 or ruim.sum() < 0.22 * total: continue
        pior = np.where(n & (salto > 7))[0]
        pior = pior[np.argmax(salto[pior] * np.minimum(comp[pior], 2))]
        saida.append(('RETALHO DE COR', ruim.sum() / total, *q.T[i[pior]].mean(axis=0), '%s: %.0f%% das quinas da rocha pulam de cor, por exemplo %s com %s' % (q.nomes[p], 100 * ruim.sum() / total, q.cores[q.C[i[pior]]], q.cores[q.C[j[pior]]])))
    return saida


regras = dict(pontas=pontas, dobrados=dobrados, aneis=aneis, blocos=blocos_na_corda, chapas=chapas, pisos=pisos, retalhos=retalhos)


def encaixe(partes, info, so=None):
    q = Pecas(partes)
    r = Raios(q)
    saida = []
    for nome, f in regras.items():
        if so is None or nome in so: saida += f(q, r, info) if f is pisos else f(q, r)
    return saida
