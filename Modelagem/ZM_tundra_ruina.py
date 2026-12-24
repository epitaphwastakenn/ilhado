from ZM_tundra_obra import *
import ZM_tundra_acabamento as acabamento
import ZM_tundra_pecas as tz
import ZM_props as px
from ZM_tundra_planta import n2, n1, t0, a1, a2, a3

passo = 0.1
estrago = {'saguao': 1.1, 'seguranca': 0.8, 'catraca': 1.0, 'arquivo': 1.2, 'vestiario': 0.9, 'chuveiros': 1.0, 'lavanderia': 1.2, 'escritorios': 0.25, 'diretor': 0.25, 'corredor0e': 1.6, 'corredor0o': 1.6, 'acesso': 2.4, 'quadros': 2.0, 'baterias': 1.6, 'oficina': 1.5, 'almox': 1.0,
           'controle': 1.5, 'calculo': 1.4, 'dosimetria': 0.9, 'corredor1e': 1.1, 'corredor1o': 1.0, 'cantina': 1.0, 'corredor2': 1.7, 'ventilacao': 1.9, 'laboratorio': 1.6, 'terraco': 1.2, 'reator': 2.2, 'piscina': 1.3, 'turbina': 1.0, 'cabos': 1.6, 'reles': 1.7, 'anel': 2.6, 'residuos': 2.0, 'tunel': 1.4,
           'bombas': 1.5, 'dreno': 1.8, 'passagem': 2.4, 'raiz': 0.8, 'escada_l': 0.8, 'escada_o': 0.8, 'escada_r': 1.6}
forrados = ('saguao', 'seguranca', 'catraca', 'arquivo', 'vestiario', 'lavanderia', 'corredor0e', 'corredor0o', 'controle', 'calculo', 'dosimetria', 'corredor1e', 'corredor1o', 'cantina', 'corredor2', 'laboratorio', 'quadros', 'baterias')
frias = ('saguao', 'catraca', 'cantina', 'corredor1o', 'terraco', 'almox', 'turbina', 'piscina', 'reator', 'tunel', 'arquivo', 'corredor0o', 'dreno')
raizeiras = {'anel': 6, 'passagem': 3, 'escada_r': 2, 'acesso': 4, 'quadros': 3, 'corredor0e': 2, 'corredor0o': 1, 'raiz': 6, 'cabos': 2, 'reles': 3, 'bombas': 2, 'residuos': 3, 'reator': 5, 'ventilacao': 2}

caem = {'corredor0e': 1, 'ventilacao': 3, 'controle': 1, 'laboratorio': 1, 'baterias': 1, 'oficina': 1, 'almox': 1, 'residuos': 1, 'cabos': 1, 'tunel': 1}


class Ruina:
    def __init__(self, p, kits, parte, caixas):
        self.p, self.parte = p, parte
        lista = []
        for q in kits:
            for f in q.bm.faces:
                co = [v.co for v in f.verts]
                lista.append((min(c.x for c in co), max(c.x for c in co), min(c.y for c in co), max(c.y for c in co), min(c.z for c in co), max(c.z for c in co)))
        self.faces = np.array(lista)
        self.zonas = []
        for v in p.vaos:
            c = v.caixa
            e = 1.25 if v.tipo not in ('janela', 'vidro', 'guiche') else 0.2
            self.zonas.append((c[0] - e, c[1] + e, c[2], c[3], c[4] - 0.1, c[5] + 0.1) if v.eixo == 'x' else (c[0] - 0.1, c[1] + 0.1, c[2], c[3], c[4] - e, c[5] + e))
        bpy.context.view_layer.update()
        for o in bpy.context.scene.objects:
            if o.type != 'EMPTY' or not o.name.startswith('passa;'): continue
            campos = o.name.split(';')
            q = o.matrix_world.translation
            a, w, h, d = math.radians(float(campos[2])), *[float(c) for c in campos[3:6]]
            ex, ez = abs(math.cos(a)) * w / 2 + abs(math.sin(a)) * d / 2, abs(math.sin(a)) * w / 2 + abs(math.cos(a)) * d / 2
            self.zonas.append((-q.x - ex, -q.x + ex, q.z, q.z + h, -q.y - ez, -q.y + ez))
        for c in caixas:
            self.zonas.append((c[1] - 1.0, c[1] + 1.0, c[2], c[2] + 1.2, c[3] - 1.2, c[3] + 1.2))
        self.mapas, self.feitos = {}, {}
        self.k = None

    def sala(self, nome):
        self.nome = nome
        self.k, self.v, self.g = self.parte(nome, '_ruina')
        self.rng = random.Random(sum(ord(c) * (i + 5) for i, c in enumerate(nome)))
        return self

    def mapa(self, nome, i=0, alto=False, zona=True, teto=False):
        chave = (nome, i, alto, zona, teto)
        if chave in self.mapas: return self.mapas[chave]
        c = self.p.salas[nome].caixas[i]
        nx, nz = int((c[1] - c[0]) / passo), int((c[5] - c[4]) / passo)
        m = np.zeros((nx, nz), bool)
        y0, y1 = (c[3] - 1.1, c[3] - 0.012) if teto else (c[2] + 0.0095, c[2] + (1.9 if alto else 0.35))
        f = self.faces
        s = f[(f[:, 3] > y0) & (f[:, 2] < y1) & (f[:, 1] > c[0]) & (f[:, 0] < c[1]) & (f[:, 5] > c[4]) & (f[:, 4] < c[5])]
        for q in s: m[max(0, int((q[0] - c[0]) / passo)):int((q[1] - c[0]) / passo) + 1, max(0, int((q[4] - c[4]) / passo)):int((q[5] - c[4]) / passo) + 1] = True
        if zona:
            for z in self.zonas:
                if z[3] < c[2] + 0.1 or z[2] > c[2] + 1.8 or z[1] < c[0] or z[0] > c[1] or z[5] < c[4] or z[4] > c[5]: continue
                m[max(0, int((z[0] - c[0]) / passo)):max(0, int((z[1] - c[0]) / passo) + 1), max(0, int((z[4] - c[4]) / passo)):max(0, int((z[5] - c[4]) / passo) + 1)] = True
        dono = self.p.dono_[:, int(np.searchsorted(self.p.ys, (c[3] - 0.02) if teto else (c[2] + 0.02))) - 1, :]
        ix = np.clip(np.searchsorted(self.p.xs, c[0] + (np.arange(nx) + 0.5) * passo) - 1, 0, dono.shape[0] - 1)
        iz = np.clip(np.searchsorted(self.p.zs, c[4] + (np.arange(nz) + 0.5) * passo) - 1, 0, dono.shape[1] - 1)
        m |= dono[np.ix_(ix, iz)] != self.p.indice[nome]
        if not teto:
            y = int(np.searchsorted(self.p.ys, c[2] - 0.02)) - 1
            m |= self.p.dono_[:, y, :][np.ix_(ix, iz)] != -1
        for a, b, e, g in self.feitos.get((nome, i, teto), ()): m[a:b, e:g] = True
        self.mapas[chave] = m
        return m

    def acha(self, w, d, n=1, i=0, alto=False, zona=False, teto=False, folga=0.05, perto=None, raio=2.0, beira=False):
        m = self.mapa(self.nome, i, alto, zona, teto)
        c = self.p.salas[self.nome].caixas[i]
        achados = []
        for _ in range(n * 40):
            if len(achados) >= n: break
            if w + 0.2 > c[1] - c[0] or d + 0.2 > c[5] - c[4]: break
            if perto: x, z = perto[0] + self.rng.uniform(-raio, raio), perto[1] + self.rng.uniform(-raio, raio)
            else:
                x, z = self.rng.uniform(c[0] + w / 2 + 0.1, c[1] - w / 2 - 0.1), self.rng.uniform(c[4] + d / 2 + 0.1, c[5] - d / 2 - 0.1)
                if beira:
                    q = self.rng.randrange(4)
                    e = self.rng.random() ** 2 * 0.9
                    if q == 0: x = c[0] + w / 2 + 0.06 + e
                    elif q == 1: x = c[1] - w / 2 - 0.06 - e
                    elif q == 2: z = c[4] + d / 2 + 0.06 + e
                    else: z = c[5] - d / 2 - 0.06 - e
            a, b, e, f = int((x - w / 2 - folga - c[0]) / passo), int((x + w / 2 + folga - c[0]) / passo) + 1, int((z - d / 2 - folga - c[4]) / passo), int((z + d / 2 + folga - c[4]) / passo) + 1
            if x - w / 2 < c[0] + 0.03 or x + w / 2 > c[1] - 0.03 or z - d / 2 < c[4] + 0.03 or z + d / 2 > c[5] - 0.03: continue
            if m[max(0, a):b, max(0, e):f].any(): continue
            self.feitos.setdefault((self.nome, i, teto), []).append((max(0, a), b, max(0, e), f))
            for q in self.mapas:
                if q[0] == self.nome and q[1] == i and q[4] == teto: self.mapas[q][max(0, a):b, max(0, e):f] = True
            achados.append((x, z))
        return achados

    def irregular(self, x, z, w, d, y, cor, m=15, em='k'):
        r = self.rng
        pts = []
        for i in range(m):
            a = math.tau * i / m
            q = 0.78 + 0.13 * math.sin(a * 2 + w * 9) + 0.07 * math.sin(a * 5 + d * 7) + r.uniform(-0.03, 0.02)
            pts.append((x + math.cos(a) * w / 2 * q, y, z - math.sin(a) * d / 2 * q))
        getattr(self, em).face(pts, cor)

    def poeira(self, n, i=0, cores=('SteelGrayDark', 'SlateRock')):
        y = self.p.salas[self.nome].caixas[i][2]
        for _ in range(n):
            w, d = self.rng.uniform(0.9, 2.6), self.rng.uniform(0.7, 1.7)
            for x, z in self.acha(w, d, 1, i):
                self.irregular(x, z, w, d, y + 0.0145, cores[0])
                self.irregular(x + w * 0.04, z - d * 0.03, w * 0.66, d * 0.62, y + 0.0225, cores[1])

    def azulejos(self, n, i=0, lado=0.4, cor='SlateDark', solto='SteelGrayLight'):
        y = self.p.salas[self.nome].caixas[i][2]
        for _ in range(n):
            nx, nz = self.rng.randint(2, 5), self.rng.randint(2, 4)
            for x, z in self.acha(nx * lado, nz * lado, 1, i, zona=True):
                cheios = []
                for a in range(nx):
                    for b in range(nz):
                        if self.rng.random() < 0.28 or (a in (0, nx - 1) and b in (0, nz - 1) and self.rng.random() < 0.7): continue
                        cheios.append((a, b))
                        u, v = x + (a - nx / 2) * lado, z + (b - nz / 2) * lado
                        self.k.face([(u, y + 0.0145, v), (u, y + 0.0145, v + lado), (u + lado, y + 0.0145, v + lado), (u + lado, y + 0.0145, v)], cor)
                for a, b in self.rng.sample(cheios, min(len(cheios), 2)):
                    u, v = x + (a + 0.5 - nx / 2) * lado, z + (b + 0.5 - nz / 2) * lado
                    self.k.box((u, y + 0.055, v), (lado * 0.82, 0.018, lado * 0.8), solto, (self.rng.uniform(0, 90), self.rng.uniform(6, 10), 0))

    def cacos(self, n, i=0, cores=('Concrete', 'PlasterWhite', 'StoneDust'), maior=0.2, perto=None, raio=1.2):
        y = self.p.salas[self.nome].caixas[i][2]
        for x, z in self.acha(0.62, 0.62, n, i, zona=True, perto=perto, raio=raio, beira=perto is None):
            for q in range(self.rng.randint(3, 6)):
                e = maior * self.rng.uniform(0.3, 1.0)
                a = self.rng.random() * math.tau
                u, v = x + math.cos(a) * self.rng.uniform(0.0, 0.2), z + math.sin(a) * self.rng.uniform(0.0, 0.2)
                giro = self.rng.random() * math.tau
                pts = [(u + math.cos(giro + t) * e * self.rng.uniform(0.35, 0.6), y - 0.004, v + math.sin(giro + t) * e * self.rng.uniform(0.35, 0.6)) for t in (0, 2.1, 4.2)]
                topo = (u + self.rng.uniform(-0.2, 0.2) * e, y + e * self.rng.uniform(0.3, 0.6), v + self.rng.uniform(-0.2, 0.2) * e)
                cor = self.rng.choice(cores)
                for t in range(3): self.k.face([pts[(t + 1) % 3], pts[t], topo], cor)

    def rachaduras(self, n, i=0, cor='Soot', brilho=None):
        y = self.p.salas[self.nome].caixas[i][2]
        for _ in range(n):
            l = self.rng.uniform(1.0, 2.2)
            for x, z in self.acha(l, l * 0.7, 1, i):
                a = self.rng.uniform(-0.5, 0.5) + (math.pi if self.rng.random() < 0.5 else 0)
                pts = []
                for q in range(7):
                    t = q / 6 - 0.5
                    pts.append((x + math.cos(a) * l * 0.86 * t + self.rng.uniform(-0.05, 0.05), z + math.sin(a) * l * 0.6 * t + self.rng.uniform(-0.1, 0.1)))
                self.fita(pts, y + 0.0145, 0.055, cor)
                if brilho: self.fita([(p_[0], p_[1]) for p_ in pts[1:-1]], y + 0.0225, 0.022, brilho, 'g')
                m = pts[3]
                b = a + self.rng.choice((-1, 1)) * 1.1
                self.fita([m, (m[0] + math.cos(b) * l * 0.13, m[1] + math.sin(b) * l * 0.13), (m[0] + math.cos(b + 0.3) * l * 0.26, m[1] + math.sin(b + 0.3) * l * 0.26)], y + 0.0145, 0.035, cor)

    def fita(self, pts, y, larg, cor, em='k'):
        n = len(pts)
        esq, dir_ = [], []
        for i, (x, z) in enumerate(pts):
            a, b = pts[max(0, i - 1)], pts[min(n - 1, i + 1)]
            d = math.hypot(b[0] - a[0], b[1] - a[1]) or 1
            w = larg / 2 * (0.15 if i in (0, n - 1) else self.rng.uniform(0.7, 1.3))
            nx, nz = -(b[1] - a[1]) / d * w, (b[0] - a[0]) / d * w
            esq.append((x + nx, y, z + nz))
            dir_.append((x - nx, y, z - nz))
        for i in range(n - 1): getattr(self, em).face([esq[i], esq[i + 1], dir_[i + 1], dir_[i]], cor)

    def forro(self, n, i=0, cor='PlasterWhite', furo='Soot'):
        c = self.p.salas[self.nome].caixas[i]
        y0, y1 = c[2], c[3]
        for _ in range(n):
            w, d = self.rng.choice(((1.2, 1.2), (1.8, 1.2), (1.2, 1.8), (1.2, 0.6)))
            for x, z in self.acha(w + 0.2, d + 0.2, 1, i, teto=True):
                self.k.face([(x - w / 2, y1 - 0.012, z - d / 2), (x + w / 2, y1 - 0.012, z - d / 2), (x + w / 2, y1 - 0.012, z + d / 2), (x - w / 2, y1 - 0.012, z + d / 2)], furo)
                for s in (-1, 1):
                    self.k.box((x + s * w / 2, y1 - 0.018, z), (0.03, 0.03, d + 0.03), 'MetalLight')
                    self.k.box((x, y1 - 0.018, z + s * d / 2), (w - 0.04, 0.03, 0.03), 'MetalLight')
                a = self.rng.uniform(-30, 30)
                l = self.rng.uniform(0.5, 0.8)
                with self.k.frame(x - w / 2 + 0.05, y1 - 0.012, z, a, 0, self.rng.uniform(-14, 14)): self.k.box((0, -l / 2, 0), (0.025, l, 0.03), 'MetalLight')
                for q in range(2):
                    u, v = x + self.rng.uniform(-0.3, 0.3) * w, z + self.rng.uniform(-0.3, 0.3) * d
                    l = self.rng.uniform(0.35, 0.95)
                    self.k.path([(u, y1 + 0.01, v), (u + 0.05, y1 - l * 0.5, v + 0.03), (u + self.rng.uniform(-0.14, 0.14), y1 - l, v + self.rng.uniform(-0.1, 0.1))], 0.013, 5, self.rng.choice(('ClothBlack', 'HullRed', 'ClothBlack')))
                for u, v in self.acha(1.3, 1.3, 1, i, alto=True, zona=True, perto=(x, z), raio=0.9): self.placas(u, v, y0, cor)

    def placas(self, x, z, y0, cor='PlasterWhite'):
        r = self.rng
        self.irregular(x, z, 1.25, 1.2, y0 + 0.0145, 'StoneDust')
        base = [(0.0, 0.05, r.uniform(4, 9)), (0.13, 0.09, r.uniform(-12, -8)), (-0.12, 0.112, r.uniform(9, 12))]
        for q, (dx, dy, inc) in enumerate(base[:r.randint(2, 3)]):
            giro = r.uniform(0, 360)
            with self.k.frame(x + dx, y0 + dy + 0.02, z - dx * 0.7, giro, inc, r.uniform(-5, 5)):
                w = r.uniform(0.24, 0.29)
                corte = r.uniform(0.0, 0.2)
                fora = [(-w, -w), (w - corte, -w), (w, -w + corte), (w, w), (-w, w)] if corte > 0.05 else [(-w, -w), (w, -w), (w, w), (-w, w)]
                self.k.rings([[(a, -0.011, b) for a, b in fora], [(a, 0.011, b) for a, b in fora]], cor if q else 'StoneDust', (True, True))

    def paredes(self, i=0):
        if not hasattr(self, 'segs'): self.segs = {}
        if self.nome in self.segs: return self.segs[self.nome]
        saida = []
        f = self.faces
        for y0, eixo, fixo, lado, a, b in [(n_, *q) for n_ in sorted({q[2] for q in self.p.salas[self.nome].caixas}) for q in acabamento.beiradas(self.p, self.nome, n_)]:
            if b - a < 0.9: continue
            c = (0, 0, y0, y0 + 4.4)
            u0, w0 = (4, 0) if eixo == 0 else (0, 4)
            perto = (fixo, fixo + 0.65) if lado > 0 else (fixo - 0.65, fixo)
            s = f[(f[:, w0 + 1] > perto[0] - 0.01) & (f[:, w0] < perto[1]) & (f[:, u0 + 1] > a) & (f[:, u0] < b) & (f[:, 3] > c[2]) & (f[:, 2] < c[3])]
            alt = min(max(q[3] for q in self.p.salas[self.nome].caixas) - y0, 4.4)
            nu, nv = int((b - a) / passo), int(alt / passo)
            col = lambda eixo_, v: np.clip(np.searchsorted(eixo_, v) - 1, 0, len(eixo_) - 2)
            iu, iv = col(self.p.zs if eixo == 0 else self.p.xs, a + (np.arange(nu) + 0.5) * passo), col(self.p.ys, y0 + (np.arange(nv) + 0.5) * passo)
            lado_ = lambda v: (self.p.dono_[col(self.p.xs, v)][iv][:, iu] if eixo == 0 else self.p.dono_[:, :, col(self.p.zs, v)][iu][:, iv].T).T
            m = (lado_(fixo - lado * 0.05) != -1) | (lado_(fixo + lado * 0.05) != self.p.indice[self.nome])
            for q in s: m[max(0, int((q[u0] - a) / passo) - 1):max(0, int((q[u0 + 1] - a) / passo) + 2), max(0, int((q[2] - c[2]) / passo) - 1):max(0, int((q[3] - c[2]) / passo) + 5)] = True
            for v in self.p.vaos:
                q = v.caixa
                if (q[w0] + q[w0 + 1]) / 2 < fixo - 0.4 or (q[w0] + q[w0 + 1]) / 2 > fixo + 0.4: continue
                m[max(0, int((q[u0] - 0.15 - a) / passo)):max(0, int((q[u0 + 1] + 0.15 - a) / passo) + 1), max(0, int((q[2] - 0.15 - c[2]) / passo)):max(0, int((q[3] + 0.15 - c[2]) / passo) + 1)] = True
            for q in self.zonas:
                if q[w0] > fixo + 0.4 or q[w0 + 1] < fixo - 0.4 or q[2] > c[2] + 1.5 or q[3] < c[2] + 0.1 or q[u0 + 1] < a or q[u0] > b: continue
                m[max(0, int((q[u0] - a) / passo)):max(0, int((q[u0 + 1] - a) / passo) + 1), :max(6, int((q[3] - c[2]) / passo))] = True
            saida.append(dict(eixo=eixo, fixo=fixo, lado=lado, a=a, b=b, y0=c[2], alt=alt, m=m, yaw=90 * lado if eixo == 0 else (0 if lado > 0 else 180)))
        self.segs[self.nome] = saida
        return saida

    def parede(self, w, h, y=None, tenta=30):
        segs = [s for s in self.paredes() if s['b'] - s['a'] > w + 0.2 and s['alt'] > h + 0.1]
        if not segs: return None
        pesos = [s['b'] - s['a'] for s in segs]
        for _ in range(tenta):
            s = self.rng.choices(segs, pesos)[0]
            u = self.rng.uniform(s['a'] + w / 2 + 0.06, s['b'] - w / 2 - 0.06)
            v = self.rng.uniform(h / 2 + 0.16, s['alt'] - h / 2 - 0.05) if y is None else (s['alt'] - h / 2 - 0.01 if y == 'topo' else y + h / 2)
            a, b, c, d = int((u - w / 2 - s['a']) / passo), int((u + w / 2 - s['a']) / passo) + 1, int((v - h / 2) / passo), int((v + h / 2) / passo) + 1
            if s['m'][max(0, a):b, max(0, c):d].any(): continue
            s['m'][max(0, a):b, max(0, c):d] = True
            return ((s['fixo'], s['y0'] + v, u) if s['eixo'] == 0 else (u, s['y0'] + v, s['fixo'])), s['yaw']
        return None

    def descasca(self, n, fora='PlasterWhite', dentro_=('Concrete', 'StoneDust', 'ConcreteDark')):
        for _ in range(n):
            w, h = self.rng.uniform(0.6, 1.9), self.rng.uniform(0.5, 1.4)
            q = self.parede(w, h)
            if not q: continue
            (x, y, z), yaw = q
            with self.k.frame(x, y, z, yaw):
                m = 13
                raios = [self.rng.uniform(0.6, 1.0) for _ in range(m)]
                borda = [(math.cos(math.tau * i / m) * w / 2 * r_, math.sin(math.tau * i / m) * h / 2 * r_) for i, r_ in enumerate(raios)]
                self.k.face([(a, b, 0.0065) for a, b in borda], fora)
                self.k.face([(a * 0.86, b * 0.84, 0.0135) for a, b in borda], self.rng.choice(dentro_))
                for i in self.rng.sample(range(m), 3):
                    a, b = borda[i]
                    l = self.rng.uniform(0.07, 0.16)
                    self.k.face([(a - l / 2, b, 0.012), (a + l / 2, b, 0.012), (a + l * 0.4, b - l * 0.8, 0.05), (a - l * 0.3, b - l * 0.7, 0.06)], fora, both=True)

    def escorre(self, n, cor='Rust'):
        for _ in range(n):
            w, h = self.rng.uniform(0.5, 1.6), self.rng.uniform(0.8, 1.9)
            q = self.parede(w, h, 'topo')
            if not q: continue
            (x, y, z), yaw = q
            r = self.rng
            with self.k.frame(x, y + h / 2, z, yaw):
                u = -w / 2
                while u < w / 2 - 0.05:
                    l = r.choice((0.008, 0.012, 0.018, 0.034))
                    c = h * r.uniform(0.2, 0.55 if l < 0.015 else 1.0)
                    self.k.face([(u, 0, 0.0065), (u + l * 0.25, -c * 0.6, 0.0065), (u + l * 0.7, -c, 0.0065), (u + l * 1.3, -c, 0.0065), (u + l * 1.75, -c * 0.6, 0.0065), (u + l * 2, 0, 0.0065)], cor)
                    u += l * 2 + r.uniform(0.02, 0.16)

    def trinca(self, n, cor='SlateDark'):
        for _ in range(n):
            w, h = self.rng.uniform(0.5, 1.2), self.rng.uniform(1.0, 2.2)
            q = self.parede(w, h, 'topo')
            if not q: continue
            (x, y, z), yaw = q
            s = self.rng.choice((-1, 1))
            pts = [(s * w * 0.4 * (1 - 2 * i / 7) + self.rng.uniform(-0.06, 0.06), h / 2 - h * i / 7) for i in range(8)]
            with self.k.frame(x, y, z, yaw):
                for i in range(7):
                    a, b = pts[i], pts[i + 1]
                    e, f = 0.032 * (1 - i / 8), 0.032 * (1 - (i + 1) / 8)
                    self.k.face([(a[0] - e, a[1], 0.0065), (b[0] - f, b[1], 0.0065), (b[0] + f, b[1], 0.0065), (a[0] + e, a[1], 0.0065)], cor)

    def geada(self, n, i=0):
        y = self.p.salas[self.nome].caixas[i][2]
        for _ in range(n):
            w, d = self.rng.uniform(1.0, 2.4), self.rng.uniform(0.7, 1.3)
            for x, z in self.acha(w, d, 1, i, beira=True):
                self.irregular(x, z, w, d, y + 0.0145, 'WinterShade')
                self.irregular(x, z, w * 0.62, d * 0.62, y + 0.0225, 'Snow')
        for _ in range(n):
            w, h = self.rng.uniform(1.0, 2.2), self.rng.uniform(0.3, 0.6)
            q = self.parede(w, h, 0.0)
            if not q: continue
            (x, y_, z), yaw = q
            with self.k.frame(x, y_ - h / 2, z, yaw):
                m = 9
                topo = [(w / 2 - w * j / m, h * (0.25 + 0.75 * self.rng.random()) * (0.3 if j in (0, m) else 1), 0.0135) for j in range(m + 1)]
                self.k.face([(-w / 2, 0.02, 0.0135), (w / 2, 0.02, 0.0135)] + topo, 'WinterShade')

    def raizes(self, n, brilho='CoreBlue'):
        feitos = 0
        for s in sorted(self.paredes(), key=lambda s: -(s['b'] - s['a'])) * 3:
            if feitos >= n: break
            m = s['m'][:, :5].any(axis=1)
            vagas, ini = [], None
            for j in range(len(m) + 1):
                livre_ = j < len(m) and not m[j]
                if livre_ and ini is None: ini = j
                if not livre_ and ini is not None:
                    if j - ini >= 14: vagas.append((ini, j))
                    ini = None
            if not vagas: continue
            a, b = self.rng.choice(vagas)
            l = min(b - a - 2, self.rng.randint(18, 60)) * passo
            u0 = s['a'] + (a + 1) * passo + self.rng.uniform(0, max(0, (b - a - 2) * passo - l))
            s['m'][int((u0 - s['a']) / passo):int((u0 + l - s['a']) / passo) + 1, :6] = True
            r = self.rng.uniform(0.07, 0.13)
            k_ = max(5, round(l / 0.42))
            pts, veia = [], []
            sobe = self.rng.random() < 0.5
            for q in range(k_ + 1):
                t = q / k_
                afasta = 0.12 + 0.07 * math.sin(q * 1.7 + r * 40)
                y = s['y0'] + r * 0.45 + (0.05 * abs(math.sin(q * 2.3)))
                u = u0 + l * t
                pts.append((u, y, afasta))
            mundo = lambda u, y, e: (s['fixo'] + s['lado'] * e, y, u) if s['eixo'] == 0 else (u, y, s['fixo'] + s['lado'] * e)
            raio_ = [r * (1 - 0.72 * abs(q / k_ - 0.35) / 0.65) for q in range(k_ + 1)]
            self.k.path([mundo(*q) for q in pts], raio_, 6, 'Soot' if feitos % 2 else 'BasaltDark')
            self.g.path([mundo(u, y + raio_[j] * 0.82, e + raio_[j] * 0.35) for j, (u, y, e) in enumerate(pts)][1:-2], 0.017, 4, brilho)
            for q in range(2, k_ - 1, 2):
                u, y, e = pts[q]
                col = int((u - s['a']) / passo)
                alt = 0
                while alt < 26 and 6 + alt < s['m'].shape[1] and not s['m'][max(0, col - 2):col + 3, 6 + alt].any(): alt += 1
                if alt < 5: continue
                h = min(alt, self.rng.randint(5, 24)) * passo
                s['m'][max(0, col - 2):col + 3, 6:6 + int(h / passo)] = True
                w, n_ = 0.0, 7
                ramo = [(u, y, e - 0.02)]
                for j in range(1, n_):
                    w = max(-0.19, min(0.19, w + self.rng.uniform(-0.13, 0.13)))
                    ramo.append((u + w, y + 0.2 + (h + 0.12) * j / (n_ - 1) * 0.98, 0.035 if j > 1 else 0.06))
                base_ = raio_[q] * 0.8
                self.k.path([mundo(*z) for z in ramo], [base_, base_ * 0.8, base_ * 0.6, base_ * 0.46, base_ * 0.34, base_ * 0.2, 0.006], 5, 'Soot' if q % 4 else 'BasaltDark')
                t = ramo[3]
                lado_ = self.rng.choice((-1, 1))
                self.k.path([mundo(*z) for z in (t, (t[0] + lado_ * 0.07, t[1] + h * 0.09, 0.03), (t[0] + lado_ * 0.11, t[1] + h * 0.22, 0.02))], [base_ * 0.4, base_ * 0.25, 0.005], 4, 'Soot')
            feitos += 1

    def tombadas(self, n, i=0, cor='MetalPlateDark'):
        c = self.p.salas[self.nome].caixas[i]
        alto = c[3] - c[2]
        largura = min(c[1] - c[0], c[5] - c[4])
        estreita, comprida = largura < 4.5, c[1] - c[0] > c[5] - c[4]
        for _ in range(n):
            l = alto * self.rng.uniform(1.15, 1.45)
            for deitada in (comprida,) if estreita else self.rng.sample((True, False), 2):
                w, d = (l + 0.5, 0.62) if deitada else (0.62, l + 0.5)
                achou = [q for q in self.acha(w, d, 6, i, alto=True, zona=True, beira=estreita) if not (estreita and largura / 2 - abs((q[1] - (c[4] + c[5]) / 2) if comprida else (q[0] - (c[0] + c[1]) / 2)) > 0.62) and not self.mapa(self.nome, i, False, False, True)[max(0, int((q[0] - w / 2 - c[0]) / passo)):int((q[0] + w / 2 - c[0]) / passo) + 1, max(0, int((q[1] - d / 2 - c[4]) / passo)):int((q[1] + d / 2 - c[4]) / passo) + 1].any()]
                if not achou: continue
                x, z = achou[0]
                s = self.rng.choice((-1, 1))
                a, b = (Vector((x - s * l / 2, c[2] + 0.12, z)), Vector((x + s * l / 2, c[3] - 0.1, z))) if deitada else (Vector((x, c[2] + 0.12, z - s * l / 2)), Vector((x, c[3] - 0.1, z + s * l / 2)))
                viga_i(self.k, a, b, 0.26, 0.2, cor)
                e = Vector((0, 0, 0.11)) if deitada else Vector((0.11, 0, 0))
                self.k.solid(Matrix(), [p_ + e * u + Vector((0, h, 0)) for p_ in (a, a.lerp(b, 0.6)) for u in (-1, 1) for h in (-0.13, 0.13)])
                self.k.rock(a.x, c[2] + 0.02, a.z, 0.24, 'Concrete', 3 + _, False, 0.6)
                break

    def marcas(self, saltos=2):
        c = max(self.p.salas[self.nome].caixas, key=lambda q: (q[1] - q[0]) * (q[5] - q[4]))
        m = self.mapa(self.nome, self.p.salas[self.nome].caixas.index(c), True, False)
        cheio = np.pad(m, 1, constant_values=True)
        r = 5
        soma = np.pad(cheio.cumsum(0).cumsum(1), ((1, 0), (1, 0)))
        out = []
        nx, nz = m.shape
        for a, b in ((0, 0), (1, 1), (0, 1), (1, 0))[:saltos]:
            melhor = None
            for i in range(r, nx - r, 2):
                for j in range(r, nz - r, 2):
                    if soma[i + r + 2, j + r + 2] - soma[i - r + 1, j + r + 2] - soma[i + r + 2, j - r + 1] + soma[i - r + 1, j - r + 1]: continue
                    q = abs(i - a * nx) + abs(j - b * nz)
                    if melhor is None or q < melhor[0]: melhor = (q, i, j)
            if melhor: out.append((c[0] + (melhor[1] + 0.5) * passo, c[2] + 1.65, c[4] + (melhor[2] + 0.5) * passo))
        return out, c


def aplica(p, kits, parte, caixas):
    ru = Ruina(p, kits, parte, caixas)
    for nome, q in estrago.items():
        s = ru.sala(nome)
        area = sum((c[1] - c[0]) * (c[5] - c[4]) for c in p.salas[nome].caixas if nome not in ('piscina',)) or 200
        area = min(area, 420)
        escada = nome.startswith('escada')
        feio = nome in ('oficina', 'baterias', 'quadros', 'lavanderia', 'acesso')
        escuro = p.salas[nome].estilo['piso'] in ('SlateRock', 'Basalt')
        perto = nome in raizeiras
        if perto: s.raizes(raizeiras[nome])
        if nome in caem: s.tombadas(caem[nome])
        if nome in forrados: s.forro(max(1, round(q * area / 42)))
        if not escada and nome != 'raiz':
            s.azulejos(round(q * area / 45), cor='SlateDark' if p.salas[nome].estilo['piso'] != 'SlateRock' else 'Soot', solto='Concrete' if p.salas[nome].estilo['piso'] == 'ConcreteDark' else 'StoneDust')
            s.poeira(round(q * area / 36), cores=('SteelGrayDark', 'SlateDark') if escuro else ('SteelGrayDark', 'SlateRock'))
            s.rachaduras(round(q * area / 38), brilho='CoreBlue' if nome in ('anel', 'passagem', 'acesso', 'escada_r', 'dreno') else None)
            s.cacos(round(q * area / 11), cores=('Concrete', 'ConcreteDark', 'StoneDust', 'SlateRock') if perto else ('PlasterWhite', 'StoneDust', 'Concrete'))
        muro = sum(b['b'] - b['a'] for b in s.paredes())
        muro = min(muro, 90)
        s.descasca(round(q * muro / 9), fora='PlasterWhite' if p.salas[nome].estilo['parede'] not in ('Concrete', 'SlateRock', 'LabWhite', 'PlasterWhite') else 'SteelGrayLight')
        s.escorre(round(q * muro / 14), 'WoodDark' if nome in frias or feio else 'SlateDark')
        s.trinca(round(q * muro / 16))
        if nome in frias: s.geada(max(1, round(area / 60)))
    return ru
