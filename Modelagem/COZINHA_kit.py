import bmesh, bpy, math, random
from mathutils import Euler, Matrix, Vector, noise
from ilhado_blender import *

tau = math.pi * 2
crust = ['PlasterOchre', 'ScorpionAmber', 'Sandstone', 'ScorpionAmber', 'LogLight']
crumb = ['PlasterCream', 'DuneLight', 'PlasterPeach']
cheese = ['BlossomYellow', 'Gold', 'BirchLeafGold', 'BlossomYellow']
sauce = ['ClothRed', 'Red', 'RoofRed']
roast = ['BarkDark', 'WoodDark', 'Cinder', 'Clay', 'WoodDark']
green = ['LeafLight', 'GrassLight', 'CropGreen', 'JungleLeafLight']
choco = ['CharLeatherDark', 'RootDark', 'CharLeatherDark', 'Leather']
pale = ['PlasterWhite', 'PlasterCream', 'Bone']
iron = ['ClothBlack', 'MetalDark', 'ClothBlack']
terracotta = ['RoofTile', 'Clay', 'RoofTile', 'RoofTileDark']


def tone(fill, k): return fill if isinstance(fill, str) else fill[k % len(fill)]


def mottle(names, scale=40.0, seed=0.0):
    if isinstance(names, str): return lambda c, n: names
    shift = Vector((seed * 3.7, seed * 1.3, seed * 7.1))
    return lambda c, n: names[max(0, min(len(names) - 1, int((noise.noise(c * scale + shift) * 0.9 + 0.5) * len(names))))]


def paint_of(paint, seed=0.0): return paint if callable(paint) else mottle(paint, 40.0, seed)


def solid(work, paint, move=None, angle=38):
    bmesh.ops.remove_doubles(work, verts=work.verts, dist=0.00005)
    bmesh.ops.recalc_face_normals(work, faces=work.faces)
    mesh = bpy.data.meshes.new('peca')
    paint = paint_of(paint)
    names = [paint(f.calc_center_median(), f.normal) for f in work.faces]
    used = sorted(set(names))
    for face, name in zip(work.faces, names): face.material_index = used.index(name)
    if move is not None: work.transform(move)
    work.to_mesh(mesh)
    work.free()
    for name in used: mesh.materials.append(swatch(name))
    for p in mesh.polygons: p.use_smooth = True
    mesh.set_sharp_from_angle(angle=math.radians(angle))
    obj = bpy.data.objects.new('peca', mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def at(pos=(0, 0, 0), turn=(0, 0, 0)): return Matrix.Translation(pos) @ Euler([math.radians(a) for a in turn]).to_matrix().to_4x4()


def ball(pos, size, paint, sub=2, rough=0.0, turn=(0, 0, 0), seed=0.0, floor=None, freq=2.2):
    size = (size, size, size) if isinstance(size, (int, float)) else size
    work = bmesh.new()
    bmesh.ops.create_icosphere(work, subdivisions=sub, radius=1.0)
    for v in work.verts:
        if rough: v.co *= 1 + rough * noise.noise(v.co * freq + Vector((seed, seed * 2, 5)))
        if floor is not None: v.co.z = max(v.co.z, floor)
        v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
    return solid(work, paint_of(paint, seed), at(pos, turn))


def lathe(profile, paint, sides=20, pos=(0, 0, 0), turn=(0, 0, 0), shape=None, rows=None, angle=38):
    work = bmesh.new()
    rings = []
    for k, (r, z) in enumerate(profile):
        if r < 0.0002: rings.append([work.verts.new((0, 0, z))] * sides)
        else:
            ring = []
            for j in range(sides):
                p = Vector((math.cos(tau * j / sides) * r, math.sin(tau * j / sides) * r, z))
                ring.append(work.verts.new(shape(p, tau * j / sides, k) if shape else p))
            rings.append(ring)
    faces = {}
    for k in range(len(rings) - 1):
        for j in range(sides):
            loop = [rings[k][j], rings[k][(j + 1) % sides], rings[k + 1][(j + 1) % sides], rings[k + 1][j]]
            loop = [v for i, v in enumerate(loop) if v not in loop[:i]]
            if len(loop) > 2: faces[work.faces.new(loop)] = k
    for ring in (rings[0], rings[-1]):
        if len(set(ring)) > 2 and rings[0] is not rings[-1]: faces[work.faces.new(ring)] = 0 if ring is rings[0] else len(rings) - 2
    if rows:
        marks = {f.calc_center_median().copy().freeze(): k for f, k in faces.items()}
        base = paint_of(paint)
        return solid(work, lambda c, n: paint_of(rows(marks.get(c.copy().freeze(), 0)) or base)(c, n), at(pos, turn), angle)
    return solid(work, paint, at(pos, turn), angle)


def box(size, pos, paint, turn=(0, 0, 0), bevel=0.004, segments=2):
    work = bmesh.new()
    bmesh.ops.create_cube(work, size=1.0)
    for v in work.verts: v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
    if bevel: bmesh.ops.bevel(work, geom=list(work.edges), offset=min(bevel, min(size) * 0.45), segments=segments, profile=0.5, affect='EDGES', clamp_overlap=True)
    return solid(work, paint, at(pos, turn))


def rod(path, radii, paint, sides=7, flat=1.0):
    path = [Vector(p) for p in path]
    if isinstance(radii, (int, float)): radii = [radii] * len(path)
    work = bmesh.new()
    rings, side = [], None
    for i, p in enumerate(path):
        along = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
        if side is None: side = along.cross(Vector((0, 0, 1)) if abs(along.z) < 0.9 else Vector((1, 0, 0))).normalized()
        side = (side - along * side.dot(along)).normalized()
        up = side.cross(along)
        rings.append([work.verts.new(p + side * math.cos(tau * j / sides) * radii[i] + up * math.sin(tau * j / sides) * radii[i] * flat) for j in range(sides)])
    for a, b in zip(rings, rings[1:]):
        for j in range(sides): work.faces.new((a[j], a[(j + 1) % sides], b[(j + 1) % sides], b[j]))
    work.faces.new(rings[0])
    work.faces.new(rings[-1])
    return solid(work, paint)


def torus(r, t, pos, paint, turn=(0, 0, 0), sides=14, tube=6, flat=1.0):
    work = bmesh.new()
    rings = [[work.verts.new(((r + t * math.cos(tau * k / tube)) * math.cos(tau * j / sides), (r + t * math.cos(tau * k / tube)) * math.sin(tau * j / sides), t * flat * math.sin(tau * k / tube))) for k in range(tube)] for j in range(sides)]
    for j in range(sides):
        a, b = rings[j], rings[(j + 1) % sides]
        for k in range(tube): work.faces.new((a[k], b[k], b[(k + 1) % tube], a[(k + 1) % tube]))
    return solid(work, paint, at(pos, turn))


def leaf(pos, r, paint, seed=0, turn=(0, 0, 0), wave=0.2, thick=0.0025, sides=14):
    def shape(p, a, k): return Vector((p.x * (1 + 0.12 * math.sin(a * 5 + seed)), p.y * (1 + 0.1 * math.cos(a * 4 + seed)), p.z + p.length / 1.0 * wave * math.sin(a * 4 + seed * 2)))
    return lathe([(0, 0), (r * 0.55, 0), (r, r * 0.1), (r, r * 0.1 + thick), (r * 0.55, thick), (0, thick)], paint, sides, pos, turn, shape)


def wedge(rows, a0, a1, paint, steps=6, pos=(0, 0, 0), bump=0.0, seed=0):
    work = bmesh.new()
    top, low = [], []
    for r, z in rows:
        line, under = [], []
        for j in range(steps + 1):
            a = a0 + (a1 - a0) * j / steps
            p = Vector((math.cos(a) * r, math.sin(a) * r, z))
            lift = bump * noise.noise(p * 60 + Vector((seed, 0, 0))) if bump and 0 < j < steps else 0
            line.append(work.verts.new((p.x, p.y, z + lift)))
            under.append(work.verts.new((p.x, p.y, 0)))
        top.append(line)
        low.append(under)
    count = len(rows)
    for k in range(count - 1):
        for j in range(steps):
            work.faces.new((top[k][j], top[k + 1][j], top[k + 1][j + 1], top[k][j + 1]))
            work.faces.new((low[k][j], low[k][j + 1], low[k + 1][j + 1], low[k + 1][j]))
        work.faces.new((top[k][0], low[k][0], low[k + 1][0], top[k + 1][0]))
        work.faces.new((top[k][-1], top[k + 1][-1], low[k + 1][-1], low[k][-1]))
    for j in range(steps):
        work.faces.new((top[-1][j], low[-1][j], low[-1][j + 1], top[-1][j + 1]))
        work.faces.new((top[0][j], top[0][j + 1], low[0][j + 1], low[0][j]))
    bmesh.ops.remove_doubles(work, verts=work.verts, dist=0.0001)
    bmesh.ops.dissolve_degenerate(work, edges=work.edges, dist=0.0001)
    return solid(work, paint, at(pos), 50)


def join(name, pieces):
    pieces = [p for p in pieces if p]
    for o in bpy.context.selected_objects: o.select_set(False)
    with bpy.context.temp_override(active_object=pieces[0], object=pieces[0], selected_objects=pieces, selected_editable_objects=pieces):
        if len(pieces) > 1: bpy.ops.object.join()
    pieces[0].name = name
    return pieces[0]


def plate(r=0.115, paint='ClothWhite', rim=None):
    return [lathe([(0, 0), (r * 0.6, 0), (r * 0.97, 0.014), (r, 0.018), (r * 0.96, 0.019), (r * 0.64, 0.007), (0, 0.006)], paint, 24, rows=(lambda k: rim if k in (2, 3) else paint) if rim else None)]


def bowl(r, h, paint, fill, level=0.8, rim=None):
    inner = r * 0.94
    return [lathe([(0, 0), (r * 0.5, 0), (r * 0.56, h * 0.08), (r * 0.9, h * 0.55), (r, h), (inner, h), (r * 0.86, h * level), (r * 0.5, h * level * 1.02), (0, h * level * 1.03)], paint, 22, rows=lambda k: tone(fill, 7 - k if k < 8 else 0) if k >= 6 else rim if rim and k in (4,) else paint)]


def mug(r, h, paint, fill):
    return [lathe([(0, 0), (r * 0.86, 0), (r, h * 0.1), (r, h), (r * 0.88, h), (r * 0.87, h * 0.86), (0, h * 0.86)], paint, 18, rows=lambda k: tone(fill, 0) if k >= 5 else paint), rod([(r * 0.95, 0, h * 0.8), (r * 1.45, 0, h * 0.78), (r * 1.62, 0, h * 0.5), (r * 1.4, 0, h * 0.24), (r * 0.95, 0, h * 0.2)], r * 0.13, paint, 6)]


def glass(r, h, fill, top=0.82):
    return [lathe([(0, 0), (r * 0.78, 0), (r * 0.8, h * 0.06), (r * (0.8 + 0.2 * top), h * top), (r, h), (r * 0.93, h), (r * (0.74 + 0.19 * top), h * top), (0, h * top)], tone(fill, 0), 18, rows=lambda k: 'Glass' if k in (0, 3, 4, 5) else tone(fill, 0 if k != 6 else 1))]


def straw(pos, h, paint='Red'): return rod([pos, (pos[0] * 1.5, pos[1], pos[2] + h * 0.7), (pos[0] * 1.5 + 0.025, pos[1], pos[2] + h)], 0.0035, paint, 6)


def scatter(count, r, seed, inner=0.0):
    rng = random.Random(seed)
    spots = []
    while len(spots) < count:
        a, d = rng.random() * tau, math.sqrt(rng.random()) * r
        if d < inner: continue
        p = (math.cos(a) * d, math.sin(a) * d)
        if all((p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2 > (r * 0.9 / math.sqrt(count)) ** 2 for q in spots) or rng.random() < 0.02: spots.append(p)
    return [(x, y, rng.random() * 360, rng) for x, y in spots]
