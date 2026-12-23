import sys
from FAZENDA_kit import *

fz, bz, big, small = 1.30, -2.10, 0.86, 0.54
hinge = (0, 1.46, 1.30)
wide = 2.35
reel, auger = (0, 1.12, 3.86), (0, 0.50, 3.16)
deck = 1.80
hips, seat_x, seat_z = 2.24, 0.18, 1.34
rim, dish = 'PlasterCream', 'Canvas'


def hull():
    rows = [(0.40, 1.28, 1.02, 2.42), (-0.5, 1.30, 1.02, 2.44), (-1.45, 1.30, 1.10, 2.44), (-1.6, 1.30, 1.16, 2.44), (-2.70, 1.26, 1.18, 2.38), (-3.05, 1.15, 1.42, 2.16), (-3.16, 1.06, 1.52, 2.04)]
    sections = [[(0, low, z), (w * 0.86, low, z), (w * 0.985, low + 0.09, z), (w, low + 0.28, z), (w, high - 0.30, z), (w * 0.975, high - 0.10, z), (w * 0.90, high, z), (0, high, z)] for z, w, low, high in rows]
    half = loft(sections, [black, dark, paint, paint, paint, light, paint], lambda m: Vector((0, m.y, 1.7)), False, (True, True), paint)
    parts = both([sharp(half, 28)])
    side = []
    for z in (-0.42, -1.50): side.append(box((1.301, 1.72, z), (0.016, 1.12, 0.022), black, 0.004))
    side.append(box((1.302, 2.10, -0.62), (0.014, 0.075, 1.9), 'PlasterCream', 0.004))
    side.append(box((1.303, 1.99, -0.62), (0.014, 0.03, 1.9), black, 0.003))
    side += [box((1.31, 1.42, -0.96), (0.02, 0.05, 0.16), trim, 0.006), box((1.31, 1.42, 0.05), (0.02, 0.05, 0.16), trim, 0.006)]
    side += [box((1.302, 1.62, z), (0.014, 0.03, 0.60), black, 0.004) for z in (0.02,)] + [box((1.302, 1.55, 0.02), (0.014, 0.03, 0.60), black, 0.004), box((1.302, 1.69, 0.02), (0.014, 0.03, 0.60), black, 0.004)]
    side.append(mesh('borda', [(1.308, 1.592, -0.731), (1.308, 1.592, -1.189), (1.308, 1.986, -0.96)], [(0, 1, 2)], [black], (0, 1.7, -0.9)))
    side.append(mesh('aviso', [(1.313, 1.62, -0.78), (1.313, 1.62, -1.14), (1.313, 1.93, -0.96)], [(0, 1, 2)], [hazard], (0, 1.7, -0.9)))
    side += [box((1.316, 1.765, -0.96), (0.008, 0.10, 0.03), black, 0), box((1.316, 1.675, -0.96), (0.008, 0.03, 0.03), black, 0)]
    side += [box((0.94, 1.78, -3.135), (0.20, 0.30, 0.05), trim, 0.014, (18, 0, 0)), box((0.94, 1.85, -3.155), (0.15, 0.11, 0.03), 'Red', 0.008, (18, 0, 0)), box((0.94, 1.72, -3.18), (0.15, 0.09, 0.03), 'ClothOrange', 0.008, (18, 0, 0))]
    parts += both(side)
    parts += [mesh('lento', [(-0.26, 1.60, -3.172), (0.26, 1.60, -3.172), (0, 1.99, -3.172)], [(0, 1, 2)], ['Red'], (0, 1.7, -2)), mesh('lento', [(-0.16, 1.655, -3.176), (0.16, 1.655, -3.176), (0, 1.90, -3.176)], [(0, 1, 2)], ['ClothOrange'], (0, 1.7, -2))]
    return parts


def tank():
    low, high = 2.98, 3.36
    parts = [box((0, 2.70, -0.46), (2.44, 0.60, 2.0), paint, 0.05, None, dark)]
    parts += both([box((1.223, 2.72, z), (0.02, 0.44, 0.05), dark, 0.006) for z in (-1.30, -0.88, -0.46, -0.04, 0.38)])
    a, b = (1.20, 0.52, -1.44), (1.42, 0.70, -1.64)
    parts += both([plate([(a[0], low, a[1]), (a[0], low, a[2]), (b[0], high, b[2]), (b[0], high, b[1])], (0.86, -0.5, 0), 0.035, light, 0.006, dark)])
    parts += [plate([(-a[0], low, a[1]), (a[0], low, a[1]), (b[0], high, b[1]), (-b[0], high, b[1])], (0, -0.4, 0.9), 0.035, light, 0.006, dark), plate([(-a[0], low, a[2]), (a[0], low, a[2]), (b[0], high, b[2]), (-b[0], high, b[2])], (0, -0.4, -0.9), 0.035, light, 0.006, dark)]
    parts += both([bar((b[0], high, b[1]), (b[0], high, b[2]), 0.024, dark, 6)]) + [bar((-b[0], high, z), (b[0], high, z), 0.024, dark, 6) for z in b[1:]]
    rings = []
    for k, y in ((1.0, 3.10), (0.80, 3.20), (0.58, 3.29), (0.36, 3.35), (0.15, 3.38)):
        ring = []
        for i in range(24):
            c, s = math.cos(i * math.tau / 24), math.sin(i * math.tau / 24)
            q = max(abs(c), abs(s)) ** 0.8
            wobble = 0.018 * math.sin(i * 2.7 + y * 40)
            ring.append((1.225 * k * c / q, y + wobble, -0.465 + 1.0 * k * s / q))
        rings.append(ring)
    rng = [((i * 7 + j * 5) % 11) for i in range(5) for j in range(24)]
    heap = loft(rings, lambda i, j: 'DuneLight' if rng[i * 24 + j] in (0, 4) else 'HayDark' if rng[i * 24 + j] == 7 else 'Hay', (0, 2.0, -0.46), True, (False, True), 'Hay')
    return parts + [heap]


def engine_deck():
    parts = [box((0, 2.56, -2.08), (2.06, 0.32, 1.16), dark, 0.05), box((0, 2.73, -2.10), (1.5, 0.04, 0.86), black, 0.012)]
    parts += [box((0, 2.752, -2.44 + i * 0.112), (1.44, 0.022, 0.05), trim, 0.006) for i in range(7)]
    parts += [box((0, 2.56, -2.665), (1.6, 0.18, 0.02), black, 0.006)] + [box((0, 2.50 + i * 0.055, -2.68), (1.56, 0.02, 0.03), trim, 0.005) for i in range(3)]
    parts += [drum((0.86, 2.78, -1.72), 0.07, 0.12, frame, (0, 1, 0), 12, 0.012), drum((0.86, 3.04, -1.72), 0.105, 0.44, 'MetalLight', (0, 1, 0), 14, 0.03), drum((0.86, 2.92, -1.72), 0.111, 0.03, frame, (0, 1, 0), 14, 0.006), drum((0.86, 3.16, -1.72), 0.111, 0.03, frame, (0, 1, 0), 14, 0.006), tube([(0.86, 3.24, -1.72), (0.86, 3.46, -1.72), (0.86, 3.58, -1.80)], 0.052, 'MetalLight', 10)]
    parts += [drum((-0.72, 2.80, -1.78), 0.06, 0.16, frame, (0, 1, 0), 10, 0.01), drum((-0.72, 2.95, -1.78), 0.13, 0.15, trim, (0, 1, 0), 14, 0.03), drum((-0.72, 3.045, -1.78), 0.145, 0.05, paint, (0, 1, 0), 14, 0.018)]
    return parts


def cab():
    base, top = deck, 3.30
    posts = [beam((0.90, base + 0.02, 2.22), (0.87, top, 2.36), 0.07, 0.08, paint, 0.014), beam((0.91, base + 0.02, 1.05), (0.88, top, 1.05), 0.08, 0.10, paint, 0.014), beam((0.915, base + 0.12, 1.30), (0.885, top, 1.32), 0.04, 0.05, black, 0.008)]
    posts += [box((0.915, base + 0.10, 1.63), (0.05, 0.20, 1.20), paint, 0.014, None, light), box((0.945, base + 0.12, 1.40), (0.03, 0.03, 0.14), trim, 0.008), beam((0.885, top - 0.01, 1.05), (0.87, top - 0.01, 2.36), 0.06, 0.06, paint, 0.01)]
    posts += [tube([(0.90, 3.10, 2.36), (1.16, 3.14, 2.60), (1.27, 3.10, 2.62), (1.27, 2.66, 2.62)], 0.018, frame, 6), box((1.27, 2.80, 2.63), (0.22, 0.44, 0.06), black, 0.02), box((1.27, 2.80, 2.597), (0.18, 0.38, 0.012), 'PlasterSky', 0.004)]
    posts += [box((x, top + 0.10, 2.70), (0.20, 0.13, 0.09), black, 0.02) for x in (0.24, 0.66)] + [box((x, top + 0.10, 2.75), (0.16, 0.09, 0.014), 'PlasterCream', 0.004) for x in (0.24, 0.66)]
    parts = both(posts)
    parts += [box((0, base + 0.06, 2.235), (1.80, 0.14, 0.07), paint, 0.02, None, light), beam((-0.87, top - 0.01, 2.36), (0.87, top - 0.01, 2.36), 0.06, 0.06, paint, 0.01, (0, 1, 0)), box((0, base + 0.36, 1.035), (1.82, 0.72, 0.06), paint, 0.014), beam((-0.88, 3.24, 1.045), (0.88, 3.24, 1.045), 0.10, 0.06, paint, 0.01, (0, 1, 0))]
    parts += both([slab_roof(2.70, 0.92, 1.03, top, 0.15, 0.045)])
    parts += [box((0, top + 0.215, 1.75), (1.2, 0.05, 0.9), dark, 0.02), box((0, base - 0.02, 1.62), (1.84, 0.05, 1.24), dark, 0.01)]
    parts += [tube([(0.30, base + 0.17, 2.265), (-0.26, base + 0.62, 2.31)], 0.011, black, 5), drum((0.30, base + 0.16, 2.262), 0.03, 0.05, black, (0, 0, 1), 8, 0.006)]
    for x in (-0.74, 0.74): parts += beacon((x, top + 0.21, 1.16), 0.085, 0.15)
    parts += [tube([(0.86, top + 0.12, 0.98), (0.90, 4.05, 0.90)], 0.008, frame, 4)]
    return parts


def pipe():
    parts = [tube([(-1.12, 2.62, 0.34), (-1.34, 2.66, 0.34), (-1.41, 2.78, 0.26), (-1.42, 2.82, 0.08)], 0.125, dark, 10), tube([(-1.42, 2.82, 0.12), (-1.42, 2.84, -3.10)], 0.115, paint, 12)]
    parts += [drum((-1.42, 2.822 + i * -0.0, z), 0.128, 0.05, dark, (0, 0, 1), 12, 0.01) for i, z in enumerate((0.0, -1.05, -2.10, -3.02))]
    parts += [tube([(-1.42, 2.84, -3.06), (-1.42, 2.83, -3.30), (-1.42, 2.72, -3.48), (-1.42, 2.54, -3.56)], 0.125, trim, 10), tube([(-1.42, 2.60, -3.53), (-1.42, 2.40, -3.60)], 0.14, black, 10)]
    parts += [beam((-1.10, 2.36, -2.45), (-1.42, 2.72, -2.45), 0.05, 0.10, frame, 0.01, (0, 0, 1))]
    return parts


def walkway():
    parts = [box((-1.215, deck - 0.03, 1.52), (0.60, 0.05, 2.20), plate_dark, 0.012), box((1.165, deck - 0.03, 1.32), (0.50, 0.05, 1.80), plate_dark, 0.012)]
    parts += [box((-1.215, deck - 0.0, 0.52 + i * 0.16), (0.50, 0.012, 0.03), 'MetalLight', 0.003) for i in range(13)] + [box((1.165, deck - 0.0, 0.52 + i * 0.16), (0.40, 0.012, 0.03), 'MetalLight', 0.003) for i in range(11)]
    parts += both([box((1.40, deck - 0.10, 1.30), (0.03, 0.15, 1.76), paint, 0.01)])
    rail = 0.019
    outer = -1.49
    parts += [tube([(outer, deck, 0.46), (outer, 2.72, 0.46), (outer, 2.76, 0.50), (outer, 2.76, 2.02), (outer, 2.72, 2.06), (outer, deck, 2.06)], rail, hazard, 7), tube([(outer, 2.28, 0.46), (outer, 2.28, 2.06)], rail * 0.85, hazard, 7), tube([(outer, deck, 1.26), (outer, 2.76, 1.26)], rail * 0.85, hazard, 7), tube([(outer, 2.76, 0.47), (-1.20, 2.76, 0.47), (-1.20, 2.40, 0.47)], rail * 0.9, hazard, 7)]
    parts += [tube([(outer + 0.02, deck, 2.58), (outer + 0.02, 2.62, 2.58), (-1.02, 2.62, 2.50)], rail, hazard, 7)]
    for z in (2.16, 2.56): parts.append(beam((-1.49, deck - 0.02, z), (-1.60, 0.56, z), 0.05, 0.03, frame, 0.008, (0, 0, 1)))
    for i in range(5):
        t = (i + 0.4) / 5
        parts.append(box((lerp(-1.49, -1.60, t), lerp(deck - 0.02, 0.56, t), 2.36), (0.13, 0.03, 0.40), 'MetalLight', 0.006))
    parts += [box((1.14, deck + 0.02, 0.60), (0.20, 0.04, 0.20), frame, 0.006), drum((1.14, deck + 0.22, 0.60), 0.075, 0.36, 'Red', (0, 1, 0), 12, 0.02), drum((1.14, deck + 0.43, 0.60), 0.03, 0.07, black, (0, 1, 0), 8, 0.006), tube([(1.14, deck + 0.44, 0.60), (1.22, deck + 0.42, 0.62), (1.23, deck + 0.24, 0.62)], 0.012, black, 5), box((1.14, deck + 0.24, 0.679), (0.08, 0.10, 0.008), 'White', 0.002)]
    parts += [tube([(1.38, deck, 0.46), (1.38, 2.40, 0.46), (1.38, 2.44, 0.50), (1.38, 2.44, 2.10), (1.38, 2.40, 2.14), (1.38, deck, 2.14)], rail, hazard, 7), tube([(1.38, deck, 1.30), (1.38, 2.44, 1.30)], rail * 0.85, hazard, 7)]
    return parts


def machine():
    parts = [box((0, 1.16, -0.72), (1.48, 0.72, 3.90), frame, 0.05), box((0, 1.62, 1.36), (1.72, 0.30, 1.60), frame, 0.03), box((0, 1.22, 1.24), (1.10, 0.52, 0.24), black, 0.01)]
    parts += both([box((0.78, 1.08, fz), (0.16, 0.94, 0.62), plate_dark, 0.04), lathe((0.66, big, fz), [(0, 0), (0.32, 0), (0.30, 0.10), (0.17, 0.16), (0.16, 0.34), (0, 0.34)], [plate_dark, plate_dark, plate_dark, frame, frame], 16)])
    parts += [beam((-0.86, big, fz), (0.86, big, fz), 0.24, 0.24, plate_dark, 0.03, (0, 1, 0))]
    parts += [beam((-0.86, small + 0.04, bz), (0.86, small + 0.04, bz), 0.16, 0.18, plate_dark, 0.02, (0, 1, 0)), box((0, 0.74, bz), (0.34, 0.34, 0.34), frame, 0.03), bar((-0.8, small, bz + 0.22), (0.8, small, bz + 0.22), 0.025, steel, 8)]
    parts += both([box((0.80, small, bz), (0.12, 0.30, 0.16), frame, 0.02), beam((0.40, 0.66, bz), (0.62, 1.10, bz), 0.10, 0.12, frame, 0.02, (0, 0, 1))])
    parts += [box((-1.00, 0.84, -0.55), (0.50, 0.40, 1.30), plate_dark, 0.03), box((-1.255, 0.84, -0.55), (0.02, 0.32, 1.18), 'MetalLight', 0.01), box((-1.27, 0.84, -0.55), (0.02, 0.05, 0.22), black, 0.006), box((-1.27, 0.965, -0.20), (0.025, 0.06, 0.06), 'Brass', 0.006), box((-1.27, 0.965, -0.90), (0.025, 0.06, 0.06), 'Brass', 0.006)]
    parts += [drum((1.02, 0.82, -0.55), 0.225, 1.34, 'MetalLight', (0, 0, 1), 18, 0.03), drum((1.02, 0.82, -0.18), 0.232, 0.05, frame, (0, 0, 1), 18, 0.006), drum((1.02, 0.82, -0.92), 0.232, 0.05, frame, (0, 0, 1), 18, 0.006), drum((1.16, 1.02, -0.05), 0.05, 0.06, 'Red', (0.6, 0.8, 0), 10, 0.01)]
    parts += both([beam((0.92, 1.36, -2.80), (0.96, 1.02, -3.34), 0.04, 0.42, dark, 0.01, (1, 0, 0))])
    parts += [box((0, 1.42, -2.98), (1.84, 0.05, 0.62), dark, 0.012, (22, 0, 0))] + [box((x, 0.98, -3.26), (0.03, 0.22, 0.42), trim, 0.006, (22, x * 24, 0)) for x in (-0.72, -0.43, -0.14, 0.14, 0.43, 0.72)] + [box((0, 1.10, -3.24), (1.86, 0.03, 0.46), plate_dark, 0.008, (22, 0, 0))]
    parts += number_plate(1.50, -3.20, -1)
    return parts


def windows():
    top = 3.27
    out = both([pane([(0.915, deck + 0.20, 1.36), (0.915, deck + 0.20, 2.20), (0.875, top, 2.32), (0.875, top, 1.36)]), pane([(0.915, deck + 0.20, 1.09), (0.915, deck + 0.20, 1.27), (0.875, top, 1.28), (0.875, top, 1.09)])])
    out += [pane([(-0.87, deck + 0.13, 2.235), (0.87, deck + 0.13, 2.235), (0.84, top, 2.365), (-0.84, top, 2.365)]), pane([(-0.85, 2.52, 1.04), (0.85, 2.52, 1.04), (0.85, 3.20, 1.04), (-0.85, 3.20, 1.04)], glass, False, (0, 2.8, 1.8))]
    return out


def interior():
    cloth, line, soft = 'ClothGray', 'ClothNavy', 'ClothBlack'
    parts = [box((0, deck + 0.012, 1.62), (1.78, 0.03, 1.18), soft, 0.006), box((0, 3.285, 1.70), (1.74, 0.03, 1.24), 'ClothWhite', 0.008), box((0, deck + 0.38, 1.075), (1.76, 0.70, 0.03), soft, 0.006)]
    parts += seat((seat_x, hips - 0.01, seat_z), 0.52, 0.56, cloth, line, 7, True, 0.48) + [box((seat_x, deck + 0.13, seat_z + 0.04), (0.36, 0.22, 0.36), frame, 0.03)]
    parts += seat((-0.52, hips - 0.03, seat_z - 0.06), 0.42, 0.42, cloth, line, 7, False, 0.40) + [box((-0.52, deck + 0.12, seat_z - 0.02), (0.30, 0.22, 0.30), frame, 0.03)]
    parts += [box((seat_x + 0.42, hips - 0.02, seat_z + 0.22), (0.18, 0.12, 0.62), 'MetalDark', 0.03), tube([(seat_x + 0.42, hips + 0.03, seat_z + 0.42), (seat_x + 0.41, hips + 0.17, seat_z + 0.45)], 0.018, black, 6), box((seat_x + 0.41, hips + 0.21, seat_z + 0.455), (0.06, 0.12, 0.06), black, 0.02), drum((seat_x + 0.41, hips + 0.235, seat_z + 0.42), 0.014, 0.014, 'Red', (0, 0, 1), 8, 0.003), drum((seat_x + 0.41, hips + 0.20, seat_z + 0.42), 0.012, 0.014, hazard, (0, 0, 1), 8, 0.003)]
    parts += [box((seat_x + 0.42, hips + 0.045, seat_z + 0.12), (0.10, 0.02, 0.16), 'MetalLight', 0.004)] + [drum((seat_x + 0.39 + (i % 2) * 0.06, hips + 0.06, seat_z + 0.07 + i // 2 * 0.06), 0.014, 0.02, c, (0, 1, 0), 8, 0.003) for i, c in enumerate(('Red', 'ClothGreen', 'ClothOrange', hazard))]
    parts += [tube([(0.76, 2.30, 1.90), (0.74, 2.62, 1.98)], 0.02, frame, 6), box((0.72, 2.72, 1.97), (0.26, 0.19, 0.035), black, 0.014, (-8, 26, 0)), box((0.712, 2.722, 1.951), (0.22, 0.15, 0.006), 'ClothGreen', 0.002, (-8, 26, 0))]
    parts += [tube([(seat_x, deck + 0.02, 2.08), (seat_x, 2.34, 1.99), (seat_x, 2.56, 1.84)], 0.04, black, 8), box((seat_x, deck + 0.08, 2.08), (0.16, 0.14, 0.12), frame, 0.02)]
    parts += [box((seat_x, 2.545, 2.02), (0.44, 0.17, 0.05), black, 0.016, (-12, 0, 0))]
    for x, r in ((-0.11, 0.056), (0.11, 0.056)): parts += gauge((seat_x + x, 2.555, 1.985), r, 'ClothWhite', None)
    parts += [drum((seat_x, 2.565, 1.985), 0.02, 0.02, 'Red', (0, 0, 1), 10, 0.003), drum((seat_x, 2.515, 1.997), 0.013, 0.02, 'ClothOrange', (0, 0, 1), 8, 0.003)]
    parts += [box((seat_x + x, deck + 0.10, 1.98), (w, 0.12, 0.02), steel, 0.006, (-28, 0, 0)) for x, w in ((-0.18, 0.09), (0.13, 0.08), (0.23, 0.07))]
    parts += [box((x, 3.255, 1.86), (0.26, 0.03, 0.12), 'MetalDark', 0.008) for x in (-0.3,)] + [tube([(0.80, 2.30, 2.18), (0.80, 2.86, 2.27)], 0.014, black, 6)]
    return parts


def snout(side):
    x = side * wide
    rows = [(3.86, 0.10, 0.12, 0.66), (4.25, 0.085, 0.11, 0.44), (4.62, 0.05, 0.12, 0.27), (4.80, 0.02, 0.135, 0.20)]
    sections = [[(x - w, low, z), (x + w, low, z), (x + w, lerp(low, high, 0.7), z), (x, high, z), (x - w, lerp(low, high, 0.7), z)] for z, w, low, high in rows]
    body = sharp(loft(sections, [dark, paint, light, light, paint], lambda m: Vector((-x, m.y, 0.24)), True, (True, True), paint), 26)
    return [body, fang((x, 0.165, 4.74), (x, 0.13, 5.02), 0.07, 0.09, steel, (1, 0, 0), edge)]


def platform():
    parts = []
    rows = [(1.34, 1.32, 0.27, 0.50), (1.95, 1.14, 0.28, 0.51), (2.60, 0.80, 0.29, 0.52), (2.90, 0.66, 0.29, 0.52)]
    parts += [sharp(loft([[(-w, y - h, z), (w, y - h, z), (w, y + h, z), (-w, y + h, z)] for z, y, h, w in rows], [frame, paint, light, paint], lambda m: Vector((0, m.y, curve([(-3, 0.66), (-1.3, 1.32)], m.y))), True, (True, True), dark), 30)]
    parts += [box((0, 1.32 + 0.275 - 0.0 - (z - 1.34) * 0.40, z), (1.08, 0.03, 0.06), dark, 0.008, (0, 0, 0)) for z in (1.60, 1.95, 2.30, 2.62)]
    parts += both([bar((0.62, 1.30, 1.55), (0.62, 0.66, 2.72), 0.035, frame, 8), bar((0.62, 1.02, 2.06), (0.62, 0.62, 2.80), 0.022, steel, 8), box((0.60, 0.62, 2.80), (0.12, 0.12, 0.12), frame, 0.02)])
    back = 2.94
    parts += [box((0, 0.70, back), (2 * wide, 0.96, 0.06), paint, 0.012, None, light), box((0, 1.20, back + 0.0), (2 * wide + 0.02, 0.11, 0.15), dark, 0.02), box((0, 0.60, back + 0.035), (1.02, 0.56, 0.02), black, 0.006), box((0, 0.20, back + 0.42), (2 * wide, 0.05, 0.92), plate_dark, 0.012, (3, 0, 0))]
    parts += [box((x, 0.70, back - 0.05), (0.07, 0.94, 0.06), dark, 0.012) for x in (-2.0, -1.4, -0.8, 0.8, 1.4, 2.0)] + [box((x, 0.145, back + 0.36), (0.12, 0.05, 0.8), frame, 0.014) for x in (-1.9, -0.95, 0, 0.95, 1.9)]
    parts += [stripes([(-wide, 1.155, back + 0.077), (wide, 1.155, back + 0.077), (wide, 1.245, back + 0.077), (-wide, 1.245, back + 0.077)], (0, 0, 1), 20)]
    parts += [stripes([(wide, 1.155, back - 0.077), (-wide, 1.155, back - 0.077), (-wide, 1.245, back - 0.077), (wide, 1.245, back - 0.077)], (0, 0, -1), 20)]
    line = [(back - 0.05, 0.14), (back - 0.05, 1.27), (back + 0.22, 1.27), (back + 0.62, 0.92), (3.98, 0.62), (4.02, 0.12)]
    side = [plate([(wide + 0.03, y, z) for z, y in line], (1, 0, 0), 0.06, paint, 0.012, light)]
    side += [stripes([(wide + 0.03, 0.22, 2.95), (wide + 0.03, 0.22, 3.88), (wide + 0.03, 0.52, 3.88), (wide + 0.03, 0.52, 2.95)], (1, 0, 0), 4)]
    side += [mesh('borda', [(wide + 0.034, 0.594, 3.075), (wide + 0.034, 0.594, 3.505), (wide + 0.034, 0.961, 3.29)], [(0, 1, 2)], [black], (0, 0.7, 3.3))]
    side += [mesh('aviso', [(wide + 0.037, 0.62, 3.12), (wide + 0.037, 0.62, 3.46), (wide + 0.037, 0.91, 3.29)], [(0, 1, 2)], [hazard], (0, 0.7, 3.3)), box((wide + 0.038, 0.755, 3.29), (0.006, 0.09, 0.028), black, 0), box((wide + 0.038, 0.672, 3.29), (0.006, 0.026, 0.028), black, 0)]
    side += [beam((wide - 0.065, 1.23, back + 0.05), (wide - 0.065, 1.13, reel[2] + 0.06), 0.07, 0.09, hazard, 0.012), bar((wide - 0.065, 0.70, back + 0.10), (wide - 0.065, 0.92, back + 0.42), 0.032, frame, 8), bar((wide - 0.065, 0.92, back + 0.42), (wide - 0.065, 1.10, back + 0.68), 0.019, steel, 8)]
    side += [drum((wide + 0.0, 1.12, reel[2]), 0.13, 0.12, black, (1, 0, 0), 14, 0.02), drum((wide + 0.066, 1.12, reel[2]), 0.05, 0.03, 'Red', (1, 0, 0), 8, 0.006)]
    side += [box((wide - 0.10, 1.31, back), (0.14, 0.05, 0.10), black, 0.012), box((wide - 0.10, 1.365, back), (0.10, 0.07, 0.07), 'ClothOrange', 0.016)]
    parts += both(side) + snout(1) + snout(-1)
    parts += [box((0, 0.165, 3.92), (2 * wide - 0.02, 0.035, 0.10), steel, 0.008)]
    count = 36
    for i in range(count + 1):
        x = -wide + 0.10 + i * (2 * wide - 0.20) / count
        parts.append(fang((x, 0.158, 3.95), (x, 0.15, 4.17), 0.045, 0.034, steel, (1, 0, 0), 'MetalLight'))
    return parts


def knives():
    parts = [box((0, 0.198, 3.935), (2 * wide - 0.16, 0.018, 0.05), edge, 0.004)]
    count = 36
    for i in range(count):
        x = -wide + 0.10 + (i + 0.5) * (2 * wide - 0.20) / count
        parts.append(plate([(x - 0.058, 0.205, 3.95), (x + 0.058, 0.205, 3.95), (x + 0.012, 0.205, 4.09), (x - 0.012, 0.205, 4.09)], (0, 1, 0), 0.014, edge, 0, 'White'))
    return parts


def wheel_of_blades():
    x0, y0, z0 = reel
    span = wide - 0.13
    parts = [bar((-span - 0.05, y0, z0), (span + 0.05, y0, z0), 0.062, frame, 10)]
    spot = lambda a, r: (y0 + math.cos(a) * r, z0 + math.sin(a) * r)
    for x in (-span, -span / 2, 0, span / 2, span):
        ends = abs(x) == span
        parts.append(drum((x, y0, z0), 0.13, 0.05, plate_dark, (1, 0, 0), 12, 0.01))
        for k in range(6):
            a = k * math.tau / 6
            y, z = spot(a, 0.50)
            parts.append(beam((x, y0, z0), (x, y, z), 0.035, 0.05, 'Red' if ends else plate_dark, 0.006))
            y1, z1 = spot(a + math.tau / 6, 0.40)
            y2, z2 = spot(a, 0.40)
            parts.append(beam((x, y2, z2), (x, y1, z1), 0.028, 0.035, hazard if k % 2 else black, 0.004))
    for k in range(6):
        a = k * math.tau / 6
        out = Vector((0, math.cos(a), math.sin(a)))
        ahead = Vector((0, -math.sin(a), math.cos(a)))
        c = Vector((0, y0, z0)) + out * 0.505
        parts.append(beam(tuple(c + Vector((-span - 0.03, 0, 0))), tuple(c + Vector((span + 0.03, 0, 0))), 0.062, 0.05, 'Red', 0.01, tuple(out)))
        count = 30
        for i in range(count):
            x = -span + 0.05 + i * (2 * span - 0.10) / (count - 1)
            root = c + Vector((x, 0, 0)) + out * 0.02
            long = 0.165 if i % 2 == 0 else 0.125
            parts.append(fang(tuple(root), tuple(root + out * long + ahead * 0.055), 0.115, 0.03, steel, (1, 0, 0), edge))
    return parts


def screw():
    x0, y0, z0 = auger
    span = wide - 0.06
    parts = [bar((-span, y0, z0), (span, y0, z0), 0.095, plate_dark, 14)]
    for s in (-1, 1):
        verts, faces, tones = [], [], []
        steps, turns = 78, 4.4
        for i in range(steps + 1):
            t = i / steps
            a = t * turns * math.tau * s
            x = s * lerp(span, 0.42, t)
            for r, shift in ((0.09, -0.012), (0.235, -0.007), (0.235, 0.007), (0.09, 0.012)): verts.append((x + shift, y0 + math.cos(a) * r, z0 + math.sin(a) * r))
        for i in range(steps):
            a, b = i * 4, (i + 1) * 4
            faces += [(a, a + 1, b + 1, b), (a + 1, a + 2, b + 2, b + 1), (a + 2, a + 3, b + 3, b + 2)]
            tones += [steel, edge, 'MetalLight']
        faces += [(0, 1, 2, 3), (steps * 4, steps * 4 + 1, steps * 4 + 2, steps * 4 + 3)]
        tones += [steel, steel]
        parts.append(mesh('rosca', verts, faces, tones))
    for i in range(8):
        a = i * math.tau * 0.382
        x = -0.36 + i * 0.103
        parts.append(fang((x, y0 + math.cos(a) * 0.08, z0 + math.sin(a) * 0.08), (x, y0 + math.cos(a) * 0.25, z0 + math.sin(a) * 0.25), 0.05, 0.05, steel, (1, 0, 0), edge))
    return parts


def chopper():
    x0, y0, z0 = 0, 1.24, -3.02
    parts = [bar((-0.86, y0, z0), (0.86, y0, z0), 0.06, frame, 10)]
    for i in range(14):
        a = i * math.tau * 0.382
        x = -0.78 + i * 0.12
        for k in (0, math.pi): parts.append(beam((x, y0, z0), (x, y0 + math.cos(a + k) * 0.17, z0 + math.sin(a + k) * 0.17), 0.05, 0.016, steel, 0.003))
    return parts


def screen():
    c = Vector((1.325, 1.86, -2.20))
    parts = [drum(tuple(c), 0.40, 0.05, frame, (1, 0, 0), 26, 0.012), drum(tuple(c + Vector((0.03, 0, 0))), 0.09, 0.04, 'Red', (1, 0, 0), 12, 0.01)]
    for i in range(16):
        a = i * math.tau / 16
        d = Vector((0, math.cos(a), math.sin(a)))
        parts.append(beam(tuple(c + d * 0.09 + Vector((0.028, 0, 0))), tuple(c + d * 0.38 + Vector((0.028, 0, 0))), 0.014, 0.012, 'MetalLight' if i % 4 else hazard, 0.002, (1, 0, 0)))
    return parts


def ring():
    c = Vector((1.30, 1.86, -2.20))
    return [lathe(tuple(c), [(0.40, 0), (0.40, 0.065), (0.44, 0.072), (0.47, 0.05), (0.47, 0), (0.40, 0)], [dark, light, paint, paint, dark], 26)]


reset()
corpo = sharp(join('Corpo', hull() + tank() + engine_deck() + cab() + pipe() + ring()), 32)
join('Chassi', machine() + walkway())
join('Interior', interior())
join('Vidro', windows())
sharp(join('Plataforma', platform(), hinge), 32)
join('Facas', knives(), (0, 0.198, 3.935))
join('Molinete', wheel_of_blades(), reel)
join('Caracol', screw(), auger)
join('Picador', chopper(), (0, 1.24, -3.02))
join('Tela', screen(), (1.325, 1.86, -2.20))
center = (seat_x, 2.60, 1.80)
join('Volante', steering_wheel(center, 42, 0.195, 0.017, (30, 150, 270)), center)
glows = both([box((x, 3.40, 2.757), (0.15, 0.08, 0.012), 'Flash', 0.003) for x in (0.24, 0.66)] + [box((0.94, 1.85, -3.159), (0.14, 0.10, 0.03), 'CrabShell', 0.006, (18, 0, 0))])
for x in (-0.11, 0.11): glows += lit_gauge((seat_x + x, 2.555, 1.985), 0.056, None)
glows += [box((0.710, 2.722, 1.948), (0.21, 0.14, 0.006), 'ToxicGlow', 0.002, (-8, 26, 0))]
join('FarolAceso', glows)
join('FreioAceso', both([box((0.94, 1.85, -3.163), (0.145, 0.105, 0.03), 'Red', 0.006, (18, 0, 0))]))
join('GiroAceso', lit_beacon((-0.74, 3.51, 1.16), 0.085, 0.15) + lit_beacon((0.74, 3.51, 1.16), 0.085, 0.15))
join('AlertaAceso', both([box((wide - 0.10, 1.367, 2.94), (0.108, 0.078, 0.078), 'Fire', 0.016)]), hinge)
for name, x in (('RodaFE', -1.16), ('RodaFD', 1.16)): farm_wheel(name, (x, big, fz), big, 0.56, rim, dish, 1 if x > 0 else -1, 16, 8, 26, 0.52)
for name, x in (('RodaTE', -1.04), ('RodaTD', 1.04)): farm_wheel(name, (x, small, bz), small, 0.34, rim, dish, 1 if x > 0 else -1, 14, 6, 22, 0.54)
point('Engate', hinge)
point('Assento0', (seat_x, hips, seat_z))
point('Assento1', (-0.52, hips - 0.02, seat_z - 0.06))
point('MaoE', (seat_x - 0.18, 2.62, 1.79))
point('MaoD', (seat_x + 0.18, 2.62, 1.79))
point('Farol0', (-0.45, 3.40, 2.82))
point('Farol1', (0.45, 3.40, 2.82))
point('Escape', (0.86, 3.62, -1.86))
point('Fumaca', (0, 2.8, -2.0))
point('Tampa', (-1.3, 0.84, -0.55))
point('Palha', (0, 1.05, -3.45))
needle('PonteiroV', (seat_x - 0.11, 2.555, 1.985), 0.056)
needle('PonteiroG', (seat_x + 0.11, 2.555, 1.985), 0.056)
seal(('Corpo', 'Interior', 'Chassi', 'Plataforma'), eyes=((seat_x, hips + 0.76, seat_z + 0.1), (-0.5, hips + 0.74, seat_z), (0, 1.9, 5.2), (1.5, 1.2, 4.9), (-1.5, 1.2, 4.9)))
export('FAZENDA/colheitadeira')
if '--buracos' in sys.argv: holes('colheitadeira')
if '--foto' in sys.argv: check(root + '/shots/modelos/colheitadeira.png', angles=(28, 95, 208, 318), size=900, zoom=1.2)
if '--perto' in sys.argv: check(root + '/shots/modelos/colhe_perto.png', angles=(0, 40), pitch=16, size=1100, zoom=2.0)
if '--olho' in sys.argv: eye_view(root + '/shots/modelos/colhe_olho.png', (seat_x, hips + 0.75, seat_z + 0.08), ((0, -10), (0, -34), (70, -14)))
