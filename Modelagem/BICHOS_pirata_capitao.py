from BICHOS_gente import *

g = Gear('pirata_capitao')
p = Pile()
coat, trim, gold = 'HullRed', 'Gold', 'Gold'


def opening(y): return 20 + smooth(1.33, 0.95, y) * 10 + smooth(0.95, 0.5, y) * 62


tops = [1.352, 1.3, 1.22, 1.12, 1.02, 0.95]
rows = []
for i in range(23):
    t = i / 22
    row = []
    for y in tops:
        a = opening(y) + (360 - 2 * opening(y)) * t
        row.append(around(a, min(y, 1.338), 0.022 + 0.006 * smooth(1.05, 0.95, y)) + (0, max(0, y - 1.338), 0))
    rows.append(row)
p.sheet(rows[::-1], lambda u, v: trim if u < 0.045 or u > 0.955 else coat, lambda q: torso_skin(q, 0.34), 0.014, 60, 'Velvet')
rows = []
for i in range(23):
    t = i / 22
    row = []
    for k, y in enumerate((0.955, 0.86, 0.74, 0.62, 0.5, 0.45)):
        a = opening(y) + (360 - 2 * opening(y)) * t
        flare = 0.03 + (0.95 - y) * 0.26 + 0.014 * k * math.cos(t * math.tau * 5)
        row.append(around(a, max(y, 0.8), flare) * (1, 0, 1) + (0, y, 0))
    rows.append(row)
p.sheet(rows[::-1], lambda u, v: trim if u < 0.045 or u > 0.955 or v > 0.9 else coat, lambda q: torso_skin(q, 0, 0.62, 0.9, 0.5), 0.014, 60, 'Velvet')
for side in (-1, 1):
    lapel = []
    for y, w in ((1.345, 0.02), (1.27, 0.075), (1.17, 0.07), (1.07, 0.045), (0.99, 0.012)):
        a = opening(y)
        lapel.append([around(side * (a + 1), min(y, 1.338), 0.036), around(side * (a + 1 + w * 230), min(y, 1.338), 0.04)])
    p.sheet(lapel if side > 0 else [r[::-1] for r in lapel], 'Velvet', lambda q: torso_skin(q, 0.3), 0.012, 50, trim)
    for k in range(4):
        y = 1.24 - k * 0.075
        spot = around(side * (opening(y) + 7), y, 0.046)
        p.sphere(spot, (0.014, 0.014, 0.008), gold, lambda q: torso_skin(q, 0.3), facing(outward(side * (opening(y) + 7), y)), 3, 8)
    cuff(p, side, 0.93, 0.805, 0.012, 0.034, coat, steps=2, thickness=0.014)
    cuff(p, side, 0.935, 0.918, 0.017, 0.017, trim, steps=1, thickness=0.014)
    for k in range(2): p.sphere((side * (0.31 + 0.092), 0.88 - k * 0.035, 0.0), (0.008, 0.012, 0.012), gold, arm_skin, None, 3, 7)
    c, w, d = arm_at(1.262)
    p.sphere((side * 0.302, 1.292, 0), (0.105, 0.034, 0.1), gold, lambda q: {('ArmR' if side > 0 else 'ArmL'): np.full(len(q), 0.7), 'Torso': np.full(len(q), 0.3)}, euler(0, 0, -side * 28), 5, 14, bottom=0.6)
    for k in range(9):
        a = math.radians(-100 + k * 25)
        base = np.array((side * (0.315 + math.cos(a) * 0.098), 1.272 - math.cos(a) * 0.052, math.sin(a) * 0.1))
        p.spike(base, base + (side * 0.012, -0.05, 0), 0.011, 'BrassDark', 'ArmR' if side > 0 else 'ArmL', 4, steps=1, blunt=0.7)
collar = []
for i in range(13):
    a = 24 + 312 * i / 12
    collar.insert(0, [around(a, 1.338, -0.05 + 0.02 * abs(math.cos(math.radians(a / 2)))) + (0, 0.016, 0), around(a, 1.338, -0.045 + 0.012) + (0, 0.066, -0.012)])
p.sheet(collar, lambda u, v: coat, lambda q: {'Torso': np.ones(len(q))}, 0.014, 60, 'Velvet')

band(p, 0.965, 0.034, 0.034, 'CharLeatherDark', lambda q: torso_skin(q, 0), thickness=0.012)
buckle = around(0, 0.965, 0.045)
p.block(buckle, (0.105, 0.09, 0.018), gold, 'Hips', 0.008)
p.block(buckle + (0, 0, 0.006), (0.066, 0.052, 0.016), 'CharLeatherDark', 'Hips', 0.005)
p.block(buckle + (0.01, 0, 0.014), (0.05, 0.012, 0.012), gold, 'Hips', 0.004)
sash = []
for i in range(27):
    a = -180 + 360 * i / 26
    sash.append(np.array(around(a, 1.02, 0.026)))
p.sheet([[q - (0, 0.03, 0), q + (0, 0.034, 0)] for q in sash][::-1], 'ClothRed', lambda q: torso_skin(q, 0), 0.02, 60)
strap = []
for i in range(25):
    a = -180 + 360 * i / 24
    y = 1.15 + 0.175 * math.cos(math.radians(a - 52))
    n = outward(a, y)
    strap.append((around(a, y, 0.032), n))
rows = []
for i, (q, n) in enumerate(strap):
    t = unit(strap[(i + 1) % 24][0] - strap[(i - 1) % 24][0])
    w = np.cross(n, t) * 0.026
    rows.append([q - w, q + w])
p.sheet(rows, 'Leather', lambda q: torso_skin(q, 0.2), 0.012, 60)

hip = around(-96, 0.9, 0.07)
blade = [hip + (0.0, 0.05, 0.06), hip + (-0.012, -0.08, -0.02), hip + (-0.022, -0.22, -0.11), hip + (-0.03, -0.36, -0.23)]
p.tube(blade, [(0.017, 0.034), (0.017, 0.036), (0.016, 0.034), (0.008, 0.012)], 'CharLeatherDark', 'Hips', 8, 60, 1.0, (1, 0, 0))
p.tube([blade[3] + (0.001, 0.04, 0.025), blade[3] + (0, -0.006, -0.004)], [(0.017, 0.026), (0.008, 0.012)], gold, 'Hips', 8, 60, 1.0, (1, 0, 0))
p.tube([blade[0] + (0, -0.015, -0.007), blade[0] + (0, 0.004, 0.002)], [(0.022, 0.04), (0.022, 0.04)], gold, 'Hips', 8, 50, 1.0, (1, 0, 0))
p.sphere(blade[0] + (0, 0.02, 0.01), (0.036, 0.012, 0.048), gold, 'Hips', euler(-28), 4, 10)
p.tube([blade[0] + (0, 0.02, 0.01), blade[0] + (0.002, 0.075, 0.042), blade[0] + (0.002, 0.115, 0.05)], [0.013, 0.0135, 0.015], 'Soot', 'Hips', 7, 60)
p.sphere(blade[0] + (0.002, 0.127, 0.052), 0.019, gold, 'Hips', None, 4, 8)
guard = [blade[0] + (0, 0.022, 0.054), blade[0] + (0, 0.065, 0.086), blade[0] + (0.002, 0.112, 0.07)]
p.tube(guard, [0.006, 0.007, 0.006], gold, 'Hips', 5, 70)

hat = Pile()


def oval(a, r, q=2.9):
    s, c = math.sin(a), math.cos(a)
    return math.copysign(abs(s) ** (2 / q), s) * r, math.copysign(abs(c) ** (2 / q), c) * r


brim_top, crown_low = 1.735, 1.72
rim = []
for i in range(37):
    a = math.radians(-180 + i * 10)
    fold = abs(math.cos(1.5 * (a + math.pi)))
    fold = 1 - fold ** 1.4
    r0x, r0z = 0.25, 0.236
    reach = 0.085 + 0.085 * (1 - fold)
    rise = 0.03 + 0.125 * fold
    row = [(oval(a, r0x)[0], crown_low, oval(a, r0z)[1]), (math.sin(a) * (r0x + reach * 0.72), crown_low - 0.004 + rise * 0.18, math.cos(a) * (r0z + reach * 0.72)), (math.sin(a) * (r0x + reach * (1 - 0.18 * fold)), crown_low + rise * 0.62, math.cos(a) * (r0z + reach * (1 - 0.18 * fold))), (math.sin(a) * (r0x + reach * (1 - 0.42 * fold)), crown_low + rise, math.cos(a) * (r0z + reach * (1 - 0.42 * fold)))]
    rim.append(row)
hat.sheet(rim, lambda u, v: 'Soot', 'Head', 0.016, 60, 'Soot')
edge = [row[-1] for row in rim]
hat.tube(edge, [0.0125] * len(edge), gold, 'Head', 6, 70, caps=False)
rings = [[(oval(math.tau * s / 24, w, q)[0], y, oval(math.tau * s / 24, d, q)[1]) for s in range(24)] for y, w, d, q in ((1.7, 0.257, 0.242, 2.9), (1.79, 0.249, 0.236, 2.8), (1.87, 0.224, 0.212, 2.6), (1.93, 0.17, 0.16, 2.3), (1.958, 0.08, 0.075, 2), (1.963, 0.004, 0.004, 2))]
points = [q for ring in rings for q in ring]
faces = []
for i in range(len(rings) - 1):
    for s in range(24):
        a, b = i * 24 + s, i * 24 + (s + 1) % 24
        faces += [(a, b, b + 24), (a, b + 24, a + 24)]
hat.raw(points, faces, 'Soot', 'Head', 70)
hat.moved(euler(0, 0, 0), (0, 0.004, -0.012))
skull = np.array((0, 1.812, 0.318))
face = euler(-16)
bone = lambda x, y, z: skull + face @ np.array((x, y, z))
hat.sphere(bone(0, 0.012, 0), (0.04, 0.038, 0.017), 'Bone', 'Head', face, 5, 12)
hat.block(bone(0, -0.026, 0.002), (0.042, 0.026, 0.024), 'Bone', 'Head', 0.006, face)
for side in (-1, 1):
    hat.sphere(bone(side * 0.0155, 0.008, 0.0135), (0.011, 0.0125, 0.006), 'EyeBlack', 'Head', face, 3, 7)
    hat.tube([bone(-side * 0.075, -0.05, -0.006), bone(side * 0.075, 0.035, -0.006)], [0.0075, 0.0075], 'Bone', 'Head', 6, 60)
    for end, y in ((-side * 0.077, -0.051), (side * 0.077, 0.036)):
        hat.sphere(bone(end, y + 0.008, -0.006), 0.0105, 'Bone', 'Head', None, 3, 6)
        hat.sphere(bone(end + math.copysign(0.004, end), y - 0.007, -0.006), 0.0105, 'Bone', 'Head', None, 3, 6)
hat.spike(bone(0, -0.0, 0.017), bone(0, -0.012, 0.017), 0.004, 'EyeBlack', 'Head', 4, steps=1)
plume = []
for i in range(11):
    t = i / 10
    center = np.array((-0.235 - 0.075 * math.sin(t * 2.6), 1.79 + 0.33 * math.sin(t * 1.9), 0.05 - 0.4 * t - 0.05 * t * t))
    width = 0.062 * math.sin(math.pi * min(1, t * 0.84 + 0.14)) + 0.004
    lean = np.array((0.75, math.cos(t * 1.9) * 0.6, 0.55)) * width
    notch = 1.0 if i % 2 else 0.78
    plume.append([center + lean * notch + (0, 0, 0.012), center + (0, 0, -0.012), center - lean * notch + (0, 0, 0.012)])
hat.sheet(plume, lambda u, v: 'Red' if u < 0.72 else 'BlossomYellow', 'Head', 0.012, 60, 'Red')
p.join(hat)

p.tube([around(88, 1.52, 0.026, True) + (0.004, 0.016 * math.cos(a), 0.016 * math.sin(a)) for a in np.linspace(0, math.tau, 11)], [0.0045] * 11, gold, 'Head', 5, 70, caps=False)
for side in (-1, 1):
    cuff(p, side, 0.36, 0.245, 0.018, 0.04, 'Leather', 'leg', steps=2, thickness=0.014)
    cuff(p, side, 0.248, 0.09, 0.014, 0.01, 'CharLeatherDark', 'leg', steps=2, thickness=0.01)
g.part('Corpo', p)
g.finish(mannequin('ClothWhite', 'ClothNavy'), 1.35)
