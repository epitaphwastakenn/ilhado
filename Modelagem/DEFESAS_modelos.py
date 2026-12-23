import sys
from ilhado_blender import *
from DECOR_kit import *

olive, oliveDark, oliveLight = 'ClothOlive', 'OliveDark', 'OliveLight'
steel, steelDark, iron = 'MetalPlate', 'MetalPlateDark', 'MetalDark'


def at(x, y, z): return Matrix.Translation((x, y, z))


def along(axis, center):
    turn = {'X': spin('Y', 90), '-X': spin('Y', -90), 'Y': spin('X', -90), '-Y': spin('X', 90)}[axis]
    return Matrix.Translation(center) @ turn.to_4x4()


def bolt(s, center, normal, radius=0.011, color=steel): s.rivet(center, normal, radius, color, 6)


def feet_leg(s, angle, top, reach, wide, color, dark):
    out = Vector((math.cos(math.radians(angle)), math.sin(math.radians(angle)), 0))
    side = Vector((-out.y, out.x, 0))
    start = out * 0.07 + Vector((0, 0, top))
    knee = out * (reach * 0.55) + Vector((0, 0, top * 0.5))
    end = out * reach + Vector((0, 0, 0.045))
    s.beam(start, end, wide, wide * 0.8, color, 0.008, out)
    s.beam(knee - (knee - end) * 0.06, end, wide * 1.32, wide * 1.12, dark, 0.008, out)
    s.beam(out * 0.045 + Vector((0, 0, top * 0.36)), knee, 0.026, 0.026, iron, 0.005, side)
    foot = Matrix.Translation(out * (reach + 0.012)) @ spin('Z', angle).to_4x4()
    s.lathe([(0.066, 0.0, 'Rubber'), (0.07, 0.008, 'Rubber'), (0.066, 0.024, 'Rubber'), (0.044, 0.034, iron), (0.03, 0.066, iron)], 14, foot)
    return out


def sentinela():
    s = Shape()
    for angle in (-140, -40, 90): feet_leg(s, angle, 0.62, 0.46, 0.058, olive, oliveDark)
    s.lathe([(0.052, 0.2, iron), (0.058, 0.215, iron), (0.058, 0.25, iron), (0.04, 0.262, steelDark), (0.04, 0.52, steelDark), (0.098, 0.545, oliveDark), (0.108, 0.56, oliveDark), (0.108, 0.645, oliveDark), (0.098, 0.66, oliveDark), (0.13, 0.664, iron), (0.142, 0.676, iron), (0.142, 0.706, iron), (0.13, 0.716, iron)], 24)
    for i in range(6):
        turn = spin('Z', i * 60 + 30)
        bolt(s, turn @ Vector((0.108, 0, 0.602)), turn @ Vector((1, 0, 0)))
    s.box((0.0, 0.118, 0.44), (0.12, 0.1, 0.15), oliveDark, 0.012)
    s.box((0.0, 0.17, 0.445), (0.084, 0.012, 0.1), 'Black', 0.004)
    s.box((0.0, 0.06, 0.44), (0.05, 0.05, 0.09), iron, 0.005)
    for side in (-1, 1): s.lathe([(0.014, 0, steelDark), (0.014, 0.014, steelDark), (0.008, 0.015, 'Black'), (0.008, 0.012, 'Black'), (0, 0.012, 'Black')], 10, along('Y', (side * 0.021, 0.174, 0.462)), (True, False))
    s.tube(curve([(0.021, 0.19, 0.462), (0.03, 0.235, 0.42), (0.05, 0.25, 0.25), (0.1, 0.27, 0.06), (0.17, 0.3, 0.013), (0.26, 0.28, 0.013)], 5), 0.011, 8, 'Black')
    s.lathe([(0.016, 0, 'Hazard'), (0.016, 0.03, 'Hazard'), (0.011, 0.036, 'Black')], 10, along('Y', (0.021, 0.176, 0.462)))
    s.done('Tripe')

    g = Shape()
    g.lathe([(0.132, 0.718, steelDark), (0.146, 0.728, steelDark), (0.146, 0.752, oliveDark), (0.128, 0.768, olive), (0.05, 0.774, olive)], 28)
    g.box((0, 0, 0.782), (0.47, 0.13, 0.05), olive, 0.012, None, None, 3)
    for side in (-1, 1):
        x = side * 0.205
        g.panel([(-0.068, 0.77), (0.068, 0.77), (0.062, 0.98), (0.05, 1.1), (0.052, 1.14), (0.034, 1.172), (-0.034, 1.172), (-0.052, 1.14), (-0.05, 1.1), (-0.062, 0.98)], 0.036, Matrix((( 0, 0, 1, x - 0.018), (1, 0, 0, 0), (0, 1, 0, 0), (0, 0, 0, 1))), olive, 0.008)
        g.panel([(-0.03, 0.83), (0.03, 0.83), (0.026, 1.0), (-0.026, 1.0)], 0.042, Matrix(((0, 0, 1, x - 0.021), (1, 0, 0, 0), (0, 1, 0, 0), (0, 0, 0, 1))), oliveDark, 0.005)
        g.lathe([(0.05, -0.024, iron), (0.054, -0.018, iron), (0.054, 0.018, iron), (0.05, 0.024, iron)], 20, along('X', (x, 0, 1.12)))
        for y in (-0.046, 0.046): bolt(g, (x + side * 0.018, y, 0.8), (side, 0, 0))
    g.lathe([(0.058, 0.0, oliveDark), (0.062, 0.008, oliveDark), (0.062, 0.076, oliveDark), (0.05, 0.092, oliveDark), (0.022, 0.096, iron)], 20, along('-X', (-0.226, 0, 1.12)))
    for i in range(3): g.ring((-0.248 - i * 0.018, 0, 1.12), 0.0615, 0.0045, iron, 20, 5, spin('Y', 90))
    g.lathe([(0.03, 1.172, iron), (0.034, 1.178, iron), (0.034, 1.196, iron), (0.026, 1.2, iron)], 16, at(-0.205, 0, 0))
    g.box((-0.318, 0.01, 0.905), (0.15, 0.27, 0.19), oliveLight, 0.014, None, None, 3)
    g.box((-0.318, 0.01, 1.006), (0.158, 0.278, 0.024), olive, 0.008)
    g.box((-0.318, -0.13, 0.985), (0.05, 0.016, 0.05), iron, 0.005)
    g.box((-0.396, 0.01, 0.9), (0.006, 0.15, 0.04), 'Hazard', 0.002)
    g.box((-0.396, 0.01, 0.855), (0.006, 0.09, 0.016), 'Hazard', 0.002)
    g.box((-0.232, 0.01, 0.86), (0.05, 0.12, 0.05), iron, 0.006)
    g.tube(curve([(-0.33, 0.06, 1.02), (-0.33, 0.07, 1.06), (-0.31, 0.065, 1.1), (-0.27, 0.045, 1.115)], 5), 0.012, 8, 'Black')
    g.tube(curve([(0.2, 0.066, 0.8), (0.2, 0.09, 0.9), (0.215, 0.086, 1.03), (0.26, 0.05, 1.075)], 6), 0.009, 8, 'Black')
    g.done('Giro', pivot=(0, 0, 0.716))

    lamp = Shape()
    lamp.lathe([(0.026, 1.199, 'White'), (0.027, 1.214, 'White'), (0.022, 1.232, 'White'), (0.012, 1.243, 'White'), (0, 1.246, 'White')], 16, at(-0.205, 0, 0))
    lamp.done('Luz', pivot=(-0.205, 0, 1.2))

    e = Shape()
    e.lathe([(0.046, 0.0, iron), (0.05, 0.006, iron), (0.05, 0.03, iron)], 20, along('X', (0.224, 0, 1.12)))
    e.box((0.312, -0.012, 1.12), (0.12, 0.2, 0.12), oliveDark, 0.016, None, None, 3)
    e.box((0.312, -0.03, 1.188), (0.13, 0.22, 0.014), olive, 0.005)
    e.lathe([(0.045, 0.0, iron), (0.049, 0.006, iron), (0.049, 0.03, iron), (0.041, 0.034, iron), (0.036, 0.02, 'Black'), (0, 0.018, 'Black')], 22, along('-Y', (0.312, -0.106, 1.12)))
    for x, z in ((0.27, 1.076), (0.354, 1.076), (0.27, 1.164), (0.354, 1.164)): bolt(e, (x, -0.112, z), (0, -1, 0), 0.007)
    for i in range(4): e.box((0.373, 0.01 + i * 0.022, 1.12), (0.006, 0.009, 0.07), iron, 0.0)
    e.done('Olho', pivot=(0, 0, 1.12))
    lens = Shape()
    lens.lathe([(0.0345, 0.022, 'White'), (0.03, 0.03, 'White'), (0.018, 0.036, 'White'), (0, 0.038, 'White')], 18, along('-Y', (0.312, -0.106, 1.12)), (False, True))
    lens.done('Lente', pivot=(0, 0, 1.12))

    for name, side in (('GarraE', -1), ('GarraD', 1)):
        c = Shape()
        axis = 'X' if side > 0 else '-X'
        c.lathe([(0.038, 0.0, 'Rubber'), (0.043, 0.004, 'Rubber'), (0.043, 0.012, 'Rubber'), (0.043, 0.013, steelDark), (0.043, 0.026, steelDark), (0.024, 0.034, steelDark), (0.02, 0.036, steel), (0.02, 0.196, steel)], 20, along(axis, (0, 0, 1.12)))
        c.done(name, pivot=(0, 0, 1.12))
    empty('Tomada', (0, 0.18, 0.44))
    empty('Boca', (0, -0.3, 1.12))


def armadilha():
    s = Shape()
    for x in (-1, 1):
        for y, lean in ((-0.17, -0.05), (0.19, 0.06)):
            s.beam((x * 0.13, y, 0.36), (x * 0.2, y + lean, 0.014), 0.05, 0.05, 'WoodDark', 0.007, (0, 1, 0))
            s.box((x * 0.2, y + lean, 0.012), (0.078, 0.078, 0.024), iron, 0.005)
        s.beam((x * 0.172, -0.2, 0.15), (x * 0.172, 0.23, 0.15), 0.03, 0.044, 'WoodLight', 0.006)
    s.beam((-0.17, 0.21, 0.17), (0.17, 0.21, 0.17), 0.03, 0.044, 'WoodLight', 0.006, (0, 1, 0))
    s.box((0, 0.01, 0.372), (0.36, 0.52, 0.034), 'WoodLight', 0.008)
    s.box((0, 0.045, 0.468), (0.29, 0.4, 0.17), steelDark, 0.014, None, None, 3)
    s.box((0, 0.045, 0.56), (0.31, 0.42, 0.026), iron, 0.008)
    for x in (-1, 1):
        s.box((x * 0.151, 0.045, 0.47), (0.02, 0.36, 0.12), 'WoodDark', 0.005)
        for y in (-0.1, 0.19): bolt(s, (x * 0.16, y, 0.47), (x, 0, 0), 0.013)
    s.box((0, -0.162, 0.468), (0.27, 0.018, 0.15), 'Hazard', 0.006)
    for i in range(4):
        x = -0.096 + i * 0.064
        s.beam((x - 0.026, -0.1725, 0.41), (x + 0.026, -0.1725, 0.43), 0.02, 0.006, 'Black', 0.0, (0, 1, 0))
    s.box((0, -0.168, 0.487), (0.176, 0.026, 0.09), iron, 0.01)
    s.lathe([(0.03, 0.572, iron), (0.034, 0.578, iron), (0.034, 0.612, iron), (0.028, 0.618, iron)], 18, at(0, -0.06, 0))
    s.box((0, -0.06, 0.655), (0.1, 0.09, 0.078), iron, 0.012, None, None, 3)
    s.box((0, -0.075, 0.699), (0.11, 0.125, 0.012), steelDark, 0.004)
    s.lathe([(0.034, 0.0, steelDark), (0.036, 0.004, steelDark), (0.036, 0.018, steelDark), (0.03, 0.021, steelDark), (0.026, 0.01, 'Black'), (0, 0.009, 'Black')], 18, along('-Y', (0, -0.104, 0.655)))
    s.tube(curve([(0.046, -0.03, 0.65), (0.09, 0.0, 0.64), (0.105, 0.03, 0.6), (0.1, 0.05, 0.568)], 5), 0.008, 8, 'Black')
    s.box((0.163, 0.045, 0.565), (0.03, 0.36, 0.014), iron, 0.003)
    s.box((0.17, 0.045, 0.452), (0.022, 0.36, 0.014), iron, 0.003)
    s.done('Corpo')

    b = Shape()
    for x in (-0.034, 0.034):
        b.lathe([(0.03, 0.0, steelDark), (0.0305, 0.15, steelDark), (0.034, 0.152, steelDark), (0.034, 0.178, steelDark), (0.0305, 0.182, steelDark), (0.0235, 0.182, 'Black'), (0.0225, 0.06, 'Black'), (0, 0.06, 'Black')], 18, along('-Y', (x, -0.15, 0.487)), (True, False))
    b.box((0, -0.26, 0.487), (0.022, 0.13, 0.02), steelDark, 0.004)
    b.done('Canos', pivot=(0, -0.15, 0.487))

    for i in range(6):
        c = Shape()
        y = -0.105 + i * 0.06
        c.lathe([(0.0225, 0.0, 'Brass'), (0.0245, 0.003, 'Brass'), (0.0245, 0.009, 'Brass'), (0.021, 0.011, 'Brass'), (0.021, 0.032, 'Brass'), (0.021, 0.0325, 'HullRed'), (0.021, 0.096, 'HullRed'), (0.017, 0.1, 'HullRed'), (0, 0.1, 'HullRed')], 14, at(0.187, y, 0.4595))
        c.done('Cartucho%d' % i, pivot=(0.187, y, 0.4595))
    lens = Shape()
    lens.lathe([(0.0245, 0.012, 'White'), (0.021, 0.019, 'White'), (0.012, 0.024, 'White'), (0, 0.025, 'White')], 16, along('-Y', (0, -0.104, 0.655)), (False, True))
    lens.done('Lente', pivot=(0, -0.104, 0.655))
    empty('Boca', (0, -0.345, 0.487))


def gerador():
    red, redDark = 'HullRed', 'TimberRedDark'
    s = Shape()
    half, deep, tall = 0.42, 0.27, 0.62
    for y in (-deep, deep):
        frame = [Vector((x, y, z)) for x, z in rounded(half * 2, tall - 0.07, 0.09, 4)]
        for p in frame: p.z += 0.07 + (tall - 0.07) / 2
        s.tube(frame, 0.02, 10, red, True)
    for x in (-half + 0.02, half - 0.02):
        for z in (0.09, tall - 0.02): s.beam((x * 0.96, -deep, z), (x * 0.96, deep, z), 0.034, 0.034, red, 0.012, (0, 0, 1), None, 3)
        for y in (-deep + 0.03, deep - 0.03): s.lathe([(0.036, 0.0, 'Rubber'), (0.04, 0.008, 'Rubber'), (0.036, 0.05, 'Rubber'), (0.024, 0.056, iron), (0.024, 0.08, iron)], 14, at(x * 0.86, y, 0))
    s.box((0, 0, 0.098), (0.74, 0.5, 0.022), iron, 0.006)
    s.cushion((0, 0, 0.66), (0.66, 0.44, 0.17), red, 0.055, 0.008, None, 8)
    s.box((0, 0, 0.592), (0.6, 0.4, 0.03), iron, 0.008)
    s.lathe([(0.05, 0.735, steelDark), (0.055, 0.742, steelDark), (0.055, 0.766, 'Black'), (0.047, 0.776, 'Black'), (0, 0.777, 'Black')], 18, at(-0.16, 0.03, 0))
    for i in range(8):
        turn = spin('Z', i * 45)
        s.box(Vector((-0.16, 0.03, 0.755)) + turn @ Vector((0.055, 0, 0)), (0.008, 0.012, 0.018), 'Black', 0.002, turn)
    s.box((0.17, -0.273, 0.4), (0.33, 0.045, 0.25), steelDark, 0.01, None, None, 3)
    s.box((0.17, -0.298, 0.4), (0.3, 0.008, 0.22), 'Black', 0.003)
    s.beam((0.17, -0.245, 0.29), (0.17, -0.245, 0.1), 0.05, 0.03, iron, 0.004, (0, 1, 0))
    s.lathe([(0.052, 0.0, steel), (0.056, 0.004, steel), (0.056, 0.012, steel), (0.048, 0.014, steel), (0.046, 0.007, 'PlasterCream'), (0, 0.007, 'PlasterCream')], 22, along('-Y', (0.1, -0.302, 0.44)), (True, False))
    for i, color in ((-2, 'HullRed'), (-1, 'HullRed'), (0, 'Black'), (1, 'Black'), (2, 'PaintGreen')):
        turn = spin('Y', i * 36)
        s.box(Vector((0.1, -0.3102, 0.44)) + turn @ Vector((0, 0, 0.036)), (0.006, 0.003, 0.012), color, 0.0, turn)
    for x in (0.215, 0.275):
        s.box((x, -0.304, 0.35), (0.046, 0.01, 0.046), 'PlasterCream', 0.006)
        for dx in (-0.009, 0.009): s.box((x + dx, -0.3095, 0.352), (0.005, 0.003, 0.016), 'Black', 0.0)
    s.box((0.09, -0.304, 0.335), (0.08, 0.01, 0.03), 'Hazard', 0.004)
    s.box((0.245, -0.304, 0.452), (0.05, 0.012, 0.05), iron, 0.006)
    s.lathe([(0.075, -0.06, iron), (0.075, 0.0, iron), (0.12, 0.001, steelDark), (0.13, 0.012, steelDark), (0.13, 0.15, steelDark), (0.12, 0.165, steelDark), (0.07, 0.175, iron)], 24, along('X', (0.13, 0.03, 0.34)))
    for i in range(5): s.ring((0.155 + i * 0.026, 0.03, 0.34), 0.13, 0.0055, iron, 24, 5, spin('Y', 90))
    s.box((-0.08, 0.03, 0.2), (0.34, 0.24, 0.19), steel, 0.02, None, None, 3)
    s.box((-0.08, 0.03, 0.113), (0.42, 0.3, 0.036), iron, 0.006)
    for i in range(6): s.box((-0.1, 0.06, 0.312 + i * 0.026), (0.2, 0.19, 0.013), steel, 0.004)
    s.box((-0.1, 0.06, 0.38), (0.13, 0.13, 0.19), steelDark, 0.01)
    s.box((-0.1, 0.06, 0.478), (0.17, 0.16, 0.034), steelDark, 0.01)
    s.lathe([(0.014, 0.49, 'PlasterCream'), (0.014, 0.515, 'PlasterCream'), (0.02, 0.518, 'Black'), (0.018, 0.54, 'Black'), (0, 0.541, 'Black')], 10, at(-0.1, 0.06, 0))
    s.tube(curve([(-0.1, 0.075, 0.535), (-0.05, 0.14, 0.53), (0.02, 0.16, 0.42), (0.03, 0.12, 0.29)], 6), 0.007, 6, 'Black')
    s.lathe([(0.13, 0.0, redDark), (0.142, 0.01, redDark), (0.142, 0.05, redDark), (0.125, 0.066, red), (0.05, 0.072, red), (0.05, 0.08, iron), (0.036, 0.086, iron)], 26, along('-X', (-0.255, 0.03, 0.27)))
    for i in range(10):
        turn = spin('X', i * 36)
        s.box(Vector((-0.3235, 0.03, 0.27)) + turn @ Vector((0, 0, 0.086)), (0.006, 0.012, 0.044), 'Black', 0.002, turn)
    s.box((-0.31, -0.115, 0.36), (0.026, 0.085, 0.026), 'Black', 0.008)
    s.tube([(-0.315, -0.075, 0.36), (-0.32, -0.02, 0.33)], 0.005, 6, 'Rope')
    s.lathe([(0.062, 0.0, 'Rust'), (0.075, 0.012, 'Rust'), (0.075, 0.2, 'Rust'), (0.062, 0.214, 'Rust')], 18, along('X', (-0.24, 0.215, 0.43)), (True, True), 0.0, 0.8)
    for i in range(4): s.box((-0.19 + i * 0.045, 0.271, 0.43), (0.014, 0.016, 0.08), iron, 0.003)
    s.tube(curve([(-0.03, 0.2, 0.43), (0.01, 0.21, 0.44), (0.0, 0.17, 0.42), (-0.04, 0.12, 0.4)], 5), 0.02, 10, iron)
    s.tube(curve([(-0.22, 0.24, 0.45), (-0.27, 0.27, 0.46), (-0.3, 0.31, 0.5), (-0.305, 0.325, 0.55)], 5), 0.018, 10, iron)
    s.box((-0.32, -0.02, 0.47), (0.08, 0.2, 0.12), 'Black', 0.014, None, None, 3)
    for i in range(4): s.box((-0.362, -0.08 + i * 0.04, 0.47), (0.006, 0.014, 0.08), iron, 0.002)
    s.box((-0.25, -0.02, 0.44), (0.09, 0.05, 0.05), iron, 0.008)
    for x in (-0.29, 0.29): s.beam((x, -0.27, 0.602), (x, 0.27, 0.602), 0.034, 0.024, iron, 0.003, (0, 0, 1))
    s.box((-0.41, 0, 0.35), (0.018, 0.54, 0.022), red, 0.006)
    s.box((0.41, 0, 0.35), (0.018, 0.54, 0.022), red, 0.006)
    s.beam((0.408, 0.03, 0.34), (0.3, 0.03, 0.34), 0.06, 0.05, iron, 0.006)
    s.box((0.245, -0.18, 0.755), (0.05, 0.05, 0.035), iron, 0.008)
    s.lathe([(0.012, 0.77, iron), (0.012, 0.83, iron)], 10, at(0.245, -0.18, 0))
    s.box((0.245, -0.18, 0.876), (0.15, 0.06, 0.1), iron, 0.012, None, None, 3)
    s.box((0.245, -0.213, 0.876), (0.126, 0.01, 0.076), 'Black', 0.003)
    s.done('Corpo')

    n = Shape()
    n.box((0, 0, 0.016), (0.005, 0.0035, 0.042), 'HullRed', 0.0)
    n.lathe([(0.008, 0.0, 'Black'), (0.007, 0.005, 'Black'), (0, 0.006, 'Black')], 10, along('-Y', (0, 0.001, 0)))
    needle = n.done('Ponteiro')
    needle.location = (0.1, -0.3125, 0.44)
    bpy.context.view_layer.update()
    k = Shape()
    k.lathe([(0.013, 0.0, 'White'), (0.012, 0.008, 'White'), (0.007, 0.013, 'White'), (0, 0.014, 'White')], 12, along('-Y', (0.245, -0.309, 0.452)))
    k.done('Luz', pivot=(0.245, -0.309, 0.452))
    v = Shape()
    v.box((0.245, -0.2185, 0.876), (0.118, 0.006, 0.068), 'White', 0.002)
    v.done('Vidro', pivot=(0.245, -0.2185, 0.876))
    empty('Escape', (-0.305, 0.33, 0.57))
    empty('Clarao', (0.245, -0.3, 0.876))
    empty('Tomada', (0.245, -0.32, 0.35))


def helix(radius, squash, turns, start, end, height, steps, phase=0.0):
    points = []
    total = int(turns * steps)
    for i in range(total + 1):
        t = i / total
        angle = math.tau * turns * t + phase
        points.append((start + (end - start) * t, math.cos(angle) * radius, height + math.sin(angle) * radius * squash))
    return points


def spikes(s, points, every, size, seed):
    points = [Vector(p) for p in points]
    for i in range(every // 2, len(points) - 1, every):
        middle, ahead = points[i], (points[i + 1] - points[i - 1]).normalized()
        side = ahead.orthogonal().normalized()
        turn = Matrix.Rotation(noise(seed + i * 3.7) * math.tau, 3, ahead)
        for k in range(2):
            way = Matrix.Rotation(k * math.radians(97), 3, ahead) @ (turn @ side)
            lean = ahead * (0.35 if k else -0.35)
            tip, tail = middle + (way + lean).normalized() * size, middle - (way + lean).normalized() * size
            s.tube([tail, middle, tip], [0.0014, 0.0085, 0.0014], 4, steel, caps=False)
        s.tube([middle - ahead * 0.014, middle + ahead * 0.014], 0.0145, 5, steel)


def arame():
    p = Shape()
    for x in (-0.98, 0.98):
        for side in (-1, 1):
            foot, top = Vector((x + side * 0.032, side * 0.43, -0.12)), Vector((x - side * 0.0 + side * 0.032, -side * 0.36, 0.93))
            p.beam(foot, top, 0.07, 0.07, 'WoodDark' if side < 0 else 'WoodLight', 0.01, (1, 0, 0), None, 2)
            tip = top + (top - foot).normalized() * 0.05
            p.beam(top - (top - foot).normalized() * 0.01, tip, 0.05, 0.05, 'LogEnd', 0.01, (1, 0, 0), (1.3, 1.3))
        middle = Vector((x, 0.018, 0.475))
        for k in range(3): p.ring(middle + Vector((-0.024 + k * 0.024, 0, 0)), 0.071, 0.011, 'Rope', 14, 6, spin('Y', 90))
    p.beam((-1.04, 0.02, 0.44), (1.04, 0.02, 0.44), 0.045, 0.045, 'WoodLight', 0.008)
    p.done('Estacas')
    w = Shape()
    coil = helix(0.36, 0.98, 10, -1.5, 1.5, 0.42, 16, -math.pi / 2)
    w.tube(coil, 0.0095, 4, steelDark)
    spikes(w, coil, 4, 0.05, 3)
    for y, z, seed in ((-0.332, 0.875, 5), (0.332, 0.875, 9)):
        line = [Vector((-1.5 + i * 0.125, y + 0.006 * math.sin(i * 0.9), z - 0.022 * math.sin(math.pi * ((i * 0.125 + 0.52) % 1.96) / 1.96))) for i in range(25)]
        w.tube(line, 0.0085, 4, steel)
        spikes(w, line, 2, 0.048, seed)
    w.done('Rolo')


def arame_muro():
    p = Shape()
    for x in (-1.0, 0.0, 1.0):
        p.box((x, 0, 0.008), (0.13, 0.22, 0.016), iron, 0.004)
        for y in (-0.08, 0.08): bolt(p, (x + 0.042, y, 0.016), (0, 0, 1), 0.012)
        for y in (-0.08, 0.08): bolt(p, (x - 0.042, y, 0.016), (0, 0, 1), 0.012)
        p.beam((x, 0, 0.006), (x, 0, 0.17), 0.05, 0.05, steelDark, 0.007, (0, 1, 0))
        for side in (-1, 1):
            p.beam((x, side * 0.0, 0.14), (x, side * 0.27, 0.47), 0.04, 0.032, steelDark, 0.006, (1, 0, 0))
            p.box((x, side * 0.262, 0.462), (0.05, 0.03, 0.05), iron, 0.006, spin('X', side * -39))
    p.done('Suportes')
    w = Shape()
    coil = helix(0.25, 0.95, 10, -1.5, 1.5, 0.43, 14, -math.pi / 2)
    w.tube(coil, 0.0095, 4, steelDark)
    spikes(w, coil, 4, 0.046, 21)
    for side in (-1, 1):
        for reach, seed in ((0.6, 30), (1.0, 40)):
            y, z = side * 0.27 * reach, 0.14 + 0.33 * reach + 0.018
            line = [Vector((-1.5 + i * 0.125, y, z - 0.012 * abs(math.sin(math.pi * i / 8)))) for i in range(25)]
            w.tube(line, 0.0085, 4, steel)
            spikes(w, line, 3, 0.044, seed + side)
    w.done('Rolo')


models = {'sentinela': sentinela, 'armadilha_escopeta': armadilha, 'gerador': gerador, 'arame_farpado': arame, 'arame_farpado_muro': arame_muro}


if __name__ == '__main__':
    chosen = [a for a in (sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []) if a in models] or list(models)
    for name in chosen:
        reset()
        models[name]()
        bpy.context.view_layer.update()
        export('DEFESAS/' + name)
        preview('shots/m_%s.png' % name, size=560)
