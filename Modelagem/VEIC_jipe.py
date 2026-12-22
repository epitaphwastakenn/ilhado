import sys
from VEIC_kit import *

wb, track, radius, tire = 1.2, 0.79, 0.43, 0.27
hub, floor, deck, tall = radius, 0.50, 0.96, 1.10
dash, tail = 0.60, -1.80


def arc(center, reach, start, end, steps=9, rise=0):
    return [(center + reach * math.cos(math.radians(lerp(start, end, i / steps))), hub + rise + reach * math.sin(math.radians(lerp(start, end, i / steps)))) for i in range(steps + 1)]


def tub():
    line = [(dash, floor), (dash, tall), (0.50, tall), (0.40, 0.84), (0.30, 0.79), (-0.30, 0.79), (-0.40, 0.84), (-0.50, tall), (tail, tall), (tail, 0.62)]
    line += [(z, y) for z, y in arc(-wb, 0.54, 158, 20)] + [(-0.68, floor)]
    parts = [plate([(0.80, y, z) for z, y in line], (1, 0, 0), 0.05, paint, 0.012, light)]
    parts += [plate([(0.80 + 0.012, y, z) for z, y in ((0.46, 0.55), (0.46, 0.74), (-0.46, 0.74), (-0.46, 0.55))], (1, 0, 0), 0.02, dark, 0.006)]
    ring = arc(-wb, 0.54, 165, 15, 10)
    parts.append(sharp(loft([[(0.77, y, z), (0.93, y, z), (0.93, y + 0.035, z), (0.79, y + 0.05, z)] for z, y in ring], [trim, trim, trim], lambda m: P(0.8, 0.4, -wb)), 40))
    parts.append(tube([(0.80, tall + 0.012, -0.46), (0.80, tall + 0.012, tail + 0.02)], 0.02, light, 8))
    well = loft([[(0.77, y, z), (0.52, y, z)] for z, y in arc(-wb, 0.52, 175, 5, 9)], black, (0, 0, 0))
    for poly in well.data.polygons:
        if poly.normal.dot(P(0.6, hub, -wb) - poly.center) < 0: poly.flip()
    parts.append(well)
    cover = [box((0.655, 0.98, -wb), (0.27, 0.06, 1.16), dark, 0.012), box((0.525, 0.76, -wb), (0.03, 0.46, 1.16), dark, 0.008)]
    parts += cover
    parts += [box((0.62, tall - 0.05, dash - 0.02), (0.36, 0.1, 0.05), paint, 0.014)]
    return both(parts) + [box((0, 0.80, tail), (1.6, 0.56, 0.05), paint, 0.014, None, light), box((0, floor + 0.02, -0.6), (1.56, 0.05, 2.4), dark, 0.01), box((0, 0.53, -0.62), (1.4, 0.02, 2.3), black, 0)]


def front():
    parts = []
    hood = [[(0, 1.165, z), (0.40, 1.155, z), (w - 0.03, 1.12, z), (w, 1.06, z), (w, 0.78, z)] for z, w in ((dash, 0.60), (1.05, 0.575), (1.64, 0.545), (1.70, 0.53))]
    half = loft(hood, [paint, paint, light, paint], lambda m: P(0, 0.8, 1.1))
    parts += both([sharp(half, 35)])
    parts += [box((0, 0.90, 1.70), (1.10, 0.46, 0.05), paint, 0.02)]
    parts += [box((x, 0.90, 1.728), (0.042, 0.33, 0.012), black, 0.004) for x in (-0.25, -0.15, -0.05, 0.05, 0.15, 0.25)]
    wings = [plate([(0.54, deck, dash + 0.02), (0.94, deck, dash + 0.02), (0.94, deck, 1.72), (0.90, deck, 1.80), (0.54, deck, 1.80)], (0, 1, 0), 0.035, paint, 0.012, light)]
    wings += [plate([(0.54, deck, 1.80), (0.90, deck, 1.80), (0.90, deck - 0.12, 1.90), (0.54, deck - 0.12, 1.90)], (0, 0.6, 0.8), 0.035, paint, 0.012, light)]
    wings += [plate([(0.54, deck, dash + 0.06), (0.94, deck, dash + 0.06), (0.94, floor + 0.02, dash - 0.02), (0.54, floor + 0.02, dash - 0.02)], (0, 0.2, -1), 0.03, paint, 0.008, light)]
    wings += [box((0.56, 0.76, 1.24), (0.03, 0.40, 1.1), black, 0)]
    wings += [drum((0.42, 0.93, 1.74), 0.098, 0.05, 'MetalPlate', (0, 0, 1), 16, 0.012), drum((0.42, 0.93, 1.768), 0.08, 0.012, 'PlasterCream', (0, 0, 1), 16, 0.004)]
    wings += [drum((0.74, deck + 0.05, 1.76), 0.045, 0.06, 'ClothOrange', (0, 0, 1), 10, 0.01), tube([(0.55, 1.08, 1.46), (0.55, 1.18, 1.42)], 0.012, 'MetalDark', 5), tube([(0.60, 1.12, 0.94), (0.60, 1.12, 1.02)], 0.016, 'MetalDark', 5)]
    wings += [box((0.44, 0.55, 1.42), (0.09, 0.12, 1.1), 'MetalDark', 0.014), box((0.62, 0.56, 1.99), (0.05, 0.05, 0.07), 'MetalPlate', 0.012), tube([(0.62, 0.52, 2.0), (0.62, 0.50, 2.06), (0.62, 0.56, 2.08), (0.62, 0.60, 2.04)], 0.014, 'Red', 6)]
    parts += both(wings)
    parts += [box((0, 0.56, 1.95), (1.62, 0.16, 0.12), trim, 0.03), drum((0, 0.68, 1.95), 0.062, 0.36, 'MetalPlate', (1, 0, 0), 12, 0.014), box((0.21, 0.68, 1.95), (0.05, 0.16, 0.15), 'MetalDark', 0.012), box((-0.21, 0.68, 1.95), (0.05, 0.16, 0.15), 'MetalDark', 0.012), box((0, 0.68, 2.02), (0.1, 0.05, 0.03), 'Red', 0.01)]
    parts += [tube([(0.575, 1.09, 0.72), (0.575, 1.09, 1.58)], 0.016, 'WoodLight', 6), box((0.585, 1.09, 0.70), (0.02, 0.17, 0.2), 'MetalPlate', 0.006)]
    return parts


def windshield():
    parts = [beam((x, tall + 0.02, dash + 0.0), (x, 1.70, dash - 0.14), 0.045, 0.045, paint, 0.01) for x in (-0.74, 0.74)]
    parts += [beam((-0.76, 1.70, dash - 0.14), (0.76, 1.70, dash - 0.14), 0.045, 0.045, paint, 0.01, (0, 1, 0)), beam((-0.76, tall + 0.03, dash - 0.003), (0.76, tall + 0.03, dash - 0.003), 0.06, 0.045, paint, 0.01, (0, 1, 0)), beam((0, tall + 0.03, dash - 0.003), (0, 1.70, dash - 0.14), 0.03, 0.03, paint, 0.006)]
    parts += both([tube([(0.36, tall + 0.07, dash + 0.03), (0.60, tall + 0.24, dash - 0.01)], 0.009, black, 5), box((0.84, 1.24, dash - 0.02), (0.13, 0.17, 0.06), trim, 0.02), box((0.84, 1.24, dash - 0.052), (0.1, 0.135, 0.01), 'PlasterSky', 0.004), beam((0.76, 1.14, dash - 0.01), (0.83, 1.18, dash - 0.02), 0.02, 0.02, black, 0.004)])
    return parts


def cage():
    y = 1.93
    parts = []
    for x in (-1, 1):
        parts += [tube([(x * 0.73, tall - 0.5, -0.46), (x * 0.73, 1.80, -0.46), (x * 0.63, y, -0.46)], 0.034, 'MetalDark', 8), tube([(x * 0.70, 1.80, -0.48), (x * 0.70, tall, -1.62)], 0.030, 'MetalDark', 8), tube([(x * 0.68, y - 0.03, -0.46), (x * 0.72, 1.74, dash - 0.14)], 0.026, 'MetalDark', 8)]
    parts += [tube([(-0.64, y, -0.46), (0.64, y, -0.46)], 0.034, 'MetalDark', 8), tube([(-0.72, 1.44, -0.46), (0.72, 1.44, -0.46)], 0.024, 'MetalDark', 8)]
    for x in (-0.3, 0.3): parts += [drum((x, y + 0.085, -0.44), 0.07, 0.08, black, (0, 0, 1), 12, 0.012), drum((x, y + 0.085, -0.396), 0.056, 0.012, 'PlasterCream', (0, 0, 1), 12, 0.003)]
    return parts


def rear():
    parts = [box((0.34, 0.98, tail - 0.06), (0.24, 0.2, 0.08), 'MetalDark', 0.02)]
    parts += [box((-0.52, 0.86, tail - 0.115), (0.34, 0.42, 0.17), 'ClothOlive', 0.035), box((-0.52, 1.08, tail - 0.115), (0.15, 0.04, 0.05), 'ClothOlive', 0.012), box((-0.52, 0.86, tail - 0.205), (0.3, 0.05, 0.012), 'Leather', 0.004), box((-0.52, 0.65, tail - 0.115), (0.38, 0.03, 0.2), 'MetalDark', 0.008)]
    parts += both([box((0.72, 0.70, tail - 0.035), (0.11, 0.17, 0.05), trim, 0.012), box((0.72, 0.735, tail - 0.064), (0.08, 0.07, 0.014), 'Red', 0.006), box((0.72, 0.655, tail - 0.064), (0.08, 0.05, 0.014), 'White', 0.006), box((0.6, 0.52, tail - 0.05), (0.42, 0.12, 0.1), trim, 0.03)])
    parts += number_plate(0.56, tail - 0.075, -1) + number_plate(0.42, 1.99, 1)
    parts += [tube([(0.4, 0.46, -0.6), (0.4, 0.42, -1.6), (0.52, 0.4, tail - 0.12)], 0.032, 'MetalPlateDark', 8)]
    parts += [tube([(-0.72, hub, z), (0.72, hub, z)], 0.05, 'MetalDark', 8) for z in (wb, -wb)] + [drum((0.08, hub, z), 0.12, 0.18, 'MetalDark', (1, 0, 0), 10, 0.05) for z in (wb, -wb)]
    parts += both([box((0.44, 0.45, -0.3), (0.09, 0.1, 3.0), 'MetalDark', 0.012)])
    parts += [tube([(-0.76, tall, -1.66), (-0.80, 2.5, -1.82)], 0.007, 'MetalDark', 4), drum((-0.80, 2.5, -1.82), 0.014, 0.03, black, (0, 1, 0), 6, 0.004)]
    return parts


def interior():
    cloth, line, plastic, soft = 'CharCanvas', 'Leather', 'MetalDark', 'ClothBlack'
    parts = [box((0, 1.0, dash - 0.05), (1.54, 0.24, 0.11), dark, 0.02), box((0, tall + 0.0, dash - 0.005), (1.56, 0.05, 0.17), dark, 0.014), box((0, 0.82, dash - 0.02), (1.5, 0.5, 0.03), soft, 0), box((-0.40, 1.0, dash - 0.11), (0.44, 0.15, 0.02), black, 0.01)]
    for x, r in ((-0.50, 0.05), (-0.37, 0.05), (-0.265, 0.026)): parts += gauge((x, 1.0, dash - 0.124), r, 'ClothWhite', 25 if r < 0.04 else None)
    parts += [box((0.38, 1.0, dash - 0.11), (0.46, 0.13, 0.02), soft, 0.008), tube([(0.16, 1.07, dash - 0.14), (0.62, 1.07, dash - 0.14)], 0.013, 'MetalPlate', 6), box((0.38, 1.0, dash - 0.124), (0.12, 0.05, 0.01), 'ClothKhaki', 0.004)]
    parts += seat((-0.40, 0.76, 0.0), 0.52, 0.52, cloth, line, 8, False, 0.48) + seat((0.40, 0.76, 0.0), 0.52, 0.52, cloth, line, 8, False, 0.48)
    parts += [box((x, 0.565, 0.06), (0.4, 0.05, 0.4), 'MetalDark', 0.01) for x in (-0.4, 0.4)]
    parts += [box((0, 0.60, -1.02), (1.0, 0.16, 0.46), cloth, 0.045, (-4, 0, 0)), box((0, 0.94, -1.30), (1.0, 0.5, 0.13), cloth, 0.045, (-10, 0, 0))] + [box((x, 0.61, -1.01), (0.05, 0.165, 0.46), line, 0.018, (-4, 0, 0)) for x in (-0.46, 0, 0.46)] + [box((x, 0.95, -1.29), (0.05, 0.48, 0.13), line, 0.018, (-10, 0, 0)) for x in (-0.46, 0, 0.46)]
    parts += [box((0, 0.60, 0.1), (0.24, 0.16, 0.9), soft, 0.03), tube([(-0.02, 0.66, 0.36), (-0.02, 0.92, 0.26)], 0.014, 'MetalPlate', 6), drum((-0.02, 0.935, 0.255), 0.032, 0.05, black, (0, 1, -0.3), 10, 0.012), tube([(0.07, 0.66, 0.30), (0.07, 0.82, 0.25)], 0.011, 'MetalPlate', 6), drum((0.07, 0.83, 0.247), 0.022, 0.035, 'Red', (0, 1, -0.2), 8, 0.008)]
    parts += [tube([(-0.40, 0.95, dash - 0.1), (-0.40, 1.03, dash - 0.24)], 0.024, black, 8)]
    parts += [box((-0.40 + x, 0.66, dash - 0.02), (w, 0.1, 0.02), 'MetalPlate', 0.006, (-28, 0, 0)) for x, w in ((-0.15, 0.08), (-0.02, 0.08), (0.11, 0.06))]
    return parts


def windows():
    slope = lambda y: dash - 0.003 - (y - tall - 0.03) / (1.70 - tall - 0.03) * 0.137
    out = []
    for a, b in ((-0.72, -0.015), (0.015, 0.72)): out.append(pane([(a, tall + 0.06, slope(tall + 0.06)), (b, tall + 0.06, slope(tall + 0.06)), (b, 1.68, slope(1.68)), (a, 1.68, slope(1.68))]))
    return out


reset()
corpo = sharp(join('Corpo', tub() + front() + windshield() + cage() + rear()), 32)
join('Interior', interior())
join('Vidro', windows())
center = (-0.40, 1.05, dash - 0.27)
join('Volante', steering_wheel(center, 27, 0.18, 0.017, (30, 150, 270)), center)
join('FarolAceso', lit_gauge((-0.50, 1.0, dash - 0.124), 0.05, None) + lit_gauge((-0.37, 1.0, dash - 0.124), 0.05, None) + lit_gauge((-0.265, 1.0, dash - 0.124), 0.026, 25) + both([drum((0.42, 0.93, 1.778), 0.076, 0.012, 'Flash', (0, 0, 1), 16, 0.003), box((0.72, 0.735, tail - 0.065), (0.072, 0.062, 0.014), 'CrabShell', 0.005)]) + [drum((x, 2.015, -0.388), 0.052, 0.01, 'Flash', (0, 0, 1), 12, 0.002) for x in (-0.3, 0.3)])
join('FreioAceso', both([box((0.72, 0.735, tail - 0.07), (0.075, 0.065, 0.014), 'Red', 0.005)]))
join('ReAceso', both([box((0.72, 0.655, tail - 0.07), (0.075, 0.045, 0.014), 'Flash', 0.004)]))
for name, x, z in (('RodaFE', -track, wb), ('RodaFD', track, wb), ('RodaTE', -track, -wb), ('RodaTD', track, -wb)): wheel(name, (x, hub, z), radius, tire, 'ClothOlive', 'MetalDark', 1 if x > 0 else -1, 5, 22, True)
spare = wheel('Estepe', (0, 0, 0), 0.40, 0.24, 'ClothOlive', 'MetalDark', 1, 5, 20, True)
spare.rotation_euler = (0, 0, math.radians(-90))
spare.location = P(0.34, 0.98, tail - 0.20)
bpy.context.view_layer.update()
apply(spare)
bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
point('Assento0', (-0.40, 0.77, 0.0))
point('Assento1', (0.40, 0.77, 0.0))
point('Assento2', (-0.26, 0.79, -0.98))
point('Assento3', (0.26, 0.79, -0.98))
point('MaoE', (-0.40 - 0.172, 1.07, dash - 0.28))
point('MaoD', (-0.40 + 0.172, 1.07, dash - 0.28))
point('Farol0', (-0.42, 0.93, 1.86))
point('Farol1', (0.42, 0.93, 1.86))
point('Escape', (0.52, 0.4, tail - 0.16))
point('Fumaca', (0, 1.14, 1.2))
point('Tampa', (0.0, 0.85, tail - 0.1))
needle('PonteiroV', (-0.50, 1.0, dash - 0.124), 0.05)
needle('PonteiroG', (-0.37, 1.0, dash - 0.124), 0.05)
seal(('Corpo', 'Interior', 'Estepe'), eyes=((-0.40, 1.52, 0.05), (0.40, 1.52, 0.05), (-0.26, 1.54, -0.95), (0.26, 1.54, -0.95)))
export('VEIC/jipe')
if '--foto' in sys.argv:
    preview('shots/modelos/jipe.png', angles=(28, 95, 208, 318), pitch=20, size=700)
if '--olho' in sys.argv:
    eye_view('shots/modelos/jipe_olho.png', (-0.40, 0.77 + 0.75, 0.07), ((0, -6), (58, -14)))
