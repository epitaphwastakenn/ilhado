from ilhado_blender import *
from DECOR_kit import *

steel, steelDark, iron = 'MetalPlate', 'MetalPlateDark', 'MetalDark'
bright = 'SteelGrayLight'

letters = {
    '0': [[(0.2, 0), (0.8, 0), (1, 0.16), (1, 0.84), (0.8, 1), (0.2, 1), (0, 0.84), (0, 0.16), (0.2, 0)]],
    '1': [[(0.18, 0.78), (0.52, 1), (0.52, 0)], [(0.18, 0), (0.86, 0)]],
    '2': [[(0, 0.82), (0.2, 1), (0.8, 1), (1, 0.84), (1, 0.62), (0, 0.12), (0, 0), (1, 0)]],
    '3': [[(0, 0.86), (0.2, 1), (0.8, 1), (1, 0.84), (1, 0.64), (0.78, 0.52), (0.4, 0.52)], [(0.78, 0.52), (1, 0.38), (1, 0.16), (0.8, 0), (0.2, 0), (0, 0.14)]],
    '4': [[(0.76, 0), (0.76, 1), (0, 0.3), (1, 0.3)]],
    'L': [[(0, 1), (0, 0), (0.9, 0)]],
    'S': [[(1, 0.84), (0.8, 1), (0.2, 1), (0, 0.84), (0, 0.64), (0.2, 0.52), (0.8, 0.48), (1, 0.36), (1, 0.16), (0.8, 0), (0.2, 0), (0, 0.16)]],
    'H': [[(0, 0), (0, 1)], [(1, 0), (1, 1)], [(0, 0.5), (1, 0.5)]],
    'V': [[(0, 1), (0.5, 0), (1, 1)]],
    'W': [[(0, 1), (0.24, 0), (0.5, 0.7), (0.76, 0), (1, 1)]],
    'K': [[(0, 0), (0, 1)], [(1, 1), (0, 0.46)], [(0.3, 0.6), (1, 0)]],
    '!': [[(0.5, 1), (0.5, 0.34)], [(0.5, 0.12), (0.5, 0)]]
}


class Lean(Shape):
    def box(self, center, size, color, bevel=0.01, turn=None, taper=None, segments=1): super().box(center, size, color, bevel, turn, taper, segments)

    def beam(self, start, end, wide, deep, color, bevel=0.006, up=(0, 0, 1), taper=None, segments=1): super().beam(start, end, wide, deep, color, bevel, up, taper, segments)


def at(x, y, z): return Matrix.Translation((x, y, z))


def along(axis, center):
    turn = {'X': spin('Y', 90), '-X': spin('Y', -90), 'Y': spin('X', -90), '-Y': spin('X', 90), 'Z': spin('Z', 0)}[axis]
    return Matrix.Translation(center) @ turn.to_4x4()


def stroke(piece, points, half, place, lift):
    points = [Vector((x, y)) for x, y in points]
    closed = (points[0] - points[-1]).length < 1e-5
    if closed: points = points[:-1]
    count = len(points)
    sides = []
    for i in range(count):
        before = points[i - 1] if closed or i > 0 else None
        after = points[(i + 1) % count] if closed or i < count - 1 else None
        a = (points[i] - before).normalized() if before is not None else (after - points[i]).normalized()
        b = (after - points[i]).normalized() if after is not None else a
        mean = (a + b).normalized() if (a + b).length > 1e-4 else a
        normal = Vector((-mean.y, mean.x))
        stretch = min(1.6, 1 / max(0.3, normal.dot(Vector((-a.y, a.x)))))
        sides.append((points[i] + normal * half * stretch, points[i] - normal * half * stretch))
    for i in range(count if closed else count - 1):
        (l0, r0), (l1, r1) = sides[i], sides[(i + 1) % count]
        corners = [piece.verts.new(place @ Vector((p.x, p.y, lift))) for p in (r0, r1, l1, l0)]
        piece.faces.new(corners)


def write(s, word, center, height, color, facing=(0, -1, 0), up=(0, 0, 1), wide=0.62, gap=0.3, weight=0.17, lift=0.0015, slant=0.0):
    normal, top = Vector(facing).normalized(), Vector(up).normalized()
    right = top.cross(normal).normalized()
    frame = Matrix((right, top, normal)).transposed().to_4x4()
    piece = bmesh.new()
    step = height * (wide + gap)
    start = -(len(word) * step - height * gap) / 2
    for i, letter in enumerate(word):
        for line in letters.get(letter, []):
            stroke(piece, [(start + i * step + x * height * wide + (y - 0.5) * height * slant, (y - 0.5) * height) for x, y in line], height * weight / 2, Matrix.Identity(4), lift)
    piece.normal_update()
    s.take(piece, Matrix.Translation(center) @ frame, color)


def patch(s, outline, center, color, facing=(0, -1, 0), up=(0, 0, 1), lift=0.001):
    normal, top = Vector(facing).normalized(), Vector(up).normalized()
    right = top.cross(normal).normalized()
    frame = Matrix((right, top, normal)).transposed().to_4x4()
    if sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(outline, outline[1:] + outline[:1])) < 0: outline = outline[::-1]
    piece = bmesh.new()
    piece.faces.new([piece.verts.new((x, y, lift)) for x, y in outline])
    piece.normal_update()
    s.take(piece, Matrix.Translation(center) @ frame, color)


def disc(radius, sides=20): return [(math.cos(math.tau * i / sides) * radius, math.sin(math.tau * i / sides) * radius) for i in range(sides)]


def mute(s, center, radius, facing=(0, -1, 0), up=(0, 0, 1), lift=0.0012):
    patch(s, disc(radius * 1.12, 24), center, 'White', facing, up, lift * 0.5)
    patch(s, disc(radius, 24), center, 'HullRed', facing, up, lift)
    patch(s, disc(radius * 0.8, 24), center, 'White', facing, up, lift * 2)
    k = radius * 0.8
    patch(s, [(-0.62 * k, -0.2 * k), (-0.34 * k, -0.2 * k), (0.02 * k, -0.5 * k), (0.02 * k, 0.5 * k), (-0.34 * k, 0.2 * k), (-0.62 * k, 0.2 * k)], center, 'Black', facing, up, lift * 3)
    normal, top = Vector(facing).normalized(), Vector(up).normalized()
    right = top.cross(normal).normalized()
    frame = Matrix((right, top, normal)).transposed().to_4x4()
    piece = bmesh.new()
    for reach in (0.24, 0.46): stroke(piece, [(math.cos(math.radians(a)) * reach * k + 0.04 * k, math.sin(math.radians(a)) * reach * k) for a in range(-50, 51, 20)], 0.055 * k, Matrix.Identity(4), lift * 3)
    piece.normal_update()
    s.take(piece, Matrix.Translation(center) @ frame, 'Black')
    slash = bmesh.new()
    stroke(slash, [(-0.66 * radius, 0.66 * radius), (0.66 * radius, -0.66 * radius)], 0.095 * radius, Matrix.Identity(4), lift * 4)
    slash.normal_update()
    s.take(slash, Matrix.Translation(center) @ frame, 'HullRed')


def silencer(s, place, length, radius, ribs=6, sides=24):
    k = length / 174.0
    r = radius
    skin, groove, rubber = iron, 'Black', 'Rubber'
    s.lathe([(r * 0.5, 0, steel), (r * 0.72, 0, steel), (r * 0.84, 3 * k, steel), (r * 0.84, 17 * k, steel), (r * 0.76, 19 * k, groove), (r * 0.76, 22 * k, groove), (r, 25 * k, skin), (r, 148 * k, skin), (r * 0.93, 149 * k, groove), (r * 0.93, 152 * k, groove), (r, 153 * k, skin), (r, 170 * k, skin), (r * 0.8, 174 * k, steel), (r * 0.4, 174 * k, steel), (r * 0.33, 171 * k, groove), (r * 0.33, 158 * k, groove), (0, 158 * k, groove)], sides, place, (True, False))
    for i in range(ribs):
        z = (40 + i * 17.2) * k
        s.lathe([(r * 0.98, z, rubber), (r * 1.075, z + 0.8 * k, rubber), (r * 1.075, z + 9.2 * k, rubber), (r * 0.98, z + 10 * k, rubber)], sides, place, (False, False))
    for i in range(12):
        turn = Matrix.Rotation(math.tau * i / 12, 4, 'Z')
        spot = place @ turn @ Vector((r * 0.845, 0, 10 * k))
        s.box(spot, (r * 0.03, r * 0.1, 11 * k), steelDark, 0.0, (place @ turn).to_3x3())


def hoseclamp(s, place, radius, wide, screw=0.0):
    s.lathe([(radius, -wide / 2, bright), (radius * 1.05, -wide / 2, bright), (radius * 1.05, wide / 2, bright), (radius, wide / 2, bright)], 24, place, (False, False))
    turn = place @ Matrix.Rotation(math.radians(screw), 4, 'Z')
    basis = turn.to_3x3()
    s.box(turn @ Vector((radius * 1.12, 0, 0)), (radius * 0.2, radius * 0.5, wide * 1.35), steel, radius * 0.03, basis)
    s.lathe([(radius * 0.11, 0, steelDark), (radius * 0.11, radius * 0.16, steelDark)], 6, turn @ Matrix.Translation((radius * 1.13, -radius * 0.25, 0)) @ spin('X', 90).to_4x4())
    s.box(turn @ Vector((radius * 1.13, -radius * 0.415, 0)), (radius * 0.18, radius * 0.012, radius * 0.035), 'Black', 0.0, basis)


def tape(s, place, radius, wide, seed=1, color='StoneDust', edge='Concrete'):
    for i, (shift, grow, tilt) in enumerate(((0.0, 1.0, 1.5), (wide * 0.14, 1.018, -2.5), (-wide * 0.16, 1.034, 1.2))):
        ring = place @ Matrix.Translation((0, 0, shift)) @ spin('X', tilt).to_4x4() @ spin('Y', tilt * 0.6).to_4x4()
        half = wide * (0.5 - i * 0.07)
        s.lathe([(radius * grow * 0.9, -half, edge), (radius * grow, -half, color), (radius * grow, half, color), (radius * grow * 0.9, half, edge)], 18, ring, (False, False), noise(seed + i))
    frame = place @ Matrix.Rotation(math.radians(200 + seed * 40), 4, 'Z')
    s.box(frame @ Vector((radius * 1.075, radius * 0.24, wide * 0.1)), (radius * 0.02, radius * 0.62, wide * 0.6), color, 0.0, (frame.to_3x3() @ spin('Z', -14)))


def strap(s, center, wide, half, base, top, radius, color, axis='X'):
    points = []
    for i in range(13):
        angle = math.radians(180 - i * 15)
        points.append((math.cos(angle) * radius, top + math.sin(angle) * radius))
    points = [(-half, base)] + points + [(half, base)]
    outer = [Vector((0, y, z)) for y, z in points]
    piece = bmesh.new()
    rows = []
    for i, point in enumerate(outer):
        before, after = outer[max(0, i - 1)], outer[min(len(outer) - 1, i + 1)]
        tangent = (after - before).normalized()
        normal = Vector((0, -tangent.z, tangent.y))
        if normal.dot(point - Vector((0, 0, (base + top) / 2))) < 0: normal = -normal
        rows.append([piece.verts.new(point + normal * depth + Vector((side * wide / 2, 0, 0))) for side, depth in ((-1, 0.0), (-1, 0.006), (1, 0.006), (1, 0.0))])
    for low, high in zip(rows, rows[1:]):
        for k in range(3): piece.faces.new((low[k], low[k + 1], high[k + 1], high[k]))
    bmesh.ops.recalc_face_normals(piece, faces=list(piece.faces))
    s.take(piece, Matrix.Translation(center), color)


def louvers(s, center, wide, tall, count, facing, color='Black', blade=iron, frame=None):
    normal = Vector(facing).normalized()
    up = Vector((0, 0, 1))
    right = up.cross(normal).normalized()
    turn = Matrix((right, up, normal)).transposed()
    middle = Vector(center)
    s.box(middle, (wide, tall, 0.012), color, 0.0, turn)
    if frame:
        for side in (-1, 1):
            s.box(middle + right * side * (wide / 2 + 0.008) + normal * 0.006, (0.022, tall + 0.036, 0.022), frame, 0.004, turn)
            s.box(middle + up * side * (tall / 2 + 0.008) + normal * 0.006, (wide, 0.022, 0.022), frame, 0.004, turn)
    for i in range(count):
        height = (i + 0.5) / count * tall - tall / 2
        s.box(middle + up * height + normal * 0.012, (wide - 0.006, tall / count * 0.62, 0.005), blade, 0.0, turn @ spin('X', -34))


def hazard(s, start, end, tall, count, facing, colors=('Hazard', 'Black'), lift=0.0012, lean=0.6):
    a, b = Vector(start), Vector(end)
    normal = Vector(facing).normalized()
    right = (b - a).normalized()
    up = normal.cross(right).normalized()
    if up.z < -0.1: up = -up
    length = (b - a).length
    step = length / count
    for i in range(count):
        x0, x1 = i * step, (i + 1) * step
        shift = tall * lean
        outline = [(x0, 0), (x1, 0), (min(length, x1 + shift), tall), (min(length, x0 + shift), tall)]
        if i == 0: outline = [(0, 0), (x1, 0), (x1 + shift, tall), (0, tall)]
        piece = bmesh.new()
        piece.faces.new([piece.verts.new(a + right * x + up * (y - tall / 2) + normal * lift) for x, y in outline])
        piece.normal_update()
        for face in piece.faces:
            if face.normal.dot(normal) < 0: face.normal_flip()
        s.take(piece, Matrix.Identity(4), colors[i % 2])


def dial(s, center, radius, marks=((-2, 'HullRed'), (-1, 'HullRed'), (0, 'Black'), (1, 'Black'), (2, 'PaintGreen'))):
    x, y, z = center
    k = radius / 0.056
    s.lathe([(0.052 * k, 0.0, steel), (0.056 * k, 0.004 * k, steel), (0.056 * k, 0.012 * k, steel), (0.048 * k, 0.014 * k, steel), (0.046 * k, 0.007 * k, 'PlasterCream'), (0, 0.007 * k, 'PlasterCream')], 24, along('-Y', (x, y, z)), (True, False))
    for i, color in marks:
        turn = spin('Y', i * 36)
        s.box(Vector((x, y - 0.0082 * k, z)) + turn @ Vector((0, 0, 0.036 * k)), (0.006 * k, 0.003 * k, 0.012 * k), color, 0.0, turn)


def needle(center, radius):
    k = radius / 0.056
    x, y, z = center
    n = Shape()
    n.box((0, 0, 0.016 * k), (0.005 * k, 0.0035 * k, 0.042 * k), 'HullRed', 0.0)
    n.lathe([(0.008 * k, 0.0, 'Black'), (0.007 * k, 0.005 * k, 'Black'), (0, 0.006 * k, 'Black')], 10, along('-Y', (0, 0.001 * k, 0)))
    made = n.done('Ponteiro')
    made.location = (x, y - 0.0105 * k, z)
    bpy.context.view_layer.update()


def bulb(center, radius=0.013):
    k = radius / 0.013
    made = Shape()
    made.lathe([(0.013 * k, 0.0, 'White'), (0.012 * k, 0.008 * k, 'White'), (0.007 * k, 0.013 * k, 'White'), (0, 0.014 * k, 'White')], 12, along('-Y', center))
    made.done('Luz', pivot=center)


def flood(s, center, wide, tall, deep=0.06):
    x, y, z = center
    s.box((x, y, z), (wide, deep, tall), iron, 0.012, None, None, 3)
    s.box((x, y - deep / 2 - 0.003, z), (wide * 0.84, 0.01, tall * 0.76), 'Black', 0.003)
    glass = Shape()
    pane = (x, y - deep / 2 - 0.0085, z)
    glass.box(pane, (wide * 0.79, 0.006, tall * 0.68), 'White', 0.002)
    glass.done('Vidro', pivot=pane)
    return pane


def outlet(s, center, size, color='PlasterCream'):
    x, y, z = center
    s.box((x, y, z), (size, 0.01, size), color, 0.006)
    for dx in (-0.2, 0.2): s.box((x + dx * size, y - 0.0055, z), (size * 0.11, 0.003, size * 0.35), 'Black', 0.0)


def plug(s, center, radius, color):
    s.lathe([(radius, 0.0, color), (radius, 0.02, color), (radius * 0.9, 0.026, color), (radius * 0.62, 0.026, 'Black'), (0, 0.022, 'Black')], 16, along('-Y', center))
    s.box((center[0], center[1] - 0.03, center[2] + radius * 0.15), (radius * 2.1, 0.012, radius * 1.9), color, 0.006, spin('X', 0))
