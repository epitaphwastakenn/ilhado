import glob, json, math, os, sys, time
from collections import Counter, defaultdict
from multiprocessing import Pool
import numpy as np
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import connected_components
from scipy.spatial import cKDTree
from ABISMO_cena import Cena, gira, raiz, modelos
from ABISMO_raios import Grade
from ABISMO_vistas import vistas

plantas = ('Cavern', 'Fungus', 'Grass', 'Leaf', 'Ivy', 'Pine', 'Lume', 'Moss', 'Mushroom', 'Hollow' + 'Moss', 'Vine', 'Fern', 'Scrub', 'Bush')
leves = ('Wood', 'Bark', 'Metal', 'Gold', 'Timber', 'Red', 'Banner', 'Glass', 'Steel', 'Brass', 'Cloth', 'Velvet', 'Canvas', 'Leather', 'Rope', 'Paper', 'Soot', 'Iron', 'Royal', 'Crimson', 'Rubber')
saida = os.path.join(raiz, 'Logs', 'detector')
classes = ('zfighting', 'vazado', 'solto', 'fresta', 'atravessa', 'virado', 'passagem', 'fino', 'letreiro')
rotulos = dict(zfighting='z-fighting', vazado='vê através', solto='solto no ar', fresta='fresta', atravessa='atravessa', virado='virado', passagem='passagem', fino='piso fino', letreiro='letreiro')


def tx(p): return '(%.2f %.2f %.2f)' % tuple(p)


class Detector:
    def __init__(self, nome):
        self.c = Cena(nome)
        self.nome = nome
        self.achados = []
        self.avessos = []
        c = self.c
        self.volta = np.full(len(c.T), -2, np.int64)
        self.volta[c.de] = np.arange(len(c.de))
        self.meus = np.flatnonzero(c.dono == 0)
        self.menor = (c.ghi - c.glo).min(axis=1)
        self.maior = (c.ghi - c.glo).max(axis=1)

    def tri(self, q):
        r = np.full(len(q), -1, np.int64)
        f = (q >= 0) & (q < len(self.c.de))
        r[f] = self.c.de[q[f]]
        return r

    def quem(self, tris):
        c = self.c
        partes = Counter(c.partes[i] for i in c.parte[tris]).most_common(2)
        cores = Counter(c.cores[i] for i in c.cor[tris]).most_common(3)
        return ' + '.join(limpa(p) for p, _ in partes), '/'.join(q for q, _ in cores)

    def anota(self, classe, gravidade, p, texto, tam=0.0, tris=None, olho=None, n=None):
        parte, cor = self.quem(np.asarray(tris)) if tris is not None and len(tris) else ('', '')
        p = [round(float(q), 3) for q in p]
        a = dict(classe=classe, gravidade=int(gravidade), p=p, texto=texto, tamanho=round(float(tam), 4), parte=parte, cor=cor)
        if olho is not None: a['olho'] = [round(float(q), 3) for q in olho]
        if n is not None: a['n'] = [round(float(q), 3) for q in n]
        self.achados.append(a)

    def zfighting(self):
        c = self.c
        tris = self.meus[~c.vidro[self.meus]] if c.dono.max() == 0 else np.flatnonzero(~c.vidro)
        tri, p, a = c.amostras(tris[c.area[tris] > 2e-5], 6.0, 24)
        folga = 0.0056
        n = c.N[tri]
        t, q = c.vista.raios(p + n * folga, -n, folga * 2, lado=1, ignora=self.volta[tri])
        j = self.tri(q)
        f = np.flatnonzero(j >= 0)
        tri, p, a, n, j, t = tri[f], p[f], a[f], n[f], j[f], np.abs(t[f] - folga)
        f = np.einsum('ij,ij->i', n, c.N[j]) > 0.9997
        f &= (c.cor[tri] != c.cor[j]) | (c.tipo[c.parte[tri]] != c.tipo[c.parte[j]]) | (np.linalg.norm(c.S[tri].mean(axis=1) - c.S[j].mean(axis=1), axis=1) > 0.07)
        f &= (c.dono[tri] == 0) | (c.dono[j] == 0)
        tri, p, a, n, j, t = tri[f], p[f], a[f], n[f], j[f], t[f]
        v, olho = c.visivel(p + n * 0.0067, n)
        grupos = defaultdict(list)
        for i in np.flatnonzero(v):
            x, y = c.grupo[tri[i]], c.grupo[j[i]]
            grupos[(min(x, y), max(x, y), *np.round(p[i] / 2.0).astype(int))].append(i)
        for k, ids in grupos.items():
            ids = np.array(ids)
            lado = c.grupo[tri[ids]] == k[0]
            area = max(a[ids][lado].sum(), a[ids][~lado].sum())
            if area < 0.0004: continue
            vao = float(np.median(t[ids]))
            i = ids[np.argmin(np.linalg.norm(p[ids] - p[ids].mean(axis=0), axis=1))]
            g = 3 if vao < 0.0007 else 2 if vao < 0.0025 else 1
            if area < 0.004: g = min(g, 2) if area > 0.0015 else 1
            outra = '' if k[0] != k[1] else ', na mesma peça'
            self.anota('zfighting', g, p[i], '%s sobre %s, folga %.1f mm, %.0f cm2%s' % (c.cores[c.cor[tri[i]]], c.cores[c.cor[j[i]]], vao * 1000, area * 1e4, outra), area, np.r_[tri[ids], j[ids]], olho[i], n[i])

    def vazado(self):
        c = self.c
        tris = self.meus[~c.vidro[self.meus] & (c.area[self.meus] > 1.5e-4)]
        tri, p, a = c.amostras(tris, 5.0, 20)
        n = -c.N[tri]
        t, q = c.vista.raios(p - n * 0.0006, n, 0.021, lado=-1, qualquer=True, ignora=self.volta[tri])
        f = q < 0
        tri, p, a, n = tri[f], p[f], a[f], n[f]
        v, olho = c.visivel(p, n, folga=0.0006)
        tri, p, a, n, olho = tri[v], p[v], a[v], n[v], olho[v]
        if not len(tri): return
        d = p - olho
        L = np.linalg.norm(d, axis=1)
        d /= L[:, None]
        t, q = c.vista.raios(p + d * 0.001, d, 60, lado=1)
        f = t > 0.06
        tri, p, a, n, olho, t, L = tri[f], p[f], a[f], n[f], olho[f], t[f], L[f]
        grupos = defaultdict(list)
        for i in range(len(tri)): grupos[(c.parte[tri[i]], *np.round(p[i] / 1.6).astype(int))].append(i)
        for k, ids in grupos.items():
            ids = np.array(ids)
            area = a[ids].sum()
            if area < 0.004: continue
            i = ids[np.argmin(np.linalg.norm(p[ids] - np.median(p[ids], axis=0), axis=1))]
            longe = float(np.median(t[ids]))
            g = 3 if area > 0.12 and longe > 0.2 else 2 if area > 0.02 else 1
            if L[ids].min() > 9: g = min(g, 2) if area > 0.5 else 1
            fundo = 'aparece o vazio' if longe > 50 else 'aparece o que está %.1f m atrás' % longe
            lado = 'por baixo' if n[ids][:, 1].mean() < -0.6 else 'por cima' if n[ids][:, 1].mean() > 0.6 else 'pelo lado'
            if g > 1: self.avessos += [[*c.T[q].mean(axis=0).round(3).tolist(), *c.N[q].round(3).tolist(), c.T[q].round(4).tolist(), c.cores[c.cor[q]]] for q in np.unique(tri[ids])]
            self.anota('vazado', g, p[i], 'face que falta vista %s, %.2f m2, %s' % (lado, area, fundo), area, tri[ids], olho[i], n[i])

    def ligacoes(self):
        c = self.c
        pai = np.arange(c.ngrupos)
        pares_a, pares_b = [], []
        g3 = np.repeat(c.grupo, 3)
        ordem = np.random.default_rng(3).permutation(len(g3))
        ordem = ordem[np.argsort(g3[ordem], kind='stable')]
        g = g3[ordem]
        ini = np.searchsorted(g, np.arange(c.ngrupos))
        lugar = np.arange(len(g)) - ini[g]
        todos = Grade(c.T)
        principal = np.zeros(c.ngrupos, bool)
        for volta, (de, ate) in enumerate(((0, 14), (14, 90), (90, 600))):
            f = ordem[(lugar >= de) & (lugar < ate) & ~principal[g]]
            if len(f):
                p = c.T.reshape(-1, 3)[f]
                if volta == 1:
                    tr = np.flatnonzero(~principal[c.grupo])
                    q, pp, _ = c.amostras(tr, 60.0, 30)
                    p = np.concatenate([p, pp])
                    dono = np.concatenate([g3[f], c.grupo[q]])
                else: dono = g3[f]
                for i in range(0, len(p), 200_000):
                    for ri, tri, dd in todos.pares(p[i:i + 200_000].astype(np.float32), 0.016):
                        x, y = dono[i:i + 200_000][ri], c.grupo[tri]
                        m = x != y
                        k = np.unique(x[m].astype(np.int64) * c.ngrupos + y[m])
                        pares_a.append(k // c.ngrupos)
                        pares_b.append(k % c.ngrupos)
            tr = np.flatnonzero(~principal[c.grupo])
            for x, y in ((0, 1), (1, 2), (2, 0)) if volta else ():
                o, e = c.T[tr, x], c.T[tr, y]
                t, q = todos.raios(o, e - o, 1.0, ignora=tr)
                m = q >= 0
                x_, y_ = c.grupo[tr[m]], c.grupo[q[m]]
                m = x_ != y_
                pares_a.append(x_[m])
                pares_b.append(y_[m])
            A, B = np.concatenate(pares_a), np.concatenate(pares_b)
            _, rot = connected_components(coo_matrix((np.ones(len(A), np.int8), (A, B)), shape=(c.ngrupos, c.ngrupos)), directed=False)
            baixo = c.glo[:, 1] - c.relevo((c.glo[:, 0] + c.ghi[:, 0]) / 2, (c.glo[:, 2] + c.ghi[:, 2]) / 2) < 0.06
            peso = np.bincount(rot, c.garea)
            firme = np.zeros(rot.max() + 1, bool)
            firme[peso.argmax()] = True
            firme[rot[baixo]] = True
            principal = firme[rot]
        self.bloco, self.firme = rot, principal
        self.toques = A, B
        self.todos = todos

    def solto(self):
        c = self.c
        if not hasattr(self, 'toques'): self.ligacoes()
        ruins = np.unique(self.bloco[~self.firme & (c.gdono == 0)])
        for b in ruins:
            gs = np.flatnonzero(self.bloco == b)
            lo, hi = c.glo[gs].min(axis=0), c.ghi[gs].max(axis=0)
            tris = np.flatnonzero(np.isin(c.grupo, gs))
            if c.area[tris].sum() < 0.0006 or (c.dono[tris] != 0).any(): continue
            tr, p, _ = c.amostras(tris, 30, 6)
            if len(p) > 60: tr, p = tr[::len(p) // 60 + 1], p[::len(p) // 60 + 1]
            v, olho = c.visivel(p, c.N[tr])
            if not v.any(): continue
            dist = 9.9
            for raio in (0.04, 0.15, 0.5):
                d, _ = self.todos.perto(p, raio, exclui=np.zeros(len(p), np.int64), grupo=np.isin(c.grupo, gs) * 0 + np.where(np.isin(c.grupo, gs), 0, 1))
                if np.isfinite(d).any():
                    dist = float(d.min())
                    break
            i = np.flatnonzero(v)[0]
            tam = float((hi - lo).max())
            so_luz = all(c.tipo[c.gparte[g]] == 'brilho' for g in gs)
            gr = 3 if tam > 0.25 and dist > 0.055 or tam > 1.2 and dist > 0.03 else 2 if tam > 0.1 and dist > 0.02 else 1
            if so_luz and tam < 0.3: gr = 1
            planta = all(c.cores[q].startswith(plantas) for q in np.unique(c.cor[tris]))
            if planta: gr = 1 if tam < 0.6 else min(gr, 2)
            onde = 'nada em volta até 50 cm' if dist > 9 else 'a %.1f cm do mais próximo' % (dist * 100)
            self.anota('solto', gr, (lo + hi) / 2, '%d pedaços, %.2f x %.2f x %.2f m, %s' % (len(gs), *(hi - lo), onde), tam, tris, olho[i], c.N[tr[i]])

    def fresta(self):
        c = self.c
        f = self.meus[(np.abs(c.N[self.meus, 1]) < 0.35) & (c.area[self.meus] > 0.02) & ~c.vidro[self.meus] & ~c.movel[c.parte[self.meus]]]
        tri, p, a = c.amostras(f, 8.0, 40)
        n = c.N[tri]
        t, q = c.vista.raios(p + n * 0.002, n, 0.16, lado=0)
        j = self.tri(q)
        m = (j >= 0) & (t > 0.016)
        tri, p, a, n, j, t = tri[m], p[m], a[m], n[m], j[m], t[m]
        m = (np.einsum('ij,ij->i', n, c.N[j]) < -0.97) & (c.area[j] > 0.01) & ~c.movel[c.parte[j]]
        tri, p, a, n, j, t = tri[m], p[m], a[m], n[m], j[m], t[m]
        pedra = np.array([not any(q in nome for q in leves) for nome in c.cores])
        m = pedra[c.cor[tri]] & pedra[c.cor[j]]
        tri, p, a, n, j, t = tri[m], p[m], a[m], n[m], j[m], t[m]
        if not len(tri): return
        v, olho = c.visivel(p, n)
        meio = p + n * (t / 2)[:, None]
        grupos = defaultdict(list)
        chave = np.round(np.stack([np.abs(n[:, 0]), np.abs(n[:, 2]), np.abs(np.einsum('ij,ij->i', n * np.sign(n[:, :1] + n[:, 2:] + 1e-9), meio))], axis=1) * (10, 10, 12)).astype(int)
        for i in range(len(tri)): grupos[(*chave[i], *np.round(meio[i][[0, 2]] / 2.5).astype(int))].append(i)
        for k, ids in grupos.items():
            ids = np.array(ids)
            if not v[ids].any(): continue
            alto = np.ptp(p[ids][:, 1])
            largo = np.ptp(p[ids][:, [0, 2]], axis=0).max()
            if max(alto, largo) < 0.7 or v[ids].mean() < 0.15: continue
            i = ids[np.flatnonzero(v[ids])[0]]
            vao = float(np.median(t[ids]))
            fundo = np.linalg.norm(olho[i] - p[i])
            g = 3 if alto > 1.0 and v[ids].sum() >= 3 and vao > 0.02 else 2 if max(alto, largo) > 1.2 else 1
            self.anota('fresta', g, p[i], 'vão de %.1f cm entre duas faces, %.1f m de altura por %.1f m' % (vao * 100, alto, largo), alto, np.r_[tri[ids], j[ids]], olho[i], n[i])

    def rasgo(self):
        c = self.c
        pedra = np.array([not any(q in nome for q in leves + plantas) for nome in c.cores])
        f = self.meus[(np.abs(c.N[self.meus, 1]) < 0.3) & (c.area[self.meus] > 0.05) & ~c.vidro[self.meus] & ~c.movel[c.parte[self.meus]] & pedra[c.cor[self.meus]]]
        A, B, T = [], [], []
        for x, y in ((0, 1), (1, 2), (2, 0)):
            a, b = c.T[f, x], c.T[f, y]
            L = np.linalg.norm(b - a, axis=1)
            m = (L > 0.6) & (np.abs(b[:, 1] - a[:, 1]) > 0.85 * L)
            A.append(a[m])
            B.append(b[m])
            T.append(f[m])
        a, b, tr = np.concatenate(A), np.concatenate(B), np.concatenate(T)
        if not len(tr): return
        L = np.linalg.norm(b - a, axis=1)
        k = np.clip((L / 0.4).astype(int), 2, 14)
        r = np.repeat(np.arange(len(L)), k)
        s = (np.arange(len(r)) - np.repeat(np.cumsum(k) - k, k) + 0.5) / k[r]
        p = a[r] + (b - a)[r] * s[:, None]
        n = c.N[tr[r]]
        fora = np.cross((b - a)[r] / L[r, None], n)
        meio = c.T[tr[r]].mean(axis=1)
        fora[np.einsum('ij,ij->i', fora, meio - p) > 0] *= -1
        t, _ = c.vista.raios(p + fora * 0.012 + n * 0.02, -n, 0.17, qualquer=True)
        m = ~np.isfinite(t)
        p, n, fora, r = p[m], n[m], fora[m], r[m]
        largo = np.full(len(p), np.inf)
        for w in (0.025, 0.04, 0.06, 0.08, 0.1, 0.125, 0.15):
            v = np.flatnonzero(~np.isfinite(largo))
            if not len(v): break
            t, q = c.vista.raios(p[v] + fora[v] * w + n[v] * 0.03, -n[v], 0.06, lado=1)
            j = self.tri(q)
            ok = (j >= 0) & (np.einsum('ij,ij->i', c.N[j], n[v]) > 0.97) & (c.area[j] > 0.04) & pedra[c.cor[j]] & ~c.movel[c.parte[j]]
            largo[v[ok]] = w
        m = np.isfinite(largo)
        p, n, fora, r, largo = p[m], n[m], fora[m], r[m], largo[m]
        if not len(p): return
        v, olho = c.visivel(p + fora * (largo / 2)[:, None], n, folga=-0.05)
        grupos = defaultdict(list)
        for i in np.flatnonzero(v): grupos[tuple(np.round(p[i][[0, 2]] / 0.35).astype(int))].append(i)
        for ids in grupos.values():
            ids = np.array(ids)
            alto = np.ptp(p[ids][:, 1]) + 0.4
            if len(ids) < 2 or alto < 0.8: continue
            i = ids[len(ids) // 2]
            fundo, _ = c.vista.raios((p[ids] + fora[ids] * (largo[ids] / 2)[:, None]), -n[ids], 9, lado=1)
            fundo = float(np.median(np.minimum(fundo, 9)))
            if fundo < 0.2: continue
            self.anota('fresta', 3 if fundo > 0.4 and alto > 1.2 else 2, p[i], 'rasgo de %.0f cm entre duas partes que deviam se juntar, %.1f m de altura, dá para ver %.1f m para dentro' % (float(np.median(largo[ids])) * 100, alto, fundo), alto, tr[r[ids]], olho[i], n[i])

    def volume(self, centro, yaw, x0, x1, y0, y1, z0, z1, passo=0.11):
        def linha(a, b): return np.linspace(a, b, max(2, int((b - a) / passo) + 2))
        X, Y, Z = linha(x0, x1), linha(y0, y1), linha(z0, z1)
        o, d = [], []
        for u, w, a, b, monta in ((Y, Z, x0, x1, lambda s, u_, w_: (s, u_, w_)), (X, Z, y0, y1, lambda s, u_, w_: (u_, s, w_)), (X, Y, z0, z1, lambda s, u_, w_: (u_, w_, s))):
            for q in u:
                for r in w:
                    o.append(monta(a, q, r))
                    d.append(np.subtract(monta(b, q, r), monta(a, q, r)))
        o, d = gira(np.array(o, float), yaw) + centro, gira(np.array(d, float), yaw)
        pontos, tris = [], []
        for ida in (1, -1):
            oo, dd = (o, d) if ida == 1 else (o + d, -d)
            t, q = self.c.vista.raios(oo, dd, 1.0)
            j = self.tri(q)
            f = j >= 0
            pontos.append(oo[f] + dd[f] * t[f, None])
            tris.append(j[f])
        return np.concatenate(pontos), np.concatenate(tris)

    def livre(self, p, yaw, lados, alturas, alcance):
        frente, lado = gira(np.array((0, 0, 1.0)), yaw), gira(np.array((1.0, 0, 0)), yaw)
        o = np.array([p + lado * u + (0, h, 0) for u in lados for h in alturas])
        t, q = self.c.vista.raios(o, np.broadcast_to(frente, o.shape), alcance)
        k = int(np.argmin(t))
        return min(float(t[k]), alcance), self.tri(q[k:k + 1])

    def encosta(self, m, yaw):
        c = self.c
        for giro in (0, 90, 180, 270):
            meio = 0.32 if giro % 180 == 0 else 0.47
            t, q = self.livre(m['p'], yaw + giro, (-0.42, -0.2, 0, 0.2, 0.42), (0.15, 0.4, 0.8), meio + 0.26)
            if q[0] < 0 or not c.movel[c.parte[q[0]]]: continue
            g = c.grupo[q[0]]
            if self.maior[g] > 2.2: continue
            lado = {0: 'nas costas', 180: 'na frente'}.get(giro, 'do lado')
            self.anota('virado', 3 if giro == 180 else 2, m['p'] + (0, 0.3, 0), 'baú/caixa "%s" espremido: %s de %.1f m %s, %.0f cm dele' % (m['tag'], c.cores[c.cor[q[0]]], self.maior[g], lado, max(0, t - meio) * 100), 0.3, q, self.olho_de(m['p']))
            return

    def abre_livre(self, p, yaw):
        def espaco(giro):
            d, u = gira(np.array((0, 0, 1.0)), giro), gira(np.array((1.0, 0, 0)), giro)
            o = np.array([p + u * s * 0.4 + (0, h, 0) for s in (-1, 0, 1) for h in (0.35, 0.95)])
            t = float(min(2.4, self.c.duro.raios(o, np.broadcast_to(d, o.shape), 2.4)[0].min()))
            piso = np.isfinite(self.c.duro.raios((p + d + (0, 0.6, 0))[None], np.array([(0, -1.0, 0)]), 1.1)[0][0])
            return t if piso or t < 1 else 0.2
        melhor, certo = -1e9, yaw
        for i, giro in enumerate((0, 180, 90, 270)):
            nota = espaco(yaw + giro + 180) - espaco(yaw + giro) * 0.25 - (1.2 if i > 1 else 0)
            if nota > melhor + 0.05: melhor, certo = nota, yaw + giro
        return certo

    def olho_de(self, p, n=None):
        d, i = self.c.arvore.query(np.asarray(p) + (0, 0.6, 0), k=min(60, len(self.c.olhos)))
        for q in i[d > 1.1][::4]:
            alvo = np.asarray(p) + (0, 0.35, 0)
            v = alvo - self.c.olhos[q]
            t, _ = self.c.vista.raios(self.c.olhos[q][None], v[None], 0.97, lado=1)
            if not np.isfinite(t[0]): return self.c.olhos[q]
        return self.c.olhos[i[np.argmax(d > 1.1)]]

    def caixas(self):
        c = self.c
        morta = self.nome.startswith('DEADZONE')
        for m in c.marcas.get('caixa', []):
            if m['dono']: continue
            if not morta: m = dict(m, yaw=m['yaw'] + 180)
            p = m['p']
            y0 = 0.0
            pts, tris = self.volume(p, m['yaw'], -0.45, 0.45, 0.07, 0.62, -0.28, 0.28)
            if len(tris) >= 3:
                q = gira(pts - p, -m['yaw'])
                fundo = float(min(np.ptp(q[:, 0]) + 0.01, 0.9))
                self.anota('atravessa', 3 if len(tris) > 8 else 2, p + (0, 0.3, 0), 'baú/caixa "%s" com coisa dentro dele (%d raios, %.2f m de largura)' % (m['tag'], len(tris), fundo), fundo, tris, self.olho_de(p))
            self.encosta(m, self.abre_livre(p, m['yaw']) if morta else m['yaw'])
            saque = m['yaw'] if morta else m['yaw'] + 180
            tras, quem_t = self.livre(p + gira(np.array((0, 0, 0.33)), saque), saque, (-0.4, 0, 0.4), (0.3, 0.6, 0.95), 2.4)
            frente, quem_f = self.livre(p + gira(np.array((0, 0, -0.33)), saque), saque + 180, (-0.4, 0, 0.4), (0.3, 0.6, 0.95), 2.4)
            if morta:
                giro = self.abre_livre(p, m['yaw'])
                frente, quem_f = self.livre(p + gira(np.array((0, 0, -0.33)), giro), giro + 180, (-0.4, 0, 0.4), (0.3, 0.6, 0.95), 2.4)
                if frente < 0.8: self.anota('virado', 3 if frente < 0.5 else 2, p + (0, 0.3, 0), 'caixa "%s" abre para %.2f m de espaço, mesmo depois de o jogo escolher o lado' % (m['tag'], frente), frente, quem_f[quem_f >= 0], self.olho_de(p))
                lados = [frente, tras]
                for g in (90, 270): lados.append(self.livre(p, m['yaw'] + g, (-0.4, 0, 0.4), (0.3, 0.6, 0.95), 2.4)[0] - 0.33)
                if max(lados) < 0.8: self.anota('virado', 3, p + (0, 0.3, 0), 'caixa "%s" sem frente livre para nenhum lado: melhor %.2f m' % (m['tag'], max(lados)), max(lados), quem_f[quem_f >= 0], self.olho_de(p))
                continue
            if frente < 0.8:
                g = 3 if tras > frente + 0.3 else 2
                self.anota('virado', g, p + (0, 0.3, 0), 'baú/caixa "%s" abre para %.2f m de espaço; atrás dele tem %.2f m%s' % (m['tag'], frente, tras, ' (ao contrário)' if tras > frente + 0.3 else ''), frente, quem_f[quem_f >= 0], self.olho_de(p))
            elif tras > 2.0 and tras > frente + 0.6: self.anota('virado', 1, p + (0, 0.3, 0), 'baú/caixa "%s" de costas para o lado mais aberto (frente %.2f m, costas %.2f m)' % (m['tag'], frente, tras), frente, None, self.olho_de(p))

    def passagens(self):
        c = self.c
        feitos = []
        for tipo in ('folha', 'porta', 'passa', 'entrada'):
            for m in c.marcas.get(tipo, []):
                if m['dono']: continue
                w = m['s'][0]
                h = m['s'][1] if m['s'][1] > 1 else 2.1
                feitos.append(m['p'])
                self.passagem(m['p'], m['yaw'], w, h, '%s %s' % (tipo, m['tag']), dobra=0.35)
        f = np.flatnonzero((c.N[:, 1] < -0.97) & (c.area > 0.02) & (c.dono == 0) & ~c.movel[c.parte] & ~c.vidro)
        if not len(f): return
        tri, p, a = c.amostras(f, 3.0, 8)
        t, q = c.vista.raios(p - (0, 0.003, 0), np.broadcast_to((0, -1.0, 0), p.shape), 4.2, lado=1)
        m = (t > 1.85) & (t < 4.0)
        tri, p, t = tri[m], p[m], t[m]
        if not len(tri): return
        chao = p - np.c_[np.zeros(len(t)), t, np.zeros(len(t))]
        perto = cKDTree(c.nos).query(chao, distance_upper_bound=0.8)[0] if len(c.nos) else np.full(len(p), np.inf)
        m = np.isfinite(perto)
        tri, p, t, chao = tri[m], p[m], t[m], chao[m]
        vistos = [np.asarray(q) for q in feitos]
        ordem = np.argsort(-c.area[tri], kind='stable')
        _, prim = np.unique(np.round(np.c_[chao[ordem] / 0.7]).astype(np.int64) @ (1, 100_003, 10_000_000_019), return_index=True)
        for i in ordem[np.sort(prim)]:
            if any(np.hypot(*(v - chao[i])[[0, 2]]) < 1.3 and abs(v[1] - chao[i][1]) < 1.2 for v in vistos): continue
            melhor = None
            for giro in range(0, 180, 15):
                r = [self.lado_(chao[i], giro + 90 + g) for g in (0, 180)]
                w = r[0] + r[1]
                if 0.8 <= w <= 4.2 and (melhor is None or w < melhor[0]): melhor = (w, giro, (r[0] - r[1]) / 2)
            if melhor is None: continue
            w, giro, desvio = melhor
            alem = [self.alto_(chao[i], giro + g, t[i]) for g in (0, 180)]
            if max(alem) > 0.75: continue
            if not self.umbral(chao[i] + gira(np.array((desvio, 0, 0)), giro), giro, w): continue
            centro = chao[i] + gira(np.array((desvio, 0, 0)), giro)
            vistos.append(centro)
            self.passagem(centro, giro, w, min(2.2, float(t[i])), 'vão sem porta', dobra=0.35)

    def lado_(self, p, giro):
        d = gira(np.array((0, 0, 1.0)), giro)
        o = np.array([p + (0, h, 0) for h in (1.25, 1.75)])
        t, _ = self.c.vista.raios(o, np.broadcast_to(d, o.shape), 4.5)
        return float(min(t.max(), 9))

    def umbral(self, p, giro, w):
        o, d = [], []
        for lado in (-1, 1):
            for h in (1.45, 1.8):
                for ida in (-1, 1):
                    o.append(((w / 2 + 0.14) * lado, h, 1.3 * ida))
                    d.append((0, 0, -float(ida)))
        t, _ = self.c.vista.raios(gira(np.array(o), giro) + p, gira(np.array(d), giro), 1.3, lado=1)
        bom = (np.isfinite(t) & (t > 0.2)).reshape(2, 2, 2)
        return bom.any(axis=2).all() and bom.sum() >= 5

    def alto_(self, p, giro, t):
        d = gira(np.array((0, 0, 1.0)), giro)
        for s in (0.15, 0.3, 0.45, 0.6, 0.75, 0.9):
            r, _ = self.c.vista.raios((p + d * s + (0, t - 0.25, 0))[None], np.array([(0, 1.0, 0)]), 0.8)
            if r[0] > 0.6: return s
        return 0.9

    def passagem(self, p, yaw, w, h, nome, dobra=0.35):
        c = self.c
        meia = w / 2 - 0.08
        if meia < 0.2: return
        xs = np.arange(-meia, meia + 0.01, 0.1)
        ys = np.array((0.35, 0.6, 0.9, 1.2, 1.5, min(1.75, h - 0.1)))
        X, Y = np.meshgrid(xs, ys, indexing='ij')
        L = 1.0
        base = np.stack([X.ravel(), Y.ravel(), np.full(X.size, -L)], axis=1)
        o = gira(base, yaw) + p
        d = np.broadcast_to(gira(np.array((0, 0, 1.0)), yaw), o.shape)
        t1, q1 = c.vista.raios(o, d, 2 * L)
        t2, q2 = c.vista.raios(o + d * 2 * L, -d, 2 * L)
        bate = (np.isfinite(t1) | np.isfinite(t2)).reshape(X.shape)
        colunas = bate.any(axis=1)
        largo = atual = 0
        for b in colunas:
            atual = 0 if b else atual + 1
            largo = max(largo, atual)
        vao = largo * 0.1 + 0.06 if largo < len(xs) else w
        fechado = colunas.mean()
        if vao >= min(1.0, w * 0.72) and fechado < 0.2: return
        j = np.r_[self.tri(q1), self.tri(q2)]
        j = j[j >= 0]
        if not len(j): return
        pts = np.r_[(o + d * np.where(np.isfinite(t1), t1, 0)[:, None])[np.isfinite(t1)], (o + d * (2 * L - np.where(np.isfinite(t2), t2, 0))[:, None])[np.isfinite(t2)]]
        meio = np.median(pts, axis=0)
        g = 3 if vao < 0.9 else 2 if vao < 1.3 else 1
        if vao < 0.25 and fechado > 0.95 and nome.startswith('vão'): return
        self.anota('passagem', g, meio, '%s de %.2f m com só %.2f m livres' % (nome, w, vao), w - vao, j, self.olho_de(p + (0, 0.6, 0)))

    def fino(self):
        c = self.c
        f = np.flatnonzero((c.N[:, 1] > 0.97) & (c.dono == 0) & ~c.movel[c.parte] & ~c.vidro & (c.area > 1e-3))
        if not len(f): return
        idx = c.vertice[f]
        e = np.concatenate([idx[:, [0, 1]], idx[:, [1, 2]], idx[:, [2, 0]]])
        dono = np.tile(f, 3)
        k = np.sort(e, axis=1)
        chave = k[:, 0].astype(np.int64) * (c.vertice.max() + 1) + k[:, 1]
        _, prim, conta = np.unique(chave, return_index=True, return_counts=True)
        borda = prim[conta == 1]
        lado = borda // len(f)
        tr = dono[borda]
        a = c.T[tr, lado]
        b = c.T[tr, (lado + 1) % 3]
        L = np.linalg.norm(b - a, axis=1)
        m = L > 0.12
        tr, a, b, L = tr[m], a[m], b[m], L[m]
        fora = np.cross(b - a, (0, 1.0, 0)) / L[:, None]
        terceiro = c.T[tr].mean(axis=1)
        troca = np.einsum('ij,ij->i', fora, terceiro - a) > 0
        fora[troca] *= -1
        n = np.clip((L / 0.4).astype(int), 1, 12)
        r = np.repeat(np.arange(len(L)), n)
        s = (np.arange(len(r)) - np.repeat(np.cumsum(n) - n, n) + 0.5) / n[r]
        p = a[r] + (b - a)[r] * s[:, None]
        fo = fora[r]
        baixo = np.broadcast_to((0, -1.0, 0), p.shape)
        t, q = c.vista.raios(p + fo * 0.12 + (0, 0.06, 0), baixo, 0.75, lado=1)
        t2, q2 = c.vista.raios(p + (0, 0.05, 0), fo, 0.16)
        t3, _ = c.vista.raios(p + fo * 0.004 + (0, -0.01, 0), fo, 0.12)
        solto = (q < 0) & (q2 < 0) & ~np.isfinite(t3)
        dentro = p - fo * 0.12
        t, q = c.vista.raios(dentro + (0, 0.02, 0), baixo, 0.72, lado=-1)
        j = self.tri(q)
        grosso = np.where(j >= 0, t - 0.02, 0.9)
        meio = p + fo * 0.1 - np.c_[np.zeros(len(p)), np.minimum(grosso, 0.7) / 2, np.zeros(len(p))]
        t4, _ = c.vista.raios(meio, -fo, 0.2, lado=1)
        aberta = ~np.isfinite(t4) & (grosso > 0.02)
        fino = solto & (j >= 0) & (grosso > 0.012) & ((grosso < 0.249) | aberta & (grosso < 0.65))
        abaixo, _ = c.vista.raios(dentro - np.c_[np.zeros(len(p)), grosso + 0.004, np.zeros(len(p))], baixo, 0.6, lado=1)
        fino &= ~np.isfinite(abaixo)
        larga, _ = c.vista.raios(p - fo * 0.9 + (0, 0.05, 0), baixo, 0.12, lado=1)
        fino &= np.isfinite(larga)
        ids = np.flatnonzero(fino)
        if not len(ids): return
        anda = cKDTree(c.nos).query(dentro[ids], distance_upper_bound=0.75)[0]
        ids = ids[np.isfinite(anda)]
        v, olho = c.visivel(p[ids] - (0, 0.03, 0), fo[ids], folga=0.05)
        ids, olho = ids[v], olho[v]
        grupos = defaultdict(list)
        for x, i in enumerate(ids): grupos[(c.grupo[tr[r[i]]], bool(aberta[i]), *np.round(p[i] / 6).astype(int))].append(x)
        for k, xs in grupos.items():
            i = ids[np.array(xs)]
            compr = (L[r[i]] / n[r[i]]).sum()
            if compr < 0.8: continue
            esp = float(np.median(grosso[i]))
            texto = 'piso de %.0f cm com a lateral faltando, parece uma folha: %.1f m de borda à mostra' if k[1] else 'piso de só %.0f cm com %.1f m de borda à mostra'
            self.anota('fino', 3 if compr > 1.5 and (k[1] or esp < 0.2) else 2, p[i[0]], texto % (esp * 100, compr), compr, tr[r[i]], olho[xs[0]], fo[i[0]])

    def letreiro(self):
        c = self.c
        ntri = np.bincount(c.grupo)
        maior = np.zeros(c.ngrupos, np.int64)
        ordem = np.argsort(c.area)
        maior[c.grupo[ordem]] = ordem
        n0 = c.N[maior]
        proj = np.einsum('ijk,ik->ij', c.T, n0[c.grupo])
        alto, baixo = np.full(c.ngrupos, -np.inf), np.full(c.ngrupos, np.inf)
        np.maximum.at(alto, c.grupo, proj.max(axis=1))
        np.minimum.at(baixo, c.grupo, proj.min(axis=1))
        esp = alto - baixo
        chapa = (esp < 0.03) & (self.maior < 3.0) & (self.maior > 0.008) & (ntri < 900) & (c.gdono == 0) & np.array(['crosta' not in c.partes[q] for q in c.gparte])
        f = np.flatnonzero(chapa[c.grupo] & (np.einsum('ij,ij->i', c.N, n0[c.grupo]) > 0.95) & ~c.vidro)
        if not len(f): return
        tri, p, a = c.amostras(f, 900.0, 5)
        g = c.grupo[tri]
        conta = np.bincount(g, minlength=c.ngrupos)
        n = n0[g]
        t, q = c.vista.raios(p - n * 0.0003, -n, 0.25, lado=1)
        j = self.tri(q)
        t = np.where(j >= 0, t, 0.25)
        perto = np.full(c.ngrupos, np.inf)
        np.minimum.at(perto, g, t)
        preso = perto <= esp + 0.012
        solta = t > np.maximum(perto[g] + 0.012, esp[g] + 0.014)
        peso = np.bincount(g, a, c.ngrupos)
        fora = np.bincount(g, a * solta, c.ngrupos) / np.maximum(peso, 1e-12)
        letra = chapa & (esp < 0.012) & (self.maior < 0.4)
        feitas = self.palavras(letra, g, j, t, tri, p, n0)
        cor = np.zeros(c.ngrupos, np.int64)
        cor[c.grupo] = c.cor
        papel = np.array([any(q in nome for q in ('Paper', 'Parch', 'Wood', 'Bark', 'Metal', 'Leaf') + plantas) for nome in c.cores])[cor]
        ruins = np.flatnonzero(chapa & preso & (fora > 0.06) & (fora < 0.8) & (conta >= 3) & (esp < 0.006) & ~feitas & ~papel)
        for k in ruins:
            ids = np.flatnonzero((g == k) & solta)
            largura = np.ptp(p[ids], axis=0).max() if len(ids) > 1 else 0
            if peso[k] * fora[k] < 0.0003: continue
            v, olho = c.visivel(p[ids], n[ids])
            if not v.any(): continue
            i = np.flatnonzero(v)[0]
            passa = t[ids[i]]
            area = peso[k] * fora[k]
            gr = 3 if passa > 0.05 and c.tipo[c.gparte[k]] == 'brilho' else 1
            self.anota('letreiro', gr, p[ids[i]], 'chapa fina sai %.0f%% para fora do que segura (%.0f cm2 no ar, %s atrás)' % (fora[k] * 100, area * 1e4, 'nada' if passa >= 0.25 else '%.1f cm' % (passa * 100)), area, np.r_[tri[ids], j[g == k][j[g == k] >= 0]], olho[i], n[ids[i]])

    def palavras(self, letra, g, j, t, tri, p, n0):
        c = self.c
        feitas = np.zeros(c.ngrupos, bool)
        ls = np.flatnonzero(letra & (np.bincount(g, minlength=c.ngrupos) > 0))
        if len(ls) < 3: return feitas
        cor = np.zeros(c.ngrupos, np.int64)
        cor[c.grupo] = c.cor
        meio = (c.glo[ls] + c.ghi[ls]) / 2
        arv = cKDTree(meio)
        pares = arv.query_pairs(0.45, output_type='ndarray')
        if not len(pares): return feitas
        x, y = pares.T
        d = np.linalg.norm(meio[x] - meio[y], axis=1)
        tam = np.maximum(self.maior[ls[x]], self.maior[ls[y]])
        ok = (cor[ls[x]] == cor[ls[y]]) & (c.gparte[ls[x]] == c.gparte[ls[y]]) & (np.einsum('ij,ij->i', n0[ls[x]], n0[ls[y]]) > 0.9) & (d < tam * 2.4) & (np.abs(np.einsum('ij,ij->i', meio[x] - meio[y], n0[ls[x]])) < 0.01)
        _, rot = connected_components(coo_matrix((np.ones(ok.sum(), np.int8), (x[ok], y[ok])), shape=(len(ls), len(ls))), directed=False)
        de = np.full(c.ngrupos, -1)
        de[ls] = rot
        w = de[g]
        for k in np.flatnonzero(np.bincount(rot) >= 4):
            ids = np.flatnonzero(w == k)
            js = j[ids]
            tem = js >= 0
            if tem.sum() < 3: continue
            perto = np.percentile(t[ids], 20)
            if any(q in c.cores[cor[ls[rot == k][0]]] for q in ('Paper', 'Parch', 'Roof', 'Nadir') + plantas): continue
            fora = t[ids] > perto + 0.012
            placa = np.unique(c.grupo[js[tem & (t[ids] <= perto + 0.003)]])
            fora |= tem & (t[ids] > perto + 0.005) & ~np.isin(c.grupo[js], placa)
            feitas[ls[rot == k]] = True
            frac = fora.mean()
            if frac < 0.05: continue
            v, olho = c.visivel(p[ids[fora]], n0[g[ids[fora]]])
            if not v.any(): continue
            i = np.flatnonzero(v)[0]
            q = ids[fora][i]
            larg = np.linalg.norm(np.ptp(p[ids], axis=0))
            self.anota('letreiro', 3 if frac > 0.12 else 2, p[q], 'texto ou desenho de %.2f m com %.0f%% fora da placa' % (larg, frac * 100), larg, np.r_[tri[ids], js[tem]], olho[i], n0[g[q]])
        return feitas

    def objetos(self):
        c = self.c
        primeiro = np.full(c.ngrupos, len(c.T))
        np.minimum.at(primeiro, c.grupo, np.arange(len(c.T)))
        ordem = np.argsort(primeiro, kind='stable')
        posto = np.empty(c.ngrupos, np.int64)
        posto[ordem] = np.arange(c.ngrupos)
        A, B = self.toques
        m = (np.abs(posto[A] - posto[B]) <= 14) & (c.gparte[A] == c.gparte[B])
        m &= (self.maior[A] < 4.5) & (self.maior[B] < 4.5)
        _, rot = connected_components(coo_matrix((np.ones(m.sum(), np.int8), (A[m], B[m])), shape=(c.ngrupos, c.ngrupos)), directed=False)
        return rot

    def atravessa(self):
        c = self.c
        if not hasattr(self, 'toques'): self.ligacoes()
        obj = self.objetos()
        nobj = obj.max() + 1
        olo, ohi = np.full((nobj, 3), np.inf), np.full((nobj, 3), -np.inf)
        np.minimum.at(olo, obj, c.glo)
        np.maximum.at(ohi, obj, c.ghi)
        tam = (ohi - olo).max(axis=1)
        mg = c.movel[c.gparte]
        serve = mg & (c.gdono == 0) & (self.maior < 3.2) & (tam[obj] > 0.2) & (tam[obj] < 4.5)
        tr = np.flatnonzero(serve[c.grupo] & ~c.vidro)
        if not len(tr) or not len(c.nos): return
        O, E, R = [], [], []
        for x, y in ((0, 1), (1, 2), (2, 0)):
            a, b = c.T[tr, x], c.T[tr, y]
            m = (np.linalg.norm(b - a, axis=1) > 0.07) & (c.vertice[tr, x] < c.vertice[tr, y])
            O.append(a[m])
            E.append(b[m])
            R.append(tr[m])
        o, e, r = np.concatenate(O), np.concatenate(E), np.concatenate(R)
        d = e - o
        L = np.linalg.norm(d, axis=1)
        d /= L[:, None]
        lista = []
        for oo, dd in ((o, d), (e, -d)):
            t, q = c.vista.raios(oo + dd * 0.002, dd, L - 0.004, lado=1)
            j = self.tri(q)
            m = np.flatnonzero((j >= 0) & (t > 0.025) & (t < L - 0.03))
            m = m[(obj[c.grupo[j[m]]] != obj[c.grupo[r[m]]]) & (c.tipo[c.parte[j[m]]] != 'brilho')]
            nj = c.N[j[m]]
            fundo = (L[m] - t[m]) * np.abs(np.einsum('ij,ij->i', dd[m], nj))
            chao = nj[:, 1] > 0.7
            m2 = fundo > np.where(chao, 0.12, 0.045)
            m, nj, fundo = m[m2], nj[m2], fundo[m2]
            lista.append((oo[m] + dd[m] * t[m, None], fundo, r[m], j[m], nj))
        P, F, R, J, N = (np.concatenate([q[k] for q in lista]) for k in range(5))
        if not len(P): return
        perto = cKDTree(c.nos).query(P - (0, 0.9, 0), distance_upper_bound=1.9)[0]
        fica = np.isfinite(perto)
        P, F, R, J, N = P[fica], F[fica], R[fica], J[fica], N[fica]
        chave = defaultdict(list)
        for i in range(len(P)): chave[(obj[c.grupo[R[i]]], obj[c.grupo[J[i]]] if mg[c.grupo[J[i]]] else -1)].append(i)
        for (a, b), ids in chave.items():
            ids = np.array(ids)
            if len(ids) < 2: continue
            fundo = float(np.percentile(F[ids], 80))
            if (ohi[a] - olo[a]).min() < 0.05 or c.cores[c.cor[R[ids[0]]]] in ('OldBone', 'Bone', 'MushroomCream'): continue
            if b >= 0:
                if tam[b] < 0.25 or (ohi[b] - olo[b]).min() < 0.05: continue
                comum = np.clip(np.minimum(ohi[a], ohi[b]) - np.maximum(olo[a], olo[b]), 0, None)
                if min(comum[0] / max(ohi[a][0] - olo[a][0], 1e-3), comum[2] / max(ohi[a][2] - olo[a][2], 1e-3)) > 0.85 or min(comum[0] / max(ohi[b][0] - olo[b][0], 1e-3), comum[2] / max(ohi[b][2] - olo[b][2], 1e-3)) > 0.85: continue
            elif fundo < 0.08 or fundo < tam[a] * 0.07: continue
            v, olho = c.visivel(P[ids] + N[ids] * 0.01, N[ids])
            if not v.any(): continue
            i = ids[np.flatnonzero(v)[0]]
            outro = 'outro objeto (%.1f m)' % tam[b] if b >= 0 else 'a construção'
            gr = 2 if fundo > 0.14 and fundo > tam[a] * 0.12 and len(ids) >= 4 else 1
            self.anota('atravessa', gr, P[i], 'objeto %s de %.1f m entra %.0f cm em %s %s' % (c.cores[c.cor[R[i]]], tam[a], fundo * 100, outro, c.cores[c.cor[J[i]]]), fundo, np.r_[R[ids], J[ids]], olho[np.flatnonzero(v)[0]], N[i])

    def roda(self, quais=classes):
        tempos = {}
        for nome, passo in (('zfighting', self.zfighting), ('vazado', self.vazado), ('solto', self.solto), ('fresta', lambda: (self.fresta(), self.rasgo())), ('fino', self.fino), ('letreiro', self.letreiro), ('virado', self.caixas), ('passagem', self.passagens), ('atravessa', self.atravessa)):
            if nome not in quais: continue
            t = time.time()
            passo()
            tempos[nome] = round(time.time() - t, 1)
        self.achados.sort(key=lambda a: (classes.index(a['classe']), -a['gravidade'], -a['tamanho']))
        for i, a in enumerate(self.achados): a['id'] = i + 1
        return tempos


def limpa(nome):
    campos = nome.split(';')
    return campos[0] + ';' + campos[1] + (' @' + nome.split('@')[1] if '@' in nome else '')


def uma(pedido):
    nome, quais = pedido
    t = time.time()
    try:
        d = Detector(nome)
        tempos = d.roda(quais)
    except Exception:
        import traceback
        print('FALHOU', nome, traceback.format_exc())
        return nome, None
    os.makedirs(saida, exist_ok=True)
    curto = nome.split('/')[-1] if nome.startswith('ABISMO/') else 'nadir_' + nome.split('/')[-1]
    with open(os.path.join(saida, curto + '.json'), 'w', encoding='utf8') as f: json.dump(dict(peca=nome, triangulos=int((d.c.dono == 0).sum()), achados=d.achados, vistas=vistas(d.c)), f, ensure_ascii=False, indent=0)
    with open(os.path.join(saida, curto + '.txt'), 'w', encoding='utf8') as f:
        f.write('%s: %d triângulos, %d achados (graves %d)\n' % (nome, (d.c.dono == 0).sum(), len(d.achados), sum(a['gravidade'] == 3 for a in d.achados)))
        for a in d.achados: f.write('%4d %-10s g%d %s %s | %s | %s\n' % (a['id'], rotulos[a['classe']], a['gravidade'], tx(a['p']), a['texto'], a['parte'], a['cor']))
    if 'vazado' in quais:
        with open(os.path.join(saida, curto + '_avessos.json'), 'w', encoding='utf8') as f: json.dump(d.avessos, f)
    conta = Counter((a['classe'], a['gravidade']) for a in d.achados)
    print('%-28s %6d tri %5.0f s  %s  %s' % (nome, (d.c.dono == 0).sum(), time.time() - t, ' '.join('%s %d/%d' % (k, conta[k, 3], sum(conta[k, g] for g in (1, 2, 3))) for k in quais), max(tempos.items(), key=lambda q: q[1])))
    sys.stdout.flush()
    return nome, dict(conta={'%s%d' % k: n for k, n in conta.items()})


def todas():
    nomes = ['ABISMO/' + os.path.basename(f)[:-6] for f in glob.glob(os.path.join(modelos, 'ABISMO', '*.bytes'))]
    nomes += ['DEADZONE/' + os.path.basename(f)[:-6] for f in glob.glob(os.path.join(modelos, 'DEADZONE', 'abismo*.bytes'))]
    return sorted(nomes, key=lambda n: -os.path.getsize(os.path.join(modelos, n + '.bytes')))


if __name__ == '__main__':
    pedidos = sys.argv[1:]
    quais = tuple(q[1:] for q in pedidos if q.startswith('+')) or classes
    nomes = [q for q in pedidos if not q.startswith('+')]
    nomes = todas() if not nomes or nomes == ['tudo'] else [q if '/' in q else ('DEADZONE/' if q.startswith('abismo') else 'ABISMO/') + q for q in nomes]
    if len(nomes) == 1: uma((nomes[0], quais))
    else:
        with Pool(min(4, len(nomes))) as pool: list(pool.imap_unordered(uma, [(n, quais) for n in nomes], chunksize=1))
