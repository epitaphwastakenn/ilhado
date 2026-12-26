import random
from PECAS_trajes_kit import *

main, trim, dark = tint_names['top']
baggy = curve((0, 0.012), (3, 0.018), (6, 0.023), (7.4, 0.027), (8.2, 0.022), (9, 0.03), (9.8, 0.026), (10.4, 0.034), (11, 0.026), (11.7, 0.014))
baggy_rows = [0, 1, 2, 3, 4.5, 6, 7.4, 8.2, 9, 9.8, 10.4, 10.92]
low_snug = 0.84


def basic(snug, rows, lift, arm_rows, arm_lift, slot=main, arm_slot=None, top_ring=True):
    t = Traje()
    if snug: trunk(t, [low_snug, 0.9, 0.97, 1.04, 1.11, 1.17, 1.362], tight, slot, arm_tight, 0.006, arm_slot, lining=dark)
    else: trunk(t, rows, lift, slot, arm_rows, arm_lift, arm_slot, lining=dark, top_ring=top_ring)
    return t


def snug_hem(t): rim(t, t.T, low_snug, low_snug + 0.03, t.lift_t, dark, dark, 24, 0.0008)


def dinosaur(snug=False):
    cream, coral = 'outfitCream', 'outfitCoral'
    belly = lambda a, y: (0.019 + 0.017 * math.exp(-((y - 0.99) / 0.13) ** 2) * (1.15 if around(a) < 70 else 0.8))
    t = basic(snug, [0.841, 0.925, 0.98, 1.04, 1.1, 1.16, 1.362], belly, baggy_rows, lambda a, r: baggy(r))
    torus(t, 1.379, 0.17 if not snug else 0.164, 0.131 if not snug else 0.124, -0.008, 0.019 if not snug else 0.014, dark, 28, 5, lumps=0.005)
    half = lambda y: 47 * math.sqrt(max(0.05, 1 - ((y - 1.075) / 0.235) ** 2))
    if snug:
        snug_hem(t)
        marks = [0.86, 0.945, 1.03, 1.115, 1.2, 1.29]
        for low, high in zip(marks, marks[1:]): t.panel(t.T, lambda y: -half(y), half, low, high + 0.003, 8, 2, lambda s, k: 0.0085 - 0.0035 * k, cream, sink=-0.003)
    else:
        rim(t, t.T, 0.803, 0.845, t.lift_t, dark, dark, 32, 0.002, 0.004, profile=((0, 0.95), (0.15, 1), (1, 1)))
        marks = [0.862, 0.94, 1.02, 1.105, 1.195, 1.29]
        for low, high in zip(marks, marks[1:]): t.panel(t.T, lambda y: -half(y), half, low, high + 0.01, 8, 2, lambda s, k, end=high == marks[-1]: 0.021 - (0.011 if end else 0.0175) * k, cream, sink=-0.009)
        for y, h, l in ((1.33, 0.06, 0.036), (1.25, 0.088, 0.05), (1.15, 0.106, 0.058), (1.04, 0.1, 0.056), (0.935, 0.078, 0.046)):
            p, n, w = t.T(180, y, -0.012)
            t.spike(p, unit(n + (0, 0.16, 0)), (0, 1, 0), h, l, 0.03, coral, w, 0.12, 4, 8, 0.6)
    for side in (-1, 1):
        rim(t, t.arms[side], 12.0, 10.85, 0.017 if not snug else 0.0075, dark, dark, 22, 0.001, 0.004 if not snug else 0.0015, profile=((0, 0.95), (0.15, 1), (1, 1)))
        for u, r, q in ((78, 3.4, 0.034), (112, 4.6, 0.02), (62, 5.4, 0.016), (92, 8.3, 0.026)): t.stamp(t.arms[side], u, r, circle(9, q), 0.0016, dark, bevel=0.06)
        t.stamp(t.T, 180 - side * 50, 1.2, circle(9, 0.034), 0.0016, dark, bevel=0.06)
        t.stamp(t.T, 180 - side * 38, 1.09, circle(9, 0.02), 0.0016, dark, bevel=0.06)
        t.stamp(t.T, 180 - side * 66, 0.98, circle(9, 0.026), 0.0016, dark, bevel=0.06)
    return t


def bear(snug=False):
    plush, red = 'outfitPlush', 'outfitRibbon'
    belly = lambda a, y: 0.019 + 0.03 * math.exp(-((y - 0.985) / 0.13) ** 2)
    t = basic(snug, [0.841, 0.925, 0.98, 1.04, 1.1, 1.16, 1.362], belly, baggy_rows, lambda a, r: baggy(r) * 1.18)
    half = lambda y: 44 * math.sqrt(max(0.03, 1 - ((y - 1.0) / 0.15) ** 2))
    if snug:
        snug_hem(t)
        torus(t, 1.372, 0.17, 0.13, -0.008, 0.019, plush, 28, 6, lumps=0.007)
        t.panel(t.T, lambda y: -half(y), half, 0.855, 1.145, 10, 6, 0.0025, plush, puff=0.003, sink=-0.002)
        t.stamp(t.T, 0, 1.0, heart(0.046), 0.0065, red, dome=0.002, bevel=0.12, sink=0.003)
        flat_bow(t, 0, 1.312, 0.062, red, red, 0.002, 0.006)
    else:
        rim(t, t.T, 0.803, 0.845, t.lift_t, dark, dark, 32, 0.002, 0.004, profile=((0, 0.95), (0.15, 1), (1, 1)))
        torus(t, 1.374, 0.182, 0.142, -0.008, 0.028, plush, 32, 8, lumps=0.011)
        t.panel(t.T, lambda y: -half(y), half, 0.855, 1.145, 10, 8, 0.008, plush, puff=0.013)
        t.stamp(t.T, 0, 1.0, heart(0.05), 0.027, red, dome=0.008, bevel=0.12, sink=0.01)
        t.bow(t.T(0, 1.31)[0] + (0, 0.008, 0.026), rx(-10), 0.105, red, torso_skin((0, 1.28, 0.1)), None, 0.1, 0.5, 0.0, sides=10)
    for side in (-1, 1):
        rim(t, t.arms[side], 12.0, 10.8, 0.03 if not snug else 0.0075, plush, dark, 26, 0.0, 0.009 if not snug else 0.002, profile=((0, 0.92), (0.3, 1), (1, 0.98)))
        t.stamp(t.arms[side], 180, 8.0, circle(12, 0.044, 2.3), 0.007 if not snug else 0.002, dark, dome=0.004 if not snug else 0.001, bevel=0.12)
    return t


def sailor(snug=False):
    navy, deep, white, red, gold = 'outfitNavy', 'outfitNavyDeep', 'white', 'outfitRibbon', 'outfitGold'
    blouse = lambda a, y: 0.0185 + 0.0135 * math.exp(-((y - 0.915) / 0.07) ** 2)
    puffy = curve((0, 0.01), (3, 0.017), (6, 0.022), (8, 0.022), (9, 0.03), (9.8, 0.04), (10.4, 0.042), (11, 0.026), (11.7, 0.014))
    t = basic(snug, [0.91, 0.945, 0.985, 1.04, 1.1, 1.16, 1.362], blouse, [0, 1, 2, 3, 4.5, 6, 7.5, 9, 9.8, 10.4, 10.8], lambda a, r: puffy(r))
    flat_ = 0.62 if snug else 1.0
    inner = table((0, 1.168), (11, 1.352), (30, 1.358), (180, 1.358))
    outer = table((0, 1.118), (10, 1.182), (24, 1.247), (38, 1.292), (52, 1.308), (90, 1.312), (118, 1.298), (127, 1.252), (131, 1.172), (180, 1.166))
    if snug: outer = table((0, 1.118), (10, 1.182), (24, 1.247), (33, 1.285), (41, 1.344), (90, 1.349), (150, 1.344), (153, 1.27), (156, 1.18), (180, 1.166))
    us = [0, 5, 10, 17, 24, 31, 38, 46, 56, 70, 90, 106, 118, 123, 127, 131, 143, 160, 180]
    if snug: us = [0, 5, 10, 17, 24, 29, 33, 41, 56, 70, 90, 112, 132, 146, 150, 153, 156, 168, 180]
    us = us + [360 - u for u in us[-2:0:-1]]
    mantle(t, t.T, us, inner, outer, [0, 0.35, 0.7, 0.78, 0.88, 1.0] if not snug else [0, 0.25, 0.5, 0.7, 0.78, 0.88, 1.0], lambda u, m: 0.0085 if snug else 0.014 + 0.002 * m + 0.012 * bell(around(u), 92, 26) * m, lambda u, m: white if 0.7 < m < 0.78 else navy, -0.002)
    t.panel(t.T, lambda y: -max(1.0, (y - 1.15) * 62), lambda y: max(1.0, (y - 1.15) * 62), 1.16, 1.335, 4, 3, 0.0035 * flat_, deep, puff=0.001, sink=-0.002)
    stack(t, [(1.345, 0.176, 0.136, -0.006, 2.3), (1.372, 0.168, 0.128, -0.006, 2.3), (1.382, 0.166, 0.126, -0.006, 2.3), (1.378, 0.15, 0.11, -0.006, 2.3), (1.36, 0.146, 0.108, -0.006, 2.3)], lambda i, k: white if i == 1 else deep, 24, lambda p, i: blend('Torso', 'Head', 0.12))
    t.stamp(t.T, 0, 1.292, circle(8, 0.013), 0.009 * flat_, gold, dome=0.003 * flat_)
    if snug:
        flat_bow(t, 0, 1.13, 0.07, red, 'star', 0.006, 0.004)
        snug_hem(t)
    else:
        c, n, w = t.T(0, 1.128, 0.03)
        t.bow(c, rx(-4), 0.112, red, w, None, 0.22, 0.42, 0.17, None, torso_skin((0, 1.05, 0.16)), 0.42, 8)
        rim(t, t.T, 0.862, 0.915, t.lift_t, lambda u, k: white if 0.3 < k < 0.5 else navy, dark, 24, 0.003, profile=((0, 0.95), (0.3, 1), (0.5, 1), (1, 1)))
    t.stamp(t.T, 40, 1.15, box(0.03, 0.028), 0.006 * flat_, navy, bevel=0.1)
    t.stamp(t.T, 40, 1.15, star(5, 0.019, 0.45), 0.009 * flat_, gold, dome=0.002 * flat_, sink=0.002)
    for side in (-1, 1): rim(t, t.arms[side], 12.0, 10.7, 0.019 if not snug else 0.0072, lambda u, k: white if 0.3 < k < 0.52 else navy, dark, 18, 0.003 if not snug else 0.001, profile=((0, 0.95), (0.3, 1), (0.52, 1), (1, 1)))
    return t


def ninja(snug=False):
    soft, light, red, wine, steel, iron = 'outfitInkSoft', 'outfitInkLight', 'outfitCrimson', 'outfitCrimsonDeep', 'outfitSteel', 'outfitSteelDeep'
    sleeve_lift = curve((0, 0.01), (3, 0.014), (6, 0.022), (7, 0.03), (8, 0.026), (9, 0.0095), (11.7, 0.008))
    t = basic(snug, [0.86, 0.9, 0.95, 1.0, 1.08, 1.16, 1.362], 0.019, [0, 1, 2, 3, 4.5, 6, 7, 8, 9, 11.7], lambda a, r: sleeve_lift(r), top_ring=snug)
    open_ = curve((1.16, 2), (1.22, 8), (1.305, 20), (1.352, 38), (1.36, 50))
    flat_ = 0.45 if snug else 1.0
    t.panel(t.T, lambda y: -open_(y), open_, 1.165, 1.352, 2, 4, 0.006 * flat_, wine, sink=-0.002)
    for way, high in ((-1, 0.012 * flat_), (1, 0.017 * flat_)): t.strap(t.T, [(way * 180, 1.349), (way * 128, 1.35), (way * 86, 1.35), (way * 50, 1.347), (way * 24, 1.305), (way * 9, 1.22), (-way * 8, 1.125), (-way * 34, 0.965)], 0.02, high, light, 11, sink=-0.002)
    neck = lambda p, i: blend('Torso', 'Head', 0.1)
    if snug:
        torus(t, 1.37, 0.164, 0.124, -0.002, 0.0165, red, 20, 6, neck, None, 2.2, lambda a: -0.014 * max(0, math.cos(math.radians(a))) ** 2 + 0.004 * math.sin(math.radians(a * 3)))
        snug_hem(t)
        for side in (-1, 1): rim(t, t.arms[side], 12.0, 10.9, 0.006, trim, dark, 16, 0.001)
        return t
    rim(t, t.T, 0.852, 0.88, t.lift_t, trim, dark, 24, profile=((0, 0.95), (1, 1)))
    rim(t, t.T, 0.904, 0.988, 0.031, red, red, 20, 0.0, profile=((0, 0.95), (0.3, 1.05), (0.75, 1.05), (1, 0.62)))
    t.band(t.bare(t.T), 0.935, 0.956, 0.038, wine, 20, profile=wedge)
    s = skirt_field((0.264, 0.196), (0.288, 0.226), 0.93, 0.7, 2.5, 1.0, (0.006, 0.0), skin=cling)
    for u0, u1, low in ((-46, 40, 0.69), (134, 226, 0.67)): hang(t, s, 0.93, low, lambda u, b: red if b > 0.86 else soft, 7, 4, wine, 0.008, u0=u0, u1=u1, heights=lambda u, lo=low: [0.93, 0.85, 0.77, lo + 0.03, lo])
    c, m, w = frame_at(t.bare(t.T), 52, 0.945, 0.04)
    t.blob(c, (0.03, 0.03, 0.022), red, w, m, 2.4, 2.4, 4, 7)
    n = m[:, 2]
    tail(t, [c, c + n * 0.022 + (0.01, -0.08, 0), c + n * 0.03 + (0.022, -0.17, 0.01), c + n * 0.045 + (0.04, -0.27, -0.005)], n, [0.02, 0.03, 0.034, 0.03], red, cling, 0.007, wine, 4)
    tail(t, [c, c + n * 0.03 + (-0.02, -0.06, 0.01), c + n * 0.042 + (-0.034, -0.14, 0.018), c + n * 0.05 + (-0.04, -0.2, 0.03)], n, [0.02, 0.028, 0.03, 0.026], red, cling, 0.007, wine, 4)
    t.strap(t.T, [(-150, 1.2), (-128, 1.31), (-90, 1.352), (-50, 1.33), (-24, 1.235), (6, 1.12), (46, 0.965)], 0.021, 0.017, 'leatherDark', 9)
    for u, y in ((-31, 1.262), (-16, 1.205), (-1, 1.148)):
        p, m, w = frame_at(t.T, u, y, 0.03)
        along = unit(-m[:, 1] * 0.9 + m[:, 0] * 0.35)
        turn = np.stack((np.cross(along, m[:, 2]), along, m[:, 2]), 1)
        t.blob(p - along * 0.012, (0.0085, 0.026, 0.0085), light, w, turn, 2, 3, 3, 4)
        t.spike(p + along * 0.012, along, turn[:, 0], 0.052, 0.0145, 0.0065, steel, w, 0, 1, 4)
    torus(t, 1.352, 0.193, 0.15, 0.0, 0.032, red, 18, 4, neck, None, 2.2, lambda a: -0.03 * max(0, math.cos(math.radians(a))) ** 2 + 0.006 * math.sin(math.radians(a * 3)))
    torus(t, 1.383, 0.183, 0.142, 0.002, 0.026, red, 16, 4, neck, None, 2.2, lambda a: -0.016 * max(0, math.cos(math.radians(a))) ** 2 + 0.007 * math.sin(math.radians(a * 2 + 60)))
    nape = np.array((-0.1, 1.36, -0.16))
    t.blob(nape + (0, 0, -0.012), (0.036, 0.034, 0.03), red, 'Torso', None, 2.3, 2.3, 4, 7)
    tail(t, [nape + (0.01, 0, -0.015), nape + (-0.07, 0.005, -0.075), nape + (-0.16, -0.02, -0.12), nape + (-0.25, -0.03, -0.185), nape + (-0.35, -0.075, -0.225)], (0.55, 0.25, -0.8), [0.022, 0.045, 0.06, 0.068, 0.062], red, 'Torso', 0.009, wine, 5)
    tail(t, [nape + (0.012, -0.012, -0.02), nape + (-0.008, -0.09, -0.06), nape + (-0.035, -0.19, -0.07), nape + (-0.06, -0.28, -0.1), nape + (-0.1, -0.37, -0.115)], (-0.25, 0.2, -1.0), [0.024, 0.042, 0.053, 0.06, 0.054], red, 'Torso', 0.009, wine, 5)
    for k, (r0, r1, lift) in enumerate(((5.2, 2.9, 0.012), (3.8, 0.9, 0.022))):
        t.panel(t.arms[-1], lambda r: 38, lambda r: 142, r0, r1, 5, 2, lambda s_, k_: lift - 0.006 * k_, iron if k == 0 else steel, puff=0.006)
        for u in (90,): t.stamp(t.arms[-1], u, r0 - 0.35, circle(5, 0.008), lift + 0.006, red, dome=0.003, sink=lift, wall=True)
    for side in (-1, 1):
        arm = t.arms[side]
        t.panel(arm, lambda r: 34, lambda r: 146, 11.3, 8.75, 5, 3, 0.014, iron, puff=0.006)
        t.panel(arm, lambda r: 82, lambda r: 98, 11.1, 8.95, 1, 2, 0.026, steel)
        for r in (9.1, 10.9): t.band(arm, r + 0.24, r - 0.24, 0.022, red, 10, profile=wedge)
        rim(t, arm, 12.0, 11.2, 0.011, trim, dark, 14, 0.001)
    return t


def shadow(snug=False):
    light, red, wine, steel, ink = 'outfitInkLight', 'outfitCrimson', 'outfitCrimsonDeep', 'outfitSteel', 'outfitInk'
    sleeve_lift = curve((0, 0.01), (3, 0.013), (6, 0.013), (8, 0.012), (9.5, 0.013), (11.7, 0.012))
    t = basic(snug, [0.81, 0.86, 0.92, 0.98, 1.04, 1.1, 1.16, 1.362], lambda a, y: 0.0185 - 0.003 * float(smooth(0.95, 1.05, y)), arm_full, lambda a, r: sleeve_lift(r))
    flat_ = 0.5 if snug else 1.0
    stack(t, [(1.342, 0.172, 0.132, -0.006, 2.3), (1.366, 0.17, 0.13, -0.006, 2.3), (1.398, 0.164, 0.124, -0.004, 2.3), (1.408, 0.162, 0.122, -0.004, 2.3), (1.402, 0.148, 0.108, -0.004, 2.3), (1.37, 0.144, 0.106, -0.006, 2.3)], lambda i, k: ink if i > 2 else dark, 24, lambda p, i: blend('Torso', 'Head', (0.05, 0.12, 0.3, 0.34, 0.34, 0.15)[i]))
    t.panel(t.T, lambda y: -11, lambda y: 11, 1.0, 1.335, 2, 5, 0.0045 * flat_, ink, sink=-0.002)
    for way in (-1, 1):
        t.strap(t.T, [(way * 11, 0.995), (way * 11, 1.1), (way * 11, 1.2), (way * 11.5, 1.338)], 0.0075, 0.0085 * flat_, light, 6, sink=-0.002)
        t.strap(t.T, [(way * 72, 0.97), (way * 50, 1.05), (way * 40, 1.16), (way * 42, 1.3)], 0.0055, 0.0045 * flat_, dark, 7, sink=-0.002)
    spots = [1.02 + 0.05 * k for k in range(7)]
    for low, high in zip(spots, spots[1:]):
        for way in (-1, 1): t.strap(t.T, [(-way * 10.5, low), (0, (low + high) / 2 - 0.002), (way * 10.5, high)], 0.0042, (0.0105 if way > 0 else 0.0088) * flat_, red, 3, sink=0.002, round_=0.6)
    if not snug:
        c, m, w = frame_at(t.T, 0, 1.015, 0.011)
        for x in (-1, 1): t.tube([c, c + (x * 0.016, -0.03, 0.004), c + (x * 0.022, -0.066, 0.001)], [0.0038, 0.0038, 0.0055], red, w, 4)
        low = lambda u: 0.802 - 0.045 * math.exp(-(around(u) / 26) ** 2) - 0.03 * math.exp(-(around(u - 180) / 40) ** 2)
        s = lambda u: low(u) + 0.028
        rows = [[t.T(u, y, 0.0) for y in (mix(low(u), 0.82, k) for k in (0, 1))] for u in range(0, 360, 15)]
        ids = [[t.add(p, w_) for p, _, w_ in row] for row in rows]
        for i in range(24):
            j = (i + 1) % 24
            for k in range(1): t.quad(ids[i][k], ids[j][k], ids[j][k + 1], ids[i][k + 1], main, rows[i][k][1])
        rim(t, t.T, low, s, lambda u, y: 0.0185, dark, dark, 24)
        for u in (-34, 34): t.stamp(t.T, u, 0.88, box(0.03, 0.022, 5, 10), 0.005, dark, bevel=0.1)
    else: snug_hem(t)
    chain = [t.T(u, 1.31 - 0.05 * (1 - (abs(u) / 34) ** 1.5), 0.012 * flat_)[0] for u in (-34, -22, -11, 0, 11, 22, 34)]
    t.tube(chain, 0.0042 if not snug else 0.003, steel, torso_skin((0, 1.29, 0.12)), 4)
    p, m, w = frame_at(t.T, 0, 1.244, 0.016 * flat_)
    t.blob(p, (0.017, 0.024, 0.011 * flat_), red, w, m, 2.6, 2.0, 4, 6)
    for side in (-1, 1):
        arm = t.arms[side]
        rim(t, arm, 12.1, 9.6, 0.012 if not snug else 0.0055, dark, dark, 16, 0.003 if not snug else 0.001)
        if snug: continue
        for r in (9.95, 10.8):
            t.band(t.bare(arm), r + 0.17, r - 0.17, 0.0215, ink, 14, profile=wedge)
            clasp(t, t.bare(arm), 100, r, 0.013, 0.013, steel, 0.024)
        t.band(arm, 4.1, 3.6, 0.005, ink, 14, profile=thin)
        clasp(t, arm, 90, 3.85, 0.017, 0.016, steel, 0.0095)
    return t


def leaves(snug=False):
    dice, dry, gold = random.Random(7641), 'outfitLeafDry', 'outfitGold'
    tones = [main] * 6 + [dark] * 5 + [dry] * 2 + [trim]
    t = Traje()
    lift = 0.006 if snug else lambda a, y: 0.0165 if y < 0.95 else 0.011
    trunk(t, [low_snug, 0.95, 1.08, 1.362] if not snug else [low_snug, 0.9, 0.97, 1.04, 1.12, 1.362], lift, dark, [0, 1.5, 3, 4.5, 6, 7, 8, 9, 11.7] if not snug else [0, 1.5, 3, 4.5, 6, 7, 8, 9, 10, 11.7], 0.006 if snug else 0.008, lining=dark)

    def put(surf, u, v, size, raise_=0.3, back=None):
        if snug and (v < 6 if surf in t.arms.values() else 34 < around(u) < 150 and v > 1.06): return
        p, n, w = surf(u, v, 0.0015)
        swing = np.cross(n, (0, 1, 0)) * dice.uniform(-0.55, 0.55)
        long = size * dice.uniform(0.88, 1.18)
        if snug: return leaf_wrapped(t, surf, u, v, np.array((0, -1.0, 0)) + swing, long * 0.8, long * 0.32, dice.choice(tones))
        leaf_flat(t, p, n, np.array((0, -1.0, 0)) + swing, long, long * dice.uniform(0.32, 0.42), dice.choice(tones), w, raise_ + dice.uniform(-0.06, 0.1), 0.3, dice.uniform(0.02, 0.1), back)

    for k, y in enumerate(np.linspace(0.875, 1.32, 8)):
        for j in range(16): put(t.T, 360 * (j + 0.5 * (k % 2)) / 16 + dice.uniform(-6, 6), y + dice.uniform(-0.01, 0.01), 0.13, back=dark if k == 0 and not snug else None)
    for side in (-1, 1):
        for k, r in enumerate(np.linspace(1.3, 10.9, 8)):
            for j in range(8): put(t.arms[side], 360 * (j + 0.5 * (k % 2)) / 8 + dice.uniform(-9, 9), r + dice.uniform(-0.2, 0.2), 0.118 if r < 9 else 0.095, 0.32, dark if k == 7 and not snug else None)
        rim(t, t.arms[side], 12.0, 11.35, 0.0055 if snug else 0.016, 'cord', dark, 14, 0.001, 0.003)
    rim(t, t.T, low_snug, 0.862, t.lift_t, trim, dark, 24, 0.001)
    rows = ((15, 0.18, 1.352, 0.165), (13, 0.148, 1.374, 0.135)) if not snug else ((13, 0.134, 1.37, 0.042),)
    for row, (count, reach, y, size) in enumerate(rows):
        for j in range(count):
            a = 360 * (j + 0.5 * row) / count + dice.uniform(-5, 5)
            out = np.array((math.sin(math.radians(a)), 0, math.cos(math.radians(a))))
            p = np.array((0, y, -0.005)) + out * (reach * (1.0 if abs(out[0]) > 0.6 else 0.8))
            down = 0.45 if abs(out[0]) > 0.7 else 0.95
            skin = blend(torso_skin((p[0], 1.3, p[2])), 'Shoulder' + tag(p[0]), 0.35 * abs(out[0]) ** 2)
            leaf_flat(t, p, unit((0, 1, 0) + out * 0.5), out + (0, -down, 0), size * dice.uniform(0.9, 1.15), size * 0.36, dice.choice([main, main, dark, dry] if row else [main, dark, dark, dry]), skin, 0.12 if not snug else 0.02, 0.3 if not snug else 0.1, 0.12, dark if not snug and row == 0 else None)
    if snug: return t
    t.band(t.bare(t.T), 0.95, 0.992, 0.062, 'cord', 24, profile=wedge)
    p, m, w = frame_at(t.bare(t.T), 0, 0.972, 0.063)
    t.blob(p, (0.024, 0.02, 0.016), 'cord', w, m, 2.2, 2.2, 4, 8)
    for x in (-1, 1): t.tube([p, p + (x * 0.02, -0.05, 0.012), p + (x * 0.03, -0.11, 0.008)], [0.0075, 0.0075, 0.01], 'cord', cling(p + (0, -0.06, 0)), 5)
    for u, y, r in ((-28, 1.22, 0.026), (24, 1.08, 0.022), (152, 1.2, 0.026), (205, 1.08, 0.022)):
        q, m, w = frame_at(t.T, u, y, 0.042)
        t.fan([t.add(q + m @ np.array((x, z, 0.0)), w) for x, z in flower(5, r, 0.5)], t.add(q + m[:, 2] * 0.002, w), 'white', m[:, 2])
        t.blob(q + m[:, 2] * 0.004, (r * 0.33, r * 0.33, 0.007), gold, w, m, 2, 2, 3, 6)
    home, turn, c = blend('Torso', 'ShoulderR', 0.6), rz(-14), np.array((0.302, 1.352, 0.0))
    for y, r, tube_, tone_ in ((0.0, 0.05, 0.02, dry), (0.018, 0.057, 0.017, 'outfitBurlap')): t.tube([c + turn @ np.array((math.cos(a) * r, y + 0.004 * math.sin(a * 3), math.sin(a) * r)) for a in np.linspace(0, math.tau, 9)[:-1]], tube_, tone_, home, 3, (0, 1, 0), 1.0, False, True)
    t.blob(c + turn @ np.array((0, 0.034, -0.004)), (0.037, 0.034, 0.045), gold, home, turn, 2, 2, 4, 8)
    t.blob(c + turn @ np.array((0, 0.074, 0.02)), (0.028, 0.027, 0.028), gold, home, turn, 2, 2, 4, 8)
    t.spike(c + turn @ np.array((0, 0.07, 0.044)), (0, 0, 1), (0, 1, 0), 0.02, 0.008, 0.01, 'outfitCoral', home, 0, 1, 5)
    for x in (-1, 1):
        t.blob(c + turn @ np.array((x * 0.0185, 0.081, 0.038)), (0.0055, 0.0065, 0.0055), 'black', home, turn, 2, 2, 3, 5)
        t.leaf(c + turn @ np.array((x * 0.032, 0.046, 0.012)), (x, 0.3, 0), (0, -0.1, -1), 0.058, 0.018, 'outfitGoldDeep', home, 0.1, 0.2)
    moss = blend('Torso', 'ShoulderL', 0.6)
    for x, y, z, r in ((-0.292, 1.34, 0.03, 0.036), (-0.33, 1.325, -0.018, 0.026)):
        base, up = np.array((x, y, z)), unit((-0.25, 1, 0.1 if z > 0 else -0.2))
        axis = look(up, (0, 0, 1))
        t.tube([base - up * 0.012, base + up * r * 1.1], [r * 0.34, r * 0.28], 'outfitCream', moss, 5)
        t.spike(base + up * r * 0.95, up, (0, 0, 1), r * 0.85, r, r, 'outfitRibbon', moss, 0, 3, 8, 0.6)
        for a in ((0.4, 2.2, 4.3) if r > 0.03 else ()): t.blob(base + up * r * 1.42 + (axis[:, 0] * math.cos(a) + axis[:, 1] * math.sin(a)) * r * 0.62, (r * 0.17,) * 3, 'white', moss, None, 2, 2, 3, 4)
    return t


def mail(snug=False):
    gold, light, royal, deep = 'outfitGold', 'outfitSteelLight', 'outfitRoyal', 'outfitRoyalDeep'
    t = Traje()
    rows = np.linspace(0.862, 1.215, 11).round(4).tolist() + [1.25, 1.282, 1.31, 1.362]
    rows = [y for y in rows if y not in (1.25, 1.31)]
    lift = tight if snug else lambda a, y: 0.0195 - 0.005 * float(smooth(0.98, 1.1, y))
    sleeve_lift = 0.0058 if snug else (lambda a, r: float(np.interp(r, [0, 3, 8, 11.7], [0.01, 0.012, 0.012, 0.011])))
    t.crease = 60
    trunk(t, rows, lift, main, [0, 1, 2, 3, 4, 5, 6, 6.8, 7.6, 8.4, 9.2, 10, 10.8, 11.7], sleeve_lift, lining=dark, line_shoulder=5)
    fresh, seen = [], {}
    for k, (a, b, c, s) in enumerate(t.faces):
        info = [t.info.get(i) for i in (a, b, c)]
        if s != main or not all(info): fresh.append((a, b, c, s)); continue
        q = np.mean([t.points[i] for i in (a, b, c)], 0)
        low = max if info[0][0] == 'a' and all(i[0] == 'a' for i in info) else min
        edge = low(i[3] if info[0][0] == info[1][0] == info[2][0] else -i[3] if i[0] == 'a' else 0 for i in info)
        fresh.append((a, b, c, main if sum(abs((i[3] if info[0][0] == info[1][0] == info[2][0] else -i[3] if i[0] == 'a' else 0) - edge) < 1e-6 for i in info) == 2 else trim))
    t.faces = fresh
    if not snug:
        for k in range(20):
            u = 360 * (k + 0.5) / 20
            p = [t.T(u - 9, 0.868, 0.001), t.T(u + 9, 0.868, 0.001), t.T(u, 0.812, 0.004), t.T(u, 0.812, -0.004)]
            ids = [t.add(q[0], q[2]) for q in p]
            t.tri(ids[0], ids[1], ids[2], trim if k % 2 else main, p[0][1])
            t.tri(ids[0], ids[1], ids[3], dark, -p[0][1])
        rim(t, t.T, 0.858, 0.882, t.lift_t, gold, dark, 24, 0.003)
        t.band(t.bare(t.T), 0.925, 0.968, 0.0275, 'leatherDark', 24, profile=thin)
        buckle(t, t.bare(t.T), 0, 0.947, 0.032, 0.029, gold, 0.034, 'leatherDark')
        for u in (-52, -30, 30, 52, 100, 140, 180, 220, 260): t.stamp(t.bare(t.T), u, 0.947, circle(6, 0.0085), 0.031, gold, dome=0.003, sink=0.024)
        t.strap(t.bare(t.T), [(9, 0.946), (16, 0.944), (21, 0.92), (23, 0.86)], 0.0125, 0.031, 'leatherDark', 7, sink=0.02)
    else: snug_hem(t)
    flat_ = 0.5 if snug else 1.0
    us = list(range(0, 360, 15))
    inner, outer = (lambda u: 1.357), table((0, 1.215), (14, 1.262), (30, 1.292), (60, 1.312), (90, 1.318), (130, 1.3), (180, 1.262))
    if snug: outer = table((0, 1.215), (14, 1.262), (30, 1.306), (45, 1.344), (90, 1.349), (142, 1.344), (156, 1.29), (180, 1.262))
    mantle(t, t.T, us, inner, outer, [0, 0.25, 0.5, 0.8, 1.0] if snug else [0, 0.45, 0.8, 1.0], lambda u, m: 0.0095 if snug else 0.012 - 0.001 * m + 0.008 * bell(around(u), 90, 30) * m, lambda u, m: gold if m > 0.8 else royal, -0.002)
    stack(t, [(1.345, 0.182, 0.142, -0.006, 2.3), (1.362, 0.176, 0.136, -0.006, 2.3), (1.384, 0.172, 0.132, -0.006, 2.3), (1.393, 0.17, 0.13, -0.006, 2.3), (1.388, 0.152, 0.112, -0.006, 2.3), (1.366, 0.147, 0.108, -0.006, 2.3)], lambda i, k: gold if i == 2 else deep if i > 2 else royal, 24, lambda p, i: blend('Torso', 'Head', 0.12))
    for u in (-110, -80, 80, 110, 150, 210): t.stamp(t.T, u, float(outer(u)) + 0.022, circle(6, 0.007), 0.018 if not snug else 0.0115, gold, dome=0.002, sink=0.004)
    t.stamp(t.T, 0, 1.268, star(4, 0.02, 0.45), 0.017 if not snug else 0.0125, gold, dome=0.003 * flat_, sink=0.002)
    for side in (-1, 1): rim(t, t.arms[side], 12.0, 10.9, 0.011 if not snug else 0.0055, lambda u, k: gold if k > 0.8 else 'leatherDark', dark, 16, 0.003 if not snug else 0.001, profile=((0, 0.95), (0.1, 1), (0.8, 1), (1, 1)))
    return t


def second_skin(snug=False):
    orange, steel, iron, royal, ink = 'outfitCoral', 'outfitSteel', 'outfitSteelDeep', 'outfitRoyal', 'outfitInkSoft'
    rows = [0.84, 0.9, 0.96, 1.03, 1.1, 1.16, 1.362]
    side_panel = lambda a, y: dark if 70 < around(a) < 110 and y < 1.215 else main
    t = Traje()
    base = tight if snug else lambda a, y: 0.017 - 0.007 * float(smooth(0.95, 1.05, y))
    trunk(t, rows, base, side_panel, arm_tight, 0.0058 if snug else 0.0085, lambda a, r: dark if (r > 4.5 and 45 < a < 135) or 6.9 < r < 8.1 else main, lining=dark)
    high = 0.0035 if snug else 0.0065
    for way in (-1, 1):
        t.strap(t.T, [(way * 24, 0.87), (way * 26, 0.96), (way * 40, 1.04), (way * 36, 1.12), (way * 20, 1.17), (way * 17, 1.25), (way * 34, 1.33)], 0.0085, high, orange, 12, sink=-0.002, round_=0.55)
        t.strap(t.T, [(way * 40, 0.87), (way * 44, 0.95), (way * 58, 1.03), (way * 56, 1.14), (way * 38, 1.21), (way * 36, 1.28), (way * 46, 1.34)], 0.0055, high * 0.8, trim, 11, sink=-0.002, round_=0.55)
        t.strap(t.T, [(180 - way * 14, 0.87), (180 - way * 16, 1.0), (180 - way * 34, 1.12), (180 - way * 30, 1.24), (180 - way * 14, 1.34)], 0.0085, high, orange, 11, sink=-0.002, round_=0.55)
        arm = t.arms[way]
        t.strap(arm, [(20, 2.4), (28, 5), (20, 8), (26, 10.4)], 0.0065, high * 0.8, orange, 9, sink=-0.002, round_=0.55)
        for r in (4.0, 9.1): t.band(arm, r + 0.2, r - 0.2, high, trim, 14, profile=wedge)
        rim(t, arm, 12.0, 11.0, 0.0085 if not snug else 0.0055, lambda u, k: orange if k > 0.7 else iron, dark, 16, 0.003 if not snug else 0.001, profile=((0, 0.95), (0.1, 1), (0.7, 1), (1, 1)))
    t.stamp(t.T, 0, 1.245, circle(12, 0.034), high + 0.001, iron, bevel=0.1, sink=-0.002)
    t.stamp(t.T, 0, 1.245, circle(12, 0.024), high + 0.003, 'glass', dome=0.002, bevel=0.1, sink=0.002)
    t.stamp(t.T, 0, 1.245, star(4, 0.013, 0.4), high + 0.005, 'white', dome=0.001, sink=0.004)
    t.stamp(t.T, 0, 1.12, box(0.036, 0.013, 6, 10), high, iron, bevel=0.1, sink=-0.002)
    for k, tone_ in enumerate((orange, 'outfitGold', royal)): t.stamp(t.T, (k - 1) * 5.2, 1.12, circle(6, 0.0062), high + 0.003, tone_, dome=0.001, sink=0.002)
    t.stamp(t.T, 180, 1.2, box(0.05, 0.032, 5, 12), high, trim, bevel=0.1, sink=-0.002)
    for y in (1.188, 1.212): t.stamp(t.T, 180, y, box(0.036, 0.0045, 5, 8), high + 0.002, orange, sink=0.002)
    neck = lambda p, i: blend('Torso', 'Head', 0.08)
    torus(t, 1.362, 0.176, 0.136, -0.006, 0.0165 if not snug else 0.012, iron, 24, 6, neck, None, 2.3)
    torus(t, 1.383, 0.168, 0.128, -0.006, 0.0125 if not snug else 0.01, orange, 24, 5, neck, None, 2.3)
    rim(t, t.T, 0.836, 0.868, t.lift_t, lambda u, k: orange if k > 0.7 else iron, dark, 24, 0.003 if not snug else 0.0008, profile=((0, 0.95), (0.1, 1), (0.7, 1), (1, 1)))
    return t


tops = {1: (dinosaur, (116, 196, 128), 0.022), 2: (bear, (186, 122, 70), 0.03), 3: (sailor, (236, 238, 242), 0.022), 4: (ninja, (44, 47, 66), 0.02), 5: (shadow, (62, 66, 90), 0.014), 6: (leaves, (112, 146, 60), 0.01), 7: (mail, (142, 152, 172), 0.012), 8: (second_skin, (214, 220, 230), 0.01)}
