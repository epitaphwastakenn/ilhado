import os, struct, sys, time
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree

here = os.path.dirname(os.path.abspath(__file__))
modelos = os.path.join(os.path.dirname(here), 'Assets', 'Ilhado', 'Modelos')
ground = ('ABISMO', 'ILHA', 'DEADZONE', 'DECOR', 'CAVERN', 'CONSTR', 'DEFESAS', 'BASE', 'FAZENDA', 'LUZ', 'PORTAS', 'ABISMOFLORA')


def read(path):
    data = open(path, 'rb').read()
    if data[:4] != b'ILHM': return None
    version, total = struct.unpack_from('<ii', data, 4)
    at, parts = 12, []

    def text():
        nonlocal at
        n = struct.unpack_from('<i', data, at)[0]
        at += 4 + n
        return data[at - n:at].decode('utf8')
    for _ in range(total):
        name, _ = text(), text()
        pivot = np.array(struct.unpack_from('<3f', data, at))
        points, corners, tones, bones = struct.unpack_from('<4i', data, at + 12)
        at += 28
        tones = [text() for _ in range(tones)]
        for _ in range(bones): text()
        row = np.dtype([('p', '<f4', 3), ('n', '<f4', 3), ('u', '<f4', 2)] if version == 2 else [('p', '<f4', 3), ('n', '<f4', 3), ('c', '<i4')])
        raw = np.frombuffer(data, dtype=row, count=points, offset=at)
        at += points * row.itemsize
        f = np.frombuffer(data, dtype='<i4', count=corners, offset=at).reshape(-1, 3).copy()
        at += corners * 4 + (points * 32 if bones else 0)
        if not len(f): continue
        p, n = raw['p'].astype(float) + pivot, raw['n'].astype(float)
        a, b, c = (p[f[:, i]] for i in range(3))
        turned = np.einsum('ij,ij->i', np.cross(b - a, c - a), n[f].sum(1)) < 0
        f[turned] = f[turned][:, [0, 2, 1]]
        parts.append((name, p, f, [tones[i] for i in raw['c'][f[:, 0]]] if version == 1 else ['pintura'] * len(f)))
    return parts


def check(path, below=True, rays=46):
    parts = read(path) if path.endswith('.bytes') else None
    if not parts: return None
    points, faces, owner, tone, base = [], [], [], [], 0
    for name, p, f, tones in parts:
        points.append(p), faces.append(f + base)
        owner += [name] * len(f)
        tone += tones
        base += len(p)
    p, f = np.concatenate(points), np.concatenate(faces)
    if len(f) > 400000: return None
    lo, hi = p.min(0), p.max(0)
    middle, r = (lo + hi) / 2, np.linalg.norm(hi - lo) / 2
    if r < 1e-6: return None
    tree = BVHTree.FromPolygons(p.tolist(), f.tolist())
    a, b, c = (p[f[:, i]] for i in range(3))
    normal = np.cross(b - a, c - a)
    normal /= np.maximum(np.linalg.norm(normal, axis=1, keepdims=True), 1e-15)
    step, near = r / rays * 2, r * 0.004
    worst, total, seen = {}, 0, 0
    views = [(g + 7, e) for e in (8, 38, -38) for g in range(0, 360, 60)] + [(0, 88), (0, -88)]
    if not below: views = [w for w in views if w[1] > 0]
    for turn, tilt in views:
        g, e = np.radians(turn), np.radians(tilt)
        eye = np.array([np.sin(g) * np.cos(e), np.sin(e), np.cos(g) * np.cos(e)])
        u = np.array([np.cos(g), 0, -np.sin(g)])
        v = np.cross(eye, u)
        way = Vector(-eye)
        spots = np.arange(-rays // 2, rays // 2 + 1) * step
        for i in spots:
            for j in spots:
                hit = tree.ray_cast(Vector(middle + u * i + v * j + eye * (r * 1.5)), way, r * 4)
                q = hit[2]
                if q is None: continue
                seen += 1
                if normal[q] @ eye > -0.12: continue
                if any(normal[w[2]] @ eye > 0 for w in tree.find_nearest_range(hit[0], near)): continue
                total += 1
                key = (owner[q], tone[q])
                worst.setdefault(key, []).append((turn, tilt))
    return total, seen, worst, 2 * r


def directions(n):
    k = np.arange(n) + 0.5
    high = 1 - 2 * k / n
    turn = np.pi * (1 + 5 ** 0.5) * k
    return np.stack([np.cos(turn) * np.sqrt(1 - high * high), high, np.sin(turn) * np.sqrt(1 - high * high)], axis=1)


def close(path, below=True, n=72):
    result = check(path, below)
    if result is None: return 0
    keys = {k for k, hits in result[2].items() if len(hits) >= 9}
    if not keys: return 0
    data = open(path, 'rb').read()
    version, total = struct.unpack_from('<ii', data, 4)
    if version != 1: return 0
    parts = read(path)
    p = np.concatenate([q[1] for q in parts])
    base = np.cumsum([0] + [len(q[1]) for q in parts])
    f = np.concatenate([q[2] + b for q, b in zip(parts, base)])
    r = np.linalg.norm(p.max(0) - p.min(0)) / 2
    tree = BVHTree.FromPolygons(p.tolist(), f.tolist())
    ways = directions(n)
    a, b, c = (p[f[:, i]] for i in range(3))
    normal = np.cross(b - a, c - a)
    area = np.linalg.norm(normal, axis=1)
    normal /= np.maximum(area[:, None], 1e-15)
    twin = {}
    for i in np.nonzero(area > 1e-12)[0]:
        key = tuple(sorted(map(tuple, np.round(p[f[i]] / r, 4).tolist())))
        twin.setdefault(key, []).append(i)
    paired = set()
    for group in twin.values():
        for i in group:
            if any(normal[i] @ normal[j] < -0.9 for j in group): paired.add(i)
    shown = np.zeros(len(f), bool)
    owner = [(q[0], t) for q in parts for t in q[3]]
    for i in range(len(f)):
        if owner[i] not in keys or area[i] <= 1e-12 or i in paired: continue
        back = ways[ways @ normal[i] < -0.15]
        for w in ((1 / 3, 1 / 3, 1 / 3), (0.7, 0.15, 0.15), (0.15, 0.7, 0.15), (0.15, 0.15, 0.7)):
            spot = Vector(a[i] * w[0] + b[i] * w[1] + c[i] * w[2] - normal[i] * r * 0.0015)
            free = sum(tree.ray_cast(spot, Vector(d), r * 4)[2] is None for d in back)
            if free >= 2:
                shown[i] = True
                break
    if not shown.any(): return 0
    out, at, start = bytearray(data[:12]), 12, 0
    for _ in range(total):
        first = at
        for _ in range(2): at += 4 + struct.unpack_from('<i', data, at)[0]
        points, corners, tones, bones = struct.unpack_from('<4i', data, at + 12)
        head = at + 12
        at += 28
        for _ in range(tones + bones): at += 4 + struct.unpack_from('<i', data, at)[0]
        names = data[head + 16:at]
        raw = np.frombuffer(data, dtype=[('p', '<f4', 3), ('n', '<f4', 3), ('c', '<i4')], count=points, offset=at)
        at += points * 28
        tris = np.frombuffer(data, dtype='<i4', count=corners, offset=at).reshape(-1, 3)
        at += corners * 4
        skin = np.frombuffer(data, dtype='V32', count=points if bones else 0, offset=at)
        at += points * 32 if bones else 0
        if not corners:
            out += data[first:at]
            continue
        pick = shown[start:start + len(tris)]
        start += len(tris)
        used, back = np.unique(tris[pick], return_inverse=True)
        extra = raw[used].copy()
        extra['p'] -= extra['n'] * r * 0.0012
        extra['n'] = -extra['n']
        added = back.reshape(-1, 3)[:, [0, 2, 1]] + points
        out += data[first:head] + struct.pack('<4i', points + len(used), corners + added.size, tones, bones) + names
        out += raw.tobytes() + extra.tobytes() + tris.tobytes() + added.astype('<i4').tobytes()
        if bones: out += skin.tobytes() + skin[used].tobytes()
    open(path, 'wb').write(out)
    return int(shown.sum())


open_on_purpose = ('_vestida', 'icone_', '_mov', '_anima', 'efeito', 'medusa', 'eco_pecas', 'verme_pecas', 'marca', 'cova', 'Tunel')


def ensure(path, name):
    if name.startswith(ground) or any(w in name for w in open_on_purpose): return
    count = close(path)
    if count: print('FACES FECHADAS', name, count)


def main():
    args = sys.argv[sys.argv.index('--') + 1:]
    share, shares, repair = 0, 1, False
    names = []
    for a in args:
        if a == '-fecha': repair = True
        elif a.startswith('-parte='): share, shares = (int(x) for x in a[7:].split('/'))
        else: names.append(a)
    listed = []
    for folder, _, files in os.walk(modelos):
        for file in files:
            if not file.endswith('.bytes'): continue
            rel = os.path.relpath(os.path.join(folder, file), modelos).replace('\\', '/')[:-6]
            if names and not any(rel == n or rel.startswith(n + '/') for n in names): continue
            listed.append((os.path.getsize(os.path.join(folder, file)), rel))
    listed.sort(reverse=True)
    for i, (_, rel) in enumerate(listed):
        if i % shares != share: continue
        if repair:
            try: count = close(os.path.join(modelos, rel + '.bytes'), not rel.startswith(ground))
            except Exception as problem:
                print('FACE ERRO', rel, repr(problem))
                continue
            if count: print('FECHOU %s +%d triangulos' % (rel, count))
            continue
        try: result = check(os.path.join(modelos, rel + '.bytes'), not rel.startswith(ground))
        except Exception as problem:
            print('FACE ERRO', rel, problem)
            continue
        if result is None: continue
        total, seen, worst, size = result
        for key, hits in sorted(worst.items(), key=lambda k: -len(k[1]))[:4]:
            if len(hits) >= 40: print('FACE %5d %5.1f%% %s | %s | %s | de %s' % (len(hits), 100 * len(hits) / max(seen, 1), rel, key[0], key[1], max(set(hits), key=hits.count)))


if '--' in sys.argv and os.path.basename(__file__) in ' '.join(sys.argv): main()
