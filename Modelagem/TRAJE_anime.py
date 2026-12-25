from TRAJE_pecas import *


def school():
    t = Traje()
    white, navy, deep, red, gold = 'outfitSuit', 'outfitNavy', 'outfitNavyDeep', 'outfitRibbon', 'outfitGold'
    blouse = lambda a, y: (0.012 + 0.016 * math.exp(-((y - 1.02) / 0.06) ** 2)) * float(np.interp(y, [0.96, 0.99], [0.1, 1]))
    rows = ([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 9.8, 10.4, 10.9, 11.3], lambda a, r: float(np.interp(r, [0, 3, 6, 8, 9, 9.8, 10.4, 10.9, 11.3], [0.01, 0.017, 0.022, 0.022, 0.03, 0.04, 0.043, 0.03, 0.006])))
    t.suit([0.9, 0.95, 0.985, 1.03, 1.09, 1.15, 1.215, 1.282, 1.338, 1.362], blouse, white, arm=rows[0], arm_lift=rows[1])
    inner = table((0, 1.168), (11, 1.352), (30, 1.358), (180, 1.358))
    outer = table((0, 1.118), (10, 1.182), (24, 1.247), (38, 1.292), (52, 1.308), (90, 1.312), (118, 1.298), (127, 1.252), (131, 1.172), (180, 1.166))
    us = [0, 5, 10, 17, 24, 31, 38, 46, 56, 70, 90, 106, 118, 123, 127, 131, 143, 160, 180]
    us = us + [360 - u for u in us[-2:0:-1]]
    mantle(t, t.T, us, inner, outer, [0, 0.2, 0.4, 0.55, 0.7, 0.78, 0.88, 1.0], lambda u, m: 0.015 + 0.002 * m + 0.012 * bell(abs((u + 180) % 360 - 180), 92, 26) * m, lambda u, m: white if 0.7 < m < 0.78 else navy)
    t.panel(t.T, lambda y: -max(1.0, (y - 1.15) * 62), lambda y: max(1.0, (y - 1.15) * 62), 1.16, 1.335, 4, 3, 0.004, deep, puff=0.001)
    t.stamp(t.T, 0, 1.292, circle(8, 0.013), 0.009, gold, dome=0.003)
    c, n, w = t.T(0, 1.128, 0.03)
    t.bow(c, rx(-4), 0.112, red, w, None, 0.22, 0.42, 0.17, None, torso_skin((0, 1.05, 0.16)), 0.42, 8)
    t.sheet(folds(20, 0.965, 0.505, (0.236, 0.172), (0.312, 0.262), (0, 0.25, 0.5, 0.75, 0.86, 0.91, 1)), lambda p: drape(p, 0.92, 0.9, 0.68, 0.1), lambda a, b: white if 0.7 < b < 0.8 else deep if int(a * 40) % 2 == 0 else navy, 0.007, deep, closed=True)
    t.band(t.bare(t.T), 0.946, 0.992, 0.034, deep, 28)
    for u in (-26, 26): t.stamp(t.bare(t.T), u, 0.969, circle(8, 0.012), 0.04, gold, dome=0.003, sink=0.03)
    t.stamp(t.T, 40, 1.17, box(0.026, 0.024), 0.007, navy, bevel=0.1)
    t.stamp(t.T, 40, 1.17, star(5, 0.016, 0.45), 0.011, gold, dome=0.002, sink=0.004)
    for side in (-1, 1):
        t.band(t.bare(t.arms[side]), 12.0, 10.75, 0.022, lambda u, k: white if 0.3 < k < 0.52 else navy, 18, profile=((0, -0.004), (0.05, 0.85), (0.32, 1), (0.5, 1), (0.95, 0.9), (1, -0.004)))
        t.band(t.bare(t.legs[side]), 0.392, 0.428, 0.009, 'white', 18, ribs=0.7)
        sock(t, side, 'white')
        low_shoe(t, side, 'leather', 'leatherDark', 'leatherDark')
        arch = [(side * 0.135 + x, y, z) for x, y, z in ((-0.079, 0.05, 0.075), (-0.055, 0.088, 0.088), (0, 0.101, 0.1), (0.055, 0.088, 0.088), (0.079, 0.05, 0.075))]
        t.ribbon(arch, [(-0.8, 0.5, 0), (-0.5, 0.8, 0.2), (0, 1, 0.4), (0.5, 0.8, 0.2), (0.8, 0.5, 0)], 0.013, 'leatherDark', 'Foot' + tag(side), 0.007)
        t.blob((side * 0.135, 0.108, 0.103), (0.013, 0.005, 0.01), 'brass', 'Foot' + tag(side), rx(25), 4, 3, 3, 8)
    return t


def kimono(hanging=False):
    t = Traje()
    plum, deep, rose, pale, cream, gold, brown = 'outfitPlum', 'outfitPlumDeep', 'outfitRose', 'outfitRosePale', 'outfitCream', 'outfitGold', 'outfitGoldDeep'

    def sleeve(a, r):
        k = float(smooth(3.5, 11, r))
        back = max(0.0, -math.sin(math.radians(a)) if hanging else -math.cos(math.radians(a)))
        return 0.013 + k * (0.016 + 0.17 * back ** 1.3)

    t.suit([0.86, 0.925, 0.98, 1.04, 1.1, 1.16, 1.215, 1.282, 1.338, 1.362], 0.014, lambda a, y: gold if 0.94 < y < 1.09 else plum, arm=[0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11.2], arm_lift=sleeve, arm_slot=plum)
    open_ = lambda y: float(np.interp(y, [1.16, 1.22, 1.305, 1.352, 1.36], [2, 8, 20, 38, 50]))
    t.panel(t.T, lambda y: -open_(y), open_, 1.165, 1.36, 4, 7, 0.0055, cream)
    cross_collar(t, pale, pale, 0.019, 0.013, rose, 1.09)
    skin = lambda p: drape(p, 0.9, 0.87, 0.62, 0.12, 0.85)
    s = skirt_field((0.236, 0.168), (0.276, 0.226), 0.95, 0.16, 2.5, 1.2, (0.008, 0.004), skin=skin)
    hang(t, s, 0.95, 0.16, lambda u, b: rose if b > 0.88 else plum, 30, 7, pale, 0.008, heights=lambda u: [0.95, 0.85, 0.73, 0.6, 0.47, 0.34, 0.2, 0.16])
    t.strap(s, [(9, 0.93), (13, 0.7), (16, 0.45), (17, 0.165)], 0.016, 0.012, pale, 9)
    for y0, y1, lift, slot in ((0.925, 1.108, 0.03, gold), (1.095, 1.127, 0.034, rose), (0.912, 0.938, 0.035, brown)): t.band(t.bare(t.T), y0, y1, lift, slot, 28, profile=tall_band if y1 - y0 > 0.1 else thin)
    loop = [t.bare(t.T)(u, 1.016, 0.032)[0] for u in range(0, 360, 15)]
    t.tube(loop, 0.0085, 'outfitCoral', [torso_skin(p) for p in loop], 6, (0, 1, 0), 1.0, False, True)
    p, m, w = frame_at(t.bare(t.T), 0, 1.016, 0.04)
    t.blob(p, (0.02, 0.016, 0.012), 'outfitCoral', w, m, 2.4, 2.4, 4, 8)
    for x in (-1, 1): t.tube([p + (x * 0.006, 0, 0), p + (x * 0.02, -0.04, 0.004), p + (x * 0.024, -0.085, 0.006)], [0.0055, 0.0055, 0.009], 'outfitCoral', torso_skin((0, 0.98, 0.1)), 6)
    back = np.array((0, 1.045, -0.228))
    t.bow(back + (0, 0.03, -0.012), ry(180), 0.2, gold, torso_skin((0, 1.05, -0.15)), rose, 0.14, 0.4, 0.27, brown, torso_skin((0, 0.96, -0.15)), 0.38, 10)
    t.bow(back + (0, 0.075, 0.0), ry(180), 0.155, rose, torso_skin((0, 1.05, -0.15)), rose, -0.1, 0.35, 0.0, None, None, 0.4, 8)
    places = [(s, -34, 0.36, 0.055, rose), (s, -10, 0.27, 0.036, pale), (s, -62, 0.27, 0.042, pale), (s, -50, 0.5, 0.03, pale), (s, 40, 0.3, 0.048, rose), (s, 64, 0.42, 0.034, pale), (s, 92, 0.29, 0.052, rose), (s, 128, 0.38, 0.04, pale), (s, 158, 0.27, 0.05, rose), (s, 186, 0.45, 0.038, pale), (s, 206, 0.29, 0.046, rose), (s, 238, 0.4, 0.034, pale), (s, 262, 0.28, 0.05, rose), (s, 172, 0.64, 0.03, rose), (s, -78, 0.66, 0.026, rose), (t.T, -38, 1.255, 0.036, rose), (t.T, -53, 1.19, 0.022, pale), (t.T, 146, 1.27, 0.034, pale), (t.T, 205, 1.22, 0.04, rose), (t.T, 224, 1.29, 0.024, pale)]
    for k, (surf, u, y, r, petal) in enumerate(places): flower_on(t, surf, u, y, r, petal, gold, k * 37 % 72, 0.0095 if surf is s else 0.0035, False)
    for side in (-1, 1):
        arm = t.arms[side]
        t.band(arm, 11.22, 10.55, 0.0035, rose, 16, profile=((0, -0.002), (0.04, 1), (0.96, 1), (1, -0.002)))
        for k, (u, r, q, petal) in enumerate(((95, 9.4, 0.04, rose), (128, 7.7, 0.028, pale), (62, 8.0, 0.022, pale), (100, 5.0, 0.03, pale if side > 0 else rose))): flower_on(t, arm, u, r, q, petal, gold, k * 31, 0.004, False)
        t.shoe(side, [(0.0, -0.096, 0.222, 0.088, 2.6), (0.03, -0.098, 0.226, 0.09, 2.6), (0.034, -0.095, 0.223, 0.087, 2.6), (0.035, -0.08, 0.2, 0.074, 2.5)], lambda y, a: deep if y < 0.03 else gold, 20, deep)
        t.shoe(side, [(0.034, -0.078, 0.196, 0.071, 2.4), (0.062, -0.08, 0.196, 0.071, 2.4), (0.084, -0.08, 0.155, 0.069, 2.3, 0.04), (0.1, -0.08, 0.11, 0.068, 2.2, 0.02), (0.13, -0.078, 0.082, 0.07, 2.2), (0.19, -0.088, 0.078, 0.08, 2.2)], 'white', 16)
        for x in (-1, 1):
            c = side * 0.135
            t.tube([(c - side * 0.018, 0.076, 0.178), (c + x * 0.034, 0.09, 0.135), (c + x * 0.064, 0.078, 0.09), (c + x * 0.078, 0.04, 0.055)], [0.007, 0.0095, 0.0095, 0.008], 'outfitCoral', foot_skin(side, 0.1), 6)
    return t


def ninja():
    t = Traje()
    ink, soft, light, red, wine, steel, dark = 'outfitInk', 'outfitInkSoft', 'outfitInkLight', 'outfitCrimson', 'outfitCrimsonDeep', 'outfitSteel', 'outfitSteelDeep'
    sleeve = lambda a, r: float(np.interp(r, [0, 3, 6, 7, 8, 8.4, 11.5], [0.01, 0.014, 0.022, 0.03, 0.026, 0.008, 0.008]))
    trouser = lambda a, y: float(np.interp(y, [0.13, 0.34, 0.37, 0.41, 0.46, 0.55, 0.7], [0.008, 0.01, 0.03, 0.042, 0.038, 0.03, 0.022]))
    t.suit(torso_rows, lambda a, y: 0.013 if y > 0.95 else 0.008, ink, arm=[0, 1, 2, 3, 4.5, 6, 7, 7.7, 8.2, 8.8, 11.6], arm_lift=sleeve, leg=[0.7, 0.62, 0.54, 0.48, 0.43, 0.395, 0.365, 0.335, 0.24, 0.13], leg_lift=trouser)
    open_ = lambda y: float(np.interp(y, [1.16, 1.22, 1.305, 1.352, 1.36], [2, 8, 20, 38, 50]))
    t.panel(t.T, lambda y: -open_(y), open_, 1.165, 1.352, 4, 6, 0.006, wine)
    cross_collar(t, light, light, 0.02, 0.012, None, 0.965, 34)
    t.band(t.bare(t.T), 0.905, 0.987, 0.036, red, 28, profile=tall_band)
    t.band(t.bare(t.T), 0.935, 0.956, 0.042, wine, 28, profile=wedge)
    s = skirt_field((0.252, 0.184), (0.284, 0.226), 0.93, 0.62, 2.5, 1.0, (0.006, 0.0), skin=lambda p: drape(p, 0.8, 0.9, 0.66, 0.08))
    for u0, u1, low in ((-46, 40, 0.63), (134, 226, 0.6)): hang(t, s, 0.93, low, lambda u, b: red if b > 0.86 else soft, 7, 4, wine, 0.008, u0=u0, u1=u1, heights=lambda u, lo=low: [0.93, 0.83, 0.73, lo + 0.03, lo])
    c, m, w = frame_at(t.bare(t.T), 52, 0.945, 0.04)
    t.blob(c, (0.03, 0.03, 0.022), red, w, m, 2.4, 2.4, 5, 9)
    hip = lambda p: drape(p, 0.8, 0.9, 0.7, 0.05)
    n = m[:, 2]
    tail(t, [c, c + n * 0.022 + (0.01, -0.08, 0), c + n * 0.03 + (0.022, -0.19, 0.01), c + n * 0.045 + (0.04, -0.3, -0.005)], n, [0.02, 0.03, 0.034, 0.03], red, hip, 0.007, wine)
    tail(t, [c, c + n * 0.03 + (-0.02, -0.06, 0.01), c + n * 0.042 + (-0.034, -0.14, 0.018), c + n * 0.05 + (-0.04, -0.22, 0.03)], n, [0.02, 0.028, 0.03, 0.026], red, hip, 0.007, wine)
    t.strap(t.T, [(-150, 1.2), (-128, 1.31), (-90, 1.352), (-50, 1.33), (-24, 1.235), (6, 1.12), (46, 0.965)], 0.021, 0.017, 'leatherDark', 18)
    for u, y in ((-31, 1.262), (-16, 1.205), (-1, 1.148)):
        p, m, w = frame_at(t.T, u, y, 0.03)
        across, down = m[:, 0], -m[:, 1]
        along = unit(down * 0.9 + across * 0.35)
        turn = np.stack((np.cross(along, m[:, 2]), along, m[:, 2]), 1)
        t.blob(p - along * 0.012, (0.0085, 0.026, 0.0085), light, w, turn, 2, 3, 4, 6)
        t.tube([p - along * 0.05 + (m[:, 2] * math.cos(a) * 0 + turn[:, 0] * math.sin(a) + along * -math.cos(a)) * 0.012 for a in np.linspace(0, math.tau, 7)[:-1]], 0.004, steel, w, 3, m[:, 2], 1.0, False, True)
        t.spike(p + along * 0.012, along, turn[:, 0], 0.052, 0.0145, 0.0065, steel, w, 0, 2, 4)
    neck = lambda p, i: blend('Torso', 'Head', 0.1)
    torus(t, 1.352, 0.193, 0.15, 0.0, 0.032, red, 22, 6, neck, None, 2.2, lambda a: -0.03 * max(0, math.cos(math.radians(a))) ** 2 + 0.006 * math.sin(math.radians(a * 3)))
    torus(t, 1.383, 0.183, 0.142, 0.002, 0.026, red, 22, 6, neck, None, 2.2, lambda a: -0.016 * max(0, math.cos(math.radians(a))) ** 2 + 0.007 * math.sin(math.radians(a * 2 + 60)))
    nape = np.array((-0.1, 1.36, -0.16))
    t.blob(nape + (0, 0, -0.012), (0.036, 0.034, 0.03), red, 'Torso', None, 2.3, 2.3, 5, 9)
    tail(t, [nape + (0.01, 0, -0.015), nape + (-0.07, 0.005, -0.075), nape + (-0.16, -0.02, -0.12), nape + (-0.25, -0.03, -0.185), nape + (-0.35, -0.075, -0.225)], (0.55, 0.25, -0.8), [0.022, 0.045, 0.06, 0.068, 0.062], red, 'Torso', 0.009, wine)
    tail(t, [nape + (0.012, -0.012, -0.02), nape + (-0.008, -0.09, -0.06), nape + (-0.035, -0.19, -0.07), nape + (-0.06, -0.28, -0.1), nape + (-0.1, -0.37, -0.115)], (-0.25, 0.2, -1.0), [0.024, 0.042, 0.053, 0.06, 0.054], red, 'Torso', 0.009, wine)
    arm = t.arms[-1]
    for k, (r0, r1, lift) in enumerate(((5.6, 3.7, 0.012), (4.5, 2.4, 0.02), (3.2, 0.9, 0.028))):
        t.panel(arm, lambda r: 38, lambda r: 142, r0, r1, 6, 3, lambda s_, k_: lift - 0.006 * k_, dark if k % 2 == 0 else steel, puff=0.006)
        for u in (62, 90, 118): t.stamp(arm, u, r0 - 0.35, circle(6, 0.008), lift + 0.006, red, dome=0.003, sink=lift - 0.004)
    for side in (-1, 1):
        arm, leg = t.arms[side], t.legs[side]
        t.panel(arm, lambda r: 34, lambda r: 146, 11.3, 8.75, 6, 4, 0.014, dark, puff=0.006)
        t.panel(arm, lambda r: 82, lambda r: 98, 11.1, 8.95, 2, 3, 0.026, steel, puff=0.002)
        for r in (9.1, 10.9): t.band(arm, r + 0.24, r - 0.24, 0.022, red, 14, profile=thin)
        t.band(t.bare(arm), 12.0, 11.3, 0.014, soft, 16)
        t.band(t.bare(leg), 0.335, 0.362, 0.02, light, 18)
        for k in range(4):
            y = 0.2 + k * 0.036
            tilt = 0.012 * (1 if k % 2 else -1)
            t.band(t.bare(leg), lambda u, y=y, q=tilt: y - 0.017 + q * math.cos(math.radians(u)), lambda u, y=y, q=tilt: y + 0.017 + q * math.cos(math.radians(u)), 0.016 + 0.002 * (k % 2), light if k % 2 else soft, 14, profile=wedge)
        t.band(leg, 0.42, 0.446, 0.004, red, 16, profile=thin)
        t.stamp(leg, 0, 0.433, box(0.066, 0.056, 2.8, 14), 0.012, dark, dome=0.014, bevel=0.16)
        t.stamp(leg, 0, 0.433, box(0.03, 0.026, 2.8, 10), 0.027, steel, dome=0.004, bevel=0.16, sink=0.012)
        boot(t, side, ink, 'rubber', 0.185, 0.004, 0.018, 0.212, 0.078, shaft=0.018, sides=18)
        t.band(t.bare(leg), 0.16, 0.19, 0.036, red, 18, profile=thin)
        c = side * 0.135
        t.tube([(c - side * 0.022, 0.02, 0.219), (c - side * 0.022, 0.052, 0.207), (c - side * 0.02, 0.071, 0.168), (c - side * 0.016, 0.082, 0.13)], [0.0045, 0.005, 0.005, 0.003], light, foot_skin(side, 0.2), 4)
    return t


def overcoat():
    t = Traje()
    ink, soft, light, red, wine, steel = 'outfitInk', 'outfitInkSoft', 'outfitInkLight', 'outfitCrimson', 'outfitCrimsonDeep', 'outfitSteel'
    side_of = lambda a: abs((a + 180) % 360 - 180)
    coat = lambda a, y: 0.006 if side_of(a) < 20 else 0.026 if y > 1.0 else 0.024
    sleeve = lambda a, r: float(np.interp(r, [0, 3, 8, 11.6], [0.02, 0.022, 0.02, 0.03]))
    t.suit(torso_rows, lambda a, y: coat(a, y) if y > 0.93 else 0.006, lambda a, y: soft if side_of(a) < 16 or y < 0.93 else ink, arm=[0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11.6], arm_lift=sleeve, arm_slot=ink, leg_lift=0.007)
    s = skirt_field((0.254, 0.19), (0.36, 0.318), 0.985, 0.2, 2.4, 1.15, (0.008, -0.03), 0.03, 7, skin=lambda p: drape(p, 0.9, 0.92, 0.66, 0.08, 0.85))
    ragged = lambda u: 0.2 + (0.0 if round(u / 7.4) % 2 else 0.055) + 0.03 * math.sin(u * 0.11)
    hang(t, s, 0.985, 0.2, ink, 44, 7, red, 0.009, u0=17, u1=343, heights=lambda u: [0.985, 0.9, 0.78, 0.65, 0.52, 0.4, 0.31, ragged(u)], edge=ink)
    tall = field(lambda u, y: np.array((float(np.interp(y, [1.33, 1.37, 1.41, 1.5], [0.186, 0.2, 0.25, 0.318])) * float(power(math.sin(math.radians(u)), 2.3)), y, float(np.interp(y, [1.33, 1.37, 1.41, 1.5], [0.148, 0.162, 0.21, 0.27])) * float(power(math.cos(math.radians(u)), 2.3)))), lambda p: blend('Torso', 'Head', 0.08))
    hang(t, tall, 1.335, 1.48, red, 26, 4, ink, 0.012, u0=34, u1=326, heights=lambda u: [1.335, 1.372, 1.405, 1.44, 1.462 + 0.03 * abs(math.cos(math.radians(u))) + (0.012 if side_of(u) < 50 else 0)], edge=ink)
    for way in (-1, 1):
        lapel = lambda y: float(np.interp(y, [1.02, 1.12, 1.215, 1.23, 1.3, 1.345], [22, 34, 50, 40, 46, 44]))
        left, right = (lambda y: 15, lapel) if way > 0 else (lambda y: -lapel(y), lambda y: -15)
        grid = t.panel(t.bare(t.T), left, right, 1.02, 1.345, 3, 7, lambda a, b: 0.036, red, sink=0.01)
        t.strap(t.bare(t.T), [(way * 17, 0.95), (way * 17, 1.0), (way * 16, 1.05)], 0.008, 0.034, wine, 3)
        t.band(t.bare(t.arms[way]), 11.95, 10.7, 0.034, soft, 16)
        t.band(t.bare(t.arms[way]), 11.0, 10.75, 0.038, red, 16)
        for r in (0.8, 1.9, 3.0):
            p, m, w = frame_at(t.arms[way], 90, r, -0.002)
            t.spike(p, m[:, 2], m[:, 1], 0.036, 0.015, 0.015, steel, w, 0, 2, 7)
        t.panel(t.arms[way], lambda r: 62, lambda r: 118, 3.9, 0.4, 3, 4, 0.006, soft)
        leg = t.legs[way]
        boot(t, way, ink, 'black', 0.345, 0.004, 0.03, 0.216, 0.082, shaft=0.018, sides=18)
        t.strap(s, [(way * 20, 0.975), (way * 20, 0.7), (way * 20, 0.45), (way * 20, 0.27)], 0.0075, 0.011, red, 6)
        for y in (0.175, 0.245, 0.315):
            t.band(t.bare(leg), y - 0.013, y + 0.013, 0.036, 'leatherDark', 14, profile=thin)
            buckle(t, t.bare(leg), 62, y, 0.018, 0.018, steel, 0.043)
    for y in (1.075, 1.0):
        t.strap(t.bare(t.T), [(-40, y), (-20, y), (0, y), (20, y), (40, y)], 0.0135, 0.041, 'leatherDark', 10)
        buckle(t, t.bare(t.T), 0, y, 0.026, 0.021, steel, 0.047)
        for u in (-36, 36): t.stamp(t.bare(t.T), u, y, circle(7, 0.0085), 0.047, steel, dome=0.004, sink=0.036)
    t.band(t.bare(t.T), 0.905, 0.95, 0.02, 'leatherDark', 24)
    buckle(t, t.bare(t.T), 0, 0.928, 0.032, 0.028, steel, 0.027)
    t.strap(t.bare(t.T), [(138, 1.0), (160, 1.0), (180, 1.0), (200, 1.0), (222, 1.0)], 0.02, 0.036, soft, 8)
    for u in (146, 214): t.stamp(t.bare(t.T), u, 1.0, circle(8, 0.012), 0.043, steel, dome=0.004, sink=0.03)
    arc = [(180 + 21 * math.cos(math.radians(a)) + 4, 1.195 + 0.075 * math.sin(math.radians(a))) for a in range(55, 306, 25)]
    t.strap(t.T, arc, lambda k: 0.002 + 0.021 * math.sin(k * math.pi), 0.006, steel, 16, sink=-0.003)
    t.stamp(t.T, 188, 1.195, star(4, 0.03, 0.32), 0.006, red, dome=0.004)
    for r0, r1, drop in ((24, 84, 0.075), (24, 84, 0.11)):
        a, b = s(r0, 0.92, 0.0)[0], s(r1, 0.9, 0.012)[0]
        line = []
        for i in range(9):
            k = i / 8
            u = mix(r0, r1, k)
            line.append(s(u, 0.915 - drop * math.sin(math.pi * k), 0.014)[0])
        t.tube(line, 0.0055, steel, [drape(p, 0.9, 0.92, 0.66, 0.08, 0.85) for p in line], 5)
    p, m, w = frame_at(t.bare(t.T), 0, 1.262, 0.014)
    t.tube([t.bare(t.T)(u, 1.262 + 0.085 * (abs(u) / 34) ** 1.4, 0.009)[0] for u in (-34, -24, -12, 0, 12, 24, 34)], 0.0045, steel, torso_skin((0, 1.29, 0.12)), 4)
    t.blob(p + (0, -0.014, 0), (0.017, 0.024, 0.012), red, w, m, 2.6, 2.0, 4, 6)
    t.blob(p + (0, 0.012, 0), (0.011, 0.006, 0.009), steel, w, m, 2, 2, 4, 6)
    return t
