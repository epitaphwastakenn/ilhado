import time
from ABISMO_base import *

celula, minimo, taxa, miudo = 14.0, 300, 0.22, 0.1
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
    fora, corta = [], []
    for g in grupos:
        pts = [v.co for f in g for v in f.verts]
        lados = [max(p[i] for p in pts) - min(p[i] for p in pts) for i in range(3)]
        if max(lados) < miudo: fora += g
        elif sum(len(f.verts) - 2 for f in g) > 28: corta += g
    corta_ = {f.index for f in corta}
    fora_ = {f.index for f in fora}
    inteiros, cortados = [f for f in bm.faces if f.index not in corta_ and f.index not in fora_], [f for f in bm.faces if f.index in corta_]
    saida = [lista(inteiros, cores)]
    if cortados:
        v, fs = lista(cortados, cores)
        me = bpy.data.meshes.new('longe')
        me.from_pydata(v, [], [ids for ids, _, _ in fs])
        for _ in cores: me.materials.append(None)
        for q, (_, cor, liso) in zip(me.polygons, fs): q.material_index, q.use_smooth = cores.index(cor), bool(liso)
        ob = bpy.data.objects.new('longe', me)
        bpy.context.scene.collection.objects.link(ob)
        ob.modifiers.new('DECIMATE', 'DECIMATE').ratio = taxa
        pronta = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
        saida.append(([tuple(q.co) for q in pronta.vertices], [(list(q.vertices), cores[q.material_index], q.use_smooth) for q in pronta.polygons if q.area > 1e-6]))
        bpy.data.objects.remove(ob)
        bpy.data.meshes.remove(me)
    bm.free()
    return saida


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
            f[liso], f.smooth = int(l), bool(l)


def poe_longe(o):
    t, prontos, tira, perto, longe, quantos = time.time(), {}, {}, 0, 0, 0
    pode = parados()
    for nome, mat, faixas, semente, b in postos_:
        k, a, z = next((q for q in faixas if q[0] is b.kits.get('k')), (None, 0, 0))
        if k is None or not pode(b) or not k.bm.is_valid or abs(mat.determinant() - 1) > 0.01: continue
        k.bm.faces.ensure_lookup_table()
        faces = k.bm.faces[a:z]
        n = sum(len(f.verts) - 2 for f in faces)
        if n < minimo: continue
        volta, camada = mat.inverted(), k.bm.faces.layers.int.get('liso')
        onde, verts, dados = {}, [], []
        for f in faces:
            for v in f.verts:
                if v not in onde:
                    onde[v] = len(verts)
                    verts.append(tuple(volta @ v.co))
            dados.append(([onde[v] for v in f.verts], k.slots[f.material_index], f[camada] if camada else f.smooth))
        chave = (nome, semente, n) if semente is not None else None
        if chave is None or chave not in prontos:
            feita = simples(verts, dados)
            if chave: prontos[chave] = feita
        else: feita = prontos[chave]
        p = mat.translation
        lod = bloco('lod_%d_%d' % (round(p.x / celula), round(p.z / celula)))
        despeja(lod.kp, mat, [(verts, dados)])
        despeja(lod.kl, mat, feita)
        tira.setdefault(id(k), (k, []))[1].extend(range(a, z))
        perto, longe, quantos = perto + n, longe + sum(len(ids) - 2 for _, fs in feita for ids, _, _ in fs), quantos + 1
    for k, ids in tira.values():
        k.bm.faces.ensure_lookup_table()
        bmesh.ops.delete(k.bm, geom=[k.bm.faces[i] for i in ids], context='FACES')
    if quantos: print('LONGE: %d props, %d triangulos de perto, %d de longe, %.1f s' % (quantos, perto, longe, time.time() - t))
