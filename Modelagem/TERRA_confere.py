import runpy
from TERRA_kit import *
from collections import Counter
from mathutils.bvhtree import BVHTree


def check(script, skip=()):
    keep, sys.argv = sys.argv, [a for a in sys.argv if a not in ('--foto', '--olho')]
    runpy.run_path(os.path.join(root, 'Modelagem', script), run_name='conferencia')
    sys.argv = keep
    verts, polys, owners = [], [], []
    for o in bpy.context.scene.objects:
        if o.type != 'MESH' or o.name in skip: continue
        first = len(verts)
        verts += [o.matrix_world @ v.co for v in o.data.vertices]
        for p in o.data.polygons:
            polys.append(tuple(first + i for i in p.vertices))
            owners.append((o.name, o.data.materials[p.material_index].name if o.data.materials else '?'))
    if any(n.startswith('Esteira') for n in bpy.data.objects.keys()):
        source = bpy.data.objects['Esteira0']
        for s in (-1.36, 1.36):
            first = len(verts)
            verts += [source.matrix_world @ v.co + P(s, 0, 0) for v in source.data.vertices]
            for p in source.data.polygons:
                polys.append(tuple(first + i for i in p.vertices))
                owners.append(('Esteira', '?'))
    tree = BVHTree.FromPolygons(verts, polys)
    low = Vector(min(v[i] for v in verts) for i in range(3))
    high = Vector(max(v[i] for v in verts) for i in range(3))
    center, reach = (low + high) / 2, (high - low).length / 2
    total, wrong, spots = 0, Counter(), {}
    for yaw in range(0, 360, 30):
        for pitch in (-12, 6, 24, 50, 80):
            a, b = math.radians(yaw), math.radians(pitch)
            view = Vector((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b)))
            side = view.cross(Vector((0, 0, 1))).normalized()
            up = side.cross(view)
            for i in range(-45, 46):
                for j in range(-45, 46):
                    start = center + view * reach * 3 + side * (i / 45 * reach) + up * (j / 45 * reach)
                    hit, normal, index, _ = tree.ray_cast(start, -view, reach * 6)
                    if hit is None: continue
                    total += 1
                    if normal.dot(-view) > 0.02:
                        wrong[owners[index]] += 1
                        spots.setdefault(owners[index], (round(-hit.x, 2), round(hit.z, 2), round(-hit.y, 2)))
    print('CONFERE', script, 'raios', total, 'do avesso', sum(wrong.values()), '%.3f%%' % (100 * sum(wrong.values()) / max(1, total)))
    for key, count in wrong.most_common(8): print('   ', key, count, spots[key])



check('TERRA_apc.py')
check('TERRA_tanque.py', tuple('Esteira%d' % i for i in range(8)))
check('TERRA_misseis.py', ('Cilindro', 'Haste'))
