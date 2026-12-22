from BICHOS_kit import *

m = Model('escorpiao')
m.bone('corpo', (0, 0.36, 0))
m.bone('olhos', (0, 0.5, 0.36), 'corpo')
tail = [(0, 0.42, -0.56), (0, 0.6, -0.76), (0, 0.86, -0.82), (0, 1.09, -0.72), (0, 1.21, -0.5)]
for i, p in enumerate(tail): m.bone('cauda%d' % (i + 1), p, 'corpo' if i == 0 else 'cauda%d' % i)
m.bone('garraE', (-0.22, 0.36, 0.42), 'corpo', True)
m.bone('punhoE', (-0.5, 0.41, 0.58), 'garraE', True)
m.bone('dedoE', (-0.41, 0.46, 0.91), 'punhoE', True)
hips = [((-0.22, 0.33, 0.3), (-0.5, 0.52, 0.45), (-0.7, 0.0, 0.58)), ((-0.24, 0.33, 0.16), (-0.56, 0.55, 0.22), (-0.78, 0.0, 0.26)), ((-0.24, 0.33, 0.02), (-0.56, 0.55, -0.05), (-0.78, 0.0, -0.1)), ((-0.22, 0.33, -0.11), (-0.5, 0.53, -0.3), (-0.7, 0.0, -0.46))]
for i, (h, k, t) in enumerate(hips):
    m.bone('perna%dE' % i, h, None, True)
    m.bone('canela%dE' % i, k, 'perna%dE' % i, True)

c = Clay(0.0125, 0.03)
c.tint = 'ScorpionAmber'
c.ball((0, 0.36, 0.27), (0.29, 0.135, 0.27), 'corpo')
c.ball((0, 0.45, 0.32), (0.13, 0.08, 0.14), 'corpo', 0.06)
for i, (z, w, h) in enumerate([(0.07, 0.32, 0.158), (-0.075, 0.325, 0.168), (-0.21, 0.3, 0.162), (-0.335, 0.255, 0.146), (-0.45, 0.2, 0.128)]):
    c.tint = 'ScorpionAmber'
    c.ball((0, 0.37 + 0.008 * i, z), (w, h, 0.1), 'corpo', 0.01, euler(-10))
    c.tint = 'ScorpionDark'
    c.ball((0, 0.37 + 0.008 * i, z - 0.07), (w * 1.0, h * 1.0, 0.03), 'corpo', 0.004)
points = tail + [(0, 1.21, -0.3)]
for i in range(5):
    a, b = np.array(points[i], float), np.array(points[i + 1], float)
    size = 0.135 - i * 0.01
    c.tint = 'ScorpionDark'
    c.ball(a, size * 0.99, 'cauda%d' % (i + 1), 0.01 if i else 0.05)
    c.tint = 'ScorpionAmber'
    c.cone(a + (b - a) * 0.3, a + (b - a) * 0.72, size * 0.94, size * 1.04, 'cauda%d' % (i + 1), 0.008)
c.tint = 'ScorpionDark'
c.ball((0, 1.2, -0.27), (0.115, 0.11, 0.13), 'cauda5', 0.015)
for h, k, t in hips:
    i = hips.index((h, k, t))
    knee, tip = np.array(k), np.array(t)
    c.tint = 'ScorpionDark'
    c.cone(h, k, 0.058, 0.045, 'perna%dE' % i, 0.03, True)
    shin = knee + (tip - knee) * 0.55
    c.tint = 'Brass'
    c.cone(knee, shin, 0.048, 0.034, 'canela%dE' % i, 0.01, True)
    c.tint = 'ScorpionDark'
    c.cone(shin, tip + np.array([0, 0.012, 0]), 0.032, 0.012, 'canela%dE' % i, 0.008, True)
c.tint = 'ScorpionDark'
c.cone((-0.2, 0.35, 0.42), (-0.5, 0.41, 0.58), 0.072, 0.064, 'garraE', 0.03, True)
c.tint = 'ScorpionAmber'
c.ball((-0.5, 0.42, 0.62), 0.09, 'punhoE', 0.012, None, True)
c.ball((-0.5, 0.45, 0.82), (0.185, 0.15, 0.2), 'punhoE', 0.03, euler(0, 0, 10), True)
c.tint = 'ScorpionDark'
c.chain([(-0.6, 0.44, 0.95), (-0.61, 0.44, 1.12), (-0.51, 0.44, 1.27)], [0.075, 0.055, 0.014], 'punhoE', 0.03, True)
c.paint('Sand', lambda p: np.where((np.abs(p[:, 0]) < 0.24) & (p[:, 2] > -0.6) & (p[:, 2] < 0.5), 0.27 - p[:, 1], -1.0))
c.paint('ScorpionDark', inside(*pair(stroke((-0.05, 0.6, 0.2), (-0.17, 0.5, 0.06), 0.045, 0.03))))
c.crisp = 0.09
shell = c.mesh(2300, 'ScorpionAmber')
f = Clay(0.011, 0.05)
f.chain([(-0.4, 0.46, 0.92), (-0.385, 0.46, 1.09), (-0.45, 0.45, 1.24)], [0.066, 0.046, 0.012], 'dedoE', 0.02, True)
shell.join(f.mesh(200, 'ScorpionDark', relax=1))
for side in (-1, 1):
    for k in range(3):
        shell.spike((side * (0.57 - k * 0.006), 0.445, 1.03 + k * 0.055), (side * (0.515 - k * 0.006), 0.445, 1.045 + k * 0.055), 0.02, 'Bone', 'punhoE' if side < 0 else 'punhoD', 4, steps=1)
        shell.spike((side * (0.415 + k * 0.004), 0.46, 1.02 + k * 0.055), (side * (0.465 + k * 0.004), 0.455, 1.03 + k * 0.055), 0.019, 'Bone', 'dedoE' if side < 0 else 'dedoD', 4, steps=1)
    shell.tube([(side * 0.055, 0.33, 0.5), (side * 0.075, 0.325, 0.57), (side * 0.03, 0.31, 0.62)], [0.042, 0.034, 0.008], 'ScorpionDark', 'corpo', 6, 70)
    shell.lid((side * 0.062, 0.51, 0.395), (0.056, 0.052, 0.05), 'ScorpionDark', 'corpo', 0.3, side * 22, 16, side * 24, rings=3, sides=9, grow=1.2, shell=0.16)
m.part('Corpo', shell)
eyes = Pile()
for side in (-1, 1):
    eyes.sphere((side * 0.062, 0.51, 0.395), (0.055, 0.051, 0.049), 'Red', 'olhos', euler(0, side * 24), 6, 9)
    eyes.sphere((side * 0.068, 0.505, 0.436), (0.014, 0.029, 0.011), 'EyeBlack', 'olhos', euler(0, side * 24), 4, 6)
    for k in range(2): eyes.sphere((side * (0.155 + k * 0.045), 0.455 - k * 0.02, 0.4 - k * 0.055), (0.018, 0.017, 0.015), 'Red', 'olhos', euler(0, side * 40), 4, 6)
m.part('Olhos', eyes, 'olhos')
sting = Pile()
sting.tube([(0, 1.19, -0.16), (0, 1.16, -0.06), (0, 1.07, 0.02), (0, 0.95, 0.05)], [0.055, 0.045, 0.026, 0.003], 'Poison', 'cauda5', 8, 80)
for side in (-1, 1): sting.sphere((side * 0.09, 1.21, -0.26), (0.036, 0.045, 0.05), 'Poison', 'cauda5', euler(0, side * 80), 5, 8)
m.part('Brilho', sting, 'cauda5')
m.finish(zoom=1.55)
