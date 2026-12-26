import numpy as np


class Grade:
    def __init__(self, tris, casa=0.5, teto=60_000_000):
        t = np.asarray(tris, dtype=np.float32).reshape(-1, 3, 3)
        self.a, self.u, self.v = t[:, 0], t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]
        self.n = np.cross(self.u, self.v)
        baixo, alto = t.min(axis=1), t.max(axis=1)
        self.lo = baixo.min(axis=0) - 0.01 if len(t) else np.zeros(3, np.float32)
        hi = alto.max(axis=0) + 0.01 if len(t) else np.ones(3, np.float32)
        while True:
            self.dim = np.maximum(1, np.ceil((hi - self.lo) / casa)).astype(np.int64)
            if self.dim.prod() <= teto: break
            casa *= 1.25
        self.casa = casa
        self.hi = self.lo + self.dim * casa
        i0 = np.clip(((baixo - 1e-4 - self.lo) / casa).astype(np.int64), 0, self.dim - 1)
        i1 = np.clip(((alto + 1e-4 - self.lo) / casa).astype(np.int64), 0, self.dim - 1)
        faixa = i1 - i0 + 1
        quantos = faixa.prod(axis=1)
        comp = np.linalg.norm(self.n, axis=1)
        nn = self.n / np.maximum(comp, 1e-20)[:, None]
        donos, casas = [], []
        for ini in self.blocos(quantos, 4_000_000):
            q = quantos[ini]
            dono = np.repeat(ini, q)
            ordem = np.arange(q.sum()) - np.repeat(np.cumsum(q) - q, q)
            f = faixa[dono]
            z = ordem % f[:, 2]
            r = ordem // f[:, 2]
            y = r % f[:, 1]
            x = r // f[:, 1]
            c = np.stack([x, y, z], axis=1) + i0[dono]
            grande = quantos[dono] > 1
            meio = self.lo + (c + 0.5) * casa
            dist = np.abs(np.einsum('ij,ij->i', meio - self.a[dono], nn[dono]))
            fica = ~grande | (dist <= casa * 0.5 * np.abs(nn[dono]).sum(axis=1) + 1e-3)
            donos.append(dono[fica].astype(np.int32))
            casas.append((c[fica, 0] * self.dim[1] + c[fica, 1]) * self.dim[2] + c[fica, 2])
        dono = np.concatenate(donos) if donos else np.zeros(0, np.int32)
        casa_ = np.concatenate(casas) if casas else np.zeros(0, np.int64)
        ordem = np.argsort(casa_, kind='stable')
        self.dono = dono[ordem]
        conta = np.bincount(casa_, minlength=int(self.dim.prod()))
        self.ini = np.zeros(len(conta) + 1, np.int64)
        np.cumsum(conta, out=self.ini[1:])
        cheio = (conta > 0).reshape(self.dim)
        self.vazio = ~cheio.ravel()

    @staticmethod
    def blocos(pesos, limite):
        if not len(pesos): return
        acum = np.cumsum(pesos)
        cortes = np.searchsorted(acum, np.arange(limite, acum[-1] + limite, limite))
        antes = 0
        for c in cortes:
            fim = min(len(pesos), int(c) + 1)
            if fim > antes: yield np.arange(antes, fim)
            antes = fim

    def raios(self, o, d, alcance=100.0, lado=0, ignora=None, qualquer=False, lote=160_000):
        o, d = np.asarray(o, np.float32).reshape(-1, 3), np.asarray(d, np.float32).reshape(-1, 3)
        alcance = np.broadcast_to(np.asarray(alcance, np.float32), (len(o),))
        t, q = np.full(len(o), np.inf, np.float32), np.full(len(o), -1, np.int64)
        for i in range(0, len(o), lote):
            s = slice(i, i + lote)
            t[s], q[s] = self.lote(o[s], d[s], alcance[s], lado, None if ignora is None else ignora[s], qualquer)
        return t, q

    def lote(self, o, d, alcance, lado, ignora, qualquer):
        n = len(o)
        melhor, qual = np.full(n, np.inf, np.float32), np.full(n, -1, np.int64)
        seguro = np.where(np.abs(d) < 1e-9, np.float32(1e-9), d)
        inv = 1.0 / seguro
        t0, t1 = (self.lo - o) * inv, (self.hi - o) * inv
        entra = np.maximum(np.minimum(t0, t1).max(axis=1), 0)
        sai = np.minimum(np.maximum(t0, t1).min(axis=1), alcance)
        vivo = np.flatnonzero(entra < sai)
        if not len(vivo): return melhor, qual
        p = o[vivo] + d[vivo] * (entra[vivo, None] + 1e-5)
        c = np.clip(((p - self.lo) / self.casa).astype(np.int64), 0, self.dim - 1)
        passo = np.where(seguro[vivo] > 0, 1, -1).astype(np.int64)
        prox = (self.lo + (c + (passo > 0)) * self.casa - o[vivo]) * inv[vivo]
        salto = np.abs(self.casa * inv[vivo])
        fim = sai[vivo]
        peso = np.array([self.dim[1] * self.dim[2], self.dim[2], 1], np.int64)
        k = c @ peso
        saltok = passo * peso
        while len(vivo):
            i0, i1 = self.ini[k], self.ini[k + 1]
            tem = np.flatnonzero(i1 > i0)
            if len(tem):
                conta = (i1 - i0)[tem]
                r = np.repeat(tem, conta)
                seq = np.arange(len(r)) - np.repeat(np.cumsum(conta) - conta, conta)
                tri = self.dono[i0[r] + seq]
                raio = vivo[r]
                dd = d[raio]
                nn = self.n[tri]
                det = -(dd[:, 0] * nn[:, 0] + dd[:, 1] * nn[:, 1] + dd[:, 2] * nn[:, 2])
                bom = det > 1e-12 if lado > 0 else det < -1e-12 if lado < 0 else np.abs(det) > 1e-12
                if ignora is not None: bom &= ignora[raio] != tri
                bom = np.flatnonzero(bom)
                raio, tri, dd, nn, det = raio[bom], tri[bom], dd[bom], nn[bom], det[bom]
                s = o[raio] - self.a[tri]
                tt = (s[:, 0] * nn[:, 0] + s[:, 1] * nn[:, 1] + s[:, 2] * nn[:, 2]) / det
                q = np.flatnonzero((tt > 0) & (tt < np.minimum(melhor[raio], alcance[raio])))
                if len(q):
                    raio, tri, dd, det, s, tt = raio[q], tri[q], dd[q], det[q], s[q], tt[q]
                    x = np.stack([s[:, 1] * dd[:, 2] - s[:, 2] * dd[:, 1], s[:, 2] * dd[:, 0] - s[:, 0] * dd[:, 2], s[:, 0] * dd[:, 1] - s[:, 1] * dd[:, 0]], axis=1)
                    uu, vv = self.u[tri], self.v[tri]
                    a = (vv[:, 0] * x[:, 0] + vv[:, 1] * x[:, 1] + vv[:, 2] * x[:, 2]) / det
                    b = -(uu[:, 0] * x[:, 0] + uu[:, 1] * x[:, 1] + uu[:, 2] * x[:, 2]) / det
                    q = np.flatnonzero((a >= -1e-5) & (b >= -1e-5) & (a + b <= 1.00001))
                    if len(q):
                        raio, tri, tt = raio[q], tri[q], tt[q]
                        ordem = np.lexsort((tt, raio))
                        raio, tri, tt = raio[ordem], tri[ordem], tt[ordem]
                        um = np.ones(len(raio), bool)
                        um[1:] = raio[1:] != raio[:-1]
                        raio, tri, tt = raio[um], tri[um], tt[um]
                        menor = tt < melhor[raio]
                        melhor[raio[menor]], qual[raio[menor]] = tt[menor], tri[menor]
            linha = np.arange(len(vivo))
            eixo = prox.argmin(axis=1)
            tsai = prox[linha, eixo]
            segue = (tsai < fim) & (melhor[vivo] > tsai)
            if qualquer: segue &= qual[vivo] < 0
            k = k + saltok[linha, eixo]
            c[linha, eixo] += passo[linha, eixo]
            prox[linha, eixo] += salto[linha, eixo]
            dentro = c[linha, eixo]
            segue &= (dentro >= 0) & (dentro < self.dim[eixo])
            if not segue.all():
                f = np.flatnonzero(segue)
                vivo, c, passo, prox, salto, fim, k, saltok = vivo[f], c[f], passo[f], prox[f], salto[f], fim[f], k[f], saltok[f]
        return melhor, qual

    def perto(self, p, raio, exclui=None, grupo=None, lote=200_000):
        p = np.asarray(p, np.float32).reshape(-1, 3)
        dist, qual = np.full(len(p), np.inf, np.float32), np.full(len(p), -1, np.int64)
        for i in range(0, len(p), lote):
            for ri, tri, dd in self.pares(p[i:i + lote], raio):
                if exclui is not None:
                    f = grupo[tri] != exclui[i:i + lote][ri]
                    ri, tri, dd = ri[f], tri[f], dd[f]
                ordem = np.lexsort((dd, ri))
                ri, tri, dd = ri[ordem], tri[ordem], dd[ordem]
                um = np.ones(len(ri), bool)
                um[1:] = ri[1:] != ri[:-1]
                ri, tri, dd = ri[um] + i, tri[um], dd[um]
                m = dd < dist[ri]
                dist[ri[m]], qual[ri[m]] = dd[m], tri[m]
        return dist, qual

    def pares(self, p, raio):
        c0 = np.clip(((p - raio - self.lo) / self.casa).astype(np.int64), 0, self.dim - 1)
        c1 = np.clip(((p + raio - self.lo) / self.casa).astype(np.int64), 0, self.dim - 1)
        largo = (c1 - c0).max(axis=0) + 1
        for x in range(largo[0]):
            for y in range(largo[1]):
                for z in range(largo[2]):
                    c = c0 + (x, y, z)
                    f = np.flatnonzero((c <= c1).all(axis=1))
                    if not len(f): continue
                    k = (c[f, 0] * self.dim[1] + c[f, 1]) * self.dim[2] + c[f, 2]
                    i0, conta = self.ini[k], self.ini[k + 1] - self.ini[k]
                    for b in self.blocos(conta, 3_000_000):
                        q = conta[b]
                        if not q.sum(): continue
                        r = np.repeat(b, q)
                        tri = self.dono[i0[r] + np.arange(len(r)) - np.repeat(np.cumsum(q) - q, q)]
                        ri = f[r]
                        s = p[ri] - self.a[tri]
                        nn = self.n[tri]
                        plano = np.abs(np.einsum('ij,ij->i', s, nn)) <= raio * np.linalg.norm(nn, axis=1) + 1e-9
                        ri, tri, s = ri[plano], tri[plano], s[plano]
                        dd = distancia(s, self.u[tri], self.v[tri], self.n[tri])
                        m = dd <= raio
                        yield ri[m], tri[m], dd[m]


def distancia(s, u, v, n):
    nn = np.maximum(np.einsum('ij,ij->i', n, n), 1e-20)
    b = np.einsum('ij,ij->i', np.cross(s, v), n) / nn
    c = np.einsum('ij,ij->i', np.cross(u, s), n) / nn
    dentro = (b >= 0) & (c >= 0) & (b + c <= 1)
    d = np.abs(np.einsum('ij,ij->i', s, n)) / np.sqrt(nn)

    def reta(q, e):
        t = np.clip(np.einsum('ij,ij->i', q, e) / np.maximum(np.einsum('ij,ij->i', e, e), 1e-20), 0, 1)
        return np.linalg.norm(q - e * t[:, None], axis=1)
    fora = np.minimum(np.minimum(reta(s, u), reta(s, v)), reta(s - u, v - u))
    return np.where(dentro, d, fora)
