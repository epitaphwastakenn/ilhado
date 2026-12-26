import random
from PECAS_trajes_kit import *

main, trim, dark = tint_names['pants']
foot_main, foot_trim, foot_dark = tint_names['shoes']


def ankles(t, slot, low, high, lift, sides=16, bump=0.003, ribs=None, **more):
    for side in (-1, 1): rim(t, t.legs[side], low, high, lift, slot, dark, sides, bump, ribs, **more)


def dinosaur(snug=False):
    coral, cream = 'outfitCoral', 'outfitCream'
    t = Traje()
    puff = curve((0.14, 0.012), (0.27, 0.013), (0.32, 0.026), (0.43, 0.024), (0.53, 0.025), (0.62, 0.024), (0.7, 0.02))
    trousers(t, curve_a((0.745, 0.016), (0.84, 0.015), (0.98, 0.012)), main, [0.7, 0.62, 0.53, 0.47, 0.42, 0.36, 0.31, 0.265, 0.186], lambda a, y: puff(y), snug=snug)
    waistband(t, dark, dark, snug, 0.94, 0.982, sides=28, ribs=0.003 if not snug else 0.0015)
    drawstring(t, cream, snug)
    ankles(t, dark, 0.135, 0.19, 0.0115, 22, 0.001, 0.003)
    path = [(0, 0.835, -0.105), (0, 0.795, -0.19), (0, 0.75, -0.27), (0, 0.725, -0.345), (0, 0.732, -0.415), (0, 0.768, -0.47), (0, 0.795, -0.49)]
    radii = [0.106, 0.096, 0.077, 0.058, 0.041, 0.024, 0.008]
    t.tube(path, radii, main, 'Hips', 12, (0, 1, 0))
    for i, h in ((1, 0.066), (2, 0.06), (3, 0.05), (4, 0.036)):
        a, b = np.array(path[i], float), np.array(path[i + 1], float)
        up = unit(np.cross(unit(b - a), (-1, 0, 0)))
        up = up if up[1] > 0 else -up
        t.spike(a + up * (radii[i] - 0.01), up, b - a, h + 0.01, 0.6 * h, 0.02, coral, 'Hips', 0.1, 3, 8, 0.6)
    for side in (-1, 1):
        for u, y, q in ((92, 0.6, 0.04), (52, 0.545, 0.02), (128, 0.52, 0.026), (84, 0.38, 0.03), (160, 0.62, 0.03)): t.stamp(t.legs[side], u, y, circle(9, q), 0.0016, dark, bevel=0.06)
        t.stamp(t.legs[side], 0, 0.435, circle(12, 0.046, 2.4), 0.006, cream, dome=0.004, bevel=0.12)
        for k in (-1, 0, 1): t.stamp(t.legs[side], k * 11, 0.437 + (0.006 if k == 0 else 0), [(-0.007, 0.012), (0.007, 0.012), (0, -0.014)], 0.0125, coral, sink=0.006)
    return t


def bear(snug=False):
    plush, red = 'outfitPlush', 'outfitRibbon'
    t = Traje()
    puff = curve((0.14, 0.012), (0.27, 0.013), (0.32, 0.029), (0.43, 0.026), (0.53, 0.028), (0.62, 0.026), (0.7, 0.021))
    trousers(t, curve_a((0.745, 0.017), (0.84, 0.015), (0.98, 0.012)), main, [0.7, 0.62, 0.53, 0.47, 0.42, 0.36, 0.31, 0.265, 0.19], lambda a, y: puff(y), snug=snug)
    waistband(t, dark, dark, snug, 0.94, 0.982, sides=28, ribs=0.003 if not snug else 0.0015)
    drawstring(t, plush, snug)
    ankles(t, plush, 0.135, 0.196, 0.0115, 26, 0.0, 0.007, profile=((0, 0.92), (0.3, 1), (1, 0.98)))
    t.blob((0, 0.84, -0.222), (0.064, 0.062, 0.058), plush, 'Hips', None, 2, 2, 7, 12)
    for k in range(9):
        a, b = math.tau * k / 9, (0.5 if k % 2 else -0.35)
        out = unit((math.cos(a), math.sin(a), -0.9 + b * 0.5))
        t.blob(np.array((0, 0.84, -0.222)) + out * 0.046, (0.022, 0.022, 0.022), plush, 'Hips', None, 2, 2, 3, 6)
    for side in (-1, 1):
        t.stamp(t.legs[side], 0, 0.43, circle(12, 0.05, 2.4), 0.008, plush, dome=0.005, bevel=0.12)
        t.stamp(t.legs[side], 0, 0.432, heart(0.024), 0.016, red, dome=0.003, sink=0.008)
        t.stamp(t.T, side * 42, 0.86, box(0.05, 0.034, 3.4, 12), 0.006, dark, bevel=0.1)
        t.stamp(t.T, side * 42, 0.886, box(0.052, 0.009, 4, 10), 0.01, plush, bevel=0.1, sink=0.003)
    return t


def folds_on(count, y0, y1, top, bottom, nv, share=0.84, deep=0.034, bend=1.5):
    grid = []
    for i in range(count):
        for part, high in ((0.0, 0), (share, 1)):
            a, col = math.radians(360 * (i + part) / count), []
            for k in nv:
                f = k ** bend
                r = deep * f * high
                col.append(np.array(((mix(top[0], bottom[0], f) + r) * float(power(math.sin(a), 2.4)), mix(y0, y1, k), mix(0.004, 0.0, k) + (mix(top[1], bottom[1], f) + r) * float(power(math.cos(a), 2.4)))))
            grid.append(col)
    return grid[::-1]


def pleats(snug=False):
    white, gold = 'white', 'outfitGold'
    t = Traje()
    trousers(t, lambda a, y: 0.0075, dark, [0.7, 0.645, 0.6], 0.0065, waist=0.95, snug=snug, rows=[0.745, 0.8, 0.87, 0.95])
    ankles(t, dark, 0.585, 0.61, 0.0065, 16, 0.002)
    top = (0.24, 0.174) if not snug else (0.234, 0.168)
    t.sheet(folds_on(20, 0.965, 0.505, top, (0.312, 0.262), (0, 0.17, 0.4, 0.7, 0.85, 0.9, 1)), lambda p: cling(p, 0.09), lambda a, b: white if 0.72 < b < 0.79 else dark if int(a * 40) % 2 == 0 else main, 0.007, dark, closed=True)
    t.lift_t = lambda a, y: 0.0125 if not snug else 0.0055
    waistband(t, dark, dark, snug, 0.938, 0.988, 0.0025, 28)
    for u in (-26, 26): t.stamp(t.T, u, 0.963, circle(8, 0.0125), 0.007 if not snug else 0.003, gold, dome=0.003 if not snug else 0.001, bevel=0.12, sink=0.0)
    return t


def kimono(snug=False):
    rose, pale, gold = 'outfitRose', 'outfitRosePale', 'outfitGold'
    t = Traje()
    skin = lambda p: cling(p, 0.12)
    top = (0.234, 0.172) if not snug else (0.231, 0.169)
    s = skirt_field(top, (0.274, 0.226), 0.945, 0.16, 2.6, 0.62, (0.002, -0.004), skin=skin)
    hang(t, s, 0.945, 0.16, lambda u, b: rose if b > 0.88 else main, 28, 8, pale, 0.007, heights=lambda u: [0.945, 0.86, 0.76, 0.65, 0.54, 0.43, 0.32, 0.2, 0.16])
    t.strap(s, [(9, 0.93), (13, 0.7), (16, 0.45), (17, 0.165)], 0.016, 0.0105, pale, 9)
    t.strap(s, [(15.5, 0.93), (18.8, 0.7), (21, 0.45), (22, 0.165)], 0.0055, 0.0125, rose, 9)
    t.lift_t = lambda a, y: 0.0165 if not snug else 0.0085
    waistband(t, gold, dark, snug, 0.915, 0.985, 0.0, 28)
    if not snug:
        t.band(t.bare(t.T), 0.948, 0.963, 0.024, 'outfitCoral', 28, profile=wedge)
        p, m, w = frame_at(t.bare(t.T), 9, 0.956, 0.025)
        t.blob(p, (0.015, 0.012, 0.009), 'outfitCoral', w, m, 2.4, 2.4, 3, 6)
        for x in (-1, 1): t.tube([p, p + (x * 0.012, -0.045, 0.006), p + (x * 0.016, -0.095, 0.008)], [0.005, 0.005, 0.0085], 'outfitCoral', skin(p + (0, -0.05, 0)), 4)
    places = [(-34, 0.36, 0.055, rose), (-10, 0.27, 0.036, pale), (-62, 0.27, 0.042, pale), (-50, 0.5, 0.03, pale), (40, 0.3, 0.048, rose), (64, 0.42, 0.034, pale), (92, 0.29, 0.052, rose), (128, 0.38, 0.04, pale), (158, 0.27, 0.05, rose), (186, 0.45, 0.038, pale), (206, 0.29, 0.046, rose), (238, 0.4, 0.034, pale), (262, 0.28, 0.05, rose), (172, 0.64, 0.03, rose), (-78, 0.66, 0.026, rose), (-24, 0.62, 0.026, rose), (52, 0.62, 0.03, rose)]
    for k, (u, y, r, petal) in enumerate(places): blossom(t, s, u, y, r, petal, gold, k * 37 % 72, 0.0095)
    return t


def ninja(snug=False):
    light, red, steel, iron, soft = 'outfitInkLight', 'outfitCrimson', 'outfitSteel', 'outfitSteelDeep', 'outfitInkSoft'
    t = Traje()
    shape = curve((0.13, 0.009), (0.27, 0.011), (0.345, 0.012), (0.37, 0.03), (0.41, 0.042), (0.46, 0.038), (0.55, 0.03), (0.7, 0.02))
    trousers(t, curve_a((0.745, 0.016), (0.84, 0.014), (0.98, 0.011)), main, [0.7, 0.62, 0.54, 0.48, 0.43, 0.395, 0.365, 0.34, 0.24, 0.14], lambda a, y: shape(y), snug=snug)
    waistband(t, trim, dark, snug)
    t.strap(t.T, [(-60, 0.945), (-52, 0.88), (-50, 0.8)], 0.008, 0.004, trim, 4)
    for side in (-1, 1):
        leg = t.legs[side]
        rim(t, leg, 0.128, 0.155, 0.009, light, dark, 14, 0.002)
        for k in range(5):
            y, tilt = 0.19 + k * 0.036, 0.012 * (1 if k % 2 else -1)
            t.band(t.bare(leg), lambda u, y=y, q=tilt: y - 0.017 + q * math.cos(math.radians(u)), lambda u, y=y, q=tilt: y + 0.017 + q * math.cos(math.radians(u)), 0.0155 + 0.0015 * (k % 2), light if k % 2 else soft, 14, profile=slab)
        t.band(t.bare(leg), 0.35, 0.37, 0.028, red, 14, profile=slab)
        t.band(leg, 0.422, 0.446, 0.004, red, 16, profile=wedge)
        t.stamp(leg, 0, 0.435, box(0.066, 0.056, 2.8, 14), 0.012, iron, dome=0.014, bevel=0.16)
        t.stamp(leg, 0, 0.435, box(0.03, 0.026, 2.8, 10), 0.027, steel, dome=0.004, bevel=0.16, sink=0.012)
        t.band(leg, 0.565, 0.59, 0.005, soft, 16, profile=thin)
    pouch, m, w = frame_at(t.legs[1], 84, 0.6, 0.012)
    t.blob(pouch, (0.036, 0.046, 0.022), 'leatherDark', w, m, 4.5, 4.5, 4, 10)
    t.blob(pouch + m @ np.array((0, 0.02, 0.006)), (0.038, 0.024, 0.021), 'leather', w, m, 4.5, 4, 4, 10)
    t.blob(pouch + m @ np.array((0, 0.006, 0.027)), (0.007, 0.007, 0.005), steel, w, m, 2, 2, 3, 6)
    for x in (-0.016, 0.0, 0.016): t.spike(pouch + m @ np.array((x, 0.04, 0.002)), m @ np.array((x * 4, 1, 0.1)), m[:, 0], 0.036, 0.0065, 0.0035, steel, w, 0, 1, 4)
    return t


def shadow(snug=False):
    red, wine, steel, light, ink = 'outfitCrimson', 'outfitCrimsonDeep', 'outfitSteel', 'outfitInkLight', 'outfitInk'
    t = Traje()
    shape = curve((0.13, 0.009), (0.3, 0.011), (0.43, 0.013), (0.7, 0.013))
    trousers(t, curve_a((0.745, 0.014), (0.84, 0.0135), (0.98, 0.011)), main, [0.7, 0.62, 0.53, 0.47, 0.43, 0.39, 0.31, 0.22, 0.145], lambda a, y: shape(y), snug=snug)
    waistband(t, 'leatherDark', dark, snug, 0.944, 0.982)
    if not snug: buckle(t, t.T, 0, 0.962, 0.03, 0.026, steel, 0.011)
    ankles(t, dark, 0.128, 0.16, 0.0095, 16, 0.002)
    for side in (-1, 1):
        leg = t.legs[side]
        t.strap(leg, [(90, 0.72), (90, 0.6), (90, 0.45), (90, 0.3), (90, 0.17)], 0.013, 0.004, red, 8)
        for k in range(6):
            y = 0.655 - k * 0.032
            for way in (-1, 1): t.strap(leg, [(90 - way * 11, y), (90 + way * 11, y - 0.026)], 0.0036, 0.0075 if way > 0 else 0.0062, light, 1, sink=0.003, round_=0.6)
        t.panel(leg, lambda y: -38, lambda y: 38, 0.375, 0.485, 4, 3, 0.005, dark, puff=0.004)
        for y in (0.4, 0.43, 0.46): t.strap(leg, [(-34, y), (0, y - 0.004), (34, y)], 0.0035, 0.0115, light, 4, sink=0.004, round_=0.6)
        t.strap(t.T, [(side * 58, 0.93), (side * 44, 0.88), (side * 34, 0.86)], 0.0045, 0.004, dark, 4)
    for y in (0.6, 0.545):
        t.band(t.bare(t.legs[-1]), y - 0.012, y + 0.012, 0.0215, 'leatherDark', 16, profile=slab)
        clasp(t, t.bare(t.legs[-1]), 40, y, 0.017, 0.018, steel, 0.026)
    if not snug:
        for drop in (0.09, 0.125):
            line = [t.T(mix(28, 96, i / 7), 0.94 - drop * math.sin(math.pi * i / 7), 0.007)[0] for i in range(8)]
            t.tube(line, 0.005, steel, [cling(p) for p in line], 4)
    return t


def gala(snug=False):
    gold, red, white = 'outfitGold', 'outfitRibbon', 'white'
    t = Traje()
    shape = curve((0.13, 0.009), (0.27, 0.011), (0.34, 0.015), (0.5, 0.02), (0.7, 0.0165))
    trousers(t, curve_a((0.745, 0.0145), (0.84, 0.0135), (0.98, 0.011)), main, [0.7, 0.62, 0.53, 0.47, 0.43, 0.39, 0.31, 0.22, 0.145], lambda a, y: shape(y) + 0.003 * max(0, math.cos(math.radians(a))) ** 12, snug=snug)
    waistband(t, dark, dark, snug)
    ankles(t, gold, 0.128, 0.152, 0.0095, 16, 0.002)
    if not snug:
        t.stamp(t.T, 0, 0.963, circle(8, 0.0125), 0.008, gold, dome=0.004, bevel=0.12, sink=0.002)
        for u in (-40, 40, 140, 220): t.stamp(t.T, u, 0.963, box(0.0085, 0.026, 5, 8), 0.008, dark, bevel=0.1, sink=0.001)
    for side in (-1, 1):
        leg = t.legs[side]
        t.strap(leg, [(90, 0.72), (90, 0.6), (90, 0.45), (90, 0.3), (90, 0.155)], 0.021, 0.0035, lambda i, k: red if k == 1 else gold, 9, round_=0.7)
        t.strap(t.T, [(side * 90, 0.94), (side * 90, 0.86), (side * 90, 0.745)], 0.021, 0.0035, lambda i, k: red if k == 1 else gold, 4, round_=0.7)
        t.strap(leg, [(0, 0.7), (0, 0.5), (0, 0.32), (0, 0.16)], 0.0032, 0.002, dark, 8, round_=0.5)
        t.strap(t.T, [(side * 62, 0.935), (side * 52, 0.885), (side * 44, 0.855)], 0.0045, 0.003, dark, 4)
        t.stamp(t.T, 180 - side * 32, 0.868, box(0.036, 0.007, 5, 10), 0.004, dark, bevel=0.1)
        t.stamp(t.T, 180 - side * 32, 0.862, circle(6, 0.007), 0.007, gold, dome=0.003, sink=0.003)
    return t


def leaves(snug=False):
    dice, dry = random.Random(4127), 'outfitLeafDry'
    tones = [main] * 6 + [dark] * 5 + [dry] * 2 + [trim]
    t = Traje()
    shape = curve((0.14, 0.008), (0.27, 0.01), (0.7, 0.011))
    trousers(t, lambda a, y: 0.011, dark, [0.7, 0.61, 0.53, 0.47, 0.43, 0.39, 0.33, 0.25, 0.16], lambda a, y: shape(y), snug=snug, rows=[0.745, 0.83, 0.9, 0.98])
    waistband(t, 'cord', dark, snug, 0.945, 0.982, 0.004, 26, 0.003 if not snug else None)

    def put(surf, u, v, size, raise_, back=None):
        p, n, w = surf(u, v, 0.0015)
        swing = np.cross(n, (0, 1, 0)) * dice.uniform(-0.5, 0.5)
        long = size * dice.uniform(0.88, 1.18)
        leaf_flat(t, p, n, np.array((0, -1.0, 0)) + swing, long, long * dice.uniform(0.33, 0.42), dice.choice(tones), w, raise_ + dice.uniform(-0.05, 0.08), 0.28, dice.uniform(0.02, 0.1), back)

    for k, y in enumerate((0.8, 0.865, 0.93)):
        for j in range(16): put(t.T, 360 * (j + 0.5 * (k % 2)) / 16 + dice.uniform(-6, 6), y, 0.118, (0.16, 0.12, 0.08 if not snug else 0.02)[k])
    for side in (-1, 1):
        for k, y in enumerate(np.linspace(0.25, 0.745, 9)):
            for j in range(9): put(t.legs[side], 360 * (j + 0.5 * (k % 2)) / 9 + dice.uniform(-9, 9), y + dice.uniform(-0.01, 0.01), 0.122 if k else 0.1, 0.26 if k > 1 else 0.14, dark if k == 0 else None)
        rim(t, t.legs[side], 0.132, 0.165, 0.009, 'cord', dark, 14, 0.001, 0.003)
        for u, y in ((30 * side, 0.52), (80, 0.35)):
            q, m, w = frame_at(t.legs[side], u, y, 0.04)
            t.fan([t.add(q + m @ np.array((x, z, 0.0)), w) for x, z in flower(5, 0.021, 0.5)], t.add(q + m[:, 2] * 0.002, w), 'white', m[:, 2])
            t.blob(q + m[:, 2] * 0.004, (0.007, 0.007, 0.007), 'outfitGold', w, m, 2, 2, 3, 5)
    if not snug:
        p, m, w = frame_at(t.T, 0, 0.962, 0.012)
        t.blob(p, (0.02, 0.016, 0.013), 'cord', w, m, 2.2, 2.2, 3, 7)
        for x in (-1, 1): t.tube([p, p + (x * 0.02, -0.05, 0.014), p + (x * 0.028, -0.1, 0.018)], [0.0065, 0.0065, 0.009], 'cord', cling(p + (0, -0.06, 0)), 4)
    return t


def greaves(snug=False):
    light, gold, royal, deep, brown = 'outfitSteelLight', 'outfitGold', 'outfitRoyal', 'outfitRoyalDeep', 'leatherDark'
    t = Traje()
    trousers(t, lambda a, y: 0.0105, dark, [0.7, 0.6, 0.52, 0.47, 0.43, 0.39, 0.32, 0.145], 0.0095, snug=snug, rows=[0.745, 0.82, 0.9, 0.98])
    waistband(t, brown, dark, snug)
    ankles(t, dark, 0.128, 0.155, 0.009, 14, 0.001)
    if not snug:
        t.band(t.bare(t.T), 0.945, 0.985, 0.034, brown, 24, profile=((0, 0.2), (0.1, 1), (0.9, 1), (1, 0.2)))
        buckle(t, t.bare(t.T), 0, 0.965, 0.03, 0.026, gold, 0.0415, 'leatherDark')
    y0, first, lower = (0.955, (0.264, 0.196), (0.32, 0.268)) if not snug else (0.885, (0.24, 0.172), (0.262, 0.196))
    cloth = skirt_field(first, lower, y0, 0.42, 2.5, 0.75, (0.006, 0.0), skin=lambda p: cling(p, 0.12, 0.12))
    for u0, u1, low in ((-31, 31, 0.45), (151, 209, 0.43)):
        middle, half = (u0 + u1) / 2, (u1 - u0) / 2
        point = lambda u, lo=low, m=middle, h=half: lo + 0.055 * (abs(u - m) / h)
        hang(t, cloth, y0, low, lambda u, b, m=middle, h=half: gold if b > 0.84 or abs(u - m) > h * 0.8 else royal, 10, 5, deep, 0.008, u0=u0, u1=u1, heights=lambda u, f=point: [y0, 0.84, 0.74, 0.62, f(u) + 0.028, f(u)])
        t.stamp(cloth, middle, 0.645, star(8, 0.054, 0.5), 0.009, gold, dome=0.004, wall=False)
        t.stamp(cloth, middle, 0.645, circle(8, 0.022), 0.013, light, dome=0.004, wall=False)
    for way in (-1, 1):
        leg, s = t.legs[way], tag(way)
        rim(t, leg, 0.505, 0.67, lambda u, y: 0.0205 + 0.006 * math.exp(-(around(u) / 24) ** 2), main, dark, 16, 0.0, profile=((0, 1), (0.95, 1), (1, 0.8)))
        t.band(t.bare(leg), 0.648, 0.675, 0.029, gold, 16, profile=wedge)
        t.strap(t.bare(leg), [(90, 0.65), (90, 0.52)], 0.011, 0.0265, trim, 2, sink=0.012, round_=0.6)
        t.blob(leg_station(way, 0.43)[0] + (0, 0.0, 0.028), (0.108, 0.062, 0.1), trim, 0.5 * one('Leg' + s) + 0.5 * one('Shin' + s), None, 2.4, 2.2, 5, 12)
        t.stamp(t.bare(leg), 0, 0.432, star(4, 0.03, 0.45), 0.038, gold, dome=0.006, sink=0.02, rigid=True)
        t.stamp(t.bare(leg), 90, 0.43, circle(9, 0.04), 0.031, gold, dome=0.008, bevel=0.15, sink=0.0, rigid=True)
        ridge = lambda a, y: 0.0325 + 0.013 * math.exp(-(around(a) / 22) ** 2)
        rim(t, leg, 0.175, 0.365, ridge, main, dark, 16, 0.0, profile=((0, 1), (0.95, 1), (1, 0.85)))
        for y in (0.187, 0.356): t.band(t.bare(leg), y - 0.012, y + 0.012, lambda a, k: ridge(a, y) + 0.006, gold, 16, profile=wedge)
        t.strap(t.bare(leg), [(0, 0.21), (0, 0.27), (0, 0.335)], 0.006, 0.0485, light, 3, sink=0.034, round_=0.5)
    return t


def space(snug=False):
    orange, steel, iron, white = 'outfitCoral', 'outfitSteel', 'outfitSteelDeep', 'white'
    t = Traje()
    marks = ((0.145, 0.01), (0.262, 0.013), (0.31, 0.03), (0.35, 0.034), (0.375, 0.018), (0.4, 0.035), (0.43, 0.018), (0.46, 0.035), (0.485, 0.018), (0.52, 0.034), (0.61, 0.033), (0.7, 0.026))
    trousers(t, curve_a((0.745, 0.018), (0.82, 0.019), (0.9, 0.0155), (0.98, 0.012)), main, [m[0] for m in marks[::-1]], lambda a, y: curve(*marks)(y), lambda a, y: trim if 0.37 < y < 0.49 else main, snug=snug)
    waistband(t, lambda u, k: orange if 0.3 < k < 0.62 else iron, dark, snug, 0.935, 0.984, 0.004, 24)
    if not snug: buckle(t, t.T, 0, 0.96, 0.03, 0.023, steel, 0.013, orange)
    ankles(t, iron, 0.13, 0.16, 0.0105, 16, 0.002)
    for way in (-1, 1):
        leg = t.legs[way]
        t.band(leg, 0.565, 0.598, 0.004, orange, 16, profile=thin)
        t.band(leg, 0.543, 0.555, 0.004, orange, 16, profile=wedge)
        t.stamp(leg, 88, 0.655, box(0.052, 0.05, 6, 12), 0.018, trim, bevel=0.12)
        t.stamp(leg, 88, 0.69, box(0.056, 0.016, 6, 12), 0.025, main, bevel=0.1, sink=0.006)
        t.stamp(leg, 88, 0.684, box(0.012, 0.012, 4, 8), 0.031, orange, bevel=0.1, sink=0.02)
        t.strap(t.T, [(way * 66, 0.93), (way * 56, 0.86), (way * 44, 0.79)], 0.0055, 0.003, trim, 4)
    patch = t.legs[-1]
    t.stamp(patch, 40, 0.655, box(0.034, 0.022, 5, 10), 0.006, iron, bevel=0.1)
    for k, tone_ in enumerate((orange, 'outfitGold', 'outfitRoyal')): t.stamp(patch, 40 + (k - 1) * 9, 0.655, box(0.006, 0.013, 4, 6), 0.009, tone_, sink=0.004)
    return t


def paws():
    t = Traje()
    cream = 'outfitCream'
    for side in (-1, 1):
        boot(t, side, foot_main, foot_dark, 0.185, 0.014, 0.022, 0.222, 0.092, toe=0.016, shaft=0.012)
        rim(t, t.legs[side], 0.215, 0.166, 0.0315, foot_dark, foot_dark, 22, 0.001, 0.004, profile=((0, 0.95), (0.2, 1), (1, 1)))
        for x, turn in ((-0.056, -14), (0.0, 0), (0.056, 14)): t.blob((side * 0.135 + x, 0.034, 0.232 - abs(x) * 0.42), (0.022, 0.026, 0.036), cream, foot_skin(side, 0.2), ry(turn), 2, 2, 5, 8)
        for x, z, r, y in ((-0.04, 0.12, 0.017, 0.096), (0.035, 0.1, 0.013, 0.1), (0.005, 0.15, 0.012, 0.089)): t.blob((side * 0.135 + x, y, z), (r, 0.006, r), foot_dark, foot_skin(side, z), rx(28), 2, 2, 3, 8)
        for y, h in ((0.075, 0.036), (0.125, 0.03)): t.spike((side * 0.135, y, -0.098 if y < 0.1 else -0.094), (0, 0.25, -1), (0, 1, 0), h, 0.024, 0.014, 'outfitCoral', foot_skin(side), 0.1, 3, 7, 0.6)
    return t


def slippers():
    t = Traje()
    plush, red = 'outfitPlush', 'outfitRibbon'
    for side in (-1, 1):
        c = side * 0.135
        boot(t, side, foot_main, foot_dark, 0.15, 0.022, 0.022, 0.226, 0.09, toe=0.026, shaft=0.006)
        rim(t, t.legs[side], 0.19, 0.13, 0.03, plush, foot_dark, 26, 0.0, 0.009, profile=((0, 0.92), (0.4, 1.05), (1, 0.98)))
        for x in (-1, 1):
            t.blob((c + x * 0.066, 0.128, 0.108), (0.031, 0.031, 0.017), foot_main, foot_skin(side, 0.05), rx(-18), 2, 2, 5, 9)
            t.blob((c + x * 0.066, 0.128, 0.119), (0.019, 0.019, 0.011), plush, foot_skin(side, 0.05), rx(-18), 2, 2, 4, 8)
            t.blob((c + x * 0.043, 0.093, 0.204), (0.0095, 0.0125, 0.007), 'black', foot_skin(side, 0.18), rx(-38), 2, 2, 4, 7)
            t.blob((c + x * 0.068, 0.068, 0.206), (0.0125, 0.0085, 0.006), 'outfitRose', foot_skin(side, 0.18), ry(x * 34), 2, 2, 3, 7)
        t.blob((c, 0.056, 0.234), (0.041, 0.03, 0.026), plush, foot_skin(side, 0.2), None, 2.2, 2, 5, 10)
        t.blob((c, 0.073, 0.256), (0.0145, 0.0105, 0.009), foot_dark, foot_skin(side, 0.2), None, 2, 2, 4, 8)
    return t


def school():
    t = Traje()
    white, navy, gold = 'white', 'outfitNavy', 'brass'
    for side in (-1, 1):
        t.lift_l = lambda a, y: 0.005
        sock(t, side, white, 0.136)
        leg = t.bare(t.legs[side])
        rows = [0.122, 0.17, 0.205, 0.22, 0.235, 0.25, 0.268]
        for low, high in zip(rows, rows[1:]): t.band(leg, low, high, 0.0048, navy if low in (0.205, 0.235) else white, 16, profile=((0, 1), (1, 1)))
        rim(t, t.legs[side], 0.292, 0.262, 0.0046, white, 'outfitSuitShade', 20, 0.001)
        loafer(t, side, foot_main, foot_dark, foot_dark)
        c = side * 0.135
        arch = [(c + x, y, z) for x, y, z in ((-0.079, 0.05, 0.075), (-0.055, 0.088, 0.088), (0, 0.101, 0.1), (0.055, 0.088, 0.088), (0.079, 0.05, 0.075))]
        t.ribbon(arch, [(-0.8, 0.5, 0), (-0.5, 0.8, 0.2), (0, 1, 0.4), (0.5, 0.8, 0.2), (0.8, 0.5, 0)], 0.015, foot_dark, 'Foot' + tag(side), 0.008)
        t.blob((c, 0.109, 0.103), (0.015, 0.006, 0.012), gold, 'Foot' + tag(side), rx(25), 4, 3, 3, 8)
    return t


def sandals():
    t = Traje()
    gold, coral, white, brown = 'outfitGold', 'outfitCoral', 'white', 'outfitBurlap'
    for side in (-1, 1):
        c = side * 0.135
        t.shoe(side, [(0.0, -0.096, 0.222, 0.088, 2.6), (0.026, -0.098, 0.226, 0.09, 2.6), (0.03, -0.096, 0.224, 0.088, 2.6), (0.036, -0.096, 0.224, 0.088, 2.6), (0.037, -0.08, 0.2, 0.074, 2.5)], lambda y, a: foot_main if y < 0.027 else gold if y < 0.034 else foot_main, 20, foot_dark)
        t.shoe(side, [(0.034, -0.078, 0.196, 0.071, 2.4), (0.062, -0.08, 0.196, 0.071, 2.4), (0.084, -0.08, 0.155, 0.069, 2.3, 0.04), (0.1, -0.08, 0.11, 0.068, 2.2, 0.02), (0.13, -0.077, 0.08, 0.0735, 2.2)], white, 16)
        for low, high in ((0.125, 0.16), (0.16, 0.196)): t.band(t.bare(t.legs[side]), low, high, 0.0065, white, 16, profile=((0, 1), (1, 1)))
        rim(t, t.legs[side], 0.206, 0.19, 0.0065, 'outfitSuitShade', 'outfitSuitShade', 16, 0.0015)
        for y in (0.115, 0.138, 0.161): t.blob((c - side * 0.077, y, -0.01), (0.005, 0.005, 0.009), gold, blend('Foot' + tag(side), 'Shin' + tag(side), 0.4), None, 3, 3, 3, 5)
        t.tube([(c - side * 0.02, 0.05, 0.199), (c - side * 0.02, 0.072, 0.186), (c - side * 0.02, 0.088, 0.152)], 0.0022, 'outfitSuitShade', foot_skin(side, 0.2), 3)
        for x in (-1, 1): t.tube([(c - side * 0.018, 0.078, 0.178), (c + x * 0.034, 0.092, 0.135), (c + x * 0.064, 0.08, 0.09), (c + x * 0.08, 0.036, 0.05)], [0.0075, 0.0115, 0.0115, 0.009], coral, foot_skin(side, 0.1), 6)
        t.blob((c - side * 0.018, 0.08, 0.176), (0.0125, 0.0095, 0.0125), 'outfitRosePale', foot_skin(side, 0.18), None, 2, 2, 4, 7)
        for z in (-0.045, 0.1): t.blob((c, 0.008, z), (0.075, 0.012, 0.022), foot_dark, foot_skin(side, z), None, 5, 5, 3, 8)
    return t


def ninja_boots():
    t = Traje()
    red, wine, light, steel, iron = 'outfitCrimson', 'outfitCrimsonDeep', 'outfitInkLight', 'outfitSteel', 'outfitSteelDeep'
    for side in (-1, 1):
        c, leg = side * 0.135, t.bare(t.legs[side])
        boot(t, side, foot_main, 'rubber', 0.27, 0.003, 0.018, 0.212, 0.078, shaft=0.018, sides=18)
        rim(t, t.legs[side], 0.284, 0.256, 0.0245, red, foot_dark, 18, 0.0025, profile=((0, 0.95), (0.1, 1), (1, 1)))
        for k in range(3):
            y, tilt = 0.158 + k * 0.032, 0.013 * (1 if k % 2 else -1)
            t.band(leg, lambda u, y=y, q=tilt: y - 0.0125 + q * math.cos(math.radians(u)), lambda u, y=y, q=tilt: y + 0.0125 + q * math.cos(math.radians(u)), 0.0245 + 0.001 * k, light if k % 2 else foot_trim, 18, profile=slab)
        t.tube([(c - side * 0.022, 0.02, 0.219), (c - side * 0.022, 0.052, 0.207), (c - side * 0.02, 0.071, 0.168), (c - side * 0.016, 0.084, 0.13)], [0.0045, 0.005, 0.005, 0.003], light, foot_skin(side, 0.2), 4)
        for z, y, w_, h in ((0.16, 0.012, 0.084, 0.07), (0.115, 0.012, 0.086, 0.092)):
            arch = [(c + w_ * math.cos(a), y + h * math.sin(a), z - 0.012 * (1 - math.sin(a))) for a in np.linspace(0.3, math.pi - 0.3, 6)]
            t.ribbon(arch, [np.array((math.cos(a), math.sin(a), 0.25)) for a in np.linspace(0.3, math.pi - 0.3, 6)], 0.012, red if z < 0.13 else foot_trim, foot_skin(side, z), 0.007)
        p, m, w = frame_at(leg, 78, 0.268, 0.0255)
        t.blob(p, (0.013, 0.013, 0.006), red, w, m, 2.2, 2.2, 3, 7)
        for x in (-1, 1): t.ribbon([p, p + (side * 0.003, -0.03, x * 0.012), p + (0, -0.066, x * 0.022)], m[:, 2], [0.007, 0.011, 0.012], wine if x > 0 else red, w, 0.005)
    return t


def shadow_boots():
    t = Traje()
    steel, red, brown = 'outfitSteel', 'outfitCrimson', 'leatherDark'
    for side in (-1, 1):
        c, leg = side * 0.135, t.bare(t.legs[side])
        boot(t, side, capped(foot_main, foot_dark, 0.092), 'black', 0.284, 0.004, 0.034, 0.216, 0.082, shaft=0.018, sides=18)
        rim(t, t.legs[side], 0.3, 0.276, 0.0245, red, foot_dark, 18, 0.0025, profile=((0, 0.95), (0.1, 1), (1, 1)))
        t.strap(leg, [(0, 0.13), (0, 0.2), (0, 0.285)], 0.02, 0.0245, foot_trim, 4, sink=0.01)
        for y in (0.14, 0.187, 0.234):
            t.band(leg, y - 0.0125, y + 0.0125, lambda u, k: 0.026 + 0.003 * bell(around(u), 0, 30), brown, 18, profile=slab)
            clasp(t, leg, 40, y, 0.0175, 0.018, steel, 0.0305)
        for x in (-0.034, 0.0, 0.034): t.spike((c + x, 0.062, 0.2 - abs(x) * 0.25), (x * 6, 0.8, 0.7), (0, 1, 0), 0.024, 0.0085, 0.0085, steel, foot_skin(side, 0.2), 0, 1, 6)
        t.spike((c, 0.06, -0.098), (0, 0.15, -1), (0, 1, 0), 0.026, 0.012, 0.012, steel, 'Foot' + tag(side), 0, 1, 6)
    return t


def gala_boots():
    t = Traje()
    gold, brown = 'outfitGold', 'outfitGoldDeep'
    for side in (-1, 1):
        c, leg = side * 0.135, t.bare(t.legs[side])
        boot(t, side, capped(foot_main, foot_dark, 0.08), 'black', 0.28, 0.002, 0.024, 0.212, 0.079, shaft=0.019, sides=18)
        dip = lambda u: 0.016 * math.exp(-(around(u) / 30) ** 2)
        rim(t, t.legs[side], lambda u: 0.302 - dip(u) * 0.4, lambda u: 0.27 - dip(u), 0.0245, gold, foot_dark, 18, 0.0025, profile=((0, 0.95), (0.1, 1), (1, 1)))
        t.band(leg, lambda u: 0.246 - dip(u), lambda u: 0.254 - dip(u), 0.0245, brown, 18, profile=slab)
        p = leg(0, 0.258, 0.0275)[0]
        t.blob(p, (0.013, 0.012, 0.0055), gold, 'Shin' + tag(side), None, 2, 2, 4, 7)
        t.tube([p, p + (0, -0.016, 0), p + (0, -0.05, 0)], [0.0055, 0.0115, 0.0105], brown, 'Shin' + tag(side), 6, (0, 0, 1), 0.5)
        t.band(leg, 0.128, 0.14, 0.0255, foot_dark, 18, profile=slab)
        t.blob((c, 0.024, -0.05), (0.081, 0.024, 0.05), 'black', 'Foot' + tag(side), None, 4, 5, 3, 12)
        t.ribbon([(c + side * 0.083, 0.05, 0.02), (c + side * 0.076, 0.06, -0.05), (c, 0.066, -0.104), (c - side * 0.076, 0.06, -0.05), (c - side * 0.083, 0.05, 0.02)], [(side, 0, 0.1), (side, 0, -0.6), (0, 0, -1), (-side, 0, -0.6), (-side, 0, 0.1)], 0.006, gold, 'Foot' + tag(side), 0.007)
        t.tube([(c, 0.066, -0.105), (c, 0.07, -0.13)], [0.007, 0.006], gold, 'Foot' + tag(side), 5)
        t.blob((c, 0.07, -0.135), (0.016, 0.016, 0.005), gold, 'Foot' + tag(side), None, 2, 2, 3, 8)
    return t


def sabatons():
    t = Traje()
    light, gold = 'outfitSteelLight', 'outfitGold'
    for side in (-1, 1):
        c, leg = side * 0.135, t.bare(t.legs[side])
        boot(t, side, capped(foot_main, foot_trim, 0.08), foot_dark, 0.205, 0.004, 0.02, 0.23, 0.08, shaft=0.018, sides=18)
        for z, y, w_, h in ((0.18, 0.02, 0.084, 0.061), (0.14, 0.02, 0.088, 0.084), (0.1, 0.02, 0.089, 0.1)):
            arch = [(c + w_ * math.cos(a), y + h * math.sin(a), z - 0.012 * (1 - math.sin(a))) for a in np.linspace(0.12, math.pi - 0.12, 8)]
            t.ribbon(arch, [np.array((math.cos(a), math.sin(a), 0.12)) for a in np.linspace(0.12, math.pi - 0.12, 8)], 0.021, foot_trim if abs(z - 0.14) < 0.01 else foot_main, foot_skin(side, z), 0.008)
        t.spike((c, 0.045, 0.222), (0, 0.12, 1), (0, 1, 0), 0.03, 0.016, 0.02, light, foot_skin(side, 0.24), 0, 2, 7)
        t.band(leg, 0.128, 0.152, 0.0265, foot_trim, 18, profile=slab)
        rim(t, t.legs[side], 0.217, 0.19, 0.0245, gold, foot_dark, 18, 0.0025, profile=((0, 0.95), (0.1, 1), (1, 1)))
        for u in (-90, 90): t.stamp(leg, u, 0.14, circle(8, 0.016), 0.029, gold, dome=0.002, bevel=0.12, sink=0.014)
        t.blob((c, 0.07, -0.094), (0.05, 0.036, 0.018), foot_trim, 'Foot' + tag(side), None, 2.4, 2.4, 4, 9)
    return t


def moon_boots():
    t = Traje()
    orange, iron, steel, white = 'outfitCoral', 'outfitSteelDeep', 'outfitSteel', 'white'
    for way in (-1, 1):
        c, leg = way * 0.135, t.bare(t.legs[way])
        boot(t, way, lambda y, a: foot_trim if y < 0.082 and around(a) < 58 else foot_main, lambda a: orange, 0.27, 0.012, 0.036, 0.226, 0.09, toe=0.01, shaft=0.011, sides=18)
        for z in (-0.06, 0.005, 0.07, 0.135, 0.195): t.blob((c + way * (0.108 if 0 < z < 0.15 else 0.099), 0.018, z), (0.01, 0.017, 0.012), iron, foot_skin(way, z), None, 5, 5, 3, 6)
        rim(t, t.legs[way], 0.292, 0.258, 0.0258, iron, foot_dark, 18, 0.002, profile=((0, 0.95), (0.1, 1), (1, 1)))
        t.band(leg, 0.236, 0.25, 0.0272, orange, 18, profile=slab)
        t.band(leg, 0.134, 0.156, lambda u, k: 0.0285 + 0.016 * max(0, math.cos(math.radians(u))) ** 2, iron, 18, profile=slab)
        t.stamp(leg, 0, 0.205, box(0.036, 0.022, 5, 12), 0.0285, foot_trim, bevel=0.12, sink=0.014)
        t.stamp(leg, 0, 0.205, box(0.022, 0.006, 5, 8), 0.0305, orange, sink=0.027)
        t.blob((c, 0.114, 0.128), (0.02, 0.008, 0.017), steel, foot_skin(way, 0.12), rx(26), 5, 4, 3, 8)
    return t


bottoms = {1: (dinosaur, (116, 196, 128)), 2: (bear, (186, 122, 70)), 3: (pleats, (48, 62, 110)), 4: (kimono, (98, 52, 122)), 5: (ninja, (44, 47, 66)), 6: (shadow, (62, 66, 90)), 7: (gala, (44, 58, 104)), 8: (leaves, (112, 146, 60)), 9: (greaves, (164, 175, 194)), 10: (space, (236, 238, 242))}
shoes = {1: (paws, (116, 196, 128)), 2: (slippers, (186, 122, 70)), 3: (school, (118, 74, 46)), 4: (sandals, (88, 46, 112)), 5: (ninja_boots, (44, 47, 66)), 6: (shadow_boots, (46, 48, 66)), 7: (gala_boots, (46, 48, 62)), 8: (sabatons, (164, 175, 194)), 9: (moon_boots, (236, 238, 242))}
