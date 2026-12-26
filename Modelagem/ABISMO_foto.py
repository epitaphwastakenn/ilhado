from ABISMO_base import *

forcas = {'TorchGlow': 5.0, 'Fire': 5.0, 'Flash': 4.0, 'Ember': 3.0, 'LumeBlueDeep': 2.2, 'VeilDeep': 2.0}


def acende_materiais():
    feitos = {}
    for o in bpy.data.objects:
        if o.type != 'MESH' or o.name.startswith('solido'): continue
        for i, slot in enumerate(o.material_slots):
            nome = slot.material.name.split('.')[0]
            tipo = o.name.split(';')[0]
            chave = (nome, tipo if tipo in ('brilho', 'vidro', 'cristal') else 'malha')
            if chave not in feitos:
                m = bpy.data.materials.new(nome + '.' + chave[1])
                m.use_nodes = True
                s = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
                cor = tuple(linear(c) for c in palette[nome]) + (1.0,)
                s.inputs['Base Color'].default_value = cor
                s.inputs['Roughness'].default_value = 0.25 if chave[1] == 'cristal' else 0.9
                if chave[1] == 'brilho':
                    s.inputs['Emission Color'].default_value = cor
                    s.inputs['Emission Strength'].default_value = forcas.get(nome, 2.6)
                if chave[1] == 'vidro':
                    s.inputs['Alpha'].default_value = 0.2
                    m.surface_render_method = 'BLENDED'
                m.use_backface_culling = True
                feitos[chave] = m
            slot.material = feitos[chave]


def ambiente(tipo='estudio', nevoa=0.0045):
    scene = bpy.context.scene
    for o in [o for o in scene.objects if o.type == 'LIGHT' and o.name.startswith(('sol', 'cheia'))]: bpy.data.objects.remove(o, do_unlink=True)
    if tipo == 'estudio': studio((0.42, 0.5, 0.6), 0.75, 2.6, (48, 30))
    elif tipo == 'interior':
        studio((0.1, 0.16, 0.22), 0.55, 0.0001, (40, 200))
        tochas_reais()
    else:
        studio((0.025, 0.085, 0.11), 1.0, 0.55, (38, 205))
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


def tochas_reais(forca=1.0, limite=60):
    scene = bpy.context.scene
    n = 0
    for o in list(scene.objects):
        if o.type != 'EMPTY': continue
        c = o.name.split(';')
        if c[0] not in ('luz', 'tocha') or n >= limite: continue
        data = bpy.data.lights.new('lampada', 'POINT')
        cor = palette[c[1]] if c[0] == 'luz' else palette['TorchGlow']
        data.color = tuple(linear(q) for q in cor)
        alcance = float(c[3])
        data.energy = 5.5 * alcance * alcance * forca * (float(c[4]) / 2 if c[0] == 'luz' else 1.0)
        data.shadow_soft_size = 0.15
        data.use_custom_distance = True
        data.cutoff_distance = alcance * 1.6
        q = bpy.data.objects.new('lampada', data)
        q.location = o.location
        scene.collection.objects.link(q)
        n += 1


def chao_foto(y=0.0, raio=60, cor='CavernRock'):
    me = bpy.data.meshes.new('chaofoto')
    bm = bmesh.new()
    vs = [bm.verts.new(flip @ Vector(p)) for p in ((-raio, y, -raio), (-raio, y, raio), (raio, y, raio), (raio, y, -raio))]
    bm.faces.new(vs[::-1])
    bm.to_mesh(me)
    bm.free()
    me.materials.append(swatch(cor))
    o = bpy.data.objects.new('chaofoto', me)
    bpy.context.scene.collection.objects.link(o)


def foto(nome, olho, alvo, lente=24, tam=(1100, 620)):
    os.makedirs(os.path.dirname(os.path.join(shots, nome)), exist_ok=True)
    photo(nome, olho, alvo, lente, tam)
