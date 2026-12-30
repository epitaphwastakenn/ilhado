from ARMADURA_kit import *

steel, dark, light, gold, red, deep = 'armorSteel', 'armorSteelDark', 'outfitSteel', 'outfitGoldDeep', 'wine', 'wineDark'
skull = [(1.368, 0.232, 0.222, 0.222, 2.2), (1.42, 0.258, 0.262, 0.242, 2.2), (1.5, 0.276, 0.288, 0.258, 2.2), (1.6, 0.281, 0.29, 0.264, 2.15), (1.7, 0.274, 0.276, 0.262, 2.1), (1.78, 0.252, 0.246, 0.243, 2.1), (1.845, 0.21, 0.2, 0.205, 2.1), (1.895, 0.15, 0.143, 0.148, 2.0), (1.925, 0.085, 0.08, 0.085, 2.0), (1.937, 0.03, 0.03, 0.03, 2.0)]


def scar(c, surface, u, v, half, tilt):
    path = [surface.locate(u, v, half * f * math.sin(tilt), half * f * math.cos(tilt)) for f in (-1, -0.4, 0.3, 1)]
    seam(c, surface, path, 0.0026, 0.0009, dark)


def elmo():
    c = Cloth()
    h = Helm(skull)
    levels = [1.368, 1.42, 1.5, 1.578, 1.628, 1.7, 1.78, 1.845, 1.895, 1.925, 1.937]
    h.dome(c, levels, 32, lambda r, k: 'black' if r == 3 and min(k, 31 - k) < 6 else steel)
    beak = Helm(skull, lambda a, y: 0.012 + 0.075 * math.exp(-(wrap(a) / 0.36) ** 2) * bell(y, 1.53, 0.07))
    low = arcs_uv(1.418, 1.58, 7, lambda f: lerp(0.98, 1.3, f), 19)
    plate(c, beak, low, steel, 0.004, 0.016, gold)
    edging(c, beak, low, gold, 0.006, 0.0062, 0.0045, 'tb')
    brow = Helm(skull, lambda a, y: 0.013 + 0.01 * math.exp(-(wrap(a) / 0.3) ** 2))
    high = arcs_uv(1.628, 1.752, 5, lambda f: lerp(1.3, 1.02, f), 19, bow=-0.012)
    plate(c, brow, high, light, 0.002, 0.016, gold)
    edging(c, brow, high, gold, 0.004, 0.0062, 0.0045, 'tb')
    seam(c, Lifted(beak, 0.004), [(0.0, y) for y in spread(1.424, 1.576, 8)], 0.0068, 0.008, gold)
    seam(c, Lifted(brow, 0.002), [(0.0, y) for y in spread(1.632, 1.75, 6)], 0.0068, 0.008, gold)
    for side in (-1, 1):
        for i in range(4):
            for j in range(2): pad(c, Lifted(beak, 0.0035), side * (0.3 + 0.13 * i), 1.482 + 0.036 * j - 0.004 * i, 0.0052, 0.0125, 0.0022, 'black', sq=3, sides=8, bevel=0.8)
        pad(c, h, side * 1.42, 1.61, 0.036, 0.036, 0.022, gold, sq=2, sides=14, bevel=0.75)
        pad(c, h, side * 1.42, 1.61, 0.019, 0.019, 0.03, dark, sq=2, sides=10, bevel=0.7)
        for y in (1.6,): pad(c, h, side * 1.85, y, 0.007, 0.007, 0.006, gold, sq=2, sides=8, bevel=0.7)
    for side in (-1, 1):
        seam(c, h, [(side * a, 1.742) for a in spread(0.99, math.pi - 0.02, 12)], 0.01, 0.0055, gold, True)
        seam(c, h, [(side * a, 1.7425) for a in spread(0.99, math.pi - 0.02, 12)], 0.0035, 0.0085, dark, True)
        for a in spread(1.25, 2.95, 5): pad(c, h, side * a, 1.704, 0.0058, 0.0058, 0.005, gold, sq=2, sides=8, bevel=0.7)
    for i, (y0, y1, g) in enumerate(((1.402, 1.45, 0.006), (1.442, 1.5, 0.012), (1.49, 1.552, 0.018))):
        nape = arcs_uv(y0, y1, 3, 1.55, 17, math.pi)
        plate(c, h, nape, steel, lambda a, y, r, k, g=g: g + 0.005 * (2 - r) / 2, 0.016, gold)
        edging(c, h, nape, gold, g + 0.0045, 0.005, 0.0036, 'b')
    for u, v, half, tilt in ((-1.75, 1.64, 0.045, 0.7), (-1.83, 1.63, 0.036, 0.75), (1.55, 1.8, 0.03, -0.6), (2.5, 1.62, 0.04, 0.4)): scar(c, Lifted(h, 0.0012), u, v, half, tilt)
    ring = [k * tau / 32 for k in range(32)]
    for g, slot, a, b in ((0.012, dark, 1.4, 1.418), (0.02, steel, 1.372, 1.402), (0.026, gold, 1.364, 1.38)):
        rows = [[h.point(t, y, e) for t in ring] for y, e in ((b, 0.0), (b - 0.002, g * 0.8), (a, g), (a - 0.001, -0.004))]
        c.grid(rows, [[{HEAD: 1.0}] * 32] * 4, slot, True, lambda p: V(p[0], 0, p[2]))
    ridge = [h.point(0.0, y, 0.004) for y in (1.76, 1.8, 1.845, 1.89)] + [V(0, 1.945, z) for z in (0.07, 0.03, -0.03, -0.075)] + [h.point(math.pi, y, 0.004) for y in (1.89, 1.845, 1.79, 1.7, 1.6, 1.5)]
    tube(c, ridge, [0.009, 0.012, 0.013, 0.014] + [0.014] * 4 + [0.014, 0.014, 0.013, 0.012, 0.011, 0.008], gold, {HEAD: 1.0}, 6)
    skin = {HEAD: 1.0}
    crest = [(0.135, 1.875), (0.085, 1.925), (0.03, 1.945), (-0.03, 1.946), (-0.085, 1.928), (-0.135, 1.892), (-0.178, 1.845), (-0.212, 1.79)]
    for i, (z, y) in enumerate(crest):
        f = i / (len(crest) - 1)
        out = unit(V(0, y - 1.62, z))
        tall = 0.12 + 0.07 * math.sin(math.pi * min(1, f * 0.9 + 0.2))
        base = V(0, y, z) - out * 0.008
        path = [base + out * tall * t + V(0, -0.02 * t * t * f, -(0.05 + 0.05 * f) * t * t) for t in (0, 0.3, 0.6, 0.85, 1.0)]
        for s in (-1, 1): feather(c, [p + V(s * (0.004 + 0.012 * (1 - k / 4)), 0, -0.012 * (s > 0)) for k, p in enumerate(path)], [0.016, 0.042, 0.047, 0.034, 0.012], red if (i + (s > 0)) % 2 else 'outfitCrimson', skin, 0.013)
    tube(c, [V(0, y, z) + unit(V(0, y - 1.62, z)) * 0.006 for z, y in crest], 0.0165, gold, skin, 6)
    return c.mesh(38)


def spaulder(c, tube_, tones, rim, lifts, start=-0.014, half=1.42, step=0.046, tall=0.062, cols=13):
    for i in range(len(tones) - 1, -1, -1):
        s0 = start + step * i
        uv = arcs_uv(s0, s0 + tall, 5, half * (1 - 0.05 * i), cols, math.pi / 2)
        plate(c, tube_, uv, tones[i], lambda a, s, r, k, g=lifts[i]: g + 0.006 * r / 4, 0.014, rim, under='gearDarker')
        edging(c, tube_, uv, rim, lifts[i] + 0.0065, 0.0042, 0.0034, 't')


def cota(tight):
    folds = drape([((0.28, 1.19), (0.12, 1.12), 0.014, 0.005)])
    t = camisas.Top(tight, lambda a, y: 0.0095 + 0.013 * smooth(0.98, 0.8, y) + 0.004 * math.cos(9 * a) * smooth(0.95, 0.8, y) + folds(a, y), hem_y=0.795, step=0.036, mapped=True)
    c = t.c
    t.edge(dark)
    ring_seam(c, t.t, t.thetas, 0.8, 0.007, 0.004, gold)
    for d, slot, g in ((0.03, dark, 0.01), (0.008, dark, 0.006)): band(c, t.t, even(1.3, 40), lambda a, d=d: descend(a, d + 0.014), lambda a, d=d: descend(a, max(0.002, d - 0.012)), g, slot, inner=-0.006)

    def arm(part, tube_):
        smooth_ = Tube(tube_.limb, lambda a, s: 0.0145)
        spaulder(part, smooth_, (light, steel, steel), gold, (0.021, 0.014, 0.0085))
        pad(part, smooth_, 0.12, 0.05, 0.034, 0.034, 0.018, gold, sq=2, sides=14, bevel=0.7)
        pad(part, smooth_, 0.12, 0.05, 0.022, 0.022, 0.022, steel, sq=2, sides=12, bevel=0.6, dome=0.004)
        ring = [k * tau / 16 for k in range(16)]
        for s in (camisas.elbow - 0.052, camisas.elbow + 0.052): band(part, smooth_, ring, s + 0.008, s - 0.008, 0.002, 'leatherDark', inner=-0.012)
        pad(part, smooth_, math.pi, camisas.elbow, 0.056, 0.05, 0.02, gold, sq=2.6, sides=16)
        pad(part, smooth_, math.pi, camisas.elbow, 0.047, 0.042, 0.031, light, sq=2.4, sides=16, dome=0.006)
        full = camisas.full
        rows = arcs_uv(full - 0.145, full - 0.006, 6, math.pi - 0.05, 19, math.pi / 2)
        plate(part, smooth_, rows, steel, lambda a, s, r, k: 0.002 + 0.011 * (r / 5) ** 2 + 0.003 * (r == 0), 0.012, gold, under='gearDarker')
        for r in (0, 5): seam(part, Lifted(smooth_, 0.0055 if r == 0 else 0.0125), rows[r], 0.0052, 0.0036, gold, True)
        for s in (full - 0.1, full - 0.055): seam(part, Lifted(smooth_, 0.0045 + 0.006 * (s > full - 0.08)), [(a, s) for a in spread(-1.4, 4.4, 19)], 0.0035, 0.0028, light)

    t.sleeves(camisas.full - 0.004, lambda a, s: 0.0105 + 0.002 * math.cos(3 * a + s * 20), step=0.034, dense=((camisas.elbow - 0.06, camisas.elbow + 0.06, 0.018),), mapped=True, detail=arm)
    return c.mesh(40)


def chest_grow(a, y):
    f = max(0.0, math.cos(a))
    u = arc_of(min(1.33, max(0.75, y)), a)
    return 0.021 + 0.024 * f ** 1.5 * bell(y, 1.17, 0.12) + 0.006 * f * math.exp(-(u / 0.028) ** 2) + 0.006 * max(0.0, -math.cos(a)) * bell(y, 1.24, 0.09)


def peitoral():
    c = Cloth()
    t = Torso(chest_grow)
    panel(c, t, 0.292, 0.158, 0.985, 1.312, steel, gold, 0.004, 0.02, corner=0.014, cols=19, rows=9)
    panel(c, t, 0.292, 0.165, 0.985, 1.322, steel, gold, 0.004, 0.02, True, corner=0.014, cols=19, rows=9)
    for behind in (False, True):
        top = 1.306 if not behind else 1.316
        for side in (-1, 1):
            path = [(theta_of(min(1.33, y), side * (lerp(0.292, 0.158 if not behind else 0.165, smooth(0.45, 0.85, (y - 0.985) / 0.33)) - 0.009)), y) for y in spread(1.0, top - 0.004, 12)]
            seam(c, Lifted(t, 0.0025), [(math.pi - a if behind else a, y) for a, y in path], 0.0062, 0.0045, gold, True)
        neck = [(theta_of(1.3, x), top - 0.03 * max(0.0, 1 - (x / 0.11) ** 2) * (not behind)) for x in spread(-0.145, 0.145, 13)]
        seam(c, Lifted(t, 0.003), [(math.pi - a if behind else a, y) for a, y in neck], 0.0072, 0.007, gold, True)
        seam(c, Lifted(t, 0.0025), [(math.pi - theta_of(1.2, x) if behind else theta_of(1.2, x), 1.02 + 0.0 * x) for x in spread(-0.28, 0.28, 17)], 0.0035, 0.003, dark)
    for side in (-1, 1):
        strap(c, t, 0.078, 0.128, 1.27, 1.28, 0.011, 'leatherDark', side, 14, 2, 0.004)
        pad(c, Lifted(t, 0.012), side * theta_of(1.262, 0.1), 1.262, 0.021, 0.017, 0.012, gold, sq=5, sides=10)
        for y in (1.05, 1.12): pad(c, Lifted(t, 0.002), side * math.pi / 2, y, 0.05, 0.01, 0.007, 'leatherDark', sq=6)
        for y in (1.05, 1.12): pad(c, Lifted(t, 0.002), side * math.pi / 2, y, 0.013, 0.014, 0.011, gold, sq=5, sides=10)
    low = Torso(lambda a, y: 0.022 + 0.034 * smooth(0.99, 0.8, y), low=0.7)
    for i, (y0, y1, g) in enumerate(((0.855, 0.915, 0.0), (0.9, 0.96, 0.003), (0.945, 1.005, 0.006))):
        thetas = [k * tau / 36 for k in range(36)]
        rows = [(y1, g - 0.006), (lerp(y0, y1, 0.6), g), (y0, g + 0.004), (y0 - 0.001, g - 0.008)]
        ids = [[c.add(low.point(a, y, e), low.skin(a, y)) for a in thetas] for y, e in rows]
        c.weave(ids[:3], steel if i % 2 else light, True, lambda p: V(p[0], 0, p[2]))
        c.weave(ids[2:], gold, True, V(0, -1, 0))
        ring_seam(c, Lifted(low, g + 0.0025), thetas, y0 + 0.004, 0.0042, 0.003, gold)
    cloth_ = Torso(lambda a, y: chest_grow(a, max(y, 0.99)) + 0.009 + (0.036 + 0.016 * max(0.0, -math.cos(a))) * smooth(1.0, 0.86, y) + 0.01 * smooth(0.8, 0.55, y))
    for behind in (False, True):
        ys = [0.5, 0.52, 0.58, 0.64, 0.7, 0.76, 0.82, 0.88, 0.94, 1.0, 1.06, 1.12, 1.18, 1.235, 1.285]
        uv = []
        for y in ys:
            half = lerp(0.118, 0.088, smooth(0.6, 1.2, y))
            uv.append([(q * half, max(y, 0.5 + 0.045 * abs(q)) if y < 0.55 else y - 0.028 * (1 - q * q) * (y > 1.27) * (not behind)) for q in spread(-1, 1, 9)])

        def spot(x, y):
            theta = theta_of(min(1.33, max(0.76, y)), x)
            wave = 0.006 * math.sin(x * 46 + 0.6) * smooth(0.95, 0.6, y)
            return cloth_.point(math.pi - theta if behind else theta, max(y, 0.5), wave), (cloth_.skin(theta, y) if y > 0.76 else skirt_skin(V(x, y, -0.1 if behind else 0.1)))

        class Flat:
            def point(self, x, y, extra=0.0): return spot(x, y)[0] + V(0, 0, -extra if behind else extra)
            def skin(self, x, y): return spot(x, y)[1]
            def normal(self, x, y): return V(0, 0, -1 if behind else 1)
            def locate(self, x, y, du, dv): return x + du, y + dv

        f = Flat()
        plate(c, f, uv, red, 0.0, 0.006, deep, edge=0.001, under=deep)
        for s in ('l', 'r', 'b'): edging(c, f, [[(x * 0.93, y + (0.007 if s == 'b' else 0)) for x, y in row] for row in uv], gold, 0.001, 0.0062, 0.0024, s)
        if behind:
            lume(c, f, 0.0, 1.165, 0.08, 0.004, gold)
            continue
        lume(c, f, 0.0, 1.15, 0.092, 0.006, gold)
        lume(c, f, 0.0, 0.68, 0.058, 0.006, gold)
    for x, y, tilt in ((0.19, 1.13, 0.5), (0.208, 1.122, 0.55), (-0.17, 1.2, -0.35), (-0.2, 1.06, -0.9)): scar(c, Lifted(t, 0.0035), theta_of(y, x), y, 0.03, tilt)
    belt = Torso(lambda a, y: chest_grow(a, 0.99) + 0.0165)
    band(c, belt, even(0.95, 40), 0.972, 1.004, 0.004, 'leatherDark', inner=-0.022, soft=0.003)
    pad(c, belt, 0, 0.988, 0.028, 0.024, 0.012, gold, sq=5)
    pad(c, belt, 0, 0.988, 0.016, 0.013, 0.014, dark, sq=5)
    for a in (0.62, 1.1, -0.62, -1.1, 2.0, -2.0, 2.6, -2.6): pad(c, belt, a, 0.988, 0.006, 0.006, 0.008, gold, sq=2, sides=8, bevel=0.7)
    return c.mesh(40)


def grevas(tight):
    calcas.hidden = tight
    try:
        end = calcas.ground - 0.15
        b = calcas.Bottom(lambda a, y: 0.0095, end=end, leg_grow=lambda a, s: 0.0105 + 0.002 * math.cos(3 * a), step=0.05, dense=((calcas.knee - 0.07, calcas.knee + 0.07, 0.02),))
        b.belt('leatherDark', 0.93, 0.962, buckle=gold, loops=None)
        c = b.c

        def leg(tube_, side):
            s_ = Tube(tube_.limb, lambda a, s: 0.0125)
            knee = calcas.knee
            thigh = arcs_uv(0.075, knee - 0.062, 6, lambda f: lerp(1.5, 1.25, f), 13, 0.25)
            plate(c, s_, thigh, steel, lambda a, s, r, k: 0.011 + 0.006 * math.exp(-((a - 0.1) / 0.18) ** 2), 0.016, gold, under='gearDarker')
            edging(c, s_, thigh, gold, 0.011, 0.005, 0.004, 'bt')
            for s in (0.11, 0.17): band(c, s_, b.ring(16), s + 0.008, s - 0.008, 0.003, 'leatherDark', inner=-0.012)
            for g, a0, a1 in ((0.016, knee - 0.078, knee - 0.028), (0.016, knee + 0.028, knee + 0.08)):
                uv = arcs_uv(a0, a1, 4, 1.25, 11, 0.12)
                plate(c, s_, uv, dark, g, 0.016, gold, under='gearDarker')
            pad(c, s_, 0.0, knee, 0.072, 0.066, 0.026, gold, sq=2.6, sides=18, bevel=0.86)
            pad(c, s_, 0.0, knee, 0.061, 0.055, 0.039, light, sq=2.4, sides=18, dome=0.012, bevel=0.6)
            pad(c, s_, 1.28, knee, 0.036, 0.058, 0.024, steel, sq=2.2, sides=14, rim=gold)
            band(c, s_, b.ring(16), knee + 0.01, knee - 0.01, 0.003, 'leatherDark', inner=-0.012)
            low = calcas.ground - 0.118
            shin = [[(a, s) for a in spread(-math.pi, math.pi, 21)] for s in (knee + 0.062, knee + 0.1, knee + 0.17, low - 0.075, low - 0.03, low)]
            grow = lambda a, s, r, k: 0.012 + 0.012 * smooth(knee + 0.14, low - 0.05, s) + 0.009 * math.exp(-(wrap(a) / 0.16) ** 2) + (0.004 if r == 5 else 0)
            plate(c, s_, shin, steel, grow, 0.014, gold, under='gearDarker')
            for r in (0, 5): seam(c, Lifted(s_, 0.0115 if r == 0 else 0.0245), shin[r], 0.0056, 0.004, gold, True)
            for sgn in (-1, 1): seam(c, Lifted(s_, 0.018), [(sgn * 1.62, s) for s in spread(knee + 0.075, low - 0.02, 7)], 0.003, 0.0045, dark)

        b.each(leg)
    finally: calcas.hidden = False
    return c.mesh(40)


def escarpes():
    c = Cloth()
    for i, (a, b) in enumerate(((-0.05, 0.105), (0.095, 0.135), (0.125, 0.162))): lame(c, a, b, light if i % 2 else steel, gold, 0.012 - 0.001 * i, peak=0.005)
    toe(c, 0.15, 0.238, steel, 0.0085, peak=0.006, beak=0.02)
    return join(boot({'polishedShoe': 'armorSteelDark', 'combatDark': 'leatherDark'}), c.twin().mesh(40))


def punho():
    folds = mangas.wrinkles([(0.3, 0.013, 0.004, 0.5), (0.35, 0.013, 0.004, 3.2)])
    c, s = mangas.sleeve(lambda a, d: 0.006 + folds(a, d), 0.075, mapped=True)
    flat = mangas.Forearm(lambda a, d: 0.003)
    ring = [k * tau / 20 for k in range(20)]
    away = lambda p: p - (mangas.wrist + mangas.elbow_way * ((p - mangas.wrist) @ mangas.elbow_way))
    for a, b, g0, g1, slot in ((0.112, 0.235, 0.009, 0.0125, steel), (0.066, 0.125, 0.0125, 0.0145, light), (0.028, 0.08, 0.017, 0.0165, steel)):
        ids = [[c.add(flat.point(q, d, g), {0: 1.0}) for q in ring] for d, g in ((a, -0.004), (a - 0.0005, g0), (lerp(a, b, 0.5), lerp(g0, g1, 0.3)), (b, g1), (b + 0.0005, -0.002))]
        c.weave(ids[1:4], slot, True, away)
        c.weave(ids[:2], gold, True, -mangas.elbow_way)
        c.weave(ids[3:], gold, True, mangas.elbow_way)
        mangas.wrap_band(c, flat, a, a + 0.0085, g0 + 0.0032, gold)
    mangas.wrap_band(c, flat, 0.222, 0.235, 0.0155, gold)
    lume(c, Lifted(flat, 0.013), 0.0, 0.178, 0.026, 0.002, gold) if hasattr(flat, 'locate') else None
    for q in (0.0, 0.8, -0.8): pad(c, flat, q, 0.1, 0.0045, 0.0045, 0.0175, gold, sq=2, sides=8, bevel=0.7)
    return c
