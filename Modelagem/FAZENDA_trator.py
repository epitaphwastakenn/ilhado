import sys
from FAZENDA_kit import *

rear, front, big, small = -0.92, 1.32, 0.80, 0.50
side_rear, side_front = 0.90, 0.77
deck, hips, seat_z = 0.86, 1.28, -0.64
rim, dish = 'ClothYellow', 'BlossomYellowDark'

widths = [(0.30, 0.365), (1.0, 0.35), (1.6, 0.33), (1.82, 0.31), (1.90, 0.28)]
tops = [(0.30, 1.50), (1.0, 1.465), (1.6, 1.42), (1.82, 1.38), (1.90, 1.31)]


def hood():
    sections = []
    for z in (0.30, 0.66, 1.0, 1.3, 1.6, 1.82, 1.90):
        w, t = curve(widths, z), curve(tops, z)
        sections.append([(0, 0.84, z), (w * 0.96, 0.84, z), (w, 0.88, z), (w, t - 0.13, z), (w * 0.86, t - 0.03, z), (w * 0.45, t, z), (0, t + 0.006, z)])
    half = loft(sections, [dark, dark, paint, paint, light, light], lambda m: Vector((0, m.y, 1.12)), False, (True, True), paint)
    parts = both([sharp(half, 30)])
    face = 1.905
    parts += [box((0, 1.075, face), (0.47, 0.42, 0.03), black, 0.03)]
    parts += [box((0, 0.905 + i * 0.052, face + 0.014), (0.42, 0.018, 0.03), steel, 0.005) for i in range(5)]
    parts += [box((0, 1.05, face + 0.018), (0.03, 0.34, 0.034), paint, 0.008), box((0, 1.295, face + 0.0), (0.2, 0.05, 0.04), light, 0.012), box((0, 1.295, face + 0.022), (0.14, 0.022, 0.01), 'PlasterCream', 0.003)]
    trimming = []
    trimming += [drum((0.145, 1.205, face + 0.02), 0.075, 0.05, 'MetalPlate', (0, 0, 1), 16, 0.01), drum((0.145, 1.205, face + 0.044), 0.062, 0.014, 'PlasterCream', (0, 0, 1), 16, 0.004)]
    for i in range(7):
        z = 0.62 + i * 0.105
        trimming.append(box((curve(widths, z) + 0.004, 1.06, z), (0.014, 0.21, 0.045), black, 0.004, (0, 0, 0)))
    zs = [0.36, 0.7, 1.0, 1.35, 1.7]
    trimming.append(ribbon([(curve(widths, z), 1.255 - (z - 0.36) * 0.028, z) for z in zs], [(1, 0, 0)] * 5, 0.055, 0.004, 'PlasterCream', (0, 1, 0)))
    trimming += [box((curve(widths, 0.48) + 0.012, 1.0, 0.44), (0.02, 0.05, 0.08), trim, 0.006), ribbon([(curve(widths, z), 0.92, z) for z in zs], [(1, 0, 0)] * 5, 0.018, 0.004, dark, (0, 1, 0))]
    parts += both(trimming)
    parts += [drum((0.0, 1.475, 0.62), 0.045, 0.05, plate_dark, (0, 1, 0), 10, 0.01)]
    return parts


def cowl():
    parts = [box((0, 1.18, 0.24), (0.76, 0.66, 0.16), dark, 0.03), box((0, 1.52, 0.225), (0.62, 0.05, 0.20), dark, 0.02)]
    parts += both([box((0.475, 0.98, 0.40), (0.40, 0.27, 0.035), paint, 0.012, None, light)])
    return parts


def fenders():
    reach = 0.94
    marks = [8, 24, 40, 56, 72, 88, 104, 120, 136, 152, 168]
    rows = []
    for a in marks:
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a))
        rows.append([(x, big + (reach + r) * s, rear + (reach + r) * c) for x, r in ((0.585, 0.0), (1.09, 0.0), (1.145, -0.02), (1.16, -0.05), (1.16, -0.13), (1.135, -0.13), (1.135, -0.055), (1.08, -0.035), (0.585, -0.035))])
    tones = [light, paint, paint, paint, dark, black, black, black, dark]
    middle = lambda m: None
    skin = mesh_loop(rows, tones)
    wall = [(0.60, deck - 0.02, rear + 1.0)] + [(0.60, big + (reach - 0.01) * math.sin(math.radians(a)), rear + (reach - 0.01) * math.cos(math.radians(a))) for a in marks] + [(0.60, deck + 0.02, rear - 0.6), (0.60, deck - 0.02, rear - 0.5)]
    parts = [skin, plate(wall, (-1, 0, 0), 0.03, paint, 0.0, dark)]
    parts += [box((0.94, 1.30, rear - 0.935 + 0.05), (0.30, 0.13, 0.06), trim, 0.016, (-24, 0, 0)), box((0.87, 1.30, rear - 0.915), (0.11, 0.09, 0.03), 'Red', 0.008, (-24, 0, 0)), box((1.0, 1.30, rear - 0.915), (0.11, 0.09, 0.03), 'ClothOrange', 0.008, (-24, 0, 0))]
    parts += [tube([(0.66, 1.755, rear + 0.30), (0.66, 1.90, rear + 0.24), (0.66, 1.92, rear - 0.12), (0.66, 1.755, rear - 0.20)], 0.017, frame, 6)]
    parts += [drum((0.95, 1.80, rear + 0.40), 0.05, 0.05, trim, (0, 0, 1), 10, 0.01), drum((0.95, 1.80, rear + 0.43), 0.04, 0.02, 'ClothOrange', (0, 0, 1), 10, 0.006), box((0.95, 1.75, rear + 0.40), (0.03, 0.08, 0.03), trim, 0.006)]
    return both(parts)


def mesh_loop(rows, tones):
    count = len(rows[0])
    verts = [v for row in rows for v in row]
    faces, colors = [], []
    for i in range(len(rows) - 1):
        for j in range(count):
            k = (j + 1) % count
            faces.append((i * count + j, i * count + k, (i + 1) * count + k, (i + 1) * count + j))
            colors.append(tones[j])
    faces += [tuple(range(count)), tuple((len(rows) - 1) * count + j for j in range(count))]
    colors += [paint, paint]
    return sharp(mesh('para-lama', verts, faces, colors), 30)


def canopy():
    top = 2.50
    posts = [beam((0.60, 0.90, 0.385), (0.585, top, 0.20), 0.055, 0.055, frame, 0.012), beam((0.625, 1.50, rear - 0.28), (0.595, top, rear - 0.22), 0.06, 0.07, frame, 0.012), beam((0.60, 2.16, rear - 0.23), (0.59, 2.44, rear + 0.10), 0.04, 0.04, frame, 0.008)]
    posts += [drum((0.50, top - 0.045, 0.33), 0.062, 0.07, black, (0, 0, 1), 12, 0.012), drum((0.50, top - 0.045, 0.37), 0.05, 0.014, 'PlasterCream', (0, 0, 1), 12, 0.004), box((0.50, top + 0.01, 0.33), (0.03, 0.05, 0.04), frame, 0.006)]
    posts += [drum((0.50, top - 0.045, rear - 0.44), 0.062, 0.07, black, (0, 0, 1), 12, 0.012), drum((0.50, top - 0.045, rear - 0.48), 0.05, 0.014, 'PlasterCream', (0, 0, 1), 12, 0.004), box((0.50, top + 0.01, rear - 0.44), (0.03, 0.05, 0.04), frame, 0.006)]
    posts += [tube([(0.60, 1.86, 0.27), (0.78, 1.92, 0.30), (0.84, 1.96, 0.30)], 0.012, frame, 6), box((0.88, 1.98, 0.30), (0.15, 0.24, 0.05), black, 0.018), box((0.88, 1.98, 0.27), (0.12, 0.2, 0.012), 'PlasterSky', 0.004)]
    parts = both(posts)
    parts += both([slab_roof(0.44, rear - 0.52, 0.76, top, 0.085, 0.035)])
    parts += [beam((-0.6, top - 0.03, rear - 0.23), (0.6, top - 0.03, rear - 0.23), 0.05, 0.05, frame, 0.01, (0, 1, 0))]
    parts += beacon((0.0, top + 0.13, rear - 0.12))
    return parts


def machine():
    parts = [box((0, 0.70, 1.06), (0.46, 0.36, 1.52), frame, 0.03), box((0, 0.86, 1.0), (0.54, 0.06, 1.3), plate_dark, 0.01), box((0, 0.74, -0.38), (0.52, 0.42, 1.42), plate_dark, 0.05), box((0, 0.98, -0.62), (0.40, 0.16, 0.44), frame, 0.03), box((0, 0.88, rear - 0.14), (0.62, 0.42, 0.44), plate_dark, 0.06)]
    parts += both([lathe((0.30, big, rear), [(0.0, 0), (0.20, 0), (0.19, 0.06), (0.125, 0.16), (0.115, 0.36), (0.15, 0.40), (0.15, 0.46), (0, 0.46)], [plate_dark, plate_dark, plate_dark, plate_dark, plate_dark, frame, frame], 14)])
    parts += [beam((-0.62, 0.52, front), (0.62, 0.52, front), 0.14, 0.12, plate_dark, 0.02, (0, 1, 0)), box((0, 0.56, front), (0.24, 0.18, 0.24), frame, 0.03), bar((-0.60, 0.47, front - 0.17), (0.60, 0.47, front - 0.17), 0.018, steel, 6)]
    parts += both([box((0.60, 0.51, front), (0.09, 0.22, 0.11), frame, 0.02), box((0.60, 0.47, front - 0.09), (0.05, 0.04, 0.2), frame, 0.01)])
    parts += [box((0, 0.74, 1.95), (0.42, 0.2, 0.2), frame, 0.03)] + [box((x, 0.70, 2.10), (0.082, 0.33, 0.20), plate_dark if i % 2 else 'MetalLight', 0.02) for i, x in enumerate((-0.18, -0.09, 0.0, 0.09, 0.18))] + [bar((-0.23, 0.80, 2.10), (0.23, 0.80, 2.10), 0.02, frame, 6)]
    parts += [box((0.27, 0.76, 1.22), (0.13, 0.2, 0.34), 'MetalLight', 0.03), drum((0.33, 0.66, 0.86), 0.055, 0.17, 'ClothOrange', (0, 1, 0), 12, 0.014), drum((0.33, 0.755, 0.86), 0.06, 0.03, frame, (0, 1, 0), 12, 0.006), drum((-0.31, 0.75, 1.36), 0.085, 0.14, 'MetalLight', (0, 0, 1), 12, 0.016), drum((-0.31, 0.75, 1.27), 0.06, 0.05, frame, (0, 0, 1), 12, 0.01), box((-0.29, 0.72, 0.95), (0.12, 0.16, 0.36), 'MetalLight', 0.025), tube([(-0.30, 0.82, 0.86), (-0.34, 0.80, 0.70), (-0.31, 0.72, 0.52)], 0.018, black, 6), tube([(0.30, 0.86, 1.3), (0.36, 0.84, 1.1), (0.36, 0.72, 0.98)], 0.014, 'Rust', 6)]
    parts += both([box((0.47, deck - 0.02, 0.0), (0.44, 0.04, 0.84), plate_dark, 0.01), box((0.50, deck - 0.09, 0.12), (0.06, 0.12, 0.5), frame, 0.01)] + [box((0.45, deck + 0.004, z), (0.34, 0.012, 0.03), 'MetalLight', 0.003) for z in (-0.28, -0.14, 0.0, 0.14, 0.28)] + [box((0.69, 0.53, 0.06), (0.20, 0.035, 0.32), plate_dark, 0.008), beam((0.62, 0.84, 0.20), (0.62, 0.53, 0.20), 0.03, 0.03, frame, 0.006), beam((0.62, 0.84, -0.08), (0.62, 0.53, -0.08), 0.03, 0.03, frame, 0.006)])
    parts += [drum((0.20, 1.47, 1.22), 0.055, 0.14, frame, (0, 1, 0), 12, 0.01), drum((0.20, 1.76, 1.22), 0.088, 0.46, 'MetalLight', (0, 1, 0), 14, 0.03), drum((0.20, 1.62, 1.22), 0.093, 0.03, frame, (0, 1, 0), 14, 0.006), drum((0.20, 1.90, 1.22), 0.093, 0.03, frame, (0, 1, 0), 14, 0.006), tube([(0.20, 1.96, 1.22), (0.20, 2.22, 1.22), (0.20, 2.32, 1.17)], 0.04, 'MetalLight', 10), drum((0.20, 2.345, 1.145), 0.05, 0.014, frame, (0, 1, -0.6), 10, 0.004)]
    parts += [drum((-0.20, 1.48, 1.02), 0.045, 0.16, frame, (0, 1, 0), 10, 0.01), drum((-0.20, 1.60, 1.02), 0.085, 0.10, plate_dark, (0, 1, 0), 14, 0.02), drum((-0.20, 1.665, 1.02), 0.075, 0.05, 'Glass', (0, 1, 0), 14, 0.008), drum((-0.20, 1.705, 1.02), 0.092, 0.04, paint, (0, 1, 0), 14, 0.014)]
    return parts


def hitch():
    back = -2.02
    parts = both([beam((0.26, 0.60, rear - 0.26), (0.36, 0.50, back - 0.10), 0.05, 0.07, frame, 0.012), beam((0.34, 0.92, rear - 0.30), (0.34, 0.56, back + 0.14), 0.03, 0.03, steel, 0.006), beam((0.36, 0.44, back + 0.06), (0.36, 0.44, back - 0.44), 0.06, 0.06, frame, 0.01), beam((0.36, 0.44, back + 0.05), (0.36, 0.98, back + 0.05), 0.05, 0.05, frame, 0.01)])
    parts += [beam((0, 0.98, rear - 0.34), (0, 0.98, back + 0.05), 0.045, 0.045, steel, 0.01), beam((-0.40, 0.98, back + 0.05), (0.40, 0.98, back + 0.05), 0.05, 0.05, frame, 0.01, (0, 1, 0)), beam((-0.40, 0.44, back - 0.42), (0.40, 0.44, back - 0.42), 0.05, 0.05, frame, 0.01, (0, 1, 0))]
    low, high, near, far, wide = 0.49, 0.93, back + 0.01, back - 0.47, 0.60
    middle = (near + far) / 2
    for i in range(3):
        y = low + 0.075 + i * 0.147
        tone = 'PlankLight' if i % 2 == 0 else 'WoodLight'
        parts += [box((0, y, z), (2 * wide, 0.135, 0.04), tone, 0.01) for z in (near - 0.02, far + 0.02)] + [box((x, y, middle), (0.04, 0.135, near - far - 0.05), tone, 0.01) for x in (-wide + 0.02, wide - 0.02)]
    parts += [box((x, (low + high) / 2, z), (0.07, high - low + 0.02, 0.07), 'WoodDark', 0.01) for x in (-wide + 0.01, wide - 0.01) for z in (near - 0.01, far + 0.01)]
    parts += [box((0, low + 0.015, middle), (2 * wide - 0.06, 0.03, near - far - 0.06), 'WoodDark', 0)]
    parts += [box((-0.36 + i * 0.24, high + 0.018, middle), (0.225, 0.035, near - far + 0.03), 'PlankLight' if i % 2 else 'WoodLight', 0.01) for i in range(4)] + [box((x, high + 0.044, middle), (0.07, 0.02, near - far + 0.05), frame, 0.004) for x in (-0.33, 0.33)] + [box((0, high - 0.02, far - 0.012), (0.10, 0.12, 0.03), 'Brass', 0.01)]
    parts += [box((x, high + 0.018, middle), (0.13, 0.035, near - far + 0.03), 'WoodLight', 0.01) for x in (-0.545, 0.545)]
    parts += [box((0, 0.70, far - 0.018), (0.5, 0.17, 0.02), 'WoodDark', 0.004)] + number_plate(0.70, far - 0.036, -1)
    return parts


def interior():
    parts = seat((0, hips - 0.01, seat_z), 0.50, 0.40, 'ClothBlack', 'Leather', 7, False, 0.46)
    parts += [box((0, 0.955, seat_z + 0.02), (0.36, 0.08, 0.36), frame, 0.02)] + both([tube([(0.27, 1.16, seat_z - 0.18), (0.31, 1.42, seat_z - 0.16), (0.31, 1.44, seat_z + 0.10)], 0.018, frame, 6), box((0.31, 1.455, seat_z + 0.0), (0.07, 0.035, 0.24), 'ClothBlack', 0.012)])
    parts += [box((0, 1.445, 0.135), (0.56, 0.21, 0.05), black, 0.016, (-14, 0, 0))]
    for x, r in ((-0.15, 0.062), (0.15, 0.062)): parts += gauge((x, 1.45, 0.095), r, 'ClothWhite', None)
    parts += gauge((0, 1.48, 0.10), 0.030, 'ClothWhite', 20) + [drum((x, 1.385, 0.108), 0.014, 0.03, c, (0, 0, 1), 8, 0.003) for x, c in ((-0.05, 'Red'), (0.0, 'ClothOrange'), (0.05, 'ClothGreen'))]
    parts += [tube([(0, 1.02, 0.10), (0, 1.36, 0.04), (0, 1.60, -0.14)], 0.03, black, 8), box((0, 1.04, 0.13), (0.12, 0.3, 0.1), frame, 0.02)]
    parts += [tube([(0.24, 1.0, -0.12), (0.26, 1.24, -0.20)], 0.013, steel, 6), drum((0.262, 1.255, -0.205), 0.03, 0.05, 'Red', (0, 1, -0.3), 10, 0.012), tube([(-0.24, 0.96, -0.10), (-0.27, 1.20, -0.16)], 0.013, steel, 6), drum((-0.272, 1.215, -0.165), 0.03, 0.05, black, (0, 1, -0.3), 10, 0.012), tube([(0.40, 1.30, seat_z + 0.30), (0.40, 1.52, seat_z + 0.36)], 0.011, steel, 6), drum((0.40, 1.53, seat_z + 0.363), 0.024, 0.04, 'ClothOrange', (0, 1, 0.2), 8, 0.01), box((0.46, 1.24, seat_z + 0.29), (0.2, 0.16, 0.3), dark, 0.02)]
    parts += [box((x, 0.95, 0.16), (w, 0.11, 0.02), steel, 0.006, (-28, 0, 0)) for x, w in ((-0.32, 0.09), (0.26, 0.08), (0.37, 0.07))]
    return parts


reset()
corpo = sharp(join('Corpo', hood() + cowl() + fenders() + canopy()), 32)
join('Chassi', machine() + hitch())
join('Interior', interior())
center = (0, 1.615, -0.16)
join('Volante', steering_wheel(center, 40, 0.20, 0.017, (30, 150, 270)), center)
glows = both([drum((0.145, 1.205, 1.957), 0.058, 0.012, 'Flash', (0, 0, 1), 16, 0.003), drum((0.50, 2.455, 0.379), 0.046, 0.012, 'Flash', (0, 0, 1), 12, 0.003), drum((0.50, 2.455, rear - 0.489), 0.046, 0.012, 'Flash', (0, 0, 1), 12, 0.003), box((0.87, 1.30, rear - 0.921), (0.10, 0.08, 0.03), 'CrabShell', 0.006, (-24, 0, 0))])
for x in (-0.15, 0.15): glows += lit_gauge((x, 1.45, 0.095), 0.062, None)
join('FarolAceso', glows)
join('FreioAceso', both([box((0.87, 1.30, rear - 0.926), (0.105, 0.085, 0.03), 'Red', 0.006, (-24, 0, 0))]))
join('GiroAceso', lit_beacon((0.0, 2.63, rear - 0.12)))
for name, x in (('RodaTE', -side_rear), ('RodaTD', side_rear)): farm_wheel(name, (x, big, rear), big, 0.46, rim, dish, 1 if x > 0 else -1, 16, 8, 26, 0.58)
for name, x in (('RodaFE', -side_front), ('RodaFD', side_front)): farm_wheel(name, (x, small, front), small, 0.30, rim, dish, 1 if x > 0 else -1, 14, 6, 22, 0.56)
point('Assento0', (0, hips, seat_z))
point('MaoE', (-0.185, 1.64, -0.17))
point('MaoD', (0.185, 1.64, -0.17))
point('Farol0', (-0.2, 1.205, 2.0))
point('Farol1', (0.2, 1.205, 2.0))
point('Escape', (0.20, 2.40, 1.12))
point('Fumaca', (0, 1.42, 1.3))
point('Tampa', (0, 0.9, -2.5))
needle('PonteiroV', (-0.15, 1.45, 0.095), 0.062)
needle('PonteiroG', (0.15, 1.45, 0.095), 0.062)
seal(eyes=((0, hips + 0.76, seat_z + 0.1), (0.9, 1.7, 0.6), (-0.9, 1.7, 0.6)))
export('FAZENDA/trator')
if '--buracos' in sys.argv: holes('trator')
if '--foto' in sys.argv: check(root + '/shots/modelos/trator.png', size=700)
if '--perto' in sys.argv: check(root + '/shots/modelos/trator_perto.png', angles=(60, 160), pitch=8, size=900, zoom=1.35)
if '--olho' in sys.argv: eye_view(root + '/shots/modelos/trator_olho.png', (0, hips + 0.75, seat_z + 0.08), ((0, -10), (0, -38)))
