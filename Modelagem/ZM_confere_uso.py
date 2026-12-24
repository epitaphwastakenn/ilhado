import math, sys
from collections import defaultdict
from mathutils import Vector
from mathutils.bvhtree import BVHTree

altura_livre = 2.05
patamar = 0.9
frente_caixa = 0.8
viradas = ('camera', 'computador', 'cadeira', 'painel_controle', 'armario', 'arquivo_gaveta', 'quadro_eletrico', 'servidor', 'maquina_fita', 'geladeira', 'monitor', 'console', 'projetor', 'fogao', 'pia')


def texto(p): return '(%.2f %.2f %.2f)' % (p.x, p.y, p.z)


def movel(parte): return 'moveis' in parte


def eixo(yaw):
    a = math.radians(yaw)
    return Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a)))


def degraus(c):
    andares = defaultdict(list)
    for t in c.tris:
        if t.n.y > 0.985 and not movel(t.parte) and not t.parte.startswith(('vidro', 'brilho', 'terra')): andares[round(t.a.y / 0.012)].append(t)
    placas = []
    for lista in andares.values():
        pai = list(range(len(lista)))

        def raiz(i):
            while pai[i] != i:
                pai[i] = pai[pai[i]]
                i = pai[i]
            return i
        dono = {}
        for i, t in enumerate(lista):
            for p in (t.a, t.b, t.c):
                k = (round(p.x * 200), round(p.z * 200))
                j = dono.setdefault(k, i)
                pai[raiz(i)] = raiz(j)
        grupos = defaultdict(list)
        for i, t in enumerate(lista): grupos[raiz(i)].append(t)
        for g in grupos.values():
            if len(g) > 40: continue
            pts = [p for t in g for p in (t.a, t.b, t.c)]
            borda = max(((t.a, t.b) for t in g), key=lambda q: (q[0] - q[1]).length)
            borda = max([(p, q) for t in g for p, q in ((t.a, t.b), (t.b, t.c), (t.c, t.a))], key=lambda q: (Vector((q[0].x - q[1].x, 0, q[0].z - q[1].z))).length)
            melhor = None
            for p, q in {((t.a.x, t.a.z), (t.b.x, t.b.z)) for t in g} | {((t.b.x, t.b.z), (t.c.x, t.c.z)) for t in g} | {((t.c.x, t.c.z), (t.a.x, t.a.z)) for t in g}:
                l = math.hypot(q[0] - p[0], q[1] - p[1])
                if l < 0.05: continue
                u = Vector(((q[0] - p[0]) / l, 0, (q[1] - p[1]) / l))
                v = Vector((u.z, 0, -u.x))
                us, vs = [r.dot(u) for r in pts], [r.dot(v) for r in pts]
                a, b = max(us) - min(us), max(vs) - min(vs)
                if melhor is None or a * b < melhor[0]: melhor = (a * b, a, b, u, v, u * ((max(us) + min(us)) / 2) + v * ((max(vs) + min(vs)) / 2))
            if not melhor: continue
            _, a, b, u, v, meio = melhor
            if a < b: a, b, u, v = b, a, v, u
            if 0.13 < b < 0.95 and 0.55 < a < 6 and b < a * 0.85: placas.append((Vector((meio.x, pts[0].y, meio.z)), a, b, u))
    casas = defaultdict(list)
    for i, q in enumerate(placas): casas[math.floor(q[0].x), math.floor(q[0].z)].append(i)
    sobe, desce = {}, {}
    for i, (p, a, b, u) in enumerate(placas):
        melhor = None
        for dx in (-1, 0, 1):
            for dz in (-1, 0, 1):
                for j in casas[math.floor(p.x) + dx, math.floor(p.z) + dz]:
                    q = placas[j]
                    h = q[0].y - p.y
                    d = Vector((q[0].x - p.x, 0, q[0].z - p.z))
                    if not 0.09 < h < 0.3 or not 0.14 < d.length < 0.75 or abs(d.normalized().dot(u)) > 0.45 or abs(q[1] - a) > a * 0.4: continue
                    if melhor is None or d.length + abs(h - 0.18) < melhor[0]: melhor = (d.length + abs(h - 0.18), j)
        if melhor and melhor[1] not in desce: sobe[i], desce[melhor[1]] = melhor[1], i
    lances = []
    for i in range(len(placas)):
        if i in desce or i not in sobe: continue
        fila = [i]
        while fila[-1] in sobe: fila.append(sobe[fila[-1]])
        if len(fila) >= 4: lances.append([placas[j] for j in fila])
    return lances


def piso(w, p, sobe, desce):
    hit = w.solid.ray_cast(p + Vector((0, sobe, 0)), Vector((0, -1, 0)), sobe + desce)
    return hit[0].y if hit[0] is not None else None


def ponta(w, p, d, u, larg, y0, y1):
    ruins = 0
    for lado in (-0.3, 0.0, 0.3):
        q = p + u * (lado * larg)
        falta = None
        olho = Vector((q.x, (y0 + y1) / 2 + 1.0, q.z))
        muro = w.solid.ray_cast(olho, d, patamar)
        if muro[0] is not None: falta = muro[3]
        for k in (0.12, 0.35, 0.6, patamar):
            f = piso(w, Vector((q.x, y1, q.z)) + d * k, 0.5, 1.2)
            if f is None or not y0 <= f <= y1: falta = min(falta if falta is not None else 9, k)
        if falta is not None: ruins += 1
        if lado == 0.0: centro = falta
    return centro if ruins >= 2 and centro is not None else None


def escadas(w, c, arq):
    linhas = []
    for lance in degraus(c):
        p0, p1, q0, q1 = lance[0][0], lance[1][0], lance[-1][0], lance[-2][0]
        cima, baixo = Vector((q0.x - q1.x, 0, q0.z - q1.z)).normalized(), Vector((p0.x - p1.x, 0, p0.z - p1.z)).normalized()
        nome = 'escada de %s a %s' % (texto(p0), texto(q0))
        f = ponta(w, q0 + cima * lance[-1][2] / 2, cima, lance[-1][3], lance[-1][1], q0.y - 0.06, q0.y + 0.3)
        if f is not None: linhas.append('ESCADA PRO NADA %s: no alto o piso acaba a %.2f m, precisa de %.1f' % (nome, f, patamar))
        f = ponta(w, p0 + baixo * lance[0][2] / 2, baixo, lance[0][3], lance[0][1], p0.y - 0.3, p0.y + 0.06)
        if f is not None: linhas.append('ESCADA PRO NADA %s: no pe o piso acaba a %.2f m, precisa de %.1f' % (nome, f, patamar))
        pior = None
        for p, a, b, u in lance:
            batidas = {}
            for lado in (-0.3, 0.0, 0.3):
                q = p + u * (lado * a) + Vector((0, 0.08, 0))
                for arvore in (arq, w.solid):
                    hit = arvore.ray_cast(q, Vector((0, 1, 0)), altura_livre - 0.08)
                    if hit[0] is not None and hit[3] > 0.3 and (lado not in batidas or hit[3] < batidas[lado][0]): batidas[lado] = (hit[3], hit[0])
            if 0.0 in batidas or len(batidas) > 1:
                m = min(batidas.values(), key=lambda q: q[0])
                if pior is None or m[0] < pior[0]: pior = m
        if pior: linhas.append('CABECA BATE %s: so %.2f m de altura em %s' % (nome, pior[0] + 0.08, texto(pior[1])))
    return linhas


def portas(w, c, arq):
    linhas = []
    casas = defaultdict(list)
    for x, y, z in w.cells: casas[round(x), round(z)].append((x, y, z))

    def anda(p, raio, alto):
        for i in (-1, 0, 1):
            for j in (-1, 0, 1):
                for x, y, z in casas[round(p.x) + i, round(p.z) + j]:
                    if abs(y - p.y) < alto and math.hypot(x - p.x, z - p.z) < raio: return True
        return False
    for tipo in ('porta', 'folha', 'passa'):
        for tag, p, yaw, s in c.marcas[tipo]:
            escada = 'escada' in tag.lower() or tag.lower().startswith(('pe ', 'alto '))
            n, u = eixo(yaw)
            nome = '%s %s em %s' % (tipo, tag, texto(p))
            if s[1] and s[1] + 0.09 < altura_livre: linhas.append('PORTA BAIXA %s: %.2f m, minimo %.2f' % (nome, s[1], altura_livre))
            if escada: continue
            if tipo != 'passa':
                for lado in (-1, 1):
                    q = p + n * (0.95 * lado)
                    if not anda(q, 0.75, 0.5): linhas.append('PORTA SEM CHAO %s: nao se anda do lado %s' % (nome, texto(q)))
            larg = s[0] * 0.8
            for lado in (-1, 1):
                livre, perto = [], []
                for i in range(5):
                    q = p + u * ((i - 2) / 4 * larg)
                    d = 9.0
                    for h in (0.6, 1.2, 1.8):
                        hit = arq.ray_cast(q + Vector((0, h, 0)) + n * (0.02 * lado), n * lado, 1.6)
                        if hit[0] is not None: d = min(d, hit[3])
                    (perto if d < 1.6 else livre).append((i, d))
                if livre and [i for i, d in perto if 0 < i < 4]: linhas.append('PILAR NA PASSAGEM %s: algo a %.2f m no meio do caminho, lado %s' % (nome, min(d for i, d in perto if 0 < i < 4), texto(p + n * lado)))
                elif not livre and max(d for _, d in perto) < 0.8: linhas.append('PASSAGEM TAPADA %s: parede a %.2f m' % (nome, max(d for _, d in perto)))
    return linhas


def tetos(w, c, arq, donos):
    grupos, casas = defaultdict(list), defaultdict(list)
    for x, y, z in w.cells: casas[round(x), round(z)].append((x, y, z))
    alto = lambda x, y, z: any(0.25 < y - b < 1.4 and math.hypot(a - x, d - z) < 1.2 for i in (-1, 0, 1) for j in (-1, 0, 1) for a, b, d in casas[round(x) + i, round(z) + j])
    for x, y, z in w.cells:
        hit = arq.ray_cast(Vector((x, y + 0.5, z)), Vector((0, 1, 0)), altura_livre - 0.5)
        if hit[0] is None or hit[1].y > -0.97 and hit[1].y < 0.97: continue
        if alto(x, y, z): continue
        grupos[round(x / 3), round(y), round(z / 3)].append((hit[3] + 0.5, hit[0], donos[hit[2]], hit[1].y > 0))
    return [('ANDA POR DENTRO de objeto sem colisao em %s: topo a %.2f m do piso (%s), %d pontos' if g[0][3] else 'TETO BAIXO em %s: %.2f m de altura (%s), %d pontos') % (texto(g[0][1]), g[0][0], g[0][2], len(g)) for g in (sorted(q, key=lambda r: r[0]) for q in grupos.values()) if len(g) >= 2]


def pilares(w, arq, passo=0.35):
    linhas = []
    andar_ = defaultdict(list)
    for x, y, z in w.cells: andar_[round(x / passo), round(z / passo)].append(y)
    vizinhos = ((1, 0), (-1, 0), (0, 1), (0, -1))
    nivel = lambda k, y: next((q for q in andar_.get(k, ()) if abs(q - y) < 0.3), None)
    vistos = set()
    for (i, j), alturas in list(andar_.items()):
        for y in alturas:
            for di, dj in vizinhos:
                k = (i + di, j + dj)
                if nivel(k, y) is not None or (*k, round(y)) in vistos: continue
                bloco, fila, aberto = {k}, [k], False
                while fila and not aberto:
                    q = fila.pop()
                    for ei, ej in vizinhos:
                        r = (q[0] + ei, q[1] + ej)
                        if r in bloco or nivel(r, y) is not None: continue
                        bloco.add(r)
                        fila.append(r)
                        if len(bloco) > 25: aberto = True
                vistos |= {(*q, round(y)) for q in bloco}
                if aberto: continue
                xs, zs = [q[0] * passo for q in bloco], [q[1] * passo for q in bloco]
                x0, x1, z0, z1 = min(xs), max(xs), min(zs), max(zs)
                meio = Vector(((x0 + x1) / 2, y, (z0 + z1) / 2))
                alto = 0
                for d, raio in ((Vector((1, 0, 0)), (x1 - x0) / 2), (Vector((-1, 0, 0)), (x1 - x0) / 2), (Vector((0, 0, 1)), (z1 - z0) / 2), (Vector((0, 0, -1)), (z1 - z0) / 2)):
                    if all(arq.ray_cast(meio + d * (raio + passo) + Vector((0, h, 0)), -d, raio + passo)[0] is not None for h in (0.5, 1.2, 1.9)): alto += 1
                if alto < 3: continue

                def vao(d, raio):
                    hit = arq.ray_cast(meio + d * (raio + passo) + Vector((0, 1.0, 0)), d, 6.0)
                    volta = arq.ray_cast(meio + d * (raio + passo) + Vector((0, 1.0, 0)), -d, 1.5)
                    return (hit[3] if hit[0] is not None else 6.0) + (volta[3] if volta[0] is not None else 0.0)
                ex, ez = [vao(Vector((q, 0, 0)), (x1 - x0) / 2) for q in (-1, 1)], [vao(Vector((0, 0, q)), (z1 - z0) / 2) for q in (-1, 1)]
                for cruza, corre in ((ex, ez), (ez, ex)):
                    if min(cruza) < 1.7 and max(cruza) < 2.6 and min(corre) > 2.0:
                        linhas.append('PILAR NO CORREDOR em %s: %.2f e %.2f m livres dos lados' % (texto(meio), *cruza))
                        break
    return linhas


def caixas(w, c):
    linhas = []
    for tag, p, yaw, s in c.marcas['caixa']:
        melhor = -9
        for i, giro in enumerate((0, 180, 90, 270)):
            n, u = eixo(yaw + giro)
            folga = []
            for d in (-n, n):
                r = 2.4
                for lado in (-0.4, 0.0, 0.4):
                    for h in (0.35, 0.95):
                        hit = w.solid.ray_cast(p + u * lado + Vector((0, h, 0)), d, 2.4)
                        if hit[0] is not None: r = min(r, hit[3])
                if r >= 1 and piso(w, p + d, 0.6, 0.5) is None: r = 0.2
                folga.append(r)
            nota = folga[0] - folga[1] * 0.25 - (1.2 if i > 1 else 0)
            if nota > melhor + 0.05: melhor, frente = nota, folga[0]
        if frente < 0.37 + frente_caixa: linhas.append('CAIXA SEM FRENTE %s em %s: %.2f m livres na frente, precisa de %.1f' % (tag, texto(p), frente - 0.4, frente_caixa))
    return linhas


def virados(arq):
    base = sys.modules.get('DEADZONE_base')
    linhas = []
    for p in getattr(base.Kit, 'pecas', []) if base else []:
        if not hasattr(p, 'm') or not p.nome.startswith(viradas): continue
        gira = p.m.to_3x3()
        if (gira @ Vector((0, 1, 0))).normalized().y < 0.95 or p.nome.startswith('cadeira') and p.h < 0.75: continue
        n = (gira @ Vector((0, 0, 1))).normalized()
        q = p.m @ Vector(((p.lo.x + p.hi.x) / 2, p.lo.y + (p.hi.y - p.lo.y) * 0.6, p.hi.z + 0.03))
        hit = arq.ray_cast(q, n, 0.5)
        olho = arq.ray_cast(Vector((q.x, p.m.translation.y + 1.65, q.z)), n, 0.75)
        if hit[0] is not None and olho[0] is not None: linhas.append('VIRADO PRA PAREDE %s em %s: parede a %.2f m da frente' % (p.nome, texto(q), hit[3]))
    return linhas


def confere_uso(w, c):
    lista = [t for t in c.tris if not movel(t.parte) and not t.peca and not t.parte.startswith(('vidro', 'brilho', 'cristal'))]
    pontos = [p for t in lista for p in (t.a, t.b, t.c)]
    arq = BVHTree.FromPolygons(pontos, [(i * 3, i * 3 + 1, i * 3 + 2) for i in range(len(lista))])
    donos = [t.parte for t in lista]
    return escadas(w, c, arq) + portas(w, c, arq) + tetos(w, c, arq, donos) + pilares(w, arq) + caixas(w, c) + virados(arq)
