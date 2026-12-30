import math, random
import numpy as np
from mathutils import Vector
from mathutils.geometry import delaunay_2d_cdt, tessellate_polygon
import ABISMO_base
from ABISMO_base import bloco, horario
from OFICINA_corpo import guardas

ABISMO_base.Bloco.nomes.update(x='colisao;%s', t='terra;%s', rl='relevo;%s')
pedrasDeRua = ('StoneBlock', 'StoneBlockDark', 'StoneDust', 'RockMid', 'CastleStoneDark')
guiaClara, guiaBranca, guiaPedra = ('CastleStoneLight', 'Concrete'), ('White', 'White'), ('CastleStoneLight', 'CastleStone')
pisosDeChao = {
    'asfalto': dict(ordem=6, alto=0.06, tons=('Asphalt',), beira=(('Gravel', 0.55), ('Dirt', 1.15))),
    'paralelepipedo': dict(ordem=6, alto=0.06, tons=pedrasDeRua, malha=('fiada', 0.62, 0.6), pedra=0.022, junta='StoneBlockDark', guia=guiaPedra),
    'terra': dict(ordem=2, alto=0.045, tons=('Dirt',), macia=0.7),
    'estrada_terra': dict(ordem=3, alto=0.045, tons=('Dirt',), macia=0.8, trilho=True),
    'cimento': dict(ordem=4, alto=0.16, tons=('Concrete', 'Concrete', 'Concrete', 'Concrete', 'ConcreteDark'), malha=('fiada', 1.5, 1.5), pedra=0.008, junta='ConcreteDark', guia=guiaClara),
    'laje': dict(ordem=4, alto=0.16, tons=('CastleStoneLight', 'CastleStone', 'StoneDust'), malha=('fiada', 1.3, 0.9), pedra=0.014, junta='StoneBlockDark', guia=guiaPedra),
    'laje_rasa': dict(ordem=4, alto=0.06, tons=('CastleStoneLight', 'CastleStone', 'StoneDust'), malha=('fiada', 1.1, 0.8), pedra=0.014, junta='StoneBlockDark', guia=guiaPedra),
    'faixas_praia': dict(ordem=4, alto=0.08, tons=('PlasterPeach', 'PlasterPink'), malha=('faixa', 1.3, 0), guia=guiaBranca),
    'xadrez_praia': dict(ordem=4, alto=0.08, tons=('PlasterPeach', 'PlasterPink'), malha=('xadrez', 1.6, 1.6), guia=guiaBranca),
    'xadrez_pedra': dict(ordem=4, alto=0.06, tons=('CastleStoneLight', 'CastleStoneDark'), malha=('xadrez', 1.2, 1.2), guia=guiaPedra),
    'tijolo': dict(ordem=4, alto=0.08, tons=('Clay', 'Brick', 'Clay', 'TimberRed'), malha=('fiada', 0.9, 0.45), guia=guiaClara),
    'concreto': dict(ordem=5, alto=0.08, tons=('Concrete', 'Concrete', 'ConcreteDark'), malha=('xadrez_solto', 3.0, 3.0), guia=None),
    'deque': dict(ordem=5, alto=0.12, tons=('PlankLight', 'WoodLight', 'PlankLight', 'PlankDark'), malha=('faixa', 0.28, 0), pedra=0.012, junta='WoodDark', guia=('WoodDark', 'WoodDark')),
    'saibro': dict(ordem=5, alto=0.06, tons=('Clay',), guia=guiaBranca),
    'areia': dict(ordem=1, alto=0.03, tons=('Sand',), macia=1.2),
    'brita': dict(ordem=2, alto=0.045, tons=('Gravel',), macia=0.5)}


def horario3(p): return p[::-1] if sum(p[i - 1][0] * p[i][2] - p[i][0] * p[i - 1][2] for i in range(len(p))) > 0 else p


def comprimento(p): return np.concatenate(([0.0], np.cumsum(np.hypot(*np.diff(np.asarray(p)[:, :2], axis=0).T))))


def suaviza(pts, raio, passo=1.4):
    p = [np.array((*q[:2], q[2] if len(q) > 2 else 0.0), float) for q in pts]
    saida = [p[0]]
    for a, v, c in zip(p, p[1:], p[2:]):
        u, w = a[:2] - v[:2], c[:2] - v[:2]
        lu, lw = np.hypot(*u), np.hypot(*w)
        u, w = u / lu, w / lw
        meio = math.acos(float(np.clip(u @ w, -1, 1))) / 2
        if meio > math.pi / 2 - 0.02 or meio < 0.05:
            saida.append(v)
            continue
        t = min(raio / math.tan(meio), lu * 0.499, lw * 0.499)
        r = t * math.tan(meio)
        centro = v[:2] + (u + w) / np.hypot(*(u + w)) * r / math.sin(meio)
        a0, a1 = (math.atan2(*(q - centro)[::-1]) for q in (v[:2] + u * t, v[:2] + w * t))
        volta = (a1 - a0 + math.pi) % math.tau - math.pi
        n = max(2, math.ceil(abs(volta) / math.radians(6)))
        for i in range(n + 1):
            k = i / n
            y = (1 - k) ** 2 * (v[2] + (a[2] - v[2]) * t / lu) + 2 * k * (1 - k) * v[2] + k * k * (v[2] + (c[2] - v[2]) * t / lw)
            saida.append(np.array((centro[0] + math.cos(a0 + volta * k) * r, centro[1] + math.sin(a0 + volta * k) * r, y)))
    saida.append(p[-1])
    fino = [saida[0]]
    for a, c in zip(saida, saida[1:]):
        L = math.hypot(*(c - a)[:2])
        if L < 0.02: continue
        n = max(1, round(L / passo))
        fino += [a + (c - a) * i / n for i in range(1, n + 1)]
    return np.array(fino)


def normais(p, fechado=False):
    d = np.diff(np.vstack((p, p[:1])) if fechado else p, axis=0)
    d = d / np.maximum(np.hypot(d[:, 0], d[:, 1]), 1e-9)[:, None]
    antes = np.roll(d, 1, axis=0) if fechado else np.vstack((d[:1], d))
    depois = d if fechado else np.vstack((d, d[-1:]))
    na, nd = np.column_stack((antes[:, 1], -antes[:, 0])), np.column_stack((depois[:, 1], -depois[:, 0]))
    m = na + nd
    return m / np.maximum(0.7, np.einsum('ij,ij->i', m, na))[:, None]


def dentro(pol, x, z):
    p, q = np.asarray(pol, float), np.roll(np.asarray(pol, float), -1, axis=0)
    if len(x) == 1:
        lado = (q[:, 0] - p[:, 0]) * (z[0] - p[:, 1]) - (q[:, 1] - p[:, 1]) * (x[0] - p[:, 0])
        return np.array([int(((p[:, 1] <= z[0]) & (q[:, 1] > z[0]) & (lado > 0)).sum()) != int(((p[:, 1] > z[0]) & (q[:, 1] <= z[0]) & (lado < 0)).sum())])
    x, z = np.asarray(x, float), np.asarray(z, float)
    ordem = np.argsort(z, kind='stable')
    xs, zs, voltas = x[ordem], z[ordem], np.zeros(len(x), int)
    comeco, fim = np.searchsorted(zs, np.minimum(p[:, 1], q[:, 1])), np.searchsorted(zs, np.maximum(p[:, 1], q[:, 1]))
    for (ax, az), (bx, bz), i, j in zip(p, q, comeco, fim):
        if i == j: continue
        lado = (bx - ax) * (zs[i:j] - az) - (bz - az) * (xs[i:j] - ax)
        voltas[i:j] += (lado > 0).astype(int) if bz > az else -(lado < 0).astype(int)
    saida = np.empty(len(x), bool)
    saida[ordem] = voltas != 0
    return saida


def distancia(segs, x, z):
    if len(x) == 1:
        s = np.asarray(segs, float)
        e = s[:, 2:] - s[:, :2]
        t = np.clip(((x[0] - s[:, 0]) * e[:, 0] + (z[0] - s[:, 1]) * e[:, 1]) / np.maximum((e * e).sum(1), 1e-12), 0, 1)
        return np.array([np.hypot(x[0] - s[:, 0] - e[:, 0] * t, z[0] - s[:, 1] - e[:, 1] * t).min()])
    melhor = np.full(len(x), 1e9)
    for ax, az, bx, bz in segs:
        ex, ez = bx - ax, bz - az
        t = np.clip(((x - ax) * ex + (z - az) * ez) / max(ex * ex + ez * ez, 1e-12), 0, 1)
        melhor = np.minimum(melhor, np.hypot(x - ax - ex * t, z - az - ez * t))
    return melhor


def recorta(a, c, pol):
    a, c = np.array(a, float), np.array(c, float)
    p, q = pol, np.roll(pol, -1, axis=0)
    d, e = c - a, q - p
    base = d[0] * e[:, 1] - d[1] * e[:, 0]
    ok = np.abs(base) > 1e-12
    w = p[ok] - a
    t, u = (w[:, 0] * e[ok, 1] - w[:, 1] * e[ok, 0]) / base[ok], (w[:, 0] * d[1] - w[:, 1] * d[0]) / base[ok]
    ts = np.unique(np.concatenate(((0.0, 1.0), t[(u >= 0) & (u <= 1) & (t > 0) & (t < 1)])))
    meio = (ts[:-1] + ts[1:]) / 2
    m = dentro(pol, a[0] + d[0] * meio, a[1] + d[1] * meio)
    return [(a + d * t0, a + d * t1) for t0, t1, k in zip(ts, ts[1:], m) if k and (t1 - t0) * np.hypot(*d) > 0.02]


class Forma:
    def __init__(self, tipo, pol, grupo, piso=None, eixo=None, w=0.0, y=None, giro=0.0, centro=(0.0, 0.0), radial=None, nome=''):
        pol = np.round(np.asarray(pol, float), 3)
        self.pol = pol if np.sum(np.roll(pol, 1, 0)[:, 0] * pol[:, 1] - pol[:, 0] * np.roll(pol, 1, 0)[:, 1]) > 0 else pol[::-1]
        self.tipo, self.grupo, self.piso, self.eixo, self.w, self.y, self.giro, self.centro, self.radial, self.nome = tipo, grupo, piso, eixo, w, y, math.radians(giro), centro, radial, nome
        self.s = comprimento(eixo) if eixo is not None else None
        self.lim = (*self.pol.min(0), *self.pol.max(0))
        self.corte = None

    def tem(self, x, z):
        saida = np.zeros(len(x), bool)
        m = (x > self.lim[0]) & (x < self.lim[2]) & (z > self.lim[1]) & (z < self.lim[3])
        if m.any(): saida[m] = dentro(self.pol, x[m], z[m])
        return saida

    def bordas(self): return np.column_stack((self.pol, np.roll(self.pol, -1, axis=0)))

    def local(self, x, z):
        if self.eixo is None:
            dx, dz = x - self.centro[0], z - self.centro[1]
            if self.radial: return np.hypot(dx, dz), np.arctan2(dz, dx) % math.tau
            c, s = math.cos(self.giro), math.sin(self.giro)
            return dx * s + dz * c, dx * c - dz * s
        melhor, u, v = np.full(len(x), 1e9), np.zeros(len(x)), np.zeros(len(x))
        for i in range(len(self.eixo) - 1):
            a, b = self.eixo[i, :2], self.eixo[i + 1, :2]
            e, L = b - a, self.s[i + 1] - self.s[i]
            t = np.clip(((x - a[0]) * e[0] + (z - a[1]) * e[1]) / (L * L), 0, 1)
            d = np.hypot(x - a[0] - e[0] * t, z - a[1] - e[1] * t)
            m = d < melhor
            lado = np.sign((x - a[0]) * e[1] - (z - a[1]) * e[0])
            melhor, u, v = np.where(m, d, melhor), np.where(m, self.s[i] + t * L, u), np.where(m, d * lado, v)
        return u, v

    def mundo(self, u, v):
        if self.eixo is None:
            if self.radial: return self.centro[0] + math.cos(v) * u, self.centro[1] + math.sin(v) * u
            c, s = math.cos(self.giro), math.sin(self.giro)
            return self.centro[0] + u * s + v * c, self.centro[1] + u * c - v * s
        i = min(max(int(np.searchsorted(self.s, u, 'right')) - 1, 0), len(self.s) - 2)
        t = (u - self.s[i]) / (self.s[i + 1] - self.s[i])
        p, n = self.eixo[i, :2] * (1 - t) + self.eixo[i + 1, :2] * t, self.lados[i] * (1 - t) + self.lados[i + 1] * t
        return p[0] + n[0] * v, p[1] + n[1] * v

    def mae_y(self, s): return float(np.interp(s, self.s, self.eixo[:, 2]))

    def nivel(self, x, z):
        if callable(self.y): return np.array([self.y(a, b) for a, b in zip(x, z)])
        if self.eixo is not None and self.y is not None: return np.interp(self.local(x, z)[0], self.s, self.eixo[:, 2])
        return np.full(len(x), float(self.y or 0.0))


class Chao:
    def __init__(self, o, nome='chao', raio=3.5, arrimo='CastleStone', guarda=None, solo=None, casas=True):
        self.o, self.nome, self.raio, self.arrimo, self.guarda, self.casas = o, nome, raio, arrimo, guarda, casas
        self.formas, self.grupos, self.pontas, self.chegadas, self.aberturas, self.ligas, self.riscos, self.lances, self.faixas = [], {}, [], [], [], [], [], [], []
        self.solo = solo or o.terreno
        self.portoes, self.passeios = [], []
        self.pronto, self.pedidos, self.raster, self.campo = False, 0, None, None
        o.depois.insert(0, self.faz)
        o.chaos = [*getattr(o, 'chaos', []), self]
        o.terreno, o.solo_nu = self.em, self.no_solo

    def grupo(self, piso, raio=None, **muda):
        nome = piso if not muda else piso + ''.join(' %s=%s' % q for q in sorted(muda.items()))
        if nome not in self.grupos: self.grupos[nome] = dict(dict(ordem=4, alto=0.08, tons=('Concrete',), malha=None, pedra=0, junta=None, guia=None, macia=0, beira=(), trilho=False), **pisosDeChao[piso], raio=self.raio if raio is None else raio, nome=nome)
        if muda: self.grupos[nome].update(muda)
        if raio is not None: self.grupos[nome]['raio'] = raio
        return nome

    def forma(self, *t, **op):
        f = Forma(*t, **op)
        self.formas.append(f)
        return f

    def fita(self, pts, w, piso, curva, ponta, raio, nome, **muda):
        tem_y = len(pts[0]) > 2
        eixo = suaviza([(q[0], q[2], q[1]) if tem_y else q for q in pts], max(curva, w / 2 + 0.25))
        lados = normais(eixo[:, :2])
        e, d = eixo[:, :2] - lados * w / 2, eixo[:, :2] + lados * w / 2
        pol = [*d, *e[::-1]]
        f = self.forma('fita', pol, self.grupo(piso, raio, **muda), eixo=eixo, w=w, y=True if tem_y else None, nome=nome)
        f.lados = lados
        for k in (0, -1) if ponta == 'redonda' else ():
            q = self.forma('canto', [eixo[k, :2] + np.array((math.cos(math.tau * i / 20), math.sin(math.tau * i / 20))) * w / 2 for i in range(20)], f.grupo, nome='canto')
            q.mae = f
        return f

    def rua(self, pts, w=6.0, piso='asfalto', calcada=0.0, piso_calcada='cimento', curva=7.0, faixa=None, raio=None, solta=(), nome='rua', **muda):
        f = self.fita(pts, w, piso, curva, 'reta', raio, nome, **muda)
        self.pontas += [(f, k, nome) for k in (0, 1) if k not in solta]
        if calcada: self.grupo(piso_calcada, max(0.5, (self.raio if raio is None else raio) - calcada))
        if calcada: self.passeios.append((pts, w, calcada, piso_calcada, curva, max(0.5, (self.raio if raio is None else raio) - calcada), nome))
        if faixa: self.faixas.append((f, faixa))
        return f

    def calcada(self, pts, w=2.0, piso='cimento', curva=2.0, raio=1.2, ponta='reta', solta=(), nome='calcada', **muda):
        f = self.fita(pts, w, piso, curva, ponta, raio, nome, **muda)
        self.pontas += [(f, k, nome) for k in (0, 1) if k not in solta]
        return f

    def trilha(self, pts, w=1.6, piso='terra', curva=3.0, raio=1.0, ponta='reta', solta=(), nome='trilha', **muda): return self.calcada(pts, w, piso, curva, raio, ponta, solta, nome, **muda)

    def praca(self, onde, piso='laje', y=None, yaw=0.0, raio=None, nome='praca', radial=None, centro=None, **muda):
        n = 0
        if len(onde) == 3 and not hasattr(onde[0], '__len__'):
            n, (x, z, r) = max(16, round(onde[2] * 5)), onde
            pol, centro = [(x + math.cos(math.tau * i / n) * r, z + math.sin(math.tau * i / n) * r) for i in range(n)], (x, z)
            radial = n if radial is None else radial
        elif len(onde) == 4 and not hasattr(onde[0], '__len__'):
            x0, x1, z0, z1 = onde
            x, z, c, s = (x0 + x1) / 2, (z0 + z1) / 2, math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
            pol, centro = [(x + u * c + v * s, z - u * s + v * c) for u, v in ((x0 - x, z0 - z), (x1 - x, z0 - z), (x1 - x, z1 - z), (x0 - x, z1 - z))], centro or (x, z)
        else: pol, centro = [q[:2] for q in onde], centro or tuple(np.mean(np.array(onde, float)[:, :2], axis=0))
        return self.forma('praca', pol, self.grupo(piso, raio, **muda), y=y, giro=yaw, centro=centro, radial=radial or None, nome=nome)

    def quadra(self, x, z, w, d, yaw=0.0, piso='saibro', linhas=(), cor='White', nome='quadra', **muda):
        f = self.praca((x - w / 2, x + w / 2, z - d / 2, z + d / 2), piso, yaw=yaw, raio=0.0, nome=nome, **muda)
        for pts in linhas: self.risca([f.mundo(v, u) for u, v in pts], 0.08, cor)
        return f

    def fura(self, pol, nome='furo'):
        if len(pol) == 4 and not hasattr(pol[0], '__len__'): pol = [(pol[0], pol[2]), (pol[1], pol[2]), (pol[1], pol[3]), (pol[0], pol[3])]
        elif len(pol) == 3 and not hasattr(pol[0], '__len__'): pol = [(pol[0] + math.cos(math.tau * i / 28) * pol[2], pol[1] + math.sin(math.tau * i / 28) * pol[2]) for i in range(28)]
        return self.forma('furo', pol, None, nome=nome)

    def canteiro(self, pol, nome='canteiro'):
        f = self.fura(pol, nome)
        f.tipo = 'canteiro'
        return f

    def risca(self, pts, w=0.12, cor='White', traco=0.0, vao=0.0): self.riscos.append((pts, w, cor, traco, vao))

    def abre(self, x, z, r=1.2): self.aberturas.append((x, z, r))

    def chega(self, x, z, r=1.0): self.chegadas.append((x, z, r))

    def portao(self, x, z, yaw, w=6.0, nome='principal'):
        from OFICINA_mapas import portao
        portao(self.o, x, z, yaw, w, nome)
        self.chega(x, z, 1.5)
        self.portoes.append((x, z))
        self.abre(x, z, w / 2 + 1.4)

    def liga(self, corpo, sala=None, lado=None, u=None, ate=None, via=(), w=None, piso='cimento', y=None, **muda): self.ligas.append((corpo, sala, lado, u, ate, via, w, piso, y, muda))

    def escada(self, pts, w=2.4, cor='CastleStone', lado='CastleStoneDark', guarda=None, muro=0.0, nome='escada'):
        for a, c in zip(pts, pts[1:]):
            a, c = (np.array(q, float) for q in (a, c))
            L, d = math.hypot(c[0] - a[0], c[2] - a[2]), c - a
            u = np.array((d[0], d[2])) / L
            n = np.array((u[1], -u[0])) * w / 2
            p, q = a[[0, 2]], c[[0, 2]]
            y = lambda x, z, a=a, d=d, u=u, L=L: a[1] + d[1] * min(1.0, max(0.0, ((x - a[0]) * u[0] + (z - a[2]) * u[1]) / L))
            if abs(d[1]) < 0.05:
                self.praca([p - n, p + n, q + n, q - n], 'laje_rasa', y=a[1], raio=0.0, nome='patamar', alto=0.0)
                continue
            f = self.forma('escada', [p - n, p + n, q + n, q - n], None, y=y, nome=nome)
            self.lances.append((f, a, c, w, cor, lado, guarda, muro))

    def beco(self, pts, w=2.0, piso='laje_rasa', cor='CastleStone', solta=(), muro=0.0, guarda=None, nome='beco', **muda):
        p = [np.array(q, float) for q in pts]
        muda = dict(dict(alto=0.0), **muda)
        alto = muda['alto']
        plano = lambda a, c: abs(c[1] - a[1]) / math.hypot(c[0] - a[0], c[2] - a[2]) < 0.27
        reto = [plano(a, c) for a, c in zip(p, p[1:])]
        i = 0
        while i < len(reto):
            j = i
            while j < len(reto) and reto[j] == reto[i]: j += 1
            if reto[i]:
                f = self.calcada([tuple(q) for q in p[i:j + 1]], w, piso, solta=tuple(k for k in (0, 1) if (k == 0 and (i or 0 in solta)) or (k == 1 and (j < len(reto) or 1 in solta))), nome=nome, **muda)
            else:
                for k in range(i, j):
                    a, c = p[k].copy(), p[k + 1].copy()
                    u = np.array((c[0] - a[0], 0.0, c[2] - a[2]))
                    u /= np.hypot(u[0], u[2])
                    for q, meu in ((a, k), (c, k + 1)):
                        if not 0 < meu < len(p) - 1: continue
                        self.praca((q[0], q[2], w * 0.56), piso, y=float(q[1]), radial=0, raio=0.6, nome='patamar', **muda)
                        n, m, e = np.array((u[2], -u[0])) * w / 2, q[[0, 2]], u[[0, 2]] * w * (0.5 if meu == k else -0.5)
                        canto = [m - n, m - n + e, m + n + e, m + n]
                        self.praca(canto, piso, y=float(q[1]), radial=0, raio=0.6, nome='patamar', **muda)
                    a, c = a + u * w * 0.5 * (k > 0), c - u * w * 0.5 * (k + 1 < len(p) - 1)
                    self.escada([(a[0], a[1] + alto, a[2]), (c[0], c[1] + alto, c[2])], w, cor, muro=muro, guarda=guarda)
            i = j

    def resolve_ligas(self):
        for corpo, sala, lado, u, ate, via, w, piso, y, muda in self.ligas:
            if sala is None: x, z, yaw, larg = (*corpo, 1.4)[:4]
            else:
                f = next((f for f in corpo.furadas if f['de'] == sala and f['para'] == 'fora' and f['passagem'] and (lado is None or f['lado'] == lado) and (u is None or abs(f.get('u', u) - u) < 0.4)), None)
                if f is None:
                    self.o.erro('LIGA (5): porta de', sala, lado, u, 'nao existe')
                    continue
                (px, _, pz), yaw, larg = corpo.mundo(f['frente'][0], 0, f['frente'][1]), f['frente'][2] + corpo.yaw, f['w']
                a = math.radians(yaw)
                x, z = px + math.sin(a) * f['t'] / 2, pz + math.cos(a) * f['t'] / 2
            a, w = math.radians(yaw), w or larg + 0.7
            d = np.array((math.sin(a), math.cos(a)))
            p, alvos = np.array((x, z)) - d * 0.05, [f for f in self.formas if f.tipo in ('fita', 'praca')]
            pts = [tuple(p), *via]
            if ate is not None: pts.append(ate.meio(pts[-1]) if hasattr(ate, 'meio') else tuple(ate))
            elif not via:
                t = np.arange(0.3, 40, 0.1)
                bate = np.any([f.tem(p[0] + d[0] * t, p[1] + d[1] * t) for f in alvos], axis=0) if alvos else np.zeros(len(t), bool)
                reto = float(t[np.argmax(bate)]) if bate.any() else 1e9
                perto = min(((float(distancia(f.bordas(), *(np.array([v]) for v in p + d * 1.4))[0]), k) for k, f in enumerate(alvos)), default=(1e9, 0))
                if reto < perto[0] * 2.2 + 3:
                    quem = next(f for f in alvos if f.tem(*(np.array([k]) for k in p + d * (reto + 0.01)))[0])
                    pts.append(tuple(p + d * (reto + 0.5 + self.grupos[quem.grupo]['macia'])))
                elif alvos:
                    b, q = alvos[perto[1]].bordas(), p + d * max(1.4, w * 0.7)
                    e = b[:, 2:] - b[:, :2]
                    s = np.clip(((q - b[:, :2]) * e).sum(1) / np.maximum((e * e).sum(1), 1e-9), 0, 1)
                    r = b[:, :2] + e * s[:, None]
                    r = r[np.argmin(np.hypot(*(r - q).T))]
                    pts += [tuple(q), tuple(r + (r - q) / max(0.1, np.hypot(*(r - q))) * (0.5 + self.grupos[alvos[perto[1]].grupo]['macia']))]
            if len(pts) > 1 and any(f.y is not None for f in self.formas) and y is None and sala is not None:
                pe = corpo.y0 + corpo.salas[sala].y - 0.2
                fim = float(self.nivel(*(np.array([float(k)]) for k in pts[-1]))[0])
                s = comprimento(pts)
                if abs(pe - fim) / s[-1] > 0.2 and len(pts) == 2:
                    n = max(1, math.ceil(abs(pe - fim) / 0.17))
                    q0, corre = p + d * 0.9, n * 0.3
                    q1 = q0 + d * corre
                    if 0.9 + corre + 0.3 > s[-1]: self.o.erro('LIGA (5): a porta de', sala, 'esta %.1f m acima do piso e so tem %.1f m para a escada' % (pe - fim, s[-1]))
                    else:
                        alto = pisosDeChao[piso]['alto']
                        self.praca([k + e * np.array((d[1], -d[0])) * w / 2 for k, e in ((p, -1), (p, 1), (q0, 1), (q0, -1))], piso, y=pe, raio=0.0, nome='soleira')
                        self.escada([(q1[0], fim + alto, q1[1]), (q0[0], pe + alto, q0[1])], w)
                        self.calcada([(q1[0], fim, q1[1]), (pts[-1][0], fim, pts[-1][1])], w, piso, solta=(0,), nome='ligacao', **muda)
                        self.abre(x, z, w / 2 + 0.2)
                        continue
                pts = [(q[0], pe + (fim - pe) * k / s[-1], q[1]) for q, k in zip(pts, s)]
                y = 0.0
                self.calcada(pts, w, piso, solta=(0,), nome='ligacao', **muda)
                self.abre(x, z, w / 2 + 0.2)
            elif len(pts) < 2: self.o.erro('CAMINHO SOLTO (5): a porta em (%.1f %.1f) nao tem a que se ligar' % (x, z))
            else:
                self.calcada(pts if y is None else [(q[0], y, q[1]) for q in pts], w, piso, solta=(0,), nome='ligacao', **muda)
                self.abre(x, z, w / 2 + 0.2)

    def furos_das_casas(self):
        for c in self.o.corpos if self.casas else ():
            for s in c.salas.values():
                k, y = s.caixa, c.y0 + s.y
                x, z = s.centro
                m = c.mundo(x, 0, z)
                chao = float(self.nivel(np.array([m[0]]), np.array([m[2]]))[0])
                if not -0.3 < y - chao < 1.6: continue
                if c.polar: self.fura([(lambda q: (q[0], q[2]))(c.mundo(math.sin(math.tau * i / 24) * (k[3] + 0.3), 0, math.cos(math.tau * i / 24) * (k[3] + 0.3))) for i in range(24)], 'casa')
                else:
                    e = 0.0 if s.ceu else c.te - 0.03
                    self.fura([(lambda q: (q[0], q[2]))(c.mundo(u, 0, v)) for u, v in ((k[0] - e, k[2] - e), (k[1] + e, k[2] - e), (k[1] + e, k[3] + e), (k[0] - e, k[3] + e))], 'casa')

    def mordidas(self, margem=0.3, ponta=1.6):
        casas = [f for f in self.formas if f.nome == 'casa']
        feitas = self.o.mordidas = getattr(self.o, 'mordidas', [])
        for f in self.formas:
            if f.eixo is None or not f.grupo or f.tipo != 'fita' or f.s[-1] < ponta * 2 + 0.5 or f.w < margem * 2 + 0.2: continue
            S, D = (q.ravel() for q in np.meshgrid(np.arange(ponta, f.s[-1] - ponta, 0.25), np.linspace(margem - f.w / 2, f.w / 2 - margem, 7), indexing='ij'))
            P = np.array([f.mundo(s, d) for s, d in zip(S, D)])
            for q in casas:
                m = q.tem(P[:, 0], P[:, 1])
                if m.sum() < 4: continue
                k = np.where(m)[0][np.argmin(np.hypot(*(P[m] - P[m].mean(axis=0)).T))]
                feitas.append((float(m.sum() * 0.25 * (f.w - margem * 2) / 7), float(P[k][0]), float(self.nivel(P[k:k + 1, 0], P[k:k + 1, 1])[0]), float(P[k][1]), f.nome))

    def fundo(self, x, z): return self.solo(x, z)

    def no_solo(self, x, z): return self.solo(x, z)

    def nivel(self, x, z):
        com = [f for f in self.formas if f.y is not None]
        if not com: return np.array([self.solo(a, b) for a, b in zip(x, z)]) if getattr(self.o, 'inclinado', False) else np.zeros(len(x))
        ordem = lambda f: 9 if f.tipo == 'escada' else self.grupos[f.grupo]['ordem'] if f.grupo else 0
        y, tem = np.zeros(len(x)), np.zeros(len(x), bool)
        soma = np.zeros(len(x))
        for f in com:
            d = distancia(f.bordas(), x, z)
            m = d < 14
            if not m.any(): continue
            peso = 1 / (d[m] + 0.03) ** 3
            y[m] += f.nivel(x[m], z[m]) * peso
            soma[m] += peso
        falta = soma == 0
        y[~falta] /= soma[~falta]
        if falta.any():
            longe, perto = np.full(len(x), 1e9), np.zeros(len(x))
            for f in com:
                d = np.where(falta, distancia(f.bordas(), x, z), 1e9)
                m = d < longe
                if m.any(): perto[m], longe[m] = f.nivel(x[m], z[m]), d[m]
            y[falta] = perto[falta]
        for f in sorted(com, key=ordem):
            m = f.tem(x, z)
            borda = distancia(f.bordas(), x, z)
            m |= borda < 0.01
            if not m.any(): continue
            t = np.where(tem[m], np.clip(borda[m] / 1.2, 0, 1) if f.tipo != 'escada' else 1.0, 1.0)
            t = t * t * (3 - 2 * t)
            y[m] = y[m] * (1 - t) + f.nivel(x[m], z[m]) * t
            tem |= m
        return y

    def malha_de(self, segs):
        pts, arestas, mapa = [], [], {}
        def no(p):
            k = (round(p[0] * 500), round(p[1] * 500))
            if k not in mapa:
                mapa[k] = len(pts)
                pts.append(Vector((k[0] / 500, k[1] / 500)))
            return mapa[k]
        for a, c in segs:
            i, j = no(a), no(c)
            if i != j: arestas.append((i, j))
        v, _, t, *_ = delaunay_2d_cdt(pts, arestas, [], 0, 0.0008, False)
        V = np.array([tuple(q) for q in v])
        T = np.array(t)
        a, b, c = (V[T[:, i]] for i in range(3))
        area = (b[:, 0] - a[:, 0]) * (c[:, 1] - a[:, 1]) - (b[:, 1] - a[:, 1]) * (c[:, 0] - a[:, 0])
        T = np.where((area < 0)[:, None], T[:, ::-1], T)
        return V, T[np.abs(area) > 1e-7]

    def dono(self, V, T, formas=None):
        meio = V[T].mean(axis=1)
        quem = np.full(len(T), -1)
        peso = np.full(len(T), -1.0)
        for i, f in enumerate(self.formas if formas is None else formas):
            p = 20.0 if f.tipo == 'escada' else 15.0 if f.tipo in ('furo', 'canteiro') else self.grupos[f.grupo]['ordem'] + i * 1e-4 * (1 if f.tipo == 'praca' else -1)
            m = f.tem(meio[:, 0], meio[:, 1]) & (p > peso)
            quem[m], peso[m] = i, p
        return self.sem_lasca(V, T, quem)

    def sem_lasca(self, V, T, quem):
        P = V[T]
        lados = np.stack([np.hypot(*(P[:, (k + 1) % 3] - P[:, k]).T) for k in range(3)], 1)
        a, b = P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]
        fino = np.abs(a[:, 0] * b[:, 1] - a[:, 1] * b[:, 0]) / np.maximum(lados.max(1), 1e-9) < 0.012
        fila = np.where(fino & (quem < 0))[0]
        if not len(fila): return quem
        lado = {(int(t[k]), int(t[(k + 1) % 3])): i for i, t in enumerate(T) for k in range(3)}
        for volta in range(4):
            for t in fila:
                if quem[t] >= 0: continue
                for k in np.argsort(-lados[t]):
                    v = lado.get((int(T[t][(k + 1) % 3]), int(T[t][k])))
                    if v is not None and quem[v] >= 0 and lados[t][k] > lados[t].max() * 0.4:
                        quem[t] = quem[v]
                        break
        return quem

    def contorno(self, V, T, classe, qual, vizinho=None):
        de = {}
        for t in np.where(classe != None)[0]:
            for k in range(3): de[int(T[t][k]), int(T[t][(k + 1) % 3])] = classe[t]
        segue = {}
        for (a, b), c in de.items():
            if c != qual: continue
            outro = de.get((b, a))
            if outro == qual or vizinho and not vizinho(outro, (V[a] + V[b]) / 2): continue
            segue.setdefault(a, []).append(b)
        chega = {b for v in segue.values() for b in v}
        linhas = []
        for inicio in [a for a in segue if a not in chega] + list(segue):
            while segue.get(inicio):
                linha, a = [inicio], inicio
                while segue.get(a):
                    prox = segue[a]
                    if len(prox) > 1 and len(linha) > 1:
                        d = V[a] - V[linha[-2]]
                        prox.sort(key=lambda b: -math.atan2(d[0] * (V[b] - V[a])[1] - d[1] * (V[b] - V[a])[0], d @ (V[b] - V[a])))
                    a = prox.pop(0)
                    linha.append(a)
                    if a == inicio: break
                linhas.append(linha)
        return linhas

    def classes(self, quem): return np.array([self.formas[i].grupo or self.formas[i].tipo if i >= 0 else None for i in quem], object)

    def arredonda(self):
        novas = []
        segs = [(a, c) for f in self.formas for a, c in zip(f.pol, np.roll(f.pol, -1, axis=0))]
        for nome, g in self.grupos.items():
            minhas = [f for f in self.formas if f.grupo == nome]
            if g['raio'] < 0.1 or not minhas: continue
            V, T = self.malha_de([(a, c) for f in minhas for a, c in zip(f.pol, np.roll(f.pol, -1, axis=0))])
            m = self.dono(V, T, minhas) >= 0
            for linha in self.contorno(V, T[m], np.array([nome] * int(m.sum()), object), nome):
                if linha[0] != linha[-1]: continue
                p = V[linha[:-1]]
                n = len(p)
                antes, depois = p - np.roll(p, 1, 0), np.roll(p, -1, 0) - p
                vira = np.arctan2(antes[:, 0] * depois[:, 1] - antes[:, 1] * depois[:, 0], (antes * depois).sum(1))
                quinas = [i for i in range(n) if vira[i] < -math.radians(24)]
                for i in quinas:
                    t = g['raio'] * math.tan(-vira[i] / 2)
                    t = min(t, g['raio'] * 3.6)
                    def anda(passo):
                        falta, k, q = t, i, p[i]
                        while True:
                            r = p[(k + passo) % n]
                            L = float(np.hypot(*(r - q)))
                            if L >= falta: return q + (r - q) * falta / L, (r - q) / L, trilha_
                            falta, k, q = falta - L, k + passo, r
                            trilha_.append(q)
                            if len(trilha_) > n or (k % n) in quinas: return q, (q - p[(k - passo) % n]) / max(1e-9, np.hypot(*(q - p[(k - passo) % n]))), trilha_
                    trilha_ = []
                    a, da, ta = anda(-1)
                    trilha_ = []
                    c, dc, tc = anda(1)
                    h = np.hypot(*(a - c)) * 0.38
                    arco = [a * (1 - k) ** 3 + (a - da * h) * 3 * k * (1 - k) ** 2 + (c - dc * h) * 3 * k * k * (1 - k) + c * k ** 3 for k in np.linspace(0, 1, 9)]
                    canto = [a, *[q for q in ta[::-1]], p[i], *tc, c]
                    pol = [*canto, *arco[1:-1][::-1]]
                    base = minhas[0]
                    f = Forma('canto', pol, nome, nome='canto')
                    f.y = None
                    f.mae = next((q for q in minhas if q.eixo is not None and q.tem(np.array([(p[i][0] * 3 + a[0]) / 4]), np.array([(p[i][1] * 3 + a[1]) / 4]))[0]), base)
                    novas.append(f)
        self.formas += novas

    def linhas_do_piso(self, f, g):
        if not g['malha'] or f.tipo == 'canto': return []
        tipo, a, c = g['malha']
        segs = []
        if f.eixo is not None:
            L, w = f.s[-1], f.w
            if tipo in ('faixa',): colunas = [(-w / 2, w / 2, 0.0)]
            else:
                n = max(1, round(w / c))
                colunas = [(-w / 2 + w * i / n, -w / 2 + w * (i + 1) / n, (i % 2) * 0.5 if tipo == 'fiada' else 0.0) for i in range(n)]
            m = max(1, round(L / a))
            f.corte = (L / m, w / len(colunas), len(colunas), tipo)
            s = np.unique(np.concatenate((f.s, [L * i / (2 * m) for i in range(2 * m + 1)])))
            for d in [q[0] for q in colunas[1:]]: segs += [(f.mundo(s0, d), f.mundo(s1, d)) for s0, s1 in zip(s, s[1:])]
            for d0, d1, desl in colunas: segs += [(f.mundo((i + desl) * L / m, d0), f.mundo((i + desl) * L / m, d1)) for i in range(m) if (i + desl) > 0.01]
            return segs
        if f.radial:
            R = float(np.max(np.hypot(*(f.pol - np.array(f.centro)).T)))
            n, m = max(1, round(R / a)), f.radial
            f.corte = (R / n, math.tau, 1, 'radial')
            for i in range(1, n):
                r = R * i / n
                segs += [(f.mundo(r, math.tau * k / m), f.mundo(r, math.tau * (k + 1) / m)) for k in range(m)]
            f.raias = [max(1, m // (1 if i > n * 0.45 else 2 if i > 1 else 4)) if tipo != 'faixa' else 1 for i in range(n)]
            for i, q in enumerate(f.raias): segs += [(f.mundo(R * i / n, math.tau * (k * (m // q)) / m), f.mundo(R * (i + 1) / n, math.tau * (k * (m // q)) / m)) for k in range(q) if q > 1]
        else:
            u, v = f.local(f.pol[:, 0], f.pol[:, 1])
            u0, u1, v0, v1 = u.min(), u.max(), v.min(), v.max()
            m, n = max(1, round((u1 - u0) / a)), 1 if tipo == 'faixa' else max(1, round((v1 - v0) / c))
            f.corte = ((u1 - u0) / m, (v1 - v0) / n, n, tipo, u0, v0)
            for j in range(1, n): segs.append((f.mundo(u0, v0 + (v1 - v0) * j / n), f.mundo(u1, v0 + (v1 - v0) * j / n)))
            for j in range(n):
                desl = (j % 2) * 0.5 if tipo == 'fiada' else 0.0
                segs += [(f.mundo(u0 + (u1 - u0) * (i + desl) / m, v0 + (v1 - v0) * j / n), f.mundo(u0 + (u1 - u0) * (i + desl) / m, v0 + (v1 - v0) * (j + 1) / n)) for i in range(m) if i + desl > 0.01]
        return [q for a_, c_ in segs for q in recorta(a_, c_, f.pol)]

    def celulas(self, f, x, z):
        if f.corte is None: return [(0, 0)] * len(x)
        u, v = f.local(x, z)
        a, c, n, tipo = f.corte[:4]
        if f.radial:
            i = np.clip((u / a).astype(int), 0, len(f.raias) - 1)
            return [(int(k), int(w / math.tau * f.raias[k]) % f.raias[k]) for k, w in zip(i, v)]
        if f.eixo is None: u, v = u - f.corte[4], v - f.corte[5]
        else: v = v + f.w / 2
        j = np.clip((v / c).astype(int), 0, n - 1)
        i = np.floor(u / a - ((j % 2) * 0.5 if tipo == 'fiada' else 0.0)).astype(int)
        return list(zip(i.tolist(), j.tolist()))

    def cor(self, g, f, i, j):
        tons = g['tons']
        if len(tons) == 1: return tons[0]
        if g['malha'] and g['malha'][0] in ('xadrez',) or g['malha'] and g['malha'][0] == 'faixa' and not g['pedra']: return tons[(i + j) % len(tons)]
        return random.Random(i * 7919 + j * 104729 + int(abs(f.lim[0]) * 100)).choice(tons)

    def lugar(self, x, z): return bloco('%s_%d_%d' % (self.nome, round(x / 24), round(z / 24)))

    def faz_passeios(self):
        for pts, w, c, piso, curva, raio, nome in self.passeios:
            f = self.fita(pts, w + c * 2, piso, curva, 'reta', raio, 'calcada da ' + nome)
            chegam = [any(math.hypot(f.eixo[k, 0] - x, f.eixo[k, 1] - z) < 1.6 for x, z in self.portoes) for k in (0, -1)]
            if not any(chegam): continue
            corta = c / 2 + 0.35
            s0, s1 = corta if chegam[0] else 0.0, f.s[-1] - (corta if chegam[1] else 0.0)
            dentro_ = [k for k in range(len(f.s)) if s0 + 0.05 < f.s[k] < s1 - 0.05]
            em = lambda s: tuple(float(np.interp(s, f.s, f.eixo[:, k])) for k in (0, 2, 1))
            novo = [em(s0), *[(f.eixo[k, 0], f.eixo[k, 2], f.eixo[k, 1]) for k in dentro_], em(s1)]
            pontas_ = [(f.mundo(s, lado * (w + c) / 2), f.mae_y(s)) for s, k in ((s0, 0), (s1, 1)) if chegam[k] for lado in (-1, 1)]
            tem_y = f.y is not None
            self.formas.remove(f)
            g = self.fita(novo if tem_y else [(q[0], q[2]) for q in novo], w + c * 2, piso, 0.0, 'reta', raio, 'calcada da ' + nome)
            for p, y in pontas_:
                q = self.forma('canto', [(p[0] + math.cos(math.tau * i / 20) * c / 2, p[1] + math.sin(math.tau * i / 20) * c / 2) for i in range(20)], g.grupo, nome='canto')
                q.mae = g
        self.passeios = []

    def prepara(self):
        self.pronto = True
        self.faz_passeios()
        self.resolve_ligas()
        self.furos_das_casas()
        self.mordidas()
        self.confere_pontas()
        self.arredonda()

    def topos(self, x, z):
        y, peso = np.full(len(x), np.nan), np.full(len(x), -1.0)
        for f in self.formas:
            p = 20.0 if f.tipo == 'escada' else 15.0 if f.tipo in ('furo', 'canteiro') else self.grupos[f.grupo]['ordem']
            m = f.tem(x, z) & (p > peso)
            y[m], peso[m] = self.grupos[f.grupo]['alto'] if f.grupo else 0.0 if f.tipo == 'escada' else np.nan, p
        m = ~np.isnan(y)
        if m.any(): y[m] += self.nivel(x[m], z[m])
        return y

    def em(self, x, z):
        self.pedidos = self.pedidos + 1 if self.pronto else 0
        if self.pedidos < 200 or not self.formas:
            y = float(self.topos(np.array([float(x)]), np.array([float(z)]))[0])
            return self.solo(x, z) if y != y else y
        if self.raster is None:
            passo = 0.125
            x0, z0 = (min(f.lim[k] for f in self.formas) - 1 for k in (0, 1))
            x1, z1 = (max(f.lim[k] for f in self.formas) + 1 for k in (2, 3))
            X, Z = np.meshgrid(np.arange(x0, x1, passo), np.arange(z0, z1, passo), indexing='ij')
            self.raster = (x0, z0, passo, self.topos(X.ravel(), Z.ravel()).reshape(X.shape))
        x0, z0, passo, y = self.raster
        i, j = round((x - x0) / passo), round((z - z0) / passo)
        if not (0 <= i < y.shape[0] and 0 <= j < y.shape[1]) or y[i, j] != y[i, j]: return self.solo(x, z)
        return float(y[i, j])

    def relevo(self, raio=62.0, talude=0.55, folga=0.32, mais=(), cavas=(), margem=2.7, sobe=1.3, passo=1.0, borda=5.0):
        self.faz_passeios()
        x0, z0 = (min(f.lim[k] for f in self.formas) for k in (0, 1))
        x1, z1 = (max(f.lim[k] for f in self.formas) for k in (2, 3))
        X, Z = (q.ravel() for q in np.meshgrid(np.arange(x0, x1 + 0.6, 0.6), np.arange(z0, z1 + 0.6, 0.6), indexing='ij'))
        y = self.topos(X, Z)
        m = ~np.isnan(y)
        fofo = np.zeros(len(X))
        for f in self.formas:
            if f.grupo and self.grupos[f.grupo]['macia']: fofo[f.tem(X, Z)] = self.grupos[f.grupo]['alto'] + 0.05
        for f in self.formas:
            if f.tipo == 'escada' or f.grupo and not self.grupos[f.grupo]['macia']: fofo[f.tem(X, Z)] = 0
        P = np.column_stack((X[m], Z[m], y[m] - np.where(fofo[m] > 0, fofo[m], folga)))
        extra = [(u, v, (h(u, v) if callable(h) else h) - folga) for pol, h in map(self.recheio, mais) for u, v in pol]
        if extra: P = np.vstack((P, np.array(extra)))
        n = int(raio * 2 / passo) + 1
        e = -raio + np.arange(n) * passo
        X, Z = (q.ravel() for q in np.meshgrid(e, e, indexing='ij'))
        alto, teto = np.zeros(len(X)), np.full(len(X), 1e9)
        for i in range(0, len(P), 400):
            q = P[i:i + 400]
            d = np.hypot(X[:, None] - q[:, 0], Z[:, None] - q[:, 1])
            alto = np.maximum(alto, (q[:, 2] - talude * np.maximum(0, d - 0.8)).max(1))
            teto = np.minimum(teto, (q[:, 2] + sobe * np.maximum(0, d - margem)).min(1))
        for pol, h in map(self.recheio, cavas):
            for i in range(0, len(pol), 400):
                q = np.array(pol[i:i + 400])
                teto = np.minimum(teto, (h - folga + sobe * np.maximum(0, np.hypot(X[:, None] - q[:, 0], Z[:, None] - q[:, 1]) - margem)).min(1))
        fim = np.clip((raio - 1.0 - np.hypot(X, Z)) / borda, 0, 1)
        self.campo = dict(x0=-raio, z0=-raio, passo=passo, y=np.minimum(alto, teto).reshape(n, n) * (fim * fim * (3 - 2 * fim)).reshape(n, n))
        self.solo = self.no_campo
        self.o.relevo = lambda *a: dict(self.campo, y=[[round(float(v), 2) for v in linha] for linha in self.campo['y']])
        self.o.chao = self.em
        return self.campo

    def aplaina(self, pol, y, plano=1.15, borda=3.4):
        c = self.campo
        n = c['y'].shape[0]
        X, Z = (q.ravel() for q in np.meshgrid(c['x0'] + np.arange(n) * c['passo'], c['z0'] + np.arange(n) * c['passo'], indexing='ij'))
        pol = np.asarray(pol, float)
        d = distancia(np.column_stack((pol, np.roll(pol, -1, axis=0))), X, Z)
        d[dentro(pol, X, Z)] = 0
        m = np.where(d < borda)[0]
        t = np.clip((d[m] - plano) / (borda - plano), 0, 1)
        t = t * t * (3 - 2 * t)
        velho, livre = c['y'].ravel(), getattr(self, 'aplainados', np.zeros(n * n, bool))
        novo = y * (1 - t) + velho[m] * t
        for a, b in ((0, 0), (0.7, 0), (-0.7, 0), (0, 0.7), (0, -0.7)):
            piso = self.topos(X[m] + a, Z[m] + b)
            novo = np.where(np.isnan(piso), novo, np.minimum(novo, np.maximum(piso - 0.2, velho[m])))
        velho[m] = np.where(livre[m], velho[m], novo)
        livre[m[d[m] <= plano]] = True
        self.aplainados, c['y'] = livre, velho.reshape(n, n)

    def recheio(self, area):
        if len(area) == 5:
            a, b, c, d, h = area
            pol = np.array([(a, c), (b, c), (b, d), (a, d)], float)
        else: pol, h = np.array(area[0], float), area[1]
        (a, c), (b, d) = pol.min(0), pol.max(0)
        X, Z = (q.ravel() for q in np.meshgrid(np.linspace(a, b, max(2, round((b - a) / 0.7)) + 1), np.linspace(c, d, max(2, round((d - c) / 0.7)) + 1), indexing='ij'))
        m = dentro(pol, X, Z)
        return list(zip(X[m].tolist(), Z[m].tolist())), h

    def no_campo(self, x, z):
        c, n = self.campo, self.campo['y'].shape[0]
        u, v = min(max((x - c['x0']) / c['passo'], 0), n - 1.001), min(max((z - c['z0']) / c['passo'], 0), n - 1.001)
        i, j = int(u), int(v)
        u, v, y = u - i, v - j, c['y']
        return float(y[i, j] * (1 - u) * (1 - v) + y[i + 1, j] * u * (1 - v) + y[i, j + 1] * (1 - u) * v + y[i + 1, j + 1] * u * v)

    def grava_relevo(self):
        c, n = self.campo, self.campo['y'].shape[0]
        k = bloco('campo').rl
        p = lambda i, j: (c['x0'] + i * c['passo'], float(c['y'][i, j]), c['z0'] + j * c['passo'])
        for i in range(n - 1):
            for j in range(n - 1): k.quad(p(i, j), p(i, j + 1), p(i + 1, j + 1), p(i + 1, j), 'GrassMid')

    def faz(self):
        if not self.pronto: self.prepara()
        if self.campo: self.grava_relevo()
        segs = [(a, c) for f in self.formas for a, c in zip(f.pol, np.roll(f.pol, -1, axis=0))]
        V, T = self.malha_de(segs)
        classe = self.classes(self.dono(V, T))
        self.tiras = []
        for nome, g in self.grupos.items():
            alto = lambda o_: -1.0 if o_ is None or o_ == 'canteiro' else 9.0 if o_ in ('furo', 'escada') else self.grupos[o_]['alto']
            fora_ = lambda o_, m, g=g: alto(o_) < g['alto'] - 0.02 and not any(math.hypot(m[0] - x, m[1] - z) < r for x, z, r in self.aberturas)
            if g['guia']: self.tiras += [t for linha in self.contorno(V, T, classe, nome, fora_) for t in self.tira(V[linha], linha[0] == linha[-1], nome)]
            if g['beira']:
                livre = lambda o_, m: o_ is None and not any(math.hypot(m[0] - x, m[1] - z) < r for x, z, r in self.aberturas)
                for linha in self.contorno(V, T, classe, nome, livre): self.beira(V[linha], linha[0] == linha[-1], g)
        for t in self.tiras: segs += [(t['p'][i], t['p'][(i + 1) % 4]) for i in range(4)]
        for f in self.formas:
            if f.grupo: segs += self.linhas_do_piso(f, self.grupos[f.grupo])
            if f.grupo and f.eixo is not None and f.y is not None and not self.grupos[f.grupo]['malha']: segs += [(f.mundo(s, -f.w / 2), f.mundo(s, f.w / 2)) for s in f.s[1:-1]]
            if f.grupo and self.grupos[f.grupo]['trilho'] and f.eixo is not None: segs += [(f.mundo(s0, d), f.mundo(s1, d)) for d in (-1.12, -0.58, 0.58, 1.12) if abs(d) < f.w / 2 - 0.1 for s0, s1 in zip(f.s, f.s[1:])]
            if f.grupo and self.grupos[f.grupo]['macia']: segs += self.miolo(f, self.grupos[f.grupo]['macia'])
        V, T = self.malha_de(segs)
        self.V, self.T, self.quem = V, T, self.dono(V, T)
        self.classe = self.classes(self.quem)
        meio = V[T].mean(axis=1)
        self.guiaDe = np.full(len(T), -1)
        for i, t in enumerate(self.tiras):
            q = np.array(t['p'])
            m = np.where((meio[:, 0] > q[:, 0].min()) & (meio[:, 0] < q[:, 0].max()) & (meio[:, 1] > q[:, 1].min()) & (meio[:, 1] < q[:, 1].max()) & (self.classe == t['grupo']))[0]
            if len(m): self.guiaDe[m[dentro(q, meio[m, 0], meio[m, 1])]] = i
        self.lascas_na_guia(meio)
        self.base = self.nivel(V[:, 0], V[:, 1])
        self.raso = not self.campo and all(f.y is None for f in self.formas) and not getattr(self.o, 'inclinado', False)
        self.desenha()
        if self.raso: self.pisada()
        self.muros()
        for q in self.lances: self.degraus(*q)
        for f, tipo in self.faixas: self.pinta_faixa(f, tipo)
        for q in self.riscos: self.pinta(*q)

    def lascas_na_guia(self, meio, perto=0.006):
        for nome in dict.fromkeys(t['grupo'] for t in self.tiras):
            quais = [i for i, t in enumerate(self.tiras) if t['grupo'] == nome]
            a, c = (np.array([self.tiras[i]['p'][k] for i in quais]) for k in (0, 1))
            v = c - a
            L = np.maximum((v ** 2).sum(axis=1), 1e-12)
            soltos = np.where((self.classe == nome) & (self.guiaDe < 0))[0]
            for i in range(0, len(soltos), 2000):
                m = soltos[i:i + 2000]
                w = meio[m][:, None] - a
                t = np.clip((w * v).sum(axis=2) / L, 0, 1)
                d = np.linalg.norm(w - v * t[..., None], axis=2)
                k = d.argmin(axis=1)
                bom = d[np.arange(len(m)), k] < perto
                self.guiaDe[m[bom]] = np.array(quais)[k[bom]]

    def pisada(self, passo=24.0):
        segs = [(a, c) for f in self.formas for a, c in zip(f.pol, np.roll(f.pol, -1, axis=0))]
        x0, z0 = (min(f.lim[k] for f in self.formas) - 1 for k in (0, 1))
        x1, z1 = (max(f.lim[k] for f in self.formas) + 1 for k in (2, 3))
        segs += [((x, z0), (x, z1)) for x in np.arange(math.ceil(x0 / passo) * passo + passo / 2, x1, passo)] + [((x0, z), (x1, z)) for z in np.arange(math.ceil(z0 / passo) * passo + passo / 2, z1, passo)]
        V, T = self.malha_de(segs)
        for t, nome in zip(T, self.classes(self.dono(V, T))):
            if nome not in self.grupos or self.grupos[nome]['macia']: continue
            p = V[t]
            self.lugar(*p.mean(axis=0)).x.pol([(x, self.grupos[nome]['alto'], z) for x, z in p[::-1]], 'Concrete')

    def miolo(self, f, m):
        if f.eixo is not None and f.w > m * 2 + 0.3: return [(f.mundo(s0, d), f.mundo(s1, d)) for d in (m - f.w / 2, f.w / 2 - m) for s0, s1 in zip(f.s, f.s[1:])]
        p = f.pol - normais(f.pol, True) * m
        return list(zip(p, np.roll(p, -1, axis=0)))

    def tira(self, p, fechada, grupo, larg=0.17, passo=1.3):
        if fechada: p = p[:-1]
        n = normais(p, fechada)
        dentro_ = p - n * larg
        voltas = list(zip(range(len(p)), [*range(1, len(p)), *([0] if fechada else [])]))
        saida, s = [], 0.0
        for i, j in voltas:
            L = float(np.hypot(*(p[j] - p[i])))
            k = max(1, round(L / passo))
            for a in range(k): saida.append(dict(grupo=grupo, n=int((s + L * (a + 0.5) / k) / passo), p=[p[i] + (p[j] - p[i]) * a / k, p[i] + (p[j] - p[i]) * (a + 1) / k, dentro_[i] + (dentro_[j] - dentro_[i]) * (a + 1) / k, dentro_[i] + (dentro_[j] - dentro_[i]) * a / k]))
            s += L
        return saida

    def beira(self, p, fechada, g):
        if fechada: p = p[:-1]
        n = normais(p, fechada)
        cima = self.nivel(p[:, 0], p[:, 1])
        antes, y0 = p, cima + g['alto']
        linhas = list(zip(range(len(p)), [*range(1, len(p)), *([0] if fechada else [])]))
        for cor, sai in g['beira']:
            q = p + n * sai
            y1 = np.where(sai < 0.9, cima + g['alto'] * 0.45, cima - 0.12)
            for i, j in linhas:
                m = (p[i] + p[j]) / 2 + (n[i] + n[j]) / 2 * sai
                if any(f.tipo != 'furo' and f.tem(np.array([m[0]]), np.array([m[1]]))[0] for f in self.formas): continue
                pts = [(antes[i][0], y0[i], antes[i][1]), (antes[j][0], y0[j], antes[j][1]), (q[j][0], y1[j], q[j][1]), (q[i][0], y1[i], q[i][1])]
                b = self.lugar(*m)
                b.k.pol(pts, cor)
                b.x.pol(pts, cor)
            antes, y0 = q, y1

    def altura_de(self, g, v):
        if not g['macia']: return self.base[v] + g['alto']
        if not hasattr(self, 'borda_macia'): self.borda_macia = {}
        if g['nome'] not in self.borda_macia:
            segue = [(self.V[a], self.V[b]) for linha in self.contorno(self.V, self.T, self.classe, g['nome'], lambda o_, m: o_ is None or o_ == 'canteiro') for a, b in zip(linha, linha[1:])]
            self.borda_macia[g['nome']] = distancia([(*a, *b) for a, b in segue], self.V[:, 0], self.V[:, 1]) if segue else np.full(len(self.V), 9.0)
        k = min(1.0, float(self.borda_macia[g['nome']][v]) / g['macia'])
        return self.base[v] - 0.1 + (g['alto'] + 0.1) * k * (2 - k)

    def desenha(self):
        V, T = self.V, self.T
        meio = V[T].mean(axis=1)
        chave = [None] * len(T)
        for i, f in enumerate(self.formas):
            m = np.where(self.quem == i)[0]
            if not f.grupo or not len(m): continue
            g = self.grupos[f.grupo]
            quem = f if f.tipo != 'canto' else f.mae
            cel = self.celulas(quem, meio[m, 0], meio[m, 1])
            d = quem.local(meio[m, 0], meio[m, 1])[1] if g['trilho'] and quem.eixo is not None else None
            for q, t in enumerate(m):
                if self.guiaDe[t] >= 0: chave[t] = (f.grupo, 'guia', self.tiras[self.guiaDe[t]]['n'], int(self.guiaDe[t]))
                elif d is not None: chave[t] = (f.grupo, 'trilho', 1 if 0.58 < abs(d[q]) < 1.12 else 0, 0)
                else: chave[t] = (f.grupo, i if f.tipo != 'canto' else self.formas.index(quem), *cel[q])
        lado = {}
        for t in range(len(T)):
            for k in range(3): lado[int(T[t][k]), int(T[t][(k + 1) % 3])] = t
        pai = list(range(len(T)))
        def raiz(i):
            while pai[i] != i: pai[i], i = pai[pai[i]], pai[i]
            return i
        for (a, b), t in lado.items():
            r = lado.get((b, a))
            if r is not None and chave[t] is not None and chave[t] == chave[r]: pai[raiz(t)] = raiz(r)
        grupos = {}
        for t in range(len(T)):
            if chave[t] is not None: grupos.setdefault(raiz(t), []).append(t)
        altos = {}
        def y(g, v):
            if (g['nome'], v) not in altos: altos[g['nome'], v] = self.altura_de(g, v)
            return altos[g['nome'], v]
        for ts in grupos.values():
            nome, i, a, c = chave[ts[0]]
            g = self.grupos[nome]
            guia = i == 'guia'
            cor = g['guia'][a % len(g['guia'])] if guia else ('Soil' if a else g['tons'][0]) if i == 'trilho' else self.cor(g, self.formas[i], a, c)
            sobe = 0.012 if guia else 0.0
            pedra = g['pedra'] if not guia and i != 'trilho' else 0
            def assenta(desce=0.0):
                for t in ts:
                    p = [(V[v][0], y(g, v) + sobe - desce, V[v][1]) for v in map(int, T[t])]
                    b = self.lugar(*meio[t])
                    b.k.pol(p[::-1], g['junta'] if pedra else cor)
            if not self.raso or g['macia']:
                for t in ts: self.lugar(*meio[t]).x.pol([(V[v][0], y(g, v) + sobe, V[v][1]) for v in map(int, T[t])][::-1], 'Concrete')
            if not pedra:
                assenta()
                continue
            livres = {}
            for t in ts:
                for k in range(3):
                    e = (int(T[t][k]), int(T[t][(k + 1) % 3]))
                    r = lado.get(e[::-1])
                    if r is None or chave[r] != chave[t] or raiz(r) != raiz(t): livres[e[0]] = e[1]
            inicio = next(iter(livres))
            linha, v = [inicio], livres.pop(inicio)
            while v != inicio and v in livres:
                linha.append(v)
                v = livres.pop(v)
            if livres or v != inicio or len(linha) < 3:
                assenta()
                continue
            p = V[linha]
            area = abs(sum(p[k - 1][0] * p[k][1] - p[k][0] * p[k - 1][1] for k in range(len(p)))) / 2
            if area < 0.03:
                assenta()
                continue
            liso = [k for k in range(len(p)) if abs(math.atan2((p[k] - p[k - 1])[0] * (p[(k + 1) % len(p)] - p[k])[1] - (p[k] - p[k - 1])[1] * (p[(k + 1) % len(p)] - p[k])[0], (p[k] - p[k - 1]) @ (p[(k + 1) % len(p)] - p[k]))) > 0.02]
            if len(liso) < 3:
                assenta()
                continue
            assenta(0.02)
            linha, p = [linha[k] for k in liso], p[liso]
            ys = np.array([y(g, v) for v in linha])
            M = np.column_stack((p - p.mean(axis=0), np.ones(len(p))))
            plano = np.linalg.lstsq(M, ys, rcond=None)[0]
            todos = np.unique(T[ts])
            sobra = np.array([y(g, v) for v in todos]) - np.column_stack((V[todos] - p.mean(axis=0), np.ones(len(todos)))) @ plano
            torto = float(np.abs(sobra).max())
            if torto > 0.035:
                for t in ts: self.lugar(*p.mean(axis=0)).d.pol([(V[v][0], y(g, v) + pedra * 0.8, V[v][1]) for v in map(int, T[t][::-1])], cor)
                continue
            ys = M @ plano + (torto if torto > 0.003 else 0.0)
            q = p - normais(p, True) * min(0.022, math.sqrt(area) * 0.06)
            h = pedra * random.Random(a * 31 + c * 17).uniform(0.75, 1.1)
            topo = [(q[k][0], float(ys[k]) + h, q[k][1]) for k in range(len(q))]
            pe = [(p[k][0], y(g, linha[k]) + 0.001, p[k][1]) for k in range(len(q))]
            b = self.lugar(*p.mean(axis=0))
            for k in ([range(len(topo))] if len(topo) == 4 else tessellate_polygon([[Vector((v[0], v[2], 0)) for v in topo]])): b.d.pol(horario3([topo[m] for m in k]), cor)
            for k in range(len(q)): b.d.quad(pe[k - 1], topo[k - 1], topo[k], pe[k], g['junta'])
        self.lado, self.y = lado, y

    def muros(self):
        V, T = self.V, self.T
        self.altos = []
        for (a, b), t in self.lado.items():
            nome = self.classe[t]
            if nome is None or nome not in self.grupos: continue
            g, r = self.grupos[nome], self.lado.get((b, a))
            outro = self.classe[r] if r is not None else None
            if outro == nome: continue
            sobe = 0.012 if self.guiaDe[t] >= 0 else 0.0
            ya, yb = self.y(g, a) + sobe, self.y(g, b) + sobe
            if outro in self.grupos:
                h = self.grupos[outro]
                so = 0.012 if self.guiaDe[r] >= 0 else 0.0
                fa, fb = self.y(h, a) + so - 0.002, self.y(h, b) + so - 0.002
                if ya - fa < 0.004 and yb - fb < 0.004: continue
                fa, fb = fa - 0.05, fb - 0.05
                cor = g['guia'][0] if g['guia'] else g['tons'][0]
            else:
                if g['macia'] and outro is None or g['beira'] and outro is None: continue
                p, q = V[a], V[b]
                f = np.array(((q - p)[1], -(q - p)[0]))
                f = f / max(1e-9, np.hypot(*f))
                baixo = min(self.fundo(*(k + f * d)) for k in (p, q) for d in (0.0, 0.8, 1.6))
                vao = max(ya, yb) - baixo
                fa = fb = min(ya, yb, baixo) - (0.35 if vao < 0.4 else 0.8)
                cor = (g['guia'][0] if g['guia'] else g['junta'] or g['tons'][0]) if vao < 0.4 or outro in ('furo', 'escada') else self.arrimo
                if outro is None and self.guarda: self.altos.append((a, b, max(ya, yb) - max(self.fundo(*(k + f * 0.8)) for k in (p, q)) > 0.85, any(math.hypot(*((p + q) / 2 - np.array(k[:2]))) < k[2] + 0.2 for k in self.aberturas) or self.dono_em(*((p + q) / 2 + f * 0.5)) is not None))
            m = (V[a] + V[b]) / 2
            c = self.lugar(*m)
            pts = [(V[a][0], fa, V[a][1]), (V[a][0], ya, V[a][1]), (V[b][0], yb, V[b][1]), (V[b][0], fb, V[b][1])]
            c.k.quad(*pts, cor)
            c.x.quad(*pts, 'Concrete')
        if self.guarda and self.altos: self.parapeitos()

    def parapeitos(self):
        segue = {a: b for a, b, *_ in self.altos}
        fundas, livres = {a for a, _, q, _ in self.altos if q}, {a for a, *_, q in self.altos if q}
        chega = set(segue.values())
        linhas = []
        for inicio in [a for a in segue if a not in chega] + list(segue):
            if inicio not in segue: continue
            linha, a = [inicio], inicio
            while a in segue:
                a = segue.pop(a)
                linha.append(a)
            linhas += self.trechos(linha, fundas, livres)
        ytopo = lambda v: max(self.y(self.grupos[n], v) for n in self.no(v))
        for linha in linhas:
            p = self.V[linha]
            if comprimento(p)[-1] < 0.8: continue
            fechada = linha[0] == linha[-1]
            n = normais(p[:-1] if fechada else p, fechada)
            if fechada: n = np.vstack((n, n[:1]))
            y = [ytopo(v) for v in linha]
            if self.guarda != 'muro':
                guardas(self.lugar(*p[0]), [[Vector((q[0], h, q[1])) for q, h in zip(p - n * 0.12, y)]], self.guarda)
                continue
            for i in range(len(p) - 1): self.murete(p[i] - n[i] * 0.02, p[i + 1] - n[i + 1] * 0.02, n[i], n[i + 1], y[i], y[i + 1], i == 0 and not fechada, i == len(p) - 2 and not fechada)

    def trechos(self, linha, fundas, livres, some=5.0, minimo=2.2):
        n = len(linha) - 1
        L = [float(np.hypot(*(self.V[linha[i + 1]] - self.V[linha[i]]))) for i in range(n)]
        quer = [linha[i] in fundas and linha[i] not in livres for i in range(n)]
        def corridas(v):
            i = 0
            while i < n:
                j = i
                while j < n and quer[j] == quer[i]: j += 1
                if quer[i] == v: yield i, j
                i = j
        for i, j in list(corridas(False)):
            if 0 < i and j < n and sum(L[i:j]) < some and not any(linha[k] in livres for k in range(i, j)): quer[i:j] = [True] * (j - i)
        for i, j in list(corridas(True)):
            if sum(L[i:j]) < minimo: quer[i:j] = [False] * (j - i)
        if all(quer): return [linha]
        return [linha[i:j + 1] for i, j in corridas(True)]

    def murete(self, p, q, n, m, y0, y1, comeco, fim, alto=0.85, larg=0.32):
        b = self.lugar(*(p + q) / 2)
        cor, capa = self.arrimo, 'CastleStoneLight'
        for (e, d, h0, h1, tom) in ((0.0, larg, -0.1, alto, cor), (-0.05, larg + 0.05, alto, alto + 0.12, capa)):
            v = [(k - w * s, y) for k, w, y in ((p, n, y0), (q, m, y1)) for s in (e, d)]
            f = lambda i, h: (v[i][0][0], v[i][1] + h, v[i][0][1])
            b.k.quad(f(0, h0), f(0, h1), f(2, h1), f(2, h0), tom)
            b.k.quad(f(3, h0), f(3, h1), f(1, h1), f(1, h0), tom)
            b.k.quad(f(1, h1), f(3, h1), f(2, h1), f(0, h1), tom)
            if tom == capa: b.k.quad(f(0, h0), f(2, h0), f(3, h0), f(1, h0), tom)
            if comeco: b.k.quad(f(1, h1), f(0, h1), f(0, h0), f(1, h0), tom)
            if fim: b.k.quad(f(2, h1), f(3, h1), f(3, h0), f(2, h0), tom)
        b.casco([(k[0], y + h, k[1]) for k, y in (((p, y0)), (p - n * larg, y0), (q, y1), (q - m * larg, y1)) for h in (-0.1, alto + 0.12)])

    def no(self, v):
        if not hasattr(self, 'classes_do_no'):
            self.classes_do_no = {}
            for t, c in enumerate(self.classe):
                if c in self.grupos:
                    for k in self.T[t]: self.classes_do_no.setdefault(int(k), set()).add(c)
        return self.classes_do_no.get(v, ())

    def degraus(self, f, a, c, w, cor, lado, guarda, muro):
        if a[1] > c[1]: a, c = c, a
        L, alto = math.hypot(c[0] - a[0], c[2] - a[2]), c[1] - a[1]
        n = max(1, math.ceil(alto / 0.17))
        r, h = L / n, alto / n
        if r < 0.27: self.o.erro('ESCADA INGREME (13): %.1f m de altura em %.1f m, precisa de %.1f' % (alto, L, n * 0.28), '(%.1f %.1f %.1f)' % tuple(a))
        yaw = math.degrees(math.atan2(c[0] - a[0], c[2] - a[2]))
        baixo = min(self.fundo(a[0] + (c[0] - a[0]) * t + e * (c[2] - a[2]) / L, a[2] + (c[2] - a[2]) * t - e * (c[0] - a[0]) / L) for t in np.linspace(0, 1, 9) for e in (-w / 2 - 0.6, w / 2 + 0.6))
        b = self.lugar((a[0] + c[0]) / 2, (a[2] + c[2]) / 2)
        m, fundo = w / 2, min(baixo, a[1]) - 0.6 - a[1]
        with b.frame(a[0], a[1], a[2], yaw):
            for i in range(n):
                y, z = h * (i + 1), r * i
                b.k.quad((-m, y - h - 0.01, z), (-m, y - 0.05, z), (m, y - 0.05, z), (m, y - h - 0.01, z), lado)
                b.k.tijolo(-m, y - 0.05, z - 0.035, m, y, z + r + 0.01, cor, sem='f')
                if not muro:
                    for s in (-1, 1):
                        q = [(s * m, fundo, z), (s * m, y - 0.02, z), (s * m, y - 0.02, z + r), (s * m, fundo, z + r)]
                        b.k.quad(*(q if s > 0 else q[::-1]), lado)
            for z0, y0, z1, y1 in ((-r, 0.0, L - r, alto), (L - r, alto, L + 0.02, alto)): b.x.quad((m, y0, z0), (-m, y0, z0), (-m, y1, z1), (m, y1, z1), 'Concrete')
            if muro:
                b.k.quad((-m, -0.03, 0), (m, -0.03, 0), (m, alto - 0.03, L), (-m, alto - 0.03, L), lado)
                e, sobe = 0.34, muro
                for s in (-1, 1):
                    x0, x1 = sorted((s * m, s * (m + e)))
                    perfil = [(-r - 0.1, sobe), (0.0, sobe + h), (L - r, sobe + alto), (L + 0.1, sobe + alto)]
                    for (z0, y0), (z1, y1) in zip(perfil, perfil[1:]):
                        for x, g in ((x0, -1), (x1, 1)):
                            q = [(x, fundo, z0), (x, y0, z0), (x, y1, z1), (x, fundo, z1)]
                            b.k.quad(*(q if g > 0 else q[::-1]), self.arrimo)
                        c0, c1 = x0 - 0.05, x1 + 0.05
                        t = [(c0, z0, y0), (c1, z0, y0), (c1, z1, y1), (c0, z1, y1)]
                        b.k.quad(*[(x, y + 0.11, z) for x, z, y in t[::-1]], 'CastleStoneLight')
                        b.k.quad(*[(x, y, z) for x, z, y in t], 'CastleStoneLight')
                        for x, g in ((c0, -1), (c1, 1)):
                            q = [(x, y0, z0), (x, y0 + 0.11, z0), (x, y1 + 0.11, z1), (x, y1, z1)]
                            b.k.quad(*(q if g > 0 else q[::-1]), 'CastleStoneLight')
                        b.casco([(x, y, z) for x in (x0, x1) for z, y in ((z0, y0 + 0.11), (z1, y1 + 0.11), (z0, y0 - 1.2), (z1, y1 - 1.2))])
                    for (z, y), g in ((perfil[0], -1), (perfil[-1], 1)):
                        q = [(x0, fundo, z), (x1, fundo, z), (x1, y + 0.11, z), (x0, y + 0.11, z)]
                        b.k.quad(*(q if g > 0 else q[::-1]), self.arrimo)
        if guarda:
            u = np.array((c[0] - a[0], c[2] - a[2])) / L
            lat = np.array((u[1], -u[0]))
            for s in (-1, 1): guardas(b, [[Vector((a[0] + u[0] * z + lat[0] * s * (m - 0.12), a[1] + y, a[2] + u[1] * z + lat[1] * s * (m - 0.12))) for z, y in ((0.02, h), (L - r, alto), (L, alto))]], guarda)

    def dono_em(self, x, z):
        melhor, peso = None, -1.0
        for i, f in enumerate(self.formas):
            if not f.tem(np.array([x]), np.array([z]))[0]: continue
            p = 20.0 if f.tipo == 'escada' else 15.0 if f.tipo in ('furo', 'canteiro') else self.grupos[f.grupo]['ordem']
            if p > peso: melhor, peso = f, p
        return melhor

    def topo(self, x, z):
        y = float(self.topos(np.array([float(x)]), np.array([float(z)]))[0])
        return self.solo(x, z) if y != y else y

    def pinta(self, pts, w, cor, traco=0.0, vao=0.0, onde=None):
        p = np.array([q[:2] for q in pts], float)
        s, n = comprimento(p), normais(p)
        cortes = np.unique(np.concatenate((s, np.arange(0, s[-1], 1.4)) if not traco else (s, np.arange(0, s[-1], traco + vao), np.arange(traco, s[-1], traco + vao))))
        em = lambda t: (np.array([np.interp(t, s, p[:, k]) for k in (0, 1)]), np.array([np.interp(t, s, n[:, k]) for k in (0, 1)]))
        for s0, s1 in zip(cortes, cortes[1:]):
            m = (s0 + s1) / 2
            if s1 - s0 < 0.05 or traco and m % (traco + vao) > traco: continue
            (a, na), (c, nc) = em(s0), em(s1)
            if onde and not all(onde(*q) for q in (a, c, (a + c) / 2)): continue
            q = [(a - na * w / 2), (a + na * w / 2), (c + nc * w / 2), (c - nc * w / 2)]
            self.lugar(*a).d.pol([(k[0], self.topo(*k) + 0.009, k[1]) for k in (q if ABISMO_base.giro_pol([tuple(k) for k in q]) < 0 else q[::-1])], cor)

    def pinta_faixa(self, f, tipo):
        outros = [q for q in self.formas if q is not f and q.grupo == f.grupo and q.tipo in ('fita', 'praca')]
        so_minha = lambda x, z: self.dono_em(x, z) is not None and self.dono_em(x, z).grupo == f.grupo and not any(q.tem(np.array([x]), np.array([z]))[0] or distancia(q.bordas(), np.array([x]), np.array([z]))[0] < 1.2 for q in outros)
        if tipo in ('centro', 'estrada'): self.pinta(f.eixo[:, :2], 0.18, 'ClothYellow', 3.0, 4.5, so_minha)
        if tipo in ('bordas', 'estrada'):
            for s in (-1, 1): self.pinta(f.eixo[:, :2] + f.lados * s * (f.w / 2 - 0.38), 0.16, 'ClothWhite', 0, 0, so_minha)

    def pedestre(self, x, z, larg, yaw=0.0, comp=2.8):
        n, a = max(2, round(larg / 0.95)), math.radians(yaw)
        for i in range(n):
            u = -larg / 2 + (i + 0.5) * larg / n
            px, pz = x + u * math.cos(a), z - u * math.sin(a)
            self.risca([(px - math.sin(a) * comp / 2, pz - math.cos(a) * comp / 2), (px + math.sin(a) * comp / 2, pz + math.cos(a) * comp / 2)], 0.46)

    def confere_pontas(self):
        for f, qual, nome in self.pontas:
            p, q = (f.eixo[0, :2], f.eixo[1, :2]) if qual == 0 else (f.eixo[-1, :2], f.eixo[-2, :2])
            d = (p - q) / np.hypot(*(p - q))
            x, z = np.array([(p + d * k)[0] for k in (0.3, -0.3)]), np.array([(p + d * k)[1] for k in (0.3, -0.3)])
            irmas = lambda o_: o_ is f or o_.eixo is not None and len(o_.eixo) == len(f.eixo) and np.allclose(o_.eixo, f.eixo)
            if any(o_.tem(x, z).any() for o_ in self.formas if not irmas(o_)): continue
            if any(math.hypot(p[0] - a, p[1] - b) < r for a, b, r in self.chegadas): continue
            perto = min((float(distancia(o_.bordas(), p[:1], p[1:])[0]) for o_ in self.formas if not irmas(o_)), default=99.0)
            self.o.erro('CAMINHO SOLTO (5): a ponta de', nome, 'em (%.1f %.1f) nao encosta em nada; o piso mais perto esta a %.1f m' % (*p, perto))
        for f in self.formas:
            if f.eixo is None or f.y is None: continue
            rampa = np.abs(np.diff(f.eixo[:, 2])) / np.maximum(np.diff(f.s), 1e-6)
            if rampa.max() > 0.32: self.o.erro('RAMPA INGREME (13):', f.nome, 'sobe %.0f%% perto de (%.1f %.1f); use chao.escada' % (rampa.max() * 100, *f.eixo[int(rampa.argmax()), :2]))
