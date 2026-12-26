import sys
from COSM_chapeus_kit import *
from COSM_chapeus import line, table, cat_ear
from ilhado_blender import reset, export


def outward(s, before, center=(0, 0.01, 1.6), inside=False):
    s.bm.faces.ensure_lookup_table()
    made = s.bm.faces[before:]
    score = 0
    for face in made:
        face.normal_update()
        score += face.normal.dot(face.calc_center_median() - Vector(center)) * face.calc_area()
    if (score < 0) != inside:
        for face in made: face.normal_flip()


def wrap(s, degrees, rows, point, color, inside=False):
    angles = [math.radians(a) for a in degrees]
    n = len(angles)
    before = len(s.bm.faces)
    s.grid(lambda u, v: point(angles[round(u * n) % n], v), n, rows, lambda u, v: color(degrees[int(u * n) % n], v) if callable(color) else color, True)
    outward(s, before, inside=inside)


def mirrored(half): return half + [-a for a in reversed(half) if 0 < a < 180]


def lens(s, rows, normal, color, sides=8, place=None, sharp=2.0):
    last = len(rows) - 1
    normal = Vector(normal).normalized()

    def point(u, v):
        a, b, thick = rows[round(v * last)]
        a, b, t = Vector(a), Vector(b), u * tau
        return (a + b) / 2 + (a - b) / 2 * math.cos(t) + normal * thick * power(math.sin(t), sharp)

    s.solid(point, sides, last, color, True, place, True, True)


def spiral(start, along, out, radius, turns, steps, shrink=0.25):
    along, out = Vector(along).normalized(), Vector(out).normalized()
    center = Vector(start) + out * radius
    points = []
    for k in range(steps + 1):
        t = k / steps
        a, r = t * turns * tau, radius * mix(1, shrink, t)
        points.append(center - out * math.cos(a) * r + along * math.sin(a) * r)
    return points


def puff(s, place, size, color, across=8, down=5): s.ball(place, (size, size, size * 0.94), color, across, down)


def tubarao(s):
    blue, deep, belly = 'YetiSkin', 'Tarp', 'Snow'

    def low(theta):
        a = abs((math.degrees(theta) + 180) % 360 - 180)
        if a < 46: return mix(1.716, 1.706, ease(0, 46, a))
        if a < 76: return mix(1.706, 1.475, ease(44, 78, a))
        return mix(1.475, 1.56, ease(78, 122, a))

    def point(theta, v):
        a = math.degrees(theta)
        p = over(theta, v, 0.05 + 0.024 * math.sin(math.pi * clamp(v * 0.8)), low)
        side = math.exp(-((abs(a) - 90) / 28) ** 2) * math.exp(-((p.z - 1.565) / 0.075) ** 2)
        nose = math.exp(-(a / 36) ** 2) * line([(0, 0), (0.3, 0.05), (0.5, 0.36), (0.66, 0.82), (0.78, 1.0), (0.9, 0.93), (1, 0.74)], v)
        return p + Vector((math.copysign(0.026 * side, p.x), -0.185 * nose, 0.03 * nose))

    angles = mirrored([0, 11, 22, 32, 41, 48, 54, 60, 66, 72, 80, 90, 101, 114, 129, 146, 163, 180])

    def tone(a, v): return belly if v > (0.74 if abs(a) < 95 else 0.8 if abs(a) < 108 else 0.87) else blue

    wrap(s, angles, 14, point, tone)
    wrap(s, angles, 2, lambda theta, v: point(theta, 1.0).lerp(over(theta, 1.0, -0.004, low), v), 'CharBlush', True)
    rim = [math.radians(a) for a in (-80, -72, -66, -60, -54, -47, -38, -26, -13, 0, 13, 26, 38, 47, 54, 60, 66, 72, 80)]
    gum = [point(a, 1.0).lerp(over(a, 1.0, 0, low), 0.12) for a in rim]
    s.sweep(gum, [0.004] + [0.0125] * (len(gum) - 2) + [0.004], 6, 'CharTongue')
    for a in (-74, -66, -58, -50, -40, -29, -18, -6, 6, 18, 29, 40, 50, 58, 66, 74):
        t = math.radians(a)
        base = point(t, 1.0).lerp(over(t, 1.0, 0, low), 0.2)
        along = (point(t + 0.06, 1.0) - point(t - 0.06, 1.0)).normalized()
        face = Vector((math.copysign(0.02, a), 0.6, 0)) if abs(a) > 45 else Vector((0, 0, 0))
        down = (Vector((0, 0.12, -1)) * (1 if abs(a) < 45 else 0.45) - Vector((math.copysign(0.9, a), 0.5, 0)) * (1 if abs(a) > 45 else 0)).normalized()
        big = 0.046 if abs(a) in (18, 40, 58) else 0.036
        s.sweep([base - down * 0.006, base + down * big * 0.5, base + down * big], [0.0185, 0.0125, 0.0008], 5, 'White', along, 1.0)
    for side in (-1, 1):
        spot = lambda a, v: point(side * math.radians(a), v)
        out = (spot(40, 0.55) - Vector((0, 0.05, 1.7))).normalized()
        eye = spot(40, 0.56)
        s.dot(eye - out * 0.004, out, (0.036, 0.046), 'EyeBlack', 0.42, 12, 3)
        s.dot(eye + out * 0.0125 + Vector((-0.012, 0, 0.018)), out, 0.0125, 'White', 0.4, 8, 2)
        s.dot(eye + out * 0.013 + Vector((0.013, 0, -0.016)), out, 0.0062, 'White', 0.4, 6, 2)
        turn = frame(eye - out * 0.004, out) @ spin('Z', side * 22)
        lid = [turn @ Vector((math.cos(a) * 0.047, 0.016 + 0.027 * math.sin(a), 0.004 + 0.012 * math.sin(a))) for a in (mix(-0.12, 1.12, k / 7) * math.pi for k in range(8))]
        s.sweep(lid, [0.004, 0.011, 0.0155, 0.018, 0.018, 0.0155, 0.011, 0.004], 5, deep, out)
        s.dot(spot(9, 0.66) - Vector((0, -0.004, 0)), (side * 0.2, -1, 0.5), (0.0075, 0.011), 'DeepBlue', 0.5, 7, 2)
        s.dot(spot(37, 0.665) + Vector((0, 0.002, 0)), (side * 0.7, -1, 0.35), (0.022, 0.013), 'CharBlush', 0.3, 8, 2)
        for k, a in enumerate((97, 109, 121)):
            slit = [spot(a - 4 * math.sin(math.pi * t), mix(0.5, 0.71 - 0.012 * k, t)) for t in (0, 0.25, 0.5, 0.75, 1)]
            s.sweep(slit, [0.002, 0.0085, 0.0095, 0.0085, 0.002], 5, 'DeepBlue')
        root, back = spot(100, 0.86), spot(134, 0.84)
        reach = [(root, back, 0.026), (root + Vector((side * 0.06, 0.02, -0.004)), back + Vector((side * 0.07, 0.0, -0.01)), 0.022), (root + Vector((side * 0.115, 0.06, -0.03)), back + Vector((side * 0.105, 0.01, -0.035)), 0.016), (root + Vector((side * 0.15, 0.115, -0.06)), back + Vector((side * 0.13, 0.03, -0.06)), 0.009), (root + Vector((side * 0.158, 0.15, -0.075)), back + Vector((side * 0.148, 0.055, -0.076)), 0.002)]
        lens(s, reach, (side * 0.3, 0.1, 1), lambda u, v: deep if v > 0.72 else blue)
    fin = [((0, -0.085, 1.875), (0, 0.17, 1.85), 0.036), ((0, -0.05, 1.955), (0, 0.158, 1.93), 0.03), ((0, 0.0, 2.035), (0, 0.16, 2.0), 0.024), ((0, 0.06, 2.11), (0, 0.175, 2.075), 0.017), ((0, 0.13, 2.175), (0, 0.21, 2.15), 0.01), ((0, 0.19, 2.205), (0, 0.232, 2.2), 0.003)]
    lens(s, fin, (1, 0, 0), lambda u, v: deep if v > 0.6 else blue)
    tail = curve([(0, 0.24, 1.615), (0, 0.315, 1.635), (0, 0.365, 1.70), (0, 0.38, 1.79)], 2)
    s.sweep(tail, [0.085, 0.078, 0.066, 0.053, 0.042, 0.034, 0.028], 10, lambda u, v: blue, (0, 0, 1), 1.0)
    top = Vector((0, 0.38, 1.785))
    for side in (-1, 1):
        lobe = [(top + Vector((side * 0.0, 0.012, -0.03)), top + Vector((0, 0.0, 0.035)), 0.022), (top + Vector((side * 0.05, 0.02, 0.0)), top + Vector((side * 0.045, 0.0, 0.062)), 0.018), (top + Vector((side * 0.105, 0.028, 0.055)), top + Vector((side * 0.08, 0.004, 0.105)), 0.012), (top + Vector((side * 0.142, 0.03, 0.125)), top + Vector((side * 0.122, 0.012, 0.142)), 0.003)]
        lens(s, lobe, (0, 1, 0), lambda u, v: deep if v > 0.62 else blue)


def frond(s, root, tip, bend, size, stalk, fringe, count, normal, tall, small=False):
    a, b, bend, normal = Vector(root), Vector(tip), Vector(bend), Vector(normal).normalized()
    n = 3 if small else 5
    path = [a.lerp(b, k / n) + bend * math.sin(math.pi * k / n) for k in range(n + 1)]
    s.sweep(path, [size * line([(0, 1.0), (0.3, 1.04), (0.8, 0.72), (1, 0.3)], k / n) for k in range(n + 1)], 4 if small else 5, stalk, normal, 0.8)
    for k in range(count):
        t = mix(0.14, 0.93, k / max(1, count - 1))
        f = t * n
        i = min(n - 1, int(f))
        spot, along = path[i].lerp(path[i + 1], f - i), (path[i + 1] - path[i]).normalized()
        across = along.cross(normal).normalized()
        long = tall * (0.62 + 0.55 * math.sin(math.pi * clamp(t * 0.85 + 0.1)))
        for side in (-1, 1):
            way = (across * side + along * 0.75).normalized()
            path_ = [spot, spot + way * long] if small else [spot, spot + way * long * 0.5 + normal * 0.004, spot + way * long + along * long * 0.12]
            s.sweep(path_, [size * 0.75, size * 0.12] if small else [size * 0.66, size * 0.62, size * 0.1], 3, fringe, normal, 0.8)


def axolote(s):
    pink, hot, dark, white, teal = 'CharBlush', 'BlossomPinkDark', 'AlienShell', 'Snow', 'Neon'

    def band(low, high, half, reach, square):
        def point(u, v):
            phi = mix(-1, 1, v)
            theta, a = math.copysign(math.pi / 2, phi), u * tau
            p = over(theta, abs(phi), mix(low, high, 0.5 + 0.5 * power(math.sin(a), square)), reach)
            return p + Vector((0, half * power(math.cos(a), square), 0))
        return point

    s.solid(band(0.0, 0.055, 0.030, 1.66, 3.0), 8, 14, dark, True, None, True, True)
    s.solid(band(0.048, 0.086, 0.040, 1.64, 3.2), 8, 16, lambda u, v: teal if abs(v - 0.5) > 0.36 else white, True, None, True, True)
    for side in (-1, 1):
        cup = frame((side * 0.244, 0.0, 1.568), (side, 0, 0.0))
        s.lathe([(0.088, 0.0, dark), (0.099, 0.018, dark), (0.09, 0.038, dark), (0.098, 0.044, white), (0.103, 0.062, white), (0.097, 0.086, white), (0.08, 0.101, hot), (0.071, 0.096, teal), (0.056, 0.096, teal), (0.048, 0.105, white), (0, 0.112, white)], 13, cup, (True, False))
        heart = [(0, -0.024), (0.022, 0.0), (0.021, 0.015), (0.0105, 0.02), (0, 0.0105), (-0.0105, 0.02), (-0.021, 0.015), (-0.022, 0.0)]
        s.panel(heart, 0.008, cup @ move(0, 0, 0.107), hot, 0, 1)
        s.box((side * 0.302, 0, 1.68), (0.03, 0.05, 0.05), hot, 0.01, None, None, 1)
        for angle, long, back in ((64, 0.225, 0.045), (28, 0.235, 0.075), (-8, 0.205, 0.10)):
            a = math.radians(angle)
            way = Vector((side * math.cos(a), back / long, math.sin(a)))
            root = Vector((side * 0.3, 0.012, 1.568)) + Vector((side * math.cos(a) * 0.05, 0.0, math.sin(a) * 0.075))
            frond(s, root, root + way * long, Vector((0, 0, 0.022)), 0.0195, pink, hot, 5, (side * 0.15, -1, 0.15), 0.068)
    at = Matrix.Translation((0, 0.005, 1.945))
    s.ball((0, 0, 0), (0.108, 0.082, 0.07), pink, 14, 8, None, 2.3, (0, 1), lambda p: at @ (p + Vector((0, -0.075, 0.062 - 0.25 * p.x * p.x))))
    s.sweep([at @ Vector(p) for p in ((0, -0.03, 0.036), (0, 0.04, 0.034), (0, 0.1, 0.03), (0.02, 0.15, 0.012), (0.055, 0.185, -0.005), (0.1, 0.19, 0.012))], [0.05, 0.06, 0.05, 0.034, 0.022, 0.008], 8, pink)
    lens(s, [(at @ Vector(a), at @ Vector(b), t) for a, b, t in (((0, 0.06, 0.09), (0, 0.055, 0.05), 0.006), ((0.004, 0.11, 0.092), (0.004, 0.105, 0.03), 0.008), ((0.03, 0.17, 0.075), (0.026, 0.16, 0.0), 0.008), ((0.075, 0.205, 0.068), (0.066, 0.195, -0.022), 0.007), ((0.125, 0.205, 0.05), (0.112, 0.2, 0.0), 0.004), ((0.145, 0.2, 0.035), (0.14, 0.2, 0.024), 0.001))], (0.5, -0.8, 0.1), 'BlossomPink')
    for side in (-1, 1):
        out = Vector((side * 0.55, -0.85, 0.1)).normalized()
        eye = at @ Vector((side * 0.071, -0.135, 0.068))
        s.dot(eye, out, (0.0125, 0.0155), 'EyeBlack', 0.7, 9, 3)
        s.dot(eye + out * 0.0075 + Vector((-0.003, 0, 0.0055)), out, 0.0048, 'White', 0.5, 6, 2)
        s.dot(at @ Vector((side * 0.076, -0.134, 0.041)), (side * 0.6, -0.8, -0.2), (0.014, 0.0085), 'CharTongue', 0.4, 8, 2)
        for tilt, long in ((58, 0.075), (24, 0.085), (-8, 0.07)):
            a = math.radians(tilt)
            root = at @ Vector((side * 0.09, -0.045, 0.066 + 0.03 * math.sin(a)))
            way = Vector((side * math.cos(a), 0.3, math.sin(a)))
            frond(s, root, root + way * long, (0, 0, 0.008), 0.0095, pink, hot, 2, (0, -1, 0.1), 0.03, True)
        for y, reach in ((-0.05, 0.07), (0.075, 0.062)):
            s.sweep([at @ Vector((side * 0.035, y, 0.025)), at @ Vector((side * reach, y - 0.012, 0.012)), at @ Vector((side * (reach + 0.014), y - 0.03, -0.006))], [0.02, 0.0165, 0.0135], 6, pink)
    smile = [at @ Vector((x, -0.157 + 1.6 * x * x, 0.046 + z)) for x, z in ((-0.042, 0.012), (-0.026, 0.002), (-0.012, 0.0), (0, 0.006), (0.012, 0.0), (0.026, 0.002), (0.042, 0.012))]
    s.sweep(smile, [0.0015, 0.004, 0.0042, 0.0036, 0.0042, 0.004, 0.0015], 4, 'Velvet')


def polvo(s):
    red, dark, peach = 'CrabRed', 'CrabShell', 'PlasterPeach'

    def low(theta): return hatline(theta) + 0.012 * math.cos(8 * theta) - 0.004

    def lift(theta, t): return 0.034 + 0.02 * (1 - t) + 0.012 * math.cos(8 * theta + math.pi) * ease(0.35, 0.9, t)

    s.shell(low, lift, lambda u, v: red, 32, 4, dark)
    rings = [((0, 0.0, 1.80), 0.196), ((0, 0.0, 1.855), 0.205), ((0, 0.005, 1.905), 0.166), ((0.003, 0.012, 1.955), 0.158), ((0.012, 0.03, 2.01), 0.182), ((0.026, 0.055, 2.075), 0.214), ((0.042, 0.082, 2.145), 0.222), ((0.058, 0.108, 2.215), 0.196), ((0.07, 0.126, 2.27), 0.138), ((0.076, 0.135, 2.3), 0.066), ((0.078, 0.138, 2.306), 0.0)]

    def body(u, v):
        k = round(v * 10)
        c, r = rings[k]
        a = u * tau
        tilt = Vector((0.24, 0.38, 1)).normalized() if k > 4 else Vector((0.24 * k / 5, 0.38 * k / 5, 1)).normalized()
        x = Vector((1, 0, 0)) - tilt * tilt.x
        y = tilt.cross(x)
        return Vector(c) + (x.normalized() * math.sin(a) - y.normalized() * math.cos(a)) * r

    before = len(s.bm.faces)
    s.solid(body, 16, 10, red, True)
    s.melt(before)
    for x, y, z, w in ((0.2, -0.04, 2.18, 0.036), (0.13, -0.09, 2.245, 0.026), (0.24, 0.05, 2.13, 0.022), (-0.09, -0.03, 2.24, 0.03), (-0.155, 0.08, 2.16, 0.024), (0.15, 0.27, 2.2, 0.034), (-0.04, 0.27, 2.17, 0.03), (0.06, 0.3, 2.11, 0.022), (0.02, -0.1, 2.225, 0.018)):
        spot = Vector((x, y, z))
        c = Vector((0.042, 0.082, 2.145))
        out = (spot - c).normalized()
        s.dot(c + out * 0.2185, out, (w, w * 0.85), dark, 0.24, 7, 2)
    for side in (-1, 1):
        eye = Vector((side * 0.088, -0.125, 1.962))
        s.ball(eye, (0.07, 0.066, 0.068), red, 10, 6)
        look = Vector((side * 0.28, -1, 0.06)).normalized()
        ball = eye + look * 0.022
        s.dot(ball, look, 0.0545, 'BlossomYellow', 1.05, 14, 3)
        s.box(ball + look * 0.0565, (0.05, 0.012, 0.0185), 'EyeBlack', 0.0055, frame((0, 0, 0), look).to_3x3() @ Matrix.Rotation(math.radians(90), 3, 'X'), None, 1)
        s.dot(ball + look * 0.0555 + Vector((-0.02, 0, 0.0)), look, 0.0085, 'White', 0.8, 6, 2)
        s.ball(ball, 0.0595, dark, 9, 3, frame((0, 0, 0), Vector((side * 0.2, -0.12, 1))).to_3x3(), 2.0, (0, 0.38))
        turn = frame(ball, look) @ spin('Z', side * -13)
        under = [turn @ Vector((math.cos(a) * 0.056, math.sin(a) * 0.056, 0.019)) for a in (mix(-1.06, 0.06, k / 9) * math.pi for k in range(10))]
        s.sweep(under, [0.01, 0.0125] + [0.0135] * 6 + [0.0125, 0.01], 5, red, look)
        lid = [turn @ Vector((math.cos(a) * 0.063, 0.018 + math.sin(a) * 0.012, 0.026 + 0.036 * math.sin(a))) for a in (math.pi * k / 8 for k in range(9))]
        s.sweep(lid, [0.012, 0.018, 0.0225, 0.0245, 0.025, 0.0245, 0.0225, 0.018, 0.012], 6, dark, look)
        s.dot((side * 0.142, -0.115, 1.905), (side * 0.75, -0.75, -0.1), (0.024, 0.016), 'BruteLight', 0.4, 9, 2)
    siphon = [Vector((0.0, -0.148, 1.888)), Vector((0.0, -0.178, 1.885)), Vector((0.0, -0.2, 1.892))]
    s.sweep(siphon, [0.027, 0.0235, 0.029], 9, lambda u, v: red)
    s.dot(siphon[-1] - Vector((0, 0.001, 0)), (0, -1, 0.3), 0.021, 'DeepMaw', 0.2, 9, 1)

    def arm(points, wide, steps=3, tip=0.007):
        path = curve(points, steps)
        n = len(path) - 1
        start = (path[0] - Vector((0, 0.01, 1.7)))
        s.sweep(path, [mix(wide, tip, (k / n) ** 1.15) for k in range(n + 1)], 6, lambda u, v: peach if 0.33 < u < 0.67 else red, start + start.normalized() * 0.001)
        return path

    def hug(theta, drift, end, wide, curl, turns=1.05, sway=0.0):
        pts = []
        for k in range(6):
            t = k / 5
            a = theta + drift * t + sway * math.sin(t * tau)
            z = mix(1.845, end, t ** 0.85)
            base = skin(a, z, 0.04 - 0.012 * t) if z < 1.80 else over(a, clamp((crown - z) / 0.1) * 0.35 + 0.3, 0.045, 1.7)
            pts.append(base)
        last = pts[-1]
        out = (last - Vector((0, 0.01, last.z))).normalized()
        down = (pts[-1] - pts[-2]).normalized()
        return arm(pts + spiral(last, down, out, curl, turns, 9, 0.32)[1:], wide, 1)

    hug(0.36, 0.16, 1.738, 0.041, 0.034, 1.1)
    hug(-0.36, -0.3, 1.728, 0.041, 0.03, 1.0)
    hug(1.12, 0.08, 1.515, 0.043, 0.036, 1.15, 0.05)
    hug(-1.12, -0.12, 1.565, 0.043, 0.042, 1.2, -0.05)
    hug(2.0, 0.16, 1.56, 0.041, 0.04, 1.1)
    hug(2.8, -0.1, 1.605, 0.041, 0.036, 1.1, 0.06)
    hug(-2.75, 0.12, 1.59, 0.041, 0.034, 1.05, -0.06)
    wave = [Vector((-0.17, 0.05, 1.845)), Vector((-0.27, 0.05, 1.86)), Vector((-0.355, 0.03, 1.93)), Vector((-0.375, 0.0, 2.04)), Vector((-0.34, -0.02, 2.13))]
    path = arm(wave + spiral(wave[-1], Vector((0.32, -0.1, 0.9)), Vector((0.95, 0, -0.3)), 0.05, 1.05, 11, 0.3)[1:], 0.045, 1)
    for k in range(2, len(path) - 5):
        along = (path[k + 1] - path[k - 1]).normalized()
        out = Vector((0.95, -0.25, 0.1))
        out = (out - along * along.dot(out)).normalized()
        r = mix(0.045, 0.007, (k / (len(path) - 1)) ** 1.15)
        s.dot(path[k] + out * r * 0.86, out, r * 0.55, 'MushroomCream', 0.7, 6, 1)


def biplane(s, place):
    red, cream, dark = 'Red', 'CharFur', 'ClothRed'
    s.sweep([place @ Vector(p) for p in ((0.088, 0, 0.0), (0.07, 0, 0.0), (0.02, 0, 0.002), (-0.05, 0, 0.008), (-0.1, 0, 0.016))], [0.024, 0.03, 0.031, 0.02, 0.008], 8, lambda u, v: cream if v < 0.25 else red, place.to_3x3() @ Vector((0, 0, 1)))
    for z, x, half in ((-0.018, 0.02, 0.115), (0.05, 0.034, 0.128)):
        s.solid(lambda u, v: place @ Vector((x + 0.034 * math.cos(u * tau) * (1 if 0 < v < 1 else 0.6), mix(-half, half, v), z + 0.0055 * math.sin(u * tau) + abs(v - 0.5) * 0.02)), 4, 7, lambda u, v: cream if 0.14 < v < 0.28 or 0.72 < v < 0.86 else red, True, None, True, True)
    for side in (-1, 1):
        for x in (0.012, 0.05): s.beam(place @ Vector((x, side * 0.088, -0.012)), place @ Vector((x + 0.01, side * 0.088, 0.056)), 0.005, 0.005, 'BarkDark', 0)
        s.lathe([(0.0, -0.005, 'Black'), (0.0145, -0.005, 'Black'), (0.0145, 0.005, 'Black'), (0.0, 0.005, 'Black')], 7, place @ Matrix.Translation((0.045, side * 0.03, -0.05)) @ spin('X', 90), (False, False))
        s.beam(place @ Vector((0.045, side * 0.03, -0.05)), place @ Vector((0.045, side * 0.016, -0.02)), 0.005, 0.005, 'BarkDark', 0)
    lens(s, [(place @ Vector((-0.068, -0.045, 0.014)), place @ Vector((-0.1, -0.04, 0.016)), 0.002), (place @ Vector((-0.064, 0, 0.014)), place @ Vector((-0.106, 0, 0.016)), 0.005), (place @ Vector((-0.068, 0.045, 0.014)), place @ Vector((-0.1, 0.04, 0.016)), 0.002)], place.to_3x3() @ Vector((0, 0, 1)), dark, 4)
    lens(s, [(place @ Vector((-0.062, 0, 0.012)), place @ Vector((-0.106, 0, 0.018)), 0.005), (place @ Vector((-0.08, 0, 0.045)), place @ Vector((-0.112, 0, 0.05)), 0.004), (place @ Vector((-0.092, 0, 0.062)), place @ Vector((-0.112, 0, 0.062)), 0.002)], place.to_3x3() @ Vector((0, 1, 0)), dark, 4)
    s.ball(place @ Vector((0.093, 0, 0)), 0.0115, 'Gold', 6, 4)
    for a in (25, 205):
        t = math.radians(a)
        s.sweep([place @ Vector((0.095, 0, 0)), place @ Vector((0.097, math.cos(t) * 0.03, math.sin(t) * 0.03)), place @ Vector((0.095, math.cos(t) * 0.058, math.sin(t) * 0.058))], [0.004, 0.0105, 0.006], 5, 'WoodLight', place.to_3x3() @ Vector((1, 0, 0)), 0.35)
    s.ball(place @ Vector((-0.012, 0, 0.034)), 0.0165, 'BlossomYellow', 7, 4)


def aviador(s):
    hide, seam, fur = 'Rust', 'Leather', 'CharFur'

    def low(theta): return around(theta, 1.728, 1.71, 1.665, 1.62)
    def lift(theta, t): return 0.036 + 0.016 * (1 - t)

    s.shell(low, lift, lambda u, v: hide, 24, 5, seam)
    for phase in (0.0, math.pi / 2):
        path = []
        for k in range(13):
            phi = mix(-0.95, 0.95, k / 12)
            theta = phase + (math.pi if phi > 0 else 0)
            path.append(over(theta, abs(phi), lift(theta, abs(phi)) + 0.001, low))
        s.sweep(path, 0.009, 4, seam)
    s.ball((0, 0.01, crown + 0.056), (0.022, 0.022, 0.012), seam, 8, 4)

    def trim(u, v):
        theta, a = u * tau, v * tau
        lump = 1 + 0.17 * math.sin(theta * 13 + 2 * math.sin(a)) + 0.05 * math.sin(theta * 21 + 1)
        return over(theta, 1.0, 0.026 + 0.034 * math.cos(a) * lump, low) + Vector((0, 0, 0.012 + 0.036 * math.sin(a) * lump))

    before = len(s.bm.faces)
    s.solid(trim, 34, 5, fur)
    for side in (-1, 1):
        rows = [(0.25, 1.695, 0.082, 0.018), (0.31, 1.718, 0.092, 0.024), (0.375, 1.712, 0.1, 0.024), (0.435, 1.672, 0.098, 0.023), (0.478, 1.61, 0.084, 0.021), (0.495, 1.558, 0.055, 0.017), (0.5, 1.535, 0.02, 0.008)]

        def flap(u, v, shift=0.0, scale=1.0, out=0.0):
            f = v * 6
            k = min(5, int(f))
            a, b = rows[k], rows[k + 1]
            x, z, half, thick = (mix(p, q, f - k) for p, q in zip(a, b))
            dx, dz = b[0] - a[0], b[1] - a[1]
            size = math.hypot(dx, dz)
            nx, nz = -dz / size, dx / size
            t = u * tau
            h = thick * power(math.sin(t), 3) * scale + out
            return Vector((side * (x + nx * h), 0.012 + 0.03 * v + half * power(math.cos(t), 2.4) * scale, z + nz * h))

        s.solid(flap, 8, 6, lambda u, v: hide if u < 0.5 else fur, True, None, True, True)
        edge = []
        for v in [0.1, 0.3, 0.5, 0.68, 0.82, 0.93]: edge.append(flap(0.0, v))
        edge.append(flap(0.0, 1.0) * 0.5 + flap(0.5, 1.0) * 0.5)
        for v in [0.93, 0.82, 0.68, 0.5, 0.3, 0.1]: edge.append(flap(0.5, v))
        path = curve(edge, 2)
        s.sweep(path, [0.0245 * (1 + 0.17 * math.sin(k * 2.4)) for k in range(len(path))], 4, fur)
        tip = flap(0.25, 0.86)
        s.sweep(curve([tip + Vector((-side * 0.02, 0, 0.03)), tip + Vector((side * 0.012, -0.004, -0.02)), tip + Vector((side * 0.02, -0.012, -0.075)), tip + Vector((side * 0.045, -0.02, -0.115))], 1), 0.0125, 4, seam, (side, 0, 0.3), 0.4)
        s.box(tip + Vector((side * 0.017, -0.01, -0.052)), (0.012, 0.034, 0.028), 'Brass', 0.004, None, None, 1)

    def strap(u, v):
        theta, a = u * tau, (v + 0.125) * tau
        t = 0.7 + 0.055 * math.sin(a) * 1.41 - 0.06 * math.cos(theta)
        return over(theta, t, lift(theta, t) + 0.003 + 0.0075 * math.cos(a), low)

    s.solid(strap, 24, 4, 'CharLeatherDark')
    for side in (-1, 1):
        theta = side * 0.42
        spot = over(theta, 0.62, lift(theta, 0.62) + 0.012, low)
        out = (dome_normal(theta, 0.66, low) + Vector((0, -0.5, 0.0))).normalized()
        cup = frame(spot, out)
        s.lathe([(0.082, -0.03, 'CharLeatherDark'), (0.087, 0.01, 'CharLeatherDark'), (0.094, 0.015, 'Brass'), (0.095, 0.033, 'Brass'), (0.085, 0.043, 'Brass'), (0.071, 0.036, 'BrassDark')], 14, cup, (False, False))
        s.lathe([(0.072, 0.035, 'GhostBlue'), (0.048, 0.049, 'GhostBlue'), (0, 0.056, 'Frost')], 14, cup, (False, False))
        for x, long, wide in ((-0.022, 0.034, 0.0085), (-0.002, 0.026, 0.0045)):
            a, b = Vector((x - long * 0.5, -long * 0.75, 0.0545)), Vector((x + long * 0.5, long * 0.75, 0.0545))
            s.sweep([cup @ a, cup @ a.lerp(b, 0.5) + out * 0.003, cup @ b], [wide * 0.5, wide, wide * 0.5], 4, 'White', out, 0.4)
        for k in range(4):
            a = k * tau / 4 + 0.78
            s.dot(cup @ Vector((math.cos(a) * 0.0915, math.sin(a) * 0.0915, 0.034)), out, 0.0075, 'BrassDark', 0.6, 5, 1)
    middle = over(0, 0.63, lift(0, 0.63) + 0.03, low)
    s.box(middle, (0.05, 0.03, 0.026), 'BrassDark', 0.006, None, None, 1)
    trail = curve([(-0.08, 0.13, 1.885), (0.07, 0.2, 1.93), (0.21, 0.13, 1.995), (0.235, -0.03, 2.07), (0.13, -0.15, 2.135), (0.02, -0.17, 2.175)], 12)
    reach = [0.0]
    for a, b in zip(trail, trail[1:]): reach.append(reach[-1] + (b - a).length)
    at, k = 0.0, 0
    while at < reach[-1]:
        i = next(j for j, v in enumerate(reach) if v >= at)
        size = mix(0.07, 0.019, (at / reach[-1]) ** 0.8) * (1 + 0.24 * math.sin(k * 2.4 + 0.6))
        puff(s, trail[i] + Vector((0.3 * math.sin(k * 1.9), 0.2 * math.cos(k * 2.3), 0.34 * math.sin(k * 2.7))) * size, size, 'White' if k % 3 else 'Snow', 7 if size > 0.04 else 6, 4)
        at, k = at + size * 1.34, k + 1
    heading = Vector((-1, -0.28, 0.2)).normalized()
    up = Vector((0.12, -0.32, 1)).normalized()
    side = up.cross(heading).normalized()
    up = heading.cross(side)
    place = Matrix((heading, side, up)).transposed().to_4x4()
    biplane(s, Matrix.Translation((-0.115, -0.2, 2.215)) @ place @ Matrix.Scale(1.12, 4))


def noturno(s):
    tan, dark, black = 'KhakiDark', 'OliveDark', 'DrillIron'

    def low(theta): return around(theta, 1.722, 1.716, 1.70, 1.60)
    def lift(theta, t): return 0.046 + 0.022 * (1 - t) + 0.006 * math.sin(math.pi * t)

    s.shell(low, lift, tan, 28, 7, black)

    def lip(u, v):
        theta, a = u * tau, (v + 0.125) * tau
        return over(theta, 1.0, 0.044 + 0.009 * math.cos(a), low) + Vector((0, 0, 0.009 * math.sin(a)))

    s.solid(lip, 28, 4, black)

    def patch(theta, t, wide, tall, tone, turn):
        place = frame(over(theta, t, lift(theta, t) - 0.005, low), dome_normal(theta, t, low)) @ spin('Z', turn)

        def blot(u, v):
            a = u * tau
            r = [0, 0.8, 1.0][round(v * 2)] * (1 + 0.26 * math.sin(3 * a + theta * 5) + 0.14 * math.sin(5 * a + 1))
            x, y = math.cos(a) * wide * r, math.sin(a) * tall * r
            return Vector((x, y, [0.0095, 0.0085, 0.0][round(v * 2)] - (x * x + y * y) * 1.5))
        s.solid(blot, 9, 2, tone, True, place)

    for theta, t, wide, tall, tone, turn in ((-0.72, 0.42, 0.07, 0.042, dark, 30), (0.95, 0.4, 0.075, 0.04, 'ClothBrown', -20), (1.9, 0.38, 0.06, 0.04, dark, 10), (-1.9, 0.44, 0.07, 0.042, 'ClothBrown', 15), (2.75, 0.62, 0.066, 0.038, dark, 0), (-2.7, 0.66, 0.05, 0.034, 'ClothBrown', 25), (0.75, 0.8, 0.05, 0.026, dark, 5), (-0.85, 0.84, 0.046, 0.022, 'ClothBrown', 0), (3.1, 0.3, 0.055, 0.04, 'ClothBrown', 0)): patch(theta, t, wide, tall, tone, turn)
    for side in (-1, 1):
        rail = [over(side * a, 0.83, lift(side * a, 0.83) + 0.008, low) for a in (0.98, 1.2, 1.45, 1.7, 1.95, 2.15)]
        s.sweep(rail, 0.021, 6, black, (0, 0, 1), 1.0, True, 3.5)
        for k in (1, 2, 3): s.box(rail[k] + Vector((side * 0.019, 0, 0)), (0.012, 0.014, 0.03), 'SteelGrayDark', 0)
        cup = frame((side * 0.244, 0.004, 1.572), (side, 0.05, 0.02)) @ spin('Z', 45)
        ring = lambda r, z, c: (r, z, c)
        s.lathe([ring(0.094, 0.0, black), ring(0.1, 0.02, black), ring(0.09, 0.037, black), ring(0.094, 0.042, dark), ring(0.092, 0.066, dark), ring(0.074, 0.083, dark), ring(0.044, 0.086, dark), ring(0.038, 0.08, black), ring(0, 0.08, black)], 13, cup, (True, False))
        s.beam((side * 0.292, 0.0, 1.64), (side * 0.302, 0.0, 1.725), 0.03, 0.014, black, 0.004)
    base = Vector((0.3, 0.052, 1.625))
    s.sweep([base, base + Vector((0.006, 0.004, 0.05))], [0.0125, 0.011], 7, black)
    s.sweep(curve([base + Vector((0.005, 0.004, 0.04)), base + Vector((0.02, 0.012, 0.2)), base + Vector((0.028, 0.04, 0.38)), base + Vector((0.02, 0.09, 0.5))], 2), 0.0062, 4, 'Black')
    s.ball(base + Vector((0.02, 0.09, 0.503)), 0.0145, 'Red', 7, 4)
    front = over(0, 0.8, lift(0, 0.8), low)
    out = dome_normal(0, 0.82, low)
    plate = frame(front + out * 0.004, out)
    s.panel([(-0.036, -0.045), (0.036, -0.045), (0.042, 0.02), (0.024, 0.05), (-0.024, 0.05), (-0.042, 0.02)], 0.014, plate, black, 0.004, 1)
    hinge = front + out * 0.03
    knuckle = Vector((0, -0.335, 1.875))
    s.beam(hinge, knuckle, 0.042, 0.026, 'SteelGrayDark', 0.006, (0, 0, 1), None, 1)
    s.lathe([(0.021, -0.036, black), (0.021, 0.036, black)], 10, Matrix.Translation(hinge) @ spin('Y', 90))
    bar = [Vector((x, -0.335 + 0.16 * x * x * 4, 1.878)) for x in (-0.155, -0.08, 0, 0.08, 0.155)]
    s.sweep(bar, 0.0165, 6, black, (0, 0, 1))
    for x, splay, long in ((-0.172, -20, 1.0), (-0.059, -3, 1.1), (0.059, 3, 1.1), (0.172, 20, 1.0)):
        way = (Matrix.Rotation(math.radians(splay), 3, 'Z') @ Vector((0, -1, 0.1))).normalized()
        tube = frame(Vector((x, -0.318 + 0.5 * x * x, 1.895)), way)
        s.lathe([(0.0, -0.085 * long, 'Black'), (0.03, -0.085 * long, 'Black'), (0.036, -0.074 * long, black), (0.034, -0.046 * long, black), (0.037, 0.02 * long, black), (0.043, 0.024 * long, 'SteelGrayDark'), (0.043, 0.04 * long, 'SteelGrayDark'), (0.053, 0.05 * long, black), (0.055, 0.106 * long, black), (0.0465, 0.108 * long, black), (0.044, 0.096 * long, 'VenomLime'), (0.032, 0.106 * long, 'ToxicLight'), (0.0, 0.113 * long, 'ToxicGlow')], 12, tube, (False, False))
        s.dot(tube @ Vector((-0.014, 0.016, 0.1075 * long)), way, 0.0095, 'White', 0.4, 6, 1)
    pack = over(math.pi, 0.74, lift(math.pi, 0.74), low)
    out = dome_normal(math.pi, 0.74, low)
    turn = frame(pack + out * 0.014, out)
    s.box(turn.translation, (0.13, 0.085, 0.046), dark, 0.012, turn.to_3x3(), None, 1)
    s.box(turn @ Vector((0, 0.03, 0.022)), (0.138, 0.014, 0.01), black, 0, turn.to_3x3())
    face = frame(turn @ Vector((0.0, -0.012, 0.022)), out)
    cat = [(-0.03, -0.018), (-0.016, -0.026), (0.016, -0.026), (0.03, -0.018), (0.033, 0.004), (0.031, 0.028), (0.014, 0.014), (-0.014, 0.014), (-0.031, 0.028), (-0.033, 0.004)]
    s.panel(cat, 0.006, face, 'BruteLight', 0)
    for x in (-0.013, 0.013): s.dot(face @ Vector((x, -0.002, 0.006)), out, (0.0038, 0.0058), 'Black', 0.4, 6, 1)
    s.dot(face @ Vector((0, -0.011, 0.006)), out, (0.0035, 0.0025), 'ClothPink', 0.4, 5, 1)
    strobe = over(2.4, 0.3, lift(2.4, 0.3), low)
    turn = frame(strobe, dome_normal(2.4, 0.3, low))
    s.lathe([(0.027, -0.006, black), (0.027, 0.012, black), (0.02, 0.014, 'CrabRed'), (0.017, 0.028, 'CrabRed'), (0.008, 0.034, 'Red'), (0, 0.035, 'Red')], 9, turn, (False, False))
    chick = frame(over(0.72, 0.56, lift(0.72, 0.56) + 0.002, low), dome_normal(0.72, 0.56, low)) @ spin('Z', 10)
    push = chick.to_3x3() @ Vector((0, 0, 1))
    s.lathe([(0.038, 0, black), (0.038, 0.007, black), (0.033, 0.009, 'Gold'), (0, 0.0125, 'Gold')], 14, chick, (False, False))
    for x in (-0.012, 0.012): s.dot(chick @ Vector((x, 0.007, 0.011)), push, (0.0038, 0.0062), 'Black', 0.4, 6, 1)
    s.sweep([chick @ Vector((x, y, 0.0128)) for x, y in ((-0.018, -0.006), (-0.01, -0.0145), (0, -0.0175), (0.01, -0.0145), (0.018, -0.006))], 0.0026, 4, 'Black', push)


def candle(s, base, up, tall, wide, wax, dark, seed, flame=1.0):
    up = Vector(up).normalized()
    turn = frame(base, up, (0, 1, 0))
    n = 7

    def side(u, v):
        a = u * tau
        rows = [(0, 1.5), (0.1, 1.12), (0.3, 1.0), (0.8, 0.96), (1.0, 1.02), (1.0, 0.72), (0.93, 0.0)]
        t, r = rows[round(v * 6)]
        lip = 0.014 * math.sin(a * 2 + seed) if t > 0.9 and r > 0.5 else 0
        return Vector((math.cos(a) * r * wide, math.sin(a) * r * wide, t * tall + lip))

    s.solid(side, n, 6, lambda u, v: dark if v > 0.68 else wax, True, turn)
    for k in range(2 if wide > 0.0335 else 1):
        a = seed * 1.7 + k * 2.6
        long = tall * (0.35 + 0.3 * abs(math.sin(seed + k * 1.3)))
        run = [turn @ Vector((math.cos(a) * wide * 1.0, math.sin(a) * wide * 1.0, tall * 1.0 - long * q)) for q in (0, 0.4, 0.8, 1.0)]
        s.sweep(run, [wide * 0.28, wide * 0.24, wide * 0.32, wide * 0.18], 4, wax, turn.to_3x3() @ Vector((math.cos(a), math.sin(a), 0)))
    top = turn @ Vector((0, 0, tall * 0.94))
    s.sweep([top, top + up * 0.026], 0.0045, 3, 'Black')
    rise = Vector((0.1 * math.sin(seed * 3), 0.1 * math.cos(seed * 2), 1)).normalized()
    f = 0.021 * flame
    fire = [top + up * 0.012, top + up * 0.018 + rise * f * 0.5, top + up * 0.018 + rise * f * 1.2, top + up * 0.018 + rise * f * 2.1 + Vector((0.004 * math.sin(seed), 0, 0)), top + up * 0.018 + rise * f * 3.1 + Vector((0.009 * math.sin(seed * 1.3), 0, 0)), top + up * 0.018 + rise * f * 4.0]
    s.sweep(fire, [f * 0.2, f * 0.72, f * 1.0, f * 0.8, f * 0.42, f * 0.04], 6, lambda u, v: 'BlossomYellow' if v < 0.38 else 'Fire' if v < 0.78 else 'JumpOrange', (1, 0, 0))


def velas(s):
    wax, dark, iron = 'HullRed', 'Blood', 'DrillIron'

    def low(theta): return hatline(theta, -0.012)
    def melt(theta, t): return 0.034 + 0.012 * (1 - t) + 0.006 * math.sin(theta * 5 + t * 6) * t

    s.shell(low, melt, wax, 22, 4, wax)

    ring = [(0.0, -0.016), (0.052, -0.016), (0.056, -0.008), (0.05, 0.0), (0.05, 0.04), (0.056, 0.048), (0.052, 0.056), (0.0, 0.056)]

    def band(u, v):
        push, rise = ring[round(v * 8) % 8]
        return over(u * tau, 1.0, push, hatline) + Vector((0, 0, rise))

    s.solid(band, 24, 8, lambda u, v: 'SteelGrayDark' if int(v * 8) in (1, 2, 4, 5) else iron)
    for k in range(12):
        theta = (k + 0.5) * tau / 12
        spot = over(theta, 1.0, 0.045, hatline) + Vector((0, 0, 0.045))
        out = Vector((math.sin(theta), -math.cos(theta), 0))
        long = 0.15 if k % 2 else 0.105
        tip = spot + Vector((0, 0, long)) + out * 0.05
        s.sweep([spot - Vector((0, 0, 0.03)), spot + Vector((0, 0, 0.012)) + out * 0.006, spot + Vector((0, 0, long * 0.55)) + out * 0.018, tip], [0.016, 0.021, 0.012, 0.0012], 4, iron, out, 0.75)
        if k % 2 == 0 and k not in (0, 11): s.dot(spot - Vector((0, 0, 0.025)), out, (0.013, 0.017), 'Berry', 0.6, 6, 1)
    for theta, end, wide in ((-0.62, 1.688, 0.017), (-0.42, 1.704, 0.013), (0.5, 1.676, 0.018), (0.98, 1.6, 0.018), (-1.0, 1.62, 0.017), (1.72, 1.585, 0.018), (2.5, 1.575, 0.019), (2.95, 1.6, 0.016), (-1.75, 1.6, 0.018), (-2.6, 1.605, 0.015), (-2.95, 1.565, 0.018)):
        head = hatline(theta) + 0.062
        path = [skin(theta, head + 0.02, 0.03), skin(theta, head - 0.004, 0.05), skin(theta, mix(head, end, 0.4), 0.052), skin(theta, mix(head, end, 0.75), 0.05), skin(theta, end + 0.014, 0.049), skin(theta, end, 0.048)]
        s.sweep(path, [wide * r for r in (1.3, 1.25, 0.9, 0.85, 1.25, 0.55)], 4, wax, dome_normal(theta, 0.9, hatline))
    spots = [(0.0, 0.0, 0.27, 0.04, 0.02), (0.75, 0.42, 0.2, 0.034, 0.1), (-0.8, 0.44, 0.165, 0.036, 0.1), (1.9, 0.5, 0.15, 0.033, 0.16), (-1.85, 0.48, 0.205, 0.033, 0.14), (3.05, 0.5, 0.185, 0.036, 0.14)]
    for k, (theta, t, tall, wide, lean) in enumerate(spots):
        base = over(theta, t, 0.034, low)
        out = Vector((math.sin(theta), -math.cos(theta), 0)) * lean
        candle(s, base, Vector((0, 0, 1)) + out, tall, wide, wax, dark, k * 1.37 + 0.6, 1.25)
    at = frame(over(0, 0.72, 0.075, low) + Vector((0, -0.012, 0.018)), (0, -1, 0.16)) @ Matrix.Scale(1.22, 4)
    push = at.to_3x3().normalized()

    def bone(p):
        q = p.copy()
        if q.y < 0: q.x *= 1 - 0.28 * clamp(-q.y / 0.07)
        return at @ q

    s.ball((0, 0, 0), (0.077, 0.07, 0.07), 'Bone', 12, 8, None, 2.2, (0, 1), lambda p: bone(p))
    s.ball((0, 0, 0), (0.05, 0.03, 0.045), 'Bone', 10, 4, None, 2.8, (0, 1), lambda p: at @ (p + Vector((0, -0.066, 0.016))))
    for side in (-1, 1):
        socket = Vector((side * 0.031, -0.008, 0.064))
        s.dot(at @ socket, push @ Vector((side * 0.28, -0.08, 1)), (0.021, 0.023), 'Black', 0.34, 10, 2, push @ Vector((side * 0.25, 1, 0)))
        s.dot(at @ (socket + Vector((side * 0.001, -0.002, 0.007))), push @ Vector((side * 0.2, 0, 1)), 0.0085, 'Ember', 0.5, 7, 2)
        s.dot(at @ Vector((side * 0.0065, -0.038, 0.063)), push @ Vector((0, 0, 1)), (0.005, 0.0085), 'Black', 0.4, 5, 1, push @ Vector((side * -0.4, 1, 0)))
    for x in (-0.027, -0.0135, 0, 0.0135, 0.027): s.box(at @ Vector((x, -0.082, 0.054 - 6 * x * x)), (0.0135, 0.032, 0.0145), 'CharTeeth', 0, push)
    s.ball((0, 0, 0), (0.079, 0.052, 0.072), wax, 12, 4, None, 2.2, (0, 0.5), lambda p: at @ Vector((p.x * 1.02, p.z + 0.02 + 0.011 * math.cos(p.x * 75 + 0.8), p.y * 1.36)))
    for x, long, wide in ((-0.058, 0.066, 0.013), (0.004, 0.026, 0.0115), (0.064, 0.044, 0.0125)):
        z = math.sqrt(max(0, 0.071 ** 2 - (x * 0.93) ** 2 * 0.8))
        s.sweep([at @ Vector((x, 0.04, z * 0.85)), at @ Vector((x, 0.018, z + 0.002)), at @ Vector((x, 0.03 - long * 0.6, z + 0.005)), at @ Vector((x, 0.03 - long, z + 0.004))], [wide, wide, wide * 0.85, wide * 1.15], 5, wax, push @ Vector((0, 0, 1)))
    candle(s, at @ Vector((0, 0.066, 0.004)), (0, -0.06, 1), 0.125, 0.036, wax, dark, 5.2, 1.35)


makers = {11: tubarao, 12: axolote, 13: polvo, 14: aviador, 15: noturno, 16: velas}
hidden = {11: 2, 12: 0, 13: 1, 14: 1, 15: 1, 16: 1, 17: 0, 18: 1, 19: 1, 20: 1}


def load():
    from COSM_chapeus2b import raposa, valquiria, abajur, navio
    makers.update({17: raposa, 18: valquiria, 19: abajur, 20: navio})


def build(number):
    if number > 16 and len(makers) < 10: load()
    s = Peca()
    makers[number](s)
    obj = s.finish('chapeu%d' % number)
    print('PECA', number, makers[number].__name__, triangles(obj))
    return obj


if __name__ == '__main__':
    reset()
    export('COSM/chapeus2', [build(k) for k in range(11, 21)])
