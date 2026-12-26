from CHEFOES_escultor import *

lobes = 12
profile = [(0.0, 7.0), (0.95, 6.93), (2.05, 6.62), (3.1, 6.02), (3.95, 5.12), (4.5, 4.02), (4.82, 2.9), (5.0, 1.95), (5.22, 1.15), (5.52, 0.5), (5.82, 0.02), (5.98, -0.3)]
lining = [(5.78, -0.34), (5.3, 0.1), (4.85, 0.8), (4.55, 1.7), (4.3, 2.65), (3.95, 3.6), (3.35, 4.5), (2.45, 5.2), (1.3, 5.6), (0.0, 5.72)]
low, high = -0.95, 7.0


def smooth(a, b, x):
    t = min(1, max(0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def line(points, t):
    path = curve([(r, y, 0) for r, y in points], 65)
    x = min(max(t, 0), 1) * 64
    k = min(int(x), 63)
    p = path[k].lerp(path[k + 1], x - k)
    return p.x, p.y


def lobe(theta): return abs(math.sin(theta * lobes / 2))


def skin(theta, s, lift=0.0):
    r, y = line(profile, s)
    puff = 0.015 + 0.13 * smooth(0.1, 0.95, s)
    r *= 1 + puff * (lobe(theta) ** 0.62 - 0.55)
    hang = smooth(0.8, 1.0, s)
    y -= 0.95 * hang * lobe(theta) ** 1.2
    r += 0.1 * hang * lobe(theta)
    p = Vector((math.sin(theta) * r, y, math.cos(theta) * r))
    if lift == 0: return p
    return p + normal(theta, s) * lift


def normal(theta, s):
    e = 0.012
    a, b = skin(theta - e, s), skin(theta + e, s)
    c, d = skin(theta, max(0.02, s - e)), skin(theta, min(1, s + e))
    n = (b - a).cross(d - c)
    if n.length < 1e-9: return Vector((0, 1, 0))
    n.normalize()
    out = skin(theta, s) - Vector((0, 2.2, 0))
    return n if n.dot(out) > 0 else -n


def strip(target, points, normals, half, lift, color, closed=False):
    count = len(points)
    vertices, faces, paint = [], [], []
    for i, p in enumerate(points):
        before = points[i - 1] if i or closed else p
        after = points[(i + 1) % count] if i < count - 1 or closed else p
        tangent = (after - before).normalized()
        n = normals[i]
        side = n.cross(tangent).normalized()
        w = spread(half, i / max(1, count - 1))
        h = spread(lift, i / max(1, count - 1))
        vertices += [p - side * w - n * 0.03, p + n * h, p + side * w - n * 0.03]
    for i in range(count if closed else count - 1):
        a, b = i * 3, (i + 1) % count * 3
        faces += [(a, a + 1, b + 1, b), (a + 1, a + 2, b + 2, b + 1)]
        shade = color(i / max(1, count - 1)) if callable(color) else color
        paint += [shade, shade]
    first = faces[0]
    n = (vertices[first[1]] - vertices[first[0]]).cross(vertices[first[2]] - vertices[first[0]])
    if n.dot(normals[0]) < 0: faces = [f[::-1] for f in faces]
    return target.mesh(vertices, faces, paint, 0)


def trace(target, path, half, lift, color, closed=False):
    return strip(target, [skin(a, s) for a, s in path], [normal(a, s) for a, s in path], half, lift, color, closed)


def veil(target, rows, columns, half, ruffle, colors):
    vertices, faces, paint = [], [], []
    for r in range(rows):
        t = r / (rows - 1)
        for c in range(columns):
            u = -1 + 2 * c / (columns - 1)
            vertices.append(Vector((u * spread(half, t), t, spread(ruffle, t) * abs(u) ** 1.4)))
    for r in range(rows - 1):
        for c in range(columns - 1):
            a, b, d, e = r * columns + c, r * columns + c + 1, (r + 1) * columns + c + 1, (r + 1) * columns + c
            if (r + c) % 2: faces += [(a, b, d), (a, d, e)]
            else: faces += [(a, b, e), (b, d, e)]
            shade = colors((r + 0.5) / (rows - 1), -1 + 2 * (c + 0.5) / (columns - 1), r, c)
            paint += [shade, shade]
    return target.mesh(vertices, faces, paint, 0)


def thread(target, segments, sides, radius, beads, colors, swell=2.3):
    vertices, faces, paint = [], [], []
    for i in range(segments + 1):
        t = i / segments
        r = spread(radius, t) * (swell if beads and i % beads == beads // 2 else 1)
        if i == segments: r = 0.004
        for s in range(sides):
            a = (s + 0.5 * (i % 2)) * 2 * math.pi / sides
            vertices.append(Vector((math.cos(a) * r, t, math.sin(a) * r)))
    for i in range(segments):
        for s in range(sides):
            n = (s + 1) % sides
            a, b, c, d = i * sides + s, i * sides + n, (i + 1) * sides + n, (i + 1) * sides + s
            faces += [(a, d, b), (b, d, c)] if i % 2 else [(a, d, c), (a, c, b)]
            bead = beads and (i % beads == beads // 2 or i % beads == beads // 2 - 1)
            shade = colors(t := (i + 0.5) / segments, bead)
            paint += [shade, shade]
    return target.mesh(vertices, faces, paint, 0)


def along(nodes, t):
    x = min(max(t, 0), 1) * (len(nodes) - 1)
    k = min(int(x), len(nodes) - 2)
    f = x - k
    p0, p1, p2, p3 = nodes[max(0, k - 1)], nodes[k], nodes[k + 1], nodes[min(len(nodes) - 1, k + 2)]
    p = 0.5 * ((2 * p1) + (p2 - p0) * f + (2 * p0 - 5 * p1 + 4 * p2 - p3) * f * f + (3 * p1 - p0 - 3 * p2 + p3) * f ** 3)
    d = 0.5 * ((p2 - p0) + (2 * p0 - 5 * p1 + 4 * p2 - p3) * 2 * f + (3 * p1 - p0 - 3 * p2 + p3) * 3 * f * f)
    return p, d.normalized()


def drape(source, nodes, outward, waves=0.0, twist=0.0, phase=0.0):
    made = Geo()
    placed = []
    for v in source.v:
        p, d = along(nodes, v.y)
        n = (outward - d * outward.dot(d)).normalized()
        b = n.cross(d)
        x, z = v.x, v.z
        if waves:
            z = v.z * math.sin(2 * math.pi * waves * v.y + phase + (0 if v.x > 0 else 2.3))
            q = twist * v.y + phase
            x, z = x * math.cos(q) - z * math.sin(q), x * math.sin(q) + z * math.cos(q)
        placed.append(p + b * x + n * z)
    made.mesh(placed, source.f, list(source.c), list(source.a))
    return made


def squeeze(p, c, shear=Vector()):
    t = min(1, max(0, (high - p.y) / (high - 0.0)))
    wave = smooth(0.05, 1.0, t)
    radial = 1 - 0.31 * c * wave - 0.05 * max(0, c) * wave ** 5
    y = p.y + 0.62 * c * (1 - t) * 0.8 + (0.55 * -min(0, c) * wave ** 3) * 2.2 - 0.25 * max(0, c) * wave
    return Vector((p.x * radial + shear.x * wave * wave, y, p.z * radial + shear.z * wave * wave))


def gel(color, clear, shine, edge=0.95, tint=None):
    name = 'gel_%s_%d_%d' % (color, int(clear * 100), int(shine * 100))
    material = bpy.data.materials.get(name)
    if material: return material
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    material.surface_render_method = 'BLENDED'
    material.use_backface_culling = tint is None
    material.show_transparent_back = tint is not None
    tree = material.node_tree
    tree.nodes.clear()
    out = tree.nodes.new('ShaderNodeOutputMaterial')
    mix = tree.nodes.new('ShaderNodeMixShader')
    clear_ = tree.nodes.new('ShaderNodeBsdfTransparent')
    body = tree.nodes.new('ShaderNodeBsdfPrincipled')
    face = tree.nodes.new('ShaderNodeLayerWeight')
    curve_ = tree.nodes.new('ShaderNodeMapRange')
    value = tuple(linear(c) for c in palette[color]) + (1.0,)
    body.inputs['Base Color'].default_value = value
    body.inputs['Roughness'].default_value = 0.25
    body.inputs['Emission Color'].default_value = value
    body.inputs['Emission Strength'].default_value = shine
    face.inputs['Blend'].default_value = 0.42
    curve_.inputs['To Min'].default_value = clear
    curve_.inputs['To Max'].default_value = edge
    tree.links.new(face.outputs['Facing'], curve_.inputs['Value'])
    tree.links.new(curve_.outputs['Result'], mix.inputs['Fac'])
    tree.links.new(clear_.outputs[0], mix.inputs[1])
    tree.links.new(body.outputs[0], mix.inputs[2])
    tree.links.new(mix.outputs[0], out.inputs['Surface'])
    return material


def linear(value):
    value /= 255.0
    return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4


def shining(color, strength, single=False):
    name = 'luz_%s_%d_%d' % (color, int(strength * 100), single)
    material = bpy.data.materials.get(name)
    if material: return material
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    material.use_backface_culling = single
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    value = tuple(linear(c) for c in palette[color]) + (1.0,)
    shader.inputs['Base Color'].default_value = value
    shader.inputs['Emission Color'].default_value = value
    shader.inputs['Emission Strength'].default_value = strength
    return material


def bare(name, geo, picker):
    mesh = bpy.data.meshes.new(name)
    colors = sorted(set(geo.c))
    mesh.from_pydata([(-p.x, -p.z, p.y) for p in geo.v], [], [tuple(reversed(f)) for f in geo.f])
    for color in colors: mesh.materials.append(picker(color))
    for polygon, color in zip(mesh.polygons, geo.c): polygon.material_index = colors.index(color)
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def studio(name, views, size=(900, 900), dark=True, lamps=(), floor='CavernRockDark', person=(9.5, 0, 6.0), people=()):
    os.makedirs(shots, exist_ok=True)
    scene = bpy.context.scene
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    sky = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    sky.inputs[0].default_value = (0.012, 0.035, 0.05, 1) if dark else (0.36, 0.46, 0.56, 1)
    sky.inputs[1].default_value = 1.0 if dark else 0.75
    made = []
    suns = (((0.35, (52, 0, 40)),) if dark else ((3.2, (52, 0, 40)), (0.8, (60, 0, 220))))
    for energy, rotation in suns:
        data = bpy.data.lights.new('luz', 'SUN')
        data.energy = energy
        if dark: data.color = (0.5, 0.75, 1.0)
        light = bpy.data.objects.new('luz', data)
        light.rotation_euler = [math.radians(a) for a in rotation]
        scene.collection.objects.link(light)
        made.append(light)
    for place_, color, power, radius in lamps:
        data = bpy.data.lights.new('lampada', 'POINT')
        data.energy = power
        data.color = color
        data.shadow_soft_size = radius
        data.use_shadow = False
        light = bpy.data.objects.new('lampada', data)
        light.location = (-place_[0], -place_[2], place_[1])
        scene.collection.objects.link(light)
        made.append(light)
    for spot in [person] + list(people):
        if spot is None: continue
        man = bpy.data.meshes.new('gente')
        bm = bmesh.new()
        for center, box in (((0, 0, 0.45), (0.34, 0.24, 0.9)), ((0, 0, 1.18), (0.5, 0.28, 0.6)), ((0, 0, 1.65), (0.26, 0.26, 0.3))):
            cube = bmesh.ops.create_cube(bm, size=1.0)
            for v in cube['verts']: v.co = Vector((v.co.x * box[0] + center[0], v.co.y * box[1] + center[1], v.co.z * box[2] + center[2]))
        bm.to_mesh(man)
        bm.free()
        man.materials.append(swatch('ClothRed'))
        body = bpy.data.objects.new('gente', man)
        body.location = (-spot[0], -spot[2], spot[1])
        scene.collection.objects.link(body)
        made.append(body)
    if floor:
        ground = bpy.data.meshes.new('chao')
        ground.from_pydata([(-120, -120, 0), (120, -120, 0), (120, 120, 0), (-120, 120, 0)], [], [(0, 1, 2, 3)])
        ground.materials.append(swatch(floor))
        plane = bpy.data.objects.new('chao', ground)
        scene.collection.objects.link(plane)
        made.append(plane)
    data = bpy.data.cameras.new('camera')
    camera = bpy.data.objects.new('camera', data)
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    data.clip_end = 400
    files = []
    for tag, eye, focus, fov in views:
        camera.location = (-eye[0], -eye[2], eye[1])
        way = Vector((-(focus[0] - eye[0]), -(focus[2] - eye[2]), focus[1] - eye[1]))
        camera.rotation_euler = way.to_track_quat('-Z', 'Y').to_euler()
        data.angle = math.radians(fov)
        path = os.path.join(shots, '%s_%s.png' % (name, tag))
        scene.render.filepath = path
        bpy.ops.render.render(write_still=True)
        files.append(path)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
    return files
