from TRAJE_pecas import *

baggy_arm = ([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 9.6, 10.2, 10.7, 11.3], lambda a, r: float(np.interp(r, [0, 3, 6, 7.4, 8, 9, 9.6, 10.2, 10.7, 11.3], [0.012, 0.018, 0.022, 0.026, 0.021, 0.03, 0.024, 0.036, 0.03, 0.006])))
baggy_leg = ([0.7, 0.62, 0.53, 0.47, 0.43, 0.39, 0.33, 0.28, 0.235, 0.19, 0.15], lambda a, y: float(np.interp(y, [0.15, 0.19, 0.235, 0.28, 0.33, 0.43, 0.53, 0.62, 0.7], [0.008, 0.033, 0.024, 0.036, 0.026, 0.026, 0.026, 0.026, 0.026])))


def dinosaur():
    t = Traje()
    body, dark, cream, coral = 'outfitMint', 'outfitMintDeep', 'outfitCream', 'outfitCoral'
    belly = lambda a, y: (0.017 + 0.018 * math.exp(-((y - 0.99) / 0.13) ** 2) * (1.15 if abs((a + 180) % 360 - 180) < 70 else 0.8)) * float(np.interp(y, [0.745, 0.84], [0.6, 1]))
    t.suit(torso_rows, belly, body, arm=baggy_arm[0], arm_lift=baggy_arm[1], leg=baggy_leg[0], leg_lift=baggy_leg[1])
    torus(t, 1.381, 0.17, 0.131, -0.008, 0.019, dark, 32, 7, lumps=0.005)
    half = lambda y: 47 * math.sqrt(max(0.05, 1 - ((y - 1.045) / 0.262) ** 2))
    marks = [0.80, 0.877, 0.957, 1.037, 1.117, 1.197, 1.285]
    t.panel(t.T, lambda y: 3 - half(y), lambda y: half(y) - 3, 0.812, 1.27, 8, 8, 0.0045, cream)
    for low, high in zip(marks, marks[1:]):
        t.panel(t.T, lambda y: -half(y), half, low, high + 0.01, 8, 2, lambda s, k, end=high == marks[-1]: 0.021 - (0.011 if end else 0.027) * k, cream, sink=-0.009)
    for y, h, l in ((1.33, 0.06, 0.036), (1.25, 0.088, 0.05), (1.147, 0.108, 0.06), (1.032, 0.108, 0.06), (0.925, 0.088, 0.05)):
        p, n, w = t.T(180, y, -0.012)
        t.spike(p, unit(n + (0, 0.16, 0)), (0, 1, 0), h, l, 0.03, coral, w, 0.12, 4, 8, 0.6)
    path = [(0, 0.86, -0.12), (0, 0.815, -0.2), (0, 0.765, -0.275), (0, 0.735, -0.35), (0, 0.74, -0.42), (0, 0.775, -0.475), (0, 0.8, -0.495)]
    radii = [0.112, 0.098, 0.078, 0.058, 0.041, 0.024, 0.008]
    t.tube(path, radii, body, 'Hips', 12, (0, 1, 0))
    for i, h in ((1, 0.066), (2, 0.06), (3, 0.05), (4, 0.036)):
        a, b = np.array(path[i], float), np.array(path[i + 1], float)
        up = unit(np.cross(unit(b - a), (-1, 0, 0)))
        up = up if up[1] > 0 else -up
        t.spike(a + up * (radii[i] - 0.01), up, b - a, h + 0.01, 0.033 * h / 0.055, 0.02, coral, 'Hips', 0.1, 3, 8, 0.6)
    for side in (-1, 1):
        cuff(t, side, dark, 10.95, 12.0, 0.019, 24, 0.7)
        for u, r, q in ((78, 3.4, 0.034), (112, 4.6, 0.02), (62, 5.4, 0.016), (92, 8.3, 0.026)): t.stamp(t.arms[side], u, r, circle(9, q), 0.0016, dark, bevel=0.06)
        for u, y, q in ((92, 0.6, 0.04), (52, 0.545, 0.02), (128, 0.52, 0.026), (84, 0.38, 0.03)): t.stamp(t.legs[side], u, y, circle(9, q), 0.0016, dark, bevel=0.06)
        t.stamp(t.T, 180 - side * 50, 1.2, circle(9, 0.034), 0.0016, dark, bevel=0.06)
        t.stamp(t.T, 180 - side * 38, 1.1, circle(9, 0.02), 0.0016, dark, bevel=0.06)
        t.band(t.bare(t.legs[side]), 0.128, 0.17, 0.022, dark, 20, ribs=0.75)
        boot(t, side, body, dark, 0.15, 0.014, 0.022, 0.222, 0.092, toe=0.016, shaft=0.024)
        for x, turn in ((-0.056, -14), (0.0, 0), (0.056, 14)):
            t.blob((side * 0.135 + x, 0.032, 0.232 - abs(x) * 0.42), (0.022, 0.024, 0.034), cream, foot_skin(side, 0.2), ry(turn), 2, 2, 5, 8)
    return t


def bear():
    t = Traje()
    body, dark, plush, red = 'outfitCaramel', 'outfitCaramelDeep', 'outfitPlush', 'outfitRibbon'
    belly = lambda a, y: (0.018 + 0.032 * math.exp(-((y - 0.96) / 0.14) ** 2)) * float(np.interp(y, [0.745, 0.84], [0.62, 1]))
    t.suit(torso_rows, belly, body, arm=baggy_arm[0], arm_lift=lambda a, r: baggy_arm[1](a, r) * 1.2, leg=baggy_leg[0], leg_lift=lambda a, y: baggy_leg[1](a, y) * 1.12)
    torus(t, 1.374, 0.182, 0.142, -0.008, 0.028, plush, 32, 8, lumps=0.011)
    half = lambda y: 44 * math.sqrt(max(0.03, 1 - ((y - 0.985) / 0.172) ** 2))
    t.panel(t.T, lambda y: -half(y), half, 0.815, 1.155, 10, 8, 0.008, plush, puff=0.013)
    t.stamp(t.T, 0, 0.985, heart(0.05), 0.027, red, dome=0.008, bevel=0.12, sink=0.01)
    t.bow(t.T(0, 1.31)[0] + (0, 0.008, 0.026), rx(-10), 0.105, red, torso_skin((0, 1.28, 0.1)), None, 0.1, 0.5, 0.0, sides=10)
    t.blob((0, 0.855, -0.235), (0.062, 0.06, 0.056), plush, 'Hips', None, 2, 2, 7, 12)
    for side in (-1, 1):
        cuff(t, side, plush, 10.8, 12.0, 0.034, 28, 0.68)
        t.stamp(t.arms[side], 180, 8.0, circle(12, 0.044, 2.3), 0.007, dark, dome=0.004, bevel=0.12)
        t.stamp(t.legs[side], 0, 0.43, circle(12, 0.05, 2.4), 0.008, plush, dome=0.005, bevel=0.12)
        t.stamp(t.legs[side], 0, 0.432, heart(0.022), 0.017, dark, dome=0.002, sink=0.008)
        t.band(t.bare(t.legs[side]), 0.128, 0.182, 0.04, plush, 28, ribs=0.7)
        c = side * 0.135
        boot(t, side, body, dark, 0.142, 0.022, 0.022, 0.226, 0.09, toe=0.026, shaft=0.02)
        for x in (-1, 1):
            t.blob((c + x * 0.066, 0.128, 0.098), (0.031, 0.031, 0.017), body, foot_skin(side, 0.05), rx(-18), 2, 2, 5, 9)
            t.blob((c + x * 0.066, 0.128, 0.109), (0.019, 0.019, 0.011), plush, foot_skin(side, 0.05), rx(-18), 2, 2, 4, 8)
            t.blob((c + x * 0.043, 0.093, 0.204), (0.0095, 0.0125, 0.007), 'black', foot_skin(side, 0.18), rx(-38), 2, 2, 4, 7)
        t.blob((c, 0.056, 0.234), (0.041, 0.03, 0.026), plush, foot_skin(side, 0.2), None, 2.2, 2, 5, 10)
        t.blob((c, 0.073, 0.256), (0.0145, 0.0105, 0.009), dark, foot_skin(side, 0.2), None, 2, 2, 4, 8)
    return t
