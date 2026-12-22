from ilhado_blender import *
import bmesh
from mathutils.bvhtree import BVHTree


def P(x, y, z): return Vector((-x, -z, y))


def U(v): return Vector((-v[0], v[2], -v[1]))


def turn(pitch=0, yaw=0, roll=0):
    return Matrix.Rotation(math.radians(yaw), 3, 'Y') @ Matrix.Rotation(math.radians(pitch), 3, 'X') @ Matrix.Rotation(math.radians(roll), 3, 'Z')


class Part:
    def __init__(self, name, pivot=(0, 0, 0), parent=None):
        self.name, self.pivot, self.parent = name, Vector(pivot), parent
        self.bm, self.colors = bmesh.new(), []

    def slot(self, color):
        if color not in self.colors: self.colors.append(color)
        return self.colors.index(color)

    def absorb(self, bm, colors, angle=34, smooth=True):
        table = [self.slot(c) for c in colors]
        for face in bm.faces:
            face.material_index = table[min(face.material_index, len(table) - 1)]
            face.smooth = smooth
        limit = math.radians(angle)
        for edge in bm.edges:
            if len(edge.link_faces) != 2 or edge.calc_face_angle(0.0) > limit: edge.smooth = False
        mesh = bpy.data.meshes.new('t')
        bm.to_mesh(mesh)
        bm.free()
        self.bm.from_mesh(mesh)
        bpy.data.meshes.remove(mesh)

    def build(self):
        mesh = bpy.data.meshes.new(self.name)
        offset = P(*self.pivot)
        for vertex in self.bm.verts: vertex.co -= offset
        self.bm.to_mesh(mesh)
        self.bm.free()
        for color in self.colors: mesh.materials.append(swatch(color))
        obj = bpy.data.objects.new(self.name, mesh)
        obj.location = offset
        bpy.context.scene.collection.objects.link(obj)
        return obj


def empty(name, at):
    obj = bpy.data.objects.new(name, None)
    obj.location = P(*at)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def closed(bm):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm


def block(part, center, size, color, bevel=0.02, rot=None, seg=1, top=None, shift=(0, 0), smooth=True):
    bm = bmesh.new()
    rot = rot or Matrix.Identity(3)
    corners = []
    for sy in (-1, 1):
        for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
            kx, kz = (top if top and sy > 0 else (1, 1))
            dx, dz = (shift if sy > 0 else (0, 0))
            corners.append(bm.verts.new(P(*(Vector(center) + rot @ Vector((sx * size[0] / 2 * kx + dx, sy * size[1] / 2, sz * size[2] / 2 * kz + dz))))))
    for f in ((0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)): bm.faces.new([corners[i] for i in f])
    if bevel > 0: bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(bevel, min(size) * 0.45), segments=seg, profile=0.5, affect='EDGES')
    part.absorb(closed(bm), [color], smooth=smooth, angle=34 if seg == 1 else 50)


def frames(points):
    points = [Vector(p) for p in points]
    out, normal = [], None
    for i, p in enumerate(points):
        a = points[max(i - 1, 0)]
        b = points[min(i + 1, len(points) - 1)]
        tangent = (b - a).normalized()
        if normal is None:
            guide = Vector((0, 1, 0)) if abs(tangent.y) < 0.9 else Vector((1, 0, 0))
            normal = (guide - tangent * guide.dot(tangent)).normalized()
        else:
            normal = (normal - tangent * normal.dot(tangent)).normalized()
        out.append((p, tangent, normal, tangent.cross(normal)))
    return out


def tube(part, points, radius, color, seg=8, caps=True, flat=1.0):
    bm = bmesh.new()
    rings = []
    track = frames(points)
    for i, (p, tangent, normal, side) in enumerate(track):
        r = radius[i] if isinstance(radius, (list, tuple)) else radius
        rings.append([bm.verts.new(P(*(p + normal * math.cos(2 * math.pi * k / seg) * r + side * math.sin(2 * math.pi * k / seg) * r * flat))) for k in range(seg)])
    for a, b in zip(rings, rings[1:]):
        for k in range(seg): bm.faces.new((a[k], a[(k + 1) % seg], b[(k + 1) % seg], b[k]))
    if caps:
        bm.faces.new(rings[0])
        bm.faces.new(rings[-1])
    part.absorb(closed(bm), [color], angle=50)


def curve(points, steps=6):
    points = [Vector(p) for p in points]
    out = []
    for i in range(len(points) - 1):
        p0, p1, p2, p3 = points[max(i - 1, 0)], points[i], points[i + 1], points[min(i + 2, len(points) - 1)]
        for k in range(steps):
            t = k / steps
            out.append(0.5 * ((2 * p1) + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (3 * p1 - p0 - 3 * p2 + p3) * t ** 3))
    out.append(points[-1])
    return out


def lathe(part, origin, profile, color, axis=(0, 1, 0), seg=12, angle=38, capped=True):
    bm = bmesh.new()
    axis = Vector(axis).normalized()
    guide = Vector((1, 0, 0)) if abs(axis.x) < 0.9 else Vector((0, 0, 1))
    a = (guide - axis * guide.dot(axis)).normalized()
    b = axis.cross(a)
    colors, rings = [], []
    for entry in profile:
        r, h = entry[0], entry[1]
        center = Vector(origin) + axis * h
        if r <= 1e-5: rings.append([bm.verts.new(P(*center))])
        else: rings.append([bm.verts.new(P(*(center + (a * math.cos(2 * math.pi * k / seg) + b * math.sin(2 * math.pi * k / seg)) * r))) for k in range(seg)])
    for i, (low, high) in enumerate(zip(rings, rings[1:])):
        tone = profile[i + 1][2] if len(profile[i + 1]) > 2 else color
        if tone not in colors: colors.append(tone)
        index = colors.index(tone)
        for k in range(seg):
            n = (k + 1) % seg
            if len(low) == 1 and len(high) == 1: continue
            face = bm.faces.new((low[0], high[n], high[k])) if len(low) == 1 else bm.faces.new((low[k], low[n], high[0])) if len(high) == 1 else bm.faces.new((low[k], low[n], high[n], high[k]))
            face.material_index = index
    if capped:
        for ring in (rings[0], rings[-1]):
            if len(ring) > 1: bm.faces.new(ring).material_index = 0
    part.absorb(closed(bm), colors or [color], angle=angle)


def plate(part, outline, thickness, color, frame, bevel=0.01, edge=None):
    bm = bmesh.new()
    low = [bm.verts.new(P(*frame(Vector((x, y, -thickness / 2))))) for x, y in outline]
    high = [bm.verts.new(P(*frame(Vector((x, y, thickness / 2))))) for x, y in outline]
    count = len(outline)
    bm.faces.new(low)
    bm.faces.new(high)
    for i in range(count):
        side = bm.faces.new((low[i], low[(i + 1) % count], high[(i + 1) % count], high[i]))
        if edge: side.material_index = 1
    closed(bm)
    if bevel > 0:
        rim = [e for e in bm.edges if any(len(f.verts) == count for f in e.link_faces)]
        bmesh.ops.bevel(bm, geom=rim, offset=bevel, segments=1, profile=0.5, affect='EDGES')
    part.absorb(closed(bm), [color, edge] if edge else [color])


def wing(part, sections, color, tip=None, seg=6):
    bm = bmesh.new()
    rings = []
    for center, chord, thick, ahead, up in sections:
        center, ahead, up = Vector(center), Vector(ahead).normalized(), Vector(up).normalized()
        ring = []
        shape = [(0.5, 0.0), (0.36, 0.42), (0.1, 0.5), (-0.22, 0.34), (-0.5, 0.05), (-0.5, -0.05), (-0.22, -0.34), (0.1, -0.5), (0.36, -0.42)]
        for along, across in shape: ring.append(bm.verts.new(P(*(center + ahead * along * chord + up * across * thick))))
        rings.append(ring)
    count = len(rings[0])
    for i, (a, b) in enumerate(zip(rings, rings[1:])):
        for k in range(count):
            face = bm.faces.new((a[k], a[(k + 1) % count], b[(k + 1) % count], b[k]))
            if tip and i in tip: face.material_index = 1 + sorted(tip).index(i)
    bm.faces.new(rings[0])
    last = bm.faces.new(rings[-1])
    if tip and (len(rings) - 2) in tip: last.material_index = 1 + sorted(tip).index(len(rings) - 2)
    part.absorb(closed(bm), [color] + ([tip[k] for k in sorted(tip)] if tip else []), angle=40)


def shoot(path, eye, target, fov=70, size=(960, 540), sun=(48, 35)):
    scene = bpy.context.scene
    made = []

    def add(kind, energy, rotation):
        data = bpy.data.lights.new('luz', kind)
        data.energy = energy
        light = bpy.data.objects.new('luz', data)
        light.rotation_euler = rotation
        scene.collection.objects.link(light)
        made.append(light)

    add('SUN', 3.2, (math.radians(sun[0]), 0, math.radians(sun[1])))
    add('SUN', 0.9, (math.radians(65), 0, math.radians(sun[1] + 180)))
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    background.inputs[0].default_value = (0.32, 0.42, 0.52, 1)
    background.inputs[1].default_value = 0.7
    data = bpy.data.cameras.new('camera')
    data.angle = math.radians(fov)
    data.clip_start = 0.02
    data.clip_end = 200
    camera = bpy.data.objects.new('camera', data)
    camera.location = P(*eye)
    camera.rotation_euler = (P(*target) - P(*eye)).to_track_quat('-Z', 'Y').to_euler()
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
