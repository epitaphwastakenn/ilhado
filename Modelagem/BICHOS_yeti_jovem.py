from BICHOS_kit import *

m = Model('yeti_jovem')
m.bone('corpo', (0, 1.0, 0))
m.bone('peito', (0, 1.3, 0), 'corpo')
m.bone('cabeca', (0, 1.86, 0.16), 'peito')
m.bone('mandibula', (0, 1.84, 0.34), 'cabeca')
m.bone('olhos', (0, 2.03, 0.55), 'cabeca')
m.bone('topete', (0, 2.24, 0.2), 'cabeca')
m.bone('bracoE', (-0.62, 1.62, 0.0), 'peito', True)
m.bone('antebracoE', (-0.9, 1.14, 0.04), 'bracoE', True)
m.bone('maoE', (-0.88, 0.7, 0.24), 'antebracoE', True)
m.bone('pernaE', (-0.28, 0.78, 0.0), None, True)
m.bone('canelaE', (-0.34, 0.45, 0.09), 'pernaE', True)
m.bone('peE', (-0.34, 0.15, 0.0), 'canelaE', True)

c = Clay(0.02, 0.06)
c.ball((0, 1.42, -0.04), (0.58, 0.5, 0.44), 'peito')
c.ball((0, 1.06, 0.04), (0.5, 0.46, 0.42), 'corpo', 0.12)
c.ball((0, 0.8, 0.0), (0.42, 0.3, 0.34), 'corpo', 0.1)
c.ball((0, 1.74, -0.12), (0.52, 0.26, 0.36), 'peito', 0.12)
c.ball((-0.16, 1.46, 0.3), (0.2, 0.19, 0.14), 'peito', 0.05, None, True)
c.ball((0, 1.08, 0.36), (0.26, 0.28, 0.12), 'corpo', 0.08)
c.ball((-0.6, 1.62, 0.0), 0.28, 'bracoE', 0.12, None, True)
c.cone((-0.64, 1.58, 0.0), (-0.9, 1.14, 0.04), 0.24, 0.17, 'bracoE', 0.08, True)
c.cone((-0.9, 1.14, 0.04), (-0.88, 0.74, 0.22), 0.18, 0.2, 'antebracoE', 0.04, True)
c.ball((-0.87, 0.58, 0.32), (0.14, 0.15, 0.14), 'maoE', 0.05, None, True)
for k in range(3): c.chain([(-0.95 + k * 0.085, 0.52, 0.38 - abs(k - 1) * 0.02), (-0.97 + k * 0.095, 0.41, 0.45 - abs(k - 1) * 0.02), (-0.95 + k * 0.085, 0.32, 0.42 - abs(k - 1) * 0.02)], [0.058, 0.055, 0.045], 'maoE', 0.02, True)
c.chain([(-0.76, 0.6, 0.38), (-0.69, 0.5, 0.45), (-0.7, 0.41, 0.46)], [0.056, 0.052, 0.042], 'maoE', 0.03, True)
c.cone((-0.27, 0.82, 0.0), (-0.34, 0.45, 0.09), 0.26, 0.2, 'pernaE', 0.1, True)
c.cone((-0.34, 0.45, 0.09), (-0.34, 0.17, 0.0), 0.2, 0.165, 'canelaE', 0.03, True)
c.ball((-0.35, 0.1, 0.12), (0.17, 0.11, 0.25), 'peE', 0.05, None, True)
for k in range(3): c.ball((-0.455 + k * 0.105, 0.07, 0.36 - abs(k - 1) * 0.02), (0.06, 0.066, 0.075), 'peE', 0.02, None, True)
c.box((0, -0.25, 0), (2, 0.25, 3), 'corpo', 0.015, None, 0.01, cut=True)
c.ball((0, 2.02, 0.2), (0.31, 0.3, 0.29), 'cabeca', 0.08)
c.ball((0, 1.99, 0.42), (0.22, 0.2, 0.12), 'cabeca', 0.05)
c.cone((-0.17, 2.12, 0.49), (0.17, 2.12, 0.49), 0.062, 0.062, 'cabeca', 0.04)
c.ball((0, 1.91, 0.52), (0.14, 0.085, 0.1), 'cabeca', 0.05)
c.ball((-0.3, 2.04, 0.2), (0.05, 0.085, 0.07), 'cabeca', 0.03, euler(0, 0, 14), True)
c.box((0, 1.8, 0.62), (0.2, 0.045, 0.24), 'cabeca', 0.02, None, 0.02, cut=True)


def tuft(x, y, z, dx, dy, dz, r, b, both=True, k=0.042): c.cone((x, y, z), (x + dx * 1.1, y + dy * 1.1, z + dz * 1.1), r * 0.92, 0.008, b, k, both)


tuft(-0.24, 1.94, 0.24, -0.14, -0.2, 0.05, 0.12, 'cabeca')
tuft(-0.27, 2.08, 0.1, -0.17, -0.06, -0.1, 0.11, 'cabeca')
tuft(-0.12, 2.0, -0.02, -0.05, -0.12, -0.18, 0.14, 'cabeca')
tuft(-0.66, 1.78, 0.02, -0.22, 0.05, -0.05, 0.14, 'bracoE')
tuft(-0.72, 1.62, 0.1, -0.2, -0.13, 0.04, 0.15, 'bracoE')
tuft(-0.7, 1.6, -0.12, -0.17, -0.15, -0.13, 0.15, 'bracoE')
tuft(-0.86, 1.26, -0.06, -0.1, -0.17, -0.14, 0.13, 'bracoE')
for k in range(4):
    a = math.radians(-70 + k * 80)
    tuft(-0.88 + math.sin(a) * 0.09, 0.9, 0.16 + math.cos(a) * 0.09, math.sin(a) * 0.13, -0.2, math.cos(a) * 0.09, 0.115, 'antebracoE')
for k in range(3):
    a = math.radians(-120 + k * 75)
    tuft(-0.34 + math.sin(a) * 0.08, 0.36, 0.04 + math.cos(a) * 0.08, math.sin(a) * 0.1, -0.16, math.cos(a) * 0.09, 0.11, 'canelaE')
for x, z, dx, dz in [(-0.36, 0.22, -0.05, 0.05), (-0.44, -0.02, -0.08, 0.0), (-0.34, -0.24, -0.05, -0.08), (-0.12, -0.33, -0.02, -0.08)]: tuft(x, 0.86, z, dx, -0.26, dz, 0.16, 'corpo')
for x, y, z in [(0.0, 1.72, -0.4), (0.0, 1.38, -0.44)]: tuft(x, y, z, 0, -0.17, -0.13, 0.19, 'peito', False)
for x, y, z in [(-0.27, 1.6, -0.34), (-0.3, 1.24, -0.36)]: tuft(x, y, z, -0.04, -0.18, -0.12, 0.18, 'peito' if y > 1.4 else 'corpo')
tuft(-0.13, 1.7, 0.27, -0.03, -0.16, 0.08, 0.13, 'peito')
for x, y, z, dx, dy, dz, r, b in [
    (-0.33, 1.6, 0.24, -0.06, -0.19, 0.09, 0.14, 'peito'), (-0.36, 1.4, 0.24, -0.07, -0.2, 0.08, 0.14, 'peito'), (-0.35, 1.2, 0.27, -0.06, -0.2, 0.09, 0.14, 'corpo'), (-0.3, 1.02, 0.3, -0.03, -0.2, 0.09, 0.13, 'corpo'),
    (-0.14, 0.92, 0.32, 0.01, -0.21, 0.09, 0.13, 'corpo'), (-0.47, 1.1, 0.05, -0.12, -0.19, 0.02, 0.14, 'corpo'), (-0.5, 1.32, 0.02, -0.11, -0.19, 0.02, 0.14, 'peito'), (-0.32, 0.68, 0.18, -0.03, -0.18, 0.09, 0.12, 'pernaE'),
    (-0.46, 0.66, 0.0, -0.11, -0.17, 0.0, 0.12, 'pernaE'), (-0.33, 0.62, -0.18, -0.02, -0.17, -0.1, 0.12, 'pernaE'), (-0.98, 1.1, 0.06, -0.12, -0.17, 0.02, 0.1, 'antebracoE'),
]: tuft(x, y, z, dx, dy, dz, r, b)

c.paint('SnowShadow', lambda p: np.where(np.abs(p[:, 0]) > 0.55, 0.98 + 0.05 * np.sin(np.arctan2(p[:, 0], p[:, 2] - 0.15) * 7) - p[:, 1], -1.0))
c.paint('SnowShadow', lambda p: np.where(np.abs(p[:, 0]) < 0.6, 0.42 + 0.04 * np.sin(p[:, 0] * 30 + p[:, 2] * 24) - p[:, 1], -1.0))
c.paint('YetiSkin', inside(*pair(brush((-0.15, 1.42, 0.42), (0.2, 0.22, 0.16)), brush((0, 1.1, 0.46), (0.26, 0.34, 0.16)))))
c.paint('YetiSkin', inside(*pair(brush((0, 1.96, 0.55), (0.2, 0.18, 0.17)), brush((-0.1, 2.03, 0.55), (0.125, 0.105, 0.14)))))
c.paint('YetiSkin', inside(*pair(brush((-0.315, 2.04, 0.24), (0.04, 0.06, 0.05), euler(0, 0, 14)))))
c.paint('YetiSkin', inside(*pair(brush((-0.86, 0.5, 0.38), (0.25, 0.18, 0.24)), brush((-0.35, 0.02, 0.18), (0.24, 0.13, 0.36)))))
c.paint('CharMouth', lambda p: np.minimum(np.minimum(1.862 - p[:, 1], p[:, 1] - 1.76), np.minimum(p[:, 2] - 0.42, 0.13 - np.abs(p[:, 0]))))
c.crisp = 0.16
fur = c.mesh(2500, 'YetiFur')

j = Clay(0.013, 0.1)
j.cone((-0.09, 1.82, 0.4), (-0.06, 1.8, 0.56), 0.085, 0.075, 'mandibula', 0.05, True)
j.ball((0, 1.8, 0.56), (0.15, 0.075, 0.09), 'mandibula', 0.05)
j.cone((0, 1.78, 0.5), (0, 1.64, 0.52), 0.1, 0.012, 'mandibula', 0.06)
j.cone((-0.09, 1.78, 0.44), (-0.13, 1.66, 0.46), 0.08, 0.012, 'mandibula', 0.05, True)
j.box((0, 1.93, 0.5), (0.2, 0.075, 0.2), 'mandibula', 0.015, None, 0.01, cut=True)
j.paint('YetiSkin', inside(brush((0, 1.84, 0.62), (0.17, 0.065, 0.15))))
j.paint('CharMouth', lambda p: np.minimum(p[:, 1] - 1.848, 0.11 - np.abs(p[:, 0])))
fur.join(j.mesh(260, 'YetiFur').reskin('mandibula'))
for side in (-1, 1):
    fur.spike((side * 0.095, 1.845, 0.61), (side * 0.108, 1.955, 0.632), 0.026, 'CharTeeth', 'mandibula', 6, steps=2)
    fur.spike((side * 0.035, 1.85, 0.632), (side * 0.036, 1.895, 0.64), 0.017, 'CharTeeth', 'mandibula', 4, steps=1)
    fur.spike((side * 0.055, 1.868, 0.6), (side * 0.055, 1.82, 0.61), 0.015, 'CharTeeth', 'cabeca', 4, steps=1)
    fur.tube([(side * 0.19, 2.2, 0.2), (side * 0.29, 2.3, 0.17), (side * 0.35, 2.42, 0.18), (side * 0.33, 2.52, 0.24)], [0.065, 0.055, 0.036, 0.006], lambda p: 'BrassDark' if p[1] > 2.42 else 'Bone', 'cabeca', 7, 70)
    fur.tube([(side * 0.17, 2.18, 0.205), (side * 0.215, 2.225, 0.19)], [0.082, 0.076], 'SnowShadow', 'cabeca', 7, 50)
    hand = 'maoE' if side < 0 else 'maoD'
    for k in range(3):
        x = 0.95 - k * 0.085
        fur.spike((side * x, 0.32, 0.43 - abs(k - 1) * 0.02), (side * (x - 0.002), 0.235, 0.385 - abs(k - 1) * 0.02), 0.03, 'SlateDark', hand, 5, steps=1)
    foot = 'peE' if side < 0 else 'peD'
    for k in range(3): fur.spike((side * (0.455 - k * 0.105), 0.07, 0.41 - abs(k - 1) * 0.02), (side * (0.46 - k * 0.107), 0.02, 0.49 - abs(k - 1) * 0.02), 0.032, 'SlateDark', foot, 5, steps=1)
    fur.lid((side * 0.092, 2.035, 0.535), (0.05, 0.046, 0.044), 'YetiSkin', 'cabeca', 0.34, side * 20, 24, side * 14, rings=3, sides=10, grow=1.2, shell=0.16)
for x, y, z, tx, ty, tz, r in [(0, 2.24, 0.3, 0.02, 2.5, 0.42, 0.1), (-0.06, 2.26, 0.22, -0.13, 2.5, 0.26, 0.09), (0.07, 2.26, 0.2, 0.15, 2.47, 0.2, 0.09), (0, 2.27, 0.12, 0.02, 2.5, 0.05, 0.1)]:
    fur.spike((x, y, z), (tx, ty, tz), r, 'YetiFur', 'topete', 6, (0, 0.03, -0.02), steps=3)
fur.sphere((0, 1.985, 0.605), (0.05, 0.036, 0.034), 'SlateDark', 'cabeca', None, 4, 8)
m.part('Corpo', fur)
eyes = Pile()
for side in (-1, 1):
    eyes.sphere((side * 0.092, 2.035, 0.535), (0.05, 0.045, 0.043), 'Fire', 'olhos', euler(0, side * 12), 7, 10)
    eyes.sphere((side * 0.094, 2.03, 0.57), (0.017, 0.022, 0.014), 'EyeBlack', 'olhos', euler(0, side * 12), 4, 8)
m.part('Olhos', eyes, 'olhos')
m.finish(zoom=1.4)
