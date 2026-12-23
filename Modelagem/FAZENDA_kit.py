from VEIC_kit import *

rubber, lug, steel, edge = 'Rubber', 'ClothBlack', 'MetalPlate', 'SnowShadow'
frame, plate_dark, hazard = 'MetalDark', 'MetalPlateDark', 'Hazard'


def farm_wheel(name, center, radius, width, rim, dish, side, lugs=16, holes=8, sides=26, inner=0.6):
    x, y, z = center
    s = side
    half = width / 2
    core = radius * inner
    flat = radius * 0.955
    profile = [(0, -half * 0.5), (core, -half * 0.5), (core, -half * 0.88), (radius * 0.8, -half * 1.0), (radius * 0.92, -half * 0.92), (flat, -half * 0.7), (flat, half * 0.7), (radius * 0.92, half * 0.92), (radius * 0.8, half), (core * 1.05, half * 0.9), (core, half * 0.84), (core * 0.93, half * 0.42), (core * 0.78, half * 0.26), (core * 0.5, half * 0.46), (core * 0.34, half * 0.5), (core * 0.3, half * 0.78), (core * 0.2, half * 0.84), (0, half * 0.84)]
    tones = [plate_dark, plate_dark, rubber, rubber, lug, rubber, lug, rubber, lug, rim, rim, dish, rim, rim, dish, plate_dark, frame]
    parts = [lathe(center, [(r, a * s) for r, a in profile], tones, sides)]
    for i in range(holes):
        a = i * math.tau / holes + 0.2
        parts.append(drum((x + s * half * 0.35, y + math.sin(a) * core * 0.64, z + math.cos(a) * core * 0.64), core * 0.1, 0.03, black, (1, 0, 0), 8, 0.004))
    for i in range(6):
        a = i * math.tau / 6
        parts.append(drum((x + s * half * 0.52, y + math.sin(a) * core * 0.41, z + math.cos(a) * core * 0.41), core * 0.045, 0.035, frame, (1, 0, 0), 6, 0.003))
    for i in range(lugs):
        for k in (-1, 1):
            a = (i + (0.25 if k > 0 else -0.25)) * math.tau / lugs
            block = box((0, 0, 0), (width * 0.6, radius * 0.085, radius * 0.115), rubber, 0.008, (0, k * 27, 0))
            turn = Matrix.Rotation(a, 4, 'X')
            for v in block.data.vertices:
                v.co = turn @ (v.co + P(k * width * 0.23, flat + radius * 0.018, 0)) + P(x, y, z)
            parts.append(block)
    return join(name, parts, center)


def stripes(corners, normal, count, lift=0.004, first=hazard, second=black, slant=0.5):
    a, b, c, d = (Vector(p) for p in corners)
    normal = Vector(normal).normalized() * lift
    low = lambda t: a.lerp(b, t) + normal
    high = lambda t: d.lerp(c, t) + normal
    marks = [i / count for i in range(-count, count + 1)]
    verts, faces, tones = [], [], []
    for i in range(count):
        for tone, t0, t1 in ((first, i / count, (i + 0.5) / count), (second, (i + 0.5) / count, (i + 1) / count)):
            s = slant / count
            points = [low(t0), low(t1), high(min(1, t1 + s)), high(min(1, t0 + s))]
            verts += [tuple(p) for p in points]
            faces.append(tuple(range(len(verts) - 4, len(verts))))
            tones.append(tone)
    verts += [tuple(low(0)), tuple(high(slant / count)), tuple(high(0))]
    faces.append(tuple(range(len(verts) - 3, len(verts))))
    tones.append(second)
    obj = mesh('faixa', verts, faces, tones)
    reference = P(*normal) - P(0, 0, 0)
    for poly in obj.data.polygons:
        if poly.normal.dot(reference) < 0: poly.flip()
    return obj


def fang(root, tip, width, thick, color, across=(1, 0, 0), point=None):
    root, tip = Vector(root), Vector(tip)
    along = (tip - root).normalized()
    right = Vector(across)
    right = (right - along * right.dot(along)).normalized()
    flat = along.cross(right).normalized()
    middle = root + (tip - root) * 0.16
    verts = [root - right * width / 2, middle - flat * thick / 2, root + right * width / 2, middle + flat * thick / 2, tip]
    faces = [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4), (0, 1, 2, 3)]
    return mesh('dente', [tuple(v) for v in verts], faces, [color, point or color, point or color, color, color])


def bar(a, b, radius, color, sides=8): return tube([a, b], radius, color, sides)


def bolts(points, axis, radius=0.018, color=frame): return [drum(p, radius, 0.02, color, axis, 6, 0.003) for p in points]


def beacon(center, radius=0.075, height=0.13):
    x, y, z = center
    return [drum((x, y, z), radius * 1.2, 0.04, black, (0, 1, 0), 12, 0.008), drum((x, y + 0.02 + height / 2, z), radius, height, 'ClothOrange', (0, 1, 0), 12, 0.02)]


def lit_beacon(center, radius=0.075, height=0.13):
    x, y, z = center
    return [drum((x, y + 0.02 + height / 2, z), radius * 1.07, height * 1.04, 'Fire', (0, 1, 0), 12, 0.022)]


def check(path, angles=(28, 118, 208, 298), pitch=18, size=760, zoom=1.0):
    for material in bpy.data.materials: material.use_backface_culling = True
    preview(path, angles=angles, pitch=pitch, size=size, zoom=zoom)


def holes(name, angles=(10, 55, 100, 145, 190, 235, 280, 325), pitches=(-6, 12, 48), size=560):
    import numpy as np
    folder = root + '/shots/confere'
    os.makedirs(folder, exist_ok=True)
    glows = [o for o in bpy.context.scene.objects if o.name.endswith('Aceso')]
    for o in glows: o.hide_render = True
    worst = []
    for pitch in pitches:
        frames = []
        for cull in (True, False):
            for material in bpy.data.materials: material.use_backface_culling = cull
            path = '%s/%s_%d_%s.png' % (folder, name, pitch, 'com' if cull else 'sem')
            preview(path, angles=angles, pitch=pitch, size=size)
            shots = []
            for i in range(len(angles)):
                image = bpy.data.images.load('%s_%d.png' % (os.path.splitext(path)[0], i))
                shots.append(np.array(image.pixels[:]).reshape(size, size, 4)[:, :, :3])
                bpy.data.images.remove(image)
            frames.append(shots)
        for i, angle in enumerate(angles):
            wrong = (np.abs(frames[0][i] - frames[1][i]).max(axis=2) > 0.06)
            solid = wrong[1:-1, 1:-1] & wrong[:-2, 1:-1] & wrong[2:, 1:-1] & wrong[1:-1, :-2] & wrong[1:-1, 2:]
            worst.append((int(solid.sum()), int(wrong.sum()), pitch, angle, i))
    for o in glows: o.hide_render = False
    worst.sort(reverse=True)
    print('BURACOS', name, 'solidos', sum(w[0] for w in worst), 'borda', sum(w[1] for w in worst), 'piores', worst[:6])
