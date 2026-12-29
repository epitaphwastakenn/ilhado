from ABISMO_base import *
from OFICINA_liga import movel_sozinho

acervo = {}
raizes = set()


class Peca:
    __slots__ = ('nome', 'faz', 'w', 'd', 'h', 'onde', 'solido', 'tampos', 'frente', 'familia', 'variantes', 'pegada')

    def caixa(self): return getattr(self, 'pegada', None) or self.volume()

    def volume(self):
        if self.onde == 'parede': return (-self.w / 2, 0.0, 0.0, self.w / 2, self.h, self.d)
        if self.onde == 'teto': return (-self.w / 2, -self.h, -self.d / 2, self.w / 2, 0.0, self.d / 2)
        return (-self.w / 2, 0.0, -self.d / 2, self.w / 2, self.h, self.d / 2)


def peca(nome, w, d, h, onde='chao', solido='caixa', tampos=(), frente=0.0, familia='vila', variantes=1, pegada=None):
    def guarda(faz):
        if nome in acervo: raise ValueError('peca repetida: ' + nome)
        p = Peca()
        p.nome, p.faz, p.w, p.d, p.h, p.onde, p.solido, p.tampos, p.frente, p.familia, p.variantes, p.pegada = nome, faz, w, d, h, onde, solido, tuple(tampos), frente, familia, variantes, pegada
        acervo[nome] = p
        return faz
    return guarda


dobras = {'balcao_canto': ('BarkDark',), 'lareira_pedra': ('BasaltDark',), 'lareira_nobre': ('BasaltDark',), 'lixeira': ('EyeWhite',), 'espinho_nadir': ('NadirCrust', 'NadirRedDark')}


def dobra(b, antes, cores):
    for k in b.kits.values():
        if not k.bm.is_valid: continue
        for f in list(k.bm.faces)[antes.get(k.name, 0):]:
            if k.slots[f.material_index] not in cores: continue
            g = k.bm.faces.new([k.bm.verts.new(v.co) for v in reversed(f.verts)])
            g.material_index, g.smooth = f.material_index, f.smooth


def desenha(b, nome, x, y, z, yaw=0, semente=0, **op):
    p = acervo[nome]
    with b.frame(x, y, z, yaw):
        inicio = {id(k): len(k.bm.faces) for k in b.kits.values() if k.bm.is_valid} if not fundo_[0] else None
        antes = {k.name: len(k.bm.faces) for k in b.kits.values() if k.bm.is_valid} if nome in dobras else None
        fundo_[0] += 1
        if p.variantes > 1: p.faz(b, semente % p.variantes, **op)
        else: p.faz(b, **op)
        if antes is not None: dobra(b, antes, dobras[nome])
        caixas = [] if p.solido is None else [p.volume()] if p.solido == 'caixa' else p.solido
        for q in caixas: b.solido(*q)
        fundo_[0] -= 1
        if inicio is not None: postos_.append((nome, b.mat.copy(), [(k, inicio.get(id(k), 0), len(k.bm.faces)) for k in b.kits.values() if k.bm.is_valid and len(k.bm.faces) > inicio.get(id(k), 0)], semente % p.variantes if not op else None, b))
    return p


def medida(b):
    pts = [v.co for k in b.kits.values() if k.bm.is_valid and not k.name.startswith('previa') for v in k.bm.verts]
    if not pts: return None
    return tuple(min(p[i] for p in pts) for i in range(3)) + tuple(max(p[i] for p in pts) for i in range(3))


def cruza(a, c, folga=0.004):
    for q in (a, c):
        for i in range(len(q)):
            nx, ny = q[i][1] - q[i - 1][1], q[i - 1][0] - q[i][0]
            m = math.hypot(nx, ny)
            if m < 1e-6: continue
            da, dc = [(u * nx + v * ny) / m for u, v in a], [(u * nx + v * ny) / m for u, v in c]
            if min(max(da), max(dc)) - max(min(da), min(dc)) < folga: return False
    return True


def coplanares(b, folga=0.002):
    planos = {}
    for k in b.kits.values():
        if not k.bm.is_valid: continue
        for f in k.bm.faces:
            f.normal_update()
            n = f.normal
            if n.length < 0.5: continue
            c = f.calc_center_median()
            chave = (round(n.x, 2), round(n.y, 2), round(n.z, 2), round(c.dot(n) / 0.004))
            planos.setdefault(chave, []).append(([v.co.copy() for v in f.verts], n.copy(), k.slots[f.material_index]))
    ruins = []
    for (nx, ny, nz, _), faces in planos.items():
        if len(faces) < 2: continue
        eixo = max(range(3), key=lambda i: abs((nx, ny, nz)[i]))
        ij = [i for i in range(3) if i != eixo]
        caixas = [(min(p[ij[0]] for p in f), max(p[ij[0]] for p in f), min(p[ij[1]] for p in f), max(p[ij[1]] for p in f)) for f, _, _ in faces]
        for i in range(len(faces)):
            for j in range(i + 1, len(faces)):
                a, c = caixas[i], caixas[j]
                u, v = min(a[1], c[1]) - max(a[0], c[0]), min(a[3], c[3]) - max(a[2], c[2])
                if u > 0.02 and v > 0.02 and u * v > 0.004 and faces[i][2] != faces[j][2] and len(faces[i][0]) == 4 and len(faces[j][0]) == 4 and cruza([(p[ij[0]], p[ij[1]]) for p in faces[i][0]], [(p[ij[0]], p[ij[1]]) for p in faces[j][0]]): ruins.append((round(u * v, 4), faces[i][2], faces[j][2], tuple(round(q, 2) for q in faces[i][0][0])))
    return sorted(ruins, reverse=True)


def avessos_vistos(b, onde='chao', passo=0.03, minimo=12):
    from mathutils.bvhtree import BVHTree
    pts, faces, cores = [], [], []
    for k in b.kits.values():
        if not k.bm.is_valid or k.name.startswith(('previa', 'agua')): continue
        for f in k.bm.faces:
            ids = list(range(len(pts), len(pts) + len(f.verts)))
            pts += [v.co.copy() for v in f.verts]
            for i in range(1, len(ids) - 1):
                faces.append((ids[0], ids[i], ids[i + 1]))
                cores.append(k.slots[f.material_index])
    if not faces: return []
    arvore = BVHTree.FromPolygons(pts, faces)
    lo, hi = [min(p[i] for p in pts) for i in range(3)], [max(p[i] for p in pts) for i in range(3)]
    meio, r = Vector([(p + q) / 2 for p, q in zip(lo, hi)]), Vector([q - p for p, q in zip(lo, hi)]).length / 2
    passo, vistos = max(passo, r / 45), {}
    voltas = range(-75, 76, 30) if onde == 'parede' else range(0, 360, 45)
    for giro in voltas:
        for sobe in (8, -20, -45) if onde == 'teto' else (6, 28, 55):
            a, e = math.radians(giro + 7), math.radians(sobe)
            olho = Vector((math.sin(a) * math.cos(e), math.sin(e), math.cos(a) * math.cos(e)))
            u = Vector((math.cos(a), 0, -math.sin(a)))
            v = olho.cross(u)
            n = int(r / passo) + 1
            for i in range(-n, n + 1):
                for j in range(-n, n + 1):
                    p = meio + u * (i * passo) + v * (j * passo) + olho * (r + 1)
                    onde_, normal, qual, d = arvore.ray_cast(p, -olho, 2 * r + 2)
                    if qual is None or normal.dot(olho) > -0.05: continue
                    if any(w[1].dot(olho) > 0 for w in arvore.find_nearest_range(onde_, 0.004)): continue
                    vistos.setdefault((giro, sobe), []).append((cores[qual], onde_))
    ruins = []
    for (giro, sobe), lista in vistos.items():
        for cor in {c for c, _ in lista}:
            q = [p for c, p in lista if c == cor]
            if len(q) >= minimo: ruins.append((round(len(q) * passo * passo, 3), cor, (giro, sobe), tuple(round(w, 2) for w in q[len(q) // 2])))
    return sorted(ruins, reverse=True)


def confere_peca(nome):
    p = acervo[nome]
    erros = []
    for s in range(p.variantes):
        comeca()
        b = bloco('peca')
        desenha(b, nome, 0, 0, 0, 0, s)
        m = medida(b)
        if m is None:
            erros.append('vazia')
            continue
        q, funda = p.volume(), nome in raizes and -0.22 < m[1] < 0
        if funda: m = (m[0], 0.0, *m[2:])
        for i, eixo in enumerate('xyz'):
            if m[i] < q[i] - 0.012: erros.append('%s passa %.3f m do limite baixo em %s' % (nome, q[i] - m[i], eixo))
            if m[i + 3] > q[i + 3] + 0.012: erros.append('%s passa %.3f m do limite alto em %s' % (nome, m[i + 3] - q[i + 3], eixo))
            if not p.pegada and (q[i + 3] - q[i]) - (m[i + 3] - m[i]) > max(0.12, 0.2 * (q[i + 3] - q[i])): erros.append('%s: caixa declarada grande demais em %s (%.2f para %.2f)' % (nome, eixo, q[i + 3] - q[i], m[i + 3] - m[i]))
        if p.onde in ('chao', 'tampo') and abs(m[1]) > 0.012: erros.append('%s nao encosta no chao: %.3f' % (nome, m[1]))
        if p.onde == 'parede' and m[2] > 0.012: erros.append('%s nao encosta na parede: %.3f' % (nome, m[2]))
        if p.onde == 'teto' and m[4] < -0.012: erros.append('%s nao encosta no teto: %.3f' % (nome, m[4]))
        erros += ['%s: faces no mesmo plano %s' % (nome, r) for r in coplanares(b)[:4]]
        erros += ['%s: malha aberta a vista, %.3f m2 de %s olhando de %s em %s' % (nome, *r) for r in avessos_vistos(b, p.onde)[:1]]
        erros += movel_sozinho([b], nome, p.onde)[:6]
    return list(dict.fromkeys(erros))


def vitrine(nomes, arquivo, colunas=6, passo=None, tam=(1800, 1000), ambiente_='estudio'):
    comeca()
    b = bloco('vitrine')
    lado = passo or max(1.6, max(max(acervo[n].w, acervo[n].d) for n in nomes) + 0.9)
    linhas = (len(nomes) + colunas - 1) // colunas
    alto = max(acervo[n].h for n in nomes)
    for i, n in enumerate(nomes):
        p, x, z = acervo[n], (i % colunas - (colunas - 1) / 2) * lado, -(i // colunas) * lado * 1.25
        y = 0.0
        if p.onde == 'parede':
            y = 0.9
            b.k.tijolo(x - p.w / 2 - 0.15, 0, z - 0.12, x + p.w / 2 + 0.15, y + p.h + 0.2, z, 'PlasterCream')
        elif p.onde == 'teto': y = p.h + 0.4
        desenha(b, n, x, y, z, 0, i)
    x = -(colunas - 1) / 2 * lado - 1.0
    b.k.tijolo(x - 0.22, 0, -0.12, x + 0.22, 1.45, 0.12, 'ClothBlue')
    b.k.blob((x, 1.63, 0), 0.15, 'PlasterCream')
    fecha('vitrine', exporta=False)
    acende_materiais()
    chao_foto(cor='CastleStoneDark')
    ambiente(ambiente_)
    larg = colunas * lado
    meio = -(linhas - 1) * lado * 1.25 / 2
    foto(arquivo, (larg * 0.12, alto * 0.6 + larg * 0.52, larg * 0.95 + 1), (0, alto * 0.3, meio), 32, tam)


from ABISMO_foto import acende_materiais, ambiente, chao_foto, foto
