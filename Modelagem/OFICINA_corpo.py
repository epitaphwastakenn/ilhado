from OFICINA_acervo import *
from ABISMO_vaos import acaba, caminho_vao, moldura_de, vao_de
from ABISMO_obra import telhado, cone, piramide, remate, tesoura
from OFICINA_escada import Lances, balaustrada, junta_guardas, meios_de, rumo_de, vira
import numpy as np
from bisect import bisect_right

estilos.update({
    'concreto': dict(base='Concrete', tons=('Concrete', 'ConcreteDark'), raros=('StoneDust',), topo='ConcreteDark', moldura='SteelGrayDark', vao='ConcreteDark', fiada=1.6, pedra=(1.6, 3.2), tinta=0.0, relevo=0.0, alto=0.02, juntas=(2.4, 1.7, 0.035, 0.01, 'ConcreteDark')),
    'mer_claro': dict(base='PlasterCream', tons=('PlasterCream', 'PlasterWhite'), raros=('PlasterWhite',), topo='ConcreteDark', moldura='SteelGrayDark', vao='SteelGrayDark', fiada=1.6, pedra=(1.2, 2.4), tinta=0.0, relevo=0.0, alto=0.02),
    'azulejo': dict(base='LabWhite', tons=('LabWhite', 'Marble'), raros=('Marble',), topo='SteelGrayDark', moldura='SteelGrayLight', vao='SteelGrayLight', fiada=0.5, pedra=(0.5, 0.5), tinta=0.0, relevo=0.0, alto=0.02),
    'chapa': dict(base='MetalPlate', tons=('MetalPlate', 'SteelGrayLight'), raros=('MetalPlateDark',), topo='MetalPlateDark', moldura='MetalPlateDark', vao='MetalPlateDark', fiada=1.2, pedra=(1.2, 2.4), tinta=0.0, relevo=0.0, alto=0.03, juntas=(0.6, 0, 0.09, 0.03, 'SteelGrayLight')),
    'rocha': dict(base='CavernRock', tons=('SlateDark', 'CavernRockLight', 'CavernRock'), raros=('CavernRockDark',), topo='CavernRock', moldura='WoodDark', vao='CavernRock', fiada=0.9, pedra=(0.9, 2.2), tinta=0.3, relevo=0.35, alto=0.1)})
pisos.update({
    'concreto': dict(lado=(2.0, 2.0), tons=('ConcreteDark', 'Concrete'), chance=0.0),
    'vinil': dict(lado=(1.0, 1.0), xadrez=('FloorTile', 'Concrete'), falta=0.0),
    'grade': dict(lado=(1.0, 0.5), tons=('SteelGrayDark', 'MetalPlateDark'), chance=1.0)})
for q in [q for q in estilos if q.startswith('reboco')]: estilos[q] = dict(estilos[q], relevo=0.0, tinta=0.0)
estilos['cripta'] = dict(estilos['cripta'], raros=('CavernRock',))
estilos['rocha_lisa'] = dict(estilos['rocha'], relevo=0.0, tinta=0.0)
cor_piso = {'laje': 'CastleStoneDark', 'lajota': 'CastleStone', 'nobre': 'CastleStoneLight', 'xadrez': 'CastleStone', 'tabua': 'PlankDark', 'cripta': 'CavernRockLight', 'patio': 'CastleStoneDark', 'concreto': 'Concrete', 'vinil': 'FloorTile', 'grade': 'MetalPlate'}
borda_piso = {'tabua': 'WoodDark', 'laje': 'CastleStone', 'patio': 'CastleStone', 'cripta': 'CastleStoneDark', 'nobre': 'CastleStone', 'concreto': 'SteelGrayDark', 'vinil': 'SteelGrayDark', 'grade': 'SteelGrayDark'}
materiais_escada = {'pedra': ('CastleStoneLight', 'CastleStone'), 'madeira': ('PlankLight', 'WoodDark'), 'ferro': ('MetalPlate', 'MetalPlateDark'), 'concreto': ('Concrete', 'ConcreteDark')}
espelho, piso_degrau, folga_cabeca, pe_porta = 0.19, 0.3, 2.4, 1.1
lados_ret = {'n': (1, 1), 's': (1, -1), 'l': (0, 1), 'o': (0, -1)}
giros = {'n': 0, 'l': 90, 's': 180, 'o': -90}
eps = 0.0015


def unicos(v, tol=1e-4):
    v = sorted(v)
    return [q for i, q in enumerate(v) if i == 0 or q - v[i - 1] > tol]


def retangulos(m):
    ii, jj = np.where(m.any(axis=1))[0], np.where(m.any(axis=0))[0]
    if not len(ii): return []
    if m.shape != (ii[-1] - ii[0] + 1, jj[-1] - jj[0] + 1): return [(a + int(ii[0]), b + int(ii[0]), c + int(jj[0]), d + int(jj[0])) for a, b, c, d in retangulos(m[ii[0]:ii[-1] + 1, jj[0]:jj[-1] + 1])]
    m = m.copy()
    saida = []
    for i in range(m.shape[0]):
        j = 0
        while j < m.shape[1]:
            if not m[i, j]:
                j += 1
                continue
            j1 = j
            while j1 + 1 < m.shape[1] and m[i, j1 + 1]: j1 += 1
            i1 = i
            while i1 + 1 < m.shape[0] and m[i1 + 1, j:j1 + 1].all(): i1 += 1
            m[i:i1 + 1, j:j1 + 1] = False
            saida.append((i, i1 + 1, j, j1 + 1))
            j = j1 + 1
    return saida


class Sala:
    def __init__(self, corpo, nome, caixa, y, h, op):
        self.c, self.nome, self.caixa, self.y, self.h, self.op = corpo, nome, caixa, y, h, op
        self.ceu = op.get('ceu', False)
        self.bloco = '%s_%s' % (corpo.nome, nome)
        self.id = 0

    @property
    def centro(self): return self.c.meio(self.caixa)

    def poe(self, nome, x, z, yaw=0, y=0.0, **op): return self.c.obra.item(self, nome, x, self.y + y, z, yaw, **op)

    def encosta(self, nome, lado, u=None, y=0.0, folga=0.024, **op):
        p = acervo[nome]
        costas = 0.0 if p.onde == 'parede' else p.d / 2
        if self.c.polar:
            r = self.caixa[3] * math.cos(math.pi / self.c.n) - costas - folga
            a = float(lado)
            return self.poe(nome, math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r, a + 180, y, **op)
        x0, x1, z0, z1 = self.caixa
        eixo, sinal = lados_ret[lado]
        if u is None: u = (x0 + x1) / 2 if eixo else (z0 + z1) / 2
        d = costas + folga
        x, z = (u, z1 - d if sinal > 0 else z0 + d) if eixo else (x1 - d if sinal > 0 else x0 + d, u)
        return self.poe(nome, x, z, giros[lado] + 180, y, **op)

    def canto(self, nome, qual, lado=None, **op):
        x0, x1, z0, z1 = self.caixa
        p = acervo[nome]
        ns, lo = qual[0], qual[1]
        lado = lado or ns
        if lado in 'ns': return self.encosta(nome, lado, x1 - p.w / 2 - 0.02 if lo == 'l' else x0 + p.w / 2 + 0.02, **op)
        return self.encosta(nome, lado, z1 - p.w / 2 - 0.02 if ns == 'n' else z0 + p.w / 2 + 0.02, **op)

    def teto(self, nome, x=None, z=None, yaw=0, **op):
        c = self.centro
        return self.c.obra.item(self, nome, c[0] if x is None else x, self.y + self.h, c[1] if z is None else z, yaw, **op)

    def caixa_saque(self, tipo, lado, u=None): return self.c.obra.caixa(self, tipo, *self.junto(lado, u, 0.5), giros[lado] + 180 if not self.c.polar else float(lado) + 180)

    def junto(self, lado, u, d):
        if self.c.polar:
            r, a = self.caixa[3] * math.cos(math.pi / self.c.n) - d, math.radians(float(lado))
            return math.sin(a) * r, math.cos(a) * r
        x0, x1, z0, z1 = self.caixa
        eixo, sinal = lados_ret[lado]
        if u is None: u = (x0 + x1) / 2 if eixo else (z0 + z1) / 2
        return (u, z1 - d if sinal > 0 else z0 + d) if eixo else (x1 - d if sinal > 0 else x0 + d, u)

    def viga_lustre(self, nome, x, z, y=2.9, eixo=None, **op):
        x0, x1, z0, z1 = self.caixa
        eixo = eixo or ('z' if x1 - x0 > z1 - z0 else 'x')
        q = (x - 0.12, x + 0.12, z0, z1) if eixo == 'z' else (x0, x1, z - 0.12, z + 0.12)
        alto = self.y + y + 0.26
        for a0, a1, b0, b1, base, sobe, cume in self.c.tetos:
            if not (a0 < x < a1 and b0 < z < b1) or alto < base or cume == eixo: continue
            d = (alto - base + 0.1 * math.hypot(1, sobe)) / sobe
            q = (*q[:2], max(q[2], b0 + d), min(q[3], b1 - d)) if eixo == 'z' else (max(q[0], a0 + d), min(q[1], a1 - d), *q[2:])
        if any(a0 < x < a1 and b0 < z < b1 and abs(self.y + y - base + 0.05) < 0.02 for a0, a1, b0, b1, base, *_ in self.c.tetos): y += 0.03
        self.c.solido(*q, self.y + y, alto, 'WoodDark')
        return self.poe(nome, x, z, 0, y, **op)

    def lareira(self, lado, u=None, ate=None, nome='lareira_pedra', fumaca=True, **op):
        x0, x1, z0, z1 = self.caixa
        eixo, sinal = lados_ret[lado]
        if u is None: u = (x0 + x1) / 2 if eixo else (z0 + z1) / 2
        ate = ate or self.y + self.h + 3.0
        borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado] + sinal * self.c.te
        faixa = sorted((borda - sinal * 0.05, borda + sinal * 0.65))
        for meia, a, b in ((0.85, -1.4, self.y + 2.2), (0.6, self.y + 2.2, ate), (0.7, ate, ate + 0.22)): self.c.solido(*((u - meia, u + meia, *faixa) if eixo else (*faixa, u - meia, u + meia)), a, b, 'CastleStone' if b != ate + 0.22 else 'CastleStoneDark', fora=True)
        meio = sum(faixa) / 2
        if fumaca: self.c.obra.ponto(self, 'fumaca', '', u if eixo else meio, ate + 0.25, meio if eixo else u, 0, 0.45, 7)
        return self.encosta(nome, lado, u, **op)

    def posto(self, x, z, yaw=0, quem='armadura_oca', coleira=12): self.c.obra.ponto(self, 'posto', quem, x, self.y, z, yaw, coleira)

    def saque(self, x, z, tag='General', espaco=0.6, yaw=0): self.c.obra.ponto(self, 'saque', tag, x, self.y, z, yaw, espaco, 0)

    def luz(self, x, y, z, cor='TorchGlow', alcance=9.0, forca=2.0): self.c.obra.luzes.append((self.c, x, self.y + y, z, cor, alcance, forca))


class Corpo:
    acesas = 0.3

    def __init__(self, obra, nome, x, z, y, yaw, fora, te, polar, n, **op):
        self.obra, self.nome, self.x, self.z, self.y0, self.yaw, self.fora, self.te, self.polar, self.n = obra, nome, x, z, y, yaw, fora, te, polar, n
        self.frisos, self.tetos = [], []
        self.op, self.salas, self.escadas, self.telhados, self.guardas, self.rampas, self.colunas = op, {}, [], [], [], [], []
        self.massas, self.relevos, self.vazios, self.cheios, self.abertos, self.degraus, self.cortes, self.finais, self.base = [], [], [], [], [], [], [], [], []
        self.marcos_a = [360.0 * (i + 0.5) / n for i in range(n)] if polar else []
        self.facetas = [(360.0 * (i - 0.5) / n, 360.0 * (i + 0.5) / n, 360.0 * i / n) for i in range(n)] if polar else []
        self.aber, self.b = [], bloco(nome)
        self.tags = {1: None}
        self.S, self.lugar = None, None

    def erro(self, *t): self.obra.erro(self.nome, *t)

    @property
    def volta(self):
        lugar = (self.x, self.y0, self.z, self.yaw)
        if self.lugar != lugar: self.lugar, self.inversa = lugar, at(*lugar).inverted()
        return self.inversa

    def meio(self, cx): return (0.0, 0.0) if self.polar else ((cx[0] + cx[1]) / 2, (cx[2] + cx[3]) / 2)

    def rho(self, a):
        p = 360.0 / self.n
        d = (a + p / 2) % p - p / 2
        return math.cos(math.pi / self.n) / math.cos(math.radians(d))

    def pos(self, a, b):
        if not self.polar: return a, b
        r = b * self.rho(a)
        return math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r

    def inverso(self, x, z):
        if not self.polar: return x, z
        a = math.degrees(math.atan2(x, z)) % 360
        return a, math.hypot(x, z) / self.rho(a)

    def quadro(self, x=0, y=0, z=0, yaw=0):
        self.b.pilha.append(self.b.pilha[-1] @ at(self.x, self.y0, self.z, self.yaw) @ at(x, y, z, yaw))
        return self.b

    def mundo(self, x, y, z):
        q = at(self.x, self.y0, self.z, self.yaw) @ Vector((x, y, z))
        return q.x, q.y, q.z

    def tag(self, nome, *dados):
        for k, v in self.tags.items():
            if v == (nome, *dados): return k
        k = len(self.tags) + 1
        self.tags[k] = (nome, *dados)
        return k

    def sala(self, nome, x0, x1, z0, z1, y=0.0, h=3.4, piso='tabua', parede='reboco', teto='PlasterCream', laje=0.5, fundo=None, cobre=0.5, ceu=False, vigas=None, **op):
        if nome in self.salas: raise ValueError('sala repetida ' + nome)
        s = Sala(self, nome, (x0, x1, z0, z1), y, h, dict(op, piso=piso, parede=parede, teto=teto, ceu=ceu, vigas=vigas, cobre=cobre))
        s.id = len(self.salas) + 1
        self.salas[nome] = s
        base = y - (fundo if fundo is not None else max(1.4, laje) if y < 0.6 and not self.op.get('alto') else laje)
        if ceu:
            m, sob = op.get('borda', 0.0), op.get('sob')
            (self.base if sob else self.massas).append(((x0 - m, x1 + m, z0 - m, z1 + m, base, y), 1))
            (self.base if sob else self.vazios).append(((x0, x1, z0, z1, y, y + 2.8), -s.id))
            return s
        if h < 2.6: self.erro('sala', nome, 'baixa demais: %.2f (minimo 2.6)' % h)
        t = self.te
        self.massas.append(((x0, x1, max(0.0, z0 - t) if self.polar else z0 - t, z1 + t, base, y + h + cobre) if self.polar else (x0 - t, x1 + t, z0 - t, z1 + t, base, y + h + cobre), 1))
        self.vazios.append(((x0, x1, z0, z1, y, y + h), -s.id))
        if not self.polar and min(x1 - x0, z1 - z0) < 2.0: self.erro('sala', nome, 'estreita: %.1f x %.1f (minimo 2)' % (x1 - x0, z1 - z0))
        return s

    def disco(self, nome, r, y=0.0, h=3.6, r0=0.0, **op):
        s = self.sala(nome, 0.0, 360.0, r0, r, y, h, **op)
        return s

    def solido(self, x0, x1, z0, z1, y0, y1, cor=None, fora=False): (self.relevos if fora else self.cheios).append(((x0, x1, z0, z1, y0, y1), self.tag('cor', cor, *(('fora',) if fora else ())) if cor else 1))

    def vazio(self, x0, x1, z0, z1, y0, y1, sala=None): self.cortes.append(((x0, x1, z0, z1, y0, y1), -(sala.id if sala else 999)))

    def soco(self, x0, x1, z0, z1, y0=-1.4, y1=0.55, sai=0.12):
        t = self.te + sai
        self.relevos.append(((x0, x1, max(0.0, z0 - t), z1 + t, y0, y1) if self.polar else (x0 - t, x1 + t, z0 - t, z1 + t, y0, y1), self.tag('cor', self.op.get('cor_soco', 'CastleStoneDark'), 'fora')))

    def friso(self, *medidas, **op): self.frisos.append((medidas, op))

    def levanta_friso(self, x0, x1, z0, z1, y, alto=0.24, sai=0.1, cor='CastleStoneLight'):
        for a0, a1, b0, b1, base, sobe, _ in self.tetos:
            if abs(y - base) < 0.4 and min(x1 + 0.1, a1) - max(x0 - 0.1, a0) > 0.1 and min(z1 + 0.1, b1) - max(z0 - 0.1, b0) > 0.1:
                sai = min(sai, 0.13)
                y = min(y, base - sobe * (sai - 0.07) - 0.03)
        t = self.te + sai
        self.relevos.append(((x0, x1, max(0.0, z0 - t), z1 + t, y - alto, y) if self.polar else (x0 - t, x1 + t, z0 - t, z1 + t, y - alto, y), self.tag('cor', cor, 'fora')))

    def pinta(self, listas, menos=()):
        ops = [q for lista in listas for q in lista]
        A = unicos([v for (a0, a1, *_), _ in ops for v in (a0, a1)] + ([0.0, 360.0] + self.marcos_a if self.polar else []))
        B = unicos([v for (_, _, b0, b1, _, _), _ in ops for v in (b0, b1)])
        Y = unicos([v for (*_, y0, y1), _ in ops for v in (y0, y1)])
        self.A, self.B, self.Y = (np.array(q) for q in (A, B, Y))
        self.listas = [q.tolist() for q in (self.A, self.B, self.Y)]
        S = np.zeros((len(A) - 1, len(B) - 1, len(Y) - 1), np.int32)
        faixa = lambda eixo, p, q: slice(int(np.searchsorted(eixo, p - 1e-4)), int(np.searchsorted(eixo, q - 1e-4)))
        for (a0, a1, b0, b1, y0, y1), v in ops:
            if v not in menos: S[faixa(self.A, a0, a1), faixa(self.B, b0, b1), faixa(self.Y, y0, y1)] = v
        self.S = S

    def em(self, x, y, z):
        A, B, Y = self.listas
        if not Y[0] <= y < Y[-1] or self.polar and math.hypot(x, z) >= B[-1]: return 0
        a, b = self.inverso(x, z)
        if not (A[0] <= a < A[-1] and B[0] <= b < B[-1]): return 0
        return int(self.S[bisect_right(A, a) - 1, bisect_right(B, b) - 1, bisect_right(Y, y) - 1])

    def porta(self, de, para, lado, u=None, w=1.3, h=2.5, tipo='porta', folha=True, y=0.0, **op):
        if w < 1.2: self.erro('porta', de, para, 'estreita: %.2f (minimo 1.2)' % w)
        if h < 2.4: self.erro('porta', de, para, 'baixa: %.2f (minimo 2.4)' % h)
        if folha and tipo != 'porta': self.erro('porta', de, para, 'folha so em tipo porta (reta); arco fica aberto')
        self.aber.append(dict(de=de, para=para, lado=lado, u=u, w=w, lo=y, hi=y + h, tipo=tipo, folha=folha, passagem=True, **op))

    def abre(self, de, para, lado, u=None, w=2.4, h=2.8, tipo='arco', **op): self.porta(de, para, lado, u, w, h, tipo, False, **op)

    def janela(self, de, lado, u=None, w=1.4, h=1.5, y=0.95, tipo='janela', para='fora', **op): self.aber.append(dict(de=de, para=para, lado=lado, u=u, w=w, lo=y, hi=y + h, tipo=tipo, folha=False, passagem=False, **op))

    def janela_livre(self, de, angs, w=1.2, h=1.8, y=1.0, menos=(), vira=1, **op):
        s, passo_ = self.salas[de], 360 / self.n
        meia = math.degrees(math.atan2(w / 2, s.caixa[3])) + 3
        longe = lambda a, b: abs((a - b + 180) % 360 - 180)

        def serve(a):
            if any(longe(a, q) < 1 for q in menos) or any(f['de'] == de and longe(a, float(f['lado'])) < 1 for f in self.aber): return False
            for e in self.escadas:
                if e['forma'] != 'curva' or e['de'] is not s: continue
                for i in range(e['n'] - 1):
                    if e['y0'] + (i + 1) * e['r'] > s.y + y - 0.1 and longe(a, e['ang'] + e['sentido'] * (i + 0.5) * e['passo']) < meia + e['passo'] / 2: return False
            return True
        for a in angs:
            livre = next((q % 360 for k in range(self.n // 2 + 1) for q in (a + vira * k * passo_, a - vira * k * passo_) if serve(q)), None)
            if livre is not None: self.janela(de, livre, w=w, h=h, y=y, **op)

    def escada(self, de, para, x, z, rumo, w=1.6, forma='reta', material='pedra', vira='d', guarda='madeira', vao=0.0, piso=piso_degrau, degraus=None, nucleo=0.24, arcos=(), solta=False):
        d, p = self.salas[de] if de != 'fora' else None, self.salas[para]
        y0, y1 = d.y if d else 0.0, p.y
        if w < 1.4: self.erro('escada', de, para, 'estreita: %.2f (minimo 1.4)' % w)
        n = degraus or max(2, math.ceil((y1 - y0) / espelho - 1e-6))
        if vao and vao < 1.2: self.erro('escada', de, para, 'poco aberto estreito: %.2f (minimo 1.2)' % vao)
        self.escadas.append(dict(p=piso, vao=vao, g=vao or nucleo, arcos=arcos, de=d, para=p, x=x, z=z, rumo=rumo, w=w, forma=forma, material=material, vira=vira, guarda=guarda, n=n, r=(y1 - y0) / n, y0=y0, y1=y1, solta=solta))

    def curva(self, de, para, ang, sentido=1, w=1.5, material='pedra', guarda='madeira'):
        d, p = self.salas[de], self.salas[para]
        n = max(2, math.ceil((p.y - d.y) / espelho - 1e-6))
        r1 = d.caixa[3]
        passo_ = math.degrees(piso_degrau / (r1 - w / 2))
        self.escadas.append(dict(de=d, para=p, ang=ang, sentido=sentido, w=w, forma='curva', material=material, guarda=guarda, n=n, r=(p.y - d.y) / n, y0=d.y, y1=p.y, passo=passo_, r1=r1, r0=r1 - w))
        return ang + sentido * passo_ * (n - 1)

    def levanta_escada(self, e):
        if e['forma'] == 'curva': return self.levanta_curva(e)
        eixo, sinal = lados_ret[e['rumo']]
        ux, uz = (0, sinal) if eixo else (sinal, 0)
        tx, tz = uz, -ux
        w, n, r, p, y0, y1 = e['w'], e['n'], e['r'], e['p'], e['y0'], e['y1']
        x, z = e['x'], e['z']
        ponto = lambda s, t: (x + ux * s + tx * t, z + uz * s + tz * t)
        e['ponto'] = ponto
        t0, t1 = -w / 2, w / 2
        fim = (n - 1) * p
        cima = e['para'].y
        if not e['de'] and e['forma'] == 'reta':
            falta = next((g * 0.01 for g in range(71) if self.em(*(lambda q: (q[0], cima - 0.12, q[1]))(ponto(fim + g * 0.01 + 0.012, 0))) > 0), None)
            if falta is None: self.erro('ESCADA COM VAO (13):', 'fora', e['para'].nome, 'acaba a mais de 0.7 m do piso onde deveria chegar')
            elif falta > 0: x, z = x + ux * falta, z + uz * falta
        teto = (e['de'].y + e['de'].h) if e['de'] else None
        cheio = self.tag('degrau', e['material'])

        def cx(s0, s1, a, b, ya, yb):
            q, v = ponto(s0, a), ponto(s1, b)
            return min(q[0], v[0]), max(q[0], v[0]), min(q[1], v[1]), max(q[1], v[1]), ya, yb
        if e['de'] and e['forma'] == 'reta':
            for lado in (-1, 1):
                for s in (0.6,):
                    base = lado * w / 2
                    for g in (0.1, 0.25, 0.45, 0.6):
                        q = ponto(fim * 0.5, base + lado * g)
                        if self.em(q[0], y0 + 1.0, q[1]) > 0:
                            q0 = ponto(fim * 0.5, base + lado * 0.004)
                            if self.em(q0[0], y0 + 1.0, q0[1]) <= 0:
                                alvo = next(g0 * 0.01 for g0 in range(1, 62) if self.em(*(lambda v: (v[0], y0 + 1.0, v[1]))(ponto(fim * 0.5, base + lado * g0 * 0.01))) > 0)
                                if lado > 0: t1 = w / 2 + alvo - 0.01
                                else: t0 = -w / 2 - alvo + 0.01
                            break
        lances = []
        if e['forma'] == 'reta':
            if e['de'] and teto < cima: self.abertos.append((cx(max(0.0, self.inicio_furo(n, r, y0, teto) * p), fim, t0, t1, teto, cima), -999))
            for i in range(n - 1): self.degrau(cx(i * p, (i + 1) * p, t0, t1, 0, 0), y0 + (i + 1) * r, y0, cheio, e)
            lances.append((0, fim, 1, t0, t1, y0, r))
            e['comeco'], e['chegada'] = (0.0, (t0 + t1) / 2, -1), (fim, (t0 + t1) / 2, 1)
            e['caixa'] = cx(0, fim, t0, t1, y0, y1)
            furo_s = (self.inicio_furo(n, r, y0, teto) * p, fim) if e['de'] and teto < cima and self.inicio_furo(n, r, y0, teto) < n - 1 else None
        else:
            v = 1 if e['vira'] == 'd' else -1
            n1 = (n + 1) // 2
            n2 = n - n1
            L1 = (n1 - 1) * p
            g = e['g']
            a = (-w / 2, w / 2)
            c = tuple(sorted((v * (w / 2 + g), v * (w * 1.5 + g))))
            volta = L1 - (n2 - 1) * p
            meio_s, meio_t = L1 * 0.5, v * (w / 2 + g / 2)
            ate_parede = lambda s, t, ds, dt: next((q * 0.01 for q in range(1, 90) if self.em(*(lambda k: (k[0], y0 + 1.0, k[1]))(ponto(s + ds * q * 0.01, t + dt * q * 0.01))) > 0), 0.0) if e['de'] else 0.0
            ga, gc, gf = (max(0.0, q - 0.01) for q in (ate_parede(meio_s, -v * w / 2, 0, -v), ate_parede(meio_s, v * (w * 1.5 + g), 0, v), ate_parede(L1 + w, meio_t, 1, 0)))
            meio_c = (c[0] + c[1]) / 2
            a = (a[0] - ga, a[1]) if v > 0 else (a[0], a[1] + ga)
            c = (c[0], c[1] + gc) if v > 0 else (c[0] - gc, c[1])
            fundo = L1 + w + gf
            tudo = (min(a[0], c[0]), max(a[1], c[1]))
            ym = y0 + n1 * r
            if e['de']: self.abertos.append((cx(min(volta, 0.0) if volta < 0 else volta, fundo, *tudo, teto, cima), -999))
            for i in range(n1 - 1): self.degrau(cx(i * p, (i + 1) * p, *a, 0, 0), y0 + (i + 1) * r, y0, cheio, e)
            self.degrau(cx(L1, fundo, *tudo, 0, 0), ym, y0, cheio, e)
            for i in range(n2 - 1): self.degrau(cx(L1 - (i + 1) * p, L1 - i * p, *c, 0, 0), ym + (i + 1) * r, y0, cheio, e)
            esp = tuple(sorted((v * w / 2, v * (w / 2 + g))))
            segue = any(q['de'] is e['para'] and q['forma'] == 'U' and q['g'] == g and math.hypot(q['x'] - x, q['z'] - z) < 0.8 for q in self.escadas)
            e['segue'], ini = segue, max(0.0, volta) if volta > -0.4 else 0.0
            if e['vao']:
                k, e['pilar'], e['pilares'] = 0.36, 0.36, []
                la, lc = lambda q: y0 + r + q / p * r, lambda q: ym + r + (L1 - q) / p * r
                partes = max(1, round(L1 / 5.4))
                e['partes'] = [(ini + (L1 - k - ini) * i / partes, ini + (L1 - k - ini) * i / partes + k) for i in range(partes + 1)]
                for i, (s0, s1) in enumerate(e['partes']):
                    for t_, linha in ((v * w / 2, la), (v * (w / 2 + g - k), lc)):
                        faixa = tuple(sorted((t_, t_ + v * k)))
                        alto = y1 if segue else y1 + 1.12 if i == 0 else ym + 1.12 if i == partes else linha(s0) + 1.12
                        nasce = (y1 + r if i == 0 and linha is la else ym if i == partes else linha(s0)) - 1.31
                        e['pilares'].append(((s0, s1, *faixa), alto, nasce))
                        self.finais.append((cx(s0, s1, *faixa, y0, alto), self.tag('cor', self.op.get('cor_pilar', 'CastleStone'))))
            elif segue: self.finais.append((cx(ini, L1, *esp, y0, y1), self.tag('muro', 'dentro')))
            else:
                self.finais.append((cx(ini, L1, *esp, y0, ym), self.tag('muro', 'dentro')))
                for i in range(n2 - 1): self.finais.append((cx(max(ini, L1 - (i + 1) * p), L1 - i * p, *esp, ym, ym + (i + 1) * r), self.tag('muro', 'dentro')))
            lances += [(0, L1, 1, *a, y0, r), (L1, volta, -1, *c, ym, r)]
            e['comeco'], e['chegada'] = (0.0, 0.0, -1), (volta, meio_c, -1)
            e['caixa'] = cx(min(0, volta), fundo, *tudo, y0, y1)
            furo_s = (volta, fundo)
            t0, t1 = tudo
        e['lances'], e['furo'], e['faixa'] = lances, furo_s, (t0, t1)
        for s, t, sg in (e['comeco'], e['chegada']):
            alto = y0 if (s, t, sg) == e['comeco'] else y1
            q = cx(s, s + sg * pe_porta, t - w / 2 + 0.02, t + w / 2 - 0.02, alto + 0.03, alto + 2.2)
            self.obra.passagens.append((self, q, 'escada %s-%s' % (e['de'].nome if e['de'] else 'fora', e['para'].nome), alto))
            if alto == y1: self.finais.append((cx(s, s + sg * 0.6, t - w / 2, t + w / 2, y1, y1 + 2.0), -e['para'].id))
            elif e['de'] and e['de'].ceu: self.finais.append((cx(s, s + sg * 0.6, t - w / 2, t + w / 2, y0, y0 + 2.0), -e['de'].id))
        if e['vao']: self.obra.duros += [(self, (*cx(q0, q1, *q2, 0, 0)[:4], y0, y1), 'escada') for q0, q1, q2 in ((0, L1, a), (volta, L1, c), (L1, fundo, tudo))]
        else: self.obra.duros.append((self, e['caixa'], 'escada'))

    def inicio_furo(self, n, r, y0, teto):
        for i in range(n):
            if teto - (y0 + (i + 1) * r) < folga_cabeca: return max(0, i - 1)
        return n

    def degrau(self, q, topo, y0, tag, e):
        x0, x1, z0, z1 = q[:4]
        meio_x, meio_z = (x0 + x1) / 2, (z0 + z1) / 2
        apoio = not e.get('solta') and (self.polar or e['de'] is None or self.em(meio_x, y0 - 0.06, meio_z) > 0 and not (e['forma'] == 'U' and e.get('solto')) and not any(c is self and k[0] < meio_x < k[1] and k[2] < meio_z < k[3] and k[4] < y0 - 0.1 < k[5] for c, k in self.obra.furos))
        base = y0 if apoio else topo - 0.6
        e['solto'] = e.get('solto', False) or not apoio
        self.degraus.append(((x0, x1, z0, z1, base, topo), tag))

    def levanta_curva(self, e):
        w, n, r, y0, y1, sg, p, a = e['w'], e['n'], e['r'], e['y0'], e['y1'], e['sentido'], e['passo'], e['ang']
        teto = e['de'].y + e['de'].h
        tag = self.tag('degrau', e['material'])
        r0, r1 = e['r0'], e['r1']

        def fatia(i, j):
            q0, q1 = sorted((a + sg * i * p, a + sg * j * p))
            k = math.floor(q0 / 360 + 1e-9) * 360
            q0, q1 = q0 - k, q1 - k
            return [(q0, q1)] if q1 <= 360 + 1e-6 else [(q0, 360.0), (0.0, q1 - 360)]
        ini = self.inicio_furo(n, r, y0, teto)
        if r0 < 1.0: self.erro('escada curva', e['de'].nome, 'torre pequena: raio interno %.2f (minimo 1.0 livre no meio)' % r0)
        if p * (n - 1) > 300: self.erro('escada curva', e['de'].nome, 'da mais de 300 graus')
        for i in range(ini, n - 1):
            for q in fatia(i, i + 1): self.abertos.append(((*q, r0, r1, teto, y1), -999))
        for i in range(n - 1):
            for q in fatia(i, i + 1): self.degraus.append(((*q, r0, r1, y0, y0 + (i + 1) * r), tag))
        fim = a + sg * (n - 1) * p
        e['fim'], e['ini'] = fim, a + sg * ini * p
        rm = (r0 + r1) / 2
        for ang, sinal, y in ((a, -sg, y0), (fim, sg, y1)):
            la = math.degrees(pe_porta / rm)
            meio = ang + sinal * (la / 2 + (1.5 if r0 < 1.7 else 0))
            x, z = self.pos(meio % 360, rm)
            self.obra.passagens_ob.append((self, x, z, w / 2 - 0.08, pe_porta / 2, meio + 90, y + 0.03, y + 2.2, 'escada'))
            for q0, q1 in [tuple(sorted((ang, ang + sinal * la)))]:
                k = math.floor(q0 / 360) * 360
                self.finais += [((u0, u1, r0 + 0.02, r1, y, y + 2.0), -(e['de'] if y == y0 else e['para']).id) for u0, u1 in ([(q0 - k, q1 - k)] if q1 - k <= 360 else [(q0 - k, 360.0), (0.0, q1 - k - 360)])]
        m = a + sg * p * (n - 1) / 2
        for i in range(n - 1):
            x, z = self.pos((a + sg * (i + 0.5) * p) % 360, rm)
            self.obra.duros_ob.append((self, x, z, w / 2 - 0.02, piso_degrau * 0.6, a + sg * (i + 0.5) * p + 90, y0, y1 + 0.02, 'escada'))

    def parapeito(self, sala, h=1.0, t=0.32, merlao=0.0, vao=0.9, cor=None, abre=(), merlao_em='nslo', lados='nslo'):
        sala.op['parapeito'] = dict(h=h, t=t, merlao=merlao, vao=vao, cor=cor, abre=list(abre), merlao_em=merlao_em, lados=lados)

    def levanta_parapeitos(self):
        for s in self.salas.values():
            q = s.op.get('parapeito')
            if not q: continue
            tag, t, y = self.tag('muro', 'fora') if not q['cor'] else self.tag('cor', q['cor']), q['t'], s.y
            if self.polar:
                r1 = s.caixa[3]
                self.cheios.append(((0.0, 360.0, r1 - t, r1, y, y + q['h']), tag))
                if q['merlao']:
                    m = max(4, round(math.tau * r1 / (q['merlao'] + q['vao'])))
                    larg = 360 / m * q['merlao'] / (q['merlao'] + q['vao'])
                    for i in range(m): self.cheios.append(((360 * i / m + 0.5, 360 * i / m + 0.5 + larg, r1 - t, r1, y + q['h'], y + q['h'] + 0.8), tag))
                continue
            x0, x1, z0, z1 = s.caixa
            for lado in q['lados']:
                eixo, sinal = lados_ret[lado]
                borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado]
                p0, p1 = (x0, x1) if eixo else (z0, z1)
                cortes = unicos([p0, p1] + [v for v in (self.A if eixo else self.B) if p0 < v < p1])
                livres = []
                for u0, u1 in zip(cortes, cortes[1:]):
                    m = (u0 + u1) / 2
                    fora = (m, borda + sinal * 0.05) if eixo else (borda + sinal * 0.05, m)
                    if self.em(fora[0], y + 0.5, fora[1]) == 0:
                        if livres and abs(livres[-1][1] - u0) < 1e-4: livres[-1][1] = u1
                        else: livres.append([u0, u1])
                for u0, u1 in livres:
                    cx = lambda a, b, ya, yb: (a, b, *sorted((borda, borda - sinal * t)), ya, yb) if eixo else (*sorted((borda, borda - sinal * t)), a, b, ya, yb)
                    self.cheios.append((cx(u0, u1, y, y + q['h']), tag))
                    if q['merlao'] and lado in q['merlao_em'] and u1 - u0 > q['merlao']:
                        m = max(1, round((u1 - u0 + q['vao']) / (q['merlao'] + q['vao'])))
                        passo_ = (u1 - u0 + q['vao']) / m
                        for i in range(m): self.cheios.append((cx(u0 + i * passo_, u0 + i * passo_ + passo_ - q['vao'], y + q['h'], y + q['h'] + 0.8), tag))
            for lado, u, w in q['abre']:
                eixo, sinal = lados_ret[lado]
                borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[lado]
                faixa = sorted((borda + sinal * 0.02, borda - sinal * (t + 0.02)))
                self.finais.append(((u - w / 2, u + w / 2, *faixa, y, y + 2.4) if eixo else (*faixa, u - w / 2, u + w / 2, y, y + 2.4), -s.id))

    def fura(self, f):
        s = self.salas[f['de']]
        lo, hi = s.y + f['lo'], s.y + f['hi']
        nome = '%s %s-%s' % ('porta' if f['passagem'] else 'janela', f['de'], f['para'])
        if not s.ceu and hi > s.y + s.h - 0.08: self.erro(nome, 'passa do teto da sala')
        if self.polar:
            a = float(f['lado'])
            fac = min(self.facetas, key=lambda q: abs((q[2] - a + 180) % 360 - 180))
            if abs((fac[2] - a + 180) % 360 - 180) > 0.5: self.erro(nome, 'angulo tem de ser multiplo de %.1f' % (360 / self.n))
            a, r = fac[2], s.caixa[3]
            larg = 2 * r * math.sin(math.pi / self.n)
            if f['w'] > larg - 0.3: self.erro(nome, 'larga demais para a faceta de %.2f' % larg)
            dentro = lambda d: self.S[self.idx(self.A, a % 360), self.idx(self.B, min(r + d, self.B[-1] - 1e-3)), self.idx(self.Y, (lo + hi) / 2)] if r + d < self.B[-1] else 0
        else:
            eixo, sinal = lados_ret[f['lado']]
            x0, x1, z0, z1 = s.caixa
            borda = {'n': z1, 's': z0, 'l': x1, 'o': x0}[f['lado']]
            p0, p1 = (x0, x1) if eixo else (z0, z1)
            u = f['u'] if f['u'] is not None else (p0 + p1) / 2
            if u - f['w'] / 2 < p0 + 0.05 or u + f['w'] / 2 > p1 - 0.05: self.erro(nome, 'sai da parede (u %.2f, parede de %.2f a %.2f)' % (u, p0, p1))
            meio = min((lo + hi) / 2, lo + 1.5)
            dentro = lambda d: self.em(*((u, meio, borda + sinal * d) if eixo else (borda + sinal * d, meio, u)))
        t = None
        for i in range(1, 180):
            if dentro(i * 0.01) <= 0:
                t = i * 0.01
                break
        if t is None: return self.erro(nome, 'nao acha o outro lado em 1.8 m')
        achou = dentro(t + 0.02)
        t = self.exata(t, s, f)
        quer = 0 if f['para'] == 'fora' else -self.salas[f['para']].id
        ceu = achou < 0 and achou > -999 and list(self.salas.values())[-achou - 1].ceu
        if achou != quer and not (f['para'] == 'fora' and ceu): self.erro(nome, 'do outro lado ha', 'fora' if achou == 0 else 'solido' if achou > 0 else list(self.salas.values())[-achou - 1].nome if achou > -999 else 'furo de escada')
        if t < 0.05: return self.erro(nome, 'nao ha parede ai')
        f = dict(f, t=t, y=s.y, lo=lo, hi=hi)
        if self.polar:
            meia = lambda rr: math.degrees(math.atan2(f['w'] / 2, rr * math.cos(math.pi / self.n)))
            f['a'], f['r'] = a, s.caixa[3]
            m = meia(f['r'] + t / 2)
            f['meia'] = m
            for q0, q1 in ([(a - m, a + m)] if a - m >= 0 else [(a - m + 360, 360.0), (0.0, a + m)]): self.finais.append(((q0, q1, f['r'], f['r'] + t, lo, hi), self.rotulo_vao(f)))
            if f['para'] == 'fora' and f['passagem'] and self.B[-1] > f['r'] + t + 0.01:
                g = m + 5
                for q0, q1 in ([(a - g, a + g)] if a - g >= 0 else [(a - g + 360, 360.0), (0.0, a + g)]): self.finais.append(((q0, q1, f['r'] + t, f['r'] + t + 0.4, lo, hi), 0))
            rr = f['r'] * math.cos(math.pi / self.n)
            x, z = math.sin(math.radians(a)), math.cos(math.radians(a))
            f['frente'] = (x * (rr + t / 2), z * (rr + t / 2), a)
            if f['passagem']:
                for d in (-pe_porta / 2, t + pe_porta / 2): self.obra.passagens_ob.append((self, x * (rr + d), z * (rr + d), f['w'] / 2 - 0.05, pe_porta / 2, a, lo + 0.03, min(hi, lo + 2.2), nome))
        else:
            faixa = sorted((borda, borda + sinal * t))
            if f['para'] == 'fora' and f['passagem']:
                fundo = max([0.0] + [d * 0.01 for d in range(1, 120) if self.em(*((u, lo + 0.15, borda + sinal * (t + d * 0.01)) if eixo else (borda + sinal * (t + d * 0.01), lo + 0.15, u))) > 0 and d < 40])
                if fundo:
                    extra = sorted((borda + sinal * t, borda + sinal * (t + fundo + 0.02)))
                    self.finais.append(((u - f['w'] / 2 - 0.3, u + f['w'] / 2 + 0.3, *extra, lo, hi) if eixo else (*extra, u - f['w'] / 2 - 0.3, u + f['w'] / 2 + 0.3, lo, hi), 0))
            self.finais.append(((u - f['w'] / 2, u + f['w'] / 2, *faixa, lo, hi) if eixo else (*faixa, u - f['w'] / 2, u + f['w'] / 2, lo, hi), self.rotulo_vao(f)))
            m = borda + sinal * t / 2
            f['frente'] = (u, m, giros[f['lado']]) if eixo else (m, u, giros[f['lado']])
            if f['passagem']:
                for d0, d1 in ((-pe_porta, 0), (t, t + pe_porta)):
                    fx = sorted((borda + sinal * d0, borda + sinal * d1))
                    w = f['w'] / 2 - 0.02
                    self.obra.passagens.append((self, (u - w, u + w, *fx, lo + 0.03, lo + 2.2) if eixo else (*fx, u - w, u + w, lo + 0.03, lo + 2.2), nome, None))
            else:
                fx = sorted((borda - sinal * 0.35, borda))
                self.obra.frestas.append((self, (u - f['w'] / 2, u + f['w'] / 2, *fx, lo + 0.1, hi) if eixo else (*fx, u - f['w'] / 2, u + f['w'] / 2, lo + 0.1, hi), nome))
        f['nome'] = nome
        self.furadas.append(f)

    def exata(self, t, s, f):
        borda = {'n': s.caixa[3], 's': s.caixa[2], 'l': s.caixa[1], 'o': s.caixa[0]}[f['lado']] if not self.polar else s.caixa[3]
        if self.polar: eixo, sinal = 1, 1
        else: eixo, sinal = lados_ret[f['lado']]
        linha = self.B if eixo else self.A
        alvo = borda + sinal * t
        return abs(min(linha, key=lambda v: abs(v - alvo)) - borda)

    def idx(self, eixo, v): return max(0, min(len(eixo) - 2, int(np.searchsorted(eixo, v, 'right')) - 1))

    def resolve(self):
        self.furadas, self.cores_vao = [], []
        for medidas, op in self.frisos: self.levanta_friso(*medidas, **op)
        self.pinta([self.base, self.massas, self.relevos, self.vazios, self.cheios])
        self.levanta_parapeitos()
        for e in self.escadas:
            antes = len(self.abertos)
            self.levanta_escada(e)
            self.obra.furos += [(self, k) for k, _ in self.abertos[antes:]]
        self.pinta([self.base, self.massas, self.relevos, self.vazios, self.cheios, self.abertos, self.degraus])
        for f in self.aber: self.fura(f)
        self.pinta([self.base, self.massas, self.relevos, self.vazios, self.cheios, self.abertos, self.degraus, self.cortes, self.finais], [t for t, d in self.tags.items() if d and d[0] == 'degrau' and not self.polar])
        self.vista = self.S
        self.pinta([self.base, self.massas, self.relevos, self.vazios, self.cheios, self.abertos, self.degraus, self.cortes, self.finais])

    def faixa_de(self, f): return self.fora if isinstance(self.fora, str) else next(n for alto, n in self.fora if alto is None or alto > (f['lo'] + f['hi']) / 2)

    def rotulo_vao(self, f):
        cor = vao_de(estilo(self.faixa_de(f) if f['para'] == 'fora' else self.salas[f['para']].op['parede']))
        if cor not in self.cores_vao: self.cores_vao.append(cor)
        return -950 - self.cores_vao.index(cor)

    def acabamento(self, rotulo, tag, direcao):
        d = self.tags.get(tag)
        if d and d[0] == 'degrau':
            topo, lado = materiais_escada[d[1]]
            return ('cor', topo if direcao == 'c' else lado)
        sala = list(self.salas.values())[-rotulo - 1] if -900 < rotulo < 0 else None
        if d and d[0] == 'cor' and not -999 < rotulo <= -950 and not (sala and d[-1] == 'fora'): return ('cor', d[1])
        if -999 < rotulo <= -950: return ('cor', self.cores_vao[-950 - rotulo])
        if direcao == 'c':
            if sala and (not sala.ceu or True): return ('cor', cor_piso[sala.op['piso']])
            return ('cor', estilo(self.fora if isinstance(self.fora, str) else self.fora[-1][1])['topo'])
        if direcao == 'b': return ('cor', sala.op['teto'] if sala else estilo(self.fora if isinstance(self.fora, str) else self.fora[0][1])['vao'])
        if sala and (not sala.ceu or sala.op.get('interno')) and not (d and d[0] == 'muro' and d[1] == 'fora'): return ('estilo', 'sala', sala.id)
        if rotulo == -999: return ('cor', self.op.get('cor_corte', 'CastleStone' if not self.op.get('madeira') else 'WoodDark'))
        return ('estilo', 'fora', 0)

    def desenha(self):
        inteira, self.S = self.S, self.vista
        with self.b.frame(self.x, self.y0, self.z, self.yaw):
            self.horizontais(self.S > 0)
            self.verticais(self.S > 0)
        self.S = inteira
        self.colisao(inteira > 0)
        with self.b.frame(self.x, self.y0, self.z, self.yaw):
            for f in self.furadas: self.guarnece(f)
            for s in self.salas.values(): self.piso(s)
            self.postas = []
            if not self.polar:
                for s in self.salas.values(): self.rodape(s)
                self.confere_rodape()
            for e in self.escadas: self.rampa(e)
            for tipo in dict.fromkeys(t for t, _ in self.guardas): guardas(self.b, [l for t, linhas in self.guardas if t == tipo for l in linhas], tipo, colunas=self.colunas)
            if not self.polar and not self.op.get('moderno'): self.arremates()
        for t in self.telhados: t()

    def horizontais(self, cheio):
        S, A, B, Y = self.S, self.A, self.B, self.Y
        k = self.b.k
        for sobe in (True, False):
            for j in range(len(Y)):
                sol = cheio[:, :, j - 1] if sobe and j > 0 else cheio[:, :, j] if not sobe and j < len(Y) - 1 else None
                if sol is None: continue
                viz = S[:, :, j] if sobe and j < len(Y) - 1 else S[:, :, j - 1] if not sobe and j > 0 else np.zeros(sol.shape, np.int32)
                tags = S[:, :, j - 1] if sobe else S[:, :, j]
                m = sol & (viz <= 0)
                if not m.any() or (not sobe and j == 0 and not self.op.get('alto') and Y[0] < 0.3): continue
                grupos = {}
                for v, t in {(int(v), int(t)) for v, t in zip(viz[m], tags[m])}: grupos.setdefault(self.acabamento(v, t, 'c' if sobe else 'b'), []).append((v, t))
                for (_, cor, *_r), pares in grupos.items():
                    if not sobe and j == 0 and self.op.get('alto'): cor = 'WoodDark'
                    q = np.zeros(m.shape, bool)
                    for v, t in pares: q |= m & (viz == v) & (tags == t)
                    y = Y[j]
                    if not self.polar:
                        for i0, i1, j0, j1 in retangulos(q):
                            x0, x1, z0, z1 = A[i0] - eps, A[i1] + eps, B[j0] - eps, B[j1] + eps
                            if sobe: k.quad((x0, y, z0), (x0, y, z1), (x1, y, z1), (x1, y, z0), cor)
                            else: k.quad((x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1), cor)
                        continue
                    for i in range(q.shape[0]):
                        jj = 0
                        while jj < q.shape[1]:
                            if not q[i, jj]:
                                jj += 1
                                continue
                            j1 = jj
                            while j1 + 1 < q.shape[1] and q[i, j1 + 1]: j1 += 1
                            pts = [self.pos(A[i], B[jj]), self.pos(A[i], B[j1 + 1]), self.pos(A[i + 1], B[j1 + 1]), self.pos(A[i + 1], B[jj])]
                            if B[jj] < 0.01: pts = pts[:3]
                            pts = [(p[0], y, p[1]) for p in pts]
                            k.pol(pts if sobe else pts[::-1], cor)
                            jj = j1 + 1

    def verticais(self, cheio):
        S, A, B, Y = self.S, self.A, self.B, self.Y
        P = np.pad(S, ((1, 1), (1, 1), (0, 0)))
        if self.polar:
            P[0, 1:-1], P[-1, 1:-1] = S[-1], S[0]
        for eixo in (0, 1):
            cortes = A if eixo == 0 else B
            for i in range(len(cortes)):
                for sinal in (1, -1):
                    if eixo == 0:
                        if self.polar and i == len(cortes) - 1: continue
                        sol, viz = (P[i, 1:-1], P[i + 1, 1:-1]) if sinal > 0 else (P[i + 1, 1:-1], P[i, 1:-1])
                    else: sol, viz = (P[1:-1, i], P[1:-1, i + 1]) if sinal > 0 else (P[1:-1, i + 1], P[1:-1, i])
                    m = (sol > 0) & (viz <= 0)
                    if not m.any() or self.polar and eixo == 1 and cortes[i] < 0.01: continue
                    grupos = {}
                    for v, t in {(int(v), int(t)) for v, t in zip(viz[m], sol[m])}: grupos.setdefault(self.acabamento(v, t, 'v'), []).append((v, t))
                    for fim, pares in grupos.items():
                        q = np.zeros(m.shape, bool)
                        for v, t in pares: q |= m & (viz == v) & (sol == t)
                        self.plano(eixo, cortes[i], sinal, q, fim)

    def plano(self, eixo, corte, sinal, q, fim):
        A, B, Y = self.A, self.B, self.Y
        if eixo == 1 and self.polar:
            for a0, a1, meio in self.facetas:
                for p0, p1 in ([(a0, a1)] if a0 >= 0 else [(a0 + 360, 360.0), (0.0, a1)]):
                    i0, i1 = int(np.searchsorted(A, p0 - 1e-3)), int(np.searchsorted(A, p1 - 1e-3))
                    if i1 <= i0 or not q[i0:i1].any(): continue
                    apo = corte * math.cos(math.pi / self.n)
                    us = [apo * math.tan(math.radians((a - meio + 180) % 360 - 180)) * sinal for a in A[i0:i1 + 1]]
                    yaw = meio if sinal > 0 else meio + 180
                    self.face(math.sin(math.radians(meio)) * apo, math.cos(math.radians(meio)) * apo, yaw, us, q[i0:i1], fim)
            return
        if eixo == 1: return self.face(0, corte, 0 if sinal > 0 else 180, [v * sinal for v in A], q, fim)
        if self.polar: return self.face(0, 0, corte + 90 * sinal, [-sinal * v * self.rho(corte) for v in B], q, fim)
        self.face(corte, 0, 90 * sinal, [-sinal * v for v in B], q, fim)

    def face(self, x, z, yaw, us, q, fim):
        us = list(us)
        if us[0] > us[-1]:
            us, q = us[::-1], q[::-1]
        Y = self.Y
        e = estilo(self.salas_id(fim[2]).op['parede']) if fim[0] == 'estilo' and fim[1] == 'sala' else None
        faixas = None
        if fim[0] == 'estilo' and fim[1] == 'fora': faixas = bandas(self.fora, float(Y[0]), float(Y[-1]))
        elif e and e.get('meia'):
            corte = self.salas_id(fim[2]).y + e['meia'][0]
            faixas = [(float(Y[0]), corte, estilo(e['meia'][1])), (corte, float(Y[-1]), e)]
        elif e and e.get('baixo'):
            corte = self.salas_id(fim[2]).y + e['baixo'][1]
            faixas = [(float(Y[0]), corte, dict(e, base=e['baixo'][0], tons=(e['baixo'][0],))), (corte, float(Y[-1]), e)]
        elif e: faixas = [(float(Y[0]), float(Y[-1]), e)]
        with self.b.frame(x, 0, z, yaw):
            k = self.b.k
            if faixas is None:
                for i0, i1, j0, j1 in retangulos(q): k.quad((us[i0] - eps, Y[j0] - eps, 0), (us[i1] + eps, Y[j0] - eps, 0), (us[i1] + eps, Y[j1] + eps, 0), (us[i0] - eps, Y[j1] + eps, 0), fim[1])
                return
            for lo, hi, est in faixas:
                for i0, i1, j0, j1 in retangulos(q):
                    y0, y1 = max(lo, Y[j0]), min(hi, Y[j1])
                    if y1 - y0 < 0.005: continue
                    k.quad((us[i0] - eps, y0 - eps, 0), (us[i1] + eps, y0 - eps, 0), (us[i1] + eps, y1 + eps, 0), (us[i0] - eps, y1 + eps, 0), est['base'])
                js = np.where(q.any(axis=0))[0]
                y0, y1 = max(lo, float(Y[js[0]]), self.op.get('desde', -0.3)), min(hi, float(Y[js[-1] + 1]))
                is_ = np.where(q.any(axis=1))[0]
                u0, u1 = us[is_[0]], us[is_[-1] + 1]
                if y1 - y0 < 0.3 or u1 - u0 < 0.3 and not self.polar: continue

                def livre(a, b):
                    jj = (Y[1:] > a + 0.01) & (Y[:-1] < b - 0.01)
                    if not jj.any(): return []
                    ok = q[:, jj].all(axis=1)
                    saida = []
                    for i in range(len(ok)):
                        if not ok[i]: continue
                        if saida and abs(saida[-1][1] - us[i]) < 1e-6: saida[-1][1] = us[i + 1]
                        else: saida.append([us[i], us[i + 1]])
                    return saida
                cs, sn = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
                molduras = []
                for f in self.furadas:
                    fx, fz, fy = f['frente']
                    dx, dz = fx - x, fz - z
                    if abs(math.sin(math.radians(fy - yaw))) > 0.02 or abs(dx * sn + dz * cs) > f['t'] / 2 + 0.05: continue
                    m, uu = 0.42 if f['w'] < 2.8 else 0.85, dx * cs - dz * sn
                    if est.get('juntas') and f['tipo'] not in ('portal', 'portao'): m = 0.3
                    m = est.get('folga_vao', m)
                    molduras.append((uu - f['w'] / 2 - m, uu + f['w'] / 2 + m, f['lo'] - 0.18, f['hi'] + m))

                def livre_moldura(a, b):
                    saida = livre(a, b)
                    for m0, m1, l0, l1 in molduras:
                        if l1 <= a or l0 >= b: continue
                        saida = [q for p0, p1 in saida for q in ((p0, min(p1, m0)), (max(p0, m1), p1)) if q[1] - q[0] > 0.01]
                    return saida
                alvo = self.b if fim[1] == 'fora' else bloco(self.salas_id(fim[2]).bloco)
                if alvo is not self.b: alvo.pilha.append(self.b.mat)
                semente = round(x * 1.7 + z * 2.3 + yaw * 0.11 + lo, 2)
                if est.get('juntas'): self.juntas(alvo.d, u0, u1, y0, y1, livre_moldura, est['juntas'])
                if est.get('desenho'): est['desenho'](alvo.d, u0, u1, y0, y1, livre_moldura, est, random.Random(semente * 1000), (self, x, z, yaw, fim[1] == 'fora', livre))
                postos = self.cunhal(alvo.d, x, z, yaw, est, livre, livre_moldura, y0, y1) if (not est.get('desenho') or est.get('quina')) and fim[1] == 'fora' and not self.polar and not self.op.get('moderno') else []

                pe_pedra = self.salas_id(fim[2]).y + 0.28 if fim[1] == 'sala' and not self.op.get('moderno') and not self.salas_id(fim[2]).ceu else -99

                def livre_pedra(a, b):
                    if a < pe_pedra and b > pe_pedra - 0.27: return []
                    saida = livre_moldura(a, b)
                    for m0, m1, l0, l1 in postos:
                        if l1 > a + 0.03 and l0 < b - 0.03: saida = [q for p0, p1 in saida for q in ((p0, min(p1, m0)), (max(p0, m1), p1)) if q[1] - q[0] > 0.01]
                    return saida
                cantaria(alvo.d, u0, u1, y0, y1, livre_pedra, 0.0, 1, est, random.Random(semente * 1000), semente, self.op.get('musgo', 0.0) if fim[1] == 'fora' else 0.0, fim[1] == 'sala')
                if fim[1] == 'sala' and self.polar and lo == faixas[-1][0]:
                    s = self.salas_id(fim[2])
                    self.rodape(s, alvo, lambda a, c: self.sem_aros(s, x, z, yaw, livre(a, c), a, c))
                if fim[1] == 'fora' and self.op.get('madeira') and est['base'].startswith('Plaster'): self.madeirame(livre, u0, u1, y0, y1, vira=(x, z, yaw))
                if alvo is not self.b: alvo.pilha.pop()

    def arremates(self):
        k = self.b.d
        for (x0, x1, z0, z1, y0, y1), t in self.cheios:
            d = self.tags.get(t)
            if not d or d[0] != 'cor' or d[-1] == 'fora': continue
            cor, w, p, h = d[1], x1 - x0, z1 - z0, y1 - y0
            fino, longo = min(w, p), max(w, p)
            if self.em((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2) != t: continue
            if cor in ('WoodDark', 'PlankDark') and fino <= 0.36 and longo >= 1.5 and 0.8 <= h <= 2.2:
                self.divisoria(k, x0, x1, z0, z1, y0, y1)
            elif 0.24 <= fino and longo <= 0.75 and h >= 2.2 and (cor in ('WoodDark', 'PlankDark') or cor.startswith('CastleStone')):
                madeira = not cor.startswith('Castle')
                sai, alto, tampa = (0.062, 0.17, 'PlankDark' if cor == 'WoodDark' else 'WoodDark') if madeira else (0.07, 0.28, 'CastleStoneLight' if cor == 'CastleStone' else 'CastleStone')
                for a, c, f in ((y0, y0 + alto, 'b'), (y1 - alto, y1, 'c')): k.tijolo(x0 - sai, a, z0 - sai, x1 + sai, c, z1 + sai, tampa, sem=f)

    def divisoria(self, k, x0, x1, z0, z1, y0, y1):
        deita, comp = x1 - x0 > z1 - z0, max(x1 - x0, z1 - z0)
        fino, meio = min(x1 - x0, z1 - z0) / 2, ((x0 + x1) / 2, (z0 + z1) / 2)
        caixa_ = lambda u0, u1, m, a, c, cor, sem='': k.tijolo(*((meio[0] + u0, a, meio[1] - m, meio[0] + u1, c, meio[1] + m) if deita else (meio[0] - m, a, meio[1] + u0, meio[0] + m, c, meio[1] + u1)), cor, sem=sem)
        n = max(1, round(comp / 1.7))
        for i in range(n + 1):
            u = -comp / 2 + comp * i / n
            caixa_(u - 0.09, u + 0.09, fino + 0.045, y0, y1 + 0.12, 'WoodDark', 'b')
            caixa_(u - 0.12, u + 0.12, fino + 0.075, y1 + 0.12, y1 + 0.17, 'PlankDark')
        caixa_(0.03 - comp / 2, comp / 2 - 0.03, fino + 0.03, y1 - 0.05, y1 + 0.045, 'PlankLight')
        caixa_(0.03 - comp / 2, comp / 2 - 0.03, fino + 0.02, y0 + 0.1, y0 + 0.24, 'PlankDark', 'b')

    def aro_real(self, f, s, alto):
        tipo = f['tipo']
        if tipo == 'vao': return 0.0
        if tipo == 'rosacea': return 0.42
        if tipo in ('seteira', 'grade'): return 0.13 if tipo == 'seteira' else 0.16
        if tipo not in ('porta', 'arco', 'ogiva', 'portal', 'portao'): return f.get('larg', min(0.24, 0.1 + f['w'] * 0.09))
        grande, dentro = tipo in ('portal', 'portao'), f['de'] == s.nome
        cor = f.get('cor_dentro' if dentro else 'cor') or moldura_de(estilo(s.op['parede']))
        larg = f.get('larg', 0.46 if grande else 0.24)
        if not f.get('ornado', not self.op.get('moderno')) or cor.startswith(('Wood', 'Plank', 'Roof', 'Steel', 'Metal')) or dentro and not grande: return larg * (0.6 if alto < f['lo'] + 0.55 else 0.75)
        return larg * 1.15 + 0.12 if grande else larg * (0.7 if alto < f['lo'] + 0.55 else 1.55)

    def sem_aros(self, s, x, z, yaw, trechos, a, c):
        cs, sn = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
        for f in self.furadas:
            fx, fz, fy = f['frente']
            dx, dz = fx - x, fz - z
            if abs(math.sin(math.radians(fy - yaw))) > 0.02 or abs(dx * sn + dz * cs) > f['t'] / 2 + 0.05: continue
            m, u, passa = self.aro_real(f, s, c), dx * cs - dz * sn, f['tipo'] in ('porta', 'arco', 'ogiva', 'portal', 'portao', 'vao')
            if f['lo'] - (0.0 if passa else 0.15) >= c or f['hi'] <= a: continue
            m0, m1 = u - f['w'] / 2 - m, u + f['w'] / 2 + m
            trechos = [q for p0, p1 in trechos for q in ((p0, min(p1, m0)), (max(p0, m1), p1)) if q[1] - q[0] > 0.004]
        return trechos

    def paredes_da_sala(self, s, a, c):
        S, A, B, Y = self.S, self.A, self.B, self.Y
        ks = np.where((Y[1:] > a + 0.005) & (Y[:-1] < c - 0.005))[0]
        if self.polar or not len(ks): return []
        P = np.pad(S[:, :, ks], ((1, 1), (1, 1), (0, 0)))
        serve = np.zeros(max(2, int(P.max()) + 1), bool)
        for t in np.unique(P):
            if t > 0: serve[t] = self.acabamento(-s.id, int(t), 'v') == ('estilo', 'sala', s.id)
        ar, muro_ = P == -s.id, serve[np.maximum(P, 0)]
        boas = {(0, 1): (ar[1:, 1:-1] & muro_[:-1, 1:-1]).all(axis=2), (0, -1): (ar[:-1, 1:-1] & muro_[1:, 1:-1]).all(axis=2), (1, 1): (ar[1:-1, 1:] & muro_[1:-1, :-1]).all(axis=2).T, (1, -1): (ar[1:-1, :-1] & muro_[1:-1, 1:]).all(axis=2).T}
        faces = []
        for eixo in (0, 1):
            cortes, outros = (A, B) if eixo == 0 else (B, A)
            for i in range(len(cortes)):
                for sinal in (1, -1):
                    ok = boas[eixo, sinal][i]
                    if not ok.any(): continue
                    d = np.diff(np.concatenate(([0], ok.astype(np.int8), [0])))
                    gira = sinal if eixo == 1 else -sinal
                    trechos = sorted(tuple(sorted((float(outros[j0]) * gira, float(outros[j1]) * gira))) for j0, j1 in zip(np.where(d == 1)[0], np.where(d == -1)[0]))
                    x, z, yaw = (float(cortes[i]), 0.0, 90 * sinal) if eixo == 0 else (0.0, float(cortes[i]), 0 if sinal > 0 else 180)
                    faces.append((x, z, yaw, trechos))
        return faces

    def quinas_vivas(self, x, z, yaw, a, c, y):
        cs, sn = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
        livre = lambda u, d: self.em(x + u * cs + d * sn, y, z - u * sn + d * cs) <= 0
        return livre(a - 0.02, 0.02) and livre(a - 0.02, -0.02), livre(c + 0.02, 0.02) and livre(c + 0.02, -0.02)

    def tira(self, s, a, c, sai):
        for x, z, yaw, trechos in self.paredes_da_sala(s, a, c):
            for u0, u1 in self.sem_aros(s, x, z, yaw, trechos, a, c):
                if u1 - u0 < 0.02: continue
                e, d = self.quinas_vivas(x, z, yaw, u0, u1, (a + c) / 2)
                yield x, z, yaw, u0 - (sai if e else 0), u1 + (sai if d else 0)

    def rodape(self, s, b=None, livre=None):
        est = estilo(s.op['parede'])
        if s.ceu or self.op.get('moderno') or est['base'] in ('PlankDark', 'CavernRock', 'Brick') or est.get('juntas') or est.get('desenho'): return
        reboco = est['base'].startswith('Plaster')
        cor, alto, sai = ('WoodDark', 0.2, 0.033) if reboco else (est['moldura'], 0.3, 0.038)
        beira = 0.062 if reboco else 0.087
        limpo = est['moldura'].startswith('Steel')
        if limpo: cor, alto = est['moldura'], 0.14
        topo = s.y + s.h
        if not livre:
            b = bloco(s.bloco)
            b.pilha.append(self.b.mat)
        k = b.d
        faixas = [(s.y + 0.02, s.y + alto, sai, False)]
        if s.op.get('cobre') and not limpo: faixas.append((topo - 0.18, topo - 0.02, beira, True))
        for y0, y1, folga, cima in faixas:
            for x, z, yaw, a, c in ((0, 0, 0, *q) for q in livre(y0, y1)) if livre else self.tira(s, y0, y1, folga):
                if c - a < 0.02: continue
                if not cima and not livre: self.postas.append((x, z, yaw, a, c))
                with b.frame(x, 0, z, yaw):
                    if cima:
                        k.tijolo(a, topo - 0.1, 0, c, topo, beira, cor, sem='tc')
                        k.quad((a, topo - 0.18, 0), (c, topo - 0.18, 0), (c, topo - 0.1, beira), (a, topo - 0.1, beira), cor)
                        for u, vira_ in ((a, 1), (c, -1)): k.pol([(u, topo - 0.18, 0), (u, topo - 0.1, beira), (u, topo - 0.1, 0)][::vira_], cor)
                    else:
                        k.tijolo(a, s.y, 0, c, s.y + alto - 0.04, sai, cor, sem='tb' + 'c')
                        k.quad((a, s.y + alto - 0.04, sai), (c, s.y + alto - 0.04, sai), (c, s.y + alto, 0), (a, s.y + alto, 0), cor)
                        for u, vira_ in ((a, 1), (c, -1)): k.pol([(u, s.y + alto - 0.04, 0), (u, s.y + alto - 0.04, sai), (u, s.y + alto, 0)][::vira_], cor)
        if livre: return
        self.volta_do_vao(b, s, cor, alto, sai)
        b.pilha.pop()

    def volta_do_vao(self, b, s, cor, alto, sai):
        for f in self.furadas:
            if f['tipo'] != 'vao' or s.nome not in (f['de'], f['para']) or abs(f['lo'] - s.y) > 0.05: continue
            x, z, yaw = f['frente']
            z0, z1 = (-f['t'] / 2, 0.0) if s.nome == f['de'] else (0.0, f['t'] / 2)
            with b.frame(x, 0, z, yaw):
                for l in (-1, 1):
                    u0, u1 = sorted((l * f['w'] / 2, l * (f['w'] / 2 - sai)))
                    b.d.tijolo(u0, s.y, z0, u1, s.y + alto - 0.02, z1, cor, sem='b')

    def confere_rodape(self):
        for s in self.salas.values():
            est = estilo(s.op['parede'])
            if s.ceu or self.polar or self.op.get('moderno') or est['base'] in ('PlankDark', 'CavernRock', 'Brick') or est.get('juntas') or est.get('desenho'): continue
            alto = 0.14 if est['moldura'].startswith('Steel') else 0.2 if est['base'].startswith('Plaster') else 0.3
            feitos = [(x, z, yaw, a, c) for x, z, yaw, a, c in self.postas]
            for x, z, yaw, trechos in self.paredes_da_sala(s, s.y + 0.02, s.y + alto):
                for a, c in self.sem_aros(s, x, z, yaw, trechos, s.y + 0.02, s.y + alto):
                    falta = [(a, c)]
                    for fx, fz, fy, p, r in feitos:
                        if abs(fx - x) < 0.01 and abs(fz - z) < 0.01 and fy == yaw: falta = [q for m, n in falta for q in ((m, min(n, p)), (max(m, r), n)) if q[1] - q[0] > 0.03]
                    for m, n in falta: self.erro('rodape', 'falta %.2f m em' % (n - m), s.nome, 'parede (%.1f %.1f) giro %d, de %.2f a %.2f' % (x, z, yaw, m, n))

    def cunhal(self, k, x, z, yaw, est, livre, livre_moldura, y0, y1, sai=0.05):
        reboco = est['base'].startswith('Plaster')
        if reboco and self.op.get('madeira') or not reboco and est['base'] not in MATERIA.de_cor or est.get('juntas') or y1 - y0 < 1.2: return []
        postos = []
        cs, sn, cor = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)), 'CastleStone' if reboco else est['moldura']
        eixo, n = round(abs(sn)), 0
        for lo, hi, _ in MATERIA.pedras_em('cantaria', 0, 1, y0 + self.y0, y1 + self.y0):
            lo, hi, n = lo - self.y0, hi - self.y0, n + 1
            if lo < y0 - 0.02 or hi > y1 + 0.02: continue
            folgas = livre_moldura(lo, hi)
            for a, c in livre(lo, hi):
                if c - a < 2.6: continue
                for p, s in ((a, -1), (c, 1)):
                    qx, qz = x + cs * (p + s * 0.12) - sn * 0.12, z - sn * (p + s * 0.12) - cs * 0.12
                    if any(self.em(qx, y, qz) != 0 for y in (lo + 0.05, hi - 0.05)): continue
                    w = 0.66 if (round((lo + hi) * 50) + eixo) % 2 else 0.38
                    u0, u1 = sorted((p + s * sai, p - s * w))
                    if not any(f0 - 0.01 <= min(p, p - s * w) and max(p, p - s * w) <= f1 + 0.01 for f0, f1 in folgas): continue
                    k.tijolo(u0, lo + 0.012, 0, u1, hi - 0.012, sai, cor, sem='t' + ('d' if s > 0 else 'e'))
                    postos.append((u0 - 0.02, u1 + 0.02, lo, hi))
        return postos

    def juntas(self, k, u0, u1, y0, y1, livre, medidas):
        passo, fiada, larg, sai, cor = medidas
        n, m, meia = max(1, round((u1 - u0) / passo)), max(1, round((y1 - y0) / (fiada or 0.25))), larg / 2
        for j in range(m):
            lo, hi = y0 + (y1 - y0) * j / m, y0 + (y1 - y0) * (j + 1) / m
            trechos = livre(lo, hi)
            for i in range(1, n):
                u = u0 + (u1 - u0) * i / n
                if any(a + 0.05 < u - meia and u + meia < c - 0.05 for a, c in trechos): k.tijolo(u - meia, lo, 0, u + meia, hi, sai, cor, sem='tbc')
            if j == 0 or not fiada: continue
            for a, c in livre(lo - meia, lo + meia):
                if c - a > 0.3: k.tijolo(a, lo - meia, 0, c, lo + meia, sai * 0.8, cor, sem='ted')

    def madeirame(self, livre, u0, u1, y0, y1, cor='WoodDark', larg=0.2, sai=0.066, vira=None):
        def ate(a, c, y):
            if not vira or abs(math.sin(math.radians(vira[2]))) > 0.02: return 0.0, 0.0
            e, d = self.quinas_vivas(*vira, a, c, y)
            return sai if e else 0.0, sai if d else 0.0
        k, niveis = self.b.d, unicos([y0, y1] + [s.y - 0.12 for s in self.salas.values() if y0 + 1 < s.y < y1 - 1])
        rng = random.Random(round(u0 * 7 + u1 * 3 + y0))
        for v0, v1 in zip(niveis, niveis[1:]):
            for _ in range(12):
                if livre(v0, v0 + 0.1): break
                v0 += 0.05
            for y in {v0, v1 - larg}:
                for a, c in livre(y, y + larg):
                    e, d = ate(a, c, (v0 + v1) / 2)
                    if c - a > 0.15: k.tijolo(a - e, y, 0, c + d, y + larg, sai, cor, sem='t')
            for a, c in livre(v0 + larg, v1 - larg):
                if c - a < 0.2: continue
                n = max(1, round((c - a - larg) / 1.5))
                xs = [a + (c - a - larg) * i / n for i in range(n + 1)]
                e, d = ate(a, c, (v0 + v1) / 2)
                for x in xs: k.tijolo(x - (max(0, e - 0.004) if x == xs[0] else 0), v0 + larg, 0, x + larg + (max(0, d - 0.004) if x == xs[-1] else 0), v1 - larg, sai - 0.004, cor, sem='tbc')
                for x, w in zip(xs, xs[1:]):
                    p, r = x + larg, w
                    if r - p < 0.6 or rng.random() > 0.5: continue
                    h0, h1 = v0 + larg, v1 - larg
                    if rng.random() < 0.5: p, r = r, p
                    d = Vector((r - p, h1 - h0)).normalized()
                    o = Vector((-d.y, d.x)) * larg * 0.4
                    f = [(p + o.x, h0 + o.y), (p - o.x, h0 - o.y), (r - o.x, h1 - o.y), (r + o.x, h1 + o.y)]
                    if sum(f[j - 1][0] * f[j][1] - f[j][0] * f[j - 1][1] for j in range(4)) < 0: f = f[::-1]
                    s = sai - 0.009
                    k.pol([(q, v, s) for q, v in f], cor)
                    for (q0, w0), (q1, w1) in zip(f, f[1:] + f[:1]): k.quad((q0, w0, 0), (q1, w1, 0), (q1, w1, s), (q0, w0, s), cor)

    def telhado(self, x0, x1, z0, z1, y, h, eixo='x', e='ardosia', beiral=0.55, oitoes=None, dentro=None, tesouras=0.0, ponta=False, furos=(), abas=(True, True)):
        t = self.te
        oitoes = oitoes or (self.fora if isinstance(self.fora, str) else self.fora[-1][1])
        if dentro is None:
            coberta = lambda s: max(0, min(x1, s.caixa[1]) - max(x0, s.caixa[0])) * max(0, min(z1, s.caixa[3]) - max(z0, s.caixa[2])) if not self.polar and not s.ceu and abs(s.y + s.h - y) < 0.3 else 0
            sala = max(self.salas.values(), key=coberta, default=None)
            dentro = sala.op['parede'] if sala and coberta(sala) > 1 else 'reboco'
        X0, X1, Z0, Z1 = x0 - t, x1 + t, z0 - t, z1 + t
        if eixo == 'x': q = (X0 + t / 2, X1 - t / 2, Z0, Z1)
        else: q = (X0, X1, Z0 + t / 2, Z1 - t / 2)

        sobe = h / ((Z1 - Z0 if eixo == 'x' else X1 - X0) / 2)
        self.tetos.append((X0, X1, Z0, Z1, y, sobe, eixo))

        def faz():
            with self.b.frame(self.x, self.y0, self.z, self.yaw): telhado(self.b, *q, y, h, eixo, e, beiral, oitoes, t, furos, (), len(self.telhados) + 3, ponta, abas if eixo == 'x' else abas[::-1], dentro, tesouras, sobe * 0.07 + 0.02)
        self.telhados.append(faz)

    def chapeu(self, y, h, e='ardosia', beiral=0.5, bandeira=None):
        def faz():
            with self.b.frame(self.x, self.y0, self.z, self.yaw):
                if self.polar: cone(self.b, 0, y, 0, float(self.B[-1]), h, self.n, e, beiral, 0.12, 3, True, bandeira)
                else: piramide(self.b, float(self.A[0]), float(self.A[-1]), float(self.B[0]), float(self.B[-1]), y, h, e, beiral, 0.0, 3, True, bandeira)
        self.telhados.append(faz)

    def salas_id(self, i): return list(self.salas.values())[i - 1]

    def colisao(self, cheio):
        m = cheio.copy()
        for t, d in self.tags.items():
            if d and d[0] == 'degrau': m &= self.S != t
        A, B, Y = self.A, self.B, self.Y
        runs = {}
        for i in range(m.shape[0]):
            for j in range(m.shape[1]):
                col = m[i, j]
                if not col.any(): continue
                d = np.diff(np.concatenate(([0], col.astype(np.int8), [0])))
                for a, c in zip(np.where(d == 1)[0], np.where(d == -1)[0]): runs.setdefault((int(a), int(c)), []).append((i, j))
        for (k0, k1), cel in runs.items():
            g = np.zeros(m.shape[:2], bool)
            for i, j in cel: g[i, j] = True
            if not self.polar:
                for i0, i1, j0, j1 in retangulos(g):
                    with self.b.frame(self.x, self.y0, self.z, self.yaw): self.b.solido(A[i0], Y[k0], B[j0], A[i1], Y[k1], B[j1])
                continue
            for a0, a1, _ in self.facetas:
                for p0, p1 in ([(a0, a1)] if a0 >= 0 else [(a0 + 360, 360.0), (0.0, a1)]):
                    i0, i1 = int(np.searchsorted(A, p0 - 1e-3)), int(np.searchsorted(A, p1 - 1e-3))
                    if i1 <= i0: continue
                    for q0, q1, j0, j1 in retangulos(g[i0:i1]):
                        pts = [self.pos(A[i0 + q], B[r]) for q in (q0, q1) for r in (j0, j1)]
                        with self.b.frame(self.x, self.y0, self.z, self.yaw): self.b.casco([(p[0], y, p[1]) for p in dict.fromkeys(pts) for y in (Y[k0], Y[k1])])

    def guarnece(self, f):
        s = self.salas[f['de']]
        x, z, yaw = f['frente']
        ed = estilo(s.op['parede'])
        ef = estilo(self.faixa_de(f)) if f['para'] == 'fora' else estilo(self.salas[f['para']].op['parede'])
        q = {k: v for k, v in f.items() if k in ('w', 'lo', 'hi', 'tipo', 'folha', 'aceso', 'cor', 'cor_dentro', 'cores', 'larg', 'ornado', 'timpano', 'chave', 'cego', 'coluna', 'passa', 'vidro', 'flecha', 'vidro_dentro', 'dentro_em')}
        q['c'] = 0.0
        acesa = f.get('acesa', True if q.get('cego') and q.get('aceso', True) and f['para'] == 'fora' and not self.op.get('moderno') else None)
        if acesa: q.pop('cego', None)
        if self.op.get('moderno'): q = dict(dict(flecha=0.0, ornado=False), **q)
        with self.b.frame(x, 0, z, yaw): acaba(self.b, q, f['t'], ef, ed, random.Random(round(x * 31 + z * 17 + f['lo'] * 5)), True, 'fd')
        if f['tipo'] in ('janela', 'janela_arco') and f['para'] == 'fora' and not self.op.get('moderno') and not s.op.get('escuro'):
            sorte = random.Random(round(x * 13 + z * 29 + f['lo'] * 7 + self.x * 3 + self.z))
            if acesa if acesa is not None else sorte.random() < self.op.get('acesas', Corpo.acesas):
                with self.b.frame(x, 0, z, yaw): self.b.g.pol([(u, v, 0.024) for u, v in reversed(caminho_vao(q))], sorte.choice(('TorchGlow', 'TorchGlow', 'Fire')))

    def piso(self, s):
        s.op['madeira_teto'] = s.op.get('vigas')
        tipo = s.op['piso']
        if s.ceu and not s.op.get('desenho', True): return
        b = bloco(s.bloco)
        b.pilha.append(self.b.mat)
        x0, x1, z0, z1 = s.caixa if not self.polar else (-s.caixa[3], s.caixa[3], -s.caixa[3], s.caixa[3])
        baixo_, cima_ = self.S[:, :, self.idx(self.Y, s.y - 0.03)], self.S[:, :, self.idx(self.Y, s.y + 0.05)]
        cheio_ = (baixo_ > 0) & (cima_ <= 0)
        na, nb = [slice(int(np.searchsorted(e, p - 1e-4)), int(np.searchsorted(e, q - 1e-4))) for e, p, q in ((self.A, s.caixa[0], s.caixa[1]), (self.B, s.caixa[2], s.caixa[3]))]
        furos, falta = [], np.zeros(cheio_.shape, bool)
        falta[na, nb] = ~cheio_[na, nb]
        for i0, i1, j0, j1 in retangulos(falta):
            for p0, p1 in ([(i, i + 1) for i in range(i0, i1)] if self.polar else [(i0, i1)]):
                f = [self.pos(self.A[p0], self.B[j0]), self.pos(self.A[p0], self.B[j1]), self.pos(self.A[p1], self.B[j1]), self.pos(self.A[p1], self.B[j0])]
                furos.append(f[1:] if self.polar and self.B[j0] < 0.01 else f)
        if self.polar and s.caixa[2] > 0.05: furos += [[self.pos(a, 0.0), self.pos(a, s.caixa[2]), self.pos(b_, s.caixa[2])] for a, b_ in zip(self.A, self.A[1:])]
        limite = [self.pos(a, s.caixa[3] - 0.005) for a in self.marcos_a] if self.polar else None
        ladrilha(b.d, limite, furos, s.y + 0.012, tipo, s.id * 7 + 3, x0 + 0.005, x1 - 0.005, z0 + 0.005, z1 - 0.005)
        if tipo != 'batido' and not (s.ceu and getattr(self, 'regos', False)): self.cercadura(b.d, s, cheio_, baixo_ == -999, na, nb)
        v = s.op.get('vigas')
        if v and not self.polar:
            eixo = v if v in ('x', 'z') else ('x' if x1 - x0 > z1 - z0 else 'z')
            comp = (x1 - x0) if eixo == 'x' else (z1 - z0)
            n = max(1, round(comp / 1.5))
            for i in range(1, n):
                u = (x0 if eixo == 'x' else z0) + comp * i / n
                topo = s.y + s.h
                cel = (u, topo + 0.1, (z0 + z1) / 2) if eixo == 'x' else ((x0 + x1) / 2, topo + 0.1, u)
                trechos = []
                p0, p1 = (z0, z1) if eixo == 'x' else (x0, x1)
                m = max(2, round((p1 - p0) / 0.1))
                for w in range(m):
                    q = p0 + (p1 - p0) * (w + 0.5) / m
                    c = (u, topo + 0.05, q) if eixo == 'x' else (q, topo + 0.05, u)
                    livre = all(self.em(*((u + d, topo + 0.05, q) if eixo == 'x' else (q, topo + 0.05, u + d))) > 0 for d in (-0.12, 0.12))
                    if livre:
                        if trechos and abs(trechos[-1][1] - (p0 + (p1 - p0) * w / m)) < 1e-6: trechos[-1][1] = p0 + (p1 - p0) * (w + 1) / m
                        else: trechos.append([p0 + (p1 - p0) * w / m, p0 + (p1 - p0) * (w + 1) / m])
                ponta = lambda w, y, d: (u + d, y, w) if eixo == 'x' else (w, y, u + d)
                teto_em = lambda w: all(self.em(*ponta(w, topo + 0.05, d)) > 0 for d in (-0.12, 0.12))
                for a, c in trechos:
                    if c - a < 0.4: continue
                    if any(abs(w - b) < 0.02 and self.em(*ponta(b + g * 0.06, topo - 0.1, 0)) <= 0 and teto_em(b + g * 0.06) for w, b, g in ((a, p0, -1), (c, p1, 1))): continue
                    for _ in range(10):
                        if a > p0 + 0.02 and teto_em(a - 0.01): a -= 0.01
                        if c < p1 - 0.02 and teto_em(c + 0.01): c += 0.01
                    viga_chanfrada(b.d, ponta, a, c, topo, 'WoodDark')
                    if i % 2 == 0 or s.h < 3.1: continue
                    for w, g in ((a, 1), (c, -1)):
                        if abs(w - (p0 if g > 0 else p1)) > 0.02 or any(self.em(*ponta(w - g * 0.06, topo - q, d)) <= 0 for q in (0.3, 0.55, 0.8) for d in (-0.1, 0.1)) or any(self.em(*ponta(w + g * q, topo - r, 0)) > 0 for q, r in ((0.1, 0.7), (0.5, 0.3))): continue
                        b.d.tube(ponta(w - g * 0.02, topo - 0.72, 0), ponta(w + g * 0.56, topo - 0.16, 0), 0.075, None, 4, 'WoodDark', (False, False), False, twist=math.pi / 4)
                        b.d.tijolo(*(lambda m0, m1: (*[min(q, r) for q, r in zip(m0, m1)], *[max(q, r) for q, r in zip(m0, m1)]))(ponta(w, topo - 0.86, -0.1), ponta(w + g * 0.09, topo - 0.2, 0.1)), 'WoodDark')
        b.pilha.pop()

    def cercadura(self, k, s, cheio, vao, na, nb, larg=0.15, sobe=0.03):
        A, B, cor = self.A, self.B, borda_piso.get(s.op['piso'], 'CastleStoneLight')
        prox, n = {}, len(A) - 1
        chave = lambda p: (round(p[0], 3), round(p[1], 3))
        for i in range(na.start, na.stop):
            for j in range(nb.start, nb.stop):
                if not cheio[i, j]: continue
                q = [self.pos(A[i], B[j]), self.pos(A[i + 1], B[j]), self.pos(A[i + 1], B[j + 1]), self.pos(A[i], B[j + 1])]
                for di, dj, u, v in ((0, -1, 0, 1), (1, 0, 1, 2), (0, 1, 2, 3), (-1, 0, 3, 0)):
                    w, t = i + di, j + dj
                    if self.polar: w %= n
                    if not (na.start <= w < na.stop and nb.start <= t < nb.stop) or not vao[w, t]: continue
                    p, r = q[u], q[v]
                    if math.hypot(p[0] - r[0], p[1] - r[1]) > 1e-3: prox[chave(p)] = (chave(r), p, r)
        while prox:
            chegam = {v[0] for v in prox.values()}
            c = next((q for q in prox if q not in chegam), next(iter(prox)))
            pts, ini = [], c
            while c in prox:
                c, p, r = prox.pop(c)
                pts = pts or [Vector(p)]
                if len(pts) > 1 and (pts[-1] - pts[-2]).normalized().dot((Vector(r) - pts[-1]).normalized()) > 0.99999: pts.pop()
                pts.append(Vector(r))
            fecha_ = c == ini and len(pts) > 3
            if len(pts) == 2 and (pts[1] - pts[0]).length < 0.3: continue
            ds = [(q - p).normalized() for p, q in zip(pts, pts[1:])]
            dentro, fora = [], []
            for i, p in enumerate(pts):
                par = [ds[i - 1] if i else ds[-1] if fecha_ else ds[0], ds[i] if i < len(ds) else ds[0] if fecha_ else ds[-1]]
                m = Vector((-par[0].y - par[1].y, par[0].x + par[1].x)).normalized()
                m /= max(0.35, m.dot(Vector((-par[0].y, par[0].x))))
                dentro.append(p + m * larg)
                fora.append(p - m * 0.014)
            P = lambda q, y: Vector((q.x, s.y + y, q.y))
            for i, d in enumerate(ds):
                a, c_, e, f = dentro[i], dentro[i + 1], fora[i + 1], fora[i]
                lado = Vector((-d.y, 0, d.x))
                vira(k, (P(a, sobe), P(c_, sobe), P(e, sobe), P(f, sobe)), cor, (0, 1, 0))
                vira(k, (P(a, 0), P(c_, 0), P(c_, sobe), P(a, sobe)), cor, lado)
                vira(k, (P(f, -0.1), P(e, -0.1), P(e, sobe), P(f, sobe)), cor, -lado)
                vira(k, (P(f, -0.1), P(e, -0.1), P(pts[i + 1], -0.1), P(pts[i], -0.1)), cor, (0, -1, 0))
            if fecha_: continue
            for i, d in ((0, -ds[0]), (-1, ds[-1])): vira(k, (P(dentro[i], 0), P(fora[i], 0), P(fora[i], sobe), P(dentro[i], sobe)), cor, (d.x, 0, d.y))

    def rampa(self, e):
        if e['forma'] == 'curva': return self.rampa_curva(e)
        Lances(self, e, e['p']).tudo()
        self.corrimaos(e)

    def parede_ao_lado(self, pts, d):
        cheios = [self.em(x + d[0], y, z + d[1]) > 0 for x, y, z in pts]
        return sum(cheios) >= len(cheios) * 0.6

    def corrimaos(self, e):
        if not e['guarda']: return
        p, w, r, y0, y1 = e['p'], e['w'], e['r'], e['y0'], e['y1']
        t0, t1 = e['faixa']
        ponto, g = e['ponto'], 0.08 if e['guarda'] == 'pedra' else 0.105
        eixo = ponto(0, 1)
        dt = (eixo[0] - ponto(0, 0)[0], eixo[1] - ponto(0, 0)[1])
        P = lambda s, t, y: (lambda v: (v[0], y, v[1]))(ponto(s, t))
        linhas = []
        if e['forma'] == 'reta':
            fim = (e['n'] - 1) * p
            f0 = e['furo'][0] if e['furo'] else None
            tras = None
            for lado, t in ((-1, t0), (1, t1)):
                amostra = [P(fim * k, t, y0 + (fim * k / p + 1) * r + 0.6) for k in (0.15, 0.35, 0.55, 0.75, 0.9)]
                if self.parede_ao_lado(amostra, (dt[0] * lado * 0.12, dt[1] * lado * 0.12)): continue
                linha = [P(0.1, t - lado * g, y0 + r), P(fim + 0.1, t - lado * g, y1)]
                if f0 is not None and f0 < fim - 0.5 and self.em(*P((f0 + fim) / 2, t + lado * 0.2, y1 - 0.05)) > 0 and self.em(*P((f0 + fim) / 2, t + lado * 0.2, y1 + 0.5)) <= 0:
                    linha += [P(fim + 0.1, t + lado * g, y1), P(f0 - g, t + lado * g, y1)]
                    if tras is None: tras = (lado, linha)
                    else:
                        tras[1].append(P(f0 - g, t + lado * g, y1))
                        linha.pop()
                        linha.append(P(f0 - g, t + lado * g, y1))
                        tras = (None, tras[1])
                linhas.append(linha)
            if f0 is not None and not self.sai_dali(e, P(f0 - 0.25, (t0 + t1) / 2, y1)) and self.em(*P(f0 - 0.25, (t0 + t1) / 2, y1 - 0.05)) > 0 and self.em(*P(f0 - 0.25, (t0 + t1) / 2, y1 + 0.5)) <= 0:
                if tras is None: linhas.append([P(f0 - g, t0 + 0.02, y1), P(f0 - g, t1 - 0.02, y1)])
                elif tras[0] is not None: tras[1].append(P(f0 - g, t1 - 0.02 if tras[0] < 0 else t0 + 0.02, y1))
        else:
            volta, longe = e['furo']
            v = 1 if e['vira'] == 'd' else -1
            s0, s1, _, c0, c1, ym, _ = e['lances'][1]
            fora_a, fora_c = (t0, t1) if v > 0 else (t1, t0)
            aberto = lambda pts, ds, dl: not self.parede_ao_lado([P(q[0] + ds * 0.12, q[1] + dl * 0.12, q[2] + 0.7) for q in pts], (0, 0))
            entre = lambda a, c: [tuple(a[i] + (c[i] - a[i]) * k for i in range(3)) for k in (0.2, 0.5, 0.8)]
            fundo = longe
            sa, sc = -v, v
            pedacos = [((0.1, fora_a, y0 + r), (s0, fora_a, ym), 0, sa), ((s0, fora_a, ym), (fundo, fora_a, ym), 0, sa), ((fundo, fora_a, ym), (fundo, fora_c, ym), 1, 0), ((fundo, fora_c, ym), (s0, fora_c, ym), 0, sc), ((s0, fora_c, ym + r), (volta - 0.1, fora_c, y1), 0, sc)]
            dentro = lambda q: P(q[0] - (g if q[0] == fundo else 0), q[1] - g * (1 if q[1] > 0 else -1), q[2])
            corrente_ = []
            for a, c, ds, dl in [*pedacos, (None, None, 0, 0)]:
                if a is not None and aberto(entre(a, c), ds, dl):
                    corrente_ += [dentro(a), dentro(c)]
                    continue
                if corrente_: linhas.append(corrente_)
                corrente_ = []
            ia, ic = v * w / 2, v * (w / 2 + e['g'])
            if e['vao']:
                linhas.append([P(0.1, ia - v * g, y0 + r), P(s0 - 0.05, ia - v * g, ym), P(s0 + g, ia - v * g, ym), P(s0 + g, ic + v * g, ym), P(s0 - 0.05, ic + v * g, ym + r), P(volta - 0.1, ic + v * g, y1)])
                linhas.append([P(volta - g, ia - v * g, y1), P(volta - g, ic + v * g, y1)])
            elif not e['segue']: linhas.append([P(s0 - 0.12, (ia + ic) / 2, ym + r), P(volta - 0.1, (ia + ic) / 2, y1)])
            livre = lambda s, t: self.em(*P(s, t, y1 - 0.05)) > 0 and self.em(*P(s, t, y1 + 0.5)) <= 0
            borda = [((volta - g, fora_a - v * g), (volta - g, v * (w / 2 + e['g'] / 2)), (volta - 0.3, 0.0)), ((volta - g, fora_a - v * g), (longe + g, fora_a - v * g), ((volta + longe) / 2, fora_a - v * 0.3)), ((longe + g, fora_a - v * g), (longe + g, fora_c + v * g), (longe + 0.3, v * w / 2)), ((longe + g, fora_c + v * g), (volta - 0.1, fora_c + v * g), ((volta + longe) / 2, fora_c + v * 0.3))]
            def cola(q):
                bate = lambda s, t: self.em(*P(s, t, y1 + 0.5)) > 0
                s, t = q
                if bate(volta if s < volta else longe - 0.3, t) and abs(t) > w * 0.51: t = fora_a + v * 0.03 if t * v < 0 else fora_c - v * 0.03
                if bate(s, v * w / 2): s = volta + 0.03 if s < volta else longe - 0.03
                return s, t
            for i, (a, c, teste) in enumerate(borda):
                a, c = cola(a), cola(c)
                if e['vao'] and i == 0: c = (volta - g, ia - v * g)
                if livre(*teste) and not self.sai_dali(e, P(*teste, y1)): linhas.append([P(*a, y1), P(*c, y1)] + ([P(volta - 0.1, fora_c - v * g, y1)] if i == 3 else []))
        self.guardas.append((e['guarda'], linhas))

    def sai_dali(self, e, q):
        for o in self.escadas:
            if o is e or o['forma'] == 'curva' or o['de'] is not e['para']: continue
            s, t, g = o['comeco']
            v = o['ponto'](s + g * 0.3, t)
            if math.hypot(v[0] - q[0], v[1] - q[2]) < o['w'] * 0.6: return True
        return False

    def rampa_curva(self, e):
        a, sg, p, r, y0, n, r0, r1 = e['ang'], e['sentido'], e['passo'], e['r'], e['y0'], e['n'], e['r0'], e['r1']
        cortes = [a + sg * p * i for i in range(-1, n)]
        cor, d = materiais_escada[e['material']][0], math.degrees(0.035 / ((r0 + r1) / 2))
        for i in range(n - 1 if e['material'] != 'ferro' else 0):
            topo = y0 + (i + 1) * r
            v = [(*self.pos((a + sg * p * i + g) % 360, raio_ + f), g < 0) for g, raio_, f in ((-d, r0, 0.004), (-d, r1, -0.004), (d, r1, -0.004), (d, r0, 0.004))]
            alto_, baixo_ = [(q[0], topo + 0.006, q[1]) for q in v], [(q[0], topo - 0.05, q[1]) for q in v]
            meio_ = sum((Vector(q) for q in alto_ + baixo_), Vector()) / 8
            for f in (alto_, [baixo_[0], baixo_[1], alto_[1], alto_[0]], [baixo_[3], baixo_[0], alto_[0], alto_[3]], baixo_[:]):
                nn = (Vector(f[1]) - Vector(f[0])).cross(Vector(f[2]) - Vector(f[0]))
                self.b.d.quad(*(f if nn.dot(sum((Vector(q) for q in f), Vector()) / 4 - meio_) > 0 else f[::-1]), cor)
        for i in range(n):
            u, v = cortes[i], cortes[i + 1]
            pts = []
            for ang, y in ((u, y0 + i * r), (v, y0 + (i + 1) * r)):
                for raio_ in (r0, r1):
                    q = self.pos(ang % 360, raio_)
                    pts += [(q[0], y, q[1]), (q[0], y0 if y > y0 + 0.01 else y0 - 0.02, q[1])]
            self.b.casco(pts)
        if not e['guarda']: return
        g, ri = 0.09, e['r0'] + 0.09
        P = lambda ang, raio_, y: (lambda q: (q[0], y, q[1]))(self.pos(ang % 360, raio_))
        meio = lambda i: a + sg * p * i
        subida = [P(meio(i), ri, y0 + (i + 1) * r) for i in np.linspace(0.3, n - 1, max(3, round((n - 1) / 3) + 1))]
        subida[-1] = P(meio(n - 1 + 0.35), ri, e['y1'])
        ini = max(0, round((e['ini'] - a) / (sg * p)))
        volta = [P(meio(i), r0 - g, e['y1']) for i in np.linspace(n - 1 + 0.35, ini - 0.3, max(3, round((n - 1 - ini) / 3) + 1))]
        self.guardas.append((e['guarda'], [subida + volta + [P(meio(ini - 0.3), r1 - 0.02, e['y1'])]]))


def viga_chanfrada(k, ponta, a, c, topo, cor, meia=0.1, alto=0.2, corte=0.04):
    perfil = [(-meia, 0.01), (-meia, corte - alto), (corte - meia, -alto), (meia - corte, -alto), (meia, corte - alto), (meia, 0.01)]
    for (d0, h0), (d1, h1) in zip(perfil, perfil[1:]):
        f = [Vector(ponta(w, topo + h, d)) for w, h, d in ((a, h0, d0), (c, h0, d0), (c, h1, d1), (a, h1, d1))]
        fora = (f[0] + f[2]) / 2 - Vector(ponta((a + c) / 2, topo - alto * 0.45, 0))
        k.quad(*(f if (f[1] - f[0]).cross(f[2] - f[0]).dot(fora) > 0 else f[::-1]), cor)
    for w, g in ((a, -1), (c, 1)):
        f = [Vector(ponta(w, topo + h, d)) for d, h in perfil]
        fora = Vector(ponta(w + g, topo, 0)) - Vector(ponta(w, topo, 0))
        k.pol(f if (f[1] - f[0]).cross(f[2] - f[0]).dot(fora) > 0 else f[::-1], cor)


cores_guarda = {'madeira': ('WoodDark', 'PlankLight'), 'ferro': ('MetalDark', 'MetalPlateDark'), 'amarelo': ('Hazard', 'Hazard'), 'pedra': ('CastleStone', 'CastleStoneLight'), 'navio': ('Airliner', 'WoodDark')}


def corrimao(b, pts, tipo='madeira', alto=1.0, vao=1.25): guardas(b, [pts], tipo, alto, vao)


guardas_feitas = []


def guardas(b, linhas, tipo='madeira', alto=1.0, vao=1.25, colunas=()):
    guardas_feitas.extend((tipo, [tuple(round(v, 3) for v in b.mat @ Vector(p)) for p in l]) for l in linhas)
    if tipo == 'pedra': return balaustrada(b, linhas, alto, colunas)
    if tipo == 'navio': vao = 1.8
    haste, mao = cores_guarda[tipo]
    fino, k = {'madeira': 0.05}.get(tipo, 0.03), b.d
    meia = fino * 1.9
    trechos, grupos = junta_guardas(linhas, meia, fino * 1.15)
    for pts, _, _ in trechos:
        for q, a, c in meios_de(pts, vao, grupos):
            w = fino * (1.5 if tipo == 'madeira' else 1.3)
            with b.frame(q.x, q.y, q.z, rumo_de(a, c)): k.tijolo(-w, -0.02, -w, w, alto - fino * 1.2, w, haste, sem='bc')
        trilho(k, pts, alto * 0.5 - fino, alto * 0.5 + fino, fino * 0.7, haste)
        pe_ = 0.1 if tipo == 'madeira' else 0.2
        trilho(k, pts, pe_, pe_ + fino * 2, fino * 0.6, haste)
        trilho(k, pts, alto - fino * 1.4, alto, fino * 1.8, mao)
        for a, c in zip(pts, pts[1:]):
            d = Vector((c.z - a.z, 0, a.x - c.x))
            if d.length < 0.02: continue
            b.casco([q + d.normalized() * s * 0.06 + Vector((0, y, 0)) for q in (a, c) for y in (0.0, alto) for s in (-1, 1)])
    for g in grupos:
        if not any(g in t[1:] for t in trechos): continue
        w, topo = g['w'], g['y1'] + alto + 0.06
        with b.frame(g['x'], 0, g['z'], g['giro']):
            k.tijolo(-w, g['y0'] - (0.3 if g['junto'] else 0.02), -w, w, topo, w, haste, sem='' if g['junto'] else 'b')
            if tipo == 'madeira':
                k.tijolo(-w - 0.028, topo, -w - 0.028, w + 0.028, topo + 0.055, w + 0.028, mao)
                if g['junto']: k.tijolo(-w - 0.02, g['y1'] + 0.03, -w - 0.02, w + 0.02, g['y1'] + 0.17, w + 0.02, haste)
            b.solido(-w, g['y0'], -w, w, g['y1'] + alto, w)


def trilho(k, pts, y0, y1, g, cor):
    lados = []
    for i in range(len(pts)):
        ds = [Vector((q.z - p.z, 0, p.x - q.x)).normalized() for p, q in zip(pts[max(0, i - 1):i + 1], pts[max(0, i - 1) + 1:i + 2])]
        m = sum(ds, Vector()).normalized()
        lados.append(m / max(0.5, m.dot(ds[0])))
    for a, c, la, lc in zip(pts, pts[1:], lados, lados[1:]):
        if (c - a).length < 0.02: continue
        v = [[p + l * s * g + Vector((0, y, 0)) for s, y in ((-1, y0), (1, y0), (1, y1), (-1, y1))] for p, l in ((a, la), (c, lc))]
        meio_ = sum(v[0] + v[1], Vector()) / 8
        for i in range(4):
            j = (i + 1) % 4
            f = (v[0][i], v[1][i], v[1][j], v[0][j])
            vira(k, f, cor, sum(f, Vector()) / 4 - meio_)


def corta(pol, a, c, dentro):
    saida = []
    lado = lambda p: ((c[0] - a[0]) * (p[1] - a[1]) - (c[1] - a[1]) * (p[0] - a[0])) * dentro
    for p, q in zip(pol, pol[1:] + pol[:1]):
        lp, lq = lado(p), lado(q)
        if lp >= -1e-7: saida.append(p)
        if lp > 1e-7 and lq < -1e-7 or lp < -1e-7 and lq > 1e-7: saida.append((p[0] + (q[0] - p[0]) * lp / (lp - lq), p[1] + (q[1] - p[1]) * lp / (lp - lq)))
    return saida


def areaPol(pol): return sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(pol, pol[1:] + pol[:1])) / 2


def tira(pols, furo):
    s = 1 if areaPol(furo) > 0 else -1
    x0, x1, z0, z1 = min(p[0] for p in furo), max(p[0] for p in furo), min(p[1] for p in furo), max(p[1] for p in furo)
    saida = []
    for pol in pols:
        if max(p[0] for p in pol) <= x0 or min(p[0] for p in pol) >= x1 or max(p[1] for p in pol) <= z0 or min(p[1] for p in pol) >= z1:
            saida.append(pol)
            continue
        resto, partes = pol, []
        for a, c in zip(furo, furo[1:] + furo[:1]):
            fora = corta(resto, a, c, -s)
            if len(fora) > 2 and abs(areaPol(fora)) > 1e-4: partes.append(fora)
            resto = corta(resto, a, c, s)
            if len(resto) < 3 or abs(areaPol(resto)) < 1e-5: break
        else:
            saida += partes
            continue
        saida += partes if len(resto) > 2 and abs(areaPol(resto)) >= 1e-5 or sum(abs(areaPol(p)) for p in partes) < abs(areaPol(pol)) - 1e-4 else [pol]
    return saida


def ladrilha(k, limite, furos, y, tipo, seed, x0, x1, z0, z1):
    p = pisos[tipo]
    if not p.get('chance', 1.0) and 'xadrez' not in p: return
    rng, (a, c) = random.Random(seed * 77 + round(x0 * 3 + z0 * 7)), p['lado']
    deita = a >= c
    linhas_ = max(1, round((z1 - z0) / c if deita else (x1 - x0) / a))
    curto, longo, fim = ((z1 - z0) / linhas_, a, x1 - x0) if deita else ((x1 - x0) / linhas_, c, z1 - z0)
    n = max(1, round(fim / longo))
    passo = fim / n
    g = 0.005 if a > 4 * c else 0.012
    for i in range(linhas_):
        desl = 0.0 if 'xadrez' in p else (i % 2) * 0.5 * passo + rng.uniform(-0.1, 0.1) * passo
        for j in range(n + (1 if desl > 0 else 0)):
            u0, u1 = max(0.0, j * passo - desl), min(fim, (j + 1) * passo - desl)
            cor = p['xadrez'][(i + j) % 2] if 'xadrez' in p else rng.choice(p['tons'])
            if u1 - u0 < 0.03: continue
            r = (x0 + u0 + g, x0 + u1 - g, z0 + i * curto + g, z0 + (i + 1) * curto - g) if deita else (x0 + i * curto + g, x0 + (i + 1) * curto - g, z0 + u0 + g, z0 + u1 - g)
            pols = [[(r[0], r[2]), (r[0], r[3]), (r[1], r[3]), (r[1], r[2])]]
            if limite:
                s = 1 if areaPol(limite) > 0 else -1
                for v, w in zip(limite, limite[1:] + limite[:1]): pols = [q for q in (corta(q, v, w, s) for q in pols) if len(q) > 2]
            for f in furos: pols = tira(pols, f)
            for q in pols:
                if abs(areaPol(q)) < 4e-4: continue
                e = 0 if deita else 1
                m = max(range(len(q)), key=lambda w: abs(q[w][e] - sum(v[e] for v in q) / len(q)) if len(q) > 4 or len(pols) > 1 else 0)
                q = q[m:] + q[:m]
                if len(q) == 4: vira(k, [(v[0], y, v[1]) for v in q], cor, (0, 1, 0))
                else:
                    for v, w in zip(q[1:], q[2:]): vira(k, [(t[0], y, t[1]) for t in (q[0], v, w)], cor, (0, 1, 0))
