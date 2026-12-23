import sys
chosen = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
sys.argv = ['x', '--', 'nenhum']
import os
exec(compile(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'DECOR_moveis.py'), encoding='utf8').read(), os.path.join(os.path.dirname(os.path.abspath(__file__)), 'DECOR_moveis.py'), 'exec'))
from mathutils.bvhtree import BVHTree
from mathutils import geometry

reach = 0.004
together = {'Fechada': 'Aberta', 'Aberta': 'Fechada', 'Vidro': 'Apagado', 'Apagado': 'Vidro'}


def islands(objects):
    result = []
    for obj in objects:
        bm = bmesh.new()
        bm.from_mesh(obj.data)
        bm.transform(obj.matrix_world)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.00001)
        seen = set()
        for start in bm.faces:
            if start in seen: continue
            stack, group = [start], []
            seen.add(start)
            while stack:
                face = stack.pop()
                group.append(face)
                for edge in face.edges:
                    for other in edge.link_faces:
                        if other not in seen:
                            seen.add(other)
                            stack.append(other)
            index, points, faces = {}, [], []
            for face in group:
                corners = []
                for v in face.verts:
                    if v not in index:
                        index[v] = len(points)
                        points.append(v.co.copy())
                    corners.append(index[v])
                faces.append(corners)
            names = [slot.material.name for slot in obj.material_slots]
            result.append((obj.name, points, faces, [names[f.material_index] for f in group], [f.normal.copy() for f in group]))
        bm.free()
    return result


def box(points): return [min(p[i] for p in points) for i in range(3)], [max(p[i] for p in points) for i in range(3)]


def inside(tree, point):
    count, origin = 0, point.copy()
    direction = Vector((0.137, 0.291, 0.947)).normalized()
    for _ in range(40):
        hit, _, _, distance = tree.ray_cast(origin, direction)
        if hit is None: break
        count += 1
        origin = hit + direction * 0.00005
    return count % 2 == 1


def floating(parts):
    trees = [BVHTree.FromPolygons(p, f) for _, p, f, _, _ in parts]
    boxes = [box(p) for _, p, _, _, _ in parts]

    def touches(a, b):
        for i in range(3):
            if boxes[a][0][i] > boxes[b][1][i] + reach or boxes[b][0][i] > boxes[a][1][i] + reach: return False
        if trees[a].overlap(trees[b]): return True
        for one, two in ((a, b), (b, a)):
            step = max(1, len(parts[one][1]) // 60)
            for p in parts[one][1][::step]:
                if trees[two].find_nearest(p, reach)[0] is not None: return True
            if inside(trees[two], parts[one][1][0]): return True
        return False

    grounded = {0}
    order = max(range(len(parts)), key=lambda i: len(parts[i][1]))
    grounded, stack = {order}, [order]
    while stack:
        a = stack.pop()
        for b in range(len(parts)):
            if b not in grounded and touches(a, b):
                grounded.add(b)
                stack.append(b)
    return [i for i in range(len(parts)) if i not in grounded]


def fighting(parts):
    planes = {}
    for k, (name, points, faces, colors, normals) in enumerate(parts):
        for f, corners in enumerate(faces):
            n = normals[f]
            if n.length < 0.5: continue
            d = n.dot(points[corners[0]])
            planes.setdefault((round(n.x, 2), round(n.y, 2), round(n.z, 2), round(d, 3)), []).append((k, f, d))
    found = []
    for (nx, ny, nz, _), group in planes.items():
        if len(group) < 2 or len(group) > 400: continue
        n = Vector((nx, ny, nz)).normalized()
        u = n.orthogonal().normalized()
        v = n.cross(u)
        flat = [([Vector((parts[k][1][i].dot(u), parts[k][1][i].dot(v))) for i in parts[k][2][f]], k, f, d) for k, f, d in group]
        for i in range(len(flat)):
            for j in range(i + 1, len(flat)):
                a, ka, fa, da = flat[i]
                b, kb, fb, db = flat[j]
                if ka == kb or abs(da - db) > 0.0004 or parts[ka][3][fa] == parts[kb][3][fb]: continue
                if together.get(parts[ka][0]) == parts[kb][0]: continue
                if parts[ka][0].startswith('Tela') and parts[kb][0].startswith('Tela') and parts[ka][0] != parts[kb][0]: continue
                if len(a) < 3 or len(b) < 3: continue
                area = 0.0
                ma, mb = sum(a, Vector((0, 0))) / len(a), sum(b, Vector((0, 0))) / len(b)
                hits = sum(1 for p in [ma] + [ma.lerp(q, 0.8) for q in a] if all((b[(m + 1) % len(b)] - b[m]).cross(p - b[m]) * s > 1e-7 for m in range(len(b)) for s in [1 if sum(b[t].cross(b[(t + 1) % len(b)]) for t in range(len(b))) > 0 else -1]))
                hits += sum(1 for p in [mb] + [mb.lerp(q, 0.8) for q in b] if all((a[(m + 1) % len(a)] - a[m]).cross(p - a[m]) * s > 1e-7 for m in range(len(a)) for s in [1 if sum(a[t].cross(a[(t + 1) % len(a)]) for t in range(len(a))) > 0 else -1]))
                if hits:
                    spot = n * da + u * ma.x + v * ma.y
                    found.append((parts[ka][0], parts[ka][3][fa], parts[kb][0], parts[kb][3][fb], tuple(round(c, 3) for c in spot), tuple(round(c, 1) for c in n)))
    return found


for key, build in models.items():
    if chosen and key not in chosen: continue
    reset()
    build()
    bpy.context.view_layer.update()
    whole = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    parts = islands(whole)
    loose = floating([p for p in parts if p[0] not in ('Conteudo', 'Chamas')])
    listed = [p for p in parts if p[0] not in ('Conteudo', 'Chamas')]
    clash = fighting(parts)
    print('CONFERE %s ilhas %d soltas %d coplanares %d' % (key, len(parts), len(loose), len(clash)))
    for i in loose[:12]:
        low, high = box(listed[i][1])
        print('   SOLTA', listed[i][0], listed[i][3][0], [round((a + b) / 2, 3) for a, b in zip(low, high)])
    shown = set()
    for item in clash:
        tag = item[:4] + (item[5],)
        if tag in shown: continue
        shown.add(tag)
        if len(shown) <= 10: print('   COPLANAR', *item)
