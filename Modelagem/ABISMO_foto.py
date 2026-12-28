from ABISMO_base import *

forcas = {'TorchGlow': 2.6, 'Fire': 3.0, 'Flash': 2.4, 'Ember': 2.4}


def acende_materiais():
    for tamanho in ('1024', '512'):
        try:
            bpy.context.scene.eevee.shadow_pool_size = tamanho
            break
        except (AttributeError, TypeError): pass
    feitos = {}
    for o in bpy.data.objects:
        if o.type != 'MESH' or o.name.startswith('solido'): continue
        if o.name.startswith(('previa', 'brilho')): o.visible_shadow = False
        for i, slot in enumerate(o.material_slots):
            nome = slot.material.name.split('.')[0]
            tipo = o.name.split(';')[0]
            chave = (nome, 'brilho' if tipo == 'previa' else tipo if tipo in ('brilho', 'vidro', 'cristal') else 'malha')
            if chave not in feitos:
                m = bpy.data.materials.new(nome + '.' + chave[1])
                m.use_nodes = True
                s = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
                cor = tuple(linear(c) for c in palette[nome]) + (1.0,)
                s.inputs['Base Color'].default_value = cor
                s.inputs['Roughness'].default_value = 0.25 if chave[1] == 'cristal' else 0.9
                if chave[1] == 'brilho':
                    s.inputs['Emission Color'].default_value = cor
                    s.inputs['Emission Strength'].default_value = forcas.get(nome, 1.25)
                if chave[1] == 'vidro':
                    s.inputs['Alpha'].default_value = 0.2
                    m.surface_render_method = 'BLENDED'
                m.use_backface_culling = True
                feitos[chave] = m
            slot.material = feitos[chave]


def ambiente(tipo='estudio', nevoa=0.0045):
    scene = bpy.context.scene
    for o in [o for o in scene.objects if o.type == 'LIGHT' and o.name.startswith(('sol', 'cheia'))]: bpy.data.objects.remove(o, do_unlink=True)
    acesas[0] = False
    if tipo == 'estudio': studio((0.42, 0.5, 0.6), 0.75, 2.6, (48, 30))
    elif tipo == 'interior':
        studio((0.1, 0.16, 0.22), 0.55, 0.0001, (40, 200))
        tochas_reais()
    else:
        studio((0.09, 0.2, 0.25), 1.0, 0.9, (38, 205))
        bpy.data.objects['sol'].data.color = (0.45, 0.78, 1.0)
        data = bpy.data.lights.new('cheia', 'SUN')
        data.energy, data.color = 0.35, (0.5, 0.6, 1.0)
        o = bpy.data.objects.new('cheia', data)
        o.rotation_euler = (math.radians(55), 0, math.radians(20))
        scene.collection.objects.link(o)
        world = scene.world
        if nevoa > 0:
            nos = world.node_tree
            saida = next(n for n in nos.nodes if n.type == 'OUTPUT_WORLD')
            vol = nos.nodes.new('ShaderNodeVolumePrincipled')
            vol.inputs['Density'].default_value = nevoa
            vol.inputs['Color'].default_value = (0.3, 0.72, 0.85, 1)
            vol.inputs['Emission Strength'].default_value = nevoa * 1.1
            vol.inputs['Emission Color'].default_value = (0.03, 0.12, 0.16, 1)
            nos.links.new(vol.outputs[0], saida.inputs['Volume'])
            try:
                scene.eevee.volumetric_end = 900
                scene.eevee.volumetric_samples = 48
            except AttributeError: pass
        tochas_reais()


acesas = [False]


def tochas_reais(forca=1.0, limite=44): acesas[0] = True


def lampadas_perto(olho, alvo_, forca=1.0, limite=12):
    scene = bpy.context.scene
    for o in [o for o in scene.objects if o.type == 'LIGHT' and o.name.startswith('lampada')]:
        dados = o.data
        bpy.data.objects.remove(o, do_unlink=True)
        bpy.data.lights.remove(dados)
    if not acesas[0]: return
    a, frente = flip @ Vector(olho), (flip @ Vector(alvo_) - flip @ Vector(olho)).normalized()
    lista = []
    for o in scene.objects:
        if o.type != 'EMPTY': continue
        c = o.name.split(';')
        if c[0] not in ('luz', 'tocha', 'fogo'): continue
        d = o.location - a
        alcance = float(c[3])
        if d.dot(frente) < -alcance: continue
        lista.append((d.length - alcance, o, c, alcance))
    lista.sort(key=lambda q: q[0])
    try: scene.eevee.taa_render_samples = 6
    except AttributeError: pass
    for n, (_, o, c, alcance) in enumerate(lista[:limite]):
        data = bpy.data.lights.new('lampada', 'POINT')
        cor = palette[c[1]] if c[0] == 'luz' else palette['TorchGlow']
        data.color = tuple(linear(q) for q in cor)
        data.energy = 2.9 * alcance * alcance * forca * (float(c[4]) / 2 if c[0] == 'luz' else 1.0)
        data.shadow_soft_size = 0.12
        data.use_shadow = n < 3
        data.use_custom_distance = True
        data.cutoff_distance = alcance * 1.6
        q = bpy.data.objects.new('lampada', data)
        q.location = o.location + Vector((0, 0, 0.35 if c[0] != 'luz' else 0))
        scene.collection.objects.link(q)


def chao_foto(y=0.0, raio=60, cor='CavernRock', buraco=None):
    me = bpy.data.meshes.new('chaofoto')
    bm = bmesh.new()
    n = 60 if buraco else 1
    for i in range(n):
        for j in range(n):
            x0, z0, x1, z1 = (-raio + 2 * raio * q / n for q in (i, j, i + 1, j + 1))
            if buraco and any(buraco(x, z) for x in (x0, x1) for z in (z0, z1)): continue
            bm.faces.new([bm.verts.new(flip @ Vector(p)) for p in ((x0, y, z0), (x0, y, z1), (x1, y, z1), (x1, y, z0))][::-1])
    bm.to_mesh(me)
    bm.free()
    me.materials.append(swatch(cor))
    o = bpy.data.objects.new('chaofoto', me)
    bpy.context.scene.collection.objects.link(o)


def foto(nome, olho, alvo, lente=24, tam=(1100, 620)):
    os.makedirs(os.path.dirname(os.path.join(shots, nome)), exist_ok=True)
    lampadas_perto(olho, alvo)
    photo(nome, olho, alvo, lente, tam)
