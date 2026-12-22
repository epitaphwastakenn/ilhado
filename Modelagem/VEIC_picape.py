import sys
from VEIC_kit import *

wb, track, radius, tire = 1.45, 0.82, 0.41, 0.27
nose, tail, cowl, back, split = 2.33, -2.33, 1.06, -0.44, -0.50
hub = radius
sill = 1.085
body = Shell(half=0.95, shoulder=0.965, ledge=0.05, floor=0.38, hub=hub, arch=0.51, well=0.54, axles=(wb, -wb),
    belts=[(tail, 1.03), (split, 1.03), (split + 0.02, 1.03), (cowl, 1.03), (1.9, 0.99), (2.18, 0.95), (nose, 0.91)],
    tops=[(tail, 1.10), (split, 1.10), (split + 0.02, 1.10), (cowl, 1.10), (1.9, 1.06), (2.18, 1.01), (nose, 0.95)],
    crowns=[(cowl, 1.165), (1.9, 1.125), (2.18, 1.06), (nose, 0.97)],
    tapers=[(tail, 0.985), (-2.2, 1.0), (2.05, 1.0), (2.22, 0.975), (nose, 0.92)])
g = {'a0': (0.84, sill, cowl - 0.02), 'a1': (0.715, 1.765, 0.44), 'c0': (0.855, sill, back + 0.02), 'c1': (0.735, 1.765, back + 0.08)}
g = {k: Vector(v) for k, v in g.items()}


def shell():
    side = [body.skin(back, nose, (0.88, 0.2, cowl, 1.9, 2.18)), body.skin(tail, split, (-1.0, -2.2))]
    for o in side: sharp(o, 30)
    parts = side + body.arches(trim, 0.045, 0.09) + [body.hood(cowl, nose, (1.4, 1.9, 2.1, 2.25)), body.cap(nose), body.cap(tail, paint, False)]
    parts.append(mesh('parede', [(0, 0.38, back), (0.87, 0.38, back), (0.92, 1.03, back), (0.87, 1.10, back), (0, 1.10, back)], [(0, 1, 2, 3, 4)], [dark], (0, 0.8, 1)))
    parts.append(beam(g['a0'] + Vector((0, -0.05, 0.02)), g['a1'], 0.08, 0.09, paint, 0.014))
    parts.append(plate([tuple(g['c0'] + Vector((0, -0.04, 0.10))), tuple(g['c0'] + Vector((0, -0.04, -0.06))), tuple(g['c1'] + Vector((0, 0, -0.07))), tuple(g['c1'] + Vector((0, 0, 0.09)))], (1, 0.2, 0), 0.07, paint, 0.01, dark))
    return parts


def bed():
    inner = [(0.80, 0.74, split - 0.05), (0.80, 1.09, split - 0.05), (0.80, 1.09, tail + 0.08), (0.80, 0.74, tail + 0.08)]
    parts = both([plate(inner, (-1, 0, 0), 0.02, dark, 0)])
    parts += both([plate([(0.80, 1.112, split - 0.02), (0.925, 1.112, split - 0.02), (0.925, 1.112, tail + 0.02), (0.80, 1.112, tail + 0.02)], (0, 1, 0), 0.03, trim, 0.008)])
    parts += [box((x * 0.2, 0.745, (split + tail) / 2), (0.17, 0.03, 1.72), 'MetalPlateDark', 0.01) for x in range(-4, 5)] + [box((0, 0.725, (split + tail) / 2), (1.62, 0.02, 1.76), black, 0)]
    parts += [box((0, 0.90, split - 0.04), (1.6, 0.36, 0.03), dark, 0.008), box((0, 1.10, split - 0.035), (1.72, 0.03, 0.07), trim, 0.01)]
    parts += [box((0, 0.90, tail + 0.055), (1.6, 0.38, 0.05), paint, 0.012), box((0, 0.91, tail - 0.012), (1.3, 0.22, 0.022), dark, 0.012), box((0, 1.0, tail - 0.03), (0.24, 0.04, 0.03), trim, 0.01), box((0, 1.11, tail + 0.055), (1.62, 0.03, 0.07), trim, 0.01)]
    for x in (-1, 1):
        parts += [tube([(x * 0.76, 1.1, split - 0.1), (x * 0.74, 1.74, split - 0.12), (x * 0.66, 1.82, split - 0.12)], 0.032, 'MetalDark', 8), tube([(x * 0.70, 1.62, split - 0.12), (x * 0.78, 1.12, split - 0.62)], 0.026, 'MetalDark', 8)]
    parts += [tube([(-0.67, 1.82, split - 0.12), (0.67, 1.82, split - 0.12)], 0.032, 'MetalDark', 8)]
    for x in (-0.36, -0.12, 0.12, 0.36):
        parts += [drum((x, 1.905, split - 0.10), 0.068, 0.075, black, (0, 0, 1), 12, 0.012), drum((x, 1.905, split - 0.058), 0.055, 0.012, 'PlasterCream', (0, 0, 1), 12, 0.003)]
    parts += [box((0.56, 0.99, -1.98), (0.36, 0.40, 0.2), 'ClothOlive', 0.035), box((0.56, 1.2, -1.98), (0.16, 0.03, 0.04), 'ClothOlive', 0.01), box((0.56, 0.99, -1.875), (0.24, 0.05, 0.012), 'TundraMoss', 0.004)]
    return parts


def details():
    parts = [body.seam(0.90, 0.46, 1.04), body.seam(-0.30, 0.46, 1.04), body.seam_line(0.455, 0.90, -0.30), body.seam_line(0.72, 0.88, -0.28, 0.07, 0.016, trim), body.seam_line(0.72, split - 0.04, -0.90, 0.07, 0.016, trim, 2), body.seam_line(0.72, -2.0, -2.25, 0.07, 0.016, trim, 2)]
    x = body.side(0.92, -0.12)
    parts += [box((x + 0.004, 0.93, -0.13), (0.012, 0.055, 0.2), black, 0.004), box((x + 0.024, 0.94, -0.13), (0.022, 0.024, 0.16), trim, 0.008)]
    parts += [beam((0.84, 1.14, 0.80), (1.0, 1.19, 0.79), 0.03, 0.045, black, 0.006, (0, 1, 0)), box((1.06, 1.25, 0.78), (0.17, 0.22, 0.09), trim, 0.03), box((1.06, 1.25, 0.736), (0.135, 0.18, 0.012), 'PlasterSky', 0.004)]
    parts += [box((0.94, 0.36, 0.22), (0.12, 0.05, 1.2), 'MetalDark', 0.016), box((0.95, 0.387, 0.22), (0.09, 0.012, 1.1), trim, 0)]
    parts += [box((0.70, 0.86, nose - 0.008), (0.34, 0.24, 0.06), trim, 0.016), drum((0.66, 0.865, nose + 0.024), 0.092, 0.03, 'MetalPlate', (0, 0, 1), 16, 0.008), drum((0.66, 0.865, nose + 0.036), 0.078, 0.022, 'PlasterCream', (0, 0, 1), 16, 0.006), box((0.815, 0.865, nose + 0.0), (0.09, 0.2, 0.06), 'ClothOrange', 0.012)]
    parts += [box((0.85, 0.86, tail - 0.004), (0.13, 0.34, 0.04), trim, 0.012), box((0.85, 0.935, tail - 0.024), (0.1, 0.14, 0.02), 'Red', 0.008), box((0.85, 0.83, tail - 0.024), (0.1, 0.055, 0.02), 'ClothOrange', 0.006), box((0.85, 0.755, tail - 0.024), (0.1, 0.07, 0.02), 'White', 0.006)]
    parts += [box((0.90, 0.56, 2.12), (0.12, 0.2, 0.36), 'MetalPlate', 0.03), box((0.62, 0.6, tail - 0.07), (0.6, 0.15, 0.12), 'MetalPlate', 0.03)]
    parts += [tube([(0.58, 1.15, 1.09), (0.08, 1.18, 1.03)], 0.01, black, 5), tube([(0.58, 1.15, 1.09), (0.56, 1.15, 1.13)], 0.012, black, 5)]
    parts += [tube([(0.62, 0.66, nose + 0.10), (0.62, 1.0, nose + 0.12), (0.52, 1.06, nose + 0.12)], 0.028, 'MetalDark', 8)]
    parts = both(parts)
    parts += [tube([(-0.53, 1.06, nose + 0.12), (0.53, 1.06, nose + 0.12)], 0.028, 'MetalDark', 8), tube([(-0.62, 0.80, nose + 0.11), (0.62, 0.80, nose + 0.11)], 0.024, 'MetalDark', 8)]
    parts += [box((0, 0.56, nose + 0.05), (1.7, 0.21, 0.16), 'MetalPlate', 0.045), box((0, 0.56, nose + 0.128), (1.5, 0.06, 0.02), black, 0.008), box((0, 0.42, nose - 0.02), (1.5, 0.1, 0.1), trim, 0.03)]
    parts += [box((0, 0.86, nose + 0.002), (0.98, 0.21, 0.04), black, 0.012)] + [box((0, 0.785 + i * 0.05, nose + 0.024), (0.96, 0.02, 0.03), 'MetalPlate', 0.005) for i in range(4)] + [box((0, 0.86, nose + 0.045), (0.2, 0.085, 0.02), paint, 0.01)]
    parts += number_plate(0.47, nose + 0.036, 1) + number_plate(0.6, tail - 0.135, -1)
    parts += [mesh('assoalho', [(-0.88, 0.384, tail + 0.02), (0.88, 0.384, tail + 0.02), (0.88, 0.384, nose - 0.02), (-0.88, 0.384, nose - 0.02)], [(0, 1, 2, 3)], [black], (0, 1, 0))]
    parts += [tube([(-0.76, hub, z), (0.76, hub, z)], 0.055, 'MetalDark', 8) for z in (wb, -wb)] + [drum((0, hub, z), 0.13, 0.2, 'MetalDark', (1, 0, 0), 10, 0.05) for z in (wb, -wb)]
    parts += [tube([(0.5, 0.4, -1.0), (0.5, 0.36, -2.1), (0.62, 0.34, -2.42)], 0.036, 'MetalPlateDark', 8)]
    parts += both([box((0.86, 0.36, -2.06), (0.24, 0.3, 0.015), black, 0.004), box((0.86, 0.36, 0.78), (0.22, 0.24, 0.015), black, 0.004)])
    parts += [tube([(-0.66, 1.16, 1.0), (-0.70, 1.98, 0.76)], 0.006, 'MetalDark', 4)]
    a0, a1, c0, c1 = g['a0'], g['a1'], g['c0'], g['c1']
    edge = [beam(a0 + Vector((-0.004, 0, 0)), c0 + Vector((-0.004, 0, 0)), 0.03, 0.03, 'Rubber', 0.006, (0, 1, 0)), beam(a1 + Vector((0.01, 0.004, -0.02)), c1 + Vector((0.01, 0.004, 0)), 0.022, 0.022, 'Rubber', 0.004, (0, 1, 0))]
    parts += both(edge) + [beam((-a0.x, a0.y + 0.0, a0.z + 0.04), (a0.x, a0.y + 0.0, a0.z + 0.04), 0.05, 0.035, 'Rubber', 0.008, (0, 0, 1)), beam((-0.74, sill + 0.02, back + 0.0), (0.74, sill + 0.02, back + 0.0), 0.04, 0.04, 'Rubber', 0.008, (0, 0, 1))]
    return parts


def windows():
    shift = Vector((-0.018, 0, 0))
    a0, a1, c0, c1 = g['a0'], g['a1'], g['c0'], g['c1']
    out = both([pane([tuple(a0 + shift + Vector((0, 0, -0.03))), tuple(c0 + shift + Vector((0, 0, 0.1))), tuple(c1 + shift + Vector((0, 0, 0.09))), tuple(a1 + shift + Vector((0, 0, -0.03)))])])
    out.append(pane([(-a0.x, a0.y - 0.01, a0.z + 0.03), (a0.x, a0.y - 0.01, a0.z + 0.03), (a1.x, a1.y, a1.z + 0.02), (-a1.x, a1.y, a1.z + 0.02)]))
    out.append(pane([(-0.72, sill, back + 0.0), (0.72, sill, back + 0.0), (0.64, 1.765, back + 0.03), (-0.64, 1.765, back + 0.03)]))
    return out


def lining():
    zs = [back, 0.0, 0.5, cowl]
    sections = [[(body.side(y, z) - 0.035, y, z) for y in (body.floor + 0.02, 0.64, 0.82, body.belt(z), body.top(z) - 0.01)] for z in zs]
    walls = loft(sections, 'MetalDark', (0, 0.7, 0))
    walls.data.flip_normals()
    wall = [(-0.9, body.floor, cowl), (0.9, body.floor, cowl), (0.88, 1.13, cowl), (-0.88, 1.13, cowl)]
    return both([walls]) + [mesh('corta_fogo', wall, [(0, 1, 2, 3)], ['ClothBlack'], (0, 0.6, 2))]


def interior():
    cloth, line, plastic, soft = 'ClothBrown', 'Leather', 'MetalDark', 'ClothBlack'
    parts = [box((0, 0.4, 0.3), (1.66, 0.04, 1.46), soft, 0.01), box((0, 0.52, 1.02), (1.64, 0.3, 0.04), soft, 0.01, (22, 0, 0)), box((0, 0.46, 0.2), (0.24, 0.14, 1.2), plastic, 0.03)]
    parts += [box((0, 0.98, 0.91), (1.74, 0.21, 0.35), plastic, 0.05), box((0, 1.085, 1.03), (1.7, 0.03, 0.18), soft, 0.01), box((0, 0.80, 0.92), (1.72, 0.2, 0.26), soft, 0.03), box((-0.43, 1.07, 0.84), (0.46, 0.085, 0.22), plastic, 0.03, (-8, 0, 0)), box((-0.43, 1.05, 0.727), (0.4, 0.09, 0.012), black, 0.006, (-12, 0, 0))]
    for s in (-1, 1): parts += gauge((-0.43 + s * 0.095, 1.052, 0.718), 0.041, 'ClothWhite', None)
    parts += [box((0.0, 0.94, 0.726), (0.24, 0.15, 0.012), black, 0.006), box((0.0, 0.975, 0.718), (0.18, 0.04, 0.01), 'ClothOrange', 0.004)] + [drum((-0.07 + i * 0.07, 0.90, 0.716), 0.02, 0.02, 'MetalPlate', (0, 0, 1), 10, 0.004) for i in range(3)]
    parts += [box((0.45, 0.93, 0.726), (0.44, 0.13, 0.012), soft, 0.006), box((0.45, 0.965, 0.718), (0.08, 0.02, 0.012), 'MetalPlate', 0.004)]
    parts += [tube([(0.02, 0.5, 0.42), (0.02, 0.76, 0.34)], 0.014, 'MetalPlate', 6), drum((0.02, 0.775, 0.335), 0.03, 0.05, black, (0, 1, -0.2), 10, 0.012), tube([(0.1, 0.5, 0.38), (0.1, 0.66, 0.34)], 0.011, 'MetalPlate', 6), drum((0.1, 0.67, 0.338), 0.022, 0.035, black, (0, 1, -0.2), 8, 0.008)]
    parts += seat((-0.43, 0.68, 0.10), 0.56, 0.60, cloth, line, 8) + seat((0.43, 0.68, 0.10), 0.56, 0.60, cloth, line, 8)
    doors = [box((0.83, 0.74, 0.30), (0.05, 0.68, 1.18), plastic, 0.02), box((0.798, 0.82, 0.26), (0.03, 0.26, 0.86), cloth, 0.012), box((0.775, 0.70, 0.24), (0.07, 0.05, 0.5), soft, 0.016), box((0.79, 0.96, 0.52), (0.03, 0.03, 0.1), 'MetalPlate', 0.008), box((0.82, 0.9, 0.98), (0.06, 0.38, 0.24), plastic, 0.02)]
    parts += both(doors) + [box((0, 0.76, back + 0.05), (1.64, 0.68, 0.04), soft, 0.01)]
    parts += [box((0, 1.69, 0.34), (0.24, 0.07, 0.03), black, 0.012), box((0, 1.69, 0.323), (0.21, 0.05, 0.006), 'PlasterSky', 0), tube([(0, 1.69, 0.35), (0, 1.76, 0.40)], 0.01, black, 5)]
    parts += both([box((0.40, 1.745, 0.31), (0.46, 0.022, 0.16), 'ClothWhite', 0.008, (8, 0, 0))])
    parts += [box((-0.43 + x, 0.53, 0.86), (w, 0.1, 0.02), 'MetalPlate', 0.006, (-28, 0, 0)) for x, w in ((-0.16, 0.08), (-0.02, 0.08), (0.12, 0.06))]
    parts += [tube([(-0.43, 0.97, 0.78), (-0.43, 1.025, 0.62)], 0.026, black, 8)]
    return parts


reset()
parts = both(shell()) + both([slab_roof(0.44, back + 0.03, 0.775, 1.76, 0.10)]) + bed() + details()
corpo = sharp(join('Corpo', parts), 32)
join('Interior', interior() + lining())
join('Vidro', windows())
center = (-0.43, 1.04, 0.59)
join('Volante', steering_wheel(center, 25), center)
join('FarolAceso', lit_gauge((-0.525, 1.052, 0.718), 0.041, None) + lit_gauge((-0.335, 1.052, 0.718), 0.041, None) + both([drum((0.66, 0.865, nose + 0.046), 0.074, 0.016, 'Flash', (0, 0, 1), 16, 0.004), box((0.85, 0.935, tail - 0.025), (0.087, 0.127, 0.018), 'CrabShell', 0.006)]) + [drum((x, 1.905, split - 0.05), 0.05, 0.01, 'Flash', (0, 0, 1), 12, 0.002) for x in (-0.36, -0.12, 0.12, 0.36)])
join('FreioAceso', both([box((0.85, 0.935, tail - 0.03), (0.09, 0.13, 0.018), 'Red', 0.006)]))
join('ReAceso', both([box((0.85, 0.755, tail - 0.03), (0.09, 0.06, 0.018), 'Flash', 0.004)]))
for name, x, z in (('RodaFE', -track, wb), ('RodaFD', track, wb), ('RodaTE', -track, -wb), ('RodaTD', track, -wb)): wheel(name, (x, hub, z), radius, tire, 'MetalPlate', black, 1 if x > 0 else -1, 6, 22, True)
point('Assento0', (-0.43, 0.68, 0.08))
point('Assento1', (0.43, 0.68, 0.08))
point('Assento2', (-0.42, 0.87, -0.86))
point('Assento3', (0.42, 0.87, -0.86))
point('MaoE', (-0.43 - 0.172, 1.06, 0.58))
point('MaoD', (-0.43 + 0.172, 1.06, 0.58))
point('Farol0', (-0.66, 0.87, 2.42))
point('Farol1', (0.66, 0.87, 2.42))
point('Escape', (0.62, 0.34, -2.45))
point('Fumaca', (0, 1.08, 1.7))
point('Tampa', (0, 0.95, -2.36))
needle('PonteiroV', (-0.525, 1.052, 0.718), 0.041)
needle('PonteiroG', (-0.335, 1.052, 0.718), 0.041)
seal(eyes=((-0.43, 1.43, 0.13), (0.43, 1.43, 0.13), (-0.42, 1.62, -0.9), (0.42, 1.62, -0.9)))
export('VEIC/picape')
if '--foto' in sys.argv:
    preview('shots/modelos/picape.png', angles=(28, 95, 208, 318), pitch=18, size=700)
if '--olho' in sys.argv:
    eye_view('shots/modelos/picape_olho.png', (-0.43, 0.68 + 0.75, 0.14), ((0, -6), (58, -14)))
