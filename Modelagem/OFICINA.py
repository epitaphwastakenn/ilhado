from OFICINA_corpo import *
from OFICINA_olhar import estica, hasteia, olha, pilar_ate
from ABISMO_foto import tochas_reais
from ABISMO_marcenaria import cabe_escritas, escrita
import ABISMO_vaos
from OFICINA_casco import tampa_cascos
from OFICINA_longe import poe_longe
from OFICINA_descola import descola
from OFICINA_nome import enterra, tira_tapados
import importlib, json, time

modulos = [importlib.import_module(m) for m in ('OFICINA_acervo_vila', 'OFICINA_acervo_mer', 'OFICINA_acervo_cidade') if os.path.exists(os.path.join(os.path.dirname(os.path.abspath(__file__)), m + '.py'))]


def chama_de(nome): return next((m.chamas[nome] for m in modulos + [q for n, q in list(sys.modules.items()) if n.startswith('OFICINA_acervo')] if nome in getattr(m, 'chamas', {})), None)


def brilho_de(nome): return next((m.brilhos[nome] for m in modulos if nome in getattr(m, 'brilhos', {})), None)


emConjunto = ('com_globo', 'com_pendente', 'com_arandela', 'luminaria_mesa', 'lampada_porao', 'com_mesa_bar', 'com_mesa_restaurante', 'mesa_baile', 'mesa_bordo', 'cadeira_simples', 'cadeira_bordo', 'banqueta', 'banqueta_alta', 'banco', 'com_pia', 'com_vaso', 'com_banheira', 'com_criado', 'com_balcao', 'com_guarda_sol')


def semente_da_sala(q):
    lugar = (q.corpo.nome if q.corpo else '') + (q.sala.nome if q.sala else '%d_%d' % (round(q.x / 14), round(q.z / 14)))
    return sum(ord(c) * (k + 3) for k, c in enumerate(lugar))


rasos = ('tapete',)
tocha_de = ('tocha', 'braseiro')
fogo_de = ('lareira', 'forja', 'fogueira')


def cantos(x, z, w0, w1, d0, d1, yaw):
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    return [(x + u * c + v * s, z - u * s + v * c) for u, v in ((w0, d0), (w1, d0), (w1, d1), (w0, d1))]


def cruza(p, q, folga=0.012):
    for pol in (p, q):
        for i in range(len(pol)):
            ex, ez = pol[i][0] - pol[i - 1][0], pol[i][1] - pol[i - 1][1]
            L = math.hypot(ex, ez)
            if L < 1e-6: continue
            nx, nz = -ez / L, ex / L
            a, b = [x * nx + z * nz for x, z in p], [x * nx + z * nz for x, z in q]
            if max(a) - folga <= min(b) or max(b) - folga <= min(a): return False
    return True


def chao_relevo(altura, raio=60, cor='CavernRock'):
    me, bm = bpy.data.meshes.new('chaofoto'), bmesh.new()
    eixo = [-raio] + [q * 0.4 for q in range(-75, 76)] + [raio]
    g = [[bm.verts.new(flip @ Vector((u, altura(u, w), w))) for w in eixo] for u in eixo]
    for i in range(len(eixo) - 1):
        for j in range(len(eixo) - 1): bm.faces.new((g[i + 1][j], g[i + 1][j + 1], g[i][j + 1], g[i][j]))
    bm.to_mesh(me)
    bm.free()
    me.materials.append(swatch(cor))
    bpy.context.scene.collection.objects.link(bpy.data.objects.new('chaofoto', me))


class Item:
    pass


class Obra:
    def __init__(self, nome, pasta_='ABISMO/', titulo=None):
        comeca()
        ABISMO_vaos.chanfro[0] = 0.0 if pasta_ in ('ABISMO/', 'DEADZONE/') else 0.03
        self.nome, self.pasta, self.titulo = nome, pasta_, titulo
        self.corpos, self.itens, self.erros, self.pontos, self.luzes, self.covas, self.livres, self.vistas, self.depois = [], [], [], [], [], [], [], [], []
        self.passagens, self.passagens_ob, self.duros, self.duros_ob, self.furos, self.frestas = [], [], [], [], [], []
        self.bocas, self.motivos, self.correntes = [], [], []
        guardas_feitas.clear()
        self.chao = self.liso = lambda x, z: 0.0
        self.t = time.time()

    def erro(self, *t): self.erros.append(' '.join(str(q) for q in t))

    def corpo(self, nome, x=0, z=0, yaw=0, y=0, fora='castelo', te=0.5, **op):
        c = Corpo(self, nome, x, z, y, yaw, fora, te, False, 0, **op)
        self.corpos.append(c)
        return c

    def torre(self, nome, x=0, z=0, yaw=0, y=0, fora='castelo', te=0.7, n=16, **op):
        c = Corpo(self, nome, x, z, y, yaw, fora, te, True, n, **op)
        self.corpos.append(c)
        return c

    def cova(self, x, z, hx, hz, fundo, borda=2.0, yaw=0):
        self.covas.append((x, z, hx, hz, fundo, borda, yaw))
        spot('cova', x, fundo, z, yaw, (hx, borda, hz), '')

    def terreno(self, x, z):
        base = self.chao(x, z)
        soma = getattr(self, 'inclinado', False)
        y = 0.0 if soma else base
        for cx, cz, hx, hz, fundo, borda, yaw in self.covas:
            a = math.radians(yaw)
            u, v = (x - cx) * math.cos(a) - (z - cz) * math.sin(a), (x - cx) * math.sin(a) + (z - cz) * math.cos(a)
            d = math.hypot(max(0, abs(u) - hx), max(0, abs(v) - hz))
            k = max(0.0, 1 - d / max(borda, 0.01))
            f = fundo * k * k * (3 - 2 * k)
            if abs(f) > abs(y): y = f
        return base + y if soma else y

    def relevo(self, meio=None, passo=0.5):
        if self.chao is self.liso: return None
        meio = meio or getattr(self, 'alcance', 80.0)
        n = int(meio * 2 / passo) + 1
        return dict(x0=-meio, z0=-meio, passo=passo, y=[[round(self.chao(-meio + i * passo, -meio + j * passo), 2) for j in range(n)] for i in range(n)])

    def chao_de_foto(self, cor='CavernRock'):
        r = self.relevo(110.0, 1.0)
        if not r: return chao_foto(cor=cor)
        me, terra = bpy.data.meshes.new('chaofoto'), getattr(self, 'solo_nu', None) or self.terreno
        n = len(r['y'])
        pts = [flip @ Vector((r['x0'] + i * r['passo'], terra(r['x0'] + i * r['passo'], r['z0'] + j * r['passo']), r['z0'] + j * r['passo'])) for i in range(n) for j in range(n)]
        me.from_pydata(pts, [], [(i * n + j, i * n + j + 1, (i + 1) * n + j + 1, (i + 1) * n + j) for i in range(n - 1) for j in range(n - 1)])
        me.materials.append(swatch(cor))
        q = bpy.data.objects.new('chaofoto', me)
        bpy.context.scene.collection.objects.link(q)

    def passagem(self, nome, x, y, z, yaw, w, h=2.2): self.bocas.append(dict(nome=nome, p=[x, y, z], yaw=yaw, w=w, h=h))

    def excecao(self, regra, x, y, z, raio, motivo): self.motivos.append(dict(regra=regra, p=[x, y, z], raio=raio, motivo=motivo))

    def vaos_feitos(self):
        saida = []
        for c in self.corpos:
            for f in c.furadas:
                x, z, yaw = f['frente']
                saida.append(dict(nome=f['nome'], corpo=c.nome, p=list(c.mundo(x, f['lo'], z)), yaw=(yaw + c.yaw) % 360, w=f['w'], h=f['hi'] - f['lo'], t=f['t'], passagem=f['passagem'], tipo=f['tipo'], folha=bool(f.get('folha')) and not f.get('cego')))
        return saida

    def lances_feitos(self):
        saida = []
        for c in self.corpos:
            for e in c.escadas:
                nome = 'escada %s-%s' % (e['de'].nome if e['de'] else 'fora', e['para'].nome)
                if e['forma'] == 'curva':
                    rm = (e['r0'] + e['r1']) / 2
                    for onde, ang, sinal, y in (('pe', e['ang'], -e['sentido'], e['y0']), ('topo', e['fim'], e['sentido'], e['y1'])):
                        x, z = c.pos(ang % 360, rm)
                        saida.append(dict(nome=nome, corpo=c.nome, onde=onde, p=list(c.mundo(x, y, z)), yaw=(ang + 90 * sinal + c.yaw) % 360, w=e['w'], corre=0))
                    continue
                for onde, (s, t, g), y in (('pe', e['comeco'], e['y0']), ('topo', e['chegada'], e['y1'])):
                    a, b = c.mundo(*(lambda q: (q[0], y, q[1]))(e['ponto'](s, t))), c.mundo(*(lambda q: (q[0], y, q[1]))(e['ponto'](s + g, t)))
                    saida.append(dict(nome=nome, corpo=c.nome, onde=onde, p=list(a), yaw=math.degrees(math.atan2(b[0] - a[0], b[2] - a[2])) % 360, w=e['w'], corre=(e['n'] - 1) * e['p'] if e['forma'] == 'reta' and onde == 'pe' else 0))
        return saida

    def marca(self, tipo, tag, x, y, z, yaw=0, a=0, b=0, c=0): spot(tipo, x, y, z, yaw, (a, b, c), tag)

    def item(self, sala, nome, x, y, z, yaw=0, semente=None, pai=None, corpo=None, livre=False, **op):
        if nome not in acervo: raise ValueError('peca fora do acervo: %s (veja docs/mapa80/acervo-*.md)' % nome)
        q = Item()
        q.sala, q.corpo = sala, corpo or (sala.c if sala else None)
        q.nome, q.p, q.x, q.y, q.z, q.yaw, q.pai, q.livre, q.op = nome, acervo[nome], x, y, z, yaw, pai, livre, op
        q.semente = semente if semente is not None else semente_da_sala(q) if nome in emConjunto or acervo[nome].familia == 'assento' else len(self.itens)
        q.filhos, q.tipo = [], 'peca'
        self.itens.append(q)
        return q

    def poe(self, nome, x, z, yaw=0, y=None, **op): return self.item(None, nome, x, self.terreno(x, z) if y is None else y, z, yaw, **op)

    def sobre(self, base, nome, u=0.0, v=0.0, yaw=0, tampo=0, **op):
        if not base.p.tampos: raise ValueError(base.nome + ' nao tem tampo')
        if nome not in acervo: raise ValueError('peca fora do acervo: %s (veja docs/mapa80/acervo-*.md)' % nome)
        y, x0, x1, z0, z1 = base.p.tampos[tampo]
        p = acervo[nome]
        r = [abs(math.cos(math.radians(yaw))), abs(math.sin(math.radians(yaw)))]
        w, d = p.w * r[0] + p.d * r[1], p.w * r[1] + p.d * r[0]
        if u - w / 2 < x0 - 0.02 or u + w / 2 > x1 + 0.02 or v - d / 2 < z0 - 0.02 or v + d / 2 > z1 + 0.02: self.erro(nome, 'sai do tampo de', base.nome, 'tampo x %.2f a %.2f, z %.2f a %.2f' % (x0, x1, z0, z1))
        c, s = math.cos(math.radians(base.yaw)), math.sin(math.radians(base.yaw))
        q = self.item(base.sala, nome, base.x + u * c + v * s, base.y + y + 0.002, base.z - u * s + v * c, base.yaw + yaw, corpo=base.corpo, pai=base, **op)
        base.filhos.append(q)
        return q

    def papel(self, base, quem, u=0.0, v=0.0, yaw=0, tampo=0):
        y = base.p.tampos[tampo][0]
        c, s = math.cos(math.radians(base.yaw)), math.sin(math.radians(base.yaw))
        self.ponto(base.sala, 'papel', quem, base.x + u * c + v * s, base.y + y + 0.004, base.z - u * s + v * c, base.yaw + yaw, 0, 0, corpo=base.corpo)

    def ponta_livre(self, x, y, z): self.livres.append((x, y, z))

    def ponto(self, sala, tipo, tag, x, y, z, yaw=0, a=0, b=0, c=0, corpo=None): self.pontos.append((corpo or (sala.c if sala else None), tipo, tag, x, y, z, yaw, a, b, c, sala.nome if sala else ''))

    def caixa(self, sala, tipo, x, z, yaw, y=None):
        q = Item()
        q.sala, q.corpo, q.nome, q.x, q.z, q.yaw, q.pai, q.livre, q.op, q.filhos, q.tipo, q.semente = sala, sala.c if sala else None, 'caixa ' + tipo, x, z, yaw, None, False, {}, [], 'caixa', 0
        q.y = sala.y if sala else self.terreno(x, z) if y is None else y
        q.p = Peca()
        q.p.nome, q.p.w, q.p.d, q.p.h, q.p.onde, q.p.solido, q.p.tampos, q.p.frente, q.p.familia, q.p.variantes = q.nome, 1.2, 0.8, 0.85, 'chao', 'caixa', (), 0.9, 'saque', 1
        self.itens.append(q)
        self.ponto(sala, 'caixa', tipo, x, q.y + 0.01, z, yaw, 1, 1, 1)
        return q

    def peca(self, id_, x, z, yaw=0, w=0, d=0, segue=0, y=None, meio=(0.0, 0.0)):
        y = self.terreno(x, z) if y is None else y
        self.ponto(None, 'peca', id_, x, y, z, yaw, segue)
        if w and d:
            q = Item()
            q.sala, q.corpo, q.nome, q.x, q.y, q.z, q.yaw, q.pai, q.livre, q.op, q.filhos, q.tipo, q.semente = None, None, 'peca ' + id_, *(lambda p: (p.x, y, p.z))(at(x, 0, z, yaw) @ Vector((meio[0], 0, meio[1]))), yaw, None, False, {}, [], 'filho', 0
            q.p = Peca()
            q.p.nome, q.p.w, q.p.d, q.p.h, q.p.onde, q.p.solido, q.p.tampos, q.p.frente, q.p.familia, q.p.variantes = q.nome, w, d, 9.0, 'chao', 'caixa', (), 0.0, 'peca', 1
            self.itens.append(q)

    def calcada(self, pts, w=2.4, y=0.0, cores=('CastleStoneDark', 'CastleStone', 'StoneBlockDark', 'ConcreteDark'), tam=0.8, falta=0.1):
        def faz():
            b, rng = bloco('calcada'), random.Random(round(pts[0][0] * 7 + pts[0][1] * 3))
            k = b.d
            resto, postas = 0.0, []
            for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
                L = math.hypot(x1 - x0, z1 - z0)
                yaw = math.degrees(math.atan2(x1 - x0, z1 - z0))
                with b.frame(x0, y, z0, yaw):
                    v = resto
                    while v < L:
                        comp, u = rng.uniform(0.75, 1.15) * tam, -w / 2 + rng.uniform(-0.1, 0.15)
                        while u < w / 2 - 0.2:
                            larg = min(rng.uniform(0.7, 1.4) * tam, w / 2 + 0.1 - u)
                            if larg > 0.25 and rng.random() > falta:
                                h, c = rng.uniform(0.035, 0.06), 0.03
                                p = [(u + c + rng.uniform(0, 0.05), v + c), (u + larg - c, v + c + rng.uniform(0, 0.05)), (u + larg - c - rng.uniform(0, 0.05), v + comp - c), (u + c, v + comp - c - rng.uniform(0, 0.05))]
                                cor = rng.choice(cores)
                                pol = cantos(x0, z0, u, u + larg, v, v + comp, yaw)
                                if any(cruza(pol, o) for o in postas) or self.cheio((pol[0][0] + pol[2][0]) / 2, y + 0.05, (pol[0][1] + pol[2][1]) / 2) or any(self.cheio(a, y + 0.05, q) for a, q in pol):
                                    u += larg
                                    continue
                                postas.append(pol)
                                k.quad(*[(a, h, q) for a, q in p[::-1]], cor)
                                for i in range(4):
                                    a, q = p[i], p[(i + 1) % 4]
                                    k.quad((a[0], -0.05, a[1]), (a[0], h, a[1]), (q[0], h, q[1]), (q[0], -0.05, q[1]), tom(cor))
                            u += larg
                        v += comp
                    resto = v - L
        self.depois.append(faz)

    def tira_nome(self, *textos): self.nomesFora = [*getattr(self, 'nomesFora', ()), *textos]

    def deixa_nome(self, *textos): self.nomesFicam = [*getattr(self, 'nomesFicam', ()), *textos]

    def posto(self, x, z, yaw=0, quem='armadura_oca', coleira=14, y=None): self.ponto(None, 'posto', quem, x, self.terreno(x, z) if y is None else y, z, yaw, coleira)

    def mundo(self, corpo, x, y, z): return corpo.mundo(x, y, z) if corpo else (x, y, z)

    def planta(self, corpo, x, z, w0, w1, d0, d1, yaw):
        p = cantos(x, z, w0, w1, d0, d1, yaw)
        if not corpo: return p
        return [(lambda q: (q[0], q[2]))(corpo.mundo(a, 0, b)) for a, b in p]

    def cheio(self, x, y, z, menos=None):
        for c in self.corpos:
            v = c.volta @ Vector((x, y, z))
            t = c.em(v.x, v.y, v.z)
            if t > 0: return c, t
        return None

    def confere_itens(self):
        rotulo = lambda q: '%s em %s (%.1f %.1f %.1f)' % (q.nome, q.sala.nome if q.sala else 'fora', q.x, q.y, q.z)
        for q in self.itens:
            x0, y0, z0, x1, y1, z1 = q.p.caixa()
            base = self.mundo(q.corpo, q.x, q.y, q.z)[1]
            q.y0, q.y1 = base + y0, base + y1
            q.pol = self.planta(q.corpo, q.x, q.z, x0, x1, z0, z1, q.yaw)
            q.raso = q.nome.startswith(rasos) or q.p.h < 0.05 and q.p.onde == 'chao'
            xs = [p[0] for p in q.pol]
            zs = [p[1] for p in q.pol]
            q.lim = (min(xs), max(xs), min(zs), max(zs))
        zonas = []
        for c, k, nome, alto in self.passagens: zonas.append((self.planta(c, 0, 0, k[0], k[1], k[2], k[3], 0), c.y0 + k[4], c.y0 + k[5], nome))
        for c, x, z, w, d, yaw, a, b, nome in self.passagens_ob: zonas.append((self.planta(c, x, z, -w, w, -d, d, yaw), c.y0 + a, c.y0 + b, nome))
        self.zonas = zonas
        for pol, y0, y1, nome in zonas:
            meio = Vector((sum(q[0] for q in pol) / 4, 0, sum(q[1] for q in pol) / 4))
            pts = [meio] + [meio.lerp(Vector((x, 0, z)), 0.8) for x, z in pol]
            if any(self.cheio(q.x, y, q.z) for q in pts for y in (y0 + 0.1, y0 + 1.0, y1 - 0.15)): self.erro('sem espaco livre de %.1f m na entrada ou saida de' % pe_porta, nome, '(%.1f %.1f %.1f)' % (meio.x, y0, meio.z))
            elif not all(self.cheio(q.x, y0 - 0.12, q.z) or self.cheio(q.x, y0 - 0.45, q.z) or abs(self.terreno(q.x, q.z) - y0) < 0.45 for q in pts): self.erro('sem chao na saida de', nome, '(%.1f %.1f %.1f)' % (meio.x, y0, meio.z))
        duros = [(self.planta(c, 0, 0, k[0], k[1], k[2], k[3], 0), c.y0 + k[4] + 0.05, c.y0 + k[5] - 0.55, 'escada') for c, k, _ in self.duros] + [(self.planta(c, x, z, -w, w, -d, d, yaw), c.y0 + a + 0.05, c.y0 + b - 0.55, 'escada') for c, x, z, w, d, yaw, a, b, _ in self.duros_ob]
        janelas = [(self.planta(c, 0, 0, k[0], k[1], k[2], k[3], 0), c.y0 + k[4], c.y0 + k[5], nome) for c, k, nome in self.frestas]
        for i, q in enumerate(self.itens):
            if q.livre: continue
            m = [Vector((x, 0, z)) for x, z in q.pol]
            meio = sum(m, Vector()) / 4
            enc = [meio + (v - meio) * (1 - 0.03 / max(0.05, (v - meio).length)) for v in m]
            nu, nv = max(2, math.ceil((enc[1] - enc[0]).length / 0.2) + 1), max(2, math.ceil((enc[3] - enc[0]).length / 0.2) + 1)
            grade = [enc[0].lerp(enc[1], a / (nu - 1)).lerp(enc[3].lerp(enc[2], a / (nu - 1)), b / (nv - 1)) for a in range(nu) for b in range(nv)]
            alturas = unicos([q.y0 + 0.03, *[q.y0 + 0.5 * k for k in range(1, 20) if q.y0 + 0.5 * k < q.y1 - 0.03], max(q.y0 + 0.031, q.y1 - 0.03)])
            if q.raso: alturas = [q.y0 + 0.02]
            bate = [(p, y) for p in grade for y in alturas if self.cheio(p.x, y, p.z)]
            if bate: self.erro(rotulo(q), 'atravessa parede, degrau ou piso em (%.1f %.1f %.1f), %d de %d pontos' % (bate[0][0].x, bate[0][1], bate[0][0].z, len(bate), len(grade) * len(alturas)))
            if q.p.onde == 'chao':
                sem = [p for p in grade if not (self.cheio(p.x, q.y0 - 0.05, p.z) or abs(self.terreno(p.x, p.z) - q.y0) < 0.08)]
                if len(sem) > len(grade) * 0.08: self.erro(rotulo(q), 'sem chao embaixo em %d de %d pontos' % (len(sem), len(grade)))
            if q.p.onde == 'teto' and not self.cheio(meio.x, q.y1 + 0.06, meio.z): self.erro(rotulo(q), 'sem teto em cima')
            if q.p.onde == 'parede' and not q.nome.startswith('cortina'):
                a, c = enc[0], enc[1]
                d = (m[0] - m[3]).normalized() * 0.09
                pts = [(a.lerp(c, k / 4) + d, y) for k in range(5) for y in (q.y0 + 0.05, (q.y0 + q.y1) / 2, q.y1 - 0.05)]
                sem = [1 for p, y in pts if not self.cheio(p.x, y, p.z)]
                if len(sem) > 1: self.erro(rotulo(q), 'sem parede atras (janela, porta ou vao) em %d de 15 pontos' % len(sem))
            for o in self.itens[:i]:
                if o.livre or o is q.pai or o.lim[0] > q.lim[1] or o.lim[1] < q.lim[0] or o.lim[2] > q.lim[3] or o.lim[3] < q.lim[2]: continue
                if q.raso != o.raso or min(q.y1, o.y1) - max(q.y0, o.y0) < 0.012: continue
                if q in o.filhos: continue
                if cruza(q.pol, o.pol): self.erro(rotulo(q), 'atravessa', rotulo(o))
            if q.raso: continue
            for pol, y0, y1, nome in zonas + duros:
                if min(q.y1, y1) - max(q.y0, y0) > 0.02 and cruza(q.pol, pol, 0.03): self.erro(rotulo(q), 'no caminho de', nome)
            if q.p.onde != 'teto' and q.p.h > 0.3 and not q.nome.startswith('cortina'):
                for pol, y0, y1, nome in janelas:
                    if min(q.y1, y1) - max(q.y0, y0) > 0.35 and cruza(q.pol, pol, 0.03): self.erro(rotulo(q), 'na frente de', nome)
        for q in self.itens:
            if q.livre or q.p.frente <= 0: continue
            assento = q.nome.startswith(('cadeira', 'banco', 'banqueta', 'poltrona', 'sofa'))
            x0, y0, z0, x1, y1, z1 = q.p.caixa()
            pol = self.planta(q.corpo, q.x, q.z, x0 * 0.7, x1 * 0.7, z1 + 0.02, z1 + q.p.frente, q.yaw)
            for o in self.itens:
                if o is q or o.livre or o.raso or o.pai or o.p.onde == 'teto' or o.y0 > q.y0 + 1.7 or o.y1 < q.y0 + 0.1 or o.p.solido is None: continue
                if assento and o.nome.startswith(('mesa', 'escrivaninha', 'bancada', 'balcao', 'console', 'altar', 'tear')): continue
                if o.p.familia == 'assento' or o.nome.startswith(('cadeira', 'banco', 'banqueta', 'poltrona')): continue
                if cruza(pol, o.pol, 0.04): self.erro(rotulo(q), 'sem frente livre por causa de', rotulo(o))
            cx, cz = sum(p[0] for p in pol) / 4, sum(p[1] for p in pol) / 4
            if self.cheio(cx, q.y0 + 0.9, cz): self.erro(rotulo(q), 'virado para a parede')
        for c, tipo, tag, x, y, z, yaw, *_, sala in self.pontos:
            if tipo not in ('posto', 'saque', 'toca', 'covil'): continue
            p = self.mundo(c, x, y, z)
            r = 0.45 if tipo != 'saque' else 0.3
            for a in range(0, 360, 45):
                u, w = p[0] + math.sin(math.radians(a)) * r, p[2] + math.cos(math.radians(a)) * r
                if self.cheio(u, p[1] + 0.9 if tipo != 'saque' else p[1] + 0.15, w): self.erro(tipo, tag, sala, '(%.1f %.1f %.1f) dentro ou colado em parede' % (x, y, z)); break
            pol = [(p[0] - r, p[2] - r), (p[0] + r, p[2] - r), (p[0] + r, p[2] + r), (p[0] - r, p[2] + r)]
            for o in self.itens:
                if not o.raso and not o.livre and o.p.solido is not None and o.y0 < p[1] + (1.8 if tipo != 'saque' else 0.3) and o.y1 > p[1] + 0.05 and cruza(pol, o.pol): self.erro(tipo, tag, sala, '(%.1f %.1f %.1f) dentro de' % (x, y, z), rotulo(o))
            if not self.cheio(p[0], p[1] - 0.08, p[2]) and abs(self.terreno(p[0], p[2]) - p[1]) > 0.12: self.erro(tipo, tag, sala, '(%.1f %.1f %.1f) sem chao' % (x, y, z))
        for i, c in enumerate(self.corpos):
            v = list(c.salas.values())
            for a in range(len(v)):
                for b in range(a):
                    s, t = v[a], v[b]
                    if min(s.y + s.h, t.y + t.h) - max(s.y, t.y) < 0.02 or s.ceu or t.ceu or s.op.get('dentro') or t.op.get('dentro'): continue
                    if all(min(s.caixa[k + 1], t.caixa[k + 1]) - max(s.caixa[k], t.caixa[k]) > 0.02 for k in (0, 2)): self.erro('salas', s.nome, 'e', t.nome, 'de', c.nome, 'se sobrepoem')

    def confere_luz(self):
        acesas = {}
        for q in self.itens:
            if q.sala and (chama_de(q.nome) or q.nome.startswith(fogo_de)): acesas[q.sala.c.nome, q.sala.nome] = 1
        for c, x, y, z, *_ in self.luzes:
            for s in (c.salas.values() if c else []):
                if s.y - 0.1 <= y <= s.y + s.h + 0.5 and (c.polar and math.hypot(x, z) < s.caixa[3] or not c.polar and s.caixa[0] <= x <= s.caixa[1] and s.caixa[2] <= z <= s.caixa[3]): acesas[c.nome, s.nome] = 1
        for c in self.corpos:
            for s in c.salas.values():
                if not s.ceu and (c.nome, s.nome) not in acesas and not s.op.get('escuro'): self.erro('sala', s.nome, 'de', c.nome, 'sem nenhuma luz')

    def acende(self, b, q):
        if chama_de(q.nome) is None: return
        x, y, z = chama_de(q.nome)
        with b.frame(q.x, q.y, q.z, q.yaw):
            if q.nome.startswith(tocha_de): b.marca('tocha', '', x, y, z, 0, q.op.get('alcance', 9))
            elif q.nome.startswith(fogo_de): b.marca('fogo', next(f for f in fogo_de if q.nome.startswith(f)), x, y, z, 0, 11)
            else:
                cor, alcance, forca = brilho_de(q.nome) or (('TorchGlow', 5.0, 1.2) if q.p.familia == 'cidade' else ('LabWhite' if q.p.familia == 'meridiano' else 'TorchGlow', 9.0, 2.2))
                luz(b, x, y, z, q.op.get('cor', cor), q.op.get('alcance', alcance), q.op.get('forca', forca))

    def monta(self):
        for c in self.corpos: c.resolve()
        for q in getattr(self, 'chaos', ()): q.prepara()
        self.confere_itens()
        for c in self.corpos: c.desenha()
        for q in self.itens:
            if q.tipo != 'peca': continue
            lugar = self.mundo(q.corpo, q.x, q.y, q.z)
            b = bloco('chama_%d_%d' % (round(lugar[0] / 18), round(lugar[2] / 18)) if chama_de(q.nome) and q.nome.startswith(tocha_de + fogo_de) else q.sala.bloco if q.sala else 'fora_%d_%d' % (round(q.x / 18), round(q.z / 18)))
            with b.frame(*( (q.corpo.x, q.corpo.y0, q.corpo.z, q.corpo.yaw) if q.corpo else (0, 0, 0, 0))):
                op = {k: v for k, v in q.op.items() if k not in ('cor', 'alcance', 'forca')}
                desenha(b, q.nome, q.x, q.y + (0.014 if q.raso else 0), q.z, q.yaw, q.semente, **op)
                self.acende(b, q)
        self.confere_luz()
        for f in self.depois: f()
        if self.pasta != 'ABISMO/' and self.pasta != 'DEADZONE/': self.janelas_da_noite()
        for c, tipo, tag, x, y, z, yaw, a, b_, d, sala in self.pontos:
            if tipo == 'papel' and tag not in papeis_escritos(): self.erro('papel sem texto:', tag)
            if tipo == 'mastro' and b_ > 0.2: x, z = hasteia(self, c, x, y, z, yaw, a, b_, tag)
            p, giro_ = self.mundo(c, x, y, z), yaw + (c.yaw if c else 0)
            spot(tipo, p[0], p[1] + (0.02 if tipo == 'posto' else 0), p[2], (giro_ + 180) % 360 - 180, (a, b_, d), tag)
        for c, x, y, z, cor, alcance, forca in self.luzes:
            p = self.mundo(c, x, y, z)
            spot('luz', *p, 0, (alcance, forca, 1.5), cor)
        for c in self.corpos:
            for s in c.salas.values():
                if s.ceu: continue
                x, z = s.centro
                p = c.mundo(x, s.y, z)
                w, d = (s.caixa[3] * 2, s.caixa[3] * 2) if c.polar else (s.caixa[1] - s.caixa[0], s.caixa[3] - s.caixa[2])
                area(s.bloco, *p, w, s.h, d, c.yaw)

    def saque_nas_salas(self, salas):
        for nome, (tag, n) in salas.items():
            corpo, sala = nome.split('/')
            s = next(c for c in self.corpos if c.nome == corpo).salas[sala]
            x, z = s.centro
            w, d = (s.caixa[3] * 1.35, s.caixa[3] * 1.35) if s.c.polar else (s.caixa[1] - s.caixa[0] - 0.8, s.caixa[3] - s.caixa[2] - 0.8)
            self.ponto(s if not s.c.polar else None, 'sala', tag, *((x, s.y, z) if not s.c.polar else s.c.mundo(0, s.y, 0)), 0, w, n, d)

    def postes_da_noite(self):
        for q in self.itens:
            if q.tipo != 'peca' or q.sala and not q.sala.ceu or chama_de(q.nome) is None or q.nome.startswith(tocha_de + fogo_de): continue
            x, y, z = chama_de(q.nome)
            with bloco('postes_noite').frame(*((q.corpo.x, q.corpo.y0, q.corpo.z, q.corpo.yaw) if q.corpo else (0, 0, 0, 0))) as b, b.frame(q.x, q.y, q.z, q.yaw): b.gn.tube((x, y - 0.24, z), (x, y + 0.24, z), 0.24, 0.17, 6, q.op.get('cor', (brilho_de(q.nome) or ('TorchGlow',))[0]))

    def janelas_da_noite(self, chance=0.7):
        self.postes_da_noite()
        for c in self.corpos:
            for f in c.furadas:
                s = c.salas.get(f['de'])
                if f['para'] != 'fora' or f['passagem'] or not f['tipo'].startswith('janela') or s is None or s.ceu: continue
                x, z, yaw = f['frente']
                sorte = random.Random(round(x * 13 + z * 29 + f['lo'] * 7) + sum(map(ord, self.nome)))
                if sorte.random() > chance: continue
                with bloco('%s_noite' % c.nome).frame(c.x, c.y0, c.z, c.yaw) as b, b.frame(x, 0, z, yaw): b.gn.pol([(u, v, 0.03) for u, v in reversed(caminho_vao(dict(f, flecha=0.0) if c.op.get('moderno') and 'flecha' not in f else f))], sorte.choice(('TorchGlow', 'TorchGlow', 'Flash', 'PlasterCream', 'PlasterPeach')))

    def termina(self, fotos=True, exporta=True):
        self.monta()
        if self.pasta not in ('ABISMO/', 'DEADZONE/'):
            for e in cabe_escritas([k for b in blocos.values() for k in b.kits.values()]): self.erro(e)
        olha(self)
        tampa_cascos(self)
        if self.pasta not in ('ABISMO/', 'DEADZONE/'): descola(self, blocos)
        self.nomes = tira_tapados(self) if self.pasta not in ('ABISMO/', 'DEADZONE/') else []
        if self.pasta not in ('ABISMO/', 'DEADZONE/') and '-inteiro' not in args(): poe_longe(self)
        enterra()
        for e in dict.fromkeys(self.erros): print('ERRO', e)
        print('%s: %d erros, %d corpos, %d itens, montado em %.1f s' % (self.nome, len(set(self.erros)), len(self.corpos), len(self.itens), time.time() - self.t))
        grava = os.path.join(root, 'Logs', 'oficina')
        os.makedirs(grava, exist_ok=True)
        salas = [dict(corpo=c.nome, nome=s.nome, centro=c.mundo(s.op.get('chega', s.centro)[0], s.y, s.op.get('chega', s.centro)[1]), h=s.h, ceu=s.ceu, oca=bool(s.op.get('oca')), raio=s.caixa[3] if c.polar else 0, w=0 if c.polar else s.caixa[1] - s.caixa[0], d=0 if c.polar else s.caixa[3] - s.caixa[2], yaw=c.yaw) for c in self.corpos for s in c.salas.values()]
        escadas = []
        for c in self.corpos:
            for e in c.escadas:
                if e['forma'] == 'curva':
                    rm = (e['r0'] + e['r1']) / 2
                    a, b = c.pos((e['ang'] - e['sentido'] * 14) % 360, rm), c.pos((e['fim'] + e['sentido'] * 14) % 360, rm)
                else:
                    (s, t, g), (s2, t2, g2) = e['comeco'], e['chegada']
                    a, b = e['ponto'](s + g * 0.7, t), e['ponto'](s2 + g2 * 0.7, t2)
                rumo = c.mundo(e['ponto'](e['comeco'][0] + 3, e['comeco'][1])[0], e['y0'] + 1.9, e['ponto'](e['comeco'][0] + 3, e['comeco'][1])[1]) if e['forma'] != 'curva' else None
                escadas.append(dict(forma=e['forma'], w=e['w'], rumo=rumo, corpo=c.nome, de=e['de'].nome if e['de'] else 'fora', para=e['para'].nome, pe=c.mundo(a[0], e['y0'], a[1]), topo=c.mundo(b[0], e['y1'], b[1])))
        itens = [dict(nome=q.nome, sala=q.sala.nome if q.sala else 'fora', centro=[round(v, 2) for v in (sum(p[0] for p in q.pol) / 4, (q.y0 + q.y1) / 2, sum(p[1] for p in q.pol) / 4)], meio=[round(q.p.w / 2, 2), round((q.y1 - q.y0) / 2, 2), round(q.p.d / 2, 2)], yaw=round((q.yaw + (q.corpo.yaw if q.corpo else 0)) % 360, 1), pai=self.itens.index(q.pai) if q.pai in self.itens else None, livre=q.livre, onde=q.p.onde, frente=q.p.frente, tipo=q.tipo, raso=q.raso, familia=q.p.familia) for q in self.itens]
        with open(os.path.join(grava, self.nome + '.json'), 'w', encoding='utf8') as f: json.dump(dict(nomes=self.nomes, nome=self.nome, pasta=self.pasta, salas=salas, itens=itens, escadas=escadas, vaos=self.vaos_feitos(), lances=self.lances_feitos(), bocas=self.bocas, guardas=[dict(tipo=t, linha=l) for t, l in guardas_feitas], correntes=self.correntes, motivos=self.motivos, mordidas=getattr(self, 'mordidas', []), covas=self.covas, agua=getattr(self, 'agua', None), livres=self.livres, erros=list(dict.fromkeys(self.erros)), vistas=self.vistas, relevo=self.relevo()), f, ensure_ascii=False)
        if self.titulo: empty('titulo;' + self.titulo, 0, 0, 0)
        fecha(self.nome, exporta=False)
        if exporta and (not self.erros or '-mesmo' in args()): export(self.pasta + self.nome, [o for o in bpy.context.scene.objects if not o.name.startswith(('previa', 'chaofoto') + (('corpo;',) if self.pasta != 'DEADZONE/' else ()))])
        elif exporta: print('NAO EXPORTADO: corrija os erros (ou use -mesmo para ver)')
        for q in bpy.context.scene.objects: q.hide_render = q.hide_render or q.name.startswith(('colisao;', 'relevo;'))
        if fotos: self.fotografa(salas, escadas, '-semfoto' in args())

    def chao_da_foto(self, raio_=None, passo_=1.0):
        raio_ = raio_ or int(getattr(self, 'alcance', 74))
        n = int(raio_ * 2 / passo_) + 1
        me = bpy.data.meshes.new('chaofoto')
        v = [flip @ Vector((-raio_ + i * passo_, (getattr(self, 'solo_nu', None) or self.terreno)(-raio_ + i * passo_, -raio_ + j * passo_) - 0.06, -raio_ + j * passo_)) for i in range(n) for j in range(n)]
        me.from_pydata(v, [], [(i * n + j, (i + 1) * n + j, (i + 1) * n + j + 1, i * n + j + 1) for i in range(n - 1) for j in range(n - 1)])
        me.materials.append(swatch('CavernRock'))
        bpy.context.scene.collection.objects.link(bpy.data.objects.new('chaofoto', me))
        if getattr(self, 'agua', None) is None: return
        me = bpy.data.meshes.new('chaofoto_agua')
        me.from_pydata([flip @ Vector(q) for q in ((-raio_, self.agua, -raio_), (-raio_, self.agua, raio_), (raio_, self.agua, raio_), (raio_, self.agua, -raio_))], [], [(0, 1, 2, 3)])
        mat = bpy.data.materials.new('agua_foto')
        mat.use_nodes = True
        no = next(q for q in mat.node_tree.nodes if q.type == 'BSDF_PRINCIPLED')
        for nome, valor in (('Base Color', (0.01, 0.16, 0.2, 1)), ('Roughness', 0.08), ('Alpha', 0.62), ('Emission Color', (0.02, 0.4, 0.5, 1)), ('Emission Strength', 0.25)):
            if nome in no.inputs: no.inputs[nome].default_value = valor
        me.materials.append(mat)
        bpy.context.scene.collection.objects.link(bpy.data.objects.new('chaofoto_agua', me))

    def fotografa(self, salas, escadas, so_lista=False):
        so = next((a[4:] for a in args() if a.startswith('-so=')), None)
        if not so_lista:
            acende_materiais()
            if getattr(self, 'agua', None) is not None: self.chao_da_foto()
            elif self.chao is not self.liso: self.chao_de_foto()
            elif self.covas: chao_relevo(getattr(self, 'solo_nu', None) or self.terreno)
            else: chao_foto(cor='CavernRock')
        alcance = max([8.0] + [math.hypot(v[0], v[1]) for q in self.itens for v in q.pol] + [math.hypot(c.x, c.z) + max(map(abs, c.B if c.polar else (*c.A, *c.B))) * (1 if c.polar else 1.2) for c in self.corpos])
        alto = max([3.0] + [c.y0 + float(c.Y[-1]) for c in self.corpos] + [q.y1 for q in self.itens])
        pasta_ = 'oficina/%s/' % self.nome
        velhas = os.path.join(shots, pasta_)
        if os.path.isdir(velhas) and not so and not so_lista:
            for f in os.listdir(velhas): os.remove(os.path.join(velhas, f))
        n, lista, vezes = 0, [], {}

        def tira(nome, olho, alvo_, lente=20):
            nonlocal n
            vezes[nome] = vezes.get(nome, 0) + 1
            if vezes[nome] > 1: nome = '%s_%d' % (nome, vezes[nome])
            if so and so not in nome: return
            lista.append('%s;%s;%d' % (nome, ';'.join('%.2f' % v for v in (*olho, *alvo_)), 62 if lente > 17 else 76))
            if so_lista: return
            foto(pasta_ + nome, olho, alvo_, lente, (800, 500))
            n += 1
        if not so_lista:
            ambiente('estudio')
            tochas_reais()
        for i, a in enumerate((25, 115, 205, 295)):
            d = alcance * 1.25 + 5
            tira('0_fora_%d' % i, (math.sin(math.radians(a)) * d, max(1.8 + self.terreno(math.sin(math.radians(a)) * d, math.cos(math.radians(a)) * d), (getattr(self, 'agua', None) or -99) + 2.2), math.cos(math.radians(a)) * d), (0, alto * 0.42, 0), 20)
        tira('0_alto', (alcance * 1.1, alto + alcance * 0.9, alcance * 1.3), (0, 0, 0), 22)
        for nome, olho, alvo_, *l in self.vistas: tira('1_' + nome, olho, alvo_, l[0] if l else 20)
        livre = lambda p, r=0.35: not any(self.cheio(p[0] + u, p[1], p[2] + v) for u, v in ((0, 0), (r, 0), (-r, 0), (0, r), (0, -r))) and not any(o.y0 < p[1] + 0.2 and o.y1 > p[1] - 0.3 and o.lim[0] - 0.25 < p[0] < o.lim[1] + 0.25 and o.lim[2] - 0.25 < p[2] < o.lim[3] + 0.25 for o in self.itens)
        if not so_lista: ambiente('interior')
        for s in salas:
            if s['ceu']: continue
            w, d = (s['raio'] * 1.3, s['raio'] * 1.3) if s['raio'] else (s['w'], s['d'])
            cx, y, cz = s['centro']
            pts = []
            for u in np.linspace(-0.5, 0.5, 9):
                for v in np.linspace(-0.5, 0.5, 9):
                    p = at(cx, 0, cz, s['yaw']) @ Vector((u * (w - 0.7), 0, v * (d - 0.7)))
                    p = (p.x, y + 1.65, p.z)
                    if livre(p): pts.append((p, u, v))
            if not pts:
                print('SALA SEM LUGAR EM PE PARA FOTO', s['nome'])
                continue
            a = max(pts, key=lambda q: abs(q[1]) + abs(q[2]) + (0.01 if q[1] > 0 else 0))
            c = max(pts, key=lambda q: math.dist(q[0], a[0]))
            for i, (p, q) in enumerate(((a[0], c[0]), (c[0], a[0]))): tira('2_%s_%s_%d' % (s['corpo'], s['nome'], i), p, (q[0], y + 1.15, q[2]), 15)
        for e in escadas:
            p, q = e['pe'], e['topo']
            tira('3_%s_%s_sobe' % (e['corpo'], e['para']), (p[0], p[1] + 1.65, p[2]), e['rumo'] or (q[0], q[1] + 0.8, q[2]), 15)
            tira('3_%s_%s_desce' % (e['corpo'], e['para']), (q[0], q[1] + 1.65, q[2]), (p[0], p[1] + 0.8, p[2]) if not e['rumo'] or math.dist(p, q) > 4.6 else (e['rumo'][0], p[1] + 2.6, e['rumo'][2]), 15)
        if not so: open(os.path.join(root, 'Logs', 'oficina', self.nome + '_vistas.txt'), 'w', encoding='utf8').write('\n'.join(lista) + '\n')
        if n: print('FOTOS', n, 'em shots/blender/' + pasta_)
