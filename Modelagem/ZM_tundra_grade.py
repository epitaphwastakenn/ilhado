import math
import numpy as np

eixos = {'x': 0, 'y': 1, 'z': 2}


class Sala:
    def __init__(self, nome, titulo, estilo, nivel):
        self.nome, self.titulo, self.estilo, self.nivel, self.caixas = nome, titulo, estilo, nivel, []

    @property
    def y0(self): return min(c[2] for c in self.caixas)

    @property
    def area(self): return sum((c[1] - c[0]) * (c[5] - c[4]) for c in self.caixas)


class Vao:
    def __init__(self, caixa, eixo, tipo, a, b, cor, extra):
        self.caixa, self.eixo, self.tipo, self.a, self.b, self.cor, self.extra = caixa, eixo, tipo, a, b, cor, extra

    @property
    def centro(self): return tuple((self.caixa[i] + self.caixa[i + 1]) / 2 for i in (0, 2, 4))

    @property
    def largura(self): return self.caixa[5] - self.caixa[4] if self.eixo == 'x' else self.caixa[1] - self.caixa[0]

    @property
    def altura(self): return self.caixa[3] - self.caixa[2]

    @property
    def fundo(self): return self.caixa[1] - self.caixa[0] if self.eixo == 'x' else self.caixa[5] - self.caixa[4]


def dentro(c, x, y, z, e=1e-6): return c[0] - e <= x <= c[1] + e and c[2] - e <= y <= c[3] + e and c[4] - e <= z <= c[5] + e


def cruza(a, b, e=0.01): return a[0] < b[1] - e and a[1] > b[0] + e and a[2] < b[3] - e and a[3] > b[2] + e and a[4] < b[5] - e and a[5] > b[4] + e


class Planta:
    def __init__(self, solo=-0.05):
        self.solo = solo
        self.massas, self.salas, self.vaos, self.aberturas, self.cheios, self.pinturas, self.ordem = [], {}, [], [], [], [], []

    def massa(self, x0, x1, z0, z1, y0, y1, cor='Concrete', topo='Snow', barra=None):
        self.massas.append(((x0, x1, y0, y1, z0, z1), cor, topo, barra))
        self.ordem.append(('massa', self.massas[-1][0], len(self.massas)))

    def sala(self, nome, x0, x1, z0, z1, y0, alto, titulo='', nivel=None, **estilo):
        s = self.salas.get(nome)
        if not s:
            base = dict(parede='PlasterWhite', faixa=None, piso='FloorTile', teto='Concrete', faixa_alta=None)
            base.update(estilo)
            s = self.salas[nome] = Sala(nome, titulo or nome, base, nivel)
        s.caixas.append((x0, x1, y0, y0 + alto, z0, z1))
        self.ordem.append(('sala', s.caixas[-1], nome))
        return s

    def abre(self, x0, x1, z0, z1, y0, y1):
        self.aberturas.append((x0, x1, y0, y1, z0, z1))
        self.ordem.append(('fora', self.aberturas[-1], 0))

    def enche(self, x0, x1, z0, z1, y0, y1, cor='Concrete', topo=None, menos=()):
        self.poupadas = getattr(self, 'poupadas', set()) | set(menos)
        self.cheios.append(((x0, x1, y0, y1, z0, z1), cor, topo or cor))
        self.ordem.append(('cheio', self.cheios[-1][0], len(self.cheios)))

    def muro(self, x0, x1, z0, z1, y0, y1):
        self.muros = getattr(self, 'muros', [])
        self.muros.append((x0, x1, y0, y1, z0, z1))
        self.ordem.append(('muro', self.muros[-1], 0))

    def pinta(self, x0, x1, z0, z1, y0, y1, cor, eixo=None): self.pinturas.append(((x0, x1, y0, y1, z0, z1), cor, eixo))

    def dono(self, x, y, z):
        for tipo, c, ref in reversed(self.ordem):
            if dentro(c, x, y, z, -1e-6): return ref if tipo == 'sala' else 'fora' if tipo == 'fora' else None
        return None if y < self.solo else 'fora'

    def vao(self, eixo, x, z, largura, altura, y, tipo='porta', cor='MetalPlateDark', alcance=4.0, **extra):
        meio = y + min(0.3, altura / 2)
        passo, limites, lados = 0.02, [], []
        for sinal in (-1, 1):
            d = passo * 0.37
            while d < alcance:
                px, pz = (x + sinal * d, z) if eixo == 'x' else (x, z + sinal * d)
                quem = self.dono(px, meio, pz)
                if quem is not None: break
                d += passo
            else: raise ValueError('vao sem saida em %s %.2f %.2f y %.2f' % (eixo, x, z, y))
            borda = x if eixo == 'x' else z
            alvo = borda + sinal * d
            cortes = [v for v in self.cortes_de(eixo) if abs(v - alvo) <= passo + 1e-6]
            if not cortes: raise ValueError('vao sem parede em %s %.2f %.2f y %.2f' % (eixo, x, z, y))
            limites.append(min(cortes, key=lambda v: abs(v - alvo)))
            lados.append(quem)
        c = (limites[0], limites[1], y, y + altura, z - largura / 2, z + largura / 2) if eixo == 'x' else (x - largura / 2, x + largura / 2, y, y + altura, limites[0], limites[1])
        v = Vao(c, eixo, tipo, lados[0], lados[1], cor, extra)
        self.vaos.append(v)
        return v

    def cortes_de(self, eixo):
        i = eixos[eixo] * 2
        out = set()
        for m in self.massas: out |= {m[0][i], m[0][i + 1]}
        for s in self.salas.values():
            for c in s.caixas: out |= {c[i], c[i + 1]}
        for c in self.aberturas: out |= {c[i], c[i + 1]}
        for c in self.cheios: out |= {c[0][i], c[0][i + 1]}
        for c in getattr(self, 'muros', []): out |= {c[i], c[i + 1]}
        return out

    def grade(self):
        cortes = [set(), set(), set()]
        caixas = [m[0] for m in self.massas] + [c for s in self.salas.values() for c in s.caixas] + [v.caixa for v in self.vaos] + self.aberturas + [c[0] for c in self.cheios] + [p[0] for p in self.pinturas] + getattr(self, 'muros', [])
        for c in caixas:
            for i in range(3): cortes[i] |= {round(c[i * 2], 4), round(c[i * 2 + 1], 4)}
        cortes[1].add(self.solo)
        for m in self.massas:
            if m[3]: cortes[1].add(round(m[3][1], 4))
        for s in self.salas.values():
            for q in ('faixa', 'faixa_alta'):
                if s.estilo.get(q): cortes[1] |= {round(s.y0 + h, 4) for h in s.estilo[q][1:]}
        eixo = []
        for c in cortes:
            v = sorted(c)
            limpo = [v[0]]
            for q in v[1:]:
                if q - limpo[-1] > 0.003: limpo.append(q)
            eixo.append([limpo[0] - 2.0] + limpo + [limpo[-1] + 2.0])
        self.xs, self.ys, self.zs = (np.array(e) for e in eixo)
        meio = [(e[1:] + e[:-1]) / 2 for e in (self.xs, self.ys, self.zs)]
        self.meio = meio
        forma = tuple(len(m) for m in meio)
        dono = np.zeros(forma, np.int16)
        pele = np.zeros(forma, np.int16)

        def fatia(c): return tuple(slice(int(np.searchsorted(meio[i], c[i * 2])), int(np.searchsorted(meio[i], c[i * 2 + 1]))) for i in range(3))
        dono[:, meio[1] < self.solo, :] = -1
        self.nomes = ['fora'] + list(self.salas)
        self.indice = {n: i for i, n in enumerate(self.nomes)}
        for tipo, c, ref in self.ordem:
            f = fatia(c)
            if tipo == 'massa': dono[f], pele[f] = -1, ref
            elif tipo == 'sala': dono[f] = self.indice[ref]
            elif tipo == 'fora': dono[f] = 0
            elif tipo == 'muro': dono[f], pele[f] = -1, 0
            else: dono[f], pele[f] = -1, len(self.massas) + ref
        base = len(self.nomes)
        for n, v in enumerate(self.vaos):
            f = fatia(v.caixa)
            dono[f] = np.where(dono[f] == -1, base + n, dono[f])
        self.dono_, self.pele, self.base = dono, pele, base
        self.fatia = fatia
        return self

    def objeto_do_vao(self, v):
        for q in (v.a, v.b):
            if q != 'fora': return q
        return 'fora'

    def cores(self, sala_de_vao):
        dono, pele, my = self.dono_, self.pele, self.meio[1]
        nomes = []
        achado = {}

        def cor(nome):
            if nome not in achado:
                achado[nome] = len(nomes) + 1
                nomes.append(nome)
            return achado[nome]
        forma = dono.shape
        parede, piso, teto = (np.zeros(forma, np.int16) for _ in range(3))
        yy = np.broadcast_to(my[None, :, None], forma)
        for n, s in self.salas.items():
            m = dono == self.indice[n]
            e = s.estilo
            parede[m], piso[m], teto[m] = cor(e['parede']), cor(e['piso']), cor(e['teto'])
            if e.get('faixa'): parede[m & (yy < s.y0 + e['faixa'][1])] = cor(e['faixa'][0])
            if e.get('faixa_alta'): parede[m & (yy > s.y0 + e['faixa_alta'][1]) & (yy < s.y0 + e['faixa_alta'][2])] = cor(e['faixa_alta'][0])
        for n, v in enumerate(self.vaos):
            m = dono == self.base + n
            lado = self.salas.get(v.a) or self.salas.get(v.b)
            parede[m], teto[m] = cor(v.cor), cor(v.cor)
            piso[m] = cor(lado.estilo['piso'] if lado and v.tipo not in ('janela', 'vidro') else v.cor)
        self.nomes_cor = nomes
        self.cor = cor
        fora_parede, fora_topo, fora_baixo = (np.zeros(forma, np.int16) for _ in range(3))
        for n, (c, tinta, topo, barra) in enumerate(self.massas):
            m = pele == n + 1
            fora_parede[m], fora_topo[m], fora_baixo[m] = cor(tinta), cor(topo), cor(tinta)
            if barra: fora_parede[m & (yy < barra[1])] = cor(barra[0])
        proprio = np.zeros(forma, bool)
        for n, (c, tinta, topo) in enumerate(self.cheios):
            m = pele == len(self.massas) + 1 + n
            fora_parede[m], fora_topo[m], fora_baixo[m] = cor(tinta), cor(topo), cor(tinta)
            proprio |= m
        fora_parede[fora_parede == 0] = cor('ConcreteDark')
        fora_topo[fora_topo == 0] = cor('ConcreteDark')
        fora_baixo[fora_baixo == 0] = cor('ConcreteDark')
        return parede, piso, teto, fora_parede, fora_topo, fora_baixo, proprio

    def faces(self):
        self.grade()
        dono, meio = self.dono_, self.meio
        parede, piso, teto, fp, ft, fb, proprio = self.cores(None)
        objeto = np.where(dono > 0, dono, 0).astype(np.int16)
        for n, v in enumerate(self.vaos): objeto[dono == self.base + n] = self.indice[self.objeto_do_vao(v)]
        vazio = dono >= 0
        cheio = ~vazio
        pinturas = []
        for c, tinta, eixo in self.pinturas: pinturas.append((self.fatia((c[0] - 0.002, c[1] + 0.002, c[2] - 0.002, c[3] + 0.002, c[4] - 0.002, c[5] + 0.002)), self.cor(tinta), eixo))
        direcoes = [(0, -1), (0, 1), (1, -1), (1, 1), (2, -1), (2, 1)]
        cores = []
        for eixo, sinal in direcoes:
            viz = np.zeros(dono.shape, bool)
            tinta = np.zeros(dono.shape, np.int16)
            aqui, la = [slice(None)] * 3, [slice(None)] * 3
            if sinal > 0: aqui[eixo], la[eixo] = slice(0, -1), slice(1, None)
            else: aqui[eixo], la[eixo] = slice(1, None), slice(0, -1)
            aqui, la = tuple(aqui), tuple(la)
            viz[aqui] = cheio[la]
            face = viz & vazio
            interna = piso if (eixo, sinal) == (1, -1) else teto if (eixo, sinal) == (1, 1) else parede
            externa = ft if (eixo, sinal) == (1, -1) else fb if (eixo, sinal) == (1, 1) else fp
            de_fora = np.zeros(dono.shape, np.int16)
            de_fora[aqui] = externa[la]
            forte = np.zeros(dono.shape, bool)
            forte[aqui] = proprio[la]
            for nome in getattr(self, 'poupadas', ()): forte &= dono != self.indice[nome]
            tinta = np.where((dono == 0) | forte, de_fora, interna)
            for f, cor, e in pinturas:
                if e and e != ('piso' if (eixo, sinal) == (1, -1) else 'teto' if (eixo, sinal) == (1, 1) else 'parede'): continue
                tinta[f] = np.where(face[f], cor, tinta[f])
            if (eixo, sinal) == (1, -1):
                chao = np.zeros(dono.shape, bool)
                chao[aqui] = (self.pele[la] == 0)
                face &= ~((dono == 0) & chao)
            cores.append(np.where(face, tinta, 0).astype(np.int16))
        self.objeto = objeto
        saida = {}
        for n, nome in enumerate(self.nomes):
            m = (objeto == n) & vazio
            if n == 0: m &= sum((c > 0).astype(np.int8) for c in cores) > 0
            if not m.any() or nome != 'fora' and self.salas[nome].estilo.get('oculta'): continue
            ids = [np.nonzero(m.any(axis=tuple(q for q in range(3) if q != e)))[0] for e in range(3)]
            fat = tuple(slice(i[0], i[-1] + 1) for i in ids)
            blocos = [np.where(m[fat], c[fat], 0) for c in cores]
            linhas = [arr[f.start:f.stop + 1] for arr, f in zip((self.xs, self.ys, self.zs), fat)]
            corpo = m[fat]
            for e in range(3):
                a = np.moveaxis(np.stack(blocos), e + 1, 0)
                b = np.moveaxis(corpo, e, 0)
                fica = [0] + [i for i in range(1, a.shape[0]) if not ((a[i] == a[i - 1]).all() and (b[i] == b[i - 1]).all())]
                blocos = [np.take(q, fica, axis=e) for q in blocos]
                corpo = np.take(corpo, fica, axis=e)
                linhas[e] = np.concatenate([linhas[e][fica], linhas[e][-1:]])
            quads = []
            for (eixo, sinal), b in zip(direcoes, blocos):
                for i, j, k in np.argwhere(b > 0):
                    p = [i, j, k]
                    u, v = [(1, 2), (2, 0), (0, 1)][eixo]
                    borda = p[eixo] + (1 if sinal > 0 else 0)
                    cantos = []
                    for du, dv in ((0, 0), (1, 0), (1, 1), (0, 1)):
                        q = [0, 0, 0]
                        q[eixo], q[u], q[v] = borda, p[u] + du, p[v] + dv
                        cantos.append(tuple(q))
                    if sinal > 0: cantos.reverse()
                    quads.append((cantos, self.nomes_cor[b[i, j, k] - 1]))
            saida[nome] = (linhas, quads)
        return saida

    def ligadas(self, fechadas=()):
        dono = self.dono_
        livre = dono >= 0
        for n, v in enumerate(self.vaos):
            if v.tipo in ('vidro', 'janela') or v in fechadas: livre &= dono != self.base + n
        visto = np.zeros(dono.shape, bool)
        visto[0, -1, 0] = True
        while True:
            novo = visto.copy()
            for e in range(3):
                a = np.moveaxis(novo, e, 0)
                b = np.moveaxis(visto, e, 0)
                a[1:] |= b[:-1]
                a[:-1] |= b[1:]
            novo &= livre
            if (novo == visto).all(): break
            visto = novo
        return {n: bool((visto & (dono == self.indice[n])).any()) for n in self.salas}

    def avisa(self):
        linhas = []
        nomes = list(self.salas)
        for i, a in enumerate(nomes):
            for b in nomes[i + 1:]:
                for c in self.salas[a].caixas:
                    for d in self.salas[b].caixas:
                        if cruza(c, d): linhas.append('SOBREPOE %s e %s' % (a, b))
        for v in self.vaos:
            for s in self.salas.values():
                if s.nome in (v.a, v.b): continue
                if any(cruza(v.caixa, c) for c in s.caixas): linhas.append('VAO %s-%s corta a sala %s' % (v.a, v.b, s.nome))
        return linhas


def desenha(planta, arquivo, niveis, escala=12, raio=57, extras=None, circulo=56):
    from PIL import Image, ImageDraw, ImageFont
    try: fonte, media = ImageFont.truetype('arial.ttf', 13), ImageFont.truetype('arialbd.ttf', 22)
    except OSError: fonte = media = ImageFont.load_default()
    lado = int(raio * 2 * escala)
    for titulo, y in niveis:
        im = Image.new('RGB', (lado, lado), (226, 233, 238))
        d = ImageDraw.Draw(im)
        px = lambda x, z: (lado / 2 + x * escala, lado / 2 - z * escala)

        def rect(c, cor, borda=None):
            a, b = px(c[0], c[5]), px(c[1], c[4])
            d.rectangle((a[0], a[1], b[0], b[1]), fill=cor, outline=borda)
        for r in range(-50, 51, 10):
            d.line((px(r, -raio), px(r, raio)), fill=(205, 212, 218))
            d.line((px(-raio, r), px(raio, r)), fill=(205, 212, 218))
            d.text(px(r + 0.1, -raio + 1.5), str(r), fill=(140, 150, 160), font=fonte)
            d.text(px(-raio + 0.2, r), str(r), fill=(140, 150, 160), font=fonte)
        for m in planta.massas:
            if m[0][2] <= y + 1.2 <= m[0][3]: rect(m[0], (74, 80, 92))
        vistas = [(s, c) for s in planta.salas.values() for c in s.caixas if c[2] - 0.01 <= y + 1.2 <= c[3]]
        for s, c in vistas: rect(c, (246, 240, 226) if abs(c[2] - y) < 0.3 else (214, 226, 240))
        for c in planta.aberturas:
            if c[2] <= y + 1.2 <= c[3]: rect(c, (226, 233, 238))
        for c in getattr(planta, 'muros', []):
            if c[2] <= y + 1.2 <= c[3]: rect(c, (74, 80, 92))
        for c, cor, topo in planta.cheios:
            if c[2] <= y + 1.2 <= c[3]: rect(c, (120, 126, 138))
        for v in planta.vaos:
            c = v.caixa
            if v.tipo in ('janela', 'vidro'):
                if c[2] - 1.6 <= y + 1.2 <= c[3]: rect(c, (120, 190, 226))
            elif c[2] - 0.3 <= y <= c[2] + 0.3 or c[2] <= y + 1.2 <= c[3]:
                rect(c, {'azul': (60, 110, 230), 'amarelo': (240, 200, 30), 'vermelho': (220, 40, 40), 'limpa': (90, 200, 160)}.get(v.tipo, (224, 150, 70)))
        if extras: extras(d, px, y, escala)
        d.ellipse((*px(-circulo, circulo), *px(circulo, -circulo)), outline=(200, 80, 60), width=2)
        feitas = set()
        for s, c in vistas:
            if s.nome in feitas: continue
            feitas.add(s.nome)
            maior = max((q for q in s.caixas if q[2] - 0.01 <= y + 1.2 <= q[3]), key=lambda q: (q[1] - q[0]) * (q[5] - q[4]))
            t = s.titulo
            w = d.textlength(t, font=fonte)
            p = px((maior[0] + maior[1]) / 2, (maior[4] + maior[5]) / 2)
            d.text((p[0] - w / 2, p[1] - 8), t, fill=(30, 34, 44), font=fonte)
        d.text((14, 10), titulo, fill=(30, 34, 44), font=media)
        im.save(arquivo % titulo.split(' ')[0])
