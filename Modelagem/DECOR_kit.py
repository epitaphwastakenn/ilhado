import math
import bmesh
import bpy
from mathutils import Matrix, Vector
from ilhado_blender import swatch


def spin(axis, degrees): return Matrix.Rotation(math.radians(degrees), 3, axis)


def noise(seed): return (math.sin(seed * 12.9898 + 4.1414) * 43758.5453) % 1.0


def curve(points, steps):
    points = [Vector(p) for p in points]
    result = []
    for i in range(len(points) - 1):
        a = points[i - 1] if i > 0 else points[i] * 2 - points[i + 1]
        b, c = points[i], points[i + 1]
        d = points[i + 2] if i + 2 < len(points) else c * 2 - b
        for k in range(steps):
            t = k / steps
            result.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t))
    result.append(points[-1])
    return result


def empty(name, place):
    obj = bpy.data.objects.new(name, None)
    obj.location = place
    bpy.context.scene.collection.objects.link(obj)
    return obj


class Shape:
    def __init__(self):
        self.bm = bmesh.new()
        self.colors = []

    def slot(self, color):
        if color not in self.colors: self.colors.append(color)
        return self.colors.index(color)

    def take(self, piece, place, color=None):
        piece.transform(place)
        flip = place.determinant() < 0
        table = {v: self.bm.verts.new(v.co) for v in piece.verts}
        for face in piece.faces:
            corners = [table[v] for v in face.verts]
            if flip: corners.reverse()
            try: made = self.bm.faces.new(corners)
            except ValueError: continue
            made.material_index = self.slot(color) if color else face.material_index
        piece.free()

    def box(self, center, size, color, bevel=0.01, turn=None, taper=None, segments=2):
        piece = bmesh.new()
        bmesh.ops.create_cube(piece, size=1.0)
        for v in piece.verts:
            v.co.x *= size[0]
            v.co.y *= size[1]
            v.co.z *= size[2]
            if taper and v.co.z < 0:
                v.co.x *= taper[0]
                v.co.y *= taper[1]
        width = min(bevel, min(size) * 0.45)
        if width > 0.0008: bmesh.ops.bevel(piece, geom=list(piece.edges), offset=width, segments=segments, affect='EDGES', profile=0.5)
        self.take(piece, Matrix.Translation(center) @ (turn.to_4x4() if turn else Matrix.Identity(4)), color)

    def beam(self, start, end, wide, deep, color, bevel=0.006, up=(0, 0, 1), taper=None, segments=2):
        a, b = Vector(start), Vector(end)
        along = b - a
        z = along.normalized()
        hint = Vector(up)
        if abs(z.dot(hint)) > 0.98: hint = Vector((0, 1, 0))
        x = hint.cross(z).normalized()
        y = z.cross(x)
        turn = Matrix((x, y, z)).transposed()
        self.box((a + b) / 2, (wide, deep, along.length), color, bevel, turn, taper, segments)

    def panel(self, outline, depth, place, color, bevel=0.006, segments=2):
        piece = bmesh.new()
        low = [piece.verts.new((x, y, 0)) for x, y in outline]
        face = piece.faces.new(low)
        made = bmesh.ops.extrude_face_region(piece, geom=[face])
        for v in made['geom']:
            if isinstance(v, bmesh.types.BMVert): v.co.z += depth
        bmesh.ops.recalc_face_normals(piece, faces=list(piece.faces))
        if bevel > 0:
            edges = [e for e in piece.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > 0.7]
            bmesh.ops.bevel(piece, geom=edges, offset=bevel, segments=segments, affect='EDGES', profile=0.5, clamp_overlap=True)
        self.take(piece, place, color)

    def lathe(self, profile, sides, place=None, close=(True, True), phase=0.0, squash=1.0):
        piece = bmesh.new()
        rings = []
        for radius, height, color in profile:
            if radius <= 0.0004:
                rings.append([piece.verts.new((0, 0, height))])
                continue
            rings.append([piece.verts.new((math.cos(math.tau * (i + phase) / sides) * radius, math.sin(math.tau * (i + phase) / sides) * radius * squash, height)) for i in range(sides)])
        for k in range(len(rings) - 1):
            low, high, index = rings[k], rings[k + 1], self.slot(profile[k + 1][2])
            if len(low) == 1 and len(high) == 1: continue
            for i in range(sides):
                j = (i + 1) % sides
                if len(low) == 1: face = piece.faces.new((low[0], high[j], high[i]))
                elif len(high) == 1: face = piece.faces.new((low[i], low[j], high[0]))
                else: face = piece.faces.new((low[i], low[j], high[j], high[i]))
                face.material_index = index
        if close[0] and len(rings[0]) > 1: piece.faces.new(list(reversed(rings[0]))).material_index = self.slot(profile[0][2])
        if close[1] and len(rings[-1]) > 1: piece.faces.new(rings[-1]).material_index = self.slot(profile[-1][2])
        self.take(piece, place or Matrix.Identity(4))

    def tube(self, points, radius, sides, color, closed=False, flat=1.0, caps=True, up=None):
        points = [Vector(p) for p in points]
        radii = radius if isinstance(radius, (list, tuple)) else [radius] * len(points)
        piece = bmesh.new()
        rings = []
        count = len(points)
        normal = None
        for i, point in enumerate(points):
            before = points[(i - 1) % count] if closed or i > 0 else point
            after = points[(i + 1) % count] if closed or i < count - 1 else point
            along = (after - before).normalized()
            if normal is None:
                normal = Vector(up) if up else along.orthogonal().normalized()
                if not up and abs(along.z) < 0.9: normal = Vector((0, 0, 1))
            normal = (normal - along * normal.dot(along)).normalized()
            side = along.cross(normal)
            rings.append([piece.verts.new(point + (normal * math.cos(math.tau * (k + 0.5) / sides) * flat + side * math.sin(math.tau * (k + 0.5) / sides)) * radii[i]) for k in range(sides)])
        for i in range(count if closed else count - 1):
            low, high = rings[i], rings[(i + 1) % count]
            for k in range(sides): piece.faces.new((low[k], low[(k + 1) % sides], high[(k + 1) % sides], high[k]))
        if caps and not closed:
            piece.faces.new(list(reversed(rings[0])))
            piece.faces.new(rings[-1])
        self.take(piece, Matrix.Identity(4), color)

    def ring(self, center, radius, thickness, color, sides=16, around=6, turn=None, flat=1.0):
        points = []
        for i in range(sides):
            angle = math.tau * i / sides
            offset = Vector((math.cos(angle) * radius, math.sin(angle) * radius, 0))
            points.append(Vector(center) + (turn @ offset if turn else offset))
        self.tube(points, thickness, around, color, True, flat, True, turn @ Vector((0, 0, 1)) if turn else (0, 0, 1))

    def cushion(self, center, size, color, round=0.06, crown=0.02, turn=None, grid=6, seam=None, sag=0.0):
        piece = bmesh.new()
        bmesh.ops.create_cube(piece, size=2.0)
        bmesh.ops.subdivide_edges(piece, edges=list(piece.edges), cuts=grid - 1, use_grid_fill=True)
        half = Vector(size) / 2
        r = min(round, min(half) * 0.98)
        inner = Vector((half.x - r, half.y - r, half.z - r))
        for v in piece.verts:
            u = Vector((math.sin(v.co.x * math.pi / 2), math.sin(v.co.y * math.pi / 2), math.sin(v.co.z * math.pi / 2)))
            p = Vector((u.x * half.x, u.y * half.y, u.z * half.z))
            core = Vector((max(-inner.x, min(inner.x, p.x)), max(-inner.y, min(inner.y, p.y)), max(-inner.z, min(inner.z, p.z))))
            out = p - core
            if out.length > 1e-6: p = core + out.normalized() * r
            swell = (1 - u.x * u.x) * (1 - u.y * u.y)
            swell_x = (1 - u.z * u.z) * (1 - u.y * u.y)
            swell_y = (1 - u.z * u.z) * (1 - u.x * u.x)
            p.z += (1 if u.z > 0 else -1) * crown * swell * abs(u.z) - sag * swell * max(0, u.z)
            p.x += (1 if u.x > 0 else -1) * crown * 0.6 * swell_x * abs(u.x)
            p.y += (1 if u.y > 0 else -1) * crown * 0.6 * swell_y * abs(u.y)
            v.co = p
        place = Matrix.Translation(center) @ (turn.to_4x4() if turn else Matrix.Identity(4))
        self.take(piece, place, color)
        if seam:
            points = []
            for x, y in rounded(size[0] + crown * 0.5, size[1] + crown * 0.5, r, 4): points.append(place @ Vector((x, y, 0)))
            self.tube(points, 0.0075, 5, seam, True)

    def blob(self, center, size, color, seed=1, rough=0.12, detail=2, turn=None):
        piece = bmesh.new()
        bmesh.ops.create_icosphere(piece, subdivisions=detail, radius=1.0)
        for i, v in enumerate(piece.verts):
            wobble = 1 + rough * (noise(seed + i * 7.31) - 0.5) * 2
            v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2])) * wobble
        self.take(piece, Matrix.Translation(center) @ (turn.to_4x4() if turn else Matrix.Identity(4)), color)

    def leaf(self, base, tip, wide, color, back=None, droop=0.0, fold=0.35, steps=5, side=None, shape=None, split=0.0):
        a, b = Vector(base), Vector(tip)
        along = b - a
        across = Vector(side) if side else along.cross(Vector((0, 0, 1)))
        if across.length < 1e-4: across = Vector((1, 0, 0))
        across.normalize()
        lift = across.cross(along).normalized()
        if lift.z < 0: lift = -lift
        shape = shape or (lambda t: math.sin(math.pi * min(1, t * 0.92 + 0.08)) ** 0.8)
        piece = bmesh.new()
        top, under = self.slot(color), self.slot(back or color)
        rows = []
        for i in range(steps + 1):
            t = i / steps
            middle = a + along * t + Vector((0, 0, -droop * t * t))
            half = wide * 0.5 * shape(t)
            if i == steps: half = 0.0
            if split and 0 < i < steps and i % 2 == 0: half *= 1 - split
            rows.append((middle, half))
        for flip in (0, 1):
            offset = lift * (0.0022 if flip == 0 else -0.0022)
            strips = []
            for middle, half in rows:
                left = middle + across * half + lift * half * fold + offset
                right = middle - across * half + lift * half * fold + offset
                strips.append((piece.verts.new(left), piece.verts.new(middle + offset), piece.verts.new(right)))
            for i in range(steps):
                l0, m0, r0 = strips[i]
                l1, m1, r1 = strips[i + 1]
                for quad in ((l0, m0, m1, l1), (m0, r0, r1, m1)):
                    corners = quad if flip == 0 else tuple(reversed(quad))
                    try: face = piece.faces.new(corners)
                    except ValueError: continue
                    face.material_index = top if flip == 0 else under
        bmesh.ops.dissolve_degenerate(piece, edges=list(piece.edges), dist=0.0001)
        piece.normal_update()
        for face in piece.faces:
            want = lift if face.material_index == top and top != under else None
            if want and face.normal.dot(want) < 0: face.normal_flip()
        self.take(piece, Matrix.Identity(4))

    def rivet(self, center, facing, radius, color, sides=8):
        turn = Vector(facing).to_track_quat('Z', 'Y').to_matrix().to_4x4()
        self.lathe([(radius, 0.0, color), (radius * 0.86, radius * 0.5, color), (radius * 0.4, radius * 0.75, color)], sides, Matrix.Translation(center) @ turn, (False, True))

    def done(self, name, sharp=42, pivot=None, weighted=True):
        mesh = bpy.data.meshes.new(name)
        self.bm.normal_update()
        self.bm.to_mesh(mesh)
        self.bm.free()
        for color in self.colors: mesh.materials.append(swatch(color))
        for polygon in mesh.polygons: polygon.use_smooth = True
        mesh.set_sharp_from_angle(angle=math.radians(sharp))
        mesh.validate()
        obj = bpy.data.objects.new(name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        if pivot:
            for v in mesh.vertices: v.co -= Vector(pivot)
            obj.location = pivot
            bpy.context.view_layer.update()
        if weighted:
            modifier = obj.modifiers.new('normais', 'WEIGHTED_NORMAL')
            modifier.keep_sharp = True
            modifier.weight = 80
        return obj


def rounded(width, depth, radius, steps=3):
    points = []
    for cx, cy, start in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)):
        for i in range(steps + 1):
            angle = math.radians(start + 90 * i / steps)
            points.append((cx * (width / 2 - radius) + math.cos(angle) * radius, cy * (depth / 2 - radius) + math.sin(angle) * radius))
    return points


def facing(center, normal):
    turn = Vector(normal).to_track_quat('Z', 'Y').to_matrix().to_4x4()
    return Matrix.Translation(center) @ turn


def turned(s, x, y, low, high, radius, wood, dark, sides=12):
    h = high - low
    s.lathe([(radius * 0.62, low, dark), (radius * 0.78, low + h * 0.03, dark), (radius * 0.72, low + h * 0.06, wood), (radius * 0.6, low + h * 0.2, wood), (radius * 0.82, low + h * 0.5, wood), (radius * 0.92, low + h * 0.62, wood), (radius * 0.7, low + h * 0.68, wood), (radius * 0.98, low + h * 0.7, dark), (radius * 0.98, low + h * 0.735, dark), (radius * 0.72, low + h * 0.76, wood), (radius, low + h * 0.8, wood), (radius, high, wood)], sides, Matrix.Translation((x, y, 0)))
