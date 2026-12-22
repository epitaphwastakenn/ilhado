import random, sys
import bmesh
from ilhado_blender import *

reset()


def directions(count, rng):
    base = [(1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1)]
    for i in range(count):
        z = 1 - 2 * (i + 0.5) / count
        r = math.sqrt(1 - z * z)
        a = i * 2.399963 + rng.random() * 0.7
        base.append((math.cos(a) * r, math.sin(a) * r, z))
    result = []
    for d in base:
        v = Vector(d) + Vector((rng.uniform(-0.16, 0.16), rng.uniform(-0.16, 0.16), rng.uniform(-0.13, 0.13)))
        result.append(v.normalized())
    return result


def hull(size, cuts, seed, square=0.45, taper=0.0, lean=0.0):
    rng = random.Random(seed)
    mesh = bmesh.new()
    bmesh.ops.create_cube(mesh, size=4.0 * max(size))
    for n in directions(cuts, rng):
        round_reach = math.sqrt(sum((size[i] * n[i]) ** 2 for i in range(3)))
        box_reach = sum(abs(size[i] * n[i]) for i in range(3))
        reach = (round_reach * (1 - square) + box_reach * square) * rng.uniform(0.84, 1.0)
        geometry = mesh.verts[:] + mesh.edges[:] + mesh.faces[:]
        cut = bmesh.ops.bisect_plane(mesh, geom=geometry, plane_co=n * reach, plane_no=n, clear_outer=True)
        edges = [e for e in cut['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
        if edges: bmesh.ops.contextual_create(mesh, geom=edges)
    small = min(size) * 0.2
    bmesh.ops.remove_doubles(mesh, verts=mesh.verts[:], dist=small)
    points = [v.co.copy() for v in mesh.verts]
    mesh.free()
    for p in points:
        t = (p.z / size[2] + 1) * 0.5
        shrink = 1 - taper * t
        p.x = p.x * shrink + lean * t * size[2]
        p.y *= shrink
    mesh = bmesh.new()
    for p in points: mesh.verts.new(p)
    out = bmesh.ops.convex_hull(mesh, input=mesh.verts[:])
    loose = [v for v in mesh.verts if not v.link_faces]
    if loose: bmesh.ops.delete(mesh, geom=loose, context='VERTS')
    bmesh.ops.dissolve_limit(mesh, angle_limit=math.radians(11), verts=mesh.verts[:], edges=mesh.edges[:])
    return mesh


def finish(name, pieces, bevel):
    whole = bmesh.new()
    for mesh, offset, turn in pieces:
        if bevel > 0: bmesh.ops.bevel(mesh, geom=mesh.edges[:], offset=bevel, segments=1, profile=0.6, affect='EDGES', clamp_overlap=True)
        bmesh.ops.recalc_face_normals(mesh, faces=mesh.faces[:])
        data = bpy.data.meshes.new('pedaco')
        matrix = Matrix.Translation(offset) @ Matrix.Rotation(turn, 4, 'Z')
        mesh.transform(matrix)
        mesh.to_mesh(data)
        mesh.free()
        whole.from_mesh(data)
        bpy.data.meshes.remove(data)
    bmesh.ops.triangulate(whole, faces=[f for f in whole.faces if len(f.verts) > 4], quad_method='BEAUTY', ngon_method='BEAUTY')
    data = bpy.data.meshes.new(name)
    for face in whole.faces: face.smooth = bevel > 0
    whole.to_mesh(data)
    whole.free()
    data.materials.append(swatch('RockMid'))
    obj = bpy.data.objects.new(name, data)
    bpy.context.scene.collection.objects.link(obj)
    if bevel <= 0: return obj
    weighted = obj.modifiers.new('normais', 'WEIGHTED_NORMAL')
    weighted.mode = 'FACE_AREA'
    weighted.weight = 100
    weighted.keep_sharp = False
    return obj


O = Vector((0, 0, 0))
made = []
made.append(finish('Bloco1', [(hull((1.0, 0.86, 0.8), 13, 11), O, 0)], 0.055))
made.append(finish('Bloco2', [(hull((1.0, 0.78, 0.62), 12, 23), O, 0), (hull((0.52, 0.46, 0.4), 9, 24), Vector((0.78, 0.35, -0.24)), 0.6)], 0.05))
made.append(finish('Bloco3', [(hull((0.9, 0.95, 0.95), 14, 37), O, 0)], 0.055))
made.append(finish('Bloco4', [(hull((0.95, 0.8, 0.86), 12, 41), O, 0), (hull((0.6, 0.5, 0.36), 9, 43), Vector((-0.72, 0.3, -0.42)), 1.1), (hull((0.42, 0.36, 0.3), 8, 44), Vector((0.62, 0.66, -0.5)), 0.3)], 0.048))
made.append(finish('Laje1', [(hull((1.5, 0.92, 0.36), 11, 51, 0.6), O, 0)], 0.05))
made.append(finish('Laje2', [(hull((1.3, 1.0, 0.3), 11, 63, 0.6), O, 0), (hull((1.0, 0.8, 0.26), 9, 64, 0.6), Vector((0.24, 0.1, 0.42)), 0.35)], 0.045))
made.append(finish('Laje3', [(hull((1.75, 0.78, 0.4), 12, 77, 0.6), O, 0)], 0.05))
made.append(finish('Laje4', [(hull((1.55, 0.9, 0.32), 11, 81, 0.6), O, 0), (hull((0.8, 0.7, 0.3), 9, 82, 0.6), Vector((-0.75, 0.08, -0.4)), 0.5)], 0.045))
made.append(finish('Pilar1', [(hull((0.8, 0.72, 1.55), 12, 91, 0.55, 0.22, 0.04), O, 0)], 0.055))
made.append(finish('Pilar2', [(hull((0.7, 0.8, 1.35), 12, 103, 0.55, 0.3, -0.05), O, 0), (hull((0.5, 0.55, 0.7), 9, 104, 0.5, 0.15), Vector((0.62, 0.25, -0.62)), 0.7)], 0.05))
made.append(finish('Pilar3', [(hull((0.95, 0.7, 1.75), 13, 117, 0.55, 0.26, 0.05), O, 0)], 0.055))
made.append(finish('Lasca1', [(hull((0.62, 0.46, 0.34), 9, 121), O, 0)], 0.035))
made.append(finish('Lasca2', [(hull((0.5, 0.5, 0.46), 9, 133), O, 0)], 0.035))
made.append(finish('Seixo1', [(hull((0.6, 0.48, 0.38), 6, 141), O, 0)], 0))
made.append(finish('Seixo2', [(hull((0.5, 0.52, 0.4), 6, 152), O, 0)], 0))
made.append(finish('Seixo3', [(hull((0.66, 0.42, 0.3), 6, 163), O, 0)], 0))

export('CAVERNAS/rochas')
for i, obj in enumerate(made): obj.location = ((i % 5) * 3.6 - 7.2, (i // 5) * 3.4, 0)
bpy.context.view_layer.update()
preview(os.path.join(root, 'shots/rochas.png'), angles=(20, 200), pitch=24, size=1300)
