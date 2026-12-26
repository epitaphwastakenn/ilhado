import TRAJE_corpo as B
from TRAJE_corpo import *

plain = dict(shoulder=0, chestWide=0, waistWide=0, hipWide=0, chestFront=0, bellyFront=0, backOut=0, hipBack=0, upperArm=1, lowerArm=1, thigh=1, calf=1, neck=1, legOut=0, pecs=0, bust=0)

def lerp(a, b, t): return a + (b - a) * t


def body_of(kind, look):
    b = dict(plain, **B.body_shapes[kind])
    if look == 0: return b
    slim = lambda v, k: 1 + (v - 1) * k
    if look == 1:
        bust = {1: 0.023, 4: 0.037, 5: 0.034, 6: 0.036}.get(kind, 0.03)
        return dict(shoulder=b['shoulder'] * 0.75 - 0.037, chestWide=b['chestWide'] * 0.7 - 0.125, waistWide=b['waistWide'] * 0.85 - 0.185, hipWide=b['hipWide'] * 0.85 + 0.055, chestFront=b['chestFront'] * 0.5 - 0.004, bellyFront=b['bellyFront'] * 0.75 - 0.012, backOut=b['backOut'] * 0.5 - 0.016, hipBack=b['hipBack'] * 0.8 + 0.013, upperArm=slim(b['upperArm'], 0.75) * 0.8, lowerArm=slim(b['lowerArm'], 0.75) * 0.83, thigh=slim(b['thigh'], 0.9) * 1.02, calf=slim(b['calf'], 0.85) * 0.87, neck=slim(b['neck'], 0.5) * 0.82, legOut=b['legOut'] * 0.7 + 0.004, pecs=0, bust=bust)
    return dict(shoulder=b['shoulder'] * 0.85 - 0.015, chestWide=b['chestWide'] * 0.82 - 0.052, waistWide=b['waistWide'] * 0.88 - 0.07, hipWide=b['hipWide'] * 0.9 + 0.022, chestFront=b['chestFront'] * 0.75 - 0.003, bellyFront=b['bellyFront'] * 0.9 - 0.006, backOut=b['backOut'] * 0.75 - 0.007, hipBack=b['hipBack'] * 0.9 + 0.005, upperArm=slim(b['upperArm'], 0.85) * 0.92, lowerArm=slim(b['lowerArm'], 0.85) * 0.93, thigh=slim(b['thigh'], 0.92) * 1.01, calf=slim(b['calf'], 0.9) * 0.94, neck=slim(b['neck'], 0.75) * 0.92, legOut=b['legOut'] * 0.85 + 0.002, pecs=b['pecs'] * 0.4, bust=b['bust'])


faces = [dict(), dict(jaw=-0.075, cheek=-0.015, temple=-0.005, soft=0.016, chinDown=0.004), dict(jaw=-0.035, cheek=-0.005, soft=0.007)]


class Shape:
    def __init__(self, kind=0, look=0, old=False):
        self.kind, self.look, self.old = kind, look, old
        self.b = body_of(kind, look)
        self.f = faces[look]

    def clean(self, p):
        x, y, z = p.T
        a = np.abs(x)
        half = np.where(y < 0.745, lerp(0.242, 0.222, np.clip((y - 0.7) / 0.045, 0, 1)), lerp(0.222, 0.234, np.clip((y - 0.745) / 0.115, 0, 1)))
        spare = np.clip(1 - (a - half - 0.016) / 0.03, 0, 1) * (1 - smooth(0.17, 0.22, np.abs(z)))
        push = 0.0215 * smooth(0.697, 0.748, y) * (1 - smooth(0.735, 0.9, y)) * smooth(0.06, 0.2, a) * spare
        front = np.clip(z / 0.06, 0, 1)
        thigh = 0.009 * bell(y, 0.695, 0.055) * smooth(0.03, 0.09, a) * (1 - smooth(0.15, 0.24, a)) * front
        web = 0.026 * bell(y, 0.7, 0.036) * bell(a, 0, 0.05) * front * np.clip(1 - (z - 0.06) / 0.035, 0, 1)
        inside = ((y > 0.55) & (y < 0.92))[:, None]
        return np.where(inside, np.stack((x + np.sign(x) * push, y, z + thigh + web), 1), p)

    def torso(self, p):
        b = self.b
        x, y, z = p.T
        chest = smooth(1.07, 1.21, y) * (1 - smooth(1.32, 1.375, y))
        waist, belly = bell(y, 1.03, 0.105), bell(y, 1.015, 0.13)
        hip = np.where(y < 0.835, 1.0, bell(y, 0.835, 0.105))
        front, back, across = np.clip(z / 0.15, 0, 1), np.clip(-z / 0.15, 0, 1), np.abs(x)
        tx = x * (1 + b['chestWide'] * chest + b['waistWide'] * waist + b['hipWide'] * hip)
        tz = z + front * (b['chestFront'] * chest + b['bellyFront'] * belly) - back * (b['backOut'] * (chest + waist * 0.6) + b['hipBack'] * hip)
        tz = tz + front * b['pecs'] * bell(across, 0.105, 0.075) * bell(y, 1.24, 0.055)
        tz = tz + front * b['bust'] * (1 - smooth(0.055, 0.185, across)) * (1 - 0.2 * bell(across, 0, 0.04)) * bell(y, 1.2, np.where(y > 1.2, 0.078, 0.058))
        if b['hipBack'] > 0: tz = tz - back * b['hipBack'] * 0.6 * bell(across, 0.095, 0.06) * bell(y, 0.82, np.where(y < 0.82, 0.085, 0.06))
        q = np.stack((tx, y, tz), 1)
        low = 1 - smooth(0.64, 0.86, y)
        side = np.where(x < 0, -1.0, 1.0)
        leg = self.limb(p, side)
        near = smooth(0, 0.05, across)
        leg[:, 0] = x + (leg[:, 0] - x) * near
        q = q + (leg - q) * low[:, None]
        return self.neck(q)

    def neck(self, p):
        x, y, z = p.T
        radius = np.hypot(x, z)
        amount = (self.b['neck'] - 1) * smooth(1.34, 1.372, y) * (1 - smooth(1.384, 1.399, y)) * (1 - smooth(0.15, 0.2, radius))
        return np.stack((x * (1 + amount), y, z * (1 + amount)), 1)

    def arm(self, p, side):
        b = self.b
        y = p[:, 1]
        scale = lerp(b['lowerArm'], b['upperArm'], smooth(0.98, 1.1, y))
        scale = np.where(y < 0.8, lerp(1 + (b['lowerArm'] - 1) * 0.4, scale, smooth(0.755, 0.8, y)), scale)
        c = np.stack((np.full_like(y, side * 0.313), np.minimum(y, 1.21), np.full_like(y, 0.001)), 1)
        return c + (p - c) * scale[:, None] + (side * b['shoulder'], 0, 0)

    def limb(self, p, side):
        b = self.b
        x, y, z = p.T
        scale = lerp(b['calf'], b['thigh'], smooth(0.34, 0.58, y))
        scale = np.where(y < 0.16, lerp(1 + (b['calf'] - 1) * 0.35, scale, smooth(0.09, 0.16, y)), scale)
        off = x - side * 0.135
        inner = np.where(off * side < 0, 1 + (scale - 1) * 0.35, scale)
        return np.stack((side * 0.135 + off * inner + side * b['legOut'], y, z * scale), 1)

    def leg(self, p, side):
        high = smooth(0.6, 0.7, p[:, 1])[:, None]
        return lerp(self.limb(p, side), self.torso(p), high)

    def head(self, p):
        f = dict(jaw=0, cheek=0, temple=0, chinDown=0, chinForward=0, puff=0, soft=0)
        f.update(self.f)
        x, y, z = p.T
        jaw, cheek, temple = smooth(1.36, 1.42, y) * (1 - smooth(1.455, 1.55, y)), bell(y, 1.53, 0.075), bell(y, 1.685, 0.085)
        front, across = np.clip((z + 0.03) / 0.22, 0, 1), np.abs(x)
        nx = x * (1 + f['jaw'] * jaw + f['cheek'] * cheek + f['temple'] * temple)
        narrow = bell(across, 0, 0.125)
        ny = y - f['chinDown'] * front * front * (1 - smooth(1.41, 1.545, y)) * (0.45 + 0.55 * narrow) * smooth(1.3, 1.4, y)
        nz = z + f['chinForward'] * front * narrow * bell(y, 1.43, 0.055)
        corner = f['soft'] * smooth(0.1, 0.24, across) * np.clip(z / 0.16, 0, 1) * smooth(1.38, 1.42, y) * (1 - smooth(1.47, 1.6, y))
        nx, nz = nx - np.sign(x) * corner * 0.8, nz - corner
        return self.neck(np.stack((nx, ny, nz), 1))

    def point(self, p, w):
        g = lambda k: w[:, groups_of[k]].sum(1)[:, None]
        body = g('torso') + g('legL') + g('legR')
        q = p + (self.clean(p) - p) * body
        if self.kind == 0 and self.look == 0: return q
        out = q + (self.torso(q) - q) * g('torso') + (self.head(q) - q) * w[:, [3, 4, 5]].sum(1)[:, None]
        for side in (-1, 1): out = out + (self.arm(q, side) - q) * g('arm' + tag(side)) + (self.leg(q, side) - q) * g('leg' + tag(side))
        return out

    def apply(self, points, normals, weights):
        if self.old: return self.turned(points, normals, weights, lambda p, w: B.morph(p, w, self.kind)) if self.kind else (points, normals)
        p, n = self.turned(points, normals, weights, self.point)
        x, y, z = points.T
        body = weights[:, groups_of['torso'] + groups_of['legL'] + groups_of['legR']].sum(1)
        calm = 0.85 * bell(y, 0.715, 0.045) * bell(x, 0, 0.075) * body * smooth(0, 0.45, np.abs(n[:, 2]))
        n = unit(lerp(n, unit(np.stack((x * 1.2, np.full_like(y, -0.1), np.where(n[:, 2] < 0, -1.0, 1.0)), 1)), calm[:, None]))
        return p, n

    def turned(self, p, n, w, move):
        along = np.where((np.abs(n[:, 1]) < 0.9)[:, None], np.stack((-n[:, 2], np.zeros(len(n)), n[:, 0]), 1), np.stack((np.zeros(len(n)), n[:, 2], -n[:, 1]), 1))
        along = unit(along) * 0.004
        other = np.cross(n, along)
        moved = move(p, w)
        out = np.cross(move(p + along, w) - moved, move(p + other, w) - moved)
        size = np.linalg.norm(out, axis=1)
        return moved, np.where((size > 1e-9)[:, None], out / np.maximum(size, 1e-12)[:, None], n)

    def joints(self):
        local = bone_local.copy()
        shift = dict(self.b)
        for side in (-1, 1):
            for n in ('Arm', 'Shoulder'): local[bone[n + tag(side)], 0] += side * shift['shoulder']
            for n in ('Leg', 'Thigh'): local[bone[n + tag(side)], 0] += side * shift['legOut']
        return local


def posed(name, shape):
    kept = B.rest_joints
    B.rest_joints = lambda kind=0: shape.joints()
    try: return make_pose(name, 0).matrices()
    finally: B.rest_joints = kept
