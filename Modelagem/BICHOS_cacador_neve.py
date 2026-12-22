from BICHOS_gente import *

g = Gear('cacador_neve')
p = Pile()
fur = Clay(0.0135, 0.05)
for i in range(18):
    a = 26 + 308 * i / 17
    center = around(a, 1.338, -0.035 + 0.045 * abs(math.sin(math.radians(a)))) + (0, 0.018, 0)
    n = np.array((math.sin(math.radians(a)), 0, math.cos(math.radians(a))))
    fur.ball(center + n * 0.028, (0.056, 0.05, 0.056), 'Torso', 0.03)
    if i % 2 == 0: fur.cone(center + n * 0.05, center + n * 0.105 + (0, -0.035, 0), 0.036, 0.009, 'Torso', 0.03)
for side in (-1, 1): fur.chain([around(side * 24, 1.32, 0.036), around(side * 16, 1.2, 0.034), around(side * 13, 1.06, 0.034), around(side * 14, 0.985, 0.032)], [0.043, 0.036, 0.034, 0.03], 'Torso', 0.03)
collar = fur.mesh(1150, 'CharFur', symmetric=False)
collar.skins = torso_skin(collar.points, 0.18)
p.join(collar)
rows = [[around(-180 + 15 * i, y, lift) for y, lift in ((1.0, 0.026), (0.93, 0.036), (0.84, 0.052), (0.75, 0.066))] for i in range(25)]
rows = [[(q[0], (0.93, 0.93, 0.84, 0.75)[k] if k else 1.0, q[2]) for k, q in enumerate(row)] for row in rows]
p.sheet(rows[::-1], 'ClothOlive', lambda q: torso_skin(q, 0, 0.75, 0.88, 0.66), 0.016, 60, 'CharLeatherDark')
hem = Clay(0.0135, 0.05)
for i in range(20):
    a = 360 * i / 20
    c = around(a, 0.8, 0.066)
    hem.ball((c[0], 0.748, c[2]), (0.043, 0.036, 0.043), 'Hips', 0.03)
trim = hem.mesh(480, 'CharFur', symmetric=False, relax=1)
trim.skins = torso_skin(trim.points, 0, 0.75, 0.88, 0.66)
p.join(trim)
band(p, 0.985, 0.042, 0.03, 'CharLeatherDark', lambda q: torso_skin(q, 0), thickness=0.014)
p.block(around(0, 0.985, 0.054), (0.078, 0.07, 0.016), 'Brass', 'Hips', 0.007)
p.block(around(0, 0.985, 0.06), (0.044, 0.038, 0.016), 'CharLeatherDark', 'Hips', 0.004)
for k in range(9):
    a = -30 - k * 9.5
    c = around(a, 0.985, 0.056)
    p.tube([c + (0, -0.024, 0), c + (0, 0.014, 0)], [0.0115, 0.0115], 'Red', 'Hips', 7, 50)
    p.tube([c + (0, -0.03, 0), c + (0, -0.018, 0)], [0.0128, 0.0128], 'CharBrass', 'Hips', 7, 50)
for a in (34, 56): p.block(around(a, 0.975, 0.07), (0.064, 0.08, 0.044), 'Leather', 'Hips', 0.01, facing(outward(a, 0.975)))
for a in (34, 56): p.block(around(a, 0.998, 0.077), (0.069, 0.034, 0.046), 'CharLeatherDark', 'Hips', 0.008, facing(outward(a, 0.975)))
scarf = []
for i in range(25):
    a = -180 + 15 * i
    scarf.append(around(a, 1.338, -0.052 + 0.012 * math.sin(math.radians(a * 2))) + (0, 0.05 + 0.012 * math.cos(math.radians(a)) * -1, 0.004))
p.tube(scarf, [(0.024, 0.032)] * 25, 'ClothRed', 'Torso', 7, 80, caps=False)
tail = []
for i in range(6):
    t = i / 5
    c = around(26 - 6 * t, 1.33 - 0.24 * t, 0.075 - 0.024 * t)
    tail.append([c + (-0.036, 0, 0), c + (0, 0, 0.008), c + (0.036, 0, 0)])
p.sheet(tail, lambda u, v: 'ClothWhite' if 0.7 < u < 0.86 else 'ClothRed', 'Torso', 0.014, 60, 'ClothRed')
for k in range(4): p.spike(around(20 - (k - 1.5) * 0, 1.095, 0.052) + ((k - 1.5) * 0.02, 0, 0), around(20, 1.055, 0.056) + ((k - 1.5) * 0.022, 0, 0), 0.007, 'ClothRed', 'Torso', 4, steps=1, blunt=0.6)

line = [around(-180 + 15 * i, 1.6 + 0.012 * math.cos(math.radians(-180 + 15 * i)), 0.034, True) for i in range(25)]
p.sheet([[q - (0, 0.02, 0), q + (0, 0.02, 0)] for q in line][::-1], 'CharLeatherDark', 'Head', 0.012, 60)
for side in (-1, 1):
    c = around(side * 21.5, 1.597, 0.036, True)
    turn = facing(outward(side * 17, 1.597, True))
    p.tube([c - turn[:, 2] * 0.016, c + turn[:, 2] * 0.018, c + turn[:, 2] * 0.026], [0.064, 0.062, 0.05], 'Brass', 'Head', 12, 50, 0.86)
    p.sphere(c + turn[:, 2] * 0.017, (0.05, 0.043, 0.016), 'Fire', 'Head', turn, 5, 12)
    p.sphere(c + turn @ np.array((-0.016, 0.014, 0.0305)), (0.012, 0.008, 0.003), 'Flash', 'Head', turn, 3, 6)
p.tube([around(-6, 1.6, 0.042, True), around(6, 1.6, 0.042, True)], [0.013, 0.013], 'Brass', 'Head', 6, 60)

roll = np.array((0, 1.2, -0.25))
p.tube([roll + (-0.25, 0, 0), roll + (0.25, 0, 0)], [0.076, 0.076], 'TimberRed', 'Torso', 12, 50)
for x in (-0.25, 0.25):
    for r in (0.052, 0.026): p.tube([roll + (x * 1.004 - math.copysign(0.004, x), 0, 0), roll + (x * 1.004 + math.copysign(0.003, x), 0, 0)], [r, r], 'Paper' if r > 0.04 else 'TimberRed', 'Torso', 10, 50)
for x in (-0.15, 0.15):
    p.tube([roll + (x - 0.017, 0, 0), roll + (x + 0.017, 0, 0)], [0.082, 0.082], 'CharLeatherDark', 'Torso', 12, 50)
    side = math.copysign(1, x)
    p.sheet([[q + (-0.016, 0, 0), q + (0.016, 0, 0)] for q in (np.array((x, 1.27, -0.215)), np.array((x, 1.352, -0.12)), np.array((x, 1.374, 0.0)), np.array((x, 1.34, 0.125)), np.array((x, 1.24, 0.182)), np.array((x, 1.1, 0.2)), np.array((x, 1.0, 0.205)))][::-1], 'Leather', lambda q: torso_skin(q, 0.12), 0.012, 60)
for side in (-1, 1):
    tilt = euler(0, 0, side * 24)
    hub = np.array((side * 0.085, 1.16, -0.352))
    loop = []
    for i in range(17):
        a = math.tau * i / 16
        wide = 0.108 * math.sin(a) * (1 if math.cos(a) > -0.2 else 0.72 + 0.28 * (1 + math.cos(a)) / 0.8)
        loop.append(hub + tilt @ np.array((wide, 0.27 * math.cos(a) + (0.03 if math.cos(a) < -0.8 else 0), side * 0.013)))
    p.tube(loop, [0.0135] * 17, 'LogLight', 'Torso', 6, 70, caps=False)
    for y, half in ((0.11, 0.088), (-0.02, 0.1), (-0.13, 0.082)): p.tube([hub + tilt @ np.array((-half, y, side * 0.013)), hub + tilt @ np.array((half, y, side * 0.013))], [0.0085, 0.0085], 'LogLight', 'Torso', 5, 60)
    for x in (-0.05, 0.0, 0.05): p.tube([hub + tilt @ np.array((x, -0.2, side * 0.013)), hub + tilt @ np.array((x * 0.9, 0.21, side * 0.013))], [0.0045, 0.0045], 'Rope', 'Torso', 4, 60)
lamp = around(-108, 0.88, 0.088)
p.tube([lamp + (0, -0.055, 0), lamp + (0, -0.035, 0)], [0.034, 0.03], 'BrassDark', 'Hips', 8, 40, up=(0, 0, 1))
p.tube([lamp + (0, -0.036, 0), lamp + (0, 0.03, 0)], [0.025, 0.025], 'Flash', 'Hips', 8, 60, up=(0, 0, 1))
p.tube([lamp + (0, 0.028, 0), lamp + (0, 0.05, 0), lamp + (0, 0.062, 0)], [0.034, 0.024, 0.01], 'BrassDark', 'Hips', 8, 40, up=(0, 0, 1))
for k in range(4):
    a = math.tau * k / 4 + 0.4
    p.tube([lamp + (math.sin(a) * 0.029, -0.036, math.cos(a) * 0.029), lamp + (math.sin(a) * 0.029, 0.03, math.cos(a) * 0.029)], [0.004, 0.004], 'BrassDark', 'Hips', 4, 40, up=(0, 0, 1))
p.tube([lamp + (0, 0.058 + 0.02 * math.sin(a), 0.02 * math.cos(a)) for a in np.linspace(0, math.pi, 6)], [0.004] * 6, 'MetalDark', 'Hips', 4, 60)
for side in (-1, 1):
    ring = Clay(0.011, 0.05)
    for k in range(9):
        a = math.tau * k / 9
        ring.ball((side * 0.31 + math.sin(a) * 0.062, 0.845, 0.004 + math.cos(a) * 0.064), (0.03, 0.034, 0.03), 'Rig', 0.025)
    cuff_fur = ring.mesh(200, 'CharFur', symmetric=False, relax=1)
    cuff_fur.skins = arm_skin(cuff_fur.points)
    p.join(cuff_fur)
    ring = Clay(0.0115, 0.05)
    for k in range(10):
        a = math.tau * k / 10
        ring.ball((side * 0.135 + math.sin(a) * 0.092, 0.27, math.cos(a) * 0.094), (0.036, 0.04, 0.036), 'Rig', 0.025)
    boot_fur = ring.mesh(240, 'CharFur', symmetric=False, relax=1)
    boot_fur.skins = leg_skin(boot_fur.points)
    p.join(boot_fur)
    for k in range(3): cuff(p, side, 0.215 - k * 0.045, 0.2 - k * 0.045, 0.012, 0.012, 'Rope', 'leg', steps=1, thickness=0.01)
g.part('Corpo', p)
g.finish(mannequin('ClothOlive', 'ClothKhaki'), 1.3)
