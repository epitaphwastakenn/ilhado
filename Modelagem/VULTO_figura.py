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
    low = (1 - smoothstep(0.87, 1.05, points[:, 1])) * (0.62 + 0.30 * smoothstep(-0.04, 0.05, points[:, 2]))
    side = smoothstep(-0.07, 0.07, points[:, 0])
    for name, share in (('coxaE', 1 - side), ('coxaD', side)):
        out[name] = low * share
    out['quadril'] = out['quadril'] - low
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


def ripple(turn): return np.abs(np.sin(turn)) ** 0.8 - 0.6


def bump(x, middle, wide): return np.exp(-((x - middle) / wide) ** 2)


def spread(seams, count, gap):
    base = np.linspace(-math.pi, math.pi, count, endpoint=False)
    for seam in seams: base = base[np.abs((base - seam + math.pi) % math.tau - math.pi) > gap * 2.2]
    extra = [seam + k * gap for seam in seams for k in (-1.6, -0.6, 0.0, 0.6, 1.6)]
    return np.sort(np.concatenate([base, extra]))


def seam_line(turn, seam, gap): return np.exp(-(((turn - seam + math.pi) % math.tau - math.pi) / (gap * 0.75)) ** 2)


def jacket_ring(y, turns, grow=0.0):
    if np.isscalar(turns): turns = np.arange(turns) * math.tau / turns
    a, front, back, power = curve(frame, y)[0]
    x, z = np.sin(turns), np.cos(turns)
    k = (np.abs(x) ** power + np.abs(z) ** power) ** (-1 / power)
    depth = np.where(z > 0, front, back)
    return np.column_stack([x * k * (a + grow), np.full(len(turns), y), z * k * (depth + grow) - 0.006])


darts, flanks, nape_seam, gap = (-0.62, 0.62), (-1.92, 1.92), math.pi, 0.011


def jacket_shape(rows, turns, grow=0.0, worn=True):
    if np.isscalar(turns): turns = np.arange(turns) * math.tau / turns
    heights = np.concatenate([np.linspace(0.842, 1.50, rows, endpoint=False), np.linspace(1.50, 1.612, max(8, rows // 4))])
    points = np.concatenate([jacket_ring(y, turns, grow) for y in heights])
    turn = np.tile(turns, len(heights))
    x, y, z = points[:, 0].copy(), points[:, 1].copy(), points[:, 2].copy()
    behind, ahead = smoothstep(0.02, -0.05, z), smoothstep(-0.02, 0.05, z)
    spine = np.exp(-(x / 0.026) ** 2) * behind * smoothstep(1.02, 1.2, y) * (1 - smoothstep(1.45, 1.56, y))
    points[:, 2] += spine * 0.007
    blades = np.exp(-((np.abs(x) - 0.085) / 0.05) ** 2 - ((y - 1.42) / 0.07) ** 2) * behind
    points[:, 2] -= blades * 0.008
    chest = np.exp(-((np.abs(x) - 0.08) / 0.055) ** 2 - ((y - 1.385) / 0.075) ** 2) * ahead
    points[:, 2] += chest * 0.008
    faces = grid_faces(len(heights), len(turns), True)
    if not worn: return points, faces
    odd = rosto.cloud(np.column_stack([x * 9, y * 7, z * 9]), 3) - 0.5
    fine = rosto.cloud(np.column_stack([x * 24, y * 15, z * 24]), 5) - 0.5
    out = 0.0045 * odd + 0.0016 * fine
    far = np.hypot(x * 0.9, y - 1.108)
    pull = np.arctan2(y - 1.108, np.abs(x) + 0.004)
    out += 0.0042 * ripple(pull * 4.4 + odd * 2.2 + np.sign(x) * 0.4) * bump(far, 0.085, 0.060) * ahead * smoothstep(0.012, 0.045, far)
    loins = bump(y, 1.165, 0.075) * smoothstep(0.35, 0.95, np.abs(x) / 0.155)
    out += 0.0046 * ripple((y - 1.165 + np.abs(x) * 0.30 * np.sign(z + 0.01)) / 0.030 * math.pi / 2 + odd * 3.0 + (x > 0) * 0.9) * loins
    small = bump(y, 1.155, 0.055) * behind * smoothstep(0.02, 0.07, np.abs(x)) * (1 - smoothstep(0.09, 0.14, np.abs(x)))
    out += 0.0034 * ripple((y - 1.155 - np.abs(x) * 0.35) / 0.034 * math.pi / 2 + odd * 2.6 + (x > 0) * 1.3) * small
    pit = np.hypot(np.abs(x) - 0.168, (y - 1.425) * 0.8)
    ray = np.arctan2(1.43 - y, 0.185 - np.abs(x))
    out += 0.0044 * ripple(ray * 5.2 + odd * 2.4 + (z > 0) * 0.8 + (x > 0) * 0.5) * bump(pit, 0.075, 0.045) * smoothstep(1.50, 1.42, y)
    hang = smoothstep(1.04, 0.90, y)
    out += hang * 0.0045 * np.sin(turn * 5 + 0.8 + odd * 2) * (np.abs(z) < 0.2) * smoothstep(0.25, 0.6, np.abs(turn))
    seams = sum(seam_line(turn, d, gap) for d in darts) * smoothstep(1.385, 1.36, y) * smoothstep(0.99, 1.02, y)
    seams = seams + sum(seam_line(turn, f, gap) for f in flanks) * smoothstep(1.46, 1.40, y)
    seams = seams + np.maximum(seam_line(turn, math.pi, gap), seam_line(turn, -math.pi, gap)) * smoothstep(1.60, 1.57, y)
    out -= 0.0010 * seams
    vent = smoothstep(1.035, 1.015, y) * behind
    out += vent * 0.0040 * smoothstep(0.0, 0.004, x) * smoothstep(0.075, 0.02, x)
    normal = shaded(points, faces)[2]
    if np.sum(normal * (points - vec(0, 1.2, 0)) * vec(1, 0, 1)) < 0: normal = -normal
    calm = 1 - smoothstep(1.50, 1.57, y) * 0.75
    points += normal * (out * calm)[:, None] * vec(1, 0.4, 1)
    return points, faces


weave = spread([*darts, *flanks, -math.pi], 150, gap)


def sleeve_shape(points3, back, rows=132, count=60):
    a, b, c = points3
    hand = 1 if a[0] > 0 else -1
    path = [a + vec(-0.052 * hand, 0.000, 0), a + vec(-0.026 * hand, 0.003, 0), a + vec(-0.006 * hand, -0.007, 0), a + (b - a) * 0.10, a + (b - a) * 0.3, a + (b - a) * 0.6]
    bent = unit(b - a) @ unit(c - b) < 0.8
    reach = 0.092 if bent else 0.10
    path += [b - unit(b - a) * reach, b + back * (-0.024 if bent else 0.004), b + unit(c - b) * reach]
    path += [b + (c - b) * 0.6, b + (c - b) * 0.82, c - unit(c - b) * 0.012]
    line = path3(np.array(path), rows)
    along = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(line, axis=0), axis=1))])
    whole = along[-1]
    share = along / whole
    sizes = curve([(0, 0.030, 0.040), (0.035, 0.0390, 0.0530), (0.075, 0.0470, 0.0640), (0.12, 0.0525, 0.0690), (0.21, 0.0540, 0.0695), (0.36, 0.0500, 0.0615), (0.55, 0.0465, 0.0545), (0.75, 0.0415, 0.0465), (1.0, 0.0350, 0.0395)], share)
    turns = spread([-1.95, 0.75], count, 0.034)
    side, points = None, []
    for i in range(rows):
        t = unit(line[min(rows - 1, i + 1)] - line[max(0, i - 1)])
        side = np.cross((0, 0, 1), t) if side is None else side
        side = unit(side - t * (side @ t))
        top = np.cross(t, side)
        x, y = np.cos(turns), np.sin(turns)
        k = (np.abs(x) ** 2.1 + np.abs(y) ** 2.1) ** (-1 / 2.1)
        points.append(line[i] + np.outer(x * k * sizes[i][0], side) + np.outer(y * k * sizes[i][1], top))
    columns = len(turns)
    points = np.concatenate(points)
    faces = grid_faces(rows, columns, True)
    axis = np.repeat(line, columns, axis=0)
    crook = along[np.argmin(np.linalg.norm(line - b, axis=1))]
    if bent:
        table = points.reshape(rows, columns, 3)
        tight = (bump(along, crook, 0.075) * 0.9)[1:-1, None, None] * smoothstep(-0.6, 0.6, np.sin(turns))[None, :, None]
        for _ in range(8): table[1:-1] += tight * 0.5 * ((table[:-2] + table[2:]) * 0.5 - table[1:-1])
        points = table.reshape(-1, 3)
    normal = shaded(points, faces)[2]
    if np.sum(normal * (points - axis)) < 0: normal, faces = -normal, faces[:, ::-1]
    l, turn = np.repeat(along, columns), np.tile(turns, rows)
    inner, sideways = np.sin(turn), np.cos(turn) * (1 if a[0] > 0 else -1)
    mark = 1.7 if a[0] > 0 else 6.1
    odd = rosto.cloud(np.column_stack([points[:, 0] * 14 + mark, points[:, 1] * 11, points[:, 2] * 14]), 7) - 0.5
    fine = rosto.cloud(np.column_stack([points[:, 0] * 34, points[:, 1] * 26, points[:, 2] * 34]), 8) - 0.5
    out = 0.0036 * odd + 0.0012 * fine
    if bent:
        near = 0.5 + 0.5 * inner
        fan = (l - crook) / (0.021 * (1 + 1.3 * (1 - near)))
        out += (0.0068 * ripple(fan * math.pi / 2 + odd * 2.2 + sideways * 0.5) - 0.002) * bump(l, crook, 0.052 + 0.03 * (1 - near)) * smoothstep(-0.75, 0.35, inner)
        out += 0.0040 * ripple((l - crook + 0.045 * sideways) / 0.036 * math.pi / 2 + odd * 3 + 0.7) * bump(l, crook + 0.115, 0.050) * smoothstep(-0.3, 0.7, -inner * 0.4 + 0.5)
        out += 0.0046 * ripple((l - crook - 0.060 * inner) / 0.042 * math.pi / 2 + odd * 3) * bump(l, crook - 0.125, 0.060)
    else:
        out += 0.0050 * ripple((l - crook + 0.034 * sideways) / 0.030 * math.pi / 2 + odd * 3.2) * bump(l, crook + 0.005, 0.060) * smoothstep(-0.55, 0.5, inner)
        out += 0.0040 * ripple((l - crook - 0.050 * sideways) / 0.046 * math.pi / 2 + odd * 3.4 + 1.0) * bump(l, crook + 0.13, 0.075)
        out += 0.0040 * ripple((l - crook + 0.060 * inner) / 0.050 * math.pi / 2 + odd * 3.4 + 0.4) * bump(l, crook - 0.120, 0.070)
    out += 0.0034 * ripple((l - whole + 0.022 * inner + 0.012 * sideways) / 0.024 * math.pi / 2 + odd * 2.4) * bump(l, whole - 0.060, 0.032)
    out += 0.0030 * ripple(turn * 2.5 + l * 16 + odd * 2) * bump(l, 0.165, 0.060)
    out -= 0.0014 * (seam_line(turn, -1.95, 0.034) + seam_line(turn, 0.75, 0.034) * 0.6)
    pace = np.linalg.norm(np.diff(points.reshape(rows, columns, 3), axis=0), axis=2)
    pace = np.concatenate([pace, pace[-1:]]).ravel() / (whole / rows)
    calm = smoothstep(0.15, 0.75, pace) * smoothstep(0.06, 0.13, l) * (1 - smoothstep(whole - 0.022, whole - 0.004, l))
    return points, faces, normal, out * calm, line, columns


right, left = (shoulder, elbow, wrist), tuple(flip(p) for p in free)
sleeves = [sleeve_shape(right, unit(elbow - (shoulder + wrist) / 2)), sleeve_shape(left, vec(0, 0, -1))]
coat, coat_faces = jacket_shape(112, weave)


def arm_skin(points3, upper, fore, hand, soft=0.055):
    a, b, c = points3

    def skin_of(points):
        way = unit(unit(b - a) + unit(c - b))
        bend = smoothstep(-soft, soft, (points - b) @ way)
        top = 1 - smoothstep(-0.03, 0.10, (points - a) @ unit(b - a))
        return {'peito': top * 0.55, upper: (1 - bend) * (1 - top * 0.55), fore: bend * (1 - top * 0.55)}
    return skin_of


def signed(tree, p):
    near, normal, _, away = tree.find_nearest(p)
    return away if (p - near) @ normal > 0 else -away, normal


def merged(points, normals, own, others, start=0.001, reach=0.050):
    points = points.copy()
    for i in np.where(points[:, 1] > 1.42)[0]:
        first = min(signed(t, Vector(points[i]))[0] for t in others)
        share = smoothstep(-0.042, -0.026, first) * smoothstep(1.42, 1.50, points[i, 1])
        if first > reach or share <= 0: continue
        p = Vector(points[i])
        for _ in range(4):
            mine, n = signed(own, p)
            other, m = min((signed(t, p) for t in others), key=lambda r: r[0])
            h = max(reach - abs(mine - other), 0.0) / reach
            field = min(mine, other) - h * h * reach * 0.25
            blend = 0.5 + 0.5 * max(-1.0, min(1.0, (other - mine) / reach))
            p = p - (n * blend + m * (1 - blend)).normalized() * field
        p = p - n * (0.0011 * smoothstep(start, start - 0.005, first))
        points[i] = points[i] * (1 - share) + np.array(p) * share
    return points


def oriented(points, faces, normals):
    flat = np.cross(points[faces[:, 1]] - points[faces[:, 0]], points[faces[:, 2]] - points[faces[:, 0]])
    return faces if np.sum(flat * normals[faces].sum(axis=1)) > 0 else faces[:, ::-1]


coat_normals = shaded(coat, coat_faces)[2]
if np.sum(coat_normals * (coat - vec(0, 1.2, 0)) * vec(1, 0, 1)) < 0: coat_normals = -coat_normals
coat_tree = BVHTree.FromPolygons(coat.tolist(), oriented(coat, coat_faces, coat_normals).tolist())
sleeve_trees = [BVHTree.FromPolygons(s[0].tolist(), oriented(s[0], s[1], s[2]).tolist()) for s in sleeves]
coat = merged(coat, coat_normals, coat_tree, sleeve_trees)
sewn = []
for (points, faces, normal, out, line, columns), own in zip(sleeves, sleeve_trees):
    calm = 1 - 0.8 * smoothstep(1.44, 1.52, points[:, 1])
    points = merged(points, normal, own, [coat_tree], -0.005) + normal * (out * calm)[:, None]
    sewn.append((points, faces, line, columns))

solid, solid_faces = coat, coat_faces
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

points, faces = coat, coat_faces
grown = opening * np.array([1.12, 1.0])


def carved(points, faces):
    field = edge_distance(grown, points[:, :2]) * np.where(inside(grown, points[:, :2]), 1, -1)
    field = np.where(points[:, 2] > 0.0, field, -1.0)
    points, faces, side = stained(points, faces, np.array(['fica'] * len(faces), dtype=object), field, 'sai')
    middle = points[faces].mean(axis=1)
    return points, faces[(side == 'fica') & ((middle[:, 1] < 1.590) | (np.hypot(middle[:, 0], middle[:, 2] + 0.012) > 0.080))]


points, faces = carved(points, faces)


def coat_skin(points):
    out = torso_skin(points)
    for tree_of, joints, names in ((sleeve_trees[0], right, ('bracoD', 'antebracoD', 'maoD')), (sleeve_trees[1], left, ('bracoE', 'antebracoE', 'maoE'))):
        away = np.array([signed(tree_of, Vector(p))[0] if p[1] > 1.33 else 1.0 for p in points])
        share = smoothstep(0.034, 0.004, away) * smoothstep(1.34, 1.45, points[:, 1])
        arm = arm_skin(joints, *names)(points)
        out = {name: out.get(name, 0) * (1 - share) + arm.get(name, 0) * share for name in set(out) | set(arm)}
    return out


body.mesh(points, faces, suit, wool, coat_skin)
inner, inner_faces = carved(*jacket_shape(40, 72, -0.012, False))
body.mesh(inner, inner_faces[:, ::-1], lining, matte, torso_skin)

ring = np.array(jacket_ring(0.858, 60, -0.004))
floor = np.concatenate([ring, [ring.mean(axis=0)]])
body.mesh(floor, np.array([(60, s, (s + 1) % 60) for s in range(60)]), lining, matte, torso_skin)

def shirt_lift(p):
    x, y = p[:, 0], p[:, 1]
    odd = rosto.cloud(np.column_stack([x * 30, y * 11, x * 0]), 41) - 0.5
    return -0.0100 + 0.0022 * ripple(np.abs(x) / 0.020 * math.pi / 2 + y * 26 * np.sign(x) + odd * 3) * smoothstep(1.555, 1.50, y) + 0.0016 * odd


shirt_zone = rounded([(0.0, 1.105, 0.0), (0.066, 1.500, 0.0), (0.050, 1.548, 0.0), (0.0, 1.562, 0.0), (-0.050, 1.548, 0.0), (-0.066, 1.500, 0.0)], 0.010)
points, faces, normals = patch(shirt_zone, front, shirt_lift, cloth_normal, 0.006, 0.001)
body.mesh(points, faces, shirt, matte, 'peito', 50)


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


fold = both_ways([(0, 1.632, -0.0835), (0.046, 1.628, -0.0675), (0.0715, 1.616, -0.020), (0.0715, 1.594, 0.034), (0.0655, 1.556, 0.080), (0.0585, 1.503, 0.1130)])
fall = both_ways(on_front([(0, 1.586, -0.108), (0.062, 1.589, -0.093), (0.1015, 1.600, -0.022), (0.1045, 1.580, 0.044), (0.108, 1.520, None), (0.103, 1.4850, None)], 0.0045))
stand = both_ways([(0, 1.590, -0.078), (0.041, 1.586, -0.061), (0.067, 1.573, -0.018), (0.0665, 1.550, 0.032), (0.0605, 1.520, 0.070), (0.0545, 1.484, 0.099)])
points, faces = strip(fold, fall, stand, 0.0035, 140)
points = pushed(points, 11, 2, 0.0072, 0.0060, 1.0)
table = points.reshape(-1, 11, 3)
for _ in range(12): table[2:-2, 3:] = table[2:-2, 3:] * 0.5 + (table[1:-3, 3:] + table[3:-1, 3:]) * 0.25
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
points, faces = strip(fold, fall, stand, 0.0020, 120)
share = smoothstep(1.545, 1.600, points[:, 1])[:, None]
points = points * share + pushed(points, 11, 2, -0.0030, -0.0040) * (1 - share)
body.mesh(points, faces, shirt, matte, 'peito', 48)


def shirt_front(spots): return front(spots) - 0.009


def tie_lift(p):
    x, y = p[:, 0], p[:, 1]
    wide = 0.0125 + (1.555 - y) * 0.036
    dimple = np.exp(-(x / 0.0062) ** 2) * smoothstep(1.450, 1.545, y) * 0.0040
    folds = 0.0
    return 0.0085 - 0.0036 * (np.abs(x) / wide) ** 2.4 + 0.012 * smoothstep(1.49, 1.555, y) - dimple + folds + 0.0010 * np.sin(y * 31 + 0.7)


blade = rounded([(-0.0100, 1.560, 0.0), (0.0100, 1.560, 0.0), (0.0175, 1.500, 0.05), (0.0290, 1.12, 0.0), (-0.0290, 1.12, 0.0), (-0.0175, 1.500, 0.05)], 0.004)
points, faces, normals = patch(blade, shirt_front, tie_lift, cloth_normal, 0.0030, 0.006)
body.mesh(points, faces, tie, silk, 'peito', 50)


class Knot:
    voxel = 0.0011

    def value(self, p):
        q = p - vec(0, 1.5665, 0.0845)
        c, d = math.cos(0.30), math.sin(0.30)
        x, y, z = q[..., 0], q[..., 1] * c - q[..., 2] * d, q[..., 1] * d + q[..., 2] * c
        t = np.clip((y + 0.0165) / 0.033, 0, 1)
        half = 0.0098 + 0.0082 * t ** 1.25 - 0.0012 * np.sin(t * math.pi)
        wrap = x * 0.42 + (y - 0.004)
        thick = 0.0082 + 0.0010 * np.sin(t * math.pi) + 0.0011 * np.tanh((wrap - 0.0045) / 0.0009) - 0.0009 * np.exp(-((wrap + 0.0075 - x * 0.2) / 0.0016) ** 2)
        thick = thick - 0.0022 * np.exp(-(x / 0.0032) ** 2) * smoothstep(0.35, 0.0, t)
        side = (np.abs(x / half) ** 2.6 + np.abs(z / thick) ** 2.6) ** (1 / 2.6) - 1
        return np.maximum(side * 0.0075, np.abs(y) - 0.0165 + 0.004 * np.abs(x / half) ** 3)

    def gradient(self, p, h=0.0008): return Clay.gradient(self, p, h)

    def bounds(self): return vec(-0.024, 1.542, 0.066), vec(0.024, 1.592, 0.106)


points, faces, normals = clay_mesh(Knot(), 2600)
body.add(points, faces, normals, tie, silk, 'peito')

panel = rounded([(-0.013, 1.140, 0.0), (0.105, 1.140, 0.0), (0.105, 0.846, 0.0), (-0.011, 0.846, 0.075)], 0.008)
points, faces, normals = patch(panel, front, lambda p: 0.0065 * (1 - smoothstep(0.030, 0.1, p[:, 0])) - 0.0020 - 0.0090 * smoothstep(1.075, 1.135, p[:, 1]) * smoothstep(0.012, 0.034, p[:, 0]), cloth_normal, 0.010, 0.006)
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


def sleeve_end(points, faces, line, count, way):
    last = points[-count:]
    lip_ring = last * 0.93 + last.mean(axis=0) * 0.07 - way * 0.004
    deep = last * 0.90 + last.mean(axis=0) * 0.10 - way * 0.05
    total = len(points)
    points = np.concatenate([points, lip_ring, deep])
    first = np.concatenate([np.arange(total - count, total), np.arange(total, total + count * 2)])
    extra = first[grid_faces(3, count, True)]
    extra = extra if (grid_faces(2, count, True)[0] == faces[0]).all() else extra[:, ::-1]
    faces = np.concatenate([faces, extra])
    crown = len(points)
    points = np.concatenate([points, [line[0] + vec(0, 0.003, 0)]])
    lid = np.array([(crown, s, (s + 1) % count) for s in range(count)])
    n = np.cross(points[lid[0, 1]] - points[crown], points[lid[0, 2]] - points[crown])
    return points, np.concatenate([faces, lid if n[1] > 0 else lid[:, ::-1]])


for joints, names, (points, faces, line, columns) in ((right, ('bracoD', 'antebracoD', 'maoD'), sewn[0]), (left, ('bracoE', 'antebracoE', 'maoE'), sewn[1])):
    points, faces = sleeve_end(points, faces, line, columns, unit(joints[2] - joints[1]))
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
    (0.790, 0.0, 0.0750, 0.0850, 0.0),
    (0.850, 0.0, 0.0690, 0.0770, 0.0),
    (0.900, 0.0, 0.0620, 0.0700, 0.0),
    (0.960, 0.0, 0.0560, 0.0640, 0.0),
]


def trouser(side):
    turns = spread([0.0, -math.pi, 1.571, -1.571], 56, 0.030)
    sides = len(turns)
    heights = np.concatenate([np.linspace(0.036, 0.20, 28, endpoint=False), np.linspace(0.20, 0.955, 84)])
    points = []
    for y in heights:
        _, rx, rz, _ = curve(leg_rings, max(y, 0.092))[0]
        cx = 0.095 - 0.004 * smoothstep(0.1, 0.9, y) - 0.006 * smoothstep(0.8, 1.0, y)
        cz = 0.010 * math.exp(-((y - 0.5) / 0.22) ** 2) - 0.008 * smoothstep(0.75, 1.0, y) - 0.004 * (1 - smoothstep(0.1, 0.4, y))
        break_line = 0.0045 * math.exp(-((y - 0.115) / 0.022) ** 2)
        for t in turns:
            x, z = math.sin(t), math.cos(t)
            k = (abs(x) ** 2.15 + abs(z) ** 2.15) ** (-1 / 2.15)
            crease = math.exp(-(x / 0.16) ** 2) * (0.0065 if z > 0 else 0.0050) * (1 - smoothstep(0.86, 0.98, y))
            drop = -0.012 * (0.5 - 0.5 * z) * (1 - smoothstep(0.036, 0.13, y)) + 0.016 * max(0.0, z) ** 2 * (1 - smoothstep(0.036, 0.10, y))
            points.append((side * (cx + x * k * rx), y + drop, cz + z * k * rz + math.copysign(crease, z) - break_line * max(0.0, z)))
    points = np.array(points)
    faces = grid_faces(len(heights), sides, True)
    faces = faces[:, ::-1] if side < 0 else faces
    turn, y = np.tile(turns, len(heights)), points[:, 1]
    ahead, outer = np.cos(turn), np.sin(turn)
    odd = rosto.cloud(points * vec(13, 8, 13) + side * 3.1, 13) - 0.5
    fine = rosto.cloud(points * vec(30, 18, 30), 14) - 0.5
    out = 0.0040 * odd + 0.0012 * fine
    out += 0.0050 * ripple((y - 0.115 + 0.020 * outer * side - 0.012 * ahead) / 0.025 * math.pi / 2 + odd * 2.2) * bump(y, 0.108, 0.036) * smoothstep(-0.9, 0.4, ahead)
    out += 0.0036 * ripple((y - 0.21 + 0.035 * outer) / 0.045 * math.pi / 2 + odd * 3) * bump(y, 0.215, 0.050) * smoothstep(0.4, -0.6, ahead)
    out += 0.0044 * ripple((y - 0.53 - 0.030 * outer * side) / 0.040 * math.pi / 2 + odd * 3) * bump(y, 0.525, 0.060) * smoothstep(0.35, -0.6, ahead)
    out += 0.0026 * ripple((y - 0.60 + 0.060 * outer) / 0.055 * math.pi / 2 + odd * 3 + 1) * bump(y, 0.60, 0.070) * smoothstep(-0.2, 0.7, ahead)
    out += 0.0040 * ripple((y - 0.82 + 0.10 * outer * side) / 0.050 * math.pi / 2 + odd * 2.6) * bump(y, 0.80, 0.055) * smoothstep(0.5, -0.5, outer * side)
    out -= 0.0004 * (seam_line(turn, 1.571, 0.030) + seam_line(turn, -1.571, 0.030))
    out *= smoothstep(0.036, 0.060, y) * (1 - 0.55 * seam_line(turn, 0.0, 0.12))
    normal = shaded(points, faces)[2]
    if np.sum(normal * (points - vec(side * 0.094, 0, 0)) * vec(1, 0, 1)) < 0: normal = -normal
    points += normal * out[:, None]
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


if 'semrosto' not in sys.argv: rosto.build(body, look, 11000 if quick else 17000)

umbrella = Body()
top, radius, depth, ribs = 0.762, 0.575, 0.205, 8
bow = math.radians(62)


def rib_point(k, r):
    a = (k + 0.5) * math.tau / ribs
    y = -depth * (1 - np.cos(r * bow)) / (1 - math.cos(bow))
    reach = radius * np.sin(r * bow) / math.sin(bow)
    return np.array([math.sin(a) * reach, y, math.cos(a) * reach])


canopyColumns = 11


def gore(k, drop, rows=14, columns=canopyColumns):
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
    edge = np.concatenate([outer[-canopyColumns:], lower[-canopyColumns:]])
    band = grid_faces(2, canopyColumns, False)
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
rays = 20 if 'semrosto' in sys.argv else 24 if quick else 56
bake(body, [(body, zero), (open_pose, zero)], np.where(body.looks[:, 0] == 0.58, min(rays, 14), rays), lift=np.where(body.looks[:, 0] == wool[0], 0.0105, np.where(body.looks[:, 0] == face[0], 0.0025, 0.004)))
bake(open_pose, [(open_pose, zero), (body, zero)], rays, lift=np.full(len(open_pose.points), 0.004))
smooth_shade(body, 1 if not quick else 2)
calm = body.shade.copy()
smooth_shade(body, 5)
body.shade = np.where(body.looks[:, 0] == face[0], body.shade * rosto.veil(body.points, look), calm)
smooth_shade(open_pose, 1)
umbrella.shade = open_pose.shade
print('SOMBREADO', round(time.time() - started, 1), 's')

figure_marks = {'mao': grip, 'haste': grip + lean, 'olhos': vec(0, 1.7845, 0.078)}
if 'semrosto' in sys.argv: write = lambda *a: None
else:
    import pickle
    with open(os.path.join(root, 'shots', 'alto.pkl'), 'wb') as store: pickle.dump((body, bones, figure_marks), store)
if 'pesado' in sys.argv: write('VULTO/figura_b', bones, {'corpo': body}, figure_marks)
write('VULTO/guarda_chuva', {'cabo': ('', (0, 0, 0))}, {'pano': umbrella}, {'copa': vec(0, top, 0), 'borda': vec(radius, top - depth, 0)})

if 'cinza' in sys.argv:
    for item in (body, open_pose): item.colors = np.where((item.colors[:, 1] < 0.03)[:, None], 0.30, item.colors)
if 'fotos' in sys.argv:
    folder = os.path.join(root, 'shots', '')
    show(body, zero, 'corpo')
    if 'semguarda' not in sys.argv: show(open_pose, zero, 'guarda')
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
        'tronco': ((0.9, 1.45, 2.2), (0.0, 1.25, 0.05), 80, (900, 1100)),
        'atras': ((-0.7, 1.45, -2.2), (0.0, 1.25, 0.0), 80, (900, 1100)),
        'braco': ((1.3, 1.35, 0.9), (0.2, 1.30, 0.08), 85, (900, 1100)),
        'calca': ((0.8, 0.6, 2.2), (0.0, 0.45, 0.0), 75, (900, 1100)),
        'cotovelo': ((1.1, 1.25, -0.5), (0.24, 1.20, 0.02), 95, (900, 900)),
        'gola2': ((0.55, 1.72, 0.75), (0.02, 1.52, 0.05), 90, (900, 900)),
        'baixo': ((0.3, 0.2, 2.6), (0.05, 1.7, 0), 60, (900, 900)),
        'cima': ((0.8, 3.4, 2.4), (0.05, 1.7, 0), 60, (900, 900)),
    }
    for name in wanted:
        eye_at, target, lens, size = shots[name]
        snap(folder + 'b_' + name + '.png', eye_at, target, lens, size, power=4.0, ambient=1.0)
print('FIM', round(time.time() - started, 1), 's')
