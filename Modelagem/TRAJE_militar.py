import random
from TRAJE_pecas import *


def gala():
    t = Traje()
    white, shade, navy, gold, brown, red, royal, ink = 'outfitSuit', 'outfitSuitShade', 'outfitNavy', 'outfitGold', 'outfitGoldDeep', 'outfitRibbon', 'outfitRoyal', 'outfitInk'
    tunic = lambda a, y: 0.012 + 0.01 * math.exp(-((y - 1.18) / 0.1) ** 2) if y > 0.9 else 0.006
    t.suit(torso_rows, tunic, lambda a, y: white if y > 0.9 else navy, arm=[0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11.6], arm_lift=lambda a, r: 0.013 + 0.004 * math.sin(r * 0.8), arm_slot=white, leg=[0.7, 0.62, 0.53, 0.47, 0.43, 0.39, 0.34], leg_lift=lambda a, y: float(np.interp(y, [0.34, 0.5, 0.7], [0.012, 0.022, 0.016])), leg_slot=navy)
    s = skirt_field((0.237, 0.17), (0.292, 0.232), 0.96, 0.745, 2.5, 1.1, (0.008, 0.0), skin=lambda p: drape(p, 0.72, 0.9, 0.66, 0.1))
    hang(t, s, 0.96, 0.745, lambda u, b: gold if b > 0.8 else white, 26, 3, navy, 0.008, u0=7, u1=353, heights=lambda u: [0.96, 0.86, 0.763, 0.745])
    front = lambda y: float(np.interp(y, [0.97, 1.05, 1.25, 1.335], [14, 16, 24, 30]))
    t.panel(t.T, lambda y: -front(y), front, 0.965, 1.335, 6, 6, 0.007, navy, puff=0.002)
    for way in (-1, 1):
        t.strap(t.T, [(way * front(y), y) for y in (0.965, 1.05, 1.15, 1.25, 1.335)], 0.007, 0.012, gold, 8, round_=0.6)
        for y in (1.02, 1.095, 1.17, 1.245):
            if abs(y - float(np.interp(way * front(y) * 0.62, [-34, -6, 26], [1.27, 1.165, 1.06]))) < 0.052: continue
            t.stamp(t.T, way * (front(y) * 0.62), y, circle(8, 0.0145), 0.015, gold, dome=0.006, bevel=0.15, sink=0.004, rigid=True)
    grow = lambda p, i: blend('Torso', 'Head', 0.1)
    stack(t, [(1.35, 0.176, 0.136, -0.006, 2.3), (1.362, 0.18, 0.14, -0.006, 2.3), (1.392, 0.176, 0.137, -0.006, 2.3), (1.4, 0.176, 0.137, -0.006, 2.3), (1.399, 0.16, 0.122, -0.006, 2.3), (1.37, 0.15, 0.112, -0.006, 2.3)], lambda i, k: gold if i in (2, 3) else navy, 26, grow)
    for way in (-1, 1): t.blob((way * 0.036, 1.376, 0.131), (0.02, 0.0085, 0.006), gold, blend('Torso', 'Head', 0.1), ry(way * 8), 3, 3, 4, 8)
    sash = [(-156, 1.22), (-126, 1.318), (-92, 1.35), (-58, 1.335), (-34, 1.27), (-6, 1.165), (26, 1.06), (62, 0.985), (100, 0.975), (140, 1.035), (174, 1.125)]
    t.strap(t.T, sash + [(204 , 1.22)], 0.034, 0.02, lambda i, k: red if k == 1 else gold, 34, round_=0.8, sink=-0.002)
    t.stamp(t.T, 58, 0.99, star(8, 0.046, 0.62), 0.03, gold, dome=0.006, sink=0.008, rigid=True)
    t.stamp(t.T, 58, 0.99, circle(10, 0.021), 0.039, white, dome=0.003, sink=0.026, rigid=True)
    t.stamp(t.T, 58, 0.99, star(4, 0.014, 0.4), 0.043, royal, dome=0.003, sink=0.036, rigid=True)
    t.band(t.bare(t.T), 0.925, 0.968, 0.03, gold, 26, profile=thin)
    t.band(t.bare(t.T), 0.935, 0.958, 0.034, navy, 26, profile=thin)
    t.stamp(t.bare(t.T), 0, 0.947, circle(12, 0.031), 0.042, gold, dome=0.004, bevel=0.12, sink=0.026)
    t.stamp(t.bare(t.T), 0, 0.947, star(5, 0.02, 0.45), 0.048, white, dome=0.003, sink=0.04)
    for k, tone in enumerate((red, royal, 'outfitLeaf')):
        u = 34 + k * 8.5
        t.stamp(t.T, u, 1.236, box(0.0125, 0.013, 8, 8), 0.007, tone, bevel=0.05, rigid=True)
        t.stamp(t.T, u, 1.204, star(5, 0.0155, 0.55) if k == 1 else circle(8, 0.0135), 0.008, 'outfitSteelLight' if k == 2 else gold, dome=0.003, rigid=True)
    for way in (-1, 1):
        skin = blend('Torso', 'Shoulder' + tag(way), 0.65)
        turn = rz(-way * 17)
        c = np.array((way * 0.268, 1.352, 0.0))
        t.blob(c, (0.094, 0.013, 0.05), gold, skin, turn, 3.2, 2.6, 5, 14)
        t.blob(c + turn @ np.array((way * 0.052, 0.01, 0)), (0.058, 0.014, 0.068), brown, skin, turn, 2.2, 2.4, 5, 14)
        t.blob(c + turn @ np.array((way * 0.052, 0.018, 0)), (0.042, 0.014, 0.05), gold, skin, turn, 2.2, 2.4, 4, 12)
        if way > 0: t.blob(c + turn @ np.array((-way * 0.055, 0.014, 0)), (0.013, 0.008, 0.013), white, skin, turn, 2, 2, 4, 8)
        for k in range(11):
            a = math.radians(-100 + 20 * k)
            root = c + turn @ np.array((way * (0.052 + 0.056 * math.cos(a)), 0.002, 0.066 * math.sin(a)))
            out = np.array((way * math.cos(a), 0, math.sin(a)))
            t.tube([root, root + out * 0.012 + (0, -0.03, 0), root + out * 0.012 + (0, -0.066, 0)], [0.0085, 0.0095, 0.007], gold if k % 2 else brown, skin, 4)
        arm = t.arms[way]
        t.band(t.bare(arm), 11.8, 9.9, 0.024, navy, 16, profile=thin)
        for r in (10.0, 10.45): t.band(t.bare(arm), r + 0.09, r - 0.09, 0.029, gold, 16, profile=wedge)
        for r in (10.85, 11.4): t.stamp(t.bare(arm), 105, r, circle(7, 0.0095), 0.032, gold, dome=0.004, sink=0.02, rigid=True)
        leg = t.legs[way]
        t.strap(leg, [(90, 0.72), (90, 0.6), (90, 0.45), (90, 0.33)], 0.02, 0.0035, lambda i, k: red if k == 1 else gold, 7, round_=0.7)
        boot(t, way, ink, 'black', 0.375, 0.002, 0.026, 0.212, 0.079, shaft=0.018, sides=18)
        t.band(t.bare(leg), 0.35, 0.382, 0.026, gold, 16, profile=thin)
        t.blob((way * 0.1355, 0.345, 0.118), (0.013, 0.02, 0.009), gold, 'Shin' + tag(way), None, 2, 2, 4, 6)
    for u, low, drop in ((25, 1.3, 0.03), (22, 1.262, 0.052)):
        a, b = np.array((0.2, 1.352, 0.07)), t.T(u, low, 0.014)[0]
        line = []
        for i in range(8):
            k = i / 7
            line.append(mix(a, b, k) + (0, -drop * math.sin(math.pi * k), 0.02 * math.sin(math.pi * k)))
        t.tube(line, 0.007, gold, [torso_skin(p) for p in line], 5)
        t.tube([b, b + (0.002, -0.022, 0.004), b + (0.003, -0.046, 0.002)], [0.0055, 0.0085, 0.006], brown, torso_skin(b), 5)
    return t


def leaves():
    t = Traje()
    dice = random.Random(7641)
    tones = ['outfitLeaf'] * 5 + ['outfitLeafDeep'] * 4 + ['outfitLeafDry'] * 2 + ['outfitBurlap']
    burlap, leaf, deep, dry = 'outfitBurlap', 'outfitLeaf', 'outfitLeafDeep', 'outfitLeafDry'
    t.lift_t = t.lift_a = t.lift_l = lambda a, v: 0.004

    def put(surf, u, v, size, down=(0, -1, 0), raise_=0.32, tone=None):
        p, n, w = surf(u, v, 0.002)
        swing = np.cross(n, (0, 1, 0)) * dice.uniform(-0.55, 0.55)
        long = size * dice.uniform(0.85, 1.2)
        t.leaf(p, n, np.array(down, float) + swing, long, long * dice.uniform(0.3, 0.4), tone or dice.choice(tones), w, raise_ + dice.uniform(-0.06, 0.12), 0.3, None, dice.uniform(0.02, 0.12))

    for k, y in enumerate(np.arange(0.8, 1.335, 0.053)):
        for j in range(20):
            u = 360 * (j + 0.5 * (k % 2)) / 20 + dice.uniform(-6, 6)
            put(t.T, u, y + dice.uniform(-0.012, 0.012), 0.112)
    for side in (-1, 1):
        for k, r in enumerate(np.arange(1.4, 11.3, 0.98)):
            for j in range(9): put(t.arms[side], 360 * (j + 0.5 * (k % 2)) / 9 + dice.uniform(-9, 9), r + dice.uniform(-0.2, 0.2), 0.1 if r < 9 else 0.082, raise_=0.36)
        for k, y in enumerate(np.arange(0.235, 0.735, 0.055)):
            for j in range(9): put(t.legs[side], 360 * (j + 0.5 * (k % 2)) / 9 + dice.uniform(-9, 9), y + dice.uniform(-0.012, 0.012), 0.112, raise_=0.3)
        boot(t, side, 'leather', 'leatherDark', 0.19, 0.004, 0.028, 0.212, 0.08, cuff_slot='leatherDark', shaft=0.018, sides=18)
        for z, y in ((0.105, 0.096), (0.13, 0.083)): t.ribbon([(side * 0.135 - 0.045, y - 0.012, z), (side * 0.135, y + 0.004, z + 0.004), (side * 0.135 + 0.045, y - 0.012, z)], (0, 1, 0.5), 0.006, 'cord', foot_skin(side, 0.1), 0.005)
        t.band(t.bare(t.arms[side]), 12.0, 11.2, 0.018, 'cord', 14, ribs=0.75, profile=thin)
    for row, (count, reach, y, size) in enumerate(((15, 0.185, 1.352, 0.165), (13, 0.15, 1.374, 0.135))):
        for j in range(count):
            a = 360 * (j + 0.5 * row) / count + dice.uniform(-5, 5)
            out = np.array((math.sin(math.radians(a)), 0, math.cos(math.radians(a))))
            p = np.array((0, y, -0.005)) + out * (reach * (1.0 if abs(out[0]) > 0.6 else 0.8))
            reach_down = 0.45 if abs(out[0]) > 0.7 else 0.95
            skin = blend(torso_skin((p[0], 1.3, p[2])), 'Shoulder' + tag(p[0]), 0.35 * abs(out[0]) ** 2)
            t.leaf(p, unit((0, 1, 0) + out * 0.5), out + (0, -reach_down, 0), size * dice.uniform(0.9, 1.15), size * 0.36, dice.choice([leaf, leaf, deep, dry] if row else [leaf, deep, deep, dry]), skin, 0.12, 0.3, None, 0.12)
    t.band(t.bare(t.T), 0.905, 0.94, 0.058, 'cord', 26, ribs=0.8, profile=thin)
    p, m, w = frame_at(t.bare(t.T), 0, 0.922, 0.06)
    t.blob(p, (0.024, 0.02, 0.016), 'cord', w, m, 2.2, 2.2, 4, 8)
    for x in (-1, 1): t.tube([p, p + (x * 0.02, -0.05, 0.012), p + (x * 0.03, -0.11, 0.008)], [0.0075, 0.0075, 0.01], 'cord', drape(p + (0, -0.06, 0), 0.6), 5)
    for u, y, r in ((-28, 1.22, 0.026), (24, 1.02, 0.022), (152, 1.2, 0.026), (205, 1.04, 0.022)):
        q, m, w = frame_at(t.T, u, y, 0.036)
        top = field(lambda a, v, q=q, m=m: q, lambda _: w)
        ring = [t.add(q + m @ np.array((x, z, 0.0)), w) for x, z in flower(5, r, 0.5)]
        t.fan(ring, t.add(q + m[:, 2] * 0.002, w), 'white', m[:, 2])
        t.blob(q + m[:, 2] * 0.004, (r * 0.33, r * 0.33, 0.007), 'outfitGold', w, m, 2, 2, 3, 6)
    home = blend('Torso', 'ShoulderR', 0.6)
    c = np.array((0.302, 1.347, 0.0))
    turn = rz(-14)
    for y, r, tube_, tone in ((0.0, 0.05, 0.02, dry), (0.018, 0.057, 0.017, burlap)):
        t.tube([c + turn @ np.array((math.cos(a) * r, y + 0.004 * math.sin(a * 3), math.sin(a) * r)) for a in np.linspace(0, math.tau, 13)[:-1]], tube_, tone, home, 5, (0, 1, 0), 1.0, False, True)
    t.blob(c + turn @ np.array((0, 0.034, -0.004)), (0.037, 0.034, 0.045), 'outfitGold', home, turn, 2, 2, 5, 9)
    t.blob(c + turn @ np.array((0, 0.074, 0.02)), (0.028, 0.027, 0.028), 'outfitGold', home, turn, 2, 2, 5, 9)
    t.spike(c + turn @ np.array((0, 0.07, 0.044)), (0, 0, 1), (0, 1, 0), 0.02, 0.008, 0.01, 'outfitCoral', home, 0, 2, 5)
    for x in (-1, 1):
        t.blob(c + turn @ np.array((x * 0.0185, 0.081, 0.038)), (0.0055, 0.0065, 0.0055), 'black', home, turn, 2, 2, 3, 6)
        t.leaf(c + turn @ np.array((x * 0.032, 0.046, 0.012)), (x, 0.3, 0), (0, -0.1, -1), 0.058, 0.018, 'outfitGoldDeep', home, 0.1, 0.2)
    t.leaf(c + turn @ np.array((0, 0.044, -0.04)), (0, 1, 0), (0, 0.4, -1), 0.05, 0.016, 'outfitGoldDeep', home, 0.2, 0.2)
    moss = blend('Torso', 'ShoulderL', 0.6)
    for x, y, z, r in ((-0.292, 1.333, 0.03, 0.036), (-0.33, 1.318, -0.018, 0.026), (-0.262, 1.343, -0.03, 0.022)):
        base, up = np.array((x, y, z)), unit((-0.25, 1, 0.1 if z > 0 else -0.2))
        side_axis = look(up, (0, 0, 1))
        t.tube([base - up * 0.012, base + up * r * 1.1], [r * 0.34, r * 0.28], 'outfitCream', moss, 6)
        t.spike(base + up * r * 0.95, up, (0, 0, 1), r * 0.85, r, r, 'outfitRibbon', moss, 0, 3, 9, 0.6)
        for a in (0.4, 2.2, 4.3): t.blob(base + up * r * 1.42 + (side_axis[:, 0] * math.cos(a) + side_axis[:, 1] * math.sin(a)) * r * 0.62, (r * 0.17,) * 3, 'white', moss, None, 2, 2, 3, 5)
    return t


def knight():
    t = Traje()
    steel, dark, light, gold, brown, royal, deep, mail = 'outfitSteel', 'outfitSteelDeep', 'outfitSteelLight', 'outfitGold', 'outfitGoldDeep', 'outfitRoyal', 'outfitRoyalDeep', 'outfitSteelDeep'
    around = lambda a: abs((a + 180) % 360 - 180)
    breast = lambda a, y: (0.024 + 0.02 * math.exp(-((y - 1.18) / 0.09) ** 2) * math.exp(-(around(a) / 40) ** 2) + 0.012 * math.exp(-(around(a) / 9) ** 2)) if y > 0.96 else 0.01
    t.suit([0.93, 0.975, 1.03, 1.1, 1.16, 1.215, 1.282, 1.338, 1.362], breast, steel, low_hem=True, arm_lift=0.007, leg_lift=0.008)
    for way in (-1, 1):
        t.strap(t.T, [(way * 82, 1.17), (way * 58, 1.22), (way * 36, 1.29), (way * 26, 1.345)], 0.0085, 0.006, gold, 9, round_=0.6)
        t.strap(t.T, [(way * 62, 1.0), (way * 34, 1.045), (way * 4, 1.075)], 0.006, 0.005, dark, 6, round_=0.6)
        t.strap(t.T, [(180 - way * 84, 1.19), (180 - way * 62, 1.13), (180 - way * 34, 1.13), (180 - way * 8, 1.2), (180 - way * 5, 1.3)], 0.0075, 0.006, gold, 10, round_=0.6)
    t.strap(t.T, [(180, 1.3), (180, 1.2), (180, 1.1), (180, 0.99)], 0.0075, 0.009, light, 6, round_=0.5)
    t.stamp(t.T, 0, 1.195, star(12, 0.072, 0.6), 0.008, gold, dome=0.004, bevel=0.05)
    t.stamp(t.T, 0, 1.195, circle(12, 0.036), 0.015, royal, dome=0.004, bevel=0.1, sink=0.006)
    t.stamp(t.T, 0, 1.195, star(4, 0.024, 0.4), 0.022, light, dome=0.003, sink=0.012)
    neck = lambda p, i: blend('Torso', 'Head', 0.08)
    stack(t, [(1.338, 0.19, 0.152, -0.004, 2.3), (1.352, 0.2, 0.16, -0.004, 2.3), (1.372, 0.186, 0.146, -0.004, 2.3), (1.392, 0.192, 0.152, -0.004, 2.3), (1.401, 0.196, 0.156, -0.004, 2.3), (1.4, 0.178, 0.138, -0.004, 2.3), (1.36, 0.16, 0.122, -0.004, 2.3)], lambda i, k: gold if i in (3, 4) else light if i == 2 else steel, 26, neck)
    skin = lambda p: drape(p, 0.6, 0.92, 0.66, 0.1)
    for k, (y0, y1, w0, d0, w1, d1) in enumerate(((0.86, 0.785, 0.262, 0.197, 0.292, 0.232), (0.915, 0.84, 0.252, 0.186, 0.279, 0.215), (0.97, 0.895, 0.243, 0.177, 0.266, 0.2))):
        s = skirt_field((w0, d0), (w1, d1), y0, y1, 2.5, 1.0, (0.008, 0.004), skin=skin)
        hang(t, s, y0, y1, lambda u, b: gold if b > 0.78 else (light if k == 2 else steel), 28, 2, dark, 0.009, heights=lambda u, a=y0, b=y1: [a, b + 0.014, b])
    belt = t.bare(t.T)
    t.band(belt, 0.945, 0.987, 0.056, 'leatherDark', 26, profile=thin)
    buckle(t, belt, 0, 0.966, 0.034, 0.028, gold, 0.066, 'leatherDark')
    cloth = skirt_field((0.286, 0.226), (0.33, 0.282), 0.94, 0.42, 2.5, 1.0, (0.006, 0.0), skin=lambda p: drape(p, 0.84, 0.92, 0.62, 0.12))
    for u0, u1, low in ((-33, 33, 0.44), (149, 211, 0.41)):
        point = lambda u, lo=low, m=(u0 + u1) / 2, h=(u1 - u0) / 2: lo + 0.055 * (abs(u - m) / h)
        hang(t, cloth, 0.94, low, lambda u, b, m=(u0 + u1) / 2, h=(u1 - u0) / 2: gold if b > 0.84 or abs(u - m) > h * 0.8 else royal, 10, 5, deep, 0.008, u0=u0, u1=u1, heights=lambda u, f=point: [0.94, 0.84, 0.73, 0.62, f(u) + 0.028, f(u)])
        mid = (u0 + u1) / 2
        t.stamp(cloth, mid, 0.655, star(8, 0.056, 0.5), 0.009, gold, dome=0.004, wall=False)
        t.stamp(cloth, mid, 0.655, circle(9, 0.022), 0.013, light, dome=0.004, wall=False)
    for way in (-1, 1):
        sh, arm_bone, s = blend('Torso', 'Shoulder' + tag(way), 0.75), 'Arm' + tag(way), tag(way)
        for k, (c, radii, turn, skin_, tone) in enumerate((((0.352, 1.17, 0), (0.078, 0.06, 0.108), -6, blend('Shoulder' + s, arm_bone, 0.8), steel), ((0.343, 1.222, 0), (0.092, 0.066, 0.122), -12, blend('Shoulder' + s, arm_bone, 0.4), steel), ((0.318, 1.283, 0), (0.112, 0.085, 0.134), -20, sh, light))):
            shell(t, np.array(c) * (way, 1, 1), radii, rz(way * turn), tone, gold, skin_, way)
        p = np.array((way * 0.332, 1.366, 0.0))
        t.stamp(t.arms[way], 90, 1.6, circle(8, 0.02), 0.062, gold, dome=0.012, bevel=0.1, sink=0.04, rigid=True)
        arm, leg = t.arms[way], t.legs[way]
        t.band(arm, 7.2, 5.4, 0.016, steel, 16, profile=thin)
        p, m, w = frame_at(t.bare(arm), 180, 8.0, 0.0)
        t.blob(arm_station(way, 8)[0] + (way * 0.01, 0, -0.022), (0.086, 0.046, 0.08), light, 0.5 * one(arm_bone) + 0.5 * one('Forearm' + s), None, 2.3, 2.2, 6, 12)
        t.spike(arm_station(way, 8)[0] + (way * 0.012, 0, -0.092), (0, 0.1, -1), (0, 1, 0), 0.036, 0.024, 0.024, gold, 0.5 * one(arm_bone) + 0.5 * one('Forearm' + s), 0, 2, 8)
        t.band(t.bare(arm), 11.9, 8.8, lambda u, k: float(np.interp(k, [0, 0.06, 0.3, 0.94], [0.046, 0.044, 0.02, 0.018])), steel, 16, profile=((0, 0.35), (0.02, 1), (0.3, 1), (0.94, 1), (1, -0.004)))
        t.band(t.bare(arm), 11.95, 11.55, 0.05, gold, 16, profile=thin)
        t.band(leg, 0.52, 0.665, 0.014, steel, 16, profile=thin)
        t.band(leg, 0.645, 0.672, 0.02, gold, 16, profile=wedge)
        knee = leg_station(way, 0.43)
        both = 0.5 * one('Leg' + s) + 0.5 * one('Shin' + s)
        t.blob(knee[0] + (0, 0.0, 0.03), (0.106, 0.062, 0.096), light, both, None, 2.4, 2.2, 6, 14)
        t.stamp(t.bare(leg), 0, 0.432, star(4, 0.03, 0.45), 0.036, gold, dome=0.006, sink=0.02, rigid=True)
        t.stamp(t.bare(leg), 90, 0.43, circle(10, 0.042), 0.03, gold, dome=0.008, bevel=0.15, sink=0.0, rigid=True)
        ridge = lambda a, k: 0.02 + 0.014 * math.exp(-(around(a) / 22) ** 2)
        t.band(t.bare(leg), 0.16, 0.365, ridge, steel, 16, profile=thin)
        t.band(t.bare(leg), 0.345, 0.372, lambda a, k: ridge(a, k) + 0.006, gold, 16, profile=wedge)
        boot(t, way, lambda y, a: light if y < 0.055 and around(a) < 60 else steel, dark, 0.17, 0.008, 0.02, 0.232, 0.08, shaft=0.024, sides=18)
        for z, y, w_, h in ((0.18, 0.02, 0.084, 0.061), (0.14, 0.02, 0.089, 0.084), (0.1, 0.02, 0.09, 0.1)):
            arch = [(way * 0.135 + w_ * math.cos(a), y + h * math.sin(a), z - 0.012 * (1 - math.sin(a))) for a in np.linspace(0.12, math.pi - 0.12, 8)]
            t.ribbon(arch, [np.array((math.cos(a), math.sin(a), 0.12)) for a in np.linspace(0.12, math.pi - 0.12, 8)], 0.021, light if z > 0.15 else steel, foot_skin(way, z), 0.007)
        for k, (d, q) in enumerate(((0.03, 0.036), (0.06, 0.034))):
            c = np.array((way * 0.337, 0.787 - d, 0.004))
            t.blob(c, (0.011, 0.02, q), light if k else steel, 'Hand' + s, rz(way * 4), 3, 3, 4, 8)
    return t


def shell(t, c, radii, rot, slot, trim, w, way, sides=14, stacks=4):
    rings = []
    for i in range(stacks + 1):
        a = math.radians(90 - 100 * i / stacks)
        r, h = math.cos(a), math.sin(a)
        rings.append([t.add(c + rot @ np.array((radii[0] * r * math.cos(math.tau * k / sides), radii[1] * h, radii[2] * r * math.sin(math.tau * k / sides))), w) for k in range(sides)] if i else [t.add(c + rot @ np.array((0, radii[1], 0)), w)] * sides)
    low = [t.add(t.points[k] + rot @ np.array((0, -0.013, 0)) + unit((t.points[k] - c) * (1, 0, 1)) * 0.005, w) for k in rings[-1]]
    inner = [t.add(mix(t.points[k], c, 0.14), w) for k in low]
    for i, (a, b) in enumerate(list(zip(rings, rings[1:])) + [(rings[-1], low), (low, inner)]):
        for k in range(sides):
            m = (k + 1) % sides
            tone = trim if i >= stacks else slot
            mid = (t.points[a[k]] + t.points[b[m]]) / 2 - c
            out = mid if i <= stacks else rot @ np.array((0, -1.0, 0))
            if a[k] == a[m]: t.tri(a[k], b[k], b[m], tone, out)
            else: t.quad(a[k], a[m], b[m], b[k], tone, out)


def astronaut():
    t = Traje()
    white, shade, orange, steel, dark, ink, royal = 'outfitSuit', 'outfitSuitShade', 'outfitCoral', 'outfitSteel', 'outfitSteelDeep', 'outfitInkSoft', 'outfitRoyal'
    puff = lambda v, *marks: float(np.interp(v, [m[0] for m in marks], [m[1] for m in marks]))
    torso = lambda a, y: puff(y, (0.745, 0.012), (0.8, 0.019), (0.86, 0.028), (0.9, 0.028), (0.925, 0.018), (0.95, 0.03), (1.0, 0.04), (1.1, 0.044), (1.215, 0.036), (1.338, 0.026), (1.362, 0.02))
    arm_marks = ((0, 0.018), (1, 0.03), (2.4, 0.036), (4, 0.04), (5.6, 0.04), (6.6, 0.034), (7.1, 0.018), (7.55, 0.034), (8.0, 0.018), (8.45, 0.034), (8.9, 0.018), (9.4, 0.036), (10.2, 0.044), (11, 0.042), (11.5, 0.02))
    leg_marks = ((0.13, 0.016), (0.17, 0.034), (0.24, 0.036), (0.31, 0.03), (0.35, 0.036), (0.375, 0.018), (0.4, 0.036), (0.43, 0.018), (0.46, 0.036), (0.485, 0.018), (0.52, 0.036), (0.6, 0.036), (0.7, 0.034))
    t.suit([0.745, 0.8, 0.86, 0.9, 0.925, 0.95, 1.0, 1.08, 1.15, 1.215, 1.282, 1.338, 1.362], torso, white, arm=[m[0] for m in arm_marks], arm_lift=lambda a, r: puff(r, *arm_marks), arm_slot=lambda a, r: shade if 7.0 < r < 9.0 else white, leg=[m[0] for m in leg_marks[::-1]], leg_lift=lambda a, y: puff(y, *leg_marks), leg_slot=lambda a, y: shade if 0.37 < y < 0.49 else white)
    neck = lambda p, i: blend('Torso', 'Head', 0.04)
    torus(t, 1.352, 0.216, 0.176, -0.004, 0.022, dark, 24, 6, neck, None, 2.3)
    torus(t, 1.379, 0.212, 0.172, -0.004, 0.0175, steel, 24, 6, neck, None, 2.3)
    for u in (-52, 52, 128, 232):
        a = math.radians(u)
        c = np.array((0.232 * float(power(math.sin(a), 2.3)), 1.36, -0.004 + 0.192 * float(power(math.cos(a), 2.3))))
        t.blob(c, (0.016, 0.022, 0.013), orange, 'Torso', ry(u), 4, 4, 4, 8)
    p, m, w = frame_at(t.T, 0, 1.115, 0.018)
    w = torso_skin((0, 1.1, 0.17))
    at = lambda x, y, z=0.0: p + m @ np.array((x, y, z))
    t.blob(p, (0.112, 0.07, 0.036), shade, w, m, 5, 5, 6, 16)
    t.blob(at(0, 0, 0.016), (0.1, 0.058, 0.026), white, w, m, 6, 6, 5, 16)
    t.blob(at(-0.045, 0.014, 0.04), (0.04, 0.028, 0.0065), ink, w, m, 5, 5, 4, 12)
    t.blob(at(-0.045, 0.014, 0.0425), (0.033, 0.021, 0.0065), 'glass', w, m, 5, 5, 4, 12)
    for k, tone in enumerate(('red', 'outfitGold', royal)): t.blob(at(0.026 + k * 0.027, 0.032, 0.041), (0.0095, 0.0095, 0.008), tone, w, m, 2, 2.4, 4, 8)
    for k in range(2):
        q = at(0.034 + k * 0.04, -0.014, 0.041)
        t.blob(q, (0.0155, 0.0155, 0.009), dark, w, m, 2, 3, 4, 10)
        t.blob(q + m[:, 2] * 0.008, (0.0035, 0.013, 0.006), white, w, m @ rz(28 - 60 * k), 4, 4, 3, 6)
    for k in range(4): t.blob(at(-0.074 + k * 0.0195, -0.034, 0.041), (0.007, 0.0055, 0.005), orange if k == 0 else dark, w, m, 5, 5, 3, 6)
    for way in (-1, 1):
        a = at(way * 0.075, -0.066, 0.008)
        line = [a, a + (way * 0.012, -0.05, 0.03), a + (way * 0.055, -0.09, 0.012)] + [t.T(way * 62, 0.962, 0.02)[0], t.T(way * 88, 1.0, 0.02)[0]]
        line = list(spline(np.arange(5), np.array(line), np.linspace(0, 4, 11)))
        radii = [0.0145 if i % 2 else 0.0115 for i in range(11)]
        t.tube(line, radii, orange if way > 0 else steel, [torso_skin(q) for q in line], 7)
        for q in (line[0], line[-1]): t.blob(q, (0.02, 0.016, 0.02), dark, torso_skin(q), None, 2, 3, 4, 8)
        arm, leg = t.arms[way], t.legs[way]
        t.band(arm, 5.9, 5.1, 0.004, orange, 16, profile=thin)
        t.band(arm, 4.75, 4.45, 0.004, orange, 16, profile=thin)
        t.band(t.bare(arm), 11.75, 11.15, 0.036, dark, 16, profile=thin)
        t.band(t.bare(arm), 12.0, 11.65, 0.031, orange, 16, profile=thin)
        t.band(leg, 0.565, 0.6, 0.004, orange, 16, profile=thin)
        t.band(leg, 0.545, 0.555, 0.004, orange, 16, profile=wedge)
        t.stamp(leg, 88, 0.655, box(0.052, 0.05, 6, 12), 0.018, shade, bevel=0.12)
        t.stamp(leg, 88, 0.69, box(0.056, 0.016, 6, 12), 0.025, white, bevel=0.1, sink=0.006)
        t.stamp(leg, 88, 0.684, box(0.012, 0.012, 4, 8), 0.031, orange, bevel=0.1, sink=0.02)
        boot(t, way, white, lambda a: orange, 0.2, 0.016, 0.036, 0.226, 0.09, cuff_slot=dark, toe=0.01, shaft=0.024, sides=18)
        for z in (-0.06, 0.005, 0.07, 0.135, 0.195): t.blob((way * 0.135 + way * (0.112 if 0 < z < 0.15 else 0.103), 0.018, z), (0.01, 0.017, 0.012), dark, foot_skin(way, z), None, 5, 5, 3, 6)
        t.band(t.bare(leg), 0.132, 0.156, 0.062, dark, 18)
    t.band(t.bare(t.T), 0.905, 0.945, 0.036, dark, 26, profile=thin)
    buckle(t, t.bare(t.T), 0, 0.925, 0.032, 0.024, steel, 0.044, orange)
    t.stamp(t.arms[1], 88, 2.9, circle(14, 0.042), 0.006, royal, bevel=0.06)
    t.stamp(t.arms[1], 88, 2.9, circle(10, 0.022), 0.012, orange, dome=0.005, sink=0.004)
    q, m, w = frame_at(t.arms[1], 88, 2.9, 0.014)
    t.tube([q + m @ (rz(24) @ np.array((0.036 * math.cos(a), 0.011 * math.sin(a), 0.004 * math.sin(a)))) for a in np.linspace(0, math.tau, 13)[:-1]], 0.0032, white, w, 4, m[:, 2], 1.0, False, True)
    t.panel(t.T, lambda y: 152, lambda y: 208, 1.0, 1.24, 6, 4, 0.018, shade, puff=0.006)
    for y in (1.05, 1.19): t.strap(t.T, [(152, y), (180, y), (208, y)], 0.009, 0.026, orange, 6)
    return t
