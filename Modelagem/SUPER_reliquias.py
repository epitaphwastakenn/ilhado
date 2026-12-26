from AR_kit import *

shots = os.path.join(root, 'shots', 'modelos')
every = ('mare', 'nevasca', 'sol', 'diadema')
wanted = [a for a in args if a in every] or list(every)


def flat(part, bm, colors): part.absorb(closed(bm), colors, angle=8, smooth=True)


def round_blob(part, center, size, color, level=2, angle=50, warp=None, turned=None):
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=level, radius=1.0)
    for v in bm.verts:
        p = Vector((v.co.x, v.co.y, v.co.z))
        if warp: p = warp(p)
        p = Vector((p.x * size[0], p.y * size[1], p.z * size[2]))
        if turned: p = turned @ p
        v.co = P(*(Vector(center) + p))
    part.absorb(closed(bm), [color], angle=angle)


def crystal(part, base, axis, radius, length, color, tip=None, seg=6, waist=0.62):
    lathe(part, base, [(0, 0), (radius * 0.7, 0), (radius, length * 0.14), (radius * 0.86, length * waist, color), (0, length, tip or color)], color, axis, seg, 8)


def leaf(part, base, ahead, up, length, width, color):
    base, ahead, up = Vector(base), Vector(ahead).normalized(), Vector(up).normalized()
    sections = []
    for t, w, lift in ((0.0, 0.12, 0.0), (0.25, 0.75, 0.10), (0.5, 1.0, 0.14), (0.75, 0.72, 0.08), (1.0, 0.06, -0.06)):
        sections.append((base + ahead * length * t + up * length * lift, width * w, 0.012, ahead.cross(up), up))
    wing(part, sections, color)


def claw(part, side):
    arm = curve([(side * 0.215, 0.05, 0.0), (side * 0.30, 0.12, 0.0), (side * 0.285, 0.22, 0.01)], 5)
    tube(part, arm, [0.036, 0.04, 0.044, 0.046, 0.045, 0.042, 0.038, 0.036, 0.036, 0.038, 0.04], 'CrabRed', 8)
    lathe(part, (side * 0.297, 0.115, 0.0), [(0.0, -0.02), (0.05, -0.014), (0.054, 0.0), (0.05, 0.014), (0.0, 0.02)], 'CrabShell', (side * 0.2, 1, 0), 10)
    round_blob(part, (side * 0.283, 0.272, 0.01), (0.062, 0.07, 0.05), 'CrabRed')
    big = curve([(side * 0.315, 0.30, 0.01), (side * 0.345, 0.385, 0.012), (side * 0.285, 0.475, 0.016), (side * 0.205, 0.505, 0.02)], 5)
    tube(part, big, [0.05 * (1 - (i / 15) ** 1.6) + 0.003 for i in range(16)], 'CrabRed', 8, flat=0.8)
    small = curve([(side * 0.245, 0.305, 0.01), (side * 0.215, 0.36, 0.012), (side * 0.205, 0.43, 0.018)], 5)
    tube(part, small, [0.034 * (1 - (i / 10) ** 1.6) + 0.003 for i in range(11)], 'CrabShell', 8, flat=0.8)
    for y, x in ((0.335, 0.296), (0.375, 0.292), (0.415, 0.273)): round_blob(part, (side * x, y, 0.012), (0.012, 0.011, 0.014), 'Bone', 1)


def mare(part):
    lathe(part, (0, 0, 0), [(0.185, 0.0), (0.222, 0.0), (0.232, 0.012, 'BrassDark'), (0.222, 0.03, 'BrassDark'), (0.226, 0.095, 'Gold'), (0.24, 0.105, 'Gold'), (0.236, 0.125, 'Gold'), (0.205, 0.125, 'Gold'), (0.19, 0.03, 'BrassDark')], 'Gold', (0, 1, 0), 24, 30, False)
    for k in range(8):
        a = math.radians(k * 45 + 22.5)
        out = Vector((math.sin(a), 0, math.cos(a)))
        base = out * 0.221 + Vector((0, 0.112, 0))
        lathe(part, base, [(0.0, 0), (0.042, 0.0), (0.03, 0.05), (0.013, 0.105), (0.0, 0.118)], 'Gold', out * 0.22 + Vector((0, 1, 0)), 6, 30)
        round_blob(part, base + (out * 0.22 + Vector((0, 1, 0))).normalized() * 0.128, (0.019, 0.019, 0.019), 'EyeWhite', 1)
    for k in range(8):
        a = math.radians(k * 45)
        out = Vector((math.sin(a), 0, math.cos(a)))
        if k in (2, 6): continue
        if k == 0: continue
        size = 0.02
        lathe(part, out * 0.222 + Vector((0, 0.064, 0)), [(0.0, 0), (size * 1.25, 0.0, 'BrassDark'), (size * 1.2, 0.012, 'BrassDark'), (size, 0.014, 'SlimeLight'), (size * 0.55, 0.028, 'SlimeLight'), (0, 0.031, 'SlimeLight')], 'BrassDark', out, 8, 12)

    def wobble(p): return p * (1 + 0.05 * math.sin(p.x * 5 + 1) * math.cos(p.z * 4))
    round_blob(part, (0, 0.105, 0), (0.2, 0.105, 0.2), 'SlimeLight', 3, 60, wobble)
    for deg, low in ((28, -0.005), (68, 0.03), (150, 0.015), (205, -0.01), (310, 0.02)):
        a = math.radians(deg)
        out = Vector((math.sin(a), 0, math.cos(a)))
        path = curve([out * 0.17 + Vector((0, 0.15, 0)), out * 0.225 + Vector((0, 0.14, 0)), out * 0.248 + Vector((0, 0.10, 0)), out * 0.244 + Vector((0, low + 0.02, 0))], 4)
        tube(part, path, [0.026, 0.026, 0.026, 0.026, 0.026, 0.025, 0.024, 0.022, 0.021, 0.021, 0.022, 0.025, 0.027], 'SlimeLight', 7)
        round_blob(part, out * 0.244 + Vector((0, low + 0.014, 0)), (0.029, 0.032, 0.029), 'SlimeLight', 2)
    for x, y, z, r in ((0.09, 0.195, 0.08, 0.02), (-0.06, 0.2, 0.1, 0.014), (-0.12, 0.175, -0.05, 0.018)): round_blob(part, (x, y, z), (r, r * 0.7, r), 'EyeWhite', 1)
    compass(part, (0, 0.066, 0.228), 0.062)
    for side in (-1, 1): claw(part, side)
    round_blob(part, (0, 0.30, 0), (0.088, 0.118, 0.08), 'TreantBark', 3, 60, lambda p: Vector((p.x * (1 - 0.22 * p.y), p.y, p.z * (1 - 0.22 * p.y))))
    for k in range(5):
        a = math.radians(k * 72)
        points = []
        for i in range(7):
            t = -0.75 + i * 0.25
            r = math.sqrt(max(0, 1 - t * t)) * (1 - 0.22 * t)
            turned = a + 0.25 * math.sin(t * 3)
            points.append((math.sin(turned) * r * 0.089, 0.30 + t * 0.118, math.cos(turned) * r * 0.081))
        tube(part, points, [0.004, 0.009, 0.011, 0.012, 0.011, 0.009, 0.004], 'Poison', 5)
    stem = curve([(0, 0.41, 0), (0.008, 0.46, 0), (-0.004, 0.51, 0.004)], 4)
    tube(part, stem, [0.017, 0.016, 0.015, 0.014, 0.013, 0.012, 0.011, 0.01, 0.009], 'LeafMid', 6)
    leaf(part, (0, 0.5, 0), (1, 0.55, 0.15), (-0.5, 1, 0), 0.17, 0.085, 'LeafLight')
    leaf(part, (0, 0.485, 0), (-1, 0.5, 0.1), (0.5, 1, 0), 0.15, 0.078, 'LeafMid')
    leaf(part, (0, 0.505, 0), (0.05, 1, -0.35), (0, 0.35, 1), 0.13, 0.066, 'LeafLight')


def compass(part, center, size):
    front = Vector((0, 0.1, 1)).normalized()
    c = Vector(center)
    lathe(part, c, [(0.0, -0.02), (size, -0.02), (size * 1.12, 0.0, 'BrassDark'), (size * 1.08, 0.016, 'Gold'), (size * 0.88, 0.02, 'Gold'), (size * 0.84, 0.01, 'BrassDark'), (0.0, 0.01, 'Bone')], 'BrassDark', front, 18, 25)
    across = Vector((1, 0, 0))
    rise = front.cross(across)
    for k in range(8):
        a = math.radians(k * 45 + 14)
        along = across * math.sin(a) + rise * math.cos(a)
        long = size * (0.74 if k % 2 == 0 else 0.46)
        lathe(part, c + front * 0.016, [(0.0, 0), (size * 0.13, long * 0.16), (0.0, long)], ('GhostGlow' if k == 0 else 'GhostWoodDark') if k % 2 == 0 else 'BrassDark', along, 4, 10)
    lathe(part, c + front * 0.016, [(0.0, 0), (size * 0.17, 0.0), (size * 0.12, 0.014), (0.0, 0.018)], 'Gold', front, 8, 20)
    lathe(part, c + rise * size * 1.1, [(size * 0.16, 0), (size * 0.2, 0.012), (0.0, 0.03)], 'Gold', rise, 8, 20)


def antler(part, side):
    def limb(points, radii):
        path = curve(points, 4)
        cut = max(2, len(path) // 3)
        wide = [radii[0] + (radii[1] - radii[0]) * i / (len(path) - 1) for i in range(len(path))]
        for first, last, color in ((0, cut, 'BorealGreen'), (cut, cut * 2, 'LumeCyan'), (cut * 2, len(path) - 1, 'BorealPink')): tube(part, path[first:last + 1], wide[first:last + 1], color, 7)
    limb([(side * 0.12, 0.43, -0.06), (side * 0.235, 0.54, -0.09), (side * 0.29, 0.68, -0.07), (side * 0.215, 0.83, -0.03)], (0.027, 0.004))
    limb([(side * 0.215, 0.515, -0.085), (side * 0.32, 0.545, -0.03), (side * 0.375, 0.63, 0.0)], (0.02, 0.003))
    limb([(side * 0.27, 0.6, -0.085), (side * 0.36, 0.67, -0.08), (side * 0.385, 0.76, -0.06)], (0.018, 0.003))
    limb([(side * 0.283, 0.69, -0.065), (side * 0.2, 0.71, 0.0), (side * 0.165, 0.77, 0.03)], (0.015, 0.003))


def heart(p):
    lobe = abs(p.x)
    y = p.y * 0.86 + 0.52 * lobe ** 0.85 - 0.16
    pinch = 1 - 0.28 * max(0, -p.y)
    return Vector((p.x * pinch, y, p.z * (0.62 + 0.18 * max(0, p.y))))


def nevasca(part):
    for side in (-1, 1): antler(part, side)
    moon = []
    radii = []
    for i in range(29):
        t = -1 + 2 * i / 28
        a = math.radians(t * 142)
        moon.append((math.sin(a) * 0.285, 0.30 - math.cos(a) * 0.285, -0.015))
        radii.append(0.006 + 0.052 * (1 - abs(t) ** 2.2))
    tube(part, moon, radii, 'GhostBlue', 10, flat=0.72)
    for t in (-0.62, -0.36, 0.36, 0.62):
        a = math.radians(t * 142)
        c = Vector((math.sin(a) * 0.285, 0.30 - math.cos(a) * 0.285, -0.015))
        along = Vector((math.cos(a), math.sin(a), 0))
        r = 0.006 + 0.052 * (1 - abs(t) ** 2.2) + 0.006
        lathe(part, c, [(r - 0.012, -0.018), (r, -0.014), (r, 0.014), (r - 0.012, 0.018)], 'SteelGrayLight', along, 12, 30)
    round_blob(part, (0, 0.325, 0.02), (0.185, 0.18, 0.165), 'Ice', 2, 8, heart)
    for x, y, z, axis, r, h in ((0.075, 0.42, 0.0, (0.35, 1, 0.05), 0.04, 0.2), (-0.075, 0.42, -0.01, (-0.45, 1, 0.0), 0.036, 0.17), (0.0, 0.40, -0.05, (0.02, 1, -0.12), 0.046, 0.25), (0.13, 0.38, -0.02, (0.95, 0.9, -0.1), 0.028, 0.14), (-0.13, 0.37, -0.02, (-1.0, 0.75, -0.1), 0.03, 0.15)):
        crystal(part, (x, y, z), axis, r, h, 'Crystal', 'Frost')
    lathe(part, (0, 0.335, 0.105), [(0.0, -0.02), (0.052, 0.0), (0.03, 0.036), (0.0, 0.05)], 'CoreBlue', (0, 0.12, 1), 6, 8)
    lathe(part, (0, 0.332, 0.093), [(0.05, -0.02), (0.068, -0.012), (0.066, 0.014), (0.052, 0.018)], 'SteelGrayLight', (0, 0.12, 1), 6, 12)
    for a, b in (((0.06, 0.37, 0.115), (0.13, 0.45, 0.088)), ((-0.06, 0.36, 0.115), (-0.145, 0.42, 0.082)), ((0.0, 0.28, 0.118), (0.015, 0.205, 0.088))):
        mid = (Vector(a) + Vector(b)) / 2 + Vector((0.012, 0.0, 0.012))
        tube(part, [a, mid, b], [0.009, 0.007, 0.002], 'CoreBlue', 5)
    for k in range(9):
        t = -1 + 2 * k / 8
        base = (t * 0.115, 0.062 + abs(t) * 0.028, 0.012)
        lathe(part, base, [(0.0, 0), (0.034, 0.008), (0.03, 0.045), (0.0, 0.105)], 'YetiFur' if k % 2 else 'SnowShadow', (t * 0.8, 1, 0.42 - abs(t) * 0.2), 5, 20)
        lathe(part, (base[0], base[1], -0.045), [(0.0, 0), (0.034, 0.008), (0.03, 0.045), (0.0, 0.10)], 'YetiFur', (t * 0.8, 1, -0.45), 5, 20)
    for side in (-1, 1):
        fang = curve([(side * 0.075, 0.03, 0.03), (side * 0.085, -0.03, 0.045), (side * 0.066, -0.085, 0.052)], 4)
        tube(part, fang, [0.026, 0.025, 0.023, 0.021, 0.018, 0.015, 0.011, 0.007, 0.002], 'Bone', 7)
        lathe(part, (side * 0.074, 0.035, 0.029), [(0.022, -0.012), (0.031, -0.008), (0.031, 0.01), (0.022, 0.014)], 'SteelGrayLight', (side * 0.1, -1, 0.2), 8, 30)


def ribbon(part, points, width, colors):
    path = curve(points, 4)
    each = (len(path) - 1) / len(colors)
    for i, color in enumerate(colors):
        first, last = round(i * each), round((i + 1) * each)
        wide = [max(0.002, width * (1 - 0.75 * (n / (len(path) - 1)) ** 1.5)) for n in range(first, last + 1)]
        tube(part, path[first:last + 1], wide, color, 6, flat=0.45)


def turret(part, base, axis, size, lit):
    base, axis = Vector(base), Vector(axis).normalized()
    lathe(part, base, [(size * 0.82, -0.02), (size, 0.0, 'CastleStoneDark'), (size * 0.9, size * 0.35, 'CastleStoneDark'), (size * 0.82, size * 2.3, 'CastleStone'), (size * 1.16, size * 2.75, 'CastleStoneLight'), (size * 1.16, size * 3.1, 'CastleStoneLight'), (size * 0.8, size * 3.1, 'CastleStoneDark'), (0.0, size * 3.0, 'CastleStoneDark')], 'CastleStone', axis, 8, 20)
    guide = axis.cross(Vector((0, 0, 1))).normalized()
    depth = guide.cross(axis).normalized()
    turned = Matrix((guide, axis, depth)).transposed()
    for k in range(6):
        a = math.radians(k * 60 + 30)
        out = guide * math.sin(a) + depth * math.cos(a)
        block(part, base + axis * size * 3.32 + out * size * 0.94, (size * 0.42, size * 0.55, size * 0.42), 'CastleStoneLight', 0.002, turned)
    lathe(part, base + axis * size * 2.95, [(size * 0.66, 0), (size * 0.62, size * 0.35), (0.0, size * 2.2)], 'CastleRoof', axis, 7, 15)
    lathe(part, base + axis * size * 5.05, [(0.0, 0), (size * 0.17, size * 0.16), (0.0, size * 0.5)], lit, axis, 5, 10)
    for k in (-1, 0, 1):
        out = (depth + guide * k * 1.1).normalized()
        block(part, base + axis * size * 1.45 + out * size * 0.82, (size * 0.3, size * 0.72, size * 0.16), lit, 0.002, turned @ Matrix.Rotation(math.atan2(k * 1.1, 1), 3, 'Y'))


def diadema(part):
    def ring(deg, r, y):
        a = math.radians(deg)
        return Vector((math.sin(a) * r, y + 0.05 * math.cos(a), math.cos(a) * r * 0.94))
    glow = [ring(k * 10, 0.226, 0.2) for k in range(37)]
    tube(part, glow, 0.012, 'LumeWhite', 6)
    tube(part, [ring(k * 10, 0.226, 0.176) for k in range(37)], 0.006, 'LumeCyan', 5)
    tube(part, [ring(k * 10, 0.226, 0.224) for k in range(37)], 0.006, 'LumeCyan', 5)
    for middle, half, lift in ((0, 27, 0.0), (52, 18, 0.006), (-52, 18, 0.006), (95, 18, 0.016), (-95, 18, 0.016), (137, 17, 0.004), (-137, 17, 0.004), (180, 18, 0.02)):
        steps = max(4, round(half / 4))
        for r, y, thick, color in ((0.24, 0.2, 0.026, 'HollowSteelDark'), (0.247, 0.236, 0.014, 'AgedGold'), (0.247, 0.164, 0.014, 'AgedGold'), (0.262, 0.2, 0.009, 'AgedGoldDark')):
            tube(part, [ring(middle - half + 2 * half * i / steps, r, y + lift) for i in range(steps + 1)], thick, color, 6)
        for end in (-1, 1):
            p = ring(middle + end * half, 0.243, 0.2 + lift)
            along = (ring(middle + end * (half + 2), 0.243, 0.2 + lift) - p).normalized()
            lathe(part, p - along * 0.01, [(0.0, 0), (0.046, 0.0), (0.05, 0.008), (0.04, 0.02), (0.0, 0.022)], 'AgedGoldDark', along, 6, 20)
        if abs(middle) in (95, 180):
            gem = ring(middle, 0.268, 0.2 + lift)
            lathe(part, gem, [(0.026, -0.006), (0.024, 0.008), (0.0, 0.024)], 'GeodePink', Vector((gem.x, 0, gem.z)), 6, 8)
    front = Vector((0, 0.12, 1)).normalized()
    c = Vector((0, 0.285, 0.232))
    husk = lambda p: Vector((p.x * (1 - 0.16 * p.y), p.y + 0.12 * abs(p.x), p.z))
    round_blob(part, c - front * 0.026, (0.112, 0.128, 0.05), 'CavernRockDark', 2, 8, husk)
    lathe(part, c, [(0.112, -0.03), (0.121, 0.0, 'AgedGoldDark'), (0.112, 0.022, 'AgedGold'), (0.097, 0.026, 'AgedGold'), (0.09, 0.012, 'OldBone'), (0.078, 0.008, 'GeodePurple'), (0.0, -0.008, 'GeodePurple')], 'AgedGoldDark', front, 12, 18)
    rise = Vector((0, 1, -0.12)).normalized()
    for k in range(12):
        a = math.radians(k * 30 + 9)
        out = Vector((math.sin(a), 0, 0)) + rise * math.cos(a)
        crystal(part, c + out * 0.07 + front * 0.004, front - out * 0.55, 0.0145 + 0.003 * (k % 2), 0.055 + 0.018 * (k * 5 % 3), 'GeodePink' if k % 2 else 'GeodePurple', 'LumeWhite' if k % 3 == 0 else 'GeodePink', 5)
    crystal(part, c, front, 0.03, 0.108, 'GeodePink', 'LumeWhite', 6)
    for k in range(5):
        a = math.radians(k * 72 + 20)
        out = Vector((math.sin(a), 0, 0)) + rise * math.cos(a)
        crystal(part, c + out * 0.022, front + out * 0.75, 0.02, 0.072, 'LumeWhite', 'GeodePink', 5)
    for x, y, z, axis, r, h, low, tip in ((0.0, 0.36, 0.195, (0, 1, -0.06), 0.044, 0.36, 'VeilBlue', 'LumeWhite'), (0.058, 0.36, 0.185, (0.2, 1, -0.08), 0.034, 0.27, 'LumeCyan', 'LumeWhite'), (-0.058, 0.36, 0.185, (-0.2, 1, -0.08), 0.034, 0.27, 'LumeCyan', 'LumeWhite'), (0.103, 0.335, 0.175, (0.46, 1, -0.1), 0.026, 0.19, 'VeilBlue', 'LumeCyan'), (-0.103, 0.335, 0.175, (-0.46, 1, -0.1), 0.026, 0.19, 'VeilBlue', 'LumeCyan'), (0.03, 0.37, 0.155, (0.1, 1, -0.24), 0.028, 0.25, 'LumeBlue', 'LumeCyan'), (-0.03, 0.37, 0.155, (-0.1, 1, -0.24), 0.028, 0.25, 'LumeBlue', 'LumeCyan')): crystal(part, (x, y, z), axis, r, h, low, tip, 6, 0.72)
    for deg, size in ((52, 0.037), (-52, 0.037), (95, 0.028), (-95, 0.028)):
        p = ring(deg, 0.243, 0.245)
        turret(part, p, Vector((p.x * 0.75, 1.0, p.z * 0.25)), size, 'TorchGlow')
    for deg, tall in ((137, 0.15), (-137, 0.15), (180, 0.18), (158, 0.1), (-158, 0.1)):
        p = ring(deg, 0.243, 0.25)
        crystal(part, p, Vector((p.x, 1.0, p.z * 0.6)), 0.024, tall, 'LumeViolet', 'LumeCyan', 5)
    for side in (-1, 1):
        for deg, long, sway in ((74, 0.29, 0.02), (90, 0.24, -0.02), (106, 0.3, 0.025), (122, 0.22, -0.02)):
            p = ring(side * deg, 0.247, 0.165)
            out = Vector((p.x, 0, p.z)).normalized()
            ribbon(part, [p, p + out * 0.035 + Vector((0, -long * 0.32, sway)), p - out * 0.005 + Vector((0, -long * 0.68, -sway)), p + out * 0.03 + Vector((0, -long, sway))], 0.015, ('GeodePink', 'LumeViolet', 'LumeCyan', 'LumeWhite'))
    top = Vector((0, 0.15, 0.262))
    tube(part, [top + Vector((0, 0.03, -0.01)), top + Vector((0, 0.0, 0.004))], 0.008, 'AgedGoldDark', 6)
    lathe(part, top, [(0.0, 0.004), (0.02, 0.0), (0.031, -0.016), (0.036, -0.052), (0.053, -0.078), (0.055, -0.088, 'AgedGoldDark'), (0.042, -0.086, 'LumeCyan'), (0.0, -0.07, 'LumeCyan')], 'AgedGold', (0, 1, 0), 10, 30)
    round_blob(part, top + Vector((0, -0.095, 0)), (0.015, 0.018, 0.015), 'LumeWhite', 1)


def sol(part):
    c = Vector((0, 0.335, 0))
    front = Vector((0, 0, 1))
    lathe(part, c, [(0.0, -0.02), (0.075, -0.02, 'LichPurple'), (0.082, -0.036, 'Gold'), (0.098, -0.036, 'Gold'), (0.105, -0.02, 'Gold'), (0.15, -0.02, 'LichPurple'), (0.158, -0.036, 'Gold'), (0.198, -0.02, 'Gold'), (0.204, 0.0, 'Gold'), (0.198, 0.022, 'Gold'), (0.172, 0.034, 'Gold'), (0.158, 0.018, 'BrassDark'), (0.0, 0.018, 'LichPurple')], 'Gold', front, 28, 30, False)
    for k in range(14):
        deg = k * 360 / 14 + 360 / 28
        a = math.radians(deg)
        out = Vector((math.sin(a), math.cos(a), 0))
        if out.y < -0.72: continue
        if k % 2 == 0:
            side = Vector((math.cos(a), -math.sin(a), 0))
            path = curve([c + out * 0.185, c + out * 0.235 + side * 0.006, c + out * 0.305 + side * 0.03], 4)
            tube(part, path, [0.03, 0.029, 0.027, 0.025, 0.022, 0.018, 0.013, 0.008, 0.002], 'Bone', 7, flat=0.8)
            lathe(part, c + out * 0.19, [(0.02, 0), (0.034, 0.004), (0.033, 0.02), (0.024, 0.024)], 'BrassDark', out, 8, 30)
        else: lathe(part, c + out * 0.19, [(0.0, 0), (0.026, 0.0), (0.02, 0.03), (0.0, 0.075)], 'Gold', out, 4, 20)
    outline = [(-0.135, 0.004), (-0.085, 0.05), (-0.03, 0.07), (0.03, 0.07), (0.085, 0.05), (0.135, 0.004), (0.085, -0.042), (0.03, -0.06), (-0.03, -0.06), (-0.085, -0.042)]
    plate(part, outline, 0.024, 'EyeWhite', lambda p: c + Vector((p.x, p.y, 0.026 + p.z)), 0.008)
    lathe(part, c + Vector((0, 0.004, 0.036)), [(0.0, 0), (0.058, 0.0), (0.054, 0.012, 'LichPurple'), (0.036, 0.018, 'LichGlow'), (0.02, 0.022, 'EyeBlack'), (0.0, 0.026, 'EyeBlack')], 'LichPurple', front, 14, 20)
    round_blob(part, c + Vector((0.018, 0.03, 0.058)), (0.01, 0.01, 0.006), 'EyeWhite', 1)
    brow = curve([c + Vector((-0.145, 0.04, 0.03)), c + Vector((-0.06, 0.098, 0.032)), c + Vector((0.06, 0.098, 0.032)), c + Vector((0.145, 0.04, 0.03))], 5)
    tube(part, brow, [0.004 + 0.009 * math.sin(math.pi * i / 15) for i in range(16)], 'Gold', 6)
    tear = curve([c + Vector((0.03, -0.055, 0.03)), c + Vector((0.044, -0.1, 0.032)), c + Vector((0.034, -0.135, 0.032))], 4)
    tube(part, tear, [0.012, 0.012, 0.011, 0.011, 0.01, 0.009, 0.008, 0.006, 0.003], 'LichGlow', 6)
    curl = curve([c + Vector((-0.05, -0.05, 0.03)), c + Vector((-0.09, -0.095, 0.032)), c + Vector((-0.128, -0.085, 0.032)), c + Vector((-0.118, -0.06, 0.032))], 4)
    tube(part, curl, [0.011, 0.011, 0.01, 0.01, 0.01, 0.009, 0.009, 0.008, 0.007, 0.007, 0.006, 0.005, 0.003], 'LichGlow', 6)
    block(part, (0, 0.062, 0), (0.33, 0.11, 0.2), 'MechaGray', 0.018)
    block(part, (0, 0.012, 0), (0.37, 0.024, 0.235), 'MetalDark', 0.008)
    block(part, (0, 0.124, 0), (0.27, 0.026, 0.15), 'MechaYellow', 0.008)
    for x in (-0.066, 0, 0.066): block(part, (x, 0.062, 0.1), (0.042, 0.058, 0.014), 'Fire', 0.005)
    for x in (-0.099, -0.033, 0.033, 0.099): block(part, (x, 0.062, 0.104), (0.014, 0.074, 0.018), 'MetalDark', 0.004)
    for side in (-1, 1):
        pipe = curve([(side * 0.15, 0.055, 0.02), (side * 0.215, 0.06, 0.02), (side * 0.232, 0.11, 0.02), (side * 0.236, 0.185, 0.02)], 4)
        tube(part, pipe, 0.022, 'MetalLight', 9)
        lathe(part, (side * 0.236, 0.175, 0.02), [(0.018, 0), (0.03, 0.0), (0.031, 0.034), (0.022, 0.034, 'Ember'), (0.0, 0.026, 'Ember')], 'MetalDark', (side * 0.05, 1, 0), 10, 30, False)
        for y in (0.04, 0.085): lathe(part, (side * 0.142, y, 0.1), [(0.0, 0), (0.011, 0.0), (0.008, 0.008), (0, 0.009)], 'MetalLight', front, 6, 20)
    spine = curve([(0.0, 0.10, -0.075), (0.01, 0.25, -0.135), (0.0, 0.44, -0.15), (0.0, 0.60, -0.115), (0.0, 0.672, -0.02), (0.0, 0.655, 0.075)], 4)
    beads = [spine[i] for i in range(0, len(spine), 2)]
    for i, p in enumerate(beads):
        t = i / (len(beads) - 1)
        ahead = (beads[min(i + 1, len(beads) - 1)] - beads[max(i - 1, 0)]).normalized()
        r = 0.05 - 0.018 * t
        lathe(part, p, [(0.0, -0.036), (r * 0.7, -0.034), (r, -0.008), (r * 1.04, 0.012), (r * 0.72, 0.036), (0.0, 0.038)], 'ScorpionAmber', ahead, 9, 34)
        lathe(part, p, [(r * 0.95, 0.002), (r * 1.13, 0.006), (r * 1.12, 0.017), (r * 0.95, 0.02)], 'Gold', ahead, 9, 30)
    round_blob(part, (0, 0.648, 0.112), (0.04, 0.042, 0.052), 'ScorpionAmber', 2)
    sting = curve([(0, 0.64, 0.145), (0, 0.61, 0.185), (0, 0.555, 0.185)], 4)
    tube(part, sting, [0.026, 0.025, 0.023, 0.021, 0.018, 0.014, 0.01, 0.006, 0.002], 'Poison', 7)


for name in wanted:
    reset()
    part = Part(name)
    globals()[name](part)
    parts = [part.build()]
    report(parts)
    if 'exporta' in args: export('SUPER/' + name, parts)
    if 'fotos' in args:
        cull()
        os.makedirs(shots, exist_ok=True)
        preview(os.path.join(shots, name + '.png'), (25, 115, 205), 16, 560)
