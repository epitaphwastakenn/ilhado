from PECAS_camisas_kit import *

cranium = curve(mirrored([(0, 0.098), (0.036, 0.094), (0.064, 0.076), (0.08, 0.046), (0.081, 0.014), (0.071, -0.012), (0.073, -0.03), (0.06, -0.046), (0.043, -0.052), (0.0405, -0.078), (0.036, -0.09), (0.0, -0.093)]), 2)
socket = curve([(-0.028, 0.004), (-0.012, 0.02), (0.012, 0.022), (0.026, 0.008), (0.024, -0.012), (0.006, -0.022), (-0.018, -0.018)], 2)
nostril = [(0, 0.017), (0.0085, 0.002), (0.0125, -0.01), (0.005, -0.012), (0, -0.006), (-0.005, -0.012), (-0.0125, -0.01), (-0.0085, 0.002)]
petal_leaf = curve([(0, 0), (0.011, 0.014), (0.0115, 0.03), (0, 0.05), (-0.0115, 0.03), (-0.011, 0.014)], 2)


def rose(t, where, u, v, r, height, petal='outfitCrimson', deep='outfitCrimsonDeep', light='outfitRibbon', leafs=(), spin=0.0):
    for a in leafs:
        t.decal(where, u, v, moved(petal_leaf, math.sin(math.radians(a)) * r * 0.7, math.cos(math.radians(a)) * r * 0.7, r / 0.036, a), height * 0.94, 'leaf', edges=False)
    t.decal(where, u, v, flower(5, r, 0.72, spin), height, petal, dome=0.0015)
    t.decal(where, u, v, flower(5, r * 0.72, 0.76, spin + 36), height + 0.002, deep, edges=False)
    t.decal(where, u, v, flower(4, r * 0.55, 0.78, spin + 10), height + 0.0036, light, sink=height + 0.0015)
    swirl = [(math.cos(a) * r * 0.075 * a / 2, math.sin(a) * r * 0.075 * a / 2) for a in np.linspace(1.2, 9.2, 13)]
    t.decal(where, u, v, stroke(swirl, r * 0.13), height + 0.0052, deep, sink=height, edges=False)


def skull_print(t, where, u, v, size, bone_='outfitCream', ink='outfitInk'):
    at = lambda outline, x=0.0, y=0.0, k=1.0, spin=0.0: moved(moved(outline, x, y, k, spin), 0, 0, size)
    t.backed(where, u, v, at(cranium), 0.0055, bone_, ink, 0.0065, step=0.034)
    lift = dict(sink=0.003)
    for side in (-1, 1): t.decal(where, u, v, at(socket if side > 0 else [(-x, y) for x, y in socket], side * 0.0355, -0.002, 1.02, side * 6), 0.0072, ink, **lift)
    t.decal(where, u, v, at(nostril, 0, -0.034), 0.0072, ink, **lift)
    for x in (-0.024, -0.008, 0.008, 0.024): t.decal(where, u, v, at(stroke([(x, -0.0885), (x * 1.02, -0.064)], [0.0042, 0.003])), 0.0072, ink, edges=False, **lift)
    t.decal(where, u, v, at(stroke([(0.018, 0.094), (0.026, 0.074), (0.017, 0.062), (0.028, 0.043)], [0.006, 0.0045, 0.002])), 0.0072, ink, edges=False, **lift)
    x, y = -0.073 * size, -0.073 * size
    c = t.t.locate(math.radians(u), v, x, y)
    rose(t, where, math.degrees(c[0]), c[1], 0.034 * size, 0.0086, leafs=(150, 215, 285), spin=8)
    c = t.t.locate(math.radians(u), v, 0.07 * size, 0.072 * size)
    rose(t, where, math.degrees(c[0]), c[1], 0.024 * size, 0.0086, leafs=(20, 95), spin=30)


vertebra = curve([(-0.034, 0.004), (-0.014, 0.0115), (0, 0.009), (0.014, 0.0115), (0.034, 0.004), (0.016, -0.0055), (0.009, -0.0125), (-0.009, -0.0125), (-0.016, -0.0055)], 1)


def spine_print(t, bone_='outfitCream', ink='outfitInk'):
    for k in range(11):
        y = 1.296 - k * 0.0325
        size = 0.84 + 0.05 * min(k, 7)
        t.backed(0, 180, y, moved(vertebra, 0, 0, size), 0.004, bone_, ink, 0.004)
    for k in range(4):
        y = 1.262 - k * 0.0375
        wide = (0.088, 0.108, 0.112, 0.098)[k]
        for side in (-1, 1):
            rib = curve([(side * 0.036, 0.004), (side * wide * 0.7, 0.012), (side * wide, -0.004), (side * wide * 0.93, -0.024)], 1, False)
            t.backed(0, 180, y, stroke(rib, [0.0095, 0.012, 0.011, 0.007]), 0.0034, bone_, ink, 0.0038)


zero_half = [(0, 0.5), (0.2, 0.5), (0.3, 0.4), (0.3, -0.4), (0.2, -0.5), (0, -0.5), (0, -0.29), (0.09, -0.29), (0.09, 0.29), (0, 0.29)]
digits = {
    0: [zero_half, [(-x, y) for x, y in zero_half]],
    1: [[(0.1, 0.5), (0.1, -0.3), (0.23, -0.3), (0.23, -0.5), (-0.23, -0.5), (-0.23, -0.3), (-0.1, -0.3), (-0.1, 0.24), (-0.24, 0.16), (-0.24, 0.34), (-0.05, 0.5)]],
    7: [[(-0.3, 0.5), (0.3, 0.5), (0.3, 0.27), (0.06, -0.5), (-0.17, -0.5), (0.07, 0.29), (-0.3, 0.29)]],
}


def number(t, where, u, v, text_, tall, wide, height, slot, rim, gap=0.7):
    for i, digit in enumerate(text_):
        x = (i - (len(text_) - 1) / 2) * wide * gap
        for part in digits[int(digit)]: t.backed(where, u, v, moved(part, x, 0, wide, 0, tall), height, slot, rim, 0.0068)


shield = curve(mirrored([(0, 0.054), (0.02, 0.047), (0.043, 0.05), (0.046, 0.012), (0.034, -0.026), (0, -0.054)]), 2)
crown_leaf = [(0, 0), (0.22, 0.24), (0.52, 0.3), (0.82, 0.16), (1.02, -0.14), (0.8, 0.0), (0.7, -0.12), (0.56, 0.08), (0.42, -0.06), (0.3, 0.08), (0.16, -0.08)]


def palm(t, where, u, v, x, y, size, height, slot, lean=0.16, leafs=((0, 1), (0, -1), (42, 1), (42, -1), (-34, 1), (-34, -1)), nut=None):
    trunk = stroke([(x, y), (x + lean * size * 0.25, y + size * 0.34), (x + lean * size * 0.75, y + size * 0.72), (x + lean * size * 1.15, y + size)], [size * 0.085, size * 0.05, size * 0.042])
    t.decal(where, u, v, trunk, height, slot, edges=height > 0.003)
    top = (x + lean * size * 1.15, y + size)
    for turn, way in leafs:
        leaf_ = [(a * way, b) for a, b in moved(crown_leaf, 0, 0, size * 0.46, -turn)]
        t.decal(where, u, v, moved(leaf_, *top), height, slot, edges=height > 0.003)
    if nut:
        for a in (-0.05, 0.05): t.decal(where, u, v, moved(circle(6, size * 0.045), top[0] + a * size, top[1] - size * 0.03), height + 0.001, nut, edges=False)


wing = curve([(0, -0.012), (0.018, 0.012), (0.05, 0.034), (0.082, 0.036), (0.07, 0.02), (0.074, 0.008), (0.056, 0.002), (0.056, -0.01), (0.036, -0.014), (0.03, -0.024)], 2)
paw_pad = curve([(0, 0.012), (0.014, 0.006), (0.024, -0.01), (0.014, -0.02), (0, -0.016), (-0.014, -0.02), (-0.024, -0.01), (-0.014, 0.006)], 2)


def paw(t, where, u, v, size, height, slot, x=0.0, y=0.0, spin=0.0):
    t.decal(where, u, v, moved(moved(paw_pad, 0, 0, size, spin), x, y), height, slot, dome=0.0015)
    for a, b, r in ((-0.026, 0.012, 0.0075), (-0.0095, 0.027, 0.0085), (0.0095, 0.027, 0.0085), (0.026, 0.012, 0.0075)):
        t.decal(where, u, v, moved(moved(circle(8, r, 2, 0, r * 1.25), a, b, 1), x, y, size, spin), height, slot, dome=0.001)


def braid(t, where, u, v0, v1, count, wide, lift, slot, x=0.0):
    pitch = (v1 - v0) / count
    for i in range(count):
        v = v0 + pitch * (i + 0.5)
        for side in (-1, 1): t.pillow(where, u, v, x + side * wide * 0.44, (pitch * 0.25 if side > 0 else -pitch * 0.25) if where == 0 else 0.0, abs(pitch) * 0.86, wide * 0.4, side * (-38 if v1 > v0 else 38), lift, slot)


def crest(t, where, u, v, size, height):
    t.backed(where, u, v, moved(shield, 0, 0, size), height, 'outfitCream', 'outfitInk', 0.005)
    lower = [(x, y) for x, y in moved(shield, 0, 0, size * 0.86) if y < -0.004 * size]
    waves = [(x * size, (-0.004 + 0.004 * math.sin(x * 260)) * size) for x in np.linspace(-0.036, 0.036, 9)]
    left = [p for p in lower]
    t.decal(where, u, v, sorted_lower(left, waves), height + 0.0014, 'outfitRoyal', sink=0.002, edges=False)
    t.decal(where, u, v, moved(circle(9, 0.011), -0.016 * size, 0.022 * size, size), height + 0.0014, 'outfitGold', sink=0.002, edges=False)
    palm(t, where, u, v, 0.004 * size, -0.006 * size, 0.034 * size, height + 0.0024, 'outfitLeafDeep', 0.2, ((0, 1), (0, -1), (44, 1), (44, -1)))
    for x in (-0.017, 0.017): t.decal(where, u, v, moved(star(5, 0.0105, 0.45), x * size, 0.071 * size, size), height, 'outfitGold')


def sorted_lower(lower, waves):
    right = sorted([p for p in lower if p[0] > 0], key=lambda p: -p[1])
    left = sorted([p for p in lower if p[0] <= 0], key=lambda p: p[1])
    return waves + right + left


def crab(t, where, u, v, size, height, slot='outfitCoral', ink='outfitInk'):
    shell_ = curve([(-0.021, 0.0), (-0.012, 0.0125), (0.012, 0.0125), (0.021, 0.0), (0.011, -0.0115), (-0.011, -0.0115)], 2)
    claw = curve([(0.018, 0.007), (0.0275, 0.0115), (0.0275, 0.021), (0.0205, 0.026), (0.024, 0.0185), (0.0165, 0.0215), (0.0175, 0.012)], 1)
    for s in (-1, 1):
        t.decal(where, u, v, moved([(x * s, y) for x, y in claw], 0, 0, size), height * 0.8, slot)
        for k in range(3): t.decal(where, u, v, moved(stroke([(s * 0.014, -0.004 - k * 0.003), (s * (0.03 - k * 0.004), -0.007 - k * 0.0065)], [0.004, 0.0025]), 0, 0, size), height * 0.6, slot, edges=False)
    t.decal(where, u, v, moved(shell_, 0, 0, size), height, slot, dome=0.001)
    for s in (-1, 1): t.decal(where, u, v, moved(circle(6, 0.0031), s * 0.0065 * size, 0.003 * size, size), height + 0.0016, ink, edges=False)


def clean_collar(t, slot, under=None, **more):
    kept = C.smooth
    C.smooth = lambda a, b, v: min(1.0, max(0.0, (v - a) / (b - a)))
    try: C.collar(t.c, under or t.t, slot, **more)
    finally: C.smooth = kept
