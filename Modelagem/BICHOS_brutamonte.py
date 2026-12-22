from BICHOS_kit import *

m = Model('brutamonte')
m.bone('corpo', (0, 1.2, 0))
m.bone('quadril', (0, 1.2, -0.5), 'corpo')
m.bone('cabeca', (0, 1.38, 0.72), 'corpo')
m.bone('mandibula', (0, 1.08, 1.12), 'cabeca')
m.bone('olhos', (0, 1.42, 1.4), 'cabeca')
m.bone('orelhaE', (-0.36, 1.6, 1.02), 'cabeca', True)
m.bone('cauda1', (0, 1.42, -1.12), 'quadril')
m.bone('cauda2', (0, 1.12, -1.38), 'cauda1')
m.bone('pernaFE', (-0.55, 0.95, 0.5), None, True)
m.bone('canelaFE', (-0.6, 0.52, 0.45), 'pernaFE', True)
m.bone('pataFE', (-0.58, 0.2, 0.5), 'canelaFE', True)
m.bone('pernaTE', (-0.48, 0.95, -0.68), None, True)
m.bone('canelaTE', (-0.54, 0.52, -0.58), 'pernaTE', True)
m.bone('pataTE', (-0.54, 0.2, -0.66), 'canelaTE', True)

c = Clay(0.024, 0.09)
c.ball((0, 1.26, 0.24), (0.74, 0.7, 0.72), 'corpo')
c.ball((0, 1.68, 0.2), (0.52, 0.42, 0.62), 'corpo', 0.18)
c.ball((0, 1.12, -0.3), (0.68, 0.6, 0.68), 'corpo', 0.18)
c.ball((0, 1.2, -0.74), (0.58, 0.55, 0.5), 'quadril', 0.16)
c.cone((0, 1.42, 0.62), (0, 1.36, 1.02), 0.5, 0.42, 'cabeca', 0.14)
c.ball((0, 1.38, 1.12), (0.4, 0.36, 0.38), 'cabeca', 0.1)
c.cone((0, 1.24, 1.32), (0, 1.16, 1.7), 0.29, 0.235, 'cabeca', 0.1)
c.ball((0, 1.17, 1.8), (0.27, 0.21, 0.11), 'cabeca', 0.035)
c.cone((-0.3, 1.52, 1.34), (0.3, 1.52, 1.34), 0.085, 0.085, 'cabeca', 0.07)
c.cone((-0.17, 1.52, 1.4), (-0.36, 1.63, 1.28), 0.09, 0.1, 'cabeca', 0.05, True)
c.ball((-0.3, 1.2, 1.18), (0.16, 0.2, 0.2), 'cabeca', 0.08, None, True)
c.ball((-0.09, 1.19, 1.89), (0.045, 0.07, 0.05), 'cabeca', 0.02, euler(0, 0, 14), True, True)
c.ball((-0.5, 1.12, 0.48), (0.3, 0.4, 0.36), 'pernaFE', 0.14, None, True)
c.cone((-0.56, 0.98, 0.48), (-0.6, 0.52, 0.45), 0.3, 0.225, 'pernaFE', 0.1, True)
c.cone((-0.6, 0.52, 0.45), (-0.58, 0.2, 0.5), 0.225, 0.2, 'canelaFE', 0.03, True)
c.cone((-0.58, 0.17, 0.5), (-0.58, 0.11, 0.54), 0.22, 0.245, 'pataFE', 0.03, True)
c.ball((-0.46, 1.08, -0.68), (0.3, 0.42, 0.38), 'pernaTE', 0.14, None, True)
c.cone((-0.5, 0.95, -0.64), (-0.54, 0.52, -0.56), 0.3, 0.215, 'pernaTE', 0.1, True)
c.cone((-0.54, 0.52, -0.56), (-0.54, 0.2, -0.66), 0.215, 0.18, 'canelaTE', 0.03, True)
c.cone((-0.54, 0.17, -0.66), (-0.54, 0.11, -0.62), 0.2, 0.225, 'pataTE', 0.03, True)
c.box((0, -0.25, 0), (2, 0.25, 3), 'corpo', 0.02, None, 0.01, cut=True)
c.chain([(0, 1.45, -1.08), (0, 1.28, -1.3), (0, 1.08, -1.4)], [0.12, 0.075, 0.055], ['cauda1', 'cauda1'], 0.06)
c.cone((0, 1.08, -1.4), (0, 0.72, -1.44), 0.1, 0.02, 'cauda2', 0.03)
for x, y, z, dx, dy, dz, r, b in [
    (0.0, 0.92, 0.72, 0.0, -0.3, 0.02, 0.24, 'corpo'), (0.0, 0.86, 0.42, 0.0, -0.28, -0.08, 0.24, 'corpo'),
]: c.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.02, b, 0.1)
for x, y, z, dx, dy, dz, r, b in [
    (0.34, 1.12, 0.98, 0.16, -0.24, -0.1, 0.13, 'cabeca'), (0.44, 1.36, 0.86, 0.2, -0.14, -0.2, 0.14, 'cabeca'), (0.24, 0.95, 0.86, 0.06, -0.26, -0.06, 0.15, 'cabeca'),
]: c.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.015, b, 0.07, True)

c.paint('BruteDark', lambda p: np.where(p[:, 1] < 1.0, 0.44 + 0.06 * np.abs(np.mod(np.arctan2(p[:, 0], p[:, 2] + 3) * 9, 2) - 1) - p[:, 1], -1.0))
c.paint('PlasterPeach', inside(stroke((0, 0.72, 0.62), (0, 0.55, -0.6), 0.36, 0.3)))
c.paint('PlasterPeach', inside(stroke((0, 1.02, 1.3), (0, 0.95, 0.75), 0.24, 0.2)))
for k in range(3):
    z = -0.1 - k * 0.3
    c.paint('BruteDark', inside(*pair(stroke((0.6, 1.62 - k * 0.08, z + 0.06), (0.84, 1.08 - k * 0.02, z - 0.03), 0.13, 0.02))))
c.paint('BruteDark', inside(brush((0, 0.86, -1.44), (0.14, 0.26, 0.14))))
c.paint('BruteDark', inside(stroke((0, 1.72, 1.2), (0, 1.4, 1.62), 0.15, 0.03)))
c.paint('RedRockDark', lambda p: p[:, 2] - 1.8)
c.paint('CharMouth', inside(*pair(brush((0.09, 1.19, 1.92), (0.06, 0.085, 0.08), euler(0, 0, -14)))))
c.paint('CharMouth', lambda p: np.minimum(np.minimum(1.06 - p[:, 1], p[:, 2] - 1.22), 0.2 - np.abs(p[:, 0])))
c.crisp = 0.24
hide = c.mesh(1700, 'BruteLight')

j = Clay(0.02, 0.1)
j.cone((0, 0.98, 1.14), (0, 0.94, 1.6), 0.27, 0.19, 'mandibula', 0.05)
j.ball((0, 0.9, 1.6), (0.25, 0.13, 0.2), 'mandibula', 0.06)
j.box((0, 1.33, 1.4), (0.5, 0.3, 0.6), 'mandibula', 0.03, None, 0.02, cut=True)
j.paint('CharMouth', lambda p: np.minimum(p[:, 1] - 1.0, 0.19 - np.abs(p[:, 0])))
hide.join(j.mesh(240, 'BruteDark').reskin('mandibula'))
hide.sphere((0, 1.03, 1.42), (0.12, 0.035, 0.26), 'CharTongue', 'mandibula', None, 4, 8)

tones = ('RockLight', 'RockMid', 'RockDark')
mossy = ('MossRock', 'RockMid', 'RockDark')
hide.rock((0, 2.06, 0.38), (0.3, 0.3, 0.3), 3, 'corpo', mossy, 16, euler(-14, 20))
hide.rock((0.02, 2.05, -0.06), (0.36, 0.36, 0.34), 8, 'corpo', tones, 18, euler(-22, 50))
hide.rock((-0.02, 1.86, -0.5), (0.31, 0.3, 0.3), 12, 'corpo', mossy, 16, euler(-30, 10))
hide.rock((0, 1.66, -0.9), (0.22, 0.24, 0.24), 21, 'quadril', tones, 14, euler(-40, 30))
hide.rock((-0.42, 1.84, 0.2), (0.24, 0.24, 0.3), 5, 'corpo', tones, 14, euler(0, 0, 38), True)
hide.rock((-0.45, 1.7, -0.3), (0.21, 0.2, 0.25), 9, 'corpo', tones, 13, euler(0, 0, 40), True)
hide.rock((-0.72, 1.44, 0.46), (0.2, 0.26, 0.25), 14, 'pernaFE', tones, 14, euler(0, 0, 20), True)
hide.rock((0, 1.78, 1.02), (0.2, 0.13, 0.2), 17, 'cabeca', tones, 13, euler(20))
for x, y, z, count, size, seed in ((0.05, 2.33, 0.4, 6, 0.2, 1), (-0.08, 2.15, -0.5, 6, 0.18, 4), (0.16, 2.3, 0.28, 4, 0.14, 7)):
    for k in range(count):
        a = seed + k * 2.4
        lean = np.array((math.cos(a) * 0.45, 1, math.sin(a) * 0.45))
        hide.spike((x + math.cos(a) * 0.03, y - 0.05, z + math.sin(a) * 0.03), np.array((x, y - 0.05, z)) + unit(lean) * size * (0.8 + 0.3 * (k % 2)), 0.022, 'MeadowGrass' if k % 2 else 'LeafMid', 'corpo', 4, (0, 0, 0), steps=2, flat=0.35)
stem = np.array((-0.1, 2.28, 0.44))
hide.tube([stem, stem + (-0.01, 0.12, 0.02)], [0.009, 0.008], 'LeafMid', 'corpo', 4, 60)
for k in range(5):
    a = math.tau * k / 5
    hide.sphere(stem + (-0.01 + math.cos(a) * 0.045, 0.13, 0.025 + math.sin(a) * 0.045), (0.036, 0.013, 0.036), 'BlossomPink', 'corpo', None, 3, 6)
hide.sphere(stem + (-0.01, 0.14, 0.025), 0.026, 'BlossomYellow', 'corpo', None, 3, 6)
for side in (-1, 1):
    hide.tube([(side * 0.21, 0.98, 1.58), (side * 0.32, 1.02, 1.74), (side * 0.38, 1.2, 1.84), (side * 0.36, 1.42, 1.8)], [0.075, 0.072, 0.05, 0.008], 'Bone', 'mandibula', 8, 70)
    hide.tube([(side * 0.21, 0.98, 1.58), (side * 0.26, 0.995, 1.66)], [0.088, 0.084], 'RockDark', 'mandibula', 8, 40)
    hide.spike((side * 0.1, 1.0, 1.74), (side * 0.1, 1.13, 1.775), 0.036, 'Bone', 'mandibula', 5, steps=1)
    hide.spike((side * 0.27, 1.0, 1.42), (side * 0.29, 1.12, 1.43), 0.036, 'Bone', 'mandibula', 5, steps=1)
    name = 'orelhaE' if side < 0 else 'orelhaD'
    hide.tube([(side * 0.34, 1.6, 1.02), (side * 0.5, 1.68, 0.98), (side * 0.64, 1.66, 0.92), (side * 0.75, 1.58, 0.86)], [0.075, 0.115, 0.085, 0.01], 'BruteLight', name, 8, 60, 0.4, (0, 0.3, 1))
    hide.tube([(side * 0.4, 1.615, 1.045), (side * 0.51, 1.67, 1.028), (side * 0.62, 1.65, 0.972), (side * 0.7, 1.6, 0.915)], [0.035, 0.07, 0.05, 0.008], 'RedRockDark', name, 6, 60, 0.3, (0, 0.3, 1))
    for foot, x, z, r in (('pataFE', 0.58, 0.54, 0.245), ('pataTE', 0.54, -0.62, 0.225)):
        bone = foot if side < 0 else other(foot)
        for k in (-1, 0, 1):
            a = math.radians(k * 38)
            hide.sphere((side * x + math.sin(a) * r * 0.92, 0.065, z + math.cos(a) * r * 0.92), (0.078, 0.085, 0.07), 'RockDark', bone, euler(0, k * 38), 3, 6, top=0.0, bottom=0.62)
    hide.lid((side * 0.2, 1.42, 1.43), (0.092, 0.084, 0.079), 'BruteDark', 'cabeca', 0.33, side * 22, 26, side * 22, rings=3, sides=10, grow=1.2, shell=0.16)
m.part('Corpo', hide)
eyes = Pile()
for side in (-1, 1):
    eyes.sphere((side * 0.2, 1.42, 1.43), (0.09, 0.08, 0.076), 'BlossomYellow', 'olhos', euler(0, side * 22), 7, 10)
    eyes.sphere((side * 0.214, 1.408, 1.492), (0.028, 0.04, 0.022), 'EyeBlack', 'olhos', euler(0, side * 22), 5, 8)
m.part('Olhos', eyes, 'olhos')
m.finish(zoom=1.42)
