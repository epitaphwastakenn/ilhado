from TERRA_kit import *

army()
axles = (3.16, 1.80, -1.86, -3.22)
track, radius, tire = 1.10, 0.57, 0.42
hub = radius
nose, back, roof, sill = 4.16, 2.36, 2.92, 1.92
deck_y = 1.30
hinge = (0, 1.56, -3.96)


def cab_section(z, b, t, W, T, belt):
    return mirrored([(W - 0.16, b), (W, b + 0.12), (W, belt), (T, t - 0.05), (T - 0.08, t)], z)


def cab():
    s = [cab_section(nose, 0.92, 1.76, 1.20, 1.18, 1.66), cab_section(nose - 0.07, 0.84, sill, 1.30, 1.25, 1.78), cab_section(3.82, 0.84, lerp(sill, roof, 0.70), 1.32, 1.19, 1.86), cab_section(3.815, 1.24, lerp(sill, roof, 0.71), 1.32, 1.19, 1.86), cab_section(3.70, 1.24, roof, 1.32, 1.15, 1.88), cab_section(back + 0.05, 1.24, roof, 1.32, 1.15, 1.88), cab_section(back, 1.30, roof - 0.05, 1.28, 1.12, 1.86)]
    tones = [dark, dark, paint, paint, light, paint, light, paint, paint, dark]
    parts = [shell(s, lambda i, j: tones[j], (True, True), paint, 0.024)]
    n = (0, 0.36, 0.93)
    zed = lambda y: lerp(nose - 0.07, 3.70, (y - sill) / (roof - sill))
    for a, b in ((-1.10, -0.05), (0.05, 1.10)):
        y0, y1 = sill + 0.08, roof - 0.12
        parts += armored_glass([(a, y0, zed(y0)), (b, y0, zed(y0)), (b * (0.965 if abs(b) > 1 else 1), y1, zed(y1)), (a * (0.965 if abs(a) > 1 else 1), y1, zed(y1))], n, 0.06, 0.07)
    parts += [tube([(s * 0.62, sill + 0.03, nose - 0.04), (s * 0.24, sill + 0.34, nose - 0.17)], 0.011, black, 5) for s in (-1, 1)]
    lean = lambda y: lerp(1.32, 1.15, max(0, (y - 1.88) / (roof - 0.05 - 1.88)))
    side_n = (0.98, 0.17, 0)
    side = armored_glass([(lean(2.02), 2.02, 2.72), (lean(2.02), 2.02, 3.62), (lean(2.70), 2.70, 3.52), (lean(2.70), 2.70, 2.72)], side_n, 0.055, 0.06)
    door = [(1.335, 1.34, 2.62), (1.335, 1.34, 3.74), (lean(2.0) + 0.012, 2.0, 3.74), (lean(2.80) + 0.012, 2.80, 3.58), (lean(2.80) + 0.012, 2.80, 2.62), (lean(2.0) + 0.012, 2.0, 2.62)]
    side += frame(door, 0.016, 0.02, black, (1, 0, 0)) + [box((1.345, 1.74, 2.80), (0.04, 0.05, 0.2), gun, 0.012), box((1.335, 1.52, 3.18), (0.02, 0.05, 0.94), dark, 0.006)]
    side += [box((1.16, 0.62, 2.48), (0.34, 0.05, 0.44), gun, 0.012), box((1.20, 0.92, 2.48), (0.26, 0.04, 0.38), gun, 0.01), tube([(1.32, 0.60, 2.30), (1.32, 1.24, 2.30)], 0.016, gun, 6), tube([(1.32, 0.60, 2.66), (1.32, 1.24, 2.66)], 0.016, gun, 6)]
    side += [tube([(1.26, 2.62, 3.66), (1.56, 2.54, 3.86), (1.56, 2.02, 3.86), (1.30, 1.92, 3.74)], 0.017, gun, 6), box((1.57, 2.28, 3.86), (0.22, 0.44, 0.07), black, 0.022, (0, -12, 0)), box((1.574, 2.28, 3.822), (0.18, 0.38, 0.01), 'PlasterSky', 0.004, (0, -12, 0))]
    side += [box((0.96, 1.24, nose + 0.01), (0.40, 0.30, 0.07), gun, 0.02)] + headlamp((0.88, 1.24, nose + 0.05), 0.095) + headlamp((1.07, 1.24, nose + 0.05), 0.06, 'ClothOrange')
    side += [box((0.62, 0.96, nose + 0.06), (0.1, 0.18, 0.16), gun, 0.02), tube([(0.62, 0.92, nose + 0.12), (0.62, 0.86, nose + 0.22), (0.62, 0.95, nose + 0.26), (0.62, 1.02, nose + 0.18)], 0.024, 'Red', 6)]
    parts += both(side)
    parts += [box((0, 0.80, nose - 0.02), (2.56, 0.30, 0.22), steel, 0.05), box((0, 0.80, nose + 0.096), (1.2, 0.09, 0.016), black, 0.004)]
    parts += [box((0, 1.42, nose + 0.008), (1.16, 0.40, 0.03), black, 0.012)] + [box((0, 1.27 + i * 0.075, nose + 0.03), (1.12, 0.03, 0.03), dark, 0.006) for i in range(5)] + number_plate(1.08, nose + 0.012, 1)
    parts += [box((x, roof + 0.05, 3.52), (0.14, 0.07, 0.10), 'ClothOrange', 0.02) for x in (-0.86, -0.3, 0.3, 0.86)]
    parts += [drum((0.52, roof + 0.05, 2.94), 0.33, 0.07, dark, (0, 1, 0), 16, 0.018), drum((0.52, roof + 0.095, 2.94), 0.27, 0.05, light, (0, 1, 0), 16, 0.016)] + antenna((-0.96, roof, 2.56), 1.6, 0.2) + antenna((0.98, roof, 2.56), 1.2, 0.16)
    return parts


def guard(z, x):
    reach, width = radius + 0.10, 0.50
    ring = [(z + reach * math.cos(math.radians(a)), hub + reach * math.sin(math.radians(a))) for a in range(18, 163, 16)]
    s = 1 if x > 0 else -1
    outer = loft([[(x - width / 2, y, q), (x + width / 2, y, q), (x + width / 2, y + 0.035, q), (x - width / 2, y + 0.035, q)] for q, y in ring], trim, None, True, (True, True))
    return [sharp(outer, 30), box((x + s * 0.0, 0.62, z - reach - 0.03), (width - 0.06, 0.42, 0.02), black, 0.004)]


def chassis():
    parts = both([box((0.40, 0.96, -0.12), (0.14, 0.26, 7.7), gun, 0.016)])
    parts += [box((0, 0.96, z), (0.9, 0.16, 0.14), gun, 0.012) for z in (-3.7, -2.5, -1.2, 0.1, 1.2, 2.5, 3.6)]
    parts += [tube([(-0.86, hub, z), (0.86, hub, z)], 0.085, gun, 8) for z in axles] + [drum((0, hub, z), 0.22, 0.28, gun, (1, 0, 0), 12, 0.07) for z in axles]
    for z in axles[2:]:
        for s in (-1, 1): parts += guard(z, s * track)
    for s in (-1, 1): parts += guard(axles[1], s * track)
    side = [drum((1.02, 0.86, -0.20), 0.32, 1.5, 'MetalPlate', (0, 0, 1), 16, 0.03), box((1.02, 0.86, -0.72), (0.67, 0.67, 0.06), gun, 0.01), box((1.02, 0.86, 0.32), (0.67, 0.67, 0.06), gun, 0.01), box((1.04, 0.98, 0.80), (0.56, 0.56, 0.46), paint, 0.03, None, light), box((1.33, 0.98, 0.80), (0.02, 0.06, 0.16), gun, 0.006)]
    side += [box((1.02, 0.98, 1.10), (0.24, 0.64, 0.20), gun, 0.02), box((1.02, 1.0, -4.12), (0.24, 0.60, 0.20), gun, 0.02)]
    parts += both(side)
    return parts


def bed():
    top = deck_y
    parts = [box((0, top - 0.05, -1.52), (2.60, 0.12, 5.6), dark, 0.02)] + both([box((1.27, top + 0.03, -1.52), (0.07, 0.14, 5.62), paint, 0.014, None, light)])
    parts += [box((x, top + 0.02, -1.4), (0.34, 0.025, 4.9), gun, 0.004) for x in (-0.98, 0.98)] + [box((s * 0.98, top + 0.036, -3.6 + i * 0.36), (0.32, 0.012, 0.05), steel, 0.002) for s in (-1, 1) for i in range(13)]
    parts += [box((0, 2.0, 1.78), (2.42, 1.34, 0.92), paint, 0.05, None, light), box((0, 2.70, 1.78), (2.0, 0.08, 0.7), dark, 0.02)]
    parts += both([box((1.215, 2.0, 1.78), (0.02, 0.92, 0.70), dark, 0.008)] + [box((1.232, 1.72 + i * 0.11, 1.78), (0.024, 0.045, 0.60), black, 0.004, (0, 0, -24)) for i in range(6)])
    parts += [drum((-0.72, 2.76, 1.78), 0.26, 0.05, gun, (0, 1, 0), 14, 0.01), drum((-0.72, 2.79, 1.78), 0.20, 0.03, black, (0, 1, 0), 14, 0.006), tube([(1.06, 1.5, 1.24), (1.06, 2.86, 1.24), (1.06, 3.06, 1.14)], 0.07, 'MetalPlate', 8), drum((1.06, 1.95, 1.24), 0.11, 0.9, trim, (0, 1, 0), 10, 0.02)]
    parts += [box((0.30, 2.82, 1.92), (0.20, 0.18, 0.20), gun, 0.03), tube([(0.30, 2.88, 1.92), (0.30, 3.12, 1.90)], 0.03, gun, 8), lathe((0.30, 3.20, 1.92), [(0.05, -0.05), (0.20, 0.01), (0.31, 0.10), (0.31, 0.115), (0.19, 0.035), (0, 0.0)], [light, light, gun, 'ClothWhite', 'ClothWhite'], 14, (0, 0.45, 0.89)), drum((0.30, 3.30, 2.12), 0.028, 0.06, 'Red', (0, 0.45, 0.89), 8, 0.006)]
    yoke = [box((0.46, 1.44, hinge[2]), (0.14, 0.40, 0.46), gun, 0.04), box((0.46, 1.32, hinge[2] + 0.02), (0.26, 0.10, 0.62), dark, 0.02)]
    parts += both(yoke) + [drum(hinge, 0.09, 1.16, bolt, (1, 0, 0), 14, 0.014)]
    parts += both([box((0.20, top + 0.10, 0.62), (0.12, 0.22, 0.20), gun, 0.03), box((0.52, 1.44, 0.98), (0.34, 0.22, 0.12), dark, 0.03)]) + [box((0, 1.60, 1.16), (1.5, 0.12, 0.14), gun, 0.02)]
    parts += both([box((1.05, 1.06, -4.33), (0.40, 0.16, 0.06), steel, 0.014), box((1.14, 1.06, -4.366), (0.14, 0.1, 0.018), 'Red', 0.006), box((0.96, 1.06, -4.366), (0.1, 0.1, 0.018), 'White', 0.006), box((0.62, 0.92, -4.30), (0.12, 0.2, 0.14), gun, 0.02)])
    for i in range(8): parts.append(box((-1.12 + i * 0.32, 1.22, -4.326), (0.17, 0.12, 0.012), 'ClothYellow' if i % 2 else black, 0, (0, 0, 0)))
    parts += number_plate(0.86, -4.30, -1)
    parts += jerrycan((-1.12, 1.62, 1.12), 'ClothOlive', (0, 90, 0)) + pack((1.0, 1.44, 0.72), (0.34, 0.22, 0.44), 'ClothBrown')
    return parts


def arm():
    x, y, z = hinge
    rail = []
    for s in (-1, 1): rail.append(box((s * 0.40, 1.60, -1.42), (0.13, 0.20, 5.0), steel, 0.02))
    parts = rail + [box((0, 1.60, q), (0.80, 0.14, 0.12), gun, 0.014) for q in (-3.5, -2.7, -1.9, -1.1, -0.3, 0.5, 0.98)]
    for a, b in ((-3.5, -2.7), (-1.9, -1.1), (-0.3, 0.5)): parts += [beam((-0.36, 1.60, a), (0.36, 1.60, b), 0.07, 0.06, gun, 0.01, (0, 1, 0)), beam((0.36, 1.60, a), (-0.36, 1.60, b), 0.07, 0.06, gun, 0.01, (0, 1, 0))]
    parts += [box((s * 0.40, 1.56, z), (0.13, 0.30, 0.34), steel, 0.05) for s in (-1, 1)]
    for q in (-2.9, -0.5):
        for s in (-1, 1):
            parts += [box((s * 0.43, 1.74, q), (0.62, 0.10, 0.20), dark, 0.02), box((s * 0.43 - 0.29, 1.90, q), (0.05, 0.30, 0.18), paint, 0.014), box((s * 0.43 + 0.29, 1.90, q), (0.05, 0.30, 0.18), paint, 0.014)]
    parts += [box((0, 1.98, -3.70), (1.66, 0.76, 0.09), dark, 0.03, None, light)] + [drum((s * 0.43, 2.06, -3.645), 0.27, 0.03, black, (0, 0, 1), 16, 0.006) for s in (-1, 1)]
    parts += [box((s * 0.84, 1.98, -3.62), (0.05, 0.70, 0.22), paint, 0.014) for s in (-1, 1)]
    return parts


def missile(x):
    y, tail = 2.07, -3.60
    c = (x, y, tail)
    body = lathe(c, [(0, 0.05), (0.13, 0.05), (0.17, 0), (0.20, 0), (0.24, 0.10), (0.24, 0.72), (0.24, 0.80), (0.24, 2.55), (0.24, 2.63), (0.24, 2.95), (0.24, 3.03), (0.24, 3.62), (0.225, 3.95), (0.185, 4.30), (0.12, 4.62), (0.055, 4.84), (0, 4.92)], [black, black, gun, gun, 'PlasterWhite', 'Red', 'PlasterWhite', black, 'ClothYellow', black, 'PlasterWhite', 'PlasterWhite', 'Red', 'Red', 'Red', 'RedRockDark'], 16, (0, 0, 1))
    parts = [body]
    for i in range(4):
        a = math.radians(45 + i * 90)
        out = Vector((math.cos(a), math.sin(a), 0))
        side = Vector((-math.sin(a), math.cos(a), 0))
        for z0, z1, r1, sweep_z, tone in ((0.06, 0.86, 0.50, 0.34, 'MetalPlateDark'), (2.98, 3.36, 0.38, 0.16, 'MetalPlateDark')):
            pts = [out * 0.225 + Vector((0, 0, z0)), out * r1 + Vector((0, 0, z0 + 0.02)), out * r1 + Vector((0, 0, z1 - sweep_z)), out * 0.225 + Vector((0, 0, z1))]
            parts.append(plate([tuple(Vector(c) + p + side * 0.014) for p in pts], tuple(side), 0.028, tone, 0.006))
    parts += [box((x, y + 0.245, tail + 1.6), (0.07, 0.03, 0.9), gun, 0.008), drum((x, y + 0.243, tail + 2.3), 0.04, 0.02, bolt, (0, 1, 0), 8, 0.004)]
    return parts, c


def legs():
    parts = []
    for s in (-1, 1):
        for z in (1.10, -4.12): parts += [box((s * 1.02, 0.78, z), (0.15, 0.62, 0.12), 'MetalPlate', 0.014), drum((s * 1.02, 0.47, z), 0.21, 0.07, gun, (0, 1, 0), 12, 0.018)]
    return parts


def fit(x, y, z):
    half = 1.20 if y < 1.5 else lerp(1.26, 1.09, max(0, min(1, (y - 1.88) / 0.96)))
    ahead = 3.98 if y <= 1.90 else lerp(3.98, 3.64, min(1, (y - 1.90) / 0.94))
    return (max(-half, min(half, x)), y, min(ahead, z))


def inside():
    skin, trimmed, cloth = 'RoofSlate', 'MetalDark', 'ClothOlive'
    lo, hi, W, z0, z1 = 1.30, 2.85, 1.4, 4.1, 2.44
    rows = (0.18, 0.21, 0.58, 0.60)
    parts = [wall((-W, lo, z1), (0, 0, 1), (1, 0, 0), (z0 - z1, 2 * W), [], black, (0, 1, 0), fit), wall((-W, hi, z1), (0, 0, 1), (1, 0, 0), (z0 - z1, 2 * W), [], 'PlasterCream', (0, -1, 0), fit)]
    for s in (-1, 1): parts += [wall((s * W, lo, z1), (0, 0, 1), (0, 1, 0), (z0 - z1, hi - lo), [(2.76 - z1, 0.74, 3.60 - z1, 1.38)], skin, (-s, 0, 0), fit, rows, 0.06, dark)]
    parts += [wall((-W, lo, z1), (1, 0, 0), (0, 1, 0), (2 * W, hi - lo), [], skin, (0, 0, 1), fit, rows), wall((-W, lo, z0), (1, 0, 0), (0, 1, 0), (2 * W, hi - lo), [(W - 1.08, 0.72, W - 0.06, 1.42), (W + 0.06, 0.72, W + 1.08, 1.42)], skin, (0, 0, -1), fit, rows, 0.09, dark)]
    parts += [box((0, 1.78, 3.80), (2.44, 0.26, 0.34), trimmed, 0.05), box((-0.62, 1.87, 3.60), (0.66, 0.16, 0.16), trimmed, 0.04, (-12, 0, 0)), box((-0.62, 1.86, 3.512), (0.56, 0.13, 0.012), black, 0.006, (-12, 0, 0))]
    for x, r in ((-0.78, 0.052), (-0.64, 0.052)): parts += gauge((x, 1.865, 3.498), r, 'ClothWhite', None)
    parts += [box((-0.44, 1.87, 3.504), (0.16, 0.09, 0.012), 'ClothGreen', 0.004)]
    parts += [box((0.62, 1.90, 3.58), (0.86, 0.30, 0.14), trimmed, 0.03, (-14, 0, 0)), box((0.46, 1.91, 3.50), (0.44, 0.23, 0.014), 'ClothNavy', 0.005, (-14, 0, 0)), box((0.46, 1.91, 3.491), (0.36, 0.012, 0.008), 'ClothGreen', 0, (-14, 0, 0)), box((0.46, 1.91, 3.491), (0.012, 0.19, 0.008), 'ClothGreen', 0, (-14, 0, 0)), drum((0.55, 1.95, 3.486), 0.016, 0.01, 'Red', (0, 0, -1), 8, 0.002)]
    parts += [box((0.78 + (i % 3) * 0.075, 1.96 - (i // 3) * 0.075, 3.50 + (i // 3) * 0.018 - 0.01), (0.048, 0.048, 0.026), ('ClothYellow', 'ClothWhite', 'ClothGreen', 'ClothOrange', 'ClothWhite', 'ClothWhite')[i], 0.008, (-14, 0, 0)) for i in range(6)]
    parts += [box((0.86, 1.79, 3.50), (0.14, 0.05, 0.10), 'ClothYellow', 0.012), drum((0.86, 1.825, 3.50), 0.036, 0.04, 'Red', (0, 1, 0), 12, 0.012)]
    parts += seat((-0.62, 1.62, 2.94), 0.56, 0.62, cloth, 'Leather', 6) + seat((0.62, 1.62, 2.94), 0.56, 0.62, cloth, 'Leather', 6) + [box((x, 1.37, 3.0), (0.44, 0.14, 0.42), gun, 0.02) for x in (-0.62, 0.62)]
    parts += [box((0, 1.46, 3.05), (0.44, 0.30, 1.1), trimmed, 0.04), tube([(-0.10, 1.6, 3.36), (-0.10, 1.90, 3.26)], 0.016, bolt, 6), drum((-0.10, 1.915, 3.255), 0.036, 0.055, black, (0, 1, -0.3), 10, 0.014), box((0.06, 1.63, 2.98), (0.26, 0.03, 0.34), 'ClothBrown', 0.01)]
    parts += [tube([(-0.62, 1.72, 3.66), (-0.62, 1.80, 3.42)], 0.028, black, 8)] + [box((-0.62 + x, 1.42, 3.72), (w, 0.12, 0.02), bolt, 0.006, (-28, 0, 0)) for x, w in ((-0.17, 0.09), (-0.02, 0.09), (0.13, 0.07))]
    parts += inside_light((0, 2.835, 3.0)) + [box((x, 2.80, 3.50), (0.66, 0.025, 0.2), 'ClothBrown', 0.008, (8, 0, 0)) for x in (-0.6, 0.6)]
    parts += [box((0, 2.30, 2.50), (1.2, 0.5, 0.10), gun, 0.02)] + [box((-0.42 + i * 0.28, 2.30, 2.556), (0.2, 0.36, 0.02), ('ClothOlive', 'ClothOlive', 'Red', 'ClothOlive')[i], 0.008) for i in range(4)]
    return parts


reset()
join('Corpo', cab() + bed())
join('Chassi', chassis())
join('Interior', inside())
join('Braco', arm(), hinge)
for i, x in enumerate((-0.43, 0.43)):
    made, tail = missile(x)
    join('Missil%d' % i, made, tail)
join('Patas', legs())
join('Cilindro', [drum((0, 0, 0.5), 0.10, 1.0, gun, (0, 0, 1), 12, 0.014), drum((0, 0, 0.96), 0.118, 0.10, steel, (0, 0, 1), 12, 0.014), drum((0, 0, 0), 0.12, 0.2, gun, (1, 0, 0), 10, 0.014)])
join('Haste', [drum((0, 0, 0.5), 0.062, 1.0, 'MetalLight', (0, 0, 1), 12, 0.0)])
center = (-0.62, 1.82, 3.38)
join('Volante', steering_wheel(center, 32, 0.215, 0.018, (30, 150, 270)), center)
join('FarolAceso', lit_gauge((-0.78, 1.865, 3.498), 0.052, None) + lit_gauge((-0.64, 1.865, 3.498), 0.052, None) + both([drum((0.88, 1.24, nose + 0.107), 0.09, 0.014, 'Flash', (0, 0, 1), 14, 0.004), box((1.14, 1.06, -4.37), (0.13, 0.092, 0.014), 'CrabShell', 0.005)]))
join('FreioAceso', both([box((1.14, 1.06, -4.375), (0.134, 0.095, 0.014), 'Red', 0.005)]))
join('ReAceso', both([box((0.96, 1.06, -4.375), (0.095, 0.095, 0.014), 'Flash', 0.004)]))
for tag, z in zip('ABCD', axles):
    for suffix, x in (('E', -track), ('D', track)): wheel('Roda' + tag + suffix, (x, hub, z), radius, tire, 'ClothOlive', 'MetalDark', 1 if x > 0 else -1, 6, 22, True)
point('Assento0', (-0.62, 1.62, 2.92))
point('Assento1', (0.62, 1.62, 2.92))
point('PistaoA', (0, 1.10, -1.75))
point('PistaoB', (0, 1.50, -0.55))
point('Farol0', (-0.88, 1.24, nose + 0.16))
point('Farol1', (0.88, 1.24, nose + 0.16))
point('Escape', (1.06, 3.1, 1.1))
point('Fumaca', (0, 2.8, 1.78))
needle('PonteiroV', (-0.78, 1.865, 3.498), 0.052)
needle('PonteiroG', (-0.64, 1.865, 3.498), 0.052)
export('TERRA/caminhao_misseis')
if flags('--foto'):
    shown = [o.name for o in bpy.context.scene.objects if o.type == 'MESH' and o.name not in ('Cilindro', 'Haste')]
    photo('misseis', (28, 95, 208, 318), 16, only=shown)
    arm_obj = bpy.data.objects['Braco']
    pivot = P(*hinge)
    spin = Matrix.Translation(pivot) @ Matrix.Rotation(math.radians(-78), 4, 'X') @ Matrix.Translation(-pivot)
    for name in ('Braco', 'Missil0', 'Missil1'): bpy.data.objects[name].matrix_world = spin @ bpy.data.objects[name].matrix_world
    bpy.data.objects['Patas'].location.z -= 0.44
    photo('misseis_erguido', (40, 215), 12, only=shown)
if flags('--olho'): view('misseis_olho', (-0.62, 2.36, 3.0), ((0, -6), (60, -14)))
