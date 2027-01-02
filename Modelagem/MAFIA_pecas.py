import math
import numpy as np
import CORPO_kit as K
import CORPO_calcas as B
from CORPO_corte import *
from CORPO_camisas import Top, full, elbow
from CORPO_coletes import Lifted
from CORPO_mangas import Forearm, sleeve, wrap_band, wrinkles
from TRAJES_pecas import table, links

suit, coat = K.palette['RoofSlateDark'], K.palette['BirchMark']
cream, creamShade, silk, lining, velvet = 'outfitCream', 'fleece', 'silkTie', 'wineDark', 'wine'
chalk = np.array([206, 212, 224.0])
counts = {1: 63, 4: 27, 5: 27}


def paint_of(shirt=suit, pants=suit):
    def paint(u, v):
        out = np.tile(np.array([232, 178, 138.0]), (len(u), 1))
        for g, count in counts.items():
            x, y, w, h, lo, hi = K.regions[g]
            m = (u >= x) & (u < x + w) & (v >= y) & (v < y + h)
            if not m.any(): continue
            along = (v[m] - y - 4) / (h - 8) * (hi - lo) + lo
            tone = np.where((along >= 0.845)[:, None], np.array(shirt), np.array(pants)) if g == 1 else np.tile(np.array(pants), (int(m.sum()), 1))
            out[m] = stripes((np.floor(u[m]) + 0.5 - x - 4) / (w - 8) - 0.5, tone, count)
        return out
    return paint


def stripes(across, tone, count):
    f = np.mod(across * count + count * 0.5 + 0.5, 1.0)
    out = tone.astype(float)
    if count == 27: out = out * (1 + 0.32 * (np.abs(across) < 0.0047) - 0.2 * ((across >= 0.0047) & (across < 0.0094)))[:, None]
    return out + (chalk - out) * ((f < 0.125) * 0.5)[:, None]


def tie(c, shirt, low):
    rows, skins = [], []
    for y, half, lift in ((1.36, 0.0165, 0.01), (1.35, 0.0195, 0.0195), (1.318, 0.012, 0.0165), (1.313, 0.01, 0.0095), (1.285, 0.0135, 0.0105), (1.23, 0.0185, 0.0095), (low, 0.019, 0.0035), (low - 0.022, 0.0165, -0.004)):
        row = [shirt.point(theta_of(min(1.33, y), half * f), y, lift + up) for f, up in ((-1, -0.007), (-0.95, 0.0), (0, 0.0048), (0.95, 0.0), (1, -0.007))]
        rows.append(row)
        skins.append([shirt.skin(0, y)] * 5)
    c.grid(rows, skins, silk, False, V(0, 0, 1))
    pad(c, shirt, 0.0, 1.245, 0.0235, 0.0024, 0.0165, 'brass', sq=5, sides=8, sink=-0.008)


deepest = 1.178
neck_of = lambda theta: min(1.372, deepest + 2.15 * max(0.0, abs(arc_of(1.27, theta)) - 0.006))
posts = sorted((abs(wrap(a)), neck_of(a)) for a in even(1.05, 58) if wrap(a) > -1e-6)
def sunk(theta, y): return 0.0105 * smooth(0.0, 0.014, float(np.interp(abs(wrap(theta)), [p[0] for p in posts], [p[1] for p in posts])) - y) * smooth(1.375, 1.36, y)


def points_collar(c, shirt, lift):
    gap, corner = 0.085, 0.62
    half = [gap + (corner - gap) * i / 7 for i in range(8)] + [corner + (math.pi - corner) * i / 7 for i in range(1, 8)]
    thetas = half + [tau - a for a in half[-2::-1]]
    rows, skins = [], []
    for theta in thetas:
        a = abs(wrap(theta))
        ahead = max(0.0, 1 - (a - gap) / (corner - gap))
        reach = 0.024 + 0.04 * ahead ** 1.25
        top = shirt.point(theta, 1.386, 0.0)
        n = V(math.sin(theta), 0, math.cos(theta))
        ridge = V(top[0], 1.39, top[2]) + n * 0.0075
        at = lambda d, up: shirt.point(theta, descend(theta, d), up - sunk(theta, descend(theta, d)))
        rows.append([top - n * 0.004 - V(0, 0.012, 0), ridge - n * 0.006 - V(0, 0.005, 0), ridge, at(reach * 0.5, lift + 0.0016), at(reach, lift), at(reach * 0.97, lift - 0.0032), at(reach * 0.5, -0.003)])
        skins.append([shirt.skin(theta, 1.386)] * 3 + [shirt.skin(theta, descend(theta, d)) for d in (reach * 0.5, reach, reach * 0.97, reach * 0.5)])
    ids = [[c.add(rows[k][j], skins[k][j]) for k in range(len(thetas))] for j in range(7)]
    c.weave(ids[:3], cream, False, lambda p: V(-p[0], 0.05, -p[2]))
    c.weave(ids[2:5], cream, False, lambda p: V(p[0], 0.25, p[2]))
    c.weave(ids[4:], creamShade, False, lambda p: V(p[0] * 0.2, -1, p[2] * 0.2))
    for k in (0, len(thetas) - 1):
        side = [row[k] for row in ids]
        away = c.p[side[4]] - c.p[ids[4][1 if k == 0 else k - 1]]
        for i in range(2, 6): c.tri(side[0], side[i], side[i + 1], cream, away)


def camisa(tight):
    folds = drape([((0.29, 1.17), (0.19, 1.1), 0.012, 0.003), ((0.12, 1.02), (0.24, 0.985), 0.011, 0.0035)])

    def grow(theta, y): return 0.0118 - 0.0015 * bell(y, 1.02, 0.05) + 0.0075 * smooth(0.98, 0.87, y) + folds(theta, y)

    deep = deepest

    def neck(theta): return min(1.372, deep + 2.15 * max(0.0, abs(arc_of(1.27, theta)) - 0.006))
    def tail(theta):
        x = abs(arc_of(0.87, theta))
        return -0.03 * bell(x, 0.05, 0.034) + 0.006 * bell(x, 0.0, 0.014)

    t = Top(tight, grow, hem_y=0.877, step=0.044, neck=1.372, cols=58, mapped=True, top=neck, tail=tail)
    c = t.c
    t.edge('shirtDark', 0.024, 0.012)
    ring_seam(c, t.t, t.thetas, lambda a: 0.8815 + tail(a), 0.0034, 0.0026, 'shirtDark')
    rim = [t.t.point(theta, neck(theta), -0.0095) for theta in t.thetas]
    ids = [c.add(p, t.t.skin(theta, neck(theta))) for p, theta in zip(rim, t.thetas)]
    c.weave([t.ids[-1], ids], 'shirtTrim', True, lambda p: V(-p[0] * 0.2, 1, 0.3))
    shirt = Torso(lambda a, y: 0.0048)
    sheet(c, shirt, [theta_of(1.2, x) for x in spread(-0.122, 0.122, 11)], [1.13, 1.18, 1.23, 1.28, 1.31, 1.34, 1.374], cream, lambda a, y: -sunk(a, y), 0.0)
    band(c, shirt, spread(0.9, tau - 0.9, 15), lambda a: descend(a, 0.03), 1.386, 0.004, cream, closed=False, inner=-0.004)
    for side in (-1, 1):
        line_ = sorted((a for a in t.thetas if side * wrap(a) > -1e-6 and abs(wrap(a)) < 1.2), key=lambda a: abs(wrap(a)))
        path = []
        for a in line_:
            path.append((wrap(a), neck(a)))
            if neck(a) > 1.371: break
        seam(c, t.t, path, 0.0042, 0.0034, 'shirtTrim', True)
    points_collar(c, shirt, 0.0022)
    tie(c, shirt, 1.188)
    seam(c, t.t, [(0.0, y) for y in spread(0.888, deep - 0.002, 9)], 0.0022, 0.0022, 'shirtDark')
    for y in (0.915, 0.965, 1.015, 1.065, 1.115, 1.158): button(c, t.t, theta_of(y, 0.011), y, 0.0054, 'brass', 0.0036 if tight else 0.0046)
    flat = 0.0036 if tight else 0.005
    for side in (-1, 1):
        pad(c, t.t, side * theta_of(0.965, 0.092), 0.965, 0.034, 0.0062, flat, 'shirtTrim', sq=6, tilt=side * 7, sides=10)
        if not tight: pad(c, t.t, side * theta_of(1.15, 0.108), 1.15, 0.026, 0.0055, 0.005, 'shirtTrim', sq=6, tilt=side * 7, sides=10)
    a, b = t.t.locate(0, 1.015, 0.011, 0), t.t.locate(0, 0.968, 0.082, 0)
    path = [t.t.point(lerp(a[0], b[0], f), lerp(a[1], b[1], f) - 0.021 * math.sin(math.pi * f), 0.0062) for f in spread(0, 1, 9)]
    skin = t.t.skin(0.2, 0.98)
    tube(c, path, 0.0021, 'gold', skin, 4)
    for i in (2, 4, 6): tube(c, [path[i] - V(0.0045, 0, 0), path[i] + V(0.0045, 0, 0)], 0.0034, 'gold', skin, 5)
    u, v = b[0], b[1] + 0.006
    pad(c, t.t, u, v, 0.0155, 0.0155, flat + 0.0036, 'gold', sq=2, sides=14, rim='brass')
    pad(c, t.t, u, v, 0.0108, 0.0108, flat + 0.0046, 'pearl', sq=2, sides=12)
    seam(c, t.t, [t.t.locate(u, v, x, y) for x, y in ((0, 0), (0, 0.0075))], 0.0011, flat + 0.0056, 'black')
    seam(c, t.t, [t.t.locate(u, v, x, y) for x, y in ((0, 0), (0.0052, 0.001))], 0.0011, flat + 0.0056, 'black')
    if not tight:
        seam(c, t.t, [(math.pi + x, 0.955) for x in spread(-0.55, 0.55, 9)], 0.0085, 0.0038, 'shirtTrim', True)
        pad(c, t.t, math.pi, 0.955, 0.0125, 0.0125, 0.0062, 'brass', sq=5, sides=8)
    marks = crumple([(elbow - 0.03, 3.4, 0.012, 0.006), (elbow + 0.02, 0.2, 0.012, 0.007), (0.1, 0.5, 0.012, 0.005), (full - 0.08, 1.2, 0.013, 0.005)])

    def arm(part, tube_):
        ring = [k * tau / 16 for k in range(16)]
        band(part, Tube(tube_.limb, lambda a, s: 0.0125 - 0.007 * smooth(0.004, -0.034, s)), ring, 0.001, -0.03, 0.0045, 'shirtTrim', inner=-0.012)
        for turn in (0.0, math.pi): button(part, Tube(tube_.limb, lambda a, s: 0.0125), 1.05 + turn, full - 0.016, 0.0058, 'gold', 0.0058)

    def cuff(part, surface, angles):
        base = Tube(surface.limb, lambda a, s: 0.0085)
        band(part, base, angles, full + 0.012, full - 0.042, 0.004, cream, inner=-0.007, soft=0.0026)

    t.sleeves(full - 0.03, lambda a, s: 0.0108 + marks(a, s) + 0.005 * smooth(full - 0.16, full - 0.07, s) - 0.004 * smooth(full - 0.05, full - 0.03, s), slot=cream, step=0.036, dense=((elbow - 0.06, elbow + 0.05, 0.018),), cuff=cuff, detail=arm)
    return c


opening = lambda y: 0.078 + 0.034 * smooth(1.0, 0.5, y) + 0.018 * smooth(1.18, 1.36, y)
hem_y = 0.43


def coat_skin(p):
    if p[1] >= 0.84: return torso_skin(p)
    top = column_skin(V(p[0], max(p[1], 0.745), p[2]))
    drop = max(0.0, legs[0][0][1] - max(p[1], 0.5))
    pair = mix(Limb(-1, 'leg').skin(drop), Limb(1, 'leg').skin(drop), smooth(-0.075, 0.075, p[0]))
    return mix(top, pair, smooth(0.84, 0.64, p[1]))


def sobretudo():
    folds = drape([((0.3, 1.18), (0.2, 1.08), 0.014, 0.004), ((0.32, 0.92), (0.36, 0.6), 0.024, 0.008), ((0.21, 0.72), (0.23, 0.5), 0.022, 0.006)])

    def grow(theta, y): return 0.0245 + 0.006 * smooth(1.05, 0.93, y) + 0.024 * smooth(0.95, 0.45, y) + folds(theta, y) - 0.007 * smooth(1.3, 1.37, y)

    t = Top(False, grow, hem_y=hem_y, step=0.05, open_gap=opening, neck=1.372, cols=34, slot='vest', skin=lambda p: coat_skin(p))
    c, s = t.c, t.t
    deep = lambda y: 0.0003 + 0.0082 * (1 - smooth(0.46, 0.6, y) * smooth(0.98, 0.88, y))
    inner = [[c.add(s.point(theta, y, -deep(y)), s.skin(theta, y)) for theta, y in row] for row in t.uv]
    c.weave(inner[:14], lining, False, lambda p: V(-p[0], 0, -p[2]))
    for k0 in (0, t.cols - 5): c.weave([row[k0:k0 + 6] for row in inner[13:]], lining, False, V(0, 0, -1))
    c.weave([t.ids[0], inner[0]], 'vestTrim', False, V(0, -1, 0))
    for k in (0, t.cols): c.weave([[row[k] for row in t.ids], [row[k] for row in inner]], 'vestTrim', False, V(-1.0 if k == 0 else 1.0, 0, 0.4))
    for side in (-1, 1):
        rows = []
        for y, wide in ((1.0, 0.002), (1.05, 0.03), (1.12, 0.056), (1.19, 0.076), (1.236, 0.086), (1.243, 0.054), (1.272, 0.06), (1.3, 0.07), (1.335, 0.058)):
            g = opening(y)
            rows.append([(side * theta_of(min(1.33, y), g + wide * f - 0.003), y, e) for f, e in ((0.0, -0.004), (0.03, 0.0072), (0.5, 0.0096), (0.96, 0.0072), (1.0, -0.001))])
        c.grid([[s.point(*q) for q in row] for row in rows], [[s.skin(q[0], q[1]) for q in row] for row in rows], velvet, False, V(0, 0, 1))
        for y in (0.965, 0.885, 0.805):
            for x in (0.112, 0.162): button(c, s, side * theta_of(y, x), y, 0.0088, 'brass', 0.0062)
        pad(c, s, side * theta_of(0.8, 0.205), 0.775, 0.047, 0.019, 0.0062, 'vestTrim', sq=6, tilt=side * -5, sides=12)
    collar(c, s, velvet, gap=0.66, fall=0.062, tip=0.062, lift=0.011, crest=0.004, under='wineDark', wide=0.006, columns=18)
    u = theta_of(1.2, 0.168)
    pad(c, s, u, 1.16, 0.029, 0.0062, 0.0052, 'vestTrim', sq=6, tilt=6, sides=10)
    for x, tall in ((-0.014, 0.017), (0.0, 0.025), (0.013, 0.018)):
        a, b = s.locate(u, 1.164, x, tall * 0.42)
        pad(c, s, a, b, 0.0088, tall * 0.62, 0.0046, cream, sq=1.5, sides=6, tilt=x * -900)
    seam(c, s, [(math.pi, y) for y in spread(0.445, 0.93, 11)], 0.0045, 0.0034, 'vestTrim', True)
    seam(c, s, [(math.pi, y) for y in spread(1.0, 1.32, 7)], 0.0026, 0.0024, 'vestTrim')
    seam(c, s, [(math.pi + x, 0.965) for x in spread(-0.62, 0.62, 11)], 0.0165, 0.0062, 'vestTrim', True)
    for x in (-0.5, 0.5): button(c, s, math.pi + x, 0.965, 0.0085, 'brass', 0.0105)
    marks = crumple([(elbow - 0.04, 3.4, 0.013, 0.007), (elbow + 0.01, 0.2, 0.013, 0.008), (0.1, 0.5, 0.014, 0.004)])

    def cuff(part, surface, angles):
        band(part, surface, angles, full - 0.012, full - 0.082, 0.0055, 'vestTrim', inner=-0.012, soft=0.003)
        for y in (full - 0.028, full - 0.05): button(part, surface, math.pi * 0.72, y, 0.0062, 'brass', 0.0088)
        inside = [[part.add(surface.point(a, v, e), surface.skin(a, v)) for a in angles] for v, e in ((full - 0.012, -0.011), (full - 0.06, -0.013))]
        part.weave(inside, lining, True, lambda p: V(surface.limb.frame(full - 0.03)[0][0] - p[0], 0, -p[2]))

    t.sleeves(full - 0.02, lambda a, v: 0.0225 + marks(a, v) + 0.0015 * smooth(elbow, full, v), slot='vest', sides=15, step=0.045, dense=((elbow - 0.06, elbow + 0.05, 0.02),), cuff=cuff)
    return c


def calca():
    end = B.ground - 0.066
    knee = B.knee
    marks = crumple([(knee - 0.02, math.pi, 0.013, 0.005), (knee + 0.025, math.pi, 0.013, 0.004), (end - 0.045, 0.2, 0.012, 0.007)])

    def leg(a, s):
        crease = 0.007 * (bell(wrap(a), 0.0, 0.16) + bell(abs(wrap(a)), math.pi, 0.16)) * smooth(0.03, 0.12, s)
        return 0.0098 + 0.0135 * smooth(knee, end, s) + crease + marks(a, s)

    b = B.Bottom(lambda a, y: 0.0085 + 0.004 * bell(abs(wrap(a)), 0.55, 0.06) * smooth(0.93, 0.9, y), end=end, leg_grow=leg, step=0.048, dense=((knee - 0.05, knee + 0.05, 0.02), (end - 0.075, end, 0.018)), mapped=True)
    b.belt('polishedShoe', 0.934, 0.962, buckle='gold', loops='pantsTrim', height=0.004)
    b.fly('pantsDark')
    for side in (-1, 1):
        seam(b.c, b.t, [(theta_of(y, side * lerp(0.135, 0.178, f)), y) for f, y in zip(spread(0, 1, 5), spread(0.925, 0.845, 5))], 0.0026, 0.0026, 'pantsDark')
        pad(b.c, b.t, math.pi - side * 0.6, 0.872, 0.04, 0.0055, 0.0036, 'pantsDark', sq=6)
        button(b.c, b.t, math.pi - side * 0.6, 0.858, 0.0055, 'pantsDark', 0.004)
    b.side_seam('pantsTrim', end - 0.04)
    b.each(lambda tube_, side: band(b.c, tube_, b.ring(), end + 0.003, end - 0.034, 0.0048, 'pantsTrim', inner=-0.012, soft=0.003))
    for tube_ in b.legs:
        rows = [[tube_.point(a, s, e) for a in b.ring()] for s, e in ((end - 0.003, -0.0105), (end - 0.05, -0.024))]
        b.c.grid(rows, [[tube_.skin(a, end) for a in b.ring()]] * 2, 'pantsDark', True, lambda p, side=tube_.limb.side: V(0.135 * side - p[0], 0, -p[2]))
    return b.c, 21


def split(mesh, field):
    p, n, uv, w, tris = list(mesh.p), list(mesh.n), list(mesh.uv), list(mesh.w), []
    level = [field(q) for q in p]
    made = {}

    def mid(a, b):
        key = (min(a, b), max(a, b))
        if key not in made:
            t = level[a] / (level[a] - level[b])
            made[key] = len(p)
            p.append(lerp(p[a], p[b], t))
            n.append(unit(lerp(n[a], n[b], t)))
            uv.append(uv[a])
            w.append(mix(w[a], w[b], t))
            level.append(0.0)
        return made[key]

    for tri in mesh.tris:
        tri = [int(i) for i in tri]
        signs = [level[i] > 1e-7 for i in tri]
        if all(signs) or not any(signs):
            tris.append(tri)
            continue
        odd = next(i for i in range(3) if signs[i] != signs[(i + 1) % 3] and signs[i] != signs[(i + 2) % 3])
        a, b, c = tri[odd], tri[(odd + 1) % 3], tri[(odd + 2) % 3]
        d, e = mid(a, b), mid(a, c)
        tris += [[a, d, e], [d, b, c], [d, c, e]]
    return K.Mesh(np.array(p), np.array(n), np.array(uv), w, np.array(tris, dtype=int))


def two_tone():
    _, pieces = K.read_library()
    mesh = K.piece_mesh(pieces[shoeGroup, 5])
    middle = 0.1355
    toe = lambda q: q[2] - 0.146 + 5.0 * (abs(q[0]) - middle) ** 2
    heel = lambda q: -0.018 - q[2] - 0.35 * (q[1] - 0.05)
    for field in (toe, heel): mesh = split(mesh, field)
    dark = K.palette_uv(K.slots['polishedShoe'])
    slot = np.rint((mesh.uv[:, 1] * 768 - 388) / 8).astype(int) * 16 + np.rint((mesh.uv[:, 0] * 1024 - 900) / 8).astype(int)
    p, n, uv, w, tris, seen = [], [], [], [], [], {}
    pale = K.palette_uv(K.slots[cream])
    for tri in mesh.tris:
        m = mesh.p[tri].mean(0)
        tone = slot[tri[0]]
        spot = K.palette_uv(int(tone)) if tone != K.slots['polishedShoe'] else pale if toe(m) < 0 and heel(m) < 0 and 0.02 < m[1] < 0.112 else dark
        row = []
        for i in tri:
            key = (int(i), spot)
            if key not in seen:
                seen[key] = len(p)
                p.append(mesh.p[i]), n.append(mesh.n[i]), uv.append(spot), w.append(mesh.w[i])
            row.append(seen[key])
        tris.append(row)
    return K.Mesh(np.array(p), np.array(n), np.array(uv), w, np.array(tris, dtype=int))


def manga_camisa():
    folds = wrinkles([(0.12, 0.012, 0.005, 1.0), (0.17, 0.012, 0.004, 4.0), (0.3, 0.013, 0.006, 0.5), (0.35, 0.013, 0.006, 3.2)])
    c, s = sleeve(lambda a, d: 0.0062 + 0.004 * smooth(0.085, 0.13, d) + folds(a, d), 0.062, slot=cream)
    wrap_band(c, s, 0.036, 0.088, 0.004, cream)
    for d in (0.0395, 0.0845): wrap_band(c, s, d - 0.001, d + 0.001, 0.0049, creamShade)
    button(c, s, 0.7, 0.05, 0.0062, 'gold', 0.0072)
    button(c, s, 0.7, 0.05, 0.0034, velvet, 0.0084)
    return c


def manga_sobretudo():
    folds = wrinkles([(0.2, 0.014, 0.005, 1.0), (0.3, 0.013, 0.006, 0.5), (0.35, 0.013, 0.006, 3.2)])
    c, s = sleeve(lambda a, d: 0.0158 + folds(a, d), 0.062, slot='vest')
    wrap_band(c, s, 0.056, 0.128, 0.0052, 'vestTrim')
    for d in (0.072, 0.092, 0.112): button(c, s, 0.75, d, 0.0058, 'brass', 0.0084)
    angles = [k * tau / 18 for k in range(18)]
    funnel = [[c.add(s.point(a, 0.0565, -0.009), {0: 1.0}) for a in angles], [c.add(s.point(a, 0.1, -0.0145), {0: 1.0}) for a in angles]]
    c.weave(funnel, lining, True, lambda p: s.frame(0.08)[0] - p)
    return c


shirts = {24: ('camisa_mafia', camisa, manga_camisa)}
vests = {18: ('sobretudo_mafia', sobretudo, manga_sobretudo)}
pants = {21: ('calca_mafia', calca)}
coatView = 40
shoeGroup = 49
B.pieces['calca_mafia'] = calca
tints = {'camisa_mafia': suit, 'calca_mafia': suit, 'sobretudo_mafia': coat}
