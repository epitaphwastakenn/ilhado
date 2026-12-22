from BICHOS_gente import *

g = Gear('bandido_poncho')
p = Pile()
rings = [((0.112, 0.108), 1.392, 0.0, 2.0), ((0.175, 0.135), 1.374, 0.0, 2.2), ((0.285, 0.18), 1.345, 0.012, 2.5), ((0.375, 0.218), 1.272, 0.02, 2.5), ((0.418, 0.245), 1.19, 0.03, 2.4), ((0.44, 0.262), 1.11, 0.045, 2.3), ((0.455, 0.276), 1.045, 0.07, 2.25), ((0.466, 0.288), 0.985, 0.1, 2.2)]


def fold(i, k): return 0.011 * k / 7 * math.cos(i * 1.55)


def spot(i, k, count=36):
    a = math.tau * i / count
    (w, d), y, dip, q = rings[k]
    s, c = math.sin(a), math.cos(a)
    drop = dip * (abs(c) ** 1.6 * 1.35 - abs(s) ** 3 * 0.55)
    shape = lambda v: math.copysign(abs(v) ** (2 / q), v)
    return np.array((shape(s) * (w + fold(i, k)), y - drop, 0.004 + shape(c) * (d + fold(i, k))))


tones = ['TimberRed', 'TimberRed', 'Paper', 'Soot', 'TimberRed', 'BlossomYellowDark', 'TimberRed']


def cloth(q):
    q = np.asarray(q, float)
    out = {'Torso': np.ones(len(q))}
    neck = smooth(1.35, 1.39, q[:, 1]) * 0.3
    out = blend(out, 'Head', neck)
    for side, tag in ((-1, 'L'), (1, 'R')): out = blend(out, 'Arm' + tag, (q[:, 0] * side > 0) * smooth(0.17, 0.36, np.abs(q[:, 0])) * smooth(1.385, 1.27, q[:, 1]) * 0.8)
    low = (1 - smooth(0.88, 1.0, q[:, 1])) * 0.4
    return blend(out, 'Hips', low)


rows = [[spot(i, k) for k in range(8)] for i in range(37)]
p.sheet(rows[::-1], lambda u, v: tones[min(6, int(round(v * 6)))], cloth, 0.016, 70, 'TimberRedDark')
for i in range(36):
    a, b = spot(i, 7), spot(i + 1, 7)
    mid = (a + b) / 2
    p.spike(mid + (0, 0.012, 0), mid + (mid[0] * 0.02, -0.052, mid[2] * 0.03), 0.013, 'Paper' if i % 2 else 'BlossomYellowDark', cloth, 4, steps=1, blunt=0.55)
for i in range(0, 36, 2):
    a = (spot(i, 3) + spot(i, 4)) / 2
    b = (spot(i + 1, 3) + spot(i + 1, 4)) / 2
    n = unit(np.array((a[0], 0.1, a[2] * 1.6)))
    size = 0.026
    t = unit(b - a)
    up = np.cross(n, t)
    c = a + n * 0.012
    p.raw([c + t * size, c + up * size * 1.2, c - t * size, c - up * size * 1.2, c + n * 0.006], [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)] if np.cross(t, up) @ n > 0 else [(1, 0, 4), (2, 1, 4), (3, 2, 4), (0, 3, 4)], 'BlossomYellow' if i % 4 == 0 else 'Stained', cloth)
roll = [np.array((math.sin(math.tau * i / 16) * 0.122, 1.394 - 0.012 * math.cos(math.tau * i / 16), 0.004 + math.cos(math.tau * i / 16) * 0.117)) for i in range(17)]
p.tube(roll, [0.021] * 17, 'TimberRedDark', cloth, 6, 80, caps=False)
band(p, 0.905, 0.026, 0.028, 'CharLeatherDark', lambda q: torso_skin(q, 0, 0.2))
p.block(around(0, 0.905, 0.036), (0.082, 0.064, 0.014), 'MetalLight', 'Hips', 0.008)
p.sphere(around(0, 0.905, 0.043), (0.018, 0.018, 0.008), 'Gold', 'Hips', None, 3, 8)
for side in (-1, 1):
    hip = around(side * 84, 0.85, 0.055)
    lean = euler(-6, 0, side * 5)
    p.block(hip, (0.048, 0.17, 0.094), 'Leather', 'Hips', 0.014, lean, taper=(1.0, 1.3))
    p.block(hip + lean @ np.array((side * 0.002, 0.045, 0)), (0.056, 0.022, 0.118), 'CharLeatherDark', 'Hips', 0.007, lean)
    grip = hip + lean @ np.array((0, 0.092, -0.022))
    p.tube([grip + (0, -0.025, 0.018), grip + (0, 0.02, 0), grip + (0, 0.056, -0.034)], [(0.013, 0.022), (0.015, 0.023), (0.016, 0.027)], 'WoodDark', 'Hips', 7, 60)
    p.block(grip + (0, 0.0, 0.042), (0.022, 0.04, 0.05), 'MetalDark', 'Hips', 0.007)
    p.spike(grip + (0, 0.02, 0.012), grip + (0, 0.05, -0.006), 0.008, 'MetalLight', 'Hips', 4, steps=1, blunt=0.6)
    p.sheet([[hip + (0, 0.105, 0.03), hip + (0, 0.105, -0.03)], [hip + (side * -0.012, 0.045, 0.03), hip + (side * -0.012, 0.045, -0.03)]][::side], 'CharLeatherDark', 'Hips', 0.01, 60)
    for k in range(7):
        a = side * (22 + k * 8)
        c = around(a, 0.905, 0.04)
        p.tube([c + (0, -0.024, 0), c + (0, 0.018, 0), c + (0, 0.032, 0)], [0.0095, 0.0095, 0.003], 'CharBrass', 'Hips', 6, 60)
    cuff(p, side, 0.36, 0.1, 0.03, 0.014, 'Leather', 'leg', steps=3, thickness=0.012)
    cuff(p, side, 0.362, 0.338, 0.036, 0.036, 'CharLeatherDark', 'leg', steps=1, thickness=0.012)
    heel = np.array((side * 0.135, 0.09, -0.088))
    foot = 'FootR' if side > 0 else 'FootL'
    p.tube([(side * 0.135 + math.sin(a) * 0.09, 0.088, math.cos(a) * 0.092) for a in np.linspace(math.pi * 0.35, math.pi * 1.65, 9)], [0.0085] * 9, 'MetalLight', foot, 5, 70)
    p.tube([heel, heel + (0, 0.006, -0.045)], [0.008, 0.007], 'MetalLight', foot, 5, 60)
    star = heel + (0, 0.006, -0.056)
    for k in range(6):
        a = math.tau * k / 6
        p.spike(star, star + (0, math.sin(a) * 0.03, math.cos(a) * 0.03), 0.0085, 'Gold', foot, 4, steps=1)
g.part('Corpo', p)
g.finish(mannequin('ClothKhaki', 'Denim'), 1.3)
