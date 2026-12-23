from ilhado_blender import *
import bmesh


def arc(center, radius, start, end, steps):
    return [(center[0] + math.cos(math.radians(start + (end - start) * i / steps)) * radius, center[1] + math.sin(math.radians(start + (end - start) * i / steps)) * radius) for i in range(steps + 1)]


def stroke(bm, path, width, depth, y, slot):
    rows = []
    for i, (x, z) in enumerate(path):
        a = path[max(0, i - 1)]
        b = path[min(len(path) - 1, i + 1)]
        dx, dz = b[0] - a[0], b[1] - a[1]
        size = math.hypot(dx, dz)
        nx, nz = -dz / size, dx / size
        half = width[i] * 0.5
        rows.append([bm.verts.new((x + nx * half * s, y + d * depth * 0.5, z + nz * half * s)) for s, d in ((1, -1), (-1, -1), (-1, 1), (1, 1))])
    faces = []
    for a, b in zip(rows, rows[1:]):
        for k in range(4): faces.append(bm.faces.new((a[k], a[(k + 1) % 4], b[(k + 1) % 4], b[k])))
    faces.append(bm.faces.new(rows[0]))
    faces.append(bm.faces.new(rows[-1][::-1]))
    for face in faces: face.material_index = slot


def dot(bm, center, radius, depth, y, slot, sides=8):
    ring = [(center[0] + math.cos(math.tau * (i + 0.5) / sides) * radius, center[1] + math.sin(math.tau * (i + 0.5) / sides) * radius) for i in range(sides)]
    front = [bm.verts.new((x, y - depth * 0.5, z)) for x, z in ring]
    back = [bm.verts.new((x, y + depth * 0.5, z)) for x, z in ring]
    faces = [bm.faces.new(front), bm.faces.new(back[::-1])]
    for i in range(sides): faces.append(bm.faces.new((front[i], back[i], back[(i + 1) % sides], front[(i + 1) % sides])))
    for face in faces: face.material_index = slot


def sign(name, color, shape):
    objects = []
    for layer, grow, depth in ((color, 0.0, 0.1), ('EyeBlack', 0.05, 0.055)):
        bm = bmesh.new()
        shape(bm, grow, depth)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        mesh = bpy.data.meshes.new(name + layer)
        bm.to_mesh(mesh)
        bm.free()
        mesh.materials.append(swatch(layer))
        obj = bpy.data.objects.new(name + layer, mesh)
        bpy.context.scene.collection.objects.link(obj)
        bevel = obj.modifiers.new('Quina', 'BEVEL')
        bevel.width = 0.014 if grow == 0 else 0.006
        bevel.segments = 2
        bevel.limit_method = 'ANGLE'
        bevel.angle_limit = math.radians(50)
        objects.append(obj)
    bpy.ops.object.select_all(action='DESELECT')
    for obj in objects: obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    bpy.ops.object.convert(target='MESH')
    bpy.ops.object.join()
    objects[0].name = name
    return objects[0]


def question(bm, grow, depth):
    path = arc((0, 0.4), 0.115, 172, -42, 11) + [(0.012, 0.235), (0.0, 0.165)]
    if grow:
        path[0] = (path[0][0] - 0.004, path[0][1] - grow * 0.5)
        path[-1] = (path[-1][0], path[-1][1] - grow * 0.5)
    stroke(bm, path, [0.082 + grow] * len(path), depth, 0, 0)
    dot(bm, (0.0, 0.062), 0.052 + grow * 0.5, depth, 0, 0)


def alarm(bm, grow, depth):
    extra = grow * 0.5
    stroke(bm, [(0, 0.54 + extra), (0, 0.17 - extra)], [0.125 + grow, 0.07 + grow], depth, 0, 0)
    dot(bm, (0.0, 0.062), 0.056 + extra, depth, 0, 0)


reset()
first = sign('Duvida', 'Gold', question)
second = sign('Alarme', 'Red', alarm)
export('POLICIA/sinais')
first.location.x = -0.3
second.location.x = 0.3
preview(os.path.join(root, 'shots/sinais.png'))
