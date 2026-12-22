from BICHOS_gente import *

g = Gear('pirata_marujo')
p = Pile()
rows = []
for i in range(29):
    a = -180 + 360 * i / 28
    rows.append([around(a, y, 0.011) for y in (0.985, 1.032, 1.079, 1.126, 1.173, 1.22, 1.267, 1.314, 1.345)])
p.sheet(rows[::-1], lambda u, v: 'ClothNavy' if int(round(v * 7)) % 2 == 0 else 'ClothWhite', lambda q: torso_skin(q, 0.3), 0.008, 60)
for side in (-1, 1):
    for k in range(4):
        y = 1.215 - k * 0.043
        cuff(p, side, y, y - 0.043, 0.009, 0.009, 'ClothNavy' if k % 2 == 0 else 'ClothWhite', steps=1, thickness=0.009)


def opening(y): return 26 + smooth(1.33, 0.95, y) * 16


rows = []
for i in range(21):
    t = i / 20
    rows.append([around(opening(y) + (360 - 2 * opening(y)) * t, min(y, 1.338), 0.028) + (0, max(0, y - 1.338), 0) for y in (1.352, 1.3, 1.2, 1.1, 1.0, 0.93)])
p.sheet(rows[::-1], lambda u, v: 'BrassDark' if u < 0.05 or u > 0.95 else 'Leather', lambda q: torso_skin(q, 0.34), 0.016, 60, 'CharLeatherDark')
for side in (-1, 1):
    for k in range(3):
        y = 1.2 - k * 0.085
        p.sphere(around(side * (opening(y) + 7), y, 0.042), (0.014, 0.014, 0.008), 'Gold', lambda q: torso_skin(q, 0.3), facing(outward(side * (opening(y) + 7), y)), 3, 8)
folds = []
for k, (y, lift, half) in enumerate(((0.99, 0.034, 0.028), (0.945, 0.042, 0.03), (0.9, 0.036, 0.028))):
    folds.append([np.array(around(-180 + 15 * i, y + 0.01 * math.cos(math.radians(-180 + 15 * i - 70)), lift)) for i in range(25)])
for k, ring in enumerate(folds): p.tube(ring, [(0.016, 0.034)] * 25, 'Red' if k == 1 else 'ClothRed', lambda q: torso_skin(q, 0, 0.2), 7, 80, 1.0, caps=False)
knot = around(-62, 0.945, 0.062)
p.sphere(knot, (0.036, 0.04, 0.03), 'Red', 'Hips', facing(outward(-62, 0.945)), 5, 9)
for dx, length, tone in ((-0.028, 0.34, 'ClothRed'), (0.026, 0.27, 'Red')):
    tail = []
    for i in range(6):
        t = i / 5
        c = knot + (dx * (1 + t), -length * t, 0.016 + 0.02 * math.sin(t * 5))
        w = 0.03 + 0.026 * t
        tail.append([c + (-w * 0.8, 0, -w * 0.3), c + (0, 0, 0.01), c + (w * 0.8, 0, w * 0.2)])
    p.sheet(tail, lambda u, v, tone=tone: 'Gold' if u > 0.85 else tone, lambda q: torso_skin(q, 0, 0.55, 0.9, 0.55), 0.012, 60, 'HullRed')
for angle, lean in ((14, -16), (30, -22)):
    root_ = around(angle, 0.96, 0.066)
    turn = euler(0, angle * 0.4, lean)
    at = lambda x, y, z: root_ + turn @ np.array((x, y, z))
    if angle == 14:
        p.tube([at(0, -0.09, 0), at(0, 0.03, 0)], [0.016, 0.018], 'MetalLight', 'Hips', 8, 40)
        p.tube([at(0, 0.02, 0.002), at(0.012, 0.08, 0.008), at(0.045, 0.128, 0.012)], [0.022, 0.021, 0.018], 'WoodDark', 'Hips', 7, 60)
        p.sphere(at(0.05, 0.136, 0.013), 0.022, 'Gold', 'Hips', None, 4, 8)
        p.block(at(-0.012, 0.052, 0.018), (0.014, 0.034, 0.016), 'MetalDark', 'Hips', 0.004, turn)
        p.tube([at(0.012, 0.012, 0.014), at(0.042, 0.03, 0.02), at(0.036, 0.066, 0.018)], [0.005, 0.005, 0.005], 'Gold', 'Hips', 5, 60)
    else:
        p.tube([at(0, 0.02, 0), at(0, 0.1, 0.004)], [0.0125, 0.0135], 'CharLeatherDark', 'Hips', 7, 60)
        p.block(at(0, 0.022, 0), (0.07, 0.014, 0.02), 'Gold', 'Hips', 0.005, turn)
        p.sphere(at(0, 0.112, 0.004), 0.017, 'Gold', 'Hips', None, 4, 7)
scarf = Clay(0.0125, 0.05)
scarf.box((0, 1.775, -0.012), (0.281, 0.128, 0.258), 'Head', 0.02, euler(-9), 0.115)
loop = [around(-180 + 20 * i, 1.7, 0.021, True) + (0, 0.026 * math.cos(math.radians(-180 + 20 * i)), 0) for i in range(19)]
for i in range(18): scarf.cone(loop[i], loop[i + 1], 0.034, 0.034, 'Head', 0.018)
scarf.cone((0, 1.68, -0.24), (0, 1.6, -0.262), 0.09, 0.05, 'Head', 0.05)
scarf.box((0, 1.6, -0.02), (0.248, 0.15, 0.226), 'Head', 0.01, None, 0.09, cut=True)
scarf.paint('ClothRed', lambda q: 0.03 - np.abs(q[:, 1] - 1.7 - q[:, 2] * 0.115))
for k in range(30):
    y = 1 - 1.1 * (k + 0.5) / 30
    r, a = math.sqrt(max(0, 1 - y * y)), k * 2.399963
    if y < 0.12: continue
    spot = np.array((math.cos(a) * r * 0.31, 1.775 + y * 0.13, -0.012 + math.sin(a) * r * 0.285))
    for _ in range(5): spot = spot - scarf.value(spot[None])[0] * scarf.gradient(spot[None])[0]
    scarf.paint('ClothWhite', inside(brush(spot, 0.028)))
scarf.crisp = 0.04
p.join(scarf.mesh(700, 'Red').reskin('Head'))
knotted = around(172, 1.652, 0.052, True)
p.sphere(knotted, (0.04, 0.034, 0.028), 'Red', 'Head', None, 5, 9)
for dx, length in ((-0.03, 0.17), (0.034, 0.13)):
    tail = []
    for i in range(5):
        t = i / 4
        c = knotted + (dx * (0.6 + 1.3 * t), -length * t, -0.012 - 0.05 * math.sin(t * 2.4))
        w = 0.016 + 0.018 * t
        tail.append([c + (-w, 0, 0), c + (0, 0, -0.008), c + (w, 0, 0)])
    p.sheet(tail[::-1], 'ClothRed', 'Head', 0.01, 60, 'Red')
for side in (-1, 1): p.tube([around(side * 88, 1.508, 0.028, True) + (0, 0.021 * math.cos(a), 0.021 * math.sin(a)) for a in np.linspace(0, math.tau, 13)], [0.0058] * 13, 'Gold', 'Head', 6, 70, caps=False)
chain = [around(-150 + 20 * i, 1.338, -0.03 + 0.03 * abs(math.cos(math.radians((-150 + 20 * i) / 2)))) + (0, 0.012 - 0.045 * math.cos(math.radians((-150 + 20 * i) / 2)) ** 6, 0.012) for i in range(16)]
p.tube(chain, [0.0055] * 16, 'Gold', 'Torso', 5, 70)
p.sphere(around(0, 1.292, 0.026), (0.022, 0.022, 0.008), 'Coin', 'Torso', euler(-12), 4, 10)
for side in (-1, 1):
    cuff(p, side, 0.852, 0.808, 0.012, 0.012, 'CharLeatherDark', steps=1, thickness=0.012)
    cuff(p, side, 0.838, 0.822, 0.018, 0.018, 'Gold', steps=1, thickness=0.01)
g.part('Corpo', p)
g.finish(mannequin('ClothWhite', 'ClothNavy'), 1.05)
