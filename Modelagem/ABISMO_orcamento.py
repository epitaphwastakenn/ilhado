from ABISMO_kit import *

perto = {'d': 72.0, 'm': 46.0, 'sala': 20.0}


def celulas():
    fechadas = {o.name.split(';')[1] for o in bpy.data.objects if o.name.startswith('area;') and not o.name.split(';')[1].endswith('*')}
    lista = {}
    for b in blocos.values():
        for tag, k in b.kits.items():
            if tag == 'pv' or not len(k.bm.faces): continue
            alcance = (perto['sala'] if b.nome in fechadas else perto['m']) if tag[0] == 'm' else perto['d'] if tag == 'd' else 1e9
            xs, zs = [v.co.x for v in k.bm.verts], [v.co.z for v in k.bm.verts]
            corta = max(max(xs) - min(xs), max(zs) - min(zs)) > 34
            for f in k.bm.faces:
                c = f.calc_center_median()
                chave = (b.nome, tag, round(c.x / 20), round(c.z / 20)) if corta else (b.nome, tag, 0, 0)
                q = lista.setdefault(chave, [0, [1e9] * 3, [-1e9] * 3, alcance])
                q[0] += len(f.verts) - 2
                for v in f.verts:
                    for i in range(3): q[1][i], q[2][i] = min(q[1][i], v.co[i]), max(q[2][i], v.co[i])
    return lista


def conta_de(lista, olho, alvo=None, meio=52.0):
    total, blocos_, por = 0, 0, {}
    rumo = Vector(alvo) - Vector(olho) if alvo else None
    if rumo: rumo.normalize()
    for (nome, tag, _, _), (n, lo, hi, alcance) in lista.items():
        d = Vector([max(lo[i] - olho[i], 0, olho[i] - hi[i]) for i in range(3)]).length
        if d > alcance: continue
        if rumo and d > 0:
            cantos = [Vector((x, y, z)) - Vector(olho) for x in (lo[0], hi[0]) for y in (lo[1], hi[1]) for z in (lo[2], hi[2])]
            if all(c.normalized().dot(rumo) < math.cos(math.radians(meio)) for c in cantos if c.length > 0): continue
        total += n
        blocos_ += 1
        por[tag] = por.get(tag, 0) + n
    return total, blocos_, por


def mostra(vistas):
    lista = celulas()
    print('CELULAS', len(lista), 'TRIANGULOS', sum(q[0] for q in lista.values()))
    linhas = []
    for nome, (olho, alvo, lente) in vistas.items():
        n, m, por = conta_de(lista, olho, alvo, math.degrees(math.atan(18 / 16)) + 6)
        linhas.append((n, m, nome, conta_de(lista, olho)[0], por))
    for n, m, nome, volta, por in sorted(linhas, reverse=True)[:14]: print('%7d na tela %4d blocos, %7d em volta  %s %s' % (n, m, volta, nome, por))
    grandes = sorted(((q[0], c) for c, q in lista.items()), reverse=True)[:12]
    for n, c in grandes: print('  %6d %s' % (n, c))
