import struct
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.geometry import delaunay_2d_cdt
from BICHOS_kit import *


def curve(knots, x):
    knots = np.asarray(knots, float)
    xs, ys = knots[:, 0], knots[:, 1:]
    x = np.clip(np.atleast_1d(np.asarray(x, float)), xs[0], xs[-1])
    slopes = np.zeros_like(ys)
    step = np.diff(xs)[:, None]
    rise = np.diff(ys, axis=0) / step
    slopes[1:-1] = np.where(rise[:-1] * rise[1:] > 0, 2 * rise[:-1] * rise[1:] / np.where(rise[:-1] + rise[1:] == 0, 1, rise[:-1] + rise[1:]), 0)
    slopes[0], slopes[-1] = rise[0], rise[-1]
    i = np.clip(np.searchsorted(xs, x, side='right') - 1, 0, len(xs) - 2)
    h = (xs[i + 1] - xs[i])[:, None]
    t = ((x - xs[i]) / h[:, 0])[:, None]
    t2, t3 = t * t, t * t * t
    return (2 * t3 - 3 * t2 + 1) * ys[i] + (t3 - 2 * t2 + t) * h * slopes[i] + (3 * t2 - 2 * t3) * ys[i + 1] + (t3 - t2) * h * slopes[i + 1]


def path3(points, count):
    points = np.asarray(points, float)
    along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(points, axis=0), axis=1))])
    knots = np.concatenate([along[:, None], points], axis=1)
    padded = np.concatenate([points[:1] * 2 - points[1:2], points, points[-1:] * 2 - points[-2:-1]])
    out = []
    for s in np.linspace(0, along[-1], count):
        i = int(np.clip(np.searchsorted(along, s, side='right') - 1, 0, len(points) - 2))
        t = (s - along[i]) / max(1e-9, along[i + 1] - along[i])
        a, b, c, d = padded[i], padded[i + 1], padded[i + 2], padded[i + 3]
        out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t))
    return np.array(out)


def smoothstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def grid_faces(rows, columns, closed):
    faces = []
    for i in range(rows - 1):
        for j in range(columns if closed else columns - 1):
            a, b = i * columns + j, i * columns + (j + 1) % columns
            c, d = a + columns, b + columns
            faces += [(a, b, d), (a, d, c)]
    return np.array(faces, dtype=int)


def shaded(points, faces, angle=180.0):
    points, faces = np.asarray(points, float), np.asarray(faces, int)
    area = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    keep = np.linalg.norm(area, axis=1) > 1e-12
    faces, area = faces[keep], area[keep]
    if angle >= 180:
        normals = np.zeros_like(points)
        for c in range(3): np.add.at(normals, faces[:, c], area)
        return points, faces, unit(normals)
    flat, limit = unit(area), math.cos(math.radians(angle))
    owners = [[] for _ in range(len(points))]
    for f, face in enumerate(faces):
        for v in face: owners[v].append(f)
    spots, normals, seen, out = [], [], {}, []
    for f, face in enumerate(faces):
        corner = []
        for v in face:
            n = unit(sum((area[g] for g in owners[v] if flat[g] @ flat[f] >= limit), np.zeros(3)))
            key = (int(v),) + tuple(np.round(n, 2))
            if key not in seen:
                seen[key] = len(spots)
                spots.append(points[v])
                normals.append(n)
            corner.append(seen[key])
        out.append(corner)
    return np.array(spots), np.array(out, int), np.array(normals)


class Body:
    def __init__(self):
        self.points, self.normals, self.faces = np.zeros((0, 3)), np.zeros((0, 3)), np.zeros((0, 3), int)
        self.colors, self.looks, self.skins, self.shade, self.thin = np.zeros((0, 3)), np.zeros((0, 2)), {}, None, np.zeros(0)
        self.parts, self.tangents, self.uvs = [], None, None

    def add(self, points, faces, normals, color, look, skin, thin=0.0):
        before, count = len(self.points), len(points)
        self.parts.append((before, count, len(self.faces), len(faces)))
        self.thin = np.concatenate([self.thin, np.full(count, thin)])
        self.faces = np.concatenate([self.faces, faces + before])
        self.points = np.concatenate([self.points, points])
        self.normals = np.concatenate([self.normals, normals])
        color = color(points) if callable(color) else np.broadcast_to(np.array(color, float), (count, 3))
        self.colors = np.concatenate([self.colors, color])
        self.looks = np.concatenate([self.looks, np.broadcast_to(np.array(look, float), (count, 2))])
        skin = {skin: np.ones(count)} if isinstance(skin, str) else skin(points)
        for name in set(self.skins) | set(skin):
            old = self.skins.get(name, np.zeros(before))
            self.skins[name] = np.concatenate([old, skin.get(name, np.zeros(count))])
        return self

    def mesh(self, points, faces, color, look, skin, angle=180.0, thin=0.0):
        points, faces, normals = shaded(points, faces, angle)
        return self.add(points, faces, normals, color, look, skin, thin)

    def tree(self):
        return BVHTree.FromPolygons(self.points.tolist(), self.faces.tolist())


def outward(points, faces, center=None):
    points, faces = np.asarray(points, float), np.asarray(faces, int)
    a, b, c = points[faces[:, 0]], points[faces[:, 1]], points[faces[:, 2]]
    middle = points.mean(axis=0) if center is None else np.asarray(center, float)
    return faces[:, ::-1] if np.sum(np.cross(b - a, c - a) * (a - middle)) < 0 else faces


def tube(path, radii, sides=16, up=(0, 0, 1), caps=True, shape=2.0):
    path = np.asarray(path, float)
    count, side, points = len(path), None, []
    for i in range(count):
        t = unit(path[min(count - 1, i + 1)] - path[max(0, i - 1)])
        side = np.cross(up, t) if side is None else side
        side = unit(side - t * (side @ t))
        top = np.cross(t, side)
        wide, tall = (radii[i], radii[i]) if np.isscalar(radii[i]) else radii[i]
        for s in range(sides):
            a = s * math.tau / sides
            x, y = math.cos(a), math.sin(a)
            k = (abs(x) ** shape + abs(y) ** shape) ** (-1 / shape)
            points.append(path[i] + side * x * k * wide + top * y * k * tall)
    faces = grid_faces(count, sides, True).tolist()
    if caps:
        points += [path[0], path[-1]]
        last = (count - 1) * sides
        for s in range(sides): faces += [(len(points) - 2, (s + 1) % sides, s), (len(points) - 1, last + s, last + (s + 1) % sides)]
    return np.array(points), outward(points, faces) if caps else np.array(faces, int)


def clay_mesh(clay, triangles, relax=1, tighten=4):
    low, high = clay.bounds()
    n = np.ceil((high - low) / clay.voxel).astype(int) + 1
    axes = [low[i] + np.arange(n[i]) * clay.voxel for i in range(3)]
    field = np.empty(tuple(n), dtype=np.float32)
    gy, gz = np.meshgrid(axes[1], axes[2], indexing='ij')
    slab = np.stack([np.zeros_like(gy), gy, gz], axis=-1)
    for i in range(n[0]):
        slab[..., 0] = axes[0][i]
        field[i] = clay.value(slab)
    grid = openvdb.FloatGrid(clay.voxel * 4)
    grid.copyFromArray(field)
    points, quads = grid.convertToQuads(isovalue=0.0)
    points, faces = decimated(points.astype(float) * clay.voxel + low, quads, triangles, relax)
    for _ in range(tighten): points -= np.clip(clay.value(points), -clay.voxel, clay.voxel)[:, None] * clay.gradient(points, 0.0008)
    return points, faces, clay.gradient(points, 0.0012)


def denser(points, faces, wanted, pull, rounds=4):
    for _ in range(rounds):
        edges = np.sort(np.concatenate([faces[:, [0, 1]], faces[:, [1, 2]], faces[:, [2, 0]]]), axis=1)
        edges = np.unique(edges, axis=0)
        middle = (points[edges[:, 0]] + points[edges[:, 1]]) / 2
        long = np.linalg.norm(points[edges[:, 0]] - points[edges[:, 1]], axis=1) > wanted(middle)
        if not long.any(): break
        marks = {(int(a), int(b)): len(points) + i for i, (a, b) in enumerate(edges[long])}
        points = np.concatenate([points, pull(middle[long])])
        out = []
        for a, b, c in faces.tolist():
            cut = [marks.get((min(i, j), max(i, j))) for i, j in ((a, b), (b, c), (c, a))]
            count = sum(m is not None for m in cut)
            if count == 0: out.append((a, b, c)); continue
            if count == 3: out += [(a, cut[0], cut[2]), (cut[0], b, cut[1]), (cut[2], cut[1], c), (cut[0], cut[1], cut[2])]; continue
            while cut[0] is None or (count == 2 and cut[1] is None): a, b, c, cut = b, c, a, [cut[1], cut[2], cut[0]]
            if count == 1: out += [(a, cut[0], c), (cut[0], b, c)]
            else: out += [(cut[0], b, cut[1]), (a, cut[0], cut[1]), (a, cut[1], c)]
        faces = np.array(out, int)
    return points, faces


def inside(outline, spots):
    outline = np.asarray(outline, float)
    result = np.zeros(len(spots), bool)
    for a, b in zip(outline, np.roll(outline, -1, axis=0)):
        cross = (a[1] > spots[:, 1]) != (b[1] > spots[:, 1])
        slope = (b[0] - a[0]) * (spots[:, 1] - a[1]) / (b[1] - a[1] if b[1] != a[1] else 1e-12) + a[0]
        result ^= cross & (spots[:, 0] < slope)
    return result


def edge_distance(outline, spots):
    outline = np.asarray(outline, float)
    best = np.full(len(spots), 1e9)
    for a, b in zip(outline, np.roll(outline, -1, axis=0)):
        way = b - a
        t = np.clip(((spots - a) @ way) / max(1e-12, way @ way), 0, 1)
        best = np.minimum(best, np.linalg.norm(spots - a - t[:, None] * way, axis=1))
    return best


def rounded(corners, step=0.006):
    out = []
    count = len(corners)
    for i in range(count):
        p, radius = np.array(corners[i][:2], float), corners[i][2] if len(corners[i]) > 2 else 0.0
        before, after = np.array(corners[i - 1][:2], float), np.array(corners[(i + 1) % count][:2], float)
        if radius <= 0: out.append(p); continue
        a, b = p + unit(before - p) * min(radius, np.linalg.norm(before - p) * 0.48), p + unit(after - p) * min(radius, np.linalg.norm(after - p) * 0.48)
        for t in np.linspace(0, 1, 7): out.append((1 - t) ** 2 * a + 2 * t * (1 - t) * p + t * t * b)
    dense = []
    for a, b in zip(out, out[1:] + out[:1]):
        pieces = max(1, int(math.ceil(np.linalg.norm(b - a) / step)))
        dense += [a + (b - a) * k / pieces for k in range(pieces)]
    return np.array(dense)


def patch(outline, drop, lift, top_normal, step=0.008, wall=0.004, bevel=0.0022, band=0.0032):
    outline = np.asarray(outline, float)
    count = len(outline)
    along = np.roll(outline, -1, axis=0) - np.roll(outline, 1, axis=0)
    out = unit(np.column_stack([along[:, 1], -along[:, 0]]))
    if np.sum(inside(outline, outline - out * 1e-4)) < count / 2: out = -out
    inner = outline - out * band
    low, high = outline.min(axis=0), outline.max(axis=0)
    xs, ys = np.arange(low[0], high[0], step), np.arange(low[1], high[1], step)
    spots = np.array([(x + (k % 2) * step * 0.5, y) for k, y in enumerate(ys) for x in xs]).reshape(-1, 2)
    spots = spots[inside(inner, spots)]
    spots = spots[edge_distance(inner, spots) > step * 0.45]
    flat, _, triangles, *_ = delaunay_2d_cdt([Vector(p) for p in inner] + [Vector(p) for p in spots], [], [list(range(count))], 1, 1e-7)
    flat = np.array([p[:] for p in flat])
    faces = np.array([t[:] for t in triangles], int)
    border = np.arange(count)
    flat = np.concatenate([flat, outline])
    total = len(flat)
    edge = total - count + border
    points = np.column_stack([flat, drop(flat) + lift(flat)])
    upper = top_normal(points)
    slope = np.column_stack([lift(flat) - lift(flat - vec(0.003, 0)), lift(flat) - lift(flat - vec(0, 0.003)), np.zeros(total)]) / 0.003
    upper = unit(upper - slope * 0.8)
    side = np.column_stack([out, np.zeros(count)])
    first = points[edge] + np.column_stack([out * bevel, np.full(count, -bevel * 0.7)])
    second = first + np.array([0, 0, -wall])
    normals = np.concatenate([upper, unit(upper[edge] * 0.5 + side), unit(upper[edge] * 0.12 + side)])
    normals[edge] = unit(upper[edge] + side * 0.3)
    points = np.concatenate([points, first, second])
    extra = []
    for i in range(count):
        j = (i + 1) % count
        for near, far in ((border, edge), (edge, total + border), (total + border, total + count + border)):
            extra += [(near[i], far[i], far[j]), (near[i], far[j], near[j])]
    return points, np.concatenate([faces, np.array(extra, int)]), normals


def bake(target, blockers, rays, reach=0.7, lift=None):
    many = np.broadcast_to(rays, len(target.points))
    points, faces, before = [], [], 0
    for body, offset in blockers:
        points.append(body.points + offset)
        faces.append(body.faces + before)
        before += len(body.points)
    tree = BVHTree.FromPolygons(np.concatenate(points).tolist(), np.concatenate(faces).tolist())
    golden = math.pi * (3 - math.sqrt(5))
    shade = np.zeros(len(target.points))
    for i, (p, n) in enumerate(zip(target.points, target.normals)):
        side = unit(np.cross(n, (0, 1, 0) if abs(n[1]) < 0.9 else (1, 0, 0)))
        top = np.cross(n, side)
        origin, free, total = Vector(p + n * lift[i]), 0.0, 0.0
        rays = int(many[i])
        for k in range(rays):
            u = (k + 0.5) / rays
            r, a = math.sqrt(u), k * golden + i * 0.7
            way = side * r * math.cos(a) + top * r * math.sin(a) + n * math.sqrt(1 - u)
            weight = 0.65 + 0.35 * way[1]
            hit = tree.ray_cast(origin, Vector(way), reach)
            total += weight
            free += weight * (1.0 if hit[0] is None else 0.55 * min(1.0, hit[3] / reach) ** 1.5)
        shade[i] = free / total
    target.shade = shade


def smooth_shade(body, rounds=2):
    edges = np.concatenate([body.faces[:, [0, 1]], body.faces[:, [1, 2]], body.faces[:, [2, 0]]])
    for _ in range(rounds):
        total, count = np.zeros(len(body.points)), np.zeros(len(body.points))
        for a, b in ((0, 1), (1, 0)):
            np.add.at(total, edges[:, a], body.shade[edges[:, b]])
            np.add.at(count, edges[:, a], 1)
        body.shade = np.where(count > 0, body.shade * 0.5 + 0.5 * total / np.maximum(count, 1), body.shade)


def write(name, bones, bodies, marks):
    path = os.path.join(root, 'Assets/Ilhado/Modelos', name + '.bytes')
    os.makedirs(os.path.dirname(path), exist_ok=True)
    out = bytearray(b'VULT' + struct.pack('<i', 3))

    def text(value):
        raw = value.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)

    out.extend(struct.pack('<i', len(bones)))
    for bone, (parent, pivot) in bones.items():
        text(bone)
        text(parent)
        out.extend(struct.pack('<3f', *pivot))
    out.extend(struct.pack('<i', len(marks)))
    for mark, spot in marks.items():
        text(mark)
        out.extend(struct.pack('<3f', *spot))
    order = list(bones)
    out.extend(struct.pack('<i', len(bodies)))
    for label, body in bodies.items():
        text(label)
        count = len(body.points)
        out.extend(struct.pack('<ii', count, body.faces.size))
        table = np.zeros((count, 14), np.float32)
        table[:, 0:3], table[:, 3:6], table[:, 6:9], table[:, 9], table[:, 10:12], table[:, 12] = body.points, body.normals, body.colors, body.shade, body.looks, body.thin
        out.extend(table[:, :13].astype('<f4').tobytes())
        extra = np.zeros((count, 6), np.float32)
        if body.uvs is not None: extra[:, :4], extra[:, 4:] = body.tangents, body.uvs
        out.extend(extra.astype('<f4').tobytes())
        skins = np.stack([body.skins.get(b, np.zeros(count)) for b in order], axis=1)
        if len(order) < 4: skins = np.concatenate([skins, np.zeros((count, 4 - len(order)))], axis=1)
        top = np.argsort(-skins, axis=1)[:, :4]
        weight = np.take_along_axis(skins, top, axis=1)
        weight = weight / np.maximum(weight.sum(axis=1, keepdims=True), 1e-9)
        out.extend(top.astype('<i4').tobytes())
        out.extend(weight.astype('<f4').tobytes())
        out.extend(body.faces.astype('<i4').tobytes())
        print('PARTE', label, 'vertices', count, 'triangulos', len(body.faces))
    open(path, 'wb').write(out)
    print('EXPORTADO', name, len(out) // 1024, 'KB')


def show(body, offset, name):
    data = bpy.data.meshes.new(name)
    spots = body.points + offset
    data.from_pydata([(-p[0], -p[2], p[1]) for p in spots.tolist()], [], body.faces[:, ::-1].tolist())
    layer = data.color_attributes.new('tom', 'FLOAT_COLOR', 'POINT')
    shade = body.shade if body.shade is not None else np.ones(len(spots))
    layer.data.foreach_set('color', np.column_stack([body.colors * shade[:, None], np.ones(len(spots))]).astype(np.float32).ravel())
    data.normals_split_custom_set_from_vertices([(-n[0], -n[2], n[1]) for n in body.normals.tolist()])
    for polygon in data.polygons: polygon.use_smooth = True
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    material.use_backface_culling = True
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    color = material.node_tree.nodes.new('ShaderNodeVertexColor')
    color.layer_name = 'tom'
    material.node_tree.links.new(color.outputs['Color'], shader.inputs['Base Color'])
    shader.inputs['Roughness'].default_value = 0.55
    data.materials.append(material)
    obj = bpy.data.objects.new(name, data)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def snap(path, eye, target, lens=50, size=(900, 900), light=(0.5, 0.75, 0.6), power=3.0, ambient=0.6):
    scene = bpy.context.scene

    def turn(p): return Vector((-p[0], -p[2], p[1]))

    for old in [o for o in scene.objects if o.type in {'CAMERA', 'LIGHT'}]: bpy.data.objects.remove(old, do_unlink=True)
    sun = bpy.data.lights.new('luz', 'SUN')
    sun.energy, sun.angle = power, 0.2
    lamp = bpy.data.objects.new('luz', sun)
    lamp.rotation_euler = turn(light).to_track_quat('Z', 'Y').to_euler()
    scene.collection.objects.link(lamp)
    world = scene.world or bpy.data.worlds.new('mundo')
    scene.world = world
    world.use_nodes = True
    background = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    background.inputs[0].default_value = (0.42, 0.46, 0.5, 1)
    background.inputs[1].default_value = ambient
    data = bpy.data.cameras.new('camera')
    data.lens, data.clip_start = lens, 0.05
    camera = bpy.data.objects.new('camera', data)
    camera.location = turn(eye)
    camera.rotation_euler = (turn(target) - turn(eye)).to_track_quat('-Z', 'Y').to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.view_settings.view_transform = 'Standard'
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
