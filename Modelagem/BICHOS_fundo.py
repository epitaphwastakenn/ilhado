import ilhado_blender
from BICHOS_corpo import *

ilhado_blender.glowing |= {'DeepGlow', 'LureGlow'}
pele, escura, clara = 'DeepSkin', 'DeepSkinDark', 'DeepPale'


def craca(pile, spot, normal, size, bone, seed=1, tone='Bone', shade='MummyCloth'):
    random = sorte.Random(seed)
    n = 8 if size > 0.03 else 6
    frame = facing(normal, (0.3, 1, 0.2))
    lean = euler(random.uniform(-9, 9), random.uniform(-9, 9), random.uniform(0, 45))
    ring = lambda r, z, w=0.0, d=0.0: [(math.cos(math.tau * k / n) * (r + w * (k % 2)), math.sin(math.tau * k / n) * (r + w * (k % 2)), z + d * (k % 2)) for k in range(n)]
    layers = [ring(1.0, -0.3, 0.12), ring(0.82, 0.42, 0.1), ring(0.52, 0.95, 0.03, 0.14), ring(0.36, 0.86, 0.02, 0.1), ring(0.24, 0.42)]
    points = [vec(*spot) + frame @ lean @ (vec(*p) * size) for layer in layers for p in layer] + [vec(*spot) + frame @ lean @ vec(0, 0, 0.4 * size)]
    for tones, rows in ((((tone, shade), (0, 1)), ((shade, shade), (2,)), (('Black', 'Black'), (3,)))):
        for side in (0, 1):
            faces = []
            for row in rows:
                for k in range(n):
                    if k % 2 != side: continue
                    a, b, c, d = row * n + k, row * n + (k + 1) % n, (row + 1) * n + k, (row + 1) * n + (k + 1) % n
                    faces += [(a, b, d), (a, d, c)]
            if rows == (3,): faces += [(4 * n + k, 4 * n + (k + 1) % n, 5 * n) for k in range(n) if k % 2 == side]
            pile.raw(points, faces, tones[side], bone, 34)
    return pile


class Fundo(Corpo):
    def __init__(self, name, **q):
        super().__init__(name, 'BICHOS', **q)

    def limb(self, s):
        e = 'E' if s < 0 else 'D'
        return e, self.at('braco' + e), self.at('antebraco' + e), self.at('mao' + e), self.at('coxa' + e), self.at('canela' + e), self.at('pe' + e)


def dono(m, bones=None):
    def bone(spot):
        table = m.weights(np.asarray([spot], float))
        names = [n for n in table if bones is None or n in bones]
        return max(names, key=lambda n: table[n][0])
    return bone


def olho(pile, glow, center, radius, look, bone, ball='RotPale', lid=escura, tone='DeepGlow', angry=16, open_=0.36, tilt=0, pupil=None):
    pile.sphere(center, radius, ball, bone, look @ euler(90), 6, 12, False, 0.0, 0.62)
    glow.sphere(center + look @ vec(0, 0, radius * 0.82), (radius * 0.66, radius * 0.66, radius * 0.34), tone, bone, look, 7, 14)
    if pupil: pile.sphere(center + look @ vec(0, 0, radius * 1.1), (radius * 0.16, radius * 0.4, radius * 0.1), pupil, bone, look, 4, 7)
    if lid: pile.lid(center, radius, lid, bone, open_, angry, 20, tilt, False, 1.24, 0.1, 4, 12)


def colonia(pile, m, origin, direction, spread, count, size, bone, seed=1, layer=None, gap=0.8, tone='Bone', shade='MummyCloth', flat=0.0):
    random = sorte.Random(seed)
    direction = unit(vec(*direction))
    frame = facing(direction, (0.1, 1, 0.3))
    placed = []
    for i in range(count * 14):
        if len(placed) >= count: break
        r = spread * math.sqrt(random.random())
        a = random.uniform(0, math.tau)
        big = 1 - 0.55 * r / spread
        s = random.uniform(size[0], size[1]) * big
        start = vec(*origin) + frame @ vec(math.cos(a) * r, math.sin(a) * r, 0)
        spot, n = onto(m, start, direction, 0.0, 0.6, layer)
        if np.linalg.norm(spot - start) < 1e-6 or n @ direction < 0.15: continue
        if any(np.linalg.norm(spot - q) < (s + t) * gap for q, t in placed): continue
        placed.append((spot, s))
        craca(pile, spot, n, s, bone if isinstance(bone, str) else bone(spot), seed * 31 + i, tone, shade)
    return placed


def mexilhao(pile, spot, normal, size, bone, spin=0.0, tone='DeepBlack', rim='DeepBlue'):
    frame = facing(normal, (0, 1, 0.1)) @ euler(0, 0, spin)
    outline = [(0.0, -1.0), (0.34, -0.72), (0.52, -0.1), (0.46, 0.45), (0.2, 0.86), (-0.12, 0.9), (-0.34, 0.5), (-0.36, -0.2), (-0.2, -0.75)]
    for s in (-1, 1):
        turn = frame @ euler(0, 0, 0) @ euler(0, s * 62, 0)
        pile.slab([(x * size, y * size) for x, y in outline], 0.2 * size, tone if s > 0 else rim, bone, turn, vec(*spot) + frame @ vec(s * 0.12 * size, 0, 0.36 * size), 0.42, 50, False, None, 0.16 * size)
    return pile


def curva(path, count):
    path = [vec(*p) for p in path]
    fine = []
    for i in range(count):
        t = i / (count - 1) * (len(path) - 1)
        k = min(int(t), len(path) - 2)
        u = t - k
        a, b = path[max(0, k - 1)], path[min(len(path) - 1, k + 2)]
        p, q = path[k], path[k + 1]
        fine.append((2 * u ** 3 - 3 * u ** 2 + 1) * p + (u ** 3 - 2 * u ** 2 + u) * (q - a) / 2 + (3 * u ** 2 - 2 * u ** 3) * q + (u ** 3 - u ** 2) * (b - p) / 2)
    return fine


def anel(pile, center, frame, z0, z1, r, inner, tone, bone, n=18, crease=30, bevel=0.0):
    at = lambda x, y, z: vec(*center) + frame @ vec(x, y, z)
    profile = [(z0, inner), (z0, r - bevel), (z0 + bevel, r), (z1 - bevel, r), (z1, r - bevel), (z1, inner)] if bevel else [(z0, inner), (z0, r), (z1, r), (z1, inner)]
    points = [at(math.cos((k + 0.5) * math.tau / n) * q, math.sin((k + 0.5) * math.tau / n) * q, z) for z, q in profile for k in range(n)]
    faces, rows = [], len(profile)
    for i in range(rows):
        for k in range(n):
            a, b, c, d = i * n + k, i * n + (k + 1) % n, ((i + 1) % rows) * n + k, ((i + 1) % rows) * n + (k + 1) % n
            faces += [(a, b, d), (a, d, c)]
    middle = vec(*center) + frame @ vec(0, 0, (z0 + z1) / 2)
    p, q, s = (points[f] for f in faces[2 * n * (rows // 2 - 1)])
    out = p - middle
    out = out - frame[:, 2] * (out @ frame[:, 2])
    if np.cross(q - p, s - p) @ out < 0: faces = [f[::-1] for f in faces]
    return pile.raw(points, faces, tone, bone, crease)


def alga(pile, path, wide, tone, bone, thick=0.007, wave=0.35, seed=1, normal=None, tip=0.12):
    path = np.asarray(path, float)
    random = sorte.Random(seed)
    phase = random.uniform(0, 6)
    count = max(5, len(path) * 2)
    fine = curva(path, count)
    rows = []
    for i, p in enumerate(fine):
        t = i / (count - 1)
        along_ = unit(fine[min(i + 1, count - 1)] - fine[max(i - 1, 0)])
        out = unit(vec(*(normal(p) if callable(normal) else normal))) if normal is not None else unit(vec(p[0], 0.05, p[2]))
        side = unit(np.cross(along_, out))
        out = np.cross(side, along_)
        w = wide * (0.55 + 0.45 * math.sin(math.pi * min(1, t * 1.6 + 0.1))) * (1 - (1 - tip) * max(0, (t - 0.55) / 0.45) ** 1.6)
        curl = math.sin(i * 2.1 + phase) * wave * w * t
        rows.append([p - side * w / 2 + out * (curl - w * 0.1), p + out * w * 0.12, p + side * w / 2 - out * (curl * 0.8 + w * 0.1)])
    return pile.sheet(rows, tone, bone, thick, 55)


def pingos(glow, m, points, direction, size, bone, tone='DeepGlow', layer=None):
    for p in points:
        spot, n = onto(m, p, direction(p) if callable(direction) else direction, 0.0, 0.5, layer)
        glow.sphere(spot, (size, size, size * 0.5), tone, bone if isinstance(bone, str) else bone(spot), facing(n), 3, 7)
    return glow


def tentaculo(pile, path, start, end, tone, under, bone, sides=8, suckers=0.0, up=(0, 1, 0), twist=0.0):
    path = np.asarray(path, float)
    n = len(path)
    radii = [start + (end - start) * (i / (n - 1)) ** 0.85 for i in range(n)]
    pile.tube(path, radii, tone, bone, sides, 70, 0.92, up)
    if not suckers: return pile
    side = None
    for i in range(1, n - 1):
        t = unit(path[i + 1] - path[i - 1])
        if side is None: side = np.cross(up, t)
        side = unit(side - t * (side @ t))
        low = -np.cross(t, side)
        for s in (-1, 1):
            c = path[i] + low * radii[i] * 0.78 + side * s * radii[i] * 0.42
            pile.sphere(c, (radii[i] * 0.34 * suckers, radii[i] * 0.34 * suckers, radii[i] * 0.22), under, bone, facing(low + side * s * 0.4), 4, 7)
    return pile


def mostra(label, entries, size=(1800, 760), eye=(0.0, 1.5, 9.5), look=(0, 1.05, 0), lens=50, dark=False, sky=(0.46, 0.55, 0.56), spots=()):
    from DEADZONE_base import studio, photo, flip as swap
    stage = Corpo('foto')
    stage.bones = {}
    for k, (body, pose, x, z, yaw, names) in enumerate(entries):
        if hasattr(body, 'bake'): body.bake()
        stage.bones.update(body.bones)
        turn = euler(0, yaw)
        for name, pile, _ in body.parts:
            if names is not None and name.split(';')[1] not in names: continue
            shown = pose_pile(pile, body.bones, pose)
            shown.moved(turn, (x, pose.get('altura', 0) if isinstance(pose.get('altura', 0), (int, float)) else 0, z))
            stage.part(name + str(k), shown)
    stage.build()
    floor = bpy.data.meshes.new('chao')
    floor.from_pydata([(-30, -60, -0.002), (30, -60, -0.002), (30, 60, -0.002), (-30, 60, -0.002)], [], [(0, 1, 2, 3)])
    floor.materials.append(swatch('ConcreteDark' if not dark else 'BasaltDark'))
    bpy.context.scene.collection.objects.link(bpy.data.objects.new('chao', floor))
    if dark: studio((0.1, 0.16, 0.18), 0.16, 0.0)
    else: studio(sky, 0.8, 2.7, (50, 32))
    for at, color, power, size_ in spots:
        data = bpy.data.lights.new('l', 'POINT')
        data.energy, data.color, data.shadow_soft_size = power, color, size_
        lamp = bpy.data.objects.new('l', data)
        lamp.location = (-at[0], -at[2], at[1])
        bpy.context.scene.collection.objects.link(lamp)
    photo(label, eye, look, lens, size)
    return stage
