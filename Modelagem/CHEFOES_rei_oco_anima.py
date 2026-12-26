import struct
from CHEFOES_rei_oco import *
import CHEFOES_rei_oco as modelo

fps = 30
root_ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
hipRest = Vector((0, 4.75 - lower + rise, 0))
chestUp = Vector((0, 5.3 + rise, 0)) - hipRest
upperArm, foreArm, thigh, shin = elbowDrop, wristDrop, kneeDrop, ankleDrop
gripSeat = Vector((0, -0.72, 0.3))

calm = dict(hip=(0, 0, 0), hipR=(0, 0, 0), chest=(0, 0, 0), chestR=(0, 0, 0), headR=(0, 0, 0), crown=(0, 0, 0), crownR=(0, 0, 0), grip=(0, 5, 2), blade=(0, -1, 0), flat=(0, 0, 1), right=1.0, left=0.0, rightAt=0.3, leftAt=-0.7, handR=(3.2, 4.2, 0.6), fingersR=(0, -1, 0.1), palmR=(-1, 0, 0), handL=(-3.3, 4.1, 0.5), fingersL=(0, -1, 0.1), palmL=(1, 0, 0), poleR=(0.7, -0.35, -0.7), poleL=(-0.7, -0.35, -0.7), footL=(-1.25, 0, 0.25), footR=(1.25, 0, -0.1), toeL=(-8, 0), toeR=(10, 0), curlL=0.35, curlR=1.0, flame=1.0, loose=0.0, ember=1.0)
directions = {'blade', 'flat', 'fingersR', 'palmR', 'fingersL', 'palmL', 'poleR', 'poleL'}


def ease(kind, t):
    if kind == 'lin': return t
    if kind == 'in': return t ** 2.4
    if kind == 'in3': return t ** 3.4
    if kind == 'out': return 1 - (1 - t) ** 2.4
    if kind == 'out3': return 1 - (1 - t) ** 3.4
    if kind == 'back': return 1 + 2.2 * (t - 1) ** 3 + 1.2 * (t - 1) ** 2
    return t * t * (3 - 2 * t)


def blendField(name, a, c, t):
    if isinstance(a, (int, float)): return a + (c - a) * t
    if name in directions:
        a, c = Vector(a).normalized(), Vector(c).normalized()
        angle = a.angle(c, 0)
        if angle < 1e-4: return c
        if angle > math.pi - 1e-3:
            axis = a.cross(Vector((0.3, 0.2, 1))).normalized()
            return Quaternion(axis, angle * t) @ a
        return (a * math.sin((1 - t) * angle) + c * math.sin(t * angle)) / math.sin(angle)
    return tuple(x + (y - x) * t for x, y in zip(a, c))


def blendPose(a, c, t): return {k: blendField(k, a[k], c[k], t) for k in a}


def frameOf(x, y):
    x = x.normalized()
    y = (y - x * y.dot(x)).normalized()
    z = x.cross(y)
    return Matrix((x, y, z)).transposed().to_4x4()


def swordMatrix(pose):
    y = Vector(pose['blade']).normalized()
    z = Vector(pose['flat'])
    z = (z - y * z.dot(y))
    if z.length < 1e-4: z = y.cross(Vector((1, 0, 0)))
    z.normalize()
    x = y.cross(z)
    return Matrix.Translation(Vector(pose['grip'])) @ Matrix((x, y, z)).transposed().to_4x4()


def limb(start, end, a, c, pole, stretch=True):
    delta = end - start
    d = delta.length
    way = delta / max(d, 1e-5)
    scale = max(1.0, d / ((a + c) * 0.985)) if stretch else 1.0
    a, c = a * scale, c * scale
    d = min(d, (a + c) * 0.9999)
    along = (a * a - c * c + d * d) / (2 * d)
    high = math.sqrt(max(0.0, a * a - along * along))
    side = Vector(pole)
    side = side - way * side.dot(way)
    if side.length < 1e-4: side = Vector((0, 0, -1)) - way * way.dot(Vector((0, 0, -1)))
    side.normalize()
    return start + way * along + side * high, side


def bone(at, toward, spike):
    y = (at - toward).normalized()
    z = -(spike - y * spike.dot(y)).normalized()
    x = y.cross(z)
    return Matrix.Translation(at) @ Matrix((x, y, z)).transposed().to_4x4()


def solve(pose):
    m = {}
    m['Quadril'] = Matrix.Translation(hipRest + Vector(pose['hip'])) @ turn(pose['hipR'])
    m['Peito'] = m['Quadril'] @ Matrix.Translation(chestUp + Vector(pose['chest'])) @ turn(pose['chestR'])
    m['Elmo'] = m['Peito'] @ Matrix.Translation((0, 2.65, 0)) @ turn(pose['headR'])
    m['Coroa'] = m['Elmo'] @ Matrix.Translation(Vector((0, 1.91, 0.05)) + Vector(pose['crown'])) @ turn(pose['crownR'])
    m['Espada'] = swordMatrix(pose)
    for tag, side in sides.items():
        name = 'R' if side > 0 else 'L'
        held = pose['right'] if side > 0 else pose['left']
        joint = m['Peito'] @ Vector((side * shoulder.x, shoulder.y - 5.3, shoulder.z))
        fingers, palm = Vector(pose['fingers' + name]).normalized(), Vector(pose['palm' + name])
        y = -fingers
        z = (palm - y * palm.dot(y)).normalized()
        free = Matrix.Translation(Vector(pose['hand' + name])) @ Matrix((y.cross(z), y, z)).transposed().to_4x4()
        if held > 0.001:
            axis = (m['Espada'].to_3x3() @ Vector((0, 1, 0))).normalized()
            point = m['Espada'] @ Vector((0, pose['rightAt'] if side > 0 else pose['leftAt'], 0))
            toward = joint - point
            if (toward - axis * toward.dot(axis)).length < 0.05: toward = Vector((0, 0, -1))
            grasp = frameOf(axis * side, toward)
            grasp.translation = point - grasp.to_3x3() @ gripSeat
            if held < 0.999:
                p, q = free.translation.lerp(grasp.translation, held), free.to_quaternion().slerp(grasp.to_quaternion(), held)
                grasp = Matrix.Translation(p) @ q.to_matrix().to_4x4()
            free = grasp
        m['Mao' + tag] = free
        wrist = free.translation.copy()
        elbow, spike = limb(joint, wrist, upperArm, foreArm, pose['pole' + name])
        m['Braco' + tag] = bone(joint, elbow, spike)
        reach = (wrist - elbow).length
        m['Antebraco' + tag] = bone(elbow, wrist, spike)
        down = (m['Peito'].to_3x3().inverted() @ (elbow - joint)).normalized()
        lift = Vector((side * 0.26, -1, 0)).normalized().rotation_difference(down)
        m['Ombro' + tag] = m['Peito'] @ Matrix.Translation((side * 2.12, 2.02, -0.05)) @ Quaternion().slerp(lift, 0.42).to_matrix().to_4x4()
        curl = pose['curl' + name]
        m['Dedos' + tag] = free @ Matrix.Translation((0, -0.82, 0.04)) @ turn((-76 * curl, 0, 0))
        m['Pontas' + tag] = m['Dedos' + tag] @ Matrix.Translation((0, -0.42, 0)) @ turn((-82 * curl, 0, 0))
        m['Polegar' + tag] = free @ Matrix.Translation((side * 0.3, -0.3, 0.1)) @ turn((-40 * curl, -side * 52 * curl, 0))
        yaw, pitch = pose['toe' + name]
        sole = Matrix.Translation(Vector(pose['foot' + name])) @ turn((pitch, yaw, 0))
        pivot = Vector((0, 0, 1.3)) if pitch > 0 else Vector((0, 0, -0.5))
        ankle = sole @ Vector((0, 0.5, 0)) if abs(pitch) < 0.01 else Matrix.Translation(Vector(pose['foot' + name])) @ turn((0, yaw, 0)) @ Matrix.Translation(pivot) @ turn((pitch, 0, 0)) @ (Vector((0, 0.5, 0)) - pivot)
        m['Pe' + tag] = Matrix.Translation(ankle) @ turn((pitch, yaw, 0))
        joint = m['Quadril'] @ Vector((side * hip.x, hip.y - 4.75, hip.z))
        pole = turn((0, yaw, 0)) @ Vector((side * 0.12, 0, 1))
        kneeAt, front = limb(joint, ankle, thigh, shin, pole, True)
        m['Coxa' + tag] = bone(joint, kneeAt, -front)
        m['Canela' + tag] = bone(kneeAt, ankle, -front)
    m['Chama'] = m['Elmo'] @ Matrix.Translation((0, 0.5, 0.1))
    m['Brasa'] = m['Peito'] @ Matrix.Translation((0, 0.6, -0.15))
    m['Corrente'] = m['AntebracoE'] @ Matrix.Translation((-0.45, -1.2, -0.32))
    return m


class Clip:
    def __init__(self, name, keys, loop=False, stride=0.0, marks=(), smooth=0.022, base=None, wobble=None):
        self.name, self.loop, self.stride, self.marks = name, loop, stride, marks
        state = dict(calm if base is None else base)
        self.keys = []
        for t, changes, kind in keys:
            state = {**state, **changes}
            self.keys.append((t, state, kind))
        self.seconds = self.keys[-1][0]
        self.wobble = wobble
        count = max(2, int(round(self.seconds * fps)) + 1)
        self.frames = [self.soft(i / (count - 1) * self.seconds, smooth) for i in range(count)]
        self.solved = [solve(p) for p in self.frames]

    def last(self): return self.keys[-1][1]

    def raw(self, t):
        if self.loop: t %= self.seconds
        t = min(max(t, 0), self.seconds)
        for (t0, a, _), (t1, c, kind) in zip(self.keys, self.keys[1:]):
            if t <= t1 + 1e-9: return blendPose(a, c, ease(kind, (t - t0) / max(1e-6, t1 - t0)))
        return self.keys[-1][1]

    def soft(self, t, width):
        pose = self.raw(t)
        if width > 0:
            samples = [(-1.6, 0.16), (-0.8, 0.22), (0, 0.24), (0.8, 0.22), (1.6, 0.16)]
            poses = [(self.raw(t + o * width), w) for o, w in samples]
            made = {}
            for k in pose:
                if isinstance(pose[k], (int, float)): made[k] = sum(p[k] * w for p, w in poses)
                else:
                    total = Vector((0, 0, 0)) if len(pose[k]) == 3 else None
                    if total is None: made[k] = tuple(sum(p[k][i] * w for p, w in poses) for i in range(len(pose[k])))
                    else:
                        for p, w in poses: total += Vector(p[k]) * w
                        made[k] = tuple(total)
            pose = made
        return self.wobble(pose, t) if self.wobble else pose


tracks = ('Quadril', 'Peito', 'Elmo', 'Coroa', 'OmbroE', 'OmbroD', 'BracoE', 'BracoD', 'AntebracoE', 'AntebracoD', 'MaoE', 'MaoD', 'Espada', 'PeE', 'PeD')
channels = ('CanalLuz', 'CanalMao')


def exportClips(clips):
    names = list(tracks) + list(channels)
    out = bytearray(b'ILHA' + struct.pack('<ii', 1, len(names)))

    def text(value):
        raw = value.encode('utf8')
        out.extend(struct.pack('<i', len(raw)) + raw)

    for name in names: text(name)
    out.extend(struct.pack('<i', len(clips)))
    for c in clips:
        text(c.name)
        out.extend(struct.pack('<fifii', c.seconds, int(c.loop), c.stride, len(c.frames), len(c.marks)))
        for t, mark in c.marks:
            out.extend(struct.pack('<f', t))
            text(mark)
        out.extend(struct.pack('<i', len(tracks)))
        for i, name in enumerate(tracks):
            out.extend(struct.pack('<i', i))
            last = None
            for m in c.solved:
                q = m[name].to_quaternion().normalized()
                if last is not None and q.dot(last) < 0: q = -q
                last = q
                out.extend(struct.pack('<4h', *[max(-32767, min(32767, int(round(v * 32767)))) for v in (q.x, q.y, q.z, q.w)]))
        out.extend(struct.pack('<i', len(names)))
        for i, name in enumerate(names):
            out.extend(struct.pack('<i', i))
            for m, pose in zip(c.solved, c.frames):
                point = m[name].translation if i < len(tracks) else (pose['flame'], pose['loose'], pose['ember']) if name == 'CanalLuz' else (pose['curlL'], pose['curlR'], pose['right'])
                out.extend(struct.pack('<3f', *point))
        out.extend(struct.pack('<i', 0))
    path = os.path.join(root_, 'Assets/Ilhado/Modelos/CHEFOES/rei_oco_anima.bytes')
    open(path, 'wb').write(out)
    print('ANIMA rei_oco', len(clips), 'clipes', sum(len(c.frames) for c in clips), 'quadros', len(out) // 1024, 'KB')


def dressPose(m):
    world = dict(m)
    for name, part in b.parts.items():
        if name in world: continue
        world[name] = world[part.parent] @ Matrix.Translation(part.offset())
    for name, (obj, part) in b.objects.items():
        obj.matrix_world = flip @ world[part.name] @ back
    bpy.context.view_layer.update()


def strip(c, count=8, yaw=28, far=25, eye=4.6, look=5.5, lens=44, size=(420, 420), times=None, mood='dia', hide=()):
    paths = []
    a = math.radians(yaw)
    times = times or [c.seconds * i / (count if c.loop else count - 1) for i in range(count)]
    for name, (obj, part) in b.objects.items(): obj.hide_render = part.name in hide
    for i, t in enumerate(times):
        k = min(len(c.frames) - 1, int(round(t * fps)))
        dressPose(c.solved[k])
        paths.append(shoot('tira_%s_%02d' % (c.name, i), (math.sin(a) * far, eye, math.cos(a) * far), (0, look, 0), lens, size, mood))
    return paths


guard = {**calm, 'grip': (0, 6.35, 2.55), 'blade': (0, -1, 0.0), 'flat': (0, 0, 1), 'left': 1.0, 'rightAt': -0.9, 'leftAt': -1.25, 'hip': (0, -0.12, 0), 'chestR': (4, 0, 0), 'headR': (9, 0, 0), 'poleR': (0.95, 0.05, -0.3), 'poleL': (-0.95, 0.05, -0.3), 'footL': (-1.5, 0, 0.2), 'footR': (1.5, 0, 0.2), 'toeL': (-16, 0), 'toeR': (16, 0), 'curlL': 0.9}
ready = {**calm, 'hip': (0, -0.4, 0), 'hipR': (4, -18, 0), 'chestR': (9, -6, 2), 'headR': (4, 22, -2), 'grip': (3.3, 4.35, 0.2), 'blade': (0.42, -0.5, -0.86), 'flat': (0.9, 0, 0.45), 'handL': (-2.85, 4.7, 2.0), 'fingersL': (0.25, -0.55, 0.8), 'palmL': (0.75, -0.5, -0.2), 'footL': (-1.4, 0, 1.1), 'footR': (1.6, 0, -1.05), 'toeL': (-6, 0), 'toeR': (34, 0), 'curlL': 0.45}
reach = {**ready, 'right': 0.0, 'hip': (0, -0.55, 0.1), 'hipR': (4, 6, 0), 'chestR': (4, 10, 0), 'headR': (0, -8, 0), 'grip': (2.0, 6.5, 9.0), 'blade': (0, 0, 1), 'flat': (1, 0, 0), 'handR': (2.35, 8.0, 3.15), 'fingersR': (0.1, 0.72, 0.7), 'palmR': (0, -0.7, 0.72), 'poleR': (0.8, -0.6, -0.3), 'handL': (-3.4, 4.9, -0.4), 'fingersL': (-0.2, -0.9, 0.35), 'palmL': (0.9, -0.2, 0.3), 'footL': (-1.5, 0, 1.3), 'footR': (1.6, 0, -1.2), 'toeR': (30, 0), 'curlR': 0.12, 'curlL': 0.6, 'flame': 1.35}
bowed = {**calm, 'hip': (0.2, -2.35, -0.2), 'hipR': (10, -10, 0), 'chestR': (22, -6, 3), 'headR': (22, 8, 0), 'grip': (2.5, 5.0, 2.6), 'blade': (0.06, -1, 0.1), 'flat': (0, 0.1, 1), 'rightAt': -0.6, 'handL': (-1.75, 3.1, 2.3), 'fingersL': (0.2, -0.75, 0.6), 'palmL': (0.2, -0.6, -0.75), 'footL': (-1.35, 0, 1.9), 'footR': (1.45, 0, -2.1), 'toeL': (-8, 0), 'toeR': (14, 52), 'curlL': 0.55, 'loose': 0.12}


def walk(pose, t, seconds=1.6, length=6.6):
    phase = t / seconds
    pose = dict(pose)
    travel, duty = length * 0.6, 0.6
    for name, shift, x in (('L', 0.0, -1.18), ('R', 0.5, 1.18)):
        f = (phase + shift) % 1.0
        if f < duty:
            k = f / duty
            z, y = travel * 0.5 - travel * k - 0.1, 0.0
            pitch = -14 * max(0, 1 - k / 0.14) + 30 * max(0, (k - 0.78) / 0.22) ** 1.5
        else:
            k = (f - duty) / (1 - duty)
            e = k * k * (3 - 2 * k)
            z, y = -travel * 0.5 + travel * e - 0.1, 0.78 * math.sin(math.pi * k ** 0.8)
            pitch = 30 * (1 - k) ** 2 - 14 * k ** 3 + 16 * math.sin(math.pi * k)
        pose['foot' + name] = (x, y, z)
        pose['toe' + name] = (-7 if name == 'L' else 9, pitch)
    w = tau * phase
    sway, bob = math.sin(w + 0.5), math.cos(2 * w - 0.5)
    pose['hip'] = (-0.3 * sway, -0.5 - 0.17 * bob, 0.1 + 0.08 * math.sin(2 * w))
    pose['hipR'] = (5 + 1.5 * bob, -8 * math.cos(w), 3.2 * sway)
    pose['chestR'] = (8 - 1.5 * bob, 13 * math.cos(w - 0.35), -4.5 * math.sin(w + 0.15))
    pose['headR'] = (2 + 2.0 * math.cos(2 * w - 1.1), -5 * math.cos(w - 0.5), 1.6 * math.sin(w - 0.3))
    pose['crown'] = (0.05 * math.sin(w - 0.4), 0.05 * math.cos(2 * w - 1.4), 0)
    pose['grip'] = (3.1 - 0.12 * sway, 4.15 - 0.12 * bob, -0.35 + 0.42 * math.cos(w + 0.2))
    pose['blade'] = (0.36 + 0.05 * sway, -0.47, -0.88)
    pose['handL'] = (-3.05 - 0.1 * sway, 4.1 - 0.1 * bob, 0.55 - 1.35 * math.cos(w - 0.15))
    pose['fingersL'] = (0.08, -0.9, 0.35 - 0.3 * math.cos(w - 0.4))
    pose['palmL'] = (0.95, 0, 0.2)
    pose['curlL'] = 0.6
    return pose


def impaled(pose, t):
    pose = dict(pose)
    chest = Matrix.Translation(hipRest + Vector(pose['hip'])) @ turn(pose['hipR']) @ Matrix.Translation(chestUp + Vector(pose['chest'])) @ turn(pose['chestR'])
    if t > 4.05: return pose
    slip = max(0.0, (t - 3.5) / 0.55) ** 2 * 2.2 if t > 3.5 else 0.0
    pose['grip'] = tuple(chest @ Vector((0.05, 1.12, 5.2 + slip)))
    pose['blade'] = tuple(chest.to_3x3() @ Vector((0.0, -0.02, -1)))
    pose['flat'] = tuple(chest.to_3x3() @ Vector((1, 0, 0)))
    return pose


def shiver(amount, speed=31):
    def f(pose, t):
        pose = dict(pose)
        q = amount * math.sin(t * speed)
        pose['chestR'] = tuple(x + q * w for x, w in zip(pose['chestR'], (0.4, 0.2, 1)))
        pose['headR'] = tuple(x + q * w for x, w in zip(pose['headR'], (0.6, 1, 0.3)))
        return pose
    return f


clips = {}


def add(name, keys, **o):
    clips[name] = Clip(name, keys, **o)
    return clips[name].last()


def ring(angle, r=2.75, y=1.55, z=0.7):
    a = math.radians(angle)
    return {'grip': (math.sin(a) * r, y, math.cos(a) * r + z), 'blade': (math.sin(a), 0.0, math.cos(a))}


add('guarda', [(0, {}, 'io'), (2.4, {'hip': (0, -0.2, 0.02), 'chestR': (6.5, 0, 0), 'headR': (12, 0, 0), 'chest': (0, -0.05, 0), 'crown': (0, 0.08, 0), 'flame': 0.88}, 'io'), (4.8, {'hip': (0, -0.12, 0), 'chestR': (4, 0, 0), 'headR': (9, 0, 0), 'chest': (0, 0, 0), 'crown': (0, 0, 0), 'flame': 1.0}, 'io')], loop=True, base=guard)
add('pronto', [(0, {}, 'io'), (1.5, {'hip': (0.05, -0.52, 0.04), 'chestR': (11, -5, 1), 'headR': (6, 21, -1), 'handL': (-2.9, 4.5, 2.1), 'crown': (0, 0.07, 0), 'grip': (3.32, 4.26, 0.15)}, 'io'), (3.0, {'hip': (0, -0.4, 0), 'chestR': (9, -6, 2), 'headR': (4, 22, -2), 'handL': (-2.85, 4.7, 2.0), 'crown': (0, 0, 0), 'grip': (3.3, 4.35, 0.2)}, 'io')], loop=True, base=ready)
add('anda', [(0, {}, 'lin'), (1.6, {}, 'lin')], loop=True, stride=6.6, base=ready, wobble=walk, smooth=0, marks=((0.02, 'passoE'), (0.82, 'passoD')))

aimed = add('lanca_arma', [
    (0, {}, 'io'),
    (0.5, {'hip': (0.3, -0.45, -0.35), 'hipR': (0, 24, 0), 'chestR': (-4, 20, -3), 'headR': (2, -38, 0), 'grip': (3.3, 9.0, -0.4), 'blade': (0.2, 0.6, -0.75), 'flat': (1, 0, 0), 'handL': (-1.7, 7.9, 3.5), 'fingersL': (0.25, 0.02, 1), 'palmL': (0.3, -1, 0), 'curlL': 0.15, 'footL': (-1.4, 0, 1.5), 'footR': (1.7, 0, -1.6), 'toeR': (48, 0), 'poleR': (0.9, 0.5, -0.2), 'flame': 1.2}, 'io'),
    (1.1, {'hip': (0.45, -0.95, -0.95), 'hipR': (-6, 32, 2), 'chestR': (-14, 24, -5), 'headR': (10, -48, 3), 'grip': (3.25, 8.9, -2.6), 'blade': (0.1, -0.3, -0.95), 'handL': (-1.4, 7.7, 3.4), 'flame': 1.6, 'loose': 0.1}, 'io'),
    (1.8, {'hip': (0.5, -1.12, -1.15), 'chestR': (-17, 27, -6), 'grip': (3.2, 8.75, -2.95), 'blade': (0.06, -0.42, -0.9), 'flame': 1.8, 'loose': 0.16}, 'io')], base=ready)
thrown = add('lanca', [
    (0, {}, 'io'),
    (0.12, {'hip': (0.1, -0.7, 0.2), 'hipR': (4, 6, 0), 'chestR': (-10, 2, 0), 'headR': (6, -14, 0), 'grip': (2.5, 10.7, 0.6), 'blade': (0, 0.95, -0.3), 'handL': (-2.6, 6.6, 2.4)}, 'in'),
    (0.2, {'hip': (-0.1, -0.8, 0.9), 'hipR': (10, -8, 0), 'chestR': (12, -12, 0), 'grip': (1.8, 9.6, 3.4), 'blade': (0, 0.45, 0.89), 'handR': (1.9, 9.0, 3.3), 'fingersR': (0, -0.1, 1), 'palmR': (0, -1, 0)}, 'lin'),
    (0.24, {'right': 0.0, 'grip': (1.6, 7.6, 6.4), 'blade': (0, -0.5, 0.86), 'curlR': 0.2}, 'lin'),
    (0.42, {'hip': (-0.35, -1.35, 1.35), 'hipR': (18, -26, 0), 'chestR': (30, -26, 4), 'headR': (-14, 26, 0), 'handR': (-0.5, 3.4, 4.6), 'fingersR': (-0.35, -0.75, 0.55), 'palmR': (-0.6, -0.4, -0.7), 'handL': (-3.7, 5.6, -1.7), 'fingersL': (-0.3, -0.7, -0.5), 'grip': (1.6, 6.0, 14), 'loose': 0.35, 'footR': (1.7, 0, -1.6), 'toeR': (30, 34)}, 'out'),
    (0.72, {'hip': (-0.35, -1.42, 1.3), 'chestR': (33, -28, 4), 'loose': 0.05}, 'io'),
    (1.25, {**{k: v for k, v in reach.items()}, 'toeR': (30, 0)}, 'io')], base=aimed, marks=((0.22, 'solta'),))
add('espera', [(0, {}, 'io'), (0.7, {'hip': (0.05, -0.68, 0.14), 'chestR': (5.5, 11, 0), 'handR': (2.4, 8.1, 3.25), 'crown': (0, 0.05, 0)}, 'io'), (1.4, {'hip': (0, -0.55, 0.1), 'chestR': (4, 10, 0), 'handR': (2.35, 8.0, 3.15), 'crown': (0, 0, 0)}, 'io')], loop=True, base=reach, wobble=shiver(0.5, 27))
caught = add('apanha', [
    (0, {'right': 1.0, 'curlR': 0.9, 'grip': (2.4, 8.2, 3.4), 'blade': (0.05, 0.75, 0.66), 'flat': (1, 0, 0), 'rightAt': 0.1}, 'io'),
    (0.16, {'hip': (0.6, -0.75, -1.1), 'hipR': (-10, 34, 3), 'chestR': (-14, 30, -4), 'headR': (8, -34, 0), 'grip': (3.7, 9.0, -1.1), 'blade': (0.15, 0.55, -0.82), 'curlR': 1.0, 'handL': (-3.2, 7.0, 2.6), 'loose': 0.7, 'footR': (1.8, 0, -1.9), 'toeR': (46, 0)}, 'out'),
    (0.42, {'hip': (0.75, -1.1, -1.35), 'hipR': (-6, 42, 2), 'chestR': (0, 34, -8), 'grip': (4.4, 6.6, -2.3), 'blade': (0.45, -0.62, -0.64), 'flat': (0.8, 0, 0.6), 'loose': 0.2}, 'io'),
    (0.68, {'hip': (0.5, -1.0, -0.4), 'hipR': (4, 20, 0), 'chestR': (4, 14, 0), 'grip': (3.5, 7.4, 0.9), 'blade': (0.12, -0.96, 0.25), 'flat': (0.2, 0, 1)}, 'io'),
    (0.84, {'hip': (0.35, -1.75, 0.2), 'hipR': (12, 6, 0), 'chestR': (24, 2, 0), 'headR': (20, 2, 0), 'grip': (2.7, 5.0, 2.6), 'blade': (0.03, -1, 0.1), 'flat': (0, 0.1, 1), 'rightAt': -0.6, 'handL': (-1.8, 4.6, 3.2), 'fingersL': (0.4, -0.6, 0.6), 'palmL': (0.2, -0.75, -0.6), 'loose': 0.5, 'footR': (1.55, 0, -1.5), 'toeR': (24, 12)}, 'in'),
    (1.15, {'hip': (0.35, -1.6, 0.15), 'chestR': (27, 2, 0), 'headR': (24, 2, 0), 'loose': 0.08}, 'io'),
    (2.6, {'hip': (0.35, -1.75, 0.15), 'chestR': (30, 1, 1), 'headR': (27, 0, 2), 'crown': (0, 0.05, 0), 'flame': 0.8}, 'io')], base={**reach, 'toeR': (30, 0)}, marks=((0.0, 'pega'), (0.84, 'crava')))
struck = add('atingido', [
    (0, {'right': 0.0}, 'io'),
    (0.1, {'hip': (0, -0.6, -1.0), 'hipR': (-14, 4, 0), 'chestR': (-30, 0, 0), 'headR': (26, 0, 0), 'handR': (3.0, 7.0, 3.6), 'fingersR': (0.2, 0.2, 1), 'handL': (-3.0, 6.6, 3.4), 'fingersL': (-0.2, 0.2, 1), 'palmL': (0, -1, 0), 'palmR': (0, -1, 0), 'loose': 1.0, 'flame': 2.2, 'crown': (0, 0.35, 0.2), 'footR': (1.6, 0.0, -2.0), 'toeR': (24, 20)}, 'out3'),
    (0.5, {'hip': (0.1, -1.0, -1.7), 'hipR': (-8, 6, 2), 'chestR': (-16, 4, 4), 'headR': (30, 0, 6), 'handR': (2.7, 5.6, 2.0), 'handL': (-2.8, 5.2, 2.2), 'loose': 0.35, 'flame': 0.7, 'crown': (0, 0, 0), 'footL': (-1.5, 0.0, 0.1), 'footR': (1.7, 0, -3.0)}, 'io'),
    (1.0, {'hip': (0.2, -2.5, -1.2), 'hipR': (8, 4, 0), 'chestR': (12, 2, 2), 'headR': (28, 0, 4), 'handR': (2.2, 3.4, 1.9), 'fingersR': (0, -0.8, 0.5), 'handL': (-1.9, 3.0, 2.0), 'fingersL': (0.1, -0.8, 0.5), 'loose': 0.6, 'footL': (-1.35, 0, 0.9), 'footR': (1.45, 0, -3.1), 'toeR': (14, 52)}, 'in'),
    (1.3, {'hip': (0.2, -2.35, -1.2), 'loose': 0.1}, 'out'),
    (2.6, {'hip': (0.2, -2.5, -1.2), 'chestR': (17, 1, 3), 'headR': (32, 0, 4), 'flame': 0.6}, 'io'),
    (3.2, {'right': 1.0, 'left': 1.0, 'curlL': 1.0, 'curlR': 1.0, 'rightAt': 0.35, 'leftAt': -0.6, 'chestR': (8, 0, 0), 'headR': (18, 0, 0), 'flame': 1.0, 'poleR': (1, -0.2, 0), 'poleL': (-1, -0.2, 0)}, 'io'),
    (4.05, {'chestR': (-14, 0, 0), 'headR': (0, 0, 0), 'hip': (0.1, -1.9, -1.3), 'loose': 0.35, 'flame': 1.7}, 'in'),
    (4.35, {'grip': (1.8, 7.6, 3.2), 'blade': (0.5, 0.8, -0.2), 'flat': (0.2, 0.2, 1), 'hip': (0.1, -1.2, -0.8), 'left': 0.0, 'handL': (-3.2, 6.0, 1.8), 'loose': 0.05}, 'out'),
    (5.1, {**ready, 'flame': 1.0}, 'io')], base={**reach, 'toeR': (30, 0)}, wobble=impaled, marks=((0.0, 'fura'), (1.0, 'joelho'), (4.05, 'arranca')))

raised = add('decreto_arma', [
    (0, {}, 'io'),
    (0.45, {'grip': (1.6, 6.8, 2.6), 'blade': (0.25, -0.95, 0.1), 'flat': (0, 0, 1), 'left': 1.0, 'rightAt': 0.25, 'leftAt': -0.75, 'curlL': 1.0, 'hip': (0, -0.7, 0), 'hipR': (6, -4, 0), 'chestR': (12, 0, 0), 'headR': (8, 4, 0), 'poleR': (1, 0.1, -0.2), 'poleL': (-1, 0.1, -0.2), 'footL': (-1.6, 0, 0.7), 'footR': (1.6, 0, -0.5), 'toeR': (22, 0), 'toeL': (-14, 0)}, 'io'),
    (1.1, {'grip': (0, 10.35, 1.9), 'blade': (0, -1, 0.04), 'hip': (0, 0.0, -0.15), 'hipR': (-4, 0, 0), 'chestR': (-13, 0, 0), 'headR': (-10, 0, 0), 'flame': 1.7, 'loose': 0.12, 'crown': (0, 0.12, 0)}, 'io'),
    (1.8, {'grip': (0, 10.6, 1.75), 'chestR': (-16, 0, 0), 'headR': (-14, 0, 0), 'flame': 2.0, 'loose': 0.2, 'crown': (0, 0.2, 0)}, 'io')], base=ready)
planted = add('decreto', [
    (0, {}, 'io'),
    (0.17, {'grip': (0, 5.9, 2.7), 'blade': (0, -1, 0), 'hip': (0, -1.35, 0.2), 'hipR': (10, 0, 0), 'chestR': (22, 0, 0), 'headR': (10, 0, 0), 'loose': 1.0, 'flame': 2.6, 'crown': (0, -0.05, 0)}, 'in3'),
    (0.45, {'hip': (0, -0.85, 0.1), 'chestR': (12, 0, 0), 'headR': (2, 0, 0), 'loose': 0.15, 'flame': 1.8, 'crown': (0, 0.15, 0)}, 'out'),
    (1.0, {'hip': (0, -0.75, 0.05), 'chestR': (8, 0, 0), 'headR': (-4, 0, 0), 'crown': (0, 0.1, 0)}, 'io')], base=raised, marks=((0.17, 'crava'),))
add('decreto_segura', [(0, {}, 'io'), (0.7, {'hip': (0, -0.82, 0.06), 'chestR': (9.5, 0, 0), 'headR': (-2, 0, 0), 'loose': 0.2, 'crown': (0, 0.18, 0), 'flame': 2.0}, 'io'), (1.4, {'hip': (0, -0.75, 0.05), 'chestR': (8, 0, 0), 'headR': (-4, 0, 0), 'loose': 0.15, 'crown': (0, 0.1, 0), 'flame': 1.8}, 'io')], loop=True, base=planted, wobble=shiver(0.35, 24))
add('decreto_fim', [
    (0, {}, 'io'),
    (0.35, {'hip': (0, -1.5, -0.1), 'hipR': (8, 0, 0), 'chestR': (24, 0, 0), 'headR': (18, 0, 0), 'flame': 0.75, 'loose': 0.05, 'crown': (0, 0, 0)}, 'io'),
    (0.75, {'hip': (0, -0.95, -0.55), 'chestR': (10, 0, 4), 'headR': (14, 0, 0), 'grip': (0.05, 6.12, 2.72), 'loose': 0.3}, 'in'),
    (1.1, {'hip': (0, -1.5, -0.1), 'chestR': (25, 0, -2), 'headR': (22, 0, 0), 'grip': (0, 5.95, 2.7), 'loose': 0.05}, 'io'),
    (1.75, {'hip': (0, -1.6, -0.15), 'chestR': (27, 0, -3), 'headR': (25, 0, 0)}, 'io'),
    (2.05, {'hip': (0, -0.3, -0.6), 'hipR': (-4, 6, 0), 'chestR': (-10, 6, 0), 'headR': (4, 0, 0), 'grip': (1.0, 9.2, 2.2), 'blade': (0.25, -0.9, 0.35), 'loose': 0.5, 'flame': 1.4}, 'in'),
    (2.6, {**ready, 'flame': 1.0, 'loose': 0.0}, 'io')], base=planted, marks=((0.75, 'puxa'), (2.05, 'arranca')))

wound_ = add('corrente_arma', [
    (0, {}, 'io'),
    (0.4, {'hip': (-0.25, -0.5, -0.4), 'hipR': (0, -30, 0), 'chestR': (-4, -26, 3), 'headR': (2, 48, 0), 'handL': (-4.1, 8.9, -1.0), 'fingersL': (-0.4, 0.9, -0.1), 'palmL': (0.2, 0.1, 1), 'curlL': 1.0, 'poleL': (-0.8, 0.2, -0.5), 'grip': (3.6, 4.5, 0.9), 'footL': (-1.5, 0, -0.6), 'footR': (1.6, 0, 0.7), 'toeL': (-40, 0), 'toeR': (6, 0), 'flame': 1.3}, 'io'),
    (0.62, {'handL': (-2.6, 10.6, 0.5), 'fingersL': (0.3, 0.95, 0.1)}, 'lin'),
    (0.84, {'handL': (-4.0, 9.9, -1.6), 'fingersL': (-0.5, 0.8, -0.3)}, 'lin'),
    (1.06, {'handL': (-2.7, 10.5, 0.2), 'fingersL': (0.3, 0.95, 0.1)}, 'lin'),
    (1.35, {'hip': (-0.4, -1.0, -0.9), 'chestR': (-10, -34, 5), 'headR': (8, 54, 0), 'handL': (-4.4, 8.4, -2.8), 'fingersL': (-0.5, 0.35, -0.8), 'flame': 1.6, 'loose': 0.12}, 'io')], base=ready)
cast_ = add('corrente_joga', [
    (0, {}, 'io'),
    (0.13, {'hip': (0.1, -1.1, 0.9), 'hipR': (10, 12, 0), 'chestR': (16, 22, 0), 'headR': (-6, -24, 0), 'handL': (-0.9, 6.6, 5.4), 'fingersL': (0.1, -0.15, 1), 'palmL': (0.1, -1, -0.1), 'curlL': 0.05, 'loose': 0.6, 'footL': (-1.5, 0, 1.6), 'footR': (1.6, 0, -1.4), 'toeL': (-8, 0), 'toeR': (30, 20)}, 'in3'),
    (0.55, {'hip': (0.1, -1.2, 1.0), 'handL': (-0.85, 6.4, 5.6), 'loose': 0.08}, 'out')], base=wound_, marks=((0.1, 'joga'),))
hauled = add('corrente_puxa', [
    (0, {'curlL': 1.0}, 'io'),
    (0.12, {'hip': (0.1, -1.25, 1.1), 'handL': (-0.85, 6.2, 5.7)}, 'io'),
    (0.42, {'hip': (-0.3, -0.9, -1.0), 'hipR': (-6, -24, 0), 'chestR': (-10, -30, 4), 'headR': (8, 44, 0), 'handL': (-3.3, 5.2, -1.6), 'fingersL': (-0.1, -0.3, -0.95), 'palmL': (0.9, -0.3, 0), 'poleL': (-0.8, 0.3, -0.5), 'loose': 0.5, 'footL': (-1.55, 0, 0.6), 'toeL': (-20, 0), 'toeR': (30, 0)}, 'in'),
    (0.8, {'hip': (-0.3, -0.7, -0.7), 'chestR': (-4, -26, 3), 'loose': 0.05}, 'out')], base=cast_, marks=((0.3, 'puxa'),))
leaning = {'left': 1.0, 'curlL': 1.0, 'rightAt': 0.3, 'leftAt': -0.75, 'flat': (0, 1, 0)}
coiled = add('joelhos_arma', [
    (0, {}, 'io'),
    (0.45, {**leaning, 'hip': (0.3, -0.7, -0.4), 'hipR': (2, 26, 0), 'chestR': (2, 26, 0), 'headR': (6, -46, 0), 'grip': (3.4, 5.6, -0.9), 'blade': (0.75, 0.3, -0.6), 'footL': (-1.5, 0, 1.6), 'footR': (1.7, 0, -1.6), 'toeL': (-4, 0), 'toeR': (46, 0), 'poleR': (0.9, 0.3, -0.4), 'poleL': (-0.6, -0.6, 0.4), 'flame': 1.5}, 'io'),
    (1.0, {**ring(140, 2.6, 1.75, 0.3), 'hip': (0.45, -2.5, -0.5), 'hipR': (16, 24, 2), 'chestR': (26, 22, -4), 'headR': (-22, -46, 4), 'footL': (-1.5, 0, 2.3), 'footR': (1.8, 0, -2.2), 'toeR': (40, 40), 'flame': 1.8, 'loose': 0.1}, 'io'),
    (1.7, {**ring(150, 2.55, 1.6, 0.25), 'hip': (0.55, -2.65, -0.65), 'chestR': (27, 28, -5), 'flame': 2.0, 'loose': 0.18}, 'io')], base=hauled)
swept = add('joelhos', [
    (0, {}, 'io'),
    (0.08, {**ring(100, 2.8, 1.55), 'hip': (0.35, -2.6, -0.2), 'hipR': (18, 14, 0), 'chestR': (28, 16, 0)}, 'in'),
    (0.14, {**ring(35, 3.0, 1.5), 'hip': (0.1, -2.6, 0.2), 'hipR': (20, 0, 0), 'chestR': (30, 0, 0), 'headR': (-24, -10, 0)}, 'lin'),
    (0.2, {**ring(-35, 3.0, 1.5), 'hip': (-0.15, -2.6, 0.3), 'hipR': (19, -12, 0), 'chestR': (29, -18, 0), 'headR': (-22, 14, 0)}, 'lin'),
    (0.28, {**ring(-105, 2.8, 1.5), 'hip': (-0.35, -2.55, 0.1), 'hipR': (17, -24, 0), 'chestR': (27, -32, 2), 'headR': (-16, 34, 0), 'loose': 0.6}, 'lin'),
    (0.52, {**ring(-148, 2.6, 1.7), 'hip': (-0.45, -2.45, -0.15), 'hipR': (14, -30, 0), 'chestR': (26, -40, 4), 'headR': (0, 36, 0), 'loose': 0.15}, 'out3'),
    (0.95, {'grip': (-3.0, 2.0, -1.0), 'blade': (-0.72, -0.2, -0.66), 'hip': (-0.4, -2.55, -0.1), 'chestR': (30, -38, 5), 'headR': (18, 24, 4), 'loose': 0.05, 'flame': 0.9}, 'io')], base=coiled, marks=((0.1, 'corta'),))
add('joelhos_fim', [
    (0, {}, 'io'),
    (0.9, {'hip': (-0.4, -2.7, -0.1), 'chestR': (33, -36, 6), 'headR': (24, 20, 5), 'crown': (0, 0.05, 0.06), 'flame': 0.72}, 'io'),
    (1.9, {'hip': (-0.4, -2.58, -0.1), 'chestR': (30, -37, 5), 'headR': (20, 22, 4), 'crown': (0, 0, 0), 'flame': 0.85}, 'io'),
    (2.7, {**ready, 'flame': 1.0, 'loose': 0.0}, 'io')], base=swept)

lifted = add('golpe_arma', [
    (0, {}, 'io'),
    (0.5, {'left': 1.0, 'curlL': 1.0, 'rightAt': 0.3, 'leftAt': -0.75, 'grip': (1.6, 8.4, 1.8), 'blade': (0.2, 0.9, 0.2), 'flat': (1, 0, 0), 'hip': (0, -0.6, -0.2), 'hipR': (0, 0, 0), 'chestR': (-2, 4, 0), 'headR': (4, 0, 0), 'poleR': (1, 0, 0.1), 'poleL': (-1, 0, 0.1), 'footL': (-1.5, 0, 1.3), 'footR': (1.6, 0, -1.3), 'toeR': (24, 0)}, 'io'),
    (1.0, {'grip': (0.3, 10.9, -0.5), 'blade': (0, 0.1, -1), 'hip': (0, -0.1, -0.7), 'hipR': (-6, 0, 0), 'chestR': (-17, 0, 0), 'headR': (10, 0, 0), 'flame': 1.6, 'loose': 0.12}, 'io'),
    (1.7, {'grip': (0.3, 11.0, -0.8), 'blade': (0, -0.15, -1), 'chestR': (-20, 0, 0), 'flame': 1.8, 'loose': 0.18}, 'io')], base=ready)
add('golpe', [
    (0, {}, 'io'),
    (0.09, {'grip': (0.2, 10.6, 2.4), 'blade': (0, 0.75, 0.66), 'hip': (0, -0.6, 0.3), 'chestR': (4, 0, 0), 'headR': (6, 0, 0)}, 'in'),
    (0.16, {'grip': (0.1, 3.0, 4.3), 'blade': (0, -0.24, 0.97), 'hip': (0, -1.7, 1.0), 'hipR': (16, 0, 0), 'chestR': (36, 0, 0), 'headR': (-20, 0, 0), 'loose': 1.0, 'flame': 2.4, 'toeR': (24, 24)}, 'lin'),
    (0.4, {'grip': (0.1, 3.3, 4.2), 'hip': (0, -1.5, 0.9), 'chestR': (32, 0, 0), 'loose': 0.15, 'flame': 1.2}, 'out'),
    (1.2, {'hip': (0, -1.65, 0.85), 'chestR': (35, 0, 0), 'headR': (-8, 0, 0), 'loose': 0.03}, 'io'),
    (2.0, {**ready, 'loose': 0.0, 'flame': 1.0}, 'io')], base=lifted, marks=((0.16, 'bate'),))

add('rugido', [
    (0, {}, 'io'),
    (0.4, {'hip': (0, -1.15, 0.1), 'hipR': (10, 0, 0), 'chestR': (24, 0, 0), 'headR': (20, 0, 0), 'grip': (2.7, 4.2, 2.2), 'blade': (0.6, -0.5, 0.6), 'handL': (-1.6, 5.0, 2.8), 'fingersL': (0.6, 0.2, 0.6), 'palmL': (0, 0.4, -1), 'curlL': 0.9, 'flame': 0.6, 'footL': (-1.7, 0, 0.7), 'footR': (1.7, 0, -0.6), 'toeR': (24, 0)}, 'io'),
    (0.62, {'hip': (0, -0.25, -0.35), 'hipR': (-6, 0, 0), 'chestR': (-22, 0, 0), 'headR': (-26, 0, 0), 'grip': (5.2, 7.4, 0.2), 'blade': (0.75, 0.62, 0.1), 'flat': (0, 0, 1), 'handL': (-5.2, 7.7, 0.4), 'fingersL': (-0.8, 0.5, 0.35), 'palmL': (0.3, 0.2, 1), 'curlL': 0.1, 'poleL': (-0.3, -1, -0.3), 'poleR': (0.3, -1, -0.3), 'loose': 1.6, 'flame': 2.8, 'crown': (0, 0.55, 0)}, 'out3'),
    (1.5, {'hip': (0, -0.32, -0.35), 'chestR': (-20, 0, 0), 'headR': (-24, 0, 0), 'loose': 1.1, 'flame': 2.5, 'crown': (0, 0.45, 0)}, 'io'),
    (2.1, {**ready, 'loose': 0.0, 'flame': 1.0}, 'io')], base=ready, wobble=None, marks=((0.55, 'ruge'),))

add('cai', [
    (0, {}, 'io'),
    (0.14, {'hip': (0, -0.3, -0.5), 'chestR': (-24, 8, 0), 'headR': (-26, 0, 0), 'handL': (-4.6, 7.4, 1.2), 'fingersL': (-0.6, 0.4, 0.6), 'curlL': 0.1, 'grip': (4.4, 6.8, 1.6), 'blade': (0.9, 0.2, 0.3), 'loose': 1.3, 'flame': 2.6, 'crown': (0, 0.4, 0)}, 'out3'),
    (0.65, {'hip': (0.1, -0.9, -0.3), 'hipR': (4, 0, 4), 'chestR': (8, 6, 8), 'headR': (18, 0, 10), 'handL': (-2.4, 5.6, 2.2), 'grip': (3.8, 4.2, 1.6), 'blade': (0.8, -0.35, 0.4), 'loose': 0.3, 'flame': 0.8, 'crown': (0.1, 0.1, 0)}, 'io'),
    (1.05, {'hip': (0.1, -2.9, -0.2), 'hipR': (12, 0, 0), 'chestR': (22, 0, -4), 'headR': (30, 0, -6), 'handL': (-2.3, 2.6, 1.7), 'fingersL': (0, -1, 0.2), 'right': 0.0, 'handR': (2.4, 2.5, 1.5), 'fingersR': (0, -1, 0.2), 'grip': (4.6, 0.35, 2.6), 'blade': (0.75, -0.02, 0.66), 'flat': (0, 1, 0), 'curlR': 0.3, 'footL': (-1.4, 0, -1.7), 'footR': (1.4, 0, -1.8), 'toeL': (-8, 60), 'toeR': (8, 60), 'loose': 0.9, 'flame': 0.35, 'ember': 0.4}, 'in'),
    (1.3, {'hip': (0.1, -2.75, -0.2), 'chestR': (26, 0, -4), 'loose': 0.1, 'flame': 0.2, 'ember': 0.15}, 'out'),
    (1.9, {'hip': (0.1, -2.85, -0.2), 'chestR': (31, 0, -5), 'headR': (36, 0, -8), 'flame': 0.0, 'ember': 0.0, 'crown': (0, -0.1, 0.1)}, 'io')], base=ready, marks=((1.05, 'joelho'),))
add('ajoelha', [(0, {}, 'io'), (1.2, {'hip': (0.2, -2.5, -0.2), 'chestR': (26, -5, 3), 'headR': (27, 8, 0), 'crown': (0, 0.06, 0), 'flame': 0.75, 'loose': 0.2}, 'io'), (2.4, {'hip': (0.2, -2.35, -0.2), 'chestR': (22, -6, 3), 'headR': (22, 8, 0), 'crown': (0, 0, 0), 'flame': 1.0, 'loose': 0.12}, 'io')], loop=True, base=bowed)
add('levanta', [
    (0, {}, 'io'),
    (0.3, {'hip': (0.25, -2.6, -0.1), 'chestR': (28, -6, 3), 'headR': (20, 8, 0), 'loose': 0.05}, 'io'),
    (0.85, {'hip': (0.1, -1.0, 0.0), 'hipR': (6, -14, 0), 'chestR': (12, -6, 0), 'headR': (0, 18, 0), 'footR': (1.6, 0, -1.4), 'toeR': (30, 10), 'handL': (-2.6, 4.6, 2.2), 'flame': 1.6}, 'io'),
    (1.4, {**ready, 'flame': 1.1, 'loose': 0.0}, 'io')], base=bowed)
full = {**calm, 'right': 0.0, 'hip': (0.3, -0.7, 0), 'hipR': (6, 6, 3), 'chestR': (12, 4, 4), 'headR': (14, 0, 6), 'grip': (4.7, 6.3, 0.4), 'blade': (0.04, -1, 0), 'flat': (0, 0, 1), 'handR': (1.6, 7.0, 3.3), 'fingersR': (-0.85, 0.05, 0.1), 'palmR': (0, 0, -1), 'handL': (-1.6, 6.5, 3.3), 'fingersL': (0.85, 0.05, 0.1), 'palmL': (0, 0, -1), 'poleR': (1, -0.2, 0.2), 'poleL': (-1, -0.2, 0.2), 'curlL': 0.5, 'curlR': 0.5, 'footL': (-1.6, 0, 0.5), 'footR': (1.7, 0, -0.6), 'toeL': (-14, 0), 'toeR': (22, 0), 'loose': 0.35, 'flame': 1.6, 'ember': 2.0}
add('cheio', [
    (0, {}, 'io'),
    (0.5, {'hip': (-0.35, -0.95, 0.15), 'hipR': (4, -4, -4), 'chestR': (18, -8, -6), 'headR': (4, 14, -8), 'handR': (1.5, 6.6, 3.4), 'handL': (-1.5, 7.0, 3.3), 'loose': 0.5}, 'io'),
    (0.95, {'hip': (0.1, -0.5, -0.4), 'hipR': (-4, 4, 0), 'chestR': (-10, 6, 0), 'headR': (-18, -10, 4), 'handR': (2.0, 7.0, 3.0), 'handL': (-2.0, 6.7, 3.0), 'loose': 0.8}, 'io'),
    (1.4, {'hip': (0.45, -1.05, 0.1), 'hipR': (6, 8, 4), 'chestR': (20, 8, 6), 'headR': (18, -6, 8), 'handR': (1.4, 6.5, 3.4), 'handL': (-1.6, 6.3, 3.4), 'loose': 0.4}, 'io'),
    (2.0, {'hip': (0.3, -0.7, 0), 'hipR': (6, 6, 3), 'chestR': (12, 4, 4), 'headR': (14, 0, 6), 'handR': (1.6, 7.0, 3.3), 'handL': (-1.6, 6.5, 3.3), 'loose': 0.35}, 'io')], loop=True, base=full)
add('morre', [
    (0, {}, 'io'),
    (0.16, {'hip': (0, -0.5, -0.8), 'chestR': (-26, 10, 0), 'headR': (-20, 0, 0), 'grip': (4.6, 6.6, 1.0), 'blade': (0.8, 0.5, 0.3), 'handL': (-4.2, 6.6, 1.6), 'curlL': 0.1, 'loose': 1.6, 'flame': 2.8, 'crown': (0, 0.7, 0)}, 'out3'),
    (0.6, {'hip': (0.1, -1.0, -0.6), 'hipR': (0, 0, 4), 'chestR': (-4, 4, 6), 'headR': (-10, 0, 6), 'right': 0.0, 'grip': (5.0, 5.6, 1.0), 'blade': (0.15, -1, 0.1), 'handR': (3.0, 6.4, 2.0), 'fingersR': (0, 0.6, 0.6), 'curlR': 0.15, 'loose': 0.5, 'flame': 1.0}, 'io'),
    (1.1, {'hip': (0.1, -2.5, -0.4), 'hipR': (4, 0, 0), 'chestR': (6, 0, 4), 'headR': (-22, 0, 4), 'handR': (1.0, 10.0, 1.6), 'fingersR': (-0.1, 0.95, 0.1), 'palmR': (-0.4, 0, -0.9), 'poleR': (1, 0.2, 0.2), 'handL': (-2.4, 3.0, 1.5), 'fingersL': (0, -1, 0.2), 'footL': (-1.4, 0, -1.5), 'footR': (1.4, 0, -1.6), 'toeL': (-8, 58), 'toeR': (8, 58), 'loose': 0.8, 'flame': 0.6, 'crown': (0, 1.1, 0), 'grip': (5.0, 5.4, 1.0)}, 'in'),
    (1.9, {'handR': (0.8, 10.4, 1.4), 'headR': (-26, 0, 2), 'loose': 0.15, 'flame': 0.35, 'ember': 0.3, 'crown': (0, 1.5, 0)}, 'io')], base=ready, marks=((1.1, 'joelho'),))

if __name__ == '__main__':
    dress()
    wanted = [a for a in sys.argv[sys.argv.index('--') + 1:]] if '--' in sys.argv else []
    if not wanted or 'exporta' in wanted: exportClips(list(clips.values()))
    side_ = next((int(w[5:]) for w in wanted if w.startswith('giro=')), 28)
    count_ = next((int(w[7:]) for w in wanted if w.startswith('quadro=')), 8)
    for name in wanted:
        if name in clips: strip(clips[name], count_, side_)
