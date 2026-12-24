from TOUPEIRA_cena import *

if __name__ == '__main__':
    reset()
    tones[:] = ['BasaltDark', 'Basalt', 'BasaltLight']
    objects = build()
    table = {obj.name: obj for obj in objects}
    heads = {'Fornalha', 'Miolo', 'RodaFora', 'Petala'}
    for obj in objects:
        obj.data.transform(Matrix.Scale(grow, 4))
        obj.hide_render = True
    out = float((flags('sai') or ['1.6'])[0])
    tip = 4.86 * grow
    for obj in objects:
        obj.data.transform(Matrix.Scale(1 / grow, 4))
        heat_up(obj, obj.name in heads, 1)
    copies = assemble(table, 0, None, 14)
    for copy in copies: copy.matrix_world = Matrix.Translation(P(0, 0, out - tip)) @ Matrix.Scale(grow, 4) @ copy.matrix_world
    rocks = [p.build() for p in rim()] + [tunnel().build()]
    for obj in rocks:
        for i, slot in enumerate(obj.data.materials):
            if slot.name.startswith('DrillHot'):
                slot.node_tree.nodes['Principled BSDF' if 'Principled BSDF' in slot.node_tree.nodes else 0].inputs['Emission Strength'].default_value = 1.2
    rng = random.Random(6)
    bm = bmesh.new()
    rows = []
    for j in range(8):
        r = 2.02 + j * 0.8
        rows.append([bm.verts.new(P(*polar(360 * i / 36, r * (1 + (rng.uniform(-0.05, 0.05) if j == 0 else 0)), rng.uniform(-0.12, 0.12) + 0.05 * j))) for i in range(36)])
    for a, b in zip(rows, rows[1:]):
        for i in range(36): bm.faces.new((a[i], a[(i + 1) % 36], b[(i + 1) % 36], b[i]))
    mesh = bpy.data.meshes.new('parede')
    bm.to_mesh(mesh)
    mesh.materials.append(swatch('Basalt'))
    wall = bpy.data.objects.new('parede', mesh)
    bpy.context.scene.collection.objects.link(wall)
    floor = Part('chao')
    block(floor, (0, -2.4, 6), (16, 1, 14), 'Cinder', 0)
    floor.build()
    lights = [(420, (0, 0, out + 0.9), (0, 0, 0), (1, 0.42, 0.13)), (120, (1.5, 2.4, 9), (0, 0, 0), (0.75, 0.82, 1.0))]
    name = (flags('nome') or ['rombo'])[0]
    studio(os.path.join(shots, name + '_m.png'), (2.2, -0.2, 8.4), (0, 0, 0.6), 60, (1000, 720), True, lights)
    studio(os.path.join(shots, name + '_n.png'), (4.6, 0.6, 4.6), (0, 0, 0.6), 66, (1000, 720), True, lights)
