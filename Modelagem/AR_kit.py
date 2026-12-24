from HELI_kit import *
import sys

args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
shots = os.path.join(root, 'shots', 'ar')


def subdivide(points, faces, tags, creases=(), levels=2):
    sharp = {tuple(sorted(e)) for e in creases}
    for _ in range(levels):
        centers = [sum((points[i] for i in f), Vector()) / len(f) for f in faces]
        edges, around = {}, [[] for _ in points]
        for n, f in enumerate(faces):
            for a, b in zip(f, f[1:] + f[:1]): edges.setdefault(tuple(sorted((a, b))), []).append(n)
            for i in f: around[i].append(n)
        linked = [[] for _ in points]
        for a, b in edges:
            linked[a].append(b)
            linked[b].append(a)
        fresh = []
        for i, p in enumerate(points):
            hard = [j for j in linked[i] if len(edges[tuple(sorted((i, j)))]) < 2 or tuple(sorted((i, j))) in sharp]
            n = len(linked[i])
            if len(hard) > 2: fresh.append(p.copy())
            elif len(hard) == 2: fresh.append((points[hard[0]] + points[hard[1]] + p * 6) / 8)
            else:
                face = sum((centers[k] for k in around[i]), Vector()) / len(around[i])
                mids = sum(((p + points[j]) / 2 for j in linked[i]), Vector()) / n
                fresh.append((face + mids * 2 + p * (n - 3)) / n)
        middle, harder = {}, set()
        for key, owners in edges.items():
            a, b = key
            middle[key] = len(fresh)
            if len(owners) < 2 or key in sharp:
                fresh.append((points[a] + points[b]) / 2)
                if key in sharp: harder |= {tuple(sorted((a, middle[key]))), tuple(sorted((b, middle[key])))}
            else: fresh.append((points[a] + points[b] + centers[owners[0]] + centers[owners[1]]) / 4)
        base = len(fresh)
        fresh += centers
        news, labels = [], []
        for n, f in enumerate(faces):
            for k, i in enumerate(f):
                news.append([i, middle[tuple(sorted((i, f[(k + 1) % len(f)])))], base + n, middle[tuple(sorted((i, f[k - 1])))]])
                labels.append(tags[n])
        points, faces, tags, sharp = fresh, news, labels, harder
    return points, faces, tags


def shape_ring(z, w, top, mid, bot, nt=2.0, nb=2.0, canopy=None):
    def spot(angle, power):
        a = math.radians(angle)
        s, c = math.sin(a), math.cos(a)
        x = w * abs(s) ** (2 / power)
        y = (top - mid if c >= 0 else mid - bot) * abs(c) ** (2 / power) * (1 if c >= 0 else -1)
        return (x, mid + y)
    low = [spot(a, nb) for a in (90, 118, 148, 180)]
    if canopy:
        cw, sill, ctop = canopy
        h = ctop - sill
        head = [(0, ctop), (cw * 0.56, ctop - h * 0.12), (cw * 0.93, sill + h * 0.52), (cw, sill)]
        edge = spot(66, nt)
        shoulder = [(max(edge[0], cw + 0.05), min(edge[1], sill - 0.03))]
    else:
        head = [spot(a, nt) for a in (0, 16, 32, 48)]
        shoulder = [spot(68, nt)]
    half = [(x, y, z) for x, y in head + shoulder + low]
    return half + [(-x, y, zz) for x, y, zz in reversed(half[1:-1])]


class Hull:
    def __init__(self, rings, zones, levels=2, creases=(), caps=True):
        count = len(rings[0])

        def shrink(ring):
            middle = sum((Vector(p) for p in ring), Vector()) / count
            return [tuple(middle + (Vector(p) - middle) * 0.5) for p in ring]

        full = ([shrink(rings[0])] + list(rings) + [shrink(rings[-1])]) if caps else list(rings)
        first = 1 if caps else 0
        points = [Vector(p) for ring in full for p in ring]
        faces, tags = [], []
        for i in range(len(full) - 1):
            for j in range(count):
                k = (j + 1) % count
                faces.append([i * count + j, i * count + k, (i + 1) * count + k, (i + 1) * count + j])
                tag = (i - first, j if j < count // 2 else count - 1 - j)
                tags.append((-1, tag[1]) if caps and i == 0 else (-2, tag[1]) if caps and i == len(full) - 2 else tag)
        if caps:
            faces.append(list(range(count))[::-1])
            faces.append([(len(full) - 1) * count + j for j in range(count)])
            tags += [(-1, -1), (-2, -1)]
        lines = []
        for i, k, j in creases:
            for a in range(i, k):
                for c in {j, (count - j) % count}: lines.append(((a + first) * count + c, (a + 1 + first) * count + c))
        points, faces, tags = subdivide(points, faces, tags, lines, levels)
        bm = bmesh.new()
        verts = [bm.verts.new(P(*p)) for p in points]
        self.zone = bm.faces.layers.string.new('zona')
        for f, tag in zip(faces, tags):
            face = bm.faces.new([verts[i] for i in f])
            face[self.zone] = zones(tag).encode()
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.normal_update()
        self.bm = bm
        self.solid = bm.copy()
        self.skin = BVHTree.FromBMesh(self.solid)

    def side_x(self, y, z, sign=1, lift=0.0):
        hit = self.skin.ray_cast(P(sign * 6, y, z), P(-sign, 0, 0))
        return U(hit[0]).x + sign * lift if hit[0] is not None else 0.0

    def top_y(self, x, z, lift=0.0):
        hit = self.skin.ray_cast(P(x, 9, z), Vector((0, 0, -1)))
        return U(hit[0]).y + lift if hit[0] is not None else 0.0

    def low_y(self, x, z, lift=0.0):
        hit = self.skin.ray_cast(P(x, -6, z), Vector((0, 0, 1)))
        return U(hit[0]).y - lift if hit[0] is not None else 0.0

    def near(self, point):
        hit = self.skin.find_nearest(P(*point))
        return U(hit[0]), U(hit[1])

    def recolor(self, test, color):
        for face in self.bm.faces:
            c = U(face.calc_center_median())
            if test(face[self.zone].decode(), c, U(face.normal)): face[self.zone] = color.encode()

    def inset(self, name, thickness, color, depth=0.0):
        picked = [f for f in self.bm.faces if f[self.zone] == name.encode()]
        if not picked: return
        ring = bmesh.ops.inset_region(self.bm, faces=picked, thickness=thickness, depth=depth, use_even_offset=True, use_boundary=True)
        for f in ring['faces']: f[self.zone] = color.encode()
        self.bm.normal_update()

    def emit(self, part, test, color=None, shift=0.0, flip=False, angle=40):
        bm = bmesh.new()
        index, used = {}, []
        for f in self.bm.faces:
            name = f[self.zone].decode()
            if not test(name, U(f.calc_center_median())): continue
            tone = color or name
            if tone not in used: used.append(tone)
            for v in f.verts:
                if v not in index: index[v] = bm.verts.new(v.co - v.normal * shift)
            ring = [index[v] for v in f.verts]
            made = bm.faces.new(ring[::-1] if flip else ring)
            made.material_index = used.index(tone)
        bm.normal_update()
        if used: part.absorb(bm, used, angle=angle)

    def rim(self, part, test, color, depth=0.045):
        bm = bmesh.new()
        picked = {f for f in self.bm.faces if test(f[self.zone].decode(), U(f.calc_center_median()))}
        for e in self.bm.edges:
            mine = [f for f in e.link_faces if f in picked]
            if len(mine) != 1 or len(e.link_faces) != 2: continue
            a, b = e.verts
            if next(iter(l for l in mine[0].loops if l.edge == e)).vert != a: a, b = b, a
            bm.faces.new([bm.verts.new(a.co), bm.verts.new(a.co - a.normal * depth), bm.verts.new(b.co - b.normal * depth), bm.verts.new(b.co)])
        bm.normal_update()
        part.absorb(bm, [color], angle=60)

    def wall(self, part, z, color, ahead=True, base=None, gap=0.02, center=None, top=None):
        bm = bmesh.new()
        rows = []
        for k in range(28):
            angle = 2 * math.pi * k / 28
            aim = Vector((math.cos(angle), math.sin(angle), 0))
            start = Vector((0, center, z))
            hit = self.skin.ray_cast(P(*start), P(*aim))
            reach = (U(hit[0]) - start).length - gap
            spot = start + aim * reach
            if base is not None: spot.y = max(spot.y, base)
            if top is not None: spot.y = min(spot.y, top)
            rows.append(bm.verts.new(P(*spot)))
        bm.faces.new(rows)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.001)
        bm.normal_update()
        for f in bm.faces:
            if (U(f.normal).z > 0) != ahead: f.normal_flip()
        part.absorb(bm, [color])

    def floor(self, part, y, zs, color, gap=0.03):
        bm = bmesh.new()
        line = [(abs(self.side_x(y, z)) - gap, z) for z in zs]
        ring = [bm.verts.new(P(x, y, z)) for x, z in line] + [bm.verts.new(P(-x, y, z)) for x, z in reversed(line)]
        face = bm.faces.new(ring)
        bm.normal_update()
        if face.normal.z < 0: face.normal_flip()
        part.absorb(bm, [color])

    def ribbon(self, part, line, width, color, lift=0.004, along=None):
        bm = bmesh.new()
        rows = []
        spots = [self.near(p) for p in line]
        for i, (at, n) in enumerate(spots):
            a, b = spots[max(i - 1, 0)][0], spots[min(i + 1, len(spots) - 1)][0]
            side = (b - a).cross(n).normalized()
            rows.append([bm.verts.new(P(*(at + side * s * width / 2 + n * lift))) for s in (-1, 1)])
        for a, b in zip(rows, rows[1:]): bm.faces.new((a[0], a[1], b[1], b[0]))
        bm.normal_update()
        want = spots[0][1]
        if sum(U(f.normal).dot(self.near(U(f.calc_center_median()))[1]) for f in bm.faces) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
        part.absorb(bm, [color], angle=60)

    def decal(self, part, outline, color, sign, lift=0.006, axis='x', cuts=2, fine=None):
        bm = bmesh.new()
        ring = [bm.verts.new((u, v, 0)) for u, v in outline]
        bm.faces.new(ring)
        bmesh.ops.triangulate(bm, faces=bm.faces)
        for _ in range(7 if fine else cuts):
            long = [e for e in bm.edges if e.calc_length() > (fine or 0.09)]
            if not long: break
            bmesh.ops.subdivide_edges(bm, edges=long, cuts=1)
            bmesh.ops.triangulate(bm, faces=bm.faces)
        for v in bm.verts:
            u, h = v.co.x, v.co.y
            if axis == 'x': v.co = P(self.side_x(h, u, sign, lift), h, u)
            else: v.co = P(h, self.top_y(h, u, lift) if sign > 0 else self.low_y(h, u, lift), u)
        bm.normal_update()
        total = sum((U(f.normal).x if axis == 'x' else U(f.normal).y) for f in bm.faces)
        if total * sign < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
        part.absorb(bm, [color], angle=70)


profile = [(0.0, 0.0), (0.05, 0.22), (0.16, 0.4), (0.38, 0.5), (0.62, 0.43), (0.8, 0.28), (1.0, 0.05)]


def height_at(t):
    for (a, ha), (b, hb) in zip(profile, profile[1:]):
        if t <= b: return ha + (hb - ha) * (t - a) / (b - a)
    return profile[-1][1]


def foil(part, sections, color, start=0.0, end=1.0, bands=None, edge=None, angle=24):
    bm = bmesh.new()
    marks = [start] + [t for t, _ in profile if start + 0.02 < t < end - 0.02] + [end]
    rings = []
    for lead, trail, thick, up in sections:
        lead, trail, up = Vector(lead), Vector(trail), Vector(up).normalized()
        high = [lead.lerp(trail, t) + up * height_at(t) * thick for t in marks]
        low = [lead.lerp(trail, t) - up * height_at(t) * thick for t in reversed(marks)]
        ring = high + [p for p, t in zip(low, reversed(marks)) if height_at(t) > 0]
        rings.append([bm.verts.new(P(*p)) for p in ring])
    names = [color]

    def slot(name):
        if name not in names: names.append(name)
        return names.index(name)

    count = len(rings[0])
    for i, (a, b) in enumerate(zip(rings, rings[1:])):
        for k in range(count):
            face = bm.faces.new((a[k], a[(k + 1) % count], b[(k + 1) % count], b[k]))
            tone = bands.get(i, color) if bands else color
            if edge and start == 0.0 and k in (0, count - 1): tone = edge
            face.material_index = slot(tone)
    bm.faces.new(rings[0]).material_index = slot(bands.get(0, color) if bands else color)
    bm.faces.new(rings[-1]).material_index = slot(bands.get(len(rings) - 2, color) if bands else color)
    part.absorb(closed(bm), names, angle=angle)


def flat(x, y, lead, trail, thick, tilt=0.0):
    a = math.radians(tilt)
    return ((x, y, lead), (x, y, trail), thick, (-math.sin(a), math.cos(a), 0))


def mirrored(sections):
    return [((-l[0], l[1], l[2]), (-t[0], t[1], t[2]), h, (-u[0], u[1], u[2])) for l, t, h, u in sections]


def slab(part, outline, y, thick, color, bevel=0.012, slope=None):
    bend = slope or (lambda x, z: 0.0)
    plate(part, outline, thick, color, lambda v: Vector((v.x, y + v.z + bend(v.x, v.y), v.y)), bevel)


def scoop(part, rings, color, lip, inner='Black', deep=0.7, wall=0.03, seg=1, tunnel='Soot', angle=36):
    count = len(rings[0])
    bm = bmesh.new()
    rows = [[bm.verts.new(P(*p)) for p in ring] for ring in rings]
    for i, (a, b) in enumerate(zip(rows, rows[1:])):
        for k in range(count):
            face = bm.faces.new((a[k], a[(k + 1) % count], b[(k + 1) % count], b[k]))
            face.material_index = 1 if i == 0 else 0
    front = [Vector(p) for p in rings[0]]
    middle = sum(front, Vector()) / count
    ahead = (sum((Vector(p) for p in rings[0]), Vector()) / count - sum((Vector(p) for p in rings[1]), Vector()) / count).normalized()
    mouth = []
    for p in front:
        way = (middle - p)
        mouth.append(p + way.normalized() * min(wall, way.length * 0.5))
    inside = [bm.verts.new(P(*p)) for p in mouth]
    back = [bm.verts.new(P(*(middle + (p - middle) * 0.82 - ahead * deep))) for p in mouth]
    for k in range(count):
        bm.faces.new((rows[0][(k + 1) % count], rows[0][k], inside[k], inside[(k + 1) % count])).material_index = 1
        bm.faces.new((inside[(k + 1) % count], inside[k], back[k], back[(k + 1) % count])).material_index = 2
    bm.faces.new(back).material_index = 3
    bm.faces.new(rows[-1]).material_index = 0
    part.absorb(closed(bm), [color, lip, tunnel, inner], angle=angle)


def nozzle(part, at, radius, length, seg=16, metal='MetalDark', dark='Soot', pitch=0.0):
    axis = (0, math.sin(math.radians(pitch)), -math.cos(math.radians(pitch)))
    lathe(part, at, [(radius * 0.98, -0.1), (radius * 1.05, 0.02, 'MetalPlateDark'), (radius * 1.05, 0.1, 'MetalPlateDark'), (radius * 1.0, 0.12, metal), (radius * 0.9, length * 0.6, metal), (radius * 0.76, length, metal), (radius * 0.7, length, 'MetalPlateDark'), (radius * 0.8, length * 0.5, dark), (radius * 0.74, 0.02, dark), (radius * 0.4, 0.0, 'Ember'), (0.0, 0.0, 'Black')], metal, axis, seg, 16, capped=False)
    for k in range(seg):
        a = 2 * math.pi * (k + 0.5) / seg
        d = Vector((math.cos(a), math.sin(a), 0))
        start = Vector(at) + d * radius * 1.0 + Vector((0, 0, -0.13))
        end = Vector(at) + d * radius * 0.775 + Vector((0, 0, -length + 0.02))
        tube(part, [start, end], 0.012, 'MetalPlateDark', 4)


def flame(name, at, radius, length):
    part = Part(name, at)
    lathe(part, at, [(radius * 0.62, 0.0), (radius * 0.7, length * 0.12), (radius * 0.44, length * 0.55), (0.0, length)], 'Fire', (0, 0, -1), 10)
    lathe(part, at, [(radius * 0.4, -0.02), (radius * 0.46, length * 0.1), (radius * 0.24, length * 0.4), (0.0, length * 0.72)], 'Flash', (0, 0, -1), 8)
    return part.build()


def tire(part, at, radius, width, rim='MetalLight'):
    half = width / 2
    lathe(part, Vector(at) - Vector((half, 0, 0)), [(0.0, 0.03), (radius * 0.55, 0.03), (radius * 0.6, 0.0, 'Rubber'), (radius * 0.9, 0.0, 'Rubber'), (radius, half * 0.4, 'Rubber'), (radius, width - half * 0.4, 'Rubber'), (radius * 0.9, width, 'Rubber'), (radius * 0.6, width, 'Rubber'), (radius * 0.55, width - 0.03, rim), (0.0, width - 0.03, rim)], rim, (1, 0, 0), 16, 30, capped=False)
    for s in (-1, 1): lathe(part, Vector(at) + Vector((s * (half - 0.03), 0, 0)), [(radius * 0.22, 0), (radius * 0.2, 0.025), (0.0, 0.03)], 'MetalDark', (s, 0, 0), 8)


def leg(name, hinge, wheel, radius, width, color, twin=False, door=None, brace=None):
    part = Part(name, hinge)
    hinge, wheel = Vector(hinge), Vector(wheel)
    knee = Vector((wheel.x, wheel.y + radius + 0.12, wheel.z))
    tube(part, [hinge, hinge.lerp(knee, 0.62)], 0.055, 'White', 8)
    tube(part, [hinge.lerp(knee, 0.55), knee], 0.036, 'MetalLight', 8)
    if brace: tube(part, [Vector(brace), hinge.lerp(knee, 0.6)], 0.026, 'White', 6)
    if twin:
        tube(part, [knee, wheel], 0.034, 'MetalLight', 8)
        for s in (-1, 1): tire(part, wheel + Vector((s * (width * 0.5 + 0.045), 0, 0)), radius, width)
        tube(part, [wheel - Vector((width * 0.6, 0, 0)), wheel + Vector((width * 0.6, 0, 0))], 0.03, 'MetalDark', 6)
    else:
        for s in (-1, 1):
            tube(part, [knee + Vector((s * 0.02, 0.0, 0)), knee + Vector((s * (width / 2 + 0.035), -0.05, 0)), wheel + Vector((s * (width / 2 + 0.035), 0, 0))], 0.022, 'MetalLight', 6)
        tire(part, wheel, radius, width)
    if door:
        center, size, turned = door
        block(part, center, size, color, 0.012, turned)
    return part.build()


def missile(part, at, length=1.9, radius=0.075, body='White', nose='MetalDark', fin='MetalPlate', band='Hazard'):
    at = Vector(at)
    r = radius
    lathe(part, at + Vector((0, 0, -length / 2)), [(0.0, 0.02), (r * 0.7, 0.02, 'Black'), (r * 0.92, 0.0, 'MetalDark'), (r, 0.05, body), (r, length * 0.52, body), (r * 1.02, length * 0.522, band), (r * 1.02, length * 0.56, band), (r, length * 0.562, body), (r, length * 0.8, body), (r * 0.96, length * 0.83, nose), (r * 0.72, length * 0.93, nose), (r * 0.3, length * 0.985, nose), (0.0, length, nose)], body, (0, 0, 1), 10, 34, capped=False)
    for k in range(4):
        a = math.radians(45 + 90 * k)
        d = Vector((math.cos(a), math.sin(a), 0))
        n = Vector((-math.sin(a), math.cos(a), 0))
        back, front = at.z - length / 2, at.z + length * 0.2
        foil(part, [((at + d * r * 0.8).to_tuple()[:2] + (back + 0.42,), (at + d * r * 0.8).to_tuple()[:2] + (back + 0.04,), 0.022, n), ((at + d * r * 2.7).to_tuple()[:2] + (back + 0.2,), (at + d * r * 2.7).to_tuple()[:2] + (back + 0.03,), 0.014, n)], fin)
        foil(part, [((at + d * r * 0.8).to_tuple()[:2] + (front + 0.2,), (at + d * r * 0.8).to_tuple()[:2] + (front,), 0.02, n), ((at + d * r * 2.1).to_tuple()[:2] + (front + 0.06,), (at + d * r * 2.1).to_tuple()[:2] + (front,), 0.012, n)], fin)


def bomb(part, at, length=1.5, radius=0.17, body='ClothOlive', nose='MetalPlateDark', band='Hazard'):
    at = Vector(at)
    r = radius
    lathe(part, at + Vector((0, 0, -length / 2)), [(0.0, 0.1), (r * 0.34, 0.1, body), (r * 0.42, 0.14, body), (r * 0.78, length * 0.3, body), (r, length * 0.48, body), (r * 1.0, length * 0.6, body), (r * 0.97, length * 0.66, band), (r * 0.93, length * 0.71, band), (r * 0.74, length * 0.84, body), (r * 0.4, length * 0.94, nose), (r * 0.2, length, nose), (0.0, length, nose)], body, (0, 0, 1), 14, 36, capped=False)
    for k in range(4):
        a = math.radians(45 + 90 * k)
        d = Vector((math.cos(a), math.sin(a), 0))
        n = Vector((-math.sin(a), math.cos(a), 0))
        back = at.z - length / 2
        foil(part, [((at + d * r * 0.3).to_tuple()[:2] + (back + 0.52,), (at + d * r * 0.3).to_tuple()[:2] + (back + 0.02,), 0.03, n), ((at + d * r * 1.25).to_tuple()[:2] + (back + 0.3,), (at + d * r * 1.25).to_tuple()[:2] + (back,), 0.022, n)], body)
    ring = [(at.x + math.cos(2 * math.pi * k / 16) * r * 1.02, at.y + math.sin(2 * math.pi * k / 16) * r * 1.02) for k in range(17)]
    tube(part, [(x, y, at.z - length / 2 + 0.09) for x, y in ring], 0.02, body, 5, caps=False)


def lounge(inside, x, y, z, wide=0.5, tall=0.78, cushion='ClothOlive', shell='MetalPlateDark'):
    lean = turn(pitch=-13)
    block(inside, (x, y - 0.13, z + 0.08), (wide, 0.12, 0.5), shell, 0.03)
    block(inside, (x, y - 0.055, z + 0.09), (wide - 0.08, 0.06, 0.44), cushion, 0.025, seg=2)
    back = Vector((x, y + 0.26, z - 0.27))
    block(inside, back, (wide, tall, 0.11), shell, 0.03, lean)
    block(inside, back + lean @ Vector((0, -0.02, 0.065)), (wide - 0.12, tall - 0.12, 0.05), cushion, 0.022, lean, seg=2)
    for s in (-1, 1): block(inside, back + lean @ Vector((s * 0.12, 0.0, 0.096)), (0.05, tall - 0.2, 0.014), 'CharStrap', 0.004, lean)
    block(inside, back + lean @ Vector((0, tall * 0.62, 0.02)), (0.32, 0.22, 0.14), shell, 0.035, lean, seg=2)
    block(inside, back + lean @ Vector((0, tall * 0.62, 0.1)), (0.22, 0.13, 0.04), 'CharLeatherDark', 0.016, lean)
    for s in (-1, 1):
        loop = [back + lean @ Vector((s * 0.1 + dx, tall * 0.76 + dy, 0.03)) for dx, dy in ((-0.05, 0), (-0.04, 0.07), (0.04, 0.07), (0.05, 0))]
        tube(inside, loop, 0.014, 'Hazard', 5)
    tube(inside, [(x - 0.07, y - 0.02, z + 0.33), (x - 0.05, y + 0.06, z + 0.345), (x + 0.05, y + 0.06, z + 0.345), (x + 0.07, y - 0.02, z + 0.33)], 0.013, 'Hazard', 5)


def desk(inside, screen, x, y, z, wide, pitch=18, hood=True, color='CharLens', glassy=None, radar=True):
    face = turn(pitch=pitch)
    base = Vector((x, y, z))

    def on(a, b, c=0.0): return base + face @ Vector((a, b, c))

    block(inside, on(0, 0, 0.07), (wide, 0.36, 0.14), 'ClothBlack', 0.03, face, seg=2)
    if hood: block(inside, base + Vector((0, 0.2, 0.06)), (wide + 0.03, 0.045, 0.34), color, 0.02, seg=2)
    out = face @ Vector((0, 0, -1))
    size = min(0.17, wide * 0.27)
    for s in (-1, 1):
        cx = s * (wide / 2 - size * 0.62)
        block(inside, on(cx, 0.05, -0.006), (size + 0.03, size + 0.03, 0.02), 'MetalPlateDark', 0.006, face)
        block(inside, on(cx, 0.05, -0.012), (size, size, 0.018), 'Black', 0.004, face)
        for k in range(4): block(inside, on(cx + (k - 1.5) * size * 0.24, 0.05 - size * 0.5 - 0.022, -0.01), (0.016, 0.012, 0.012), 'MetalPlate', 0.003, face)
    cx = -(wide / 2 - size * 0.62)
    if radar:
        for k, r in enumerate((0.44, 0.27)): lathe(screen, on(cx, 0.05, -0.0225), [(size * r, 0), (size * r, 0.002), (size * r - 0.005, 0.002), (size * r - 0.005, 0)], 'LeafLight', out, 14, capped=False)
        block(screen, on(cx, 0.05, -0.023), (0.004, size * 0.86, 0.002), 'LeafLight', 0, face, smooth=False)
        block(screen, on(cx, 0.05, -0.023), (size * 0.86, 0.004, 0.002), 'LeafLight', 0, face, smooth=False)
        block(screen, on(cx + size * 0.2, 0.05 + size * 0.18, -0.024), (0.014, 0.014, 0.002), 'Hazard', 0, face, smooth=False)
        cx = -cx
        for k in range(5): block(screen, on(cx, 0.05 + (k - 2) * size * 0.17, -0.023), (size * (0.72 - (k % 2) * 0.28), 0.007, 0.002), 'Electric' if k != 2 else 'Hazard', 0, face, smooth=False)
    for k in range(3):
        lathe(inside, on((k - 1) * 0.085, -0.09, 0.0), [(0.034, 0), (0.034, 0.012), (0.03, 0.016), (0.0, 0.016)], 'Black', out, 12)
        block(inside, on((k - 1) * 0.085 + 0.006, -0.084, -0.018), (0.005, 0.026, 0.003), 'White', 0, face @ turn(roll=-25 * k), smooth=False)
    block(inside, on(0, 0.05, -0.004), (max(0.06, wide - 2 * size - 0.09), 0.15, 0.018), 'MetalPlateDark', 0.005, face)
    for k in range(3): block(inside, on(0, 0.005 + k * 0.045, -0.016), (max(0.04, wide - 2 * size - 0.13), 0.02, 0.012), ('Red', 'Hazard', 'MetalPlate')[k], 0.003, face)
    if glassy:
        block(inside, base + Vector((0, 0.235, 0.0)), (0.16, 0.05, 0.12), 'MetalDark', 0.012)
        for s in (-1, 1): block(inside, base + Vector((s * 0.082, 0.31, 0.01)), (0.012, 0.15, 0.07), 'MetalDark', 0.003, turn(pitch=30))
        block(glassy, base + Vector((0, 0.325, 0.0)), (0.15, 0.004, 0.17), 'Glass', 0, turn(pitch=-58), smooth=False)
        for a, b in ((0.05, 0.002), (0.002, 0.05)): block(screen, base + Vector((0, 0.33, 0.0)), (a, 0.003, b), 'LeafLight', 0, turn(pitch=-58), smooth=False)


def handle(name, base, tilt=0.0, tall=0.34, lean=(0, 0)):
    part = Part(name, base)
    base = Vector(base)
    top = base + Vector((lean[0], tall, lean[1]))
    lathe(part, base, [(0.06, 0), (0.04, 0.03), (0.02, 0.05)], 'Rubber', seg=10)
    tube(part, [base, base.lerp(top, 0.6)], 0.016, 'MetalLight', 6)
    tube(part, [base.lerp(top, 0.5), top], [0.026, 0.024], 'Black', 8)
    lathe(part, top, [(0.026, 0), (0.03, 0.016), (0.0, 0.036)], 'Black', seg=8)
    block(part, top + Vector((0, 0.0, -0.028)), (0.018, 0.016, 0.014), 'Red', 0.004)
    return part.build()


def lamp(name, at, color, axis, size=1.0):
    part = Part(name)
    lathe(part, at, [(0.045 * size, 0), (0.045 * size, 0.02 * size), (0.03 * size, 0.05 * size), (0.0, 0.06 * size)], color, axis, 8)
    return part.build()


def antiglare(hull, part, back, front, wide, narrow, color='ClothBlack', lift=0.009):
    half = [(back, wide), (front - 0.10, narrow), (front - 0.03, narrow * 0.82), (front, narrow * 0.5)]
    hull.decal(part, half + [(z, -x) for z, x in reversed(half)], color, 1, lift, 'y', fine=0.09)


def roundel(put, u, v, r):
    for size, tone, lift in ((1.0, 'ClothNavy', 0.007), (0.74, 'White', 0.011), (0.46, 'Hazard', 0.015)):
        put([(u + math.cos(2 * math.pi * k / 18) * r * size, v + math.sin(2 * math.pi * k / 18) * r * size) for k in range(18)], tone, lift)


def cull():
    for material in bpy.data.materials: material.use_backface_culling = True


def pose(views, name, which=None, fov=None, size=(960, 540)):
    cull()
    out = os.path.join(shots, name)
    os.makedirs(out, exist_ok=True)
    pane = bpy.data.materials.get('Glass')
    if pane:
        shader = next(n for n in pane.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
        shader.inputs['Alpha'].default_value = 0.25
        pane.surface_render_method = 'BLENDED'
    for key, view in views.items():
        if which and key not in which: continue
        shoot(os.path.join(out, key + '.png'), *view, size=size)
        print('FOTO', key)


def ramp(value, marks):
    for (a, ha), (b, hb) in zip(marks, marks[1:]):
        if value <= b or (b, hb) == marks[-1]: return ha + (hb - ha) * (value - a) / (b - a)


def shrink(parts, wide, long, tall, rigid):
    def spot(v):
        x, y, z = v
        side = -1 if x < 0 else 1
        back = 1 - min(1, max(0, (z - tall[0]) / tall[1]))
        return Vector((side * ramp(abs(x), wide), y + (ramp(y, tall[2]) - y) * back, ramp(z, long)))

    moved = {}
    for obj in parts:
        old = U(obj.location)
        new = spot(old)
        moved[obj.name] = (old, new)
        if obj.type == 'MESH' and obj.name not in rigid:
            for vertex in obj.data.vertices: vertex.co = P(*(spot(old + U(vertex.co)) - new))
            obj.data.update()
        obj.location = P(*new)
    for obj in parts:
        leader = rigid.get(obj.name)
        if not leader: continue
        old, new = moved[leader]
        obj.location = P(*(new + moved[obj.name][0] - old))


def report(parts):
    total = 0
    for obj in parts:
        if obj.type != 'MESH': continue
        count = sum(len(p.vertices) - 2 for p in obj.data.polygons)
        total += count
        corners = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
        low = [min(U(c)[i] for c in corners) for i in range(3)]
        high = [max(U(c)[i] for c in corners) for i in range(3)]
        print('%-14s %6d t  x %.2f..%.2f  y %.2f..%.2f  z %.2f..%.2f' % (obj.name, count, low[0], high[0], low[1], high[1], low[2], high[2]))
    print('TOTAL', total)
