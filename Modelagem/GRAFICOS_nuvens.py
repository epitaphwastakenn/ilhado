from ilhado_blender import *
import random

shapes = [
    ('Nuvem1', 5, 1.55, 0.95, 0.78, 15, 620),
    ('Nuvem2', 11, 2.0, 0.85, 0.7, 19, 700),
    ('Nuvem3', 23, 1.2, 0.95, 1.05, 13, 560),
    ('Nuvem4', 37, 2.4, 0.8, 0.55, 21, 720),
    ('Nuvem5', 43, 0.95, 0.75, 0.6, 9, 420),
    ('Nuvem6', 59, 1.7, 1.05, 1.25, 20, 760),
    ('Nuvem7', 71, 1.35, 0.7, 0.5, 11, 460),
]


def ball(center, radius):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3, radius=radius, location=center)
    return bpy.context.object


def puff(name, seed, width, depth, height, count, triangles, offset):
    random.seed(seed)
    pieces = []
    peak = random.uniform(-0.3, 0.3) * width
    for i in range(count):
        along = (i + 0.5) / count * 2 - 1
        x = along * width + random.uniform(-0.1, 0.1)
        dome = max(0.0, 1 - ((x - peak * (1 - abs(along))) / (width * 1.02)) ** 2)
        radius = (0.26 + 0.3 * dome) * random.uniform(0.82, 1.2)
        y = random.uniform(-0.5, 0.5) * depth * (0.35 + 0.65 * dome)
        pieces.append(ball((x, y, radius * 0.45), radius))
        if dome > 0.35: pieces.append(ball((x * 0.86 + random.uniform(-0.14, 0.14), y * 0.55, 0.22 + dome * height * random.uniform(0.45, 1.0)), radius * random.uniform(0.72, 1.02)))
    bpy.ops.object.select_all(action='DESELECT')
    for piece in pieces: piece.select_set(True)
    bpy.context.view_layer.objects.active = pieces[0]
    bpy.ops.object.join()
    cloud = bpy.context.object
    cloud.name = name
    merge = cloud.modifiers.new('Une', 'REMESH')
    merge.mode = 'VOXEL'
    merge.voxel_size = 0.055
    bpy.ops.object.modifier_apply(modifier='Une')
    for vertex in cloud.data.vertices:
        if vertex.co.z < 0.04: vertex.co.z = 0.04 + (vertex.co.z - 0.04) * 0.14
    thin = cloud.modifiers.new('Reduz', 'DECIMATE')
    thin.ratio = min(1.0, triangles / max(1, sum(len(p.vertices) - 2 for p in cloud.data.polygons)))
    bpy.ops.object.modifier_apply(modifier='Reduz')
    mesh = cloud.data
    mesh.materials.clear()
    mesh.materials.append(swatch('White'))
    for polygon in mesh.polygons: polygon.use_smooth = False
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    longest = max(abs(v.co.x) for v in mesh.vertices)
    for vertex in mesh.vertices: vertex.co *= 1.0 / longest
    cloud.location = (offset, 0, 0)
    print(name, len(mesh.polygons))
    return cloud


reset()
clouds = [puff(*shape, i * 2.3) for i, shape in enumerate(shapes)]
bpy.context.view_layer.update()
export('GRAFICOS/nuvens')
preview('shots/nuvens.png', angles=(0, 25), pitch=-6, size=1600)
