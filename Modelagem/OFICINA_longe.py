import time
from ABISMO_base import *

celula, minimo, cheia, taxas, miudo = 18.0, 300, 1800, (0.2, 0.35, 0.6), 0.1
proprios = ('lente', 'tela', 'giro')


def parados():
    presos = {o.name.split(';')[1] for o in bpy.context.scene.objects if o.type == 'EMPTY' and o.name.startswith(('gira;', 'casca;', 'roda;'))}
    return lambda b: b.nome not in presos and not b.nome.startswith(('chama_',) + proprios)


def monta(partes):
    bm = bmesh.new()
    cores = list(dict.fromkeys(cor for _, faces in partes for _, cor, _ in faces))
    for verts, faces in partes:
        vs = [bm.verts.new(v) for v in verts]
        for ids, cor, liso in faces:
            f = bm.faces.new([vs[i] for i in ids])
            f.material_index, f.smooth = cores.index(cor), bool(liso)
    return bm, cores


def simples(verts, faces):
    bm, cores = monta([(verts, faces)])
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0004)
    bm.faces.index_update()
    visto, grupos = set(), []
    for f in bm.faces:
        if f.index in visto: continue
        fila, grupo = [f], []
        visto.add(f.index)
        while fila:
            q = fila.pop()
            grupo.append(q)
            for e in q.edges:
                for g in e.link_faces:
                    if g.index in visto: continue
                    visto.add(g.index)
                    fila.append(g)
        grupos.append(grupo)
    inteiros, saida = [], []
    for g in grupos:
        lados = medidas([v.co for f in g for v in f.verts])
        if max(lados) < miudo: continue
        if sum(len(f.verts) - 2 for f in g) <= 28: inteiros += g
        else: saida.append(encolhe(*lista(g, cores), cores, lados, sum(f.calc_area() for f in g)))
    saida.append(lista(inteiros, cores))
    bm.free()
    return saida


def medidas(pts): return [max(p[i] for p in pts) - min(p[i] for p in pts) for i in range(3)]


def encolhe(verts, faces, cores, lados, area):
    me = bpy.data.meshes.new('longe')
    me.from_pydata(verts, [], [ids for ids, _, _ in faces])
    for _ in cores: me.materials.append(None)
    for q, (_, cor, liso) in zip(me.polygons, faces): q.material_index, q.use_smooth = cores.index(cor), bool(liso)
    ob = bpy.data.objects.new('longe', me)
    bpy.context.scene.collection.objects.link(ob)
    corte = ob.modifiers.new('DECIMATE', 'DECIMATE')
    feita = verts, faces
    for taxa in taxas:
        corte.ratio = taxa
        dono = ob.evaluated_get(bpy.context.evaluated_depsgraph_get())
        pronta = dono.to_mesh()
        boas = [q for q in pronta.polygons if q.area > 1e-6]
        usados = [pronta.vertices[v].co for q in boas for v in q.vertices]
        serve = usados and sum(q.area for q in boas) > area * 0.82 and all(b > a * 0.93 - 0.02 for a, b in zip(lados, medidas(usados)))
        if serve: feita = [tuple(q.co) for q in pronta.vertices], [(list(q.vertices), cores[q.material_index], q.use_smooth) for q in boas]
        dono.to_mesh_clear()
        if serve: break
    bpy.data.objects.remove(ob)
    bpy.data.meshes.remove(me)
    return feita


def lista(faces, cores):
    onde, verts, saida = {}, [], []
    for f in faces:
        for v in f.verts:
            if v not in onde:
                onde[v] = len(verts)
                verts.append(tuple(v.co))
        saida.append(([onde[v] for v in f.verts], cores[f.material_index], f.smooth))
    return verts, saida


def despeja(kit, mat, partes):
    liso = kit.bm.faces.layers.int.get('liso') or kit.bm.faces.layers.int.new('liso')
    for verts, faces in partes:
        vs = [kit.bm.verts.new(mat @ Vector(v)) for v in verts]
        for ids, cor, l in faces:
            try: f = kit.bm.faces.new([vs[i] for i in ids])
            except ValueError: f = kit.bm.faces.new([kit.bm.verts.new(vs[i].co) for i in ids])
            f.material_index = kit.slot(cor)
            f[liso], f.smooth = int(l) & 1, bool(l & 1)


def candidatos():
    pode, celulas = parados(), {}
    for nome, mat, faixas, semente, b in postos_:
        k, a, z = next((q for q in faixas if q[0] is b.kits.get('k')), (None, 0, 0))
        if k is None or not pode(b) or not k.bm.is_valid or abs(mat.determinant() - 1) > 0.01: continue
        k.bm.faces.ensure_lookup_table()
        n = sum(len(f.verts) - 2 for f in k.bm.faces[a:z])
        if n < minimo: continue
        p = mat.translation
        celulas.setdefault((round(p.x / celula), round(p.z / celula)), []).append((nome, mat, k, a, z, semente, n))
    return {c: q for c, q in celulas.items() if sum(v[-1] for v in q) >= cheia}


def poe_longe(o):
    t, prontos, tira, perto, longe, quantos = time.time(), {}, {}, 0, 0, 0
    for celula_, (nome, mat, k, a, z, semente, n) in [(c, v) for c, q in candidatos().items() for v in q]:
        k.bm.faces.ensure_lookup_table()
        faces = k.bm.faces[a:z]
        volta, camada = mat.inverted(), k.bm.faces.layers.int.get('liso')
        onde, verts, dados = {}, [], []
        for f in faces:
            for v in f.verts:
                if v not in onde:
                    onde[v] = len(verts)
                    verts.append(tuple(volta @ v.co))
            dados.append(([onde[v] for v in f.verts], k.slots[f.material_index], f[camada] & 1 if camada else f.smooth))
        chave = (nome, semente, n) if semente is not None else None
        if chave is None or chave not in prontos:
            feita = simples(verts, dados)
            if chave: prontos[chave] = feita
        else: feita = prontos[chave]
        lod = bloco('lod_%d_%d' % celula_)
        despeja(lod.kp, mat, [(verts, dados)])
        despeja(lod.kl, mat, feita)
        tira.setdefault(id(k), (k, []))[1].extend(range(a, z))
        perto, longe, quantos = perto + n, longe + sum(len(ids) - 2 for _, fs in feita for ids, _, _ in fs), quantos + 1
    for k, ids in tira.values():
        k.bm.faces.ensure_lookup_table()
        bmesh.ops.delete(k.bm, geom=[k.bm.faces[i] for i in ids], context='FACES')
    if quantos: print('LONGE: %d props, %d triangulos de perto, %d de longe, %.1f s' % (quantos, perto, longe, time.time() - t))
