from DOM_kit import *
import BICHOS_gente as gente

cream, stripe, wine, dark_wine, white = rgb(226, 214, 188), rgb(150, 126, 96), rgb(112, 22, 38), rgb(70, 12, 26), rgb(236, 230, 218)
skin_tone, gold, brown, coat, fur = rgb(222, 168, 134), rgb(224, 172, 72), rgb(92, 52, 30), rgb(78, 52, 40), rgb(124, 100, 84)
silver, hair_dark = rgb(196, 198, 204), rgb(120, 122, 132)
sides = (-1, 1)


def weave(p, base, amount=0.05):
    return base * (1 + amount * (grain(p, 420, 3) - 0.5) + 0.07 * (grain(p, 22, 5) - 0.5))[:, None]


def pinstripe(p, along, base=cream):
    c = weave(p, base)
    step = 0.03
    d = (along / step - np.floor(along / step) - 0.5) * step
    return mix(c, stripe, line(d, 0.0019, 0.5) * 0.85)


def folds(p, centers):
    out = np.zeros(len(p))
    for (y, size, way) in centers:
        t = (p[:, 1] - y) / size
        ridge = np.sin(t * 3.4 + p[:, 0] * 9 * way + p[:, 2] * 5 + grain(p, 9, 9) * 2.4)
        out += np.exp(-t * t) * (0.5 + 0.5 * ridge) ** 1.5 * (0.4 + 0.6 * grain(p, 12, 13))
    return np.clip(out, 0, 1)


def limb(p, side_x):
    s = np.sign(p[:, 0])
    return np.arctan2((np.abs(p[:, 0]) - side_x) * s, p[:, 2])


def body_skin(p):
    y = p[:, 1]
    q = np.abs(p) * (1, 1, 1)
    q[:, 0], q[:, 1:] = np.maximum(np.abs(p[:, 0]), 1e-3), p[:, 1:]
    one, share = gente.leg_skin(q), gente.smooth(-0.035, 0.035, p[:, 0])
    low = {part + side: one[part + 'R'] * (share if side == 'R' else 1 - share) for part in ('Leg', 'Shin', 'Foot') for side in 'LR'}
    up = gente.torso_skin(p)
    t = gente.smooth(0.6, 0.86, y)
    return {b: up.get(b, 0) * t + low.get(b, 0) * (1 - t) for b in set(up) | set(low)}


def hem_skin(p):
    out = gente.torso_skin(p, arm=0.22)
    y = p[:, 1]
    k = (1 - gente.smooth(0.62, 0.86, y)) * 0.35
    side = p[:, 0] > 0
    out = {b: v * (1 - k) for b, v in out.items()}
    for tag, mine in (('L', ~side), ('R', side)): out['Leg' + tag] = out.get('Leg' + tag, 0) + mine * k * gente.smooth(0.02, 0.1, np.abs(p[:, 0]))
    out['Hips'] = out.get('Hips', 0) + 1 - sum(out.values())
    return out


def front(clay, x, y, lift=0.0, start=0.6):
    z = np.full(len(np.atleast_1d(x)), start)
    x, y = np.broadcast_arrays(np.atleast_1d(np.asarray(x, float)), np.atleast_1d(np.asarray(y, float)))
    z = np.full(len(x), start)
    for _ in range(60): z -= np.clip(clay.value(np.stack([x, y, z], axis=1)), -0.02, 0.05) * 0.8
    return np.stack([x, y, z + lift], axis=1)


def trousers():
    c = Clay(0.012)
    c.ball((0, 0.8, 0.02), (0.285, 0.15, 0.225), k=0.05)
    c.cone((0.128, 0.79, 0), (0.137, 0.43, 0.01), 0.138, 0.106, k=0.05, both=True)
    c.cone((0.137, 0.43, 0.01), (0.136, 0.13, -0.005), 0.106, 0.092, k=0.03, both=True)
    c.cone((0.136, 0.15, -0.005), (0.136, 0.085, 0.004), 0.092, 0.1, k=0.01, both=True)
    c.box((0, 0.0, 0), (0.5, 0.07, 0.5), k=0.004, round=0.001, cut=True)

    def tone(p, n):
        a = limb(p, 0.135)
        out = pinstripe(p, a * 0.105)
        crease = line(a, 0.05, 0.9) * ramp(0.75, 0.6, p[:, 1])
        out = mix(out, rgb(244, 236, 216), crease * 0.6)
        out *= (1 - 0.22 * folds(p, [(0.43, 0.09, 1), (0.72, 0.07, -1), (0.13, 0.05, 1)]))[:, None]
        return mix(out, rgb(176, 156, 122), line(p[:, 1] - 0.118, 0.003))
    return c.mesh(2600, 'White'), tone


def shoes():
    c = Clay(0.009)
    c.ball((0.14, 0.052, 0.085), (0.074, 0.055, 0.14), k=0.03, both=True)
    c.ball((0.138, 0.06, -0.035), (0.066, 0.075, 0.075), k=0.04, both=True)
    c.ball((0.14, 0.006, 0.085), (0.079, 0.022, 0.147), k=0.004, both=True)
    c.ball((0.138, 0.006, -0.035), (0.069, 0.022, 0.081), k=0.01, both=True)
    c.box((0, -0.1, 0), (0.5, 0.1, 0.5), k=0.002, round=0.001, cut=True)

    def tone(p, n):
        x, y, z = np.abs(p[:, 0]) - 0.14, p[:, 1], p[:, 2]
        cap = ramp(0.115, 0.122, z + 0.22 * np.abs(x)) + ramp(-0.012, -0.02, z)
        out = mix(flat(p, (238, 230, 212)), brown, np.clip(cap, 0, 1))
        edge = line(z + 0.22 * np.abs(x) - 0.112, 0.0018) + line(z + 0.017, 0.0018)
        dots = (np.sin(x * 520) > 0.55) * line(z + 0.22 * np.abs(x) - 0.13, 0.0035)
        out = mix(out, rgb(50, 26, 16), np.clip(edge + dots, 0, 1))
        lace = (np.sin(z * 330) > 0.2) * (np.abs(x) < 0.026) * (z > 0.02) * (z < 0.1) * (y > 0.07)
        out = mix(out, rgb(60, 34, 22), lace * 0.9)
        shine = ramp(0.8, 1.0, n[:, 1]) * 0.18
        out = mix(out, rgb(255, 248, 236), shine)
        return mix(out, rgb(38, 24, 18), ramp(0.024, 0.021, y))
    return c.mesh(1100, 'White'), tone


core = Clay(0.011)
core.ball((0, 0.99, 0.095), (0.288, 0.255, 0.28), k=0.06)
core.ball((0, 1.2, 0.03), (0.24, 0.19, 0.175), k=0.08)
core.cone((-0.19, 1.285, -0.005), (0.19, 1.285, -0.005), 0.08, 0.08, k=0.05)
core.ball((0, 0.83, 0.03), (0.27, 0.13, 0.225), k=0.05)
core.cone((0, 1.3, 0.0), (0, 1.42, 0.005), 0.13, 0.12, k=0.04)


def torso():
    def tone(p, n):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]
        out = weave(p, wine, 0.14)
        damask = np.sin(x * 210 + np.sin(y * 105) * 1.4) * np.sin(y * 210 + np.sin(x * 105) * 1.4)
        out = mix(out, rgb(146, 40, 56), ramp(0.25, 0.5, damask) * 0.55)
        vee = (y - 1.115) * 0.62 - np.abs(x)
        shirt = ramp(-0.002, 0.002, vee) * (z > 0)
        out = mix(out, weave(p, white, 0.05), shirt)
        out = mix(out, dark_wine, line(vee + 0.006, 0.0035) * (z > 0))
        out = mix(out, dark_wine, line(x, 0.0022) * (z > 0) * (1 - shirt))
        for k in range(5): out = mix(out, rgb(60, 10, 20), line(np.hypot(x - 0.018, y - 0.835 - k * 0.062) - 0.0135, 0.004) * (z > 0))
        pull = np.zeros(len(p))
        for k in range(5): pull += np.exp(-((y - 0.835 - k * 0.062) / 0.012) ** 2) * ramp(0.12, 0.02, np.abs(x)) * (z > 0) * 0.5
        out *= (1 - 0.3 * pull * (1 - shirt))[:, None]
        return mix(out, face_color(p, n), ramp(1.375, 1.38, y))
    return core.mesh(2100, 'White'), tone


jacket = Clay(0.012)
jacket.ball((0, 0.99, 0.085), (0.327, 0.275, 0.31), k=0.05)
jacket.ball((0, 1.2, 0.015), (0.285, 0.2, 0.205), k=0.09)
jacket.cone((-0.235, 1.285, -0.005), (0.235, 1.285, -0.005), 0.093, 0.093, k=0.06)
jacket.ball((0, 0.76, 0.035), (0.31, 0.26, 0.285), k=0.06)
jacket.ball((0, 1.36, -0.02), (0.15, 0.055, 0.13), k=0.05)
plain = Clay(0.012)
plain.shapes = list(jacket.shapes)
jacket.box((0, 0.42, 0), (0.6, 0.2, 0.6), k=0.012, round=0.001, cut=True)
jacket.cone((0, 1.12, 0.36), (0, 1.5, 0.12), 0.055, 0.215, k=0.012, cut=True)
jacket.box((0, 0.93, 0.5), (0.05, 0.3, 0.34), k=0.02, round=0.03, cut=True)
jacket.cone((0, 0.83, 0.42), (0, 0.55, 0.42), 0.05, 0.24, k=0.02, cut=True)


def blazer():
    def tone(p, n):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]
        a = np.arctan2(x, z)
        out = pinstripe(p, a * 0.31)
        inside = (core.value(p) < 0.012) & (z > 0.02)
        toward = -unit(np.stack([x, y * 0, z - 0.05], axis=1))
        lining = ramp(0.05, 0.4, np.sum(n * toward, axis=1)) * (z > 0.06)
        out = mix(out, wine, np.clip(lining + inside * 0.8, 0, 1))
        front_side = z > 0.05
        flap = (np.abs(np.abs(x) - 0.215) < 0.062) & front_side
        seam = line(y - 0.905 - (np.abs(x) - 0.215) * 0.12, 0.002) + line(y - 0.862 - (np.abs(x) - 0.215) * 0.12, 0.0018)
        out = mix(out, rgb(120, 98, 72), np.clip(seam * flap, 0, 1) * 0.9)
        out = mix(out, rgb(132, 108, 78), line(np.abs(a) - 1.62, 0.006) * 0.6 * (y < 1.2))
        out = mix(out, rgb(132, 108, 78), line(x, 0.002) * (z < 0) * 0.8)
        out = mix(out, rgb(150, 126, 94), line(y - 0.634, 0.002) * 0.7)
        return out * (1 - 0.2 * folds(p, [(0.98, 0.06, 1), (1.2, 0.05, -1), (0.75, 0.06, 1)]))[:, None]
    return jacket.mesh(3180, 'White'), tone


def lapels():
    pile = Pile()
    for s in sides:
        inner = [(0.118, 1.4, -0.03), (0.128, 1.36, 0.075), (0.116, 1.3, 0.0), (0.098, 1.22, 0.0), (0.078, 1.12, 0.0), (0.057, 1.03, 0.0)]
        wide = [0.045, 0.068, 0.094, 0.106, 0.078, 0.018]
        rows = []
        for k, ((x, y, z), w) in enumerate(zip(inner, wide)):
            row = []
            for t in (0, 0.5, 1):
                q = np.array((s * (x + w * t), y - 0.02 * t, z))
                if k > 1: q = front(plain, q[0], q[1], 0.011)[0]
                else: q = np.array((s * (x + w * t), y - 0.035 * t, z)) + (0, 0.004, 0.004)
                row.append(q)
            rows.append(row)
        pile.sheet(rows if s < 0 else rows[::-1], 'White', 'Torso', 0.014, 60)

    def tone(p, n):
        out = weave(p, rgb(236, 226, 202))
        return mix(out, rgb(140, 116, 84), line(p[:, 1] - 1.325 + np.abs(p[:, 0]) * 0.2, 0.0022))
    return pile, tone


def trimmings():
    pile = Pile()
    path = [front(core, 0.0, y, 0.008)[0] for y in (1.352, 1.3, 1.22, 1.14)]
    pile.tube([path[0] + (0, 0.014, 0.004), path[0] - (0, 0.012, -0.006), path[1], path[2], path[3], path[3] - (0, 0.03, -0.002)], [(0.026, 0.02), (0.021, 0.018), (0.024, 0.01), (0.034, 0.009), (0.04, 0.008), (0.03, 0.006)], 'White', 'Torso', 10)
    for s in sides:
        rows = []
        for t in np.linspace(0, 1, 7):
            a = math.pi * (1 - t) * 1.03 + 0.1 * t
            r = 0.134 + 0.012 * t
            y = 1.392 - 0.008 * t
            up = np.array((s * math.sin(a) * r, y + 0.012, math.cos(a) * r * 0.98 + 0.005))
            low = np.array((s * math.sin(a + (0.22 if t > 0.9 else 0)) * (r + 0.02), y - 0.034 - 0.03 * t ** 4, math.cos(a) * (r + 0.02) + 0.008))
            rows.append([up, low])
        pile.sheet(rows if s > 0 else rows[::-1], 'Paper', 'Torso', 0.012, 60)
    for k in range(4):
        q = front(core, 0.018, 0.835 + k * 0.062, 0.002)[0]
        pile.sphere(q, (0.0115, 0.0115, 0.006), 'Gold', 'Torso', None, 4, 8)
    chain = [front(core, x, 0.975 - 0.032 * math.sin(math.pi * (x + 0.14) / 0.158), 0.006)[0] for x in np.linspace(-0.14, 0.018, 9)]
    pile.tube(chain, [0.0052] * 9, 'Gold', 'Torso', 5)
    spot = front(plain, -0.17, 1.24, 0.004)[0]
    turn = facing((-0.35, 0.25, 1))
    c = Clay(0.0036)
    for x, tall, lean in ((-0.016, 0.027, -0.009), (0.001, 0.037, 0.001), (0.017, 0.025, 0.009)):
        low, high = spot + turn @ np.array((x, -0.014, 0.004)), spot + turn @ np.array((x + lean, tall, 0.011))
        c.cone(low, (low + high) / 2, 0.0125, 0.0125, k=0.006)
        c.cone((low + high) / 2, high, 0.0125, 0.0022, k=0.002)
    pile.join(c.mesh(420, 'White', False))
    pile.block(spot + turn @ np.array((0, -0.016, 0.0075)), (0.076, 0.016, 0.016), 'White', 'Torso', 0.004, turn)
    rose = front(plain, 0.158, 1.275, 0.012)[0]
    frame = facing((0.35, 0.2, 1))
    for count, far, size, lift, tip in ((6, 0.0215, 0.0155, 0.0, 34), (5, 0.0125, 0.0125, 0.007, 52), (3, 0.0045, 0.0085, 0.013, 72)):
        for a in range(count):
            w = math.tau * (a + 0.5 * (count == 5)) / count
            out = np.array((math.cos(w), math.sin(w), 0))
            n = unit(out * math.sin(math.radians(tip)) * -1 + np.array((0, 0, 1)) * math.cos(math.radians(tip)))
            pile.sphere(rose + frame @ (out * far + np.array((0, 0, lift))), (size, size, 0.0038), 'Red', 'Torso', frame @ facing(n, (out[1], -out[0], 0.01)), 4, 8)
    for w in (3.6, 5.2): pile.spike(rose + frame @ np.array((math.cos(w) * 0.018, math.sin(w) * 0.018, -0.002)), rose + frame @ np.array((math.cos(w) * 0.05, math.sin(w) * 0.05, 0.002)), 0.011, 'Green', 'Torso', 5, steps=3, flat=0.35, up=(0, 0, 1))
    keep = pile.colors.copy()

    def tone(p, n):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]
        tie = (np.abs(x) < np.where(y > 1.27, 0.0285, 0.045)) & (y > 1.09) & (y < 1.375) & (z > 0.1)
        out = np.zeros((len(p), 3))
        stripes = ramp(0.35, 0.5, np.sin((x + y) * 190))
        out[:] = mix(flat(p, (96, 14, 34)), rgb(214, 160, 70), stripes * 0.9)
        collar = (y > 1.32) & ~tie
        out[collar] = weave(p, white, 0.05)[collar]
        q = (p - rose) @ frame
        far = np.hypot(q[:, 0], q[:, 1])
        petals = (far < 0.056) & (np.abs(q[:, 2]) < 0.04)
        bloom = mix(flat(p, (206, 30, 44)), rgb(112, 10, 24), ramp(0.014, 0.0, q[:, 2] + 0.006 * np.sin(far * 400)))
        bloom = mix(bloom, rgb(238, 92, 92), ramp(0.9, 1.0, far / 0.037) * 0.5)
        bloom = np.where((far > 0.0385)[:, None], flat(p, (62, 104, 52)), bloom)
        out[petals] = bloom[petals]
        pocket = (np.hypot(x - spot[0], y - spot[1]) < 0.06) & (z > 0.1)
        cloth = (p - spot) @ turn
        scarf = mix(weave(p, rgb(152, 30, 50), 0.15), rgb(92, 12, 28), ramp(0.014, 0.004, cloth[:, 2]))
        scarf = mix(scarf, rgb(232, 206, 150), line(np.abs(np.sin(cloth[:, 0] * 150 + 1.2)) - 0.97, 0.05) * ramp(0.0, 0.02, cloth[:, 1]) * 0.7)
        scarf = np.where((cloth[:, 1] < -0.0075)[:, None], rgb(214, 202, 176), scarf)
        out[pocket] = scarf[pocket]
        metal = (y < 1.09) & (z > 0.1)
        out[metal] = mix(flat(p, gold), rgb(255, 236, 170), ramp(0.3, 0.9, n[:, 1]))[metal]
        return out
    return pile, tone


def sleeves():
    c = Clay(0.011)
    c.ball((0.262, 1.268, 0), (0.105, 0.098, 0.102), k=0.05, both=True)
    c.cone((0.288, 1.25, 0), (0.312, 1.03, 0), 0.098, 0.087, k=0.05, both=True)
    c.cone((0.312, 1.03, 0), (0.31, 0.845, 0.002), 0.087, 0.073, k=0.03, both=True)
    c.box((0, 0.7, 0), (0.6, 0.125, 0.4), k=0.006, round=0.001, cut=True)

    def tone(p, n):
        a = limb(p, 0.31)
        out = pinstripe(p, a * 0.085)
        out *= (1 - 0.3 * folds(p, [(1.035, 0.06, 1), (1.2, 0.04, -1), (0.9, 0.04, 1)]))[:, None]
        x = np.abs(p[:, 0])
        for k in range(3): out = mix(out, rgb(96, 62, 34), line(np.hypot(p[:, 1] - 0.85 - k * 0.022, p[:, 2] + 0.045), 0.0075, 0.2) * (x > 0.33))
        return mix(out, rgb(150, 126, 94), line(p[:, 1] - 0.834, 0.002))
    return c.mesh(1950, 'White'), tone


def cuffs():
    pile = Pile()
    for s in sides:
        pile.tube([(s * 0.31, 0.845, 0.002), (s * 0.31, 0.838, 0.002), (s * 0.31, 0.798, 0.002), (s * 0.31, 0.796, 0.002)], [0.05, 0.063, 0.061, 0.052], 'Paper', 'Rig', 14)
        pile.sphere((s * 0.371, 0.815, 0.002), (0.007, 0.0105, 0.0105), 'Gold', 'Rig', None, 4, 8)

    def tone(p, n):
        return mix(weave(p, white, 0.05), gold, ramp(0.363, 0.366, np.abs(p[:, 0])) * (np.hypot(p[:, 1] - 0.815, p[:, 2]) < 0.013))
    return pile, tone


def hand_skin(p):
    y, out = p[:, 1], {}
    for s, tag in ((-1, 'L'), (1, 'R')):
        mine = (p[:, 0] * s > 0).astype(float)
        index = mine * (p[:, 2] > 0.026) * (y < 0.722)
        thumb = mine * (np.abs(p[:, 0]) < 0.288) * (p[:, 2] > 0.022) * (y > 0.655) * (y < 0.752)
        index *= 1 - thumb
        fingers = mine * (1 - index) * (1 - thumb) * gente.smooth(0.727, 0.705, y) if False else mine * (1 - index) * (1 - thumb) * (1 - gente.smooth(0.7, 0.724, y))
        tips = 1 - gente.smooth(0.66, 0.676, y)
        out['Thumb' + tag] = thumb
        out['Index' + tag], out['IndexTip' + tag] = index * (1 - tips), index * tips
        out['Fingers' + tag], out['Tips' + tag] = fingers * (1 - tips), fingers * tips
        out['Hand' + tag] = mine - thumb - index - fingers
    return out


def hands():
    c = Clay(0.0055)
    c.cone((0.31, 0.81, 0.0), (0.31, 0.775, 0.0), 0.036, 0.038, k=0.02, both=True)
    c.ball((0.31, 0.742, 0.0), (0.034, 0.05, 0.057), k=0.02, both=True)
    for z, low, r in ((-0.04, 0.648, 0.0155), (-0.0125, 0.632, 0.0175), (0.015, 0.632, 0.0175), (0.043, 0.642, 0.017)):
        c.cone((0.311, 0.722, z), (0.311, 0.678, z), r, r, k=0.012, both=True)
        c.cone((0.311, 0.678, z), (0.303, low + r, z), r, r * 0.9, k=0.004, both=True)
    c.cone((0.3, 0.755, 0.04), (0.276, 0.705, 0.052), 0.02, 0.0165, k=0.014, both=True)
    c.cone((0.276, 0.705, 0.052), (0.27, 0.682, 0.054), 0.0165, 0.014, k=0.004, both=True)
    out = c.mesh(1950, 'White')
    ring = [(-0.312 + math.cos(a) * 0.0205, 0.697, 0.015 + math.sin(a) * 0.0205) for a in np.linspace(0, math.tau, 11)]
    band = Pile()
    band.tube(ring, [0.006] * 11, 'Gold', 'Rig', 6, caps=False)
    band.sphere((-0.3365, 0.697, 0.015), (0.0095, 0.0125, 0.0125), 'Red', 'Rig', None, 5, 8)

    def tone(p, n):
        s = np.stack([p[:, 0], p[:, 1], p[:, 2]], axis=1)
        out = weave(p, skin_tone * rgb(1, 0.95, 0.92), 0.05)
        knuckle = np.zeros(len(p))
        for z in (-0.04, -0.0125, 0.015, 0.043):
            for y in (0.722, 0.68): knuckle += np.exp(-((p[:, 1] - y) ** 2 + (p[:, 2] - z) ** 2) / 0.00009) * (np.abs(p[:, 0]) > 0.315)
        out = mix(out, rgb(196, 118, 92), np.clip(knuckle, 0, 1) * 0.6)
        nail = (np.abs(p[:, 0]) > 0.309) & (p[:, 1] < 0.655) & (n[:, 0] * np.sign(p[:, 0]) > 0.35)
        out[nail] = rgb(238, 200, 178)
        return mix(out, rgb(150, 92, 66), ramp(0.6, 0.78, grain(p, 70, 8)) * (np.abs(p[:, 0]) > 0.325) * 0.35)

    def jewel(p, n):
        out = mix(flat(p, gold), rgb(255, 238, 176), ramp(0.2, 0.9, n[:, 1]))
        return mix(out, rgb(176, 14, 34), ramp(-0.3335, -0.335, p[:, 0]))
    return out, tone, band, jewel


def face_color(p, n):
    x, y, z = np.abs(p[:, 0]), p[:, 1], p[:, 2]
    out = weave(p, skin_tone, 0.05)
    out = mix(out, rgb(232, 142, 116), np.exp(-(((x - 0.125) / 0.055) ** 2 + ((y - 1.56) / 0.04) ** 2)) * (z > 0.02) * 0.7)
    out = mix(out, rgb(222, 118, 96), np.exp(-((x / 0.04) ** 2 + ((y - 1.562) / 0.035) ** 2)) * (z > 0.2) * 0.75)
    out = mix(out, rgb(206, 120, 98), np.exp(-(((x - 0.225) / 0.03) ** 2 + ((y - 1.59) / 0.05) ** 2)) * 0.5)
    beard = ramp(1.545, 1.5, y) * ramp(-0.12, 0.02, z) * ramp(1.375, 1.4, y)
    out = mix(out, rgb(150, 128, 122), beard * (0.34 + 0.3 * grain(p, 520, 2)))
    crease = rgb(150, 88, 66)
    ahead = z > 0.05
    for k, h in enumerate((1.708, 1.732, 1.755)): out = mix(out, crease, line(y - h - 0.012 * np.cos(x * 22) - 0.003 * (grain(p, 30, k) - 0.5), 0.0024, 0.6) * ramp(0.14, 0.1, x) * ahead * 0.7)
    for k in range(3): out = mix(out, crease, line((y - 1.6) - (k - 1) * (x - 0.13) * 0.55, 0.002, 0.6) * ramp(0.146, 0.152, x) * ramp(0.196, 0.18, x) * ahead * 0.75)
    fold = x - (0.052 + (1.56 - y) * 0.85 + 0.01 * np.sin((y - 1.45) * 30))
    out = mix(out, crease, line(fold, 0.0045, 0.8) * ramp(1.566, 1.55, y) * ramp(1.455, 1.475, y) * ahead * 0.85)
    bag = np.hypot((x - 0.085) / 1.35, y - 1.594)
    out = mix(out, rgb(164, 104, 94), line(bag - 0.043, 0.0085, 0.8) * (y < 1.585) * ahead * 0.75)
    out = mix(out, rgb(176, 112, 92), np.exp(-(((x - 0.085) / 0.055) ** 2 + ((y - 1.6) / 0.036) ** 2)) * ahead * 0.5)
    out = mix(out, crease, line(x - 0.011 - (y - 1.66) * 0.1, 0.0028, 0.7) * ramp(1.64, 1.652, y) * ramp(1.694, 1.68, y) * ahead * 0.8)
    out = mix(out, crease, line(y - 1.424 - 0.012 * np.cos(x * 16), 0.004, 0.8) * ramp(0.15, 0.11, x) * ahead * 0.65)
    spots = ramp(0.7, 0.78, grain(p, 60, 11)) * ramp(1.66, 1.7, y)
    return mix(out, rgb(168, 106, 74), spots * 0.4)


head = Clay(0.0085)
head.box((0, 1.645, -0.005), (0.205, 0.17, 0.19), k=0.03, round=0.15)
head.box((0, 1.51, 0.02), (0.196, 0.1, 0.172), k=0.05, round=0.09)
head.ball((0.13, 1.472, 0.075), (0.09, 0.08, 0.1), k=0.05, both=True)
head.ball((0.115, 1.56, 0.14), (0.07, 0.05, 0.062), k=0.04, both=True)
head.ball((0, 1.425, 0.06), (0.165, 0.062, 0.13), k=0.04)
head.cone((0.03, 1.655, 0.185), (0.135, 1.655, 0.155), 0.028, 0.026, k=0.03, both=True)
head.ball((0.085, 1.6, 0.225), (0.05, 0.034, 0.034), k=0.02, both=True, cut=True)
head.cone((0, 1.645, 0.196), (0, 1.572, 0.252), 0.023, 0.041, k=0.025)
head.ball((0.032, 1.557, 0.232), (0.025, 0.022, 0.027), k=0.014, both=True)
head.ball((0.222, 1.59, -0.02), (0.022, 0.054, 0.036), k=0.012, both=True)
head.ball((0.243, 1.592, -0.004), (0.012, 0.033, 0.018), k=0.008, both=True, cut=True)
head.ball((0, 1.488, 0.215), (0.056, 0.0125, 0.06), k=0.008, cut=True)


def face():
    def tone(p, n):
        out = face_color(p, n)
        mouth = (np.abs(p[:, 0]) < 0.054) & (np.abs(p[:, 1] - 1.488) < 0.0125) & (p[:, 2] > 0.12)
        out[mouth] = np.where((p[mouth][:, 1] > 1.4905)[:, None], rgb(232, 218, 190), rgb(70, 16, 20))
        ear = (np.abs(p[:, 0]) > 0.225) & (np.hypot(p[:, 1] - 1.592, p[:, 2] + 0.004) < 0.028)
        return mix(out, rgb(150, 78, 62), ear * 0.6)
    return head.mesh(4600, 'White'), tone


def jaw():
    c = Clay(0.0065)
    c.ball((0, 1.446, 0.142), (0.082, 0.044, 0.068), k=0.02)
    c.ball((0, 1.474, 0.196), (0.046, 0.0125, 0.021), k=0.012)
    c.ball((0, 1.44, 0.2), (0.014, 0.02, 0.022), k=0.02, cut=True)

    def tone(p, n):
        out = face_color(p, n)
        lip = np.exp(-(((p[:, 1] - 1.477) / 0.011) ** 2)) * ramp(0.052, 0.04, np.abs(p[:, 0])) * (p[:, 2] > 0.18)
        return mix(out, rgb(190, 92, 84), lip * 0.8)
    return c.mesh(620, 'White'), tone


def eyes():
    pile = Pile()
    for s in sides: pile.sphere((s * 0.085, 1.603, 0.172), (0.043, 0.04, 0.036), 'White', 'Rig', euler(90), 9, 16)

    def tone(p, n):
        x, y = p[:, 0], p[:, 1]
        s = np.sign(x)
        d = np.hypot(np.abs(x) - 0.083, y - 1.601)
        out = mix(flat(p, (238, 230, 214)), rgb(214, 150, 134), ramp(0.026, 0.042, d) * 0.6)
        iris = mix(flat(p, (150, 96, 34)), rgb(226, 166, 66), ramp(0.45, 0.6, grain(np.stack([np.arctan2(y - 1.601, np.abs(x) - 0.083) * 3, d * 60, s], axis=1), 2, 6)))
        out = np.where((d < 0.0205)[:, None], iris, out)
        out = mix(out, rgb(56, 30, 14), line(d - 0.0205, 0.0026))
        out = mix(out, rgb(14, 10, 12), ramp(0.0122, 0.0108, d))
        shine = np.hypot(x - s * 0.083 + 0.008, y - 1.61)
        return mix(out, rgb(255, 255, 255), ramp(0.0058, 0.0046, shine))
    return pile, tone


def lids():
    pile = Pile()
    for s in sides:
        start = len(pile.points)
        pile.sphere((s * 0.085, 1.603, 0.172), (0.0485, 0.0455, 0.0415), 'Skin', 'Rig', None, 5, 16, False, 0.0, 0.5)
        ring = [start + 5 * 16 + k for k in range(16)]
        base = np.array([pile.points[i] for i in ring])
        pile.raw(np.concatenate([base, base.mean(0, keepdims=True)]), [(16, (k + 1) % 16, k) for k in range(16)], 'Skin', 'Rig')

    def tone(p, n):
        out = weave(p, skin_tone * 0.86, 0.04)
        return mix(out, rgb(120, 66, 54), ramp(1.6095, 1.6055, p[:, 1]) * 0.9)
    return pile, tone


def brow(s):
    pile = Pile()
    pile.tube([(s * 0.03, 1.66, 0.222), (s * 0.055, 1.675, 0.228), (s * 0.095, 1.688, 0.214), (s * 0.135, 1.676, 0.186), (s * 0.152, 1.66, 0.168)], [(0.009, 0.007), (0.0155, 0.012), (0.0165, 0.012), (0.012, 0.009), (0.004, 0.003)], 'White', 'Rig', 9, up=(0, 0, 1))
    return pile, hairy


def strands(lanes, drift, scale, seed):
    fine = grain(np.stack([lanes, lanes * 0 + 3.1, drift * 0.05], axis=1), scale, seed)
    wide = grain(np.stack([lanes, lanes * 0 + 7.7, drift * 0.05], axis=1), scale * 0.3, seed + 1)
    return fine * 0.6 + wide * 0.4


def gray(value):
    out = mix(np.tile(rgb(186, 187, 192), (len(value), 1)), rgb(206, 207, 210), ramp(0.5, 0.72, value))
    return mix(out, rgb(164, 166, 174), ramp(0.48, 0.28, value))


def hairy(p, n):
    return gray(strands(p[:, 1] * 0.8 + p[:, 2] * 0.5 - np.abs(p[:, 0]) * 0.18, p[:, 0], 420, 7))


def moustache():
    pile = Pile()
    pile.tube([(-0.004, 1.532, 0.243), (0.03, 1.522, 0.247), (0.068, 1.508, 0.229), (0.102, 1.503, 0.2), (0.13, 1.52, 0.176), (0.141, 1.543, 0.167)], [(0.012, 0.012), (0.0235, 0.019), (0.0235, 0.018), (0.0155, 0.012), (0.0085, 0.007), (0.002, 0.002)], 'White', 'Rig', 11, up=(0, 0, 1), both=True)

    def tone(p, n):
        x = np.abs(p[:, 0])
        middle = np.interp(x, [0, 0.03, 0.068, 0.102, 0.13, 0.141], [1.532, 1.522, 1.508, 1.503, 1.52, 1.543])
        out = gray(strands(p[:, 1] - middle + p[:, 2] * 0.25, x, 430, 5)) * 1.06
        return out * (1 - 0.25 * line(x, 0.004))[:, None]
    return pile, tone


def hair():
    c = Clay(0.0095)
    c.box((0, 1.675, -0.032), (0.223, 0.168, 0.197), k=0.02, round=0.155)
    for x in (0.0, 0.052, 0.104, 0.152):
        c.chain([(x, 1.795 - x * 0.12, 0.142 - x * 0.2), (x, 1.842 - x * 0.28, 0.05), (x * 1.06, 1.832 - x * 0.3, -0.08), (x * 1.06, 1.74, -0.205), (x, 1.6, -0.21)], [0.026, 0.03, 0.032, 0.034, 0.028], k=0.018, both=x > 0)
    c.box((0, 1.52, 0.17), (0.4, 0.232, 0.165), k=0.02, round=0.05, cut=True)
    c.box((0, 1.36, 0), (0.4, 0.14, 0.4), k=0.02, round=0.01, cut=True)
    c.ball((0.235, 1.59, -0.015), (0.04, 0.064, 0.046), k=0.015, both=True, cut=True)

    def tone(p, n):
        behind = ramp(0.35, 0.85, -n[:, 2])
        around = np.arctan2(p[:, 0], p[:, 1] - 1.56) * 0.21
        comb = strands(around, p[:, 2], 300, 3) * (1 - behind) + strands(p[:, 0], p[:, 1], 300, 4) * behind
        out = gray(comb)
        out = mix(out, rgb(150, 152, 160), ramp(1.74, 1.58, p[:, 1]) * 0.3)
        return mix(out, rgb(220, 221, 224), ramp(0.8, 0.99, n[:, 1]) * 0.35)
    return c.mesh(2050, 'White'), tone


def cigar():
    pile = Pile()
    a, d = np.array((0.052, 1.494, 0.205)), unit(np.array((0.42, -0.1, 0.9)))
    pile.tube([a, a + d * 0.004, a + d * 0.05, a + d * 0.095, a + d * 0.112, a + d * 0.116], [0.007, 0.0105, 0.0125, 0.012, 0.0105, 0.006], 'White', 'Rig', 9)

    def tone(p, n):
        t = (p - a) @ d
        out = weave(p, rgb(116, 66, 34), 0.5)
        out = mix(out, gold, line(t - 0.034, 0.008, 0.1))
        out = mix(out, rgb(150, 20, 30), line(t - 0.034, 0.0045, 0.1))
        out = mix(out, rgb(255, 120, 30), line(t - 0.094, 0.0035, 0.4))
        return mix(out, rgb(176, 172, 168), ramp(0.0965, 0.099, t))
    return pile, tone


def overcoat():
    pile = Pile()
    levels = [1.35, 1.325, 1.26, 1.14, 0.96, 0.7, 0.42]
    rows = []
    for a in np.linspace(-138, 138, 19):
        row = []
        for k, y in enumerate(levels):
            t = k / 6
            wide = (0.24, 0.35, 0.445, 0.475, 0.48, 0.49, 0.505)[k]
            deep = (0.12, 0.17, 0.225, 0.275, 0.31, 0.34, 0.37)[k]
            r = math.radians(180 + a)
            wave = 1 + 0.045 * math.sin(math.radians(a) * 9) * t
            z = math.cos(r) * (deep * wave if math.cos(r) < 0 else (0.1, 0.13, 0.17, 0.2, 0.21, 0.23, 0.25)[k])
            row.append((math.sin(r) * wide * wave, y - 0, z - 0.02))
        rows.append(row)
    pile.sheet(rows[::-1], 'White', 'Torso', 0.022, 70)
    c = Clay(0.012)
    c.ball((0.385, 1.235, -0.03), (0.092, 0.085, 0.105), k=0.06, both=True)
    c.cone((0.425, 1.21, -0.03), (0.487, 1.05, -0.035), 0.082, 0.08, k=0.07, both=True)
    c.cone((0.487, 1.05, -0.035), (0.512, 0.87, -0.04), 0.08, 0.075, k=0.05, both=True)
    c.cone((0.512, 0.87, -0.04), (0.506, 0.67, -0.02), 0.075, 0.086, k=0.05, both=True)
    c.ball((0.56, 1.0, 0.03), (0.02, 0.09, 0.025), k=0.05, both=True, cut=True)
    c.box((0, 0.6, 0), (0.8, 0.09, 0.4), k=0.006, round=0.001, cut=True)
    pile.join(c.mesh(1050, 'White'))

    def tone(p, n):
        out = weave(p, coat, 0.2)
        sleeve = np.abs(p[:, 0]) > 0.4
        out *= (1 - 0.3 * folds(p, [(1.0, 0.07, 1), (1.14, 0.05, -1), (0.82, 0.05, 1)]) * sleeve)[:, None]
        herring = np.abs(((np.arctan2(p[:, 0], p[:, 2]) * 0.4 * 34) % 1) - 0.5) * 0.02 + p[:, 1]
        out = mix(out, rgb(104, 74, 56), ramp(0.1, 0.5, np.sin(herring * 700)) * 0.5)
        inner = np.sum(n * unit(np.stack([p[:, 0], p[:, 0] * 0, p[:, 2] + 0.02], axis=1)), axis=1) < -0.15
        out = np.where((inner & (np.abs(p[:, 0]) < 0.49))[:, None], mix(weave(p, wine, 0.15), dark_wine, ramp(0.2, 0.6, np.sin(p[:, 1] * 60 + p[:, 0] * 60)) * 0.6), out)
        return mix(out, fur * 0.8, ramp(0.72, 0.715, p[:, 1]) * (np.abs(p[:, 0]) > 0.49) * (p[:, 1] > 0.68))
    return pile, tone


def collar():
    c = Clay(0.013)
    ring = []
    for a in np.linspace(0, 152, 9):
        r = math.radians(180 - a)
        t = a / 152
        ring.append((math.sin(r) * (0.21 + 0.1 * math.sin(math.radians(a))), 1.4 - 0.05 * math.sin(math.radians(a)) - 0.12 * t ** 4, math.cos(r) * 0.17 - 0.015))
    c.chain(ring, [0.082, 0.082, 0.084, 0.088, 0.092, 0.092, 0.088, 0.078, 0.055], k=0.03, both=True)
    end = np.array(ring[-1])
    low, tip = front(plain, 0.222, 1.17, 0.03)[0], front(plain, 0.245, 1.05, 0.03)[0]
    c.chain([end, low, tip], [0.055, 0.056, 0.034], k=0.03, both=True)
    out = c.mesh(1250, 'White')
    rng = np.random.default_rng(4)
    tufts = Pile()
    normals = c.gradient(out.points)
    outer = np.nonzero((normals[:, 1] > -0.5) & (c.value(out.points) < 0.02))[0]
    for i in rng.choice(outer, 190, replace=False):
        q, n = out.points[i], normals[i]
        way = unit(n * 0.8 + np.array((0, -0.75, 0)) + rng.normal(0, 0.25, 3))
        reach = q + way * rng.uniform(0.032, 0.056)
        if plain.value(np.stack([q, reach])).min() < 0.016: continue
        tufts.spike(q - n * 0.012, reach, rng.uniform(0.012, 0.018), 'White', 'Torso', 4, steps=1, blunt=0.05)
    out.join(tufts)

    def tone(p, n):
        strand = grain(np.stack([p[:, 0], p[:, 1] * 0.25, p[:, 2]], axis=1), 190, 6)
        out = mix(flat(p, fur), rgb(58, 42, 36), ramp(0.35, 0.7, strand))
        out = mix(out, rgb(188, 168, 146), ramp(0.62, 0.8, grain(np.stack([p[:, 0], p[:, 1] * 0.2, p[:, 2]], axis=1), 240, 9)) * 0.75)
        depth = c.value(p)
        return mix(out, rgb(204, 186, 164), ramp(0.012, 0.045, depth) * 0.7)
    return out, tone


def build():
    s = Studio('dom_bellacorte')
    for made, skin in ((trousers(), body_skin), (shoes(), gente.leg_skin), (torso(), gente.torso_skin), (blazer(), hem_skin), (lapels(), hem_skin), (trimmings(), gente.torso_skin), (sleeves(), gente.arm_skin), (cuffs(), gente.arm_skin)): s.add('Corpo', *made, skin=skin, shade=0.45)
    skin, tone, ring, jewel = hands()
    s.add('Corpo', skin, tone, skin=hand_skin, density=1.3, shade=0.4)
    s.add('Corpo', ring, jewel, skin=bone_skin('FingersL'), density=1.6)
    s.add('Cabeca', *face(), 'Head', (0, 1.4, 0), density=1.7)
    s.add('Cabeca', *hair(), 'Head', (0, 1.4, 0), density=1.2)
    s.add('Queixo', *jaw(), 'Cabeca', (0, 1.53, 0.05), density=1.7)
    s.add('Olhos', *eyes(), 'Cabeca', (0, 1.603, 0.172), density=2.6, group=2)
    s.add('Palpebras', *lids(), 'Cabeca', (0, 1.603, 0.172), density=1.5, group=2)
    s.add('SobrancelhaE', *brow(-1), 'Cabeca', (-0.085, 1.675, 0.2), density=1.6, group=3)
    s.add('SobrancelhaD', *brow(1), 'Cabeca', (0.085, 1.675, 0.2), density=1.6, group=3)
    s.add('Bigode', *moustache(), 'Cabeca', (0, 1.525, 0.23), density=1.7, group=3)
    s.add('Charuto', *cigar(), 'Cabeca', (0.052, 1.494, 0.205), density=2.0, group=3)
    s.add('Casaco', *overcoat(), 'Torso', (0, 1.33, -0.06), density=0.75, group=1)
    s.add('Casaco', *collar(), 'Torso', (0, 1.33, -0.06), density=0.9, group=1)
    return s


if __name__ == '__main__':
    reset()
    s = build()
    s.paint(1024 if 'rapido' in sys.argv else 2048)
    s.write()
    if '-sem' not in sys.argv:
        shots = root.replace('\\', '/') + '/shots/m/'
        os.makedirs(shots, exist_ok=True)
        made = s.stage()
        preview(shots + 'dom.png', (20, 90, 200, 340), 6, 800)
        for o in made:
            if o.name.startswith('Casaco'): o.hide_render = True
        preview(shots + 'domsem.png', (15, 90), 4, 800, [o for o in made if not o.name.startswith('Casaco')])
        faceparts = [o for o in made if not o.name.startswith(('Casaco', 'Corpo'))]
        preview(shots + 'domrosto.png', (10, 90, 180), 4, 800, faceparts)
