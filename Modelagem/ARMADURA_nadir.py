from ARMADURA_kit import *

rock, edge_, deep, cyan, violet, core, night = 'nadirRock', 'nadirRockLight', 'gearDarker', 'nadirCyan', 'nadirViolet', 'nadirCore', 'outfitInk'
geode = 'outfitPlum'
skull = [(1.368, 0.226, 0.215, 0.222, 2.4), (1.43, 0.262, 0.27, 0.245, 2.3), (1.52, 0.282, 0.292, 0.262, 2.2), (1.62, 0.288, 0.29, 0.268, 2.1), (1.72, 0.276, 0.268, 0.262, 2.1), (1.8, 0.238, 0.224, 0.23, 2.0), (1.865, 0.172, 0.16, 0.168, 2.0), (1.905, 0.085, 0.08, 0.085, 2.0)]


def vein(c, surface, path, width, lift=0.0, slot=cyan, height=0.003): seam(c, Lifted(surface, lift), path, width, height, slot)


def facet(c, surface, outline, slot, lift, peak, rim=None, skin=None, middle=None):
    ring = [c.add(surface.point(u, v, lift), skin or surface.skin(u, v)) for u, v in outline]
    low = [c.add(surface.point(u, v, lift - 0.02), c.w[i]) for (u, v), i in zip(outline, ring)]
    mu, mv = middle or (sum(u for u, _ in outline) / len(outline), sum(v for _, v in outline) / len(outline))
    apex = c.add(surface.point(mu, mv, lift + peak), skin or surface.skin(mu, mv))
    n = surface.normal(mu, mv)
    origin = surface.point(mu, mv, lift - 0.03)
    for k in range(len(ring)): c.tri(ring[k], ring[(k + 1) % len(ring)], apex, slot[k % len(slot)] if isinstance(slot, tuple) else slot, n)
    c.weave([ring, low], rim or edge_, True, lambda p: p - origin)


def horn(c, points, radii, skin, sides=7):
    rows, last = [], None
    for i, p in enumerate(points):
        t = unit(points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)])
        last = unit(np.cross(t, V(0.1, 0.2, 1))) if last is None else unit(last - t * (last @ t))
        b = np.cross(t, last)
        ring = radii[i] * (1.13 if i % 2 else 0.94)
        rows.append([c.add(p + (last * math.cos(k * tau / sides) + b * math.sin(k * tau / sides)) * ring, skin) for k in range(sides)])
    count = len(points)
    for r in range(count - 1):
        tone = rock if r < count - 6 else edge_ if r < count - 5 else violet if r < count - 3 else cyan
        for k in range(sides):
            q = [rows[r][k], rows[r][(k + 1) % sides], rows[r + 1][(k + 1) % sides], rows[r + 1][k]]
            c.quad(*q, tone, sum(c.p[i] for i in q) / 4 - (points[r] + points[r + 1]) / 2)
    d = unit(points[-1] - points[-2])
    c.cap(rows[-1], points[-1] + d * radii[-1] * 2.2, core, d)


def smooth_path(knots, count):
    knots = [V(*k) for k in knots]
    knots = [2 * knots[0] - knots[1]] + knots + [2 * knots[-1] - knots[-2]]
    out = []
    for i in range(count):
        t = i / (count - 1) * (len(knots) - 3)
        k = min(int(t), len(knots) - 4)
        f = t - k
        a, b, d, e = knots[k:k + 4]
        out.append(0.5 * (2 * b + (d - a) * f + (2 * a - 5 * b + 4 * d - e) * f * f + (3 * b - a - 3 * d + e) * f ** 3))
    return out


def elmo():
    c = Cloth()
    h = Helm(skull)
    h.dome(c, [1.368, 1.43, 1.52, 1.62, 1.72, 1.8, 1.865, 1.905], 16, rock, math.pi / 16)
    skin = {HEAD: 1.0}
    for side in (-1, 1):
        eye = [(0.1, 1.562), (0.36, 1.572), (0.66, 1.612), (0.7, 1.64), (0.4, 1.606), (0.12, 1.584)]
        facet(c, h, [(side * a, y) for a, y in [(0.03, 1.54), (0.4, 1.545), (0.82, 1.6), (0.84, 1.665), (0.4, 1.635), (0.03, 1.6)]], 'black', 0.004, 0.002, 'black')
        facet(c, h, [(side * a, y) for a, y in eye], cyan, 0.011, 0.004, violet)
        facet(c, h, [(side * a, y) for a, y in [(0.17, 1.569), (0.38, 1.579), (0.58, 1.609), (0.4, 1.598), (0.18, 1.579)]], core, 0.0145, 0.003, core)
        facet(c, h, [(side * a, y) for a, y in [(0.0, 1.598), (0.4, 1.63), (0.9, 1.668), (1.12, 1.74), (0.6, 1.735), (0.0, 1.79)]], (edge_, edge_, rock, rock, rock, rock), 0.024, 0.016, edge_, middle=(side * 0.4, 1.68))
        facet(c, h, [(side * a, y) for a, y in [(0.07, 1.532), (0.46, 1.54), (0.98, 1.6), (1.2, 1.56), (1.0, 1.45), (0.5, 1.405), (0.16, 1.4)]], (edge_, edge_, rock, rock, deep, rock, rock), 0.02, 0.024, edge_, middle=(side * 0.52, 1.485))
        facet(c, h, [(side * a, y) for a, y in [(1.18, 1.68), (1.3, 1.5), (1.7, 1.44), (2.05, 1.52), (2.05, 1.68), (1.62, 1.75)]], (rock, deep, rock, rock, edge_, edge_), 0.013, 0.018, edge_)
        for a, y0, y1 in ((0.25, 1.425, 1.5), (0.42, 1.42, 1.51)): vein(c, h, [(side * (a + 0.015 * math.sin(k)), y) for k, y in enumerate(spread(y0, y1, 4))], 0.0052, 0.036, violet if a > 0.3 else cyan, 0.0045)
        vein(c, h, [(side * a, y) for a, y in ((0.62, 1.735), (0.75, 1.76), (0.72, 1.79), (0.95, 1.815))], 0.0045, 0.006)
        vein(c, h, [(side * a, y) for a, y in ((1.24, 1.66), (1.27, 1.6), (1.22, 1.55), (1.28, 1.5))], 0.005, 0.008)
        vein(c, h, [(side * a, y) for a, y in ((2.1, 1.45), (2.13, 1.53), (2.09, 1.6), (2.14, 1.68), (2.09, 1.76))], 0.006, 0.008, violet)
        vein(c, h, [(math.pi + side * a, y) for a, y in ((0.0, 1.645), (0.3, 1.632), (0.55, 1.614), (0.8, 1.648), (1.0, 1.685))], 0.006, 0.008, cyan)
        base = h.point(side * 1.25, 1.775, -0.02)
        path = smooth_path([(side * abs(base[0]), base[1], base[2]), (side * 0.35, 1.822, 0.05), (side * 0.44, 1.915, 0.055), (side * 0.465, 2.05, 0.02), (side * 0.41, 2.18, 0.0), (side * 0.315, 2.27, 0.045)], 14)
        horn(c, path, [lerp(0.08, 0.011, (i / 13) ** 0.95) for i in range(14)], skin)
        pad(c, h, side * 1.25, 1.77, 0.07, 0.056, 0.03, edge_, sq=2, sides=8, bevel=0.75)
    facet(c, h, [(-0.1, 1.79), (0.0, 1.53), (0.1, 1.79), (0.0, 1.855)], edge_, 0.03, 0.014, rock, middle=(0.0, 1.73))
    facet(c, h, [(-0.055, 1.742), (0.0, 1.69), (0.055, 1.742), (0.0, 1.8)], core, 0.046, 0.012, violet, middle=(0.0, 1.745))
    crown = [(0.0, 0.24, 0.034), (0.42, 0.18, 0.028), (-0.42, 0.19, 0.028), (0.82, 0.12, 0.022), (-0.82, 0.115, 0.022), (3.14, 0.17, 0.03), (2.2, 0.1, 0.021), (-2.2, 0.1, 0.021), (2.75, 0.13, 0.025), (-2.75, 0.13, 0.025)]
    for a, length, radius in crown:
        p = h.point(a, 1.845, -0.012)
        shard(c, p, unit(V(p[0] * 0.9, 0.24, p[2] * 0.9 - 0.02)), length, radius, skin, geode, violet, cyan)
    for a, length in ((0.24, 0.07), (-0.24, 0.075), (0.62, 0.06), (-0.6, 0.06)):
        p = h.point(a, 1.83, -0.01)
        shard(c, p, unit(V(p[0], 0.13, p[2])), length, 0.017, skin, geode, geode, violet)
    for side in (-1, 1):
        facet(c, h, [(math.pi + side * a, y) for a, y in [(0.06, 1.66), (0.1, 1.8), (0.5, 1.83), (0.95, 1.77), (1.02, 1.7), (0.55, 1.63)]], (edge_, rock, rock, edge_, deep, rock), 0.008, 0.02, edge_)
        facet(c, h, [(math.pi + side * a, y) for a, y in [(0.05, 1.63), (0.5, 1.6), (0.98, 1.67), (1.02, 1.52), (0.62, 1.45), (0.08, 1.5)]], (edge_, edge_, rock, deep, rock, rock), 0.008, 0.02, edge_)
        facet(c, h, [(side * a, y) for a, y in [(1.2, 1.735), (1.62, 1.775), (2.0, 1.72), (2.0, 1.81), (1.6, 1.845), (1.25, 1.83)]], (rock, rock, edge_, rock, deep, rock), 0.006, 0.014, edge_)
    ring = [k * tau / 16 + math.pi / 16 for k in range(16)]
    rows = [[h.point(t, y, e) for t in ring] for y, e in ((1.43, 0.0), (1.42, 0.016), (1.366, 0.026), (1.364, -0.004))]
    c.grid(rows, [[skin] * 16] * 4, lambda r, k: edge_ if r == 2 else rock, True, lambda p: V(p[0], 0, p[2]))
    return c.mesh(24)


def manto(tight):
    folds = drape([((0.28, 1.19), (0.12, 1.12), 0.014, 0.006), ((0.3, 1.04), (0.14, 0.97), 0.014, 0.006)])
    t = camisas.Top(tight, lambda a, y: 0.0105 + 0.014 * smooth(0.98, 0.78, y) + folds(a, y), hem_y=0.8, step=0.036, slot='shirt', tail=lambda a: 0.018 * math.sin(9 * a) + 0.012 * math.sin(17 * a + 1))
    c = t.c
    t.edge('shirtTrim')
    for side in (-1, 1): vein(c, t.t, [(side * theta_of(y, x), y) for x, y in ((0.2, 0.85), (0.225, 0.9), (0.2, 0.94), (0.235, 0.99))], 0.004, 0.0, violet)
    high = Torso(lambda a, y: 0.012)
    thetas = [0.36 + (tau - 0.72) * i / 23 for i in range(24)]
    rows, skins = [], []
    for d, up, tall in ((0.06, 0.008, 0.0), (0.05, 0.02, 0.006), (0.02, 0.03, 0.022), (0.0, 0.036, 0.046), (0.0, 0.026, 0.044), (0.03, 0.01, 0.004)):
        row, line_ = [], []
        for i, theta in enumerate(thetas):
            fade = smooth(0.0, 0.22, min(i, 23 - i) / 23) * (1 if i % 2 else 0.82)
            y = descend(theta, d + 0.004)
            p = high.point(theta, y, up * lerp(0.6, 1, fade))
            p[1] = min(1.415, p[1] + tall * lerp(0.2, 1, fade))
            row.append(p)
            line_.append(high.skin(theta, min(1.35, y)))
        rows.append(row)
        skins.append(line_)
    ids = [[c.add(p, w) for p, w in zip(a, b)] for a, b in zip(rows, skins)]
    c.weave(ids[:4], lambda r, k: edge_ if r == 2 else rock, False, lambda p: V(p[0], 0.1, p[2]))
    c.weave(ids[3:], night, False, lambda p: V(-p[0], 0.2, -p[2]))

    def arm(part, tube_):
        flat = Tube(tube_.limb, lambda a, s: 0.015)
        out = math.pi / 2
        for i, (s0, s1, g, half) in enumerate(((0.078, 0.15, 0.008, 1.2), (0.034, 0.105, 0.017, 1.32), (-0.02, 0.062, 0.026, 1.42))):
            uv = arcs_uv(s0, s1, 3, half, 8, out)
            uv[-1] = [(a, s + (0.014 if k % 2 else -0.008)) for k, (a, s) in enumerate(uv[-1])]
            plate(part, flat, uv, lambda r, k, i=i: rock if (k + r + i) % 3 else edge_, lambda a, s, r, k, g=g: g + 0.007 * (k % 2) + 0.004 * r, 0.018, edge_, under=deep)
            vein(part, Lifted(flat, g + 0.004), [(a, s1 - 0.004 + (0.01 if k % 2 else -0.004)) for k, a in enumerate(spread(out - half * 0.8, out + half * 0.8, 7))], 0.0038, 0.0, violet if i == 1 else cyan)
        for a, s, length, radius, way in ((out + 0.1, 0.008, 0.17, 0.03, (0.75, 1.0, -0.05)), (out - 0.62, 0.012, 0.115, 0.023, (0.55, 1.0, 0.35)), (out + 0.82, 0.014, 0.125, 0.024, (0.55, 0.9, -0.5)), (out + 0.35, 0.052, 0.085, 0.019, (1.0, 0.45, -0.2)), (out - 0.28, 0.05, 0.075, 0.017, (1.0, 0.5, 0.2))):
            shard(part, flat.point(a, s, 0.016), V(*way), length, radius, flat.skin(a, s), geode, violet, cyan)
        elbow = camisas.elbow
        pad(part, flat, math.pi, elbow, 0.05, 0.05, 0.022, rock, sq=2, sides=7, rim=edge_, dome=0.02, bevel=0.6)
        full = camisas.full
        for i, (s0, s1) in enumerate(((full - 0.15, full - 0.075), (full - 0.085, full - 0.004))):
            uv = arcs_uv(s0, s1, 3, math.pi - 0.02, 13, out)
            plate(part, flat, uv, rock, lambda a, s, r, k, i=i: 0.006 + 0.006 * r + 0.011 * ((k + i) % 2), 0.014, edge_, under=deep)
        vein(part, Lifted(flat, 0.02), [(out - 0.3 + 0.12 * (k % 2), s) for k, s in enumerate(spread(full - 0.14, full - 0.012, 7))], 0.0052, 0.0, cyan)
        shard(part, flat.point(out + 0.9, full - 0.09, 0.008), V(0.35, 0.75, -0.75), 0.075, 0.015, flat.skin(0, full - 0.09), geode, violet, cyan)

    marks = crumple([(camisas.elbow - 0.055, 3.4, 0.012, 0.006), (camisas.elbow + 0.045, 0.0, 0.012, 0.007)])
    t.sleeves(camisas.full - 0.004, lambda a, s: 0.011 + marks(a, s), step=0.03, dense=((camisas.elbow - 0.09, camisas.elbow + 0.07, 0.016),), detail=arm)
    return c.mesh(28)


def capa():
    c = Cloth()
    t = Torso(lambda a, y: 0.036 + 0.075 * smooth(1.3, 0.74, y) + 0.011 * math.cos(9 * a) * smooth(1.28, 0.95, y))
    cols = 23
    half = lambda y: lerp(1.42, 1.2, smooth(1.32, 0.9, y))
    ragged = [0.05, 0.0, 0.09, 0.03, 0.13, 0.05, -0.02, 0.07, 0.16, 0.06, 0.0, 0.1, 0.02, 0.12, 0.05, -0.03, 0.08, 0.15, 0.04, 0.0, 0.1, 0.03, 0.07]
    steps = [1.35, 1.31, 1.25, 1.18, 1.1, 1.02, 0.94, 0.86, 0.8, 0.74]
    rows = []
    for r, y in enumerate(steps):
        f = r / (len(steps) - 1)
        rows.append([(math.pi + q * half(y), y + ragged[k] * smooth(0.55, 1.0, f)) for k, q in enumerate(spread(-1, 1, cols))])
    skin = lambda a, y: mix(torso_skin(around(max(0.75, y), a)), {TORSO: 1.0}, 0.35)
    outer = [[c.add(t.point(a, y), skin(a, y)) for a, y in row] for row in rows]
    inner = [[c.add(t.point(a, y, -0.006), skin(a, y)) for a, y in row] for row in rows]
    c.weave(outer, lambda r, k: 'shirtTrim' if (k // 2) % 3 == 0 else 'shirt', False, V(0, 0, -1))
    c.weave(inner, 'outfitPlumDeep', False, V(0, 0, 1))
    loop = [(0, k) for k in range(cols)] + [(r, cols - 1) for r in range(1, len(steps))] + [(len(steps) - 1, k) for k in range(cols - 2, -1, -1)] + [(r, 0) for r in range(len(steps) - 2, 0, -1)]
    middle = sum(c.p[outer[r][k]] for r, k in loop) / len(loop)
    c.weave([[outer[r][k] for r, k in loop], [inner[r][k] for r, k in loop]], 'outfitPlum', True, lambda p: p - middle)
    vein(c, t, rows[-1], 0.0055, -0.001, violet, 0.004)
    for a0, y0, turn_ in ((2.55, 0.9, 1), (3.3, 0.95, -1), (3.9, 0.9, 1)): vein(c, t, [(a0 + turn_ * 0.05 * (k % 2) + 0.02 * k, y0 + 0.045 * k) for k in range(5)], 0.004, 0.0, cyan if turn_ > 0 else violet)
    for side in (-1, 1): pad(c, Lifted(t, -0.01), math.pi + side * 1.3, 1.325, 0.03, 0.026, 0.018, edge_, sq=2, sides=6, dome=0.006)
    return c.mesh(46)


def couraca():
    c = Cloth()
    t = Torso(lambda a, y: 0.022 + 0.022 * max(0.0, math.cos(a)) ** 1.4 * bell(y, 1.2, 0.1))
    skin = t.skin
    panel(c, t, 0.292, 0.158, 0.96, 1.312, night, deep, 0.0, 0.018, corner=0.012, cols=15, rows=8)
    panel(c, t, 0.292, 0.165, 0.96, 1.322, night, deep, 0.0, 0.018, True, corner=0.012, cols=15, rows=8)
    at = lambda x, y: (theta_of(min(1.33, max(0.76, y)), x), y)
    for side in (-1, 1):
        s = lambda pts: [at(side * x, y) for x, y in pts]
        facet(c, t, s([(0.055, 1.215), (0.04, 1.29), (0.09, 1.318), (0.15, 1.3), (0.178, 1.225), (0.13, 1.17)]), (edge_, rock, rock, rock, deep, rock), 0.017, 0.018, edge_, middle=at(side * 0.1, 1.25))
        facet(c, t, s([(0.045, 1.135), (0.118, 1.158), (0.19, 1.205), (0.262, 1.14), (0.2, 1.075), (0.09, 1.08)]), (edge_, edge_, rock, deep, rock, rock), 0.016, 0.018, edge_, middle=at(side * 0.145, 1.135))
        facet(c, t, s([(0.015, 1.075), (0.09, 1.066), (0.128, 1.02), (0.08, 0.985), (0.012, 1.0)]), (edge_, rock, rock, rock, deep), 0.012, 0.012, edge_)
        facet(c, t, s([(0.1, 1.062), (0.2, 1.062), (0.285, 1.1), (0.29, 1.01), (0.21, 0.975), (0.14, 1.005)]), (edge_, edge_, rock, deep, rock, rock), 0.012, 0.014, edge_)
        vein(c, t, s([(0.045, 1.2), (0.09, 1.176), (0.125, 1.162), (0.185, 1.216), (0.2, 1.25)]), 0.0068, 0.004, cyan, 0.006)
        vein(c, t, s([(0.03, 1.12), (0.07, 1.074), (0.1, 1.062), (0.135, 1.015), (0.15, 0.98)]), 0.0062, 0.003, cyan, 0.006)
        vein(c, t, s([(0.12, 1.07), (0.2, 1.069), (0.275, 1.12)]), 0.0055, 0.003, violet, 0.006)
        strap(c, t, 0.074, 0.132, 1.268, 1.278, 0.015, rock, side, 12, 2, 0.004, edge_)
        b = lambda pts: [(math.pi - th, y) for th, y in s(pts)]
        facet(c, t, b([(0.035, 1.23), (0.035, 1.312), (0.11, 1.318), (0.175, 1.25), (0.15, 1.17)]), (edge_, rock, rock, deep, rock), 0.008, 0.012, edge_)
        facet(c, t, b([(0.035, 1.215), (0.14, 1.155), (0.24, 1.17), (0.27, 1.06), (0.12, 1.04), (0.035, 1.1)]), (edge_, edge_, rock, deep, rock, rock), 0.008, 0.012, edge_)
        facet(c, t, b([(0.035, 1.08), (0.12, 1.025), (0.24, 1.035), (0.22, 0.975), (0.035, 0.98)]), (edge_, rock, deep, rock, rock), 0.007, 0.01, edge_)
        vein(c, t, b([(0.04, 1.222), (0.09, 1.196), (0.14, 1.163), (0.2, 1.19)]), 0.005, 0.004, cyan, 0.004)
        vein(c, t, b([(0.04, 1.09), (0.12, 1.032), (0.2, 1.045)]), 0.005, 0.003, violet, 0.004)
    for y in spread(1.0, 1.29, 6): facet(c, t, [(math.pi + d, yy) for d, yy in ((-0.1, y), (0.0, y - 0.022), (0.1, y), (0.0, y + 0.024))], cyan if abs(y - 1.17) < 0.2 else violet, 0.01, 0.012, violet)
    heart = at(0.0, 1.17)
    pad(c, t, *heart, 0.078, 0.084, 0.034, rock, sq=2, sides=10, rim=edge_, bevel=0.78)
    pad(c, t, *heart, 0.058, 0.063, 0.038, violet, sq=2, sides=9, bevel=0.8)
    middle = t.point(*heart, 0.03)
    w = skin(*heart)
    for k in range(9):
        a = k * tau / 9 + 0.2
        shard(c, middle + V(math.cos(a) * 0.046, math.sin(a) * 0.052, 0.004), V(math.cos(a) * 0.55, math.sin(a) * 0.55, 0.9), 0.056 + 0.016 * (k % 3), 0.0145, w, geode, violet, cyan, sides=5)
    shard(c, middle, V(0, 0.12, 1), 0.075, 0.033, w, cyan, cyan, core)
    for x, y, tall, tilt in ((0.0, 0.93, 0.0, 0),): facet(c, Torso(lambda a, yy: 0.03 + 0.02 * smooth(0.95, 0.8, yy)), [at(px, py) for px, py in ((-0.062, 0.972), (0.062, 0.972), (0.075, 0.88), (0.0, 0.775), (-0.075, 0.88))], (edge_, rock, rock, deep, rock), 0.012, 0.016, edge_, middle=at(0.0, 0.9))
    low = Torso(lambda a, yy: 0.026 + 0.034 * smooth(0.97, 0.78, yy))
    for side in (-1, 1):
        facet(c, low, [at(side * px, py) for px, py in ((0.085, 0.975), (0.2, 0.985), (0.215, 0.87), (0.15, 0.785), (0.085, 0.86))], (edge_, rock, deep, rock, rock), 0.01, 0.018, edge_, middle=at(side * 0.15, 0.9))
        facet(c, low, [at(side * px, py) for px, py in ((0.225, 0.985), (0.35, 0.985), (0.345, 0.86), (0.285, 0.79), (0.23, 0.86))], (edge_, rock, deep, rock, rock), 0.012, 0.018, edge_, middle=at(side * 0.29, 0.9))
        vein(c, low, [at(side * px, py) for px, py in ((0.15, 0.965), (0.16, 0.93), (0.145, 0.89), (0.155, 0.84))], 0.0045, 0.027, violet, 0.004)
        vein(c, low, [at(side * px, py) for px, py in ((0.22, 0.98), (0.222, 0.92), (0.222, 0.86))], 0.0045, 0.006, cyan, 0.006)
    band(c, Torso(lambda a, yy: 0.03), even(0.95, 24), 0.958, 0.99, 0.007, edge_, inner=-0.014, soft=0.001)
    for side in (-1, 1):
        for angle, start, length, radius, z in ((-14, 0.33, 0.17, 0.028, -0.27), (12, 0.35, 0.25, 0.036, -0.3), (36, 0.37, 0.33, 0.043, -0.33), (59, 0.45, 0.3, 0.037, -0.35)):
            way = V(side * math.cos(math.radians(angle)), math.sin(math.radians(angle)), -0.16)
            shard(c, V(0, 1.31, z) + V(way[0], way[1], 0) * start, way, length, radius, {TORSO: 1.0}, rock, violet, cyan, sides=6, foot=0.2, split=0.34, flat=0.62)
    return c.mesh(24)


def grevas(tight):
    calcas.hidden = tight
    try:
        end = calcas.ground - 0.15
        b = calcas.Bottom(lambda a, y: 0.0095, end=end, leg_grow=lambda a, s: 0.0105 + 0.002 * math.cos(3 * a), step=0.05, dense=((calcas.knee - 0.07, calcas.knee + 0.07, 0.02),))
        b.belt(edge_, 0.93, 0.962, buckle=violet, loops=None)
        c = b.c

        def leg(tube_, side):
            f = Tube(tube_.limb, lambda a, s: 0.0125)
            knee = calcas.knee
            facet(c, f, [(-0.62, 0.075), (0.1, 0.05), (0.75, 0.085), (0.6, 0.15), (0.1, knee - 0.06), (-0.5, 0.15)], (edge_, edge_, rock, rock, deep, rock), 0.015, 0.02, edge_, middle=(0.08, 0.12))
            facet(c, f, [(0.95, 0.07), (1.6, 0.05), (2.2, 0.08), (2.1, 0.18), (1.55, knee - 0.045), (0.9, 0.17)], (edge_, edge_, rock, deep, rock, rock), 0.014, 0.02, edge_)
            vein(c, f, [(0.82, 0.07), (0.88, 0.11), (0.74, 0.15), (0.8, 0.2)], 0.0055, 0.004, cyan, 0.007)
            facet(c, f, [(-0.75, knee - 0.01), (0.0, knee - 0.075), (0.75, knee - 0.01), (0.45, knee + 0.055), (0.0, knee + 0.075), (-0.45, knee + 0.055)], (edge_, edge_, rock, rock, rock, rock), 0.026, 0.024, edge_, middle=(0.0, knee))
            shard(c, f.point(0.0, knee - 0.012, 0.03), V(0, 0.55, 0.85), 0.1, 0.021, f.skin(0, knee - 0.03), geode, violet, cyan)
            for a in (-0.5, 0.5): shard(c, f.point(a, knee - 0.02, 0.022), V(math.sin(a) * side, 0.7, 0.6), 0.06, 0.014, f.skin(0, knee - 0.03), geode, violet, cyan)
            low = calcas.ground - 0.12
            for i, (s0, s1, g) in enumerate(((low - 0.085, low, 0.024), (knee + 0.075, low - 0.06, 0.02))):
                uv = arcs_uv(s0, s1, 4, math.pi - 0.01, 13)
                plate(c, f, uv, rock, lambda a, s, r, k, g=g, i=i: g + 0.011 * ((k + i) % 2) + 0.012 * math.exp(-(a / 0.3) ** 2), 0.016, edge_, under=deep)
            for a in (-0.42, 0.42): vein(c, f, [(a + 0.1 * (k % 2), s) for k, s in enumerate(spread(knee + 0.085, low - 0.01, 8))], 0.0058, 0.027, cyan, 0.0055)
            for s, length in ((knee + 0.1, 0.085), (knee + 0.17, 0.065)): shard(c, f.point(math.pi / 2 + 0.5, s, 0.016), V(side * 0.8, 0.75, -0.45), length, 0.017, f.skin(0, s), geode, violet, cyan)

        b.each(leg)
    finally: calcas.hidden = False
    return c.mesh(26)


def garras():
    c = Cloth()
    for i, (a, b) in enumerate(((-0.05, 0.105), (0.095, 0.145))): lame(c, a, b, rock, edge_, 0.014, cols=8, peak=0.01)
    toe(c, 0.135, 0.225, rock, 0.01, cols=8, peak=0.008)
    for x, z in ((-0.05, 0.2), (0.0, 0.222), (0.05, 0.2)): shard(c, V(0.135 + x, 0.036, z), V(x * 2.2, -0.22, 1), 0.075, 0.018, foot_skin(0.2), edge_, edge_, rock, sides=5, foot=0.95)
    seam_ = [V(0.135 + d, line(tops, z) + 0.031, z) for d, z in ((0.0, 0.062), (0.012, 0.08), (-0.01, 0.1), (0.008, 0.12), (0.0, 0.14))]
    tube(c, seam_, 0.0045, cyan, [foot_skin(p[2]) for p in seam_], 5)
    return join(boot({'polishedShoe': 'nadirRock', 'combatDark': 'gearDarker'}), c.twin().mesh(26))


def punho():
    c, s = mangas.sleeve(lambda a, d: 0.007, 0.075)
    flat = mangas.Forearm(lambda a, d: 0.003)
    sides = 12
    ring = [k * tau / sides for k in range(sides)]
    away = lambda p: p - (mangas.wrist + mangas.elbow_way * ((p - mangas.wrist) @ mangas.elbow_way))
    for i, (a, b, g) in enumerate(((0.13, 0.25, 0.012), (0.074, 0.15, 0.0145), (0.026, 0.09, 0.0175))):
        jag = lambda k: 0.011 * (k % 2)
        ids = [[c.add(flat.point(q, d + jag(k) * j, e + 0.004 * (k % 2)), {0: 1.0}) for k, q in enumerate(ring)] for d, e, j in ((a, -0.006, 1), (a, g, 1), (lerp(a, b, 0.55), g + 0.003, 0), (b, g - 0.002, 0), (b, -0.006, 0))]
        c.weave(ids[1:4], rock, True, away)
        c.weave(ids[:2], edge_, True, -mangas.elbow_way)
        c.weave(ids[3:], deep, True, mangas.elbow_way)
    vein(c, flat, [(0.35 * (k % 2) - 0.1, d) for k, d in enumerate(spread(0.036, 0.235, 9))], 0.0042, 0.0195, cyan, 0.0035)
    vein(c, flat, [(1.2 + 0.25 * (k % 2), d) for k, d in enumerate(spread(0.05, 0.225, 7))], 0.0035, 0.0185, violet, 0.0035)
    for q, d, length in ((0.75, 0.165, 0.062), (0.3, 0.205, 0.05), (-0.75, 0.18, 0.05)):
        n = flat.normal(q, d)
        shard(c, flat.point(q, d, 0.008), n + mangas.elbow_way * 0.9, length, 0.0125, {0: 1.0}, geode, violet, cyan, sides=5)
    return c
