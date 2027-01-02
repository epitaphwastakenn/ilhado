import math, os, re, sys, time
import numpy as np
from OFICINA_nucleo import Malha, cascas, raiz
from OFICINA_retrato import paleta

encosto = 0.02
verde = ('Leaf', 'Grass', 'Meadow', 'Moss', 'Bark', 'Palm', 'Fern', 'Flower', 'Petal', 'Mushroom', 'Lume', 'Veil', 'Crystal', 'Blossom', 'Bush', 'Jungle', 'Crop', 'Fruit', 'Vine', 'Kelp', 'Coral')
pontas_livres = ('ant_ninho', 'trampolim', 'tu_toco', 'ventilador_teto', 'cacamba', 'luneta', 'telescopio', 'nav_lancha', 'covo', 'banheira', 'torneira', 'pia', 'chuveiro', 'ducha', 'sinuca', 'escultura', 'estatua', 'mangueira', 'chafariz', 'bote', 'canoa', 'remo', 'empilhadeira', 'gerador', 'lenha', 'pilha', 'tora', 'varinha', 'vara_pesca', 'antena', 'bandeira', 'mastro', 'picadeiro', 'galho', 'toalha', 'coqueiro', 'planta', 'vaso', 'arvore', 'samambaia', 'flor', 'baleia', 'mostrador', 'mesa_cirurgia')


def solo(info, X, Z):
    X, Z = np.asarray(X, float), np.asarray(Z, float)
    y, r = np.zeros_like(X), info.get('relevo')
    if r:
        m = np.asarray(r['y'], float)
        u, v = np.clip((X - r['x0']) / r['passo'], 0, m.shape[0] - 1.001), np.clip((Z - r['z0']) / r['passo'], 0, m.shape[1] - 1.001)
        i, j = u.astype(int), v.astype(int)
        u, v = u - i, v - j
        y = m[i, j] * (1 - u) * (1 - v) + m[i + 1, j] * u * (1 - v) + m[i, j + 1] * (1 - u) * v + m[i + 1, j + 1] * u * v
    for cx, cz, hx, hz, fundo, borda, yaw in info.get('covas', ()):
        a = math.radians(yaw)
        u, v = (X - cx) * math.cos(a) - (Z - cz) * math.sin(a), (X - cx) * math.sin(a) + (Z - cz) * math.cos(a)
        k = np.clip(1 - np.hypot(np.maximum(0, np.abs(u) - hx), np.maximum(0, np.abs(v) - hz)) / max(borda, 0.01), 0, 1)
        f = fundo * k * k * (3 - 2 * k)
        y = np.where(np.abs(f) > np.abs(y), f, y)
    return y


class Cena:
    def __init__(self, partes, info=None, tipos=('malha', 'brilho', 'vidro', 'terra'), proprias=None):
        T, C, Q, cores, self.nomes, minha = [], [], [], {}, [], []
        for onde, q in enumerate(partes):
            if q.campos[0] not in tipos or not len(q.tris) or any(f in q.nome for f in ('.chama', '_noite', '.noite')): continue
            de = np.array([cores.setdefault(c, len(cores)) for c in q.cores])
            T.append(q.pontos[q.tris])
            C.append(de[q.cor[q.tris[:, 0]]])
            Q.append(np.full(len(q.tris), len(self.nomes)))
            self.nomes.append(q.nome)
            minha.append(proprias is None or onde < proprias)
        self.info, self.cores = info or {}, list(cores)
        self.corpos = [q for q in partes if q.campos[0] == 'solido' and len(q.tris)]
        T, C, Q = np.concatenate(T), np.concatenate(C), np.concatenate(Q)
        n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
        A = np.linalg.norm(n, axis=1)
        ok = A > 1e-7
        self.T, self.C, self.Q, self.N, self.A = T[ok], C[ok], Q[ok], n[ok] / A[ok, None], A[ok] / 2
        self.g, self.n = cascas(self.T, self.Q)
        self.ordem = np.argsort(self.g, kind='stable')
        self.inicio = np.searchsorted(self.g[self.ordem], np.arange(self.n + 1))
        self.area = np.bincount(self.g, self.A, self.n)
        self.lo, self.hi = np.full((self.n, 3), np.inf), np.full((self.n, 3), -np.inf)
        np.minimum.at(self.lo, self.g, self.T.min(axis=1))
        np.maximum.at(self.hi, self.g, self.T.max(axis=1))
        self.minha = np.array(minha)
        self.parte = self.Q[self.ordem[self.inicio[:-1]]]
        peso = np.zeros((self.n, len(self.cores)), np.float32)
        np.add.at(peso, (self.g, self.C), self.A)
        self.tom = peso.argmax(axis=1)
        self.malha = Malha(self.T, self.g)
        self.movel, self.solto = self.moveis(), np.zeros(self.n, bool)

    def moveis(self):
        dono, vol = np.full(self.n, -1), np.full(self.n, np.inf)
        meio = (self.lo + self.hi) / 2
        for i, q in enumerate(self.info.get('itens', ())):
            a, c, h = math.radians(q['yaw']), np.array(q['centro']), np.array(q['meio']) + 0.03
            d = meio - c
            x, z = d[:, 0] * math.cos(a) - d[:, 2] * math.sin(a), d[:, 0] * math.sin(a) + d[:, 2] * math.cos(a)
            v = h.prod()
            m = (np.abs(x) < h[0]) & (np.abs(d[:, 1]) < h[1]) & (np.abs(z) < h[2]) & (v < vol) & (np.linalg.norm(self.hi - self.lo, axis=1) < np.linalg.norm(h) * 2.1)
            dono[m], vol[m] = i, v
        return dono

    def ts(self, i): return self.ordem[self.inicio[i]:self.inicio[i + 1]]

    def nome(self, i): return self.info['itens'][self.movel[i]]['nome'] if self.movel[i] >= 0 else ''

    def cor(self, i): return self.cores[self.tom[i]]

    def diz(self, i):
        d = self.hi[i] - self.lo[i]
        m = self.nome(i)
        return '%s%s %s (%.2f x %.2f x %.2f)' % (m + ' em ' if m else '', self.nomes[self.parte[i]].split(';')[-1], self.cor(i), *d)

    def solo(self, X, Z):
        X, Z = np.asarray(X, float), np.asarray(Z, float)
        if len(self.info.get('covas', ())) < 12: return solo(self.info, X, Z)
        if not hasattr(self, 'mapa'):
            passo = 0.2
            x, z = (np.arange(self.lo[:, i].min() - 12, self.hi[:, i].max() + 12, passo) for i in (0, 2))
            y = solo(dict(self.info, covas=()), *np.meshgrid(x, z, indexing='ij'))
            for q in self.info['covas']:
                r = math.hypot(q[2], q[3]) + q[5] + passo
                a, b, c, d = np.searchsorted(x, q[0] - r), np.searchsorted(x, q[0] + r), np.searchsorted(z, q[1] - r), np.searchsorted(z, q[1] + r)
                if a == b or c == d: continue
                f = solo(dict(covas=(q,)), *np.meshgrid(x[a:b], z[c:d], indexing='ij'))
                m = np.abs(f) > np.abs(y[a:b, c:d])
                y[a:b, c:d][m] = f[m]
            self.mapa = x[0], z[0], passo, y
        x0, z0, passo, y = self.mapa
        u, v = np.clip((X - x0) / passo, 0, y.shape[0] - 1.001), np.clip((Z - z0) / passo, 0, y.shape[1] - 1.001)
        i, j = u.astype(int), v.astype(int)
        u, v = u - i, v - j
        return y[i, j] * (1 - u) * (1 - v) + y[i + 1, j] * u * (1 - v) + y[i, j + 1] * (1 - u) * v + y[i + 1, j + 1] * u * v


def chega_no_chao(c):
    raiz_ = np.zeros(c.n, bool)
    P = c.T.reshape(-1, 3)
    m = P[:, 1] < c.solo(P[:, 0], P[:, 2]) + 0.03
    raiz_[np.repeat(c.g, 3)[m]] = True
    raiz_ |= np.array([q == 'malha;apoio' or q.startswith('terra;') for q in c.nomes])[c.parte]
    agua = c.info.get('agua')
    if agua is not None: raiz_ |= (c.lo[:, 1] < agua + 0.05) & (c.hi[:, 1] > agua - 0.4)
    return raiz_


def liga(c):
    par, _, _ = c.malha.contatos(encosto)
    return junta_pares(c.n, par)


def planas(c):
    if hasattr(c, 'plana'): return c.plana
    prim = c.ordem[c.inicio[:-1]]
    n, d = c.N[prim], np.einsum('ij,ij->i', c.N[prim], c.T[prim, 0])
    fora = np.abs(np.einsum('tij,tj->ti', c.T, n[c.g]) - d[c.g][:, None]).max(axis=1)
    torta = np.einsum('ij,ij->i', c.N, n[c.g]) < 0.999
    ruim = np.bincount(c.g, (fora > 0.003) | torta, c.n) > 0
    c.plana, c.face = ~ruim, n
    return c.plana


def natural(c):
    v = np.array([q.startswith(verde) or q in ('BushGreen', 'TreantBark', 'Soil', 'AshBark') for q in c.cores])
    jardim = np.array([q.split(';')[-1].startswith('verde') for q in c.nomes])
    return v[c.tom] | jardim[c.parte]


def apoio(c, P, n, longe=0.09):
    k, _ = c.malha.raios(P + n * 0.002, -n * (longe + 0.002), c.g_de)
    return np.isfinite(k)


def junta_pares(n, par):
    pai = np.arange(n)
    while True:
        antes = pai.copy()
        np.minimum.at(pai, par[:, 0], pai[par[:, 1]])
        np.minimum.at(pai, par[:, 1], pai[par[:, 0]])
        pai = pai[pai]
        if (pai == antes).all(): return pai


def pontos_de(c, q, quantos=160):
    ts = np.concatenate([c.ts(i) for i in q])
    passo = max(c.A[ts].sum() / quantos, 1e-5)
    _, P, _ = amostras(c.T[ts], c.A[ts], passo, 60)
    V = c.T[ts].reshape(-1, 3)
    return np.concatenate((P, V[np.linspace(0, len(V) - 1, min(len(V), quantos)).astype(int)]))


rosa_ventos = np.array([(math.cos(a) * math.cos(e), math.sin(e), math.sin(a) * math.cos(e)) for e in (-0.9, -0.35, 0.1, 0.5, 1.0) for a in np.arange(0, 6.2, math.pi / 6)])


def a_vista(c, P, longe=0.7, minimo=0.06):
    P = np.atleast_2d(P)
    m = len(rosa_ventos)
    k, _ = c.malha.raios(np.repeat(P, m, axis=0) + np.tile(rosa_ventos, (len(P), 1)) * 0.03, np.tile(rosa_ventos * longe, (len(P), 1)))
    return (~np.isfinite(k)).reshape(-1, m).mean(axis=1) >= minimo


def soltos(c):
    comp, chao = liga(c), chega_no_chao(c)
    flat, mato = planas(c), natural(c)
    com_chao = np.zeros(c.n, bool)
    com_chao[comp[chao]] = True
    c.solto = ~com_chao[comp]
    vistos, saida = np.where(c.solto & c.minha[c.parte])[0], []
    if not len(vistos): return []
    preso = ~c.solto[c.g]
    firme, gf = Malha(c.T[preso], c.g[preso]) if preso.any() else c.malha, c.g[preso]
    m = np.isin(c.g, vistos)
    ordem = np.full(c.n, -1)
    ordem[vistos] = np.arange(len(vistos))
    juntas = junta_pares(len(vistos), Malha(c.T[m], ordem[c.g[m]]).contatos(0.12)[0])
    grupos = {}
    for i, j in zip(vistos, juntas): grupos.setdefault(j, []).append(i)
    lista = []
    for q in grupos.values():
        q = np.array(q)
        q = q[~(flat[q] | mato[q] & (np.linalg.norm(c.hi[q] - c.lo[q], axis=1) < 1.0))]
        if len(q): lista.append((q, pontos_de(c, q)))
    if not lista: return []
    onde = np.concatenate([np.full(len(P), i) for i, (_, P) in enumerate(lista)])
    P = np.concatenate([P for _, P in lista])
    d, tri = firme.perto(P, 1.5)
    terra = np.maximum(P[:, 1] - c.solo(P[:, 0], P[:, 2]), 0)
    d2, quem = np.minimum(d, terra), np.where(terra < d, -2, np.where(tri >= 0, gf[np.maximum(tri, 0)] if len(gf) else -1, -1))
    dentro, visto = firme.dentro(P), a_vista(c, P)
    for i, (q, _) in enumerate(lista):
        m = np.where(onde == i)[0]
        t = np.linalg.norm(c.hi[q].max(axis=0) - c.lo[q].min(axis=0))
        j = m[d2[m].argmin()]
        neon = c.cor(q[0]) in ('Neon', 'LumeCyan', 'LumeViolet')
        if t < 0.25 and d[j] < 0.15 and quem[j] >= 0 and mato[quem[j]]: continue
        if t < 0.05 or d2[j] < (0.07 if neon else 0.04 if t > 0.8 else 0.05 if t > 0.3 else 0.08) or dentro[m].mean() > 0.6 or visto[m].mean() < 0.15 or not visto[m[d2[m] < d2[j] + 0.03]].any(): continue
        maior = q[c.area[q].argmax()]
        saida.append(('NADA SEGURA (1)', float(d2[j]), *P[j], '%s%s esta solto no ar, a %s' % (c.diz(maior), ' e mais %d pecas' % (len(q) - 1) if len(q) > 1 else '', 'mais de 1,5 m de tudo' if quem[j] == -1 else '%.0f cm de %s' % (d2[j] * 100, 'chao' if quem[j] == -2 else c.diz(quem[j])))))
    return saida


def livre_por_nome(c, i, E):
    if any(q in c.nome(i) for q in pontas_livres): return True
    if not hasattr(c, 'soltas_'): c.soltas_ = np.array([(*q['centro'], np.linalg.norm(q['meio']) + 0.15) for q in c.info.get('itens', ()) if any(x in q['nome'] for x in pontas_livres)], float).reshape(-1, 4)
    return bool((np.linalg.norm(c.soltas_[:, :3] - E, axis=1) < c.soltas_[:, 3]).any())


def apoios(c, i):
    P = pontos_de(c, [i], 500)
    d, _ = c.malha.perto(P, encosto + 0.005, i)
    ok = np.isfinite(d) | (P[:, 1] < c.solo(P[:, 0], P[:, 2]) + 0.04)
    ok[~ok] = c.malha.dentro(P[~ok], i)
    return P[ok]


def pontas(c):
    v, mato, saida = c.malha.varas(encosto), natural(c), []
    tam, ja = c.hi - c.lo, {}
    fina = (v[:, 0] > 0) & (v[:, 1] < 0.07)
    de_grossa = np.where(~fina[c.g])[0]
    grossa = Malha(c.T[de_grossa], c.g[de_grossa])
    livres = np.array(c.info.get('livres', ())).reshape(-1, 3)
    for lado in (0, 1):
        o = 2 + lado * 8
        E, u, solta = v[:, o:o + 3], v[:, o + 3:o + 6], v[:, o + 6]
        c0 = np.where((v[:, 0] > 0) & (solta > 0.05) & ~mato & c.minha[c.parte])[0]
        if not len(c0): continue
        sobe = np.where((u[:, 1] > 0.85) & (v[:, 1] >= 0.05) & (v[:, 0] >= 1.5) & (tam[:, 1] > 1.8) & ~mato)[0]
        sobe = sobe[(grossa.perto(E[sobe], 0.05, sobe)[1] < 0)] if len(sobe) else sobe
        k, t = grossa.raios(E[sobe] + (0, 0.002, 0), np.tile((0, 1.6, 0), (len(sobe), 1)), sobe)
        for i, kk, tt in zip(sobe, k, t):
            if not np.isfinite(kk): continue
            tt = de_grossa[tt]
            g = c.g[tt]
            larga = np.sort(tam[g])[1] > 0.8 or c.cores[c.C[tt]].endswith(('Roof', 'Palha')) or 'Hay' in c.cores[c.C[tt]]
            if larga and v[g, 0] == 0 and c.N[tt, 1] < 0.3 and (c.movel[i] < 0 or c.movel[g] == c.movel[i]) and a_vista(c, E[i])[0]: saida.append(('PILAR NAO CHEGA NO TETO (1)', kk * 1.6, *E[i], '%s acaba %.2f m abaixo de %s' % (c.diz(i), kk * 1.6, c.diz(g))))
        corda = np.array([q in ('Rope', 'RopeDark') for q in c.cores])[c.tom]
        for i in np.where(corda & (v[:, 0] > 0.5) & (v[:, 1] < 0.12) & (u[:, 1] < -0.2) & (u[:, 1] > -0.97))[0]:
            if livre_por_nome(c, i, E[i]): continue
            meio = E[i] - u[i] * 0.25
            k, t = c.malha.raios(meio[None], (u[i] * 0.4)[None], i)
            bate = np.isfinite(k[0]) and c.N[t[0], 1] > 0.9 and np.sort(tam[c.g[t[0]]])[1] > 0.6
            P = meio + u[i] * 0.4 * (k[0] if np.isfinite(k[0]) else 1)
            terra = P[1] < c.solo(P[0], P[2]) + 0.03
            if not bate and not terra: continue
            perto = c.malha.contatos_de(P, 0.09)
            if any(g != i and tam[g].max() < 0.6 and c.movel[g] != c.movel[i] or g != i and tam[g].max() < 0.35 for g in perto) or not a_vista(c, P + (0, 0.05, 0))[0]: continue
            saida.append(('CORDA ACABA NO CHAO (1)', v[i, 0], *P, '%s entra no chao sem olhal, estaca nem cabeco' % c.diz(i)))
        resto = c0[(np.abs(u[c0, 1]) <= 0.85) & (v[c0, 0] >= 0.4) & (v[c0, 1] > 0.013) & (v[c0, 1] < 0.5) & ~planas(c)[c0] & ~((v[c0, 1] > 0.08) & (tam[c0, 1] < 0.12))]
        resto = resto[a_vista(c, E[resto])] if len(resto) else resto
        for i in resto:
            if livre_por_nome(c, i, E[i]) or c.solto[i] or len(livres) and np.linalg.norm(livres - E[i], axis=1).min() < 0.25: continue
            if abs(u[i, 1]) > 0.3 and c.cor(i).startswith(('Cloth', 'Canvas', 'Khaki')): continue
            if i not in ja: ja[i] = apoios(c, i)
            if not len(ja[i]): continue
            L, s = v[i, 0], float(np.linalg.norm(ja[i] - E[i], axis=1).min())
            s2 = float(np.linalg.norm(ja[i] - v[i, 2 + (1 - lado) * 8:5 + (1 - lado) * 8], axis=1).min())
            if s < max(0.1, v[i, 1]) or min(s, s2) > 0.25 * L and not corda[i] or np.linalg.norm(v[i, 2:5] - v[i, 10:13]) < 0.6 * L: continue
            fio = v[i, 1] < 0.1 and (corda[i] or L > 2.5 and c.cor(i) in ('Black', 'MetalDark', 'ClothBlack'))
            if fio and s > 0.2 or s >= 0.45 * L and L >= 0.5 and s > 0.3: saida.append(('PONTA NO AR (1)', s, *E[i], '%s: esta ponta passa %.2f m do ultimo apoio (%.2f m de comprido)' % (c.diz(i), s, L)))
            else:
                d = np.array([u[i], *(u[i] + w for w in np.array(((0.2, 0, 0), (-0.2, 0, 0), (0, 0.2, 0), (0, -0.2, 0), (0, 0, 0.2), (0, 0, -0.2))))]) * 0.22
                k, t = c.malha.raios(np.tile(E[i], (7, 1)), d, i)
                if (s > 0.2 * L or s > 0.4) and np.isfinite(k[0]) and np.isfinite(k).sum() >= 4: saida.append(('QUASE CHEGA (1)', k[0] * 0.22, *E[i], '%s: a ponta para a %.0f cm de %s' % (c.diz(i), k[0] * 22, c.diz(c.g[t[0]]))))
    return saida


def amostras(T, A, passo=0.05, teto=12):
    n = np.clip(np.ceil(A / passo), 1, teto).astype(int)
    q = np.repeat(np.arange(len(T)), n)
    k = np.arange(len(q)) - np.repeat(np.cumsum(n) - n, n)
    a, b = np.modf((k + 0.5) * 0.7548776662)[0], np.modf((k + 0.5) * 0.5698402910)[0]
    um = n[q] == 1
    a[um] = b[um] = 1 / 3
    vira = a + b > 1
    a[vira], b[vira] = 1 - a[vira], 1 - b[vira]
    return q, T[q, 0] + (T[q, 1] - T[q, 0]) * a[:, None] + (T[q, 2] - T[q, 0]) * b[:, None], A[q] / n[q]


def em_solido(c, E):
    from OFICINA_confere import planos
    if not hasattr(c, 'solidos'): c.solidos = [(q.pontos.min(axis=0), q.pontos.max(axis=0), *planos(q)) for q in c.corpos]
    preso = np.zeros(len(E), bool)
    for lo, hi, n, d in c.solidos:
        m = np.where(~preso & np.all((E > lo) & (E < hi), axis=1))[0]
        if len(m): preso[m] = np.all(E[m] @ n.T < d - 0.02, axis=1)
    return preso


def olho_vale(c, E):
    ok = np.zeros(len(E), bool)
    k, t = c.malha.raios(E, np.tile((0, -2.1, 0), (len(E), 1)))
    y = c.solo(E[:, 0], E[:, 2])
    alto = np.where(np.isfinite(k), k * 2.1, 9)
    piso = np.isfinite(k) & (c.N[t, 1] > 0.7) & (alto > 0.9)
    terra = (E[:, 1] - y < 2.1) & (E[:, 1] - y > 0.9) & (E[:, 1] - y < alto)
    agua = c.info.get('agua')
    if agua is not None: terra |= (E[:, 1] - agua < 1.9) & (E[:, 1] - agua > 0.1) & (y < agua) & (E[:, 1] - agua < alto)
    ok = piso | terra
    if ok.any():
        k, t = c.malha.raios(E[ok], np.tile((0, 60.0, 0), (int(ok.sum()), 1)))
        t = np.maximum(t, 0)
        morro = np.array([q.startswith('terra') for q in c.nomes])[c.parte[c.g[t]]]
        ok[ok] = ~(np.isfinite(k) & morro)
    ok[ok] = ~np.isfinite(c.malha.perto(E[ok], 0.3)[0])
    ok[ok] = ~c.malha.dentro(E[ok])
    ok[ok] = ~em_solido(c, E[ok])
    q, m = np.where(ok)[0], len(rosa_ventos)
    if len(q):
        D = np.tile(rosa_ventos * 30, (len(q), 1))
        k, t = c.malha.raios(np.repeat(E[q], m, axis=0), D)
        bate = np.isfinite(k)
        costas = bate & (np.einsum('ij,ij->i', c.N[np.maximum(t, 0)], D) > 0)
        ok[q] = costas.reshape(-1, m).sum(axis=1) < 0.3 * np.maximum(bate.reshape(-1, m).sum(axis=1), 1)
    return ok


def avessos(c, minimo=0.05):
    serve = np.where((c.A > 2e-5) & c.minha[c.Q])[0]
    q, P, peso = amostras(c.T[serve], c.A[serve])
    q = serve[q]
    m = P[:, 1] > c.solo(P[:, 0], P[:, 2]) - 0.005
    q, P, peso = q[m], P[m], peso[m]
    visto, onde = np.zeros(len(q), bool), np.zeros((len(q), 3))
    n = c.N[q]
    a = np.where(np.abs(n[:, 1:2]) > 0.9, np.array([[1.0, 0, 0]]), np.array([[0, 1.0, 0]]))
    a = np.cross(a, n)
    a /= np.linalg.norm(a, axis=1)[:, None]
    b = np.cross(n, a)
    for i in range(14):
        r, w = math.sqrt((i + 0.5) / 15), i * 2.399963
        falta = np.where(~visto)[0]
        d = a[falta] * (r * math.cos(w)) + b[falta] * (r * math.sin(w)) - n[falta] * math.sqrt(1 - r * r)
        k, _ = c.malha.raios(P[falta] + n[falta] * 0.0002, d * 7.0, q[falta], 1)
        k = np.where(np.isfinite(k), k, 1.0) * 7.0
        for longe in (0.8, 1.6, 3.0, 5.0, 6.9):
            m = (k > longe) & ~visto[falta]
            if not m.any(): continue
            E = P[falta[m]] + d[m] * longe
            ok = olho_vale(c, E)
            visto[falta[m][ok]], onde[falta[m][ok]] = True, E[ok]
    m = np.where(visto)[0]
    if len(m):
        d = P[m] - onde[m]
        d /= np.linalg.norm(d, axis=1)[:, None]
        k, t = c.malha.raios(P[m] + d * 0.0005, d * 0.5, None, 2)
        t = np.maximum(t, 0)
        tons = paleta()
        tom = np.array([tons.get(x, (128.0, 128.0, 128.0)) for x in c.cores], float)
        visto[m[np.isfinite(k) & ((k < 0.4) | (k < 0.2) & (np.linalg.norm(tom[c.C[t]] - tom[c.C[q[m]]], axis=1) < 45))]] = False
    mato, saida = natural(c), []
    lado = np.column_stack((c.g[q], np.round(c.N[q] * 4).astype(int)))
    _, face = np.unique(lado, axis=0, return_inverse=True)
    face = face.ravel()
    achado, inteiro = np.bincount(face, peso * visto), np.bincount(face, peso)
    pouco = (achado < 0.35 * inteiro) | (achado < 0.03)
    visto &= ~pouco[face]
    soma, tot = np.bincount(c.g[q], peso * visto, c.n), np.bincount(c.g[q], peso, c.n)
    c.avesso = soma
    v = c.malha.varas(encosto)
    fina = (v[:, 0] > 0) & (v[:, 1] < 0.085)
    vidro = planas(c) & np.array([q in ('Glass', 'Frost') for q in c.cores])[c.tom] | np.array([q.startswith(('vidro', 'brilho')) for q in c.nomes])[c.parte]
    for i in np.where((soma > np.where(c.movel >= 0, minimo, 0.12)) & ((soma > tot * 0.1) | (soma > 1.5)) & ~fina & ~mato & ~vidro)[0]:
        m = np.where(visto & (c.g[q] == i))[0]
        j = m[np.linalg.norm(P[m] - np.median(P[m], axis=0), axis=1).argmin()]
        saida.append(('FACE QUE FALTA (3)', soma[i], *P[j], '%s: %.2f m2 vistos pelo avesso (%.0f%%)' % (c.diz(i), soma[i], 100 * soma[i] / tot[i]), tuple(onde[j])))
    return saida


def textos(c):
    flat, n = planas(c), c.face
    q = np.where(flat & (np.abs(n[:, 1]) < 0.75) & ~natural(c) & ~np.array([x in ('LogEnd', 'Glass', 'Frost') for x in c.cores])[c.tom])[0]
    if not len(q): return []
    tam = np.linalg.norm(c.hi[q] - c.lo[q], axis=1)
    q = q[(tam > 0.03) & (tam < 3)]
    prim = c.ordem[c.inicio[q]]
    d = np.einsum('ij,ij->i', n[q], c.T[prim, 0])
    chave = np.column_stack((c.parte[q], c.tom[q], np.round(n[q] * 50), np.round(d * 200))).astype(int)
    grupos, saida = {}, []
    for i, k in zip(q, map(tuple, chave)): grupos.setdefault(k, []).append(i)
    for lista in grupos.values():
        lista = np.array(lista)
        meio, livre = (c.lo[lista] + c.hi[lista]) / 2, np.ones(len(lista), bool)
        while livre.any():
            fila, junto = [np.where(livre)[0][0]], []
            livre[fila[0]] = False
            while fila:
                i = fila.pop()
                junto.append(i)
                vao = np.maximum(np.maximum(c.lo[lista] - c.hi[lista[i]], c.lo[lista[i]] - c.hi[lista]), 0).max(axis=1)
                novos = np.where(livre & (vao < 0.35))[0]
                livre[novos] = False
                fila += list(novos)
            g = lista[junto]
            tris = np.array([c.inicio[i + 1] - c.inicio[i] for i in g])
            if len(g) < 3 or tris.mean() < 3.2 or (tris == 2).mean() > 0.7: continue
            ts = np.concatenate([c.ts(i) for i in g])
            T, nn = c.T[ts], n[g[0]]
            P = np.concatenate([T.mean(axis=1)[:, None], T.mean(axis=1)[:, None] * 0.12 + T * 0.88], axis=1)
            k, _ = c.malha.raios(P.reshape(-1, 3) - nn * 0.0005, np.tile(-nn * 0.1, (len(ts) * 4, 1)))
            sem = ~np.isfinite(k).reshape(-1, 4)
            fora = (sem.mean(axis=1) * c.A[ts]).sum() / c.A[ts].sum()
            if fora < 0.02: continue
            lo, hi = c.lo[g].min(axis=0), c.hi[g].max(axis=0)
            pior = P[sem][0]
            letras = len({int(c.g[t]) for t, m in zip(ts, sem.any(axis=1)) if m})
            saida.append(('TEXTO FORA DA PLACA (4)', fora, *pior, '%s %s, letreiro de %.2f x %.2f m com %d desenhos: %d tem parte sem nada atras (%.0f%% da area)' % (c.nomes[c.parte[g[0]]].split(';')[-1], c.cor(g[0]), np.hypot(hi[0] - lo[0], hi[2] - lo[2]), hi[1] - lo[1], len(g), letras, fora * 100), tuple(pior + nn * 2.5)))
    return saida


def assoalhos(c):
    v, saida, tam = c.malha.varas(encosto), [], c.hi - c.lo
    A, B, reta = v[:, 2:5], v[:, 10:13], v[:, 0]
    d = B - A
    L = np.linalg.norm(d, axis=1)
    c0 = np.where((v[:, 0] > 0.5) & (L > v[:, 0] * 0.93) & ~natural(c))[0]
    if not len(c0): return []
    quem, k, t = c.malha.furos(A[c0], d[c0])
    i, g = c0[quem], c.g[t]
    m = g != i
    i, k, t, g = i[m], k[m], t[m], g[m]
    u = d[i] / L[i][:, None]
    telha = np.array(['Roof' in x or 'Hay' in x for x in c.cores])[c.tom]
    larga = np.sort(tam[g], axis=1)[:, 1]
    chao = (np.abs(u[:, 1]) > 0.25) & (np.abs(u[:, 1]) < 0.94) & (np.abs(c.N[t, 1]) > 0.95) & (larga > 0.9) & ~telha[i] & ~telha[g]
    vistos = set()
    for j in np.where(chao)[0]:
        cima = (1 - k[j] if u[j, 1] > 0 else k[j]) * L[i[j]]
        ponta = B[i[j]] if u[j, 1] > 0 else A[i[j]]
        baixo = L[i[j]] - cima
        if cima < 0.1 or v[i[j], 8 if u[j, 1] < 0 else 16] < 0.05 or baixo < 0.2 or c.N[t[j], 1] < 0.5 or i[j] in vistos: continue
        if c.malha.dentro(ponta[None], i[j])[0] or not a_vista(c, ponta)[0] or c.movel[i[j]] >= 0 and c.movel[i[j]] == c.movel[g[j]]: continue
        vistos.add(i[j])
        P = A[i[j]] + d[i[j]] * k[j]
        saida.append(('FURA O PISO (11)', cima, *P, '%s sai %.2f m por cima de %s' % (c.diz(i[j]), cima, c.diz(g[j]))))
    lado = (np.abs(u[:, 1]) < 0.35) & (np.abs(c.N[t, 1]) < 0.75) & (v[g, 0] == 0) & (larga > 0.6)
    for x in np.unique(i[lado]):
        m = np.where(lado & (i == x))[0]
        a, b = k[m].min() * L[x], (1 - k[m].max()) * L[x]
        if min(a, b) < 0.05 or max(a, b) < 0.08 or max(a, b) > 1.2 or tam[g[m]].max() < 1.2 * L[x] or (k[m].max() - k[m].min()) * L[x] < 0.4 or x in vistos: continue
        if c.parte[g[m]].min() != c.parte[g[m]].max(): continue
        E = np.array([A[x], B[x]])
        if np.isfinite(c.malha.raios(E + (0, 0.02, 0), np.tile((0, 1.2, 0), (2, 1)), x)[0]).any() or c.malha.dentro(E, x).any() or not a_vista(c, E).all(): continue
        saida.append(('ATRAVESSA DOS DOIS LADOS (11)', max(a, b), *(E[0] if a > b else E[1]), '%s passa %.2f e %.2f m para fora de %s' % (c.diz(x), a, b, c.diz(g[m[0]]))))
    return saida


def cruzados(c):
    v, saida, tam, mato = c.malha.varas(encosto), [], c.hi - c.lo, natural(c)
    par, onde, dist = c.malha.contatos(0.001)
    i, j = par[:, 0], par[:, 1]
    A, B = v[:, 2:5], v[:, 10:13]
    d = B - A
    L = np.maximum(np.linalg.norm(d, axis=1), 1e-6)
    u = d / L[:, None]
    reta = L > v[:, 0] * 0.93
    ok = reta[i] & reta[j] & (v[i, 0] > 0.8) & (v[j, 0] > 0.8) & (np.abs(u[i, 1]) < 0.75) & (np.abs(u[j, 1]) < 0.75) & (c.parte[i] != c.parte[j]) & ~mato[i] & ~mato[j] & (np.abs(np.einsum('ij,ij->i', u[i], u[j])) < 0.97) & (v[i, 1] < 0.2) & (v[j, 1] < 0.2)
    for x, y, p in zip(i[ok], j[ok], onde[ok]):
        folga = [min((p - A[q]) @ u[q], L[q] - (p - A[q]) @ u[q]) for q in (x, y)]
        if min(folga) < 0.12 or not a_vista(c, p + (0, 0.1, 0))[0]: continue
        k, t = c.malha.raios(np.array([p]) - (0, 0.12, 0), np.array([(0, -1.4, 0)]))
        if not np.isfinite(k[0]) or k[0] < 0.25 or c.N[t[0], 1] < 0.6: continue
        saida.append(('UM CRUZA O OUTRO (11)', min(folga), *p, '%s atravessa %s' % (c.diz(x), c.diz(y))))
    return saida


def paredes(c):
    saida, itens = [], c.info.get('itens', ())
    estrutura = (c.movel < 0) & (np.sort(c.hi - c.lo, axis=1)[:, 1] > 1.2) & ~natural(c)
    if not estrutura.any() or not len(itens): return []
    m = estrutura[c.g]
    dura, gd, Nd = Malha(c.T[m], c.g[m]), c.g[m], c.N[m]
    for q, it in enumerate(itens):
        meus = np.where(c.movel == q)[0]
        if not len(meus): continue
        P = pontos_de(c, meus, 260)
        O = np.array(it['centro'], float)
        a = math.radians(it['yaw'])
        O = O + np.array((math.sin(a), 0, math.cos(a))) * min(it['meio'][2] * 0.5, 0.2)
        if dura.dentro(O[None])[0]: O = P[np.linalg.norm(P - O, axis=1).argmin()]
        quem, k, t = dura.furos(np.tile(O, (len(P), 1)), P - O)
        if not len(quem): continue
        deita = np.abs(Nd[t, 1]) < 0.4
        fora = np.bincount(quem[deita], minlength=len(P))
        ult = np.zeros(len(P))
        np.maximum.at(ult, quem[deita], k[deita])
        alem = (1 - ult) * np.linalg.norm(P - O, axis=1)
        ruim = (fora >= 2) & (alem > 0.05)
        ruim[ruim] = ~dura.dentro(P[ruim])
        ruim[ruim] = a_vista(c, P[ruim])
        if ruim.mean() < 0.03 or ruim.sum() < 4: continue
        j = np.where(ruim)[0][alem[ruim].argmax()]
        w = t[deita][quem[deita] == j][0]
        saida.append(('SAI DO OUTRO LADO DA PAREDE (11)', alem[j], *P[j], '%s em %s: %.0f%% da peca passa ate %.2f m para o outro lado de %s' % (it['nome'], it['sala'], ruim.mean() * 100, alem[j], c.diz(gd[w]))))
    return saida


def telhados(c):
    saida, tam = [], c.hi - c.lo
    larga = np.sort(tam, axis=1)[:, 1] > 1.0
    telha = np.array(['Roof' in q or 'Hay' in q or 'Tile' in q for q in c.cores])[c.C]
    inclina = np.where((np.abs(c.N[:, 1]) > 0.5) & (np.abs(c.N[:, 1]) < 0.985) & (c.N[:, 1] > 0) & larga[c.g] & (tam[c.g].max(axis=1) > 2) & (telha | (c.A > 1.0)) & (c.movel[c.g] < 0) & (c.lo[c.g, 1] > 1.2) & ~natural(c)[c.g])[0]
    if len(inclina):
        q, P, _ = amostras(c.T[inclina], c.A[inclina], 0.06, 400)
        q = inclina[q]
        n = c.N[q]
        h = np.cross(n, (0, 1.0, 0))
        h /= np.linalg.norm(h, axis=1)[:, None]
        achou = {}
        for s in (1, -1):
            D, base = h * s, P - n * 0.03
            quem, k, t = c.malha.furos(base, D * 1.2)
            g = c.g[t]
            ok = (g != c.g[q[quem]]) & (np.abs(c.N[t, 1]) < 0.2) & (tam[g, 1] > 1.2) & (c.movel[g] < 0)
            quem, k, t = quem[ok], k[ok] * 1.2, t[ok]
            entra = np.einsum('ij,ij->i', c.N[t], D[quem]) < -0.5
            for r in np.unique(quem):
                m = quem == r
                e, sai = k[m & entra], k[m & ~entra]
                if not len(e) or not len(sai) or not (sai > e.min()).any(): continue
                e, sai = e.min(), sai[sai > e.min()].min()
                if sai - e > 0.8: continue
                Q = base[r] + D[r] * (sai + 0.12)
                achou.setdefault((c.g[q[r]], c.g[t[m & entra][0]]), []).append((base[r], base[r] + D[r] * sai, Q))
        for (tel, par), l in achou.items():
            Q = np.array([x[2] for x in l])
            dd, tt = c.malha.perto(Q, 0.2)
            perto_tel = np.array([np.abs((Q[i] - c.T[c.ts(tel), 0]) * c.N[c.ts(tel)]).sum(axis=1).min() < 9 for i in range(len(Q))])
            k, t = c.malha.raios(Q + (0, 0.3, 0), np.tile((0, -0.6, 0), (len(Q), 1)))
            ok = np.isfinite(k) & (c.g[np.maximum(t, 0)] == tel) & ~c.malha.dentro(Q + (0, 0.3, 0)) & perto_tel
            X = np.array([x[1] for x in l])[ok]
            if len(X) < 3: continue
            corre = np.linalg.norm(X.max(axis=0) - X.min(axis=0))
            sobe = c.hi[par, 1] - X[:, 1].min()
            volta = np.array([x[0] - x[2] for x in l])[ok]
            k, t = c.malha.raios(Q[ok] + (0, 0.35, 0), volta)
            if corre < 0.5 or sobe < 0.35 or (np.isfinite(k) & (np.abs(c.N[np.maximum(t, 0), 1]) < 0.3)).mean() < 0.5: continue
            saida.append(('TELHADO ATRAVESSA PAREDE (10)', corre, *X[len(X) // 2], '%s corta %s em %.1f m e aparece dos dois lados' % (c.diz(tel), c.diz(par), corre)))
    pano = np.array([q.startswith(('Cloth', 'Canvas', 'Airliner')) for q in c.cores])[c.C]
    alvenaria = np.array([q.startswith(('Plaster', 'Castle', 'Concrete', 'Stone', 'White')) for q in c.cores])[c.C]
    base = np.where((c.N[:, 1] > 0.95) & ~pano & (c.movel[c.g] < 0) & ~telha & (c.T[:, 0, 1] > 2) & (c.area[c.g] > 0.4) & (np.sort(tam[c.g], axis=1)[:, 1] > 0.45) & ~natural(c)[c.g])[0]
    if len(base):
        q, P, w = amostras(c.T[base], c.A[base], 0.04, 200)
        q = base[q]
        k, t = c.malha.raios(P + (0, 0.02, 0), np.tile((0, 1.4, 0), (len(P), 1)), c.g[q])
        i = np.maximum(t, 0)
        ok = np.isfinite(k) & (k * 1.4 > 0.12) & (c.N[i, 1] < -0.3) & (c.N[i, 1] > -0.985) & larga[c.g[i]] & (c.area[c.g[i]] > 4) & ~alvenaria[i]
        ok[ok] = ~np.isfinite(c.malha.raios(P[ok] + np.column_stack((np.zeros(ok.sum()), k[ok] * 1.4 + 0.5, np.zeros(ok.sum()))), np.tile((0, 30.0, 0), (ok.sum(), 1)))[0])
        onde, volta = np.where(ok)[0], np.array([(math.cos(a), 0, math.sin(a)) for a in np.arange(0, 6.2, math.pi / 8)]) * 40
        if len(onde):
            aberto = (~np.isfinite(c.malha.raios(np.repeat(P[onde], 16, axis=0) + (0, 0.1, 0), np.tile(volta, (len(onde), 1)))[0])).reshape(-1, 16).mean(axis=1) > 0.12
            onde = onde[aberto]
        for i in np.unique(c.g[q[onde]]):
            m = onde[c.g[q[onde]] == i]
            if w[m].sum() < 0.3: continue
            j = m[k[m].argmax()]
            saida.append(('VAO ENTRE PAREDE E TELHADO (10)', w[m].sum(), *(P[j] + (0, 0.05, 0)), '%s: %.1f m2 abertos dos lados, com ate %.2f m ate %s' % (c.diz(i), w[m].sum(), k[j] * 1.4, c.diz(c.g[t[j]]))))
    topo = np.where((c.N[:, 1] > 0.6) & (tam[c.g, 1] > 1.3) & (np.sort(tam[c.g], axis=1)[:, 0] < 0.45) & (np.sort(tam[c.g], axis=1)[:, 1] > 0.45) & ~natural(c)[c.g] & (c.A > 0.003))[0]
    if len(topo):
        q, P, w = amostras(c.T[topo], c.A[topo], 0.02, 30)
        q = topo[q]
        k, t = c.malha.raios(P + (0, 0.01, 0), np.tile((0, 1.0, 0), (len(P), 1)), c.g[q])
        g = c.g[np.maximum(t, 0)]
        ok = np.isfinite(k) & (k > 0.05) & (c.N[np.maximum(t, 0), 1] < -0.3) & larga[g] & (P[:, 1] > c.hi[c.g[q], 1] - 0.9) & ((c.movel[c.g[q]] < 0) | (c.movel[c.g[q]] == c.movel[g]))
        ceu = np.zeros(len(P), bool)
        ceu[ok] = ~np.isfinite(c.malha.raios(P[ok] + (0, 0.02, 0) + np.column_stack((np.zeros(ok.sum()), k[ok] + 0.45, np.zeros(ok.sum()))), np.tile((0, 30.0, 0), (ok.sum(), 1)))[0])
        ok &= ceu
        ok[ok] = a_vista(c, P[ok] + (0, 0.03, 0), 0.6)
        volta = np.array([(math.cos(a), 0, math.sin(a)) for a in np.arange(0, 6.2, math.pi / 4)]) * 0.3
        onde = np.where(ok)[0]
        lado = np.isfinite(c.malha.raios(np.repeat(P[onde], 8, axis=0) + (0, 0.05, 0), np.tile(volta, (len(onde), 1)), np.repeat(c.g[q[onde]], 8))[0]).reshape(-1, 8).any(axis=1)
        ok[onde[lado]] = False
        for i in np.unique(c.g[q][ok]):
            m = ok & (c.g[q] == i)
            if w[m].sum() < 0.4 * w[c.g[q] == i].sum() or m.sum() < 2 or c.area[i] / 2 < 0.7 * tam[i, 1] * np.hypot(tam[i, 0], tam[i, 2]): continue
            j = np.where(m)[0][k[m].argmax()]
            saida.append(('PAREDE NAO CHEGA NO TELHADO (10)', k[j], *P[j], '%s: fresta de ate %.2f m ate %s' % (c.diz(i), k[j], c.diz(g[j]))))
    return saida


def pendurado(c):
    agua = c.info.get('agua')
    if agua is None: return []
    passo = 0.5
    lo, hi = c.lo.min(axis=0), c.hi.max(axis=0)
    X, Z = np.meshgrid(np.arange(lo[0], hi[0], passo), np.arange(lo[2], hi[2], passo), indexing='ij')
    forma = X.shape
    X, Z = X.ravel(), Z.ravel()
    sobre = c.solo(X, Z) < agua - 0.3
    cima = 3.2
    P = np.column_stack((X, np.full(len(X), agua + 0.04), Z))
    k, t = c.malha.raios(P, np.tile((0, cima, 0), (len(P), 1)))
    y = agua + 0.04 + k * cima
    grande = np.sort(c.hi - c.lo, axis=1)[:, 1] > 1.5
    piso = sobre & np.isfinite(k) & (k * cima > 0.12) & (c.N[np.maximum(t, 0), 1] < -0.8) & grande[c.g[np.maximum(t, 0)]] & (c.movel[c.g[np.maximum(t, 0)]] < 0)
    dentro = np.zeros(len(P), bool)
    dentro[sobre] = c.malha.dentro(P[sobre])
    piso &= ~dentro
    onde = np.where(piso)[0]
    if not len(onde): return []
    volta = np.array([(math.cos(a), 0, math.sin(a)) for a in np.arange(0, 6.2, math.pi / 8)]) * 3.0
    meio = np.column_stack((X[onde], np.maximum(agua + 0.08, (agua + y[onde]) / 2), Z[onde]))
    from scipy.ndimage import distance_transform_edt
    todo = np.column_stack((X, np.maximum(agua + 0.08, (agua + np.where(piso, y, agua + 1.0)) / 2), Z))
    firme = np.isfinite(c.malha.perto(todo, 0.34)[0]) | dentro | (c.solo(X, Z) > agua - 0.05)
    longe = distance_transform_edt(~firme.reshape(forma)).ravel() * passo
    sai = (~np.isfinite(c.malha.raios(np.repeat(meio, 16, axis=0), np.tile(volta * 14, (len(onde), 1)))[0])).reshape(-1, 16).any(axis=1)
    solto = np.zeros(len(P), bool)
    solto[onde[(longe[onde] > 2.4) & sai]] = True
    g = solto.reshape(forma)
    saida, visto = [], np.zeros(forma, bool)
    for a, b in np.argwhere(g):
        if visto[a, b]: continue
        fila, junto = [(a, b)], []
        visto[a, b] = True
        while fila:
            i, j = fila.pop()
            junto.append(i * forma[1] + j)
            for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                x, z = i + di, j + dj
                if 0 <= x < forma[0] and 0 <= z < forma[1] and g[x, z] and not visto[x, z]:
                    visto[x, z] = True
                    fila.append((x, z))
        if len(junto) * passo * passo < 4.0: continue
        m = junto[len(junto) // 2]
        saida.append(('PENDURADO SOBRE O MAR (16)', len(junto) * passo * passo, X[m], y[m], Z[m], '%s: %.0f m2 de piso a %.1f m da agua sem estaca, saia ou terreno por perto' % (c.diz(c.g[t[m]]), len(junto) * passo * passo, y[m] - agua)))
    return saida


def tudo(partes, info, so=None, proprias=None):
    c = Cena(partes, info, proprias=proprias)
    saida = []
    for nome, f in regras.items():
        if so is None or nome in so: saida += f(c)
    if saida and not c.minha.all():
        _, t = c.malha.perto(np.array([q[2:5] for q in saida], float), 0.6)
        saida = [q for q, k in zip(saida, t) if k < 0 or c.minha[c.Q[k]]]
    motivos = [m for m in info.get('motivos', ()) if m['regra'] == 'VAO' and m.get('motivo')]
    saida = [q for q in saida if not (q[0].startswith('VAO') and any(math.dist(m['p'], q[2:5]) <= m['raio'] for m in motivos))]
    return c, sorted(saida, key=lambda q: (q[0], -q[1]))


def trava(mapa): return [q[:6] for q in tudo(mapa.partes, mapa.info, None, mapa.info['proprias'])[1]]


class Solta:
    def __init__(self, nome, T, cores, cor):
        self.nome, self.campos, self.cores, self.pivo = nome, nome.split(';'), cores, np.zeros(3)
        self.pontos, self.tris, self.cor = np.asarray(T, float).reshape(-1, 3), np.arange(len(T) * 3).reshape(-1, 3), np.repeat(cor, 3)


def movel_sozinho(blocos, nome, onde='chao'):
    partes = []
    for b in blocos:
        for tag, k in b.kits.items():
            if not k.bm.is_valid or not len(k.bm.faces) or tag in ('a', 'c', 'mc', 'gn') or k.name.startswith('previa'): continue
            T, cor, nomes = [], [], {}
            for f in k.bm.faces:
                v = [tuple(q.co) for q in f.verts]
                for i in range(1, len(v) - 1):
                    T.append((v[0], v[i], v[i + 1]))
                    cor.append(nomes.setdefault(k.slots[f.material_index], len(nomes)))
            partes.append(Solta('malha;%s.%s' % (nome, tag), T, list(nomes), np.array(cor)))
    if not partes: return []
    P = np.concatenate([p.pontos for p in partes])
    lo, hi = P.min(axis=0), P.max(axis=0)
    apoio = {'parede': ((lo[0] - 1, lo[1] - 1, -0.3), (hi[0] + 1, hi[1] + 1, 0.0)), 'teto': ((lo[0] - 1, 0.0, lo[2] - 1), (hi[0] + 1, 0.3, hi[2] + 1))}.get(onde)
    info = dict(itens=[dict(nome=nome, sala='', centro=list((lo + hi) / 2), meio=list((hi - lo) / 2 + 0.01), yaw=0)])
    if apoio:
        a, b = np.array(apoio[0]), np.array(apoio[1])
        c = np.array([(x, y, z) for x in (a[0], b[0]) for y in (a[1], b[1]) for z in (a[2], b[2])])
        f = [(0, 1, 3), (0, 3, 2), (4, 6, 7), (4, 7, 5), (0, 4, 5), (0, 5, 1), (2, 3, 7), (2, 7, 6), (0, 2, 6), (0, 6, 4), (1, 5, 7), (1, 7, 3)]
        partes.append(Solta('malha;apoio', [[c[i] for i in t] for t in f], ['Concrete'], np.zeros(12, int)))
        info['relevo'] = dict(x0=-50, z0=-50, passo=100, y=[[lo[1] - 30] * 2] * 2)
    c = Cena(partes, info)
    saida = []
    for f in (soltos, pontas, textos): saida += f(c)
    return ['%s: %s em (%.2f %.2f %.2f): %s' % (nome, q[0], *q[2:5], q[5]) for q in saida]


def linhas(saida, juntas=True):
    grupos = {}
    for q in saida: grupos.setdefault((q[0], re.sub(r'[-\d.]+|_[-\d]+', '#', q[5]) if juntas else q[2:5]), []).append(q)
    for (regra, _), l in grupos.items(): yield regra, l


def principal():
    from ABISMO_leitor import le
    from OFICINA_confere import junta
    nomes, so = [a for a in sys.argv[1:] if not a.startswith('-')], next((a[4:].split(',') for a in sys.argv if a.startswith('-so=')), None)
    pasta, total = os.environ.get('PASTA', 'ILHA') + '/', 0
    if not nomes: nomes = [l.split()[0].split('/')[1] for l in open(os.path.join(raiz, 'Modelagem', 'LUGARES.txt'), encoding='utf8') if l.startswith(pasta)]
    grava = next((a[7:] for a in sys.argv if a.startswith('-grava=')), None)
    onde = {l.split()[0].split('/')[1]: l.split('/')[0] + '/' for l in open(os.path.join(raiz, 'Modelagem', 'LUGARES.txt'), encoding='utf8') if '/' in l.split(' ')[0]}
    for n in nomes:
        t = time.time()
        dela = n.split('/')[0] + '/' if '/' in n else pasta if 'PASTA' in os.environ else onde.get(n, pasta)
        n = n.split('/')[-1]
        partes, info = junta(n, dela)
        c, saida = tudo(partes, info, so, info['proprias'])
        texto = ['%s: %d travas acusadas (%.1f s)' % (n, len(saida), time.time() - t)]
        for regra, l in linhas(saida):
            for i in range(0, len(l), 1): texto.append('%s | %.2f %.2f %.2f | %s' % (regra, *l[i][2:5], l[i][5]))
        print('\n'.join(texto if '-curto' not in sys.argv else texto[:1]), flush=True)
        if grava:
            os.makedirs(grava, exist_ok=True)
            with open(os.path.join(grava, n + '.txt'), 'w', encoding='utf8') as f: f.write('\n'.join(texto) + '\n')
        if '-foto' in sys.argv:
            from OFICINA_retrato import folha
            print('FOLHA', folha(c, saida, os.path.join(raiz, 'shots', 'folhas', 'liga_%s.jpg' % n)))
        total += len(saida)
    sys.exit(min(1, total))


regras = dict(soltos=soltos, pontas=pontas, avessos=avessos, textos=textos, assoalhos=assoalhos, cruzados=cruzados, paredes=paredes, telhados=telhados, pendurado=pendurado)

if __name__ == '__main__': principal()
