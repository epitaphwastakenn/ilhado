import math, os, struct
import numpy as np
import bpy
from ilhado_blender import root, linear

library = os.environ.get('ILHADO_BONECO') or os.path.join(root, 'Logs/CharacterParts.bytes')
groups = ['Body', 'Face', 'Hair', 'HairUnderHat', 'Beard', 'Hat', 'Glasses', 'Mask', 'Shirt', 'Vest', 'Backpack', 'Pants', 'Relic', 'Gear', 'EyeRight', 'EyeLeft', 'Brows', 'Nose', 'Mouth', 'Ears', 'EarsUnderHat', 'HairUnderFlaps', 'BeardUnderCloth', 'BeardUnderGas', 'FootRight', 'FootLeft', 'SockRight', 'SockLeft', 'Underwear']
rig, hips, torso, head, eyes, ponytail, armL, foreL, handL, armR, foreR, handR, legL, shinL, footL, legR, shinR, footR, shoulderL, shoulderR, thighL, thighR = range(22)
parents = [-1, rig, hips, torso, head, head, torso, armL, foreL, torso, armR, foreR, hips, legL, shinL, hips, legR, shinR, torso, torso, hips, hips, handL, 22, handL, 24, handL, handR, 27, handR, 29, handR, footL, footR]
local = np.array([(0, 0, 0), (0, 0.8, 0), (0, 0.08, 0), (0, 0.52, 0), (0, 0.183, 0.228), (0, 0.3, -0.215), (-0.31, 0.405, 0), (0, -0.265, 0), (0, -0.245, 0), (0.31, 0.405, 0), (0, -0.265, 0), (0, -0.245, 0), (-0.12, 0, 0), (0, -0.37, 0), (0, -0.34, 0), (0.12, 0, 0), (0, -0.37, 0), (0, -0.34, 0), (-0.31, 0.405, 0), (0.31, 0.405, 0), (-0.12, 0, 0), (0.12, 0, 0), (-0.002, -0.0795, 0), (0.0106, -0.0418, 0), (-0.002, -0.0778, 0.0438), (0.0064, -0.0402, 0.0036), (0.003, -0.0285, 0.0455), (0.002, -0.0795, 0), (-0.0106, -0.0418, 0), (0.002, -0.0778, 0.0438), (-0.0064, -0.0402, 0.0036), (-0.003, -0.0285, 0.0455), (0, -0.07, 0.138), (0, -0.07, 0.138)], float)
tones = {'Body': (232, 178, 138), 'Hair': (92, 58, 38), 'Shirt': (104, 122, 148), 'Vest': (92, 98, 72), 'Pants': (74, 78, 92), 'Ears': (232, 178, 138), 'Nose': (214, 156, 118), 'Mouth': (150, 70, 66), 'Brows': (70, 46, 32), 'EyeRight': (40, 36, 40), 'EyeLeft': (40, 36, 40), 'SockRight': (60, 52, 46), 'SockLeft': (60, 52, 46), 'Straps': (52, 50, 52), 'Backpack': (120, 104, 72)}
shapes = {
    'normal': {},
    'magro': dict(shoulder=-0.012, chestWide=-0.07, waistWide=-0.1, hipWide=-0.07, chestFront=-0.014, bellyFront=-0.018, backOut=-0.012, hipBack=-0.01, upperArm=0.83, lowerArm=0.86, thigh=0.85, calf=0.87, legOut=-0.004),
    'forte': dict(shoulder=0.038, chestWide=0.155, waistWide=0.02, hipWide=0.02, chestFront=0.026, backOut=0.022, upperArm=1.28, lowerArm=1.18, thigh=1.13, calf=1.11, legOut=0.006, pecs=0.02),
    'gordinho': dict(shoulder=0.024, chestWide=0.075, waistWide=0.21, hipWide=0.17, chestFront=0.016, bellyFront=0.086, backOut=0.018, hipBack=0.03, upperArm=1.14, lowerArm=1.09, thigh=1.16, calf=1.1, legOut=0.014, pecs=0.008),
    'parrudo': dict(shoulder=0.042, chestWide=0.165, waistWide=0.16, hipWide=0.11, chestFront=0.032, bellyFront=0.042, backOut=0.03, hipBack=0.018, upperArm=1.26, lowerArm=1.21, thigh=1.17, calf=1.16, legOut=0.012, pecs=0.012),
    'curvilineo': dict(shoulder=-0.008, chestWide=-0.03, waistWide=-0.14, hipWide=0.085, bellyFront=-0.014, hipBack=0.024, upperArm=0.89, lowerArm=0.9, thigh=1.07, calf=0.94, legOut=0.004, bust=0.036)}


def rise(a, b, v):
    t = np.clip((v - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def bell(v, center, width): return np.exp(-((v - center) / width) ** 2)


def torso_morph(p, s):
    g = lambda n: s.get(n, 0.0)
    x, y, z = p[:, 0], p[:, 1], p[:, 2]
    chest = rise(1.07, 1.21, y) * (1 - rise(1.32, 1.375, y))
    waist, hip, belly = bell(y, 1.03, 0.105), bell(y, 0.835, 0.105), bell(y, 1.015, 0.13)
    front, back, across = np.clip(z / 0.15, 0, 1), np.clip(-z / 0.15, 0, 1), np.abs(x)
    nx = x * (1 + g('chestWide') * chest + g('waistWide') * waist + g('hipWide') * hip)
    nz = z + front * (g('chestFront') * chest + g('bellyFront') * belly) - back * (g('backOut') * (chest + waist * 0.6) + g('hipBack') * hip)
    nz += front * g('pecs') * bell(across, 0.105, 0.075) * bell(y, 1.24, 0.055) + front * g('bust') * bell(across, 0.09, 0.056) * bell(y, 1.212, 0.05)
    nz -= back * g('hipBack') * 0.6 * bell(across, 0.095, 0.06) * bell(y, 0.82, 0.06)
    return np.stack([nx, y, nz], axis=1)


def arm_morph(p, side, s):
    lower, upper = s.get('lowerArm', 1.0), s.get('upperArm', 1.0)
    y = p[:, 1]
    scale = lower + (upper - lower) * rise(0.98, 1.1, y)
    center = np.stack([np.full(len(p), side * 0.313), np.minimum(y, 1.21), np.full(len(p), 0.001)], axis=1)
    return center + (p - center) * scale[:, None] + np.array([side * s.get('shoulder', 0.0), 0, 0])


def leg_morph(p, side, s):
    calf, thigh = s.get('calf', 1.0), s.get('thigh', 1.0)
    y = p[:, 1]
    scale = calf + (thigh - calf) * rise(0.34, 0.58, y)
    across = p[:, 0] - side * 0.135
    inner = np.where(across * side < 0, 1 + (scale - 1) * 0.35, scale)
    return np.stack([side * 0.135 + across * inner + side * s.get('legOut', 0.0), y, p[:, 2] * scale], axis=1)


def owner(bone):
    if bone <= 2: return 0
    if bone <= 5: return 1
    if bone <= 8 or bone == 18 or 22 <= bone <= 26: return 2
    if bone <= 11 or bone == 19 or 27 <= bone <= 31: return 3
    if bone <= 14 or bone in (20, 32): return 4
    return 5


def load():
    data = open(library, 'rb').read()
    at = 4
    for _ in range(3): at += 4 + struct.unpack_from('<i', data, at)[0] * 12
    total = struct.unpack_from('<i', data, at)[0]
    at += 4
    out = {}
    for i in range(total):
        group, variant, vertices, indices, offset = struct.unpack_from('<BBiii', data, at + i * 14)
        if group >= len(groups) and group != 43: continue
        name = 'Straps' if group == 43 else groups[group]
        raw = np.frombuffer(data, np.uint8, vertices * 21, offset).reshape(-1, 21)
        points = raw[:, :6].copy().view('<i2').astype(float) / 12000
        bones, weights = raw[:, 13:17].astype(int), raw[:, 17:21].astype(float)
        out[name, variant] = (points, bones, weights / np.maximum(1, weights.sum(axis=1, keepdims=True)), np.frombuffer(data, '<u2', indices, offset + vertices * 21).reshape(-1, 3).astype(int))
    return out


def euler(x=0.0, y=0.0, z=0.0):
    a, b, c = math.radians(x), math.radians(y), math.radians(z)
    rx = np.array([[1, 0, 0], [0, math.cos(a), -math.sin(a)], [0, math.sin(a), math.cos(a)]])
    ry = np.array([[math.cos(b), 0, math.sin(b)], [0, 1, 0], [-math.sin(b), 0, math.cos(b)]])
    rz = np.array([[math.cos(c), -math.sin(c), 0], [math.sin(c), math.cos(c), 0], [0, 0, 1]])
    return ry @ rx @ rz


def aim(start, goal, first, second, hint):
    way = goal - start
    reach = min(np.linalg.norm(way), (first + second) * 0.999)
    way = way / np.linalg.norm(way)
    side = hint - way * (hint @ way)
    side = side / np.linalg.norm(side)
    a = (first ** 2 - second ** 2 + reach ** 2) / (2 * reach)
    middle = start + way * a + side * math.sqrt(max(0, first ** 2 - a * a))
    return middle, start + way * reach


def down(way, side):
    y = -way / np.linalg.norm(way)
    x = np.asarray(side, float)
    x = x - y * (x @ y)
    x = x / np.linalg.norm(x)
    return np.stack([x, y, np.cross(x, y)], axis=1)


def pose(name):
    turn = {hips: (np.array([0, 0.8, 0]), np.eye(3)), torso: euler(0, 0, 0), head: euler(0, 0, 0)}
    feet = {-1: np.array([-0.135, 0.09, 0.02]), 1: np.array([0.135, 0.09, 0.02])}
    toes = {-1: 0, 1: 0}
    hands = {-1: np.array([-0.395, 0.785, 0.03]), 1: np.array([0.395, 0.785, 0.03])}
    bend = {-1: np.array([-0.12, 0, 1]), 1: np.array([0.12, 0, 1])}
    if name == 'corre':
        turn = {hips: (np.array([0.014, 0.76, 0]), euler(0, 6, 0)), torso: euler(14, -8, 0), head: euler(-12, 0, 0)}
        feet = {-1: np.array([-0.135, 0.12, 0.42]), 1: np.array([0.135, 0.3, -0.42])}
        toes = {-1: -20, 1: 55}
        hands = {-1: np.array([-0.4, 0.92, -0.22]), 1: np.array([0.3, 1.14, 0.42])}
    if name == 'agacha':
        turn = {hips: (np.array([0, 0.4, 0]), np.eye(3)), torso: euler(16, 0, 0), head: euler(-14, 0, 0)}
        feet = {-1: np.array([-0.195, 0.09, 0.09]), 1: np.array([0.195, 0.09, -0.07])}
        toes = {-1: 0, 1: 25}
        hands = {-1: np.array([-0.3, 0.62, 0.3]), 1: np.array([0.3, 0.62, 0.3])}
    if name == 'deita':
        turn = {hips: (np.array([0, 0.16, -0.42]), euler(82, 0, 0)), torso: euler(-6, 0, 0), head: euler(-58, 0, 0)}
        feet = {-1: np.array([-0.2, 0.09, -1.12]), 1: np.array([0.2, 0.09, -1.12])}
        toes = {-1: 80, 1: 80}
        hands = {-1: np.array([-0.33, 0.04, 0.72]), 1: np.array([0.15, 0.04, 0.72])}
        bend = {-1: np.array([-1, 0, 0.2]), 1: np.array([1, 0, 0.2])}
    if name == 'arma':
        turn = {hips: (np.array([0, 0.8, 0]), np.eye(3)), torso: euler(0, 32, 0), head: euler(0, -29, 0)}
        hands = {-1: np.array([-0.06, 1.18, 0.5]), 1: np.array([0.12, 1.12, 0.3])}
    where = [None] * len(parents)
    where[rig] = (np.zeros(3), np.eye(3))
    where[hips] = turn[hips]
    for bone in (torso, head):
        spot, frame = where[parents[bone]]
        where[bone] = (spot + frame @ local[bone], frame @ turn[bone])
    for side, a, b, c, extra, thigh, shin, foot, crotch in ((-1, armL, foreL, handL, shoulderL, legL, shinL, footL, thighL), (1, armR, foreR, handR, shoulderR, legR, shinR, footR, thighR)):
        chest, frame = where[torso]
        start = chest + frame @ local[a]
        elbow, wrist = aim(start, hands[side], 0.265, 0.245, frame @ np.array([side * 0.35, -0.25, -1.0]))
        where[a] = (start, down(elbow - start, frame @ np.array([1.0, 0, 0])))
        where[b] = (elbow, down(wrist - elbow, frame @ np.array([1.0, 0, 0])))
        where[c] = (wrist, where[b][1])
        where[extra] = (start, frame @ np.eye(3))
        spot, turned = where[hips]
        start = spot + turned @ local[thigh]
        knee, ankle = aim(start, feet[side], 0.37, 0.34, bend[side] if name != 'corre' else np.array([side * 0.12, 0, 1.0]))
        across = np.array([1.0, 0, 0])
        where[thigh] = (start, down(knee - start, across))
        where[shin] = (knee, down(ankle - knee, across))
        where[foot] = (ankle, euler(toes[side], 0, 0))
        where[crotch] = (start, turned)
    for bone in [eyes, ponytail] + list(range(22, len(parents))):
        spot, frame = where[parents[bone]]
        where[bone] = (spot + frame @ local[bone], frame)
    return where


def rest():
    out = np.zeros((len(parents), 3))
    for bone in range(1, len(parents)): out[bone] = out[parents[bone]] + local[bone]
    return out


def carried(points, where, bone):
    spot, frame = where[bone]
    return (np.asarray(points, float) - rest()[bone]) @ frame.T + spot


def shaped(points, bones, weights, shape):
    if not shape: return points
    share = np.zeros((len(points), 6))
    owners = np.vectorize(owner)(bones)
    for k in range(4): np.add.at(share, (np.arange(len(points)), owners[:, k]), weights[:, k])
    out = points.copy()
    for part, change in ((0, lambda p: torso_morph(p, shape)), (2, lambda p: arm_morph(p, -1, shape)), (3, lambda p: arm_morph(p, 1, shape)), (4, lambda p: leg_morph(p, -1, shape)), (5, lambda p: leg_morph(p, 1, shape))):
        out += (change(points) - points) * share[:, part:part + 1]
    return out


def bent(points, bones, weights, where):
    joints = rest()
    out = np.zeros_like(points)
    for k in range(4):
        for bone in np.unique(bones[:, k]):
            mine = (bones[:, k] == bone) & (weights[:, k] > 0)
            if mine.any(): out[mine] += carried(points[mine], where, bone) * weights[mine, k:k + 1]
    return out


def vestida(points, shape, bone):
    s, p = shapes[shape], np.asarray(points, float)
    if not s: return p

    def shift(q): return torso_morph(q, s) - q
    if bone == torso:
        near = shift(np.stack([np.clip(p[:, 0], -0.24, 0.24), p[:, 1], p[:, 2]], axis=1))
        t = np.clip((p[:, 2] + 0.16) / -0.05, 0, 1)[:, None]
        return p + near * (1 - t) + shift(np.array([[0, 1.2, -0.17]])) * t
    reach = np.hypot(p[:, 0], p[:, 2])
    pull = 0.24 / np.maximum(reach, 0.24)
    height = p[:, 1] + (0.93 - p[:, 1]) * np.clip((reach - 0.24) / 0.1, 0, 1)
    return p + shift(np.stack([p[:, 0] * pull, height, p[:, 2] * pull], axis=1))


def paint(color):
    name = 'tom_%d_%d_%d' % color
    material = bpy.data.materials.get(name)
    if material: return material
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    shader.inputs['Base Color'].default_value = tuple(linear(c) for c in color) + (1.0,)
    shader.inputs['Roughness'].default_value = 0.9
    return material


pieces = None


def outfit(shirt=1, pants=1, vest=None, hair=1):
    out = [('Body', 0), ('Nose', 0), ('Mouth', 0), ('Brows', 0), ('Ears', 0), ('EyeRight', 0), ('EyeLeft', 0), ('SockRight', 0), ('SockLeft', 0), ('Hair', hair)]
    if shirt is not None: out.append(('Shirt', shirt))
    if pants is not None: out.append(('Pants', pants))
    if vest is not None: out.append(('Vest', vest))
    return out


def solid(parts, shape='normal', stance='para'):
    global pieces
    if pieces is None: pieces = load()
    where, out = pose(stance), []
    for key in parts:
        if key not in pieces: continue
        points, bones, weights, faces = pieces[key]
        out.append((key, bent(shaped(points, bones, weights, shapes[shape]), bones, weights, where), faces))
    return out


def put(parts, shape='normal', stance='para'):
    made = []
    for (group, variant), points, faces in solid(parts, shape, stance):
        mesh = bpy.data.meshes.new(group)
        mesh.from_pydata([(-p[0], -p[2], p[1]) for p in points], [], [tuple(int(i) for i in f[::-1]) for f in faces])
        mesh.materials.append(paint(tones.get(group, (150, 150, 150))))
        if group == 'Body':
            still = pieces[group, variant][0]
            for color in ((112, 132, 150), (70, 74, 88)): mesh.materials.append(paint(color))
            for polygon, face in zip(mesh.polygons, faces):
                x, y, z = still[face].mean(axis=0)
                polygon.material_index = 1 if y < 1.36 and (abs(x) > 0.24 and y > 0.84 or abs(x) <= 0.26 and y > 0.93) else 2 if y <= 0.93 and abs(x) < 0.26 and y > 0.1 else 0
        mesh.polygons.foreach_set('use_smooth', [True] * len(mesh.polygons))
        obj = bpy.data.objects.new('boneco_' + group, mesh)
        bpy.context.scene.collection.objects.link(obj)
        made.append(obj)
    return made
