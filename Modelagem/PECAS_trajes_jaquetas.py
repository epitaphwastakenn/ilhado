from PECAS_trajes_kit import *
from TRAJE_militar import shell

main, trim, dark = tint_names['jacket']


def coat_cling(p): return cling(p, 0.09, 0.1)


def shoulders(a, y): return 0.008 * float(smooth(1.19, 1.25, y)) * float(bell(around(a), 128, 16) + bell(around(a), 50, 10))


def edge_strap(t, surf, way, line, half, lift, slot, steps): t.strap(surf, [(way * u, y) for u, y in line], half, lift, slot, steps, sink=-0.012)


def lined_sleeve(t, side, r0, r1, lift, slot, inside):
    arm = t.bare(t.arms[side])
    us = [360 * k / 16 for k in range(16)]
    rows = []
    for r, gap in ((r1, 0.0), (r1, 0.006), (mix(r1, r0, 0.5), 0.008), (r0, 0.012)):
        rows.append([t.add(arm(u, r, max(0.003, lift(u, r) - gap))[0], arm(u, r)[2]) for u in us])
    rows.append([t.add(arm(u, r0 - 0.35, 0.003)[0], arm(u, r0)[2]) for u in us])
    for i, (a, b) in enumerate(zip(rows, rows[1:])):
        for k in range(16):
            m = (k + 1) % 16
            mid = (t.points[a[k]] + t.points[a[m]] + t.points[b[k]] + t.points[b[m]]) / 4
            hub = np.mean([t.points[j] for j in a + b], 0)
            t.quad(a[k], a[m], b[m], b[k], slot if i == 0 else inside, hub - mid if i else (0, -1.0, 0))


def kimono(hanging=False):
    t = Traje()
    rose, pale, cream, gold, brown, coral = 'outfitRose', 'outfitRosePale', 'outfitCream', 'outfitGold', 'outfitGoldDeep', 'outfitCoral'

    def sleeve_lift(a, r):
        k = float(smooth(3.5, 11, r))
        back = max(0.0, -math.sin(math.radians(a)) if hanging else -math.cos(math.radians(a)))
        return 0.0175 + k * (0.012 + 0.165 * back ** 1.3)

    v_line = curve((1.14, 0), (1.165, 1.5), (1.215, 8), (1.282, 17), (1.338, 31), (1.362, 42))
    trunk(t, [0.9, 1.0, 1.1, 1.165, 1.25, 1.362], lambda a, y: 0.018 + shoulders(a, y), main, [0, 1, 2, 3, 4.5, 6, 7.5, 9, 10, 11.2], sleeve_lift, opening=v_line, lining=pale, top_ring=False)
    for way, high, last in ((-1, 0.0245, 27), (1, 0.0295, 24)):
        path = [(way * 180, 1.352), (way * 128, 1.352), (way * 86, 1.351), (way * 50, 1.348), (way * 25, 1.305), (way * 9.5, 1.22), (-way * 8, 1.13), (-way * last, 1.1)]
        t.strap(t.bare(t.T), path, 0.02, high, pale, 12, sink=0.004)
        t.strap(t.bare(t.T), [(u + way * (1.5 if abs(u) > 60 else 3.4), y + (0.012 if abs(u) > 60 else 0.004)) for u, y in path[:-1]], 0.0085, high + 0.002, rose, 10, sink=0.01, round_=0.6)
    s = skirt_field((0.248, 0.182), (0.272, 0.206), 0.93, 0.795, 2.5, 1.0, (0.008, 0.002), skin=coat_cling)
    hang(t, s, 0.93, 0.795, lambda u, b: rose if b > 0.6 else main, 20, 2, pale, 0.008, u0=3, u1=357, heights=lambda u: [0.93, 0.825, 0.795])
    for y0, y1, lift, slot in ((0.93, 1.1, 0.032, gold), (1.088, 1.118, 0.035, rose), (0.917, 0.942, 0.036, brown)): t.band(t.bare(t.T), y0, y1, lift, slot, 24, profile=((0, 1), (0.5, 1), (1, 1)) if slot == gold else wedge)
    t.band(t.bare(t.T), 1.002, 1.024, 0.037, coral, 24, profile=wedge)
    p, m, w = frame_at(t.bare(t.T), 0, 1.013, 0.038)
    t.blob(p, (0.02, 0.016, 0.012), coral, w, m, 2.4, 2.4, 3, 6)
    for x in (-1, 1): t.tube([p + (x * 0.006, 0, 0), p + (x * 0.02, -0.04, 0.004), p + (x * 0.024, -0.085, 0.006)], [0.0055, 0.0055, 0.009], coral, torso_skin((0, 0.98, 0.1)), 4)
    back = np.array((0, 1.035, -0.212))
    t.bow(back + (0, 0.03, -0.012), ry(180), 0.19, gold, torso_skin((0, 1.05, -0.15)), rose, 0.14, 0.34, 0.24, brown, torso_skin((0, 0.96, -0.15)), 0.38, 6)
    t.bow(back + (0, 0.075, 0.0), ry(180), 0.14, rose, torso_skin((0, 1.05, -0.15)), rose, -0.1, 0.3, 0.0, None, None, 0.4, 6)
    for k, (u, y, r, petal) in enumerate(((-38, 1.255, 0.036, rose), (-34, 1.165, 0.022, pale), (36, 1.2, 0.03, pale), (146, 1.27, 0.034, pale), (205, 1.22, 0.04, rose), (224, 1.29, 0.024, pale))): blossom(t, t.T, u, y, r, petal, gold, k * 37 % 72, 0.005)
    for k, (u, r, petal) in enumerate(((-34, 0.03, pale), (42, 0.034, rose), (96, 0.026, pale), (264, 0.028, rose))): blossom(t, s, u, 0.868, r, petal, gold, k * 25, 0.0095)
    for side in (-1, 1):
        arm = t.arms[side]
        t.band(arm, 11.22, 10.45, 0.0035, rose, 16, profile=((0, 0.0), (0.04, 1), (1, 1)))
        lined_sleeve(t, side, 8.6, 11.22, lambda u, r: sleeve_lift(u, r) + 0.0032, rose, pale)
        for k, (u, r, q, petal) in enumerate(((95, 9.3, 0.04, rose), (128, 7.7, 0.028, pale), (62, 8.0, 0.022, pale), (100, 5.0, 0.03, pale if side > 0 else rose))): blossom(t, arm, u, r, q, petal, gold, k * 31, 0.004)
    return t


def overcoat():
    t = Traje()
    red, wine, steel, ink, light = 'outfitCrimson', 'outfitCrimsonDeep', 'outfitSteel', 'outfitInk', 'outfitInkLight'
    gap = curve((0.9, 17), (1.1, 17), (1.215, 21), (1.282, 27), (1.338, 36), (1.362, 42))
    trunk(t, [0.95, 1.04, 1.13, 1.362], lambda a, y: 0.022 + shoulders(a, y), main, [0, 1, 2, 3, 4.5, 6, 7, 8, 9.3, 10.5], lambda a, r: float(np.interp(r, [0, 3, 8, 11.6], [0.018, 0.02, 0.019, 0.022])), opening=gap, lining=red)
    s = skirt_field((0.252, 0.188), (0.345, 0.296), 0.985, 0.2, 2.4, 1.15, (0.008, -0.026), 0.03, 7, skin=coat_cling)
    ragged = lambda u: 0.205 + (0.0 if round((u - 17) * 28 / 326) % 2 else 0.05) + 0.025 * math.sin(u * 0.11)
    hang(t, s, 0.985, 0.2, main, 28, 6, red, 0.009, u0=17, u1=343, heights=lambda u: [0.985, 0.89, 0.77, 0.63, 0.47, 0.33, ragged(u)], edge=main)
    wide, tall = curve((1.335, 0.186), (1.37, 0.206), (1.41, 0.262), (1.45, 0.318)), curve((1.335, 0.148), (1.37, 0.168), (1.41, 0.226), (1.45, 0.282))
    neck = field(lambda u, y: np.array((wide(y) * float(power(math.sin(math.radians(u)), 2.3)), y, -0.006 + tall(y) * float(power(math.cos(math.radians(u)), 2.3)))), lambda p: blend('Torso', 'Head', 0.06 + 0.42 * float(smooth(1.35, 1.45, p[1]))))
    crest = lambda u: 1.418 + 0.016 * abs(math.cos(math.radians(u))) - 0.022 * math.exp(-(around(u) - 44) ** 2 / 300)
    hang(t, neck, 1.335, 1.43, red, 18, 3, main, 0.012, u0=42, u1=318, heights=lambda u: [1.335, 1.37, 1.395, crest(u)], edge=main)
    for way in (-1, 1):
        lapel = curve((1.04, 21), (1.12, 33), (1.215, 50), (1.228, 41), (1.3, 47), (1.345, 47))
        left, right = (lambda y: gap(y) - 1, lapel) if way > 0 else (lambda y: -lapel(y), lambda y: 1 - gap(y))
        t.panel(t.bare(t.T), left, right, 1.04, 1.347, 3, 7, lambda a, b: 0.0285, red, sink=0.012)
        edge_strap(t, t.bare(t.T), way, [(18.5, 0.95), (18.5, 1.0), (18.5, 1.06)], 0.008, 0.028, wine, 3)
        rim(t, t.arms[way], 11.95, 10.4, 0.022, lambda u, k: red if k > 0.82 else trim, dark, 16, 0.006, profile=((0, 1), (0.82, 1.05), (0.84, 1.2), (1, 1.15)))
        for r in (0.8, 1.9, 3.0):
            p, m, w = frame_at(t.arms[way], 90, r, 0.002)
            t.spike(p, m[:, 2], m[:, 1], 0.036, 0.015, 0.015, steel, w, 0, 1, 6)
        t.panel(t.arms[way], lambda r: 62, lambda r: 118, 3.9, 0.4, 3, 3, 0.006, trim)
        t.strap(s, [(way * 20, 0.975), (way * 20, 0.7), (way * 20, 0.45), (way * 20, 0.28)], 0.0075, 0.011, red, 5)
        t.strap(s, [(way * 46, 0.845), (way * 60, 0.852), (way * 74, 0.845)], 0.014, 0.02, trim, 4, sink=0.0)
    t.strap(t.bare(t.T), [(-38, 1.005), (-20, 1.005), (0, 1.005), (20, 1.005), (38, 1.005)], 0.0135, 0.0325, 'leatherDark', 8, sink=0.004)
    buckle(t, t.bare(t.T), 0, 1.005, 0.026, 0.021, steel, 0.0385)
    for u in (-34, 34): t.stamp(t.bare(t.T), u, 1.005, circle(6, 0.0085), 0.038, steel, dome=0.004, sink=0.03)
    t.strap(t.bare(t.T), [(138, 1.0), (160, 1.0), (180, 1.0), (200, 1.0), (222, 1.0)], 0.02, 0.031, trim, 8)
    for u in (146, 214): t.stamp(t.bare(t.T), u, 1.0, circle(7, 0.012), 0.037, steel, dome=0.004, sink=0.026)
    arc = [(180 + 21 * math.cos(math.radians(a)) + 4, 1.195 + 0.075 * math.sin(math.radians(a))) for a in range(55, 306, 25)]
    t.strap(t.T, arc, lambda k: 0.002 + 0.021 * math.sin(k * math.pi), 0.006, steel, 12, sink=-0.003)
    t.stamp(t.T, 188, 1.195, star(4, 0.03, 0.32), 0.006, red, dome=0.004)
    for drop in (0.075, 0.11):
        line = [s(mix(24, 84, i / 7), 0.915 - drop * math.sin(math.pi * i / 7), 0.014)[0] for i in range(8)]
        t.tube(line, 0.0055, steel, [coat_cling(p) for p in line], 4)
    return t


def gala():
    t = Traje()
    white, navy, gold, brown, red, royal = 'white', 'outfitNavy', 'outfitGold', 'outfitGoldDeep', 'outfitRibbon', 'outfitRoyal'
    trunk(t, [0.93, 1.0, 1.08, 1.15, 1.362], lambda a, y: 0.0175 + 0.005 * math.exp(-((y - 1.18) / 0.1) ** 2) + shoulders(a, y), main, [0, 1, 2, 3, 4.5, 6.3, 8, 9.9], lambda a, r: 0.0165 + 0.002 * math.sin(r * 0.8), lining=dark, top_ring=False)
    s = skirt_field((0.246, 0.18), (0.29, 0.228), 0.96, 0.765, 2.5, 1.1, (0.008, 0.0), skin=coat_cling)
    hang(t, s, 0.96, 0.765, lambda u, b: gold if b > 0.6 else main, 20, 2, navy, 0.008, u0=7, u1=353, heights=lambda u: [0.96, 0.782, 0.765])
    front = curve((0.97, 14), (1.05, 16), (1.25, 24), (1.335, 30))
    t.panel(t.T, lambda y: -front(y), front, 0.965, 1.335, 4, 6, 0.0115, navy, puff=0.002)
    for way in (-1, 1):
        t.strap(t.T, [(way * front(y), y) for y in (0.965, 1.05, 1.15, 1.25, 1.335)], 0.007, 0.0145, gold, 6, round_=0.6)
        for y in (1.02, 1.095, 1.17, 1.245):
            if abs(y - float(np.interp(way * front(y) * 0.62, [-34, -6, 26], [1.27, 1.165, 1.06]))) < 0.052: continue
            t.stamp(t.T, way * (front(y) * 0.62), y, circle(7, 0.0145), 0.0175, gold, dome=0.006, bevel=0.15, sink=0.004, rigid=True)
    stack(t, [(1.336, 0.196, 0.15, -0.004, 2.3), (1.362, 0.184, 0.144, -0.006, 2.3), (1.392, 0.18, 0.141, -0.006, 2.3), (1.4, 0.18, 0.141, -0.006, 2.3), (1.399, 0.162, 0.124, -0.006, 2.3), (1.37, 0.15, 0.112, -0.006, 2.3)], lambda i, k: gold if i in (2, 3) else navy, 20, lambda p, i: blend('Torso', 'Head', 0.1))
    for way in (-1, 1): t.blob((way * 0.036, 1.376, 0.136), (0.02, 0.0085, 0.006), gold, blend('Torso', 'Head', 0.1), ry(way * 8), 3, 3, 3, 7)
    sash = [(-156, 1.22), (-126, 1.318), (-92, 1.35), (-58, 1.335), (-34, 1.27), (-6, 1.165), (26, 1.06), (62, 1.01), (100, 1.008), (140, 1.05), (174, 1.128), (204, 1.22)]
    t.strap(t.T, sash, 0.034, 0.0245, lambda i, k: red if k == 1 else gold, 22, round_=0.8, sink=-0.002)
    t.stamp(t.T, 58, 1.014, star(8, 0.046, 0.62), 0.033, gold, dome=0.006, sink=0.008, rigid=True)
    t.stamp(t.T, 58, 1.014, circle(9, 0.021), 0.042, white, dome=0.003, sink=0.031, rigid=True)
    t.stamp(t.T, 58, 1.014, star(4, 0.014, 0.4), 0.046, royal, dome=0.003, sink=0.041, rigid=True)
    t.band(t.bare(t.T), 0.925, 0.968, 0.033, gold, 22, profile=slab)
    t.band(t.bare(t.T), 0.935, 0.958, 0.037, navy, 22, profile=wedge)
    t.stamp(t.bare(t.T), 0, 0.947, circle(10, 0.031), 0.045, gold, dome=0.004, bevel=0.12, sink=0.029)
    t.stamp(t.bare(t.T), 0, 0.947, star(5, 0.02, 0.45), 0.051, white, dome=0.003, sink=0.043)
    for k, tone_ in enumerate((red, royal, 'outfitLeaf')):
        u = 34 + k * 8.5
        t.stamp(t.T, u, 1.236, box(0.0125, 0.013, 8, 8), 0.0065, tone_, bevel=0.05, rigid=True)
        t.stamp(t.T, u, 1.204, star(5, 0.0155, 0.55) if k == 1 else circle(7, 0.0135), 0.0075, 'outfitSteelLight' if k == 2 else gold, dome=0.003, rigid=True)
    for way in (-1, 1):
        skin, turn, c = blend('Torso', 'Shoulder' + tag(way), 0.65), rz(-way * 17), np.array((way * 0.268, 1.356, 0.0))
        t.blob(c, (0.094, 0.013, 0.05), gold, skin, turn, 3.2, 2.6, 3, 9)
        t.blob(c + turn @ np.array((way * 0.052, 0.01, 0)), (0.058, 0.014, 0.068), brown, skin, turn, 2.2, 2.4, 3, 9)
        t.blob(c + turn @ np.array((way * 0.052, 0.018, 0)), (0.042, 0.014, 0.05), gold, skin, turn, 2.2, 2.4, 3, 9)
        for k in range(9):
            a = math.radians(-100 + 25 * k)
            start = c + turn @ np.array((way * (0.052 + 0.056 * math.cos(a)), 0.002, 0.066 * math.sin(a)))
            out = np.array((way * math.cos(a), 0, math.sin(a)))
            t.tube([start, start + out * 0.014 + (0, -0.066, 0)], [0.0085, 0.0088], gold if k % 2 else brown, skin, 4)
        arm = t.arms[way]
        rim(t, arm, 12.0, 9.8, 0.0175, navy, dark, 16, 0.006, profile=((0, 0.95), (0.1, 1), (1, 1)))
        for r in (10.0, 10.45): t.band(t.bare(arm), r + 0.1, r - 0.1, 0.0285, gold, 12, profile=wedge)
        for r in (10.95, 11.5): t.stamp(t.bare(arm), 105, r, circle(6, 0.0095), 0.03, gold, dome=0.004, sink=0.02, rigid=True)
    for u, low, drop in ((25, 1.3, 0.03), (22, 1.262, 0.052)):
        a, b = np.array((0.2, 1.358, 0.07)), t.T(u, low, 0.012)[0]
        line = [mix(a, b, i / 6) + (0, -drop * math.sin(math.pi * i / 6), 0.02 * math.sin(math.pi * i / 6)) for i in range(7)]
        t.tube(line, 0.0075, gold, [torso_skin(p) for p in line], 3)
        t.tube([b, b + (0.002, -0.022, 0.004), b + (0.003, -0.046, 0.002)], [0.0055, 0.0085, 0.006], brown, torso_skin(b), 4)
    return t


def breastplate(padded=False):
    t = Traje()
    light, gold, royal = 'outfitSteelLight', 'outfitGold', 'outfitRoyal'
    chest = lambda a, y: 0.021 + 0.018 * math.exp(-((y - 1.18) / 0.09) ** 2) * math.exp(-(around(a) / 40) ** 2) + 0.011 * math.exp(-(around(a) / 9) ** 2)
    trunk(t, [0.955, 1.02, 1.09, 1.155, 1.362], chest, main, [0, 2, 4.5, 6.2, 8, 9.6, 11.7] if padded else None, 0.007, dark, lining=dark, top_ring=False)
    for way in (-1, 1):
        t.strap(t.T, [(way * 82, 1.17), (way * 58, 1.22), (way * 36, 1.29), (way * 26, 1.345)], 0.0085, 0.006, gold, 8, round_=0.6)
        t.strap(t.T, [(way * 62, 1.0), (way * 34, 1.045), (way * 4, 1.075)], 0.006, 0.005, dark, 6, round_=0.6)
        t.strap(t.T, [(180 - way * 84, 1.19), (180 - way * 62, 1.13), (180 - way * 34, 1.13), (180 - way * 8, 1.2), (180 - way * 5, 1.3)], 0.0075, 0.006, gold, 9, round_=0.6)
    t.strap(t.T, [(180, 1.3), (180, 1.2), (180, 1.1), (180, 0.99)], 0.0075, 0.009, trim, 5, round_=0.5)
    t.stamp(t.T, 0, 1.195, star(12, 0.072, 0.6), 0.008, gold, dome=0.004, bevel=0.05)
    t.stamp(t.T, 0, 1.195, circle(12, 0.036), 0.015, royal, dome=0.004, bevel=0.1, sink=0.006)
    t.stamp(t.T, 0, 1.195, star(4, 0.024, 0.4), 0.022, light, dome=0.003, sink=0.012)
    stack(t, [(1.338, 0.19, 0.152, -0.004, 2.3), (1.352, 0.2, 0.16, -0.004, 2.3), (1.372, 0.186, 0.146, -0.004, 2.3), (1.392, 0.192, 0.152, -0.004, 2.3), (1.401, 0.196, 0.156, -0.004, 2.3), (1.4, 0.178, 0.138, -0.004, 2.3), (1.36, 0.155, 0.116, -0.004, 2.3)], lambda i, k: gold if i in (3, 4) else dark if i == 5 else main, 24, lambda p, i: blend('Torso', 'Head', 0.08))
    for k, (y0, y1, w0, d0, w1, d1) in enumerate(((0.86, 0.785, 0.262, 0.197, 0.292, 0.232), (0.915, 0.84, 0.254, 0.188, 0.281, 0.217), (0.97, 0.895, 0.247, 0.181, 0.27, 0.204))):
        s = skirt_field((w0, d0), (w1, d1), y0, y1, 2.5, 1.0, (0.008, 0.004), skin=coat_cling)
        hang(t, s, y0, y1, lambda u, b: gold if b > 0.7 else (main if k % 2 == 0 else trim), 18, 2, dark, 0.009, heights=lambda u, a=y0, b=y1: [a, b + 0.014, b])
    belt = t.bare(t.T)
    t.band(belt, 0.945, 0.987, 0.048, 'leatherDark', 24, profile=wedge)
    buckle(t, belt, 0, 0.966, 0.034, 0.028, gold, 0.058, 'leatherDark')
    for way in (-1, 1):
        sh, arm_bone, s = blend('Torso', 'Shoulder' + tag(way), 0.75), 'Arm' + tag(way), tag(way)
        for c, radii, turn, skin_, tone_ in (((0.352, 1.17, 0), (0.078, 0.06, 0.108), -6, blend('Shoulder' + s, arm_bone, 0.8), main), ((0.343, 1.222, 0), (0.092, 0.066, 0.122), -12, blend('Shoulder' + s, arm_bone, 0.4), trim), ((0.318, 1.283, 0), (0.112, 0.085, 0.134), -20, sh, main)): shell(t, np.array(c) * (way, 1, 1), radii, rz(way * turn), tone_, gold, skin_, way, 12, 3)
        t.stamp(t.arms[way], 90, 1.6, circle(8, 0.02), 0.069, gold, dome=0.012, bevel=0.1, sink=0.046, rigid=True)
        arm = t.arms[way]
        t.lift_a = lambda a, r: 0.012
        rim(t, arm, 7.2, 5.2, 0.022, main, dark, 14, 0.0, profile=((0, 1), (1, 1)))
        elbow, both = arm_station(way, 8)[0], 0.5 * one(arm_bone) + 0.5 * one('Forearm' + s)
        t.blob(elbow + (way * 0.01, 0, -0.022), (0.088, 0.046, 0.082), trim, both, None, 2.3, 2.2, 5, 10)
        t.spike(elbow + (way * 0.012, 0, -0.092), (0, 0.1, -1), (0, 1, 0), 0.036, 0.024, 0.024, gold, both, 0, 2, 6)
        guard = lambda u, r: float(np.interp(r, [8.8, 10.8, 11.7, 11.95], [0.022, 0.022, 0.042, 0.046]))
        rim(t, arm, 11.95, 8.8, guard, main, dark, 16, 0.0, profile=((0, 1), (0.1, 1), (0.36, 1), (1, 1)))
        t.band(t.bare(arm), 11.98, 11.5, 0.048, gold, 16, profile=thin)
        t.strap(t.bare(arm), [(90, 9.1), (90, 10.2), (90, 11.2)], 0.011, lambda k: 0.031 + 0.012 * k, trim, 4, sink=0.012, round_=0.6)
        for k, d in enumerate((0.032,)): t.blob(np.array((way * 0.345, 0.787 - d, 0.004)), (0.011, 0.017, 0.034 - 0.002 * k), main if k == 0 else trim, 'Hand' + s, rz(way * 4), 3, 3, 3, 6)
    return t


def pressure():
    t = Traje()
    orange, steel, iron, ink, royal, white = 'outfitCoral', 'outfitSteel', 'outfitSteelDeep', 'outfitInkSoft', 'outfitRoyal', 'white'
    body = curve((0.86, 0.021), (0.9, 0.025), (0.95, 0.03), (1.1, 0.032), (1.215, 0.029), (1.338, 0.024), (1.362, 0.02))
    arm_marks = ((0, 0.017), (1, 0.026), (2.4, 0.031), (4.5, 0.034), (7.0, 0.018), (7.55, 0.031), (8.0, 0.018), (8.45, 0.031), (8.9, 0.018), (9.7, 0.034), (11.1, 0.03))
    trunk(t, [0.905, 0.96, 1.04, 1.12, 1.362], lambda a, y: body(y) + shoulders(a, y), main, [m[0] for m in arm_marks], lambda a, r: curve(*arm_marks)(r), lambda a, r: trim if 7.0 < r < 9.0 else main, lining=dark, top_ring=False)
    neck = lambda p, i: blend('Torso', 'Head', 0.04)
    torus(t, 1.356, 0.212, 0.172, -0.004, 0.022, iron, 20, 5, neck, None, 2.3)
    torus(t, 1.382, 0.206, 0.166, -0.004, 0.017, steel, 20, 4, neck, None, 2.3)
    for u in (-52, 52, 128, 232):
        a = math.radians(u)
        t.blob(np.array((0.228 * float(power(math.sin(a), 2.3)), 1.364, -0.004 + 0.188 * float(power(math.cos(a), 2.3)))), (0.016, 0.022, 0.013), orange, 'Torso', ry(u), 4, 4, 3, 6)
    p, m, w = frame_at(t.T, 0, 1.125, 0.012)
    w = torso_skin((0, 1.1, 0.17))
    at = lambda x, y, z=0.0: p + m @ np.array((x, y, z))
    t.blob(p, (0.108, 0.068, 0.032), trim, w, m, 5, 5, 4, 12)
    t.blob(at(0, 0, 0.014), (0.097, 0.057, 0.024), white, w, m, 6, 6, 4, 12)
    t.blob(at(-0.044, 0.014, 0.036), (0.038, 0.027, 0.0065), ink, w, m, 5, 5, 3, 10)
    t.blob(at(-0.044, 0.014, 0.0385), (0.031, 0.02, 0.0065), 'glass', w, m, 5, 5, 3, 10)
    for k, tone_ in enumerate(('red', 'outfitGold', royal)): t.blob(at(0.024 + k * 0.026, 0.031, 0.036), (0.0095, 0.0095, 0.008), tone_, w, m, 2, 2.4, 3, 7)
    for k in range(2):
        q = at(0.032 + k * 0.038, -0.014, 0.036)
        t.blob(q, (0.0155, 0.0155, 0.009), iron, w, m, 2, 3, 3, 8)
        t.blob(q + m[:, 2] * 0.007, (0.0035, 0.013, 0.006), white, w, m @ rz(28 - 60 * k), 4, 4, 3, 4)
    for k in range(4): t.blob(at(-0.072 + k * 0.019, -0.033, 0.036), (0.007, 0.0055, 0.005), orange if k == 0 else iron, w, m, 5, 5, 3, 4)
    for way in (-1, 1):
        a = at(way * 0.072, -0.064, 0.006)
        line = [a, a + (way * 0.012, -0.05, 0.03), a + (way * 0.055, -0.082, 0.014), t.T(way * 62, 0.985, 0.016)[0], t.T(way * 88, 1.02, 0.014)[0]]
        line = list(spline(np.arange(5), np.array(line), np.linspace(0, 4, 9)))
        t.tube(line, [0.0145 if i % 2 else 0.0115 for i in range(9)], orange if way > 0 else steel, [torso_skin(q) for q in line], 5)
        for q in (line[0], line[-1]): t.blob(q, (0.02, 0.016, 0.02), iron, torso_skin(q), None, 2, 3, 3, 7)
        arm = t.arms[way]
        t.band(arm, 5.9, 5.1, 0.004, orange, 14, profile=thin)
        t.band(arm, 4.75, 4.45, 0.004, orange, 14, profile=wedge)
        rim(t, arm, 12.0, 11.05, 0.026, lambda u, k: orange if k < 0.45 else iron, dark, 16, 0.003, profile=((0, 0.95), (0.44, 1), (0.46, 1.25), (1, 1.2)))
    rim(t, t.T, 0.862, 0.915, lambda a, y: body(0.9), lambda u, k: orange if k < 0.3 else iron, dark, 24, 0.004, profile=((0, 0.95), (0.3, 1), (0.32, 1.2), (0.9, 1.2), (1, 1)))
    buckle(t, t.bare(t.T), 0, 0.895, 0.034, 0.024, steel, 0.044, orange)
    t.stamp(t.arms[1], 88, 2.9, circle(12, 0.042), 0.006, royal, bevel=0.06)
    t.stamp(t.arms[1], 88, 2.9, circle(9, 0.022), 0.012, orange, dome=0.005, sink=0.004)
    q, m, w = frame_at(t.arms[1], 88, 2.9, 0.014)
    t.tube([q + m @ (rz(24) @ np.array((0.036 * math.cos(a), 0.011 * math.sin(a), 0.004 * math.sin(a)))) for a in np.linspace(0, math.tau, 9)[:-1]], 0.0032, white, w, 3, m[:, 2], 1.0, False, True)
    t.panel(t.T, lambda y: 152, lambda y: 208, 1.0, 1.24, 5, 3, 0.015, trim, puff=0.005)
    for y in (1.05, 1.19): t.strap(t.T, [(152, y), (180, y), (208, y)], 0.009, 0.022, orange, 5)
    return t


jackets = {1: (kimono, (98, 52, 122), 0.03), 2: (overcoat, (46, 48, 66), 0.022), 3: (gala, (236, 238, 242), 0.016), 4: (breastplate, (164, 175, 194), 0.01), 5: (pressure, (236, 238, 242), 0.03)}
