import math, os, re, struct
import numpy as np

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
library_path = os.environ.get('ILHADO_PARTS') or os.path.join(root, 'Assets/Ilhado/Meshes/Player/CharacterParts.bytes')
if not os.path.exists(library_path): library_path = os.path.join(root, 'Logs/base_parts.bytes')

bone_names = ['Rig', 'Hips', 'Torso', 'Head', 'Eyes', 'Ponytail', 'ArmL', 'ForearmL', 'HandL', 'ArmR', 'ForearmR', 'HandR', 'LegL', 'ShinL', 'FootL', 'LegR', 'ShinR', 'FootR', 'ShoulderL', 'ShoulderR', 'ThighL', 'ThighR', 'FingersL', 'TipsL', 'IndexL', 'IndexTipL', 'ThumbL', 'FingersR', 'TipsR', 'IndexR', 'IndexTipR', 'ThumbR', 'ToesL', 'ToesR']
bone = {name: i for i, name in enumerate(bone_names)}
parents = [-1, 0, 1, 2, 3, 3, 2, 6, 7, 2, 9, 10, 1, 12, 13, 1, 15, 16, 2, 2, 1, 1, 8, 22, 8, 24, 8, 11, 27, 11, 29, 11, 14, 17]
bone_local = np.array([(0, 0, 0), (0, 0.8, 0), (0, 0.08, 0), (0, 0.52, 0), (0, 0.183, 0.228), (0, 0.3, -0.215), (-0.31, 0.405, 0), (0, -0.265, 0), (0, -0.245, 0), (0.31, 0.405, 0), (0, -0.265, 0), (0, -0.245, 0), (-0.12, 0, 0), (0, -0.37, 0), (0, -0.34, 0), (0.12, 0, 0), (0, -0.37, 0), (0, -0.34, 0), (-0.31, 0.405, 0), (0.31, 0.405, 0), (-0.12, 0, 0), (0.12, 0, 0), (-0.002, -0.0795, 0), (0.0106, -0.0418, 0), (-0.002, -0.0778, 0.0438), (0.0064, -0.0402, 0.0036), (0.003, -0.0285, 0.0455), (0.002, -0.0795, 0), (-0.0106, -0.0418, 0), (0.002, -0.0778, 0.0438), (-0.0064, -0.0402, 0.0036), (-0.003, -0.0285, 0.0455), (0, -0.07, 0.138), (0, -0.07, 0.138)], float)
bone_count = 34

column = np.array([(0.745, 0.222, 0.142, 2.4, 0), (0.8, 0.228, 0.152, 2.6, 0), (0.86, 0.234, 0.16, 2.7, -0.002), (0.925, 0.229, 0.16, 2.7, 0.004), (0.955, 0.226, 0.161, 2.7, 0.007), (1.0, 0.222, 0.164, 2.7, 0.012), (1.07, 0.222, 0.167, 2.7, 0.016), (1.15, 0.224, 0.164, 2.7, 0.016), (1.215, 0.232, 0.156, 2.7, 0.01), (1.282, 0.252, 0.147, 2.7, 0.002), (1.338, 0.238, 0.133, 2.6, -0.004), (1.368, 0.15, 0.112, 2.3, -0.01), (1.392, 0.094, 0.088, 2, -0.006)])
arm_rings = [((0.2568, 1.2715, 0), (0.97, -0.242, 0), 0.0658, 0.0955), ((0.2793, 1.2621, 0), (0.848, -0.53, 0), 0.072, 0.0915), ((0.2987, 1.247, 0), (0.643, -0.766, 0), 0.0753, 0.0885), ((0.3122, 1.226, 0), (0.375, -0.927, 0), 0.077, 0.0865), ((0.3171, 1.2, 0), (0.1045, -0.9945, 0), 0.0785, 0.0855), ((0.3172, 1.166, 0), (0, -1, 0), 0.0785, 0.0845), ((0.316, 1.125, 0), (0, -1, 0), 0.0775, 0.082), ((0.313, 1.062, 0), (0, -1, 0), 0.0745, 0.0775), ((0.31, 1.02, -0.002), (0, -1, 0), 0.072, 0.074), ((0.31, 0.98, 0), (0, -1, 0), 0.07, 0.072), ((0.31, 0.912, 0.003), (0, -1, 0), 0.0635, 0.066), ((0.31, 0.843, 0.002), (0, -1, 0), 0.049, 0.0535), ((0.31, 0.787, 0.001), (0, -1, 0), 0.0385, 0.0455)]
leg_rings = [((0.126, 0.7, 0), 0.116, 0.12), ((0.131, 0.62, 0), 0.113, 0.116), ((0.134, 0.53, 0.005), 0.104, 0.106), ((0.135, 0.47, 0.008), 0.098, 0.1), ((0.135, 0.43, 0.01), 0.096, 0.098), ((0.135, 0.39, 0.006), 0.094, 0.096), ((0.136, 0.305, -0.008), 0.0945, 0.0985), ((0.1355, 0.205, -0.0065), 0.0805, 0.0835), ((0.135, 0.122, 0), 0.0685, 0.0715)]
shoulder_share = (0.24, 0.4, 0.57, 0.74, 0.88, 0.97)


def unit(v):
    v = np.asarray(v, float)
    n = np.linalg.norm(v, axis=-1, keepdims=True)
    return v / np.where(n > 1e-12, n, 1)


def smooth(a, b, v):
    t = np.clip((np.asarray(v, float) - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def bell(v, center, width): return np.exp(-((np.asarray(v, float) - center) / width) ** 2)


def power(v, q): return np.sign(v) * np.abs(v) ** (2 / np.maximum(0.5, q))


def mix(a, b, t): return a + (b - a) * t


def one(name):
    w = np.zeros(bone_count)
    w[bone[name]] = 1
    return w


def blend(a, b, t):
    a = one(a) if isinstance(a, str) else a
    b = one(b) if isinstance(b, str) else b
    t = min(1.0, max(0.0, float(t)))
    return a * (1 - t) + b * t


def tag(side): return 'L' if side < 0 else 'R'


def section(y):
    y = float(np.clip(y, column[0, 0], column[-1, 0]))
    return [float(np.interp(y, column[:, 0], column[:, k])) for k in range(1, 5)]


def seat(p):
    x, y, z = p
    if z > -0.04 or y > 0.95: return np.array(p, float)
    high = (y - 0.79) / (0.075 if y > 0.79 else 0.085)
    around = math.exp(-high * high) * min(1, max(0, (-0.04 - z) / 0.06))
    aside, cleft = (abs(x) - 0.1) / 0.062, x / 0.03
    return np.array((x, y, z - around * (0.024 * math.exp(-aside * aside) - 0.006 * math.exp(-cleft * cleft))))


def torso_point(angle, y):
    w, d, q, o = section(y)
    a = math.radians(angle)
    return np.array((w * power(math.sin(a), q), y, o + d * power(math.cos(a), q)))


def torso_normal(angle, y):
    across = torso_point(angle + 0.4, y) - torso_point(angle - 0.4, y)
    up = torso_point(angle, y + 0.004) - torso_point(angle, y - 0.004)
    n = unit(np.cross(unit(up), unit(across)))
    out = torso_point(angle, y) - np.array((0, y, section(y)[3]))
    return -n if n @ out < 0 else n


def torso_skin(p):
    x, y = float(p[0]), float(p[1])
    if y > 1.355: return blend('Torso', 'Head', smooth(1.36, 1.41, y) * 0.7)
    side, across = (1 if x >= 0 else -1), abs(x)
    w = blend('Hips', 'Torso', smooth(0.875, 1.03, y))
    w = blend(w, 'Shoulder' + tag(side), smooth(0.17, 0.25, across) * smooth(1.14, 1.25, y) * 0.3)
    return blend(w, 'Thigh' + tag(side), (1 - smooth(0.72, 0.88, y)) * smooth(0.01, 0.13, across) * 0.62)


def shared(a, b, c, t): return blend(a, b, t * 2) if t < 0.5 else blend(b, c, t * 2 - 1)


def arm_ring_skin(side, r):
    s = tag(side)
    if r < 6: return shared('Torso', 'Shoulder' + s, 'Arm' + s, shoulder_share[r])
    if r in (7, 8, 9): return blend('Arm' + s, 'Forearm' + s, (0.14, 0.5, 0.86)[r - 7])
    if r == 12: return blend('Forearm' + s, 'Hand' + s, 0.35)
    return one(('Arm' if r < 8 else 'Forearm') + s)


def leg_ring_skin(side, r):
    s = tag(side)
    if r < 2: return shared('Hips', 'Thigh' + s, 'Leg' + s, (0.64, 0.93)[r])
    if r in (3, 4, 5): return blend('Leg' + s, 'Shin' + s, (0.15, 0.5, 0.85)[r - 3])
    if r == 8: return blend('Shin' + s, 'Foot' + s, 0.35)
    return one(('Leg' if r < 3 else 'Shin') + s)


def arm_station(side, r):
    r = min(12.0, max(0.0, float(r)))
    i = min(11, int(r))
    t = r - i
    a, b = arm_rings[i], arm_rings[i + 1]
    c, ax = mix(np.array(a[0], float), np.array(b[0], float), t), unit(mix(np.array(a[1], float), np.array(b[1], float), t))
    c[0] *= side
    ax[0] *= side
    return c, ax, mix(a[2], b[2], t), mix(a[3], b[3], t), blend(arm_ring_skin(side, i), arm_ring_skin(side, i + 1), t)


arm_heights = [r[0][1] for r in arm_rings]
leg_heights = [r[0][1] for r in leg_rings]


def arm_row(y): return float(np.interp(-y, [-h for h in arm_heights], range(13)))
def leg_row(y): return float(np.interp(-y, [-h for h in leg_heights], range(9)))


def leg_station(side, y):
    if y > leg_heights[0]:
        c, w, d = leg_rings[0]
        t = min(1, (y - 0.7) / 0.06)
        return np.array((side * c[0], y, 0)), np.array((0, -1.0, 0)), w, d, blend(leg_ring_skin(side, 0), torso_skin((side * c[0], y, 0)), t)
    r = leg_row(y)
    i = min(7, int(r))
    t = r - i
    a, b = leg_rings[i], leg_rings[i + 1]
    c = mix(np.array(a[0], float), np.array(b[0], float), t)
    c[0] *= side
    c[1] = y
    skin = blend(leg_ring_skin(side, i), leg_ring_skin(side, i + 1), t)
    if y < 0.122: skin = blend(blend('Shin' + tag(side), 'Foot' + tag(side), 0.35), 'Foot' + tag(side), (0.122 - y) / 0.05)
    return c, np.array((0, -1.0, 0)), mix(a[1], b[1], t), mix(a[2], b[2], t), skin


def ring_frame(axis, reference=(0, 0, 1)):
    axis, ref = unit(axis), np.asarray(reference, float)
    front = ref - axis * (ref @ axis)
    if front @ front < 1e-6: front = np.array((0, 1.0, 0)) - axis * axis[1]
    front = unit(front)
    return front, unit(np.cross(axis, front))


def ring_offset(front, across, w, d, angle, q=2.2):
    a = math.radians(angle)
    return front * (d * power(math.cos(a), q)) + across * (w * power(math.sin(a), q))


def rx(d):
    c, s = math.cos(math.radians(d)), math.sin(math.radians(d))
    return np.array(((1, 0, 0), (0, c, -s), (0, s, c)))


def ry(d):
    c, s = math.cos(math.radians(d)), math.sin(math.radians(d))
    return np.array(((c, 0, s), (0, 1, 0), (-s, 0, c)))


def rz(d):
    c, s = math.cos(math.radians(d)), math.sin(math.radians(d))
    return np.array(((c, -s, 0), (s, c, 0), (0, 0, 1)))


def euler(x=0, y=0, z=0): return ry(y) @ rx(x) @ rz(z)


def look(forward, up):
    f = unit(forward)
    r = unit(np.cross(up, f))
    return np.stack((r, np.cross(f, r), f), 1)


def turn_to(a, b):
    a, b = unit(a), unit(b)
    v, c = np.cross(a, b), float(a @ b)
    if c < -0.99999: return rx(180)
    k = np.array(((0, -v[2], v[1]), (v[2], 0, -v[0]), (-v[1], v[0], 0)))
    return np.eye(3) + k + k @ k / (1 + c)


body_shapes = [
    dict(), dict(shoulder=-0.012, chestWide=-0.07, waistWide=-0.1, hipWide=-0.07, chestFront=-0.014, bellyFront=-0.018, backOut=-0.012, hipBack=-0.01, upperArm=0.83, lowerArm=0.86, thigh=0.85, calf=0.87, neck=0.9, legOut=-0.004),
    dict(shoulder=0.013, chestWide=0.055, waistWide=-0.03, chestFront=0.012, bellyFront=-0.006, backOut=0.008, upperArm=1.1, lowerArm=1.07, thigh=1.05, calf=1.06, neck=1.1, pecs=0.01),
    dict(shoulder=0.038, chestWide=0.155, waistWide=0.02, hipWide=0.02, chestFront=0.026, backOut=0.022, upperArm=1.28, lowerArm=1.18, thigh=1.13, calf=1.11, neck=1.3, legOut=0.006, pecs=0.02),
    dict(shoulder=0.024, chestWide=0.075, waistWide=0.21, hipWide=0.17, chestFront=0.016, bellyFront=0.086, backOut=0.018, hipBack=0.03, upperArm=1.14, lowerArm=1.09, thigh=1.16, calf=1.1, neck=1.18, legOut=0.014, pecs=0.008),
    dict(shoulder=0.042, chestWide=0.165, waistWide=0.16, hipWide=0.11, chestFront=0.032, bellyFront=0.042, backOut=0.03, hipBack=0.018, upperArm=1.26, lowerArm=1.21, thigh=1.17, calf=1.16, neck=1.32, legOut=0.012, pecs=0.012),
    dict(shoulder=-0.008, chestWide=-0.03, waistWide=-0.14, hipWide=0.085, bellyFront=-0.014, hipBack=0.024, upperArm=0.89, lowerArm=0.9, thigh=1.07, calf=0.94, neck=0.88, legOut=0.004, bust=0.036)]
groups_of = {'torso': [0, 1, 2], 'armL': [6, 7, 8, 18, 22, 23, 24, 25, 26], 'armR': [9, 10, 11, 19, 27, 28, 29, 30, 31], 'legL': [12, 13, 14, 20, 32], 'legR': [15, 16, 17, 21, 33]}


def morph(points, weights, kind):
    b = body_shapes[kind]
    if not b: return points
    g = lambda k: b.get(k, 1.0 if k in ('upperArm', 'lowerArm', 'thigh', 'calf', 'neck') else 0.0)
    x, y, z = points.T
    chest = smooth(1.07, 1.21, y) * (1 - smooth(1.32, 1.375, y))
    waist, hip, belly = bell(y, 1.03, 0.105), bell(y, 0.835, 0.105), bell(y, 1.015, 0.13)
    front, back, across = np.clip(z / 0.15, 0, 1), np.clip(-z / 0.15, 0, 1), np.abs(x)
    tx = x * (1 + g('chestWide') * chest + g('waistWide') * waist + g('hipWide') * hip)
    tz = z + front * (g('chestFront') * chest + g('bellyFront') * belly) - back * (g('backOut') * (chest + waist * 0.6) + g('hipBack') * hip)
    tz = tz + front * g('pecs') * bell(across, 0.105, 0.075) * bell(y, 1.24, 0.055) + front * g('bust') * bell(across, 0.09, 0.056) * bell(y, 1.212, 0.05)
    if g('hipBack') > 0: tz = tz - back * g('hipBack') * 0.6 * bell(across, 0.095, 0.06) * bell(y, 0.82, 0.06)
    radius = np.hypot(tx, tz)
    neck = (g('neck') - 1) * smooth(1.34, 1.372, y) * (1 - smooth(1.384, 1.399, y)) * (1 - smooth(0.15, 0.2, radius))
    out = {'torso': np.stack((tx * (1 + neck), y, tz * (1 + neck)), 1)}
    for side in (-1, 1):
        scale = mix(g('lowerArm'), g('upperArm'), smooth(0.98, 1.1, y))
        scale = np.where(y < 0.8, mix(1 + (g('lowerArm') - 1) * 0.4, scale, smooth(0.755, 0.8, y)), scale)
        c = np.stack((np.full_like(y, side * 0.313), np.minimum(y, 1.21), np.full_like(y, 0.001)), 1)
        out['arm' + tag(side)] = c + (points - c) * scale[:, None] + (side * g('shoulder'), 0, 0)
        scale = mix(g('calf'), g('thigh'), smooth(0.34, 0.58, y))
        scale = np.where(y < 0.16, mix(1 + (g('calf') - 1) * 0.35, scale, smooth(0.09, 0.16, y)), scale)
        off = x - side * 0.135
        inner = np.where(off * side < 0, 1 + (scale - 1) * 0.35, scale)
        out['leg' + tag(side)] = np.stack((side * 0.135 + off * inner + side * g('legOut'), y, z * scale), 1)
    result = points.copy()
    for name, moved in out.items(): result += (moved - points) * weights[:, groups_of[name]].sum(1)[:, None]
    return result


def rest_joints(kind=0):
    local = bone_local.copy()
    b = body_shapes[kind]
    for side in (-1, 1):
        for n in ('Arm', 'Shoulder'): local[bone[n + tag(side)], 0] += side * b.get('shoulder', 0)
        for n in ('Leg', 'Thigh'): local[bone[n + tag(side)], 0] += side * b.get('legOut', 0)
    return local


class Pose:
    def __init__(self, kind=0):
        self.local = rest_joints(kind)
        self.pos = self.local.copy()
        self.rot = [np.eye(3) for _ in range(bone_count)]
        self.scale = np.ones(bone_count)

    def world(self, i):
        r, p = self.rot[i], self.pos[i]
        j = parents[i]
        while j >= 0:
            p, r = self.pos[j] + self.rot[j] @ p, self.rot[j] @ r
            j = parents[j]
        return p, r

    def turn(self, name, matrix):
        i = bone[name]
        self.rot[i] = self.world(parents[i])[1].T @ matrix

    def solve(self, upper, lower, target, hint, lengths, front):
        a, b = lengths
        start = self.world(bone[upper])[0]
        to = np.asarray(target, float) - start
        away = np.linalg.norm(to)
        d = to / max(away, 1e-6)
        away = min(max(away, abs(a - b) + 0.002), (a + b) * 0.9995)
        angle = math.acos(max(-1, min(1, (a * a + away * away - b * b) / (2 * a * away))))
        hint = np.asarray(hint, float)
        bend = hint - d * (hint @ d)
        if bend @ bend < 1e-6: bend = np.cross(d, (1, 0, 0))
        bend = unit(bend)
        elbow = start + (d * math.cos(angle) + bend * math.sin(angle)) * a
        up = unit(elbow - start)
        low = unit(start + d * away - elbow)
        turned = look(up, bend if front else -bend) @ rx(-90)
        self.turn(upper, turned)
        self.turn(lower, turn_to(up, low) @ turned)

    def arm(self, side, hand, hint):
        s = tag(side)
        start = self.world(bone['Arm' + s])[0]
        hand = np.asarray(hand, float)
        wrist = hand - unit(hand - start) * 0.066
        self.solve('Arm' + s, 'Forearm' + s, wrist, hint, (0.265, 0.245), False)

    def leg(self, side, foot, hint, pitch):
        s = tag(side)
        self.solve('Leg' + s, 'Shin' + s, foot, hint, (0.37, 0.34), True)
        self.turn('Foot' + s, rx(pitch))

    def shoulder(self, side): return self.world(bone['Arm' + tag(side)])[0]

    def settle(self):
        for joint, limb, outward, swell in (('ShoulderL', 'ArmL', (-0.55, 0, 0.2), 0.28), ('ShoulderR', 'ArmR', (0.55, 0, 0.2), 0.28), ('ThighL', 'LegL', (0, 0, 0.55), 0), ('ThighR', 'LegR', (0, 0, 0.55), 0)):
            i, k = bone[joint], bone[limb]
            turn, down = self.rot[k], np.array((0, -1.0, 0))
            d = turn @ down
            open_ = min(1, max(0, (1 - d @ down) * 0.5))
            twist = turn_to(down, d).T @ turn
            angle = math.degrees(math.atan2(twist[0, 2], twist[0, 0]))
            half = unit(down + d + np.array(outward) * open_ * open_)
            t = min(1, max(0, (open_ - 0.4) / 0.5))
            raised = swell * t * t * (3 - 2 * t)
            self.pos[i] = self.pos[k] + np.array((0, raised * 0.12, 0))
            self.scale[i] = 1 + raised
            self.rot[i] = turn_to(down, half) @ ry(angle * 0.5 * (1 - open_))
        return self

    def matrices(self):
        out = np.zeros((bone_count, 3, 4))
        rest = np.zeros((bone_count, 3))
        rots, places = [None] * bone_count, [None] * bone_count
        for i in range(bone_count):
            j = parents[i]
            rest[i] = self.local[i] + (rest[j] if j >= 0 else 0)
            if j < 0: rots[i], places[i] = self.rot[i], self.pos[i]
            else: rots[i], places[i] = rots[j] @ self.rot[i], places[j] + rots[j] @ self.pos[i]
            m = rots[i] * self.scale[i]
            out[i, :, :3] = m
            out[i, :, 3] = places[i] - m @ rest[i]
        return out


def curl(p, side, fingers, tips, index, index_tip):
    s = tag(side)
    for name, v in (('Fingers', fingers), ('Tips', tips), ('Index', index), ('IndexTip', index_tip)): p.rot[bone[name + s]] = rz(-side * v)


def free_hand(p, side, swing, sprint=0.0, crouch=0.0, spread=0.085):
    reach = 0.51 * 0.965 + 0.066
    r = reach * mix(1, 0.78, max(sprint, crouch * 0.6))
    a = math.radians(swing)
    return p.shoulder(side) + (side * spread, -math.cos(a) * r, math.sin(a) * r + crouch * 0.1 + sprint * 0.06)


bend_right, bend_left = np.array((0.25, -0.25, -1)), np.array((-0.25, -0.25, -1))


def make_pose(name, kind=0):
    p = Pose(kind)
    hips, torso, head = bone['Hips'], bone['Torso'], bone['Head']
    legs = lambda side: float(p.local[bone['Leg' + tag(side)], 0])
    if name == 'repouso': return p
    if name == 'parado':
        for side in (-1, 1):
            p.arm(side, free_hand(p, side, 2), (side * 0.25, -0.25, -1))
            p.leg(side, (legs(side) + side * 0.02, 0.09, 0.02), (side * 0.12, 0, 1), 0)
            curl(p, side, 14, 16, 12, 14)
    elif name in ('correndo', 'correndo2', 'andando'):
        run = name != 'andando'
        s = 1 if run else 0
        flip = -1 if name == 'correndo2' else 1
        lean = 12 if run else 4
        p.pos[hips] += (0, -0.06 * s, 0)
        p.rot[torso] = euler(lean)
        p.rot[head] = euler(-lean * 0.85)
        for side in (-1, 1):
            swing = side * flip * (50 if run else 26)
            p.arm(side, free_hand(p, side, swing, s), (side * 0.25, -0.25, -1))
            curl(p, side, 48, 58, 44, 54)
            ahead = -side * flip
            half = 0.38 * 2 * 0.5 if run else 0.52 * 1.3 * 0.5
            if ahead > 0: p.leg(side, (legs(side) + side * 0.02, 0.1, 0.02 + half), (side * 0.12, 0, 1), -13)
            else: p.leg(side, (legs(side) + side * 0.02, 0.16 + 0.12 * s, 0.02 - half), (side * 0.12, 0, 1), 36)
    elif name in ('agachado', 'agachado_mirando'):
        p.pos[hips] += (0, -0.4, 0)
        p.rot[torso] = euler(16)
        p.rot[head] = euler(-13)
        for side in (-1, 1):
            p.leg(side, (legs(side) + side * 0.06, 0.09 if side < 0 else 0.13, 0.02 + (0.07 if side < 0 else -0.09)), (side * 0.12, 0, 1), 0 if side < 0 else 25)
        if name == 'agachado': [p.arm(side, free_hand(p, side, 2, 0, 1), (side * 0.25, -0.25, -1)) for side in (-1, 1)]
        else: rifle(p)
    elif name == 'mirando':
        p.rot[torso] = euler(2, 32, 0)
        p.rot[head] = euler(0, -29, 7)
        for side in (-1, 1): p.leg(side, (legs(side) + side * 0.02, 0.09, 0.02), (side * 0.12, 0, 1), 0)
        rifle(p)
    elif name == 'deitado':
        p.pos[hips] = np.array((0, 0.16, -0.42))
        p.rot[hips] = euler(82)
        p.rot[torso] = euler(-6)
        p.rot[head] = euler(-72)
        chest = (p.shoulder(-1) + p.shoulder(1)) / 2 + (0.09, -0.015, 0.05)
        p.arm(1, (chest[0] + 0.15, 0.034, chest[2] + 0.34), (1, -0.62, -0.25))
        p.arm(-1, (chest[0] - 0.33, 0.034, chest[2] + 0.34), (-1, -0.62, -0.25))
        for side in (-1, 1): p.leg(side, (side * 0.155, 0.095, -1.12), (side * 0.32, -1, 0), 152)
    elif name == 'sentado':
        p.rot[hips] = euler(-8)
        p.rot[torso] = euler(-6)
        p.rot[head] = euler(8)
        for side in (-1, 1):
            p.leg(side, (side * 0.15, 0.48, 0.55), (side * 0.5, 1, 0.35), 0)
            p.arm(side, (side * 0.16, 1.1, 0.46), (side * 0.75, -0.8, -0.25))
            curl(p, side, 58, 66, 60, 62)
    elif name == 'nadando':
        frame = euler(72)
        p.rot[hips] = frame
        p.pos[hips] = np.array((0, 1.2, 0)) - frame @ np.array((0, 0.68, 0)) + (0, 0.2, 0)
        p.rot[torso] = euler(-5)
        p.rot[head] = euler(-60)
        for side, hand in ((-1, (-0.34, 0.28, 0.1)), (1, (0.34, 0.28, 0.1))): p.arm(side, p.shoulder(side) + frame @ np.array(hand), frame @ np.array((side, -0.15, -0.45)))
        for side in (-1, 1):
            hip = p.world(bone['Leg' + tag(side)])[0]
            p.leg(side, hip + frame @ np.array((side * 0.24, -0.52, 0.08)), frame @ np.array((side * 0.7, 0, 1)), 134)
    elif name == 'bracos_altos':
        for side in (-1, 1):
            p.arm(side, p.shoulder(side) + (side * 0.12, 0.5, 0.08), (side, 0, 0.2))
            p.leg(side, (legs(side) + side * 0.02, 0.09, 0.02), (side * 0.12, 0, 1), 0)
    return p.settle()


def rifle(p):
    chest = (p.shoulder(-1) + p.shoulder(1)) / 2 + (0.09, -0.015, 0.05)
    grip = chest + (0.06, 0.07, 0.24)
    p.arm(1, grip, (0.75, -0.55, -0.2))
    p.arm(-1, grip + (-0.004, -0.02, 0.27), (-0.3, -0.9, 0))
    curl(p, 1, 58, 66, 30, 34)
    curl(p, -1, 40, 46, 34, 42)


def skinned(points, normals, weights, matrices):
    m = np.tensordot(weights / weights.sum(1, keepdims=True), matrices, (1, 0))
    return np.einsum('nij,nj->ni', m[:, :, :3], points) + m[:, :, 3], unit(np.einsum('nij,nj->ni', m[:, :, :3], normals)) if normals is not None else None


groups = ['Body', 'Face', 'Hair', 'HairUnderHat', 'Beard', 'Hat', 'Glasses', 'Mask', 'Shirt', 'Vest', 'Backpack', 'Pants', 'Relic', 'Gear', 'EyeRight', 'EyeLeft', 'Brows', 'Nose', 'Mouth', 'Ears', 'EarsUnderHat', 'HairUnderFlaps', 'BeardUnderCloth', 'BeardUnderGas', 'FootRight', 'FootLeft', 'SockRight', 'SockLeft', 'Underwear', 'Earrings', 'Piercing', 'FaceGear', 'Necklace', 'WristRight', 'WristLeft', 'Ring', 'ViewArmRight', 'ViewArmLeft', 'ViewWristRight', 'ViewWristLeft', 'ViewRing', 'ViewCuffRight', 'ViewCuffLeft', 'Straps']
kind_of = np.dtype([('p', '<i2', 3), ('n', 'i1', 3), ('uv', '<u2', 2), ('b', 'u1', 4), ('w', 'u1', 4)])


def load_library():
    data = open(library_path, 'rb').read()
    at = 4
    for _ in range(3): at += 4 + struct.unpack_from('<i', data, at)[0] * 12
    total = struct.unpack_from('<i', data, at)[0]
    at += 4
    out = {}
    for i in range(total):
        group, variant, vertices, indices, offset = struct.unpack_from('<BBiii', data, at + i * 14)
        if group >= len(groups): continue
        rows = np.frombuffer(data, kind_of, vertices, offset)
        tris = np.frombuffer(data, '<u2', indices, offset + vertices * 21).reshape(-1, 3).astype(int)
        weights = np.zeros((vertices, bone_count))
        for k in range(4): np.add.at(weights, (np.arange(vertices), rows['b'][:, k]), rows['w'][:, k] / 255.0)
        weights /= np.maximum(1e-6, weights.sum(1, keepdims=True))
        out[groups[group], variant] = dict(p=rows['p'] / 12000.0, n=unit(rows['n'].astype(float)), uv=rows['uv'] / 65535.0 * (1024, 768), w=weights, t=tris)
    return out


def slot_of(uv):
    u, v = uv
    if u >= 896 and 384 <= v < 512: return int((v - 384) // 8) * 16 + int((u - 896) // 8)
    if u >= 896 and v >= 512: return 'cabelo' if v < 640 else 'barba'
    if v < 384: return 'cabeca' if u < 512 else 'tronco'
    return ('bracoR', 'bracoL', 'pernaR', 'pernaL')[min(3, int(u // 224))]


def region_along(name, uv):
    low, high, y0 = {'tronco': (0.7, 1.4, 0), 'bracoR': (-0.17, 0.55, 384), 'bracoL': (-0.17, 0.55, 384), 'pernaR': (-0.2, 0.76, 384), 'pernaL': (-0.2, 0.76, 384), 'cabeca': (1.36, 1.86, 0)}[name]
    return low + (uv[1] - y0 - 4) / 376.0 * (high - low)


def slots():
    text = open(os.path.join(root, 'Assets/Ilhado/Scripts/Player/CharacterLook.cs'), encoding='utf8').read()
    more = open(os.path.join(root, 'Assets/Ilhado/Scripts/Player/CharacterLookOutfits.cs'), encoding='utf8').read()
    core = open(os.path.join(root, 'Assets/Ilhado/Scripts/Core/Palette.cs'), encoding='utf8').read()
    swatches = re.findall(r'\b([A-Za-z]\w*)\b', re.search(r'enum Swatch\s*\{(.*?)\}', core, re.S).group(1))
    values = [tuple(map(int, c)) for c in re.findall(r'new Color32\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)', core.split('colors', 1)[1])]
    palette = dict(zip(swatches, values))
    listed = lambda label, source: re.search(label + r'\s*=\s*\{(.*?)\};', source, re.S).group(1)
    colors = {}
    for i, name in enumerate(re.findall(r'Swatch\.(\w+)', listed('fixedSwatches', text))): colors[64 + i] = palette[name]
    for i, name in enumerate(re.findall(r'Swatch\.(\w+)', listed('gearSwatches', text))): colors[200 + i] = palette[name]
    for i, c in enumerate(re.findall(r'\((\d+), (\d+), (\d+)', listed('extraColors', text))): colors[160 + i] = tuple(map(int, c))
    for i, c in enumerate(re.findall(r'\((\d+), (\d+), (\d+)', listed('outfitColors', more))): colors[128 + i] = tuple(map(int, c))
    names = {n: int(v) for n, v in re.findall(r'public const int (\w+) = (\d+);', text) if 54 < int(v) < 256}
    names.update({n: 128 + int(v) for n, v in re.findall(r'public const int (\w+) = firstOutfit \+ (\d+);', more)})
    names.update({n: int(v) for n, v in re.findall(r'public const int (\w+) = (\d+);', more) if n != 'firstOutfit'})
    return names, colors
