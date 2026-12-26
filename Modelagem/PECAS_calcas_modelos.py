from PECAS_calcas_kit import *


def jeans(snug=False):
    t = Calca(snug)
    fold = crumple((0.415, 180, 0.018, 0.007), (0.37, 180, 0.016, 0.005), (0.24, 20, 0.018, 0.005), (0.2, 200, 0.016, 0.004))
    cloth = ramp((0.15, 0.0075), (0.3, 0.0085), (0.42, 0.0125), (0.55, 0.012), (0.7, 0.0115))
    t.lower(lambda u, y: 0.0105, lambda u, y: cloth(y) + min(0.006, fold(u, y)), [0.7, 0.65, 0.6, 0.55, 0.505, 0.465, 0.43, 0.395, 0.355, 0.31, 0.26, 0.21, 0.165])
    t.waistband(0.944, 0.984, 0.0135, 'pants', 24)
    if not snug:
        for u in (24, 78, 135, 225, 282, 336): t.stamp(t.bare(t.T), u, 0.963, box(0.0065, 0.026, 6, 6), 0.0185, 'pantsDark', bevel=0.12, sink=0.004)
        button(t, t.bare(t.T), 0, 0.964, 0.0115, 'brass', 0.019, 9)
    t.fly('stitching')
    t.frontPockets('stitching')
    for way in (-1, 1): t.backPocket(180 - way * 33, line='stitching', slot='pantsTrim')
    for side in (-1, 1):
        t.seam(t.flanks[side], [(0, 0.88 if snug else 0.935), (0, 0.8), (0, 0.7), (0, 0.55), (0, 0.4), (0, 0.25), (0, 0.17)], 'stitching', 0.0022, 0.0022, 11)
        t.fringe(side, 0.165, 18, 0.02, 'pantsTrim', 0.002, 4, sink=0.004)

    def rip(side, u, y, w, h, threads, seed, spin=0.0):
        dice = random.Random(seed)
        leg = t.legs[side]
        n = 14 if w > 0.042 else 10
        outline = [(w * math.sin(math.tau * k / n), h * math.cos(math.tau * k / n) * (1.0 if k % 2 else 0.84)) for k in range(n)]
        big = 0.03 if h > 0.025 else 0.06
        t.pool(leg, u, y, [(a + math.copysign(0.0075, a) * (1.5 if k % 2 else 0.6), b * 1.16 + math.copysign(0.004, b) * (1.7 if k % 2 else 0.5)) for k, (a, b) in enumerate(outline)], 0.0058, 'outfitSuit', spin=spin, bevel=0.03, step=big, dome=-0.006)
        t.pool(leg, u, y, outline, 0.0082, 'skin', spin=spin, bevel=0.0, step=big, sink=0.003, dome=0.0015)
        for k in range(threads):
            level = h * ((k + 0.5) / threads * 2 - 1) * 0.86
            reach = w * math.sqrt(max(0.1, 1 - (level / h) ** 2)) * 1.08
            t.strap(leg, [t.reach(leg, u, y, x, level + dice.uniform(-0.002, 0.002) - 0.004 * (1 - (x / reach) ** 2)) for x in (-reach, -reach * 0.3, reach * 0.35, reach)], 0.0021, 0.0125, 'outfitSuit', 4, 0.004, round_=0.6)

    rip(1, 2, 0.43, 0.058, 0.043, 4, 1)
    rip(-1, -10, 0.462, 0.05, 0.017, 1, 2)
    rip(-1, 10, 0.408, 0.046, 0.0145, 1, 5)
    rip(1, -14, 0.341, 0.03, 0.01, 0, 8)

    def patch(side, u, y, w, h, slot, spin):
        leg = t.legs[side]
        t.pool(leg, u, y, box(w, h, 7, 12), 0.0048, slot, spin=spin, bevel=0.05, step=0.045)
        c, s = math.cos(math.radians(spin)), math.sin(math.radians(spin))
        for x, z, tall in ((-0.8, 0.45, 1), (-0.8, -0.45, 1), (0.8, 0.45, 1), (0.8, -0.45, 1), (-0.4, 0.82, 0), (0.4, 0.82, 0), (-0.4, -0.82, 0), (0.4, -0.82, 0)):
            x, z = x * w, z * h
            t.stamp(leg, *t.reach(leg, u, y, x * c + z * s, z * c - x * s), box(0.0014, 0.0062, 4, 4) if tall else box(0.0062, 0.0014, 4, 4), 0.0066, 'stitching', spin, wall=False)

    patch(-1, 22, 0.585, 0.036, 0.04, 'pantsDark', -7)
    t.pool(t.legs[-1], 22, 0.585, star(5, 0.021, 0.5), 0.0068, 'outfitGold', spin=6, bevel=0.1, sink=0.003)
    patch(1, 46, 0.575, 0.031, 0.034, 'pantsTrim', 8)
    c, m, w = frame_at(t.T, 146, 0.872, 0.008)
    for x, long, spin in ((-0.012, 0.13, -5), (0.014, 0.105, 9)):
        tail(t, [c + m @ np.array((x, 0.004, 0)), c + m @ np.array((x * 1.6, -0.05, 0.014)), c + m @ np.array((x * 2.2 + spin * 0.0006, -long, 0.004))], m[:, 2], [0.016, 0.028, 0.006], 'outfitRibbon', lambda p: drape(p, 0.7, 0.9, 0.7, 0.05), 0.005, None, 4)
    return t


def jogger(snug=False):
    t = Calca(snug)
    fold = crumple((0.42, 180, 0.018, 0.008), (0.37, 170, 0.018, 0.008), (0.325, 20, 0.014, 0.006))
    cloth = ramp((0.16, 0.0055), (0.225, 0.0055), (0.24, 0.01), (0.3, 0.0105), (0.335, 0.0185), (0.38, 0.0225), (0.47, 0.021), (0.6, 0.0185), (0.7, 0.0145))
    t.lower(lambda u, y: ramp((0.745, 0.0135), (0.86, 0.0125), (0.93, 0.0095))(y), lambda u, y: cloth(y) + fold(u, y) * float(smooth(0.29, 0.32, y)), [0.7, 0.65, 0.6, 0.55, 0.505, 0.465, 0.43, 0.395, 0.35, 0.31, 0.24, 0.225, 0.165], hemSlot='black')
    t.waistband(0.94, 0.986, 0.0145, 'pantsDark', 36, 0.8)
    if not snug:
        for way in (-1, 1):
            path = [t.T(way * a, y, h) for a, y, h in ((5, 0.962, 0.009), (8, 0.94, 0.01), (10, 0.905, 0.006), (11, 0.868 if way > 0 else 0.852, 0.006))]
            t.tube([p for p, _, _ in path], 0.0044, 'outfitSuit', [w for _, _, w in path], 5)
            p, _, w = path[-1]
            t.tube([p, p - (0, 0.02, 0)], [0.0058, 0.0054], 'metalLight', w, 5)
    for side in (-1, 1):
        leg, flank = t.legs[side], t.flanks[side]
        t.band(t.bare(leg), 0.16, 0.232, 0.0118, 'pantsDark', 20, ((0, -0.002), (0.06, 0.94), (0.94, 0.96), (1, 0.6)), 0.78)
        for drop, half, slot in ((0.0, 0.017, 'outfitSuit'), (0.036, 0.0085, 'outfitCoral'), (0.057, 0.0045, 'outfitSuit')): t.strap(leg, [(96, 0.665 - drop), (60, 0.632 - drop), (20, 0.585 - drop), (-20, 0.538 - drop), (-58, 0.508 - drop)], half, 0.0036, slot, 8, round_=0.92)
        for x, half, slot in ((0, 0.0145, 'pantsDark'), (-6.6, 0.003, 'outfitSuit'), (6.6, 0.003, 'outfitSuit')): t.strap(flank, [(x, 0.888 if snug else 0.938), (x, 0.8), (x, 0.7), (x, 0.6), (x, 0.45), (x, 0.32), (x, 0.236)], half, lambda f, low=0.0058 if half < 0.01 else 0.0044: low if f < 0.85 else low - 0.0032, slot, 10, round_=0.9)
        t.panel(leg, lambda y: -40, lambda y: 40, 0.362, 0.462, 4, 3, 0.0045, 'pantsDark', puff=0.004)
        for y in (0.39, 0.412, 0.434): t.strap(leg, [(-28, y), (0, y - 0.004), (28, y)], 0.0034, 0.0105, 'pants', 4, round_=0.6)
        if snug: continue
        t.strap(t.T, [(side * 30, 0.905), (side * 42, 0.868), (side * 52, 0.832)], 0.0068, 0.003, 'black', 4, round_=0.8)
        t.strap(t.T, [(side * 30, 0.905), (side * 42, 0.868), (side * 52, 0.832)], 0.0018, 0.0052, 'metalLight', 4, round_=0.7)
        p, _, w = t.T(side * 30.5, 0.9, 0.006)
        t.tube([p, p - (0, 0.024, -0.002)], [0.0034, 0.0046], 'outfitCoral', w, 5)
    t.backPocket(147, slot='pantsDark', line=None)
    return t


def cargo(snug=False):
    t = Calca(snug)
    fold = crumple((0.45, 160, 0.022, 0.009), (0.385, 200, 0.022, 0.01), (0.275, 10, 0.018, 0.009), (0.21, 180, 0.018, 0.01), (0.155, 0, 0.015, 0.009))
    cloth = ramp((0.1, 0.03), (0.13, 0.041), (0.2, 0.0435), (0.3, 0.0425), (0.36, 0.036), (0.45, 0.032), (0.6, 0.0265), (0.7, 0.018))
    inner = lambda u: 1 - 0.2 * max(0, math.cos(math.radians(u - 270)))
    t.lower(lambda u, y: ramp((0.745, 0.0165), (0.86, 0.0135), (0.94, 0.0095))(y), lambda u, y: min(0.05, (cloth(y) + fold(u, y) * (1 if y > 0.32 else 0.45)) * inner(u)), [0.7, 0.65, 0.6, 0.55, 0.505, 0.465, 0.43, 0.395, 0.35, 0.3, 0.262, 0.23, 0.195, 0.16, 0.122, 0.1], legSlot=lambda side, i, r, u, y: 'pantsDark' if y < 0.12 else 'pants', shin=True, tuck=None, waist=0.984)
    if not snug:
        t.band(t.bare(t.T), 0.946, 0.974, 0.018, 'black', 24, thin)
        t.stamp(t.bare(t.T), 0, 0.96, box(0.026, 0.0185, 5, 12), 0.025, 'metalLight', bevel=0.12, sink=0.014)
        t.stamp(t.bare(t.T), 0, 0.96, box(0.015, 0.009, 5, 8), 0.027, 'black', sink=0.02)
        p, n, w = t.T(-16, 0.955, 0.012)
        t.tube([p + n * 0.004 + (0, 0.006, 0), p + n * 0.012 - (0, 0.05, 0), p + n * 0.012 - (0.006, 0.105, 0)], [0.0125] * 3, 'black', [w, w, drape(p - (0, 0.1, 0), 0.5)], 4, n, 0.3)
    t.fly('pantsDark')
    t.frontPockets('pantsDark')
    for way in (-1, 1): t.bag(t.T, 180 - way * 33, 0.852, 0.041, 0.034, 0.006, 'pants', 'pantsDark', 'metalLight')
    for side in (-1, 1):
        leg = t.legs[side]
        t.bag(leg, 92, 0.545, 0.054, 0.062, 0.019, 'pantsTrim', 'pantsDark', 'metalLight')
        t.bag(leg, 96, 0.3, 0.04, 0.043, 0.014, 'pantsTrim', 'pantsDark', 'metalLight')
        t.strap(leg, [(-42, 0.455), (0, 0.462), (42, 0.455)], 0.0024, 0.003, 'pantsDark', 6)
        t.strap(leg, [(-42, 0.375), (0, 0.367), (42, 0.375)], 0.0024, 0.003, 'pantsDark', 6)
        p, n, w = leg(62, 0.118, 0.006)
        t.blob(p, (0.0105, 0.0125, 0.008), 'black', w, look(n, (0, 1, 0)), 2.5, 2.5, 4, 7)
        for x in (-0.007, 0.007): t.tube([p, p + n * 0.006 - (0, 0.02, 0) + np.cross((0, 1, 0), n) * x, p + n * 0.004 - (0, 0.044, 0) + np.cross((0, 1, 0), n) * x * 1.6], 0.0028, 'outfitSuit', w, 4)
        t.band(leg, 0.634, 0.656, 0.0062, 'black', 12, thin)
        buckle(t, leg, 34, 0.645, 0.0165, 0.0165, 'metalLight', 0.011, 'black')
        loop = [t.flanks[side](mix(-44, 40, k / 7), 0.905 - 0.15 * math.sin(math.pi * k / 7) ** 0.7, 0.008 + 0.012 * math.sin(math.pi * k / 7)) for k in range(8)]
        if snug: loop = loop[1:-1]
        t.ribbon([q for q, _, _ in loop], [m for _, m, _ in loop], 0.0088, 'black', [w for _, _, w in loop], 0.005)
        if not snug:
            for u in (-44, 40): t.stamp(t.flanks[side], u, 0.905, box(0.012, 0.012, 5, 8), 0.0125, 'metalLight', bevel=0.12, sink=0.002)
    return t


def sport(snug=False):
    t = Calca(snug)
    wide = ramp((0.47, 0.034), (0.56, 0.029), (0.7, 0.018))
    inner = lambda u: 1 - 0.3 * max(0, math.cos(math.radians(u - 270)))
    wave = lambda u, y: 0.0042 * math.cos(math.radians(u * 5 + 20)) * float(smooth(0.66, 0.49, y))
    t.lower(lambda u, y: ramp((0.745, 0.016), (0.86, 0.0125), (0.93, 0.0095))(y) + 0.0022 * math.cos(math.radians(u * 12)) * float(smooth(0.86, 0.93, y)), lambda u, y: (wide(y) + wave(u, y)) * inner(u), [0.7, 0.655, 0.61, 0.57, 0.53, 0.497], hem=0.88)
    t.waistband(0.938, 0.986, 0.0145, 'outfitSuit', 36, 0.8)
    if not snug:
        t.band(t.bare(t.T), 0.955, 0.967, 0.0165, 'pantsDark', 24, thin)
        for way in (-1, 1):
            path = [t.T(way * a, y, h) for a, y, h in ((4, 0.962, 0.009), (8, 0.935, 0.011), (12, 0.9, 0.006), (13, 0.862 if way > 0 else 0.846, 0.006))]
            t.tube([p for p, _, _ in path], 0.0042, 'outfitSuit', [w for _, _, w in path], 6)
            p, _, w = path[-1]
            t.blob(p - (0, 0.004, 0), (0.0062, 0.008, 0.0062), 'pantsDark', w, None, 2, 2, 4, 6)
    t.seam(t.T, [(0, y) for y in np.linspace(0.755, 0.88 if snug else 0.93, 5)], 'pantsDark', 0.0018, 0.0022, 5)
    for side in (-1, 1):
        leg, flank = t.legs[side], t.flanks[side]
        high = 0.89 if snug else 0.936
        t.strap(flank, [(0, high), (0, 0.8), (0, 0.7), (0, 0.6), (0, 0.5)], ramp((0, 0.017), (0.5, 0.024), (1, 0.042)), 0.0032, 'outfitSuit', 11, round_=0.94)
        for x, end in ((-1, -20.5), (1, 20.5)): t.strap(flank, [(x * 8.4, high), (x * 9.5, 0.8), (x * 12, 0.7), (x * 15.5, 0.6), (end, 0.5)], 0.0046, 0.0052, 'pantsDark', 11, round_=0.8)
        t.pool(flank, 0, 0.565, [(-0.0045, 0.03), (0.0145, 0.03), (0.005, 0.0065), (0.0145, 0.0065), (-0.0095, -0.034), (-0.0015, -0.004), (-0.0135, -0.004)], 0.0062, 'pants', bevel=0.06, sink=0.002)
        t.band(leg, 0.504, 0.518, 0.0035, 'outfitSuit', 16, thin)
        t.band(leg, 0.527, 0.534, 0.0035, 'pantsDark', 16, thin)
    under = Calca(snug)
    under.lift_l = lambda u, y: 0.0034 + 0.0015 * float(smooth(0.47, 0.6, y)) + 0.0038 * float(smooth(0.34, 0.25, y))
    rings = []
    leg = under.legs[1]
    for y in (0.62, 0.56, 0.5, 0.46, 0.43, 0.4, 0.36, 0.31, 0.25, 0.19):
        rings.append([t.add(*[leg(u, y)[k] for k in (0, 2)]) for u in np.arange(0, 360, 22.5)])
    for a, b in zip(rings, rings[1:]): t.bridge(a, b, 'pantsDark')
    t.rim(rings[-1], leg_station(1, 0.19)[0], 0.85, 'black', -1)
    t.band(leg, 0.186, 0.206, 0.0022, 'outfitSuit', 16, thin)
    t.band(leg, 0.214, 0.221, 0.0022, 'pants', 16, thin)
    for u, y in ((0, 0.43), (-24, 0.4535), (24, 0.4535), (-24, 0.4065), (24, 0.4065), (0, 0.477), (0, 0.383)): t.pool(leg, u, y, circle(6, 0.0235, 2, 0), 0.0105, 'pants', bevel=0.2, dome=0.002, step=0.05)
    return t


def flare(snug=False):
    t = Calca(snug)
    fold = crumple((0.415, 180, 0.018, 0.005), (0.6, 0, 0.018, 0.003))
    cloth = ramp((0.095, 0.092), (0.14, 0.077), (0.2, 0.058), (0.26, 0.042), (0.31, 0.03), (0.36, 0.0185), (0.43, 0.0095), (0.55, 0.0085), (0.7, 0.0095))
    limit = ramp((0.09, 0.05), (0.2, 0.042), (0.3, 0.03), (0.4, 0.02))

    def leg_(u, y):
        way = max(0.0, math.cos(math.radians(u - 270)))
        front = max(0.0, math.cos(math.radians(u))) ** 2 * float(smooth(0.2, 0.1, y))
        ripple = 0.006 * math.cos(math.radians(u * 4)) * float(smooth(0.26, 0.1, y))
        return mix(cloth(y), min(cloth(y), limit(y)), way) * (1 - 0.34 * front) + fold(u, y) + ripple

    t.lower(lambda u, y: 0.0098, leg_, [0.7, 0.65, 0.59, 0.53, 0.475, 0.43, 0.395, 0.355, 0.31, 0.26, 0.205, 0.155, 0.123, 0.105], legSlot=lambda side, i, r, u, y: 'pantsDark' if y < 0.12 else 'pants', hem=0.9, shin=True)
    t.waistband(0.93, 0.988, 0.014, 'pants', 28)
    if not snug:
        for way in (-1, 1):
            for y in (0.972, 0.945): t.stamp(t.bare(t.T), way * 11, y, circle(9, 0.0098), 0.0185, 'brass', dome=0.003, bevel=0.15, sink=0.01, rigid=True)
        t.band(t.bare(t.T), 0.927, 0.934, 0.0155, 'pantsDark', 24, wedge)
    high = 0.88 if snug else 0.925
    for way in (-1, 1):
        t.seam(t.T, [(way * 17, high), (way * 21, 0.86), (way * 25, 0.8)], 'pantsDark', 0.0022, 0.0026, 5)
        t.pool(t.T, 180 - way * 33, 0.852, [(-0.038, 0.032), (0.038, 0.032), (0.038, -0.018), (0, -0.036), (-0.038, -0.018)], 0.005, 'pantsTrim', round_=0.14)
        t.stamp(t.T, 180 - way * 33, 0.86, circle(7, 0.0072), 0.0085, 'brass', dome=0.002, rigid=True)
    for side in (-1, 1):
        leg = t.legs[side]
        t.seam(leg, [(2, 0.7), (2, 0.55), (2, 0.4), (2, 0.25), (2, 0.12)], 'pantsTrim', 0.0024, 0.0034, 12)
        t.panel(leg, lambda y: 90 - ramp((0.105, 40), (0.36, 1.5))(y), lambda y: 90 + ramp((0.105, 40), (0.36, 1.5))(y), 0.106, 0.36, 6, 6, 0.0034, 'outfitCream')
        for way in (-1, 1): t.strap(leg, [(90 + way * ramp((0.105, 40), (0.36, 1.5))(y), y) for y in (0.362, 0.3, 0.235, 0.17, 0.107)], 0.0045, 0.007, 'pantsDark', 8, round_=0.75)
        for u, y, r, petal, spin in ((88, 0.178, 0.034, 'outfitCoral', 10), (64, 0.153, 0.0195, 'outfitGold', 40), (114, 0.158, 0.022, 'outfitRose', 5), (90, 0.255, 0.023, 'outfitRose', 30)): flower_on(t, leg, u, y, r, petal, 'outfitCream' if petal == 'outfitGold' else 'outfitGold', spin, 0.0075, False)
        for u, y, r, petal, spin in ((38, 0.185, 0.022, 'outfitGold', 12), (22, 0.15, 0.028, 'outfitCream', 30), (146, 0.19, 0.026, 'outfitCream', 20), (160, 0.148, 0.019, 'outfitGold', 0)): flower_on(t, leg, u, y, r, petal, 'outfitCoral' if petal != 'outfitCoral' else 'outfitGold', spin, 0.005, False)
        for u, y, spin in ((44, 0.215, 30), (13, 0.18, -30), (152, 0.225, -25)): t.pool(leg, u, y, [(0, 0.017), (0.007, 0.004), (0, -0.014), (-0.007, 0.004)], 0.004, 'outfitLeaf', spin=spin, bevel=0.0)
    return t


def punk(snug=False):
    t = Calca(snug)
    half = [0.0]
    for i in range(12): half.append(half[-1] + 30 * (0.8 if i % 2 == 0 else 0.2))
    half[-1] = 180.0
    fold = crumple((0.41, 180, 0.03, 0.0035))
    cloth = ramp((0.15, 0.0105), (0.3, 0.0115), (0.42, 0.0135), (0.7, 0.0145))

    def checks(column_, y):
        cell = math.floor((0.745 - y) / 0.066 + 1e-6)
        line = (0.745 - y) / 0.066 - cell < 0.2 and y < 0.67 and cell % 2 == 0 or abs(y - 0.8605) < 0.004
        if column_ % 4 == 1 or line: return 'outfitCream'
        a, b = column_ % 4 == 2, cell % 2 == 1
        return 'black' if a and b else 'pantsDark' if a or b else 'pants'

    rowsLeg = sorted({round(0.745 - 0.066 * k - d, 4) for k in range(1, 10) for d in (0.0132, 0.066)}, reverse=True)
    rowsLeg = [0.679] + [r for r in rowsLeg if 0.14 < r < 0.67]
    t.lower(lambda u, y: 0.0145, lambda u, y: cloth(y) + fold(u, y) + 0.0105 * math.exp(-((y - 0.385) / 0.06) ** 2) * max(0.0, math.cos(math.radians(u))) ** 0.7, rowsLeg, slot=lambda part, c, i, u, y: checks(c, y), legSlot=lambda side, i, r, u, y: checks(i, y), waist=0.984, levels=[0.745, 0.779, 0.813, 0.854, 0.867, 0.925], half=half, turns=[0.8, 0.2] * 8, tuck=None, tight=0.0105)
    if not snug:
        t.band(t.bare(t.T), 0.94, 0.976, 0.021, 'black', 22, thin)
        t.studs([24 + 24 * k for k in range(14)], 0.958, 'metalLight', 0.02, 0.0078)
        t.stamp(t.bare(t.T), 0, 0.958, box(0.027, 0.0225, 5, 12), 0.0255, 'metalLight', bevel=0.12, sink=0.012)
        t.stamp(t.bare(t.T), 0, 0.958, box(0.016, 0.0115, 5, 8), 0.0275, 'black', sink=0.018)
    t.fly('black', curved=False)
    left = t.flanks[-1]
    for drop, a, b, count, size in ((0.11, -34, 38, 10, 0.0086), (0.175, -26, 30, 10, 0.0088)):
        line = []
        for k in range(count):
            f = k / (count - 1)
            q, n, _ = left(mix(a, b, f), 0.905 - drop * math.sin(math.pi * f) ** 0.8, 0.0115)
            line.append(q)
        t.chain(line, size, 'metalLight', lambda p: drape(p, 0.72, 0.9, 0.7, 0.05))
    if not snug:
        for u in (-34, 38):
            q, n, w = left(u, 0.91, 0.011)
            t.blob(q, (0.0085, 0.0085, 0.006), 'metalDark', w, look(n, (0, 1, 0)), 2, 2, 3, 6)
    for side in (-1, 1):
        leg = t.legs[side]
        t.fringe(side, rowsLeg[-1], 16, 0.014, 'black', 0.001, 9, sink=0.006)
        t.strap(leg, [(-40, 0.452), (0, 0.44), (40, 0.452)], 0.0085, 0.0042, 'black', 5, ends=False)
        t.strap(leg, [(-40, 0.452), (0, 0.44), (40, 0.452)], 0.0036, 0.0066, 'metalLight', 5, round_=0.6, ends=False)
        p, n, w = leg(-41, 0.451, 0.006)
        t.tube([p, p + n * 0.004 - (0, 0.026, 0)], [0.0036, 0.0052], 'metalLight', w, 5)
    leg = t.legs[1]
    for y in (0.655, 0.615):
        t.band(leg, y - 0.0115, y + 0.0115, 0.0062, 'black', 12, thin)
        buckle(t, leg, 22, y, 0.0165, 0.0165, 'metalLight', 0.0115, 'black')
        for u in (70, 100, 130): t.stamp(leg, u, y, circle(6, 0.0062), 0.0085, 'metalLight', dome=0.0035, wall=False)
    t.pool(t.T, 147, 0.85, box(0.036, 0.036, 6, 14), 0.0055, 'black', spin=6, bevel=0.05)
    t.pool(t.T, 147, 0.85, heart(0.02), 0.0078, 'outfitRibbon', spin=6, bevel=0.08, sink=0.003)
    return t


def overalls(snug=False):
    t = Calca(snug)
    fold = crumple((0.44, 180, 0.02, 0.007), (0.6, 0, 0.022, 0.005))
    cloth = ramp((0.3, 0.021), (0.45, 0.0215), (0.6, 0.019), (0.7, 0.0165))
    shape = lambda u, y: ramp((0.745, 0.0165), (0.86, 0.014), (0.95, 0.0105))(y)
    t.lower(shape, lambda u, y: cloth(y) + fold(u, y), [0.7, 0.65, 0.6, 0.55, 0.505, 0.465, 0.43, 0.39, 0.34], waist=0.97, hem=0.86)
    t.lift_t = lambda u, y: 0.0065 if y > 0.9 and snug else 0.007 if y > 0.96 else shape(u, y)
    top = lambda u: float(np.interp(turnOf(u, 0), [0, 30, 38, 52, 72, 96, 122, 150, 166, 180], [1.205, 1.205, 1.195, 1.105, 1.03, 1.008, 1.02, 1.075, 1.12, 1.125]))
    k = 0.62 if snug else 1.0
    us = [0, 10, 20, 30, 38, 46, 58, 74, 92, 110, 128, 144, 156, 166, 174]
    us = us + [360 - u for u in us[:0:-1]]
    rows = []
    for f in (0, 0.2, 0.45, 0.72, 1.0):
        rows.append([t.add(*[t.T(u, mix(0.958, top(u), f), (0.0015 if snug else 0.0035) if f else 0.0015)[k] for k in (0, 2)]) for u in us])
    for a, b in zip(rows, rows[1:]):
        for i in range(len(us)):
            j = (i + 1) % len(us)
            mid = (t.points[a[i]] + t.points[b[j]]) / 2
            t.quad(a[i], a[j], b[j], b[i], 'pants', mid - (0, mid[1], 0))
    t.rim(rows[-1], (0, 1.1, 0.012), 0.9, 'pantsDark', 1, 0.002)
    edge = [(u if u < 180 else u - 360, top(u) - 0.007) for u in us]
    t.strap(t.T, edge + [edge[0]], 0.0062, 0.0062 * k, 'pantsTrim', 34, 0.0, True, 0.8)
    t.band(t.T, 0.95, 0.982, 0.0058 * k, 'pantsTrim', 28, thin)
    for way in (-1, 1):
        t.strap(t.T, [(way * 27, 1.18), (way * 28, 1.26), (way * 37, 1.325), (way * 58, 1.362), (way * 90, 1.371), (way * 122, 1.362), (way * 146, 1.32), (way * 163, 1.24), (way * 174, 1.13), (way * 178, 1.1)], 0.0165, 0.0055 * k, 'pantsTrim', 17, 0.001, round_=0.9)
        t.stamp(t.T, way * 27.5, 1.178, box(0.021, 0.0165, 5, 12), 0.0085 * k, 'brass', bevel=0.14, sink=0.002)
        t.stamp(t.T, way * 27.5, 1.176, circle(9, 0.0092), 0.0118 * k, 'outfitGoldDeep', dome=0.0025 * k, sink=0.006 * k, rigid=True)
        for y in (0.995, 0.968): t.stamp(t.T, way * 82, y, circle(8, 0.0088), 0.0095 * k, 'brass', dome=0.003 * k, bevel=0.15, rigid=True)
        t.backPocket(180 - way * 33, slot='pantsTrim', y=0.85, lift=0.0045)
        t.pool(t.T, 180 - way * 33, 0.856, heart(0.0125), 0.0065, 'outfitRose', bevel=0.08, sink=0.003)
    t.pool(t.T, 0, 1.09, [(-0.056, 0.04), (0.056, 0.04), (0.056, -0.022), (0.036, -0.045), (-0.036, -0.045), (-0.056, -0.022)], 0.0065 * k, 'pantsTrim', round_=0.16, bevel=0.06, sink=0.0)
    t.strap(t.T, [t.reach(t.T, 0, 1.09, x, 0.032) for x in (-0.052, 0, 0.052)], 0.0052, 0.0086 * k, 'pantsDark', 6, 0.0)
    t.pool(t.T, 0, 1.079, heart(0.025), 0.0105 * k, 'outfitRose', bevel=0.1, dome=0.002 * k, sink=0.004 * k)
    t.seam(t.T, [(0, 0.8), (0, 0.86), (0, 0.94)], 'pantsDark', 0.0018, 0.003, 4)
    for way in () if snug else (-1, 1): t.strap(t.T, [(way * 26, 0.94), (way * 32, 0.9), (way * 46, 0.872), (way * 68, 0.866)], 0.0032, 0.0034, 'pantsTrim', 7)
    for side in (-1, 1):
        leg = t.legs[side]
        t.band(leg, 0.322, 0.372, 0.0095, 'outfitCream', 18, ((0, -0.002), (0.04, 0.95), (0.9, 1.0), (1, 0.1)))
        t.seam(t.flanks[side], [(0, 0.93), (0, 0.8), (0, 0.65), (0, 0.5), (0, 0.38)], 'pantsTrim', 0.0026, 0.003, 11)
    leg = t.legs[-1]
    t.pool(leg, 6, 0.46, box(0.036, 0.033, 6, 14), 0.0055, 'outfitRosePale', spin=8, bevel=0.05)
    for a, b in (((-0.027, 0.024), (-0.027, -0.024)), ((0.027, 0.024), (0.027, -0.024)), ((-0.027, 0.024), (0.027, 0.024)), ((-0.027, -0.024), (0.027, -0.024))):
        for f in (0.12, 0.5, 0.88): t.stamp(leg, *t.reach(leg, 6, 0.46, mix(a[0], b[0], f), mix(a[1], b[1], f)), box(0.0045, 0.0018, 4, 4) if a[1] == b[1] else box(0.0018, 0.0045, 4, 4), 0.0072, 'outfitRibbon', wall=False)
    flower_on(t, leg, 6, 0.46, 0.0165, 'outfitSuit', 'outfitGold', 12, 0.0075, False)
    return t


def leather(snug=False):
    t = Calca(snug)
    fold = crumple((0.415, 180, 0.016, 0.006), (0.375, 180, 0.015, 0.005), (0.24, 0, 0.018, 0.004), (0.205, 180, 0.016, 0.004))
    cloth = ramp((0.15, 0.0088), (0.3, 0.0088), (0.45, 0.0095), (0.7, 0.0095))
    t.lower(lambda u, y: 0.0088, lambda u, y: cloth(y) + min(0.005, fold(u, y)), [0.7, 0.65, 0.6, 0.55, 0.505, 0.465, 0.43, 0.395, 0.35, 0.29, 0.22, 0.15], waist=0.984, tuck=None)
    t.fly('pantsTrim', curved=False)
    if not snug:
        t.band(t.bare(t.T), 0.95, 0.976, 0.0185, 'black', 20, thin)
        t.stamp(t.bare(t.T), 0, 0.963, box(0.024, 0.0195, 5, 12), 0.0225, 'outfitSteelLight', bevel=0.12, sink=0.012)
        t.stamp(t.bare(t.T), 0, 0.963, box(0.0145, 0.0095, 5, 8), 0.0245, 'black', sink=0.018)
        sag = lambda u: 0.905 - 0.03 * math.sin(math.radians(u + 10))
        t.band(t.bare(t.T), lambda u: sag(u) - 0.015, lambda u: sag(u) + 0.015, 0.0175, 'black', 20, thin)
        for u in range(30, 345, 21): t.stamp(t.bare(t.T), u, sag(u), box(0.0075, 0.0075, 6, 4), 0.0205, 'outfitSteelLight', dome=0.005, sink=0.012, wall=False)
        t.stamp(t.bare(t.T), 6, sag(6), star(5, 0.029, 0.5), 0.0215, 'outfitSteelLight', dome=0.005, bevel=0.1, sink=0.012)
    for way in (-1, 1):
        t.strap(t.T, [(way * 22, 0.862), (way * 32, 0.838), (way * 44, 0.805)], 0.007, 0.0026, 'black', 5)
        t.strap(t.T, [(way * 22, 0.862), (way * 32, 0.838), (way * 44, 0.805)], 0.0026, 0.0048, 'outfitSteelLight', 5, round_=0.6)
        t.pool(t.T, 180 - way * 33, 0.848, [(-0.038, 0.034), (0.038, 0.034), (0.038, -0.02), (0, -0.036), (-0.038, -0.02)], 0.0045, 'pantsDark', step=0.06)
    for side in (-1, 1):
        leg, flank = t.legs[side], t.flanks[side]
        high = 0.85
        ys = np.linspace(high, 0.335, 7)
        t.strap(flank, [(0, y) for y in (high + 0.012, 0.75, 0.65, 0.55, 0.45, 0.322)], 0.0165, 0.0032, 'skin', 8, round_=0.96, ends=False)
        for x in (-1, 1): t.strap(flank, [(x * 9.6, y) for y in (high + 0.014, 0.75, 0.65, 0.55, 0.45, 0.32)], 0.0052, 0.0058, 'pantsDark', 8, round_=0.8, ends=False)
        for k in range(len(ys) - 1):
            for x in (-1, 1): t.cord([flank(x * 10.5, ys[k], 0.0045), flank(0, (ys[k] + ys[k + 1]) / 2, 0.0068 + 0.0014 * x), flank(-x * 10.5, ys[k + 1], 0.0045)], 0.0033, 'outfitSteelLight')
        t.strap(flank, [(-11.5, 0.318), (0, 0.312), (11.5, 0.318)], 0.0062, 0.0062, 'pantsDark', 3)
        t.seam(flank, [(0, 0.308), (0, 0.23), (0, 0.155)], 'pantsDark', 0.0022, 0.0026, 4)
        t.band(leg, 0.597, 0.623, 0.0058, 'black', 12, thin)
        p, n, w = leg(20, 0.61, 0.0085)
        ring = look(n, (0, 1, 0))
        t.tube([p + ring @ np.array((0.0175 * math.sin(a), 0.0175 * math.cos(a), 0)) for a in np.linspace(0, math.tau, 8)[:-1]], 0.004, 'outfitSteelLight', w, 3, n, 1.0, False, True)
        for u in (62, 92, 122): t.stamp(leg, u, 0.61, box(0.007, 0.007, 6, 4), 0.0085, 'outfitSteelLight', dome=0.0045, wall=False)
        t.strap(leg, [(20, 0.63), (24, 0.69), (26, 0.742)], 0.0075, 0.0045, 'black', 2)
        t.panel(leg, lambda y: -40, lambda y: 40, 0.37, 0.492, 4, 3, 0.0034, 'pantsDark')
        for k in range(4): t.strap(leg, [(-36, 0.388 + k * 0.0285), (0, 0.388 + k * 0.0285), (36, 0.388 + k * 0.0285)], 0.0125, 0.0092, 'pants', 3, round_=0.75)
    return t


def denimShort(snug=False):
    t = Calca(snug)
    cloth = ramp((0.6, 0.0175), (0.7, 0.0125))
    t.lower(lambda u, y: 0.0108, lambda u, y: cloth(y) + 0.0022 * math.cos(math.radians(u * 4)) * float(smooth(0.69, 0.61, y)), [0.71, 0.675, 0.64, 0.61], hem=0.88)
    t.waistband(0.94, 0.984, 0.0135, 'pants')
    if not snug:
        t.band(t.bare(t.T), 0.949, 0.975, 0.0175, 'outfitRose', 26, thin)
        for u in (26, 78, 135, 180, 225, 282, 334): t.stamp(t.bare(t.T), u, 0.962, box(0.0065, 0.026, 6, 8), 0.0215, 'pantsTrim', bevel=0.12, sink=0.004)
        t.pool(t.bare(t.T), 0, 0.96, heart(0.029), 0.0245, 'outfitGold', bevel=0.12, dome=0.002, sink=0.01)
        t.pool(t.bare(t.T), 0, 0.96, heart(0.0165), 0.0275, 'outfitRose', bevel=0.08, dome=0.001, sink=0.02)
    t.fly('stitching')
    t.frontPockets('stitching')
    for way in (-1, 1): t.backPocket(180 - way * 33, line='stitching', slot='pantsTrim', y=0.84)
    for k, (u, y, r) in enumerate(((147, 0.846, 0.0215), (213, 0.846, 0.0))):
        if r: flower_on(t, t.T, u, y, r, 'outfitSuit', 'outfitGold', 14, 0.0075, False)
    t.fringe(1, 0.612, 28, 0.03, 'outfitSuit', 0.0025, 11, sink=0.004)
    t.fringe(-1, 0.612, 28, 0.03, 'outfitSuit', 0.0025, 12, sink=0.004)
    for side in (-1, 1):
        leg, flank = t.legs[side], t.flanks[side]
        t.seam(flank, [(0, 0.88 if snug else 0.935), (0, 0.8), (0, 0.7), (0, 0.625)], 'stitching', 0.0022, 0.0024, 7)
        t.pool(t.bare(leg), 22, 0.593, [(-0.03, 0.04), (0.03, 0.04), (0.03, -0.016), (0.018, -0.03), (-0.018, -0.03), (-0.03, -0.016)], 0.009, 'outfitCream', round_=0.14, sink=0.001)
        t.band(leg, 0.608, 0.619, 0.0028, 'pantsTrim', 16, thin)
        for u, y, r, s, tone_ in (((44, 0.7, 0.024, 12, 'outfitGold'), (12, 0.76, 0.0145, -10, 'outfitSuit')) if side > 0 else ((40, 0.745, 0.0165, 0, 'outfitRose'),)):
            if tone_ == 'outfitRose': t.pool(leg if y < 0.74 else t.T, u if y < 0.74 else side * u, y, heart(r), 0.0055, tone_, spin=s, bevel=0.1)
            else: t.pool(leg if y < 0.74 else t.T, u if y < 0.74 else side * u, y, star(5, r, 0.5), 0.0055, tone_, spin=s, round_=0.1, bevel=0.1)
    return t


def longSkirt(snug=False):
    t = Calca(snug)
    count = 40
    low = 0.175
    marks = ([0.965, 0.9, 0.84, 0.775, 0.65] if snug else [0.975, 0.9, 0.84, 0.74, 0.6]) + [0.46, 0.34, 0.272, 0.26, low]
    t.lift_t = lambda u, y: 0.0045 if snug and y > 0.9 else 0.0095

    high = 0.775 if snug else 0.86

    def shape(u, y):
        s = max(0.0, (high + 0.09 - y) / (high + 0.09 - low))
        k = s ** 0.82
        a = math.radians(u)
        fold = 0.027 * k * math.cos(math.radians(u * 10)) + 0.006 * k * math.cos(math.radians(u * 5 + 30))
        base = mix(0.0045, 0.0075, float(smooth(0.91, 0.87, y))) if snug else mix(0.0095, 0.006, float(smooth(0.92, 0.94, y)))
        if y >= high:
            if snug: fold, k = 0.0, 0.0
            w, d, q, z = section(y)
            w, d = w + base + 0.02 * k, d + base + 0.02 * k
        else:
            w0, d0, q, z0 = section(high)
            f = (high - y) / (high - low)
            more = base + (0.004 if snug else 0.0034)
            w, d, z, q = mix(w0 + more, 0.318, f ** 0.9), mix(d0 + more, 0.288, f ** 0.72), mix(z0, -0.004, f), mix(q, 2.1, f)
        p = np.array(((w + fold) * float(power(math.sin(a), q)), y, z + (d + fold) * float(power(math.cos(a), q))))
        return p + seat((p[0], y, min(p[2], -0.041))) - (p[0], y, min(p[2], -0.041)) if snug and y >= high and p[2] < -0.04 else p

    skin = lambda p: drape(p, 0.94, 0.9, 0.62, 0.17, 0.8)
    s = field(shape, skin)
    n = len(marks)
    hang(t, s, 0, 0, lambda u, b: 'pantsDark' if b * (n - 1) > n - 2 else 'outfitGold' if b * (n - 1) > n - 3 else 'pants', count, n - 1, 'pantsDark', 0.007, heights=lambda u: marks)
    lace = field(lambda u, y: shape(u, max(low, y)) * (0.975, 1, 0.975) + (0, min(0, y - low), 0), skin)
    grid = []
    for i in range(count * 2):
        u = 360 * i / (count * 2)
        grid.append([lace(u, low + 0.03)[0], lace(u, low - (0.02 if i % 2 else 0.036))[0]])
    ids = [[t.add(p, skin(p)) for p in column_] for column_ in grid]
    for i in range(count * 2):
        j = (i + 1) % (count * 2)
        out = t.points[ids[i][1]] * (1, 0, 1)
        t.quad(ids[i][0], ids[j][0], ids[j][1], ids[i][1], 'outfitCream', out)
    back = [[t.add(p - unit(p * (1, 0, 1)) * 0.002, skin(p)) for p in column_] for column_ in grid]
    for i in range(count * 2):
        j = (i + 1) % (count * 2)
        t.quad(back[i][0], back[j][0], back[j][1], back[i][1], 'outfitCream', -t.points[ids[i][1]] * (1, 0, 1))
    if not snug:
        t.band(t.bare(t.T), 0.925, 0.988, 0.0165, 'pantsDark', 28, ((0, -0.002), (0.06, 0.95), (0.5, 0.9), (0.94, 0.95), (1, 0.1)))
        t.band(t.bare(t.T), 0.9258, 0.9345, 0.0195, 'outfitGold', 28, wedge)
        for k, y in enumerate((0.945, 0.957, 0.969)):
            for way in (-1, 1): t.strap(t.bare(t.T), [(way * 6.5, y - 0.005), (-way * 6.5, y + 0.007)], 0.0022, 0.0185 + 0.001 * (way > 0), 'outfitGold', 2, 0.012)

    def crescent(u, y, r, spin):
        p, normal, w = s(u, y, 0.0075)
        up = unit(np.array((0, 1.0, 0)) - normal * normal[1])
        across = np.cross(up, normal)
        c, q = math.cos(math.radians(spin)), math.sin(math.radians(spin))
        go = t.shift(s, u, y)
        put = lambda x, z, h: t.add(*[go(across * (x * c - z * q) + up * (x * q + z * c), h)[k] for k in (0, 2)])
        steps = 9
        outer, inner = [], []
        for k in range(steps):
            a = math.radians(mix(52, 308, k / (steps - 1)))
            outer.append((r * math.cos(a), r * math.sin(a)))
            b = math.radians(mix(75, 285, k / (steps - 1)))
            inner.append((r * 0.36 + r * 0.72 * math.cos(b), r * 0.72 * math.sin(b)) if 0 < k < steps - 1 else outer[-1])
        high = [[put(x, z, 0.0105) for x, z in line] for line in (outer, inner)]
        deep = [[put(x, z, 0.0) for x, z in line] for line in (outer, inner)]
        for k in range(steps - 1):
            t.quad(high[0][k], high[0][k + 1], high[1][k + 1], high[1][k], 'outfitGold', normal)
            for way in (0, 1):
                mid = (t.points[high[way][k]] + t.points[high[way][k + 1]]) / 2
                t.quad(high[way][k], high[way][k + 1], deep[way][k + 1], deep[way][k], 'outfitGold', (mid - p) * (1 if way == 0 else -1))

    for u, y, r, spin in ((40, 0.405, 0.036, 20), (140, 0.405, 0.036, 200), (220, 0.405, 0.036, 20), (320, 0.405, 0.036, 200)): crescent(u, y, r, spin)
    for u, y, r in ((0, 0.43, 0.026), (18, 0.36, 0.015), (-18, 0.5, 0.015), (62, 0.36, 0.018), (72, 0.5, 0.016), (90, 0.42, 0.026), (108, 0.35, 0.015), (112, 0.52, 0.016), (166, 0.36, 0.015), (180, 0.44, 0.026), (194, 0.53, 0.015), (252, 0.36, 0.015), (270, 0.42, 0.026), (288, 0.52, 0.016), (298, 0.36, 0.018), (30, 0.55, 0.016), (330, 0.58, 0.014)): t.stamp(s, u, y, star(4 if r < 0.017 else 5, r, 0.42 if r < 0.017 else 0.5), 0.0095, 'outfitGold', dome=0.0015, wall=False, sink=0.0)
    if not snug:
        c, m, w = frame_at(t.bare(t.T), 180, 0.95, 0.024)
        t.bow(c, m, 0.062, 'pantsTrim', w, 'outfitGold', 0.12, 0.4, 0.0, None, None, 0.4, 6)
        for way in (-1, 1): tail(t, [c, c + (way * 0.03, -0.09, -0.028), c + (way * 0.05, -0.2, -0.045)], (0, 0.2, -1), [0.014, 0.022, 0.027], 'pantsTrim', lambda p: drape(p, 0.6, 0.9, 0.62, 0.17), 0.006, None, 4)
    return t


pants = {11: (jeans, (92, 126, 174)), 12: (jogger, (74, 80, 96)), 13: (cargo, (128, 124, 88)), 14: (sport, (226, 78, 62)), 15: (flare, (190, 98, 52)), 16: (punk, (196, 38, 48)), 17: (overalls, (236, 180, 74)), 18: (leather, (52, 48, 60)), 19: (denimShort, (140, 178, 218)), 20: (longSkirt, (92, 40, 74))}
