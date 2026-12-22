from BICHOS_gente import *

g = Gear('cacador_pele')
p = Pile()
w = Clay(0.0125, 0.05)
base = [around(a, y, 0.0, True) for a in range(0, 360, 20) for y in (1.5, 1.6, 1.7, 1.78)]
w.box((0, 1.665, -0.03), (0.292, 0.215, 0.262), 'Head', 0.02, None, 0.12)
w.ball((0, 1.9, 0.05), (0.19, 0.115, 0.21), 'Head', 0.08)
w.cone((0, 1.885, 0.2), (0, 1.845, 0.41), 0.098, 0.062, 'Head', 0.06)
w.cone((-0.075, 1.955, 0.2), (-0.13, 1.965, 0.09), 0.036, 0.045, 'Head', 0.04, True)
for x, y, z, dx, dy, dz, r in [(-0.26, 1.62, 0.08, -0.12, -0.14, 0.0, 0.1), (-0.27, 1.76, -0.02, -0.13, -0.08, -0.07, 0.1), (-0.25, 1.5, 0.0, -0.09, -0.17, 0.03, 0.1), (-0.16, 1.58, -0.24, -0.05, -0.18, -0.12, 0.13), (-0.1, 1.8, -0.24, -0.05, -0.1, -0.15, 0.13)]: w.cone((x, y, z), (x + dx, y + dy, z + dz), r, 0.012, 'Head', 0.06, True)
for y, z in ((1.95, -0.1), (1.84, -0.26), (1.62, -0.3)): w.cone((0, y, z), (0, y - 0.07, z - 0.15), 0.12, 0.012, 'Head', 0.06)
w.box((0, 1.56, 0.12), (0.236, 0.235, 0.3), 'Head', 0.02, None, 0.07, cut=True)
w.box((0, 1.62, -0.02), (0.252, 0.226, 0.232), 'Head', 0.01, None, 0.08, cut=True)
w.box((0, 1.3, 0), (0.5, 0.075, 0.5), 'Head', 0.02, None, 0.02, cut=True)
w.paint('WolfDark', lambda q: np.where((q[:, 2] < 0.33) & (q[:, 1] > 1.52), np.minimum(0.115 + 0.035 * np.abs(np.mod((q[:, 1] + q[:, 2]) * 9, 2) - 1) - np.abs(q[:, 0]) - 0.16 * np.clip(q[:, 2] - 0.1, 0, 1), q[:, 1] - 1.7 + np.clip(-q[:, 2] * 4, 0, 1)), -1.0))
w.paint('Snow', inside(*pair(stroke((-0.07, 1.8, 0.4), (-0.17, 1.8, 0.24), 0.05, 0.07))))
w.paint('Snow', lambda q: np.where(q[:, 1] < 1.5 + 0.035 * np.sin(q[:, 0] * 30) + 0.03 * np.sin(q[:, 2] * 27), 1.0, -1.0) * 0.02)
w.paint('EyeBlack', inside(brush((0, 1.875, 0.462), (0.046, 0.038, 0.05))))
w.crisp = 0.08
p.join(w.mesh(1500, 'WolfGray').reskin('Head'))
for side in (-1, 1):
    p.tube([(side * 0.115, 1.945, 0.05), (side * 0.13, 2.03, 0.03), (side * 0.15, 2.1, 0.0), (side * 0.165, 2.16, -0.03)], [0.066, 0.066, 0.042, 0.006], 'WolfDark', 'Head', 8, 60, 0.45, (0, 0, 1))
    p.tube([(side * 0.118, 1.97, 0.082), (side * 0.131, 2.03, 0.062), (side * 0.148, 2.085, 0.032), (side * 0.16, 2.13, 0.002)], [0.036, 0.042, 0.026, 0.004], 'WormSkin', 'Head', 6, 60, 0.3, (0, 0, 1))
    p.sphere((side * 0.092, 1.935, 0.232), (0.024, 0.018, 0.018), 'Gold', 'Head', euler(0, side * 28, side * 20), 4, 8)
    p.sphere((side * 0.098, 1.935, 0.246), (0.006, 0.014, 0.006), 'EyeBlack', 'Head', euler(0, side * 28), 3, 5)
    p.lid((side * 0.092, 1.936, 0.231), (0.024, 0.02, 0.019), 'WolfDark', 'Head', 0.4, side * 24, 20, side * 28, rings=3, sides=8, grow=1.24, shell=0.16)
    p.spike((side * 0.044, 1.822, 0.4), (side * 0.046, 1.742, 0.412), 0.0155, 'CharTeeth', 'Head', 6, steps=2)
    for k in range(4): p.spike((side * (0.06 + k * 0.013), 1.822 - k * 0.002, 0.36 - k * 0.042), (side * (0.062 + k * 0.013), 1.778, 0.362 - k * 0.042), 0.0125, 'CharTeeth', 'Head', 4, steps=1)

f = Clay(0.0135, 0.05)
heights = (1.36, 1.27, 1.16, 1.03, 0.9, 0.79)
for i in range(13):
    a = 62 + 236 * i / 12
    chain, size = [], []
    for k, y in enumerate(heights):
        chain.append(around(a, max(y, 0.86), 0.034 + 0.016 * k + 0.012 * math.sin(i * 2.1 + k)) * (1, 0, 1) + (0, y - (0.05 if k == 5 else 0) * math.sin(i * 1.9), 0))
        size.append(0.058 if k < 5 else 0.012)
    chain[0] = chain[0] * (0.86, 1, 0.86) + (0, 0.01, 0)
    for k in range(5): f.cone(chain[k], chain[k + 1], size[k], size[k + 1], 'Torso', 0.03)
for side in (-1, 1):
    f.ball((side * 0.27, 1.325, 0.0), (0.135, 0.075, 0.135), 'Torso', 0.05)
    for a in range(5):
        t = math.radians(-70 + a * 35)
        f.cone((side * (0.31 + 0.05 * math.cos(t)), 1.3, math.sin(t) * 0.09), (side * (0.34 + 0.085 * math.cos(t)), 1.19 - 0.02 * (a % 2), math.sin(t) * 0.135), 0.06, 0.01, 'Torso', 0.04)
f.box((0, 1.12, 0.004), (0.235, 0.24, 0.158), 'Torso', 0.02, None, 0.07, cut=True)
f.paint('WolfDark', lambda q: np.where(q[:, 2] < 0, 0.12 + 0.03 * np.sin(q[:, 1] * 38) - np.abs(q[:, 0]), -1.0))
f.paint('Snow', lambda q: 0.86 + 0.03 * np.sin(q[:, 0] * 34) - q[:, 1])
f.crisp = 0.09
cape = f.mesh(1500, 'WolfGray')


def cape_skin(q):
    q = np.asarray(q, float)
    out = torso_skin(q, 0.0, 0.3, 0.9, 0.7)
    for side, tag in ((-1, 'L'), (1, 'R')): out = blend(out, 'Arm' + tag, (q[:, 0] * side > 0) * smooth(0.22, 0.36, np.abs(q[:, 0])) * smooth(1.05, 1.18, q[:, 1]) * 0.62)
    return out


cape.skins = cape_skin(cape.points)
p.join(cape)
for side in (-1, 1):
    paw = [np.array((side * 0.215, 1.315, 0.11)), np.array((side * 0.15, 1.235, 0.182)), np.array((side * 0.06, 1.185, 0.2))]
    p.tube(paw, [0.044, 0.036, 0.034], 'WolfGray', lambda q: torso_skin(q, 0.12), 8, 70, 0.7)
    p.sphere((side * 0.028, 1.17, 0.208), (0.046, 0.034, 0.03), 'Snow', 'Torso', euler(0, 0, side * 28), 5, 9)
    for k in (-1, 0, 1): p.spike((side * 0.0 + k * 0.012 + side * 0.012, 1.158 - abs(k) * 0.004, 0.226), (side * -0.012 + k * 0.015, 1.13 - abs(k) * 0.003, 0.236), 0.009, 'EyeBlack', 'Torso', 4, steps=1)
p.sphere((0, 1.196, 0.228), (0.024, 0.024, 0.014), 'Bone', 'Torso', None, 4, 9)
band(p, 0.962, 0.024, 0.027, 'CharLeatherDark', lambda q: torso_skin(q, 0))
p.block(around(0, 0.962, 0.034), (0.07, 0.062, 0.014), 'Brass', 'Hips', 0.006)
p.block(around(0, 0.962, 0.039), (0.04, 0.034, 0.014), 'CharLeatherDark', 'Hips', 0.004)
for a in (-34, -52, -70): p.block(around(a, 0.95, 0.052), (0.05, 0.066, 0.034), 'Leather', 'Hips', 0.009, facing(outward(a, 0.95)))
for a in (-34, -52, -70): p.block(around(a, 0.968, 0.057), (0.054, 0.028, 0.036), 'CharLeatherDark', 'Hips', 0.007, facing(outward(a, 0.95)))
hip = around(88, 0.93, 0.052)
p.tube([hip + (0, 0.0, 0.01), hip + (0.012, -0.12, -0.01), hip + (0.018, -0.21, -0.03)], [(0.013, 0.03), (0.013, 0.028), (0.008, 0.008)], 'Leather', 'Hips', 8, 60, 1.0, (1, 0, 0))
p.block(hip + (0, 0.012, 0.012), (0.034, 0.016, 0.075), 'Brass', 'Hips', 0.005, euler(-8))
p.tube([hip + (0, 0.02, 0.012), hip + (-0.002, 0.105, 0.03)], [0.0155, 0.0175], 'Bone', 'Hips', 7, 60)
p.sphere(hip + (-0.002, 0.114, 0.032), 0.021, 'Brass', 'Hips', None, 4, 7)
for k in range(7):
    a = -36 + 12 * k
    spot = around(a, 1.3 - 0.028 * math.cos(math.radians(a * 2.2)), 0.02)
    p.spike(spot + (0, 0.01, 0.004), spot + (0, -0.05 - 0.018 * (k % 2 == 1), 0.018), 0.012, 'Bone', 'Torso', 5, steps=2)
p.tube([around(-44 + 8 * k, 1.3 - 0.028 * math.cos(math.radians((-44 + 8 * k) * 2.2)), 0.018) + (0, 0.01, 0) for k in range(12)], [0.006] * 12, 'CharLeatherDark', 'Torso', 5, 70)
for side in (-1, 1):
    ring = Clay(0.011, 0.05)
    for k in range(9):
        a = math.tau * k / 9
        c, gw, gd = leg_at(0.31)
        ring.cone((side * 0.135 + math.sin(a) * 0.1, 0.315, math.cos(a) * 0.102), (side * 0.135 + math.sin(a) * 0.118, 0.225, math.cos(a) * 0.12), 0.034, 0.008, 'Rig', 0.03)
    fur = ring.mesh(230, 'CharFur', symmetric=False, relax=1)
    fur.skins = leg_skin(fur.points)
    p.join(fur)
    ring = Clay(0.011, 0.05)
    for k in range(8):
        a = math.tau * k / 8
        ring.cone((side * 0.31 + math.sin(a) * 0.062, 0.895, 0.004 + math.cos(a) * 0.064), (side * 0.31 + math.sin(a) * 0.074, 0.832, 0.004 + math.cos(a) * 0.076), 0.027, 0.007, 'Rig', 0.025)
    fur = ring.mesh(180, 'CharFur', symmetric=False, relax=1)
    fur.skins = arm_skin(fur.points)
    p.join(fur)
g.part('Corpo', p)
g.finish(mannequin('ClothOlive', 'ClothKhaki'), 1.25)
