from ilhado_blender import *
import bmesh, sys


def P(x, y, z): return Vector((-x, -z, y))


class Shape:
    def __init__(self, name, pivot=(0, 0, 0)):
        self.name, self.bm, self.colors, self.pivot = name, bmesh.new(), [], P(*pivot)

    def slot(self, color):
        if color not in self.colors: self.colors.append(color)
        return self.colors.index(color)

    def vert(self, p): return self.bm.verts.new(p - self.pivot)

    def face(self, corners, color, outward=None, smooth=True):
        corners = [c for i, c in enumerate(corners) if c not in corners[:i]]
        if len(corners) < 3: return
        f = self.bm.faces.new(corners)
        f.material_index, f.smooth = self.slot(color), smooth
        f.normal_update()
        if outward is not None and f.normal.dot(outward) < 0: f.normal_flip()

    def poly(self, points, color, outward, smooth=False): self.face([self.vert(p) for p in points], color, outward, smooth)

    def build(self, angle=38):
        limit = math.radians(angle)
        self.bm.normal_update()
        for edge in self.bm.edges:
            if len(edge.link_faces) != 2 or edge.calc_face_angle(0.0) > limit: edge.smooth = False
        mesh = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(mesh)
        self.bm.free()
        for color in self.colors: mesh.materials.append(swatch(color))
        obj = bpy.data.objects.new(self.name, mesh)
        obj.location = self.pivot
        bpy.context.scene.collection.objects.link(obj)
        return obj


def mark(name, x, y, z):
    obj = bpy.data.objects.new(name, None)
    obj.location = P(x, y, z)
    bpy.context.scene.collection.objects.link(obj)


def middle(points): return sum(points, Vector()) / len(points)


def tube(s, points, radius, color, sides=6, tip=None):
    rings = []
    for i, p in enumerate(points):
        ahead = (points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)]).normalized()
        side = ahead.cross(Vector((0.3, 0.9, 0.31))).normalized()
        over = ahead.cross(side)
        r = radius if tip is None else radius + (tip - radius) * i / (len(points) - 1)
        rings.append([p + (side * math.cos(a) + over * math.sin(a)) * r for a in (2 * math.pi * k / sides for k in range(sides))])
    skin(s, rings, points, lambda i, k: color, sides > 4)
    s.poly(rings[0], color, points[0] - points[1])
    s.poly(rings[-1], color, points[-1] - points[-2])


def skin(s, rings, centers, paint, smooth=True, skip=None):
    verts = [[s.vert(p) for p in ring] for ring in rings]
    n = len(rings[0])
    for i in range(len(rings) - 1):
        core = (centers[i] + centers[i + 1]) / 2
        for k in range(n):
            if skip and skip(i, k): continue
            quad = [verts[i][k], verts[i][(k + 1) % n], verts[i + 1][(k + 1) % n], verts[i + 1][k]]
            s.face(quad, paint(i, k), middle([v.co for v in quad]) - (core - s.pivot), smooth)


def box(s, center, half, color, bevel=0.0, turn=None):
    turn = turn or Matrix.Identity(3)
    c = P(*center)
    def at(x, y, z): return c + P(*(turn @ Vector((x, y, z))))
    hx, hy, hz = half
    if bevel <= 0:
        for axis in range(3):
            for sign in (-1, 1):
                corners = []
                for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                    v = [0, 0, 0]
                    v[axis], v[(axis + 1) % 3], v[(axis + 2) % 3] = sign, a, b
                    corners.append(at(v[0] * hx, v[1] * hy, v[2] * hz))
                s.poly(corners, color, middle(corners) - c)
        return
    b = bevel
    h = (hx, hy, hz)
    for axis in range(3):
        u, w = (axis + 1) % 3, (axis + 2) % 3
        for sign in (-1, 1):
            corners = []
            for a, q in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                v = [0, 0, 0]
                v[axis], v[u], v[w] = sign * h[axis], a * (h[u] - b), q * (h[w] - b)
                corners.append(at(*v))
            s.poly(corners, color, middle(corners) - c)
        for a in (-1, 1):
            for q in (-1, 1):
                corners = []
                for e, swap in ((-1, 0), (1, 0), (1, 1), (-1, 1)):
                    v = [0, 0, 0]
                    v[axis] = e * (h[axis] - b)
                    v[u] = a * (h[u] - (b if swap else 0))
                    v[w] = q * (h[w] - (0 if swap else b))
                    corners.append(at(*v))
                s.poly(corners, color, middle(corners) - c)
    for x in (-1, 1):
        for y in (-1, 1):
            for z in (-1, 1):
                corners = [at(x * hx, y * (hy - b), z * (hz - b)), at(x * (hx - b), y * hy, z * (hz - b)), at(x * (hx - b), y * (hy - b), z * hz)]
                s.poly(corners, color, middle(corners) - c)


def lathe(s, base, axis, profile, sides, smooth=True):
    axis = P(*axis).normalized()
    side = axis.cross(Vector((0.3, 0.9, 0.31))).normalized()
    over = axis.cross(side)
    base = P(*base)
    rings, centers, paints = [], [], []
    for along, r, color in profile:
        centers.append(base + axis * along)
        rings.append([centers[-1] + (side * math.cos(a) + over * math.sin(a)) * max(r, 0.0005) for a in (2 * math.pi * k / sides for k in range(sides))])
        paints.append(color)
    for i in range(len(rings) - 1):
        a, b = rings[i], rings[i + 1]
        flat = abs(profile[i][0] - profile[i + 1][0]) < 1e-5
        way = axis * (1 if profile[i][1] > profile[i + 1][1] else -1) if flat else None
        va, vb = [s.vert(p) for p in a], [s.vert(p) for p in b]
        for k in range(sides):
            q = [va[k], va[(k + 1) % sides], vb[(k + 1) % sides], vb[k]]
            out = way if flat else middle([v.co for v in q]) - ((centers[i] + centers[i + 1]) / 2 - s.pivot)
            s.face(q, paints[i + 1], out, smooth and not flat)


ribs = 20
hull = [(11.6, 1.62, 0.12, 0.1), (11.3, 1.6, 0.55, 0.45), (10.6, 1.58, 1.02, 0.86), (9.7, 1.6, 1.42, 1.22), (8.9, 1.72, 1.66, 1.5), (8.1, 1.93, 1.84, 1.82), (7.2, 2.05, 1.92, 1.98), (5.0, 2.06, 1.95, 2.0), (2.6, 2.06, 1.95, 2.0), (0.2, 2.06, 1.95, 2.0), (-2.2, 2.06, 1.95, 2.0), (-3.8, 2.08, 1.93, 1.98), (-5.4, 2.36, 1.84, 1.72), (-7.0, 2.7, 1.66, 1.4), (-8.6, 3.02, 1.38, 1.06), (-10.2, 3.3, 0.98, 0.72), (-11.8, 3.52, 0.46, 0.36), (-12.4, 3.6, 0.1, 0.08)]


def section(z, cy, hw, hh, count=ribs, power=2.7):
    ring = []
    for k in range(count):
        a = 2 * math.pi * (k + 0.5) / count
        c, d = math.sin(a), math.cos(a)
        ring.append(P(math.copysign(abs(c) ** (2 / power), c) * hw, cy + math.copysign(abs(d) ** (2 / power), d) * hh, z))
    return ring


hatch = (11, 14)


def in_hatch(i, k): return hatch[0] <= i < hatch[1] and 8 <= k + 0.5 <= 12


def plane():
    s = Shape('Corpo')
    rings = [section(*h) for h in hull]
    centers = [P(0, h[1], h[0]) for h in hull]

    def paint(i, k):
        turn = abs(((k + 1) / ribs * 360 + 180) % 360 - 180)
        if i <= 1: return 'LeadGray'
        if i in (4, 5) and turn < 62: return 'VisorGlass'
        if turn > 142: return 'SteelGrayDark'
        if 80 < turn < 108: return 'AirlinerOrange'
        if turn >= 108: return 'SteelGrayLight'
        return 'Airliner'

    skin(s, rings, centers, paint, True, in_hatch)
    for sign in (-1, 1):
        for z in (6.2, 4.6, -1.0, -2.6):
            lathe(s, (sign * 1.9, 2.62, z), (sign, 0, 0), [(-0.1, 0.3, 'LeadGray'), (0.075, 0.3, 'LeadGray'), (0.075, 0.22, 'LeadGray'), (0.06, 0.0, 'VisorGlass')], 10)
        box(s, (sign * 1.95, 1.75, 6.35), (0.05, 0.86, 0.42), 'SteelGrayLight', 0.03)
        for y, z, length in ((3.1, 8.55, 0.7),):
            tube(s, [P(sign * 1.02, 2.7, 9.02), P(sign * 0.98, 3.46, 8.18)], 0.045, 'LeadGray', 5)
        ends = [(6.0, 0.7, 0.12, 0.1), (5.2, 0.66, 0.46, 0.44), (3.4, 0.62, 0.62, 0.62), (0.0, 0.62, 0.62, 0.62), (-2.0, 0.68, 0.46, 0.46), (-3.0, 0.8, 0.1, 0.1)]
        off = P(sign * 1.92, 0, 0)
        skin(s, [[p + off for p in section(z, cy, hw, hh, 12, 2.3)] for z, cy, hw, hh in ends], [P(sign * 1.92, cy, z) for z, cy, hw, hh in ends], lambda i, k: 'SteelGrayDark' if 3 <= k <= 8 else 'Airliner')
        for z in (2.9, 1.2):
            lathe(s, (sign * 1.72, 0.1, z), (sign, 0, 0), [(0, 0.02, 'Rubber'), (0, 0.46, 'Rubber'), (0.06, 0.52, 'Rubber'), (0.4, 0.52, 'Rubber'), (0.46, 0.46, 'Rubber'), (0.46, 0.24, 'Rubber'), (0.4, 0.2, 'SteelGrayLight'), (0.4, 0.0, 'SteelGrayLight')], 12)
    for x in (-0.24, 0.24): lathe(s, (x - 0.13, 0.06, 8.0), (1, 0, 0), [(0, 0.02, 'Rubber'), (0, 0.38, 'Rubber'), (0.05, 0.42, 'Rubber'), (0.21, 0.42, 'Rubber'), (0.26, 0.38, 'Rubber'), (0.26, 0.0, 'SteelGrayLight')], 12)
    tube(s, [P(0, 0.4, 8.0), P(0, 0.06, 8.0)], 0.09, 'SteelGrayDark', 6)

    def foil(stations, paint, profile=((1.0, 0.0), (0.93, 0.36), (0.7, 0.62), (0.38, 0.42), (0.0, 0.04), (0.38, -0.2), (0.75, -0.3), (0.95, -0.24)), stand=False):
        rings, cores = [], []
        for reach, y, front, chord, thick in stations:
            ring = [(reach, y + v * thick, front - (1 - u) * chord) for u, v in profile]
            if stand: ring = [(v * thick, reach, front - (1 - u) * chord) for u, v in profile]
            rings.append([P(*p) for p in ring])
            cores.append(middle(rings[-1]))
        skin(s, rings, cores, paint, True)
        for ring, way in ((rings[0], cores[0] - cores[1]), (rings[-1], cores[-1] - cores[-2])): s.poly(ring, paint(0 if ring is rings[0] else len(rings) - 2, 0), way)

    def wing_paint(i, k): return 'AirlinerOrange' if i == 5 else 'LeadGray' if k in (0, 7) else 'SteelGrayLight' if k in (4, 5, 6) else 'Airliner'
    for sign in (-1, 1):
        foil([(sign * 0.0, 3.98, 3.1, 3.9, 0.62), (sign * 1.6, 3.98, 3.1, 3.9, 0.62), (sign * 5.0, 4.02, 3.02, 3.6, 0.56), (sign * 8.6, 4.08, 2.75, 3.0, 0.46), (sign * 11.0, 4.13, 2.5, 2.5, 0.38), (sign * 12.2, 4.16, 2.36, 2.24, 0.34), (sign * 13.4, 4.18, 2.2, 1.9, 0.26), (sign * 13.8, 4.2, 1.95, 1.3, 0.1)], wing_paint)
        foil([(sign * 0.1, 3.62, -9.2, 2.5, 0.34), (sign * 2.6, 3.68, -9.5, 2.05, 0.28), (sign * 4.6, 3.72, -9.8, 1.6, 0.2), (sign * 4.95, 3.73, -10.05, 1.1, 0.06)], lambda i, k: 'AirlinerOrange' if i == 1 and False else 'LeadGray' if k in (0, 7) else 'Airliner')
    foil([(3.4, 0, -6.6, 5.2, 0.3), (4.4, 0, -8.2, 3.9, 0.34), (6.4, 0, -9.4, 3.0, 0.28), (8.0, 0, -10.3, 2.3, 0.22), (8.35, 0, -10.65, 1.7, 0.07)], lambda i, k: 'LeadGray' if k in (0, 7) else 'AirlinerOrange' if i in (1, 2) else 'Airliner', ((1.0, 0.0), (0.93, 0.36), (0.7, 0.52), (0.38, 0.4), (0.0, 0.03), (0.38, -0.4), (0.7, -0.52), (0.93, -0.36)), True)
    for index, x in enumerate((-8.4, -4.7, 4.7, 8.4)):
        y, z = 3.72, 4.6
        lathe(s, (x, y, z), (0, 0, -1), [(-0.1, 0.3, 'LeadGray'), (0, 0.46, 'SteelGrayLight'), (0.06, 0.56, 'AirlinerOrange'), (0.34, 0.63, 'AirlinerOrange'), (1.2, 0.66, 'Airliner'), (2.5, 0.52, 'Airliner'), (3.4, 0.3, 'Airliner'), (3.55, 0.12, 'LeadGray')], 14)
        box(s, (x, y + 0.2, z - 1.3), (0.3, 0.42, 1.2), 'Airliner', 0.08)
        lathe(s, (x, y - 0.34, z + 0.09), (0, 0, -1), [(0, 0.02, 'Black'), (-0.02, 0.22, 'Black'), (0.05, 0.28, 'LeadGray'), (0.6, 0.22, 'LeadGray')], 10)
        lathe(s, (x + (0.42 if x > 0 else -0.42), y - 0.22, z - 1.6), (0, -0.12, -1), [(0, 0.12, 'Rust'), (0.7, 0.12, 'Rust'), (0.7, 0.07, 'Black'), (0.5, 0.0, 'Black')], 8)
        mark('Eixo%d' % index, x, y, z + 0.14)
    zs = [-3.55, -9.0]
    inner = [(-1.9, 2.1, 1.62, 1.52), (-3.8, 2.12, 1.62, 1.54), (-6.2, 2.62, 1.5, 1.16), (-8.4, 3.05, 1.2, 0.8)]
    rings = [section(*h, 14, 4.0) for h in inner]
    verts = [[s.vert(p) for p in ring] for ring in rings]
    for i in range(3):
        core = (P(0, inner[i][1], inner[i][0]) + P(0, inner[i + 1][1], inner[i + 1][0])) / 2
        for k in range(14):
            if i > 0 and 5 <= k <= 7: continue
            quad = [verts[i][k], verts[i][(k + 1) % 14], verts[i + 1][(k + 1) % 14], verts[i + 1][k]]
            s.face(quad, 'SteelGrayDark' if 5 <= k <= 7 else 'OliveDark', core - middle([v.co for v in quad]), False)
    s.poly(rings[0], 'LeadGray', P(0, 0, -1))
    for sign in (-1, 1): box(s, (sign * 0.62, 0.64, -2.9), (0.05, 0.04, 0.95), 'Hazard')
    s.build()

    b = Shape('Brilho')
    for z in (-2.4, -3.9, -5.4): box(b, (0, 3.52 if z > -5 else 3.62, z), (0.5, 0.03, 0.09), 'Coin')
    b.build()

    pivot = (0, hull[hatch[0]][1] - hull[hatch[0]][3], hull[hatch[0]][0])
    r = Shape('Rampa', pivot)
    rings = [section(*h) for h in hull]
    lows = []
    for i in range(hatch[0], hatch[1] + 1):
        lows.append([rings[i][k] for k in range(8, 13)])
    lift = P(0, 0.1, 0)
    for i in range(len(lows) - 1):
        for k in range(4):
            quad = [lows[i][k], lows[i][k + 1], lows[i + 1][k + 1], lows[i + 1][k]]
            r.poly(quad, 'SteelGrayDark', P(0, -1, 0))
            r.poly([p + lift for p in quad], 'SteelGrayLight' if (i + k) % 2 else 'LeadGray', P(0, 1, 0))
        for k in (0, 4):
            quad = [lows[i][k], lows[i + 1][k], lows[i + 1][k] + lift, lows[i][k] + lift]
            r.poly(quad, 'Hazard', middle(quad) - middle([lows[i][2], lows[i + 1][2]]))
    for i, way in ((0, 1), (-1, -1)):
        for k in range(4):
            quad = [lows[i][k], lows[i][k + 1], lows[i][k + 1] + lift, lows[i][k] + lift]
            r.poly(quad, 'Hazard', P(0, 0, way))
    r.build()
    mark('Bagageiro', 0, 0.75, -3.4)

    h = Shape('Helice')
    lathe(h, (0, 0, -0.12), (0, 0, 1), [(0, 0.02, 'LeadGray'), (0, 0.3, 'LeadGray'), (0.2, 0.3, 'AirlinerOrange'), (0.42, 0.22, 'AirlinerOrange'), (0.6, 0.02, 'AirlinerOrange')], 12)
    for i in range(4):
        a = math.pi / 2 * i
        def at(along, across, deep): return P(math.cos(a) * along - math.sin(a) * across, math.sin(a) * along + math.cos(a) * across, deep)
        stations = [(0.24, 0.07, 0.05), (0.7, 0.15, 0.04), (1.35, 0.17, 0.03), (1.62, 0.15, 0.025), (1.86, 0.1, 0.015)]
        rings = [[at(l, w, t + w * 0.35), at(l, -w, t - w * 0.35), at(l, -w, -t - w * 0.35), at(l, w, -t + w * 0.35)] for l, w, t in stations]
        skin(h, rings, [middle(q) for q in rings], lambda i, k: 'Hazard' if i == 3 else 'LeadGray', False)
        h.poly(rings[-1], 'Hazard', at(1, 0, 0) - at(0, 0, 0))
    h.build()


def flat(s, frame, points, color, lift):
    origin, right, up, out = frame
    base = [origin + right * x + up * y + out * lift for x, y in points]
    s.poly(base, color, out)
    low = [p - out * (lift - 0.002) for p in base]
    for i in range(len(points)):
        j = (i + 1) % len(points)
        quad = [base[i], base[j], low[j], low[i]]
        s.poly(quad, color, middle(quad) - middle(base) + out * out.dot(middle(base) - middle(quad)))


def disc(radius, count=20, x=0, y=0): return [(x + math.cos(2 * math.pi * k / count) * radius, y + math.sin(2 * math.pi * k / count) * radius) for k in range(count)]


def bar(ax, ay, bx, by, wa, wb):
    d = Vector((bx - ax, by - ay)).normalized()
    n = Vector((-d.y, d.x))
    return [(ax + n.x * wa, ay + n.y * wa), (ax - n.x * wa, ay - n.y * wa), (bx - n.x * wb, by - n.y * wb), (bx + n.x * wb, by + n.y * wb)]


def emblem(s, frame, size, origin):
    ground = ['PlasterMint', 'ClothNavy', 'PlasterOchre', 'LichPurple'][origin]
    def put(points, color, lift): flat(s, frame, [(x * size, y * size) for x, y in points], color, lift)
    put(disc(1.0, 24), 'Canvas', 0.012)
    put(disc(0.88, 24), ground, 0.018)
    if origin == 0:
        put([(-0.62, -0.42), (-0.4, -0.6), (0.4, -0.6), (0.62, -0.42), (0.3, -0.3), (-0.3, -0.3)], 'Sand', 0.024)
        put(bar(-0.08, -0.38, 0.0, -0.05, 0.075, 0.06), 'BarkLight', 0.03)
        put(bar(0.0, -0.08, 0.1, 0.3, 0.06, 0.05), 'BarkLight', 0.03)
        for a, l in ((15, 0.52), (62, 0.44), (118, 0.44), (165, 0.55), (-28, 0.46), (208, 0.46)):
            c, d = math.cos(math.radians(a)), math.sin(math.radians(a))
            mx, my = 0.1 + c * l * 0.5, 0.3 + d * l * 0.5 + 0.06
            put([(0.1, 0.3), (mx + d * 0.09, my - c * 0.09), (0.1 + c * l, 0.3 + d * l - 0.06), (mx - d * 0.09, my + c * 0.09)], 'JungleLeafDark', 0.034 + (a % 7) * 0.0004)
    elif origin == 1:
        for i in range(6):
            a = math.pi / 3 * i + math.pi / 6
            c, d = math.cos(a), math.sin(a)
            put(bar(c * 0.06, d * 0.06, c * 0.72, d * 0.72, 0.05, 0.04), 'Snow', 0.026 + i * 0.0004)
            for turn in (-1, 1):
                b = a + turn * math.radians(48)
                put(bar(c * 0.4, d * 0.4, c * 0.4 + math.cos(b) * 0.26, d * 0.4 + math.sin(b) * 0.26, 0.04, 0.03), 'Snow', 0.03 + i * 0.0004)
        put(disc(0.13, 6), 'Ice', 0.034)
    elif origin == 2:
        put(disc(0.34, 16, 0.26, 0.26), 'ClothRed', 0.024)
        put([(-0.72, -0.4), (-0.5, -0.62), (0.5, -0.62), (0.72, -0.4), (0.35, -0.24), (-0.1, -0.34), (-0.4, -0.22)], 'DesertSandDark', 0.028)
        for points in (bar(-0.12, -0.45, -0.12, 0.42, 0.11, 0.1), bar(-0.12, -0.08, -0.42, -0.08, 0.07, 0.07), bar(-0.42, -0.14, -0.42, 0.2, 0.07, 0.06), bar(-0.12, -0.2, 0.2, -0.2, 0.07, 0.07), bar(0.2, -0.26, 0.2, 0.08, 0.07, 0.06)): put(points, 'CactusDark', 0.034)
    else:
        for points, color in (([(-0.02, -0.55), (-0.2, 0.12), (0.02, 0.68), (0.22, 0.12)], 'LumeCyan'), ([(0.0, -0.55), (0.02, 0.68), (0.22, 0.12)], 'LumeBlue'), ([(-0.12, -0.5), (-0.56, 0.02), (-0.5, 0.3), (-0.28, 0.12)], 'LumeViolet'), ([(0.12, -0.5), (0.3, 0.02), (0.52, 0.2), (0.54, -0.06)], 'LumeViolet')): put(points, color, 0.026 if color == 'LumeCyan' else 0.031 if color == 'LumeBlue' else 0.028)


width, depth, floor, brim, top = 1.12, 0.8, 0.16, 1.02, 1.36


def crate():
    s = Shape('Corpo')
    for x in (-0.82, 0, 0.82): box(s, (x, 0.07, 0), (0.12, 0.07, depth + 0.02), 'KhakiDark', 0.015)
    box(s, (0, 0.17, 0), (width + 0.02, 0.035, depth + 0.02), 'OliveDark', 0.01)
    t = 0.05
    for sign in (-1, 1):
        box(s, (0, (floor + brim) / 2 + 0.02, sign * (depth - t)), (width, (brim - floor) / 2 - 0.02, t), 'ClothOlive')
        box(s, (sign * (width - t), (floor + brim) / 2 + 0.02, 0), (t, (brim - floor) / 2 - 0.02, depth - 2 * t), 'ClothOlive')
        for x in (-0.38, 0.38): box(s, (x, 0.6, sign * (depth + 0.012)), (0.035, 0.38, 0.03), 'OliveDark', 0.012)
        box(s, (0, 0.98, sign * (depth + 0.01)), (width - 0.1, 0.04, 0.03), 'OliveDark', 0.012)
        box(s, (sign * (width + 0.01), 0.98, 0), (0.03, 0.04, depth - 0.1), 'OliveDark', 0.012)
        for z in (-1, 1):
            box(s, (sign * (width - 0.03), 0.6, z * (depth - 0.03)), (0.075, 0.44, 0.075), 'SteelGrayLight', 0.02)
            box(s, (sign * (width - 0.07), 0.27, z * (depth - 0.07)), (0.125, 0.1, 0.125), 'SteelGrayDark', 0.02)
            for y in (0.24, 0.45, 0.8):
                lathe(s, (sign * (width - 0.03), y, z * (depth + 0.03)), (0, 0, z), [(0, 0.026, 'LeadGray'), (0.03, 0.026, 'LeadGray'), (0.045, 0.012, 'LeadGray')], 6)
        for y in (0.62,):
            for z in (-0.52, 0.52): box(s, (sign * (width + 0.045), y, z), (0.03, 0.09, 0.03), 'SteelGrayDark', 0.01)
            tube(s, [P(sign * (width + 0.07), y, -0.52), P(sign * (width + 0.09), y, -0.4), P(sign * (width + 0.09), y, 0.4), P(sign * (width + 0.07), y, 0.52)], 0.025, 'Rope', 6)
    for x in (-0.62, 0.62):
        for sign in (-1, 1): box(s, (x, 0.58, sign * (depth + 0.03)), (0.055, 0.43, 0.014), 'Hazard')
        box(s, (x, 0.62, depth + 0.052), (0.075, 0.05, 0.02), 'SteelGrayLight', 0.01)
    box(s, (0, 0.62, -0.02), (width - 0.12, 0.012, depth - 0.12), 'OliveDark')
    box(s, (0, 0.62, depth + 0.05), (0.27, 0.21, 0.05), 'LeadGray', 0.025)
    box(s, (0, 0.6, depth + 0.102), (0.21, 0.12, 0.008), 'Black')
    box(s, (0, 0.785, depth + 0.1), (0.2, 0.018, 0.01), 'Hazard')
    for i in range(5): lathe(s, (-0.16 + i * 0.08, 0.665, depth + 0.104), (0, 0, 1), [(0, 0.032, 'SteelGrayLight'), (0.014, 0.032, 'SteelGrayLight'), (0.014, 0.024, 'SteelGrayLight')], 10)
    for i in range(2):
        for k in range(4): box(s, (-0.1 + k * 0.066, 0.58 - i * 0.055, depth + 0.112), (0.022, 0.018, 0.006), 'SteelGrayLight')
    for x in (-0.7, 0.7): tube(s, [P(x - 0.1, brim, -depth - 0.02), P(x + 0.1, brim, -depth - 0.02)], 0.035, 'SteelGrayDark', 8)
    box(s, (width - 0.03, 1.04, -depth - 0.06), (0.05, 0.1, 0.04), 'SteelGrayDark', 0.012)
    tube(s, [P(width - 0.03, 1.1, -depth - 0.06), P(width - 0.03, 1.6, -depth - 0.06)], 0.022, 'LeadGray', 6)
    lathe(s, (width - 0.03, 1.6, -depth - 0.06), (0, 1, 0), [(0, 0.02, 'LeadGray'), (0, 0.085, 'LeadGray'), (0.04, 0.085, 'LeadGray'), (0.04, 0.02, 'LeadGray')], 10)
    s.build()

    lid = Shape('Tampa', (0, brim, -depth))
    box(lid, (0, brim + 0.13, 0), (width + 0.03, 0.12, depth + 0.03), 'ClothOlive', 0.03)
    box(lid, (0, brim + 0.27, 0), (width - 0.14, 0.03, depth - 0.14), 'OliveDark', 0.02)
    for x in (-1, 1):
        for z in (-1, 1): box(lid, (x * (width - 0.06), brim + 0.14, z * (depth - 0.06)), (0.11, 0.13, 0.11), 'SteelGrayLight', 0.025)
        box(lid, (x * 0.62, brim + 0.306, 0), (0.055, 0.012, depth - 0.12), 'Hazard')
        for z in (-1, 1):
            box(lid, (x * 0.62, brim + 0.13, z * (depth + 0.04)), (0.055, 0.13, 0.014), 'Hazard')
            box(lid, (x * 0.62, brim + 0.27, z * (depth - 0.06)), (0.055, 0.014, 0.1), 'Hazard')
            lathe(lid, (x * (width - 0.06), brim + 0.27, z * (depth - 0.06)), (0, 1, 0), [(0, 0.05, 'LeadGray'), (0.04, 0.05, 'LeadGray'), (0.04, 0.0, 'LeadGray')], 8)
    box(lid, (0, brim + 0.12, depth + 0.045), (0.12, 0.1, 0.022), 'LeadGray', 0.012)
    lid.build()

    f = Shape('Conteudo')
    box(f, (0, 0.72, 0), (width - 0.13, 0.09, depth - 0.13), 'Hay')
    for x, z, w, d, h, color in ((-0.62, 0.3, 0.3, 0.2, 0.12, 'KhakiDark'), (-0.6, -0.3, 0.32, 0.26, 0.1, 'ClothOlive'), (0.66, 0.28, 0.25, 0.28, 0.13, 'LabWhite'), (0.1, -0.42, 0.24, 0.16, 0.12, 'ClothBrown')): box(f, (x, 0.8 + h, z), (w, h, d), color, 0.03)
    for sign, a in ((1, 0.12), (-1, -0.2)):
        turn = Matrix.Rotation(a, 3, 'Y')
        box(f, (0.08, 0.86, 0.16 + sign * 0.14), (0.42, 0.045, 0.05), 'LeadGray', 0.01, turn)
        box(f, (0.42, 0.84, 0.12 + sign * 0.16), (0.14, 0.07, 0.035), 'WoodDark', 0.01, turn)
    box(f, (0.66, 0.965 + 0.1, 0.28), (0.13, 0.003, 0.04), 'Red')
    box(f, (0.66, 0.965 + 0.101, 0.28), (0.04, 0.003, 0.13), 'Red')
    f.build()

    for color, name in (('Red', 'Vermelha'), ('LightBladeGreen', 'Verde')):
        for i in range(5):
            l = Shape('%s%d' % (name, i))
            lathe(l, (-0.16 + i * 0.08, 0.665, depth + 0.108), (0, 0, 1), [(0, 0.023, color), (0.012, 0.021, color), (0.02, 0.0, color)], 10)
            l.build()
        l = Shape('Farol' + name)
        lathe(l, (width - 0.03, 1.64, -depth - 0.06), (0, 1, 0), [(0, 0.075, color), (0.08, 0.075, color), (0.125, 0.05, color), (0.145, 0.0, color)], 12)
        l.build()
    right, up = P(1, 0, 0), P(0, 1, 0)
    for origin in range(4):
        e = Shape('Lado%d' % origin)
        for sign in (-1, 1): emblem(e, (P(sign * width, 0.6, 0), P(0, 0, sign), up, P(sign, 0, 0)), 0.3, origin)
        emblem(e, (P(0, 0.6, -depth), P(-1, 0, 0), up, P(0, 0, -1)), 0.3, origin)
        e.build()
        e = Shape('Topo%d' % origin, (0, brim, -depth))
        emblem(e, (P(0, brim + 0.3, 0), P(1, 0, 0), P(0, 0, 1), P(0, 1, 0)), 0.46, origin)
        e.build()


def chute():
    s = Shape('Velame')
    gores, rows = 16, 7
    radius, hem, crown = 4.3, 6.2, 2.9
    def at(k, row, inside=False):
        half = k % 2
        a = 2 * math.pi * k / (gores * 2)
        t = 0.09 + 0.91 * row / rows
        arc = t * math.radians(97)
        r = math.sin(arc) * radius * (1.0 if half else 0.93 + 0.03 * (1 - t))
        y = hem + crown * (math.cos(arc) + 0.12) / 1.12 + (0.0 if half else -0.05) - (0.0 if not half or row < rows else -0.24)
        if inside: r, y = r - 0.025, y - 0.03
        return P(math.cos(a) * r, y, math.sin(a) * r)
    heart = P(0, hem + 0.4, 0)
    count = gores * 2
    for inside in (False, True):
        grid = [[s.vert(at(k, row, inside)) for k in range(count)] for row in range(rows + 1)]
        for row in range(rows):
            for k in range(count):
                gore = (k // 2) % 4
                color = ['ClothOrange', 'Canvas', 'ClothRed', 'Canvas'][gore]
                if row == rows - 1: color = 'ClothOrange' if color == 'Canvas' else 'Canvas'
                quad = [grid[row][k], grid[row][(k + 1) % count], grid[row + 1][(k + 1) % count], grid[row + 1][k]]
                way = middle([v.co for v in quad]) - heart
                s.face(quad, color, -way if inside else way, True)
    s.build(70)
    c = Shape('Cordas')
    for k in range(0, gores * 2, 2):
        a = 2 * math.pi * k / (gores * 2)
        end = at(k, rows)
        tube(c, [P(math.cos(a) * 0.1, 0, math.sin(a) * 0.1), end], 0.014, 'Rope', 3)
    lathe(c, (0, -0.1, 0), (0, 1, 0), [(0, 0.0, 'SteelGrayLight'), (0, 0.13, 'SteelGrayLight'), (0.2, 0.13, 'SteelGrayLight'), (0.2, 0.0, 'SteelGrayLight')], 8)
    c.build()
    t = Shape('Tirantes')
    for x in (-1, 1):
        for z in (-1, 1): tube(t, [P(0, -0.06, 0), P(x * (width - 0.06), -1.5, z * (depth - 0.06))], 0.028, 'Hazard', 4)
    t.build()


def flare():
    s = Shape('Corpo')
    lathe(s, (0, 0, 0), (0, 1, 0), [(0, 0.0, 'LeadGray'), (0, 0.022, 'LeadGray'), (0.004, 0.026, 'LeadGray'), (0.03, 0.026, 'LeadGray'), (0.03, 0.02, 'LeadGray'), (0.105, 0.02, 'ClothOrange'), (0.105, 0.022, 'Rubber'), (0.115, 0.0235, 'Rubber'), (0.125, 0.021, 'Rubber'), (0.15, 0.0225, 'Rubber'), (0.175, 0.021, 'Rubber'), (0.19, 0.0235, 'Rubber'), (0.2, 0.021, 'Rubber'), (0.2, 0.02, 'ClothOrange'), (0.235, 0.02, 'Canvas'), (0.25, 0.02, 'ClothOrange'), (0.262, 0.02, 'ClothOrange'), (0.262, 0.027, 'ClothRed'), (0.268, 0.029, 'ClothRed'), (0.31, 0.029, 'ClothRed'), (0.318, 0.026, 'ClothRed'), (0.318, 0.018, 'ClothRed'), (0.3, 0.0, 'Coin')], 14)
    tube(s, [P(0, 0.018, 0.024), P(0, 0.0, 0.042), P(0, -0.034, 0.036), P(0, -0.05, 0.02)], 0.002, 'Rope', 4)
    ring = [P(math.cos(a) * 0.013, -0.063 + math.sin(a) * 0.013, 0.02) for a in (2 * math.pi * k / 10 for k in range(11))]
    tube(s, ring, 0.0028, 'SteelGrayLight', 5)
    box(s, (0, 0.222, 0.021), (0.009, 0.01, 0.002), 'LeadGray', 0.0)
    s.build()


jobs = {'cargueiro': plane, 'caixote': crate, 'paraquedas': chute, 'sinalizador': flare}
folder = os.path.join(root, 'shots', 'modelos')
os.makedirs(folder, exist_ok=True)
wanted = [a for a in sys.argv[sys.argv.index('--') + 1:] if a in jobs] or list(jobs)
for name in wanted:
    reset()
    jobs[name]()
    export('CARGA/' + name)
    if name == 'caixote':
        for o in list(bpy.context.scene.objects):
            if o.name[:-1] in ('Lado', 'Topo') and o.name[-1] != '3' or o.name.startswith('Verde') or o.name == 'FarolVerde': o.hide_render = True
        preview(os.path.join(folder, name), angles=(25, 200), pitch=24, size=620)
        lid = bpy.data.objects['Tampa']
        for o in (lid, bpy.data.objects['Topo3']): o.rotation_euler.x = math.radians(-105)
        for o in list(bpy.context.scene.objects):
            if o.name[:-1] in ('Lado', 'Topo'): o.hide_render = o.name[-1] != '0'
        preview(os.path.join(folder, name + '_aberto'), angles=(25, 200), pitch=28, size=620)
        continue
    if name == 'cargueiro':
        ramp = bpy.data.objects['Rampa']
        prop = bpy.data.objects['Helice']
        for i in range(4):
            copy = prop.copy()
            copy.location = bpy.data.objects['Eixo%d' % i].location
            bpy.context.scene.collection.objects.link(copy)
        prop.hide_render = True
        preview(os.path.join(folder, name), angles=(35, 215), pitch=-20, size=900, zoom=1.7)
        ramp.rotation_euler.x = math.radians(38)
        preview(os.path.join(folder, name + '_rampa'), angles=(200, 160), pitch=4, size=900, zoom=1.9)
        continue
    preview(os.path.join(folder, name), angles=(25, 200), pitch=10 if name == 'sinalizador' else -14, size=560)
