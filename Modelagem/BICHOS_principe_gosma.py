from BICHOS_kit import *
from BICHOS_gosma import bone_stick, coin_piece, skull_piece

m = Model('principe_gosma')
m.bone('corpo', (0, 0, 0))
m.bone('topo', (0, 1.7, 0), 'corpo')
m.bone('coroa', (0.1, 2.62, 0.0), 'topo')
m.bone('olhos', (0, 1.72, 1.3), 'corpo')
m.bone('boca', (0, 1.02, 1.42), 'corpo')
m.bone('capa', (0, 2.25, -1.0), 'topo')

c = Clay(0.045, 0.2)
c.ball((0, 0.98, 0), (1.52, 0.98, 1.5), 'corpo')
c.ball((0, 1.62, -0.02), (1.24, 1.12, 1.22), 'topo', 0.4)
for i in range(10):
    a = math.tau * (i + 0.5) / 10
    r = 1.52 * (0.92 + 0.06 * math.sin(i * 2.4))
    s = 0.36 + 0.07 * math.sin(i * 1.7 + 1)
    c.ball((math.sin(a) * r, 0.16, math.cos(a) * r), (s * 1.2, 0.24 + 0.04 * math.sin(i * 3.1), s * 1.2), 'corpo', 0.32)
c.box((0, -0.5, 0), (4, 0.5, 4), 'corpo', 0.04, None, 0.01, cut=True)
c.cone((-0.62, 2.06, 1.04), (-0.2, 1.95, 1.2), 0.1, 0.13, 'corpo', 0.12, True)
c.ball((0.02, 0.98, 1.5), (0.5, 0.2, 0.34), 'boca', 0.07, euler(0, 0, 5), cut=True)


def drips(p):
    a = np.arctan2(p[:, 0], p[:, 2])
    return 0.62 + 0.13 * np.sin(a * 5 + 0.6) + 0.1 * np.sin(a * 9 + 2.0) + 0.09 * np.sin(a * 3) - p[:, 1]


c.paint('SlimeDark', drips)
c.paint('FleaDark', lambda p: drips(p) - 0.32)
c.paint('CharMouth', inside(brush((0.02, 0.98, 1.5), (0.535, 0.235, 0.375), euler(0, 0, 5))))
c.paint('GlacierIce', inside(stroke((-0.92, 2.1, 0.62), (-0.7, 2.36, 0.42), 0.17, 0.1), brush((-1.16, 1.72, 0.66), (0.1, 0.14, 0.22))))
for x, y, z, r in [(1.2, 1.4, -0.4, 0.17), (1.0, 1.85, -0.5, 0.11), (1.38, 0.95, 0.4, 0.13), (-1.36, 1.05, -0.1, 0.14), (-1.24, 1.5, 0.05, 0.09), (1.3, 1.2, 0.2, 0.08)]: c.paint('FleaLight', inside(brush((x, y, z), r * 1.35)))
c.crisp = 0.2
c.lips = 0.45
skin = c.mesh(1050, 'SlimeLight')
gel = skin.split(('SlimeLight', 'SlimeDark', 'FleaDark', 'FleaLight'))
held = follow(c)
skull_piece(skin, (-0.62, 0.86, 0.05), 0.5, euler(-10, -60, 12), held)
skull_piece(skin, (0.66, 1.42, -0.1), 0.4, euler(14, 66, -16), held)
bone_stick(skin, (0.4, 0.62, 0.5), (0.95, 0.82, 0.1), 0.055, held)
bone_stick(skin, (-0.86, 1.5, 0.1), (-0.5, 1.86, 0.34), 0.05, held)
for k in range(9): coin_piece(skin, (math.sin(k * 2.4) * (0.75 + 0.05 * k), 0.5 + 0.17 * k, math.cos(k * 2.4) * (0.7 + 0.03 * k)), 0.11, euler(k * 47, k * 71), held)
skin.sphere((0.04, 0.84, 1.33), (0.3, 0.1, 0.2), 'CharTongue', 'boca', euler(14), 5, 10)
for x, top, size in [(-0.27, 1.12, 0.085), (-0.1, 1.15, 0.07), (0.1, 1.17, 0.07), (0.29, 1.16, 0.085)]: skin.spike((x, top, 1.43 - abs(x) * 0.25), (x * 1.02, top - (0.2 if abs(x) > 0.2 else 0.12), 1.47 - abs(x) * 0.25), size, 'CharTeeth', 'boca', 6, steps=2)
skin.spike((0.17, 0.83, 1.44), (0.175, 0.98, 1.46), 0.06, 'CharTeeth', 'boca', 6, steps=2)
for side in (-1, 1): skin.lid((side * 0.45, 1.7, 1.13), (0.31, 0.35, 0.23), 'SlimeDark', 'corpo', 0.3 if side < 0 else 0.22, side * 16, 16, side * 18, rings=4, sides=14, grow=1.1, shell=0.1)



def mantle(p):
    low = np.clip((2.35 - np.asarray(p)[:, 1]) / 2.1, 0, 1) * 0.5
    return {'capa': 1 - low, 'corpo': low}


rows = []
for i in range(9):
    a = math.radians(108 + i * 18)
    row = []
    for t, (radius, y) in enumerate([(1.08, 2.32), (1.43, 1.86), (1.7, 1.2), (1.84, 0.6), (1.95, 0.2)]):
        ripple = 0.05 * t * math.cos(i * math.pi)
        row.append((math.sin(a) * (radius + ripple), y + 0.05 * abs(i - 4) * (t == 4), math.cos(a) * (radius + ripple)))
    rows.append(row)
skin.sheet(rows[::-1], lambda u, v: 'White' if v > 0.8 else 'ClothRed', mantle, 0.05, 50, 'Velvet')
for i in range(9):
    a = math.radians(108 + i * 18)
    skin.sphere((math.sin(a) * 1.07, 2.34, math.cos(a) * 1.07), (0.17, 0.13, 0.17), 'White', 'capa', None, 3, 6)
for i in range(8):
    a = math.radians(117 + i * 18)
    skin.sphere((math.sin(a) * 1.92, 0.42, math.cos(a) * 1.92), (0.045, 0.085, 0.045), 'EyeBlack', mantle, euler(0, math.degrees(a)), 3, 5)
for side in (-1, 1): skin.sphere((side * 0.98, 2.22, 0.2), (0.14, 0.14, 0.1), 'Gold', 'topo', euler(0, side * 78, 0), 5, 10)

crown = Pile()
sides = 24
low, high = 0.56, 0.68
ring = []
for i in range(sides):
    a = math.tau * i / sides
    peak = max(0.0, 1 - abs((i % 4) - 2) / 2.0)
    ring.append((a, 0.3 + 0.34 * peak ** 1.2))
points, faces, tones = [], [], []
for shell, (inner, sign) in enumerate(((0.0, 1), (0.055, -1))):
    for a, top in ring:
        for y, r in ((0.0, low), (top, low + (high - low) * top / 0.5)): points.append((math.sin(a) * (r - inner), y, math.cos(a) * (r - inner)))
for shell in range(2):
    for i in range(sides):
        n = (i + 1) % sides
        a, b, c1, d = (shell * sides * 2 + k for k in (i * 2, i * 2 + 1, n * 2, n * 2 + 1))
        quad = [(a, c1, d), (a, d, b)] if shell == 0 else [(a, d, c1), (a, b, d)]
        faces += quad
for i in range(sides):
    n = (i + 1) % sides
    a, b = i * 2 + 1, n * 2 + 1
    faces += [(a, b, b + sides * 2), (a, b + sides * 2, a + sides * 2)]
crown.raw(points, faces, 'Gold', 'coroa', 40)
for y, r, thick, tone in ((0.03, 0.585, 0.06, 'BrassDark'), (0.235, 0.63, 0.035, 'Coin')):
    loop = [(math.sin(math.tau * i / 16) * r, y, math.cos(math.tau * i / 16) * r) for i in range(17)]
    crown.tube(loop, [thick] * 17, tone, 'coroa', 6, 60, caps=False)
for i in range(6):
    a = math.tau * (i * 4 + 2) / sides
    r = low + (high - low) * 0.64 / 0.5
    crown.sphere((math.sin(a) * (r - 0.02), 0.68, math.cos(a) * (r - 0.02)), 0.075, 'White' if i % 2 else 'Red', 'coroa', None, 4, 7)
    gem = euler(0, math.degrees(a)) @ euler(0, 0, 45)
    crown.block((math.sin(a) * 0.635, 0.13, math.cos(a) * 0.635), (0.15, 0.15, 0.08), 'Red' if i % 2 == 0 else 'LichPurple', 'coroa', 0.03, gem)
crown.sphere((0, 0.16, 0), (0.54, 0.34, 0.54), 'Velvet', 'coroa', None, 6, 14, bottom=0.6)
crown.moved(euler(-7, 0, -11), (0.1, 2.6, 0.0))
skin.join(crown)
m.part('Corpo', skin)
m.part('Gel', gel)
eyes = Pile()
for side in (-1, 1):
    eyes.sphere((side * 0.45, 1.7, 1.13), (0.31, 0.35, 0.23), 'EyeWhite', 'olhos', euler(0, side * 18), 9, 14)
    eyes.sphere((side * 0.42, 1.65, 1.298), (0.14, 0.18, 0.09), 'EyeBlack', 'olhos', euler(0, side * 14), 7, 12)
    eyes.sphere((side * 0.42 - 0.05, 1.74, 1.375), (0.045, 0.055, 0.03), 'White', 'olhos', None, 4, 7)
m.part('Olhos', eyes, 'olhos')
m.finish(zoom=1.4)
