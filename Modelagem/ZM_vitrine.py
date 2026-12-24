from ZM_molde import *
from ZM_props import *
from ZM_props import soltasDoChao
from ZM_lotes import lotes


def cenario(molde, nome, vistas=((28, 16), (205, 24)), size=(560, 460), fundo=True):
    reset()
    kits = [Kit('malha;x'), Kit('brilho;x'), Kit('vidro;x'), Kit('cristal;x')]
    usar(*kits)
    Kit.solids.clear()
    assenta(molde, 0, 0, 0)
    for kit in kits: kit.bake(34 if kit.name[0] in 'mc' else None)
    for m in bpy.data.materials:
        m.use_backface_culling = True
        if hasattr(m, 'use_backface_culling_shadow'): m.use_backface_culling_shadow = False
    for o in bpy.data.objects:
        if o.name.startswith('brilho'):
            for m in o.data.materials:
                nova = m.copy()
                s = next(n for n in nova.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
                s.inputs['Emission Color'].default_value = s.inputs['Base Color'].default_value
                s.inputs['Emission Strength'].default_value = 2.2
                o.data.materials[o.data.materials.find(m.name)] = nova
        if o.name.startswith('vidro'):
            for m in o.data.materials:
                s = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
                s.inputs['Alpha'].default_value = 0.16
                m.surface_render_method = 'BLENDED'
                s.inputs['Roughness'].default_value = 0.1
    centro = (molde.lo + molde.hi) / 2
    raio = max(0.35, (molde.hi - molde.lo).length / 2)
    if fundo and molde.lo.y > -0.05:
        chao = molde.lo.y
        bm = bmesh.new()
        t = max(4, raio * 5)
        n = math.ceil(t)
        cores = [bpy.data.materials.new('p%d' % i) for i in (0, 1)]
        for c, tom in zip(cores, (0.2, 0.17)):
            s = next(q for q in c.node_tree.nodes if q.type == 'BSDF_PRINCIPLED')
            s.inputs['Base Color'].default_value = (tom, tom * 1.04, tom * 1.06, 1)
            s.inputs['Roughness'].default_value = 1
        for i in range(-n, n):
            for j in range(-n, n):
                f = bm.faces.new([bm.verts.new(flip @ Vector(q)) for q in ((i, chao - 0.001, j), (i + 1, chao - 0.001, j), (i + 1, chao - 0.001, j + 1), (i, chao - 0.001, j + 1))])
                f.material_index = (i + j) % 2
        me = bpy.data.meshes.new('piso')
        bm.to_mesh(me)
        for c in cores: me.materials.append(c)
        bpy.context.scene.collection.objects.link(bpy.data.objects.new('piso', me))
    studio((0.55, 0.6, 0.66), 0.75, 2.6, (48, 28))
    for i, (giro, alto) in enumerate(vistas):
        a, b = math.radians(giro), math.radians(alto)
        lente = 50
        dist = raio * 1.1 / math.tan(math.atan(18 / lente * size[1] / size[0])) * (1 if size[0] > size[1] else 1.2)
        olho = centro + Vector((math.sin(a) * math.cos(b), math.sin(b), math.cos(a) * math.cos(b))) * dist
        photo('%s_%d' % (nome, i), olho, centro, lente, size)


def mostra(lote, so=None, foto=True):
    pasta = os.path.join(shots, lote)
    os.makedirs(pasta, exist_ok=True)
    ruim = 0
    for n, (func, seed, variacao, *vistas) in enumerate(lotes[lote]):
        if so and func.__name__ not in so: continue
        if 'pontos' in inspect.signature(func.desenha).parameters: variacao = dict(variacao, pontos=tuple(tuple(q) for q in variacao['pontos']))
        reset()
        molde = molda(func.__name__, func.desenha, seed, variacao)
        achados = confere(molde, func.__name__ not in soltasDoChao)
        t = molde.hi - molde.lo
        print('%-24s tri %5d  %.2f x %.2f x %.2f  solidos %d %s' % (func.__name__, molde.triangulos, t.x, t.y, t.z, len(molde.solidos), 'OK' if not achados else 'FALHA'))
        for a in achados[:8]: print('      ', a)
        ruim += bool(achados)
        if foto: cenario(molde, '%s/%02d_%s' % (lote, n, func.__name__), *vistas)
    print('LOTE', lote, 'com achados:', ruim)


if __name__ == '__main__':
    a = args()
    mostra(a[0], [q for q in a[1:] if q != 'semfoto'], 'semfoto' not in a)
