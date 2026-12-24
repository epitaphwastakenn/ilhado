import time
from VULTO_kit import *
import VULTO_rosto as rosto
from VULTO_rosto import face, sink

started = time.time()
reset()
quick = 'rapido' in sys.argv
look = rosto.looks[next((a[6:] for a in sys.argv if a.startswith('rosto=')), 'a')]
mark = next((a[6:] for a in sys.argv if a.startswith('marca=')), '')

suit = (0.0146, 0.0138, 0.0110)
lapel = (0.0158, 0.0150, 0.0120)
trousers = (0.0137, 0.0130, 0.0104)
lining = (0.010, 0.010, 0.012)
shirt = (0.60, 0.62, 0.655)
tie = (0.0095, 0.0095, 0.0110)
leather = (0.0115, 0.0108, 0.0108)
sole = (0.006, 0.006, 0.006)
button = (0.012, 0.012, 0.013)
skin = rosto.skin
cloth = (0.0106, 0.0100, 0.0082)
under = (0.0084, 0.0080, 0.0068)
steel = (0.10, 0.105, 0.115)
wood = (0.020, 0.012, 0.009)
wool, silk, matte, shine, metal = (0.22, 0.55), (0.55, 0.35), (0.12, 0.15), (0.86, 0.1), (0.8, 0.1)

grip = vec(0.168, 1.335, 0.268)
lean = unit(vec(-0.085, 0.985, -0.115))
shoulder, elbow = vec(0.187, 1.530, -0.012), vec(0.228, 1.182, -0.040)
wrist = elbow + unit(vec(-0.115, 0.405, 0.905)) * 0.305
free = vec(0.187, 1.530, -0.012), vec(0.222, 1.180, -0.030), vec(0.226, 0.877, 0.022)

bones = {
    'quadril': ('', (0, 0.985, 0)),
    'coluna': ('quadril', (0, 1.12, -0.012)),
    'peito': ('coluna', (0, 1.32, -0.018)),
    'pescoco': ('peito', (0, 1.575, -0.032)),
    'cabeca': ('pescoco', (0, 1.686, -0.014)),
    'bracoE': ('peito', tuple(flip(free[0]))),
    'antebracoE': ('bracoE', tuple(flip(free[1]))),
    'maoE': ('antebracoE', tuple(flip(free[2]))),
    'bracoD': ('peito', tuple(shoulder)),
    'antebracoD': ('bracoD', tuple(elbow)),
    'maoD': ('antebracoD', tuple(wrist)),
    'coxaE': ('quadril', (-0.092, 0.970, 0)),
    'canelaE': ('coxaE', (-0.093, 0.530, 0.008)),
    'peE': ('canelaE', (-0.095, 0.092, -0.018)),
    'coxaD': ('quadril', (0.092, 0.970, 0)),
    'canelaD': ('coxaD', (0.093, 0.530, 0.008)),
    'peD': ('canelaD', (0.095, 0.092, -0.018)),
}

body = Body()


def blend(pairs):
    def skin(points):
        y = points[:, 1]
        out, names, stops = {}, [n for n, _ in pairs], [s for _, s in pairs]
        for i, name in enumerate(names):
            w = np.ones(len(points))
            if i > 0: w *= smoothstep(stops[i][0], stops[i][1], y)
            if i < len(names) - 1: w *= 1 - smoothstep(stops[i + 1][0], stops[i + 1][1], y)
            out[name] = out.get(name, 0) + w
        return out
    return skin


def torso_skin(points):
    out = blend([('quadril', (0, 0)), ('coluna', (1.02, 1.16)), ('peito', (1.18, 1.36))])(points)
    low = 1 - smoothstep(0.86, 1.0, points[:, 1])
    side = smoothstep(-0.13, 0.13, points[:, 0])
    for name, share in (('coxaE', 1 - side), ('coxaD', side)):
        out[name] = low * share * 0.27
    out['quadril'] = out['quadril'] - low * 0.27
    return out


frame = [
    (0.842, 0.176, 0.116, 0.128, 2.35),
    (0.880, 0.1755, 0.116, 0.130, 2.35),
    (0.950, 0.1735, 0.114, 0.130, 2.3),
    (1.030, 0.163, 0.108, 0.117, 2.3),
    (1.110, 0.1525, 0.104, 0.101, 2.3),
    (1.170, 0.1515, 0.106, 0.098, 2.3),
    (1.250, 0.159, 0.113, 0.103, 2.3),
    (1.340, 0.1705, 0.120, 0.114, 2.35),
    (1.420, 0.180, 0.121, 0.122, 2.4),
    (1.480, 0.189, 0.115, 0.122, 2.4),
    (1.520, 0.196, 0.104, 0.116, 2.3),
    (1.548, 0.193, 0.090, 0.106, 2.1),
    (1.566, 0.168, 0.077, 0.096, 2.0),
    (1.582, 0.132, 0.067, 0.088, 2.0),
    (1.598, 0.096, 0.060, 0.080, 2.0),
    (1.612, 0.070, 0.054, 0.072, 2.0),
]


def jacket_ring(y, sides, grow=0.0):
    a, front, back, power = curve(frame, y)[0]
    points = []
    for s in range(sides):
        t = s * math.tau / sides
        x, z = math.sin(t), math.cos(t)
        k = (abs(x) ** power + abs(z) ** power) ** (-1 / power)
        depth = front if z > 0 else back
        points.append((x * k * (a + grow), y, z * k * (depth + grow) - 0.006))
    return points


def jacket_shape(rows, sides, grow=0.0):
    heights = np.concatenate([np.linspace(0.842, 1.50, rows, endpoint=False), np.linspace(1.50, 1.612, rows // 3)])
    points = np.array([p for y in heights for p in jacket_ring(y, sides, grow)])
    x, y, z = points[:, 0], points[:, 1], points[:, 2]
    spine = np.exp(-(x / 0.022) ** 2) * (z < 0) * smoothstep(1.02, 1.2, y) * (1 - smoothstep(1.45, 1.56, y))
    points[:, 2] += spine * 0.005
    blades = np.exp(-((np.abs(x) - 0.085) / 0.05) ** 2 - ((y - 1.42) / 0.07) ** 2) * (z < 0)
    points[:, 2] -= blades * 0.006
    chest = np.exp(-((np.abs(x) - 0.08) / 0.055) ** 2 - ((y - 1.385) / 0.075) ** 2) * (z > 0)
    points[:, 2] += chest * 0.007
    return points, grid_faces(len(heights), sides, True)


solid, solid_faces = jacket_shape(60, 96)
tree = BVHTree.FromPolygons(solid.tolist(), solid_faces.tolist())
solid_normals = shaded(solid, solid_faces)[2]
if np.sum(solid_normals * (solid - vec(0, 1.2, 0)) * vec(1, 0, 1)) < 0: solid_normals = -solid_normals


def cloth_normal(spots):
    out = np.zeros_like(spots)
    for i, p in enumerate(spots):
        away = np.sum((solid - p) ** 2, axis=1)
        near = np.argpartition(away, 6)[:6]
        out[i] = np.sum(solid_normals[near] / (away[near] + 1e-6)[:, None], axis=0)
    return unit(out)


def front(spots):
    out = np.zeros(len(spots))
    last = 0.08
    for i, (x, y) in enumerate(spots):
        hit = tree.ray_cast(Vector((x, y, 0.6)), Vector((0, 0, -1)), 1.0)
        if hit[0] is None:
            near = tree.find_nearest(Vector((x, y, 0.05)))
            out[i] = near[0][2]
        else: out[i] = hit[0][2]
    return out


opening = rounded([(0.0, 1.128, 0.0), (0.0525, 1.500, 0.0), (0.0740, 1.556, 0.0), (0.0800, 1.600, 0.0), (0.0, 1.650, 0.0), (-0.0800, 1.600, 0.0), (-0.0740, 1.556, 0.0), (-0.0525, 1.500, 0.0)], 0.012)

points, faces = jacket_shape(72, 120)
grown = opening * np.array([1.12, 1.0])


def carved(points, faces):
    field = edge_distance(grown, points[:, :2]) * np.where(inside(grown, points[:, :2]), 1, -1)
    field = np.where(points[:, 2] > 0.0, field, -1.0)
    points, faces, side = stained(points, faces, np.array(['fica'] * len(faces), dtype=object), field, 'sai')
    return points, faces[side == 'fica']


points, faces = carved(points, faces)
body.mesh(points, faces, suit, wool, torso_skin)
inner, inner_faces = carved(*jacket_shape(40, 72, -0.006))
body.mesh(inner, inner_faces[:, ::-1], lining, matte, torso_skin)

ring = np.array(jacket_ring(0.858, 60, -0.004))
floor = np.concatenate([ring, [ring.mean(axis=0)]])
body.mesh(floor, np.array([(60, s, (s + 1) % 60) for s in range(60)]), lining, matte, torso_skin)

shirt_zone = rounded([(0.0, 1.105, 0.0), (0.066, 1.500, 0.0), (0.050, 1.548, 0.0), (0.0, 1.562, 0.0), (-0.050, 1.548, 0.0), (-0.066, 1.500, 0.0)], 0.010)
points, faces, normals = patch(shirt_zone, front, lambda p: np.full(len(p), -0.009), cloth_normal, 0.012, 0.001)
body.add(points, faces, normals, shirt, matte, 'peito')


def roll(spots):
    t = np.clip((spots[:, 1] - 1.128) / (1.565 - 1.128), 0, 1)
    line = 0.002 + 0.0585 * t
    return np.abs(spots[:, 0]) - line


def lapel_lift(spots):
    away = np.maximum(roll(spots), 0)
    return 0.0052 + 0.0062 * np.exp(-(away / 0.012) ** 2)


side = [(0.0025, 1.128, 0.0), (0.030, 1.200, 0.03), (0.076, 1.325, 0.05), (0.117, 1.452, 0.003), (0.076, 1.4735, 0.002), (0.092, 1.545, 0.0), (0.0605, 1.556, 0.0)]
outline = rounded(side, 0.006)
points, faces, normals = patch(outline, front, lapel_lift, cloth_normal, 0.0075, 0.012)
body.add(points, faces, normals, lapel, wool, torso_skin)
other_side = outline * np.array([-1, 1])
points, faces, normals = patch(other_side[::-1], front, lambda p: lapel_lift(p) - 0.0008, cloth_normal, 0.0075, 0.012)
body.add(points, faces, normals, lapel, wool, torso_skin)


def strip(fold, fall, stand, bulge, segments=48, across=7, tip=None):
    a, b, c = path3(fold, segments), path3(fall, segments), path3(stand, segments)
    rows = []
    for i in range(segments):
        out = unit(np.array([b[i][0], 0.0, b[i][2] + 0.02]))
        line = [c[i], c[i] * 0.4 + a[i] * 0.6 - out * 0.001, a[i] + vec(0, 0.0012, 0) - out * 0.0015]
        for t in np.linspace(0, 1, across):
            p = a[i] * (1 - t) + b[i] * t + out * (bulge * math.sin(math.pi * min(1, t * 1.15)) + 0.0025)
            line.append(p)
        line.append(b[i] - out * 0.004)
        rows.append(line)
    count = len(rows[0])
    points = np.array([p for r in rows for p in r])
    faces = grid_faces(segments, count, False).tolist()
    for start, turn in ((0, 1), ((segments - 1) * count, -1)):
        for k in range(1, count - 1): faces.append((start, start + k, start + k + 1)[::turn])
    faces = np.array(faces)
    a, b, c = points[faces[:, 0]], points[faces[:, 1]], points[faces[:, 2]]
    outer = (faces % count).min(axis=1) >= 3
    away = (a + b + c) / 3 * vec(1, 0, 1) + vec(0, 0.03, 0.02)
    if np.sum((np.cross(b - a, c - a) * away)[outer]) < 0: faces = faces[:, ::-1]
    return points, faces


def pushed(points, count, start, lift, low=0.0, hug=0.0):
    points = points.copy()
    for i, p in enumerate(points):
        k = i % count
        if k < start: continue
        near, normal, *_ = tree.find_nearest(Vector(p))
        normal = vec(*normal)
        if normal @ (np.array(near) - vec(0, 1.2, 0)) < 0: normal = -normal
        share = (k - start) / (count - 1 - start)
        wanted = low + (lift - low) * min(1.0, 4 * share * (1 - share) + 0.5) if k < count - 1 else min(low - 0.004, -0.003)
        gap = (p - np.array(near)) @ normal
        if gap < wanted: points[i] = p + normal * (wanted - gap)
        elif hug: points[i] = p + normal * (wanted - gap) * hug * share ** 3
    return points


def both_ways(half):
    half = [np.array(p, float) for p in half]
    return [flip(p) for p in half[:0:-1]] + half


def on_front(points, lift):
    return [(x, y, z if z is not None else front(np.array([[x, y]]))[0] + lift) for x, y, z in points]


fold = both_ways([(0, 1.634, -0.086), (0.049, 1.630, -0.071), (0.0765, 1.619, -0.020), (0.0770, 1.596, 0.036), (0.0700, 1.556, 0.084), (0.0585, 1.503, 0.1130)])
fall = both_ways(on_front([(0, 1.572, -0.112), (0.072, 1.576, -0.100), (0.118, 1.594, -0.022), (0.117, 1.570, 0.050), (0.112, 1.512, None), (0.100, 1.4835, None)], 0.0045))
stand = both_ways([(0, 1.590, -0.080), (0.043, 1.586, -0.064), (0.071, 1.573, -0.018), (0.0715, 1.550, 0.034), (0.0655, 1.520, 0.072), (0.0555, 1.484, 0.099)])
points, faces = strip(fold, fall, stand, 0.0035, 72)
points = pushed(points, 11, 2, 0.0072, 0.0060, 1.0)
table = points.reshape(-1, 11, 3)
for _ in range(4): table[2:-2, 3:] = table[2:-2, 3:] * 0.5 + (table[1:-3, 3:] + table[3:-1, 3:]) * 0.25
for row in (0, -1):
    for k in range(2, 11):
        near, normal, *_ = tree.find_nearest(Vector(table[row, k]))
        table[row, k] = np.array(near) - unit(vec(*normal)) * (0.003 if vec(*normal) @ (np.array(near) - vec(0, 1.2, 0)) > 0 else -0.003)
points = table.reshape(-1, 3)
faces = faces[np.ptp(faces // 11, axis=1) > 0]
body.mesh(points, faces, lapel, wool, 'peito', 48)

fold = both_ways([(0, 1.650, -0.0790), (0.044, 1.645, -0.062), (0.0645, 1.630, -0.018), (0.0585, 1.614, 0.032), (0.034, 1.601, 0.0625), (0.0095, 1.593, 0.0765)])
fall = both_ways([(0, 1.612, -0.0880), (0.050, 1.606, -0.070), (0.0700, 1.592, -0.018), (0.0670, 1.568, 0.040), (0.0545, 1.544, 0.080), (0.0385, 1.523, 0.1010)])
stand = both_ways([(0, 1.600, -0.0745), (0.041, 1.596, -0.058), (0.060, 1.585, -0.017), (0.055, 1.570, 0.030), (0.033, 1.560, 0.060), (0.0075, 1.555, 0.0735)])
points, faces = strip(fold, fall, stand, 0.0020, 72)
share = smoothstep(1.545, 1.600, points[:, 1])[:, None]
points = points * share + pushed(points, 11, 2, -0.0030, -0.0040) * (1 - share)
body.mesh(points, faces, shirt, matte, 'peito', 48)


def shirt_front(spots): return front(spots) - 0.009


blade = rounded([(-0.0125, 1.560, 0.0), (0.0125, 1.560, 0.0), (0.0275, 1.12, 0.0), (-0.0275, 1.12, 0.0)], 0.006)
points, faces, normals = patch(blade, shirt_front, lambda p: 0.0075 - 0.0028 * (np.abs(p[:, 0]) / 0.027) ** 2 + 0.012 * smoothstep(1.49, 1.555, p[:, 1]), cloth_normal, 0.006, 0.006)
body.add(points, faces, normals, tie, silk, 'peito')
knot = Clay(0.0022, 0.05)
knot.box((0, 1.568, 0.0850), (0.0125, 0.0175, 0.0075), k=0.004, rot=euler(-16, 0, 0), round=0.006)
knot.box((0, 1.5785, 0.0815), (0.0175, 0.0080, 0.0075), k=0.012, rot=euler(-16, 0, 0), round=0.006)
points, faces, normals = clay_mesh(knot, 700)
body.add(points, faces, normals, tie, silk, 'peito')

panel = rounded([(-0.013, 1.140, 0.0), (0.105, 1.140, 0.0), (0.105, 0.846, 0.0), (-0.011, 0.846, 0.075)], 0.008)
points, faces, normals = patch(panel, front, lambda p: 0.0065 * (1 - smoothstep(0.030, 0.1, p[:, 0])) - 0.0020, cloth_normal, 0.010, 0.006)
body.add(points, faces, normals, suit, wool, torso_skin)
for x in (-1, 1):
    flap = rounded([(x * 0.066, 1.012, 0.0), (x * 0.140, 1.024, 0.0), (x * 0.142, 0.978, 0.010), (x * 0.066, 0.966, 0.010)], 0.006)
    points, faces, normals = patch(flap if x > 0 else flap[::-1], front, lambda p: np.full(len(p), 0.0042), cloth_normal, 0.008, 0.005)
    body.add(points, faces, normals, suit, wool, torso_skin)
welt = rounded([(-0.118, 1.396, 0.0), (-0.062, 1.388, 0.0), (-0.0605, 1.4075, 0.002), (-0.117, 1.4165, 0.002)], 0.006)
points, faces, normals = patch(welt[::-1], front, lambda p: np.full(len(p), 0.0036), cloth_normal, 0.007, 0.004)
body.add(points, faces, normals, suit, wool, 'peito')


def disc(center, normal, radius, thick, color, look, skin, sides=20):
    normal = unit(np.array(normal, float))
    points, faces = tube([center - normal * 0.003, center + normal * thick * 0.6, center + normal * thick, center + normal * thick * 0.75], [radius, radius, radius * 0.82, radius * 0.55], sides, (0, 1, 0.01))
    body.mesh(points, faces, color, look, skin, 50)


for y in (1.108, 1.012):
    z = front(np.array([[0.002, y]]))[0] + 0.0045
    disc(vec(0.002, y, z), (0, 0, 1), 0.0095, 0.0036, button, silk, torso_skin)


def sleeve(points3, lower, twist, back):
    a, b, c = points3
    path = [a + vec(0.002 if a[0] > 0 else -0.002, 0.020, 0.0), a + vec(0, 0.012, 0), a + (b - a) * 0.08, a + (b - a) * 0.3, a + (b - a) * 0.6]
    bend = unit(b - a) @ unit(c - b)
    reach = 0.10 if bend > 0.8 else 0.075
    path += [b - unit(b - a) * reach, b + (back * 0.004), b + unit(c - b) * reach]
    path += [b + (c - b) * 0.6, b + (c - b) * 0.82, c - unit(c - b) * 0.012]
    path = np.array(path)
    line = path3(path, 46)
    along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(line, axis=0), axis=1))])
    along /= along[-1]
    sizes = curve([(0, 0.010, 0.012), (0.012, 0.034, 0.044), (0.035, 0.0455, 0.0610), (0.075, 0.0520, 0.0690), (0.16, 0.0535, 0.0690), (0.32, 0.0495, 0.0605), (0.52, 0.0455, 0.0530), (0.75, 0.0400, 0.0445), (1.0, 0.0345, 0.0385)], along)
    points, faces = tube(line, [tuple(s) for s in sizes], 40, (0, 0, 1), False, 2.1)
    faces = outward(points, faces)
    last = points[-40:]
    lip_ring = last * 0.93 + last.mean(axis=0) * 0.07 - unit(c - b) * 0.004
    deep = last * 0.90 + last.mean(axis=0) * 0.10 - unit(c - b) * 0.05
    count = len(points)
    points = np.concatenate([points, lip_ring, deep])
    extra = grid_faces(3, 40, True)
    first = np.concatenate([np.arange(count - 40, count), np.arange(count, count + 80)])
    extra = first[extra]
    faces = np.concatenate([faces, extra if np.all(outward_like(points, faces, extra)) else extra[:, ::-1]])
    crown = len(points)
    points = np.concatenate([points, [line[0] + vec(0, 0.003, 0)]])
    lid = np.array([(crown, s, (s + 1) % 40) for s in range(40)])
    n = np.cross(points[lid[0, 1]] - points[crown], points[lid[0, 2]] - points[crown])
    return points, np.concatenate([faces, lid if n[1] > 0 else lid[:, ::-1]])


def outward_like(points, faces, extra):
    a = points[extra[0]]
    center = points[extra[0]].mean(axis=0)
    axis = points[-40:].mean(axis=0)
    n = np.cross(a[1] - a[0], a[2] - a[0])
    down = points[-120:-80].mean(axis=0) - points[-160:-120].mean(axis=0)
    return n @ down > 0


def arm_skin(points3, upper, fore, hand, soft=0.055):
    a, b, c = points3

    def skin_of(points):
        way = unit(unit(b - a) + unit(c - b))
        bend = smoothstep(-soft, soft, (points - b) @ way)
        top = 1 - smoothstep(-0.03, 0.10, (points - a) @ unit(b - a))
        return {'peito': top * 0.55, upper: (1 - bend) * (1 - top * 0.55), fore: bend * (1 - top * 0.55)}
    return skin_of


right, left = (shoulder, elbow, wrist), tuple(flip(p) for p in free)
for joints, names, back in ((right, ('bracoD', 'antebracoD', 'maoD'), unit(elbow - (shoulder + wrist) / 2)), (left, ('bracoE', 'antebracoE', 'maoE'), vec(0, 0, -1))):
    points, faces = sleeve(joints, None, 0, back)
    body.mesh(points, faces, suit, wool, arm_skin(joints, *names))
    way = unit(joints[2] - joints[1])
    cuff, cuff_faces = tube([joints[2] - way * 0.05, joints[2] - way * 0.004, joints[2] + way * 0.0025, joints[2] + way * 0.003, joints[2] - way * 0.02], [(0.0300, 0.0335), (0.0300, 0.0335), (0.0297, 0.0332), (0.0280, 0.0315), (0.0265, 0.030)], 36, (0, 0, 1), False, 2.1)
    body.mesh(cuff, outward(cuff, cuff_faces), shirt, matte, names[1], 60)
    side_way = unit(np.cross(way, (1, 0, 0)))
    for k in range(3):
        spot = joints[2] - way * (0.028 + k * 0.014) - side_way * (0.0375 + k * 0.0004) * (1 if side_way[2] > 0 else -1)
        disc(spot, spot - (joints[2] - way * (0.028 + k * 0.014)), 0.0052, 0.0022, button, silk, names[1], 12)


leg_rings = [
    (0.092, 0.0, 0.0515, 0.0715, 0.0),
    (0.110, 0.0, 0.0512, 0.0705, 0.0),
    (0.180, 0.0, 0.0510, 0.0665, 0.0),
    (0.330, 0.0, 0.0545, 0.0660, 0.0),
    (0.530, 0.0, 0.0610, 0.0700, 0.0),
    (0.700, 0.0, 0.0730, 0.0830, 0.0),
    (0.800, 0.0, 0.0780, 0.0900, 0.0),
    (0.850, 0.0, 0.0760, 0.0890, 0.0),
    (0.900, 0.0, 0.0700, 0.0840, 0.0),
    (0.960, 0.0, 0.0560, 0.0640, 0.0),
]


def trouser(side):
    sides = 44
    heights = np.concatenate([np.linspace(0.036, 0.14, 8, endpoint=False), np.linspace(0.14, 0.955, 38)])
    points = []
    for y in heights:
        _, rx, rz, _ = curve(leg_rings, max(y, 0.092))[0]
        cx = 0.095 - 0.004 * smoothstep(0.1, 0.9, y) - 0.006 * smoothstep(0.8, 1.0, y)
        cz = 0.010 * math.exp(-((y - 0.5) / 0.22) ** 2) - 0.008 * smoothstep(0.75, 1.0, y) - 0.004 * (1 - smoothstep(0.1, 0.4, y))
        break_line = 0.0045 * math.exp(-((y - 0.115) / 0.022) ** 2)
        for s in range(sides):
            t = s * math.tau / sides
            x, z = math.sin(t), math.cos(t)
            k = (abs(x) ** 2.15 + abs(z) ** 2.15) ** (-1 / 2.15)
            crease = math.exp(-(x / 0.16) ** 2) * (0.0065 if z > 0 else 0.0050) * (1 - smoothstep(0.86, 0.98, y))
            drop = -0.012 * (0.5 - 0.5 * z) * (1 - smoothstep(0.036, 0.13, y)) + 0.016 * max(0.0, z) ** 2 * (1 - smoothstep(0.036, 0.10, y))
            points.append((side * (cx + x * k * rx), y + drop, cz + z * k * rz + math.copysign(crease, z) - break_line * max(0.0, z)))
    points = np.array(points)
    faces = grid_faces(len(heights), sides, True)
    faces = faces[:, ::-1] if side < 0 else faces
    first = points[:sides]
    rim = first * vec(0.94, 1, 0.94) + first.mean(axis=0) * vec(0.06, 0, 0.06)
    deep = rim * vec(0.96, 1, 0.96) + rim.mean(axis=0) * vec(0.04, 0, 0.04) + vec(0, 0.06, 0)
    base = len(points)
    points = np.concatenate([points, rim, deep])
    hem = np.concatenate([np.arange(sides), np.arange(base, base + sides * 2)])[grid_faces(3, sides, True)]
    return points, np.concatenate([faces, hem if side < 0 else hem[:, ::-1]])


def leg_skin(end):
    thigh, shin, foot = 'coxa' + end, 'canela' + end, 'pe' + end

    def skin_of(points):
        y = points[:, 1]
        hip = smoothstep(0.90, 1.03, y)
        knee = smoothstep(0.455, 0.605, y)
        foot_share = (1 - smoothstep(0.03, 0.14, y)) * 0.12
        return {'quadril': hip, thigh: knee * (1 - hip), shin: (1 - knee) * (1 - foot_share), foot: (1 - knee) * foot_share}
    return skin_of


def crease_tint(points):
    return np.broadcast_to(np.array(trousers), (len(points), 3))


for side, end in ((-1, 'E'), (1, 'D')):
    points, faces = trouser(side)
    middle = points.mean(axis=0)
    body.mesh(points, faces, crease_tint, wool, leg_skin(end), 38)


def shoe(side, end):
    outline = []
    for t in np.linspace(0, math.tau, 64, endpoint=False):
        x, z = math.sin(t), math.cos(t)
        z = 0.151 * math.copysign(abs(z) ** 0.92, z)
        u = (z + 0.151) / 0.302
        half = curve([(0, 0.020), (0.08, 0.0315), (0.25, 0.0345), (0.45, 0.0375), (0.68, 0.0475), (0.85, 0.0435), (0.95, 0.0335), (1.0, 0.0215)], u)[0][0]
        bow = 0.007 * math.sin(math.pi * u) ** 2
        width = half * math.copysign(min(1.0, abs(x) ** 0.55 * 1.0), x)
        outline.append((width - bow * 0.6 + 0.004 * smoothstep(0.6, 1.0, u) * -1, z + 0.040))
    outline = np.array(outline)
    center = np.array([0.0, 0.035])
    rows, points = [], []
    for y, grow in ((0.0, -0.002), (0.0015, 0.0025), (0.0105, 0.0032), (0.012, 0.0015)):
        for p in outline:
            q = p + unit(p - center) * grow
            lift = 0.009 * smoothstep(0.075, 0.185, p[1]) ** 2 + (0.010 if 0.012 < 0 else 0)
            points.append((q[0], y + lift, q[1]))
    count = len(outline)
    slab = np.array(points)
    faces = grid_faces(4, count, True).tolist()
    slab = np.concatenate([slab, [slab[:count].mean(axis=0)]])
    faces += [(len(slab) - 1, s, (s + 1) % count) for s in range(count)]
    upper = []
    levels = np.concatenate([np.linspace(0, 0.75, 7), np.linspace(0.82, 1, 7)])
    for v in levels:
        for p in outline:
            u = (p[1] - 0.040 + 0.151) / 0.302
            shrink = (1 - v ** 3.0) ** (1 / 3.0) if v < 1 else 0.0
            q = np.array([p[0] * shrink, 0.035 + (p[1] - 0.035) * shrink])
            w = (q[1] - 0.040 + 0.151) / 0.302
            top = curve([(0, 0.066), (0.12, 0.080), (0.32, 0.094), (0.48, 0.080), (0.62, 0.062), (0.80, 0.051), (1.0, 0.041)], w)[0][0]
            lift = 0.009 * smoothstep(0.075, 0.185, q[1]) ** 2
            upper.append((q[0], 0.011 + (top - 0.011) * v + lift * (1 - v), q[1]))
    upper = np.array(upper)
    upper_faces = grid_faces(len(levels), count, True)
    yaw = math.radians(7)
    turn = np.array([[math.cos(yaw), 0, math.sin(yaw)], [0, 1, 0], [-math.sin(yaw), 0, math.cos(yaw)]])
    place = vec(0.097, 0, 0)
    for spots, tris, color, look, angle in ((slab, np.array(faces), sole, matte, 45), (upper, upper_faces, leather, shine, 180)):
        spots = spots @ turn.T + place
        if side < 0: spots, tris = flip(spots), tris[:, ::-1]
        body.mesh(spots, tris, color, look, 'pe' + end, angle)


shoe(-1, 'E')
shoe(1, 'D')


def finger(clay, points, radii, root=0.010):
    for i in range(len(points) - 1): clay.cone(points[i], points[i + 1], radii[i], radii[i + 1], k=root if i == 0 else 0.0012)


def hand_mesh(clay, triangles, bone):
    points, faces, normals = clay_mesh(clay, triangles, 1)

    def tone(p):
        return np.broadcast_to(np.array(skin) * 0.95, (len(p), 3))
    body.add(points, faces, normals, tone, face, bone)


def relaxed():
    clay = Clay(0.0019, 0.05)
    w = flip(free[2])
    down = unit(flip(free[2]) - flip(free[1])) * 0.35 + vec(0, -0.65, 0)
    down = unit(down + vec(0, -0.2, 0.05))
    fore = unit(vec(0, 0, 1) - down * down[2])
    palm = np.cross(fore, down)
    if palm[0] < 0: palm = -palm

    def at(d, f, p): return w + down * d + fore * f + palm * p
    clay.cone(at(-0.05, 0, 0), at(0.012, 0, 0), 0.0245, 0.0235, k=0.0)
    clay.cone(at(0.020, 0.012, 0.0), at(0.082, 0.026, 0.002), 0.0165, 0.0125, k=0.022)
    clay.cone(at(0.020, -0.004, 0.0), at(0.086, 0.007, 0.0), 0.0165, 0.0125, k=0.014)
    clay.cone(at(0.018, -0.014, 0.0), at(0.082, -0.022, 0.003), 0.0150, 0.0110, k=0.014)
    for f, length, curl, r in ((0.028, 0.086, 0.016, 0.0088), (0.0095, 0.094, 0.020, 0.0091), (-0.0085, 0.088, 0.023, 0.0087), (-0.0245, 0.070, 0.024, 0.0077)):
        base = 0.080 - abs(f) * 0.12
        finger(clay, [at(base, f * 0.92, 0.001), at(base + length * 0.46, f, curl * 0.22), at(base + length * 0.74, f, curl * 0.62), at(base + length * 0.96, f * 0.98, curl * 1.25)], [r * 1.06, r, r * 0.94, r * 0.82])
    finger(clay, [at(0.022, 0.018, 0.010), at(0.052, 0.040, 0.020), at(0.080, 0.045, 0.024), at(0.103, 0.043, 0.026)], [0.0150, 0.0115, 0.0098, 0.0082])
    hand_mesh(clay, 3600, 'maoE')


def gripping():
    clay = Clay(0.0019, 0.05)
    way = unit(wrist - elbow)
    axis = lean
    ahead = unit(way - axis * (way @ axis))
    out = np.cross(axis, ahead)
    if out[0] < 0: out = -out
    palm = grip + out * 0.017 - ahead * 0.010

    def at(h, f, s): return grip + axis * h + ahead * f + out * s
    clay.cone(wrist - way * 0.05, wrist + way * 0.008, 0.0245, 0.0235, k=0.0)
    for h, r in ((0.030, 0.0135), (0.010, 0.0145), (-0.010, 0.0140), (-0.029, 0.0125)):
        clay.cone(wrist + way * 0.018 + axis * h * 0.45 + out * 0.004, at(h, 0.006, 0.0235), 0.0165, r * 0.92, k=0.018)
    for h, r, tuck in ((0.031, 0.0089, 0.0), (0.0115, 0.0093, 0.001), (-0.0085, 0.0089, 0.001), (-0.0275, 0.0079, 0.0)):
        ring = 0.0118 + r * 0.92
        spots = []
        for a in (18, 62, 112, 158, 205, 238):
            t = math.radians(a)
            spots.append(at(h - 0.003 * math.sin(t), ring * math.sin(t) * 1.08, ring * math.cos(t) * 1.05))
        finger(clay, spots, [r * 1.04, r * 1.05, r * 0.98, r * 0.95, r * 0.9, r * 0.8])
    finger(clay, [at(0.020, -0.034, 0.004), at(0.043, -0.021, -0.010), at(0.049, -0.002, -0.0185), at(0.046, 0.016, -0.0225)], [0.0142, 0.0112, 0.0100, 0.0084])
    hand_mesh(clay, 4200, 'maoD')


relaxed()
gripping()


rosto.build(body, look, 11000 if quick else 17000)

umbrella = Body()
top, radius, depth, ribs = 0.762, 0.575, 0.205, 8
bow = math.radians(62)


def rib_point(k, r):
    a = (k + 0.5) * math.tau / ribs
    y = -depth * (1 - np.cos(r * bow)) / (1 - math.cos(bow))
    reach = radius * np.sin(r * bow) / math.sin(bow)
    return np.array([math.sin(a) * reach, y, math.cos(a) * reach])


def gore(k, drop, rows=22, columns=15):
    points = []
    for i in range(rows):
        r = i / (rows - 1)
        for j in range(columns):
            s = j / (columns - 1)
            hang = 4 * s * (1 - s)
            q = r * (1 - 0.055 * hang * r ** 3)
            a, b = rib_point(k, q), rib_point(k + 1, q)
            p = a * (1 - s) + b * s
            swell = p * vec(1, 0, 1)
            p = p + swell * hang * 0.030 * (1 - 0.6 * r) + vec(0, -0.004 * hang * r, 0)
            points.append(p + vec(0, top - drop, 0))
    faces = grid_faces(rows, columns, False)
    return np.array(points), faces


for k in range(ribs):
    outer, faces = gore(k, 0.0)
    a = outer[faces[40]]
    if np.cross(a[1] - a[0], a[2] - a[0])[1] < 0: faces = faces[:, ::-1]
    umbrella.mesh(outer, faces, cloth, silk, 'cabo')
    lower, _ = gore(k, 0.0022)
    umbrella.mesh(lower, faces[:, ::-1], under, matte, 'cabo')
    edge = np.concatenate([outer[-15:], lower[-15:]])
    band = grid_faces(2, 15, False)
    umbrella.mesh(edge, np.concatenate([band]), cloth, matte, 'cabo')
    umbrella.mesh(edge, np.concatenate([band[:, ::-1]]), cloth, matte, 'cabo')
    line = np.array([rib_point(k, r) + vec(0, top - 0.0048, 0) for r in np.linspace(0.03, 1.0, 16)])
    spots, tris = tube(line, [0.0020] * 16, 6, (0, 1, 0.01))
    umbrella.mesh(spots, tris, steel, metal, 'cabo')
    middle, runner = rib_point(k, 0.50) + vec(0, top - 0.006, 0), vec(0, top - 0.235, 0)
    way = unit(middle * vec(1, 0, 1))
    spots, tris = tube([runner + way * 0.010, middle], [0.0017, 0.0017], 6, (0, 1, 0.01))
    umbrella.mesh(spots, tris, steel, metal, 'cabo')
    tip = rib_point(k, 1.0) + vec(0, top, 0)
    away = unit(rib_point(k, 1.0) - rib_point(k, 0.94))
    spots, tris = tube([tip - away * 0.006, tip + away * 0.004, tip + away * 0.011, tip + away * 0.013], [0.0023, 0.0025, 0.0021, 0.0007], 8, (0, 1, 0.01))
    umbrella.mesh(spots, tris, steel, metal, 'cabo')

spots, tris = tube([(0, -0.05, 0)] + [(0, y, 0) for y in np.linspace(0.05, top - 0.02, 7)] + [(0, top + 0.004, 0)], [0.0048] * 9, 14, caps=False)
umbrella.mesh(spots, tris, steel, metal, 'cabo', thin=0.0048)
spots, tris = tube([(0, top - 0.262, 0), (0, top - 0.258, 0), (0, top - 0.228, 0), (0, top - 0.224, 0)], [0.0055, 0.0100, 0.0100, 0.0055], 16)
umbrella.mesh(spots, tris, under, metal, 'cabo', 50)
spots, tris = tube([(0, top - 0.006, 0), (0, top + 0.004, 0), (0, top + 0.008, 0), (0, top + 0.012, 0), (0, top + 0.052, 0), (0, top + 0.060, 0)], [0.024, 0.020, 0.010, 0.0062, 0.0042, 0.0012], 16)
umbrella.mesh(spots, tris, under, silk, 'cabo', 50, 0.0042)
hook = [vec(0, 0.072, 0), vec(0, 0.02, 0), vec(0, -0.05, 0), vec(0, -0.095, 0)]
for a in np.linspace(0, 195, 12)[1:]:
    t = math.radians(a)
    hook.append(vec(0, -0.095 - 0.034 * math.sin(t), 0.034 - 0.034 * math.cos(t)))
line = path3(hook, 44)
spots, tris = tube(line, [0.0112] * 41 + [0.0108, 0.0095, 0.006], 18, (1, 0, 0))
umbrella.mesh(spots, tris, wood, shine, 'cabo', 60)
spots, tris = tube([(0, 0.066, 0), (0, 0.068, 0), (0, 0.078, 0), (0, 0.080, 0)], [0.0112, 0.0124, 0.0122, 0.0052], 18)
umbrella.mesh(spots, tris, steel, metal, 'cabo', 50)

axis = lean
side = unit(np.cross(axis, (0, 0, 1)))
rest = np.stack([side, axis, np.cross(side, axis)], axis=1)
if rest[0, 0] < 0: rest = np.stack([-side, axis, np.cross(-side, axis)], axis=1)
open_pose = Body()
open_pose.points, open_pose.normals, open_pose.faces = umbrella.points @ rest.T + grip, umbrella.normals @ rest.T, umbrella.faces
open_pose.colors, open_pose.looks = umbrella.colors, umbrella.looks

print('MODELADO', len(body.points), len(umbrella.points), round(time.time() - started, 1), 's')
for item in (body, umbrella):
    a, b, c = item.points[item.faces[:, 0]], item.points[item.faces[:, 1]], item.points[item.faces[:, 2]]
    wrong = np.sum(np.cross(b - a, c - a) * (item.normals[item.faces].sum(axis=1)), axis=1) < 0
    print('INVERTIDOS', int(wrong.sum()), 'de', len(wrong))
    item.faces[wrong] = item.faces[wrong][:, ::-1]
open_pose.faces = umbrella.faces
zero = np.zeros(3)
rays = 24 if quick else 80
bake(body, [(body, zero), (open_pose, zero)], rays, lift=np.where(body.looks[:, 0] == wool[0], 0.0105, np.where(body.looks[:, 0] == face[0], 0.0025, 0.004)))
bake(open_pose, [(open_pose, zero), (body, zero)], rays, lift=np.full(len(open_pose.points), 0.004))
smooth_shade(body, 1 if not quick else 2)
calm = body.shade.copy()
smooth_shade(body, 5)
body.shade = np.where(body.looks[:, 0] == face[0], body.shade * rosto.veil(body.points, look), calm)
smooth_shade(open_pose, 1)
umbrella.shade = open_pose.shade
print('SOMBREADO', round(time.time() - started, 1), 's')

write('VULTO/figura' + mark, bones, {'corpo': body}, {'mao': grip, 'haste': grip + lean, 'olhos': vec(0, 1.7845, 0.078)})
write('VULTO/guarda_chuva', {'cabo': ('', (0, 0, 0))}, {'pano': umbrella}, {'copa': vec(0, top, 0), 'borda': vec(radius, top - depth, 0)})

if 'fotos' in sys.argv:
    folder = os.path.join(root, 'shots', '')
    show(body, zero, 'corpo')
    show(open_pose, zero, 'guarda')
    wanted = sys.argv[sys.argv.index('fotos') + 1].split(',') if len(sys.argv) > sys.argv.index('fotos') + 1 else ['frente', 'lado', 'costas', 'rosto', 'meio', 'maos']
    shots = {
        'frente': ((0.6, 1.5, 5.6), (0.05, 1.12, 0), 70, (620, 1000)),
        'lado': ((5.6, 1.5, 0.4), (0, 1.12, 0.05), 70, (620, 1000)),
        'costas': ((-1.6, 1.6, -5.4), (0, 1.12, 0), 70, (620, 1000)),
        'rosto': ((0.0, 1.76, 1.25), (0, 1.76, 0), 95, (900, 900)),
        'perfil': ((-1.05, 1.76, 0.65), (0, 1.76, 0.02), 95, (900, 900)),
        'meio': ((0.25, 1.45, 2.0), (0.03, 1.40, 0.05), 70, (900, 900)),
        'mao': ((0.75, 1.45, 0.95), (0.18, 1.33, 0.2), 80, (900, 700)),
        'solta': ((-1.0, 0.95, 0.6), (-0.22, 0.82, 0.02), 85, (900, 700)),
        'pes': ((0.7, 0.45, 1.5), (0.0, 0.12, 0.05), 70, (900, 600)),
        'bolso': ((0.35, 1.05, 0.75), (0.09, 1.0, 0.1), 90, (900, 700)),
        'gola': ((0.12, 1.62, 0.85), (0.0, 1.52, 0.05), 95, (900, 700)),
        'ombro': ((-0.75, 1.80, 0.55), (-0.08, 1.56, 0.0), 95, (1000, 900)),
        'ombro2': ((0.35, 1.95, -0.85), (0.0, 1.57, 0.0), 95, (1000, 900)),
        'baixo': ((0.3, 0.2, 2.6), (0.05, 1.7, 0), 60, (900, 900)),
        'cima': ((0.8, 3.4, 2.4), (0.05, 1.7, 0), 60, (900, 900)),
    }
    for name in wanted:
        eye_at, target, lens, size = shots[name]
        snap(folder + 'b_' + name + '.png', eye_at, target, lens, size, power=4.0, ambient=1.0)
print('FIM', round(time.time() - started, 1), 's')
