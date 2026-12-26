from PECAS_camisas_kit import *
from PECAS_camisas_formas import *

ring16 = [k * tau / 16 for k in range(16)]
short_folds = [((0.27, 1.19), (0.13, 1.09), 0.014, 0.007), ((0.25, 1.06), (0.12, 0.98), 0.013, 0.006), ((0.3, 1.0), (0.2, 0.92), 0.013, 0.006)]
long_folds = [((0.28, 1.18), (0.12, 1.1), 0.013, 0.007), ((0.29, 1.03), (0.13, 0.96), 0.013, 0.007), ((0.5, 1.2), (0.36, 1.05), 0.014, 0.007)]
long_marks = [(elbow - 0.055, 3.4, 0.012, 0.007), (elbow - 0.01, 0.3, 0.012, 0.008), (elbow + 0.04, 0.0, 0.012, 0.007), (0.12, 0.5, 0.013, 0.005), (full - 0.07, 1.2, 0.012, 0.006)]
long_dense = ((elbow - 0.09, elbow + 0.07, 0.016), (full - 0.09, full, 0.018))


def loose(chest=0.0095, low=0.019, folds=short_folds, wave=0.004, waves=5):
    crease = C.drape(folds)
    return lambda a, y: C.lerp(chest, low, C.smooth(1.1, 0.965, y)) + crease(a, y) + wave * math.cos(waves * a + 0.6) * C.smooth(1.0, 0.88, y)


def cuffed(end, wide=0.0085, base=0.011, marks=((0.09, 2.6, 0.012, 0.005), (0.13, 0.6, 0.011, 0.005))):
    wrinkle = C.crumple(list(marks))
    return lambda a, s: base + wide * C.smooth(0.05, end, s) + wrinkle(a, s)


def seams(part, tube_, levels, slot='shirt', width=0.0026, height=0.0022):
    for s in levels: C.ring_seam(part, tube_, ring16, s, width, height, slot)


def stripe_rows(marks, low, high):
    edges = sorted({v for a, b, _ in marks for v in (a, b)} | {low})
    out = [edges[0]]
    for v in edges[1:] + [high]:
        if v - out[-1] > 0.05: out.append((v + out[-1]) / 2)
        if v - out[-1] > 1e-4: out.append(v)
    return out


def striped(marks, base): return lambda v: next((slot for a, b, slot in marks if a < v < b), base)


def banded(levels, paint):
    marks = [-0.0136] + list(levels)
    return lambda s, a: paint((s + min([m for m in marks if m > s + 1e-6], default=s + 0.01)) / 2)


def cuff_band(a, b, height, slot, soft=0.0025, inner=-0.013): return lambda part, tube_, angles: C.band(part, tube_, angles, b, a, height, slot, inner=inner, soft=soft)


def placket_rows(t, top): return [t.hem + 0.002] + [y for y in t.plan if t.hem + 0.012 < y < top - 0.012] + [top]


def lisa(snug):
    t = Shirt(snug)
    top = t.body(loose(0.0105, 0.021, short_folds + [((0.1, 1.25), (0.23, 1.1), 0.016, 0.006), ((0.05, 0.96), (0.2, 0.9), 0.013, 0.005)], 0.006), 0.858, step=0.034)
    end = arm_steps[7] - 0.012
    t.sleeves(end, cuffed(end, 0.0125, 0.0115), step=0.026, cuff=cuff_band(end - 0.036, end + 0.004, 0.0042, 'shirtTrim', 0.003), detail=lambda part, tube_: seams(part, tube_, [0.016]))
    if not snug: top.stitch(0.878, 'shirt')
    t.rib('shirtTrim', 0.034, 0.0065, 48)
    if not snug: t.decal(0, -62, 0.905, box(0.008, 0.017, 7, 12), 0.0045, 'outfitCoral')
    return t


def listrada(snug):
    t = Shirt(snug)
    marks = []
    for k in range(6):
        y = 0.888 + k * 0.071
        marks += [(y, y + 0.007, 'shirtDark'), (y + 0.007, y + 0.034, 'outfitCream')]
    pick = striped(marks, 'shirt')
    t.body(loose(), 0.866, cols=36, levels=stripe_rows(marks, 0.866, 1.335), slot=lambda a, y: pick(y))
    end = arm_steps[6] + 0.02
    rows = [(0.02, 0.047, 'outfitCream'), (0.047, 0.054, 'shirtDark'), (0.088, 0.115, 'outfitCream'), (0.115, 0.122, 'shirtDark')]
    sleeve = striped(rows, 'shirt')
    levels = [0.02, 0.047, 0.054, 0.07, 0.088, 0.115, 0.122, end]
    t.sleeves(end, cuffed(end), levels=levels, slot=banded(levels, sleeve), cuff=cuff_band(end - 0.02, end + 0.003, 0.0035, 'outfitCoral'))
    t.rib('outfitCoral', columns=32)
    t.decal(0, -34, 1.19, box(0.037, 0.04, 6, 16), 0.0045, 'outfitCream')
    t.decal(0, -34, 1.222, box(0.039, 0.0075, 7, 12), 0.0062, 'outfitCoral')
    t.decal(0, -34, 1.182, flower(6, 0.0185, 0.55), 0.0065, 'white', sink=0.003)
    t.decal(0, -34, 1.182, circle(8, 0.0068), 0.0085, 'outfitGold', dome=0.002, sink=0.004)
    return t


def caveira(snug):
    t = Shirt(snug)
    t.body(loose(0.0105, 0.021, wave=0.005), 0.856, step=0.052, dense=((1.13, 1.26, 0.028),), cols=30)
    end = arm_steps[7] - 0.03
    t.sleeves(end, cuffed(end, 0.0115), sides=14, step=0.036, detail=lambda part, tube_: seams(part, tube_, [end - 0.018]))
    t.rib('shirtTrim', 0.026, 0.005, 24)
    skull_print(t, 0, 0, 1.125, 1.26)
    spine_print(t)
    return t


def basquete(snug):
    t = Shirt(snug)
    crease = C.drape(long_folds)
    grow = lambda a, y: 0.0085 + 0.0105 * C.smooth(1.1, 0.965, y) + crease(a, y) + 0.004 * math.cos(6 * a) * C.smooth(1.0, 0.88, y)

    def rim(theta):
        x, a = abs(C.around(1.23, theta)[0]), abs(C.wrap(theta))
        if a < math.pi / 2: return C.lerp(C.lerp(1.165, 1.262, min(1.0, x / 0.095)), 1.135, C.smooth(0.15, 0.215, x))
        return C.lerp(C.lerp(1.262, 1.285, C.smooth(0.02, 0.1, x)), 1.135, C.smooth(0.15, 0.215, x))

    side = lambda a: abs(abs(a) - 90) < 24
    top = t.body(grow, 0.85, cols=56, step=0.045, top=rim, slot=lambda a, y: 'shirtDark' if side(a) else 'shirt', edge='outfitSuit')
    t.straps(rim, lambda q: 0.088, lambda q: C.lerp(0.178, 0.168, math.sin(q * math.pi)), 'shirt', 'outfitSuit')
    at = lambda x: math.copysign(C.shoulder_theta(abs(x), 1.23), x)
    for turn in (0, math.pi):
        C.seam(t.c, t.t, [(turn + at(x), rim(turn + at(x)) - 0.004) for x in C.spread(-0.095, 0.095, 9)], 0.0062, 0.0045, 'outfitSuit')
    for s in (-1, 1):
        C.seam(t.c, t.t, [(s * a, rim(s * a) - 0.0035) for a in [at(0.171)] + sorted(abs(C.wrap(q)) for q in top.thetas if q * s > 0 and at(0.174) < abs(C.wrap(q)) < math.pi - at(0.174)) + [math.pi - at(0.171)]], 0.0066, 0.0048, 'outfitSuit')
        for edge in (66, 114): C.seam(t.c, t.t, [(math.radians(edge * s), y) for y in C.spread(t.hem + 0.004, 1.12, 7)], 0.0045, 0.0036, 'outfitSuit')
    number(t, 0, 0, 1.03, '07', 0.17, 0.15, 0.0048, 'outfitSuit', 'outfitInk')
    number(t, 0, 180, 1.09, '07', 0.19, 0.16, 0.0048, 'outfitSuit', 'outfitInk')
    if not snug: t.decal(0, -38, 0.888, star(5, 0.015, 0.45), 0.0045, 'outfitSuit')
    return t


def social(snug):
    t = Shirt(snug)
    notch = lambda theta: 1.366 - 0.085 * max(0.0, 1 - abs(C.arc_of(1.33, theta)) / 0.05)
    tail = lambda theta: 0.036 * (1 - math.cos(2 * theta)) / 2 - 0.004
    t.body(loose(0.0095, 0.0185, long_folds, 0.0035, 6), 0.842, cols=36, step=0.04, top=notch, tail=tail)
    wrinkle = C.crumple(long_marks)
    cuff = lambda part, tube_, angles: (C.band(part, tube_, angles, full + 0.006, full - 0.044, 0.0045, 'outfitSuit', inner=-0.012), C.button(part, tube_, math.pi * 0.62, full - 0.019, 0.0085, 'gold', 0.0085))
    t.sleeves(full - 0.03, lambda a, s: 0.0125 + wrinkle(a, s) + 0.007 * C.smooth(full - 0.18, full - 0.06, s) - 0.004 * C.smooth(full - 0.05, full - 0.03, s), step=0.042, dense=((elbow - 0.08, elbow + 0.06, 0.022),), cuff=cuff)
    t.patch([(1.272, 0.01), (1.31, 0.036), (1.345, 0.056), (1.374, 0.06)], 0.004, 'skin')
    C.sheet(t.c, t.t, [C.theta_of(1.0, x) for x in (-0.0135, 0.0, 0.0135)], placket_rows(t, 1.284), 'shirtTrim', 0.0035, 0.006)
    for y in (0.9, 0.985, 1.07, 1.155, 1.24): C.button(t.c, t.t, 0.0, y, 0.0066, 'pearl', 0.0068)
    lift = 0.0135 if not snug else 0.0055
    clean_collar(t, 'outfitSuit', gap=0.27, fall=0.05, tip=0.112, lift=lift, columns=26, corner=0.62)
    for s in (-1, 1): t.decal(0, s * math.degrees(0.27), C.descend(0.27, 0.112), [(0.0015 * s, -0.0015), (0.0015 * s, 0.021), (-0.021 * s, 0.0165)], lift + 0.0022, 'gold', sink=lift - 0.005)
    t.decal(0, -36, 1.18, [(-0.036, 0.04), (0.036, 0.04), (0.036, -0.026), (0, -0.044), (-0.036, -0.026)], 0.0042, 'shirtTrim')
    for x in (-1, 1): C.seam(t.c, t.t, [(math.pi + x * 0.14 * (1 + (1.285 - y) * 0.5), y) for y in C.spread(0.9, 1.285, 7)], 0.0032, 0.0032, 'shirt')
    C.seam(t.c, t.t, [(math.pi + a, 1.288) for a in C.spread(-0.95, 0.95, 11)], 0.0032, 0.003, 'shirtTrim')
    return t


def futebol(snug):
    t = Shirt(snug)
    marks = [(0.872, 0.914, 'shirtDark'), (0.932, 0.962, 'shirtDark'), (0.984, 1.004, 'shirtDark'), (1.03, 1.042, 'shirtDark'), (1.072, 1.078, 'shirtDark'), (1.262, 1.274, 'outfitGold'), (1.274, 1.4, 'outfitSuit')]
    pick = striped(marks, 'shirt')
    vee = lambda theta: 0.062 * max(0.0, 1 - abs(C.arc_of(1.33, theta)) / 0.075)
    t.body(loose(), 0.858, cols=36, levels=stripe_rows(marks[:-1], 0.858, 1.335), top=lambda theta: C.descend(theta, 0.016 + vee(theta)), slot=lambda a, y: pick(y))
    end = arm_steps[6] + 0.03
    levels = [0.026, 0.036, 0.07, 0.1, 0.13, end]
    paint = striped([(-1, 0.026, 'outfitSuit'), (0.026, 0.036, 'outfitGold')], 'shirt')
    t.sleeves(end, cuffed(end, 0.0095), levels=levels, slot=banded(levels, paint), cuff=lambda part, tube_, angles: (C.band(part, tube_, angles, end + 0.003, end - 0.022, 0.0036, 'outfitSuit', inner=-0.013), C.ring_seam(part, tube_, angles, end - 0.03, 0.0032, 0.0028, 'outfitGold')))
    t.patch([(1.292, 0.01), (1.32, 0.04), (1.35, 0.06), (1.374, 0.066)], 0.004, 'skin')
    t.rib('shirtDark', 0.026, 0.0065, 40, drop=vee)
    crest(t, 0, -36, 1.17, 1.0, 0.0045)
    number(t, 0, 180, 1.1, '10', 0.19, 0.165, 0.0045, 'outfitSuit', 'outfitInk', 0.66)
    return t


def gola_alta(snug):
    t = Shirt(snug)
    t.body(loose(0.0085, 0.0175, long_folds, 0.003, 6), 0.86, cols=32, step=0.048)
    C.band(t.c, t.t, C.even(0.9, 48), t.hem - 0.002, t.hem + 0.04, 0.0052 if not snug else 0.0016, 'shirt', ribs=0.004 if not snug else 0.001, inner=-0.01)
    wrinkle = C.crumple(long_marks)
    t.sleeves(full - 0.024, lambda a, s: 0.0095 + wrinkle(a, s) * 0.8 * (1 - C.smooth(full - 0.11, full - 0.07, s)) - 0.005 * C.smooth(full - 0.09, full - 0.055, s), sides=14, step=0.046, dense=((elbow - 0.08, elbow + 0.06, 0.024),), cuff=rib_cuff(full - 0.056, full + 0.012, 0.0095, 'shirt', ribs=0.0038, sides=24))
    tube = 0.0275 if not snug else 0.02
    torus(t, 1.366, 0.174, 0.133, -0.006, tube, 'shirt', 40, 7, lambda p, i: blend('Torso', 'Head', 0.12), 0.0045)
    chain = [(0.0, 1.195, x, 0.115 * (abs(x) / 0.122) ** 1.7, 0.0048) for x in np.linspace(-0.122, 0.122, 17)]
    t.rope(0, chain, 0.0048, 'gold')
    moon = [(0.022 * math.sin(a), 0.022 * math.cos(a)) for a in np.linspace(0.5, 5.78, 13)] + [(0.006 + 0.0165 * math.sin(a), 0.0165 * math.cos(a)) for a in np.linspace(5.4, 0.88, 10)]
    t.decal(0, 0, 1.162, moved(moon, 0, 0, 1.55, -32), 0.0066, 'gold')
    t.decal(0, 0, 1.162, moved(star(4, 0.0145, 0.4), 0.009, 0.006), 0.0066, 'gold')
    return t


def sueter(snug):
    t = Shirt(snug)
    crease = C.drape(long_folds)
    grow = lambda a, y: 0.0145 + 0.012 * C.bell(y, 0.95, 0.045) - 0.006 * C.smooth(0.925, 0.9, y) + crease(a, y)
    t.body(grow, 0.9, neck=1.368, cols=28, step=0.05, snug_hem=0.87)
    C.band(t.c, C.Torso(lambda a, y: 0.0145 if not snug else 0.004), C.even(0.9, 48), 0.862 if not snug else 0.866, 0.912, 0.006 if not snug else 0.002, 'shirtTrim', ribs=0.004 if not snug else 0.0015, inner=-0.008)
    wrinkle = C.crumple(long_marks)
    t.sleeves(full - 0.02, lambda a, s: 0.0155 + wrinkle(a, s) + 0.01 * C.smooth(full - 0.17, full - 0.06, s) - 0.012 * C.smooth(full - 0.04, full - 0.02, s), sides=12, step=0.045, dense=((elbow - 0.08, elbow + 0.06, 0.025),), cuff=rib_cuff(full - 0.036, full + 0.012, 0.0085, ribs=0.0035))
    t.rib('shirtTrim', 0.036, 0.011, 40, ribs=0.004)
    low = 0.918
    braid(t, 0, 0, low, 1.325, 10, 0.062, 0.0125, 'shirtTrim')
    braid(t, 0, 180, low, 1.325, 10, 0.062, 0.0125, 'shirtTrim')
    for side in (-1, 1):
        braid(t, 0, side * 33, low, 1.29, 11, 0.036, 0.0095, 'shirtTrim')
        for x in (0.047, 0.056): t.rope(0, [(0, v, side * x, 0, 0.005) for v in np.linspace(low, 1.33, 9)], 0.0042, 'shirt')
        braid(t, side, 90, full - 0.055, 0.03, 9, 0.05, 0.0105, 'shirtTrim')
    return t


def gatinho(snug):
    t = Shirt(snug)
    crease = C.drape(long_folds)
    grow = lambda a, y: 0.0145 + 0.014 * C.bell(y, 0.95, 0.045) - 0.008 * C.smooth(0.925, 0.9, y) + crease(a, y)
    t.body(grow, 0.902, neck=1.368, cols=32, step=0.05, snug_hem=0.87)
    C.band(t.c, C.Torso(lambda a, y: 0.0165 if not snug else 0.004), C.even(0.9, 40), 0.866, 0.912, 0.0048 if not snug else 0.002, 'shirtTrim', ribs=0.0022 if not snug else 0.001, inner=-0.008)
    wrinkle = C.crumple(long_marks)
    t.sleeves(full - 0.018, lambda a, s: 0.0165 + wrinkle(a, s) + 0.009 * C.smooth(full - 0.16, full - 0.06, s) - 0.012 * C.smooth(full - 0.035, full - 0.018, s), sides=12, step=0.048, dense=((elbow - 0.08, elbow + 0.06, 0.025),), cuff=rib_cuff(full - 0.026, full + 0.012, 0.007, 'shirtTrim', sides=16))
    if snug: t.rib('shirtTrim', 0.034, 0.006, 32, 0.0)
    else:
        hood(t.top, 'shirt', 'outfitRosePale')
        for side in (-1, 1): ear(t, side)
    ink, k = 'outfitInk', 1.28
    face = lambda outline, x=0.0, y=0.0, size=1.0, spin=0.0: moved(moved(outline, x, y, size, spin), 0, 0, k)
    for side in (-1, 1):
        t.decal(0, 0, 1.185, face(circle(12, 0.0165, 2.2, 0, 0.0215), side * 0.062, 0), 0.0055, ink)
        t.decal(0, 0, 1.185, face(circle(7, 0.0062), side * 0.062 + 0.005, 0.009), 0.0078, 'white', edges=False)
        t.decal(0, 0, 1.185, face(circle(6, 0.0032), side * 0.062 - 0.006, -0.009), 0.0078, 'white', edges=False)
        t.decal(0, 0, 1.185, face(circle(9, 0.0165, 2, 0, 0.0105), side * 0.092, -0.031), 0.003, 'outfitRose', edges=False)
        for a, b in ((-0.012, -0.007), (-0.028, -0.03)): t.decal(0, 0, 1.185, face(stroke([(side * 0.116, a), (side * 0.15, b)], [0.0058, 0.003])), 0.0032, ink, edges=False)
        t.decal(0, 0, 1.185, face(stroke([(0, -0.03), (side * 0.004, -0.042), (side * 0.014, -0.0465), (side * 0.024, -0.039)], [0.0052, 0.0052, 0.0038], 2)), 0.0036, ink, edges=False)
    t.decal(0, 0, 1.185, face(curve([(-0.0125, 0.007), (0.0125, 0.007), (0.0, -0.0085)], 3), 0, -0.022), 0.0062, 'petal')
    if not snug:
        kangaroo(t.top)
        paw(t, 0, 0, 1.0, 1.25, 0.0185, 'outfitRose')
    for side in (-1, 1): paw(t, side, 100, elbow - 0.002, 0.95, 0.0042, 'outfitRose')
    return t


def ear(t, side):
    base = np.array((side * 0.112, 1.325, -0.2))
    out = unit(np.array((side * 0.5, 0.74, -0.55)))
    across = unit(np.cross(out, (0, 0, 1.0)))
    face = unit(np.cross(across, out))
    if face[2] > 0: face = -face
    skin = blend('Torso', 'Head', 0.06)
    for w, h, d, slot, shift in ((0.056, 0.098, 0.018, 'shirt', 0.0), (0.035, 0.066, 0.009, 'outfitRose', 0.0135)):
        start, rings = len(t.faces), []
        for k in (0.0, 0.35, 0.7, 0.92):
            r = (1 - k ** 1.35) ** 0.9
            c = base - out * 0.012 + out * h * (k + 0.1) + face * shift
            rings.append([t.add(c + across * w * r * math.cos(tau * j / 10) + face * d * (0.35 + 0.65 * r) * math.sin(tau * j / 10), skin) for j in range(10)])
        for a, b in zip(rings, rings[1:]): t.bridge(a, b, slot, base + out * h * 0.4)
        tip = t.add(base + out * h * 1.02 + face * shift, skin)
        t.fan(rings[-1], tip, slot, out)


def cropped(snug):
    t = Shirt(snug)
    crease = C.drape([((0.27, 1.2), (0.13, 1.13), 0.013, 0.005)])
    grow = lambda a, y: 0.0085 + 0.0045 * C.smooth(1.16, 1.075, y) + crease(a, y)
    top = t.body(grow, 1.078, cols=40, step=0.028, edge='outfitSuit')
    waves = 56
    path = [(math.degrees(a), 1.083, 0, 0) for a in C.even(1.08, waves)]
    t.frill(0, path + [path[0]], 0.021, 0.0018, 0.0035, 0.0042, 'outfitSuit')
    end = arm_steps[5] + 0.022
    puff = lambda a, s: 0.0095 + 0.0135 * math.sin(math.pi * min(1.0, max(0.0, s / end))) ** 0.8 + 0.0016 * math.cos(8 * a) * C.smooth(0.03, 0.07, s)
    t.sleeves(end, puff, step=0.022, cuff=cuff_band(end - 0.008, end + 0.013, 0.004, 'outfitSuit'))
    t.rib('outfitSuit', 0.026, 0.0055, 36)
    y = 1.2
    for side in (-1, 1): t.backed(0, 0, y, [(q * side, b) for q, b in moved(wing, 0.028, 0.0, 1.62)], 0.0052, 'outfitSuit', 'outfitInk', 0.0045)
    t.backed(0, 0, y, moved(heart(0.047), 0, 0.002), 0.0072, 'heart', 'outfitInk', 0.0052, dome=0.002)
    t.decal(0, 0, y, moved(circle(7, 0.0078, 2, 0, 0.0108), -0.0215, 0.0205, 1, 34), 0.0098, 'white', sink=0.004, edges=False)
    t.decal(0, 180, 1.2, moved(heart(0.026), 0, 0), 0.0045, 'outfitSuit')
    return t


def praia(snug):
    t = Shirt(snug)
    notch = lambda theta: 1.366 - 0.15 * max(0.0, 1 - abs(C.arc_of(1.3, theta)) / 0.07)
    marks = [(0.84, 0.93, 'shirtDark'), (0.93, 0.965, 'beadB'), (0.965, 1.0, 'filterBand'), (1.0, 1.04, 'outfitCoral'), (1.04, 1.085, 'petal'), (1.085, 1.098, 'shirtTrim')]
    pick = striped(marks, 'shirt')
    t.body(loose(0.0125, 0.0235, long_folds, 0.006), 0.852, cols=36, levels=stripe_rows(marks, 0.852, 1.335), top=notch, slot=lambda a, y: pick(y))
    end = arm_steps[7] - 0.02
    levels = [0.02, 0.06, 0.1, end - 0.052, end - 0.036, end - 0.02, end]
    paint = striped([(end - 0.052, end - 0.036, 'petal'), (end - 0.036, end - 0.02, 'outfitCoral'), (end - 0.02, end + 1, 'beadB')], 'shirt')
    t.sleeves(end, cuffed(end, 0.0155, 0.0125), levels=levels, slot=banded(levels, paint))
    t.patch([(1.207, 0.006), (1.25, 0.03), (1.3, 0.056), (1.34, 0.074), (1.374, 0.078)], 0.004, 'skin')
    for side in (-1, 1):
        rows = [[(side * C.theta_of(y, C.lerp(a, b, f)), y, (0.009 if not snug else 0.004) if 0 < f < 1 else 0.003) for f in (0.0, 0.08, 0.92, 1.0)] for y, a, b in ((1.2, 0.0, 0.012), (1.235, 0.014, 0.068), (1.275, 0.032, 0.098), (1.325, 0.052, 0.092))]
        open_grid(t, rows, 'shirtTrim')
    C.collar(t.c, t.t, 'shirtTrim', gap=0.44, fall=0.046, tip=0.05, lift=0.0125 if not snug else 0.005, columns=22)
    C.sheet(t.c, t.t, [C.theta_of(1.0, x) for x in (-0.004, 0.004)], placket_rows(t, 1.2), 'outfitInk', 0.0024, 0.0)
    for y in (0.9, 0.985, 1.07, 1.155): C.button(t.c, t.t, C.theta_of(1.0, -0.0115), y, 0.0072, 'pearl', 0.0055)
    ink = 'outfitInk'
    sun = [(0.05 * math.sin(a), 0.05 * math.cos(a)) for a in np.linspace(-1.35, 1.35, 11)]
    t.decal(0, 32, 0.93, moved(sun, 0, 0, 1.5), 0.0024, 'starEye', edges=False)
    t.decal(0, 180, 0.93, moved(sun, 0, 0, 1.7), 0.0024, 'starEye', edges=False)
    for u, x, w in ((32, 0, 0.05), (180, 0, 0.06), (180, 0.02, 0.03)):
        t.decal(0, u, 0.915 if x == 0 else 0.898, stroke([(x - w, 0), (x, 0.0), (x + w, 0)], [0.002, 0.0065, 0.002]), 0.0022, 'starEye', edges=False)
    palm(t, 0, -40, 0.9, 0.03, -0.03, 0.25, 0.0036, ink, -0.2)
    palm(t, 0, -40, 0.9, -0.045, -0.03, 0.16, 0.003, ink, -0.26)
    palm(t, 0, 180, 0.9, -0.12, -0.03, 0.3, 0.0036, ink, 0.24)
    palm(t, 0, 180, 0.9, -0.155, -0.03, 0.19, 0.003, ink, -0.1)
    return t


def open_grid(t, rows, slot): t.c.grid([[t.t.point(*q) for q in row] for row in rows], [[t.t.skin(q[0], q[1]) for q in row] for row in rows], slot, False, C.V(0, 0, 1))


def polo(snug):
    t = Shirt(snug)
    notch = lambda theta: 1.366 - 0.06 * max(0.0, 1 - abs(C.arc_of(1.33, theta)) / 0.04)
    marks = [(1.06, 1.072, 'shirtDark'), (1.072, 1.128, 'outfitCream'), (1.128, 1.14, 'shirtDark')]
    pick = striped(marks, 'shirt')
    t.body(loose(0.0085, 0.0175, short_folds, 0.0035), 0.866, cols=36, levels=stripe_rows(marks, 0.866, 1.335), top=notch, slot=lambda a, y: pick(y))
    end = arm_steps[6] + 0.004
    t.sleeves(end, cuffed(end, 0.006, 0.0105), step=0.03, cuff=lambda part, tube_, angles: (C.band(part, tube_, angles, end + 0.004, end - 0.026, 0.0034, 'shirtDark', inner=-0.012), C.band(part, tube_, angles, end - 0.007, end - 0.015, 0.0052, 'outfitCream', inner=0.002)))
    t.patch([(1.298, 0.008), (1.325, 0.028), (1.35, 0.042), (1.374, 0.05)], 0.004, 'skin')
    C.sheet(t.c, t.t, [C.theta_of(1.2, x) for x in (-0.018, 0.0, 0.018)], C.spread(1.185, 1.305, 4), 'shirtDark', 0.0036, 0.006)
    for y in (1.215, 1.262): C.button(t.c, t.t, 0.0, y, 0.0074, 'outfitCream', 0.007)
    lift = 0.0095 if not snug else 0.005
    clean_collar(t, 'outfitCream', gap=0.24, fall=0.05, tip=0.088, lift=lift - 0.0012, columns=24)
    clean_collar(t, 'shirtDark', gap=0.24, fall=0.042, tip=0.077, lift=lift + 0.0014, columns=24, crest=0.005, wide=0.0035)
    crab(t, 0, -36, 1.19, 1.0, 0.0045)
    if not snug: [C.seam(t.c, t.t, [(s * math.pi / 2, y) for y in (0.868, 0.89, 0.912)], 0.004, 0.003, 'outfitCream') for s in (-1, 1)]
    return t


def grunge(snug):
    t = Shirt(snug)
    wide = 0.0425
    marks = [(0.858 + k * wide, 0.858 + (k + 1) * wide, 'outfitInk') for k in range(1, 13, 2)]
    pick = striped(marks, 'shirt')
    open_ = lambda theta: 1.352 - 0.034 * max(0.0, math.cos(theta)) ** 1.4
    ragged = lambda theta: 0.012 * math.sin(theta * 9 + 1) * math.sin(theta * 4)
    levels = [0.858 + k * wide for k in range(12)] + [0.858 + 0.02]
    t.body(loose(0.0105, 0.0215, long_folds, 0.006), 0.852, cols=40, levels=sorted(levels), top=open_, tail=ragged, slot=lambda a, y: pick(y))
    end = full + 0.03
    wrinkle = C.crumple(long_marks)
    rows = [k * wide for k in range(0, 12)] + [k * wide + wide / 2 for k in range(4, 11)] + [end]
    rows = sorted({round(r, 5) for r in rows if 0 < r <= end})
    paint = striped([(k * wide, (k + 1) * wide, 'outfitInk') for k in range(0, 14, 2)], 'shirt')
    grow = lambda a, s: 0.0125 + wrinkle(a, s) * 1.1 + 0.017 * C.smooth(full - 0.2, full + 0.02, s)
    t.sleeves(end, grow, sides=14, levels=rows, slot=banded(rows, paint))
    edge = [(a, open_(a) - 0.004) for a in C.even(1.3, 36)]
    C.seam(t.c, t.t, edge + [edge[0]], 0.0075, 0.0045 if not snug else 0.003, 'outfitInk')
    x, y = -36, 1.16
    t.backed(0, x, y, moved(heart(0.044), 0, 0, 1, -8), 0.0048, 'petal', 'outfitInk', 0.0055)
    for k in range(3):
        a = -0.6 + k * 0.6
        t.decal(0, x, y, moved(stroke([(-0.008, 0), (0.008, 0)], 0.0042), 0.012 * k - 0.012, -0.006 + 0.012 * (k - 1), 1, 40), 0.0064, 'outfitInk', edges=False)
        t.decal(0, x, y, moved(stroke([(-0.008, 0), (0.008, 0)], 0.0042), 0.012 * k - 0.012, -0.006 + 0.012 * (k - 1), 1, -50), 0.0066, 'outfitInk', edges=False)
    for dx, dy, spin in ((-0.016, 0.012, 26), (0.02, -0.042, 26)): pin(t, 0, 36, 1.18, dx, dy, spin)
    return t


def pin(t, where, u, v, dx, dy, spin):
    loop = [(-0.034, 0.004), (0.03, 0.007), (0.037, 0.0), (0.03, -0.007), (-0.03, -0.007)]
    t.decal(where, u, v, moved(stroke(loop, 0.0046), dx, dy, 1, spin), 0.0055, 'outfitSteelLight')
    t.decal(where, u, v, moved(moved(circle(8, 0.0095, 2.6), -0.034, -0.0015), dx, dy, 1, spin), 0.0075, 'outfitSteel', dome=0.0015)


def pirata(snug):
    t = Shirt(snug)
    notch = lambda theta: 1.368 - 0.17 * max(0.0, 1 - abs(C.arc_of(1.3, theta)) / 0.066)
    crease = C.drape(long_folds)
    grow = lambda a, y: 0.0125 + 0.0125 * C.smooth(1.1, 0.95, y) + crease(a, y) + 0.0055 * math.cos(9 * a) * C.smooth(1.02, 0.88, y)
    t.body(grow, 0.856, cols=36, step=0.052, top=notch)
    wrinkle = C.crumple(long_marks)
    balloon = lambda a, s: 0.0125 + 0.03 * C.bell(s, full - 0.115, 0.085) + wrinkle(a, s) * 0.6 + 0.0045 * math.cos(6 * a) * C.smooth(elbow, full - 0.1, s) - 0.01 * C.smooth(full - 0.05, full - 0.022, s)
    t.sleeves(full - 0.022, balloon, sides=14, step=0.045, cuff=cuff_band(full - 0.032, full - 0.008, 0.0085, 'shirtTrim'))
    for side in (-1, 1):
        ring = [(k * 360 / 14, full - 0.012, 0, 0) for k in range(15)]
        t.frill(side, ring, 0.04, 0.0095, 0.0125, 0.005, 'pearl')
        t.frill(side, ring, 0.024, 0.0125, 0.0125, 0.0045, 'outfitSuit')
    t.patch([(1.192, 0.006), (1.24, 0.026), (1.285, 0.044), (1.335, 0.064), (1.374, 0.072)], 0.004, 'skin')
    for side in (-1, 1):
        edge = [(side * C.theta_of(min(1.33, y), 0.004 + 0.066 * (y - 1.198) / 0.17), y) for y in C.spread(1.198, 1.35, 7)]
        C.seam(t.c, t.t, edge, 0.0055, 0.004, 'shirtTrim')
        path = [(math.degrees(a), y, 0, 0) for a, y in reversed(edge)]
        fine = [tuple(np.interp(k, range(len(path)), [p[j] for p in path]) for j in range(4)) for k in np.linspace(0, len(path) - 1, 10)]
        t.frill(0, fine, 0.006, 0.0045, 0.0095, 0.005, 'pearl', cup=lambda k, s=side: -s * 0.044)
    for y in (1.235, 1.275, 1.315):
        w = 0.066 * (y - 1.198) / 0.17 + 0.006
        for way in (-1, 1): t.decal(0, 0, y, stroke([(-w * way, -0.012), (0, 0.0), (w * way, 0.012)], 0.0048), 0.0135 if not snug else 0.0055, 'leather', sink=0.003)
    for k, (y, w, drop) in enumerate(((0.995, 0.05, 0.056), (1.04, 0.062, 0.056), (1.085, 0.068, 0.056), (1.13, 0.062, 0.054), (1.174, 0.046, 0.05))):
        path = [(0, y, x, 0.008 * (1 - (x / w) ** 2)) for x in np.linspace(-w, w, 10)]
        t.frill(0, path, lambda k_, d=drop: d * (0.72 + 0.28 * math.sin(math.pi * k_)), 0.003 + 0.0012 * k, 0.0135, 0.006, 'pearl' if k % 2 else 'outfitSuit', cup=lambda k_: (k_ - 0.5) * 0.014)
    for x in (-1, 1): t.tube([t.t.point(-0.0, 1.196, 0.018 if not snug else 0.008), t.t.point(C.theta_of(1.15, x * 0.02), 1.165, 0.026 if not snug else 0.0095), t.t.point(C.theta_of(1.1, x * 0.032), 1.118, 0.029 if not snug else 0.0095)], [0.0042, 0.0042, 0.0055], 'leather', weights(t.t.skin(0, 1.16)), 5)
    C.collar(t.c, t.t, 'shirt', gap=0.42, fall=0.042, tip=0.062, lift=0.011 if not snug else 0.005, columns=16, crest=0.004)
    C.seam(t.c, t.t, [(a, t.hem + 0.012) for a in C.even(0.9, 36)] + [(C.even(0.9, 36)[0], t.hem + 0.012)], 0.003, 0.0024, 'shirtTrim') if not snug else None
    return t


def colete(snug):
    t = Shirt(snug)
    vee = lambda theta: 1.36 - 0.235 * max(0.0, 1 - abs(C.arc_of(1.25, theta)) / 0.098)
    point = lambda theta: -0.03 * max(0.0, math.cos(theta)) ** 6 + 0.03 * abs(math.sin(theta * 0.5 + 0.0)) ** 2 if abs(C.wrap(theta)) < 1.4 else 0.012
    crease = C.drape([((0.29, 1.17), (0.18, 1.09), 0.012, 0.004), ((0.12, 1.06), (0.24, 1.0), 0.011, 0.004)])
    grow = lambda a, y: 0.0125 + 0.0065 * C.smooth(1.08, 0.96, y) + crease(a, y)
    t.body(grow, 0.866, cols=34, step=0.05, top=vee, tail=point)
    wrinkle = C.crumple(long_marks)
    white, shade = 'outfitSuit', 'outfitSuitShade'

    def arm(part, tube_):
        at = arm_steps[6] + 0.05
        C.band(part, tube_, ring16, at + 0.011, at - 0.011, 0.0048, 'outfitInk', inner=-0.004)

    cuff = lambda part, tube_, angles: (C.band(part, tube_, angles, full + 0.008, full - 0.04, 0.0045, white, inner=-0.012), C.button(part, tube_, math.pi * 0.62, full - 0.016, 0.0085, 'gold', 0.0085))
    puffed = lambda a, s: 0.0125 + wrinkle(a, s) + 0.009 * C.bell(s, arm_steps[5], 0.05) + 0.008 * C.smooth(full - 0.18, full - 0.06, s) - 0.004 * C.smooth(full - 0.05, full - 0.03, s)
    t.sleeves(full - 0.028, puffed, slot=white, sides=14, step=0.044, dense=((elbow - 0.08, elbow + 0.06, 0.024),), cuff=cuff, detail=arm)
    tee = C.Torso(lambda a, y: 0.0075 if not snug else 0.0042)
    t.patch([(1.112, 0.008), (1.165, 0.03), (1.225, 0.056), (1.285, 0.082), (1.33, 0.1), (1.374, 0.104)], 0.0062 if not snug else 0.004, white, 7)
    clean_collar(t, white, tee, gap=0.2, fall=0.036, tip=0.068, lift=0.0095 if not snug else 0.006, columns=24)
    C.seam(t.c, tee, [(0, y) for y in (1.1, 1.16, 1.22, 1.28)], 0.0095, 0.0024, shade)
    for y in (1.185, 1.235): C.button(t.c, tee, 0.0, y, 0.0058, 'outfitInk', 0.0048)
    for side in (-1, 1):
        edge = [(side * C.theta_of(1.25, x), vee(C.theta_of(1.25, x)) - 0.002) for x in C.spread(0.0, 0.1, 6)]
        C.seam(t.c, t.t, edge, 0.0085, 0.0052, 'shirtDark')
        t.decal(0, side * 40, 0.985, moved(box(0.036, 0.008, 7, 12), 0, 0, 1, side * 7), 0.0045, 'shirtDark')
        C.seam(t.c, t.t, [(side * a, y) for a, y in ((0.52, 0.89), (0.5, 0.97), (0.5, 1.06), (0.62, 1.16), (0.95, 1.22))], 0.0028, 0.0024, 'shirtTrim')
    for y in (0.91, 0.965, 1.02, 1.075): C.button(t.c, t.t, 0.0, y, 0.0088, 'gold', 0.0072)
    t.rope(0, [(0, 0.985, x, 0.02 - 0.034 * math.sin(math.pi * k), 0.0062) for k, x in ((k, 0.008 + 0.118 * k) for k in np.linspace(0, 1, 11))], 0.0036, 'gold')
    size = 0.075 if not snug else 0.062
    p, m, w = frame_at(t.surface(0), 0, 1.302, 0.016 if not snug else 0.006)
    t.bow(p, m, size, 'outfitCrimson', w, 'outfitCrimsonDeep', 0.04, 0.34 if not snug else 0.2, sides=8)
    t.decal(0, 180, 0.99, box(0.085, 0.012, 8, 16), 0.0042, 'shirtTrim')
    t.decal(0, 180, 0.99, box(0.018, 0.017, 6, 12), 0.0068, 'gold', sink=0.002)
    t.decal(0, 180, 0.99, box(0.0105, 0.0095, 6, 12), 0.0078, 'shirtDark', sink=0.004, edges=False)
    return t


def tie_dye(snug):
    t = Shirt(snug)
    t.body(loose(0.0105, 0.021, short_folds, 0.005), 0.858, cols=32, step=0.05, dense=((1.03, 1.2, 0.03),), slot='shirt@b')
    end = arm_steps[7] - 0.03
    tones = ['shirt', 'petal', 'shirt', 'beadB', 'outfitSuit', 'beadC']
    arms_ = len(tones)

    def polar(p):
        x = math.copysign(abs(p[0]) + 0.75 * (0.16 - min(0.16, abs(p[2] - 0.01))), p[0])
        y = p[1] - 1.12
        r = math.hypot(x, y)
        return r, math.atan2(y, x) + 9.5 * r + 0.1 * math.sin(r * 45)

    turn = lambda p: (lambda r, a: math.sin(a * arms_ / 2))(*polar(p))
    t.cut('@b', lambda p: polar(p)[0] - 0.026, turn)
    t.paint('@b', lambda p: (lambda r, a: 'outfitSuit' if r < 0.026 else tones[int(math.floor(a * arms_ / tau)) % arms_])(*polar(p)))
    wavy = lambda p: (lambda s, a: s + 0.011 * math.sin(math.radians(a * 3 + 40)) + 0.006 * math.sin(math.radians(a * 5)))(arm_at(p), arm_angle(p))
    rings = [(0.03, 'shirt'), (0.062, 'petal'), (0.09, 'shirt'), (0.118, 'beadB'), (0.146, 'beadC'), (9, 'shirt')]
    t.sleeves(end, cuffed(end, 0.0115), sides=12, step=0.046)
    t.cut('@a', *[lambda p, s=s: wavy(p) - s for s, _ in rings[:-1]])
    t.paint('@a', lambda p: next(slot for s, slot in rings if wavy(p) < s))
    t.rib('shirt', 0.028, 0.0055, 32)
    return t


body_all, sleeve_long = ('tronco', 0, 9, 'shirt'), ('braco', 0.03, 9, 'shirt')
shirts = {
    9: (lisa, (236, 231, 220), (74, 116, 150), [body_all, ('braco', 'fim', 9, 'shirt')]),
    10: (listrada, (236, 172, 54), (62, 132, 148), [body_all, ('braco', 'fim', 9, 'shirt')]),
    11: (caveira, (52, 50, 62), (226, 222, 214), [body_all, ('braco', 'fim', 9, 'shirt')]),
    12: (basquete, (238, 116, 44), (34, 140, 150), [('tronco', 0, 1.14, 'shirt')]),
    13: (social, (166, 196, 226), (60, 58, 72), [('tronco', 0, 1.3, 'shirt'), sleeve_long]),
    14: (futebol, (34, 88, 186), (186, 40, 52), [('tronco', 0, 1.31, 'shirt'), ('braco', 'fim', 9, 'shirt')]),
    15: (gola_alta, (108, 28, 46), (44, 46, 54), [body_all, sleeve_long]),
    16: (sueter, (212, 186, 146), (92, 132, 104), [body_all, sleeve_long]),
    17: (gatinho, (184, 164, 222), (72, 72, 84), [body_all, sleeve_long]),
    18: (cropped, (246, 150, 180), (120, 196, 206), [('tronco', 1.085, 9, 'shirt'), ('braco', 'fim', 9, 'shirt')]),
    19: (praia, (28, 128, 148), (72, 52, 110), [('tronco', 0, 1.2, 'shirt'), ('braco', 'fim', 9, 'shirt')]),
    20: (polo, (34, 96, 74), (178, 62, 58), [('tronco', 0, 1.32, 'shirt'), ('braco', 'fim', 9, 'shirt')]),
    21: (grunge, (150, 200, 58), (222, 222, 228), [('tronco', 0, 1.3, 'shirt'), sleeve_long]),
    22: (pirata, (246, 238, 220), (128, 34, 44), [('tronco', 0, 1.19, 'shirt'), sleeve_long]),
    23: (colete, (44, 84, 92), (120, 78, 52), [('tronco', 0, 9, 'shirt'), ('braco', 0.03, 9, 'outfitSuit')]),
    24: (tie_dye, (122, 74, 196), (40, 150, 140), [body_all, ('braco', 'fim', 9, 'shirt')]),
}

hoops = lambda i: 'outfitInk' if i % 2 == 0 else 'shirt'
long_sleeves = {13: ('shirt', 0.0145, {}), 15: ('shirt', 0.0105, {}), 16: ('shirt', 0.0155, dict(high=1.2)), 17: ('shirt', 0.0175, {}), 21: (hoops, 0.0165, dict(low=-0.014)), 22: ('shirt', 0.0145, dict(low=-0.022)), 23: ('outfitSuit', 0.0145, {})}
target = os.path.join(root, 'Assets/Ilhado/Modelos/COSM/pecas_camisas.bytes')


def group_numbers():
    source = open(os.path.join(root, 'Assets/Ilhado/Scripts/Player/CharacterModel.cs'), encoding='utf8').read()
    names = re.findall(r'\w+', re.search(r'enum CharacterPartGroup : byte\s*\{(.*?)\}', source, re.S).group(1))
    return {name: i for i, name in enumerate(names)}


def build_all():
    group, sets = group_numbers(), []
    for index, (make, *_) in sorted(shirts.items()):
        normal, tight = make(False).mesh(), make(True).mesh()
        sets += [(group['CosmeticTop'], index, normal), (group['CosmeticTopSnug'], index, tight)]
        views = []
        if index in long_sleeves:
            slot, lift, more = long_sleeves[index]
            views = [view_sleeve(normal, side, lift, slot, **more) for side in (1, -1)]
            sets += [(group['ViewSleeveRight'], index, views[0]), (group['ViewSleeveLeft'], index, views[1])]
        print(index, make.__name__, len(normal['t']), len(tight['t']), [len(v['t']) for v in views])
    return sets


if __name__ == '__main__':
    from TRAJE_exporta import pack
    pack(target, build_all())
