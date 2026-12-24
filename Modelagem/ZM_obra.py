from ZONAS_kit import *
import json
import numpy as np

terra, cheio, ar, vazio, fora = range(5)
lisa = [(99.0, 'PlasterWhite')]


class Op:
    def __init__(self, tipo, grupo, caixa, estilo=None, colide=True, massa=False):
        self.tipo, self.grupo, self.caixa, self.estilo, self.colide, self.massa = tipo, grupo, caixa, estilo or {}, colide, massa


def estilo(piso='Concrete', parede='PlasterWhite', teto='PlasterWhite', barra=None, altura=1.2, friso=None, rodape='MetalDark', xadrez=None, faixas=None):
    if faixas is None:
        faixas = [(0.12, rodape)] if rodape else []
        if barra: faixas.append((altura, barra))
        if barra and friso: faixas.append((altura + 0.07, friso))
        faixas.append((99.0, parede))
    return dict(piso=piso, teto=teto, faixas=faixas, xadrez=xadrez)


class Obra:
    def __init__(self, alcance=70.0, fundo=-18.0, alto=60.0):
        self.a = alcance
        self.ops = [Op(terra, '', (-alcance, alcance, fundo, 0.0, -alcance, alcance)), Op(fora, '', (-alcance, alcance, 0.0, alto, -alcance, alcance))]
        self.portas, self.janelas, self.salas, self.redondos = [], [], {}, []

    def poe(self, tipo, grupo, x0, x1, y0, y1, z0, z1, est=None, colide=True, massa=False):
        c = tuple(round(v, 4) for v in (min(x0, x1), max(x0, x1), min(y0, y1), max(y0, y1), min(z0, z1), max(z0, z1)))
        self.ops.append(Op(tipo, grupo, c, est, colide, massa))
        return c

    def massa(self, grupo, x0, x1, y0, y1, z0, z1, est): return self.poe(cheio, grupo, x0, x1, y0, y1, z0, z1, est, True, True)

    def sala(self, nome, x0, x1, z0, z1, y0, y1, est, titulo=None):
        self.poe(ar, nome, x0, x1, y0, y1, z0, z1, est)
        if nome not in self.salas: self.salas[nome] = dict(caixa=(x0, x1, y0, y1, z0, z1), titulo=titulo or nome)
        return self.salas[nome]

    def mais(self, nome, x0, x1, z0, z1, y0, y1, est=None): return self.poe(ar, nome, x0, x1, y0, y1, z0, z1, est or self.estilo_de(nome))

    def estilo_de(self, nome): return next(o.estilo for o in self.ops if o.grupo == nome and o.tipo == ar)

    def bloco(self, x0, x1, z0, z1, y0, y1, cor, grupo='', topo=None, faixas=None, colide=True):
        est = dict(piso=topo or cor, teto=cor, faixas=faixas or [(99.0, cor)], xadrez=None)
        return self.poe(cheio, grupo, x0, x1, y0, y1, z0, z1, est, colide)

    def mudo(self, x0, x1, z0, z1, y0, y1): return self.poe(vazio, '', x0, x1, y0, y1, z0, z1)

    def em(self, x, y, z):
        for o in reversed(self.ops):
            a, b, c, d, e, f = o.caixa
            if a <= x < b and c <= y < d and e <= z < f: return o
        return self.ops[0]

    def muro(self, x, y, z, eixo):
        fim = []
        for s in (-1, 1):
            q, passo = 0.0, 0.01
            while q < 6 and self.em(x + (s * q if eixo == 'z' else 0), y, z + (s * q if eixo == 'x' else 0)).tipo in (terra, cheio): q += passo
            fim.append(round((x if eixo == 'z' else z) + s * q, 2))
        return min(fim), max(fim)

    def abre(self, grupo, x, z, eixo, larg, y0, alt, est=None, fundo=None):
        a, b = fundo or self.muro(x, y0 + min(1.0, alt * 0.5), z, eixo)
        if b - a < 0.05 or b - a > 5.5: raise ValueError('vao sem parede em %.2f %.2f %.2f %s: %.2f' % (x, y0, z, eixo, b - a))
        e = est or self.estilo_de(grupo)
        e = dict(e, xadrez=None)
        if eixo == 'x': self.poe(ar, grupo, x - larg / 2, x + larg / 2, y0, y0 + alt, a, b, e)
        else: self.poe(ar, grupo, a, b, y0, y0 + alt, z - larg / 2, z + larg / 2, e)
        return a, b

    def porta(self, grupo, x, z, eixo, larg=1.2, y0=0.0, alt=2.25, tipo='aco', est=None, fundo=None, **mais):
        a, b = self.abre(grupo, x, z, eixo, larg, y0, alt, est, fundo)
        p = dict(grupo=grupo, x=x if eixo == 'x' else (a + b) / 2, z=z if eixo == 'z' else (a + b) / 2, eixo=eixo, larg=larg, y=y0, alt=alt, esp=b - a, tipo=tipo, **mais)
        self.portas.append(p)
        return p

    def janela(self, grupo, x, z, eixo, larg, y0, alt, tipo='vidro', est=None, **mais):
        a, b = self.abre(grupo, x, z, eixo, larg, y0, alt, est)
        p = dict(grupo=grupo, x=x if eixo == 'x' else (a + b) / 2, z=z if eixo == 'z' else (a + b) / 2, eixo=eixo, larg=larg, y=y0, alt=alt, esp=b - a, tipo=tipo, **mais)
        self.janelas.append(p)
        return p

    def monta(self):
        eixos = [sorted({c for o in self.ops for c in o.caixa[i * 2:i * 2 + 2]}) for i in range(3)]
        self.linhas = []
        for e in eixos:
            limpo = [e[0]]
            for v in e[1:]:
                if v - limpo[-1] > 0.0015: limpo.append(v)
            self.linhas.append(np.array(limpo))
        lx, ly, lz = self.linhas
        self.ids = np.zeros((len(lx) - 1, len(ly) - 1, len(lz) - 1), np.int16)
        onde = lambda l, v: int(np.argmin(np.abs(l - v)))
        for i, o in enumerate(self.ops):
            a, b, c, d, e, f = o.caixa
            self.ids[onde(lx, a):onde(lx, b), onde(ly, c):onde(ly, d), onde(lz, e):onde(lz, f)] = i
        self.tipos = np.array([o.tipo for o in self.ops])
        self.grade = self.tipos[self.ids]
        print('GRADE', self.ids.shape)

    def cor(self, oar, osol, lado, y):
        a, s = self.ops[oar], self.ops[osol]
        proprio = s.tipo == cheio and s.estilo and (not s.massa or a.tipo == fora)
        o = s if proprio else a
        e = o.estilo
        if not e: return 'Concrete', None
        if lado != 'parede': return e[lado], (e.get('xadrez') if lado == 'piso' and not proprio else None)
        for h, c in e['faixas']:
            if y < o.caixa[2] + h: return c, None
        return e['faixas'][-1][1], None

    def recorte(self, grupo, externo=False):
        alvo = np.array([i for i, o in enumerate(self.ops) if (o.grupo == grupo and (o.tipo == cheio if externo else o.tipo == ar))])
        dentro = np.isin(self.ids, alvo)
        if not dentro.any(): return None
        faixa = []
        for ax in range(3):
            onde = np.where(dentro.any(axis=tuple(k for k in range(3) if k != ax)))[0]
            faixa.append((max(0, onde[0] - 1), min(self.ids.shape[ax], onde[-1] + 2)))
        sub = self.ids[faixa[0][0]:faixa[0][1], faixa[1][0]:faixa[1][1], faixa[2][0]:faixa[2][1]]
        linhas = [self.linhas[ax][faixa[ax][0]:faixa[ax][1] + 1] for ax in range(3)]
        for ax in range(3):
            n = sub.shape[ax]
            guarda = [0] + [i for i in range(1, n) if not np.array_equal(np.take(sub, i, ax), np.take(sub, i - 1, ax))]
            sub = np.take(sub, guarda, ax)
            linhas[ax] = np.append(linhas[ax][guarda], linhas[ax][-1])
        cortes = [set(), set(), set()]
        for i in np.unique(sub):
            o = self.ops[i]
            if o.estilo and (i in alvo or o.tipo == cheio):
                for h, _ in o.estilo['faixas']: cortes[1].add(round(o.caixa[2] + h, 4))
            if o.estilo and i in alvo and o.estilo.get('xadrez'):
                t = o.estilo['xadrez'][0]
                for ax, (p, q) in ((0, (o.caixa[0], o.caixa[1])), (2, (o.caixa[4], o.caixa[5]))):
                    n = max(1, round((q - p) / t))
                    cortes[ax] |= {round(p + (q - p) * r / n, 4) for r in range(1, n)}
        for ax in range(3):
            novas, indices = [linhas[ax][0]], []
            for i in range(len(linhas[ax]) - 1):
                p, q = linhas[ax][i], linhas[ax][i + 1]
                for c in sorted(v for v in cortes[ax] if p + 0.004 < v < q - 0.004):
                    novas.append(c)
                    indices.append(i)
                novas.append(q)
                indices.append(i)
            sub = np.take(sub, indices, ax)
            linhas[ax] = np.array(novas)
        return sub, linhas, set(int(i) for i in alvo)

    def faces(self, grupo, externo=False):
        r = self.recorte(grupo, externo)
        if r is None: return []
        sub, l, alvo = r
        t = self.tipos[sub]
        saida = []
        for ax in range(3):
            n = sub.shape[ax]
            a, b = np.take(sub, range(n - 1), ax), np.take(sub, range(1, n), ax)
            ta, tb = np.take(t, range(n - 1), ax), np.take(t, range(1, n), ax)
            for cima in (True, False):
                solido, vao, ts, tv = (a, b, ta, tb) if cima else (b, a, tb, ta)
                if externo: marca = np.isin(solido, list(alvo)) & (tv == fora)
                else: marca = np.isin(vao, list(alvo)) & ((ts == terra) | (ts == cheio))
                for i, j, k in zip(*np.where(marca)):
                    idx = [i, j, k]
                    p = l[ax][idx[ax] + 1]
                    u, w = [q for q in range(3) if q != ax]
                    u0, u1, w0, w1 = l[u][idx[u]], l[u][idx[u] + 1], l[w][idx[w]], l[w][idx[w] + 1]
                    meio = (l[1][j] + l[1][j + 1]) / 2
                    lado = 'parede' if ax != 1 else 'piso' if cima else 'teto'
                    cor, xadrez = self.cor(int(vao[i, j, k]), int(solido[i, j, k]), lado, meio)
                    if xadrez:
                        o = self.ops[int(vao[i, j, k])]
                        nx, nz = max(1, round((o.caixa[1] - o.caixa[0]) / xadrez[0])), max(1, round((o.caixa[5] - o.caixa[4]) / xadrez[0]))
                        cx, cz = ((u0 + u1) / 2 - o.caixa[0]) / (o.caixa[1] - o.caixa[0]) * nx, ((w0 + w1) / 2 - o.caixa[4]) / (o.caixa[5] - o.caixa[4]) * nz
                        if (int(cx) + int(cz)) % 2: cor = xadrez[1]
                    quina = []
                    for uu, ww in ((u0, w0), (u1, w0), (u1, w1), (u0, w1)):
                        q = [0, 0, 0]
                        q[ax], q[u], q[w] = p, uu, ww
                        quina.append(tuple(q))
                    positivo = (Vector(quina[1]) - Vector(quina[0])).cross(Vector(quina[2]) - Vector(quina[1]))[ax] > 0
                    if positivo != cima: quina.reverse()
                    saida.append((quina, cor))
        return saida

    def pele(self, kit, grupo, externo=False):
        faces = self.faces(grupo, externo)
        if not faces: return 0
        bm = bmesh.new()
        nos, cores = {}, []
        for quina, cor in faces:
            vs = []
            for p in quina:
                chave = tuple(round(v, 3) for v in p)
                if chave not in nos: nos[chave] = bm.verts.new(p)
                vs.append(nos[chave])
            if cor not in cores: cores.append(cor)
            f = bm.faces.new(vs)
            f.material_index = cores.index(cor)
        bm.normal_update()
        bmesh.ops.dissolve_limit(bm, angle_limit=0.01, use_dissolve_boundaries=False, verts=bm.verts[:], edges=bm.edges[:], delimit={'MATERIAL'})
        total = 0
        for f in bm.faces:
            g = kit.bm.faces.new([kit.bm.verts.new(kit.m @ v.co) for v in f.verts])
            g.material_index = kit.slot(cores[f.material_index])
            total += len(f.verts) - 2
        bm.free()
        return total

    def colisores(self):
        solido = np.isin(self.ids, [i for i, o in enumerate(self.ops) if o.tipo == terra or (o.tipo == cheio and o.colide)])
        obra = np.isin(self.ids, [i for i, o in enumerate(self.ops) if o.tipo == cheio and o.colide])

        def perto(m):
            for ax in range(3):
                n = m.copy()
                frente = [slice(None)] * 3
                tras = [slice(None)] * 3
                frente[ax], tras[ax] = slice(1, None), slice(None, -1)
                n[tuple(frente)] |= m[tuple(tras)]
                n[tuple(tras)] |= m[tuple(frente)]
                m = n
            return m
        falta = (solido & perto(self.grade == ar)) | (obra & perto(self.grade == fora))
        caixas = []
        ordem = np.argwhere(falta)
        for i, j, k in ordem:
            if not falta[i, j, k]: continue
            lo, hi = [i, j, k], [i + 1, j + 1, k + 1]
            for ax in (0, 2, 1):
                for sentido in (1, -1):
                    while True:
                        novo = hi[ax] if sentido > 0 else lo[ax] - 1
                        if novo < 0 or novo >= solido.shape[ax]: break
                        corte = [slice(lo[q], hi[q]) for q in range(3)]
                        corte[ax] = novo
                        corte = tuple(corte)
                        if not solido[corte].all() or not falta[corte].any(): break
                        if sentido > 0: hi[ax] += 1
                        else: lo[ax] -= 1
            falta[lo[0]:hi[0], lo[1]:hi[1], lo[2]:hi[2]] = False
            caixas.append(tuple(float(self.linhas[ax][q]) for ax in range(3) for q in (lo[ax], hi[ax])))
        for a, b, c, d, e, f in caixas: Kit.solids.append([Vector((x, y, z)) for x in (a, b) for y in (c, d) for z in (e, f)])
        print('COLISORES', len(caixas))
        return caixas

    def grupos(self): return list(dict.fromkeys(o.grupo for o in self.ops if o.tipo == ar and o.grupo))

    def fachadas(self): return list(dict.fromkeys(o.grupo for o in self.ops if o.massa and o.grupo))

    def sobrepostas(self):
        por = {}
        for o in self.ops:
            if o.tipo == ar and o.grupo: por.setdefault(o.grupo, o.caixa)
        nomes = list(por)
        for i, a in enumerate(nomes):
            for b in nomes[i + 1:]:
                p, q = por[a], por[b]
                if all(min(p[k + 1], q[k + 1]) - max(p[k], q[k]) > 0.01 for k in (0, 2, 4)): print('SOBREPOSTAS', a, b)

    def planta(self, caminho, niveis):
        dados = dict(niveis=niveis, ops=[(o.tipo, o.grupo, o.caixa, o.massa) for o in self.ops], salas={n: s for n, s in self.salas.items()}, portas=self.portas, janelas=self.janelas, redondos=self.redondos)
        json.dump(dados, open(caminho, 'w', encoding='utf8'))


def moldura(k, p, cor='MetalPlateDark', borda=0.1, sai=0.035, soleira='MetalDark'):
    w, h, e = p['larg'], p['alt'], p['esp'] + sai * 2
    with k.frame(p['x'], p['y'], p['z'], 0 if p['eixo'] == 'x' else 90):
        for s in (-1, 1): k.box((s * (w / 2 + borda / 2 - 0.03), (h - 0.03) / 2, 0), (borda, h - 0.03, e), cor, bevel=0.014)
        k.box((0, h - 0.03 + borda / 2, 0), (w + borda * 2 - 0.06 + 0.04, borda, e + 0.012), cor, bevel=0.014)
        if soleira: k.box((0, 0.006, 0), (w - 0.06, 0.012, p['esp'] + 0.02), soleira)


def anel(r, y, lados=24, cx=0.0, cz=0.0):
    q = r / math.cos(math.pi / lados)
    return [(cx + math.sin(math.tau * (i + 0.5) / lados) * q, y, cz + math.cos(math.tau * (i + 0.5) / lados) * q) for i in range(lados)]


def tubo_redondo(o, k, cx, cz, r, y0, y1, faixas, vaos=(), lados=24, folga=0.6, espessura=0.35):
    alturas = sorted({y0, y1} | {min(y1, max(y0, y0 + h)) for h, _ in faixas} | {v for a, b, c in vaos for v in (b, b + c)})
    passo = 360.0 / lados
    lado = 2 * r * math.tan(math.pi / lados)
    cor = lambda y: next(c for h, c in faixas if y < y0 + h)
    for i in range(lados):
        ang = i * passo
        with k.frame(cx, 0, cz, ang):
            meus = [(b, b + c) for a, b, c in vaos if abs((a - ang + 180) % 360 - 180) < 0.1]
            for a, b in zip(alturas, alturas[1:]):
                if b - a < 0.002: continue
                m = (a + b) / 2
                if any(lo < m < hi for lo, hi in meus): continue
                k.face([(-lado / 2, a, r), (-lado / 2, b, r), (lado / 2, b, r), (lado / 2, a, r)], cor(m))
            livre, y = [], y0
            for lo, hi in sorted(meus):
                if lo > y + 0.01: livre.append((y, lo))
                y = hi
            if y1 > y + 0.01: livre.append((y, y1))
            for a, b in livre: k.solid(k.m, [(sx * (lado / 2 + (0.05 if zz else 0)), yy, r + zz) for sx in (-1, 1) for yy in (a, b) for zz in (0, espessura)])


def boca_redonda(k, cx, cz, r, ang, y0, alt, ate, piso='Concrete', parede='Concrete', teto='Concrete', lados=24):
    lado = 2 * r * math.tan(math.pi / lados)
    with k.frame(cx, 0, cz, ang):
        a, b, h = -lado / 2, lado / 2, y0 + alt
        k.face([(a, y0, r), (a, y0, ate), (b, y0, ate), (b, y0, r)], piso)
        k.face([(a, h, r), (b, h, r), (b, h, ate), (a, h, ate)], teto)
        k.face([(a, y0, r), (a, h, r), (a, h, ate), (a, y0, ate)], parede)
        k.face([(b, y0, r), (b, y0, ate), (b, h, ate), (b, h, r)], parede)
        k.solid(k.m, [(x, y, z) for x in (a, b) for y in (y0 - 0.3, y0) for z in (r - 0.02, ate)])
        k.solid(k.m, [(x, y, z) for x in (a, b) for y in (h, h + 0.3) for z in (r, ate)])
        for s in (-1, 1): k.solid(k.m, [(s * (b + q), y, z) for q in (0, 0.3) for y in (y0 - 0.3, h + 0.3) for z in (r, ate)])
    return lado


def tampa_redonda(k, cx, cz, r, x0, x1, z0, z1, y, cor, cima=True, lados=24):
    dentro = [Vector(p) for p in anel(r, y, lados, cx, cz)]
    cantos = [(x1, z1), (x1, z0), (x0, z0), (x0, z1)]

    def borda(p):
        d = p - Vector((cx, y, cz))
        t = min(((x1 - cx) if d.x > 0 else (x0 - cx)) / d.x if abs(d.x) > 1e-6 else 1e9, ((z1 - cz) if d.z > 0 else (z0 - cz)) / d.z if abs(d.z) > 1e-6 else 1e9)
        return Vector((cx, y, cz)) + d * t
    lado_de = lambda q: 0 if abs(q.x - x1) < 1e-4 else 2 if abs(q.x - x0) < 1e-4 else 3 if abs(q.z - z1) < 1e-4 else 1
    for i in range(lados):
        a, b = dentro[i], dentro[(i + 1) % lados]
        c, d = borda(a), borda(b)
        pts = [a, c]
        if lado_de(c) != lado_de(d):
            canto = min(cantos, key=lambda q: (Vector((q[0], y, q[1])) - (c + d) / 2).length)
            pts.append(Vector((canto[0], y, canto[1])))
        pts += [d, b]
        f = k.face([tuple(p) for p in pts], cor)
        f.normal_update()
        if (f.normal.y > 0) != cima: f.normal_flip()
    return dentro
