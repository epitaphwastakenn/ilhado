from BICHOS_kit import *

bone_names = ['Rig', 'Hips', 'Torso', 'Head', 'Eyes', 'Ponytail', 'ArmL', 'ForearmL', 'HandL', 'ArmR', 'ForearmR', 'HandR', 'LegL', 'ShinL', 'FootL', 'LegR', 'ShinR', 'FootR']
column = np.array([
    (0.745, 0.222, 0.142, 2.4, 0), (0.8, 0.228, 0.152, 2.6, 0), (0.86, 0.234, 0.16, 2.7, -0.002), (0.925, 0.229, 0.16, 2.7, 0.004), (0.955, 0.226, 0.161, 2.7, 0.007), (1.0, 0.222, 0.164, 2.7, 0.012),
    (1.07, 0.222, 0.167, 2.7, 0.016), (1.15, 0.224, 0.164, 2.7, 0.016), (1.215, 0.232, 0.156, 2.7, 0.01), (1.282, 0.252, 0.147, 2.7, 0.002), (1.338, 0.238, 0.133, 2.6, -0.004), (1.368, 0.15, 0.112, 2.3, -0.01),
    (1.392, 0.094, 0.088, 2, -0.006), (1.402, 0.172, 0.15, 2.4, 0.012), (1.418, 0.204, 0.182, 2.55, 0.012), (1.44, 0.224, 0.202, 2.7, 0.012), (1.472, 0.2375, 0.2155, 2.8, 0.0115), (1.51, 0.244, 0.222, 2.9, 0.01),
    (1.6, 0.248, 0.226, 3, 0.006), (1.69, 0.244, 0.222, 3, 0), (1.728, 0.2362, 0.2162, 2.9, -0.002), (1.76, 0.224, 0.206, 2.8, -0.004), (1.787, 0.2055, 0.1885, 2.7, -0.006), (1.808, 0.182, 0.166, 2.6, -0.008),
    (1.826, 0.1512, 0.1378, 2.45, -0.009), (1.841, 0.1045, 0.0952, 2.3, -0.01), (1.851, 0.01, 0.01, 2.2, -0.01)])
arm_rings = [((0.2568, 1.2715, 0), 0.0658, 0.0955), ((0.2793, 1.2621, 0), 0.072, 0.0915), ((0.2987, 1.247, 0), 0.0753, 0.0885), ((0.3122, 1.226, 0), 0.077, 0.0865), ((0.3171, 1.2, 0), 0.0785, 0.0855), ((0.3172, 1.166, 0), 0.0785, 0.0845), ((0.316, 1.125, 0), 0.0775, 0.082), ((0.313, 1.062, 0), 0.0745, 0.0775), ((0.31, 0.98, 0), 0.07, 0.072), ((0.31, 0.912, 0.003), 0.0635, 0.066), ((0.31, 0.843, 0.002), 0.049, 0.0535), ((0.31, 0.787, 0.001), 0.0385, 0.0455), ((0.3075, 0.706, 0.004), 0.036, 0.06)]
leg_rings = [((0.126, 0.72, 0), 0.116, 0.12), ((0.131, 0.62, 0), 0.113, 0.116), ((0.134, 0.53, 0.005), 0.104, 0.106), ((0.135, 0.43, 0.009), 0.096, 0.098), ((0.136, 0.305, -0.008), 0.0945, 0.0985), ((0.1355, 0.205, -0.0065), 0.0805, 0.0835), ((0.135, 0.08, 0), 0.072, 0.075)]


def smooth(a, b, v):
    t = np.clip((np.asarray(v, float) - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def section(y, head):
    rows = column[13:] if head else column[:12]
    return [float(np.interp(y, rows[:, 0], rows[:, k])) for k in range(1, 5)]


def around(angle, y, lift=0.0, head=False):
    w, d, q, o = section(y, head)
    s, c = math.sin(math.radians(angle)), math.cos(math.radians(angle))
    shape = lambda v: math.copysign(abs(v) ** (2 / q), v)
    return np.array((shape(s) * (w + lift), y, o + shape(c) * (d + lift)))


def outward(angle, y, head=False):
    a, b = around(angle + 1, y, 0, head), around(angle - 1, y, 0, head)
    up = around(angle, y + 0.004, 0, head) - around(angle, y - 0.004, 0, head)
    n = unit(np.cross(up, a - b))
    return n if n @ (around(angle, y, 0, head) - np.array((0, y, 0))) > 0 else -n


def arm_at(y):
    ys = [r[0][1] for r in arm_rings][::-1]
    return np.array([np.interp(y, ys, [r[0][k] for r in arm_rings][::-1]) for k in range(3)]), float(np.interp(y, ys, [r[1] for r in arm_rings][::-1])), float(np.interp(y, ys, [r[2] for r in arm_rings][::-1]))


def leg_at(y):
    ys = [r[0][1] for r in leg_rings][::-1]
    return np.array([np.interp(y, ys, [r[0][k] for r in leg_rings][::-1]) for k in range(3)]), float(np.interp(y, ys, [r[1] for r in leg_rings][::-1])), float(np.interp(y, ys, [r[2] for r in leg_rings][::-1]))


def blend(weights, bone, amount):
    out = {k: v * (1 - amount) for k, v in weights.items()}
    out[bone] = out.get(bone, 0) + amount
    return out


def torso_skin(p, arm=0.3, leg=0.42, leg_top=0.86, leg_low=0.72):
    p = np.asarray(p, float)
    x, y = p[:, 0], p[:, 1]
    up = smooth(0.875, 1.03, y)
    out = {'Hips': 1 - up, 'Torso': up}
    for side, tag in ((-1, 'L'), (1, 'R')):
        mine = (x * side > 0).astype(float)
        out = blend(out, 'Arm' + tag, mine * smooth(0.17, 0.25, np.abs(x)) * smooth(1.14, 1.25, y) * arm)
        out = blend(out, 'Leg' + tag, mine * (1 - smooth(leg_low, leg_top, y)) * smooth(0.02, 0.14, np.abs(x)) * leg)
    return out


def arm_skin(p):
    p = np.asarray(p, float)
    y = p[:, 1]
    out = {}
    for side, tag in ((-1, 'L'), (1, 'R')):
        mine = (p[:, 0] * side > 0).astype(float)
        low = 1 - smooth(0.98, 1.08, y)
        hand = 1 - smooth(0.775, 0.81, y)
        shoulder = smooth(1.2, 1.33, y) * 0.35
        out['Arm' + tag] = mine * (1 - low) * (1 - shoulder)
        out['Forearm' + tag] = mine * low * (1 - hand)
        out['Hand' + tag] = mine * hand
        out['Torso'] = out.get('Torso', 0) + mine * (1 - low) * shoulder
    return out


def leg_skin(p):
    p = np.asarray(p, float)
    y = p[:, 1]
    out = {}
    for side, tag in ((-1, 'L'), (1, 'R')):
        mine = (p[:, 0] * side > 0).astype(float)
        low = 1 - smooth(0.38, 0.48, y)
        foot = 1 - smooth(0.085, 0.13, y)
        out['Leg' + tag] = mine * (1 - low)
        out['Shin' + tag] = mine * low * (1 - foot)
        out['Foot' + tag] = mine * foot
    return out


def shell(pile, angles, heights, lift, color, skin, thickness=0.012, head=False, back=None, smoothness=60):
    rows = []
    for a in angles:
        row = []
        for y in heights(a) if callable(heights) else heights:
            grow = lift(a, y) if callable(lift) else lift
            row.append(around(a, y, grow, head))
        rows.append(row)
    return pile.sheet(rows, color, skin, thickness, smoothness, back)


def band(pile, y, lift, half, color, skin=None, head=False, tilt=0.0, sides=28, thickness=0.012):
    path = []
    for i in range(sides + 1):
        a = -180 + 360 * i / sides
        path.append(around(a, (y(a) if callable(y) else y) + tilt * math.cos(math.radians(a)), lift, head))
    rows = [[q - (0, half, 0), q + (0, half, 0)] for q in path]
    return pile.sheet(rows[::-1], color, skin or torso_skin, thickness, 60)


def cuff(pile, side, y0, y1, grow0, grow1, color, limb='arm', sides=14, thickness=0.01, steps=2):
    at = arm_at if limb == 'arm' else leg_at
    rows = []
    for i in range(sides + 1):
        a = math.tau * i / sides * (1 if side > 0 else -1)
        row = []
        for k in range(steps + 1):
            t = k / steps
            y = y0 + (y1 - y0) * t
            c, w, d = at(y)
            g = grow0 + (grow1 - grow0) * t
            row.append((side * (c[0] + math.sin(a) * (w + g) * side * side), y, c[2] + math.cos(a) * (d + g)))
        rows.append(row)
    rows = rows if (y1 - y0) * side < 0 else rows[::-1]
    return pile.sheet(rows, color, arm_skin if limb == 'arm' else leg_skin, thickness, 60)


def mannequin(shirt, pants, skin='Skin', shoes='Leather'):
    pile = Pile()

    def loft(rings, color, sides=24):
        points = [p for ring in rings for p in ring]
        faces = []
        for i in range(len(rings) - 1):
            for s in range(sides):
                a, b = i * sides + s, i * sides + (s + 1) % sides
                faces += [(a, b + sides, b), (a, a + sides, b + sides)]
        pile.raw(points, faces, color, 'Rig', 70)

    loft([[around(360 * s / 24, y, 0) for s in range(24)] for y in column[3:12, 0]], shirt)
    loft([[around(360 * s / 24, y, 0) for s in range(24)] for y in column[:4, 0]], pants)
    loft([[around(360 * s / 24, y, 0, True) for s in range(24)] for y in column[13:, 0]], skin)
    for side in (-1, 1):
        for rings, tone in ((arm_rings[:11], shirt), (arm_rings[10:], skin), (leg_rings[:6], pants), (leg_rings[5:], shoes)):
            rows = [[(side * c[0] + math.sin(math.tau * s / 14) * w, c[1], c[2] + math.cos(math.tau * s / 14) * d) for s in range(14)] for c, w, d in rings]
            loft(rows[::-1], tone, 14)
        pile.sphere((side * 0.135, 0.05, 0.07), (0.08, 0.05, 0.135), shoes, 'Rig', None, 5, 10)
        pile.sphere((side * 0.085, 1.585, 0.222), (0.026, 0.04, 0.012), 'EyeBlack', 'Rig', None, 4, 8)
    return pile


class Gear(Model):
    def __init__(self, name):
        super().__init__(name)
        for n in bone_names: self.bones[n] = (np.zeros(3), None)

    def finish(self, body, zoom=1.0, angles=(25, 90, 205, 0), pitch=8, size=560):
        made = self.build()
        export('BICHOS/' + self.name, [o for o in made if o.type == 'MESH'])
        ghost = Model.__new__(Model)
        ghost.name, ghost.bones, ghost.parts = 'corpo', {'Rig': (np.zeros(3), None)}, [('Manequim', body, None)]
        ghost.build()
        if '-sem' in sys.argv: return
        preview(root.replace('\\', '/') + '/shots/m/' + self.name + '.png', angles, pitch, size, None, zoom)
