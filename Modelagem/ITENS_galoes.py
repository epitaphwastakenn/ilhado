import sys
from ITENS_kit import *

red, redDark, redLight = 'ClothRed', 'TimberRed', 'CrabRed'
yellow, yellowDark = 'DrillPaint', 'DrillPaintDark'
fluid = 'ScorpionAmber'


def shell(s, outline, levels, color, sharpness=0.0):
    piece = bmesh.new()
    rings = []
    for height, grow_x, grow_y, _ in levels: rings.append([piece.verts.new((x * grow_x, y * grow_y, height)) for x, y in outline])
    count = len(outline)
    for k in range(len(rings) - 1):
        for i in range(count):
            j = (i + 1) % count
            piece.faces.new((rings[k][i], rings[k][j], rings[k + 1][j], rings[k + 1][i])).material_index = s.slot(levels[k + 1][3] or color)
    piece.faces.new(list(reversed(rings[0]))).material_index = s.slot(levels[0][3] or color)
    piece.faces.new(rings[-1]).material_index = s.slot(levels[-1][3] or color)
    s.take(piece, Matrix.Identity(4))


def window(s, x, y, low, high, wide, side, frame, ticks=6, color=fluid, inward=1):
    middle, tall = (low + high) / 2, high - low
    s.box((x, y + side * 0.0005, middle), (wide, 0.004, tall), color, 0.0)
    for k in (-1, 1): s.box((x + k * (wide / 2 + 0.006), y + side * 0.003, middle), (0.012, 0.016, tall + 0.024), frame, 0.003)
    for k in (-1, 1): s.box((x, y + side * 0.003, middle + k * (tall / 2 + 0.006)), (wide, 0.016, 0.012), frame, 0.003)
    for i in range(ticks):
        long = i in (0, ticks - 1) or i % 2 == 0
        reach = 0.026 if long else 0.016
        s.box((x + inward * (wide / 2 + 0.016 + reach / 2), y - side * 0.006, low + tall * i / (ticks - 1)), (reach, 0.0125, 0.006), 'White', 0.0)


def galao():
    s = Lean()
    w, d = 0.36, 0.2
    outline = rounded(w, d, 0.052, 4)
    shell(s, outline, [(0.0, 0.93, 0.9, redDark), (0.012, 0.99, 0.98, redDark), (0.03, 1.0, 1.0, redDark), (0.034, 0.985, 0.975, red), (0.206, 0.985, 0.975, red), (0.211, 1.012, 1.02, redDark), (0.229, 1.012, 1.02, redDark), (0.234, 0.985, 0.975, red), (0.376, 0.985, 0.975, red), (0.404, 0.94, 0.9, red), (0.424, 0.82, 0.7, red)], red)
    for side in (-1, 1):
        y = side * d * 0.4875
        cx = -0.036
        for lower, upper in ((0.055, 0.186), (0.254, 0.36)):
            for a, b in ((-1, 1), (1, -1)):
                s.beam((cx + a * 0.088, y, lower), (cx + b * 0.088, y, upper), 0.024, 0.014, redDark, 0.005, (0, 1, 0))
        s.box((cx, y + side * 0.006, 0.22), (0.144, 0.014, 0.108), 'ClothYellow', 0.006)
        write(s, '30L', (cx, y + side * 0.013, 0.22), 0.053, 'Black', (0, side, 0), lift=0.0026, wide=0.58, gap=0.28, weight=0.2)
        window(s, 0.12, y + side * 0.0055, 0.075, 0.345, 0.026, side, iron, 6, fluid, -1)
    for x in (-1, 1):
        s.box((x * 0.158, 0, 0.015), (0.05, 0.18, 0.03), 'Rubber', 0.008)
    for y in (-0.052, 0, 0.052): s.tube(curve([(-0.128, y, 0.404), (-0.118, y, 0.462), (-0.085, y, 0.484), (0.018, y, 0.484), (0.05, y, 0.462), (0.06, y, 0.41)], 2), 0.0105, 7, redDark)
    s.box((-0.034, 0, 0.485), (0.09, 0.136, 0.03), 'Rubber', 0.011, None, None, 2)
    for i in range(3): s.box((-0.062 + i * 0.028, 0, 0.5005), (0.009, 0.128, 0.004), 'Black', 0.0)
    neck = Matrix.Translation((0.112, 0, 0.394)) @ spin('Y', 34).to_4x4()
    s.lathe([(0.042, 0.0, steelDark), (0.042, 0.02, steelDark), (0.036, 0.024, steelDark), (0.036, 0.046, steelDark), (0.046, 0.048, 'Black'), (0.049, 0.054, 'Black'), (0.049, 0.074, 'Black'), (0.043, 0.081, 'Black'), (0.016, 0.081, 'Black'), (0.014, 0.088, 'ClothYellow'), (0, 0.088, 'ClothYellow')], 18, neck)
    for i in range(9):
        turn = neck @ Matrix.Rotation(math.tau * i / 9, 4, 'Z')
        s.box(turn @ Vector((0.0485, 0, 0.0635)), (0.007, 0.012, 0.018), 'Rubber', 0.002, turn.to_3x3())
    s.beam(neck @ Vector((-0.05, 0, 0.066)), neck @ Vector((-0.052, 0, 0.0)), 0.016, 0.01, steel, 0.003, (0, 1, 0))
    s.lathe([(0.013, 0.0, steelDark), (0.013, 0.012, steelDark), (0.009, 0.018, 'ClothYellow'), (0, 0.018, 'ClothYellow')], 10, at(-0.146, 0, 0.402) @ spin('Y', -30).to_4x4())
    s.tube(curve([neck @ Vector((-0.02, 0.046, 0.066)), (0.082, 0.062, 0.44), (0.064, 0.03, 0.43), (0.058, 0.012, 0.424)], 3), 0.0035, 4, bright)
    s.done('Galao', 38)


def industrial():
    s = Lean()
    w, d = 0.5, 0.36
    outline = rounded(w, d, 0.15, 6)
    base = 0.05
    levels = [(base, 0.9, 0.87, yellowDark), (base + 0.012, 0.97, 0.96, yellowDark), (base + 0.024, 1.0, 1.0, yellowDark)]
    for height in (0.29, 0.53): levels += [(height - 0.022, 1.0, 1.0, yellow), (height - 0.012, 1.035, 1.05, yellow), (height + 0.012, 1.035, 1.05, yellow), (height + 0.022, 1.0, 1.0, yellow)]
    levels += [(0.73, 1.0, 1.0, yellow), (0.742, 0.975, 0.965, yellowDark), (0.752, 0.9, 0.86, yellowDark)]
    shell(s, outline, levels, yellow)
    lip = [(x * 1.012, y * 1.016) for x, y in outline]
    for height, thick in ((base + 0.012, 0.0125), (0.738, 0.0125)): s.tube([(x, y, height) for x, y in lip], thick, 6, iron, True)
    for x in (-1, 1):
        s.beam((x * 0.14, -0.155, 0.026), (x * 0.14, 0.155, 0.026), 0.066, 0.052, 'Rubber', 0.012)
        frame = curve([(x * 0.262, 0, 0.11), (x * 0.322, 0, 0.16), (x * 0.33, 0, 0.24), (x * 0.33, 0, 0.56), (x * 0.322, 0, 0.64), (x * 0.262, 0, 0.69)], 3)
        s.tube(frame, 0.0155, 8, iron)
        s.tube([(x * 0.33, 0, 0.27 + i * 0.02) for i in range(14)], [0.0225 if i % 2 else 0.0245 for i in range(14)], 8, 'Rubber')
        for z in (0.112, 0.688): s.box((x * 0.2515, 0, z), (0.02, 0.09, 0.066), iron, 0.006)
        for z in (0.112, 0.688):
            for y in (-0.03, 0.03): s.rivet((x * 0.2615, y, z), (x, 0, 0), 0.0085, steel, 6)
    for side in (-1, 1):
        y = side * d * 0.5
        cx = side * 0.034
        s.box((cx, y + side * 0.002, 0.41), (0.2, 0.014, 0.144), 'Black', 0.006)
        s.box((cx, y + side * 0.0045, 0.41), (0.184, 0.014, 0.128), 'Hazard', 0.005)
        write(s, '120L', (cx, y + side * 0.0115, 0.41), 0.061, 'Black', (0, side, 0), lift=0.0026, wide=0.5, gap=0.22, weight=0.19)
        window(s, side * -0.118, y + side * 0.007, 0.1, 0.69, 0.034, side, iron, 9, 'HullRed', side)
        hazard(s, (cx - 0.09, y, 0.182), (cx + 0.09, y, 0.182), 0.06, 8, (0, side, 0), lift=0.002)
        kite = [(0, 0.062), (0.062, 0), (0, -0.062), (-0.062, 0)]
        patch(s, kite, (cx, y, 0.632), 'White', (0, side, 0), lift=0.002)
        patch(s, [(a * 0.9, b * 0.9) for a, b in kite], (cx, y, 0.632), 'HullRed', (0, side, 0), lift=0.0034)
        flame = [(-0.016, -0.027), (0.016, -0.027), (0.026, -0.011), (0.021, 0.008), (0.011, 0.0), (0.006, 0.034), (-0.012, 0.014), (-0.016, 0.0), (-0.024, 0.006), (-0.026, -0.012)]
        patch(s, flame, (cx, y, 0.632), 'White', (0, side, 0), lift=0.0048)
    for y in (-0.075, 0.075):
        s.tube(curve([(-0.13, y, 0.745), (-0.13, y, 0.81), (-0.1, y, 0.85), (0.02, y, 0.85), (0.05, y, 0.81), (0.05, y, 0.745)], 3), 0.0125, 8, iron)
        for x in (-0.13, 0.05): s.lathe([(0.026, 0.744, iron), (0.026, 0.758, iron), (0.016, 0.764, iron)], 10, at(x, y, 0))
    s.tube([(-0.04, -0.085 + i * 0.0142, 0.852) for i in range(13)], [0.0225 if i % 2 else 0.0195 for i in range(13)], 8, 'Rubber')
    cap = at(0.142, 0.012, 0.744)
    s.lathe([(0.062, 0.0, iron), (0.062, 0.012, iron), (0.05, 0.018, steelDark), (0.05, 0.034, steelDark), (0.062, 0.036, 'HullRed'), (0.066, 0.043, 'HullRed'), (0.066, 0.064, 'HullRed'), (0.058, 0.073, 'HullRed'), (0, 0.075, 'HullRed')], 20, cap)
    s.box((0.142, 0.012, 0.826), (0.1, 0.022, 0.024), 'HullRed', 0.006)
    for i in range(10):
        turn = cap @ Matrix.Rotation(math.tau * i / 10, 4, 'Z')
        s.box(turn @ Vector((0.065, 0, 0.0535)), (0.008, 0.014, 0.019), 'TimberRedDark', 0.002, turn.to_3x3())
    s.tube(curve([(-0.19, 0.04, 0.75), (-0.19, 0.05, 0.795), (-0.215, 0.07, 0.82), (-0.262, 0.105, 0.79), (-0.272, 0.13, 0.7), (-0.268, 0.14, 0.52), (-0.256, 0.145, 0.42), (-0.236, 0.16, 0.36)], 3), 0.0135, 7, 'Rubber')
    s.lathe([(0.026, 0.744, steelDark), (0.026, 0.758, steelDark), (0.019, 0.764, steelDark), (0.019, 0.784, 'Brass'), (0.016, 0.79, 'Brass')], 10, at(-0.19, 0.04, 0))
    s.box((-0.247, 0.15, 0.42), (0.03, 0.05, 0.05), iron, 0.006)
    s.lathe([(0.02, 0.0, 'Brass'), (0.02, 0.03, 'Brass'), (0.0155, 0.034, 'HullRed'), (0.0155, 0.11, 'HullRed'), (0.0105, 0.12, bright), (0.0105, 0.19, bright), (0.006, 0.19, 'Black'), (0, 0.186, 'Black')], 12, Matrix.Translation((-0.238, 0.156, 0.385)) @ spin('X', 180).to_4x4())
    s.beam((-0.262, 0.168, 0.36), (-0.268, 0.172, 0.28), 0.012, 0.008, iron, 0.002, (0, 1, 0))
    s.done('GalaoIndustrial', 38)


models = {'galao': galao, 'galao_industrial': industrial}


if __name__ == '__main__':
    chosen = [a for a in (sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []) if a in models] or list(models)
    for name in chosen:
        reset()
        models[name]()
        bpy.context.view_layer.update()
        export('VEIC/' + name)
        preview(os.path.join(root, 'shots', 'm_%s.png' % name), angles=(24, 118, 204, 298), size=640)
