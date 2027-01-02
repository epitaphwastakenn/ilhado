from ilhado_blender import *
import bmesh
from mathutils import Euler, Quaternion

flip = Matrix(((-1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))


def spin(x=0, y=0, z=0):
    return Matrix.Rotation(math.radians(y), 4, 'Y') @ Matrix.Rotation(math.radians(x), 4, 'X') @ Matrix.Rotation(math.radians(z), 4, 'Z')


def spline(points, steps):
    points = [Vector(p) for p in points]
    ends = [points[0] * 2 - points[1]] + points + [points[-1] * 2 - points[-2]]
    out = []
    for i in range(len(points) - 1):
        a, b, c, d = ends[i:i + 4]
        for k in range(steps):
            t = k / steps
            out.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return out + [points[-1]]


def ramp(values, count):
    out = []
    for i in range(count):
        t = i / (count - 1) * (len(values) - 1)
        k = min(int(t), len(values) - 2)
        out.append(values[k] + (values[k + 1] - values[k]) * (t - k))
    return out


class Peca:
    def __init__(self, name, pivot=(0, 0, 0), smooth=32):
        self.name, self.pivot, self.smooth = name, Vector(pivot), smooth
        self.bm = bmesh.new()
        self.colors = []
        self.at = Matrix.Identity(4)

    def color(self, name):
        if name not in self.colors: self.colors.append(name)
        return self.colors.index(name)

    def under(self, matrix):
        class Hold:
            def __enter__(hold):
                hold.old = self.at.copy()
                self.at = self.at @ matrix

            def __exit__(hold, *args):
                self.at = hold.old
        return Hold()

    def merge(self, other, recalc=True):
        if recalc: bmesh.ops.recalc_face_normals(other, faces=other.faces)
        lost = self.at.determinant() < 0
        made = {}
        for v in other.verts: made[v] = self.bm.verts.new(self.at @ v.co)
        for f in other.faces:
            loop = [made[v] for v in f.verts]
            if lost: loop.reverse()
            try:
                face = self.bm.faces.new(loop)
            except ValueError:
                continue
            face.material_index = f.material_index
            face.smooth = True
        other.free()

    def block(self, color, center, size, bevel=2, turn=(0, 0, 0), taper=(1, 1), segments=1):
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1)
        for v in bm.verts:
            k = v.co.z + 0.5
            v.co.x *= size[0] * (1 + (taper[0] - 1) * k)
            v.co.y *= size[1] * (1 + (taper[1] - 1) * k)
            v.co.z *= size[2]
        if bevel > 0: bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(bevel, min(size) * 0.45), segments=segments, affect='EDGES', profile=0.5)
        place = Matrix.Translation(Vector(center)) @ spin(*turn)
        bmesh.ops.transform(bm, matrix=place, verts=bm.verts)
        index = self.color(color)
        for f in bm.faces: f.material_index = index
        self.merge(bm)

    def plate(self, color, points, half, bevel=2, x=0, edge=None, axis='x'):
        bm = bmesh.new()
        left = [bm.verts.new((-half, y, z)) for z, y in points]
        right = [bm.verts.new((half, y, z)) for z, y in points]
        sides = [bm.faces.new(left), bm.faces.new(list(reversed(right)))]
        count = len(points)
        for i in range(count):
            j = (i + 1) % count
            bm.faces.new((left[i], left[j], right[j], right[i]))
        index = self.color(color)
        trim = self.color(edge) if edge else index
        for f in bm.faces: f.material_index = index
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        if bevel > 0:
            rim = [e for e in bm.edges if abs(e.verts[0].co.x - e.verts[1].co.x) < 1e-4]
            made = bmesh.ops.bevel(bm, geom=rim, offset=min(bevel, half * 0.8), segments=1, affect='EDGES', profile=0.5)
            for f in made['faces']: f.material_index = trim
        turn = {'x': Matrix.Identity(4), 'y': spin(0, 0, 90)}[axis]
        bmesh.ops.transform(bm, matrix=Matrix.Translation((x, 0, 0)) @ turn, verts=bm.verts)
        self.merge(bm)

    def mirror(self, draw):
        for side in (-1, 1): draw(side)

    def lathe(self, profile, center=(0, 0), sides=16, turn=0, along=None, arc=None):
        bm = bmesh.new()
        rings = []
        for z, radius, _ in profile:
            if radius < 0.01:
                rings.append([bm.verts.new((0, 0, z))])
                continue
            rings.append([bm.verts.new((math.cos(math.tau * (i + 0.5) / sides + turn) * radius, math.sin(math.tau * (i + 0.5) / sides + turn) * radius, z)) for i in range(sides)])
        for k in range(1, len(rings)):
            a, b, index = rings[k - 1], rings[k], self.color(profile[k][2])
            for i in range(sides):
                j = (i + 1) % sides
                if len(a) == 1 and len(b) == 1: continue
                if len(a) == 1: face = bm.faces.new((a[0], b[j], b[i]))
                elif len(b) == 1: face = bm.faces.new((a[i], a[j], b[0]))
                else: face = bm.faces.new((a[i], a[j], b[j], b[i]))
                face.material_index = index
        place = Matrix.Translation((center[0], center[1], 0))
        if along: place = Matrix.Translation(Vector(along[0])) @ Vector((0, 0, 1)).rotation_difference(Vector(along[1]) - Vector(along[0])).to_matrix().to_4x4()
        bmesh.ops.transform(bm, matrix=place, verts=bm.verts)
        self.merge(bm, recalc=len(rings[0]) == 1 and len(rings[-1]) == 1 or profile[0][:2] == profile[-1][:2])

    def rod(self, color, a, b, radius, sides=12, tip=None, bevel=1.2):
        length = (Vector(b) - Vector(a)).length
        end = radius if tip is None else tip
        cut = min(bevel, radius * 0.5, length * 0.3)
        self.lathe([(0, 0, color), (0, radius - cut, color), (cut, radius, color), (length - cut, end, color), (length, max(0.02, end - cut), color), (length, 0, color)], sides=sides, along=(a, b))

    def ring(self, color, center, axis, outer, inner, depth, sides=20, bevel=1.5):
        a = Vector(center) - Vector(axis).normalized() * depth / 2
        b = Vector(center) + Vector(axis).normalized() * depth / 2
        self.lathe([(0, inner, color), (0, outer - bevel, color), (bevel, outer, color), (depth - bevel, outer, color), (depth, outer - bevel, color), (depth, inner, color), (0, inner, color)], sides=sides, along=(a, b))

    def sweep(self, color, path, radii, sides=8, flat=1.0, up=(0, 1, 0), twist=0, tint=None):
        path = [Vector(p) for p in path]
        if not hasattr(radii, '__len__'): radii = [radii] * len(path)
        if len(radii) != len(path): radii = ramp(radii, len(path))
        bm = bmesh.new()
        normal = Vector(up)
        rings = []
        for i, p in enumerate(path):
            ahead = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
            normal = (normal - ahead * normal.dot(ahead)).normalized()
            side = ahead.cross(normal)
            angle = math.radians(twist) * i / (len(path) - 1)
            rings.append([bm.verts.new(p + (side * math.cos(math.tau * k / sides + angle) + normal * (math.sin(math.tau * k / sides + angle) * flat)) * max(0.05, radii[i])) for k in range(sides)])
        index = self.color(color)
        for i in range(1, len(rings)):
            for k in range(sides):
                face = bm.faces.new((rings[i - 1][k], rings[i - 1][(k + 1) % sides], rings[i][(k + 1) % sides], rings[i][k]))
                face.material_index = self.color(tint(i, k)) if tint else index
        for ring in (rings[0], rings[-1]):
            face = bm.faces.new(ring)
            face.material_index = index
        self.merge(bm)

    def loft(self, color, sections, cut=6, edge=None):
        bm = bmesh.new()
        trim, index = self.color(edge or color), self.color(color)
        last = None
        for z, low, high, half in sections:
            k = min(cut, half * 0.85, (high - low) * 0.45)
            ring = [bm.verts.new(p) for p in ((k - half, low, z), (half - k, low, z), (half, low + k, z), (half, high - k, z), (half - k, high, z), (k - half, high, z), (-half, high - k, z), (-half, low + k, z))]
            if last:
                for i in range(8):
                    face = bm.faces.new((last[i], last[(i + 1) % 8], ring[(i + 1) % 8], ring[i]))
                    face.material_index = trim if i in (3, 5) else index
            else:
                bm.faces.new(ring).material_index = index
            last = ring
        bm.faces.new(last).material_index = index
        self.merge(bm)

    def gem(self, colors, center, radius, up, down, sides=6, waist=0.0, turn=0, squash=1.0):
        bm = bmesh.new()
        top, bottom = bm.verts.new((0, 0, up)), bm.verts.new((0, 0, -down))
        belts = []
        for z, r in ((waist, radius), (-waist, radius)) if waist > 0 else ((0, radius),):
            belts.append([bm.verts.new((math.cos(math.tau * i / sides + turn) * r, math.sin(math.tau * i / sides + turn) * r * squash, z)) for i in range(sides)])
        for i in range(sides):
            j = (i + 1) % sides
            bm.faces.new((belts[0][i], belts[0][j], top)).material_index = self.color(colors[i % len(colors)])
            bm.faces.new((belts[-1][j], belts[-1][i], bottom)).material_index = self.color(colors[(i + 1) % len(colors)])
            if waist > 0: bm.faces.new((belts[1][i], belts[1][j], belts[0][j], belts[0][i])).material_index = self.color(colors[(i + 2) % len(colors)])
        bmesh.ops.transform(bm, matrix=Matrix.Translation(Vector(center)), verts=bm.verts)
        self.merge(bm)

    def finish(self):
        mesh = bpy.data.meshes.new(self.name)
        bmesh.ops.transform(self.bm, matrix=flip @ Matrix.Diagonal((0.001, 0.001, 0.001, 1)) @ Matrix.Translation(-self.pivot), verts=self.bm.verts)
        bmesh.ops.reverse_faces(self.bm, faces=self.bm.faces)
        self.bm.to_mesh(mesh)
        self.bm.free()
        for name in self.colors: mesh.materials.append(swatch(name))
        mesh.set_sharp_from_angle(angle=math.radians(self.smooth))
        obj = bpy.data.objects.new(self.name, mesh)
        obj.location = flip @ (self.pivot * 0.001)
        bpy.context.scene.collection.objects.link(obj)
        bpy.context.view_layer.update()
        print('PECA', self.name, len(mesh.loop_triangles) or len(mesh.polygons), 'faces')
        return obj


def light(kind, energy, rotation, color=(1, 1, 1), location=(0, 0, 0)):
    data = bpy.data.lights.new('luz', kind)
    data.energy = energy
    data.color = color
    obj = bpy.data.objects.new('luz', data)
    obj.rotation_euler = rotation
    obj.location = location
    bpy.context.scene.collection.objects.link(obj)
    return obj


def studio(size=(960, 540), sky=(0.36, 0.43, 0.5), power=0.75):
    scene = bpy.context.scene
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    background.inputs[0].default_value = (*sky, 1)
    background.inputs[1].default_value = power
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    return scene


def shoot(path, eye, target, fov=None, width=None, up=(0, 1, 0), size=(960, 540)):
    scene = studio(size)
    made = [light('SUN', 3.0, (math.radians(48), 0, math.radians(35))), light('SUN', 1.0, (math.radians(65), 0, math.radians(215)))]
    data = bpy.data.cameras.new('camera')
    if width:
        data.type = 'ORTHO'
        data.ortho_scale = width * 0.001
    else:
        data.sensor_fit = 'VERTICAL'
        data.angle_y = math.radians(fov)
    data.clip_start, data.clip_end = 0.005, 50
    camera = bpy.data.objects.new('camera', data)
    a, b = flip @ (Vector(eye) * 0.001), flip @ (Vector(target) * 0.001)
    ahead = (b - a).normalized()
    top = (flip.to_3x3() @ Vector(up)).normalized()
    side = ahead.cross(top).normalized()
    top = side.cross(ahead)
    camera.matrix_world = Matrix.Translation(a) @ Matrix((side, top, -ahead)).transposed().to_4x4()
    scene.collection.objects.link(camera)
    made.append(camera)
    scene.camera = camera
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    for item in made: bpy.data.objects.remove(item, do_unlink=True)
    print('FOTO', path)


def album(folder, name, middle, reach, hip=None, extra=()):
    base = os.path.join(root, 'shots', folder, name + '_').replace(os.sep, '/')
    middle = Vector(middle)
    shoot(base + '1lado.png', middle + Vector((3000, 0, 0)), middle, width=reach)
    shoot(base + '2outro.png', middle + Vector((-3000, 200, 0)), middle, width=reach)
    shoot(base + '3frente.png', middle + Vector((1500, 900, 2200)), middle, width=reach * 0.9)
    shoot(base + '4tras.png', middle + Vector((-1300, 1100, -2200)), middle, width=reach * 0.9)
    if hip: shoot(base + '5mao.png', Vector(hip) * -1, Vector(hip) * -1 + Vector((0, 0, 1000)), fov=52)
    for label, eye, target, fov in extra: shoot(base + label + '.png', eye, target, fov=fov)


def triangles(objects):
    total = 0
    for obj in objects:
        obj.data.calc_loop_triangles()
        total += len(obj.data.loop_triangles)
        print('TRI', obj.name, len(obj.data.loop_triangles))
    print('TOTAL', total)
