from PECAS_calcas_kit import *


def shaft(y, lift, more=0.0):
    c, _, w, d, _ = leg_station(1, y)
    return (y, c[2] - d - lift, c[2] + d + lift + more, w + lift, 2.2)


def lip(y, keep=0.004):
    c, _, w, d, _ = leg_station(1, y)
    return (y, c[2] - d + keep, c[2] + d - keep, w - keep, 2.2)


def highTop():
    t = Calcado()
    s = 0.036
    levels = [(0.0, -0.092, 0.215, 0.081, 2.6), (0.011, -0.1, 0.225, 0.0895, 2.6), (s, -0.098, 0.223, 0.088, 2.6), (s + 0.002, -0.089, 0.212, 0.0805, 2.5), (0.064, -0.09, 0.204, 0.08, 2.4), (0.084, -0.091, 0.166, 0.0785, 2.3, 0.045), (0.104, -0.092, 0.128, 0.079, 2.2, 0.025), shaft(0.135, 0.0165, 0.01), shaft(0.17, 0.0155, 0.004), shaft(0.2, 0.0165, 0.002), shaft(0.214, 0.0145, 0), lip(0.2145)]
    for side in (-1, 1):
        surf = t.hull(side, levels, lambda y, a: 'outfitCream' if y < s + 0.001 else 'shoesTrim' if y > 0.186 else 'shoes', 18, 'shoesDark')
        t.strap(surf, [(u, 0.025) for u in range(0, 361, 18)], 0.0042, 0.0024, 'shoesDark', 18, -0.002, True, 0.8)
        t.panel(surf, lambda y: -62, lambda y: 62, s + 0.001, 0.066, 6, 2, 0.0042, 'outfitCream', puff=0.004)
        t.panel(surf, lambda y: -15, lambda y: 15, 0.09, 0.212, 2, 4, lambda a, b: 0.0035 + 0.006 * b, 'shoesTrim')
        for way in (-1, 1): t.panel(surf, lambda y, k=way: k * ramp((0.08, 17), (0.2, 16))(y), lambda y, k=way: k * ramp((0.08, 40), (0.12, 38), (0.2, 34))(y), 0.079, 0.186, 1, 4, 0.0048, 'shoesDark')
        for k, y in enumerate((0.092, 0.11, 0.128, 0.148, 0.168)): t.lace(surf, y, 'outfitSuit', 25, 0.0046, 0.0045 if k % 2 else -0.0045, 0.008 + 0.002 * (k > 2))
        t.panel(surf, lambda y: 152, lambda y: 208, s + 0.001, 0.12, 3, 2, 0.0045, 'shoesDark')
        t.strap(surf, [(180, 0.12), (180, 0.16), (180, 0.2)], 0.0095, 0.0035, 'shoesDark', 4)
        for u in (62, 118, 146): t.strap(surf, [(u - 6, s + 0.004), (u, 0.062), (u + 4, 0.09)], 0.002, 0.0022, 'shoesDark', 3, ends=False)
        for u in (90, 270):
            t.pool(surf, u, 0.158, circle(10, 0.0255), 0.0045, 'outfitCream', step=0.05)
            t.pool(surf, u, 0.158, [(-0.004, 0.0195), (0.0105, 0.0195), (0.0035, 0.004), (0.012, 0.004), (-0.0075, -0.021), (-0.0015, -0.003), (-0.0105, -0.003)], 0.0068, 'shoes', bevel=0.05, sink=0.002)
    return t


def runner():
    t = Calcado()
    levels = [(0.0, -0.084, 0.2, 0.077, 2.6, 0.05), (0.008, -0.1, 0.222, 0.0885, 2.6), (0.024, -0.106, 0.226, 0.0905, 2.6), (0.043, -0.1, 0.217, 0.0855, 2.5), (0.045, -0.092, 0.208, 0.0785, 2.45), (0.068, -0.091, 0.197, 0.0775, 2.4), (0.087, -0.0905, 0.158, 0.076, 2.3, 0.04), (0.103, -0.092, 0.122, 0.075, 2.2, 0.02), (0.119, -0.096, 0.1, 0.078, 2.2, 0.005), (0.126, -0.094, 0.094, 0.0755, 2.2, 0.0), (0.1265, -0.07, 0.07, 0.06, 2.2, 0.0)]
    for side in (-1, 1):
        def tone_(y, a):
            heel = 132 < a < 228
            if y < 0.008: return 'shoesDark'
            if y < 0.0445: return 'outfitCoral' if heel and y < 0.035 else 'outfitSuit'
            return 'shoesDark' if y > 0.12 else 'shoes'
        surf = t.hull(side, levels, tone_, 20, 'shoesDark')
        t.strap(surf, [(u, 0.0265 + 0.0065 * math.cos(math.radians(u * 2 + 20))) for u in range(0, 361, 20)], 0.0052, 0.0034, 'outfitCoral', 18, -0.002, True, 0.75)
        for way in (-1, 1):
            t.panel(surf, lambda y, k=way: k * 14, lambda y, k=way: k * ramp((0.07, 30), (0.12, 40))(y), 0.074, 0.117, 1, 3, 0.0042, 'shoesTrim')
            t.panel(surf, lambda y, k=way: k * ramp((0.046, 122), (0.11, 150))(y), lambda y, k=way: k * 180, 0.046, 0.112, 2, 2, 0.0045, 'shoesDark')
            t.strap(surf, [(way * 146, 0.066), (way * 124, 0.088), (way * 100, 0.064), (way * 76, 0.088), (way * 54, 0.068)], 0.0062, 0.0056, 'outfitSuit', 8, round_=0.85, ends=False)
        t.panel(surf, lambda y: -58, lambda y: 58, 0.0445, 0.062, 6, 1, 0.0036, 'shoesTrim')
        t.panel(surf, lambda y: -13, lambda y: 13, 0.092, 0.134, 2, 3, lambda a, b: 0.003 + 0.004 * b, 'shoesDark')
        for k, y in enumerate((0.082, 0.094, 0.106, 0.117)): t.lace(surf, y, 'outfitSuit', 24, 0.0044, 0.004 if k % 2 else -0.004, 0.0068)
        q, n, w = surf(180, 0.112, 0.002)
        t.tube([q - (0, 0.012, 0), q + (0, 0.006, -0.009), q + (0, 0.022, -0.006), q + (0, 0.014, 0.004)], 0.0046, 'outfitCoral', w, 4)
        t.hull(side, [(0.1, -0.075, 0.08, 0.065, 2.2), shaft(0.125, 0.0038), shaft(0.15, 0.0042), shaft(0.157, 0.0038), lip(0.1575)], lambda y, a: 'outfitSuit', 14, cap=False)
    return t


def combatBoot():
    t = Calcado()
    s = 0.05
    levels = [(0.0, -0.088, 0.21, 0.077, 2.7), (0.014, -0.094, 0.217, 0.0835, 2.7), (0.016, -0.1, 0.226, 0.0905, 2.7), (0.039, -0.1, 0.226, 0.0905, 2.6), (0.044, -0.1, 0.226, 0.0905, 2.6), (s, -0.1, 0.226, 0.0905, 2.6), (s + 0.002, -0.091, 0.216, 0.0815, 2.5), (0.074, -0.0915, 0.211, 0.081, 2.4), (0.096, -0.092, 0.172, 0.08, 2.3, 0.045), (0.114, -0.093, 0.13, 0.08, 2.2, 0.022), shaft(0.142, 0.0165, 0.01), shaft(0.2, 0.0165, 0.002), shaft(0.262, 0.0168), shaft(0.284, 0.0185), shaft(0.298, 0.0165), lip(0.2985)]
    for side in (-1, 1):
        surf = t.hull(side, levels, lambda y, a: 'outfitGold' if 0.039 < y < 0.044 else 'black' if y < s + 0.001 else 'shoesDark' if y > 0.262 else 'shoes', 16, 'black')
        for k in range(12): t.stamp(surf, 360 * (k + 0.5) / 12, 0.0125, box(0.0135, 0.0125, 8, 4), 0.0075, 'black', bevel=0.12)
        t.strap(surf, [(-78, 0.055), (-52, 0.084), (-20, 0.0905), (20, 0.0905), (52, 0.084), (78, 0.055)], 0.0045, 0.0028, 'shoesDark', 8, round_=0.8, ends=False)
        t.panel(surf, lambda y: -14, lambda y: 14, 0.1, 0.292, 2, 3, lambda a, b: 0.003 + 0.004 * b, 'shoesDark')
        for way in (-1, 1): t.panel(surf, lambda y, k=way: k * 15, lambda y, k=way: k * ramp((0.1, 40), (0.14, 34), (0.27, 32))(y), 0.096, 0.262, 1, 4, 0.0046, 'shoesDark')
        for k, y in enumerate((0.107, 0.13, 0.156, 0.183, 0.25)): t.lace(surf, y, 'outfitCrimson', 24, 0.0048, 0.0075 if k % 2 else -0.0075, 0.0085)
        t.band(surf, 0.206, 0.232, 0.0105, 'black', 14, thin)
        out = 62
        t.stamp(surf, out, 0.219, box(0.017, 0.0185, 5, 10), 0.0155, 'metalLight', bevel=0.12, sink=0.004)
        t.stamp(surf, out, 0.219, box(0.0095, 0.0105, 5, 8), 0.0175, 'black', sink=0.01)
        t.panel(surf, lambda y: 150, lambda y: 210, s + 0.002, 0.15, 3, 2, 0.0042, 'shoesDark')
    return t


def slides():
    t = Calcado()
    for side in (-1, 1):
        sock = [(0.029, -0.076, 0.206, 0.0725, 2.4), (0.05, -0.0795, 0.208, 0.0755, 2.35), (0.074, -0.08, 0.176, 0.073, 2.25, 0.05), (0.095, -0.079, 0.12, 0.0705, 2.2, 0.02), shaft(0.125, 0.0042), shaft(0.16, 0.0038), shaft(0.176, 0.0038), shaft(0.187, 0.0038), shaft(0.195, 0.0038), shaft(0.206, 0.0038), shaft(0.226, 0.0045), lip(0.2265)]
        t.hull(side, sock, lambda y, a: 'shoes' if 0.176 < y < 0.187 or 0.195 < y < 0.206 else 'outfitSuit', 18, cap=False)
        sole = [(0.0, -0.084, 0.21, 0.078, 2.6), (0.01, -0.098, 0.226, 0.091, 2.6), (0.026, -0.099, 0.227, 0.092, 2.6), (0.034, -0.096, 0.224, 0.089, 2.6), (0.0345, -0.084, 0.21, 0.077, 2.5), (0.03, -0.074, 0.19, 0.06, 2.5)]
        base = t.hull(side, sole, lambda y, a: 'shoesDark' if y < 0.0342 else 'shoesTrim', 20, 'shoesDark')
        surf = shoeSurf(side, sock)
        grid = []
        marks = (0.048, 0.054, 0.075, 0.104, 0.133, 0.154, 0.16)
        for j, z in enumerate(marks):
            row = []
            for i in range(11):
                a = math.pi * i / 10
                lift = 0.0 if j in (0, 6) else 0.013 if j in (1, 5) else 0.0195
                high = float(np.interp(z, [0.03, 0.06, 0.1, 0.13, 0.165], [0.112, 0.1, 0.0895, 0.082, 0.0735]))
                half = float(np.interp(z, [0.03, 0.09, 0.165], [0.0755, 0.0775, 0.0745]))
                x = (half + lift * 0.8) * float(power(math.cos(a), 2.7))
                y = 0.022 + (high - 0.022 + lift) * float(power(math.sin(a), 2.5))
                p = np.array((side * (0.135 + x), y, z + 0.012 * math.sin(a)))
                row.append(t.add(p, foot_skin(side, z)))
            grid.append(row)
        for a, b in zip(grid, grid[1:]):
            for i in range(10):
                mid = np.mean([t.points[k] for k in (a[i], a[i + 1], b[i], b[i + 1])], 0)
                t.quad(a[i], a[i + 1], b[i + 1], b[i], 'shoes', mid - np.array((side * 0.135, 0.03, 0.104)))
        c = np.array((side * 0.135, 0.113, 0.1))
        turn = rx(-68)
        for ring, slot, h in ((star(5, 0.032, 0.56), 'outfitSuit', 0.006),):
            top = [t.add(c + turn @ np.array((x, y, h)), foot_skin(side, 0.1)) for x, y in ring]
            low = [t.add(c + turn @ np.array((x, y, -0.012)), foot_skin(side, 0.1)) for x, y in ring]
            t.fan(top, t.add(c + turn @ np.array((0, 0, h + 0.003)), foot_skin(side, 0.1)), slot, turn[:, 2])
            for i in range(len(top)):
                j = (i + 1) % len(top)
                t.quad(top[i], top[j], low[j], low[i], slot, (t.points[top[i]] + t.points[top[j]]) / 2 - c)
        for u in (60, 90, 120, 240, 270, 300): t.strap(base, [(u - 5, 0.017), (u + 5, 0.017)], 0.0042, 0.0022, 'shoes', 1, round_=0.8)
    return t


def frogBoots():
    t = Calcado()
    s = 0.03
    levels = [(0.0, -0.094, 0.216, 0.083, 2.6), (0.01, -0.1, 0.226, 0.0905, 2.6), (s, -0.1, 0.227, 0.091, 2.6), (s + 0.002, -0.092, 0.219, 0.0845, 2.45), (0.06, -0.093, 0.221, 0.0865, 2.35), (0.088, -0.0935, 0.19, 0.0845, 2.2, 0.05), (0.11, -0.095, 0.138, 0.083, 2.15, 0.022), shaft(0.142, 0.0185, 0.012), shaft(0.19, 0.0185, 0.002), shaft(0.255, 0.0205), shaft(0.258, 0.0275), shaft(0.283, 0.0285), shaft(0.29, 0.0245), lip(0.2885)]
    for side in (-1, 1):
        surf = t.hull(side, levels, lambda y, a: 'shoesDark' if y < s + 0.001 else 'shoesTrim' if y > 0.2565 else 'shoes', 18, 'shoesDark')
        w = foot_skin(side, 0.13)
        for x in (-0.034, 0.034):
            c = np.array((side * 0.135 + x, 0.102, 0.14))
            tilt = rx(80)
            t.blob(c, (0.0265, 0.027, 0.0255), 'shoes', w, tilt, 2, 2, 4, 9)
            t.blob(c + (0, 0.004, 0.0165), (0.021, 0.0155, 0.0215), 'outfitSuit', w, tilt, 2, 2, 4, 9)
            t.blob(c + (-math.copysign(0.003, x), 0.005, 0.0285), (0.0108, 0.0068, 0.0128), 'black', w, tilt, 2, 2, 3, 8)
            t.blob(c + (0.0035, 0.0105, 0.0345), (0.0036, 0.0025, 0.0036), 'outfitSuit', w, tilt, 2, 2, 3, 5)
        t.strap(surf, [(-34, 0.066), (-20, 0.0555), (0, 0.052), (20, 0.0555), (34, 0.066)], 0.0034, 0.0032, 'shoesDark', 8, round_=0.7)
        for u in (-43, 43): t.pool(surf, u, 0.0585, circle(9, 0.0105, 2, 0, 0.0082), 0.0032, 'outfitRose', bevel=0.12)
        for u, y, r in ((82, 0.205, 0.02), (112, 0.165, 0.0135), (64, 0.166, 0.0115), (262, 0.2, 0.02), (180, 0.21, 0.0185), (160, 0.155, 0.012)): t.pool(surf, u, y, circle(9, r, 2.0, 0, r * 0.92), 0.0028, 'shoesTrim', bevel=0.1, step=0.05)
        for way in (-1, 1): t.strap(surf, [(way * 40, s + 0.006), (way * 90, s + 0.007), (way * 140, s + 0.006)], 0.0026, 0.0026, 'shoesTrim', 6, round_=0.7)
    return t


def cowboy():
    t = Calcado()
    s = 0.018
    levels = [(0.0, -0.088, 0.226, 0.074, 1.95, 0.03), (s, -0.092, 0.235, 0.0815, 1.95, 0.03), (s + 0.002, -0.0865, 0.228, 0.0765, 1.95, 0.03), (0.046, -0.089, 0.224, 0.0775, 1.95, 0.03), (0.07, -0.091, 0.194, 0.077, 2.0, 0.035), (0.093, -0.0925, 0.15, 0.077, 2.1, 0.03), (0.113, -0.0935, 0.118, 0.079, 2.15, 0.014), shaft(0.142, 0.0165, 0.008), shaft(0.185, 0.0165), shaft(0.225, 0.0175), shaft(0.3, 0.0205)]
    main = levels[:-1]
    for side in (-1, 1):
        begin = len(t.points)
        t.hull(side, main, lambda y, a: 'leatherDark' if y < s + 0.001 or 118 < a < 242 and y < 0.045 else 'shoes', 18, 'leatherDark')
        for k in range(begin, len(t.points)):
            p = t.points[k]
            if p[1] < 0.04: p[1] += (0.0165 if p[1] < 0.01 else 0.006) * math.exp(-((p[2] - 0.012) / 0.032) ** 2)
        surf = shoeSurf(side, levels)
        crest = lambda u: 0.262 + 0.038 * abs(math.sin(math.radians(u))) ** 1.3 + 0.012 * math.exp(-((turnOf(u, 0) - 24) / 14) ** 2) + 0.012 * math.exp(-((turnOf(u, 180) - 24) / 14) ** 2)
        us = [18 * k for k in range(20)]
        rows = [[t.add(*[surf(u, mix(0.225, crest(u), f), h)[k] for k in (0, 2)]) for u in us] for f, h in ((0, 0), (0.55, 0), (1, 0), (1.0, -0.024))]
        for i, (a, b) in enumerate(zip(rows, rows[1:])):
            for j in range(20):
                m = (j + 1) % 20
                mid = (t.points[a[j]] + t.points[b[m]]) / 2
                t.quad(a[j], a[m], b[m], b[j], 'shoesDark' if i == 2 else 'shoes', (0, 1, 0) if i == 2 else mid - np.array((side * 0.1355, mid[1], -0.007)))
        t.strap(surf, [(u, crest(u) - 0.0045) for u in us] + [(360, crest(0) - 0.0045)], 0.0055, 0.0032, 'shoesTrim', 20, -0.002, True, 0.8)
        t.strap(surf, [(118, 0.03), (150, 0.03), (180, 0.03), (210, 0.03), (242, 0.03)], 0.0035, 0.002, 'leather', 6, round_=0.8)
        for way in (-1, 1):
            t.strap(surf, [(way * 8, 0.205), (way * 26, 0.228), (way * 40, 0.262), (way * 58, 0.225), (way * 74, 0.264), (way * 84, 0.215), (way * 62, 0.176), (way * 34, 0.172), (way * 8, 0.205)], 0.0031, 0.0028, 'outfitCream', 13, round_=0.7, ends=False)
            t.strap(surf, [(way * 96, 0.215), (way * 112, 0.258), (way * 134, 0.222), (way * 152, 0.25), (way * 172, 0.2), (way * 130, 0.176), (way * 96, 0.215)], 0.0031, 0.0028, 'outfitCream', 10, round_=0.7, ends=False)
            t.strap(surf, [(way * 88, 0.285), (way * 88, 0.262), (way * 88, 0.235)], 0.0105, 0.0046, 'shoesDark', 2)
        t.strap(surf, [(-40, 0.058), (-20, 0.077), (0, 0.0635), (20, 0.077), (40, 0.058)], 0.0032, 0.0028, 'outfitCream', 8, round_=0.7, ends=False)
        t.strap(surf, [(-26, 0.05), (0, 0.045), (26, 0.05)], 0.0028, 0.0028, 'outfitCream', 3, round_=0.7, ends=False)
        t.pool(surf, 0, 0.215, star(5, 0.024, 0.48), 0.0055, 'outfitGold', bevel=0.1, dome=0.002)
        t.band(surf, 0.118, 0.134, 0.0056, 'leatherDark', 14, thin)
        for u in (90, 270): t.stamp(surf, u, 0.126, circle(8, 0.0125), 0.0095, 'metalLight', dome=0.003, bevel=0.1)
        q, n, w = surf(180, 0.126, 0.004)
        t.tube([q, q + (0, 0.002, -0.022)], [0.006, 0.0045], 'metalLight', w, 5)
        c = q + (0, 0.002, -0.028)
        ring = [(0, y, z) for y, z in star(6, 0.019, 0.5)]
        for way in (-1, 1): t.fan([t.add(c + np.array(p) + (way * 0.0022, 0, 0), w) for p in ring], t.add(c + (way * 0.004, 0, 0), w), 'outfitGold', (way, 0, 0))
    return t


def skates():
    t = Calcado()
    base = 0.052
    levels = [(base, -0.09, 0.212, 0.078, 2.5), (base + 0.012, -0.094, 0.217, 0.0825, 2.5), (base + 0.014, -0.088, 0.209, 0.0775, 2.4), (0.092, -0.089, 0.203, 0.0785, 2.35), (0.113, -0.09, 0.168, 0.0775, 2.25, 0.045), (0.131, -0.091, 0.13, 0.078, 2.2, 0.022), shaft(0.155, 0.0165, 0.012), shaft(0.195, 0.0165, 0.004), shaft(0.235, 0.0175), shaft(0.258, 0.0195), shaft(0.27, 0.0165), lip(0.2705)]
    for side in (-1, 1):
        foot_ = one('Foot' + tag(side))
        surf = t.hull(side, levels, lambda y, a: 'outfitSuit' if y < base + 0.0135 else 'shoesTrim' if y > 0.246 else 'shoes', 16, 'shoesDark', stiff=True)
        t.blob((side * 0.135, base - 0.003, 0.055), (0.036, 0.0065, 0.125), 'metalLight', foot_, None, 5, 4, 3, 8)
        for z in (-0.045, 0.128):
            t.tube([(side * 0.135 - 0.064, 0.027, z), (side * 0.135 + 0.064, 0.027, z)], 0.0075, 'metalDark', foot_, 4)
            t.tube([(side * 0.135, 0.027, z), (side * 0.135, base, z + (0.012 if z > 0 else 0.018))], [0.014, 0.019], 'metalLight', foot_, 5)
            for x in (-0.05, 0.05):
                c = np.array((side * 0.135 + x, 0.0275, z))
                rows = []
                for dx, r in ((-0.0175, 0.019), (-0.0135, 0.0275), (0.0135, 0.0275), (0.0175, 0.019)): rows.append([t.add(c + (dx, -r * math.cos(math.tau * k / 8), r * math.sin(math.tau * k / 8)), foot_) for k in range(8)])
                for a, b in zip(rows, rows[1:]):
                    for k in range(8):
                        mid = np.mean([t.points[i] for i in (a[k], a[(k + 1) % 8], b[k])], 0)
                        t.quad(a[k], a[(k + 1) % 8], b[(k + 1) % 8], b[k], 'outfitGold', mid - c)
                for row, way in ((rows[0], -1), (rows[-1], 1)): t.fan(row, t.add(c + (way * 0.0165, 0, 0), foot_), 'outfitCream', (way, 0, 0))
        t.blob((side * 0.135, 0.032, 0.196), (0.0165, 0.018, 0.0165), 'outfitRibbon', foot_, rx(-28), 2.6, 3, 3, 8)
        t.tube([(side * 0.135, 0.045, 0.186), (side * 0.135, base + 0.004, 0.172)], 0.0095, 'metalLight', foot_, 5)
        t.panel(surf, lambda y: -14, lambda y: 14, 0.118, 0.264, 2, 3, lambda a, b: 0.003 + 0.004 * b, 'outfitCream')
        for way in (-1, 1): t.panel(surf, lambda y, k=way: k * 15, lambda y, k=way: k * ramp((0.11, 34), (0.16, 30), (0.24, 28))(y), 0.112, 0.246, 1, 3, 0.0044, 'shoesDark')
        for k, y in enumerate((0.122, 0.146, 0.172, 0.2, 0.23)): t.lace(surf, y, 'outfitSuit', 23, 0.0046, 0.0055 if k % 2 else -0.0055, 0.008)
        for way in (-1, 1): t.strap(surf, [(way * 62, 0.088), (way * 95, 0.1), (way * 118, 0.142), (way * 150, 0.184), (way * 180, 0.194)], 0.0185, 0.0036, lambda f, k, m=way: ('outfitCoral', 'outfitGold', 'outfitMint')[k if m < 0 else 2 - k], 6, 0.0024, round_=0.34, ends=False)
        p, n, w = surf(0, 0.128, 0.012)
        for x in (-1, 1):
            c = p + (x * 0.0175, -0.014, 0.01)
            t.blob(c, (0.0125, 0.0125, 0.0125), 'outfitRose', foot_, None, 2, 2, 3, 6)
    return t


shoes = {10: (highTop, (212, 52, 58)), 11: (runner, (72, 118, 206)), 12: (combatBoot, (50, 48, 56)), 13: (slides, (104, 178, 232)), 14: (frogBoots, (112, 184, 78)), 15: (cowboy, (166, 96, 50)), 16: (skates, (248, 158, 190))}
