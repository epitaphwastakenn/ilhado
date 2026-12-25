import math, os
import bpy
import numpy as np
from mathutils import Matrix, Vector
from ilhado_blender import root
import MASCARA_manequim as M

folder = os.path.join(root, 'shots')
if os.environ.get('ILHADO_PARTES'): M.library = os.environ['ILHADO_PARTES']
library = {}
hair_tones = [(92, 60, 36), (30, 26, 24), (236, 204, 120), (190, 76, 40), (230, 90, 170), (60, 110, 220), (200, 200, 204)]
skin_tones = [(244, 200, 160), (160, 104, 68), (226, 172, 128), (120, 76, 50), (255, 224, 196)]
M.colors.update({2: (72, 46, 32), 5: (72, 46, 32), 51: (60, 40, 30), 67: (28, 24, 26)})


def head(hair=0, rule=0, ears=0, mask=None, glasses=None, beard=0, tone=0, skin=0, face=0, brows=0, eyes=0, mouth=0, shirt=1):
    if not library: library.update(M.load())
    M.hair_tone, M.skin_tone = hair_tones[tone], skin_tones[skin]
    M.beard_tone = M.hair_tone
    M.colors[0] = M.colors[53] = M.skin_tone
    M.colors[1] = tuple(int(c * 0.84) for c in M.skin_tone)
    change = (lambda p: M.morph(p, face)) if face else None
    made = [M.put(library, 'Body', 0, change)]
    gas = mask == 1
    if not gas: made += [M.put(library, 'EyeRight', eyes, change), M.put(library, 'EyeLeft', eyes, change), M.put(library, 'Brows', brows, change)]
    if mask is None: made += [M.put(library, 'Nose', 0, change), M.put(library, 'Mouth', mouth, change)]
    made.append(M.put(library, 'EarsUnderHat' if rule else 'Ears', ears, change))
    if hair and rule < 2: made.append(M.put(library, 'HairUnderHat' if rule else 'Hair', hair, change))
    if beard: made.append(M.put(library, 'Beard', beard, change))
    if mask is not None: made.append(M.put(library, 'Mask', mask, change))
    if glasses is not None and not gas: made.append(M.put(library, 'Glasses', glasses, change))
    if shirt: made.append(M.put(library, 'Shirt', shirt, None, 1.05))
    return [o for o in made if o]


def stage(objects, spots, angles):
    made = []
    for spot, angle in zip(spots, angles):
        for obj in objects:
            copy = bpy.data.objects.new(obj.name, obj.data)
            for m in obj.modifiers:
                twin = copy.modifiers.new(m.name, m.type)
                if m.type == 'WEIGHTED_NORMAL': twin.keep_sharp, twin.weight = True, m.weight
            copy.matrix_world = Matrix.Translation(spot) @ Matrix.Rotation(math.radians(angle), 4, 'Z')
            bpy.context.scene.collection.objects.link(copy)
            made.append(copy)
    return made


def shoot(path, center, wide, size, pitch=8, turn=0, back=(104, 128, 150)):
    scene = bpy.context.scene
    made = []

    def sun(energy, rotation, soft=6):
        data = bpy.data.lights.new('luz', 'SUN')
        data.energy, data.angle = energy, math.radians(soft)
        light = bpy.data.objects.new('luz', data)
        light.rotation_euler = [math.radians(a) for a in rotation]
        scene.collection.objects.link(light)
        made.append(light)

    sun(3.0, (46, 0, -32))
    sun(0.8, (65, 0, 150))
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    ground = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    ground.inputs[0].default_value = (0.40, 0.42, 0.46, 1)
    ground.inputs[1].default_value = 1.0
    data = bpy.data.cameras.new('camera')
    data.type, data.ortho_scale, data.clip_end = 'ORTHO', wide, 100
    camera = bpy.data.objects.new('camera', data)
    scene.collection.objects.link(camera)
    made.append(camera)
    a, b = math.radians(turn - 90), math.radians(pitch)
    direction = Vector((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b)))
    camera.location = Vector(center) + direction * 20
    camera.rotation_euler = (-direction).to_track_quat('-Z', 'Y').to_euler()
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    scene.render.film_transparent = True
    scene.render.filepath = os.path.join(folder, path)
    os.makedirs(os.path.dirname(scene.render.filepath), exist_ok=True)
    bpy.ops.render.render(write_still=True)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
    image = bpy.data.images.load(scene.render.filepath)
    pixels = np.empty(len(image.pixels), dtype=np.float32)
    image.pixels.foreach_get(pixels)
    pixels = pixels.reshape(-1, 4)
    pixels[:, :3] = pixels[:, :3] * pixels[:, 3:] + (1 - pixels[:, 3:]) * np.array(back, dtype=np.float32) / 255
    pixels[:, 3] = 1
    image.pixels.foreach_set(pixels.ravel())
    image.save()
    bpy.data.images.remove(image)
    print('FOTO', scene.render.filepath)


def hide(objects):
    for obj in objects: obj.hide_render = True


def drop(objects):
    for obj in objects: bpy.data.objects.remove(obj, do_unlink=True)


rules = [0, 0, 1, 1, 0, 1, 1, 0, 0, 1, 1]
cast = {1: dict(hair=9, tone=2, skin=0), 2: dict(hair=9, tone=3, skin=4), 3: dict(hair=17, tone=0, skin=1), 4: dict(hair=8, tone=3, skin=2), 5: dict(hair=23, tone=1, skin=3), 6: dict(hair=1, tone=0, skin=0), 7: dict(hair=28, tone=6, skin=4), 8: dict(hair=5, tone=1, skin=3), 9: dict(hair=4, tone=1, skin=2), 10: dict(hair=20, tone=3, skin=0)}


def views(hats):
    for number, hat in hats.items():
        group = head(23, rules[number], tone=1, shirt=0) + [hat]
        copies = stage(group, [(x, 0, 0) for x in (-1.35, -0.45, 0.45, 1.35)], (0, -35, -90, 180))
        hide(group)
        shoot('chapeus_vistas/%02d.png' % number, (0, 0, 1.86), 3.6, (2000, 740), 7)
        drop(copies)


def showcase(hats):
    copies = []
    for number, hat in hats.items():
        group = head(rule=rules[number], shirt=0, **cast[number]) + [hat]
        column, row = (number - 1) % 5, (number - 1) // 5
        copies += stage(group, [((column - 2) * 1.02, 0, -row * 1.36)], [-24])
        hide(group)
    shoot('chapeus_vitrine.png', (0, 0, 1.205), 5.15, (2400, 1290), 6)
    drop(copies)


if __name__ == '__main__':
    import sys
    import COSM_chapeus
    from ilhado_blender import reset
    reset()
    ready = {number: COSM_chapeus.build(number) for number in range(1, 11)}
    if 'vistas' in sys.argv: views(ready)
    showcase(ready)
