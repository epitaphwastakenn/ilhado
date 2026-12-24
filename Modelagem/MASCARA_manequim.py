import math, os, struct
import bpy
from ilhado_blender import root, linear

library = os.path.join(root, 'Assets/Ilhado/Meshes/Player/CharacterParts.bytes')
groups = ['Body', 'Face', 'Hair', 'HairUnderHat', 'Beard', 'Hat', 'Glasses', 'Mask', 'Shirt', 'Vest', 'Backpack', 'Pants', 'Relic', 'Gear', 'EyeRight', 'EyeLeft', 'Brows', 'Nose', 'Mouth', 'Ears', 'EarsUnderHat', 'HairUnderFlaps', 'BeardUnderCloth', 'BeardUnderGas', 'FootRight', 'FootLeft', 'SockRight', 'SockLeft', 'Underwear', 'Earrings', 'Piercing', 'FaceGear', 'Necklace', 'WristRight', 'WristLeft', 'Ring', 'ViewArmRight', 'ViewArmLeft', 'ViewWristRight', 'ViewWristLeft', 'ViewRing', 'ViewCuffRight', 'ViewCuffLeft', 'Straps']
column = [(1.402, 0.172, 0.15, 2.4, 0.012), (1.418, 0.204, 0.182, 2.55, 0.012), (1.44, 0.224, 0.202, 2.7, 0.012), (1.472, 0.2375, 0.2155, 2.8, 0.0115), (1.51, 0.244, 0.222, 2.9, 0.01), (1.6, 0.248, 0.226, 3.0, 0.006), (1.69, 0.244, 0.222, 3.0, 0.0), (1.728, 0.2362, 0.2162, 2.9, -0.002), (1.76, 0.224, 0.206, 2.8, -0.004), (1.787, 0.2055, 0.1885, 2.7, -0.006), (1.808, 0.182, 0.166, 2.6, -0.008), (1.826, 0.1512, 0.1378, 2.45, -0.009), (1.841, 0.1045, 0.0952, 2.3, -0.01)]
crown = (1.851, -0.01)
skin_tone = (232, 178, 138)
hair_tone = (92, 58, 38)
beard_tone = (84, 52, 34)


def head_at(y):
    if y <= column[0][0]: return (y,) + column[0][1:]
    last = column[-1]
    if y > last[0]:
        t = min(1.0, (y - last[0]) / (crown[0] - last[0]))
        shrink = math.sqrt(max(0.0, 1 - t * t))
        return (y, last[1] * shrink, last[2] * shrink, last[3], last[4] + (crown[1] - last[4]) * t)
    for a, b in zip(column, column[1:]):
        if y <= b[0]:
            t = (y - a[0]) / (b[0] - a[0])
            return tuple(p + (q - p) * t for p, q in zip(a, b))


def power(value, squareness): return math.copysign(abs(value) ** (2.0 / max(0.5, squareness)), value)


def surface(theta, y):
    _, width, depth, square, offset = head_at(y)
    return (width * power(math.sin(theta), square), y, offset + depth * power(math.cos(theta), square))


def minus(a, b): return tuple(p - q for p, q in zip(a, b))
def plus(a, b, k=1.0): return tuple(p + q * k for p, q in zip(a, b))
def dot(a, b): return sum(p * q for p, q in zip(a, b))
def cross(a, b): return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])


def unit(a):
    size = math.sqrt(dot(a, a)) or 1.0
    return tuple(p / size for p in a)


def normal(theta, y, step=0.004):
    n = unit(cross(unit(minus(surface(theta, y + step), surface(theta, y - step))), unit(minus(surface(theta + step, y), surface(theta - step, y)))))
    radial = minus(surface(theta, y), (0, y, head_at(y)[4]))
    return tuple(-p for p in n) if dot(n, radial) < 0 else n


def over(theta, y, lift): return plus(surface(theta, y), normal(theta, y), lift)


def around(theta, front, temple, side, back):
    a = abs((math.degrees(theta) + 180) % 360 - 180)
    smooth = lambda p, q, v: (lambda t: t * t * (3 - 2 * t))(min(1.0, max(0.0, (v - p) / (q - p))))
    if a < 34: return front + (temple - front) * smooth(0, 34, a)
    if a < 88: return temple + (side - temple) * smooth(34, 88, a)
    return side + (back - side) * smooth(88, 180, a)


def to_blender(p): return (-p[0], -p[2], p[1])


def depth_of(p):
    _, width, depth, square, offset = head_at(min(p[1], 1.8505))
    x, z = abs(p[0]) / max(1e-4, width), abs(p[2] - offset) / max(1e-4, depth)
    k = (x ** square + z ** square) ** (1.0 / square)
    size = math.hypot(p[0], p[2] - offset)
    return size * (1 - 1 / max(1e-6, k)), k


faces = {0: {}, 1: dict(jaw=-0.05, cheek=0.055, temple=-0.01, forward=0.006, puff=0.012), 2: dict(jaw=0.1, cheek=0.03, temple=0.01, forward=0.01, down=0.008), 3: dict(jaw=-0.13, cheek=-0.1, temple=-0.07), 4: dict(jaw=-0.18, cheek=0.02, temple=0.045, down=0.012, forward=0.008), 5: dict(jaw=-0.07, cheek=-0.07, temple=-0.05, down=0.04, forward=0.01), 6: dict(jaw=0.03, forward=0.045, down=0.02), 7: dict(jaw=0.04, cheek=0.06, puff=0.032), 8: dict(jaw=0.13, cheek=0.09, temple=-0.05, puff=0.01), 9: dict(jaw=-0.02, cheek=0.01, bones=1.0, forward=0.012)}


def rise(a, b, v):
    t = min(1.0, max(0.0, (v - a) / (b - a)))
    return t * t * (3 - 2 * t)


def bell(v, center, width): return math.exp(-((v - center) / width) ** 2)


def morph(p, shape):
    f = faces[shape]
    g = lambda name: f.get(name, 0.0)
    x, y, z = p
    jaw = rise(1.36, 1.42, y) * (1 - rise(1.455, 1.55, y))
    front = min(1.0, max(0.0, (z + 0.03) / 0.22))
    wide = abs(x)
    nx = x * (1 + g('jaw') * jaw + g('cheek') * bell(y, 1.53, 0.075) + g('temple') * bell(y, 1.685, 0.085))
    narrow = bell(wide, 0, 0.125)
    ny, nz = y, z
    ny -= g('down') * front * front * (1 - rise(1.41, 1.545, y)) * (0.45 + 0.55 * narrow) * rise(1.3, 1.4, y)
    nz += g('forward') * front * narrow * bell(y, 1.43, 0.055)
    puff = g('puff') * bell(wide, 0.17, 0.09) * bell(y, 1.497, 0.072) * front
    side = math.copysign(1.0, x)
    nx += side * puff * 0.7
    nz += puff * 0.75
    if g('bones'):
        bone = 0.011 * bell(wide, 0.178, 0.07) * bell(y, 1.556, 0.034) * front
        hollow = 0.017 * bell(wide, 0.172, 0.075) * bell(y, 1.474, 0.05) * front
        nx += side * (bone - hollow) * 0.7
        nz += (bone - hollow) * 0.7 + 0.01 * bell(y, 1.642, 0.022) * front * bell(wide, 0.07, 0.1)
    return (nx, ny, nz)


edge = 1.33


def low(theta): return 1.404 + (1.462 - 1.404) * rise(0.5, edge, abs(theta))
def high(theta): return around(theta, 1.7, 1.69, 1.648, 1.648)


def locate(p):
    _, width, depth, square, offset = head_at(min(p[1], 1.845))
    x, z = p[0] / max(1e-4, width), (p[2] - offset) / max(1e-4, depth)
    k = (abs(x) ** square + abs(z) ** square) ** (1.0 / square)
    size = math.hypot(p[0], p[2] - offset)
    theta = math.atan2(math.copysign(abs(x) ** (square / 2), x), math.copysign(abs(z) ** (square / 2), z))
    return theta, size * (1 - 1 / max(1e-6, k)), size, offset


def press(p, tight=0.004):
    if p[1] < 1.36 or p[1] > 1.76 or p[2] < -0.02: return p
    theta, deep, size, offset = locate(p)
    if deep <= tight: return p
    a = abs(theta)
    hold = (1 - rise(edge - 0.1, edge + 0.1, a)) * (1 - rise(high(theta) - 0.004, high(theta) + 0.042, p[1])) * rise(low(theta) - 0.04, low(theta) + 0.004, p[1])
    if hold <= 0: return p
    shrink = 1 - (deep - tight) * hold / size
    return (p[0] * shrink, p[1], offset + (p[2] - offset) * shrink)


def load():
    data = open(library, 'rb').read()
    at = 4
    for _ in range(3):
        count = struct.unpack_from('<i', data, at)[0]
        at += 4 + count * 12
    total = struct.unpack_from('<i', data, at)[0]
    at += 4
    pieces = {}
    for i in range(total):
        group, variant, vertices, indices, offset = struct.unpack_from('<BBiii', data, at + i * 14)
        pieces[groups[group], variant] = (vertices, indices, offset)
    out = {}
    for key, (vertices, indices, offset) in pieces.items():
        points, slots = [], []
        for i in range(vertices):
            x, y, z = struct.unpack_from('<3h', data, offset + i * 21)
            u, v = struct.unpack_from('<2H', data, offset + i * 21 + 9)
            points.append((x / 12000, y / 12000, z / 12000))
            slots.append((u / 65535 * 1024, v / 65535 * 768))
        start = offset + vertices * 21
        out[key] = (points, slots, struct.unpack_from('<%dH' % indices, data, start))
    return out


colors = {0: skin_tone, 1: (195, 150, 116), 46: (144, 110, 86), 47: (238, 200, 170), 53: skin_tone, 64: (245, 245, 245), 65: (26, 26, 28), 26: (72, 86, 60), 27: (54, 64, 46), 30: (96, 104, 66), 31: (72, 78, 50), 74: (44, 46, 50), 87: (58, 52, 44), 76: (84, 88, 96), 81: (180, 160, 132), 16: (150, 60, 52), 17: (110, 44, 38), 18: (84, 34, 30)}


def tone(slot):
    u, v = slot
    if u >= 896 and 384 <= v < 512: return colors.get(int((v - 384) // 8) * 16 + int((u - 896) // 8), (150, 150, 150))
    if u >= 896 and 512 <= v < 640:
        band = int((v - 512) // 32)
        return tuple(int(c * (0.66, 0.86, 1.0, 1.08)[band]) for c in hair_tone)
    if u >= 896 and v >= 640: return beard_tone
    return skin_tone


def paint(color):
    name = 'tom_%d_%d_%d' % color
    material = bpy.data.materials.get(name)
    if material: return material
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Base Color'].default_value = tuple(linear(c) for c in color) + (1.0,)
    shader.inputs['Roughness'].default_value = 0.85
    return material


def put(pieces, group, variant, change=None, low=1.2, name=None):
    if (group, variant) not in pieces: return None
    points, slots, indices = pieces[group, variant]
    moved = [change(p) if change else p for p in points]
    mesh = bpy.data.meshes.new(name or '%s%d' % (group, variant))
    triangles, tones = [], []
    for i in range(0, len(indices), 3):
        a, b, c = indices[i:i + 3]
        if min(points[a][1], points[b][1], points[c][1]) < low: continue
        triangles.append((a, c, b))
        tones.append(tone(slots[a]))
    mesh.from_pydata([to_blender(p) for p in moved], [], [(a, b, c) for a, b, c in triangles])
    names = sorted(set(tones))
    for color in names: mesh.materials.append(paint(color))
    for polygon, color in zip(mesh.polygons, tones):
        polygon.material_index = names.index(color)
        polygon.use_smooth = True
    obj = bpy.data.objects.new(mesh.name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    mesh.update()
    return obj
