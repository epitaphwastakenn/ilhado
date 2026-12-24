from TOUPEIRA_pedras import *


def ember(v):
    c = [x * min(1, v / 0.12) for x in (0.16, 0.014, 0.002)]
    for a, w, k in ((0.12, 0.2, (1.1, 0.15, 0.012)), (0.32, 0.24, (2.9, 0.78, 0.08)), (0.56, 0.24, (5, 2.3, 0.45)), (0.8, 0.3, (8.5, 6, 2.8))):
        t = max(0, min(1, (v - a) / w))
        c = [x + (y - x) * t for x, y in zip(c, k)]
    return c


def mask_of(name, part, u, head):
    reach = math.hypot(u.x, u.y)
    near = max(0, 1 - reach / 1.6)
    tip = max(0, min(1, u.z / 1.1)) if part == 'Petala' else 0
    warm = 0 if not head else 0.05 + 0.25 * tip * tip if part == 'Petala' else 0.015 + 0.16 * near * near
    if name == 'DrillCore': return 1 if part == 'Miolo' else 0.82
    if name == 'DrillHot': return 0.74 - 0.34 * max(0, min(1, (reach - 0.6) / 0.64)) if part == 'Fornalha' else 0.6 if part == 'Petala' and tip < 0.98 else 0.5
    return {'DrillWorn': warm + 0.09 if head else 0, 'DrillSteel': warm, 'DrillSteelDark': warm, 'DrillIron': warm * 0.6}.get(name, 0)


def lit_material(name):
    base = palette[name]
    material = bpy.data.materials.new(name + '_q')
    material.use_nodes = True
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Base Color'].default_value = tuple(linear(c) * (0.3 if name in ('DrillHot', 'DrillCore') else 1) for c in base) + (1,)
    shader.inputs['Roughness'].default_value = 0.6
    shader.inputs['Metallic'].default_value = 0.4 if 'Steel' in name or 'Worn' in name or 'Iron' in name else 0
    node = material.node_tree.nodes.new('ShaderNodeVertexColor')
    node.layer_name = 'calor'
    material.node_tree.links.new(node.outputs['Color'], shader.inputs['Emission Color'])
    shader.inputs['Emission Strength'].default_value = 1
    return material


def heat_up(obj, head, heat):
    names = [m.name.split('.')[0] for m in obj.data.materials]
    layer = obj.data.color_attributes.new('calor', 'FLOAT_COLOR', 'CORNER')
    for polygon in obj.data.polygons:
        name = names[polygon.material_index]
        for loop in polygon.loop_indices:
            if name in ('Flash', 'Red', 'Fire'): color = [linear(c) * 9 for c in palette[name]]
            else:
                m = mask_of(name, obj.name, U(obj.data.vertices[obj.data.loops[loop].vertex_index].co), head)
                color = ember(m * heat * (1.15 if m > 0.8 else 1)) if m > 0 else (0, 0, 0)
            layer.data[loop].color = tuple(color) + (1,)
    for i, name in enumerate(names): obj.data.materials[i] = bpy.data.materials.get(name + '_q') or lit_material(name)


if __name__ == '__main__':
    reset()
    objects = build()
    table = {obj.name: obj for obj in objects}
    heads = {'Fornalha', 'Miolo', 'RodaFora', 'Petala'}
    for obj in objects:
        obj.hide_render = True
        heat_up(obj, obj.name in heads, float((flags('calor') or ['1'])[0]))
    opened = float((flags('abre') or ['0'])[0])
    assemble(table, opened, {1: (52, 45, -4), -1: (112, 45, 10)}, 14)
    rng = random.Random(3)
    bm = bmesh.new()
    rings = []
    for j in range(26):
        z = -9 + j * 0.95
        wide = 2.9 + 0.5 * math.sin(j * 0.7) + (0 if z > 1 else 0)
        ring = []
        for i in range(20):
            a = 2 * math.pi * i / 20
            x, y = math.sin(a) * wide, math.cos(a) * 2.7
            y = max(-1.62 + rng.uniform(-0.08, 0.08), y + 0.6)
            ring.append(bm.verts.new(P(x + rng.uniform(-0.25, 0.25), y + (rng.uniform(-0.25, 0.25) if y > -1.4 else 0), z)))
        rings.append(ring)
    for a, b in zip(rings, rings[1:]):
        for i in range(20): bm.faces.new((a[i], a[(i + 1) % 20], b[(i + 1) % 20], b[i]))
    mesh = bpy.data.meshes.new('caverna')
    bm.to_mesh(mesh)
    mesh.materials.append(swatch('Basalt'))
    bpy.context.scene.collection.objects.link(bpy.data.objects.new('caverna', mesh))
    scene = bpy.context.scene
    scene.view_settings.exposure = 0
    name = (flags('nome') or ['cena'])[0]
    lights = [(300, (0, 0, 4.92), (0, 0, 0), (1, 0.42, 0.13)), (60, (0, 1.9, 4.6), (0, 0, 0), (1, 0.9, 0.7)), (40, (0.5, 1.5, 12), (0, 0, 0), (0.7, 0.8, 1.0))]
    studio(os.path.join(shots, name + '_a.png'), (0.9, -0.15, 11.4), (0, 0.1, 3), 62, (1100, 700), True, lights)
    studio(os.path.join(shots, name + '_b.png'), (2.1, 0.3, 8.2), (0, -0.1, 2.6), 78, (1100, 700), True, lights)
