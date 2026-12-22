import sys
from VEIC_kit import *

half, wb, track, radius, tire = 0.93, 1.32, 0.80, 0.36, 0.24
arch, hub = 0.45, 0.36
floor = 0.28
nose, tail = 2.14, -2.14
cowl, hatch = 1.02, -1.78


def belt(z): return curve([(-2.14, 0.95), (-1.6, 0.955), (cowl, 0.94), (1.7, 0.86), (2.0, 0.80), (2.14, 0.76)], z)
def top(z): return curve([(-2.14, 1.0), (cowl, 1.0), (1.7, 0.925), (2.0, 0.86), (2.14, 0.80)], z)
def crown(z): return curve([(cowl, 1.045), (1.7, 0.975), (2.0, 0.905), (2.14, 0.82)], z)
def taper(z): return curve([(-2.14, 0.90), (-2.06, 0.965), (-1.85, 1.0), (1.8, 1.0), (2.03, 0.965), (2.14, 0.90)], z)


def side(y, z):
    x = curve([(floor, 0.86), (0.36, 0.905), (0.52, 0.93), (0.66, 0.93), (belt(z), 0.895), (top(z), 0.835)], y)
    return x * taper(z)


def low(z):
    for c in (wb, -wb):
        d = abs(z - c)
        if d < arch - 0.001: return max(floor, hub + math.sqrt(arch * arch - d * d))
    return floor


def stations():
    marks = {nose, 2.03, 1.86, cowl, 0.6, 0.2, -0.42, -0.8, hatch, -1.86, -2.06, tail}
    for c in (wb, -wb):
        for i in range(11):
            a = math.pi * i / 10
            marks.add(round(c + arch * math.cos(a), 4))
        marks.add(round(c + arch + 0.002, 4))
        marks.add(round(c - arch - 0.002, 4))
    return sorted(marks)


def skin():
    zs = stations()
    sections = []
    for z in zs:
        y0 = low(z)
        levels = [floor, 0.36, 0.52, 0.66, belt(z), top(z)]
        sections.append([(side(max(y, y0), z), max(y, y0), z) for y in levels])
    colors = [dark, paint, paint, paint, light]
    return [loft(sections, colors, lambda m: Vector((0, m.y, 0.6)))]


def arches():
    parts = []
    for c in (wb, -wb):
        ring = [(c + arch * math.cos(math.pi * i / 12), hub + arch * math.sin(math.pi * i / 12)) for i in range(13)]
        ring = [(ring[0][0], floor + 0.02)] + ring + [(ring[-1][0], floor + 0.02)]
        lip = []
        for z, y in ring:
            out = side(max(y, floor), z)
            oy, oz = (y - hub), (z - c)
            n = math.hypot(oy, oz)
            oy, oz = oy / n, oz / n
            if y < hub: oy, oz = 0, math.copysign(1, z - c)
            lip.append([(out - 0.06, y, z), (out + 0.024, y, z), (out + 0.024, y + oy * 0.045, z + oz * 0.045), (out - 0.004, y + oy * 0.066, z + oz * 0.066)])
        parts.append(sharp(loft(lip, [trim] * 3, lambda m, c=c: P(0.6, 0.3, c)), 40))
        well = [[(side(max(y, floor), z) - 0.03, y, z), (0.5, y, z)] for z, y in ring]
        parts.append(loft(well, black, lambda m, c=c: P(0.7, 5, c)))
        for obj in parts[-1:]:
            for poly in obj.data.polygons:
                if poly.normal.dot(P(0.7, hub, c) - poly.center) < 0: poly.flip()
        inner = mesh('fundo', [(0.5, y, z) for z, y in ring], [tuple(range(len(ring)))], [black], (0, 0.6, c))
        parts.append(inner)
    return parts


def hood():
    zs = [cowl, 1.35, 1.7, 1.9, 2.0, 2.08, nose]
    sections = [[(side(top(z), z), top(z), z), (side(top(z), z) * 0.8, lerp(top(z), crown(z), 0.55), z), (side(top(z), z) * 0.72, lerp(top(z), crown(z), 0.86), z), (0, crown(z), z)] for z in zs]
    parts = [loft(sections, [light, paint, paint], lambda m: Vector((0, m.y, 0.2)))]
    cap = [(0, crown(nose), nose), (side(top(nose), nose) * 0.72, lerp(top(nose), crown(nose), 0.86), nose), (side(top(nose), nose) * 0.8, lerp(top(nose), crown(nose), 0.55), nose)] + [(side(y, nose), y, nose) for y in (top(nose), belt(nose), 0.66, 0.52, 0.36, floor)] + [(0, floor, nose)]
    parts.append(mesh('frente', cap, [tuple(range(len(cap)))], [paint], (0, 0.6, 0)))
    return parts


def back():
    ys = (top(tail), belt(tail), 0.66, 0.52, 0.36, floor)
    cap = [(0, top(tail), tail)] + [(side(y, tail), y, tail) for y in ys] + [(0, floor, tail)]
    parts = [mesh('traseira', cap, [tuple(range(len(cap)))], [paint], (0, 0.6, 0))]
    deck = [[(side(top(z), z), top(z), z), (0, top(z) + 0.004, z)] for z in (hatch, -1.86, -2.06, tail)]
    parts.append(loft(deck, light, lambda m: Vector((0, m.y, 0.2))))
    return parts


roof_front, roof_back = 0.36, -1.52


def roof():
    def section(z, drop):
        return [(0, 1.69 - drop * 0.4, z), (0.62, 1.67 - drop * 0.4, z), (0.705, 1.655 - drop * 0.4, z), (0.722, 1.70 - drop, z), (0.665, 1.755 - drop, z), (0.45, 1.783 - drop, z), (0, 1.795 - drop, z)]
    zs = [(roof_front + 0.03, 0.055), (roof_front - 0.03, 0.018), (roof_front - 0.16, 0.0), (-0.6, -0.008), (roof_back + 0.16, 0.0), (roof_back + 0.02, 0.022), (roof_back - 0.04, 0.06)]
    sections = [section(z, drop) for z, drop in zs]
    body = loft(sections, lambda i, j: 'ClothWhite' if j < 2 else dark if j == 2 else light if j == 3 else paint, lambda m: Vector((0, m.y, 1.72)), False, (True, True), paint)
    return [body]


sill = 0.985
glassline = {'a0': (0.795, sill, cowl - 0.02), 'a1': (0.668, 1.672, roof_front + 0.02), 'b0': (0.832, sill, -0.42), 'b1': (0.694, 1.672, -0.44), 'c0': (0.826, sill, -1.42), 'c1': (0.684, 1.672, -1.28), 'd0': (0.78, sill, hatch - 0.09), 'd1': (0.655, 1.672, roof_back + 0.0)}


def pillars():
    g = {k: Vector(v) for k, v in glassline.items()}
    parts = [beam(g['a0'] + Vector((0, -0.05, 0.02)), g['a1'], 0.075, 0.085, paint, 0.014)]
    parts.append(beam(g['b0'] + Vector((-0.02, -0.04, 0)), g['b1'] + Vector((-0.02, 0, 0)), 0.05, 0.12, black, 0.01))
    corners = [g['c0'], g['d0'] + Vector((0.02, 0, 0.02)), g['d1'] + Vector((0.02, 0, 0.0)), g['c1']]
    parts.append(plate([tuple(c) for c in corners], (1, 0.2, 0), 0.06, paint, 0.01, dark))
    return parts


def windows():
    g = {k: Vector(v) for k, v in glassline.items()}
    out = []
    shift = Vector((-0.018, 0, 0))
    front = [g['a0'] + shift + Vector((0, 0, -0.03)), g['b0'] + shift, g['b1'] + shift, g['a1'] + shift + Vector((0, 0, -0.03))]
    rear = [g['b0'] + shift, g['c0'] + shift, g['c1'] + shift, g['b1'] + shift]
    out += both([pane([tuple(p) for p in front]), pane([tuple(p) for p in rear])])
    a0, a1, d0, d1 = g['a0'], g['a1'], g['d0'], g['d1']
    out.append(pane([(-a0.x, a0.y - 0.02, a0.z + 0.03), (a0.x, a0.y - 0.02, a0.z + 0.03), (a1.x, a1.y, a1.z + 0.02), (-a1.x, a1.y, a1.z + 0.02)]))
    out.append(pane([(-d0.x, d0.y, d0.z), (d0.x, d0.y, d0.z), (d1.x, d1.y, d1.z), (-d1.x, d1.y, d1.z)], flip_from=(0, 1.0, 0)))
    return out


def frames():
    g = {k: Vector(v) for k, v in glassline.items()}
    parts = []
    lines = [(g['a0'], g['b0']), (g['b0'], g['c0'])]
    for a, b in lines: parts.append(beam(a + Vector((-0.004, 0.0, 0)), b + Vector((-0.004, 0.0, 0)), 0.03, 0.03, 'Rubber', 0.006, (0, 1, 0)))
    parts.append(beam(g['a1'] + Vector((0.01, 0.004, -0.02)), g['c1'] + Vector((0.01, 0.004, 0)), 0.022, 0.022, 'Rubber', 0.004, (0, 1, 0)))
    parts = both(parts)
    a0, a1, d0, d1 = g['a0'], g['a1'], g['d0'], g['d1']
    parts.append(beam((-a0.x, a0.y - 0.012, a0.z + 0.035), (a0.x, a0.y - 0.012, a0.z + 0.035), 0.05, 0.035, 'Rubber', 0.008, (0, 0, 1)))
    parts.append(beam((-d0.x, d0.y + 0.005, d0.z - 0.004), (d0.x, d0.y + 0.005, d0.z - 0.004), 0.035, 0.05, 'Rubber', 0.008, (0, 0, 1)))
    parts.append(box((0, 1.72, roof_back - 0.09), (1.18, 0.035, 0.16), paint, 0.012, (10, 0, 0)))
    parts.append(box((0, 1.715, roof_back - 0.165), (0.34, 0.03, 0.02), 'Red', 0.006))
    return parts


def seam(z, y0, y1, width=0.014, steps=8):
    ys = [lerp(y0, y1, i / steps) for i in range(steps + 1)]
    return ribbon([(side(y, z), y, z) for y in ys], [(1, 0.1, 0)] * len(ys), width, 0.0025, black)


def seam_line(y, z0, z1, width=0.014, lift=0.0025, color=black, steps=6):
    zs = [lerp(z0, z1, i / steps) for i in range(steps + 1)]
    return ribbon([(side(y, z), y, z) for z in zs], [(1, 0.05, 0)] * len(zs), width, lift, color, (0, 1, 0))


def details():
    parts = [seam(0.80, 0.4, 0.94), seam(-0.42, 0.33, 0.95), seam(-1.36, 0.83, 0.95), seam_line(0.335, 0.80, -0.80), seam_line(0.60, 0.78, -0.40, 0.05, 0.012, trim), seam_line(0.60, -0.45, -0.80, 0.05, 0.012, trim)]
    for z in (-0.22, -1.12):
        x = side(0.875, z)
        parts += [box((x + 0.004, 0.875, z), (0.012, 0.05, 0.19), black, 0.004), box((x + 0.022, 0.884, z), (0.022, 0.022, 0.15), trim, 0.008)]
    x = 0.86
    parts += [beam((0.80, 1.02, 0.80), (0.93, 1.06, 0.79), 0.03, 0.04, black, 0.006, (0, 1, 0)), box((0.99, 1.10, 0.78), (0.2, 0.14, 0.09), paint, 0.03), box((0.99, 1.10, 0.736), (0.165, 0.105, 0.012), 'PlasterSky', 0.004)]
    parts += [box((0.905, 0.30, 0.0), (0.05, 0.1, 1.66), trim, 0.018)]
    parts += [box((0.62, 0.70, nose + 0.004), (0.40, 0.22, 0.05), trim, 0.016), box((0.57, 0.705, nose + 0.026), (0.24, 0.165, 0.03), 'PlasterCream', 0.012), box((0.76, 0.705, nose + 0.014), (0.1, 0.165, 0.05), 'ClothOrange', 0.012)]
    parts += [box((0.57, 0.705, nose + 0.043), (0.2, 0.012, 0.01), 'RockLight', 0), box((0.57, 0.705, nose + 0.043), (0.012, 0.13, 0.01), 'RockLight', 0)]
    parts += [box((0.735, 0.79, tail - 0.004), (0.17, 0.32, 0.05), trim, 0.016), box((0.735, 0.86, tail - 0.028), (0.135, 0.13, 0.02), 'Red', 0.008), box((0.735, 0.755, tail - 0.028), (0.135, 0.055, 0.02), 'ClothOrange', 0.006), box((0.735, 0.69, tail - 0.028), (0.135, 0.055, 0.02), 'White', 0.006)]
    parts += [box((0.86, 0.47, 1.98), (0.12, 0.17, 0.36), trim, 0.03, (0, 0, 0)), box((0.86, 0.47, -1.98), (0.12, 0.17, 0.36), trim, 0.03)]
    parts += [tube([(0.52, 1.028, 1.05), (0.06, 1.05, 0.985)], 0.009, black, 5), tube([(0.52, 1.028, 1.05), (0.5, 1.03, 1.09)], 0.012, black, 5)]
    parts = both(parts)
    parts += [box((0, 0.47, nose + 0.05), (1.66, 0.18, 0.14), trim, 0.04), box((0, 0.485, nose + 0.115), (1.5, 0.045, 0.03), black, 0.01), box((0, 0.47, tail - 0.05), (1.66, 0.18, 0.14), trim, 0.04), box((0, 0.485, tail - 0.115), (1.5, 0.045, 0.03), black, 0.01)]
    parts += [box((0, 0.70, nose + 0.0), (0.86, 0.19, 0.04), black, 0.012)] + [box((0, 0.635 + i * 0.043, nose + 0.02), (0.84, 0.017, 0.028), trim, 0.004) for i in range(4)]
    parts += [drum((0, 0.70, nose + 0.044), 0.052, 0.02, 'MetalPlate', (0, 0, 1), 12, 0.004), drum((0, 0.70, nose + 0.055), 0.034, 0.012, paint, (0, 0, 1), 12, 0.003)]
    for z, s in ((nose + 0.137, 1), (tail - 0.012, -1)):
        y = 0.40 if s > 0 else 0.72
        parts += [box((0, y, z), (0.42, 0.125, 0.018), 'White', 0.006)] + [box((-0.135 + i * 0.045 + (0.02 if i > 2 else 0), y - 0.008, z + s * 0.011), (0.026, 0.06, 0.004), 'ClothNavy', 0) for i in range(7)] + [box((0, y + 0.047, z + s * 0.011), (0.4, 0.02, 0.004), 'ClothBlue', 0)]
    parts += [box((0, 0.84, tail - 0.02), (0.2, 0.03, 0.03), trim, 0.008), tube([(-0.5, 0.3, -1.6), (-0.5, 0.27, -2.0), (-0.5, 0.27, -2.24)], 0.032, 'MetalPlateDark', 8)]
    parts += [mesh('assoalho', [(-0.78, floor + 0.004, -2.12), (0.78, floor + 0.004, -2.12), (0.85, floor + 0.004, -1.8), (0.85, floor + 0.004, 1.8), (0.78, floor + 0.004, 2.12), (-0.78, floor + 0.004, 2.12), (-0.85, floor + 0.004, 1.8), (-0.85, floor + 0.004, -1.8)], [tuple(range(8))], [black], (0, 1, 0))]
    parts += [tube([(0.62, 1.05, 0.98), (0.66, 1.72, 0.78)], 0.006, 'MetalDark', 4)]
    parts += [tube([(-0.74, 0.36, z), (0.74, 0.36, z)], 0.045, 'MetalDark', 8) for z in (wb, -wb)]
    return parts


def lining():
    zs = [hatch, -1.42, -0.8, -0.42, 0.2, 0.6, cowl]
    sections = [[(side(y, z) - 0.035, y, z) for y in (floor + 0.02, 0.52, 0.66, belt(z), top(z) - 0.01)] for z in zs]
    walls = loft(sections, 'MetalDark', (0, 0.6, 0))
    walls.data.flip_normals()
    wall = [(-0.88, floor, cowl), (0.88, floor, cowl), (0.86, 1.03, cowl), (-0.86, 1.03, cowl)]
    end = [(-0.88, floor, hatch), (0.88, floor, hatch), (0.86, 1.0, hatch), (-0.86, 1.0, hatch)]
    return both([walls]) + [mesh('corta_fogo', wall, [(0, 1, 2, 3)], ['ClothBlack'], (0, 0.6, 2)), mesh('fundo', end, [(0, 1, 2, 3)], ['ClothBlack'], (0, 0.6, -3))]


def interior():
    cloth, line, plastic, soft = 'ClothGray', 'ClothNavy', 'MetalDark', 'ClothBlack'
    parts = [box((0, 0.3, -0.35), (1.62, 0.04, 2.5), soft, 0.01), box((0, 0.42, 0.98), (1.6, 0.3, 0.04), soft, 0.01, (22, 0, 0)), box((0, 0.36, -0.1), (0.26, 0.14, 1.5), plastic, 0.03)]
    parts += [box((0, 0.89, 0.87), (1.7, 0.2, 0.36), plastic, 0.05), box((0, 0.985, 1.0), (1.66, 0.03, 0.16), soft, 0.01), box((0, 0.72, 0.88), (1.68, 0.2, 0.28), soft, 0.03), box((-0.42, 0.965, 0.80), (0.46, 0.085, 0.24), plastic, 0.03, (-8, 0, 0)), box((-0.42, 0.945, 0.677), (0.4, 0.09, 0.012), black, 0.006, (-12, 0, 0))]
    parts += [drum((-0.42 + s * 0.095, 0.947, 0.668), 0.041, 0.008, 'ClothWhite', (0, 0, 1), 14, 0.002) for s in (-1, 1)]
    parts += [box((0.0, 0.84, 0.676), (0.24, 0.14, 0.012), black, 0.006), box((0.0, 0.87, 0.668), (0.18, 0.04, 0.01), 'ClothGreen', 0.004)] + [drum((-0.07 + i * 0.07, 0.805, 0.666), 0.02, 0.02, 'MetalPlate', (0, 0, 1), 10, 0.004) for i in range(3)]
    parts += [box((0.44, 0.83, 0.676), (0.42, 0.12, 0.012), soft, 0.006), box((0.44, 0.86, 0.668), (0.08, 0.02, 0.012), 'MetalPlate', 0.004)]
    parts += [box((s * 0.66, 0.885, 0.674), (0.14, 0.06, 0.012), black, 0.006) for s in (-1, 1)]
    parts += [tube([(0.0, 0.42, 0.34), (0.0, 0.62, 0.28)], 0.014, 'MetalPlate', 6), drum((0, 0.635, 0.275), 0.03, 0.05, black, (0, 1, -0.2), 10, 0.012), box((0, 0.44, 0.34), (0.14, 0.03, 0.16), black, 0.01), box((0.0, 0.47, -0.12), (0.05, 0.04, 0.24), soft, 0.012, (-12, 0, 0))]
    parts += seat((-0.42, 0.56, 0.02), 0.52, 0.62, cloth, line) + seat((0.42, 0.56, 0.02), 0.52, 0.62, cloth, line)
    parts += [box((0, 0.40, -0.90), (1.5, 0.18, 0.54), cloth, 0.05, (-4, 0, 0)), box((0, 0.78, -1.2), (1.5, 0.62, 0.15), cloth, 0.05, (-12, 0, 0))]
    parts += [box((x, 0.41, -0.88), (0.06, 0.185, 0.54), line, 0.02, (-4, 0, 0)) for x in (-0.72, 0, 0.72)] + [box((x, 0.79, -1.185), (0.06, 0.6, 0.15), line, 0.02, (-12, 0, 0)) for x in (-0.72, 0, 0.72)]
    parts += [box((0, 0.93, -1.6), (1.5, 0.03, 0.62), soft, 0.008)]
    doors = [box((0.80, 0.64, 0.19), (0.05, 0.66, 1.16), plastic, 0.02), box((0.80, 0.64, -0.92), (0.05, 0.66, 1.0), plastic, 0.02), box((0.768, 0.72, 0.14), (0.03, 0.26, 0.9), cloth, 0.012), box((0.768, 0.72, -0.86), (0.03, 0.26, 0.7), cloth, 0.012), box((0.745, 0.60, 0.1), (0.07, 0.05, 0.5), soft, 0.016), box((0.745, 0.60, -0.82), (0.07, 0.05, 0.4), soft, 0.016), box((0.76, 0.86, 0.4), (0.03, 0.03, 0.1), 'MetalPlate', 0.008), box((0.785, 0.80, 0.93), (0.06, 0.38, 0.3), plastic, 0.02)]
    parts += both(doors)
    parts += [box((0, 1.6, 0.27), (0.24, 0.07, 0.03), black, 0.012), box((0, 1.6, 0.253), (0.21, 0.05, 0.006), 'PlasterSky', 0), tube([(0, 1.6, 0.28), (0, 1.67, 0.33)], 0.01, black, 5)]
    parts += both([box((0.38, 1.655, 0.24), (0.46, 0.022, 0.16), 'ClothWhite', 0.008, (8, 0, 0))])
    parts += [box((-0.42 + x, 0.43, 0.80), (w, 0.1, 0.02), 'MetalPlate', 0.006, (-28, 0, 0)) for x, w in ((-0.16, 0.08), (-0.02, 0.08), (0.12, 0.06))]
    parts += [tube([(-0.42, 0.86, 0.72), (-0.42, 0.915, 0.56)], 0.026, black, 8)]
    return parts


def steering():
    c = Vector((-0.42, 0.93, 0.53))
    axis = Vector((0, 0.42, -0.91)).normalized()
    right = Vector((1, 0, 0))
    up = axis.cross(right)
    if up.y < 0: up = -up
    ring = [c + (right * math.cos(i * math.tau / 20) + up * math.sin(i * math.tau / 20)) * 0.178 for i in range(21)]
    parts = [tube([tuple(p) for p in ring], 0.0165, black, 7, False)]
    parts += [drum(tuple(c - axis * 0.012), 0.052, 0.036, 'MetalDark', tuple(axis), 14, 0.01), drum(tuple(c + axis * 0.012), 0.026, 0.012, 'MetalPlate', tuple(axis), 10, 0.003)]
    for a in (0, 180, 270):
        d = right * math.cos(math.radians(a)) + up * math.sin(math.radians(a))
        parts.append(beam(tuple(c + d * 0.04 - axis * 0.01), tuple(c + d * 0.17), 0.036, 0.014, 'MetalDark', 0.004, tuple(axis.cross(d))))
    return parts, tuple(c)


def lamps():
    front = both([box((0.57, 0.705, nose + 0.036), (0.225, 0.15, 0.022), 'Flash', 0.01), box((0.735, 0.86, tail - 0.029), (0.122, 0.117, 0.018), 'CrabShell', 0.006)])
    for s in (-1, 1): front += lit_gauge((-0.42 + s * 0.095, 0.947, 0.668), 0.041, None)
    rear = both([box((0.735, 0.86, tail - 0.034), (0.125, 0.12, 0.018), 'Red', 0.006)]) + [box((0, 1.715, roof_back - 0.172), (0.32, 0.026, 0.02), 'Red', 0.005)]
    reverse = both([box((0.735, 0.69, tail - 0.034), (0.125, 0.048, 0.018), 'Flash', 0.004)])
    return front, rear, reverse


reset()
shell = skin() + hood() + back() + pillars() + arches()
for o in shell[:1]: sharp(o, 30)
body = both(shell) + both(roof()) + frames() + details()
body = join('Corpo', body)
sharp(body, 32)
join('Interior', interior() + lining())
join('Vidro', windows())
parts, middle = steering()
join('Volante', parts, middle)
front, rear, reverse = lamps()
join('FarolAceso', front)
needle('PonteiroV', (-0.515, 0.947, 0.668), 0.041)
needle('PonteiroG', (-0.325, 0.947, 0.668), 0.041)
join('FreioAceso', rear)
join('ReAceso', reverse)
for name, x, z in (('RodaFE', -track, wb), ('RodaFD', track, wb), ('RodaTE', -track, -wb), ('RodaTD', track, -wb)): wheel(name, (x, hub, z), radius, tire, 'MetalPlate', 'MetalLight', 1 if x > 0 else -1)
point('Assento0', (-0.42, 0.56, 0.0))
point('Assento1', (0.42, 0.56, 0.0))
point('Assento2', (-0.42, 0.60, -0.90))
point('Assento3', (0.42, 0.60, -0.90))
point('MaoE', (-0.42 - 0.172, 0.95, 0.52))
point('MaoD', (-0.42 + 0.172, 0.95, 0.52))
point('Farol0', (-0.57, 0.71, 2.2))
point('Farol1', (0.57, 0.71, 2.2))
point('Escape', (-0.5, 0.27, -2.26))
point('Fumaca', (0, 0.95, 1.5))
point('Tampa', (0, 0.85, -2.16))
seal(eyes=((-0.42, 1.31, 0.05), (0.42, 1.31, 0.05), (-0.42, 1.35, -0.85), (0.42, 1.35, -0.85)))
export('VEIC/carro')
if '--foto' in sys.argv:
    preview('shots/modelos/carro.png', angles=(28, 95, 208, 318), pitch=16, size=760)
    for name in ('Vidro',): bpy.data.objects[name].hide_render = True
    shown = [bpy.data.objects[n] for n in ('Interior', 'Volante')]
    preview('shots/modelos/carro_dentro.png', angles=(28, 140, 208, 318), pitch=38, size=760, objects=shown)
if '--olho' in sys.argv:
    eye_view('shots/modelos/carro_olho.png', (-0.42, 0.56 + 0.75, 0.05), ((0, -6), (58, -14)))
