import sys
from ITENS_kit import *

red, redDark = 'HullRed', 'TimberRedDark'
yellow, yellowDark = 'DrillPaint', 'DrillPaintDark'
graphite, graphiteDark, tread = 'DrillSteel', 'DrillSteelDark', 'DrillIron'


def hull(s, center, size, color, corner, crown=0.03, belt=None, steps=4):
    w, d, h = size
    outline = rounded(w, d, corner, steps)
    x, y, z = center
    levels = [(0.0, 1.0, 1.0)]
    for i in range(1, 5):
        angle = math.radians(i * 22.5)
        levels.append((h - crown + math.sin(angle) * crown, 1 - (1 - math.cos(angle)) * crown * 2 / w, 1 - (1 - math.cos(angle)) * crown * 2 / d))
    levels.insert(1, (h - crown, 1.0, 1.0))
    piece = bmesh.new()
    rings = [[piece.verts.new((x + px * gx, y + py * gy, z + height)) for px, py in outline] for height, gx, gy in levels]
    count = len(outline)
    for low, high in zip(rings, rings[1:]):
        for i in range(count): piece.faces.new((low[i], low[(i + 1) % count], high[(i + 1) % count], high[i]))
    piece.faces.new(list(reversed(rings[0])))
    piece.faces.new(rings[-1])
    s.take(piece, Matrix.Identity(4), color)


def small_panel(s, x, y, z):
    s.box((x + 0.07, y + 0.037, z - 0.04), (0.33, 0.045, 0.25), steelDark, 0.01, None, None, 2)
    s.box((x + 0.07, y + 0.012, z - 0.04), (0.3, 0.008, 0.22), 'Black', 0.003)
    dial(s, (x, y + 0.008, z), 0.056)
    for shift in (0.115, 0.175): outlet(s, (x + shift, y + 0.006, z - 0.09), 0.046)
    s.box((x - 0.01, y + 0.006, z - 0.105), (0.08, 0.01, 0.03), 'Hazard', 0.004)
    s.box((x + 0.145, y + 0.006, z + 0.012), (0.05, 0.012, 0.05), iron, 0.006)


def silencioso():
    s = Lean()
    for x in (-0.33, 0.33):
        for y in (-0.19, 0.19): s.lathe([(0.044, 0.0, 'Rubber'), (0.048, 0.008, 'Rubber'), (0.042, 0.05, 'Rubber'), (0.028, 0.056, iron), (0.028, 0.08, iron)], 12, at(x, y, 0))
    hull(s, (0, 0, 0.07), (0.88, 0.56, 0.14), graphiteDark, 0.09, 0.012)
    hull(s, (0, 0, 0.2), (0.86, 0.54, 0.42), red, 0.1, 0.055)
    s.tube([(px, py, 0.208) for px, py in rounded(0.872, 0.552, 0.098, 4)], 0.012, 6, 'Rubber', True)
    s.tube([(px, py, 0.556) for px, py in rounded(0.863, 0.543, 0.1, 4)], 0.006, 5, redDark, True)
    for side in (-1, 1):
        louvers(s, (side * 0.431, 0.0, 0.4), 0.3, 0.2, 7, (side, 0, 0), 'Black', iron, redDark)
        s.box((side * 0.435, 0, 0.255), (0.03, 0.17, 0.03), iron, 0.006)
        s.tube(curve([(side * 0.44, -0.07, 0.14), (side * 0.478, -0.066, 0.145), (side * 0.488, -0.05, 0.146), (side * 0.488, 0.05, 0.146), (side * 0.478, 0.066, 0.145), (side * 0.44, 0.07, 0.14)], 2), 0.012, 7, iron)
    small_panel(s, 0.1, -0.318, 0.44)
    s.box((-0.225, -0.272, 0.41), (0.3, 0.012, 0.26), redDark, 0.005)
    s.box((-0.225, -0.277, 0.41), (0.28, 0.012, 0.24), red, 0.005)
    for z in (0.33, 0.49): s.box((-0.372, -0.282, z), (0.02, 0.02, 0.05), iron, 0.004)
    s.box((-0.1, -0.286, 0.41), (0.022, 0.016, 0.06), 'Black', 0.004)
    s.box((-0.235, -0.284, 0.352), (0.226, 0.006, 0.086), 'Paper', 0.002, spin('Y', 4))
    write(s, 'SHHH!', (-0.235, -0.2872, 0.352), 0.05, 'Black', (0, -1, 0), (0.0698, 0, 0.9976), 0.5, 0.3, 0.19, 0.0025, 0.14)
    mute(s, (-0.235, -0.2835, 0.466), 0.05, lift=0.002)
    s.box((0.0, 0.278, 0.4), (0.62, 0.012, 0.24), redDark, 0.005)
    louvers(s, (0.0, 0.283, 0.4), 0.5, 0.17, 6, (0, 1, 0), 'Black', iron, redDark)
    s.lathe([(0.05, 0.62, steelDark), (0.055, 0.626, steelDark), (0.055, 0.65, 'Black'), (0.047, 0.66, 'Black'), (0, 0.661, 'Black')], 16, at(-0.27, -0.13, 0))
    for i in range(8):
        turn = spin('Z', i * 45)
        s.box(Vector((-0.27, -0.13, 0.64)) + turn @ Vector((0.055, 0, 0)), (0.008, 0.012, 0.018), 'Black', 0.002, turn)

    r, height, back = 0.094, 0.79, 0.075
    s.lathe([(0.062, 0.6, iron), (0.062, 0.618, iron), (0.05, 0.626, iron)], 14, at(-0.375, back, 0))
    for i in range(6):
        turn = spin('Z', i * 60)
        s.rivet(Vector((-0.375, back, 0.617)) + turn @ Vector((0.054, 0, 0)), (0, 0, 1), 0.007, steel, 6)
    s.tube(curve([(-0.375, back, 0.61), (-0.38, back, 0.69), (-0.372, back, 0.755), (-0.34, back, 0.785), (-0.285, back, height)], 4), 0.044, 12, 'Rust')
    s.ring((-0.375, back, 0.66), 0.045, 0.006, 'CopperWorn', 12, 5)
    pipe = along('X', (-0.33, back, height))
    silencer(s, pipe, 0.83, r)
    hoseclamp(s, along('X', (-0.306, back, height)), 0.052, 0.026, 200)
    for x in (-0.115, 0.29):
        s.box((x, back, 0.655), (0.05, 0.16, 0.09), iron, 0.01)
        hoseclamp(s, along('X', (x, back, height)), r * 1.07, 0.03, 128)
    tape(s, along('X', (0.09, back, height)), r * 1.095, 0.09, 2)
    s.lathe([(0.0375, 0.0, 'Soot'), (0.05, 0.0, 'Soot'), (0.07, 0.0, 'MetalDark')], 14, along('X', (0.5012, back, height)), (False, False))

    s.box((0.31, -0.18, 0.625), (0.05, 0.05, 0.03), iron, 0.008)
    s.lathe([(0.012, 0.63, iron), (0.012, 0.69, iron)], 8, at(0.31, -0.18, 0))
    pane = flood(s, (0.31, -0.18, 0.735), 0.15, 0.1)
    s.done('Corpo')
    needle((0.1, -0.31, 0.44), 0.056)
    bulb((0.245, -0.3185, 0.452))
    empty('Escape', (0.52, back, height))
    empty('Clarao', (pane[0], pane[1] - 0.06, pane[2]))
    empty('Tomada', (0.245, -0.33, 0.35))


def skid(s, body):
    s.box((0, 0, 0.18), (2.16, 0.92, 0.2), graphiteDark, 0.03, None, None, 2)
    for y in (-0.44, 0.44): s.box((0, y, 0.09), (2.2, 0.1, 0.14), body, 0.016)
    for x in (-1.05, 1.05): s.box((x, 0, 0.09), (0.1, 0.88, 0.14), body, 0.016)
    for y in (-1, 1):
        for x in (-0.42, 0.42):
            s.box((x, y * 0.489, 0.09), (0.26, 0.012, 0.086), 'Black', 0.0)
            for k in (-1, 1): s.box((x + k * 0.138, y * 0.489, 0.09), (0.018, 0.02, 0.11), graphiteDark, 0.004)
        hazard(s, (-1.09, y * 0.49, 0.09), (-0.72, y * 0.49, 0.09), 0.1, 8, (0, y, 0), lift=0.004)
        hazard(s, (0.72, y * 0.49, 0.09), (1.09, y * 0.49, 0.09), 0.1, 8, (0, y, 0), lift=0.004)
    for x in (-0.95, 0.95):
        for y in (-0.42, 0.42): s.box((x, y, 0.012), (0.2, 0.13, 0.024), 'Rubber', 0.008)


def tank_window(s, x, z):
    s.box((x, -0.462, z), (0.44, 0.012, 0.06), iron, 0.004)
    s.box((x, -0.4675, z), (0.4, 0.012, 0.034), 'ScorpionAmber', 0.0)
    for i in range(7): s.box((x - 0.18 + i * 0.06, -0.474, z + 0.005), (0.004, 0.002, 0.02), 'Black', 0.0)
    write(s, '240L', (x + 0.37, -0.4605, z), 0.062, 'Hazard', (0, -1, 0), wide=0.56, gap=0.28, weight=0.19)


def cabinet(s, x, front, z, tall, body):
    y = front
    s.box((x, y + 0.012, z), (0.42, 0.03, tall), iron, 0.008)
    s.box((x, y - 0.0045, z), (0.386, 0.01, tall - 0.034), 'Black', 0.004)
    top = z + tall / 2 - 0.115
    dial(s, (x - 0.09, y - 0.009, top), 0.084)
    s.box((x + 0.1, y - 0.011, top + 0.03), (0.13, 0.01, 0.075), 'VisorGlass', 0.004)
    for i in range(3): s.box((x + 0.082 - i * 0.004, y - 0.0168, top + 0.05 - i * 0.02), (0.07 - i * 0.016, 0.002, 0.007), 'LeafLight' if i < 2 else 'Hazard', 0.0)
    s.lathe([(0.03, 0.0, 'Hazard'), (0.03, 0.006, 'Hazard'), (0.02, 0.008, 'HullRed'), (0.02, 0.02, 'HullRed'), (0.028, 0.022, 'HullRed'), (0.028, 0.036, 'HullRed'), (0.02, 0.042, 'HullRed'), (0, 0.042, 'HullRed')], 16, along('-Y', (x + 0.065, y - 0.009, top - 0.062)))
    s.box((x + 0.145, y - 0.012, top - 0.058), (0.052, 0.012, 0.052), iron, 0.006)
    low = z - tall / 2 + 0.115
    middle = (top + low) / 2 - 0.005
    s.box((x, y - 0.0105, middle), (0.34, 0.006, 0.2), graphiteDark, 0.004)
    for i, turn in enumerate((-40, 15, 48)):
        spot = (x - 0.108 + i * 0.108, y - 0.0125, middle + 0.028)
        dial(s, spot, 0.044, ((-1, 'Black'), (0, 'Black'), (1, 'Black'), (2, 'HullRed')))
        s.box(Vector(spot) + Vector((0, -0.0086, 0)) + spin('Y', turn) @ Vector((0, 0, 0.012)), (0.004, 0.002, 0.03), 'HullRed', 0.0, spin('Y', turn))
    s.box((x, y - 0.015, middle - 0.057), (0.3, 0.008, 0.04), 'Black', 0.003)
    for i in range(9): s.box((x - 0.128 + i * 0.032, y - 0.0205, middle - 0.053 + (i % 3 == 1) * -0.008), (0.014, 0.01, 0.014), 'PlasterCream' if i % 4 else 'HullRed', 0.002)
    for i, color in enumerate(('ClothBlue', 'HullRed', 'ClothBlue')): plug(s, (x - 0.12 + i * 0.12, y - 0.0095, low), 0.04, color)
    for i in range(4): s.box((x - 0.12 + i * 0.05, y - 0.012, low + 0.088), (0.03, 0.012, 0.036), 'PlasterCream', 0.003)
    for i in range(4): s.box((x - 0.12 + i * 0.05, y - 0.021, low + 0.094), (0.012, 0.012, 0.014), 'Black', 0.002)
    s.box((x + 0.105, y - 0.0115, low + 0.088), (0.08, 0.006, 0.03), 'Hazard', 0.002)
    return (x - 0.09, y - 0.009, top), (x + 0.145, y - 0.019, top - 0.058), (x, y - 0.03, low)


def industrial():
    s = Lean()
    skid(s, yellow)
    tank_window(s, 0.0, 0.225)
    deck = 0.28
    for y in (-0.2, 0.2): s.box((-0.12, y, deck + 0.03), (1.5, 0.08, 0.06), iron, 0.008)
    for x in (-0.7, 0.05, 0.5):
        for y in (-0.2, 0.2): s.box((x, y, deck + 0.075), (0.1, 0.1, 0.04), 'Rubber', 0.008)

    s.box((-0.33, 0, 0.6), (0.78, 0.36, 0.36), yellow, 0.03, None, None, 2)
    s.box((-0.33, 0, 0.4), (0.7, 0.28, 0.1), graphiteDark, 0.03)
    s.box((-0.33, 0, 0.8), (0.76, 0.3, 0.06), graphite, 0.01)
    for i in range(4):
        x = -0.6 + i * 0.18
        s.box((x, 0, 0.87), (0.15, 0.26, 0.09), yellowDark, 0.02, None, None, 2)
        s.lathe([(0.018, 0.91, steelDark), (0.018, 0.926, steelDark), (0.01, 0.932, steelDark)], 8, at(x, 0.05, 0))
        s.tube(curve([(x, -0.1, 0.9), (x, -0.19, 0.885), (x + 0.01, -0.215, 0.8), (x + 0.02, -0.2, 0.7)], 2), 0.009, 5, bright)
        s.tube(curve([(x, 0.12, 0.84), (x, 0.21, 0.84), (x + 0.02, 0.245, 0.88), (x + 0.05, 0.25, 0.93)], 3), 0.034, 8, 'Rust')
        s.box((x, 0.142, 0.84), (0.1, 0.02, 0.08), iron, 0.004)
    s.box((-0.3, -0.2, 0.66), (0.5, 0.05, 0.09), graphite, 0.012)
    s.tube([(-0.68, 0.25, 0.94), (0.02, 0.25, 0.94)], 0.05, 10, 'Rust')
    s.ring((0.02, 0.25, 0.94), 0.05, 0.012, 'CopperWorn', 12, 5, spin('Y', 90))
    s.lathe([(0.06, 0.0, iron), (0.105, 0.03, iron), (0.115, 0.06, graphite), (0.115, 0.1, graphite), (0.09, 0.13, iron), (0.06, 0.15, iron)], 18, along('X', (0.03, 0.25, 0.94)))
    s.tube(curve([(0.17, 0.25, 0.94), (0.25, 0.25, 0.95), (0.3, 0.25, 1.0), (0.31, 0.25, 1.1)], 4), 0.045, 10, 'Rust')
    s.lathe([(0.05, 1.06, iron), (0.082, 1.09, 'Rust'), (0.082, 1.36, 'Rust'), (0.05, 1.39, iron), (0.042, 1.39, iron), (0.042, 1.5, iron), (0.036, 1.5, 'Black'), (0.036, 1.45, 'Black'), (0, 1.45, 'Black')], 16, at(0.31, 0.25, 0), (True, False))
    for i in range(5):
        for k in range(8):
            turn = spin('Z', k * 45 + 22)
            s.box(Vector((0.31, 0.25, 1.13 + i * 0.045)) + turn @ Vector((0.083, 0, 0)), (0.006, 0.03, 0.016), iron, 0.0, turn)
    s.box((-0.4, -0.215, 0.565), (0.34, 0.09, 0.03), iron, 0.006)
    for i in range(3):
        s.lathe([(0.042, 0.0, 'White' if i else 'Hazard'), (0.046, 0.006, 'White' if i else 'Hazard'), (0.046, 0.12, 'White' if i else 'Hazard'), (0.036, 0.136, iron), (0.036, 0.15, iron)], 12, at(-0.52 + i * 0.12, -0.245, 0.42))
        s.ring((-0.52 + i * 0.12, -0.245, 0.48), 0.0465, 0.004, 'ClothBlue' if i else 'Black', 12, 4)
    s.lathe([(0.1, 0.0, 'Black'), (0.115, 0.01, 'Black'), (0.115, 0.27, 'Black'), (0.1, 0.28, 'Black'), (0.03, 0.28, iron), (0.03, 0.3, iron)], 18, along('X', (-0.62, -0.06, 1.05)))
    for i in range(5): s.ring((-0.57 + i * 0.042, -0.06, 1.05), 0.116, 0.007, iron, 18, 5, spin('Y', 90))
    s.tube(curve([(-0.63, -0.06, 1.05), (-0.7, -0.05, 1.03), (-0.71, 0.0, 0.97), (-0.66, 0.02, 0.9)], 4), 0.045, 10, 'Rubber')
    for x in (-0.52, -0.42): s.beam((x, -0.06, 0.9), (x, -0.06, 0.95), 0.03, 0.12, iron, 0.004, (0, 1, 0))

    s.box((-0.98, 0, 0.72), (0.12, 0.74, 0.8), graphiteDark, 0.014)
    s.box((-0.98, 0, 1.135), (0.16, 0.78, 0.05), iron, 0.012)
    s.box((-0.98, 0, 0.305), (0.16, 0.78, 0.05), iron, 0.012)
    for y in (-0.385, 0.385): s.box((-0.98, y, 0.72), (0.15, 0.03, 0.8), iron, 0.008)
    s.box((-1.045, 0, 0.72), (0.006, 0.68, 0.76), 'Black', 0.0)
    for i in range(17): s.box((-1.052, -0.32 + i * 0.04, 0.72), (0.014, 0.012, 0.75), steelDark, 0.0)
    for z in (0.53, 0.91): s.box((-1.058, 0, z), (0.014, 0.7, 0.024), iron, 0.0)
    s.lathe([(0.045, 1.15, iron), (0.045, 1.166, iron), (0.034, 1.17, iron), (0.034, 1.19, 'Black'), (0, 1.194, 'Black')], 12, at(-0.98, -0.2, 0))
    s.lathe([(0.335, 0.0, 'Black'), (0.335, 0.07, 'Black'), (0.32, 0.07, 'Black'), (0.32, 0.0, 'Black')], 28, along('X', (-0.918, 0, 0.7)), (False, False))
    s.tube(curve([(-0.93, 0.26, 1.02), (-0.86, 0.26, 1.03), (-0.8, 0.2, 0.98), (-0.73, 0.1, 0.84)], 4), 0.028, 8, 'Rubber')
    s.lathe([(0.04, 0.0, iron), (0.04, 0.14, iron)], 12, along('-X', (-0.71, 0, 0.7)))
    for y, z, r in ((0, 0.7, 0.075), (0.0, 0.5, 0.09), (-0.16, 0.62, 0.045)): s.lathe([(r * 0.86, 0.0, iron), (r, 0.006, iron), (r * 0.88, 0.02, 'Black'), (r, 0.034, iron), (r * 0.86, 0.04, iron)], 18, along('-X', (-0.735, y, z)))
    loop = [Vector((0, 0.0, 0.775 + 0.0)), Vector((0, 0.075, 0.7)), Vector((0, 0.09, 0.5)), Vector((0, 0.0, 0.41)), Vector((0, -0.09, 0.5)), Vector((0, -0.205, 0.62)), Vector((0, -0.17, 0.665))]
    s.tube([(-0.755, p.y, p.z) for p in loop], 0.012, 4, 'Black', True)

    s.lathe([(0.2, 0.0, iron), (0.27, 0.02, iron), (0.275, 0.05, iron), (0.275, 0.07, graphite), (0.275, 0.4, graphite), (0.265, 0.42, iron), (0.21, 0.47, iron), (0.12, 0.48, iron)], 24, along('X', (0.07, 0, 0.66)))
    for i in range(16):
        turn = Matrix.Rotation(math.tau * i / 16, 4, 'Z')
        spot = along('X', (0.07, 0, 0.66)) @ turn
        s.box(spot @ Vector((0.276, 0, 0.235)), (0.012, 0.03, 0.26), iron, 0.0, spot.to_3x3())
    s.box((0.3, 0.0, 0.94), (0.24, 0.24, 0.12), graphite, 0.014)
    s.box((0.3, 0.0, 1.004), (0.26, 0.26, 0.016), iron, 0.004)
    s.box((0.3, 0, 0.36), (0.3, 0.34, 0.1), iron, 0.01)
    s.tube(curve([(0.38, -0.08, 0.98), (0.48, -0.1, 1.0), (0.58, -0.12, 0.96), (0.68, -0.14, 0.9)], 4), 0.024, 8, 'Black')
    s.tube(curve([(0.38, 0.02, 0.97), (0.48, 0.03, 1.02), (0.58, 0.02, 0.98), (0.68, 0.0, 0.9)], 4), 0.024, 8, 'Black')

    s.box((0.88, -0.05, 0.71), (0.4, 0.72, 0.84), yellow, 0.02, None, None, 2)
    s.box((0.88, -0.05, 1.14), (0.43, 0.76, 0.03), graphiteDark, 0.01)
    face, light, socket = cabinet(s, 0.88, -0.42, 0.73, 0.72, yellow)
    louvers(s, (1.081, -0.05, 0.56), 0.46, 0.3, 8, (1, 0, 0), 'Black', iron, graphiteDark)
    louvers(s, (0.88, 0.3105, 0.74), 0.24, 0.42, 10, (0, 1, 0), 'Black', iron, graphiteDark)
    tri = [(-0.095, -0.07), (0.095, -0.07), (0, 0.095)]
    patch(s, tri, (1.081, -0.05, 0.93), 'Black', (1, 0, 0), lift=0.003)
    patch(s, [(x * 0.84, y * 0.84 - 0.002) for x, y in tri], (1.081, -0.05, 0.93), 'Hazard', (1, 0, 0), lift=0.006)
    patch(s, [(0.012, 0.05), (-0.026, -0.012), (-0.004, -0.008), (-0.012, -0.052), (0.026, 0.006), (0.004, 0.004)], (1.081, -0.05, 0.925), 'Black', (1, 0, 0), lift=0.009)

    for x in (-0.93, 0.62):
        for y in (-0.41, 0.41):
            s.beam((x, y, 0.27), (x, y, 1.27), 0.055, 0.055, graphiteDark, 0.008, (0, 1, 0))
            s.box((x, y, 0.29), (0.12, 0.1, 0.03), iron, 0.005)
    for y in (-0.41, 0.41): s.beam((-1.0, y, 1.275), (0.7, y, 1.275), 0.055, 0.055, graphiteDark, 0.008)
    for x in (-0.93, 0.1, 0.62): s.beam((x, -0.41, 1.275), (x, 0.41, 1.275), 0.055, 0.055, graphiteDark, 0.008)
    s.box((-0.42, 0, 1.318), (1.1, 0.88, 0.024), yellow, 0.008)
    for i in range(5): s.box((-0.82 + i * 0.2, 0, 1.333), (0.05, 0.8, 0.014), yellowDark, 0.004)
    s.box((-0.12, 0, 1.36), (0.16, 0.12, 0.06), iron, 0.01)
    s.ring((-0.12, 0, 1.415), 0.05, 0.017, bright, 16, 7, spin('X', 90))
    s.box((-0.62, -0.36, 0.38), (0.32, 0.16, 0.2), 'Black', 0.012)
    s.box((-0.62, -0.36, 0.487), (0.33, 0.17, 0.02), iron, 0.004)
    for x, color in ((-0.72, 'HullRed'), (-0.52, 'Black')):
        s.lathe([(0.02, 0.495, 'Brass'), (0.02, 0.52, 'Brass')], 8, at(x, -0.36, 0))
        s.tube(curve([(x, -0.36, 0.52), (x + 0.02, -0.34, 0.57), (x + 0.1, -0.26, 0.56), (x + 0.16, -0.19, 0.5)], 4), 0.012, 6, color)
    s.lathe([(0.05, 0.28, iron), (0.05, 0.31, iron), (0.042, 0.316, iron), (0.055, 0.32, 'HullRed'), (0.055, 0.35, 'HullRed'), (0.045, 0.358, 'HullRed'), (0, 0.359, 'HullRed')], 14, at(0.45, -0.36, 0))
    for y in (-0.36, 0.3): s.beam((0.58, y, 1.27), (0.7, y, 1.16), 0.04, 0.03, graphiteDark, 0.004, (0, 1, 0))
    s.box((0.42, -0.44, 1.31), (0.06, 0.05, 0.05), iron, 0.006)
    pane = flood(s, (0.42, -0.46, 1.4), 0.24, 0.14, 0.07)
    s.done('Corpo')

    f = Lean()
    f.lathe([(0.05, -0.02, iron), (0.06, -0.012, iron), (0.06, 0.03, iron), (0.04, 0.036, iron)], 14, along('X', (-0.87, 0, 0.7)))
    for i in range(7):
        turn = spin('X', i * 360 / 7)
        f.box(Vector((-0.862, 0, 0.7)) + turn @ Vector((0, 0, 0.175)), (0.01, 0.1, 0.27), 'Hazard' if i == 0 else bright, 0.0, turn @ spin('Z', 34))
    f.done('Ventoinha', pivot=(-0.862, 0, 0.7))
    c = Lean()
    c.box((0.0, 0, 0.004), (0.1, 0.1, 0.008), steelDark, 0.003)
    c.lathe([(0.012, -0.05, iron), (0.012, 0.05, iron)], 8, along('Y', (-0.052, 0, 0.002)))
    c.beam((-0.055, 0, 0.0), (-0.095, 0, -0.03), 0.03, 0.016, iron, 0.003, (0, 1, 0))
    lid = c.done('Tampa')
    for v in lid.data.vertices: v.co.x += 0.052
    lid.location = (0.31 - 0.052, 0.25, 1.505)
    bpy.context.view_layer.update()
    needle(face, 0.084)
    bulb(light, 0.018)
    empty('Escape', (0.31, 0.25, 1.52))
    empty('Clarao', (pane[0], pane[1] - 0.08, pane[2]))
    empty('Tomada', socket)


def industrial_silencioso():
    s = Lean()
    skid(s, yellow)
    tank_window(s, 0.0, 0.225)
    hull(s, (0, 0, 0.27), (2.12, 0.9, 0.86), yellow, 0.1, 0.07)
    s.tube([(px, py, 0.285) for px, py in rounded(2.13, 0.91, 0.1, 4)], 0.014, 6, 'Rubber', True)
    band = rounded(2.128, 0.908, 0.102, 4)
    piece = bmesh.new()
    rings = [[piece.verts.new((x, y, z)) for x, y in band] for z in (0.985, 1.045)]
    for i in range(len(band)): piece.faces.new((rings[0][i], rings[0][(i + 1) % len(band)], rings[1][(i + 1) % len(band)], rings[1][i]))
    s.take(piece, Matrix.Identity(4), graphiteDark)
    for side in (-1, 1):
        y = side * 0.455
        doors = ((-0.74, 0.5), (-0.2, 0.5)) if side < 0 else ((-0.74, 0.5), (-0.2, 0.5), (0.34, 0.5))
        for x, wide in doors:
            s.box((x, y - side * 0.002, 0.64), (wide, 0.014, 0.62), yellowDark, 0.004)
            s.box((x, y + side * 0.004, 0.64), (wide - 0.024, 0.014, 0.596), yellow, 0.005)
            for z in (0.42, 0.86): s.box((x - wide / 2 + 0.006, y + side * 0.01, z), (0.024, 0.022, 0.07), iron, 0.005)
            s.box((x + wide / 2 - 0.06, y + side * 0.012, 0.64), (0.034, 0.01, 0.12), 'Black', 0.003)
            s.box((x + wide / 2 - 0.06, y + side * 0.02, 0.655), (0.018, 0.012, 0.07), steel, 0.004)
        if side > 0:
            for x, wide in doors: louvers(s, (x - 0.03, y + side * 0.012, 0.52), 0.3, 0.22, 6, (0, side, 0), 'Black', iron, yellowDark)
    s.box((-0.775, -0.466, 0.72), (0.39, 0.008, 0.15), 'Paper', 0.002, spin('Y', -3))
    write(s, 'SHHH!', (-0.775, -0.4702, 0.72), 0.088, 'Black', (0, -1, 0), (-0.0523, 0, 0.9986), 0.5, 0.31, 0.19, 0.003, 0.14)
    mute(s, (-0.25, -0.466, 0.76), 0.085, lift=0.003)
    louvers(s, (-0.25, -0.466, 0.48), 0.3, 0.2, 6, (0, -1, 0), 'Black', iron, yellowDark)
    louvers(s, (-1.062, 0, 0.64), 0.62, 0.6, 13, (-1, 0, 0), 'Black', iron, graphiteDark)
    louvers(s, (1.062, 0, 0.5), 0.56, 0.32, 8, (1, 0, 0), 'Black', iron, graphiteDark)
    tri = [(-0.095, -0.07), (0.095, -0.07), (0, 0.095)]
    patch(s, tri, (1.06, 0.0, 0.84), 'Black', (1, 0, 0), lift=0.003)
    patch(s, [(x * 0.84, y * 0.84 - 0.002) for x, y in tri], (1.06, 0.0, 0.84), 'Hazard', (1, 0, 0), lift=0.006)
    patch(s, [(0.012, 0.05), (-0.026, -0.012), (-0.004, -0.008), (-0.012, -0.052), (0.026, 0.006), (0.004, 0.004)], (1.06, 0.0, 0.835), 'Black', (1, 0, 0), lift=0.009)
    s.box((0.68, -0.452, 0.655), (0.5, 0.03, 0.72), graphiteDark, 0.012)
    face, light, socket = cabinet(s, 0.68, -0.478, 0.655, 0.66, yellow)

    r, height, back = 0.185, 1.4, 0.08
    s.lathe([(0.13, 1.12, iron), (0.13, 1.15, iron), (0.1, 1.16, iron)], 18, at(-0.86, back, 0))
    for i in range(8):
        turn = spin('Z', i * 45)
        s.rivet(Vector((-0.86, back, 1.149)) + turn @ Vector((0.115, 0, 0)), (0, 0, 1), 0.012, steel, 6)
    s.tube(curve([(-0.86, back, 1.13), (-0.87, back, 1.24), (-0.855, back, 1.34), (-0.79, back, 1.39), (-0.68, back, height)], 4), 0.086, 14, 'Rust')
    for z in (1.19, 1.215): s.ring((-0.862, back, z), 0.088, 0.008, 'CopperWorn', 14, 5)
    pipe = along('X', (-0.77, back, height))
    silencer(s, pipe, 1.88, r, 6, 28)
    hoseclamp(s, along('X', (-0.725, back, height)), 0.1, 0.045, 205)
    for x in (-0.3, 0.62):
        s.box((x, back, 1.15), (0.12, 0.42, 0.05), iron, 0.012)
        for side in (-1, 1): s.beam((x, back + side * 0.17, 1.16), (x, back + side * 0.1, 1.25), 0.1, 0.05, iron, 0.01, (1, 0, 0))
        strap(s, (x, back, 0), 0.07, r * 1.06, 1.17, height, r * 1.085, 'AirlinerOrange')
        s.box((x, back - r * 1.1 - 0.012, height - 0.06), (0.09, 0.026, 0.1), steel, 0.006)
        s.box((x, back - r * 1.1 - 0.034, height - 0.045), (0.06, 0.02, 0.08), 'Black', 0.005, spin('X', 16))
        s.box((x + 0.004, back - r * 1.1 - 0.004, height - 0.19), (0.062, 0.006, 0.17), 'AirlinerOrange', 0.0, spin('X', 6))
    tape(s, along('X', (0.17, back, height)), r * 1.095, 0.16, 3)
    s.lathe([(0.0745, 0.0, 'Soot'), (0.1, 0.0, 'Soot'), (0.14, 0.0, 'MetalDark')], 20, along('X', (1.1112, back, height)), (False, False))
    for x in (-0.99, 0.99):
        for y in (-0.36, 0.36):
            s.box((x * 0.94, y, 1.13), (0.1, 0.07, 0.03), iron, 0.006)
            s.ring((x * 0.94, y, 1.165), 0.034, 0.011, bright, 12, 6, spin('X', 90))
    s.lathe([(0.055, 1.12, iron), (0.055, 1.14, iron), (0.045, 1.146, iron), (0.06, 1.15, 'HullRed'), (0.06, 1.18, 'HullRed'), (0.05, 1.19, 'HullRed'), (0, 1.191, 'HullRed')], 14, at(-0.55, -0.3, 0))
    s.box((0.86, -0.34, 1.145), (0.07, 0.07, 0.04), iron, 0.008)
    s.lathe([(0.016, 1.15, iron), (0.016, 1.22, iron)], 8, at(0.86, -0.34, 0))
    pane = flood(s, (0.86, -0.34, 1.275), 0.22, 0.13, 0.07)
    s.done('Corpo')
    needle(face, 0.084)
    bulb(light, 0.018)
    empty('Escape', (1.15, back, height))
    empty('Clarao', (pane[0], pane[1] - 0.08, pane[2]))
    empty('Tomada', socket)


models = {'gerador_silencioso': silencioso, 'gerador_industrial': industrial, 'gerador_industrial_silencioso': industrial_silencioso}


if __name__ == '__main__':
    chosen = [a for a in (sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []) if a in models] or list(models)
    for name in chosen:
        reset()
        models[name]()
        bpy.context.view_layer.update()
        export('DEFESAS/' + name)
        preview(os.path.join(root, 'shots', 'm_%s.png' % name), angles=(24, 118, 204, 298), size=760)
