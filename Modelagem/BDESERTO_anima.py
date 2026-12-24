from BDESERTO_kit import *

eases = {
    'suave': lambda t: t * t * (3 - 2 * t),
    'entra': lambda t: t * t * t,
    'sai': lambda t: 1 - (1 - t) ** 3,
    'reto': lambda t: t,
}


def turned(v):
    if isinstance(v, np.ndarray) and v.shape == (3, 3): return v
    return euler(*v)


def quat(m):
    t = m[0, 0] + m[1, 1] + m[2, 2]
    if t > 0:
        s = math.sqrt(t + 1) * 2
        q = [(m[2, 1] - m[1, 2]) / s, (m[0, 2] - m[2, 0]) / s, (m[1, 0] - m[0, 1]) / s, s / 4]
    else:
        i = int(np.argmax([m[0, 0], m[1, 1], m[2, 2]]))
        j, k = (i + 1) % 3, (i + 2) % 3
        s = math.sqrt(max(1e-12, 1 + m[i, i] - m[j, j] - m[k, k])) * 2
        q = [0, 0, 0, (m[k, j] - m[j, k]) / s]
        q[i], q[j], q[k] = s / 4, (m[j, i] + m[i, j]) / s, (m[k, i] + m[i, k]) / s
    q = np.array(q)
    return q / np.linalg.norm(q)


def matrix(q):
    x, y, z, w = q
    return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]])


def slerp(a, b, t):
    p, q = quat(a), quat(b)
    d = float(p @ q)
    if d < 0: q, d = -q, -d
    if d > 0.9995:
        r = p + (q - p) * t
        return matrix(r / np.linalg.norm(r))
    w = math.acos(min(1.0, d))
    return matrix((p * math.sin((1 - t) * w) + q * math.sin(t * w)) / math.sin(w))


def triple(v): return vec(v, v, v) if np.isscalar(v) else vec(*v)


class Pose:
    def __init__(self, turns=None, moves=None, scales=None):
        self.turns = {k: turned(v) for k, v in (turns or {}).items()}
        self.moves = {k: vec(*v) for k, v in (moves or {}).items()}
        self.scales = {k: triple(v) for k, v in (scales or {}).items()}

    def copy(self): return Pose(self.turns, self.moves, self.scales)

    def add(self, turns=None, moves=None, scales=None, k=1.0):
        for name, v in (turns or {}).items(): self.turns[name] = self.turns.get(name, np.eye(3)) @ slerp(np.eye(3), turned(v), k)
        for name, v in (moves or {}).items(): self.moves[name] = self.moves.get(name, vec(0, 0, 0)) + vec(*v) * k
        for name, v in (scales or {}).items(): self.scales[name] = self.scales.get(name, vec(1, 1, 1)) * (1 + (triple(v) - 1) * k)
        return self

    def set(self, turns=None, moves=None, scales=None):
        fresh = Pose(turns, moves, scales)
        self.turns.update(fresh.turns)
        self.moves.update(fresh.moves)
        self.scales.update(fresh.scales)
        return self


def blend(a, b, t):
    out = Pose()
    for k in set(a.turns) | set(b.turns): out.turns[k] = slerp(a.turns.get(k, np.eye(3)), b.turns.get(k, np.eye(3)), t)
    for k in set(a.moves) | set(b.moves): out.moves[k] = a.moves.get(k, vec(0, 0, 0)) * (1 - t) + b.moves.get(k, vec(0, 0, 0)) * t
    for k in set(a.scales) | set(b.scales): out.scales[k] = a.scales.get(k, vec(1, 1, 1)) * (1 - t) + b.scales.get(k, vec(1, 1, 1)) * t
    return out


def keyed(t, *keys):
    if t <= keys[0][0]: return keys[0][1].copy()
    for a, b in zip(keys, keys[1:]):
        if t <= b[0]: return blend(a[1], b[1], eases[b[2] if len(b) > 2 else 'suave']((t - a[0]) / max(1e-9, b[0] - a[0])))
    return keys[-1][1].copy()


def world(body, pose):
    frames = {}
    for name, (pivot, parent) in body.bones.items():
        big = vec(1, 1, 1)
        if parent is None: turn, at = np.eye(3), pivot
        else:
            turn, origin, big = frames[parent]
            at = origin + turn @ ((pivot - body.bones[parent][0]) * big)
        if name in pose.moves: at = at + turn @ (pose.moves[name] * big)
        frames[name] = (turn @ pose.turns.get(name, np.eye(3)), at, big * pose.scales.get(name, vec(1, 1, 1)))
    return frames


def reach(rest, goal, rest_pole, pole):
    def base(d, p):
        d = unit(d)
        p = unit(p - d * (p @ d))
        return np.stack([d, p, np.cross(d, p)], axis=1)
    return base(goal, pole) @ base(rest, rest_pole).T


def swing(a, b):
    axis = np.cross(a, b)
    size = np.linalg.norm(axis)
    return np.eye(3) if size < 1e-6 else spin(axis, math.degrees(math.atan2(size, float(a @ b))))


def bend(body, pose, chain, goal, pole=None, limit=0.995):
    a, b, c = chain
    pa, pb, pc = (body.at(k) for k in chain)
    frames = world(body, pose)
    parent = body.bones[a][1]
    base, start = frames[parent][0] if parent else np.eye(3), frames[a][1]
    u, v = pb - pa, pc - pb
    line_ = unit(pc - pa)
    rest_pole = unit(u - line_ * (u @ line_))
    lu, lv = np.linalg.norm(u), np.linalg.norm(v)
    way = vec(*goal) - start
    far = np.linalg.norm(way)
    size = min(max(far, abs(lu - lv) * 1.03 + 1e-4), (lu + lv) * limit)
    way = way / max(1e-9, far)
    pole = swing(line_, way) @ rest_pole if pole is None else unit(vec(*pole))
    part = (lu * lu - lv * lv + size * size) / (2 * size)
    side = unit(pole - way * (pole @ way))
    knee = start + way * part + side * math.sqrt(max(0, lu * lu - part * part))
    first, second = reach(u, knee - start, rest_pole, side), reach(v, start + way * size - knee, rest_pole, side)
    pose.turns[a], pose.turns[b] = base.T @ first, first.T @ second
    return second


def paw(body, pose, e, at, pitch=0.0, yaw=0.0, heel=0.0, pole=None):
    foot, ankle = body.at('pe' + e), body.at('tarso' + e)
    goal = vec(*at)
    second = bend(body, pose, ('coxa' + e, 'canela' + e, 'tarso' + e), goal + euler(heel + pitch * 0.6, yaw) @ (ankle - foot), pole)
    third = reach(foot - ankle, goal - world(body, pose)['tarso' + e][1], vec(0, 0.2, 1), euler(0, yaw) @ vec(0, 0.2, 1))
    pose.turns['tarso' + e], pose.turns['pe' + e] = second.T @ third, third.T @ euler(pitch, yaw)
    return pose


def shoe(body, pose, e, at, pitch=0.0, yaw=0.0, pole=None):
    second = bend(body, pose, ('coxa' + e, 'canela' + e, 'pe' + e), at, pole)
    pose.turns['pe' + e] = second.T @ euler(pitch, yaw)
    return pose


def skinned(body, pile, pose):
    frames = world(body, pose)
    out, spun = np.zeros_like(pile.points), np.zeros_like(pile.normals)
    for name, w in pile.skins.items():
        if name not in frames or not np.any(w): continue
        turn, at, big = frames[name]
        out += w[:, None] * (((pile.points - body.at(name)) * big) @ turn.T + at)
        spun += w[pile.faces][:, :, None] * (pile.normals @ turn.T)
    made = Pile()
    made.points, made.faces, made.colors, made.normals, made.skins = out, pile.faces, pile.colors, unit(spun), pile.skins
    return made


def settle(body, pile, pose, base, floor=0.0, loose=()):
    held = sum((pile.skins[b] for b in loose if b in pile.skins), np.zeros(len(pile.points))) < 0.5
    low = skinned(body, pile, pose).points[held, 1].min()
    pose.moves[base] = pose.moves.get(base, vec(0, 0, 0)) + vec(0, floor - low, 0)
    return pose


class Filme:
    def __init__(self, body, base='quadril', fps=30):
        self.body, self.base, self.fps, self.clips = body, base, fps, []

    def clip(self, name, seconds, pose, loop=False, stride=0.0, marks=(), fps=None):
        frames = max(2, int(round(seconds * (fps or self.fps))) + 1)
        made = [pose(i / (frames - 1)) for i in range(frames)]
        if loop: made[-1] = made[0]
        self.clips.append((name, seconds, loop, stride, tuple(marks), made))
        return self

    def of(self, name): return next(c for c in self.clips if c[0] == name)

    def export(self, name):
        names = list(self.body.bones)
        out = bytearray(b'ILHA' + struct.pack('<ii', 1, len(names)))

        def text(value):
            raw = value.encode('utf8')
            out.extend(struct.pack('<i', len(raw)) + raw)

        for bone in names: text(bone)
        out.extend(struct.pack('<i', len(self.clips)))
        for label, seconds, loop, stride, marks, frames in self.clips:
            text(label)
            out.extend(struct.pack('<fifii', seconds, int(loop), stride, len(frames), len(marks)))
            for t, mark in marks:
                out.extend(struct.pack('<f', t))
                text(mark)
            used = [i for i, b in enumerate(names) if any(b in f.turns for f in frames)]
            out.extend(struct.pack('<i', len(used)))
            for i in used:
                out.extend(struct.pack('<i', i))
                last = None
                for f in frames:
                    q = quat(f.turns.get(names[i], np.eye(3)))
                    if last is not None and q @ last < 0: q = -q
                    last = q
                    out.extend(struct.pack('<4h', *[int(round(v * 32767)) for v in q]))
            for kind, empty in (('moves', vec(0, 0, 0)), ('scales', vec(1, 1, 1))):
                used = [i for i, b in enumerate(names) if any(b in getattr(f, kind) for f in frames)]
                out.extend(struct.pack('<i', len(used)))
                for i in used:
                    out.extend(struct.pack('<i', i))
                    for f in frames: out.extend(struct.pack('<3f', *getattr(f, kind).get(names[i], empty)))
        open(os.path.join(root, 'Assets/Ilhado/Modelos/BICHOS', name + '_anima.bytes'), 'wb').write(out)
        print('ANIMA', name, len(self.clips), 'clipes', len(out) // 1024, 'KB')

    def strip(self, pile, name, clip, count=8, gap=0.9, yaw=60, size=(1800, 420), lens=60, height=0.5):
        _, seconds, loop, stride, _, frames = self.of(clip)
        times = [i / count if loop else i / (count - 1) for i in range(count)]
        wide = gap * (count - 1)
        piles = [moved(skinned(self.body, pile, frames[int(round(t * (len(frames) - 1)))]), (wide / 2 - gap * i, 0, 0), yaw) for i, t in enumerate(times)]
        far = (wide + gap * 1.6) * lens / 36
        shot(name, piles, (0, height + far * 0.12, far), (0, height, 0), lens, size)
        return self
