from ABISMO_base import *
import ABISMO_vaos
import math

receitas = {
    'pedra': dict(piso='CastleStoneLight', corpo='CastleStone', barriga='CastleStone', trim='CastleStoneLight', fundo='CastleStoneDark', d0=0.36, h=0.62, bocel=0.035, arcos=True),
    'concreto': dict(piso='Concrete', corpo='ConcreteDark', barriga='ConcreteDark', trim='Concrete', fundo='SteelGrayDark', d0=0.34, h=0.28, bocel=0.02, arcos=False),
    'madeira': dict(piso='PlankLight', corpo='PlankDark', barriga='PlankDark', trim='WoodDark', fundo='WoodDark', d0=0.26, h=0.0, bocel=0.04, arcos=False),
    'ferro': dict(piso='MetalPlate', corpo='MetalPlateDark', barriga='MetalPlateDark', trim='MetalDark', fundo='MetalDark', d0=0.24, h=0.0, bocel=0.02, arcos=False)}


def vira(k, pts, cor, fora):
    limpo = [Vector(q) for q in pts]
    limpo = [q for i, q in enumerate(limpo) if (q - limpo[i - 1]).length > 1e-4]
    if len(limpo) < 3: return
    n = sum(((limpo[i] - limpo[0]).cross(limpo[i + 1] - limpo[0]) for i in range(1, len(limpo) - 1)), Vector())
    if n.length < 1e-7: return
    k.pol(limpo if n.dot(Vector(fora)) > 0 else limpo[::-1], cor)


def prisma(k, a, c, secao, lado, cor, pontas=False, cai=0.0):
    a, c = Vector(a), Vector(c)
    p, q = ([o + lado * u + Vector((0, y, 0)) for u, y in secao] for o in (a, c))
    if cai: q = [v - Vector((0, cai if y > 0 else 0, 0)) for v, (_, y) in zip(q, secao)]
    mu, my = sum(u for u, _ in secao) / len(secao), sum(y for _, y in secao) / len(secao)
    for i in range(len(secao)):
        j = (i + 1) % len(secao)
        du, dy = (secao[i][0] + secao[j][0]) / 2 - mu, (secao[i][1] + secao[j][1]) / 2 - my
        borda = Vector((secao[j][1] - secao[i][1], secao[i][0] - secao[j][0]))
        if borda.x * du + borda.y * dy < 0: borda = -borda
        vira(k, (p[i], q[i], q[j], p[j]), cor, lado * borda.x + Vector((0, borda.y, 0)))
    if pontas:
        vira(k, p, cor, a - c)
        vira(k, q, cor, c - a)


perfil_balaustre = ((0.05, 0.05), (0.036, 0.2), (0.066, 0.42), (0.034, 0.76), (0.052, 0.88))


def balaustre(k, cor):
    for (w0, y0), (w1, y1) in zip(perfil_balaustre, perfil_balaustre[1:]):
        a, c = [(-w0, -w0), (w0, -w0), (w0, w0), (-w0, w0)], [(-w1, -w1), (w1, -w1), (w1, w1), (-w1, w1)]
        for i in range(4):
            j = (i + 1) % 4
            k.quad((a[j][0], y0, a[j][1]), (a[i][0], y0, a[i][1]), (c[i][0], y1, c[i][1]), (c[j][0], y1, c[j][1]), cor)


def remate_(k, w, y, claro, sobe=0.125):
    k.tijolo(-w - 0.045, y, -w - 0.045, w + 0.045, y + 0.075, w + 0.045, claro)
    t = w + 0.01
    for p, q in (((-t, -t), (t, -t)), ((t, -t), (t, t)), ((t, t), (-t, t)), ((-t, t), (-t, -t))): vira(k, ((p[0], y + 0.075, p[1]), (q[0], y + 0.075, q[1]), (0, y + 0.075 + sobe, 0)), claro, (p[0] + q[0], 0.3, p[1] + q[1]))


def rumo_de(a, c): return math.degrees(math.atan2(c.x - a.x, c.z - a.z))


def dobra(a, m, c):
    u, v = (m.x - a.x, m.z - a.z), (c.x - m.x, c.z - m.z)
    lu, lv = math.hypot(*u), math.hypot(*v)
    if lu < 0.02 or lv < 0.02: return True
    vira_ = (u[0] * v[0] + u[1] * v[1]) / lu / lv
    return vira_ < 0.88 or abs((m.y - a.y) / lu - (c.y - m.y) / lv) > 0.25


def junta_guardas(linhas, meia, sobra, colunas=()):
    limpas = []
    for linha in linhas:
        pts = []
        for q in linha:
            if not pts or (Vector(q) - pts[-1]).length > 0.03: pts.append(Vector(q))
        if len(pts) > 1: limpas.append(pts)
    quinas = []
    for l, pts in enumerate(limpas):
        for i, q in enumerate(pts):
            if i in (0, len(pts) - 1) or dobra(pts[i - 1], q, pts[i + 1]): quinas.append((l, i))
    dono, grupos = {}, []
    for l, i in quinas:
        q = limpas[l][i]
        perto = next((c for c in colunas if c['x0'] - 0.3 < q.x < c['x1'] + 0.3 and c['z0'] - 0.3 < q.z < c['z1'] + 0.3 and c['y0'] - 0.3 < q.y < c['y1']), None)
        g = next((g for g in grupos if perto is not None and g['coluna'] is perto and abs(g['pts'][0].y - q.y) < 0.9), None) or next((g for g in grupos if any(math.hypot(q.x - p.x, q.z - p.z) < 0.34 and abs(q.y - p.y) < 0.6 for p in g['pts'])), None)
        if g is None:
            g = dict(pts=[], coluna=perto)
            grupos.append(g)
        g['pts'].append(q)
        g['coluna'] = g['coluna'] or perto
        dono[l, i] = g
    trechos = []
    for l, pts in enumerate(limpas):
        atual = [pts[0]]
        for i in range(1, len(pts)):
            atual.append(pts[i])
            if (l, i) not in dono: continue
            if not (len(atual) == 2 and dono[l, i] is dono.get((l, i - 1))): trechos.append((atual, dono.get((l, i - len(atual) + 1)), dono[l, i]))
            atual = [pts[i]]
    for g in grupos:
        maior = max((t for t in trechos if g in t[1:]), key=lambda t: (t[0][0] - t[0][-1]).length, default=None)
        g['giro'] = 0.0 if maior is None else rumo_de(*(maior[0][:2] if maior[1] is g else maior[0][-2:]))
        a = math.radians(g['giro'])
        k = g['coluna']
        cantos_ = g['pts'] + ([Vector((x, 0, z)) for x in (k['x0'] + 0.045, k['x1'] - 0.045) for z in (k['z0'] + 0.045, k['z1'] - 0.045)] if k else [])
        us, vs = [[p.x * c - p.z * s for p in cantos_] for c, s in ((math.cos(a), math.sin(a)), (math.sin(a), -math.cos(a)))]
        mu, mv = (min(us) + max(us)) / 2, (min(vs) + max(vs)) / 2
        g['x'], g['z'] = mu * math.cos(a) + mv * math.sin(a), mv * math.cos(a) - mu * math.sin(a)
        g['w'] = max(meia, max(max(us) - mu, max(vs) - mv) + sobra)
        g['y0'], g['y1'] = min(p.y for p in g['pts']), max(p.y for p in g['pts'])
        g['junto'] = max(us) - min(us) + max(vs) - min(vs) > 0.05
    return [(apara(apara(pts, g0)[::-1], g1)[::-1], g0, g1) for pts, g0, g1 in trechos], grupos


def apara(pts, g, entra=0.04):
    a, c = pts[0], pts[1]
    L = math.hypot(c.x - a.x, c.z - a.z)
    if g is None or L < 0.05: return pts
    q, w = math.radians(g['giro']), max(0.02, g['w'] - entra)
    local = lambda p: ((p.x - g['x']) * math.cos(q) - (p.z - g['z']) * math.sin(q), (p.x - g['x']) * math.sin(q) + (p.z - g['z']) * math.cos(q))
    p, t = local(a), local(c)
    sai = min([((w if t[i] > p[i] else -w) - p[i]) / (t[i] - p[i]) for i in (0, 1) if abs(t[i] - p[i]) > 1e-4 and abs(p[i]) < w] or [0.0])
    return [a.lerp(c, min(sai, 0.8)), *pts[1:]] if sai > 0 else pts


def meios_de(trecho, vao, grupos):
    saida = []
    for a, c in zip(trecho, trecho[1:]):
        d = math.hypot(c.x - a.x, c.z - a.z)
        n = max(1, math.ceil(d / vao - 0.05))
        for i in range(n):
            q = a.lerp(c, i / n)
            if i == 0 and a is trecho[0] or any(math.hypot(q.x - g['x'], q.z - g['z']) < g['w'] + 0.26 and abs(q.y - g['y0']) < 0.7 for g in grupos): continue
            saida.append((q, a, c))
    return saida


def balaustrada(b, linhas, alto=1.0, colunas=()):
    trechos, grupos = junta_guardas(linhas, 0.155, 0.075, colunas)
    k = b.d
    for c in colunas:
        if c['segue'] or any(g['coluna'] is c and g['y1'] + alto > c['y1'] - 0.5 for g in grupos): continue
        with b.frame((c['x0'] + c['x1']) / 2, 0, (c['z0'] + c['z1']) / 2): remate_(k, (c['x1'] - c['x0']) / 2, c['y1'], 'CastleStoneLight')
    for pts, _, _ in trechos:
        a, c = pts[0], pts[-1]
        d = Vector((c.x - a.x, 0, c.z - a.z))
        L = d.length
        if L < 0.06: continue
        giro, lado, n = rumo_de(a, c), Vector((d.z, 0, -d.x)) / L, max(1, round(L / 2.7))
        prisma(k, a, c, ((-0.165, -0.3), (0.165, -0.3), (0.165, 0.06), (0.125, 0.1), (-0.125, 0.1), (-0.165, 0.06)), lado, 'CastleStoneLight')
        prisma(k, a, c, ((-0.1, alto - 0.14), (0.1, alto - 0.14), (0.14, alto - 0.08), (0.14, alto - 0.04), (0.09, alto), (-0.09, alto), (-0.14, alto - 0.04), (-0.14, alto - 0.08)), lado, 'CastleStoneLight')
        for i in range(n):
            p, q = a.lerp(c, i / n), a.lerp(c, (i + 1) / n)
            m = max(1, round((L / n - 0.34) / 0.27))
            for j in range(m):
                o = p.lerp(q, (0.17 + (L / n - 0.34) * (j + 0.5) / m) / (L / n))
                with b.frame(o.x, o.y, o.z, giro): balaustre(k, 'CastleStone')
            if not i: continue
            rumo = d / L
            sobe = Vector((0, (c.y - a.y) / L, 0))
            prisma(k, p - (rumo + sobe) * 0.2, p + (rumo + sobe) * 0.2, ((-0.2, 0.03), (0.2, 0.03), (0.2, 0.2), (0.17, 0.23), (-0.17, 0.23), (-0.2, 0.2)), lado, 'CastleStoneLight', True)
            with b.frame(p.x, p.y, p.z, giro):
                k.tijolo(-0.15, 0.0, -0.15, 0.15, alto + 0.05, 0.15, 'CastleStone', sem='bc')
                remate_(k, 0.15, alto + 0.05, 'CastleStoneLight')
        b.casco([o + lado * s * 0.09 + Vector((0, y, 0)) for o in (a, c) for y in (0.0, alto) for s in (-1, 1)])
    for g in grupos:
        if not any(g in t[1:] for t in trechos): continue
        comeco = any(t[1] is g and t[0][-1].y > t[0][0].y + 0.1 or t[2] is g and t[0][0].y > t[0][-1].y + 0.1 for t in trechos) and len(g['pts']) == 1
        w, y0, y1 = g['w'], g['y0'], g['y1']
        with b.frame(g['x'], 0, g['z'], g['giro']):
            if comeco: k.tijolo(-w - 0.05, y0 - 0.33, -w - 0.05, w + 0.05, y1 + 0.2, w + 0.05, 'CastleStoneLight')
            else:
                k.tijolo(-w - 0.036, y0 - 0.31, -w - 0.036, w + 0.036, y1, w + 0.036, 'CastleStoneLight', sem='c')
                k.tijolo(-w - 0.05, y1 - 0.02, -w - 0.05, w + 0.05, y1 + 0.2, w + 0.05, 'CastleStoneLight')
            k.tijolo(-w, y1 + 0.2, -w, w, y1 + alto + (0.05 if not g['coluna'] else 0.13), w, 'CastleStone', sem='bc')
            remate_(k, w, max(y1 + alto + 0.05, g['coluna']['y1'] if g['coluna'] and not g['coluna']['segue'] and g['coluna']['y1'] < y1 + alto + 0.5 else 0), 'CastleStoneLight', 0.125 if not g['coluna'] else 0.2)
            b.solido(-w, y0, -w, w, y1 + alto, w)


class Lances:
    def __init__(self, c, e, passo):
        self.c, self.e, self.p, self.q = c, e, passo, receitas[e['material']]
        self.k, self.d, self.y0 = c.b.k, c.b.d, e['y0']
        self.solto, self.U, self.vao = e.get('solto'), e['forma'] == 'U', e.get('vao')
        self.pe = self.y0 - (0.5 if e['de'] is None else 0.0)
        o, i, j = Vector(self.M(0, 0, 0)), Vector(self.M(1, 0, 0)), Vector(self.M(0, 1, 0))
        self.S, self.T = i - o, j - o
        self.t0, self.t1 = e['faixa']
        self.w = e['w']
        self.apoios = []
        self.paredes = {}
        if self.U:
            self.v = 1 if e['vira'] == 'd' else -1
            self.L1, self.longe = e['lances'][0][1], e['furo'][1]
            self.volta, self.ym = e['furo'][0], e['lances'][1][5]
            self.fa, self.fc = (self.t0, self.t1) if self.v > 0 else (self.t1, self.t0)
            self.ia, self.ic = self.v * self.w / 2, self.v * (self.w / 2 + e['g'])
            if not self.vao: self.apoios.append(((min(0, self.volta) - 9, (self.ia + self.ic) / 2), (self.L1, (self.ia + self.ic) / 2), e['g'] / 2))
            if self.parede((0, self.fa), (self.L1, self.fa), self.y0, self.ym, -self.v): self.paredes['a'] = True
            if self.parede((self.volta, self.fc), (self.L1, self.fc), self.e['y1'], self.ym, self.v): self.paredes['c'] = True
            for nome, t, lado in (('pa', self.fa, -self.v), ('pc', self.fc, self.v)):
                if self.parede((self.L1 + 0.2, t), (self.longe, t), self.ym, self.ym, lado): self.paredes[nome] = True
            if self.parede((self.longe, self.t0), (self.longe, self.t1), self.ym, self.ym, 0): self.paredes['f'] = True
            for nome, a, b in (('a', (-9, self.fa), (self.L1, self.fa)), ('pa', (self.L1, self.fa), (self.longe, self.fa)), ('c', (-9, self.fc), (self.L1, self.fc)), ('pc', (self.L1, self.fc), (self.longe, self.fc)), ('f', (self.longe, self.t0), (self.longe, self.t1))):
                if nome in self.paredes: self.apoios.append((a, b, 0.0))
        else:
            fim = e['lances'][0][1]
            for nome, t, lado in (('e', self.t0, -1), ('d', self.t1, 1)):
                if self.parede((0, t), (fim, t), self.y0, e['y1'], lado):
                    self.paredes[nome] = True
                    self.apoios.append(((-9, t), (fim + 9, t), 0.0))

    def M(self, s, t, y):
        q = self.e['ponto'](s, t)
        return q[0], y, q[1]

    def parede(self, a, b, ya, yb, lado):
        pts = [self.M(a[0] + (b[0] - a[0]) * i + (0.12 if not lado else 0), a[1] + (b[1] - a[1]) * i + lado * 0.12, ya + (yb - ya) * i + 0.35) for i in (0.1, 0.3, 0.5, 0.7, 0.9)]
        return sum(self.c.em(*q) > 0 for q in pts) >= 3

    def fundura(self, s, t):
        q = self.q
        if not self.apoios: return q['d0'] + q['h'] * 0.35
        r, saida = self.w, q['d0']
        for (s0, t0), (s1, t1), folga in self.apoios:
            L = (s1 - s0) ** 2 + (t1 - t0) ** 2
            m = max(0.0, min(1.0, ((s - s0) * (s1 - s0) + (t - t0) * (t1 - t0)) / L))
            d = max(0.0, math.hypot(s - s0 - m * (s1 - s0), t - t0 - m * (t1 - t0)) - folga)
            if d < r: saida = max(saida, q['d0'] + q['h'] * (1 - math.sqrt(max(0.0, 1 - (1 - d / r) ** 2))))
        return saida

    def quad(self, k, pts, cor, fora): vira(k, [self.M(*q) for q in pts], cor, fora)

    def cortes(self, t0, t1): return [t0 + (t1 - t0) * (1 - math.cos(math.pi * i / 8)) / 2 for i in range(9)]

    def lance(self, i, livres, embute):
        s0, s1, sg, t0, t1, yb, r = self.e['lances'][i]
        p, q, k, cima = self.p, self.q, self.k, Vector((0, 1, 0))
        n = round(abs(s1 - s0) / p) + 1
        linha = lambda s: yb + r + abs(s - s0) / p * r
        ta, tb = t0 - (0.03 if embute[0] else 0), t1 + (0.03 if embute[1] else 0)
        frente, b = -self.S * sg, q['bocel']
        for j in range(n):
            s, y = s0 + sg * j * p, yb + j * r
            if j == n - 1:
                if not (self.U and i == 0): break
                self.quad(k, ((s, ta, y), (s, tb, y), (s, tb, y + r), (s, ta, y + r)), q['corpo'], frente)
                break
            f, topo = s - sg * b, y + r
            self.quad(k, ((s, ta, y), (s, tb, y), (s, tb, topo - 0.055), (s, ta, topo - 0.055)), q['corpo'], frente)
            self.quad(k, ((f, ta, topo - 0.055), (f, tb, topo - 0.055), (f, tb, topo), (f, ta, topo)), q['piso'], frente)
            self.quad(k, ((f, ta, topo - 0.055), (f, tb, topo - 0.055), (s, tb, topo - 0.055), (s, ta, topo - 0.055)), q['corpo'], -cima)
            self.quad(k, ((f, ta, topo), (f, tb, topo), (s + sg * p, tb, topo), (s + sg * p, ta, topo)), q['piso'], cima)
        for t, lado, livre in ((t0, -1, livres[0]), (t1, 1, livres[1])):
            if not livre: continue
            for j in range(n - 1):
                a, c, topo = s0 + sg * j * p, s0 + sg * (j + 1) * p, yb + (j + 1) * r
                ba, bc = (linha(a) - self.fundura(a, t), linha(c) - self.fundura(c, t)) if self.solto else (self.pe, self.pe)
                self.quad(k, ((a, t, ba), (c, t, bc), (c, t, topo), (a, t, topo)), q['corpo'], self.T * lado)
        if self.solto:
            ts = self.cortes(ta, tb)
            for u, w in zip(ts, ts[1:]):
                du, dw = self.fundura(s0, u), self.fundura(s0, w)
                eu, ew = self.fundura(s1, u), self.fundura(s1, w)
                self.quad(k, ((s0, u, linha(s0) - du), (s0, w, linha(s0) - dw), (s1, w, linha(s1) - ew), (s1, u, linha(s1) - eu)), q['barriga'], -cima)
                if i == 0: self.quad(k, ((s0, u, linha(s0) - du), (s0, w, linha(s0) - dw), (s0, w, yb), (s0, u, yb)), q['corpo'], frente)
                if not (self.U and i == 0): self.quad(k, ((s1, u, linha(s1) - eu), (s1, w, linha(s1) - ew), (s1, w, linha(s1) - r), (s1, u, linha(s1) - r)), q['corpo'], -frente)
        elif not (self.U and i == 0): self.quad(k, ((s1, ta, self.pe), (s1, tb, self.pe), (s1, tb, linha(s1) - r), (s1, ta, linha(s1) - r)), q['corpo'], -frente)
        if self.solto:
            partes = [ta + (tb - ta) * j / 3 for j in range(4)]
            for u, w in zip(partes, partes[1:]):
                m = (self.fundura((s0 + s1) / 2, u) + self.fundura((s0 + s1) / 2, w)) / 2
                self.c.b.casco([self.M(s, t, y) for t in (u, w) for s, y in ((s0 - sg * p, yb), (s1, linha(s1)), (s1, linha(s1) - m), (s0, linha(s0) - m))])
        else: self.c.b.casco([self.M(s, t, y) for t in (t0, t1) for s, y in ((s0 - sg * p, yb), (s1, linha(s1)), (s1, self.y0), *(((s0 - sg * p, self.y0),) if yb > self.y0 + 0.1 else ()))])
        self.saias(s0, s1, linha, ((t0, -1, livres[0], embute[0]), (t1, 1, livres[1], embute[1])))

    def saias(self, s0, s1, linha, lados):
        q, m = self.q, self.e['material']
        cai = 0.06 if ABISMO_vaos.chanfro[0] else 0.0
        for t, lado, livre, parede in lados:
            fora = self.T * lado
            a, c = Vector(self.M(s0, t, linha(s0))), Vector(self.M(s1, t, linha(s1)))
            a, c = a + (a - c).normalized() * 0.02, c + (c - a).normalized() * 0.02
            if parede == 2 and abs(linha(s1) - self.e['y1']) < 0.3:
                recua = min(abs(s1 - s0) * 0.5, 0.27)
                fim = s1 - (1 if s1 > s0 else -1) * recua
                c = Vector(self.M(fim, t, linha(fim)))
            if parede == 2: prisma(self.d, a, c, ((-0.08, -0.2), (0.01, -0.2), (0.01, 0.17), (-0.05, 0.17), (-0.08, 0.14)), fora, q['trim'], True)
            if not livre: continue
            if m in ('madeira', 'ferro'):
                b0 = -q['d0'] - 0.1 if self.solto else -0.34
                prisma(self.d, a, c, ((-0.06, b0), (0.034, b0), (0.034, 0.07), (-0.06, 0.07)), fora, q['trim'], True, cai)
            elif self.e['guarda'] != 'pedra': prisma(self.d, a, c, ((-0.15, -0.3), (0.034, -0.3), (0.034, 0.05), (0.012, 0.08), (-0.15, 0.08)), fora, q['trim'], True, cai)
            if not self.solto: self.enfeita(lambda u, y, o: Vector(self.M(u, t + lado * o, y)), min(s0, s1), max(s0, s1), linha, fora)

    def enfeita(self, F, u0, u1, linha, fora):
        q, d, e = self.q, self.d, self.e['material']
        teto = lambda u: linha(u) - 0.3
        if u1 - u0 < 0.9: return
        placa = lambda pts, sai, cor: vira(d, [F(u, y, sai) for u, y in pts], cor, fora)

        def barra(a, c, y0, topo, sai, cor):
            prof = [(a, y0), (c, y0), (c, topo(c)), (a, topo(a))]
            placa(prof, sai, cor)
            for x, s in ((a, -1), (c, 1)): vira(d, [F(x, y0, 0), F(x, y0, sai), F(x, topo(x), sai), F(x, topo(x), 0)], tom(cor), (F(1, 0, 0) - F(0, 0, 0)) * s)
        if e in ('ferro', 'concreto'):
            if max(teto(u0), teto(u1)) - self.y0 > 0.7: self.rodape(F, u0, u1, teto, fora)
            return
        n = max(1, round((u1 - u0) / (2.0 if e == 'pedra' else 1.1)))
        larg = 0.26 if e == 'pedra' else 0.12
        for i in range(n + 1):
            m = u0 + 0.015 + larg / 2 + (u1 - u0 - larg - 0.03) * i / n
            if teto(m) - self.y0 > 0.35: barra(m - larg / 2, m + larg / 2, self.pe, teto, 0.05, q['trim'])
        self.rodape(F, u0, u1, teto, fora)
        if e != 'pedra': return
        for i in range(n):
            a, c = u0 + larg + (u1 - u0 - larg) * i / n, u0 + (u1 - u0 - larg) * (i + 1) / n
            raio = (c - a) / 2 - 0.16
            pe = self.y0 + 0.46
            nasce = min(teto(a), teto(c)) - raio * 0.75 - 0.32
            if raio < 0.3 or nasce < pe + 0.35: continue
            m, passos = (a + c) / 2, 8
            ponto = lambda j, rr: (m - rr * math.cos(math.pi * j / passos), nasce + rr * 1.0 * math.sin(math.pi * j / passos) * 0.9)
            alto = min(3.4, nasce - pe)
            if nasce - pe > alto: nasce = pe + alto
            placa([(m - raio, pe), (m + raio, pe)] + [ponto(j, raio) for j in range(passos, -1, -1)], 0.008, q['fundo'])
            for j in range(passos):
                p0, p1, r0, r1 = ponto(j, raio), ponto(j + 1, raio), ponto(j, raio + 0.17), ponto(j + 1, raio + 0.17)
                placa((p0, p1, r1, r0), 0.06, q['trim'] if j % 2 else 'StoneBlock')
                vira(d, [F(*p0, 0), F(*p1, 0), F(*p1, 0.06), F(*p0, 0.06)], q['corpo'], F(m, nasce, 0) - F(*p0, 0))
                vira(d, [F(*r0, 0), F(*r1, 0), F(*r1, 0.06), F(*r0, 0.06)], q['corpo'], F(*r0, 0) - F(m, nasce, 0))
            for s in (-1, 1):
                x0, x1 = sorted((m + s * raio, m + s * (raio + 0.17)))
                barra(x0, x1, pe, lambda u: nasce, 0.045, q['corpo'])
                barra(x0 - 0.03, x1 + 0.03, nasce - 0.13, lambda u: nasce, 0.075, q['trim'])
            barra(m - raio - 0.2, m + raio + 0.2, pe - 0.1, lambda u: pe, 0.08, q['trim'])

    def rodape(self, F, u0, u1, teto, fora):
        alto = 0.34 if self.e['material'] == 'pedra' else 0.18
        us = [u0 + (u1 - u0) * i / 240 for i in range(241)]
        fundo = [u for u in us if teto(u) - self.y0 > 0.02]
        us = [u for u in us if teto(u) - self.y0 > alto]
        if len(us) < 2: return
        a, c, cor = us[0] - 0.012, us[-1] + 0.012, self.q['fundo'] if self.e['material'] == 'pedra' else self.q['trim']
        for u, w in ((a, fundo[0]), (c, fundo[-1])):
            if abs(u - w) > 0.03: vira(self.d, [F(u, self.pe, 0.07), F(w, self.pe, 0.07), F(u, self.y0 + alto, 0.07)], cor, fora)
        vira(self.d, [F(a, self.pe, 0.07), F(c, self.pe, 0.07), F(c, self.y0 + alto, 0.07), F(a, self.y0 + alto, 0.07)], cor, fora)
        vira(self.d, [F(a, self.y0 + alto, 0), F(c, self.y0 + alto, 0), F(c, self.y0 + alto, 0.07), F(a, self.y0 + alto, 0.07)], cor, (0, 1, 0))
        for u, s in ((a, -1), (c, 1)): vira(self.d, [F(u, self.pe, 0), F(u, self.pe, 0.07), F(u, self.y0 + alto, 0.07), F(u, self.y0 + alto, 0)], cor, (F(1, 0, 0) - F(0, 0, 0)) * s)

    def patamar(self):
        q, k, ym, r, cima = self.q, self.k, self.ym, self.e['r'], Vector((0, 1, 0))
        cai = 0.06 if ABISMO_vaos.chanfro[0] else 0.0
        ta, tb = self.t0 - (0.03 if self.dentro('pa', self.t0) else 0), self.t1 + (0.03 if self.dentro('pa', self.t1) else 0)
        lf = self.longe + (0.03 if 'f' in self.paredes else 0)
        self.quad(k, ((self.L1, ta, ym), (self.L1, tb, ym), (lf, tb, ym), (lf, ta, ym)), q['piso'], cima)
        lados = [(t, s, not self.dentro('pa', t)) for t, s in ((self.t0, -1), (self.t1, 1))]
        a0, a1 = sorted((self.fa, self.ia))
        c0, c1 = sorted((self.fc, self.ic))
        g0, g1 = sorted((self.ia, self.ic))
        if self.solto:
            ts = sorted({*self.cortes(a0 if a0 > ta + 0.05 else ta, a1 if a1 < tb - 0.05 else tb), *self.cortes(c0 if c0 > ta + 0.05 else ta, c1 if c1 < tb - 0.05 else tb), *([g0 + (g1 - g0) * i / 4 for i in range(5)] if self.vao else ())})
            ts = [t for i, t in enumerate(ts) if i == 0 or t - ts[i - 1] > 1e-4]
            ss = self.cortes(self.L1, lf)
            y = lambda s, t: ym - self.fundura(s, t)
            for t, u in zip(ts, ts[1:]):
                for s, w in zip(ss, ss[1:]): self.quad(k, ((s, t, y(s, t)), (s, u, y(s, u)), (w, u, y(w, u)), (w, t, y(w, t))), q['barriga'], -cima)
                m = (t + u) / 2
                if c0 - 0.04 < m < c1 + 0.04: self.quad(k, ((self.L1, t, y(self.L1, t)), (self.L1, u, y(self.L1, u)), (self.L1, u, ym + r), (self.L1, t, ym + r)), q['corpo'], -self.S)
                elif self.vao and g0 < m < g1: self.quad(k, ((self.L1, t, y(self.L1, t)), (self.L1, u, y(self.L1, u)), (self.L1, u, ym), (self.L1, t, ym)), q['corpo'], -self.S)
                if 'f' not in self.paredes: self.quad(k, ((lf, t, y(lf, t)), (lf, u, y(lf, u)), (lf, u, ym), (lf, t, ym)), q['corpo'], self.S)
            for t, lado, livre in lados:
                if not livre: continue
                for s, w in zip(ss, ss[1:]): self.quad(k, ((s, t, y(s, t)), (w, t, y(w, t)), (w, t, ym), (s, t, ym)), q['corpo'], self.T * lado)
        else:
            if self.vao: self.quad(k, ((self.L1, g0, self.pe), (self.L1, g1, self.pe), (self.L1, g1, ym), (self.L1, g0, ym)), q['corpo'], -self.S)
            if 'f' not in self.paredes: self.quad(k, ((lf, ta, self.pe), (lf, tb, self.pe), (lf, tb, ym), (lf, ta, ym)), q['corpo'], self.S)
            for t, lado, livre in lados:
                if livre: self.quad(k, ((self.L1, t, self.pe), (lf, t, self.pe), (lf, t, ym), (self.L1, t, ym)), q['corpo'], self.T * lado)
        reto = lambda s: ym
        self.saias(self.L1, lf, reto, [(t, lado, livre, 0 if livre else 2) for t, lado, livre in lados])
        borda = []
        if 'f' in self.paredes: borda.append((self.longe, 1, False, ta, tb))
        else: borda.append((lf, 1, True, ta, tb))
        if self.vao: borda.append((self.L1, -1, True, g0, g1))
        for s, lado, livre, u, w in borda:
            fora = self.S * lado
            a, c = self.M(s, u - 0.02, ym), self.M(s, w + 0.02, ym)
            if not livre: prisma(self.d, a, c, ((-0.08, -0.2), (0.01, -0.2), (0.01, 0.17), (-0.05, 0.17), (-0.08, 0.14)), fora, q['trim'])
            elif self.e['guarda'] != 'pedra': prisma(self.d, a, c, ((-0.15, -0.3), (0.034, -0.3), (0.034, 0.05), (0.012, 0.08), (-0.15, 0.08)), fora, q['trim'], True, cai)
            if livre and not self.solto: self.enfeita(lambda t, y, o, s=s, lado=lado: Vector(self.M(s + lado * o, t, y)), u, w, reto, fora)
        v = [self.M(s, t, 0) for s in (self.L1, self.longe) for t in (self.t0, self.t1)]
        self.c.b.solido(min(m[0] for m in v), ym - 0.45 if self.solto else self.y0, min(m[2] for m in v), max(m[0] for m in v), ym, max(m[2] for m in v))

    def dentro(self, nome, t): return ('pa' if abs(t - self.fa) < 0.01 else 'pc') in self.paredes

    def espinha(self):
        q, e, meio = self.q, self.e, (self.ia + self.ic) / 2
        w = abs(self.ic - self.ia) / 2
        topo = e['y1'] - 0.012 if e['segue'] else self.ym + 0.02
        sai = 0.06 if e['material'] in ('pedra', 'concreto') else 0.045
        ini = max(0.0, self.volta)
        fim = e['y1'] + (-0.012 if e['segue'] else 0.02)
        for s0, s1, alto in ((self.L1 - 0.3, self.L1 + 0.05, topo), (ini - 0.03, ini + 0.32, fim)):
            m, meia = (s0 + s1) / 2, (s1 - s0) / 2
            caixa = lambda y0, y1, x, cor: self.caixa(m - meia - x, m + meia + x, meio - w - sai - x, meio + w + sai + x, y0, y1, cor)
            caixa(self.y0 if e['de'] else self.pe, alto, 0, q['trim'] if e['material'] == 'madeira' else q['corpo'])
            if e['material'] != 'pedra': continue
            caixa(self.y0, self.y0 + 0.5, 0.05, q['trim'])
            for y in (self.ym - self.q['d0'] - self.q['h'] - 0.1, e['y1'] - 0.62):
                if y > self.y0 + 1.4 and y + 0.26 < alto + 0.3:
                    caixa(y, y + 0.1, 0.035, q['trim'])
                    caixa(y + 0.1, y + 0.24, 0.07, q['trim'])

    def caixa(self, s0, s1, t0, t1, y0, y1, cor):
        sem = 'b' if y0 < self.y0 + 0.01 else ''
        a, c = self.M(s0, t0, y0), self.M(s1, t1, y1)
        self.d.tijolo(min(a[0], c[0]), y0, min(a[2], c[2]), max(a[0], c[0]), y1, max(a[2], c[2]), cor, sem=sem)

    def arco(self, a, c, dentro, topo, fl, larg=0.3, passos=12):
        q, cima = self.q, Vector((0, 1, 0))
        P = lambda u, o, y: Vector(self.M(a[0] + (c[0] - a[0]) * u + dentro[0] * o, a[1] + (c[1] - a[1]) * u + dentro[1] * o, y))
        baixo = lambda u: topo(u) - 0.02 - fl * (1 - math.sqrt(max(0.0, 1 - (2 * u - 1) ** 2)))
        fora = P(0.5, 0, 0) - P(0.5, 1, 0)
        us = [(1 - math.cos(math.pi * i / passos)) / 2 for i in range(passos + 1)]
        for i, (u, w) in enumerate(zip(us, us[1:])):
            for o, s in ((-0.03, 1), (larg, -1)): vira(self.k, (P(u, o, baixo(u)), P(w, o, baixo(w)), P(w, o, topo(w) + 0.06), P(u, o, topo(u) + 0.06)), q['corpo'], fora * s)
            vira(self.k, (P(u, -0.03, baixo(u)), P(w, -0.03, baixo(w)), P(w, larg, baixo(w)), P(u, larg, baixo(u))), q['barriga'], -cima)
            alt = 0.2
            vira(self.d, (P(u, -0.06, baixo(u)), P(w, -0.06, baixo(w)), P(w, -0.06, min(topo(w), baixo(w) + alt)), P(u, -0.06, min(topo(u), baixo(u) + alt))), q['trim'] if i % 2 else 'StoneBlock', fora)
            vira(self.d, (P(u, -0.06, baixo(u)), P(w, -0.06, baixo(w)), P(w, -0.03, baixo(w)), P(u, -0.03, baixo(u))), q['trim'], -cima)
            vira(self.d, (P(u, -0.06, min(topo(u), baixo(u) + alt)), P(w, -0.06, min(topo(w), baixo(w) + alt)), P(w, 0, min(topo(w), baixo(w) + alt)), P(u, 0, min(topo(u), baixo(u) + alt))), q['trim'], cima)

    def pilares(self):
        e, q, r = self.e, self.q, self.e['r']
        for (s0, s1, t0, t1), alto, nasce in e['pilares']:
            m, n, x, z = (s0 + s1) / 2, (t0 + t1) / 2, abs(s1 - s0) / 2, abs(t1 - t0) / 2
            caixa = lambda y0, y1, o, cor: self.caixa(m - x - o, m + x + o, n - z - o, n + z + o, y0, y1, cor)
            if not self.solto:
                caixa(self.y0, self.y0 + 0.5, 0.064, q['trim'])
                caixa(self.y0 + 0.5, self.y0 + 0.62, 0.035, q['trim'])
            for y in (nasce,) if nasce > self.y0 + 1.2 and (nasce < alto - 0.2) else ():
                caixa(y - 0.24, y - 0.12, 0.035, q['trim'])
                caixa(y - 0.12, y, 0.06, q['trim'])
            a, c = self.M(s0, t0, 0), self.M(s1, t1, 0)
            self.c.colunas.append(dict(x0=min(a[0], c[0]), x1=max(a[0], c[0]), z0=min(a[2], c[2]), z1=max(a[2], c[2]), y0=self.y0, y1=alto, segue=e['segue']))
        if not self.solto or self.c.op.get('sem_arcos'): return
        L, w, v = self.L1, e['pilar'], self.v
        la = lambda s: e['y0'] + r + s / self.p * r
        lc = lambda s: self.ym + r + (L - s) / self.p * r
        for (_, s0), (s1, _) in zip(e['partes'], e['partes'][1:]):
            self.arco((s0, self.ia), (s1, self.ia), (0, -v), lambda u: la(s0 + (s1 - s0) * u) - q['d0'], 0.95)
            self.arco((s0, self.ic), (s1, self.ic), (0, v), lambda u: lc(s0 + (s1 - s0) * u) - q['d0'], 0.95)
        self.arco((L, self.ia + v * w), (L, self.ic - v * w), (1, 0), lambda u: self.ym - q['d0'], 0.7, passos=10)

    def viga(self):
        q = self.q
        if not self.solto or self.e['material'] not in ('madeira', 'ferro'): return
        for i, (s0, s1, sg, t0, t1, yb, r) in enumerate(self.e['lances']):
            n = max(2, round(abs(s1 - s0) / 1.1))
            for j in range(1, n):
                s = s0 + (s1 - s0) * j / n
                y = yb + r + abs(s - s0) / self.p * r - q['d0']
                self.caixa(s - 0.06, s + 0.06, t0, t1, y - 0.12, y + 0.04, q['trim'])
        if self.U:
            for s in (self.L1 + 0.1, self.longe - 0.1): self.caixa(s - 0.08, s + 0.08, self.t0, self.t1, self.ym - q['d0'] - 0.16, self.ym - q['d0'] + 0.05, q['trim'])

    def tudo(self):
        if self.U:
            pa, pc, meio = 'a' in self.paredes, 'c' in self.paredes, bool(self.vao)
            lados = lambda parede: ((not parede, meio) if self.v > 0 else (meio, not parede), (2 if parede else 0, 0) if self.v > 0 else (0, 2 if parede else 0))
            self.lance(0, *lados(pa))
            l, m = lados(pc)
            self.lance(1, l[::-1], m[::-1])
            self.patamar()
            if self.vao: self.pilares()
            else: self.espinha()
            if not self.solto:
                a, c = sorted((self.ic, self.fc))
                self.enfeita(lambda t, y, o: Vector(self.M(self.volta - o, t, y)), a, c, lambda t: self.e['y1'] - 0.1, -self.S)
        else:
            e, d = 'e' in self.paredes, 'd' in self.paredes
            self.lance(0, (not e, not d), (2 if e else 0, 2 if d else 0))
        self.viga()
        if self.U and self.solto:
            for s0, s1 in self.e['arcos']: self.arco((s0, self.fa), (s1, self.fa), (0, self.v), lambda u: self.y0 + self.e['r'] + min(self.L1, s0 + (s1 - s0) * u) / self.p * self.e['r'] - (self.e['r'] if s0 >= self.L1 else 0) - self.q['d0'] + 0.06, 1.0)
