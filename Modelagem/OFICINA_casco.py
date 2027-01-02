import time
import numpy as np
from ABISMO_base import *

passo, folga = 0.04, 1
barcos = ('barco', 'bote', 'canoa', 'jangada', 'lancha', 'pedalinho', 'caiaque', 'casco', 'balsa', 'veleiro', 'saveiro', 'navio')
secos = ('boia_navio', 'bote_turco', 'escada_navio', 'motor_navio', 'chamine_navio', 'mastro_navio')


def nivel_do_mar(o):
    for _, tipo, _, _, y, *_ in o.pontos:
        if tipo == 'mar': return y
    return getattr(o, 'agua', None)


def triangulos(k, a=0, b=None):
    k.bm.faces.ensure_lookup_table()
    faces = k.bm.faces[a:b] if b is not None else k.bm.faces[a:]
    saida = []
    for f in faces:
        v = [q.co for q in f.verts]
        for j in range(1, len(v) - 1): saida.append((*v[0], *v[j], *v[j + 1]))
    return saida


def cresce(m, n):
    for _ in range(n):
        r = m.copy()
        r[1:] |= m[:-1]
        r[:-1] |= m[1:]
        r[:, 1:] |= m[:, :-1]
        r[:, :-1] |= m[:, 1:]
        m = r
    return m


def rotula(m):
    d = np.diff(np.pad(m.astype(np.int8), ((0, 0), (1, 1))), axis=1)
    li, a = np.nonzero(d == 1)
    _, b = np.nonzero(d == -1)
    pai = list(range(len(li)))

    def raiz(q):
        while pai[q] != q:
            pai[q] = pai[pai[q]]
            q = pai[q]
        return q
    comeco = np.searchsorted(li, np.arange(m.shape[0] + 1)).tolist()
    A, B = a.tolist(), b.tolist()
    for k in range(1, m.shape[0]):
        p, q, fp, fq = comeco[k - 1], comeco[k], comeco[k], comeco[k + 1]
        while p < fp and q < fq:
            if A[p] < B[q] and A[q] < B[p]: pai[raiz(q)] = raiz(p)
            if B[p] < B[q]: p += 1
            else: q += 1
    donos = np.array([raiz(q) for q in range(len(pai))], np.int64)
    _, donos = np.unique(donos, return_inverse=True)
    n = np.zeros((m.shape[0], m.shape[1] + 1), np.int32)
    np.add.at(n, (li, a), donos + 1)
    np.subtract.at(n, (li, b), donos + 1)
    return np.cumsum(n, axis=1)[:, :-1], int(donos.max()) + 1 if len(donos) else 0


def de_fora(muro):
    n, _ = rotula(~muro)
    fora = np.unique(np.concatenate((n[0], n[-1], n[:, 0], n[:, -1])))
    return np.isin(n, fora[fora > 0])


class Grade:
    def __init__(self, T, x0, z0, nx, nz):
        self.T, self.x0, self.z0, self.nx, self.nz = T, x0, z0, nx, nz
        self.baixo, self.alto = T[:, :, 1].min(axis=1), T[:, :, 1].max(axis=1)

    def corte(self, y):
        t = self.T[(self.baixo < y) & (self.alto >= y)]
        m = np.zeros((self.nx, self.nz), bool)
        if not len(t): return m
        pontas = []
        for i in range(3):
            a, b = t[:, i], t[:, (i + 1) % 3]
            corta = (a[:, 1] < y) != (b[:, 1] < y)
            q = np.where(corta, (y - a[:, 1]) / np.where(corta, b[:, 1] - a[:, 1], 1), np.nan)
            pontas.append(a + (b - a) * q[:, None])
        p = np.stack(pontas, 1)
        ordem = np.argsort(np.isnan(p[:, :, 0]), axis=1, kind='stable')
        p = np.take_along_axis(p, ordem[:, :, None], 1)[:, :2][:, :, (0, 2)]
        longo = np.linalg.norm(p[:, 1] - p[:, 0], axis=1)
        for n in np.unique(np.ceil(longo / (passo * 0.5)).astype(int)):
            g = p[np.ceil(longo / (passo * 0.5)).astype(int) == n]
            for s in np.linspace(0, 1, n + 1): self.pinta(m, g[:, 0] + (g[:, 1] - g[:, 0]) * s)
        return m

    def pinta(self, m, p):
        i, j = ((p[:, 0] - self.x0) / passo).astype(int), ((p[:, 1] - self.z0) / passo).astype(int)
        ok = (i >= 0) & (i < self.nx) & (j >= 0) & (j < self.nz)
        m[i[ok], j[ok]] = True

    def piso(self, y0, y1):
        a, b, c = self.T[:, 0], self.T[:, 1], self.T[:, 2]
        n = np.cross(b - a, c - a)
        t = self.T[(n[:, 1] > np.linalg.norm(n, axis=1) * 0.35) & (self.alto > y0) & (self.baixo < y1)]
        m = np.zeros((self.nx, self.nz), bool)
        for a, b, c in t[:, :, (0, 2)]:
            lo, hi = np.minimum(np.minimum(a, b), c), np.maximum(np.maximum(a, b), c)
            i0, i1 = max(0, int((lo[0] - self.x0) / passo)), min(self.nx, int((hi[0] - self.x0) / passo) + 1)
            j0, j1 = max(0, int((lo[1] - self.z0) / passo)), min(self.nz, int((hi[1] - self.z0) / passo) + 1)
            if i0 >= i1 or j0 >= j1: continue
            x, z = self.x0 + (np.arange(i0, i1)[:, None] + 0.5) * passo, self.z0 + (np.arange(j0, j1)[None] + 0.5) * passo
            d = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0])
            if abs(d) < 1e-9: continue
            u = ((x - a[0]) * (c[1] - a[1]) - (z - a[1]) * (c[0] - a[0])) / d
            v = ((b[0] - a[0]) * (z - a[1]) - (b[1] - a[1]) * (x - a[0])) / d
            m[i0:i1, j0:j1] |= (u >= -0.02) & (v >= -0.02) & (u + v <= 1.02)
        return m

    def fechado(self, y, fecha):
        muro = self.corte(y)
        return ~cresce(de_fora(cresce(muro, fecha)), fecha) if muro.any() else muro


def tiras(m):
    vira = m.shape[0] > m.shape[1]
    g = m if vira else m.T
    colunas = []
    for linha in g:
        d = np.diff(np.concatenate(([0], linha.astype(np.int8), [0])))
        colunas.append(list(zip(np.flatnonzero(d == 1), np.flatnonzero(d == -1))))
    faixas, abertas = [], []
    for i, vaos in enumerate(colunas):
        novas = []
        for a, b in vaos:
            dono = [f for f in abertas if f[-1][1] < b and f[-1][2] > a]
            if len(dono) == 1 and sum(q[0] < dono[0][-1][2] and q[1] > dono[0][-1][1] for q in vaos) == 1:
                dono[0].append((i, a, b))
                novas.append(dono[0])
            else:
                faixas.append([(i, a, b)])
                novas.append(faixas[-1])
        abertas = novas
    saida = []
    for f in faixas:
        f = [(f[0][0], *f[0][1:])] + [(i + 0.5, a, b) for i, a, b in f] + [(f[-1][0] + 1, *f[-1][1:])]
        fica = enxuga(f, 0, len(f) - 1) + [len(f) - 1]
        for p, q in zip(fica, fica[1:]):
            (i, a, b), (j, c, d) = f[p], f[q]
            if j - i < 1e-6: continue
            saida.append([(i, a), (i, b), (j, d), (j, c)] if vira else [(a, i), (b, i), (d, j), (c, j)])
    return saida


def enxuga(f, p, q, erro=0.6):
    pior, onde = 0, None
    for k in range(p + 1, q):
        t = (f[k][0] - f[p][0]) / max(1e-6, f[q][0] - f[p][0])
        d = max(abs(f[k][s] - f[p][s] - (f[q][s] - f[p][s]) * t) for s in (1, 2))
        if d > pior: pior, onde = d, k
    return [p] if pior <= erro else enxuga(f, p, onde) + enxuga(f, onde, q)


def chapa(nome, grade, m, y, volta=None):
    k = Camada(nome, [Matrix()])
    leva = lambda i, j: (grade.x0 + i * passo, y, grade.z0 + j * passo)
    for q in tiras(m):
        pts = [Vector(leva(*p)) for p in q]
        if volta: pts = [volta @ p for p in pts]
        n = (pts[1] - pts[0]).cross(pts[2] - pts[0])
        k.pol(pts if n.y > 0 else pts[::-1], 'White')
    k.bake()


def tampa(T, w, prop, conta, volta=None):
    T = np.array(T, float).reshape(-1, 3, 3)
    if not len(T) or T[:, :, 1].min() > w + 0.6 or T[:, :, 1].max() < w: return []
    perto = T[(T[:, :, 1].max(axis=1) > w - 3.2) & (T[:, :, 1].min(axis=1) < w + 1.6)]
    borda = 8
    x0, z0 = perto[:, :, 0].min() - borda * passo, perto[:, :, 2].min() - borda * passo
    g = Grade(perto, x0, z0, int((perto[:, :, 0].max() - x0) / passo) + borda, int((perto[:, :, 2].max() - z0) / passo) + borda)
    fecha = 3 if prop else 1
    base = g.fechado(w, fecha)
    if not base.any(): return []
    piso = g.piso(w - 3.0, w + 0.9)
    n, total = rotula(base)
    conta_, com_piso = np.bincount(n.ravel(), minlength=total + 1), np.bincount(n[piso], minlength=total + 1)
    boas = np.isin(n, [i for i in range(1, total + 1) if conta_[i] * passo * passo >= 0.25 and com_piso[i] >= conta_[i] * (0.4 if prop else 0.8)])
    if not boas.any(): return []
    n, total = rotula(boas)
    sobe = [(w + h, g.fechado(w + h, fecha)) for h in np.arange(0.1, 1.25, 0.1)]
    feitas = []
    for i in range(1, total + 1):
        q = n == i
        area, topo, forma = q.sum(), w, None
        for y, m in sobe:
            if (m & q).sum() < area * 0.85: break
            topo, forma = y, m
        nome = '%d' % (len(conta) + 1)
        conta.append(nome)
        dentro = ~cresce(~q, folga)
        chapa('mascara;' + nome, g, dentro, float(max(w - 3.0, T[:, :, 1].min())), volta)
        if forma is not None:
            r, k = rotula(forma)
            forma = np.isin(r, [v for v in np.unique(r[q]) if v])
            forma &= cresce(q, 12)
            chapa('tampa;' + nome, g, ~cresce(~forma, folga), float(topo - 0.02), volta)
        i_, j_ = np.nonzero(q)
        c = Vector((g.x0 + i_.mean() * passo, w, g.z0 + j_.mean() * passo))
        feitas.append((volta @ c if volta else c, area * passo * passo, topo - w))
    return feitas


def tampa_cascos(o):
    w = nivel_do_mar(o)
    if w is None: return
    t, conta, usados, avisos_ = time.time(), [], {}, []
    for nome, mat, faixas, *_ in postos_:
        T = []
        for k, a, b in faixas:
            if k.name.split(';')[0] not in ('malha', 'brilho'): continue
            usados.setdefault(id(k), []).append((a, b))
            T += triangulos(k, a, b)
        if not T: continue
        ys = [v for q in T for v in q[1::3]]
        if min(ys) > w + 0.45 or max(ys) < w: continue
        giro = math.degrees(math.atan2(mat[0][2], mat[2][2]))
        volta = at(mat.translation.x, 0, mat.translation.z, giro)
        q = np.array(T, float).reshape(-1, 3) @ np.array(volta.inverted().to_3x3()).T + np.array(volta.inverted().translation)
        feitas = tampa(q, w, True, conta, volta)
        for p, area_, borda in feitas: print('  tampa em %s (%.1f %.1f) %.1f m2, borda %.1f m acima da agua' % (nome, p.x, p.z, area_, borda))
        if not feitas and any(b in nome for b in barcos) and not nome.startswith(secos) and min(ys) < w - 0.15: o.erro('CASCO SEM TAMPA (9)', nome, 'em %.1f %.1f' % (mat.translation.x, mat.translation.z), 'casco aberto na linha da agua (y %.2f): feche a malha do casco nessa altura' % w)
    resto = []
    for b in (q for nome, q in blocos.items() if not nome.startswith(('gelo_', 'verde_gelo'))):
        for tag, k in b.kits.items():
            if tag not in ('k', 'd', 'm') or not k.bm.is_valid: continue
            fora, a = [], 0
            for p, q in sorted(usados.get(id(k), [])):
                if p > a: fora.append((a, p))
                a = max(a, q)
            fora.append((a, None))
            for p, q in fora: resto += triangulos(k, p, q)
    for p, area_, borda in tampa(resto, w, False, conta): print('  tampa na construcao (%.1f %.1f) %.1f m2, borda %.1f m acima da agua' % (p.x, p.z, area_, borda))
    print('AGUA: %d tampas em %.1f s' % (len(conta), time.time() - t))
