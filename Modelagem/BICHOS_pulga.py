from BICHOS_kit import *

m = Model('pulga')
m.bone('corpo', (0, 0.34, 0))
m.bone('traseira', (0, 0.38, -0.14), 'corpo')
m.bone('cabeca', (0, 0.35, 0.24), 'corpo')
m.bone('tromba', (0, 0.27, 0.4), 'cabeca')
m.bone('olhos', (0, 0.4, 0.38), 'cabeca')
m.bone('antenaE', (-0.05, 0.47, 0.36), 'cabeca', True)
m.bone('pernaAE', (-0.11, 0.25, 0.18), None, True)
m.bone('canelaAE', (-0.29, 0.36, 0.25), 'pernaAE', True)
m.bone('pernaME', (-0.13, 0.25, 0.03), None, True)
m.bone('canelaME', (-0.34, 0.38, 0.04), 'pernaME', True)
m.bone('pernaTE', (-0.13, 0.28, -0.1), None, True)
m.bone('canelaTE', (-0.29, 0.58, -0.32), 'pernaTE', True)

c = Clay(0.0095, 0.028)
plates = [((0, 0.385, 0.17), (0.165, 0.18, 0.11), 6, 'corpo'), ((0, 0.42, 0.05), (0.195, 0.22, 0.125), 4, 'corpo'), ((0, 0.425, -0.085), (0.21, 0.24, 0.135), 0, 'traseira'), ((0, 0.4, -0.215), (0.2, 0.225, 0.13), -8, 'traseira'), ((0, 0.35, -0.325), (0.165, 0.18, 0.11), -18, 'traseira'), ((0, 0.3, -0.41), (0.11, 0.115, 0.075), -28, 'traseira')]
c.tint = 'FleaDark'
c.ball((0, 0.36, 0.3), (0.14, 0.145, 0.135), 'cabeca')
for i, (center, size, tilt, bone) in enumerate(plates):
    c.tint = 'FleaLight' if i % 2 == 0 else 'ClothPink'
    c.ball(center, size, bone, 0.012, euler(tilt))
c.tint = 'FleaDark'
c.ball((0, 0.33, 0.37), (0.095, 0.1, 0.085), 'cabeca', 0.04)
c.cone((-0.03, 0.44, 0.4), (-0.12, 0.465, 0.36), 0.026, 0.03, 'cabeca', 0.03, True)
c.tint = 'LichPurple'
c.cone((-0.11, 0.27, -0.08), (-0.29, 0.58, -0.32), 0.095, 0.05, 'pernaTE', 0.03, True)
c.cone((-0.29, 0.58, -0.32), (-0.33, 0.06, -0.24), 0.052, 0.026, 'canelaTE', 0.015, True)
c.cone((-0.33, 0.045, -0.24), (-0.345, 0.022, -0.1), 0.028, 0.018, 'canelaTE', 0.02, True)
c.cone((-0.11, 0.25, 0.03), (-0.34, 0.38, 0.04), 0.045, 0.034, 'pernaME', 0.02, True)
c.cone((-0.34, 0.38, 0.04), (-0.43, 0.015, 0.08), 0.036, 0.013, 'canelaME', 0.012, True)
c.cone((-0.09, 0.25, 0.18), (-0.29, 0.36, 0.25), 0.043, 0.032, 'pernaAE', 0.02, True)
c.cone((-0.29, 0.36, 0.25), (-0.35, 0.015, 0.36), 0.034, 0.013, 'canelaAE', 0.012, True)
c.paint('PlasterPink', inside(stroke((0, 0.16, 0.22), (0, 0.16, -0.3), 0.12, 0.1)))
c.paint('FleaLight', inside(*pair(stroke((-0.18, 0.4, -0.24), (-0.24, 0.52, -0.3), 0.035, 0.03))))
c.crisp = 0.06
shell = c.mesh(1500, 'FleaDark')
shell.tube([(0, 0.29, 0.41), (0, 0.23, 0.46), (0, 0.15, 0.49), (0, 0.09, 0.5)], [0.036, 0.028, 0.017, 0.004], lambda p: 'Red' if p[1] < 0.15 else 'LichPurple', 'tromba', 7, 70)
for side in (-1, 1):
    name = 'antenaE' if side < 0 else 'antenaD'
    shell.tube([(side * 0.05, 0.46, 0.36), (side * 0.085, 0.56, 0.4), (side * 0.13, 0.64, 0.48), (side * 0.155, 0.66, 0.57)], [0.017, 0.013, 0.011, 0.011], 'LichPurple', name, 5, 70)
    shell.sphere((side * 0.157, 0.66, 0.58), 0.024, 'ClothPink', name, None, 4, 7)
    shell.lid((side * 0.082, 0.4, 0.4), (0.058, 0.064, 0.05), 'LichPurple', 'cabeca', 0.32, side * 22, 20, side * 30, rings=3, sides=10, grow=1.16, shell=0.14)
    leg = 'canelaTE' if side < 0 else 'canelaTD'
    for k in (-1, 1): shell.spike((side * 0.345 + k * 0.012, 0.022, -0.1), (side * 0.35 + k * 0.035, 0.0, -0.035), 0.013, 'CharLeatherDark', leg, 4, steps=1)
    for k in range(3): shell.spike((side * (0.305 + k * 0.01), 0.42 - k * 0.11, -0.335 + k * 0.03), (side * (0.33 + k * 0.01), 0.37 - k * 0.11, -0.4 + k * 0.03), 0.011, 'CharLeatherDark', leg, 4, steps=1)
for i, (center, size, tilt, bone) in enumerate(plates[1:5]):
    for k in range(-2, 3):
        a = math.radians(k * 26)
        base = np.array(center) + euler(tilt) @ np.array([math.sin(a) * size[0] * 0.92, math.cos(a) * size[1] * 0.92, -0.055])
        shell.spike(base, base + np.array([math.sin(a) * 0.022, math.cos(a) * 0.022 + 0.004, -0.062]), 0.011, 'CharLeatherDark', bone, 4, steps=1)
m.part('Corpo', shell)
eyes = Pile()
for side in (-1, 1):
    eyes.sphere((side * 0.082, 0.4, 0.4), (0.057, 0.063, 0.049), 'Poison', 'olhos', euler(0, side * 30), 7, 10)
    eyes.sphere((side * 0.091, 0.395, 0.441), (0.02, 0.031, 0.013), 'EyeBlack', 'olhos', euler(0, side * 24), 5, 8)
m.part('Olhos', eyes, 'olhos')
m.finish(zoom=1.5)
