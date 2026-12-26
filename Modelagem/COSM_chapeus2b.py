from COSM_chapeus_kit import *
from COSM_chapeus import line, cat_ear
from COSM_chapeus2 import lens, outward, puff, mirrored


def raposa(s):
    white, red, black, gold = 'White', 'Red', 'DrillIron', 'Gold'

    def rope(u, v):
        theta, a = u * tau, v * tau + u * tau * 7
        r = 0.036 * (1 + 0.15 * math.cos(2 * v * tau))
        return over(theta, 0.9 - 0.05 * math.cos(theta), 0.044 + r * math.cos(a), hatline) + Vector((0, 0, r * math.sin(a)))

    s.solid(rope, 49, 8, lambda u, v: red if 0.24 < v < 0.76 else white)
    place = frame(Vector((0.246, -0.124, 1.85)), Vector((0.80, -0.50, 0.36))) @ spin('Z', -13) @ Matrix.Scale(1.18, 4)
    turn = place.to_3x3().normalized()
    half = [(0, -0.172), (0.03, -0.162), (0.056, -0.128), (0.09, -0.078), (0.128, -0.022), (0.14, 0.036), (0.126, 0.09), (0.086, 0.12), (0.04, 0.122)]
    rim = half + [(0, 0.117)] + [(-x, y) for x, y in reversed(half[1:])]
    n = len(rim)

    def height(x, y):
        dome = 0.058 * max(0, 1 - (x / 0.165) ** 2 - ((y - 0.01) / 0.2) ** 2)
        nose = math.exp(-(x / 0.042) ** 2) * line([(-0.2, 0.03), (-0.165, 0.066), (-0.13, 0.082), (-0.09, 0.07), (-0.03, 0.03), (0.03, 0.006), (0.2, 0)], y)
        return dome + nose

    def spot(x, y, up=0.0): return place @ Vector((x, y, height(x, y) + up))

    def shell(u, v):
        x, y = rim[round(u * n) % n]
        k = round(v * 7)
        if k == 7: return place @ Vector((0, 0.0, -0.075))
        t = (0, 0.22, 0.45, 0.68, 0.87, 1.0, 1.0)[k]
        cx, cy = x * t, -0.045 + (y + 0.045) * t
        return place @ (Vector((cx * 0.8, cy * 0.8, -0.055)) if k == 6 else Vector((cx, cy, height(cx, cy))))

    before = len(s.bm.faces)
    s.solid(shell, n, 7, lambda u, v: white if v < 0.72 else 'MushroomCream', True)
    s.melt(before, 60)

    def stroke(points, wide, color, up=0.002, sides=4, steps=2):
        path = curve([spot(x, y, up) for x, y in points], steps)
        m = len(path) - 1
        s.sweep(path, [max(0.0008, wide * line([(0, 0.12), (0.35, 1.0), (0.7, 0.85), (1, 0.08)], k / m)) for k in range(m + 1)], sides, color, turn @ Vector((0, 0, 1)), 0.35)

    for side in (-1, 1):
        stroke([(side * 0.028, -0.026), (side * 0.056, -0.004), (side * 0.088, 0.016), (side * 0.118, 0.046)], 0.0215, black, 0.001, 6)
        stroke([(side * 0.04, -0.013), (side * 0.06, 0.0), (side * 0.085, 0.017)], 0.0095, gold, 0.0075)
        stroke([(side * 0.03, 0.028), (side * 0.056, 0.05), (side * 0.092, 0.062)], 0.0125, red)
        stroke([(side * 0.058, -0.075), (side * 0.086, -0.052), (side * 0.118, -0.018)], 0.0095, red)
        stroke([(side * 0.048, -0.098), (side * 0.072, -0.082), (side * 0.094, -0.062)], 0.0085, red)
        stroke([(0.0, -0.147), (side * 0.02, -0.15), (side * 0.036, -0.136)], 0.0062, red, 0.001)
        ear = place @ Matrix.Translation((side * 0.08, 0.085, 0.012)) @ Matrix(((1, 0, 0, 0), (0, 0, 1, 0), (0, -1, 0, 0), (0, 0, 0, 1))) @ spin('Y', side * 15)
        cat_ear(s, ear, 0.062, 0.165, 0.032, lambda i, t: (red if 2 <= i <= 5 and 0 < t < 0.8 else black if t >= 0.76 else white))
    stroke([(0, 0.1), (0, 0.075), (0, 0.045), (0, 0.022)], 0.0165, red)
    for side in (-1, 1): stroke([(side * 0.024, 0.1), (side * 0.02, 0.078), (side * 0.014, 0.055)], 0.0085, red)
    s.dot(spot(0, -0.118, -0.002), turn @ Vector((0, -0.25, 1)), (0.0165, 0.0115), black, 0.7, 8, 2)
    side = place @ Vector((0.142, -0.005, -0.004))
    for k, (dx, long, tone) in enumerate(((0.0, 0.17, red), (0.028, 0.125, white))):
        top = side + Vector((0.012, 0.012 + dx, -0.006))
        s.sweep([top, top + Vector((0.012, 0.004, -long * 0.4)), top + Vector((0.008, 0.006, -long * 0.72))], 0.0062, 4, red)
        end = top + Vector((0.008, 0.006, -long * 0.72))
        s.ball(end, 0.0195, gold, 8, 5)
        s.ball(end + Vector((0, 0, 0.0)), (0.0205, 0.0205, 0.0035), 'DrillPaintDark', 8, 3)
        s.sweep([end + Vector((0, 0, -0.014)), end + Vector((0.001, 0, -0.03)), end + Vector((0.002, 0.002, -0.085))], [0.007, 0.0135, 0.0175], 6, tone)
    knot = over(-2.35, 0.9, 0.074, hatline)
    out = dome_normal(-2.35, 0.9, hatline)
    s.ball(knot, (0.034, 0.034, 0.032), red, 9, 6)
    for lean, long, tone in ((-0.5, 0.17, red), (0.35, 0.145, white)):
        drop = Vector((lean * out.y, -lean * out.x, 0))
        path = [knot, knot + out * 0.03 + drop * 0.05 + Vector((0, 0, -0.02)), knot + out * 0.034 + drop * 0.1 + Vector((0, 0, -long * 0.6)), knot + out * 0.045 + drop * 0.15 + Vector((0, 0, -long))]
        s.sweep(curve(path, 2), [0.012, 0.02, 0.024, 0.025, 0.026, 0.028, 0.03], 5, tone, out, 0.3)
    base = over(-1.62, 0.9, 0.062, hatline)
    hub = base + Vector((-0.1, 0.0, 0.325))
    s.sweep([base + Vector((0.012, 0, -0.05)), hub + Vector((0, 0.012, 0))], 0.0085, 5, 'WoodLight')
    face = frame(hub, (-0.35, -1, 0.1)) @ spin('Z', 14)
    for k, (tone, shade) in enumerate((('Red', 'ClothRed'), ('BlossomYellow', 'BlossomYellowDark'), ('AirlinerTeal', 'TrinitDark'), ('BlossomPink', 'BlossomPinkDark'), ('White', 'SnowShadow'))):
        leaf = face @ spin('Z', k * 72)
        points = [(0, 0, 0.004), (0.03, -0.012, 0.003), (0.122, 0.002, 0.004), (0.132, 0.062, 0.014), (0.078, 0.098, 0.044), (0.016, 0.034, 0.032)]
        front = [s.bm.verts.new(leaf @ Vector(p)) for p in points]
        behind = [s.bm.verts.new(leaf @ (Vector(p) - Vector((0, 0, 0.005)))) for p in points]
        start = len(s.bm.faces)
        for a, b, c, color in ((0, 1, 5, tone), (1, 2, 5, tone), (2, 4, 5, tone), (2, 3, 4, shade)):
            s.bm.faces.new((front[a], front[b], front[c])).material_index = s.slot(color)
            s.bm.faces.new((behind[c], behind[b], behind[a])).material_index = s.slot(shade)
        for a in range(6): s.bm.faces.new((front[a], behind[a], behind[(a + 1) % 6], front[(a + 1) % 6])).material_index = s.slot(shade)
        s.bm.faces.ensure_lookup_table()
        bmesh.ops.recalc_face_normals(s.bm, faces=s.bm.faces[start:])
    s.ball(face @ Vector((0, 0, 0.014)), 0.0165, gold, 8, 5)
    for theta, t, size in ((1.95, 0.8, 0.034), (2.35, 0.95, 0.028), (1.7, 1.02, 0.024)):
        middle, up = over(theta, min(1, t), 0.082, hatline), dome_normal(theta, min(1, t), hatline)
        bloom = frame(middle, up) @ spin('Z', theta * 70)
        for k in range(5):
            a = k * tau / 5
            s.dot(bloom @ Vector((math.cos(a) * size * 0.72, math.sin(a) * size * 0.72, 0)), (bloom.to_3x3() @ Vector((math.cos(a) * -0.35, math.sin(a) * -0.35, 1))), size * 0.56, 'BossLight' if k % 2 else 'BlossomPink', 0.4, 6, 1)
        s.dot(bloom @ Vector((0, 0, 0.005)), up, size * 0.32, 'BlossomYellow', 0.8, 6, 1)


def valquiria(s):
    steel, shade, gold, gem = 'BossReserved00', 'BossReserved01', 'Gold', 'CoreBlue'

    def low(theta): return around(theta, 1.73, 1.708, 1.655, 1.60)
    def lift(theta, t): return 0.04 + 0.035 * (1 - t) ** 1.3 + 0.004 * math.sin(math.pi * t)

    s.shell(low, lift, lambda u, v: steel, 28, 6, shade)

    def crest(u, v):
        phi = mix(-0.98, 0.98, v)
        theta, t, a = (math.pi if phi > 0 else 0.0), abs(phi), u * tau
        tall = 0.026 + 0.018 * (1 - t)
        return over(theta, t, lift(theta, t) + 0.002 + tall * max(0, math.cos(a)), low) + Vector((math.sin(a) * mix(0.026, 0.034, t), 0, 0))

    s.solid(crest, 6, 14, lambda u, v: gold, True, None, True, True)

    def brow(u, v):
        theta, a = u * tau, (v + 0.125) * tau
        wide = abs((theta + math.pi) % tau - math.pi)
        peak = 0.045 * math.exp(-(wide / 0.24) ** 2)
        up = 0.021 + (peak if math.sin(a) > 0 else -peak * 0.25)
        return over(theta, 1.0, 0.038 + 0.0145 * power(math.cos(a), 4) * 1.15, low) + Vector((0, 0, 0.014 + up * power(math.sin(a), 4) * 1.15))

    s.solid(brow, 36, 4, lambda u, v: gold if int(v * 4) != 1 else 'DrillPaint')
    front = over(0, 0.97, 0.056, low) + Vector((0, -0.006, 0.018))
    jewel = frame(front, (0, -1, 0.12))
    s.lathe([(0.034, -0.012, gold), (0.036, 0.004, gold), (0.028, 0.009, 'BrassDark'), (0.0255, 0.012, 'ClothBlue'), (0.015, 0.022, gem), (0, 0.025, gem)], 8, jewel @ Matrix.Diagonal((0.86, 1.25, 1, 1)), (True, False))
    s.dot(jewel @ Vector((-0.007, 0.012, 0.0205)), (0, -1, 0.2), 0.0055, 'White', 0.4, 6, 1)
    for k in range(10):
        theta = math.radians((38, 62, 118, 142, 164)[k % 5]) * (1 if k < 5 else -1)
        s.dot(over(theta, 0.86, lift(theta, 0.86), low), dome_normal(theta, 0.86, low), 0.0095, gold, 0.6, 6, 1)
    for k, (top, bottom, near, far) in enumerate(((1.665, 1.58, 0.03, 0.062), (1.6, 1.525, 0.052, 0.088))):
        begin = 1.95 + 0.12 * k

        def guard(u, v, top=top, bottom=bottom, near=near, far=far, begin=begin):
            theta = mix(begin, tau - begin, v)
            t, thick = [(0.0, 0.0), (0.7, 0.006), (1.0, 0.007), (1.0, -0.007), (0.0, -0.01)][round(u * 5) % 5]
            z = mix(top, bottom, t) + 0.03 * (1 - ease(begin, begin + 0.5, min(theta, tau - theta)))
            p = skin(theta, max(1.47, z), mix(near, far, t) + thick)
            return Vector((p.x, p.y, z))

        s.solid(guard, 5, 10, lambda u, v: gold if int(u * 5) in (1, 2) else shade if int(u * 5) == 0 else 'SteelGrayDark', True, None, True, True)
    for side in (-1, 1):
        root = Vector((side * 0.268, -0.035, 1.79))
        out = Vector((side * 0.94, -0.3, 0.12)).normalized()
        back = Vector((side * 0.62, 0.72, 0)).normalized()
        up = Vector((side * 0.3, 0.02, 1)).normalized()
        face = back.cross(up).normalized()
        if face.dot(out) < 0: face = -face

        def feather(angle, long, wide, depth, tone, tip, curl, offset=0.0):
            a = math.radians(angle)
            way = (back * math.cos(a) + up * math.sin(a)).normalized()
            side_ = (back * math.sin(a) - up * math.cos(a)).normalized()
            start = root + face * depth + way * offset
            path = [start + way * long * t + side_ * (-curl * long * math.sin(math.pi * 0.5 * t) + curl * long * 1.55 * t * t) for t in (0, 0.22, 0.5, 0.78, 0.93, 1.0)]
            s.sweep(path, [wide * r for r in (0.5, 0.86, 1.0, 0.86, 0.5, 0.06)], 5, lambda u, v: tip if v > 0.76 else tone, face, 0.26)

        for angle, long in ((98, 0.44), (84, 0.47), (70, 0.455), (56, 0.415), (42, 0.36), (28, 0.3), (14, 0.24)): feather(angle, long, 0.042, 0.0, 'White', 'BossReserved03', 0.16)
        for angle, long in ((92, 0.285), (75, 0.295), (58, 0.27), (41, 0.235), (24, 0.19)): feather(angle, long, 0.04, 0.018, 'Snow', 'GhostBlue', 0.14)
        for angle, long in ((86, 0.165), (62, 0.165), (38, 0.14)): feather(angle, long, 0.038, 0.034, 'GlacierIce', 'White', 0.1)
        disc = frame(root + out * 0.012, out)
        s.lathe([(0.092, -0.05, shade), (0.08, -0.018, shade), (0.064, 0.004, gold), (0.067, 0.018, gold), (0.062, 0.034, gold), (0.044, 0.036, 'DrillPaint'), (0.036, 0.031, 'DrillPaint'), (0.028, 0.034, 'ClothBlue'), (0.015, 0.045, gem), (0, 0.048, gem)], 12, disc, (False, False))


def moth(s, place):
    wing, pale, spot, fur = 'AdobeLight', 'MushroomCream', 'JumpOrange', 'CharFur'
    at = lambda x, y, z=0.0: place @ Vector((x, y, z))
    face = place.to_3x3().normalized() @ Vector((0, 0, 1))
    for side in (-1, 1):
        s.solid(lambda u, v: at(*[(side * (0.012 + 0.1 * v), 0.018 + 0.052 * v + math.cos(u * tau) * line([(0, 0.02), (0.35, 0.044), (0.75, 0.056), (1, 0.02)], v), 0.014 + 0.032 * v + math.sin(u * tau) * 0.004)][0]), 6, 5, lambda u, v: 'ClothBrown' if v > 0.78 else wing, True, None, True, True)
        s.solid(lambda u, v: at(side * (0.01 + 0.07 * v), -0.022 - 0.03 * v + math.cos(u * tau) * line([(0, 0.016), (0.5, 0.036), (1, 0.014)], v), 0.01 + 0.02 * v + math.sin(u * tau) * 0.004), 6, 4, lambda u, v: 'BarkLight' if v > 0.74 else pale, True, None, True, True)
        s.dot(at(side * 0.072, 0.056, 0.036), face - place.to_3x3().normalized() @ Vector((side * 0.3, 0, 0)), 0.0165, spot, 0.3, 8, 1)
        s.dot(at(side * 0.072, 0.056, 0.0395), face - place.to_3x3().normalized() @ Vector((side * 0.3, 0, 0)), 0.0085, 'Black', 0.4, 6, 1)
        s.dot(at(side * 0.0135, 0.05, 0.041), place.to_3x3().normalized() @ Vector((side * 0.35, 0.4, 1)), (0.0105, 0.0125), 'EyeBlack', 0.6, 8, 2)
        s.dot(at(side * 0.0135 - 0.003, 0.055, 0.0475), face, 0.0038, 'White', 0.4, 5, 1)
        s.sweep([at(side * 0.008, 0.062, 0.03), at(side * 0.022, 0.092, 0.036), at(side * 0.046, 0.108, 0.034)], [0.0035, 0.0085, 0.002], 4, 'BarkLight', face, 0.4)
    s.sweep([at(0, 0.02, 0.018), at(0, -0.02, 0.018), at(0, -0.06, 0.012), at(0, -0.082, 0.006)], [0.019, 0.018, 0.012, 0.003], 7, lambda u, v: fur if v < 0.34 else 'BarkLight')
    s.ball(at(0, 0.024, 0.02), 0.0245, fur, 9, 5)
    s.ball(at(0, 0.05, 0.026), 0.0195, fur, 9, 5)


def abajur(s):
    trim, bead = 'Velvet', 'Gold'
    place = Matrix.Translation((0.0, 0.004, 1.74)) @ spin('Y', -10) @ spin('X', 4)
    profile = [(0.0, 0.372), (0.035, 0.352), (0.09, 0.314), (0.16, 0.268), (0.23, 0.225), (0.29, 0.186), (0.335, 0.166)]
    tones = ['BruteLight', 'HotSpark', 'Electric', 'Flash', 'Electric', 'HotSpark']
    n = 24

    def cloth(u, v, push=0.0):
        k = round(u * n) % n
        z, r = profile[round(v * 6)]
        inset = 0.93 if k % 3 else 1.0
        droop = 0.024 * (1 - v) ** 3 if k % 3 else 0.0
        a = k * tau / n
        return place @ Vector((math.sin(a) * (r * inset + push), -math.cos(a) * (r * inset + push), z - droop))

    before = len(s.bm.faces)
    s.grid(cloth, n, 6, lambda u, v: tones[int(v * 6)], True)
    outward(s, before, place @ Vector((0, 0, 0.1)))
    before = len(s.bm.faces)
    s.grid(lambda u, v: cloth(u, v, -0.008), n, 6, lambda u, v: 'Electric' if v < 0.4 else 'Flash', True)
    outward(s, before, place @ Vector((0, 0, 0.1)), True)
    for k in range(8): s.sweep([cloth(k / 8, v / 6, 0.002) for v in range(7)], 0.0085, 4, trim)
    s.tube([cloth(k / n, 0.0, -0.003) for k in range(n)], 0.0145, 5, trim, True, 1.0, True, (0, 0, 1))
    s.tube([cloth(k / n, 1.0, -0.002) for k in range(n)], 0.0155, 5, trim, True, 1.0, True, (0, 0, 1))
    for k in range(n):
        if k % 3 == 0: continue
        top = cloth(k / n, 0.0, -0.003)
        s.sweep([top, top + Vector((0, 0, -0.026)), top + Vector((0, 0, -0.044)), top + Vector((0, 0, -0.056))], [0.0045, 0.007, 0.0145, 0.003], 5, bead)
    s.shell(lambda theta: 1.745, 0.014, 'HotSpark', 20, 3)
    s.lathe([(0.158, 0.312, 'Flash'), (0, 0.318, 'White')], 16, place, (False, False))
    for k in range(3):
        a = k * tau / 3 + 0.4
        s.beam(place @ Vector((math.cos(a) * 0.158, math.sin(a) * 0.158, 0.328)), place @ Vector((0, 0, 0.342)), 0.013, 0.009, 'BrassDark', 0)
    s.lathe([(0.03, 0.33, 'BrassDark'), (0.034, 0.345, 'Brass'), (0.016, 0.355, 'Brass'), (0.012, 0.372, 'Brass'), (0.03, 0.392, bead), (0.034, 0.412, bead), (0.022, 0.434, bead), (0.006, 0.452, bead), (0, 0.462, bead)], 9, place, (False, False))
    chain = place @ Vector((0.262, -0.205, 0.0))
    s.sweep([chain + Vector((0.004 * math.sin(k * 0.35), 0, -0.012 * k)) for k in range(16)], [0.0092 if k % 2 else 0.003 for k in range(16)], 5, 'Brass')
    knob = chain + Vector((0.004, 0, -0.205))
    s.lathe([(0.0, 0.026, bead), (0.009, 0.016, bead), (0.0205, -0.004, 'CrabRed'), (0.018, -0.02, 'CrabRed'), (0, -0.028, 'CrabRed')], 8, Matrix.Translation(knob), (False, False))
    cable = curve([place @ Vector((-0.05, 0.04, 0.33)), place @ Vector((-0.135, 0.1, 0.362)), (-0.285, 0.19, 1.95), (-0.365, 0.17, 1.81), (-0.395, 0.1, 1.655), (-0.40, 0.03, 1.575), (-0.425, -0.05, 1.56), (-0.44, -0.10, 1.62)], 2)
    s.sweep(cable, 0.0095, 5, 'ClothBlack')
    way = Vector((-0.06, -0.12, 1)).normalized()
    plug = frame(cable[-1] + way * 0.02, way, (0, 1, 0))
    s.lathe([(0.012, -0.026, 'ClothBlack'), (0.0225, -0.006, 'ClothBlack'), (0.0285, 0.022, 'ClothBlack'), (0.0285, 0.034, 'ClothBlack'), (0, 0.036, 'ClothBlack')], 9, plug, (True, False))
    for x in (-0.011, 0.011): s.box(plug @ Vector((x, 0, 0.05)), (0.005, 0.0125, 0.034), 'Coin', 0, plug.to_3x3())
    theta, v = 0.62, 0.42
    middle = place @ Vector((math.sin(theta) * 0.272, -math.cos(theta) * 0.272, 0.145))
    out = place.to_3x3() @ Vector((math.sin(theta) * 0.84, -math.cos(theta) * 0.84, 0.54))
    moth(s, frame(middle, out) @ spin('Z', 24) @ Matrix.Scale(1.12, 4))


def navio(s):
    deep, sea, light, foam = 'WaterDeep', 'WaterShallow', 'GhostBlue', 'White'

    def low(theta): return hatline(theta, 0.004)

    ship = Matrix.Translation((-0.02, -0.085, 1.966)) @ spin('Z', -122) @ spin('Y', -13) @ spin('X', 7) @ Matrix.Scale(1.12, 4)
    turn = ship.to_3x3().normalized()
    course = Matrix.Rotation(math.radians(-122), 3, 'Z')
    ahead, across = course @ Vector((1, 0, 0)), course @ Vector((0, 1, 0))

    def swell(p):
        x, y = (p - ship.translation).dot(ahead), (p - ship.translation).dot(across)
        return math.exp(-((x - 0.06) / 0.2) ** 2 - (y / 0.12) ** 2) * (0.022 + 0.24 * clamp(x + 0.03, 0, 0.2))

    def lift(theta, t):
        chop = 0.012 * math.sin(theta * 5 + t * 6) + 0.008 * math.sin(theta * 8 - t * 9 + 1)
        return 0.05 + 0.035 * math.sin(math.pi * clamp(t * 0.9)) + chop * ease(0.15, 0.5, t) + swell(over(theta, t, 0, low))

    def ripple(theta, v): return clamp(v + 0.042 * math.sin(theta * 6 + v * 9) * math.sin(math.pi * v))

    def cap(u, v):
        theta, t = u * tau, ripple(u * tau, v)
        ridge = 0.012 if round(v * 8) in (4, 6) else 0
        return over(theta, t, lift(theta, t) + ridge, low)

    before = len(s.bm.faces)
    s.grid(cap, 32, 8, lambda u, v: (sea, sea, deep, deep, light, deep, sea, deep)[int(v * 8)], True)
    outward(s, before)
    wrapped = lambda u, v: over(u * tau, 1.0, mix(0.05, -0.004, v), low)
    before = len(s.bm.faces)
    s.grid(wrapped, 24, 1, deep, True)
    outward(s, before, (0, 0.01, 1.9))

    def surf(u, v):
        theta, a = u * tau, v * tau
        lump = 1 + 0.26 * math.sin(theta * 11 + 0.8 * math.sin(a)) + 0.12 * math.sin(theta * 19 + 2)
        return over(theta, 1.0, 0.04 + 0.032 * math.cos(a) * lump, low) + Vector((0, 0, 0.004 + 0.03 * math.sin(a) * lump))

    s.solid(surf, 40, 5, foam)
    loop = [(-0.07, -0.13), (-0.105, 0.02), (-0.1, 0.16), (-0.06, 0.27), (0.02, 0.345), (0.105, 0.345), (0.165, 0.285), (0.17, 0.225), (0.115, 0.262), (0.05, 0.245), (0.0, 0.15), (-0.015, 0.03), (0.02, -0.09)]
    m = len(loop)

    def breaker(u, v):
        k = round(u * m) % m
        f, z = loop[k]
        w = mix(-1, 1, v)
        size = max(0.04, math.cos((w - 0.16 * (1 - w * w)) * math.pi / 2) ** 0.75)
        phi = w * 1.25 + 0.16
        base = Vector((math.sin(phi) * 0.225, math.cos(phi) * 0.235, 1.855 - 0.07 * w * w))
        inward = Vector((-math.sin(phi), -math.cos(phi), 0))
        ruffle = 0.02 * math.sin(w * 15) * size if k in (3, 4, 8, 9) else 0.012 * math.sin(w * 11 + 1) * size
        return base + inward * f * mix(0.45, 1, size) + Vector((0, 0, z * size + (ruffle if 1 < k < 11 else 0)))

    def water(u, v): return (deep, deep, sea, light, foam, foam, foam, foam, light, sea, sea, deep, deep)[int(u * m)]

    s.solid(breaker, m, 16, water, True, None, True, True)
    for k, w in enumerate((-0.625, -0.375, -0.125, 0.125, 0.375, 0.625, 0.8125)):
        tip, before_, after = breaker(6.5 / m, 0.5 + w / 2), breaker(5 / m, 0.5 + w / 2), breaker(7 / m, 0.5 + w / 2)
        inward = Vector((-tip.x, -tip.y, 0)).normalized()
        wide = 0.03 * mix(0.6, 1, math.cos(w * math.pi / 2))
        s.sweep([before_, tip, after + inward * 0.012 + Vector((0, 0, -0.028)), after - inward * 0.02 + Vector((0, 0, -0.062))], [wide * 0.8, wide, wide * 0.66, 0.002], 5, foam, inward)
    for w, r in ((-0.375, 0.029), (-0.125, 0.036), (0.125, 0.041), (0.375, 0.034), (0.625, 0.026)): puff(s, breaker(4 / m, 0.5 + w / 2) + Vector((0, 0, -r * 0.2)), r, foam, 7, 4)
    stations = [(-0.172, 0.05, 0.1, 0.02), (-0.13, 0.064, 0.082, -0.002), (-0.05, 0.072, 0.058, -0.018), (0.04, 0.068, 0.056, -0.018), (0.11, 0.05, 0.068, 0.0), (0.16, 0.025, 0.086, 0.032), (0.19, 0.004, 0.1, 0.07)]
    section = [(1.0, 1.0), (1.05, 0.72), (0.88, 0.36), (0.42, 0.06), (0.0, 0.0), (-0.42, 0.06), (-0.88, 0.36), (-1.05, 0.72), (-1.0, 1.0), (0.0, 0.86)]

    def hull(u, v):
        x, wide, deck, keel = stations[round(v * 6)]
        a, b = section[round(u * 10) % 10]
        return Vector((x - 0.02 * (1 - b) * (1 if x > 0.1 else 0), a * wide, mix(keel, deck, b)))

    s.solid(hull, 10, 6, lambda u, v: ('TimberRed', 'WoodLight', 'WoodDark', 'WoodDark', 'WoodDark', 'WoodDark', 'WoodLight', 'TimberRed', 'PlankLight', 'PlankLight')[int(u * 10)], True, ship, True, True)
    for side in (-1, 1):
        s.sweep([ship @ Vector((x, side * w, d + 0.003)) for x, w, d, k in stations], 0.0068, 4, 'Gold')
        for x in (-0.075, -0.02, 0.035): s.dot(ship @ Vector((x, side * 0.071, 0.022)), turn @ Vector((0, side, -0.15)), 0.0095, 'Black', 0.4, 6, 1)
    s.box(ship @ Vector((-0.142, 0, 0.118)), (0.072, 0.105, 0.058), 'TimberRed', 0.006, turn, (0.9, 0.95), 1)
    s.box(ship @ Vector((-0.142, 0, 0.15)), (0.084, 0.118, 0.012), 'Gold', 0, turn)
    for y in (-0.03, 0, 0.03): s.box(ship @ Vector((-0.178, y, 0.116)), (0.012, 0.018, 0.026), 'BlossomYellow', 0, turn)
    s.lathe([(0.0, -0.016, 'BrassDark'), (0.012, -0.012, 'BrassDark'), (0.013, 0.012, 'BlossomYellow'), (0.008, 0.019, 'BrassDark'), (0, 0.026, 'BrassDark')], 6, ship @ Matrix.Translation((-0.172, 0, 0.176)), (False, False))
    s.beam(ship @ Vector((0.15, 0, 0.085)), ship @ Vector((0.262, 0, 0.142)), 0.0105, 0.0105, 'BarkDark', 0)
    masts = ((-0.045, 0.36, 0.0095), (0.075, 0.275, 0.0085))
    for x, tall, r in masts: s.sweep([ship @ Vector((x, 0, 0.03)), ship @ Vector((x, 0, tall))], [r, r * 0.75], 5, 'BarkDark')

    def sail(x, wide, low_, high, belly, pick, narrow=0.86):
        def cloth(u, v, push=0.0):
            y = mix(-1, 1, u) * wide * mix(1, narrow, v)
            puffed = belly * math.sin(math.pi * u) ** 0.7 * math.sin(math.pi * mix(0.08, 0.95, v)) ** 0.7 if 0 < u < 1 else 0
            return ship @ Vector((x + 0.01 + puffed + push, y, mix(low_, high, v) + (0.012 * math.sin(math.pi * u) if v == 0 else 0)))
        for push, sign in ((0.0025, 1), (-0.0025, -1)):
            before = len(s.bm.faces)
            s.grid(lambda u, v: cloth(u, v, push), 6, 4, pick, False)
            s.bm.faces.ensure_lookup_table()
            made = s.bm.faces[before:]
            for face in made: face.normal_update()
            if sum(face.normal.dot(turn @ Vector((1, 0, 0))) for face in made) * sign < 0:
                for face in made: face.normal_flip()
        for z, w in ((high, wide * narrow), (low_, wide)): s.beam(ship @ Vector((x + 0.006, -w * 1.1, z)), ship @ Vector((x + 0.006, w * 1.1, z)), 0.009, 0.009, 'BarkLight', 0)
        return cloth

    main = sail(-0.045, 0.108, 0.125, 0.255, 0.052, lambda u, v: 'ClothBlack')
    sail(-0.045, 0.075, 0.268, 0.335, 0.03, lambda u, v: 'ClothRed', 0.74)
    sail(0.075, 0.078, 0.11, 0.2, 0.038, lambda u, v: 'ClothRed' if int(u * 6) % 2 else 'CharFur')
    middle = main(0.5, 0.5, 0.004)
    face = frame(middle, turn @ Vector((1, 0, 0)), turn @ Vector((0, 0, 1)))
    push = turn @ Vector((1, 0, 0))
    for a in (38, 142):
        way = Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0))
        s.sweep([face @ (way * -0.056 + Vector((0, -0.006, -0.008))), face @ Vector((0, -0.006, 0.002)), face @ (way * 0.056 + Vector((0, -0.006, -0.008)))], [0.009, 0.0065, 0.009], 4, 'White', push, 0.5)
    s.dot(face @ Vector((0, 0.008, 0)), push, (0.034, 0.03), 'White', 0.42, 10, 2)
    s.box(face @ Vector((0, -0.022, 0.002)), (0.034, 0.024, 0.016), 'White', 0, face.to_3x3().normalized())
    for x in (-0.0125, 0.0125): s.dot(face @ Vector((x, 0.006, 0.013)), push, (0.0085, 0.0095), 'Black', 0.35, 6, 1)
    top = ship @ Vector((-0.045, 0, 0.35))
    s.lathe([(0.012, -0.012, 'WoodDark'), (0.026, 0.004, 'WoodDark'), (0.027, 0.018, 'WoodLight'), (0.0, 0.01, 'WoodDark')], 7, ship @ Matrix.Translation((-0.045, 0, 0.345)), (True, False))
    s.beam(top, ship @ Vector((-0.045, 0, 0.425)), 0.007, 0.007, 'BarkDark', 0)
    lens(s, [(ship @ Vector((-0.047, 0, 0.424)), ship @ Vector((-0.047, 0, 0.378)), 0.003), (ship @ Vector((-0.085, 0.012, 0.418)), ship @ Vector((-0.085, 0.012, 0.376)), 0.004), (ship @ Vector((-0.12, -0.004, 0.416)), ship @ Vector((-0.12, -0.004, 0.385)), 0.003), (ship @ Vector((-0.15, 0.01, 0.405)), ship @ Vector((-0.15, 0.01, 0.4)), 0.001)], turn @ Vector((0, 1, 0)), 'Red', 4)
    for x, y, r in ((0.165, 0.012, 0.042), (0.145, 0.05, 0.036), (0.14, -0.04, 0.038), (0.09, 0.075, 0.033), (0.085, -0.072, 0.035), (0.02, 0.09, 0.028), (0.01, -0.09, 0.03), (-0.06, 0.09, 0.026), (-0.07, -0.09, 0.028)):
        flat = Vector((ship.translation.x, ship.translation.y, 0)) + ahead * x + across * y
        theta = math.atan2(flat.x, -(flat.y - 0.01))
        t = min((k / 60 for k in range(60)), key=lambda q: (Vector((over(theta, q, 0.07, low).x, over(theta, q, 0.07, low).y, 0)) - flat).length)
        puff(s, over(theta, t, lift(theta, t) + r * 0.25, low), r, foam, 7, 4)
    for x, y, z, r in ((0.215, 0.06, 0.05, 0.011), (0.2, -0.075, 0.062, 0.0125), (0.235, 0.01, 0.045, 0.009)): s.ball(ship @ Vector((x, y, z)), r, light, 6, 4)
    fin = over(0.95, 0.66, 0.075, low)
    lens(s, [(fin + Vector((-0.04, -0.045, -0.03)), fin + Vector((0.035, 0.035, -0.03)), 0.018), (fin + Vector((-0.012, -0.018, 0.05)), fin + Vector((0.036, 0.034, 0.04)), 0.012), (fin + Vector((0.025, 0.02, 0.105)), fin + Vector((0.046, 0.042, 0.1)), 0.003)], (0.73, -0.68, 0.1), 'SlateDark', 6)
    for side in (-1, 1): puff(s, fin + Vector((0.042 * side, 0.044 * side, -0.004)), 0.023, foam, 6, 4)
