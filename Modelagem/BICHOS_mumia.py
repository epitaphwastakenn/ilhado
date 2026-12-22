from BICHOS_kit import *

m = Model('mumia')
m.bone('corpo', (0, 0.94, 0))
m.bone('peito', (0, 1.12, 0.0), 'corpo')
m.bone('cabeca', (0, 1.56, 0.06), 'peito')
m.bone('mandibula', (0, 1.7, 0.1), 'cabeca')
m.bone('olhos', (0, 1.8, 0.22), 'cabeca')
m.bone('bracoE', (-0.27, 1.46, 0.04), 'peito', True)
m.bone('antebracoE', (-0.31, 1.36, 0.34), 'bracoE', True)
m.bone('maoE', (-0.27, 1.41, 0.62), 'antebracoE', True)
m.bone('pernaE', (-0.12, 0.9, 0.0), None, True)
m.bone('canelaE', (-0.14, 0.5, 0.045), 'pernaE', True)
m.bone('peE', (-0.14, 0.1, 0.0), 'canelaE', True)
m.bone('tiraE', (-0.31, 1.3, 0.36), 'antebracoE')
m.bone('tiraD', (0.28, 1.36, 0.6), 'antebracoD')
m.bone('tiraC', (0.1, 1.72, -0.06), 'cabeca')
m.bone('saiote', (0, 0.95, 0.13), 'corpo')

random = np.random.default_rng(11)
cloths = ('MummyCloth', 'Paper', 'Canvas', 'MummyCloth', 'Paper')
c = Clay(0.0115, 0.035)


def wrapped(a, b, ra, rb, count, bone, both=False, skip=(), wobble=11, flat=1.0, start=0):
    a, b = np.array(a, float), np.array(b, float)
    size = np.linalg.norm(b - a)
    c.tint = 'RootDark'
    if flat < 1:
        for t in (0.18, 0.5, 0.82):
            r = (ra + (rb - ra) * t) * 0.88
            c.ball(a + (b - a) * t, (r, size * 0.42, r * flat), bone, 0.03, euler(-math.degrees(math.atan2(-(b - a)[2], (b - a)[1]))), both)
    else: c.cone(a, b, ra * 0.86, rb * 0.86, bone, 0.01, both)
    frame = facing(b - a, (0, 0, 1) if abs(unit(b - a)[1]) > 0.7 else (0, 1, 0))
    for i in range(count):
        t = (i + 0.5) / count
        if i in skip: continue
        r = (ra + (rb - ra) * t) * random.uniform(0.98, 1.07)
        c.tint = cloths[(i + start) % 5]
        turn = frame @ euler(random.uniform(-wobble, wobble), random.uniform(-wobble, wobble))
        c.ball(a + (b - a) * t, (r, r * flat, size / count * 0.92), bone, 0.006, turn, both)


wrapped((0, 0.86, 0.0), (0, 1.12, 0.0), 0.185, 0.17, 4, 'corpo', flat=0.76)
wrapped((0, 1.1, 0.0), (0, 1.5, 0.05), 0.175, 0.245, 6, 'peito', flat=0.68, start=2)
wrapped((0, 1.48, 0.05), (0, 1.62, 0.08), 0.09, 0.085, 2, 'cabeca', start=1)
for side in (-1, 1):
    tag = 'E' if side < 0 else 'D'
    wrapped((side * 0.115, 0.92, 0.0), (side * 0.14, 0.52, 0.045), 0.118, 0.088, 5, 'perna' + tag, start=1 if side < 0 else 3, skip=() if side < 0 else (3,))
    wrapped((side * 0.14, 0.5, 0.045), (side * 0.14, 0.11, 0.0), 0.088, 0.064, 5, 'canela' + tag, start=0 if side < 0 else 2, skip=(2,) if side < 0 else ())
    c.tint = 'Paper'
    c.ball((side * 0.142, 0.052, 0.055), (0.07, 0.052, 0.12), 'pe' + tag, 0.02)
    c.tint = 'MummyCloth'
    c.ball((side * 0.142, 0.075, 0.02), (0.073, 0.058, 0.045), 'pe' + tag, 0.006, euler(-24))
    c.ball((side * 0.27, 1.46, 0.04), 0.1, 'braco' + tag, 0.02)
    wrapped((side * 0.27, 1.46, 0.05), (side * 0.31, 1.37, 0.33), 0.09, 0.068, 4, 'braco' + tag, start=2, skip=(2,) if side > 0 else ())
wrapped((-0.31, 1.36, 0.35), (-0.27, 1.41, 0.61), 0.068, 0.052, 4, 'antebracoE', start=1)
wrapped((0.31, 1.36, 0.35), (0.3, 1.373, 0.42), 0.066, 0.06, 1, 'antebracoD', start=1)
wrapped((0.283, 1.395, 0.53), (0.27, 1.41, 0.61), 0.052, 0.05, 1, 'antebracoD', start=3)
c.tint = 'RootDark'
c.ball((0, 1.78, 0.085), (0.148, 0.172, 0.158), 'cabeca', 0.02)
for y, w, d, tilt, roll, tone in [(1.655, 0.138, 0.142, 8, 5, 0), (1.705, 0.164, 0.17, 6, -6, 1), (1.748, 0.166, 0.176, 3, 5, 2), (1.85, 0.17, 0.18, -5, 7, 2), (1.893, 0.158, 0.168, -9, -7, 0), (1.932, 0.125, 0.135, -12, 5, 1)]:
    c.tint = cloths[tone]
    c.ball((0, y, 0.082), (w, 0.042, d), 'cabeca', 0.005, euler(tilt, 0, roll))
c.tint = 'Paper'
c.ball((0, 1.81, 0.02), (0.172, 0.04, 0.172), 'cabeca', 0.005, euler(-34, 0, 4))
c.box((0, 1.672, 0.24), (0.075, 0.03, 0.09), 'cabeca', 0.008, None, 0.006, cut=True)
c.crisp = 0.12
cloth = c.mesh(3000, 'RootDark', symmetric=False, relax=1)

for side in (-1, 1):
    tag = 'E' if side < 0 else 'D'
    palm = np.array((side * 0.268, 1.405, 0.665))
    cloth.sphere(palm, (0.046, 0.026, 0.055), 'Bone', 'mao' + tag, None, 4, 7)
    for k in range(4):
        x = (k - 1.5) * 0.024
        a = palm + (x, 0.004, 0.035)
        b = palm + (x * 1.5, 0.022, 0.095 - abs(k - 1.5) * 0.008)
        e = palm + (x * 1.8, -0.03, 0.14 - abs(k - 1.5) * 0.012)
        cloth.tube([a, b, e], [0.0115, 0.0125, 0.003], 'Bone', 'mao' + tag, 4, 70)
    cloth.tube([palm + (-side * 0.035, 0, 0.0), palm + (-side * 0.075, 0.005, 0.045), palm + (-side * 0.075, -0.03, 0.085)], [0.012, 0.0125, 0.003], 'Bone', 'mao' + tag, 4, 70)
    for k in range(3): cloth.sphere((side * 0.142 + (k - 1) * 0.036, 0.038, 0.165 - abs(k - 1) * 0.008), (0.018, 0.02, 0.026), 'Bone', 'pe' + tag, None, 3, 5)
cloth.tube([(0.305, 1.385, 0.4), (0.292, 1.4, 0.47), (0.28, 1.413, 0.55)], [0.017, 0.012, 0.016], 'Bone', 'antebracoD', 5, 70)
cloth.tube([(0.313, 1.345, 0.4), (0.3, 1.36, 0.47), (0.283, 1.385, 0.55)], [0.015, 0.011, 0.014], 'Bone', 'antebracoD', 5, 70)
cloth.block((0, 1.668, 0.196), (0.115, 0.034, 0.05), 'Bone', 'cabeca', 0.01)
for k in range(5): cloth.block(((k - 2) * 0.021, 1.652, 0.222 - abs(k - 2) * 0.005), (0.0165, 0.026, 0.014), 'CharTeeth', 'cabeca', 0.004)
cloth.sphere((0, 1.615, 0.17), (0.074, 0.036, 0.075), 'Bone', 'mandibula', None, 5, 8)
for k in range(4): cloth.block(((k - 1.5) * 0.022, 1.632, 0.228 - abs(k - 1.5) * 0.007), (0.016, 0.022, 0.013), 'CharTeeth', 'mandibula', 0.004)

bands = ('Gold', 'Stained', 'BrassDark', 'Gold')
rows = []
for i in range(15):
    a = math.radians(-180 + i * 360 / 14)
    row = []
    for r, drop in ((0.112, 0.0), (0.168, 0.018), (0.222, 0.05), (0.272, 0.095), (0.302, 0.14)):
        x, z = math.sin(a) * r, math.cos(a) * r * 0.74
        row.append((x * (1.06 if r > 0.2 else 1), 1.562 - drop + z * 0.16 + abs(math.sin(a)) * (0.045 if r > 0.2 else 0), 0.052 + z + max(0, math.cos(a)) * drop * 0.42))
    rows.append(row)
cloth.sheet(rows[::-1], lambda u, v: bands[min(3, int(round(v * 3)))], 'peito', 0.02, 45, 'BrassDark')
cloth.sphere((0, 1.34, 0.232), (0.062, 0.066, 0.022), 'Gold', 'peito', euler(-8), 5, 10)
cloth.sphere((0, 1.342, 0.246), (0.035, 0.046, 0.022), 'LichPurple', 'peito', euler(-8), 5, 8)
for side in (-1, 1):
    cloth.spike((side * 0.05, 1.345, 0.225), (side * 0.165, 1.405, 0.2), 0.034, 'Gold', 'peito', 5, (0, -0.012, 0.01), flat=0.35)
    cloth.spike((side * 0.05, 1.33, 0.225), (side * 0.15, 1.355, 0.205), 0.028, 'BrassDark', 'peito', 5, (0, -0.012, 0.01), flat=0.35)
belt = [(math.sin(math.tau * i / 14) * 0.2, 0.955 + 0.01 * math.cos(math.tau * i / 14), math.cos(math.tau * i / 14) * 0.146) for i in range(15)]
cloth.tube(belt, [(0.02, 0.034)] * 15, 'Gold', 'corpo', 6, 50, caps=False)


def strip(points, width, color, bone, axis=(1, 0, 0), back=None):
    axis = np.array(axis, float) * width / 2
    cloth.sheet([[np.array(p) - axis * w, np.array(p) + axis * w] for p, w in points], color, bone, 0.012, 60, back)


apron = [((0, 0.965, 0.172), 0.9), ((0, 0.84, 0.196), 1.0), ((0, 0.7, 0.205), 1.08), ((0, 0.56, 0.2), 1.16), ((0, 0.47, 0.194), 1.2)]
strip(apron, 0.17, lambda u, v: ('ClothWhite', 'Stained', 'ClothWhite', 'Gold')[min(3, int(round(u * 3)))], 'saiote', back='Canvas')
strip([((-0.32, 1.33, 0.36), 1), ((-0.33, 1.2, 0.37), 0.95), ((-0.325, 1.06, 0.35), 1.0), ((-0.33, 0.93, 0.37), 0.6)], 0.06, 'Paper', 'tiraE', (0.2, 0, 1))
strip([((0.285, 1.375, 0.58), 1), ((0.29, 1.25, 0.6), 0.95), ((0.28, 1.13, 0.585), 0.8), ((0.29, 1.04, 0.6), 0.5)], 0.052, 'Canvas', 'tiraD', (0.2, 0, 1))
strip([((0.1, 1.73, -0.06), 1), ((0.13, 1.6, -0.13), 0.95), ((0.12, 1.44, -0.18), 1.0), ((0.15, 1.3, -0.22), 0.6)], 0.058, 'Paper', 'tiraC', (1, 0, -0.4))
m.part('Corpo', cloth)
eyes = Pile()
for side in (-1, 1): eyes.sphere((side * 0.058, 1.79, 0.226), (0.03, 0.02, 0.02), 'Gold', 'olhos', euler(0, side * 16, side * 14), 5, 9)
m.part('Brilho', eyes, 'olhos')
m.finish(zoom=1.12)
