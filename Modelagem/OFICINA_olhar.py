from OFICINA_corpo import *
import time
from mathutils.bvhtree import BVHTree
from ABISMO_base import aguas_feitas, faces_de_telhado, oitoes_feitos

sobra_telha, parede_alta, folga_vao = 0.045, 0.55, 0.9


def dentro_de(pts, p, folga=0.0):
    n = (pts[1] - pts[0]).cross(pts[2] - pts[0]).normalized()
    for i, a in enumerate(pts):
        c = pts[(i + 1) % len(pts)]
        e = c - a
        if e.length < 1e-5: continue
        if n.cross(e).normalized().dot(p - a) < folga: return False
    return True


def sala_em(o, x, y, z):
    for c in o.corpos:
        v = at(c.x, c.y0, c.z, c.yaw).inverted() @ Vector((x, y, z))
        t = c.em(v.x, v.y, v.z)
        if -900 < t < 0: return list(c.salas.values())[-t - 1], v.y
    return None


def em_oitao(p):
    for m, L, h, t in oitoes_feitos:
        v = m @ p
        if abs(v.z) < t / 2 and 0 < v.y < h and abs(v.x) < L / 2 * (1 - v.y / h): return True
    return False


def parede_em(o, x, y, z): return o.cheio(x, y, z) or em_oitao(Vector((x, y, z)))


def coberto(p, menos):
    for pol in aguas_feitas:
        if pol is menos: continue
        n = (pol[1] - pol[0]).cross(pol[2] - pol[0]).normalized()
        if n.y < 0.05: continue
        q = Vector((p.x, p.y - (p - pol[0]).dot(n) / n.y, p.z))
        if p.y + 0.02 < q.y < p.y + 4 and dentro_de(pol, q, -0.05): return True
    return False


def beira_da_agua(pol, p):
    for a, c in zip(pol[1:], [*pol[2:], pol[0]]):
        e = c - a
        if e.length > 0.05 and (p - a - e * ((p - a).dot(e) / e.dot(e))).length < 0.35: return True
    return False


def triangulos_fora_do_telhado():
    dono = {}
    for k, a, b in faces_de_telhado: dono.setdefault(id(k), set()).update(range(a, b))
    pts, nomes = [], []
    for b in blocos.values():
        for tag, k in b.kits.items():
            if tag == 'pv' or not k.bm.is_valid or 'telha' in b.nome: continue
            meu = dono.get(id(k), ())
            for i, f in enumerate(k.bm.faces):
                if i in meu: continue
                v = [q.co for q in f.verts]
                for j in range(1, len(v) - 1):
                    pts.append((*v[0], *v[j], *v[j + 1]))
                    nomes.append((b.nome, k.slots[f.material_index]))
    return np.array(pts, float).reshape(-1, 3, 3), nomes


def confere_telhados(o):
    if not aguas_feitas: return
    T, nomes = triangulos_fora_do_telhado()
    baixo, alto = T.min(axis=1), T.max(axis=1)
    arvore = BVHTree.FromPolygons([tuple(p) for p in T.reshape(-1, 3)], [(i, i + 1, i + 2) for i in range(0, len(T) * 3, 3)])
    furos, vizinhas, lado_celula = {}, {}, 8.0

    def celula(i, j):
        if (i, j) not in vizinhas: vizinhas[i, j] = np.where((baixo[:, 0] <= (i + 1) * lado_celula) & (alto[:, 0] >= i * lado_celula) & (baixo[:, 2] <= (j + 1) * lado_celula) & (alto[:, 2] >= j * lado_celula))[0]
        return vizinhas[i, j]
    for pol in aguas_feitas:
        n = (pol[1] - pol[0]).cross(pol[2] - pol[0]).normalized()
        if n.y < 0: continue
        P = np.array([tuple(p) for p in pol])
        a, b = P.min(axis=0), P.max(axis=0)
        celulas = [celula(i, j) for i in range(math.floor(a[0] / lado_celula), math.floor(b[0] / lado_celula) + 1) for j in range(math.floor(a[2] / lado_celula), math.floor(b[2] / lado_celula) + 1)]
        perto = celulas[0] if len(celulas) == 1 else np.unique(np.concatenate(celulas))
        perto = perto[(baixo[perto] <= b).all(axis=1) & (alto[perto] >= a).all(axis=1)]
        if not len(perto): continue
        H = (T[perto] - P[0]) @ np.array(tuple(n))
        for i, h in zip(perto[(H.max(axis=1) > sobra_telha) & (H.min(axis=1) < 0)], H[(H.max(axis=1) > sobra_telha) & (H.min(axis=1) < 0)]):
            corte = []
            for a, b in ((0, 1), (1, 2), (2, 0)):
                if (h[a] - sobra_telha) * (h[b] - sobra_telha) < 0: corte.append(Vector(T[i][a]).lerp(Vector(T[i][b]), (sobra_telha - h[a]) / (h[b] - h[a])))
            if len(corte) < 2: continue
            for q in (corte[0].lerp(corte[1], k) for k in (0.1, 0.5, 0.9)):
                if not dentro_de(pol, q, 0.06): continue
                if any(parede_em(o, q.x + math.sin(a) * r, q.y + parede_alta, q.z + math.cos(a) * r) for r in (0.0, 0.1, 0.22) for a in ([0] if r == 0 else [math.tau * k / 8 for k in range(8)])): continue
                if coberto(q, pol) or beira_da_agua(pol, q) and any(parede_em(o, q.x + math.sin(math.tau * k / 8) * 0.22, q.y + dy, q.z + math.cos(math.tau * k / 8) * 0.22) for k in range(8) for dy in (0.1, -0.15)): continue
                alto_ = q + Vector((0, 0.9, 0))
                if any(arvore.ray_cast(alto_, Vector((math.sin(math.tau * (k + 0.3) / 8), 0, math.cos(math.tau * (k + 0.3) / 8))), 0.35)[0] for k in range(8)): continue
                chave = (nomes[i], round(q.x / 1.5), round(q.z / 1.5))
                if chave not in furos or furos[chave][0] < h.max(): furos[chave] = (min(float(h.max()), 9.0), q, n)
                break
    juntos = {}
    for (nome, x, z), v in furos.items(): juntos.setdefault(nome, []).append(v)
    for (bl, cor), lista in juntos.items():
        h, q, n = max(lista, key=lambda v: v[0])
        o.vistas.append(('erro_%s_%s' % (bl, cor), tuple(q + n * 3.2 + Vector((0, 0.8, 0))), tuple(q)))
        o.erro('telhado furado por', cor, 'de', bl, 'em %d pontos, o pior em (%.1f %.1f %.1f), passa %.2f m da telha' % (len(lista), *q, h))
    for pol in aguas_feitas:
        a, b, c, d = (*pol, pol[2])[:4]
        dono = {}
        m, w = max(3, round((b - a).length / 0.4)), max(3, round(((d + c) / 2 - (a + b) / 2).length / 0.4))
        for i in range(1, m):
            for j in range(1, w):
                p = a.lerp(b, i / m).lerp(d.lerp(c, i / m), j / w)
                s = sala_em(o, *p)
                if s and s[1] < s[0].y + (s[0].h if not s[0].ceu else 2.1) - 0.05: dono.setdefault(s[0].nome, []).append(p)
        for nome, ps in dono.items():
            if len(ps) > 1: o.erro('telhado aparece dentro de', nome, 'em %d pontos, (%.1f %.1f %.1f)' % (len(ps), *ps[0]))


def confere_vaos(o):
    for c in o.corpos:
        for f in c.furadas:
            x, z, yaw = f['frente']
            m = at(c.x, c.y0, c.z, c.yaw) @ at(x, 0, z, yaw)
            for lado, onde in ((1, 'fora'), (-1, 'dentro')):
                ruins, total, exemplo = 0, 0, None
                for u in np.linspace(-0.44, 0.44, 9):
                    for v in np.linspace(0.06, 0.94, 9):
                        total += 1
                        for d in (0.08, 0.3, 0.6, folga_vao):
                            p = m @ Vector((u * f['w'], f['lo'] + (f['hi'] - f['lo']) * v, lado * (f['t'] / 2 + d)))
                            q = o.cheio(p.x, p.y, p.z)
                            if q is None: continue
                            ruins += 1
                            dado = q[0].tags.get(q[1])
                            exemplo = exemplo or ('escada' if dado and dado[0] == 'degrau' else 'muro' if dado and dado[0] == 'muro' else 'construcao', p)
                            if dado and dado[0] == 'degrau': exemplo = ('escada', exemplo[1])
                            break
                if ruins > (1 if exemplo and exemplo[0] == 'escada' else total * 0.05): o.erro(f['nome'], 'de', c.nome, '(%.1f %.1f %.1f)' % tuple(m @ Vector((0, f['lo'], 0))), 'tapada por', exemplo[0], 'do lado', '%s: %d de %d pontos' % (onde if c.polar or lado > 0 else 'de dentro', ruins, total))
    for c in o.corpos:
        for f in c.furadas:
            x, z, yaw = f['frente']
            m = at(c.x, c.y0, c.z, c.yaw) @ at(x, 0, z, yaw)
            meio = m @ Vector((0, (f['lo'] + f['hi']) / 2, 0))
            for pol in aguas_feitas:
                if any(max(p[i] for p in pol) < meio[i] - 3.5 or min(p[i] for p in pol) > meio[i] + 3.5 for i in range(3)): continue
                n = (pol[1] - pol[0]).cross(pol[2] - pol[0]).normalized()
                tapa = 0
                for u in (-0.4, -0.2, 0, 0.2, 0.4):
                    for v in (0.08, 0.3, 0.5, 0.7, 0.92):
                        for lado in (1, -1):
                            a, b = (m @ Vector((u * f['w'], f['lo'] + (f['hi'] - f['lo']) * v, lado * (f['t'] / 2 + d))) for d in (0.0, 0.8))
                            ha, hb = (a - pol[0]).dot(n), (b - pol[0]).dot(n)
                            if ha * hb < 0 and dentro_de(pol, a.lerp(b, ha / (ha - hb))): tapa += 1
                if tapa > 5: o.erro(f['nome'], 'de', c.nome, '(%.1f %.1f %.1f)' % tuple(m @ Vector((0, f['lo'], 0))), 'tapada por telhado em %d de 25 pontos' % tapa)


def confere_chamas(o):
    pontos = np.array([(0.0, -999.0, 0.0)] + [tuple(v.co) for b in blocos.values() if b.nome.startswith('chama_') for k in b.kits.values() if k.bm.is_valid for v in k.bm.verts])
    for q in list(bpy.context.scene.objects):
        campos = q.name.split(';')
        if q.type != 'EMPTY' or campos[0] not in ('tocha', 'fogo'): continue
        p = flip.inverted() @ q.location
        d = pontos - np.array(tuple(p))
        perto = ((abs(d[:, 0]) < 0.45) & (abs(d[:, 2]) < 0.45) & (d[:, 1] > -0.45) & (d[:, 1] < 0.2)).sum()
        if perto < 8: o.erro('chama sem corpo:', campos[0], '(%.1f %.1f %.1f): use uma peca do acervo (tocha_parede, braseiro, lareira, forja, fogueira)' % tuple(p))
        for y in (0.05, 0.3, 0.55):
            if o.cheio(p.x, p.y + y, p.z):
                o.erro('chama dentro de parede ou piso:', campos[0], '(%.1f %.1f %.1f)' % tuple(p))
                break


def hasteia(o, corpo, x, y, z, yaw, w, h, cor):
    q = o.mundo(corpo, x, y, z)
    giro_ = yaw + (corpo.yaw if corpo else 0)
    m = at(*q, giro_)
    w = w if w > 0.2 else 1.3
    dist = {}
    for i, k in enumerate((0.02, 0.2, 0.4, 0.6, 0.8, 1.0)):
        for u in (-0.5, 0, 0.5):
            frente, tras = m @ Vector((u * w, -h * k, 0.6)), None
            for d in np.arange(-0.6, 1.6, 0.02):
                p = m @ Vector((u * w, -h * k, -d))
                if o.cheio(*p):
                    tras = float(d)
                    break
            dist[i, u] = tras
    topo = [dist[0, u] for u in (-0.5, 0, 0.5)]
    rotulo = 'estandarte (%.1f %.1f %.1f)' % (x, y, z)
    if any(d is None for d in topo) or max(topo) - min(topo) > 0.35:
        o.erro(rotulo, 'sem parede atras da haste')
        return x, z
    sem = sum(d is None for d in dist.values())
    if sem: o.erro(rotulo, 'passa da parede em %d de 18 pontos' % sem)
    perto = min(d for d in dist.values() if d is not None)
    recuo = perto - 0.2
    if max(topo) - recuo > 0.75: o.erro(rotulo, 'longe da parede no alto: %.2f m' % (max(topo) - recuo))
    fora = o.cheio(*(m @ Vector((0, -h * 0.5, -recuo + 0.3))))
    if fora: o.erro(rotulo, 'dentro de construcao')
    n = m @ Vector((0, 0, -recuo))
    b = bloco('hastes')
    with b.frame(n.x, n.y, n.z, giro_):
        k = b.k
        k.tube((-w / 2 - 0.16, 0.0, 0), (w / 2 + 0.16, 0.0, 0), 0.045, None, 6, 'WoodDark')
        for s in (-1, 1):
            k.blob((s * (w / 2 + 0.2), 0.0, 0), 0.075, 'AgedGold', 0)
            fundo = -(dist[0, s * 0.5] - recuo) - 0.03
            k.tijolo(s * w * 0.4 - 0.035, -0.035, fundo, s * w * 0.4 + 0.035, 0.035, 0.05, 'MetalDark')
            k.tijolo(s * w * 0.4 - 0.08, -0.2, fundo, s * w * 0.4 + 0.08, 0.16, fundo + 0.13, 'MetalDark')
    v = (at(corpo.x, corpo.y0, corpo.z, corpo.yaw).inverted() @ n) if corpo else n
    return v.x, v.z


def olha(o):
    t = time.time()
    confere_telhados(o)
    confere_vaos(o)
    confere_chamas(o)
    print('olhar: %.1f s' % (time.time() - t))


arvores = {}


def toca(p, d, alcance):
    perto = None
    for q in blocos.values():
        for tag, k in q.kits.items():
            if tag not in ('k', 'd', 'm') or not k.bm.is_valid or not len(k.bm.faces): continue
            chave = id(k), len(k.bm.faces)
            if arvores.get(k.name, (None,))[0] != chave: arvores[k.name] = chave, BVHTree.FromBMesh(k.bm)
            r = arvores[k.name][1].ray_cast(p, d, alcance)
            if r[0] is not None and (perto is None or r[3] < perto): perto = r[3]
    return perto


def pilar_ate(o, b, x, y, z, lado, cor, alcance=5.0, camada='k'):
    p = b.mat @ Vector((x, y + 0.3, z))
    vaos = [toca(p + Vector((u, 0, v)) * lado * 0.45, Vector((0, 1, 0)), alcance) for u, v in ((-1, -1), (1, -1), (1, 1), (-1, 1), (0, 0))]
    vaos = [q for q in vaos if q is not None]
    if not vaos: return o.erro('PILAR SEM TETO (1): nada acima de (%.1f %.1f %.1f) em %.1f m' % (*p, alcance))
    topo = y + 0.3 + max(vaos) + 0.03
    getattr(b, camada).tijolo(x - lado / 2, y, z - lado / 2, x + lado / 2, topo, z + lado / 2, cor, sem='')
    b.solido(x - lado / 2, y, z - lado / 2, x + lado / 2, topo, z + lado / 2)
    return topo


def estica(o, b, p, q, raio, cor, lados=6, alcance=0.8, camada='k', fundo=0.03):
    p, q = Vector(p), Vector(q)
    m, saida = b.mat, []
    for a, c in ((p, q), (q, p)):
        d = ((m @ a) - (m @ c)).normalized()
        k = toca((m @ a) - d * 0.05, d, alcance)
        if k is None: o.erro('PONTA SEM APOIO (1): nada para prender em (%.1f %.1f %.1f)' % tuple(m @ a))
        saida.append(a + (a - c).normalized() * ((k or 0.05) - 0.05 + fundo))
    getattr(b, camada).tube(saida[0], saida[1], raio, sides=lados, color=cor)
    return saida
