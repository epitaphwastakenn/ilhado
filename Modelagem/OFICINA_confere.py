import json, math, os, sys, time
import numpy as np
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import breadth_first_order, connected_components
from ABISMO_leitor import cruzam, le, raiz
from MATERIA import de_cor

passo, raio, altura, degrau, pulo, folga = 0.15, 0.38, 1.8, 0.45, 1.15, 2.05
vertical = 400.0
corpo_agua = 0.45


def planos(p):
    a, b, c = (p.pontos[p.tris[:, i]] for i in range(3))
    n = np.cross(b - a, c - a)
    L = np.linalg.norm(n, axis=1)
    ok = L > 1e-9
    n, a = n[ok] / L[ok, None], a[ok]
    meio = p.pontos.mean(axis=0)
    d = np.einsum('ij,ij->i', n, a)
    vira = n @ meio > d
    n[vira], d[vira] = -n[vira], -d[vira]
    chave = np.unique(np.round(np.column_stack((n, d)), 4), axis=0)
    return chave[:, :3], chave[:, 3]


def junta(nome, pasta, nivel=0):
    partes = le(pasta + nome)
    caminho = os.path.join(raiz, 'Logs', 'oficina', nome + '.json')
    info = json.load(open(caminho, encoding='utf8')) if os.path.exists(caminho) else dict(salas=[], escadas=[], covas=[], erros=['%s sem relatorio da oficina (monte a peca antes)' % nome])
    if nivel > 3: return partes, info
    for p in [q for q in partes if q.campos[0] == 'peca' and len(q.campos) >= 7]:
        if not os.path.exists(os.path.join(raiz, 'Assets', 'Ilhado', 'Modelos', *pasta.strip('/').split('/'), p.campos[1] + '.bytes')):
            info['erros'].append('falta a peca ' + p.campos[1])
            continue
        filhas, fi = junta(p.campos[1], pasta, nivel + 1)
        a = math.radians(float(p.campos[2]))
        m = np.array(((math.cos(a), 0, math.sin(a)), (0, 1, 0), (-math.sin(a), 0, math.cos(a))))
        leva = lambda v: (m @ np.asarray(v, float) + p.pivo)
        for q in filhas:
            if len(q.pontos): q.pontos = q.pontos @ m.T + p.pivo
            q.pivo = leva(q.pivo)
            if len(q.campos) >= 7: q.campos = [q.campos[0], q.campos[1], str(float(q.campos[2]) + float(p.campos[2])), *q.campos[3:]]
            partes.append(q)
        for s in fi['salas']: info['salas'].append(dict(s, centro=list(leva(s['centro'])), nome=p.campos[1] + ' ' + s['nome']))
        for e in fi['escadas']: info['escadas'].append(dict(e, pe=list(leva(e['pe'])), topo=list(leva(e['topo'])), de=p.campos[1] + ' ' + e['de']))
        info['erros'] += [p.campos[1] + ': ' + e for e in fi['erros']]
    return partes, info


class Mapa:
    def __init__(self, nome, pasta='ABISMO/'):
        self.nome = nome
        self.partes, self.info = junta(nome, pasta)
        solidos = [p for p in self.partes if p.campos[0] == 'solido' and len(p.tris)]
        pts = np.concatenate([p.pontos for p in solidos])
        m = 6.0
        self.x0, self.z0 = math.floor(pts[:, 0].min() - m), math.floor(pts[:, 2].min() - m)
        self.nx, self.nz = int((pts[:, 0].max() + m - self.x0) / passo) + 1, int((pts[:, 2].max() + m - self.z0) / passo) + 1
        X, Z = np.meshgrid(self.x0 + np.arange(self.nx) * passo, self.z0 + np.arange(self.nz) * passo, indexing='ij')
        self.relevo = bool(self.info.get('relevo'))
        solo = self.terreno(X, Z)
        gx, gz = np.gradient(solo, passo)
        self.ingreme, self.solo = (np.hypot(gx, gz) > 1.45).ravel(), solo.ravel()
        self.fundo = min(-30.0, float(solo.min()) - 5)
        chao = solo.ravel()
        cols, lo, hi = [np.arange(self.nx * self.nz)], [np.full(self.nx * self.nz, -60.0)], [chao]
        malhas = [p for p in self.partes if p.campos[0] == 'colisao' and len(p.tris)]
        for p in solidos:
            a, b = p.pontos.min(axis=0), p.pontos.max(axis=0)
            i0, i1 = max(0, int(math.ceil((a[0] - self.x0) / passo))), int(math.floor((b[0] - self.x0) / passo))
            j0, j1 = max(0, int(math.ceil((a[2] - self.z0) / passo))), int(math.floor((b[2] - self.z0) / passo))
            if i1 < i0 or j1 < j0:
                if i1 < i0: i0 = i1 = int(round(((a[0] + b[0]) / 2 - self.x0) / passo))
                if j1 < j0: j0 = j1 = int(round(((a[2] + b[2]) / 2 - self.z0) / passo))
                fino = True
            else: fino = False
            I, J = np.meshgrid(np.arange(i0, i1 + 1), np.arange(j0, j1 + 1), indexing='ij')
            I, J = I.ravel(), J.ravel()
            if not len(I): continue
            x, z = np.clip(self.x0 + I * passo, a[0], b[0]), np.clip(self.z0 + J * passo, a[2], b[2])
            n, d = planos(p)
            baixo, alto, ok = np.full(len(I), a[1]), np.full(len(I), b[1]), np.ones(len(I), bool)
            for (nx, ny, nz), dd in zip(n, d):
                r = dd - nx * x - nz * z
                if abs(ny) < 1e-4: ok &= r > (-0.03 if fino else -1e-3)
                elif ny > 0: alto = np.minimum(alto, r / ny)
                else: baixo = np.maximum(baixo, r / ny)
            ok &= alto > baixo + 1e-4
            cols.append((I * self.nz + J)[ok])
            lo.append(baixo[ok])
            hi.append(alto[ok])
        for p in malhas:
            for t in p.tris:
                q = p.pontos[t]
                n = np.cross(q[1] - q[0], q[2] - q[0])
                if abs(n[1]) < 1e-6: continue
                a, b = q.min(axis=0), q.max(axis=0)
                I, J = np.meshgrid(np.arange(math.ceil((a[0] - self.x0) / passo), math.floor((b[0] - self.x0) / passo) + 1), np.arange(math.ceil((a[2] - self.z0) / passo), math.floor((b[2] - self.z0) / passo) + 1), indexing='ij')
                I, J = I.ravel(), J.ravel()
                if not len(I): continue
                x, z = self.x0 + I * passo, self.z0 + J * passo
                ok = np.ones(len(I), bool)
                s = np.sign(n[1])
                for k in range(3):
                    u, v = q[k], q[(k + 1) % 3]
                    ok &= s * ((v[2] - u[2]) * (x - u[0]) - (v[0] - u[0]) * (z - u[2])) >= -1e-6
                y = q[0][1] - (n[0] * (x - q[0][0]) + n[2] * (z - q[0][2])) / n[1]
                cols.append((I * self.nz + J)[ok])
                lo.append(y[ok] - 0.1)
                hi.append(y[ok])
        c, l, h = np.concatenate(cols), np.concatenate(lo), np.concatenate(hi)
        ordem = np.lexsort((l, c))
        c, l, h = c[ordem], l[ordem], h[ordem]
        topo = np.maximum.accumulate(h + c * vertical) - c * vertical
        novo = np.ones(len(c), bool)
        novo[1:] = (c[1:] != c[:-1]) | (l[1:] > topo[:-1] + 0.02)
        g = np.cumsum(novo) - 1
        self.c, self.l = c[novo], l[novo]
        self.h = np.full(len(self.c), -1e9)
        np.maximum.at(self.h, g, h)
        self.chave = self.c * vertical + self.l
        teto = np.full(len(self.c), 1e6)
        junto = self.c[1:] == self.c[:-1]
        teto[:-1][junto] = self.l[1:][junto]
        self.teto = teto

    def terreno(self, X, Z):
        y = np.zeros_like(X)
        r = self.info.get('relevo')
        if r:
            if not hasattr(self, 'mapa_relevo'): self.mapa_relevo = np.array(r['y'], float)
            m = self.mapa_relevo
            u, v = np.clip((X - r['x0']) / r['passo'], 0, m.shape[0] - 1.001), np.clip((Z - r['z0']) / r['passo'], 0, m.shape[1] - 1.001)
            i, j = u.astype(int), v.astype(int)
            u, v = u - i, v - j
            y = m[i, j] * (1 - u) * (1 - v) + m[i + 1, j] * u * (1 - v) + m[i, j + 1] * (1 - u) * v + m[i + 1, j + 1] * u * v
        for cx, cz, hx, hz, fundo, borda, yaw in self.info['covas']:
            a = math.radians(yaw)
            u, v = (X - cx) * math.cos(a) - (Z - cz) * math.sin(a), (X - cx) * math.sin(a) + (Z - cz) * math.cos(a)
            k = np.clip(1 - np.hypot(np.maximum(0, np.abs(u) - hx), np.maximum(0, np.abs(v) - hz)) / max(borda, 0.01), 0, 1)
            f = fundo * k * k * (3 - 2 * k)
            y = np.where(np.abs(f) > np.abs(y), f, y)
        return y

    def ocupado(self, col, a, b):
        i = np.searchsorted(self.chave, col * vertical + b) - 1
        ok = (i >= 0)
        i = np.maximum(i, 0)
        return ok & (self.c[i] == col) & (self.h[i] > a) & (self.l[i] < b)

    def nos(self, alto):
        k = np.where((self.teto - self.h >= alto) & (self.h > self.fundo) & ~(self.relevo & self.ingreme[self.c] & (self.h < self.solo[self.c] + 0.02)))[0]
        i, j = self.c[k] // self.nz, self.c[k] % self.nz
        dentro = (i > 2) & (i < self.nx - 3) & (j > 2) & (j < self.nz - 3)
        k, i, j = k[dentro], i[dentro], j[dentro]
        livre = np.ones(len(k), bool)
        r = int(raio / passo)
        for di in range(-r, r + 1):
            for dj in range(-r, r + 1):
                if (di or dj) and math.hypot(di, dj) * passo <= raio + 1e-6:
                    livre &= ~self.ocupado((i + di) * self.nz + j + dj, self.h[k] + degrau + 0.02, self.h[k] + alto - 0.02)
        return k[livre], i[livre], j[livre]

    def grafo(self, k, i, j, alto):
        n = len(k)
        chave = self.c[k] * vertical + self.h[k]
        ordem = np.argsort(chave)
        chave = chave[ordem]
        de, para, tipo = [], [], []
        for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            col = (i + di) * self.nz + j + dj
            teto_meu = self.teto[k]
            a = np.searchsorted(chave, col * vertical + self.h[k] - (50 if self.relevo else 30))
            for volta in range(12 if self.relevo else 6):
                q = a + volta
                ok = q < n
                q = np.minimum(q, n - 1)
                alvo = ordem[q]
                ok &= self.c[k[alvo]] == col
                d = self.h[k[alvo]] - self.h[k]
                ok &= d <= pulo
                ok &= np.where(d > 0, teto_meu - self.h[k[alvo]] > alto - 0.02, self.teto[k[alvo]] - self.h[k] > alto - 0.02)
                s = np.where(ok)[0]
                de.append(s)
                para.append(alvo[s])
                tipo.append(np.where(np.abs(d[s]) <= degrau, 0, np.where(d[s] > 0, 1, 2)))
        return np.concatenate(de), np.concatenate(para), np.concatenate(tipo), n

    def pocos(self, agua, saidas):
        from scipy.ndimage import binary_dilation, distance_transform_edt, label
        n = self.nx * self.nz
        col = np.arange(n)
        X, Z = self.x0 + (col // self.nz) * passo, self.z0 + (col % self.nz) * passo
        cheio = self.ocupado(col, np.full(n, agua - 1.3), np.full(n, agua + 0.3)) | (self.terreno(X, Z) > agua - 1.3)
        livre = distance_transform_edt(~cheio.reshape(self.nx, self.nz)) * passo > corpo_agua
        praia = np.zeros(n, bool)
        praia[self.c[saidas[(self.h[saidas] > agua - 1.4) & (self.h[saidas] < agua + 0.35)]]] = True
        praia = praia.reshape(self.nx, self.nz)
        partes_, quantas = label(livre)
        achados = []
        for g in range(1, quantas + 1):
            m = partes_ == g
            if m.sum() * passo * passo < 0.5 or m[0].any() or m[-1].any() or m[:, 0].any() or m[:, -1].any(): continue
            if (binary_dilation(m, iterations=5) & praia).any(): continue
            i, j = np.where(m)
            achados.append(('POCO: quem cai na agua nao sai', m.sum() * passo * passo, float(self.x0 + i.mean() * passo), agua, float(self.z0 + j.mean() * passo), ''))
        return achados

    def pos(self, k): return self.x0 + (self.c[k] // self.nz) * passo, self.h[k], self.z0 + (self.c[k] % self.nz) * passo

    def confere(self):
        t0 = time.time()
        k, i, j = self.nos(altura)
        de, para, tipo, n = self.grafo(k, i, j, altura)
        x, y, z = self.pos(k)
        borda = (i <= 8) | (j <= 8) | (i >= self.nx - 9) | (j >= self.nz - 9)
        fora = np.where(borda & (np.abs(y - self.terreno(x, z)) < 0.05) & (not self.relevo or self.info.get('agua') is not None or y > -3))[0]
        raiz_ = n
        anda = tipo == 0
        junta = lambda m: coo_matrix((np.ones(m.sum() + len(fora), np.int8), (np.concatenate((de[m], np.full(len(fora), raiz_))), np.concatenate((para[m], fora)))), (n + 1, n + 1)).tocsr()
        volta = lambda m: coo_matrix((np.ones(m.sum() + len(fora), np.int8), (np.concatenate((para[m], np.full(len(fora), raiz_))), np.concatenate((de[m], fora)))), (n + 1, n + 1)).tocsr()

        def alcanca(g):
            v = np.zeros(n + 1, bool)
            v[breadth_first_order(g, raiz_, return_predecessors=False)] = True
            return v[:n]
        a_pe, tudo = alcanca(junta(anda)), alcanca(junta(np.ones(len(de), bool)))
        volta_tudo = alcanca(volta(np.ones(len(de), bool)))
        volta_pe = alcanca(volta(anda))
        saida = []

        def grupos(mascara, nome, minimo=6, extra=None):
            q = np.where(mascara)[0]
            if len(q) == 0: return
            mapa = np.full(n, -1)
            mapa[q] = np.arange(len(q))
            m = (mapa[de] >= 0) & (mapa[para] >= 0) & anda
            _, r = connected_components(coo_matrix((np.ones(m.sum()), (mapa[de[m]], mapa[para[m]])), (len(q), len(q))), False)
            for g in np.argsort(-np.bincount(r)):
                e = q[r == g]
                if len(e) < minimo: break
                saida.append((nome, len(e) * passo * passo, float(x[e].mean()), float(y[e].mean()), float(z[e].mean()), extra or ''))
        grupos(tudo & ~volta_tudo, 'PRESO: da pra entrar e nao da pra sair', 4)
        if self.relevo:
            no_fundo = (y < -6) & (np.abs(y - self.solo[self.c[k]]) < 0.05)
            grupos(no_fundo & ~volta_pe, 'FUNDO SEM SAIDA ANDANDO', 90)
            print('  fundo do relevo: %.0f m2, %.0f%% sai andando' % (no_fundo.sum() * passo * passo, 100 * (no_fundo & volta_pe).sum() / max(1, no_fundo.sum())))
        apertado = a_pe & (self.teto[k] - self.h[k] < folga)
        grupos(apertado, 'TETO BAIXO: passagem com menos de %.2f m' % folga, 3)
        ka, ia, ja = self.nos(1.05)
        baixo = self.teto[ka] - self.h[ka] < altura
        colunas = np.zeros(self.nx * self.nz, bool)
        chaves = {}
        em_pe = np.zeros(self.nx * self.nz, bool)
        for c_, y_ in ((self.c[k[tudo]], None),): em_pe[c_] = True
        qb = np.where(baixo)[0]
        if len(qb):
            perto = np.zeros(len(qb), bool)
            chave_pe = np.sort(self.c[k[a_pe]] * vertical + self.h[k[a_pe]])
            for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                col = (ia[qb] + di) * self.nz + ja[qb] + dj
                p = np.searchsorted(chave_pe, col * vertical + self.h[ka[qb]] - 0.45)
                perto |= (p < len(chave_pe)) & (chave_pe[np.minimum(p, len(chave_pe) - 1)] <= col * vertical + self.h[ka[qb]] + 0.45)
            mm = np.full(self.nx * self.nz, 0)
            grade = np.zeros((self.nx, self.nz), bool)
            grade[ia[qb], ja[qb]] = True
            from scipy.ndimage import label
            r, m = label(grade)
            for g in range(1, m + 1):
                e = r[ia[qb], ja[qb]] == g
                if e.sum() * passo * passo < 0.8 or not perto[e].any(): continue
                xx, yy, zz = self.pos(ka[qb][e])
                saida.append(('VAO BAIXO: da pra entrar so agachado', e.sum() * passo * passo, float(xx.mean()), float(yy.mean()), float(zz.mean()), 'altura %.2f' % float((self.teto[ka[qb][e]] - self.h[ka[qb][e]]).mean())))
        chave_pe = np.sort(self.c[k[a_pe]] * vertical + self.h[k[a_pe]])

        def chega(px, py, pz, r, dy=0.6):
            m = int(r / passo) + 1
            i0, j0 = round((px - self.x0) / passo), round((pz - self.z0) / passo)
            for di in range(-m, m + 1):
                for dj in range(-m, m + 1):
                    if math.hypot(di, dj) * passo > r or not (0 <= i0 + di < self.nx and 0 <= j0 + dj < self.nz): continue
                    c = ((i0 + di) * self.nz + j0 + dj) * vertical
                    p = np.searchsorted(chave_pe, c + py - dy)
                    if p < len(chave_pe) and chave_pe[p] <= c + py + dy: return True
            return False
        for p in self.partes:
            tipo_ = p.campos[0]
            if tipo_ not in ('posto', 'caixa', 'saque', 'papel', 'folha', 'vendedor', 'documento', 'porta', 'cartao', 'toca', 'covil', 'entrada') or len(p.campos) < 7: continue
            px, py, pz = p.pivo
            if tipo_ in ('folha', 'porta'):
                yaw = math.radians(float(p.campos[2]))
                for s in (1, -1):
                    if not chega(px + math.sin(yaw) * s * 0.75, py, pz + math.cos(yaw) * s * 0.75, 0.35): saida.append(('PORTA PRO NADA ou travada de um lado', 0, px, py, pz, p.campos[1]))
                continue
            r, dy = (0.35, 0.4) if tipo_ in ('posto', 'toca', 'covil') else (1.4, 1.4 if tipo_ in ('papel', 'documento', 'cartao') else 0.9)
            if not chega(px, py, pz, r, dy): saida.append(('SEM ACESSO A PE: ' + tipo_, 0, px, py, pz, p.campos[1]))
        corpos_ = [p.pontos for p in self.partes if '.chama' in p.nome and len(p.pontos)]
        corpos_ = np.concatenate(corpos_) if corpos_ else np.zeros((0, 3))
        for p in self.partes:
            if p.campos[0] not in ('tocha', 'fogo') or len(p.campos) < 7: continue
            d = corpos_ - p.pivo
            if ((np.abs(d[:, 0]) < 0.45) & (np.abs(d[:, 2]) < 0.45) & (d[:, 1] > -0.45) & (d[:, 1] < 0.2)).sum() < 8: saida.append(('CHAMA SEM CORPO', 0, *p.pivo, p.campos[0]))
        for s in self.info['salas']:
            cx, cy, cz = s['centro']
            r = max(0.8, (s['raio'] or min(s['w'], s['d']) / 2) * 0.8)
            if not chega(cx, cy, cz, r, 0.4): saida.append(('SALA SEM ACESSO A PE', 0, cx, cy, cz, s['nome']))
        de_pe = lambda q: chega(q[0], q[1], q[2], 0.45, 0.4)
        for e in self.info['escadas']:
            for nome in ('pe', 'topo'):
                if not de_pe(e[nome]): saida.append(('ESCADA sem chegada: ' + nome, 0, *e[nome], e['de'] + ' > ' + e['para']))
        if self.info.get('agua') is not None: saida += self.pocos(self.info['agua'], k[tudo & volta_pe])
        queda = a_pe & ~volta_pe
        self.k, self.a_pe, self.tudo = k, a_pe, tudo
        print('%s: %d solidos em colunas de %.2f m, %.0f m2 andaveis, %.1f s' % (self.nome, sum(p.campos[0] == 'solido' for p in self.partes), passo, a_pe.sum() * passo * passo, time.time() - t0))
        return saida


cores_z = {}


treme = 0.0015


def zfight(partes, minimo=0.02, miudo=0.005):
    chaves, dados = [], []
    P, N, C, D, F = [], [], [], [], []
    for n, p in enumerate(partes):
        if p.campos[0] not in ('malha', 'brilho', 'vidro', 'cristal', 'vitral', 'agua') or not len(p.tris): continue
        P.append(p.pontos[p.tris])
        for c in p.cores: cores_z.setdefault(c, len(cores_z))
        nomes = np.array([cores_z[c] for c in p.cores])
        C.append(nomes[p.cor[p.tris[:, 0]]])
        presa = [c in de_cor and '.' not in p.campos[1] for c in p.cores]
        F.append(np.full(len(p.tris), '.moveis' in p.campos[1]))
        D.append(np.array(presa)[p.cor[p.tris[:, 0]]])
    T, C, D = np.concatenate(P), np.concatenate(C), np.concatenate(D)
    n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
    A = np.linalg.norm(n, axis=1)
    ok = A > 0.004
    F = np.concatenate(F)[ok]
    T, C, D, n = T[ok], C[ok], D[ok], n[ok] / A[ok, None]
    d, M, L = np.einsum('ij,ij->i', n, T[:, 0]), T.mean(axis=1), A[ok] / 2
    ruins = []
    for desl in (0.0, 0.5):
        k = np.column_stack((np.round(n, 2), np.floor(d / 0.004 + desl)))
        _, inv, cont = np.unique(k, axis=0, return_inverse=True, return_counts=True)
        inv = inv.ravel()
        ordem_, inicio = np.argsort(inv, kind='stable'), np.concatenate(([0], np.cumsum(cont)))
        for g in np.where(cont > 1)[0]:
            q = ordem_[inicio[g]:inicio[g + 1]]
            if len(set(C[q])) < 2: q = q[L[q] >= 0.12]
            if len(q) < 2: continue
            eixo = np.argmax(np.abs(n[q[0]]))
            uv = [a for a in range(3) if a != eixo]
            t = T[q][:, :, uv]
            a, b = t.min(axis=1), t.max(axis=1)
            ordem = np.argsort(a[:, 0])
            for s, i in enumerate(ordem):
                fim = np.searchsorted(a[ordem, 0], b[i, 0] - 0.03)
                v = ordem[s + 1:fim]
                v = v[(a[v, 1] < b[i, 1] - 0.03) & (b[v, 1] > a[i, 1] + 0.03)]
                if not len(v): continue
                w, igual = q[v], C[q[v]] == C[q[i]]
                desenho = D[q[v]] & D[q[i]]
                longe = np.maximum(np.abs((M[w] - T[q[i], 0]) @ n[q[i]]), np.abs(np.einsum('ij,ij->i', M[q[i]] - T[w, 0], n[w])))
                bom = (longe < 0.006) & ~(igual & (desenho | (longe > treme) | (np.minimum(L[w], L[q[i]]) < 0.12)))
                for j, mesma, vao in zip(v[bom], igual[bom], longe[bom]):
                    r = cruzam(t[i], t[j])
                    if mesma and r < 0.12: continue
                    if r > (miudo if vao < treme and not F[q[i]] and not F[q[j]] and n[q[i], 1] > -0.95 else minimo): ruins.append((round(float(r), 3), tuple(float(w) for w in np.round(T[q[i]].mean(axis=0), 1)), '/'.join(list(cores_z)[C[q[w]]] for w in (i, j))))
    soma = {}
    for t, p, _ in ruins: soma[tuple(round(v / 0.7) for v in p)] = soma.get(tuple(round(v / 0.7) for v in p), 0.0) + t
    ruins = [q for q in ruins if q[0] > minimo or soma[tuple(round(v / 0.7) for v in q[1])] > 0.05]
    vistos, limpo = set(), []
    for r, p, cor in sorted(ruins, reverse=True):
        c = tuple(round(v * 2) for v in p)
        if c not in vistos:
            vistos.add(c)
            limpo.append((r, p, cor))
    return limpo


def raso(partes, agua):
    saida = []
    for p in partes if agua is not None else ():
        if p.campos[0] != 'malha' or not len(p.tris): continue
        T = p.pontos[p.tris]
        n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
        for i in np.where((n[:, 1] > 0.1) & (np.abs(T[:, :, 1] - agua).max(axis=1) < 0.03))[0]: saida.append((round(float(n[i, 1]) / 2, 3), tuple(float(w) for w in np.round(T[i].mean(axis=0), 1)), p.cores[p.cor[p.tris[i, 0]]] + '/agua'))
    return saida


def uma(nome, pasta='ABISMO/', mostra=14):
    m = Mapa(nome, pasta)
    lista = m.confere()
    z = zfight(m.partes) + raso(m.partes, m.info.get('agua'))
    tipos = {}
    for q in lista: tipos.setdefault(q[0], []).append(q)
    for t, qs in tipos.items():
        print('  %s: %d' % (t, len(qs)))
        for q in qs[:mostra]: print('     (%.1f %.1f %.1f) %s %s' % (*q[2:5], '%.1f m2' % q[1] if q[1] else '', q[5]))
    if z: print('  Z-FIGHTING: %d lugares, maiores: %s' % (len(z), z[:8]))
    if m.info['erros']: print('  ERROS DE MONTAGEM: %d' % len(m.info['erros']))
    total = len(lista) + len(z) + len(m.info['erros'])
    print('  RESULTADO %s: %s' % (nome, 'LIMPO' if total == 0 else '%d problemas' % total))
    return total


if __name__ == '__main__':
    pasta = 'DEADZONE/' if '-zona' in sys.argv else 'ABISMO/'
    sys.exit(min(1, sum(uma(n, pasta) for n in sys.argv[1:] if not n.startswith('-'))))
