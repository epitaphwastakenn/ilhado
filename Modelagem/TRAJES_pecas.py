import math, os, re
import numpy as np
import CORPO_kit as K
import CORPO_calcas as B
from CORPO_corte import *
from CORPO_camisas import Top, rib_cuff, fold_cuff, zipper, full, elbow
from CORPO_coletes import Lifted, magazine, radio, panel, webbing
from CORPO_mangas import Forearm, sleeve, wrap_band, wrinkles, wrist, elbow_way

folder = os.path.join(K.scripts, 'Player')
fresh = dict(arcaneLume=(110, 236, 250), arcaneLumeDeep=(46, 150, 214), mineLamp=(255, 206, 120), arcaneLining=(20, 24, 46), mineGray=(92, 96, 104), mineGrayDark=(62, 65, 72))
for i, name in enumerate(fresh): K.slots[name] = 6 + i
head = open(os.path.join(folder, 'CharacterLookHeadgear.cs'), encoding='utf8').read()
outfit = open(os.path.join(folder, 'CharacterLookOutfits.cs'), encoding='utf8').read()
for key, value in re.findall(r'public const int (\w+) = (\d+);', head): K.slots[key] = int(value)
for key, value in re.findall(r'public const int (\w+) = firstOutfit \+ (\d+);', outfit): K.slots[key] = 128 + int(value)
headTones = [tuple(map(int, c)) for c in re.findall(r'Color32\((\d+), (\d+), (\d+)', head)]
outfitTones = [tuple(map(int, c)) for c in re.findall(r'Color32\((\d+), (\d+), (\d+)', outfit)]


def table(**tints):
    out = K.fill_slots(**{k: v for k, v in tints.items() if k != 'hat'})
    for i, c in enumerate(headTones): out[114 + i] = c
    for i, c in enumerate(outfitTones): out[128 + i] = c
    for i, c in enumerate(fresh.values()): out[6 + i] = c
    if 'hat' in tints: out[26], out[27] = tints['hat'], K.shade(tints['hat'], 0.76)
    return out


night, burnt, gray, leather = K.palette['CastleRoofDark'], K.palette['BruteDark'], K.palette['SteelGrayDark'], K.palette['Leather']
runes = [
    [(0.5, 0, 0.5, 1), (0.5, 1, 0.95, 0.65), (0.5, 0.62, 0.95, 0.3)],
    [(0.1, 0, 0.5, 1), (0.5, 1, 0.9, 0), (0.28, 0.42, 0.72, 0.42)],
    [(0.5, 0, 0.5, 1), (0.1, 0.75, 0.9, 0.25), (0.1, 0.25, 0.9, 0.75)],
    [(0.15, 0, 0.15, 1), (0.85, 0, 0.85, 1), (0.15, 0.7, 0.85, 0.3)],
    [(0.5, 0, 0.05, 0.5), (0.05, 0.5, 0.5, 1), (0.5, 1, 0.95, 0.5), (0.95, 0.5, 0.5, 0)],
    [(0.5, 0, 0.5, 0.6), (0.5, 0.6, 0.1, 1), (0.5, 0.6, 0.9, 1)]
]


def rune(c, surface, u, v, size, which, height, slot='arcaneLume', bold=0.13):
    for ax, ay, bx, by in runes[which % len(runes)]:
        a, b = (surface.locate(u, v, (x - 0.5) * size * 1.25, (y - 0.5) * 2 * size) for x, y in ((ax, ay), (bx, by)))
        p, q = surface.point(*a, height), surface.point(*b, height)
        d = unit(q - p)
        n = surface.normal(*a)
        s = np.cross(d, n) * size * bold
        p, q = p - d * size * bold, q + d * size * bold
        ids = [c.add(x, surface.skin(*a)) for x in (p - s, p + s, q + s, q - s)]
        c.quad(*ids, slot, n)


def gem(c, center, tall, wide, slot, skin, up=V(0, 1, 0), sides=6, low=0.6, light=None):
    side = unit(np.cross(up, V(0.2, 0.1, 1)))
    front_ = np.cross(side, up)
    ring = [c.add(center + (side * math.cos(k * tau / sides) + front_ * math.sin(k * tau / sides)) * wide, skin) for k in range(sides)]
    tips = [c.add(center + up * tall * 0.4, skin), c.add(center - up * tall * low, skin)]
    for k in range(sides):
        a, b = ring[k], ring[(k + 1) % sides]
        out = (c.p[a] + c.p[b]) / 2 - center
        c.tri(a, b, tips[0], light if light and k % 2 else slot, out + up * 0.3 * wide)
        c.tri(a, b, tips[1], slot if k % 2 else (light or slot), out - up * 0.3 * wide)


def links(c, points, slot, skin, radius=0.0036):
    for i, p in enumerate(points[:-1]):
        d = unit(points[i + 1] - p)
        side = unit(np.cross(d, V(0.3, 0.2, 1) if i % 2 else V(1, 0.4, 0.1)))
        far = float(np.linalg.norm(points[i + 1] - p)) * 0.62
        loop = [p + d * far * math.cos(k * tau / 6) + side * radius * math.sin(k * tau / 6) for k in range(6)]
        tube(c, loop + [loop[0]], 0.0013, slot, skin, 3, False)


def belled(c, limb, grow, end, slot, lining, trim, start=-0.034, sides=20, step=0.03, trimmed=0.034, detail=None):
    part = Cloth()
    shape = Tube(limb, lambda a, s: grow(a, s) - 0.007 * smooth(0.004, start, s))
    angles = [k * tau / sides for k in range(sides)]
    levels = [start, start * 0.4] + rows_between(0.0, end - trimmed, step, ((elbow - 0.08, elbow + 0.06, 0.017),))
    out = lambda p: p - V(*arms[min(range(len(arms)), key=lambda i: abs(arms[i][0][1] - p[1]) + (0.05 if i < 2 and p[0] > 0.3 else 0))][0])
    ids = part.grid([[shape.point(a, s) for a in angles] for s in levels], [[shape.skin(a, s) for a in angles] for s in levels], slot, True, out)
    edge = []
    for s, extra in ((end - trimmed, 0.0035), (end - 0.004, 0.0045), (end, 0.001), (end - 0.002, -0.003)): edge.append([part.add(shape.point(a, s, extra), shape.skin(a, s)) for a in angles])
    part.weave([ids[-1]] + edge[:3], trim, True, out)
    funnel = [edge[2], edge[3]]
    for f in (0.35, 0.7, 1.0):
        s = lerp(end - 0.002, end - 0.062, f)
        funnel.append([part.add(lerp(shape.point(a, s, -0.003), limb.point(s, a, 0.0035), f), shape.skin(a, s)) for a in angles])
    part.weave(funnel, lining, True, lambda p: V(0, -1, 0))
    if detail: detail(part, shape)
    c.append(part)
    c.append(part, True)
    return shape


def manto(tight):
    folds = drape([((0.29, 1.19), (0.15, 1.1), 0.014, 0.007), ((0.12, 0.93), (0.17, 0.72), 0.018, 0.006), ((0.33, 0.95), (0.37, 0.7), 0.02, 0.008)])
    hem_y = 0.4

    def grow(theta, y): return 0.0165 + 0.026 * smooth(0.98, 0.46, y) + folds(theta, y) + 0.011 * math.cos(11 * theta + 0.4) * smooth(0.93, 0.52, y)

    opening = lambda y: 0.02 + 0.085 * smooth(0.94, 0.44, y) + 0.052 * smooth(1.1, 1.37, y)
    t = Top(tight, grow, hem_y=hem_y, step=0.046, open_gap=opening, neck=1.37, cols=52)
    c = t.c
    t.edge('arcaneLining', 0.02, 0.004)
    under = [[c.add(t.t.point(theta, y, -0.0075), t.t.skin(theta, y)) for theta, y in row] for row in t.uv[:9]]
    c.weave(under, 'arcaneLining', False, lambda p: V(-p[0], 0, -p[2]))
    inner = Torso(lambda a, y: 0.0075 + 0.0014 * math.cos(18 * a))
    sheet(c, inner, [theta_of(1.05, x) for x in spread(-0.1, 0.1, 7)], [0.83, 0.9, 0.98, 1.06, 1.14, 1.22, 1.3, 1.35, 1.374], 'arcaneLining', 0.0, 0.0)
    band(c, inner, spread(-0.9, 0.9, 13), lambda a: descend(a, 0.028), 1.392, 0.006, 'arcaneLining', closed=False, inner=-0.004)
    seam(c, inner, [(0.0, y) for y in spread(0.86, 1.33, 12)], 0.0055, 0.0034, 'outfitGoldDeep', True)
    levels = rows_between(hem_y + 0.004, 1.355, 0.042)
    for side in (-1, 1):
        rows, skins = [], []
        for y in levels:
            yy = min(1.33, max(0.75, y))
            row = [(side * theta_of(yy, opening(y) - 0.005 + 0.029 * f), y, up) for f, up in ((0.0, -0.005), (0.04, 0.0052), (0.96, 0.0052), (1.0, -0.004))]
            rows.append([t.t.point(*q) for q in row])
            skins.append([t.t.skin(q[0], q[1]) for q in row])
        c.grid(rows, skins, 'outfitGoldDeep', False, V(0, 0, 1))
        for f in (0.2, 0.8): seam(c, t.t, [(side * theta_of(min(1.33, max(0.75, y)), opening(y) - 0.005 + 0.029 * f), y) for y in levels], 0.0021, 0.0072, 'outfitGold')
        for i, y in enumerate((0.47, 0.56, 0.65, 0.74, 0.83)): rune(c, t.t, side * theta_of(max(0.75, y), opening(y) + 0.0098), y, 0.0125, i + (3 if side > 0 else 0), 0.0076, bold=0.16)
    half = lambda y: arc_table(max(0.75, y))[1][-1]
    for low, width, slot, up in ((hem_y + 0.022, 0.012, 'outfitGoldDeep', 0.0042), (hem_y + 0.022, 0.0026, 'outfitGold', 0.0066), (hem_y + 0.045, 0.0024, 'outfitGoldDeep', 0.0034)):
        path = [(theta_of(0.75, u if u <= half(low) else u - 2 * half(low)), low) for u in spread(opening(low) + 0.03, 2 * half(low) - opening(low) - 0.03, 60)]
        seam(c, t.t, path, width, up, slot, width > 0.01)
    for i, theta in enumerate((0.95, 1.5, 2.05, 2.6, -0.95, -1.5, -2.05, -2.6, math.pi)): rune(c, t.t, theta, hem_y + 0.083, 0.0165, i, 0.003, 'arcaneLumeDeep' if i % 2 else 'arcaneLume')
    marks = crumple([(elbow - 0.05, 3.4, 0.013, 0.007), (elbow, 0.3, 0.013, 0.008), (0.12, 0.5, 0.014, 0.006)])
    flare = lambda a, s: 0.0165 + marks(a, s) + smooth(elbow - 0.03, full, s) ** 1.2 * (0.02 + 0.085 * max(0.0, math.cos(wrap(a - math.pi))) ** 0.8)

    def arm(part, tube_):
        ring_seam(part, tube_, [k * tau / 20 for k in range(20)], full - 0.066, 0.0024, 0.0034, 'outfitGoldDeep')
        for k, a in enumerate((1.05, 1.6, 2.15)): rune(part, tube_, a, full - 0.088, 0.0125, k + 2, 0.003)

    belled(c, Limb(1, 'arm'), flare, full - 0.012, 'shirt', 'arcaneLining', 'outfitGoldDeep', detail=arm)
    lift = 0.0045 if tight else 0.006
    stole = Torso(lambda a, y: max(t.t.grow(a, y), 0.0105 if tight and y > 0.98 else 0.0195) + lift)
    for side in (-1, 1):
        strap(c, t.t, 0.076, 0.146, 1.25, 1.348, lift + 0.002, 'outfitRoyalDeep', side, 16, 3, 0.0, rim='outfitGold')
        center = lambda y: opening(y) + 0.066 if y < 1.0 else lerp(opening(0.99) + 0.066, 0.111, smooth(1.0, 1.24, y))
        ys = rows_between(0.6, 1.262, 0.046)
        rows, skins = [], []
        for y in ys:
            yy = min(1.33, max(0.75, y))
            wide = 0.034 + 0.005 * smooth(0.8, 0.6, y)
            row = [(side * theta_of(yy, center(y) + wide * f), y, up) for f, up in ((-1.0, -0.008), (-0.99, 0.0), (-0.86, 0.0015), (0.86, 0.0015), (0.99, 0.0), (1.0, -0.008))]
            rows.append([stole.point(*q) for q in row])
            skins.append([stole.skin(q[0], q[1]) for q in row])
        c.grid(rows, skins, lambda r, k: 'outfitGold' if k != 2 or r == 0 else 'outfitRoyalDeep', False, V(0, 0, 1))
        for k, f in enumerate(spread(-0.9, 0.9, 7)):
            p = stole.point(side * theta_of(0.75, center(0.6) + 0.039 * f), 0.602, -0.001)
            tube(c, [p, p - V(0, 0.026, 0)], [0.0034, 0.0042], 'outfitGold' if k % 2 else 'outfitGoldDeep', stole.skin(side * 0.3, 0.6), 5)
        for i, y in enumerate((0.665, 0.735, 0.805)): rune(c, stole, side * theta_of(max(0.75, y), center(y)), y, 0.019, i * 2 + (0 if side > 0 else 1), 0.0038)
        if not tight:
            for i, y in enumerate((1.09, 1.165)): rune(c, stole, side * theta_of(y, center(y)), y, 0.0155, i + 4, 0.0038, 'arcaneLumeDeep')
    sheet(c, t.t, [math.pi + a for a in spread(-0.8, 0.8, 11)], [lambda theta, f=f: lerp(1.25 - 0.15 * (1 - abs(theta - math.pi) / 0.8), 1.352, f) for f in (0.0, 0.25, 0.5, 0.75, 1.0)], 'outfitRoyalDeep', lift + 0.0035, 0.011, 'outfitGold')
    tip = Lifted(t.t, lift + 0.0035)
    for side in (-1, 1): seam(c, tip, [(math.pi + side * a, 1.25 - 0.15 * (1 - a / 0.8) + 0.008) for a in spread(0, 0.79, 8)], 0.0045, 0.0032, 'outfitGold', True)
    p = tip.point(math.pi, 1.1, 0.0)
    tube(c, [p, p - V(0, 0.012, 0), p - V(0, 0.05, 0)], [0.006, 0.0085, 0.0105], 'outfitGold', t.t.skin(math.pi, 1.09), 7)
    seam(c, t.t, [(math.pi, y) for y in spread(0.43, 0.96, 14)], 0.0065, 0.0036, 'outfitGoldDeep', True)
    for i, y in enumerate((0.56, 0.68, 0.8)):
        for side in (-1, 1): rune(c, t.t, math.pi + side * 0.2, y, 0.0135, i + (2 if side > 0 else 0), 0.003, 'arcaneLumeDeep')
    if not tight:
        star = Lifted(t.t, lift + 0.0035)
        pad(c, star, math.pi, 1.24, 0.03, 0.03, 0.0035, 'outfitGoldDeep', sq=2, sides=18)
        pad(c, star, math.pi, 1.24, 0.023, 0.023, 0.0048, 'outfitRoyalDeep', sq=2, sides=18)
        rune(c, star, math.pi, 1.24, 0.0165, 2, 0.0062)
    collar(c, t.t, 'outfitGoldDeep', gap=0.4, fall=0.036, tip=0.04, lift=0.0125, crest=0.006, under='arcaneLining', wide=0.003)
    p = inner.point(0, 1.3, 0.008)
    if not tight:
        pad(c, inner, 0, 1.3, 0.014, 0.017, 0.007, 'outfitGold', sq=2, sides=12)
        gem(c, p + V(0, 0, 0.004), 0.018, 0.0085, 'arcaneLume', inner.skin(0, 1.3), light='arcaneLumeDeep')
    return c


def emblem(c, surface, u, v, size, height, disk, ink):
    pad(c, surface, u, v, size, size, height, disk, sq=2, sides=16)
    for x in (-0.55, 0.0, 0.55):
        path = [surface.locate(u, v, x * size * math.sqrt(max(0.0, 1 - f * f)) * 1.35, f * size * 0.9) for f in spread(-1, 1, 7)]
        seam(c, surface, path, size * 0.09, height + 0.002, ink)
    seam(c, surface, [surface.locate(u, v, f * size * 0.94, 0) for f in spread(-1, 1, 6)], size * 0.11, height + 0.0026, ink)


def camisa(tight):
    folds = drape([((0.29, 1.18), (0.14, 1.09), 0.013, 0.0065), ((0.27, 1.05), (0.13, 0.965), 0.013, 0.0065), ((0.5, 1.19), (0.37, 1.05), 0.014, 0.006)])

    def grow(theta, y): return 0.0125 + 0.012 * bell(y, 0.955, 0.05) - 0.002 * smooth(0.91, 0.87, y) + folds(theta, y)

    t = Top(tight, grow, hem_y=0.868, step=0.034, neck=1.37)
    c = t.c
    t.edge('shirtDark', 0.016, 0.002)
    t.stitch(0.886, 'shirtDark')
    marks = crumple([(elbow - 0.055, 3.4, 0.012, 0.006), (elbow, 0.3, 0.012, 0.007), (0.1, 2.6, 0.012, 0.005), (full - 0.1, 1.2, 0.013, 0.006)])

    def arm(part, tube_):
        ring = [k * tau / 18 for k in range(18)]
        ring_seam(part, tube_, ring, 0.013, 0.003, 0.003, 'shirtDark')
        pad(part, tube_, math.pi, elbow, 0.042, 0.056, 0.0052, 'mineGrayDark', sq=3.4, sides=14)
        for y in (-0.018, 0.018): seam(part, tube_, [tube_.locate(math.pi, elbow, x, y) for x in spread(-0.028, 0.028, 5)], 0.002, 0.0068, 'mineGray')
        band(part, tube_, ring, full - 0.105, full - 0.128, 0.0035, 'reflective', inner=-0.006)
        button(part, tube_, math.pi * 0.72, full - 0.032, 0.0055, 'brass', 0.0095)

    grow_arm = lambda a, s: 0.0125 + marks(a, s) + 0.004 * smooth(full - 0.2, full - 0.06, s)
    t.sleeves(full - 0.004, grow_arm, step=0.03, dense=((elbow - 0.08, elbow + 0.06, 0.016),), cuff=fold_cuff(full - 0.056, full + 0.002, 0.006, 'mineGrayDark'), detail=arm)
    left = Tube(Limb(-1, 'arm'), grow_arm)
    ring = [k * tau / 18 for k in range(18)]
    band(c, left, ring, 0.185, 0.105, 0.0055, 'mineGrayDark', inner=-0.006, soft=0.004)
    for s in (0.112, 0.178): band(c, left, ring, s + 0.0035, s - 0.0035, 0.0072, 'outfitGold', inner=0.0)
    emblem(c, left, math.pi / 2, 0.145, 0.024, 0.0076, 'outfitGold', 'mineGrayDark')
    for side in (-1, 1):
        strap(c, t.t, 0.082, 0.182, 1.262, 1.255, 0.0048, 'mineGrayDark', side, 14, 3, 0.0)
        if not tight:
            pocket(c, t.t, side * 0.62, 1.165, 0.042, 0.042, 0.0085, 'shirt', 'mineGrayDark', 'brass')
            strap(c, t.t, 0.108, 0.136, 1.31, 1.31, 0.0095, 'shirtDark', side, 8, 2, 0.0)
    for a, b in ((0.2, 2.94), (-2.94, -0.2)):
        for y, w, h, slot in ((1.06, 0.017, 0.0034, 'mineGrayDark'), (1.06, 0.0105, 0.0048, 'reflective')): seam(c, t.t, [(theta_of(y, arc_of(y, lerp(a, b, f))), y) for f in spread(0, 1, 22)], w, h, slot, True)
    seam(c, t.t, [(math.pi + a, 1.06) for a in spread(-0.22, 0.22, 5)], 0.0105, 0.0048, 'reflective', True)
    ys = spread(0.885, 1.335, 12)
    seam(c, t.t, [(0.0, y) for y in ys], 0.0155, 0.0036, 'shirtTrim', True)
    for y in (0.93, 1.0, 1.12, 1.19, 1.26): button(c, t.t, 0.0, y, 0.0062, 'brass', 0.0066)
    collar(c, t.t, 'shirtTrim', gap=0.17, fall=0.044, tip=0.074, lift=0.0105, under='shirtDark')
    if not tight:
        for x, slot, tall in ((-0.014, 'outfitGold', 0.016), (0.001, 'metalLight', 0.013)):
            u, v = t.t.locate(0.62, 1.215, x, 0)
            p = t.t.point(u, v, 0.007)
            tube(c, [p - V(0, 0.012, 0), p + V(0, tall, 0)], [0.0036, 0.0036], slot, t.t.skin(u, v), 6)
        emblem(c, Lifted(t.t, 0.0), math.pi, 1.2, 0.055, 0.004, 'mineGrayDark', 'outfitGold')
    seam(c, t.t, [(math.pi + a, 1.282) for a in spread(-1.05, 1.05, 13)], 0.0028, 0.0026, 'shirtDark')
    return c


def flask(c, surface, u, v, tall, wide, liquid, lift=0.012):
    p, n, up, across = frame_at(surface, u, v)
    skin = surface.skin(u, v)
    q = p + n * (lift + wide)
    steps = [(-tall, wide * 0.55), (-tall * 0.93, wide * 0.92), (-tall * 0.2, wide), (tall * 0.1, wide * 0.82), (tall * 0.3, wide * 0.42), (tall * 0.52, wide * 0.4), (tall * 0.56, wide * 0.58), (tall * 0.64, wide * 0.55)]
    ids = tube(c, [q + up * a for a, _ in steps[:4]], [r for _, r in steps[:4]], liquid, skin, 9)
    tube(c, [q + up * a for a, _ in steps[3:]], [r for _, r in steps[3:]], 'glass', skin, 9)
    tube(c, [q + up * tall * 0.64, q + up * tall * 0.86], [wide * 0.42, wide * 0.5], 'gearCoyote', skin, 7)
    tube(c, [q + up * tall * a for a in (-0.42, -0.18)], [wide * 1.14, wide * 1.14], 'leatherDark', skin, 9, False)
    box(c, p + n * (lift * 0.6) + up * (-tall * 0.3), (wide * 0.7, tall * 0.3, lift), 'leatherDark', skin, np.array([across, up, n]), sides=8)


def cinto():
    c = Cloth()
    base = Torso(lambda a, y: 0.0175 + 0.003 * smooth(0.99, 0.95, y))
    low, high = 0.978, 1.04
    band(c, base, even(1.0, 52), low, high, 0.0075, 'vest', inner=-0.01, soft=0.004)
    for y in (low + 0.0075, high - 0.0075): ring_seam(c, base, even(1.0, 52), y, 0.0028, 0.0092, 'outfitGoldDeep')
    top = Lifted(base, 0.0075)
    pad(c, top, 0, 1.009, 0.042, 0.038, 0.006, 'outfitGoldDeep', sq=2.2, sides=20)
    pad(c, top, 0, 1.009, 0.033, 0.029, 0.0095, 'outfitGold', sq=2.2, sides=20)
    pad(c, top, 0, 1.009, 0.022, 0.02, 0.0108, 'arcaneLining', sq=2, sides=16)
    rune(c, top, 0, 1.009, 0.0135, 4, 0.0125, bold=0.15)
    sag = lambda theta: 0.962 - 0.036 * math.sin(theta * 1.0) ** 2 * (1 if theta > 0 else 0.35) - 0.006
    loose = Torso(lambda a, y: 0.0265 + 0.01 * smooth(0.97, 0.9, y))
    path = [(theta, sag(theta)) for theta in even(0.95, 48)]
    seam(c, loose, path + [path[0]], 0.0125, 0.0065, 'vestTrim', True)
    seam(c, loose, path + [path[0]], 0.0028, 0.0082, 'outfitGoldDeep')
    for theta in (0.62, -0.95, 2.2, -2.2): pad(c, loose, theta, sag(theta), 0.0062, 0.018, 0.009, 'brass', sq=5, sides=8)
    for k, (x, tall, liquid) in enumerate(((-0.075, 0.037, 'arcaneLume'), (-0.112, 0.032, 'outfitPlum'), (-0.147, 0.037, 'arcaneLumeDeep'))): flask(c, top, theta_of(1.0, x), 1.0, tall, 0.0145, liquid, 0.006)
    hip = Torso(lambda a, y: 0.036 + 0.012 * smooth(0.95, 0.86, y))
    u, v = theta_of(0.88, 0.205), 0.868
    p, n, up, across = frame_at(hip, u, v)
    skin = mix(hip.skin(u, 0.96), hip.skin(u, 0.9), 0.5)
    turn = np.array([across, up, n])
    box(c, p, (0.034, 0.045, 0.0165), 'outfitCrimsonDeep', skin, turn, sq=9)
    box(c, p + across * 0.0035, (0.0325, 0.0425, 0.0125), 'paper', skin, turn, sq=9)
    for s in (-1, 1):
        for x in (-0.026, 0.026):
            for y in (-0.036, 0.036): box(c, p + across * x + up * y + n * 0.0155 * s, (0.0085, 0.0095, 0.0025), 'outfitGold', skin, turn, sq=5, sides=8)
    box(c, p + across * 0.031 + n * 0.0, (0.0055, 0.011, 0.0185), 'brass', skin, turn, sq=5, sides=8)
    box(c, p + n * 0.0155, (0.0145, 0.018, 0.0022), 'outfitGoldDeep', skin, turn, sq=2.2, sides=12)
    gem(c, p + n * 0.0185, 0.019, 0.0085, 'arcaneLume', skin, up, light='arcaneLumeDeep', low=0.45)
    for x in (-0.024, 0.024):
        a = p + across * x + up * 0.044
        b = loose.point(theta_of(0.93, 0.205 + x * 1.3), sag(theta_of(0.93, 0.205)) - 0.006, 0.006)
        links(c, [lerp(a, b, f) for f in spread(0, 1, 5)], 'gold', skin, 0.0042)
    u = theta_of(0.93, -0.19)
    start = loose.point(u, sag(u) - 0.004, 0.008)
    skin = mix(loose.skin(u, 0.95), loose.skin(u, 0.88), 0.4)
    end = start + V(-0.004, -0.05, 0.006)
    links(c, [lerp(start, end, f) for f in spread(0, 1, 5)], 'gold', skin, 0.004)
    tube(c, [end + V(0, 0.004, 0), end - V(0, 0.009, 0)], [0.0065, 0.0125], 'outfitGold', skin, 7)
    gem(c, end - V(0, 0.026, 0), 0.052, 0.0135, 'arcaneLume', skin, light='arcaneLumeDeep')
    pocket(c, Lifted(base, 0.004), math.pi + 0.42, 0.995, 0.044, 0.042, 0.026, 'vest', 'vestTrim', 'outfitGold', bulge=0.004)
    pocket(c, Lifted(base, 0.004), math.pi - 0.42, 0.995, 0.044, 0.042, 0.026, 'vest', 'vestTrim', 'outfitGold', bulge=0.004)
    tube(c, [top.point(math.pi + a, 1.008, 0.018) for a in spread(-0.17, 0.17, 6)], [0.0175] * 6, 'paper', top.skin(math.pi, 1.0), 9)
    for a in (-0.1, 0.1): pad(c, top, math.pi + a, 1.008, 0.006, 0.026, 0.038, 'leatherDark', sq=5, sides=8)
    return c


def sash(c, surface, side, lift, slot, rim, width=0.0255, shells=8):
    inner, outer = 0.112 - width, 0.112 + width
    front_y, back_y = 1.262, 1.268
    strap(c, surface, inner, outer, front_y, back_y, 0.0062, slot, side, 16, 2, lift, rim=rim)
    on = Lifted(surface, lift)
    end_x = -0.172
    for behind in (False, True):
        top_y = (back_y if behind else front_y) + 0.012
        path = []
        for f in spread(0, 1, 17):
            y = lerp(top_y, 0.985, f)
            x = lerp(0.112, end_x, f ** 0.94)
            theta = side * theta_of(y, x)
            path.append((math.pi - theta if behind else theta, y))
        seam(c, on, path, width, 0.0062, slot, True)
        points = [on.point(*q) for q in path]
        for s in (-1, 1):
            edge = []
            for i, q in enumerate(path):
                d = unit(points[min(i + 1, 16)] - points[max(i - 1, 0)])
                n = on.normal(*q)
                k = np.cross(d, n) * s * (width * 0.78)
                edge.append(on.locate(q[0], q[1], float(k @ np.cross(n, unit(V(0, 1, 0) - n * n[1]))) * (1 if True else 0), k[1]))
            seam(c, on, edge, 0.0024, 0.0076, rim)
        if behind: continue
        for k in range(shells):
            f = lerp(0.1, 0.93, k / (shells - 1)) * 16
            i = min(15, int(f))
            q = (lerp(path[i][0], path[i + 1][0], f - i), lerp(path[i][1], path[i + 1][1], f - i))
            d = unit(points[i + 1] - points[i])
            n = on.normal(*q)
            across = unit(np.cross(d, n))
            if across[1] < 0: across = -across
            p = on.point(*q, 0.0145)
            skin = on.skin(*q)
            tube(c, [p - across * 0.034, p - across * 0.0305, p - across * 0.0165], [0.0112, 0.0098, 0.0098], 'brass', skin, 8)
            tube(c, [p - across * 0.0165, p + across * 0.0285], [0.0092, 0.0092], 'outfitCrimson', skin, 8)
        rail = [(q[0], q[1]) for q in path[1:16]]
        seam(c, Lifted(on, 0.0185), rail, 0.0075, 0.0068, 'leatherDark', True)


def cartucheira():
    c = Cloth()
    base = Torso(lambda a, y: 0.0155)
    sash(c, base, 1, 0.002, 'vest', 'vestTrim')
    sash(c, base, -1, 0.0105, 'vest', 'vestTrim')
    band(c, base, even(1.0, 52), 0.962, 1.012, 0.0105, 'vest', inner=-0.01, soft=0.004)
    for y in (0.969, 1.005): ring_seam(c, base, even(1.0, 52), y, 0.0024, 0.0122, 'vestTrim')
    waist = Lifted(base, 0.0105)
    pad(c, waist, 0, 0.987, 0.031, 0.029, 0.006, 'mineGrayDark', sq=5, sides=14)
    pad(c, waist, 0, 0.987, 0.022, 0.0195, 0.0085, 'metalLight', sq=5, sides=14)
    for side in (-1, 1):
        for x in (0.077, 0.123):
            theta = side * theta_of(0.99, x)
            pad(c, waist, theta, 0.972, 0.0195, 0.036, 0.024, 'mineGrayDark', sq=5, bevel=0.8)
            p, n, up, across = frame_at(waist, theta, 1.004)
            turn = np.array([across, up, n])
            skin = waist.skin(theta, 1.0)
            box(c, p + n * 0.0125 + up * 0.014, (0.0145, 0.022, 0.0088), 'gearDark', skin, turn, sq=6, sides=10)
            box(c, p + n * 0.0125 + up * 0.0365, (0.0158, 0.0048, 0.0102), 'orange', skin, turn, sq=6, sides=10)
        pocket(c, Lifted(waist, -0.004), side * (math.pi / 2 + 0.2), 0.978, 0.042, 0.046, 0.026, 'vest', 'vestTrim', 'brass', bulge=0.003)
    chest = Lifted(base, 0.0165)
    u, v = theta_of(1.155, 0.0), 1.142
    pad(c, chest, u, v, 0.031, 0.046, 0.0135, 'mineGrayDark', sq=5, sides=14)
    p, n, up, across = frame_at(chest, u, v)
    turn = np.array([across, up, n])
    skin = chest.skin(u, v)
    for x in (-0.0135, 0.0135):
        box(c, p + n * 0.0185 + across * x + up * 0.012, (0.0115, 0.042, 0.0095), 'gearDark', skin, turn, sq=6, sides=10)
        for y in (-0.014, 0.004, 0.022): box(c, p + n * 0.0275 + across * x + up * y, (0.0085, 0.0024, 0.0016), 'mineGray', skin, turn, sides=8)
        tube(c, [p + n * 0.0185 + across * x + up * a for a in (0.054, 0.063, 0.069)], [0.0062, 0.0062, 0.002], 'brass', skin, 7)
    pad(c, chest, u, v - 0.012, 0.0335, 0.0095, 0.03, 'orange', sq=6, sides=12)
    pocket(c, Lifted(base, 0.006), math.pi, 0.985, 0.085, 0.05, 0.034, 'vest', 'vestTrim', 'brass', bulge=0.004)
    return c


def shaft(c, legs, top_y, grow, slot, trim, straps_=(), cuff=0.034, buckle='brass'):
    for tube_ in legs:
        side = tube_.limb.side
        shape = Tube(tube_.limb, grow)
        ring = [k * tau / 20 for k in range(20)]
        peak = lambda a: 0.7 - top_y - 0.024 * max(0.0, math.cos(a)) ** 2
        rows, skins = [], []
        for f in spread(0, 1, 9):
            rows.append([shape.point(a, lerp(peak(a), 0.7 - 0.2, f)) for a in ring])
            skins.append([shape.skin(a, lerp(peak(a), 0.5, f)) for a in ring])
        axis = lambda p: p - V(tube_.limb.frame(0.7 - p[1])[0][0] * side, p[1], tube_.limb.frame(0.7 - p[1])[0][2])
        ids = c.grid(rows, skins, slot, True, axis)
        inner = [c.add(shape.point(a, peak(a) + 0.006, -0.012), shape.skin(a, peak(a))) for a in ring]
        c.weave([ids[0], inner], slot, True, V(0, 1, 0))
        band(c, shape, ring, lambda a: peak(a) + cuff, lambda a: peak(a) - 0.002, 0.0045, trim, inner=-0.006, soft=0.003)
        for s in straps_:
            band(c, shape, ring, s + 0.0075, s - 0.0075, 0.0042, trim, inner=-0.005)
            pad(c, shape, math.pi / 2 - 0.35, s, 0.0125, 0.0125, 0.0085, buckle, sq=5, sides=10)
            pad(c, shape, math.pi / 2 - 0.35, s, 0.0068, 0.007, 0.0095, trim, sq=5, sides=8)


def calca_arcanista():
    end = 0.7 - 0.3
    knee = B.knee
    marks = crumple([(knee - 0.05, math.pi, 0.012, 0.007), (knee - 0.01, math.pi, 0.012, 0.008), (0.08, 0.2, 0.014, 0.005)])
    leg = lambda a, s: 0.0105 + marks(a, s) + 0.003 * smooth(knee, end, s)
    b = B.Bottom(lambda a, y: 0.0085, end=end, leg_grow=leg, step=0.045, dense=((knee - 0.08, knee + 0.06, 0.02),))
    b.belt('leatherDark', buckle='outfitGold', loops='pantsTrim')
    b.fly('pantsDark')
    b.stripe('outfitGoldDeep', end - 0.02, 0.0085, 0.0028, 0.0, True)
    b.stripe('outfitGold', end - 0.02, 0.0024, 0.005)
    if not B.hidden: b.back_pockets('pants', flap='pantsTrim')
    c = b.c
    for tube_ in b.legs:
        for i, s in enumerate((0.12, 0.165, 0.21)): rune(c, Lifted(tube_, 0.0), 1.02, s, 0.0115, i + (0 if tube_.limb.side > 0 else 3), 0.0032, 'arcaneLumeDeep')
    shin = lambda a, s: 0.0195 + 0.004 * smooth(0.5, 0.42, s) + 0.002 * math.cos(2 * a)
    shaft(c, b.legs, 0.372, shin, 'polishedShoe', 'outfitGoldDeep', (0.7 - 0.27, 0.7 - 0.312), 0.02, 'outfitGold')
    for tube_ in b.legs:
        shape = Tube(tube_.limb, shin)
        rune(c, shape, 0.0, 0.7 - 0.347, 0.0135, 1, 0.0032)
        seam(c, shape, [(math.pi, s) for s in spread(0.352, 0.49, 6)], 0.0035, 0.0028, 'combatDark')
    return c, 19


def calca_artilheiro():
    end = 0.7 - 0.2
    knee = B.knee
    marks = crumple([(knee - 0.055, math.pi, 0.012, 0.007), (knee - 0.012, math.pi, 0.012, 0.009), (knee + 0.035, math.pi, 0.012, 0.007), (0.08, 0.2, 0.014, 0.005)])
    leg = lambda a, s: 0.0125 + 0.009 * smooth(knee - 0.04, end - 0.07, s) - 0.006 * smooth(end - 0.05, end, s) + marks(a, s)
    b = B.Bottom(lambda a, y: 0.0105, end=end, leg_grow=leg, step=0.048, dense=((knee - 0.08, knee + 0.07, 0.02),))
    b.belt('leather', buckle='metalLight')
    b.fly('pantsDark')
    if not B.hidden: b.front_pockets('pantsDark')
    b.back_pockets('pants', flap='pantsTrim')
    c = b.c
    right, left = b.legs

    def knees(tube_, side):
        smoothed = Tube(tube_.limb, lambda a, s: 0.0165)
        pad(c, smoothed, 0.0, knee, 0.056, 0.074, 0.0085, 'leatherDark', sq=4, sides=16)
        pad(c, smoothed, 0.0, knee, 0.041, 0.055, 0.0125, 'leather', sq=3.4, sides=16, dome=0.002)
        for y in (-0.02, 0.02): seam(c, smoothed, [smoothed.locate(0.0, knee, x, y) for x in spread(-0.03, 0.03, 5)], 0.0026, 0.0145, 'leatherDark')
        for a in (-1, 1):
            for y in (-0.058, 0.058): button(c, smoothed, *smoothed.locate(0.0, knee, a * 0.045, y), 0.0042, 'brass', 0.0105)

    b.each(knees)
    B.cargo_pocket(c, left, 0.13, 0.054, 0.058, 0.015, 'pants', 'pantsTrim', stud='brass')
    seam(c, left, [left.locate(math.pi / 2, 0.13, 0.03, y) for y in spread(-0.03, 0.055, 5)], 0.0042, 0.0225, 'orange', True)
    for s in (0.088, 0.17): band(c, right, b.ring(18), s + 0.009, s - 0.009, 0.0062, 'leatherDark', inner=-0.01)
    pad(c, right, math.pi / 2, 0.13, 0.044, 0.072, 0.0125, 'leather', sq=4.4, sides=14)
    p, n, up, across = frame_at(right, math.pi / 2, 0.1)
    skin = right.skin(0, 0.12)
    if across[2] < 0: across = -across
    turn = np.array([across, up, n])
    pad(c, right, math.pi / 2, 0.146, 0.03, 0.05, 0.034, 'leatherDark', sq=4, sides=12)
    grip = unit(up * 0.94 - across * 0.34)
    fore = unit(np.cross(grip, n)) if unit(np.cross(grip, n)) @ across > 0 else -unit(np.cross(grip, n))
    box(c, p + n * 0.0225 + up * 0.01, (0.02, 0.0165, 0.0092), 'gearDark', skin, turn, sq=6, sides=10)
    box(c, p + n * 0.0225 + up * 0.038 - across * 0.011, (0.0125, 0.027, 0.0098), 'outfitCaramelDeep', skin, np.array([fore, grip, n]), sq=4, sides=10)
    box(c, p + n * 0.0365 - up * 0.008, (0.0068, 0.026, 0.0024), 'leather', skin, turn, sq=5, sides=8)
    pad(c, right, math.pi / 2, 0.092, 0.006, 0.006, 0.0405, 'brass', sq=2, sides=8, sink=-0.03)
    seam(c, b.t, [(math.pi / 2, y) for y in spread(0.63, 0.93, 7)], 0.011, 0.0085, 'leatherDark', True)
    shaft(c, b.legs, 0.3, lambda a, s: 0.0225, 'leatherDark', 'leather', (0.7 - 0.245,), 0.022, 'metalLight')
    return c, 20


def manga_arcanista():
    c = Cloth()
    folds = wrinkles([(0.2, 0.014, 0.005, 1.0), (0.3, 0.013, 0.006, 0.5), (0.36, 0.013, 0.006, 3.2)])
    wide = lambda a, d: 0.0105 + folds(a, d) + 0.03 * smooth(0.22, 0.05, d) * (0.4 + 0.6 * max(0.0, -math.cos(a)))
    part, s = sleeve(wide, 0.05)
    c = part
    wrap_band(c, s, 0.046, 0.076, 0.0042, 'outfitGoldDeep')
    wrap_band(c, s, 0.058, 0.064, 0.0062, 'outfitGold')
    wrap_band(c, s, 0.09, 0.0935, 0.003, 'outfitGoldDeep')
    angles = [k * tau / 18 for k in range(18)]
    funnel = [[c.add(lerp(s.point(a, 0.05), s.frame(0.05)[0], 0.03), {0: 1.0}) for a in angles], [c.add(Forearm(lambda a, d: 0.002).point(a, 0.1), {0: 1.0}) for a in angles]]
    c.weave(funnel, 'arcaneLining', True, -elbow_way)
    for k, a in enumerate((-0.6, 0.15, 0.9, 1.65)): rune(c, s, a, 0.115, 0.0125, k + 1, 0.0022)
    return c


def manga_artilheiro():
    folds = wrinkles([(0.12, 0.012, 0.005, 1.0), (0.17, 0.012, 0.004, 4.0), (0.3, 0.013, 0.006, 0.5), (0.35, 0.013, 0.006, 3.2)])
    c, s = sleeve(lambda a, d: 0.0065 + 0.005 * smooth(0.09, 0.13, d) + folds(a, d), 0.062)
    wrap_band(c, s, 0.042, 0.092, 0.0045, 'mineGrayDark')
    for d in (0.049, 0.085): wrap_band(c, s, d - 0.0012, d + 0.0012, 0.0058, 'mineGray')
    button(c, s, 0.7, 0.067, 0.0056, 'brass', 0.0072)
    wrap_band(c, s, 0.135, 0.158, 0.0032, 'reflective')
    return c


shirts = {22: ('manto_arcanista', manto, manga_arcanista), 23: ('camisa_artilheiro', camisa, manga_artilheiro)}
vests = {16: ('cinto_arcanista', cinto), 17: ('cartucheira_artilheiro', cartucheira)}
pants = {19: ('calca_arcanista', calca_arcanista), 20: ('calca_artilheiro', calca_artilheiro)}
for name, make in pants.values(): B.pieces[name] = make
tints = {'manto_arcanista': night, 'calca_arcanista': night, 'cinto_arcanista': leather, 'camisa_artilheiro': burnt, 'calca_artilheiro': gray, 'cartucheira_artilheiro': leather}
