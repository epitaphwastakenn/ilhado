from ABISMO_vila_kit import *


def luzes_cena(forca=1.0, limite=90, perto=None):
    scene = bpy.context.scene
    for o in [o for o in scene.objects if o.name.startswith('lume_vila')]: bpy.data.objects.remove(o, do_unlink=True)
    n = 0
    lista = [o for o in scene.objects if o.type == 'EMPTY' and o.name.split(';')[0] in ('luz', 'tocha')]
    if perto: lista.sort(key=lambda o: (o.location - flip @ Vector(perto)).length)
    for o in lista[:limite]:
        c = o.name.split(';')
        data = bpy.data.lights.new('lume_vila', 'POINT')
        data.color = tuple(linear(q) for q in (palette[c[1]] if c[0] == 'luz' else palette['TorchGlow']))
        alcance = float(c[3])
        data.energy = 4.2 * alcance * alcance * forca * (float(c[4]) / 2 if c[0] == 'luz' else 1.0)
        data.shadow_soft_size = 0.12
        data.use_custom_distance = True
        data.cutoff_distance = alcance * 1.8
        q = bpy.data.objects.new('lume_vila', data)
        q.location = o.location + Vector((0, 0, -0.14 if c[0] == 'luz' else 0.0))
        scene.collection.objects.link(q)
        n += 1


def clima(tipo='dia', nevoa=0.003, perto=None, limite=90, sol=(62, 35)):
    scene = bpy.context.scene
    for o in [o for o in scene.objects if o.type == 'LIGHT' or o.name.startswith('nevoeiro')]: bpy.data.objects.remove(o, do_unlink=True)
    cor, forca, luzsol, cheia = {'dia': ((0.1, 0.22, 0.27), 1.5, 1.1, 0.35), 'noite': ((0.05, 0.1, 0.18), 1.35, 0.42, 0.2), 'dentro': ((0.14, 0.2, 0.26), 0.8, 0.0001, 0.0001), 'claro': ((0.42, 0.5, 0.6), 0.75, 2.6, 0.3)}[tipo]
    studio(cor, forca, luzsol, sol)
    bpy.data.objects['sol'].data.color = (0.55, 0.88, 1.0) if tipo != 'claro' else (1, 1, 1)
    data = bpy.data.lights.new('cheia', 'SUN')
    data.energy, data.color = cheia, (0.6, 0.55, 1.0)
    o = bpy.data.objects.new('cheia', data)
    o.rotation_euler = (math.radians(58), 0, math.radians(sol[1] + 150))
    scene.collection.objects.link(o)
    if tipo in ('dia', 'noite') and nevoa > 0:
        m = bpy.data.materials.new('nevoeiro')
        m.use_nodes = True
        nos = m.node_tree
        nos.nodes.clear()
        saida, vol = nos.nodes.new('ShaderNodeOutputMaterial'), nos.nodes.new('ShaderNodeVolumePrincipled')
        vol.inputs['Density'].default_value = nevoa
        vol.inputs['Color'].default_value = (0.35, 0.75, 0.88, 1)
        vol.inputs['Emission Strength'].default_value = nevoa * (1.0 if tipo == 'dia' else 0.45)
        vol.inputs['Emission Color'].default_value = (0.05, 0.2, 0.26, 1)
        nos.links.new(vol.outputs[0], saida.inputs['Volume'])
        me = bpy.data.meshes.new('nevoeiro')
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1.0)
        bm.to_mesh(me)
        bm.free()
        me.materials.append(m)
        q = bpy.data.objects.new('nevoeiro', me)
        q.scale = (420, 420, 160)
        q.location = (0, 0, 70)
        scene.collection.objects.link(q)
        try:
            scene.eevee.volumetric_end = 420
            scene.eevee.volumetric_samples = 64
        except AttributeError: pass
    if tipo != 'claro': luzes_cena(1.0, limite, perto)


def folha_fotos(nome, vistas, tam=(960, 560)):
    import glob
    for velha in glob.glob(os.path.join(shots, nome + '_[0-9][0-9].png')): os.remove(velha)
    for i, (tipo, olho, alvo, lente) in enumerate(vistas):
        clima(tipo, perto=olho)
        foto('%s_%02d' % (nome, i), olho, alvo, lente, tam)


def junta_fotos(nome, colunas=2, largura=960):
    from subprocess import run
    run(['python', 'sheet.py', os.path.join(shots, nome + '.jpg'), str(colunas), str(largura), os.path.join(shots, nome + '_[0-9][0-9].png')])


gasto = {}


def mede(modulo, nomes=None):
    import inspect as ins
    for nome, f in list(vars(modulo).items()):
        if not ins.isfunction(f) or nome.startswith('_') or nome in ('bloco', 'mede', 'furo', 'V'): continue
        try: params = list(ins.signature(f).parameters)
        except ValueError: continue
        if not params or params[0] != 'b': continue

        def embrulha(f, nome):
            def g(b, *a, **k):
                antes = b.triangulos()
                fora = pilha_mede[-1] if pilha_mede else None
                pilha_mede.append(nome)
                r = f(b, *a, **k)
                pilha_mede.pop()
                ganho = b.triangulos() - antes
                gasto[nome] = gasto.get(nome, 0) + ganho
                if fora: gasto[fora] = gasto.get(fora, 0) - ganho
                return r
            return g
        setattr(modulo, nome, embrulha(f, nome))


pilha_mede = []


def relata(): print('GASTO', sorted(((v, k) for k, v in gasto.items() if v > 60), reverse=True))
