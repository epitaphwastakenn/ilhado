from BICHOS_gente import *


def stuck(bone, center):
    if isinstance(bone, str): return bone
    fixed = {k: float(np.asarray(v)[0]) for k, v in bone(np.asarray([center], float)).items()}
    return lambda q: {k: np.full(len(q), v) for k, v in fixed.items()}


class Pile(Pile):
    def block(self, center, size, color, bone, *more, **named): return super().block(center, size, color, stuck(bone, center), *more, **named)

    def sphere(self, center, radii, color, bone, *more, **named): return super().sphere(center, radii, color, stuck(bone, center), *more, **named)

    def tube(self, path, radii, color, bone, *more, **named):
        spots = np.asarray(path, float)
        return super().tube(path, radii, color, stuck(bone, spots.mean(axis=0)) if np.linalg.norm(spots[-1] - spots[0]) < 0.1 and len(spots) < 6 else bone, *more, **named)

    def spike(self, base, tip, radius, color, bone, *more, **named): return super().spike(base, tip, radius, color, stuck(bone, base), *more, **named)


def ringed(p, rows, colors, bone, smoothness=50, closed=True):
    grid = np.asarray(rows, float)
    n, m = grid.shape[:2]
    points = grid.reshape(-1, 3)
    faces, tint = [], []
    for i in range(n - 1):
        for j in range(m if closed else m - 1):
            a, b = i * m + j, i * m + (j + 1) % m
            tone = colors(i, j) if callable(colors) else colors[i]
            for f in ((a, a + m, b + m), (a, b + m, b)):
                q = points[list(f)]
                if np.linalg.norm(np.cross(q[1] - q[0], q[2] - q[0])) > 1e-9: faces.append(f); tint.append(tone)
    points = list(points)
    for row, flip_ in ((0, False), (n - 1, True)):
        ring = grid[row]
        if np.linalg.norm(ring - ring.mean(axis=0), axis=1).max() < 1e-4: continue
        points.append(ring.mean(axis=0))
        tone = tint[0] if row == 0 else tint[-1]
        for j in range(m):
            a, b, c = row * m + j, row * m + (j + 1) % m, len(points) - 1
            faces.append((c, b, a) if flip_ else (c, a, b)); tint.append(tone)
    points, faces = np.array(points), np.array(faces)
    a, b, c = points[faces[:, 0]], points[faces[:, 1]], points[faces[:, 2]]
    if np.sum(np.cross(b - a, c - a) * (a - points.mean(axis=0))) < 0: faces = faces[:, ::-1]
    start = len(p.faces)
    p.raw(points, faces, 'White', bone, smoothness)
    assert len(p.faces) - start == len(tint)
    p.colors[start:] = np.array(tint, dtype=object)
    return p


def wrap(p, angles, ys, lift, color, skin, thickness=0.014, back=None, smoothness=60):
    rows = [[body(a, y, lift(a, y) if callable(lift) else lift) for y in ys] for a in angles][::-1]
    n = len(angles)
    tone = color if isinstance(color, str) else (lambda u, v: color(n - 2 - int(round(u * (n - 2))), int(round(v * max(1, len(ys) - 2)))))
    return p.sheet(rows, tone, skin, thickness, smoothness, back)


def body(a, y, lift): return around(a, min(y, 1.338), lift) + (0, max(0, y - 1.338), 0) if y > 1.338 else around(a, max(y, 0.745), lift) - (0, max(0, 0.745 - y), 0)


def striped(first, last, step, thin):
    out, a = [], first
    while a < last - 1e-6:
        out += [a, min(last, a + step - thin)]
        a += step
    return out + [last]


def sleeve(p, side, y0, y1, grow, color, stripes=0, thickness=0.012, count=7, light='WolfGray'):
    ys = np.linspace(y0, y1, count)
    marks = [k / 16 for k in range(17)]
    if stripes: marks = [v for k in range(stripes) for v in (k / stripes, (k + 0.84) / stripes)] + [1.0]
    rows = []
    for t in marks:
        a = math.tau * t * side
        row = []
        for k, y in enumerate(ys):
            c, w, d = arm_at(y)
            g = grow(k / (count - 1)) if callable(grow) else grow
            row.append((side * (c[0] + math.sin(a) * side * (w + g)), y, c[2] + math.cos(a) * (d + g)))
        rows.append(row)
    flipped = side > 0
    rows = rows[::-1] if flipped else rows
    n = len(rows)

    def tone(u, v):
        i = int(round(u * (n - 2)))
        i = n - 2 - i if flipped else i
        return light if stripes and i % 2 else color

    return p.sheet(rows, tone, arm_skin, thickness, 60)


def lapel(p, side, top, low, wide, peak, color, lift=0.044, edge=None, steps=8):
    rows = []
    for i in range(steps + 1):
        t = i / steps
        y = top[1] + (low[1] - top[1]) * t
        a = top[0] + (low[0] - top[0]) * t
        w = wide * (0.55 + 0.45 * math.sin(math.pi * min(1, t * 1.25 + 0.12))) if t < 0.32 else peak * (1 - (t - 0.32) / 0.68) ** 0.8 + 1.2
        rows.append([body(side * (a + w * k), y + (0.03 if 0.3 < t < 0.45 else 0) * k, lift + 0.006 * math.sin(math.pi * k)) for k in (0, 0.45, 0.88, 1)])
    return p.sheet(rows if side > 0 else rows[::-1], (lambda u, v: edge if edge and v > 0.9 else color), lambda q: torso_skin(q, 0.2), 0.012, 60)


def strap(p, points, half, color, skin, thickness=0.011):
    pts = [np.asarray(q[0], float) for q in points]
    rows = []
    for i, (q, n) in enumerate(points):
        t = unit(pts[min(len(pts) - 1, i + 1)] - pts[max(0, i - 1)])
        w = np.cross(unit(np.asarray(n, float)), t) * half
        rows.append([q - w, q + w])
    return p.sheet(rows, color, skin, thickness, 60)


def collar(p, tone, lift=0.03, y=1.375, r=0.02, start=42):
    ring = [body(a, y, lift) * (0.9, 1, 0.9) + (0, 0, 0) for a in np.linspace(start, 360 - start, 19)]
    p.tube(ring, [(r, r * 1.5)] * 19, tone, lambda q: torso_skin(q, 0.1), 7, 80)


def shoulder(p, side, tone, grow=0.0, light=None):
    path = [body(side * 62, 1.352, -0.015 + grow * 0.3) * (1, 1, 0) , np.array((side * 0.2, 1.335, 0.0)), np.array((side * 0.262, 1.3, 0.0)), np.array((side * 0.305, 1.25, 0.0)), np.array((side * 0.316, 1.19, 0.0))]
    sizes = [(0.054, 0.108), (0.07, 0.126), (0.084, 0.122), (0.096, 0.112), (0.094, 0.104)]
    p.tube(path, [(a + grow, b + grow) for a, b in sizes], tone, arm_skin_soft, 14, 80, up=(0, 0, 1))


def arm_skin_soft(q):
    q = np.asarray(q, float)
    out = {}
    for side, tag in ((-1, 'L'), (1, 'R')):
        mine = (q[:, 0] * side > 0).astype(float)
        far = smooth(0.17, 0.29, np.abs(q[:, 0]))
        out['Arm' + tag] = mine * far
        out['Torso'] = out.get('Torso', 0) + mine * (1 - far)
    return out


def on(a, y, lift): return body(a, y, lift), outward(a, min(y, 1.33))


def hat_tilt(p, start, roll, pitch, pivot=(0, 1.74, 0)):
    m, c = euler(pitch, 0, roll), np.asarray(pivot, float)
    p.points[start[0]:] = (p.points[start[0]:] - c) @ m.T + c
    p.normals[start[1]:] = p.normals[start[1]:] @ m.T


def profile_ring(a, lift, y): return around(a, 1.69, lift, True) * (1, 0, 1) + (0, y, 0)


def fedora(p, felt, ribbon, y=1.728, roll=-5, pitch=-3, sides=36):
    start = (len(p.points), len(p.faces))
    shape = [(-0.02, 0.0, 0), (0.1, -0.006, 1), (0.117, 0.0, 1), (0.11, 0.011, 1), (0.03, 0.013, 0.3), (0.024, 0.016, 0), (0.023, 0.068, 0), (0.014, 0.072, 0), (0.0, 0.15, 0), (-0.024, 0.212, 0), (-0.055, 0.232, 0), (-0.115, 0.206, 0), (-0.17, 0.196, 0)]
    rows = []
    for k, (lift, up, snap) in enumerate(shape):
        row = []
        for j in range(sides):
            a = -180 + 360 * j / sides
            c, s = math.cos(math.radians(a)), abs(math.sin(math.radians(a)))
            bend = snap * (-0.045 * max(0, c) ** 2 + 0.03 * max(0, -c) ** 1.5 + 0.022 * s ** 2)
            pinch = 0.0
            if 8 <= k <= 10: pinch = -0.04 * math.exp(-((abs(a) - 32) / 20) ** 2) * (k - 7) / 2
            dip = -0.022 * max(0, c) if k >= 9 else 0
            row.append(profile_ring(a, lift + pinch, y + up + bend + dip))
        rows.append(row)
    ringed(p, rows, lambda i, j: ribbon if i in (5, 6) else felt, 'Head', 42)
    bow = profile_ring(78, 0.03, y + 0.042)
    p.block(bow, (0.02, 0.05, 0.05), ribbon, 'Head', 0.007, euler(0, 0, 0))
    p.spike(bow + (0.004, 0.0, -0.02), bow + (0.012, 0.13, -0.085), 0.02, 'HullRed', 'Head', 6, (0.0, 0.01, 0.01), 70, steps=3, flat=0.35)
    hat_tilt(p, start, roll, pitch)


def bowler(p, felt, ribbon, y=1.735, sides=32):
    start = (len(p.points), len(p.faces))
    shape = [(-0.02, 0.0, 0), (0.068, -0.004, 1), (0.086, 0.006, 1), (0.086, 0.02, 1), (0.07, 0.018, 1), (0.024, 0.012, 0), (0.022, 0.05, 0), (0.014, 0.053, 0), (0.012, 0.1, 0), (-0.008, 0.155, 0), (-0.055, 0.2, 0), (-0.115, 0.222, 0), (-0.18, 0.23, 0)]
    rows = [[profile_ring(-180 + 360 * j / sides, lift, y + up + curl * 0.03 * (math.sin(math.radians(360 * j / sides)) ** 2) - curl * 0.012 * abs(math.cos(math.radians(360 * j / sides)))) for j in range(sides)] for lift, up, curl in shape]
    ringed(p, rows, lambda i, j: ribbon if i in (5, 6) else felt, 'Head', 46)
    p.block(profile_ring(-80, 0.028, y + 0.032), (0.018, 0.036, 0.055), ribbon, 'Head', 0.006)
    hat_tilt(p, start, 3, -2)


def flat_cap(p, tones, trim, y=1.722, sides=32):
    start = (len(p.points), len(p.faces))
    shape = [(-0.02, 0.0, 0), (0.016, 0.0, 0), (0.02, 0.03, 0), (0.05, 0.05, 1), (0.066, 0.078, 1), (0.05, 0.108, 1), (0.0, 0.135, 1), (-0.075, 0.15, 1), (-0.16, 0.155, 1), (-0.21, 0.157, 1)]
    rows = []
    for lift, up, slouch in shape:
        row = []
        for j in range(sides):
            a = -180 + 360 * j / sides
            c = math.cos(math.radians(a))
            row.append(profile_ring(a, lift + slouch * 0.018 * max(0, -c), y + up - slouch * 0.03 * max(0, c)))
        rows.append(row)
    ringed(p, rows, lambda i, j: trim if i < 2 else tones[(j // 4) % len(tones)], 'Head', 50)
    visor = []
    for k in range(13):
        a = -62 + 124 * k / 12
        edge = math.cos(math.radians(a * 90 / 66)) ** 0.7
        visor.append([profile_ring(a, 0.014, y + 0.024), profile_ring(a, 0.014 + 0.062 * edge, y + 0.012 - 0.01 * edge), profile_ring(a, 0.014 + 0.118 * edge, y - 0.022 * edge)])
    p.sheet(visor, tones[0], 'Head', 0.016, 60)
    p.sphere((0, y + 0.162, 0), (0.024, 0.012, 0.024), trim, 'Head', None, 4, 9)
    hat_tilt(p, start, 6, -2)


def beanie(p, wool, rib, fold, y=1.672, sides=36):
    shape = [(-0.02, 0.01, 0), (0.026, 0.0, 0), (0.04, 0.012, 0), (0.04, 0.07, 0), (0.028, 0.084, 0), (0.016, 0.08, 0), (0.014, 0.13, 0), (-0.01, 0.195, 0.3), (-0.06, 0.243, 0.7), (-0.13, 0.268, 1), (-0.2, 0.275, 1)]
    rows = [[profile_ring(-180 + 360 * j / sides, lift + (0.005 if j % 2 and 1 < k < 9 else 0), y + up + 0.03 * max(0, -math.cos(math.radians(-180 + 360 * j / sides))) * (k < 6) * -0.4) + (0, 0, -0.05 * slouch) for j in range(sides)] for k, (lift, up, slouch) in enumerate(shape)]
    ringed(p, rows, lambda i, j: fold if i < 5 else rib if j % 2 else wool, 'Head', 50)


def button(p, a, y, lift, tone='CharBrass', size=0.014):
    c, n = on(a, y, lift)
    p.sphere(c, (size, size, size * 0.55), tone, lambda q: torso_skin(q, 0, 0), facing(n), 4, 9)


def shirt(p, tie, cloth='White', knot=1.352, low=1.02, lean=0):
    wrap(p, np.linspace(-40, 40, 9), (1.372, 1.34, 1.27, 1.18, 1.08), 0.016, cloth, lambda q: torso_skin(q, 0), 0.01)
    for side in (-1, 1): p.sheet([[body(side * a, y, l) for a, y, l in row] for row in (((3, 1.385, 0.03), (3, 1.35, 0.044)), ((20, 1.392, 0.03), (22, 1.338, 0.042)), ((44, 1.396, 0.02), (44, 1.362, 0.03)))][::-side], cloth, lambda q: torso_skin(q, 0), 0.01, 50)
    p.block(body(lean * 0.3, knot, 0.046), (0.05, 0.042, 0.03), tie, 'Torso', 0.011, taper=(1.35, 1.1))
    rows = []
    for i in range(7):
        t = i / 6
        y = knot - 0.018 - (knot - low - 0.018) * t
        w = 0.017 + 0.021 * smooth(0, 0.85, t) - (0.032 if i == 6 else 0)
        c = body(lean * t, y, 0.036 + 0.008 * math.sin(math.pi * t))
        rows.append([c - (w, 0, 0.004), c + (0, 0, 0.005), c + (w, 0, -0.004)])
    p.sheet(rows[::-1], (lambda u, v: 'Gold' if tie == 'Velvet' and 0.3 < u < 0.4 else tie), lambda q: torso_skin(q, 0, 0), 0.01, 60)


def spat(p, side, tone, dots):
    cuff(p, side, 0.175, 0.04, 0.034, 0.05, tone, 'leg', 18, 0.014, 3)
    for y in (0.13, 0.1, 0.075): p.sphere((side * (0.135 + 0.112 + (0.13 - y) * 0.16), y, 0.012), (0.006, 0.01, 0.01), dots, 'ShinR' if side > 0 else 'ShinL', None, 3, 6)


def shoe(p, side, tone, toe):
    foot = 'FootR' if side > 0 else 'FootL'
    rows = []
    for z, w, h in ((-0.095, 0.03, 0.05), (-0.085, 0.062, 0.085), (-0.03, 0.077, 0.105), (0.04, 0.083, 0.1), (0.1, 0.088, 0.084), (0.155, 0.08, 0.068), (0.2, 0.058, 0.05), (0.215, 0.02, 0.03)):
        rows.append([(side * 0.135 + math.cos(s * math.tau / 16) * w, max(0.004, 0.004 + h * 0.5 + math.sin(s * math.tau / 16) * h * 0.56), z) for s in range(16)])
    ringed(p, rows, lambda i, j: 'Soot' if 10 <= j <= 13 else toe if i >= 5 else tone, foot, 45)


def capanga():
    g, p = Gear('capanga'), Pile()
    cloth, line = 'ClothBlack', 'WolfGray'
    shirt(p, 'HullRed')

    def gap(y): return 3 + 25 * smooth(1.12, 1.36, y)

    skin = lambda q: torso_skin(q, 0.2, 0.4, 0.86, 0.68)
    ys = (1.372, 1.338, 1.282, 1.2, 1.1, 1.0, 0.92, 0.85, 0.78, 0.71)
    marks = np.array(striped(0, 1, 1 / 26, 0.17 / 26))
    rows = [[body(gap(y) + (360 - 2 * gap(y)) * t, y, 0.03 - 0.005 * math.exp(-((y - 1.0) / 0.07) ** 2) + 0.03 * smooth(0.92, 0.7, y)) for y in ys] for t in marks][::-1]
    n = len(marks)
    p.sheet(rows, lambda u, v: line if (n - 2 - int(round(u * (n - 2)))) % 2 and 0.06 < v else cloth, skin, 0.014, 60, 'Velvet')
    flap = [[body(-3 - 17 * k / 4 * (1 if y < 1.12 else 1 - smooth(1.12, 1.2, y)), y, 0.041 + 0.03 * smooth(0.92, 0.7, y)) for y in (1.17, 1.1, 1.0, 0.92, 0.85, 0.78, 0.71)] for k in range(-1, 5)]
    p.sheet(flap, lambda u, v: line if int(round(u * 4)) in (1, 3) and False else cloth, skin, 0.01, 60)
    for side in (-1, 1):
        lapel(p, side, (27, 1.375), (3, 1.1), 15, 23, 'Soot', 0.046)
        sleeve(p, side, 1.262, 0.845, lambda t: 0.017 + 0.006 * t, cloth, 12, light=line)
        shoulder(p, side, cloth, 0.004)
        cuff(p, side, 0.85, 0.822, 0.014, 0.012, 'White', steps=1)
        p.sphere((side * 0.372, 0.838, 0.0), (0.006, 0.01, 0.01), 'Gold', 'ForearmR' if side > 0 else 'ForearmL', None, 3, 6)
        c, normal = on(side * 52, 0.9, 0.05)
        p.block(c, (0.1, 0.028, 0.016), 'Soot', lambda q: torso_skin(q, 0, 0.3), 0.006, facing(normal))
        for y in (1.06, 0.97): button(p, side * 13, y, 0.05)
        shoe(p, side, 'Soot', 'Soot')
        spat(p, side, 'PlasterCream', 'Soot')
    c, normal = on(-34, 1.2, 0.047)
    turn = facing(normal)
    for k, (x, h, lean) in enumerate(((-0.022, 0.026, 12), (0.0, 0.034, 0), (0.022, 0.024, -12))): p.spike(c + turn @ np.array((x, -0.004, 0)), c + turn @ np.array((x * 1.2, h, 0.004)), 0.015, 'HullRed', 'Torso', 5, steps=1, flat=0.4, blunt=0.2)
    p.block(c - (0, 0.008, 0), (0.07, 0.012, 0.014), 'Soot', 'Torso', 0.004, turn)
    collar(p, 'Soot', 0.016, 1.366, 0.018)
    flower, normal = on(24, 1.268, 0.062)
    for k in range(6): p.sphere(flower + facing(normal) @ np.array((math.cos(k * math.tau / 6) * 0.014, math.sin(k * math.tau / 6) * 0.014, 0.0)), (0.013, 0.013, 0.009), 'White', 'Torso', facing(normal), 3, 6)
    p.sphere(flower + normal * 0.008, 0.009, 'BlossomYellow', 'Torso', None, 3, 6)
    fedora(p, 'ClothBlack', 'PlasterCream')
    return g, p, mannequin('ClothBlack', 'ClothBlack')


def serrada():
    g, p = Gear('capanga_serrada'), Pile()
    shirt(p, 'Velvet', 'ClothWhite', 1.318, 1.0, 9)
    flat = lambda q: torso_skin(q, 0.34, 0.2)
    wrap(p, list(np.linspace(34, 326, 23)), (1.366, 1.338, 1.282, 1.2, 1.1, 1.0, 0.93), lambda a, y: 0.018 + 0.012 * math.exp(-((y - 0.98) / 0.05) ** 2), 'ClothWhite', lambda q: torso_skin(q, 0.34), 0.012)
    wrap(p, list(np.linspace(-36, 36, 7)), (1.16, 1.08, 1.0, 0.93), lambda a, y: 0.019, 'ClothWhite', flat, 0.01)
    for side in (-1, 1):
        front = [on(side * (25 + 6 * t), 0.95 + 0.405 * t, 0.05 + 0.004 * math.sin(math.pi * t)) for t in np.linspace(0, 1, 8)]
        rear = [on(side * (180 - 145 * (1 - t) ** 0.0 * 0 - (3 + 30 * t)), 1.1 + 0.255 * t, 0.048) for t in np.linspace(0, 1, 6)]
        over = [(body(side * a, 1.372, 0.03), (0, 1, 0)) for a in (52, 90, 128)]
        strap(p, front + over + rear[::-1], 0.02, 'TimberRed', flat)
        c, n = on(side * 25, 0.968, 0.064)
        p.block(c, (0.05, 0.034, 0.014), 'Brass', flat, 0.005, facing(n))
        c, n = on(side * 26, 1.035, 0.06)
        p.block(c, (0.05, 0.016, 0.012), 'Brass', flat, 0.004, facing(n))
        sleeve(p, side, 1.262, 1.0, lambda t: 0.012 + 0.012 * t, 'ClothWhite', 0, count=5)
        shoulder(p, side, 'ClothWhite', 0.003)
        for y, r, tone in ((1.0, 0.02, 'Paper'), (0.972, 0.022, 'ClothWhite'), (0.944, 0.018, 'Paper')):
            m, w, d = arm_at(y)
            ring = [(side * (m[0] + math.sin(a) * (w + 0.018)), y + 0.006 * math.sin(a * 2 + y * 40), m[2] + math.cos(a) * (d + 0.018)) for a in np.linspace(0, math.tau, 15)]
            p.tube(ring, [(r, r * 0.85)] * 15, tone, arm_skin, 6, 80, caps=False)
        shoe(p, side, 'Leather', 'CharLeatherDark')
        cuff(p, side, 0.2, 0.07, 0.016, 0.022, 'Leather', 'leg', 14, 0.014, 2)
    collar(p, 'ClothWhite', 0.018, 1.38, 0.016, 36)
    y_back, n = on(180, 1.1, 0.056)
    p.block(y_back, (0.07, 0.06, 0.014), 'CharLeatherDark', 'Torso', 0.008, facing(n))
    strap(p, [on(180, y, 0.05) for y in (0.95, 1.03, 1.1)], 0.02, 'TimberRed', flat)
    band(p, 0.925, 0.054, 0.03, 'CharLeatherDark', lambda q: torso_skin(q, 0, 0.2), thickness=0.016, sides=44)
    p.block(around(0, 0.925, 0.068), (0.07, 0.056, 0.014), 'Brass', 'Hips', 0.007)
    for a in list(range(24, 100, 9)) + list(range(-96, -20, 9)):
        c = around(a, 0.925, 0.074)
        p.tube([c - (0, 0.034, 0), c - (0, 0.016, 0), c + (0, 0.03, 0)], [0.0145, 0.0145, 0.0135], (lambda q, c=c: 'Brass' if q[1] < c[1] - 0.01 else 'HullRed'), lambda q: torso_skin(q, 0, 0.2), 7, 50)
    strap(p, [on(a, y, 0.062) for a, y in ((-52, 1.348), (-30, 1.26), (0, 1.16), (30, 1.08), (62, 1.02), (90, 1.0))], 0.016, 'Leather', flat)
    strap(p, [on(a, y, 0.062) for a, y in ((-60, 1.352), (-110, 1.33), (-150, 1.24), (180, 1.14), (140, 1.06), (92, 1.0))], 0.016, 'Leather', flat)
    hip = around(94, 0.97, 0.098)
    p.block(hip, (0.045, 0.17, 0.1), 'Leather', flat, 0.013, euler(-10, 0, 3), taper=(1, 1.25))
    p.tube([hip + (0, 0.06, -0.02), hip + (0, 0.1, -0.035), hip + (0, 0.14, -0.07)], [(0.013, 0.02), (0.015, 0.023), (0.015, 0.026)], 'WoodDark', flat, 7, 60)
    flat_cap(p, ['SlateDark', 'WolfDark'], 'BasaltDark')
    return g, p, mannequin('ClothWhite', 'ClothBrown')


def pesado():
    g, p = Gear('capanga_pesado'), Pile()
    coat = 'RootDark'
    shirt(p, 'Velvet', 'ClothBlack', 1.35, 1.22)
    plate = lambda q: torso_skin(q, 0, 0.2)
    wrap(p, list(np.linspace(-58, 58, 13)), (1.3, 1.24, 1.16, 1.08, 1.0, 0.93), lambda a, y: 0.036 + 0.008 * math.cos(math.radians(a * 1.5)), 'WolfDark', plate, 0.024, 'Soot')
    for a in (-24, 0, 24):
        c, n = on(a, 1.0, 0.062)
        p.block(c, (0.082, 0.1, 0.034), 'SlateDark', plate, 0.01, facing(n))
        p.block(c + (0, 0.036, 0) + n * 0.008, (0.088, 0.034, 0.034), 'WolfDark', plate, 0.007, facing(n))
        p.sphere(c + (0, 0.03, 0) + n * 0.028, (0.007, 0.007, 0.004), 'Brass', plate, facing(n), 3, 6)
    for y in (1.13, 1.2): wrap(p, list(np.linspace(-34, 34, 7)), (y + 0.012, y - 0.012), 0.058, 'SlateDark', plate, 0.01)

    def gap(y): return 27 + 9 * smooth(1.1, 0.5, y)

    skin = lambda q: torso_skin(q, 0.34, 0.5, 0.86, 0.56)
    ys = (1.374, 1.338, 1.282, 1.2, 1.1, 1.0, 0.92, 0.82, 0.72, 0.62, 0.52, 0.42)
    turns = np.linspace(0, 1, 31)
    flare = lambda a, y: 0.046 + 0.075 * smooth(0.95, 0.42, y) + 0.012 * smooth(0.9, 0.5, y) * math.cos(math.radians(a * 7))
    rows = [[body(gap(y) + (360 - 2 * gap(y)) * t, y, flare(gap(y) + (360 - 2 * gap(y)) * t, y)) for y in ys] for t in turns][::-1]
    p.sheet(rows, lambda u, v: 'WoodDark' if u < 0.02 or u > 0.98 else 'BasaltDark' if v > 0.97 else coat, skin, 0.022, 60, 'Velvet')
    for side in (-1, 1):
        sleeve(p, side, 1.265, 0.86, lambda t: 0.036 - 0.012 * t, coat, 0, 0.016)
        shoulder(p, side, coat, 0.034)
        cuff(p, side, 0.915, 0.845, 0.04, 0.036, 'CharFurDark', steps=1, thickness=0.018, sides=16)
        c, n = on(side * 72, 0.83, 0.105)
        p.block(c, (0.13, 0.04, 0.02), 'WoodDark', skin, 0.008, facing(n))
        for y in (1.05, 0.95, 0.85): button(p, side * (gap(y) + 7), y, flare(30, y) + 0.012, 'Gold', 0.017)
        shawl = [body(side * a, y, l) for a, y, l in ((180, 1.4, 0.03), (140, 1.4, 0.035), (100, 1.4, 0.04), (66, 1.398, 0.056), (44, 1.372, 0.076), (36, 1.31, 0.09), (31, 1.22, 0.094), (29, 1.15, 0.088), (28, 1.08, 0.076))]
        p.tube(shawl, [(0.062, 0.05), (0.064, 0.052), (0.066, 0.052), (0.066, 0.05), (0.062, 0.044), (0.056, 0.036), (0.048, 0.03), (0.034, 0.024), (0.01, 0.01)], 'CharFurDark', lambda q: torso_skin(q, 0.34), 9, 80)
        shoe(p, side, 'Soot', 'CharLeatherDark')
        p.sphere((side * 0.327, 0.758, 0.028), (0.017, 0.012, 0.018), 'Gold', 'HandR' if side > 0 else 'HandL', None, 4, 8)
    band(p, 0.915, 0.04, 0.026, 'CharLeatherDark', plate, thickness=0.016, sides=44)
    p.block(around(0, 0.915, 0.056), (0.08, 0.06, 0.016), 'Gold', 'Hips', 0.008)
    chain = [body(a, 0.965 - 0.03 * math.sin(math.pi * k / 8), 0.084) for k, a in enumerate(np.linspace(6, 34, 9))]
    p.tube(chain, [0.006] * 9, 'Gold', plate, 5, 70)
    mouth = np.array((0.05, 1.502, 0.224))
    tip = np.array((0.078, 1.492, 0.345))
    p.tube([mouth, mouth + (tip - mouth) * 0.5, tip - (tip - mouth) * 0.12, tip], [0.017, 0.02, 0.019, 0.015], (lambda q: 'WolfGray' if q[2] > 0.328 else 'Leather'), 'Head', 9, 60)
    band_at = mouth + (tip - mouth) * 0.34
    p.tube([band_at, band_at + (tip - mouth) * 0.1], [0.0212, 0.0215], 'Gold', 'Head', 9, 60)
    bowler(p, 'Soot', 'Velvet')
    return g, p, mannequin('ClothBlack', 'ClothBlack')


def atirador():
    g, p = Gear('capanga_atirador'), Pile()
    coat, wine = 'CharFurDark', 'Velvet'

    def gap(y): return 2 + 14 * smooth(1.24, 1.36, y)

    skin = lambda q: torso_skin(q, 0.34, 0.45, 0.86, 0.62)
    ys = (1.372, 1.338, 1.282, 1.2, 1.1, 1.0, 0.93, 0.86, 0.79, 0.72, 0.65)
    flare = lambda y: 0.036 + 0.036 * smooth(0.92, 0.65, y)
    turns = np.linspace(0, 1, 27)
    rows = [[body(gap(y) + (360 - 2 * gap(y)) * t, y, flare(y) - 0.006 * math.exp(-((y - 0.96) / 0.04) ** 2)) for y in ys] for t in turns][::-1]
    p.sheet(rows, lambda u, v: 'Leather' if v > 0.97 else coat, skin, 0.018, 60, 'TimberRedDark')
    placket = [[body(a, y, flare(y) + 0.012) for y in ys[1:]] for a in (-6, 2, 10)]
    p.sheet(placket[::-1], coat, skin, 0.012, 50)
    for y in (1.2, 1.1, 0.86, 0.77):
        c, n = on(2, y, flare(y) + 0.022)
        p.tube([c - (0.03, 0, 0), c, c + (0.03, 0, 0)], [0.008, 0.012, 0.008], 'WoodDark', skin, 7, 60, up=(0, 0, 1))
    for side in (-1, 1):
        sleeve(p, side, 1.264, 0.85, lambda t: 0.026 + 0.008 * t, coat, 0, 0.014)
        shoulder(p, side, coat, 0.014)
        cuff(p, side, 0.9, 0.84, 0.04, 0.042, 'Leather', steps=1, thickness=0.014)
        elbow, w, d = arm_at(1.0)
        p.sphere((side * elbow[0], 1.02, -d - 0.026), (0.048, 0.066, 0.016), 'Leather', arm_skin, None, 5, 10)
        c, n = on(side * 50, 0.8, 0.075)
        p.block(c, (0.12, 0.12, 0.024), coat, skin, 0.012, facing(n))
        p.block(c + (0, 0.05, 0) + n * 0.008, (0.128, 0.036, 0.024), 'Leather', skin, 0.008, facing(n))
        cuff(p, side, 0.4, 0.09, 0.03, 0.02, 'CharLeatherDark', 'leg', 16, 0.014, 4)
        cuff(p, side, 0.425, 0.375, 0.044, 0.044, 'CharFur', 'leg', 16, 0.022, 1)
        for y in (0.3, 0.21): cuff(p, side, y, y - 0.02, 0.038 - (0.3 - y) * 0.03, 0.038 - (0.3 - y) * 0.03, 'Brass', 'leg', 16, 0.012, 1)
        shoe(p, side, 'CharLeatherDark', 'Leather')
    band(p, 0.955, 0.07, 0.027, 'CharLeatherDark', lambda q: torso_skin(q, 0, 0.1), thickness=0.016, sides=44)
    p.block(around(3, 0.955, 0.086), (0.07, 0.066, 0.014), 'Brass', skin, 0.007)
    for a in (28, 45, -28, -45):
        c, n = on(a, 0.95, 0.096)
        p.block(c, (0.058, 0.078, 0.036), 'Leather', skin, 0.009, facing(n))
        p.sphere(c + n * 0.02 - (0, 0.004, 0), (0.007, 0.007, 0.005), 'Brass', skin, facing(n), 3, 6)
    necks = lambda q: {'Torso': np.full(len(q), 0.6), 'Head': np.full(len(q), 0.4)}
    for y, w, d, r, turn in ((1.366, 0.215, 0.18, 0.05, 0.4), (1.418, 0.222, 0.2, 0.048, 1.9)):
        ring = [(math.sin(a) * w, y + 0.012 * math.sin(a * 2 + turn), 0.012 + math.cos(a) * d) for a in np.linspace(-0.62, math.tau - 0.45, 26)]
        p.tube(ring, [(r * (1 + 0.08 * math.sin(3 * a + turn)), r * 0.86) for a in np.linspace(-0.62, math.tau - 0.45, 26)], (lambda q: 'TimberRedDark' if int((math.atan2(q[0], q[2]) + 4) * 5.5) % 4 == 0 else wine), necks, 9, 80)

    def tail(a0, a1, y0, y1, lift, half, tone):
        rows = []
        for t in np.linspace(0, 1, 11):
            c, n = on(a0 + (a1 - a0) * t, y0 + (y1 - y0) * t, lift + 0.016 * math.sin(t * 5) + (0.05 * t if abs(a0) > 90 else 0.0))
            s = unit(np.cross((0, 1, 0), n))
            rows.append([c - s * half, c + n * 0.012, c + s * half])
        p.sheet(rows, lambda u, v: 'BlossomYellowDark' if u > 0.75 and int(round(u * 9)) % 2 else tone, lambda q: torso_skin(q, 0, 0.3), 0.022, 60)
        end = rows[-1]
        for k in range(5):
            q = end[0] + (end[2] - end[0]) * (k + 0.5) / 5
            p.spike(q + (0, 0.008, 0), q - (0, 0.055, 0), 0.0125, tone, lambda w: torso_skin(w, 0, 0.3), 4, steps=1, blunt=0.5)

    tail(-30, -26, 1.36, 1.0, 0.09, 0.058, wine)
    tail(158, 166, 1.36, 0.74, 0.07, 0.066, wine)
    c, n = on(26, 1.15, 0.095)
    f = facing(n)
    for k in (-1, 1):
        q = c + f @ np.array((k * 0.034, 0, 0))
        p.tube([q + (0, 0.055, 0), q + (0, 0.03, 0), q - (0, 0.02, 0), q - (0, 0.05, 0), q - (0, 0.058, 0)], [0.019, 0.021, 0.027, 0.031, 0.029], lambda w, q=q: 'CharBrass' if w[1] > q[1] + 0.028 or w[1] < q[1] - 0.052 else 'Soot', 'Torso', 9, 45)
    p.block(c + (0, 0.012, 0), (0.05, 0.03, 0.024), 'MetalDark', 'Torso', 0.006, f)
    strap(p, [on(a, y, l) for a, y, l in ((34, 1.19, 0.07), (40, 1.27, 0.06), (50, 1.345, 0.05))], 0.01, 'CharLeatherDark', lambda q: torso_skin(q, 0.1))
    roll = [body(a, 1.02, 0.1) * (1, 1, 1) for a in (-140, -160, 180, 160, 140)]
    p.tube(roll, [0.05, 0.058, 0.06, 0.058, 0.05], lambda q: 'TimberRedDark' if int(abs(q[0]) * 30) % 3 == 1 else 'SlateDark', 'Torso', 10, 60)
    for a in (-155, 155):
        c = body(a, 1.02, 0.1)
        p.tube([c + (-0.012, 0, 0), c + (0.012, 0, 0)], [0.064, 0.064], 'Leather', 'Torso', 10, 40)
    beanie(p, 'WolfDark', 'BasaltDark', wine)
    return g, p, mannequin('CharFurDark', 'ClothBlack')


chosen = [a for a in sys.argv[sys.argv.index('--') + 1:] if not a.startswith('-')] if '--' in sys.argv else []
for make in (capanga, serrada, pesado, atirador):
    if chosen and make.__name__ not in chosen: continue
    reset()
    g, p, ghost = make()
    print(g.name, len(p.faces), 'triangulos')
    g.part('Corpo', p)
    g.finish(ghost, 1.25)
