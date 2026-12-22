from BICHOS_gente import *

g = Gear('bandido_couro')
p = Pile()


def opening(y): return 24 + smooth(1.33, 0.95, y) * 14


rows = []
for i in range(21):
    t = i / 20
    rows.append([around(opening(y) + (360 - 2 * opening(y)) * t, min(y, 1.338), 0.026) + (0, max(0, y - 1.338), 0) for y in (1.352, 1.3, 1.2, 1.1, 1.0, 0.94)])
p.sheet(rows[::-1], lambda u, v: 'BrassDark' if u < 0.05 or u > 0.95 else 'CharLeatherDark', lambda q: torso_skin(q, 0.34), 0.016, 60, 'Leather')


def bandolier(phase, lift):
    path = []
    for i in range(33):
        a = -180 + 360 * i / 32
        y = 1.145 + 0.182 * math.cos(math.radians(a - phase))
        path.append((around(a, y, lift), outward(a, y), a))
    rows = []
    for i, (q, n, a) in enumerate(path):
        t = unit(path[(i + 1) % 32][0] - path[(i - 1) % 32][0])
        w = np.cross(n, t) * 0.03
        rows.append([q - w, q + w])
    p.sheet(rows, 'Leather', lambda q: torso_skin(q, 0.2), 0.014, 60, 'CharLeatherDark')
    for i, (q, n, a) in enumerate(path[:-1]):
        if i % 1 or abs(a) > 78: continue
        t = unit(path[(i + 1) % 32][0] - path[(i - 1) % 32][0])
        w = np.cross(n, t)
        w = w if w[1] > 0 else -w
        c = q + n * 0.016
        p.tube([c - w * 0.034, c + w * 0.012, c + w * 0.03, c + w * 0.042], [0.0105, 0.0105, 0.0085, 0.002], lambda r, c=c, w=w: 'Coin' if (r - c) @ w > 0.018 else 'CharBrass', lambda r: torso_skin(r, 0.2), 6, 60)


bandolier(48, 0.034)
bandolier(-48, 0.047)
band(p, 0.935, 0.036, 0.034, 'Leather', lambda q: torso_skin(q, 0), thickness=0.014)
star = around(0, 0.935, 0.05)
p.tube([star + (0, 0, -0.006), star + (0, 0, 0.004)], [0.052, 0.048], 'Rust' if False else 'BrassDark', 'Hips', 12, 50)
for k in range(5):
    a = math.tau * k / 5 + math.pi / 2
    p.spike(star + (0, 0, 0.005), star + (math.cos(a) * 0.04, math.sin(a) * 0.04, 0.006), 0.014, 'Gold', 'Hips', 4, steps=1, flat=0.5)
hip = around(82, 0.84, 0.056)
lean = euler(-8, 0, 6)
p.block(hip, (0.05, 0.19, 0.1), 'Leather', 'Hips', 0.014, lean, taper=(1.0, 1.35))
p.block(hip + lean @ np.array((0.003, 0.05, 0)), (0.058, 0.024, 0.13), 'CharLeatherDark', 'Hips', 0.007, lean)
grip = hip + lean @ np.array((0, 0.1, -0.024))
p.tube([grip + (0, -0.025, 0.018), grip + (0, 0.022, 0), grip + (0, 0.06, -0.036)], [(0.0135, 0.023), (0.0155, 0.024), (0.0165, 0.028)], 'WoodDark', 'Hips', 7, 60)
p.block(grip + (0, 0.0, 0.044), (0.023, 0.042, 0.052), 'MetalDark', 'Hips', 0.007)
flask = around(-104, 0.86, 0.082)
p.sphere(flask, (0.078, 0.078, 0.034), 'Canvas', 'Hips', facing(outward(-104, 0.86)), 7, 14)
p.tube([flask + (0, 0.066, 0), flask + (0, 0.094, 0)], [0.02, 0.018], 'WoodDark', 'Hips', 8, 40, up=(0, 0, 1))
turn = facing(outward(-104, 0.86))
p.tube([flask + turn @ np.array((math.cos(a) * 0.08, math.sin(a) * 0.08, 0)) for a in np.linspace(0, math.tau, 15)], [0.009] * 15, 'Leather', 'Hips', 5, 70, caps=False)
cloth = []
for i in range(6):
    t = i / 5
    c = around(-42 - 4 * t, 0.91, 0.052 + 0.02 * t) * (1, 0, 1) + (0, 0.91 - 0.4 * t, 0)
    n = outward(-42, 0.91)
    s = np.cross((0, 1, 0), n)
    w = 0.07 + 0.012 * t
    cloth.append([c - s * w + n * 0.006 * math.sin(t * 7), c + n * 0.014, c + s * w - n * 0.006 * math.sin(t * 7)])
p.sheet(cloth, lambda u, v: 'BlossomYellowDark' if 0.7 < u < 0.86 else 'TimberRed', lambda q: torso_skin(q, 0, 0.6, 0.9, 0.55), 0.014, 60, 'TimberRedDark')

rust = lambda q: {'ArmL': np.full(len(q), 0.72), 'Torso': np.full(len(q), 0.28)}
shoulder = np.array((-0.318, 1.262, 0))
for k, (drop, out, size) in enumerate(((0.05, -0.012, 0.128), (0.0, -0.03, 0.122), (-0.052, -0.038, 0.112))):
    tilt = euler(0, 0, 30 + k * 12)
    p.sphere(shoulder + (out, drop - 0.018, 0), (size, 0.066, size * 1.02), ('Rust', 'MetalPlateDark', 'Rust')[k] if False else ('SandstoneDark', 'BrassDark', 'SandstoneDark')[k], rust, tilt, 5, 14, bottom=0.55, shell=0.12)
for x, y, z in ((-0.36, 1.365, 0.0), (-0.335, 1.35, 0.075), (-0.335, 1.35, -0.075)):
    base = np.array((x, y - 0.025, z))
    p.spike(base, base + unit(np.array((-0.55, 1, z * 5))) * 0.12, 0.026, 'Bone', rust, 7, steps=2)
strap = [around(-78, 1.32, 0.032), around(-40, 1.27, 0.062), around(0, 1.215, 0.068), around(40, 1.16, 0.064), around(80, 1.12, 0.05)]

for side in (-1, 1):
    cuff(p, side, 0.95, 0.83, 0.014, 0.01, 'CharLeatherDark' if side < 0 else 'Leather', steps=2, thickness=0.013)
    for y in (0.925, 0.86): cuff(p, side, y, y - 0.018, 0.02, 0.02, 'BrassDark', steps=1, thickness=0.01)
    cuff(p, side, 0.55, 0.37, 0.018, 0.022, 'Leather', 'leg', steps=2, thickness=0.013)
    c, w, d = leg_at(0.45)
    p.block((side * 0.135, 0.452, d + 0.036), (0.13, 0.14, 0.036), 'SandstoneDark', lambda q: leg_skin(np.asarray(q) * (1, 0, 1) + (0, 0.45, 0)), 0.013)
    p.spike((side * 0.135, 0.455, d + 0.05), (side * 0.135, 0.462, d + 0.105), 0.022, 'Bone', lambda q: leg_skin(np.asarray(q) * (1, 0, 1) + (0, 0.45, 0)), 6, steps=1)
    for k in range(4): cuff(p, side, 0.33 - k * 0.055, 0.296 - k * 0.055, 0.014, 0.012, 'Canvas' if k % 2 else 'Hay', 'leg', steps=1, thickness=0.012)

hood = Clay(0.0135, 0.05)
hood.box((0, 1.668, -0.022), (0.274, 0.21, 0.252), 'Head', 0.02, None, 0.115)
hood.cone((0, 1.5, -0.22), (0, 1.38, -0.27), 0.13, 0.05, 'Head', 0.08)
hood.box((0, 1.52, 0.14), (0.232, 0.2, 0.3), 'Head', 0.02, None, 0.07, cut=True)
hood.box((0, 1.6, -0.02), (0.25, 0.236, 0.23), 'Head', 0.01, None, 0.09, cut=True)
hood.box((0, 1.28, 0), (0.5, 0.09, 0.5), 'Head', 0.02, None, 0.02, cut=True)
hood.crisp = 0
p.join(hood.mesh(620, 'CharLeatherDark').reskin('Head'))
for y, tone in ((1.735, 'Leather'), (1.555, 'Leather')):
    ring = []
    for i in range(23):
        a = math.radians(44 + 272 * i / 22)
        s_, c_ = math.sin(a), math.cos(a)
        q = 5.0
        r = (abs(s_ / 0.28) ** q + abs(c_ / 0.258) ** q) ** (-1 / q)
        ring.append(np.array((s_ * r, y - 0.02 * abs(c_), c_ * r - 0.022)))
    p.sheet([[k - (0, 0.02, 0), k + (0, 0.02, 0)] for k in ring][::-1], tone, 'Head', 0.014, 60)
    for k in ring[1:-1:2]:
        n = unit(k * (1, 0, 1))
        p.sphere(k + n * 0.008, (0.011, 0.011, 0.007), 'Brass', 'Head', facing(n), 3, 6)
for side in (-1, 1):
    braid = np.array((side * 0.262, 1.5, 0.05))
    for k in range(5): p.sphere(braid + (side * 0.012 * math.sin(k * 1.3), -0.045 * k, 0.012 * math.cos(k)), (0.028 - 0.002 * k, 0.031, 0.026 - 0.002 * k), 'Rope' if k % 2 == 0 else 'Hay', 'Head', None, 4, 7)
    p.sphere(braid + (0, -0.215, 0), 0.02, 'Stained', 'Head', None, 4, 6)
    p.spike(braid + (0, -0.225, 0), braid + (side * 0.01, -0.31, 0), 0.018, 'TimberRed', 'Head', 5, steps=1, flat=0.4)
skull = Clay(0.0125, 0.05)
skull.ball((0, 1.862, 0.12), (0.182, 0.115, 0.2), 'Head')
skull.cone((-0.07, 1.86, 0.24), (-0.05, 1.7, 0.335), 0.094, 0.05, 'Head', 0.06, True)
skull.cone((0, 1.83, 0.27), (0, 1.665, 0.35), 0.09, 0.052, 'Head', 0.06)
skull.cone((-0.12, 1.875, 0.15), (-0.215, 1.89, 0.1), 0.07, 0.05, 'Head', 0.05, True)
skull.ball((-0.118, 1.822, 0.272), (0.05, 0.052, 0.06), 'Head', 0.02, euler(0, -26, 16), True, True)
skull.ball((-0.026, 1.69, 0.39), (0.017, 0.036, 0.03), 'Head', 0.012, euler(-20, 0, -10), True, True)
skull.box((0, 1.64, 0), (0.3, 0.13, 0.264), 'Head', 0.02, None, 0.08, cut=True)
skull.paint('Soot', inside(*pair(brush((-0.118, 1.822, 0.272), (0.056, 0.058, 0.068), euler(0, -26, 16)), brush((-0.026, 1.69, 0.39), (0.021, 0.041, 0.036), euler(-20, 0, -10)))))
skull.paint('PlasterCream', inside(stroke((0, 1.94, 0.26), (0, 1.8, 0.37), 0.032, 0.02)))
skull.crisp = 0.05
p.join(skull.mesh(760, 'Bone').reskin('Head'))
for side in (-1, 1):
    horn = [(side * 0.2, 1.89, 0.1), (side * 0.31, 1.885, 0.11), (side * 0.405, 1.93, 0.14), (side * 0.445, 2.02, 0.17), (side * 0.43, 2.11, 0.19)]
    p.tube(horn, [0.05, 0.046, 0.037, 0.024, 0.004], lambda q: 'BasaltDark' if q[1] > 1.985 else 'ClothBrown' if abs(q[0]) > 0.37 else 'PlasterCream', 'Head', 9, 75)
    p.tube([(side * 0.195, 1.89, 0.1), (side * 0.225, 1.889, 0.101)], [0.06, 0.057], 'BrassDark', 'Head', 9, 50)
    feather = np.array((side * 0.262, 1.79, 0.06))
    p.tube([(side * 0.24, 1.86, 0.09), feather + (0, 0.02, 0)], [0.004, 0.004], 'Rope', 'Head', 4, 60)
    p.sphere(feather + (0, 0.014, 0), 0.014, 'Stained', 'Head', None, 4, 6)
    p.spike(feather, feather + (side * 0.02, -0.13, -0.02), 0.022, 'Paper' if side > 0 else 'TimberRed', 'Head', 6, steps=3, flat=0.3)
g.part('Corpo', p)
g.finish(mannequin('ClothWhite', 'ClothBrown'), 1.25)
