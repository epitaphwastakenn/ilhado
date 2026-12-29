import numpy as np
from MATERIA import de_cor

cores_z = {}
treme = 0.0015
desenhados = ('malha', 'brilho', 'vidro', 'cristal', 'vitral', 'agua')


def area_comum(a, b):
    n = len(a)
    pol, conta = np.zeros((n, 10, 2)), np.full(n, 3)
    pol[:, :3] = a
    s = np.sign((b[:, 1, 0] - b[:, 0, 0]) * (b[:, 2, 1] - b[:, 0, 1]) - (b[:, 1, 1] - b[:, 0, 1]) * (b[:, 2, 0] - b[:, 0, 0]))
    linha = np.arange(n)
    for i in range(3):
        p, q = b[:, i], b[:, (i + 1) % 3]
        d = s[:, None] * ((q[:, 0] - p[:, 0])[:, None] * (pol[..., 1] - p[:, 1, None]) - (q[:, 1] - p[:, 1])[:, None] * (pol[..., 0] - p[:, 0, None]))
        novo, feitos = np.zeros_like(pol), np.zeros(n, int)
        for j in range(int(conta.max(initial=0))):
            vale = j < conta
            antes = np.where(j == 0, np.maximum(conta - 1, 0), j - 1)
            u, v, du, dv = pol[linha, antes], pol[:, j], d[linha, antes], d[:, j]
            corta = np.where(vale & ((du >= 0) != (dv >= 0)))[0]
            f = du[corta] / (du[corta] - dv[corta])
            novo[corta, feitos[corta]] = u[corta] + (v[corta] - u[corta]) * f[:, None]
            feitos[corta] += 1
            fica = np.where(vale & (dv >= 0))[0]
            novo[fica, feitos[fica]] = v[fica]
            feitos[fica] += 1
        pol, conta = novo, feitos
    cheio = np.arange(10)[None] < conta[:, None]
    volta = np.where(np.arange(10)[None] + 1 < conta[:, None], np.arange(1, 11)[None], 0)
    x, y = np.where(cheio, pol[..., 0], 0), np.where(cheio, pol[..., 1], 0)
    x1, y1 = np.take_along_axis(x, volta % 10, 1), np.take_along_axis(y, volta % 10, 1)
    return np.where(conta < 3, 0.0, np.abs(((x * y1 - x1 * y) * cheio).sum(axis=1)) / 2)


def pares_de(chave, a, b, bloco=1500000):
    ordem = np.lexsort((a[:, 0], chave))
    menor = a[:, 0].min(initial=0)
    larg = b[:, 0].max(initial=0) - menor + 10
    pos = chave[ordem] * larg + a[ordem, 0] - menor
    conta = np.maximum(0, np.searchsorted(pos, chave[ordem] * larg + b[ordem, 0] - menor - 0.03) - np.arange(len(ordem)) - 1)
    soma, i = np.cumsum(conta), 0
    while i < len(ordem):
        fim = max(i + 1, int(np.searchsorted(soma, (soma[i - 1] if i else 0) + bloco, 'right')))
        c = conta[i:fim]
        p = np.repeat(np.arange(i, fim), c)
        v = p + 1 + np.arange(len(p)) - np.repeat(np.cumsum(c) - c, c)
        p, v = ordem[p], ordem[v]
        ok = (a[v, 1] < b[p, 1] - 0.03) & (b[v, 1] > a[p, 1] + 0.03)
        yield p[ok], v[ok]
        i = fim


def zfight(partes, minimo=0.02, miudo=0.005):
    P, C, D, F = [], [], [], []
    for p in partes:
        if p.campos[0] not in desenhados or not len(p.tris) or p.campos[1].startswith('filme_'): continue
        P.append(p.pontos[p.tris])
        for c in p.cores: cores_z.setdefault(c, len(cores_z))
        tinta = p.cor[p.tris[:, 0]]
        C.append(np.array([cores_z[c] for c in p.cores])[tinta])
        D.append(np.array([c in de_cor and '.' not in p.campos[1] for c in p.cores])[tinta])
        F.append(np.full(len(p.tris), '.moveis' in p.campos[1]))
    if not P: return []
    T, C, D, F = np.concatenate(P), np.concatenate(C), np.concatenate(D), np.concatenate(F)
    n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
    A = np.linalg.norm(n, axis=1)
    ok = A > 0.004
    T, C, D, F, n, L = T[ok], C[ok], D[ok], F[ok], n[ok] / A[ok, None], A[ok] / 2
    d, M = np.einsum('ij,ij->i', n, T[:, 0]), T.mean(axis=1)
    cor, ruins = list(cores_z), []
    r = np.round(n, 2)
    for desl in (0.0, 0.5):
        k = np.column_stack((r, np.floor(d / 0.004 + desl))) + 0.0
        _, g = np.unique(k, axis=0, return_inverse=True)
        g = g.ravel()
        menor, maior = np.full(g.max() + 1, 1 << 30), np.full(g.max() + 1, -1)
        np.minimum.at(menor, g, C)
        np.maximum.at(maior, g, C)
        q = np.where((menor[g] != maior[g]) | (L >= 0.12))[0]
        q = q[np.bincount(g[q], minlength=len(menor))[g[q]] > 1]
        if not len(q): continue
        nomes, primeiro, h = np.unique(g[q], return_index=True, return_inverse=True)
        eixo = np.argmax(np.abs(n[q[primeiro]]), axis=1)[h]
        uv = np.array(((1, 2), (0, 2), (0, 1)))[eixo]
        t = np.take_along_axis(T[q], uv[:, None, :].repeat(3, 1), 2)
        for i, j in pares_de(h, t.min(axis=1), t.max(axis=1)):
            a, b = q[i], q[j]
            igual = C[a] == C[b]
            longe = np.maximum(np.abs(np.einsum('ij,ij->i', M[b] - T[a, 0], n[a])), np.abs(np.einsum('ij,ij->i', M[a] - T[b, 0], n[b])))
            bom = (longe < 0.006) & ~(igual & (D[a] & D[b] | (longe > treme) | (np.minimum(L[a], L[b]) < 0.12)))
            a, b, i, j, igual, longe = a[bom], b[bom], i[bom], j[bom], igual[bom], longe[bom]
            if not len(a): continue
            area = area_comum(t[i], t[j])
            pede = np.where((longe < treme) & ~F[a] & ~F[b] & (n[a, 1] > -0.95), miudo, minimo)
            for x in np.where(~(igual & (area < 0.12)) & (area > pede))[0]: ruins.append((round(float(area[x]), 3), tuple(float(w) for w in np.round(M[a[x]], 1)), cor[C[a[x]]] + '/' + cor[C[b[x]]]))
    casa = lambda p: tuple(round(v / 0.7) for v in p)
    soma = {}
    for x, p, _ in ruins: soma[casa(p)] = soma.get(casa(p), 0.0) + x
    vistos, limpo = set(), []
    for x, p, nome in sorted([q for q in ruins if q[0] > minimo or soma[casa(q[1])] > 0.05], reverse=True):
        c = tuple(round(v * 2) for v in p)
        if c in vistos: continue
        vistos.add(c)
        limpo.append((x, p, nome))
    return limpo
