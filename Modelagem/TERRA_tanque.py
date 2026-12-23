from TERRA_kit import *

army()
wheels_z = (2.02, 1.22, 0.42, -0.38, -1.18, -1.98)
side_x, belt = 1.36, 0.52
road, idler, sprocket = 0.36, 0.30, 0.33
thick = 0.055
front_c, back_c = (2.86, 0.78), (-2.80, 0.76)
top = 1.36
links, frames = 62, 8


def belt_path():
    r = thick * 0.5
    pts = []
    f, b = front_c, back_c
    R1, R2, R3 = idler + 0.05 + r, sprocket + 0.04 + r, road + 0.04 + r
    bottom = r + 0.012

    def tangent(c0, r0, c1, r1):
        d = math.hypot(c1[0] - c0[0], c1[1] - c0[1])
        base = math.atan2(c1[1] - c0[1], c1[0] - c0[0])
        a = base - math.acos((r0 - r1) / d)
        return a

    w0, w1 = (wheels_z[0], R3 + 0.012 - 0.0), (wheels_z[-1], R3 + 0.012)
    w0, w1 = (wheels_z[0], bottom + R3), (wheels_z[-1], bottom + R3)
    a1 = tangent(w0, R3, f, R1)
    a2 = tangent(b, R2, w1, R3)
    arc = lambda c, r0, s, e, n: [(c[0] + r0 * math.cos(lerp(s, e, i / n)), c[1] + r0 * math.sin(lerp(s, e, i / n))) for i in range(n + 1)]
    pts += arc(w0, R3, -math.pi / 2, a1, 6)
    pts += arc(f, R1, a1, math.pi / 2, 12)
    sag = [(z, 1.115 - 0.03 * math.sin(math.pi * k)) for z, k in ((1.9, 0.5), (1.0, 0.0), (0.1, 0.5), (-0.9, 0.0), (-1.85, 0.5))]
    pts += sag
    pts += arc(b, R2, math.pi / 2, math.pi * 2 + a2 if a2 < 0 else a2, 12)
    pts += arc(w1, R3, math.pi * 2 + a2 if a2 < 0 else a2, math.pi * 1.5, 6)
    return pts


def walker(points):
    closed = points + [points[0]]
    marks = [0.0]
    for p, q in zip(closed, closed[1:]): marks.append(marks[-1] + math.hypot(q[0] - p[0], q[1] - p[1]))
    total = marks[-1]

    def at(s):
        s %= total
        for i in range(len(marks) - 1):
            if s <= marks[i + 1]:
                t = (s - marks[i]) / max(1e-6, marks[i + 1] - marks[i])
                p, q = closed[i], closed[i + 1]
                return (lerp(p[0], q[0], t), lerp(p[1], q[1], t))
        return closed[0]
    return at, total


def track_frame(index):
    at, total = walker(belt_path())
    step = total / links
    verts, faces, tones = [], [], []

    def block(center, along, out, half_w, half_l, h0, h1, color, x0=0.0):
        k = len(verts)
        for h in (h0, h1):
            for sx, sl in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                verts.append((x0 + sx * half_w, center[1] + along[1] * sl * half_l + out[1] * h, center[0] + along[0] * sl * half_l + out[0] * h))
        for face in ((0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)):
            faces.append(tuple(k + i for i in face))
            tones.append(color)

    for i in range(links):
        s = (i + index / frames) * step
        p, a, b = at(s), at(s - step * 0.46), at(s + step * 0.46)
        d = math.hypot(b[0] - a[0], b[1] - a[1])
        along = ((b[0] - a[0]) / d, (b[1] - a[1]) / d)
        middle = ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2)
        out = (along[1], -along[0])
        block(middle, along, out, belt / 2, step * 0.44, -thick / 2, thick / 2, 'MetalDark')
        block(middle, along, out, belt / 2 - 0.015, step * 0.13, thick / 2, thick / 2 + 0.028, 'Rubber')
        for x in (-belt / 2 + 0.02, belt / 2 - 0.02): block(middle, along, out, 0.03, step * 0.50, -0.018, 0.018, 'MetalPlateDark', x)
        block(middle, along, out, 0.03, step * 0.2, -thick / 2 - 0.05, -thick / 2, 'MetalPlateDark')
    data = bpy.data.meshes.new('esteira')
    data.from_pydata([P(*v) for v in verts], [], faces)
    names = sorted(set(tones))
    for name in names: data.materials.append(swatch(name))
    for poly, tone in zip(data.polygons, tones): poly.material_index = names.index(tone)
    obj = bpy.data.objects.new('Esteira%d' % index, data)
    bpy.context.scene.collection.objects.link(obj)
    bm = bmesh.new()
    bm.from_mesh(data)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(data)
    bm.free()
    return obj, total


def road_wheel(name, at, radius, teeth=0):
    x, y, z = at
    s = 1 if x > 0 else -1
    parts = []
    for k in (-1, 1):
        c = x + k * 0.125
        parts.append(lathe((c, y, z), [(0, -0.07), (radius * 0.66, -0.07), (radius * 0.74, -0.085), (radius, -0.085), (radius, 0.085), (radius * 0.74, 0.085), (radius * 0.66, 0.05), (radius * 0.4, 0.035), (0, 0.035)] if not teeth else [(0, -0.05), (radius * 0.86, -0.05), (radius * 0.86, 0.05), (0, 0.05)], (['MetalDark', paint_tone, 'Rubber', 'Rubber', 'Rubber', paint_tone, paint_tone, paint_tone] if not teeth else ['MetalDark'] * 3), 18, (s, 0, 0)))
        for i in range(teeth):
            a = i * math.tau / teeth
            tooth = box((0, 0, 0), (0.06, radius * 0.24, radius * 0.17), 'MetalPlate', 0.006)
            turn = Matrix.Rotation(a, 4, 'X')
            for v in tooth.data.vertices: v.co = turn @ (v.co + P(0, radius * 0.94, 0)) + P(c, y, z)
            parts.append(tooth)
    parts.append(drum((x + s * 0.18, y, z), radius * 0.34, 0.16, 'MetalDark', (s, 0, 0), 10, 0.02))
    parts.append(drum((x + s * 0.265, y, z), radius * 0.16, 0.03, 'MetalPlate', (s, 0, 0), 8, 0.006))
    parts += [drum((x + s * 0.185, y + math.sin(i * math.tau / 6) * radius * 0.54, z + math.cos(i * math.tau / 6) * radius * 0.54), 0.024, 0.03, 'MetalPlate', (s, 0, 0), 6, 0.003) for i in range(6)]
    return join(name, parts, at)


paint_tone = 'ClothOlive'


def hull():
    lower = [(3.06, 0.86), (2.62, 0.50), (-2.62, 0.50), (-3.02, 0.80), (-3.06, 1.30), (2.40, 1.30), (3.06, 0.98)]
    upper = [(2.98, 1.02), (1.92, top), (-1.60, top), (-1.72, top + 0.07), (-3.02, top + 0.05), (-3.12, 1.16), (2.98, 0.99)]
    parts = [carve(prism(lower, -1.06, 1.06, dark, 0.02), -0.968, -0.078, 1.16, 1.91), carve(prism(upper, -1.08, 1.08, paint, 0.02, light), -0.968, -0.078, 1.16, 1.91)]
    fender = [(3.10, 0.96), (3.02, 1.12), (2.36, 1.24), (2.30, top - 0.02), (-3.06, top - 0.02), (-3.12, 1.20), (-3.20, 1.05), (-3.12, 1.05), (-3.04, 1.17), (2.34, 1.17), (2.98, 1.05)]
    for s in (-1, 1): parts.append(prism(fender, s * 1.07, s * 1.68, paint, 0.012, light))
    side = []
    for i, z in enumerate((1.86, 1.02, 0.18, -0.66, -1.50, -2.34)):
        side.append(plate([(1.70, 0.74 if i not in (0, 5) else 0.86, z - 0.41), (1.70, 0.74 if i != 5 else 0.86, z + 0.41 if i else z + 0.30), (1.70, 1.30, z + 0.41), (1.70, 1.30, z - 0.41)], (1, 0, 0), 0.035, paint if i % 2 else light, 0.012, dark))
        side += bolts([(1.70, 1.22, z - 0.3), (1.70, 1.22, z + 0.3)], (1, 0, 0), 0.02)
    side += [box((1.38, top + 0.11, 0.46), (0.5, 0.24, 0.92), paint, 0.03, None, light), box((1.38, top + 0.11, -0.60), (0.5, 0.24, 0.86), paint, 0.03, None, light), box((1.635, top + 0.10, 0.46), (0.02, 0.06, 0.16), gun, 0.006), box((1.635, top + 0.10, -0.60), (0.02, 0.06, 0.16), gun, 0.006)]
    side += headlamp((1.30, 1.26, 2.56), 0.085) + [box((1.30, 1.21, 2.46), (0.30, 0.16, 0.16), dark, 0.03), tube([(1.13, 1.16, 2.58), (1.13, 1.30, 2.70), (1.13, 1.42, 2.56)], 0.013, gun, 6), tube([(1.47, 1.16, 2.58), (1.47, 1.30, 2.70), (1.47, 1.42, 2.56)], 0.013, gun, 6), tube([(1.13, 1.30, 2.70), (1.47, 1.30, 2.70)], 0.013, gun, 6)]
    side += [box((0.74, 0.80, 3.05), (0.12, 0.2, 0.14), gun, 0.02), tube([(0.74, 0.80, 3.10), (0.74, 0.74, 3.20), (0.74, 0.82, 3.24), (0.74, 0.89, 3.16)], 0.026, 'Red', 6), box((0.74, 0.86, -3.04), (0.12, 0.2, 0.14), gun, 0.02), tube([(0.74, 0.86, -3.09), (0.74, 0.80, -3.19), (0.74, 0.88, -3.23), (0.74, 0.95, -3.15)], 0.026, gun, 6)]
    side += [box((1.38, 1.24, -3.15), (0.36, 0.13, 0.05), steel, 0.014), box((1.46, 1.24, -3.18), (0.12, 0.085, 0.018), 'Red', 0.006), box((1.30, 1.24, -3.18), (0.09, 0.085, 0.018), 'White', 0.006)]
    side += [box((0.60, 1.09, -3.12), (0.62, 0.30, 0.10), gun, 0.02)] + [box((0.60, 0.99 + k * 0.05, -3.175), (0.56, 0.02, 0.025), black, 0.004) for k in range(5)]
    parts += both(side)
    glacis = (0, 0.95, 0.31)
    slope = lambda z: lerp(1.02, top, (2.98 - z) / 1.06)
    parts += [plate([(-0.86, slope(2.86) + 0.035, 2.86), (0.86, slope(2.86) + 0.035, 2.86), (0.86, slope(2.36) + 0.035, 2.36), (-0.86, slope(2.36) + 0.035, 2.36)], glacis, 0.05, light, 0.016, dark)] + bolts([(x, slope(z) + 0.038, z) for x in (-0.78, -0.26, 0.26, 0.78) for z in (2.80, 2.42)], glacis, 0.022)
    parts += driver_front() + deck()
    parts += number_plate(0.78, 3.075, 1) + number_plate(0.70, -3.01, -1)
    parts += [tube([(-0.95, top + 0.03, 1.55), (-0.95, top + 0.05, 0.9), (-0.99, top + 0.05, 0.0), (-0.95, top + 0.05, -0.9), (-0.95, top + 0.03, -1.5)], 0.028, 'Rope', 6)]
    return parts


def driver_front():
    y0, y1, z0, z1 = top - 0.02, top + 0.23, 1.98, 1.74
    block = [(z0 + 0.03, y0 - 0.06), (z1 + 0.02, y1 + 0.02), (1.17, y1 + 0.02), (1.12, y0 - 0.06)]
    parts = [prism(block, -0.98, -0.06, paint, 0.03, light)]
    n = (0, 0.69, 0.72)
    at = lambda y: lerp(z0 + 0.03, z1 + 0.02, (y - y0 + 0.06) / (y1 - y0 + 0.08))
    parts += armored_glass([(-0.935, y0 + 0.03, at(y0 + 0.03)), (-0.105, y0 + 0.03, at(y0 + 0.03)), (-0.105, y1 - 0.025, at(y1 - 0.025)), (-0.935, y1 - 0.025, at(y1 - 0.025))], n, 0.04, 0.06)
    parts += hatch((-0.52, y1 + 0.03, 1.42), 0.25)
    parts += [box((0.52, top + 0.03, 1.46), (0.60, 0.06, 0.62), light, 0.02)] + [box((0.30 + i * 0.11, top + 0.065, 1.46), (0.055, 0.02, 0.54), black, 0.004) for i in range(5)]
    return parts


def deck():
    parts = []
    for x in (-0.52, 0.52):
        parts += [box((x, top + 0.09, -2.36), (0.86, 0.05, 1.06), dark, 0.014)] + [box((x, top + 0.125, -2.80 + i * 0.13), (0.78, 0.03, 0.06), gun, 0.008, (24, 0, 0)) for i in range(8)]
    parts += [drum((s * 0.62, top + 0.02, -3.06), 0.0001, 0.001, dark) for s in ()]
    parts += [drum((s * 0.52, 1.46, -3.20), 0.17, 1.0, 'ClothOlive', (1, 0, 0), 14, 0.03) for s in (-1, 1)] + [box((s * 0.52 + k * 0.32, 1.46, -3.20), (0.05, 0.36, 0.36), gun, 0.01) for s in (-1, 1) for k in (-1, 1)]
    parts += [tube([(1.28, top + 0.02, -1.30), (1.28, top + 0.02, -2.30)], 0.02, 'WoodLight', 6), box((1.28, top + 0.03, -2.42), (0.2, 0.03, 0.24), bolt, 0.01), tube([(-1.50, top + 0.03, -1.2), (-1.50, top + 0.03, -2.6)], 0.022, bolt, 6)]
    parts += pack((-1.26, top + 0.12, -1.62), (0.42, 0.26, 0.5), 'ClothBrown') + jerrycan((1.44, top + 0.21, -2.72), 'ClothOlive', (0, 90, 0))
    parts += [drum((0, top + 0.05, -0.30), 1.08, 0.24, dark, (0, 1, 0), 28, 0.02)]
    return parts


def turret():
    y, zc = top + 0.15, -0.30
    low = [(0.42, 1.36), (0.98, 0.72), (1.10, -0.28), (0.96, -1.18), (0.70, -1.62)]
    high = [(0.36, 0.96), (0.74, 0.50), (0.82, -0.28), (0.74, -1.12), (0.58, -1.52)]
    mid = [(0.45, 1.44), (1.06, 0.76), (1.20, -0.28), (1.04, -1.24), (0.74, -1.72)]

    def ring(points, h): return [(x, y + h, zc + z) for x, z in points] + [(-x, y + h, zc + z) for x, z in reversed(points)]
    parts = [shell([ring(low, 0.0), ring(mid, 0.17), ring(high, 0.60), ring([(x * 0.94, z * 0.97) for x, z in high], 0.65)], lambda i, j: dark if i == 0 else (light if i == 2 else paint), (True, True), paint, 0.022)]
    parts += [box((0, y + 0.31, zc + 1.28), (0.62, 0.42, 0.34), dark, 0.05, None, light)]
    cheeks = []
    lean = math.degrees(math.atan2(0.43, 0.3))
    for i, (x, z, a) in enumerate(((0.80, 0.86, 48), (0.985, 0.36, 82), (1.02, -0.22, 90), (0.955, -0.80, 99))):
        cheeks += [box((x * 0.985, y + 0.37, zc + z), (0.44, 0.27, 0.07), light if i % 2 else dark, 0.02, (-36, a, 0))]
    cheeks += smoke_tubes((1.02, y + 0.40, zc - 1.04), 1, 3)
    parts += both(cheeks)
    parts += [drum((-0.36, y + 0.70, zc - 0.36), 0.35, 0.12, dark, (0, 1, 0), 16, 0.02)] + hatch((-0.36, y + 0.77, zc - 0.36), 0.25)
    for k in range(7): parts += periscope((-0.36 + math.sin(math.radians(k * 51.4)) * 0.315, y + 0.80, zc - 0.36 + math.cos(math.radians(k * 51.4)) * 0.315), k * 51.4, 0.13)
    parts += hatch((0.40, y + 0.66, zc - 0.40), 0.26)
    parts += [box((0.44, y + 0.74, zc + 0.26), (0.34, 0.22, 0.42), dark, 0.04, None, light), box((0.44, y + 0.745, zc + 0.476), (0.25, 0.13, 0.014), slit, 0.005), box((0.44, y + 0.865, zc + 0.30), (0.36, 0.025, 0.48), light, 0.008), box((0.515, y + 0.77, zc + 0.486), (0.035, 0.035, 0.006), 'Red', 0.002)]
    parts += [drum((0.42, y + 0.69, zc - 1.04), 0.085, 0.06, gun, (0, 1, 0), 10, 0.012), tube([(0.42, y + 0.72, zc - 1.04), (0.42, y + 0.94, zc - 1.04)], 0.018, gun, 6), drum((0.42, y + 0.99, zc - 1.04), 0.055, 0.1, bolt, (0, 1, 0), 10, 0.016)]
    rack = []
    for h in (0.10, 0.28, 0.46): rack.append(tube([(-0.72, y + h, zc - 1.62), (-0.80, y + h, zc - 2.12), (0.80, y + h, zc - 2.12), (0.72, y + h, zc - 1.62)], 0.018, gun, 6))
    rack += [tube([(x, y + 0.10, zc - 2.12), (x, y + 0.46, zc - 2.12)], 0.015, gun, 6) for x in (-0.80, -0.4, 0, 0.4, 0.80)] + [box((0, y + 0.085, zc - 1.87), (1.56, 0.03, 0.48), gun, 0.008)]
    parts += rack + pack((-0.46, y + 0.27, zc - 1.88), (0.56, 0.32, 0.36)) + pack((0.10, y + 0.25, zc - 1.88), (0.44, 0.28, 0.34), 'ClothGray') + jerrycan((0.55, y + 0.33, zc - 1.90))
    parts += antenna((-0.62, y + 0.62, zc - 1.36), 1.9, 0.3) + antenna((0.66, y + 0.60, zc - 1.36), 1.5, 0.24)
    for s in (-1, 1): parts.append(mesh('estrela', [(s * 1.187, 0, 0)] * 3, [(0, 1, 2)], ['ClothWhite'], (0, 2, 0))) if False else None
    return [p for p in parts if p], (0, y, zc)


def mantlet(pivot):
    x, y, z = pivot
    parts = [box((0, y, z + 0.12), (0.52, 0.36, 0.34), paint, 0.07, None, light), drum((0, y, z), 0.2, 0.56, gun, (1, 0, 0), 14, 0.02), drum((0, y, z + 0.36), 0.155, 0.22, dark, (0, 0, 1), 14, 0.03)]
    parts += [drum((0.19, y + 0.05, z + 0.31), 0.032, 0.12, black, (0, 0, 1), 8, 0.006), box((-0.18, y + 0.06, z + 0.30), (0.09, 0.07, 0.05), slit, 0.01)]
    return parts


def cannon(pivot):
    x, y, z = pivot
    f = z + 0.40
    parts = [lathe((0, y, f), [(0, 0), (0.118, 0), (0.112, 1.30), (0.150, 1.36), (0.150, 1.86), (0.106, 1.92), (0.096, 3.36), (0.138, 3.40), (0.138, 3.56), (0.110, 3.60), (0.110, 3.70), (0.138, 3.74), (0.138, 3.90), (0.100, 3.93), (0.062, 3.93), (0.062, 3.70), (0, 3.70)], [paint, paint, dark, light, dark, paint, steel, steel, steel, black, steel, steel, steel, steel, black, black], 14, (0, 0, 1))]
    parts += [drum((0, y, f + 0.42), 0.126, 0.04, gun, (0, 0, 1), 14, 0.008), drum((0, y, f + 0.98), 0.123, 0.04, gun, (0, 0, 1), 14, 0.008), box((0, y + 0.155, f + 3.48), (0.05, 0.05, 0.07), gun, 0.012)]
    return parts, (0, y, f + 3.98)


def fit(x, y, z):
    ahead = lerp(1.90, 1.74, max(0, min(1, (y - 1.34) / 0.24)))
    return (x, y, min(z, ahead))


def front(x, y, z):
    return (x, y, lerp(1.90, 1.74, max(0, min(1, (y - 1.34) / 0.24))))


def inside():
    skin, trimmed, cloth = 'PlasterMint', 'RoofSlate', 'CharCanvas'
    x0, x1, lo, hi, z0, z1 = -0.99, 0.94, 0.56, top + 0.225, 1.92, 0.62
    mid = top - 0.02
    parts = [wall((x0, lo, z1), (1, 0, 0), (0, 0, 1), (x1 - x0, z0 - z1), [], gun, (0, 1, 0)), wall((x0, lo, z1), (1, 0, 0), (0, 1, 0), (x1 - x0, mid - lo), [], trimmed, (0, 0, 1)), wall((x0, lo, z1), (0, 0, 1), (0, 1, 0), (z0 - z1, mid - lo), [], skin, (1, 0, 0), fit), wall((x1, lo, z1), (0, 0, 1), (0, 1, 0), (z0 - z1, mid - lo), [], skin, (-1, 0, 0), fit)]
    parts += [wall((-0.07, mid, z1), (1, 0, 0), (0, 0, 1), (x1 + 0.07, z0 - z1), [], skin, (0, -1, 0)), wall((x0, mid, z1), (1, 0, 0), (0, 0, 1), (-0.07 - x0, 0.57), [], skin, (0, -1, 0))]
    parts += [wall((x0 + 0.03, mid, 1.19), (0, 0, 1), (0, 1, 0), (0.75, hi - mid), [], skin, (1, 0, 0), fit), wall((-0.09, mid, 1.19), (0, 0, 1), (0, 1, 0), (0.75, hi - mid), [], skin, (-1, 0, 0), fit), wall((x0 + 0.03, mid, 1.19), (1, 0, 0), (0, 1, 0), (0.87, hi - mid), [], trimmed, (0, 0, 1)), wall((x0 + 0.03, hi, 1.19), (1, 0, 0), (0, 0, 1), (0.87, 0.59), [], skin, (0, -1, 0))]
    parts += [wall((x0, lo, z0 - 0.02), (1, 0, 0), (0, 1, 0), (x1 - x0, mid - lo), [], trimmed, (0, 0, -1))]
    parts += [wall((x0 + 0.03, mid, 1.9), (1, 0, 0), (0, 1, 0), (0.87, hi - mid), [(0.045, 0.05, 0.825, hi - mid - 0.045)], skin, (0, 0, -1), front, (), 0.045, 'TimberRed')]
    parts += [box((-0.52, 1.17, 1.80), (0.86, 0.24, 0.18), gun, 0.03, (-12, 0, 0)), box((-0.52, 1.18, 1.70), (0.74, 0.17, 0.012), black, 0.006, (-12, 0, 0))]
    for x, r in ((-0.72, 0.055), (-0.58, 0.055)): parts += gauge((x, 1.185, 1.685), r, 'ClothWhite', None)
    parts += [box((-0.36, 1.19, 1.692), (0.20, 0.12, 0.012), 'ClothGreen', 0.004)] + [box((-0.22 + i * 0.05, 1.12, 1.692), (0.03, 0.03, 0.016), t, 0.006) for i, t in enumerate(('Red', 'ClothYellow'))]
    parts += [tube([(-0.52, 1.06, 1.78), (-0.52, 1.10, 1.60)], 0.026, black, 8)] + [box((-0.52 + x, 0.70, 1.76), (0.1, 0.15, 0.025), bolt, 0.006, (-28, 0, 0)) for x in (-0.13, 0.13)]
    parts += seat((-0.52, 0.72, 1.22), 0.50, 0.56, cloth, 'Leather', 14, False, 0.46) + [box((-0.52, 0.57, 1.2), (0.40, 0.05, 0.4), gun, 0.012)]
    parts += [box((0.44, 0.82, 1.30), (0.70, 0.5, 0.7), gun, 0.03)] + [drum((0.22 + (i % 3) * 0.2, 1.10 + (i // 3) * 0.0, 1.12 + (i // 3) * 0.24), 0.062, 0.12, 'BrassDark', (0, 1, 0), 10, 0.012, 'ClothOlive') for i in range(6)]
    parts += [box((-0.93, 1.06, 1.20), (0.08, 0.24, 0.5), gun, 0.02), box((-0.12, 1.0, 1.28), (0.05, 0.36, 0.05), bolt, 0.01), drum((-0.12, 1.2, 1.28), 0.034, 0.06, black, (0, 1, 0), 10, 0.012)]
    parts += inside_light((-0.52, hi - 0.015, 1.30), (0.26, 0.02, 0.06))
    return parts


reset()
join('Corpo', hull())
join('Interior', inside())
body, ring = turret()
join('Torre', body, ring)
pivot = (0, ring[1] + 0.31, ring[2] + 1.40)
join('Mantelete', mantlet(pivot), pivot)
pipe, mouth = cannon(pivot)
join('Cano', pipe, (0, pivot[1], pivot[2] + 0.40))
length = 0
for i in range(frames): made, length = track_frame(i)
print('PASSO DA ESTEIRA', round(length / links, 5), 'comprimento', round(length, 4))
for i, z in enumerate(wheels_z):
    for tag, s in (('E', -1), ('D', 1)): road_wheel('Rodinha%s%d' % (tag, i), (s * side_x, thick + 0.012 + road + 0.04, z), road)
for tag, s in (('E', -1), ('D', 1)):
    road_wheel('Tensor' + tag, (s * side_x, front_c[1], front_c[0]), idler)
    road_wheel('Coroa' + tag, (s * side_x, back_c[1], back_c[0]), sprocket, 11)
center = (-0.52, 1.12, 1.56)
join('Volante', steering_wheel(center, 24, 0.17, 0.018, (0, 180)), center)
join('FarolAceso', lit_gauge((-0.72, 1.185, 1.685), 0.055, None) + lit_gauge((-0.58, 1.185, 1.685), 0.055, None) + both([drum((1.30, 1.26, 2.622), 0.08, 0.014, 'Flash', (0, 0, 1), 14, 0.004), box((1.46, 1.24, -3.184), (0.11, 0.078, 0.014), 'CrabShell', 0.005)]))
join('FreioAceso', both([box((1.46, 1.24, -3.189), (0.114, 0.08, 0.014), 'Red', 0.005)]))
join('ReAceso', both([box((1.30, 1.24, -3.189), (0.085, 0.08, 0.014), 'Flash', 0.004)]))
point('Boca', mouth)
point('Luneta', (0.44, ring[1] + 1.02, ring[2] + 0.62))
point('Assento0', (-0.52, 0.72, 1.28))
point('Assento1', (0.40, 0.86, -0.42))
point('Farol0', (-1.30, 1.26, 2.68))
point('Farol1', (1.30, 1.26, 2.68))
point('Escape', (0.6, 1.1, -3.24))
point('Fumaca', (0, 1.55, -2.4))
needle('PonteiroV', (-0.72, 1.185, 1.685), 0.055)
needle('PonteiroG', (-0.58, 1.185, 1.685), 0.055)
export('TERRA/tanque')
if flags('--foto'):
    for s in (-1, 1):
        twin = bpy.data.objects['Esteira0'].copy()
        twin.location = P(s * side_x, 0, 0)
        twin.name = 'Mostra%d' % s
        bpy.context.scene.collection.objects.link(twin)
    names = [o.name for o in bpy.context.scene.objects if o.type == 'MESH' and not o.name.startswith('Esteira')]
    photo('tanque', (28, 95, 208, 318), 16, only=names)
if flags('--olho'): view('tanque_olho', (-0.52, 1.48, 1.32), ((0, -8), (50, -16)))
