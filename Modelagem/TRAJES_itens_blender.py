import glob, os, sys
import bpy, bmesh
import numpy as np
from ilhado_blender import root, reset, swatch, export

patterned = {'camisa_xadrez', 'camisa_florida', 'blusa_combate', 'calca_combate', 'kilt'}
folder = os.path.join(root, 'Logs/itens')
for path in sorted(glob.glob(os.path.join(folder, '*.npz'))):
    kind, name = os.path.splitext(os.path.basename(path))[0].split('_', 1)
    data = np.load(path)
    reset()
    points, tris, tone, names = data['p'], data['tris'], data['tone'], data['names']
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([(-x, -z, y) for x, y, z in points.tolist()], [], [(a, c, b) for a, b, c in tris.tolist()])
    used = sorted(set(tone.tolist()))
    for i in used: mesh.materials.append(swatch(str(names[i])))
    place = {i: k for k, i in enumerate(used)}
    for polygon, i in zip(mesh.polygons, tone.tolist()): polygon.material_index = place[i]
    work = bmesh.new()
    work.from_mesh(mesh)
    bmesh.ops.remove_doubles(work, verts=work.verts, dist=0.00005)
    bmesh.ops.delete(work, geom=[v for v in work.verts if not v.link_faces], context='VERTS')
    work.to_mesh(mesh)
    work.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    if name in patterned or name == 'poncho':
        merge = obj.modifiers.new('junta', 'DECIMATE')
        merge.decimate_type = 'DISSOLVE'
        merge.angle_limit = 0.6 if kind == 'chao' else 0.06
        merge.delimit = {'MATERIAL'}
    else:
        shrink = obj.modifiers.new('menos', 'DECIMATE')
        shrink.ratio = min(1.0, (2600 if kind == 'chao' else 12000) / max(1, len(mesh.polygons)))
    for polygon in mesh.polygons: polygon.use_smooth = True
    mesh.set_sharp_from_angle(angle=0.87)
    bpy.context.view_layer.update()
    export('CORPO/%s_%s' % (kind, name))
