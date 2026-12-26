from ABISMO_moveis import *
import ABISMO_base, inspect

medidas = {}
tipos_janela = ('janela', 'seteira', 'vitral', 'rosacea', 'oculo', 'ogiva_janela')


def chama_movel(func, b, args, op):
    nomes = list(inspect.signature(func).parameters)
    func(b, 0, 0, 0, *(((0,) + tuple(args)) if len(nomes) > 4 and nomes[4] == 'yaw' and args else tuple(args)), **op)


def mede(func, *args, **op):
    chave = (getattr(func, '__name__', str(func)), repr(args), repr(sorted(op.items())))
    if chave in medidas: return medidas[chave]
    antes, solidos, encosta_, sem, conta = set(bpy.data.objects.keys()), len(Kit.solids), len(encostados), len(sem_texto), Kit.count
    pecas_ = getattr(Kit, 'pecas', [])
    quantas = len(pecas_)
    b = Bloco('medida')
    chama_movel(func, b, args, op)
    lo, hi = Vector((1e9,) * 3), Vector((-1e9,) * 3)
    for tag, k in b.kits.items():
        if tag != 'pv':
            for v in k.bm.verts:
                if not v.link_faces: continue
                for i in range(3): lo[i], hi[i] = min(lo[i], v.co[i]), max(hi[i], v.co[i])
        k.bm.free()
    del Kit.solids[solidos:], encostados[encosta_:], sem_texto[sem:], pecas_[quantas:]
    Kit.count = conta
    for nome in set(bpy.data.objects.keys()) - antes: bpy.data.objects.remove(bpy.data.objects[nome], do_unlink=True)
    medidas[chave] = (lo, hi)
    return lo, hi


def cruza(a, c, folga=0.0):
    for p in (a, c):
        for i in range(len(p)):
            e = (p[(i + 1) % len(p)][0] - p[i][0], p[(i + 1) % len(p)][1] - p[i][1])
            n = math.hypot(*e)
            if n < 1e-6: continue
            n = (e[1] / n, -e[0] / n)
            pa, pc = [q[0] * n[0] + q[1] * n[1] for q in a], [q[0] * n[0] + q[1] * n[1] for q in c]
            if max(pa) + folga <= min(pc) or max(pc) + folga <= min(pa): return False
    return True


class Posto:
    def __init__(self, nome, cantos, y0, y1, tipo='movel', x=0.0, y=0.0, z=0.0, yaw=0.0): self.nome, self.cantos, self.y0, self.y1, self.tipo, self.x, self.y, self.z, self.yaw = nome, cantos, y0, y1, tipo, x, y, z, yaw

    def ponto(self, u, v, w):
        a = math.radians(self.yaw)
        return self.x + math.cos(a) * u + math.sin(a) * w, self.y + v, self.z - math.sin(a) * u + math.cos(a) * w

    def __repr__(self): return '%s em (%.2f %.2f) giro %.0f' % (self.nome, self.x, self.z, self.yaw)


class Arruma:
    def __init__(self, b, y=0.0, centro=None, folga=0.015, respiro=0.02):
        self.b, self.y, self.centro, self.folga, self.respiro, self.postos, self.recusas = b, y, centro, folga, respiro, [], []

    def reserva(self, nome, x0, x1, z0, z1, y0=None, y1=None):
        self.postos.append(Posto(nome, [(x0, z0), (x1, z0), (x1, z1), (x0, z1)], self.y if y0 is None else y0, self.y + 2.4 if y1 is None else y1, 'vazio', (x0 + x1) / 2, self.y, (z0 + z1) / 2))
        return self

    def faixa(self, nome, x, z, yaw, w, tras, frente, y0, y1):
        a = math.radians(yaw)
        p = lambda u, v: (x + math.cos(a) * u + math.sin(a) * v, z - math.sin(a) * u + math.cos(a) * v)
        self.postos.append(Posto(nome, [p(-w / 2, -tras), p(w / 2, -tras), p(w / 2, frente), p(-w / 2, frente)], y0, y1, 'vazio', x, self.y, z, yaw))
        return self

    def porta(self, x, z, yaw=0, w=1.4, frente=1.1, tras=1.1, h=2.4): return self.faixa('porta', x, z, yaw, w + 0.1, tras, frente, self.y + 0.02, self.y + h)
    def escada(self, x, z, yaw, w, comp, sobe=3.0, pe=1.1, topo=1.1): return self.faixa('escada', x, z, yaw, w + 0.1, pe, comp + topo, self.y + 0.02, self.y + sobe + 2.1)
    def janela(self, x, z, yaw, w, lo, hi, fundo=0.5): return self.faixa('janela', x, z, yaw, w, fundo, fundo, self.y + lo + 0.05, self.y + hi)

    def vaos(self, x0, x1, z0, z1):
        for q, u, w2, h2, tipo, dono in aberturas:
            if not (x0 - 0.9 <= q.x <= x1 + 0.9 and z0 - 0.9 <= q.z <= z1 + 0.9): continue
            if q.y + h2 < self.y + 0.3 or q.y - h2 > self.y + 2.6: continue
            yaw = math.degrees(math.atan2(-u.z, u.x))
            if q.y - h2 < self.y + 0.35 and tipo not in tipos_janela: self.porta(q.x, q.z, yaw, w2 * 2, h=q.y + h2 - self.y)
            else: self.janela(q.x, q.z, yaw, w2 * 2, max(0.0, q.y - h2 - self.y), q.y + h2 - self.y)
        return self

    def cantos(self, lo, hi, x, z, yaw):
        a = math.radians(yaw)
        return [(x + math.cos(a) * u + math.sin(a) * w, z - math.sin(a) * u + math.cos(a) * w) for u, w in ((lo.x, lo.z), (hi.x, lo.z), (hi.x, hi.z), (lo.x, hi.z))]

    def estorva(self, cantos, y0, y1, folga=None):
        for q in self.postos:
            if y1 <= q.y0 + 0.005 or y0 >= q.y1 - 0.005: continue
            if cruza(cantos, q.cantos, (self.respiro if folga is None else folga) if q.tipo == 'movel' else 0.0): return q
        return None

    def encosta(self, func, a, c, u=None, *args, alto=0.0, dentro=None, desliza=1.6, folga=None, obrigatorio=False, **op):
        nome = getattr(func, '__name__', str(func))
        a, c = Vector((a[0], 0, a[1])), Vector((c[0], 0, c[1]))
        L = (c - a).length
        d = (c - a).normalized()
        n = Vector((-d.z, 0, d.x))
        alvo_ = dentro or self.centro
        if alvo_ is None: raise ValueError('%s: diga onde fica o meio da sala (centro= ou dentro=)' % nome)
        if n.dot(Vector((alvo_[0], 0, alvo_[1])) - a) < 0: n = -n
        yaw = math.degrees(math.atan2(n.x, n.z))
        lo, hi = mede(func, *args, **op)
        meia, centro_u = (hi.x - lo.x) / 2, (hi.x + lo.x) / 2
        eixo = Vector((n.z, 0, -n.x))
        u = L / 2 if u is None else u
        ruim = None
        for passo in range(int(desliza / 0.1) + 1):
            for sinal in ((1,) if passo == 0 else (1, -1)):
                s = u + sinal * passo * 0.1
                if s - meia < 0.005 or s + meia > L - 0.005:
                    ruim = ruim or 'nao cabe na parede de %.2f m' % L
                    continue
                p = a + d * s + n * ((self.folga if folga is None else folga) - lo.z) - eixo * centro_u
                cantos = self.cantos(lo, hi, p.x, p.z, yaw)
                q = self.estorva(cantos, self.y + alto + lo.y, self.y + alto + hi.y)
                if q:
                    ruim = 'bate em %r' % q
                    continue
                return self.assenta(func, nome, p.x, p.z, yaw, alto, lo, hi, cantos, args, op)
        return self.recusa(nome, ruim, obrigatorio)

    def poe(self, func, x, z, yaw=0, *args, alto=0.0, obrigatorio=False, sobre=None, **op):
        nome = getattr(func, '__name__', str(func))
        lo, hi = mede(func, *args, **op)
        cantos = self.cantos(lo, hi, x, z, yaw)
        q = self.estorva(cantos, self.y + alto + lo.y, self.y + alto + hi.y)
        if q and q is not sobre: return self.recusa(nome, 'bate em %r' % q, obrigatorio)
        return self.assenta(func, nome, x, z, yaw, alto, lo, hi, cantos, args, op)

    def assenta(self, func, nome, x, z, yaw, alto, lo, hi, cantos, args, op):
        with self.b.frame(x, self.y + alto, z, yaw): chama_movel(func, self.b, args, op)
        q = Posto(nome, cantos, self.y + alto + lo.y, self.y + alto + hi.y, 'movel', x, self.y + alto, z, yaw)
        self.postos.append(q)
        return q

    def recusa(self, nome, motivo, obrigatorio):
        if obrigatorio: raise ValueError('%s nao coube: %s' % (nome, motivo))
        self.recusas.append((nome, motivo))
        fala('NAO COUBE', nome, 'no bloco', self.b.nome, motivo)
        return None

    def bau_de_saque(self, a, c, u=None, tipo='castelo', **op): return self.encosta(caixa_medida, a, c, u, tipo, **op)

    def frente_livre(self, fundo=0.6):
        ruins = []
        for q in self.postos:
            if q.tipo != 'movel' or q.nome not in com_frente: continue
            a = math.radians(q.yaw)
            f = [(p[0] + math.sin(a) * fundo, p[1] + math.cos(a) * fundo) for p in (q.cantos[2], q.cantos[3])]
            zona = [q.cantos[3], q.cantos[2], f[0], f[1]]
            for r in self.postos:
                if r is q or r.tipo != 'movel' or r.y0 > q.y0 + 1.6 or r.y1 < q.y0 + 0.15: continue
                if cruza(zona, r.cantos, -0.05): ruins.append((q, r))
        for q, r in ruins: fala('FRENTE TAPADA', repr(q), 'por', repr(r))
        return ruins


com_frente = {'bau', 'caixa_medida', 'estante_livros', 'escrivaninha', 'altar_lume', 'cozinha_forno', 'forja', 'suporte_armas', 'prateleira'}


def caixa_medida(b, x, y, z, tipo='castelo'):
    if b.nome == 'medida': b.m.tijolo(x - 0.58, y, z - 0.42, x + 0.58, y + 0.8, z + 0.42, 'WoodDark')
    else: ABISMO_base.caixa(b, x, y, z, 0, tipo)


def choques_da_zona(folga=-0.03, ignora=()):
    lista, saida = getattr(Kit, 'pecas', []), []
    dados = []
    for q in lista:
        ys = [(q.m @ Vector((x, y, z))).y for x in (q.lo.x, q.hi.x) for y in (q.lo.y, q.hi.y) for z in (q.lo.z, q.hi.z)]
        dados.append((q, [(c[0], c[2]) for c in q.cantos], min(ys), max(ys)))
    for i, (q, c, y0, y1) in enumerate(dados):
        if q.nome in ignora: continue
        for r, e, v0, v1 in dados[i + 1:]:
            if r.nome in ignora or y1 - 0.02 <= v0 or v1 - 0.02 <= y0 or (Vector(q.centro) - Vector(r.centro)).length > 9: continue
            if cruza(c, e, folga): saida.append((q.nome, tuple(round(t, 2) for t in q.centro), r.nome, tuple(round(t, 2) for t in r.centro)))
    return saida


if __name__ == '__main__':
    from ABISMO_foto import *
    comeca()
    b = bloco('sala')
    paredes(b, [(-4, -3), (-4, 3), (4, 3), (4, -3)], 0, 3.2, 0.5, [furo(0, 3, 1.4, 0, 2.4, 'arco'), furo(-4, 0, 1.2, 1.1, 2.4, 'arco')], fora='castelo', dentro='sala')
    laje(b, -4, 4, -3, 3, 0)
    x0, x1, z0, z1 = -3.75, 3.75, -2.75, 2.75
    s = Arruma(b, 0.0, (0, 0)).vaos(x0, x1, z0, z1)
    print('RESERVAS', [q.nome for q in s.postos])
    fundo, direita, esquerda, frente_ = ((x0, z0), (x1, z0)), ((x1, z0), (x1, z1)), ((x0, z0), (x0, z1)), ((x0, z1), (x1, z1))
    s.encosta(estante_livros, *fundo, 1.2, w=1.8, h=2.4)
    s.encosta(escrivaninha, *fundo, 3.9)
    s.encosta(quadro, *fundo, 3.9, alto=2.0)
    s.encosta(bau, *fundo, 6.0)
    s.encosta(cama, *direita, 1.4)
    s.encosta(suporte_armas, *direita, 1.6, w=1.6)
    s.encosta(banco, *esquerda, 2.75, comp=1.6)
    s.encosta(armadura, *esquerda, 2.75)
    s.encosta(barril, *frente_, 3.75, desliza=3.0)
    s.poe(mesa_longa, 0.2, 0.2, 0, 2.4)
    s.poe(cadeira, 0.2, 0.3, 0)
    s.bau_de_saque(*frente_, 6.4)
    s.frente_livre()
    print('POSTOS', [repr(q) for q in s.postos if q.tipo == 'movel'])
    print('RECUSAS', s.recusas)
    fecha('sala', exporta=False)
    acende_materiais()
    ambiente('estudio')
    foto('arruma/sala_a', (3.4, 7.2, 4.6), (0, 0.2, -0.4), 24, (1280, 960))
    foto('arruma/sala_b', (-0.4, 6.4, -4.4), (0, 0.4, 1.0), 24, (1280, 960))
