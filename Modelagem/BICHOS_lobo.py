from BICHOS_kit import *

m = Model('lobo')
m.bone('corpo', (0, 0.7, 0))
m.bone('quadril', (0, 0.72, -0.3), 'corpo')
m.bone('pescoco', (0, 0.82, 0.4), 'corpo')
m.bone('cabeca', (0, 1.0, 0.62), 'pescoco')
m.bone('mandibula', (0, 0.955, 0.76), 'cabeca')
m.bone('orelhaE', (-0.085, 1.12, 0.68), 'cabeca', True)
m.bone('olhos', (0, 1.03, 0.85), 'cabeca')
m.bone('cauda1', (0, 0.79, -0.58), 'quadril')
m.bone('cauda2', (0, 0.72, -0.82), 'cauda1')
m.bone('pernaFE', (-0.15, 0.62, 0.34), None, True)
m.bone('canelaFE', (-0.155, 0.36, 0.29), 'pernaFE', True)
m.bone('pataFE', (-0.155, 0.1, 0.35), 'canelaFE', True)
m.bone('pernaTE', (-0.15, 0.62, -0.42), None, True)
m.bone('canelaTE', (-0.16, 0.4, -0.34), 'pernaTE', True)
m.bone('pataTE', (-0.155, 0.22, -0.52), 'canelaTE', True)

c = Clay(0.011, 0.035)
c.ball((0, 0.70, 0.27), (0.225, 0.265, 0.3), 'corpo')
c.ball((0, 0.71, 0.0), (0.195, 0.215, 0.3), 'corpo', 0.08)
c.ball((0, 0.735, -0.24), (0.145, 0.15, 0.24), 'quadril', 0.08)
c.ball((0, 0.70, -0.44), (0.17, 0.175, 0.2), 'quadril', 0.08)
c.cone((0, 0.78, 0.38), (0, 0.99, 0.6), 0.2, 0.15, 'pescoco', 0.08)
c.ball((0, 1.02, 0.71), (0.155, 0.135, 0.16), 'cabeca', 0.05)
c.cone((0, 0.99, 0.79), (0, 0.965, 1.02), 0.085, 0.056, 'cabeca', 0.05)
c.cone((0.045, 1.085, 0.87), (0.115, 1.115, 0.79), 0.028, 0.035, 'cabeca', 0.03, True)
c.cone((0.1, 0.97, 0.74), (0.235, 0.9, 0.6), 0.065, 0.008, 'cabeca', 0.05, True)
c.cone((0.11, 0.93, 0.7), (0.19, 0.8, 0.62), 0.055, 0.008, 'cabeca', 0.05, True)
for i, (x, y, z, dx, dy, dz, r) in enumerate([
    (0.0, 1.12, 0.52, 0.0, 0.1, -0.17, 0.075), (0.0, 1.02, 0.36, 0.0, 0.11, -0.2, 0.085), (0.0, 0.93, 0.17, 0.0, 0.08, -0.2, 0.08),
]): c.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.008, 'pescoco' if i < 2 else 'corpo', 0.05)
for x, y, z, dx, dy, dz, r, b in [
    (0.12, 1.04, 0.48, 0.1, 0.05, -0.18, 0.07, 'pescoco'), (0.17, 0.94, 0.46, 0.12, -0.03, -0.17, 0.075, 'pescoco'), (0.15, 0.82, 0.52, 0.1, -0.12, -0.08, 0.07, 'pescoco'),
    (0.13, 0.96, 0.27, 0.1, 0.05, -0.2, 0.08, 'corpo'), (0.2, 0.82, 0.24, 0.09, -0.04, -0.2, 0.085, 'corpo'), (0.17, 0.66, 0.36, 0.07, -0.12, -0.1, 0.07, 'corpo'),
    (0.09, 0.52, 0.2, 0.0, -0.09, -0.14, 0.06, 'corpo'), (0.13, 0.6, -0.5, 0.04, -0.06, -0.17, 0.07, 'quadril'),
]: c.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.008, b, 0.045, True)
c.cone((0, 0.6, 0.48), (0, 0.44, 0.44), 0.11, 0.01, 'corpo', 0.06)
c.cone((0, 0.74, 0.56), (0, 0.58, 0.58), 0.1, 0.01, 'corpo', 0.06)
c.chain([(-0.15, 0.66, 0.33), (-0.155, 0.36, 0.29), (-0.155, 0.1, 0.35)], [0.108, 0.068, 0.052], ['pernaFE', 'canelaFE'], 0.05, True)
c.cone((-0.155, 0.37, 0.27), (-0.155, 0.33, 0.2), 0.045, 0.006, 'pernaFE', 0.03, True)
c.ball((-0.155, 0.056, 0.4), (0.078, 0.057, 0.1), 'pataFE', 0.035, None, True)
c.chain([(-0.135, 0.67, -0.42), (-0.16, 0.4, -0.34)], [0.14, 0.07], 'pernaTE', 0.06, True)
c.cone((-0.16, 0.4, -0.34), (-0.155, 0.22, -0.52), 0.072, 0.05, 'canelaTE', 0.03, True)
c.cone((-0.155, 0.22, -0.52), (-0.155, 0.08, -0.46), 0.05, 0.048, 'pataTE', 0.02, True)
c.ball((-0.155, 0.056, -0.41), (0.078, 0.057, 0.098), 'pataTE', 0.035, None, True)
c.cone((-0.16, 0.5, -0.5), (-0.17, 0.42, -0.6), 0.055, 0.006, 'pernaTE', 0.04, True)
c.chain([(0, 0.79, -0.56), (0, 0.76, -0.72), (0, 0.66, -0.9)], [0.07, 0.12, 0.14], ['cauda1', 'cauda1'], 0.05)
c.cone((0, 0.66, -0.9), (0, 0.47, -1.15), 0.14, 0.012, 'cauda2', 0.03)
c.cone((0.05, 0.7, -0.8), (0.13, 0.55, -0.98), 0.07, 0.008, 'cauda2', 0.04, True)
c.cone((0, 0.78, -0.78), (0, 0.74, -0.98), 0.06, 0.008, 'cauda2', 0.04)


def wave(p, base, size=0.05, rate=16.0):
    return base + size * np.abs(np.mod(p[:, 2] * rate / math.tau * 1.0, 1.0) - 0.5) * 2


under = lambda p: np.where(p[:, 2] > -0.62, wave(p, 0.585, 0.06, 26) - p[:, 1], -1.0)
c.paint('SnowShadow', lambda p: np.minimum(under(p), 0.18 - np.abs(np.abs(p[:, 0]) - 0.0) + 0.02))
c.paint('WolfDark', lambda p: np.where((p[:, 2] < 0.72) & (p[:, 2] > -0.6), p[:, 1] - wave(p, 0.8 + np.clip(p[:, 2] - 0.2, 0, 1) * 0.42, 0.07, 24), -1.0))
c.paint('WolfDark', inside(stroke((0, 1.16, 0.6), (0, 1.09, 0.92), 0.085, 0.02), stroke((0, 0.9, -0.7), (0, 0.76, -0.98), 0.11, 0.06)))
c.paint('Snow', inside(*pair(stroke((0.09, 0.9, 1.05), (0.13, 0.9, 0.72), 0.055, 0.06), stroke((0.13, 0.9, 0.72), (0.24, 0.86, 0.58), 0.06, 0.05))))
c.paint('Snow', inside(stroke((0, 0.84, 0.95), (0, 0.6, 0.6), 0.08, 0.12), stroke((0, 0.6, 0.6), (0, 0.42, 0.45), 0.12, 0.09)))
c.paint('Snow', inside(brush((0, 0.44, -1.16), 0.15)))
c.paint('Snow', lambda p: np.where(np.abs(p[:, 2]) < 0.62, 0.19 - p[:, 1], -1.0))
c.paint('CharMouth', lambda p: np.minimum(np.minimum(0.945 - p[:, 1], p[:, 2] - 0.8), 0.052 - np.abs(p[:, 0])))
c.crisp = 0.1
skin = c.mesh(1500, 'WolfGray')

j = Clay(0.009, 0.05)
j.cone((0, 0.925, 0.77), (0, 0.905, 0.985), 0.062, 0.036, 'mandibula', 0.03)
j.box((0, 1.0, 0.9), (0.2, 0.072, 0.3), 'mandibula', 0.012, euler(5), 0.01, cut=True)
j.paint('CharMouth', lambda p: np.minimum(p[:, 1] - 0.918, 0.046 - np.abs(p[:, 0])))
skin.join(j.mesh(130, 'Snow').reskin('mandibula'))
skin.sphere((0, 0.928, 0.9), (0.03, 0.012, 0.085), 'CharTongue', 'mandibula', euler(5), 4, 6)
skin.sphere((0, 1.0, 1.05), (0.04, 0.03, 0.032), 'EyeBlack', 'cabeca', euler(-14), 6, 10)
for side in (-1, 1): skin.sphere((side * 0.02, 0.984, 1.066), (0.02, 0.017, 0.018), 'EyeBlack', 'cabeca', None, 4, 7)
for side in (-1, 1):
    skin.spike((side * 0.036, 0.94, 0.995), (side * 0.038, 0.872, 1.01), 0.014, 'CharTeeth', 'cabeca', 5, steps=1)
    skin.spike((side * 0.028, 0.915, 0.97), (side * 0.03, 0.966, 0.978), 0.012, 'CharTeeth', 'mandibula', 5, steps=1)
    for k in range(3): skin.spike((side * (0.05 + k * 0.006), 0.942, 0.945 - k * 0.04), (side * (0.05 + k * 0.006), 0.91, 0.945 - k * 0.04), 0.011, 'CharTeeth', 'cabeca', 4, steps=1)
    for foot, z in (('pataFE', 0.4), ('pataTE', -0.41)):
        name = foot if side < 0 else other(foot)
        for k in (-1, 0, 1): skin.spike((side * 0.155 + k * 0.036, 0.04, z + 0.07 - abs(k) * 0.008), (side * 0.155 + k * 0.042, 0.012, z + 0.125 - abs(k) * 0.012), 0.016, 'CharLeatherDark', name, 4, steps=1)
    ear = 'orelhaE' if side < 0 else 'orelhaD'
    skin.tube([(side * 0.08, 1.085, 0.69), (side * 0.095, 1.17, 0.68), (side * 0.118, 1.25, 0.665), (side * 0.135, 1.33, 0.645)], [0.068, 0.07, 0.045, 0.006], 'WolfDark', ear, 8, 60, 0.42, (0, 0, 1))
    skin.tube([(side * 0.083, 1.115, 0.716), (side * 0.096, 1.17, 0.708), (side * 0.116, 1.235, 0.69), (side * 0.13, 1.29, 0.665)], [0.04, 0.045, 0.027, 0.004], 'WormSkin', ear, 6, 60, 0.3, (0, 0, 1))
m.part('Corpo', skin)
eyes = Pile()
for side in (-1, 1):
    eyes.sphere((side * 0.092, 1.043, 0.845), (0.04, 0.032, 0.028), 'Gold', 'olhos', euler(0, side * 28, 0) @ euler(0, 0, side * 22), 6, 10)
    eyes.sphere((side * 0.1, 1.043, 0.867), (0.0095, 0.024, 0.009), 'EyeBlack', 'olhos', euler(0, side * 28, 0), 4, 6)
for side in (-1, 1): skin.lid((side * 0.09, 1.041, 0.842), (0.041, 0.034, 0.03), 'WolfDark', 'cabeca', 0.36, side * 24, 22, side * 28, rings=3, sides=10, grow=1.22, shell=0.14)
m.part('Brilho', eyes, 'olhos')
m.swell(['cabeca', 'mandibula', 'orelhaE', 'orelhaD', 'olhos'], (0, 0.99, 0.62), 1.17)
m.finish()
