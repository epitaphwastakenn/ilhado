import math, os, sys
import numpy as np
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import dijkstra
from ABISMO_leitor import raiz
from OFICINA_confere import Mapa, passo, altura


def folhas(pivo, yaw, w):
    frente, direita = np.array((math.sin(yaw), math.cos(yaw))), np.array((math.cos(yaw), -math.sin(yaw)))
    dupla = w > 1.45
    larg = w * 0.5 - 0.03 if dupla else w - 0.04
    for lado in ((1, -1) if dupla else (1,)):
        junta = np.array((pivo[0], pivo[2])) - direita * lado * (w * 0.5 - 0.02)
        rumo = direita * lado * math.cos(math.radians(95)) - frente * math.sin(math.radians(95))
        yield junta, junta + rumo * larg


class Rotas:
    def __init__(self, nome, pasta_='ABISMO/'):
        self.m = m = Mapa(nome, pasta_)
        k, i, j = m.nos(altura)
        de, para, tipo, n = m.grafo(k, i, j, altura)
        anda = tipo == 0
        de, para = de[anda], para[anda]
        x, y, z = m.pos(k)
        preso = np.zeros(n, bool)
        for p in m.partes:
            if p.campos[0] in ('caixa', 'vendedor') and len(p.campos) >= 7: preso |= (np.hypot(x - p.pivo[0], z - p.pivo[2]) < (1.6 if p.campos[0] == 'vendedor' else 0.85)) & (np.abs(y - p.pivo[1]) < 0.9)
        for p in m.partes:
            if p.campos[0] != 'folha' or len(p.campos) < 7: continue
            for a, b in folhas(p.pivo, math.radians(float(p.campos[2])), float(p.campos[3])):
                ab = b - a
                t = np.clip(((x - a[0]) * ab[0] + (z - a[1]) * ab[1]) / max(1e-6, ab @ ab), 0, 1)
                preso |= (np.hypot(x - a[0] - ab[0] * t, z - a[1] - ab[1] * t) < 0.37) & (np.abs(y - p.pivo[1]) < 1.2)
        for p in m.partes:
            if p.campos[0] != 'elevador' or len(p.campos) < 7: continue
            cab, vao, prof = (float(v) for v in p.campos[3:6])
            preso |= (np.abs(x - p.pivo[0]) < cab + vao / 2 + 0.5) & (np.abs(z - p.pivo[2]) < prof / 2 + 0.3)
        for p in m.partes:
            if p.campos[0] != 'veiculo' or len(p.campos) < 7: continue
            a, (larg, comp) = math.radians(float(p.campos[2])), {'carro': (1.3, 2.7), 'viatura': (1.3, 2.7), 'moto': (0.7, 1.3), 'quadriciclo': (0.9, 1.5)}.get(p.campos[1], (3.2, 6.0))
            u, v = (x - p.pivo[0]) * math.cos(a) - (z - p.pivo[2]) * math.sin(a), (x - p.pivo[0]) * math.sin(a) + (z - p.pivo[2]) * math.cos(a)
            preso |= (np.abs(u) < larg + 0.4) & (np.abs(v) < comp + 0.4) & (np.abs(y - p.pivo[1]) < 1.6)
        solto = ~preso[de] & ~preso[para]
        de, para = de[solto], para[solto]
        self.n, self.x, self.y, self.z, self.i, self.j = n, x, y, z, i, j
        borda = np.where(np.bincount(de, minlength=n) < 4)[0]
        um = coo_matrix((np.ones(len(de)), (de, para)), (n, n)).tocsr()
        self.folga = np.minimum(dijkstra(um, indices=borda, unweighted=True, min_only=True), 6)
        peso = passo * (1 + 1.5 * np.maximum(0, 3 - self.folga[para]))
        self.g = coo_matrix((peso, (de, para)), (n, n)).tocsr()
        self.coluna = {}
        for q in np.where(~preso)[0]: self.coluna.setdefault((i[q], j[q]), []).append(int(q))
        fora = np.where(((i <= 8) | (j <= 8) | (i >= m.nx - 9) | (j >= m.nz - 9)) & (np.abs(y - m.terreno(x, z)) < 0.05))[0]
        fora = np.concatenate((fora, m.do_mar(y)))
        ida = dijkstra(self.g, indices=fora, min_only=True)
        volta = dijkstra(self.g.T.tocsr(), indices=fora, min_only=True)
        self.vale = np.isfinite(ida) & np.isfinite(volta)
        frente = fora[self.vale[fora]]
        nado = m.do_mar(y)
        if len(nado):
            from scipy.sparse.csgraph import connected_components
            grupo = connected_components(self.g, True, 'strong')[1]
            seco = np.bincount(grupo[y > y[nado].max() + 0.3], minlength=grupo.max() + 1)
            frente = nado[grupo[nado] == grupo[nado][np.argmax(seco[grupo[nado]])]]
        self.entrada = int(frente[np.argmin(np.hypot(x[frente], z[frente] - z[frente].max()))])

    def perto(self, p, r, dy, longe=0.0):
        d = np.hypot(self.x - p[0], self.z - p[2])
        q = np.where(self.vale & (d <= r) & (d >= longe) & (np.abs(self.y - p[1]) <= dy))[0]
        if not len(q): return None
        nota = np.hypot(self.x[q] - p[0], self.z[q] - p[2]) + np.abs(self.y[q] - p[1]) - 0.25 * self.folga[q]
        return int(q[np.argmin(nota)])

    def caminho(self, ante, a, b):
        q = [b]
        while q[-1] != a:
            q.append(int(ante[q[-1]]))
            if q[-1] < 0: return None
        return q[::-1]

    def reta(self, a, b, minimo):
        ax, ay, az, bx, by, bz = self.x[a], self.y[a], self.z[a], self.x[b], self.y[b], self.z[b]
        passos = int(math.hypot(bx - ax, bz - az) / passo) + 1
        antes = ay
        for k in range(1, passos):
            t = k / passos
            px, py, pz = ax + (bx - ax) * t, ay + (by - ay) * t, az + (bz - az) * t
            c = (int(round((px - self.m.x0) / passo)), int(round((pz - self.m.z0) / passo)))
            serve = [q for q in self.coluna.get(c, []) if abs(self.y[q] - antes) <= 0.45 and abs(self.y[q] - py) <= 0.35 and self.folga[q] >= minimo]
            if not serve: return False
            antes = min((self.y[q] for q in serve), key=lambda v: abs(v - py))
        return abs(by - antes) <= 0.45

    def enxuga(self, q):
        saida, a = [q[0]], 0
        while a < len(q) - 1:
            b = a + 1
            menor = self.folga[q[a]]
            for c in range(a + 1, len(q)):
                menor = min(menor, self.folga[q[c]])
                if math.hypot(self.x[q[c]] - self.x[q[a]], self.z[q[c]] - self.z[q[a]]) > 3.5: break
                if self.reta(q[a], q[c], min(2, menor)): b = c
            saida.append(q[b])
            a = b
        return saida

    def alvos(self):
        lista, faltam = [], []
        for n, e in enumerate(self.m.info['escadas']):
            pe, topo = self.perto(e['pe'], 1.0, 0.45), self.perto(e['topo'], 1.0, 0.45)
            nome = 'escada%d %s>%s' % (n, e['de'], e['para'])
            if pe is None or topo is None: faltam.append((nome + (' pe' if pe is None else ' topo'), e['pe'] if pe is None else e['topo']))
            else: lista.append((nome, pe, topo))
        for s in self.m.info['salas']:
            if s.get('oca'): continue
            r = max(0.8, (s['raio'] or min(s['w'], s['d']) / 2) * 0.8)
            q = self.perto(s['centro'], r, 0.4)
            if q is None: faltam.append(('sala ' + s['nome'], s['centro']))
            else: lista.append(('sala ' + s['nome'], q, None))
        conta = {}
        for p in self.m.partes:
            t = p.campos[0]
            if t not in ('caixa', 'papel', 'saque', 'documento', 'cartao', 'vendedor') or len(p.campos) < 7: continue
            conta[t] = conta.get(t, 0) + 1
            q = self.perto(p.pivo, {'caixa': 1.9, 'vendedor': 2.8}.get(t, 1.4), 1.4 if t in ('papel', 'documento', 'cartao') else 0.9, {'caixa': 0.95, 'vendedor': 1.7}.get(t, 0.0))
            nome = '%s%d %s' % (t, conta[t], p.campos[1])
            if q is None: faltam.append((nome, p.pivo))
            else: lista.append((nome, q, None))
        return lista, faltam

    def cantos(self, salas):
        linhas = []
        for s in self.m.info['salas']:
            if s['nome'] not in salas and salas: continue
            cx, cy, cz = s['centro']
            hx, hz = s['w'] / 2, s['d'] / 2
            nx, nz = max(2, int(s['w'] / 1.6)), max(2, int(s['d'] / 1.6))
            borda = [(-hx + s['w'] * i / nx, z) for i in range(nx + 1) for z in (-hz, hz)]
            borda += [(x, -hz + s['d'] * j / nz) for j in range(1, nz) for x in (-hx, hx)]
            for k, (dx, dz) in enumerate(borda):
                alvo = (cx + dx * (1 + 0.5 / max(hx, 1)), cy, cz + dz * (1 + 0.5 / max(hz, 1)))
                q = self.perto((cx + dx * 0.55, cy, cz + dz * 0.55), max(1.0, min(hx, hz) * 0.6), 0.4)
                if q is not None: linhas.append('canto %s %d;%.2f;%.2f;%.2f;%.2f;%.2f;%.2f' % (s['nome'], k, self.x[q], self.y[q], self.z[q], *alvo))
        return linhas

    def passeio(self):
        lista, faltam = self.alvos()
        linhas, total, atual = [], 0.0, self.entrada

        def grava(nome, q):
            nonlocal total
            q = self.enxuga(q)
            if len(q) < 2: return
            total += sum(math.hypot(self.x[b] - self.x[a], self.z[b] - self.z[a]) for a, b in zip(q, q[1:]))
            linhas.append(nome + ';' + ';'.join('%.2f;%.2f;%.2f' % (self.x[v], self.y[v], self.z[v]) for v in q))

        def vai(nome, b):
            nonlocal atual
            _, ante = dijkstra(self.g, indices=atual, return_predecessors=True)
            q = self.caminho(ante, atual, b)
            if q is None:
                faltam.append((nome, (self.x[b], self.y[b], self.z[b])))
                return False
            grava(nome, q)
            atual = b
            px, py, pz = self.x[q], self.y[q], self.z[q]
            lista[:] = [t for t in lista if t[2] is not None or not np.any((np.hypot(px - self.x[t[1]], pz - self.z[t[1]]) < 0.7) & (np.abs(py - self.y[t[1]]) < 0.3))]
            return True
        while lista:
            d, ante = dijkstra(self.g, indices=atual, return_predecessors=True)
            custo = [min(d[t[1]], d[t[2]] if t[2] is not None else np.inf) for t in lista]
            nome, a, b = lista.pop(int(np.argmin(custo)))
            if b is None:
                vai(nome, a)
                continue
            sobe = d[a] <= d[b]
            um, outro = (a, b) if sobe else (b, a)
            if vai(nome + ' chega', um) and vai(nome + (' sobe' if sobe else ' desce'), outro): vai(nome + (' desce' if sobe else ' sobe'), um)
        vai('volta', self.entrada)
        return linhas, faltam, total


if __name__ == '__main__':
    canto = next((a for a in sys.argv if a.startswith('-cantos')), None)
    pasta = os.path.join(raiz, 'Logs', 'cantos' if canto else 'anda')
    os.makedirs(pasta, exist_ok=True)
    zona = 'DEADZONE/' if '-zona' in sys.argv else 'ABISMO/'
    for nome in [a for a in sys.argv[1:] if not a.startswith('-')]:
        r = Rotas(nome, next((q for q in (zona, 'ILHA/', 'TUNDRA/', 'DESERTO/', 'MAR/') if os.path.exists(os.path.join(raiz, 'Assets/Ilhado/Modelos', q + nome + '.bytes'))), zona))
        if canto:
            linhas = r.cantos([q for q in canto.partition('=')[2].split(',') if q])
            with open(os.path.join(pasta, nome + '.txt'), 'w', encoding='utf8') as f: f.write('\n'.join(linhas) + '\n')
            print('CANTOS %s: %d' % (nome, len(linhas)))
            continue
        linhas, faltam, total = r.passeio()
        with open(os.path.join(pasta, nome + '.txt'), 'w', encoding='utf8') as f: f.write('\n'.join(linhas) + '\n')
        print('ROTAS %s: %d trechos, %d escadas, %.0f m, %d sem rota' % (nome, len(linhas), len(r.m.info['escadas']), total, len(faltam)))
        for n, p in faltam: print('   sem rota: %s (%.1f %.1f %.1f)' % (n, *p))
