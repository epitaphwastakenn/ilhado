import sys
from COSM_chapeus_kit import *
from ilhado_blender import reset, export


def table(pairs, v):
    for (a, p), (b, q) in zip(pairs, pairs[1:]):
        if v <= b: return mix(p, q, ease(a, b, v) if b > a else 1)
    return pairs[-1][1]


def line(pairs, v):
    for (a, p), (b, q) in zip(pairs, pairs[1:]):
        if v <= b: return mix(p, q, (v - a) / (b - a))
    return pairs[-1][1]


def bow(s, place, size, color, dark, tails=True):
    def loop(side):
        def point(u, v):
            a = u * tau
            r = line([(0, 0.18), (0.15, 0.3), (0.55, 0.62), (0.8, 0.6), (0.95, 0.36), (1, 0.0)], v)
            return Vector((side * (0.1 + v * 1.0), math.cos(a) * r * 0.42, math.sin(a) * r + v * 0.12)) * size
        s.solid(point, 8, 6, lambda u, v: dark if v < 0.2 else color, True, place)

    loop(1), loop(-1)
    if tails:
        for side in (-1, 1):
            def tail(u, v):
                a = u * tau
                w = mix(0.13, 0.27, v)
                return Vector((side * (0.1 + 0.5 * v) + math.cos(a) * w, 0.02 + 0.08 * math.sin(v * 3) + math.sin(a) * 0.06, -0.1 - 0.85 * v + (0.16 * abs(math.cos(a)) if v > 0.95 else 0) * -1)) * size
            s.solid(tail, 6, 3, dark, True, place, True, True)
    s.solid(lambda u, v: Vector((math.sin(math.pi * v) * math.cos(u * tau) * 0.2, math.sin(math.pi * v) * math.sin(u * tau) * 0.2, math.cos(math.pi * v) * 0.22)) * size, 8, 5, color, True, place)


def cat_ear(s, place, wide, tall, deep, pick, fold=0.0, hinge=0.55):
    outline = [(-1, 0), (-0.9, -0.3), (-0.7, -0.16), (-0.36, 0.26), (0, 0.38), (0.36, 0.26), (0.7, -0.16), (0.9, -0.3), (1, 0), (0.8, 0.55), (0, 1), (-0.8, 0.55)]
    widths = [(0, 0.84), (0.14, 0.98), (0.28, 1.0), (0.42, 0.93), (0.56, 0.79), (0.7, 0.6), (0.82, 0.41), (0.92, 0.24), (0.975, 0.12), (1, 0.0)]
    rows = [0, 0.1, 0.22, 0.34, 0.45, 0.55, 0.65, 0.76, 0.87, 0.96, 1]

    def bend(p):
        start = hinge * tall
        if not fold or p.z <= start: return p
        reach = 0.2 * tall
        angle = min(1, (p.z - start) / reach) * fold
        radius = reach / fold
        rest = max(0, p.z - start - reach)
        out = Vector((0, -math.cos(angle), -math.sin(angle)))
        along = Vector((0, -math.sin(angle), math.cos(angle)))
        return Vector((p.x, -radius * (1 - math.cos(angle)), start + radius * math.sin(angle))) + along * rest - out * p.y

    def point(u, v):
        x, y = outline[round(u * 12) % 12]
        t = rows[round(v * 10)]
        w = line(widths, t) * wide
        d = deep * (0.35 + 0.65 * line(widths, t)) if t < 1 else 0
        return bend(Vector((x * w, y * d - 0.05 * tall * t * t, t * tall)))

    s.solid(point, 12, 10, lambda u, v: pick(int(u * 12), rows[int(v * 10)]), True, place, True, False)
    return lambda x, y, z: place @ bend(Vector((x, y, z)))


def gato(s):
    cream, orange, black = 'CharFur', 'BruteLight', 'ClothBlack'

    def band(u, v):
        phi = mix(-1, 1, v)
        theta, t, a = math.copysign(math.pi / 2, phi), abs(phi), u * tau
        size = math.sqrt(clamp(1 - (max(0, t - 0.93) / 0.07) ** 2)) * mix(1, 0.8, t)
        return over(theta, t, 0.012 + 0.024 * math.sin(a) * size, 1.67) + Vector((0, 0.030 * math.cos(a) * size, 0))

    def inside(i, t): return 2 <= i <= 5 and 0 < t < 0.76
    def calico(i, t): return ('CharBlush' if i in (3, 4) and t < 0.6 else 'PlasterPink') if inside(i, t) else black if t >= 0.55 else cream
    def tabby(i, t): return ('CharBlush' if i in (3, 4) and t < 0.6 else 'PlasterPink') if inside(i, t) else 'BruteDark' if i in (8, 9, 10, 11) and t in (0.22, 0.45, 0.76) else orange

    s.solid(band, 8, 22, lambda u, v: cream if v < 0.5 else orange, True, None, True, True)
    left = Matrix.Translation((-0.152, 0.0, 1.795)) @ spin('Y', -21) @ spin('Z', -22)
    right = Matrix.Translation((0.152, 0.0, 1.795)) @ spin('Y', 23) @ spin('Z', 22)
    a = cat_ear(s, left, 0.142, 0.365, 0.066, calico)
    b = cat_ear(s, right, 0.142, 0.375, 0.066, tabby, 1.75, 0.66)
    for put in (a, b):
        for x, y, z, tx, ty, tz, w in ((-0.058, 0.0, 0.06, -0.082, -0.042, 0.185, 0.024), (0.058, 0.0, 0.06, 0.082, -0.042, 0.185, 0.024), (-0.022, 0.0, 0.05, -0.033, -0.049, 0.232, 0.026), (0.024, -0.002, 0.05, 0.031, -0.055, 0.195, 0.025)):
            s.tuft(put(x, y, z), put(tx, ty, tz), w, 'CharFur', put(0, -0.02, 0) - put(0, 0, 0), 0.5, 5, 4, put(0, -1, 0) - put(0, 0, 0))
    for z in (0.18, 0.22):
        s.ring(a(-0.142 + (z - 0.18) * 0.3, 0.0, z), 0.019, 0.005, 'Gold', 10, 4, left.to_3x3() @ Matrix.Rotation(math.radians(90), 3, 'X'))
    knot = right @ Matrix.Translation((-0.108, -0.07, 0.095)) @ spin('Z', -32) @ spin('Y', -14)
    bow(s, knot, 0.074, 'Red', 'Blood')
    bell = knot @ Matrix.Translation((0, -0.03, -0.03))
    s.ball(bell.translation, 0.027, 'Gold', 12, 8)
    s.ring(bell.translation, 0.0275, 0.0042, 'DrillPaintDark', 12, 4)
    s.ball(bell @ Vector((0, -0.0215, -0.012)), (0.005, 0.008, 0.013), 'Black', 6, 4)


def sapinho(s):
    green, leaf, lime, dark = 'LeafLight', 'LeafMid', 'MeadowGrass', 'PineDark'
    smile = 1.12

    def mouth(theta): return 0.755 - 0.17 * (theta / smile) ** 2 + 0.035 * math.cos(theta * 5.2)
    def wide(theta): return abs((theta + math.pi) % tau - math.pi)

    def lift(theta, t):
        front = 1 - ease(0.7, 1.5, wide(theta))
        return 0.036 + 0.03 * (1 - t) + 0.022 * math.sin(math.pi * clamp(t)) + front * 0.018 * math.exp(-((t - 0.72) / 0.16) ** 2)

    def tone(u, v):
        theta = (u * tau + math.pi) % tau - math.pi
        if abs(theta) < smile and v > mouth(theta): return lime
        return green

    s.shell(hatline, lift, tone, 28, 8)
    points = [over(theta, mouth(theta), lift(theta, mouth(theta)) + 0.001) for theta in (mix(-smile, smile, k / 18) for k in range(19))]
    s.sweep(points, [0.0055 + 0.004 * math.sin(math.pi * k / 18) for k in range(19)], 5, dark)
    for side in (-1, 1):
        end = side * smile
        s.ball(over(end, mouth(end), lift(end, mouth(end))), (0.012, 0.012, 0.012), dark, 7, 5)
        cheek = side * 0.82
        s.dot(over(cheek, 0.8, lift(cheek, 0.8) - 0.004), dome_normal(cheek, 0.8, hatline), (0.036, 0.025), 'CharBlush', 0.5, 10, 2)
        nose = side * 0.12
        s.dot(over(nose, 0.6, lift(nose, 0.6) - 0.001), dome_normal(nose, 0.6, hatline), (0.007, 0.009), dark, 0.5, 6, 2)
        eye = Vector((side * 0.13, -0.08, 1.95))
        s.ball(eye, (0.092, 0.084, 0.09), green, 12, 7)
        ball = eye + Vector((side * 0.006, -0.046, 0.002))
        s.dot(ball, (0, -1, 0), 0.071, 'EyeWhite', 1.0, 14, 5)
        look = Vector((-side * 0.16, -1, 0.02)).normalized()
        s.dot(ball + look * 0.0635, look, (0.041, 0.048), 'EyeBlack', 0.36, 10, 2)
        s.dot(ball + look * 0.0755 + Vector((-0.014, 0, 0.02)), look, 0.0145, 'White', 0.4, 8, 2)
        s.dot(ball + look * 0.0755 + Vector((0.016, 0, -0.018)), look, 0.007, 'White', 0.4, 6, 2)
        lid = [ball + Vector((0, 0.012, 0)) + (Matrix.Rotation(math.radians(mix(-104, 104, k / 12)), 3, 'Y') @ Vector((0, -0.02 * math.cos(math.radians(mix(-90, 90, k / 12))), 0.0725))) for k in range(13)]
        s.sweep(lid, [0.007 + 0.008 * math.sin(math.pi * k / 12) for k in range(13)], 5, leaf)

    def cuff(u, v):
        theta, a = u * tau, (v + 0.125) * tau
        rib = 1 + 0.14 * math.cos(theta * 22)
        return over(theta, 1.0, 0.03 + 0.021 * math.cos(a) * rib) + Vector((0, 0, 0.027 * math.sin(a) * rib))

    s.solid(cuff, 44, 4, lambda u, v: leaf if int(u * 44) % 2 else green)
    for side in (-1, 1):
        middle = side * 1.2
        for offset, drop in ((-0.2, 0.036), (0.0, 0.05), (0.2, 0.036)):
            root, knee = over(middle + offset * 0.3, 0.8, 0.066), over(middle + offset * 0.8, 0.93, 0.078)
            tip = over(middle + offset * 1.25, 1.0, 0.057) - Vector((0, 0, drop))
            s.sweep(curve([root, knee, tip], 2), [0.022, 0.0215, 0.02, 0.0185, 0.018], 5, green)
            s.ball(tip, (0.0265, 0.0265, 0.024), lime, 6, 4)
        s.ball(over(middle, 0.79, 0.058), (0.042, 0.042, 0.03), green, 9, 4, frame((0, 0, 0), dome_normal(middle, 0.79, hatline)).to_3x3())
    for theta, t, size in ((math.pi, 0.42, 0.05), (math.pi - 0.55, 0.68, 0.036), (math.pi + 0.5, 0.74, 0.03), (math.pi + 0.95, 0.5, 0.034), (math.pi - 1.0, 0.45, 0.028)):
        s.dot(over(theta, t, lift(theta, t) - 0.003), dome_normal(theta, t, hatline), size, leaf, 0.24, 10, 2)


capRings = [((0.262, 0.035, 2.150), (0.72, 0.05, -0.7), 0.0), ((0.262, 0.035, 2.160), (0.72, 0.05, -0.6), 0.016), ((0.246, 0.033, 2.196), (0.85, 0.05, -0.3), 0.029), ((0.196, 0.028, 2.226), (0.92, 0.05, 0.35), 0.045), ((0.125, 0.02, 2.200), (0.62, 0.04, 0.78), 0.066), ((0.062, 0.01, 2.130), (0.35, 0.02, 0.93), 0.098), ((0.022, 0.004, 2.050), (0.14, 0, 1), 0.15), ((0.004, 0, 1.975), (0.03, 0, 1), 0.232), ((0, 0, 1.905), (0, 0, 1), 0.325), ((0, 0, 1.838), (0, 0, 1), 0.398), ((0, 0, 1.785), (0, 0, 1), 0.425), ((0, 0, 1.752), (0, 0, 1), 0.415), ((0, 0, 1.746), (0, 0, 1), 0.385)]


def cap_wave(p, a, v):
    k = ease(0.55, 0.85, v)
    return Vector((p.x * (1 + 0.03 * k * math.cos(3 * a + 1)), p.y * (0.96 + 0.03 * k * math.cos(3 * a + 1)), p.z + 0.014 * k * math.cos(2 * a + 0.6) + 0.008 * k * math.cos(5 * a)))


def snail(s, place):
    turn = place.to_3x3()
    body = [Vector(p) for p in ((-0.085, 0, 0.004), (-0.05, 0, 0.009), (0, 0, 0.013), (0.045, 0, 0.016), (0.07, 0, 0.034), (0.08, 0, 0.056), (0.086, 0, 0.066))]
    s.sweep([place @ p for p in body], [0.006, 0.014, 0.019, 0.0195, 0.018, 0.0185, 0.008], 8, 'PlasterPeach', turn @ Vector((0, 0, 1)))
    turns, count = 1.75, 24
    path, radii = [], []
    for k in range(count + 1):
        t = k / count
        a, r = -0.9 + t * turns * tau, mix(0.046, 0.004, t ** 0.85)
        path.append(place @ Vector((-0.012 + math.cos(a) * r, 0.0 + 0.0, 0.058 + math.sin(a) * r)))
        radii.append(mix(0.0175, 0.0115, t))
    s.sweep(path, radii, 6, lambda u, v: 'Stained' if int(v * 24) % 3 else 'GhostBlue', turn @ Vector((0, 1, 0)), 1.35)
    for side in (-1, 1):
        a, b = place @ Vector((0.082, side * 0.009, 0.066)), place @ Vector((0.096, side * 0.021, 0.106))
        s.sweep([a, a.lerp(b, 0.5) + turn @ Vector((0.004, 0, 0)), b], [0.0042, 0.0036, 0.0036], 5, 'PlasterPeach')
        s.ball(b, 0.0105, 'EyeWhite', 8, 6)
        s.dot(b + turn @ Vector((0.0085, side * 0.0015, 0.001)), turn @ Vector((1, side * 0.15, 0.1)), 0.0058, 'EyeBlack', 0.5, 7)


def cogumelo(s):
    tones = [(0.2, 'TimberRed'), (0.42, 'RoofRed'), (0.72, 'CrabRed'), (0.84, 'BruteLight'), (2, 'PlasterPeach')]
    s.hoops(capRings, 28, lambda u, v: next(c for t, c in tones if v < t), False, False, cap_wave)

    def surface(u, v): return hoop(capRings, u, v, cap_wave)

    def normal(u, v):
        n = (surface(u + 0.004, v) - surface(u - 0.004, v)).cross(surface(u, v + 0.004) - surface(u, v - 0.004)).normalized()
        return -n if n.dot(surface(u, v) - Vector((0, 0, 1.75))) < 0 else n

    for u, v, size in ((0.03, 0.66, 0.05), (0.17, 0.735, 0.036), (0.87, 0.74, 0.042), (0.73, 0.65, 0.046), (0.95, 0.52, 0.03), (0.53, 0.7, 0.052), (0.63, 0.77, 0.03), (0.40, 0.76, 0.035), (0.33, 0.62, 0.034), (0.58, 0.51, 0.028), (0.80, 0.45, 0.021), (0.12, 0.44, 0.02), (0.02, 0.8, 0.021), (0.48, 0.36, 0.017), (0.93, 0.33, 0.014)):
        s.dot(surface(u, v) - normal(u, v) * 0.003, normal(u, v), (size, size * 0.88), 'MushroomCream', 0.34, 8, 2)

    def gills(u, v):
        a = u * tau
        ridge = (1 if round(u * 60) % 2 else -1) * math.sin(math.pi * clamp(v * 0.9 + 0.08))
        r, z = mix(0.386, 0.19, v), 1.746 + 0.062 * math.sin(v * math.pi / 2) + 0.009 * ridge
        return cap_wave(Vector((math.sin(a) * r, -math.cos(a) * r, z)), a, 0.92 * (1 - v))

    before = len(s.bm.faces)
    s.grid(gills, 60, 2, lambda u, v: 'MushroomCream' if int(u * 60) % 2 else 'AdobeLight')
    s.bm.faces.ensure_lookup_table()
    s.bm.faces[before].normal_update()
    if s.bm.faces[before].normal.z > 0:
        for face in s.bm.faces[before:]: face.normal_flip()
    s.shell(hatline, lambda theta, t: 0.03 + 0.004 * math.sin(theta * 9) * t, lambda u, v: 'AdobeLight' if v > 0.75 else 'MushroomCream', 30, 4, 'AdobeDark', -0.004, True, 0.3)

    def skirt(u, v):
        theta, a = u * tau, v * tau
        out = 0.5 + 0.5 * math.cos(a)
        ruffle = math.cos(theta * 11) * 0.012 * out
        return over(theta, 0.72 + 0.11 * out, 0.028 + 0.042 * out) + Vector((0, 0, ruffle + 0.007 * math.sin(a)))

    s.solid(skirt, 44, 4, lambda u, v: 'PlasterPeach' if v < 0.25 or v > 0.75 else 'MushroomCream')
    spot, out = surface(0.115, 0.70), normal(0.115, 0.70)
    snail(s, frame(spot - out * 0.004, out, (0, 0, 1)) @ spin('Z', 20))
    for u, v, tall, wide, lean in ((0.64, 0.62, 0.085, 0.045, 0.02), (0.68, 0.72, 0.055, 0.032, -0.02)):
        base, up = surface(u, v), (normal(u, v) + Vector((0, 0, 1.4))).normalized()
        place = frame(base - up * 0.012, up)
        s.lathe([(wide * 0.36, 0, 'MushroomCream'), (wide * 0.28, tall * 0.5, 'MushroomCream'), (wide * 0.3, tall * 0.8, 'MushroomCream')], 8, place, (False, False))
        s.lathe([(wide * 0.3, tall * 0.74, 'AdobeLight'), (wide * 0.95, tall * 0.7, 'AdobeLight'), (wide, tall * 0.8, 'BruteLight'), (wide * 0.82, tall * 1.0, 'CrabRed'), (wide * 0.45, tall * 1.16, 'CrabRed'), (0, tall * 1.22, 'RoofRed')], 11, place, (False, False))


def patinho(s):
    yellow = 'Gold'
    lift = Vector((0, 0.025, 1.975))
    at = Matrix.Translation(lift) @ spin('Z', 0) @ spin('X', 4)

    def body(q): q.ball((0, 0.01, 0), (0.128, 0.165, 0.098), yellow, 24, 16, None, 2.2)
    def breast(q): q.ball((0, -0.07, 0.018), (0.108, 0.1, 0.098), yellow, 20, 14)
    def tail(q): q.sweep([(0, 0.1, 0.02), (0, 0.16, 0.055), (0, 0.205, 0.105), (0, 0.215, 0.135)], [0.075, 0.062, 0.034, 0.012], 14, yellow, (0, 0, 1), 0.7)
    def neck(q): q.sweep([(0, -0.055, 0.04), (0, -0.07, 0.1), (0, -0.08, 0.16)], [0.086, 0.07, 0.07], 16, yellow, (0, 1, 0))
    def head(q): q.ball((0, -0.088, 0.182), (0.092, 0.092, 0.086), yellow, 24, 16)

    s.organic([body, breast, tail, neck, head], 588, yellow, 0.009, 8, at)
    for side in (-1, 1):
        for k, (y0, z0, y1, z1, w) in enumerate(((-0.055, 0.01, 0.1, 0.055, 0.042), (-0.045, -0.026, 0.08, 0.006, 0.034))):
            x = side * (0.128 + 0.005 * k)
            path = [at @ Vector((x - side * 0.016, y0, z0)), at @ Vector((x + side * 0.002, mix(y0, y1, 0.45), mix(z0, z1, 0.3))), at @ Vector((x - side * 0.012, mix(y0, y1, 0.8), mix(z0, z1, 0.7))), at @ Vector((x - side * 0.03, y1, z1 + 0.01))]
            s.sweep(curve(path, 2), [w * r for r in (0.55, 0.95, 1.05, 1.05, 0.9, 0.6, 0.12)], 6, 'MechaYellow' if k == 1 else 'BlossomYellow', (side, 0, 0), 0.42)
        eye = at @ Vector((side * 0.05, -0.155, 0.202))
        out = Vector((side * 0.62, -0.8, 0.12)).normalized()
        s.dot(eye - out * 0.002, out, (0.0165, 0.0215), 'EyeBlack', 0.5, 12, 4)
        s.dot(eye + out * 0.0065 + Vector((0.004, 0, 0.008)), out, 0.006, 'White', 0.45, 8)
        cheek = at @ Vector((side * 0.076, -0.142, 0.163))
        s.dot(cheek - Vector((side * 0.003, 0, 0)), Vector((side * 0.85, -0.55, -0.1)), (0.017, 0.012), 'BruteLight', 0.35, 10)

    def bill(top):
        def point(u, v):
            a, t = u * tau, v
            r = line([(0, 0.74), (0.2, 0.7), (0.4, 0.78), (0.6, 0.96), (0.8, 0.96), (1, 0)], t if t < 0.99 else 1)
            x, y = math.cos(a) * r * (0.056 if top else 0.046), -0.150 - t * (0.102 if top else 0.086)
            up = math.sin(a) > 0
            thick = math.sin(a) * r * ((0.03 * (1 - 0.6 * t) if up else 0.004) if top else (0.003 if up else 0.016))
            curl = 0.03 * t * t + 5.2 * x * x
            return at @ Vector((x, y, (0.168 if top else 0.162) + thick + curl))
        s.solid(point, 11, 5, 'JumpOrange' if top else 'BruteDark', True, None, True)

    bill(True), bill(False)
    foams = []
    for k in range(12):
        theta, size = k * tau / 12 + 0.2, 0.054 + 0.013 * math.sin(k * 4.1 + 1)
        foams.append((*over(theta, 0.58 + 0.04 * math.sin(k * 2.7), size * 0.55, 1.72), size))
    for k in range(7):
        theta = k * tau / 7 + 0.5
        foams.append((math.sin(theta) * 0.122, 0.018 - math.cos(theta) * 0.142, 1.898 + 0.012 * math.sin(k * 2.3), 0.05 + 0.01 * math.sin(k * 3.3)))
    for theta, t, size in ((1.05, 0.8, 0.034), (-0.6, 0.78, 0.036), (2.4, 0.8, 0.034)): foams.append((*over(theta, t, size * 0.88, 1.72), size))
    for k, (x, y, z, r) in enumerate(foams): s.ball((x, y, z), (r, r, r * 0.92), 'White' if k % 3 else 'Snow', 8, 3, None, 2.0, (0, 0.7))
    top = at @ Vector((0.012, -0.075, 0.262))
    for x, y, z, r in ((0, 0, 0, 0.034), (0.028, 0.012, -0.008, 0.024), (-0.026, 0.008, -0.01, 0.025), (0.004, -0.024, -0.008, 0.022), (-0.004, 0.008, 0.028, 0.021)): s.ball(top + Vector((x, y, z)), r, 'White', 7, 3, None, 2.0, (0, 0.7))
    for x, y, z, r in ((0.215, -0.1, 1.99, 0.026), (0.245, -0.06, 2.06, 0.015), (-0.2, 0.06, 2.03, 0.02)):
        s.ball((x, y, z), r, 'Frost', 8, 4)
        s.dot((x - r * 0.45, y - r * 0.72, z + r * 0.45), (-0.45, -0.75, 0.45), r * 0.24, 'White', 0.4, 7)


def boina(s):
    maroon, deep, wine = 'Velvet', 'DeepMaw', 'TimberRedDark'

    def base(theta): return hatline(theta, 0.004)

    def band(u, v):
        theta, a = u * tau, v * tau
        return over(theta, 1.0, 0.018 + 0.017 * power(math.cos(a), 5), base) + Vector((0, 0, 0.018 + 0.021 * power(math.sin(a), 5)))

    s.solid(band, 28, 5, lambda u, v: 'CharLeatherDark' if int(v * 5) in (1, 3) else 'Leather')
    side = -1

    def cloth(u, v):
        theta = u * tau
        ground = over(theta, 1.0, 0.03, base) + Vector((0, 0, 0.034))
        out = Vector((math.sin(theta), -math.cos(theta), 0))
        lean = clamp(0.5 + 0.5 * out.x * side + 0.12 * out.y)
        reach = mix(0.03, 0.118, ease(0.25, 1, lean))
        rise = mix(0.135, 0.012, ease(0.1, 0.95, lean)) + 0.06 * clamp(-out.y) ** 2 * (1 - ease(0.55, 0.95, lean))
        fold = 0.011 * math.sin(theta * 7 + 1.2) * (0.3 + lean) + 0.006 * math.sin(theta * 13)
        rim = ground + out * (reach + fold) + Vector((0, 0, rise - 0.05 * ease(0.6, 1, lean)))
        low = ground + out * (reach * 0.72) + Vector((0, 0, rise * 0.35 - 0.055 * ease(0.6, 1, lean)))
        center = Vector((side * 0.055, 0.02, 1.952))
        if v <= 0.2: return ground.lerp(low, v / 0.2)
        if v <= 0.4: return low.lerp(rim, (v - 0.2) / 0.2) + (out * 0.022 - Vector((0, 0, 0.012))) * math.sin(math.pi * (v - 0.2) / 0.2)
        t = (v - 0.4) / 0.6
        p = rim.lerp(center, t)
        return p + Vector((0, 0, (0.05 * math.sin(math.pi * min(1, t * 1.25) ** 0.62) if t < 0.8 else 0) + 0.012 * (1 - t) * math.sin(theta * 7 + 1.2) * t * 2))

    s.solid(cloth, 32, 15, lambda u, v: wine if v < 0.2 else maroon)
    s.ball((side * 0.055, 0.02, 1.957), (0.02, 0.02, 0.013), wine, 9, 6)
    ribbons = over(math.pi, 1.0, 0.036, base) + Vector((0, 0, 0.016))
    for x, tall, turn in ((-0.02, 0.15, -9), (0.02, 0.125, 11)):
        def strip(u, v):
            a = u * tau
            return ribbons + Vector((x + math.sin(math.radians(turn)) * v * tall + math.cos(a) * mix(0.013, 0.019, v), 0.012 + 0.022 * math.sin(v * 3.4) + math.sin(a) * 0.004, -v * tall + (0.014 * math.cos(a) if v > 0.99 else 0)))
        s.solid(strip, 6, 5, 'Black', True, None, True, True)
    s.box(ribbons + Vector((0, 0.008, 0)), (0.062, 0.02, 0.026), 'Black', 0.006)
    theta = 0.62
    spot = over(theta, 1.0, 0.05, base) + Vector((0, 0, 0.082))
    out = (dome_normal(theta, 0.9, base) - Vector((0, 0, 0.1))).normalized()
    badge = frame(spot + out * 0.014, out) @ Matrix.Scale(1.22, 4)
    crest = [(0, -0.062), (0.026, -0.05), (0.045, -0.026), (0.05, 0.004), (0.048, 0.036), (0.026, 0.044), (0, 0.054), (-0.026, 0.044), (-0.048, 0.036), (-0.05, 0.004), (-0.045, -0.026), (-0.026, -0.05)]
    s.panel([(x * 1.14, y * 1.14) for x, y in crest], 0.012, badge @ move(0, 0, -0.006), 'Gold', 0.004)
    s.panel([(x * 0.9, y * 0.9) for x, y in crest], 0.005, badge @ move(0, 0, 0.005), 'ClothNavy', 0.002, 1)
    s.sweep([badge @ Vector(p) for p in ((0.004, -0.034, 0.011), (-0.003, -0.012, 0.0125), (0.002, 0.012, 0.0125))], [0.0055, 0.004, 0.0035], 6, 'Gold')
    for angle, size in ((90, 0.024), (38, 0.029), (142, 0.029), (-8, 0.026), (188, 0.026)):
        a = math.radians(angle)
        top = Vector((0.002, 0.012, 0.0125))
        tip = top + Vector((math.cos(a) * size, math.sin(a) * size - (0.008 if angle != 90 else 0), 0))
        s.tuft(badge @ top, badge @ tip, 0.0072, 'Gold', badge.to_3x3() @ Vector((0, 0.007 if angle != 90 else 0, 0.002)), 0.5, 5, 3, badge.to_3x3() @ Vector((0, 0, 1)))
    for y, w in ((-0.036, 0.03), (-0.046, 0.021)):
        s.sweep([badge @ Vector((mix(-w, w, k / 8), y + 0.0035 * math.sin(k * 1.57), 0.011)) for k in range(9)], 0.0032, 5, 'GlacierIce')
    for side_ in (-1, 1):
        for k in range(4):
            a = math.radians(-62 + k * 33)
            root = Vector((side_ * math.cos(a) * 0.058, math.sin(a) * 0.066, 0.002))
            s.tuft(badge @ root, badge @ (root + Vector((side_ * math.cos(a + 0.9) * 0.034, math.sin(a + 0.9) * 0.034, 0.003))), 0.0105, 'Brass', badge.to_3x3() @ Vector((side_ * 0.004, 0, 0.003)), 0.5, 5, 3, badge.to_3x3() @ Vector((0, 0, 1)))
    root = badge @ Vector((0, 0.03, -0.004))
    push = (badge.to_3x3() @ Vector((0, 0, 1))).normalized()
    for x, y, z, w, tone in ((0, 0.004, 0.27, 0.026, 'CharLace'), (-0.03, 0.012, 0.24, 0.024, 'White'), (0.03, 0.012, 0.236, 0.024, 'White'), (-0.012, 0.034, 0.25, 0.024, 'White'), (0.016, 0.036, 0.246, 0.024, 'CharLace'), (-0.054, 0.024, 0.185, 0.02, 'CharLace'), (0.054, 0.024, 0.18, 0.02, 'CharLace')):
        tip = root + Vector((x * 1.2, y - 0.012, z))
        path = [root.lerp(tip, t / 6) + Vector((x * 0.9 * math.sin(math.pi * t / 6), 0, 0)) + push * 0.034 * math.sin(math.pi * min(1, t / 6 + 0.12)) for t in range(7)]
        s.sweep(path, [w * r for r in (0.35, 0.72, 0.98, 1.06, 0.98, 0.7, 0.12)], 5, lambda u, v, tone=tone: 'Red' if v > 0.5 else tone, (0, 1, 0), 0.7)


def capacete(s):
    olive, dark, light = 'ClothOlive', 'OliveDark', 'OliveLight'

    def low(theta): return around(theta, 1.708, 1.692, 1.636, 1.6)

    def lift(theta, t): return 0.042 + 0.022 * (1 - t) + 0.024 * ease(0.84, 1, t)

    s.shell(low, lift, lambda u, v: dark if v > 0.88 else olive, 28, 8)

    def lip(u, v):
        theta, a = u * tau, (v + 0.125) * tau
        return over(theta, 1.0, 0.064 + 0.0085 * math.cos(a), low) + Vector((0, 0, 0.0085 * math.sin(a)))

    s.solid(lip, 28, 4, light)

    def inside(u, v): return over(u * tau, mix(1.0, 0.8, v), 0.06 - 0.066 * v, low)

    before = len(s.bm.faces)
    s.grid(inside, 28, 1, 'CharLeatherDark', True, False)
    s.bm.faces.ensure_lookup_table()
    s.bm.faces[before].normal_update()
    if s.bm.faces[before].normal.z > 0:
        for face in s.bm.faces[before:]: face.normal_flip()

    def strap(u, v):
        theta, a = u * tau, (v + 0.125) * tau
        t = 0.735 + 0.052 * (math.sin(a) * 1.41)
        return over(theta, t, lift(theta, t) + 0.002 + 0.0075 * math.cos(a), low)

    s.solid(strap, 28, 4, 'KhakiDark')
    for theta, t, wide, tall, tone, turn in ((0.05, 0.46, 0.066, 0.042, light, 10), (-0.62, 0.52, 0.056, 0.034, dark, 40), (-1.55, 0.46, 0.06, 0.042, light, -15), (2.4, 0.5, 0.056, 0.036, dark, 30), (-2.4, 0.5, 0.06, 0.036, dark, 0), (3.1, 0.44, 0.066, 0.042, light, 15), (0.42, 0.885, 0.04, 0.017, light, 0), (2.8, 0.885, 0.05, 0.018, light, 0)):
        place = frame(over(theta, t, lift(theta, t) - 0.006, low), dome_normal(theta, t, low)) @ spin('Z', turn)

        def patch(u, v):
            a = u * tau
            r = [0, 0.8, 1.0][round(v * 2)] * (1 + 0.24 * math.sin(3 * a + theta * 5) + 0.12 * math.sin(5 * a + 1))
            x, y = math.cos(a) * wide * r, math.sin(a) * tall * r
            return Vector((x, y, [0.0125, 0.0112, 0.0][round(v * 2)] - (x * x + y * y) * 1.5))
        s.solid(patch, 9, 2, tone, True, place)

    def leaf(theta, t, tall, wide, tone, back, twist, tilt, droop=0.02):
        base = over(theta, t, lift(theta, t) + 0.004, low)
        out = dome_normal(theta, t, low)
        side = Vector((math.cos(theta), math.sin(theta), 0))
        up = (Vector((0, 0, 1)) + side * twist + out * tilt).normalized()
        s.leaf(base - up * 0.02, base + up * tall + out * tilt * 0.02, wide, tone, back, droop, 0.32, 4, side - up * side.dot(up))

    greens = [('LeafMid', 'LeafDark'), ('LeafDark', 'PineDark'), ('MossGreen', 'LeafDark'), ('PineMid', 'PineDark'), ('LeafLight', 'LeafMid')]
    for k, (theta, twist, tall, wide, tilt) in enumerate(((-0.98, -0.85, 0.17, 0.092, 0.6), (-0.8, -0.2, 0.215, 0.105, 0.3), (-0.58, 0.45, 0.165, 0.09, 0.5), (0.98, 0.8, 0.165, 0.09, 0.6), (0.8, 0.1, 0.2, 0.1, 0.35), (0.6, -0.5, 0.15, 0.084, 0.6), (1.85, 0.25, 0.185, 0.1, 0.45), (-1.85, 0.25, 0.19, 0.1, 0.5), (2.8, 0.5, 0.17, 0.092, 0.5), (3.05, -0.05, 0.21, 0.104, 0.3), (-2.9, -0.6, 0.165, 0.09, 0.55))):
        tone, back = greens[k * 3 % 5]
        leaf(theta, 0.735, tall, wide, tone, back, twist, tilt)
    wood, bark = 'BarkLight', 'BarkDark'
    for side in (-1, 1):
        root = over(side * 1.32, 0.735, 0.05, low)
        main = curve([root - Vector((0, 0, 0.03)), root + Vector((side * 0.05, 0.0, 0.1)), root + Vector((side * 0.075, 0.015, 0.21)), root + Vector((side * 0.125, 0.0, 0.31))], 2)
        s.sweep(main, [0.0155, 0.015, 0.0135, 0.0125, 0.011, 0.009, 0.005], 5, bark)
        for at, dx, dy, dz, w in ((2, -0.055, -0.02, 0.085, 0.009), (3, 0.075, -0.01, 0.06, 0.009), (4, -0.05, 0.01, 0.075, 0.0075)):
            a = main[at]
            tip = a + Vector((side * dx, dy, dz))
            s.sweep([a, a.lerp(tip, 0.5) + Vector((side * dx * 0.2, 0, -0.008)), tip], [w, w * 0.8, w * 0.4], 4, bark)
            s.leaf(tip - Vector((0, 0, 0.006)), tip + Vector((side * dx * 0.55, -0.025, 0.05)), 0.042, greens[(at + (side > 0)) % 5][0], greens[(at + (side > 0)) % 5][1], 0.012, 0.3, 3, (0.4, 0.9, 0.1))
        tip = main[-1]
        s.leaf(tip - Vector((0, 0, 0.01)), tip + Vector((side * 0.03, -0.02, 0.07)), 0.046, 'LeafLight', 'LeafMid', 0.01, 0.3, 3, (0.7, 0.7, 0))
    nest = Vector((0.0, -0.02, 1.935))
    for k, (r, z, w, tone) in enumerate(((0.082, 0.0, 0.02, 'BarkDark'), (0.095, 0.02, 0.019, 'DryBush'), (0.09, 0.04, 0.016, 'BarkLight'))):
        s.sweep([nest + Vector((math.cos(a) * r * (1 + 0.05 * math.sin(3 * a + k)), math.sin(a) * r, z + 0.006 * math.sin(4 * a + k * 2))) for a in (j * tau / 12 for j in range(13))], w, 4, tone)
    for k in range(5):
        a = k * 2.4
        base = nest + Vector((math.cos(a) * 0.09, math.sin(a) * 0.09, 0.03))
        s.sweep([base, base + Vector((math.cos(a + 0.9) * 0.055, math.sin(a + 0.9) * 0.055, 0.012 + 0.012 * math.sin(k * 3)))], [0.0045, 0.002], 4, 'Hay' if k % 2 else 'DryBush')
    s.ball(nest + Vector((0, 0, 0.022)), (0.085, 0.085, 0.012), 'BarkDark', 10, 3, None, 2.0, (0, 0.5))
    bird = Matrix.Translation(nest + Vector((0.0, 0.004, 0.088))) @ spin('Z', -14)

    def feathers(p):
        q = p.copy()
        if q.y > 0: q.z += q.y * 0.35
        return bird @ q

    def tone(u, v):
        a = u * tau
        front = -math.sin(a)
        return 'BruteLight' if front > 0.35 and 0.42 < v < 0.95 else 'Marble' if front > 0.35 and 0.3 < v < 0.42 else 'ClothBlue'

    s.ball((0, 0, 0), (0.067, 0.073, 0.074), tone, 12, 8, None, 2.0, (0, 1), feathers)
    for side in (-1, 1):
        s.sweep([bird @ Vector(p) for p in ((side * 0.062, -0.022, 0.006), (side * 0.073, 0.012, -0.004), (side * 0.062, 0.05, 0.004), (side * 0.045, 0.085, 0.02))], [0.014, 0.03, 0.024, 0.005], 6, 'ClothNavy', (side, 0, 0), 0.4)
        eye = bird @ Vector((side * 0.031, -0.062, 0.026))
        s.dot(eye, bird.to_3x3() @ Vector((side * 0.45, -0.85, 0.25)), 0.0115, 'EyeBlack', 0.6, 9)
        s.dot(eye + bird.to_3x3() @ Vector((side * 0.001, -0.0068, 0.0045)), bird.to_3x3() @ Vector((side * 0.45, -0.85, 0.25)), 0.0042, 'White', 0.5, 6, 2)
    s.sweep([bird @ Vector(p) for p in ((0, -0.064, 0.012), (0, -0.085, 0.01), (0, -0.105, 0.004))], [0.0145, 0.0095, 0.001], 6, 'Gold')
    s.sweep([bird @ Vector(p) for p in ((0, 0.06, 0.02), (0, 0.1, 0.05), (0, 0.135, 0.088))], [0.02, 0.021, 0.014], 6, 'ClothNavy', (0, 0, 1), 0.35)
    for k, x in enumerate((-0.008, 0.004, 0.014)): s.tuft(bird @ Vector((x * 0.5, -0.004, 0.068)), bird @ Vector((x * 1.4, 0.02 + 0.006 * k, 0.1 - 0.004 * k)), 0.0065, 'ClothBlue', (0, 0, 0), 0.6, 4, 3)
    for side in (-1, 1):
        top = over(side * 1.12, 1.0, 0.035, low)
        s.sweep(curve([top + Vector((0, 0, 0.02)), top + Vector((side * 0.004, -0.006, -0.03)), top + Vector((side * 0.012, -0.016, -0.075 if side > 0 else -0.05))], 2), 0.0115, 4, 'CharLeatherDark', (side, 0, 0), 0.4)
        end = top + Vector((side * 0.012, -0.016, -0.075 if side > 0 else -0.05))
        s.box(end, (0.008, 0.03, 0.022), 'CharBrass', 0.003, None, None, 1)


def horn_path(side): return curve([(side * 0.118, -0.075, 1.775), (side * 0.185, -0.105, 1.875), (side * 0.292, -0.075, 1.935), (side * 0.372, 0.0, 2.02), (side * 0.375, 0.05, 2.135), (side * 0.305, 0.045, 2.235), (side * 0.225, -0.005, 2.3), (side * 0.185, -0.055, 2.36)], 4)


def chifres(s):
    tones = [(0.1, 'DrillIron'), (0.42, 'Black'), (0.54, 'BossReserved06'), (0.66, 'AlienShell'), (0.78, 'LichPurple'), (0.86, 'FleaDark'), (2, 'Magic')]
    for side in (-1, 1):
        path = horn_path(side)
        last = len(path) - 1
        fine, radii = [], []
        for k in range(last + 1):
            t = k / last
            body = 0.066 * (1 - t) ** 0.72 + 0.002
            ridge = (0.9 if k % 2 else 1.09) if 1 < k < 17 else 1.0
            fine.append(path[k])
            radii.append(body * ridge)
        s.sweep(fine, radii, 10, lambda u, v: next(c for t, c in tones if v < t), (0, -1, 0), 1.0, True, 2.0, 0.6 * side)
        base, out = path[1], (path[2] - path[0]).normalized()
        for k in range(8):
            a = k * tau / 8 + 0.2
            turn = frame(base, out)
            root = turn @ Vector((math.cos(a) * 0.05, math.sin(a) * 0.05, -0.006))
            tip = turn @ Vector((math.cos(a) * 0.09, math.sin(a) * 0.09, 0.07 + 0.016 * math.sin(k * 2.2)))
            s.tuft(root, tip, 0.031, 'BasaltDark' if k % 2 else 'SlateDark', out * 0.004, 0.5, 5, 3, out)
        for k, w in ((9, 1.16), (11, 1.16)) if side > 0 else ((10, 1.16),):
            along = (path[k + 1] - path[k - 1]).normalized()
            turn = frame(path[k], along).to_3x3()
            r = 0.066 * (1 - k / last) ** 0.72 * w
            points = [path[k] + turn @ Vector((math.cos(a) * r, math.sin(a) * r, 0)) for a in (j * tau / 14 for j in range(14))]
            s.tube(points, 0.0095, 5, 'Gold', True, 1.0, True, along)
        glow = [(3, 0.4), (4, 0.15), (5, 0.42), (6, 0.12), (7, 0.36), (8, 0.2)]
        crack = []
        for k, a in glow:
            along = (path[k + 1] - path[k - 1]).normalized()
            front = (Vector((0, -1, 0.15)) - along * along.dot(Vector((0, -1, 0.15)))).normalized()
            across = along.cross(front)
            r = 0.066 * (1 - k / last) ** 0.72 * (0.9 if k % 2 else 1.09)
            crack.append(path[k] + (front * math.cos(a - 0.28) + across * math.sin((a - 0.28) * 2)) * (r + 0.0005))
        s.sweep(crack, [0.001, 0.0065, 0.0055, 0.007, 0.005, 0.001], 5, 'Magic', (0, -1, 0), 0.8)
    hang = horn_path(-1)[13]
    r = 0.066 * (1 - 13 / 28) ** 0.72
    top = hang + Vector((0, 0, -r - 0.004))
    for k in range(4):
        turn = Matrix.Rotation(math.radians(90 if k % 2 else 0), 3, 'Z') @ Matrix.Rotation(math.radians(90), 3, 'X')
        points = [top + Vector((0, 0, -0.012 - k * 0.026)) + turn @ Vector((math.cos(a) * 0.0105, math.sin(a) * 0.0165, 0)) for a in (j * tau / 8 for j in range(8))]
        s.tube(points, 0.0042, 4, 'SteelGrayLight', True)
    skull_at = top + Vector((0, -0.002, -0.143))
    s.ball(skull_at, (0.033, 0.034, 0.031), 'Bone', 11, 7)
    s.box(skull_at + Vector((0, -0.008, -0.028)), (0.036, 0.036, 0.024), 'Bone', 0.006, None, None, 1)
    for side in (-1, 1): s.dot(skull_at + Vector((side * 0.0135, -0.0295, -0.002)), (side * 0.3, -1, 0), (0.0095, 0.0105), 'Black', 0.4, 8, 2)
    s.dot(skull_at + Vector((0, -0.033, -0.015)), (0, -1, 0), (0.0035, 0.006), 'Black', 0.4, 5, 2)
    for x in (-0.0095, 0, 0.0095): s.box(skull_at + Vector((x, -0.0265, -0.036)), (0.0022, 0.002, 0.012), 'BasaltDark', 0)


def aureola(s):
    center = Vector((0, 0.13, 2.125))
    tilt = Matrix.Rotation(math.radians(9), 3, 'Y') @ Matrix.Rotation(math.radians(50), 3, 'X')
    radius = 0.24

    def spot(angle, out=0.0, up=0.0): return center + tilt @ Vector((math.cos(angle) * (radius + out), math.sin(angle) * (radius + out), up))

    def arc(first, last, steps, tones, jagged, wide=0.027, thick=0.0165):
        sides = 10

        def point(u, v):
            a, b = mix(first, last, v), (u + 0.05) * tau
            slip = 0.0
            if jagged[0] and v == 0: slip = 0.05 * math.sin(u * tau * 3 + 1) + 0.03 * math.sin(u * tau * 5)
            if jagged[1] and v == 1: slip = 0.05 * math.sin(u * tau * 3 + 2) + 0.03 * math.sin(u * tau * 5 + 1)
            return spot(a + slip, power(math.cos(b), 3.6) * wide, power(math.sin(b), 3.6) * thick)
        s.solid(point, sides, steps, tones, True, None, True, True)

    breach = math.radians(6)
    first, last = breach + math.radians(24), breach + math.radians(336)

    def tone(u, v):
        if v in (0.0, 1.0): return 'DrillHot'
        if v < 0.07 or v > 0.74: return 'Soot'
        if v < 0.1 or v > 0.68: return 'BasaltDark'
        if v < 0.13 or v > 0.63: return 'BrassDark'
        if v < 0.16 or v > 0.58: return 'Brass'
        return 'Gold'

    arc(first, last, 42, tone, (True, True))
    for angle, out, up, size, tone_ in ((-14, 0.012, 0.012, 0.024, 'Soot'), (-3, -0.012, -0.02, 0.017, 'BasaltDark'), (8, 0.024, -0.006, 0.02, 'Soot'), (15, -0.004, 0.024, 0.0115, 'BrassDark')):
        a = breach + math.radians(angle)
        at = spot(a, out, up)
        turn = tilt @ Matrix.Rotation(a + angle, 3, 'Z') @ Matrix.Rotation(angle * 0.7, 3, 'X')
        rocks = [(1, 0.1, 0), (0.25, 0.95, 0.2), (-0.85, 0.35, -0.1), (-0.5, -0.8, 0.15), (0.55, -0.75, -0.1)]
        ring = [at + turn @ Vector(p) * size for p in rocks]
        high, low = at + turn @ Vector((0.1, 0, 0.85)) * size, at + turn @ Vector((-0.1, 0.1, -0.85)) * size

        def shard(u, v): return high if v == 0 else low if v == 1 else ring[round(u * 5) % 5]
        s.solid(shard, 5, 2, lambda u, v, tone_=tone_: 'DrillHot' if int(u * 5) == 2 else 'HotSpark' if int(u * 5) == 1 and v < 0.5 else tone_)
    count = 13
    for k in range(count):
        t = 0.185 + 0.365 * k / (count - 1)
        a = mix(first, last, t)
        tall = 0.135 if k % 2 == 0 else 0.075
        tall *= 1 - 0.4 * abs(k - 6) / 6
        turn = Matrix.Rotation(a, 3, 'Z')
        root, tip = spot(a, 0.018), spot(a, 0.018 + tall)
        side = tilt @ turn @ Vector((0, 1, 0))
        s.sweep([root, root.lerp(tip, 0.28), tip], [0.015, 0.018, 0.0008], 4, 'Coin' if k % 2 == 0 else 'Gold', side, 1.0)
    for t, tall in ((0.6, 0.062), (0.66, 0.04), (0.72, 0.055), (0.79, 0.034), (0.86, 0.05), (0.92, 0.036), (0.05, 0.046), (0.115, 0.06)):
        a = mix(first, last, t)
        root, tip = spot(a, 0.016), spot(a + 0.09, 0.018 + tall, 0.006)
        s.sweep([root, root.lerp(tip, 0.4), tip], [0.0125, 0.011, 0.002], 4, 'BasaltDark' if t > 0.65 or t < 0.1 else 'BrassDark', (0, 0, 1), 1.0)
    for start, wander in ((0.012, 1), (0.988, -1)):
        for lane, reach in ((0.5, 0.1), (-0.4, 0.15)):
            points = []
            for k in range(7):
                a = mix(first, last, start + wander * reach * k / 6)
                b = lane + (0.32 if k % 2 else -0.32)
                points.append(spot(a, b * 0.024, 0.0166))
            s.sweep(points, [0.0052, 0.005, 0.0045, 0.004, 0.0035, 0.0025, 0.0005], 4, lambda u, v: 'DrillHot' if v < 0.6 else 'Ember', tilt @ Vector((0, 0, 1)), 0.7)
    for t, tall, w in ((0.93, 0.12, 0.0125), (0.875, 0.07, 0.01), (0.975, 0.075, 0.0105), (0.035, 0.1, 0.0115)):
        top = spot(mix(first, last, t), 0.004, -0.008)
        path = [top + Vector((0, 0, -tall * q)) for q in (0, 0.2, 0.5, 0.8, 0.92, 1.0)]
        s.sweep(path, [w * q for q in (1.7, 0.95, 0.6, 0.95, 1.05, 0.3)], 7, 'Soot', (0, 1, 0))


def samurai(s):
    navy, black, gold, red = 'ClothNavy', 'DrillIron', 'Gold', 'HullRed'

    def low(theta): return around(theta, 1.722, 1.706, 1.672, 1.64)

    def lift(theta, t): return 0.045 + 0.04 * (1 - t) ** 1.2 + 0.006 * math.sin(math.pi * t)

    def bowl(theta, t):
        ridge = 0.0085 if round(theta / tau * 40) % 4 == 0 else 0.0
        return lift(theta, t) + ridge * ease(0.08, 0.3, t)

    def lacquer(u, v): return gold if v > 0.84 else navy

    s.shell(low, bowl, lacquer, 40, 5, black)
    for k in range(8):
        theta = (k + 0.5) * tau / 8
        s.dot(over(theta, 0.74, lift(theta, 0.74) - 0.001, low), dome_normal(theta, 0.74, low), 0.0095, gold, 0.6, 5, 2)
    s.lathe([(0.07, -0.02, gold), (0.062, 0.0, gold), (0.046, 0.007, gold), (0.044, 0.018, red), (0.028, 0.026, gold), (0.02, 0.042, gold), (0.0, 0.05, gold)], 12, Matrix.Translation((0, 0.008, crown + 0.092)), (False, False))

    def visor(u, v):
        a = v * tau
        theta = mix(-1.12, 1.12, u)
        span = math.cos(theta / 1.12 * math.pi / 2) ** 0.55
        t = 0.5 + 0.5 * math.cos(a)
        base = over(theta, 1.0, 0.035, low)
        out = Vector((math.sin(theta) * 0.75, -math.cos(theta), 0)).normalized()
        return base + out * (0.018 + 0.108 * t * span) + Vector((0, 0, 0.02 - 0.028 * t * span + 0.0085 * math.sin(a)))

    def turned_visor(u, v): return visor(v, u)

    s.solid(turned_visor, 8, 12, lambda u, v: gold if u < 0.13 or u > 0.87 else black if 0.5 < u < 0.87 else navy, True, None, True, True)
    tiers = ((1.735, 1.65, 0.022, 0.066), (1.672, 1.58, 0.044, 0.104), (1.604, 1.507, 0.078, 0.15))
    for k, (top, bottom, near, far) in enumerate(tiers):
        begin = 1.24 + 0.05 * k

        def plates(u, v, top=top, bottom=bottom, near=near, far=far, begin=begin):
            theta = mix(begin, tau - begin, v)
            ring = [(0.0, 0.0), (0.5, 0.008), (0.82, 0.006), (1.0, 0.008), (1.0, -0.008), (0.0, -0.01)]
            t, thick = ring[round(u * 6) % 6]
            z = mix(top, bottom, t)
            p = skin(theta, max(1.47, z), mix(near, far, t) + thick)
            return Vector((p.x, p.y, z + 0.012 * (1 - ease(begin, begin + 0.5, min(theta, tau - theta)))))

        def paint(u, v, k=k):
            strip, column = int(u * 6), int(v * 20)
            if strip == 0: return red if column % 2 else 'ClothRed'
            if strip == 1: return black if column % 2 else navy
            if strip in (2, 3): return gold
            return 'TimberRedDark'

        s.solid(plates, 6, 20, paint, True, None, True, True)
    for side in (-1, 1):
        base = over(side * 1.13, 0.98, 0.05, low)
        turn = frame(base + Vector((side * 0.012, -0.012, 0.008)), Vector((side * 0.55, -0.83, 0.12))) @ spin('Z', side * -8)
        ear = [(-0.036, -0.052), (0.03, -0.056), (0.052, -0.02), (0.05, 0.032), (0.022, 0.056), (-0.036, 0.05)]
        ear = [(x * side, y) for x, y in ear][::side]
        s.panel(ear, 0.014, turn, gold, 0.004, 1)
        s.panel([(x * 0.8 + 0.001 * side, y * 0.8) for x, y in ear], 0.005, turn @ move(0, 0, 0.013), red, 0.002, 1)
        s.sweep([turn @ Vector((side * 0.006 + math.cos(a) * q, math.sin(a) * q, 0.0195)) for a, q in ((side * j * 0.62 + 0.6, 0.026 - 0.0024 * j) for j in range(10))], [0.0045] * 9 + [0.002], 4, gold, turn.to_3x3() @ Vector((0, 0, 1)))
    root = over(0, 0.80, lift(0, 0.8) + 0.012, low)
    for side in (-1, 1):
        pts = [(0.012, 0.0, -0.012), (0.075, -0.012, 0.008), (0.15, -0.012, 0.062), (0.205, 0.0, 0.15), (0.222, 0.012, 0.25), (0.196, 0.02, 0.335), (0.135, 0.022, 0.375), (0.082, 0.02, 0.35), (0.082, 0.016, 0.3), (0.112, 0.014, 0.288)]
        path = curve([root + Vector((side * x, y, z)) for x, y, z in pts], 2)
        n = len(path) - 1
        s.sweep(path, [line([(0, 0.022), (0.16, 0.034), (0.36, 0.041), (0.6, 0.034), (0.8, 0.021), (0.93, 0.013), (1, 0.003)], k / n) for k in range(n + 1)], 7, lambda u, v: gold if not 0.3 < u < 0.7 else 'DrillPaint', (0, -1, 0), 0.34, True, 2.0)
    sun = root + Vector((0, -0.016, 0.085))
    turn = frame(sun, (0, -1, 0.16))
    s.lathe([(0.066, -0.012, gold), (0.07, 0.0, gold), (0.064, 0.01, gold), (0.054, 0.011, gold), (0.05, 0.012, 'Red'), (0.03, 0.021, 'Red'), (0.0, 0.0235, 'Red')], 14, turn, (True, False))
    s.box(root + Vector((0, -0.004, 0.006)), (0.05, 0.02, 0.05), gold, 0.006, None, None, 1)
    for side in (-1, 1):
        knot = over(side * 1.2, 1.0, 0.052, low) + Vector((0, 0, -0.024))
        s.ball(knot, 0.0135, 'ClothRed', 6, 4)
        s.sweep([knot, knot + Vector((side * 0.012, -0.01, -0.045)), knot + Vector((side * 0.012, -0.012, -0.075))], [0.0055, 0.0055, 0.0055], 5, 'ClothRed', (0, 1, 0))
        s.sweep([knot + Vector((side * 0.012, -0.012, z)) for z in (-0.07, -0.082, -0.125)], [0.008, 0.0125, 0.0155], 7, red, (0, 1, 0))


def top_hat(s, place, wide, deep, tall, brim, tones, sides, square=2.0, flare=1.12, waist=0.93, curl=0.03, lean=0.0, lid=True, inside=None):
    cloth, shade, ribbon, trim = tones

    def ring(theta, wx, wy, z):
        x, y = power(math.sin(theta), square) * wx, -power(math.cos(theta), square) * wy
        return Vector((x + lean * (max(0, z) / tall) ** 1.6 * tall, y, z))

    edge = [('in', -0.42, -0.014, shade), ('out', 0.94, -0.007, shade), ('out', 1.0, 0.003, trim), ('out', 0.94, 0.011, trim), ('out', 0.5, 0.008, cloth), ('in', 0.02, 0.012, cloth)]

    def rim(u, v):
        kind, t, z, _ = edge[round(v * 5)]
        theta = u * tau
        up = curl * math.sin(theta) ** 2 * t * t - curl * 0.45 * math.cos(theta) ** 2 * t * t
        return ring(theta, wide + brim * t, deep + brim * t * 1.05, z) + Vector((0, 0, up)) - Vector((lean * (max(0, z) / tall) ** 1.6 * tall, 0, 0))

    s.solid(rim, sides, 5, lambda u, v: edge[int(v * 5) + 1][3], True, place)
    walls = [(0.0, 1.0, ribbon), (0.035, 1.035, ribbon), (0.27, 1.02, ribbon), (0.285, 0.97, ribbon), (0.45, waist, cloth), (0.75, mix(waist, flare, 0.6), cloth), (0.965, flare, cloth), (1.0, flare * 0.965, trim)] + ([(1.0, 0.0, cloth)] if lid else [(1.0, flare * 0.86, inside), (0.72, flare * 0.8, inside), (0.7, 0.0, inside)])
    last = len(walls) - 1

    def wall_at(u, v):
        z, w, _ = walls[round(v * last)]
        return ring(u * tau, wide * w, deep * w, z * tall)

    before = len(s.bm.faces)
    s.grid(wall_at, sides, last, lambda u, v: walls[int(v * last) + 1][2], True, False, place)
    s.bm.faces.ensure_lookup_table()
    test = s.bm.faces[before]
    test.normal_update()
    if test.normal.dot(test.calc_center_median() - place.translation) < 0:
        for face in s.bm.faces[before:]: face.normal_flip()
    return lambda theta, t, out=0.0: place @ (ring(theta, wide * line([(a, b) for a, b, _ in walls[:8]], t) + out, deep * line([(a, b) for a, b, _ in walls[:8]], t) + out, t * tall))


def cartola(s):
    s.shell(lambda theta: hatline(theta, 0.004), 0.022, 'CharLeatherDark', 22, 1, 'CharLeatherDark', -0.004, True, 0.6)
    base = Matrix.Translation((0.0, 0.004, 1.690)) @ spin('X', -9) @ spin('Y', -4)
    spot = top_hat(s, base, 0.279, 0.254, 0.255, 0.098, ('ClothBlack', 'Black', 'ClothRed', 'WolfDark'), 22, 2.5, 1.06, 0.93, 0.035, 0.10)
    second = base @ Matrix.Translation((0.03, 0.0, 0.25)) @ spin('Y', 13) @ spin('X', 5)
    spot2 = top_hat(s, second, 0.172, 0.165, 0.165, 0.066, ('LichPurple', 'BossReserved06', 'Gold', 'AlienSkin'), 16, 2.0, 1.12, 0.95, 0.024, -0.10, False, 'BossReserved06')
    for theta, t, size, turn, tone in ((-0.75, 0.66, 0.05, 12, 'TimberRed'),):
        place = frame(spot(theta, t, 0.0), spot(theta, t, 0.1) - spot(theta, t, 0.0)) @ spin('Z', turn)
        s.box(place @ Vector((0, 0, 0.0)), (size * 1.9, size * 1.7, 0.016), tone, 0.004, place.to_3x3(), None, 1)
        for k in range(2):
            for x, y, a in ((-0.95, (k - 0.5) * 0.8, 0), (0.95, (k - 0.5) * 0.8, 0), ((k - 0.5) * 0.9, 0.85, 90), ((k - 0.5) * 0.9, -0.85, 90)): s.box(place @ Vector((x * size, y * size, 0.007)), (0.024, 0.006, 0.006), 'CharFur', 0, place.to_3x3() @ Matrix.Rotation(math.radians(a), 3, 'Z'))
    card = frame(spot(0.62, 0.36, 0.018), spot(0.62, 0.36, 0.1) - spot(0.62, 0.36, 0.0)) @ spin('Z', -16) @ spin('X', -5)
    s.box(card.translation, (0.078, 0.112, 0.006), 'White', 0.002, card.to_3x3(), None, 1)
    heart = [(0, -0.022), (0.021, 0.002), (0.019, 0.015), (0.0095, 0.018), (0, 0.009), (-0.0095, 0.018), (-0.019, 0.015), (-0.021, 0.002)]
    s.panel([(x * 1.15, y * 1.15 + 0.012) for x, y in heart], 0.003, card @ move(0, 0, 0.003), 'Red', 0)
    s.panel([(x * 0.36 - 0.027, y * 0.36 + 0.043) for x, y in heart[::2]], 0.003, card @ move(0, 0, 0.003), 'Red', 0)
    buckle = frame(spot2(0.0, 0.16, 0.004), spot2(0, 0.16, 0.1) - spot2(0, 0.16, 0))
    s.panel([(-0.026, -0.022), (0.026, -0.022), (0.026, 0.022), (-0.026, 0.022)], 0.007, buckle, 'Marble', 0.003, 1)
    s.panel([(-0.014, -0.011), (0.014, -0.011), (0.014, 0.011), (-0.014, 0.011)], 0.004, buckle @ move(0, 0, 0.006), 'BossReserved06', 0)
    mouth = second @ Matrix.Translation((-0.016, 0, 0.165))
    lid = mouth @ Matrix.Translation((0.02, 0.17, 0.0)) @ spin('X', 62) @ Matrix.Translation((0, 0.155, 0))
    s.lathe([(0, -0.022, 'LichPurple'), (0.168, -0.015, 'LichPurple'), (0.187, -0.007, 'AlienSkin'), (0.186, 0.008, 'AlienSkin'), (0.168, 0.012, 'AlienSkin'), (0.164, 0.004, 'BossReserved06'), (0, 0.002, 'BossReserved06')], 14, lid, (False, False))
    rabbit = mouth @ spin('Y', -8)
    fur, shade = 'White', 'CharFur'
    s.ball((0, 0, 0), (0.096, 0.09, 0.086), fur, 13, 7, None, 2.15, (0, 0.92), lambda p: rabbit @ Vector((p.x * (1.0 - 0.9 * max(0, p.z)), p.y, p.z + 0.06)))
    for side in (-1, 1):
        s.ball((0, 0, 0), (0.036, 0.03, 0.029), fur, 8, 5, None, 2.0, (0, 1), lambda p: rabbit @ (p + Vector((side * 0.027, -0.077, 0.032))))
        eye = rabbit @ Vector((side * 0.043, -0.078, 0.082))
        out = rabbit.to_3x3() @ Vector((side * 0.35, -1, 0.12))
        s.dot(eye, out, (0.0165, 0.021), 'EyeBlack', 0.5, 11)
        s.dot(eye + rabbit.to_3x3() @ Vector((-0.004, -0.0095, 0.0075)), out, 0.0062, 'White', 0.4, 7, 2)
        s.dot(rabbit @ Vector((side * 0.074, -0.056, 0.042)), rabbit.to_3x3() @ Vector((side * 0.75, -0.7, 0)), (0.015, 0.011), 'CharBlush', 0.4, 8, 2)
        s.ball((0, 0, 0), (0.03, 0.036, 0.024), fur, 8, 5, None, 2.0, (0, 1), lambda p: mouth @ (p + Vector((side * 0.105, -0.158, 0.006))))
        for k in (-0.5, 0.5): s.box(mouth @ Vector((side * 0.105 + k * 0.02, -0.192, 0.004)), (0.0035, 0.005, 0.017), 'ClothPink', 0, mouth.to_3x3())
    s.dot(rabbit @ Vector((0, -0.103, 0.046)), rabbit.to_3x3() @ Vector((0, -1, 0.3)), (0.0125, 0.009), 'ClothPink', 0.7, 7, 2)
    for x in (-0.0068, 0.0068): s.box(rabbit @ Vector((x, -0.097, 0.009)), (0.0125, 0.008, 0.021), 'CharTeeth', 0, rabbit.to_3x3())

    def long_ear(points, wide, up):
        pts = curve([rabbit @ Vector(p) for p in points], 2)
        n = len(pts) - 1
        front = rabbit.to_3x3() @ Vector(up)
        s.sweep(pts, [wide * line([(0, 0.55), (0.25, 0.9), (0.55, 1.05), (0.8, 0.8), (0.94, 0.45), (1, 0.06)], k / n) for k in range(n + 1)], 7, fur, front, 0.42)
        s.sweep([p + front.normalized() * wide * 0.36 for p in pts[1:-1]], [wide * 0.62 * line([(0, 0.5), (0.3, 0.95), (0.6, 1), (0.85, 0.7), (1, 0.1)], k / (n - 2)) for k in range(n - 1)], 5, 'ClothPink', front, 0.32)

    long_ear([(-0.062, 0.012, 0.115), (-0.088, 0.014, 0.19), (-0.106, 0.01, 0.262), (-0.11, -0.004, 0.33)], 0.036, (0, -1, 0))
    long_ear([(0.068, 0.012, 0.11), (0.112, 0.01, 0.165), (0.166, -0.004, 0.172), (0.203, -0.03, 0.118), (0.208, -0.045, 0.062)], 0.036, (0.1, -1, 0.4))
    third = rabbit @ Matrix.Translation((0.004, 0.0, 0.135)) @ spin('Y', 15) @ spin('X', -5)
    spot3 = top_hat(s, third, 0.056, 0.055, 0.082, 0.028, ('AirlinerTeal', 'TrinitDark', 'BruteLight', 'LabTeal'), 10, 2.0, 1.16, 0.95, 0.008, 0.12)
    flower = spot3(-0.35, 0.3, 0.012)
    out = (spot3(-0.35, 0.3, 0.1) - spot3(-0.35, 0.3, 0)).normalized()
    turn = frame(flower, out)
    for k in range(5): s.dot(turn @ Vector((math.cos(k * tau / 5) * 0.0145, math.sin(k * tau / 5) * 0.0145, 0)), out, 0.0115, 'White', 0.45, 5, 2)
    s.dot(turn @ Vector((0, 0, 0.003)), out, 0.009, 'Gold', 0.8, 6, 2)


makers = [None, gato, sapinho, cogumelo, patinho, boina, capacete, chifres, aureola, samurai, cartola]


def build(number):
    s = Peca()
    makers[number](s)
    obj = s.finish('chapeu%d' % number)
    print('PECA', number, makers[number].__name__, triangles(obj))
    return obj


if __name__ == '__main__':
    reset()
    export('COSM/chapeus', [build(k) for k in range(1, len(makers))])
