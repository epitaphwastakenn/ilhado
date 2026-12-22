import sys
from VEIC_kit import *

axles, track, radius, tire = (2.25, -1.05, -2.25), 0.94, 0.52, 0.34
hub = radius
nose, back, front_bed, tail = 3.12, 1.32, 1.12, -3.30
half, floor, belt_line, sill, eaves = 1.12, 0.96, 1.72, 1.80, 2.66


def arc(center, reach, start, end, steps=8):
    return [(center + reach * math.cos(math.radians(lerp(start, end, i / steps))), hub + reach * math.sin(math.radians(lerp(start, end, i / steps)))) for i in range(steps + 1)]


def cab():
    c = axles[0]
    line = [(nose, 0.78), (nose, belt_line), (nose - 0.06, sill), (back, sill), (back, 0.86)]
    line += [(c - 0.62, 0.86)] + [(z, y) for z, y in arc(c, 0.68, 157, 23)] + [(c + 0.62, 0.78)]
    parts = [plate([(half, y, z) for z, y in line], (1, 0, 0), 0.05, paint, 0.014, light)]
    ring = arc(c, 0.68, 157, 23, 10)
    parts.append(sharp(loft([[(half - 0.03, y, z), (half + 0.07, y, z), (half + 0.07, y + 0.05, z), (half - 0.01, y + 0.07, z)] for z, y in ring], [trim, trim, trim], lambda m: P(half, 0.4, c)), 40))
    well = loft([[(half - 0.03, y, z), (0.66, y, z)] for z, y in arc(c, 0.66, 178, 2, 10)], black, (0, 0, 0))
    for poly in well.data.polygons:
        if poly.normal.dot(P(0.8, hub, c) - poly.center) < 0: poly.flip()
    parts.append(well)
    parts.append(box((0.64, 0.9, c), (0.03, 0.75, 1.5), black, 0))
    parts += [beam((half - 0.045, sill - 0.03, nose - 0.08), (half - 0.11, eaves, nose - 0.24), 0.10, 0.11, paint, 0.016), beam((half - 0.04, sill - 0.02, back + 0.06), (half - 0.10, eaves, back + 0.08), 0.09, 0.14, paint, 0.016)]
    parts += [beam((half - 0.035, sill + 0.0, nose - 0.62), (half - 0.095, eaves, nose - 0.68), 0.045, 0.06, black, 0.008)]
    for z in (nose - 0.66, back + 0.16): parts += [box((half + 0.006, 1.30, z), (0.012, 0.86, 0.016), black, 0)]
    parts += [box((half + 0.006, 0.93, 2.02), (0.012, 0.014, 0.9), black, 0), box((half + 0.012, 1.40, 1.72), (0.014, 0.06, 0.22), black, 0.004), box((half + 0.034, 1.41, 1.72), (0.022, 0.028, 0.18), trim, 0.008)]
    parts += [box((half - 0.02, 0.52, 1.52), (0.3, 0.05, 0.36), 'MetalDark', 0.012), box((half - 0.04, 0.76, 1.52), (0.24, 0.04, 0.3), trim, 0.01), box((half - 0.1, 0.62, 1.34), (0.04, 0.5, 0.04), 'MetalDark', 0.008)]
    parts += [tube([(half - 0.08, 2.52, nose - 0.18), (half + 0.20, 2.44, nose + 0.05), (half + 0.20, 1.98, nose + 0.05), (half - 0.02, 1.90, nose - 0.04)], 0.016, 'MetalDark', 6), box((half + 0.21, 2.2, nose + 0.05), (0.2, 0.4, 0.06), black, 0.02, (0, -12, 0)), box((half + 0.216, 2.2, nose + 0.017), (0.16, 0.34, 0.01), 'PlasterSky', 0.004, (0, -12, 0))]
    parts += [box((0.80, 1.10, nose + 0.02), (0.34, 0.28, 0.06), trim, 0.02), drum((0.80, 1.10, nose + 0.05), 0.105, 0.04, 'MetalPlate', (0, 0, 1), 16, 0.01), drum((0.80, 1.10, nose + 0.066), 0.088, 0.024, 'PlasterCream', (0, 0, 1), 16, 0.006), box((1.02, 1.10, nose + 0.012), (0.08, 0.2, 0.07), 'ClothOrange', 0.014)]
    parts += [tube([(0.66, 0.9, nose + 0.12), (0.66, 1.36, nose + 0.14), (0.95, 1.36, nose + 0.14), (0.95, 0.9, nose + 0.12)], 0.016, 'MetalDark', 6), box((0.80, 0.58, nose + 0.15), (0.08, 0.14, 0.12), 'MetalDark', 0.02), tube([(0.80, 0.54, nose + 0.18), (0.80, 0.50, nose + 0.26), (0.80, 0.58, nose + 0.28), (0.80, 0.63, nose + 0.22)], 0.02, 'Red', 6)]
    parts += [tube([(0.60, sill + 0.05, nose - 0.02), (0.16, sill + 0.30, nose - 0.06)], 0.012, black, 5), tube([(0.60, sill + 0.05, nose - 0.02), (0.58, sill - 0.02, nose + 0.01)], 0.014, black, 5)]
    parts += [box((0.7, eaves + 0.16, nose - 0.42), (0.09, 0.05, 0.09), 'ClothOrange', 0.014)]
    parts = both(parts)
    parts += [box((0, 1.25, nose - 0.02), (2 * half - 0.02, 0.96, 0.06), paint, 0.02, None, light), box((0, 1.765, nose - 0.05), (2 * half - 0.06, 0.09, 0.08), light, 0.02), box((0, 0.68, nose + 0.08), (2.3, 0.26, 0.2), dark, 0.05), box((0, 0.68, nose + 0.186), (1.1, 0.08, 0.016), black, 0.004)]
    parts += [box((0, 1.12, nose + 0.012), (1.12, 0.44, 0.03), black, 0.012)] + [box((0, 0.955 + i * 0.066, nose + 0.034), (1.08, 0.026, 0.03), dark, 0.006) for i in range(6)]
    parts += [box((0, 1.52, nose + 0.014), (0.5, 0.09, 0.02), trim, 0.01), box((0, 1.52, nose + 0.027), (0.34, 0.03, 0.01), 'MetalLight', 0.004)]
    parts += [box((0, 1.34, back + 0.02), (2 * half - 0.06, 0.94, 0.05), dark, 0.012), box((-0.78, 2.22, back + 0.05), (0.5, 0.9, 0.05), paint, 0.012), box((0.78, 2.22, back + 0.05), (0.5, 0.9, 0.05), paint, 0.012), box((0, 1.92, back + 0.05), (1.2, 0.28, 0.05), paint, 0.012), box((0, 2.55, back + 0.05), (1.2, 0.24, 0.05), paint, 0.012)]
    parts += number_plate(0.68, nose + 0.2, 1)
    parts += both([slab_roof(nose - 0.2, back + 0.02, half - 0.05, eaves - 0.02, 0.15, 0.04)])
    parts += [drum((0.32, eaves + 0.17, 2.0), 0.30, 0.05, trim, (0, 1, 0), 16, 0.016), drum((0.32, eaves + 0.20, 2.0), 0.24, 0.03, dark, (0, 1, 0), 16, 0.012)]
    parts += [tube([(-0.92, 2.6, back + 0.02), (-0.92, 3.5, back - 0.12)], 0.008, 'MetalDark', 4)]
    return parts


def chassis():
    parts = both([box((0.42, 0.78, -0.1), (0.12, 0.22, 6.2), 'MetalDark', 0.014), drum((0.86, 0.72, 0.42), 0.27, 0.9, 'MetalPlate', (0, 0, 1), 16, 0.03), box((0.86, 0.72, 0.16), (0.57, 0.57, 0.05), 'MetalDark', 0.01), box((0.86, 0.72, 0.68), (0.57, 0.57, 0.05), 'MetalDark', 0.01)])
    parts += [box((0, 0.78, z), (0.9, 0.14, 0.12), 'MetalDark', 0.012) for z in (-3.1, -1.65, -0.3, 1.1)]
    parts += [tube([(-0.80, hub, z), (0.80, hub, z)], 0.075, 'MetalDark', 8) for z in axles] + [drum((0, hub, z), 0.2, 0.26, 'MetalDark', (1, 0, 0), 12, 0.07) for z in axles]
    parts += [tube([(-0.98, 0.9, 1.22), (-0.98, 2.72, 1.22), (-0.98, 2.86, 1.16)], 0.06, 'MetalPlate', 8), drum((-0.98, 1.6, 1.22), 0.095, 0.8, trim, (0, 1, 0), 10, 0.02)]
    parts += both([box((0.94, 0.56, -2.92), (0.36, 0.52, 0.02), black, 0.004)])
    return parts


def bed():
    parts = [box((0, 1.05, (front_bed + tail) / 2), (2.3, 0.14, front_bed - tail), dark, 0.02)]
    parts += [box((x * 0.31, 1.135, (front_bed + tail) / 2), (0.295, 0.03, front_bed - tail - 0.08), 'PlankDark' if x % 2 else 'WoodDark', 0.006) for x in range(-3, 4)]
    length, middle = front_bed - tail, (front_bed + tail) / 2
    wall = [box((1.13, 1.33, middle), (0.05, 0.36, length), paint, 0.012), box((1.13, 1.53, middle), (0.08, 0.05, length + 0.02), light, 0.014)]
    wall += [box((1.165, 1.31, tail + 0.2 + i * (length - 0.4) / 5), (0.05, 0.46, 0.09), dark, 0.012) for i in range(6)]
    wall += [box((0.86, 1.50, middle), (0.40, 0.05, length - 0.3), 'PlankLight', 0.012), box((1.05, 1.86, middle), (0.035, 0.16, length - 0.3), 'PlankLight', 0.01)]
    wall += [box((0.72, 1.31, tail + 0.4 + i * (length - 0.8) / 3), (0.05, 0.34, 0.05), 'MetalDark', 0.008) for i in range(4)]
    wall += [box((0.98, 0.92, tail - 0.02), (0.24, 0.16, 0.06), trim, 0.014), box((1.03, 0.92, tail - 0.056), (0.1, 0.1, 0.016), 'Red', 0.006), box((0.92, 0.92, tail - 0.056), (0.08, 0.1, 0.016), 'White', 0.006)]
    parts += both(wall)
    parts += [box((0, 1.33, front_bed - 0.02), (2.2, 0.42, 0.05), paint, 0.012), box((0, 1.31, tail + 0.02), (2.2, 0.36, 0.05), paint, 0.014), box((0, 1.31, tail - 0.012), (1.8, 0.2, 0.02), dark, 0.01), box((0, 1.51, tail + 0.02), (2.24, 0.04, 0.07), light, 0.012)]
    parts += both([box((0.6, 0.78, tail - 0.05), (0.1, 0.42, 0.05), 'MetalDark', 0.012), box((0.45, 0.58, tail - 0.08), (0.4, 0.04, 0.14), 'MetalDark', 0.01)])
    parts += number_plate(0.92, tail - 0.03, -1)
    return parts


def dome(u, sag=0.0):
    a = math.pi * u
    x, y = -math.cos(a), max(0.0, math.sin(a))
    return math.copysign(abs(x) ** 0.55, x) * (1.13 - sag * 0.4), 1.56 + y ** 0.55 * (1.42 - sag)


def canvas():
    hoops = 5
    steps = 14
    sections = []
    for i in range((hoops - 1) * 4 + 1):
        t = i / ((hoops - 1) * 4)
        z = lerp(front_bed - 0.02, tail + 0.04, t)
        sag = abs(math.sin(t * math.pi * (hoops - 1))) * 0.045
        sections.append([(*dome(j / steps, sag), z) for j in range(steps + 1)])
    outer = loft(sections, dark, lambda m: Vector((0, m.y, 1.7)))
    inner = loft([[(x * 0.975, y - 0.03, z) for x, y, z in s] for s in sections], 'ClothBrown', lambda m: Vector((0, m.y, 1.7)))
    inner.data.flip_normals()
    parts = [sharp(outer, 50), sharp(inner, 50)]
    for k in range(hoops):
        z = lerp(front_bed - 0.02, tail + 0.04, k / (hoops - 1))
        parts.append(tube([(dome(j / steps)[0] * 1.012, dome(j / steps)[1] + 0.012, z) for j in range(steps + 1)], 0.026, 'Leather', 6))
    wall = [(*dome(j / steps, 0.02), front_bed - 0.03) for j in range(steps + 1)]
    parts.append(mesh('lona', wall, [tuple(range(len(wall)))], [dark], (0, 2, 0), True))
    flap = [box((s * 0.62, 2.80, tail + 0.02), (0.74, 0.16, 0.13), 'ClothBrown', 0.05, (0, 0, -s * 13)) for s in (-1, 1)]
    parts += flap + [box((s * x, 2.80 + (0.03 if x < 0.6 else -0.1), tail + 0.02), (0.035, 0.24, 0.16), 'Leather', 0.008) for s in (-1, 1) for x in (0.42, 0.84)]
    for s in (-1, 1):
        for k in range(8):
            z = lerp(front_bed - 0.3, tail + 0.3, k / 7)
            parts.append(tube([(s * 1.145, 1.66, z), (s * 1.17, 1.56, z + 0.05), (s * 1.17, 1.42, z + 0.03)], 0.009, 'Rope', 4))
    star = []
    for i in range(10):
        a = math.radians(90 + i * 36)
        reach = 0.26 if i % 2 == 0 else 0.11
        star.append((math.sin(a) * reach, math.cos(a) * reach))
    for s in (-1, 1): parts.append(mesh('estrela', [(s * 1.152, 2.02 + y, -1.0 + z) for y, z in star], [tuple(range(10))], ['ClothWhite'], (0, 2.0, -1.0)))
    return parts


def windows():
    shift = 0.02
    out = both([pane([(half - 0.05, sill, nose - 0.10), (half - 0.05, sill, nose - 0.60), (half - 0.115, eaves, nose - 0.66), (half - 0.115, eaves, nose - 0.26)]), pane([(half - 0.05, sill, nose - 0.64), (half - 0.05, sill, back + 0.10), (half - 0.115, eaves, back + 0.12), (half - 0.115, eaves, nose - 0.70)])])
    for a, b in ((-1.02, -0.03), (0.03, 1.02)): out.append(pane([(a, sill + 0.0, nose - 0.06), (b, sill + 0.0, nose - 0.06), (b * 0.95, eaves, nose - 0.23), (a * 0.95, eaves, nose - 0.23)]))
    out.append(pane([(-0.55, 2.06, back + 0.05), (0.55, 2.06, back + 0.05), (0.55, 2.44, back + 0.05), (-0.55, 2.44, back + 0.05)]))
    return out


def interior():
    cloth, line, plastic, soft = 'ClothOlive', 'Ichor', 'MetalDark', 'ClothBlack'
    parts = [box((0, 1.02, 2.2), (2.1, 0.05, 1.75), soft, 0.01), box((0, 1.13, 2.10), (0.66, 0.22, 1.3), plastic, 0.05), box((0, 1.62, nose - 0.24), (2.1, 0.24, 0.32), plastic, 0.05), box((0, 1.40, nose - 0.2), (2.1, 0.26, 0.2), soft, 0.03)]
    parts += [box((-0.58, 1.74, nose - 0.36), (0.6, 0.12, 0.2), plastic, 0.04, (-10, 0, 0)), box((-0.58, 1.72, nose - 0.462), (0.52, 0.12, 0.012), black, 0.006, (-14, 0, 0))]
    for x, r in ((-0.72, 0.05), (-0.58, 0.05), (-0.45, 0.034)): parts += gauge((x, 1.725, nose - 0.474), r, 'ClothWhite', 30 if r < 0.04 else None)
    parts += [box((0.5, 1.64, nose - 0.41), (0.7, 0.1, 0.012), soft, 0.006), tube([(0.24, 1.78, nose - 0.3), (0.86, 1.78, nose - 0.3)], 0.015, 'MetalPlate', 6), box((0, 1.62, nose - 0.41), (0.2, 0.16, 0.012), black, 0.006), box((0, 1.65, nose - 0.418), (0.13, 0.05, 0.008), 'ClothGreen', 0.003)]
    parts += seat((-0.60, 1.42, 1.98), 0.56, 0.62, cloth, line, 6) + seat((0.60, 1.42, 1.98), 0.56, 0.62, cloth, line, 6)
    parts += [box((x, 1.11, 2.04), (0.44, 0.18, 0.42), 'MetalDark', 0.02) for x in (-0.6, 0.6)]
    parts += [tube([(-0.12, 1.24, 2.34), (-0.12, 1.62, 2.22)], 0.017, 'MetalPlate', 6), drum((-0.12, 1.64, 2.214), 0.038, 0.06, black, (0, 1, -0.3), 10, 0.014), tube([(0.02, 1.24, 2.30), (0.02, 1.46, 2.24)], 0.013, 'MetalPlate', 6), drum((0.02, 1.47, 2.237), 0.026, 0.04, 'Red', (0, 1, -0.2), 8, 0.01)]
    parts += both([box((half - 0.075, 1.4, 2.22), (0.04, 0.74, 1.6), plastic, 0.012), box((half - 0.1, 1.5, 2.0), (0.03, 0.3, 0.9), cloth, 0.012), box((half - 0.115, 1.38, 1.96), (0.07, 0.05, 0.5), soft, 0.016), box((0.55, 2.6, nose - 0.36), (0.66, 0.025, 0.2), 'ClothBrown', 0.008, (8, 0, 0))])
    parts += [tube([(-0.60, 1.60, nose - 0.34), (-0.60, 1.72, nose - 0.56)], 0.03, black, 8)]
    parts += [box((-0.60 + x, 1.2, nose - 0.36), (w, 0.12, 0.02), 'MetalPlate', 0.006, (-28, 0, 0)) for x, w in ((-0.17, 0.09), (-0.02, 0.09), (0.13, 0.07))]
    parts += [box((0, 1.4, nose - 0.07), (2.16, 0.84, 0.03), soft, 0), box((0, 1.785, nose - 0.13), (2.12, 0.03, 0.14), soft, 0.008), box((0, 1.42, back + 0.055), (2.16, 0.86, 0.02), plastic, 0)]
    return parts


reset()
corpo = sharp(join('Corpo', cab() + bed()), 32)
join('Lona', canvas())
join('Chassi', chassis())
join('Interior', interior())
join('Vidro', windows())
center = (-0.60, 1.74, nose - 0.62)
join('Volante', steering_wheel(center, 34, 0.225, 0.018, (30, 150, 270)), center)
join('FarolAceso', lit_gauge((-0.72, 1.725, nose - 0.474), 0.05, None) + lit_gauge((-0.58, 1.725, nose - 0.474), 0.05, None) + lit_gauge((-0.45, 1.725, nose - 0.474), 0.034, 30) + both([drum((0.80, 1.10, nose + 0.078), 0.084, 0.014, 'Flash', (0, 0, 1), 16, 0.004), box((1.03, 0.92, tail - 0.058), (0.092, 0.092, 0.014), 'CrabShell', 0.005)]))
join('FreioAceso', both([box((1.03, 0.92, tail - 0.063), (0.095, 0.095, 0.014), 'Red', 0.005)]))
join('ReAceso', both([box((0.92, 0.92, tail - 0.063), (0.075, 0.095, 0.014), 'Flash', 0.004)]))
names = ('F', 'M', 'T')
for tag, z in zip(names, axles):
    for suffix, x in (('E', -track), ('D', track)): wheel('Roda' + tag + suffix, (x, hub, z), radius, tire, dark if False else 'ClothOlive', 'MetalDark', 1 if x > 0 else -1, 6, 22, True)
point('Assento0', (-0.60, 1.42, 1.96))
point('Assento1', (0.60, 1.42, 1.96))
point('Assento2', (-0.68, 1.62, -0.35))
point('Assento3', (0.68, 1.62, -0.35))
point('Assento4', (-0.68, 1.62, -1.85))
point('Assento5', (0.68, 1.62, -1.85))
point('MaoE', (-0.60 - 0.21, 1.77, nose - 0.63))
point('MaoD', (-0.60 + 0.21, 1.77, nose - 0.63))
point('Farol0', (-0.80, 1.10, nose + 0.16))
point('Farol1', (0.80, 1.10, nose + 0.16))
point('Escape', (-0.98, 2.9, 1.14))
point('Fumaca', (0, 1.5, nose + 0.05))
point('Tampa', (0, 1.2, tail - 0.1))
needle('PonteiroV', (-0.72, 1.725, nose - 0.474), 0.05)
needle('PonteiroG', (-0.58, 1.725, nose - 0.474), 0.05)
seal(eyes=((-0.60, 2.17, 2.0), (0.60, 2.17, 2.0), (-0.68, 2.37, -0.35), (0.68, 2.37, -0.35), (-0.68, 2.37, -1.85), (0.68, 2.37, -1.85)))
export('VEIC/caminhao')
if '--foto' in sys.argv:
    preview('shots/modelos/caminhao.png', angles=(28, 95, 208, 318), pitch=16, size=760)
if '--olho' in sys.argv:
    eye_view('shots/modelos/caminhao_olho.png', (-0.60, 1.42 + 0.75, 2.04), ((0, -6), (58, -14)))
