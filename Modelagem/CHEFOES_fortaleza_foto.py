from CHEFOES_escultor import *
from ilhado_blender import glowing as lights

shoulder, shin, spreadOut, stance = 5.7, 8.75, 4.2, 4.9
hips = {0: (-4.9, 3.7, -52), 1: (4.9, 3.7, 52), 2: (-4.9, -5.4, -128), 3: (4.9, -5.4, 128)}
hipY = 4.9
twins = {}
chains = []
folder = os.path.join(shots, 'fortaleza')


def way(yaw): return Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))


def copyOf(b, source, name):
    made = []
    for key, (obj, part) in list(b.objects.items()):
        base = key.split('_')[0]
        if base != source: continue
        twin = bpy.data.objects.new('foto_' + name + key[len(source):], obj.data)
        bpy.context.scene.collection.objects.link(twin)
        b.objects[name + key[len(source):]] = (twin, b.parts[name])
        made.append(twin)
    return made


def prepare(b):
    if twins.get('ok'): return
    twins['ok'] = True
    for p in range(6): copyOf(b, 'Tambor0%d' % p, 'Tambor1%d' % p)
    for source, name in (('BalistaE', 'BalistaD'), ('ArmaE', 'ArmaD'), ('ViroteE', 'ViroteD')): copyOf(b, source, name)
    for i in (1, 2):
        for source in ('Sentinela', 'Braco', 'Elmo'): copyOf(b, source + '0', '%s%d' % (source, i))
    obj = b.objects['Elo'][0]
    for i in range(18):
        twin = bpy.data.objects.new('foto_elo%d' % i, obj.data)
        bpy.context.scene.collection.objects.link(twin)
        chains.append(twin)


def arrange(b, lift=0.0, pitch=0.0, roll=0.0, yaw=0.0, shift=(0, 0, 0), feet=None, extra=None, hide=(), bridge=0.0, grate=0.0, lids=0.0, heart=(0, 0, 0), apart=None, reach=None):
    prepare(b)
    extra = dict(extra or {})
    extra['Ponte'] = turn((-90 + bridge, 0, 0)) if 'Ponte' not in extra else extra['Ponte']
    extra['Grade'] = Matrix.Translation((0, grate, 0))
    for side in 'ED':
        for tag, q in (('a', 1), ('b', -1)): extra['Folha' + side + tag] = turn((0, -q * 118 * (1 - lids), 0))
        extra['Cenho' + side] = turn((0, 0, (-8 if side == 'E' else 8) * -lids))
    extra['Coracao'] = Matrix.Translation(vec(heart))
    centre = Vector((0, 0, -0.3))
    body = Matrix.Translation(vec(shift) + Vector((0, lift, 0)) + centre) @ turn((pitch, yaw, roll)) @ Matrix.Translation(-centre)
    world = {}
    feet = feet or {}
    for part in b.parts.values():
        name = part.name
        if name == 'Corpo': matrix = body
        elif name.startswith('Arco') or name.startswith('Torre'):
            i = int(name[-1])
            x, z, angle = hips[i]
            out = way(angle)
            hip = body @ Vector((x, hipY, z))
            foot = vec(feet.get(i, Vector((x, 0, z)) + out * (reach or (stance if lift > 2 else spreadOut))))
            d = foot - hip
            dist = min(d.length, shoulder + shin - 0.05)
            d.normalize()
            a = (shoulder ** 2 - shin ** 2 + dist ** 2) / (2 * dist)
            h = math.sqrt(max(0.0, shoulder ** 2 - a * a))
            pole = out + Vector((0, 0.8, 0))
            pole = (pole - d * pole.dot(d)).normalized()
            knee = hip + d * a + pole * h
            if name.startswith('Arco'): matrix = Matrix.Translation(hip) @ aim(knee - hip)
            else:
                top = (knee - (hip + d * dist)).normalized()
                front = (out - top * top.dot(out)).normalized()
                side = top.cross(front)
                matrix = Matrix.Translation(knee) @ Matrix((side, top, front)).transposed().to_4x4()
        else:
            base = world[part.parent] if part.parent else Matrix.Identity(4)
            matrix = base @ Matrix.Translation(part.offset()) @ (part.rest if isinstance(part.rest, Matrix) else turn(part.rest))
        if name in extra: matrix = matrix @ extra[name]
        if apart and name in apart: matrix = apart[name]
        world[name] = matrix
    broken = bool(extra.get('fase2'))
    for key, (obj, part) in b.objects.items():
        name = key.split('_')[0]
        obj.matrix_world = flip @ world[name] @ back
        obj.hide_render = part.prop or name in hide or name == ('Chapeu' if broken else 'Cratera')
    used = 0
    for s in (-1, 1):
        hole = world['Corpo'] @ Vector((s * 2.25, 7.3, 6.3))
        end = world['Ponte'] @ Vector((s * 1.95, 0.32, 6.45))
        d = hole - end
        count = int(d.length / 1.2) + 1
        for i in range(count):
            if used >= len(chains): break
            chains[used].matrix_world = flip @ Matrix.Translation(end + d.normalized() * 1.2 * i) @ aim(d) @ back
            chains[used].hide_render = False
            used += 1
    for obj in chains[used:]: obj.hide_render = True
    bpy.context.view_layer.update()
    return world


def shoot(b, name, eye, target, fov=50, size=(1280, 720), dark=False, person=None, ground='CavernRock', mist=True, glowing=2.0):
    os.makedirs(folder, exist_ok=True)
    scene = bpy.context.scene
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    sky = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    sky.inputs[0].default_value = (0.035, 0.11, 0.15, 1) if dark else (0.36, 0.46, 0.56, 1)
    sky.inputs[1].default_value = 1.0 if dark else 0.75
    for material in bpy.data.materials:
        if material.name in palette and material.use_nodes:
            shader = next((n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'), None)
            if shader and material.name in lights: shader.inputs['Emission Strength'].default_value = glowing if dark else 1.4
    made = []
    suns = ((1.15, (38, 0, 150), (0.45, 0.72, 1.0)), (0.5, (66, 0, 20), (0.55, 0.95, 0.95))) if dark else ((3.4, (52, 0, 40), (1, 1, 1)), (0.8, (60, 0, 220), (1, 1, 1)))
    for energy, rotation, color in suns:
        data = bpy.data.lights.new('luz', 'SUN')
        data.energy = energy
        data.color = color
        data.angle = 0.02
        light = bpy.data.objects.new('luz', data)
        light.rotation_euler = [math.radians(a) for a in rotation]
        scene.collection.objects.link(light)
        made.append(light)
    plane = bpy.data.meshes.new('chao')
    plane.from_pydata([(-220, -220, 0), (220, -220, 0), (220, 220, 0), (-220, 220, 0)], [], [(0, 1, 2, 3)])
    plane.materials.append(swatch(ground))
    floor = bpy.data.objects.new('chao', plane)
    scene.collection.objects.link(floor)
    made.append(floor)
    for spot in (person or ()):
        man = bpy.data.meshes.new('gente')
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1.0)
        for v in bm.verts: v.co = Vector((v.co.x * 0.5, v.co.y * 0.32, (v.co.z + 0.5) * 1.8))
        bm.to_mesh(man)
        bm.free()
        man.materials.append(swatch('ClothOrange'))
        body = bpy.data.objects.new('gente', man)
        body.location = (-spot[0], -spot[2], spot[1])
        scene.collection.objects.link(body)
        made.append(body)
    data = bpy.data.cameras.new('camera')
    data.lens_unit = 'FOV'
    data.angle = math.radians(fov)
    data.clip_end = 900
    camera = bpy.data.objects.new('camera', data)
    scene.collection.objects.link(camera)
    made.append(camera)
    p, q = Vector((-eye[0], -eye[2], eye[1])), Vector((-target[0], -target[2], target[1]))
    camera.location = p
    camera.rotation_euler = (q - p).to_track_quat('-Z', 'Y').to_euler()
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    path = os.path.join(folder, name + '.png')
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
    print('FOTO', path)
    return path


def around(yaw, distance, height): return (math.sin(math.radians(yaw)) * distance, height, math.cos(math.radians(yaw)) * distance)


def album(b, mode):
    up = 6.2
    if mode in ('tudo', 'dorme'):
        arrange(b, 0.0, lids=1.0)
        for i, a in enumerate((18, 110, 200, 300)): shoot(b, 'dorme_%d' % i, around(a, 46, 10), (0, 7, 0), 42, person=(around(a - 14, 20, 0),))
        shoot(b, 'dorme_escuro', around(28, 36, 2.4), (0, 7, 0), 52, dark=True, person=(around(20, 20, 0),), glowing=0.0)
    if mode in ('tudo', 'pe', 'frente'):
        arrange(b, up, bridge=128, grate=2.0)
        for i, a in enumerate((0, 35, 90, 180, 300)): shoot(b, 'pe_%d' % i, around(a, 58, 13), (0, 11, 0), 42, person=(around(a - 12, 24, 0),))
        shoot(b, 'pe_jogador', around(12, 26, 1.7), (0, 12, 0), 74, person=(around(4, 16, 0),))
    if mode in ('tudo', 'escuro'):
        arrange(b, up, bridge=128, grate=2.0)
        shoot(b, 'escuro_frente', around(8, 50, 5), (0, 11.5, 0), 46, dark=True, person=(around(2, 28, 0),))
        shoot(b, 'escuro_lado', around(70, 50, 7), (0, 11, 0), 46, dark=True, person=(around(62, 28, 0),))
        shoot(b, 'escuro_jogador', around(-14, 25, 1.7), (0, 12.5, 0), 76, dark=True, person=(around(-24, 16, 0),))
    if mode in ('tudo', 'rosto'):
        arrange(b, up, bridge=118, grate=2.2)
        shoot(b, 'rosto', (7, 12, 29), (0, 12, 4), 36)
        shoot(b, 'rosto_escuro', (-5, 6, 27), (0, 11.4, 4), 42, dark=True)
    if mode in ('tudo', 'ponte'):
        arrange(b, 1.6, 8, bridge=109, grate=2.9)
        shoot(b, 'ponte', (13, 7, 28), (0, 6, 5), 48, person=((0.3, 0.6, 12.5), (0.2, 2.6, 8)))
        shoot(b, 'ponte_jogador', (1.5, 1.7, 18), (0, 5.2, 4), 74, dark=True)
        shoot(b, 'ponte_lado', (34, 8, 5), (0, 7, 3), 46, person=((0.3, 0.6, 12.5),))
    if mode in ('tudo', 'patio'):
        arrange(b, up, bridge=20, grate=0.0)
        shoot(b, 'patio', (1.6, up + 2.9, 2.6), (-2.2, up + 3.6, -3.4), 82, person=((-3.1, up + 2.3, 1.2),))
        shoot(b, 'patio_cima', (6, up + 19, 12), (0, up + 4, -2), 46, person=((-3.1, up + 2.3, 1.2), (0.3, up + 6.9, -1.8), (2.6, up + 9.05, -3.4), (-4.6, up + 4.75, -1)))
        shoot(b, 'sino', (3.1, up + 10.6, -2.9), (0, up + 11.6, -4.5), 70)
        shoot(b, 'sino_fora', (9, up + 14, 8), (0, up + 11.5, -4.5), 40)
    if mode in ('tudo', 'fase2'):
        doors = {'PortaE': turn((0, -105, 0)), 'PortaD': turn((0, 105, 0)), 'fase2': Matrix.Identity(4)}
        arrange(b, up - 1.0, 4, bridge=128, grate=2.9, heart=(0, 0.2, 6.6), extra=doors)
        shoot(b, 'fase2', around(10, 36, 3), (0, 10, 0), 54, dark=True, person=(around(4, 22, 0),), glowing=2.6)
