from TERRA_kit import *


def shell_case(center, length, radius, axis, brass='BrassDark', tip='ClothOlive', band='ClothYellow', sides=14):
    c = Vector(center)
    d = Vector(axis).normalized()
    start = c - d * length / 2
    profile = [(0, 0), (radius * 1.08, 0), (radius * 1.08, length * 0.025), (radius * 0.96, length * 0.035), (radius, length * 0.05), (radius, length * 0.56), (radius * 0.80, length * 0.62), (radius * 0.80, length * 0.66), (radius * 0.80, length * 0.70), (radius * 0.74, length * 0.80), (radius * 0.52, length * 0.90), (radius * 0.2, length * 0.985), (0, length)]
    tones = [brass, brass, 'Brass' if 'Brass' in palette else brass, brass, brass, brass, steel, band, tip, tip, tip, 'MetalLight']
    return [lathe(tuple(start), profile, tones, sides, tuple(d))]


def rounds30():
    parts = [box((0, 0.13, 0), (0.42, 0.24, 0.22), 'ClothOlive', 0.02), box((0, 0.262, 0.0), (0.44, 0.03, 0.24), 'ClothOlive', 0.01), box((0, 0.20, 0.112), (0.10, 0.09, 0.02), gun, 0.006), box((0, 0.13, 0.1115), (0.42, 0.04, 0.006), 'ClothYellow', 0)]
    parts += [tube([(-0.09, 0.275, 0), (-0.075, 0.325, 0), (0.075, 0.325, 0), (0.09, 0.275, 0)], 0.012, gun, 6)]
    for i in range(6):
        x = 0.245 + i * 0.05
        y = 0.24 - 0.078 * i
        parts += shell_case((x, max(0.03, y), 0.0), 0.24, 0.024, (0, 0, 1), sides=10)
        parts += [box((x, max(0.03, y), -0.045), (0.052, 0.012, 0.03), gun, 0.003), box((x, max(0.03, y), 0.02), (0.052, 0.012, 0.022), gun, 0.003)]
    return parts


def tank_round():
    parts = shell_case((0, 0.085, 0), 0.92, 0.078, (0, 0, 1), sides=16)
    parts += [box((0, 0.012, z), (0.20, 0.024, 0.06), 'WoodLight', 0.006) for z in (-0.26, 0.10)] + [box((s * 0.088, 0.04, z), (0.028, 0.06, 0.06), 'WoodLight', 0.006) for s in (-1, 1) for z in (-0.26, 0.10)]
    return parts


def rocket():
    c = (0, 0.21, -0.82)
    k = 0.335
    body = lathe(c, [(0, 0.02), (0.05, 0.02), (0.07, 0), (0.24 * k * 1.5, 0.03), (0.12, 0.24), (0.12, 0.27), (0.12, 0.86), (0.12, 0.89), (0.12, 0.99), (0.12, 1.02), (0.12, 1.20), (0.112, 1.32), (0.09, 1.44), (0.055, 1.56), (0.02, 1.63), (0, 1.65)], [black, black, gun, 'PlasterWhite', 'Red', 'PlasterWhite', black, 'ClothYellow', black, 'PlasterWhite', 'PlasterWhite', 'Red', 'Red', 'Red', 'Red'], 16, (0, 0, 1))
    parts = [body]
    for i in range(4):
        a = math.radians(45 + i * 90)
        out, side = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
        pts = [out * 0.112 + Vector((0, 0, 0.03)), out * 0.215 + Vector((0, 0, 0.04)), out * 0.215 + Vector((0, 0, 0.17)), out * 0.112 + Vector((0, 0, 0.30))]
        parts.append(plate([tuple(Vector(c) + p + side * 0.007) for p in pts], tuple(side), 0.014, steel, 0.003))
    for z in (-0.40, 0.34): parts += [box((0, 0.035, z), (0.40, 0.07, 0.09), 'WoodLight', 0.01), box((0.13, 0.12, z), (0.06, 0.12, 0.08), 'WoodLight', 0.01), box((-0.13, 0.12, z), (0.06, 0.12, 0.08), 'WoodLight', 0.01), box((0, 0.332, z), (0.13, 0.012, 0.05), 'Leather', 0.004)]
    parts += [box((s * 0.17, 0.02, -0.03), (0.06, 0.04, 1.0), 'PlankDark', 0.008) for s in (-1, 1)]
    return parts


for name, build in (('municao_30mm', rounds30), ('obus_tanque', tank_round), ('missil_tatico', rocket)):
    reset()
    made = join('Item', build())
    export('TERRA/' + name)
    if flags('--foto'): photo('item_' + name, (35, 120), 24, 420)
