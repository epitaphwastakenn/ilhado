from BICHOS_kit import *

m = Model('lagarto')
m.bone('corpo', (0, 0.26, 0))
m.bone('quadril', (0, 0.26, -0.16), 'corpo')
m.bone('pescoco', (0, 0.3, 0.26), 'corpo')
m.bone('cabeca', (0, 0.36, 0.44), 'pescoco')
m.bone('mandibula', (0, 0.335, 0.47), 'cabeca')
m.bone('olhos', (0, 0.44, 0.53), 'cabeca')
m.bone('golaE', (-0.03, 0.34, 0.4), 'cabeca', True)
for i, p in enumerate([(0, 0.26, -0.36), (0, 0.23, -0.58), (0, 0.17, -0.8)]): m.bone('cauda%d' % (i + 1), p, 'quadril' if i == 0 else 'cauda%d' % i)
for tag, z in (('F', 0.2), ('T', -0.24)):
    m.bone('perna%sE' % tag, (-0.12, 0.25, z), None, True)
    m.bone('canela%sE' % tag, (-0.32, 0.31, z - 0.03 if tag == 'F' else z - 0.05), 'perna%sE' % tag, True)
    m.bone('pe%sE' % tag, (-0.36, 0.055, z + 0.05), 'canela%sE' % tag, True)

c = Clay(0.0105, 0.03)
c.ball((0, 0.27, 0.15), (0.165, 0.135, 0.2), 'corpo')
c.ball((0, 0.26, -0.07), (0.17, 0.135, 0.24), 'corpo', 0.06)
c.ball((0, 0.262, -0.26), (0.135, 0.115, 0.15), 'quadril', 0.06)
c.cone((0, 0.3, 0.26), (0, 0.365, 0.44), 0.105, 0.09, 'pescoco', 0.06)
c.ball((0, 0.385, 0.5), (0.122, 0.092, 0.13), 'cabeca', 0.04)
c.cone((0, 0.375, 0.58), (0, 0.362, 0.75), 0.082, 0.046, 'cabeca', 0.04)
c.ball((-0.078, 0.44, 0.53), 0.052, 'cabeca', 0.025, None, True)
c.box((0, 0.28, 0.62), (0.2, 0.055, 0.2), 'cabeca', 0.012, euler(-3), 0.005, cut=True)
c.chain([(0, 0.262, -0.34), (0, 0.235, -0.58), (0, 0.17, -0.8), (0, 0.1, -1.0), (0, 0.075, -1.16)], [0.1, 0.076, 0.052, 0.03, 0.008], ['cauda1', 'cauda2', 'cauda3', 'cauda3'], 0.05)
for tag, z in (('F', 0.2), ('T', -0.24)):
    back = 0.03 if tag == 'F' else 0.05
    big = 1.0 if tag == 'F' else 1.2
    c.cone((-0.1, 0.255, z), (-0.32, 0.31, z - back), 0.062 * big, 0.044 * big, 'perna%sE' % tag, 0.04, True)
    c.cone((-0.32, 0.31, z - back), (-0.36, 0.055, z + 0.05), 0.045 * big, 0.031, 'canela%sE' % tag, 0.012, True)
    c.ball((-0.363, 0.03, z + 0.075), (0.042, 0.027, 0.05), 'pe%sE' % tag, 0.02, None, True)
    for k in range(4):
        a = math.radians(-46 + k * 32)
        c.cone((-0.363, 0.026, z + 0.08), (-0.363 - math.sin(a) * 0.098, 0.014, z + 0.08 + math.cos(a) * 0.104), 0.02, 0.014, 'pe%sE' % tag, 0.008, True)
c.box((0, -0.25, 0), (2, 0.25, 3), 'corpo', 0.006, None, 0.002, cut=True)
c.paint('Sand', lambda p: np.where(np.abs(p[:, 0]) < 0.2, 0.205 + 0.05 * np.clip((p[:, 2] - 0.3) * 4, 0, 1.9) - 0.06 * np.clip((-0.4 - p[:, 2]) * 2, 0, 1.5) - p[:, 1], -1.0))
for z, r in [(0.2, 0.036), (0.06, 0.042), (-0.09, 0.044), (-0.23, 0.04), (-0.38, 0.034), (-0.51, 0.03), (-0.64, 0.028), (-0.76, 0.026), (-0.88, 0.024), (-1.0, 0.024)]:
    c.paint('RedRockDark', lambda p, z=z, r=r: np.where((np.abs(p[:, 0]) < 0.2) & (p[:, 2] < 0.3), np.minimum(r - np.abs(p[:, 2] - z + np.abs(p[:, 0]) * 0.55), p[:, 1] - (0.265 + np.clip((z + 0.3) * 0.32, -0.24, 0))), -1.0))
c.paint('RedRockDark', inside(*pair(stroke((-0.095, 0.4, 0.6), (-0.1, 0.42, 0.42), 0.034, 0.02))))
c.paint('CharMouth', lambda p: np.where((p[:, 2] > 0.46) & (p[:, 1] < 0.345), 0.345 - p[:, 1], -1.0))
c.crisp = 0.085
skin = c.mesh(1500, 'RedRock')
j = Clay(0.0095, 0.05)
j.cone((0, 0.318, 0.47), (0, 0.315, 0.745), 0.098, 0.05, 'mandibula', 0.02)
j.box((0, 0.392, 0.62), (0.2, 0.062, 0.26), 'mandibula', 0.01, euler(-2), 0.005, cut=True)
j.paint('CharMouth', lambda p: np.minimum(p[:, 1] - 0.318, 0.088 - np.abs(p[:, 0]) * (1 + np.clip((p[:, 2] - 0.5) * 2.2, 0, 1))))
skin.join(j.mesh(170, 'Sand').reskin('mandibula'))
skin.sphere((0, 0.332, 0.62), (0.036, 0.013, 0.1), 'CharTongue', 'mandibula', None, 4, 8)
for side in (-1, 1):
    for k in range(4):
        x, z = 0.066 - k * 0.008, 0.56 + k * 0.05
        skin.spike((side * x, 0.345, z), (side * x, 0.312, z + 0.004), 0.011, 'CharTeeth', 'cabeca', 4, steps=1)
        skin.spike((side * (x - 0.006), 0.325, z + 0.022), (side * (x - 0.006), 0.355, z + 0.026), 0.01, 'CharTeeth', 'mandibula', 4, steps=1)
    skin.sphere((side * 0.022, 0.392, 0.775), (0.008, 0.007, 0.008), 'EyeBlack', 'cabeca', None, 3, 5)
    skin.lid((side * 0.095, 0.448, 0.54), (0.042, 0.04, 0.042), 'RedRockDark', 'cabeca', 0.33, side * 20, 14, side * 52, rings=3, sides=9, grow=1.16, shell=0.14)
    name = 'golaE' if side < 0 else 'golaD'
    rows = []
    for i in range(10):
        a = math.radians(-9 + i * 20.6)
        edge = 0.335 + (0.035 if i % 2 else 0.0) - 0.05 * abs(math.cos(a)) ** 2
        row = []
        for r in (0.06, 0.16, 0.255, edge):
            row.append((side * (0.02 + math.sin(a) * r), 0.345 + math.cos(a) * r * 0.92, 0.4 - (r - 0.06) * 0.28 + (0.012 if i % 2 else -0.012) * r * 4))
        rows.append(row)
    if side < 0: rows = [row[::-1] for row in rows]
    order = ('ClothOrange', 'Fire', 'Red')
    skin.sheet(rows, (lambda u, v, side=side: order[min(2, int(round((1 - v if side < 0 else v) * 2)))]), name, 0.012, 40, 'RedRockDark')
for i in range(8):
    z = 0.24 - i * 0.085
    y = 0.4 - max(0, i - 3) * 0.008 if z > -0.33 else 0.345
    skin.spike((0, y - 0.022, z), (0, y + 0.05 - i * 0.002, z - 0.045), 0.024, 'BlossomYellow', 'corpo' if z > -0.12 else 'quadril', 5, steps=1, flat=0.5)
for i in range(5):
    z = -0.45 - i * 0.095
    y = 0.262 + 0.068 - i * 0.034
    skin.spike((0, y - 0.02, z), (0, y + 0.038 - i * 0.003, z - 0.04), 0.02 - i * 0.002, 'BlossomYellow', 'cauda1' if i < 2 else 'cauda2' if i < 4 else 'cauda3', 5, steps=1, flat=0.5)
m.part('Corpo', skin)
eyes = Pile()
for side in (-1, 1):
    eyes.sphere((side * 0.095, 0.448, 0.54), (0.041, 0.039, 0.041), 'BlossomYellow', 'olhos', euler(0, side * 52), 6, 10)
    eyes.sphere((side * 0.124, 0.448, 0.563), (0.009, 0.026, 0.01), 'EyeBlack', 'olhos', euler(0, side * 52), 4, 6)
m.part('Olhos', eyes, 'olhos')
m.finish(zoom=1.55)
