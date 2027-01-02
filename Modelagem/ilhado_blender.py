import bpy, math, os, re, struct
import numpy as np
from mathutils import Matrix, Vector

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
glowing = {'Fire', 'Ember', 'Neon', 'Electric', 'Magic', 'LichGlow', 'Flash', 'Xp', 'AlienGlowMid', 'AlienGlowDeep', 'DrillHot', 'DrillCore', 'LumeWhite', 'LumeCyan', 'LumeBlue', 'LumeTeal', 'LumeViolet', 'VeilBlue', 'HollowGlow', 'FungusGlow', 'NadirRed', 'GeodePink', 'TorchGlow', 'BorealGreen', 'BorealPink', 'GhostGlow'}


def load_palette():
    text = open(os.path.join(root, 'Assets/Ilhado/Scripts/Core/Palette.cs'), encoding='utf8').read()
    names = re.findall(r'\b([A-Za-z]\w*)\b', re.search(r'enum Swatch\s*\{(.*?)\}', text, re.S).group(1))
    values = re.findall(r'new Color32\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)', text.split('colors', 1)[1])
    return {name: tuple(int(c) for c in value) for name, value in zip(names, values)}


palette = load_palette()


def linear(value):
    value /= 255.0
    return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4


def swatch(name):
    if name not in palette: raise ValueError('cor inexistente na paleta: ' + name)
    material = bpy.data.materials.get(name)
    if material: return material
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    color = tuple(linear(c) for c in palette[name]) + (1.0,)
    shader.inputs['Base Color'].default_value = color
    shader.inputs['Roughness'].default_value = 0.85
    if name in glowing:
        shader.inputs['Emission Color'].default_value = color
        shader.inputs['Emission Strength'].default_value = 2.0
    material.diffuse_color = color
    return material


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def to_unity(v):
    return (-v[0], v[2], -v[1])


def junta_malha(obj):
    graph = bpy.context.evaluated_depsgraph_get()
    evaluated = obj.evaluated_get(graph)
    mesh = evaluated.to_mesh()
    mesh.calc_loop_triangles()
    pivot = obj.matrix_world.translation.copy()
    place = np.array(Matrix.Translation(-pivot) @ obj.matrix_world)
    turn = np.array(obj.matrix_world.to_3x3().inverted_safe().transposed())
    names = [slot.material.name.split('.')[0] if slot.material else 'White' for slot in evaluated.material_slots] or ['White']
    n, t = len(mesh.vertices), len(mesh.loop_triangles)
    co, corners = np.empty(n * 3, np.float32), np.empty(len(mesh.loops) * 3, np.float32)
    verts, loops, paint = np.empty(t * 3, np.int32), np.empty(t * 3, np.int32), np.empty(t, np.int32)
    mesh.vertices.foreach_get('co', co)
    mesh.corner_normals.foreach_get('vector', corners)
    mesh.loop_triangles.foreach_get('vertices', verts)
    mesh.loop_triangles.foreach_get('loops', loops)
    mesh.loop_triangles.foreach_get('material_index', paint)
    evaluated.to_mesh_clear()
    if obj.matrix_world.determinant() < 0: verts, loops = verts.reshape(-1, 3)[:, ::-1].ravel(), loops.reshape(-1, 3)[:, ::-1].ravel()
    used = sorted({names[i] for i in np.unique(np.minimum(paint, len(names) - 1))})
    color = np.repeat(np.array([used.index(q) if q in used else 0 for q in names], np.int64)[np.minimum(paint, len(names) - 1)], 3)
    normal = corners.reshape(-1, 3)[loops].astype(np.float64) @ turn.T
    normal /= np.maximum(np.linalg.norm(normal, axis=1), 1e-20)[:, None]
    grid = np.rint(normal * 1000).astype(np.int64) + 1024
    key = verts.astype(np.int64) << 32 | grid[:, 0] << 21 | grid[:, 1] << 10
    _, first, back = np.unique(np.column_stack((key, grid[:, 2] << 32 | color)), axis=0, return_index=True, return_inverse=True)
    order = np.argsort(first)
    place_of = np.empty(len(order), np.int32)
    place_of[order] = np.arange(len(order), dtype=np.int32)
    first = first[order]
    point = co.reshape(-1, 3)[verts[first]].astype(np.float64) @ place[:3, :3].T + place[:3, 3]
    rows = np.zeros(len(first), np.dtype([('p', '<f4', 3), ('n', '<f4', 3), ('c', '<i4')]))
    rows['p'] = np.column_stack((-point[:, 0], point[:, 2], -point[:, 1]))
    rows['n'] = np.column_stack((-normal[first, 0], normal[first, 2], -normal[first, 1]))
    rows['c'] = color[first]
    return pivot, used, rows, place_of[back.ravel()].astype('<i4')


def gather(obj, bones):
    graph = bpy.context.evaluated_depsgraph_get()
    evaluated = obj.evaluated_get(graph)
    mesh = evaluated.to_mesh()
    mesh.calc_loop_triangles()
    pivot = obj.matrix_world.translation.copy()
    place = Matrix.Translation(-pivot) @ obj.matrix_world
    turn = obj.matrix_world.to_3x3().inverted_safe().transposed()
    flipped = obj.matrix_world.determinant() < 0
    names = [slot.material.name.split('.')[0] if slot.material else 'White' for slot in evaluated.material_slots] or ['White']
    groups = {group.index: group.name for group in obj.vertex_groups}
    corners = mesh.corner_normals
    points, normals, colors, weights, triangles, seen = [], [], [], [], [], {}
    for triangle in mesh.loop_triangles:
        color = names[min(triangle.material_index, len(names) - 1)]
        order = list(zip(triangle.vertices, triangle.loops))
        if flipped: order.reverse()
        for vertex, loop in order:
            normal = (turn @ corners[loop].vector).normalized()
            key = (vertex, round(normal.x, 3), round(normal.y, 3), round(normal.z, 3), color)
            index = seen.get(key)
            if index is None:
                index = seen[key] = len(points)
                points.append(to_unity(place @ mesh.vertices[vertex].co))
                normals.append(to_unity(normal))
                colors.append(color)
                if bones is not None:
                    pairs = sorted(((g.weight, groups[g.group]) for g in mesh.vertices[vertex].groups if g.weight > 0 and groups.get(g.group) in bones), reverse=True)[:4]
                    total = sum(w for w, _ in pairs) or 1.0
                    weights.append([(bones[name], w / total) for w, name in pairs])
            triangles.append(index)
    evaluated.to_mesh_clear()
    return pivot, points, normals, colors, weights, triangles


def export(name, objects=None):
    objects = [o for o in (objects or bpy.context.scene.objects) if o.type in {'MESH', 'EMPTY'}]
    path = os.path.join(root, 'Assets/Ilhado/Modelos', name + '.bytes')
    os.makedirs(os.path.dirname(path), exist_ok=True)
    out = bytearray(b'ILHM' + struct.pack('<ii', 1, len(objects)))

    def text(value):
        raw = value.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)

    total = 0
    for obj in objects:
        text(obj.name)
        text(obj.parent.name if obj.parent and obj.parent in objects else '')
        if obj.type == 'EMPTY':
            out.extend(struct.pack('<3f', *to_unity(obj.matrix_world.translation)) + struct.pack('<iiii', 0, 0, 0, 0))
            continue
        rig = next((m.object for m in obj.modifiers if m.type == 'ARMATURE' and m.object), None)
        bones = {bone.name: i for i, bone in enumerate(rig.data.bones)} if rig else ({g.name: g.index for g in obj.vertex_groups} if obj.get('pele') else None)
        if bones is None:
            pivot, used, rows, triangles = junta_malha(obj)
            out.extend(struct.pack('<3f', *to_unity(pivot)) + struct.pack('<iiii', len(rows), len(triangles), len(used), 0))
            for color in used: text(color)
            out.extend(rows.tobytes() + triangles.tobytes())
            total += len(triangles) // 3
            continue
        pivot, points, normals, colors, weights, triangles = gather(obj, bones)
        used = sorted(set(colors))
        out.extend(struct.pack('<3f', *to_unity(pivot)) + struct.pack('<iiii', len(points), len(triangles), len(used), len(bones) if bones else 0))
        for color in used: text(color)
        for bone in (sorted(bones, key=bones.get) if bones else []): text(bone)
        for i in range(len(points)): out.extend(struct.pack('<6fi', *points[i], *normals[i], used.index(colors[i])))
        out.extend(struct.pack('<%di' % len(triangles), *triangles))
        if bones:
            for entry in weights:
                entry = entry + [(0, 0.0)] * (4 - len(entry))
                out.extend(struct.pack('<4i4f', *[b for b, _ in entry], *[w for _, w in entry]))
        total += len(triangles) // 3
    open(path, 'wb').write(out)
    from FACES_confere import ensure
    ensure(path, name)
    print('EXPORTADO', name, 'partes', len(objects), 'triangulos', total)


def preview(path, angles=(20, 110, 200, 290), pitch=14, size=520, objects=None, zoom=1.0):
    scene = bpy.context.scene
    meshes = [o for o in (objects or scene.objects) if o.type == 'MESH']
    corners = [o.matrix_world @ Vector(c) for o in meshes for c in o.bound_box]
    low = Vector(min(c[i] for c in corners) for i in range(3))
    high = Vector(max(c[i] for c in corners) for i in range(3))
    center, reach = (low + high) / 2, (high - low).length / 2 * 1.08 / zoom
    made = []

    def add(kind, energy, rotation):
        data = bpy.data.lights.new('luz', kind)
        data.energy = energy
        light = bpy.data.objects.new('luz', data)
        light.rotation_euler = rotation
        scene.collection.objects.link(light)
        made.append(light)

    add('SUN', 3.2, (math.radians(48), 0, math.radians(35)))
    add('SUN', 0.9, (math.radians(65), 0, math.radians(215)))
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    background.inputs[0].default_value = (0.32, 0.42, 0.52, 1)
    background.inputs[1].default_value = 0.7
    data = bpy.data.cameras.new('camera')
    data.type = 'ORTHO'
    data.ortho_scale = reach * 2
    camera = bpy.data.objects.new('camera', data)
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.resolution_x = scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    files = []
    for i, angle in enumerate(angles):
        turn, lift = math.radians(angle - 90), math.radians(pitch)
        direction = Vector((math.cos(turn) * math.cos(lift), math.sin(turn) * math.cos(lift), math.sin(lift)))
        camera.location = center + direction * (reach * 4 + 1)
        camera.rotation_euler = (-direction).to_track_quat('-Z', 'Y').to_euler()
        data.clip_end = reach * 12 + 10
        scene.render.filepath = '%s_%d.png' % (os.path.splitext(path)[0], i)
        bpy.ops.render.render(write_still=True)
        files.append(scene.render.filepath)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
    print('FOTOS', *files)
