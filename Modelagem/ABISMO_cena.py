import math, os, re, zlib
import numpy as np
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import connected_components, breadth_first_order
from scipy.spatial import cKDTree
from ABISMO_leitor import le, raiz, modelos
from ABISMO_raios import Grade

visiveis = ('malha', 'brilho', 'vidro', 'cristal', 'terra', 'rocha')
vazios = {'ABISMO/ponte': [(0.0, -47.0, 0.0, 200.0, 19.0, 5.0)]}
eixoY = np.array([0.0, 1.0, 0.0])


def paleta():
    texto = open(os.path.join(raiz, 'Assets/Ilhado/Scripts/Core/Palette.cs'), encoding='utf8').read()
    nomes = re.findall(r'\w+', texto.split('enum Swatch', 1)[1].split('{', 1)[1].split('}', 1)[0])
    cores = [tuple(int(q) for q in m) for m in re.findall(r'new Color32\((\d+), (\d+), (\d+), \d+\)', texto.split('Color32[] colors', 1)[1])]
    return {n: c for n, c in zip(nomes, cores)}


def gira(p, yaw):
    a = math.radians(yaw)
    p = np.asarray(p, dtype=np.float64)
    return np.stack([p[..., 0] * math.cos(a) + p[..., 2] * math.sin(a), p[..., 1], p[..., 2] * math.cos(a) - p[..., 0] * math.sin(a)], axis=-1)


class Cena:
    def __init__(self, nome, filhos=True):
        self.nome = nome
        self.partes, self.marcas, self.areas = [], {}, []
        self.cores, self.indice_cor = [], {}
        lista = dict(p=[], n=[], cor=[], parte=[], dono=[])
        self.bruto_solido = []
        self.junta(nome, np.zeros(3), 0.0, 0, lista, filhos)
        self.T = np.concatenate(lista['p'])
        self.S = np.concatenate(lista['n'])
        self.cor, self.parte, self.dono = (np.concatenate(lista[k]) for k in ('cor', 'parte', 'dono'))
        a, u, v = self.T[:, 0], self.T[:, 1] - self.T[:, 0], self.T[:, 2] - self.T[:, 0]
        n = np.cross(u, v)
        dobro = np.linalg.norm(n, axis=1)
        self.area = dobro / 2
        self.N = n / np.maximum(dobro, 1e-20)[:, None]
        bons = self.area > 1e-7
        for k in ('T', 'S', 'cor', 'parte', 'dono', 'area', 'N'): setattr(self, k, getattr(self, k)[bons])
        self.tipo = np.array([p.split(';')[0] for p in self.partes])
        self.movel = np.array(['.moveis' in p or '_moveis' in p for p in self.partes])
        self.vidro = self.tipo[self.parte] == 'vidro'
        self.lo, self.hi = self.T[self.dono == 0].min(axis=(0, 1)), self.T[self.dono == 0].max(axis=(0, 1))
        self.solda()
        self.chao_()
        opaco = ~self.vidro
        self.de = np.flatnonzero(opaco)
        self.vista = Grade(np.concatenate([self.T[opaco], self.terra]))
        self.anda()

    def junta(self, nome, onde, yaw, dono, lista, filhos):
        for p in le(nome):
            tipo = p.campos[0]
            if len(p.tris):
                t = gira(p.pontos, yaw)[p.tris] + onde
                if tipo in ('solido', 'colisao'):
                    if tipo == 'solido':
                        n = np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0])
                        troca = np.einsum('ij,ij->i', n, t.mean(axis=1) - t.mean(axis=(0, 1))) < 0
                        t[troca] = t[troca][:, [0, 2, 1]]
                    self.bruto_solido.append(t)
                    continue
                if tipo not in visiveis: continue
                troca = np.array([self.indice_cor.setdefault(c, len(self.indice_cor)) for c in p.cores], np.int32)
                lista['p'].append(t)
                lista['n'].append(gira(p.normais, yaw)[p.tris].astype(np.float32))
                lista['cor'].append(troca[p.cor[p.tris[:, 0]]])
                lista['parte'].append(np.full(len(t), len(self.partes), np.int32))
                lista['dono'].append(np.full(len(t), dono, np.int16))
                self.partes.append(p.nome if dono == 0 else p.nome + ' @' + nome.split('/')[-1])
                if tipo == 'terra' or tipo == 'rocha': self.bruto_solido.append(t)
                continue
            if tipo == 'casca' and dono == 0: self.cascas = getattr(self, 'cascas', []) + [p.campos[1]]
            if len(p.campos) < 7: continue
            s = tuple(float(q) for q in p.campos[3:6])
            m = dict(tipo=tipo, tag=p.campos[1], p=gira(p.pivo, yaw) + onde, yaw=float(p.campos[2]) + yaw + (180 if tipo == 'caixa' and nome.startswith('ABISMO') else 0), s=s, dono=dono)
            if tipo == 'peca' and filhos:
                achou = p.campos[1]
                if not os.path.exists(os.path.join(modelos, 'ABISMO', achou + '.bytes')): continue
                lugar = np.array(m['p'])
                m['terreno'] = s[0] > 0.5
                self.marcas.setdefault('peca', []).append(m)
                self.pendentes = getattr(self, 'pendentes', []) + [(achou, lugar, m['yaw'], m['terreno'], dono)]
                continue
            self.marcas.setdefault(tipo, []).append(m)
        if dono == 0:
            self.cores = None
            for i, (achou, lugar, giro, terreno, _) in enumerate(getattr(self, 'pendentes', [])[:]):
                if terreno: lugar[1] = self.relevo(lugar[None, 0], lugar[None, 2])[0]
                self.junta('ABISMO/' + achou, lugar, giro, i + 1, lista, False)
            for casca in getattr(self, 'cascas', []):
                for j, q in enumerate(self.partes):
                    if q.split(';')[1:2] == [casca] and q.split(';')[0] not in ('terra', 'rocha'): self.bruto_solido.append(lista['p'][j])
            self.cores = [c for c, _ in sorted(self.indice_cor.items(), key=lambda q: q[1])]

    def relevo(self, x, z):
        fundo = np.zeros(len(x))
        covas = [(*m['p'], m['s'][0], m['s'][2], max(0.1, m['s'][1]), m['yaw']) for m in self.marcas.get('cova', []) if m['dono'] == 0]
        covas += [(*q, 0.0) for q in vazios.get(self.nome, [])]
        for px, py, pz, hx, hz, fade, yaw in covas:
            a = math.radians(yaw)
            dx, dz = x - px, z - pz
            lx, lz = dx * math.cos(a) - dz * math.sin(a), dx * math.sin(a) + dz * math.cos(a)
            s = np.clip(np.hypot(np.maximum(0, np.abs(lx) - hx), np.maximum(0, np.abs(lz) - hz)) / fade, 0, 1)
            q = py * (1 - s * s * (3 - 2 * s))
            fundo = np.where(np.abs(q) > np.abs(fundo), q, fundo)
        return fundo

    def chao_(self):
        borda, passo = 10.0, 1.0
        x = np.arange(self.lo[0] - borda, self.hi[0] + borda + passo, passo)
        z = np.arange(self.lo[2] - borda, self.hi[2] + borda + passo, passo)
        X, Z = np.meshgrid(x, z, indexing='ij')
        Y = self.relevo(X.ravel(), Z.ravel()).reshape(X.shape) - 0.02
        P = np.stack([X, Y, Z], axis=-1)
        a, b, c, d = P[:-1, :-1], P[:-1, 1:], P[1:, 1:], P[1:, :-1]
        self.terra = np.concatenate([np.stack([a, b, c], axis=-2).reshape(-1, 3, 3), np.stack([a, c, d], axis=-2).reshape(-1, 3, 3)])

    def solda(self):
        p = self.T.reshape(-1, 3)
        q = np.round(p * 5000).astype(np.int64) + 2_000_000
        chave = (q[:, 0] * 4_000_037 + q[:, 1]) * 4_000_037 + q[:, 2]
        chave = chave * 257 + np.repeat(self.parte, 3)
        _, idx = np.unique(chave, return_inverse=True)
        idx = idx.reshape(-1, 3)
        m = idx.max() + 1
        linhas = np.concatenate([idx[:, 0], idx[:, 1]])
        colunas = np.concatenate([idx[:, 1], idx[:, 2]])
        _, rot = connected_components(coo_matrix((np.ones(len(linhas), np.int8), (linhas, colunas)), shape=(m, m)), directed=False)
        self.vertice = idx
        self.grupo = rot[idx[:, 0]]
        _, self.grupo = np.unique(self.grupo, return_inverse=True)
        self.ngrupos = self.grupo.max() + 1
        g3 = np.repeat(self.grupo, 3)
        self.glo, self.ghi = np.full((self.ngrupos, 3), np.inf), np.full((self.ngrupos, 3), -np.inf)
        np.minimum.at(self.glo, g3, p)
        np.maximum.at(self.ghi, g3, p)
        self.garea = np.bincount(self.grupo, self.area)
        self.gparte = np.zeros(self.ngrupos, np.int64)
        self.gparte[self.grupo] = self.parte
        self.gdono = np.zeros(self.ngrupos, np.int64)
        self.gdono[self.grupo] = self.dono

    def anda(self):
        bruto = [t for t in self.bruto_solido if len(t)]
        if not bruto: bruto = [self.T[~self.vidro]]
        self.duro = Grade(np.concatenate(bruto + [self.terra]))
        borda, passo = 8.0, 0.5
        nx = int((self.hi[0] - self.lo[0] + 2 * borda) / passo) + 1
        nz = int((self.hi[2] - self.lo[2] + 2 * borda) / passo) + 1
        I, J = np.meshgrid(np.arange(nx), np.arange(nz), indexing='ij')
        col = np.arange(nx * nz)
        x, z = self.lo[0] - borda + I.ravel() * passo + 0.013, self.lo[2] - borda + J.ravel() * passo + 0.017
        topo = np.full(len(col), float(self.duro.hi[1]) + 0.1)
        nos, colunas = [], []
        vivos = col
        for _ in range(40):
            o = np.stack([x[vivos], topo[vivos], z[vivos]], axis=1)
            t, q = self.duro.raios(o, np.broadcast_to((0, -1.0, 0), o.shape), 400, lado=1)
            f = np.isfinite(t)
            if not f.any(): break
            vivos = vivos[f]
            y = o[f, 1] - t[f]
            n = self.duro.n[q[f]]
            plano = n[:, 1] / np.maximum(np.linalg.norm(n, axis=1), 1e-20) > 0.62
            nos.append(np.stack([x[vivos], y, z[vivos]], axis=1)[plano])
            colunas.append(vivos[plano])
            topo[vivos] = y - 0.02
        nos, colunas = np.concatenate(nos), np.concatenate(colunas)
        t, q = self.duro.raios(nos + (0, 0.12, 0), np.broadcast_to((0, 1.0, 0), nos.shape), 1.62)
        livre = q < 0
        nos, colunas = nos[livre], colunas[livre]
        for dx, dz in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            t, q = self.duro.raios(nos + (0, 1.0, 0), np.broadcast_to((dx, 0.0, dz), nos.shape), 0.18, qualquer=True)
            nos, colunas = nos[q < 0], colunas[q < 0]
        ordem = np.lexsort((nos[:, 1], colunas))
        nos, colunas = nos[ordem], colunas[ordem]
        conta = np.bincount(colunas, minlength=nx * nz)
        ini = np.cumsum(conta) - conta
        A, B = [], []
        for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            i, j = colunas // nz + di, colunas % nz + dj
            dentro = (i >= 0) & (i < nx) & (j >= 0) & (j < nz)
            v = np.where(dentro, i * nz + j, 0)
            n = np.where(dentro, conta[v], 0)
            r = np.repeat(np.arange(len(nos)), n)
            s = ini[v[r]] + np.arange(len(r)) - np.repeat(np.cumsum(n) - n, n)
            dy = nos[s, 1] - nos[r, 1]
            f = (dy < 0.95) & (dy > -9)
            A.append(r[f])
            B.append(s[f])
        A, B = np.concatenate(A), np.concatenate(B)
        alto = np.maximum(nos[A, 1], nos[B, 1])
        for h in (0.55, 1.3):
            o = nos[A].copy()
            e = nos[B].copy()
            o[:, 1], e[:, 1] = alto + h, alto + h
            t, q = self.duro.raios(o, e - o, 1.0, qualquer=True)
            f = q < 0
            A, B, alto = A[f], B[f], alto[f]
        fora = np.flatnonzero((nos[:, 0] < self.lo[0] - 7.4) | (nos[:, 0] > self.hi[0] + 7.4) | (nos[:, 2] < self.lo[2] - 7.4) | (nos[:, 2] > self.hi[2] + 7.4))
        fora = fora[nos[fora, 1] > -1.0] if len(fora) else fora
        semente = list(fora)
        arv = cKDTree(nos) if len(nos) else None
        for tipo in ('posto', 'caixa', 'saque', 'folha', 'sala', 'entrada', 'toca', 'corpo', 'papel', 'vendedor', 'passa'):
            for m in self.marcas.get(tipo, []):
                d, i = arv.query(m['p'] + (0, 0.2, 0))
                if d < 1.3: semente.append(i)
        m = len(nos)
        semente = np.unique(np.array(semente, dtype=np.int64))
        g = coo_matrix((np.ones(len(A) + len(semente), np.int8), (np.concatenate([A, np.full(len(semente), m)]), np.concatenate([B, semente]))), shape=(m + 1, m + 1)).tocsr()
        ordem = breadth_first_order(g, m, directed=True, return_predecessors=False)
        ordem = np.sort(ordem[ordem < m])
        self.nos = nos[ordem]
        self.olhos = self.nos + (0, 1.6, 0)
        fora = self.enterrados(self.olhos)
        if self.nome.startswith('DEADZONE') and self.marcas.get('area'):
            dentro = np.zeros(len(self.olhos), bool)
            for m in self.marcas['area']:
                q = gira(self.olhos - m['p'], -m['yaw'])
                dentro |= (np.abs(q[:, 0]) < m['s'][0] / 2 + 0.3) & (np.abs(q[:, 2]) < m['s'][2] / 2 + 0.3) & (q[:, 1] > -0.4) & (q[:, 1] < m['s'][1] + 0.6)
            fora |= ~dentro & (self.olhos[:, 1] < -0.4)
        self.nos, self.olhos = self.nos[~fora], self.olhos[~fora]
        self.arvore = cKDTree(self.olhos)
        rng = np.random.default_rng(5)
        self.longe = self.olhos[rng.permutation(len(self.olhos))[:max(160, min(900, len(self.olhos) // 40))]]
        self.arvore_longe = cKDTree(self.longe)

    def enterrados(self, olhos):
        volta = np.arange(24) * 2.399963
        d = np.stack([np.cos(volta), np.linspace(-0.55, 0.16, 24), np.sin(volta)], axis=1)
        d /= np.linalg.norm(d, axis=1)[:, None]
        costas = np.zeros(len(olhos))
        for q in d:
            t, j = self.vista.raios(olhos, np.broadcast_to(q, olhos.shape), 60)
            costas += (j >= 0) & (self.vista.n[j] @ q > 0)
        return costas >= 3

    def visivel(self, p, n, folga=0.004, alcance=14.0, lote=60_000):
        p, n = np.asarray(p, np.float64).reshape(-1, 3), np.asarray(n, np.float64).reshape(-1, 3)
        viu = np.zeros(len(p), bool)
        olho = np.zeros((len(p), 3))
        for i in range(0, len(p), lote):
            pp, nn = p[i:i + lote], n[i:i + lote]
            ids = np.arange(len(pp))
            for arv, pts, k, raio, quais in ((self.arvore, self.olhos, 40, alcance, (0, 2, 6, 14)), (self.arvore_longe, self.longe, 24, 45.0, (0, 3, 9))):
                if not len(ids): break
                k = min(k, len(pts))
                d, q = arv.query(pp[ids], k=k, distance_upper_bound=raio)
                d, q = d.reshape(len(ids), -1), q.reshape(len(ids), -1)
                ok = np.isfinite(d)
                e = pts[np.where(ok, q, 0)]
                v = e - pp[ids][:, None]
                lado = np.einsum('ijk,ik->ij', v, nn[ids])
                ok &= (lado > 0.06 * d) & (d > 0.35)
                ordem = np.cumsum(ok, axis=1) - 1
                achou = np.zeros(len(ids), bool)
                for quero in quais:
                    m = ok & (ordem == quero)
                    tem = m.any(axis=1) & ~achou
                    f = np.flatnonzero(tem)
                    if not len(f): continue
                    j = m[f].argmax(axis=1)
                    alvo = e[f, j]
                    o = pp[ids[f]] + nn[ids[f]] * folga
                    dir_ = alvo - o
                    L = np.linalg.norm(dir_, axis=1)
                    t, _ = self.vista.raios(o, dir_ / L[:, None], L, lado=-1, qualquer=True)
                    livre = ~np.isfinite(t)
                    viu[i + ids[f[livre]]] = True
                    olho[i + ids[f[livre]]] = alvo[livre]
                    achou[f[livre]] = True
                ids = ids[~achou]
        return viu, olho

    def amostras(self, tris, densidade=4.0, teto=16):
        area = self.area[tris]
        n = np.clip(np.ceil(area * densidade), 1, teto).astype(np.int64)
        r = np.repeat(np.arange(len(tris)), n)
        seq = np.arange(len(r)) - np.repeat(np.cumsum(n) - n, n)
        s = (seq + 0.5) / n[r]
        w = (seq * 0.6180339887 + 0.5) % 1.0
        um = n[r] == 1
        raizq = np.sqrt(s)
        b, c = np.where(um, 1 / 3, raizq * (1 - w)), np.where(um, 1 / 3, raizq * w)
        t = self.T[tris[r]]
        p = t[:, 0] * (1 - b - c)[:, None] + t[:, 1] * b[:, None] + t[:, 2] * c[:, None]
        return tris[r], p, area[r] / n[r]
