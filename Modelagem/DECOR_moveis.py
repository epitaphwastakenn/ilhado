import sys
from ilhado_blender import *
from DECOR_kit import *

main, deep, pale = 'LabTeal', 'AirlinerTeal', 'PlasterMint'
wood, dark, light, bark = 'WoodLight', 'WoodDark', 'PlankLight', 'BarkDark'


def planks(s, center, size, count, tones, along='x', bevel=0.007, gap=0.003):
    cx, cy, cz = center
    length, width, thick = size
    each = width / count
    for i in range(count):
        offset = -width / 2 + (i + 0.5) * each
        lift = (noise(i * 3.3 + width) - 0.5) * 0.002
        spot = (cx, cy + offset, cz + lift) if along == 'x' else (cx + offset, cy, cz + lift)
        shape = (length, each - gap, thick) if along == 'x' else (each - gap, length, thick)
        s.box(spot, shape, tones[i % len(tones)], bevel)


def knob(s, center, normal, radius, color='Brass', back='BrassDark'):
    s.lathe([(radius * 1.15, 0.0, back), (radius * 1.15, radius * 0.18, back), (radius * 0.45, radius * 0.3, color), (radius * 0.42, radius * 0.75, color), (radius * 0.95, radius * 1.05, color), (radius, radius * 1.4, color), (radius * 0.7, radius * 1.75, color), (0, radius * 1.85, color)], 10, facing(center, normal), (False, False))


def pull(s, center, width, color='Brass', back='BrassDark', vertical=False, out=0.026, thick=0.0068):
    x, y, z = center
    h = width / 2
    if vertical: points = [(x, y, z - h), (x, y - out, z - h + 0.012), (x, y - out - 0.004, z), (x, y - out, z + h - 0.012), (x, y, z + h)]
    else: points = [(x - h, y, z), (x - h + 0.012, y - out, z), (x, y - out - 0.004, z), (x + h - 0.012, y - out, z), (x + h, y, z)]
    s.tube(curve(points, 3), thick, 6, color)
    for end in (points[0], points[-1]): s.rivet((end[0], y + 0.001, end[2]), (0, -1, 0), thick * 1.9, back)


def framed(s, center, width, height, thick, frame, field, stile=0.055, bevel=0.005):
    x, y, z = center
    for side in (-1, 1): s.box((x + side * (width / 2 - stile / 2), y, z), (stile, thick, height), frame, bevel)
    for side in (-1, 1): s.box((x, y, z + side * (height / 2 - stile / 2)), (width - stile * 2 + 0.002, thick * 0.94, stile), frame, bevel)
    s.box((x, y + thick * 0.18, z), (width - stile * 1.7, thick * 0.55, height - stile * 1.7), field, 0.004)
    s.box((x, y - thick * 0.06, z), (width - stile * 3.2, thick * 0.5, height - stile * 3.2), field, 0.01)


def book(s, x, y, z, wide, tall, deepness, color, band, lean=0.0):
    turn = spin('Y', lean)
    origin = Vector((x, y, z))
    s.box(origin + turn @ Vector((0, 0, tall / 2)), (wide, deepness, tall), color, 0.004, turn, None, 1)
    s.box(origin + turn @ Vector((0, 0.006, tall / 2)), (wide * 0.72, deepness - 0.004, tall + 0.002 - 0.008), 'Paper', 0.0, turn)
    if band:
        for at in (0.2, 0.8): s.box(origin + turn @ Vector((0, 0, tall * at)), (wide + 0.0016, deepness + 0.0016, tall * 0.045), band, 0.0, turn)


bindings = ['ClothRed', 'ClothNavy', 'ClothGreen', 'Leather', 'Velvet', 'PlasterOchre', 'AirlinerTeal', 'ClothBrown', 'Denim', 'RoofTile']


def shelf_books(s, left, right, y, z, room, seed, deepness=0.17):
    x = left
    i = 0
    while True:
        wide = 0.026 + noise(seed + i * 1.7) * 0.026
        tall = room * (0.66 + noise(seed + i * 2.9 + 5) * 0.24)
        if x + wide > right: break
        color = bindings[int(noise(seed + i * 4.1 + 9) * len(bindings)) % len(bindings)]
        band = 'Brass' if noise(seed + i * 5.3) > 0.55 else 'PlasterCream' if noise(seed + i * 5.3) > 0.3 else None
        book(s, x + wide / 2, y + noise(seed + i) * 0.012, z, wide - 0.002, tall, deepness, color, band)
        x += wide
        i += 1
    return x


def cup(s, x, y, z, radius, height, color, inner='PlasterWhite', side=1):
    s.lathe([(radius * 0.7, 0, color), (radius * 0.95, height * 0.25, color), (radius, height, color), (radius * 0.84, height, inner), (radius * 0.78, height * 0.3, inner), (0, height * 0.24, inner)], 12, Matrix.Translation((x, y, z)), (True, False))
    s.tube(curve([(x + side * radius * 0.94, y, z + height * 0.8), (x + side * radius * 1.6, y, z + height * 0.7), (x + side * radius * 1.55, y, z + height * 0.38), (x + side * radius * 0.9, y, z + height * 0.26)], 3), radius * 0.14, 5, color)


def plate(s, x, y, z, radius, color, rim):
    s.lathe([(radius * 0.5, 0, color), (radius * 0.98, radius * 0.14, rim), (radius, radius * 0.18, rim), (radius * 0.9, radius * 0.18, rim), (radius * 0.6, radius * 0.08, color), (0, radius * 0.07, color)], 14, Matrix.Translation((x, y, z)), (True, False))


def standing_plate(s, x, y, z, radius, color, rim):
    turn = spin('X', 80)
    place = Matrix.Translation((x, y, z + radius * 0.98)) @ turn.to_4x4()
    s.lathe([(radius * 0.5, 0, color), (radius * 0.98, radius * 0.12, rim), (radius, radius * 0.16, rim), (radius * 0.88, radius * 0.17, rim), (radius * 0.62, radius * 0.09, color), (0, radius * 0.08, color)], 16, place, (True, False))


def mesa_madeira():
    s = Shape()
    planks(s, (0, 0, 0.737), (1.42, 0.88, 0.046), 5, [wood, light, wood, 'LogLight', wood])
    for side in (-1, 1): s.box((side * 0.757, 0, 0.737), (0.092, 0.9, 0.05), dark, 0.009)
    for side in (-1, 1):
        s.box((0, side * 0.375, 0.655), (1.3, 0.032, 0.115), dark, 0.006)
        s.box((side * 0.665, 0, 0.655), (0.032, 0.72, 0.115), dark, 0.006)
    for x in (-1, 1):
        for y in (-1, 1):
            s.box((x * 0.672, y * 0.372, 0.357), (0.088, 0.088, 0.712), wood, 0.011, None, (0.62, 0.62))
            s.box((x * 0.672, y * 0.372, 0.645), (0.1, 0.1, 0.13), dark, 0.011)
            for face in ((0, y), (x, 0)): s.rivet((x * 0.672 + face[0] * 0.0495, y * 0.372 + face[1] * 0.0495, 0.65), (face[0], face[1], 0), 0.0115, 'Brass')
    s.beam((-0.655, 0, 0.17), (0.655, 0, 0.17), 0.05, 0.075, dark, 0.008)
    for x in (-1, 1): s.beam((x * 0.66, -0.34, 0.17), (x * 0.66, 0.34, 0.17), 0.05, 0.062, dark, 0.008)
    s.done('Corpo')


def mesa_redonda():
    s = Shape()
    piece = 12
    for i in range(6):
        y0, y1 = -0.575 + i * 0.1917, -0.575 + (i + 1) * 0.1917 - 0.004
        outline = []
        for k in range(7):
            y = y0 + (y1 - y0) * k / 6
            outline.append((math.sqrt(max(0.0006, 0.576 ** 2 - y * y)), y))
        for k in range(7):
            y = y1 + (y0 - y1) * k / 6
            outline.append((-math.sqrt(max(0.0006, 0.576 ** 2 - y * y)), y))
        s.panel(outline, 0.036, Matrix.Translation((0, 0, 0.722)), [wood, light, 'LogLight', wood, light, wood][i], 0.005)
    s.ring((0, 0, 0.738), 0.579, 0.021, dark, 32, 8)
    s.lathe([(0.3, 0.7, dark), (0.34, 0.708, dark), (0.34, 0.724, dark)], 20)
    s.lathe([(0.086, 0.13, dark), (0.1, 0.16, dark), (0.1, 0.19, dark), (0.066, 0.215, wood), (0.052, 0.3, wood), (0.07, 0.4, wood), (0.084, 0.47, wood), (0.078, 0.53, wood), (0.056, 0.57, wood), (0.056, 0.59, dark), (0.08, 0.604, dark), (0.08, 0.624, dark), (0.062, 0.64, wood), (0.12, 0.69, wood), (0.2, 0.71, dark)], 16)
    for i in range(4):
        turn = spin('Z', 45 + i * 90)
        points = [turn @ Vector(p) for p in ((0.05, 0, 0.235), (0.15, 0, 0.225), (0.27, 0, 0.12), (0.36, 0, 0.05), (0.43, 0, 0.032))]
        path = curve(points, 4)
        s.tube(path, [0.042 - 0.014 * k / (len(path) - 1) for k in range(len(path))], 8, wood, False, 1.35, True, (0, 0, 1))
        s.blob(turn @ Vector((0.435, 0, 0.03)), (0.044, 0.036, 0.029), dark, i, 0.0, 2, turn)
    s.lathe([(0.0, 0.09, dark), (0.03, 0.1, dark), (0.05, 0.13, dark)], 12, None, (False, False))
    s.done('Corpo')


def mesa_centro():
    s = Shape()
    planks(s, (0, 0, 0.402), (1.08, 0.56, 0.038), 4, [light, wood, 'LogLight', wood], 'x', 0.007)
    for side in (-1, 1): s.box((side * 0.555, 0, 0.402), (0.05, 0.572, 0.042), dark, 0.009)
    for side in (-1, 1): s.box((0, side * 0.225, 0.35), (0.96, 0.026, 0.07), dark, 0.006)
    for side in (-1, 1): s.box((side * 0.47, 0, 0.35), (0.026, 0.44, 0.07), dark, 0.006)
    for x in (-1, 1):
        for y in (-1, 1): s.beam((x * 0.512, y * 0.262, 0.0), (x * 0.472, y * 0.226, 0.385), 0.052, 0.052, wood, 0.01, (0, 1, 0), (0.62, 0.62))
    planks(s, (0, 0, 0.142), (0.94, 0.4, 0.022), 4, [wood, light, wood, light], 'x', 0.005)
    for x in (-1, 1): s.beam((x * 0.486, -0.258, 0.126), (x * 0.486, 0.258, 0.126), 0.044, 0.03, dark, 0.005)
    for i, (w, d, h, c, a) in enumerate(((0.25, 0.18, 0.03, 'Velvet', 8), (0.23, 0.17, 0.026, 'PlasterOchre', -6), (0.2, 0.15, 0.03, 'ClothNavy', 14))):
        z = 0.154 + (0, 0.0297, 0.0555)[i]
        turn = spin('Z', a)
        s.box((-0.23, 0.0, z + h / 2), (w, d, h), c, 0.004, turn, None, 1)
        s.box(Vector((-0.23, 0.0, z + h / 2)) + turn @ Vector((0.004, 0, 0)), (w - 0.002, d + 0.0015, h * 0.7), 'Paper', 0.0, turn)
    s.lathe([(0.05, 0.154, 'BrassDark'), (0.075, 0.162, 'Brass'), (0.115, 0.2, 'Brass'), (0.12, 0.206, 'Brass'), (0.108, 0.206, 'BrassDark'), (0.066, 0.172, 'BrassDark'), (0, 0.168, 'BrassDark')], 16, Matrix.Translation((0.24, 0, 0)), (True, False))
    for i, (x, y) in enumerate(((0.2, 0.02), (0.27, -0.035), (0.265, 0.045))): s.blob((x, y, 0.206), (0.034, 0.034, 0.032), ('HullRed', 'LeafMid', 'PlasterOchre')[i], i, 0.02, 2)
    s.done('Corpo')


def escrivaninha():
    s = Shape()
    planks(s, (0, 0, 0.748), (1.32, 0.64, 0.04), 4, [wood, light, wood, 'LogLight'], 'x', 0.008)
    s.box((0, 0, 0.718), (1.28, 0.6, 0.024), dark, 0.005)
    s.box((0.4, 0.0, 0.425), (0.44, 0.56, 0.565), dark, 0.01)
    for i, (z, h) in enumerate(((0.62, 0.15), (0.44, 0.17), (0.245, 0.18))):
        s.box((0.4, -0.284, z), (0.396, 0.026, h), wood, 0.007)
        s.box((0.4, -0.2965, z), (0.33, 0.012, h - 0.06), light, 0.005)
        pull(s, (0.4, -0.302, z), 0.11)
    s.box((0.4, 0.0, 0.127), (0.46, 0.58, 0.035), wood, 0.008)
    for x in (0.205, 0.595):
        for y in (-0.25, 0.25): s.lathe([(0.018, 0.0, 'BrassDark'), (0.022, 0.03, 'Brass'), (0.024, 0.034, dark), (0.034, 0.112, dark)], 10, Matrix.Translation((x, y, 0)))
    for y in (-1, 1):
        s.beam((-0.6, y * 0.26, 0.0), (-0.575, y * 0.255, 0.71), 0.055, 0.055, wood, 0.01, (0, 1, 0), (0.6, 0.6))
        s.box((-0.2, y * 0.255, 0.672), (0.76, 0.028, 0.075), wood, 0.006)
    s.box((-0.572, 0, 0.672), (0.028, 0.48, 0.075), wood, 0.006)
    s.beam((-0.59, -0.255, 0.2), (-0.59, 0.255, 0.2), 0.03, 0.04, dark, 0.006)
    s.box((-0.2, -0.272, 0.672), (0.42, 0.02, 0.055), light, 0.006)
    knob(s, (-0.2, -0.281, 0.672), (0, -1, 0), 0.014)
    s.box((-0.12, -0.06, 0.7695), (0.56, 0.34, 0.005), 'Velvet', 0.002, None, None, 1)
    s.box((-0.12, -0.07, 0.7735), (0.21, 0.29, 0.003), 'Paper', 0.0, spin('Z', 5))
    s.box((-0.07, -0.06, 0.7755), (0.21, 0.29, 0.003), 'Paper', 0.0, spin('Z', -9))
    s.lathe([(0.034, 0.768, 'Leather'), (0.036, 0.858, 'Leather'), (0.031, 0.858, 'BarkDark'), (0.029, 0.782, 'BarkDark'), (0, 0.78, 'BarkDark')], 12, Matrix.Translation((0.26, 0.17, 0)), (True, False))
    for i, c in enumerate(('ClothRed', 'PlasterOchre', 'ClothNavy')):
        lean = spin('Z', i * 130) @ Vector((0.018, 0, 0))
        s.tube([Vector((0.26, 0.17, 0.781)) + lean * 0.3, Vector((0.26, 0.17, 0.91 + i * 0.008)) + lean], 0.0042, 6, c)
    for i, (w, h, c) in enumerate(((0.2, 0.034, 'ClothGreen'), (0.185, 0.03, 'Leather'))):
        z = 0.768 + (0, 0.0338)[i]
        s.box((0.47, 0.13, z + h / 2), (w, 0.145, h), c, 0.004, spin('Z', (6, -8)[i]), None, 1)
        s.box((0.473, 0.13, z + h / 2), (w - 0.003, 0.1465, h * 0.68), 'Paper', 0.0, spin('Z', (6, -8)[i]))
    s.done('Corpo')


def chair_legs(s, w, back, seat, tone, foot):
    for x in (-1, 1): s.beam((x * (w + 0.018), -back - 0.012, 0.0), (x * w, -back, seat), 0.044, 0.044, tone, 0.008, (0, 1, 0), (foot, foot))


def cadeira_madeira():
    s, f = Shape(), Shape()
    chair_legs(s, 0.185, 0.185, 0.425, wood, 0.66)
    for x in (-1, 1):
        path = curve([(x * 0.19, 0.225, 0.0), (x * 0.185, 0.188, 0.22), (x * 0.182, 0.185, 0.44), (x * 0.18, 0.2, 0.64), (x * 0.176, 0.24, 0.93)], 3)
        s.tube(path, [0.019 + 0.008 * math.sin(math.pi * k / (len(path) - 1)) for k in range(len(path))], 8, wood, False, 1.0, True, (0, 1, 0))
        s.blob((x * 0.176, 0.241, 0.938), (0.024, 0.024, 0.018), dark, 1, 0.0, 2)
        s.beam((x * 0.196, -0.187, 0.2), (x * 0.186, 0.19, 0.2), 0.022, 0.028, dark, 0.005)
    s.beam((-0.19, 0.0, 0.2), (0.19, 0.0, 0.2), 0.022, 0.026, dark, 0.005)
    s.box((0, 0, 0.408), (0.4, 0.4, 0.05), dark, 0.008)
    s.panel([(-0.222, -0.225), (0.222, -0.225), (0.205, 0.205), (-0.205, 0.205)], 0.028, Matrix.Translation((0, 0, 0.432)), wood, 0.009)
    def slat(z, high, bow, color, wide=0.345, lean=0.0):
        rows = 9
        points = [Vector((-wide / 2 + wide * k / (rows - 1), 0.2 + (z - 0.64) * 0.145 + bow * math.sin(math.pi * k / (rows - 1)), z)) for k in range(rows)]
        piece = bmesh.new()
        rings = []
        for p in points: rings.append([piece.verts.new(p + Vector((0, dy, dz))) for dy, dz in ((-0.009, -high / 2 + 0.006), (-0.004, -high / 2), (0.006, -high / 2), (0.01, -high / 2 + 0.006), (0.01, high / 2 - 0.008), (0.005, high / 2), (-0.004, high / 2), (-0.009, high / 2 - 0.008))])
        for a, b in zip(rings, rings[1:]):
            for k in range(8): piece.faces.new((a[k], a[(k + 1) % 8], b[(k + 1) % 8], b[k]))
        piece.faces.new(list(reversed(rings[0])))
        piece.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(piece, faces=list(piece.faces))
        s.take(piece, Matrix.Identity(4), color)
    slat(0.885, 0.085, 0.024, wood)
    slat(0.76, 0.052, 0.022, light)
    slat(0.655, 0.052, 0.02, light)
    f.cushion((0, -0.008, 0.474), (0.39, 0.38, 0.05), main, 0.026, 0.012, None, 6, deep)
    for x in (-1, 1):
        for y in (-1, 1): f.rivet((x * 0.1, y * 0.095 - 0.008, 0.5005), (0, 0, 1), 0.011, deep)
    s.done('Corpo')
    f.done('Tecido')
    empty('Assento', (0, 0.0, 0.49))


def banco_madeira():
    s = Shape()
    planks(s, (0, 0, 0.437), (1.42, 0.36, 0.044), 2, [wood, light], 'x', 0.01)
    for x in (-1, 1):
        s.box((x * 0.56, 0, 0.404), (0.08, 0.33, 0.03), dark, 0.007)
        for y in (-1, 1): s.beam((x * 0.6, y * 0.165, 0.0), (x * 0.55, y * 0.1, 0.4), 0.06, 0.052, dark, 0.01, (0, 1, 0), (0.7, 0.7))
        s.beam((x * 0.578, -0.13, 0.17), (x * 0.578, 0.13, 0.17), 0.03, 0.04, wood, 0.006)
        for y in (-0.09, 0.09): s.rivet((x * 0.56, y, 0.459), (0, 0, 1), 0.012, 'BrassDark')
    s.beam((-0.578, 0, 0.17), (0.578, 0, 0.17), 0.034, 0.05, wood, 0.007)
    s.done('Corpo')
    empty('Assento', (0.36, 0, 0.462))
    empty('Assento2', (-0.36, 0, 0.462))


def banqueta():
    s, f = Shape(), Shape()
    s.lathe([(0.15, 0.415, dark), (0.178, 0.425, dark), (0.182, 0.45, wood), (0.17, 0.462, wood)], 18)
    for i in range(3):
        turn = spin('Z', 90 + i * 120)
        top, low = turn @ Vector((0.105, 0, 0.43)), turn @ Vector((0.2, 0, 0.0))
        s.beam(low, top, 0.042, 0.042, wood, 0.008, (0, 0, 1), (0.66, 0.66))
    for i in range(3):
        a, b = [spin('Z', 90 + k * 120) @ Vector((0.162, 0, 0.175)) for k in (i, i + 1)]
        s.beam(a, b, 0.02, 0.026, dark, 0.005)
    f.lathe([(0.172, 0.455, deep), (0.187, 0.468, main), (0.189, 0.487, main), (0.168, 0.505, main), (0.11, 0.514, main), (0.018, 0.508, main), (0, 0.507, main)], 20, None, (True, False))
    f.ring((0, 0, 0.463), 0.183, 0.0068, deep, 22, 5)
    f.rivet((0, 0, 0.5065), (0, 0, 1), 0.0145, deep)
    for i in range(10):
        a = math.tau * i / 10
        s.rivet((math.cos(a) * 0.1775, math.sin(a) * 0.1775, 0.44), (math.cos(a), math.sin(a), 0), 0.0075, 'Brass')
    s.done('Corpo')
    f.done('Tecido')
    empty('Assento', (0, 0, 0.5))


def buttoned(f, center, turn, wide, high, columns, rows, color):
    from mathutils.bvhtree import BVHTree
    tree = BVHTree.FromBMesh(f.bm)
    front = turn @ Vector((0, -1, 0))
    for r in range(rows):
        for c in range(columns + (0 if r % 2 == 0 else -1)):
            x = (c - (columns - 1) / 2 + (0 if r % 2 == 0 else 0.5)) * wide / columns
            z = (r - (rows - 1) / 2) * high / rows
            spot = Vector(center) + turn @ Vector((x, 0, z))
            hit = tree.ray_cast(spot + front * 0.2, -front)[0]
            f.rivet((hit or spot) - front * 0.0015, front, 0.013, color)


def rolled_arm(f, x, side, front, rear, low, high, wide):
    outline = []
    r = wide * 0.62
    outline += [(-wide * 0.42, low), (wide * 0.42, low), (wide * 0.42, high - r * 1.4)]
    for k in range(9):
        a = math.radians(-35 + 250 * k / 8)
        outline.append((math.cos(a) * r, high - r + math.sin(a) * r))
    outline.append((-wide * 0.42, high - r * 1.4))
    place = Matrix.Translation((x, rear, 0)) @ Matrix(((1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))
    f.panel(outline, rear - front, place, main, 0.018, 3)
    f.lathe([(r * 0.62, 0, deep), (r * 0.62, 0.008, deep), (r * 0.5, 0.012, main), (r * 0.16, 0.012, main), (r * 0.12, 0.018, deep), (0, 0.02, deep)], 14, facing((x, front - 0.0005, high - r), (0, -1, 0)), (False, False))


def poltrona():
    s, f = Shape(), Shape()
    for x in (-1, 1):
        s.lathe([(0.017, 0.0, 'BrassDark'), (0.021, 0.035, 'Brass'), (0.024, 0.04, dark), (0.036, 0.15, dark)], 10, Matrix.Translation((x * 0.34, -0.3, 0)))
        s.beam((x * 0.33, 0.36, 0.0), (x * 0.32, 0.3, 0.17), 0.05, 0.05, dark, 0.009, (0, 1, 0), (0.6, 0.6))
    s.box((0, 0.0, 0.15), (0.8, 0.7, 0.045), dark, 0.01)
    f.box((0, 0.01, 0.235), (0.76, 0.7, 0.15), deep, 0.03, None, None, 3)
    f.cushion((0, -0.045, 0.362), (0.56, 0.62, 0.15), main, 0.06, 0.022, None, 8, deep, 0.012)
    lean = spin('X', -11)
    f.cushion((0, 0.305, 0.66), (0.72, 0.17, 0.72), main, 0.075, 0.018, lean, 8)
    f.cushion((0, 0.2, 0.672), (0.54, 0.13, 0.52), main, 0.055, 0.022, lean, 8)
    buttoned(f, (0, 0.122, 0.715), lean, 0.44, 0.3, 3, 3, deep)
    for x in (-1, 1): rolled_arm(f, x * 0.345, x, -0.36, 0.3, 0.17, 0.64, 0.15)
    f.cushion((0.13, 0.09, 0.553), (0.31, 0.29, 0.1), pale, 0.045, 0.024, spin('X', -24) @ spin('Y', 12) @ spin('X', 90), 6, deep)
    s.done('Corpo')
    f.done('Tecido')
    empty('Assento', (0, -0.09, 0.45))


def sofa():
    s, f = Shape(), Shape()
    for x in (-0.86, 0, 0.86):
        s.lathe([(0.017, 0.0, 'BrassDark'), (0.021, 0.035, 'Brass'), (0.024, 0.04, dark), (0.036, 0.15, dark)], 10, Matrix.Translation((x, -0.31, 0)))
        s.beam((x * 0.99, 0.37, 0.0), (x * 0.98, 0.31, 0.17), 0.05, 0.05, dark, 0.009, (0, 1, 0), (0.6, 0.6))
    s.box((0, 0.0, 0.15), (1.86, 0.72, 0.045), dark, 0.01)
    f.box((0, 0.01, 0.235), (1.82, 0.72, 0.15), deep, 0.03, None, None, 3)
    lean = spin('X', -11)
    for x in (-1, 1):
        f.cushion((x * 0.4, -0.045, 0.36), (0.79, 0.64, 0.15), main, 0.06, 0.022, None, 8, deep, 0.012)
        f.cushion((x * 0.4, 0.2, 0.63), (0.785, 0.15, 0.49), main, 0.065, 0.026, lean, 8, None)
        buttoned(f, (x * 0.4, 0.113, 0.67), lean, 0.62, 0.22, 3, 2, deep)
    f.cushion((0, 0.31, 0.585), (1.78, 0.16, 0.6), main, 0.072, 0.012, lean, 10)
    for x in (-1, 1): rolled_arm(f, x * 0.875, x, -0.37, 0.31, 0.17, 0.62, 0.16)
    f.cushion((0.62, 0.075, 0.547), (0.34, 0.32, 0.11), pale, 0.05, 0.026, spin('Z', -10) @ spin('X', -24) @ spin('Y', -12) @ spin('X', 90), 6, deep)
    f.cushion((-0.66, 0.07, 0.547), (0.34, 0.32, 0.11), 'PlasterCream', 0.05, 0.026, spin('Z', 12) @ spin('X', -22) @ spin('Y', 10) @ spin('X', 90), 6, 'BrassDark')
    s.done('Corpo')
    f.done('Tecido')
    empty('Assento', (0.4, -0.09, 0.447))
    empty('Assento2', (-0.4, -0.09, 0.447))


exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'DECOR_moveis2.py'), encoding='utf8').read())
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'DECOR_moveis3.py'), encoding='utf8').read())

models = {f.__name__: f for f in (mesa_madeira, mesa_redonda, mesa_centro, escrivaninha, cadeira_madeira, banco_madeira, banqueta, poltrona, sofa) + storage_models + wall_models}
folder = {'abajur': 'LUZ/', 'luminaria_pe': 'LUZ/', 'lustre': 'LUZ/'}
asked = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
def pose_open(amount):
    for obj in bpy.context.scene.objects:
        if obj.name.startswith('PortaE'): obj.rotation_euler = (0, 0, math.radians(-105 * amount))
        if obj.name.startswith('PortaD'): obj.rotation_euler = (0, 0, math.radians(105 * amount))
        if obj.name.startswith('Gaveta'): obj.location.y -= 0.24 * amount


for key, build in models.items():
    if asked and key not in asked: continue
    reset()
    build()
    export(folder.get(key, 'DECOR/') + key)
    for material in bpy.data.materials: material.use_backface_culling = True
    names = [o.name for o in bpy.context.scene.objects]
    looks = [('', ('Apagado', 'Aberta', 'Conteudo', 'Tela1', 'Tela2', 'Tela3'))]
    if any(n.startswith(('Porta', 'Gaveta')) for n in names): looks.append(('_aberto', ()))
    if 'Aberta' in names: looks.append(('_aberto', ('Fechada',)))
    if 'Apagado' in names: looks.append(('_aberto', ('Vidro', 'Brilho')))
    for i in (1, 2, 3):
        if 'Tela%d' % i in names: looks.append(('_tela%d' % i, tuple('Tela%d' % k for k in range(4) if k != i)))
    for label, hidden in looks:
        for obj in bpy.context.scene.objects: obj.hide_render = obj.name in hidden
        shown = [o for o in bpy.context.scene.objects if not o.hide_render]
        if label == '_aberto' and 'Apagado' not in names: pose_open(1)
        bpy.context.view_layer.update()
        preview(os.path.join(root, 'shots/modelos/' + key + label + '.png'), angles=(28, 208) if not label else (28,), size=520, objects=shown, pitch=16)
