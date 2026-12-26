import sys, os, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

upright = Matrix(((1, 0, 0, 0), (0, 0, 1, 0), (0, -1, 0, 0), (0, 0, 0, 1)))
folder = os.path.join(root, 'shots', 'modelos')
args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []


def stand(p):
    bmesh.ops.transform(p.bm, matrix=upright, verts=p.bm.verts)
    p.pivot = Vector((upright @ p.pivot.to_4d())[:3])
    return p.finish()


def frame_of(way, hint=(1, 0, 0)):
    w = Vector(way).normalized()
    u = Vector(hint) - w * Vector(hint).dot(w)
    if u.length < 1e-4: u = Vector((0, 1, 0)) - w * w.y
    u.normalize()
    return u, w.cross(u), w


def shard(p, base, way, length, radius, tones, sides=6, thin=0.6, waist=0.7, root=0.78, turn=0.0, lean=0.0, hint=(1, 0, 0), middle=0.4):
    u, v, w = frame_of(way, hint)
    base = Vector(base)
    bm = bmesh.new()

    def ring(at, r):
        return [bm.verts.new(base + w * at + u * (math.cos(math.tau * (i + turn) / sides) * r * thin) + v * (math.sin(math.tau * (i + turn) / sides) * r)) for i in range(sides)]

    deep, body, tip_tones = tones
    cut = middle * waist
    rings = [ring(0, radius * root), ring(length * cut, radius * (root + (1 - root) * middle)), ring(length * waist, radius)]
    tip = bm.verts.new(base + w * length + v * (lean * radius))
    for i in range(sides):
        j = (i + 1) % sides
        bm.faces.new((rings[0][i], rings[0][j], rings[1][j], rings[1][i])).material_index = p.color(deep[i % len(deep)])
        bm.faces.new((rings[1][i], rings[1][j], rings[2][j], rings[2][i])).material_index = p.color(body[i % len(body)])
        bm.faces.new((rings[2][i], rings[2][j], tip)).material_index = p.color(tip_tones[i % len(tip_tones)])
    bm.faces.new(rings[0]).material_index = p.color(deep[0])
    p.merge(bm)


def solid(p, rings, paint, caps=(None, None), split=False, seed=1):
    dice = random.Random(seed)
    bm = bmesh.new()
    made = [[bm.verts.new(v) for v in ring] for ring in rings]
    for i in range(1, len(made)):
        n = len(made[i])
        for k in range(n):
            j = (k + 1) % n
            a, b, c, d = made[i - 1][k], made[i - 1][j], made[i][j], made[i][k]
            if split:
                pairs = ((a, b, c), (a, c, d)) if dice.random() < 0.5 else ((a, b, d), (b, c, d))
                for m, tri in enumerate(pairs): bm.faces.new(tri).material_index = p.color(paint(i - 1, k, m))
            else: bm.faces.new((a, b, c, d)).material_index = p.color(paint(i - 1, k, 0))
    for ring, color in zip((made[0], made[-1]), caps):
        if color: bm.faces.new(ring).material_index = p.color(color)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    p.merge(bm)


def between(keys, z):
    if z <= keys[0][0]: return keys[0][1]
    for (a, low), (b, high) in zip(keys, keys[1:]):
        if z <= b:
            k = (z - a) / (b - a)
            return low + (high - low) * k
    return keys[-1][1]


def smooth(keys, z):
    if z <= keys[0][0]: return keys[0][1]
    for i in range(len(keys) - 1):
        (a, low), (b, high) = keys[i], keys[i + 1]
        if z <= b:
            k = (z - a) / (b - a)
            before = keys[i - 1][1] if i > 0 else low * 2 - high
            after = keys[i + 2][1] if i + 2 < len(keys) else high * 2 - low
            return 0.5 * ((2 * low) + (high - before) * k + (2 * before - 5 * low + 4 * high - after) * k * k + (3 * low - before - 3 * high + after) * k ** 3)
    return keys[-1][1]


def rock(p, spans, tones, seed, rough=3.0, step=1):
    dice = random.Random(seed)
    rings = []
    for z, low, high, half in spans:
        wide = high - low
        cut = min(wide * 0.34, half * 0.8)
        side = [(half * 0.42, high), (half * 0.94, high - cut), (half, low + wide * 0.52), (half * 0.9, low + cut), (half * 0.46, low)]
        points = side + [(-x, y) for x, y in reversed(side)]
        rings.append([Vector((x + dice.uniform(-1, 1) * rough * 0.7, y + dice.uniform(-1, 1) * rough, z + dice.uniform(-1, 1) * rough * 1.5)) for x, y in points])

    def paint(i, k, m):
        pick = dice.random()
        light = k in (0, 1, 7, 8)
        return tones[0] if pick < (0.24 if light else 0.1) else tones[2] if pick > (0.72 if light else 0.5) else tones[1]

    solid(p, rings, paint, (tones[1], tones[1]), split=True, seed=seed)


def band(p, color, path, half, wide):
    rings = []
    for (y, z), w in zip(path, wide if hasattr(wide, '__len__') else [wide] * len(path)):
        rings.append([Vector((half, y - w, z)), Vector((half, y + w, z)), Vector((-half, y + w, z)), Vector((-half, y - w, z))])
    solid(p, rings, lambda i, k, m: color, (color, color))


def wrapped(p, cord, base, low, high, radius, turns, thick=3.4, flat=0.8, cross=False, oval=1.0):
    p.lathe([(low, 0, base), (low, radius * 0.93, base), ((low + high) / 2, radius, base), (high, radius * 0.93, base), (high, 0, base)], sides=10)
    for way in ((1, -1) if cross else (1,)):
        path = []
        count = int(turns * 9)
        for i in range(count + 1):
            a = way * i / count * math.tau * turns
            k = i / count
            r = radius * (0.93 + 0.07 * math.sin(k * math.pi)) + 0.4
            path.append((math.cos(a) * r, math.sin(a) * r, low + 5 + (high - low - 10) * k))
        p.sweep(cord, path, thick, sides=5, flat=flat)


def collar(p, color, dark, z, radius, tall, sides=10, squash=1.0):
    with p.under(Matrix.Translation((0, 0, z)) @ Matrix.Diagonal((squash, 1, 1, 1))):
        p.lathe([(-tall / 2, radius * 0.7, dark), (-tall / 2, radius * 0.92, dark), (-tall * 0.28, radius, color), (tall * 0.28, radius, color), (tall / 2, radius * 0.92, dark), (tall / 2, radius * 0.7, dark), (-tall / 2, radius * 0.7, dark)], sides=sides)


def close(name, pieces):
    triangles(pieces)
    export('MELEE/' + name, pieces)


def lamps(mood):
    if mood == 'dark': return (0.02, 0.05, 0.07), 0.9, [light('SUN', 1.1, (math.radians(48), 0, math.radians(35)), (0.55, 0.85, 1)), light('SUN', 0.5, (math.radians(70), 0, math.radians(215)), (1, 0.75, 0.5))]
    return (0.36, 0.43, 0.5), 0.75, [light('SUN', 3.0, (math.radians(48), 0, math.radians(35))), light('SUN', 1.0, (math.radians(65), 0, math.radians(215)))]


def photo(path, matrix, fov=None, width=None, size=(960, 540), mood='day'):
    sky, power, made = lamps(mood)
    scene = studio(size, sky, power)
    data = bpy.data.cameras.new('camera')
    if width:
        data.type = 'ORTHO'
        data.ortho_scale = width * 0.001
    else:
        data.sensor_fit = 'VERTICAL'
        data.angle_y = math.radians(fov)
    data.clip_start, data.clip_end = 0.005, 50
    camera = bpy.data.objects.new('camera', data)
    camera.matrix_world = matrix
    scene.collection.objects.link(camera)
    scene.camera = camera
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    for item in made + [camera]: bpy.data.objects.remove(item, do_unlink=True)


def look(path, eye, target, up=(0, 1, 0), **how):
    a, b = flip @ (Vector(eye) * 0.001), flip @ (Vector(target) * 0.001)
    ahead = (b - a).normalized()
    top = (flip.to_3x3() @ Vector(up)).normalized()
    side = ahead.cross(top).normalized()
    photo(path, Matrix.Translation(a) @ Matrix((side, side.cross(ahead), -ahead)).transposed().to_4x4(), **how)


def euler(x, y, z):
    return Matrix.Rotation(math.radians(y), 4, 'Y') @ Matrix.Rotation(math.radians(x), 4, 'X') @ Matrix.Rotation(math.radians(z), 4, 'Z')


def held(path, grip, lift, yaw, roll, slide=0.0, mood='day', size=(1600, 900)):
    place = Matrix.Translation(Vector(grip) * 0.001) @ euler(-lift, yaw, roll) @ Matrix.Translation((0, 0, slide * 0.001)) @ euler(90, 0, 0)
    world = flip @ place @ flip.inverted()
    camera = Matrix(((-1, 0, 0, 0), (0, 0, 1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))
    photo(path, world.inverted() @ camera, fov=52, size=size, mood=mood)


closes = {'foice_lume': ((1700, 1300, 1500), (0, 850, 190), 640), 'sabre_sineiro': ((1500, 700, 1700), (0, 90, -10), 420)}


def photos(name, low, high, wide, mood='day'):
    middle, tall = (low + high) / 2, (high - low) * 1.08
    base = os.path.join(folder, name + '_')
    size = (int(1100 * wide / tall), 1100)
    shift = {'foice_lume': 260, 'sabre_sineiro': -30}.get(name.replace('_noite', ''), 0)
    look(base + 'lado.png', (3000, middle, shift), (0, middle, shift), width=tall, size=size, mood=mood)
    look(base + 'outro.png', (-2400, middle + 300, 1800 + shift), (0, middle, shift), width=tall, size=size, mood=mood)
    look(base + 'fio.png', (1300, middle + 400, 2700 + shift), (0, middle, shift), width=tall, size=size, mood=mood)
    eye, target, width = closes.get(name.replace('_noite', ''), ((1500, 700, 1700), (0, 60, 0), 460))
    look(base + 'punho.png', eye, target, width=width, size=(900, 1100), mood=mood)


pink = (['GeodePurple', 'LichPurple', 'GeodePurple'], ['LumeViolet', 'GeodePurple', 'GeodePink'], ['GeodePink', 'LumeViolet', 'GeodePink', 'LumeWhite', 'GeodePink', 'LumeViolet'])
violet = (['LichPurple', 'GeodePurple'], ['GeodePurple', 'LumeViolet', 'GeodePurple'], ['LumeViolet', 'GeodePink', 'LumeViolet'])
stone = ['CavernRockLight', 'CavernRock', 'CavernRockDark']


def grip(p, low, high, radius, leather='CharLeatherDark', strap='CharStrap', wire='AgedGold', turns=9, thick=6.4):
    p.lathe([(low, 0, leather), (low, radius * 0.9, leather), (low * 0.7 + high * 0.3, radius, leather), (low * 0.3 + high * 0.7, radius * 0.97, leather), (high, radius * 0.9, leather), (high, 0, leather)], sides=10)
    for color, wide, shift, out in ((strap, thick, 0.0, 0.2), (wire, 1.5, 0.5, 1.5)):
        path = []
        count = int(turns * 8)
        for i in range(count + 1):
            k = i / count
            a = (k * turns + shift) * math.tau
            r = radius * (0.92 + 0.06 * math.sin(k * math.pi)) + out
            path.append((math.cos(a) * r, math.sin(a) * r, low + 6 + (high - low - 12) * k))
        p.sweep(color, path, wide, sides=4, flat=0.62 if color == strap else 1)


def vein(p, color, path, height, wide):
    path = [(y0 + (y1 - y0) * k / 3, z0 + (z1 - z0) * k / 3) for (y0, z0), (y1, z1) in zip(path, path[1:]) for k in range(3)] + [path[-1]]
    for side in (-1, 1):
        points = [(side * height(y, z), y, z) for y, z in path]
        p.sweep(color, points, [wide * 0.3] + [wide * (0.8 + 0.4 * ((i * 7) % 3) / 2) for i in range(len(path) - 2)] + [wide * 0.2], sides=4, flat=1.5, up=(1, 0, 0))


def agate(p, path, layers, dice):
    ripple = [dice.uniform(-2.6, 2.6) for _ in path]
    reach = 0
    for color, wide, half, way in layers:
        p_in = [(y + way * (reach + wide / 2) + ripple[i] * min(1, reach / 8), z) for i, (y, z) in enumerate(path)]
        band(p, color, p_in, half, [wide / 2 + 1.2 + dice.uniform(-0.6, 0.9) for _ in path])
        reach += wide


def montante_geodo():
    dice = random.Random(41)
    body = Peca('Corpo', smooth=30)
    shell = Peca('Pedra', smooth=4)
    heart = Peca('Fio', smooth=2)

    back = [(70, 38), (120, 58), (180, 72), (260, 80), (350, 76), (440, 82), (530, 80), (620, 72), (720, 70), (810, 60), (900, 50), (985, 36), (1060, 22), (1120, 10)]
    front = [(70, -38), (120, -60), (180, -76), (260, -82), (340, -78), (420, -70), (490, -58), (545, -38), (600, -45), (665, -24), (725, -31), (795, -11), (850, -19), (920, -3), (985, -10), (1060, 2), (1120, 6)]
    thick = [(70, 25), (170, 28), (430, 27), (640, 24), (860, 18), (1120, 6)]
    open_back = [(150, 3), (190, 26), (240, 39), (320, 43), (400, 41), (455, 29), (505, 6)]
    open_front = [(150, -3), (190, -27), (240, -40), (320, -42), (385, -35), (440, -18), (505, 4)]

    rock(shell, [(z, between(front, z), between(back, z), between(thick, z)) for z in (70, 102, 130, 158)], stone, 3, 2.8)
    rock(shell, [(z, between(open_back, z), between(back, z), between(thick, z)) for z in range(150, 512, 40)], stone, 5, 3.6)
    rock(shell, [(z, between(front, z), between(open_front, z), between(thick, z) * 0.96) for z in range(150, 512, 40)], stone, 8, 3.4)
    rock(shell, [(z, between(front, z), between(back, z), between(thick, z)) for z in (490, 534, 584, 632, 684, 730, 784, 830, 884, 930, 984, 1034, 1080, 1120)], stone, 13, 4.0)

    def face(y, z):
        low, high, half = between(front, z), between(back, z), between(thick, z)
        cut = min((high - low) * 0.34, half * 0.8)
        return half * between([(low, 0.46), (low + cut, 0.9), (low + (high - low) * 0.52, 1), (high - cut, 0.94), (high, 0.42)], y) - 0.6

    layers = lambda way: [('OldBone', 7, 21, way), ('GeodePurple', 6, 18.5, way), ('OldBone', 3.5, 17, way), ('GeodePurple', 9, 14.5, way)]
    agate(body, [(between(front, z) + 3, z) for z in range(478, 1090, 38)], layers(-1), dice)
    agate(body, [(between(open_back, z) + 3, z) for z in range(150, 512, 24)], [('OldBone', 5, 23, -1), ('GeodePurple', 4, 20.5, -1), ('OldBone', 2.4, 19, -1), ('LichPurple', 5, 17.5, -1)], dice)
    agate(body, [(between(open_front, z) - 3, z) for z in range(150, 512, 24)], [('OldBone', 5, 23, 1), ('GeodePurple', 4, 20.5, 1), ('OldBone', 2.4, 19, 1), ('LichPurple', 5, 17.5, 1)], dice)

    for side, edge in ((1, open_back), (-1, open_front)):
        for i in range(30):
            z = 176 + i * 10.4 + dice.uniform(-4, 4)
            deep = between(edge, z)
            if abs(deep) < 9: continue
            long = min(abs(deep) * 0.86, dice.uniform(15, 40) * (1.12 if i % 5 == 2 else 0.8))
            x = (-10, 5, -3, 11, 0)[i % 5]
            shard(heart, (x, deep - side * 11, z), (x * 0.018 + dice.uniform(-0.12, 0.12), -side, dice.uniform(-0.15, 0.6)), long + 5, 5.5 + long * 0.16, pink if i % 3 else violet, thin=0.95, turn=dice.random())
    for z, way in ((172, 1), (476, -1)):
        for x in (-8, 0, 8): shard(heart, (x, (x + 2) * 0.6, z), (x * 0.03, dice.uniform(-0.3, 0.3), way), dice.uniform(24, 36), 8, pink, thin=0.95, turn=dice.random())

    reach = [(500, -84), (600, -106), (760, -108), (900, -94), (1020, -70), (1130, -40), (1270, 2)]
    for i, tall in enumerate((588, 664, 742, 820, 898, 976, 1056, 1136)):
        low = tall - 176 + i * 4
        base = Vector((dice.uniform(-2, 2), between(front, max(low, 470)) + 6, max(low, 470)))
        tip = Vector((0, between(reach, tall), tall))
        shard(heart, base, tip - base, (tip - base).length, 34 - i * 1.3, pink if i % 2 else violet, thin=0.42, waist=0.56, lean=-0.2)
    for i, tall in enumerate((548, 630, 706, 786, 862, 942, 1020)):
        low = tall - 104
        side = 1 if i % 2 else -1
        base = Vector((side * 9, between(front, max(low, 470)) + 2, max(low, 470)))
        tip = Vector((side * 12, between(reach, tall) * 0.74, tall))
        shard(heart, base, tip - base, (tip - base).length, 16, violet if i % 2 else pink, thin=0.62, waist=0.6, turn=0.4)
    shard(heart, (0, 6, 1010), (0, -0.02, 1), 280, 34, pink, thin=0.44, waist=0.46, lean=-0.1)
    shard(heart, (5, 26, 985), (0.03, 0.05, 1), 176, 19, violet, thin=0.6, waist=0.56)
    shard(heart, (-6, -14, 1000), (-0.03, -0.14, 1), 170, 18, violet, thin=0.6, waist=0.56)
    for z, y, way, length in ((296, 74, (0.25, 1, 0.55), 40), (318, 76, (-0.35, 1, 0.95), 30), (560, 76, (-0.2, 1, 0.9), 50), (582, 72, (0.4, 0.9, 0.7), 33), (540, 78, (0.15, 1, 0.25), 27), (800, 56, (0.1, 1, 1.5), 48), (818, 56, (-0.4, 1, 1.0), 28)):
        shard(heart, (0, y - 9, z), way, length + 9, 10.5, violet if z % 4 else pink, thin=0.95, turn=dice.random())
    for z, y, x, way, length in ((520, 34, 1, (1, 0.1, 0.9), 30), (536, 46, 1, (1, 0.4, 0.5), 21), (700, 28, -1, (-1, 0.1, 0.9), 28), (686, 16, -1, (-1, -0.4, 0.5), 20)):
        shard(heart, (x * 14, y, z), way, length + 8, 8.5, pink, thin=1, hint=(0, 1, 0), turn=dice.random())

    vein(body, 'AgedGold', [(80, 500), (58, 522), (62, 560), (34, 588), (38, 634), (12, 664), (14, 700)], face, 3.4)
    vein(body, 'AgedGold', [(62, 560), (80, 590)], face, 2.6)
    vein(body, 'AgedGold', [(-80, 214), (-60, 236), (-64, 272), (-46, 296)], face, 3.2)
    vein(body, 'AgedGold', [(66, 760), (44, 792), (48, 836), (22, 872), (26, 914)], face, 2.8)

    for x in (-1, 1):
        body.plate('AgedGoldDark', [(30, -47), (30, 47), (92, 58), (150, 50), (112, 32), (178, 0), (112, -32), (150, -50), (92, -58)], 4.5, 2.4, x=x * 25.5)
        body.plate('AgedGold', [(40, -36), (40, 36), (86, 44), (118, 42), (98, 25), (150, 0), (98, -25), (118, -42), (86, -44)], 3, 2, x=x * 31)
        body.plate('AgedGoldDark', [(48, -13), (48, 13), (74, 21), (100, 0), (74, -21)], 1.4, 0.8, x=x * 34.6)
        shard(heart, (x * 32, 0, 73), (x, 0, 0), 15, 13, pink, sides=6, thin=1.25, waist=0.32, hint=(0, 0, 1))
    body.block('AgedGoldDark', (0, 0, 44), (54, 78, 26), bevel=9)
    for side in (-1, 1):
        rock(shell, [(38, side * 52 - 15, side * 52 + 15, 15), (52, side * 58 - 24, side * 58 + 24, 22), (74, side * 60 - 22, side * 60 + 22, 21), (90, side * 58 - 12, side * 58 + 12, 12)], stone, 20 + side, 2.6)
        shard(heart, (0, side * 62, 62), (0, side, 0.2), 132, 18, pink, thin=0.72, waist=0.62, lean=side * 0.2)
        shard(heart, (3, side * 60, 76), (0.04, side, 0.72), 88, 13.5, violet, thin=0.8, waist=0.62, turn=0.3)
        shard(heart, (-4, side * 62, 50), (-0.05, side, -0.3), 62, 11.5, violet, thin=0.8, waist=0.6, turn=0.2)
        for x, z, rise in ((1, 80, 14), (-1, 80, 14), (1, 46, -10), (-1, 46, -10)):
            body.sweep('AgedGold', spline([(x * 21, side * 30, z - rise * 0.6), (x * 25, side * 58, z), (x * 21, side * 84, z - rise * 0.4), (x * 9, side * 101, z - rise * 1.1)], 3), [7.5, 7.5, 6.5, 0.8], sides=5, flat=0.8)

    grip(body, -262, 32, 16.6, turns=10)
    collar(body, 'AgedGold', 'AgedGoldDark', -114, 20.5, 14)
    collar(body, 'AgedGold', 'AgedGoldDark', 28, 22.5, 13)
    collar(body, 'AgedGold', 'AgedGoldDark', -264, 21.5, 15)
    for n in range(4):
        with body.under(spin(0, 0, 45 + n * 90)): body.sweep('AgedGold', spline([(17, 0, -266), (33, 0, -286), (36, 0, -312), (23, 0, -338)], 3), [6.5, 6.5, 5.5, 1], sides=5, flat=0.75)
    rock(shell, [(-346, -9, 9, 8), (-332, -24, 24, 22), (-310, -32, 32, 30), (-288, -29, 29, 27), (-272, -16, 16, 15)], stone, 31, 2.4)
    shard(heart, (0, 0, -330), (0.05, 0, -1), 56, 14, pink, thin=1)
    shard(heart, (8, 7, -328), (0.5, 0.35, -1), 36, 9.5, violet, thin=1)
    shard(heart, (-7, -9, -328), (-0.4, -0.5, -1), 34, 9.5, violet, thin=1)
    sprouts = []
    for n, (z, tall) in enumerate(((236, 88), (392, 106), (548, 124), (704, 138), (866, 152))):
        y = between(back, z) - 7
        root_at = Vector((0, y, z))
        part = Peca('Broto%d' % (n + 1), root_at, smooth=2)
        shard(part, root_at - Vector((0, 8, 6)), (dice.uniform(-0.12, 0.12), 0.86, 0.78), tall + 10, 13 + n, pink, thin=0.72, waist=0.58, turn=dice.random())
        for side in (-1, 1):
            shard(part, root_at + Vector((side * 7, -9, side * 9)), (side * 0.42, 1, 0.5 + side * 0.28), tall * 0.62 + 8, 9 + n * 0.6, violet, thin=0.86, waist=0.6, turn=dice.random())
        shard(part, root_at + Vector((3, -9, -20)), (0.1, 1, 0.06), tall * 0.46 + 8, 8 + n * 0.5, pink, thin=0.9, waist=0.6, turn=dice.random())
        shard(part, root_at + Vector((-4, -9, 24)), (-0.16, 0.8, 1.1), tall * 0.5 + 8, 8 + n * 0.5, violet, thin=0.9, waist=0.6, turn=dice.random())
        sprouts.append(part)
    pieces = [stand(body), stand(shell), stand(heart)] + [stand(one) for one in sprouts]
    close('montante_geodo', pieces)
    return pieces


def blade(p, rows, paint, caps=(None, None)):
    rings = []
    for z, points in rows: rings.append([Vector((x, y, z)) for x, y in points] + [Vector((-x, y, z)) for x, y in reversed(points)])
    count = len(rows[0][1])
    solid(p, rings, lambda i, k, m: paint(i, min(k, 2 * count - 2 - k) if k < 2 * count - 1 else count), caps)


def dot(p, color, y, z, high, half, x):
    for side in (-1, 1): p.plate(color, [(z - high, y), (z, y + half), (z + high, y), (z, y - half)], 0.9, 0, x=side * x)


def flame(p, base, tall, radius, tones, lean=(0, 0)):
    x, y, z = base
    rows = [(0, 0.35), (0.16, 0.86), (0.34, 1), (0.56, 0.72), (0.78, 0.36)]
    rings = [[Vector((x + math.cos(math.tau * i / 6) * r * radius + lean[0] * k * k * tall, y + math.sin(math.tau * i / 6) * r * radius + lean[1] * k * k * tall, z + k * tall)) for i in range(6)] for k, r in rows]
    tip = Vector((x + lean[0] * tall, y + lean[1] * tall, z + tall))
    rings.append([tip + Vector((math.cos(math.tau * i / 6), math.sin(math.tau * i / 6), 0)) * 0.3 for i in range(6)])
    solid(p, rings, lambda i, k, m: tones[min(i, len(tones) - 1)], (tones[0], tones[-1]))


def ribbon(p, color, back, points, widths, thick=0.9, hint=(1, 0, 0)):
    points = [Vector(q) for q in points]
    if not hasattr(widths, '__len__'): widths = [widths] * len(points)
    widths = ramp(widths, len(points)) if len(widths) != len(points) else widths
    rings = []
    for i, q in enumerate(points):
        ahead = (points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)]).normalized()
        out = (Vector(hint) - ahead * ahead.dot(Vector(hint))).normalized()
        side = ahead.cross(out)
        w = widths[i]
        rings.append([q + side * w + out * thick, q - side * w + out * thick, q - side * w - out * thick, q + side * w - out * thick])
    solid(p, rings, lambda i, k, m: color if k == 0 else back, (back, back))


def veil(p, z, scale, x, hood, body, dark):
    s = scale
    for side in (-1, 1):
        p.plate(dark, [(z - 30 * s, -21 * s), (z - 2 * s, -17 * s), (z + 16 * s, -14 * s), (z + 30 * s, 0), (z + 16 * s, 14 * s), (z - 2 * s, 17 * s), (z - 30 * s, 21 * s), (z - 24 * s, 0)], 1.6, 0.8, x=side * x)
        p.plate(hood, [(z - 28 * s, -17 * s), (z - 2 * s, -13 * s), (z + 14 * s, -10.5 * s), (z + 25 * s, 0), (z + 14 * s, 10.5 * s), (z - 2 * s, 13 * s), (z - 28 * s, 17 * s), (z - 22 * s, 0)], 1.6, 0.9, x=side * (x + 1.8))
        p.plate(body, [(z - 18 * s, -8 * s), (z - 2 * s, -7.5 * s), (z + 9 * s, -5.5 * s), (z + 15 * s, 0), (z + 9 * s, 5.5 * s), (z - 2 * s, 7.5 * s), (z - 18 * s, 8 * s), (z - 14 * s, 0)], 1.0, 0.5, x=side * (x + 3.4))


glyphs = {
    'a': [((-1, -1), (-1, 1)), ((-1, 1), (0.9, 0.35)), ((-1, 0.25), (0.9, -0.4))],
    'b': [((0, -1), (0, 1)), ((0, 1), (1, 0.4)), ((0, 1), (-1, 0.4)), ((-0.7, -1), (0.7, -1))],
    'c': [((-0.9, -1), (0.9, 0)), ((0.9, 0), (-0.9, 1)), ((-0.2, 0), (-0.9, 0))],
    'd': [((-0.8, -1), (-0.8, 1)), ((0.8, -1), (0.8, 1)), ((-0.8, 0.5), (0.8, -0.2))],
    'e': [((0, -1), (0, 1)), ((0, 0), (0.9, 0.6)), ((0, -0.4), (-0.9, 0.2))],
    'f': [((-0.8, -1), (0, 1)), ((0, 1), (0.8, -1)), ((-0.42, -0.1), (0.42, -0.1))]
}


def strokes(kind, y, z, half, tall, wide):
    for (y0, z0), (y1, z1) in glyphs[kind]:
        a, b = Vector((y + y0 * half, z + z0 * tall, 0)), Vector((y + y1 * half, z + z1 * tall, 0))
        ahead = (b - a).normalized()
        side = Vector((-ahead.y, ahead.x, 0)) * wide
        a, b = a - ahead * wide * 0.6, b + ahead * wide * 0.6
        yield [(q.x, q.y) for q in (a - side, a + side, b + side, b - side)]


def lamina_juramento():
    body = Peca('Corpo', smooth=30)
    soul = Peca('Fio', smooth=20)
    wide = [(66, 23), (104, 23), (120, 37), (136, 32), (240, 30), (420, 28), (620, 25.5), (710, 23), (760, 15.5), (800, 6.5), (822, 0.5)]
    gap = [(66, 7), (104, 7.5), (150, 8.5), (215, 7.5), (285, 4.2), (345, 1.0), (822, 0.2)]
    thick = [(66, 6.6), (240, 6.2), (620, 5), (760, 3.6), (822, 0.5)]
    levels = [66, 104, 120, 136, 170, 205, 240, 285, 330, 345, 420, 520, 620, 710, 760, 800, 822]
    for side, flat, bevel, inner in ((-1, 'CastleStoneLight', 'LabWhite', 'CastleStone'), (1, 'HollowSteelDark', 'HollowSteel', 'MetalDark')):
        rows = []
        for z in levels:
            w, g, h = between(wide, z), between(gap, z), between(thick, z)
            deep = h * (0.72 if z > 345 else 0.86)
            points = [(0.3, side * w), (h * 0.92, side * (g + (w - g) * 0.6)), (h, side * (g + (w - g) * 0.36)), (deep, side * (g + (w - g) * 0.12)), (deep * 0.94, side * g)]
            rows.append((z, points))
        blade(body, rows, lambda i, k: (bevel, flat, inner, flat, inner)[min(k, 4)], (inner, bevel))
    for side in (-1, 1):
        body.plate('HollowSteel' if side > 0 else 'LabWhite', [(108, side * 28), (120, side * 41), (126, side * 52), (134, side * 40), (146, side * 27)], 3.2, 1.4)

    soul.sweep('LumeWhite', [(0, 0, 58), (0, 0, 120), (0, 0, 200), (0, 0, 290), (0, 0, 350)], [2.6, 3.4, 3.2, 2.2, 1.0], sides=6)
    for i, z in enumerate((104, 150, 196, 242, 286)):
        soul.gem(['HollowGlow', 'LumeWhite', 'LumeCyan'], (0, 0, z), 6.6 - i * 0.9, 15 - i, 15 - i, sides=6, waist=0)
    for side in (-1, 1): soul.plate('HollowGlow', [(306, 0), (330, -1.7), (560, -1.6), (706, 0), (560, 1.6), (330, 1.7)], 0.8, 0, x=side * 4.3)
    height = lambda z: between(thick, z) * 0.99
    for i, kind in enumerate('abecfd'):
        z = 392 + i * 47
        for x in (-1, 1):
            for side, color in ((-1, 'LumeBlue'), (1, 'HollowGlow')):
                for path in strokes(kind, side * (between(wide, z) * 0.47), z, 4.4 * -x, 12.5, 0.85): soul.plate(color, [(q, y) for y, q in path], 0.45, 0, x=x * (height(z) - 0.05))

    body.block('AgedGoldDark', (0, 0, 49), (34, 60, 30), bevel=8, taper=(0.86, 0.9))
    body.block('AgedGold', (0, 0, 60), (29, 47, 20), bevel=6, taper=(0.72, 0.86))
    veil(body, 54, 1.0, 15.2, 'AgedGold', 'VeilDeep', 'AgedGoldDark')
    for x in (-1, 1): soul.gem(['HollowGlow', 'LumeWhite'], (x * 19.6, 0, 51), 4.4, 9, 9, sides=6, waist=1)
    for side in (-1, 1):
        arm = spline([(0, side * 20, 50), (0, side * 48, 40), (0, side * 76, 41), (0, side * 93, 57), (0, side * 96, 78)], 4)
        body.sweep('AgedGold', arm, [11.5, 8.2, 6.4, 5.4, 5], sides=8, flat=0.86, up=(1, 0, 0))
        curl = spline([(0, side * 60, 38), (0, side * 71, 26), (0, side * 62, 16), (0, side * 52, 21), (0, side * 57, 28)], 4)
        body.sweep('AgedGoldDark', curl, [4.6, 4, 3.2, 2.6, 1.2], sides=6, up=(1, 0, 0))
        for at, z, way, r in ((38, 42.5, (0, 1, -0.3 * side), 10.6), (88, 50, (0, 1, 0.9 * side), 7.6)): body.ring('AgedGoldDark', (0, side * at, z), way, r, 4, 5, sides=10, bevel=1.2)
        body.lathe([(72, 0, 'AgedGoldDark'), (72, 4.6, 'AgedGoldDark'), (79, 6.4, 'AgedGoldDark'), (83, 12, 'AgedGold'), (91, 14.6, 'AgedGold'), (93, 14.4, 'AgedGold'), (91, 11, 'AgedGoldDark'), (86, 8, 'AgedGoldDark'), (86, 0, 'AgedGoldDark')], center=(0, side * 96), sides=10)
        body.lathe([(85, 0, 'OldBone'), (85, 6.6, 'OldBone'), (106, 6, 'OldBone'), (108, 3.6, 'OldBone'), (107, 0, 'OldBone')], center=(0, side * 96), sides=8)
        body.sweep('OldBone', [(0, side * 102, 104), (0, side * 103, 96), (0, side * 102.6, 89)], [1.4, 2.2, 1.6], sides=5)
        flame(soul, (0, side * 96, 106), 47, 7.2, ['LumeBlue', 'HollowGlow', 'LumeWhite', 'HollowGlow', 'LumeCyan'], (0.0, side * -0.12))

    grip(body, -86, 36, 15.6, leather='CastleBannerDark', strap='CastleBanner', turns=6, thick=6.6)
    collar(body, 'AgedGold', 'AgedGoldDark', 32, 20, 9)
    collar(body, 'AgedGold', 'AgedGoldDark', -88, 19, 9)
    body.lathe([(-90, 0, 'AgedGoldDark'), (-90, 13, 'AgedGoldDark'), (-97, 23, 'AgedGold'), (-108, 26, 'AgedGold'), (-120, 21, 'AgedGold'), (-128, 12, 'AgedGoldDark'), (-134, 8, 'AgedGoldDark'), (-136, 0, 'AgedGoldDark')], sides=10)
    for x in (-1, 1):
        with body.under(Matrix.Translation((x * 21, 0, -108)) @ spin(0, 90, 0)): body.lathe([(-5, 0, 'VeilDeep'), (-5, 12, 'AgedGoldDark'), (5, 11, 'AgedGoldDark'), (5, 8, 'VeilDeep'), (3, 0, 'VeilDeep')], sides=8)
        soul.gem(['HollowGlow', 'LumeWhite'], (x * 25, 0, -108), 4, 6, 6, sides=6, waist=1)
    body.ring('AgedGoldDark', (0, 0, -140), (0, 1, 0), 9.5, 5.5, 5, sides=12, bevel=1.2)

    loop = Peca('Anel', (0, 0, -145), smooth=34)
    loop.ring('AgedGold', (0, 0, -162), (1, 0, 0), 21, 15.5, 6.5, sides=16, bevel=1.8)
    loop.ring('AgedGoldDark', (0, 0, -181), (0, 0, 1), 7, 3, 9, sides=8, bevel=1.4)
    tail = Peca('Fita', (0, 0, -182), smooth=50)
    for side, color, back, long, bend in ((1, 'CastleBanner', 'CastleBannerDark', 168, 12), (-1, 'CastleBannerDark', 'CastleBanner', 128, -9)):
        path = spline([(side * 2, side * 2, -178), (side * 4, side * 8, -178 - long * 0.3), (bend, side * 5, -178 - long * 0.65), (bend * 0.3, side * 13, -178 - long)], 4)
        ribbon(tail, color, back, path, [5, 10.5, 12.5, 13, 11.5])
        end = Vector(path[-1])
        for k in (-1, 1): ribbon(tail, color, back, [end + Vector((0, k * 5.6, 0)), end + Vector((0, k * 7.5, -13)), end + Vector((0, k * 9.5, -26))], [5.8, 4, 0.4])
    tail.block('AgedGold', (0, 0, -186), (13, 21, 9), bevel=3)
    pieces = [stand(body), stand(soul), stand(loop), stand(tail)] + shield()
    close('lamina_juramento', pieces)
    return pieces


def heater(tall_top, tall_low, wide, steps=9):
    right = [(0, tall_top - 9), (wide * 0.5, tall_top - 5), (wide, tall_top + 5)]
    for i in range(1, steps + 1):
        k = i / steps
        a = k * math.pi / 2
        right.append((wide * (math.cos(a) ** 0.82), tall_top + 5 - (tall_top + 5 - tall_low) * (0.32 * k + 0.68 * math.sin(a) ** 1.35)))
    return right


def shield():
    face = Peca('Escudo', smooth=26)
    glow = Peca('EscudoLuz', smooth=20)
    outline = heater(168, -214, 142)
    bend = lambda x, y: -(x * x) / 520 - (y * y) / 2600
    lift = lambda x, y, z: Vector((x, y, bend(x, y) + z))

    crest = lambda x: smooth([(0, outline[0][1]), (outline[1][0], outline[1][1]), (outline[2][0], outline[2][1])], abs(x))

    def sheet(p, z, paint, columns=4, behind=False):
        for side in (-1, 1):
            grid = [[(outline[2][0] * c / columns, crest(outline[2][0] * c / columns)) for c in range(columns + 1)]]
            grid += [[(x * c / columns, y) for c in range(columns + 1)] for x, y in outline[3:]]
            bm = bmesh.new()
            front = [[bm.verts.new(lift(side * x, y, z)) for x, y in row] for row in grid]
            for i in range(len(grid) - 1):
                for c in range(columns):
                    quad = [front[i][c], front[i][c + 1], front[i + 1][c + 1], front[i + 1][c]]
                    if i == len(grid) - 2: quad = quad[:2] + [front[i + 1][0]]
                    if (side > 0) != behind: quad.reverse()
                    bm.faces.new(quad).material_index = p.color(paint(side, i, c))
            p.merge(bm, recalc=False)

    tones = {(-1, 0): ('CastleBanner', 'CastleBannerDark'), (1, 0): ('CastleStoneLight', 'CastleStone')}

    def coat(side, i, c):
        light, dark = tones[(side, 0)]
        return dark if i > 7 else light

    sheet(face, 8, coat)
    sheet(face, -4.4, lambda side, i, c: 'CharLeatherDark', behind=True)
    loop = [(x, y) for x, y in outline] + [(-x, y) for x, y in reversed(outline[:-1])]
    loop = loop[len(outline) - 1:] + loop[1:len(outline)]

    def hoop(color, k, z, radius, flat):
        path = [lift(x * k, (y + 20) * k - 20, z) for x, y in loop]
        path = spline(path, 2)
        path[0] = path[-1] = lift(0, (outline[-1][1] + 20) * k - 20, z)
        face.sweep(color, path, radius, sides=6, flat=flat, up=(0, 0, 1))

    hoop('AgedGold', 1.0, 1, 8.6, 1.3)
    hoop('AgedGoldDark', 0.9, 9, 2.6, 0.9)
    face.gem(['AgedGold', 'AgedGoldDark'], lift(0, outline[-1][1] + 2, 1), 13, 15, 17, sides=6, waist=4, squash=1)
    for side in (-1, 1):
        for x, y in outline[1:-1:2] + [outline[-2]]:
            at = lift(side * x * 0.95, (y + 20) * 0.95 - 20, 8.6)
            with face.under(Matrix.Translation(at)): face.lathe([(-2, 0, 'AgedGold'), (-2, 4.6, 'AgedGold'), (2, 3.6, 'AgedGold'), (4, 0, 'AgedGold')], sides=6)

    top = crest
    side_line = sorted(((x, y) for x, y in outline[2:]), key=lambda q: q[0])
    low = lambda x: between(side_line, abs(x))
    planks = 9
    wide = outline[2][0] - 2
    for n in range(planks):
        x0, x1 = -wide + 2 * wide * n / planks + 0.9, -wide + 2 * wide * (n + 1) / planks - 0.9
        rows = []
        for k in (0, 0.2, 0.4, 0.6, 0.8, 1):
            row = []
            for x in (x0, x1):
                y = top(x) - 4 + (low(x) + 5 - top(x) + 4) * k
                row += [lift(x, y, -6.5), lift(x, y, 2)]
            rows.append([row[0], row[2], row[3], row[1]])
        solid(face, rows, lambda i, k, m, n=n: ('WoodDark', 'BarkDark', 'PlankDark')[(n * 2 + (1 if (i + n) % 4 == 3 else 0)) % 3], ('WoodDark', 'WoodDark'))

    def inscribe(p, color, kind, x, y, half, tall, wide, z, thick):
        for path in strokes(kind, x, y, half, tall, wide):
            bm = bmesh.new()
            outer = [bm.verts.new(lift(px, py, z)) for px, py in path]
            inner = [bm.verts.new(lift(px, py, z + thick)) for px, py in path]
            for ring in (outer, inner): bm.faces.new(ring).material_index = p.color(color)
            for i in range(4): bm.faces.new((outer[i], outer[(i + 1) % 4], inner[(i + 1) % 4], inner[i])).material_index = p.color(color)
            p.merge(bm)

    for row, word in enumerate(('caebfd', 'fdabec', 'ebcdaf')):
        for i, kind in enumerate(word): inscribe(face, 'CharLeatherDark' if row % 2 == 0 else 'RootDark', kind, 104 - i * 15 - (i // 3) * 7, 128 - row * 21, -4.6, 7, 0.9, -7.1, 1.2)
    for x, y, s in ((64, 112, 1.0), (103, 74, 0.86), (72, 42, 0.92), (102, 4, 0.8), (80, -34, 0.8), (104, 128, 0.72)):
        for side in (-1, 1):
            points = [(1.6, 15), (2.4, 7), (5, 1), (4.4, -5), (0, -9), (-4.4, -5), (-4.8, 0), (-1.6, 6)]
            bm = bmesh.new()
            spots = [lift(side * x + px * s * 1.25, y + py * s * 1.25, 9.4) for px, py in points]
            under = [lift(side * x + px * s * 1.6, y + py * s * 1.5, 7) for px, py in points]
            ring, base = [bm.verts.new(q) for q in spots], [bm.verts.new(q) for q in under]
            tone = face.color('AgedGold' if side < 0 else 'VeilDeep')
            bm.faces.new(ring).material_index = tone
            for i in range(8): bm.faces.new((ring[i], ring[(i + 1) % 8], base[(i + 1) % 8], base[i])).material_index = tone
            bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
            face.merge(bm)

    def slab(p, color, points, z, thick, edge=None):
        bm = bmesh.new()
        front = [bm.verts.new(lift(x, y, z)) for x, y in points]
        low = [bm.verts.new(lift(x * 1.06 + (0.8 if x > 0 else -0.8 if x < 0 else 0), y + (0.8 if y > 0 else -0.8), z - thick)) for x, y in points]
        bm.faces.new(front).material_index = p.color(color)
        for i in range(len(points)):
            j = (i + 1) % len(points)
            bm.faces.new((front[i], front[j], low[j], low[i])).material_index = p.color(edge or color)
        bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
        p.merge(bm)

    both = lambda half: half + [(-x, y) for x, y in reversed(half) if abs(x) > 0.01]
    slab(face, 'AgedGoldDark', both([(0, 141), (22, 118), (39, 84), (45, 42), (53, -20), (68, -88), (38, -106), (19, -150), (0, -172)]), 14, 8, 'AgedGoldDark')
    slab(face, 'AgedGold', both([(0, 131), (18, 111), (33, 80), (39, 40), (46, -20), (58, -80), (33, -95), (15, -136), (0, -156)]), 19, 6, 'AgedGoldDark')
    slab(face, 'VeilDeep', both([(0, 108), (13, 92), (23, 66), (27, 34), (33, -18), (40, -62), (22, -72), (9, -104), (0, -118)]), 21.5, 4, 'AgedGoldDark')
    for side in (-1, 1):
        for a, b, c in (((12, 74), (21, 4), (31, -58)), ((7, 40), (13, -20), (18, -66))):
            face.sweep('VeilBlue' if a[0] > 10 else 'AgedGold', spline([lift(side * a[0], a[1], 21.6), lift(side * b[0], b[1], 21.8), lift(side * c[0], c[1], 21.4)], 3), [0.6, 2.2, 2.4, 1.4], sides=4, up=(0, 0, 1))
    slab(glow, 'HollowGlow', both([(0, 86), (4.6, 58), (6.8, 20), (5.4, -34), (0, -82)]), 25.5, 6, 'LumeBlue')
    slab(glow, 'LumeWhite', both([(0, 66), (2.4, 44), (3.4, 16), (2.6, -22), (0, -58)]), 27, 3, 'HollowGlow')

    for y, half in ((72, 116), (-62, 98)):
        bar = [lift(half * k, y, -9.5) for k in (-1, -0.6, -0.2, 0.2, 0.6, 1)]
        face.sweep('HollowSteelDark', bar, 8, sides=4, flat=0.42, up=(0, 0, 1))
        for k in (-0.86, -0.5, 0.5, 0.86):
            with face.under(Matrix.Translation(lift(half * k, y, -13)) @ spin(180, 0, 0)): face.lathe([(-1, 0, 'AgedGold'), (-1, 5, 'AgedGold'), (3, 3.4, 'AgedGold'), (4, 0, 'AgedGold')], sides=6)
    slab(face, 'HollowSteelDark', both([(0, 100), (12, 84), (15, 20), (12, -84), (0, -100)]), -9, 3)
    back = Peca('EscudoLuzTras', smooth=20)
    slab(back, 'HollowGlow', both([(0, 80), (4.4, 52), (6, 16), (5, -34), (0, -76)]), -10.5, 3, 'LumeBlue')
    for x, reach in ((-62, 58), (72, 46)):
        strap = spline([lift(x, 52, -10), lift(x, 44, -38 - reach * 0.3), lift(x, 0, -30 - reach * 0.78), lift(x, -44, -38 - reach * 0.3), lift(x, -52, -10)], 4)
        ribbon(face, 'Leather', 'CharLeatherDark', strap, 13, 2.4, (0, 0, 1))
        for y in (52, -52):
            with face.under(Matrix.Translation(lift(x, y, -12)) @ spin(180, 0, 0)): face.lathe([(-1, 0, 'AgedGold'), (-1, 6, 'AgedGold'), (3, 4, 'AgedGold'), (4.4, 0, 'AgedGold')], sides=6)
    pad = [lift(x, y, -14) for x, y in ((-96, 0), (-40, 0), (20, 0), (52, 0))]
    face.sweep('CastleBannerDark', pad, [26, 34, 34, 25], sides=6, flat=0.32, up=(0, 0, 1))
    return [face.finish(), glow.finish(), back.finish()]


def bell(p, high, low, wide, z, tones, sides=12, at=(0, 0), hollow='AgedGoldDark', crown=0.3):
    light, dark, trim = tones
    span = high - low
    k = lambda f: z + low + span * f
    profile = [(k(1), 0, dark), (k(1), wide * crown * 0.8, dark), (k(0.97), wide * (crown + 0.12), light), (k(0.89), wide * 0.58, light), (k(0.78), wide * 0.645, light), (k(0.75), wide * 0.7, trim), (k(0.7), wide * 0.7, trim), (k(0.67), wide * 0.655, light), (k(0.4), wide * 0.7, light), (k(0.37), wide * 0.755, trim), (k(0.31), wide * 0.77, trim), (k(0.28), wide * 0.74, light), (k(0.16), wide * 0.83, light), (k(0.06), wide * 0.97, light), (k(0.02), wide, trim), (k(0), wide * 0.97, dark), (k(0.02), wide * 0.86, dark), (k(0.3), wide * 0.62, hollow), (k(0.8), wide * 0.4, hollow), (k(0.8), 0, hollow)]
    if sides < 12: profile = [row for i, row in enumerate(profile) if i not in (2, 5, 9, 12, 16)]
    p.lathe(profile, center=at, sides=sides)


def sabre_sineiro():
    body = Peca('Corpo', smooth=30)
    soul = Peca('Fio', smooth=20)
    curve = lambda z: 0.000222 * max(0, z - 100) ** 2
    front = [(78, 20), (180, 22), (360, 21.5), (520, 24), (640, 31), (715, 31), (785, 19), (842, 0.6)]
    back = [(78, 18), (180, 18), (420, 16), (612, 14), (644, 23), (690, 15), (785, 3), (842, 0.4)]
    thick = [(78, 5), (520, 4), (700, 3.2), (842, 0.5)]
    levels = [78, 130, 180, 250, 320, 390, 455, 520, 570, 612, 644, 666, 690, 715, 750, 785, 815, 842]
    rows = []
    for z in levels:
        c, f, k, h = curve(z), between(front, z), between(back, z), between(thick, z)
        points = [(0.25, c - f), (h * 0.72, c - f * 0.36), (h, c + k * 0.02), (h * 0.74, c + k * 0.3), (h, c + k * 0.62), (h * 0.72, c + k)]
        rows.append((z, points))
    blade(body, rows, lambda i, k: ('LabWhite', 'CastleStoneLight', 'CastleStone', 'CastleStone', 'AgedGold', 'AgedGoldDark')[min(k, 5)], ('CastleStoneDark', 'LabWhite'))
    face = lambda z, f: between(thick, z) * f
    notes = [(168, 262), (302, 392), (428, 512)]
    for n, (z0, z1) in enumerate(notes):
        for side in (-1, 1):
            for f, half in ((-0.1, 1.5), (0.1, 0.6)):
                path = [(z0 + (z1 - z0) * i / 4) for i in range(5)]
                wave = lambda i: math.sin(i / 4 * math.pi) * 2.6
                line = [(z, curve(z) + f * 20 - 2.6 + wave(i) - half * (0.25 if i in (0, 4) else 1)) for i, z in enumerate(path)] + [(z, curve(z) + f * 20 - 2.6 + wave(i) + half * (0.25 if i in (0, 4) else 1)) for i, z in reversed(list(enumerate(path)))]
                soul.plate('TorchGlow', line, 0.5, 0, x=side * face(z0, 0.93))
        for side in (-1, 1): soul.gem(['TorchGlow', 'Fire', 'TorchGlow'], (side * face(z0, 0.9), curve(z0 - 14) - 3, z0 - 14), 3.4, 7, 7, sides=6, waist=0, squash=1)

    sizes = [(232, 18, 40), (350, 15.6, 34.5), (458, 13.2, 29.5), (552, 11, 25)]
    bells = []
    for n, (z, r, tall) in enumerate(sizes):
        edge = curve(z) + between(back, z)
        body.sweep('AgedGoldDark', spline([(0, edge - 5, z + 11), (0, edge + 6, z + 10), (0, edge + 10.5, z), (0, edge + 6, z - 10), (0, edge - 5, z - 11)], 3), [3.8, 3.4, 3.2, 3.4, 3.8], sides=6, up=(1, 0, 0))
        for side in (-1, 1): body.gem(['AgedGold'], (side * face(z, 0.9), edge - 6, z), 5, 5, 5, sides=6, waist=1, squash=0.6)
        pin = Vector((0, edge + 9.5, z))
        part = Peca('Sino%d' % (n + 1), pin, smooth=34)
        part.ring('AgedGoldDark', (0, pin.y, z - 2), (0, 1, 0), 5.4 - n * 0.4, 2.8, 2.6, sides=8, bevel=0.6)
        bell(part, -5, -5 - tall, r, z, ('AgedGold', 'AgedGoldDark', 'Verdigris' if n % 2 == 0 else 'AgedGoldDark'), sides=10, at=(0, pin.y))
        part.lathe([(z - 6 - tall, 0, 'AgedGoldDark'), (z - 5 - tall, r * 0.24, 'AgedGoldDark'), (z - tall + 1, r * 0.26, 'AgedGoldDark'), (z - tall + 6, 0, 'AgedGoldDark')], center=(0, pin.y), sides=6)
        bells.append(part)

    bell(body, 112, 32, 57, 0, ('AgedGold', 'AgedGoldDark', 'AgedGoldDark'), sides=16, crown=0.36)
    body.lathe([(104, 0, 'AgedGoldDark'), (104, 25, 'AgedGoldDark'), (113, 26, 'AgedGold'), (121, 21, 'AgedGold'), (125, 15, 'AgedGoldDark'), (125, 0, 'AgedGoldDark')], sides=8, turn=math.pi / 8)
    for side in (-1, 1):
        body.plate('AgedGold', [(104, side * 9), (108, side * 25), (134, side * 30), (168, side * 19), (150, side * 12)], 8, 2.6, edge='AgedGoldDark')
    for n in range(4):
        with body.under(spin(0, 0, 45 + n * 90)): body.sweep('AgedGoldDark', spline([(20, 0, 121), (33, 0, 117), (37, 0, 104), (30, 0, 100)], 3), [4.6, 4.8, 4.2, 2.4], sides=5, flat=0.8)
    for n, kind in enumerate('abcdefacbe'):
        a = 360 * n / 10 + 18
        for path in strokes(kind, 0, 74.5, 4.2, 7.4, 0.8):
            bm = bmesh.new()
            ring = lambda out: [bm.verts.new(spin(0, 0, a) @ Vector((38.2 + (86 - z) * 0.09 + out, y, z))) for y, z in path]
            low, high = ring(-0.8), ring(0.75)
            tone = soul.color('TorchGlow')
            bm.faces.new(high).material_index = tone
            for i in range(4): bm.faces.new((low[i], low[(i + 1) % 4], high[(i + 1) % 4], high[i])).material_index = tone
            soul.merge(bm)
    dice = random.Random(9)
    for n in range(7):
        a = 360 * n / 7 + dice.uniform(0, 30)
        with body.under(spin(0, 0, a)):
            long = dice.uniform(8, 15)
            body.sweep('Verdigris' if n % 2 else 'VerdigrisDark', [(39.2, 0, 98), (40.6, dice.uniform(-2, 2), 96 - long * 0.4), (38.6, dice.uniform(-2, 2), 96 - long)], [3.4, 2.6, 0.6], sides=4, flat=0.5)
            body.sweep('Verdigris', [(47.5, 0, 50), (51, dice.uniform(-2, 2), 43), (54.6, dice.uniform(-2, 2), 37)], [0.6, 2.8, 3.6], sides=4, flat=0.4)
    bow = spline([(0, -52, 38), (0, -65, 14), (0, -67, -26), (0, -57, -64), (0, -34, -91), (0, -12, -99)], 4)
    body.sweep('AgedGold', bow, [6, 5.6, 5.4, 5.2, 5, 4.4], sides=6, flat=1.7, up=(1, 0, 0))
    body.sweep('AgedGoldDark', [q + Vector((0, 3.4, 1)) for q in map(Vector, bow[2:-3])], [1, 3.4, 3.4, 3.4, 1], sides=4, flat=1.6, up=(1, 0, 0))
    body.gem(['AgedGold'], (0, -68, -8), 8.5, 13, 13, sides=8, waist=3, squash=0.9)
    grip(body, -86, 40, 15.4, leather='VerdigrisDark', strap='GhostWoodDark', turns=7, thick=5.6)
    collar(body, 'AgedGold', 'AgedGoldDark', -88, 18.6, 9)
    body.lathe([(-92, 0, 'AgedGoldDark'), (-92, 12, 'AgedGoldDark'), (-97, 19, 'AgedGold'), (-107, 21, 'AgedGold'), (-116, 16, 'AgedGold'), (-121, 8, 'AgedGoldDark'), (-124, 6, 'AgedGoldDark'), (-125, 0, 'AgedGoldDark')], sides=10)
    body.ring('AgedGoldDark', (0, 0, -127), (0, 1, 0), 6.5, 3.4, 4, sides=10, bevel=1)
    tassel = Peca('Borla', (0, 0, -130), smooth=40)
    tassel.sweep('CastleBannerDark', spline([(0, 0, -129), (1.5, 1, -142), (0, 0, -156)], 3), 2.4, sides=5)
    tassel.lathe([(-172, 0, 'AgedGold'), (-172, 8, 'AgedGoldDark'), (-165, 9, 'AgedGold'), (-157, 6.4, 'AgedGold'), (-153, 0, 'AgedGold')], sides=8)
    for n in range(9):
        a = math.tau * n / 9
        reach = 10 + (n % 3) * 1.6
        tassel.sweep('CastleBanner' if n % 2 else 'CastleBannerDark', [(math.cos(a) * 5, math.sin(a) * 5, -169), (math.cos(a) * reach * 0.86, math.sin(a) * reach * 0.86, -190), (math.cos(a) * reach, math.sin(a) * reach, -226 - (n * 5 % 4) * 4)], [3.6, 4.8, 1.2], sides=4)
    pieces = [stand(body), stand(soul)] + [stand(one) for one in bells] + [stand(tassel)]
    close('sabre_sineiro', pieces)
    return pieces


def moon(y0, z0, y1, z1, height, bias=0.5):
    a, b = Vector((0, y0, z0)), Vector((0, y1, z1))
    along = b - a
    out = Vector((0, -along.z, along.y)).normalized()
    if out.z < 0: out = -out

    def at(k):
        swell = math.sin(math.pi * k ** bias) if bias != 1 else math.sin(math.pi * k)
        return a + along * k + out * (height * swell)
    return at


def foice_lume():
    dice = random.Random(17)
    body = Peca('Corpo', smooth=32)
    soul = Peca('Fio', smooth=12)
    bend = [(-760, -4), (-600, 10), (-420, 5), (-200, 0), (0, 0), (260, 0), (460, 3), (620, 14), (760, 30), (860, 34), (940, 22), (1000, 2)]
    lean = lambda z: smooth(bend, z)
    steps = list(range(-730, 961, 65))
    body.sweep('GhostWoodDark', [(0, lean(z), z) for z in steps], [15.5] * 6 + [17] * 9 + [16] * 6 + [17, 19, 20, 19, 17], sides=8, up=(1, 0, 0), tint=lambda i, k: 'GhostWood' if k in (1, 6) else 'GhostWoodDark')
    for z, size in ((-664, 5), (512, 6), (690, 5)):
        a = dice.uniform(0, 6.28)
        body.gem(['GhostWoodDark', 'GhostWood'], (math.cos(a) * 12, lean(z) + math.sin(a) * 12, z), size + 3, size + 6, size + 6, sides=6, waist=2)

    for low, high, turns in ((-575, -345, 9), (-205, 60, 10), (104, 236, 5)):
        middle = (low + high) / 2
        with body.under(Matrix.Translation((0, lean(middle), 0))): grip(body, low, high, 18.4, leather='CharLeatherDark', strap='ClothNavy', turns=turns, thick=6)
        for z in (low, high): collar(body, 'AgedGold', 'AgedGoldDark', z, 21.6, 11) if abs(lean(z)) < 4 else None
    with body.under(Matrix.Translation((0, lean(-345), 0))): collar(body, 'AgedGold', 'AgedGoldDark', -345, 21.6, 11)
    with body.under(Matrix.Translation((0, lean(-575), 0))): collar(body, 'AgedGold', 'AgedGoldDark', -575, 21.6, 11)
    with body.under(Matrix.Translation((0, lean(-740), 0))):
        body.lathe([(-764, 0, 'HollowSteelDark'), (-758, 16, 'HollowSteelDark'), (-742, 20, 'HollowSteel'), (-706, 19, 'HollowSteel'), (-698, 21, 'AgedGold'), (-688, 21, 'AgedGold'), (-684, 15, 'AgedGoldDark'), (-684, 0, 'AgedGoldDark')], sides=8)
        for n in range(4):
            with body.under(spin(0, 0, 45 + n * 90)): body.sweep('HollowSteelDark', spline([(16, 0, -748), (20, 0, -772), (13, 0, -796), (5, 0, -808)], 3), [5, 5, 4, 0.8], sides=4, flat=0.7)
        soul.at = body.at
        soul.gem(['LumeBlue', 'LumeCyan', 'LumeWhite'], (0, 0, -784), 9.5, 24, 46, sides=6, waist=3)
        soul.at = Matrix.Identity(4)

    spine = moon(34, 930, -735, 640, 176, 0.78)
    inner = moon(-14, 838, -735, 640, 74, 0.86)
    count = 22
    marks = [i / count for i in range(count + 1)]
    tones = ['LumeBlueDeep', 'LumeBlue', 'LumeCyan', 'LumeWhite']
    rows = []
    for i, k in enumerate(marks):
        a, b = spine(k), inner(k)
        fade = (1 - k) ** 0.45
        jag = 0 if i in (0, count) else (5.5 if i % 2 else -2.5) * (1 - k * 0.6)
        b = b + (b - a).normalized() * jag
        points = []
        kink = (1 if i % 2 else -1) if 0 < i < count else 0
        for n, (f, half) in enumerate(((0.06, 8.5), (0.33, 7.4), (0.6, 5.6), (0.82, 3.0), (1.0, 0.25))):
            q = a.lerp(b, f + (0, 0.085, -0.095, 0.065, 0)[n] * kink)
            points.append((half * max(0.12, fade) * (1 + (0, 0.14, -0.16, 0.12, 0)[n] * kink), q))
        rows.append([Vector((x, q.y, q.z)) for x, q in points] + [Vector((-x, q.y, q.z)) for x, q in reversed(points)])

    def shine(i, k, m):
        layer = min(k, 8 - k) if k < 9 else 0
        return tones[min(3, layer)]

    solid(soul, rows, shine, ('LumeBlueDeep', 'LumeWhite'), seed=4)
    for i in range(1, count - 2, 2):
        a, b = spine(marks[i]), inner(marks[i])
        ahead = (spine(marks[i + 1]) - a).normalized()
        size = (b - a).length
        for side in (-1, 1):
            half = 7.6 * (1 - marks[i]) ** 0.45
            q = a.lerp(b, 0.2) + Vector((side * half * 0.86, 0, 0))
            shard(soul, q, (b - a) + ahead * size * 0.34, size * 0.52, size * 0.105, (['LumeBlueDeep', 'LumeBlue'], ['LumeBlue', 'VeilBlue', 'LumeCyan'], ['LumeCyan', 'LumeWhite']), sides=4, thin=0.3, waist=0.34, root=0.3, hint=(1, 0, 0))

    twine = []
    for i in range(61):
        z = 246 + i * 9.8
        angle = i / 60 * math.tau * 2.25
        r = 17.2 + 3.2 * max(0, (z - 700) / 140)
        twine.append((math.cos(angle) * r, lean(z) + math.sin(angle) * r, z))
    soul.sweep('LumeBlue', twine, [0.4, 1.9, 2.1, 2.2, 2.4, 2.6], sides=4)

    rib = [spine(k) for k in marks[:-1]]
    body.sweep('HollowSteelDark', rib, [19, 17.5, 17, 16.5, 16, 15, 14, 13, 12, 11, 9.5, 8, 6, 4], sides=6, flat=0.62, up=(1, 0, 0))
    outer = [q + (spine(min(1, k + 0.02)) - spine(max(0, k - 0.02))).normalized().cross(Vector((1, 0, 0))) * -(9 - 6.4 * k) for q, k in zip(rib, marks)]
    body.sweep('HollowSteel', outer[1:-1], [2, 6, 6.4, 6, 5.6, 5, 4.4, 3.6, 2.6, 0.6], sides=5, flat=1.1, up=(1, 0, 0))
    for side in (-1, 1): body.sweep('AgedGold', [q + Vector((side * (10.6 - 6.5 * k), 0, 0)) for q, k in list(zip(rib, marks))[1:-3]], [0.6, 2.2, 2.2, 2, 1.8, 1.4, 0.5], sides=4, up=(0, 0, 1))
    for n, k in enumerate((0.14, 0.3, 0.46, 0.62, 0.77)):
        a, b = spine(k), inner(k)
        way = (b - a).normalized()
        drift = (spine(k + 0.03) - spine(k - 0.03)).normalized()
        reach = (b - a).length * (0.62 - n * 0.04)
        for side in (-1, 1):
            wide = (11 - 7 * k)
            body.sweep('HollowSteelDark', spline([a + Vector((side * wide, 0, 0)), a + way * reach * 0.4 + Vector((side * (wide * 0.95), 0, 0)), a + way * reach + drift * 13 + Vector((side * wide * 0.62, 0, 0))], 4), [8.2 - 4 * k, 6 - 3 * k, 0.6], sides=4, flat=0.55, up=(1, 0, 0))
            with body.under(Matrix.Translation(a + way * 3 + Vector((side * (wide + 1.4), 0, 0))) @ spin(0, 90, 0)): body.lathe([(-3, 0, 'AgedGold'), (-3, 5.4 - 2.6 * k, 'AgedGold'), (3, 4.4 - 2.2 * k, 'AgedGold'), (3, 0, 'AgedGold')], sides=6)
    for n, (k, long) in enumerate(((0.17, 104), (0.26, 122), (0.36, 104), (0.47, 80), (0.58, 58), (0.68, 40))):
        q = outer[int(k * count)]
        drift = (spine(k + 0.03) - spine(k - 0.03)).normalized()
        up = Vector((0, 0, 1)) - drift * drift.z
        way = (up.normalized() - drift * 0.55).normalized()
        shard(soul, q - way * 17, way, long, 15 - n * 1.7, (['LumeBlueDeep'], ['LumeBlue', 'LumeBlueDeep', 'LumeCyan'], ['LumeCyan', 'LumeWhite', 'LumeBlue']), thin=0.62, waist=0.52, lean=0.3)

    head = lean(890)
    body.block('HollowSteelDark', (0, head - 8, 888), (44, 62, 104), bevel=12, taper=(0.86, 0.9))
    for z in (846, 930): body.block('AgedGold', (0, head - 6, z), (50, 66, 13), bevel=4)
    for side in (-1, 1):
        with body.under(Matrix.Translation((side * 22, head - 8, 888)) @ spin(0, 90 * side, 0)):
            body.lathe([(-2, 0, 'AgedGoldDark'), (-2, 24, 'AgedGoldDark'), (3, 24, 'AgedGold'), (5, 20, 'AgedGold'), (3.6, 17, 'AgedGoldDark'), (1.6, 15, 'VeilDeep'), (1.6, 0, 'VeilDeep')], sides=12)
            soul.at = body.at
            soul.gem(['LumeCyan', 'LumeWhite', 'HollowGlow'], (0, 0, 3), 11.5, 7, 4, sides=6, waist=1)
            soul.at = Matrix.Identity(4)
    crown = Vector((0, lean(968) - 2, 966))
    body.lathe([(944, 0, 'AgedGoldDark'), (944, 18, 'AgedGoldDark'), (956, 21, 'AgedGold'), (968, 17, 'AgedGold'), (974, 11, 'AgedGoldDark'), (974, 0, 'AgedGoldDark')], center=(0, lean(955)), sides=8)
    shard(soul, crown, (0, -0.16, 1), 104, 13, (['LumeBlueDeep'], ['LumeBlue', 'LumeCyan'], ['LumeWhite', 'LumeCyan']), thin=0.9, waist=0.45)
    for side in (-1, 1): shard(soul, crown + Vector((side * 6, side * 5, -3)), (side * 0.34, side * 0.2 + 0.1, 1), 54, 8, (['LumeBlueDeep'], ['LumeBlue'], ['LumeCyan', 'LumeWhite']), thin=0.9, waist=0.5)

    hook = spline([(0, head + 18, 916), (0, head + 52, 938), (0, head + 88, 934), (0, head + 104, 904), (0, head + 92, 880), (0, head + 78, 886)], 5)
    body.sweep('HollowSteelDark', hook, [12, 10.4, 9, 7.6, 6, 4], sides=6, up=(1, 0, 0))
    body.sweep('AgedGold', spline([(0, head + 30, 924), (0, head + 44, 906), (0, head + 34, 892), (0, head + 25, 900)], 4), [5, 4.4, 3.4, 1.4], sides=5, up=(1, 0, 0))
    pin = Vector((0, head + 91, 880))

    lamp = Peca('Lanterna', pin, smooth=30)
    lamp.ring('AgedGoldDark', pin + Vector((0, 0, -9)), (1, 0, 0), 9, 5.6, 4, sides=10, bevel=1)
    lamp.ring('AgedGoldDark', pin + Vector((0, 0, -23)), (0, 1, 0), 9, 5.6, 4, sides=10, bevel=1)
    base = pin.z - 34
    axis = (0, pin.y)
    lamp.lathe([(base + 4, 0, 'AgedGold'), (base + 4, 5, 'AgedGold'), (base - 2, 8, 'AgedGold'), (base - 10, 14, 'AgedGold'), (base - 20, 28, 'AgedGold'), (base - 24, 33, 'AgedGoldDark'), (base - 30, 33, 'AgedGoldDark'), (base - 31, 24, 'AgedGoldDark'), (base - 31, 0, 'AgedGoldDark')], center=axis, sides=6)
    lamp.lathe([(base - 92, 0, 'AgedGoldDark'), (base - 92, 26, 'AgedGoldDark'), (base - 96, 31, 'AgedGold'), (base - 103, 31, 'AgedGold'), (base - 109, 22, 'AgedGold'), (base - 119, 9, 'AgedGold'), (base - 128, 5, 'AgedGoldDark'), (base - 134, 0, 'AgedGoldDark')], center=axis, sides=6)
    for n in range(6):
        a = math.tau * (n + 0.5) / 6
        spot = lambda r, z: (math.cos(a) * r, pin.y + math.sin(a) * r, base + z)
        lamp.sweep('AgedGold', [spot(27, -29), spot(31, -50), spot(31, -74), spot(26, -94)], [2.6, 2.4, 2.4, 2.6], sides=4)
    light_core = Peca('LanternaLuz', pin, smooth=10)
    flame(light_core, (0, pin.y, base - 88), 54, 17, ['LumeBlue', 'LumeCyan', 'LumeWhite', 'LumeCyan', 'LumeWhite'])

    cloth = Peca('Fita', (0, head - 4, 846), smooth=50)
    for n, (side, color, back, long, drift) in enumerate(((1, 'VeilDeep', 'ClothNavy', 230, 16), (-1, 'ClothNavy', 'VeilDeep', 176, -13), (0.2, 'VeilDeep', 'ClothNavy', 132, 26))):
        y = head + 10 - n * 9
        path = spline([(side * 23, y, 850), (side * 27, y + drift * 0.3, 850 - long * 0.3), (side * 25 + 3, y + drift, 850 - long * 0.66), (side * 27, y + drift * 0.6, 850 - long)], 4)
        ribbon(cloth, color, back, path, [11, 14, 14.5, 13, 12])
        end = Vector(path[-1])
        for k in (-1, 0.1, 1): ribbon(cloth, color, back, [end + Vector((0, k * 7.5, 1)), end + Vector((0, k * 9, -14)), end + Vector((0, k * 11, -24 - (n * 7 + int(k * 9)) % 17))], [4.8, 3.6, 0.4])
    pieces = [stand(one) for one in (body, soul, lamp, light_core, cloth)]
    close('foice_lume', pieces)
    return pieces


def spire(name, seed, tall, lean):
    dice = random.Random(seed)
    p = Peca(name, smooth=2)
    shard(p, (0, 20, -160), (0, -lean, 1), tall + 160, 118, pink, thin=0.86, waist=0.62, root=0.72, lean=-0.25, turn=0.2)
    ring = 7
    for i in range(ring):
        a = math.tau * (i + dice.uniform(-0.25, 0.25)) / ring
        x, y = math.sin(a), math.cos(a)
        front = 0.5 + 0.5 * -y
        long = tall * dice.uniform(0.3, 0.5) * (1 + 0.5 * front)
        shard(p, (x * 92, y * 84 + 10, -110), (x * 0.62, y * 0.55 - lean * 0.8, 1), long + 110, dice.uniform(48, 74), violet if i % 2 else pink, thin=0.88, waist=0.6, turn=dice.random())
    for i in range(5):
        a = math.tau * (i + dice.uniform(-0.3, 0.3)) / 5
        x, y = math.sin(a), math.cos(a)
        shard(p, (x * 205, y * 190, -60), (x * 0.9, y * 0.8 - lean, 1), dice.uniform(150, 260) + 60, dice.uniform(26, 40), violet if i % 2 else pink, thin=0.9, turn=dice.random())
    return stand(p)


def rubble(name, seed):
    dice = random.Random(seed)
    p = Peca(name, smooth=3)
    count = 11
    for i in range(count):
        a = math.tau * (i + dice.uniform(-0.3, 0.3)) / count
        reach = dice.uniform(230, 330)
        size = dice.uniform(60, 125)
        with p.under(Matrix.Translation((math.sin(a) * reach, math.cos(a) * reach, dice.uniform(-20, 20))) @ spin(0, 0, -math.degrees(a)) @ spin(dice.uniform(-52, -24), dice.uniform(-16, 16), dice.uniform(-20, 20))):
            wide, deep, tall = size * dice.uniform(0.7, 1.1), size * dice.uniform(0.32, 0.5), size * dice.uniform(1.0, 1.5)
            base = [(-wide, -deep), (wide * 0.9, -deep * 1.1), (wide, deep * 0.8), (-wide * 0.8, deep)]
            jag = [dice.uniform(0.7, 1.15) for _ in base]
            rings = [[Vector((x, y, -tall * 0.6)) for x, y in base], [Vector((x * 0.94, y, tall * 0.2 * j)) for (x, y), j in zip(base, jag)], [Vector((x * 0.55 + dice.uniform(-8, 8), y * 0.6, tall * 0.7 * j)) for (x, y), j in zip(base, jag)]]
            solid(p, rings, lambda i, k, m: stone[(i + k + m) % 3], (stone[2], stone[0]), split=True, seed=seed + i)
    return stand(p)


def rune_ring():
    p = Peca('AnelRunas', smooth=60)
    count = 18
    bm = bmesh.new()
    tone = p.color('TorchGlow')
    for n in range(count):
        a = -math.tau * n / count
        for path in strokes('abcdef'[(n * 5 + n // 6) % 6], 0, 0, 62, 92, 11):
            bm.faces.new([bm.verts.new((math.cos(a) * 1000 - math.sin(a) * y, math.sin(a) * 1000 + math.cos(a) * y, z)) for y, z in path]).material_index = tone
    p.merge(bm, recalc=False)
    return stand(p)


def emblem():
    p = Peca('Emblema', smooth=60)
    bm = bmesh.new()
    tone = p.color('HollowGlow')

    def bandage(path, widths):
        path = [Vector((x, y, 0)) for x, y in path]
        edges = []
        for i, q in enumerate(path):
            ahead = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
            side = Vector((-ahead.y, ahead.x, 0)) * widths[i]
            edges.append((bm.verts.new(q + side), bm.verts.new(q - side)))
        for (a, b), (c, d) in zip(edges, edges[1:]): bm.faces.new((a, b, d, c)).material_index = tone

    for side in (-1, 1):
        bandage([(0, 500), (side * 92, 430), (side * 158, 300), (side * 178, 130), (side * 205, -110), (side * 262, -330), (side * 150, -392), (side * 74, -500), (0, -560)], [3, 13, 16, 16, 16, 15, 12, 10, 2])
        bandage([(side * 40, 330), (side * 88, 220), (side * 96, 60), (side * 128, -180), (side * 158, -300)], [2, 9, 10, 9, 1])
        bandage([(side * 26, 170), (side * 46, 0), (side * 74, -210), (side * 82, -330)], [1, 7, 7, 1])
    core = [(0, 330), (26, 190), (34, 40), (26, -140), (0, -300), (-26, -140), (-34, 40), (-26, 190)]
    bm.faces.new([bm.verts.new((x, y, 0)) for x, y in core]).material_index = tone
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    p.merge(bm, recalc=False)
    return p.finish()


def efeitos():
    pieces = [spire('EspinhoA', 3, 1120, 0.3), spire('EspinhoB', 8, 940, 0.42), spire('EspinhoC', 14, 1290, 0.2), rubble('TerraA', 5), rubble('TerraB', 12), rune_ring(), emblem()]
    close('efeitos_laminas', pieces)
    return pieces


makers = {'montante_geodo': (montante_geodo, -390, 1290, 460), 'lamina_juramento': (lamina_juramento, -400, 850, 460), 'sabre_sineiro': (sabre_sineiro, -240, 870, 420), 'foice_lume': (foice_lume, -840, 1100, 1240), 'efeitos_laminas': (efeitos, 0, 0, 0)}


for name in [a for a in args if not a.startswith('--')] or makers:
    reset()
    make, low, high, wide = makers[name]
    made = make()
    if not wide:
        if '--fotos' in args:
            for i, one in enumerate(made):
                for other in made: other.hide_render = other is not one and not (one.name.startswith('Espinho') and other.name == 'TerraA')
                tall = max(one.dimensions) * 1150
                look(os.path.join(folder, 'efeito_' + one.name + '.png'), (900, 900, 2600), (0, 0 if one.name in ('AnelRunas', 'Emblema') else 380 if 'Espinho' in one.name else 40, 0), width=max(tall, 1300 if 'Espinho' in one.name else tall), size=(700, 700), mood='dark')
        continue
    extra = [o for o in bpy.context.scene.objects if o.name.startswith('Escudo')]
    if extra and '--fotos' in args:
        others = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o not in extra]
        for o in others: o.hide_render = True
        for mood, tag in (('day', ''), ('dark', 'noite_')):
            look(os.path.join(folder, name + '_escudo_' + tag + '1.png'), (0, 0, 2000), (0, -20, 0), width=470, size=(900, 1000), mood=mood)
            look(os.path.join(folder, name + '_escudo_' + tag + '2.png'), (1500, 700, 1500), (0, -20, 0), width=470, size=(900, 1000), mood=mood)
            look(os.path.join(folder, name + '_escudo_' + tag + '3.png'), (-900, 600, -1700), (0, -20, 0), width=470, size=(900, 1000), mood=mood)
        for o in others: o.hide_render = False
        for o in extra: o.hide_render = True
    if '--fotos' in args:
        photos(name, low, high, wide)
        photos(name + '_noite', low, high, wide, 'dark')
    if '--mao' in args:
        held(os.path.join(folder, name + '_mao.png'), (170, -250, 400), 58, 4, -30)
        held(os.path.join(folder, name + '_mao_noite.png'), (170, -250, 400), 58, 4, -30, mood='dark')
