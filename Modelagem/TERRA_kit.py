import sys
from VEIC_kit import *

steel, gun, bolt, slit = 'MetalPlateDark', 'MetalDark', 'MetalPlate', 'CharLens'


def army(base='ClothOlive'):
    tone = palette[base]
    palette['ClothRed'] = tone
    palette['TimberRed'] = tuple(int(c * 0.76) for c in tone)
    palette['MushroomRed'] = tuple(min(255, int(c * 1.16 + 8)) for c in tone)


def shell(sections, colors, caps=(True, True), cap_color=None, chamfer=0.0, angle=24):
    obj = loft(sections, colors, None, True, caps, cap_color)
    if chamfer > 0: bevel(obj, chamfer, 1, angle)
    return sharp(apply(obj), 20)


def mirrored(half, z):
    right = [(x, y, z) for x, y in half]
    return right + [(-x, y, z) for x, y in reversed(half)]


def prism(profile, x0, x1, color, chamfer=0.02, edge=None):
    faces = [tuple(range(len(profile))), tuple(range(len(profile), 2 * len(profile)))]
    n = len(profile)
    faces += [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    verts = [(x0, y, z) for z, y in profile] + [(x1, y, z) for z, y in profile]
    obj = mesh('prisma', verts, faces, [color, color] + [edge or color] * n)
    if chamfer > 0: bevel(obj, chamfer, 1, 24)
    return sharp(apply(obj), 20)


def wall(origin, right, up, size, holes, color, inward, warp=None, rows=(), reveal=0.0, rim=None):
    origin, right, up = Vector(origin), Vector(right), Vector(up)
    xs = sorted({0.0, size[0]} | {v for h in holes for v in (h[0], h[2])})
    ys = sorted({0.0, size[1]} | {v for h in holes for v in (h[1], h[3])} | set(rows))
    verts, faces = [], []
    for i in range(len(xs) - 1):
        for j in range(len(ys) - 1):
            cx, cy = (xs[i] + xs[i + 1]) / 2, (ys[j] + ys[j + 1]) / 2
            if any(h[0] < cx < h[2] and h[1] < cy < h[3] for h in holes): continue
            k = len(verts)
            for a, b in ((xs[i], ys[j]), (xs[i + 1], ys[j]), (xs[i + 1], ys[j + 1]), (xs[i], ys[j + 1])):
                at = tuple(origin + right * a + up * b)
                verts.append(warp(*at) if warp else at)
            faces.append((k, k + 1, k + 2, k + 3))
    obj = mesh('parede', verts, faces, [color] * len(faces), (0, 0, 0))
    want = P(*inward) - P(0, 0, 0)
    for poly in obj.data.polygons:
        if poly.normal.dot(want) < 0: poly.flip()
    if reveal <= 0: return obj
    away = Vector(inward).normalized() * -reveal
    lips = [obj]
    for h in holes:
        if h[0] <= 0 or h[1] <= 0 or h[2] >= size[0] or h[3] >= size[1]: continue
        corners = [origin + right * a + up * b for a, b in ((h[0], h[1]), (h[2], h[1]), (h[2], h[3]), (h[0], h[3]))]
        corners = [Vector(warp(*c)) if warp else c for c in corners]
        middle = sum(corners, Vector()) / 4 + away * 0.5
        for a, b in zip(corners, corners[1:] + corners[:1]):
            lip = mesh('aba', [tuple(a), tuple(b), tuple(b + away), tuple(a + away)], [(0, 1, 2, 3)], [rim or color], (0, 0, 0))
            for poly in lip.data.polygons:
                if poly.normal.dot(P(*middle) - poly.center) < 0: poly.flip()
            lips.append(lip)
    return join('parede', lips)


def carve(obj, x0, x1, z0, z1, up=0.6):
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    for co, no in ((P(x0, 0, 0), P(1, 0, 0)), (P(x1, 0, 0), P(1, 0, 0)), (P(0, 0, z0), P(0, 0, 1)), (P(0, 0, z1), P(0, 0, 1))):
        bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces), plane_co=co, plane_no=no)
    gone = []
    for f in bm.faces:
        c = f.calc_center_median()
        x, z = -c.x, -c.y
        if x0 < x < x1 and z0 < z < z1 and f.normal.z > up: gone.append(f)
    bmesh.ops.delete(bm, geom=gone, context='FACES')
    bm.to_mesh(obj.data)
    bm.free()
    return sharp(obj, 20)


def frame(corners, thick, depth, color, normal):
    corners = [Vector(c) for c in corners]
    normal = Vector(normal).normalized()
    parts = []
    for a, b in zip(corners, corners[1:] + corners[:1]):
        along = (b - a).normalized()
        parts.append(beam(tuple(a - along * thick * 0.5), tuple(b + along * thick * 0.5), thick, depth, color, 0.006, tuple(along.cross(normal))))
    return parts


def armored_glass(corners, normal, rim=0.05, depth=0.05, color=slit, shine=True):
    c = [Vector(v) for v in corners]
    n = Vector(normal).normalized()
    parts = [mesh('vidraca', [tuple(v + n * 0.012) for v in c], [tuple(range(len(c)))], [color], tuple(sum(c, Vector()) / len(c) - n * 3))]
    parts += frame([tuple(v + n * 0.012) for v in c], rim, depth, dark, tuple(n))
    if shine:
        a, b, d, e = c[0], c[1], c[2], c[3]
        at = lambda u, v: tuple((a.lerp(b, u)).lerp(e.lerp(d, u), v) + n * 0.0165)
        parts += [mesh('brilho', [at(0.12, 0.1), at(0.26, 0.1), at(0.44, 0.9), at(0.30, 0.9)], [(0, 1, 2, 3)], ['RoofSlate'], tuple(c[0] - n * 3))]
    return parts


def bolts(points, normal, radius=0.018, color=bolt):
    return [drum(tuple(Vector(p) + Vector(normal).normalized() * 0.006), radius, 0.016, color, normal, 6, 0.003) for p in points]


def line(a, b, count):
    return [tuple(Vector(a).lerp(Vector(b), i / (count - 1))) for i in range(count)]


def headlamp(center, radius=0.09, lens='PlasterCream', facing=(0, 0, 1)):
    f = Vector(facing).normalized()
    c = Vector(center)
    return [drum(tuple(c), radius + 0.018, 0.09, gun, facing, 14, 0.012), drum(tuple(c + f * 0.044), radius, 0.02, lens, facing, 14, 0.005)]


def jerrycan(center, color='ClothOlive', turn=None):
    x, y, z = center
    return [box((x, y, z), (0.34, 0.44, 0.16), color, 0.035, turn), box((x, y + 0.235, z), (0.18, 0.04, 0.05), color, 0.012, turn), box((x, y, z), (0.36, 0.045, 0.17), 'Leather', 0.006, turn)]


def pack(center, size, color='ClothKhaki', strap='Leather'):
    x, y, z = center
    w, h, d = size
    return [box(center, size, color, min(size) * 0.3)] + [box((x + s * w * 0.27, y, z), (0.04, h + 0.014, d + 0.014), strap, 0.008) for s in (-1, 1)]


def smoke_tubes(center, side, count=3):
    x, y, z = center
    parts = [box((x, y, z), (0.06, 0.1, 0.3), gun, 0.012)]
    for i in range(count):
        at = Vector((x + side * 0.05, y + 0.02, z - 0.1 + i * 0.1))
        parts.append(drum(tuple(at + Vector((side * 0.06, 0.05, 0.05))), 0.04, 0.17, steel, (side * 0.6, 0.55, 0.55), 10, 0.01, black))
    return parts


def hatch(center, radius, color=paint, sides=14):
    x, y, z = center
    return [drum((x, y, z), radius + 0.05, 0.05, dark, (0, 1, 0), sides, 0.014), drum((x, y + 0.035, z), radius, 0.05, color, (0, 1, 0), sides, 0.018), tube([(x - 0.09, y + 0.06, z), (x - 0.07, y + 0.095, z), (x + 0.07, y + 0.095, z), (x + 0.09, y + 0.06, z)], 0.012, gun, 6)]


def periscope(center, yaw=0, width=0.17):
    x, y, z = center
    a = math.radians(yaw)
    fx, fz = math.sin(a), math.cos(a)
    return [box(center, (width, 0.11, 0.12), steel, 0.018, (0, yaw, 0)), box((x + fx * 0.058, y + 0.012, z + fz * 0.058), (width * 0.78, 0.055, 0.012), slit, 0.003, (0, yaw, 0))]


def antenna(foot, height, lean=0.12):
    x, y, z = foot
    return [drum((x, y + 0.03, z), 0.035, 0.07, black, (0, 1, 0), 8, 0.01), tube([(x, y + 0.05, z), (x, y + height * 0.5, z - lean * 0.3), (x, y + height, z - lean)], 0.007, gun, 4), drum((x, y + height, z - lean), 0.013, 0.03, black, (0, 1, 0), 6, 0.004)]


def inside_light(center, size=(0.3, 0.02, 0.07)):
    x, y, z = center
    return [box(center, (size[0] + 0.04, size[1] + 0.012, size[2] + 0.03), gun, 0.006), box((x, y - 0.014, z), size, 'PlasterCream', 0.004)]


def view(name, *args, **more):
    for m in bpy.data.materials: m.use_backface_culling = True
    eye_view(os.path.join(root, 'shots/modelos/%s.png' % name), *args, **more)


def photo(name, angles=(28, 95, 208, 318), pitch=16, size=760, tone='ClothOlive', only=None, zoom=1.0):
    for m in bpy.data.materials: m.use_backface_culling = True
    objects = [o for o in bpy.context.scene.objects if o.type == 'MESH' and (only is None or o.name in only)]
    hidden = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o not in objects]
    for o in hidden: o.hide_render = True
    preview(os.path.join(root, 'shots/modelos/%s.png' % name), angles=angles, pitch=pitch, size=size, objects=objects, zoom=zoom)
    for o in hidden: o.hide_render = False


def flags(*names): return any(n in sys.argv for n in names)
